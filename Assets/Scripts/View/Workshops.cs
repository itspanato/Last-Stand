using System.Collections.Generic;
using UnityEngine;

// Bogoroby na mapie: prototyp złożony z części, plac budowy, pusty tron, iskra i łańcuchy fanatyków.
public sealed partial class Battlefield
{
    GameArt.Model wagon, legs, arms, stove, mask, head, throne, site, yard, rivet, plan, bomb;
    static readonly Color32 Brass=new Color32(255,196,84,255), Bolt=new Color32(255,246,190,255), Azure=new Color32(140,220,255,255), Iron=new Color32(120,112,112,255);
    // O ile nogi podnoszą resztę boga. Ta sama liczba jest w Art/Blender/Bogoroby/jednostki.py.
    const float Lift=.56f;

    void LoadMakers()
    {
        wagon=art["Prototyp-Woz"]; legs=art["Prototyp-Nogi"]; arms=art["Prototyp-Rece"]; stove=art["Prototyp-Piec"]; mask=art["Prototyp-Glowa"];
        head=art["Glowa-Bogoroby"]; throne=art["Tron-Bogoroby"]; site=art["Plac-Bogoroby"]; yard=Homelands.Standing(art["Ziemia-Bogoroby"]);
        rivet=art["Pocisk-Nit"]; plan=art["Pocisk-Plan"]; bomb=art["Pocisk-Bomba"];
    }

    // Wysokość boga z podanych części, bez skali.
    static float IdolHeight(int[] parts) => 2.15f+(parts[0]>0?Lift:0)+(parts[3]>0?.75f+.62f*(parts[3]-1):0);
    // Powtórzone części: druga para rąk wyżej, drugi piec na plecach, druga głowa na pierwszej.
    void Idol(Matrix4x4 at,int[] parts,int team,int pose,float flash)
    {
        void Draw(GameArt.Model m,Matrix4x4 local) => stage.Draw(m,at*local,team,Mathf.Clamp(pose,0,Mathf.Max(0,m.frames-1)),flash);
        int feet=parts[0];
        float lift=feet>0?Lift:0;
        if(feet==0) Draw(wagon,Matrix4x4.identity);
        for(int i=0;i<feet;i++) Draw(legs,Matrix4x4.TRS(new Vector3(0,0,.34f*i),Quaternion.identity,new Vector3(1+.3f*i,1,1)));
        Draw(troops[Fighter.MakerModels+7],Matrix4x4.Translate(new Vector3(0,lift,0)));
        for(int i=0;i<parts[1];i++) Draw(arms,Matrix4x4.TRS(new Vector3(0,lift+.3f*i,.16f*i),Quaternion.identity,new Vector3(1+.1f*i,1,1)));
        for(int i=0;i<parts[2];i++) Draw(stove,Matrix4x4.TRS(new Vector3(0,lift,0),Quaternion.Euler(0,i==0?0:i==1?180:i==2?90:-90,0),Vector3.one*(1-.02f*i)));
        for(int i=0;i<parts[3];i++)
        {
            float s=1-.12f*i;
            Draw(mask,Matrix4x4.TRS(new Vector3(0,lift+.62f*i+2.38f*(1-s),0),Quaternion.identity,Vector3.one*s));
        }
    }

