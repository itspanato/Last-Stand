public enum Aid { Castle, Barracks, Guards }

public partial class Battle
{
    public const int BarracksMax = 600, Salvage = 60;
    public const float GateX = 10.5f, GateZ = 2.45f;
    public readonly int[] gateHp = new int[2];
    readonly int[,] ready = new int[2,3];
    readonly int[] waveTicks = new int[2], waves = new int[2];
    static readonly int[] guards = { 2, 1, 0, 0 };

    public int Wave => waves[0];
    public float UntilWave => SecondsLeft(0);
    public float SecondsLeft(int t) => Period(t) - waveTicks[t]/30f;
    float Period(int t) => economies != null && gateHp[t]==0 ? 10 : interval;
    public static int Price(Aid aid) => aid == Aid.Guards ? 75 : 40;
    public int Cooldown(int t, Aid aid) => System.Math.Max(0, (ready[t,(int)aid]-ticks+29)/30);

    void ResetDefense()
    {
        System.Array.Clear(ready,0,ready.Length);
        for(int t=0;t<2;t++)
        {
            gateHp[t]=BarracksMax;
            waveTicks[t]=0;
            waves[t]=1;
        }
    }

    bool Intruder(int t, Fighter enemy) => t!=enemy.team && (t==0 ? -enemy.x : enemy.x)>=7;

    public bool Threat(int t)
    {
        foreach(var f in units)
            if(Intruder(t,f) || (f.team!=t && (f.targetId==-2 || f.targetId==0))) return true;
        return false;
    }

    public bool CanAid(int t, Aid aid)
    {
        if(economies==null || hp[0]<=0 || hp[1]<=0 || Cooldown(t,aid)>0) return false;
        if(aid==Aid.Castle) return hp[t]<1200;
        if(aid==Aid.Barracks) return gateHp[t]>0 && gateHp[t]<BarracksMax;
        int free=TeamLimit;
        foreach(var f in units) if(f.team==t) free--;
        return free>=3;
    }

    public bool Support(int t, Aid aid)
    {
        if(!CanAid(t,aid) || !economies[t].Spend(Price(aid))) return false;
        ready[t,(int)aid]=ticks+30*(aid==Aid.Guards ? 18 : 12);
        if(aid==Aid.Guards) Spawn(t,true);
        else if(aid==Aid.Castle) hp[t]=System.Math.Min(1200,hp[t]+200);
        else gateHp[t]=System.Math.Min(BarracksMax,gateHp[t]+200);
        return true;
    }

    void DefendAI()
    {
        if(hp[1]<=1000) Support(1,Aid.Castle);
        if(gateHp[1]<=BarracksMax-200) Support(1,Aid.Barracks);
        if(Threat(1)) Support(1,Aid.Guards);
    }
}
