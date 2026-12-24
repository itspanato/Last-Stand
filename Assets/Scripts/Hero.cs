// One progression record per side. The body is replaced on every summon.
public sealed class Hero
{
    public const int Kind=5, MaxLevel=8, BannerLevel=11, ReturnSeconds=15, BannerReturn=10;
    public Fighter Body { get; internal set; }
    public int Level { get; private set; } = 1;
    public int Xp { get; private set; }
    public int Limit { get; internal set; } = MaxLevel;
    public int Required => Level==Limit ? 0 : 8+12*Level;
    public int Price => Recruited ? 60 : 120;
    public bool Recruited { get; internal set; }
    internal int ready;
    public readonly UnitStats Stats=new UnitStats {
        label="Strażnik",maxHp=160,damage=13,moveSpeed=1.95f,attackInterval=1,
        range=5.8f,detection=7,projectileSpeed=14
    };

    readonly int growHp=60, growDamage=6;
    public Hero(Race race=Race.Humans)
    {
        if(race==Race.Stones)
        {
            // The Heart of the Circle does not fight. It shares auras and pulses at everyone around.
            Stats=new UnitStats { label="Serce Kręgu",maxHp=260,damage=12,moveSpeed=1.75f,attackInterval=2.4f,range=3,detection=6 };
            growHp=75;
            growDamage=4;
        }
        if(race!=Race.Fungi) return;
        // King Bolete fights in the first row and strikes everyone around his target.
        Stats=new UnitStats { label="Król Borowik",maxHp=260,damage=20,moveSpeed=1.95f,attackInterval=1.2f,
            range=1.3f,detection=6,splash=1.3f };
        growHp=85;
        growDamage=6;
    }

    internal void Gain()
    {
        if(Level>=Limit || ++Xp<Required) return;
        Xp=0;
        Level++;
        Stats.maxHp+=growHp;
        Body.hp+=growHp;
        Stats.damage+=growDamage;
        if(Level%2==0) Stats.armor++;
    }
}

public partial class Battle
{
    public readonly Hero[] heroes=new Hero[4];
    public int ReturnIn(int team) => System.Math.Max(0,(heroes[team].ready-ticks+29)/30);

    public int ReturnDelay(int team) => Races.Slot(magic[team].Choice)==Perk.Banner ? Hero.BannerReturn : Hero.ReturnSeconds;

    public bool CanSummon(int team,int line)
    {
        if(economies==null || Ended || team<0 || team>=Sides || hp[team]<=0 ||
           line<0 || line>=Lanes || heroes[team].Body!=null || ReturnIn(team)>0) return false;
        int n=0;
        foreach(var f in units) if(f.team==team && f.lane==line) n++;
        return n<TeamLimit;
    }

    public bool Summon(int team,int line)
    {
        if(!CanSummon(team,line)) return false;
        var h=heroes[team];
        if(!economies[team].Spend(h.Price)) return false;
        var f=new Fighter {
            id=++nextId,team=team,race=races[team],perk=magic[team].Choice,kind=Hero.Kind,stats=h.Stats,hp=h.Stats.maxHp,
            x=team==0?-12:12
        };
        Equip(f);
        if(four) Deploy(f,line,true);
        h.Body=f;
        h.Recruited=true;
        units.Add(f);
        return true;
    }

    // Resolve rewards before moving any survivors. A lethal hit cannot be undone by a level.
    void HeroRewards()
    {
        foreach(var f in units)
        {
            if(f.hp>f.incoming) continue;
            if(f.kind==Hero.Kind)
            {
                var h=heroes[f.team];
                h.Body=null;
                h.ready=ticks+ReturnDelay(f.team)*30;
            }
            if(f.attacker==f.team || f.sprout) continue;
            var winner=heroes[f.attacker];
            var hero=winner.Body;
            if(hero!=null && hero.hp>hero.incoming && Distance2(hero,f.x,f.z)<=81)
                winner.Gain();
        }
    }
}
