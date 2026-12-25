using System;
using System.Linq;

// Rules of the maps: start corners, defence by the attacked line, the tide and avalanches.
public static class LandChecks
{
    const float Dt=1f/30f;
    static void Need(bool ok,string what) { if(!ok) throw new InvalidOperationException("Mapy: "+what); }

    static Battle Empty(Land land=Land.Crossroads,int turn=0)
    {
        var b=new Battle(four:true,land:land,turn:turn) { autoWaves=false };
        b.Choose(0,Perk.Order);
        b.ClearUnits();
        return b;
    }
    static Fighter Put(Battle b,int team,float x,float z,int lane=1,int kind=0)
    {
        var f=new Fighter { id=700000+b.units.Count,team=team,race=b.races[team],kind=kind,stats=b.stats[kind],hp=b.stats[kind].maxHp,x=x,z=z,
            attacker=team,lane=lane,dest=Battle.Destination(team,lane),entry=2-lane,viaCenter=lane==1 };
        b.units.Add(f);
        return f;
    }
    // Time passes, but nobody lives long enough to fight.
    static void Wait(Battle b,Func<bool> until)
    {
        for(int i=0;i<30*200 && !until();i++) { b.ClearUnits(); b.Step(Dt); }
        Need(until(),"czekanie nie ma końca");
        b.ClearUnits();
    }

    public static void Run()
    {
        Corners();
        Defence();
        Tide();
        Avalanche();
    }

    static void Corners()
    {
        for(int turn=0;turn<4;turn++)
        {
            var b=new Battle(four:true,turn:turn);
            for(int t=0;t<4;t++)
            {
                Need(b.HomeX(t)==Battle.X((t+turn)%4) && b.HomeZ(t)==Battle.Z((t+turn)%4),"zamek w narożniku "+turn);
                for(int l=0;l<3;l++)
                {
                    int foe=Battle.Destination(t,l);
                    float x=b.HomeX(foe)-b.HomeX(t), z=b.HomeZ(foe)-b.HomeZ(t), n=(float)Math.Sqrt(x*x+z*z);
                    Need(Math.Abs(b.GateAtX(t,l)-b.HomeX(t)-7*x/n)<.01f && Math.Abs(b.GateAtZ(t,l)-b.HomeZ(t)-7*z/n)<.01f,"koszary patrzą na rywala");
                    Need(b.units.Where(u=>u.team==t && u.lane==l).All(u=>Math.Abs(u.x-b.GateAtX(t,l))+Math.Abs(u.z-b.GateAtZ(t,l))<6),"wojsko przy swoich koszarach");
                }
                // Camp number t lies between the side and its left neighbour from every corner.
                Need(Math.Abs(b.camps[t].x-(b.HomeX(t)+b.HomeX((t+1)%4))/2)<.01f && Math.Abs(b.camps[t].z-(b.HomeZ(t)+b.HomeZ((t+1)%4))/2)<.01f,"obóz między sąsiadami");
            }
            // The first soldiers of every line reach the enemy side of the map.
            b.Choose(0,Perk.Banner);
            float[] far=new float[3];
            for(int i=0;i<30*30;i++)
            {
                b.Step(Dt);
                foreach(var u in b.units) if(u.team==0)
                {
                    float x=u.x-b.HomeX(0), z=u.z-b.HomeZ(0);
                    far[u.lane]=Math.Max(far[u.lane],x*b.WayX(0,u.lane)+z*b.WayZ(0,u.lane));
                }
            }
            Need(far.All(d=>d>12),"marsz z narożnika "+turn);
            b.Reset();
            Need(b.turn==turn && b.HomeX(0)==Battle.X(turn),"miejsce zostaje po restarcie");
        }
    }

