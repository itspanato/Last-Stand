using System;
using System.Collections.Generic;

// Three rules that decide the later part of a match: the castle spell, the great weapon and the monster in the middle.

// A castle spell that is still working: a rain of arrows, a cloud of spores or a burning fissure.
public sealed class Storm
{
    public Race race;
    public int team;
    public float x, z, dx, dz, life, span;
    internal int left, wait;
}

// A great weapon on its way. Everyone sees the target before it strikes.
public sealed class Doom
{
    public int team, target;
    public float time;
}

public partial class Battle
{
#if LASTSTAND_SIM
    // Simulations can switch off one rule to measure what it changes.
    public static string Without="";
    static bool Off(string rule) => Without.Contains(rule);
#else
    static bool Off(string rule) => false;
#endif

    // ── Castle spell ────────────────────────────────────────────────────
    // Ready after a minute and a quarter, later once every two and a half minutes. It costs nothing.
    public const int WardFirst=75, WardRest=150, WardDamage=150, WardWalls=12;
    public const float WardRadius=10, FissureLength=15, FissureWidth=2.6f, WardStun=2.5f;
    public const int CloudSprouts=5;
    public readonly List<Storm> storms=new List<Storm>();
    readonly int[] wardReady=new int[4];
    public readonly int[] wards=new int[4];

    public int WardWait(int t) => Math.Max(0,(wardReady[t]-ticks+29)/30);
    // Total damage to one soldier who stays inside until the end. Armor does not help.
    public int WardPower(int t)
    {
        int all=WardDamage+WardWalls*economies[t].Walls;
        // Fire covers only one road, stone strikes at once and stuns.
        int share=races[t]==Race.Demons ? 140 : races[t]==Race.Stones ? 90 : races[t]==Race.Humans ? 140 : races[t]==Race.Makers ? 70 : races[t]==Race.Paladins || races[t]==Race.Moon ? 85 : races[t]==Race.Net ? 90 : 100;
        return (int)(all*share/100*Math.Max(.5f,1-Fatigue/2));
    }

    // Demons aim at the line under attack, the others cover the whole surroundings of the castle.
    int WardLine(int t) => Open ? Math.Max(0,Danger(t)) : 0;
    Storm Aim(int t)
    {
        int l=WardLine(t);
        if(arena!=null) return new Storm { race=races[t],team=t,x=HomeX(t),z=HomeZ(t),dx=(GateAtX(t,l)-HomeX(t))/Roads.Gate,dz=(GateAtZ(t,l)-HomeZ(t))/Roads.Gate };
        return new Storm { race=races[t],team=t,x=HomeX(t),z=HomeZ(t),dx=four ? WayX(t,l) : t==0 ? 1 : -1,dz=four ? WayZ(t,l) : 0 };
    }
    public static bool Covers(Storm s,float x,float z)
    {
        x-=s.x; z-=s.z;
        if(s.race!=Race.Demons) return x*x+z*z<=WardRadius*WardRadius;
        float along=x*s.dx+z*s.dz;
        return along>=0 && along<=FissureLength && Math.Abs(x*s.dz-z*s.dx)<=FissureWidth;
    }
    static bool Hostile(Fighter f,int t) => f.team!=t && f.hp>0;
    public int WardTargets(int t)
    {
        var s=Aim(t);
        int n=0;
        foreach(var f in units) if(Hostile(f,t) && Covers(s,f.x,f.z)) n++;
        return n;
    }
    public bool CanWard(int t) => economies!=null && !Ended && t>=0 && t<Sides && hp[t]>0 && WardWait(t)==0 && !Unguarded(t) &&
        (WardTargets(t)>0 || Making(t) && SparkUseful(t));

    public bool Ward(int t)
    {
        if(!CanWard(t)) return false;
        var s=Aim(t);
        if(s.race==Race.Makers) Ignite(t);
        wardReady[t]=ticks+30*WardRest;
        wards[t]++;
        s.left=s.race==Race.Stones || s.race==Race.Makers ? 1 : 6;
        s.wait=1;
        s.life=s.span=s.race==Race.Stones || s.race==Race.Makers ? 1 : s.race==Race.Humans ? 3 : 6;
        storms.Add(s);
        if(s.race==Race.Fungi)
        {
            // New sprouts join the defence of the threatened line.
            int l=WardLine(t);
            for(int k=0;k<CloudSprouts;k++)
            {
                double a=2*Math.PI*k/CloudSprouts;
                Sprout(new Spore { team=t,x=s.x+4.5f*(float)Math.Cos(a),z=s.z+4.5f*(float)Math.Sin(a),lane=l,
                    dest=four ? Destination(t,l) : 0,entry=four ? 2-l : 0,viaCenter=four && l==1 },0);
            }
        }
        return true;
    }

