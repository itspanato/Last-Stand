using UnityEngine;

// Ekrany kampanii: wybór rasy, plansza świata, ulepszenia, talenty, scenka i wynik misji.
public sealed partial class BattleHud
{
    static readonly Color Night=new Color32(34,24,20,255);
    Tour T => game.Tour;
    static string Minutes(float seconds) => Clock(Mathf.Ceil(seconds));
    public static Rect TourKey => Skin.At(Mathf.Max(24,Skin.W*.06f)+346,198,250,78);

    void TourButton()
    {
        if(Skin.Key(TourKey,Skin.Blue,out var face,20)) { game.OpenTour(); return; }
        Skin.Icon(Skin.In(face,6,6,60,60),"Klepsydra");
        Skin.Bold(Skin.In(face,68,6,172,36),"Kampania",27,Skin.White);
        Skin.Text(Skin.In(face,68,43,172,22),"Pokonaj złoczyńcę na czas",13,Skin.White);
    }

    void TourScreen()
    {
        Skin.Zone(new Rect(0,0,Screen.width,Screen.height));
        switch(T.page)
        {
            case Tour.Page.Races: TourRaces(); break;
            case Tour.Page.Map: TourMap(); break;
            case Tour.Page.Upgrades: TourUpgrades(); break;
            case Tour.Page.Talents: TourTalents(); break;
        }
    }
    void Backdrop(float dim)
    {
        Skin.Fill(new Rect(0,0,Screen.width,Screen.height),Night);
        WorldPicture();
        if(dim>0) Skin.Fill(new Rect(0,0,Screen.width,Screen.height),new Color(.09f,.05f,.03f,dim));
    }
    bool BackKey(string title) => Skin.Button(Skin.At(10,8,118,46),title,Skin.Sand,17);

    // ── Wybór rasy ──────────────────────────────────────────────────────
    public static Rect TourRace(int i)
    {
        float w=(Skin.W-48-(PerSheet-1)*10)/PerSheet;
        return Skin.At(24+i%PerSheet*(w+10),84,w,Skin.H-108);
    }
    void TourRaces()
    {
        Backdrop(.6f);
        if(BackKey("Menu")) { game.CloseTour(); return; }
        Skin.Bold(Skin.At(140,6,W-280,38),"Kampania",32,Skin.Gold);
        Skin.Bold(Skin.At(140,46,W-280,24),"Każda rasa ma własną drogę, zegar i ulepszenia",15,Skin.White);
        SheetTurner(Skin.At(W-130,8,120,46));
        for(int i=0;i<Races.Count;i++)
        {
            if(!OnSheet(i)) continue;
            var race=(Race)i;
            var s=T.book.Of(race);
            var r=TourRace(i);
            float w=r.width/Skin.U, h=r.height/Skin.U;
            bool hit=Skin.Tap(r,out bool down);
            if(down && s.unlocked) r=Skin.Grow(r,-3);
            Skin.Sheet(r);
            var folk=Folk.Of(race);
            float big=Mathf.Min(w-24,h*.4f);
            Skin.Card(Skin.In(r,10,10,w-20,big+10),s.unlocked?new Color32(190,218,250,255):Skin.Grey,12);
            Skin.Icon(Skin.In(r,(w-big)/2,14,big,big),folk.Castle(s.unlocked?Mathf.Min(3,s.done.Count/3):1)+"-0",1,!s.unlocked);
            float y=big+24;
            Skin.Text(Skin.In(r,8,y,w-16,26),folk.name,19,Skin.Ink);
            y+=30;
            if(!s.unlocked)
            {
                Skin.Icon(Skin.In(r,w/2-20,y,40,40),"Klodka");
                Skin.Text(Skin.In(r,12,y+42,w-24,60),Campaign.Condition(race),14.5f,Soft,TextAnchor.UpperCenter,true);
                if(hit) Say(Campaign.Condition(race),Skin.Gold);
                continue;
            }
            Skin.Text(Skin.In(r,10,y,w-20,20),$"Misje {s.done.Count} z {Campaign.Path(race).Length}",15,Skin.Ink);
            Skin.Bar(Skin.In(r,16,y+23,w-32,11),s.done.Count/(float)Campaign.Path(race).Length,Skin.Green);
            Skin.Text(Skin.In(r,10,y+39,w-20,20),s.Late?$"Po terminie, wróg +{s.Growth}%":"Zostało "+Minutes(s.Left),13.5f,s.Late?new Color32(190,50,36,255):Soft);
            Skin.Text(Skin.In(r,10,y+59,w-20,20),s.prestige==0?"Pierwsze podejście":"Odrodzenia: "+s.prestige,13.5f,Soft);
            if(s.wins>0) Skin.Icon(Skin.In(r,w-38,8,34,34),"Korona");
            if(hit) { noteUntil=0; T.Enter(race); return; }
        }
        Notice();
    }

