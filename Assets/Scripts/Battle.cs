using System;
using System.Collections.Generic;

public partial class Fighter
{
    public int id, team, hp = 100, kind, targetId = -1, bonus;
    public float x, z, hit, attack, buff;
    public int armorBonus, mana;
    public float healFlash;
    // The perk of the side and the second one, chosen halfway through the match.
    public Perk perk, extra;
    public bool Has(Perk p) => perk==p || extra==p;
    // The monster from the middle of the map, and a hero on the way back to change the line.
    public bool beast, recall;
    public Race race;
    // Grown from a spore. Royal sprouts come up near the king.
    public bool sprout, royal;
    public int venom, venomTime, numb, regrow;
    internal int venomTeam;
    internal bool plague;
    internal Fighter sower;
    public bool Puffball => Has(Perk.Puffballs) && kind==0 && !sprout;
    public bool Stump => Has(Perk.Stumps) && kind==2;
    public bool Morel => Has(Perk.Morels) && kind==1;
    public bool Deathcap => Has(Perk.Deathcaps) && kind==3;
    // Demons: a guest from the portal, possibly without chains, and the second hero of the pair.
    public bool fiend, wild, twin, scorched, close, apart;
    public int owner, bond, guard;
    public float burn;
    public bool Summoner => Has(Perk.Summoner) && kind==2+1;
    // The stone circle. Layers of the four auras around this soldier and what they add up to.
    public int rage, ward, haste, life, spark, gloom;
    public int fury { get; internal set; }
    public int swift { get; internal set; }
    public int shell { get; internal set; }
    public int mend { get; internal set; }
    internal float sparkTime;
    public int Runes => rage+ward+haste+life;
    public bool Lodestone => Has(Perk.Lodestones) && kind==0;
    public bool Dolmen => Has(Perk.Dolmens) && kind==2;
    public bool Resonator => Has(Perk.Resonators) && kind==1;
    public bool Dimmer => Has(Perk.Dimmers) && kind==3;
    public bool Halberdier => Has(Perk.Halberds) && kind==0;
    public bool Knight => Has(Perk.Order) && kind==2;
    public bool Crossbowman => Has(Perk.Crossbows) && kind==1;
    public bool Priest => Has(Perk.Priests) && kind==3;
    public bool Large => kind==2 || kind==Hero.Kind;
    // Perk troops follow the hero: halberdier, knight, crossbowman, priest. The mushroom folk start at 10.
    public const int FungiModels=10, SproutModel=20, StoneModels=21, DemonModels=31, BeastModel=40, UndeadModels=41, MakerModels=51;
    // The undead: raised from bones, an eternal warden, a giant made of many bodies and the hero's second life.
    public bool raised, warden, colossus, risen;
    public float rising;
    internal int riseAt;
    public bool Warden => warden || Has(Perk.Wardens) && kind==0 && !raised;
    // The Godmakers. Only a prototype and the god himself have parts, counted in the order of Part.
    public int[] parts, lessons;
    public bool god, relic;
    public float size=1, crawl, pin, screenLeft;
    public int screen, quick;
    internal Harm harm;
    internal int blows, nails;
    internal bool nailed;
    internal Fighter prey;
    public bool Helper => race==Race.Makers && kind==0;
    public bool Fanatic => Has(Perk.Fanatics) && kind==0;
    public bool Mad => parts!=null && !god && crawl==0 && Has(Perk.Guinea) && parts[(int)Part.Legs]>0;
    public bool Lich => Has(Perk.Liches) && kind==3;
    // Raised soldiers are worth nothing: no gold, no experience, no second body.
    public bool Worthless => sprout || raised || thrall;
    public int Model => beast ? BeastModel : race>Race.Makers ? NewModel : race==Race.Makers ? MakerModels+(parts!=null ? 7 : Fanatic ? 6 : kind) : race==Race.Undead ? UndeadModels+(colossus ? 9 : Warden ? 6 : raised ? 8 : Lich ? 7 : kind) : race==Race.Demons ? DemonModels+(fiend ? 8 : Summoner ? 7 : twin ? 6 : kind) : race==Race.Stones ? StoneModels+(Lodestone ? 6 : Dolmen ? 7 : Resonator ? 8 : Dimmer ? 9 : kind) : race==Race.Fungi ? sprout ? SproutModel : FungiModels+(Puffball ? 6 : Stump ? 7 : Morel ? 8 : Deathcap ? 9 : kind) : Halberdier ? Hero.Kind+1 : Knight ? Hero.Kind+2 : Crossbowman ? Hero.Kind+3 : Priest ? Hero.Kind+4 : kind;
    public float stun, chargeWait, slow;
    public bool Charging => Knight && run>=3 && chargeWait<=0;
    internal float run, daze;
    internal int mending;
    // Extra attack percent from camps in the final phase.
    public int zeal { get; internal set; }
    internal bool chilled;
    // Strength of the royal banner around this soldier, zero outside its reach.
    public int banner;
    public int camps, mastery;
    public bool Fortified => race==Race.Humans && perk!=Perk.None && kind==2 && !Knight && hp*2<=stats.maxHp;
    public int PerkArmor => (banner+1)/4;
    public int PerkAttack => banner;
    internal int lane, dest, entry, attacker;
    internal float yaw;
    internal bool viaCenter;
    public int Armor => stats.armor + armorBonus + PerkArmor + shell + hard + (Fortified?2:0);
    public UnitStats stats;
    public string state = "Marsz";
    public int Damage { get { return Math.Max(0, ((stats.damage + bonus + PerkAttack + (buff > 0 ? 5 : 0) + (Resonator ? Runes/2 : 0))*(100+4*mastery+zeal+fury+bond)*(numb>0 ? 3 : 4)+200)/400)*(100-Battle.GloomStep*gloom)/100; } }
    internal float cooldown, moveX, moveZ;
    internal int incoming;
}

