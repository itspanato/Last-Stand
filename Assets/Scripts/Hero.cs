// One progression record per side. The body is replaced on every summon.
public sealed class Hero
{
    public const int Kind=5, MaxLevel=8, BannerLevel=11, ReturnSeconds=15, BannerReturn=10;
    public Fighter Body { get; internal set; }
    public int Level { get; private set; } = 1;
    public int Xp { get; private set; }
    public int Limit { get; internal set; } = MaxLevel;
    public int Required => Level==Limit ? 0 : 8+12*Level;
    public int Price => paired ? Recruited ? 40 : 75 : Recruited ? 60 : 120;
    readonly bool paired;
    public bool Recruited { get; internal set; }
    internal int ready;
    public readonly UnitStats Stats=new UnitStats {
        label="Strażnik",maxHp=325,damage=28,moveSpeed=1.95f,attackInterval=.8f,splash=.8f,
        range=5.8f,detection=7,projectileSpeed=14
    };

    int growHp=80, growDamage=9;
    // Bonus of an arena side: percent of health and damage, also for every next level.
    internal void Scale(int percent)
    {
        Stats.maxHp=Stats.maxHp*percent/100;
        Stats.damage=Stats.damage*percent/100;
        growHp=growHp*percent/100;
        growDamage=growDamage*percent/100;
    }
    public Hero(Race race=Race.Humans,bool twin=false,Champion pick=null)
    {
        if(race==Race.Demons)
        {
            // Two cheaper heroes: the executioner in the first row and the witch behind him.
            paired=true;
            Stats=twin ?
                new UnitStats { label="Nerga",maxHp=225,damage=23,moveSpeed=1.95f,attackInterval=1.1f,range=5.6f,detection=7,projectileSpeed=11 } :
                new UnitStats { label="Azar",maxHp=460,damage=32,moveSpeed=1.95f,attackInterval=1.1f,range=1.3f,detection=6,splash=.8f };
            growHp=twin ? 60 : 122;
            growDamage=twin ? 8 : 7;
        }
        if(race==Race.Stones)
        {
            // The Heart of the Circle does not fight. It shares auras and pulses at everyone around.
            Stats=new UnitStats { label="Serce Kręgu",maxHp=720,damage=32,moveSpeed=1.75f,attackInterval=1.6f,range=3.4f,detection=6 };
            growHp=178;
            growDamage=10;
        }
        if(race==Race.Undead)
        {
            // The bell-ringer swings his bell at everyone around and wakes the bones near him.
            Stats=new UnitStats { label="Dzwonnik",maxHp=500,damage=34,moveSpeed=1.85f,attackInterval=1.4f,range=1.5f,detection=6,splash=1.4f };
            growHp=125;
            growDamage=9;
        }
        if(race==Race.Makers)
        {
            // Mother Rivet stays behind her prototype, shoots rivets and mends it on the way.
            Stats=new UnitStats { label="Matka Nit",maxHp=400,damage=25,moveSpeed=1.85f,attackInterval=.95f,range=5,detection=6.5f,projectileSpeed=13,splash=.6f };
            growHp=100;
            growDamage=8;
        }
        if(race==Race.Fungi)
        {
            // King Bolete fights in the first row and strikes everyone around his target.
            Stats=new UnitStats { label="Król Borowik",maxHp=720,damage=32,moveSpeed=1.95f,attackInterval=1.2f,
                range=1.3f,detection=6,splash=1.3f };
            growHp=195;
            growDamage=8;
        }
        if(Kin.New(race))
        {
            Stats=Kin.HeroStats(race);
            growHp=Kin.growHp[(int)race-(int)Race.Swarm];
            growDamage=Kin.growDamage[(int)race-(int)Race.Swarm];
        }
        if(pick?.stats==null) return;
        // Levels change the numbers, so every match works on its own copy.
        Stats=pick.stats.Copy();
        growHp=pick.growHp;
        growDamage=pick.growDamage;
    }

