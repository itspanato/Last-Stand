using System.Collections.Generic;
using UnityEngine;

// Nakładka ziemi osady kładziona na mapę. Jeden quad z proceduralnym shaderem
// (plus opcjonalne kępki 3D), razem jeden obiekt i jedno wywołanie rysowania.
// Użycie: SettlementGround.Create(styl, środek, new Vector2(6,5), ziarno, fundamenty, drogi)
// Fundament: (x, promień, z, odległość frontu; 0 bez płyt, -1 własny bruk modelu).
// Droga: (ax, az, bx, bz), odcinek w metrach względem środka.
[ExecuteAlways]
public sealed class SettlementGround : MonoBehaviour
{
    public GroundStyle style;
    [Tooltip("Półosie plamy w metrach")] public Vector2 size=new Vector2(6,5);
    public int seed=1;
    [Tooltip("x, promień, z, front (maks. 8)")] public Vector4[] footprints=new Vector4[0];
    [Tooltip("ax, az, bx, bz (maks. 4)")] public Vector4[] roads=new Vector4[0];
    [Tooltip("Wysokość nad terenem")] public float lift=.02f;

    Mesh mesh; Material material;
    static Shader shader;

    public static SettlementGround Create(GroundStyle style,Vector3 center,Vector2 size,int seed,Vector4[] footprints,Vector4[] roads=null)
    {
        var o=new GameObject("Ziemia osady · "+(style?style.name:"?"));
        o.transform.position=center;
        var g=o.AddComponent<SettlementGround>();
        g.style=style; g.size=size; g.seed=seed; g.footprints=footprints??new Vector4[0]; g.roads=roads??new Vector4[0];
        g.Rebuild();
        return g;
    }

    void OnEnable() { if(style) Rebuild(); }
    bool pending;
    void OnValidate() { pending=true; }
    void Update() { if(pending) Rebuild(); }

    public void Rebuild()
    {
        pending=false;
        if(!style) style=GroundStyle.Humans();
        if(!shader) shader=Shader.Find("LastStand/SettlementGround");
        if(footprints==null) footprints=new Vector4[0];
        if(roads==null) roads=new Vector4[0];
        if(!material) material=new Material(shader){name="Ziemia osady",hideFlags=HideFlags.DontSave};
        style.Apply(material);
        material.SetVector("_Size",size); material.SetFloat("_Seed",seed);
        var fp=new Vector4[8]; int n=Mathf.Min(8,footprints.Length);
        for(int i=0;i<n;i++) fp[i]=new Vector4(footprints[i].x,footprints[i].z,footprints[i].y,footprints[i].w);
        material.SetVectorArray("_Footprints",fp); material.SetFloat("_FootprintCount",n);
        var rd=new Vector4[4]; int m=Mathf.Min(4,roads.Length);
        for(int i=0;i<m;i++) rd[i]=roads[i];
        material.SetVectorArray("_Roads",rd); material.SetFloat("_RoadCount",m);

        if(!mesh) mesh=new Mesh{name="Ziemia osady",hideFlags=HideFlags.DontSave};
        mesh.Clear();
        var v=new List<Vector3>(); var uv=new List<Vector2>(); var c=new List<Color>(); var t=new List<int>();
        // Quad z zapasem na postrzępiony brzeg, fundamenty, drogi i pas kępek.
        float pad=style.tuftBand+style.roadWidth+.5f;
        float ex=size.x*1.3f+pad, ez=size.y*1.3f+pad;
        foreach(var f in footprints){ ex=Mathf.Max(ex,Mathf.Abs(f.x)+f.y+1.1f+pad); ez=Mathf.Max(ez,Mathf.Abs(f.z)+f.y+1.1f+pad); }
        foreach(var r in roads){ ex=Mathf.Max(ex,Mathf.Max(Mathf.Abs(r.x),Mathf.Abs(r.z))+pad); ez=Mathf.Max(ez,Mathf.Max(Mathf.Abs(r.y),Mathf.Abs(r.w))+pad); }
        foreach(var q in new[]{new Vector2(-ex,-ez),new Vector2(-ex,ez),new Vector2(ex,ez),new Vector2(ex,-ez)})
        { v.Add(new Vector3(q.x,lift,q.y)); uv.Add(q); c.Add(Color.white); }
        t.AddRange(new[]{0,1,2,0,2,3});
        Tufts(v,uv,c,t);
        mesh.SetVertices(v); mesh.SetUVs(0,uv); mesh.SetColors(c); mesh.SetTriangles(t,0); mesh.RecalculateBounds();

        var mf=GetComponent<MeshFilter>(); if(!mf) mf=gameObject.AddComponent<MeshFilter>(); mf.sharedMesh=mesh;
        var mr=GetComponent<MeshRenderer>(); if(!mr) mr=gameObject.AddComponent<MeshRenderer>(); mr.sharedMaterial=material;
        mr.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off; mr.receiveShadows=false;
    }