    void Workshops(Battle b,Vector3 right,Vector3 up,in Rect view)
    {
        for(int t=0;t<b.Sides;t++)
        {
            var forge=b.forges[t];
            if(forge==null || !b.Alive(t)) continue;
            float x=b.HomeX(t), z=b.HomeZ(t);
            var home=new Vector3(x,0,z);
            if(Sees(view,home,11))
            {
                stage.Draw(yard,Matrix4x4.TRS(home,Quaternion.Euler(0,t*90,0),Vector3.one),t);
                Throne(b,t,home,right,up);
            }
            for(int s=0;s<b.Shops(t);s++) Site(b,t,s,right,up,view);
        }
    }
    // Zamek IV odwraca głowę za wrogami, piec w piersi żarzy się od poziomu II, a przed Dniem Stworzenia tron się trzęsie.
    void Throne(Battle b,int t,Vector3 home,Vector3 right,Vector3 up)
    {
        int level=CastleLevel(b,t);
        bool empty=b.Unguarded(t);
        bool rising=false;
        foreach(var d in b.dooms) if(d.team==t) rising=true;
        if(rising)
        {
            float pulse=Mathf.Repeat(clock*1.4f,1);
            marks.Ring(home.x,home.z,1.5f+4.5f*pulse,.35f*(1-pulse)+.06f,new Color32(255,196,84,(byte)(230*(1-pulse))),.05f);
            Sparks(home,3.4f,16,right,up);
            if(Mathf.Repeat(clock*1.7f,1)<.18f) Lightning(home+new Vector3(.4f,4.2f,0),9,(int)(clock*1.7f),right,up);
        }
        if(empty) { Sparks(home+Vector3.up,1.2f,6,right,up); return; }
        if(level>=1) Fire(home+new Vector3(0,2.0f,-.3f),.16f,4+level,.6f,right,up);
        if(level<3) return;
        Fighter near=null;
        float best=15*15;
        foreach(var f in b.units)
        {
            if(f.team==t || f.hp<=0) continue;
            float d=(f.x-home.x)*(f.x-home.x)+(f.z-home.z)*(f.z-home.z);
            if(d<best) { best=d; near=f; }
        }
        // Bez wrogów rozgląda się powoli.
        float want=near!=null?Turn(new Vector3(near.x-home.x,0,near.z-home.z)):32*Mathf.Sin(clock*.5f+t);
        gaze[t]=Mathf.LerpAngle(gaze[t],want,1-Mathf.Exp(-3*Time.unscaledDeltaTime));
        stage.Draw(head,Matrix4x4.TRS(home+new Vector3(0,3.1f,.42f),Quaternion.Euler(0,gaze[t],0),Vector3.one),t);
    }
    readonly float[] gaze=new float[4];
    readonly int[] built=new int[4];

    // Prototyp rośnie na placu, a gnomy z poboru stukają obok młotkami.
    void Site(Battle b,int t,int shop,Vector3 right,Vector3 up,in Rect view)
    {
        var w=b.forges[t].shops[shop];
        var at=new Vector3(b.IdolX(t,shop),0,b.IdolZ(t,shop));
        if(!Sees(view,at,4)) return;
        bool small=b.Shops(t)>1, stalled=b.Stalled(t,shop), full=w.Count>=Battle.PartsLimit;
        float size=Size*(small?.8f:1)*(1+.06f*CastleLevel(b,t)+.05f*w.Count);
        stage.Draw(site,Matrix4x4.TRS(at,Quaternion.identity,Vector3.one*(small?.85f:1.05f)),t);
        stage.Shadow(at.x,at.z,1.1f*size);
        for(int i=0;i<4;i++) built[i]=0;
        foreach(var p in w.parts) built[(int)p]++;
        // Świeżo przykręcona część podskakuje razem z całością.
        float since=b.elapsed-w.LastTime, hop=since>=0 && since<.5f?.16f*Mathf.Sin(since*2*Mathf.PI)*(1-since*2):0;
        if(w.Count>0) Idol(Matrix4x4.TRS(at+Vector3.up*.09f,Quaternion.Euler(0,14*Mathf.Sin(clock*.6f+t),0),new Vector3(size*(1-hop),size*(1+hop),size*(1-hop))),built,t,(int)Guard,since>=0?Mathf.Clamp01(.7f-since):0);
        if(w.Count>0 && built[(int)Part.Furnace]>0) Fire(at+new Vector3(0,(1.15f+(built[0]>0?Lift:0))*size,-.55f*size),.12f,3,.5f,right,up);
        if(stalled) return;
        var team=Sides[t];
        if(!full)
        {
            float done=Mathf.Clamp01(w.Work/b.PartPeriod(t,shop));
            marks.Ring(at.x,at.z,1.62f*(small?.85f:1),.16f,Ink,.034f);
            marks.Ring(at.x,at.z,1.6f*(small?.85f:1),.1f,Brass,.038f,done);
            var worker=troops[Fighter.MakerModels];
            int crew=small?1:1+Mathf.Min(2,w.Count);
            for(int i=0;i<crew;i++)
            {
                float a=(-125+i*250f/Mathf.Max(1,crew-1)*(crew>1?1:0))*Mathf.Deg2Rad, r=1.45f*(small?.85f:1);
                var spot=at+new Vector3(Mathf.Sin(a)*r,0,-Mathf.Cos(a)*r*.9f+.1f);
                int beat=(int)Mathf.Repeat(clock*30+i*13,50);
                stage.Draw(worker,Matrix4x4.TRS(spot,Quaternion.Euler(0,Turn(at-spot),0),Vector3.one*Size*.95f),t,beat<24?(int)Guard:Mathf.Min(beat,worker.frames-1));
                stage.Shadow(spot.x,spot.z,.34f);
            }
        }
        // Gotowy do drogi: złoty krąg zaprasza do dotknięcia.
        if(t!=0 || w.Count==0 || w.Body!=null) return;
        float wave=Mathf.Repeat(clock*.7f,1);
        marks.Ring(at.x,at.z,1.7f+.9f*wave,.14f*(1-wave)+.03f,new Color32(255,205,72,(byte)(220*(1-wave))),.036f);
        if(full) marks.Ring(at.x,at.z,1.62f*(small?.85f:1),.18f,Gold,.038f);
        overlay.Face(at+up*(IdolHeight(built)*size+.55f+.12f*Mathf.Sin(clock*4)),right*.16f,up*.16f,team);
        overlay.Face(at+up*(IdolHeight(built)*size+.55f+.12f*Mathf.Sin(clock*4)),right*.1f,up*.1f,Gold);
    }

