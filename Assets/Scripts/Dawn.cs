using System;
using System.Collections.Generic;

public partial class Fighter
{
    // Paladins: light on the weapon that fades into the breastplate, only for the picture.
    public float glare { get; internal set; }
    // Blows that must shine: the vow of Brother Severin.
    internal int vow;
    internal bool sworn, began;
    // Moon Elves: personal mana and its limit.
    public int moon, moonMax;
    // The mana has run out at least once.
    public bool waned;
    internal bool twinned, cracked;
    internal int blessed;
    // Shared clock of the two moon heroes, in ticks.
    internal int beam;
    // How brightly the eyes, the runes and the weapon shine, from 0 to 1.
    public float Glow => moonMax==0 ? 0 : Math.Min(1,moon/(float)Math.Max(1,Math.Min(30,moonMax)));
}

// The Paladins of Dawn live from the Flare, and the Moon Elves from mana that every soldier carries.
public partial class Battle
{
    public const int FlareChance=25, FlareOath=50, FlareHeal=8, FlareStep=3, MiraHeal=24, SeverinVow=3, LongRankHealth=90, PrayerReach=3, MiraReach=6;
    public const int MoonMana=30, WellStep=10, MoonCost=10, AstralDamage=10, VortexDamage=18, MirrorDamage=20, FullMoonMana=15, TideMana=20, NewMoonArmor=2, NaliaMana=10, MoonClock=12, BeamTargets=4;
    public const float VortexRadius=1.7f, MirrorRadius=1.8f, NaliaReach=6, StarReach=4, ChainReach=3.2f, BeamLength=9, BeamWidth=.8f, EclipseTime=8;

    // ── Paladins ────────────────────────────────────────────────────────
    int FlareLight(int t) => FlareHeal+FlareStep*economies[t].Tech(Upgrade.Glare);
    int Flare(Fighter u,Fighter target,int damage,ref Omen omen)
    {
        if(u.kind==1 && u.stats.trait==UnitStats.Trait.Pierce) omen.sunder=true;
        if(target==null && !(u.kind==2 && Has(u.team,Perk.GateBreakers))) return damage;
        bool hero=u.kind==Hero.Kind;
        if(hero && !u.patron && !u.sworn && u.hp*2<u.stats.maxHp) { u.sworn=true; u.vow=SeverinVow; }
        bool sure=u.vow>0 || !u.began && Has(u.team,Perk.DawnTrial);
        u.began=true;
        if(u.vow>0) u.vow--;
        int chance=u.hp*10<u.stats.maxHp*3 && Has(u.team,Perk.LastOath) ? FlareOath : FlareChance;
        if(!sure && !Lucky(chance)) return damage;
        u.glare=1;
        int heal=FlareLight(u.team);
        if(hero && u.patron) Mercy(u,heal-FlareHeal+MiraHeal,MiraReach);
        else if(u.hp>=u.stats.maxHp && Has(u.team,Perk.CommonPrayer)) Mercy(u,heal,PrayerReach);
        else u.mending+=heal;
        if(u.kind==1 && Has(u.team,Perk.SunSpear)) omen.pierce=true;
        return damage*3/2;
    }
    // The most wounded friend nearby.
    void Mercy(Fighter u,int heal,float reach)
    {
        Fighter best=null;
        int worst=0;
        foreach(var v in units)
        {
            if(v==u || v.team!=u.team || v.hp<=0) continue;
            int missing=v.stats.maxHp-v.hp-v.mending;
            if(missing<=worst || Distance2(v,u.x,u.z)>reach*reach) continue;
            worst=missing;
            best=v;
        }
        if(best!=null) best.mending+=heal;
    }

    // ── Moon Elves ──────────────────────────────────────────────────────
    public int MoonMost(int t) => MoonMana+WellStep*economies[t].Tech(Upgrade.Well)+(Has(t,Perk.FullMoon) ? FullMoonMana : 0);
    void Fill(Fighter u)
    {
        if(u.kind==Hero.Kind) { u.beam=ticks+(u.patron ? 0 : 30*MoonClock); return; }
        u.mana=0;
        u.moon=u.moonMax=MoonMost(u.team);
    }
    void Drink(Fighter u,int mana)
    {
        if(u.moonMax>0) u.moon=Math.Min(u.moonMax,u.moon+mana);
    }
    void Wane(Fighter u)
    {
        if(u.waned || u.moon>=(u.kind==0 || u.kind==2 ? 1 : MoonCost)) return;
        u.waned=true;
        if(Has(u.team,Perk.NewMoon)) u.hard+=NewMoonArmor;
    }
    int Moonlight(Fighter u,Fighter target,int damage,ref Omen omen)
    {
        if(target==null || u.kind==Hero.Kind || u.moon<MoonCost || u.kind==0 || u.kind==2) return damage;
        u.moon-=MoonCost;
        switch(u.kind)
        {
            case 1:
                damage+=AstralDamage;
                omen.astral=true;
                if(!u.twinned && Has(u.team,Perk.TwinStars)) { u.twinned=true; omen.chain=1; }
                break;
            case 3: omen.chain=2; omen.astral=true; break;
            case Griffin: bursts.Add(new Burst { team=u.team,x=target.x,z=target.z,damage=VortexDamage+u.bonus,radius=VortexRadius }); break;
        }
        Wane(u);
        return damage;
    }
    // The barrier of guards and knights takes one point of damage for one point of mana.
    static int Barrier(Fighter v,int damage)
    {
        if(v.moon<=0 || damage<=0 || v.kind!=0 && v.kind!=2) return damage;
        int taken=Math.Min(v.moon,damage);
        v.moon-=taken;
        if(v.moon==0) v.cracked=true;
        return damage-taken;
    }
    // The shot jumps to the next enemies near the one it has hit.
    void Chain(Shot shot,Fighter first)
    {
        var done=new List<Fighter> { first };
        var from=first;
        for(int n=0;n<shot.chain;n++)
        {
            Fighter next=null;
            float best=ChainReach*ChainReach;
            foreach(var v in units)
            {
                if(v.team==shot.team || v.hp<=0 || done.Contains(v)) continue;
                float d=Distance2(v,from.x,from.z);
                if(d<best) { best=d; next=v; }
            }
            if(next==null) return;
            done.Add(next);
            from=next;
            impacts.Add(new Impact { x=next.x,z=next.z,radius=.4f,kind=shot.kind,team=shot.team });
            Hurt(next,shot.kind==3 ? shot.damage*7/10 : shot.damage,shot.type,shot.team,shot);
        }
    }

