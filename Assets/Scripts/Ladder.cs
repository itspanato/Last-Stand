using System;

// Drabina trudności: dziesięć stopni wspólnych dla wszystkich ras. Wygrana na najwyższym otwartym stopniu otwiera następny,
// a przegrana niczego nie odbiera. Mapa jest zawsze losowa. Na początku gracz bierze dowolną rasę, potem jedną z trzech
// wylosowanych kart, a na najtrudniejszych stopniach jedną z dwóch. Wszystkie liczby leżą w tym pliku.
// Mierzy je Tools/Symulacja, tryb „drabina”. Postęp i rozdanie zapisuje Glory, a ekrany są w Ui/LadderScreens i Ui/RaceCards.
public enum Hurdle { Gold, Prices, Army, Barracks }

public static class Ladder
{
    // Stopnie po kolei. Każdy różni się od poprzedniego jedną rzeczą.
    // rest: ile sekund rywal czeka po każdym rozkazie. W zwykłym meczu średni czeka 15, a zaawansowany wcale.
    // fast: to samo na Rozdarciu, gdzie cały mecz trwa krócej. Jedna liczba nie pasuje tam obu graczom z symulatora, więc stopnie 1–5
    // są dobrane do słabszego, 6–8 pośrodku, a 9–10 do mocnego. Po zmianie trzeba zmierzyć obu: "gracz=10x1 rozdarcie" i "gracz=10x3 rozdarcie".
    // cards: z ilu kart gracz wybiera rasę. Zero znaczy, że może wziąć każdą.
    // rule: zasada, która dochodzi na tym stopniu i zostaje do końca.
    static readonly (int rest,int fast,int cards,Hurdle? rule)[] steps={
        (18,16,0,null),
        (16,14,0,null),
        (14,13,0,null),
        (14,13,0,Hurdle.Barracks),
        (14,13,3,null),
        (13,10,3,null),
        (13,10,3,Hurdle.Gold),
        (13,10,2,null),
        (13,8,2,Hurdle.Prices),
        (13,8,2,Hurdle.Army),
    };
    public static int Steps => steps.Length;
    // Tyle kart leży w rozdaniu. Stopień z mniejszą liczbą kart bierze pierwsze z nich.
    public const int Hand=3;

    // Gold: o ile procent więcej złota na start mają rywale.
    public static int Dowry=100;
    // Prices: o ile procent droższe są ulepszenia i umiejętności gracza.
    public static int Markup=15;
    // Barracks: kto straci zamek, walczy dalej, dopóki stoją jego koszary. Dotyczy wszystkich stron tak samo, a zasady są we Fronts.cs.
    // Army: o ile procent więcej zdrowia i ataku ma wojsko rywali. Poniżej 5% ataku słabe jednostki nic nie zyskują, bo ich atak to mała liczba całkowita.
    public static int Toughness=10, Sharpness=10;

    static int Row(int step) => Math.Max(1,Math.Min(step,Steps))-1;
    public static int Rest(int step,Land land)
    {
#if LASTSTAND_SIM
        if(TrialRest>=0) return TrialRest;
#endif
        return land==Land.Rift ? steps[Row(step)].fast : steps[Row(step)].rest;
    }
    // Zwykły mecz ma stopień 0 i wszystkie rasy.
    public static int Cards(int step) => step<1 ? 0 : steps[Row(step)].cards;
    // Zasady stopnia w kolejności, w jakiej dochodziły.
    public static Hurdle[] Hurdles(int step)
    {
        var all=new System.Collections.Generic.List<Hurdle>();
        for(int i=0;i<Math.Min(step,Steps);i++) if(steps[i].rule is Hurdle h) all.Add(h);
        return all.ToArray();
    }
    public static bool Has(int step,Hurdle h)
    {
#if LASTSTAND_SIM
        if(Trial!=null) return Array.IndexOf(Trial,h)>=0;
#endif
        for(int i=0;i<Math.Min(step,Steps);i++) if(steps[i].rule==h) return true;
        return false;
    }
    // Zasada, która doszła na tym stopniu. Null, gdy zmieniły się tylko karty albo tempo rywali.
    public static Hurdle? Newest(int step) => step<1 || step>Steps ? null : steps[step-1].rule;
    // Czy na tym stopniu gracz wybiera z mniejszej liczby kart niż na poprzednim.
    public static bool Fewer(int step) => step>1 && step<=Steps && Cards(step)!=Cards(step-1);
#if LASTSTAND_SIM
    // Symulator mierzy też pojedyncze zasady i dowolną przerwę.
    public static Hurdle[] Trial;
    public static int TrialRest=-1;
#endif

    // ── Nagrody ─────────────────────────────────────────────────────────
    // Odznaka rasy i proporzec gracza za najwyższy wygrany stopień: 1 brąz za dowolną rasę, 2 srebro za trzy karty,
    // 3 złoto za dwie karty, 4 królewska za cały szczyt.
    public static int Medal(int won) => won<1 ? 0 : won>=Steps ? 4 : Cards(won)==0 ? 1 : Cards(won)>2 ? 2 : 3;
    // Wygląd zamku na karcie rasy, od 0 do 3.
    public static int Castle(int won) => Math.Min(3,Medal(won));
}

public partial class Battle
{
    // Stopień drabiny, na którym gra strona 0. Zero to zwykły mecz.
    public readonly int step;
    bool Faces(Hurdle h) => step>0 && Ladder.Has(step,h);
    // Złoto i ceny muszą działać przed pierwszym zakupem, także po zagraniu od nowa.
    void Climb()
    {
        economies[0].Markup=Faces(Hurdle.Prices) ? Ladder.Markup : 0;
        if(Faces(Hurdle.Gold)) for(int t=1;t<Sides;t++) economies[t].Aid(Economy.StartGold*Ladder.Dowry/100);
    }
}
