// Zestawienie wyników Last Stand: jak radzi sobie każda rasa na każdej mapie i komu przyda się pomoc w MapAids.cs.
//   dotnet run -c Release --project Tools/Wyniki -- plik.jsonl [kolejne pliki] [wersja=0.12.0] [poziom=Medium]
// Plik pochodzi z gry (przycisk „Kopiuj dane” w Wynikach) albo z symulatora (zapis=plik.jsonl).
// Mecze ludzi i mecze samych komputerów mają osobne tabele.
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
        var files=a.Where(x=>!x.StartsWith("wersja=") && !x.StartsWith("poziom=")).ToArray();
        if(files.Length==0) { Console.WriteLine("Podaj plik z wynikami."); return 1; }
        var all=new Dictionary<string,Scores.Match>();
        int bad=0;
        var options=new JsonSerializerOptions { IncludeFields=true };
        foreach(var line in files.SelectMany(File.ReadLines).Where(x=>x.Trim()!=""))
        {
            // Ten sam mecz w dwóch plikach liczy się raz.
            try { var m=JsonSerializer.Deserialize<Scores.Match>(line,options); if(m.id==null || m.seats==null) bad++; else all[m.id]=m; }
            catch(JsonException) { bad++; }
        }
        if(bad>0) Console.WriteLine($"Pominięte uszkodzone linie: {bad}");
        var chosen=all.Values.Where(m=>(version==null || m.game==version) && (level==null || m.level==level)).ToList();
        bool Human(Scores.Match m) => m.seats.Any(s=>s.who==Scores.Human);
        Report("Mecze ludzi",chosen.Where(Human).ToList());
        Report("Mecze samych komputerów",chosen.Where(m=>!Human(m)).ToList());
        return 0;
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
