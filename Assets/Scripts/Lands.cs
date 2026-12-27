using System;

// Maps of Last Stand. All of them share the four corners and three lines, but every new one has a rule of its own.
public enum Land { Crossroads, Marsh, Mountains, Mine, Desert, Volcano, Rift, Blizzard }

public partial class Battle
{
    public readonly Land land;
    // The corner of the map given to side 0. The others follow clockwise, so left, centre and right keep their meaning.
    public readonly int turn;
    public int Place(int t) => (t+turn)&3;
    // The camera never turns. From the two northern corners the left line runs to the right side of the screen,
    // so names and buttons follow the screen. The same call translates both ways.
    public int OnScreen(int t,int l) => four && (Place(t)==1 || Place(t)==2) ? 2-l : l;
    public float WayX(int t,int l) => DX(Place(t),l);
    public float WayZ(int t,int l) => DZ(Place(t),l);

    // ── Races on the new maps ───────────────────────────────────────────
    // Health of soldiers in percent: humans, fungi, stones, demons, undead, godmakers. The rules of these maps favour
    // some races, so a small correction brings the chances back together. Heroes and castles stay the same.
    public static readonly int[][] Climate={
        null, null, null,
        new[]{ 103,102,98,103,94,101,98,101,101,100,100,99 },
        new[]{ 103,100,98,100,95,100,94,102,100,101,101,100 },
        new[]{ 99,101,106,101,96,100,100,100,100,100,100,100 },
        new[]{ 97,97,104,98,94,103,110,97,102,110,97,105 },
        new[]{ 100,99,100,104,96,100,102,100,100,97,98,101 },
    };
    // Damage in percent, only where health alone was not enough.
    public static readonly int[][] Vigour={ null, null, null, null, null, new[]{ 100,100,110,100,93,100,100,100,100,100,100,100 }, new[]{ 100,100,100,100,96,100,105,100,100,110,100,100 }, null };
    public static int Health(Land land,Race race) => Climate[(int)land]?[(int)race] ?? 100;
    public static int Attack(Land land,Race race) => Vigour[(int)land]?[(int)race] ?? 100;
    void Acclimate()
    {
        for(int t=0;t<Sides;t++)
        {
            int health=Health(land,races[t]), attack=Attack(land,races[t]);
            if(t>0 && Faces(Hurdle.Army)) { health+=Ladder.Toughness; attack+=Ladder.Sharpness; }
            if(health==100 && attack==100) continue;
            tuned[t]=new UnitStats[stats.Length];
            for(int i=0;i<stats.Length;i++) tuned[t][i]=stats[i].Scaled(health,attack);
        }
    }

    // ── Defence of the castle ───────────────────────────────────────────
    // Only the attacked line and the one next to it turn back. An attack through the centre calls everyone,
    // with two roads there is no centre, so each road looks after itself.
    public static bool Answers(int lanes,int line,int attacked) =>
        line==attacked || lanes>2 && Math.Abs(line-attacked)==1;
    // The line of side t from which this enemy attacks.
    int Side(int t,Fighter enemy)
    {
        if(arena!=null) return enemy.lane;
        if(enemy.dest==t) return enemy.entry;
        // Somebody passing by, for example in a chase: count the closest road.
        int best=1;
        float most=float.MinValue, x=enemy.x-HomeX(t), z=enemy.z-HomeZ(t);
        for(int l=0;l<Lanes;l++)
        {
            float along=x*WayX(t,l)+z*WayZ(t,l);
            if(along<=most) continue;
            most=along;
            best=l;
        }
        return best;
    }

