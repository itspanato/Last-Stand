using System;

// Advanced is the original computer: it can act every second. Medium has the same army, gold and rules,
// but after every order it rests, so it repairs, reinforces and invests later.
public enum Level { Medium, Advanced }

public sealed class Commander
{
#if LASTSTAND_SIM
    public static int Pause=15;
#else
    public const int Pause=15;
#endif
    internal int pause;
    int rested;
    public readonly Opening style;
    public string Goal { get; private set; }
    public string Reason { get; private set; }
    public string Last { get; private set; }
    public int LastTime { get; private set; }
    public int Focus { get; private set; }
    public int Cost { get; private set; }
    public int Reserve { get; private set; }

    struct Front
    {
        public int attackers, defenders, advance, pressure;
        public bool close;
    }
    readonly Front[] fronts = new Front[4];
    readonly int team;
    bool supported;
    static readonly string[] Purchases = { "Targ", "Koszary", "Walka wręcz", "Walka dystansowa", "Magia", "Pancerz jednostek", "Pancerz budynków", "Ulepszenie posiłków",
        "Szybkie zarodniki", "Silne grzybki", "Grzybnia", "Odrastanie",
        "Runa Gniewu", "Runa Opoki", "Runa Pędu", "Runa Życia", "Runa Głębi", "Runa Zasięgu", "Portal", "Nekromancja", "Dzwon", "Prototyp",
        "Ewolucja roju", "Śluz", "Spawy kolosów", "Tropienie", "Manifestacja", "Głębia dusz", "Rozbłysk", "Studnia Księżyca", "Medytacja" };
    static readonly string[] Troops = { "Piechota", "Strzelcy", "Ciężka jazda", "Magia", "Gryfy" };
    static readonly string[] FungiTroops = { "Opieńki", "Kurki", "Huby", "Muchomory", "Kanie" };
    static readonly string[] StoneTroops = { "Okruchy", "Miotacze", "Głazy", "Runiarze", "Komety" };
    static readonly string[] DemonTroops = { "Chochliki", "Podpalacze", "Rogacze", "Czarnoksiężnicy", "Gargulce" };
    static readonly string[] UndeadTroops = { "Ghule", "Kościani łucznicy", "Plugawce", "Nekromanci", "Zjawy" };
    static readonly string[] MakerTroops = { "Pomagierzy", "Nitownicy", "Kroczące Kotły", "Kaznodzieje", "Blaszane Anioły" };
    static readonly string[][] NewTroops = {
        new[]{ "Szczękacze", "Plujki", "Taraniki", "Kwaśnice", "Szarańczaki" },
        new[]{ "Podłączeni", "Nadajniki", "Tłoczniki", "Miotacze", "Oczy" },
        new[]{ "Tropiciele", "Łucznicy", "Kaci", "Zaklinacze", "Nocni Łowcy" },
        new[]{ "Łaknący", "Szepczący", "Bezkształtni", "Śniący", "Płaszczniki" },
        new[]{ "Giermkowie", "Oszczepniczki", "Bracia Młotnicy", "Kantorki", "Witrażowe Lwy" },
        new[]{ "Strażnicy Księżyca", "Łuczniczki", "Rycerze Półksiężyca", "Tkaczki Gwiazd", "Srebrne Sowy" } };
    static readonly string[] SupportNames = { "Naprawa zamku", "Naprawa koszar", "Posiłki" };
    static readonly string[] Lanes = { "lewa", "środek", "prawa" };

    // A step of the ladder brings its own rest instead of the level.
    public Commander(int team, Opening style, Level level=Level.Advanced, int step=0, Land land=Land.Crossroads)
    {
        pause=step>0 ? Ladder.Rest(step,land) : level==Level.Medium ? Pause : 0;
        this.team=team;
        this.style=style;
    }

    // Only units on the board count. Weigh survivors by health and damage output.
    static int Strength(Fighter f)
    {
        float health=(float)f.hp/f.stats.maxHp;
        return (int)((f.hp/15f + f.Damage/f.stats.attackInterval * (.45f+.55f*health)) *
                     (f.stats.splash>0 ? 1.4f : 1));
    }

