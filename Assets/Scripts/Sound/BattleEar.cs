using System.Collections.Generic;
using UnityEngine;

// Słucha bitwy: co klatkę porównuje jej stan z poprzednim i zamienia zmiany na odgłosy.
// Niczego w bitwie nie zmienia, więc zasady, symulator i balans nie wiedzą o dźwięku.
public sealed class BattleEar
{
    readonly Sound sound;
    Prototype game;
    Battle b;
    HashSet<Impact> impacts=new HashSet<Impact>(), nextImpacts=new HashSet<Impact>();
    HashSet<Shot> shots=new HashSet<Shot>(), nextShots=new HashSet<Shot>();
    readonly int[] hp=new int[4], wards=new int[4], fired=new int[4], tolls=new int[4], built=new int[4], lost=new int[4], gods=new int[4], summoned=new int[4], owners=new int[4];
    readonly int[] gates=new int[12];
    readonly bool[] heroes=new bool[2];
    int casts, wealth, wave, line, prize, tideWait, slideWait, stormWait, lavaWait, lavaRoads, quakeWait, quakes, miner, aimed;
    Perk first, second;
    float beastTime, slideTime, alarmAt, tide;
    bool ended;
    // Kadr kamery: środek i połowa widocznego obszaru w metrach.
    float eyeX, eyeZ, halfX, halfZ, closeness;

    public BattleEar(Sound sound) => this.sound=sound;

    static readonly string[] Names={ "ludzie","grzyby","kamienie","demony","nieumarli","bogoroby","roj","siec","lowcy","bezcielesni","paladyni","ksiezyc" };
    public static string Of(Race r) => Names[(int)r];

    public void Listen()
    {
        if(!game) game=Object.FindFirstObjectByType<Prototype>();
        if(!game || game.Sim==null) return;
        // Samouczek gra ludźmi, reszta gry rasą z ekranu wyboru.
        sound.Theme(game.Teaching ? Race.Humans : game.Race);
        if(game.InMenu || game.Sim.economies==null && game.Sim.units.Count==0) { b=null; sound.Goal=0; return; }
        if(b!=game.Sim) { b=game.Sim; Remember(); sound.Goal=0; }
        Frame();
        Blows();
        if(b.economies!=null) { Events(); Mine(); }
        End();
        sound.Goal=Warmth();
    }

    // Stan na start: to, co już się wydarzyło, nie gra.
    void Remember()
    {
        impacts.Clear(); shots.Clear();
        foreach(var i in b.impacts) impacts.Add(i);
        foreach(var s in b.shots) shots.Add(s);
        for(int t=0;t<4;t++)
        {
            hp[t]=b.hp[t]; wards[t]=b.wards[t]; fired[t]=b.fired[t];
            tolls[t]=b.bells[t]?.Tolls ?? 0;
            summoned[t]=b.portals[t]?.Summoned ?? 0;
            built[t]=Built(t); lost[t]=b.forges[t]?.Lost ?? 0; gods[t]=b.Unguarded(t) ? 1 : 0;
            owners[t]=b.four ? b.camps[t].Owner : -1;
        }
        for(int i=0;i<12;i++) gates[i]=b.gateHp[i];
        for(int i=0;i<2;i++) heroes[i]=b.heroes[4*i]?.Body!=null;
        casts=b.magic[0]?.Casts ?? 0;
        first=b.magic[0]?.Choice ?? Perk.None; second=b.magic[0]?.Second ?? Perk.None;
        wealth=Wealth(); wave=b.Wave; line=b.lane; prize=b.PrizeTeam;
        tideWait=b.TideWait; tide=b.TideLevel; slideWait=b.SlideWait; slideTime=b.SlideTime; beastTime=b.BeastTime;
        stormWait=b.StormWait; lavaWait=b.LavaWait; lavaRoads=b.LavaRoads; miner=b.MineOwner; quakeWait=b.QuakeWait; quakes=b.Quakes;
        aimed=Aimed(); alarmAt=-100; ended=b.Ended;
    }

