using System.Collections.Generic;
using UnityEngine;

// Obraz bitwy. Mapa pochodzi z prefabu MapLayout, budynki i wojsko z GameArt. Nic tu nie zmienia zasad gry.
public sealed partial class Battlefield
{
    static readonly Color32[] Sides={ new Color32(48,132,240,255),new Color32(230,62,52,255),new Color32(250,166,30,255),new Color32(38,184,112,255),new Color32(240,232,214,255) };
    static readonly Color32 Gold=new Color32(255,205,72,255), Ink=new Color32(43,28,20,255), White=new Color32(255,250,236,255),
        Mint=new Color32(120,246,170,255), Violet=new Color32(182,112,255,255), Sky=new Color32(120,200,255,255);
    public long Triangles => scenery.Triangles+stage.Triangles;
    public static Color32 Side(int t) => Sides[t<0?4:t];
    static readonly float[] Heights={ 1.5f,1.5f,1.75f,1.8f,3.0f,2.3f,1.75f,2.2f,1.5f,1.75f,
        1.4f,1.4f,1.45f,1.65f,2.9f,2.1f,1.2f,1.65f,1.75f,1.85f,.95f,
        1.2f,1.55f,1.75f,1.9f,2.5f,2.6f,1.45f,2,1.9f,1.7f,
        1.4f,1.6f,1.75f,1.75f,2.9f,2.1f,1.95f,1.75f,2.5f, 4.3f,
        1.2f,1.65f,1.75f,1.9f,2.9f,2.1f,1.75f,1.95f,1.5f,2.45f,
        1.4f,1.45f,2.1f,1.7f,2.9f,2.1f,1.7f,3f,
        0.75f,0.8f,1.12f,1.3f,2.44f,1.87f,1.01f,1.03f,1.49f,0,0,0,
        1.27f,1.65f,1.54f,1.57f,2.34f,1.69f,1.33f,0.96f,2.43f,0,0,0,
        1.39f,1.44f,1.6f,1.78f,2.83f,2.09f,1.29f,1.73f,2.52f,0,0,0,
        1.09f,1.51f,1.26f,1.61f,2.13f,1.96f,1.73f,1.23f,0,0,0,0,
        1.17f,1.33f,1.68f,1.55f,2.58f,1.76f,0,0,0,0,0,1.55f,
        1.35f,1.17f,2f,1.51f,2.6f,1.66f,0,0,0,0,0,1.76f };
    const float BeastSize=1.75f;
    // Barwy aur: atak, tempo, pancerz, życie.
    static readonly Color32[] Auras={ new Color32(255,96,62,255),new Color32(255,214,84,255),new Color32(92,170,255,255),new Color32(112,240,150,255) };
    static readonly Color32 Rune=new Color32(88,232,214,255);
    static readonly Color32 Lava=new Color32(255,122,31,255), Ember=new Color32(255,216,79,255);
    static readonly Color32 Ghost=new Color32(150,244,220,255);
    static readonly Color32 Venom=new Color32(190,232,52,255);
    public static readonly Vector3 BarracksCenter=new Vector3(-Battle.GateX,1,Battle.GateZ+1.15f);
    const float Size=.82f, Stride=1.15f, Altitude=1.35f, Guard=24;

    struct Prop { public GameArt.Model model; public GameArt.Model[] other; public Homelands.Zone zone; public Matrix4x4 matrix; public Vector3 at; public float reach,shadow; public int team; }
    sealed class View
    {
        public Vector3 from,to;
        public float yaw,stride,strike,seen,lastAttack,moving,glow=-1;
        public int stamp;
    }
    sealed class Building { public int look=-1; public float changed=-10; }

    readonly GameArt art;
    readonly bool four;
    // Własna mapa: samouczek albo nowa mapa Last Stand. Samouczek nie ma krain ras.
    readonly MapLayout own;
    readonly bool mission;
    readonly Material soil;
    readonly Homelands lands;
    bool repaint=true;
    readonly Stage scenery, stage;
    readonly Brush marks, overlay;
    readonly List<Prop> props=new List<Prop>(), sails=new List<Prop>();
    readonly GameArt.Model[] troops=new GameArt.Model[Folk.Troops.Length];
    // Pierwszy indeks to rasa.
    readonly GameArt.Model[,] castles=new GameArt.Model[Races.Count,4], gates=new GameArt.Model[Races.Count,4];
    readonly GameArt.Model[] gateRuins=new GameArt.Model[Races.Count], castleRuins=new GameArt.Model[Races.Count];
    readonly GameArt.Model tent, arrow, orb, coin, sprout, spit, heart, menhir, pebble, mycelium, fireball, land, patch, sign, graves, bones, bell, wisp, tomb;
    // Gdzie stoi dzwonnica każdej strony: w środku kołysze się dzwon.
    readonly Matrix4x4[] belfry=new Matrix4x4[4];
    readonly GameArt.Model[] weapons=new GameArt.Model[Races.Count];
    readonly Race[] folk=new Race[4];
    readonly float[] spread=new float[16];
    readonly Building[] keep=new Building[4], camp=new Building[4], barracks=new Building[12];
    // Bryła śniegu z mapy gór, do lawin.
    readonly GameArt.Model snow;
    readonly Dictionary<int,View> views=new Dictionary<int,View>(256);
    readonly List<int> gone=new List<int>();
    readonly int[] owners={ 0,1,2,3 };
    bool shown=true, stale=true;
    Vector4 lens;
    float lastTime=-1, clock;
    int stamp;

    public void ShowMap(bool active) => shown=active;
    // Proporzec gracza za drabinę trudności: 0 brak, 1 brąz, 2 srebro, 3 złoto, 4 królewski fiolet ze złotym pasem.
    public int Pennant;
    static readonly Color32[] Metals={ default,new Color32(206,124,62,255),new Color32(206,218,232,255),new Color32(255,205,72,255),new Color32(146,92,232,255) };
    public void Release()
    {
        lands.Release();
        DropVeil();
        foreach(var m in new[]{ graves,yard })
            if(Application.isPlaying) Object.Destroy(m.mesh); else Object.DestroyImmediate(m.mesh);
    }
    // Nowa bitwa na tej samej mapie.
    public void Snap()
    {
        views.Clear();
        lastTime=-1;
        foreach(var b in keep) b.look=-1;
        foreach(var b in camp) b.look=-1;
        foreach(var b in barracks) b.look=-1;
    }