    // ── Plansza świata ──────────────────────────────────────────────────
    // Obrazek ma proporcje 2:1 i zakrywa cały ekran, więc punkty liczą się od jego krawędzi, nie od ekranu.
    static Rect World
    {
        get
        {
            float w=Mathf.Max(Screen.width,Screen.height*2f), h=w/2;
            return new Rect((Screen.width-w)/2,(Screen.height-h)/2,w,h);
        }
    }
    static Texture2D world;
    static void WorldPicture()
    {
        if(!world) world=Tour.Picture("Mapa-Swiata");
        if(world && Event.current.type==EventType.Repaint) GUI.DrawTexture(World,world,ScaleMode.StretchToFill,false);
    }
    static Vector2 Spot(Campaign.Mission m) { var r=World; return new Vector2(r.x+m.x*r.width,r.y+m.y*r.height); }
    static Rect Round(Vector2 c,float r) => new Rect(c.x-r*Skin.U,c.y-r*Skin.U,2*r*Skin.U,2*r*Skin.U);
    public static Rect TourSpot(Campaign.Mission m) => Round(Spot(m),27);
    static Rect CardBox => Skin.At(Skin.W-330,62,320,Skin.H-72);
    public static Rect TourPlay => Skin.In(CardBox,16,Skin.H-72-74,CardBox.width/Skin.U-32,60);
    public static Rect TourTab(int i) => Skin.At(10+i*160,Skin.H-66,152,56);
    public static Rect TourClose => Skin.In(CardBox,268,8,44,42);

