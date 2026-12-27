using System;
using System.Collections.Generic;

// Shared rules of the races added after the Godmakers: the Swarm, the Net, the Headhunters, the Bodiless,
// the Paladins of Dawn and the Moon Elves. Every one of them owns a block of twelve numbers, the same for
// profiles and models: five kinds of troops, the hero, then replacements and special bodies.
public static class Kin
{
    public const int Block=12, HeroForm=5, AltHero=11;
    public static bool New(Race race) => race>Race.Makers;
    public static int Offset(Race race) => Block*((int)race-(int)Race.Swarm);

    // What one level of a technology adds to the attack of a body, in the order of forms.
    public struct Edge { public Upgrade item; public int step; public Edge(Upgrade item,int step) { this.item=item; this.step=step; } }
    static Edge Cut(int n) => new Edge(Upgrade.Melee,n);
    static Edge Aim(int n) => new Edge(Upgrade.Ranged,n);
    static Edge Lore(int n) => new Edge(Upgrade.Magic,n);
    static readonly Edge[][] edges={
        new[]{ Cut(2),Cut(2),Cut(3),Cut(4),Cut(3),default,Cut(2),Cut(3),Cut(4) },
        new[]{ Cut(2),Aim(2),Cut(3),Aim(4),Cut(3),default,Cut(3),Aim(2),Cut(4) },
        new[]{ Cut(2),Aim(2),Cut(4),Lore(5),Cut(3),default,Aim(3),Cut(3),Cut(4),default },
        new[]{ Cut(2),Cut(2),Cut(3),Lore(5),Cut(3),default,Lore(4),Cut(4) },
        new[]{ Cut(2),Aim(2),Cut(3),Lore(5),Cut(3),default },
        new[]{ Cut(2),Aim(2),Cut(3),Lore(5),Cut(3),default },
    };
    public static int Bonus(int model,Economy e)
    {
        int n=model-Fighter.NewModels;
        var line=edges[n/Block];
        int form=n%Block;
        return form<line.Length ? line[form].step*e.Tech(line[form].item) : 0;
    }

    // Two abilities of every kind of troops. More means one more soldier in each wave.
    public enum Art { None, More, Fast, Strong, Far, Tough, Wide, Venom, Shield, Ram, Leech, Slime, Numb, Frost, Pierce, Thorns }
    static readonly Art[][] arts={
        new[]{ Art.Fast,Art.More, Art.Wide,Art.Venom, Art.Ram,Art.Tough, Art.Wide,Art.Numb, Art.Wide,Art.Tough },
        new[]{ Art.Shield,Art.More, Art.Strong,Art.Far, Art.Ram,Art.Tough, Art.Wide,Art.Frost, Art.Wide,Art.Tough },
        new[]{ Art.Slime,Art.Tough, Art.Strong,Art.Venom, Art.Leech,Art.Tough, Art.Wide,Art.Numb, Art.Wide,Art.Tough },
        new[]{ Art.Leech,Art.More, Art.Venom,Art.Far, Art.Slime,Art.Tough, Art.Wide,Art.Numb, Art.Wide,Art.Shield },
        new[]{ Art.Shield,Art.More, Art.Pierce,Art.Far, Art.Ram,Art.Tough, Art.Wide,Art.Numb, Art.Wide,Art.Tough },
        new[]{ Art.Shield,Art.More, Art.Strong,Art.Far, Art.Thorns,Art.Tough, Art.Wide,Art.Frost, Art.Wide,Art.Tough },
    };
    public static Art ArtOf(Race race,int kind,int choice) => choice<1 ? Art.None : arts[(int)race-(int)Race.Swarm][2*kind+choice-1];
    public static void Teach(UnitStats s,Art art)
    {
        switch(art)
        {
            case Art.Fast: s.attackInterval*=.78f; break;
            case Art.Strong: s.damage+=5; break;
            case Art.Far: s.range+=1.4f; s.detection+=1.4f; break;
            case Art.Tough: s.maxHp=s.maxHp*135/100; break;
            case Art.Wide: s.splash=s.splash>0 ? s.splash+.7f : 1.2f; break;
            case Art.Venom: s.venom+=4; break;
            case Art.Shield: s.trait=UnitStats.Trait.Shield; break;
            case Art.Ram: s.trait=UnitStats.Trait.Ram; break;
            case Art.Leech: s.trait=UnitStats.Trait.Leech; break;
            case Art.Slime: s.trait=UnitStats.Trait.Slime; break;
            case Art.Numb: s.trait=UnitStats.Trait.Numb; break;
            case Art.Frost: s.trait=UnitStats.Trait.Frost; break;
            case Art.Pierce: s.trait=UnitStats.Trait.Pierce; break;
            case Art.Thorns: s.trait=UnitStats.Trait.Thorns; break;
        }
    }