    public Battlefield(bool four=false,MapLayout own=null,Material soil=null)
    {
        this.four=four;
        this.own=own;
        mission=own && !four;
        this.soil=soil;
        lands=new Homelands(four,own);
        art=GameArt.Load();
        if(!art) throw new System.Exception("Brak Resources/GameArt.asset: uruchom Last Stand › Assety › Importuj modele");
        scenery=new Stage(art); stage=new Stage(art);
        marks=new Brush(art.marks); overlay=new Brush(art.overlay);
        for(int i=0;i<troops.Length;i++) if(Folk.Troops[i]!=null) troops[i]=art[Folk.Troops[i]];
        foreach(var race in Races.All)
        {
            int r=(int)race;
            var folk=Folk.Of(race);
            for(int i=0;i<4;i++) { castles[r,i]=art[folk.Castle(i)]; gates[r,i]=art[folk.Barracks(i)]; }
            weapons[r]=art["Ikona-"+folk.WeaponIcon];
            castleRuins[r]=art[folk.CastleRuin]; gateRuins[r]=art[folk.BarracksRuin];
        }
        LoadKin();
        for(int i=0;i<4;i++) { keep[i]=new Building(); camp[i]=new Building(); }
        for(int i=0;i<12;i++) barracks[i]=new Building();
        tent=art["Oboz"]; arrow=art["Strzala"]; orb=art["Kula-Magii"]; coin=art["Ikona-Zloto"]; sprout=art["Zarodnik"]; mycelium=Homelands.Cover(art["Grzybnia"],true); spit=art["Pocisk-Jad"];
        heart=art["Krag-Serce"]; menhir=art["Wieza-Krag"]; pebble=art["Pocisk-Runa"];
        // Wieże i chaty przy zamku należą do rasy strony. Kolejność jak w Race.
        GameArt.Model[] towers={ art["Wieza"],art["Wieza-Grzyby"],menhir,art["Portal-Demony"],art["Dzwonnica-Nieumarli"],art["Wieza-Bogoroby"] }, huts={ null,art["Chata-Grzyby"],art["Chata-Krag"],art["Chata-Demony"],art["Chata-Nieumarli"],art["Chata-Bogoroby"] };
        System.Array.Resize(ref towers,Races.Count); System.Array.Resize(ref huts,Races.Count);
        foreach(var race in Races.All) if(Kin.New(race)) { string key=Folk.Of(race).key; towers[(int)race]=art["Wieza-"+key]; huts[(int)race]=art["Chata-"+key]; }
        graves=Homelands.Standing(art["Ziemia-Nieumarli"]); bones=art["Kosci"]; bell=art["Dzwon-Nieumarli"]; wisp=art["Pocisk-Widmo"]; tomb=art["Nagrobek"];
        fireball=art["Pocisk-Ogien"]; land=Homelands.Cover(art["Ziemia-Demony"],false); patch=Homelands.Cover(art["Plama-Demony"],false); sign=art["Znak-Demony"];
        LoadMakers();

        var byMesh=new Dictionary<Mesh,GameArt.Model>();
        foreach(var m in art.models) byMesh[m.mesh]=m;
        foreach(var p in (own?own:four?art.four:art.duel).GetComponentsInChildren<MapProp>(true))
        {
            // Można dołożyć do mapy także obcy model: wystarczy siatka z jednym materiałem i MapProp.
            var mesh=p.GetComponent<MeshFilter>().sharedMesh;
            if(!byMesh.TryGetValue(mesh,out var model))
                byMesh[mesh]=model=new GameArt.Model { name=mesh.name,mesh=mesh,material=p.GetComponent<MeshRenderer>().sharedMaterial };
            var matrix=p.transform.localToWorldMatrix;
            float size=matrix.lossyScale.x;
            var prop=new Prop { model=model,other=p.team<0?null:model.name=="Wieza"?towers:model.name.StartsWith("Chata")?huts:null,matrix=matrix,at=p.transform.position,zone=mission?new Homelands.Zone(matrix.m03<0?0:1,0):Homelands.At(four,matrix.m03,matrix.m23,own),reach=mesh.bounds.extents.magnitude*size+mesh.bounds.center.magnitude*size,shadow=p.shadow*size,team=p.team };
            if(p.team>=0 && model.name=="Wieza") belfry[p.team]=matrix;
            if(model.name=="Gory-Glaz-Snieg") snow=model;
            if(Moving(model,matrix)) continue;
            (model.name=="Mlyn-Smigla"?sails:props).Add(prop);
        }
    }

    static float Turn(Vector3 d) => Mathf.Atan2(-d.x,-d.z)*Mathf.Rad2Deg;

    // alpha: ile minęło od ostatniego kroku symulacji do następnego, od 0 do 1.
    public void Sync(Battle b,float alpha=1)
    {
        if(!shown) return;
        var cam=Camera.main;
        if(!cam) return;
        clock+=Mathf.Min(.1f,Time.unscaledDeltaTime);
        Stage.Lens(cam);
        Vector3 right=cam.transform.right, up=cam.transform.up;
        var view=new Rect();
        var c=cam.transform.position; var f=cam.transform.forward;
        c-=f*(c.y/f.y);
        view.width=2*cam.orthographicSize*cam.aspect;
        view.height=2*cam.orthographicSize/Mathf.Abs(f.y);
        view.center=new Vector2(c.x,c.z);

        marks.Clear(); overlay.Clear(); stage.Begin();
        Watch(b);
        for(int t=0;t<b.Sides;t++)
        {
            // Osady i krainy należą do narożnika, a kto w nim mieszka, zależy od meczu.
            int own=b.Alive(t)?t:4, c0=b.Place(t);
            if(owners[c0]!=own) { owners[c0]=own; stale=true; }
            if(folk[c0]!=b.races[t]) { folk[c0]=b.races[t]; stale=repaint=true; }
        }
        if(repaint) { if(!mission) lands.Paint(folk); repaint=false; }
        Scenery(view);
        foreach(var s in sails)
            if(Near(view,s.at,s.reach))
            {
                Homelands.Variant(art,s.model,folk[s.zone.team],s.zone,s.at,out float tint);
                stage.Draw(s.model,s.matrix*Matrix4x4.Rotate(Quaternion.Euler(0,0,clock*24)),tint:tint);
            }
        Nature(b,right,up,view);
        Hell(b,right,up,view);
        Graveyard(b,right,up,view);
        Workshops(b,right,up,view);
        Kinships(b,right,up,view);
        Buildings(b,right,up,view);
        if(four) for(int i=0;i<4;i++) CampSite(b,i,right,up);
        Spores(b,view);
        Echoes(b,view);
        Units(b,Mathf.Clamp01(alpha),right,up,cam,view);
        Shots(b,right,up);
        Storms(b,right,up,view);
        Dooms(b,right,up,view);
        Lair(b,right,up,view);
        Impacts(b,right,up);
        Graphics.RenderMesh(new RenderParams(own?soil:four?art.groundFour:art.groundDuel) { matProps=mission?null:lands.ground,worldBounds=new Bounds(Vector3.zero,Vector3.one*400) },art.ground,0,Matrix4x4.identity);
        scenery.Render(); stage.Render(); marks.Render(); overlay.Render();
    }

    static bool Near(in Rect v,Vector3 p,float reach) =>
        p.x>v.xMin-reach && p.x<v.xMax+reach && p.z>v.yMin-reach*1.8f && p.z<v.yMax+reach;

    // Drzewa i chaty liczą się na nowo dopiero po ruchu kamery.
    void Scenery(in Rect view)
    {
        var now=new Vector4(view.x,view.y,view.width,view.height);
        if(!stale && now==lens) return;
        lens=now; stale=false;
        scenery.Begin();
        foreach(var p in props)
        {
            if(!Near(view,p.at,p.reach) || p.team>=0 && Buried(p.team)) continue;
            Race race=folk[p.team<0?p.zone.team:p.team];
            var model=Homelands.Variant(art,p.model,race,p.zone,p.at,out float tint);
            scenery.Draw(p.other?[(int)race]??model,p.matrix,p.team<0?4:owners[p.team],tint:tint);
            if(p.shadow>0) scenery.Shadow(p.at.x,p.at.z,p.shadow,softness:p.zone.weight);
        }
    }

