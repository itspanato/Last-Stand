using UnityEngine;

// Prototyp boga Bogorobów: jeden licznik na ekranie bitwy i jedna strona szuflady z częściami, drogami i lekcjami.
public sealed partial class BattleHud
{
    static readonly string[] PartNames={ "Nogi","Ręce","Piec","Głowa" };
    public static readonly string[] PartIcons={ "Prototyp-Nogi-0","Prototyp-Rece-0","Prototyp-Piec-0","Prototyp-Glowa-0" };
    static readonly string[] PartEffects={ "Depczą piechotę, bóg idzie szybciej","Burzą budynki","Pali wszystkich wrogów obok","Przyspiesza wojsko dookoła" };
    static readonly string[] HarmNames={ "Ostrza","Strzały","Magia","Wieże" }, HarmIcons={ "Wrecz","Dystans","Magia","Wieza-Bogoroby-0" };
    // Plac, o którym mówi strona. Z Trzema bożkami każda linia ma własny.
    int altar;
    int Altar => b.Shops(0)>1 ? b.lane : 0;

    public void OpenForge(int shop) { if(b.Shops(0)>1) b.lane=shop; altar=Altar; Open(Page.Forge); }
    // Otwarta strona prototypu: dotknięcie drogi na mapie wysyła go w bój.
    public bool Sending => page==Page.Forge && b.forges[0]!=null && !b.Ended;
    public bool SendAlong(Vector3 p)
    {
        int best=-1; float least=2.6f;
        for(int l=0;l<b.Lanes;l++)
        {
            Vector2 home=new Vector2(b.HomeX(0),b.HomeZ(0)), gate=new Vector2(b.GateAtX(0,l),b.Open?b.GateAtZ(0,l):0), way=(gate-home).normalized, at=new Vector2(p.x,p.z)-home;
            float far=Vector2.Dot(at,way);
            if(far<3 || far>(gate-home).magnitude+9) continue;
            float off=(at-way*far).magnitude;
            if(off<least) { least=off; best=l; }
        }
        return best>=0 && SendTo(best);
    }
    bool SendTo(int line)
    {
        if(!b.Launch(0,line,Altar))
        {
            var w=b.forges[0].shops[Altar];
            Say(w.Body!=null?"Poprzedni prototyp jeszcze walczy":w.Count==0?"Prototyp nie ma jeszcze żadnej części":"Ten bożek idzie tylko swoją drogą",Skin.Violet);
            return false;
        }
        Say(b.Open?"Prototyp rusza: "+LaneName(line).ToLower():"Prototyp rusza!",Skin.Gold);
        Sound.Touch("superbron-start");
        Close();
        return true;
    }

    // Licznik na ekranie: następna część, gotowe części i życie prototypu w polu.
    void ForgeChip(Rect r)
    {
        int shop=Altar;
        var w=b.forges[0].shops[shop];
        if(Skin.Tap(r,out bool down)) { if(page==Page.Forge) Close(); else OpenForge(b.lane); }
        bool ready=w.Count>0 && w.Body==null, stalled=b.Stalled(0,shop);
        if(ready) Skin.Fill(Skin.Grow(r,1+2*(.5f+.5f*Mathf.Sin(Time.unscaledTime*4))),new Color(1,.8f,.3f,.4f),14);
        Skin.Fill(r,down?Skin.Wood:Skin.Dark,12); Skin.Frame(r,page==Page.Forge || ready?Skin.Gold:Skin.Ink,1.6f,12);
        bool full=w.Count>=Battle.PartsLimit;
        Skin.Icon(Skin.In(r,3,1,38,38),full?"Prototyp-0":PartIcons[(int)b.NextPart(0,shop)]);
        Skin.Text(Skin.In(r,44,2,116,20),stalled?"Koszary zburzone":full?"Prototyp gotowy":$"{PartNames[(int)b.NextPart(0,shop)]} za {b.PartWait(0,shop)} s",14,Skin.White,TextAnchor.MiddleLeft);
        for(int i=0;i<Battle.PartsLimit;i++)
        {
            var p=Skin.In(r,45+17*i,22,14,14);
            Skin.Fill(p,Skin.Ink,7); Skin.Fill(Skin.Grow(p,-1.5f),i<w.Count?Skin.Gold:new Color32(104,78,60,255),6);
        }
        if(w.Body!=null) Skin.Text(Skin.In(r,112,20,48,17),w.Body.crawl>0?"czołga się":"w polu",10.5f,Skin.Mint,TextAnchor.MiddleRight);
        if(w.Body!=null) Skin.Bar(Skin.In(r,44,37,116,4),w.Body.hp/(float)w.Body.stats.maxHp,Skin.Green);
    }