public class Shot
{
    public int team, kind;
    public float x, z, progress;
    internal Fighter target;
    internal bool gate, empowered, tower, pierce, frost, numb, plague, rivet, sunder;
    public bool astral;
    internal int chain;
    internal int venom;
    internal Fighter shooter;
    public Race race;
    internal int slot;
    internal float tx,tz,sx,sz;
    internal float speed, splash;
    internal int damage;
    internal DamageType type;
}

public class Impact
{
    public float x, z, radius, life = 1;
    public bool death, wave;
    public int kind, team;
}

public partial class Battle
{
    public UnitStats[] stats;
    public int[,] counts = { { 3, 2, 1, 1, 0 }, { 3, 2, 1, 1, 0 } };
    public int[] kills = new int[5], dealt = new int[5], bonus = new int[4];
    public int playerLosses;
    public bool autoWaves = true, immortal;
    public Fighter selected;
    public bool collision = true;
    public float interval = 6, elapsed;
    public int[] hp = new int[4];
    public List<Fighter> units = new List<Fighter>();
    public List<Shot> shots = new List<Shot>();
    public List<Impact> impacts = new List<Impact>();

    const int TeamLimit = 100;
    const float Dt = 1f / 30f, Diameter = 0.72f;
    static readonly int[] SpawnOrder = { 2, 0, 1, 3, Griffin };
    int nextId, ticks;
    readonly TargetGrid grid;
    public int PeakUnits { get; private set; }
    public string Outcome => !Ended ? "" : Alive(0) ? "Zwycięstwo" :
        !Alive(1) && (!four || (!Alive(2) && !Alive(3))) ? "Remis" : "Porażka";
    double pending;
    Random random;

    public readonly Economy[] economies;
    public readonly Opening? opponent;

    public readonly bool alternate;
    // How fast the rivals act. Both levels share one economy and one set of rules.
    public readonly Level level;
    // The hero picked by the player. Rivals always bring the free one.
    public readonly Champion champion;
    public Battle(UnitStats[] stats = null, Opening? opponent = null, bool four = false, bool alternate = false, Race[] races = null, Level level = Level.Advanced, Arena arena = null, Land land = Land.Crossroads, int turn = 0, Champion champion = null, int step = 0)
    {
        this.step=four && arena==null ? step : 0;
        holdout=Faces(Hurdle.Barracks);
        this.champion=champion ?? Champions.Default(races!=null ? races[0] : Race.Humans);
        this.level=level;
        this.land=four ? land : Land.Crossroads;
        this.turn=four ? turn&3 : 0;
        this.arena=arena;
        if(arena!=null) pace=arena.pace; else if(this.land==Land.Rift) pace=RiftPace;
        roads=Lay(arena);
        races?.CopyTo(this.races,0);
        this.alternate=alternate;
        this.stats = stats ?? UnitStats.Defaults();
        this.four=four;
        if(Open) grid=new TargetGrid();
        if(arena!=null) for(int t=0;t<2;t++) Tune(t);
        Acclimate();
        this.opponent = opponent;
        if (four || opponent.HasValue)
        {
            economies=new Economy[Sides];
            for(int t=0;t<Sides;t++) economies[t]=new Economy(this.races[t]);
            interval=10;
        }
        Reset();
    }

    public void ClearUnits()
    {
        foreach(var h in heroes) if(h!=null) h.Body=null;
        units.Clear();
        shots.Clear();
        impacts.Clear();
        spores.Clear();
        bones.Clear();
        rites.Clear();
        taints.Clear();
        echoes.Clear();
        beast = null;
        selected = null;
        ForgetIdols();
        ForgetKin();
    }

    public void Reset()
    {
        ClearUnits();
        for(int t=0;t<Sides;t++)
        {
            heroes[t]=new Hero(races[t],false,t==0 ? champion : null);
            heroes[t+4]=Infernal(t) ? new Hero(Race.Demons,true) : null;
            if(arena!=null) { heroes[t].Scale(arena.sides[t].hero); heroes[t+4]?.Scale(arena.sides[t].hero); }
        }
        lane=four?1:0;
        eliminated=playerLosses=0;
        Array.Clear(fell,0,4);
        Array.Clear(razed,0,4);
        kills[Wild]=dealt[Wild]=0;
        for(int t=0;t<Sides;t++) kills[t]=dealt[t]=0;
        elapsed = 0;
        pending = 0;
        ticks = nextId = 0;
        random = new Random(17);
        ResetCamps();
        for(int t=0;t<Sides;t++) magic[t]=new Magic();
        if (economies != null)
            for (int t = 0; t < Sides; t++)
            {
                economies[t].Reset();
                if(t==Sides-1) Outfit();
            }
        if (economies != null) { Assist(); Climb(); }
        if (economies != null) for (int t = 0; t < Sides; t++) ApplyUpgrades(t);
        ResetDefense();
        ResetSpores();
        ResetDemons();
        ResetUndead();
        ResetMakers();
        ResetKin();
        ResetAuras();
        ResetPowers();
        ResetLand();
        for(int t=0;t<Sides;t++)
            for(int l=0;l<Lanes;l++) Spawn(t,false,l);
        ResetFog();
        if(economies!=null) StartCommanders();
        PeakUnits=units.Count;
    }

