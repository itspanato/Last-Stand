using System;
using System.Collections.Generic;

// Parts of the prototype god, in the order of the buttons on the screen.
public enum Part { None=-1, Legs, Arms, Furnace, Head }
// What can destroy a prototype. Every lesson protects the next ones against one of these.
public enum Harm { Blades, Arrows, Magic, Towers }

// One place where a prototype grows. There is one in front of the castle, or one at every barracks with the Three Idols.
public sealed class Workshop
{
    // In the order in which they were built.
    public readonly List<Part> parts=new List<Part>();
    // The part ordered by the player. None leaves the choice to the workshop.
    public Part Choice { get; internal set; }=Part.None;
    // Seconds of work on the next part.
    public float Work { get; internal set; }
    // The previous prototype, still on the field.
    public Fighter Body { get; internal set; }
    public Part Last { get; internal set; }=Part.None;
    public float LastTime { get; internal set; }=-100;
    public int Count => parts.Count;
    public int Of(Part part) { int n=0; foreach(var p in parts) if(p==part) n++; return n; }
}

// Everything the gnomes of one side have built and learned.
public sealed class Forge
{
    public readonly Workshop[] shops={ new Workshop(), new Workshop(), new Workshop(), new Workshop() };
    // Number of lessons in the order of Harm.
    public readonly int[] lessons=new int[4];
    // Stolen Divinity: a tentacle of the Ancient One.
    public bool Relic { get; internal set; }
    public int Launched { get; internal set; }
    public int Lost { get; internal set; }
    // Parts carried by all launched prototypes, and soldiers called to the building site.
    public int Sent { get; internal set; }
    public int Drafted { get; internal set; }
    public Harm LastLesson { get; internal set; }
    public float LessonTime { get; internal set; }=-100;
    // The Day of Creation: the god from the castle walks and nobody guards the throne.
    public Fighter God { get; internal set; }
    internal readonly int[] draft=new int[4];
}

// The Godmakers: gnomes whom no god wanted to hear, so they build their own. The prototype grows in front of the castle,
// takes soldiers from the waves, and every failure teaches the workshop how to make the next one.
public partial class Battle
{
    public const int MakerStats=UndeadStats+9, FanaticStats=MakerStats+5, IdolStats=MakerStats+6;
    public const int PartsLimit=4, PartTime=30;
    // Percent of protection from one lesson and the number of lessons of one kind.
    public const int LessonShare=20, LessonLimit=3;
    // Health and attack of a prototype: the frame, every part, and percent for castle levels and the upgrade.
    public const int IdolHealth=340, PartHealth=255, IdolDamage=24, PartDamage=8, RankShare=12, IdolStep=10, TrinityShare=52;
    public const float LegSpeed=.18f, TrampleReach=1.9f, FireReach=2.8f, HeadReach=6;
    public const int TramplePower=16, FirePower=8, HeadHaste=14, HeadPace=7, ArmSiege=70;
    // Repairs, once a second.
    public const float HelperReach=3.4f, MotherReach=5.5f, MotherLegacy=8;
    public const int HelperRepair=4, HelperLimit=6, MotherRepair=12, MotherGrowth=3;
    public const int ScreenPower=20, ScreenCost=20, ScreenTime=6, ScreenLimit=6;
    public const float ScreenReach=3.2f, PinTime=.9f;
    public const int SteamDamage=38, CrashDamage=34;
    public const float SteamRadius=2.1f, CrashRadius=1.5f;
    // Perks.
    public const int CrawlTime=10, CrawlDamage=70, CrawlPart=25, CrawlSiege=160;
    public const float CrawlRadius=3.4f, FanaticReach=3.8f, CrowdReach=11, MadHaste=1.4f, PullReach=6;
    public const int FanaticShare=75, PullPeriod=5, PullLimit=4, SpoilsRepair=30;
    // The Day of Creation.
    public const int GodTime=40, GodHealth=5200, GodGrowth=8, GodBlows=5, GodSize=2;

    public readonly Forge[] forges=new Forge[4];
    public bool Making(int team) => team>=0 && team<races.Length && races[team]==Race.Makers;
    public int Shops(int t) => Has(t,Perk.Trinity) ? Lanes : 1;

