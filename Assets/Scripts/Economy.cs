public enum Opening { Market, Army, Research }
public enum Upgrade { Market, Barracks, Melee, Ranged, Magic, Armor, Walls, Guards, Spores, Sprouts, Mycelium, Regrowth,
    Rage, Ward, Haste, Life, Depth, Reach, Portal, Raise, Bell, Idol,
    Evolve, Slime, Link, Tracks, Manifest, Souls, Glare, Well, Rest }

public sealed class Economy
{
    public const int StartGold=150, MaxBarracks=4, MaxMarket=3, PerkLevels=2;
    static readonly int[] incomes={ 5, 7, 10, 14 }, marketCosts={ 120, 210, 350 };
    static readonly int[] barracksCosts={ 150, 300, 500 };

    public readonly RaceTree tree;
    public Economy(Race race=Race.Humans) 
    {
        tree=RaceTree.Of(race);
        demons=race==Race.Demons;
    }
    readonly bool demons;

    public int Gold { get; private set; }
    public int Market { get; private set; }
    readonly int[] levels = new int[4], tech = new int[RaceTree.Upgrades], skills = new int[5];
    internal Perk perk, extra;
    public int Barracks => levels[0];
    public int Level(int lane) => levels[lane];
    public int Tech(Upgrade item) => tech[(int)item];
    public int Armor => Tech(Upgrade.Armor);
    public int Walls => Tech(Upgrade.Walls);
    // Every perk lifts the limit of the branch it belongs to. The banner does it for the hero.
    public int Limit(Upgrade item)
    {
        if(item==Upgrade.Market) return MaxMarket;
        if(item==Upgrade.Barracks) return MaxBarracks;
        int i=tree.Find(item);
        return i<0 ? 0 : System.Math.Min(tree.techs[i].costs.Length,
            tree.techs[i].limit+(tree.Branch(perk)==item ? PerkLevels : 0)+(tree.Branch(extra)==item ? PerkLevels : 0));
    }
    // Learned abilities of a unit kind: 1 the first, 2 the second, 3 both where the race allows it.
    public int Skill(int kind) => skills[kind];
    public int SkillPrice => Bargain(tree.skillCost);
    // Blood Pact lowers every price, a step of the ladder raises it for the player.
    internal int Markup;
    int Bargain(int cost)
    {
        if(perk==Perk.Pact || extra==Perk.Pact) cost=(cost*(100-Battle.PactDiscount)/100+4)/5*5;
        return Markup==0 ? cost : (cost*(100+Markup)+250)/500*5;
    }
    public bool CanTrain(int kind,int choice) => skills[kind]==0 || tree.bothSkills && (skills[kind]&choice)==0;
    internal bool Train(int kind,int choice)
    {
        if(!CanTrain(kind,choice) || !Spend(SkillPrice)) return false;
        skills[kind]|=choice;
        return true;
    }
    // Humans peak late: every finished technology strengthens the entire army.
    public int Mastery
    {
        get
        {
            int n=0;
            foreach(var t in tree.techs) if(t.item!=Upgrade.Guards && Tech(t.item)>=t.limit) n++;
            return n;
        }
    }

    public int Income => IncomeAt(Market)-(demons ? 1 : 0)+extraIncome;
    // Bonuses of an arena side. Last Stand always starts without them.
    int extraIncome;
    internal void Grant(int gold,int income,int barracks)
    {
        Gold+=gold;
        extraIncome=income;
        for(int l=0;l<levels.Length;l++) levels[l]=barracks;
    }
    // Help for a race that struggles on this map, see MapAids.
    internal void Aid(int gold) => Gold+=gold;
    public static int IncomeAt(int level) => incomes[level];

