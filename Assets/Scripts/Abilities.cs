using System;

// Perks in the order shown on the selection screen: six for each race.
public enum Perk { None, Order, Crossbows, Priests, Halberds, Camps, Banner, Stumps, Morels, Deathcaps, Puffballs, Rings, Court,
    Dolmens, Resonators, Dimmers, Lodestones, Menhirs, Heart,
    Gates, Harvest, Summoner, Pact, Creep, Twins,
    Colossi, Knell, Liches, Wardens, Crypts, Ringer,
    Trinity, Stolen, Twitch, Fanatics, Spoils, Guinea,
    Leapers, Spikes, Rippers, Plenty, LivingSlime, Instinct,
    Tinmen, Automata, Progress, SpareCore, SharedLink, Welding,
    Raven, SilentBows, WolfTrack, OldOak, Blades, GreatHunt,
    Puppeteers, DeepUrns, HungryVoid, LongDream, ThinVeil, BeastHerd,
    CommonPrayer, DawnTrial, LastOath, LongRank, SunSpear, GateBreakers,
    FullMoon, SilverMirrors, TwinStars, NewMoon, Tide, FallingStars }
public enum Spell { Rally, Heal }

public sealed class Magic
{
    public Perk Choice { get; internal set; }
    // Chosen halfway through the match from the remaining perks of the race.
    public Perk Second { get; internal set; }
    public bool Has(Perk perk) => perk!=Perk.None && (Choice==perk || Second==perk);
    public int Mana { get; internal set; } = 60;
    public int Regen => 2;
    public int Casts { get; internal set; }
    public int LastLane { get; internal set; }
    public Spell LastSpell { get; internal set; }
    public int LastTime { get; internal set; }
    internal readonly int[] ready=new int[2];
    public static int Cost(Spell spell) => spell==Spell.Rally ? 40 : 50;
}

public partial class Battle
{
    public readonly Magic[] magic = new Magic[4];
    public bool Choosing => economies!=null && magic[0].Choice==Perk.None && ticks==0;

    public const float BannerRadius=6;
    // Camps exist only on the four-sided map, and three idols need more than one line.
    public bool Available(Perk perk) => (!Races.WarCamps(perk) || four) && (perk!=Perk.Trinity || Lanes>1);

    public bool Choose(int team,Perk perk)
    {
        if(economies==null || ticks!=0 || team<0 || team>=Sides || perk<=Perk.None || perk>Perk.FallingStars || Races.Of(perk)!=races[team] ||
           !Available(perk) || magic[team].Choice!=Perk.None) return false;
        magic[team].Choice=economies[team].perk=perk;
        var slot=Races.Slot(perk);
        Embrace(team,perk);
        foreach(var f in units) if(f.team==team) f.perk=perk;
        if(slot<Perk.Banner)
        {
            // The opening wave is already on the board, so send it again with the new troops.
            units.RemoveAll(f => f.team==team);
            ApplyUpgrades(team);
            for(int l=0;l<Lanes;l++) Spawn(team,false,l,true);
        }
        if(arena!=null && arena.sides[team].champion)
        {
            // The arena can give a hero who stands ready at no cost.
            economies[team].Refund(heroes[team].Price);
            Summon(team,Lanes/2);
        }
        return true;
    }

    // Lasting effects that do not depend on when the perk was chosen.
    void Embrace(int team,Perk perk)
    {
        if(Races.WarCamps(perk)) economies[team].Muster();
        if(!Races.Heroic(perk)) return;
        foreach(int i in new[]{ team,team+4 })
        {
            var hero=heroes[i];
            if(hero==null) continue;
            hero.Limit=Hero.BannerLevel;
            if(perk==Perk.Twins) while(hero.Level<TwinStart) hero.Rise();
        }
    }

    // Halfway through the match every side picks one more perk. Troops already in the field stay as they are.
    public const int SecondPerkTime=360;
    public bool CanChooseSecond(int team) => economies!=null && !Ended && team>=0 && team<Sides && Alive(team) && !Off("perk") &&
        Age>=SecondPerkTime && magic[team].Choice!=Perk.None && magic[team].Second==Perk.None;
    public bool ChooseSecond(int team,Perk perk)
    {
        if(!CanChooseSecond(team) || perk<=Perk.None || perk>Perk.FallingStars || Races.Of(perk)!=races[team] ||
           perk==magic[team].Choice || !Available(perk)) return false;
        magic[team].Second=economies[team].extra=perk;
        Embrace(team,perk);
        for(int i=team;i<8;i+=4) if(heroes[i]?.Body!=null) heroes[i].Body.extra=perk;
        ApplyUpgrades(team);
        return true;
    }
    public bool WarCamps(int team) => Races.WarCamps(magic[team].Choice) || Races.WarCamps(magic[team].Second);

