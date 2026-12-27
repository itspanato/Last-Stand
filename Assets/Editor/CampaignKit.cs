using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

// Zestawy do map kampanii: góry, bagna i pola. Modele z Art/Blender/Kampania mają własną paletę i materiał,
// więc GameArt.asset i siatki bitwy pozostają bez zmian, a do gry trafią dopiero mapy, które ich użyją.
public static class CampaignKit
{
    [System.Serializable] class Data { public float[] v,n,h,w; public int[] m,t,mats; public string[] names; }
    const string Root="Assets/Kampania", Output=Root+"/Baked", Prefabs=Root+"/Prefabs";
    public static readonly string[] Lands={ "Gory","Bagno","Pola" };
    static readonly string[] Teams={ "183973 2360bf 408af2","84201f d0392f ff6a55","a65410 ee9417 ffc13d","0f6b43 1fae68 4fdc92","8d8a86 d9d3c8 fbf7ee" };

    // Leżące na ziemi nie rzucają cienia.
    static readonly HashSet<string> Flat=new HashSet<string> { "Gory-Zaspa","Gory-Szarotki","Gory-Tory","Gory-Most-Kamienny","Bagno-Lilie","Bagno-Oczko","Bagno-Oczko-Male","Bagno-Bable","Bagno-Most",
        "Pola-Zboze","Pola-Zniwa","Pola-Slonecznik","Pola-Kapusta","Pola-Zaorane","Pola-Dynie","Pola-Winnica","Pola-Maki","Pola-Trawa","Gory-Brama-Skalna",
        "Kopalnia-Trawa","Pustynia-Trawa","Pustynia-Wydma-A","Pustynia-Wydma-B","Wulkan-Lawa","Wulkan-Szczelina-A","Wulkan-Szczelina-B","Wulkan-Paproc",
        "Rozdarcie-Otchlan","Rozdarcie-Szczelina-A","Rozdarcie-Szczelina-B","Rozdarcie-Trawa",
        "Sniezyca-Zaspa-A","Sniezyca-Zaspa-B","Sniezyca-Kry","Sniezyca-Trawa" };
    static float Shade(string name,Bounds b)
    {
        if(Flat.Contains(name)) return 0;
        float wide=Mathf.Max(b.extents.x,b.extents.z), thin=Mathf.Min(b.extents.x,b.extents.z);
        // Długi, wąski element dostaje mniejsze koło, żeby cień nie wystawał daleko przed niego.
        return Mathf.Min(wide,thin*1.7f)*(name.StartsWith("Gory-Szczyt") || name=="Gory-Grzbiet"?.8f:name.Contains("-Rog")?.6f:1);
    }

    static T Store<T>(T made,string path) where T:Object
    {
        var old=AssetDatabase.LoadAssetAtPath<T>(path);
        if(!old) { AssetDatabase.CreateAsset(made,path); return made; }
        EditorUtility.CopySerialized(made,old);
        if(old is Mesh mesh) { mesh.MarkModified(); mesh.UploadMeshData(false); }
        Object.DestroyImmediate(made);
        EditorUtility.SetDirty(old);
        return old;
    }
    static Color32 Hex(string s) { int h=System.Convert.ToInt32(s,16); return new Color32((byte)(h>>16),(byte)(h>>8),(byte)h,255); }

