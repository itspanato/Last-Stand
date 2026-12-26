using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

// Assets/Models/*.json z Blendera → siatki, kości w teksturach, prefaby i wpis w Resources/GameArt.asset.
public static class ModelImport
{
    [System.Serializable] class Data
    {
        public string name;
        public float[] v,n,h,w,frames;
        public int[] m,t,b,mats;
        public string[] names;
        public int bones,walk,hit;
    }
    const string Source="Assets/Models", Output="Assets/Map/Baked", Prefabs="Assets/Map/Prefabs", ArtPath="Assets/Resources/GameArt.asset";
    // Kolumny 0–4 palety to barwy: niebiescy, czerwoni, złoci, zieloni, niczyje.
    static readonly string[] Teams={
        "183973 2360bf 408af2","84201f d0392f ff6a55","a65410 ee9417 ffc13d","0f6b43 1fae68 4fdc92","8d8a86 d9d3c8 fbf7ee" };
    // Promień cienia elementów mapy; 0 oznacza brak cienia.
    static float Shade(string name,Bounds b)
    {
        if(name.StartsWith("Most") || name.StartsWith("Trawa") || name.StartsWith("Kwiaty") || name.StartsWith("Lilie") || name.StartsWith("Ruiny") || name=="Pole" || name.StartsWith("Ziemia") || name.StartsWith("Plama") || name=="Mlyn-Smigla") return 0;
        return Mathf.Max(b.extents.x,b.extents.z)*(name.StartsWith("Gora")?.9f:name=="Plot"?.55f:1.02f);
    }

    public static GameArt Art()
    {
        Directory.CreateDirectory("Assets/Resources");
        var art=AssetDatabase.LoadAssetAtPath<GameArt>(ArtPath);
        if(!art) AssetDatabase.CreateAsset(art=ScriptableObject.CreateInstance<GameArt>(),ArtPath);
        return art;
    }
    static T Store<T>(T made,string path) where T:Object
    {
        var old=AssetDatabase.LoadAssetAtPath<T>(path);
        if(!old) { AssetDatabase.CreateAsset(made,path); return made; }
        EditorUtility.CopySerialized(made,old);
        // Bez tego zdjęcia robione zaraz po imporcie pokazują starą siatkę.
        if(old is Mesh mesh) { mesh.MarkModified(); mesh.UploadMeshData(false); }
        Object.DestroyImmediate(made);
        EditorUtility.SetDirty(old);
        return old;
    }
    static Material Mat(string shader,string name)
    {
        var s=Shader.Find(shader);
        if(!s || ShaderUtil.ShaderHasError(s)) throw new System.Exception("Shader "+shader);
        return Store(new Material(s) { name=name, enableInstancing=true },Output+"/"+name+".mat");
    }

    [MenuItem("Last Stand/Assety/Importuj modele")]
    public static void Import()
    {
        Directory.CreateDirectory(Output);
        Directory.CreateDirectory(Prefabs);
        AssetDatabase.Refresh();
        var art=Art();
        var files=Directory.GetFiles(Source,"*.json").OrderBy(f=>f,System.StringComparer.Ordinal).ToArray();
        var all=files.Select(f=>JsonUtility.FromJson<Data>(File.ReadAllText(f))).ToArray();

        // Barwy zachowują stare miejsca w palecie, a nowe trafiają na koniec. Dzięki temu dawne siatki się nie zmieniają.
        var colors=new List<string>();
        var known=AssetDatabase.LoadAssetAtPath<Texture2D>(Output+"/Paleta.asset");
        if(known && known.isReadable)
            for(int c=5;c<known.width;c++)
                colors.Add(string.Join(",",Enumerable.Range(0,3).Select(k=>(Color32)known.GetPixel(c,k)).SelectMany(q=>new[]{ q.r,q.g,q.b })));
        foreach(var d in all)
            for(int i=0;i<d.names.Length;i++)
            {
                if(d.names[i]=="Team") continue;
                string key=string.Join(",",d.mats.Skip(i*9).Take(9));
                if(!colors.Contains(key)) colors.Add(key);
            }
        var palette=new Texture2D(colors.Count+5,3,TextureFormat.RGBA32,false,false) { name="Paleta",filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp };
        for(int c=0;c<5;c++)
            for(int k=0;k<3;k++)
            {
                int hex=System.Convert.ToInt32(Teams[c].Split(' ')[k],16);
                palette.SetPixel(c,k,new Color32((byte)(hex>>16),(byte)(hex>>8),(byte)hex,255));
            }
        for(int c=0;c<colors.Count;c++)
        {
            var v=colors[c].Split(',').Select(byte.Parse).ToArray();
            for(int k=0;k<3;k++) palette.SetPixel(c+5,k,new Color32(v[k*3],v[k*3+1],v[k*3+2],255));
        }
        palette.Apply(false);
        palette=Store(palette,Output+"/Paleta.asset");
        var solid=Mat("LastStand/Toon","Modele");
        solid.SetTexture("_Palette",palette);
        solid.SetVector("_Inst",new Vector4(4,0,0,0));

        var models=new List<GameArt.Model>();
        for(int i=0;i<all.Length;i++)
        {
            var d=all[i];
            string name=Path.GetFileNameWithoutExtension(files[i]);
            var mesh=Store(Build(d,name,colors),Output+"/"+name+".asset");
            var model=new GameArt.Model { name=name,mesh=mesh,material=solid,walk=d.walk,hit=d.hit };
            if(d.bones>0)
            {
                int width=d.bones*3, rows=d.frames.Length/(width*4);
                var anim=new Texture2D(width,rows,TextureFormat.RGBAHalf,false,true) { name=name+"-ruch",filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp };
                var half=new ushort[d.frames.Length];
                for(int k=0;k<half.Length;k++) half[k]=Mathf.FloatToHalf(d.frames[k]);
                anim.SetPixelData(half,0);
                anim.Apply(false);
                anim=Store(anim,Output+"/"+name+"-ruch.asset");
                var mat=Mat("LastStand/Toon",name);
                mat.EnableKeyword("_BONES");
                mat.SetTexture("_Palette",palette);
                mat.SetTexture("_Anim",anim);
                mat.SetVector("_Inst",Vector4.zero);
                model.material=mat;
                model.frames=rows;
            }
            models.Add(model);
            string prefab=Prefabs+"/"+name+".prefab";
            if(!name.StartsWith("Ikona") && d.bones==0 && !File.Exists(prefab))
            {
                var go=new GameObject(name);
                go.AddComponent<MeshFilter>().sharedMesh=mesh;
                var r=go.AddComponent<MeshRenderer>();
                r.sharedMaterial=solid;
                r.shadowCastingMode=ShadowCastingMode.Off;
                go.AddComponent<MapProp>().shadow=Shade(name,mesh.bounds);
                PrefabUtility.SaveAsPrefabAsset(go,prefab);
                Object.DestroyImmediate(go);
            }
        }
        art.models=models.ToArray();
        art.disc=Store(Disc(),Output+"/Krag.asset");
        art.ground=Store(Quad(),Output+"/Teren.asset");
        art.shadow=Mat("LastStand/Shadow","Cien");
        art.marks=Mat("LastStand/Flat","Znaki");
        art.overlay=Mat("LastStand/Flat","Paski");
        art.overlay.SetFloat("_Test",(float)CompareFunction.Always);
        art.overlay.renderQueue=3010;
        art.Forget();
        EditorUtility.SetDirty(art);
        AssetDatabase.SaveAssets();
        Debug.Log($"Modele: {models.Count}, kolory: {colors.Count}, trójkąty z konturem: {models.Sum(m=>(int)m.mesh.GetIndexCount(0)/3)}");
    }