    void TourMap()
    {
        Backdrop(0);
        var s=T.Save;
        var path=T.Path;
        int next=Campaign.Next(T.race,s);
        Skin.Cover=T.card>=0 ? CardBox : default;
        // Kropkowana ścieżka między misjami. Przebyta część jest jaśniejsza.
        for(int i=1;i<path.Length;i++)
        {
            Vector2 a=Spot(path[i-1]), b2=Spot(path[i]), way=b2-a;
            var bow=new Vector2(-way.y,way.x)*(i%2==0?.12f:-.12f);
            int n=Mathf.Max(3,Mathf.RoundToInt(way.magnitude/(17*Skin.U)));
            for(int k=1;k<n;k++)
            {
                float t=k/(float)n;
                var p=a+way*t+bow*(4*t*(1-t));
                Skin.Fill(Round(p,5.4f),Skin.Ink,20);
                Skin.Fill(Round(p,3.8f),s.Done(path[i-1])?Skin.Gold:Skin.Grey,20);
            }
        }
        for(int i=0;i<path.Length;i++)
        {
            var m=path[i];
            bool done=s.Done(m), open=Campaign.IsOpen(T.race,s,i);
            float r=m.villain?31:25;
            var c=Spot(m);
            if(i==next && open && !done) Skin.Fill(Round(c,r+4+4*Mathf.Sin(Time.unscaledTime*4)),new Color(1,.9f,.4f,.5f),60);
            bool hit=Skin.Tap(TourSpot(m),out bool down);
            if(down) r-=2;
            Skin.Fill(Round(c+new Vector2(0,4*Skin.U),r),new Color(0,0,0,.35f),60);
            Skin.Fill(Round(c,r),Skin.Ink,60);
            Skin.Fill(Round(c,r-3),T.card==i?Skin.White:done?Skin.Gold:open?m.villain?Skin.Red:Skin.Green:Skin.Grey,60);
            if(m.villain) Skin.Icon(Round(c,r-6),"Czaszka",open?1:.6f);
            else if(!open) Skin.Icon(Round(c,r-9),"Klodka");
            else Skin.Bold(Round(c,r),(i+1).ToString(),22,Skin.White);
            if(done) Skin.Icon(Round(c+new Vector2(r*.75f,-r*.75f)*Skin.U,11),"Gwiazda");
            Skin.Bold(new Rect(c.x-70*Skin.U,c.y+(r+1)*Skin.U,140*Skin.U,20*Skin.U),m.name,13.5f,Skin.White);
            if(hit) T.card=T.card==i?-1:i;
        }

        if(BackKey("Rasy")) { T.Show(Tour.Page.Races); return; }
        var name=Skin.At(136,8,206,46);
        Skin.Pill(name,14);
        Skin.Icon(Skin.In(name,3,2,42,42),Folk.Of(T.race).heroFace+"-0");
        Skin.Text(Skin.In(name,48,2,152,24),Folk.Of(T.race).name,16,Skin.White,TextAnchor.MiddleLeft);
        Skin.Text(Skin.In(name,48,24,152,18),s.prestige==0?"Pierwsze podejście":"Odrodzenia: "+s.prestige,12,Skin.Sand,TextAnchor.MiddleLeft);
        Purse(Skin.At(350,8,112,46),s.gold);
        TourClock(Skin.At(470,8,Mathf.Min(372,W-480),46),s);
        if(Skin.Key(TourTab(0),Skin.Gold,out var face,14)) { T.Show(Tour.Page.Upgrades); return; }
        Skin.Icon(Skin.In(face,6,4,44,44),"Mlot");
        Skin.Text(Skin.In(face,50,0,98,50),"Ulepszenia",15.5f,Skin.Ink);
        for(int i=0;i<Campaign.Upgrades.Length;i++) if(Campaign.Cost(s,i)>0 && Campaign.Cost(s,i)<=s.gold) { Badge(face,148); break; }
        if(Skin.Key(TourTab(1),s.CanPrestige?Skin.Green:Skin.Sand,out face,14)) { T.Show(Tour.Page.Talents); return; }
        Skin.Icon(Skin.In(face,6,4,44,44),"Gwiazda");
        Skin.Text(Skin.In(face,50,0,98,50),s.CanPrestige?"Odrodzenie":"Talenty",15.5f,s.CanPrestige?Skin.White:Skin.Ink);
        if(s.points>0) Badge(face,148);
        Skin.Cover=default;
        if(T.card>=0) MissionCard(s,path[T.card]);
        else Notice();
    }
    void Purse(Rect r,int gold)
    {
        Skin.Pill(r,14);
        Skin.Icon(Skin.In(r,3,3,40,40),"Zloto");
        Skin.Text(Skin.In(r,44,0,62,46),gold.ToString(),20,Skin.Gold,TextAnchor.MiddleLeft);
    }
    void TourClock(Rect r,Campaign.Save s)
    {
        float w=r.width/Skin.U;
        Skin.Pill(r,14);
        Skin.Icon(Skin.In(r,3,3,40,40),"Klepsydra");
        Skin.Text(Skin.In(r,48,3,w-58,23),s.Late?$"Po terminie! Wrogowie silniejsi o {s.Growth}%":"Do rytuału złoczyńcy: "+Minutes(s.Left),15,s.Late?new Color32(255,140,120,255):Skin.White,TextAnchor.MiddleLeft);
        Skin.Bar(Skin.In(r,48,28,w-60,11),s.Late?1:s.Left/s.Limit,s.Late?Skin.Red:s.Left<300?Skin.Gold:Skin.Green);
    }

