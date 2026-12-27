using System;
using System.Collections.Generic;

// Something worth taking home from a fallen enemy: a mask, a helmet or a banner.
public sealed class Trophy
{
    public int team, worth, id;
    public float x, z, age;
}
// The spirit that gathers trophies on its own. It can be shot down and returns after a while.
public sealed class Spirit
{
    public float x, z, hp=Battle.RavenHealth, rest;
    public int load;
    public bool Alive => rest<=0;
}
public enum Trade { Bows, Blades, Cloaks }

public sealed class Lodge
{
    public int Points { get; internal set; }
    // Everything ever brought home. The branches of the castle show it.
    public int Earned { get; internal set; }
    public readonly int[] trades=new int[3];
    public Fighter Keeper { get; internal set; }
    internal int keeperReady;
    public Fighter Mark { get; internal set; }
    public float MarkLeft { get; internal set; }
    internal int markReady;
    public int Hunted { get; internal set; }
    public int Escaped { get; internal set; }
    public Spirit Raven { get; internal set; }
    internal int luck;
}

public partial class Fighter
{
    // Trophy points carried home.
    public int load;
    // The spirit that guards the castle and never leaves it.
    public bool keeper;
    // Marked as prey by the hunters of this side, -1 for nobody.
    public int marked=-1;
}

// The Headhunters: elves who hunt for sport. Trophies carried home buy better bows, blades and cloaks for everyone.
public partial class Battle
{
    public const int TrophyStart=8, TrophyChance=28, TrophyStep=7, TrophyLimit=30, TradeLimit=5, BowStep=7, BladeStep=8, CloakStep=7;
    public const float TrophyTime=45, PickReach=3.2f, HornReach=7;
    public const int MarkTime=35, MarkRest=45, MarkRestGreat=25, MarkPrize=6, MarkShame=6;
    public const int KeeperPrice=12, KeeperRest=80, KeeperRestOak=40, WoundedShare=40, BladesShare=60;
    public const int RavenHealth=60, RavenRest=25, RavenLoad=9, HunterSiege=80, RideDamage=110;
    public const float RavenSpeed=7, KeeperReach=11, KeeperGrip=1.5f;
    static readonly int[] tradeCost={ 8,16,30,50,80 };

    public readonly List<Trophy> trophies=new List<Trophy>();
    public readonly Lodge[] lodges=new Lodge[4];
    int nextTrophy;
    void ResetHunters()
    {
        trophies.Clear();
        for(int t=0;t<4;t++) lodges[t]=t<Sides && Is(t,Race.Hunters) && economies!=null ? new Lodge { Points=TrophyStart } : null;
    }
    void ForgetHunters()
    {
        trophies.Clear();
        foreach(var lodge in lodges) if(lodge!=null) { lodge.Keeper=null; lodge.Mark=null; }
    }

    // ── Trophies ────────────────────────────────────────────────────────
    static int Worth(Fighter u) => u.kind==Hero.Kind || u.beast || u.god ? 10 : u.kind>1 || u.parts!=null || u.cores!=null ? 3 : 1;
    void Trophies(Fighter u)
    {
        // Whatever a fallen elf was carrying stays on the ground.
        if(u.load>0 && lodges[u.team]!=null) Drop(u.team,u.x,u.z,u.load);
        for(int t=0;t<Sides;t++) if(lodges[t]!=null && lodges[t].Mark==u) Finish(t,u);
        if(u.keeper && lodges[u.team]!=null)
        {
            lodges[u.team].Keeper=null;
            lodges[u.team].keeperReady=ticks+30*(Has(u.team,Perk.OldOak) ? KeeperRestOak : KeeperRest);
        }
        int by=u.attacker;
        if(by>=Sides || by==u.team || lodges[by]==null || !Alive(by) || u.Worthless) return;
        var lodge=lodges[by];
        // The lord of the hunt never wastes prey that falls near him.
        var lord=heroes[by].Body;
        bool sure=Worth(u)==10 || lord!=null && Distance2(lord,u.x,u.z)<=HornReach*HornReach;
        lodge.luck+=TrophyChance+TrophyStep*economies[by].Tech(Upgrade.Tracks);
        if(lodge.luck<100 && !sure) return;
        if(!sure) lodge.luck-=100;
        Drop(by,u.x,u.z,Worth(u));
    }
    void Drop(int t,float x,float z,int worth)
    {
        int n=0;
        foreach(var s in trophies) if(s.team==t) n++;
        if(n<TrophyLimit) trophies.Add(new Trophy { id=++nextTrophy,team=t,x=x,z=z,worth=worth });
    }
    void Store(int t,int points)
    {
        lodges[t].Points+=points;
        lodges[t].Earned+=points;
        impacts.Add(new Impact { x=HomeX(t),z=HomeZ(t),radius=2.4f,team=t,kind=3,wave=true });
    }
    public int TradePrice(int t,Trade trade) => lodges[t].trades[(int)trade]>=TradeLimit ? 0 : tradeCost[lodges[t].trades[(int)trade]];
    public bool CanTrade(int t,Trade trade) => economies!=null && !Ended && t>=0 && t<Sides && lodges[t]!=null && Alive(t) && trade>=Trade.Bows && trade<=Trade.Cloaks &&
        TradePrice(t,trade)>0 && lodges[t].Points>=TradePrice(t,trade);
    public bool Exchange(int t,Trade trade)
    {
        if(!CanTrade(t,trade)) return false;
        lodges[t].Points-=TradePrice(t,trade);
        lodges[t].trades[(int)trade]++;
        foreach(var u in units) if(u.team==t) Dress(u);
        return true;
    }
    // Trades reach everyone on the field at once.
    void Dress(Fighter u)
    {
        var lodge=lodges[u.team];
        if(lodge==null || u.race!=Race.Hunters) return;
        u.cloak=CloakStep*lodge.trades[(int)Trade.Cloaks];
        u.fury=u.kind==1 ? BowStep*lodge.trades[(int)Trade.Bows] : u.kind==2 || u.kind==0 ? BladeStep*lodge.trades[(int)Trade.Blades]*(u.kind==2 ? 10 : 6)/10 : 0;
    }