    // ── Marsh: the tide ─────────────────────────────────────────────────
    // The water rises in turns over the four side roads and over the crossing. Nobody on foot enters it,
    // those caught inside wade out slowly, and those who fly do not care.
    public const int TideFirst=45, TidePeriod=40, TideTime=14, TideWarning=6;
    public const float TideCentre=8, TideSide=5.5f, Wade=.55f, Shore=.8f;
    int TideClock => ticks-30*TideFirst;
    bool HighWater => land==Land.Marsh && TideClock>=0 && TideClock%(30*TidePeriod)<30*TideTime;
    // True when the current or the next tide covers the crossing, false when it covers the side roads.
    public bool TideAtCentre { get { int c=TideClock; return c>=0 && (c/(30*TidePeriod)+(HighWater ? 0 : 1))%2==1; } }
    public int TideLeft => HighWater ? TideTime-TideClock%(30*TidePeriod)/30 : 0;
    public int TideWait => land!=Land.Marsh || HighWater ? 0 :
        TideClock<0 ? (-TideClock+29)/30 : TidePeriod-TideClock%(30*TidePeriod)/30;
    // From 0 to 1 while the water rises and falls. Only the picture uses it.
    public float TideLevel
    {
        get
        {
            if(!HighWater) return 0;
            float t=TideClock%(30*TidePeriod)/30f;
            return Math.Min(1,Math.Min(t,TideTime-t));
        }
    }
    // How deep in the water a point is, in metres from the shore. Negative on dry land.
    float Depth(float x,float z)
    {
        if(TideAtCentre) return TideCentre-(float)Math.Sqrt(x*x+z*z);
        float best=float.MinValue;
        foreach(var c in camps) best=Math.Max(best,TideSide-(float)Math.Sqrt((x-c.x)*(x-c.x)+(z-c.z)*(z-c.z)));
        return best;
    }
    public bool Flooded(float x,float z) => HighWater && Depth(x,z)>0;
    // The monster stands in the middle and does not mind water.
    void Ford(Fighter u)
    {
        if(u.stats.flying || u.beast || u.god || u.moveX==0 && u.moveZ==0) return;
        float now=Depth(u.x,u.z);
        if(now>Shore) { u.moveX*=Wade; u.moveZ*=Wade; return; }
        float next=Depth(u.x+u.moveX,u.z+u.moveZ);
        if(next<=0 || next<=now) return;
        u.moveX=u.moveZ=u.run=0;
        u.state="Czeka na odpływ";
    }

    // ── Mountains: avalanches ───────────────────────────────────────────
    // Snow comes down on every camp at the same time. The owner knows the slope, so his soldiers are safe.
    public const int SlideFirst=60, SlidePeriod=45, SlideWarning=5, SlideDamage=110, SlideSlow=3;
    public const float SlideRadius=5.5f;
    public float SlideTime { get; private set; }=-100;
    public readonly int[] buried=new int[4];
    public int SlideWait
    {
        get
        {
            if(land!=Land.Mountains) return 0;
            int c=ticks-30*SlideFirst;
            return c<0 ? (-c+29)/30 : SlidePeriod-c%(30*SlidePeriod)/30;
        }
    }
    void Slide()
    {
        int c=ticks-30*SlideFirst;
        if(land!=Land.Mountains || c<0 || c%(30*SlidePeriod)!=0) return;
        SlideTime=elapsed;
        foreach(var camp in camps)
            foreach(var f in units)
            {
                if(f.team==camp.Owner || f.hp<=0 || f.stats.flying || Distance2(f,camp.x,camp.z)>SlideRadius*SlideRadius) continue;
                Smite(f,SlideDamage,camp.Owner<0 ? Wild : camp.Owner);
                f.slow=SlideSlow;
                if(camp.Owner>=0) buried[camp.Owner]++;
            }
    }