    [MenuItem("Last Stand/Kampania/Importuj modele")]
    public static void Import()
    {
        Directory.CreateDirectory(Output); Directory.CreateDirectory(Prefabs);
        AssetDatabase.Refresh();
        var files=Directory.GetFiles(Root+"/Models","*.json").OrderBy(f=>f,System.StringComparer.Ordinal).ToArray();
        var all=files.Select(f=>JsonUtility.FromJson<Data>(File.ReadAllText(f))).ToArray();
        var colors=new List<string>();
        string Key(Data d,int i) => string.Join(",",d.mats.Skip(i*9).Take(9));
        // Barwy map Last Stand idą na koniec palety, żeby siatki gór, bagien i pól się nie zmieniały.
        bool Late(int i) => Path.GetFileName(files[i]).StartsWith("Kopalnia-") || Path.GetFileName(files[i]).StartsWith("Pustynia-") || Path.GetFileName(files[i]).StartsWith("Wulkan-");
        // Każda następna kraina idzie jeszcze dalej, z tego samego powodu.
        bool Last(int i) => Path.GetFileName(files[i]).StartsWith("Rozdarcie-");
        bool Snow(int i) => Path.GetFileName(files[i]).StartsWith("Sniezyca-");
        foreach(var d in all.Where((_,i)=>!Late(i) && !Last(i) && !Snow(i)).Concat(all.Where((_,i)=>Late(i))).Concat(all.Where((_,i)=>Last(i))).Concat(all.Where((_,i)=>Snow(i)))) for(int i=0;i<d.names.Length;i++) if(d.names[i]!="Team" && !colors.Contains(Key(d,i))) colors.Add(Key(d,i));
        // Kolumny 0–4 to barwy stron, tak samo jak w głównej palecie.
        var palette=new Texture2D(colors.Count+5,3,TextureFormat.RGBA32,false,false) { name="Paleta-Kampania",filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp };
        for(int k=0;k<3;k++)
        {
            for(int c=0;c<5;c++) palette.SetPixel(c,k,Hex(Teams[c].Split(' ')[k]));
            for(int c=0;c<colors.Count;c++) { var v=colors[c].Split(',').Select(byte.Parse).ToArray(); palette.SetPixel(c+5,k,new Color32(v[k*3],v[k*3+1],v[k*3+2],255)); }
        }
        palette.Apply(false);
        palette=Store(palette,Output+"/Paleta-Kampania.asset");
        var solid=Store(new Material(Shader.Find("LastStand/Toon")) { name="Kampania",enableInstancing=true },Output+"/Kampania.mat");
        solid.SetTexture("_Palette",palette); solid.SetVector("_Inst",new Vector4(4,0,0,0));

        long triangles=0;
        for(int i=0;i<all.Length;i++)
        {
            string name=Path.GetFileNameWithoutExtension(files[i]),prefab=Prefabs+"/"+name+".prefab";
            var d=all[i];
            var look=new int[d.names.Length];
            for(int k=0;k<look.Length;k++) look[k]=d.names[k]=="Team"?0:1+colors.IndexOf(Key(d,k));
            var mesh=Store(Build(d,name,look),Output+"/"+name+".asset");
            triangles+=mesh.GetIndexCount(0)/3;
            // Istniejący prefab dostaje nową siatkę i cień, a zachowuje GUID i miejsca na mapach.
            var go=File.Exists(prefab)?PrefabUtility.LoadPrefabContents(prefab):new GameObject(name,typeof(MeshFilter),typeof(MeshRenderer),typeof(MapProp));
            go.GetComponent<MeshFilter>().sharedMesh=mesh;
            var r=go.GetComponent<MeshRenderer>(); r.sharedMaterial=solid; r.shadowCastingMode=ShadowCastingMode.Off;
            go.GetComponent<MapProp>().shadow=Shade(name,mesh.bounds);
            bool loaded=File.Exists(prefab);
            PrefabUtility.SaveAsPrefabAsset(go,prefab);
            if(loaded) PrefabUtility.UnloadPrefabContents(go); else Object.DestroyImmediate(go);
        }
        EditorUtility.SetDirty(solid); AssetDatabase.SaveAssets();
        Debug.Log($"Kampania: modele {all.Length}, barwy {colors.Count}, trójkąty z konturem {triangles}");
    }