    // Nowy poziom budynku wskakuje z lekkim odbiciem.
    float Pop(Building b,int look)
    {
        if(b.look!=look) { b.changed=b.look<0?-10:clock; b.look=look; }
        float t=(clock-b.changed)/.45f;
        return t>=1 ? 1 : 1-.45f*(1-t)*(1-t)*Mathf.Cos(t*7);
    }
    public static int CastleLevel(Battle b,int t)
    {
        return b.CastleRank(t);
    }
    void Place(GameArt.Model m,float x,float z,int team,float scale,float shadow)
    {
        stage.Draw(m,Matrix4x4.TRS(new Vector3(x,0,z),Quaternion.identity,new Vector3(2-scale,scale,2-scale)),team);
        stage.Shadow(x,z,shadow,softness:1);
    }
    // Grzybnia wrasta w ziemię wokół żywych budynków. Rozrasta się i zanika powoli.
    void Mycelium(int slot,float x,float z,float reach,in Rect view)
    {
        spread[slot]=clock<1 || !Sees(view,new Vector3(x,0,z),8) ? reach : Mathf.MoveTowards(spread[slot],reach,Time.unscaledDeltaTime*2.5f);
        float r=spread[slot];
        if(r<.1f || !Sees(view,new Vector3(x,0,z),r)) return;
        // Większe kręgi leżą niżej, żeby nakładki nie migotały.
        stage.Draw(mycelium,Matrix4x4.TRS(new Vector3(x,.004f+.002f*(slot%4),z),Quaternion.Euler(0,slot*67,0),new Vector3(r,.3f,r)),4);
    }
    void Buildings(Battle b,Vector3 right,Vector3 up,in Rect view)
    {
        for(int t=0;t<b.Sides;t++)
        {
            float x=b.HomeX(t),z=b.HomeZ(t);
            // Bez zamku strona może grać dalej, więc koszary zostają w jej barwach.
            bool live=b.hp[t]>0, plays=b.Alive(t);
            int level=CastleLevel(b,t), race=(int)b.races[t];
            Mycelium(12+t,x,z,b.CastleMycelium(t),view);
            if(Sees(view,new Vector3(x,0,z),6))
            {
                Place(!live?castleRuins[race]:b.Unguarded(t)?throne:castles[race,level],x,z,live?t:4,Pop(keep[t],!live?9:b.Unguarded(t)?8:level),live?2.9f:0);
                if(live && race==(int)Race.Stones) { var c=Crystal(true,level); Hover(x,c.x,z,t,c.y,t); }
                if(live && t==0 && Pennant>0) Standard(x,z,right,up);
                if(live && b.hp[t]<b.CastleMax(t)) overlay.Bar(new Vector3(x,0,z)-up*2.35f,right*2.1f,up*.2f,b.hp[t]/(float)b.CastleMax(t),Sides[t]);
            }
            if(b.economies==null) continue;
            for(int l=0;l<b.Lanes;l++)
            {
                int i=b.Slot(t,l);
                float gx=b.GateAtX(t,l), gz=b.Open?b.GateAtZ(t,l):BarracksCenter.z;
                Mycelium(i,gx,gz,b.BarracksMycelium(t,l),view);
                if(!Sees(view,new Vector3(gx,0,gz),4)) continue;
                bool stands=b.gateHp[i]>0;
                int rank=Mathf.Clamp(b.economies[t].Level(l)-1,0,3);
                Place(stands?gates[race,rank]:gateRuins[race],gx,gz,plays?t:4,Pop(barracks[i],stands?rank:9),stands?1.75f:0);
                if(stands && race==(int)Race.Stones) { var c=Crystal(false,rank); Hover(gx,c.x,gz,t,c.y,i); }
                int max=b.BarracksMax(t), left=b.RegrowLeft(i);
                if(left>=0 && left<Battle.RegrowSeconds)
                {
                    // W ruinach dojrzewa nowy kokon.
                    float grown=1-left/(float)Battle.RegrowSeconds, size=1.2f+2.6f*grown, beat=.05f*Mathf.Sin(clock*(3+4*grown));
                    stage.Draw(sprout,Matrix4x4.TRS(new Vector3(gx,.3f,gz),Quaternion.identity,new Vector3(size*(1-beat),size*(1+beat),size*(1-beat))),t);
                    overlay.Bar(new Vector3(gx,0,gz)+up*3.1f,right*1.25f,up*.13f,grown,Venom);
                }
                if(stands && b.gateHp[i]<max) overlay.Bar(new Vector3(gx,0,gz)+up*3.1f,right*1.25f,up*.13f,b.gateHp[i]/(float)max,Sides[t]);
                if(b.Open && t==0 && l==b.lane && plays) marks.Ring(gx,gz,2.35f+.06f*Mathf.Sin(clock*4),.17f,Gold,.035f);
            }
        }
    }

    // Proporzec stoi po zewnętrznej stronie zamku i powiewa na zewnątrz: drzewce, gałka i sześć pasów materiału z wcięciem.
    void Standard(float x,float z,Vector3 right,Vector3 up)
    {
        float side=x<0 ? -1 : 1;
        var foot=new Vector3(x+side*2.7f,.05f,z-1.2f);
        Vector3 out_=right*side, top=foot+up*3.7f;
        marks.Disc(foot.x,foot.z,.42f,new Color32(43,28,20,120));
        overlay.Face(foot+up*1.85f,right*.13f,up*1.9f,Ink);
        overlay.Face(foot+up*1.85f,right*.06f,up*1.84f,new Color32(150,96,58,255));
        overlay.Face(top,right*.2f,up*.2f,Ink);
        overlay.Face(top,right*.13f,up*.13f,Metals[Mathf.Min(Pennant,3)]);
        var cloth=Metals[Pennant];
        var shade=Color32.Lerp(cloth,Ink,.28f);
        const int parts=6;
        const float length=.34f, half=.56f;
        Vector3 At(int i,float y) => top-up*.85f+out_*(.1f+i*length)+up*(y+.09f*Mathf.Sin(clock*4.2f-i*.95f)*i/parts*1.6f);
        for(int layer=0;layer<2;layer++)
            for(int i=0;i<parts;i++)
            {
                // Najpierw ciemna obwódka, potem materiał: każdy pas trochę innej barwy, jak fałda.
                float edge=layer==0 ? .09f : 0, a=half+edge, notch=i==parts-1 ? .3f : 0;
                var color=layer==0 ? Ink : Mathf.Sin(clock*4.2f-i*.95f)>0 ? cloth : shade;
                overlay.Quad(At(i,-a),At(i,0),At(i+1,0)-out_*(notch-edge),At(i+1,-a)+out_*edge,color);
                overlay.Quad(At(i,0),At(i,a),At(i+1,a)+out_*edge,At(i+1,0)-out_*(notch-edge),color);
                if(layer==1 && Pennant>3) overlay.Quad(At(i,-.15f),At(i,.15f),At(i+1,.15f)-out_*notch*.7f,At(i+1,-.15f)-out_*notch*.7f,Metals[3]);
            }
    }
    // Wysokość i rozmiar kryształu nad zamkiem albo koszarami kręgu.
    public static Vector2 Crystal(bool castle,int level) => castle ? new Vector2(1.9f+.35f*level,.95f+.15f*level) : new Vector2(1.3f+.2f*level,.42f+.07f*level);
    // Kryształ kręgu wisi w powietrzu: kołysze się i powoli obraca.
    void Hover(float x,float y,float z,int team,float size,int seed) =>
        stage.Draw(heart,Matrix4x4.TRS(new Vector3(x,y+.12f*Mathf.Sin(clock*1.6f+seed),z),Quaternion.Euler(0,clock*28+seed*50,0),Vector3.one*size),team);

    // W miejscu śmierci magnetytu aura gaśnie przez kilka sekund.
    void Echoes(Battle b,in Rect view)
    {
        foreach(var e in b.echoes)
        {
            if(!Sees(view,new Vector3(e.x,0,e.z),Battle.EchoRadius)) continue;
            var tint=Auras[0]; float left=e.time/Battle.EchoTime;
            tint.a=(byte)(40*left); marks.Disc(e.x,e.z,Battle.EchoRadius,tint,.022f);
            tint.a=(byte)(200*left); marks.Ring(e.x,e.z,Battle.EchoRadius,.08f,tint,.027f,1,3);
        }
    }

    // Zarodnik puchnie, aż wyskoczy z niego grzybek. Przy królu rośnie w złotym kręgu.
    void Spores(Battle b,in Rect view)
    {
        foreach(var s in b.spores)
        {
            var at=new Vector3(s.x,0,s.z);
            if(!Sees(view,at,1)) continue;
            float g=s.Growth, wobble=.06f*Mathf.Sin(clock*(5+9*g)+s.id);
            float size=.55f+.75f*g;
            stage.Draw(sprout,Matrix4x4.TRS(at,Quaternion.Euler(0,s.id*77,0),new Vector3(size*(1-wobble),size*(1+wobble),size*(1-wobble))),s.team,0,g>.85f?(g-.85f)*3:0);
            stage.Shadow(s.x,s.z,.2f*size);
            if(s.royal) marks.Ring(s.x,s.z,.42f,.07f,Gold,.03f);
        }
    }

