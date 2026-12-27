using UnityEngine;

// Własne strony i liczniki nowszych ras: wylęgarnia Roju, łączenie maszyn Sieci, trofea Łowców i dusze Bezcielesnych.
public sealed partial class BattleHud
{
    static readonly string[] GeneNames={ "Kły","Skorupa","Pęd" }, GeneIcons={ "Wrecz","Pancerz","Klepsydra" };
    static readonly string[] TradeNames={ "Lepsze łuki","Ostrza","Płaszcze" }, TradeIcons={ "Dystans","Wrecz","Pancerz" };
    static readonly string[] DreamNames={ "Koszmar","Bestia","Dominacja" }, DreamIcons={ "Sniacy-0","Bestia-0","Marionetkarz-0" };
    static readonly Color Good=new Color32(58,132,44,255);

    // Czy rasa gracza ma własną stronę szuflady.
    bool OwnPage => b.hives[0]!=null || b.welders[0]!=null || b.lodges[0]!=null || b.abysses[0]!=null;
    string OwnTitle => b.hives[0]!=null?"Wylęgarnia":b.welders[0]!=null?"Łączenie":b.lodges[0]!=null?"Trofea":"Dusze";
    public void OpenOwn() { if(OwnPage) Open(Page.Own); }

    // Z otwartą stroną dotknięcie mapy wskazuje miejsce łączenia maszyn albo zwierzynę.
    public bool Aiming => page==Page.Own && !b.Ended && (b.welders[0]!=null || b.lodges[0]!=null);
    public bool AimAt(Vector3 p)
    {
        if(b.welders[0]!=null)
        {
            if(b.Mergers(0,p.x,p.z).Count==0) return false;
            Weld(p.x,p.z);
            return true;
        }
        Fighter prey=null;
        float best=2.2f*2.2f;
        foreach(var f in b.units)
        {
            float d=(f.x-p.x)*(f.x-p.x)+(f.z-p.z)*(f.z-p.z);
            if(d<best && b.CanMark(0,f) && b.Sees(0,f.x,f.z)) { best=d; prey=f; }
        }
        return prey!=null && Mark(prey);
    }
    void Weld(float x,float z)
    {
        int wait=b.MergeWait(0), n=b.Mergers(0,x,z).Count;
        if(b.Merge(0,x,z)) { Say($"Kolos z {n} maszyn!",Skin.Gold); game.Jump(new Vector2(x,z)); }
        else Say(wait>0?$"Spawarka gotowa za {wait} s":"Potrzebne są co najmniej dwie maszyny obok siebie",Skin.Violet);
    }
    bool Mark(Fighter prey)
    {
        if(!b.MarkPrey(0,prey)) return false;
        Say($"Zwierzyna wyznaczona! Masz {Battle.MarkTime} s",Skin.Gold);
        return true;
    }

