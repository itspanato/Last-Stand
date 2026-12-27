using System;
using System.Collections.Generic;

public enum Gene { Fangs, Shell, Rush }

// What one hive remembers: rising prices, kills, mutations and the reach of its slime on every road.
public sealed class Hive
{
    // Steps by which every kind of monster costs more right now.
    public readonly int[] surge=new int[5];
    internal readonly float[] calm=new float[5];
    // Mutations taken so far, in the order of Gene.
    public readonly int[] genes=new int[3];
    public int Kills { get; internal set; }
    public int Taken => genes[0]+genes[1]+genes[2];
    public readonly float[] slime=new float[4];
    public int Bred { get; internal set; }
    public int Spent { get; internal set; }
}

// The Swarm has no ordinary reinforcements. Small waves come for free and everything else is bought one monster at a time.
public partial class Battle
{
    static readonly int[] breedPrice={ 18,20,44,42,56 };
    public const int BreedStep=20, PlentyStep=10, PlentyPrice=85, GeneAttack=10, GeneHealth=10, GeneHaste=8;
    public const float BreedCalm=8, PlentyCalm=5, SlimeStart=13, SlimeLimit=20, SlimePace=.22f;
    public const int SlimeHeal=2, SlimeHaste=14, InstinctShare=50, InstinctFirst=1, DoomBrood=4;
    static readonly int[] geneKills={ 25,90,200,380,650 };

    public readonly Hive[] hives=new Hive[4];
    public bool Swarming(int t) => Is(t,Race.Swarm);
    void ResetSwarm()
    {
        for(int t=0;t<4;t++)
        {
            hives[t]=t<Sides && Swarming(t) && economies!=null ? new Hive() : null;
            if(hives[t]!=null) for(int l=0;l<4;l++) hives[t].slime[l]=SlimeStart;
        }
    }

    // ── Buying monsters ─────────────────────────────────────────────────
    public int BreedPrice(int t,int kind) => breedPrice[kind]*(Has(t,Perk.Plenty) ? PlentyPrice : 100)*(100+(Has(t,Perk.Plenty) ? PlentyStep : BreedStep)*hives[t].surge[kind])/10000;
    public bool CanBreed(int t,int kind,int l)
    {
        if(economies==null || Ended || t<0 || t>=Sides || hives[t]==null || !Alive(t) || kind<0 || kind>Griffin || l<0 || l>=Lanes) return false;
        if(kind>1 && economies[t].Level(l)<kind) return false;
        if(economies[t].Gold<BreedPrice(t,kind)) return false;
        int n=0;
        foreach(var f in units) if(f.team==t && f.lane==l) n++;
        return n<TeamLimit;
    }
    public bool Breed(int t,int kind,int l)
    {
        if(!CanBreed(t,kind,l)) return false;
        int price=BreedPrice(t,kind);
        economies[t].Spend(price);
        var hive=hives[t];
        hive.surge[kind]++;
        hive.calm[kind]=0;
        hive.Bred++;
        hive.Spent+=price;
        var profile=Troops(t)[Profile(t,kind)];
        if(economies[t].Skill(kind)>0) profile=profile.Trained(kind,economies[t].Skill(kind),Race.Swarm);
        var f=new Fighter { id=++nextId,team=t,race=Race.Swarm,kind=kind,form=Kin.Form(Race.Swarm,kind,p=>Has(t,p)),stats=profile,hp=profile.maxHp,
            perk=magic[t].Choice,extra=magic[t].Second,attacker=four ? t : 1-t,mana=kind==3 ? 30 : 0,x=t==0 ? -12 : 12,z=(hive.Bred%5-2)*.6f };
        Equip(f);
        if(Open) Deploy(f,l,true);
        Breathe(f);
        units.Add(f);
        return true;
    }