    void MissionCard(Campaign.Save s,Campaign.Mission m)
    {
        var r=CardBox;
        float h=r.height/Skin.U;
        Skin.Sheet(r,18);
        bool done=s.Done(m), open=Campaign.IsOpen(T.race,s,T.card);
        var foe=Folk.Of(Campaign.Foe(T.race,T.card));
        Skin.Text(Skin.In(r,16,10,248,34),m.name,23,Skin.Ink,TextAnchor.MiddleLeft);
        if(Skin.Key(TourClose,Skin.Red,out var x)) { T.card=-1; return; }
        Skin.Text(x,"×",28,Skin.White);
        var picture=Tour.Picture("Podglad-"+m.id);
        var box=Skin.In(r,16,52,288,Mathf.Min(144,h-262));
        Skin.Fill(Skin.Grow(box,2.5f),Skin.Ink,13);
        if(picture && Event.current.type==EventType.Repaint) GUI.DrawTexture(box,picture,ScaleMode.ScaleAndCrop,false,0,Color.white,0,11*Skin.U);
        float y=52+box.height/Skin.U+6;
        Skin.Text(Skin.In(r,16,y,288,22),m.about,14,Soft);
        y+=26;
        Skin.Icon(Skin.In(r,16,y,42,42),foe.heroFace+"-1");
        Skin.Text(Skin.In(r,62,y,120,22),foe.name,14.5f,Skin.Ink,TextAnchor.MiddleLeft);
        Skin.Text(Skin.In(r,62,y+20,120,20),"Drogi: "+m.roads,13,Soft,TextAnchor.MiddleLeft);
        Skin.Icon(Skin.In(r,192,y+2,38,38),"Zloto");
        Skin.Text(Skin.In(r,232,y,72,24),"+"+Campaign.Payout(s,m,true),18,Skin.Ink,TextAnchor.MiddleLeft);
        Skin.Text(Skin.In(r,232,y+22,76,18),done?"za powtórkę":"za wygraną",11.5f,Soft,TextAnchor.MiddleLeft);
        y+=46;
        int harder=s.Growth+Campaign.GrowthPerPrestige*s.prestige;
        Skin.Text(Skin.In(r,16,y,288,20),"Rywale: "+LevelNames[(int)game.Level].ToLower()+(harder>0?$"  ·  siła +{harder}%":""),13,harder>0?new Color32(190,50,36,255):Soft);
        if(!open) { Skin.Button(TourPlay,s.Over?"Czas się odrodzić":"Najpierw wygraj poprzednią",Skin.Grey,17,false); return; }
        bool scene=Tour.SceneOf(m)!=null && s.seen.Contains(m.id);
        var play=TourPlay;
        if(scene)
        {
            var again=new Rect(play.xMax-92*Skin.U,play.y,92*Skin.U,play.height);
            play.width-=98*Skin.U;
            if(Skin.Button(again,"Scenka",Skin.Sand,15)) { game.Embark(T.card,true); return; }
        }
        if(Skin.Button(play,done?"Powtórz":"Do boju!",Skin.Green,23)) game.Embark(T.card,false);
    }

    // ── Ulepszenia ──────────────────────────────────────────────────────
    public static Rect TourUpgrade(int i) => Skin.At((Skin.W-820)/2+i%2*415,76+i/2*((Skin.H-90)/3),405,(Skin.H-90)/3-10);
    void TourUpgrades()
    {
        Backdrop(.6f);
        var s=T.Save;
        if(BackKey("Mapa")) { T.Show(Tour.Page.Map); return; }
        Skin.Bold(Skin.At(140,8,W-280,34),"Ulepszenia: "+Folk.Of(T.race).name,26,Skin.Gold);
        Skin.Bold(Skin.At(140,42,W-280,22),Campaign.KeepUpgrades?"Działają tylko w kampanii tej rasy i zostają po odrodzeniu":"Działają tylko w kampanii tej rasy",14,Skin.White);
        Purse(Skin.At(W-122,8,112,46),s.gold);
        for(int i=0;i<Campaign.Upgrades.Length;i++)
        {
            var u=Campaign.Upgrades[i];
            var r=TourUpgrade(i);
            float h=r.height/Skin.U;
            int level=s.Level(u.id), cost=Campaign.Cost(s,i);
            bool ready=cost>0 && s.gold>=cost, hit=Skin.Tap(r,out bool down);
            if(down) r=Skin.Grow(r,-2);
            Skin.Sheet(r,14);
            Skin.Icon(Skin.In(r,12,(h-70)/2,70,70),u.icon);
            Skin.Text(Skin.In(r,92,h/2-44,180,28),u.name,20,Skin.Ink,TextAnchor.MiddleLeft);
            Skin.Text(Skin.In(r,92,h/2-16,190,22),u.effect,13.5f,Soft,TextAnchor.MiddleLeft);
            for(int k=0;k<u.costs.Length;k++)
            {
                var p=Skin.In(r,92+k*30,h/2+14,26,13);
                Skin.Fill(p,Skin.Ink,6); Skin.Fill(Skin.Grow(p,-1.6f),k<level?Skin.Green:new Color32(196,166,126,255),6);
            }
            var tag=Skin.In(r,294,h/2-24,96,48);
            Skin.Fill(tag,Skin.Ink,12); Skin.Fill(Skin.Grow(tag,-1.8f),ready?Skin.Green:Skin.Grey,10);
            if(cost==0) Skin.Text(tag,"Pełne",17,Skin.Ink); else Price(tag,cost,19,true);
            if(!hit || cost==0) continue;
            if(Campaign.Buy(s,i)) { T.Store(); Say(u.name+" "+Levels[level],Skin.Mint); }
            else Say($"Brakuje {cost-s.gold} złota",Skin.Gold);
        }
        Notice();
    }

