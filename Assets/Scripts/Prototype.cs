using UnityEngine;

// Pętla gry: kamera, dotyk i tempo symulacji. Zasady są w Battle, obraz w Battlefield, a ekran w BattleHud.
public sealed class Prototype : MonoBehaviour, IGame
{
    const float Tick=1f/30f, Near=13;
    Battle sim, demo;
    Battlefield field, duel, board, land;
    string landId;
    // Mapa i narożnik ostatniego meczu czterech stron. Co mecz gracz zaczyna gdzie indziej.
    const string LandKey="game.land";
    public Land Land { get; private set; }
    int turn;
    public int? Corner;
    // Kampania: zapisy, otwarty ekran i trwająca misja.
    public Tour Tour { get; private set; }
    // Chwała i odblokowane rasy.
    public Treasury Treasury { get; private set; }
    // Wyniki wszystkich meczów Last Stand.
    public Chronicle Chronicle { get; private set; }
    public Scene.Player Scene { get; private set; }
    // Samouczek. Welcome znika, gdy gracz raz go zacznie, skończy albo pominie.
    const string LessonKey="game.lesson";
    public bool Welcome { get; set; }
    public bool Teaching { get; private set; }
    BattleHud hud;
    Camera cam;
    Vector3 focus, target, last;
    float zoom=Near, goal=Near;
    bool gliding, menu=true, confirmExit, wasPaused, dragging, blocked, tap;
    Vector2 start;
    float speed=1, accumulator;
    bool paused;
    int previousTouches, matches;
    const string RaceKey="game.race";
    public Race Race { get; private set; }
    const string LevelKey="game.level";
    // Poziom rywali wybiera gracz w menu. Nowy gracz zaczyna od średniego.
    public Level Level { get; private set; }
    public void Set(Level level)
    {
        Level=level;
        PlayerPrefs.SetInt(LevelKey,(int)level);
        PlayerPrefs.Save();
    }

    public Battle Sim => sim;
    // Dla dźwięku: menu główne i okno pauzy.
    public bool InMenu => menu;
    public bool InPause => confirmExit;
    public BattleHud Hud => hud;
    public Battlefield Field => field;
    public Camera View => cam;
    public bool Paused { get => paused; set => paused=value; }
    public float Speed { get => speed; set => speed=value; }
    public bool Wide => goal>Near*1.35f;

    void Awake()
    {
        Application.targetFrameRate=60;
        Input.simulateMouseWithTouches=true;
        cam=GetComponent<Camera>();
        cam.orthographic=true;
        cam.nearClipPlane=.3f;
        cam.farClipPlane=160;
        cam.clearFlags=CameraClearFlags.SolidColor;
        cam.backgroundColor=new Color(.53f,.75f,.24f);
        transform.rotation=Quaternion.Euler(58,0,0);
        Race=(Race)PlayerPrefs.GetInt(RaceKey,0);
        if(System.Array.IndexOf(Races.All,Race)<0) Race=Race.Humans;
        Level=PlayerPrefs.GetInt(LevelKey,(int)Level.Medium)==(int)Level.Advanced ? Level.Advanced : Level.Medium;
        Land=(Land)Mathf.Clamp(PlayerPrefs.GetInt(LandKey,0),0,(int)Land.Rift);
        turn=Random.Range(0,4);
        Welcome=PlayerPrefs.GetInt(LessonKey,0)==0;
        sim=new Battle(UnitProfile.Read());
        hud=new BattleHud();
        Tour=new Tour();
        Treasury=new Treasury(Tour.book);
        Chronicle=new Chronicle();
        Chronicle.Send();
        // Zapis z wersji sprzed sklepu mógł wskazywać rasę, która jest teraz zablokowana.
        if(!Treasury.Owns(Race)) Race=Race.Humans;
        board=new Battlefield(true);
        field=board;
        StartDemo();
        Debug.Log("Last Stand "+Application.version+" ready, "+SystemInfo.graphicsDeviceType+", srgb blit "+Display.main.requiresSrgbBlitToBackbuffer);
    }

    // Tło menu: prawdziwa bitwa czterech stron.
    void StartDemo()
    {
        // Wszystkie rasy naraz, a gracz ogląda w tle swoją.
        demo=new Battle(sim.stats,null,true,matches%2==0,Sides(matches));
        demo.Choose(0,Races.Pick(Race,Perk.Order));
        for(int i=0;i<30*24;i++) demo.Step(Tick);
        board.Snap();
        gliding=false;
        zoom=goal=16;
        Look(new Vector3(-6,0,2));
    }