    // ── Licznik na ekranie ──────────────────────────────────────────────
    void OwnChip(Rect r)
    {
        string icon, title, line;
        float part=-1;
        bool ready;
        if(b.hives[0]!=null)
        {
            var hive=b.hives[0];
            int goal=b.GeneGoal(0);
            ready=b.CanMutate(0);
            icon="Szczekacz-0"; title="Wylęgarnia";
            line=ready?"Wybierz mutację!":goal==0?"Wszystkie mutacje":$"Mutacja: {hive.Kills}/{goal}";
            part=goal==0?1:hive.Kills/(float)goal;
        }
        else if(b.welders[0]!=null)
        {
            int wait=b.MergeWait(0);
            bool any=b.BestMerge(0,-1,out _,out _);
            ready=wait==0 && any;
            icon="Kolos-Sieci-0"; title="Łączenie";
            line=wait>0?$"Spawarka za {wait} s":any?"Można łączyć!":"Brak maszyn obok siebie";
        }
        else if(b.lodges[0]!=null)
        {
            var lodge=b.lodges[0];
            ready=false;
            for(int i=0;i<3;i++) ready|=b.CanTrade(0,(Trade)i);
            icon="Pan-Lowow-0"; title=$"Trofea: {lodge.Points}";
            line=lodge.Mark!=null?$"Zwierzyna: {Mathf.CeilToInt(lodge.MarkLeft)} s":ready?"Można wymienić!":b.KeeperWait(0)>0?$"Strażnik za {b.KeeperWait(0)} s":"Zbieraj i wymieniaj";
        }
        else
        {
            var abyss=b.abysses[0];
            ready=b.CanDream(0,Nightmare.Beast,b.lane) || b.CanDream(0,Nightmare.Dominion,b.lane);
            icon="Prastary-Z-Pustki-0"; title=$"Dusze: {abyss.Souls}";
            line=abyss.Vision>0?$"Wizja: {Mathf.CeilToInt(abyss.Vision)} s":Battle.StageNames[b.Manifest(0)]+(b.heroes[0].Body!=null?$"  ·  wyssanie {b.DrainWait(0)} s":"");
        }
        if(Skin.Tap(r,out bool down)) { if(page==Page.Own) Close(); else OpenOwn(); }
        if(ready) Skin.Fill(Skin.Grow(r,1+2*(.5f+.5f*Mathf.Sin(Time.unscaledTime*4))),new Color(1,.8f,.3f,.4f),14);
        Skin.Fill(r,down?Skin.Wood:Skin.Dark,12); Skin.Frame(r,page==Page.Own || ready?Skin.Gold:Skin.Ink,1.6f,12);
        Skin.Icon(Skin.In(r,3,1,38,38),icon);
        Skin.Text(Skin.In(r,44,2,116,20),title,14.5f,Skin.White,TextAnchor.MiddleLeft);
        Skin.Text(Skin.In(r,44,20,116,17),line,11,ready?Skin.Gold:Skin.Mint,TextAnchor.MiddleLeft);
        if(part>=0) Skin.Bar(Skin.In(r,44,37,116,4),part,Skin.Green);
    }

    void OwnPageBody()
    {
        if(!OwnPage) { Close(); return; }
        LaneTabs(56);
        float y=b.Open?106:60;
        if(b.hives[0]!=null) HivePage(y);
        else if(b.welders[0]!=null) WeldPage(y);
        else if(b.lodges[0]!=null) LodgePage(y);
        else VoidPage(y);
    }

    // ── Rój ─────────────────────────────────────────────────────────────
    void HivePage(float y)
    {
        var e=b.economies[0];
        var hive=b.hives[0];
        for(int k=0;k<=Battle.Griffin;k++)
        {
            bool grown=k<2 || e.Level(b.lane)>=k;
            int surge=hive.surge[k];
            string text=surge>0?$"Drożej o {(Has(Perk.Plenty)?Battle.PlentyStep:Battle.BreedStep)*surge}%, cena spada z czasem":k<2?"Dostępny od razu":"Rusza od razu wybraną drogą";
            if(Offer(y+k*46,44,Face(b,k),Kind(b,k),text,0,0,b.BreedPrice(0,k),null,grown?null:"Koszary "+Levels[k-1]) && !b.Breed(0,k,b.lane))
                Say("Za dużo wojska na tej drodze",Skin.Violet);
        }
        y+=233;
        Skin.Text(D(14,y,344,18),$"Śluz na tej drodze: {b.SlimeReach(0,b.lane):0} z {b.SlimeMost(0):0}. Leczy i przyspiesza rój.",12.5f,Soft,TextAnchor.MiddleLeft);
        int goal=b.GeneGoal(0);
        bool can=b.CanMutate(0);
        Skin.Text(D(14,y+20,344,18),can?"Mutacja gotowa. Wybierz jedną:":goal==0?"Rój ma już wszystkie mutacje":$"Następna mutacja: {hive.Kills} z {goal} zabitych",14,Skin.Ink,TextAnchor.MiddleLeft);
        for(int i=0;i<3;i++)
        {
            var r=D(10+118*i,y+41,114,62);
            bool hit=Skin.Tap(r,out bool down);
            Skin.Card(r,down?Skin.Shade:can?Skin.Green:Skin.Sand,11);
            Skin.Icon(Skin.In(r,4,4,34,34),GeneIcons[i],can?1:.7f);
            Skin.Text(Skin.In(r,40,4,72,20),GeneNames[i],15,can?Skin.White:Skin.Ink,TextAnchor.MiddleLeft);
            Skin.Text(Skin.In(r,40,23,72,16),hive.genes[i]>0?"masz ×"+hive.genes[i]:"",11.5f,can?Skin.White:Good,TextAnchor.MiddleLeft);
            Skin.Text(Skin.In(r,4,41,106,18),i==0?$"+{Battle.GeneAttack}% ataku":i==1?$"+{Battle.GeneHealth}% HP nowych":$"+{Battle.GeneHaste}% tempa",12,can?Skin.White:Soft);
            if(!hit) continue;
            if(b.Mutate(0,(Gene)i)) Say("Mutacja: "+GeneNames[i].ToLower(),Skin.Mint);
            else if(goal>0) Say($"Brakuje zabitych: {goal-hive.Kills}",Skin.Violet);
        }
    }