    internal void Gain()
    {
        if(Level>=Limit || ++Xp<Required) return;
        Xp=0;
        Rise();
        Body.hp+=growHp;
    }

    // One level up, also before the hero first enters the field.
    internal void Rise()
    {
        Level++;
        Stats.maxHp+=growHp;
        Stats.damage+=growDamage;
        if(Level%2==0) Stats.armor++;
    }
}

public partial class Battle
{
    public readonly Hero[] heroes=new Hero[8];
    // The second hero of the pair stands four places further. Other races have none.
    public int ReturnIn(int team,bool twin=false) => System.Math.Max(0,(heroes[team+(twin ? 4 : 0)].ready-ticks+29)/30);

    public int ReturnDelay(int team) => Races.Heroic(magic[team].Choice) || Races.Heroic(magic[team].Second) ? Hero.BannerReturn : Hero.ReturnSeconds;

    public bool CanSummon(int team,int line,bool twin=false)
    {
        if(economies==null || Ended || team<0 || team>=Sides || !Alive(team) ||
           line<0 || line>=Lanes || twin && heroes[team+4]==null || heroes[team+(twin ? 4 : 0)].Body!=null || ReturnIn(team,twin)>0) return false;
        int n=0;
        foreach(var f in units) if(f.team==team && f.lane==line) n++;
        return n<TeamLimit;
    }

    public bool Summon(int team,int line,bool twin=false)
    {
        if(!CanSummon(team,line,twin)) return false;
        var h=heroes[team+(twin ? 4 : 0)];
        if(!economies[team].Spend(h.Price)) return false;
        var f=new Fighter {
            id=++nextId,team=team,race=races[team],perk=magic[team].Choice,extra=magic[team].Second,kind=Hero.Kind,twin=twin,stats=h.Stats,hp=h.Stats.maxHp,
            x=team==0?-12:12
        };
        Equip(f);
        if(Open) Deploy(f,line,true);
        if(Kin.New(races[team]))
        {
            f.form=Kin.HeroForm;
            f.patron=team==0 && !champion.Free;
            Breathe(f);
            Root(f);
        }
        h.Body=f;
        h.Recruited=true;
        units.Add(f);
        return true;
    }

    // The player points the hero to another line. He runs home first, without stopping for a fight.
    public const float RecallHaste=1.35f;
    public bool CanOrder(int team,int line,bool twin=false)
    {
        if(!Open || Ended || team<0 || team>=Sides || line<0 || line>=Lanes || Off("linia")) return false;
        var f=heroes[team+(twin ? 4 : 0)]?.Body;
        return f!=null && f.hp>0 && !f.rooted && f.lane!=line;
    }
    public bool Order(int team,int line,bool twin=false)
    {
        if(!CanOrder(team,line,twin)) return false;
        var f=heroes[team+(twin ? 4 : 0)].Body;
        f.lane=line;
        f.dest=arena!=null ? 1-team : Destination(team,line);
        f.entry=arena!=null ? line : 2-line;
        f.viaCenter=four && line==1;
        f.recall=!AtHome(f);
        return true;
    }

    // Resolve rewards before moving any survivors. A lethal hit cannot be undone by a level.
    void HeroRewards()
    {
        foreach(var f in units)
        {
            if(f.hp>f.incoming || Resist(f)) continue;
            if(f.kind==Hero.Kind)
            {
                var h=HeroOf(f);
                h.Body=null;
                h.ready=ticks+ReturnDelay(f.team)*30;
            }
            if(f.attacker==f.team || f.Worthless || f.attacker==Wild) continue;
            for(int i=f.attacker;i<8;i+=4)
            {
                var winner=heroes[i];
                var hero=winner?.Body;
                if(hero!=null && hero.hp>hero.incoming && Distance2(hero,f.x,f.z)<=81)
                    winner.Gain();
                else if(hero!=null && hero.rooted && hero.hp>hero.incoming && f.id%2==0) winner.Gain();
            }
        }
    }
}
