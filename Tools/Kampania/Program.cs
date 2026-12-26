// Balans kampanii bez Unity: komputer gra obiema stronami każdej misji.
//   dotnet run -c Release --project Tools/Kampania -- [mecze na misję] [rasa 0-4 albo -1] [ulepszenia 0-5] [minuty na zegarze]
using System;
using System.Linq;
using System.Threading.Tasks;
namespace UnityEngine { public sealed class SerializeReference : Attribute { } }
public sealed partial class Battle { public void Hands(int team) => AutoCast(team); }
static class Program
{
    static void Main(string[] a)
    {
        Console.OutputEncoding=System.Text.Encoding.UTF8;
        int Arg(int i,int other) => a.Length>i ? int.Parse(a[i]) : other;
        int n=Arg(0,40), only=Arg(1,-1), level=Arg(2,-1), clock=Arg(3,0);
        // Szósta i siódma liczba podmieniają tempo i wytrzymałość murów, w procentach.
        if(a.Length>4) Campaign.Pace=Arg(4,0)/100f;
        if(a.Length>5) Campaign.Walls=Arg(5,0);
        var jobs=(from m in Enumerable.Range(0,Campaign.Missions.Length) from k in Enumerable.Range(0,n) select (m,k)).ToArray();
        var won=new bool[jobs.Length]; var time=new float[jobs.Length]; var boss=new float[jobs.Length]; var race=new Race[jobs.Length];
        Parallel.For(0,jobs.Length,new ParallelOptions { MaxDegreeOfParallelism=Math.Max(1,Environment.ProcessorCount-4) },i=>
        {
            var (m,k)=jobs[i]; var mission=Campaign.Missions[m];
            var r=race[i]=only>=0 ? (Race)only : Races.All[k%Races.All.Length];
            // Bez podanego poziomu gracz ma tyle ulepszeń, na ile zwykle go stać po drodze.
            var s=new Campaign.Save { clock=60*clock };
            if(level>=0) s.levels=Campaign.Upgrades.Select(u=>Math.Min(level,u.costs.Length)).ToArray();
            else
            {
                s.gold=Campaign.Missions.Take(m).Sum(q=>q.gold)*115/100;
                for(int best=0;best>=0;)
                {
                    best=-1;
                    for(int u=0;u<Campaign.Upgrades.Length;u++) { int c=Campaign.Cost(s,u); if(c>0 && c<=s.gold && (best<0 || c<Campaign.Cost(s,best))) best=u; }
                    if(best>=0) Campaign.Buy(s,best);
                }
            }
            var b=Campaign.Start(UnitStats.Defaults(),r,s,mission,Level.Medium);
            int slot=new[]{ 1,2,3,4,6 }[k/12%5];
            if(!b.Choose(0,Races.Pick(r,(Perk)slot))) throw new Exception("perk");
            var me=new Commander(0,(Opening)(k/60%3),Level.Medium);
            for(int t=0;t<1800 && !b.Ended;t++) { b.Hands(0); me.Decide(b); b.Step(1); Campaign.Pass(r,s,mission,b,1); }
            won[i]=b.Ended && b.hp[0]>0; time[i]=b.elapsed; boss[i]=b.VillainTime>0 ? b.elapsed-b.VillainTime : 0;
        });
        for(int m=0;m<Campaign.Missions.Length;m++)
        {
            var mine=Enumerable.Range(0,jobs.Length).Where(i=>jobs[i].m==m).ToArray();
            var t=mine.Select(i=>time[i]/60).OrderBy(x=>x).ToArray();
            Console.WriteLine($"{Campaign.Missions[m].id,-8} dróg {Campaign.Missions[m].roads}  wygrane {100.0*mine.Count(i=>won[i])/n,3:0}%  czas {t[n/2]:0.0} min ({t[n/10]:0.0}–{t[n*9/10]:0.0}, najdłużej {t[n-1]:0.0})"+
                "  rasy "+string.Join(" ",Races.All.Select(r=>{ var q=mine.Where(i=>race[i]==r).ToArray(); return q.Length==0?"--":(100*q.Count(i=>won[i])/q.Length).ToString(); }))+
                (Campaign.Missions[m].villain ? $"  złoczyńca {mine.Where(i=>boss[i]>0).Select(i=>boss[i]).DefaultIfEmpty(0).Average():0} s" : ""));
        }
        Console.WriteLine($"suma median {Enumerable.Range(0,Campaign.Missions.Length).Sum(m=>jobs.Select((j,i)=>(j,i)).Where(q=>q.j.m==m).Select(q=>time[q.i]/60).OrderBy(x=>x).ElementAt(n/2)):0} min");
    }
}