    // A perk that sends other troops in place of a kind: the new form, or the kind itself.
    public static int Form(Race race,int kind,Predicate<Perk> has)
    {
        switch(race)
        {
            case Race.Swarm: return kind==0 && has(Perk.Leapers) ? 6 : kind==1 && has(Perk.Spikes) ? 7 : kind==2 && has(Perk.Rippers) ? 8 : kind;
            case Race.Net: return kind==0 && has(Perk.Tinmen) ? 6 : kind==1 && has(Perk.Automata) ? 7 : kind;
            case Race.Hunters: return kind==0 && has(Perk.WolfTrack) ? 7 : kind==1 && has(Perk.SilentBows) ? 6 : kind;
            case Race.Bodiless: return kind==3 && has(Perk.Puppeteers) ? 6 : kind;
            default: return kind;
        }
    }

    static UnitStats S(string label,int hp,int damage,float speed,float interval,float range,float shot=0,float splash=0,bool fly=false,int armor=0) =>
        new UnitStats { label=label,maxHp=hp,damage=damage,moveSpeed=speed,attackInterval=interval,range=range,
            detection=shot>0 ? Math.Max(6,range+1.2f) : fly ? 6 : 5,projectileSpeed=shot,splash=splash,flying=fly,armor=armor };
    static readonly UnitStats[][] bodies={
        // The Swarm: strong at once, but its technologies end early.
        new[]{ S("Szczękacz",112,14,2.35f,.8f,.95f), S("Plujka",70,13,2,1.1f,5.4f,11), S("Taranik",310,26,1.75f,1.45f,1.15f),
            S("Kwaśnica",62,26,1.8f,2.2f,5,7,1.6f), S("Szarańczak",205,29,2.7f,1.25f,1.4f,0,0,true), S("Matka Roju",620,34,1.9f,1.2f,1.5f,0,1.2f),
            S("Skoczek",140,18,2.75f,.8f,1), S("Kolczak",92,17,1.95f,1.3f,6.2f,15), S("Rozpruwacz",400,34,1.9f,1.35f,1.25f,0,.7f) },
        // The Net: people heal, machines do not, but machines can be joined together.
        new[]{ S("Podłączony",128,14,1.95f,.9f,1), S("Nadajnik",72,12,1.85f,1.1f,5.8f,13), S("Tłocznik",380,22,1.5f,1.5f,1.15f,0,0,false,1),
            S("Miotacz",110,30,1.45f,2.6f,6.6f,7,1.5f), S("Oko",195,27,2.5f,1.3f,2.2f,10,0,true), S("Nadzorca",430,29,1.85f,1.1f,5,12,.8f),
            S("Blaszak",185,17,1.75f,.95f,1.05f,0,0,false,1), S("Automat",105,8,1.7f,.6f,5.6f,14), S("Kolos",400,40,1.35f,1.6f,1.8f,0,1.2f,false,2) },
        // The Headhunters: few and fragile, but quick and far-reaching.
        new[]{ S("Tropiciel",118,16,2.6f,.85f,1), S("Łucznik",70,15,1.95f,1.15f,7,14), S("Kat",290,32,1.85f,1.35f,1.2f),
            S("Zaklinacz",60,29,1.85f,2.2f,5.4f,7,1.5f), S("Nocny Łowca",205,31,2.8f,1.25f,1.4f,0,0,true), S("Pan Łowów",420,31,2.2f,1,5.6f,14,.5f),
            S("Cichy strzelec",74,23,1.95f,1.7f,7.8f,18), S("Wilczy jeździec",165,20,3.1f,.9f,1.1f), S("Strażnik kniei",900,36,2.2f,1.3f,1.7f,0,1.4f,false,2) },
        // The Bodiless in full body. The stage of manifestation scales health and attack.
        new[]{ S("Łaknący",112,15,2,.9f,1), S("Szepczący",72,13,1.85f,1.15f,5.8f,11), S("Bezkształtny",330,27,1.6f,1.5f,1.3f),
            S("Śniący",60,29,1.8f,2.2f,5,7,1.6f), S("Płaszcznik",215,29,2.5f,1.35f,1.6f,0,0,true), S("Prastary z Pustki",900,38,0,1.6f,12,13,1.2f),
            S("Marionetkarz",95,18,1.75f,2.2f,5,7), S("Bestia spoza świata",330,34,2.1f,1.4f,1.4f,0,1) },
        // The Paladins of Dawn: every blow may shine and heal.
        new[]{ S("Giermek",140,12,1.95f,.7f,1), S("Oszczepniczka",80,17,1.85f,1.5f,5.4f,12), S("Brat Młotnik",345,32,1.6f,1.7f,1.25f),
            S("Kantorka",64,27,1.8f,2.2f,4.6f,8,1.6f), S("Witrażowy Lew",245,30,2.5f,1.3f,1.4f,0,0,true), S("Brat Seweryn",640,31,1.8f,1.1f,1.3f,0,.8f,false,2) },
        // The Moon Elves: thirty points of mana each, and plain soldiers without it.
        new[]{ S("Strażnik Księżyca",118,14,2,.9f,1.1f), S("Łuczniczka",66,10,1.95f,1.1f,6.2f,14), S("Rycerz Półksiężyca",300,26,1.7f,1.45f,1.7f),
            S("Tkaczka Gwiazd",58,28,1.8f,2.1f,5.4f,9,.8f), S("Srebrna Sowa",215,28,2.6f,1.3f,1.4f,0,0,true), S("Nalia",380,17,1.9f,1.1f,5.4f,12) },
    };
    // Health and attack of the soldiers in percent, found by playing thousands of matches against all other races.
    // Heroes, castles and barracks keep their own numbers.
    static readonly int[] strength={ 102,87,85,92,116,110 };
    // Called once by UnitStats.Defaults. Unused places keep an empty profile, so numbers never move.
    public static UnitStats[] Extend(UnitStats[] old)
    {
        var all=new List<UnitStats>(old);
        for(int r=0;r<bodies.Length;r++)
            for(int i=0;i<Block;i++) all.Add(i<bodies[r].Length ? i==HeroForm ? bodies[r][i].Copy() : bodies[r][i].Scaled(strength[r],strength[r]) : new UnitStats { label="–",maxHp=1,attackInterval=1,range=1,detection=1 });
        return all.ToArray();
    }
    public static readonly int[] growHp={ 150,105,100,215,155,95 }, growDamage={ 8,8,9,9,8,6 };
    public static UnitStats HeroStats(Race race) => bodies[(int)race-(int)Race.Swarm][HeroForm].Copy();
}

