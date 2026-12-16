public enum Opening { Market, Army, Research }
public enum Upgrade { Market, Barracks, Attack, Armor }

public sealed class Economy
{
    public int Gold { get; private set; }
    public int Market { get; private set; }
    readonly int[] levels = new int[3];
    public int Barracks => levels[0];
    public int Level(int lane) => levels[lane];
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
        levels[0]=levels[1]=levels[2]=1;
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

    public int Cost(Upgrade item,int lane=0)
    {
        switch (item)
        {
            case Upgrade.Market: return Market == 0 ? 120 : Market == 1 ? 210 : 0;
            case Upgrade.Barracks: return levels[lane] == 1 ? 120 : levels[lane] == 2 ? 200 : 0;
            case Upgrade.Attack: return Attack == 0 ? 90 : 0;
            case Upgrade.Armor: return Armor == 0 ? 90 : 0;
            default: return 0;
        }
    }

    internal bool Buy(Upgrade item,int lane=0)
    {
        int cost = Cost(item,lane);
        if (!Spend(cost)) return false;
        switch (item)
        {
            case Upgrade.Market: Market++; break;
            case Upgrade.Barracks: levels[lane]++; break;
            case Upgrade.Attack: Attack = 2; break;
            case Upgrade.Armor: Armor = 1; break;
        }
        return true;
    }

    internal void FollowPlan(Battle battle, int team, Opening opening)
    {
        var plan = plans[(int)opening];
        int best=-1;
        for(int i=0;i<battle.Lanes;i++)
        {
            int l=(i+team)%battle.Lanes;
            if(battle.gateHp[battle.Slot(team,l)]>0 && levels[l]<3 &&
                (best<0 || levels[l]<levels[best])) best=l;
        }
        while(next<plan.Length && plan[next]==Upgrade.Barracks && best<0) next++;
        if(next<plan.Length)
        {
            if(battle.Buy(team,plan[next],best<0?0:best)) next++;
        }
        else if(best>=0) battle.Buy(team,Upgrade.Barracks,best);
    }
}
