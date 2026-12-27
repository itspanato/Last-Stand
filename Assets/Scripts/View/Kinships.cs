using System.Collections.Generic;
using UnityEngine;

// Obraz sześciu nowszych ras: śluz Roju, rany Sieci, trofea Łowców, tesserakt i urny Bezcielesnych,
// rozbłyski Paladynów i gasnąca mana Księżycowych Elfów.
public sealed partial class Battlefield
{
    GameArt.Model tesseract, crescent, raven;
    readonly GameArt.Model[] wounds=new GameArt.Model[2], relics=new GameArt.Model[3], bolts=new GameArt.Model[Races.Count];
    readonly float[] heading=new float[4];
    static readonly Color32 Slime=new Color32(196,110,190,255), Amber=new Color32(255,190,60,255), Signal=new Color32(90,255,176,255), Dusk=new Color32(178,102,255,255),
        Bone=new Color32(246,234,204,255), Tear=new Color32(255,96,170,255), Soul=new Color32(200,240,255,255), Dawn=new Color32(255,222,104,255), Moon=new Color32(110,204,255,255), Silver=new Color32(226,238,255,255);
    // Barwa uderzeń i smug każdej z nowszych ras.
    static Color32 Mark(Race race) => race switch { Race.Swarm=>Amber, Race.Net=>Signal, Race.Hunters=>Dusk, Race.Bodiless=>Tear, Race.Paladins=>Dawn, _=>Moon };
    static Color32 Fade(Color32 c,float a) { c.a=(byte)Mathf.Clamp(a*c.a,0,255); return c; }

    void LoadKin()
    {
        tesseract=art["Tesserakt"]; crescent=art["Polksiezyc"]; raven=art["Kruk"];
        for(int i=0;i<2;i++) wounds[i]=art["Rany-Siec-"+Folk.Levels[i]];
        for(int i=0;i<3;i++) relics[i]=art["Trofeum-Lowcy-"+Folk.Levels[i]];
        var names=new[]{ "Kwas","Iskra","Kosc","Szept","Slonce","Ksiezyc" };
        for(int i=0;i<names.Length;i++) bolts[(int)Race.Swarm+i]=art["Pocisk-"+names[i]];
    }

    void Kinships(Battle b,Vector3 right,Vector3 up,in Rect view)
    {
        for(int t=0;t<b.Sides;t++)
        {
            if(!b.Alive(t) || !Kin.New(b.races[t])) continue;
            var home=new Vector3(b.HomeX(t),0,b.HomeZ(t));
            int level=CastleLevel(b,t);
            bool near=b.hp[t]>0 && Sees(view,home,8);
            switch(b.races[t])
            {
                case Race.Swarm: Ooze(b,t,home,right,up,view); break;
                case Race.Net: if(near) Wires(b,t,home,level,right,up); break;
                case Race.Hunters: Hunt(b,t,home,near,right,up,view); break;
                case Race.Bodiless: Void(b,t,home,level,near,right,up,view); break;
                case Race.Paladins:
                    if(near) for(int i=0;i<4+2*level;i++)
                    {
                        // Pyłki światła unoszą się nad kopułą także w dzień.
                        float life=Mathf.Repeat(clock*.3f+i*.618f,1), a=i*2.4f, s=.07f*Mathf.Sin(Mathf.PI*life);
                        overlay.Face(home+new Vector3(Mathf.Cos(a)*1.3f,2.2f+1.6f*life,Mathf.Sin(a)*1.3f),right*s,up*s,i%3==0?White:Dawn);
                    }
                    break;
                case Race.Moon:
                    if(!near) break;
                    for(int i=0;i<2+level;i++)
                    {
                        float a=clock*.35f+i*6.283f/(2+level);
                        stage.Draw(crescent,Matrix4x4.TRS(home+new Vector3(Mathf.Cos(a)*2.05f,2.5f+.25f*Mathf.Sin(clock*1.3f+i*2),Mathf.Sin(a)*1.5f),Quaternion.Euler(0,30*Mathf.Sin(clock*.8f+i),12*Mathf.Sin(clock+i)),Vector3.one*(1+.08f*level)),t);
                    }
                    // Ze studni unosi się niebieska energia.
                    for(int i=0;i<6+2*level;i++)
                    {
                        float life=Mathf.Repeat(clock*.4f+i*.618f,1), a=i*2.4f+clock, r=.7f*(1-life), s=.07f*Mathf.Sin(Mathf.PI*life);
                        overlay.Face(home+new Vector3(Mathf.Cos(a)*r,1+2.2f*life,-.35f+Mathf.Sin(a)*r),right*s,up*s*1.3f,i%3==0?White:Moon);
                    }
                    break;
            }
        }
        foreach(var t in b.trophies)
        {
            var at=new Vector3(t.x,0,t.z);
            if(!Sees(view,at,1)) continue;
            // Trofeum znika powoli, a pod koniec miga.
            float left=Battle.TrophyTime-t.age, size=.62f*Mathf.Clamp01(t.age*5);
            if(left<6 && Mathf.Repeat(clock*4,1)<.35f) size*=.6f;
            marks.Ring(t.x,t.z,.42f,.08f,Fade(Sides[t.team],.9f),.03f);
            stage.Draw(relics[Mathf.Clamp(t.worth-1,0,2)],Matrix4x4.TRS(at+Vector3.up*(.06f+.05f*Mathf.Sin(clock*3+t.id)),Quaternion.Euler(0,25*Mathf.Sin(clock*1.2f+t.id),0),Vector3.one*size),t.team);
        }
    }