    int Assess(Battle b)
    {
        Array.Clear(fronts,0,fronts.Length);
        float x=b.HomeX(team), z=b.HomeZ(team);
        foreach(var f in b.units)
        {
            if(f.team!=team && (b.four && f.dest!=team || !b.Sees(team,f.x,f.z))) continue;
            float dx=x-f.x, dz=z-f.z;
            float d=dx*dx+dz*dz;
            if(f.team==team)
            {
                if(d<=(b.Open?196:81)) fronts[f.lane].defenders+=Strength(f);
                if(d>(b.Open?400:196)) fronts[f.lane].advance+=Strength(f);
            }
            else if(d<=(b.Open?324:144))
            {
                ref var front=ref fronts[b.four?f.entry:b.arena!=null?f.lane:0];
                bool close=d<=(b.Open?169:64) || f.targetId==0 || f.targetId==-2;
                front.attackers+=Strength(f)*(close?2:1);
                front.close|=close;
            }
        }
        int worst=-1;
        for(int l=0;l<b.Lanes;l++)
        {
            ref var f=ref fronts[l];
            if(f.attackers==0) continue;
            int missing=600-600*b.gateHp[b.Slot(team,l)]/b.BarracksMax(team);
            f.pressure=Math.Max(0,f.attackers-f.defenders+missing/5)+(f.close?25:0);
            if(f.pressure>0 && (worst<0 || f.pressure>fronts[worst].pressure)) worst=l;
        }
        return worst;
    }

    string Name(Battle b,string label,int lane) =>
        b.Open && lane>=0 ? label+" · "+(b.four?Lanes[b.OnScreen(team,lane)]:"droga "+(lane+1)) : label;

    void Record(Battle b)
    {
        Last=Goal;
        LastTime=(int)b.elapsed;
        rested=LastTime+pause;
    }

    bool AidOrder(Battle b,Aid aid,int l,string reason)
    {
        if(!b.CanAid(team,aid,l)) return false;
        Cost=b.Price(team,aid);
        Focus=aid==Aid.Castle?-1:l;
        Goal=Name(b,SupportNames[(int)aid],Focus);
        Reason=reason;
        if(b.Support(team,aid,l)) Record(b);
        return true;
    }

    // A great weapon finishes a castle that would fall at once. Otherwise it strikes the strongest rival,
    // and only the strongest side turns against the weakest one.
    int WeaponTarget(Battle b)
    {
        int rich=1;
        for(int t=0;t<b.Sides;t++) if(b.Alive(t)) rich=Math.Max(rich,b.economies[t].Earned);
        int Power(int t)
        {
            // Shares, not raw health, because every race builds with different walls.
            int n=100*b.KnownCastle(team,t)/b.CastleMax(t)+100*b.economies[t].Earned/rich;
            for(int l=0;l<b.Lanes;l++) n+=60/b.Lanes*b.KnownGate(team,b.Slot(t,l))/b.BarracksMax(t);
            return n;
        }
        int strong=-1, weak=-1;
        for(int t=0;t<b.Sides;t++)
        {
            if(t==team || !b.Alive(t) || b.TargetWait(t)>0) continue;
            if(b.Fatal(t,team)) return t;
            if(strong<0 || Power(t)>Power(strong)) strong=t;
            if(weak<0 || Power(t)<Power(weak)) weak=t;
        }
        return strong>=0 && Power(team)>Power(strong) ? weak : strong;
    }

    // The hero comes back when another line is in serious trouble, or runs to the monster in the middle.
    int ordered=-100;
    void Lead(Battle b,int danger)
    {
        if(!b.Open || b.elapsed-ordered<25) return;
        for(int i=0;i<2;i++)
        {
            var f=b.heroes[team+4*i]?.Body;
            if(f==null || f.recall) continue;
            float dx=f.x-b.HomeX(team), dz=f.z-b.HomeZ(team), d=dx*dx+dz*dz;
            int line=danger>=0 ? fronts[danger].pressure>=70 && d>196 ? danger : -1 : (b.beast!=null || b.MineWanted(team)) && d<400 ? 1 : -1;
            if(line<0 || !b.Order(team,line,i==1)) continue;
            ordered=(int)b.elapsed;
        }
    }