    // ── Sieć ────────────────────────────────────────────────────────────
    void WeldPage(float y)
    {
        Skin.Text(D(14,y,344,54),$"Do {Battle.MergeLimit} maszyn stojących obok siebie łączy się w jednego Kolosa. To jedyny sposób, żeby je naprawić.",13.5f,Soft,TextAnchor.UpperLeft,true);
        bool any=b.BestMerge(0,b.Open?b.lane:-1,out float x,out float z);
        var group=any?b.Mergers(0,x,z):null;
        for(int i=0;i<Battle.MergeLimit;i++)
        {
            var r=D(10+118*i,y+44,114,92);
            Skin.Card(r,group!=null && i<group.Count?new Color32(255,250,234,255):Skin.Shade,12);
            if(group==null || i>=group.Count) continue;
            var f=group[i];
            Skin.Icon(Skin.In(r,29,2,56,56),Folk.Troops[f.Model]+"-0");
            Skin.Text(Skin.In(r,4,56,106,16),f.stats.label,12.5f,Skin.Ink);
            Skin.Bar(Skin.In(r,10,75,94,10),f.hp/(float)f.stats.maxHp,Skin.Green);
        }
        int wait=b.MergeWait(0);
        bool can=any && wait==0;
        string label=!any?"Brak dwóch maszyn obok siebie":wait>0?$"Spawarka za {wait} s":$"Połącz {group.Count} maszyny";
        if(Skin.Button(D(12,y+144,DW-24,54),label,can?Skin.Green:Skin.Grey,19,can)) Weld(x,z);
        Skin.Text(D(14,y+200,344,20),"Możesz też dotknąć maszyn na mapie.",13.5f,Skin.Ink,TextAnchor.MiddleLeft);
        string[] icons={ "Tlocznik-0","Miotacz-Sieci-0","Oko-0","Blaszak-0","Automat-0" };
        string[] gifts={ "pancerz","daleki strzał, mocny w budynki","szybszy marsz","szerszy cios","szybszy atak" };
        for(int i=0;i<5;i++)
        {
            float at=y+224+i*26;
            Skin.Icon(D(16,at,24,24),icons[i]);
            Skin.Text(D(48,at,310,24),gifts[i],13.5f,Soft,TextAnchor.MiddleLeft);
        }
    }

