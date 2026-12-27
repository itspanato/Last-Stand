using UnityEngine;

// To, czego interfejs potrzebuje od gry. Resztę czyta wprost z Battle.
public interface IGame
{
    Battle Sim { get; }
    Camera View { get; }
    bool Paused { get; set; }
    float Speed { get; set; }
    bool Wide { get; }
    Race Race { get; }
    Level Level { get; }
    void Set(Level level);
    void Play(Opening? opponent,bool four,Land land=Land.Crossroads);
    // Mecz na tym stopniu drabiny. Mapę i karty ras daje rozdanie.
    void Climb(int step);
    Land Land { get; }
    void Pick(Race race);
    void Restart();
    void Menu();
    // Do menu albo od razu do wyboru mapy. Z drabiny wraca się na drabinę.
    void Leave(bool maps=false);
    void Resume();
    void Base();
    void Rival(int team);
    void Front(int lane);
    void CampAt(int index);
    void HeroView(bool twin=false);
    void Jump(Vector2 point);
    void Overview();
    // Chwała i odblokowane rasy.
    Treasury Treasury { get; }
    Chronicle Chronicle { get; }
    // Samouczek: propozycja przy pierwszej grze, trwająca lekcja i jej koniec.
    bool Welcome { get; }
    bool Teaching { get; }
    void Learn();
    void Decline();
}

// Ekran bitwy: mapa zostaje na całym ekranie, a sterowanie leży przy krawędziach pod kciukami.
public sealed partial class BattleHud
{
    static readonly string[] Levels={ "I","II","III","IV","V","VI","VII","VIII" };
    static readonly string[] Fronts={ "Lewa","Środek","Prawa" };
    static readonly string[] Teams={ "Niebiescy","Czerwoni","Złoci","Zieloni" };
    static readonly string[] LevelNames={ "Średni","Zaawansowany" };
    static readonly string[] Openings={ "Gospodarka","Wojsko","Technologie" };
    readonly TacticalMap map=new TacticalMap();
    IGame game;
    Battle b;
    float W, H;

    // Szuflada z prawej: 0 zamknięta … 1 otwarta.
    enum Page { None, Army, Units, Gate, Defence, Hero, Camps, Rival, Weapon, Forge, Own }
    Page page, shown;
    float slide;
    int unit=-1, rival=1;
    bool results, finished;
    string note; float noteUntil; Color noteColor;
    int leader=-1; float leaderTime=-100;
    int frame=-1, samples, fps, activeFrames;
    float sampleTime, activeSeconds;

    public bool Blocks(Vector2 p) => Skin.Blocks(p);
    public void Dispose() => map.Dispose();

    void Setup(IGame g)
    {
        game=g; b=g.Sim;
        Skin.Begin();
        W=Skin.W; H=Skin.H;
    }
    void Say(string text,Color color) { note=text; noteColor=color; noteUntil=Time.unscaledTime+2.2f; if(color==Skin.Violet) Sound.Touch("brak"); }
    static string Clock(float seconds) => $"{(int)seconds/60}:{(int)seconds%60:00}";

    // Dotknięcie budynku na mapie.
    public void OpenCastle() => Open(Page.Army);
    public void OpenGate() => Open(Page.Gate);
    public void OpenCamps() => Open(Page.Camps);
    public void OpenRival(int t) { rival=t; Open(Page.Rival); }
    public void Close() => page=Page.None;
    // Strona szuflady według numeru, dla automatycznych zdjęć.
    public void Show(int number,int detail=-1) { Open((Page)number); unit=detail; }
    void Open(Page p) { if(page!=p) Sound.Touch("panel"); page=p; unit=-1; b.selected=null; results=false; }
    void Toggle(Page p) { if(page==p) page=Page.None; else Open(p); }

