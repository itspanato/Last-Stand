using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

// Tłumaczenie gry po kawałku. Uruchamiaj z głównego folderu gry:
//   dotnet run --project Tools/Tlumacz -- stan
//   dotnet run --project Tools/Tlumacz -- zbierz              po każdej zmianie tekstów w grze
//   dotnet run --project Tools/Tlumacz -- porcja en 60        następne teksty do przetłumaczenia
//   dotnet run --project Tools/Tlumacz -- wstaw en plik.txt   gotowa porcja wraca do gry
//   dotnet run --project Tools/Tlumacz -- sprawdz en
//   dotnet run --project Tools/Tlumacz -- nowy de Deutsch
//   dotnet run --project Tools/Tlumacz -- gotowy en           język pojawia się w menu
static class Program
{
    static string root, folder;
    static string FileOf(string code) => Path.Combine(folder,code+".txt");
    const string Old="Nieużywane";

    static int Main(string[] args)
    {
        Console.OutputEncoding=Encoding.UTF8;
        root=Directory.GetCurrentDirectory();
        while(root!=null && !Directory.Exists(Path.Combine(root,"Assets","Scripts"))) root=Path.GetDirectoryName(root);
        if(root==null) return Fail("Uruchom w folderze gry.");
        folder=Path.Combine(root,"Assets","Resources","Jezyki");
        Directory.CreateDirectory(folder);
        string A(int i,string other=null) => i<args.Length ? args[i] : other;
        switch(A(0,"stan"))
        {
            case "stan": return Status();
            case "zbierz": return Gather();
            case "porcja": return Portion(A(1,"en"),int.TryParse(A(2),out int n) ? n : 60,A(3));
            case "wstaw": return A(2)==null ? Fail("Podaj język i plik.") : Insert(A(1),A(2));
            case "sprawdz": return Check(A(1));
            case "nowy": return A(2)==null ? Fail("Podaj kod i nazwę języka, na przykład: nowy de Deutsch") : Fresh(A(1),A(2),A(3,","));
            case "gotowy": return Finish(A(1,"en"),true);
            case "ukryj": return Finish(A(1,"en"),false);
            case "lista": foreach(var p in Phrases()) Console.WriteLine(p.place+"\t"+Words.Shut(p.text)); return 0;
        }
        return Fail("Nie znam polecenia "+args[0]);
    }
    static int Fail(string why) { Console.WriteLine("BŁĄD "+why); return 1; }
    static List<Phrase> Phrases()
    {
        string file=Path.Combine(root,"Tools","Tlumacz","pomin.txt");
        var skip=new HashSet<string>(File.Exists(file) ? File.ReadAllLines(file).Where(l=>l!="" && !l.StartsWith("#")) : new string[0]);
        return Collect.All(Path.Combine(root,"Assets","Scripts"),skip);
    }
    static IEnumerable<string> Codes() => Directory.GetFiles(folder,"*.txt").Select(Path.GetFileNameWithoutExtension).OrderBy(c=>c);
    static Words Read(string code) => Words.Parse(File.ReadAllText(FileOf(code)));

    static void Write(string code,Words w,IEnumerable<Words.Entry> entries)
    {
        var b=new StringBuilder();
        b.Append($"nazwa: {w.name}\ngotowy: {(w.ready?"tak":"nie")}\nułamki: {(w.point=='\0'?',':w.point)}\n# Plik układa Tools/Tlumacz. „>” to tekst z gry, „<” to tłumaczenie. Puste zostaje w grze po polsku.\n");
        string section=null;
        foreach(var e in entries)
        {
            if(e.section!=section) { section=e.section; b.Append("\n== ").Append(section).Append('\n'); }
            b.Append("> ").Append(Words.Shut(e.source)).Append("\n<").Append(e.target=="" ? "" : " "+Words.Shut(e.target)).Append('\n');
        }
        // Najpierw obok, potem zamiana: przerwany zapis nie zniszczy pliku.
        string file=FileOf(code), temp=file+".nowy";
        File.WriteAllText(temp,b.ToString(),new UTF8Encoding(false));
        File.Move(temp,file,true);
    }

