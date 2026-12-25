using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEditor;
using UnityEngine;

// Mapy układane z assetów. „Ułóż od nowa” tworzy prefab mapy, „Wypiecz teren” maluje drogi i rzeki po ręcznych zmianach.
public static partial class MapBuilder
{
    const string Folder="Assets/Map";
    const int Px=16;

    [MenuItem("Last Stand/Mapa/Wypiecz teren")]
    public static void BakeAll()
    {
        var art=ModelImport.Art();
        art.four=AssetDatabase.LoadAssetAtPath<GameObject>(Folder+"/Mapa-Cztery-Strony.prefab").GetComponent<MapLayout>();
        art.duel=AssetDatabase.LoadAssetAtPath<GameObject>(Folder+"/Mapa-Pojedynek.prefab").GetComponent<MapLayout>();
        art.groundFour=Bake(art.four,"Teren-Cztery");
        art.groundDuel=Bake(art.duel,"Teren-Pojedynek");
        EditorUtility.SetDirty(art);
        AssetDatabase.SaveAssets();
    }

    [MenuItem("Last Stand/Mapa/Ułóż obie mapy od nowa")]
    public static void Rebuild()
    {
        Save(Four(),"Mapa-Cztery-Strony");
        Save(Duel(),"Mapa-Pojedynek");
        BakeAll();
    }
    static void Save(MapLayout map,string name)
    {
        PrefabUtility.SaveAsPrefabAsset(map.gameObject,Folder+"/"+name+".prefab");
        Object.DestroyImmediate(map.gameObject);
    }

