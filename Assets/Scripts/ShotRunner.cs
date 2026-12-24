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
        // -rasa grzyby robi te same zdjęcia drugą rasą.
        var race=Arg("-rasa","ludzie") switch { "grzyby"=>Race.Fungi, "kamienie"=>Race.Stones, "demony"=>Race.Demons, _=>Race.Humans };
        void New(Opening? rival,bool four) { g.Play(rival,four); g.Pick(race); }
        if(Want("zblizenia"))
        {
            // Każdy perk po dziesięciu minutach, z kamerą nad najgęstszą walką gracza.
            for(var slot=Perk.Order;slot<=Perk.Banner;slot++)
            {
                New(null,true); var m=g.Sim; m.Choose(0,Races.Pick(race,slot)); var lead=new Commander(0,Opening.Army);
                Advance(m,330+20*(int)slot,lead); for(int i=0;i<40 && m.heroes[0].Body==null;i++) { m.Summon(0,1); Advance(m,1,lead); }
                g.Paused=false; g.Base(); yield return Shot("30-"+(int)slot+"-baza",60);
                var eye=m.heroes[0].Body ?? m.units.First(u=>u.team==0); g.Jump(new Vector2(eye.x,eye.z)); yield return Shot("30-"+(int)slot+"-walka",70);
                if(slot==Perk.Camps) { g.CampAt(0); yield return Shot("30-"+(int)slot+"-oboz",60); }
            }
        }
        if(Want("portret"))
        {
            // Cała rasa w szeregu, twarzą do kamery.
            New(null,true); var m=g.Sim; m.Choose(0,Races.Pick(race,Perk.Order)); m.ClearUnits(); m.spores.Clear();
            Perk[] slots={ Perk.Order,Perk.Order,Perk.Banner,Perk.Banner,Perk.Banner,Perk.Halberds,Perk.Crossbows,Perk.Order,Perk.Priests };
            int[] kinds={ 0,1,2,3,4,0,1,2,3 };
            for(int i=0;i<9;i++)
                m.units.Add(new Fighter { id=70000+i,race=race,kind=kinds[i],perk=Races.Pick(race,slots[i]),stats=m.stats[race==Race.Demons?Battle.DemonStats+(i<5?i:i<8?i-5:5):race==Race.Stones?Battle.StoneStats+i:race==Race.Fungi?Battle.FungiStats+i:i],hp=999,
                    x=i<5?-3.6f+1.8f*i:-3.6f+2.4f*(i-5),z=i<5?1:-1.6f,yaw=90 });
            m.units.Add(new Fighter { id=70010,race=race,kind=Hero.Kind,perk=Races.Pick(race,Perk.Order),stats=m.heroes[0].Stats,hp=999,x=0,z=3.6f,yaw=90 });
            if(race==Race.Fungi)
            {
                for(int i=0;i<5;i++) m.spores.Add(new Spore { team=0,x=-3+1.5f*i,z=-3.4f,age=i,id=i });
                m.units.Add(new Fighter { id=70011,race=race,sprout=true,perk=Races.Pick(race,Perk.Order),stats=m.stats[Battle.SproutStats],hp=999,x=4.6f,z=-3.4f,yaw=90 });
            }
            if(race==Race.Demons)
            {
                m.units.Add(new Fighter { id=70012,race=race,kind=Hero.Kind,twin=true,perk=Perk.Gates,stats=m.heroes[4].Stats,hp=999,x=2.4f,z=3.6f,yaw=90 });
                m.units.Add(new Fighter { id=70013,race=race,kind=2,fiend=true,perk=Perk.Gates,stats=m.stats[Battle.FiendStats],hp=999,x=-3.4f,z=3.8f,yaw=90 });
            }
            foreach(var u in m.units) u.hp=u.stats.maxHp;
            g.Paused=false; g.Speed=0; g.Frame(0,.2f,5.2f); yield return Shot("40-portret",70);
        }
        if(race==Race.Demons && Want("demony"))
        {
            // Zamek na każdym poziomie, portal tuż przed demonem, niespętany demon i para bohaterów.
            New(null,true); var m=g.Sim; m.Choose(0,Perk.Gates); var lead=new Commander(0,Opening.Army);
            bool wild=false, pair=false; int seen=-1;
            for(int i=0;i<900 && !m.Ended && (!wild || !pair || seen<3);i++)
            {
                Advance(m,1,lead);
                int level=Battlefield.CastleLevel(m,0);
                if(level>seen) { seen=level; g.Paused=false; g.Speed=0; g.Frame(m.PortalX(0)+3,m.PortalZ(0)+1,7.5f); yield return Shot($"50-zamek-{level}",45); }
                if(!wild && m.portals[0].Breaking && m.portals[0].Wait>1)
                {
                    g.Paused=false; g.Speed=0; g.Frame(m.PortalX(0)+3,m.PortalZ(0)+1,7.5f); yield return Shot("51-ostrzezenie",45);
                    Advance(m,5,lead); var f=m.units.FirstOrDefault(u=>u.wild && u.owner==0);
                    if(f!=null) { wild=true; m.selected=f; g.Frame(f.x,f.z,6.5f); yield return Shot("52-niespetany",45); m.selected=null; }
                }
                m.Summon(0,1); m.Summon(0,1,true);
                var a=m.heroes[0].Body; var c=m.heroes[4].Body;
                if(!pair && a!=null && c!=null && a.close && m.elapsed>60) { pair=true; g.Frame(a.x,a.z,5.5f); yield return Shot("53-para",45); }
            }
            g.Speed=1;
            Debug.Log($"DEMONY wyszło {m.portals[0].Summoned}, uciekło {m.portals[0].Escaped}, poziom {seen}");
        }
        if(Want("budynki"))
        {
            // Baza po 0, 4 i 9 minutach, a na końcu zburzone koszary, które odrastają.
            New(null,true); var m=g.Sim; m.Choose(0,Races.Pick(race,Perk.Order)); var lead=new Commander(0,Opening.Army);
            g.Paused=false; g.Base(); yield return Shot("50-start",150);
            Advance(m,240,lead); yield return Shot("51-srodek",60);
            Advance(m,300,lead); yield return Shot("52-koniec",60);
            for(int l=0;l<3;l++) if(l!=1) m.gateHp[m.Slot(0,l)]=0;
            Advance(m,35,lead); yield return Shot("53-ruiny",60);
        }
        if(Want("blisko"))
        {
            // Walka z bliska: kamera nad największym skupiskiem wojsk i zarodników.
            foreach(var slot in new[]{ Perk.Order,Perk.Camps,Perk.Banner })
            {
                New(null,true); var m=g.Sim; m.Choose(0,Races.Pick(race,slot)); var lead=new Commander(0,Opening.Army); Advance(m,300,lead);
                for(int k=0;k<4;k++)
                {
                    Advance(m,13,lead);
                    float best=-1; Fighter eye=null;
                    foreach(var u in m.units)
                    {
                        float mine=0,foes=0;
                        foreach(var v in m.units) if((v.x-u.x)*(v.x-u.x)+(v.z-u.z)*(v.z-u.z)<16) { if(v.team==0) mine++; else foes++; }
                        foreach(var v in m.spores) if((v.x-u.x)*(v.x-u.x)+(v.z-u.z)*(v.z-u.z)<16) mine+=.5f;
                        if(Mathf.Min(mine,foes)>best) { best=Mathf.Min(mine,foes); eye=u; }
                    }
                    g.Paused=false; g.Frame(eye.x,eye.z,6.5f); yield return Shot($"41-{(int)slot}-{k}",35);
                }
                if(slot==Perk.Camps)
                {
                    int own=System.Array.FindIndex(m.camps,c=>c.Owner>=0 && m.magic[c.Owner].Choice==Perk.Rings);
                    if(own>=0) { g.Frame(m.camps[own].x,m.camps[own].z,6.5f); yield return Shot("42-krag",50); }
                }
            }
        }
        New(null,true);
        if(Want("perki")) yield return Shot("02-perki");
        var b=g.Sim;
        b.Choose(0,Races.Pick(race,Perk.Halberds)); g.Base();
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
        if(Want("jednostka")) { g.Base(); for(int i=0;i<40;i++) yield return null; b.selected=b.units.FirstOrDefault(u=>u.team==0 && u.kind==5) ?? b.units.First(u=>u.team==0); yield return Shot("15-jednostka"); b.selected=b.units.FirstOrDefault(u=>u.team==0 && u.kind==3) ?? b.selected; yield return Shot("15-jednostka-mag"); b.selected=null; }
        if(Want("pauza")) { g.Menu(); yield return Shot("16-pauza"); g.Resume(); }
        if(Want("pozno")) { Advance(b,500,p); g.Base(); yield return Shot("17-pozno",60); g.Overview(); yield return Shot("18-pozno-calosc",60); }
        if(Want("wyniki")) { Advance(b,3000,p); yield return Shot("19-wyniki",60); }
        if(Want("pojedynek"))
        {
            New(Opening.Army,false); b=g.Sim; b.Choose(0,Races.Pick(race,Perk.Banner)); p=new Commander(0,Opening.Market);
            Advance(b,140,p); g.Paused=false; yield return Shot("20-pojedynek",60);
            b.Summon(0,0); g.Hud.OpenGate(); yield return Shot("21-pojedynek-koszary",40);
        }
        if(Want("testy")) { g.Play(null,false); yield return Shot("22-testy",240); g.Hud.Show(100); yield return Shot("23-testy-panel"); }
        if(Want("tempo"))
        {
            // Pomiar klatek przy pełnej mapie.
            QualitySettings.vSyncCount=0; Application.targetFrameRate=1000;
            New(null,true); b=g.Sim; b.Choose(0,Races.Pick(race,Perk.Camps)); p=new Commander(0,Opening.Army); Advance(b,600,p); g.Paused=false; g.Overview();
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
        Rect Tab(int i) => Skin.At(x+158+i*138,5,134,46);
        yield return Click(Tab(1));
        Expect("rasa Lud Grzybni",g.Race==Race.Fungi && g.Sim.races[0]==Race.Fungi && g.Sim.Choosing && Races.All.All(r=>g.Sim.races.Contains(r)));
        yield return Click(Tab(2));
        Expect("rasa Kamienny Krąg",g.Race==Race.Stones && g.Sim.races[0]==Race.Stones && Races.All.All(r=>g.Sim.races.Contains(r)));
        yield return Click(Tab(3));
        Expect("rasa Demony",g.Race==Race.Demons && g.Sim.races[0]==Race.Demons && Races.All.All(r=>g.Sim.races.Contains(r)));
        yield return Click(Tab(0));
        Expect("powrót do ludzi",g.Race==Race.Humans && g.Sim.races[0]==Race.Humans);
        if(Arg("-rasa","ludzie")=="grzyby") yield return Click(Tab(1));
        if(Arg("-rasa","ludzie")=="kamienie") yield return Click(Tab(2));
        if(Arg("-rasa","ludzie")=="demony") yield return Click(Tab(3));
        b=g.Sim;
        yield return Click(Skin.At(x+280,78+Skin.H/2-39,276,Skin.H/2-45));
        Expect("perk na miejscu obozów",b.magic[0].Choice==Races.Pick(g.Race,Perk.Camps));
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
        bool tiles=b.economies[0].tree.techs.Length>6; // kafelki w dwóch kolumnach
        yield return Click(tiles ? Skin.At(dx+187,4+108,175,57) : Skin.At(dx+10,4+109+60,352,58));
        Expect("zakup ulepszenia za "+(gold-b.economies[0].Gold),b.economies[0].tree.techs.Any(q=>b.economies[0].Tech(q.item)==1) && b.economies[0].Gold<gold);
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
        if(g.Race==Race.Demons)
        {
            for(int i=0;i<200 && b.economies[0].Gold<100;i++) b.Step(1);
            b.lane=1;
            yield return Click(Skin.At(dx+84,130,68,130)); Expect("wybór Nergi",(bool)Get(g.Hud,"twin"));
            yield return Click(Skin.At(dx+12,4+364,348,62)); Expect("druga bohaterka",b.heroes[4].Body!=null);
            g.Hud.Close(); yield return null;
            yield return Click(Skin.At(8,104,164,40)); Expect("portal otwiera ulepszenia",Page()=="Army");
        }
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
        g.Resume(); b.Step(12); for(int i=0;i<30 && !b.units.Any(u=>u.team==0);i++) b.Step(1); b.selected=b.units.First(u=>u.team==0); b.lane=2; g.Paused=true; yield return null;
        yield return Click(Skin.At(230,Skin.H-60,40,40)); Expect("karta zasłania",b.lane==2 && b.selected!=null);
        yield return Click(Skin.At(6+286-54,Skin.H-254+8,46,44)); Expect("zamknięcie karty",b.selected==null);
    }
}
#endif