    public void Play(Opening? opponent,bool four,Land land=Land.Crossroads)
    {
        // Rywale mają dwa zestawy perków i grają nimi na zmianę.
        Tour.mission=null;
        Tour.open=false;
        if(four)
        {
            Land=land;
            PlayerPrefs.SetInt(LandKey,(int)land);
            PlayerPrefs.Save();
            turn=Corner ?? (turn+Random.Range(1,4))%4;
        }
        Enter(Fresh(opponent,four,matches++),!four ? duel ??= new Battlefield() : land==Land.Crossroads ? board : Ground(land.ToString(),"Mapy/",true),four || opponent.HasValue);
    }
    void Enter(Battle battle,Battlefield view,bool stopped)
    {
        Chronicle.Track(sim,true);
        sim=battle;
        demo=null;
        Treasury.Begin();
        Teaching=false;
        Scene=null;
        field=view;
        field.cast=null;
        field.Snap();
        hud.Dispose();
        hud=new BattleHud();
        Skin.Forget();
        menu=tap=dragging=confirmExit=false;
        previousTouches=0;
        blocked=true;
        paused=stopped;
        speed=1;
        accumulator=0;
        gliding=false;
        zoom=goal=sim.four?18:sim.arena!=null?Far:Mathf.Clamp(20/cam.aspect,8,14);
        Look(sim.four?Vector3.zero:new Vector3(0,0,1));
    }

    // ── Samouczek ───────────────────────────────────────────────────────
    public void Learn()
    {
        Tour.mission=null;
        Tour.open=false;
        Enter(Lesson.Start(sim.stats),Ground(Lesson.Ground.id,"Kampania/",false),true);
        Teaching=true;
    }
    public void Decline()
    {
        Welcome=false;
        PlayerPrefs.SetInt(LessonKey,1);
        PlayerPrefs.Save();
    }
    // Koniec lekcji: do menu albo od razu do wyboru mapy.
    public void Graduate(bool play) { Leave(); hud.Lands=play; }

