using System;
using System.Collections.Generic;

// The welding of machines on one side.
public sealed class Welder
{
    internal int ready;
    public int Merged { get; internal set; }
    public int Fused { get; internal set; }
    public float MergeTime { get; internal set; }=-100;
}

public partial class Fighter
{
    // Inside a colossus: presses, throwers, eyes, tinmen and automata.
    public int[] cores;
    // People who were forced into this machine.
    public int fused;
    public bool Machine => race==Race.Net && kind!=Hero.Kind && !(kind<2 && NewForm<Kin.HeroForm);
}

// The Net: a mind of wires took over people. They heal, their machines do not, but up to three machines can become one.
public partial class Battle
{
    public const int MergeLimit=3, MergeRest=20, MergeRestWelding=10, MergeRepair=40, LinkStep=8, ColossusSiege=60, FuseShare=80, FuseLimit=2, HumanHeal=2, LinkFury=12;
    public const float MergeRadius=3.6f, FuseRadius=4.5f, LinkRadius=4;
    public readonly Welder[] welders=new Welder[4];
    void ResetNet()
    {
        for(int t=0;t<4;t++) welders[t]=t<Sides && Is(t,Race.Net) && economies!=null ? new Welder() : null;
    }
    static int CoreOf(Fighter u) => u.NewForm==2 ? 0 : u.NewForm==3 ? 1 : u.NewForm==4 ? 2 : u.NewForm==6 ? 3 : 4;
    static bool Joins(Fighter u,int t) => u.team==t && u.hp>0 && u.Machine && u.cores==null;
    public int MergeWait(int t) => welders[t]==null ? 0 : Math.Max(0,(welders[t].ready-ticks+29)/30);

    // The machines that would join at this place, nearest first.
    public List<Fighter> Mergers(int t,float x,float z)
    {
        var all=new List<Fighter>();
        foreach(var u in units) if(Joins(u,t) && Distance2(u,x,z)<=MergeRadius*MergeRadius) all.Add(u);
        all.Sort((a,b)=>{ int c=Distance2(a,x,z).CompareTo(Distance2(b,x,z)); return c!=0 ? c : a.id.CompareTo(b.id); });
        if(all.Count>MergeLimit) all.RemoveRange(MergeLimit,all.Count-MergeLimit);
        return all;
    }
    // The best place on a road, or on any road for a negative line. Damaged machines gain the most.
    public bool BestMerge(int t,int line,out float x,out float z)
    {
        x=z=0;
        int best=0;
        if(welders[t]==null) return false;
        foreach(var u in units)
        {
            if(!Joins(u,t) || line>=0 && u.lane!=line) continue;
            var group=Mergers(t,u.x,u.z);
            if(group.Count<2) continue;
            int score=100*group.Count;
            foreach(var f in group) score+=60-60*f.hp/f.stats.maxHp;
            if(score<=best) continue;
            best=score;
            x=u.x; z=u.z;
        }
        return best>0;
    }
    public bool CanMerge(int t,float x,float z) => economies!=null && !Ended && t>=0 && t<Sides && welders[t]!=null && Alive(t) && MergeWait(t)==0 && Mergers(t,x,z).Count>1;
    public bool Merge(int t,float x,float z)
    {
        if(!CanMerge(t,x,z)) return false;
        var parts=Mergers(t,x,z);
        var cores=new int[5];
        int most=0, left=0, damage=0;
        float cx=0, cz=0;
        foreach(var u in parts)
        {
            cores[CoreOf(u)]++;
            most+=u.stats.maxHp;
            left+=u.hp;
            damage+=u.stats.damage;
            cx+=u.x/parts.Count; cz+=u.z/parts.Count;
        }
        int repair=Has(t,Perk.Welding) ? 100 : MergeRepair, strength=110+LinkStep*economies[t].Tech(Upgrade.Link);
        left+=(most-left)*repair/100;
        var s=Troops(t)[Stat(Race.Net,8)].Copy();
        s.maxHp=most*strength/100;
        s.damage=damage*strength/125;
        s.armor+=cores[0]+cores[3]/2;
        s.moveSpeed+=.2f*cores[2];
        if(cores[1]>0) { s.range=5+.6f*cores[1]; s.detection=s.range+1.2f; s.projectileSpeed=9; s.splash+=.25f*cores[1]; }
        else if(cores[2]+cores[4]>0) { s.range=3.4f; s.detection=6; s.projectileSpeed=12; }
        s.splash+=.3f*cores[3];
        s.attackInterval*=1-.12f*cores[4];
        var f=Bear(t,8,2,parts[0].lane,cx,cz,parts[0],s);
        f.cores=cores;
        f.hp=Math.Max(1,(int)((long)s.maxHp*left/most));
        foreach(var u in parts)
        {
            f.fused+=u.fused;
            if(selected==u) selected=f;
            units.Remove(u);
        }
        units.Add(f);
        welders[t].ready=ticks+30*(Has(t,Perk.Welding) ? MergeRestWelding : MergeRest);
        welders[t].Merged++;
        welders[t].MergeTime=elapsed;
        impacts.Add(new Impact { x=cx,z=cz,radius=2.2f,team=t,kind=3,wave=true });
        return true;
    }

    // Once a second: people heal, the common link makes them braver, and progress cannot be stopped.
    void Weave()
    {
        if(ticks%30!=0) return;
        for(int t=0;t<Sides;t++)
        {
            if(welders[t]==null || !Alive(t)) continue;
            bool link=Has(t,Perk.SharedLink), progress=Has(t,Perk.Progress);
            List<Fighter> taken=null;
            foreach(var u in units)
            {
                if(u.team!=t || u.race!=Race.Net || u.hp<=0) continue;
                if(u.Machine)
                {
                    // Whoever carries people inside slowly burns out.
                    if(u.fused>0) { u.incoming+=Math.Max(1,u.stats.maxHp*u.fused/150); u.attacker=four ? t : 1-t; }
                    continue;
                }
                Fighter near=null;
                float best=FuseRadius*FuseRadius;
                if(link || progress)
                    foreach(var m in units)
                    {
                        if(m.team!=t || !m.Machine || m.hp<=0) continue;
                        float d=Distance2(m,u.x,u.z);
                        if(d<best) { best=d; near=m; }
                    }
                bool linked=link && near!=null;
                u.fury=linked ? LinkFury : 0;
                if(u.hp<u.stats.maxHp) u.hp=Math.Min(u.stats.maxHp,u.hp+HumanHeal*(linked ? 2 : 1));
                if(!progress || near==null || u.kind==Hero.Kind || u.hp*100>u.stats.maxHp*35 || near.fused>=FuseLimit) continue;
                near.stats=near.stats.Copy();
                int gain=u.stats.maxHp*FuseShare/100;
                near.stats.maxHp+=gain;
                near.stats.damage+=u.stats.damage*FuseShare/100;
                near.hp+=gain;
                near.fused++;
                welders[t].Fused++;
                (taken??=new List<Fighter>()).Add(u);
                impacts.Add(new Impact { x=near.x,z=near.z,radius=1.1f,team=t,kind=3 });
            }
            if(taken!=null) foreach(var u in taken) { if(selected==u) selected=null; units.Remove(u); }
        }
    }
    void Dismantle(Fighter u)
    {
        if(u.cores==null || welders[u.team]==null || !Has(u.team,Perk.SpareCore)) return;
        // One press climbs out of the wreck.
        var f=Bear(u.team,2,2,u.lane,u.x,u.z,u);
        f.hp=f.stats.maxHp*60/100;
        newborn.Add(f);
    }
}