    void ResetMakers()
    {
        for(int t=0;t<4;t++) forges[t]=t<Sides && Making(t) && economies!=null ? new Forge() : null;
    }
    void ForgetIdols()
    {
        foreach(var f in forges)
        {
            if(f==null) continue;
            f.God=null;
            foreach(var w in f.shops) w.Body=null;
        }
    }

    // ── The building site ───────────────────────────────────────────────
    // In front of the castle, between two roads. With the Three Idols: next to every barracks.
    public float IdolX(int t,int shop=0)
    {
        if(!Open) return t==0 ? -11.4f : 11.4f;
        if(Has(t,Perk.Trinity)) return GateAtX(t,shop)+(GateAtZ(t,shop)-HomeZ(t))*.36f;
        return HomeX(t)+5.4f*SiteX(t);
    }
    public float IdolZ(int t,int shop=0)
    {
        if(!Open) return -3.4f;
        if(Has(t,Perk.Trinity)) return GateAtZ(t,shop)-(GateAtX(t,shop)-HomeX(t))*.36f;
        return HomeZ(t)+5.4f*SiteZ(t);
    }
    float SiteX(int t) => Between(t,true);
    float SiteZ(int t) => Between(t,false);
    float Between(int t,bool x)
    {
        // Halfway between the two central roads of the side, so nobody walks through the site.
        int a=Lanes/2-(Lanes>2 && Lanes%2==1 ? 0 : 1), c=a+1;
        float ax=GateAtX(t,a)-HomeX(t), az=GateAtZ(t,a)-HomeZ(t), bx=GateAtX(t,c)-HomeX(t), bz=GateAtZ(t,c)-HomeZ(t);
        float mx=ax+bx, mz=az+bz, n=(float)Math.Sqrt(mx*mx+mz*mz);
        return (x ? mx : mz)/Math.Max(.01f,n);
    }

    // What the workshop builds next when nobody orders anything: always something new, and fire when the enemy is close.
    public Part Suggest(int t,int shop=0)
    {
        var w=forges[t].shops[shop];
        bool danger=Open && Danger(t)>=0;
        var order=Has(t,Perk.Guinea) ? guinea : danger ? besieged : calm;
        foreach(var p in order) if(w.Of(p)==0) return p;
        return Part.Arms;
    }
    static readonly Part[] calm={ Part.Arms,Part.Head,Part.Furnace,Part.Legs }, besieged={ Part.Furnace,Part.Legs,Part.Arms,Part.Head },
        guinea={ Part.Furnace,Part.Arms,Part.Head,Part.Legs };
    public Part NextPart(int t,int shop=0) => forges[t].shops[shop].Choice!=Part.None ? forges[t].shops[shop].Choice : Suggest(t,shop);
    public int PartPeriod(int t,int shop=0) => Has(t,Perk.Guinea) && NextPart(t,shop)==Part.Legs ? PartTime/2 : PartTime;
    public int PartWait(int t,int shop=0) => Math.Max(0,(int)Math.Ceiling(PartPeriod(t,shop)-forges[t].shops[shop].Work-.001f));
    // The Three Idols grow at the barracks, so rubble builds nothing.
    public bool Stalled(int t,int shop) => Has(t,Perk.Trinity) && gateHp[Slot(t,shop)]==0;

    public bool Order(int t,Part part,int shop=0)
    {
        if(economies==null || Ended || t<0 || t>=Sides || forges[t]==null || !Alive(t) || part<Part.Legs || part>Part.Head ||
            shop<0 || shop>=Shops(t) || forges[t].shops[shop].Count>=PartsLimit) return false;
        forges[t].shops[shop].Choice=part;
        return true;
    }

    void AddPart(int t,int shop)
    {
        var w=forges[t].shops[shop];
        if(w.Count>=PartsLimit) return;
        w.Last=NextPart(t,shop);
        w.LastTime=elapsed;
        w.parts.Add(w.Last);
        w.Choice=Part.None;
        w.Work=0;
        impacts.Add(new Impact { x=IdolX(t,shop),z=IdolZ(t,shop),radius=1.8f,team=t,kind=3,wave=true });
    }
    // A gift goes to the smallest unfinished prototype. False when all of them are complete.
    bool Gift(int t)
    {
        int best=-1;
        for(int s=0;s<Shops(t);s++)
        {
            int n=forges[t].shops[s].Count;
            if(n<PartsLimit && !Stalled(t,s) && (best<0 || n<forges[t].shops[best].Count)) best=s;
        }
        if(best<0) return false;
        AddPart(t,best);
        return true;
    }