    void Frame()
    {
        var cam=game.View;
        var c=cam.transform.position; var f=cam.transform.forward;
        c-=f*(c.y/f.y);
        eyeX=c.x; eyeZ=c.z;
        halfZ=cam.orthographicSize/Mathf.Abs(f.y);
        halfX=cam.orthographicSize*cam.aspect;
        // Z daleka pojedyncze ciosy cichną, a zostają wielkie wydarzenia.
        closeness=Mathf.Lerp(1,.4f,(cam.orthographicSize-8)/16);
    }
    // Poza kadrem odgłos szybko cichnie. floor: tyle słychać zawsze, gdziekolwiek patrzy kamera.
    bool At(string name,float x,float z,float volume,int rank=1,float gap=.05f,float wobble=0,float floor=0,bool small=false)
    {
        // Czego nie widać w zamieci, tego nie słychać. Zostają wydarzenia, o których wiedzą wszyscy.
        if(b.Blind && floor<.3f && !b.Sees(0,x,z,Battle.BuildingWide)) return false;
        float dx=(x-eyeX)/halfX, dz=(z-eyeZ)/halfZ, far=Mathf.Max(Mathf.Abs(dx),Mathf.Abs(dz));
        float v=(far<1 ? 1-.35f*far : .65f*Mathf.Exp(-(far-1)*3.5f))*(small ? closeness : 1);
        return sound.Play(name,volume*Mathf.Max(floor,v),Mathf.Clamp(dx,-1,1)*.6f,rank,gap,wobble);
    }

    void Blows()
    {
        nextShots.Clear();
        foreach(var s in b.shots)
        {
            nextShots.Add(s);
            if(shots.Contains(s)) continue;
            bool magic=s.kind==3 || s.kind==1 && !s.tower && s.race!=Race.Humans && s.race!=Race.Undead;
            At(magic ? "czar-"+Of(s.race) : "luk",s.x,s.z,magic ? .8f : .6f,0,.17f,.07f,0,true);
        }
        (shots,nextShots)=(nextShots,shots);

        nextImpacts.Clear();
        foreach(var i in b.impacts)
        {
            nextImpacts.Add(i);
            if(!impacts.Contains(i)) Hit(i);
        }
        (impacts,nextImpacts)=(nextImpacts,impacts);
    }
    void Hit(Impact i)
    {
        if(i.death)
        {
            if(i.kind==Fighter.BeastModel) { sound.Duck(.5f,2); At("potwor-pada",i.x,i.z,1,3,1,0,.5f); }
            else At("upadek",i.x,i.z,.7f,1,.16f,.08f,0,true);
            return;
        }
        if(i.wave)
        {
            // Zaklęcia zamku i dzwon mają własne odgłosy, tu zostają superbroń i potwór przyzwany za nagrodę.
            if(i.radius==Battle.WeaponRadius) { sound.Duck(.25f,2.2f); At("superbron-cios",i.x,i.z,1,5,.3f,0,.6f); }
            else if(i.team<4 && i.x==0 && i.z==0 && i.radius==2.5f) At("potwor",0,0,.9f,4,1,0,.5f);
            else if(i.radius!=Battle.WardRadius && i.team<4 && b.races[i.team]==Race.Stones) At("traf-kamienie",i.x,i.z,.6f,1,.15f,.08f,0,true);
            return;
        }
        if(b.economies!=null && Wall(i.x,i.z)) { At("mur",i.x,i.z,.75f,2,.16f,.08f,0,true); return; }
        // Prastary ma stronę spoza listy ras.
        string magic="traf-"+Of(i.team<4 ? b.races[i.team] : Race.Humans);
        string name=i.kind switch { 0=>"miecz", 1=>"strzala", 2=>"ciezki", 3=>magic, 4=>"pazury", _=>"ciezki" };
        At(name,i.x,i.z,i.kind==1 ? .6f : .8f,1,i.kind==1 ? .22f : .12f,.08f,0,true);
    }
    // Cios w budynek trafia dokładnie w jego środek.
    bool Wall(float x,float z)
    {
        for(int t=0;t<b.Sides;t++)
        {
            if(Near(x,z,b.HomeX(t),b.HomeZ(t))) return true;
            for(int l=0;l<b.Lanes;l++) if(Near(x,z,b.GateAtX(t,l),b.Open ? b.GateAtZ(t,l) : Battle.GateZ)) return true;
        }
        return false;
    }
    static bool Near(float x,float z,float a,float c) => (x-a)*(x-a)+(z-c)*(z-c)<.25f;

