using System;
using System.Collections.Generic;

public enum Nightmare { Terror, Beast, Dominion }

// Souls in the urns of one side and everything its Ancient One can do with them.
public sealed class Abyss
{
    // Souls in every urn, one for each barracks.
    public readonly int[] urns=new int[4];
    public int Souls => urns[0]+urns[1]+urns[2]+urns[3];
    // Seconds of the Vision, and of the weakness after it.
    public float Vision { get; internal set; }
    public float Fallen { get; internal set; }
    internal readonly int[] ready=new int[3];
    internal int drainReady, seized, eaten;
    public int Drained { get; internal set; }
    public int Seized { get; internal set; }
    public float DrainTime { get; internal set; }=-100;
}

public partial class Fighter
{
    // A stolen soldier of another race.
    public bool thrall;
    // Never moves from its summoning place behind the castle.
    public bool rooted;
    // Without a body for good: it came out of a rift.
    public bool faint;
    internal UnitStats whole;
    internal int stage=-1, drained=-1;
    // The puppeteer who holds the strings, and the side the soldier came from.
    internal Fighter master;
    internal int origin=-1;
}

// The Bodiless: whispers at first, monsters at the end. Their urns collect souls for the Ancient One, who never leaves the castle.
public partial class Battle
{
    static readonly int[] stageHealth={ 70,86,108,134 }, stageAttack={ 55,78,108,142 }, stageEvade={ 40,26,12,0 };
    public static readonly string[] StageNames={ "Szept","Cień","Postać","Zgroza" };
    public const int UrnLimit=24, UrnDeep=40, FloodLimit=8, ThrallLimit=6, ThrallEvery=4, ThinVeil=12;
    public const int DrainPeriod=10, DrainHungry=7, DrainDamage=3, BestiaEvery=6, BestiaLimit=3, BodilessWalls=112;
    public const int VisionTime=14, FallTime=20;
    public const float SeizeReach=5, PuppetReach=6, TerrorSlow=4;
    static readonly int[] dreamCost={ 10,16,28 }, dreamRest={ 20,16,45 };
    public readonly Abyss[] abysses=new Abyss[4];
    public bool Bodiless(int t) => Is(t,Race.Bodiless);
    void ResetVoid()
    {
        for(int t=0;t<4;t++) abysses[t]=t<Sides && Bodiless(t) && economies!=null ? new Abyss() : null;
    }

    // ── Manifestation ───────────────────────────────────────────────────
    public int Manifest(int t) => abysses[t]==null ? 0 : abysses[t].Vision>0 ? 3 : Math.Max(0,Math.Min(3,economies[t].Tech(Upgrade.Manifest))-(abysses[t].Fallen>0 ? 1 : 0));
    // The body of one soldier. Health keeps its share when the stage changes.
    void Shape(Fighter u,bool fresh=false)
    {
        if(abysses[u.team]==null || u.race!=Race.Bodiless || u.kind==Hero.Kind || u.form==7) return;
        int stage=u.faint ? 0 : Manifest(u.team);
        if(!fresh && stage==u.stage) return;
        if(u.whole==null) u.whole=u.stats;
        int max=u.stats.maxHp;
        u.stage=stage;
        u.stats=u.whole.Scaled(stageHealth[stage],stageAttack[stage]);
        u.hp=Math.Max(1,(int)((long)u.hp*u.stats.maxHp/max));
        u.evade=stageEvade[stage]+(Has(u.team,Perk.ThinVeil) ? ThinVeil : 0);
    }