    public void Draw(IGame g)
    {
        Setup(g);
        if(b.Choosing) { if(Shop) ShopScreen(); else if(Cards) CardScreen(); else ChoosePerk(); return; }
        if(second)
        {
            if(b.CanChooseSecond(0)) { ChoosePerk(true); return; }
            EndSecond();
        }
        Sample();
        if(g.Teaching) Teach();
        if(b.Ended && !finished) { finished=results=true; page=Page.None; b.selected=null; }
        if(b.Ended && page!=Page.None) page=Page.None;
        if(b.selected!=null && page!=Page.None && b.selected.hp<=0) b.selected=null;
        if(Event.current.type==EventType.Repaint)
        {
            slide=Mathf.MoveTowards(slide,page==Page.None?0:1,Time.unscaledDeltaTime*6);
            if(page!=Page.None) shown=page;
        }
        Skin.Cover=results ? new Rect(0,0,Screen.width,Screen.height) : page!=Page.None || slide>0 ? Skin.At(W-(DW+4)*Mathf.SmoothStep(0,1,slide),0,DW+40,H) : b.selected!=null ? CardArea : default;
        TopBar();
        if(slide<1) Actions(1-Mathf.Clamp01(slide*1.6f));
        if(b.Open)
        {
            LaneCards();
            if(b.selected==null) map.Draw(Skin.At(9,H-157,148,148),b,g.View,g.Jump,g.Teaching?Lesson.Map:null);
            var r=Skin.At(163,H-53,44,44);
            if(b.selected==null)
            {
                if(Skin.Key(r,Skin.Sand,out var face)) g.Overview();
                Zoom(face,g.Wide);
            }
        }
        News();
        Prize();
        if(!results) Skin.Cover=default;
        if(slide>0) Drawer(Mathf.SmoothStep(0,1,slide));
        UnitCard();
        Skin.Cover=default;
        if(results) { if(g.Teaching) LessonResults(); else Results(); }
        else if(b.Ended)
        {
            if(Skin.Button(Skin.At(W/2-80,64,160,46),"Wyniki",Skin.Gold)) results=true;
        }
        else if(g.Paused && page==Page.None && b.selected==null && !Locked)
        {
            var r=Skin.At(W/2-95,H/2-34,190,68);
            if(Skin.Key(r,Skin.Green,out var face,16)) g.Paused=false;
            Skin.Bold(face,b.elapsed<.1f?"Zaczynamy!":"Graj dalej",25,Skin.White);
        }
        if(g.Teaching) Guide();
    }

    // Cztery narożniki: szerszy albo bliższy widok.
    static void Zoom(Rect r,bool wide)
    {
        for(int i=0;i<4;i++)
        {
            int x=i%2==0?-1:1,y=i<2?-1:1;
            float cx=r.center.x+x*(wide?6:11)*Skin.U,cy=r.center.y+y*(wide?6:11)*Skin.U,l=7*Skin.U,t=2.8f*Skin.U;
            int dx=wide?x:-x,dy=wide?y:-y;
            Skin.Fill(new Rect(Mathf.Min(cx,cx+dx*l),cy-t/2,l,t),Skin.Ink,1);
            Skin.Fill(new Rect(cx-t/2,Mathf.Min(cy,cy+dy*l),t,l),Skin.Ink,1);
        }
    }

    void Sample()
    {
        if(frame==Time.frameCount) return;
        frame=Time.frameCount;
        if(!game.Paused && !b.Ended) { activeFrames++; activeSeconds+=Time.unscaledDeltaTime; }
        samples++;
        sampleTime+=Time.unscaledDeltaTime;
        if(sampleTime<.5f) return;
        fps=Mathf.RoundToInt(samples/sampleTime);
        samples=0; sampleTime=0;
    }