    // ── The old mine ────────────────────────────────────────────────────
    // A gold mine at the crossing. The side with the most soldiers on foot takes it over and keeps it
    // until somebody else outnumbers everyone there. While the monster is awake, nobody digs.
    public const int MinePay=5, MineTicks=180;
    public const float MineRadius=6;
    public int MineOwner { get; private set; }=-1;
    public int MineChallenger { get; private set; }=-1;
    public int MineProgress { get; private set; }
    public float MineTime { get; private set; }=-100;
    public int MineLost { get; private set; }=-1;
    public readonly int[] mineGold=new int[4], miners=new int[4];
    public int MineIncome(int t) => land==Land.Mine && MineOwner==t && !MineShut ? MinePay : 0;
    public bool MineShut => land==Land.Mine && beast!=null;
    // The computer wants the mine when it can be taken.
    public bool MineWanted(int t) => land==Land.Mine && beast==null && MineOwner!=t;
    void Dig()
    {
        if(land!=Land.Mine) return;
        if(MineOwner>=0 && !Alive(MineOwner)) MineOwner=-1;
        Array.Clear(miners,0,4);
        foreach(var f in units)
            if(f.team<4 && f.hp>0 && !f.stats.flying && Distance2(f,0,0)<=MineRadius*MineRadius) miners[f.team]++;
        int best=-1, most=0;
        for(int t=0;t<4;t++)
        {
            if(miners[t]>most) { most=miners[t]; best=t; }
            else if(miners[t]==most) best=-1;
        }
        if(MineShut || best==MineOwner) best=-1;
        if(best!=MineChallenger) { MineChallenger=best; MineProgress=0; }
        if(best>=0 && ++MineProgress>=MineTicks)
        {
            MineLost=MineOwner;
            MineOwner=best;
            MineChallenger=-1;
            MineProgress=0;
            MineTime=elapsed;
        }
        if(MineOwner<0 || MineShut || ticks%30!=0) return;
        economies[MineOwner].CampIncome(MinePay);
        mineGold[MineOwner]+=MinePay;
    }

    // ── Desert: the sandstorm ───────────────────────────────────────────
    // Whoever shoots sees less in the sand: archers, mages, castle towers and the stone circle's wave.
    public const int StormFirst=50, StormPeriod=50, StormTime=16, StormWarning=6, StormSight=75;
    int StormClock => ticks-30*StormFirst;
    public bool Sandstorm => land==Land.Desert && StormClock>=0 && StormClock%(30*StormPeriod)<30*StormTime;
    public int StormLeft => Sandstorm ? StormTime-StormClock%(30*StormPeriod)/30 : 0;
    public int StormWait => land!=Land.Desert || Sandstorm ? 0 :
        StormClock<0 ? (-StormClock+29)/30 : StormPeriod-StormClock%(30*StormPeriod)/30;
    // From 0 to 1 while the sand rises and settles. Only the picture uses it.
    public float StormLevel
    {
        get
        {
            if(!Sandstorm) return 0;
            float t=StormClock%(30*StormPeriod)/30f;
            return Math.Min(1,Math.Min(t,StormTime-t)/1.5f);
        }
    }
    float Sight => Sandstorm ? StormSight/100f : 1;

