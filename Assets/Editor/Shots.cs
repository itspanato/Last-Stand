using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

// Szybkie podglądy bez uruchamiania gry: arkusz modeli i cała mapa. Obrazy trafiają do folderu z argumentu -shots.
public static class Shots
{
    static string Folder
    {
        get
        {
            var a=System.Environment.GetCommandLineArgs();
            int i=System.Array.IndexOf(a,"-shots");
            string f=i<0 ? "Temp/Shots" : a[i+1];
            Directory.CreateDirectory(f);
            return f;
        }
    }
    public static void ImportAndShoot() { ModelImport.Import(); MapBuilder.Rebuild(); IconBaker.Bake(); }
    // Nowe modele bez przebudowy map: siatki, ikony i arkusz podglądu.
    public static void ImportAndIcons() { BattleChecks.Run(); Debug.Log("Battle checks passed"); ModelImport.Import(); IconBaker.Bake(); Models(); }
    public static void MapsOnly() { MapBuilder.Rebuild(); Maps(); }

    // Gra na Windows, która sama robi zdjęcia wszystkich ekranów i się zamyka.
    public static void Player()
    {
        // Własna nazwa z folderem kopii: testy nie dotykają zapisów zwykłej gry ani testów z innej kopii.
        Windows("Testy "+Path.GetFileName(Path.GetFullPath(".")),Path.Combine(Folder,"../player/LastStand.exe"),new[]{"LASTSTAND_SHOTS"},BuildOptions.Development);
    }
    public static void Windows(string preview,string path,string[] defines,BuildOptions options)
    {
        PrepareScene();
        PlayerSettings.bundleVersion="0.13.1";
        string name=PlayerSettings.productName;
        PlayerSettings.productName="Last Stand "+preview;
        PlayerSettings.SetScriptingBackend(UnityEditor.Build.NamedBuildTarget.Standalone,ScriptingImplementation.Mono2x);
        var o=new BuildPlayerOptions { scenes=new[]{"Assets/Prototype.unity"},target=BuildTarget.StandaloneWindows64,targetGroup=BuildTargetGroup.Standalone,
            locationPathName=path,extraScriptingDefines=defines,options=options };
        UnityEditor.Build.Reporting.BuildReport r;
        try { r=BuildPipeline.BuildPlayer(o); }
        finally { PlayerSettings.productName=name; }
        Debug.Log("Shot player "+r.summary.result);
        if(r.summary.result!=UnityEditor.Build.Reporting.BuildResult.Succeeded) EditorApplication.Exit(3);
    }
    public static void ImportAndPlayer() { ImportAndIcons(); HomelandChecks.Validate(); IconChecks.Run(); Debug.Log("Homelands passed"); Player(); }
    public static void BakeAndPlayer() { IconBaker.Bake(); IconChecks.Run(); PlayerSettings.bundleVersion="0.13.1"; Player(); }
    static void PrepareScene()
    {
        var p=AssetDatabase.LoadAssetAtPath<UnityEngine.Rendering.RenderPipelineAsset>("Assets/Settings/Mobile_RPAsset.asset");
        UnityEngine.Rendering.GraphicsSettings.defaultRenderPipeline=p;
        QualitySettings.renderPipeline=p;
    }

    static Camera Cam(float pitch,float size,Vector3 focus,Color back)
    {
        var cam=new GameObject("Kamera zdjęć").AddComponent<Camera>();
        cam.orthographic=true; cam.orthographicSize=size; cam.nearClipPlane=.1f; cam.farClipPlane=300;
        cam.transform.rotation=Quaternion.Euler(pitch,0,0);
        cam.transform.position=focus-cam.transform.forward*120;
        cam.clearFlags=CameraClearFlags.SolidColor; cam.backgroundColor=back;
        return cam;
    }
    public static void Save(Camera cam,int w,int h,string file)
    {
        var rt=new RenderTexture(w,h,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.sRGB) { antiAliasing=4 };
        cam.targetTexture=rt;
        Stage.Lens(cam);
        cam.Render();
        RenderTexture.active=rt;
        var t=new Texture2D(w,h,TextureFormat.RGB24,false);
        t.ReadPixels(new Rect(0,0,w,h),0,0); t.Apply();
        File.WriteAllBytes(Path.Combine(Folder,file+".png"),t.EncodeToPNG());
        RenderTexture.active=null; cam.targetTexture=null;
        Object.DestroyImmediate(rt); Object.DestroyImmediate(t);
    }