    void TopBar()
    {
        var e=b.economies[0];
        var r=Skin.At(8,8,164,46);
        Skin.Pill(r,14); Skin.Zone(r);
        Skin.Icon(Skin.In(r,2,2,42,42),"Zloto");
        Skin.Text(Skin.In(r,46,2,72,42),e.Gold.ToString(),25,Skin.Gold,TextAnchor.MiddleLeft);
        int help=b.Relief(0);
        Skin.Text(Skin.In(r,108,help>0?4:3,50,help>0?24:42),$"+{e.Income+b.CampPay(0)*b.Owned(0)+b.MineIncome(0)+help}/s",15,Skin.Mint,TextAnchor.MiddleRight);
        if(help>0) Skin.Text(Skin.In(r,100,25,58,16),"pomoc "+help,10.5f,Skin.Gold,TextAnchor.MiddleRight);
        if(b.four)
        {
            r=Skin.At(8,60,104,40);
            if(Skin.Tap(r,out bool down)) Toggle(Page.Camps);
            Skin.Fill(r,down?Skin.Wood:Skin.Dark,12); Skin.Frame(r,page==Page.Camps?Skin.Gold:Skin.Ink,1.6f,12);
            Skin.Icon(Skin.In(r,3,1,38,38),b.Owned(0)>0?"Oboz-0":"Oboz-4");
            Skin.Text(Skin.In(r,42,0,56,40),b.Owned(0)+" / 4",18,Skin.White);
        }
        float side=b.Open?104:60;
        if(b.land!=Land.Crossroads) { LandChip(Skin.At(8,side,164,40)); side+=44; }
        if(b.portals[0]!=null) { PortalChip(Skin.At(8,side,164,40)); side+=44; }
        if(b.bells[0]!=null) { BellChip(Skin.At(8,side,164,40)); side+=44; }
        if(b.forges[0]!=null) { ForgeChip(Skin.At(8,side,164,43)); side+=47; }
        if(OwnPage) { OwnChip(Skin.At(8,side,164,43)); side+=47; }
        if(b.CanChooseSecond(0))
        {
            r=Skin.At(8,side,164,50);
            Skin.Fill(Skin.Grow(r,1+2.5f*(.5f+.5f*Mathf.Sin(Time.unscaledTime*5))),new Color(1,.85f,.3f,.45f),15);
            if(Skin.Key(r,Skin.Gold,out var gift,13)) OpenSecond();
            Skin.Icon(Skin.In(gift,4,4,38,38),"Gwiazda");
            Skin.Text(Skin.In(gift,46,0,108,46),"Drugi perk!",17,Skin.Ink,TextAnchor.MiddleLeft);
        }

        float chip=b.four?92:150, clock=100, gap=4, total=b.Sides*(chip+gap)+clock, x=(W-total)/2;
        x=Mathf.Max(176,Mathf.Min(x,Mathf.Lerp(W-164,W-380,slide)-total));
        for(int t=0;t<b.Sides;t++)
        {
            if(t==b.Sides/2) { Timer(Skin.At(x,6,clock,50)); x+=clock+gap; }
            Chip(Skin.At(x,8,chip,46),t);
            x+=chip+gap;
        }

        r=Skin.At(W-158,8,48,46);
        if(Skin.Key(r,game.Paused?Skin.Green:Skin.Sand,out var face) && !b.Ended) game.Paused=!game.Paused;
        PauseSign(face,game.Paused);
        if(Skin.Button(Skin.At(W-106,8,48,46),game.Speed==.5f?"½×":game.Speed+"×",Skin.Sand,19))
            game.Speed=game.Speed<1?1:game.Speed<2?2:game.Speed<4?4:.5f;
        if(Skin.Key(Skin.At(W-54,8,46,46),Skin.Sand,out face)) game.Menu();
        for(int i=-1;i<=1;i++) Skin.Fill(new Rect(face.center.x-10*Skin.U,face.center.y+(i*7-1.6f)*Skin.U,20*Skin.U,3.4f*Skin.U),Skin.Ink,2);
        Skin.Text(Skin.At(W-158,55,150,14),fps>0?fps+" FPS":"",10,new Color(1,1,1,.75f),TextAnchor.MiddleRight);
    }
    // Portal: ile do następnego demona i jakie jest ryzyko. Ostrzega, gdy pęta pękają.
    void PortalChip(Rect r)
    {
        var p=b.portals[0];
        if(Skin.Tap(r,out bool down)) Toggle(Page.Army);
        bool alarm=p.Breaking;
        Skin.Fill(r,down?Skin.Wood:alarm && Mathf.Repeat(Time.unscaledTime*3,1)<.5f?Skin.Red:Skin.Dark,12); Skin.Frame(r,alarm?Skin.Red:Skin.Ink,1.6f,12);
        Skin.Icon(Skin.In(r,3,1,38,38),"Portal");
        int risk=b.PortalRisk(0);
        Skin.Text(Skin.In(r,44,2,116,20),alarm?"Pęta pękają!":$"Demon za {Mathf.Max(0,p.Wait)} s",14,Skin.White,TextAnchor.MiddleLeft);
        Skin.Text(Skin.In(r,44,20,116,17),b.magic[0].Has(Perk.Harvest)?$"Dusze {p.Souls}/{Battle.SoulPrice}  ·  ryzyko {risk}%":risk==0?"Zawsze spętany":$"Ryzyko zerwania {risk}%",11,risk==0?Skin.Mint:Skin.Gold,TextAnchor.MiddleLeft);
    }
    // Dzwon katedry: ile do uderzenia i ile kości na nie czeka. Ruina przyspiesza dzwon, więc widać też jego tempo.
    void BellChip(Rect r)
    {
        var bell=b.bells[0];
        if(Skin.Tap(r,out bool down)) Toggle(Page.Army);
        bool rings=b.elapsed-bell.TollTime<2.5f;
        int waiting=b.BonesOf(0), haste=Mathf.RoundToInt(100*b.BellPace(0))-100;
        Skin.Fill(r,down?Skin.Wood:Skin.Dark,12); Skin.Frame(r,rings?Skin.Mint:Skin.Ink,1.6f,12);
        Skin.Icon(Skin.In(r,3,1,38,38),"Dzwon");
        Skin.Text(Skin.In(r,44,2,116,20),rings?(bell.LastRaised>0?$"Wstało: {bell.LastRaised}":"Dzwon bije"):$"Dzwon za {bell.Wait} s",14,Skin.White,TextAnchor.MiddleLeft);
        Skin.Text(Skin.In(r,44,20,116,17),$"Kości {waiting}"+(haste>0?$"  ·  tempo +{haste}%":""),11,waiting>0?Skin.Mint:Skin.Gold,TextAnchor.MiddleLeft);
    }
    static void PauseSign(Rect f,bool paused)
    {
        float u=Skin.U;
        if(!paused) { Skin.Fill(new Rect(f.center.x-8*u,f.center.y-10*u,6*u,20*u),Skin.Ink,2); Skin.Fill(new Rect(f.center.x+2*u,f.center.y-10*u,6*u,20*u),Skin.Ink,2); }
        else for(int i=0;i<9;i++) Skin.Fill(new Rect(f.center.x+(-7+i*1.8f)*u,f.center.y-(10-i*1.1f)*u,2.2f*u,(20-i*2.2f)*u),Skin.White);
    }