    // Every n-th soldier of a wave goes to the building site, also when a finished prototype waits at home.
    public int Draft(int t,int l=0)
    {
        if(forges[t]==null) return 0;
        // Three idols take half of the wave at once.
        if(Has(t,Perk.Trinity)) return forges[t].shops[l].Count==0 ? 0 : 2;
        int n=forges[t].shops[0].Count;
        return n==0 ? 0 : n==1 ? 4 : n==2 ? 3 : 2;
    }
    bool Drafted(int t,int l)
    {
        int every=economies==null ? 0 : Draft(t,l);
        if(every==0 || ++forges[t].draft[l]<every) return false;
        forges[t].draft[l]=0;
        forges[t].Drafted++;
        return true;
    }

    // ── The prototype on the field ──────────────────────────────────────
    int IdolShare(int t) => 100+RankShare*CastleRank(t)+IdolStep*economies[t].Tech(Upgrade.Idol);
    // Numbers of a prototype with n parts, also for the preview on the screen.
    public UnitStats IdolProfile(int t,int n)
    {
        int share=IdolShare(t)*(Has(t,Perk.Trinity) ? TrinityShare : 100)/100;
        var s=Troops(t)[IdolStats].Copy();
        int health=s.maxHp*100/IdolHealth, attack=s.damage*100/IdolDamage;
        s.maxHp=Math.Max(1,(IdolHealth+PartHealth*n)*health/100*share/100);
        s.damage=(IdolDamage+PartDamage*n)*attack/100*share/100;
        return s;
    }
    public bool CanLaunch(int t,int line,int shop=0) => economies!=null && !Ended && t>=0 && t<Sides && forges[t]!=null && Alive(t) &&
        line>=0 && line<Lanes && shop>=0 && shop<Shops(t) && forges[t].shops[shop].Count>0 && forges[t].shops[shop].Body==null &&
        (!Has(t,Perk.Trinity) || line==shop);
    public bool Launch(int t,int line,int shop=0)
    {
        if(!CanLaunch(t,line,shop)) return false;
        var forge=forges[t];
        var w=forge.shops[shop];
        var profile=IdolProfile(t,w.Count);
        var f=Titan(t,line,profile,IdolX(t,shop),IdolZ(t,shop));
        foreach(var p in w.parts) f.parts[(int)p]++;
        profile.moveSpeed+=LegSpeed*f.parts[(int)Part.Legs];
        f.lessons=(int[])forge.lessons.Clone();
        f.relic=forge.Relic;
        f.size=(1+.06f*CastleRank(t)+.05f*w.Count)*(Has(t,Perk.Trinity) ? .8f : 1);
        w.Body=f;
        forge.Launched++;
        forge.Sent+=w.Count;
        w.parts.Clear();
        w.Choice=Part.None;
        w.Work=0;
        units.Add(f);
        impacts.Add(new Impact { x=f.x,z=f.z,radius=2.4f,team=t,kind=3,wave=true });
        return true;
    }
    Fighter Titan(int t,int line,UnitStats profile,float x,float z)
    {
        var f=new Fighter { id=++nextId,team=t,race=Race.Makers,kind=2,parts=new int[4],stats=profile,hp=profile.maxHp,
            perk=magic[t].Choice,extra=magic[t].Second,attacker=four ? t : 1-t };
        Equip(f);
        if(Open)
        {
            Deploy(f,line,true);
            f.x=x; f.z=z;
        }
        else f.x=t==0 ? -11.4f : 11.4f;
        return f;
    }

    // Lessons lower the damage of one kind. The last kind that could kill is what the next prototype learns from.
    static int Learned(Fighter v,int damage,Harm harm)
    {
        if(v.parts==null) return damage;
        if(v.incoming<v.hp) v.harm=harm;
        return v.lessons==null || damage<=0 ? damage : Math.Max(1,damage*(100-LessonShare*v.lessons[(int)harm])/100);
    }
    void Teach(int t,Harm harm)
    {
        var forge=forges[t];
        forge.LastLesson=harm;
        forge.LessonTime=elapsed;
        forge.lessons[(int)harm]=Math.Min(LessonLimit,forge.lessons[(int)harm]+1);
    }