    public bool Buy(int team, Upgrade item,int l=0)
    {
        if (item == Upgrade.Barracks && gateHp[Slot(team,l)]==0) return false;
        if (economies == null || Ended || !Alive(team) || !economies[team].Buy(item,l)) return false;
        Bleed(team);
        if (item == Upgrade.Walls) Reinforce(team);
        ApplyUpgrades(team);
        return true;
    }

    void ApplyUpgrades(int team)
    {
        var e = economies[team];
        if(!Open)
        {
            counts[team, 0] = Footmen(team);
            counts[team, 1] = Archers(team);
            counts[team, 2] = e.Barracks >= 2 ? 1 : 0;
            counts[team, 3] = e.Barracks >= 3 ? 1 : 0;
            counts[team, Griffin] = e.Barracks >= 4 ? 1 : 0;
        }
        foreach (var u in units)
            if (u.team == team)
            {
                Equip(u);
            }
    }

    void Equip(Fighter u)
    {
        var e = economies[u.team];
        u.bonus = e.Bonus(u.Model);
        u.armorBonus = e.Armor;
        u.zeal = Zeal(u.team);
        bool fungi = u.race==Race.Fungi;
        u.mastery = u.thrall || u.kind == Hero.Kind || u.race==Race.Fungi || u.race==Race.Stones ? 0 : e.Mastery;
        u.regrow = fungi ? RegrowHp*e.Tech(Upgrade.Regrowth) : 0;
        if(newcomers && u.race==Race.Bodiless) Shape(u);
    }

    public void Spawn(int team) => Spawn(team,false);

    public int Footmen(int team) => Kin.New(races[team]) ? NewFootmen(team) : Making(team) ? (magic[team].Has(Perk.Fanatics) ? 3 : 4)+(economies[team].Skill(0)==2 ? 1 : 0) : Stony(team) ? magic[team].Has(Perk.Lodestones) ? 2 : 3 : Fungal(team) ? magic[team].Has(Perk.Puffballs) ? 3 : 4 : Deathless(team) ? (magic[team].Has(Perk.Wardens) ? 2 : 4)+(economies[team].Skill(0)==2 ? 1 : 0) : (magic[team].Has(Perk.Halberds) ? 2 : 3)+(economies[team].Skill(0)==2 ? 1 : 0);

    // The ability reaches every soldier sent from now on.
    public bool Train(int team,int kind,int choice)
    {
        if (economies==null || Ended || !Alive(team) || kind<0 || kind>Griffin || choice<1 || choice>2 ||
            !economies[team].Train(kind,choice)) return false;
        Bleed(team);
        ApplyUpgrades(team);
        return true;
    }

    // The opening wave previews a perk that otherwise waits for better barracks.
    // The Order starts fast: a knight rides with every early wave.
    bool Vanguard(int team,int kind,int l,bool opening)
    {
        var m=magic[team];
        if(Kin.New(races[team])) return opening && (m.Has(Perk.Rippers) && kind==2 || m.Has(Perk.Puppeteers) && kind==3);
        if(Stony(team))
            return m.Has(Perk.Dolmens) && kind==2 && (opening || economies!=null && waves[Slot(team,l)]<=DolmenWaves) ||
                opening && (m.Has(Perk.Dimmers) && kind==3 || m.Has(Perk.Menhirs) && kind==2);
        return m.Has(Perk.Order) && kind==2 && (opening || economies!=null && waves[Slot(team,l)]<=KnightWaves) ||
            m.Has(Perk.Stumps) && kind==2 && (opening || economies!=null && waves[Slot(team,l)]<=StumpWaves && waves[Slot(team,l)]%2==1) ||
            opening && ((m.Has(Perk.Priests) || m.Has(Perk.Deathcaps) || m.Has(Perk.Summoner) || m.Has(Perk.Liches)) && kind==3 || (m.Has(Perk.Camps) || m.Has(Perk.Rings)) && kind==2);
    }
    public const int KnightWaves = 20, DolmenWaves = 10;
    public bool RidesEarly(int team,int l) => magic[team].Has(Perk.Dolmens) && economies[team].Level(l)==1 && waves[Slot(team,l)]<DolmenWaves ||
        magic[team].Has(Perk.Stumps) && economies[team].Level(l)==1 && waves[Slot(team,l)]<StumpWaves ||
        magic[team].Has(Perk.Order) && economies[team].Level(l)==1 &&
        waves[Slot(team,l)]<KnightWaves;

