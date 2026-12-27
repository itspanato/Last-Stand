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
        for(int i=0;i<seconds && !b.Ended;i++) { player?.Decide(b); b.Step(1); }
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
        // Zdjęcia i klikanie liczą współrzędne od lewego dolnego narożnika. Miejsca startu mają osobny test.
        g.Corner=0;
        g.Welcome=false;
        // Testy mają wszystkie rasy i nie ruszają Chwały gracza. Sam sklep sprawdza -only chwala.
        g.Chronicle.sandbox=true;
        g.Treasury.sandbox=true; g.Treasury.save=Rich();
        if(only=="bohaterowie") { yield return Heroes(g); Application.Quit(); yield break; }
        if(only=="wyniki") { yield return Ledgers(g); Application.Quit(); yield break; }
        if(only=="drabina") { yield return Ladders(g); Application.Quit(); yield break; }
        if(only=="jezyk") { yield return Languages(g); Application.Quit(); yield break; }
        if(only=="chwala") { yield return Glories(g); Application.Quit(); yield break; }
        if(Want("menu")) yield return Shot("01-menu",40);
        // -rasa grzyby robi te same zdjęcia drugą rasą.
        var race=Arg("-rasa","ludzie") switch { "grzyby"=>Race.Fungi, "kamienie"=>Race.Stones, "demony"=>Race.Demons, "nieumarli"=>Race.Undead, "bogoroby"=>Race.Makers, "roj"=>Race.Swarm, "siec"=>Race.Net, "lowcy"=>Race.Hunters, "bezcielesni"=>Race.Bodiless, "paladyni"=>Race.Paladins, "ksiezyc"=>Race.Moon, _=>Race.Humans };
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
                m.units.Add(new Fighter { id=70000+i,race=race,kind=kinds[i],perk=Races.Pick(race,slots[i]),stats=m.stats[Kin.New(race)?Battle.Stat(race,i<5?i:Mathf.Min(8,i+1)):race==Race.Makers?Battle.MakerStats+(i<5?i:i<8?i-5:3):race==Race.Undead?(i<5?Battle.UndeadStats+i:i==5?Battle.WardenStats:i==8?Battle.LichStats:Battle.UndeadStats+i-5):race==Race.Demons?Battle.DemonStats+(i<5?i:i<8?i-5:5):race==Race.Stones?Battle.StoneStats+i:race==Race.Fungi?Battle.FungiStats+i:i],hp=999,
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
            if(race==Race.Undead)
            {
                m.units.Add(new Fighter { id=70014,race=race,raised=true,stats=m.stats[Battle.SkeletonStats],hp=999,x=3.4f,z=3.6f,yaw=90 });
                m.units.Add(new Fighter { id=70015,race=race,kind=2,raised=true,colossus=true,stats=m.stats[Battle.ColossusStats],hp=999,x=-3.4f,z=3.8f,yaw=90 });
                for(int i=0;i<6;i++) m.bones.Add(new Bones { id=i+1,team=0,x=-3.6f+1.4f*i,z=-3.4f,age=1 });
            }
            if(race==Race.Makers)
            {
                // W drugim rzędzie zamiast powtórek: fanatyk i prototyp z czterema różnymi częściami.
                m.units.RemoveAll(u=>u.id>=70005 && u.id<70009);
                m.units.Add(new Fighter { id=70016,race=race,perk=Perk.Fanatics,stats=m.stats[Battle.FanaticStats],x=-3,z=-1.6f,yaw=90 });
                m.units.Add(new Fighter { id=70017,race=race,parts=new[]{ 1,1,1,1 },lessons=new int[4],size=1.2f,stats=m.IdolProfile(0,4),x=2.4f,z=-2.2f,yaw=90 });
            }
            if(Kin.New(race))
            {
                // W drugim rzędzie zamiast powtórek: zamienniki i ciała specjalne tej rasy, a na końcu bohater ze sklepu.
                m.units.RemoveAll(u=>u.id>=70005);
                for(int i=0,n=0;i<Kin.Block;i++)
                {
                    int form=i<5?-1:i;
                    if(form<0 || Folk.Troops[Fighter.NewModels+Kin.Offset(race)+form]==null) continue;
                    bool lead=form==Kin.HeroForm || form==Kin.AltHero;
                    m.units.Add(new Fighter { id=70020+n,race=race,kind=lead?Hero.Kind:form==8?2:form==7 && race==Race.Net?1:0,form=lead?-1:form,patron=form==Kin.AltHero,moonMax=0,stats=m.stats[Battle.Stat(race,lead?Kin.HeroForm:form)],x=-3.6f+2.4f*n++,z=-1.8f,yaw=90 });
                }
                // Elfy z coraz mniejszą maną, od pełnej do zera.
                if(race==Race.Moon) { int k=0; foreach(var u in m.units) if(u.kind!=Hero.Kind) { u.moonMax=30; u.moon=30-7*k++; } }
                if(race==Race.Paladins) foreach(var u in m.units.Take(3)) u.glare=.7f;
            }
            foreach(var u in m.units) u.hp=u.stats.maxHp;
            g.Paused=false; g.Speed=0; g.Frame(0,.2f,5.2f); yield return Shot("40-portret",70);
        }
        if(race==Race.Makers && Want("bogoroby")) yield return Makers(g);
        if(Kin.New(race) && Want("rasa")) yield return Kins(g,race);
        if(race==Race.Undead && Want("nieumarli"))
        {
            // Katedra na każdym poziomie, kości tuż przed dzwonem, samo uderzenie, zaklęcie i wstający bohater.
            New(null,true); var m=g.Sim; m.Choose(0,Perk.Colossi); var lead=new Commander(0,Opening.Army);
            int seen=-1; bool rose=false, tolled=false;
            for(int i=0;i<900 && !m.Ended && (!rose || !tolled || seen<3);i++)
            {
                Advance(m,1,lead);
                int level=Battlefield.CastleLevel(m,0);
                if(level>seen) { seen=level; g.Paused=false; g.Speed=0; g.Frame(m.PortalX(0)+3,m.PortalZ(0)+1,7.5f); yield return Shot($"50-zamek-{level}",45); }
                if(!tolled && m.bells[0].Wait==1 && m.BonesOf(0)>9)
                {
                    tolled=true; var s=m.bones.First(q=>q.team==0); float sx=s.x, sz=s.z;
                    g.Paused=false; g.Speed=0; g.Frame(sx,sz,6.5f); yield return Shot("51-kosci",45);
                    Advance(m,2,lead); yield return Shot("52-wstali",45);
                    g.Frame(m.PortalX(0)+3,m.PortalZ(0)+1,7.5f); yield return Shot("53-dzwon",45);
                }
                m.Summon(0,1);
                var a=m.heroes[0].Body;
                if(!rose && a!=null && m.elapsed>90) { a.attacker=1; a.incoming=99999; m.Step(1); rose=true; m.selected=a; g.Frame(a.x,a.z,5.5f); yield return Shot("54-wstaje",45); m.selected=null; }
            }
            g.Speed=1;
            Debug.Log($"NIEUMARLI dzwon {m.bells[0].Tolls}, wstało {m.bells[0].Raised}, poziom {seen}");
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
        if(Want("rozdroze"))
        {
            // Klasyczna mapa: opis w wyborze mapy, środek po trzeciej minucie i panel obozów bez Prastarego.
            g.Leave(); yield return null; yield return null; g.Hud.Lands=true; yield return Shot("r1-wybor-mapy",30); g.Hud.Lands=false;
            New(null,true); var c=g.Sim; c.Choose(0,Races.Pick(race,Perk.Order)); Advance(c,Battle.BeastStart-3,new Commander(0,Opening.Army));
            g.Paused=true; g.Jump(Vector2.zero); yield return Shot("r2-srodek-przed",50);
            Advance(c,6,null); yield return Shot("r3-srodek-po",30);
            Expect("Rozdroże bez Prastarego",!c.Haunted && c.beast==null && c.BeastWait==0);
            g.Hud.OpenCamps(); yield return Shot("r4-obozy",30); g.Hud.Close(); g.Paused=false;
        }
        if(Want("moce"))
        {
            // Pięć mechanik wersji 0.6.0: zaklęcie zamku, potwór, drugi perk, superbroń i rozkazy bohatera.
            g.Play(null,true,Land.Desert); g.Pick(race); var m=g.Sim; m.Choose(0,Races.Pick(race,Perk.Halberds)); var lead=new Commander(0,Opening.Army);
            g.Paused=false; g.Base();
            Advance(m,95,lead);
            for(int i=0;i<16;i++) Foe(m,1+i%3,Battle.X(0)+Battle.DX(0,i%3)*(4+i%5)+Battle.DZ(0,i%3)*(i%4-1.5f),Battle.Z(0)+Battle.DZ(0,i%3)*(4+i%5)-Battle.DX(0,i%3)*(i%4-1.5f));
            g.Frame(-15.5f,-14,11); m.Step(.1f); yield return Shot("60-przed-zakleciem",50);
            for(int i=0;i<200 && !m.CanWard(0);i++) { Foe(m,1,Battle.X(0)+Battle.DX(0,1)*4,Battle.Z(0)+Battle.DZ(0,1)*4); m.Step(1); }
            for(int i=0;i<14;i++) Foe(m,1+i%3,Battle.X(0)+Battle.DX(0,i%3)*(4+i%6)+Battle.DZ(0,i%3)*(i%4-1.5f),Battle.Z(0)+Battle.DZ(0,i%3)*(4+i%6)-Battle.DX(0,i%3)*(i%4-1.5f));
            m.Ward(0); m.Step(.35f); yield return Shot("61-zaklecie",10); m.Step(.6f); yield return Shot("61-zaklecie-2",6);
            m.ClearUnits();
            for(int i=0;i<400 && m.beast==null;i++) { Advance(m,1,null); if(m.BeastWait==6) { g.Jump(Vector2.zero); yield return Shot("62-leze",60); } }
            Advance(m,3,null); g.Jump(Vector2.zero); m.selected=m.beast; yield return Shot("63-potwor",50); m.selected=null;
            g.Hud.Show(6); yield return Shot("64-obozy"); g.Hud.Close();
            if(m.beast!=null) { m.beast.attacker=0; m.beast.incoming=99999; m.Step(.04f); } yield return Shot("65-nagroda",20);
            m.Claim(0,true); m.Step(2); yield return Shot("65-potwor-nasz",30);
            while(!m.CanChooseSecond(0) && !m.Ended) Advance(m,1,lead);
            g.Base(); yield return Shot("66-perk-przycisk",50); g.Hud.OpenSecond(); yield return Shot("67-drugi-perk",20);
            m.ChooseSecond(0,Races.Pick(race,Perk.Banner)); yield return null;
            m.Summon(0,0); Advance(m,8,null); g.Hud.Show(5); yield return Shot("68-rozkazy"); g.Hud.Show(4); yield return Shot("69-obrona"); g.Hud.Close();
            void Alive() { for(int t=0;t<4;t++) m.hp[t]=m.CastleMax(t); foreach(var e in m.economies) if(e!=m.economies[0] && m.elapsed>560) e.Spend(e.Gold); m.dooms.RemoveAll(d=>d.team!=0); }
            while(m.elapsed<602) { Alive(); Advance(m,1,lead); } Alive(); m.units.RemoveAll(u=>u.team!=0 && Mathf.Abs(u.x-Battle.X(0))+Mathf.Abs(u.z-Battle.Z(0))<16);
            m.economies[0].Prize(1500); g.Hud.Show(8); yield return Shot("70-superbron",40); g.Hud.Close();
            int aim=m.hp[1]>0?1:m.hp[2]>0?2:3; m.hp[aim]=m.CastleMax(aim); m.Fire(0,aim); g.Frame(Battle.X(aim)*.95f,Battle.Z(aim)*.9f,14); for(int i=0;i<6;i++) { m.Step(1); Alive(); } yield return Shot("71-leci",50); Alive();
            var shot=m.dooms.First(d=>d.team==0); for(int i=0;i<400 && shot.time>.9f;i++) { m.Step(.05f); Alive(); } g.Speed=0; yield return Shot("72-spada",12);
            m.Step(.55f); yield return Shot("72-spada-2",3); m.Step(.6f); yield return Shot("73-trafienie",3); g.Speed=1; yield return Shot("74-po",40);
            g.Rival(aim); g.Hud.OpenRival(aim); yield return Shot("75-rywal",50); g.Hud.Close();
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
                    int own=System.Array.FindIndex(m.camps,c=>c.Owner>=0 && m.magic[c.Owner].Has(Perk.Rings));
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
        if(only=="mapy") yield return LandShots(g,race);
        if(only=="samouczek") yield return Lessons(g);
        if(only=="dzwiek")
        {
            float music=Sound.Music, effects=Sound.Effects;
            g.Leave(); yield return Shot("60-menu",40);
            target=g;
            yield return Click(BattleHud.SoundSlider(true,0)); Expect("suwak muzyki",Mathf.Approximately(Sound.Music,.5f) && Mathf.Approximately(PlayerPrefs.GetFloat("sound.music",-1),.5f));
            yield return Click(BattleHud.SoundSlider(true,1)); Expect("suwak odgłosów",Mathf.Approximately(Sound.Effects,.5f));
            Sound.Music=music; Sound.Effects=effects;
            yield return SoundTest.Run(g,race,folder);
            g.Play(null,true); g.Sim.Choose(0,Races.Pick(g.Race,Perk.Order)); g.Paused=false; yield return Shot("61-gra",60); g.Menu(); yield return Shot("62-pauza",20);
        }
        Application.Quit();
    }

    static int extra=800000;
    static void Foe(Battle m,int team,float x,float z) => m.units.Add(new Fighter { id=++extra,team=team,race=Race.Humans,kind=extra%3,stats=m.stats[extra%3],hp=m.stats[extra%3].maxHp,x=x,z=z,attacker=team,dest=0,entry=1,lane=1 });

    // Prawdziwe zdarzenia dotyku podane interfejsowi, bez ruszania myszą komputera.
    Prototype target; Rect? press; bool up;
    void OnGUI()
    {
        if(press==null || Event.current.type!=EventType.Repaint) return;
        var real=Event.current;
        Event.current=new Event { type=up?EventType.MouseUp:EventType.MouseDown,button=0,mousePosition=press.Value.center };
        if((bool)Get(target,"menu")) target.Hud.Menu(target); else target.Hud.Draw(target);
        Event.current=real;
        press=null;
    }
    // Przycisk języka: z -jezyk test albo en. Zmiana działa od razu, a wybór zostaje w zapisie.
    IEnumerator Languages(Prototype g)
    {
        target=g;
        string first=Language.Code;
        yield return Shot("j1-menu",40);
        Expect("jest w czym wybierać",Language.Choice && first!="pl");
        Expect("napis przetłumaczony",Language.Say("Graj")!="Graj");
        yield return Click(BattleHud.LanguageKey); yield return Shot("j2-po-zmianie",20);
        Expect("przycisk wrócił do polskiego",Language.Code=="pl" && Language.Say("Graj")=="Graj" && PlayerPrefs.GetString("game.language")=="pl");
        yield return Click(BattleHud.LanguageKey);
        Expect("i z powrotem",Language.Code==first && PlayerPrefs.GetString("game.language")==first);
        PlayerPrefs.DeleteKey("game.language");
    }
    IEnumerator Click(Rect r)
    {
        for(int i=0;i<2;i++) { up=i==1; press=r; while(press!=null) yield return null; }
        for(int i=0;i<20;i++) yield return null;
    }
    static object Get(object o,string name) => o.GetType().GetField(name,System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).GetValue(o);
    static void Expect(string what,bool ok) => Debug.Log("KLIK "+(ok?"OK ":"BLAD ")+what);
    // Bogoroby: prawdziwy mecz prowadzony klikaniem. Części, wysyłka drogą, lekcja, Iskra i Dzień Stworzenia.
    // Nowsze rasy: własna strona, jej główny przycisk, zamki, walka, zaklęcie i superbroń.
    IEnumerator Kins(Prototype g,Race race)
    {
        target=g;
        g.Play(null,true); g.Pick(race); var b=g.Sim; b.Choose(0,Races.Pick(race,Perk.Order)); g.Paused=true;
        var lead=new Commander(0,Opening.Army);
        string Page() => Get(g.Hud,"page").ToString();
        void Hold() { for(int t=0;t<4;t++) if(b.hp[t]>0) b.hp[t]=b.CastleMax(t); for(int l=0;l<b.Lanes;l++) { int q=b.Slot(0,l); if(b.gateHp[q]>0) b.gateHp[q]=b.BarracksMax(0); } }
        void Go(int seconds) { for(int i=0;i<seconds && !b.Ended;i++) { lead.Decide(b); b.Step(1); Hold(); } }
        IEnumerator Look(string name,float x,float z,float size,int frames=50) { g.Hud.Close(); g.Paused=false; g.Speed=0; g.Frame(x,z,size); yield return Shot(name,frames); g.Paused=true; }
        for(int i=0;i<30;i++) yield return null;
        float hx=b.HomeX(0), hz=b.HomeZ(0);
        bool own=race<=Race.Bodiless;
        if(own) { yield return Click(Skin.At(8,104,164,43)); Expect("licznik otwiera stronę rasy",Page()=="Own"); yield return Shot("60-strona-poczatek",20); g.Hud.Close(); }
        if(race==Race.Bodiless)
        {
            // Prastary: puste miejsce przywołania, zaraz po przywołaniu i na ostatnim zwykłym poziomie.
            float sx=(hx+b.SeatX(0))/2, sz=(hz+b.SeatZ(0))/2; var ancient=b.heroes[0];
            yield return Look("51-prastary-puste-miejsce",sx,sz,6.5f);
            b.economies[0].Aid(1000); Expect("Prastary przywołany",b.Summon(0,1)); b.Step(.1f);
            yield return Look("52-prastary-poziom-1",sx,sz,6.5f);
            while(ancient.Level<Hero.MaxLevel) ancient.Rise(); ancient.Body.hp=ancient.Stats.maxHp; b.Step(.1f);
            yield return Look("53-prastary-poziom-8",sx,sz,6.5f); yield return Look("54-prastary-z-daleka",hx*.93f,hz*.93f,12);
            typeof(Prototype).GetMethod("Pick",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic,null,new[]{ typeof(Vector2) },null).Invoke(g,new object[]{ (Vector2)g.View.WorldToScreenPoint(new Vector3(b.SeatX(0),1.9f,b.SeatZ(0))) }); Expect("dotknięcie Prastarego",b.selected==ancient.Body);
        }
        int seen=-1; bool fought=false, special=false, cast=false;
        for(int i=0;i<900 && !b.Ended && (seen<3 || !fought || !cast);i++)
        {
            Go(1);
            b.Summon(0,1);
            int level=Battlefield.CastleLevel(b,0);
            if(level>seen) { seen=level; yield return Look($"50-zamek-{level}",hx*.93f,hz*.93f,8.5f); }
            var foes=b.units.Where(u=>u.team!=0 && u.team<4 && u.hp>0).ToArray();
            var mine=b.units.FirstOrDefault(u=>u.team==0 && u.hp>0 && foes.Count(f=>(f.x-u.x)*(f.x-u.x)+(f.z-u.z)*(f.z-u.z)<16)>=4);
            if(!fought && b.elapsed>150 && mine!=null) { fought=true; yield return Look("64-walka",mine.x,mine.z,6); yield return Look("65-walka-z-daleka",mine.x,mine.z,12); }
            if(!cast && b.elapsed>120 && b.CanWard(0)) { cast=true; b.Ward(0); b.Step(.7f); yield return Look("66-zaklecie",hx,hz,12.5f); }
            if(own && !special && b.elapsed>240)
            {
                bool ready=race==Race.Swarm?b.GeneGoal(0)>0:race==Race.Net?b.MergeWait(0)==0 && b.BestMerge(0,-1,out _,out _):race==Race.Hunters?b.MarkWait(0)==0 && foes.Any(f=>b.CanMark(0,f) && (f.x-hx)*(f.x-hx)+(f.z-hz)*(f.z-hz)<400):b.CanDream(0,Nightmare.Beast,b.lane);
                if(!ready) continue;
                special=true; if(race==Race.Swarm) b.hives[0].Kills+=1000; g.Hud.OpenOwn(); for(int k=0;k<30;k++) yield return null;
                yield return Shot("61-strona-gotowa",20);
                float dx=Skin.W-376, y=106;
                if(race==Race.Swarm)
                {
                    int genes=b.hives[0].Taken, bred=b.hives[0].Bred; b.economies[0].Aid(200);
                    yield return Click(Skin.At(dx+10,4+y,352,44)); Expect("zakup potwora",b.hives[0].Bred>bred);
                    yield return Click(Skin.At(dx+10,4+y+274,114,62)); Expect("mutacja",b.hives[0].Taken==genes+1);
                }
                else if(race==Race.Net)
                {
                    b.BestMerge(0,-1,out float mx,out float mz); b.lane=b.Mergers(0,mx,mz)[0].lane; int merged=b.welders[0].Merged;
                    yield return null; yield return Click(Skin.At(dx+12,4+y+144,352,54)); Expect("łączenie maszyn",b.welders[0].Merged==merged+1);
                    var giant=b.units.FirstOrDefault(u=>u.team==0 && u.cores!=null); if(giant!=null) yield return Look("62-kolos",giant.x,giant.z,5.5f);
                }
                else if(race==Race.Hunters)
                {
                    yield return Click(Skin.At(dx+10,4+y+266,352,56)); Expect("zwierzyna wyznaczona",b.lodges[0].Mark!=null);
                    var prey=b.lodges[0].Mark; if(prey!=null) yield return Look("62-zwierzyna",prey.x,prey.z,6);
                }
                else { int souls=b.abysses[0].Souls; yield return Click(Skin.At(dx+10,4+y+184,352,60)); Expect("bestia za dusze",b.abysses[0].Souls<souls); }
                g.Hud.Close();
            }
        }
        Expect("walka, zaklęcie i cztery poziomy zamku",fought && cast && seen==3);
        if(own) Expect("moc rasy użyta",special);
        for(int i=0;i<400 && !b.dooms.Any(d=>d.team==0) && !(b.abysses[0]?.Vision>0) && !b.Ended;i++) { b.economies[0].Aid(Battle.WeaponCost); int to=Enumerable.Range(1,3).FirstOrDefault(t=>b.hp[t]>0); if(b.CanFire(0,to)) b.Fire(0,to); else Go(1); }
        var doom=b.dooms.FirstOrDefault(d=>d.team==0);
        if(b.Ended) Debug.Log("RASA mecz skończył się przed superbronią");
        Expect("superbroń w drodze",doom!=null || b.abysses[0]?.Vision>0);
        if(b.abysses[0]?.Vision>0) yield return Look("67-superbron",hx,hz,12,25);
        if(doom!=null)
        {
            for(int i=0;i<600 && doom.time>1.1f;i++) b.Step(1/30f);
            yield return Look("67-superbron",b.HomeX(doom.target),b.HomeZ(doom.target),12,25);
        }
        if(race==Race.Net) { b.hp[0]=b.CastleMax(0)/4; yield return Look("68-uszkodzony-zamek",hx,hz,6.5f); }
        b.gateHp[b.Slot(0,1)]=0; b.Step(.04f); yield return Look("69-ruiny-koszar",b.GateAtX(0,1),b.GateAtZ(0,1),6);
        Debug.Log($"RASA {race} czas {b.elapsed:0} s, poziom {seen}");
        g.Speed=1;
    }
    IEnumerator Makers(Prototype g)
    {
        target=g;
        g.Play(null,true); g.Pick(Race.Makers); var b=g.Sim; b.Choose(0,Perk.Twitch); g.Paused=true;
        var lead=new Commander(0,Opening.Army);
        float dx=Skin.W-376;
        string Page() => Get(g.Hud,"page").ToString();
        Rect PartKey(int i) => Skin.At(dx+10+177*(i%2),4+58+134+57*(i/2),175,54);
        Rect Way(int l) => Skin.At(dx+10+l*118,4+58+270,115,44);
        void Hold() { for(int t=0;t<4;t++) if(b.hp[t]>0) b.hp[t]=b.CastleMax(t); for(int l=0;l<b.Lanes;l++) { int q=b.Slot(0,l); if(b.gateHp[q]>0) b.gateHp[q]=b.BarracksMax(0); } }
        void Grow(int n) { for(int i=0;i<400 && b.forges[0].shops[0].Count<n;i++) { b.Step(1); Hold(); } }
        for(int i=0;i<30;i++) yield return null;
        yield return Click(Skin.At(8,104,164,43)); Expect("licznik otwiera prototyp",Page()=="Forge");
        yield return Shot("60-wybor-poczatek",20);
        g.Hud.Close(); g.Speed=0; g.Paused=false; g.Frame(b.HomeX(0)*.93f,b.HomeZ(0)*.93f,8); yield return Shot("50-zamek-1",60); g.Paused=true; g.Hud.OpenForge(0); for(int i=0;i<30;i++) yield return null;
        yield return Click(PartKey(2)); Expect("wybór pieca",b.forges[0].shops[0].Choice==Part.Furnace && b.NextPart(0)==Part.Furnace);
        yield return Click(Way(1)); Expect("bez części nie rusza",b.forges[0].Launched==0 && Page()=="Forge");
        Grow(1); Expect("powstał piec",b.forges[0].shops[0].parts[0]==Part.Furnace);
        yield return Click(PartKey(0)); Grow(2);
        yield return Click(PartKey(1)); Expect("wybór rąk",b.NextPart(0)==Part.Arms); Grow(3);
        yield return Click(PartKey(3)); for(int i=0;i<18;i++) { b.Step(1); Hold(); }
        yield return Shot("61-wybor-czesci",30); Grow(4);
        yield return Shot("62-wybor-gotowy",30);
        g.Hud.Close(); g.Speed=0; g.Paused=false; g.Frame(b.IdolX(0),b.IdolZ(0),5.5f); yield return Shot("63-budowa",60);
        g.Paused=true;
        // Dotknięcie prototypu na mapie, a potem przycisku drogi.
        g.Hud.OpenForge(0); for(int i=0;i<30;i++) yield return null;
        yield return Click(Way(1)); var idol=b.forges[0].shops[0].Body;
        Expect("prototyp rusza",idol!=null && idol.parts.Sum()==4 && b.forges[0].Launched==1 && Page()=="None");
        g.Speed=0; g.Paused=false; bool fought=false, head=false;
        for(int i=0;i<200 && !b.Ended && idol.hp>0 && idol.crawl<=0;i++)
        {
            lead.Decide(b); b.Step(1); Hold();
            var near=b.units.Count(u=>u.team!=0 && u.hp>0 && (u.x-idol.x)*(u.x-idol.x)+(u.z-idol.z)*(u.z-idol.z)<16);
            if(!head && i==8) { head=true; g.Frame(idol.x,idol.z,6); yield return Shot("64-prototyp-idzie",60); }
            if(!fought && near>=3) { fought=true; b.selected=idol; g.Frame(idol.x,idol.z,6.5f); yield return Shot("65-prototyp-walczy",60); b.selected=null; g.Frame(idol.x,idol.z,11); yield return Shot("66-prototyp-bitwa",60); }
        }
        Expect("prototyp walczył",fought);
        if(idol.crawl<=0 && idol.hp>0) { idol.attacker=1; idol.harm=Harm.Arrows; idol.incoming=99999; b.Step(.04f); }
        g.Frame(idol.x,idol.z,6); b.Step(1); Expect("prototyp jeszcze drga",idol.crawl>0); yield return Shot("67-jeszcze-drga",60);
        for(int i=0;i<14 && b.forges[0].Lost==0;i++) b.Step(1);
        Expect("lekcja z porażki",b.forges[0].Lost>0 && b.forges[0].lessons.Sum()==1);
        g.Hud.OpenForge(0); yield return Shot("68-lekcja",50); g.Hud.Close();
        for(int i=0;i<200 && b.WardWait(0)>0;i++) { b.Step(1); Hold(); }
        if(b.forges[0].shops[0].Count==Battle.PartsLimit) { b.Launch(0,1); b.Step(5); }
        int casts=b.wards[0], parts=b.forges[0].shops[0].Count;
        g.Base(); for(int i=0;i<40;i++) yield return null;
        yield return Click(Skin.At(Skin.W-150,Skin.H-220,69,59)); Expect("Iskra kończy część",b.wards[0]==casts+1 && b.forges[0].shops[0].Count>parts);
        b.Step(.15f); yield return Shot("69-iskra",3);
        // Wojsko i zamek na każdym poziomie w trwającym meczu.
        int seen=Battlefield.CastleLevel(b,0)-1;
        for(int i=0;i<900 && !b.Ended && seen<3;i++)
        {
            lead.Decide(b); b.Step(1); Hold();
            int level=Battlefield.CastleLevel(b,0);
            if(level>seen) { seen=level; g.Frame(b.HomeX(0)*.93f,b.HomeZ(0)*.93f,8); yield return Shot("50-zamek-"+(level+1),60); }
        }
        Expect("zamek ma cztery poziomy",seen==3);
        g.Base(); yield return Shot("70-baza",60);
        for(int i=0;i<700 && b.WeaponWait(0)>0;i++) { lead.Decide(b); b.Step(1); Hold(); }
        b.economies[0].Prize(Battle.WeaponCost); g.Paused=true;
        yield return Click(Skin.At(Skin.W-77,Skin.H-220,69,59)); Expect("strona Dnia Stworzenia",Page()=="Weapon"); yield return Shot("71-dzien-stworzenia",30);
        yield return Click(Skin.At(dx+10,4+190,352,84)); Expect("bóg się budzi",b.dooms.Any(d=>d.team==0));
        g.Paused=false; g.Speed=0;
        for(int i=0;i<20 && b.forges[0].God==null;i++) { b.Step(1); Hold(); }
        var god=b.forges[0].God; Expect("bóg wstał, tron pusty",god!=null && b.Unguarded(0));
        for(int i=0;i<4;i++) b.Step(1);
        g.Frame(b.HomeX(0)*.85f,b.HomeZ(0)*.85f,9); yield return Shot("72-pusty-tron",60);
        for(int i=0;i<9;i++) { b.Step(1); Hold(); }
        g.Frame(god.x,god.z,9); yield return Shot("73-bog-w-drodze",60);
        for(int i=0;i<45 && b.forges[0].God!=null;i++) b.Step(1);
        Expect("bóg wrócił na tron",!b.Unguarded(0));
        // Reszta meczu sama, bez leczenia zamków, do rozstrzygnięcia.
        for(int i=0;i<2400 && !b.Ended;i++) { lead.Decide(b); b.Step(1); }
        Expect("mecz skończony",b.Ended); yield return Shot("74-koniec",60);
        Debug.Log($"BOGOROBY czas {b.elapsed:0} s, prototypy {b.forges[0].Launched}, utracone {b.forges[0].Lost}, części {b.forges[0].Sent}, pobór {b.forges[0].Drafted}");
        g.Speed=1;
    }
    IEnumerator Clicks(Prototype g)
    {
        target=g;
        // Test zaczyna się w trwającej bitwie, więc najpierw wraca do menu.
        g.Leave(); yield return null; yield return null;
        foreach(var level in new[]{ Level.Advanced,Level.Medium,Level.Advanced })
        {
            yield return Click(BattleHud.LevelTab((int)level));
            Expect("poziom rywali "+level,g.Level==level && PlayerPrefs.GetInt("game.level",-1)==(int)level && (bool)Get(g,"menu"));
        }
        yield return Click(BattleHud.LevelTab(0));
        yield return Click(Skin.At(Mathf.Max(24,Skin.W*.06f),198,330,78));
        Expect("Graj otwiera wybór mapy",g.Hud.Lands && (bool)Get(g,"menu"));
        yield return Click(BattleHud.LandBack); Expect("powrót z wyboru mapy",!g.Hud.Lands && (bool)Get(g,"menu"));
        yield return Click(Skin.At(Mathf.Max(24,Skin.W*.06f),198,330,78));
        yield return Click(BattleHud.LandCard(0));
        Expect("Graj na średnim",!(bool)Get(g,"menu") && g.Sim.Choosing && g.Sim.four && g.Sim.level==Level.Medium);
        Expect("przed perkiem karty ras",g.Hud.Cards); yield return Shot("21-karty",20);
        yield return Click(BattleHud.CardsBack); yield return null; yield return null; Expect("z kart wraca się do map",(bool)Get(g,"menu") && g.Hud.Lands);
        g.Hud.Lands=false; yield return null;
        yield return Click(BattleHud.LevelTab(1));
        yield return Click(Skin.At(Mathf.Max(24,Skin.W*.06f),396,160,46));
        Expect("menu bez swobodnych testów",(bool)Get(g,"menu") && !g.Hud.Lands);
        yield return Click(BattleHud.DuelKey);
        Expect("pojedynek na zaawansowanym",!(bool)Get(g,"menu") && g.Sim.Choosing && !g.Sim.four && g.Sim.opponent.HasValue && g.Sim.level==Level.Advanced);
        g.Pick(Race.Stones); Expect("poziom zostaje po zmianie rasy",g.Sim.level==Level.Advanced);
        g.Restart(); Expect("poziom zostaje po restarcie",g.Sim.level==Level.Advanced);
        g.Play(null,true);
        var b=g.Sim;
        for(int i=0;i<5;i++) yield return null;
        float x=(Skin.W-836)/2;
        bool Mixed() => g.Sim.races.Distinct().Count()==4;
        // Karta pokazuje opis rasy, „Wybierz” prowadzi do perków, a „Inna rasa” z powrotem do kart.
        for(int i=1;i<Races.Count;i++)
        {
            if(!g.Hud.Cards) yield return Click(BattleHud.CardsKey);
            var before=g.Sim.races[0];
            yield return Click(BattleHud.RaceCard(i));
            Expect("karta pokazuje: "+Folk.Of((Race)i).name,g.Hud.Cards && g.Sim.races[0]==before);
            if(i==(int)Race.Swarm || i==(int)Race.Moon) yield return Shot("22-wybor-"+i,20);
            yield return Click(BattleHud.RacePlay);
            Expect("rasa "+Folk.Of((Race)i).name,!g.Hud.Cards && (int)g.Race==i && (int)g.Sim.races[0]==i && g.Sim.Choosing && Mixed());
        }
        yield return Shot("23-perki",20);
        yield return Click(BattleHud.CardsKey); yield return Click(BattleHud.RaceCard(0)); yield return Click(BattleHud.RaceCard(0));
        Expect("drugie dotknięcie karty wybiera",!g.Hud.Cards && g.Race==Race.Humans && g.Sim.races[0]==Race.Humans);
        int wanted=System.Array.IndexOf(new[]{ "ludzie","grzyby","kamienie","demony","nieumarli","bogoroby","roj","siec","lowcy","bezcielesni","paladyni","ksiezyc" },Arg("-rasa","ludzie"));
        if(wanted>0) { yield return Click(BattleHud.CardsKey); yield return Click(BattleHud.RaceCard(wanted)); yield return Click(BattleHud.RacePlay); }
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
        // Większe posiłki kupuje się w obronie, a nie w armii.
        if(b.economies[0].tree.Has(Upgrade.Guards))
        {
            yield return Shot("23-armia",20);
            yield return Click(Skin.At(dx+10+3*70.6f,58,68,50));
            int guards=b.economies[0].Tech(Upgrade.Guards); b.economies[0].Refund(1000);
            yield return Shot("24-obrona",20);
            yield return Click(Skin.At(dx+10,4+402,352,57)); Expect("większe posiłki w obronie",b.economies[0].Tech(Upgrade.Guards)==guards+1);
            yield return Click(Skin.At(dx+10,58,68,50)); Expect("powrót do armii",Page()=="Army");
        }
        for(int i=0;i<120 && b.economies[0].Gold<300;i++) b.Step(1);
        g.Hud.OpenGate(); b.lane=1; yield return null;
        yield return Click(Skin.At(dx+10+2*118,4+110,115,44));
        Expect("linia prawa",b.lane==2);
        yield return Click(Skin.At(dx+10,4+160+206,352,66));
        Expect("koszary II na prawej",b.economies[0].Level(2)==2);
        yield return Click(Skin.At(dx+318,12,46,44));
        Expect("zamknięcie szuflady",Page()=="None");
        if(b.lodges[0]?.Keeper!=null)
        {
            // Strażnik Kniei w zwykłej grze: patrzy spokojnie, a nie zawraca co klatkę.
            var keeper=b.lodges[0].Keeper; int turns=0, idle=0; float was=keeper.yaw; g.Paused=false;
            g.Frame(keeper.x,keeper.z,6);
            for(int i=0;i<300;i++) { yield return null; if(keeper.targetId<0) idle++; if(Mathf.Abs(Mathf.DeltaAngle(was,keeper.yaw))>90) turns++; was=keeper.yaw; }
            yield return Shot("25-straznik",1); Expect($"strażnik stoi spokojnie: zwrotów {turns}, klatek bez wroga {idle}",turns<=4);
        }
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
        if(g.Race==Race.Undead) { g.Hud.Close(); yield return null; yield return Click(Skin.At(8,104,164,40)); Expect("dzwon otwiera ulepszenia",Page()=="Army"); }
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
        g.Resume(); g.Paused=true; yield return Powers(g,b,dx,Page);
        // Karta żołnierza i szuflada nie przepuszczają dotyku do przycisków pod spodem.
        g.Resume(); b.Step(12); for(int i=0;i<30 && !b.units.Any(u=>u.team==0);i++) b.Step(1); b.selected=b.units.First(u=>u.team==0); b.lane=2; g.Paused=true; yield return null;
        yield return Click(Skin.At(230,Skin.H-60,40,40)); Expect("karta zasłania",b.lane==2 && b.selected!=null);
        yield return Click(Skin.At(6+286-54,Skin.H-254+8,46,44)); Expect("zamknięcie karty",b.selected==null);
        yield return Trophy(g);
    }

    static Glory.Save Rich()
    {
        var s=new Glory.Save { day=Glory.Day(System.DateTime.Now),bonuses=1 };
        foreach(var race in Races.All) s.gifts.Add((int)race);
        return s;
    }
    // Bohaterowie za Chwałę. Dwaj na próbę istnieją tylko w tym teście, w grze ich nie ma. Zapis jest w pamięci.
    IEnumerator Heroes(Prototype g)
    {
        target=g;
        var v=g.Treasury; v.save=new Glory.Save { day=Glory.Day(System.DateTime.Now),bonuses=1 };
        int race=PlayerPrefs.GetInt("game.race",0);
        g.Play(null,true); g.Pick(Race.Humans); g.Leave(); yield return null; yield return null;
        yield return Click(BattleHud.GloryKey); yield return Click(BattleHud.ShopTab(1)); Expect("zakładka bohaterów",(bool)Get(g.Hud,"heroes"));
        yield return Shot("h01-bez-nowych");
        yield return Click(BattleHud.HeroRace((int)Race.Demons)); yield return Shot("h02-zablokowana-rasa");
        var buy=new Champion { id="proba-1",race=Race.Humans,name="Bohater próbny 1",face="Rycerz",tip="Przykładowy opis mocnej strony.",weakness="przykładowy opis",stats=new UnitStats { label="Próbny 1",maxHp=700,damage=20,moveSpeed=1.95f,attackInterval=1,range=1.3f,detection=6 },growHp=100,growDamage=5 };
        var rent=new Champion { id="proba-2",race=Race.Humans,name="Bohater próbny 2",face="Kaplan",tip="Przykładowy opis mocnej strony.",weakness="przykładowy opis" };
        Champions.All.Add(buy); Champions.All.Add(rent);
        v.save.glory=400;
        yield return Click(BattleHud.HeroRace((int)Race.Humans)); yield return Shot("h03-trzech");
        yield return Click(BattleHud.HeroKey(1,3,0)); Expect("za mało Chwały",Get(g.Hud,"deal")==null && !Glory.HasHero(v.save,buy));
        v.save.glory=1340;
        yield return Click(BattleHud.HeroKey(1,3,0)); Expect("zakup pyta",Get(g.Hud,"deal")==buy); yield return Shot("h04-zakup");
        yield return Click(BattleHud.OfferKey(1)); Expect("rezygnacja",Get(g.Hud,"deal")==null && v.Amount==1340);
        yield return Click(BattleHud.HeroKey(1,3,0)); yield return Click(BattleHud.OfferKey(0));
        Expect("kupiony i wybrany",v.Amount==340 && v.HeroOf(Race.Humans)==buy); yield return Shot("h05-kupiony",5);
        yield return Click(BattleHud.HeroKey(0,3,0,true)); Expect("powrót do darmowego",v.HeroOf(Race.Humans).Free);
        yield return Click(BattleHud.HeroKey(1,3,0,true)); Expect("wybór kupionego",v.HeroOf(Race.Humans)==buy);
        yield return Click(BattleHud.ShopBack); Expect("powrót do menu",!g.Hud.Shop);
        // Przed meczem: bohater na karcie, wypożyczenie za reklamę i od razu inna armia.
        g.Play(null,true); g.Hud.Cards=false; yield return null; yield return null; var sides=g.Sim.races.ToArray();
        Expect("kupiony wchodzi do meczu",g.Sim.champion==buy && g.Sim.heroes[0].Stats.maxHp==700); yield return Shot("h06-przed-meczem");
        yield return Click(BattleHud.HeroPick); Expect("wybór bohatera przed meczem",g.Hud.Shop && (bool)Get(g.Hud,"heroes") && g.Sim.Choosing);
        yield return Click(BattleHud.HeroKey(2,3,1)); Expect("reklama",Ads.Open); yield return Shot("h07-reklama",5);
        yield return Click(BattleHud.AdKey(0)); Expect("nagroda nie przed końcem",Ads.Open && v.save.rented=="");
        yield return Click(BattleHud.AdKey(1)); Expect("rezygnacja z reklamy",!Ads.Open && v.save.rented=="");
        yield return Click(BattleHud.HeroKey(2,3,1)); yield return new WaitForSecondsRealtime(Ads.Seconds+.2f); yield return Shot("h08-reklama-koniec",3);
        yield return Click(BattleHud.AdKey(0)); Expect("wypożyczony w tym meczu",v.save.rented==rent.id && g.Sim.champion==rent && g.Sim.Choosing && g.Sim.races.SequenceEqual(sides)); yield return Shot("h09-wypozyczony",5);
        yield return Click(BattleHud.ShopBack); yield return Shot("h10-karta");
        g.Leave(); yield return null; g.Play(null,true); g.Hud.Cards=false; yield return null; Expect("wyjście przed meczem nie zużywa",g.Sim.champion==rent && v.save.rented==rent.id);
        yield return Click(Skin.At((Skin.W-836)/2,78,276,Skin.H/2-45)); for(int i=0;i<5;i++) yield return null;
        Expect("mecz zużywa wypożyczenie",!g.Sim.Choosing && g.Sim.champion==rent && v.save.rented=="");
        var b=g.Sim; for(int i=0;i<200 && b.economies[0].Gold<200;i++) b.Step(1);
        g.Hud.Show(5); yield return Shot("h11-w-bitwie"); Expect("bohater wchodzi",b.Summon(0,1)); g.Hud.Close();
        g.Restart(); yield return null; Expect("od nowa już bez wypożyczonego",g.Sim.champion==buy && g.Sim.heroes[0].Stats.maxHp==700);
        g.Play(Opening.Army,false); Expect("kupiony działa w pojedynku",g.Sim.champion==buy);
        g.Learn(); Expect("samouczek ma darmowego",g.Sim.champion.Free); g.Leave(); yield return null;
        Champions.All.Remove(buy); Champions.All.Remove(rent); PlayerPrefs.SetInt("game.race",race); PlayerPrefs.Save();
    }
    // Wyniki prawdziwym dotykiem: zapis meczów w osobnym pliku, tabela, lista, kopiowanie i pomoc na mapie.
    IEnumerator Ledgers(Prototype g)
    {
        target=g;
        string clip=GUIUtility.systemCopyBuffer, file=Path.Combine(folder,"wyniki-test.jsonl"); File.Delete(file);
        var log=g.Chronicle; log.Read(file); log.sandbox=false;
        int race=PlayerPrefs.GetInt("game.race",0), land=PlayerPrefs.GetInt("game.land",0);
        g.Leave(); yield return null; yield return null;
        Expect("menu nic nie zapisuje",log.matches.Count==0 && !File.Exists(file)); yield return Shot("w01-menu");
        yield return Click(BattleHud.LedgerKey); Expect("przycisk otwiera wyniki",g.Hud.Ledger); yield return Shot("w02-pusto");
        yield return Click(BattleHud.LedgerTab(1)); yield return Shot("w03-pusta-lista");
        yield return Click(BattleHud.ShopBack); Expect("powrót do menu",!g.Hud.Ledger);

        // Wygrana, trzecie miejsce, przerwany mecz, a potem to, co ma się nie zapisać.
        void Start(Land where) { g.Play(null,true,where); g.Pick(Race.Fungi); g.Sim.Choose(0,Races.Pick(g.Race,Perk.Order)); Advance(g.Sim,40,new Commander(0,Opening.Army)); }
        Start(Land.Mine); for(int i=0;i<10;i++) yield return null; Expect("w trakcie meczu nic nie przybywa",log.matches.Count==0);
        g.Sim.hp[1]=g.Sim.hp[2]=g.Sim.hp[3]=0; for(int i=0;i<30;i++) yield return null;
        Expect("wygrana zapisana raz",log.matches.Count==1 && log.matches[0].finished && log.matches[0].map=="Mine" && log.matches[0].seats[0].place==1 && log.matches[0].seats[0].race=="Fungi");
        g.Leave(); Expect("wyjście po meczu nie dopisuje",log.matches.Count==1);
        Start(Land.Desert); g.Sim.hp[0]=g.Sim.hp[1]=0; for(int i=0;i<30;i++) yield return null;
        Expect("trzecie miejsce",log.matches.Count==2 && log.matches[1].seats[0].place==3 && log.matches[1].seats[2].place==0);
        Start(Land.Volcano); g.Restart(); Expect("od nowa zostawia przerwany",log.matches.Count==3 && !log.matches[2].finished);
        g.Leave(); Expect("wyjście z wyboru perku nic nie zapisuje",log.matches.Count==3);
        g.Play(Opening.Army,false); g.Sim.Choose(0,Races.Pick(g.Race,Perk.Order)); g.Sim.hp[1]=0; for(int i=0;i<30;i++) yield return null;
        g.Learn(); g.Leave(); yield return null; Expect("pojedynek i samouczek się nie liczą",log.matches.Count==3);
        var t=log.Table; Expect("tabela",t.counted==2 && t.abandoned==1 && t.Of(Land.Mine,Race.Fungi).wins==1 && t.Of(Land.Desert,Race.Fungi).games==1);

        // Plik na dysku, uszkodzona linia i ponowne wczytanie.
        File.AppendAllText(file,"{\"version\":1,\"id\":\"urwa"); log.Read(file); Expect("wczytanie z dysku",log.matches.Count==3 && log.Table.counted==2);
        for(int i=0;i<40;i++)
        {
            var b=new Battle(g.Sim.stats,four:true,races:new[]{ (Race)(i%5),(Race)((i+1)%5),(Race)((i+2)%5),(Race)((i+3)%5) },land:(Land)(i*7%6)); b.Choose(0,Races.Pick(b.races[0],Perk.Order));
            for(int k=i%4;k<3;k++) b.hp[k+1]=0; if(i%4!=0) b.hp[0]=0; log.Track(b);
        }
        log.Read(file); Expect("linia po uszkodzonej nie ginie",log.matches.Count==43);
        MapAids.All.Add(new MapAid { land=Land.Desert,race=Race.Undead,gold=50 });
        yield return Click(BattleHud.LedgerKey); yield return Shot("w04-tabela");
        yield return Click(BattleHud.LedgerCopy); Expect("schowek",GUIUtility.systemCopyBuffer==log.Text() && log.Text().Split('\n').Length==44); yield return Shot("w05-skopiowane",5);
        yield return Click(BattleHud.LedgerTab(1)); yield return Shot("w06-lista");
        yield return Click(BattleHud.LedgerPage(1)); yield return Shot("w07-starsze"); Expect("starsze",(int)Get(g.Hud,"older")==7);
        yield return Click(BattleHud.LedgerPage(0)); Expect("nowsze",(int)Get(g.Hud,"older")==0);
        yield return Click(BattleHud.ShopBack);
        g.Play(null,true,Land.Desert); g.Pick(Race.Undead); Expect("pomoc na start",g.Sim.economies[0].Gold==Economy.StartGold*3/2); yield return Shot("w08-pomoc");
        g.Pick(Race.Humans); Expect("inna rasa bez pomocy",g.Sim.economies[0].Gold==Economy.StartGold);
        // Wysyłka z udawanym serwerem i zgodą trzymaną tylko w pamięci.
        log.sandbox=true; typeof(Chronicle).GetField("outbox",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).SetValue(log,null);
        Expect("gra nie ma dokąd wysyłać",Chronicle.Courier==null && !log.Agreed);
        var post=new System.Collections.Generic.List<string>(); bool online=false;
        Chronicle.Courier=(json,done)=>{ post.Add(json); done(online); };
        Battle Won() { var b=new Battle(g.Sim.stats,four:true,races:new Race[4]); b.Choose(0,Perk.Order); b.hp[1]=b.hp[2]=b.hp[3]=0; return b; }
        log.Track(Won()); Expect("bez zgody nic nie wychodzi",post.Count==0 && log.Waiting==0);
        log.Agree(true); log.Send(); Expect("stare mecze zostają",post.Count==0);
        log.Track(Won()); Expect("bez sieci mecz czeka",post.Count==1 && log.Waiting==1);
        online=true; log.Track(Won()); var sent=JsonUtility.FromJson<Outbox.Package>(post[1]);
        Expect("dwa mecze w jednej paczce",post.Count==2 && log.Waiting==0 && sent.matches.Length==2 && sent.player.Length==32 && sent.matches.All(Scores.Sane));
        File.WriteAllText(Path.Combine(folder,"paczka.jsonl"),post[1]+"\n");
        log.Agree(false); log.Track(Won()); Expect("po cofnięciu zgody cisza",post.Count==2 && !log.Agreed);
        Chronicle.Courier=null;
        GUIUtility.systemCopyBuffer=clip; PlayerPrefs.SetInt("game.race",race); PlayerPrefs.SetInt("game.land",land); PlayerPrefs.Save();
    }
    // Drabina trudności prawdziwym dotykiem: stopnie, wylosowana mapa, karty ras, mecz, wygrana, przegrana, zapis i proporzec.
    IEnumerator Ladders(Prototype g)
    {
        target=g;
        const string key="chwala.v1", raceKey="game.race", landKey="game.land";
        string kept=PlayerPrefs.GetString(key,""); int keptRace=PlayerPrefs.GetInt(raceKey,0), keptLand=PlayerPrefs.GetInt(landKey,0);
        var v=g.Treasury; v.sandbox=false; v.save=new Glory.Save { day=Glory.Day(System.DateTime.Now),bonuses=1 };
        IEnumerator Frames(int n) { for(int i=0;i<n;i++) yield return null; }
        int Won(Race race) => Glory.Won(v.save,race);
        int Rung() => g.Hud.Rung;
        // Mapa i karty z zapisu, do porównań przed meczem i po nim.
        string Deal() => Glory.Ground(v.save)+":"+string.Join(",",v.save.hand);
        Rect Result(int i) => BattleHud.ResultKey(BattleHud.ResultSheet(4,true,true),i);
        // Od pewnego stopnia sam zamek nie kończy meczu, więc strona traci też wszystkie koszary.
        void Fall(int t) { var b=g.Sim; b.hp[t]=0; for(int l=0;l<b.Lanes;l++) b.gateHp[b.Slot(t,l)]=0; }
        void Win() { Advance(g.Sim,40,new Commander(0,Opening.Army)); for(int t=1;t<4;t++) Fall(t); }
        void Lose() { Advance(g.Sim,40,new Commander(0,Opening.Army)); Fall(0); }
        void Start(int step,Race? race=null) { g.Climb(step); g.Pick(race ?? (Race)v.save.hand[0]); g.Sim.Choose(0,Races.Pick(g.Sim.races[0],Perk.Order)); }

        g.Play(null,true); g.Pick(Race.Humans); g.Leave(); yield return Frames(2);
        yield return Shot("l01-menu",40);
        yield return Click(BattleHud.LadderKey); Expect("przycisk otwiera drabinę",g.Hud.Climbing && (bool)Get(g,"menu") && Glory.Dealt(v.save));
        yield return Shot("l02-pusta");
        yield return Click(BattleHud.LadderStep(9)); Expect("podgląd zamkniętego stopnia",Rung()==9); yield return Shot("l03-zamkniety");
        yield return Click(BattleHud.LadderPlay); Expect("zamknięty stopień nie rusza, tylko prowadzi do otwartego",(bool)Get(g,"menu") && Rung()==1);
        yield return Click(BattleHud.LadderStep(10)); yield return Shot("l04-szczyt",5);

        // Stopień 1: mapa z rozdania i dowolna rasa.
        string deal=Deal();
        yield return Click(BattleHud.LadderStep(1)); yield return Click(BattleHud.LadderPlay); yield return Frames(3);
        Expect("stopień 1: wylosowana mapa i wszystkie karty",g.Sim.step==1 && g.Sim.land==Glory.Ground(v.save) && g.Sim.Choosing && g.Hud.Cards); yield return Shot("l05-wszystkie-rasy");
        yield return Click(BattleHud.RaceCard((int)Race.Moon)); Expect("karta najpierw pokazuje rasę",g.Hud.Cards && g.Sim.races[0]==Race.Humans); yield return Shot("l06-opis",5);
        yield return Click(BattleHud.RacePlay); Expect("wybrana rasa",!g.Hud.Cards && g.Sim.races[0]==Race.Moon && g.Race==Race.Moon && g.Sim.step==1); yield return Shot("l07-perk");
        yield return Click(BattleHud.HeroPick); Expect("bohater do wyboru",g.Hud.Shop); yield return Click(BattleHud.ShopBack); Expect("dalej ten sam stopień",!g.Hud.Shop && g.Sim.step==1 && g.Sim.Choosing);
        yield return Click(BattleHud.CardsKey); Expect("z perków wraca się do kart",g.Hud.Cards);
        yield return Click(BattleHud.CardsBack); yield return Frames(2); Expect("z kart na drabinę",(bool)Get(g,"menu") && g.Hud.Climbing);
        Expect("wyjście nie losuje od nowa",Deal()==deal);
        yield return Click(BattleHud.LadderPlay); yield return Frames(3); yield return Click(BattleHud.RaceCard((int)Race.Stones)); yield return Click(BattleHud.RacePlay);
        yield return Click(Skin.At((Skin.W-836)/2,78,276,Skin.H/2-45)); yield return Frames(40); Expect("bitwa się zaczyna",!g.Sim.Choosing && g.Sim.races[0]==Race.Stones && g.Sim.magic[0].Choice!=Perk.None);
        g.Paused=false; yield return Shot("l08-poczatek",40);
        g.Menu(); yield return Shot("l09-pauza",10); g.Resume();
        var played=g.Sim.land; g.Restart(); yield return null; Expect("od nowa: ta sama rasa, mapa i stopień",g.Sim.step==1 && g.Sim.races[0]==Race.Stones && g.Sim.land==played && !g.Hud.Cards && Deal()==deal);

        // Wygrana: stopień, odznaka, zapis na dysku i nowe rozdanie.
        g.Sim.Choose(0,Races.Pick(Race.Stones,Perk.Order)); Win(); yield return Frames(30);
        Expect("stopień zdobyty",v.climbed==1 && v.badge==1 && Won(Race.Stones)==1 && Won(Race.Moon)==0 && Glory.Open(v.save)==2 && v.result.place==1);
        Expect("po meczu nowa mapa i nowe karty",Deal()!=deal && Glory.Ground(v.save)!=played);
        var disk=JsonUtility.FromJson<Glory.Save>(PlayerPrefs.GetString(key));
        Expect("postęp i karty są na dysku",Glory.Top(disk)==1 && disk.ground==v.save.ground && disk.hand.SequenceEqual(v.save.hand));
        Expect("stopień w zapisie meczu",g.Chronicle.matches.Last().step==1); yield return Shot("l10-wygrana");
        yield return Click(Result(0)); yield return Frames(3); Expect("następny stopień jednym dotknięciem",g.Sim.step==2 && g.Sim.land==Glory.Ground(v.save) && g.Hud.Cards);
        g.Pick(Race.Net); g.Sim.Choose(0,Races.Pick(Race.Net,Perk.Order)); deal=Deal(); Lose(); yield return Frames(30);
        Expect("przegrana niczego nie odbiera, a karty są nowe",v.climbed==0 && v.badge==0 && Glory.Top(v.save)==1 && Glory.Open(v.save)==2 && Deal()!=deal); yield return Shot("l11-przegrana");
        yield return Click(Result(0)); yield return Frames(3); Expect("jeszcze raz ten sam stopień",g.Sim.step==2 && g.Hud.Cards);
        g.Pick(Race.Net); g.Sim.Choose(0,Races.Pick(Race.Net,Perk.Order)); Lose(); yield return Frames(30);
        yield return Click(Result(1)); yield return Frames(2); Expect("z wyników na drabinę",(bool)Get(g,"menu") && g.Hud.Climbing && Rung()==2);

        // Trzy karty: zakryte, odkryte, wybór i rasa spoza ręki.
        v.save.ladder=new System.Collections.Generic.List<int> { 4,0,1,0,2,5,3,0,0,2,0,1 };
        yield return Shot("l12-w-trakcie",10); var usual=g.Race; int three=Rung();
        Expect("najwyższy stopień wspólny dla ras",three==6 && Ladder.Cards(three)==3);
        yield return Click(BattleHud.LadderPlay); Expect("trzy karty z rozdania",g.Hud.Cards && g.Sim.step==three && Glory.Cards(v.save,three).Count==3); yield return Shot("l13-odkrywanie",3);
        yield return Click(BattleHud.HandCard(2,3)); Expect("zakrytej karty nie da się wybrać",g.Hud.Cards);
        yield return Shot("l14-trzy-karty",90);
        yield return Click(BattleHud.HandCard(1,3)); var second=(Race)v.save.hand[1]; Expect("druga karta",!g.Hud.Cards && g.Sim.races[0]==second && g.Sim.step==three); yield return Shot("l15-perk-trzy");
        Expect("karta nie zmienia rasy na co dzień",g.Race==usual);
        var outside=Races.All.First(r=>!v.save.hand.Contains((int)r)); g.Pick(outside); Expect("rasy spoza kart nie da się wybrać",g.Sim.races[0]==second);
        yield return Click(BattleHud.CardsKey); yield return Click(BattleHud.HandCard(0,3)); Expect("inna karta",!g.Hud.Cards && g.Sim.races[0]==(Race)v.save.hand[0]);
        g.Sim.Choose(0,Races.Pick(g.Sim.races[0],Perk.Order)); g.Paused=false; g.Base(); yield return Shot("l16-proporzec-srebrny",70);
        Win(); yield return Frames(30); Expect("stopień 6",Glory.Top(v.save)==6 && v.climbed==6); yield return Shot("l17-wygrana-6");

        // Dwie karty i szczyt.
        v.save.ladder[(int)Race.Moon]=9; g.Leave(); yield return Frames(2); yield return Shot("l18-przed-szczytem",10);
        yield return Click(BattleHud.LadderPlay); yield return Shot("l19-dwie-karty",100); Expect("dwie karty",Glory.Cards(v.save,10).Count==2 && g.Sim.step==10);
        yield return Click(BattleHud.HandCard(1,2)); Expect("druga z dwóch",!g.Hud.Cards && g.Sim.races[0]==(Race)v.save.hand[1]); yield return Shot("l20-perk-szczyt");
        g.Sim.Choose(0,Races.Pick(g.Sim.races[0],Perk.Order)); g.Paused=false; g.Base(); yield return Shot("l21-proporzec-zloty",70);
        Win(); yield return Frames(30); Expect("szczyt",Glory.Top(v.save)==10 && v.climbed==10); yield return Shot("l22-szczyt");
        yield return Click(Result(0)); yield return Frames(3); Expect("po szczycie gra się dalej na szczycie",g.Sim.step==10 && g.Hud.Cards);
        g.Pick((Race)v.save.hand[0]); g.Sim.Choose(0,Races.Pick(g.Sim.races[0],Perk.Order)); g.Paused=false; g.Base(); yield return Shot("l23-proporzec-krolewski",70);

        // Niższy stopień inną rasą daje jej odznakę, a drugi raz już nic. Karty są losowe, więc rasa bez odznaki też.
        var fresh=Races.All.First(r=>Won(r)==0);
        for(int again=0;again<2;again++) { Start(3,fresh); Win(); yield return Frames(30); Expect(again==0?"odznaka drugiej rasy":"powtórka nic nie dodaje",v.climbed==0 && v.badge==(again==0?3:0) && Won(fresh)==3); if(again==0) yield return Shot("l24-odznaka"); }
        // Do ostatnich koszar: zamki padają od prawdziwego strzału, a mecz trwa.
        int hold=Enumerable.Range(1,Ladder.Steps).First(s=>Ladder.Has(s,Hurdle.Barracks));
        void Crush(int t) { var b=g.Sim; b.hp[t]=1; b.shots.Add(new Shot { team=(t+1)%4,x=b.HomeX(t),z=b.HomeZ(t),tx=b.HomeX(t),tz=b.HomeZ(t),slot=b.Slot(t,1),damage=9999,speed=18,type=new MediumDamage() }); b.Step(1/30f); }
        v.save.ground=(int)Land.Crossroads; Start(hold,Race.Humans); var siege=g.Sim; Advance(siege,170,new Commander(0,Opening.Army));
        siege.HitGate(1,siege.Slot(0,0),9999); siege.Step(.1f); Crush(0); g.Paused=false; g.Base();
        Expect("bez zamku mecz trwa",siege.hp[0]==0 && siege.Alive(0) && siege.Standing(0)==2 && !siege.Ended); yield return Shot("l30-bez-zamku",50);
        g.Hud.Show(4); yield return Shot("l31-obrona",30); siege.lane=0; g.Hud.Show(3); yield return Shot("l32-droga-bez-fal",10); g.Hud.Show(1); yield return Shot("l33-armia",10); g.Hud.Close();
        Expect("zamku nie da się naprawić",!siege.CanAid(0,Aid.Castle) && !siege.CanWard(0));
        siege.HitGate(0,siege.Slot(1,2),9999); siege.Step(.1f); Crush(1); siege.ClearUnits(); g.Rival(1); yield return Shot("l34-rywal-bez-zamku",50);
        g.Hud.OpenRival(1); yield return Shot("l35-rywal",30); siege.economies[0].Prize(3000); siege.elapsed=Battle.WeaponStart; g.Hud.Show(8); yield return Shot("l36-superbron",30); g.Hud.Close();
        Expect("rywal bez zamku gra dalej",siege.Alive(1) && siege.hp[1]==0 && siege.Standing(1)==2 && !siege.Ended);
        for(int t=1;t<4;t++) Fall(t); yield return Frames(30);
        Expect("wygrana bez zamku",siege.Ended && siege.Outcome=="Zwycięstwo" && v.result.place==1 && g.Chronicle.matches.Last().seats[0].castle==0); yield return Shot("l37-wygrana-bez-zamku");
        g.Leave(); yield return Frames(2); v.save.ground=(int)Land.Rift; yield return Click(BattleHud.LadderStep(3)); yield return Shot("l38-rozdarcie",5); yield return Click(BattleHud.LadderStep(Ladder.Steps)); yield return Shot("l25-cala");
        yield return Click(BattleHud.ShopBack); Expect("z drabiny do menu",!g.Hud.Climbing && (bool)Get(g,"menu")); yield return Shot("l26-menu-koniec");
        yield return Click(BattleHud.LedgerKey); yield return Click(BattleHud.LedgerTab(1)); Expect("mecze z drabiny na liście",g.Hud.Ledger && g.Chronicle.matches.Count(m=>m.step>0)>4); yield return Shot("l27-lista"); yield return Click(BattleHud.ShopBack);
        yield return Click(Skin.At(Mathf.Max(24,Skin.W*.06f),198,330,78)); Expect("zwykła gra bez drabiny",g.Hud.Lands && !g.Hud.Climbing);
        yield return Click(BattleHud.LandCard(0)); yield return Frames(3); Expect("zwykły mecz",g.Sim.step==0 && g.Hud.Cards && g.Sim.level==g.Level && g.Sim.land==Land.Crossroads);
        g.Pick(Race.Fungi); yield return Shot("l28-zwykly-perk",10); g.Leave(); yield return Frames(2); Expect("zwykły mecz wraca do menu",!g.Hud.Climbing);
        v.Read(); Expect("zapis przetrwał wczytanie",Glory.Top(v.save)==10 && Won(fresh)==3 && Glory.Dealt(v.save));

        if(kept=="") PlayerPrefs.DeleteKey(key); else PlayerPrefs.SetString(key,kept);
        PlayerPrefs.SetInt(raceKey,keptRace); PlayerPrefs.SetInt(landKey,keptLand); PlayerPrefs.Save(); v.sandbox=true;
    }
    // Chwała prawdziwym dotykiem: licznik, sklep, nagrody za mecz, zapis i zablokowane rasy.
    IEnumerator Glories(Prototype g)
    {
        target=g;
        const string key="chwala.v1", raceKey="game.race";
        string kept=PlayerPrefs.GetString(key,""); int keptRace=PlayerPrefs.GetInt(raceKey,0);
        var v=g.Treasury; int demons=(int)Race.Demons, undead=(int)Race.Undead;
        // Od tej chwili zapis jest prawdziwy, a stary wraca na końcu.
        v.sandbox=false; Glory.EveryRace=false; v.save=new Glory.Save(); v.Visit();
        g.Leave(); yield return null; yield return null;
        yield return Shot("c01-menu");
        yield return Click(BattleHud.GloryKey); Expect("licznik otwiera sklep",g.Hud.Shop && (bool)Get(g,"menu"));
        yield return Shot("c02-sklep-pusty");
        yield return Click(BattleHud.ShopBuy(demons)); Expect("bez Chwały nie ma zakupu",Get(g.Hud,"offer")==null && !v.Owns(Race.Demons));
        yield return Shot("c03-brakuje",5);
        yield return Click(BattleHud.ShopBack); Expect("powrót ze sklepu",!g.Hud.Shop && (bool)Get(g,"menu"));

        // Zablokowana rasa przed meczem prowadzi do sklepu, a rywale i tak nią grają.
        g.Play(null,true); g.Pick(Race.Humans); yield return null;
        yield return Shot("c04-rasy");
        g.Pick(Race.Demons); Expect("zablokowanej rasy nie da się wybrać",g.Race==Race.Humans && g.Sim.races[0]==Race.Humans);
        yield return Click(BattleHud.CardsKey); yield return Shot("c04-karty",5);
        yield return Click(BattleHud.RaceCard(demons)); Expect("kłódka otwiera sklep",g.Hud.Shop && g.Sim.Choosing);
        yield return Click(BattleHud.ShopBack); Expect("powrót do kart",!g.Hud.Shop && g.Hud.Cards && g.Sim.Choosing);
        yield return Click(BattleHud.RaceCard((int)Race.Stones)); yield return Click(BattleHud.RacePlay); Expect("rasa na start działa",g.Race==Race.Stones && !g.Hud.Cards);
        bool foes=false; for(int i=0;i<4;i++) { g.Restart(); foes|=g.Sim.races.Skip(1).Any(r=>!v.Owns(r)); } Expect("rywale mają zablokowane rasy",foes);

        // Cztery miejsca. Dotknięcia liczą się po zapisie, więc sprawdzamy też to, co trafiło na dysk.
        int[] prizes={ Glory.Places[0]+Glory.DailyWin,Glory.Places[1],Glory.Places[2],Glory.Places[3] };
        for(int place=1;place<=4;place++)
        {
            g.Play(null,true); var b=g.Sim; b.Choose(0,Races.Pick(g.Race,Perk.Order)); Advance(b,40,new Commander(0,Opening.Army));
            int before=v.Amount; for(int i=0;i<10;i++) yield return null; Expect("w trakcie meczu nic nie przybywa",v.result==null && v.Amount==before);
            if(place==1) b.hp[1]=b.hp[2]=b.hp[3]=0; else { b.hp[0]=0; for(int t=1;t<4;t++) if(t>=place) b.hp[t]=0; }
            for(int i=0;i<30;i++) yield return null;
            Expect($"miejsce {place}: +{v.Amount-before}",v.result!=null && v.result.place==place && v.Amount==before+prizes[place-1]);
            Expect("nagroda jest na dysku",JsonUtility.FromJson<Glory.Save>(PlayerPrefs.GetString(key)).glory==v.Amount);
            yield return Shot("c05-miejsce-"+place);
        }
        int sum=v.Amount;
        g.Play(Opening.Army,false); g.Sim.Choose(0,Races.Pick(g.Race,Perk.Order)); g.Sim.hp[1]=0; for(int i=0;i<30;i++) yield return null;
        Expect("pojedynek nie płaci",g.Sim.Ended && v.result==null && v.Amount==sum); yield return Shot("c06-pojedynek");

        // Zakup z potwierdzeniem.
        g.Leave(); v.save.glory=Glory.Price(Race.Demons)+340; yield return null; yield return null;
        yield return Shot("c07-menu-stac");
        yield return Click(BattleHud.GloryKey); yield return Shot("c08-sklep-stac");
        yield return Click(BattleHud.ShopBuy(demons)); Expect("zakup pyta",Get(g.Hud,"offer")!=null && !v.Owns(Race.Demons));
        yield return Shot("c09-potwierdzenie");
        yield return Click(BattleHud.ShopBack); Expect("okno zasłania sklep",g.Hud.Shop && Get(g.Hud,"offer")!=null);
        yield return Click(BattleHud.OfferKey(1)); Expect("rezygnacja",Get(g.Hud,"offer")==null && !v.Owns(Race.Demons));
        yield return Click(BattleHud.ShopBuy(demons)); yield return Click(BattleHud.OfferKey(0));
        Expect("rasa kupiona",v.Owns(Race.Demons) && v.Amount==340 && !v.Owns(Race.Undead)); yield return Shot("c10-kupione",5);
        yield return Click(BattleHud.ShopBuy(demons)); yield return Click(BattleHud.ShopBuy(undead)); Expect("drugi raz nie zabiera Chwały",v.Amount==340);
        yield return Click(BattleHud.ShopBack);
        g.Play(null,true); yield return null; yield return Click(BattleHud.RaceCard(demons)); yield return Click(BattleHud.RacePlay); Expect("kupiona rasa gra",g.Race==Race.Demons && g.Sim.races[0]==Race.Demons);
        g.Leave(); v.Read(); Expect("zapis przetrwał wczytanie",v.Amount==340 && v.Owns(Race.Demons) && v.save.bonuses==0 && v.save.matches==4);

        // Dzisiejsze ustawienie gry: każda rasa od razu, zapis bez zmian.
        g.Leave(); Glory.EveryRace=true; yield return null; yield return null;
        yield return Click(BattleHud.GloryKey); yield return Shot("c12-sklep-wszystko"); yield return Click(BattleHud.ShopBack);
        g.Play(null,true); yield return null; yield return Click(BattleHud.RaceCard(undead)); yield return Click(BattleHud.RacePlay); Expect("otwarta rasa gra bez zakupu",g.Race==Race.Undead && !v.save.Has(Race.Undead) && v.Amount==340);
        yield return Shot("c13-rasy-otwarte"); g.Leave();

        if(kept=="") PlayerPrefs.DeleteKey(key); else PlayerPrefs.SetString(key,kept);
        PlayerPrefs.SetInt(raceKey,keptRace); PlayerPrefs.Save(); v.sandbox=Glory.EveryRace=true;
    }

    // Cały samouczek prawdziwym dotykiem: propozycja, perk, każdy krok, wygrana, powtórka z menu i pominięcie.
    IEnumerator Lessons(Prototype g)
    {
        target=g;
        const string key="game.lesson";
        int kept=PlayerPrefs.GetInt(key,0);
        PlayerPrefs.DeleteKey(key);
        g.Leave(); yield return null; yield return null;
        g.Welcome=true; yield return Shot("s00-propozycja");
        yield return Click(BattleHud.LessonNo); Expect("pominięcie zapamiętane",!g.Welcome && PlayerPrefs.GetInt(key,0)==1 && (bool)Get(g,"menu"));
        yield return Shot("s01-menu");
        g.Welcome=true; yield return null; yield return null;
        yield return Click(BattleHud.LessonYes); Expect("start samouczka",g.Teaching && !(bool)Get(g,"menu") && g.Sim.Choosing && g.Sim.Lanes==2);
        yield return Shot("s02-perk");
        var before=g.Race; yield return Click(BattleHud.CardsKey); Expect("rasy nie da się zmienić w samouczku",!g.Hud.Cards && g.Race==before && g.Sim.races[0]==Race.Humans);
        yield return Click(Skin.At((Skin.W-836)/2+280,78,276,Skin.H/2-45)); Expect("polecany perk",g.Sim.magic[0].Choice==Perk.Crossbows);
        var b=g.Sim; int seen=-1; float limit=Time.realtimeSinceStartup+150;
        while(!g.Hud.LessonOver && !b.Ended && Time.realtimeSinceStartup<limit)
        {
            if((bool)Get(g.Hud,"second"))
            {
                yield return Shot("s90-drugi-perk",20);
                yield return Click(Skin.At((Skin.W-836)/2,78,276,Skin.H/2-45)); Expect("drugi perk w samouczku",b.magic[0].Second==Perk.Order);
                continue;
            }
            int now=g.Hud.LessonStep; var spot=g.Hud.LessonTarget;
            if(now!=seen)
            {
                seen=now;
                yield return Shot($"s{10+now}-krok",35);
                spot=g.Hud.LessonTarget;
                if(spot.width>0)
                {
                    float time=b.elapsed;
                    yield return Click(Skin.At(Skin.W-106,8,48,46)); yield return Click(Skin.At(9,Skin.H-157,148,148));
                    Expect($"krok {now}: reszta ekranu zablokowana, bitwa stoi",g.Speed==1 && g.Paused && b.elapsed==time && g.Hud.LessonStep==now && g.Hud.Blocks(new Vector2(Screen.width/2,Screen.height/2)));
                }
            }
            if(spot.width>0) { yield return Click(spot); Expect($"krok {now}: dotknięcie ramki",g.Hud.LessonStep>now || (bool)Get(g.Hud,"second")); if(g.Hud.LessonStep==now && !(bool)Get(g.Hud,"second")) break; }
            else yield return null;
        }
        Expect($"wszystkie kroki po {b.elapsed:0} s bitwy",g.Hud.LessonOver && !b.Ended);
        Expect("czego uczy lekcja",b.economies[0].Market==1 && b.economies[0].Level(0)+b.economies[0].Level(1)==3 && b.magic[0].Casts>=2 && b.heroes[0].Recruited && b.wards[0]==1);
        yield return Shot("s91-wolna-gra",20);
        Advance(b,300,null); for(int i=0;i<30;i++) yield return null;
        Expect($"wygrana po {b.elapsed:0} s",b.Ended && b.hp[0]>0); yield return Shot("s92-wynik");
        yield return Click(BattleHud.LessonEnd(0)); Expect("po lekcji wybór mapy",g.Hud.Lands && (bool)Get(g,"menu") && !g.Teaching && !g.Welcome);
        yield return Click(BattleHud.LandBack); yield return Click(BattleHud.LessonKey); Expect("samouczek z menu",g.Teaching && g.Sim.Choosing);
        g.Sim.Choose(0,Perk.Halberds); for(int i=0;i<30;i++) yield return null;
        g.Menu(); yield return null; yield return null; Expect("pauza działa w lekcji",(bool)Get(g,"confirmExit")); g.Resume(); yield return null;
        yield return Click(BattleHud.LessonSkip); Expect("pominięcie w trakcie",(bool)Get(g,"menu") && !g.Teaching);
        g.Play(null,true); yield return null; Expect("zwykła bitwa po lekcji",g.Sim.four && !g.Teaching && Skin.Only==null);
        PlayerPrefs.SetInt(key,kept); PlayerPrefs.Save();
    }

    // Nowe mapy: wybór, wszystkie narożniki startu, przypływ i lawina.
    // -mapa Mine sprawdza jedną mapę zamiast wszystkich.
    static Land[] Chosen()
    {
        var args=System.Environment.GetCommandLineArgs(); int i=System.Array.IndexOf(args,"-mapa");
        return i>=0 && System.Enum.TryParse(args[i+1],out Land one) ? new[]{ one } : new[]{ Land.Marsh,Land.Mountains,Land.Mine,Land.Desert,Land.Volcano,Land.Rift,Land.Blizzard };
    }
    IEnumerator LandShots(Prototype g,Race race)
    {
        target=g;
        g.Leave(); yield return null; yield return null;
        yield return Click(Skin.At(Mathf.Max(24,Skin.W*.06f),198,330,78));
        yield return Shot("90-wybor",20);
        foreach(var land in Chosen())
        {
            if(!g.Hud.Lands) { g.Leave(); yield return null; yield return null; yield return Click(Skin.At(Mathf.Max(24,Skin.W*.06f),198,330,78)); }
            yield return Click(BattleHud.LandCard((int)land));
            Expect("mapa "+land,!(bool)Get(g,"menu") && g.Sim.land==land && g.Sim.Choosing);
            g.Pick(race); Expect("mapa zostaje po zmianie rasy",g.Sim.land==land);
            var b=g.Sim; string n=land switch { Land.Marsh=>"91-bagna",Land.Mountains=>"92-gory",Land.Mine=>"94-kopalnia",Land.Desert=>"95-pustynia",Land.Rift=>"97-rozdarcie",Land.Blizzard=>"98-sniezyca",_=>"96-wulkan" };
            b.Choose(0,Races.Pick(race,Perk.Order)); g.Base(); yield return Shot(n+"-baza",60);
            var p=new Commander(0,Opening.Army);
            bool marsh=land==Land.Marsh;
            void Until(System.Func<bool> stop) { for(int i=0;i<30*400 && !stop() && !b.Ended;i++) { if(i%30==0) p.Decide(b); b.Step(1/30f); } }
            Until(()=>b.elapsed>150);
            if(marsh)
            {
                Until(()=>b.TideAtCentre && b.TideWait>0 && b.TideWait<=3); g.Paused=true; g.Jump(Vector2.zero); yield return Shot(n+"-zapowiedz",60);
                Until(()=>b.TideAtCentre && b.TideLeft>0 && b.TideLeft<=4); yield return Shot(n+"-srodek",40);
                Expect("wojsko czeka na brzegu",b.units.Any(u=>u.state=="Czeka na odpływ"));
                g.Overview(); Until(()=>!b.TideAtCentre && b.TideLeft>0 && b.TideLeft<=5); yield return Shot(n+"-boki",60);
            }
            else if(land==Land.Mine)
            {
                Until(()=>b.MineOwner==0); g.Paused=true; g.Jump(new Vector2(0,3)); yield return Shot(n+"-nasza",60);
                Expect("właściciel zarabia w pasku złota",b.MineIncome(0)==Battle.MinePay);
                Until(()=>b.MineChallenger>0 && b.MineProgress>Battle.MineTicks/2); yield return Shot(n+"-przejecie",20);
                g.Overview(); yield return null; yield return Click(Skin.At(8,104,164,40)); for(int i=0;i<60;i++) yield return null;
                var mid=g.View.WorldToViewportPoint(Vector3.zero); Expect("znacznik kopalni prowadzi do środka",!g.Wide && mid.x>.2f && mid.x<.8f && mid.y>.2f && mid.y<.8f);
                Until(()=>b.MineShut); yield return Shot(n+"-prastary",30);
                g.Overview(); yield return Shot(n+"-calosc",60);
            }
            else if(land==Land.Desert)
            {
                g.Base(); yield return Shot(n+"-spokoj",60);
                Until(()=>b.StormWait==2); g.Paused=true; g.Jump(Vector2.zero); yield return Shot(n+"-zapowiedz",60);
                Until(()=>b.StormLeft==9); Expect("burza skraca zasięg wieży",b.TowerRange<11); yield return Shot(n+"-burza",10);
                g.Overview(); yield return Shot(n+"-calosc",60);
            }
            else if(land==Land.Rift)
            {
                // Bez pauzy, bo jej przycisk zasłania środek mapy. Zdjęcie po 60 klatkach wypada sekundę później.
                g.Paused=false; g.Base(); yield return Shot(n+"-spokoj",60);
                Until(()=>b.QuakeWait==3); g.Jump(Vector2.zero); yield return Shot(n+"-zapowiedz",60);
                int seen_=b.Quakes; Until(()=>b.Quakes>seen_ && b.elapsed-b.QuakeTime>=.2f); yield return Shot(n+"-wstrzas",3);
                Until(()=>b.QuakeWait==3); g.Base(); yield return Shot(n+"-zamek",60);
                seen_=b.Quakes; Until(()=>b.Quakes>seen_ && b.elapsed-b.QuakeTime>=.2f); yield return Shot(n+"-zamek-wstrzas",3);
                Expect("trzęsienie rani albo oszczędza",b.spared[0] || b.shaken[0]>0);
                Until(()=>b.QuakeWait==3); b.mercy[0]=true; g.Base(); yield return Shot(n+"-laska",60);
                Until(()=>b.elapsed>330); g.Jump(Vector2.zero); yield return Shot(n+"-szerokie",60);
                g.Overview(); yield return Shot(n+"-calosc",60);
            }
            else if(land==Land.Blizzard)
            {
                bool Screen(float x,float z) { var q=g.View.WorldToViewportPoint(new Vector3(x,1,z)); return q.x>0 && q.x<1 && q.y>0 && q.y<1; }
                void Touch(float x,float z) => typeof(Prototype).GetMethod("Pick",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic,null,new[]{ typeof(Vector2) },null).Invoke(g,new object[]{ (Vector2)g.View.WorldToScreenPoint(new Vector3(x,1.6f,z)) });
                int hidden=Enumerable.Range(1,3).First(t=>!b.SeesCastle(0,t) && b.hp[t]>0);
                g.Paused=true; g.Rival(hidden); yield return Shot(n+"-zamek-ukryty",90);
                g.Hud.Close(); Touch(b.HomeX(hidden),b.HomeZ(hidden)); Expect("dotknięcie ukrytego zamku nic nie otwiera",Screen(b.HomeX(hidden),b.HomeZ(hidden)) && Get(g.Hud,"page").ToString()=="None");
                g.Overview(); yield return Shot(n+"-calosc",90);
                // Zwiadowca pod zamkiem rywala odsłania go razem z osadą.
                float sx=b.HomeX(hidden)*.72f, sz=b.HomeZ(hidden)*.72f;
                for(int i=0;i<9;i++) { Foe(b,0,sx+(i%3-1)*.9f,sz+(i/3-1)*.9f); b.units[b.units.Count-1].hp=9999; b.units[b.units.Count-1].stun=2; }
                b.Step(.3f); g.Rival(hidden); g.Hud.Close(); Expect("zwiadowcy odsłonili zamek",b.SeesCastle(0,hidden)); yield return Shot(n+"-zamek-odkryty",100);
                b.units.RemoveAll(u=>u.id>800000);
                b.Step(.3f); Expect("zamek znów ginie w zamieci",!b.SeesCastle(0,hidden)); g.Hud.OpenRival(hidden); yield return Shot(n+"-rywal",60);
                Fighter foe=null; Until(()=>(foe=b.units.FirstOrDefault(u=>u.team!=0 && u.team<4 && b.Sees(0,u.x,u.z)))!=null);
                g.Hud.Close(); g.Jump(new Vector2(foe.x,foe.z)); b.selected=foe; yield return Shot(n+"-walka",70); Expect("widocznego wroga można zaznaczyć",b.selected==foe);
                foe.x=b.HomeX(hidden); foe.z=b.HomeZ(hidden); yield return null; yield return null; Expect("wróg w zamieci traci zaznaczenie",b.selected==null);
                Until(()=>b.elapsed>240); g.Overview(); yield return Shot(n+"-pozniej",90); g.Jump(Vector2.zero); yield return Shot(n+"-srodek",70);
                g.Hud.Show(8); yield return Shot(n+"-superbron",40); g.Hud.Close();
            }
            else if(land==Land.Volcano)
            {
                Until(()=>b.LavaNext==0 && b.LavaWait==2); g.Paused=true; var c=b.camps[0]; g.Jump(new Vector2(c.x+4,c.z)); yield return Shot(n+"-zapowiedz",60);
                Until(()=>b.Closed(0) && b.LavaAge>=.6f); yield return Shot(n+"-wylew",3);
                Until(()=>b.Closed(0) && b.LavaAge>=12); yield return Shot(n+"-lawa",20);
                Expect("nikt nie stoi w lawie",!b.units.Any(u=>!u.stats.flying && b.Molten(u.x,u.z) && Mathf.Min((u.x-c.x)*(u.x-c.x)+(u.z-c.z)*(u.z-c.z),(u.x-b.camps[2].x)*(u.x-b.camps[2].x)+(u.z-b.camps[2].z)*(u.z-b.camps[2].z))<16));
                g.Overview(); yield return Shot(n+"-calosc",60);
                g.Jump(new Vector2(c.x+4,c.z)); Until(()=>b.Closed(1) && b.LavaAge>=2); yield return Shot(n+"-stygnie",60);
            }
            else
            {
                Until(()=>b.SlideWait==2); g.Paused=true; var c=b.camps[0]; g.Jump(new Vector2(c.x+4,c.z)); yield return Shot(n+"-zapowiedz",60);
                Until(()=>b.elapsed-b.SlideTime>=.35f && b.elapsed-b.SlideTime<1); yield return Shot(n+"-lawina",3);
                Until(()=>b.elapsed-b.SlideTime>=1.5f); yield return Shot(n+"-snieg",3);
                g.Overview(); yield return Shot(n+"-calosc",60);
            }
            g.Hud.OpenCamps(); yield return Shot(n+"-obozy",40);
            g.Hud.Close();
            for(int k=1;k<4;k++)
            {
                g.Corner=k; g.Restart(); b=g.Sim;
                Expect("narożnik "+k+" na mapie "+land,b.land==land && b.turn==k);
                b.Choose(0,Races.Pick(race,Perk.Order)); g.Base(); p=new Commander(0,Opening.Army); Advance(b,60,p);
                for(int i=0;i<60;i++) yield return null;
                var home=g.View.WorldToViewportPoint(new Vector3(b.HomeX(0),1,b.HomeZ(0)));
                Expect("zamek na ekranie",home.x>.08f && home.x<.92f && home.y>.12f && home.y<.92f);
                // Karta najbardziej z lewej prowadzi do koszar, które są na ekranie z lewej.
                float left=g.View.WorldToViewportPoint(new Vector3(b.GateAtX(0,b.OnScreen(0,0)),0,b.GateAtZ(0,b.OnScreen(0,0)))).x, right=g.View.WorldToViewportPoint(new Vector3(b.GateAtX(0,b.OnScreen(0,2)),0,b.GateAtZ(0,b.OnScreen(0,2)))).x;
                Expect("lewa linia po lewej",left<right);
                if(marsh) yield return Shot("93-naroznik-"+k,5);
                b.lane=b.OnScreen(0,0); g.Front(b.lane); g.Hud.OpenGate();
                if(marsh) yield return Shot("93-naroznik-"+k+"-koszary",60);
                g.Hud.Close();
            }
            g.Corner=0;
        }
        // Bez wymuszonego narożnika każdy mecz zaczyna się gdzie indziej niż poprzedni.
        g.Corner=null;
        int seen=0, last=-1; bool moved=true;
        for(int i=0;i<16;i++) { g.Restart(); moved&=g.Sim.turn!=last; last=g.Sim.turn; seen|=1<<last; yield return null; }
        Expect("losowe miejsce startu",moved && seen==15);
        g.Corner=0;
        // Płynność na nowych mapach przy pełnym wojsku.
        QualitySettings.vSyncCount=0; Application.targetFrameRate=1000;
        foreach(Land land in System.Enum.GetValues(typeof(Land)))
        {
            g.Play(null,true,land); g.Pick(race); var b=g.Sim; b.Choose(0,Races.Pick(race,Perk.Camps)); Advance(b,500,new Commander(0,Opening.Army)); g.Paused=false; g.Overview();
            for(int i=0;i<60;i++) yield return null;
            float t=Time.realtimeSinceStartup; int f=0; while(Time.realtimeSinceStartup-t<3) { f++; yield return null; }
            Debug.Log($"TEMPO {land} {f/(Time.realtimeSinceStartup-t):0} FPS, jednostek {b.units.Count}, trójkątów {g.Field.Triangles}");
        }
    }

    // Nagroda za Prastarego. Na Rozdrożu go nie ma, więc ten test gra na pustyni.
    IEnumerator Trophy(Prototype g)
    {
        g.Play(null,true,Land.Desert); g.Pick(Race.Humans); var b=g.Sim; b.Choose(0,Perk.Order); g.Paused=true; g.Hud.Close();
        void Safe() { for(int t=0;t<4;t++) b.hp[t]=b.CastleMax(t); }
        for(int i=0;i<30;i++) yield return null;
        foreach(bool monster in new[]{ false,true })
        {
            for(int i=0;i<700 && (b.beast==null || b.beast.hp<=0);i++) { Safe(); b.units.RemoveAll(u=>u!=b.beast); b.Step(1); }
            b.beast.attacker=0; b.beast.incoming=99999; b.Step(.04f); int gold=b.economies[0].Gold;
            Expect("nagroda czeka",b.PrizeTeam==0);
            yield return Click(Skin.At(Skin.W/2-160+(monster?162:10),108+31,148,58));
            Expect(monster?"nagroda: potwór":"nagroda: złoto",b.PrizeTeam<0 && (monster ? b.units.Any(u=>u.beast && u.team==0) : b.economies[0].Gold>=gold+Battle.PrizeGold));
        }
    }

    // Nowe klawisze i ekrany wersji 0.6.0.
    IEnumerator Powers(Prototype g,Battle b,float dx,System.Func<string> page)
    {
        void Safe() { for(int t=0;t<4;t++) b.hp[t]=b.CastleMax(t); }
        void Wait(System.Func<bool> ready) { for(int i=0;i<700 && !ready();i++) { b.ClearUnits(); Safe(); b.Step(1); } }
        g.Base(); for(int i=0;i<40;i++) yield return null;
        Wait(()=>b.WardWait(0)==0); b.ClearUnits();
        int cast=b.wards[0];
        yield return Click(Skin.At(Skin.W-150,Skin.H-220,69,59)); Expect("zaklęcie bez wrogów nie przepada",g.Race==Race.Makers || b.wards[0]==cast && b.WardWait(0)==0);
        if(g.Race==Race.Makers) { Wait(()=>b.WardWait(0)==0); b.ClearUnits(); cast=b.wards[0]; }
        b.lane=1; Foe(b,1,Battle.X(0)+Battle.DX(0,1)*4,Battle.Z(0)+Battle.DZ(0,1)*4);
        yield return Click(Skin.At(Skin.W-150,Skin.H-220,69,59)); Expect("zaklęcie zamku",b.wards[0]==cast+1);
        Wait(()=>b.WardWait(0)==0); b.ClearUnits(); Foe(b,1,Battle.X(0)+Battle.DX(0,1)*4,Battle.Z(0)+Battle.DZ(0,1)*4);
        g.Hud.Show(4); for(int i=0;i<30;i++) yield return null;
        yield return Click(Skin.At(dx+10,4+158,352,58)); Expect("zaklęcie z obrony",b.wards[0]==cast+2); g.Hud.Close(); for(int i=0;i<30;i++) yield return null;

        Expect("Rozdroże bez potwora",!b.Haunted && b.beast==null && b.BeastWait==0);
        Wait(()=>b.CanChooseSecond(0));
        float side=b.portals[0]!=null || b.bells[0]!=null?148:b.forges[0]!=null || Kin.New(g.Race) && g.Race<=Race.Bodiless?151:104; g.Paused=false; b.ClearUnits();
        yield return Click(Skin.At(8,side,164,50)); Expect("drugi perk zatrzymuje bitwę",(bool)Get(g.Hud,"second") && g.Paused);
        float x=(Skin.W-836)/2;
        yield return Click(Skin.At(x+696,6,140,46)); Expect("wybór można odłożyć",!(bool)Get(g.Hud,"second") && !g.Paused && b.magic[0].Second==Perk.None);
        yield return Click(Skin.At(8,side,164,50));
        yield return Click(Skin.At(x+280,78+Skin.H/2-39,276,Skin.H/2-45)); Expect("ten sam perk się nie liczy",b.magic[0].Second==Perk.None && (bool)Get(g.Hud,"second"));
        yield return Click(Skin.At(x+560,78+Skin.H/2-39,276,Skin.H/2-45)); Expect("drugi perk",b.magic[0].Second==Races.Pick(g.Race,Perk.Banner) && !g.Paused);
        g.Paused=true;

        b.economies[0].Prize(400); if(b.heroes[0].Body==null) { Wait(()=>b.CanSummon(0,0)); b.Summon(0,0); }
        var hero=b.heroes[0].Body; int line=hero.lane, other=(line+1)%3;
        g.Hud.Show(5); for(int i=0;i<30;i++) yield return null;
        if(b.heroes[4]!=null) yield return Click(Skin.At(dx+12,130,68,130));
        yield return Click(Skin.At(dx+10+other*118,4+314,115,44)); Expect("rozkaz zmiany linii",hero.rooted ? hero.lane==line : hero.lane==other);
        g.Hud.Close(); for(int i=0;i<30;i++) yield return null;

        Wait(()=>b.WeaponWait(0)==0); Safe(); b.economies[0].Prize(Battle.WeaponCost); int purse=b.economies[0].Gold;
        yield return Click(Skin.At(Skin.W-77,Skin.H-220,69,59)); Expect("strona superbroni",page()=="Weapon"); for(int i=0;i<20;i++) yield return null;
        yield return Click(Skin.At(dx+10,4+190+90,352,84)); Expect("strzał w drugiego rywala",b.dooms.Any(d=>d.team==0 && d.target==2) && b.economies[0].Gold==purse-Battle.WeaponCost && page()=="None");
        for(int i=0;i<30;i++) yield return null;
    }
}
#endif
