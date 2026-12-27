using System;
using System.Collections.Generic;

// Wyniki meczów Last Stand: co zapisujemy po meczu i jak z tego wychodzi, że rasa jest na mapie za słaba.
// Bez Unity, więc te same zasady liczą gra, symulator i Tools/Wyniki.
public static class Scores
{
    // ── Jeden mecz ──────────────────────────────────────────────────────
    // Nazwy ras i map to nazwy z kodu, nie numery, żeby stare zapisy przetrwały zmianę kolejności.
    // Nie ma tu niczego o osobie ani o telefonie. Nowe pole można dodać zawsze, starego nie wolno zmienić bez podniesienia version.
    public const string Game="gra", Simulation="symulacja", Human="gracz", Computer="komputer";
    [Serializable]
    public sealed class Seat
    {
        public string who, race, perk, second, hero;
        // Miejsce 1–4. 0 znaczy, że mecz skończył się, zanim to się rozstrzygnęło.
        public int place;
        // Zamek na końcu, pokonani wrogowie, zdobyte obozy, zarobione złoto i pomoc na start z MapAids.
        public int castle, kills, camps, earned, boost;
        // Sekunda upadku zamku, 0 gdy stoi.
        public int fell;
    }
    [Serializable]
    public sealed class Match
    {
        public int version=1;
        public string id, time, game, source, map, level;
        public int corner, seconds;
        // Stopień drabiny trudności albo 0, gdy to zwykły mecz. Na drabinie level nic nie znaczy.
        public int step;
        // Fałsz, gdy gracz wyszedł przed końcem. Taki mecz zostaje w zapisie, ale nie liczy się do siły ras.
        public bool finished;
        public Seat[] seats;
        public Match Copy() => (Match)MemberwiseClone();
    }
    // Czy zapis ma sens. Dane od innych graczy trzeba sprawdzać, bo mogą być uszkodzone albo zmyślone.
    // Zręcznego fałszerstwa to nie wykryje: pewny wynik da dopiero mecz rozegrany na serwerze.
    public static bool Sane(Match m)
    {
        if(m==null || m.version!=1 || m.id==null || m.id.Length!=32 || m.seats==null || m.seats.Length!=4 || m.seconds<0 || m.seconds>7200 || m.step<0 || m.step>Ladder.Steps) return false;
        if(!Named(typeof(Land),m.map) || !Named(typeof(Level),m.level)) return false;
        int first=0;
        // Na drabinie od pewnego stopnia można wygrać także bez zamku.
        bool holdout=Ladder.Has(m.step,Hurdle.Barracks);
        foreach(var s in m.seats)
        {
            if(s==null || !Named(typeof(Race),s.race) || s.who!=Human && s.who!=Computer) return false;
            if(s.place<0 || s.place>4 || s.fell<0 || s.fell>m.seconds+1 || s.place==1 && s.castle<=0 && !holdout) return false;
            if(!m.finished && s.place!=0) return false;
            if(s.place==1) first++;
        }
        return first<=1;
    }
    static bool Named(Type kind,string name) => Array.IndexOf(Enum.GetNames(kind),name)>=0;

    // Ile stron grało dłużej. Kto odpadł w tej samej chwili, dzieli miejsce. Gdy dalej gra kilka stron, ich kolejność jest nieznana.
    public static int Place(Battle b,int t)
    {
        int alive=0, later=0;
        for(int i=0;i<b.Sides;i++) { if(b.Alive(i)) alive++; else if(!b.Alive(t) && b.Fell(i)>b.Fell(t)) later++; }
        if(b.Alive(t)) return alive==1 ? 1 : 0;
        return 1+Math.Max(1,alive+later);
    }
    // humans: które miejsca zajmują ludzie. Dziś tylko pierwsze, w multiplayerze więcej.
    public static Match Of(Battle b,string source,string game,DateTime utc,params int[] humans)
    {
        var m=new Match
        {
            id=Guid.NewGuid().ToString("N"),time=utc.ToString("yyyy-MM-ddTHH:mm:ssZ",System.Globalization.CultureInfo.InvariantCulture),
            game=game,source=source,map=b.land.ToString(),level=b.level.ToString(),corner=b.turn,step=b.step,seconds=(int)b.elapsed,finished=b.Ended,seats=new Seat[b.Sides]
        };
        for(int t=0;t<b.Sides;t++)
            m.seats[t]=new Seat
            {
                who=Array.IndexOf(humans,t)>=0 ? Human : Computer,race=b.races[t].ToString(),perk=b.magic[t].Choice.ToString(),
                second=b.magic[t].Second==Perk.None ? "" : b.magic[t].Second.ToString(),hero=(t==0 ? b.champion : Champions.Default(b.races[t])).id,
                place=b.Ended ? Place(b,t) : 0,castle=Math.Max(0,b.hp[t]),kills=b.kills[t],camps=b.captures[t],earned=b.economies[t].Earned,
                boost=MapAids.Gold(b.land,b.races[t]),fell=b.Alive(t) ? 0 : (int)b.Fell(t)
            };
        return m;
    }