    static void Defence()
    {
        Need(Battle.Answers(3,0,0) && Battle.Answers(3,1,0) && !Battle.Answers(3,2,0),"atak z lewej");
        Need(!Battle.Answers(3,0,2) && Battle.Answers(3,1,2) && Battle.Answers(3,2,2),"atak z prawej");
        Need(Battle.Answers(3,0,1) && Battle.Answers(3,1,1) && Battle.Answers(3,2,1),"atak środkiem");
        Need(!Battle.Answers(2,1,0) && !Battle.Answers(2,0,1) && Battle.Answers(2,1,1),"dwie drogi");
        Need(Battle.Answers(4,1,0) && !Battle.Answers(4,2,0) && Battle.Answers(4,2,1) && !Battle.Answers(4,3,1),"cztery drogi");
        // The same rule for the player and for every computer, from every corner.
        for(int turn=0;turn<4;turn++)
        for(int side=0;side<4;side++)
        for(int attacked=0;attacked<3;attacked++)
        {
            var b=Empty(turn:turn);
            int foe=Battle.Destination(side,attacked);
            float hx=b.HomeX(side), hz=b.HomeZ(side);
            var own=new Fighter[3];
            // A little beyond the barracks, where new soldiers appear. The enemy is close to the castle, on his own line.
            for(int l=0;l<3;l++) own[l]=Put(b,side,hx+b.WayX(side,l)*8.5f,hz+b.WayZ(side,l)*8.5f,l);
            var enemy=Put(b,foe,hx+b.WayX(side,attacked)*2,hz+b.WayZ(side,attacked)*2,2-attacked);
            Need(enemy.dest==side && enemy.entry==attacked,"wróg na linii "+attacked);
            b.Step(Dt);
            for(int l=0;l<3;l++)
                Need((own[l].targetId==enemy.id && own[l].state=="Obrona")==Battle.Answers(3,l,attacked),
                    $"strona {side}, atak na linię {attacked}, koszary {l}: {own[l].state}");
        }
        // The far barracks still fight an enemy who stands in front of them.
        var near=Empty();
        var guard=Put(near,0,near.HomeX(0)+near.WayX(0,2)*8.5f,near.HomeZ(0)+near.WayZ(0,2)*8.5f,2);
        var lost=Put(near,1,guard.x-1,guard.z+1,2);
        Need(lost.dest==0 && lost.entry==0,"zabłąkany wróg");
        near.Step(Dt);
        Need(guard.targetId==lost.id,"wróg w zasięgu wzroku");
        // The campaign with two roads.
        var arena=new Battle(opponent:Opening.Army,arena:new Arena { roads=2 }) { autoWaves=false };
        arena.Choose(0,Perk.Order);
        arena.ClearUnits();
        Fighter Man(int team,int road,float x,float z) { var f=Put(arena,team,x,z,1); f.lane=f.entry=road; f.dest=1-team; f.viaCenter=false; return f; }
        var up=Man(0,0,arena.GateAtX(0,0),arena.GateAtZ(0,0)); var down=Man(0,1,arena.GateAtX(0,1),arena.GateAtZ(0,1));
        var raider=Man(1,0,arena.HomeX(0)+1,arena.HomeZ(0)+1.5f);
        arena.Step(Dt);
        Need(up.state=="Obrona" && up.targetId==raider.id && down.state!="Obrona","kampania: broni tylko atakowana droga");
    }

