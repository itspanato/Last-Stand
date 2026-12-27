using System;

// Testy słownika języków: wstawki, sklejone zdania, odmiana i braki. Uruchamia je BattleChecks razem z resztą.
public static class LocChecks
{
    const string File_="nazwa: English\ngotowy: tak\nułamki: .\n\n== Test\n# uwaga\n> Graj dalej\n< Resume\n> Fala {0} za {1} s\n< Wave {0} in {1} s\n> {0} za {1} s\n< {0} in {1} s\n"+
        "> Czerwoni\n< Reds\n> Przejmują: {0}\n< Being taken by {0}\n> Koszary {0}\n< Barracks {0}\n> {0} żołnierzy\n< {0} {0:soldier|soldiers}\n> Pancerz\n<\n> Deszcz strzał\n< Arrow Rain\n"+
        "> Broń zamku.\n< Defend the castle.\n> Zepsuty {0}\n< Broken {1}\n> Linia\\ndruga\n< Line\\ntwo\n> Tempo {0} z {1}\n< {1} is the limit, now {0}\n> Bez pary\n";
    static void Need(bool ok,string what) { if(!ok) throw new InvalidOperationException("Języki: "+what); }
    public static void Run()
    {
        var w=Words.Parse(File_);
        void Same(string from,string to,Words.State state=Words.State.Done)
        {
            var got=w.Say(from,out var s);
            Need(got==to && s==state,$"„{from}” dało „{got}” ({s}) zamiast „{to}” ({state})");
        }
        Need(w.name=="English" && w.ready && w.point=='.' && w.entries.Count==14,"nagłówek i liczba wpisów: "+w.entries.Count);
        Same("Graj dalej","Resume");
        Same("Fala 3 za 12 s","Wave 3 in 12 s");
        Same("Deszcz strzał za 9 s","Arrow Rain in 9 s");
        Same("Przejmują: czerwoni","Being taken by reds");
        Same("Koszary IV","Barracks IV");
        Same("1 żołnierzy","1 soldier"); Same("5 żołnierzy","5 soldiers");
        Same("Tempo 2 z 5","5 is the limit, now 2");
        // Same liczby nie potrzebują wpisu, a ułamek dostaje znak języka.
        Same("120 / 300","120 / 300"); Same("1,25","1.25"); Same("Koszary 1,5","Barracks 1.5");
        // Sklejone teksty.
        Same("5 żołnierzy  ·  Koszary II","5 soldiers  ·  Barracks II");
        Same("Broń zamku. Graj dalej","Defend the castle. Resume");
        Same("Fala 2 za 5 s.","Wave 2 in 5 s."); Same("Koszary II. 5 żołnierzy.","Barracks II. 5 soldiers.");
        Same(" Graj dalej "," Resume ");
        Same("Linia\ndruga","Line\ntwo");
        // Braki nigdy nie psują tekstu.
        Same("Pancerz","Pancerz",Words.State.Empty); Same("Bez pary","Bez pary",Words.State.Empty);
        Same("Zepsuty 4","Zepsuty 4",Words.State.Empty);
        Same("Nieznany tekst","Nieznany tekst",Words.State.Unknown);
        Same("Przejmują: nikt","Being taken by nikt",Words.State.Unknown);
        Same("Resume","Resume",Words.State.Unknown);
        var empty=Words.Parse(null);
        Need(empty.entries.Count==0 && empty.Say("Graj dalej")=="Graj dalej","pusty plik zostawia polski");
        var trial=w.Trial();
        Need(trial.Say("Koszary II")=="[Koszary II~]","język testowy: "+trial.Say("Koszary II"));
        trial.Say("Nieznany tekst"); Need(trial.unknown.Count==1,"język testowy spisuje braki");
        Need(!Words.Fits("a {0}","b {1}") && !Words.Fits("a","b {") && Words.Fits("a {0} {1}","{1} {0}") && Words.Lost("a {0} {1}","b {1}").Count==1,"kontrola wstawek");
    }
}