    // Position of the replacement unit in the profile list.
    int Profile(int team,int kind)
    {
        var m=magic[team];
        if(Kin.New(races[team])) return Stat(races[team],Kin.Form(races[team],kind,m.Has));
        if(Making(team)) return m.Has(Perk.Fanatics) && kind==0 ? FanaticStats : MakerStats+kind;
        if(Deathless(team)) return m.Has(Perk.Wardens) && kind==0 ? WardenStats : m.Has(Perk.Liches) && kind==3 ? LichStats : UndeadStats+kind;
        if(Infernal(team)) return m.Has(Perk.Summoner) && kind==3 ? SummonerStats : DemonStats+kind;
        if(Stony(team)) return StoneStats+(m.Has(Perk.Lodestones) && kind==0 ? 5 : m.Has(Perk.Dolmens) && kind==2 ? 6 :
            m.Has(Perk.Resonators) && kind==1 ? 7 : m.Has(Perk.Dimmers) && kind==3 ? 8 : kind);
        if(Fungal(team)) return FungiStats+(m.Has(Perk.Puffballs) && kind==0 ? 5 : m.Has(Perk.Stumps) && kind==2 ? 6 :
            m.Has(Perk.Morels) && kind==1 ? 7 : m.Has(Perk.Deathcaps) && kind==3 ? 8 : kind);
        return m.Has(Perk.Halberds) && kind==0 ? HalberdStats : m.Has(Perk.Order) && kind==2 ? HalberdStats+1 :
            m.Has(Perk.Crossbows) && kind==1 ? HalberdStats+2 : m.Has(Perk.Priests) && kind==3 ? HalberdStats+3 : kind;
    }

    void Spawn(int team, bool reinforcement,int l=0,bool opening=false)
    {
        if (team < 0 || team >= Sides || Ended || !Alive(team)) return;
        int free = TeamLimit;
        foreach (var u in units)
            if (u.team == team && u.lane==l) free--;

        bool torn = newcomers && Torn(team,l);
        int Count(int k) => torn && !reinforcement ? k==0 ? Footmen(team) : 0 : (k>=2 && !reinforcement && Vanguard(team,k,l,opening) ? 1 : 0)+(reinforcement ? Guards(team,k) : WaveTimes(team)*(!Open ? counts[team,k] :
            k==0 ? Footmen(team) : k==1 ? Archers(team) : economies[team].Level(l)>=k ? 1 : 0));
        int camps = reinforcement ? CampBonus(team) : 0;
        int total = 0;
        for (int k = 0; k <= Griffin; k++)
            total += Math.Max(0, Math.Min(50, Count(k)));
        total = Math.Min(total, free);
        int i = 0;
        // Przy przekroczeniu limitu dobieraj typy na zmianę.
        for (int round = 0; i < total; round++)
        foreach (int kind in SpawnOrder)
        {
            if (round >= Count(kind) || i >= total) continue;
            // This one goes to the building site of the prototype.
            if (!reinforcement && !opening && Drafted(team,l)) { i++; continue; }
            int columns = Math.Min(7, total - i / 7 * 7);
            var profile = Troops(team)[Profile(team,kind)];
            if (economies!=null && economies[team].Skill(kind)>0) profile = profile.Trained(kind,economies[team].Skill(kind),races[team]);
            if (camps > 0) profile = profile.Strengthened(camps);
            units.Add(new Fighter {
                id = ++nextId, team = team, race = races[team], kind = kind, stats = profile, camps = camps, attacker=four?team:1-team,
                hp = profile.maxHp, bonus = bonus[team],
                perk=magic[team].Choice, extra=magic[team].Second, mana=economies!=null && kind==3 ? 30 : 0,
                x = (team == 0 ? -1 : 1) * (12f - i / 7 * 0.74f),
                z = (i % 7 - (columns - 1) * 0.5f) * 0.79f
                    + (float)random.NextDouble() * 0.16f - 0.08f
            });
            if(newcomers && Kin.New(races[team]))
            {
                units[units.Count-1].form=Kin.Form(races[team],kind,magic[team].Has);
                units[units.Count-1].faint=torn;
            }
            if(economies!=null) Equip(units[units.Count-1]);
            if(Open) Deploy(units[units.Count-1],l,reinforcement);
            Breathe(units[units.Count-1]);
            i++;
        }
    }

    public void Step(float dt)
    {
        if (!(dt > 0) || float.IsInfinity(dt)) return;
        pending += (double)dt * 30;
        while (pending >= 1 && !Ended)
        {
            pending--;
            Tick();
        }
    }