    // Before planning, every tick.
    void Craft()
    {
        bool any=false;
        for(int t=0;t<Sides;t++)
        {
            var forge=forges[t];
            if(forge==null || !Alive(t)) continue;
            any=true;
            for(int s=0;s<Shops(t);s++)
            {
                var w=forge.shops[s];
                if(w.Count<PartsLimit && !Stalled(t,s))
                {
                    w.Work+=Dt;
                    if(w.Work>=PartPeriod(t,s)-.0001f) AddPart(t,s);
                }
                // The guinea pig does not wait for orders once it can walk.
                if(Has(t,Perk.Guinea) && w.Of(Part.Legs)>0 && w.Body==null) Launch(t,Has(t,Perk.Trinity) ? s : Crowded(t),s);
                if(w.Body!=null && w.Body.crawl>0 && (w.Body.crawl-=Dt)<=0)
                {
                    w.Body.crawl=-1;
                    w.Body.incoming=w.Body.hp+w.Body.screen;
                }
            }
            if(forge.God!=null && (forge.God.burn-=Dt)<=0)
            {
                var god=forge.God;
                impacts.Add(new Impact { x=god.x,z=god.z,radius=4,team=t,kind=3,wave=true });
                if(selected==god) selected=null;
                units.Remove(god);
                forge.God=null;
            }
        }
        if(any && ticks%30==0) Toil();
    }

    // The line on which most enemies walk or stand.
    int Crowded(int t)
    {
        int best=0, most=-1;
        for(int l=0;l<Lanes;l++)
        {
            int n=0, foe=four ? Destination(t,l) : 1-t;
            foreach(var f in units)
                if(f.team!=t && f.team<4 && f.hp>0 && (four ? f.team==foe && f.dest==t || f.dest==t && f.entry==l : arena==null || f.lane==l)) n++;
            if(four && !Alive(foe)) n-=5;
            if(n>most) { most=n; best=l; }
        }
        return best;
    }
    // The enemy with the most friends around him.
    Fighter Crowd(Fighter u)
    {
        Fighter best=null;
        float most=0;
        foreach(var v in units)
        {
            if(v.team==u.team || v.hp<=0 || v.stats.flying || v.beast || Distance2(v,u.x,u.z)>CrowdReach*CrowdReach) continue;
            float n=1-.05f*(float)Math.Sqrt(Distance2(v,u.x,u.z));
            foreach(var w in units) if(w!=v && w.team!=u.team && w.hp>0 && Distance2(w,v.x,v.z)<=6.25f) n++;
            if(n<=most) continue;
            most=n;
            best=v;
        }
        return best;
    }

