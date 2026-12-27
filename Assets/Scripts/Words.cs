using System;
using System.Collections.Generic;
using System.Text;

// Słownik jednego języka. Gra zawsze składa teksty po polsku, a słownik podmienia je tuż przed narysowaniem.
// Kluczem jest polski tekst, w którym liczby i wstawki to {0}, {1}… Czego brakuje, to zostaje po polsku.
// Bez Unity: ten sam kod sprawdzają Tools/Testy i Tools/Tlumacz.
public sealed class Words
{
    // Unknown: tekstu nie ma w pliku. Empty: jest, ale czeka na tłumaczenie.
    public enum State { Unknown, Empty, Done }
    public struct Entry { public string section, source, target; }
    struct Answer { public string text; public State state; }
    sealed class Pattern { public string[] parts; public string target; public int weight; }

    public string name="";
    // Niegotowy język nie pokazuje się graczowi.
    public bool ready;
    // Znak ułamka, na przykład kropka w angielskim. Zero zostawia polski przecinek.
    public char point;
    public readonly List<Entry> entries=new List<Entry>();
    // Teksty, których nie ma w pliku. Zbiera je tylko test w grze.
    public HashSet<string> unknown;

    readonly Dictionary<string,string> exact=new Dictionary<string,string>(), lower=new Dictionary<string,string>();
    readonly List<Pattern> patterns=new List<Pattern>();
    readonly Dictionary<string,Answer> known=new Dictionary<string,Answer>();
    const int Memory=6000, Deep=6;

    // Plik: nagłówek „klucz: wartość”, potem działy „== nazwa”, a w nich pary „> polski” i „< tłumaczenie”.
    // Zepsuty wiersz jest pomijany, więc błąd w pliku nie zatrzyma gry.
    public static Words Parse(string text)
    {
        var w=new Words();
        string section="", source=null;
        foreach(var raw in (text??"").Split('\n'))
        {
            var line=raw.TrimEnd('\r',' ');
            if(line.StartsWith("== ",StringComparison.Ordinal)) { w.Add(section,source,""); source=null; section=line.Substring(3).Trim(); }
            else if(line.StartsWith("> ",StringComparison.Ordinal)) { w.Add(section,source,""); source=Open(line.Substring(2)); }
            else if(line.StartsWith("<",StringComparison.Ordinal)) { w.Add(section,source,Open(line.Substring(1).Trim())); source=null; }
            else if(source==null && section=="" && line.IndexOf(':')>0 && line[0]!='#')
            {
                int i=line.IndexOf(':');
                string key=line.Substring(0,i).Trim(), value=line.Substring(i+1).Trim();
                if(key=="nazwa") w.name=value;
                else if(key=="gotowy") w.ready=value=="tak";
                else if(key=="ułamki" && value.Length==1 && value[0]!=',') w.point=value[0];
            }
        }
        w.Add(section,source,"");
        return w;
    }
    public static string Open(string s) => s.Replace("\\n","\n");
    public static string Shut(string s) => s.Replace("\n","\\n");

    public void Add(string section,string source,string target)
    {
        source=source?.Trim();
        if(string.IsNullOrEmpty(source) || exact.ContainsKey(source)) return;
        if(!Fits(source,target)) target="";
        entries.Add(new Entry { section=section,source=source,target=target });
        exact[source]=target;
        var small=source.ToLowerInvariant();
        if(small!=source && !lower.ContainsKey(small)) lower[small]=target;
        var parts=Split(source);
        if(parts.Length==1) return;
        int weight=0;
        foreach(var p in parts) weight+=p.Length;
        patterns.Add(new Pattern { parts=parts,target=target,weight=weight });
    }