    // Układ danych jak w ModelImport.Build: ściany, a po nich odwrócona powłoka konturu ze wspólnymi wierzchołkami.
    static Mesh Build(Data d,string name,int[] look)
    {
        int n=d.w.Length;
        var v=new List<Vector3>(n*2); var norm=new List<Vector3>(n*2); var uv=new List<Vector4>(n*2);
        Vector3 At(float[] a,int i) => new Vector3(a[i*3],a[i*3+1],a[i*3+2]);
        for(int i=0;i<n;i++) { v.Add(At(d.v,i)); norm.Add(At(d.n,i)); uv.Add(new Vector4(look[d.m[i]],0,0,0)); }
        var tris=new List<int>(d.t); var hull=new Dictionary<(Vector3,Vector3,float),int>(); var map=new int[n];
        for(int i=0;i<n;i++)
        {
            if(d.w[i]<=0) continue;
            var key=(v[i],At(d.h,i),d.w[i]);
            if(hull.TryGetValue(key,out map[i])) continue;
            hull[key]=map[i]=v.Count;
            v.Add(v[i]); norm.Add(key.Item2); uv.Add(new Vector4(1,0,d.w[i],1));
        }
        for(int f=0;f<d.t.Length;f+=3)
            if(d.w[d.t[f]]>0) { tris.Add(map[d.t[f]]); tris.Add(map[d.t[f+2]]); tris.Add(map[d.t[f+1]]); }
        var mesh=new Mesh { name=name,indexFormat=v.Count>65000?IndexFormat.UInt32:IndexFormat.UInt16 };
        mesh.SetVertices(v); mesh.SetNormals(norm); mesh.SetUVs(0,uv); mesh.SetTriangles(tris,0);
        mesh.RecalculateBounds(); MeshUtility.Optimize(mesh);
        return mesh;
    }