    // ── Podsumowanie ────────────────────────────────────────────────────
    public sealed class Line
    {
        public int games, wins;
        public double Rate => games==0 ? 0 : wins/(double)games;
        // Przedział, w którym z 95% pewnością leży prawdziwa szansa (Wilson).
        double Edge(int sign)
        {
            if(games==0) return sign<0 ? 0 : 1;
            const double z=1.96;
            double n=games, p=Rate;
            return (p+z*z/(2*n)+sign*z*Math.Sqrt(p*(1-p)/n+z*z/(4*n*n)))/(1+z*z/n);
        }
        public double Low => Edge(-1);
        public double High => Edge(1);
        internal void Add(bool won) { games++; if(won) wins++; }
    }
    public enum Verdict { Unknown, Fine, Weak, Strong }

    // Lekki niebalans ma zostać (decyzja Piotra), więc alarm jest dopiero przy dużej i pewnej różnicy.
    public const int Enough=60;
    public const double Tragic=.6, Crushing=1.6;

    public sealed class Table
    {
        public int counted, abandoned;
        readonly Dictionary<string,Line> maps=new Dictionary<string,Line>(), races=new Dictionary<string,Line>(), foes=new Dictionary<string,Line>();
        static Line In(Dictionary<string,Line> all,string key) { if(!all.TryGetValue(key,out var x)) all[key]=x=new Line(); return x; }
        static Line Get(Dictionary<string,Line> all,string key) => all.TryGetValue(key,out var x) ? x : new Line();
        public Line Map(Land land) => Get(maps,land.ToString());
        public Line Of(Land land,Race race) => Get(races,land+"/"+race);
        public Line All(Race race) => Get(races,"/"+race);
        // Wyniki rasy w meczach, w których grał też ten rywal.
        public Line Against(Race race,Race foe) => Get(foes,race+"/"+foe);

        public void Add(Match m)
        {
            if(!m.finished) { abandoned++; return; }
            // Gdy grał człowiek, liczą się tylko ludzie. Mecz kończy się z upadkiem gracza, więc zwycięstw rywali
            // często nie znamy, a ich przegrane tak, i liczenie obu zaniżałoby komputer.
            bool human=Array.Exists(m.seats,s=>s.who==Human);
            bool any=false;
            foreach(var s in m.seats)
            {
                if(s.place==0 || human && s.who!=Human) continue;
                bool won=s.place==1;
                any=true;
                In(maps,m.map).Add(won);
                In(races,m.map+"/"+s.race).Add(won);
                In(races,"/"+s.race).Add(won);
                var met=new List<string>();
                foreach(var x in m.seats)
                {
                    if(x==s || met.Contains(x.race)) continue;
                    met.Add(x.race);
                    In(foes,s.race+"/"+x.race).Add(won);
                }
            }
            if(any) counted++;
        }
        // Rasę porównujemy ze średnią tej mapy: w grze ludzi z komputerem średnia nie wynosi 25%.
        public Verdict Judge(Land land,Race race)
        {
            var x=Of(land,race);
            double fair=Map(land).Rate;
            if(x.games<Enough || fair==0) return Verdict.Unknown;
            if(x.Rate<=fair*Tragic && x.High<fair) return Verdict.Weak;
            if(x.Rate>=fair*Crushing && x.Low>fair) return Verdict.Strong;
            return Verdict.Fine;
        }
    }
    public static Table Count(IEnumerable<Match> matches)
    {
        var t=new Table();
        foreach(var m in matches) if(m?.seats!=null) t.Add(m);
        return t;
    }
}