    static Mesh Build(Data d,string name,List<string> colors)
    {
        int n=d.w.Length;
        var look=new int[d.names.Length];
        for(int i=0;i<look.Length;i++)
            look[i]=d.names[i]=="Team" ? 0 : 1+colors.IndexOf(string.Join(",",d.mats.Skip(i*9).Take(9)));
        var v=new List<Vector3>(n*2);
        var norm=new List<Vector3>(n*2);
        var uv=new List<Vector4>(n*2);
        for(int i=0;i<n;i++)
        {
            v.Add(new Vector3(d.v[i*3],d.v[i*3+1],d.v[i*3+2]));
            norm.Add(new Vector3(d.n[i*3],d.n[i*3+1],d.n[i*3+2]));
            // Znacznik mniejszy od połowy nie jest konturem: to materiał, który gaśnie razem z maną.
            uv.Add(new Vector4(look[d.m[i]],d.b[i],0,d.names[d.m[i]]=="Blask"?.25f:0));
        }
        // Kontur: wspólne wierzchołki według miejsca i kości, bo kolor nie ma w nim znaczenia.
        var tris=new List<int>(d.t);
        var hull=new Dictionary<(Vector3,Vector3,int,float),int>();
        var map=new int[n];
        for(int i=0;i<n;i++)
        {
            if(d.w[i]<=0) continue;
            var key=(v[i],new Vector3(d.h[i*3],d.h[i*3+1],d.h[i*3+2]),d.b[i],d.w[i]);
            if(!hull.TryGetValue(key,out map[i]))
            {
                hull[key]=map[i]=v.Count;
                v.Add(v[i]);
                norm.Add(key.Item2);
                uv.Add(new Vector4(1,d.b[i],d.w[i],1));
            }
        }
        for(int f=0;f<d.t.Length;f+=3)
        {
            int a=d.t[f],b=d.t[f+1],c=d.t[f+2];
            if(d.w[a]<=0) continue;
            tris.Add(map[a]); tris.Add(map[c]); tris.Add(map[b]);
        }
        var mesh=new Mesh { name=name,indexFormat=v.Count>65000?IndexFormat.UInt32:IndexFormat.UInt16 };
        mesh.SetVertices(v);
        mesh.SetNormals(norm);
        mesh.SetUVs(0,uv);
        mesh.SetTriangles(tris,0);
        mesh.RecalculateBounds();
        MeshUtility.Optimize(mesh);
        return mesh;
    }

    static Mesh Disc()
    {
        const int n=20;
        var v=new Vector3[n+1];
        var t=new int[n*3];
        for(int i=0;i<n;i++)
        {
            float a=i*2*Mathf.PI/n;
            v[i+1]=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));
            t[i*3]=0; t[i*3+1]=(i+1)%n+1; t[i*3+2]=i+1;
        }
        return new Mesh { name="Krag",vertices=v,triangles=t };
    }
    static Mesh Quad()
    {
        float w=GameArt.Width/2,d=GameArt.Depth/2;
        return new Mesh { name="Teren",vertices=new[]{new Vector3(-w,0,-d),new Vector3(-w,0,d),new Vector3(w,0,d),new Vector3(w,0,-d)},
            uv=new[]{Vector2.zero,Vector2.up,Vector2.one,Vector2.right},triangles=new[]{0,1,2,0,2,3} };
    }
}