    // ── Volcano: lava ───────────────────────────────────────────────────
    // Lava always covers two opposite side roads. When it moves, the other two open, so every side
    // has one side road open and one closed, and the soldiers of the closed one march through the centre.
    public const int LavaFirst=60, LavaPeriod=50, LavaWarning=8, LavaBurn=30;
    public const float LavaRadius=5.5f;
    // The parity of the closed roads at a given tick, -1 before the first eruption.
    int LavaAt(int tick)
    {
        int c=tick-30*LavaFirst;
        return land!=Land.Volcano || c<0 ? -1 : c/(30*LavaPeriod)%2;
    }
    public int LavaRoads => LavaAt(ticks);
    public int LavaNext => LavaRoads==0 ? 1 : 0;
    public int LavaWait
    {
        get
        {
            if(land!=Land.Volcano) return 0;
            int c=ticks-30*LavaFirst;
            return c<0 ? (-c+29)/30 : LavaPeriod-c%(30*LavaPeriod)/30;
        }
    }
    // How many times the lava has moved since the first eruption.
    public int LavaChanges => LavaRoads<0 ? 0 : (ticks-30*LavaFirst)/(30*LavaPeriod);
    // Seconds since the last change, for the picture.
    public float LavaAge => LavaRoads<0 ? 0 : (ticks-30*LavaFirst)%(30*LavaPeriod)/30f;
    // Road number i leads through camp number i, from side i to its left neighbour.
    public bool Closed(int i) => LavaRoads==(i&1);
    static int Road(int a,int b) => (a+1)%4==b ? a : b;
    // Would somebody who leaves a now meet lava on the way to the neighbour b?
    bool Shut(int a,int b)
    {
        int road=Road(a,b)&1;
        return LavaAt(ticks+30*3)==road || LavaAt(ticks+30*11)==road;
    }
    // Through the centre to the middle barracks of the same enemy.
    static void Detour(Fighter u) { u.viaCenter=true; u.entry=1; }
    bool Hot(float x,float z,float margin,out Camp at)
    {
        at=null;
        if(LavaRoads<0) return false;
        for(int i=LavaRoads;i<4;i+=2)
        {
            var c=camps[i];
            if((x-c.x)*(x-c.x)+(z-c.z)*(z-c.z)>=(LavaRadius+margin)*(LavaRadius+margin)) continue;
            at=c;
            return true;
        }
        return false;
    }
    public bool Molten(float x,float z) => Hot(x,z,0,out _);
    void Boil()
    {
        if(LavaRoads<0 || ticks%30!=0) return;
        foreach(var f in units)
            if(!f.stats.flying && f.hp>0 && Hot(f.x,f.z,-.5f,out _)) Smite(f,LavaBurn,Wild);
    }
    // Those who fly are not burnt, but the closed road is closed for them too: no crossing above the lava.
    void Skirt(Fighter u)
    {
        if(u.god || u.stun>0) return;
        if(Hot(u.x,u.z,0,out var c))
        {
            // Caught by the lava: out by the shortest way.
            float x=u.x-c.x, z=u.z-c.z, n=(float)Math.Sqrt(x*x+z*z), step=u.stats.moveSpeed*Dt;
            if(n<.01f) { x=-c.x; z=-c.z; n=(float)Math.Sqrt(x*x+z*z); }
            u.moveX=x/n*step;
            u.moveZ=z/n*step;
            u.state=u.stats.flying ? "Omija lawę" : "Ucieka przed lawą";
            return;
        }
        if(u.moveX==0 && u.moveZ==0 || !Hot(u.x+u.moveX,u.z+u.moveZ,0,out c)) return;
        // At the edge: walk around it, and choose the road through the centre.
        float ox=u.x-c.x, oz=u.z-c.z, m=(float)Math.Sqrt(ox*ox+oz*oz), into=(u.moveX*ox+u.moveZ*oz)/m;
        ox/=m; oz/=m;
        if(into<0) { u.moveX-=into*ox; u.moveZ-=into*oz; }
        float pace=u.stats.moveSpeed*Dt*.6f;
        if(u.moveX*u.moveX+u.moveZ*u.moveZ<pace*pace)
        {
            // Straight at the lava: turn towards the centre of the map.
            float side=oz*c.x-ox*c.z>0 ? 1 : -1;
            u.moveX=-oz*side*pace;
            u.moveZ=ox*side*pace;
        }
        if(u.targetId>0) return;
        u.state="Omija lawę";
        if(!u.viaCenter && u.entry!=1 && !u.recall) Detour(u);
    }
    // ── The Rift: the map is the fifth opponent ─────────────────────────
    // An earthquake every 40 seconds damages the castle and the barracks of every side, each one harder than
    // the last. Whoever demolished a rival building since the previous quake is spared, so attack is the best
    // defence. The quake can bring down barracks, but the last blow to a castle always belongs to a rival.
    // The same goes for the last barracks of a side that fights on without its castle.
    public const int QuakeFirst=60, QuakePeriod=40, QuakeWarning=6, QuakeFloor=10;
    // Percent of full health: the first quake, the growth with every next one and the limit.
    public const int GateFirst=12, GateGrowth=3, GateLimit=42, KeepFirst=5, KeepGrowth=1, KeepLimit=20;
    // The chasm at the crossing opens wider every time and burns those on foot who stand over it.
    public const int RiftDamage=120, QuakeSouls=6;
    public const float RiftFirst=3, RiftGrowth=.4f, RiftLimit=7, RiftStun=1.5f, QuakeStun=.6f;
    // The whole match runs faster: great weapons, second perks and tired castle archers come earlier.
#if LASTSTAND_SIM
    public static float RiftPace=.62f;
    public static int QuakeForce=100;
#else
    public const float RiftPace=.62f;
    public const int QuakeForce=100;
#endif
    public int Quakes { get; private set; }
    public float QuakeTime { get; private set; }=-100;
    // Sides that earned mercy for the next quake, and those spared or hit by the last one.
    public readonly bool[] mercy=new bool[4], spared=new bool[4], ruined=new bool[4];
    public readonly int[] shaken=new int[4], quaked=new int[4];
    public static int GateLoss(int n) => Math.Min(GateLimit,GateFirst+GateGrowth*(n-1))*QuakeForce/100;
    public static int KeepLoss(int n) => Math.Min(KeepLimit,KeepFirst+KeepGrowth*(n-1))*QuakeForce/100;
    public static float RiftSize(int n) => n<=0 ? 0 : Math.Min(RiftLimit,RiftFirst+RiftGrowth*(n-1));
    public float RiftRadius => land==Land.Rift ? RiftSize(Quakes) : 0;
    public int QuakeWait
    {
        get
        {
            if(land!=Land.Rift) return 0;
            int c=ticks-30*QuakeFirst;
            return c<0 ? (-c+29)/30 : QuakePeriod-c%(30*QuakePeriod)/30;
        }
    }
    // Strong walls stand firmer.
    int Tremor(int t,int max,int percent) => Math.Max(1,max*percent/100*(100-8*economies[t].Walls)/100);
    void Raze(int team) { if(land==Land.Rift && team<4) mercy[team]=true; }
    void Quake()
    {
        int c=ticks-30*QuakeFirst;
        if(land!=Land.Rift || c<0 || c%(30*QuakePeriod)!=0) return;
        Quakes++;
        QuakeTime=elapsed;
        for(int t=0;t<Sides;t++)
        {
            spared[t]=mercy[t] && Alive(t);
            mercy[t]=false;
            shaken[t]=0;
            ruined[t]=false;
            // The cracked earth lets out souls, and the urns of the Bodiless catch them.
            if(abysses[t]!=null && Alive(t)) for(int l=0;l<Lanes;l++) Pour(t,l,QuakeSouls);
            if(!Alive(t) || spared[t]) continue;
            for(int l=0;l<Lanes;l++)
            {
                int slot=Slot(t,l), before=gateHp[slot];
                if(before==0) continue;
                int tremor=Tremor(t,BarracksMax(t),GateLoss(Quakes));
                if(hp[t]<=0 && Standing(t)==1) tremor=Math.Min(tremor,Math.Max(0,before-BarracksMax(t)*QuakeFloor/100));
                HitGate(Wild,slot,tremor);
                shaken[t]+=before-gateHp[slot];
                if(gateHp[slot]==0) { quaked[t]++; ruined[t]=true; }
            }
            int floor=CastleMax(t)*QuakeFloor/100, castle=hp[t];
            if(castle>0) HitCastle(Wild,t,Math.Min(Math.Max(0,castle-floor),Tremor(t,CastleMax(t),KeepLoss(Quakes))));
            shaken[t]+=castle-hp[t];
        }
        // The monster of the crossing belongs to the Rift.
        float reach=RiftRadius*RiftRadius;
        foreach(var f in units)
        {
            if(f.stats.flying || f.hp<=0 || f.team==Wild) continue;
            bool over=f.x*f.x+f.z*f.z<=reach;
            f.daze=Math.Max(f.daze,over ? RiftStun : QuakeStun);
            if(over) Smite(f,RiftDamage,Wild);
        }
    }
    void ResetLand()
    {
        Quakes=0;
        QuakeTime=-100;
        Array.Clear(mercy,0,4);
        Array.Clear(spared,0,4);
        Array.Clear(ruined,0,4);
        Array.Clear(shaken,0,4);
        Array.Clear(quaked,0,4);
        SlideTime=MineTime=-100;
        MineOwner=MineChallenger=MineLost=-1;
        MineProgress=0;
        Array.Clear(buried,0,4);
        Array.Clear(mineGold,0,4);
        Array.Clear(miners,0,4);
    }
}