    // Spaczona ziemia, żar nad zamkiem i portal, który przed wyjściem demona wiruje coraz szybciej.
    void Hell(Battle b,Vector3 right,Vector3 up,in Rect view)
    {
        foreach(var g in b.taints)
        {
            var at=new Vector3(g.x,0,g.z);
            if(!Sees(view,at,Battle.CreepRadius+1)) continue;
            stage.Draw(patch,Matrix4x4.TRS(at,Quaternion.Euler(0,g.x*31+g.z*17,0),Vector3.one*(Battle.CreepRadius/5f)));
            Sparks(at,Battle.CreepRadius*.8f,5,right,up);
        }
        for(int t=0;t<b.Sides;t++)
        {
            if(!b.Infernal(t) || !b.Alive(t)) continue;
            float x=b.HomeX(t),z=b.HomeZ(t);
            var at=new Vector3(x,0,z);
            if(b.hp[t]>0 && Sees(view,at,Battle.TaintRadius+1))
            {
                stage.Draw(land,Matrix4x4.TRS(at,Quaternion.Euler(0,t*90,0),Vector3.one*(Battle.TaintRadius/9.5f)));
                // Zasięg obrażeń jest węższy od krainy i gaśnie razem z zamkiem.
                marks.Ring(x,z,Battle.TaintRadius,.075f,new Color32(255,154,64,195),.035f);
                Sparks(at,Battle.TaintRadius*.85f,12,right,up);
                int level=CastleLevel(b,t);
                // Usta, potem oczy, na końcu znak z ognia.
                if(level>=1) Fire(at+new Vector3(0,1.5f,-1.4f),.3f,5+2*level,1.1f+.5f*level,right,up);
                if(level>=2) for(int s=-1;s<=1;s+=2) Fire(at+new Vector3(s*.6f,2.5f,-.8f),.12f,4,1+.3f*level,right,up);
                if(level>=3)
                {
                    float beat=1+.035f*Mathf.Sin(clock*3+t);
                    stage.Draw(sign,Matrix4x4.TRS(at+new Vector3(0,5.6f+.12f*Mathf.Sin(clock*1.4f+t),1.4f),Quaternion.Euler(32,0,0),Vector3.one*(1.25f*beat)));
                }
            }
            var p=b.portals[t];
            if(p==null) continue;
            var door=new Vector3(b.PortalX(t),0,b.PortalZ(t));
            if(!Sees(view,door,3)) continue;
            float near=1-Mathf.Clamp01((p.Wait-1)/8f), turn=clock*(1.5f+5*near);
            var glow=p.Breaking?new Color32(255,70,40,255):Violet;
            for(int i=0;i<8;i++)
            {
                float a=turn+i*Mathf.PI/4, r=.95f+.15f*Mathf.Sin(clock*4+i);
                overlay.Face(door+up*1.25f+right*(Mathf.Cos(a)*r)+up*(Mathf.Sin(a)*r*.95f),right*(.05f+.05f*near),up*(.05f+.05f*near),i%2==0?glow:White);
            }
            if(p.Breaking)
            {
                float pulse=Mathf.Repeat(clock*2,1);
                marks.Ring(door.x,door.z,1.2f+1.6f*pulse,.22f,new Color32(255,70,40,(byte)(255*(1-pulse))),.05f);
                marks.Ring(door.x,door.z,1.5f,.12f,glow,.05f);
            }
        }
    }
    // Zasady nowych map: przypływ na bagnach i lawiny w górach.
    void Nature(Battle b,Vector3 right,Vector3 up,in Rect view)
    {
        if(b.land==Land.Marsh)
        {
            float level=b.TideLevel;
            bool soon=b.TideWait>0 && b.TideWait<=Battle.TideWarning;
            if(level<=0 && !soon) return;
            if(b.TideAtCentre) Pool(b,0,0,Battle.TideCentre,level,right,up,view);
            else foreach(var c in b.camps) Pool(b,c.x,c.z,Battle.TideSide,level,right,up,view);
        }
        Wonders(b,right,up,view);
        if(b.land!=Land.Mountains) return;
        float gone=b.elapsed-b.SlideTime;
        foreach(var c in b.camps)
        {
            if(!Sees(view,new Vector3(c.x,0,c.z),Battle.SlideRadius+6)) continue;
            if(b.SlideWait>0 && b.SlideWait<=Battle.SlideWarning)
            {
                // Barwa kręgu mówi, czyje wojsko jest bezpieczne.
                var safe=Side(c.Owner);
                float pulse=Mathf.Repeat(clock*2,1);
                marks.Disc(c.x,c.z,Battle.SlideRadius,new Color32(236,246,255,(byte)(50+40*pulse)),.021f);
                marks.Ring(c.x,c.z,Battle.SlideRadius,.4f,Ink,.034f);
                marks.Ring(c.x,c.z,Battle.SlideRadius-.06f,.28f,safe,.038f,1-(b.SlideWait-1)/(float)Battle.SlideWarning);
                marks.Ring(c.x,c.z,Battle.SlideRadius*(1-pulse),.16f,new Color32(255,255,255,(byte)(190*pulse)),.036f);
            }
            if(gone>=5) continue;
            marks.Disc(c.x,c.z,Battle.SlideRadius,new Color32(240,248,255,(byte)(200*Mathf.Clamp01((5-gone)/3))),.0215f);
            if(gone>1.6f) continue;
            for(int i=0;i<34;i++)
            {
                // Bryły zjeżdżają od strony gór, czyli z zewnątrz mapy, i rozpryskują się na drodze.
                float late=.5f*Hash(i,2), p=Mathf.Clamp01((gone-late+.35f)/.75f), a=6.283f*Hash(i,3), r=Battle.SlideRadius*Mathf.Sqrt(Hash(i,4));
                var hit=new Vector3(c.x+Mathf.Cos(a)*r,0,c.z+Mathf.Sin(a)*r);
                var from=new Vector3(c.x,0,c.z).normalized*8;
                if(p<1 && snow!=null) stage.Draw(snow,Matrix4x4.TRS(hit+from*(1-p)+new Vector3(0,4.5f*(1-p*p),0),Quaternion.Euler(clock*300+i*40,i*77,0),Vector3.one*(.6f+.6f*Hash(i,5))));
                float puff=Mathf.Clamp01((gone-late-.3f)/.9f);
                if(puff>0 && puff<1) overlay.Face(hit+new Vector3(0,.3f+1.6f*puff,0),right*(.5f*(1-puff)+.08f),up*(.5f*(1-puff)+.08f),new Color32(255,255,255,(byte)(220*(1-puff))));
            }
        }
    }
    void Pool(Battle b,float x,float z,float radius,float level,Vector3 right,Vector3 up,in Rect view)
    {
        if(!Sees(view,new Vector3(x,0,z),radius+1)) return;
        var foam=new Color32(196,236,214,255);
        if(level<=0)
        {
            // Zapowiedź: krąg miga coraz wyraźniej, a z ziemi wychodzą bąble.
            float pulse=.5f+.5f*Mathf.Sin(clock*8);
            marks.Ring(x,z,radius,.3f,new Color32(64,190,205,(byte)(110+140*pulse)),.03f,1,2);
            marks.Disc(x,z,radius,new Color32(52,120,124,(byte)(30+26*pulse)),.0165f);
        }
        else
        {
            float r=radius*Mathf.SmoothStep(0,1,level);
            marks.Disc(x,z,r,new Color32(38,92,96,(byte)(215*level)),.016f);
            marks.Disc(x,z,r*.72f,new Color32(24,70,80,(byte)(120*level)),.0165f);
            marks.Ring(x,z,r+.1f,.26f,foam,.0175f);
            for(int i=0;i<3;i++)
            {
                float p=Mathf.Repeat(clock*.22f+i/3f,1);
                marks.Ring(x,z,r*(.25f+.75f*p),.09f,new Color32(160,220,206,(byte)(150*Mathf.Sin(Mathf.PI*p))),.017f,1,i+2);
            }
        }
        for(int i=0;i<12;i++)
        {
            float t=clock*.6f+i*.618f, life=Mathf.Repeat(t,1), a=i*2.4f+Mathf.Floor(t)*1.7f, q=radius*.9f*Mathf.Sqrt(Hash(i,6)), s=.09f*Mathf.Sin(Mathf.PI*life);
            overlay.Face(new Vector3(x+Mathf.Cos(a)*q,.05f+.25f*life,z+Mathf.Sin(a)*q),right*s,up*s,foam);
        }
    }

