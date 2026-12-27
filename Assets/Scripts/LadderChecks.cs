using System;
using System.Linq;

// Testy drabiny trudności: stopnie, zasady w bitwie, rozdanie map i kart oraz postęp. Uruchamia je BattleChecks razem z resztą.
public static class LadderChecks
{
    static void Need(bool ok,string what) { if(!ok) throw new InvalidOperationException("Drabina: "+what); }
    static Battle At(int step,Race mine=Race.Humans,Land land=Land.Crossroads,int turn=0) =>
        new Battle(UnitStats.Defaults(),four:true,races:new[]{ mine,Race.Fungi,Race.Stones,Race.Undead },level:Level.Medium,land:land,turn:turn,step:step);

    public static void Run()
    {
        Steps();
        Plain();
        Rests();
        Rules();
        Holdout();
        Everyone();
        Progress();
        Deals();
        Records();
    }
    // Stopień, na którym pojawia się zasada.
    static int First(Hurdle h) { for(int s=1;s<=Ladder.Steps;s++) if(Ladder.Has(s,h)) return s; return 0; }
    static void Steps()
    {
        Need(!Ladder.Has(0,Hurdle.Prices) && Ladder.Hurdles(0).Length==0 && Ladder.Newest(0)==null,"zwykły mecz bez zasad");
        for(int s=1;s<=Ladder.Steps;s++)
        {
            var now=Ladder.Hurdles(s);
            var before=Ladder.Hurdles(s-1);
            foreach(Land land in Enum.GetValues(typeof(Land)))
            {
                int rest=Ladder.Rest(s,land), wait=s==1 ? 99 : Ladder.Rest(s-1,land);
                bool faster=s==1 || Ladder.Rest(s,Land.Crossroads)<Ladder.Rest(s-1,Land.Crossroads);
                Need(rest>0 && rest<=wait && (rest<wait || !faster),$"rywale nie zwalniają na stopniu {s}, mapa {land}");
                // Rozdarcie ma własne przerwy, więc może przyspieszyć także na stopniu z inną nowością.
                Need(land==Land.Rift || rest==Ladder.Rest(s,Land.Crossroads),$"zwykła przerwa na stopniu {s}, mapa {land}");
            }
            for(int i=0;i<before.Length;i++) Need(now[i]==before[i],"wcześniejsze zasady zostają na stopniu "+s);
            Need(now.Length>before.Length ? Ladder.Newest(s)==now[now.Length-1] : Ladder.Newest(s)==null,"nowość stopnia "+s);
            Need(Ladder.Fewer(s)==(s>1 && Ladder.Cards(s)!=Ladder.Cards(s-1)),"mniej kart na stopniu "+s);
            int news=now.Length-before.Length+(s>1 && Ladder.Rest(s,Land.Crossroads)<Ladder.Rest(s-1,Land.Crossroads) ? 1 : 0)+(Ladder.Fewer(s) ? 1 : 0);
            Need(news==(s==1 ? 0 : 1),"dokładnie jedna nowość na stopniu "+s);
            foreach(Hurdle h in Enum.GetValues(typeof(Hurdle))) Need(Ladder.Has(s,h)==(Array.IndexOf(now,h)>=0),"spis zasad stopnia "+s);
        }
        foreach(Hurdle h in Enum.GetValues(typeof(Hurdle))) Need(First(h)>0,"każda zasada ma swój stopień: "+h);
        // Najpierw dowolna rasa, potem jedna z trzech kart, na końcu jedna z dwóch.
        Need(Ladder.Cards(0)==0 && Ladder.Cards(1)==0 && Ladder.Cards(Ladder.Steps)==2,"swoboda na początku, dwie karty na końcu");
        for(int s=2;s<=Ladder.Steps;s++) Need(!Ladder.Fewer(s) || Ladder.Cards(s)==(Ladder.Cards(s-1)==0 ? Ladder.Hand : Ladder.Cards(s-1)-1),"kart ubywa po kolei, stopień "+s);
        Need(Ladder.Medal(0)==0 && Ladder.Medal(1)==1 && Ladder.Medal(Ladder.Steps-1)==3 && Ladder.Medal(Ladder.Steps)==4,"brąz po pierwszej wygranej, królewska odznaka na końcu");
        for(int s=2;s<Ladder.Steps;s++) Need(Ladder.Medal(s)==Ladder.Medal(s-1)+(Ladder.Fewer(s) ? 1 : 0),"nowy kolor razem z nową liczbą kart, stopień "+s);
        Need(Ladder.Castle(0)==0 && Ladder.Castle(1)==1 && Ladder.Castle(Ladder.Steps)==3,"zamek na karcie rośnie do końca");
    }
    // Zwykły mecz i pojedynek nie wiedzą o drabinie.
    static void Plain()
    {
        var b=At(0);
        var old=new Battle(UnitStats.Defaults(),four:true,races:new[]{ Race.Humans,Race.Fungi,Race.Stones,Race.Undead },level:Level.Medium);
        for(int i=0;i<30*60;i++) { b.Step(1/30f); old.Step(1/30f); }
        Need(b.step==0 && b.units.Count==old.units.Count && b.hp[0]==old.hp[0] && b.economies[2].Earned==old.economies[2].Earned,"stopień zero to zwykły mecz");
        var plain=new Battle(UnitStats.Defaults(),Opening.Army);
        var duel=new Battle(UnitStats.Defaults(),Opening.Army,step:Ladder.Steps);
        Need(duel.step==0 && duel.economies[1].Gold==plain.economies[1].Gold && duel.economies[0].Cost(Upgrade.Market)==old.economies[0].Cost(Upgrade.Market),"pojedynek bez drabiny");
        Need(new Battle(UnitStats.Defaults(),Opening.Army,arena:new Arena(),step:Ladder.Steps).step==0,"samouczek bez drabiny");
    }
    static void Rests()
    {
        for(int s=1;s<=Ladder.Steps;s++) Need(Ladder.Rest(s,Land.Rift)<Ladder.Rest(s,Land.Crossroads),"na szybkiej mapie krótsze przerwy, stopień "+s);
        foreach(var land in new[]{ Land.Crossroads,Land.Rift }) for(int s=1;s<=Ladder.Steps;s++)
        {
            var b=At(s,Race.Humans,land);
            b.autoWaves=false;
            b.ClearUnits();
            for(int i=0;i<300;i++) b.economies[1].PayIncome();
            int rest=Ladder.Rest(s,land);
            b.Step(rest-1); Need(b.commanders[1].LastTime==0,"rywal czeka do końca przerwy na stopniu "+s);
            b.Step(1); Need(b.commanders[1].LastTime==rest,"rywal kupuje po przerwie na stopniu "+s);
            b.Step(1); Need(b.commanders[1].LastTime==rest,"i znów czeka na stopniu "+s);
        }
    }
    // Każda zasada działa od swojego stopnia, tylko na właściwą stronę i także po zagraniu od nowa.
    static void Rules()
    {
        void Both(Hurdle h,Action<Battle,Battle> check)
        {
            Battle without=At(First(h)-1), with=At(First(h));
            check(without,with);
            with.Step(2); without.Step(2);
            with.Reset(); without.Reset();
            check(without,with);
        }
        Both(Hurdle.Prices,(a,b)=>
        {
            foreach(var item in new[]{ Upgrade.Market,Upgrade.Barracks,Upgrade.Melee,Upgrade.Walls })
            {
                int cheap=a.economies[0].Cost(item), dear=b.economies[0].Cost(item);
                Need(dear>cheap && Math.Abs(dear*100-cheap*(100+Ladder.Markup))<=250 && dear%5==0,"droższe ulepszenie "+item);
                Need(a.economies[2].Cost(item)==b.economies[2].Cost(item),"rywal płaci po staremu za "+item);
            }
            Need(b.economies[0].SkillPrice>a.economies[0].SkillPrice && b.Price(0,Aid.Guards)==a.Price(0,Aid.Guards),"droższe umiejętności, posiłki po staremu");
        });
        Both(Hurdle.Gold,(a,b)=>
        {
            Need(b.economies[0].Gold==a.economies[0].Gold && b.economies[0].Gold==Economy.StartGold,"gracz zaczyna ze zwykłym złotem");
            for(int t=1;t<4;t++) Need(b.economies[t].Gold==a.economies[t].Gold+Economy.StartGold*Ladder.Dowry/100 && b.economies[t].Earned==a.economies[t].Earned,"rywal zaczyna bogatszy "+t);
        });
        Fighter Of(Battle x,int t) => x.units.Find(u=>u.team==t && u.kind==0);
        Both(Hurdle.Army,(a,b)=>
        {
            Need(Of(b,0).stats.maxHp==Of(a,0).stats.maxHp && Of(b,0).stats.damage==Of(a,0).stats.damage,"wojsko gracza bez zmian");
            for(int t=1;t<4;t++) Need(Of(b,t).stats.maxHp>Of(a,t).stats.maxHp && Of(b,t).hp==Of(b,t).stats.maxHp && Of(b,t).stats.damage>Of(a,t).stats.damage,"silniejsze wojsko rywala "+t);
        });
        // Kilka upustów i podwyżek naraz dalej daje pełne piątki.
        var pact=At(Ladder.Steps,Race.Demons);
        int full=pact.economies[0].Cost(Upgrade.Market);
        Need(pact.Choose(0,Perk.Pact) && pact.economies[0].Cost(Upgrade.Market)<full && pact.economies[0].Cost(Upgrade.Market)%5==0,"pakt krwi obniża także droższe ceny");
    }
    // Do ostatnich koszar: strona bez zamku gra dalej, ale tylko tym, co jej zostało.
    static void Holdout()
    {
        int step=First(Hurdle.Barracks);
        void Break(Battle b,int t,int l) => b.HitGate((t+1)%4,b.Slot(t,l),9999);
        void Raze(Battle b,int t) { b.hp[t]=1; b.shots.Add(new Shot { team=(t+1)%4,x=b.HomeX(t),z=b.HomeZ(t),tx=b.HomeX(t),tz=b.HomeZ(t),slot=b.Slot(t,1),damage=9999,speed=18,type=new MediumDamage() }); b.Step(1/30f); }
        int Men(Battle b,int t,int l) => b.units.Count(u=>u.team==t && u.lane==l);
        void Quiet(Battle b) { foreach(var c in b.commanders) if(c!=null) c.pause=9999; b.ClearUnits(); }

        // Stopień niżej i zwykły mecz: zamek pada razem ze stroną.
        foreach(int low in new[]{ 0,step-1 })
        {
            var old=At(low);
            Quiet(old); Raze(old,1);
            Need(old.hp[1]==0 && !old.Alive(1) && old.Standing(1)==0 && old.Fell(1)>0 && !old.Ended,"bez zasady strona odpada z zamkiem, stopień "+low);
            Raze(old,0); Need(old.Ended && old.Outcome=="Porażka","bez zasady utrata zamku kończy mecz, stopień "+low);
        }

        var b=At(step);
        Quiet(b);
        foreach(var e in b.economies) e.Aid(5000);
        Break(b,1,0); b.Step(1/30f); b.ClearUnits(); Raze(b,1);
        Need(b.hp[1]==0 && b.Alive(1) && b.Standing(1)==2 && b.Fell(1)==0 && b.Razed(1)>0 && !b.Ended,"rywal bez zamku gra dalej");
        b.ClearUnits(); b.Step(12);
        Need(Men(b,1,0)==0 && Men(b,1,1)>0 && Men(b,1,2)>0,"fale wychodzą tylko ze stojących koszar");
        // Zamku nic nie przywraca, a reszta gospodarki działa.
        int walls=b.gateHp[b.Slot(1,1)], gold=b.economies[1].Gold;
        Need(!b.CanAid(1,Aid.Castle) && b.Buy(1,Upgrade.Walls) && b.hp[1]==0 && b.gateHp[b.Slot(1,1)]>walls && b.gateHp[b.Slot(1,0)]==0,"mury wzmacniają koszary, ale nie wracają zamku");
        Need(b.CanAid(1,Aid.Guards) && b.CanSummon(1,1) && !b.CanWard(1),"posiłki i bohater zostają, zaklęcie zamku nie");
        b.Step(2); Need(b.economies[1].Gold>gold-b.economies[1].Cost(Upgrade.Walls)-500 && b.economies[1].Earned>0,"złoto dalej płynie");
        // Kto przyszedł pod zburzony zamek, idzie do najbliższych stojących koszar i je burzy.
        b.ClearUnits();
        var lad=new Fighter { id=9001,team=0,race=Race.Humans,kind=2,stats=b.stats[2],hp=9999,lane=0,dest=1,entry=0,x=b.HomeX(1)+1,z=b.HomeZ(1)-1,attacker=0 };
        b.autoWaves=false; b.units.Add(lad);
        b.gateHp[b.Slot(1,1)]=b.gateHp[b.Slot(1,2)]=60;
        int left=2;
        for(int i=0;i<300 && b.Alive(1);i++) { b.Step(1); lad.hp=9999; left=Math.Min(left,b.Standing(1)); b.units.RemoveAll(u=>u!=lad); }
        Need(!b.Alive(1),$"wojsko spod zburzonego zamku burzy resztę koszar, zostało {left}, cel {lad.dest}/{lad.entry}, miejsce {lad.x:0.0} {lad.z:0.0}, stan {lad.state}");
        Need(b.Standing(1)==0 && b.Fell(1)>b.Razed(1) && b.units.TrueForAll(u=>u.team!=1) && !b.Ended,"po ostatnich koszarach strona odpada");
        b.Step(3); Need(lad.dest!=1,"a wojsko idzie do następnego rywala");

        // Gracz bez zamku może jeszcze wygrać, a miejsce liczy się od utraty ostatnich koszar.
        var hero=At(step);
        Quiet(hero); hero.Choose(0,Perk.Order); hero.autoWaves=false;
        Raze(hero,0); Need(!hero.Ended && hero.Alive(0),"gracz bez zamku gra dalej");
        for(int t=1;t<4;t++) { for(int l=0;l<3;l++) Break(hero,t,l); hero.Step(1/30f); hero.ClearUnits(); Raze(hero,t); }
        Need(hero.Ended && hero.Outcome=="Zwycięstwo" && Glory.Place(hero)==1 && Scores.Place(hero,0)==1,"wygrana bez zamku");
        var record=Scores.Of(hero,Scores.Game,"x",new DateTime(2026,12,27,12,0,0,DateTimeKind.Utc),0);
        Need(Scores.Sane(record) && record.seats[0].castle==0 && record.seats[0].place==1,"wygrana bez zamku jest prawidłowym zapisem");
        record.step=step-1; Need(!Scores.Sane(record),"ale nie na niższym stopniu");
        var lost=At(step);
        Quiet(lost); lost.autoWaves=false;
        Raze(lost,0); lost.Step(5); for(int l=0;l<3;l++) { Need(!lost.Ended,"przed ostatnimi koszarami mecz trwa"); Break(lost,0,l); lost.Step(1/30f); lost.ClearUnits(); }
        Need(lost.Ended && lost.Outcome=="Porażka" && Glory.Place(lost)==4 && lost.Fell(0)>lost.Razed(0)+4,"porażka po utracie ostatnich koszar");

        // Superbroń może dobić stronę bez zamku.
        var shot=At(step);
        Quiet(shot); shot.Choose(0,Perk.Order); shot.autoWaves=false; shot.economies[0].Aid(9000); Break(shot,2,0); Break(shot,2,1); shot.Step(1/30f); shot.ClearUnits(); Raze(shot,2);
        shot.elapsed=Battle.WeaponStart; for(int i=0;i<Battle.WeaponStart;i++) shot.Step(1);
        shot.gateHp[shot.Slot(2,2)]=shot.BarracksMax(2)/3;
        Need(shot.Alive(2) && shot.Fatal(2) && shot.CanFire(0,2) && shot.Fire(0,2),"superbroń celuje w koszary strony bez zamku");
        for(int i=0;i<Battle.WeaponFlight+1;i++) shot.Step(1);
        Need(!shot.Alive(2),"i burzy ostatnie");

        // Trzęsienie na Rozdarciu nie odbiera ostatnich koszar, tak jak zwykle nie dobija zamku.
        var rift=At(step,Race.Humans,Land.Rift);
        Quiet(rift); rift.autoWaves=false; Break(rift,2,0); Break(rift,2,1); rift.Step(1/30f); rift.ClearUnits(); Raze(rift,2);
        int last=rift.BarracksMax(2)/8;
        rift.gateHp[rift.Slot(2,2)]=last;
        for(int i=0;i<200;i++) { rift.Step(1); rift.ClearUnits(); }
        Need(rift.Quakes>2 && rift.Alive(2) && rift.gateHp[rift.Slot(2,2)]<last,"ziemia uszkadza, ale nie burzy ostatnich koszar");

        // Zamek i koszary Ludu Grzybni same nie odrastają, gdy zamek już padł, a stojące koszary dalej się goją.
        var moss=new Battle(UnitStats.Defaults(),four:true,races:new[]{ Race.Humans,Race.Fungi,Race.Stones,Race.Undead },level:Level.Medium,step:step);
        Quiet(moss); moss.autoWaves=false; Break(moss,1,0); moss.Step(1/30f); moss.ClearUnits(); Raze(moss,1);
        moss.gateHp[moss.Slot(1,1)]=moss.BarracksMax(1)/2;
        for(int i=0;i<150;i++) { moss.Step(1); moss.ClearUnits(); }
        Need(moss.hp[1]==0 && moss.gateHp[moss.Slot(1,0)]==0 && moss.RegrowLeft(moss.Slot(1,0))<0 && moss.gateHp[moss.Slot(1,1)]>moss.BarracksMax(1)/2,"grzybnia goi koszary, ale nie odbudowuje zamku");
    }
    // Każda rasa na każdej mapie zaczyna najwyższy stopień i gra minutę.
    static void Everyone()
    {
        foreach(var race in Races.All)
        {
            var b=At(Ladder.Steps,race,(Land)((int)race%Enum.GetValues(typeof(Land)).Length),(int)race%4);
            Need(b.Choose(0,Races.Pick(race,Perk.Order)),"perk "+race);
            for(int i=0;i<60;i++) b.Step(1);
            Need(b.step==Ladder.Steps && !b.Ended && b.hp[0]>0,"początek najwyższego stopnia: "+race);
        }
    }
    static void Progress()
    {
        var s=new Glory.Save();
        Need(Glory.Top(s)==0 && Glory.Open(s)==1 && Races.All.All(r=>Glory.Won(s,r)==0),"na początku otwarty jest pierwszy stopień");
        Need(!Glory.Climb(s,Race.Moon,2) && !Glory.Climb(s,Race.Moon,0) && Glory.Won(s,Race.Moon)==0,"stopnia nie da się przeskoczyć");
        Need(Glory.Climb(s,Race.Moon,1) && Glory.Won(s,Race.Moon)==1 && Glory.Open(s)==2,"wygrana otwiera następny");
        Need(!Glory.Climb(s,Race.Moon,1) && Glory.Top(s)==1,"drugi raz nic nie dochodzi");
        // Drabina jest wspólna: następny stopień można wygrać inną rasą, a odznaka każdej rasy rośnie osobno.
        Need(Glory.Climb(s,Race.Humans,2) && Glory.Won(s,Race.Humans)==2 && Glory.Won(s,Race.Moon)==1 && Glory.Open(s)==3,"następny stopień inną rasą");
        Need(!Glory.Climb(s,Race.Moon,2) && Glory.Won(s,Race.Moon)==2 && Glory.Open(s)==3,"odznaka drugiej rasy bez nowego stopnia");
        Need(!Glory.Climb(s,Race.Humans,1) && Glory.Won(s,Race.Humans)==2,"niższy stopień nie obniża odznaki");
        for(int i=3;i<=Ladder.Steps;i++) Need(Glory.Climb(s,(Race)(i%Races.Count),i),"stopień "+i);
        Need(!Glory.Climb(s,Race.Moon,Ladder.Steps+1) && Glory.Top(s)==Ladder.Steps && Glory.Open(s)==Ladder.Steps,"szczyt drabiny");
        // Mecz i nagroda: wygrana i przegrana niczego nie odbierają.
        int glory=s.glory;
        Glory.Finish(s,4,10);
        Need(s.glory==glory+Glory.Places[3] && Glory.Top(s)==Ladder.Steps,"przegrana niczego nie odbiera");
        s.ladder[(int)Race.Moon]=99; s.ladder[0]=-5;
        Need(Glory.Won(s,Race.Moon)==Ladder.Steps && Glory.Won(s,Race.Humans)==0,"zepsuty zapis nie wychodzi poza drabinę");
    }
    // Rozdanie: każda mapa i każda rasa kiedyś wypada, a karty zależą tylko od zapisu.
    static void Deals()
    {
        var dice=new Random(7);
        var s=new Glory.Save();
        int lands=Enum.GetValues(typeof(Land)).Length, before=-1;
        Need(!Glory.Dealt(s) && Glory.Cards(s,Ladder.Steps).Count==0,"nowy zapis czeka na rozdanie");
        var maps=new int[lands]; var races=new int[Races.Count];
        var last=new int[0];
        for(int n=0;n<600;n++)
        {
            Glory.Deal(s,dice);
            Need(Glory.Dealt(s) && s.hand.Count==Ladder.Hand,"pełne rozdanie");
            Need(s.ground!=before && !s.hand.Any(last.Contains),"inna mapa i inne karty niż przed chwilą");
            before=s.ground; last=s.hand.ToArray();
            maps[s.ground]++; foreach(int r in s.hand) races[r]++;
            for(int step=1;step<=Ladder.Steps;step++)
            {
                var cards=Glory.Cards(s,step);
                Need(cards.Count==Ladder.Cards(step) && cards.Distinct().Count()==cards.Count,"tyle kart, ile mówi stopień "+step);
                for(int i=0;i<cards.Count;i++) Need((int)cards[i]==s.hand[i],"mniej kart to początek tej samej ręki");
            }
        }
        Need(maps.Min()>50 && maps.Max()<125 && races.Min()>100 && races.Max()<200,"każda mapa i każda rasa wypada podobnie często");
        // Zepsuty zapis i rasa, której gracz już nie ma, dają nowe rozdanie zamiast błędu.
        s.hand[1]=s.hand[0]; Need(!Glory.Dealt(s),"dwie takie same karty");
        s.hand[1]=99; Need(!Glory.Dealt(s),"nieznana rasa");
        Glory.Deal(s,dice); s.ground=lands; Need(!Glory.Dealt(s),"nieznana mapa");
        Glory.Deal(s,dice); Need(Glory.Dealt(s),"rozdanie naprawia zapis");
        bool every=Glory.EveryRace;
        Glory.EveryRace=false;
        try
        {
            for(int n=0;n<40;n++) { Glory.Deal(s,dice); Need(Glory.Dealt(s) && s.hand.All(r=>s.Has((Race)r)),"tylko rasy gracza, nawet gdy ma ich trzy"); }
            s.gifts.Add((int)Race.Moon); s.gifts.Add((int)Race.Net);
            for(int n=0;n<40;n++) { last=s.hand.ToArray(); Glory.Deal(s,dice); Need(s.hand.Count(r=>!last.Contains(r))==2,"najpierw rasy, których nie było"); }
        }
        finally { Glory.EveryRace=every; }
    }
    static void Records()
    {
        var b=At(4);
        b.Choose(0,Perk.Order);
        var m=Scores.Of(b,Scores.Game,"x",new DateTime(2026,12,27,12,0,0,DateTimeKind.Utc),0);
        Need(m.step==4 && Scores.Sane(m) && Scores.Of(At(0),Scores.Game,"x",DateTime.UtcNow,0).step==0,"stopień jest w zapisie meczu");
        m.step=Ladder.Steps+1; Need(!Scores.Sane(m),"nieznany stopień");
        m.step=-1; Need(!Scores.Sane(m),"ujemny stopień");
    }
}
