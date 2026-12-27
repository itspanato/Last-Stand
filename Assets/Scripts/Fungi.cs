using System;
using System.Collections.Generic;

public enum Race { Humans, Fungi, Stones, Demons, Undead, Makers, Swarm, Net, Hunters, Bodiless, Paladins, Moon }

// Every race has six perks in the same order, so upgrades and limits share one set of rules.
public static class Races
{
    public const int Count=12, PerksEach=6;
    // Playable races in the order of the selection screen.
    public static readonly Race[] All={ Race.Humans, Race.Fungi, Race.Stones, Race.Demons, Race.Undead, Race.Makers,
        Race.Swarm, Race.Net, Race.Hunters, Race.Bodiless, Race.Paladins, Race.Moon };
    public static Race Of(Perk perk) => perk==Perk.None ? Race.Humans : (Race)(((int)perk-1)/PerksEach);
    // The human perk with the same place in the progression.
    public static Perk Slot(Perk perk) => perk==Perk.None ? perk : (Perk)(((int)perk-1)%PerksEach+1);
    public static Perk Pick(Race race,Perk slot) => slot+PerksEach*(int)race;
    // Perks that live from roadside camps and from extra reinforcements. Creeping Taint and all newer perks only share their place.
    public static bool WarCamps(Perk perk) => Slot(perk)==Perk.Camps && perk!=Perk.Creep && perk<Perk.Spoils;
    // Perks of the hero. The Guinea Pig and all newer perks only share their place.
    public static bool Heroic(Perk perk) => Slot(perk)==Perk.Banner && perk<Perk.Guinea;
}

// A fallen mushroom leaves a spore. It grows into a sprout unless an enemy tramples it first.
public sealed class Spore
{
    public int team, id;
    public float x, z, age;
    public bool royal, rooted;
    public float Growth => Math.Min(1,age/Battle.SporeTime);
    internal int lane, dest, entry, count=1;
    internal bool viaCenter;
}

public partial class Battle
{
    public const int FungiStats=9, SproutStats=FungiStats+9;
    public const float SporeTime=4, SporeHaste=.1f, TrampleRadius=.6f, HoofRadius=1.4f, BurstRadius=1.8f, RootRadius=2.2f, ShadeRadius=2.5f, CourtRadius=6, PlagueRadius=2.2f;
    public const int SporeLimit=60, BurstDamage=30, RegrowHp=1, RingPeriod=6, RingSprouts=3, StumpSprouts=3, StumpWaves=20;
    public readonly Race[] races=new Race[4];
    public readonly List<Spore> spores=new List<Spore>();
    public readonly int[] sprouted=new int[4];

    struct Burst { public int team, damage; public float x, z, radius; public bool chill; }
    readonly List<Burst> bursts=new List<Burst>();
    readonly int[] ringWork=new int[4];

    bool Fungal(int team) => races[team]==Race.Fungi;
    public int RingWait(int camp) => RingPeriod-ringWork[camp];

    void ResetSpores()
    {
        ResetGrowth();
        spores.Clear();
        bursts.Clear();
        Array.Clear(ringWork,0,ringWork.Length);
        Array.Clear(sprouted,0,sprouted.Length);
    }

    // Called for every fallen soldier, before it leaves the list.
    void Decay(Fighter u)
    {
        if(u.race==Race.Fungi && !u.sprout && u.kind!=Hero.Kind)
        {
            Seed(u.team,u.x,u.z,u,u.Stump ? StumpSprouts : u.stats.trait==UnitStats.Trait.Twin ? 2 : 1);
            if(u.Puffball) bursts.Add(new Burst { team=u.team,x=u.x,z=u.z,damage=BurstDamage+2*u.bonus,radius=BurstRadius });
        }
        else if(u.Lodestone) echoes.Add(new Echo { team=u.team,x=u.x,z=u.z,time=EchoTime });
        // A morel sows its own army in the soldier it has killed.
        else if(u.sower!=null && u.parts==null && u.sower.team==u.attacker && u.kind!=Hero.Kind) Seed(u.sower.team,u.x,u.z,u.sower,1);
    }

    void Seed(int team,float x,float z,Fighter path,int count)
    {
        if(economies==null || !Alive(team)) return;
        int n=0;
        foreach(var s in spores) if(s.team==team) n++;
        if(n>=SporeLimit) return;
        spores.Add(new Spore { id=++nextSpore,team=team,x=x,z=z,count=count,rooted=OnMycelium(team,x,z),lane=path.lane,dest=path.dest,entry=path.entry,viaCenter=path.viaCenter });
    }
    int nextSpore;

    void GrowSpores()
    {
        BurstNests();
        bool check=ticks%3==0;
        for(int i=spores.Count-1;i>=0;i--)
        {
            var s=spores[i];
            if(!Alive(s.team)) { spores.RemoveAt(i); continue; }
            if(magic[s.team].Has(Perk.Court))
            {
                var king=heroes[s.team].Body;
                s.royal=king!=null && king.hp>0 && Distance2(king,s.x,s.z)<=CourtRadius*CourtRadius;
            }
            s.age+=(s.royal || s.rooted ? 2 : 1)*(1+SporeHaste*economies[s.team].Tech(Upgrade.Spores))*Dt;
            if(check && !s.royal && Trampled(s))
            {
                impacts.Add(new Impact { x=s.x,z=s.z,radius=.35f,team=s.team,kind=0 });
                spores.RemoveAt(i);
                continue;
            }
            if(s.age<SporeTime) continue;
            spores.RemoveAt(i);
            for(int k=0;k<s.count+(s.royal?1:0);k++) Sprout(s,k);
        }
        foreach(var b in bursts)
        {
            impacts.Add(new Impact { x=b.x,z=b.z,radius=b.radius,team=b.team,kind=3 });
            foreach(var v in units)
                if(v.team!=b.team && !v.stats.flying && Distance2(v,b.x,b.z)<=b.radius*b.radius)
                {
                    Hurt(v,b.damage,burstType,b.team,null,Harm.Magic);
                    if(b.chill) v.chilled=true;
                }
        }
        bursts.Clear();
    }
    static readonly DamageType burstType=new MediumDamage();