    // Cmentarz wokół katedry, kołyszący się dzwon i kości, które na niego czekają.
    void Graveyard(Battle b,Vector3 right,Vector3 up,in Rect view)
    {
        for(int t=0;t<b.Sides;t++)
        {
            var toll=b.bells[t];
            if(toll==null || !b.Alive(t)) continue;
            var at=new Vector3(b.HomeX(t),0,b.HomeZ(t));
            float since=b.elapsed-toll.TollTime, ring=since<0?0:Mathf.Clamp01(1-since/4);
            if(Sees(view,at,11))
            {
                stage.Draw(graves,Matrix4x4.TRS(at,Quaternion.Euler(0,t*90,0),Vector3.one));
                int level=CastleLevel(b,t);
                // Im wyższy poziom, tym więcej dusz ulatuje z dziurawego dachu.
                if(b.hp[t]>0) Souls(at+new Vector3(0,2.2f,.6f),.9f,3+3*level,1.4f+.4f*level,right,up);
                if(ring>0) Souls(at,8,18,1.6f,right,up);
            }
            var tower=belfry[b.Place(t)];
            if(tower==default || b.hp[t]<=0) continue;
            var post=tower.MultiplyPoint3x4(new Vector3(0,2.42f,0));
            if(!Sees(view,new Vector3(post.x,0,post.z),4)) continue;
            // Tuż przed uderzeniem dzwon zaczyna się rozkołysywać.
            float near=Mathf.Clamp01(1-toll.Wait/4f), swing=(5+14*near+38*ring)*Mathf.Sin(clock*(2+4*Mathf.Max(near,ring)));
            stage.Draw(bell,tower*Matrix4x4.TRS(new Vector3(0,2.42f,0),Quaternion.Euler(swing,0,0),Vector3.one*.86f),t);
            for(int i=0;i<3 && ring>0;i++)
            {
                float p=since*.9f-i*.45f;
                if(p<=0 || p>=1) continue;
                marks.Ring(post.x,post.z,1+5*p,.3f*(1-p)+.05f,new Color32(150,244,220,(byte)(230*(1-p))),.05f);
            }
        }
        foreach(var s in b.bones)
        {
            var at=new Vector3(s.x,0,s.z);
            if(!Sees(view,at,1)) continue;
            // Kości drżą tuż przed dzwonem i zapadają się w ziemię, gdy nikt ich nie podniesie.
            float wait=b.bells[s.team]!=null?b.bells[s.team].Wait:9, near=Mathf.Clamp01(1-wait/4), size=(s.warden?1.25f:1)*Mathf.Clamp01(s.age*4)*Mathf.Clamp01((Battle.BonesTime-s.age)/2);
            var soft=Sides[s.team]; soft.a=(byte)(90+90*near);
            marks.Disc(s.x,s.z,.42f,soft,.02f);
            stage.Draw(bones,Matrix4x4.TRS(at+new Vector3(0,.05f*near*Mathf.Abs(Mathf.Sin(clock*22+s.id)),0),Quaternion.Euler(0,s.id*77+6*near*Mathf.Sin(clock*30+s.id),0),Vector3.one*size),s.team);
            if(near>0) Souls(at,.2f,2,.8f,right,up);
        }
    }
    void Souls(Vector3 at,float radius,int count,float height,Vector3 right,Vector3 up)
    {
        for(int i=0;i<count;i++)
        {
            float t=clock*.5f+i*.618f, life=Mathf.Repeat(t,1), a=i*2.4f+Mathf.Floor(t)*1.7f, r=radius*Mathf.Sqrt(Mathf.Repeat(i*.37f+.13f,1)), s=.075f*Mathf.Sin(Mathf.PI*life);
            overlay.Face(at+new Vector3(Mathf.Cos(a)*r+.12f*Mathf.Sin(clock*3+i),.1f+life*height,Mathf.Sin(a)*r),right*s,up*s*1.4f,i%3==0?White:Ghost);
        }
    }
    void Sparks(Vector3 at,float radius,int count,Vector3 right,Vector3 up)
    {
        for(int i=0;i<count;i++)
        {
            float life=Mathf.Repeat(clock*.45f+i*.618f,1), a=i*2.4f+Mathf.Floor(clock*.45f+i*.618f)*1.7f, r=radius*Mathf.Sqrt(Mathf.Repeat(i*.37f+.13f,1)), s=.05f*(1-life);
            overlay.Face(at+new Vector3(Mathf.Cos(a)*r,.1f+life*1.3f,Mathf.Sin(a)*r),right*s,up*s,i%2==0?Lava:Ember);
        }
    }
    void Fire(Vector3 at,float spread,int count,float height,Vector3 right,Vector3 up)
    {
        for(int i=0;i<count;i++)
        {
            float life=Mathf.Repeat(clock*1.1f+i*.618f,1), s=.11f*(1-life);
            overlay.Face(at+up*(life*height)+right*(spread*Mathf.Sin(i*2.1f+clock*2.6f)*(1+life)),right*s,up*s*1.3f,i%3==0?White:i%3==1?Lava:Ember);
        }
    }

    void CampSite(Battle b,int index,Vector3 right,Vector3 up)
    {
        var c=b.camps[index];
        if(Forgotten(b,index)) return;
        Place(tent,c.TentX,c.TentZ,c.Owner<0?4:c.Owner,Pop(camp[index],c.Owner+1),1.7f);
        if(c.Owner>=0 && b.magic[c.Owner].Has(Perk.Rings))
        {
            // Czarci krąg: grzybki rosną, aż ruszą do walki.
            float grown=1-b.RingWait(index)/(float)Battle.RingPeriod;
            for(int i=0;i<9;i++)
            {
                float a=i*Mathf.PI*2/9;
                stage.Draw(sprout,Matrix4x4.TRS(new Vector3(c.x+Mathf.Cos(a)*Camp.Radius,0,c.z+Mathf.Sin(a)*Camp.Radius),Quaternion.Euler(0,i*70,0),Vector3.one*(.8f+.5f*grown)),c.Owner);
            }
        }
        if(c.Owner>=0 && b.magic[c.Owner].Has(Perk.Crypts))
            // Stare Krypty: nagrobki wokół obozu, z których wychodzą kościotrupy.
            for(int i=0;i<7;i++)
            {
                float a=i*Mathf.PI*2/7+.2f;
                stage.Draw(tomb,Matrix4x4.TRS(new Vector3(c.x+Mathf.Cos(a)*(Camp.Radius+.3f),0,c.z+Mathf.Sin(a)*(Camp.Radius+.3f)),Quaternion.Euler(0,14*Mathf.Sin(i*5),6*Mathf.Sin(i*3)),Vector3.one*(1.05f+.1f*(i%3))),c.Owner);
            }
        if(c.Owner>=0 && b.magic[c.Owner].Has(Perk.Menhirs))
            // Święty obóz: menhiry wokół kręgu i kryształ nad namiotem.
            for(int i=0;i<5;i++)
            {
                float a=i*Mathf.PI*2/5+.3f;
                stage.Draw(menhir,Matrix4x4.TRS(new Vector3(c.x+Mathf.Cos(a)*(Camp.Radius+.3f),0,c.z+Mathf.Sin(a)*(Camp.Radius+.3f)),Quaternion.Euler(0,i*40,0),Vector3.one*.42f),c.Owner);
                if(i==0) Hover(c.TentX,3.2f,c.TentZ,c.Owner,.5f,index);
            }
        var tint=c.Contested?Violet:Side(c.Owner);
        marks.Ring(c.x,c.z,Camp.Radius,.13f,tint,.03f,1,2);
        if(c.Challenger>=0) marks.Ring(c.x,c.z,Camp.Radius+.12f,.36f,Sides[c.Challenger],.035f,c.Progress/(float)Camp.CaptureTicks);
        if(c.Owner>=0 && !c.Contested && c.Challenger<0 && c.Payment<24)
        {
            float t=c.Payment/24f;
            stage.Draw(coin,Matrix4x4.TRS(new Vector3(c.TentX,2.9f+t*1.1f,c.TentZ),Quaternion.Euler(20,0,0),Vector3.one*(.55f*Mathf.Sin(Mathf.PI*Mathf.Sqrt(t)))));
        }
    }

