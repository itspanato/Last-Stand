using UnityEngine;

// Minimapa: zdjęcie prawdziwej mapy z naniesionymi wojskami. Jedna tekstura zamiast setek znaczników.
public sealed class TacticalMap
{
    public const float Span=58;
    const int N=192;
    Color32[] land, pixels;
    Texture2D texture;
    float next;
    Texture2D source;
    static readonly Color32 Ink=new Color32(43,28,20,255), Light=new Color32(255,250,238,255), Neutral=new Color32(214,200,176,255), Hot=new Color32(200,110,255,255);

    static int Pixel(float value) => Mathf.Clamp(Mathf.RoundToInt((value/Span+.5f)*(N-1)),0,N-1);

    void Dot(float x,float z,float radius,Color32 color)
    {
        float a=(x/Span+.5f)*(N-1),b=(z/Span+.5f)*(N-1);
        for(int j=Mathf.Max(0,Mathf.CeilToInt(b-radius));j<=Mathf.Min(N-1,b+radius);j++)
            for(int i=Mathf.Max(0,Mathf.CeilToInt(a-radius));i<=Mathf.Min(N-1,a+radius);i++)
                if((i-a)*(i-a)+(j-b)*(j-b)<=radius*radius) pixels[j*N+i]=color;
    }
    void Mark(float x,float z,float radius,Color32 color) { Dot(x,z,radius+1.6f,Ink); Dot(x,z,radius,color); }

    static readonly Color32 Drift=new Color32(112,134,168,255);
    // Zamieć zakrywa to, czego gracz nie widzi.
    void Snow(Battle b)
    {
        for(int j=0;j<N;j++)
        {
            float z=((j+.5f)/N-.5f)*Span;
            for(int i=0;i<N;i++) if(!b.Sees(0,((i+.5f)/N-.5f)*Span,z)) pixels[j*N+i]=Color32.Lerp(pixels[j*N+i],Drift,.74f);
        }
    }