    // ── Teren ───────────────────────────────────────────────────────────
    sealed class Line
    {
        public MapPath.Kind kind;
        public float half,rough;
        public Vector2[] p;
        public Vector2 lo,hi;
        public float Distance(Vector2 q)
        {
            if(p.Length==1) return Vector2.Distance(p[0],q)-half;
            float best=float.MaxValue;
            for(int i=1;i<p.Length;i++)
            {
                Vector2 a=q-p[i-1],b=p[i]-p[i-1];
                best=Mathf.Min(best,(a-b*Mathf.Clamp01(Vector2.Dot(a,b)/Mathf.Max(b.sqrMagnitude,1e-6f))).sqrMagnitude);
            }
            return Mathf.Sqrt(best)-half;
        }
    }
    static Line[] Lines(MapLayout map) => map.GetComponentsInChildren<MapPath>(true).Select(m=>
    {
        var l=new Line { kind=m.kind,half=m.width/2,rough=m.rough,p=m.Line() };
        l.lo=l.hi=l.p[0];
        foreach(var q in l.p) { l.lo=Vector2.Min(l.lo,q); l.hi=Vector2.Max(l.hi,q); }
        return l;
    }).ToArray();
    static float Hash(int x,int y) { uint h=(uint)(x*374761393+y*668265263); h=(h^(h>>13))*1274126177; return ((h^(h>>16))&0xffffff)/16777215f; }
    static float Noise(float x,float y)
    {
        int i=Mathf.FloorToInt(x),j=Mathf.FloorToInt(y);
        float a=x-i,b=y-j; a=a*a*(3-2*a); b=b*b*(3-2*b);
        return Mathf.Lerp(Mathf.Lerp(Hash(i,j),Hash(i+1,j),a),Mathf.Lerp(Hash(i,j+1),Hash(i+1,j+1),a),b);
    }
    // Odległość od najbliższej drogi, wody albo bruku. Ujemna w środku. Skrzyżowania dróg są zaokrąglone.
    static float Field(Line[] lines,MapPath.Kind kind,Vector2 q,float wobble)
    {
        float d=8;
        foreach(var l in lines)
        {
            if(l.kind!=kind) continue;
            float reach=l.half+5;
            if(q.x<l.lo.x-reach || q.x>l.hi.x+reach || q.y<l.lo.y-reach || q.y>l.hi.y+reach) continue;
            float e=l.Distance(q)+wobble*l.rough;
            float h=Mathf.Clamp01(.5f+.5f*(d-e)/1.6f);
            d=kind==MapPath.Kind.Road ? Mathf.Lerp(d,e,h)-1.6f*h*(1-h) : Mathf.Min(d,e);
        }
        return d;
    }
    static Material Bake(MapLayout map,string name,string folder=Folder+"/Baked",string shader="LastStand/Ground",int Px=MapBuilder.Px)
    {
        var lines=Lines(map);
        int w=(int)GameArt.Width*Px,h=(int)GameArt.Depth*Px;
        var pixels=new Color32[w*h];
        Parallel.For(0,h,y=>
        {
            for(int x=0;x<w;x++)
            {
                var q=new Vector2((x+.5f)/Px-GameArt.Width/2,(y+.5f)/Px-GameArt.Depth/2);
                float wobble=(Noise(q.x*.55f+31,q.y*.55f)-.5f)*1.6f+(Noise(q.x*1.7f,q.y*1.7f+9)-.5f)*.8f;
                byte Pack(float d) => (byte)Mathf.Clamp(Mathf.RoundToInt((.5f+d/4)*255),0,255);
                float tone=Noise(q.x*.16f+5,q.y*.21f)*.62f+Noise(q.x*.47f,q.y*.6f+3)*.38f;
                pixels[y*w+x]=new Color32(Pack(Field(lines,MapPath.Kind.Road,q,wobble)),Pack(Field(lines,MapPath.Kind.Water,q,wobble)),
                    (byte)(tone*255),Pack(Field(lines,MapPath.Kind.Paving,q,wobble)));
            }
        });
        string path=folder+"/"+name+".png";
        var made=new Texture2D(w,h,TextureFormat.RGBA32,false,true);
        made.SetPixels32(pixels);
        File.WriteAllBytes(path,made.EncodeToPNG());
        Object.DestroyImmediate(made);
        AssetDatabase.ImportAsset(path);
        var i=(TextureImporter)AssetImporter.GetAtPath(path);
        if(i.sRGBTexture || i.mipmapEnabled)
        {
            // To dane, nie obraz: bez kompresji, bez korekcji barw i bez zmiany rozmiaru.
            i.sRGBTexture=i.mipmapEnabled=i.alphaIsTransparency=false;
            i.npotScale=TextureImporterNPOTScale.None; i.maxTextureSize=4096; i.wrapMode=TextureWrapMode.Clamp;
            i.textureCompression=TextureImporterCompression.Uncompressed;
            i.SaveAndReimport();
        }
        var tex=AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        string mat=folder+"/"+name+".mat";
        var material=AssetDatabase.LoadAssetAtPath<Material>(mat);
        if(!material) AssetDatabase.CreateAsset(material=new Material(Shader.Find(shader)),mat);
        material.SetTexture("_Field",tex);
        EditorUtility.SetDirty(material);
        return material;
    }