    void Shine()
    {
        bool elves=false;
        for(int t=0;t<Sides;t++) elves|=races[t]==Race.Moon;
        foreach(var u in units)
        {
            if(u.glare>0) u.glare=Math.Max(0,u.glare-Dt*1.2f);
            if(u.dull>0) u.dull=Math.Max(0,u.dull-Dt);
            if(!elves || u.race!=Race.Moon || u.hp<=0 || u.team>=Sides || races[u.team]!=Race.Moon) continue;
            if(u.kind==Hero.Kind) { Conduct(u); continue; }
            if(u.cracked)
            {
                u.cracked=false;
                if(Has(u.team,Perk.SilverMirrors)) bursts.Add(new Burst { team=u.team,x=u.x,z=u.z,damage=MirrorDamage+u.bonus,radius=MirrorRadius });
                Wane(u);
            }
            // A deeper well reaches soldiers on the field as well, but does not fill them.
            u.moonMax=Math.Max(u.moonMax,MoonMost(u.team));
            int rest=economies[u.team].Tech(Upgrade.Rest);
            if(rest>0 && (ticks+u.id)%(rest>1 ? 30 : 60)==0) Drink(u,1);
        }
    }
    void Conduct(Fighter u)
    {
        if(ticks<u.beam || u.stun>0) return;
        if(!u.patron)
        {
            // Nalia counts only the seconds of a fight around her.
            if(u.targetId==-1) { u.beam++; return; }
            bool any=false;
            for(int n=0;n<3;n++)
            {
                Fighter best=null;
                int most=0;
                foreach(var v in units)
                {
                    if(v.team!=u.team || v.hp<=0 || v.moonMax==0 || v.blessed==ticks || Distance2(v,u.x,u.z)>NaliaReach*NaliaReach) continue;
                    if(v.moonMax-v.moon<=most) continue;
                    most=v.moonMax-v.moon;
                    best=v;
                }
                if(best==null) break;
                best.blessed=ticks;
                Drink(best,NaliaMana);
                best.healFlash=1;
                any=true;
            }
            if(any) { u.beam=ticks+30*MoonClock; impacts.Add(new Impact { x=u.x,z=u.z,radius=2,team=u.team,kind=3,wave=true }); }
            return;
        }
        Fighter first=null;
        float near=u.stats.range*u.stats.range;
        foreach(var v in units)
        {
            if(v.team==u.team || v.hp<=0) continue;
            float d=Distance2(v,u.x,u.z);
            if(d<near) { near=d; first=v; }
        }
        if(first==null) return;
        u.beam=ticks+30*MoonClock;
        u.attack=1;
        float dx=first.x-u.x, dz=first.z-u.z, len=Math.Max(.01f,(float)Math.Sqrt(dx*dx+dz*dz));
        dx/=len; dz/=len;
        var line=new List<Fighter>();
        foreach(var v in units)
        {
            if(v.team==u.team || v.hp<=0) continue;
            float x=v.x-u.x, z=v.z-u.z, along=x*dx+z*dz;
            if(along>=0 && along<=BeamLength && Math.Abs(x*dz-z*dx)<=BeamWidth) line.Add(v);
        }
        line.Sort((a,b)=>{ int c=Distance2(a,u.x,u.z).CompareTo(Distance2(b,u.x,u.z)); return c!=0 ? c : a.id.CompareTo(b.id); });
        for(int i=0;i<line.Count && i<BeamTargets;i++)
        {
            Smite(line[i],u.Damage*2,u.team);
            impacts.Add(new Impact { x=line[i].x,z=line[i].z,radius=.6f,team=u.team,kind=3 });
        }
    }
    // Falling Stars: half of the unused mana goes to three friends nearby.
    void Scatter(Fighter u)
    {
        if(u.race!=Race.Moon || u.moon<2 || !Has(u.team,Perk.FallingStars)) return;
        int share=Math.Max(1,u.moon/2/3), n=0;
        foreach(var v in units)
        {
            if(v.team!=u.team || v.hp<=0 || v.moon>=v.moonMax || Distance2(v,u.x,u.z)>StarReach*StarReach) continue;
            Drink(v,share);
            if(++n==3) break;
        }
    }
}