    void Tick()
    {
        elapsed = ++ticks / 30f;
        if (autoWaves)
            for(int t=0;t<Sides*Lanes;t++)
                if (Trains(t) && ++waveTicks[t] / 30f >= Period(t))
                {
                    waveTicks[t] = 0;
                    waves[t]++;
                    Spawn(t%Sides,false,t/Sides);
                }
        if (economies != null && ticks % 30 == 0)
        {
            for(int t=0;t<Sides;t++)
            {
                if(Alive(t)) economies[t].PayIncome();
                relief[t]=Relief(t);
            }
            for(int t=0;t<Sides;t++) economies[t].CampIncome(relief[t]);
            Regenerate();
            FindLeader();
            InspireArmies();
            FireTowers();
            OpenPortals();
        }
        for (int i = impacts.Count - 1; i >= 0; i--)
        {
            var e = impacts[i];
            e.life -= Dt * (e.death ? 2 : e.wave ? 1.6f : 4);
            if (e.life <= 0) impacts.RemoveAt(i);
        }
        foreach (var u in units)
            if (u.stats == null) u.stats = stats[u.kind];
        if (economies != null)
        {
            RecoverGuards();
            RaiseBanners();
            RaiseAuras();
            BurnOut();
            BindPair();
            Craft();
            Wonders();
            Powers();
            Slide();
            Dig();
            Boil();
            Quake();
            if (ticks % 30 == 0)
            {
                Fester();
                Scorch();
            }
        }
        for (int i = shots.Count - 1; i >= 0; i--)
            if (Fly(shots[i])) shots.RemoveAt(i);

        // Jednoczesne ataki: najpierw decyzje, potem straty i ruch.
        grid?.Rebuild(units);
        foreach (var u in units) Plan(u);
        if (HighWater) foreach (var u in units) Ford(u);
        if (LavaRoads>=0) foreach (var u in units) Skirt(u);
        if(economies!=null) { Protect(); HeroRewards(); }
        for (int i = units.Count - 1; i >= 0; i--)
        {
            var u = units[i];
            if (u.incoming > 0) u.hit = 1;
            int loss = Math.Min(u.hp, u.incoming);
            u.hp -= loss;
            dealt[u.attacker] += loss;
            if (u.beast && u.team==Wild && u.attacker<Wild) claws[u.attacker] += loss;
            u.incoming = 0;
            if (u.mending > 0)
            {
                if (u.hp > 0) u.hp = Math.Min(u.stats.maxHp, u.hp + u.mending);
                u.mending = 0;
                u.healFlash = 1;
            }
            if (u.daze > 0)
            {
                u.stun = u.daze;
                u.daze = 0;
            }
            if (u.chilled)
            {
                u.slow = 2;
                u.chilled = false;
            }
            if (u.nailed)
            {
                u.pin = PinTime;
                u.nailed = false;
            }
            u.buff = u.buff <= Dt + .0001f ? 0 : u.buff - Dt;
            if (u.hp <= 0)
            {
                kills[u.attacker]++;
                if(u.team==0) playerLosses++;
                if(!u.Worthless && u.attacker!=Wild) economies?[u.attacker].Reward(u.kind,(Age<HomeGold && NearHome(u.attacker,u) ? 2 : 1)*(u.god ? 20 : u.parts!=null ? 5 : u.cores!=null ? 3 : 1)*(u.team==Leader ? Bounty : 1),u.race==Race.Stones);
                impacts.Add(new Impact { x = u.x, z = u.z, radius = 0.55f,
                    team = u.team, kind = u.Model, death = true });
                if (selected == u) selected = null;
                units.RemoveAt(i);
                if (economies != null) { Decay(u); Bury(u); Reap(u); Mourn(u); Pass(u); if (u.beast && u.team==Wild) Slain(); }
            }
            else Move(u, u.moveX, u.moveZ);
        }
        if(economies!=null) { GrowSpores(); Awake(); Deliver(); }
        if(four)
        {
            ResolveFronts();
            SendLevies();
        }
        if(ticks%SightTicks==0) Scout();
        if(economies!=null && ticks%30==0 && arena?.calm!=true)
            for(int t=1;t<Sides;t++)
            {
                AutoCast(t);
                commanders[t].Decide(this);
            }
        PeakUnits=Math.Max(PeakUnits,units.Count);
        if (collision) Separate(0.18f);
    }

    static float BaseX(int attacker) { return attacker == 0 ? 14f : -14f; }

