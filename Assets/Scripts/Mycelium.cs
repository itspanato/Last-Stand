using System;
using System.Collections.Generic;

// Mushroom buildings are alive: thinner walls, but they heal, spread mycelium and barracks grow back once.
public partial class Battle
{
    public const int LivingWalls=80, MyceliumHeal=1, CastleMend=3, BarracksMend=3, MendRest=8, RegrowSeconds=90, RegrowShare=40, NestSprouts=5;
    public const float NestRadius=1.7f, SiegeRadius=5;
    readonly int[] wounded=new int[12], hurt=new int[4], regrowth=new int[12];
    readonly bool[] regrown=new bool[12];
    readonly List<int> burst=new List<int>();

    int Base(int t,int full) => arena==null ? Plain(t,full) : Plain(t,full)*arena.sides[t].walls/100;
    int Plain(int t,int full) => Infernal(t) ? full==CastleBase ? DemonCastle : DemonBarracks : Bodiless(t) ? full*BodilessWalls/100 : Fungal(t) ? full*LivingWalls/100 : full;

    void ResetGrowth()
    {
        burst.Clear();
        Array.Clear(regrown,0,regrown.Length);
        Array.Clear(regrowth,0,regrowth.Length);
        for(int i=0;i<12;i++) wounded[i]=-30*MendRest;
        for(int i=0;i<4;i++) hurt[i]=-30*MendRest;
    }

    public float GateAtX(int t,int l) => four ? GX(Place(t),l) : arena!=null ? (t==0 ? 1 : -1)*Roads.GateX(arena.roads,l) : t==0 ? -GateX : GateX;
    public float GateAtZ(int t,int l) => four ? GZ(Place(t),l) : arena!=null ? Roads.GateZ(arena.roads,l) : GateZ;
    // Reach of the mycelium grows with the barracks. Zero means there is none.
    public float CastleMycelium(int t) => economies!=null && Fungal(t) && hp[t]>0 ? 5+Spread(t) : 0;
    public float BarracksMycelium(int t,int l) => economies!=null && Fungal(t) && gateHp[Slot(t,l)]>0 ? 3+.5f*economies[t].Level(l)+Spread(t) : 0;
    float Spread(int t) => .4f*economies[t].Tech(Upgrade.Mycelium);
    public int MyceliumPower(int t) => MyceliumHeal+economies[t].Tech(Upgrade.Mycelium);

    public bool OnMycelium(int t,float x,float z)
    {
        if(economies==null || !Fungal(t) || !Alive(t)) return false;
        float r=CastleMycelium(t);
        float dx=x-HomeX(t), dz=z-HomeZ(t);
        if(dx*dx+dz*dz<=r*r) return true;
        for(int l=0;l<Lanes;l++)
        {
            r=BarracksMycelium(t,l);
            dx=x-GateAtX(t,l); dz=z-GateAtZ(t,l);
            if(r>0 && dx*dx+dz*dz<=r*r) return true;
        }
        return false;
    }

    // Seconds until fallen barracks grow back, or -1 when they never will.
    public int RegrowLeft(int slot)
    {
        int t=slot%Sides;
        return economies!=null && Fungal(t) && hp[t]>0 && gateHp[slot]==0 && !regrown[slot] ? RegrowSeconds-regrowth[slot] : -1;
    }

    // Once a second. A building heals only after a while without a hit.
    void MendBuildings()
    {
        for(int t=0;t<Sides;t++)
        {
            if(!Fungal(t) || !Alive(t)) continue;
            if(hp[t]>0 && ticks-hurt[t]>=30*MendRest) hp[t]=Math.Min(Math.Max(hp[t],CastleMax(t)),hp[t]+CastleMend);
            for(int l=0;l<Lanes;l++)
            {
                int slot=Slot(t,l), max=BarracksMax(t);
                if(gateHp[slot]>0)
                {
                    if(ticks-wounded[slot]>=30*MendRest) gateHp[slot]=Math.Min(Math.Max(gateHp[slot],max),gateHp[slot]+BarracksMend);
                    continue;
                }
                // Enemies standing on the ruins stop the growth, and so does the loss of the castle.
                if(hp[t]<=0 || regrown[slot] || Besieged(t,GateAtX(t,l),GateAtZ(t,l))) continue;
                if(++regrowth[slot]<RegrowSeconds) continue;
                regrown[slot]=true;
                gateHp[slot]=max*RegrowShare/100;
            }
        }
    }

    bool Besieged(int t,float x,float z)
    {
        foreach(var v in units)
            if(v.team!=t && v.hp>0 && Distance2(v,x,z)<=SiegeRadius*SiegeRadius) return true;
        return false;
    }

    // Fallen barracks burst and release their last sprouts at once.
    void BurstNests()
    {
        foreach(int slot in burst)
        {
            int t=slot%Sides, l=slot/Sides;
            if(!Alive(t)) continue;
            float x=GateAtX(t,l), z=GateAtZ(t,l);
            impacts.Add(new Impact { x=x,z=z,radius=NestRadius,team=t,kind=3 });
            for(int k=0;k<NestSprouts;k++)
            {
                double a=2*Math.PI*k/NestSprouts;
                Sprout(new Spore { team=t,x=x+NestRadius*(float)Math.Cos(a),z=z+NestRadius*(float)Math.Sin(a),
                    lane=l,dest=four ? Destination(t,l) : 0,entry=four ? 2-l : 0,viaCenter=four && l==1 },0);
            }
        }
        burst.Clear();
    }
}