    // How many parts the rival waits for. The style decides, and a threatened line does not wait at all.
    int Patience(Battle b)
    {
#if LASTSTAND_SIM
        if(Battle.Patience>0) return Battle.Patience;
#endif
        return style==Opening.Army ? 2 : style==Opening.Market ? 3 : 4;
    }
    // Orders the next part of the prototype and sends it where it helps most.
    void Build(Battle b,int danger)
    {
        var forge=b.forges[team];
        bool three=b.magic[team].Has(Perk.Trinity), mad=b.magic[team].Has(Perk.Guinea);
        for(int s=0;s<b.Shops(team);s++)
        {
            var w=forge.shops[s];
            if(w.Count<Battle.PartsLimit && w.Choice==Part.None) b.Order(team,Pick(b,w,danger,mad),s);
            if(w.Count==0 || w.Body!=null) continue;
            int line=three ? s : danger>=0 && fronts[danger].pressure>=60 ? danger : -1;
            bool help=line>=0 && fronts[line].pressure>=60;
            if(!help && w.Count<Patience(b)) continue;
            // The monster is worth a visit until its power is stolen.
            if(!help && !three) line=b.beast!=null && b.magic[team].Has(Perk.Stolen) && !forge.Relic ? 1 : Weakest(b);
            b.Launch(team,line,s);
        }
    }
    Part Pick(Battle b,Workshop w,int danger,bool mad)
    {
#if LASTSTAND_SIM
        if(Battle.OnlyPart!=Part.None) return Battle.OnlyPart;
#endif
        // Legs start the guinea pig, so they come last.
        if(mad) return w.Count>=Patience(b)-1 ? Part.Legs : w.Of(Part.Furnace)==0 ? Part.Furnace : w.Of(Part.Arms)==0 ? Part.Arms : Part.Head;
        int own=0;
        foreach(var f in b.units) if(f.team==team && f.hp>0) own++;
        int best=0, most=int.MinValue;
        for(int i=0;i<4;i++)
        {
            var part=(Part)i;
            int score=part==Part.Arms ? 34+(b.elapsed>300?10:0) : part==Part.Furnace ? danger>=0 ? 52 : 30 : part==Part.Head ? Math.Min(40,own/2) : danger>=0 ? 40 : 26;
            score-=22*w.Of(part)+((team+w.Count+i)%4)*2;
            if(score>most) { most=score; best=i; }
        }
        return (Part)best;
    }
    // The road to the weakest standing rival, where our own army already stands far from home.
    int Weakest(Battle b)
    {
        int best=0, most=int.MinValue;
        for(int l=0;l<b.Lanes;l++)
        {
            int foe=b.four ? Battle.Destination(team,l) : 1-team;
            int slot=b.four ? b.Slot(foe,2-l) : b.Slot(foe,b.arena!=null ? l : 0);
            int score=!b.Alive(foe) ? -60 : 100-60*b.KnownCastle(team,foe)/b.CastleMax(foe)-40*b.KnownGate(team,slot)/b.BarracksMax(foe);
            score+=Math.Min(60,fronts[l].advance/6);
            if(score>most) { most=score; best=l; }
        }
        return best;
    }

    // Every rival takes a different second perk, and the two casts of rivals differ as well.
    Perk SecondPerk(Battle b)
    {
#if LASTSTAND_SIM
        return Battle.Script.Seconds[team];
#else
        int first=(int)Races.Slot(b.magic[team].Choice)-1;
        for(int i=0;i<5;i++)
        {
            var perk=Races.Pick(b.races[team],(Perk)((first+1+(team+i+(b.alternate?2:0))%5)%6+1));
            if(b.Available(perk)) return perk;
        }
        return Perk.None;
#endif
    }

