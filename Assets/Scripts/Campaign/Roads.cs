using System;

// Percentages and bonuses of one side of a campaign battle. 100 means the same as in Last Stand.
public sealed class Boost
{
    public int health=100, attack=100, walls=100, hero=100, gold, income;
    // Barracks level on every line and a hero already on the field.
    public int barracks=1;
    public bool champion;
}

// A campaign battlefield: two castles joined by two, three or four roads. Each road has its own barracks on both ends.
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
    // After the castle falls the villain comes out of the ruins. He has to be beaten as well.
    public bool villain;
    // The rival of the lesson only sends waves: no purchases, no spells, no hero.
    public bool calm;
    public int villainHealth=100, villainAttack=100;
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
    // Maps with several lines: the four sides of Last Stand and the roads of the campaign.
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
    // The enemy grows after the villain's deadline, also during a battle. Soldiers already on the field stay as they are.
    public void Escalate(int health,int attack)
    {
        var s=arena.sides[1];
        if(s.health==health && s.attack==attack) return;
        s.health=health;
        s.attack=attack;
        Tune(1);
    }
    // Rewards of the campaign that are ready before the first wave.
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
            // Only the villain is left. Everyone gathers at the ruins and waits for him.
            x=villain!=null ? villain.x : side*(Roads.Home-6.5f);
            z=villain!=null ? villain.z : Roads.GateZ(arena.roads,u.lane)*.7f;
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

    // ── The villain ─────────────────────────────────────────────────────
    // A placeholder with the body of the Ancient One. The story will give him a name, a model and his own powers.
    public const int VillainDelay=5, VillainPeriod=6, VillainWave=70;
    public const float VillainReach=4.5f;
    public Fighter villain { get; private set; }
    public bool VillainLeft => arena!=null && arena.villain && !slain;
    public float VillainTime { get; private set; }=-100;
    bool slain;
    int rising;
    public int VillainWait => rising==0 ? -1 : Math.Max(0,(rising-ticks+29)/30);

    void ResetVillain() { villain=null; slain=false; rising=0; VillainTime=-100; }

    void Haunt()
    {
        if(!VillainLeft || hp[1]>0) return;
        if(rising==0)
        {
            rising=ticks+30*VillainDelay;
            for(int l=0;l<Lanes;l++) gateHp[Slot(1,l)]=0;
        }
        if(villain==null)
        {
            if(ticks<rising) return;
            var body=stats[BeastStats].Scaled(arena.villainHealth,arena.villainAttack);
            // He marches along the road with the weakest barracks.
            int l=0;
            for(int i=1;i<Lanes;i++) if(gateHp[Slot(0,i)]<gateHp[Slot(0,l)]) l=i;
            villain=new Fighter { id=++nextId,team=1,race=races[1],kind=2,beast=true,stats=body,hp=body.maxHp,attacker=1,lane=l,dest=0,entry=l,
                x=HomeX(1)-3,z=0,yaw=180 };
            units.Add(villain);
            VillainTime=elapsed;
            impacts.Add(new Impact { x=villain.x,z=villain.z,radius=6,team=1,kind=3,wave=true });
            return;
        }
        if(villain.hp<=0) { slain=true; return; }
        if((ticks-rising)%(30*VillainPeriod)!=0) return;
        int power=VillainWave*arena.villainAttack/100;
        bool hit=false;
        foreach(var f in units)
        {
            if(f.team==1 || f.hp<=0 || Distance2(f,villain.x,villain.z)>VillainReach*VillainReach) continue;
            Smite(f,power,1);
            hit=true;
        }
        if(hit) impacts.Add(new Impact { x=villain.x,z=villain.z,radius=VillainReach,team=1,kind=3,wave=true });
    }
}