    // ── Talenty i odrodzenie ────────────────────────────────────────────
    public static Rect TourTalent(int branch,int step) => Skin.At(16+step*176,116+branch*((Skin.H-126)/3),168,(Skin.H-126)/3-10);
    static Rect RebirthBox => Skin.At(Skin.W-292,76,280,Skin.H-88);
    public static Rect TourRebirth => Skin.In(RebirthBox,16,Skin.H-88-76,248,60);
    void TourTalents()
    {
        Backdrop(.6f);
        var s=T.Save;
        if(BackKey("Mapa")) { T.Show(Tour.Page.Map); return; }
        Skin.Bold(Skin.At(140,8,W-280,34),"Talenty: "+Folk.Of(T.race).name,26,Skin.Gold);
        Skin.Bold(Skin.At(140,42,W-280,22),s.points>0?"Punkty do wydania: "+s.points:"Punkty dostajesz za odrodzenie",15,s.points>0?Skin.Mint:Skin.White);
        for(int b0=0;b0<Campaign.Talents.Length;b0++)
        {
            for(int k=0;k<Campaign.Talents[b0].Length;k++)
            {
                var t=Campaign.Talents[b0][k];
                var r=TourTalent(b0,k);
                float h=r.height/Skin.U;
                bool own=s.Has(t.id), ready=Campaign.CanLearn(s,b0,k), hit=Skin.Tap(r,out bool down);
                if(k>0) Skin.Fill(new Rect(r.x-10*Skin.U,r.center.y-3*Skin.U,12*Skin.U,6*Skin.U),own?Skin.Gold:Skin.Ink);
                if(down) r=Skin.Grow(r,-2);
                Skin.Fill(r,Skin.Ink,14);
                Skin.Fill(Skin.Grow(r,-2.4f),own?Skin.Gold:ready?new Color32(186,232,150,255):Skin.Sand,12);
                Skin.Icon(Skin.In(r,6,6,34,34),k==0 || own || s.Has(Campaign.Talents[b0][k-1].id)?Campaign.BranchIcons[b0]:"Klodka");
                Skin.Text(Skin.In(r,42,6,120,34),t.name,15,Skin.Ink,TextAnchor.MiddleLeft,true);
                Skin.Text(Skin.In(r,8,42,152,h-62),t.effect,12.5f,Skin.Ink,TextAnchor.UpperCenter,true);
                Skin.Text(Skin.In(r,8,h-23,152,18),own?"Masz":t.cost==1?"1 punkt":t.cost+" punkty",12,own?Skin.Ink:Soft);
                if(!hit || own) continue;
                if(Campaign.Learn(T.race,s,b0,k)) { T.Store(); Say(t.name,Skin.Mint); }
                else Say(k>0 && !s.Has(Campaign.Talents[b0][k-1].id)?"Najpierw poprzedni talent":"Za mało punktów",Skin.Gold);
            }
        }
        Skin.Bold(Skin.At(16,78,520,30),"Każdy rząd czytaj od lewej: następny talent wymaga poprzedniego",13,Skin.White,TextAnchor.MiddleLeft);
        var box=RebirthBox;
        Skin.Sheet(box,18);
        Skin.Icon(Skin.In(box,110,10,60,60),"Klepsydra");
        Skin.Text(Skin.In(box,14,70,252,32),"Odrodzenie",23,Skin.Ink);
        string kept=Campaign.KeepUpgrades?"Złoto, ulepszenia i talenty zostają.":"Talenty zostają.";
        string body=T.asking ? "Na pewno? Mapa i zegar zaczną się od początku. "+kept
            : s.CanPrestige ? $"Zaczynasz trasę od nowa z pełnym zegarem. {kept}\n\nDostaniesz punktów: {s.Reward}.\nWrogowie będą silniejsi o {Campaign.GrowthPerPrestige}%."
            : $"Możliwe po upływie czasu albo po pokonaniu złoczyńcy. Nikt cię do niego nie zmusza.\n\nTeraz dałoby punktów: {s.Reward}.";
        Skin.Text(Skin.In(box,18,106,244,170),body,14.5f,Soft,TextAnchor.UpperCenter,true);
        if(Skin.Button(TourRebirth,!s.CanPrestige?"Jeszcze nie teraz":T.asking?"Tak, odradzam się":"Odrodź się",T.asking?Skin.Red:Skin.Green,19,s.CanPrestige))
        {
            if(!T.asking) { T.asking=true; return; }
            T.asking=false;
            T.news.AddRange(Campaign.Prestige(T.book,T.race));
            T.Store();
            Say("Nowe podejście! Punkty talentów: "+s.points,Skin.Mint);
        }
        Notice();
    }