    // ── Układanie ───────────────────────────────────────────────────────
    sealed class Pen
    {
        public readonly MapLayout map;
        readonly Dictionary<string,Transform> groups=new Dictionary<string,Transform>();
        readonly List<Vector3> taken=new List<Vector3>();
        public readonly System.Random random;
        public Line[] lines;
        public Pen(string name,bool four,int seed)
        {
            map=new GameObject(name).AddComponent<MapLayout>();
            map.four=four;
            random=new System.Random(seed);
        }
        public float R(float a,float b) => a+(b-a)*(float)random.NextDouble();
        Transform Group(string name)
        {
            if(!groups.TryGetValue(name,out var g))
            {
                groups[name]=g=new GameObject(name).transform;
                g.SetParent(map.transform,false);
            }
            return g;
        }
        public void Path(string name,MapPath.Kind kind,float width,float rough,bool smooth,params float[] xy)
        {
            var p=new GameObject(name).AddComponent<MapPath>();
            p.transform.SetParent(Group("Teren"),false);
            p.kind=kind; p.width=width; p.rough=rough; p.smooth=smooth;
            p.points=new Vector2[xy.Length/2];
            for(int i=0;i<p.points.Length;i++) p.points[i]=new Vector2(xy[i*2],xy[i*2+1]);
        }
        public Transform Put(string group,string asset,float x,float z,float yaw=0,float scale=1,int team=-1,float room=.8f,float y=0)
        {
            var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(Folder+"/Prefabs/"+asset+".prefab");
            if(!prefab) prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Kampania/Prefabs/"+asset+".prefab");
            if(!prefab) throw new System.Exception("Brak assetu "+asset);
            var o=((GameObject)PrefabUtility.InstantiatePrefab(prefab)).transform;
            o.SetParent(Group(group),false);
            o.localPosition=new Vector3(x,y,z);
            o.localRotation=Quaternion.Euler(0,yaw,0);
            o.localScale=Vector3.one*scale;
            if(team>=0) o.GetComponent<MapProp>().team=team;
            taken.Add(new Vector3(x,z,room));
            return o;
        }
        public void Reserve(float x,float z,float room) => taken.Add(new Vector3(x,z,room));
        public bool Free(float x,float z,float room)
        {
            foreach(var t in taken)
            {
                float a=t.x-x,b=t.y-z,r=t.z+room;
                if(a*a+b*b<r*r) return false;
            }
            return true;
        }
        public float Road(float x,float z) => Field(lines,MapPath.Kind.Road,new Vector2(x,z),0);
        public float Water(float x,float z) => Field(lines,MapPath.Kind.Water,new Vector2(x,z),0);
        // Wysoki element nie może zasłaniać drogi, która leży za nim na ekranie.
        public bool Clear(float x,float z,float room,float height) =>
            Road(x,z)>room+.2f && Water(x,z)>room*.7f+.25f && Road(x,z+height*.62f)>.45f && Free(x,z,room);

