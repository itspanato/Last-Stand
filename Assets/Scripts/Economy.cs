public enum Opening { Market, Army, Research }
public enum Upgrade { Market, Barracks, Melee, Ranged, Magic, Armor, Walls }

public sealed class Economy
{
    public const int StartGold=150, MaxTech=5, MaxBarracks=4, MaxMarket=3;
    static readonly int[] incomes={ 5, 7, 10, 14 }, marketCosts={ 120, 210, 350 };
    static readonly int[] barracksCosts={ 150, 300, 500 }, techCosts={ 100, 175, 275, 400, 550 };

    public int Gold { get; private set; }
    public int Market { get; private set; }
    readonly int[] levels = new int[3], tech = new int[5];
    public int Barracks => levels[0];
    public int Level(int lane) => levels[lane];
    public int Tech(Upgrade item) => tech[(int)item-(int)Upgrade.Melee];
    public int Armor => Tech(Upgrade.Armor);
    public int Walls => Tech(Upgrade.Walls);
    // Humans peak late: every finished technology strengthens the entire army.
    public int Mastery
    {
        get
        {
            int n=0;
            foreach(int level in tech) if(level==MaxTech) n++;
            return n;
        }
    }

    public int Income => IncomeAt(Market);
    public static int IncomeAt(int level) => incomes[level];

    // Expects Fighter.Model. Heroes grow through levels only. The priest's bonus
    // also raises healing.
    public int Bonus(int model)
    {
        switch(model)
        {
            case 1:
            case Hero.Kind+3: return 2*Tech(Upgrade.Ranged);
            case 3: return 5*Tech(Upgrade.Magic);
            case Hero.Kind+4: return 3*Tech(Upgrade.Magic);
            case Hero.Kind: return 0;
            default: return 2*Tech(Upgrade.Melee);
        }
    }

    internal void Reset()
    {
        Gold = StartGold;
        Market = 0;
        LootTime = -100;
        levels[0]=levels[1]=levels[2]=1;
        System.Array.Clear(tech,0,tech.Length);
    }

    internal bool Spend(int cost)
    {
        if (cost <= 0 || Gold < cost) return false;
        Gold -= cost;
        return true;
    }

    internal void CampIncome() => Gold += Camp.Reward;
    // The latest demolition stays readable on the wallet bar for a few seconds.
    public int Loot { get; private set; }
    public float LootTime { get; private set; } = -100;
    internal void Capture(int gold,float time)
    {
        Gold += gold;
        Loot = gold;
        LootTime = time;
    }
    internal void PayIncome() => Gold += Income;
    internal void Reward(int kind,bool home=false) =>
        Gold += (kind < 2 ? 1 : kind == Battle.Griffin ? 3 : 2) * (home ? 2 : 1);

    // Zero means that nothing is left to buy.
    public int Cost(Upgrade item,int lane=0)
    {
        switch (item)
        {
            case Upgrade.Market: return Market < MaxMarket ? marketCosts[Market] : 0;
            case Upgrade.Barracks: return levels[lane] < MaxBarracks ? barracksCosts[levels[lane]-1] : 0;
            default: return Tech(item) < MaxTech ? techCosts[Tech(item)] : 0;
        }
    }

    internal bool Buy(Upgrade item,int lane=0)
    {
        if (!Spend(Cost(item,lane))) return false;
        switch (item)
        {
            case Upgrade.Market: Market++; break;
            case Upgrade.Barracks: levels[lane]++; break;
            default: tech[(int)item-(int)Upgrade.Melee]++; break;
        }
        return true;
    }
}
