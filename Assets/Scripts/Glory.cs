using System;
using System.Collections.Generic;

// Chwała: stała waluta gracza. Wszystkie liczby i lista ras na start leżą na początku tego pliku.
// Są propozycją do sprawdzenia w testach. Siły wojska w meczu nic stąd nie zmienia.
public static class Glory
{
    // ── Skąd się bierze ─────────────────────────────────────────────────
    // Za mecz czterech stron: miejsca od pierwszego do czwartego. Pojedynki i swobodne testy nie płacą.
    public static readonly int[] Places={ 100,60,40,25 };
    // Premia za wygraną. Codziennie dochodzi jedna, a niewykorzystane czekają, najwyżej tyle naraz. Wygrana zużywa jedną.
    public const int DailyWin=100, DailyLimit=3;
    // Pierwsze pokonanie złoczyńcy w rozdziale kampanii, dowolną rasą. Jednorazowo.
    public const int Chapter=500;

    // ── Rasy ────────────────────────────────────────────────────────────
    // Rasy dostępne od początku. Pozostałe odblokowuje Chwała albo kampania.
    public static readonly Race[] Starting={ Race.Humans,Race.Fungi,Race.Stones };
    public static int Price(Race race) => 2500;

    // ── Zapis ───────────────────────────────────────────────────────────
    [Serializable] public sealed class Bought { public int race, paid; }
    [Serializable]
    public sealed class Save
    {
        public int version=1;
        public int glory, matches, wins;
        // Dzień ostatniej wizyty i premie, które czekają na wygraną.
        public int day, bonuses;
        public List<Bought> bought=new List<Bought>();
        // Rasy otrzymane z kampanii i nagrodzone rozdziały.
        public List<int> gifts=new List<int>();
        public List<string> chapters=new List<string>();
        // Bohaterowie: kupieni, wybrani (najwyżej jeden na rasę) i wypożyczony na jeden mecz. trying mówi, czy gracz chce nim zagrać.
        public List<string> heroes=new List<string>(), picks=new List<string>();
        public string rented="";
        public bool trying;

        public bool Has(Race race) => Array.IndexOf(Starting,race)>=0 || gifts.Contains((int)race) || bought.Exists(x=>x.race==(int)race);
    }

    public static int Day(DateTime time) => (int)(time.Date-new DateTime(2020,1,1)).TotalDays;
    // Dolicza premie za dni od ostatniej wizyty. Cofnięty zegar niczego nie daje i niczego nie blokuje.
    public static void Visit(Save s,int today)
    {
        if(s.day==0) s.bonuses=1;
        else if(today>s.day) s.bonuses=(int)Math.Min(DailyLimit,(long)s.bonuses+today-s.day);
        s.day=today;
    }

    // ── Mecz ────────────────────────────────────────────────────────────
    // Miejsce gracza: każdy rywal, który przetrwał dłużej, jest wyżej. Upadek wszystkich naraz to drugie miejsce.
    public static int Place(Battle b)
    {
        if(b.hp[0]>0) return 1;
        int alive=0;
        for(int t=1;t<b.Sides;t++) if(b.hp[t]>0) alive++;
        return 1+Math.Max(1,alive);
    }
    public static bool Pays(Battle b) => b.four && b.arena==null;
    public sealed class Result { public int place, prize, bonus; public int Total => prize+bonus; }
    public static Result Finish(Save s,int place,int today)
    {
        Visit(s,today);
        var r=new Result { place=place,prize=Places[place-1] };
        s.matches++;
        if(place==1)
        {
            s.wins++;
            if(s.bonuses>0) { s.bonuses--; r.bonus=DailyWin; }
        }
        s.glory+=r.Total;
        return r;
    }

    // ── Sklep ───────────────────────────────────────────────────────────
    // Bezcielesnych nie da się kupić: to nagroda za ukończenie kampanii.
    public static bool Sold(Race race) => race!=Race.Bodiless;
    public static bool CanBuy(Save s,Race race) => Sold(race) && !s.Has(race) && s.glory>=Price(race);
    public static bool Buy(Save s,Race race)
    {
        if(!CanBuy(s,race)) return false;
        int price=Price(race);
        s.glory-=price;
        s.bought.Add(new Bought { race=(int)race,paid=price });
        return true;
    }

    // ── Bohaterowie ─────────────────────────────────────────────────────
    // Cena i spis są w Champions. Bohatera można kupić albo wypożyczyć tylko dla odblokowanej rasy.
    public static bool HasHero(Save s,Champion c) => c.Free || s.heroes.Contains(c.id);
    public static bool CanBuyHero(Save s,Champion c) => s.Has(c.race) && !HasHero(s,c) && s.glory>=c.price;
    public static bool BuyHero(Save s,Champion c)
    {
        if(!CanBuyHero(s,c)) return false;
        s.glory-=c.price;
        s.heroes.Add(c.id);
        if(s.rented==c.id) Return(s);
        Choose(s,c);
        return true;
    }
    // Naraz czeka najwyżej jeden wypożyczony bohater.
    public static bool CanRent(Save s,Champion c) => s.Has(c.race) && !HasHero(s,c) && s.rented=="";
    public static bool Rent(Save s,Champion c)
    {
        if(!CanRent(s,c)) return false;
        s.rented=c.id;
        s.trying=true;
        return true;
    }
    // Koniec wypożyczenia. Wraca bohater wybrany wcześniej.
    public static void Return(Save s) { s.rented=""; s.trying=false; }
    public static bool Choose(Save s,Champion c)
    {
        if(s.rented==c.id) { s.trying=true; return true; }
        if(!HasHero(s,c)) return false;
        s.picks.RemoveAll(id=>{ var old=Champions.Find(id); return old==null || old.race==c.race; });
        s.picks.Add(c.id);
        if(Champions.Find(s.rented)?.race==c.race) s.trying=false;
        return true;
    }
    // Kim gracz zagra tą rasą.
    public static Champion HeroOf(Save s,Race race)
    {
        var rented=s.trying ? Champions.Find(s.rented) : null;
        if(rented!=null && rented.race==race) return rented;
        foreach(var id in s.picks) { var c=Champions.Find(id); if(c!=null && c.race==race && HasHero(s,c)) return c; }
        return Champions.Default(race);
    }

    // ── Kampania ────────────────────────────────────────────────────────
    // Przenosi postęp kampanii: rasa zdobyta tam działa też w Last Stand, a za kupioną wcześniej wraca zapłacona Chwała.
    public sealed class News { public Race? race; public int glory; }
    public static List<News> Sync(Save s,Campaign.Book book)
    {
        var news=new List<News>();
        foreach(var race in Races.All)
        {
            if(!book.Of(race).unlocked || s.gifts.Contains((int)race)) continue;
            bool had=s.Has(race);
            var paid=s.bought.Find(x=>x.race==(int)race);
            s.gifts.Add((int)race);
            if(paid!=null) { s.bought.Remove(paid); s.glory+=paid.paid; }
            if(!had || paid!=null) news.Add(new News { race=race,glory=paid?.paid ?? 0 });
        }
        const string first="rozdzial-1";
        if(book.Count(x=>x.wins)>0 && !s.chapters.Contains(first))
        {
            s.chapters.Add(first);
            s.glory+=Chapter;
            news.Add(new News { glory=Chapter });
        }
        return news;
    }
}