    // Kawałki tekstu między wstawkami.
    public static string[] Split(string template)
    {
        var parts=new List<string>();
        int from=0;
        for(int i=0;i<template.Length;i++)
        {
            int end=Hole(template,i,out _,out string forms);
            if(end<0 || forms!=null) continue;
            parts.Add(template.Substring(from,i-from));
            from=end; i=end-1;
        }
        parts.Add(template.Substring(from));
        return parts.ToArray();
    }
    // {2} albo {2:żołnierz|żołnierzy}. Zwraca miejsce za wstawką albo -1.
    static int Hole(string s,int at,out int number,out string forms)
    {
        number=0; forms=null;
        if(s[at]!='{') return -1;
        int i=at+1;
        while(i<s.Length && s[i]>='0' && s[i]<='9' && i-at<4) number=number*10+s[i++]-'0';
        if(i==at+1 || i>=s.Length) return -1;
        if(s[i]=='}') return i+1;
        if(s[i]!=':') return -1;
        int end=s.IndexOf('}',i);
        if(end<0) return -1;
        forms=s.Substring(i+1,end-i-1);
        return end+1;
    }
    // Tłumaczenie może przestawić wstawki, ale nie może użyć takiej, której nie ma w polskim tekście.
    public static bool Fits(string source,string target)
    {
        if(string.IsNullOrEmpty(target)) return true;
        int holes=Split(source).Length-1;
        for(int i=0;i<target.Length;i++)
        {
            if(target[i]!='{') continue;
            int end=Hole(target,i,out int n,out _);
            if(end<0 || n>=holes) return false;
            i=end-1;
        }
        return true;
    }
    // Polskie wstawki, których tłumaczenie nie używa.
    public static List<int> Lost(string source,string target)
    {
        var lost=new List<int>();
        for(int i=0;i<Split(source).Length-1;i++)
            if(target.IndexOf("{"+i+"}",StringComparison.Ordinal)<0 && target.IndexOf("{"+i+":",StringComparison.Ordinal)<0) lost.Add(i);
        return lost;
    }

    public string Say(string s) => Say(s,out _);
    public string Say(string s,out State state)
    {
        if(known.Count>Memory) known.Clear();
        var a=Find(s,0);
        state=a.state;
        if(a.state==State.Unknown) unknown?.Add(s);
        return a.text;
    }

    static bool Letters(string s) { foreach(char c in s) if(char.IsLetter(c)) return true; return false; }
    // Same rzymskie cyfry, na przykład poziom koszar.
    static bool Roman(string s) { foreach(char c in s) if(char.IsLetter(c) && c!='I' && c!='V' && c!='X') return false; return true; }
    string Digits(string s)
    {
        if(point=='\0') return s;
        StringBuilder b=null;
        for(int i=1;i+1<s.Length;i++) if(s[i]==',' && char.IsDigit(s[i-1]) && char.IsDigit(s[i+1])) { b??=new StringBuilder(s); b[i]=point; }
        return b==null ? s : b.ToString();
    }

    Answer Find(string s,int depth)
    {
        if(known.TryGetValue(s,out var a)) return a;
        a=Seek(s,depth);
        // Głęboko w środku szukanie jest obcięte, więc zapamiętujemy tylko pewne odpowiedzi.
        if(depth==0 || a.state!=State.Unknown) known[s]=a;
        return a;
    }
    Answer Seek(string s,int depth)
    {
        if(!Letters(s) || Roman(s)) return new Answer { text=Digits(s),state=State.Done };
        string t=s.Trim();
        if(t.Length!=s.Length)
        {
            var inner=Find(t,depth);
            int from=s.IndexOf(t,StringComparison.Ordinal);
            inner.text=s.Substring(0,from)+inner.text+s.Substring(from+t.Length);
            return inner;
        }
        if(exact.TryGetValue(s,out var found)) return Give(s,found);
        // Nazwa wstawiona w środek zdania małą literą.
        if(lower.TryGetValue(s,out found)) return Give(s,found.ToLowerInvariant());
        if(depth>=Deep) return new Answer { text=s };

        Pattern best=null, weak=null;
        string[] bestFill=null, weakFill=null;
        foreach(var p in patterns)
        {
            if(best!=null && p.weight<=best.weight) continue;
            var fill=new string[p.parts.Length-1];
            bool sure=Match(s,p,fill,depth,out var loose);
            if(sure) { best=p; bestFill=fill; }
            else if(loose!=null && (weak==null || p.weight>weak.weight)) { weak=p; weakFill=loose; }
        }
        if(best!=null) return Fill(s,best,bestFill,depth);
        // Gotowe zdanie, do którego gra dokleiła kropkę.
        if(s[s.Length-1]=='.')
        {
            var bare=Find(s.Substring(0,s.Length-1),depth+1);
            if(bare.state!=State.Unknown) { bare.text+="."; return bare; }
        }
        var joined=Join(s,depth);
        if(joined.state!=State.Unknown) return joined;
        // Wzór pasuje, ale wstawki nie ma w pliku: tłumaczymy resztę zdania.
        if(weak!=null && Heavy(weak)) { var half=Fill(s,weak,weakFill,depth); half.state=State.Unknown; return half; }
        return new Answer { text=s };
    }
    static Answer Give(string s,string target) => target=="" ? new Answer { text=s,state=State.Empty } : new Answer { text=target,state=State.Done };
    static bool Heavy(Pattern p) { int n=0; foreach(var part in p.parts) foreach(char c in part) if(char.IsLetter(c)) n++; return n>3; }