    // ── Kampania ────────────────────────────────────────────────────────
    public void OpenTour() { Tour.open=true; Tour.Show(Tour.Page.Races); }
    public void CloseTour() { Tour.open=false; Treasury.Sync(Tour.book); }
    // Misja: mapa z zasobów, opcjonalna scenka, potem wybór perku i bitwa. replay pokazuje obejrzaną scenkę jeszcze raz.
    public void Embark(int mission,bool replay)
    {
        var m=Tour.Path[mission];
        var save=Tour.Save;
        if(!Campaign.IsOpen(Tour.race,save,mission)) return;
        Ground(m.id,"Kampania/",false);
        Tour.open=false;
        Tour.Begin(m);
        Enter(Campaign.Start(sim.stats,Tour.race,save,m,Level),land,true);
        var scene=Tour.SceneOf(m);
        if(scene==null || !replay && save.seen.Contains(m.id)) return;
        if(!save.seen.Contains(m.id)) { save.seen.Add(m.id); Tour.Store(); }
        Scene=field.cast=new Scene.Player(scene);
        // Bliski kadr, a postaci trochę nad środkiem, żeby dymek ich nie zasłaniał.
        zoom=goal=3.9f;
        Look(new Vector3(Battlefield.StageX,0,Battlefield.RoadZ(sim,Battlefield.StageX)-.4f));
    }
    // Mapy misji i nowe mapy Last Stand wczytują się dopiero przed bitwą. W pamięci jest najwyżej jedna.
    Battlefield Ground(string id,string folder,bool four)
    {
        if(landId==id) return land;
        DropLand();
        land=new Battlefield(four,Resources.Load<GameObject>(folder+"Mapa-"+id).GetComponent<MapLayout>(),Resources.Load<Material>(folder+"Teren-"+id));
        landId=id;
        return land;
    }
    void DropLand()
    {
        if(land==null) return;
        land.Release();
        land=null; landId=null;
        Resources.UnloadUnusedAssets();
    }
    void Act()
    {
        Scene.Step(Mathf.Min(.1f,Time.unscaledDeltaTime));
        if(!Scene.Over) return;
        Scene=field.cast=null;
        zoom=goal=Far;
        Look(new Vector3(0,0,1));
        previousTouches=0; blocked=true;
    }
    // Rywale na mapie czterech stron: trzy różne rasy inne niż gracza. Co mecz jedna z nich ustępuje kolejnej, a miejsca się przesuwają.
    Race[] Sides(int match)
    {
        var rivals=new System.Collections.Generic.List<Race>();
        foreach(var r in Races.All) if(r!=Race) rivals.Add(r);
        var sides=new Race[4];
        sides[0]=Race;
        for(int i=0;i<3;i++) sides[1+(i+match)%3]=rivals[(i+match)%rivals.Count];
        return sides;
    }
    // W pojedynku rywal na zmianę ma inną i tę samą rasę. Swobodne testy zostają przy ludziach.
    Battle Fresh(Opening? opponent,bool four,int match)
    {
        var sides=four ? Sides(match) : new Race[4];
        if(!four && opponent.HasValue)
        {
            var others=System.Array.FindAll(Races.All,r=>r!=Race);
            sides[0]=Race;
            sides[1]=match%2==0 ? others[match/2%others.Length] : Race;
        }
        return new Battle(sim.stats,opponent,four,match%2==0,sides,Level,null,Land,turn,opponent.HasValue || four ? Treasury.HeroOf(Race) : null);
    }
    // Zmiana rasy albo bohatera na ekranie perków: ten sam mecz, inna armia.
    public void Pick(Race race)
    {
        if(menu || !sim.Choosing || Tour.mission!=null || Teaching || !Treasury.Owns(race)) return;
        Race=race;
        PlayerPrefs.SetInt(RaceKey,(int)race);
        PlayerPrefs.Save();
        sim=Fresh(sim.opponent,sim.four,matches-1);
        field.Snap();
    }
    void OnDestroy() { hud?.Dispose(); board?.Release(); duel?.Release(); land?.Release(); }
    void OnApplicationQuit() { if(Tour?.mission!=null) Tour.Store(); }
    public void Restart() { if(Teaching) Learn(); else if(Tour.mission!=null) Embark(Tour.Index,false); else Play(sim.opponent,sim.four,sim.land); }
    public void Leave()
    {
        Chronicle.Track(sim,true);
        // Z misji wraca się na planszę świata.
        if(Tour.mission!=null) Tour.Finish();
        if(Teaching) { Teaching=false; Decline(); }
        Scene=null;
        Treasury.Visit();
        menu=true; confirmExit=false; hud.Dispose(); hud=new BattleHud(); field=board; DropLand(); StartDemo();
    }
    public void Menu()
    {
        if(Scene!=null) { Scene.Skip(); return; }
        if(sim.Choosing || sim.Ended || sim.economies==null) { Leave(); return; }
        wasPaused=paused;
        paused=true;
        confirmExit=true;
        tap=dragging=false;
    }
    public void Resume() { confirmExit=false; paused=wasPaused; }

    void OnApplicationPause(bool suspended)
    {
        if(!suspended || menu) return;
        if(Tour.mission!=null) Tour.Store();
        paused=wasPaused=true;
        tap=dragging=false;
        previousTouches=0;
        accumulator=0;
    }

    // ── Kamera ──────────────────────────────────────────────────────────
    float Slope => Mathf.Sin(58*Mathf.Deg2Rad);
    // Najdalszy widok nigdy nie pokazuje końca świata.
    float Far => !menu && sim.arena!=null ? Mathf.Min(20,44/cam.aspect) : Mathf.Min(sim.four||menu?25:20,(GameArt.Width/2-2)/cam.aspect,(GameArt.Depth/2-2)*Slope);
    void Look(Vector3 p)
    {
        zoom=Mathf.Clamp(zoom,Scene!=null?3:5,Far);
        float x=GameArt.Width/2-zoom*cam.aspect-1, z=GameArt.Depth/2-zoom/Slope-1;
        bool four=sim.four||menu;
        // Mapy misji są obsadzone do 46 metrów od środka.
        if(!four && sim.arena!=null) { x-=18; z-=11; }
        x=Mathf.Clamp(x,0,four?27:20); z=Mathf.Clamp(z,0,four?26:12);
        focus=new Vector3(Mathf.Clamp(p.x,-x,x),0,Mathf.Clamp(p.z,-z,z));
        cam.orthographicSize=zoom;
        var shake=menu ? Vector2.zero : Battlefield.Tremble(sim);
        transform.position=focus-transform.forward*70+transform.right*shake.x+transform.up*shake.y;
    }
    // Płynny przelot. Dotknięcie mapy od razu oddaje kamerę graczowi.
    void Fly(float x,float z,float size)
    {
        target=new Vector3(x,0,z);
        goal=Mathf.Min(size,Far);
        gliding=true;
    }
#if LASTSTAND_SHOTS
    public void Frame(float x,float z,float size) => Fly(x,z,size);
#endif
    public void Base()
    {
        if(sim.four) Fly(sim.HomeX(0)*.74f,sim.HomeZ(0)*.74f,Near);
        else if(sim.arena!=null) Fly(-Roads.Home+6,0,Near);
        else Fly(-8,1,10);
    }
    public void Rival(int t)
    {
        // Szuflada zasłania prawą stronę, więc cel ląduje na lewo od środka.
        if(sim.four) Fly(sim.HomeX(t)*.9f+5,sim.HomeZ(t)*.88f,Near); else if(sim.arena!=null) Fly(Roads.Home,0,Near); else Fly(12,1,10);
    }
    public void Front(int l)
    {
        if(sim.four) Fly((sim.HomeX(0)+sim.GateAtX(0,l))*.5f+5,(sim.HomeZ(0)+sim.GateAtZ(0,l))*.5f+1,11); else if(sim.arena!=null) Fly(sim.GateAtX(0,l)+5,sim.GateAtZ(0,l)*.8f,11); else Fly(-6,1,10);
    }
    public void CampAt(int i) => Fly(sim.camps[i].TentX*.96f+5,sim.camps[i].TentZ*.96f,11);
    public void HeroView(bool twin=false) { var f=sim.heroes[twin?4:0]?.Body; if(f!=null) Fly(f.x,f.z,9); }
    public void Jump(Vector2 p) => Fly(p.x,p.y,Mathf.Min(goal,Near));
    public void Overview() { if(Wide) Base(); else Fly(0,sim.arena!=null?1:-2,25); }

