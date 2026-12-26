using System;

// Testy Chwały i sklepu. Uruchamia je BattleChecks razem z resztą.
public static class GloryChecks
{
    static void Need(bool ok,string what) { if(!ok) throw new InvalidOperationException("Chwała: "+what); }

    public static void Run()
    {
        Matches();
        Days();
        Shop();
        Story();
        Heroes();
        Advert();
    }
    static void Matches()
    {
        var b=new Battle(UnitStats.Defaults(),four:true);
        int Place(int mine,int a,int c,int d) { b.hp[0]=mine; b.hp[1]=a; b.hp[2]=c; b.hp[3]=d; Need(b.Ended,"mecz skończony"); return Glory.Place(b); }
        Need(Glory.Pays(b),"mecz czterech stron płaci");
        Need(Place(1,0,0,0)==1 && Place(0,9,0,0)==2 && Place(0,0,9,9)==3 && Place(0,9,9,9)==4,"miejsca");
        Need(Place(0,0,0,0)==2,"remis to drugie miejsce");
        Need(!Glory.Pays(new Battle(UnitStats.Defaults(),Opening.Army)) && !Glory.Pays(new Battle(UnitStats.Defaults())),"pojedynek i testy nie płacą");
        Need(!Glory.Pays(Lesson.Start(UnitStats.Defaults())),"samouczek nie płaci");
        Need(!Glory.Pays(Campaign.Start(UnitStats.Defaults(),Race.Humans,new Campaign.Save(),Campaign.Missions[0],Level.Medium)),"misja nie płaci");
        Need(Glory.Places.Length==4,"nagroda dla każdego miejsca");
        for(int i=1;i<4;i++) Need(Glory.Places[i]>0 && Glory.Places[i]<Glory.Places[i-1],"wyższe miejsce płaci więcej");
        for(int place=1;place<=4;place++)
        {
            var s=new Glory.Save { day=10 };
            var r=Glory.Finish(s,place,10);
            Need(r.place==place && r.bonus==0 && s.glory==Glory.Places[place-1] && s.matches==1 && s.wins==(place==1?1:0),"nagroda za miejsce "+place);
        }
    }
    static void Days()
    {
        var s=new Glory.Save();
        Need(Glory.Finish(s,3,100).bonus==0 && s.bonuses==1,"porażka nie zużywa premii");
        Need(Glory.Finish(s,1,100).bonus==Glory.DailyWin && Glory.Finish(s,1,100).bonus==0,"jedna premia pierwszego dnia");
        Glory.Visit(s,101); Glory.Visit(s,101); Need(s.bonuses==1,"kolejny dzień daje jedną premię");
        Glory.Visit(s,130); Need(s.bonuses==Glory.DailyLimit,"premie zbierają się do limitu");
        for(int i=0;i<Glory.DailyLimit;i++) Need(Glory.Finish(s,1,130).bonus==Glory.DailyWin,"każda wygrana bierze jedną premię");
        Need(Glory.Finish(s,1,130).bonus==0,"premie się skończyły");
        Glory.Visit(s,90); Need(s.bonuses==0,"cofnięty zegar nic nie daje");
        Glory.Visit(s,91); Need(s.bonuses==1,"cofnięty zegar nic nie blokuje");
        Need(Glory.Day(new DateTime(2026,12,31,23,59,0))+1==Glory.Day(new DateTime(2027,1,1,0,1,0)),"doba zmienia się o północy");
    }
    static void Shop()
    {
        var s=new Glory.Save();
        Need(s.Has(Race.Humans),"ludzie od początku");
        foreach(var race in Races.All)
        {
            bool free=Array.IndexOf(Glory.Starting,race)>=0;
            Need(s.Has(race)==free && Glory.Price(race)>0,"stan początkowy "+race);
            s.glory=Glory.Price(race)-1;
            Need(!Glory.Buy(s,race) && s.glory==Glory.Price(race)-1,"za mało Chwały");
            s.glory=Glory.Price(race)+7;
            if(!Glory.Sold(race)) { Need(!Glory.Buy(s,race) && !s.Has(race),"nagroda z kampanii nie jest na sprzedaż"); continue; }
            Need(Glory.Buy(s,race)==!free && s.Has(race) && s.glory==(free?Glory.Price(race)+7:7),"zakup "+race);
            s.glory=99999; Need(!Glory.Buy(s,race) && s.glory==99999,"drugi raz się nie kupi");
        }
    }
    static void Heroes()
    {
        foreach(var race in Races.All)
        {
            Need(Champions.Of(race).FindAll(c=>c.Free).Count==1,"jeden darmowy bohater: "+race);
            Need(Glory.HeroOf(new Glory.Save(),race)==Champions.Default(race),"na początku gra darmowy: "+race);
        }
        for(int i=0;i<Champions.All.Count;i++) Need(Champions.All.FindIndex(c=>c.id==Champions.All[i].id)==i,"id bohatera się nie powtarza");
        // Bohaterowie na próbę istnieją tylko w tym teście.
        var a=new Champion { id="proba-a",race=Race.Humans,name="A",stats=new UnitStats { label="A",maxHp=100,damage=10,moveSpeed=2,attackInterval=1,range=2,detection=6 },growHp=7,growDamage=3 };
        var c2=new Champion { id="proba-b",race=Race.Humans,name="B" };
        var far=new Champion { id="proba-c",race=Race.Demons,name="C" };
        var mine=new[]{ a,c2,far };
        Champions.All.AddRange(mine);
        try
        {
            var free=Champions.Default(Race.Humans);
            var s=new Glory.Save { glory=a.price-1 };
            Need(a.price==1000 && !Glory.BuyHero(s,a) && !Glory.Choose(s,a) && s.glory==a.price-1,"za mało na bohatera");
            Need(!Glory.BuyHero(new Glory.Save { glory=9999 },far) && !Glory.Rent(new Glory.Save(),far),"bohater zablokowanej rasy czeka na rasę");
            s.glory=a.price+5;
            Need(Glory.BuyHero(s,a) && s.glory==5 && Glory.HeroOf(s,Race.Humans)==a,"kupiony od razu wybrany");
            s.glory=9999; Need(!Glory.BuyHero(s,a) && !Glory.BuyHero(s,free) && !Glory.Rent(s,a) && s.glory==9999,"kupionego i darmowego nie kupuje się drugi raz");
            Need(Glory.Choose(s,free) && Glory.HeroOf(s,Race.Humans)==free && Glory.Choose(s,a) && s.picks.Count==1,"wybór bohatera");
            Need(Glory.HeroOf(s,Race.Fungi)==Champions.Default(Race.Fungi),"wybór dotyczy jednej rasy");
            // Wypożyczenie: jeden naraz, można odłożyć, a po meczu wraca poprzedni.
            Need(Glory.Rent(s,c2) && Glory.HeroOf(s,Race.Humans)==c2 && s.glory==9999,"wypożyczony gra i nic nie kosztuje");
            s.gifts.Add((int)Race.Demons); Need(!Glory.Rent(s,far),"jedno wypożyczenie naraz");
            Need(Glory.Choose(s,free) && Glory.HeroOf(s,Race.Humans)==free && s.rented==c2.id,"wypożyczony może poczekać");
            Need(Glory.Choose(s,c2) && Glory.HeroOf(s,Race.Humans)==c2,"powrót do wypożyczonego");
            Glory.Return(s); Need(Glory.HeroOf(s,Race.Humans)==free && !Glory.Choose(s,c2),"po meczu wraca poprzedni");
            Need(Glory.Rent(s,c2) && Glory.BuyHero(s,c2) && s.rented=="" && Glory.HeroOf(s,Race.Humans)==c2,"zakup wypożyczonego");
            // Bohater w bitwie: tylko po stronie gracza, z własnymi liczbami, które nie psują wzorca.
            var b=new Battle(UnitStats.Defaults(),four:true,races:new Race[4],champion:a);
            Need(b.heroes[0].Stats.maxHp==100 && b.heroes[1].Stats.maxHp==new Hero().Stats.maxHp && b.champion==a,"własne liczby tylko u gracza");
            b.heroes[0].Rise(); Need(b.heroes[0].Stats.maxHp==107 && b.heroes[0].Stats.damage==13 && a.stats.maxHp==100,"poziomy nie zmieniają wzorca");
            b.Reset(); Need(b.heroes[0].Stats.maxHp==100 && b.heroes[0].Level==1,"nowy mecz od początku");
            Need(new Battle(UnitStats.Defaults(),four:true,races:new Race[4],champion:c2).heroes[0].Stats.maxHp==new Hero().Stats.maxHp,"bez własnych liczb bije jak darmowy");
        }
        finally { foreach(var x in mine) Champions.All.Remove(x); }
        // Bohater wycofany z gry nie psuje zapisu.
        var old=new Glory.Save { rented="nie-ma",trying=true }; old.heroes.Add("nie-ma"); old.picks.Add("nie-ma");
        Need(Glory.HeroOf(old,Race.Humans)==Champions.Default(Race.Humans),"nieznany bohater");
    }
    static void Advert()
    {
        int prizes=0;
        Ads.Show(10,()=>prizes++);
        Need(Ads.Open && !Ads.Claim(10+Ads.Seconds-.1f) && prizes==0,"nagroda dopiero po reklamie");
        Need(Ads.Claim(10+Ads.Seconds) && prizes==1 && !Ads.Open && !Ads.Claim(99) && prizes==1,"jedna nagroda za reklamę");
        Ads.Show(20,()=>prizes++); Ads.Cancel(); Need(!Ads.Open && !Ads.Claim(99) && prizes==1,"rezygnacja bez nagrody");
    }
    static void Story()
    {
        var s=new Glory.Save(); var book=new Campaign.Book();
        Need(Glory.Sync(s,book).Count==0 && s.glory==0,"świeża kampania nic nie daje");
        // Demony kupione wcześniej, potem zdobyte w kampanii: wraca cena z dnia zakupu.
        s.bought.Add(new Glory.Bought { race=(int)Race.Demons,paid=1234 });
        book.Of(Race.Demons).unlocked=true; book.Of(Race.Fungi).unlocked=true;
        var news=Glory.Sync(s,book);
        Need(news.Count==1 && news[0].race==Race.Demons && news[0].glory==1234 && s.glory==1234 && s.Has(Race.Demons),"zwrot za kupioną rasę");
        book.Of(Race.Undead).unlocked=true; news=Glory.Sync(s,book);
        Need(news.Count==1 && news[0].race==Race.Undead && news[0].glory==0 && s.glory==1234 && s.Has(Race.Undead),"rasa z kampanii za darmo");
        book.Of(Race.Humans).wins=1; news=Glory.Sync(s,book);
        Need(news.Count==1 && news[0].race==null && s.glory==1234+Glory.Chapter,"nagroda za rozdział");
        book.Of(Race.Fungi).wins=2; Need(Glory.Sync(s,book).Count==0 && s.glory==1234+Glory.Chapter,"rozdział płaci raz");
    }
}
