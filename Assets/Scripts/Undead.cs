using System;
using System.Collections.Generic;

// What is left of a fallen soldier. It waits for the cathedral bell, a necromancer or the bell-ringer.
public sealed class Bones
{
    public int team, id;
    public float x, z, age;
    // A fallen eternal warden comes back as a warden, not as a weak skeleton.
    public bool warden;
    internal bool called;
    internal int lane, dest, entry;
    internal bool viaCenter;
}

// The cathedral bell. All bones of the side rise together when it tolls.
public sealed class Bell
{
    // Whole seconds to the next toll, already counting how fast the bell swings now.
    public int Wait { get; internal set; }
    public int Tolls { get; internal set; }
    public int Raised { get; internal set; }
    public int LastRaised { get; internal set; }
    public float TollTime { get; internal set; }=-100;
    internal float work;
}

// The undead. Their waves are weak, but everyone who falls in a fight with them, on either side,
// leaves bones. The bell raises them all at once, and it tolls faster as the cathedral falls into ruin.
public partial class Battle
{
    public const int UndeadStats=BeastStats+1, WardenStats=UndeadStats+5, LichStats=UndeadStats+6, SkeletonStats=UndeadStats+7, ColossusStats=UndeadStats+8;
    public const int BellPeriod=22, BellStep=1, BonesLimit=40;
    // Percent added to the speed of the bell when the cathedral is almost gone.
    public const int RuinHaste=80;
    public const float BonesTime=32, RaiseReach=5.5f, RingerReach=5, WideRinger=8;
    public const int RaiseCost=30, RingerPeriod=8, WideRingerPeriod=5;
    // The bell-ringer gets up once after every summon. With his perk he can do it again after a while.
    public const int RiseShare=45, RiseAgain=40;
    public const float RiseTime=2;
    public const int ColossusBones=7, KnellDamage=22, KnellStep=6, CryptSkeletons=3, DoomBones=4, WardenShare=70;
    public const float KnellRadius=2.4f, KnellStun=.8f;

    public readonly List<Bones> bones=new List<Bones>();
    public readonly Bell[] bells=new Bell[4];
    struct Rite { public int team; public float x, z, radius, time; }
    readonly List<Rite> rites=new List<Rite>();
    int nextBones;

    public bool Deathless(int team) => team>=0 && team<races.Length && races[team]==Race.Undead;

    void ResetUndead()
    {
        bones.Clear();
        rites.Clear();
        for(int t=0;t<4;t++) bells[t]=t<Sides && Deathless(t) && economies!=null ? new Bell { Wait=BellPeriod } : null;
    }

    // ── Bell ────────────────────────────────────────────────────────────
    public int BellEvery(int t) => BellPeriod-BellStep*economies[t].Tech(Upgrade.Bell);
    // 1 for a healthy cathedral, more for a ruined one.
    public float BellPace(int t) => 1+RuinHaste/100f*Math.Max(0,1-hp[t]/(float)CastleMax(t));
    public int BonesOf(int t) { int n=0; foreach(var s in bones) if(s.team==t) n++; return n; }

    void RingBells()
    {
        for(int t=0;t<Sides;t++)
        {
            var bell=bells[t];
            if(bell==null || !Alive(t)) continue;
            float pace=BellPace(t), every=BellEvery(t);
            bell.work+=pace*Dt;
            bell.Wait=Math.Max(0,(int)Math.Ceiling((every-bell.work)/pace));
            if(bell.work<every) continue;
            bell.work=0;
            bell.Tolls++;
            bell.TollTime=elapsed;
            bell.LastRaised=Toll(t);
        }
    }

    int Toll(int t)
    {
        int before=bells[t].Raised;
        if(Has(t,Perk.Knell)) Shock(t);
        if(Has(t,Perk.Colossi))
            for(int l=0;l<Lanes;l++)
            {
                var pile=bones.FindAll(s => s.team==t && s.lane==l && !s.warden);
                for(int i=0;i+ColossusBones<=pile.Count;i+=ColossusBones)
                {
                    if(!Rise(pile[i],true)) break;
                    for(int k=0;k<ColossusBones;k++) bones.Remove(pile[i+k]);
                }
            }
        Raise(t,s => true);
        if(four && Has(t,Perk.Crypts)) OpenGraves(t);
        return bells[t].Raised-before;
    }