    void Timer(Rect r)
    {
        Skin.Pill(r,14); Skin.Zone(r);
        Skin.Text(Skin.In(r,0,3,100,24),Clock(b.elapsed),20,Skin.White);
        float until=b.UntilWave;
        Skin.Text(Skin.In(r,0,24,100,14),b.Ended?b.Outcome:!b.Trains(b.Active)?"Droga bez fal":$"Fala {b.Wave+1} za {Mathf.CeilToInt(until)} s",11.5f,Skin.Gold);
        if(!b.Ended) Skin.Bar(Skin.In(r,10,39,80,6),1-until/Mathf.Max(1,b.Period(b.Active)),Skin.Gold);
    }

    static int CastleRank(Battle b,int t) => Battlefield.CastleLevel(b,t);
    // Czym ta strona jeszcze stoi: zamkiem, a po jego utracie koszarami, jeśli stopień drabiny na to pozwala.
    static string Seat(Battle b,int t)
    {
        if(!b.Alive(t)) return "Czaszka";
        if(b.hp[t]>0) return Folk.Of(b,t).Castle(b.KnownRank(0,t))+"-"+t;
        int level=1;
        for(int l=0;l<b.Lanes;l++) if(b.gateHp[b.Slot(t,l)]>0) level=Mathf.Max(level,b.economies[t].Level(l));
        return Folk.Of(b,t).Barracks(level-1)+"-"+t;
    }
    static float Health(Battle b,int t)
    {
        if(b.hp[t]>0) return b.KnownCastle(0,t)/(float)b.CastleMax(t);
        float sum=0;
        for(int l=0;l<b.Lanes;l++) sum+=b.gateHp[b.Slot(t,l)];
        return sum/(b.Lanes*b.BarracksMax(t));
    }
    void Chip(Rect r,int t)
    {
        bool live=b.Alive(t);
        if(Skin.Tap(r,out bool down))
        {
            if(t==0) { game.Base(); Close(); }
            else { game.Rival(t); OpenRival(t); }
        }
        var c=Skin.Side(t);
        // W śnieżycy licznik pokazuje ostatni widziany stan i jest przygaszony.
        bool seen=!b.Blind || b.hp[t]<=0 || b.SeesCastle(0,t);
        int health=b.KnownCastle(0,t);
        Skin.Fill(r,down?Skin.Wood:Skin.Dark,14);
        Skin.Frame(r,live?c:Skin.Grey,page==Page.Rival && rival==t?3.4f:2,14);
        Skin.Icon(Skin.In(r,3,2,40,40),Seat(b,t),seen?1:.6f,false);
        float w=r.width/Skin.U-48;
        Skin.Text(Skin.In(r,44,5,w,20),!live?"Upadł":b.hp[t]<=0?"× "+b.Standing(t):seen?health.ToString():health+"?",15,live && seen?Skin.White:Skin.Grey);
        if(live) Skin.Bar(Skin.In(r,44,27,w,10),Health(b,t),seen?c:Color.Lerp(c,Skin.Grey,.6f));
        if(b.Leader==t) Skin.Icon(Skin.In(r,26,-6,22,22),"Korona");
        // Lecąca superbroń: wszyscy widzą cel, strzelca i czas.
        Doom next=null;
        foreach(var d in b.dooms) if(d.target==t && (next==null || d.time<next.time)) next=d;
        if(next==null) return;
        var tag=Skin.In(r,r.width/Skin.U/2-36,48,72,30);
        Skin.Fill(tag,Mathf.Repeat(Time.unscaledTime*3,1)<.5f?Skin.Red:Skin.Dark,10); Skin.Frame(tag,Skin.Side(next.team),2.4f,10);
        Skin.Icon(Skin.In(tag,4,2,26,26),Folk.Of(b,next.team).WeaponIcon);
        Skin.Text(Skin.In(tag,31,0,38,30),Mathf.CeilToInt(next.time)+" s",16,Skin.White);
    }