    // Nowe rasy i krótkie komunikaty na dole ekranu.
    void Notice()
    {
        if(T.news.Count>0)
        {
            var race=T.news[0];
            Dim(.6f);
            var r=Skin.At(W/2-180,H/2-140,360,280);
            Skin.Sheet(r,20);
            Skin.Icon(Skin.In(r,120,12,120,120),Folk.Of(race).Castle(2)+"-0");
            Skin.Text(Skin.In(r,16,134,328,34),"Nowa rasa!",25,Skin.Ink);
            Skin.Text(Skin.In(r,16,168,328,26),Folk.Of(race).name+" zaczyna własną kampanię",15.5f,Soft);
            if(Skin.Button(Skin.In(r,60,208,240,56),"Świetnie",Skin.Green,20)) T.news.RemoveAt(0);
            return;
        }
        if(Time.unscaledTime>=noteUntil) return;
        float w=Skin.Width(note,17)+36;
        var p=Skin.At((W-w)/2,H-58,w,38);
        Skin.Pill(p,18);
        Skin.Text(p,note,17,Color.Lerp(noteColor,Color.white,.25f));
    }

    // ── W trakcie misji ─────────────────────────────────────────────────
    void MissionChip()
    {
        var s=T.Save;
        var r=Skin.At(8,60,164,40);
        Skin.Pill(r,12); Skin.Zone(r);
        Skin.Icon(Skin.In(r,3,2,36,36),"Klepsydra");
        Skin.Text(Skin.In(r,42,2,116,21),s.Late?$"Wróg +{s.Growth}%":Minutes(s.Left),17,s.Late?new Color32(255,140,120,255):s.Left<300?Skin.Gold:Skin.White,TextAnchor.MiddleLeft);
        Skin.Text(Skin.In(r,42,21,116,16),s.Late?"po terminie":"do rytuału",11.5f,Skin.Sand,TextAnchor.MiddleLeft);
    }
    // Pasek złoczyńcy: odliczanie po upadku zamku, potem jego życie.
    bool VillainBar()
    {
        if(!b.VillainLeft || b.VillainWait<0 || b.Ended) return false;
        float mid=page!=Page.None ? (W-376)/2+60 : W/2;
        var v=b.villain;
        if(v==null) { Toast(mid,$"Zamek padł! Złoczyńca wychodzi z ruin za {b.VillainWait} s",Skin.Red); return true; }
        var r=Skin.At(mid-160,60+Drop,320,46);
        Skin.Pill(r,14); Skin.Zone(r);
        Skin.Icon(Skin.In(r,4,3,40,40),"Czaszka");
        Skin.Text(Skin.In(r,48,3,262,20),"Złoczyńca",15,Skin.White);
        Skin.Bar(Skin.In(r,48,25,260,13),v.hp/(float)v.stats.maxHp,Skin.Red);
        return true;
    }
    static readonly string[][] Roads2={ new[]{ "Górna","Dolna" }, new[]{ "Górna","Środkowa","Dolna" }, new[]{ "Górna","Druga","Trzecia","Dolna" } };
    string LaneName(int l) => b.arena==null ? Fronts[b.OnScreen(0,l)] : Roads2[b.Lanes-2][l];

