using System.Collections.Generic;
using UnityEngine;

// Wspólny wygląd interfejsu: grube obwódki, pergamin i przyciski z krawędzią. Wymiary są w jednostkach,
// ekran ma zawsze 480 jednostek wysokości. Każdy panel zgłasza swój obszar, więc dotyk nie trafia w mapę pod nim.
public static class Skin
{
    public static readonly Color Ink=new Color32(43,28,20,255), Dark=new Color32(52,36,28,232), Paper=new Color32(255,243,216,255), Sand=new Color32(243,222,178,255),
        Shade=new Color32(222,192,140,255), Wood=new Color32(134,82,48,255), Gold=new Color32(255,199,64,255), Green=new Color32(122,201,76,255), Blue=new Color32(74,150,246,255),
        Red=new Color32(236,82,68,255), Grey=new Color32(200,184,154,255), Brown=new Color32(112,80,56,255), White=new Color32(255,250,238,255), Mint=new Color32(150,240,140,255), Violet=new Color32(160,110,240,255);
    static readonly Color[] sides={ new Color32(74,150,246,255),new Color32(236,82,68,255),new Color32(250,176,44,255),new Color32(52,190,116,255) };
    public static Color Side(int t) => t<0||t>3 ? Grey : sides[t];

    // Obszar panelu, który leży nad rysowanymi teraz przyciskami i zabiera im dotyk.
    public static Rect Cover;
    // Samouczek: dotyk działa tylko w tym polu. Null oznacza cały ekran.
    public static Rect? Only;
    public static float U=1;
    public static float W, H;
    static Vector2 origin;
    static GUIStyle style;
    static List<Rect> zones=new List<Rect>(), next=new List<Rect>();
    static int zoneFrame=-1;

    public static void Begin()
    {
        var safe=Screen.safeArea;
        U=Mathf.Min(safe.height/480f,safe.width/853f);
        W=safe.width/U; H=safe.height/U;
        Cover=default;
        Only=null;
        origin=new Vector2(safe.x,Screen.height-safe.yMax);
        style ??= new GUIStyle { font=Resources.Load<Font>("Roboto-Black"),wordWrap=false,clipping=TextClipping.Overflow,richText=false };
        if(Event.current.type==EventType.Repaint && zoneFrame!=Time.frameCount)
        {
            zoneFrame=Time.frameCount;
            (zones,next)=(next,zones);
            next.Clear();
        }
    }
    public static void Forget() { zones.Clear(); next.Clear(); }
    // Punkt w układzie Input.mousePosition.
    public static bool Blocks(Vector2 p)
    {
        if(Only!=null) return true;
        p.y=Screen.height-p.y;
        foreach(var r in zones) if(r.Contains(p)) return true;
        foreach(var r in next) if(r.Contains(p)) return true;
        return false;
    }
    public static void Zone(Rect r) { if(Event.current.type==EventType.Repaint) next.Add(r); }
    public static Rect At(float x,float y,float w,float h) => new Rect(origin.x+x*U,origin.y+y*U,w*U,h*U);
    public static Rect In(Rect r,float x,float y,float w,float h) => new Rect(r.x+x*U,r.y+y*U,w*U,h*U);
    public static Rect Grow(Rect r,float d) => new Rect(r.x-d*U,r.y-d*U,r.width+2*d*U,r.height+2*d*U);
    static bool Painting => Event.current.type==EventType.Repaint;