    // Once a second: repairs, fire, trampling, the call of the head and the stolen tentacle.
    void Toil()
    {
        foreach(var u in units) if(u.race==Race.Makers) { u.swift=0; u.quick=0; }
        for(int t=0;t<Sides;t++)
        {
            var forge=forges[t];
            if(forge==null || !Alive(t)) continue;
            for(int s=0;s<Shops(t);s++) if(forge.shops[s].Body!=null) Labour(forge.shops[s].Body);
            if(forge.God!=null) Labour(forge.God);
        }
    }
    void Labour(Fighter f)
    {
        int t=f.team, share=IdolShare(t)*(f.god ? 200 : Has(t,Perk.Trinity) ? TrinityShare : 100)/100;
        if(f.crawl!=0 || f.hp<=0) return;
        if(!f.god && f.hp<f.stats.maxHp)
        {
            int repair=0, helpers=0;
            foreach(var u in units)
            {
                if(!u.Helper || u.team!=t || u.hp<=0 || helpers>=HelperLimit || Distance2(u,f.x,f.z)>HelperReach*HelperReach) continue;
                helpers++;
                repair+=HelperRepair*(u.stats.trait==UnitStats.Trait.Repair ? 2 : 1);
            }
            var mother=heroes[t].Body;
            if(mother!=null && mother.hp>0 && Distance2(mother,f.x,f.z)<=MotherReach*MotherReach) repair+=MotherRepair+MotherGrowth*heroes[t].Level;
            if(repair>0)
            {
                f.hp=Math.Min(f.stats.maxHp,f.hp+repair);
                f.healFlash=1;
            }
        }
        int legs=f.parts[(int)Part.Legs], fire=f.parts[(int)Part.Furnace], head=f.parts[(int)Part.Head];
        float size=f.god ? 1.8f : 1;
        bool burned=false;
        foreach(var v in units)
        {
            if(v.hp<=0) continue;
            float d=Distance2(v,f.x,f.z);
            if(v.team==t)
            {
                if(head==0 || v.parts!=null || d>HeadReach*HeadReach) continue;
                v.swift=Math.Max(v.swift,HeadHaste*head);
                v.quick=Math.Max(v.quick,HeadPace*head);
                continue;
            }
            // Heavy soldiers, heroes and monsters do not fit under the foot.
            if(legs>0 && !v.Large && !v.beast && !v.stats.flying && d<=TrampleReach*TrampleReach*size*size)
            {
                Hurt(v,TramplePower*legs*share/100,burstType,t,null);
                v.chilled=true;
            }
            if(fire>0 && d<=FireReach*FireReach*size*size)
            {
                Smite(v,FirePower*fire*share/100,t);
                burned=true;
            }
        }
        if(burned) impacts.Add(new Impact { x=f.x,z=f.z,radius=FireReach*size,team=t,kind=3 });
        if(f.relic && ticks%(30*PullPeriod)==0) Pull(f);
    }
    void Pull(Fighter f)
    {
        int n=0;
        foreach(var v in units)
        {
            if(v.team==f.team || v.hp<=0 || v.beast || v.parts!=null || v.kind==Hero.Kind) continue;
            float d=Distance2(v,f.x,f.z);
            if(d>PullReach*PullReach || d<2.6f) continue;
            float left=1.3f/(float)Math.Sqrt(d);
            v.x=f.x+(v.x-f.x)*left;
            v.z=f.z+(v.z-f.z)*left;
            v.stun=Math.Max(v.stun,.6f);
            if(++n==PullLimit) break;
        }
        if(n>0) impacts.Add(new Impact { x=f.x,z=f.z,radius=PullReach,team=f.team,kind=3,wave=true });
    }

    // The preacher reads the plans aloud and everyone around him gets a screen for a moment.
    void Preach(Fighter u)
    {
        int n=0, power=(ScreenPower+u.bonus)*(u.stats.trait==UnitStats.Trait.Sermon ? 160 : 100)/100;
        foreach(var v in units)
        {
            if(v.team!=u.team || v.hp<=0 || v.screen>0 || Distance2(v,u.x,u.z)>ScreenReach*ScreenReach) continue;
            v.screen=power;
            v.screenLeft=ScreenTime;
            if(++n==ScreenLimit) break;
        }
        if(n==0) return;
        u.mana-=ScreenCost;
        u.attack=1;
    }

    // After planning and before anyone falls: fanatics die for their god, then screens take what is left.
    void Protect()
    {
        for(int t=0;t<Sides;t++)
        {
            var forge=forges[t];
            if(forge==null) continue;
            if(forge.God!=null) { forge.God.daze=0; forge.God.chilled=false; }
            for(int s=0;s<Shops(t);s++)
            {
                var f=forge.shops[s].Body;
                if(f==null) continue;
                f.daze=0;
                if(f.crawl>0) { f.incoming=0; continue; }
                if(f.crawl<0 || f.incoming<=0 || !Has(t,Perk.Fanatics)) continue;
                int left=f.incoming*FanaticShare/100;
                foreach(var u in units)
                {
                    if(left<=0) break;
                    if(!u.Fanatic || u.team!=t || u.incoming>=u.hp || Distance2(u,f.x,f.z)>FanaticReach*FanaticReach) continue;
                    int taken=Math.Min(left,u.hp-u.incoming);
                    u.attacker=f.attacker;
                    u.incoming+=taken;
                    f.incoming-=taken;
                    left-=taken;
                }
            }
        }
        foreach(var u in units)
        {
            if(u.pin>0) { u.pin-=Dt; u.moveX=u.moveZ=u.run=0; }
            if(u.screen<=0) continue;
            int taken=Math.Min(u.screen,u.incoming);
            u.incoming-=taken;
            u.screen-=taken;
            if((u.screenLeft-=Dt)<=0) u.screen=0;
        }
    }

