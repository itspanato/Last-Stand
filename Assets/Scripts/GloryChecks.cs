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
            Need(Glory.Buy(s,race)==!free && s.Has(race) && s.glory==(free?Glory.Price(race)+7:7),"zakup "+race);
            s.glory=99999; Need(!Glory.Buy(s,race) && s.glory==99999,"drugi raz się nie kupi");
        }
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