    // Prototyp albo bóg w polu.
    void Marching(Battle b,Fighter f,Vector3 pos,float yaw,int pose,float flash,Vector3 right,Vector3 up)
    {
        float size=Size*f.size;
        bool crawls=f.crawl>0;
        var tilt=Quaternion.identity;
        var at=pos;
        if(crawls)
        {
            // Leży na brzuchu, szarpie się i mruga coraz szybciej.
            float left=f.crawl/Battle.CrawlTime;
            tilt=Quaternion.Euler(-64+5*Mathf.Sin(clock*9),0,7*Mathf.Sin(clock*7));
            at+=new Vector3(0,.45f*size,0)-Quaternion.Euler(0,yaw,0)*Vector3.back*.9f*size;
            flash=Mathf.Max(flash,.6f*(.5f+.5f*Mathf.Sin(clock*(8+22*(1-left)))));
            marks.Ring(pos.x,pos.z,Battle.CrawlRadius,.3f,Ink,.034f);
            marks.Ring(pos.x,pos.z,Battle.CrawlRadius-.05f,.2f,new Color32(255,70,40,255),.038f,left);
            Sparks(pos,1.4f,8,right,up);
        }
        Idol(Matrix4x4.TRS(at,Quaternion.Euler(0,yaw,0)*tilt,Vector3.one*size),f.parts,f.team,crawls?(int)Mathf.Repeat(clock*24,24):pose,flash);
        stage.Shadow(pos.x,pos.z,1.05f*size);
        marks.Ring(pos.x,pos.z,1.25f*size,.14f,Sides[f.team],.03f);
        if(crawls) return;
        if(f.parts[(int)Part.Head]>0)
        {
            marks.Ring(pos.x,pos.z,Battle.HeadReach,.1f,new Color32(255,214,84,130),.028f,1,3);
            float ring=Mathf.Repeat(clock*.8f,1);
            marks.Ring(pos.x,pos.z,Battle.HeadReach*ring,.08f,new Color32(255,214,84,(byte)(110*(1-ring))),.027f);
        }
        if(f.parts[(int)Part.Furnace]>0)
        {
            var front=Quaternion.Euler(0,yaw,0)*Vector3.back;
            Fire(pos+front*.6f*size+Vector3.up*(1.15f+(f.parts[0]>0?Lift:0))*size,.2f,3+2*f.parts[(int)Part.Furnace],.9f*f.size,right,up);
            Sparks(pos,Battle.FireReach*(f.god?1.8f:1),6+4*f.parts[(int)Part.Furnace],right,up);
        }
        if(f.parts[(int)Part.Legs]>0) marks.Disc(pos.x,pos.z,Battle.TrampleReach*(f.god?1.8f:1),new Color32(120,84,48,46),.02f);
        // Skradziona macka: fioletowe wici krążą wokół prototypu.
        if(f.relic)
            for(int i=0;i<10;i++)
            {
                float a=clock*2.2f+i*.42f, r=1.1f*size+.08f*i;
                overlay.Face(pos+new Vector3(Mathf.Cos(a)*r,.5f+.14f*i,Mathf.Sin(a)*r),right*(.13f-.008f*i),up*(.13f-.008f*i),i%2==0?Violet:White);
            }
        if(!f.god) return;
        for(int i=0;i<12;i++)
        {
            float a=clock*.8f+i*Mathf.PI/6;
            overlay.Face(pos+up*(IdolHeight(f.parts)*size+.3f)+right*(Mathf.Cos(a)*1.5f)+up*(Mathf.Sin(a)*.5f),right*.1f,up*.1f,i%2==0?Brass:White);
        }
        // Ile bóg jeszcze zostanie w polu.
        marks.Ring(pos.x,pos.z,1.5f*size,.26f,Ink,.034f);
        marks.Ring(pos.x,pos.z,1.48f*size,.18f,Brass,.038f,f.burn/Battle.GodTime);
    }