    // Still Twitching: instead of dying the prototype crawls on for a while and nobody can stop it.
    bool Twitches(Fighter f)
    {
        if(f.parts==null || f.god || f.crawl!=0 || !Has(f.team,Perk.Twitch)) return false;
        Teach(f.team,f.harm);
        f.crawl=CrawlTime;
        f.hp=1;
        f.incoming=f.mending=f.venom=f.venomTime=0;
        return true;
    }

    // Called for every fallen soldier, before it leaves the list.
    void Mourn(Fighter u)
    {
        int by=u.attacker;
        if(u.race==Race.Makers && u.parts==null)
        {
            bool more=u.stats.trait==UnitStats.Trait.Steam || u.stats.trait==UnitStats.Trait.Crash;
            if(u.kind==2 && !u.beast) bursts.Add(new Burst { team=u.team,x=u.x,z=u.z,damage=(SteamDamage+2*u.bonus)*(more ? 2 : 1),radius=SteamRadius+(more ? .6f : 0),chill=true });
            if(u.kind==Griffin) bursts.Add(new Burst { team=u.team,x=u.x,z=u.z,damage=(CrashDamage+2*u.bonus)*(more ? 2 : 1),radius=CrashRadius+(more ? .5f : 0) });
        }
        // Divinity can be stolen from the Ancient One, and where he never comes, from the hero of the enemy.
        if(by<Sides && by!=u.team && forges[by]!=null && Has(by,Perk.Stolen) && !forges[by].Relic && (Haunted ? u.beast && u.team==Wild : u.kind==Hero.Kind))
            for(int s=0;s<Shops(by);s++)
            {
                var f=forges[by].shops[s].Body;
                if(f!=null && Distance2(f,u.x,u.z)<=PullReach*PullReach) { forges[by].Relic=f.relic=true; break; }
            }
        if(u.parts==null) return;
        var forge=forges[u.team];
        if(u.god) { forge.God=null; return; }
        for(int s=0;s<forge.shops.Length;s++)
        {
            if(forge.shops[s].Body!=u) continue;
            forge.shops[s].Body=null;
            forge.Lost++;
            if(u.crawl<0) Boom(u);
            else Teach(u.team,u.harm);
            // Mother Rivet picks up what is left and carries it to the workshop.
            var mother=heroes[u.team].Body;
            if(mother!=null && mother.hp>0 && Distance2(mother,u.x,u.z)<=MotherLegacy*MotherLegacy) AddPart(u.team,s<Shops(u.team) ? s : 0);
            break;
        }
    }
    void Boom(Fighter f)
    {
        int n=0;
        foreach(int p in f.parts) n+=p;
        int share=IdolShare(f.team)*(Has(f.team,Perk.Trinity) ? TrinityShare : 100)/100;
        bursts.Add(new Burst { team=f.team,x=f.x,z=f.z,damage=(CrawlDamage+CrawlPart*n)*share/100,radius=CrawlRadius,chill=true });
        for(int slot=0;slot<Sides*Lanes;slot++)
        {
            int t=slot%Sides, l=slot/Sides;
            if(t==f.team || gateHp[slot]<=0) continue;
            float x=Open ? GateAtX(t,l) : t==0 ? -GateX : GateX, z=Open ? GateAtZ(t,l) : GateZ;
            if(Distance2(f,x,z)<=CrawlRadius*CrawlRadius) HitGate(f.team,slot,SiegeDamage(t,CrawlSiege*share/100));
        }
        for(int t=0;t<Sides;t++)
            if(t!=f.team && hp[t]>0 && Distance2(f,HomeX(t),HomeZ(t))<=CrawlRadius*CrawlRadius*1.4f) HitCastle(f.team,t,SiegeDamage(t,CrawlSiege*share/100));
    }
    // Spoils for the Altar: every demolished building becomes a part, or repairs the prototype when nothing is left to add.
    void Plunder(int t)
    {
        if(t<0 || t>=Sides || forges[t]==null || !Alive(t) || !Has(t,Perk.Spoils) || Gift(t)) return;
        var f=forges[t].shops[0].Body;
        if(f!=null && f.crawl==0) f.hp=Math.Min(f.stats.maxHp,f.hp+f.stats.maxHp*SpoilsRepair/100);
    }

