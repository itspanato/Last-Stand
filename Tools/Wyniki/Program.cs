// Zestawienie wyników Last Stand: jak radzi sobie każda rasa na każdej mapie i komu przyda się pomoc w MapAids.cs.
//   dotnet run -c Release --project Tools/Wyniki -- plik.jsonl [kolejne pliki] [wersja=0.12.0] [poziom=Medium] [limit=100]
// Plik pochodzi z gry (przycisk „Kopiuj dane” w Wynikach) albo z symulatora (zapis=plik.jsonl).
// Czyta też paczki od wielu graczy (Outbox.Package), po jednej w linii. Od jednego gracza liczy najwyżej limit ostatnich meczów,
// żeby jeden zapalony gracz nie decydował o sile ras.
// Mecze ludzi i mecze samych komputerów mają osobne tabele. Drabina trudności też, bo trudniejsze stopnie zaniżałyby siłę ras.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace UnityEngine { public sealed class SerializeReference : Attribute { } }

static class Program
{
    static int Main(string[] a)
    {
        Console.OutputEncoding=System.Text.Encoding.UTF8;
        string Option(string name) => a.FirstOrDefault(x=>x.StartsWith(name+"="))?.Substring(name.Length+1);
        string version=Option("wersja"), level=Option("poziom");
        var files=a.Where(x=>!x.StartsWith("wersja=") && !x.StartsWith("poziom=") && !x.StartsWith("limit=")).ToArray();
        if(files.Length==0) { Console.WriteLine("Podaj plik z wynikami."); return 1; }
        int limit=int.Parse(Option("limit") ?? "100");
        var all=new Dictionary<string,(string player,Scores.Match match)>();
        int bad=0;
        var options=new JsonSerializerOptions { IncludeFields=true };
        foreach(var line in files.SelectMany(File.ReadLines).Where(x=>x.Trim()!=""))
        {
            // Ten sam mecz w dwóch plikach liczy się raz.
            try
            {
                var p=JsonSerializer.Deserialize<Outbox.Package>(line,options);
                bool single=p.matches==null;
                foreach(var m in single ? new[]{ JsonSerializer.Deserialize<Scores.Match>(line,options) } : p.matches)
                    if(!Scores.Sane(m) || !single && string.IsNullOrEmpty(p.player)) bad++; else all.TryAdd(m.id,(single ? "" : p.player,m));
            }
            catch(Exception e) when(e is JsonException || e is NullReferenceException) { bad++; }
        }
        if(bad>0) Console.WriteLine($"Odrzucone błędne zapisy: {bad}");
        var fitting=all.Values.Where(x=>{ var m=x.match; return (version==null || m.game==version) && (level==null || m.level==level); }).ToList();
        var players=fitting.Where(x=>x.player!="").GroupBy(x=>x.player).ToList();
        // Zapisy bez numeru gracza to plik z jednego telefonu albo z symulatora, więc limit ich nie dotyczy.
        var chosen=fitting.Where(x=>x.player=="").Concat(players.SelectMany(g=>g.OrderByDescending(x=>x.match.time,StringComparer.Ordinal).Take(limit))).Select(x=>x.match).ToList();
        if(players.Count>0) Console.WriteLine($"Gracze: {players.Count}. Pominięte mecze ponad limit {limit} na gracza: {fitting.Count-chosen.Count}."+(players.Count<20 ? " Za mało graczy, żeby na tej podstawie zmieniać rasy." : ""));
        bool Human(Scores.Match m) => m.seats.Any(s=>s.who==Scores.Human);
        Report("Mecze ludzi",chosen.Where(m=>Human(m) && m.step==0).ToList());
        Steps(chosen.Where(m=>m.step>0).ToList(),m=>all[m.id].player);
        Report("Mecze samych komputerów",chosen.Where(m=>!Human(m)).ToList());
        return 0;
    }
    // Drabina: na którym stopniu gracze przegrywają i na którym przestają próbować.
    static void Steps(List<Scores.Match> matches,Func<Scores.Match,string> owner)
    {
        if(matches.Count==0) return;
        Scores.Seat Player(Scores.Match m) => m.seats.FirstOrDefault(s=>s.who==Scores.Human) ?? m.seats[0];
        bool Won(Scores.Match m) => m.finished && Player(m).place==1;
        // Utknęli: najwyższy stopień, którego dany gracz próbował i jeszcze go nie wygrał. Drabina jest wspólna dla wszystkich ras.
        var stuck=matches.GroupBy(owner).Select(g=>(step:g.Max(m=>m.step),all:g)).Where(x=>!x.all.Any(m=>m.step==x.step && Won(m))).Select(x=>x.step).ToList();
        Console.WriteLine($"\n== Drabina trudności: {matches.Count} meczów ==\n");
        Console.WriteLine("Stopień   Rywale czekają   Mecze   Wygrane   Przerwane   Utknęli   Rasy, które go zdobyły");
        for(int step=1;step<=Ladder.Steps;step++)
        {
            var here=matches.Where(m=>m.step==step).ToList();
            if(here.Count==0) continue;
            int done=here.Count(m=>m.finished);
            Console.WriteLine($"{step,7}{Ladder.Rest(step,Land.Crossroads)+" s",17}{here.Count,8}{(done==0 ? "-" : P(here.Count(Won)/(double)done)),10}{here.Count-done,12}{stuck.Count(s=>s==step),10}   "+string.Join(", ",here.Where(Won).Select(m=>Player(m).race).Distinct()));
        }
    }
    // Próby pokazały, że 50% złota to już ok. 10 punktów procentowych wygranych, więc krok jest mniejszy.
    const int Step=25;
    static string P(double x) => (100*x).ToString("0")+"%";
    static void Report(string title,List<Scores.Match> matches)
    {
        if(matches.Count==0) return;
        var t=Scores.Count(matches);
        Console.WriteLine($"\n== {title}: {t.counted} policzonych, {t.abandoned} przerwanych ==");
        Console.WriteLine("Wygrane rasy na mapie i liczba jej gier. ▼ tragiczna, ▲ za silna, ? za mało gier\n");
        Console.WriteLine("".PadRight(12)+string.Concat(Races.All.Select(r=>r.ToString().PadLeft(14)))+"średnia".PadLeft(10));
        foreach(Land land in Enum.GetValues(typeof(Land)))
        {
            if(t.Map(land).games==0) continue;
            Console.WriteLine(land.ToString().PadRight(12)+string.Concat(Races.All.Select(r=>
            {
                var x=t.Of(land,r);
                string sign=t.Judge(land,r) switch { Scores.Verdict.Weak=>" ▼",Scores.Verdict.Strong=>" ▲",Scores.Verdict.Unknown=>" ?",_=>"  " };
                return (x.games==0 ? "-  " : P(x.Rate)+" z "+x.games+sign).PadLeft(14);
            }))+P(t.Map(land).Rate).PadLeft(10));
        }
        Console.WriteLine("Wszystkie".PadRight(12)+string.Concat(Races.All.Select(r=>(t.All(r).games==0 ? "-  " : P(t.All(r).Rate)+" z "+t.All(r).games+"  ").PadLeft(14))));
        Console.WriteLine("\nWygrane rasy z wiersza, gdy w meczu grał rywal z kolumny:");
        foreach(var r in Races.All) Console.WriteLine(r.ToString().PadRight(12)+string.Concat(Races.All.Select(f=>(t.Against(r,f).games==0 ? "-" : P(t.Against(r,f).Rate)).PadLeft(14))));
        Console.WriteLine();
        bool calm=true;
        foreach(Land land in Enum.GetValues(typeof(Land))) foreach(var r in Races.All)
        {
            if(t.Judge(land,r)!=Scores.Verdict.Weak) continue;
            calm=false;
            var x=t.Of(land,r);
            int now=MapAids.Of(land,r)?.gold ?? 0;
            Console.WriteLine($"Pomoc: {r} na {land}, {P(x.Rate)} wygranych (prawdziwa szansa {P(x.Low)}–{P(x.High)}, średnia mapy {P(t.Map(land).Rate)}). "+
                (now>=MapAids.MaxGold ? "Ma już największą pomoc, trzeba zmienić rasę albo mapę." : $"Teraz +{now}% złota na start, spróbuj +{Math.Min(MapAids.MaxGold,now+Step)}%: new MapAid {{ land=Land.{land},race=Race.{r},gold={Math.Min(MapAids.MaxGold,now+Step)} }},"));
        }
        if(calm) Console.WriteLine("Żadna rasa nie wypada tragicznie na mapie, na której ma dość gier.");
    }
}
