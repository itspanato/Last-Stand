public enum Aid { Castle, Barracks, Guards }

public partial class Battle
{
    public const int Griffin = 4, HalberdStats = 5;
    public const int CastleBase = 2800, BarracksBase = 1300, Salvage = 75, CastleSalvage = 200, Repair = 400;
    // How far the castle has grown, 0 to 3. A race with more levels to buy needs more of them. Humans have 33.
    public int CastleRank(int t)
    {
        if(economies==null) return 1;
        var e=economies[t];
        int n=0, most=0;
        foreach(var q in e.tree.techs) { n+=e.Tech(q.item); most+=q.limit; }
        n=e.Market+(most<=33 ? n : n*33/most);
        return n>=16 ? 3 : n>=9 ? 2 : n>=4 ? 1 : 0;
    }
    // Strong attack is paid for with weaker buildings.
    public const int DemonCastle = 2200, DemonBarracks = 1000;
    // A battle without economies keeps its original single base.
    public int CastleMax(int t) => economies==null ? 1200 : Base(t,CastleBase)*(10+economies[t].Walls)/10;
    public int BarracksMax(int t) => economies==null ? 600 : Base(t,BarracksBase)*(10+economies[t].Walls)/10;

    // Castle archers cover the barracks. They tire between minutes 10 and 11:30, so a match cannot stall.
    public const int TowerDamage = 55, TowerTargets = 3;
    // Double gold for defenders helps to survive the opening, later it would only delay the end.
    public const int HomeGold = 300;
    // Soldiers of a side that earned clearly more than the rest are worth more gold.
    public const int Bounty = 3, BountyLead = 10, BountyEnd = 840;
    public int Leader { get; private set; } = -1;
    void FindLeader()
    {
        int best=-1, second=0;
        for(int t=0;t<Sides;t++)
        {
            if(!Alive(t)) continue;
            int earned=economies[t].Earned;
            if(best>=0 && earned<=economies[best].Earned) { second=System.Math.Max(second,earned); continue; }
            if(best>=0) second=economies[best].Earned;
            best=t;
        }
        Leader=best>=0 && Age>=120 && Age<BountyEnd && economies[best].Earned*100>=second*(100+BountyLead) ? best : -1;
    }
    // Comeback rules of Last Stand. A side that earned less than the richest one gets help
    // from the people: 1 gold a second for every 5% of the gap.
    public const int ReliefMax = 5, ReliefStart = 60;
    readonly int[] relief = new int[4];
    public int Relief(int t)
    {
        if(!four || ticks<30*ReliefStart || !Alive(t)) return 0;
        int best=0;
        for(int i=0;i<Sides;i++) if(Alive(i)) best=System.Math.Max(best,economies[i].Earned);
        return System.Math.Min(ReliefMax,(100-100*economies[t].Earned/System.Math.Max(1,best))/5);
    }

    // The loss of barracks calls two extra waves at once, one time on every line.
    public const int LevyWaves = 2;
    readonly bool[] called = new bool[12];
    readonly System.Collections.Generic.List<int> levies = new System.Collections.Generic.List<int>();
    public float LevyTime { get; private set; } = -100;
    void CallLevy(int slot)
    {
        if(!four || called[slot]) return;
        called[slot]=true;
        levies.Add(slot);
        if(slot%Sides==0) LevyTime=elapsed;
    }
    // Soldiers join after the fight of this tick, never while units are being counted.
    void SendLevies()
    {
        foreach(int slot in levies)
            for(int i=0;i<LevyWaves/WaveTimes(slot%Sides);i++) Spawn(slot%Sides,false,slot/Sides);
        levies.Clear();
    }

    public float TowerRange => (Open ? 11 : 8)*Sight;
    // From this second on the castle archers tire and buildings fall faster. It ends the match in time.
    public const int SiegeStart = 600;
    float Fatigue => System.Math.Max(0,(Age-SiegeStart)/90);
    // Repairs weaken together with the castle archers.
    public int RepairPower => (int)(Repair*System.Math.Max(.25f,1-Fatigue));
    public int TowerPower(int t) =>
        (int)((TowerDamage+4*economies[t].Tech(Upgrade.Ranged))*System.Math.Max(0,1-Fatigue));
    public float HomeX(int t) => four ? X(Place(t)) : (t==0 ? -1 : 1)*(arena!=null ? Roads.Home : 14);
    public float HomeZ(int t) => four ? Z(Place(t)) : 0;
    bool NearHome(int t,Fighter f) => Open ? Distance2(f,HomeX(t),HomeZ(t))<196 : (t==0 ? -f.x : f.x)>=7;

    void FireTowers()
    {
        for(int t=0;t<Sides;t++)
        {
            // Demons have no archers. Tainted ground and the portal do their work.
            if(Infernal(t) || Unguarded(t)) continue;
            if(Stony(t))
            {
                if(hp[t]>0) Pulse(t);
                continue;
            }
            int damage=TowerPower(t);
            if(hp[t]<=0 || damage<=0) continue;
            float x=HomeX(t), z=HomeZ(t), limit=TowerRange*TowerRange, after=-1;
            int last=-1;
            for(int n=0;n<TowerTargets;n++)
            {
                // Next nearest enemy. The id breaks ties and prevents a repeated target.
                Fighter target=null;
                float best=limit;
                foreach(var f in units)
                {
                    if(f.team==t || f.hp<=0) continue;
                    float d=Distance2(f,x,z);
                    if(d>limit || d<after || (d==after && f.id<=last)) continue;
                    if(target!=null && (d>best || (d==best && f.id>target.id))) continue;
                    target=f;
                    best=d;
                }
                if(target==null) break;
                after=best;
                last=target.id;
                shots.Add(new Shot { x=x,z=z,team=t,kind=1,target=target,tx=target.x,tz=target.z,
                    tower=true,damage=damage,speed=18,type=new MediumDamage() });
            }
        }
    }

