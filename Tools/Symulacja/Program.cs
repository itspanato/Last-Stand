// Mecze komputera z komputerem, do ostatniego zamku. Zasady pochodzą wprost z Assets/Scripts.
//   dotnet run -c Release -- [liczba meczów] [mieszane|cztery|piec|nowa|bogoroby|nieumarli|ludzie|grzyby|kamienie|demony|roj|siec|lowcy|bezcielesni|paladyni|ksiezyc|z=rasa|2v2|para, np. demony-kamienie] [ziarno]
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace UnityEngine { public sealed class SerializeReference : Attribute { } }

public partial class Battle
{
    public sealed class Result { public Scores.Match score; public Perk[] perks; public Opening[] styles; public int winner=-1, leader, mineSwaps, mineShut, quakes, mercies; public int[] quaked; public int[] mineGold, earned=new int[4]; public float[] fall=new float[4]; public float time; public int peak; public int[] sprouted; public int[] kills, wards, fired, prizes; public Perk[] seconds; public int[] summoned=new int[4], escaped=new int[4]; public bool[] led=new bool[4]; public long[] heroDealt, allDealt; public int[] heroAlive=new int[8], heroCame=new int[8], heroLevel=new int[8], heroHalf=new int[8]; }
    public static Level Rivals=Level.Advanced;
    public static int Mine;
    public static Land Map;
    public static Result Play(Perk[] perks,Perk[] seconds,Opening[] styles,int turn)
    {
        Script=new Lineup { Perks=perks, Seconds=seconds, Styles=styles };
        var b=new Battle(UnitStats.Defaults(),four:true,races:perks.Select(Races.Of).ToArray(),level:Rivals,land:Map,turn:turn);
        if(!b.Choose(0,perks[0])) throw new Exception("perk");
        var player=new Commander(0,styles[0]) { pause=Mine };
        var r=new Result { perks=perks, seconds=seconds, styles=styles };
        var seen=new int[8];
        for(int s=0;s<2400 && !b.Ended;s++)
        {
            b.AutoCast(0);
            player.Decide(b);
            int digger=b.MineOwner;
            int shocks=b.Quakes; b.Step(1);
            if(b.Quakes!=shocks) r.mercies+=b.spared.Count(x=>x);
            if(b.MineOwner!=digger) r.mineSwaps++;
            if(b.MineShut) r.mineShut++;
            for(int h=0;h<8;h++) if(b.heroes[h]!=null)
            {
                // Sekundy na polu, wejścia i poziom bohatera.
                if(b.heroes[h].Body!=null) { r.heroAlive[h]++; if(seen[h]!=b.heroes[h].Body.id) { seen[h]=b.heroes[h].Body.id; r.heroCame[h]++; } }
                r.heroLevel[h]=b.heroes[h].Level; if(s==420) r.heroHalf[h]=b.heroes[h].Level;
            }
            for(int t=0;t<4;t++) if(!b.Alive(t) && r.fall[t]==0) r.fall[t]=b.elapsed;
            if(s==600) { int best=0; for(int t=1;t<4;t++) if(b.economies[t].Earned>b.economies[best].Earned) best=t; r.leader=best; }
            if(s==300) { int best=0; for(int t=1;t<4;t++) if(b.economies[t].Earned>b.economies[best].Earned) best=t; r.led[best]=true; }
        }
        for(int t=0;t<4;t++) if(b.Alive(t) && b.Ended) r.winner=t;
        for(int t=0;t<4;t++) if(b.portals[t]!=null) { r.summoned[t]=b.portals[t].Summoned; r.escaped[t]=b.portals[t].Escaped; }
        r.quakes=b.Quakes; r.quaked=b.quaked; r.mineGold=b.mineGold; for(int t=0;t<4;t++) r.earned[t]=b.economies[t].Earned;
        r.score=Scores.Of(b,Scores.Simulation,"symulator",DateTime.UtcNow);
        r.heroDealt=b.heroDealt; r.allDealt=b.allDealt;
        r.time=b.elapsed; r.peak=b.PeakUnits; r.wards=b.wards; r.fired=b.fired; r.prizes=b.prizes; r.sprouted=(int[])b.sprouted.Clone(); r.kills=(int[])b.kills.Clone();
        return r;
    }
}