    void CastWard()
    {
        if(b.hp[0]<=0) { Say("Zaklęcie przepadło razem z zamkiem",Skin.Violet); return; }
        int wait=b.WardWait(0), foes=b.WardTargets(0);
        bool part=false, body=false;
        if(b.Making(0)) for(int q=0;q<b.Shops(0);q++) { var w=b.forges[0].shops[q]; part|=w.Count<Battle.PartsLimit && !b.Stalled(0,q); body|=w.Body!=null; }
        if(b.Ward(0)) { Say(b.Making(0)?"Iskra! "+(part?"Część gotowa":body?"Prototyp naprawiony":"Piorun uderza")+(foes>0?$", trafia wrogów: {foes}":""):$"{Mine.spell}! Trafia wrogów: {foes}",Skin.Mint); return; }
        Say(wait>0?$"{Mine.spell} za {wait} s":"Brak wrogów przy zamku",Skin.Violet);
    }
    // Wybór perku zatrzymuje bitwę i oddaje tempo po zamknięciu.
    bool second, held;
    public void OpenSecond() { offered=true; Close(); b.selected=null; second=true; held=game.Paused; game.Paused=true; }
    void EndSecond() { second=false; game.Paused=held; }

    // Nagroda za potwora: dwa duże przyciski i odliczanie. Bez wyboru wpada złoto.
    void Prize()
    {
        if(b.PrizeTeam!=0 || b.Ended) return;
        float mid=page!=Page.None ? (W-376)/2+60 : W/2;
        var r=Skin.At(mid-160,108+Drop,320,98);
        Skin.Zone(r); Skin.Sheet(r,14);
        Skin.Text(Skin.In(r,10,6,300,22),$"Prastary pokonany! Wybierz nagrodę ({b.PrizeLeft} s)",14,Skin.Ink);
        if(Skin.Key(Skin.In(r,10,31,148,58),Skin.Gold,out var face,12) && b.Claim(0,false)) Say($"+{b.PrizeValue} złota",Skin.Gold);
        Skin.Icon(Skin.In(face,6,6,42,42),"Zloto");
        Skin.Text(Skin.In(face,50,0,92,54),"+"+b.PrizeValue,22,Skin.Ink);
        if(b.PrizeTeam!=0) return;
        if(Skin.Key(Skin.In(r,162,31,148,58),Skin.Green,out face,12) && b.Claim(0,true)) Say("Prastary walczy po twojej stronie!",Skin.Mint);
        Skin.Icon(Skin.In(face,2,0,54,54),"Prastary-0");
        Skin.Text(Skin.In(face,56,0,86,54),"Potwór",18,Skin.White);
    }