    // ── Łowcy Głów ──────────────────────────────────────────────────────
    void LodgePage(float y)
    {
        var lodge=b.lodges[0];
        Skin.Text(D(14,y-2,344,20),$"Punkty trofeów: {lodge.Points}   ·   na ziemi leży {OnGround()}",15.5f,Skin.Ink,TextAnchor.MiddleLeft);
        for(int i=0;i<3;i++)
        {
            var trade=(Trade)i;
            int level=lodge.trades[i], price=b.TradePrice(0,trade);
            string effect=i==0?$"+{Battle.BowStep}% ataku łuczników":i==1?$"+{Battle.BladeStep}% katów, +{Battle.BladeStep*6/10}% tropicieli":$"−{Battle.CloakStep}% obrażeń od pocisków";
            if(Barter(y+20+i*61,58,TradeIcons[i],TradeNames[i],effect,level,Battle.TradeLimit,price,lodge.Points) && b.Exchange(0,trade)) Say(TradeNames[i]+": poziom "+(level+1),Skin.Mint);
        }
        float at=y+206;
        if(lodge.Keeper!=null)
        {
            var r=D(10,at,DW-20,56);
            if(Skin.Tap(r,out bool down)) { game.Jump(new Vector2(lodge.Keeper.x,lodge.Keeper.z)); b.selected=lodge.Keeper; page=Page.None; return; }
            Skin.Card(r,down?Skin.Shade:Skin.Sand);
            Skin.Icon(Skin.In(r,5,4,48,48),"Straznik-Kniei-0");
            Skin.Text(Skin.In(r,58,4,280,22),"Strażnik kniei broni bazy",16,Skin.Ink,TextAnchor.MiddleLeft);
            Skin.Bar(Skin.In(r,58,32,280,13),lodge.Keeper.hp/(float)lodge.Keeper.stats.maxHp,Skin.Green);
        }
        else if(Barter(at,56,"Straznik-Kniei-0","Wskrześ strażnika",$"Sam wróci za {b.KeeperWait(0)} s",0,0,Battle.KeeperPrice,lodge.Points) && b.Wake(0)) Say("Strażnik kniei wrócił",Skin.Mint);
        at+=60;
        int wait=b.MarkWait(0);
        if(lodge.Mark!=null)
        {
            var r=D(10,at,DW-20,56);
            if(Skin.Tap(r,out bool down)) { game.Jump(new Vector2(lodge.Mark.x,lodge.Mark.z)); page=Page.None; return; }
            Skin.Card(r,down?Skin.Shade:Skin.Gold);
            Skin.Icon(Skin.In(r,5,4,48,48),Folk.Troops[lodge.Mark.Model]+"-"+Mathf.Min(3,lodge.Mark.team));
            Skin.Text(Skin.In(r,58,4,280,24),$"Zwierzyna: {lodge.Mark.stats.label}",16,Skin.Ink,TextAnchor.MiddleLeft);
            Skin.Text(Skin.In(r,58,28,280,22),$"{Mathf.CeilToInt(lodge.MarkLeft)} s, nagroda {b.MarkValue(0,lodge.Mark)} punktów",13.5f,Skin.Ink,TextAnchor.MiddleLeft);
            return;
        }
        var prey=Prey();
        if(Free(at,56,"Czaszka","Wyznacz zwierzynę",prey==null?"Nie ma na kogo polować":$"Dotknij wroga na mapie albo poluj na: {prey.stats.label}",wait>0?$"Za {wait} s":prey==null?"Brak":"Poluj",wait==0 && prey!=null) && wait==0 && prey!=null) Mark(prey);
        Skin.Text(D(14,at+58,344,18),"Jeśli ucieknie, łowcy przez chwilę biją słabiej.",12.5f,Soft,TextAnchor.MiddleLeft);
    }
    int OnGround() { int n=0; foreach(var s in b.trophies) if(s.team==0) n+=s.worth; return n; }
    // Najcenniejszy wróg, a z równych ten najbliżej bazy.
    Fighter Prey()
    {
        Fighter best=null;
        float top=float.MinValue;
        if(b.MarkWait(0)>0) return null;
        foreach(var f in b.units)
        {
            if(f.team==0 || !b.CanMark(0,f) || !b.Sees(0,f.x,f.z)) continue;
            float d=Vector2.Distance(new Vector2(f.x,f.z),new Vector2(b.HomeX(0),b.HomeZ(0)));
            if(d>26) continue;
            float score=b.MarkValue(0,f)*2-d-f.hp/60f;
            if(score>top) { top=score; best=f; }
        }
        return best;
    }
    // Wiersz z ceną w punktach albo duszach zamiast w złocie.
    bool Barter(float y,float h,string icon,string name,string effect,int level,int max,int price,int have)
    {
        var r=D(10,y,DW-20,h);
        bool sold=max>0 && price==0, open=!sold && have>=price;
        bool hit=Skin.Tap(r,out bool down);
        Skin.Card(r,down?Skin.Shade:open?new Color32(255,250,234,255):Skin.Sand);
        float s=Mathf.Min(h-4,48);
        Skin.Icon(Skin.In(r,5,(h-s)/2,s,s),icon,open || sold?1:.7f);
        Skin.Text(Skin.In(r,58,3,190,h*.42f),name,16.5f,Skin.Ink,TextAnchor.MiddleLeft);
        Skin.Text(Skin.In(r,58,h*.40f,190,max>0?h*.32f:h*.52f),effect,12.5f,Soft,TextAnchor.MiddleLeft,max==0);
        for(int i=0;i<max;i++)
        {
            var p=Skin.In(r,58+i*15,h-13,13,7);
            Skin.Fill(p,Skin.Ink,3); Skin.Fill(Skin.Grow(p,-1.2f),i<level?Skin.Green:new Color32(170,142,108,255),2);
        }
        var tag=Skin.In(r,256,(h-40)/2,88,40);
        if(sold) Skin.Text(tag,"Gotowe",15,Good);
        else
        {
            Skin.Fill(tag,Skin.Ink,11); Skin.Fill(Skin.Grow(tag,-1.8f),open?Skin.Violet:Skin.Grey,9);
            Skin.Bold(tag,price.ToString(),19,Skin.White);
        }
        if(hit && !sold && !open) Say($"Brakuje: {price-have}",Skin.Violet);
        return hit && open;
    }