    // Pure damage: it ignores armor and shields, like poison.
    static void Smite(Fighter f,int damage,int team)
    {
        damage=Learned(f,damage,Harm.Magic);
        if(f.incoming<f.hp) f.attacker=team;
        f.incoming+=damage;
    }

    void Blow()
    {
        for(int i=storms.Count-1;i>=0;i--)
        {
            var s=storms[i];
            s.life-=Dt;
            if(!Alive(s.team)) { storms.RemoveAt(i); continue; }
            if(s.left>0 && --s.wait<=0)
            {
                int hits=s.race==Race.Stones || s.race==Race.Makers ? 1 : 6;
                s.left--;
                s.wait=(int)(30*s.span/hits);
                int damage=Math.Max(1,WardPower(s.team)/hits);
                foreach(var f in units)
                {
                    if(!Hostile(f,s.team) || !Covers(s,f.x,f.z)) continue;
                    Smite(f,damage,s.team);
                    if(s.race==Race.Stones) f.daze=WardStun;
                    if(s.race==Race.Swarm || s.race==Race.Hunters) f.chilled=true;
                    if(s.race==Race.Net && s.left==5 && !f.beast) f.daze=Math.Max(f.daze,1.5f);
                    if(s.race==Race.Bodiless) f.numb=Math.Max(f.numb,3);
                    if(s.race==Race.Fungi) { f.chilled=true; f.numb=Math.Max(f.numb,2); }
                }
                if(s.race==Race.Paladins || s.race==Race.Moon) Bless(s);
                if(s.race==Race.Stones) impacts.Add(new Impact { x=s.x,z=s.z,radius=WardRadius,team=s.team,kind=3,wave=true });
            }
            if(s.life>0 || s.left>0) continue;
            storms.RemoveAt(i);
            // Whoever fell in the procession of souls joins it at once.
            if(s.race==Race.Undead) RaiseNear(s.team,s.x,s.z,WardRadius);
        }
    }

    // The Lauds heal the defenders, and the Full Moon over the tower gives all their mana back.
    public const int LaudsHeal=16;
    void Bless(Storm s)
    {
        foreach(var f in units)
        {
            if(f.team!=s.team || f.hp<=0 || !Covers(s,f.x,f.z)) continue;
            if(s.race==Race.Moon) { Drink(f,f.moonMax); continue; }
            if(f.hp>=f.stats.maxHp) continue;
            f.mending+=LaudsHeal;
        }
    }

    // The computer waits for a wave worth the spell, unless the castle is already falling.
    void AutoWard(int t)
    {
        if(WardWait(t)>0 || Off("zaklęcie")) return;
        var s=Aim(t);
        int power=WardPower(t), worth=0;
        foreach(var f in units) if(Hostile(f,t) && Covers(s,f.x,f.z)) worth+=Math.Min(f.hp,power);
        if(races[t]==Race.Makers && SparkWanted(t) || worth>=7*power || hp[t]*5<=CastleMax(t)*2 && worth>=3*power) Ward(t);
    }

