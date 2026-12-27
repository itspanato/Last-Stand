using System;

// Percentages and bonuses of one side of an arena. 100 means the same as in Last Stand.
public sealed class Boost
{
    public int health=100, attack=100, walls=100, hero=100, gold, income;
    // Barracks level on every line and a hero already on the field.
    public int barracks=1;
    public bool champion;
}

// A battlefield with roads, today used by the lesson: two castles joined by two, three or four roads. Each road has its own barracks on both ends.
public sealed class Arena
{
    public int roads=2;
    // Sideways bend of every road in the middle of the map, in metres.
    public float[] bends;
    // How much faster the match ages than in Last Stand. It moves tired archers, great weapons and the second perk.
    public float pace=.45f;
    public readonly Boost[] sides={ new Boost(), new Boost() };
    // The place of the rival's perk in the list of its race.
    public Perk perk=Perk.Banner;
    // The rival of the lesson only sends waves: no purchases, no spells, no hero.
    public bool calm;
}

// The shape of the roads. The map generator uses the same numbers, so soldiers always walk on the painted road.
public static class Roads
{
    public const int Least=2, Most=4;
    public const float Home=19, Gate=8.5f;
    const int Smooth=6;
    static readonly float[][] angles={ new[]{ 34f,-34f }, new[]{ 50f,0f,-50f }, new[]{ 63f,21f,-21f,-63f } };
    static readonly float[][] tracks={ new[]{ 6f,-6f }, new[]{ 9.5f,0f,-9.5f }, new[]{ 12f,4f,-4f,-12f } };

    public static float GateX(int roads,int l) => -Home+Gate*(float)Math.Cos(angles[roads-Least][l]*Math.PI/180);
    public static float GateZ(int roads,int l) => Gate*(float)Math.Sin(angles[roads-Least][l]*Math.PI/180);
    public static float Track(int roads,int l) => tracks[roads-Least][l];

    // Points x, z from the player's castle to the enemy one. x always grows. Road 0 is the highest on the screen.
    public static float[] Line(int roads,int l,float[] bends=null)
    {
        float gx=GateX(roads,l), gz=GateZ(roads,l), z=Track(roads,l), bend=bends!=null && l<bends.Length ? bends[l] : 0;
        var p=new[]{ -Home,0f, gx,gz, -6.5f,z+bend*.35f, 0,z+bend, 6.5f,z+bend*.35f, -gx,gz, Home,0f };
        int n=p.Length/2;
        var line=new float[((n-1)*Smooth+1)*2];
        for(int i=0;i<n-1;i++)
            for(int k=0;k<Smooth;k++)
                for(int c=0;c<2;c++)
                {
                    float a=p[2*Math.Max(0,i-1)+c], b=p[2*i+c], d=p[2*i+2+c], e=p[2*Math.Min(n-1,i+2)+c], t=k/(float)Smooth;
                    line[2*(i*Smooth+k)+c]=.5f*(2*b+(d-a)*t+(2*a-5*b+4*d-e)*t*t+(3*b-a-3*d+e)*t*t*t);
                }
        line[line.Length-2]=Home; line[line.Length-1]=0;
        return line;
    }
}

public partial class Battle
{
    public readonly Arena arena;
    // Maps with several lines: the four sides of Last Stand and the roads of an arena.
    public bool Open => four || arena!=null;
    public readonly float pace=1;
    // Seconds of a normal match that this moment corresponds to.
    float Age => ticks/30f/pace;
    readonly float[][] roads;
    readonly UnitStats[][] tuned=new UnitStats[4][];
    UnitStats[] Troops(int team) => team<4 && tuned[team]!=null ? tuned[team] : stats;

    static float[][] Lay(Arena arena)
    {
        if(arena==null) return null;
        var all=new float[arena.roads][];
        for(int l=0;l<all.Length;l++) all[l]=Roads.Line(arena.roads,l,arena.bends);
        return all;
    }

    void Tune(int team)
    {
        var s=arena.sides[team];
        tuned[team]=new UnitStats[stats.Length];
        for(int i=0;i<stats.Length;i++) tuned[team][i]=stats[i].Scaled(s.health,s.attack);
    }
    // Bonuses of the arena that are ready before the first wave.
    void Outfit()
    {
        if(arena==null) return;
        for(int t=0;t<2;t++)
        {
            var s=arena.sides[t];
            economies[t].Grant(s.gold,s.income,Math.Min(Economy.MaxBarracks,s.barracks));
        }
    }

    // Where the road of this side is after d metres in a straight line from its castle. Used by creeping taint.
    void AlongRoad(int team,int l,float d,out float x,out float z)
    {
        var line=roads[l];
        x=line[0]; z=line[1];
        for(int i=0;i<line.Length;i+=2)
        {
            x=line[i]; z=line[i+1];
            if((x+Roads.Home)*(x+Roads.Home)+z*z>=d*d) break;
        }
        if(team==1) x=-x;
    }

    void Muster(Fighter u,int l,bool guards)
    {
        u.lane=l;
        u.dest=1-u.team;
        u.entry=l;
        int side=u.team==0 ? 1 : -1;
        float dx=Roads.GateX(arena.roads,l)+Roads.Home, dz=Roads.GateZ(arena.roads,l), n=Roads.Gate, start=guards?4:n+1.5f, offset=u.z;
        dx/=n; dz/=n;
        u.x=side*(-Roads.Home+dx*start-dz*offset);
        u.z=dz*start+dx*offset;
        u.yaw=(float)(-Math.Atan2(dz,side*dx)*57.29578);
    }

    // The next point of the road. False when the soldier already sees the barracks or the castle he attacks.
    bool Follow(Fighter u,out float x,out float z,out bool gate)
    {
        gate=false;
        if(u.recall)
        {
            x=HomeX(u.team); z=HomeZ(u.team);
            if(!AtHome(u)) return true;
            u.recall=false;
        }
        int enemy=1-u.team, side=u.team==0 ? 1 : -1;
        if(hp[enemy]<=0)
        {
            x=side*(Roads.Home-6.5f);
            z=Roads.GateZ(arena.roads,u.lane)*.7f;
            return true;
        }
        gate=gateHp[Slot(enemy,u.lane)]>0;
        x=gate ? GateAtX(enemy,u.lane) : HomeX(enemy);
        z=gate ? GateAtZ(enemy,u.lane) : HomeZ(enemy);
        if(Distance2(u,x,z)<=64) return false;
        // Both armies share the points: one walks them forwards, the other backwards.
        var line=roads[u.lane];
        int n=line.Length/2;
        for(int k=0;k<n;k++)
        {
            int i=side>0 ? k : n-1-k;
            if((line[2*i]-u.x)*side<=.4f) continue;
            if((x-line[2*i])*side<=0) break;
            x=line[2*i]; z=line[2*i+1];
            return true;
        }
        return false;
    }
}
