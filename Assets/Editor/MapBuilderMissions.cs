using System.IO;
using UnityEditor;
using UnityEngine;

// Mapy misji kampanii. Drogi biorą kształt z Roads, więc wojsko zawsze idzie po namalowanej drodze.
// Wynik trafia do Resources/Kampania: prefab mapy, podłoże, minimapa i podgląd na karcie misji.
public static partial class MapBuilder
{
    const string Missions="Assets/Resources/Kampania";

    [MenuItem("Last Stand/Kampania/Ułóż mapy misji od nowa")]
    public static void MissionMaps()
    {
        Directory.CreateDirectory(Missions);
        for(int i=0;i<Campaign.Missions.Length;i++)
        {
            var m=Campaign.Missions[i];
            var map=Field(m,1201+37*i);
            PrefabUtility.SaveAsPrefabAsset(map.gameObject,Missions+"/Mapa-"+m.id+".prefab");
            // Dane podłoża to płynne odległości, więc wystarcza im 8 punktów na metr.
            var ground=Bake(map,"Teren-"+m.id,Missions,"LastStand/CampaignGround",8);
            CampaignKit.Dress(ground,m.land);
            Object.DestroyImmediate(map.gameObject);
        }
        AssetDatabase.SaveAssets();
        MissionPictures();
    }