    // Jeden komunikat naraz. Atak na bazę jest przyciskiem, który pokazuje zagrożoną linię.
    void News()
    {
        if(b.Ended) return;
        float mid=W/2;
        if(page!=Page.None) mid=(W-376)/2+60;
        if(Time.unscaledTime<noteUntil) { Toast(mid,note,noteColor); return; }
        var e=b.economies[0];
        if(b.Leader!=leader) { leader=b.Leader; leaderTime=b.elapsed; }
        if(b.step>0 && b.elapsed<7) { Toast(mid,$"Stopień {b.step}. {NewRule(b.step,b.land)}",Skin.Gold); return; }
        // Na wyższych stopniach drabiny utrata zamku nie kończy gry.
        if(b.hp[0]<=0 && b.elapsed-b.Razed(0)<7) { Toast(mid,"Twój zamek padł! Walczysz dalej, dopóki stoją koszary",Skin.Red); return; }
        for(int t=1;t<b.Sides;t++) if(b.hp[t]<=0 && b.Alive(t) && b.elapsed-b.Razed(t)<5) { Toast(mid,$"{Teams[t]} bez zamku. Zburz jeszcze ich koszary: {b.Standing(t)}",Skin.Side(t)); return; }
        if(b.elapsed-b.LevyTime<5) { Toast(mid,"Pospolite ruszenie! Dwie dodatkowe fale",Skin.Gold); return; }
        var gate=b.portals[0];
        if(gate!=null && gate.Breaking) { Toast(mid,$"Demon zrywa pęta! Wyjdzie za {Mathf.Max(1,gate.Wait)} s",Skin.Red); return; }
        if(gate!=null && b.elapsed-gate.EscapeTime<4) { Toast(mid,$"Niespętany demon atakuje twoją bazę! Wypali się po {Battle.WildLife} s",Skin.Red); return; }
        if(MakerNews(mid) || KinNews(mid)) return;
        Doom doom=null;
        foreach(var d in b.dooms) if((d.target==0 || d.time>Battle.WeaponFlight-4) && (doom==null || d.target==0 && (doom.target!=0 || d.time<doom.time))) doom=d;
        if(doom!=null && doom.target==0 && (doom.time>Battle.WeaponFlight-4 || doom.time<4))
        { Toast(mid,b.Making(doom.team)?$"{Teams[doom.team]} budzą boga! Ruszy na ciebie za {Mathf.CeilToInt(doom.time)} s":$"{Folk.Of(b,doom.team).weapon} uderzy w {(b.hp[0]>0?"twój zamek":"twoje koszary")} za {Mathf.CeilToInt(doom.time)} s!",Skin.Red); return; }
        if(b.Threat(0))
        {
            int l=b.Open?b.Danger(0):0;
            string side=b.arena!=null?"Atak: "+LaneName(l).ToLower()+" droga!":!b.four?"Wróg pod bazą!":l==1?"Atak środkiem!":b.OnScreen(0,l)==0?"Atak z lewej!":"Atak z prawej!";
            var r=Skin.At(mid-88,62+Drop,176,44);
            float pulse=.5f+.5f*Mathf.Sin(Time.unscaledTime*6);
            Skin.Fill(Skin.Grow(r,2+3*pulse),new Color(1,.3f,.2f,.35f),16);
            if(Skin.Key(r,Skin.Red,out var face,13))
            {
                if(b.Open) b.lane=l;
                game.Front(l);
                Open(Page.Defence);
            }
            Skin.Icon(Skin.In(face,6,3,32,32),"Czaszka");
            Skin.Text(Skin.In(face,40,0,128,38),side,17,Skin.White);
            return;
        }
        if(LandNews(mid)) return;
        if(doom!=null && doom.target!=0) Toast(mid,b.Making(doom.team)?$"{(doom.team==0?"Twój bóg":Teams[doom.team]+": bóg")} rusza za {Mathf.CeilToInt(doom.time)} s, cel: {Teams[doom.target].ToLower()}":doom.team==0?$"{Mine.weapon} leci w cel: {Teams[doom.target].ToLower()}":$"{Teams[doom.team]} strzelają z superbroni w cel: {Teams[doom.target].ToLower()}",Skin.Side(doom.team));
        else if(b.elapsed-b.BeastTime<5) Toast(mid,"Prastary obudził się w środku mapy!",Skin.Gold);
        else if(b.elapsed-b.WinTime<4 && b.BeastWinner>0) Toast(mid,$"{Teams[b.BeastWinner]} pokonali Prastarego",Skin.Side(b.BeastWinner));
        else if(b.Haunted && b.beast==null && b.PrizeTeam<0 && b.BeastWait>0 && b.BeastWait<=6) Toast(mid,$"Prastary zbudzi się w środku za {b.BeastWait} s",Skin.Gold);
        else if(b.elapsed>=b.WeaponFrom && b.elapsed<b.WeaponFrom+6) Toast(mid,"Superbronie gotowe! Kosztują "+Battle.WeaponCost+" złota",Skin.Gold);
        else if(e.Loot>0 && b.elapsed-e.LootTime<4) Toast(mid,$"+{e.Loot} złota za {(e.Loot>=Battle.CastleSalvage?"zamek":"koszary")}!",Skin.Gold);
        else if(leader>=0 && b.elapsed-leaderTime<6) Toast(mid,b.arena!=null?(leader==0?$"Prowadzisz! Wróg dostaje {Battle.Bounty}× złota za twoje wojsko":$"Wróg prowadzi: {Battle.Bounty}× złota za jego wojsko"):leader==0?"Prowadzisz! Rywale celują w ciebie":$"{Teams[leader]} prowadzą: {Battle.Bounty}× złota za ich wojsko",Skin.Side(leader));
        else if(b.CampZeal>0 && b.elapsed-b.ZealFrom<8) Toast(mid,"Od teraz obozy wzmacniają atak",Skin.Gold);
    }
    // Odliczanie superbroni wisi pod zamkami, więc komunikaty robią mu miejsce.
    float Drop => b.dooms.Count>0?28:0;
    void Toast(float mid,string text,Color c)
    {
        float w=Skin.Width(text,16)+32, size=16;
        if(page!=Page.None)
        {
            // Przy otwartym panelu długi napis mieści się między licznikiem obozów a panelem. Na tablecie jest tam ciasno.
            float left=116, right=W-384, room=right-left;
            if(w>room) { size=16*(room-28)/(w-32); w=room; }
            mid=Mathf.Clamp(mid,left+w/2,right-w/2);
        }
        var r=Skin.At(mid-w/2,64+Drop,w,34);
        Skin.Pill(r,17);
        Skin.Text(r,text,size,Color.Lerp(c,Color.white,.25f));
    }