    public void Decide(Battle b)
    {
        if(b.Ended || !b.Alive(team) || b.elapsed<rested || b.arena?.calm==true) return;
        var wallet=b.economies[team];
        int danger=Assess(b);
        if(b.CanChooseSecond(team)) b.ChooseSecond(team,SecondPerk(b));
        // The monster helps in an attack. Under pressure gold is worth more.
        if(b.PrizeTeam==team) b.Claim(team,danger<0 && wallet.Gold>=100);
        Lead(b,danger);
        if(b.forges[team]!=null) Build(b,danger);
        Reserve=0;
        Focus=danger;
        if(Kin.New(b.races[team])) Conduct(b,danger);
        if(b.hp[team]*6<=b.CastleMax(team)*5 && AidOrder(b,Aid.Castle,0,"Uszkodzony zamek")) return;
        if(danger>=0)
        {
            int hp=b.gateHp[b.Slot(team,danger)];
            if(hp>0 && hp*3<=b.BarracksMax(team)*2 && AidOrder(b,Aid.Barracks,danger,"Ostrzał koszar")) return;
            if(fronts[danger].close && fronts[danger].pressure>=45 &&
               AidOrder(b,Aid.Guards,danger,hp==0 && b.hp[team]>0?"Otwarta droga do zamku":"Przewaga wroga")) return;
            if(b.hives[team]==null && b.Cooldown(team,Aid.Guards)<=3) Reserve=b.Price(team,Aid.Guards);
        }

        int damaged=-1;
        for(int l=0;l<b.Lanes;l++)
        {
            int h=b.gateHp[b.Slot(team,l)];
            if(h*3<=b.BarracksMax(team)*2 && b.CanAid(team,Aid.Barracks,l) &&
               (damaged<0 || h<b.gateHp[b.Slot(team,damaged)])) damaged=l;
        }
        if(damaged>=0 && wallet.Gold>=Reserve+b.Price(team,Aid.Barracks) &&
            AidOrder(b,Aid.Barracks,damaged,"Odbudowa obrony")) return;

        // Of the two demon heroes the one that is missing goes first.
        bool twin=b.heroes[team+4]!=null && b.heroes[team].Body!=null | b.ReturnIn(team)>0;
        var hero=b.heroes[team+(twin?4:0)];
        int heroLine=danger>=0 ? danger : team%b.Lanes;
        if(danger<0)
            for(int l=0;l<b.Lanes;l++)
                if(fronts[l].advance>fronts[heroLine].advance) heroLine=l;
        // Keep the initial opening. Invest after the first few waves, or replace a fallen hero.
        if((hero.Recruited || b.elapsed>=24) && b.CanSummon(team,heroLine,twin))
        {
            Cost=hero.Price;
            Focus=heroLine;
            Goal=Name(b,hero.Recruited?"Powrót":hero.Stats.label,heroLine);
            Reason=danger>=0?"Pomoc w obronie":"Rozwój bohatera";
            if(wallet.Gold>=Cost+Reserve && b.Summon(team,heroLine,twin)) Record(b);
            return;
        }

        // From minute 10 the great weapon comes before further upgrades.
        int aim=b.Armed(team) ? WeaponTarget(b) : -1;
        if(aim>=0)
        {
            Cost=Battle.WeaponCost;
            Focus=-1;
            Goal="Superbroń";
            Reason=b.hp[aim]>0?"Uderzenie w zamek":"Uderzenie w koszary";
            if(wallet.Gold>=Cost+Reserve && b.Fire(team,aim)) Record(b);
            return;
        }

        int best=0;
        Upgrade choice=Upgrade.Market;
        string why="";
        void Consider(Upgrade item,int l,int score,string reason)
        {
            if(score<=best || wallet.Cost(item,l)==0) return;
            best=score;
            choice=item;
            Focus=item==Upgrade.Barracks?l:-1;
            why=reason;
        }

        // The style decides only the opening. Later every rival invests in income,
        // because skipping the market used to lose the match.
        int market=wallet.Market==0 ? style==Opening.Market ? 112 : b.elapsed>20 ? 104 : 82 : wallet.Market==1 ? 96 : 88;
        Consider(Upgrade.Market,0,market-(danger>=0?35:0),"Większy dochód");
        // Each finished level lowers the priority, so spending spreads across technologies.
        int mages=Math.Max(wallet.Level(0),Math.Max(wallet.Level(1),Math.Max(wallet.Level(2),b.Lanes>3?wallet.Level(3):0)));
        void Study(Upgrade item,int score,string reason) =>
            Consider(item,0,score+(style!=Opening.Research?0:b.elapsed<1?22:6)-9*wallet.Tech(item),reason);
        Study(Upgrade.Melee,80,"Atak piechoty");
        if(b.races[team]==Race.Demons) Study(Upgrade.Portal,78,"Silniejsze demony");
        if(b.races[team]==Race.Undead)
        {
            Study(Upgrade.Raise,79,"Mocniejsi ożywieńcy");
            Study(Upgrade.Bell,76,"Dzwon bije częściej");
        }
        if(b.races[team]==Race.Makers) Study(Upgrade.Idol,79,"Silniejszy prototyp");
        Study(Upgrade.Evolve,81,"Ewolucja całego roju");
        Study(Upgrade.Slime,58,"Szybszy śluz");
        Study(Upgrade.Link,mages>=2?79:55,"Mocniejsze kolosy");
        Study(Upgrade.Tracks,74,"Więcej trofeów");
        Study(Upgrade.Manifest,103,"Pełniejsze ciało");
        Study(Upgrade.Souls,b.heroes[team].Recruited?70:40,"Silniejszy Prastary");
        Study(Upgrade.Glare,81,"Mocniejszy Rozbłysk");
        Study(Upgrade.Well,86,"Więcej many w wojsku");
        Study(Upgrade.Rest,83,"Mana wraca w walce");
        Study(Upgrade.Ranged,76,"Atak strzelców i wieży");
        if(mages>=3) Study(Upgrade.Magic,72,"Atak magów");
        // Runes of the stone circle. Other races do not have them, so their cost is zero.
        Study(Upgrade.Rage,82,"Mocniejsza aura ataku");
        Study(Upgrade.Ward,mages>=2?78:62,"Mocniejsza aura pancerza");
        Study(Upgrade.Haste,76,"Szybsze ataki");
        Study(Upgrade.Life,mages>=3?76:50,"Leczenie w marszu");
        Study(Upgrade.Depth,mages>=2?77:66,"Więcej warstw aury");
        Study(Upgrade.Reach,62,"Szersze aury");
        Study(Upgrade.Armor,74+(danger>=0?12:0),"Ochrona całej armii");
        Study(Upgrade.Walls,58+(danger>=0?20:0),"Mocniejsze budynki");

        if(b.races[team]==Race.Fungi)
        {
            Study(Upgrade.Spores,72,"Szybsze odrastanie wojska");
            Study(Upgrade.Regrowth,70,"Wytrzymalsza armia");
            Study(Upgrade.Sprouts,68,"Mocniejsze grzybki");
            Study(Upgrade.Mycelium,58+(danger>=0?16:0),"Obrona na własnej ziemi");
        }

        bool warCamps=b.WarCamps(team);
        Study(Upgrade.Guards,62+(warCamps?14:0),"Mocniejsze posiłki");
        int push=-1;
        for(int i=0;i<b.Lanes;i++)
        {
            int l=(i+team)%b.Lanes;
            var f=fronts[l];
            if(f.advance>0 && (push<0 || f.advance>fronts[push].advance)) push=l;
            if(b.gateHp[b.Slot(team,l)]==0) continue;
            int score=(wallet.Level(l)==1?80:wallet.Level(l)==2?66:54)+(style==Opening.Army?12:0);
            // Tier II sends the first heavy infantry capable of taking a roadside camp.
            bool seekCamp=b.four && l!=1 && wallet.Level(l)==1 && b.Owned(team)<(warCamps?2:1);
            if(seekCamp) score+=warCamps?20:12;
            if(l==1 && b.MineWanted(team)) score+=10;
            if(l==danger) score+=Math.Min(55,20+f.pressure/4);
            else score+=Math.Min(16,f.advance/12);
            Consider(Upgrade.Barracks,l,score,l==danger?"Zagrożona linia":
                seekCamp?"Walka o obóz":f.advance>0?"Wsparcie natarcia":"Silniejsze fale");
        }
        // Camps make reinforcements worth buying. Alternate them with permanent upgrades.
        if(warCamps && !supported && b.CampBonus(team)>0 && wallet.Market>0 && danger<0 && push>=0 &&
           wallet.Gold>=b.Price(team,Aid.Guards) && AidOrder(b,Aid.Guards,push,"Siła obozów"))
        {
            supported=true;
            return;
        }
        // Abilities follow the first technologies, in the order in which units appear.
        int trained=0, techs=0;
        for(int k=0;k<=Battle.Griffin;k++) trained+=(wallet.Skill(k)+1)/2;
        foreach(var t in wallet.tree.techs) if(t.item!=Upgrade.Guards) techs+=wallet.Tech(t.item);
        if(danger<0 && wallet.Market>1 && techs>=3+3*trained)
            for(int k=0;k<=Battle.Griffin;k++)
            {
                int pick=1+((int)b.elapsed+team+k)%2;
                if(!wallet.CanTrain(k,pick)) pick=3-pick;
                if(!wallet.CanTrain(k,pick) || (k>1 && mages<k)) continue;
                Cost=wallet.SkillPrice;
                Focus=-1;
                Goal="Umiejętność · "+(Kin.New(b.races[team])?NewTroops[(int)b.races[team]-(int)Race.Swarm]:b.races[team]==Race.Makers?MakerTroops:b.races[team]==Race.Undead?UndeadTroops:b.races[team]==Race.Demons?DemonTroops:b.races[team]==Race.Stones?StoneTroops:b.races[team]==Race.Fungi?FungiTroops:Troops)[k];
                Reason="Mocniejsza jednostka";
                if(wallet.Gold>=Cost+Reserve && b.Train(team,k,pick)) Record(b);
                return;
            }
        if(best>0)
        {
            int l=Math.Max(0,Focus);
            Cost=wallet.Cost(choice,l);
            Goal=Name(b,Purchases[(int)choice],Focus);
            Reason=why;
            if(wallet.Gold>=Cost+Reserve && b.Buy(team,choice,l))
            {
                Record(b);
                supported=false;
            }
            return;
        }
        if(danger<0 && push>=0 && wallet.Gold>=2*b.Price(team,Aid.Guards) &&
           AidOrder(b,Aid.Guards,push,"Wsparcie natarcia")) return;
        Cost=0;
        Goal="Obserwacja";
        Reason=danger<0?"Brak pilnych potrzeb":"Oczekiwanie na obronę";
    }