    // ── Rój ─────────────────────────────────────────────────────────────
    // Jedna plama z trzema językami. Każdy sięga tam, dokąd śluz doszedł na swojej drodze.
    void Ooze(Battle b,int t,Vector3 home,Vector3 right,Vector3 up,in Rect view)
    {
        if(b.hives[t]==null || !Sees(view,home,26)) return;
        const int N=72;
        float Reach(int i)
        {
            float a=i%N*2*Mathf.PI/N, dx=Mathf.Cos(a), dz=Mathf.Sin(a), sum=.12f*7.5f, all=.12f;
            for(int l=0;l<b.Lanes;l++)
            {
                float x=b.Open?b.WayX(t,l):t==0?1:-1, z=b.Open?b.WayZ(t,l):0, w=Mathf.Pow(Mathf.Max(0,(dx*x+dz*z)/Mathf.Max(.01f,Mathf.Sqrt(x*x+z*z))),14);
                sum+=w*b.SlimeReach(t,l); all+=w;
            }
            return sum/all+.3f*Mathf.Sin(a*9+t)+.18f*Mathf.Sin(a*17+clock*.8f);
        }
        void Layer(float inset,Color32 color,float y)
        {
            for(int i=0;i<N;i+=2)
            {
                Vector3 P(int k) { float a=k*2*Mathf.PI/N, r=Mathf.Max(1,Reach(k)-inset); return new Vector3(home.x+Mathf.Cos(a)*r,y,home.z+Mathf.Sin(a)*r); }
                marks.Quad(new Vector3(home.x,y,home.z),P(i+2),P(i+1),P(i),color);
            }
        }
        Layer(0,new Color32(58,20,60,150),.0195f);
        Layer(.45f,new Color32(150,74,150,120),.0205f);
        for(int i=0;i<22;i++)
        {
            // Bąble pękają na powierzchni.
            float time=clock*.5f+i*.618f, life=Mathf.Repeat(time,1);
            int k=(int)(Hash(i,Mathf.Floor(time))*N);
            float a=k*2*Mathf.PI/N, r=(Reach(k)-.6f)*Mathf.Sqrt(Hash(i,2)), s=.13f*Mathf.Sin(Mathf.PI*life);
            overlay.Face(home+new Vector3(Mathf.Cos(a)*r,.08f+.1f*life,Mathf.Sin(a)*r),right*s,up*s,i%4==0?Amber:Slime);
        }
    }

