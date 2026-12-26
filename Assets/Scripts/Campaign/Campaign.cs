using System;
using System.Collections.Generic;

// Zasady trybu fabularnego. Wszystkie liczby do strojenia leżą na początku tego pliku.
// Tryb Last Stand nie korzysta z niczego, co jest tutaj.
public static class Campaign
{
    // ── Zegar złoczyńcy ─────────────────────────────────────────────────
    // Minuty bitwy na jedno podejście. Zegar stoi w menu, na mapie świata, na pauzie i w scenkach.
    public const int ClockMinutes=45;
    // Ile procent zdrowia i ataku zyskują wrogowie za każdą minutę po terminie.
    public const int GrowthPerMinute=8;
    // Wymuszony koniec podejścia, w minutach bitwy. 0 = gracz sam wybiera, kiedy się odrodzić. Przykład: 90.
    public const int ForcedMinutes=0;

    // ── Złoto i odrodzenie ──────────────────────────────────────────────
    // Procent nagrody za powtórkę wygranej misji i za przegraną.
    public const int RepeatShare=50, LossShare=20;
    // Złoto i ulepszenia zostają po odrodzeniu. Wracają do początku tylko mapa i zegar.
    public const bool KeepUpgrades=true;
    // Każde odrodzenie wzmacnia wrogów o tyle procent.
    public const int GrowthPerPrestige=8;
    // Punkty talentów za odrodzenie: podstawa, po jednym za tyle wygranych misji i premia za złoczyńcę.
    public const int PointsBase=1, MissionsPerPoint=3, PointsForVillain=3;
    // Bitwy kampanii starzeją się szybciej niż Last Stand, żeby trwały 4–6 minut.
    public static float Pace=.5f;
    // Wytrzymałość budynków obu stron w procentach.
    public static int Walls=280;

    // ── Misje ───────────────────────────────────────────────────────────
    public sealed class Mission
    {
        public string id, name, about, land;
        public int roads, gold, power;
        // Miejsce na planszy świata: ułamek szerokości i wysokości obrazka, od lewego górnego rogu.
        public float x, y;
        public float[] bends;
        public Opening style;
        public bool villain;
    }
    // Kolejność na liście to kolejność na ścieżce. id łączy misję z mapą (Resources/Kampania/<id>) i ze scenką.
    // power to siła wroga w procentach. Nazwy i opisy są tymczasowe, do czasu napisania historii.
    public static readonly Mission[] Missions={
        new Mission { id="pola-1",name="Stary trakt",about="Dwie drogi przez pola.",land="Pola",roads=2,gold=60,power=78,x=.110f,y=.70f,bends=new[]{ 1f,-1f },style=Opening.Market },
        new Mission { id="pola-2",name="Rozstaje",about="Wróg szybciej zbiera wojsko.",land="Pola",roads=2,gold=75,power=84,x=.205f,y=.42f,bends=new[]{ 3.5f,1.5f },style=Opening.Army },
        new Mission { id="pola-3",name="Sad nad rzeką",about="Ostatnie pola przed bagnami.",land="Pola",roads=2,gold=90,power=86,x=.300f,y=.68f,bends=new[]{ -1.5f,-4f },style=Opening.Research },
        new Mission { id="bagno-1",name="Grobla",about="Trzy drogi, trzy koszary.",land="Bagno",roads=3,gold=105,power=100,x=.400f,y=.40f,bends=new[]{ 1f,0f,-1f },style=Opening.Market },
        new Mission { id="bagno-2",name="Wioska rybaków",about="Wróg naciska od pierwszej fali.",land="Bagno",roads=3,gold=120,power=96,x=.495f,y=.70f,bends=new[]{ -1f,1.5f,1f },style=Opening.Army },
        new Mission { id="bagno-3",name="Zatopione ruiny",about="Za ruinami zaczynają się góry.",land="Bagno",roads=3,gold=135,power=92,x=.595f,y=.44f,bends=new[]{ 1.5f,-1.5f,-1.5f },style=Opening.Research },
        new Mission { id="gory-1",name="Kopalnia",about="Cztery drogi. Nie obronisz wszystkich naraz.",land="Gory",roads=4,gold=150,power=110,x=.690f,y=.70f,bends=new[]{ 1f,0f,0f,-1f },style=Opening.Market },
        new Mission { id="gory-2",name="Przełęcz",about="Ostatnia zapora przed twierdzą.",land="Gory",roads=4,gold=170,power=92,x=.785f,y=.42f,bends=new[]{ 0f,1f,1f,0f },style=Opening.Army },
        new Mission { id="gory-3",name="Twierdza",about="Zburz zamek, a złoczyńca wyjdzie z ruin.",land="Gory",roads=4,gold=300,power=104,x=.885f,y=.60f,bends=new[]{ 1f,-.5f,.5f,-1f },style=Opening.Research,villain=true },
    };
    // Poprawka siły rasy, gdy gra nią wróg: w grze na kilku drogach ludzie i nieumarli są trudniejsi od reszty.
    // Kolejność: ludzie, grzyby, kamienie, demony, nieumarli, Bogoroby.
    static readonly int[] foeEdge={ -8,0,0,0,-12,0,0,0,0,0,0,0 };
    // Zdrowie i atak złoczyńcy w procentach potwora z Last Stand.
    public const int VillainHealth=900, VillainAttack=160;
    // Dziś każda rasa idzie tą samą trasą, ale z innymi wrogami. Tu można jej dać własną.
    public static Mission[] Path(Race race) => Missions;
    public static Race Foe(Race mine,int mission)
    {
        // Trasy są zrównoważone dla pięciu pierwszych ras, więc Bogoroby i nowsze rasy na razie nie grają w nich wroga.
        var others=Array.FindAll(Races.All,r=>r!=mine && r<Race.Makers);
        return others[(mission+(int)mine)%others.Length];
    }