    // ── Urns ────────────────────────────────────────────────────────────
    public int UrnMost(int t) => Has(t,Perk.DeepUrns) ? UrnDeep : UrnLimit;
    void Pour(int t,int l,int souls)
    {
        // A broken urn holds nothing, so the soul looks for another one.
        for(int k=0;k<Lanes;k++)
        {
            int i=(l+k)%Lanes;
            if(gateHp[Slot(t,i)]<=0 || abysses[t].urns[i]>=UrnMost(t)) continue;
            abysses[t].urns[i]=Math.Min(UrnMost(t),abysses[t].urns[i]+souls);
            return;
        }
    }
    bool Pay(int t,int souls)
    {
        var rift=abysses[t];
        if(rift.Souls<souls) return false;
        while(souls>0)
        {
            int full=0;
            for(int l=1;l<4;l++) if(rift.urns[l]>rift.urns[full]) full=l;
            int n=Math.Min(rift.urns[full],Math.Max(1,souls/2));
            rift.urns[full]-=n;
            souls-=n;
        }
        return true;
    }
    // The urn breaks: its souls flood the road once, and only whispers come out of the rift later.
    void Shatter(int slot)
    {
        int t=slot%Sides, l=slot/Sides;
        if(abysses[t]==null || !Alive(t)) return;
        int n=Math.Min(FloodLimit,2+abysses[t].urns[l]/4);
        abysses[t].urns[l]=0;
        float x=Open ? GateAtX(t,l) : t==0 ? -GateX : GateX, z=Open ? GateAtZ(t,l) : GateZ;
        impacts.Add(new Impact { x=x,z=z,radius=3,team=t,kind=3,wave=true });
        for(int k=0;k<n;k++)
        {
            double a=2*Math.PI*k/n;
            var f=Bear(t,0,0,l,x+1.6f*(float)Math.Cos(a),z+1.6f*(float)Math.Sin(a));
            f.faint=true;
            Shape(f,true);
            newborn.Add(f);
        }
    }
    public bool Torn(int t,int l) => abysses[t]!=null && gateHp[Slot(t,l)]==0;

    // ── Souls and stolen bodies ─────────────────────────────────────────
    int Thralls(int t) { int n=0; foreach(var u in units) if(u.thrall && u.team==t) n++; return n; }
    static bool Seizable(Fighter u) => !u.beast && u.kind<=3 && !u.Worthless && u.parts==null && u.cores==null && !u.keeper && !u.fiend && u.team!=Wild;
    void Swallow(Fighter u)
    {
        // Whoever held the strings has fallen, so the puppet is free again.
        if(u.Is(Race.Bodiless,6)) foreach(var v in units) if(v.master==u) Release(v);
        if(u.team<Sides && abysses[u.team]!=null && u.race==Race.Bodiless && !u.faint)
        {
            if(u.rooted) for(int l=0;l<4;l++) abysses[u.team].urns[l]/=2;
            else if(u.kind!=Hero.Kind && u.form!=7) Pour(u.team,u.lane,1);
        }
        int t=u.attacker;
        if(t>=Sides || t==u.team || abysses[t]==null || !Alive(t)) return;
        if(!u.Worthless) Pour(t,Front(t,u),u.kind==Hero.Kind ? 4 : u.kind>1 ? 2 : 1);
        if(u.drained==ticks)
        {
            if(++abysses[t].eaten%BestiaEvery==0 && Bestias(t)<BestiaMost(t)) newborn.Add(Bear(t,7,2,Front(t,u),u.x,u.z,Nearest(t,u)));
            return;
        }
        if(Manifest(t)<2 || !Seizable(u) || Nearest(t,u,SeizeReach)==null) return;
        if(++abysses[t].seized%ThrallEvery!=0 || Thralls(t)>=ThrallLimit) return;
        var f=new Fighter { id=++nextId,team=t,race=u.race,kind=u.kind,form=u.form,stats=u.whole ?? u.stats,thrall=true,attacker=four ? t : 1-t,x=u.x,z=u.z };
        f.hp=Math.Max(1,f.stats.maxHp/2);
        Lead(f,Nearest(t,u),Front(t,u));
        newborn.Add(f);
        abysses[t].Seized++;
        impacts.Add(new Impact { x=u.x,z=u.z,radius=.9f,team=t,kind=3 });
    }
    Fighter Nearest(int t,Fighter to,float reach=9)
    {
        Fighter near=null;
        float best=reach*reach;
        foreach(var f in units)
        {
            if(f.team!=t || f.hp<=0 || f.rooted || f.recall || f.beast || f==to) continue;
            float d=Distance2(f,to.x,to.z);
            if(d<best) { best=d; near=f; }
        }
        return near;
    }
    void Turn(Fighter v,int t,Fighter path)
    {
        if(selected==v) selected=null;
        v.team=t;
        v.thrall=true;
        v.recall=false;
        v.targetId=-1;
        v.attacker=four ? t : 1-t;
        v.incoming=0;
        Lead(v,path,Front(t,v));
    }
    void Release(Fighter v)
    {
        v.master=null;
        if(v.origin<0 || !Alive(v.origin)) return;
        int back=v.origin;
        v.origin=-1;
        Turn(v,back,Nearest(back,v));
        v.thrall=false;
    }