    // ── Sieć ────────────────────────────────────────────────────────────
    void Wires(Battle b,int t,Vector3 home,int level,Vector3 right,Vector3 up)
    {
        float share=b.hp[t]/(float)b.CastleMax(t);
        // Pęknięcia pokazują uszkodzenia, a z najgłębszych sypią się iskry.
        if(share<.6f) stage.Draw(wounds[share<.3f?1:0],Matrix4x4.Translate(home),t);
        if(share<.6f) Sparks(home+Vector3.up*1.2f,1.6f,share<.3f?14:6,right,up);
        int beat=(int)(clock*1.3f);
        if(Mathf.Repeat(clock*1.3f,1)<.12f) Arc(home+up*(2.6f+.3f*level)-right*.8f,home+up*(2.8f+.3f*level)+right*.8f,beat,right,up,Signal);
    }
    // Krótkie wyładowanie między dwoma punktami.
    void Arc(Vector3 a,Vector3 c,int seed,Vector3 right,Vector3 up,Color32 color,float width=1)
    {
        var last=a;
        for(int i=1;i<=6;i++)
        {
            var next=Vector3.Lerp(a,c,i/6f);
            if(i<6) next+=up*((Hash(seed*5+i,3)-.5f)*.7f)+right*((Hash(seed*5+i,7)-.5f)*.4f);
            var half=(next-last)*.5f;
            var side=Vector3.Cross(half,Vector3.Cross(right,up)).normalized;
            overlay.Face((next+last)*.5f,side*(.09f*width),half*1.05f,color);
            overlay.Face((next+last)*.5f,side*(.04f*width),half*1.02f,White);
            last=next;
        }
    }

    // ── Łowcy Głów ──────────────────────────────────────────────────────
    void Hunt(Battle b,int t,Vector3 home,bool near,Vector3 right,Vector3 up,in Rect view)
    {
        var lodge=b.lodges[t];
        if(lodge==null) return;
        if(near)
        {
            // Im więcej trofeów wróciło do domu, tym więcej masek, hełmów i proporców wokół drzewca.
            int count=Mathf.Min(16,lodge.Earned/5);
            for(int i=0;i<count;i++)
            {
                float a=(200-i*13.5f+(i%2==0?0:110))*Mathf.Deg2Rad, r=3.15f+.3f*(i%3);
                var at=home+new Vector3(Mathf.Cos(a)*r,0,Mathf.Sin(a)*r*.92f);
                stage.Draw(relics[i%3],Matrix4x4.TRS(at,Quaternion.Euler(0,18*Mathf.Sin(i*5),6*Mathf.Sin(i*3)),Vector3.one*(1+.12f*(i%2))),t);
                stage.Shadow(at.x,at.z,.22f);
            }
            for(int i=0;i<8;i++)
            {
                // Świetliki o zmierzchu.
                float a=clock*.3f+i*2.4f, r=2.6f+Mathf.Sin(clock*.7f+i*3), s=.05f*(.6f+.4f*Mathf.Sin(clock*5+i*2));
                overlay.Face(home+new Vector3(Mathf.Cos(a)*r,1.2f+.8f*Mathf.Sin(clock*.9f+i),Mathf.Sin(a)*r),right*s,up*s,i%2==0?Dusk:Silver);
            }
        }
        var spirit=lodge.Raven;
        if(spirit!=null && spirit.Alive && Sees(view,new Vector3(spirit.x,0,spirit.z),2))
        {
            var from=Birds[t]; var to=new Vector3(spirit.x,0,spirit.z);
            if((to-from).sqrMagnitude>25 || from==Vector3.zero) from=to;
            Birds[t]=Vector3.Lerp(from,to,1-Mathf.Exp(-14*Time.unscaledDeltaTime));
            if((to-from).sqrMagnitude>.0004f) heading[t]=Mathf.LerpAngle(heading[t],Turn(to-from),1-Mathf.Exp(-8*Time.unscaledDeltaTime));
            var pos=Birds[t]+Vector3.up*(1.9f+.15f*Mathf.Sin(clock*2.5f));
            stage.Draw(raven,Matrix4x4.TRS(pos,Quaternion.Euler(0,heading[t],0),Vector3.one*1.25f),t,raven.walk>0?(int)(Mathf.Repeat(clock*1.6f,1)*raven.walk):0);
            stage.Shadow(pos.x,pos.z,.4f);
            for(int i=0;i<Mathf.Min(6,spirit.load);i++) overlay.Face(pos-up*(.25f+.13f*i),right*.07f,up*.07f,Bone);
        }
        var prey=lodge.Mark;
        if(prey==null || prey.hp<=0) return;
        var spot=new Vector3(prey.x,0,prey.z);
        if(!Sees(view,spot,3)) return;
        // Zwierzyna: fioletowy celownik, który zwęża się z upływem czasu.
        float part=lodge.MarkLeft/Battle.MarkTime, ring=1.25f+.08f*Mathf.Sin(clock*6);
        marks.Ring(spot.x,spot.z,ring+.05f,.26f,Ink,.041f);
        marks.Ring(spot.x,spot.z,ring,.16f,Dusk,.046f,part);
        for(int i=0;i<4;i++)
        {
            float a=clock*1.2f+i*Mathf.PI/2;
            overlay.Face(spot+new Vector3(Mathf.Cos(a)*(ring+.25f),.1f,Mathf.Sin(a)*(ring+.25f)),right*.1f,up*.1f,Bone);
        }
    }
    readonly Vector3[] Birds=new Vector3[4];