    static int Status()
    {
        var phrases=Phrases();
        foreach(var code in Codes())
        {
            var w=Read(code);
            var live=w.entries.Where(e=>e.section!=Old).ToList();
            int done=live.Count(e=>e.target!="");
            Console.WriteLine($"{code} {w.name}: {done} z {live.Count} tekstów ({100*done/Math.Max(1,live.Count)}%), zostało {live.Where(e=>e.target=="").Sum(e=>e.source.Length)} znaków{(w.ready?", widoczny w menu":", ukryty w menu")}");
            foreach(var g in live.GroupBy(e=>e.section)) Console.WriteLine($"  {g.Count(e=>e.target!=""),4} / {g.Count(),-4} {g.Key}");
            var have=new HashSet<string>(w.entries.Select(e=>e.source));
            int fresh=phrases.Count(p=>!have.Contains(p.text));
            if(fresh>0) Console.WriteLine($"  W grze jest {fresh} nowych tekstów. Uruchom: zbierz");
        }
        return 0;
    }

    static int Gather()
    {
        var phrases=Phrases();
        foreach(var code in Codes())
        {
            var w=Read(code);
            var old=w.entries.ToDictionary(e=>e.source,e=>e.target);
            var list=phrases.Select(p=>new Words.Entry { section=p.section,source=p.text,target=old.TryGetValue(p.text,out var t) ? t : "" }).ToList();
            var live=new HashSet<string>(phrases.Select(p=>p.text));
            // Tłumaczenia usuniętych tekstów zostają na końcu: tekst często tylko zmienia brzmienie.
            var gone=w.entries.Where(e=>!live.Contains(e.source) && e.target!="").Select(e=>new Words.Entry { section=Old,source=e.source,target=e.target }).ToList();
            Write(code,w,list.Concat(gone));
            Console.WriteLine($"{code}: {list.Count} tekstów, nowych {list.Count(e=>!old.ContainsKey(e.source))}, usuniętych {old.Keys.Count(k=>!live.Contains(k))}, do przetłumaczenia {list.Count(e=>e.target=="")}");
        }
        return 0;
    }

    // Porcja jest gotowym plikiem: wystarczy dopisać tłumaczenia po „<” i oddać ją poleceniem wstaw.
    static int Portion(string code,int count,string section)
    {
        if(!File.Exists(FileOf(code))) return Fail("Nie ma języka "+code);
        var w=Read(code);
        var about=Phrases().ToDictionary(p=>p.text);
        var todo=w.entries.Where(e=>e.target=="" && e.section!=Old && (section==null || e.section.Contains(section,StringComparison.OrdinalIgnoreCase))).Take(count).ToList();
        if(todo.Count==0) { Console.WriteLine("Wszystko przetłumaczone."); return 0; }
        // Nazwy przetłumaczone wcześniej, które wracają w tej porcji.
        var names=w.entries.Where(e=>e.target!="" && e.source.Length<28 && !e.source.Contains('{') && e.source.Split(' ').Length<4).ToList();
        string all=string.Join("\n",todo.Select(e=>e.source)).ToLowerInvariant();
        var terms=names.Where(e=>e.source.ToLowerInvariant().Split(' ').Where(s=>s.Length>3).DefaultIfEmpty("\0").All(s=>Regex.IsMatch(all,@"\b"+Regex.Escape(Stem(s))))).ToList();
        Console.WriteLine($"# Porcja: {todo.Count} tekstów, język {w.name}. Dopisz tłumaczenie po „<”. Wstawki {{0}} można przestawić.");
        Console.WriteLine("# Liczba mnoga: {0:soldier|soldiers} wybiera słowo według liczby {0}. Zostaw puste, czego nie wiesz.");
        if(terms.Count>0) Console.WriteLine("# Użyte już nazwy: "+string.Join("; ",terms.Take(60).Select(e=>e.source+" = "+e.target)));
        var gone=w.entries.Where(e=>e.section==Old).ToList();
        string last=null;
        foreach(var e in todo)
        {
            if(e.section!=last) Console.WriteLine("\n== "+(last=e.section));
            if(about.TryGetValue(e.source,out var p) && p.holes.Length>0) Console.WriteLine("# "+string.Join(", ",p.holes.Select((h,i)=>$"{{{i}}}={(h.Length>46?h.Substring(0,46)+"…":h)}")).Replace("\n"," "));
            var close=gone.FirstOrDefault(g=>Near(g.source,e.source));
            if(close.source!=null) Console.WriteLine($"# wcześniej: {close.source} = {close.target}");
            Console.WriteLine("> "+Words.Shut(e.source)+"\n<");
        }
        return 0;
    }
    static string Stem(string s) => s.Length>5 ? s.Substring(0,s.Length-2) : s.Length>4 ? s.Substring(0,s.Length-1) : s;
    static bool Near(string a,string b)
    {
        var x=new HashSet<string>(a.Split(' ')); var y=new HashSet<string>(b.Split(' '));
        return x.Count>1 && 2*x.Intersect(y).Count()>=Math.Max(x.Count,y.Count);
    }