    // ── Barwy podłoża ───────────────────────────────────────────────────
    public static void Dress(Material m,string land)
    {
        void C(string key,int r,int g,int b,float a=1) => m.SetColor(key,new Color(r/255f,g/255f,b/255f,a));
        m.SetTexture("_Grain",AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Resources/LandGrain.png"));
        if(land=="Gory")
        {
            C("_SoilDark",74,102,70); C("_SoilLight",150,164,112); C("_Speck",92,96,84,.8f); m.SetFloat("_Crack",.3f);
            C("_PatchDark",168,192,214); C("_PatchLight",236,243,247); m.SetFloat("_PatchLevel",.4f); m.SetFloat("_PatchSoft",.025f);
            C("_RoadDark",126,118,112); C("_RoadLight",208,194,170); m.SetFloat("_RoadCrack",.55f);
            C("_PaveDark",92,96,108); C("_PaveLight",188,192,196);
            C("_Bank",74,82,92); C("_Foam",232,249,255); C("_Pool",112,204,222); C("_Deep",38,118,164); m.SetFloat("_Flow",1);
        }
        else if(land=="Bagno")
        {
            C("_SoilDark",56,72,48); C("_SoilLight",124,136,74); C("_Speck",96,110,48,1); m.SetFloat("_Crack",.12f);
            C("_PatchDark",58,48,38); C("_PatchLight",50,82,76); m.SetFloat("_PatchLevel",.37f); m.SetFloat("_PatchSoft",.03f);
            C("_RoadDark",92,72,56); C("_RoadLight",168,140,102); m.SetFloat("_RoadCrack",.2f);
            C("_PaveDark",70,76,66); C("_PaveLight",150,156,136);
            C("_Bank",48,42,34); C("_Foam",146,168,110); C("_Pool",86,124,92); C("_Deep",34,70,70); m.SetFloat("_Flow",.25f);
        }
        else if(land=="Kopalnia")
        {
            C("_SoilDark",112,104,52); C("_SoilLight",186,162,84); C("_Speck",156,82,36,.9f); m.SetFloat("_Crack",.18f);
            C("_PatchDark",124,104,88); C("_PatchLight",172,150,126); m.SetFloat("_PatchLevel",.36f); m.SetFloat("_PatchSoft",.05f);
            C("_RoadDark",128,94,70); C("_RoadLight",214,174,124); m.SetFloat("_RoadCrack",.35f);
            C("_PaveDark",100,90,88); C("_PaveLight",192,178,160);
            C("_Bank",96,70,48); C("_Foam",214,242,228); C("_Pool",92,192,176); C("_Deep",28,110,120); m.SetFloat("_Flow",.4f);
        }
        else if(land=="Pustynia")
        {
            C("_SoilDark",212,158,90); C("_SoilLight",246,210,136); C("_Speck",186,122,66,.7f); m.SetFloat("_Crack",.1f);
            C("_PatchDark",226,180,108); C("_PatchLight",252,226,166); m.SetFloat("_PatchLevel",.38f); m.SetFloat("_PatchSoft",.2f);
            C("_RoadDark",166,106,66); C("_RoadLight",222,164,106); m.SetFloat("_RoadCrack",.3f);
            C("_PaveDark",146,108,80); C("_PaveLight",232,206,164);
            C("_Bank",112,136,58); C("_Foam",228,250,230); C("_Pool",84,206,190); C("_Deep",24,132,160); m.SetFloat("_Flow",.6f);
        }
        else if(land=="Wulkan")
        {
            C("_SoilDark",56,48,56); C("_SoilLight",108,94,96); C("_Speck",158,72,40,.7f); m.SetFloat("_Crack",.75f);
            C("_PatchDark",44,38,46); C("_PatchLight",74,66,74); m.SetFloat("_PatchLevel",.36f); m.SetFloat("_PatchSoft",.06f);
            C("_RoadDark",120,102,96); C("_RoadLight",184,162,144); m.SetFloat("_RoadCrack",.5f);
            C("_PaveDark",74,66,78); C("_PaveLight",158,146,150);
            C("_Bank",38,26,28); C("_Foam",255,206,84); C("_Pool",255,128,34); C("_Deep",206,52,18); m.SetFloat("_Flow",1);
        }
        else if(land=="Rozdarcie")
        {
            C("_SoilDark",78,72,104); C("_SoilLight",134,126,158); C("_Speck",176,84,190,.6f); m.SetFloat("_Crack",.85f);
            C("_PatchDark",58,50,84); C("_PatchLight",102,88,132); m.SetFloat("_PatchLevel",.37f); m.SetFloat("_PatchSoft",.05f);
            C("_RoadDark",140,124,134); C("_RoadLight",212,196,196); m.SetFloat("_RoadCrack",.8f);
            C("_PaveDark",96,88,112); C("_PaveLight",190,182,200);
            C("_Bank",34,24,46); C("_Foam",232,140,255); C("_Pool",122,38,176); C("_Deep",26,12,44); m.SetFloat("_Flow",.35f);
        }
        else if(land=="Sniezyca")
        {
            C("_SoilDark",158,182,208); C("_SoilLight",236,243,250); C("_Speck",120,140,168,.5f); m.SetFloat("_Crack",.08f);
            C("_PatchDark",128,156,190); C("_PatchLight",206,222,238); m.SetFloat("_PatchLevel",.38f); m.SetFloat("_PatchSoft",.16f);
            C("_RoadDark",128,120,130); C("_RoadLight",196,190,196); m.SetFloat("_RoadCrack",.25f);
            C("_PaveDark",92,102,124); C("_PaveLight",182,194,210);
            C("_Bank",120,146,178); C("_Foam",240,250,255); C("_Pool",204,232,244); C("_Deep",134,186,217); m.SetFloat("_Flow",0);
        }
        else
        {
            C("_SoilDark",104,140,54); C("_SoilLight",190,202,88); C("_Speck",120,98,40,.9f); m.SetFloat("_Crack",0);
            C("_PatchDark",186,176,82); C("_PatchLight",222,198,104); m.SetFloat("_PatchLevel",.33f); m.SetFloat("_PatchSoft",.22f); m.SetFloat("_Plots",1);
            C("_RoadDark",178,128,76); C("_RoadLight",246,208,146); m.SetFloat("_RoadCrack",.05f);
            C("_PaveDark",150,122,92); C("_PaveLight",222,208,184);
            C("_Bank",108,100,50); C("_Foam",230,250,236); C("_Pool",92,202,190); C("_Deep",34,140,164); m.SetFloat("_Flow",1);
        }
        EditorUtility.SetDirty(m);
    }

    // ── Sprawdzenie i zdjęcia ───────────────────────────────────────────
    static void Check(bool ok,string label) { if(!ok) throw new System.InvalidOperationException("Kampania: "+label); }
    [MenuItem("Last Stand/Kampania/Sprawdź zestawy")]
    public static void Validate()
    {
        foreach(string s in new[]{"LastStand/CampaignGround","LastStand/Toon"}) { var sh=Shader.Find(s); Check(sh && !ShaderUtil.ShaderHasError(sh),"shader "+s); }
        var names=Directory.GetFiles(Root+"/Models","*.json").Select(Path.GetFileNameWithoutExtension).ToArray();
        foreach(string land in Lands) Check(names.Count(n=>n.StartsWith(land+"-"))>=20,"za mało modeli "+land);
        foreach(string n in names)
        {
            var go=AssetDatabase.LoadAssetAtPath<GameObject>(Prefabs+"/"+n+".prefab");
            Check(go && go.GetComponent<MapProp>() && go.GetComponent<MapProp>().team==-1,"prefab "+n);
            var mesh=go.GetComponent<MeshFilter>().sharedMesh; var mat=go.GetComponent<MeshRenderer>().sharedMaterial;
            Check(mesh && mesh.vertexCount>0 && mesh.bounds.min.y>-.8f,"siatka "+n);
            Check(mesh.GetIndexCount(0)/3<12000,"za ciężka siatka "+n);
            Check(mat && mat.enableInstancing && mat.GetTexture("_Palette"),"materiał "+n);
            int columns=mat.GetTexture("_Palette").width; var uv=new List<Vector4>(); mesh.GetUVs(0,uv);
            Check(uv.All(u=>u.x+4<columns),"barwa spoza palety "+n);
        }
        foreach(string land in Lands)
        {
            var map=AssetDatabase.LoadAssetAtPath<GameObject>(Root+"/Przyklad-"+land+".prefab");
            Check(map && map.GetComponent<MapLayout>() && map.GetComponentsInChildren<MapProp>().All(p=>p.GetComponent<MeshFilter>().sharedMesh),"przykład "+land);
            var m=AssetDatabase.LoadAssetAtPath<Material>(Output+"/Teren-"+land+".mat");
            Check(m && m.shader.name=="LastStand/CampaignGround" && m.GetTexture("_Field") && m.GetTexture("_Grain"),"podłoże "+land);
        }
        Debug.Log("Campaign kit checks passed: "+names.Length);
    }

    // -executeMethod CampaignKit.Run -shots <katalog> -quit
    public static void Run() { Import(); MapBuilder.CampaignSamples(); Validate(); Pictures(); }
    public static void Pictures()
    {
        var pipeline=AssetDatabase.LoadAssetAtPath<RenderPipelineAsset>("Assets/Settings/Mobile_RPAsset.asset");
        GraphicsSettings.defaultRenderPipeline=pipeline; QualitySettings.renderPipeline=pipeline;
        UnityEditor.SceneManagement.EditorSceneManager.NewScene(UnityEditor.SceneManagement.NewSceneSetup.EmptyScene);
        var art=GameArt.Load();
        var cam=new GameObject("Kamera").AddComponent<Camera>();
        cam.orthographic=true; cam.nearClipPlane=.1f; cam.farClipPlane=300; cam.transform.rotation=Quaternion.Euler(58,0,0);
        cam.clearFlags=CameraClearFlags.SolidColor;
        void Shoot(string file,Vector3 aim,float size,int w,int h) { cam.orthographicSize=size; cam.aspect=w/(float)h; cam.transform.position=aim-cam.transform.forward*120; Shots.Save(cam,w,h,file); }
        GameObject Ground(string land)
        {
            var g=new GameObject("Teren"); g.AddComponent<MeshFilter>().sharedMesh=art.ground;
            g.AddComponent<MeshRenderer>().sharedMaterial=AssetDatabase.LoadAssetAtPath<Material>(Output+"/Teren-"+land+".mat"); return g;
        }
        void Shadows(Transform root)
        {
            var soft=new MaterialPropertyBlock(); soft.SetVector("_Inst",new Vector4(1,0,0,0));
            foreach(var p in root.GetComponentsInChildren<MapProp>())
            {
                if(p.shadow<=0) continue;
                float r=p.shadow*p.transform.lossyScale.x;
                var s=new GameObject("Cień"); s.transform.SetParent(root);
                s.transform.position=new Vector3(p.transform.position.x+r*.34f,.018f,p.transform.position.z-r*.16f); s.transform.localScale=new Vector3(r*1.18f,1,r*.8f);
                s.AddComponent<MeshFilter>().sharedMesh=art.disc; var k=s.AddComponent<MeshRenderer>(); k.sharedMaterial=art.shadow; k.SetPropertyBlock(soft);
            }
        }
        foreach(string land in Lands)
        {
            var ground=Ground(land);
            var map=Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(Root+"/Przyklad-"+land+".prefab"));
            Shadows(map.transform);
            Shoot(land+"-mapa",Vector3.zero,22,2048,1536);
            Shoot(land+"-kadr",MapBuilder.CampaignFocus(land),10.5f,1920,1200);
            Object.DestroyImmediate(map); Object.DestroyImmediate(ground);
        }
        // Arkusz: każdy model na neutralnym tle, w jednej skali na zestaw.
        cam.backgroundColor=new Color(.47f,.6f,.33f);
        foreach(string land in Lands)
        {
            var root=new GameObject("Arkusz").transform;
            var list=Directory.GetFiles(Prefabs,land+"-*.prefab").Select(f=>AssetDatabase.LoadAssetAtPath<GameObject>(f.Replace('\\','/')))
                .OrderByDescending(g=>{ var b=g.GetComponent<MeshFilter>().sharedMesh.bounds.size; return b.x*(b.z+b.y); }).ToArray();
            // Wiersze o wspólnej szerokości: elementy układane jeden za drugim.
            const float wide=34; float x=0,z=0,deep=0; var spots=new List<(GameObject,float,float,float)>(); int row=0; var rows=new List<float>();
            foreach(var g in list)
            {
                var b=g.GetComponent<MeshFilter>().sharedMesh.bounds; float w=b.size.x+.9f,d=b.size.z+b.size.y*.62f+.9f;
                if(x+w>wide) { rows.Add(x); z-=deep; x=deep=0; row++; }
                deep=Mathf.Max(deep,d); spots.Add((g,x+w/2-b.center.x,z,row)); x+=w;
            }
            rows.Add(x); z-=deep;
            foreach(var (g,a,c,r) in spots)
            {
                var b=g.GetComponent<MeshFilter>().sharedMesh.bounds; float line=spots.Where(s=>s.Item4==r).Max(s=>{ var q=s.Item1.GetComponent<MeshFilter>().sharedMesh.bounds; return q.size.z+q.size.y*.62f; });
                var o=Object.Instantiate(g,new Vector3(a-rows[(int)r]/2,0,c-line-b.min.z),Quaternion.identity,root);
            }
            Shadows(root);
            float half=-z*Mathf.Sin(58*Mathf.Deg2Rad)/2+.5f; int pixels=2048;
            Shoot(land+"-zestaw",new Vector3(0,0,z/2+.2f),half,pixels,Mathf.RoundToInt(pixels*half/(wide/2+.3f)));
            Object.DestroyImmediate(root.gameObject);
        }
        Object.DestroyImmediate(cam.gameObject);
    }
}