    // ── Bezcieleśni ─────────────────────────────────────────────────────
    void Void(Battle b,int t,Vector3 home,int level,bool near,Vector3 right,Vector3 up,in Rect view)
    {
        var rift=b.abysses[t];
        if(rift==null) return;
        if(near)
        {
            // Zewnętrzna klatka obraca się wokół dwóch osi naraz, jakby składała się przez siebie.
            float pulse=1+.05f*Mathf.Sin(clock*2.1f)+(rift.Vision>0?.25f:0);
            stage.Draw(tesseract,Matrix4x4.TRS(home+new Vector3(0,2.35f+.1f*Mathf.Sin(clock*1.1f+t),.1f),Quaternion.Euler(clock*17,clock*29,clock*11),Vector3.one*pulse),t);
            Spirits(home+Vector3.up*2.35f,1.35f,Mathf.Min(18,2+rift.Souls/5),right,up);
            if(rift.Vision>0)
                for(int i=0;i<3;i++)
                {
                    float p=Mathf.Repeat(clock*.6f+i/3f,1);
                    marks.Ring(home.x,home.z,2+11*p,.4f*(1-p)+.05f,Fade(Tear,1-p),.045f);
                }
        }
        for(int l=0;l<b.Lanes;l++)
        {
            var at=new Vector3(b.GateAtX(t,l),0,b.Open?b.GateAtZ(t,l):BarracksCenter.z);
            if(!Sees(view,at,3)) continue;
            if(b.Torn(t,l))
            {
                // Wyrwa: krawędź żarzy się, a powietrze nad nią faluje.
                marks.Ring(at.x,at.z,1.35f+.08f*Mathf.Sin(clock*3+l),.14f,Fade(Tear,.75f),.05f,1,2);
                Spirits(at+Vector3.up*.7f,.8f,5,right,up);
            }
            else if(b.gateHp[b.Slot(t,l)]>0) Spirits(at+Vector3.up*1.3f,.75f,Mathf.Min(12,(rift.urns[l]+2)/3),right,up);
        }
        // Wysysanie: kręgi zbiegają się do Prastarego.
        float since=b.elapsed-rift.DrainTime;
        var old=b.heroes[t].Body;
        if(since<0 || since>1.4f || old==null || !Sees(view,new Vector3(old.x,0,old.z),14)) return;
        for(int i=0;i<3;i++)
        {
            float p=since/1.4f+i*.16f;
            if(p<1) marks.Ring(old.x,old.z,.6f+11*(1-p),.12f+.3f*p,Fade(Tear,.9f*p),.045f);
        }
    }
    void Spirits(Vector3 at,float radius,int count,Vector3 right,Vector3 up)
    {
        for(int i=0;i<count;i++)
        {
            float a=clock*(.9f+.15f*(i%3))*(i%2==0?1:-1)+i*2.4f, r=radius*(.55f+.45f*Mathf.Sin(i*1.7f+clock*.6f)), s=.06f+.02f*Mathf.Sin(clock*4+i);
            overlay.Face(at+right*(Mathf.Cos(a)*r)+up*(Mathf.Sin(a*1.3f+i)*r*.55f),right*s,up*s*1.35f,i%4==3?Tear:i%2==0?White:Soul);
        }
    }