    // ── Bezcieleśni ─────────────────────────────────────────────────────
    void VoidPage(float y)
    {
        var abyss=b.abysses[0];
        int stage=b.Manifest(0);
        for(int i=0;i<4;i++)
        {
            var r=D(10+88.6f*i,y,86,30);
            Skin.Card(r,i==stage?Skin.Violet:i<stage?new Color32(214,196,240,255):Skin.Shade,9);
            Skin.Text(r,Battle.StageNames[i],14.5f,i==stage?Skin.White:Skin.Ink);
        }
        Skin.Text(D(14,y+32,344,18),abyss.Vision>0?$"Wizja Imperium trwa jeszcze {Mathf.CeilToInt(abyss.Vision)} s":abyss.Fallen>0?$"Po Wizji: o stopień słabiej jeszcze {Mathf.CeilToInt(abyss.Fallen)} s":stage<3?"Następny stopień kupisz w Ulepszeniach armii":"Każdy cios wchodzi teraz w pełni",12.5f,Soft,TextAnchor.MiddleLeft);
        int most=b.UrnMost(0);
        for(int l=0;l<b.Lanes;l++)
        {
            float w=352f/b.Lanes;
            var r=D(10+w*b.OnScreen(0,l),y+52,w-3,40);
            bool stands=!b.Torn(0,l);
            Skin.Card(r,stands?Skin.Sand:Skin.Grey,9);
            Skin.Text(Skin.In(r,0,2,w-3,18),stands?$"Urna {abyss.urns[l]}/{most}":"Wyrwa",13,Skin.Ink);
            if(stands) Skin.Bar(Skin.In(r,8,23,w-19,11),abyss.urns[l]/(float)most,Skin.Violet);
        }
        bool alive=b.heroes[0].Body!=null;
        Skin.Text(D(14,y+96,344,20),alive?$"Prastary: −{b.DrainPower(0)} HP każdemu wrogowi za {b.DrainWait(0)} s":"Bez Prastarego nie ma wyssania ani koszmarów",14.5f,Skin.Ink,TextAnchor.MiddleLeft);
        for(int i=0;i<3;i++)
        {
            var dream=(Nightmare)i;
            int wait=b.DreamWait(0,dream), price=b.DreamPrice(0,dream);
            string effect=i==0?$"Wrogowie na drodze zwalniają i słabną: {b.DreamTargets(0,b.lane)}":i==1?$"Wychodzi na wybraną drogę, naraz do {b.BestiaMost(0)}":"Do 4 żołnierzy z drogi przechodzi do ciebie";
            if(wait>0 || !alive) { Free(y+120+i*64,60,DreamIcons[i],DreamNames[i],effect,wait>0?$"Za {wait} s":"Brak",false); continue; }
            if(!Barter(y+120+i*64,60,DreamIcons[i],DreamNames[i],effect,0,0,price,abyss.Souls)) continue;
            if(b.DreamOf(0,dream,b.lane)) Say(DreamNames[i]+": "+LaneName(b.lane).ToLower(),Skin.Mint);
            else Say(i==1?"Za dużo bestii naraz":"Na tej drodze nie ma wrogów",Skin.Violet);
        }
        if(!alive && Skin.Button(D(12,y+314,DW-24,40),"Przywołaj Prastarego",Skin.Gold,17)) Open(Page.Hero);
    }