    public static Rect TourEnd(int i) => Skin.At(Skin.W/2-190+i*194,Skin.H/2+84,186,58);
    void TourResults()
    {
        Dim(.5f);
        var res=T.result;
        var s=T.Save;
        var r=Skin.At(W/2-210,H/2-190,420,346);
        Skin.Sheet(r,20);
        bool end=res.won && T.mission.villain;
        Skin.Icon(Skin.In(r,170,10,80,76),res.won?"Korona":"Czaszka");
        Skin.Text(Skin.In(r,14,88,392,38),end?"Złoczyńca pokonany!":res.won?"Zwycięstwo!":"Porażka",30,res.won?new Color32(196,112,16,255):Skin.Red);
        Skin.Text(Skin.In(r,14,128,392,22),T.mission.name+"  ·  czas "+Clock(b.elapsed)+"  ·  straty "+b.playerLosses,14,Soft);
        var purse=Skin.In(r,120,156,180,50);
        Skin.Card(purse,Skin.Sand,14);
        Skin.Icon(Skin.In(purse,14,3,44,44),"Zloto");
        Skin.Text(Skin.In(purse,60,0,110,50),"+"+res.gold,27,Skin.Ink,TextAnchor.MiddleLeft);
        string tale=end ? "Możesz się odrodzić i zacząć trasę od nowa z talentami" : s.Late ? $"Po terminie: wrogowie silniejsi o {s.Growth}%" : "Zostało czasu: "+Minutes(s.Left);
        Skin.Text(Skin.In(r,14,212,392,22),tale,14.5f,Skin.Ink);
        if(!res.won) Skin.Text(Skin.In(r,14,232,392,22),"Kup ulepszenia za zdobyte złoto i spróbuj ponownie",13,Soft);
        if(Skin.Button(TourEnd(0),"Mapa świata",Skin.Green,19)) { game.Leave(); return; }
        if(Skin.Button(TourEnd(1),"Jeszcze raz",Skin.Sand,18)) game.Restart();
    }

    // ── Scenka ──────────────────────────────────────────────────────────
    public static Rect SceneSkip => Skin.At(Skin.W-122,8,112,40);
    void ScenePanel()
    {
        var play=game.Scene;
        var full=new Rect(0,0,Screen.width,Screen.height);
        Skin.Zone(full);
        float bar=Screen.height*.1f;
        Skin.Fill(new Rect(0,0,Screen.width,bar),Color.black); Skin.Fill(new Rect(0,Screen.height-bar,Screen.width,bar),Color.black);
        if(Skin.Button(SceneSkip,"Pomiń",Skin.Sand,16)) { play.Skip(); return; }
        if(Skin.Tap(full,out _)) { play.Tap(); return; }
        var now=play.Now;
        if(now==null || now.leaves) return;
        var a=play.scene.actors[now.actor];
        bool left=a.x<0;
        float w=Mathf.Min(620,W-40);
        var r=Skin.At((W-w)/2,H-148,w,112);
        Skin.Sheet(r,18);
        string face=Battlefield.Role(a.model,b);
        Skin.Icon(Skin.In(r,left?8:w-108,4,100,100),face+"-"+(a.side==0?0:a.side==1?1:4));
        float x=left?116:18;
        Skin.Text(Skin.In(r,x,8,w-134,26),a.name,18,a.side==1?Skin.Red:new Color32(40,96,176,255),left?TextAnchor.MiddleLeft:TextAnchor.MiddleRight);
        Skin.Text(Skin.In(r,x,36,w-134,66),now.text.Substring(0,play.Letters),18,Skin.Ink,TextAnchor.UpperLeft,true);
    }
}
