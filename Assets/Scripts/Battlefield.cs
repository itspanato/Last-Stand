using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class Battlefield
{
    // One point-sampled palette shared by the scenery, soldiers and health bars.
    const int Grass=0, Moss=1, Pine=2, Leaf=3, Bark=4, Rust=5, Water=6, Foam=7,
        Slate=8, Stone=9, Chalk=10, Sand=11, Ink=12, Gold=13, Blue=14, Red=15,
        Navy=16, Wine=17, White=18, Shade=19, Steel=20, Ripple=21;
    static readonly int[] colors = {
        0x829958,0x637e49,0x245345,0x40805b,0x684635,0xcb7138,0x328c92,0x99dbca,
        0x585965,0xa69c87,0xeee0bf,0xcbbb95,0x202637,0xffc457,0x228aff,0xff4534,
        0x204989,0x9c302d,0xfffbeb,0x71664f,0x93afbd,0x51acac
    };
    readonly Transform root = new GameObject("Battlefield").transform;
    readonly Material material;
    readonly Mesh[,] soldiers = new Mesh[2,3];
    readonly List<MeshFilter> pool = new List<MeshFilter>();
    readonly Geometry bars = new Geometry();
    readonly Mesh health;
    readonly System.Random random = new System.Random(271);
    float Range(float a,float b) => a+(b-a)*(float)random.NextDouble();
    static int Team(int t) => t==0 ? Blue : Red;

    public Battlefield()
    {
        var palette = new Texture2D(colors.Length,1,TextureFormat.RGBA32,false)
        { filterMode=FilterMode.Point, wrapMode=TextureWrapMode.Clamp };
        for(int i=0;i<colors.Length;i++)
        {
            int c=colors[i];
            palette.SetPixel(i,0,new Color32((byte)(c>>16),(byte)(c>>8),(byte)c,255));
        }
        palette.Apply(false,true);
        var shader=Shader.Find("Universal Render Pipeline/Lit");
        if(!shader) shader=Shader.Find("Universal Render Pipeline/Simple Lit");
        if(!shader) shader=Shader.Find("Standard");
        material=new Material(shader) { name="Valley palette", enableInstancing=true };
        material.mainTexture=palette;
        if(material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness",0.05f);

        var land=new Geometry();
        Landscape(land);
        for(int t=0;t<2;t++)
        {
            Tower(land,t);
            for(int flash=0;flash<3;flash++)
                soldiers[t,flash]=Soldier(t,flash);
        }
        Add("River crossing",land.Finish());
        health=new Mesh { name="Health" };
        health.MarkDynamic();
        Add("Health",health,false);
    }

    MeshFilter Add(string label,Mesh mesh,bool shadows=true)
    {
        var obj=new GameObject(label);
        obj.transform.SetParent(root,false);
        var filter=obj.AddComponent<MeshFilter>();
        filter.sharedMesh=mesh;
        var renderer=obj.AddComponent<MeshRenderer>();
        renderer.sharedMaterial=material;
        renderer.shadowCastingMode=shadows ? ShadowCastingMode.On : ShadowCastingMode.Off;
        renderer.receiveShadows=shadows;
        return filter;
    }

    void Landscape(Geometry g)
    {
        g.Box(0,-.55f,0,110,.12f,94,Water);
        g.Box(0,-.26f,0,8,.28f,7.2f,Slate);
        for(int side=-1;side<=1;side+=2)
        {
            g.Box(side*29,-.58f,0,52,1,94,Grass);
            g.Box(side*12,-.07f,0,16,.12f,6.6f,Sand);
            for(int i=0;i<17;i++)
            {
                float x=(i-8)*.46f;
                g.Box(x,-.06f,side*3.48f,.44f,i%4==0?.86f:.54f,.36f,Stone);
                if(i%4==0) g.Box(x,.41f,side*3.48f,.5f,.12f,.46f,Chalk);
            }
            for(int i=0;i<32;i++)
                g.Box(side*(4.25f+i*.5f),-.025f,3.28f,.47f,.15f,.23f,Stone);
            for(int i=0;i<32;i++)
                g.Box(side*(4.25f+i*.5f),-.025f,-3.28f,.47f,.15f,.23f,Stone);
            for(int i=0;i<88;i++)
            {
                float z=side*(4+i*.48f);
                g.Box(Range(-2.6f,2.6f),-.48f,z,Range(.06f,.21f),.03f,Range(.3f,1.8f),i%5==0?Foam:Ripple);
                float x=(i%2==0?1:-1)*Range(2.85f,3.4f);
                g.Round(x,-.53f,z,Range(.4f,.94f),.5f,.56f,6,i%3==0?Slate:Stone);
            }
            for(int i=0;i<72;i++)
            {
                float x=side*Range(4.5f,36);
                float z=(i%2==0?1:-1)*Range(5.2f,23);
                float h=Range(.8f,1.8f);
                g.Round(x,-.09f,z,h,.025f,.97f,7,Moss);
                if(i%4==0)
                {
                    g.Round(x,-.1f,z,h*.65f,h*.65f,.56f,5,Slate);
                    g.Round(x+.5f,-.09f,z+.3f,h*.42f,h*.44f,.42f,6,Stone);
                    continue;
                }
                g.Box(x,.32f,z,.28f,.85f,.28f,Bark);
                g.Round(x,.32f,z,h*.64f,h*1.25f,.08f,7,i%7==0?Bark:Pine);
                g.Round(x,.32f+h*.57f,z,h*.51f,h*1.14f,.02f,7,i%7==0?Rust:Leaf);
            }
        }
        // Broad slabs keep the playable strip clear across the whole bridge.
        for(int i=-15;i<=15;i++)
            for(int j=-2;j<=2;j++)
                g.Box(i*1.32f,-.05f,j*1.28f,1.302f,.1f,1.26f,
                    Mathf.Abs(i)<=2 ? (j==0?Chalk:Stone) : (random.Next(8)==0?Chalk:Sand));
    }

    void Tower(Geometry g,int t)
    {
        int dir=t==0?1:-1, cloth=Team(t), roof=t==0?Navy:Wine;
        float x=-14*dir;
        g.Round(x,0,0,2.15f,.4f,.9f,8,Slate);
        g.Round(x,.4f,0,1.74f,2.32f,.92f,8,Chalk);
        g.Round(x,2.6f,0,1.65f,.42f,1.16f,8,Stone);
        g.Round(x,3,0,2.04f,1.32f,.32f,8,roof);
        g.Round(x,3.6f,0,1.54f,1.25f,.1f,8,cloth);
        g.Box(x,5.05f,0,.09f,1.56f,.09f,Gold);
        g.Box(x-dir*.62f,5.45f,0,1.24f,.65f,.08f,cloth);
        g.Box(x-dir*.44f,5.45f,0,.16f,.66f,.1f,Chalk);
        g.Box(x+dir*1.57f,1,0,.26f,2,1.32f,Ink);
        g.Box(x,1.84f,-1.62f,.92f,1.5f,.16f,cloth);
        g.Box(x,1.86f,-1.73f,.4f,.4f,.08f,Gold);
        for(int s=-1;s<=1;s+=2)
        {
            g.Box(x+s*.98f,1.96f,-1.25f,.23f,.65f,.23f,Ink);
            g.Box(x+dir*1.65f,1,s*.84f,.34f,2.1f,.32f,Stone);
            g.Box(x+dir*1.65f,2.12f,s*.84f,.4f,.25f,.4f,Gold);
        }
    }

    static Mesh Soldier(int t,int flash)
    {
        var g=new Geometry();
        int dir=t==0?1:-1, cloth=flash==2?White:flash==1?Gold:Team(t);
        g.Round(0,.012f,0,.42f,.009f,1,10,Shade);
        g.Box(0,.18f,0,.36f,.31f,.42f,Ink);
        g.Round(0,.28f,0,.34f,.45f,.8f,8,cloth);
        g.Box(-dir*.26f,.49f,0,.14f,.55f,.52f,Team(t));
        g.Round(0,.72f,0,.25f,.19f,1,8,Ink);
        g.Round(0,.88f,0,.28f,.18f,.64f,8,flash==2?White:Steel);
        g.Box(0,1.09f,0,.36f,.13f,.12f,cloth);
        g.Box(dir*.31f,.52f,-.16f,.13f,.59f,.49f,cloth);
        g.Box(dir*.31f,.81f,-.16f,.15f,.065f,.51f,Gold);
        return g.Finish();
    }

    public void Sync(Battle b)
    {
        var cam=Camera.main;
        Vector3 right=cam?cam.transform.right:Vector3.right;
        Vector3 up=cam?cam.transform.up:new Vector3(0,.6f,.8f);
        bars.Clear();
        for(int t=0;t<2;t++)
            Bar(new Vector3(t==0?-14:14,6.2f,0),right*3.8f,up*.34f,b.hp[t]/1200f,t);
        int count=0;
        foreach(var f in b.units)
        {
            if(f.hp<=0) continue;
            if(count==pool.Count) pool.Add(Add("Guard",null));
            var obj=pool[count++];
            if(!obj.gameObject.activeSelf) obj.gameObject.SetActive(true);
            var mesh=soldiers[f.team,f.hit>.55f?2:f.hit>.05f?1:0];
            if(obj.sharedMesh!=mesh) obj.sharedMesh=mesh;
            var pos=new Vector3(f.x,0,f.z);
            obj.transform.localPosition=pos;
            Bar(pos+Vector3.up*1.38f,right*.85f,up*.14f,f.hp/100f,f.team);
        }
        for(int i=count;i<pool.Count && pool[i].gameObject.activeSelf;i++)
            pool[i].gameObject.SetActive(false);
        bars.Upload(health);
    }

    void Bar(Vector3 center,Vector3 w,Vector3 h,float fraction,int team)
    {
        Vector3 p=center-(w+h)*.5f;
        bars.Quad(p,p+h,p+h+w,p+w,Ink);
        if(fraction<=0) return;
        p+=w*.04f+h*.17f+Vector3.Cross(h,w).normalized*.015f;
        h*=.66f;
        w*=.92f*Mathf.Clamp01(fraction);
        bars.Quad(p,p+h,p+h+w,p+w,Team(team));
    }

    sealed class Geometry
    {
        readonly List<Vector3> vertices=new List<Vector3>();
        readonly List<Vector2> uv=new List<Vector2>();
        readonly List<int> indices=new List<int>();
        public void Clear() { vertices.Clear(); uv.Clear(); indices.Clear(); }
        public void Quad(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int color)
        {
            int n=vertices.Count;
            vertices.Add(a); vertices.Add(b); vertices.Add(c); vertices.Add(d);
            for(int i=0;i<4;i++) uv.Add(new Vector2((color+.5f)/colors.Length,.5f));
            indices.Add(n); indices.Add(n+1); indices.Add(n+2);
            indices.Add(n); indices.Add(n+2); indices.Add(n+3);
        }
        public void Box(float x,float y,float z,float w,float h,float depth,int color)
        {
            Vector3 a=new Vector3(x-w*.5f,y-h*.5f,z-depth*.5f);
            Vector3 b=a+Vector3.right*w,c=b+Vector3.forward*depth,d=a+Vector3.forward*depth;
            Vector3 u=Vector3.up*h;
            Quad(a,a+u,b+u,b,color); Quad(b,b+u,c+u,c,color);
            Quad(c,c+u,d+u,d,color); Quad(d,d+u,a+u,a,color);
            Quad(a+u,d+u,c+u,b+u,color);
        }
        public void Round(float x,float y,float z,float r,float h,float taper,int sides,int color)
        {
            Vector3 p=new Vector3(x,y,z),q=p+Vector3.up*h;
            Vector3 a=Vector3.right*r;
            for(int i=1;i<=sides;i++)
            {
                float angle=i*2*Mathf.PI/sides;
                var b=new Vector3(Mathf.Cos(angle)*r,0,Mathf.Sin(angle)*r);
                Quad(p+a,q+a*taper,q+b*taper,p+b,color);
                if(i%2==0)
                {
                    float prev=(i-2)*2*Mathf.PI/sides;
                    var start=new Vector3(Mathf.Cos(prev)*r,0,Mathf.Sin(prev)*r);
                    Quad(q,q+b*taper,q+a*taper,q+start*taper,color);
                }
                else if(i==sides) Quad(q,q+b*taper,q+a*taper,q,color);
                a=b;
            }
        }
        public Mesh Finish()
        {
            var mesh=new Mesh();
            Upload(mesh);
            mesh.UploadMeshData(true);
            return mesh;
        }
        public void Upload(Mesh mesh)
        {
            mesh.Clear();
            if(vertices.Count>65535) mesh.indexFormat=IndexFormat.UInt32;
            mesh.SetVertices(vertices);
            mesh.SetUVs(0,uv);
            mesh.SetTriangles(indices,0);
            mesh.RecalculateNormals();
        }
    }
}