        public void Forest(float inner,int tries,float spacing)
        {
            for(int i=0;i<tries;i++)
            {
                float x=R(-62,62),z=R(-41.5f,41.5f);
                bool board=Mathf.Abs(x)<inner && Mathf.Abs(z)<inner;
                float grove=Noise(x*.13f+40,z*.13f+7), edge=board?.52f:Mathf.Lerp(.47f,.2f,Mathf.InverseLerp(27,42,Mathf.Max(Mathf.Abs(x)*.72f,Mathf.Abs(z)*1.1f)));
                if(grove<edge) continue;
                float s=board?R(.95f,1.25f):R(1.25f,1.75f);
                if(!Clear(x,z,spacing*s*.5f,2.3f*s)) continue;
                float kind=Noise(x*.09f+3,z*.09f+80);
                string tree=kind>.52f ? random.Next(3)==0?"Swierk-B":"Swierk-A" : random.Next(9)==0?"Drzewo-Jesien":random.Next(2)==0?"Drzewo-A":"Drzewo-B";
                Put("Las",tree,x,z,R(0,360),s,-1,spacing*s*.5f);
            }
        }
        public void Scatter(string group,int count,float range,float depth,float room,float height,float lo,float hi,params string[] assets)
        {
            for(int i=0,made=0;i<count*12 && made<count;i++)
            {
                float x=R(-range,range),z=R(-depth,depth);
                if(!Clear(x,z,room,height)) continue;
                Put(group,assets[random.Next(assets.Length)],x,z,R(0,360),R(lo,hi),-1,room);
                made++;
            }
        }
        // Trawa patrzy na kamerę i może rosnąć tuż przy drodze.
        public void Grass(int count,float range,float depth)
        {
            for(int i=0;i<count;i++)
            {
                float x=R(-range,range),z=R(-depth,depth);
                if(Road(x,z)<.35f || Water(x,z)<.5f) continue;
                Put("Trawa",random.Next(2)==0?"Trawa-A":"Trawa-B",x,z,R(-14,14),R(.9f,1.5f),-1,0);
            }
        }
        public void Reeds(int count,float range,float depth)
        {
            for(int i=0,made=0;i<count*200 && made<count;i++)
            {
                float x=R(-range,range),z=R(-depth,depth),w=Water(x,z);
                if(w<.0f || w>.35f || Road(x,z)<1.4f || !Free(x,z,.7f)) continue;
                Put("Brzeg",random.Next(4)==0?"Skala-B":"Trzciny",x,z,R(-20,20),R(.8f,1.15f),-1,.7f);
                made++;
            }
            for(int i=0,made=0;i<count*200 && made<count/3;i++)
            {
                float x=R(-range,range),z=R(-depth,depth),w=Water(x,z);
                if(w>-.55f || w<-1.1f || Road(x,z)<1.6f || !Free(x,z,.6f)) continue;
                Put("Brzeg","Lilie",x,z,R(0,360),R(.8f,1.2f),-1,.6f);
                made++;
            }
        }
        public void Horizon()
        {
            for(float x=-60;x<=60;x+=7.5f)
            {
                float a=x+R(-1.5f,1.5f),z=R(39,42);
                if(Water(a,z)>3) Put("Góry",random.Next(3)==0?"Gora-B":"Gora-A",a,z,0,R(1.15f,1.75f),-1,4);
            }
            for(float z=-34;z<36;z+=9)
                foreach(int s in new[]{-1,1})
                {
                    float a=s*R(58,61),b=z+R(-2,2);
                    if(Water(a,b)>3 && Road(a,b)>3) Put("Góry",random.Next(2)==0?"Gora-B":"Pagorek",a,b,0,R(1,1.6f),-1,3);
                }
        }
        public void Village(float x,float z)
        {
            Put("Wioska","Chata-A",x-3.2f,z+1.2f,0,1.25f,-1,1.8f); Put("Wioska","Chata-B",x+.4f,z+2.6f,0,1.25f,-1,1.9f);
            Put("Wioska","Chata-A",x+3.6f,z+.4f,0,1.2f,-1,1.8f); Put("Wioska","Studnia",x-.2f,z-.7f,0,1,-1,.9f);
            Put("Wioska","Woz",x+2.5f,z-2.2f,20,1,-1,1.2f); Put("Wioska","Drewno",x-2.6f,z-1.5f,70,1,-1,.8f); Put("Wioska","Siano",x-4.8f,z-1.2f,0,1,-1,.9f);
        }
        public void Crops(float x,float z,int columns,int rows)
        {
            for(int i=0;i<columns;i++) for(int j=0;j<rows;j++) Put("Pola","Pole",x+i*4.3f,z+j*3.4f,0,1,-1,1.9f);
        }
        public void Mill(float x,float z)
        {
            Put("Wioska","Mlyn",x,z,0,1.3f,-1,2);
            Put("Wioska","Mlyn-Smigla",x,z-1.05f,0,1.3f,-1,0,3.1f);
        }
    }

