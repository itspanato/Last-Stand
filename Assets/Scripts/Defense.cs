public enum Aid { Castle, Barracks, Guards }

public partial class Battle
{
    public const int BarracksMax = 600, Salvage = 60;
    public const float GateX = 10.5f, GateZ = 2.45f;
    public readonly int[] gateHp = new int[12];
    readonly int[,] ready = new int[12,3];
    readonly int[] waveTicks = new int[12], waves = new int[12];
    static readonly int[] guards = { 2, 1, 0, 0 };

    public int Wave => waves[Active];
    public float UntilWave => SecondsLeft(Active);
    public float SecondsLeft(int t) => Period(t) - waveTicks[t]/30f;
    float Period(int t) => economies != null && gateHp[t]==0 ? 10 : interval;
    public static int Price(Aid aid) => aid == Aid.Guards ? 75 : 40;
    int Timer(int t,Aid aid,int l) => aid==Aid.Barracks ? Slot(t,l) : t;
    // Remaining reinforcement delay in fixed units. Camps speed up recovery, also midway.
    const int GuardStep=2520, GuardDelay=540*GuardStep;
    readonly int[] guardWork = new int[4];
    int GuardRate(int t) => GuardStep*10/(10-CampBonus(t));
    public int CampBonus(int t) => magic[t].Choice==Perk.Camps ? System.Math.Min(3,Owned(t)) : 0;
    public float GuardPeriod(int t) => 1.8f*(10-CampBonus(t));

    void RecoverGuards()
    {
        for(int t=0;t<Sides;t++) guardWork[t]=System.Math.Max(0,guardWork[t]-GuardRate(t));
    }

    public int Cooldown(int t, Aid aid,int l=0) => aid==Aid.Guards ?
        (guardWork[t]+GuardRate(t)*30-1)/(GuardRate(t)*30) : System.Math.Max(0, (ready[Timer(t,aid,l),(int)aid]-ticks+29)/30);

    void ResetDefense()
    {
        System.Array.Clear(ready,0,ready.Length);
        System.Array.Clear(guardWork,0,guardWork.Length);
        for(int t=0;t<Sides*Lanes;t++)
        {
            gateHp[t]=BarracksMax;
            waveTicks[t]=0;
            waves[t]=1;
        }
    }

    bool Intruder(int t, Fighter enemy) => t!=enemy.team && (t==0 ? -enemy.x : enemy.x)>=7;

    public bool Threat(int t)
    {
        if(four) return Danger(t)>=0;
        foreach(var f in units)
            if(Intruder(t,f) || (f.team!=t && (f.targetId==-2 || f.targetId==0))) return true;
        return false;
    }

    public bool CanAid(int t, Aid aid,int l=0)
    {
        if(economies==null || Ended || hp[t]<=0 || Cooldown(t,aid,l)>0) return false;
        if(aid==Aid.Castle) return hp[t]<1200;
        if(aid==Aid.Barracks) return gateHp[Slot(t,l)]>0 && gateHp[Slot(t,l)]<BarracksMax;
        int free=TeamLimit;
        foreach(var f in units) if(f.team==t && f.lane==l) free--;
        return free>=3;
    }

    public bool Support(int t, Aid aid,int l=0)
    {
        if(!CanAid(t,aid,l) || !economies[t].Spend(Price(aid))) return false;
        if(aid==Aid.Guards) guardWork[t]=GuardDelay;
        else ready[Timer(t,aid,l),(int)aid]=ticks+30*12;
        if(aid==Aid.Guards) Spawn(t,true,l);
        else if(aid==Aid.Castle) hp[t]=System.Math.Min(1200,hp[t]+200);
        else gateHp[Slot(t,l)]=System.Math.Min(BarracksMax,gateHp[Slot(t,l)]+200);
        return true;
    }

}