// Numbers of the new races kept by a single soldier.
public partial class Fighter
{
    public const int NewModels=MakerModels+8;
    // The body inside the block of the race, -1 for an ordinary soldier of its kind.
    public int form=-1;
    public int NewForm => kind==Hero.Kind ? patron ? Kin.AltHero : Kin.HeroForm : form>=0 ? form : kind;
    int NewModel => NewModels+Kin.Offset(race)+NewForm;
    public bool Is(Race r,int f) => race==r && form==f;
    // A hero from the shop instead of the free one.
    public bool patron;
    // Percent of projectile damage lost on a cloak, and of all blows that pass through.
    public int cloak, evade;
    internal int dodge;
    // Permanent armor gained during the fight.
    public int hard;
    // Seconds of slower attacks.
    public float dull;
}

public partial class Battle
{
    public const int NewStats=IdolStats+1;
    public static int Stat(Race race,int form) => NewStats+Kin.Offset(race)+form;
    Random luck=new Random(29);
    bool Lucky(int percent) => luck.Next(100)<percent;
    bool newcomers;
    public bool Is(int team,Race race) => team>=0 && team<Sides && races[team]==race;

    void ResetKin()
    {
        luck=new Random(29);
        newborn.Clear();
        newcomers=false;
        for(int t=0;t<Sides;t++) newcomers|=Kin.New(races[t]);
        if(economies==null) newcomers=false;
        ResetSwarm();
        ResetNet();
        ResetHunters();
        ResetVoid();
    }
    void ForgetKin()
    {
        newborn.Clear();
        ForgetHunters();
    }

    // How many of the two weakest kinds march in a wave.
    int NewFootmen(int t)
    {
        int more=Kin.ArtOf(races[t],0,economies[t].Skill(0))==Kin.Art.More ? 1 : 0;
        return (races[t]==Race.Hunters ? 2 : races[t]==Race.Bodiless || races[t]==Race.Swarm ? 4 : 3)+more+(magic[t].Has(Perk.LongRank) ? 1 : 0);
    }
    int Archers(int t) => races[t]==Race.Swarm ? 1 : 2;