    // ── Ulepszenia za złoto ─────────────────────────────────────────────
    public sealed class Upgrade { public string id, name, effect, icon; public int[] costs; }
    static readonly int[] five={ 40,70,110,160,220 };
    public static readonly Upgrade[] Upgrades={
        new Upgrade { id="ostrza",name="Ostrza",effect="+5% ataku wojska",icon="Wrecz",costs=five },
        new Upgrade { id="zdrowie",name="Hart ducha",effect="+5% zdrowia wojska",icon="Leczenie",costs=five },
        new Upgrade { id="mury",name="Mury",effect="+8% zdrowia budynków",icon="Mury",costs=five },
        new Upgrade { id="skarbiec",name="Skarbiec",effect="+30 złota na start bitwy",icon="Zloto",costs=five },
        new Upgrade { id="handel",name="Handel",effect="+1 złota na sekundę bitwy",icon="Targ",costs=new[]{ 90,170,280 } },
        new Upgrade { id="bohater",name="Trening bohatera",effect="+8% siły bohatera",icon="Korona",costs=five },
    };

    // ── Drzewko talentów ────────────────────────────────────────────────
    // Trzy gałęzie, w każdej kolejne talenty wymagają poprzedniego.
    public sealed class Talent { public string id, name, effect; public int cost; }
    public static readonly string[] Branches={ "Wojna","Skarb","Czas" };
    public static readonly string[] BranchIcons={ "Wrecz","Zloto","Klepsydra" };
    public static readonly Talent[][] Talents={
        new[]{
            new Talent { id="weterani",name="Weterani",effect="+10% ataku i zdrowia wojska",cost=1 },
            new Talent { id="chorazy",name="Chorąży",effect="Bohater walczy od początku bitwy",cost=2 },
            new Talent { id="garnizon",name="Garnizon",effect="Koszary zaczynają od II poziomu",cost=3 } },
        new[]{
            new Talent { id="lupy",name="Łupy",effect="+25% złota za misje",cost=1 },
            new Talent { id="rabat",name="Dobre układy",effect="Ulepszenia tańsze o 20%",cost=2 },
            new Talent { id="krol",name="Królewski skarb",effect="Kolejne +50% złota za misje",cost=3 } },
        new[]{
            new Talent { id="szlak",name="Znany szlak",effect="Pierwsza misja od razu zaliczona",cost=1 },
            new Talent { id="zapas",name="Zapas czasu",effect="+8 minut do terminu",cost=2 },
            new Talent { id="skrot",name="Skrót przez pola",effect="Trzy pierwsze misje zaliczone",cost=3 } },
    };

    // ── Zapis ───────────────────────────────────────────────────────────
    // Osobny dla każdej rasy: własna mapa, zegar, złoto, ulepszenia i talenty.
    [Serializable]
    public sealed class Save
    {
        public bool unlocked;
        public float clock;
        public int gold, prestige, points, wins, lateWins, best;
        // Czy złoczyńca padł w tym podejściu.
        public bool slain;
        // id wygranych misji tego podejścia, obejrzanych scenek i poziomy ulepszeń w kolejności listy Upgrades.
        public List<string> done=new List<string>(), seen=new List<string>(), talents=new List<string>();
        public int[] levels=new int[0];