    // ── The Ancient One ─────────────────────────────────────────────────
    void Root(Fighter f)
    {
        if(abysses[f.team]==null) return;
        f.rooted=true;
        f.x=SeatX(f.team); f.z=SeatZ(f.team);
        f.viaCenter=false;
        abysses[f.team].drainReady=ticks+30*DrainEvery(f.team);
    }
    // The great summoning place stands where other races have their tower.
    public float SeatX(int t) => HomeX(t)+(HomeX(t)<0 ? -1 : 1)*(four ? 5.1f : arena!=null ? 5.6f : 4.6f);
    public float SeatZ(int t) => four ? HomeZ(t)+(HomeZ(t)<0 ? -1.2f : 1.2f) : arena!=null ? 2.2f : 2.6f;
    // From 0 for a fresh hero to 1 at the last ordinary level. The picture grows with it.
    public float Might(int t) => Math.Min(1,(heroes[t].Level-1)/(Hero.MaxLevel-1f));
    public int DrainEvery(int t) => Has(t,Perk.HungryVoid) ? DrainHungry : DrainPeriod;
    // Weak when the urns are empty.
    public int DrainPower(int t) => DrainDamage+heroes[t].Level/3+2*economies[t].Tech(Upgrade.Souls)+abysses[t].Souls/16;
    public int DrainWait(int t) => Math.Max(0,(abysses[t].drainReady-ticks+29)/30);
    int Bestias(int t) { int n=0; foreach(var u in units) if(u.team==t && u.Is(Race.Bodiless,7)) n++; foreach(var u in newborn) if(u.team==t && u.Is(Race.Bodiless,7)) n++; return n; }
    public int BestiaMost(int t) => BestiaLimit+(Has(t,Perk.BeastHerd) ? 3 : 0);
    public int DreamPrice(int t,Nightmare dream) => dreamCost[(int)dream]*(Has(t,Perk.LongDream) ? 65 : dream==Nightmare.Beast && Has(t,Perk.BeastHerd) ? 70 : 100)/100;
    public int DreamWait(int t,Nightmare dream) => Math.Max(0,(abysses[t].ready[(int)dream]-ticks+29)/30);
    IEnumerable<Fighter> OnRoad(int t,int l)
    {
        foreach(var v in units) if(v.team!=t && v.team<4 && v.hp>0 && !v.keeper && !v.rooted && (four ? v.dest==t && v.entry==l : arena==null || v.lane==l)) yield return v;
    }
    public int DreamTargets(int t,int l) { int n=0; foreach(var v in OnRoad(t,l)) n++; return n; }
    public bool CanDream(int t,Nightmare dream,int l)
    {
        if(economies==null || Ended || t<0 || t>=Sides || abysses[t]==null || !Alive(t) || l<0 || l>=Lanes || dream<Nightmare.Terror || dream>Nightmare.Dominion) return false;
        var old=heroes[t].Body;
        return old!=null && old.hp>0 && DreamWait(t,dream)==0 && abysses[t].Souls>=DreamPrice(t,dream) &&
            (dream==Nightmare.Beast ? Bestias(t)<BestiaMost(t) : DreamTargets(t,l)>0);
    }
    public bool DreamOf(int t,Nightmare dream,int l)
    {
        if(!CanDream(t,dream,l) || !Pay(t,DreamPrice(t,dream))) return false;
        abysses[t].ready[(int)dream]=ticks+30*dreamRest[(int)dream];
        if(dream==Nightmare.Beast)
        {
            // Beasts step out of the crack at the edge of the own land.
            var f=Bear(t,7,2,l,Open ? GateAtX(t,l) : t==0 ? -9 : 9,Open ? GateAtZ(t,l) : 0);
            units.Add(f);
            impacts.Add(new Impact { x=f.x,z=f.z,radius=2,team=t,kind=3,wave=true });
            return true;
        }
        var road=new List<Fighter>(OnRoad(t,l));
        if(dream==Nightmare.Terror)
        {
            foreach(var v in road) { v.chilled=true; v.numb=Math.Max(v.numb,(int)TerrorSlow+2); if(!v.beast && v.kind!=Hero.Kind) v.daze=Math.Max(v.daze,1); }
            return true;
        }
        road.RemoveAll(v => !Seizable(v));
        road.Sort((a,b)=>{ int c=Distance2(a,HomeX(t),HomeZ(t)).CompareTo(Distance2(b,HomeX(t),HomeZ(t))); return c!=0 ? c : a.id.CompareTo(b.id); });
        int free=Math.Max(0,Math.Min(4,ThrallLimit+2-Thralls(t)));
        for(int i=0;i<road.Count && i<free;i++) { Turn(road[i],t,null); abysses[t].Seized++; }
        return true;
    }

