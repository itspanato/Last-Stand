public enum Opening { Market, Army, Research }
public enum Upgrade { Market, Barracks, Attack, Armor }

public sealed class Economy
{
    public int Gold { get; private set; }
    public int Market { get; private set; }
    public int Barracks { get; private set; }
    public int Attack { get; private set; }
    public int Armor { get; private set; }
    public int Income => IncomeAt(Market);
    public static int IncomeAt(int level) => level == 0 ? 5 : level == 1 ? 7 : 10;

    static readonly Upgrade[][] plans = {
        new[] { Upgrade.Market, Upgrade.Barracks, Upgrade.Attack, Upgrade.Armor, Upgrade.Market, Upgrade.Barracks },
        new[] { Upgrade.Barracks, Upgrade.Attack, Upgrade.Market, Upgrade.Barracks, Upgrade.Armor, Upgrade.Market },
        new[] { Upgrade.Attack, Upgrade.Armor, Upgrade.Barracks, Upgrade.Market, Upgrade.Barracks, Upgrade.Market }
    };
    int next;

    internal void Reset()
    {
        Gold = 120;
        Market = Attack = Armor = next = 0;
        Barracks = 1;
    }

    internal bool Spend(int cost)
    {
        if (cost <= 0 || Gold < cost) return false;
        Gold -= cost;
        return true;
    }

    internal void Capture() => Gold += Battle.Salvage;
    internal void PayIncome() => Gold += Income;
    internal void Reward(int kind) => Gold += kind < 2 ? 1 : 2;

    public int Cost(Upgrade item)
    {
        switch (item)
        {
            case Upgrade.Market: return Market == 0 ? 120 : Market == 1 ? 210 : 0;
            case Upgrade.Barracks: return Barracks == 1 ? 120 : Barracks == 2 ? 200 : 0;
            case Upgrade.Attack: return Attack == 0 ? 90 : 0;
            case Upgrade.Armor: return Armor == 0 ? 90 : 0;
            default: return 0;
        }
    }

    internal bool Buy(Upgrade item)
    {
        int cost = Cost(item);
        if (!Spend(cost)) return false;
        switch (item)
        {
            case Upgrade.Market: Market++; break;
            case Upgrade.Barracks: Barracks++; break;
            case Upgrade.Attack: Attack = 2; break;
            case Upgrade.Armor: Armor = 1; break;
        }
        return true;
    }

    internal void FollowPlan(Battle battle, int team, Opening opening)
    {
        var plan = plans[(int)opening];
        while (next < plan.Length && plan[next]==Upgrade.Barracks && battle.gateHp[team]==0) next++;
        if (next < plan.Length && battle.Buy(team, plan[next])) next++;
    }
}
