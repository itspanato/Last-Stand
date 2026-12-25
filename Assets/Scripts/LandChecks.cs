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
        Mine();
        Desert();
        Volcano();
        Climate();
    }

    // The correction of races is small and works only on the maps that ask for it.
    static void Climate()
    {
        foreach(Land land in Enum.GetValues(typeof(Land)))
        {
            Need(Races.All.All(r=>Battle.Health(land,r)>=90 && Battle.Health(land,r)<=110 && Battle.Attack(land,r)>=90 && Battle.Attack(land,r)<=110),"poprawka rasy jest mała");
            var b=new Battle(four:true,land:land,races:new[]{ Race.Stones,Race.Undead,Race.Fungi,Race.Humans });
            foreach(var u in b.units)
            {
                var plain=b.stats.First(s=>s.label==u.stats.label);
                int health=Battle.Health(land,u.race);
                Need(u.stats.maxHp==(plain.maxHp*health+50)/100 && u.hp==u.stats.maxHp && u.stats.damage==(plain.damage*Battle.Attack(land,u.race)+50)/100,"zdrowie rasy na mapie "+land);
            }
            if(land<Land.Mine) Need(Races.All.All(r=>Battle.Health(land,r)==100 && Battle.Attack(land,r)==100),"stare mapy bez poprawek");
        }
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

    static void Mine()
    {
        var plain=Empty();
        Put(plain,0,0,1); Wait(plain,()=>plain.elapsed>6);
        Need(plain.MineOwner<0 && !plain.MineWanted(1) && plain.StormWait==0 && plain.LavaWait==0 && !plain.Closed(0),"stara mapa bez kopalni, burzy i lawy");

        var b=Empty(Land.Mine);
        void Hold(int ticks,params Fighter[] who) { for(int i=0;i<ticks;i++) { foreach(var f in who) { f.stun=99; f.hp=5000; } b.Step(Dt); } }
        Need(b.MineOwner<0 && b.MineWanted(0),"kopalnia na początku jest niczyja");
        // A griffin does not dig, and a tie changes nothing.
        var wing=Put(b,1,1,2,1,Battle.Griffin); var one=Put(b,0,-2,0); var foe=Put(b,1,2,0);
        Hold(Battle.MineTicks+5,wing,one,foe);
        Need(b.MineOwner<0 && b.MineChallenger<0 && b.miners[0]==1 && b.miners[1]==1,"remis nie daje kopalni");
        var two=Put(b,0,-3,1);
        Hold(Battle.MineTicks-10,wing,one,two,foe);
        Need(b.MineChallenger==0 && b.MineOwner<0 && b.MineProgress>0,"przejmowanie trwa");
        Hold(20,wing,one,two,foe);
        Need(b.MineOwner==0 && !b.MineWanted(0) && b.MineWanted(1),"większość bierze kopalnię");
        // It pays also after the soldiers leave.
        b.ClearUnits();
        int gold=b.mineGold[0], earned=b.economies[0].Earned;
        for(int i=0;i<30*5;i++) { b.ClearUnits(); b.Step(Dt); }
        Need(b.MineOwner==0 && b.mineGold[0]==gold+5*Battle.MinePay && b.economies[0].Earned>=earned+5*(Battle.MinePay+b.economies[0].Income),"kopalnia płaci właścicielowi");
        foe=Put(b,2,2,0);
        Hold(Battle.MineTicks+2,foe);
        Need(b.MineOwner==2 && b.MineTime>0,"kopalnia zmienia właściciela");
        b.hp[2]=0;
        b.Step(Dt);
        Need(b.MineOwner<0,"upadły zamek traci kopalnię");
        // The monster stops the work.
        b.Reset(); b.ClearUnits();
        Need(b.MineOwner<0 && b.mineGold[0]==0,"reset kopalni");
        one=Put(b,0,-5.5f,0);
        Hold(Battle.MineTicks+2,one);
        Need(b.MineOwner==0,"kopalnia przed potworem");
        for(int i=0;i<30*400 && b.beast==null;i++) { b.units.RemoveAll(u=>!u.beast); b.Step(Dt); }
        Need(b.beast!=null && b.MineShut,"Prastary zamyka kopalnię");
        gold=b.mineGold[0];
        for(int i=0;i<90;i++) { b.units.RemoveAll(u=>!u.beast); b.Step(Dt); }
        Need(b.mineGold[0]==gold && b.MineOwner==0 && !b.MineWanted(1),"przy Prastarym nikt nie kopie");
    }

    static void Desert()
    {
        // The same duel at the same distance, first in clear air and then in the sand.
        var b=Empty(Land.Desert);
        Need(b.StormWait==Battle.StormFirst && !b.Sandstorm && b.TowerRange==11,"spokojny początek na pustyni");
        (int archer,int footman) Duel()
        {
            b.ClearUnits();
            var bow=Put(b,0,-2.5f,0,1,1); var man=Put(b,1,2.5f,0); var pike=Put(b,2,2.5f,-8); var near=Put(b,3,3.4f,-8);
            foreach(var f in new[]{ man,pike,near }) f.hp=5000;
            bow.stats=bow.stats.Scaled(100,100); bow.stats.moveSpeed=0; man.stats=man.stats.Scaled(100,100); man.stats.moveSpeed=0;
            for(int i=0;i<60;i++) b.Step(Dt);
            return (man.hp,near.hp);
        }
        var clear=Duel();
        Need(clear.archer<5000 && clear.footman<5000,"łucznik i piechur walczą bez burzy");
        Wait(b,()=>b.StormWait==1);
        Wait(b,()=>b.Sandstorm);
        Need(b.StormLeft==Battle.StormTime && Math.Abs(b.TowerRange-11*Battle.StormSight/100f)<.01f,"wieża widzi bliżej");
        var sand=Duel();
        Need(b.Sandstorm && sand.archer==5000 && sand.footman<5000,"w burzy łucznik nie sięga, piechur bije dalej");
        Wait(b,()=>!b.Sandstorm);
        Need(b.StormWait==Battle.StormPeriod-Battle.StormTime && b.TowerRange==11,"koniec burzy");
        Wait(b,()=>b.Sandstorm);
        b.Reset();
        Need(!b.Sandstorm && b.StormWait==Battle.StormFirst,"reset burzy");
    }

    // More than a step inside the lava.
    static bool Hotter(this Battle b,Fighter f) => b.Molten(f.x,f.z) && b.camps.Any(c=>(f.x-c.x)*(f.x-c.x)+(f.z-c.z)*(f.z-c.z)<(Battle.LavaRadius-.25f)*(Battle.LavaRadius-.25f));

    static void Volcano()
    {
        for(int turn=0;turn<4;turn++)
        {
            var b=Empty(Land.Volcano,turn);
            Need(b.LavaWait==Battle.LavaFirst && b.LavaRoads<0 && b.LavaNext==0 && !b.Closed(0) && !b.Molten(b.camps[0].x,b.camps[0].z),"spokojny początek przy wulkanie");
            Wait(b,()=>b.LavaRoads>=0);
            for(int phase=0;phase<2;phase++)
            {
                Need(b.LavaRoads==phase && b.LavaNext==1-phase,"kolej lawy");
                for(int i=0;i<4;i++) Need(b.Closed(i)==((i&1)==phase) && b.Molten(b.camps[i].x,b.camps[i].z)==b.Closed(i),"droga "+i);
                Need(!b.Molten(0,0),"środek zawsze otwarty");
                // Every side has exactly one side road closed. Its soldiers come to the same enemy through the centre.
                for(int t=0;t<4;t++)
                {
                    b.ClearUnits();
                    int shut=0;
                    var men=new Fighter[3];
                    for(int l=0;l<3;l++) men[l]=Put(b,t,b.HomeX(t)+b.WayX(t,l)*8.5f,b.HomeZ(t)+b.WayZ(t,l)*8.5f,l);
                    b.Step(Dt);
                    for(int l=0;l<3;l+=2)
                    {
                        bool closed=b.Closed(l==0 ? t : (t+3)%4);
                        if(closed) shut++;
                        Need(men[l].viaCenter==closed && men[l].entry==(closed ? 1 : 2-l) && men[l].dest==Battle.Destination(t,l),$"objazd strony {t}, linia {l}");
                    }
                    Need(shut==1 && men[1].viaCenter && men[1].entry==1,"jedna droga zamknięta");
                }
                b.ClearUnits();
                if(phase==0) Wait(b,()=>b.LavaRoads==1);
            }
            // Caught on the road: one waits at the edge and turns, one inside runs out burnt, one flies over.
            b.Reset(); b.ClearUnits();
            Wait(b,()=>b.LavaRoads==0);
            var c=b.camps[0];
            float hx=b.HomeX(0)-c.x, hz=b.HomeZ(0)-c.z, n=(float)Math.Sqrt(hx*hx+hz*hz); hx/=n; hz/=n;
            var late=Put(b,0,c.x+hx*(Battle.LavaRadius+.3f),c.z+hz*(Battle.LavaRadius+.3f),0);
            var wet=Put(b,0,c.x+hx*2,c.z+hz*2,0); var wing=Put(b,0,c.x+hx*(Battle.LavaRadius+1),c.z+hz*(Battle.LavaRadius+1),0,Battle.Griffin);
            late.hp=wet.hp=wing.hp=5000;
            bool flew=false;
            for(int i=0;i<30*9;i++)
            {
                b.units.RemoveAll(u=>u!=late && u!=wet && u!=wing);
                b.Step(Dt);
                flew|=wing.hp==5000 && (wing.x-c.x)*hx+(wing.z-c.z)*hz<0;
                Need(!b.Hotter(late),"spóźniony nie wchodzi w lawę");
            }
            Need(late.hp==5000 && late.entry==1 && late.x*late.x+late.z*late.z<150,"spóźniony idzie przez środek");
            Need(wet.hp<5000 && wet.hp>=5000-4*Battle.LavaBurn && !b.Molten(wet.x,wet.z) && wet.entry==1,"złapany ucieka poparzony");
            Need(flew && !wing.viaCenter,"gryf leci nad lawą");
            // A hero called home from behind the lava walks around it.
            b.ClearUnits();
            var hero=Put(b,0,c.x-hx*(Battle.LavaRadius+2),c.z-hz*(Battle.LavaRadius+2),2,2);
            hero.recall=true; hero.hp=5000;
            for(int i=0;i<30*24 && hero.recall;i++) { b.units.RemoveAll(u=>u!=hero); b.hp[0]=b.CastleMax(0); b.Step(Dt); if(b.LavaRoads!=0) break; Need(!b.Hotter(hero),"powrót nie przez lawę"); }
            Need(!hero.recall,"bohater wraca wokół lawy");
        }
    }
}