    // Knell: the sound tears at everyone who stands over the bones.
    void Shock(int t)
    {
        int damage=KnellDamage+KnellStep*economies[t].Tech(Upgrade.Bell);
        foreach(var v in units)
        {
            if(!Hostile(v,t)) continue;
            foreach(var s in bones)
            {
                if(s.team!=t || Distance2(v,s.x,s.z)>KnellRadius*KnellRadius) continue;
                Smite(v,damage,t);
                if(!v.beast && v.kind!=Hero.Kind) v.daze=KnellStun;
                break;
            }
        }
        foreach(var s in bones)
            if(s.team==t) impacts.Add(new Impact { x=s.x,z=s.z,radius=KnellRadius,team=t,kind=3,wave=true });
    }

    // Graves next to every owned camp. The dead march the same way as sprouts from a fairy ring.
    void OpenGraves(int t)
    {
        for(int i=0;i<4;i++)
        {
            if(camps[i].Owner!=t || camps[i].Contested || Closed(i) || !CampRoad(i,t,out int l,out int target)) continue;
            for(int k=0;k<CryptSkeletons;k++)
                Rise(new Bones { team=t,x=camps[i].x+.7f*(k-1),z=camps[i].z+(k==1?.6f:-.4f),lane=l,dest=target,entry=target==i?0:2 },false);
        }
    }

    // ── Bones ───────────────────────────────────────────────────────────
    // Called for every fallen soldier. The winner takes the body, unless only the loser can use it.
    void Bury(Fighter u)
    {
        if(u.raised || u.sprout || u.beast || u.fiend || u.parts!=null || u.kind==Hero.Kind) return;
        int t=u.attacker!=u.team && u.attacker<Sides && Deathless(u.attacker) ? u.attacker : Deathless(u.team) ? u.team : -1;
        if(t<0 || !Alive(t) || economies==null || BonesOf(t)>=BonesLimit) return;
        var s=new Bones { id=++nextBones,team=t,x=u.x,z=u.z,warden=u.team==t && u.Warden };
        if(u.team==t) { s.lane=u.lane; s.dest=u.dest; s.entry=u.entry; s.viaCenter=u.viaCenter; }
        else Guide(s,u);
        bones.Add(s);
    }

    // A foreign body follows the closest soldier of its new side, or the shortest way from where it lies.
    void Guide(Bones s,Fighter fallen)
    {
        if(!Open) return;
        Fighter near=null;
        float best=64;
        foreach(var f in units)
        {
            if(f.team!=s.team || f.hp<=0 || f.recall || f.beast) continue;
            float d=Distance2(f,s.x,s.z);
            if(d>=best) continue;
            best=d;
            near=f;
        }
        if(near!=null) { s.lane=near.lane; s.dest=near.dest; s.entry=near.entry; s.viaCenter=near.viaCenter; return; }
        if(arena!=null) { s.lane=s.entry=fallen!=null ? fallen.lane : 0; s.dest=1-s.team; return; }
        Head(s,fallen!=null && fallen.dest==s.team ? fallen.entry : 1);
    }
    // At an enemy castle the dead attack that castle, elsewhere they take the given line.
    void Head(Bones s,int l)
    {
        for(int k=0;k<Sides;k++)
            if(k!=s.team && Alive(k) && (s.x-HomeX(k))*(s.x-HomeX(k))+(s.z-HomeZ(k))*(s.z-HomeZ(k))<196) { l=(k-s.team+3)%4; break; }
        s.lane=Math.Max(0,Math.Min(2,l));
        s.dest=Destination(s.team,s.lane);
        s.entry=2-s.lane;
    }

    int Raise(int t,Predicate<Bones> which)
    {
        int n=0;
        for(int i=bones.Count-1;i>=0;i--)
        {
            var s=bones[i];
            if(s.team!=t || !which(s)) continue;
            bones.RemoveAt(i);
            if(Rise(s,false)) n++;
        }
        return n;
    }
    int RaiseNear(int t,float x,float z,float r) => Raise(t,s => (s.x-x)*(s.x-x)+(s.z-z)*(s.z-z)<=r*r);

