using UnityEngine;

// A single texture keeps the cost of the overview independent of UI draw calls per unit.
public sealed class TacticalMap
{
    const int N=144;
    const float Span=54;
    readonly Color32[] land=new Color32[N*N], pixels=new Color32[N*N];
    Texture2D texture;
    float next;
    static readonly Color32 Ground=new Color32(23,39,48,255), Road=new Color32(61,83,91,255);
    static readonly Color32 Light=new Color32(212,224,225,255), Neutral=new Color32(124,133,143,255);

    public TacticalMap()
    {
        for(int y=0;y<N;y++)
            for(int x=0;x<N;x++)
            {
                float a=Mathf.Abs(World(x)),b=Mathf.Abs(World(y));
                bool edge=Mathf.Max(a,b)<=20 && Mathf.Max(a,b)>18;
                bool diagonal=Mathf.Abs(a-b)<1.3f && a<19 && b<19;
                land[y*N+x]=edge || diagonal ? Road : Ground;
            }
    }

    static int Pixel(float value) => Mathf.Clamp(Mathf.RoundToInt((value/Span+.5f)*(N-1)),0,N-1);
    static float World(int value) => ((float)value/(N-1)-.5f)*Span;

    void Dot(float x,float z,int radius,Color32 color)
    {
        int a=Pixel(x),b=Pixel(z);
        for(int j=Mathf.Max(0,b-radius);j<=Mathf.Min(N-1,b+radius);j++)
            for(int i=Mathf.Max(0,a-radius);i<=Mathf.Min(N-1,a+radius);i++)
                pixels[j*N+i]=color;
    }

    void Paint(Battle b,Camera camera)
    {
        if(texture==null)
            texture=new Texture2D(N,N,TextureFormat.RGBA32,false) {filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};
        System.Array.Copy(land,pixels,land.Length);
        foreach(var f in b.units)
            Dot(f.x,f.z,f.kind==Hero.Kind?2:1,BattleHud.SideColor(f.team));
        foreach(var c in b.camps)
            Dot(c.TentX,c.TentZ,3,c.Contested?(Color32)Color.magenta:c.Owner<0?Light:(Color32)BattleHud.SideColor(c.Owner));
        for(int t=0;t<4;t++)
        {
            Dot(Battle.X(t),Battle.Z(t),6,Ground);
            Dot(Battle.X(t),Battle.Z(t),4,b.hp[t]>0?(Color32)BattleHud.SideColor(t):Neutral);
        }
        var look=camera.transform.forward;
        var center=camera.transform.position-look*(camera.transform.position.y/look.y);
        float w=camera.orthographicSize*camera.aspect;
        float h=camera.orthographicSize/Mathf.Abs(look.y);
        int left=Pixel(center.x-w),right=Pixel(center.x+w),low=Pixel(center.z-h),high=Pixel(center.z+h);
        for(int x=left;x<=right;x++) pixels[low*N+x]=pixels[high*N+x]=Light;
        for(int y=low;y<=high;y++) pixels[y*N+left]=pixels[y*N+right]=Light;
        texture.SetPixels32(pixels);
        texture.Apply(false);
    }

    public void Draw(Rect r,Battle b,Camera camera,System.Action<Vector2> jump)
    {
        if(Event.current.type==EventType.Repaint)
        {
            if(texture==null || Time.unscaledTime>=next)
            {
                Paint(b,camera);
                next=Time.unscaledTime+.1f;
            }
            GUI.DrawTexture(r,texture);
        }
        var mouse=Event.current.mousePosition;
        if(GUI.Button(r,GUIContent.none,GUIStyle.none))
        {
            jump(new Vector2(((mouse.x-r.x)/r.width-.5f)*Span,(.5f-(mouse.y-r.y)/r.height)*Span));
            next=0;
        }
    }

    public void Dispose()
    {
        if(texture!=null) Object.Destroy(texture);
    }
}