        public int Level(string id)
        {
            int i=Array.FindIndex(Upgrades,u=>u.id==id);
            return i<0 || i>=levels.Length ? 0 : levels[i];
        }
        public bool Has(string talent) => talents.Contains(talent);
        public bool Done(Mission m) => done.Contains(m.id);
        public float Limit => 60*(ClockMinutes+(Has("zapas") ? 8 : 0));
        public float Left => Math.Max(0,Limit-clock);
        public bool Late => clock>=Limit;
        public bool Over => ForcedMinutes>0 && clock>=60*ForcedMinutes;
        // Procent, o który wrogowie urośli po terminie. Rośnie co kilka sekund, nie skokiem co minutę.
        public int Growth => Late ? (int)((clock-Limit)/60*GrowthPerMinute) : 0;
        public bool CanPrestige => Late || slain || Over;
        public int Reward => PointsBase+done.Count/MissionsPerPoint+(slain ? PointsForVillain : 0);
    }
    [Serializable]
    public sealed class Book
    {
        public int version=1;
        public Save[] saves=new Save[0];
        public Save Of(Race race)
        {
            if(saves==null) saves=new Save[0];
            // Zapis sprzed dodania nowej rasy dostaje dla niej puste miejsce.
            if(saves.Length<Races.Count) Array.Resize(ref saves,Races.Count);
            for(int i=0;i<saves.Length;i++) if(saves[i]==null) saves[i]=new Save();
            saves[(int)Race.Humans].unlocked=true;
            return saves[(int)race];
        }
        public int Count(Func<Save,int> of) { Of(Race.Humans); int n=0; foreach(var s in saves) n+=of(s); return n; }
    }

    // ── Odblokowanie ras ────────────────────────────────────────────────
    public static string Condition(Race race) => race switch
    {
        Race.Fungi => "Wygraj trzecią misję dowolną rasą",
        Race.Stones => "Odrodź się pierwszy raz",
        Race.Demons => "Pokonaj złoczyńcę",
        Race.Undead => "Pokonaj złoczyńcę dwiema rasami",
        Race.Makers => "Pokonaj złoczyńcę trzema rasami",
        Race.Bodiless => "Ukończ kampanię",
        Race.Net => "Tylko w Last Stand, za Chwałę",
        Race.Swarm or Race.Hunters or Race.Paladins or Race.Moon => "W Last Stand, za Chwałę",
        _ => "Dostępni od początku",
    };
    static bool Meets(Book book,Race race) => race switch
    {
        Race.Fungi => book.Count(s=>s.best>=3 ? 1 : 0)>0,
        Race.Stones => book.Count(s=>s.prestige)>0,
        Race.Demons => book.Count(s=>s.wins)>0,
        Race.Undead => book.Count(s=>s.wins>0 ? 1 : 0)>1,
        Race.Makers => book.Count(s=>s.wins>0 ? 1 : 0)>2,
        // Rasa złoczyńcy przychodzi razem z końcem kampanii. Pozostałych nowych ras kampania nie daje.
        Race.Bodiless => book.Count(s=>s.wins)>0,
        Race.Swarm or Race.Net or Race.Hunters or Race.Paladins or Race.Moon => false,
        _ => true,
    };
    // Zwraca rasy odblokowane właśnie teraz.
    public static List<Race> Unlock(Book book)
    {
        var fresh=new List<Race>();
        foreach(var race in Races.All)
        {
            var s=book.Of(race);
            if(s.unlocked || !Meets(book,race)) continue;
            s.unlocked=true;
            fresh.Add(race);
        }
        return fresh;
    }

    // ── Postęp ──────────────────────────────────────────────────────────
    public static int Index(Race race,Mission m) => Array.IndexOf(Path(race),m);
    // Otwarta jest każda wygrana misja i pierwsza niewygrana.
    public static bool IsOpen(Race race,Save s,int i) => !s.Over && (i==0 || s.Done(Path(race)[i]) || s.Done(Path(race)[i-1]));
    public static int Next(Race race,Save s)
    {
        var path=Path(race);
        for(int i=0;i<path.Length;i++) if(!s.Done(path[i])) return i;
        return path.Length-1;
    }

    public static int Payout(Save s,Mission m,bool won)
    {
        int share=!won ? LossShare : s.Done(m) ? RepeatShare : 100;
        int bonus=100+(s.Has("lupy") ? 25 : 0)+(s.Has("krol") ? 50 : 0);
        return m.gold*share/100*bonus/100;
    }
    // Koniec bitwy: nagroda, postęp i ewentualne nowe rasy. Zegar nalicza się osobno, w trakcie bitwy.
    public sealed class Result { public bool won, first; public int gold; public List<Race> unlocked; }
    public static Result Finish(Book book,Race race,Mission m,bool won)
    {
        var s=book.Of(race);
        var r=new Result { won=won, first=won && !s.Done(m), gold=Payout(s,m,won) };
        s.gold+=r.gold;
        if(r.first) s.done.Add(m.id);
        s.best=Math.Max(s.best,s.done.Count);
        if(won && m.villain && !s.slain)
        {
            s.slain=true;
            s.wins++;
            if(s.Late) s.lateWins++;
        }
        r.unlocked=Unlock(book);
        return r;
    }