    void Units(Battle b,float alpha,Vector3 right,Vector3 up,Camera cam,in Rect view)
    {
        float dt=b.elapsed-lastTime;
        bool step=dt!=0;
        if(dt<0) { views.Clear(); dt=0; }
        dt=Mathf.Min(dt,.25f);
        lastTime=b.elapsed;
        stamp++;
        float zoom=Mathf.Clamp(cam.orthographicSize/13f,.85f,1.7f), frame=Mathf.Min(.1f,Time.unscaledDeltaTime);
        foreach(var f in b.units)
        {
            if(f.hp<=0) continue;
            var pos=new Vector3(f.x,0,f.z);
            float side=f.team==0?-90:90;
            if(!views.TryGetValue(f.id,out var v))
                views[f.id]=v=new View { from=pos,to=pos,stride=f.id*.37f%1,strike=9,yaw=b.Open?Turn(Dir(f.yaw)):side };
            v.stamp=stamp;
            if(step)
            {
                v.from=v.to; v.to=pos;
                float moved=(v.to-v.from).magnitude;
                if(moved>1.5f) v.from=pos; else v.stride+=moved/(Stride*Size);
                v.moving=moved>.0015f*dt*30 ? .12f : v.moving-dt;
                v.strike+=dt;
                if(f.attack>v.lastAttack) v.strike=0;
                v.lastAttack=f.attack;
            }
            float want=b.Open?Turn(Dir(f.yaw)):side;
            // Prastary zawsze pokazuje twarz: odwraca się do wroga tylko trochę.
            if(f.rooted) want=Mathf.Clamp(Mathf.DeltaAngle(0,want),-35,35);
            v.yaw=Mathf.LerpAngle(v.yaw,want,1-Mathf.Exp(-12*frame));
            pos=Vector3.Lerp(v.from,v.to,alpha);
            if(!Sees(view,pos,2)) continue;

            var m=troops[f.Model];
            bool hero=f.kind==Hero.Kind, flying=f.stats.flying, big=f.kind==2 || hero || flying;
            float body=Size*(f.beast?BeastSize:f.royal?1.2f:Body(b,f));
            float shot=m.hit+v.strike*30, aim=m.hit-f.cooldown*30;
            int pose=v.moving>0 || flying && shot>=m.frames-1 ? (int)(Mathf.Repeat(flying?b.elapsed*1.1f+f.id*.37f:v.stride,1)*m.walk) : (int)Guard;
            if(v.moving<=0)
            {
                if(shot<m.frames-1) pose=(int)shot;
                else if(f.targetId!=-1 && aim>Guard && aim<m.hit) pose=(int)aim;
            }
            float lift=flying?Altitude+.12f*Mathf.Sin(3*b.elapsed+f.id):0;
            // Prastary wynurza się ze szczeliny w kręgu, a nie z trawy.
            if(f.rooted) lift=.36f;
            pos.y=lift;
            // Dzwonnik wstaje z martwych: najpierw klęczy, potem się prostuje.
            float kneel=f.rising>0?Mathf.Clamp01(f.rising/Battle.RiseTime*1.6f):0;
            if(f.parts!=null) Marching(b,f,pos,v.yaw,pose,Mathf.Clamp01(f.hit*.12f),right,up);
            else stage.Draw(m,Matrix4x4.TRS(pos,Quaternion.Euler(0,v.yaw,0)*Quaternion.Euler(-22*kneel,0,0),new Vector3(body,body*(1-.3f*kneel),body)),f.wild?4:f.team,Mathf.Clamp(pose,0,m.frames-1),Mathf.Clamp01(f.hit*(f.beast?.12f:.5f)+.55f*f.glare),Shine(f,v,frame));
            if(f.parts==null) stage.Shadow(pos.x,pos.z,f.beast?1.65f:flying?.75f:f.rooted?.62f*Grown(b,f):hero?.62f:f.Knight?.7f:f.colossus?.8f:big?.5f:f.sprout?.28f:.38f);
            pos.y=0;

            if(f.race==Race.Stones && !hero)
            {
                // Plamy aur nakładają się na siebie: im gęstsza armia, tym mocniej świeci ziemia.
                var glow=f.kind<4?Auras[f.kind]:Rune;
                glow.a=(byte)(34+9*Mathf.Min(9,f.Runes));
                marks.Disc(pos.x,pos.z,.95f,glow,.02f);
                if(f.Dimmer) marks.Ring(pos.x,pos.z,Battle.GloomRadius,.05f,new Color32(150,96,214,120),.026f,1,3);
            }
            if(f.gloom>0) marks.Disc(pos.x,pos.z,.45f,new Color32(74,40,120,(byte)(50+25*f.gloom)),.028f);
            if(hero)
            {
                marks.Ring(pos.x,pos.z,f.rooted?2.6f:.92f,.13f,Gold,.03f);
                if(f.race==Race.Stones)
                {
                    var soft=Rune; soft.a=150;
                    marks.Ring(pos.x,pos.z,b.HeartReach(f.team),.12f,soft,.028f,1,3);
                }
                if(f.Has(Perk.Banner) || f.Has(Perk.Court))
                {
                    var soft=Sides[f.team]; soft.a=150;
                    marks.Ring(pos.x,pos.z,f.Has(Perk.Court)?Battle.CourtRadius:Battle.BannerRadius,.12f,soft,.028f,1,3);
                }
            }
            bool selected=b.selected==f;
            if(selected)
            {
                float r=(f.parts!=null?1.4f*f.size:f.rooted?2.35f:.86f)+.05f*Mathf.Sin(6*clock);
                marks.Ring(pos.x,pos.z,r+.07f,.27f,Ink,.04f);
                marks.Ring(pos.x,pos.z,r,.14f,Mint,.045f);
            }
            if(f.beast) marks.Ring(pos.x,pos.z,1.95f,.18f,f.team==Battle.Wild?Gold:Sides[f.team],.03f,1,2);
            // Bohater wraca, żeby zmienić linię: kropki biegną wokół niego.
            if(f.recall)
                for(int i=0;i<4;i++)
                {
                    float a=-clock*5+i*Mathf.PI/2;
                    overlay.Face(pos+new Vector3(Mathf.Cos(a)*1.1f,.15f,Mathf.Sin(a)*1.1f),right*.09f,up*.09f,Mint);
                }
            if(f.wild)
            {
                // Niespętany demon: czerwony, pulsujący krąg i wypalające się życie.
                marks.Ring(pos.x,pos.z,1.25f+.1f*Mathf.Sin(clock*9),.2f,new Color32(255,60,36,255),.045f);
                marks.Ring(pos.x,pos.z,1.0f,.12f,Ember,.045f,f.burn/Battle.WildLife);
            }
            if(hero && f.race==Race.Undead)
            {
                var soft=Ghost; soft.a=130;
                marks.Ring(pos.x,pos.z,b.RingerRadius(f.team),.1f,soft,.028f,1,3);
                if(f.rising>0) { marks.Disc(pos.x,pos.z,1.3f,new Color32(150,244,220,110),.03f); Souls(pos,.7f,12,2.2f,right,up); }
            }
            if(hero && f.race==Race.Demons)
            {
                if(f.close) marks.Ring(pos.x,pos.z,1.12f,.12f,Lava,.032f);
                if(f.apart) marks.Ring(pos.x,pos.z,1.28f,.1f,Violet,.032f,1,3);
            }
            if(f.scorched) Fire(pos,.18f,3,.7f,right,up);
            if(f.Fortified) marks.Ring(pos.x,pos.z,.66f,.1f,Sky,.035f);
            if(f.buff>0) marks.Ring(pos.x,pos.z,.6f,.1f,Gold,.036f,1,3);
            if(f.slow>0) marks.Disc(pos.x,pos.z,.5f,new Color32(170,226,255,150));
            float height=f.parts!=null?IdolHeight(f.parts)*Size*f.size*.88f:Heights[f.Model]*(f.rooted?Grown(b,f):1);
            Trinkets(b,f,pos,right,up);
            Tokens(b,f,v,pos,height,zoom,selected,right,up);
            var head=pos+up*height;
            if(f.venomTime>0)
                for(int i=0;i<2;i++)
                {
                    float rise=Mathf.Repeat(clock*.9f+f.id*.37f+i*.5f,1), s=.085f*(1-rise*.6f);
                    overlay.Face(pos+up*(lift+.5f+rise*.8f)+right*(.22f*Mathf.Sin(clock*3+i*3+f.id)),right*s,up*s,Burns(b,f)?Lava:Venom);
                }
            if(f.stun>0)
                for(int i=0;i<3;i++)
                {
                    float a=clock*5+i*2.1f;
                    overlay.Face(head+right*(.32f*Mathf.Cos(a))+up*(.1f*Mathf.Sin(a)+.05f),right*.07f,up*.07f,Gold);
                }
            if(f.healFlash>0)
            {
                var cross=head+up*(.5f*(1-f.healFlash))+right*.3f;
                overlay.Face(cross,right*.18f,up*.06f,Mint);
                overlay.Face(cross,right*.06f,up*.18f,Mint);
            }
            if(f.buff>0)
            {
                float rise=Mathf.Repeat(clock*1.4f+f.id*.3f,1);
                overlay.Face(pos+right*.4f+up*(.3f+rise),right*.045f,up*.11f*(1-rise),Gold);
            }
            if(f.crawl<=0 && (hero || f.beast || f.parts!=null || selected || f.hp<f.stats.maxHp))
                overlay.Bar(head,right*(f.beast || f.god?1.3f:f.parts!=null?.95f:hero?.72f:big?.46f:.36f)*zoom,up*(f.beast || f.parts!=null?.12f:hero?.085f:.055f)*zoom,f.hp/(float)Mathf.Max(1,f.stats.maxHp),f.wild?Lava:Sides[f.team]);
        }
        if(stamp%120!=0) return;
        gone.Clear();
        foreach(var pair in views) if(pair.Value.stamp<stamp-60) gone.Add(pair.Key);
        foreach(int id in gone) views.Remove(id);
    }
    // Trucizna demonów to ogień.
    static bool Burns(Battle b,Fighter f) => f.venomTeam<4 && b.races[f.venomTeam]==Race.Demons;
    static Vector3 Dir(float yaw) => new Vector3(Mathf.Cos(yaw*Mathf.Deg2Rad),0,-Mathf.Sin(yaw*Mathf.Deg2Rad));