    void ForgePage()
    {
        var forge=b.forges[0];
        if(forge==null) { Close(); return; }
        bool many=b.Shops(0)>1;
        if(many) LaneTabs(56);
        int shop=Altar;
        var w=forge.shops[shop];
        float y=many?104:58;
        bool full=w.Count>=Battle.PartsLimit, stalled=b.Stalled(0,shop);
        var next=b.NextPart(0,shop);
        // Cztery miejsca na części. W pierwszym wolnym widać, co właśnie powstaje.
        for(int i=0;i<Battle.PartsLimit;i++)
        {
            var r=D(10+88.6f*i,y,86,74);
            bool has=i<w.Count, now=i==w.Count && !stalled;
            Skin.Card(r,has?Skin.Gold:now?Skin.Paper:Skin.Shade,12);
            if(has || now) Skin.Icon(Skin.In(r,15,1,56,56),PartIcons[(int)(has?w.parts[i]:next)],has?1:.5f);
            if(has) Skin.Text(Skin.In(r,0,54,86,18),PartNames[(int)w.parts[i]],13,Skin.Ink);
            else if(now)
            {
                Skin.Bar(Skin.In(r,8,56,70,13),w.Work/b.PartPeriod(0,shop),Skin.Green);
                Skin.Bold(Skin.In(r,8,55,70,13),b.PartWait(0,shop)+" s",11,Skin.White);
            }
        }
        var profile=b.IdolProfile(0,Mathf.Max(1,w.Count));
        int draft=b.Draft(0,b.lane);
        Skin.Text(D(14,y+77,344,18),(w.Count==0?"Z jedną częścią: ":"Teraz: ")+$"{profile.maxHp} HP, {profile.damage} ataku",14,Skin.Ink,TextAnchor.MiddleLeft);
        Skin.Text(D(14,y+94,344,17),stalled?"Bez koszar ten bożek nie rośnie.":draft==0?"Od pierwszej części żołnierze z fal będą szli na budowę.":$"Pobór: na budowę idzie co {draft}. żołnierz każdej fali.",12.5f,Soft,TextAnchor.MiddleLeft);

        Skin.Text(D(14,y+114,344,18),full?"Bóg ma już wszystkie cztery części":"Dotknij części, która ma powstać następna",13.5f,Skin.Ink,TextAnchor.MiddleLeft);
        for(int i=0;i<4;i++)
        {
            var r=D(10+177*(i%2),y+134+57*(i/2),175,54);
            bool on=!full && next==(Part)i;
            bool hit=Skin.Tap(r,out bool down) && !full && !stalled;
            Skin.Card(r,down?Skin.Shade:on?Skin.Green:full || stalled?Skin.Shade:new Color32(255,250,234,255),11);
            Skin.Icon(Skin.In(r,3,3,48,48),PartIcons[i],full?.5f:1);
            Skin.Text(Skin.In(r,54,3,118,20),PartNames[i]+(w.Choice==Part.None && on?" (sama)":""),15.5f,on?Skin.White:Skin.Ink,TextAnchor.MiddleLeft);
            Skin.Text(Skin.In(r,54,22,118,30),PartEffects[i],11.5f,on?Skin.White:Soft,TextAnchor.UpperLeft,true);
            if(hit && b.Order(0,(Part)i,shop)) Say("Następna część: "+PartNames[i].ToLower(),Skin.Mint);
        }

        bool can=w.Count>0 && w.Body==null;
        Skin.Text(D(14,y+250,344,18),w.Body!=null?"Poprzedni jest w polu. Następny ruszy, gdy tamten padnie.":can?"Wyślij: dotknij drogi tutaj albo na mapie":"Wyślesz go, gdy dostanie pierwszą część",13.5f,Skin.Ink,TextAnchor.MiddleLeft);
        if(w.Body!=null)
        {
            var bar=D(12,y+272,DW-24,40);
            Skin.Bar(bar,w.Body.hp/(float)w.Body.stats.maxHp,Skin.Green);
            Skin.Bold(bar,w.Body.crawl>0?$"Wybuchnie za {Mathf.CeilToInt(w.Body.crawl)} s":$"{w.Body.hp} / {w.Body.stats.maxHp} HP",17,Skin.White);
            if(Skin.Tap(bar,out _)) { game.Jump(new Vector2(w.Body.x,w.Body.z)); b.selected=w.Body; page=Page.None; return; }
        }
        else if(many || !b.Open)
        {
            if(Skin.Button(D(12,y+270,DW-24,44),many?"Wyślij: "+LaneName(b.lane).ToLower():"Wyślij prototyp",can?Skin.Green:Skin.Grey,18,can) && SendTo(many?b.lane:0)) return;
        }
        else for(int l=0;l<b.Lanes;l++)
            if(Skin.Button(LaneTab(l,y+270),LaneName(l),can?Skin.Green:Skin.Grey,16,can) && SendTo(l)) return;

        // Lekcje: czego nauczyły porażki.
        for(int i=0;i<4;i++)
        {
            var r=D(10+88.6f*i,y+320,86,42);
            int known=forge.lessons[i];
            Skin.Card(r,known>0?new Color32(190,232,160,255):Skin.Sand,9);
            Skin.Icon(Skin.In(r,3,5,30,30),HarmIcons[i],known>0?1:.5f);
            Skin.Text(Skin.In(r,34,3,50,16),HarmNames[i],10.5f,Soft,TextAnchor.MiddleLeft);
            Skin.Text(Skin.In(r,34,18,50,20),known>0?"−"+Battle.LessonShare*known+"%":"–",15,known>0?new Color32(40,104,30,255):Soft,TextAnchor.MiddleLeft);
        }
    }

