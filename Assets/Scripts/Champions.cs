using System.Collections.Generic;

// Bohater do wyboru przed meczem. Darmowy bohater rasy ma puste pola: nazwę, twarz i opis bierze z Folk, a liczby z Hero.
public sealed class Champion
{
    public string id;
    public Race race;
    public int price=Champions.Price;
    // face to nazwa ikony i modelu bez numeru strony. weakness mówi, w czym jest gorszy od darmowego.
    public string name, face, tip, weakness;
    // Własne liczby i przyrost na poziom. Null zostawia liczby darmowego bohatera.
    public UnitStats stats;
    public int growHp, growDamage;
    public bool Free => price==0;
}

// Spis bohaterów. Nowy bohater to nowa linia na tej liście: sklep, wybór przed meczem i wypożyczanie działają od razu.
public static class Champions
{
    // Cena w Chwale.
    public const int Price=1000;
    public static readonly List<Champion> All=new List<Champion> {
        new Champion { id="ludzie",race=Race.Humans,price=0 },
        new Champion { id="grzyby",race=Race.Fungi,price=0 },
        new Champion { id="kamienie",race=Race.Stones,price=0 },
        // Azar i Nerga walczą w parze, więc razem są jednym wyborem.
        new Champion { id="demony",race=Race.Demons,price=0 },
        new Champion { id="nieumarli",race=Race.Undead,price=0 },
        new Champion { id="bogoroby",race=Race.Makers,price=0 },
        new Champion { id="roj",race=Race.Swarm,price=0 },
        new Champion { id="siec",race=Race.Net,price=0 },
        new Champion { id="lowcy",race=Race.Hunters,price=0 },
        new Champion { id="bezcielesni",race=Race.Bodiless,price=0 },
        new Champion { id="paladyni",race=Race.Paladins,price=0 },
        new Champion { id="mira",race=Race.Paladins,name="Siostra Mira",face="SiostraMira",
            tip="Walczy z dystansu. Jej Rozbłysk leczy o 24 HP najbardziej rannego sojusznika w pobliżu.",weakness="Nie leczy samej siebie, a w pojedynkę jest bardzo słaba.",
            stats=new UnitStats { label="Siostra Mira",maxHp=390,damage=27,moveSpeed=1.9f,attackInterval=.9f,range=5.4f,detection=6.6f,projectileSpeed=13 },growHp=98,growDamage=8 },
        new Champion { id="ksiezyc",race=Race.Moon,price=0 },
        new Champion { id="irian",race=Race.Moon,name="Irian, Łowca Zaćmień",face="Irian",
            tip="Co 12 sekund jego promień przeszywa do czterech wrogów. Pierwszy strzał ma gotowy od razu.",weakness="Nie oddaje many wojsku, więc w długiej bitwie pomaga mniej niż Nalia.",
            stats=new UnitStats { label="Irian",maxHp=340,damage=30,moveSpeed=1.95f,attackInterval=1.25f,range=6.8f,detection=8,projectileSpeed=16 },growHp=88,growDamage=9 },
    };
    public static List<Champion> Of(Race race) => All.FindAll(c=>c.race==race);
    public static Champion Default(Race race) => All.Find(c=>c.race==race && c.Free);
    public static Champion Find(string id) => string.IsNullOrEmpty(id) ? null : All.Find(c=>c.id==id);
}
