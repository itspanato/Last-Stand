public partial class Battle
{
    public readonly bool four;
    public int Sides => four ? 4 : 2;
    public int Lanes => four ? 3 : arena!=null ? arena.roads : 1;
    public int Slot(int team,int lane) => team + Sides*lane;
    public int lane;
    public int Active => Slot(0,lane);

    // ── To the last barracks ────────────────────────────────────────────
    // A side normally falls together with its castle. With this rule of the ladder it fights on while any of its barracks
    // stands: it keeps its gold, its people and the waves of those barracks. Only the castle itself is gone, with its
    // archers, its spell and its repairs, and nothing can bring it back.
    readonly bool holdout;
    public bool Alive(int t) => hp[t]>0 || holdout && Standing(t)>0;
    public int Standing(int t) { int n=0; for(int l=0;l<Lanes;l++) if(gateHp[Slot(t,l)]>0) n++; return n; }
    // Without a castle, soldiers come only from the barracks that still stand.
    public bool Trains(int slot) => hp[slot%Sides]>0 || holdout && gateHp[slot]>0;
    // The second of the match when the castle fell, or zero.
    readonly float[] razed=new float[4];
    public float Razed(int t) => razed[t];
    // The closest barracks of a side that has already lost its castle.
    int Refuge(Fighter u,int t)
    {
        int best=u.entry;
        float near=float.MaxValue;
        for(int l=0;l<Lanes;l++)
        {
            float d=Distance2(u,GateAtX(t,l),GateAtZ(t,l));
            if(gateHp[Slot(t,l)]==0 || d>=near) continue;
            near=d;
            best=l;
        }
        return best;
    }
#if LASTSTAND_SIM
    // Balance simulations continue after the player's defeat, until one side is left.
    public bool Ended => arena!=null ? hp[0]<=0 || hp[1]<=0 : (Alive(0)?1:0)+(Alive(1)?1:0)+(four && Alive(2)?1:0)+(four && Alive(3)?1:0)<=1;
    public sealed class Lineup { public Opening[] Styles; public Perk[] Perks, Seconds; }
    [System.ThreadStatic] public static Lineup Script;
#else
    public bool Ended => !Alive(0) || (!Alive(1) && (!four || (!Alive(2) && !Alive(3))));
#endif

    // The four corners of the map, clockwise from the south-west one. HomeX tells which side lives where.
    // Lanes 0/1/2 = left/centre/right.
    public static float X(int t) => t<2 ? -19 : 19;
    public static float Z(int t) => t==0 || t==3 ? -19 : 19;
    public static int Destination(int team,int lane) => (team+lane+1)%4;
    public static float DX(int t,int l) => (X(Destination(t,l))-X(t))*(l==1 ? .70710678f : 1f)/38;
    public static float DZ(int t,int l) => (Z(Destination(t,l))-Z(t))*(l==1 ? .70710678f : 1f)/38;
    public static float GX(int t,int l) => X(t)+DX(t,l)*7;
    public static float GZ(int t,int l) => Z(t)+DZ(t,l)*7;
    static float Distance2(Fighter u,float x,float z) => (u.x-x)*(u.x-x)+(u.z-z)*(u.z-z);
    bool AtHome(Fighter u) => u.team!=Wild && Distance2(u,HomeX(u.team),HomeZ(u.team))<100;

    void Deploy(Fighter u,int l,bool guards)
    {
        if(arena!=null) { Muster(u,l,guards); return; }
        int t=u.team;
        u.lane=l;
        u.dest=Destination(t,l);
        u.entry=2-l;
        u.viaCenter=l==1;
        float offset=u.z, start=guards?4:8.5f;
        float dx=WayX(t,l), dz=WayZ(t,l);
        u.x=HomeX(t)+dx*start-dz*offset;
        u.z=HomeZ(t)+dz*start+dx*offset;
        u.yaw=(float)(-System.Math.Atan2(dz,dx)*57.29578);
    }

    // Visit each fallen corner before turning onto the next edge.
    internal bool Route(Fighter u,out float x,out float z,out bool gate)
    {
        if(arena!=null) return Follow(u,out x,out z,out gate);
        gate=false;
        if(u.recall)
        {
            x=HomeX(u.team); z=HomeZ(u.team);
            if(!AtHome(u)) return true;
            u.recall=false;
        }
        if(u.beast && u.team==Wild) { x=z=0; return true; }
        if(land==Land.Volcano && !u.stats.flying && !u.god && !u.viaCenter && u.entry!=1 && (u.dest-u.team&1)==1 && AtHome(u) && Shut(u.team,u.dest)) Detour(u);
        if(u.viaCenter)
        {
            x=z=0;
            if(u.x*u.x+u.z*u.z>4) return true;
            u.viaCenter=false;
        }
        int t=u.dest;
        x=HomeX(t); z=HomeZ(t);
        if(!Alive(t))
        {
            if(Distance2(u,x,z)>4) return true;
            int step=u.lane==2 ? 3 : 1;
            int next=(t+step)%4;
            if(next==u.team)
            {
                // Both neighbours are gone. Cross their diagonal to the surviving base.
                next=(t+2)%4;
                u.entry=1;
                u.viaCenter=true;
                x=z=0;
            }
            else
            {
                u.entry=step==1 ? 2 : 0;
                x=HomeX(next); z=HomeZ(next);
                if(land==Land.Volcano && !u.stats.flying && Shut(t,next)) { Detour(u); x=z=0; }
            }
            u.dest=next;
            return true;
        }
        if(hp[t]<=0 && gateHp[Slot(t,u.entry)]==0) u.entry=Refuge(u,t);
        gate=gateHp[Slot(t,u.entry)]>0;
        if(gate) { x=GateAtX(t,u.entry); z=GateAtZ(t,u.entry); }
        return false;
    }

    int eliminated;
    // When each side dropped out, in seconds of the match. Zero while it plays.
    readonly float[] fell=new float[4];
    public float Fell(int t) => Alive(t) ? 0 : fell[t]>0 ? fell[t] : elapsed;
    void RemoveFallen()
    {
        for(int t=0;t<4;t++)
        {
            if(Alive(t) || (eliminated & (1<<t))!=0) continue;
            eliminated |= 1<<t;
            fell[t]=elapsed;
            for(int l=0;l<3;l++) gateHp[Slot(t,l)]=0;
            heroes[t].Body=null;
            if(heroes[t+4]!=null) heroes[t+4].Body=null;
            if(selected?.team==t) selected=null;
            for(int i=units.Count-1;i>=0;i--)
                if(units[i].team==t) { units[i].hp=0; units.RemoveAt(i); }
            spores.RemoveAll(s => s.team==t);
            taints.RemoveAll(s => s.team==t);
            bones.RemoveAll(s => s.team==t);
            for(int i=shots.Count-1;i>=0;i--)
                if(shots[i].team==t || shots[i].target?.team==t) shots.RemoveAt(i);
        }
    }

    public int Danger(int t)
    {
        int result=-1;
        float nearest=196;
        foreach(var f in units)
        {
            if(f.team==t) continue;
            float d=Distance2(f,HomeX(t),HomeZ(t));
            if(d>=nearest) continue;
            nearest=d;
            result=arena!=null ? f.lane : f.entry;
        }
        return result;
    }

    public readonly Commander[] commanders=new Commander[4];

    // Two casts of rivals cover all six perks between them. The slowest opening gets
    // perks that are strong early, so that no rival is a free target.
    Perk RivalPerk(Opening style) =>
        arena!=null ? arena.perk : !four ? Perk.Banner :
        style==Opening.Market ? alternate ? Perk.Crossbows : Perk.Camps :
        style==Opening.Army ? alternate ? Perk.Priests : Perk.Banner :
        alternate ? Perk.Order : Perk.Halberds;

    void StartCommanders()
    {
        for(int t=1;t<Sides;t++)
        {
#if LASTSTAND_SIM
            commanders[t]=new Commander(t,Script.Styles[t],level,step,land);
            Choose(t,Script.Perks[t]);
#else
            commanders[t]=new Commander(t,four?(Opening)(t-1):opponent.Value,level,step,land);
            Choose(t,Races.Pick(races[t],RivalPerk(commanders[t].style)));
#endif
            commanders[t].Decide(this);
        }
    }
}