    void Plan(Fighter u)
    {
        var s = u.stats;
        if(economies==null) u.bonus = bonus[u.team];
        u.healFlash=Math.Max(0,u.healFlash-Dt*1.5f);
        u.hit = Math.Max(0, u.hit - Dt * 5);
        u.attack = Math.Max(0, u.attack - Dt * 4);
        u.slow = Math.Max(0, u.slow - Dt);
        u.rising = Math.Max(0, u.rising - Dt);
        u.chargeWait = Math.Max(0, u.chargeWait - Dt);
        u.moveX = u.moveZ = 0;
        if (u.stun > 0)
        {
            u.stun = Math.Max(0, u.stun - Dt);
            u.run = 0;
            u.targetId = -1;
            u.state = "Ogłuszenie";
            return;
        }
        u.cooldown = Math.Max(0, u.cooldown - Dt);
        // Priests heal on the move as well. The delay by id spreads them over half a second.
        if (u.Priest && u.mana >= MendCost && (ticks+u.id) % 15 == 0) Mend(u);
        // Necromancers wake the closest dead without waiting for the bell.
        if (u.kind==3 && u.race==Race.Undead && u.mana >= RaiseCost && economies!=null && (ticks+u.id) % 15 == 0) Call(u);
        // Preachers share the plans only when there is a fight.
        if (u.kind==3 && u.race==Race.Makers && u.mana >= ScreenCost && economies!=null && u.targetId>=0 && (ticks+u.id) % 15 == 0) Preach(u);
        Fighter target = null;
        bool defend = Open ? AtHome(u) : economies!=null && (u.team==0 ? -u.x : u.x)>=7;
        float best = s.detection * s.detection;
        bool guarding = false, preferred = false;
        float range = s.projectileSpeed>0 ? s.range*Sight : s.range;
        // A defending unit may react to intruders beyond its normal sight radius.
        var candidates=Open && !defend ? grid.Candidates(u,units) : units;
        foreach (var v in candidates)
        {
            if (u.recall || u.god) break;
            bool chosen = u.keeper && v.id==u.targetId;
            float leash = KeeperReach + (chosen ? KeeperGrip : 0);
            if (u.keeper && Distance2(v,HomeX(u.team),HomeZ(u.team))>leash*leash) continue;
            if (v.team == u.team || (v.stats.flying && !s.HitsAir)) continue;
            float dx = v.x - u.x, dz = v.z - u.z;
            if (Open && !defend && (dx>s.detection || dx< -s.detection || dz>s.detection || dz< -s.detection)) continue;
            float d = dx * dx + dz * dz;
            // The Ancient One reaches only as far as his tentacles, and trackers run to the wounded first.
            if (u.rooted && d > range*range) continue;
            if (u.race==Race.Hunters && u.kind==0 && v.hp*2<v.stats.maxHp) d *= .4f;
            // The keeper stays with his enemy until another one is clearly closer.
            if (chosen) d *= .5f;
            // The monster guards the crossing and never leaves it.
            if (u.beast && u.team==Wild && v.x*v.x+v.z*v.z>BeastLeash*BeastLeash) continue;
            bool urgent = defend && (Open ? Distance2(v,HomeX(u.team),HomeZ(u.team))<100 && Answers(Lanes,u.lane,Side(u.team,v)) : Intruder(u.team,v));
            if(four && !urgent && u.dest!=v.team && v.dest!=u.team &&
                !(u.viaCenter || u.lane==1 && u.x*u.x+u.z*u.z<64) && !AtHome(v)) continue;
            // Neighbouring roads fight their own battles. They mix only at the castles.
            if(arena!=null && !urgent && v.lane!=u.lane && !u.beast && !v.beast && !AtHome(v)) continue;
            if (guarding && !urgent) continue;
            bool mage = u.kind==Hero.Kind && v.kind==3 && d<=s.range*s.range;
            if (urgent==guarding && (preferred!=mage ? preferred : d>best)) continue;
            preferred=mage;
            guarding = urgent;
            best = d;
            target = v;
        }

        if (u.Mad)
        {
            if ((ticks+u.id) % 10 == 0 || u.prey!=null && u.prey.hp<=0) u.prey = Crowd(u);
            if (u.prey!=null) target = u.prey;
        }
        bool gate = !Open && target==null && economies!=null && gateHp[1-u.team]>0;
        float tx = target != null ? target.x : gate ? (u.team==0 ? GateX : -GateX) : BaseX(u.team);
        float tz = target != null ? target.z : gate ? GateZ : 0;
        bool waypoint;
        if (target==null && (u.keeper || u.rooted)) { waypoint = true; gate = false; tx = u.rooted ? SeatX(u.team) : PostX(u.team); tz = u.rooted ? SeatZ(u.team) : PostZ(u.team); }
        else waypoint = Open && target==null && Route(u,out tx,out tz,out gate);
        int slot = four ? Slot(u.dest,u.entry) : arena!=null ? Slot(1-u.team,u.lane) : 1-u.team;
        float x = tx - u.x, z = tz - u.z;
        if (u.keeper && target==null && Posted(u,x*x+z*z)) return;
        if(Open && (x!=0 || z!=0)) u.yaw=(float)(-Math.Atan2(z,x)*57.29578);
        float distance = (float)Math.Sqrt(x * x + z * z);
        float reach = waypoint ? 0 : range + (target == null ? 1.4f : 0);
        u.targetId = target == null ? -1 : target.id;
        if (u.rooted && distance > reach) return;
        if (distance > reach)
        {
            u.state = guarding ? "Obrona" : target == null ? "Marsz" : "Pościg";
            float scale = Math.Min(s.moveSpeed * (u.slow>0 ? .6f : 1) * (100+u.quick)/100 * (u.crawl>0 ? .6f : u.Mad ? MadHaste : 1) * (u.recall ? RecallHaste : 1) * Dt, distance - reach + 0.001f) / distance;
            u.moveX = x * scale;
            u.moveZ = z * scale;
            u.run += distance * scale;
            return;
        }

        if(waypoint || u.crawl>0) return;
        u.targetId = gate ? -2 : target == null ? 0 : target.id;
        u.state = gate ? "Atak koszar" : guarding ? "Obrona" : target == null ? "Atak bazy" : "Atak";
        if (u.cooldown > 0.00001f) return;
        u.cooldown = u.swift>0 ? s.attackInterval*100/(100+u.swift) : s.attackInterval;
        if (u.dull>0) u.cooldown *= 1.45f;
        u.attack = 1;
        if (u.god && target==null) { Smash(u,slot,gate); return; }
        bool rivet = u.race==Race.Makers && u.kind==1 && ++u.nails % (s.trait==UnitStats.Trait.Rivets ? 2 : 3) == 0;
        bool empowered = u.kind==3 && !u.Priest && u.race!=Race.Undead && u.race!=Race.Makers && Empowers(u) && u.mana>=30 && target!=null;
        if(empowered) u.mana-=30;
        var omen = default(Omen);
        int power = Fierce(u,target,u.Damage,ref omen);
        if (target!=null && u.kind==Hero.Kind && u.race==Race.Stones) Throb(u);
        else if (s.projectileSpeed > 0)
            shots.Add(new Shot { x = u.x, z = u.z, team = u.team, kind = u.kind,
                target = target, gate = gate, slot=slot, tx=tx, tz=tz, damage = power+(empowered?15:0), type = s.damageType, empowered=empowered,
                speed = s.projectileSpeed, splash = s.splash, pierce = u.Crossbowman || omen.pierce, sunder = omen.sunder, astral = omen.astral, chain = omen.chain, frost = s.trait==UnitStats.Trait.Frost, race = u.race,
                rivet = rivet, numb = s.trait==UnitStats.Trait.Numb, plague = u.Deathcap, shooter = u.Morel ? u : null,
                venom = s.venom>0 ? s.venom+(u.kind==3 ? economies?[u.team].Tech(Upgrade.Magic) ?? 0 : 0) : 0, sx = u.x, sz = u.z });
        else
        {
            int damage = power;
            if (u.Halberdier && target?.Large==true) damage = damage*3/2;
            if (u.Charging)
            {
                damage *= 2;
                u.chargeWait = 8;
                if (target != null && target.kind != Hero.Kind && !target.beast) target.daze = 1;
            }
            if (target == null && s.trait==UnitStats.Trait.Ram) damage *= 2;
            if (target == null && u.parts!=null) damage = damage*(100+ArmSiege*u.parts[(int)Part.Arms])/100;
            u.run = 0;
            Strike(u.team, u.kind, target, tx, tz, damage, s.damageType, s.splash, gate,slot);
            if (target != null)
            {
                if (target.stats.trait==UnitStats.Trait.Thorns) Hurt(u, damage*3/10, s.damageType, target.team, null);
                if (s.trait==UnitStats.Trait.Leech) u.mending += damage*4/10;
                if (s.trait==UnitStats.Trait.Slime) target.chilled = true;
            }
        }
    }

