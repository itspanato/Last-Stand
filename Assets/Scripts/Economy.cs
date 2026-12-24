public enum Opening { Market, Army, Research }
public enum Upgrade { Market, Barracks, Melee, Ranged, Magic, Armor, Walls, Guards }

public sealed class Economy
{
    public const int StartGold=150, MaxTech=6, MaxBarracks=4, MaxMarket=3, MaxGuards=3, PerkLevels=2, SkillCost=700;
    static readonly int[] incomes={ 5, 7, 10, 14 }, marketCosts={ 120, 210, 350 };
    static readonly int[] barracksCosts={ 150, 300, 500 }, techCosts={ 100, 175, 275, 400, 550, 700, 850, 1000 };
    static readonly int[] guardCosts={ 150, 250, 400, 550, 700 };

    public int Gold { get; private set; }
    public int Market { get; private set; }
    readonly int[] levels = new int[3], tech = new int[6], skills = new int[5];
    internal Perk perk;
    public int Barracks => levels[0];
    public int Level(int lane) => levels[lane];
    public int Tech(Upgrade item) => tech[(int)item-(int)Upgrade.Melee];
    public int Armor => Tech(Upgrade.Armor);
    public int Walls => Tech(Upgrade.Walls);
    // Every perk lifts the limit of the branch it belongs to. The banner does it for the hero.
    public static Upgrade Branch(Perk choice) => SlotBranch(Races.Slot(choice));
    static Upgrade SlotBranch(Perk perk) => perk==Perk.Crossbows ? Upgrade.Ranged : perk==Perk.Priests ? Upgrade.Magic :
        perk==Perk.Camps ? Upgrade.Guards : perk==Perk.Order || perk==Perk.Halberds ? Upgrade.Melee : Upgrade.Market;
    public int Limit(Upgrade item) => item==Upgrade.Market ? MaxMarket : item==Upgrade.Barracks ? MaxBarracks :
        (item==Upgrade.Guards ? MaxGuards : MaxTech)+(Branch(perk)==item ? PerkLevels : 0);
    // One of two abilities per unit kind. Zero means that the kind is still untrained.
    public int Skill(int kind) => skills[kind];
    internal bool Train(int kind,int choice)
    {
        if(skills[kind]!=0 || !Spend(SkillCost)) return false;
        skills[kind]=choice;
        return true;
    }
    // Humans peak late: every finished technology strengthens the entire army.
    public int Mastery
    {
        get
        {
            int n=0;
            for(int i=0;i<5;i++) if(tech[i]>=MaxTech) n++;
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
            case 1: return 2*Tech(Upgrade.Ranged);
            case Hero.Kind+3: return 3*Tech(Upgrade.Ranged);
            case 3: return 5*Tech(Upgrade.Magic);
            case Hero.Kind+4: return 4*Tech(Upgrade.Magic);
            case 2:
            case Hero.Kind+2:
            case Battle.Griffin: return 3*Tech(Upgrade.Melee);
            case Hero.Kind: return 0;
            // The mushroom folk, in the order of Fighter.Model.
            case 11: return 2*Tech(Upgrade.Ranged);
            case 14: return 3*Tech(Upgrade.Ranged);
            case 18: return 3*Tech(Upgrade.Ranged);
            case 13:
            case 19: return 3*Tech(Upgrade.Magic);
            case 12: return 3*Tech(Upgrade.Melee);
            case 17: return 4*Tech(Upgrade.Melee);
            case 15: return 0;
            default: return 2*Tech(Upgrade.Melee);
        }
    }

    internal void Reset()
    {
        Gold = StartGold;
        Earned = 0;
        Market = 0;
        LootTime = -100;
        levels[0]=levels[1]=levels[2]=1;
        System.Array.Clear(tech,0,tech.Length);
        System.Array.Clear(skills,0,skills.Length);
        perk = Perk.None;
    }

    // Camps start with the first reinforcement level.
    internal void Muster() => tech[(int)Upgrade.Guards-(int)Upgrade.Melee]=1;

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
    internal void CampIncome(int gold) => Earn(gold);
    // The latest demolition stays readable on the wallet bar for a few seconds.
    public int Loot { get; private set; }
    public float LootTime { get; private set; } = -100;
    internal void Capture(int gold,float time)
    {
        Earn(gold);
        Loot = gold;
        LootTime = time;
    }
    internal void PayIncome() => Earn(Income);
    internal void Reward(int kind,int times=1) =>
        Earn((kind < 2 ? 1 : kind == Battle.Griffin ? 3 : 2) * times);

    // Zero means that nothing is left to buy.
    public int Cost(Upgrade item,int lane=0)
    {
        switch (item)
        {
            case Upgrade.Market: return Market < MaxMarket ? marketCosts[Market] : 0;
            case Upgrade.Barracks: return levels[lane] < MaxBarracks ? barracksCosts[levels[lane]-1] : 0;
            default: return Tech(item) >= Limit(item) ? 0 : (item==Upgrade.Guards ? guardCosts : techCosts)[Tech(item)];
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
