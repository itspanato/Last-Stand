using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

public partial class Battle
{
    // Człowiek kupuje kilka rzeczy naraz, a potem przez chwilę tylko patrzy: co Every sekund najwyżej Orders rozkazów.
    public sealed class Human { public int Every=10, Orders=1; }
    public sealed class Attempt { public Race[] races; public Land land; public bool won, bare; public float time; }
    // Jeden mecz gracza (miejsce 0) z trzema rywalami dobranymi tak jak w grze. Kończy się z upadkiem gracza.
    public static Attempt Climb(Race[] races,Perk[] perks,Perk[] seconds,Opening style,bool alternate,Land land,int turn,int step,Human human)
    {
        Script=new Lineup { Perks=perks,Seconds=seconds,Styles=new[]{ style,Opening.Market,Opening.Army,Opening.Research } };
        var b=new Battle(UnitStats.Defaults(),four:true,alternate:alternate,races:races,level:Level.Medium,land:land,turn:turn,step:step);
        if(!b.Choose(0,perks[0])) throw new Exception("perk");
        var player=new Commander(0,style);
        for(int s=0;s<2400 && !b.Ended && b.Alive(0);s++)
        {
            b.AutoCast(0);
            if(s%human.Every==0) for(int i=0;i<human.Orders;i++) player.Decide(b);
            b.Step(1);
        }
        return new Attempt { races=races,land=land,won=b.Alive(0) && b.Ended,bare=b.Razed(0)>0,time=b.elapsed };
    }
}