    bool Rise(Bones s,bool colossus)
    {
        int t=s.team, free=TeamLimit;
        foreach(var u in units) if(u.team==t && u.lane==s.lane) free--;
        if(free<=0) return false;
        var profile=Troops(t)[colossus ? ColossusStats : s.warden ? WardenStats : SkeletonStats];
        int steps=economies[t].Tech(Upgrade.Raise);
        if(steps>0 && !s.warden) profile=profile.Strengthened(steps);
        var f=new Fighter { id=++nextId,team=t,race=Race.Undead,raised=true,colossus=colossus,warden=s.warden,kind=colossus ? 2 : 0,stats=profile,
            hp=s.warden ? profile.maxHp*WardenShare/100 : profile.maxHp,perk=magic[t].Choice,extra=magic[t].Second,attacker=four?t:1-t,
            lane=s.lane,dest=s.dest,entry=s.entry,viaCenter=s.viaCenter,x=s.x,z=s.z };
        Equip(f);
        units.Add(f);
        bells[t].Raised++;
        impacts.Add(new Impact { x=s.x,z=s.z,radius=colossus ? 1.6f : .6f,team=t,kind=3 });
        return true;
    }

    // Marks bones during planning. The soldiers get up later, because the list of units is in use.
    void Call(Fighter mage)
    {
        int left=mage.Lich ? 2 : 1;
        bool any=false;
        foreach(var s in bones)
        {
            if(s.called || s.team!=mage.team || Distance2(mage,s.x,s.z)>RaiseReach*RaiseReach) continue;
            s.called=any=true;
            if(--left==0) break;
        }
        if(!any) return;
        mage.mana-=RaiseCost;
        mage.attack=1;
    }

    public float RingerRadius(int t) => Has(t,Perk.Ringer) ? WideRinger : RingerReach;
    public int RingerEvery(int t) => Has(t,Perk.Ringer) ? WideRingerPeriod : RingerPeriod;

    // Once a tick, after the fallen have left the board.
    void Awake()
    {
        bool any=false;
        for(int t=0;t<Sides;t++) any|=bells[t]!=null;
        if(!any) return;
        for(int i=bones.Count-1;i>=0;i--) if((bones[i].age+=Dt)>BonesTime || !Alive(bones[i].team)) bones.RemoveAt(i);
        for(int t=0;t<Sides;t++)
        {
            if(bells[t]==null || !Alive(t)) continue;
            Raise(t,s => s.called);
            var ringer=heroes[t].Body;
            if(ringer==null || ringer.hp<=0 || ringer.stun>0 || ticks%(30*RingerEvery(t))!=0) continue;
            if(RaiseNear(t,ringer.x,ringer.z,RingerRadius(t))>0)
                impacts.Add(new Impact { x=ringer.x,z=ringer.z,radius=RingerRadius(t),team=t,kind=3,wave=true });
        }
        RingBells();
        for(int i=rites.Count-1;i>=0;i--)
        {
            var r=rites[i];
            r.time-=Dt;
            rites[i]=r;
            if(r.time>0) continue;
            rites.RemoveAt(i);
            if(Alive(r.team)) RaiseNear(r.team,r.x,r.z,r.radius);
        }
    }

    // ── The bell-ringer ─────────────────────────────────────────────────
    public bool CanRise(Fighter f) => f.race==Race.Undead && f.kind==Hero.Kind && (!f.risen || Has(f.team,Perk.Ringer) && ticks>=f.riseAt);
    // Instead of dying he kneels for a moment, untouchable, and gets up with a part of his health.
    bool Resist(Fighter f)
    {
        if(Twitches(f)) return true;
        if(!CanRise(f)) return false;
        f.risen=true;
        f.riseAt=ticks+30*RiseAgain;
        f.incoming=f.mending=0;
        f.venom=f.venomTime=0;
        f.hp=Math.Max(1,f.stats.maxHp*RiseShare/100);
        f.daze=RiseTime;
        f.rising=RiseTime+.1f;
        impacts.Add(new Impact { x=f.x,z=f.z,radius=2.2f,team=f.team,kind=3,wave=true });
        return true;
    }

    // The fallen bell: defenders who die under it rise on the attacker's side.
    void Knock(int t,int enemy)
    {
        float x=HomeX(enemy), z=HomeZ(enemy);
        rites.Add(new Rite { team=t,x=x,z=z,radius=WeaponRadius,time=1 });
        for(int k=0;k<DoomBones;k++)
        {
            double a=2*Math.PI*k/DoomBones+.4;
            var s=new Bones { team=t,x=x+5*(float)Math.Cos(a),z=z+5*(float)Math.Sin(a) };
            if(four) Head(s,1);
            Rise(s,false);
        }
    }
}