    // ── The prey ────────────────────────────────────────────────────────
    public int MarkWait(int t) => Math.Max(0,(lodges[t].markReady-ticks+29)/30);
    public bool CanMark(int t,Fighter v) => economies!=null && !Ended && t>=0 && t<Sides && lodges[t]!=null && Alive(t) && lodges[t].Mark==null && MarkWait(t)==0 &&
        v!=null && v.hp>0 && v.team!=t && v.team!=Wild && !v.keeper && !v.Worthless && units.Contains(v);
    public bool MarkPrey(int t,Fighter v)
    {
        if(!CanMark(t,v)) return false;
        lodges[t].Mark=v;
        lodges[t].MarkLeft=MarkTime;
        v.marked=t;
        return true;
    }
    public int MarkValue(int t,Fighter v) => (MarkPrize+2*Worth(v))*(Has(t,Perk.GreatHunt) ? 2 : 1);
    void Finish(int t,Fighter prey)
    {
        var lodge=lodges[t];
        lodge.Mark=null;
        lodge.markReady=ticks+30*(Has(t,Perk.GreatHunt) ? MarkRestGreat : MarkRest);
        if(prey.hp>0)
        {
            // The prey got away, so the hunters lose heart for a moment.
            prey.marked=-1;
            lodge.Escaped++;
            foreach(var u in units) if(u.team==t && u.race==Race.Hunters) u.numb=Math.Max(u.numb,MarkShame);
        }
        else if(prey.attacker==t)
        {
            lodge.Hunted++;
            Store(t,MarkValue(t,prey));
        }
    }

    // Executioners finish the wounded, and nobody here knows how to tear down walls.
    int Chase(Fighter u,Fighter target,int damage)
    {
        if(target==null) return damage*HunterSiege/100;
        int share=100;
        if(u.kind==2 && !u.keeper && target.hp*100<=target.stats.maxHp*(Has(u.team,Perk.Blades) ? BladesShare : WoundedShare)) share+=60;
        if(u.kind==0 && target.hp*2<target.stats.maxHp) share+=20;
        if(target.marked==u.team) share+=25;
        return damage*share/100;
    }

    // ── The guardian of the base ────────────────────────────────────────
    public int KeeperWait(int t) => lodges[t].Keeper!=null ? 0 : Math.Max(0,(lodges[t].keeperReady-ticks+29)/30);
    public bool CanWake(int t) => economies!=null && !Ended && t>=0 && t<Sides && lodges[t]!=null && Alive(t) && lodges[t].Keeper==null && lodges[t].Points>=KeeperPrice;
    // Points bring the guardian back at once. Otherwise he returns after a while on his own.
    public bool Wake(int t)
    {
        if(!CanWake(t)) return false;
        lodges[t].Points-=KeeperPrice;
        Guard(t);
        return true;
    }
    float PostX(int t) => HomeX(t)+3.6f*(Open ? SiteX(t) : t==0 ? 1 : -1);
    float PostZ(int t) => HomeZ(t)+3.6f*(Open ? SiteZ(t) : 0);
    // On his post he stands still and looks away from the castle. Soldiers may push him a little before he walks back.
    bool Posted(Fighter u,float away)
    {
        float slack=u.state==OnGuard ? .9f : .1f;
        if(away>slack*slack) return false;
        u.state=OnGuard;
        u.targetId=-1;
        u.run=0;
        if(Open) u.yaw=(float)(-Math.Atan2(PostZ(u.team)-HomeZ(u.team),PostX(u.team)-HomeX(u.team))*57.29578);
        return true;
    }
    const string OnGuard="Na straży";
    void Guard(int t)
    {
        int share=100+8*CastleRank(t)+(Has(t,Perk.OldOak) ? 40 : 0);
        var s=Troops(t)[Stat(Race.Hunters,8)].Scaled(share,share);
        var f=Bear(t,8,2,0,PostX(t),PostZ(t),null,s);
        f.keeper=true;
        f.viaCenter=false;
        lodges[t].Keeper=f;
        newborn.Add(f);
        impacts.Add(new Impact { x=f.x,z=f.z,radius=2.4f,team=t,kind=3,wave=true });
    }