    void Shots(Battle b,Vector3 right,Vector3 up)
    {
        foreach(var s in b.shots)
        {
            if(Lost(s.x,s.z)) continue;
            float p=Mathf.Clamp01(s.progress);
            bool magic=s.kind==3;
            float end=s.target?.stats.flying==true?Altitude+.5f:.65f, start=s.tower?3.4f:magic?1.25f:.8f, arc=s.tower?.5f:magic?.6f:1.2f;
            var at=new Vector3(s.x,Mathf.Lerp(start,end,p)+4*p*(1-p)*arc,s.z);
            var way=new Vector3((s.target?.x??s.tx)-s.x,0,(s.target?.z??s.tz)-s.z);
            if(way.sqrMagnitude<.0001f) way=Vector3.right*(s.team==0?1:-1);
            float left=way.magnitude;
            way/=left;
            if(s.race==Race.Demons)
            {
                float size=(s.kind==3?1.3f:s.kind==Hero.Kind?1.1f:.85f)*(s.empowered?1.3f:1)*(1+.1f*Mathf.Sin(clock*30));
                stage.Draw(fireball,Matrix4x4.TRS(at,Quaternion.LookRotation(-way),Vector3.one*size),s.team);
            }
            else if(s.race==Race.Fungi)
            {
                bool cloud=s.kind==3 || s.kind==Battle.Griffin;
                float size=(cloud?1.25f:.8f)*(s.empowered?1.3f:1)*(1+.08f*Mathf.Sin(clock*30));
                stage.Draw(spit,Matrix4x4.TRS(at,Quaternion.LookRotation(-way),Vector3.one*size),s.team);
            }
            else if(s.race==Race.Stones)
            {
                float size=(s.kind==3?1.15f:.85f)*(s.empowered?1.3f:1);
                stage.Draw(pebble,Matrix4x4.TRS(at,Quaternion.LookRotation(-way)*Quaternion.Euler(0,0,clock*400),Vector3.one*size),s.team);
            }
            else if(s.race==Race.Makers && !s.tower)
            {
                // Nit leci prosto, złożony z planu jaskółką list szybuje, a bomba koziołkuje.
                bool drops=s.kind==Battle.Griffin;
                stage.Draw(magic?plan:drops?bomb:rivet,Matrix4x4.TRS(at,Quaternion.LookRotation(-way)*(drops?Quaternion.Euler(clock*420,0,0):Quaternion.identity),Vector3.one*(magic?1.25f:drops?1.3f:s.rivet?1.7f:1.15f)),s.team);
                if(s.rivet) for(int i=1;i<4;i++) overlay.Face(at-way*(.22f*i),right*(.08f-.018f*i),up*(.08f-.018f*i),Brass);
            }
            else if(Kin.New(s.race))
            {
                float size=(magic?1.45f:s.kind==Hero.Kind?1.3f:1.05f)*(s.empowered?1.3f:1)*(1+.07f*Mathf.Sin(clock*30));
                stage.Draw(bolts[(int)s.race],Matrix4x4.TRS(at,Quaternion.LookRotation(-way)*Quaternion.Euler(0,0,s.race==Race.Hunters?clock*500:0),Vector3.one*size),s.team);
                var trail=Mark(s.race);
                if(magic || s.race!=Race.Hunters) for(int i=1;i<4;i++) overlay.Face(at-way*(.24f*i),right*(.085f-.02f*i),up*(.085f-.02f*i),Fade(i==1?White:trail,.9f-.2f*i));
            }
            else if(magic && s.race==Race.Undead)
                stage.Draw(wisp,Matrix4x4.TRS(at,Quaternion.LookRotation(-way),Vector3.one*(1.15f+.08f*Mathf.Sin(clock*30))),s.team);
            else if(magic)
            {
                float size=(s.empowered?1.35f:.95f)*(1+.08f*Mathf.Sin(clock*30));
                stage.Draw(orb,Matrix4x4.TRS(at,Quaternion.Euler(0,clock*300,0),Vector3.one*size),s.team);
                for(int i=1;i<4;i++) overlay.Face(at-way*(.2f*i),right*(.1f-.022f*i),up*(.1f-.022f*i),new Color32(214,170,255,(byte)(200-45*i)));
            }
            else
            {
                way.y=((end-start)+4*(1-2*p)*arc)/Mathf.Max(1,left/Mathf.Max(.05f,1-p));
                stage.Draw(arrow,Matrix4x4.TRS(at,Quaternion.LookRotation(-way),Vector3.one),s.team);
            }
        }
    }

    static float Hash(int i,float k) => Mathf.Repeat(Mathf.Sin(i*12.9898f+k*78.233f)*43758.547f,1);

    // Zaklęcia zamków: deszcz strzał, chmura zarodników, wstrząs i płonąca szczelina.
    void Storms(Battle b,Vector3 right,Vector3 up,in Rect view)
    {
        foreach(var s in b.storms)
        {
            var at=new Vector3(s.x,0,s.z);
            float reach=s.race==Race.Demons?Battle.FissureLength:Battle.WardRadius;
            if(!Sees(view,at,reach+2)) continue;
            float gone=s.span-s.life, fade=Mathf.Clamp01(s.life*2)*Mathf.Clamp01(gone*3);
            byte soft=(byte)(70*fade), hard=(byte)(220*fade);
            if(s.race==Race.Humans)
            {
                marks.Disc(s.x,s.z,reach,new Color32(255,205,72,(byte)(soft/2)),.022f);
                marks.Ring(s.x,s.z,reach,.16f,new Color32(255,205,72,hard),.035f,1,2);
                for(int i=0;i<60;i++)
                {
                    float t=clock*1.7f+i*.618f, p=Mathf.Repeat(t,1);
                    int round=(int)t;
                    float a=6.283f*Hash(i,round), r=reach*Mathf.Sqrt(Hash(i+91,round));
                    var hit=at+new Vector3(Mathf.Cos(a)*r,0,Mathf.Sin(a)*r);
                    // Strzała spada, a przez resztę czasu sterczy z ziemi.
                    float fall=Mathf.Max(0,1-p*1.8f);
                    if(fade>.2f) stage.Draw(arrow,Matrix4x4.TRS(hit+new Vector3(-2.2f*fall,.25f+9*fall,0),Quaternion.LookRotation(new Vector3(-.24f,1,0)),Vector3.one*1.25f),s.team);
                }
            }
            else if(s.race==Race.Fungi)
            {
                marks.Disc(s.x,s.z,reach,new Color32(150,214,40,soft),.022f);
                marks.Ring(s.x,s.z,reach,.18f,new Color32(190,232,52,hard),.035f,1,3);
                for(int i=0;i<26;i++)
                {
                    float a=i*2.4f+clock*(.35f+.2f*Hash(i,1)), r=reach*Mathf.Sqrt((i+.5f)/26), size=(1.1f+.9f*Hash(i,2))*fade*(1+.12f*Mathf.Sin(clock*3+i));
                    stage.Draw(spit,Matrix4x4.TRS(at+new Vector3(Mathf.Cos(a)*r,.7f+.35f*Mathf.Sin(clock*2+i*1.3f),Mathf.Sin(a)*r),Quaternion.Euler(0,a*57,0),Vector3.one*size),s.team);
                }
                for(int i=0;i<30;i++)
                {
                    float p=Mathf.Repeat(clock*.6f+i*.618f,1), a=i*2.4f, r=reach*Mathf.Sqrt(Hash(i,5)), q=.11f*(1-p);
                    overlay.Face(at+new Vector3(Mathf.Cos(a)*r,.3f+2*p,Mathf.Sin(a)*r),right*q,up*q,i%3==0?White:Venom);
                }
            }
            else if(s.race==Race.Stones)
            {
                // Menhiry wyrastają z ziemi coraz dalej od zamku.
                float p=Mathf.Clamp01(gone/s.span);
                for(int ring=0;ring<3;ring++)
                    for(int i=0;i<6+4*ring;i++)
                    {
                        float a=i*6.283f/(6+4*ring)+ring, r=4+2.8f*ring, h=Mathf.Sin(Mathf.PI*Mathf.Clamp01(p*1.7f-ring*.25f));
                        if(h>0) stage.Draw(menhir,Matrix4x4.TRS(at+new Vector3(Mathf.Cos(a)*r,-1.2f*(1-h),Mathf.Sin(a)*r),Quaternion.Euler(0,a*57,8),new Vector3(.6f,.75f*h,.6f)),s.team);
                    }
                marks.Ring(s.x,s.z,reach*p,.6f*(1-p)+.1f,new Color32(88,232,214,hard),.05f);
            }
            else if(s.race==Race.Undead)
            {
                // Pochód dusz: trzy kręgi widm idą wokół katedry, sąsiednie w przeciwne strony.
                marks.Disc(s.x,s.z,reach,new Color32(90,200,180,(byte)(soft*.7f)),.022f);
                marks.Ring(s.x,s.z,reach,.18f,new Color32(150,244,220,hard),.035f,1,3);
                for(int ring=0;ring<3;ring++)
                    for(int i=0;i<7+5*ring;i++)
                    {
                        float turn=ring%2==0?1:-1, a=i*6.283f/(7+5*ring)+turn*clock*(.9f-.15f*ring), r=reach*(.42f+.26f*ring);
                        var way=new Vector3(-Mathf.Sin(a)*turn,0,Mathf.Cos(a)*turn);
                        stage.Draw(wisp,Matrix4x4.TRS(at+new Vector3(Mathf.Cos(a)*r,.9f+.35f*Mathf.Sin(clock*3+i*1.7f),Mathf.Sin(a)*r),Quaternion.LookRotation(-way),Vector3.one*(2.1f*fade)),s.team);
                    }
                Souls(at,reach,30,1.8f,right,up);
            }
            else if(Kin.New(s.race)) Ward(b,s,at,reach,gone,fade,right,up);
            else if(s.race==Race.Makers) Spark(b,s,at,reach,gone,fade,right,up);
            else
            {
                var way=new Vector3(s.dx,0,s.dz).normalized; var across=new Vector3(-way.z,0,way.x);
                for(int i=0;i<9;i++)
                {
                    float d=(i+.6f)*Battle.FissureLength/9;
                    if(d>gone*30) break;
                    var p=at+way*d;
                    marks.Disc(p.x,p.z,Battle.FissureWidth*(.92f+.08f*Mathf.Sin(clock*5+i)),new Color32(200,51,13,(byte)(soft*1.5f)),.024f+.0004f*i);
                    marks.Disc(p.x,p.z,.75f+.15f*Mathf.Sin(clock*7+i*2),new Color32(255,170,50,hard),.03f+.0004f*i);
                    if(fade>.2f) for(int k=-1;k<=1;k++) Fire(p+across*(k*1.5f+.4f*Mathf.Sin(i*3)),.35f,4,1.9f-.5f*Mathf.Abs(k),right,up);
                }
            }
        }
    }