    // ── Great weapon ────────────────────────────────────────────────────
    public const int WeaponStart=600, WeaponCost=700, WeaponFlight=15, WeaponRest=90;
    // Percent of the full health of a castle and of barracks, and damage to every soldier around.
    public const int WeaponCastle=35, WeaponGrowth=12, WeaponLimit=80, WeaponBarracks=50, WeaponDamage=200;
    public const float WeaponRadius=9.5f;
    // Every minute after the first possible shot adds to the damage, so the end of the match cannot stall.
    public int WeaponPower => Math.Min(WeaponLimit,WeaponCastle+WeaponGrowth*Math.Max(0,(int)Age-WeaponStart)/60);
    // Second of this battle in which the great weapons wake up.
    public int WeaponFrom => (int)(WeaponStart*pace);
    public const int DoomSprouts=5, DoomFiends=1, HumanBarracks=80;
    public readonly List<Doom> dooms=new List<Doom>();
    readonly int[] weaponReady=new int[4];
    public readonly int[] fired=new int[4];
    public int WeaponWait(int t) => Math.Max(0,(Math.Max(weaponReady[t],30*WeaponFrom)-ticks+29)/30);
    // Only one weapon flies at a castle at a time, and the next one has to wait a little after the hit.
    // Otherwise three rivals could erase a healthy castle with a single salvo.
    public const int WeaponLock=15;
    readonly int[] struck=new int[4];
    public int TargetWait(int target)
    {
        int wait=Math.Max(0,(struck[target]-ticks+29)/30);
        foreach(var d in dooms) if(d.target==target) wait=Math.Max(wait,(int)Math.Ceiling(d.time)+WeaponLock);
        foreach(var forge in forges) if(forge?.God!=null && forge.God.dest==target) wait=Math.Max(wait,(int)Math.Ceiling(forge.God.burn)+WeaponLock);
        return wait;
    }
    public bool CanFire(int t,int target) => economies!=null && !Ended && t>=0 && t<Sides && target>=0 && target<Sides && target!=t &&
        Alive(t) && Alive(target) && WeaponWait(t)==0 && TargetWait(target)==0;
    // One shot would bring down this castle, or everything that is left of a side without a castle. In a blizzard side "by" counts what it saw last.
    public bool Fatal(int target,int by=-1)
    {
        if(hp[target]>0) return KnownCastle(by,target)*100<=CastleMax(target)*WeaponPower;
        for(int l=0;l<Lanes;l++) if(gateHp[Slot(target,l)]*100>BarracksMax(target)*WeaponBarracks) return false;
        return true;
    }
    public bool Armed(int t) => WeaponWait(t)==0 && !Off("broń");
    public bool Fire(int t,int target)
    {
        if(!CanFire(t,target) || !economies[t].Spend(WeaponCost)) return false;
        weaponReady[t]=ticks+30*WeaponRest;
        fired[t]++;
        dooms.Add(new Doom { team=t,target=target,time=WeaponFlight });
        return true;
    }

    void Fall()
    {
        for(int i=dooms.Count-1;i>=0;i--)
        {
            var d=dooms[i];
            if(!Alive(d.team)) { dooms.RemoveAt(i); continue; }
            if(!Alive(d.target))
            {
                // Someone else was faster, so the gold comes back.
                economies[d.team].Refund(WeaponCost);
                weaponReady[d.team]=ticks;
                dooms.RemoveAt(i);
                continue;
            }
            if((d.time-=Dt)>0) continue;
            dooms.RemoveAt(i);
            if(races[d.team]==Race.Makers) Create(d.team,d.target); else Crash(d.team,d.target);
        }
    }

    void Crash(int t,int enemy)
    {
        float x=HomeX(enemy), z=HomeZ(enemy);
        var race=races[t];
        struck[enemy]=ticks+30*WeaponLock;
        impacts.Add(new Impact { x=x,z=z,radius=WeaponRadius,team=t,kind=3,wave=true });
        foreach(var f in units)
        {
            if(!Hostile(f,t) || Distance2(f,x,z)>WeaponRadius*WeaponRadius) continue;
            Smite(f,WeaponDamage,t);
            if(race==Race.Stones) f.daze=3;
            if(race==Race.Net && !f.beast) f.daze=2;
            if(race==Race.Moon) f.dull=EclipseTime;
        }
        for(int l=0;l<Lanes;l++)
        {
            int slot=Slot(enemy,l);
            if(gateHp[slot]>0) HitGate(t,slot,BarracksMax(enemy)*(race==Race.Humans ? HumanBarracks : WeaponBarracks)/100);
        }
        HitCastle(t,enemy,CastleMax(enemy)*WeaponPower/100);
        if(!Alive(enemy)) return;
        if(race==Race.Undead) Knock(t,enemy);
        if(race==Race.Swarm) Infest(t,enemy);
        if(race==Race.Hunters) Ride(t,enemy);
        if(race==Race.Bodiless) { abysses[t].Vision=VisionTime; abysses[t].Fallen=0; }
        // Part of the attackers stays at the enemy castle.
        int line=four ? (enemy-t+3)%4 : 0;
        if(race==Race.Fungi)
            for(int k=0;k<DoomSprouts;k++)
            {
                double a=2*Math.PI*k/DoomSprouts;
                Sprout(new Spore { team=t,x=x+5*(float)Math.Cos(a),z=z+5*(float)Math.Sin(a),lane=line,dest=four ? enemy : 0,entry=four ? 2-line : 0 },0);
            }
        if(race==Race.Demons)
            for(int k=0;k<DoomFiends;k++)
            {
                var profile=Troops(t)[FiendStats].Strengthened(PortalPower(t));
                var f=new Fighter { id=++nextId,team=t,race=Race.Demons,kind=2,fiend=true,stats=profile,hp=profile.maxHp,perk=magic[t].Choice,extra=magic[t].Second,
                    attacker=four?t:1-t,lane=line,dest=four ? enemy : 0,entry=four ? 2-line : 0,x=x+(k==0 ? -3.5f : 3.5f),z=z+(four ? z<0 ? 3.5f : -3.5f : 1.5f) };
                Equip(f);
                units.Add(f);
            }
    }