    bool Fly(Shot shot)
    {
        Fighter target = shot.target;
        float tx = target != null ? target.x : shot.tx;
        float tz = target != null ? target.z : shot.tz;
        float dx = tx - shot.x, dz = tz - shot.z;
        float distance = (float)Math.Sqrt(dx * dx + dz * dz);
        float step = shot.speed * Dt;
        if (distance > step + 0.00001f)
        {
            float fraction = step / distance;
            shot.x += dx * fraction;
            shot.z += dz * fraction;
            shot.progress += (1 - shot.progress) * fraction;
            return false;
        }
        shot.progress = 1;
        shot.x = tx;
        shot.z = tz;
        Strike(shot.team, shot.kind, target, tx, tz, shot.damage, shot.type, shot.splash, shot.gate,shot.slot,shot);
        if (shot.pierce && target != null) Pierce(shot, target);
        if (shot.chain>0 && target != null) Chain(shot, target);
        return true;
    }

    // The bolt continues along its path through two more enemies, losing force each time.
    void Pierce(Shot shot, Fighter first)
    {
        float dx = shot.x - shot.sx, dz = shot.z - shot.sz;
        float length = (float)Math.Sqrt(dx * dx + dz * dz);
        if (length < .01f) return;
        dx /= length;
        dz /= length;
        float after = 0;
        for (int n = 0; n < 2; n++)
        {
            Fighter next = null;
            float best = PierceLength;
            foreach (var v in units)
            {
                if (v.team == shot.team || v == first || v.hp <= 0) continue;
                float x = v.x - shot.x, z = v.z - shot.z;
                float along = x * dx + z * dz;
                if (along <= after || along >= best || Math.Abs(x * dz - z * dx) > PierceWidth) continue;
                best = along;
                next = v;
            }
            if (next == null) return;
            after = best;
            impacts.Add(new Impact { x = next.x, z = next.z, radius = 0.28f, kind = 1, team = shot.team });
            Hurt(next, (shot.damage * (n == 0 ? 6 : 3) + 5) / 10, shot.type, shot.team,shot);
        }
    }
    const float PierceLength = 3, PierceWidth = .6f;

    void Strike(int team, int kind, Fighter target, float x, float z,
                int damage, DamageType type, float splash, bool gate,int slot,Shot shot=null)
    {
        impacts.Add(new Impact { x = x, z = z, radius = Math.Max(0.28f, splash),
            kind = kind, team = team });
        if (target == null)
        {
            int enemy = slot%Sides;
            damage = SiegeDamage(enemy,damage);
            if (!gate) damage = Bound(enemy,damage);
            if (gate)
            {
                if (gateHp[slot]==0) return;
                HitGate(team,slot,damage);
                return;
            }
            HitCastle(team,enemy,damage);
        }
        if (target != null && target.hp > 0) Hit(target, damage, type,team,shot,kind);
        if (splash <= 0) return;
        foreach (var v in units)
        {
            if (v.team == team || v == target) continue;
            float dx = v.x - x, dz = v.z - z;
            if (dx * dx + dz * dz <= splash * splash) Hit(v, damage, type,team,shot,kind);
        }
    }

    void Hit(Fighter v,int damage,DamageType type,int team,Shot shot,int kind,Harm? harm=null)
    {
#if LASTSTAND_SIM
        int before=v.incoming;
#endif
        Hurt(v,damage,type,team,shot,harm);
#if LASTSTAND_SIM
        Tally(team,kind,v,before);
#endif
    }