    // ── The newer races ─────────────────────────────────────────────────
    // Decisions that cost no turn: each race uses its own tools besides ordinary purchases.
    int spree;
    void Conduct(Battle b,int danger)
    {
        int push=Weakest(b);
        if(b.hives[team]!=null) Hatch(b,danger,push);
        if(b.welders[team]!=null) Weld(b,danger);
        if(b.lodges[team]!=null) Hunt(b,danger);
        if(b.abysses[team]!=null) Haunt(b,danger,push);
    }
    // A share of the income goes for monsters. A threatened road takes whatever it needs.
    public const int BroodShare=38;
    void Hatch(Battle b,int danger,int push)
    {
        var hive=b.hives[team];
        var wallet=b.economies[team];
        if(b.CanMutate(team)) b.Mutate(team,(Gene)((hive.Taken+team)%3));
        bool alarm=danger>=0 && fronts[danger].close && fronts[danger].pressure>=40;
        if(!alarm && hive.Spent*100>=(wallet.Earned+60)*BroodShare) return;
        int line=alarm ? danger : danger>=0 && fronts[danger].pressure>=60 ? danger : push;
        for(int n=0;n<(alarm?3:2);n++)
        {
            // Everything in turn, but nothing whose price has risen too far.
            int best=-1;
            float value=float.MaxValue;
            for(int k=0;k<5;k++)
            {
                if(!b.CanBreed(team,k,line)) continue;
                float v=hive.surge[k]+((spree+k)%5)*.25f+(k==1?.5f:0);
                if(v<value) { value=v; best=k; }
            }
            if(best<0 || value>5) return;
            b.Breed(team,best,line);
            spree++;
        }
    }
    void Weld(Battle b,int danger)
    {
        if(b.MergeWait(team)>0) return;
        if(!b.BestMerge(team,danger,out float x,out float z) && !b.BestMerge(team,-1,out x,out z)) return;
        var group=b.Mergers(team,x,z);
        int left=0, most=0;
        foreach(var f in group) { left+=f.hp; most+=f.stats.maxHp; }
        if(group.Count>=Battle.MergeLimit || left*3<most*2 || danger>=0 && fronts[danger].pressure>=60) b.Merge(team,x,z);
    }
    void Hunt(Battle b,int danger)
    {
        var lodge=b.lodges[team];
        if(danger>=0 && fronts[danger].close && fronts[danger].pressure>=60 && b.CanWake(team)) b.Wake(team);
        // Bows first, then in turn. The cheapest goes next.
        int trade=0;
        for(int i=1;i<3;i++) if(lodge.trades[i]<lodge.trades[trade]) trade=i;
        b.Exchange(team,(Trade)trade);
        if(lodge.Mark!=null || b.MarkWait(team)>0) return;
        Fighter prey=null;
        float best=0;
        foreach(var v in b.units)
        {
            if(v.team==team || v.team>3 || v.hp<=0 || v.Worthless || v.keeper) continue;
            int near=0;
            foreach(var u in b.units) if(u.team==team && !u.keeper && (u.x-v.x)*(u.x-v.x)+(u.z-v.z)*(u.z-v.z)<=36) near++;
            if(near<4) continue;
            float score=near*(v.kind==Hero.Kind?3:v.kind>1?2:1)*(1.4f-(float)v.hp/v.stats.maxHp);
            if(score>best) { best=score; prey=v; }
        }
        if(prey!=null) b.MarkPrey(team,prey);
    }
    void Haunt(Battle b,int danger,int push)
    {
        if(danger>=0 && b.DreamTargets(team,danger)>=6)
        {
            if(b.DreamOf(team,Nightmare.Dominion,danger)) return;
            if(fronts[danger].close && b.DreamOf(team,Nightmare.Terror,danger)) return;
        }
        if(b.abysses[team].Souls>=b.DreamPrice(team,Nightmare.Beast)+14 || danger>=0 && fronts[danger].pressure>=60)
            b.DreamOf(team,Nightmare.Beast,danger>=0?danger:push);
    }
}
