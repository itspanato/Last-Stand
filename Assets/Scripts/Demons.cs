using System;
using System.Collections.Generic;

// The demon portal. It replaces the castle archers: every now and then a demon steps out and joins a line.
public sealed class Portal
{
    // Whole seconds to the next demon.
    public int Wait { get; internal set; }
    // The chains are already breaking: the next demon comes out wild.
    public bool Breaking { get; internal set; }
    // Harvest of Souls: enemies killed since the last additional demon.
    public int Souls { get; internal set; }
    public int Summoned { get; internal set; }
    public int Escaped { get; internal set; }
    // Last wild demon, for the message on the screen.
    public float EscapeTime { get; internal set; }=-100;
    internal int next;
}

// Tainted ground away from home, left by Creeping Taint.
public sealed class Taint
{
    public int team;
    public float x, z;
}

public partial class Battle
{
    public const int DemonStats=StoneStats+9, SummonerStats=DemonStats+5, FiendStats=DemonStats+6;
    // Index of a wild demon's side. It has no castle, gold or hero, only kills and damage.
    public const int Wild=4;
    public const int PortalPeriod=30, GatesPeriod=20, SummonerPeriod=15, PortalWarning=3, WildLife=15;
    public const int RiskBase=12, RiskStep=4, GatesRisk=3;
    public const int SoulPrice=55;
    public const int PactDiscount=25, PactBlood=6;
    // Tainted ground: health per second, the gain for each level of walls and its reach.
    public const int TaintBase=7, TaintStep=3;
    // Percent of a demon shot that stone soldiers shrug off.
    public const int StoneCool=6;
    public const float TaintRadius=9.5f, CreepRadius=5;
    // The pair of heroes: percent of damage dealt, damage taken and healed health.
    public const float PairRadius=6;
    public const int NearDamage=25, NearGuard=25, FarDamage=40, FarHeal=20, FarPeriod=6, TwinShare=90, TwinStart=3;

    public readonly Portal[] portals=new Portal[4];
    public readonly List<Taint> taints=new List<Taint>();

    public bool Infernal(int team) => team<races.Length && races[team]==Race.Demons;
    bool Has(int team,Perk perk) => magic[team].Has(perk);

    void ResetDemons()
    {
        taints.Clear();
        for(int t=0;t<4;t++) portals[t]=t<Sides && Infernal(t) && economies!=null ? new Portal { Wait=PortalPeriod*2/3,next=t } : null;
    }

    // ── Portal ──────────────────────────────────────────────────────────
    public int PortalEvery(int team) => Has(team,Perk.Summoner) ? SummonerPeriod : Has(team,Perk.Gates) ? GatesPeriod : PortalPeriod;
    // Percent chance that the demon breaks its chains. A summoner never lets go.
    public int PortalRisk(int team) => Has(team,Perk.Summoner) ? 0 :
        RiskBase+RiskStep*economies[team].Tech(Upgrade.Portal)+(Has(team,Perk.Gates) ? GatesRisk : 0);
    // Each step adds 10% health and damage.
    public int PortalPower(int team) => 2*economies[team].Tech(Upgrade.Portal)+(Has(team,Perk.Gates) ? 8 : Has(team,Perk.Summoner) ? 4 : 0);
    // The same place as the tower of other races.
    public float PortalX(int t) => arena!=null ? HomeX(t)*1.27f : four ? HomeX(t)+(HomeX(t)<0 ? -5.1f : 5.1f) : t==0 ? -18.6f : 18.6f;
    public float PortalZ(int t) => four ? HomeZ(t)+(HomeZ(t)<0 ? -1.2f : 1.2f) : 2.6f;

    void OpenPortals()
    {
        for(int t=0;t<Sides;t++)
        {
            var p=portals[t];
            if(p==null || !Alive(t)) continue;
            if(p.Souls>=SoulPrice)
            {
                p.Souls-=SoulPrice;
                Emerge(t,false);
            }
            if(--p.Wait==PortalWarning) p.Breaking=random.Next(100)<PortalRisk(t);
            if(p.Wait>0) continue;
            Emerge(t,p.Breaking);
            p.Breaking=false;
            p.Wait=PortalEvery(t);
        }
    }

    // A chained demon defends the threatened line, otherwise it takes the lines in turn.
    void Emerge(int team,bool wild)
    {
        var p=portals[team];
        int danger=four ? Danger(team) : arena!=null ? Danger(team) : 0, l=danger>=0 ? danger : p.next++%Lanes, free=TeamLimit;
        foreach(var u in units) if(u.team==team && u.lane==l) free--;
        if(!wild && free<=0) return;
        var profile=Troops(team)[FiendStats].Strengthened(PortalPower(team));
        var f=new Fighter { id=++nextId,team=team,race=Race.Demons,kind=2,fiend=true,stats=profile,hp=profile.maxHp,perk=magic[team].Choice,extra=magic[team].Second,
            attacker=four?team:1-team,x=PortalX(team),z=PortalZ(team) };
        Equip(f);
        if(Open)
        {
            float x=f.x, z=f.z;
            Deploy(f,l,true);
            f.x=x; f.z=z;
        }
        else f.x=team==0 ? -12.6f : 12.6f;
        if(wild)
        {
            // It turns against its own castle and burns out after a short while.
            f.wild=true;
            f.owner=team;
            f.burn=WildLife;
            f.team=f.attacker=four ? Wild : 1-team;
            f.perk=f.extra=Perk.None;
            if(four) { f.dest=team; f.entry=l; f.viaCenter=false; }
            p.Escaped++;
            p.EscapeTime=elapsed;
        }
        else p.Summoned++;
        units.Add(f);
        impacts.Add(new Impact { x=f.x,z=f.z,radius=wild ? 2.4f : 1.6f,team=f.team,kind=3 });
    }