    static MapLayout Field(Campaign.Mission m,int seed)
    {
        var p=new Pen("Misja · "+m.name,false,seed);
        int n=m.roads;
        float wide=n==4?4.1f:5;
        for(int l=0;l<n;l++) p.Path("Droga "+(l+1),MapPath.Kind.Road,wide,.3f,false,Roads.Line(n,l,m.bends));
        for(int s=-1;s<=1;s+=2)
        {
            p.Path("Osada",MapPath.Kind.Road,12.6f,.7f,false,s*(Roads.Home+.8f),.3f);
            p.Path("Gościniec",MapPath.Kind.Road,2.6f,.35f,true,s*24,0,s*32,p.R(-3,3),s*44,p.R(-4,4),s*66,p.R(-5,5));
            for(int l=0;l<n;l++) p.Path("Koszary",MapPath.Kind.Road,5.8f,.4f,false,-s*Roads.GateX(n,l),Roads.GateZ(n,l));
        }
        bool water=m.id!="pola-1" && m.id!="gory-1" && m.id!="gory-3";
        // Rzeka przecina drogi pośrodku mapy, gdzie biegną prosto, i skręca dopiero za nimi.
        if(water) p.Path("Rzeka",MapPath.Kind.Water,m.land=="Bagno"?3.2f:2.9f,m.land=="Bagno"?.7f:.35f,true,p.R(-6,6),50,p.R(-7,7),26,.6f,17,0,11,0,0,0,-11,-.6f,-17,p.R(-7,7),-26,p.R(-6,6),-50);
        if(m.land=="Bagno")
        {
            p.Path("Staw",MapPath.Kind.Water,8,1.3f,false,p.R(-34,-28),p.R(10,17));
            p.Path("Staw",MapPath.Kind.Water,8,1.3f,false,p.R(28,34),p.R(-17,-10));
            p.Path("Staw",MapPath.Kind.Water,6,1.2f,false,p.R(-14,-9),-20.5f);
            p.Path("Staw",MapPath.Kind.Water,6,1.2f,false,p.R(9,14),20.5f);
        }
        p.lines=Lines(p.map);
        if(water) for(int l=0;l<n;l++)
        {
            float z=Roads.Track(n,l)+m.bends[l];
            if(m.land=="Bagno") p.Put("Przeprawy","Bagno-Most",0,z,0,1.02f,-1,3.6f); else p.Put("Przeprawy",m.land=="Gory"?"Gory-Most-Kamienny":"Most",0,z,0,.95f,-1,3);
        }
        for(int t=0;t<2;t++)
        {
            int s=t==0?-1:1; string g="Osada "+(t+1); float x=s*Roads.Home;
            p.Reserve(x,0,4.6f);
            for(int l=0;l<n;l++) p.Reserve(-s*Roads.GateX(n,l),Roads.GateZ(n,l),2.6f);
            p.Put(g,"Wieza",x+s*5.6f,2.2f,0,.92f,t,1.4f); p.Put(g,"Chata-A",x+s*5.2f,-3.4f,0,1.05f,t,1.5f);
            p.Put(g,"Studnia",x+s*2.4f,-5.4f,0,1,t,.9f); p.Put(g,"Beczki",x+s*3.2f,5.2f,0,1,t,.7f); p.Put(g,"Drewno",x+s*5.6f,5,60*s,1,t,.8f);
        }
        // Szuka wolnego miejsca dla dużego elementu. Najpierw na planszy, więc widać go podczas bitwy.
        bool Place(string group,string asset,float scale,float room,float height,float range=17,float depth=16)
        {
            for(int i=0;i<900;i++)
            {
                float x=p.R(-range,range),z=p.R(-depth,depth);
                if(!p.Clear(x,z,room,height)) continue;
                p.Put(group,asset,x,z,0,scale,-1,room);
                return true;
            }
            return false;
        }
        void Many(string group,int count,float scale,float room,float height,float range,float depth,params string[] assets) { for(int i=0;i<count;i++) Place(group,assets[i%assets.Length],scale,room,height,range,depth); }

        if(m.land=="Pola")
        {
            if(m.id=="pola-1") { Place("Gospodarstwo","Pola-Stodola",1.1f,2.6f,4); Place("Gospodarstwo","Pola-Chalupa",1.1f,2.1f,3.4f); Place("Gospodarstwo","Pola-Woz-Siano",1.05f,1.3f,1.6f); }
            if(m.id=="pola-2") { Place("Gospodarstwo","Pola-Kapliczka",1.2f,.8f,2.4f,8,6); Place("Gospodarstwo","Pola-Spichlerz",1.1f,1.4f,2.6f); Many("Gospodarstwo",3,1.1f,1.1f,2,20,16,"Pola-Stog"); }
            if(m.id=="pola-3")
            {
                for(int i=0;i<13;i++) for(int j=0;j<3;j++)
                {
                    float x=-18+i*3,z=12.6f+j*2.9f;
                    if(p.Clear(x,z,1,2.2f)) p.Put("Sad",(i+j)%3==0?"Pola-Grusza":"Pola-Jablon",x+p.R(-.15f,.15f),z,p.R(0,360),1.1f,-1,1.1f);
                }
                Place("Gospodarstwo","Pola-Ule",1.15f,1.2f,1.2f); Place("Gospodarstwo","Pola-Kosze",1.15f,.8f,1);
            }
            string[] beds=m.id=="pola-2"?new[]{ "Pola-Zniwa","Pola-Zaorane","Pola-Zboze" }:m.id=="pola-3"?new[]{ "Pola-Winnica","Pola-Kapusta","Pola-Slonecznik" }:new[]{ "Pola-Zboze","Pola-Slonecznik","Pola-Zboze","Pola-Dynie" };
            for(int i=0;i<22;i++) for(int j=0;j<19;j++)
            {
                float x=-45+i*4.3f,z=-32+j*3.4f;
                if(Noise(i/3*1.7f+seed%50,j/2*2.3f)>.42f && p.Clear(x,z,2.1f,.3f)) p.Put("Zagony",beds[(i/3+j/2)%beds.Length],x,z,0,1,-1,2.1f);
            }
            Many("Drzewa",10,1.1f,.8f,3,30,20,"Pola-Topola"); Many("Miedze",10,1,1.4f,.8f,34,24,"Pola-Zywoplot","Pola-Murek");
            Woods(p,150,46,34,1.1f,2.3f,1,1.35f,.4f,"Drzewo-A","Drzewo-B","Pola-Topola","Pola-Jablon");
            p.Scatter("Runo",26,40,28,.8f,.6f,.95f,1.2f,"Pola-Snopy","Krzak","Skala-B");
            p.Scatter("Runo",130,42,30,.5f,.2f,.9f,1.4f,"Pola-Maki","Pola-Trawa","Pola-Maki","Kwiaty");
        }
        else if(m.land=="Bagno")
        {
            if(m.id=="bagno-1") { Many("Miejsca",3,1.25f,1,2.4f,16,17,"Bagno-Menhir"); }
            if(m.id=="bagno-2") { Many("Rybacy",3,1.15f,2.3f,3.4f,22,18,"Bagno-Chata"); Place("Rybacy","Bagno-Sieci",1.1f,1,1.6f); Place("Rybacy","Beczki",1,.7f,1); }
            if(m.id=="bagno-3") { Many("Miejsca",3,1.2f,2,3.2f,20,18,"Bagno-Ruina"); Many("Miejsca",4,1.2f,.6f,2,16,16,"Bagno-Totem"); }
            Many("Latarnie",8,1.2f,.4f,1.8f,16,14,"Bagno-Latarnia");
            p.Scatter("Woda",24,44,30,1.9f,.1f,.9f,1.25f,"Bagno-Oczko"); p.Scatter("Woda",34,44,30,1.1f,.1f,.9f,1.3f,"Bagno-Oczko-Male");
            Woods(p,210,46,34,1.3f,3,1,1.4f,.32f,"Bagno-Cyprys-A","Bagno-Cyprys-B","Bagno-Cyprys-A","Bagno-Wierzba");
            p.Scatter("Drzewa",28,44,30,1.1f,2,.95f,1.25f,"Bagno-Martwe-Drzewo");
            p.Scatter("Runo",40,42,30,1.1f,.5f,.9f,1.2f,"Bagno-Kloda","Bagno-Korzenie");
            p.Scatter("Runo",130,44,31,.6f,.5f,.9f,1.35f,"Bagno-Kepa-A","Bagno-Kepa-B","Bagno-Kepa-A","Bagno-Grzyby");
            for(int i=0,a=0,c=0;i<14000 && (a<50 || c<34);i++)
            {
                float x=p.R(-40,40),z=p.R(-28,28),w=p.Water(x,z);
                if(p.Road(x,z)<1.2f || !p.Free(x,z,.6f)) continue;
                if(a<50 && w>-.25f && w<.35f) { p.Put("Brzeg","Bagno-Tatarak",x,z,p.R(-20,20),p.R(.85f,1.25f),-1,.6f); a++; }
                else if(c<34 && w<-.75f) { p.Put("Brzeg",p.random.Next(5)==0?"Bagno-Bable":"Bagno-Lilie",x,z,p.R(0,360),p.R(.9f,1.35f),-1,.7f); c++; }
            }
        }
        else
        {
            if(m.id=="gory-1") { p.Put("Szlak","Gory-Kopalnia",0,19.4f,0,1.2f,-1,3.4f); p.Put("Szlak","Gory-Wozek",3.4f,17.2f,60,1.1f,-1,.8f); }
            if(m.id=="gory-2") Place("Szlak","Gory-Schronisko",1.05f,2.3f,3.4f,30,20);
            if(m.id=="gory-3") Many("Szlak",4,1.1f,1.8f,4,30,20,"Gory-Straznica");
            Many("Szlak",4,1.2f,.7f,1.2f,16,14,"Gory-Kopczyk");
            // Ściana szczytów za mapą i niższe grzbiety po bokach.
            for(int i=0;i<9;i++) { float x=-46+i*11.5f+p.R(-1,1); if(!water || Mathf.Abs(p.Water(x,27))>4) p.Put("Góry",i%2==0?"Gory-Szczyt-A":"Gory-Szczyt-B",x,27+p.R(-1,2),0,p.R(1.25f,1.5f),-1,5); }
            for(int i=0;i<5;i++) p.Put("Góry","Gory-Szczyt-B",-50+i*25+p.R(-2,2),35,0,1.6f,-1,5);
            foreach(int s in new[]{ -1,1 }) { p.Put("Góry","Gory-Szczyt-A",s*40,13,0,1.2f,-1,5); p.Put("Góry","Gory-Grzbiet",s*39,-13,0,1.15f,-1,4.6f); p.Put("Góry","Gory-Pagor",s*31,-22,0,1.2f,-1,3); p.Put("Góry","Gory-Grzbiet",s*17,-24.5f,0,1.1f,-1,4.6f); }
            for(int k=0;k<5;k++) { float x=p.R(-32,24),z=p.R(0,1)<.5f?p.R(16.5f,20):p.R(-20,-17); if(p.Free(x+3.9f,z,5.6f) && (!water || Mathf.Abs(x+3.9f)>9)) Row(p,"Urwiska",k%2==0?"Gory-Urwisko-Snieg":"Gory-Urwisko",x,z,3.9f,3); }
            p.Scatter("Skały",12,34,22,1.1f,1.6f,.9f,1.2f,"Gory-Iglica");
            p.Scatter("Skały",46,42,30,1,.7f,.8f,1.25f,"Gory-Glazy","Gory-Glaz-Snieg");
            Woods(p,240,46,34,.95f,2.4f,.95f,1.35f,.38f,"Gory-Swierk-A","Gory-Swierk-B","Gory-Swierk-Hala","Gory-Swierk-Maly");
            p.Scatter("Drzewa",16,40,26,1.1f,1.6f,.95f,1.2f,"Gory-Sosna-Wiatr");
            p.Scatter("Runo",70,42,30,.7f,.6f,.8f,1.2f,"Gory-Kosodrzewina","Gory-Zaspa");
            p.Scatter("Runo",90,42,30,.35f,.2f,1,1.4f,"Gory-Szarotki","Gory-Szarotki","Trawa-A");
        }
        return p.map;
    }