    // ── The Spark ───────────────────────────────────────────────────────
    // The lightning finishes the current part, mends the prototype on the field and strikes enemies near the castle.
    public bool SparkUseful(int t)
    {
        for(int s=0;s<Shops(t);s++)
        {
            var w=forges[t].shops[s];
            if(w.Count<PartsLimit && !Stalled(t,s) || w.Body!=null && w.Body.crawl==0 && w.Body.hp<w.Body.stats.maxHp) return true;
        }
        return false;
    }
#if LASTSTAND_SIM
    // Simulations can force the number of parts and one kind of them.
    public static int Patience;
    public static Part OnlyPart=Part.None;
#endif
    // The computer does not waste the lightning on a part that is nearly ready.
    bool SparkWanted(int t)
    {
        for(int s=0;s<Shops(t);s++)
        {
            var w=forges[t].shops[s];
            if(w.Count<PartsLimit && !Stalled(t,s) && w.Work<PartPeriod(t,s)*.3f || w.Body!=null && w.Body.crawl==0 && w.Body.hp*5<w.Body.stats.maxHp*2) return true;
        }
        return false;
    }
    void Ignite(int t)
    {
        for(int s=0;s<Shops(t);s++)
        {
            var w=forges[t].shops[s];
            if(!Stalled(t,s)) AddPart(t,s);
            if(w.Body==null || w.Body.crawl!=0) continue;
            w.Body.hp=Math.Min(w.Body.stats.maxHp,w.Body.hp+w.Body.stats.maxHp/2);
            w.Body.healFlash=1;
        }
    }

    // ── The Day of Creation ─────────────────────────────────────────────
    // Without the god on the throne there is nobody to defend the castle.
    public bool Unguarded(int t) => forges[t]?.God!=null;
    void Create(int t,int target)
    {
        int line=four ? (target-t+3)%4 : arena!=null ? Best(t) : 0;
        var s=Troops(t)[IdolStats].Copy();
        int health=s.maxHp*100/IdolHealth;
        s.label="Bóg z Warsztatu";
        s.maxHp=GodHealth*(100+GodGrowth*Math.Max(0,(int)Age-WeaponStart)/60)/100*health/100;
        s.damage=90;
        s.moveSpeed=2.35f;
        s.attackInterval=2;
        s.range=2.6f;
        s.splash=2.6f;
        var god=Titan(t,line,s,HomeX(t),HomeZ(t));
        god.god=true;
        for(int i=0;i<4;i++) god.parts[i]=1;
        god.burn=GodTime;
        god.size=GodSize;
        if(four) god.dest=target;
        forges[t].God=god;
        units.Add(god);
        impacts.Add(new Impact { x=god.x,z=god.z,radius=7,team=t,kind=3,wave=true });
    }
    // On an arena he takes the road with the weakest barracks.
    int Best(int t)
    {
        int best=0;
        for(int l=1;l<Lanes;l++) if(gateHp[Slot(1-t,l)]<gateHp[Slot(1-t,best)]) best=l;
        return best;
    }
    // Blows of the god count like a great weapon, not like an ordinary siege.
    void Smash(Fighter god,int slot,bool gate)
    {
        int enemy=slot%Sides;
        impacts.Add(new Impact { x=gate ? GateSpotX(slot) : HomeX(enemy),z=gate ? GateSpotZ(slot) : HomeZ(enemy),radius=3.2f,team=god.team,kind=3,wave=true });
        if(gate) { if(gateHp[slot]>0) HitGate(god.team,slot,BarracksMax(enemy)*WeaponBarracks/100); return; }
        struck[enemy]=ticks+30*WeaponLock;
        if(god.blows++<GodBlows) HitCastle(god.team,enemy,CastleMax(enemy)*WeaponPower/100/GodBlows);
    }
    float GateSpotX(int slot) => Open ? GateAtX(slot%Sides,slot/Sides) : slot==0 ? -GateX : GateX;
    float GateSpotZ(int slot) => Open ? GateAtZ(slot%Sides,slot/Sides) : GateZ;
}