    bool Trampled(Spore s)
    {
        // Hooves clear a wider path, so knights are the answer to a field of spores.
        foreach(var v in units)
            if(v.team!=s.team && v.hp>0 && !v.stats.flying)
            {
                float reach=v.Knight ? HoofRadius : TrampleRadius;
                if(Distance2(v,s.x,s.z)<=reach*reach) return true;
            }
        return false;
    }

    void Sprout(Spore s,int k)
    {
        int free=TeamLimit;
        foreach(var u in units) if(u.team==s.team && u.lane==s.lane) free--;
        if(free<=0) return;
        var profile=Troops(s.team)[SproutStats];
        // The king raises stronger sprouts as he gains levels.
        int steps=economies[s.team].Tech(Upgrade.Sprouts)+(s.royal ? 2+heroes[s.team].Level : 0);
        if(steps>0) profile=profile.Strengthened(steps);
        var f=new Fighter { id=++nextId,team=s.team,race=Race.Fungi,sprout=true,royal=s.royal,kind=0,stats=profile,hp=profile.maxHp,
            perk=magic[s.team].Choice,extra=magic[s.team].Second,attacker=four?s.team:1-s.team,lane=s.lane,dest=s.dest,entry=s.entry,viaCenter=s.viaCenter,
            x=s.x+(k==0?0:k==1?.4f:-.4f),z=s.z+(k==0?0:.3f) };
        Equip(f);
        units.Add(f);
        sprouted[s.team]++;
    }

    // Once a second: poison, regeneration, roots, healing shade and fairy rings.
    void Fester()
    {
        List<Fighter> plague=null;
        foreach(var u in units)
        {
            if(u.numb>0) u.numb--;
            if(u.race!=Race.Humans && !Kin.New(u.race) && u.hp>0 && u.hp<u.stats.maxHp) u.hp=Math.Min(u.stats.maxHp,u.hp+u.regrow+u.mend+(u.race==Race.Fungi && OnMycelium(u.team,u.x,u.z) ? MyceliumPower(u.team) : 0));
            if(u.venomTime<=0) continue;
            u.venomTime--;
            if(u.incoming<u.hp) u.attacker=u.venomTeam;
            u.incoming+=Learned(u,u.venom,Harm.Magic);
            if(u.plague && u.incoming>=u.hp) (plague??=new List<Fighter>()).Add(u);
            if(u.venomTime==0) { u.venom=0; u.plague=false; }
        }
        // A plague victim passes the poison on to its neighbours.
        if(plague!=null)
            foreach(var dead in plague)
            {
                impacts.Add(new Impact { x=dead.x,z=dead.z,radius=PlagueRadius,team=dead.venomTeam,kind=3 });
                foreach(var v in units)
                    if(v!=dead && v.team!=dead.venomTeam && v.hp>0 && Distance2(v,dead.x,dead.z)<=PlagueRadius*PlagueRadius)
                        Poison(v,Math.Max(dead.venom,4),4,dead.venomTeam,true);
            }
        foreach(var u in units)
        {
            if(u.hp<=0) continue;
            if(u.Stump && u.targetId!=-1)
            {
                foreach(var v in units)
                    if(v.team!=u.team && !v.stats.flying && Distance2(v,u.x,u.z)<=RootRadius*RootRadius) v.chilled=true;
            }
            else if(u.stats.trait==UnitStats.Trait.Shade)
                foreach(var v in units)
                    if(v.team==u.team && v!=u && v.hp>0 && v.hp<v.stats.maxHp && Distance2(v,u.x,u.z)<=ShadeRadius*ShadeRadius)
                        v.hp=Math.Min(v.stats.maxHp,v.hp+5);
        }
        if(four) GrowRings();
        MendBuildings();
    }

    static void Poison(Fighter v,int strength,int seconds,int team,bool plague)
    {
        if(strength<v.venom && v.venomTime>0) return;
        v.venom=strength;
        v.venomTime=Math.Max(v.venomTime,seconds);
        v.venomTeam=team;
        v.plague|=plague;
    }

    // A camp joins two bases. New soldiers march on the enemy one, or on the next living base.
    bool CampRoad(int i,int t,out int lane,out int target)
    {
        int j=(i+1)%4;
        target=t==i || !Alive(i) ? j : i;
        if(target==t || !Alive(target)) target=t==i ? j : i;
        lane=(target-t+3)%4;
        return lane<=2;
    }

    void GrowRings()
    {
        for(int i=0;i<4;i++)
        {
            var c=camps[i];
            if(c.Owner<0 || c.Contested || Closed(i) || !magic[c.Owner].Has(Perk.Rings)) { ringWork[i]=0; continue; }
            if(++ringWork[i]<RingPeriod) continue;
            ringWork[i]=0;
            int t=c.Owner;
            if(!CampRoad(i,t,out int lane,out int target)) continue;
            var s=new Spore { team=t,x=c.x,z=c.z,lane=lane,dest=target,entry=target==i?0:2 };
            for(int k=0;k<RingSprouts;k++) Sprout(s,k);
        }
    }
}