    Vector3 Ground(Vector2 pos)
    {
        var ray=cam.ScreenPointToRay(pos);
        return ray.origin-ray.direction*(ray.origin.y/ray.direction.y);
    }
    void Zoom(float ratio,Vector2 point)
    {
        gliding=false;
        var before=Ground(point);
        zoom=goal=Mathf.Clamp(zoom*ratio,5,Far);
        cam.orthographicSize=zoom;
        Look(focus+before-Ground(point));
    }
    void Drag(Vector2 from,Vector2 to)
    {
        gliding=false; goal=zoom;
        Look(focus+Ground(from)-Ground(to));
    }

    // ── Dotyk mapy ──────────────────────────────────────────────────────
    bool Near2(Vector3 world,Vector2 p,ref float best)
    {
        float d=Vector2.Distance(cam.WorldToScreenPoint(world),p);
        if(d>=best) return false;
        best=d;
        return true;
    }
    void Pick(Vector2 p)
    {
        // Najpierw żołnierz dokładnie pod palcem, potem budynek, na końcu żołnierz w pobliżu.
        if(hud.Sending && hud.SendAlong(Ground(p))) return;
        if(hud.Aiming && hud.AimAt(Ground(p))) return;
        float reach=Screen.height*.05f;
        Fighter nearest=null;
        foreach(var f in sim.units)
        {
            // Prastary jest wielki, więc łatwiej w niego trafić palcem.
            float wide=f.rooted?reach*2:reach;
            if(!Near2(new Vector3(f.x,f.rooted?1.9f:f.stats.flying?1.9f:.6f,f.z),p,ref wide)) continue;
            nearest=f; reach=f.rooted?wide/2:wide;
        }
        if(sim.economies!=null && !(nearest!=null && reach<Screen.height*.02f))
        {
            float size=Mathf.Max(Screen.height*.05f,Screen.height/zoom*1.05f);
            int pick=-1;
            for(int l=0;l<sim.Lanes;l++)
                if(Near2(sim.Open?new Vector3(sim.GateAtX(0,l),.8f,sim.GateAtZ(0,l)):Battlefield.BarracksCenter,p,ref size)) pick=l;
            for(int t=0;t<sim.Sides;t++)
                if(sim.hp[t]>0 && Near2(new Vector3(sim.HomeX(t),1.6f,sim.HomeZ(t)),p,ref size)) pick=10+t;
            if(sim.four) for(int i=0;i<4;i++)
                if(Near2(new Vector3(sim.camps[i].TentX,.8f,sim.camps[i].TentZ),p,ref size)) pick=20;
            if(sim.forges[0]!=null && sim.hp[0]>0) for(int i=0;i<sim.Shops(0);i++)
                if(Near2(new Vector3(sim.IdolX(0,i),1.1f,sim.IdolZ(0,i)),p,ref size)) pick=30+i;
            if(pick>=0)
            {
                sim.selected=null;
                if(pick<10) { sim.lane=pick; hud.OpenGate(); }
                else if(pick==10) hud.OpenCastle();
                else if(pick>=30) hud.OpenForge(pick-30);
                else if(pick<20) hud.OpenRival(pick-10);
                else hud.OpenCamps();
                return;
            }
        }
        hud.Close();
        sim.selected=nearest;
    }