    // ── Pojedynczy żołnierz ─────────────────────────────────────────────
    // Bezcieleśni nabierają ciała: szepty są mniejsze i drgają, zgroza jest większa od zwykłego wojska.
    float Body(Battle b,Fighter f)
    {
        if(f.rooted && f.team<b.Sides) return Grown(b,f);
        if(f.keeper || f.cores==null && f.race!=Race.Bodiless) return 1;
        if(f.cores!=null)
        {
            int n=0;
            foreach(int c in f.cores) n+=c;
            return 1+.07f*Mathf.Max(0,n-2);
        }
        if(f.kind==Hero.Kind || f.form==7 || f.team>=b.Sides || b.abysses[f.team]==null) return 1;
        int step=f.faint?0:b.Manifest(f.team);
        return new[]{ .8f,.92f,1.04f,1.18f }[step]*(1+(step==0?.05f:step==1?.025f:0)*Mathf.Sin(clock*17+f.id*2.1f));
    }
    // Prastary rośnie z poziomem bohatera: od dwóch do ponad trzech rozmiarów zwykłego bohatera.
    float Grown(Battle b,Fighter f) => 1.9f+1.3f*b.Might(f.team);
    // Ujemna liczba gasi świecenie elfa. Oczy, runy i broń ciemnieją płynnie, a nie skokiem.
    float Shine(Fighter f,View v,float frame)
    {
        if(f.race!=Race.Moon) return 0;
        float want=f.moonMax==0?1:f.Glow;
        v.glow=v.glow<0?want:Mathf.MoveTowards(v.glow,want,frame*.9f);
        return -Mathf.Clamp01(1-v.glow)*.96f-.0001f;
    }
    void Tokens(Battle b,Fighter f,View v,Vector3 pos,float height,float zoom,bool selected,Vector3 right,Vector3 up)
    {
        if(f.glare>0)
        {
            // Rozbłysk na broni przechodzi na napierśnik i tam gaśnie.
            float p=1-f.glare;
            var front=Quaternion.Euler(0,v.yaw,0)*Vector3.back;
            var at=pos+up*(height*Mathf.Lerp(.62f,.45f,p))+front*Mathf.Lerp(.75f,.12f,p);
            float s=.42f*Mathf.Sin(Mathf.PI*Mathf.Clamp01(.25f+.75f*f.glare));
            overlay.Face(at,right*s,up*s*.16f,Dawn); overlay.Face(at,right*s*.16f,up*s,Dawn);
            overlay.Face(at,(right+up)*s*.42f,(up-right)*s*.1f,White); overlay.Face(at,(right-up)*s*.42f,(up+right)*s*.1f,White);
            marks.Disc(pos.x,pos.z,.8f,Fade(Dawn,.45f*f.glare),.029f);
        }
        if(f.moonMax>0)
        {
            if(f.Glow>.05f && (f.kind==0 || f.kind==2)) marks.Ring(pos.x,pos.z,.5f,.05f,Fade(Moon,.75f*v.glow),.031f);
            if(selected || f.hp<f.stats.maxHp || f.moon<f.moonMax)
                overlay.Bar(pos+up*(height-.17f*zoom),right*(f.kind==2 || f.stats.flying?.46f:.36f)*zoom,up*.04f*zoom,f.moon/(float)Mathf.Max(1,f.moonMax),Moon);
        }
        if(f.dull>0) marks.Disc(pos.x,pos.z,.55f,new Color32(30,44,110,140),.029f);
        if(f.marked>=0 && f.marked<4)
        {
            float bob=.08f*Mathf.Sin(clock*6);
            overlay.Face(pos+up*(height+.45f+bob),(right+up)*.13f,(up-right)*.13f,Ink);
            overlay.Face(pos+up*(height+.45f+bob),(right+up)*.09f,(up-right)*.09f,Dusk);
        }
        if(f.race==Race.Hunters && f.load>0) for(int i=0;i<Mathf.Min(3,1+f.load/3);i++) overlay.Face(pos+up*(.75f+.16f*i)-right*.34f,right*.06f,up*.075f,Bone);
        if(f.keeper) marks.Ring(pos.x,pos.z,1.15f,.12f,Dusk,.03f,1,3);
        if(f.fused>0) for(int i=0;i<f.fused;i++) overlay.Face(pos+up*(height*.55f)+right*(.18f*(i*2-1)),right*.05f,up*.05f,Mathf.Repeat(clock*2+i*.5f,1)<.5f?White:Signal);
        if(f.thrall)
        {
            // Nici, na których wisi porwany żołnierz.
            marks.Ring(pos.x,pos.z,.56f,.09f,Tear,.034f,1,2);
            var hand=f.master!=null && f.master.hp>0?new Vector3(f.master.x,1.5f,f.master.z):pos+up*(height+1.1f);
            for(int s=-1;s<=1;s+=2)
                for(int i=1;i<8;i++) overlay.Face(Vector3.Lerp(pos+up*(height*.7f)+right*(.22f*s),hand,i/8f),right*.028f,up*.07f,i%2==0?Tear:Soul);
        }
        if(f.race==Race.Bodiless && f.team<b.Sides && b.abysses[f.team]!=null && f.kind!=Hero.Kind && (f.faint || b.Manifest(f.team)<2))
            // Szepty i cienie rozwiewają się na brzegach.
            for(int i=0;i<(f.faint || b.Manifest(f.team)==0?4:2);i++)
            {
                float life=Mathf.Repeat(clock*.8f+i*.27f+f.id*.37f,1), s=.075f*(1-life);
                overlay.Face(pos+up*(.3f+height*.7f*life)+right*(.34f*Mathf.Sin(i*2.3f+clock*2+f.id)),right*s,up*s*1.5f,i%2==0?Soul:Tear);
            }
    }

