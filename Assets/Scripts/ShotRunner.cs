#if LASTSTAND_SHOTS
using System.Collections;
using System.IO;
using System.Linq;
using UnityEngine;

// Automatyczne zdjęcia ekranów gry na komputerze. Wchodzi tylko do budowania z definicją LASTSTAND_SHOTS.
public sealed class ShotRunner : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod] static void Begin() => new GameObject("Zdjęcia").AddComponent<ShotRunner>();
    string folder="shots";
    static string Arg(string name,string other) { var a=System.Environment.GetCommandLineArgs(); int i=System.Array.IndexOf(a,name); return i<0?other:a[i+1]; }
    IEnumerator Shot(string name,int wait=30)
    {
        for(int i=0;i<wait;i++) yield return null;
        yield return new WaitForEndOfFrame();
        var t=new Texture2D(Screen.width,Screen.height,TextureFormat.RGB24,false);
        t.ReadPixels(new Rect(0,0,Screen.width,Screen.height),0,0);
        File.WriteAllBytes(Path.Combine(folder,name+".raw"),t.GetRawTextureData());
        File.WriteAllText(Path.Combine(folder,"size.txt"),Screen.width+" "+Screen.height);
        Destroy(t);
    }
    static void Advance(Battle b,float seconds,Commander player)
    {
        for(int i=0;i<seconds && !b.Ended;i++) { player.Decide(b); b.Step(1); }
    }
    IEnumerator Start()
    {
        Application.runInBackground=true;
        folder=Arg("-shots",folder);
        Directory.CreateDirectory(folder);
        string only=Arg("-only","all");
        bool Want(string s) => only=="all" || only.Split(',').Contains(s);
        yield return null;
        var g=FindFirstObjectByType<Prototype>();
        if(Want("menu")) yield return Shot("01-menu",40);
        g.Play(null,true);
        if(Want("perki")) yield return Shot("02-perki");
        var b=g.Sim;
        b.Choose(0,Perk.Halberds); g.Base();
        if(Want("start")) yield return Shot("03-start",50);
        var p=new Commander(0,Opening.Army);
        Advance(b,150,p);
        g.Paused=false; g.Base();
        if(Want("walka")) yield return Shot("04-walka",90);
        if(Want("srodek")) { g.Jump(Vector2.zero); yield return Shot("05-srodek",60); }
        if(Want("calosc")) { g.Overview(); yield return Shot("06-calosc",60); g.Base(); }
        if(Want("armia")) { g.Hud.OpenCastle(); yield return Shot("07-armia",40); }
        if(Want("oddzialy")) { g.Hud.Show(2); yield return Shot("08-oddzialy"); g.Hud.Show(2,1); yield return Shot("09-umiejetnosc"); }
        if(Want("koszary")) { g.Front(1); g.Hud.OpenGate(); yield return Shot("10-koszary",50); }
        if(Want("obrona")) { g.Hud.Show(4); yield return Shot("11-obrona"); }
        if(Want("bohater")) { g.Hud.Show(5); yield return Shot("12-bohater"); }
        if(Want("obozy")) { g.Hud.OpenCamps(); yield return Shot("13-obozy"); }
        if(Want("rywal")) { g.Rival(1); g.Hud.OpenRival(1); yield return Shot("14-rywal",60); }
        g.Hud.Close();
        if(Want("jednostka")) { g.Base(); for(int i=0;i<40;i++) yield return null; b.selected=b.units.FirstOrDefault(u=>u.team==0 && u.kind==5) ?? b.units.First(u=>u.team==0); yield return Shot("15-jednostka"); b.selected=null; }
        if(Want("pauza")) { g.Menu(); yield return Shot("16-pauza"); g.Resume(); }
        if(Want("pozno")) { Advance(b,500,p); g.Base(); yield return Shot("17-pozno",60); g.Overview(); yield return Shot("18-pozno-calosc",60); }
        if(Want("wyniki")) { Advance(b,3000,p); yield return Shot("19-wyniki",60); }
        if(Want("pojedynek"))
        {
            g.Play(Opening.Army,false); b=g.Sim; b.Choose(0,Perk.Banner); p=new Commander(0,Opening.Market);
            Advance(b,140,p); g.Paused=false; yield return Shot("20-pojedynek",60);
            b.Summon(0,0); g.Hud.OpenGate(); yield return Shot("21-pojedynek-koszary",40);
        }
        if(Want("testy")) { g.Play(null,false); yield return Shot("22-testy",240); g.Hud.Show(100); yield return Shot("23-testy-panel"); }
        if(Want("tempo"))
        {
            // Pomiar klatek przy pełnej mapie.
            QualitySettings.vSyncCount=0; Application.targetFrameRate=1000;
            g.Play(null,true); b=g.Sim; b.Choose(0,Perk.Camps); p=new Commander(0,Opening.Army); Advance(b,600,p); g.Paused=false; g.Overview();
            for(int i=0;i<60;i++) yield return null;
            float t=Time.realtimeSinceStartup; int n=0; while(Time.realtimeSinceStartup-t<5) { n++; yield return null; }
            Debug.Log($"TEMPO {n/(Time.realtimeSinceStartup-t):0} FPS, jednostek {b.units.Count}, trójkątów {g.Field.Triangles}");
        }
        if(Want("klik")) yield return Clicks(g);
        Application.Quit();
    }

    // Prawdziwe zdarzenia dotyku podane interfejsowi, bez ruszania myszą komputera.
    Prototype target; Rect? press; bool up;
    void OnGUI()
    {
        if(press==null || Event.current.type!=EventType.Repaint) return;
        var real=Event.current;
        Event.current=new Event { type=up?EventType.MouseUp:EventType.MouseDown,button=0,mousePosition=press.Value.center };
        target.Hud.Draw(target);
        Event.current=real;
        press=null;
    }
    IEnumerator Click(Rect r)
    {
        for(int i=0;i<2;i++) { up=i==1; press=r; while(press!=null) yield return null; }
        for(int i=0;i<20;i++) yield return null;
    }
    static object Get(object o,string name) => o.GetType().GetField(name,System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).GetValue(o);
    static void Expect(string what,bool ok) => Debug.Log("KLIK "+(ok?"OK ":"BLAD ")+what);
    IEnumerator Clicks(Prototype g)
    {
        target=g;
        g.Play(null,true);
        var b=g.Sim;
        for(int i=0;i<5;i++) yield return null;
        float x=(Skin.W-836)/2;
        yield return Click(Skin.At(x+280,60+Skin.H/2-30,276,Skin.H/2-36));
        Expect("perk Wojenne Obozy",b.magic[0].Choice==Perk.Camps);
        yield return Click(Skin.At(Skin.W/2-95,Skin.H/2-34,190,68));
        Expect("start bitwy",!g.Paused);
        yield return Click(Skin.At(Skin.W-158,8,48,46));
        Expect("pauza",g.Paused);
        yield return Click(Skin.At(Skin.W-106,8,48,46));
        Expect("tempo 2x",g.Speed==2);
        for(int i=0;i<60;i++) b.Step(1);
        string Page() => Get(g.Hud,"page").ToString();
        yield return Click(Skin.At(Skin.W-84,Skin.H-84,76,75));
        Expect("otwarcie ulepszeń",Page()=="Army");
        float dx=Skin.W-376; int gold=b.economies[0].Gold;
        yield return Click(Skin.At(dx+10,4+109+60,352,58));
        Expect("zakup broni białej za "+(gold-b.economies[0].Gold),b.economies[0].Tech(Upgrade.Melee)==1);
        string[] pages={ "Army","Units","Gate","Defence","Hero" };
        for(int i=4;i>=0;i--) { yield return Click(Skin.At(dx+10+i*70.6f,58,68,50)); Expect("zakładka "+pages[i],Page()==pages[i]); }
        for(int i=0;i<120 && b.economies[0].Gold<300;i++) b.Step(1);
        g.Hud.OpenGate(); b.lane=1; yield return null;
        yield return Click(Skin.At(dx+10+2*118,4+110,115,44));
        Expect("linia prawa",b.lane==2);
        yield return Click(Skin.At(dx+10,4+160+206,352,66));
        Expect("koszary II na prawej",b.economies[0].Level(2)==2);
        yield return Click(Skin.At(dx+318,12,46,44));
        Expect("zamknięcie szuflady",Page()=="None");
        for(int i=0;i<200 && b.economies[0].Gold<120;i++) b.Step(1);
        yield return Click(Skin.At(Skin.W-150,Skin.H-76,62,67));
        yield return Click(Skin.At(dx+12,4+364,348,62));
        Expect("bohater",b.heroes[0].Body!=null);
        g.Hud.Close(); for(int i=0;i<30;i++) yield return null;
        int casts=b.magic[0].Casts;
        yield return Click(Skin.At(Skin.W-150,Skin.H-140,69,59));
        Expect("okrzyk",b.magic[0].Casts==casts+1);
        yield return Click(Skin.At(8,60,104,40)); Expect("obozy",Page()=="Camps"); g.Hud.Close();
        var pick=g.GetType().GetMethod("Pick",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic);
        void Touch(Vector3 w) => pick.Invoke(g,new object[]{ (Vector2)g.View.WorldToScreenPoint(w) });
        g.Base(); for(int i=0;i<90;i++) yield return null;
        b.ClearUnits();
        Touch(new Vector3(Battle.X(0),1.6f,Battle.Z(0))); Expect("dotknięcie zamku",Page()=="Army");
        Touch(new Vector3(Battle.GX(0,0),.8f,Battle.GZ(0,0))); Expect("dotknięcie lewych koszar",Page()=="Gate" && b.lane==0);
        Touch(new Vector3(-27,0,-8)); Expect("dotknięcie trawy zamyka",Page()=="None");
        yield return Click(Skin.At(9,Skin.H-157,148,148));
        for(int i=0;i<90;i++) yield return null;
        var look=g.View.transform.position+g.View.transform.forward*70;
        Expect("minimapa prowadzi na środek",new Vector2(look.x,look.z).magnitude<1);
        yield return Click(Skin.At(Skin.W-54,8,46,46)); Expect("menu pauzy",(bool)Get(g,"confirmExit"));
        // Karta żołnierza i szuflada nie przepuszczają dotyku do przycisków pod spodem.
        g.Resume(); b.Step(12); b.selected=b.units.First(u=>u.team==0); b.lane=2; g.Paused=true; yield return null;
        yield return Click(Skin.At(230,Skin.H-60,40,40)); Expect("karta zasłania",b.lane==2 && b.selected!=null);
        yield return Click(Skin.At(6+286-54,Skin.H-254+8,46,44)); Expect("zamknięcie karty",b.selected==null);
    }
}
#endif