    // Trzy linie gracza. Karta wybiera linię, a kolejne dotknięcie otwiera koszary.
    void LaneCards()
    {
        float right=Mathf.Lerp(W-216,W-380,slide), left=b.selected!=null?298:213, room=right-left, w=Mathf.Min(140,(room-4*(b.Lanes-1))/b.Lanes), x=left+(room-b.Lanes*w-4*(b.Lanes-1))/2;
        bool threat=b.Threat(0);
        int danger=threat?b.Danger(0):-1;
        for(int k=0;k<b.Lanes;k++,x+=w+4)
        {
            int l=b.OnScreen(0,k);
            var r=Skin.At(x,H-67,w,58);
            bool mine=b.lane==l, stands=b.gateHp[b.Slot(0,l)]>0;
            if(Skin.Tap(r,out bool down))
            {
                if(Sending && b.Shops(0)==1 && b.CanLaunch(0,l)) { b.lane=l; SendTo(l); }
                else if(Sending && b.Shops(0)>1) b.lane=l;
                else if(mine || page==Page.Gate) { if(mine && page==Page.Gate) Close(); else { b.lane=l; Open(Page.Gate); game.Front(l); } }
                else b.lane=l;
                b.selected=null;
                mine=b.lane==l;
            }
            Skin.Fill(r,down?Skin.Wood:Skin.Dark,13);
            Skin.Frame(r,mine?Skin.Gold:danger==l?Skin.Red:Skin.Ink,mine?3:1.6f,13);
            bool slim=w<110;
            int level=b.economies[0].Level(l);
            Skin.Icon(Skin.In(r,slim?w/2-22:3,slim?-6:3,slim?44:50,slim?44:50),OwnBarracks(l));
            float tx=slim?3:54, tw=w-tx-7;
            if(!slim) Skin.Text(Skin.In(r,tx,6,b.arena!=null?tw-20:tw,20),LaneName(l),16,mine?Skin.Gold:Skin.White,TextAnchor.MiddleLeft);
            Skin.Text(Skin.In(r,slim?w-24:tx,slim?3:6,slim?20:tw,20),stands?Levels[level-1]:"×",14,Skin.Sand,TextAnchor.MiddleRight);
            Skin.Bar(Skin.In(r,slim?7:tx,slim?41:33,slim?w-14:tw,10),b.gateHp[b.Slot(0,l)]/(float)b.BarracksMax(0),stands?Skin.Blue:Skin.Grey);
            if(danger==l) Skin.Icon(Skin.In(r,-7,-11,26,26),"Czaszka");
        }
    }

