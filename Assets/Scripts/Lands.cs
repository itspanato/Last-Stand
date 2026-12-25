using System;

// Maps of Last Stand. All of them share the four corners and three lines, but every new one has a rule of its own.
public enum Land { Crossroads, Marsh, Mountains }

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
        if(u.stats.flying || u.beast || u.moveX==0 && u.moveZ==0) return;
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
    void ResetLand()
    {
        SlideTime=-100;
        Array.Clear(buried,0,4);
    }
}
