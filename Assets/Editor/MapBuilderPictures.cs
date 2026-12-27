using System.IO;
using UnityEditor;
using UnityEngine;

// Obrazki map: minimapa w bitwie i podgląd na karcie wyboru mapy.
public static partial class MapBuilder
{
    // Zamieć na karcie wyboru: widać tylko okolicę jednego zamku i drogę, którą idzie jego wojsko.
    static void Snowfall(Color32[] px,int w,int h,float size)
    {
        var random=new System.Random(5);
        float slope=Mathf.Sin(58*Mathf.Deg2Rad);
        var gale=new Color(.48f,.57f,.71f); var flurry=new Color(.77f,.83f,.91f);
        for(int j=0;j<h;j++) for(int i=0;i<w;i++)
        {
            float x=((i+.5f)/w-.5f)*2*size*w/h, z=((j+.5f)/h-.5f)*2*size/slope, near=99;
            for(int k=0;k<=8;k++)
            {
                float t=k/8f, cx=Battle.X(0)*(1-t), cz=Battle.Z(0)*(1-t);
                near=Mathf.Min(near,Mathf.Sqrt((x-cx)*(x-cx)+(z-cz)*(z-cz))-Mathf.Lerp(14,7,Mathf.Min(1,t*2)));
            }
            float cover=Mathf.SmoothStep(0,1,near/3.5f+.5f), roll=.5f+.5f*Mathf.Sin(x*.31f+1.7f*Mathf.Sin(z*.23f))*Mathf.Cos(z*.37f+x*.11f);
            px[j*w+i]=Color.Lerp(px[j*w+i],Color.Lerp(gale,flurry,roll*.55f),cover*(.9f-.09f*roll));
        }
        for(int n=0;n<240;n++)
        {
            int x=random.Next(w), y=random.Next(h), length=4+random.Next(26);
            float power=.2f+.5f*(float)random.NextDouble();
            for(int k=0;k<length;k++) { int a=x+k, c=y-k/9; if(a<w && c>=0) px[c*w+a]=Color.Lerp(px[c*w+a],Color.white,power*Mathf.Sin(Mathf.PI*k/length)); }
        }
    }
    [MenuItem("Last Stand/Mapa/Zrób obrazki map Last Stand")]
    public static void LandPictures()
    {
        string folder=LandFolder;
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
        foreach(var land in pictured)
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
            var card=Shoot(58,Vector3.zero,23,640,320);
            if(land==Land.Blizzard) Snowfall(card,640,320,23);
            Write("Podglad-"+land,card,640,320,false);
            if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-shots")>=0)
            {
                cam.transform.position=Vector3.zero-cam.transform.forward*120; cam.orthographicSize=30; cam.aspect=16/9f; Shots.Save(cam,1920,1080,"mapa-"+land);
            }
            Object.DestroyImmediate(set);
        }
        Object.DestroyImmediate(cam.gameObject);
        AssetDatabase.SaveAssets();
    }
}