    void CameraControls()
    {
        int n=Input.touchCount;
        if(n>0)
        {
            var a=Input.GetTouch(0);
            if(previousTouches==0)
            {
                blocked=hud.Blocks(a.position);
                start=a.position;
                tap=!blocked && !hud.Expanded;
            }
            if((start-a.position).magnitude>Screen.height*.02f) tap=false;
            if(n>=2)
            {
                var c=Input.GetTouch(1);
                tap=false;
                if(c.phase==TouchPhase.Began) blocked|=hud.Blocks(c.position);
                var delta=a.position-c.position;
                if(!blocked && previousTouches==2 && delta.magnitude>12)
                    Zoom((delta-a.deltaPosition+c.deltaPosition).magnitude/delta.magnitude,(a.position+c.position)*.5f);
            }
            else if(tap && a.phase==TouchPhase.Ended) Pick(a.position);
            else if(!blocked && !tap && previousTouches==1 && a.phase==TouchPhase.Moved) Drag(a.position-a.deltaPosition,a.position);
        }
        else if(!Application.isMobilePlatform)
        {
            var mouse=Input.mousePosition;
            if(Input.GetMouseButtonDown(0)) { dragging=!hud.Blocks(mouse); last=mouse; start=mouse; tap=dragging && !hud.Expanded; }
            if(Vector2.Distance(start,mouse)>Screen.height*.02f) tap=false;
            if(tap && Input.GetMouseButtonUp(0)) Pick(mouse);
            if(dragging && Input.GetMouseButton(0)) { if(mouse!=last) Drag(last,mouse); }
            else dragging=false;
            last=mouse;
            if(Input.mouseScrollDelta.y!=0 && !hud.Blocks(mouse)) Zoom(Mathf.Pow(.88f,Input.mouseScrollDelta.y),mouse);
        }
        previousTouches=n;
    }

    void Update()
    {
        if(menu)
        {
            // Plansza kampanii zakrywa cały ekran, więc bitwa w tle odpoczywa.
            if(Tour.open)
            {
                if(Input.GetKeyDown(KeyCode.Escape)) { if(Tour.page==Tour.Page.Races) CloseTour(); else Tour.Show(Tour.page==Tour.Page.Map?Tour.Page.Races:Tour.Page.Map); }
                return;
            }
            if(Input.GetKeyDown(KeyCode.Escape)) { if(hud.Shop) hud.CloseShop(); else hud.Lands=hud.Ledger=false; }
            Run(demo,1);
            if(demo.Ended || demo.elapsed>420) StartDemo();
            float t=Time.unscaledTime*.05f;
            Look(new Vector3(-7+7*Mathf.Sin(t),0,2+7*Mathf.Sin(t*1.7f)));
            field.Sync(demo,accumulator/Tick);
            return;
        }
        if(Input.GetKeyDown(KeyCode.Escape)) { if(hud.Shop) hud.CloseShop(); else if(confirmExit) Resume(); else { Menu(); if(menu) return; } }
        if(Scene!=null) { Act(); Look(focus); field.Sync(sim); return; }
        if(!sim.Choosing && !confirmExit) CameraControls();
        if(gliding)
        {
            float k=1-Mathf.Exp(-9*Mathf.Min(.05f,Time.unscaledDeltaTime));
            zoom=Mathf.Lerp(zoom,goal,k);
            Look(Vector3.Lerp(focus,target,k));
            if(Mathf.Abs(zoom-goal)<.02f && (focus-target).sqrMagnitude<.001f) gliding=false;
        }
        else Look(focus);
        if(!paused && !confirmExit && !sim.Ended) Run(sim,speed);
        Tour.Track(sim);
        Treasury.Track(sim);
        Chronicle.Track(sim);
        field.Sync(sim,accumulator/Tick);
    }
    void Run(Battle battle,float rate)
    {
        accumulator+=Mathf.Min(.12f,Time.unscaledDeltaTime)*rate;
        while(accumulator>=Tick) { battle.Step(Tick); accumulator-=Tick; }
    }

    void OnGUI()
    {
        if(menu) hud.Menu(this);
        else if(confirmExit) hud.ConfirmExit(this);
        else hud.Draw(this);
    }
}
