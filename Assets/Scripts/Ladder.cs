using System;

// Drabina trudności: każda rasa ma dziesięć stopni. Wygrana na najwyższym otwartym stopniu otwiera następny,
// a przegrana niczego nie odbiera. Utrudnienia są wspólne dla wszystkich ras i wszystkie ich liczby leżą w tym pliku.
// Mierzy je Tools/Symulacja, tryb „drabina”. Postęp gracza zapisuje Glory, a ekrany są w Ui/LadderScreens.
public enum Hurdle { Monster, Gold, Health, Prices, Attack }

public static class Ladder
{
    public const int Steps=10;
    // Stopnie 1–5: ile sekund rywal czeka po każdym rozkazie. W zwykłym meczu: średni 15, zaawansowany 0.
    static readonly int[] rests={ 18,16,14,12,10 };
    // Stopnie 6–10: każdy dokłada jedną zasadę, a wszystkie poprzednie zostają.
    static readonly Hurdle[] hurdles={ Hurdle.Monster,Hurdle.Gold,Hurdle.Health,Hurdle.Prices,Hurdle.Attack };

    // Monster: Prastary zdobyty przez rywala zawsze rusza na gracza. Ile procent ma zdrowia, zwykle Battle.PrizeHealth.
    public static int Vigor=100;
    // Gold: o ile procent więcej złota na start mają rywale.
    public static int Dowry=50;
    // Health i Attack: o ile procent więcej zdrowia i ataku ma wojsko rywali. Poniżej 5% ataku słabe jednostki nic nie zyskują, bo ich atak to mała liczba całkowita.
    public static int Toughness=5, Sharpness=5;
    // Prices: o ile procent droższe są ulepszenia i umiejętności gracza.
    public static int Markup=5;

    public static int Rest(int step)
    {
#if LASTSTAND_SIM
        if(TrialRest>=0) return TrialRest;
#endif
        return rests[Math.Max(1,Math.Min(step,rests.Length))-1];
    }
    // Zasady stopnia w kolejności, w jakiej dochodziły.
    public static Hurdle[] Hurdles(int step)
    {
        var all=new Hurdle[Math.Max(0,Math.Min(step-rests.Length,hurdles.Length))];
        Array.Copy(hurdles,all,all.Length);
        return all;
    }
    public static bool Has(int step,Hurdle h)
    {
#if LASTSTAND_SIM
        if(Trial!=null) return Array.IndexOf(Trial,h)>=0;
#endif
        return step>rests.Length+Array.IndexOf(hurdles,h);
    }
    // Zasada, która doszła na tym stopniu. Null, gdy rywale są tylko szybsi.
    public static Hurdle? Newest(int step) => step>rests.Length && step<=Steps ? hurdles[step-rests.Length-1] : (Hurdle?)null;
#if LASTSTAND_SIM
    // Symulator mierzy też pojedyncze zasady i dowolną przerwę.
    public static Hurdle[] Trial;
    public static int TrialRest=-1;
#endif

    // ── Nagrody ─────────────────────────────────────────────────────────
    // Odznaka i proporzec za najwyższy wygrany stopień: 1 brąz, 2 srebro, 3 złoto.
    public static int Medal(int won) => won>=Steps ? 3 : won>=5 ? 2 : won>=1 ? 1 : 0;
    // Wygląd zamku na karcie rasy, od 0 do 3.
    public static int Castle(int won) => won>=Steps ? 3 : won/3>2 ? 2 : won/3;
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