    // ── Obrazki ─────────────────────────────────────────────────────────
    [MenuItem("Last Stand/Kampania/Zrób obrazki misji i planszy świata")]
    public static void MissionPictures() => Pictures(true,false);
    static void Pictures(bool missions,bool lands)
    {
        string folder=missions?Missions:LandFolder;
        var pipeline=AssetDatabase.LoadAssetAtPath<UnityEngine.Rendering.RenderPipelineAsset>("Assets/Settings/Mobile_RPAsset.asset");
        UnityEngine.Rendering.GraphicsSettings.defaultRenderPipeline=pipeline; QualitySettings.renderPipeline=pipeline;
        UnityEditor.SceneManagement.EditorSceneManager.NewScene(UnityEditor.SceneManagement.NewSceneSetup.EmptyScene);
        var art=GameArt.Load();
        var cam=new GameObject("Kamera").AddComponent<Camera>();
        cam.orthographic=true; cam.nearClipPlane=.1f; cam.farClipPlane=300; cam.clearFlags=CameraClearFlags.SolidColor; cam.backgroundColor=Color.black;
        Color32[] Shoot(float pitch,Vector3 aim,float size,int w,int h)
        {
            cam.transform.rotation=Quaternion.Euler(pitch,0,0); cam.transform.position=aim-cam.transform.forward*120; cam.orthographicSize=size; cam.aspect=w/(float)h;
            var rt=new RenderTexture(w,h,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.sRGB) { antiAliasing=4 };
            cam.targetTexture=rt; Stage.Lens(cam); cam.Render(); RenderTexture.active=rt;
            var t=new Texture2D(w,h,TextureFormat.RGB24,false); t.ReadPixels(new Rect(0,0,w,h),0,0); t.Apply();
            var px=t.GetPixels32();
            RenderTexture.active=null; cam.targetTexture=null; Object.DestroyImmediate(rt); Object.DestroyImmediate(t);
            return px;
        }
        void Write(string name,Color32[] px,int w,int h,bool readable)
        {
            var t=new Texture2D(w,h,TextureFormat.RGB24,false); t.SetPixels32(px); t.Apply();
            string path=folder+"/"+name+".png"; File.WriteAllBytes(path,t.EncodeToPNG()); Object.DestroyImmediate(t);
            AssetDatabase.ImportAsset(path);
            var i=(TextureImporter)AssetImporter.GetAtPath(path);
            i.mipmapEnabled=false; i.isReadable=readable; i.npotScale=TextureImporterNPOTScale.None; i.maxTextureSize=2048; i.wrapMode=TextureWrapMode.Clamp;
            i.textureCompression=readable?TextureImporterCompression.Uncompressed:TextureImporterCompression.CompressedHQ;
            i.SaveAndReimport();
        }
        GameObject Set(GameObject prefab,Material soil,bool sides)
        {
            var root=new GameObject("Plan");
            var g=new GameObject("Teren"); g.transform.SetParent(root.transform); g.AddComponent<MeshFilter>().sharedMesh=art.ground; g.AddComponent<MeshRenderer>().sharedMaterial=soil;
            var map=Object.Instantiate(prefab,root.transform);
            foreach(var q in map.GetComponentsInChildren<MapProp>())
            {
                if(q.team>=0) { if(!sides) { q.gameObject.SetActive(false); continue; } var b=new MaterialPropertyBlock(); b.SetVector("_Inst",new Vector4(q.team,0,0,0)); q.GetComponent<MeshRenderer>().SetPropertyBlock(b); }
                if(q.shadow<=0) continue;
                float r=q.shadow*q.transform.lossyScale.x;
                var s=new GameObject("Cień"); s.transform.SetParent(root.transform);
                s.transform.position=new Vector3(q.transform.position.x+r*.34f,.018f,q.transform.position.z-r*.16f); s.transform.localScale=new Vector3(r*1.18f,1,r*.8f);
                var soft=new MaterialPropertyBlock(); soft.SetVector("_Inst",new Vector4(1,0,0,0));
                s.AddComponent<MeshFilter>().sharedMesh=art.disc; var k=s.AddComponent<MeshRenderer>(); k.sharedMaterial=art.shadow; k.SetPropertyBlock(soft);
            }
            return root;
        }
        void Building(Transform root,string name,float x,float z,int team)
        {
            var o=new GameObject(name); o.transform.SetParent(root); o.transform.position=new Vector3(x,0,z);
            o.AddComponent<MeshFilter>().sharedMesh=art[name].mesh; var r=o.AddComponent<MeshRenderer>(); r.sharedMaterial=art[name].material;
            var b=new MaterialPropertyBlock(); b.SetVector("_Inst",new Vector4(team,0,0,0)); r.SetPropertyBlock(b);
        }
        if(lands) foreach(var land in pictured)
        {
            bool old=land==Land.Crossroads;
            var prefab=old?art.four.gameObject:AssetDatabase.LoadAssetAtPath<GameObject>(folder+"/Mapa-"+land+".prefab"); var soil=old?art.groundFour:AssetDatabase.LoadAssetAtPath<Material>(folder+"/Teren-"+land+".mat");
            var set=Set(prefab,soil,false);
            // Lawa na drogach zmienia miejsce, więc rysuje ją gra. Na podglądzie zostaje.
            foreach(var q in set.GetComponentsInChildren<MapProp>()) if(q.name.StartsWith("Wulkan-Lawa")) q.gameObject.SetActive(false);
            if(!old) Write("Minimapa-"+land,Shoot(90,Vector3.zero,TacticalMap.Span/2,192,192),192,192,true);
            Object.DestroyImmediate(set);
            set=Set(prefab,soil,true);
            for(int t=0;t<4;t++)
            {
                Building(set.transform,"Zamek-II",Battle.X(t),Battle.Z(t),t);
                for(int l=0;l<3;l++) Building(set.transform,"Koszary-I",Battle.GX(t,l),Battle.GZ(t,l),t);
                var c=new Camp(t); Building(set.transform,"Oboz",c.TentX,c.TentZ,4);
            }
            Write("Podglad-"+land,Shoot(58,Vector3.zero,23,640,320),640,320,false);
            if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-shots")>=0)
            {
                cam.transform.position=Vector3.zero-cam.transform.forward*120; cam.orthographicSize=30; cam.aspect=16/9f; Shots.Save(cam,1920,1080,"mapa-"+land);
            }
            Object.DestroyImmediate(set);
        }
        if(!missions) { Object.DestroyImmediate(cam.gameObject); AssetDatabase.SaveAssets(); return; }
        foreach(var m in Campaign.Missions)
        {
            var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(Missions+"/Mapa-"+m.id+".prefab"); var soil=AssetDatabase.LoadAssetAtPath<Material>(Missions+"/Teren-"+m.id+".mat");
            var set=Set(prefab,soil,false);
            Write("Minimapa-"+m.id,Shoot(90,Vector3.zero,TacticalMap.Span/2,192,192),192,192,true);
            Object.DestroyImmediate(set);
            set=Set(prefab,soil,true);
            for(int t=0;t<2;t++)
            {
                int s=t==0?-1:1;
                Building(set.transform,"Zamek-II",s*Roads.Home,0,t);
                for(int l=0;l<m.roads;l++) Building(set.transform,"Koszary-I",-s*Roads.GateX(m.roads,l),Roads.GateZ(m.roads,l),t);
            }
            Write("Podglad-"+m.id,Shoot(58,new Vector3(0,0,1),14,576,288),576,288,false);
            Object.DestroyImmediate(set);
        }
        // Tymczasowa plansza świata: trzy krainy zszyte postrzępioną granicą. Docelowy obrazek wystarczy podmienić pod tą samą nazwą.
        const int W=2048,H=1024,Part=960;
        var world=new Color32[W*H];
        string[] order={ "Pola","Bagno","Gory" };
        for(int k=0;k<3;k++)
        {
            var set=Set(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Kampania/Przyklad-"+order[k]+".prefab"),AssetDatabase.LoadAssetAtPath<Material>("Assets/Kampania/Baked/Teren-"+order[k]+".mat"),true);
            var px=Shoot(58,new Vector3(0,0,1),18,Part,H);
            Object.DestroyImmediate(set);
            int left=k*(W-Part)/2;
            float seam=left+(Part-(W-Part)/2)*.5f;
            for(int y=0;y<H;y++)
            {
                float edge=seam+(Noise(y*.012f+k*9,3)-.5f)*150+(Noise(y*.05f,k*7+1)-.5f)*44;
                for(int x=left;x<left+Part;x++)
                {
                    float a=k==0?1:Mathf.SmoothStep(0,1,(x-edge)/26+.5f);
                    if(a>0) world[y*W+x]=Color32.Lerp(world[y*W+x],px[y*Part+x-left],a);
                }
            }
        }
        for(int y=0;y<H;y++) for(int x=0;x<W;x++)
        {
            // Lekki pergamin i ciemniejsze brzegi, żeby punkty misji były czytelne.
            float u=x/(float)W*2-1,v=y/(float)H*2-1, d=Mathf.Clamp01(1-.45f*Mathf.Pow(Mathf.Max(Mathf.Abs(u),Mathf.Abs(v)),5));
            Color c=world[y*W+x]; c=Color.Lerp(c,new Color(.93f,.82f,.6f),.16f)*d; c.a=1; world[y*W+x]=c;
        }
        Write("Mapa-Swiata",world,W,H,false);
        Object.DestroyImmediate(cam.gameObject);
        AssetDatabase.SaveAssets();
    }
}