    static MapLayout Four()
    {
        var p=new Pen("Mapa · cztery strony",true,271);
        for(int t=0;t<4;t++)
        {
            float x=Battle.X(t),z=Battle.Z(t),u=Battle.X((t+1)%4),v=Battle.Z((t+1)%4);
            int sx=x<0?-1:1,sz=z<0?-1:1;
            p.Path("Trakt "+t,MapPath.Kind.Road,5.5f,.28f,false,x,z,u,v);
            if(t<2) p.Path("Przekątna "+t,MapPath.Kind.Road,5.5f,.28f,false,x,z,-x,-z);
            p.Path("Osada "+t,MapPath.Kind.Road,14.6f,.7f,false,x+sx*.6f,z+sz*.4f);
            p.Path("Podwórze "+t,MapPath.Kind.Road,6,.6f,false,x+sx*5,z+sz*3.5f);
            p.Path("Gościniec "+t,MapPath.Kind.Road,2.1f,.3f,true,x+sx*6,z,x+sx*13,z+sz*2.5f,x+sx*24,z+sz*1,x+sx*48,z+sz*4);
            var c=new Camp(t);
            p.Path("Obóz "+t,MapPath.Kind.Road,5.2f,.4f,false,c.TentX,c.TentZ,c.TentX*.9f,c.TentZ*.9f);
        }
        p.Path("Plac",MapPath.Kind.Road,13.4f,.4f,false,0,0);
        p.Path("Bruk",MapPath.Kind.Paving,10.6f,.12f,false,0,0);
        p.Path("Rzeka",MapPath.Kind.Water,3.2f,.35f,true,-70,12,-60,9,-50,5,-40,8.5f,-30,7.2f,-19,7,-13.6f,6.2f,-9,9,-4.8f,12.9f,0,13.5f,4.8f,12.9f,9,9,12.4f,3.4f,14.8f,-4.6f,19,-7,28,-7.6f,38,-4.4f,48,-7.6f,60,-5,70,-7);
        p.Path("Jezioro zachodnie",MapPath.Kind.Water,8,1.1f,false,-48,6,-44,7.4f);
        p.Path("Jezioro wschodnie",MapPath.Kind.Water,9,1.1f,false,45,-6.5f,49,-7);
        p.lines=Lines(p.map);
        p.Put("Mosty","Most",-19,7,90,1,-1,3); p.Put("Mosty","Most",-9,9,45,1,-1,3);
        p.Put("Mosty","Most",9,9,-45,1,-1,3); p.Put("Mosty","Most",19,-7,90,1,-1,3);
        for(int t=0;t<4;t++)
        {
            float x=Battle.X(t),z=Battle.Z(t);
            int sx=x<0?-1:1,sz=z<0?-1:1;
            string g="Osada "+(t+1);
            p.Reserve(x,z,4.6f);
            for(int l=0;l<3;l++) p.Reserve(Battle.GX(t,l),Battle.GZ(t,l),2.6f);
            p.Put(g,"Wieza",x+sx*5.1f,z+sz*1.2f,0,.92f,t,1.4f);
            p.Put(g,"Studnia",x+sx*2.6f,z+sz*5.2f,0,1,t,.9f);
            p.Put(g,"Chata-A",x+sx*6.2f,z+sz*5.3f,0,1.05f,t,1.5f);
            p.Put(g,"Beczki",x+sx*3.7f,z-sz*3.6f,0,1,t,.7f);
            p.Put(g,"Drewno",x-sx*3.7f,z+sz*4.6f,60*sx,1,t,.8f);
            p.Put(g,"Siano",x+sx*.4f,z+sz*(sz<0?5.6f:6.0f),0,1,t,.8f);
            p.Put(g,"Woz",x+sx*4.4f,z-sz*5.3f,25*sx,1,t,1.1f);
            for(int i=0;i<4;i++) p.Put(g,"Plot",x+sx*(8.7f-.25f*i*i*.5f),z+sz*(1.4f+i*1.9f),90+sx*(4+i*5),1,t,.5f);
            for(int i=0;i<3;i++) p.Put(g,"Plot",x+sx*(1+i*2.0f),z+sz*(8.2f-.12f*i),sx*sz*3*i,1,t,.5f);
            foreach(int l in new[]{0,2})
            {
                float gx=x+Battle.DX(t,l)*10.2f,gz=z+Battle.DZ(t,l)*10.2f;
                foreach(int s in new[]{-1,1}) p.Put(g,"Latarnia",gx+Battle.DZ(t,l)*3.35f*s,gz+Battle.DX(t,l)*3.35f*s,0,1,t,.4f);
            }
            var c=new Camp(t);
            p.Reserve(c.TentX,c.TentZ,3);
            p.Put("Drogowskazy","Drogowskaz",c.x*.8f+(c.x==0?3.2f:0),c.z*.8f+(c.z==0?3.2f:0),0,1.1f,-1,.6f);
        }
        // Plac: posągi stoją w przerwach między drogami, nigdy na drodze wojska.
        p.Put("Plac","Posag",0,7.55f,0,1.1f,-1,1); p.Put("Plac","Posag",0,-7.4f,0,1.1f,-1,1);
        p.Put("Plac","Kolumna-Ruina",-7.6f,.2f,20,1.05f,-1,1.1f); p.Put("Plac","Kolumna-Ruina",7.6f,.2f,160,1.05f,-1,1.1f);
        p.Village(-41,-6); p.Crops(-49,-15.5f,3,2); p.Village(40,10); p.Crops(45,2.2f,3,2); p.Mill(-37,17); p.Mill(39,-15);
        p.Horizon();
        p.Scatter("Skały",16,25,25,1.1f,.6f,.9f,1.4f,"Skala-A","Skala-B","Skala-C");
        p.Scatter("Skały",40,60,40,1.4f,.8f,1,1.8f,"Skala-A","Skala-B","Skala-C");
        p.Forest(27,6500,1.75f);
        p.Scatter("Krzaki",46,26,26,.6f,.7f,.85f,1.2f,"Krzak","Krzak-Kwiaty","Kwiaty","Kwiaty","Pniak","Grzyby");
        p.Scatter("Krzaki",110,60,40,.7f,.7f,1,1.5f,"Krzak","Krzak-Kwiaty","Kwiaty","Pniak");
        p.Reeds(36,56,30);
        p.Grass(330,27,27); p.Grass(420,60,40);
        return p.map;
    }