    void Paint(Battle b,Camera camera,string map)
    {
        // map to nazwa mapy spoza Last Stand, dziś tylko samouczka.
        if(map==null && b.land!=Land.Crossroads) map=b.land.ToString();
        var photo=map!=null ? Resources.Load<Texture2D>("Mapy/Minimapa-"+map) : GameArt.Load().Icon("Minimapa");
        if(texture==null || source!=photo)
        {
            source=photo;
            Dispose();
            texture=new Texture2D(N,N,TextureFormat.RGBA32,false) { filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp };
            land=photo.GetPixels32();
            pixels=new Color32[N*N];
        }
        System.Array.Copy(land,pixels,land.Length);
        var burnt=new Color32(74,51,96,255);
        for(int t=0;t<b.Sides;t++) if(b.Infernal(t) && b.hp[t]>0 && b.SeesCastle(0,t)) Dot(b.HomeX(t),b.HomeZ(t),Battle.TaintRadius*N/Span,burnt);
        foreach(var s in b.taints) if(b.Sees(0,s.x,s.z)) Dot(s.x,s.z,Battle.CreepRadius*N/Span,burnt);
        if(b.TideLeft>0)
        {
            var wave=new Color32(52,132,140,255);
            if(b.TideAtCentre) Dot(0,0,Battle.TideCentre*N/Span,wave); else foreach(var c in b.camps) Dot(c.x,c.z,Battle.TideSide*N/Span,wave);
        }
        if(b.elapsed-b.SlideTime<4) foreach(var c in b.camps) Dot(c.x,c.z,Battle.SlideRadius*N/Span,Light);
        if(b.LavaRoads>=0) for(int i=0;i<4;i++) if(b.Closed(i)) { Dot(b.camps[i].x,b.camps[i].z,Battle.LavaRadius*N/Span,new Color32(70,28,20,255)); Dot(b.camps[i].x,b.camps[i].z,Battle.LavaRadius*N/Span-1.6f,new Color32(240,96,28,255)); }
        if(b.RiftRadius>0) { Dot(0,0,b.RiftRadius*N/Span,new Color32(40,20,60,255)); Dot(0,0,b.RiftRadius*N/Span-1.6f,new Color32(150,60,215,255)); }
        if(b.Blind) Snow(b);
        foreach(var f in b.units) if(b.Sees(0,f.x,f.z)) Dot(f.x,f.z,2.6f,Ink);
        foreach(var f in b.units) if(b.Sees(0,f.x,f.z)) Dot(f.x,f.z,1.9f,Skin.Side(f.team));
        for(int t=0;t<b.Sides;t++)
        {
            for(int i=t;i<8;i+=4) { var body=b.heroes[i]?.Body; if(body!=null && b.Sees(0,body.x,body.z)) Mark(body.x,body.z,3.4f,Skin.Side(t)); }
            for(int l=0;l<b.Lanes;l++) if(b.gateHp[b.Slot(t,l)]>0 && b.SeesGate(0,b.Slot(t,l))) Mark(b.GateAtX(t,l),b.GateAtZ(t,l),3,Skin.Side(t));
            var side=b.hp[t]>0?(Color32)Skin.Side(t):Neutral;
            // Zamku w zamieci nie widać, zostaje mała kropka: w tym rogu mieszka ten rywal.
            if(b.SeesCastle(0,t)) Mark(b.HomeX(t),b.HomeZ(t),8,side); else Dot(b.HomeX(t),b.HomeZ(t),3.4f,Color32.Lerp(side,Drift,.35f));
        }
        if(b.beast!=null && b.Sees(0,b.beast.x,b.beast.z,1)) { Mark(b.beast.x,b.beast.z,6,new Color32(255,199,64,255)); Dot(b.beast.x,b.beast.z,3,Ink); }
        // Cel superbroni miga.
        foreach(var d in b.dooms) if(Mathf.Repeat(Time.unscaledTime*2.5f,1)<.5f) Mark(b.HomeX(d.target),b.HomeZ(d.target),11,new Color32(255,70,40,255));
        if(b.four) for(int i=0;i<4;i++)
        {
            var c=b.camps[i];
            int owner=b.KnownCamp(0,i);
            Mark(c.TentX,c.TentZ,5,c.Contested && b.SeesCamp(0,i)?Hot:owner<0?Light:(Color32)Skin.Side(owner));
        }
        if(b.land==Land.Mine) Mark(0,8.2f,5.5f,b.MineShut?Ink:b.MineOwner<0?Light:(Color32)Skin.Side(b.MineOwner));
        var look=camera.transform.forward;
        var center=camera.transform.position-look*(camera.transform.position.y/look.y);
        float w=camera.orthographicSize*camera.aspect, h=camera.orthographicSize/Mathf.Abs(look.y);
        int left=Pixel(center.x-w),right=Pixel(center.x+w),low=Pixel(center.z-h),high=Pixel(center.z+h);
        for(int k=0;k<2;k++)
        {
            for(int x=left;x<=right;x++) pixels[Mathf.Min(N-1,low+k)*N+x]=pixels[Mathf.Max(0,high-k)*N+x]=Light;
            for(int y=low;y<=high;y++) pixels[y*N+Mathf.Min(N-1,left+k)]=pixels[y*N+Mathf.Max(0,right-k)]=Light;
        }
        texture.SetPixels32(pixels);
        texture.Apply(false);
    }

    public void Draw(Rect r,Battle b,Camera camera,System.Action<Vector2> jump,string map=null)
    {
        if(Event.current.type==EventType.Repaint)
        {
            if(texture==null || Time.unscaledTime>=next)
            {
                Paint(b,camera,map);
                next=Time.unscaledTime+.1f;
            }
            Skin.Fill(Skin.Grow(r,3),Skin.Ink,15);
            GUI.DrawTexture(r,texture,ScaleMode.StretchToFill,false,0,Color.white,0,12*Skin.U);
            Skin.Frame(r,Skin.Wood,2,12);
        }
        var mouse=Event.current.mousePosition;
        if(!Skin.Tap(r,out _)) return;
        jump(new Vector2(((mouse.x-r.x)/r.width-.5f)*Span,(.5f-(mouse.y-r.y)/r.height)*Span));
        next=0;
    }

    public void Dispose()
    {
        if(texture!=null) Object.Destroy(texture);
    }
}