    bool Affordable()
    {
        var e=b.economies[0];
        int c=e.Cost(Upgrade.Market);
        if(c>0 && c<=e.Gold) return true;
        foreach(var t in e.tree.techs) { c=e.Cost(t.item); if(c>0 && c<=e.Gold) return true; }
        return false;
    }
    // Prawy kciuk: ulepszenia, bohater, obrona i dwa czary.
    void Actions(float alpha)
    {
        if(alpha<=0 || b.Ended) return;
        float y=(1-alpha)*150;
        var e=b.economies[0];
        // Z pary bohaterów przycisk pokazuje tego, którego brakuje.
        bool other=b.Second(0)!=null && b.heroes[0].Body!=null && b.Second(0).Body==null;
        var h=b.heroes[other?4:0];
        if(Skin.Key(Skin.At(W-84,H-84+y,76,75),Skin.Gold,out var face,16)) Open(Page.Army);
        Skin.Icon(Skin.In(face,13,0,46,46),"Mlot");
        Skin.Text(Skin.In(face,0,47,72,18),"Ulepszenia",12.5f,Skin.Ink);
        if(Affordable()) Badge(face,72);

        if(Skin.Key(Skin.At(W-150,H-76+y,62,67),Skin.Sand,out face,14)) { twin=other; Open(Page.Hero); }
        int wait=b.ReturnIn(0,other);
        Skin.Icon(Skin.In(face,5,-4,48,48),(other?Mine.secondFace:HeroFace)+"-0",h.Body==null && wait>0?.4f:1);
        if(h.Body!=null) Skin.Bar(Skin.In(face,6,47,46,9),h.Body.hp/(float)h.Stats.maxHp,Skin.Green);
        else if(wait>0) Skin.Bold(Skin.In(face,0,10,58,30),wait+" s",19,Skin.White);
        else { Price(Skin.In(face,2,43,54,18),h.Price,13,e.Gold>=h.Price); }
        if(h.Body==null && wait==0 && e.Gold>=h.Price) Badge(face,58);

        if(Skin.Key(Skin.At(W-216,H-76+y,62,67),Skin.Sand,out face,14)) Open(Page.Defence);
        Skin.Icon(Skin.In(face,9,2,40,40),"Pancerz");
        Skin.Text(Skin.In(face,0,43,58,17),"Obrona",12.5f,Skin.Ink);

        var m=b.magic[0];
        var pool=Skin.At(W-150,H-157+y,142,14);
        Skin.Bar(pool,m.Mana/100f,Skin.Violet);
        Skin.Bold(pool,"Mana "+m.Mana,11,Skin.White);
        SpellKey(Spell.Rally,"Okrzyk",Skin.At(W-150,H-140+y,69,59));
        SpellKey(Spell.Heal,"Leczenie",Skin.At(W-77,H-140+y,69,59));

        // Nad paskiem many dwa klawisze, które nie kosztują many: zaklęcie zamku i superbroń.
        wait=b.WardWait(0);
        bool ready=b.CanWard(0);
        var at=Skin.At(W-150,H-220+y,69,59);
        if(ready && b.Threat(0)) Skin.Fill(Skin.Grow(at,1+3*(.5f+.5f*Mathf.Sin(Time.unscaledTime*6))),new Color(.5f,1,.4f,.45f),16);
        if(Skin.Key(at,ready?Skin.Green:Skin.Grey,out face,14)) CastWard();
        Skin.Icon(Skin.In(face,12,-2,40,40),Mine.SpellIcon,wait>0?.5f:1);
        if(wait>0) Skin.Bold(Skin.In(face,0,0,65,34),wait+" s",18,Skin.White);
        Skin.Text(Skin.In(face,2,36,61,17),"Zaklęcie",12,Skin.Ink);

        wait=b.WeaponWait(0);
        ready=wait==0 && e.Gold>=Battle.WeaponCost;
        if(Skin.Key(Skin.At(W-77,H-220+y,69,59),ready?Skin.Gold:Skin.Grey,out face,14)) Open(Page.Weapon);
        Skin.Icon(Skin.In(face,12,-2,40,40),Mine.WeaponIcon,wait>0?.5f:1);
        if(wait>0) Skin.Bold(Skin.In(face,0,0,65,34),Clock(wait),18,Skin.White);
        if(wait>0) Skin.Text(Skin.In(face,2,36,61,17),"Superbroń",12,Skin.Ink); else Price(Skin.In(face,2,36,61,17),Battle.WeaponCost,13,ready);
        if(ready) Badge(face,65);
    }
    static void Badge(Rect face,float w)
    {
        float s=1+.12f*Mathf.Sin(Time.unscaledTime*5);
        var r=Skin.In(face,w-15,-7,20,20);
        r=Skin.Grow(r,(s-1)*20);
        Skin.Fill(r,Skin.Ink,12); Skin.Fill(Skin.Grow(r,-1.8f),Skin.Green,12);
        Skin.Fill(new Rect(r.center.x-4.5f*Skin.U,r.center.y-1.2f*Skin.U,9*Skin.U,2.4f*Skin.U),Skin.White); Skin.Fill(new Rect(r.center.x-1.2f*Skin.U,r.center.y-4.5f*Skin.U,2.4f*Skin.U,9*Skin.U),Skin.White);
    }
    void SpellKey(Spell spell,string name,Rect r)
    {
        int wait=b.SpellWait(0,spell), cost=Magic.Cost(spell), n=b.Targets(0,b.lane,spell);
        bool ready=wait==0 && n>0 && b.magic[0].Mana>=cost;
        if(Skin.Key(r,ready?new Color32(196,164,250,255):Skin.Grey,out var face,14))
        {
            if(ready && b.Cast(0,b.lane,spell)) Say(spell==Spell.Rally?$"Okrzyk: +5 ataku dla {n}":$"Leczenie: {n} rannych",Skin.Mint);
            else Say(wait>0?$"{name} za {wait} s":n==0?(spell==Spell.Heal?"Brak rannych na tej linii":"Brak wojska na tej linii"):$"Brakuje {cost-b.magic[0].Mana} many",Skin.Violet);
        }
        Skin.Icon(Skin.In(face,14,-1,36,36),name,ready?1:.55f);
        if(wait>0) Skin.Bold(Skin.In(face,0,0,65,34),wait+" s",18,Skin.White);
        Skin.Text(Skin.In(face,2,35,61,17),name,12,Skin.Ink);
    }
    static void Price(Rect r,int cost,float size,bool enough)
    {
        string s=cost.ToString();
        float w=Skin.Width(s,size)*Skin.U,i=size*1.25f*Skin.U,x=r.center.x-(w+i+2*Skin.U)/2;
        Skin.Icon(new Rect(x,r.center.y-i/2,i,i),"Zloto");
        Skin.Text(new Rect(x+i+2*Skin.U,r.y,w+2*Skin.U,r.height),s,size,enough?Skin.Ink:new Color32(168,52,36,255));
    }

    static readonly string[][] Roads2={ new[]{ "Górna","Dolna" }, new[]{ "Górna","Środkowa","Dolna" }, new[]{ "Górna","Druga","Trzecia","Dolna" } };
    string LaneName(int l) => b.arena==null ? Fronts[b.OnScreen(0,l)] : Roads2[b.Lanes-2][l];
    // Krótki komunikat na dole ekranu.
    void Notice()
    {
        if(Time.unscaledTime>=noteUntil) return;
        float w=Skin.Width(note,17)+36;
        var p=Skin.At((W-w)/2,H-58,w,38);
        Skin.Pill(p,18);
        Skin.Text(p,note,17,Color.Lerp(noteColor,Color.white,.25f));
    }
}
