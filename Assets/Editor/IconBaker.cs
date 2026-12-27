using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

// Portrety i ikony interfejsu fotografowane z modeli gry. Po zmianie modelu wystarczy uruchomić to jeszcze raz.
public static class IconBaker
{
    const string Folder="Assets/UI/Ikony";
    [MenuItem("Last Stand/Assety/Narysuj ikony")]
    public static void Bake()
    {
        Directory.CreateDirectory(Folder);
        var art=ModelImport.Art();
        foreach(var m in art.models)
        {
            if(m.name.StartsWith("Ikona-")) Shoot(m,m.name.Substring(6),0,0,0,0);
            else if(m.name=="Prototyp-Woz") continue;
            // Same części prototypu to ikony przycisków, zawsze w barwie gracza.
            else if(m.name.StartsWith("Prototyp-")) Shoot(m,m.name+"-0",0,14,24,24);
            else if(m.frames>0) for(int t=0;t<(m.name=="Prastary"?5:4);t++) Shoot(m,m.name+"-"+t,t,14,m.name=="Gryf"?0:24,24);
            else if(m.name.StartsWith("Zamek") || m.name.StartsWith("Koszary") || m.name=="Oboz" || m.name=="Wieza" || m.name=="Wieza-Krag" || m.name=="Wieza-Bogoroby") for(int t=0;t<5;t++) Shoot(m,m.name+"-"+t,t,34,0,0);
            else if(m.name=="Portal-Demony") Shoot(m,"Portal",0,20,0,0);
            else if(m.name=="Zarodnik") Shoot(m,"Zarodnik-0",0,30,20,0);
            else if(m.name=="Grzybnia") Shoot(m,m.name,4,75,0,0);
            else if(m.name.StartsWith("Ruiny")) Shoot(m,m.name,4,40,0,0);
        }
        MiniMap(art);
        Shoot(art["Straznik"],"../Znak-Gry",0,10,20,24,512);
        AssetDatabase.Refresh();
        foreach(var f in Directory.GetFiles(Folder,"*.png"))
        {
            var i=(TextureImporter)AssetImporter.GetAtPath(f.Replace('\\','/'));
            bool map=f.Contains("Minimapa");
            // Tysiąc ikon bez kompresji zajmowałoby ponad 130 MB pamięci telefonu, a z nią zajmuje około 30.
            var pack=map?TextureImporterCompression.Uncompressed:TextureImporterCompression.CompressedHQ;
            if(i.mipmapEnabled!=map && i.isReadable==map && i.textureCompression==pack) continue;
            i.mipmapEnabled=!map; i.isReadable=map; i.alphaIsTransparency=!map; i.wrapMode=TextureWrapMode.Clamp;
            i.npotScale=TextureImporterNPOTScale.None; i.textureCompression=pack; i.filterMode=map?FilterMode.Bilinear:FilterMode.Trilinear;
            i.SaveAndReimport();
        }
        art.icons=Directory.GetFiles(Folder,"*.png").OrderBy(f=>f,System.StringComparer.Ordinal).Select(f=>AssetDatabase.LoadAssetAtPath<Texture2D>(f.Replace('\\','/'))).ToArray();
        art.Forget();
        EditorUtility.SetDirty(art);
        AssetDatabase.SaveAssets();
        Debug.Log("Ikony: "+art.icons.Length);
    }