    // Wild demons burn out. Called before planning, so nobody aims at a ghost.
    void BurnOut()
    {
        for(int i=units.Count-1;i>=0;i--)
        {
            var f=units[i];
            if(!f.wild || (f.burn-=Dt)>0 && Alive(f.owner)) continue;
            impacts.Add(new Impact { x=f.x,z=f.z,radius=1.2f,team=f.team,kind=3 });
            if(selected==f) selected=null;
            units.RemoveAt(i);
        }
    }

    void Reap(Fighter dead)
    {
        if(dead.attacker<Sides && portals[dead.attacker]!=null && !dead.Worthless && Has(dead.attacker,Perk.Harvest))
            portals[dead.attacker].Souls++;
    }

    // ── Tainted ground ──────────────────────────────────────────────────
    public int TaintPower(int t) => TaintBase+TaintStep*economies[t].Walls;

    // Once a second. The ground ignores armor and cannot reach flying soldiers.
    void Scorch()
    {
        for(int t=0;t<Sides;t++)
        {
            if(!Infernal(t) || !Alive(t)) continue;
            if(Has(t,Perk.Creep) && !taints.Exists(g=>g.team==t)) Settle(t);
            // The home ground cools down like tired archers. The conquered one never dies out completely.
            float tired=Math.Max(0,1-Fatigue);
            int home=hp[t]>0 ? (int)(TaintPower(t)*tired) : 0, away=(int)(TaintPower(t)*Math.Max(.5f,tired));
            foreach(var f in units)
            {
                if(f.team==t || f.wild && f.owner==t || f.stats.flying || f.hp<=0) continue;
                int burn=home>0 && Distance2(f,HomeX(t),HomeZ(t))<=TaintRadius*TaintRadius ? home : 0;
                if(burn<away)
                    foreach(var g in taints)
                        if(g.team==t && Distance2(f,g.x,g.z)<=CreepRadius*CreepRadius) { burn=away; break; }
                if(burn==0) continue;
                if(f.race==Race.Stones) burn=(burn+1)/2;
                f.scorched=true;
                if(f.incoming<f.hp) f.attacker=t;
                f.incoming+=Learned(f,burn,Harm.Towers);
            }
        }
        foreach(var f in units) if(f.scorched && !OnTaint(f)) f.scorched=false;
    }
    bool OnTaint(Fighter f)
    {
        for(int t=0;t<Sides;t++)
            if(t!=f.team && Infernal(t) && hp[t]>0 && Distance2(f,HomeX(t),HomeZ(t))<=TaintRadius*TaintRadius) return true;
        foreach(var g in taints) if(g.team!=f.team && Distance2(f,g.x,g.z)<=CreepRadius*CreepRadius) return true;
        return false;
    }

    // Creeping Taint starts from its own barracks.
    void Settle(int team)
    {
        for(int l=0;l<Lanes;l++) taints.Add(new Taint { team=team,x=GateAtX(team,l),z=Open ? GateAtZ(team,l) : 0 });
    }

    // Fallen barracks become demon land, together with the road that leads to them.
    void Creep(int team,int slot)
    {
        if(!Has(team,Perk.Creep)) return;
        int t=slot%Sides, l=slot/Sides;
        if(arena!=null)
        {
            for(int i=0;i<3;i++) { AlongRoad(t,l,8+5*i,out float x,out float z); taints.Add(new Taint { team=team,x=x,z=z }); }
            return;
        }
        if(!four) { taints.Add(new Taint { team=team,x=t==0?-GateX:GateX,z=0 }); return; }
        for(int i=0;i<3;i++)
        {
            float d=7+6*i;
            taints.Add(new Taint { team=team,x=HomeX(t)+WayX(t,l)*d,z=HomeZ(t)+WayZ(t,l)*d });
        }
    }

    // ── Gold ────────────────────────────────────────────────────────────
    // Blood Pact: everything costs less, but the castle pays with its health.
    void Bleed(int team)
    {
        if(!Has(team,Perk.Pact)) return;
        int floor=CastleMax(team)/10;
        if(hp[team]>floor) hp[team]=Math.Max(floor,hp[team]-CastleMax(team)*PactBlood/100);
    }

    // ── The pair of heroes ──────────────────────────────────────────────
    public Hero Second(int team) => heroes[team+4];
    public Hero HeroOf(Fighter f) => heroes[f.team+(f.twin ? 4 : 0)];

    void BindPair()
    {
        for(int t=0;t<Sides;t++)
        {
            if(heroes[t+4]==null) continue;
            var a=heroes[t].Body; var b=heroes[t+4].Body;
            foreach(var f in new[]{ a,b }) if(f!=null) { f.bond=f.guard=0; f.close=f.apart=false; }
            if(a==null || b==null || a.hp<=0 || b.hp<=0) continue;
            bool near=Distance2(a,b.x,b.z)<=PairRadius*PairRadius, both=Has(t,Perk.Twins);
            int share=both ? TwinShare : 100;
            a.close=b.close=near || both;
            a.apart=b.apart=!near || both;
            if(a.close)
            {
                a.bond=b.bond=NearDamage*share/100;
                a.guard=b.guard=NearGuard*share/100;
            }
            if(!a.apart) continue;
            // The executioner feeds the witch with rage, and she mends his wounds.
            b.bond+=FarDamage*share/100;
            if(ticks%(30*FarPeriod)==0 && a.hp<a.stats.maxHp) a.mending+=a.stats.maxHp*FarHeal*share/10000;
        }
    }
}