    static MapLayout Duel()
    {
        var p=new Pen("Mapa · pojedynek",false,99);
        p.Path("Trakt",MapPath.Kind.Road,6.9f,.22f,false,-14,0,14,0);
        for(int s=-1;s<=1;s+=2)
        {
            p.Path("Osada",MapPath.Kind.Road,13.5f,.6f,false,s*14.6f,1.2f);
            p.Path("Koszary",MapPath.Kind.Road,6.4f,.4f,false,s*10.5f,3.6f);
            p.Path("Gościniec",MapPath.Kind.Road,2.4f,.3f,true,s*19,0,s*28,2,s*40,-2,s*62,2);
        }
        p.Path("Rzeka",MapPath.Kind.Water,5,.5f,true,6,50,3,36,-3,26,2,14,0,6,0,0,0,-6,-2.5f,-14,2.5f,-24,-1,-36,2,-50);
        p.lines=Lines(p.map);
        p.Put("Mosty","Most-Duzy",0,0,0,1,-1,5);
        for(int t=0;t<2;t++)
        {
            int s=t==0?-1:1;
            string g="Osada "+(t+1);
            p.Reserve(s*14,0,4.5f); p.Reserve(s*10.5f,3.6f,2.4f);
            p.Put(g,"Wieza",s*18.6f,2.6f,0,.92f,t,1.4f); p.Put(g,"Chata-A",s*15.6f,5.6f,0,1.05f,t,1.5f); p.Put(g,"Studnia",s*18.4f,-1.6f,0,1,t,.9f);
            p.Put(g,"Beczki",s*16.2f,-3.9f,0,1,t,.8f); p.Put(g,"Siano",s*18.4f,5.6f,0,1,t,.8f); p.Put(g,"Drewno",s*12.6f,6.2f,70,1,t,.8f);
            p.Put(g,"Latarnia",s*7.4f,-3.9f,0,1,t,.4f); p.Put(g,"Latarnia",s*5.4f,3.9f,0,1,t,.4f);
        }
        p.Village(-33,9); p.Crops(-46,8,2,2); p.Village(34,-10); p.Mill(34,11); p.Crops(41,9,3,2);
        p.Horizon();
        p.Scatter("Skały",12,22,14,1.1f,.6f,.9f,1.4f,"Skala-A","Skala-B","Skala-C");
        p.Scatter("Skały",40,60,40,1.4f,.8f,1,1.8f,"Skala-A","Skala-B","Skala-C");
        p.Forest(18,6500,1.75f);
        p.Scatter("Krzaki",130,60,40,.7f,.7f,.9f,1.4f,"Krzak","Krzak-Kwiaty","Kwiaty","Pniak","Grzyby");
        p.Reeds(30,10,40);
        p.Grass(260,24,16); p.Grass(420,60,40);
        return p.map;
    }
}