    // Na telefonie ekran sam koduje barwy (sRGB), na komputerze robi to shader interfejsu.
    // Bez tej poprawki te same przyciski na telefonie są wyblakłe.
    static readonly bool linear=QualitySettings.activeColorSpace==ColorSpace.Linear, phone=Application.isMobilePlatform;
    static Color Tint(Color c) => linear && phone ? c.linear : c;
    static Color TextTint(Color c) => linear && !phone ? c.gamma : c;
    public static void Fill(Rect r,Color c,float radius=0)
    {
        if(!Painting || r.width<=0 || r.height<=0) return;
        if(!GUI.enabled) c.a*=.6f;
        GUI.DrawTexture(r,Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,Tint(c),0,Mathf.Min(radius*U,Mathf.Min(r.width,r.height)*.5f));
    }
    public static void Frame(Rect r,Color c,float width,float radius)
    {
        if(Painting) GUI.DrawTexture(r,Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,Tint(c),width*U,Mathf.Min(radius*U,Mathf.Min(r.width,r.height)*.5f));
    }
    // Ciemna plakietka nad mapą.
    public static void Pill(Rect r,float radius=12) { Fill(r,Dark,radius); Frame(r,Ink,1.6f,radius); }
    public static void Sheet(Rect r,float radius=16)
    {
        Fill(new Rect(r.x,r.y+4*U,r.width,r.height),new Color(0,0,0,.28f),radius);
        Fill(r,Ink,radius); Fill(Grow(r,-2),Wood,radius-2); Fill(Grow(r,-5),Paper,radius-5);
    }
    public static void Card(Rect r,Color c,float radius=9) { Fill(r,Color.Lerp(c,Ink,.35f),radius); Fill(Grow(r,-1.4f),c,radius-1.4f); }
    public static void Icon(Rect r,string name,float alpha=1,bool grey=false)
    {
        if(!Painting) return;
        var t=GameArt.Load().Icon(name);
        if(t) GUI.DrawTexture(r,t,ScaleMode.ScaleToFit,true,0,Tint(grey?new Color(.45f,.42f,.4f,alpha):new Color(1,1,1,alpha)),0,0);
    }
    public static void Text(Rect r,string value,float size,Color color,TextAnchor align=TextAnchor.MiddleCenter,bool wrap=false)
    {
        if(!Painting || string.IsNullOrEmpty(value)) return;
        value=Language.Say(value);
        style.fontSize=Mathf.Max(1,Mathf.RoundToInt(size*U));
        style.alignment=align;
        style.wordWrap=wrap;
        style.normal.textColor=TextTint(color);
        if(!wrap)
        {
            // Zbyt długi napis maleje, zamiast wychodzić poza ramkę.
            float w=style.CalcSize(Content(value)).x;
            if(w>r.width) style.fontSize=Mathf.Max(1,Mathf.FloorToInt(style.fontSize*r.width/w));
        }
        style.Draw(r,Content(value),false,false,false,false);
    }
    static readonly GUIContent content=new GUIContent();
    static GUIContent Content(string s) { content.text=s; return content; }
    public static float Width(string value,float size) { value=Language.Say(value); style.fontSize=Mathf.RoundToInt(size*U); style.wordWrap=false; return style.CalcSize(Content(value)).x/U; }
    // Napis z ciemną obwódką czytelny na każdym tle.
    public static void Bold(Rect r,string value,float size,Color color,TextAnchor align=TextAnchor.MiddleCenter)
    {
        float d=Mathf.Max(1,size*.075f*U);
        for(int i=0;i<4;i++) Text(new Rect(r.x+(i%2==0?-d:d),r.y+(i<2?-d:d),r.width,r.height),value,size,Ink,align);
        Text(new Rect(r.x,r.y+d*1.9f,r.width,r.height),value,size,Ink,align);
        Text(r,value,size,color,align);
    }
    public static void Bar(Rect r,float part,Color color)
    {
        Fill(r,Ink,20);
        var inner=Grow(r,-1.5f);
        Fill(inner,new Color32(98,76,62,255),20);
        part=Mathf.Clamp01(part);
        if(part<=0) return;
        inner.width=Mathf.Max(inner.height,inner.width*part);
        Fill(inner,color,20);
        Fill(new Rect(inner.x+inner.height*.3f,inner.y+inner.height*.16f,inner.width-inner.height*.6f,inner.height*.26f),new Color(1,1,1,.34f),20);
    }

    // Dotyk liczy się po puszczeniu palca na tym samym polu.
    public static bool Tap(Rect r,out bool down)
    {
        int id=GUIUtility.GetControlID(FocusType.Passive);
        var e=Event.current;
        bool inside=r.Contains(e.mousePosition) && !Cover.Contains(e.mousePosition) && (Only==null || Only.Value.Contains(e.mousePosition));
        Zone(r);
        down=GUIUtility.hotControl==id && inside;
        if(!GUI.enabled) return false;
        if(e.type==EventType.MouseDown && inside && e.button==0 && GUIUtility.hotControl==0) { GUIUtility.hotControl=id; e.Use(); }
        else if(e.type==EventType.MouseUp && GUIUtility.hotControl==id)
        {
            GUIUtility.hotControl=0;
            e.Use();
            if(inside) Sound.Click();
            return inside;
        }
        return false;
    }
    // Rysuje przycisk i zwraca pole na jego treść: wciśnięty opada o grubość krawędzi.
    public static bool Key(Rect r,Color c,out Rect face,float radius=11,bool lit=true)
    {
        bool hit=Tap(r,out bool down);
        if(!lit) c=Color.Lerp(c,Grey,.75f);
        float lip=3.5f*U, drop=down?lip*.75f:0;
        Fill(r,Ink,radius);
        var body=Grow(r,-1.8f);
        Fill(body,Color.Lerp(c,Ink,.42f),radius-1.8f);
        face=new Rect(body.x,body.y+drop,body.width,body.height-lip);
        Fill(face,down?Color.Lerp(c,Ink,.08f):c,radius-1.8f);
        Fill(new Rect(face.x+radius*.5f*U,face.y+1.6f*U,face.width-radius*U,2.4f*U),new Color(1,1,1,.36f),2);
        return hit;
    }
    public static bool Button(Rect r,string title,Color c,float size=17,bool enabled=true)
    {
        bool old=GUI.enabled;
        GUI.enabled=old && enabled;
        bool hit=Key(r,enabled?c:Grey,out var face);
        GUI.enabled=old;
        Text(Grow(face,-4),title,size,!enabled ? Brown : Bright(c)?Ink:White);
        return hit;
    }
    public static bool Bright(Color c) => c.r*.3f+c.g*.59f+c.b*.11f>.6f;
}
