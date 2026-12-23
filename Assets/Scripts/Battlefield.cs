using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public partial class Battlefield
{
    // One point-sampled palette shared by the scenery, soldiers and health bars.
    const int Grass=0, Moss=1, Pine=2, Leaf=3, Bark=4, Rust=5, Water=6, Foam=7,
        Slate=8, Stone=9, Chalk=10, Sand=11, Ink=12, Gold=13, Blue=14, Red=15,
        Navy=16, Wine=17, White=18, Shade=19, Steel=20, Ripple=21, Violet=22, Mint=23;
    static readonly int[] colors = {
        0x829958,0x637e49,0x245345,0x40805b,0x684635,0xcb7138,0x328c92,0x99dbca,
        0x585965,0xa69c87,0xeee0bf,0xcbbb95,0x202637,0xffc457,0x228aff,0xff4534,
        0x204989,0x9c302d,0xfffbeb,0x71664f,0x93afbd,0x51acac,0xaf72ff,0x59ffdc,0xffb025,0x24db86
    };
    readonly Transform root = new GameObject("Battlefield").transform;
    readonly Material material;
    readonly Mesh[,,] soldiers = new Mesh[4,Hero.Kind+5,3];
    sealed class View
    {
        public MeshFilter filter;
        public Fighter fighter;
        public Vector3 last;
        public float stride, gait;
    }
    readonly List<View> pool = new List<View>(128);
    float lastTime;
    const float Altitude=1.5f;
    static readonly Vector3[] circle = MakeCircle();
    static Vector3[] MakeCircle()
    {
        var points=new Vector3[33];
        for(int i=0;i<=32;i++)
        {
            float a=i*Mathf.PI/16;
            points[i]=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));
        }
        return points;
    }
    readonly Geometry bars = new Geometry(8192);
    readonly Mesh health;
    readonly System.Random random = new System.Random(271);
    float Range(float a,float b) => a+(b-a)*(float)random.NextDouble();
    static int Team(int t) => t==0 ? Blue : t==1 ? Red : t==2 ? 24 : 25;

    public static readonly Vector3 BarracksCenter = new Vector3(-Battle.GateX,1,Battle.GateZ+1.15f);
    readonly GameObject[] barracks = new GameObject[12], rubble = new GameObject[12], castles = new GameObject[4];
    public void ShowMap(bool active) => root.gameObject.SetActive(active);

    public Battlefield(bool four=false)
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
        if(four) Crossroads(land); else Landscape(land);
        for(int t=0;t<(four?4:2);t++)
        {
            if(four)
            {
                var fort=new Geometry();
                Tower(fort,t);
                castles[t]=Add("Castle",fort.Finish()).gameObject;
                castles[t].transform.position=new Vector3(Battle.X(t)+(t==0?14:-14),0,Battle.Z(t));
            }
            else Tower(land,t);
            for(int k=0;k<=Hero.Kind+4;k++)
                for(int flash=0;flash<3;flash++)
                    soldiers[t,k,flash]=Soldier(t,k,flash);
        }
        Add("River crossing",land.Finish());

        for (int slot=0; slot<(four?12:2); slot++)
        {
            int t=slot%4, l=slot/4;
            var buildings = new Geometry();
            float x = four ? Battle.GX(t,l) : t==0 ? BarracksCenter.x : -BarracksCenter.x;
            float z = four ? Battle.GZ(t,l) : BarracksCenter.z;
            buildings.Box(x,.1f,z,3.8f,.34f,2.7f,Slate);
            buildings.Box(x,.85f,z,3.4f,1.3f,2.2f,Chalk);
            buildings.Box(x,.79f,z-1.11f,1,1.12f,.1f,Ink);
            for (int s=-1; s<=1; s+=2)
                buildings.Box(x+s*1.1f,1,z-1.12f,.36f,.84f,.12f,Team(t));
            for (int i=0; i<4; i++)
                buildings.Box(x,1.5f+.24f*i,z,3.8f,.26f,2.6f-.62f*i,i==0?Slate:Team(t));
            buildings.Box(x,2.5f,z,3.9f,.12f,.22f,Gold);
            barracks[slot] = Add("Barracks", buildings.Finish()).gameObject;
            var ruins = new Geometry();
            ruins.Box(x,.1f,z,3.8f,.34f,2.7f,Slate);
            for (int i=-2; i<=2; i++)
                ruins.Round(x+i*.61f,.22f,z+i%2*.47f,.62f,.35f+.14f*(i*i),.6f,5,i%2==0?Stone:Shade);
            rubble[slot] = Add("Ruins",ruins.Finish()).gameObject;
        }
        health=new Mesh { name="Health" };
        health.MarkDynamic();
        Add("Health",health,false);
        for(int i=0;i<48;i++) NewView().filter.gameObject.SetActive(false);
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
        g.Box(0,-.55f,0,168,.12f,148,Water);
        g.Box(0,-.26f,0,8,.28f,7.2f,Slate);
        for(int side=-1;side<=1;side+=2)
        {
            g.Box(side*43.5f,-.58f,0,81,1,148,Grass);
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
            for(int i=0;i<145;i++)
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
                if (Mathf.Abs(Mathf.Abs(x)-11)<3 && z<8 && z>0) continue;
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
        // Broken ridgelines beyond the playable lane.
        for(int side=-1;side<=1;side+=2)
            for(int i=0;i<80;i++)
            {
                float x=side*Range(10,78);
                float z=Range(-65,65);
                if(Mathf.Abs(z)<24 && Mathf.Abs(x)<38) continue;
                float r=Range(3,8);
                g.Round(x,-.1f,z,r,r*.44f,.56f,7,Moss);
                g.Round(x,r*.42f,z,r*.56f,r*.25f,.6f,7,Pine);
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

    static Mesh Soldier(int t,int kind,int flash)
    {
        var g=new Geometry();
        int dir=t==0?1:-1, cloth=flash==2?White:flash==1?Gold:Team(t);
        int trim=t==0?Navy:Wine;
        if(kind==Battle.Griffin)
        {
            // Wide wings keep the silhouette readable from the match camera.
            g.Box(0,.42f,0,.95f,.36f,.4f,flash>0?cloth:Sand);
            g.Box(-dir*.62f,.46f,0,.42f,.12f,.14f,Bark);
            g.Round(dir*.52f,.56f,0,.22f,.36f,.75f,6,flash>0?cloth:White);
            g.Box(dir*.78f,.72f,0,.24f,.12f,.14f,Gold);
            for(int side=-1;side<=1;side+=2)
            {
                g.Box(0,.62f,side*.55f,.56f,.09f,.72f,flash>0?cloth:Chalk);
                g.Box(-dir*.12f,.7f,side*1.08f,.4f,.08f,.5f,Team(t));
                g.Box(dir*.3f,.16f,side*.16f,.12f,.24f,.12f,Gold);
            }
            g.Round(-dir*.08f,.6f,0,.2f,.4f,.9f,8,cloth);
            g.Round(-dir*.08f,1,0,.2f,.24f,.6f,8,flash==2?White:Steel);
            return g.Finish();
        }
        if(kind==Hero.Kind+2)
        {
            // The mounted knight: a long body and a lance, unlike the square heavy infantry.
            g.Box(0,.52f,0,1.02f,.38f,.4f,flash>0?cloth:Bark);
            g.Box(0,.56f,0,.6f,.42f,.46f,Team(t));
            g.Box(dir*.56f,.84f,0,.22f,.5f,.24f,flash>0?cloth:Bark);
            g.Box(dir*.74f,1,0,.36f,.2f,.22f,Steel);
            for(int side=-1;side<=1;side+=2)
            {
                g.Box(dir*.38f,.17f,side*.13f,.12f,.34f,.12f,Ink);
                g.Box(-dir*.38f,.17f,side*.13f,.12f,.34f,.12f,Ink);
            }
            g.Round(-dir*.08f,.74f,0,.25f,.48f,.9f,8,flash>0?cloth:Steel);
            g.Round(-dir*.08f,1.22f,0,.2f,.26f,.7f,8,flash==2?White:Steel);
            g.Box(-dir*.14f,1.52f,0,.32f,.16f,.1f,cloth);
            g.Box(dir*.62f,.98f,.3f,1.9f,.07f,.07f,Gold);
            g.Box(-dir*.02f,.95f,-.3f,.4f,.44f,.1f,Team(t));
            return g.Finish();
        }
        // The remaining perk troops start from the body of the unit they replace.
        int unit=kind;
        if(unit>Hero.Kind) kind=unit==Hero.Kind+1?0:unit==Hero.Kind+3?1:3;
        bool heavy=kind==2;
        float r=heavy?.46f:kind==1?.24f:.31f;
        g.Box(0,.17f,0,r,.32f,r*1.35f,Ink);
        g.Round(0,.25f,0,r,.5f,1,8,cloth);
        g.Box(-dir*r,.49f,0,.13f,.64f,r*1.8f,Team(t));
        g.Round(0,.72f,0,.24f,.22f,1,8,Ink);
        if(unit==Hero.Kind+4)
        {
            // A white robe, a bare head with a halo and a cross instead of the pointed hat.
            g.Round(0,.04f,0,.44f,.66f,.5f,8,flash>0?cloth:White);
            g.Box(dir*.27f,.5f,0,.08f,.52f,.2f,Team(t));
            g.Round(0,1.02f,0,.3f,.07f,1,8,Gold);
            g.Box(dir*.42f,.78f,-.24f,.08f,1.5f,.08f,Gold);
            g.Box(dir*.42f,1.3f,-.24f,.1f,.1f,.52f,Gold);
        }
        else if(kind==3)
        {
            g.Round(0,.04f,0,.42f,.55f,.52f,8,trim);
            g.Round(0,.89f,0,.49f,.09f,.95f,8,Gold);
            g.Round(0,.97f,0,.39f,.66f,.05f,8,cloth);
            g.Box(dir*.39f,.71f,-.21f,.075f,1.3f,.075f,Gold);
            g.Round(dir*.39f,1.31f,-.21f,.15f,.26f,.08f,5,Violet);
        }
        else if(kind==1 || kind==Hero.Kind)
        {
            if(unit==Hero.Kind+3)
            {
                // A steel hat, a wide crossbow and a shield carried on the back.
                g.Round(0,.94f,0,.38f,.08f,1,8,flash==2?White:Steel);
                g.Round(0,1,0,.24f,.17f,.6f,8,flash==2?White:Steel);
                g.Box(dir*.42f,.64f,0,.72f,.12f,.12f,Bark);
                g.Box(dir*.68f,.66f,0,.12f,.1f,1.05f,Steel);
                g.Box(-dir*.34f,.6f,0,.1f,.78f,.62f,Team(t));
                g.Box(-dir*.4f,.6f,0,.06f,.5f,.12f,Gold);
                return g.Finish();
            }
            g.Round(-dir*.06f,.76f,0,.29f,.5f,.28f,6,cloth);
            g.Box(dir*.19f,.89f,0,.11f,.17f,.31f,Ink);
            g.Box(dir*.36f,.68f,0,.08f,.1f,.77f,Gold);
            for(int side=-1;side<=1;side+=2)
                g.Box(dir*.25f,.68f,side*.44f,.24f,.09f,.12f,Gold);
            g.Box(-dir*.23f,.84f,-.2f,.14f,.62f,.16f,Bark);
            if(kind==Hero.Kind)
            {
                g.Round(0,1.04f,0,.32f,.16f,1,8,Gold);
                for(int s=-1;s<=1;s++)
                    g.Box(0,1.26f,s*.24f,.15f,s==0?.39f:.26f,.13f,Gold);
                g.Box(-dir*.32f,.55f,0,.14f,.92f,.77f,cloth);
                g.Box(-dir*.32f,.13f,0,.16f,.1f,.79f,Gold);
            }
        }
        else
        {
            g.Round(0,.91f,0,heavy?.36f:.27f,heavy?.32f:.17f,.74f,8,flash==2?White:Steel);
            g.Box(0,heavy?1.27f:1.13f,0,.39f,.14f,heavy?.31f:.13f,cloth);
            if(heavy)
            {
                g.Box(0,.79f,0,.48f,.26f,1.04f,trim);
                g.Box(0,.93f,0,.49f,.06f,1.05f,Gold);
            }
            if(unit==Hero.Kind+1)
            {
                // A long halberd and tall plume separate the guard from the regular footman.
                g.Box(dir*.62f,.78f,.3f,1.7f,.08f,.08f,Bark);
                g.Box(dir*1.36f,.8f,.3f,.3f,.09f,.42f,flash>0?cloth:Steel);
                g.Box(dir*1.62f,.79f,.3f,.26f,.07f,.1f,Gold);
                g.Box(-dir*.05f,1.3f,0,.34f,.3f,.12f,Gold);
            }
            float x=dir*(r+.05f),z=heavy?0:-.16f;
            g.Box(x,.54f,z,.13f,heavy?.94f:.58f,heavy?.88f:.49f,cloth);
            g.Box(x,heavy?1:.82f,z,.16f,.07f,heavy?.91f:.51f,Gold);
        }
        return g.Finish();
    }

    View NewView()
    {
        var v=new View { filter=Add("Unit",null) };
        pool.Add(v);
        return v;
    }

    View Show(int index,int team,int kind,int flash)
    {
        var v=index==pool.Count?NewView():pool[index];
        if(!v.filter.gameObject.activeSelf) v.filter.gameObject.SetActive(true);
        var mesh=soldiers[team,kind,flash];
        if(v.filter.sharedMesh!=mesh) v.filter.sharedMesh=mesh;
        return v;
    }

    void Ring(Vector3 center,float radius,float width,int color,int step=2)
    {
        float inner=Mathf.Max(0,radius-width);
        for(int i=0;i<32;i+=step)
        {
            var a=circle[i];
            var b=circle[i+step];
            bars.Quad(center+a*inner,center+b*inner,center+b*radius,center+a*radius,color);
        }
    }

    static void Face(Geometry g,Vector3 center,Vector3 right,Vector3 up,int color)
    {
        g.Quad(center-right-up,center-right+up,center+right+up,center+right-up,color);
    }

    public void Sync(Battle b)
    {

        var cam=Camera.main;
        Vector3 right=cam?cam.transform.right:Vector3.right;
        Vector3 up=cam?cam.transform.up:new Vector3(0,.6f,.8f);
        float zoom=cam?Mathf.Clamp(cam.orthographicSize/15f,1,1.7f):1;
        float dt=Mathf.Max(0,b.elapsed-lastTime);
        lastTime=b.elapsed;
        bars.Clear();
        if(b.four) FrontBars(b,right,up);
        else for(int t=0;t<2;t++)
        {
            Bar(new Vector3(t==0?-14:14,6.2f,0),right*3.8f,up*.34f,b.hp[t]/(float)b.CastleMax(t),t);
            bool standing = b.economies!=null && b.gateHp[t]>0;
            if (barracks[t].activeSelf!=standing) barracks[t].SetActive(standing);
            bool ruined = b.economies!=null && !standing;
            if (rubble[t].activeSelf!=ruined) rubble[t].SetActive(ruined);
            if (standing)
                Bar(new Vector3(t==0?-Battle.GateX:Battle.GateX,3,BarracksCenter.z),
                    right*3.5f,up*.3f,b.gateHp[t]/(float)b.BarracksMax(t),t);
        }
        int count=0;
        foreach(var f in b.units)
        {
            if(f.hp<=0) continue;
            var v=Show(count++,f.team,f.Model,f.hit>.55f?2:f.hit>.05f?1:0);
            var pos=new Vector3(f.x,0,f.z);
            // Distance drives the gait. A paused simulation retains the pose.
            if(v.fighter!=f)
            {
                v.fighter=f;
                v.stride=f.id*2.39f;
                v.gait=0;
            }
            else if(dt>0)
            {
                float distance=(pos-v.last).magnitude;
                v.stride+=distance*7;
                v.gait=Mathf.MoveTowards(v.gait,distance>.0001f?1:0,dt*12);
            }
            v.last=pos;
            float walk=Mathf.Sin(v.stride)*v.gait;
            int dir=f.team==0?1:-1;
            float attack=Mathf.Sin(Mathf.Clamp01(f.attack)*Mathf.PI);
            float lean=attack*(f.kind==1?-.12f:f.kind==3?.07f:.23f);
            var tr=v.filter.transform;
            var facing=b.four?Quaternion.Euler(0,f.yaw+(dir<0?180:0),0):Quaternion.identity;
            tr.localPosition=pos+facing*new Vector3(dir*lean,.075f*Mathf.Abs(walk)+(f.stats.flying?Altitude+.12f*Mathf.Sin(3*b.elapsed+f.id):0),0);
            tr.localRotation=facing*Quaternion.Euler(walk*7,walk*5,-dir*lean*65);
            bool hero=f.kind==Hero.Kind;
            tr.localScale=Vector3.one*(hero?1.42f:1);
            if(hero) Ring(pos+Vector3.up*.085f,.86f,.16f,Gold,1);
            if(hero && f.perk==Perk.Banner) Ring(pos+Vector3.up*.07f,Battle.BannerRadius,.1f,Team(f.team),1);
            Ring(pos+Vector3.up*.016f,f.kind==2?.52f:.39f,.55f,Shade,4);
            bool selected=b.selected==f;
            if(selected)
            {
                float radius=.81f+.05f*Mathf.Sin(6*b.elapsed);
                Ring(pos+Vector3.up*.06f,radius+.05f,.24f,Ink,1);
                Ring(pos+Vector3.up*.08f,radius,.14f,Mint,1);
            }
            if(f.Fortified) Ring(pos+Vector3.up*.12f,.62f,.095f,Blue,1);
            if(f.stun>0) Ring(pos+Vector3.up*(1.75f+.06f*Mathf.Sin(12*b.elapsed)),.34f,.1f,Gold,4);
            if(f.healFlash>0)
            {
                var cross=pos+up*(1.3f+1-f.healFlash);
                Face(bars,cross,right*.26f,up*.07f,Mint);
                Face(bars,cross,right*.07f,up*.26f,Mint);
            }
            if(f.buff>0)
            {
                Ring(pos+Vector3.up*.045f,.6f,.085f,Gold);
                float y=Mathf.Repeat(b.elapsed*1.6f,1);
                Face(bars,pos+right*.49f+Vector3.up*(.45f+y),right*.06f,up*.14f,Gold);
            }
            float height=hero?2.36f:f.kind==3?1.92f:f.Knight?1.95f:f.kind==2?1.68f:f.stats.flying?Altitude+1.4f:1.53f;
            var anchor=pos+Vector3.up*height;
            if(selected) Face(bars,anchor+up*(.29f*zoom),right*.13f*zoom,up*.1f*zoom,Mint);
            Bar(anchor,right*(hero?1.65f:.87f),up*(.15f*zoom),f.hp/(float)Mathf.Max(1,f.stats.maxHp),f.team);
        }
        foreach(var shot in b.shots)
        {
            float p=Mathf.Clamp01(shot.progress);
            bool magic=shot.kind==3;
            float h=Mathf.Lerp(shot.tower?3.4f:magic?1.4f:.82f,shot.target?.stats.flying==true?Altitude+.5f:.7f,p)+4*p*(1-p)*(shot.tower?.4f:magic?.65f:1.35f);
            var pos=new Vector3(shot.x,h,shot.z);
            float dir=shot.team==0?1:-1;
            var trail=b.four ? new Vector3((shot.target?.x??shot.tx)-shot.x,0,(shot.target?.z??shot.tz)-shot.z).normalized*.21f : Vector3.right*dir*.21f;
            if(magic)
            {
                Face(bars,pos-trail,right*.13f,up*.1f,Violet);
                if(shot.empowered) Face(bars,pos,right*.3f,up*.3f,Violet);
                else Face(bars,pos,right*.18f,up*.18f,Team(shot.team));
                Face(bars,pos+Vector3.Cross(up,right)*.02f,right*.095f,up*.095f,White);
            }
            else
            {
                Face(bars,pos,right*.31f,up*.045f,Ink);
                Face(bars,pos+trail*1.6f,right*.08f,up*.078f,Gold);
            }
        }
        foreach(var effect in b.impacts)
        {
            float life=Mathf.Clamp01(effect.life), age=1-life;
            if(life<=0) continue;
            var pos=new Vector3(effect.x,0,effect.z);
            if(effect.death)
            {
                var v=Show(count++,effect.team,effect.kind,0);
                v.fighter=null;
                float dir=effect.team==0?-1:1;
                var tr=v.filter.transform;
                tr.localPosition=pos+new Vector3(dir*age*.4f,.26f*Mathf.Sin(age*Mathf.PI),0);
                tr.localRotation=Quaternion.Euler(0,0,-dir*90*Mathf.Min(1,age*1.6f));
                tr.localScale=Vector3.one*Mathf.Min(1,life*1.75f);
                continue;
            }
            if(effect.radius>0)
            {
                float radius=effect.radius*(1-life*life);
                Ring(pos+Vector3.up*.1f,radius,.04f+.13f*life,effect.kind==3?Violet:Gold,1);
                Ring(pos+Vector3.up*.125f,radius*.81f,.08f*life,Team(effect.team));
            }
            for(int i=0;i<32;i+=8)
            {
                var spark=pos+circle[i+3]*(.18f+age*.48f)+Vector3.up*(.64f+age*.6f);
                Face(bars,spark,right*.075f*life,up*.17f*life,effect.kind==3?Mint:Gold);
            }
        }
        for(int i=count;i<pool.Count && pool[i].filter.gameObject.activeSelf;i++)
        {
            pool[i].fighter=null;
            pool[i].filter.gameObject.SetActive(false);
        }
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
        readonly List<Vector3> vertices;
        readonly List<Vector2> uv;
        readonly List<int> indices;
        public Geometry(int capacity=256)
        {
            vertices=new List<Vector3>(capacity);
            uv=new List<Vector2>(capacity);
            indices=new List<int>(capacity*3/2);
        }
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