    // ── Komunikaty ──────────────────────────────────────────────────────
    int hunted, escaped;
    bool KinNews(float mid)
    {
        if(b.CanMutate(0) && page!=Page.Own && b.elapsed%12<4) { Toast(mid,"Rój może zmutować! Otwórz wylęgarnię",Skin.Mint); return true; }
        var abyss=b.abysses[0];
        if(abyss!=null && abyss.Vision>0) { Toast(mid,$"Wizja Imperium: cała armia jest Zgrozą jeszcze {Mathf.CeilToInt(abyss.Vision)} s",Skin.Gold); return true; }
        var lodge=b.lodges[0];
        if(lodge==null) { hunted=escaped=0; return false; }
        if(lodge.Hunted<hunted || lodge.Escaped<escaped) { hunted=lodge.Hunted; escaped=lodge.Escaped; }
        if(lodge.Hunted>hunted) { hunted=lodge.Hunted; Say("Zwierzyna upolowana!",Skin.Gold); }
        if(lodge.Escaped>escaped) { escaped=lodge.Escaped; Say("Zwierzyna uciekła. Łowcy na chwilę słabną",Skin.Red); }
        return false;
    }

    // ── Karta żołnierza ─────────────────────────────────────────────────
    string KinSkill(Fighter f)
    {
        int form=f.NewForm;
        if(f.thrall) return f.master!=null?"Trzyma go marionetkarz":"Przejęty przez Bezcielesnych";
        switch(f.race)
        {
            case Race.Swarm: return b.OnSlime(f)?"Na śluzie: leczy się i biegnie szybciej":form>Kin.HeroForm?"O stopień ewolucji wyżej niż reszta":"Poza śluzem nie leczy się sam";
            case Race.Net:
                if(f.cores!=null) return $"Kolos z {f.cores[0]+f.cores[1]+f.cores[2]+f.cores[3]+f.cores[4]} maszyn, dalej się nie łączy";
                return f.Machine?"Maszyna: nie leczy się, ale można ją złączyć":$"Człowiek: leczy się o {Battle.HumanHeal} HP/s";
            case Race.Hunters:
                return f.keeper?"Broni bazy i nigdy z niej nie wychodzi":f.load>0?$"Niesie trofea za {f.load} punktów":form==2?"Dobija rannych: +60% obrażeń":f.kind==0?"Tropi rannych: +20% obrażeń":f.kind==Hero.Kind?"Wrogowie padający obok zostawiają trofea":"Słaby przeciw budynkom";
            case Race.Bodiless:
                return f.rooted?$"Wysysa życie na całej mapie co {b.DrainEvery(Mathf.Min(3,f.team))} s":form==7?"Bestia spoza świata":form==6?"Przejmuje wrogów z daleka":f.faint?"Szept z Wyrwy, nie zyska ciała":Battle.StageNames[b.Manifest(Mathf.Min(3,f.team))]+(f.evade>0?$": {f.evade}% ciosów przechodzi na wylot":": przyjmuje każdy cios");
            case Race.Paladins:
                return f.patron?"Jej Rozbłysk leczy najbardziej rannego obok":f.kind==Hero.Kind?"Przy połowie zdrowia: trzy pewne Rozbłyski":f.kind==1 && f.stats.trait==UnitStats.Trait.Pierce?"Oszczepy omijają pancerz":$"Rozbłysk: {Battle.FlareChance}% szans na +50% i leczenie";
            default:
                if(f.kind==Hero.Kind) return f.patron?$"Co {Battle.MoonClock} s promień przez czterech wrogów":$"Co {Battle.MoonClock} s walki oddaje manę trzem obok";
                return f.moon==0?"Mana zgasła: walczy bez magii":$"Mana {f.moon}/{f.moonMax}: "+(f.kind==0 || f.kind==2?"bariera pochłania ciosy":f.kind==1?"astralne strzały":f.kind==3?"skaczące pociski":"wir wokół celu");
        }
    }
    string KinEffect(Fighter f)
    {
        if(f.marked==0) return $"Zwierzyna! Nagroda {b.MarkValue(0,f)} punktów";
        if(f.fused>0) return $"W środku ludzie: {f.fused}. Powoli się spala";
        if(f.cloak>0) return $"Płaszcz: −{f.cloak}% od pocisków";
        if(f.dull>0) return $"Zaćmienie: atakuje wolniej jeszcze {Mathf.CeilToInt(f.dull)} s";
        if(f.hard>0) return $"Nów: +{f.hard} pancerza na stałe";
        return null;
    }
}