    public static int Cost(Save s,int upgrade)
    {
        var u=Upgrades[upgrade];
        int level=s.Level(u.id);
        return level>=u.costs.Length ? 0 : u.costs[level]*(s.Has("rabat") ? 80 : 100)/100;
    }
    public static bool Buy(Save s,int upgrade)
    {
        int cost=Cost(s,upgrade);
        if(cost==0 || s.gold<cost) return false;
        if(s.levels.Length<Upgrades.Length) Array.Resize(ref s.levels,Upgrades.Length);
        s.gold-=cost;
        s.levels[upgrade]++;
        return true;
    }
    public static bool CanLearn(Save s,int branch,int step) =>
        !s.Has(Talents[branch][step].id) && s.points>=Talents[branch][step].cost && (step==0 || s.Has(Talents[branch][step-1].id));
    public static bool Learn(Race race,Save s,int branch,int step)
    {
        if(!CanLearn(s,branch,step)) return false;
        s.points-=Talents[branch][step].cost;
        s.talents.Add(Talents[branch][step].id);
        Head(race,s);
        return true;
    }
    // Talenty, które zaliczają początek trasy.
    static void Head(Race race,Save s)
    {
        int skip=s.Has("skrot") ? 3 : s.Has("szlak") ? 1 : 0;
        for(int i=0;i<skip;i++) if(!s.Done(Path(race)[i])) s.done.Add(Path(race)[i].id);
    }
    // Odrodzenie. Zwraca nowe rasy.
    public static List<Race> Prestige(Book book,Race race)
    {
        var s=book.Of(race);
        if(!s.CanPrestige) return new List<Race>();
        s.points+=s.Reward;
        s.prestige++;
        s.clock=0;
        s.slain=false;
        s.done.Clear();
        if(!KeepUpgrades) { s.gold=0; s.levels=new int[0]; }
        Head(race,s);
        return Unlock(book);
    }

    // ── Bitwa ───────────────────────────────────────────────────────────
    public static int Power(Race race,Save s,Mission m) => m.power+foeEdge[(int)Foe(race,Index(race,m))]+GrowthPerPrestige*s.prestige+s.Growth;
    // A short battle against one enemy is harder for races that grow slowly. Their soldiers start a little stronger, in percent.
    static readonly int[] startEdge={ 0,0,0,0,0,6,0,24,27,18,0,0 };
    // The fortress on four roads is hardest for the same races, so they get a little more there.
    static readonly int[] lastEdge={ 0,0,0,0,0,0,0,14,25,0,0,0 };
    public static Arena Field(Race race,Save s,Mission m)
    {
        var a=new Arena { roads=m.roads,bends=m.bends,pace=Pace,villain=m.villain,
            perk=m.style==Opening.Market ? Perk.Banner : m.style==Opening.Army ? Perk.Halberds : Perk.Order };
        int veteran=(s.Has("weterani") ? 10 : 0)+startEdge[(int)race]+(m.villain ? lastEdge[(int)race] : 0), power=Power(race,s,m);
        var mine=a.sides[0];
        mine.attack=100+veteran+5*s.Level("ostrza");
        mine.health=100+veteran+5*s.Level("zdrowie");
        mine.walls=Walls*(100+8*s.Level("mury"))/100;
        mine.hero=100+8*s.Level("bohater");
        mine.gold=30*s.Level("skarbiec");
        mine.income=s.Level("handel");
        mine.barracks=s.Has("garnizon") ? 2 : 1;
        mine.champion=s.Has("chorazy");
        var foe=a.sides[1];
        foe.attack=foe.health=foe.hero=power;
        foe.walls=Walls*Math.Min(130,power)/100;
        a.villainHealth=VillainHealth*(100+s.Growth+GrowthPerPrestige*s.prestige)/100;
        a.villainAttack=VillainAttack*(100+s.Growth+GrowthPerPrestige*s.prestige)/100;
        return a;
    }
    public static Battle Start(UnitStats[] stats,Race race,Save s,Mission m,Level level) =>
        new Battle(stats,m.style,false,s.prestige%2==1,new[]{ race,Foe(race,Index(race,m)) },level,Field(race,s,m));
    // Czas bitwy trafia na zegar 1:1. Po terminie wrogowie rosną także w trakcie bitwy.
    public static void Pass(Race race,Save s,Mission m,Battle b,float seconds)
    {
        s.clock+=Math.Max(0,seconds);
        int power=Power(race,s,m);
        if(s.Late) b.Escalate(power,power);
    }
}
