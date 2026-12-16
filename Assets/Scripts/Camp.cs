// The camp is beside the road. Its capture area spans the path, so troops keep their route.
public sealed class Camp
{
    public const int CaptureTicks=60, PayTicks=150, Reward=3;
    public const float Radius=4;
    public readonly float x,z;
    public float TentX => x*1.25f;
    public float TentZ => z*1.25f;
    public int Owner { get; private set; }=-1;
    public int Challenger { get; private set; }=-1;
    public bool Contested { get; private set; }
    public int Progress { get; private set; }
    public int Payment { get; private set; }
    public int SecondsToPay => (PayTicks-Payment+29)/30;

    public Camp(int i)
    {
        x=(Battle.X(i)+Battle.X((i+1)%4))*.5f;
        z=(Battle.Z(i)+Battle.Z((i+1)%4))*.5f;
    }

    internal void Update(Battle b)
    {
        if(Owner>=0 && b.hp[Owner]<=0)
        {
            Owner=-1;
            Payment=0;
        }
        int side=-1;
        Contested=false;
        foreach(var f in b.units)
        {
            if(f.kind!=2 && f.kind!=Hero.Kind) continue;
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
            b.economies[Owner].CampIncome();
            b.campGold[Owner]+=Reward;
        }
    }
}

public partial class Battle
{
    public readonly Camp[] camps=new Camp[4];
    public readonly int[] campGold=new int[4], captures=new int[4];
    public int Owned(int team)
    {
        int n=0;
        if(four) foreach(var camp in camps) if(camp.Owner==team) n++;
        return n;
    }

    void ResetCamps()
    {
        if(!four) return;
        for(int i=0;i<4;i++)
        {
            camps[i]=new Camp(i);
            campGold[i]=captures[i]=0;
        }
    }

    void ResolveFronts()
    {
        RemoveFallen();
        foreach(var c in camps) c.Update(this);
    }
}