    // Komunikaty rasy: świeża lekcja i bóg poza tronem.
    bool MakerNews(float mid)
    {
        for(int t=0;t<b.Sides;t++)
        {
            var f=b.forges[t]?.God;
            if(f==null) continue;
            if(t==0) { Toast(mid,$"Bóg walczy jeszcze {Mathf.CeilToInt(f.burn)} s. Zamek się nie broni!",Skin.Gold); return true; }
            if(f.dest==0 || !b.four) { Toast(mid,$"Bóg z Warsztatu idzie na ciebie! Jeszcze {Mathf.CeilToInt(f.burn)} s",Skin.Red); return true; }
        }
        var mine=b.forges[0];
        if(mine==null || b.elapsed-mine.LessonTime>=4) return false;
        int i=(int)mine.LastLesson;
        Toast(mid,$"Lekcja z porażki: {HarmNames[i].ToLower()} −{Battle.LessonShare*mine.lessons[i]}%",Skin.Mint);
        return true;
    }

    string MakerSkill(Fighter f)
    {
        if(f.god) return $"Zszedł z tronu. Wróci za {Mathf.CeilToInt(f.burn)} s";
        if(f.crawl>0) return $"Jeszcze drga! Wybuchnie za {Mathf.CeilToInt(f.crawl)} s";
        if(f.parts!=null)
        {
            string s="";
            for(int i=0;i<4;i++) if(f.parts[i]>0) s+=(s==""?"":", ")+PartNames[i].ToLower()+(f.parts[i]>1?" ×"+f.parts[i]:"");
            return "Części: "+s+(f.relic?", macka":"");
        }
        return f.kind==Hero.Kind?"Naprawia prototyp obok siebie":
            f.Fanatic?$"Bierze na siebie {Battle.FanaticShare}% obrażeń prototypu":
            f.kind==0?"Naprawia prototyp, gdy idzie obok":
            f.kind==1?$"Co {(f.stats.trait==UnitStats.Trait.Rivets?"drugi":"trzeci")} nit unieruchamia wroga":
            f.kind==2?"Zniszczony wybucha parą":
            f.kind==3?$"Mana {f.mana}/{Battle.ScreenCost}, potem daje sąsiadom tarczę":
            "Lata, a zestrzelony spada na wroga";
    }
    string MakerEffect(Fighter f)
    {
        if(f.parts==null || f.lessons==null) return f.screen>0?$"Tarcza z planów: {f.screen}":null;
        string s="";
        for(int i=0;i<4;i++) if(f.lessons[i]>0) s+=(s==""?"":", ")+HarmNames[i].ToLower()+" −"+Battle.LessonShare*f.lessons[i]+"%";
        return s==""?"Nie zna jeszcze żadnej lekcji":"Lekcje: "+s;
    }
}