    // Expects Fighter.Model. Heroes grow through levels only. The priest's bonus
    // also raises healing.
    public int Bonus(int model)
    {
        if(model>=Fighter.NewModels) return Kin.Bonus(model,this);
        switch(model)
        {
            case 1: return 2*Tech(Upgrade.Ranged);
            case Hero.Kind+3: return 3*Tech(Upgrade.Ranged);
            case 3: return 5*Tech(Upgrade.Magic);
            case Hero.Kind+4: return 4*Tech(Upgrade.Magic);
            case 2:
            case Hero.Kind+2:
            case Battle.Griffin: return 3*Tech(Upgrade.Melee);
            case Hero.Kind: return 0;
            // The stones grow through auras only.
            case int stone when stone>=Fighter.StoneModels && stone<Fighter.DemonModels: return 0;
            // The mushroom folk, in the order of Fighter.Model.
            case 11: return 2*Tech(Upgrade.Ranged);
            case 14: return 3*Tech(Upgrade.Ranged);
            case 18: return 3*Tech(Upgrade.Ranged);
            case 13:
            case 19: return 3*Tech(Upgrade.Magic);
            case 12: return 3*Tech(Upgrade.Melee);
            case 17: return 4*Tech(Upgrade.Melee);
            case 15: return 0;
            // Demons share one attack upgrade. Only the warlock and the summoner study magic.
            case Fighter.DemonModels+3: return 5*Tech(Upgrade.Magic);
            case Fighter.DemonModels+7: return 4*Tech(Upgrade.Magic);
            case Fighter.DemonModels+2:
            case Fighter.DemonModels+4: return 3*Tech(Upgrade.Melee);
            case Fighter.DemonModels+8: return 4*Tech(Upgrade.Melee);
            // The undead: one line for every weapon of bone, another for necromancers and the raised.
            case Fighter.UndeadModels+2:
            case Fighter.UndeadModels+4:
            case Fighter.UndeadModels+6: return 3*Tech(Upgrade.Melee);
            case Fighter.UndeadModels+3:
            case Fighter.UndeadModels+7: return 4*Tech(Upgrade.Raise);
            case Fighter.UndeadModels+8: return Tech(Upgrade.Melee);
            // The Godmakers: tools for everyone, plans for the preachers. The prototype has an upgrade of its own.
            case Fighter.MakerModels+2:
            case Fighter.MakerModels+4:
            case Fighter.MakerModels+6: return 3*Tech(Upgrade.Melee);
            case Fighter.MakerModels+3: return 4*Tech(Upgrade.Magic);
            case Fighter.MakerModels+7: return 0;
            case Fighter.UndeadModels+9:
            case Fighter.BeastModel: return 4*Tech(Upgrade.Melee);
            default: return 2*Tech(Upgrade.Melee);
        }
    }

    internal void Reset()
    {
        Gold = StartGold;
        Earned = 0;
        Market = 0;
        LootTime = -100;
        extraIncome = 0;
        for(int l=0;l<levels.Length;l++) levels[l]=1;
        System.Array.Clear(tech,0,tech.Length);
        System.Array.Clear(skills,0,skills.Length);
        perk = extra = Perk.None;
    }

    // Camps start with the first reinforcement level.
    internal void Muster() => tech[(int)Upgrade.Guards]=System.Math.Max(1,Tech(Upgrade.Guards));

    internal bool Spend(int cost)
    {
        if (cost <= 0 || Gold < cost) return false;
        Gold -= cost;
        return true;
    }

    // Everything earned so far, spent or not. It decides who currently leads.
    public int Earned { get; private set; }
    void Earn(int gold)
    {
        Gold += gold;
        Earned += gold;
    }
    // The prize for the monster counts as earned gold, a returned payment does not.
    internal void Prize(int gold) => Earn(gold);
    internal void Refund(int gold) => Gold+=gold;
    internal void CampIncome(int gold) => Earn(gold);
    // The latest demolition stays readable on the wallet bar for a few seconds.
    public int Loot { get; private set; }
    public float LootTime { get; private set; } = -100;
    internal void Capture(int gold,float time)
    {
        if(demons) gold=gold*3/2;
        Earn(gold);
        Loot = gold;
        LootTime = time;
    }
    // Demons live from plunder: a poorer castle, but twice the gold for the fallen and half more for buildings.
    // Stone has no blood, so its soldiers pay them the usual price.
    internal void PayIncome() => Earn(Income);
    internal void Reward(int kind,int times=1,bool stone=false) =>
        Earn((kind < 2 ? 1 : kind == Battle.Griffin ? 3 : 2) * times * (demons && !stone ? 2 : 1));

    // Zero means that nothing is left to buy.
    public int Cost(Upgrade item,int lane=0)
    {
        switch (item)
        {
            case Upgrade.Market: return Market < MaxMarket ? Bargain(marketCosts[Market]) : 0;
            case Upgrade.Barracks: return levels[lane] < MaxBarracks ? Bargain(barracksCosts[levels[lane]-1]) : 0;
            default: return Tech(item) >= Limit(item) ? 0 : Bargain(tree.techs[tree.Find(item)].costs[Tech(item)]);
        }
    }

    internal bool Buy(Upgrade item,int lane=0)
    {
        if (!Spend(Cost(item,lane))) return false;
        switch (item)
        {
            case Upgrade.Market: Market++; break;
            case Upgrade.Barracks: levels[lane]++; break;
            default: tech[(int)item]++; break;
        }
        return true;
    }
}
