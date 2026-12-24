using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Płaskie kształty rysowane co klatkę: kręgi na ziemi, paski zdrowia i iskry. Jedna siatka na warstwę.
public sealed class Brush
{
    readonly List<Vector3> points=new List<Vector3>(4096);
    readonly List<Color32> colors=new List<Color32>(4096);
    readonly List<int> tris=new List<int>(8192);
    readonly Mesh mesh=new Mesh { name="Znaki",indexFormat=IndexFormat.UInt32 };
    readonly Material material;
    static readonly Vector2[] circle=Circle();
    const int N=48;
    static Vector2[] Circle()
    {
        var c=new Vector2[N+1];
        for(int i=0;i<=N;i++) c[i]=new Vector2(Mathf.Sin(i*2*Mathf.PI/N),Mathf.Cos(i*2*Mathf.PI/N));
        return c;
    }
    public Brush(Material m) { material=m; mesh.MarkDynamic(); }
    public void Clear() { points.Clear(); colors.Clear(); tris.Clear(); }
    public void Quad(Vector3 a,Vector3 b,Vector3 c,Vector3 d,Color32 color)
    {
        int n=points.Count;
        points.Add(a); points.Add(b); points.Add(c); points.Add(d);
        for(int i=0;i<4;i++) colors.Add(color);
        tris.Add(n); tris.Add(n+1); tris.Add(n+2); tris.Add(n); tris.Add(n+2); tris.Add(n+3);
    }
    // Łuk na ziemi od północy zgodnie z zegarem. dash=2 rysuje co drugi odcinek.
    public void Ring(float x,float z,float radius,float width,Color32 color,float y=.03f,float part=1,int dash=0)
    {
        int n=Mathf.RoundToInt(N*Mathf.Clamp01(part));
        float inner=Mathf.Max(0,radius-width);
        for(int i=0;i<n;i++)
        {
            if(dash>0 && i/dash%2==1) continue;
            Vector2 a=circle[i],b=circle[i+1];
            Quad(new Vector3(x+a.x*inner,y,z+a.y*inner),new Vector3(x+a.x*radius,y,z+a.y*radius),
                new Vector3(x+b.x*radius,y,z+b.y*radius),new Vector3(x+b.x*inner,y,z+b.y*inner),color);
        }
    }
    public void Disc(float x,float z,float radius,Color32 color,float y=.025f)
    {
        for(int i=0;i<N;i+=4)
        {
            Vector2 a=circle[i],b=circle[i+2],c=circle[i+4];
            Quad(new Vector3(x,y,z),new Vector3(x+a.x*radius,y,z+a.y*radius),new Vector3(x+b.x*radius,y,z+b.y*radius),new Vector3(x+c.x*radius,y,z+c.y*radius),color);
        }
    }
    public void Face(Vector3 center,Vector3 right,Vector3 up,Color32 color) => Quad(center-right-up,center-right+up,center+right+up,center+right-up,color);
    // Prostokąt ze ściętymi rogami.
    void Plate(Vector3 c,Vector3 w,Vector3 h,Vector3 cut,Color32 color)
    {
        Face(c,w-cut,h,color);
        Quad(c-w-h*.45f,c-w+h*.45f,c-w+cut+h,c-w+cut-h,color);
        Quad(c+w-cut-h,c+w-cut+h,c+w+h*.45f,c+w-h*.45f,color);
    }
    static readonly Color32 Ink=new Color32(43,28,20,255), Empty=new Color32(94,72,58,255);
    // w i h to połowa szerokości i wysokości.
    public void Bar(Vector3 center,Vector3 w,Vector3 h,float fraction,Color32 color)
    {
        Vector3 rim=w.normalized*h.magnitude*.42f, cut=w.normalized*h.magnitude*.5f;
        Plate(center,w+rim,h*1.42f,cut*1.3f,Ink);
        Plate(center,w,h,cut,Empty);
        fraction=Mathf.Clamp01(fraction);
        if(fraction<=0) return;
        var part=w*Mathf.Max(fraction,h.magnitude/w.magnitude*.55f);
        var at=center-w+part;
        Plate(at,part,h,cut,color);
        Face(at+h*.42f,part*.94f,h*.2f,new Color32(255,255,255,90));
    }
    public void Render()
    {
        mesh.Clear();
        if(points.Count==0) return;
        mesh.SetVertices(points);
        mesh.SetColors(colors);
        mesh.SetTriangles(tris,0,false);
        mesh.bounds=new Bounds(Vector3.zero,Vector3.one*400);
        Graphics.RenderMesh(new RenderParams(material) { worldBounds=mesh.bounds,shadowCastingMode=ShadowCastingMode.Off,receiveShadows=false },mesh,0,Matrix4x4.identity);
    }
}