    // Fresh buildings withstand early rushes. The protection fades until minute 10.
    float Shelter => System.Math.Min(1,.3f+Age/860);
    // Walls absorb a share of every hit. Exhausted defenders let buildings fall faster.
    int SiegeDamage(int t,int damage)
    {
        if(economies==null) return damage;
        return System.Math.Max(1,(int)(damage*(100-8*economies[t].Walls)/100*Shelter*(1+Fatigue)));
    }

    void Reinforce(int t)
    {
        if(hp[t]>0) hp[t]+=Base(t,CastleBase)/10;
        for(int l=0;l<Lanes;l++)
            if(gateHp[Slot(t,l)]>0) gateHp[Slot(t,l)]+=Base(t,BarracksBase)/10;
    }

    public const float GateX = 10.5f, GateZ = 2.45f;
    public readonly int[] gateHp = new int[12];
    readonly int[,] ready = new int[12,3];
    readonly int[] waveTicks = new int[12], waves = new int[12];
    // Every reinforcement level adds one soldier: heavy, mage, griffin, heavy, mage.
    int Guards(int t,int kind)
    {
        int level=economies[t].Tech(Upgrade.Guards);
        return kind==0 ? Fungal(t) ? 3 : 2 : kind==1 ? 1 : kind==2 ? (level>3?2:level>0?1:0) : kind==3 ? (level>4?2:level>1?1:0) : level>2?1:0;
    }
    public int GuardCount(int t) => (Fungal(t) ? 4 : 3)+economies[t].Tech(Upgrade.Guards);

    public int Wave => waves[Active];
    public float UntilWave => SecondsLeft(Active);
    public float SecondsLeft(int t) => Period(t) - waveTicks[t]/30f;
    public float Period(int t) => (economies != null && gateHp[t]==0 ? interval+7 : interval)*WaveTimes(t%Sides);
    public int Price(int t,Aid aid) => aid != Aid.Guards ? 40 :
        (magic[t].Has(Perk.Halberds) ? 85 : 75)+45*(economies[t].Tech(Upgrade.Guards)-(WarCamps(t) ? 1 : 0));
    int Timer(int t,Aid aid,int l) => aid==Aid.Barracks ? Slot(t,l) : t;
    // Remaining reinforcement delay in fixed units. Camps speed up recovery, also midway.
    const int GuardStep=2520, GuardDelay=540*GuardStep;
    readonly int[] guardWork = new int[4];
    int GuardRate(int t) => GuardStep*10/(10-CampBonus(t));
    public int CampBonus(int t) => magic[t].Has(Perk.Camps) ? System.Math.Min(3,Owned(t)) : 0;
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
        Leader=-1;
        LevyTime=-100;
        levies.Clear();
        System.Array.Clear(called,0,called.Length);
        System.Array.Clear(guardWork,0,guardWork.Length);
        for(int t=0;t<Sides*Lanes;t++)
        {
            if(t<Sides) hp[t]=CastleMax(t);
            gateHp[t]=BarracksMax(t%Sides);
            waveTicks[t]=0;
            waves[t]=1;
        }
    }

    bool Intruder(int t, Fighter enemy) => t!=enemy.team && (t==0 ? -enemy.x : enemy.x)>=7;

    public bool Threat(int t)
    {
        if(Open) return Danger(t)>=0;
        foreach(var f in units)
            if(Intruder(t,f) || (f.team!=t && (f.targetId==-2 || f.targetId==0))) return true;
        return false;
    }

    public bool CanAid(int t, Aid aid,int l=0)
    {
        if(economies==null || Ended || !Alive(t) || Cooldown(t,aid,l)>0) return false;
        // The Swarm buys every monster on its own instead.
        if(aid==Aid.Guards && Swarming(t)) return false;
        if(aid==Aid.Castle) return hp[t]>0 && hp[t]<CastleMax(t);
        if(aid==Aid.Barracks) return gateHp[Slot(t,l)]>0 && gateHp[Slot(t,l)]<BarracksMax(t);
        int free=TeamLimit;
        foreach(var f in units) if(f.team==t && f.lane==l) free--;
        return free>=GuardCount(t);
    }

    public bool Support(int t, Aid aid,int l=0)
    {
        if(!CanAid(t,aid,l) || !economies[t].Spend(Price(t,aid))) return false;
        if(aid==Aid.Guards) guardWork[t]=GuardDelay;
        else ready[Timer(t,aid,l),(int)aid]=ticks+30*12;
        if(aid==Aid.Guards) Spawn(t,true,l);
        else if(aid==Aid.Castle) hp[t]=System.Math.Min(CastleMax(t),hp[t]+RepairPower);
        else gateHp[Slot(t,l)]=System.Math.Min(BarracksMax(t),gateHp[Slot(t,l)]+RepairPower);
        return true;
    }

}