    // ── Evolution ───────────────────────────────────────────────────────
    // The stage of the whole swarm, and one more at once for monsters brought by a perk.
    public int Stage(int t,int form) => economies[t].Tech(Upgrade.Evolve)+(form>Kin.HeroForm ? 1 : 0);
    void Hatch(Fighter u)
    {
        var hive=hives[u.team];
        if(hive==null || u.kind==Hero.Kind) return;
        int stage=Stage(u.team,u.form);
        Resize(u,100+10*stage+GeneHealth*hive.genes[(int)Gene.Shell],100+10*stage);
    }
    // Kills needed for the next mutation, zero when nothing is left.
    public int GeneGoal(int t)
    {
        int n=hives[t].Taken;
        // The match on the Rift is short, so the hive learns as much faster as everything else there.
        return n>=geneKills.Length ? 0 : n==0 && Has(t,Perk.Instinct) ? InstinctFirst : (int)(geneKills[n]*(Has(t,Perk.Instinct) ? InstinctShare : 100)*(land==Land.Rift ? RiftPace : 1))/100;
    }
    public bool CanMutate(int t) => t>=0 && t<Sides && hives[t]!=null && !Ended && Alive(t) && GeneGoal(t)>0 && hives[t].Kills>=GeneGoal(t);
    public bool Mutate(int t,Gene gene)
    {
        if(!CanMutate(t) || gene<Gene.Fangs || gene>Gene.Rush) return false;
        hives[t].genes[(int)gene]++;
        return true;
    }
    void Devour(Fighter u)
    {
        if(u.attacker<Sides && u.attacker!=u.team && hives[u.attacker]!=null) hives[u.attacker].Kills++;
    }

    // ── Slime ───────────────────────────────────────────────────────────
    public float SlimeReach(int t,int l) => hives[t]==null || !Alive(t) ? 0 : hives[t].slime[l];
    public float SlimeMost(int t) => SlimeLimit+3*economies[t].Tech(Upgrade.Slime);
    public bool OnSlime(Fighter u)
    {
        if(u.team>=Sides || hives[u.team]==null) return false;
        float r=SlimeReach(u.team,u.lane);
        return Distance2(u,HomeX(u.team),HomeZ(u.team))<=r*r;
    }
    void Breed()
    {
        for(int t=0;t<Sides;t++)
        {
            var hive=hives[t];
            if(hive==null || !Alive(t)) continue;
            float rest=Has(t,Perk.Plenty) ? PlentyCalm : BreedCalm;
            for(int k=0;k<5;k++)
            {
                if(hive.surge[k]==0 || (hive.calm[k]+=Dt)<rest) continue;
                hive.calm[k]=0;
                hive.surge[k]--;
            }
            if(ticks%30==0) Spread(t,hive);
        }
    }
    void Spread(int t,Hive hive)
    {
        int tech=economies[t].Tech(Upgrade.Slime);
        bool living=Has(t,Perk.LivingSlime);
        float pace=SlimePace*(1+.25f*tech)*(living ? 2 : 1), x=HomeX(t), z=HomeZ(t);
        for(int l=0;l<Lanes;l++)
        {
            // Own soldiers near the edge push the slime forward, enemies on it push it back.
            bool own=false, foe=false;
            float r=hive.slime[l];
            foreach(var f in units)
            {
                float d=Distance2(f,x,z);
                if(f.team==t) { if(f.lane==l && d>=(r-4)*(r-4)) own=true; }
                else if(d<=r*r && f.hp>0 && Front(t,f)==l)
                {
                    foe=true;
                    if(living && !f.beast && ticks%90==0) f.chilled=true;
                }
            }
            if(own && !foe) hive.slime[l]=Math.Min(SlimeMost(t),r+pace);
            else if(foe && !own) hive.slime[l]=Math.Max(6,r-.5f);
        }
        int rush=GeneHaste*hive.genes[(int)Gene.Rush], heal=(SlimeHeal+tech)*(living ? 2 : 1);
        foreach(var f in units)
        {
            if(f.team!=t || f.race!=Race.Swarm) continue;
            f.fury=GeneAttack*hive.genes[(int)Gene.Fangs];
            f.swift=rush;
            f.quick=rush/2;
            if(!OnSlime(f)) continue;
            f.quick+=SlimeHaste;
            if(f.hp>0 && f.hp<f.stats.maxHp) f.hp=Math.Min(f.stats.maxHp,f.hp+heal);
        }
    }
    // The great weapon leaves a brood at the enemy castle.
    void Infest(int t,int enemy)
    {
        int l=four ? (enemy-t+3)%4 : 0;
        for(int k=0;k<DoomBrood;k++)
        {
            double a=2*Math.PI*k/DoomBrood+.4;
            var f=Bear(t,Kin.Form(Race.Swarm,0,p=>Has(t,p)),0,l,HomeX(enemy)+5*(float)Math.Cos(a),HomeZ(enemy)+5*(float)Math.Sin(a));
            f.dest=four ? enemy : f.dest;
            f.viaCenter=false;
            newborn.Add(f);
        }
    }
}