    // Wydarzenia obu stron.
    void Events()
    {
        for(int t=0;t<b.Sides;t++)
        {
            float x=b.HomeX(t), z=b.HomeZ(t), own=t==0 ? .8f : 0;
            if(hp[t]>0 && b.hp[t]<=0) { sound.Duck(.3f,3); At("zamek-pada",x,z,1,5,.5f,0,.6f); }
            hp[t]=b.hp[t];
            if(b.wards[t]>wards[t]) At("zaklecie-"+Of(b.races[t]),x,z,.95f,4,.3f,0,own);
            wards[t]=b.wards[t];
            if(b.fired[t]>fired[t]) At("superbron-start",x,z,1,4,.3f,0,t==0 ? 1 : .35f);
            fired[t]=b.fired[t];
            if(b.bells[t]!=null)
            {
                if(b.bells[t].Tolls>tolls[t]) At("dzwon",x,z,.8f,3,.5f,0,t==0 ? .45f : .08f);
                tolls[t]=b.bells[t].Tolls;
            }
            if(b.portals[t]!=null)
            {
                if(b.portals[t].Summoned>summoned[t]) At("portal",b.PortalX(t),b.PortalZ(t),.8f,3,.5f,0,t==0 ? .4f : 0);
                summoned[t]=b.portals[t].Summoned;
            }
            if(b.forges[t]!=null)
            {
                int now_=Built(t), god=b.Unguarded(t) ? 1 : 0;
                if(now_>built[t]) At("czesc",b.IdolX(t),b.IdolZ(t),.8f,2,.4f,.04f,t==0 ? .4f : 0);
                if(b.forges[t].Lost>lost[t]) At("prototyp-pada",b.IdolX(t),b.IdolZ(t),.9f,3,.5f,0,t==0 ? .55f : .1f);
                if(god>gods[t]) { sound.Duck(.35f,3); At("bog",x,z,1,5,1,0,.6f); }
                built[t]=now_; lost[t]=b.forges[t].Lost; gods[t]=god;
            }
            for(int l=0;l<b.Lanes;l++)
            {
                int i=b.Slot(t,l);
                if(gates[i]>0 && b.gateHp[i]<=0) At("ruina",b.GateAtX(t,l),b.Open ? b.GateAtZ(t,l) : Battle.GateZ,1,4,.2f,0,t==0 ? .7f : .12f);
                gates[i]=b.gateHp[i];
            }
        }
        int now=Aimed();
        if(now>aimed) { sound.Duck(.45f,2); sound.Play("superbron-alarm",1,0,5,1); }
        aimed=now;
        if(b.BeastTime!=beastTime) At("potwor",0,0,1,4,1,0,.45f);
        beastTime=b.BeastTime;

        if(Crossed(tideWait,b.TideWait,Battle.TideWarning) || Crossed(slideWait,b.SlideWait,Battle.SlideWarning) ||
           Crossed(stormWait,b.StormWait,Battle.StormWarning) || Crossed(lavaWait,b.LavaWait,Battle.LavaWarning) ||
           Crossed(quakeWait,b.QuakeWait,Battle.QuakeWarning)) sound.Play("ostrzezenie",.8f,0,3,3);
        tideWait=b.TideWait; slideWait=b.SlideWait; stormWait=b.StormWait; lavaWait=b.LavaWait; quakeWait=b.QuakeWait;
        if(b.Quakes>quakes) { sound.Duck(.4f,2.5f); sound.Play("trzesienie",1,0,5,3); }
        quakes=b.Quakes;
        // Lawa zmienia drogi: ten sam niski łoskot co lawina.
        if(b.LavaRoads!=lavaRoads) sound.Play("lawina",.7f,0,4,3);
        lavaRoads=b.LavaRoads;
        if(tide<=0 && b.TideLevel>0) sound.Play("przyplyw",.8f,0,3,3);
        tide=b.TideLevel;
        if(b.SlideTime!=slideTime) sound.Play("lawina",.9f,0,4,3);
        slideTime=b.SlideTime;
    }
    // Wszystkie części, które strona kiedykolwiek przykręciła.
    int Built(int t)
    {
        var f=b.forges[t];
        if(f==null) return 0;
        int n=f.Sent;
        foreach(var w in f.shops) n+=w.Count;
        return n;
    }
    static bool Crossed(int before,int now,int limit) => before>limit && now>0 && now<=limit;
    int Aimed() { int n=0; foreach(var d in b.dooms) if(d.target==0 && d.team!=0) n++; return n; }

