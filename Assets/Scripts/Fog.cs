using System;

// Blizzard: a side sees only what stands near its own soldiers, buildings and camps. The computer obeys the same rule.
// What was seen last is remembered: health of castles and barracks and the owners of camps.
public partial class Battle
{
    // Metres. Every soldier sees at least half a metre farther than he looks for enemies, so nobody fights an unseen one.
    public const float SightUnit=7, SightGate=9, SightCastle=14, SightCamp=8;
    // How often the view is counted again, in ticks. Cells are one metre wide.
    const int SightTicks=6, FogHalf=34, FogWidth=2*FogHalf;
    public bool Blind => land==Land.Blizzard;
    // Grows with every new count, so the picture knows when to refresh.
    public int FogStamp { get; private set; }
    readonly byte[] lit=new byte[FogWidth*FogWidth];
    readonly int[] knownCastle=new int[16], knownRank=new int[16], knownGate=new int[48], knownCamp=new int[16];
    readonly float[] knownTime=new float[16];
    static readonly float[] AroundX={ 1,.7071f,0,-.7071f,-1,-.7071f,0,.7071f }, AroundZ={ 0,.7071f,1,.7071f,0,-.7071f,-1,-.7071f };

    // After the match, or after the fall of a side, nothing is hidden from it.
    bool AllSeen(int t) => !Blind || Ended || t<0 || t>=Sides || !Alive(t);
    public bool Sees(int t,float x,float z)
    {
        if(AllSeen(t)) return true;
        int i=(int)Math.Floor(x)+FogHalf, j=(int)Math.Floor(z)+FogHalf;
        return i>=0 && j>=0 && i<FogWidth && j<FogWidth && (lit[j*FogWidth+i]>>t&1)!=0;
    }
    // Something wide, like a building or a spell, is seen as soon as its edge is.
    public bool Sees(int t,float x,float z,float wide)
    {
        if(Sees(t,x,z)) return true;
        for(int i=0;i<8;i++) if(Sees(t,x+AroundX[i]*wide,z+AroundZ[i]*wide)) return true;
        return false;
    }
    public const float BuildingWide=2.5f;
    public bool SeesCastle(int t,int enemy) => t==enemy || Sees(t,HomeX(enemy),HomeZ(enemy),BuildingWide);
    public bool SeesGate(int t,int slot) => slot%Sides==t || Sees(t,GateAtX(slot%Sides,slot/Sides),GateAtZ(slot%Sides,slot/Sides),BuildingWide);
    public bool SeesCamp(int t,int i) => Sees(t,camps[i].x,camps[i].z,1);

    // What side t knows. On other maps it is simply the truth. The fall of a castle is heard everywhere.
    public int KnownCastle(int t,int enemy) => AllSeen(t) || t==enemy || hp[enemy]<=0 ? hp[enemy] : knownCastle[t*4+enemy];
    public int KnownRank(int t,int enemy) => AllSeen(t) || t==enemy ? CastleRank(enemy) : knownRank[t*4+enemy];
    public int KnownGate(int t,int slot) => AllSeen(t) || slot%Sides==t || hp[slot%Sides]<=0 ? gateHp[slot] : knownGate[t*12+slot];
    public int KnownCamp(int t,int i) => AllSeen(t) ? camps[i].Owner : knownCamp[t*4+i];
    // Seconds since side t last saw this castle.
    public int UnseenFor(int t,int enemy) => SeesCastle(t,enemy) ? 0 : (int)(elapsed-knownTime[t*4+enemy]);
    // Part of the land visible to a side, from 0 to 1.
    public float SeenShare(int t)
    {
        if(AllSeen(t)) return 1;
        int n=0, all=0;
        for(int j=FogHalf-26;j<FogHalf+26;j++)
            for(int i=FogHalf-26;i<FogHalf+26;i++) { all++; n+=lit[j*FogWidth+i]>>t&1; }
        return n/(float)all;
    }

    void ResetFog()
    {
        if(!Blind) return;
        for(int t=0;t<4;t++)
            for(int e=0;e<4;e++)
            {
                knownCastle[t*4+e]=hp[e];
                knownRank[t*4+e]=0;
                knownTime[t*4+e]=0;
                knownCamp[t*4+e]=-1;
                for(int l=0;l<3;l++) knownGate[t*12+Slot(e,l)]=gateHp[Slot(e,l)];
            }
        Scout();
    }
    void Light(int t,float x,float z,float radius)
    {
        byte bit=(byte)(1<<t);
        int low=Math.Max(0,(int)Math.Floor(z-radius)+FogHalf), high=Math.Min(FogWidth-1,(int)Math.Floor(z+radius)+FogHalf);
        for(int j=low;j<=high;j++)
        {
            float dz=j-FogHalf+.5f-z, wide=radius*radius-dz*dz;
            if(wide<=0) continue;
            wide=(float)Math.Sqrt(wide);
            int left=Math.Max(0,(int)Math.Ceiling(x-wide-.5f)+FogHalf), right=Math.Min(FogWidth-1,(int)Math.Floor(x+wide-.5f)+FogHalf);
            for(int i=left;i<=right;i++) lit[j*FogWidth+i]|=bit;
        }
    }
    void Scout()
    {
        if(!Blind) return;
        FogStamp++;
        Array.Clear(lit,0,lit.Length);
        foreach(var f in units)
            if(f.team<4 && f.hp>0) Light(f.team,f.x,f.z,Math.Max(SightUnit,f.stats.detection+.5f));
        for(int t=0;t<4;t++)
        {
            if(!Alive(t)) continue;
            if(hp[t]>0) Light(t,HomeX(t),HomeZ(t),SightCastle);
            for(int l=0;l<3;l++) if(gateHp[Slot(t,l)]>0) Light(t,GateAtX(t,l),GateAtZ(t,l),SightGate);
        }
        foreach(var c in camps) if(c.Owner>=0) Light(c.Owner,c.x,c.z,SightCamp);
        // The glow of a great weapon shows its target to the side that fired it.
        foreach(var d in dooms) Light(d.team,HomeX(d.target),HomeZ(d.target),SightUnit);
        for(int t=0;t<4;t++)
        {
            if(!Alive(t)) continue;
            for(int e=0;e<4;e++)
            {
                if(SeesCastle(t,e))
                {
                    knownCastle[t*4+e]=hp[e];
                    knownRank[t*4+e]=CastleRank(e);
                    knownTime[t*4+e]=elapsed;
                }
                for(int l=0;l<3;l++) if(SeesGate(t,Slot(e,l))) knownGate[t*12+Slot(e,l)]=gateHp[Slot(e,l)];
                // The former owner knows at once that the camp is lost.
                if(SeesCamp(t,e) || knownCamp[t*4+e]==t) knownCamp[t*4+e]=camps[e].Owner;
            }
        }
    }
}