    // A priest picks the most wounded ally in reach and heals everyone around that spot.
    // Mana limits healing, while attacks keep their own rhythm.
    public const int Mending=30, MendCost=10;
    public const float MendRadius=2;
    void Mend(Fighter priest)
    {
        Fighter target=null;
        int worst=9;
        float reach=priest.stats.range*priest.stats.range;
        foreach(var f in units)
        {
            int missing=Wound(priest,f);
            if(missing<=worst || Distance2(f,priest.x,priest.z)>reach) continue;
            worst=missing;
            target=f;
        }
        if(target==null) return;
        priest.mana-=MendCost;
        priest.attack=1;
        int heal=Mending+priest.bonus;
        foreach(var f in units)
            if(Wound(priest,f)>0 && Distance2(f,target.x,target.z)<=MendRadius*MendRadius) f.mending+=heal;
    }

    // Healing already on its way counts, so two priests do not waste it on one soldier.
    static int Wound(Fighter priest,Fighter f) =>
        f.team!=priest.team || f.hp<=0 || f.Priest ? 0 : f.stats.maxHp-f.hp-f.mending;

    // The aura grows with the hero: +1 at the start, +6 at level 11.
    public int BannerPower(int t) => 1+heroes[t].Level/2;

    // Fixed for a whole tick, so attack order cannot change who is covered.
    void RaiseBanners()
    {
        foreach(var f in units)
        {
            var hero=f.team<Sides && magic[f.team].Has(Perk.Banner) && f.kind!=Hero.Kind ? heroes[f.team].Body : null;
            f.banner=hero!=null && hero.hp>0 && Distance2(f,hero.x,hero.z)<=BannerRadius*BannerRadius ? BannerPower(f.team) : 0;
        }
    }

    public int SpellWait(int team,Spell spell) =>
        Math.Max(0,(magic[team].ready[(int)spell]-ticks+29)/30);

    static bool Eligible(Fighter f,int team,int line,Spell spell) =>
        f.team==team && f.lane==line && f.hp>0 &&
        (spell==Spell.Heal ? f.hp<f.stats.maxHp || f.Has(Perk.Tide) && f.moon<f.moonMax : f.buff<=0);

    public int Targets(int team,int line,Spell spell)
    {
        int n=0;
        foreach(var f in units) if(Eligible(f,team,line,spell)) n++;
        if(spell==Spell.Heal) foreach(var s in spores) if(s.team==team && s.lane==line) n++;
        return n;
    }

    public bool Cast(int team,int line,Spell spell)
    {
        if(economies==null || Ended || team<0 || team>=Sides || !Alive(team) ||
           line<0 || line>=Lanes || (spell!=Spell.Rally && spell!=Spell.Heal)) return false;
        var m=magic[team];
        int cost=Magic.Cost(spell);
        if(m.Choice==Perk.None || m.Mana<cost || SpellWait(team,spell)>0 ||
           Targets(team,line,spell)==0) return false;
        m.Mana-=cost;
        m.ready[(int)spell]=ticks+30*(spell==Spell.Heal?15:12);
        m.Casts++;
        m.LastLane=line;
        m.LastSpell=spell;
        m.LastTime=ticks/30;
        foreach(var f in units)
        {
            if(!Eligible(f,team,line,spell)) continue;
            if(spell==Spell.Rally) f.buff=8;
            else
            {
                f.hp=Math.Min(f.stats.maxHp,f.hp+40);
                if(Has(team,Perk.Tide)) Drink(f,TideMana);
                f.healFlash=1;
            }
        }
        // Healing makes every spore on the line grow at once.
        if(spell==Spell.Heal) foreach(var s in spores) if(s.team==team && s.lane==line) s.age=SporeTime;
        return true;
    }

    void Regenerate()
    {
        for(int t=0;t<Sides;t++)
            if(Alive(t)) magic[t].Mana=Math.Min(100,magic[t].Mana+magic[t].Regen);
        foreach(var f in units)
            if(f.kind==3 && f.race!=Race.Moon) f.mana=Math.Min(30,f.mana+3);
    }

    // Evaluate the benefit on each front independently of gold purchases.
    void AutoCast(int t)
    {
        if(!Alive(t) || Ended) return;
        AutoWard(t);
        int heal=-1,rally=-1,bestHeal=59,bestAttack=2;
        for(int l=0;l<Lanes;l++)
        {
            int recover=0,attack=0;
            foreach(var f in units)
            {
                if(f.team!=t || f.lane!=l) continue;
                recover+=Math.Min(40,f.stats.maxHp-f.hp);
                if(f.buff<=0 && f.targetId!=-1 && f.cooldown>0) attack++;
            }
            foreach(var s in spores) if(s.team==t && s.lane==l) recover+=30;
            if(recover>bestHeal) { bestHeal=recover; heal=l; }
            if(attack>bestAttack) { bestAttack=attack; rally=l; }
        }
        if(heal>=0 && Cast(t,heal,Spell.Heal)) return;
        if(rally>=0) Cast(t,rally,Spell.Rally);
    }
}