    internal void HitGate(int team,int slot,int damage)
    {
        int hit = Math.Min(gateHp[slot], damage);
        gateHp[slot] -= hit;
        dealt[team] += hit;
        wounded[slot] = ticks;
        if (gateHp[slot]>0) return;
        Plunder(team);
        if (Fungal(slot%Sides)) burst.Add(slot);
        Shatter(slot);
        Raze(team);
        if (team!=Wild) economies[team].Capture(Salvage,elapsed);
        CallLevy(slot);
        if (team!=Wild) Creep(team,slot);
    }

    public const int LessonHold = 210;
    public static int LessonFloor = 75;
    void HitCastle(int team,int enemy,int damage)
    {
        // The lesson ends only after its last topic: until then the rival castle keeps this percent of its health.
        if (enemy==1 && arena?.calm==true && magic[0].Second==Perk.None && elapsed<LessonHold) damage = Math.Min(damage, Math.Max(0, hp[1]-CastleMax(1)*LessonFloor/100));
        int loss = Math.Min(hp[enemy], damage);
        dealt[team] += immortal ? damage : loss;
        if (immortal) return;
        hp[enemy] -= loss;
        hurt[enemy] = ticks;
        if (loss > 0 && hp[enemy] == 0) { razed[enemy] = elapsed; Raze(team); }
        if (loss > 0 && hp[enemy] == 0 && team!=Wild)
        {
            economies?[team].Capture(CastleSalvage,elapsed);
            Plunder(team);
        }
    }

#if LASTSTAND_SIM
    // Damage done by heroes and by everyone, to see what a hero is worth.
    public readonly long[] heroDealt=new long[4], allDealt=new long[4];
    void Tally(int team,int kind,Fighter v,int before)
    {
        if(team>3) return;
        int done=Math.Max(0,Math.Min(v.hp,v.incoming)-Math.Min(v.hp,before));
        allDealt[team]+=done;
        if(kind==Hero.Kind) heroDealt[team]+=done;
    }
#endif
    static void Hurt(Fighter v, int damage, DamageType type,int team,Shot shot,Harm? harm=null)
    {
        // Shields stop projectiles only. Frost never freezes a shielded march completely.
        if (shot!=null && (v.stats.trait==UnitStats.Trait.Shield || v.stats.bark)) damage = damage*7/10;
        if (v.rising>0) return;
        // A whisper has hardly any body, so part of the blows pass through it.
        if (v.evade>0 && (v.dodge+=v.evade)>=100) { v.dodge-=100; return; }
        if (shot!=null && v.cloak>0) damage = damage*(100-v.cloak)/100;
        if (v.guard>0) damage = damage*(100-v.guard)/100;
        // Stone takes a little less from demon fire.
        if (shot!=null && shot.race==Race.Demons && v.race==Race.Stones) damage = damage*(100-StoneCool)/100;
        if (shot?.frost==true) v.chilled = true;
        if (v.incoming<v.hp)
        {
            v.attacker=team;
            v.sower=shot?.shooter;
        }
        if (shot!=null)
        {
            // Stone does not burn.
            if (shot.venom>0 && !(shot.race==Race.Demons && v.race==Race.Stones)) Poison(v,shot.venom,3,team,shot.plague);
            if (shot.numb) v.numb=3;
            if (shot.rivet && v.parts==null && !v.beast && v.kind!=Hero.Kind && !v.stats.flying) v.nailed=true;
        }
        if (damage > 0)
            v.incoming += Barrier(v, Math.Max(0, Learned(v, type.Resolve(damage, v.stats.armorType, shot?.sunder==true ? 0 : v.Armor),
                harm ?? (shot==null ? Harm.Blades : shot.tower ? Harm.Towers : shot.kind==3 ? Harm.Magic : Harm.Arrows))));
    }

    void Move(Fighter u, float dx, float dz)
    {
        if(Open) { u.x+=dx; u.z+=dz; return; }
        u.x = Math.Max(-12.6f, Math.Min(12.6f, u.x + dx));
        u.z = Math.Max(-2.6f, Math.Min(2.6f, u.z + dz));
    }

    // Positions copied side by side: most pairs are far apart, so the scan must not visit every soldier.
    float[] rowX = new float[512], rowZ = new float[512];
    void Separate(float strength)
    {
        int n = units.Count;
        if (rowX.Length < n) { rowX = new float[2*n]; rowZ = new float[2*n]; }
        float[] xs = rowX, zs = rowZ;
        for (int i = 0; i < n; i++) { xs[i] = units[i].x; zs[i] = units[i].z; }
        for (int i = 0; i < n; i++)
        {
            var a = units[i];
            for (int j = i + 1; j < n; j++)
            {
                float x = xs[j] - xs[i];
                if (x >= Diameter || x <= -Diameter) continue;
                float z = zs[j] - zs[i];
                if (z >= Diameter || z <= -Diameter) continue;
                var b = units[j];
                if (a.stats.flying != b.stats.flying) continue;
                float d2 = x * x + z * z;
                if (d2 >= Diameter * Diameter) continue;
                if (d2 < 0.000001f) { x = 0.001f; z = 0; d2 = x * x; }
                float scale = 0.5f * strength * (Diameter / (float)Math.Sqrt(d2) - 1);
                Move(a, -x * scale, -z * scale);
                Move(b, x * scale, z * scale);
                xs[i] = a.x; zs[i] = a.z; xs[j] = b.x; zs[j] = b.z;
            }
        }
    }
}