    // ── Zaklęcia i superbronie ──────────────────────────────────────────
    void Ward(Battle b,Storm s,Vector3 at,float reach,float gone,float fade,Vector3 right,Vector3 up)
    {
        var tint=Mark(s.race);
        float p=Mathf.Clamp01(gone/s.span);
        marks.Disc(s.x,s.z,reach,Fade(tint,.2f*fade),.022f);
        marks.Ring(s.x,s.z,reach,.18f,Fade(tint,.85f*fade),.035f,1,3);
        switch(s.race)
        {
            case Race.Swarm:
                // Kwaśny deszcz: ciężkie krople i kałuże tam, gdzie spadną.
                for(int i=0;i<54;i++)
                {
                    float t=clock*1.5f+i*.618f, q=Mathf.Repeat(t,1), a=6.283f*Hash(i,(int)t), r=reach*Mathf.Sqrt(Hash(i+91,(int)t));
                    var hit=at+new Vector3(Mathf.Cos(a)*r,0,Mathf.Sin(a)*r);
                    if(q<.6f) overlay.Face(hit+Vector3.up*(7*(1-q/.6f)),right*.05f,up*.28f*fade,i%3==0?White:Amber);
                    else marks.Disc(hit.x,hit.z,.75f*(q-.6f)/.4f,Fade(new Color32(206,220,60,255),(1-q)*2*fade),.03f);
                }
                break;
            case Race.Net:
                // Impuls: trzy fale i łuki prądu od rdzenia do ziemi.
                for(int i=0;i<3;i++)
                {
                    float q=Mathf.Repeat(gone*1.1f-i*.33f,1);
                    if(gone*1.1f>i*.33f) marks.Ring(s.x,s.z,reach*q,.5f*(1-q)+.08f,Fade(Signal,(1-q)*fade),.05f);
                }
                int beat=(int)(gone*12);
                for(int i=0;i<7 && fade>.2f;i++)
                {
                    float a=i*.9f+beat*1.7f, r=reach*(.4f+.55f*Hash(i,beat));
                    Arc(at+up*2.8f,at+new Vector3(Mathf.Cos(a)*r,.1f,Mathf.Sin(a)*r),beat*9+i,right,up,Signal,1.5f);
                }
                break;
            case Race.Hunters:
                // Kolce i korzenie wyrastają z ziemi w trzech kręgach.
                for(int ring=0;ring<3;ring++)
                    for(int i=0;i<7+5*ring;i++)
                    {
                        float a=i*6.283f/(7+5*ring)+ring*.7f, r=reach*(.4f+.27f*ring), h=Mathf.Clamp01(gone*2.5f-ring*.5f)*fade;
                        if(h<=0) continue;
                        var root=at+new Vector3(Mathf.Cos(a)*r,0,Mathf.Sin(a)*r);
                        stage.Draw(bolts[(int)Race.Hunters],Matrix4x4.TRS(root+Vector3.up*(.9f*h-.5f),Quaternion.Euler(90+14*Mathf.Sin(i*3),a*57,0),new Vector3(4.5f,4.5f,3.6f)),s.team);
                        marks.Disc(root.x,root.z,.5f*h,new Color32(44,28,58,200),.031f);
                    }
                Spirits(at+Vector3.up,reach*.8f,12,right,up);
                break;
            case Race.Bodiless:
                // Szept: oczy otwierają się wokół tesseraktu, a kręgi zwężają się do środka.
                for(int i=0;i<3;i++) { float q=Mathf.Repeat(clock*.5f+i/3f,1); marks.Ring(s.x,s.z,reach*(1-q),.1f+.25f*q,Fade(Tear,q*fade),.045f); }
                for(int i=0;i<16;i++)
                {
                    float a=i*2.4f+clock*.12f, r=reach*Mathf.Sqrt((i+.5f)/16), open=Mathf.Clamp01(Mathf.Sin(clock*2+i*1.9f)*2+1)*fade;
                    var eye=at+new Vector3(Mathf.Cos(a)*r,1.1f+.3f*Mathf.Sin(clock*1.5f+i),Mathf.Sin(a)*r);
                    overlay.Face(eye,right*.36f,up*.2f*open,Ink); overlay.Face(eye,right*.28f,up*.14f*open,Ember); overlay.Face(eye,right*.05f,up*.14f*open,Ink);
                }
                break;
            case Race.Paladins:
                // Jutrznia: słupy porannego światła.
                marks.Disc(s.x,s.z,reach*Mathf.Sqrt(p),Fade(Dawn,.28f*fade),.0225f);
                for(int i=0;i<14;i++)
                {
                    float a=i*2.4f+clock*.25f, r=reach*Mathf.Sqrt((i+.5f)/14), w=.22f+.1f*Mathf.Sin(clock*3+i);
                    var foot=at+new Vector3(Mathf.Cos(a)*r,0,Mathf.Sin(a)*r);
                    overlay.Face(foot+up*2.4f,right*w,up*2.4f,Fade(Dawn,.35f*fade)); overlay.Face(foot+up*2.4f,right*w*.4f,up*2.4f,Fade(White,.5f*fade));
                    marks.Disc(foot.x,foot.z,.7f,Fade(Dawn,.5f*fade),.031f);
                }
                break;
            default:
                // Pełnia: tarcza księżyca nad wieżą i srebrny pył.
                Moonrise(at+up*6.4f,1.5f*Mathf.SmoothStep(0,1,gone*2)*Mathf.Max(.2f,fade),right,up,false);
                for(int i=0;i<44;i++)
                {
                    float q=Mathf.Repeat(clock*.55f+i*.618f,1), a=i*2.4f+clock*.2f, r=reach*Mathf.Sqrt(Hash(i,5)), w=.09f*Mathf.Sin(Mathf.PI*q);
                    overlay.Face(at+new Vector3(Mathf.Cos(a)*r,4.2f*(1-q),Mathf.Sin(a)*r),right*w*.7f,up*w*1.7f,i%3==0?White:i%3==1?Moon:Silver);
                }
                break;
        }
    }
    // Tarcza z kilku pasów. Podczas zaćmienia zostaje z niej tylko świecący brzeg.
    void Moonrise(Vector3 at,float r,Vector3 right,Vector3 up,bool dark)
    {
        const int N=18;
        void Plate(float size,Color32 color)
        {
            for(int i=0;i<N;i++)
            {
                float a=(i+.5f)/N*Mathf.PI, h=Mathf.PI/N*.5f*Mathf.Sin(a)*size+.01f;
                overlay.Face(at+up*(Mathf.Cos(a)*size),right*(Mathf.Sin(a)*size),up*h,color);
            }
        }
        Plate(r*1.22f,Fade(Moon,.45f)); Plate(r*1.07f,Moon); Plate(r,dark?new Color32(22,28,66,255):Silver);
        if(dark) return;
        overlay.Face(at+right*(r*.3f)+up*(r*.3f),right*(r*.18f),up*(r*.14f),new Color32(188,204,232,255));
        overlay.Face(at-right*(r*.35f)-up*(r*.1f),right*(r*.14f),up*(r*.12f),new Color32(188,204,232,255));
    }
    // Zwraca false, gdy pocisk ma zwyczajnie spaść z nieba.
    bool Descend(Battle b,Doom d,Vector3 at,float left,Vector3 right,Vector3 up)
    {
        var race=b.races[d.team];
        var home=new Vector3(b.HomeX(d.team),0,b.HomeZ(d.team));
        if(race==Race.Hunters)
        {
            // Widmowy orszak pędzi od drzewca aż pod wrogi zamek.
            var way=at-home; float length=way.magnitude; way/=length;
            var side=new Vector3(-way.z,0,way.x);
            var rider=troops[Fighter.NewModels+Kin.Offset(Race.Hunters)+7];
            for(int i=0;i<9;i++)
            {
                float along=length*(1-left)-1.7f*(i/2+(i%2)*.5f);
                if(along<0) continue;
                var pos=home+way*along+side*((i%2==0?1:-1)*(.7f+.55f*(i/2%3)))+Vector3.up*(.25f+.2f*Mathf.Abs(Mathf.Sin(clock*11+i)));
                stage.Draw(rider,Matrix4x4.TRS(pos,Quaternion.Euler(0,Turn(way),0),Vector3.one*1.15f),d.team,(int)(Mathf.Repeat(clock*2.6f+i*.2f,1)*rider.walk),.35f);
                for(int k=1;k<5;k++) overlay.Face(pos-way*(.5f*k)+up*.5f,right*(.16f-.03f*k),up*(.16f-.03f*k),Fade(k%2==0?Silver:Dusk,1-.2f*k));
            }
            return true;
        }
        if(race==Race.Paladins)
        {
            // Zwierciadło wisi nad zamkiem, a snop światła zwęża się, aż wypali cel.
            var mirror=at+up*9.5f;
            stage.Draw(weapons[(int)race],Matrix4x4.TRS(mirror,Quaternion.Euler(24,0,0),Vector3.one*2.2f),d.team);
            float w=Mathf.Lerp(.35f,2.4f,left);
            overlay.Face(at+up*4.2f,right*w,up*4.2f,new Color32(255,226,120,(byte)(70+120*(1-left)))); overlay.Face(at+up*4.2f,right*w*.4f,up*4.2f,new Color32(255,252,226,(byte)(90+150*(1-left))));
            marks.Disc(at.x,at.z,w*1.5f,new Color32(255,240,170,220),.04f);
            return true;
        }
        if(race==Race.Moon)
        {
            // Zaćmienie: ciemna tarcza nasuwa się nad zamek, a ziemia pod nią gaśnie.
            marks.Disc(at.x,at.z,Battle.WeaponRadius,new Color32(16,22,58,(byte)(190*(1-left))),.0385f);
            Moonrise(at+up*(6.5f+5*left),2.3f*(1-.6f*left),right,up,true);
            return true;
        }
        return false;
    }
}
