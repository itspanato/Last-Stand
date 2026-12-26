using System;

// Testy zapisu wyników i pomocy na mapach. Uruchamia je BattleChecks razem z resztą.
public static class ScoreChecks
{
    static void Need(bool ok,string what) { if(!ok) throw new InvalidOperationException("Wyniki: "+what); }
    static readonly DateTime Noon=new DateTime(2026,12,26,12,0,0,DateTimeKind.Utc);

    public static void Run()
    {
        Help();
        Record();
        Counting();
        Judging();
        Sending();
        Doubt();
    }
    static void Sending()
    {
        var s=new Outbox.State();
        var list=new System.Collections.Generic.List<Scores.Match>();
        Scores.Match New() { var m=Scores.Of(Four(),Scores.Game,"x",Noon,0); list.Add(m); return m; }
        Need(!Outbox.Add(s,New()) && s.waiting.Count==0 && s.player=="" && Outbox.Pack(s,list)==null,"bez zgody nic nie czeka");
        Outbox.Agree(s); string player=s.player; Outbox.Agree(s);
        Need(player.Length==32 && s.player==player && Outbox.Pack(s,list)==null,"mecze sprzed zgody zostają na telefonie");
        for(int i=0;i<Outbox.Batch+5;i++) Need(Outbox.Add(s,New()),"mecz po zgodzie czeka");
        var p=Outbox.Pack(s,list);
        Need(p.matches.Length==Outbox.Batch && p.player==player && p.matches[0].id==list[1].id && s.waiting.Count==Outbox.Batch+5,"paczka czeka na potwierdzenie");
        Need(p.matches[0].time=="2026-12-26" && list[1].time.Length>10,"wysyłamy dzień bez godziny");
        Outbox.Confirm(s,p); Need(s.waiting.Count==5 && Outbox.Pack(s,list).matches.Length==5,"reszta w kolejnej paczce");
        list.RemoveRange(0,list.Count-2); Need(Outbox.Pack(s,list).matches.Length==2,"usunięte mecze nie blokują kolejki");
        Outbox.Withdraw(s); Need(!s.agreed && s.player=="" && Outbox.Pack(s,list)==null,"cofnięcie zgody");
        Outbox.Agree(s); Need(s.player!=player && s.waiting.Count==0,"nowa zgoda, nowy numer");
    }
    static void Doubt()
    {
        var b=Four(); b.hp[1]=b.hp[2]=b.hp[3]=0;
        Scores.Match New() => Scores.Of(b,Scores.Game,"x",Noon,0);
        Need(Scores.Sane(New()) && Scores.Sane(Scores.Of(Four(),Scores.Game,"x",Noon,0)),"prawdziwy mecz");
        void Bad(string what,Action<Scores.Match> spoil) { var m=New(); spoil(m); Need(!Scores.Sane(m),what); }
        Bad("obca rasa",m=>m.seats[1].race="Smoki"); Bad("numer zamiast rasy",m=>m.seats[1].race="1"); Bad("obca mapa",m=>m.map="");
        Bad("dwóch zwycięzców",m=>{ m.seats[1].place=1; m.seats[1].castle=9; }); Bad("zwycięzca bez zamku",m=>m.seats[0].castle=0);
        Bad("wynik przerwanego meczu",m=>m.finished=false); Bad("za długi mecz",m=>m.seconds=99999); Bad("bez numeru",m=>m.id=null);
        Bad("brak strony",m=>m.seats=new Scores.Seat[3]); Need(!Scores.Sane(null),"nic");
    }
    static Battle Four(Land land=Land.Crossroads,Race mine=Race.Humans) =>
        new Battle(UnitStats.Defaults(),four:true,races:new[]{ mine,Race.Fungi,Race.Stones,Race.Undead },land:land);
    static void Help()
    {
        for(int i=0;i<MapAids.All.Count;i++)
        {
            var x=MapAids.All[i];
            Need(x.gold>0 && x.gold<=MapAids.MaxGold,"rozmiar pomocy "+x.land+" "+x.race);
            Need(MapAids.All.FindIndex(y=>y.land==x.land && y.race==x.race)==i,"jedna pomoc dla rasy na mapie "+x.land+" "+x.race);
        }
        var kept=MapAids.All.ToArray();
        try
        {
            MapAids.All.Clear();
            MapAids.All.Add(new MapAid { land=Land.Desert,race=Race.Fungi,gold=100 });
            Battle b=Four(Land.Desert,Race.Fungi), other=Four(Land.Volcano,Race.Fungi);
            for(int again=0;again<2;again++)
            {
                Need(b.economies[0].Gold==2*Economy.StartGold && b.economies[0].Earned==0,"pomoc na start");
                // Komputer wydaje złoto od razu, więc widać różnicę wobec mapy bez pomocy.
                Need(b.economies[1].Gold>other.economies[1].Gold || b.economies[1].Market>other.economies[1].Market || b.economies[1].Barracks>other.economies[1].Barracks,"komputer też dostaje pomoc");
                for(int t=2;t<4;t++) Need(b.economies[t].Gold==other.economies[t].Gold,"inna rasa bez pomocy");
                b.Reset();
            }
            Need(other.economies[0].Gold==Economy.StartGold && Four(Land.Desert).economies[0].Gold==Economy.StartGold,"pomoc tylko dla tej rasy i na tej mapie");
            Need(new Battle(UnitStats.Defaults(),Opening.Army,races:new[]{ Race.Fungi,Race.Fungi,Race.Fungi,Race.Fungi },land:Land.Desert).economies[0].Gold==Economy.StartGold,"pojedynek bez pomocy");
            Need(Scores.Of(b,Scores.Game,"x",Noon,0).seats[1].boost==Economy.StartGold,"pomoc jest w zapisie meczu");
        }
        finally { MapAids.All.Clear(); MapAids.All.AddRange(kept); }
    }
    static void Record()
    {
        var b=Four(Land.Marsh);
        b.Choose(0,Perk.Order);
        b.Step(1);
        var m=Scores.Of(b,Scores.Game,"0.11.0",Noon,0);
        Need(!m.finished && m.seats[0].place==0 && m.map=="Marsh" && m.time=="2026-12-26T12:00:00Z" && m.seats.Length==4,"mecz przerwany");
        Need(m.seats[0].who==Scores.Human && m.seats[1].who==Scores.Computer && m.seats[3].race=="Undead" && m.seats[0].perk=="Order" && m.seats[0].hero!="","miejsca w zapisie");
        // Kolejność upadków: strona 2, potem 1, potem gracz.
        b.hp[2]=0; b.Step(1); b.hp[1]=0; b.Step(1);
        Need(b.Fell(2)>0 && b.Fell(1)>b.Fell(2) && b.Fell(0)==0,"czas upadku");
        b.hp[0]=0; b.Step(1);
        m=Scores.Of(b,Scores.Game,"0.11.0",Noon,0);
        Need(m.finished && m.seats[3].place==1 && m.seats[0].place==2 && m.seats[1].place==3 && m.seats[2].place==4,"kolejność miejsc");
        Need(m.seats[0].place==Glory.Place(b),"to samo miejsce co w Chwale");
        b.Reset(); Need(b.Fell(2)==0,"nowy mecz bez upadków");
        // Gracz pada pierwszy: czwarte miejsce, a kto wygrał, nie wiadomo.
        b.hp[0]=0; m=Scores.Of(b,Scores.Game,"0.11.0",Noon,0);
        Need(m.seats[0].place==4 && m.seats[1].place==0 && m.seats[3].place==0,"nierozstrzygnięci rywale");
        b.hp[1]=b.hp[2]=b.hp[3]=0; Need(Scores.Place(b,0)==2 && Glory.Place(b)==2,"wspólny upadek");
    }
    static Scores.Match Made(Land land,bool human,int first,params Race[] races)
    {
        var m=new Scores.Match { map=land.ToString(),finished=true,seats=new Scores.Seat[4] };
        for(int t=0;t<4;t++) m.seats[t]=new Scores.Seat { who=human && t==0 ? Scores.Human : Scores.Computer,race=races[t].ToString(),place=t==first?1:2 };
        return m;
    }
    static void Counting()
    {
        var t=Scores.Count(new[]{
            Made(Land.Mine,true,0,Race.Humans,Race.Fungi,Race.Fungi,Race.Undead),
            Made(Land.Mine,true,1,Race.Humans,Race.Fungi,Race.Stones,Race.Undead),
            new Scores.Match { map="Mine",seats=new Scores.Seat[0] } });
        Need(t.counted==2 && t.abandoned==1,"przerwany mecz się nie liczy");
        Need(t.Of(Land.Mine,Race.Humans).games==2 && t.Of(Land.Mine,Race.Humans).wins==1 && t.Of(Land.Mine,Race.Fungi).games==0,"w meczu człowieka liczy się człowiek");
        Need(t.Against(Race.Humans,Race.Fungi).games==2 && t.Against(Race.Humans,Race.Stones).wins==0 && t.Against(Race.Humans,Race.Stones).games==1,"z kim grał");
        t=Scores.Count(new[]{ Made(Land.Mine,false,2,Race.Humans,Race.Fungi,Race.Stones,Race.Undead) });
        Need(t.Map(Land.Mine).games==4 && t.Map(Land.Mine).wins==1 && t.All(Race.Stones).wins==1 && t.Of(Land.Marsh,Race.Stones).games==0,"mecz komputerów liczy wszystkich");
    }
    static void Judging()
    {
        // Nieumarli wygrywają pięć meczów na sto, ludzie sześćdziesiąt.
        var list=new System.Collections.Generic.List<Scores.Match>();
        for(int i=0;i<100;i++) list.Add(Made(Land.Desert,false,i<5?3:i<65?0:i<82?1:2,Race.Humans,Race.Fungi,Race.Stones,Race.Undead));
        var t=Scores.Count(list);
        Need(t.Judge(Land.Desert,Race.Undead)==Scores.Verdict.Weak && t.Judge(Land.Desert,Race.Humans)==Scores.Verdict.Strong,"tragiczna i za silna");
        Need(t.Judge(Land.Desert,Race.Fungi)==Scores.Verdict.Fine,"lekki niebalans zostaje");
        Need(t.Judge(Land.Desert,Race.Demons)==Scores.Verdict.Unknown && Scores.Count(list.GetRange(0,30)).Judge(Land.Desert,Race.Undead)==Scores.Verdict.Unknown,"za mało meczów");
    }
}
