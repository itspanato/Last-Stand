using System;
using System.Collections.Generic;

// The Stone Circle. Every soldier carries a rune, and its aura strengthens the others around him.
// The same auras stack in layers, so one big group is worth far more than its soldiers one by one.
public partial class Battle
{
    public const int StoneStats=SproutStats+1;
    // Layers of one aura that soldiers can stack on each other. Buildings, camps and the hero go beyond it.
    public const int LayerLimit=3;
    public const float AuraRadius=3, AuraPeriod=1f/3, HeartRadius=5, WideHeart=7, GloomRadius=3.5f, EchoRadius=3, EchoTime=8, GateRadius=6, GateCharge=12, WaveRadius=9;
    public const int GloomLimit=4, GloomStep=10, WavePeriod=4, WaveDamage=70, GateGuard=5;

    // The place where a lodestone fell keeps its aura for a while.
    public sealed class Echo { public int team; public float x, z, time; }
    public readonly List<Echo> echoes=new List<Echo>();
    readonly List<Fighter>[] circle={ new List<Fighter>(), new List<Fighter>(), new List<Fighter>(), new List<Fighter>() };
    readonly List<Fighter> dimmers=new List<Fighter>();

    public bool Stony(int team) => races[team]==Race.Stones;
    // The gate opens half as often, but lets out two waves at once.
    public int WaveTimes(int team) => economies!=null && Stony(team) ? 2 : 1;
    public int Layers(int team) => LayerLimit+economies[team].Tech(Upgrade.Depth);
    public float Reach(int team) => AuraRadius+.4f*economies[team].Tech(Upgrade.Reach);
    public float HeartReach(int team) => magic[team].Choice==Perk.Heart ? WideHeart : HeartRadius;
    // Layers shared by the hero, spread over four auras: attack, armour, healing, pace.
    public int HeartLayers(int team) => magic[team].Choice==Perk.Heart ? 3+heroes[team].Level : 1+heroes[team].Level/2;
    // Layers that every standing gate gives to soldiers around it.
    public int GateLayers(int team,int l) => (economies[team].Level(l)+1)/2;

    void ResetAuras()
    {
        echoes.Clear();
        foreach(var c in circle) c.Clear();
        dimmers.Clear();
    }

    // Three times a second. Layers are fixed between the counts, so attack order never matters.
    void RaiseAuras()
    {
        if(ticks%10!=0) return;
        bool any=false;
        for(int t=0;t<Sides;t++) any|=Stony(t);
        if(!any) return;
        for(int i=echoes.Count-1;i>=0;i--) if((echoes[i].time-=AuraPeriod)<=0) echoes.RemoveAt(i);
        foreach(var c in circle) c.Clear();
        dimmers.Clear();
        foreach(var u in units)
        {
            u.gloom=0;
            if(u.race!=Race.Stones || u.hp<=0) continue;
            circle[u.team].Add(u);
            if(u.Dimmer) dimmers.Add(u);
        }
        for(int t=0;t<Sides;t++) if(Stony(t) && circle[t].Count>0) Resonate(t);
        foreach(var d in dimmers)
            foreach(var v in units)
                if(v.team!=d.team && v.gloom<GloomLimit && Distance2(v,d.x,d.z)<=GloomRadius*GloomRadius) v.gloom++;
    }