// Mecze gracza na drabinie trudności. Każda kolumna gra te same zestawy, więc różnice pokazują trudność, a nie szczęście.
//   dotnet run -c Release --project Tools/Symulacja -- 10 drabina 1 "gracz=10x3 stopnie=1-10"
// Pierwsza liczba to mecze na rasę gracza. gracz=10x3 to trzy rozkazy co 10 sekund. Stopnie można też wymienić: stopnie=1-4,6,9-10.
// Karty nie są tu wybierane: rasa gracza zmienia się po kolei, więc stopień, na którym ubywa tylko kart, daje ten sam wynik co poprzedni.
// Zamiast stopni: "przerwy=15,12,9" (zwykły mecz z inną przerwą rywali) albo "zasady=brak,Prices,Prices+Gold odpoczynek=10".
// Dalej można podać rasę gracza (rasa=roj,demony), słowo mapy i słowo „krótko”, które ukrywa tabele ras.
// Słowo „losowo” rozkłada mecze po równo na wszystkie mapy, tak jak losuje je drabina, i dodaje tabelę map.
static class Climbing
{
    static readonly string[] names={ "ludzie","grzyby","kamienie","demony","nieumarli","bogoroby","roj","siec","lowcy","bezcielesni","paladyni","ksiezyc" };
    static string P(double x) => (100*x).ToString("0").PadLeft(5)+"%";
    public static void Run(int each,int seed,string extra,Land land)
    {
        // Długie pomiary ustępują miejsca innym programom na tym komputerze.
        System.Diagnostics.Process.GetCurrentProcess().PriorityClass=System.Diagnostics.ProcessPriorityClass.BelowNormal;
        string Text(string key,string other) { var m=Regex.Match(extra,@"(?:^|\s)"+key+@"=(\S+)"); return m.Success ? m.Groups[1].Value : other; }
        var model=Text("gracz","10x3").Split('x').Select(int.Parse).ToArray();
        var human=new Battle.Human { Every=model[0],Orders=model[1] };
        var columns=new List<(string name,int step,Action set)>();
        string pauses=Text("przerwy",""), rules=Text("zasady","");
        // Liczby zasad do prób: "liczby=Markup:15,Toughness:8".
        foreach(var part in Text("liczby","").Split(',').Where(x=>x!="")) typeof(Ladder).GetField(part.Split(':')[0]).SetValue(null,int.Parse(part.Split(':')[1]));
        if(pauses!="") foreach(int p in pauses.Split(',').Select(int.Parse)) columns.Add(("przerwa "+p,0,()=>Commander.Pause=p));
        else if(rules!="") foreach(var set in rules.Split(','))
        {
            var trial=set=="brak" ? new Hurdle[0] : set.Split('+').Select(Enum.Parse<Hurdle>).ToArray();
            columns.Add((set,1,()=>{ Ladder.Trial=trial; Ladder.TrialRest=int.Parse(Text("odpoczynek","10")); }));
        }
        else
        {
            foreach(var part in Text("stopnie","1-"+Ladder.Steps).Split(','))
            {
                var ends=part.Split('-').Select(int.Parse).ToArray();
                for(int step=ends[0];step<=ends[^1];step++) columns.Add(("stopień "+step,step,()=>{}));
            }
        }
        var only=Text("rasa","");
        var mine=Races.All.Where(r=>only=="" || only.Split(',').Contains(names[(int)r])).ToArray();
        var rnd=new Random(seed);
        // Bez słowa „losowo” zestawy są takie same jak w pomiarach na jednej mapie, więc wyniki można porównywać.
        var lands=extra.Contains("losowo") ? (Land[])Enum.GetValues(typeof(Land)) : new[]{ land };
        var setups=new List<(Race[],Perk[],Perk[],Opening,bool,int,Land)>();
        for(int i=0;i<each;i++) foreach(var race in mine)
        {
            var races=Races.All.Where(r=>r!=race).OrderBy(_=>rnd.Next()).Take(3).Prepend(race).ToArray();
            bool alternate=rnd.Next(2)==0;
            int first=rnd.Next(6), then=(first+1+rnd.Next(5))%6;
            // Perki rywali są w grze stałe: zależą od stylu i od tego, który zestaw wypada w tym meczu.
            var slots=alternate ? new[]{ (Perk)(first+1),Perk.Crossbows,Perk.Priests,Perk.Order } : new[]{ (Perk)(first+1),Perk.Camps,Perk.Banner,Perk.Halberds };
            var perks=slots.Select((p,t)=>Races.Pick(races[t],p)).ToArray();
            var seconds=slots.Select((p,t)=>Races.Pick(races[t],t==0 ? (Perk)(then+1) : (Perk)(((int)p-1+1+(t+(alternate?2:0))%5)%6+1))).ToArray();
            setups.Add((races,perks,seconds,(Opening)rnd.Next(3),alternate,rnd.Next(4),lands[(i+Array.IndexOf(mine,race))%lands.Length]));
        }
        var table=new List<Battle.Attempt[]>();
        int wide=columns.Max(c=>c.name.Length);
        foreach(var c in columns)
        {
            c.set();
            var all=new Battle.Attempt[setups.Count];
            Parallel.For(0,all.Length,new ParallelOptions { MaxDegreeOfParallelism=Math.Max(1,Environment.ProcessorCount-2) },i=>{ var s=setups[i]; all[i]=Battle.Climb(s.Item1,s.Item2,s.Item3,s.Item4,s.Item5,s.Item7,s.Item6,c.step,human); });
            table.Add(all);
            var times=all.Select(x=>x.time/60).OrderBy(x=>x).ToArray();
            double won=all.Count(x=>x.won)/(double)all.Length;
            Console.WriteLine($"{c.name.PadRight(wide)}: gracz {human.Every}x{human.Orders} wygrywa {P(won)} ±{196*Math.Sqrt(won*(1-won)/all.Length):0} z {all.Length} | mecz {times[times.Length/2]:0.0} min, najdłuższe {times[times.Length*9/10]:0.0}"+(all.Any(x=>x.bare && x.won) ? $" | bez zamku wygrywa {P(all.Count(x=>x.bare && x.won)/(double)all.Length).Trim()}" : ""));
        }
        if(lands.Length>1)
        {
            Console.WriteLine("mapa".PadRight(17)+string.Join(" ",columns.Select(c=>c.name.Replace("przerwa ","").Replace("stopień ","").PadLeft(6)))+"   razem");
            foreach(var place in lands)
            {
                var own=table.Select(all=>all.Where(x=>x.land==place).ToArray()).ToArray();
                Console.WriteLine(place.ToString().PadRight(17)+string.Join(" ",own.Select(all=>P(all.Average(x=>x.won?1.0:0))))+"  "+P(own.SelectMany(x=>x).Average(x=>x.won?1.0:0))+$" z {own.Sum(x=>x.Length)}, mecz {own.SelectMany(x=>x).Average(x=>x.time)/60:0.0} min");
            }
        }
        if(extra.Contains("krótko")) return;
        void Rows(string title,Race[] list,Func<Battle.Attempt,Race,bool> has)
        {
            Console.WriteLine(title.PadRight(17)+string.Join(" ",columns.Select(c=>c.name.Replace("przerwa ","").Replace("stopień ","").PadLeft(6)))+"   razem");
            foreach(var race in list)
            {
                var own=table.Select(all=>all.Where(x=>has(x,race)).ToArray()).ToArray();
                if(own[0].Length==0) continue;
                Console.WriteLine(names[(int)race].PadRight(17)+string.Join(" ",own.Select(all=>P(all.Average(x=>x.won?1.0:0))))+"  "+P(own.SelectMany(x=>x).Average(x=>x.won?1.0:0))+" z "+own.Sum(x=>x.Length));
            }
        }
        Rows("gracz",mine,(x,r)=>x.races[0]==r);
        Rows("gdy rywalem jest",Races.All,(x,r)=>x.races.Skip(1).Contains(r));
    }
}