    // Kępki 3D: po 2-4 źdźbła na granicy plamy, dwa płaskie odcienie. Ludzie ich nie używają.
    void Tufts(List<Vector3> v,List<Vector2> uv,List<Color> c,List<int> t)
    {
        float perimeter=Mathf.PI*(3*(size.x+size.y)-Mathf.Sqrt((3*size.x+size.y)*(size.x+3*size.y)));
        int count=Mathf.RoundToInt(perimeter*style.tuftsPerMeter);
        var rnd=new System.Random(seed*7919+13);
        float R() => (float)rnd.NextDouble();
        for(int k=0;k<count;k++)
        {
            float a=(k+R()*.8f)/count*Mathf.PI*2;
            var dir=new Vector2(Mathf.Cos(a),Mathf.Sin(a));
            float lo=0,hi=Mathf.Max(size.x,size.y)*2.2f;
            for(int i=0;i<22;i++){ float mid=(lo+hi)*.5f; if(Edge(dir*mid)<0) lo=mid; else hi=mid; }
            var at=dir*(lo+(R()-.35f)*.35f);
            if(Near(at)) continue;
            int blades=2+rnd.Next(3);
            for(int b=0;b<blades;b++)
            {
                float yaw=R()*Mathf.PI, h=style.tuftHeight*(.65f+R()*.6f), w=.1f+R()*.05f, lean=(R()-.5f)*.18f;
                var side=new Vector2(Mathf.Cos(yaw),Mathf.Sin(yaw));
                var root=at+side*(b-(blades-1)*.5f)*.09f;
                var col=(b%2==0)?style.tuftShadow:style.tuftLight; col.a=0;
                int s=v.Count;
                v.Add(new Vector3(root.x-side.x*w,lift,root.y-side.y*w));
                v.Add(new Vector3(root.x+side.x*w,lift,root.y+side.y*w));
                v.Add(new Vector3(root.x+side.x*lean,lift+h,root.y+side.y*lean));
                for(int i=0;i<3;i++){ uv.Add(Vector2.zero); c.Add(col); }
                t.Add(s); t.Add(s+2); t.Add(s+1);
            }
        }
    }

    bool Near(Vector2 p)
    {
        foreach(var f in footprints) if((p-new Vector2(f.x,f.z)).magnitude<f.y+.4f) return true;
        return false;
    }

    // Kopia Edge() z SettlementGround.shader bez falowania dróg: ujemne wewnątrz, w metrach.
    float Edge(Vector2 p)
    {
        var q=new Vector2(p.x/size.x,p.y/size.y);
        float n=(Noise(p*.45f+Vector2.one*seed*7.31f)-.5f)+(Noise(p*1.3f+Vector2.one*seed*3.17f)-.5f)*.45f;
        float d=(q.magnitude-1+style.edgeRoughness*n)*Mathf.Min(size.x,size.y);
        foreach(var f in footprints) d=Mathf.Min(d,(p-new Vector2(f.x,f.z)).magnitude-f.y-1.1f);
        foreach(var r in roads)
        {
            Vector2 a=new Vector2(r.x,r.y), b=new Vector2(r.z,r.w), ba=b-a;
            float h=Mathf.Clamp01(Vector2.Dot(p-a,ba)/Mathf.Max(ba.sqrMagnitude,1e-5f));
            d=Mathf.Min(d,(p-a-ba*h).magnitude-style.roadWidth*.5f);
        }
        return d;
    }
    static float Frac(float x) => x-Mathf.Floor(x);
    static float Hash(Vector2 p)
    {
        float x=Frac(p.x*.1031f), y=Frac(p.y*.1031f), z=x;
        float d=x*(y+33.33f)+y*(z+33.33f)+z*(x+33.33f); x+=d; y+=d; z+=d;
        return Frac((x+y)*z);
    }
    static float Noise(Vector2 p)
    {
        float ix=Mathf.Floor(p.x), iy=Mathf.Floor(p.y), fx=p.x-ix, fy=p.y-iy;
        fx=fx*fx*(3-2*fx); fy=fy*fy*(3-2*fy);
        var i=new Vector2(ix,iy);
        return Mathf.Lerp(Mathf.Lerp(Hash(i),Hash(i+Vector2.right),fx),Mathf.Lerp(Hash(i+Vector2.up),Hash(i+Vector2.one),fx),fy);
    }

    void OnDestroy()
    {
        if(Application.isPlaying){ Destroy(mesh); Destroy(material); } else { DestroyImmediate(mesh); DestroyImmediate(material); }
    }
}