    static int Insert(string code,string file)
    {
        if(!File.Exists(FileOf(code))) return Fail("Nie ma języka "+code);
        if(!File.Exists(file)) return Fail("Nie ma pliku "+file);
        var w=Read(code);
        var known=new HashSet<string>(w.entries.Select(e=>e.source));
        var got=new Dictionary<string,string>();
        int bad=0;
        string source=null;
        foreach(var raw in File.ReadAllLines(file))
        {
            var line=raw.TrimEnd();
            if(line.StartsWith("> ")) { source=Words.Open(line.Substring(2)).Trim(); continue; }
            if(!line.StartsWith("<") || source==null) continue;
            string target=Words.Open(line.Substring(1).Trim());
            if(target!="")
            {
                if(!known.Contains(source)) { bad++; Console.WriteLine("Pominięte, nie ma takiego tekstu: "+source); }
                else if(!Words.Fits(source,target)) { bad++; Console.WriteLine($"Pominięte, złe wstawki: {source} = {target}"); }
                else got[source]=target;
            }
            source=null;
        }
        Write(code,w,w.entries.Select(e=>got.TryGetValue(e.source,out var t) ? new Words.Entry { section=e.section,source=e.source,target=t } : e).ToList());
        int left=Read(code).entries.Count(e=>e.target=="" && e.section!=Old);
        Console.WriteLine($"Wstawione {got.Count}, pominięte {bad}, zostało {left}.");
        return Check(code)|(bad>0?1:0);
    }

    static int Check(string only)
    {
        int bad=0;
        foreach(var code in Codes())
        {
            if(only!=null && code!=only) continue;
            // Surowy plik, bo gra po cichu opuszcza zepsute wpisy.
            string source=null; var seen=new HashSet<string>();
            foreach(var line in File.ReadAllLines(FileOf(code)))
            {
                if(line.StartsWith("> ")) { source=Words.Open(line.Substring(2)).Trim(); if(!seen.Add(source)) { bad++; Console.WriteLine($"{code}: powtórzony tekst: {source}"); } }
                else if(line.StartsWith("<") && source!=null)
                {
                    string target=Words.Open(line.Substring(1).Trim());
                    if(!Words.Fits(source,target)) { bad++; Console.WriteLine($"{code}: złe wstawki: {source} = {target}"); }
                    if(target=="") continue;
                    var lost=Words.Lost(source,target);
                    if(lost.Count>0) Console.WriteLine($"{code}: uwaga, brakuje wstawki {{{string.Join("}, {",lost)}}}: {source} = {target}");
                    if(code!="pl" && Regex.IsMatch(target,"[ąćęłńśźż]",RegexOptions.IgnoreCase) && target!=source) Console.WriteLine($"{code}: uwaga, polskie litery: {target}");
                    if(target.Length>source.Length*1.5f+8) Console.WriteLine($"{code}: uwaga, dużo dłuższe, na ekranie zmaleje: {source} = {target}");
                }
            }
            Console.WriteLine($"{code}: sprawdzone");
        }
        if(bad>0) Console.WriteLine("Błędów: "+bad);
        return bad>0 ? 1 : 0;
    }
    static int Fresh(string code,string name,string point)
    {
        if(!Regex.IsMatch(code,"^[a-z]{2}$") || code=="pl") return Fail("Kod języka to dwie małe litery, na przykład de");
        if(File.Exists(FileOf(code))) return Fail("Język "+code+" już jest");
        Write(code,new Words { name=name,point=point==","?'\0':point[0] },new List<Words.Entry>());
        return Gather();
    }
    static int Finish(string code,bool ready)
    {
        if(!File.Exists(FileOf(code))) return Fail("Nie ma języka "+code);
        var w=Read(code);
        int left=w.entries.Count(e=>e.target=="" && e.section!=Old);
        if(ready && left>0) return Fail($"Zostało {left} tekstów bez tłumaczenia, więc język zostaje ukryty.");
        if(ready && Check(code)!=0) return 1;
        w.ready=ready;
        Write(code,w,w.entries);
        Console.WriteLine($"{w.name}: "+(ready?"widoczny w menu":"ukryty"));
        return 0;
    }
}
