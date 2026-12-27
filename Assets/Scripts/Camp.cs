// The camp is beside the road. Its capture area spans the path, so troops keep their route.
public sealed class Camp
{
    public const int CaptureTicks=60, PayTicks=30, Reward=2;
    public const float Radius=4;
    public readonly float x,z;
    public float TentX => x*1.25f;
    public float TentZ => z*1.25f;
    public int Owner { get; private set; }=-1;
    public int Challenger { get; private set; }=-1;
    public bool Contested { get; private set; }
    public int Progress { get; private set; }
    public int Payment { get; private set; }

    public Camp(int i)
    {
        x=(Battle.X(i)+Battle.X((i+1)%4))*.5f;
        z=(Battle.Z(i)+Battle.Z((i+1)%4))*.5f;
    }

    internal void Update(Battle b)
    {
        if(Owner>=0 && !b.Alive(Owner))
        {
            Owner=-1;
            Payment=0;
        }
        int side=-1;
        Contested=false;
        foreach(var f in b.units)
        {
            if(f.kind!=2 && f.kind!=Hero.Kind || f.team==Battle.Wild) continue;
            float dx=x-f.x,dz=z-f.z;
            if(dx*dx+dz*dz>Radius*Radius) continue;
            if(side!=-1 && side!=f.team) { Contested=true; break; }
            side=f.team;
        }
        // Two eligible armies interrupt capture and suspend earnings.
        if(Contested || side==Owner) side=-1;
        if(side!=Challenger)
        {
            Challenger=side;
            Progress=0;
        }
        if(Challenger>=0)
        {
            if(++Progress==CaptureTicks)
            {
                Owner=Challenger;
                Challenger=-1;
                Progress=Payment=0;
                b.captures[Owner]++;
            }
            return;
        }
        if(Contested || Owner<0) return;
        if(++Payment==PayTicks)
        {
            Payment=0;
            b.economies[Owner].CampIncome(b.CampPay(Owner));
            b.campGold[Owner]+=b.CampPay(Owner);
        }
    }
}

public partial class Battle
{
    public int CampPay(int team) => Camp.Reward+(magic[team].Has(Perk.Camps) ? 3 : magic[team].Has(Perk.Rings) ? 2 : magic[team].Has(Perk.Menhirs) || magic[team].Has(Perk.Crypts) ? 2 : 0);
    public readonly Camp[] camps=new Camp[4];
    public readonly int[] campGold=new int[4], captures=new int[4];
    public int Owned(int team)
    {
        int n=0;
        if(four) foreach(var camp in camps) if(camp.Owner==team) n++;
        return n;
    }

    // From minute 10 every camp strengthens the attack of its owner's whole army,
    // so holding the map breaks a long stalemate.
    public const int ZealStart=600, ZealStep=4, ZealLimit=24;
    public int ZealFrom => (int)(ZealStart*pace);
    public int CampZeal => ticks<30*ZealFrom ? 0 :
        System.Math.Min(ZealLimit,ZealStep*(1+(ticks/30-ZealFrom)/60));
    public int Zeal(int team) => CampZeal*Owned(team);
    void InspireArmies()
    {
        if(!four || CampZeal==0) return;
        var zeal=new int[Sides];
        for(int t=0;t<Sides;t++) zeal[t]=Zeal(t);
        foreach(var u in units) if(u.team<Sides) u.zeal=zeal[u.team];
    }

    void ResetCamps()
    {
        if(!four) return;
        for(int i=0;i<4;i++)
        {
            camps[i]=new Camp(Place(i));
            campGold[i]=captures[i]=0;
        }
    }

    void ResolveFronts()
    {
        RemoveFallen();
        foreach(var c in camps) c.Update(this);
    }
}