    // Superbroń: krąg na ziemi odlicza czas, a w ostatnich sekundach pocisk spada z nieba.
    void Dooms(Battle b,Vector3 right,Vector3 up,in Rect view)
    {
        foreach(var d in b.dooms)
        {
            float x=b.HomeX(d.target), z=b.HomeZ(d.target);
            var at=new Vector3(x,0,z);
            if(!Sees(view,at,Battle.WeaponRadius+14)) continue;
            var red=new Color32(255,70,40,255);
            float pulse=Mathf.Repeat(clock*(d.time<4?2.5f:1),1), part=d.time/Battle.WeaponFlight;
            marks.Disc(x,z,Battle.WeaponRadius,new Color32(255,70,40,(byte)(30+40*(1-part))),.021f);
            marks.Ring(x,z,Battle.WeaponRadius,.45f,Ink,.034f);
            marks.Ring(x,z,Battle.WeaponRadius-.06f,.33f,red,.038f,part);
            marks.Ring(x,z,Battle.WeaponRadius*(1-pulse),.2f,new Color32(255,120,60,(byte)(200*pulse)),.036f);
            marks.Ring(x,z,Battle.WeaponRadius+.35f,.2f,Sides[d.team],.036f);
            const float drop=2.2f;
            // Bóg z tronu przychodzi pieszo, więc z nieba nic nie spada.
            if(d.time>drop || b.races[d.team]==Race.Makers) continue;
            float left=d.time/drop;
            if(Descend(b,d,at,left,right,up)) continue;
            var point=at+new Vector3(-7*left,1+24*left*left+4*left,3*left);
            stage.Draw(weapons[(int)b.races[d.team]],Matrix4x4.TRS(point,Quaternion.Euler(30,0,12*Mathf.Sin(clock*9)),Vector3.one*2.6f),d.team);
            stage.Shadow(x,z,3*(1-left)+.5f);
            for(int i=1;i<14;i++)
            {
                float s=.6f*(1-i/14f);
                overlay.Face(point+new Vector3(-.28f*i,.95f*i,.12f*i)+right*(.3f*Mathf.Sin(i*2.3f+clock*20)),right*s,up*s,i%3==0?White:i%3==1?Lava:Ember);
            }
        }
    }

    // Środek mapy przed przebudzeniem potwora: krąg zapełnia się przez ostatnie sekundy.
    void Lair(Battle b,Vector3 right,Vector3 up,in Rect view)
    {
        if(!b.Haunted || b.beast!=null || b.PrizeTeam>=0 || b.BeastWait<=0 || b.BeastWait>Battle.BeastWarning || !Near(view,Vector3.zero,4)) return;
        float part=1-b.BeastWait/(float)Battle.BeastWarning;
        marks.Ring(0,0,2.6f,.3f,Ink,.034f);
        marks.Ring(0,0,2.55f,.2f,Gold,.038f,part);
        Sparks(Vector3.zero,2.4f,14,right,up);
    }

    void Impacts(Battle b,Vector3 right,Vector3 up)
    {
        foreach(var e in b.impacts)
        {
            float life=Mathf.Clamp01(e.life), age=1-life;
            if(life<=0 || Lost(e.x,e.z)) continue;
            if(e.death)
            {
                float back=e.team==0?-1:1, fall=Mathf.Min(1,age*2.2f);
                var turn=four?Quaternion.Euler(0,Turn(new Vector3(e.team<4 && b.HomeX(e.team)<0?1:-1,0,e.team<4 && b.HomeZ(e.team)<0?1:-1)),0):Quaternion.Euler(0,e.team==0?-90:90,0);
                var at=new Vector3(e.x+(four?0:back*age*.4f),.2f*Mathf.Sin(fall*Mathf.PI)-Mathf.Max(0,age-.6f)*.5f,e.z);
                var m=troops[e.kind];
                stage.Draw(m,Matrix4x4.TRS(at,turn*Quaternion.Euler(80*fall,0,0),Vector3.one*Size*(e.kind==Fighter.BeastModel?BeastSize:e.kind==Fighter.MakerModels+7?1.2f:1)*Mathf.Min(1,life*3)),e.team,Mathf.Min((int)Guard,m.frames-1),.45f*life);
                for(int i=0;i<4;i++)
                {
                    float a=i*1.57f+e.x*3;
                    overlay.Face(new Vector3(e.x,.15f+age*.35f,e.z)+new Vector3(Mathf.Cos(a),0,Mathf.Sin(a))*(.2f+.55f*age),right*.13f*life,up*.13f*life,new Color32(244,226,184,(byte)(210*life)));
                }
                continue;
            }
            var tint=e.team==Battle.Wild || e.team>=0 && e.team<4 && b.races[e.team]==Race.Demons?Lava:e.team>=0 && e.team<4 && b.races[e.team]==Race.Fungi?Venom:e.team>=0 && e.team<4 && b.races[e.team]==Race.Stones?Rune:e.team>=0 && e.team<4 && b.races[e.team]==Race.Undead?Ghost:e.team>=0 && e.team<4 && b.races[e.team]==Race.Makers?Brass:e.team>=0 && e.team<4 && Kin.New(b.races[e.team])?Mark(b.races[e.team]):e.kind==3?Violet:Gold;
            if(e.radius>0)
            {
                float r=e.radius*(1-life*life);
                var fill=tint; fill.a=(byte)(90*life);
                marks.Disc(e.x,e.z,r,fill,.03f);
                marks.Ring(e.x,e.z,r,.05f+.16f*life,tint,.05f);
            }
            for(int i=0;i<5;i++)
            {
                float a=i*1.257f+e.x*5;
                var spark=new Vector3(e.x,.65f,e.z)+(right*Mathf.Cos(a)+up*Mathf.Sin(a))*(.12f+age*.45f);
                overlay.Face(spark,right*.055f*life,up*.055f*life,i%2==0?tint:White);
            }
        }
    }
}