    // Tylko sprawy gracza.
    void Mine()
    {
        var m=b.magic[0];
        if(m.Casts>casts) sound.Play(m.LastSpell==Spell.Rally ? "okrzyk" : "leczenie",1,0,4,.2f);
        casts=m.Casts;
        if(m.Choice!=first || m.Second!=second) sound.Play("perk",1,0,4,.2f);
        first=m.Choice; second=m.Second;
        int all=Wealth();
        if(all>wealth) sound.Play("zakup",1,0,3,.1f,.04f);
        wealth=all;
        // Licznik fal dotyczy wybranej linii, więc zmiana linii to jeszcze nie fala.
        if(b.Wave>wave && b.lane==line && !b.Ended) sound.Play("fala",.8f,0,2,4);
        wave=b.Wave; line=b.lane;
        if(b.PrizeTeam==0 && prize!=0) sound.Play("zloto",1,0,4,.5f);
        prize=b.PrizeTeam;
        for(int i=0;i<2;i++)
        {
            bool alive=b.heroes[4*i]?.Body!=null;
            if(alive!=heroes[i] && !b.Ended) sound.Play(alive ? "bohater" : "bohater-pada",.9f,0,4,.3f);
            heroes[i]=alive;
        }
        if(b.four) for(int i=0;i<4;i++)
        {
            int now=b.camps[i].Owner;
            if(now!=owners[i] && now==0) sound.Play("oboz",.9f,0,3,.3f);
            else if(now!=owners[i] && owners[i]==0) sound.Play("oboz-stracony",.9f,0,3,.3f);
            owners[i]=now;
        }
        if(b.MineOwner!=miner && (b.MineOwner==0 || miner==0)) sound.Play(b.MineOwner==0 ? "zloto" : "oboz-stracony",.9f,0,3,.3f);
        miner=b.MineOwner;
        // Alarm raz na natarcie: wraca dopiero, gdy przez dwadzieścia sekund nikogo przy zamku nie było.
        if(b.hp[0]>0 && !b.Ended && b.Threat(0))
        {
            if(b.elapsed-alarmAt>20) sound.Play("alarm",.85f,0,4,5);
            alarmAt=b.elapsed;
        }
    }
    int Wealth()
    {
        if(b.economies==null) return 0;
        var e=b.economies[0];
        int n=e.Market;
        foreach(var q in e.tree.techs) n+=e.Tech(q.item);
        for(int l=0;l<b.Lanes;l++) n+=e.Level(l);
        for(int k=0;k<=Battle.Griffin;k++) if(e.Skill(k)>0) n++;
        return n;
    }

    void End()
    {
        if(b.Ended && !ended)
        {
            bool won=b.hp[0]>0;
            sound.Duck(0,won ? 5 : 6);
            sound.Play(won ? "zwyciestwo" : "porazka",1,0,6,1);
        }
        ended=b.Ended;
    }

    // Ile bitwy ma być w muzyce. Liczy się wojsko gracza, nie walki rywali na drugim końcu mapy.
    float Warmth()
    {
        if(b.Ended || b.Choosing) return 0;
        if(game.Paused || game.InPause) return Mathf.Min(sound.Goal,.25f);
        int fighting=0;
        foreach(var u in b.units) if(u.team==0 && u.attack>0) fighting++;
        float heat=Mathf.Clamp01(fighting/18f)*.8f;
        if(b.economies==null) return heat;
        if(b.elapsed>b.WeaponFrom*.8f) heat=Mathf.Max(heat,.45f);
        if(b.elapsed-alarmAt<3) heat=Mathf.Max(heat,.8f);
        if(aimed>0 || b.hp[0]*3<b.CastleMax(0)) heat=1;
        return heat;
    }
}