static class Program
{
    static readonly string[] names={ "ludzie","grzyby","kamienie","demony","nieumarli","bogoroby","roj","siec","lowcy","bezcielesni","paladyni","ksiezyc" };
    static Race Named(string s) => (Race)Math.Max(0,Array.IndexOf(names,s));
    static void Main(string[] a)
    {
        Console.OutputEncoding=System.Text.Encoding.UTF8;
        // Czwarty argument wyłącza zasady (zaklęcie, broń, potwór, perk, linia), "skrót" ukrywa perki.
        string extra=a.Length>3?a[3]:"";
        Battle.Without=extra;
        // Mapa: "bagna", "góry", "kopalnia", "pustynia", "wulkan", "rozdarcie" albo "śnieżyca", bez słowa kluczowego rozdroże. Narożnik startu zmienia się co cztery mecze.
        Battle.Map=extra.Contains("bagna")?Land.Marsh:extra.Contains("góry")?Land.Mountains:extra.Contains("kopalnia")?Land.Mine:extra.Contains("pustynia")?Land.Desert:extra.Contains("wulkan")?Land.Volcano:extra.Contains("rozdarcie")?Land.Rift:extra.Contains("śnieżyca")?Land.Blizzard:Land.Crossroads;
        // Próby tempa i siły trzęsień na Rozdarciu: "tempo=62 wstrząs=100", w procentach.
        var beat=System.Text.RegularExpressions.Regex.Match(extra,@"tempo=(\d+)");
        if(beat.Success) Battle.RiftPace=int.Parse(beat.Groups[1].Value)/100f;
        var jolt=System.Text.RegularExpressions.Regex.Match(extra,@"wstrząs=(\d+)");
        if(jolt.Success) Battle.QuakeForce=int.Parse(jolt.Groups[1].Value);
        // Próba innej poprawki zdrowia ras na tej mapie: "forma=100,100,97,100,98" (ludzie, grzyby, kamienie, demony, nieumarli).
        var form=System.Text.RegularExpressions.Regex.Match(extra,@"forma=([\d,]+)");
        if(form.Success) Battle.Climate[(int)Battle.Map]=form.Groups[1].Value.Split(',').Select(int.Parse).ToArray();
        var blow=System.Text.RegularExpressions.Regex.Match(extra,@"cios=([\d,]+)");
        if(blow.Success) Battle.Vigour[(int)Battle.Map]=blow.Groups[1].Value.Split(',').Select(int.Parse).ToArray();
        // Próba pomocy na start: "złoto=nieumarli:50,demony:100" to procent dodatkowego złota na tej mapie. "złoto=brak" wyłącza pomoc z MapAids.
        var aid=System.Text.RegularExpressions.Regex.Match(extra,@"złoto=([\w:,]+)");
        if(aid.Success)
        {
            MapAids.All.RemoveAll(x=>x.land==Battle.Map);
            foreach(var part in aid.Groups[1].Value.Split(',').Where(x=>x.Contains(':')))
                MapAids.All.Add(new MapAid { land=Battle.Map,race=Named(part.Split(':')[0]),gold=int.Parse(part.Split(':')[1]) });
        }
        // Bogoroby: "czesci=2" każe wysyłać prototyp z dwiema częściami, "tylko=0" buduje zawsze tę samą część (nogi, ręce, piec, głowa).
        var parts=System.Text.RegularExpressions.Regex.Match(extra,@"czesci=(\d)"); if(parts.Success) Battle.Patience=int.Parse(parts.Groups[1].Value);
        var only=System.Text.RegularExpressions.Regex.Match(extra,@"tylko=(\d)"); if(only.Success) Battle.OnlyPart=(Part)int.Parse(only.Groups[1].Value);
        // Poziomy: "średni" osłabia trzech rywali, Kolejne argumenty: przerwa rywala i przerwa gracza w sekundach. Gracz to pierwsze z czterech miejsc.
        if(extra.Contains("średni")) Battle.Rivals=Level.Medium;
        if(a.Length>4) Commander.Pause=int.Parse(a[4]);
        if(a.Length>5) Battle.Mine=int.Parse(a[5]);
        int n=a.Length>0?int.Parse(a[0]):200;
        string mode=a.Length>1?a[1]:"mieszane";
        if(mode=="drabina") { Climbing.Run(n,a.Length>2?int.Parse(a[2]):1,extra,Battle.Map); return; }
        var rnd=new Random(a.Length>2?int.Parse(a[2]):1);
        var later=new Random((a.Length>2?int.Parse(a[2]):1)+1000);
        var setups=new List<(Perk[],Perk[],Opening[])>();
        for(int i=0;i<n;i++)
        {
            var races=new Race[4];
            bool solo=names.Contains(mode);
            for(int t=0;t<4;t++) races[t]=solo?Named(mode):Races.All[rnd.Next(Races.All.Length)];
            // Cztery różne rasy z pięciu, miejsca na mapie są losowe.
            if(mode=="cztery") races=Races.All.OrderBy(_=>rnd.Next()).Take(4).ToArray();
            if(mode=="piec") { int skip=i%5; races=Races.All.Where((x,k)=>k!=skip && x<Race.Makers).OrderBy(_=>rnd.Next()).ToArray(); }
            // Bogoroby grają zawsze, a trzy pozostałe miejsca dostają inne rasy.
            // "z=roj" stawia tę rasę w każdym meczu, a trzy pozostałe miejsca losuje spośród innych.
            if(mode.StartsWith("z=")) { var one=Named(mode.Substring(2)); races=Races.All.Where(x=>x!=one).OrderBy(_=>rnd.Next()).Take(3).Append(one).OrderBy(_=>rnd.Next()).ToArray(); }
            if(mode=="nowa") races=Races.All.Where(x=>x<Race.Makers).OrderBy(_=>rnd.Next()).Take(3).Append(Race.Makers).OrderBy(_=>rnd.Next()).ToArray();
            if(mode=="trzy") races=new[]{ Race.Humans,Race.Fungi,Race.Stones,(Race)(i%3) }.OrderBy(_=>rnd.Next()).ToArray();
            if(!mode.StartsWith("z=") && mode.Contains('-')) { var pair=mode.Split('-'); int k=new[]{3,5,6,9,10,12}[i%6]; for(int t=0;t<4;t++) races[t]=Named(pair[1-(k>>t&1)]); }
            if(mode=="2v2") { int k=new[]{3,5,6,9,10,12}[i%6]; for(int t=0;t<4;t++) races[t]=(Race)(k>>t&1); }
            var slots=Enumerable.Range(1,6).OrderBy(_=>rnd.Next()).ToArray();
            var next=Enumerable.Range(0,4).Select(t=>(Perk)((slots[t]+later.Next(5))%6+1)).ToArray();
            // "perk=3" daje Bogorobom zawsze ten sam pierwszy perk (1-6).
            var fixedPerk=System.Text.RegularExpressions.Regex.Match(extra,@"perk=(\d)");
            if(fixedPerk.Success) for(int t=0;t<4;t++) if(races[t]==(mode.StartsWith("z=")?Named(mode.Substring(2)):Race.Makers)) { slots[t]=int.Parse(fixedPerk.Groups[1].Value); if((int)next[t]==slots[t]) next[t]=(Perk)(slots[t]%6+1); }
            setups.Add((Enumerable.Range(0,4).Select(t=>Races.Pick(races[t],(Perk)slots[t])).ToArray(),Enumerable.Range(0,4).Select(t=>Races.Pick(races[t],next[t])).ToArray(),Enumerable.Range(0,4).Select(_=>(Opening)rnd.Next(3)).ToArray()));
        }
        var all=new Battle.Result[n];
        Parallel.For(0,n,new ParallelOptions { MaxDegreeOfParallelism=Math.Max(1,Environment.ProcessorCount-2) },i=>all[i]=Battle.Play(setups[i].Item1,setups[i].Item2,setups[i].Item3,i/4%4));
        // Zapis wyników w tym samym formacie, w którym zapisuje je gra: "zapis=plik.jsonl". Czyta go Tools/Wyniki.
        var file=System.Text.RegularExpressions.Regex.Match(extra,@"zapis=(\S+)");
        if(file.Success) System.IO.File.AppendAllLines(file.Groups[1].Value,all.Select(r=>System.Text.Json.JsonSerializer.Serialize(r.score,new System.Text.Json.JsonSerializerOptions { IncludeFields=true })));
        string P(double x)=>(100*x).ToString("0").PadLeft(3)+"%";
        var times=all.Select(r=>r.time/60).OrderBy(x=>x).ToArray();
        Console.WriteLine($"{Battle.Map} {mode}: {n} meczów | mediana {times[n/2]:0.0} min | 10–90%: {times[n/10]:0.0}–{times[n*9/10]:0.0} | ≥20 min {P(times.Count(x=>x>=20)/(double)n)} | bez rozstrzygnięcia {all.Count(r=>r.winner<0)} | pierwszy odpada {all.Select(r=>r.fall.Where(f=>f>0).DefaultIfEmpty(r.time).Min()/60).OrderBy(x=>x).ElementAt(n/2):0.0} min | szczyt {all.Max(r=>r.peak)}");
        Console.WriteLine($"lider z 10. min wygrywa {P(all.Count(r=>r.winner==r.leader)/(double)n)} | miejsca: "+string.Join(" ",Enumerable.Range(0,4).Select(t=>P(all.Count(r=>r.winner==t)/(double)n))));
        foreach(var r in all.Where(r=>r.winner<0)) Console.WriteLine("bez zwycięzcy: "+string.Join(" ",r.perks)+$" czas {r.time:0} upadki {string.Join(" ",r.fall.Select(f=>f.ToString("0")))}");
        if(Battle.Map==Land.Rift) Console.WriteLine($"rozdarcie: trzęsień {all.Average(r=>r.quakes):0.0}, koszary zburzone przez ziemię {all.Average(r=>r.quaked.Sum()):0.0} z 12, oszczędzonych stron {all.Average(r=>r.mercies):0.0} na mecz");
        if(Battle.Map==Land.Mine)
        {
            // Czy kopalnia przechodzi z rąk do rąk i ile daje w całym meczu.
            double all_=all.Sum(r=>(double)r.mineGold.Sum());
            Console.WriteLine($"kopalnia: zmian właściciela {all.Average(r=>r.mineSwaps):0.0}, zamknięta przez potwora {P(all.Average(r=>r.mineShut/r.time))} czasu, {P(all_/all.Sum(r=>(double)r.earned.Sum()))} złota w meczu, zwycięzca wydobył {P(all.Where(r=>r.winner>=0).Sum(r=>(double)r.mineGold[r.winner])/all_)}");
            foreach(Race race in Enum.GetValues(typeof(Race))) Console.WriteLine($"  {race}: {P(all.Sum(r=>Enumerable.Range(0,4).Where(t=>Races.Of(r.perks[t])==race).Sum(t=>(double)r.mineGold[t]))/all_)} wydobycia");
        }
        // Strona wygrywa mecz w 25% przy idealnej równowadze.
        void Row(string name,Func<Battle.Result,int,bool> of)
        {
            int c=0,w=0,first=0; double sprouts=0,came=0,fled=0,ward=0,shot=0,prize=0; int led=0,kept=0;
            foreach(var r in all) for(int t=0;t<4;t++) if(of(r,t)) { c++; if(r.winner==t) w++; if(r.fall[t]>0 && r.fall[t]==r.fall.Where(f=>f>0).Min()) first++; sprouts+=r.sprouted[t]; came+=r.summoned[t]; fled+=r.escaped[t]; ward+=r.wards[t]; shot+=r.fired[t]; prize+=r.prizes[t]; if(r.led[t]) { led++; if(r.winner==t) kept++; } }
            if(c>0) Console.WriteLine($"{name,-12} gra {c,4} | wygrywa {P(w/(double)c)} ±{100*Math.Sqrt(.1875/c):0} | odpada pierwszy {P(first/(double)c)} | zaklęcia {ward/c:0.0} broń {shot/c:0.0} potwory {prize/c:0.0} | lider 5. min {led}, wygrał {P(kept/(double)Math.Max(1,led))}");
        }
        foreach(Race race in Enum.GetValues(typeof(Race))) Row(race.ToString(),(r,t)=>Races.Of(r.perks[t])==race);
        // Co bohater wnosi: udział w obrażeniach strony, długość jednego życia i poziomy.
        foreach(Race race in Enum.GetValues(typeof(Race))) for(int twin=0;twin<8;twin+=4)
        {
            double dealt=0,whole=0,alive=0,came=0,half=0,end=0; int c=0;
            foreach(var r in all) for(int t=0;t<4;t++) if(Races.Of(r.perks[t])==race && r.heroCame[t+twin]>0)
            { c++; dealt+=r.heroDealt[t]; whole+=r.allDealt[t]; alive+=r.heroAlive[t+twin]; came+=r.heroCame[t+twin]; half+=r.heroHalf[t+twin]; end+=r.heroLevel[t+twin]; }
            if(c>0) Console.WriteLine($"bohater {race}{(twin>0?" 2":"")}: {P(dealt/whole)} obrażeń strony{(race==Race.Demons?" (para)":"")}, życie {alive/came:0} s, wejść {came/c:0.0}, poziom w 7. min {half/c:0.0}, na końcu {end/c:0.0}");
        }
        if(!extra.Contains("skrót")) foreach(Perk p in Enum.GetValues(typeof(Perk))) if(p!=Perk.None) { Row(p.ToString(),(r,t)=>r.perks[t]==p); Row("  jako drugi",(r,t)=>r.seconds[t]==p); }
    }
}