    // ── The monster in the middle ───────────────────────────────────────
    public const int BeastStats=FiendStats+1;
    public const int BeastStart=180, BeastRest=150, BeastWarning=15, PrizeTime=15, PrizeGold=150, PrizeGrowth=10, PrizeHealth=60;
    public const float BeastLeash=7.5f;
    // The Crossroads are the plain map: nobody sleeps in the middle there, nor in a duel.
    public bool Haunted => four && land!=Land.Crossroads;
    // The living monster, still on nobody's side.
    public Fighter beast { get; private set; }
    // Damage each side has dealt to it. The largest share takes the prize, not the last blow.
    public readonly int[] claws=new int[4], prizes=new int[4];
    int beastWake;
    public int BeastWait => beast!=null || !Haunted || economies==null ? 0 : Math.Max(0,(beastWake-ticks+29)/30);
    public float BeastTime { get; private set; }=-100;
    // The side that still has to choose: gold or the monster.
    public int PrizeTeam { get; private set; }=-1;
    int prizeEnd;
    public int PrizeLeft => PrizeTeam<0 ? 0 : Math.Max(0,(prizeEnd-ticks+29)/30);
    int BeastSteps => (int)(elapsed/60);
    public int PrizeValue => PrizeGold+PrizeGrowth*BeastSteps;
    // Last winner, for the message on the screen.
    public int BeastWinner { get; private set; }=-1;
    public float WinTime { get; private set; }=-100;

    void Awaken()
    {
        if(!Haunted || Off("potwór")) return;
        if(PrizeTeam>=0 && (ticks>=prizeEnd || !Alive(PrizeTeam))) Claim(PrizeTeam,false);
        if(beast!=null || PrizeTeam>=0 || ticks<beastWake) return;
        var profile=stats[BeastStats].Strengthened(BeastSteps);
        beast=new Fighter { id=++nextId,team=Wild,race=Race.Humans,kind=2,beast=true,stats=profile,hp=profile.maxHp,attacker=Wild,
            lane=1,dest=-1,entry=1,viaCenter=true,yaw=90 };
        units.Add(beast);
        Array.Clear(claws,0,4);
        BeastTime=elapsed;
        impacts.Add(new Impact { x=0,z=0,radius=4,team=Wild,kind=3,wave=true });
    }

    void Slain()
    {
        beast=null;
        beastWake=ticks+30*BeastRest;
        int best=-1;
        for(int t=0;t<Sides;t++) if(Alive(t) && claws[t]>0 && (best<0 || claws[t]>claws[best])) best=t;
        if(best<0) return;
        PrizeTeam=BeastWinner=best;
        WinTime=elapsed;
        prizeEnd=ticks+30*PrizeTime;
        prizes[best]++;
    }

    // Gold at once, or the wounded monster marching on the opposite castle.
    public bool Claim(int team,bool monster)
    {
        if(team<0 || team!=PrizeTeam || Ended) return false;
        PrizeTeam=-1;
        if(!Alive(team)) return true;
        if(!monster) { economies[team].Prize(PrizeValue); return true; }
        var profile=stats[BeastStats].Strengthened(BeastSteps);
        var f=new Fighter { id=++nextId,team=team,race=races[team],kind=2,beast=true,stats=profile,hp=profile.maxHp*PrizeHealth/100,attacker=team,
            lane=1,dest=Destination(team,1),entry=1 };
        Equip(f);
        units.Add(f);
        impacts.Add(new Impact { x=0,z=0,radius=2.5f,team=team,kind=3,wave=true });
        return true;
    }

    void ResetPowers()
    {
        storms.Clear();
        dooms.Clear();
        beast=null;
        beastWake=30*BeastStart;
        BeastTime=WinTime=-100;
        PrizeTeam=BeastWinner=-1;
        for(int t=0;t<4;t++)
        {
            wardReady[t]=30*WardFirst;
            struck[t]=weaponReady[t]=wards[t]=fired[t]=claws[t]=prizes[t]=0;
        }
    }

    // Before planning, so that every loss is counted in the same tick.
    void Powers()
    {
        Awaken();
        Blow();
        Fall();
    }
}