    static void Shoot(GameArt.Model m,string name,int team,float pitch,float yaw,int frame,int N=160)
    {
        var o=new GameObject(m.name);
        o.transform.rotation=Quaternion.Euler(0,yaw,0);
        o.AddComponent<MeshFilter>().sharedMesh=m.mesh;
        var r=o.AddComponent<MeshRenderer>(); r.sharedMaterial=m.material;
        var p=new MaterialPropertyBlock(); p.SetVector("_Inst",new Vector4(team,frame,0,0)); r.SetPropertyBlock(p);
        // Kryształ kręgu unosi się w grze osobno, więc ikona dostaje go tutaj.
        if(m.name.StartsWith("Zamek-Krag") || m.name.StartsWith("Koszary-Krag"))
        {
            var heart=GameArt.Load()["Krag-Serce"];
            int level=System.Array.IndexOf(new[]{ "I","II","III","IV" },m.name.Substring(m.name.LastIndexOf('-')+1));
            var c=Battlefield.Crystal(m.name.StartsWith("Zamek"),level);
            var h=new GameObject("Kryształ");
            h.transform.SetParent(o.transform);
            h.transform.localPosition=new Vector3(0,c.x,0); h.transform.localRotation=Quaternion.Euler(0,20,0); h.transform.localScale=Vector3.one*c.y;
            h.AddComponent<MeshFilter>().sharedMesh=heart.mesh;
            var q=h.AddComponent<MeshRenderer>(); q.sharedMaterial=heart.material; q.SetPropertyBlock(p);
        }
        // Model w ruchu bywa daleko od siatki spoczynkowej, na przykład głowa prototypu wisi 2,4 m wyżej.
        // Bez szerokich granic Unity uznaje go za leżący poza ciasnym kadrem i zapisuje pustą ikonę.
        var anywhere=new Bounds(Vector3.zero,Vector3.one*40);
        r.localBounds=anywhere;
        // Tak samo głowa zamku Bogorobów oraz części prototypu.
        void Join(string part,Vector3 at)
        {
            var add=GameArt.Load()[part];
            var h=new GameObject(part);
            h.transform.SetParent(o.transform);
            h.transform.localPosition=at; h.transform.localRotation=Quaternion.identity;
            h.AddComponent<MeshFilter>().sharedMesh=add.mesh;
            var q=h.AddComponent<MeshRenderer>(); q.sharedMaterial=add.material; q.SetPropertyBlock(p); q.localBounds=anywhere;
        }
        if(m.name.StartsWith("Zamek-Bezcielesni")) Join("Tesserakt",new Vector3(0,2.35f,.1f));
        if(m.name=="Zamek-Bogoroby-IV") Join("Glowa-Bogoroby",new Vector3(0,3.1f,.42f));
        if(m.name=="Prototyp") foreach(var part in new[]{ "Prototyp-Woz","Prototyp-Rece","Prototyp-Piec","Prototyp-Glowa" }) Join(part,Vector3.zero);
        var cam=new GameObject("Kamera").AddComponent<Camera>();
        cam.orthographic=true; cam.nearClipPlane=.1f; cam.farClipPlane=60;
        cam.transform.rotation=Quaternion.Euler(pitch,0,0);
        cam.clearFlags=CameraClearFlags.SolidColor; cam.backgroundColor=Color.clear;
        // Pierwsze zdjęcie szuka krawędzi modelu, drugie kadruje.
        float size=m.mesh.bounds.extents.magnitude*1.5f+.3f;
        Vector3 center=o.transform.TransformPoint(m.mesh.bounds.center);
        Texture2D shot=null;
        for(int pass=0;pass<2;pass++)
        {
            cam.orthographicSize=size;
            cam.transform.position=center-cam.transform.forward*20;
            int n=pass==0?256:N;
            shot=Photo(cam,n);
            if(pass==1) break;
            var px=shot.GetPixels32();
            int x0=n,x1=-1,y0=n,y1=-1;
            for(int y=0;y<n;y++) for(int x=0;x<n;x++) if(px[y*n+x].a>8) { x0=Mathf.Min(x0,x); x1=Mathf.Max(x1,x); y0=Mathf.Min(y0,y); y1=Mathf.Max(y1,y); }
            Object.DestroyImmediate(shot);
            if(x1<0) throw new System.Exception("Pusta ikona "+name);
            // Model w ruchu wystaje poza siatkę spoczynkową: szerszy kadr i pomiar od nowa.
            if((x0==0 || y0==0 || x1==n-1 || y1==n-1) && size<12) { size*=1.5f; pass=-1; continue; }
            float unit=2*size/n;
            center+=cam.transform.right*(((x0+x1+1)*.5f-n*.5f)*unit)+cam.transform.up*(((y0+y1+1)*.5f-n*.5f)*unit);
            size=Mathf.Max(x1-x0+1,y1-y0+1)*unit*.5f*(N>400?1.35f:1.06f);
            if(N>400) cam.backgroundColor=new Color32(64,140,240,255);
        }
        var png=shot.EncodeToPNG();
        if(IconChecks.Blank(png)) throw new System.Exception("Pusta ikona "+name);
        File.WriteAllBytes(Folder+"/"+name+".png",png);
        Object.DestroyImmediate(shot); Object.DestroyImmediate(cam.gameObject); Object.DestroyImmediate(o);
    }
    static Texture2D Photo(Camera cam,int n)
    {
        var rt=new RenderTexture(n,n,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.sRGB) { antiAliasing=8 };
        cam.targetTexture=rt;
        Stage.Lens(cam);
        Shader.SetGlobalFloat("_LS_Ink",2*cam.orthographicSize/n*1.6f);
        cam.Render();
        RenderTexture.active=rt;
        var t=new Texture2D(n,n,TextureFormat.RGBA32,false);
        t.ReadPixels(new Rect(0,0,n,n),0,0);
        // Krawędzie były mieszane z czernią tła: przywraca im pełny kolor.
        var px=t.GetPixels();
        for(int i=0;i<px.Length;i++) if(px[i].a>0 && px[i].a<1)
        {
            var c=px[i].linear; float a=px[i].a;
            c=new Color(Mathf.Min(1,c.r/a),Mathf.Min(1,c.g/a),Mathf.Min(1,c.b/a)).gamma; c.a=a; px[i]=c;
        }
        t.SetPixels(px); t.Apply();
        RenderTexture.active=null; cam.targetTexture=null; Object.DestroyImmediate(rt);
        return t;
    }
    static void MiniMap(GameArt art)
    {
        const int N=192;
        var root=new GameObject("Mapa");
        var map=Object.Instantiate(art.four,root.transform);
        foreach(var p in map.GetComponentsInChildren<MapProp>()) if(p.team>=0) p.gameObject.SetActive(false);
        var g=new GameObject("Teren"); g.transform.SetParent(root.transform);
        g.AddComponent<MeshFilter>().sharedMesh=art.ground; g.AddComponent<MeshRenderer>().sharedMaterial=art.groundFour;
        var cam=new GameObject("Kamera").AddComponent<Camera>();
        cam.orthographic=true; cam.orthographicSize=TacticalMap.Span/2; cam.nearClipPlane=.1f; cam.farClipPlane=100;
        cam.transform.SetPositionAndRotation(Vector3.up*50,Quaternion.Euler(90,0,0));
        cam.clearFlags=CameraClearFlags.SolidColor; cam.backgroundColor=Color.black;
        var t=Photo(cam,N);
        File.WriteAllBytes(Folder+"/Minimapa.png",t.EncodeToPNG());
        Object.DestroyImmediate(t); Object.DestroyImmediate(cam.gameObject); Object.DestroyImmediate(root);
    }
}