    void Hunt()
    {
        for(int i=trophies.Count-1;i>=0;i--) if((trophies[i].age+=Dt)>TrophyTime || !Alive(trophies[i].team)) trophies.RemoveAt(i);
        for(int t=0;t<Sides;t++)
        {
            var lodge=lodges[t];
            if(lodge==null || !Alive(t)) continue;
            if(lodge.Keeper==null && ticks>=lodge.keeperReady) Guard(t);
            if(lodge.Mark!=null && ((lodge.MarkLeft-=Dt)<=0 || !units.Contains(lodge.Mark))) Finish(t,lodge.Mark);
            if(Has(t,Perk.Raven)) Fetch(t,lodge);
            if(ticks%10!=0) continue;
            foreach(var u in units)
            {
                if(u.team!=t || u.race!=Race.Hunters || u.hp<=0 || u.keeper) continue;
                if(u.load>0)
                {
                    if(Open && !AtHome(u)) continue;
                    Store(t,u.load);
                    u.load=0;
                    continue;
                }
                // Trackers and executioners pick up what lies near them once the fight is over.
                if(u.kind!=0 && u.kind!=2 || u.recall || u.targetId!=-1 || lodge.Raven!=null && lodge.Raven.Alive) continue;
                for(int i=trophies.Count-1;i>=0;i--)
                {
                    var s=trophies[i];
                    if(s.team!=t || Distance2(u,s.x,s.z)>PickReach*PickReach) continue;
                    u.load+=s.worth;
                    trophies.RemoveAt(i);
                }
                if(u.load>0) u.recall=Open;
            }
        }
    }
    void Fetch(int t,Lodge lodge)
    {
        var raven=lodge.Raven ?? (lodge.Raven=new Spirit { x=HomeX(t),z=HomeZ(t) });
        if(raven.rest>0)
        {
            if((raven.rest-=Dt)>0) return;
            raven.rest=0;
            raven.hp=RavenHealth;
            raven.x=HomeX(t); raven.z=HomeZ(t);
        }
        Trophy goal=null;
        float best=float.MaxValue, tx=HomeX(t), tz=HomeZ(t);
        if(raven.load<RavenLoad)
            foreach(var s in trophies)
            {
                if(s.team!=t) continue;
                float d=(s.x-raven.x)*(s.x-raven.x)+(s.z-raven.z)*(s.z-raven.z);
                if(d<best) { best=d; goal=s; }
            }
        if(goal!=null) { tx=goal.x; tz=goal.z; }
        float dx=tx-raven.x, dz=tz-raven.z, n=(float)Math.Sqrt(dx*dx+dz*dz), step=RavenSpeed*Dt;
        if(n>step) { raven.x+=dx/n*step; raven.z+=dz/n*step; }
        else if(goal!=null) { raven.load+=goal.worth; trophies.Remove(goal); }
        else if(raven.load>0) { Store(t,raven.load); raven.load=0; }
        if(ticks%30!=0) return;
        foreach(var v in units)
            if(v.team!=t && v.hp>0 && v.stats.projectileSpeed>0 && Distance2(v,raven.x,raven.z)<=20) raven.hp-=8;
        if(raven.hp>0) return;
        if(raven.load>0) Drop(t,raven.x,raven.z,raven.load);
        raven.load=0;
        raven.rest=RavenRest;
    }
    // The spectral retinue rides one road and chases the wounded on it.
    void Ride(int t,int enemy)
    {
        float ax=HomeX(t), az=HomeZ(t), dx=HomeX(enemy)-ax, dz=HomeZ(enemy)-az, n=dx*dx+dz*dz;
        foreach(var v in units)
        {
            if(!Hostile(v,t) || v.hp*10>v.stats.maxHp*7) continue;
            float k=Math.Max(0,Math.Min(1,((v.x-ax)*dx+(v.z-az)*dz)/n));
            if(Distance2(v,ax+dx*k,az+dz*k)<=36) Smite(v,RideDamage,t);
        }
    }
}