    static void Tide()
    {
        var plain=Empty();
        Wait(plain,()=>plain.elapsed>Battle.TideFirst+1);
        Need(!plain.Flooded(19,0) && plain.TideWait==0 && plain.SlideWait==0,"stara mapa bez nowych zasad");

        var b=Empty(Land.Marsh);
        Need(b.TideWait==Battle.TideFirst && !b.Flooded(0,19),"spokojny początek");
        Wait(b,()=>b.TideLeft>0);
        Need(!b.TideAtCentre && b.Flooded(b.camps[0].x,b.camps[0].z) && b.Flooded(b.camps[2].x,b.camps[2].z) && !b.Flooded(0,0),"pierwszy przypływ na bocznych drogach");
        Need(b.TideLeft==Battle.TideTime,"czas przypływu");
        Wait(b,()=>b.TideLeft==0);
        Need(b.TideAtCentre && b.TideWait==Battle.TidePeriod-Battle.TideTime && !b.Flooded(19,0),"odpływ i zapowiedź środka");
        Wait(b,()=>b.TideLeft>0);
        Need(b.TideAtCentre && b.Flooded(0,0) && !b.Flooded(19,0),"drugi przypływ na środku");

        // On the shore: a footman waits, a griffin flies on, and one caught in the water keeps wading.
        float d=(Battle.TideCentre+.05f)*.70710678f;
        var foot=Put(b,0,-d,-d); var wing=Put(b,0,-d-.9f,-d+.9f,1,Battle.Griffin); var wet=Put(b,0,-2.6f,-2.6f);
        foreach(var f in new[]{foot,wing,wet}) { f.dest=2; f.entry=1; }
        float start=wet.x, air=wing.x;
        for(int i=0;i<60;i++) b.Step(Dt);
        Need(b.TideLeft>0 && Math.Abs(foot.x+d)<.3f && foot.state=="Czeka na odpływ","piechur czeka na brzegu");
        Need(wing.x-air>1.5f,"gryf leci nad wodą");
        float speed=wet.stats.moveSpeed*2*.70710678f;
        Need(wet.x-start<speed*.7f && wet.x-start>speed*.4f,"brodzenie spowalnia");
        for(int i=0;i<30*Battle.TideTime && b.TideLeft>0;i++) b.Step(Dt);
        for(int i=0;i<60;i++) b.Step(Dt);
        Need(foot.x>-d+.8f,"po odpływie marsz rusza");
        b.Reset();
        Need(b.TideWait==Battle.TideFirst,"reset przypływu");
    }

    static void Avalanche()
    {
        var b=Empty(Land.Mountains);
        Need(b.SlideWait==Battle.SlideFirst && b.TideWait==0,"spokojny początek w górach");
        Wait(b,()=>b.SlideWait==1);
        var camp=b.camps[0];
        // Nobody owns the camp yet, so snow hits everyone except those who fly.
        var one=Put(b,0,camp.x,camp.z+1,0); var two=Put(b,1,camp.x+1,camp.z-1,2); var wing=Put(b,0,camp.x-1,camp.z,0,Battle.Griffin); var away=Put(b,0,camp.x,camp.z-9,0);
        foreach(var f in new[]{one,two,wing,away}) { f.hp=5000; f.stun=99; }
        int kills=b.kills[Battle.Wild];
        for(int i=0;i<31;i++) b.Step(Dt);
        Need(b.SlideTime>0 && one.hp==5000-Battle.SlideDamage && two.hp==5000-Battle.SlideDamage && wing.hp==5000 && away.hp==5000,"wolny obóz: śnieg trafia każdego na ziemi");
        Need(one.slow>0 && b.buried.Sum()==0 && b.kills[Battle.Wild]==kills,"spowolnienie w śniegu");
        // The side that holds the camp is safe and gets the gold.
        b.ClearUnits();
        var hero=Put(b,0,camp.x,camp.z,0,2);
        for(int i=0;i<90 && camp.Owner!=0;i++) { hero.stun=99; hero.hp=5000; b.Step(Dt); }
        Need(camp.Owner==0,"przejęcie obozu");
        Wait(b,()=>b.SlideWait==1);
        Need(camp.Owner==0,"obóz zostaje");
        one=Put(b,0,camp.x,camp.z+1,0); two=Put(b,1,camp.x+1,camp.z-1,2);
        one.stun=two.stun=99; one.hp=5000; two.hp=50;
        int earned=b.economies[0].Earned; kills=b.kills[0];
        for(int i=0;i<31;i++) b.Step(Dt);
        Need(one.hp==5000 && !b.units.Contains(two) && b.kills[0]==kills+1 && b.buried[0]==1 && b.economies[0].Earned>earned,"lawina właściciela");
        b.Reset();
        Need(b.SlideWait==Battle.SlideFirst && b.SlideTime<0,"reset lawin");
    }
}