    // Everything that happens to a fresh soldier of a new race after its profile is known.
    void Breathe(Fighter u)
    {
        if(!newcomers || !Kin.New(u.race)) return;
        switch(u.race)
        {
            case Race.Swarm: Hatch(u); break;
            case Race.Hunters: Dress(u); break;
            case Race.Bodiless: Shape(u,true); break;
            case Race.Paladins: if(u.kind==0 && Has(u.team,Perk.LongRank)) Resize(u,LongRankHealth,100); break;
            case Race.Moon: Fill(u); break;
        }
    }
    // New profile in percent of the current one. Health keeps its share.
    static void Resize(Fighter u,int health,int attack)
    {
        int max=u.stats.maxHp;
        u.stats=u.stats.Scaled(health,attack);
        u.hp=Math.Max(1,(int)((long)u.hp*u.stats.maxHp/max));
    }

    // Soldiers born during a tick wait here until the list of units is free.
    readonly List<Fighter> newborn=new List<Fighter>();
    void Deliver()
    {
        foreach(var f in newborn)
        {
            if(!Alive(f.team)) continue;
            int n=0;
            foreach(var u in units) if(u.team==f.team && u.lane==f.lane) n++;
            if(n<TeamLimit) units.Add(f);
        }
        newborn.Clear();
    }
    // A body at a chosen place that follows the road of the given line, or of another soldier.
    Fighter Bear(int t,int form,int kind,int l,float x,float z,Fighter path=null,UnitStats profile=null)
    {
        profile=profile ?? Troops(t)[Stat(races[t],form)];
        var f=new Fighter { id=++nextId,team=t,race=races[t],kind=kind,form=form,stats=profile,hp=profile.maxHp,perk=magic[t].Choice,extra=magic[t].Second,
            attacker=four ? t : 1-t,mana=kind==3 ? 30 : 0,x=x,z=z };
        Lead(f,path,l);
        Equip(f);
        Breathe(f);
        return f;
    }
    void Lead(Fighter f,Fighter path,int l)
    {
        if(path!=null) { f.lane=path.lane; f.dest=path.dest; f.entry=path.entry; f.viaCenter=path.viaCenter; return; }
        f.lane=l;
        f.viaCenter=false;
        if(four) { f.dest=Destination(f.team,l); f.entry=2-l; f.viaCenter=l==1 && Distance2(f,HomeX(f.team),HomeZ(f.team))<400; }
        else { f.dest=1-f.team; f.entry=l; }
    }
    // The line of side t on which this enemy walks, or on which his castle stands.
    int Front(int t,Fighter v)
    {
        if(arena!=null) return v.lane;
        if(!four) return 0;
        if(v.team<4 && v.dest==t) return Math.Max(0,Math.Min(2,v.entry));
        return v.team<4 && v.team!=t ? (v.team-t+3)%4 : 1;
    }

    // Before planning, every tick.
    void Wonders()
    {
        if(!newcomers) return;
        Breed();
        Weave();
        Hunt();
        Dream();
        Shine();
    }
    // Called for every fallen soldier.
    void Pass(Fighter u)
    {
        if(!newcomers) return;
        Devour(u);
        if(u.team<Sides) { Dismantle(u); Scatter(u); }
        Trophies(u);
        Swallow(u);
    }
    // Changes the strength of one blow at the moment of the attack.
    int Fierce(Fighter u,Fighter target,int damage,ref Omen omen)
    {
        if(!newcomers || !Kin.New(u.race)) return damage;
        switch(u.race)
        {
            case Race.Net: return target==null && u.cores!=null ? damage*(100+ColossusSiege*u.cores[1])/100 : damage;
            case Race.Hunters: return Chase(u,target,damage);
            case Race.Paladins: return Flare(u,target,damage,ref omen);
            case Race.Moon: return Moonlight(u,target,damage,ref omen);
            default: return damage;
        }
    }
    // Additional marks of a blow: it ignores armor, goes through, jumps to others or splits.
    struct Omen { public bool sunder, pierce, astral; public int chain; }
    // The charge of a mage that every older race keeps. New casters use their own rules.
    static bool Empowers(Fighter u) => !Kin.New(u.race) || u.race==Race.Swarm || u.race==Race.Hunters || u.race==Race.Bodiless || u.race==Race.Paladins;
}