    void Dream()
    {
        for(int t=0;t<Sides;t++)
        {
            var rift=abysses[t];
            if(rift==null || !Alive(t)) continue;
            if(rift.Vision>0) { if((rift.Vision-=Dt)<=0) { rift.Vision=0; rift.Fallen=FallTime; } }
            else if(rift.Fallen>0) rift.Fallen=Math.Max(0,rift.Fallen-Dt);
            if(ticks%5==0) foreach(var u in units) if(u.team==t) Shape(u);
            // Standing urns draw a soul from the ground now and then.
            if(ticks%(30*12)==0) for(int l=0;l<Lanes;l++) if(gateHp[Slot(t,l)]>0) rift.urns[l]=Math.Min(UrnMost(t),rift.urns[l]+1);
            var old=heroes[t].Body;
            if(old!=null && old.hp>0 && ticks>=rift.drainReady)
            {
                rift.drainReady=ticks+30*DrainEvery(t);
                rift.DrainTime=elapsed;
                int power=DrainPower(t);
                foreach(var v in units)
                {
                    if(!Hostile(v,t) || v.beast && v.team==Wild) continue;
                    if(v.incoming<v.hp && v.incoming+power>=v.hp) v.drained=ticks;
                    Smite(v,power,t);
                    rift.Drained+=power;
                }
            }
            if(!Has(t,Perk.Puppeteers) || ticks%30!=0) continue;
            foreach(var p in units.ToArray())
            {
                if(p.team!=t || !p.Is(Race.Bodiless,6) || p.hp<=0 || p.stun>0 || (ticks/30+p.id)%4!=0 || Thralls(t)>=ThrallLimit) continue;
                bool busy=false;
                Fighter best=null;
                float near=PuppetReach*PuppetReach;
                foreach(var v in units)
                {
                    if(v.master==p) { busy=true; break; }
                    if(v.team==t || v.hp<=0 || v.kind>2 || !Seizable(v)) continue;
                    float d=Distance2(v,p.x,p.z);
                    if(d<near) { near=d; best=v; }
                }
                if(busy || best==null) continue;
                best.origin=best.team;
                best.master=p;
                Turn(best,t,p);
                p.attack=1;
                rift.Seized++;
            }
        }
    }
}