    bool Match(string s,Pattern p,string[] fill,int depth,out string[] loose)
    {
        loose=null;
        var parts=p.parts;
        string head=parts[0], tail=parts[parts.Length-1];
        if(s.Length<p.weight || !s.StartsWith(head,StringComparison.Ordinal) || !s.EndsWith(tail,StringComparison.Ordinal)) return false;
        int tries=40;
        return Walk(s,head.Length,s.Length-tail.Length,parts,1,fill,depth,ref loose,ref tries);
    }
    // Wstawka kończy się tam, gdzie zaczyna się następny kawałek. Sprawdzamy każde takie miejsce.
    bool Walk(string s,int from,int end,string[] parts,int next,string[] fill,int depth,ref string[] loose,ref int tries)
    {
        if(next==parts.Length-1)
        {
            if(from>end || tries--<=0) return false;
            fill[next-1]=s.Substring(from,end-from);
            foreach(var f in fill) if(Find(f,depth+1).state==State.Unknown) { loose ??= (string[])fill.Clone(); return false; }
            return true;
        }
        for(int i=from;i<=end && tries>0;i++)
        {
            i=s.IndexOf(parts[next],i,StringComparison.Ordinal);
            if(i<0 || i+parts[next].Length>end) return false;
            fill[next-1]=s.Substring(from,i-from);
            if(Walk(s,i+parts[next].Length,end,parts,next+1,fill,depth,ref loose,ref tries)) return true;
        }
        return false;
    }
    Answer Fill(string s,Pattern p,string[] fill,int depth)
    {
        if(p.target=="") return new Answer { text=s,state=State.Empty };
        var b=new StringBuilder();
        var state=State.Done;
        for(int i=0;i<p.target.Length;i++)
        {
            int end=Hole(p.target,i,out int n,out string forms);
            if(end<0 || n>=fill.Length) { b.Append(p.target[i]); continue; }
            if(forms!=null) b.Append(Form(forms,fill[n]));
            else
            {
                var a=Find(fill[n],depth+1);
                b.Append(a.text);
                if(a.state==State.Empty) state=State.Empty;
            }
            i=end-1;
        }
        return new Answer { text=b.ToString(),state=state };
    }
    // Dwie formy: jeden i reszta. Trzy formy: 1, 2–4 i reszta, jak w językach słowiańskich.
    static string Form(string forms,string value)
    {
        var f=forms.Split('|');
        if(!int.TryParse(value.Trim('+','-','−',' '),out int n)) return f[f.Length-1];
        if(f.Length==3) return n==1 ? f[0] : n%10>=2 && n%10<=4 && (n%100<12 || n%100>14) ? f[1] : f[2];
        return n==1 ? f[0] : f[f.Length-1];
    }

    // Tekst sklejony z kilku gotowych: „zdanie. zdanie”, „nazwa: opis”, „a  ·  b”.
    static readonly string[] Seams={ "  ·  "," · ",". ","! ","? "," + ",": ","  ",", "," (","\n" };
    Answer Join(string s,int depth)
    {
        foreach(var seam in Seams)
            for(int i=s.IndexOf(seam,StringComparison.Ordinal);i>0;i=s.IndexOf(seam,i+1,StringComparison.Ordinal))
            {
                // Kropka i wykrzyknik należą do zdania po lewej.
                int keep=seam==". " || seam=="! " || seam=="? " ? 1 : 0, right=i+seam.Length;
                if(right>=s.Length) break;
                bool closed=seam==" (" && s[s.Length-1]==')';
                var a=Find(s.Substring(0,i+keep),depth+1);
                if(a.state==State.Unknown) continue;
                var b=Find(s.Substring(right,s.Length-right-(closed?1:0)),depth+1);
                if(b.state==State.Unknown) continue;
                return new Answer { text=a.text+seam.Substring(keep)+b.text+(closed?")":""),state=a.state==State.Empty || b.state==State.Empty ? State.Empty : State.Done };
            }
        return new Answer { text=s };
    }

    // Język testowy z tego samego pliku: każdy tekst w nawiasach i trochę dłuższy.
    // Co na ekranie nie ma nawiasów, tego brakuje w pliku, a co się nie mieści, to od razu widać.
    public Words Trial()
    {
        var w=new Words { name="Test",ready=true,point='.',unknown=new HashSet<string>() };
        foreach(var e in entries) w.Add(e.section,e.source,"["+e.source+new string('~',Split(e.source).Length>1 ? 1 : e.source.Length/6)+"]");
        return w;
    }
}
