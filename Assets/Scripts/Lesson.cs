// Bitwa szkoleniowa: krótka, na dwóch drogach, ze słabym wrogiem, który niczego nie kupuje.
// Wszystkie liczby do strojenia są tutaj. Kolejne podpowiedzi są w Ui/LessonScreens.cs.
public static class Lesson
{
    // Mapa z Resources/Mapy: dwie drogi przez pola. Wygięcia muszą pasować do namalowanych dróg.
    public const string Map="Samouczek";
    const int Lines=2;
    static readonly float[] bends={ 1,-1 };
    // Dodatkowe złoto na start, żeby od razu starczyło na Targ i koszary II.
    public const int Gold=150;
    // Siła wrogich żołnierzy i wytrzymałość budynków w procentach zwykłej bitwy.
    public static int FoePower=75, FoeWalls=450, MyWalls=300;
    // Tempo starzenia bitwy. Drugi perk przychodzi po 360 s razy ta liczba.
    public static float Pace=.3f;
    // Ilu wrogów podchodzi pod zamek, gdy gracz ma rzucić zaklęcie.
    public const int Raiders=7;

    public static Arena Field()
    {
        var a=new Arena { roads=Lines,bends=bends,pace=Pace,perk=Perk.Banner,calm=true };
        a.sides[0].gold=Gold;
        a.sides[0].walls=MyWalls;
        a.sides[1].health=a.sides[1].attack=FoePower;
        a.sides[1].walls=FoeWalls;
        return a;
    }
    public static Battle Start(UnitStats[] stats) => new Battle(stats,Opening.Market,false,false,new[]{ Race.Humans,Race.Humans },Level.Medium,Field());
}

public partial class Battle
{
    // Oddział wroga, który wychodzi na drogę tuż przed zamkiem gracza.
    public void Raid(int line,int count)
    {
        if(arena==null || Ended) return;
        float dx=(GateAtX(0,line)-HomeX(0))/Roads.Gate, dz=(GateAtZ(0,line)-HomeZ(0))/Roads.Gate;
        for(int i=0;i<count;i++)
        {
            int kind=i%3==2 ? 1 : 0;
            float along=4.5f+i/3*.9f, side=(i%3-1)*.9f;
            var f=new Fighter { id=++nextId,team=1,race=races[1],kind=kind,stats=Troops(1)[Profile(1,kind)],attacker=1,
                lane=line,dest=0,entry=line,perk=magic[1].Choice,x=HomeX(0)+dx*along-dz*side,z=HomeZ(0)+dz*along+dx*side,yaw=180 };
            f.hp=f.stats.maxHp;
            Equip(f);
            units.Add(f);
        }
    }
    // Lekcja nie może utknąć na braku złota ani many.
    public void Lend(int gold,int mana)
    {
        if(arena?.calm!=true) return;
        if(economies[0].Gold<gold) economies[0].Refund(gold-economies[0].Gold);
        magic[0].Mana=System.Math.Max(magic[0].Mana,mana);
    }
}