    public static void Models()
    {
        var art=GameArt.Load();
        var list=art.models.OrderBy(m=>m.mesh.bounds.size.magnitude).ToArray();
        var root=new GameObject("Arkusz");
        const int columns=13;
        for(int i=0;i<list.Length;i++)
        {
            var m=list[i];
            var o=new GameObject(m.name);
            o.transform.SetParent(root.transform);
            float s=2.1f/Mathf.Max(m.mesh.bounds.size.x,Mathf.Max(m.mesh.bounds.size.y,m.mesh.bounds.size.z));
            o.transform.localScale=Vector3.one*s;
            o.transform.position=new Vector3((i%columns)*2.7f,0,-(i/columns)*3.4f)-new Vector3(m.mesh.bounds.center.x,0,m.mesh.bounds.center.z)*s;
            o.AddComponent<MeshFilter>().sharedMesh=m.mesh;
            var r=o.AddComponent<MeshRenderer>(); r.sharedMaterial=m.material;
            var p=new MaterialPropertyBlock(); p.SetVector("_Inst",new Vector4(i%4,m.frames>0?m.walk:0,0,0)); r.SetPropertyBlock(p);
        }
        int rows=(list.Length+columns-1)/columns;
        float h=rows*3.4f*Mathf.Sin(50*Mathf.Deg2Rad)/2+1;
        var cam=Cam(50,h,new Vector3((columns-1)*1.35f,.6f,-(rows-1)*1.7f),new Color(.55f,.72f,.4f));
        float wide=columns*2.7f/2+.3f;
        Save(cam,1950,(int)(1950*h/wide),"modele");
        Debug.Log("Arkusz: "+string.Join(", ",list.Select(m=>m.name)));
        Object.DestroyImmediate(cam.gameObject); Object.DestroyImmediate(root);
    }
    public static void Maps()
    {
        var art=GameArt.Load();
        foreach(bool four in new[]{true,false})
        {
            var map=Object.Instantiate(four?art.four:art.duel);
            var g=new GameObject("Teren"); g.AddComponent<MeshFilter>().sharedMesh=art.ground;
            g.AddComponent<MeshRenderer>().sharedMaterial=four?art.groundFour:art.groundDuel;
            var stage=new GameObject("Cienie");
            foreach(var p in map.GetComponentsInChildren<MapProp>())
            {
                if(p.team>=0 || p.shadow<=0) { if(p.team>=0) Tint(p); if(p.shadow<=0) continue; }
                float r=p.shadow*p.transform.lossyScale.x;
                var s=new GameObject("c"); s.transform.SetParent(stage.transform);
                s.transform.position=p.transform.position+new Vector3(r*.34f,.018f-p.transform.position.y,-r*.16f);
                s.transform.localScale=new Vector3(r*1.18f,1,r*.8f);
                s.AddComponent<MeshFilter>().sharedMesh=art.disc; s.AddComponent<MeshRenderer>().sharedMaterial=art.shadow;
            }
            if(four)
                for(int t=0;t<4;t++)
                {
                    Fake(art,"Zamek-"+new[]{"I","II","III","IV"}[t],Battle.X(t),Battle.Z(t),t,stage.transform);
                    for(int l=0;l<3;l++) Fake(art,"Koszary-"+new[]{"I","II","III","IV"}[(l+t)%4],Battle.GX(t,l),Battle.GZ(t,l),t,stage.transform);
                }
            string n=four?"mapa":"pojedynek";
            var cam=Cam(58,34,Vector3.zero,Color.black); Save(cam,2400,1350,n+"-calosc"); Object.DestroyImmediate(cam.gameObject);
            cam=Cam(58,13,four?new Vector3(-15,0,-15):new Vector3(-8,0,0),Color.black); Save(cam,2400,1080,n+"-baza"); Object.DestroyImmediate(cam.gameObject);
            cam=Cam(58,13,Vector3.zero,Color.black); Save(cam,2400,1080,n+"-srodek"); Object.DestroyImmediate(cam.gameObject);
            Object.DestroyImmediate(map.gameObject); Object.DestroyImmediate(g); Object.DestroyImmediate(stage);
        }
    }
    static void Tint(MapProp p) { var b=new MaterialPropertyBlock(); b.SetVector("_Inst",new Vector4(p.team,0,0,0)); p.GetComponent<MeshRenderer>().SetPropertyBlock(b); }
    static void Fake(GameArt art,string name,float x,float z,int team,Transform parent)
    {
        var o=new GameObject(name); o.transform.SetParent(parent); o.transform.position=new Vector3(x,0,z);
        o.AddComponent<MeshFilter>().sharedMesh=art[name].mesh; o.AddComponent<MeshRenderer>().sharedMaterial=art[name].material;
        o.AddComponent<MapProp>().team=team; Tint(o.GetComponent<MapProp>());
    }
}