    // Tarcza z planów, przybicie nitem i łańcuch fanatyka.
    void Trinkets(Battle b,Fighter f,Vector3 pos,Vector3 right,Vector3 up)
    {
        if(f.screen>0)
        {
            marks.Ring(pos.x,pos.z,.62f,.09f,Azure,.034f);
            for(int i=0;i<3;i++)
            {
                float a=clock*2.4f+i*2.094f+f.id;
                overlay.Face(pos+up*.75f+right*(Mathf.Cos(a)*.55f)+up*(Mathf.Sin(a)*.2f),right*.12f,up*.16f,i==0?White:Azure);
            }
        }
        if(f.pin>0)
        {
            marks.Ring(pos.x,pos.z,.46f,.13f,Iron,.036f);
            for(int i=0;i<4;i++) overlay.Face(pos+new Vector3(Mathf.Cos(i*1.571f+.6f)*.4f,.12f,Mathf.Sin(i*1.571f+.6f)*.4f),right*.07f,up*.09f,Brass);
        }
        if(!f.Fanatic || b.forges[f.team]==null) return;
        foreach(var w in b.forges[f.team].shops)
        {
            if(w.Body==null || w.Body.hp<=0) continue;
            var other=new Vector3(w.Body.x,0,w.Body.z);
            if((other-pos).sqrMagnitude>Battle.FanaticReach*Battle.FanaticReach) continue;
            for(int i=1;i<11;i++)
            {
                float p=i/11f, sag=.55f*4*p*(1-p);
                overlay.Face(Vector3.Lerp(pos+Vector3.up*.7f,other+Vector3.up*1.3f,p)-Vector3.up*sag,right*(i%2==0?.07f:.045f),up*(i%2==0?.045f:.07f),i%2==0?Iron:Brass);
            }
            return;
        }
    }

    // Łamana z kilku odcinków, od nieba do punktu. Ten sam numer daje ten sam kształt.
    void Lightning(Vector3 to,float height,int seed,Vector3 right,Vector3 up,float width=1)
    {
        var last=to;
        for(int i=1;i<=7;i++)
        {
            var next=to+up*(height*i/7)+right*((Hash(seed*7+i,3)-.5f)*1.5f);
            var half=(next-last)*.5f;
            var side=Vector3.Cross(half,Vector3.Cross(right,up)).normalized;
            overlay.Face((next+last)*.5f,side*(.17f*width),half*1.06f,Brass);
            overlay.Face((next+last)*.5f,side*(.08f*width),half*1.03f,Bolt);
            last=next;
        }
    }
    // Iskra: jeden wielki piorun w tron i w budowany prototyp, a mniejsze biją dokoła zamku.
    void Spark(Battle b,Storm s,Vector3 at,float reach,float gone,float fade,Vector3 right,Vector3 up)
    {
        byte hard=(byte)(230*fade);
        float p=Mathf.Clamp01(gone/s.span);
        marks.Disc(s.x,s.z,reach,new Color32(255,240,170,(byte)(110*(1-p))),.022f);
        marks.Ring(s.x,s.z,reach*Mathf.Sqrt(p),.5f*(1-p)+.08f,new Color32(255,214,110,hard),.05f);
        int beat=(int)(gone*14);
        if(p<.75f)
        {
            Lightning(at+Vector3.up*3.6f,11,beat,right,up,1.7f);
            for(int k=0;k<b.Shops(s.team);k++) Lightning(new Vector3(b.IdolX(s.team,k),1.6f,b.IdolZ(s.team,k)),12,beat+31+k,right,up,1.4f);
            foreach(var w in b.forges[s.team].shops) if(w.Body!=null) Lightning(new Vector3(w.Body.x,1.8f,w.Body.z),12,beat+47,right,up,1.3f);
        }
        for(int i=0;i<9;i++)
        {
            float own=gone*2.2f-.14f*i;
            if(own<0 || own>.55f) continue;
            float a=i*2.4f, r=reach*(.35f+.6f*Hash(i,s.team+1));
            var hit=at+new Vector3(Mathf.Cos(a)*r,0,Mathf.Sin(a)*r);
            Lightning(hit,9,beat+i*5,right,up,.8f);
            marks.Disc(hit.x,hit.z,.9f,new Color32(255,250,210,(byte)(200*fade)),.04f);
        }
    }
}