    void Resonate(int t)
    {
        var all=circle[t];
        var e=economies[t];
        int limit=Layers(t);
        float reach=Reach(t);
        var heart=heroes[t].Body;
        int shared=heart!=null && heart.hp>0 ? HeartLayers(t) : 0;
        float wide=HeartReach(t);
        int holy=magic[t].Choice==Perk.Menhirs ? Owned(t) : 0;
        int rage=8+3*e.Tech(Upgrade.Rage), haste=3+e.Tech(Upgrade.Haste), ward=3+e.Tech(Upgrade.Ward), life=2+e.Tech(Upgrade.Life);
        foreach(var u in all)
        {
            u.rage=u.haste=u.ward=u.life=0;
            foreach(var c in all)
            {
                if(c==u || c.kind==Hero.Kind) continue;
                float r=reach+c.stats.auraReach, x=c.x-u.x;
                if(x>r || x<-r || Distance2(c,u.x,u.z)>r*r) continue;
                int n=1+c.stats.auraExtra;
                switch(c.kind)
                {
                    case 0: u.rage+=n; break;
                    case 1: u.haste+=n; break;
                    case 2: u.ward+=n; break;
                    case 3: u.life+=n; break;
                    default: u.rage+=n; u.haste+=n; u.ward+=n; u.life+=n; break;
                }
            }
            foreach(var echo in echoes)
                if(echo.team==t && Distance2(u,echo.x,echo.z)<=EchoRadius*EchoRadius) u.rage++;
            u.rage=Math.Min(limit,u.rage);
            u.haste=Math.Min(limit,u.haste);
            u.ward=Math.Min(limit,u.ward);
            u.life=Math.Min(limit,u.life);

            // Beyond the limit: the charge taken from the gate, the hero and holy camps.
            u.sparkTime=Math.Max(0,u.sparkTime-AuraPeriod);
            if(u.sparkTime<=0) u.spark=0;
            for(int l=0;l<Lanes;l++)
                if(gateHp[Slot(t,l)]>0 && Distance2(u,HomeGateX(t,l),HomeGateZ(t,l))<=GateRadius*GateRadius && GateLayers(t,l)>=u.spark)
                {
                    u.spark=GateLayers(t,l);
                    u.sparkTime=GateCharge;
                }
            int near=shared>0 && u!=heart && Distance2(heart,u.x,u.z)<=wide*wide ? shared : 0;
            u.rage+=u.spark+(near+3)/4+(holy>0?1:0);
            u.ward+=u.spark+(near+2)/4+(holy>1?1:0);
            u.life+=u.spark+(near+1)/4+(holy>2?1:0);
            u.haste+=u.spark+near/4+(holy>3?1:0);

            u.fury=u.rage*rage/2+2*e.Mastery;
            u.swift=u.haste*haste;
            u.shell=(u.ward*ward+2)/5;
            u.mend=(u.life*life+1)/3;
        }
    }
    float HomeGateX(int t,int l) => four ? GX(t,l) : t==0 ? -GateX : GateX;
    float HomeGateZ(int t,int l) => four ? GZ(t,l) : GateZ;

    // The castle circle has no archers. Its wave strikes everyone around at the same time.
    public int WavePower(int t) => (int)((WaveDamage+6*economies[t].Walls)*Math.Max(0,1-Fatigue));
    void Pulse(int t)
    {
        if(ticks%(30*WavePeriod)!=0) return;
        int damage=WavePower(t);
        if(damage<=0) return;
        float x=HomeX(t), z=HomeZ(t);
        bool hit=false;
        foreach(var f in units)
        {
            if(f.team==t || f.hp<=0 || Distance2(f,x,z)>WaveRadius*WaveRadius) continue;
            Hurt(f,damage,burstType,t,null);
            f.chilled=true;
            hit=true;
        }
        if(hit) impacts.Add(new Impact { x=x,z=z,radius=WaveRadius,team=t,kind=3,wave=true });
    }

    // The hero never strikes a single target. His pulse reaches everyone in range, also in the air.
    void Throb(Fighter u)
    {
        float r=u.stats.range+.4f;
        impacts.Add(new Impact { x=u.x,z=u.z,radius=r,team=u.team,kind=3,wave=true });
        foreach(var v in units)
            if(v.team!=u.team && v.hp>0 && Distance2(v,u.x,u.z)<=r*r) Hurt(v,u.Damage,u.stats.damageType,u.team,null);
    }

    // Standing gates hold the castle circle together.
    int Bound(int t,int damage)
    {
        if(economies==null || !Stony(t)) return damage;
        int n=0;
        for(int l=0;l<Lanes;l++) if(gateHp[Slot(t,l)]>0) n++;
        return Math.Max(1,damage*(100-GateGuard*n)/100);
    }
}
