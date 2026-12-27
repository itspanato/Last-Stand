using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

// Jeden tekst z gry: wzór z wstawkami, miejsce w kodzie i to, co wchodzi we wstawki.
sealed class Phrase { public string text, section, place; public string[] holes; }

// Czyta kod gry i wybiera teksty, które widzi gracz. Składnię czyta kompilator, więc łapie też zdania sklejane z kawałków.
static class Collect
{
    // Kolejność działów jest kolejnością tłumaczenia: najpierw nazwy, bo wracają w opisach.
    static readonly (string title,string[] files)[] Sections={
        ("Menu, perki, pauza i wyniki",new[]{ "Ui/Screens","Ui/SoundPanel" }),
        ("Bitwa",new[]{ "Ui/BattleHud","Battle","Ui/TacticalMap" }),
        ("Rasy: ludzie, demony, nieumarli, grzyby, kamienie, bogoroby",new[]{ "Ui/Folk" }),
        ("Rasy: rój, sieć, łowcy, bezcieleśni, paladyni, księżyc",new[]{ "Ui/Kinfolk" }),
        ("Nazwy jednostek i bohaterów",new[]{ "UnitStats","Kin","Hero","Champions" }),
        ("Szuflada zakupów",new[]{ "Ui/Drawer" }),
        ("Panel jednostki",new[]{ "Ui/UnitPanel" }),
        ("Strony ras",new[]{ "Ui/KinPages","Ui/ForgePage" }),
        ("Mapy",new[]{ "Ui/LandScreens" }),
        ("Drabina trudności i karty",new[]{ "Ui/LadderScreens","Ui/RaceCards" }),
        ("Samouczek",new[]{ "Ui/LessonScreens" }),
        ("Sklep, bohaterowie i wyniki meczów",new[]{ "Ui/ShopScreens","Ui/HeroShop","Ui/ScoreScreens" }),
        ("Zakupy rywala",new[]{ "Commander" }) };
    const string Rest="Pozostałe";
    // Tych plików gracz nie widzi: testy, podglądy, dźwięk i obraz bez napisów.
    static readonly Regex Hidden=new Regex(@"(Checks|Preview|SoundTest|ShotRunner|GroundStyle|SettlementGround|GameArt|Outbox|Chronicle|Scores|Treasury|Words|Ui/Language)$|^(Sound|View)/");
    // Wywołania, których teksty nie trafiają na ekran.
    static readonly HashSet<string> Silent=new HashSet<string>{ "Icon","Log","LogError","LogWarning","GetInt","SetInt","GetFloat","SetFloat","GetString","SetString","HasKey","DeleteKey","Load","LoadAll","Touch","Off","Find",
        "ToString","Contains","StartsWith","EndsWith","IndexOf","Split","TrimEnd","TrimStart","GetField","GetMethod","Combine","Parse","nameof","Play","Equals","SetFloatArray","SetVector","SetColor","SetTexture","PropertyToID" };
    static readonly Regex Mute=new Regex("^(icon|face|heroFace|secondFace|faces|perkFaces|key|id|castle|barracks|ruin|file|path|folder|model|save)$|Key$|Icon$|Face$",RegexOptions.IgnoreCase);

    public static List<Phrase> All(string scripts,ISet<string> skip)
    {
        var trees=new List<(string file,SyntaxNode root)>();
        var options=new CSharpParseOptions(LanguageVersion.Latest);
        foreach(var path in Directory.GetFiles(scripts,"*.cs",SearchOption.AllDirectories))
        {
            string file=Path.GetRelativePath(scripts,path).Replace('\\','/');
            file=file.Substring(0,file.Length-3);
            if(!Hidden.IsMatch(file)) trees.Add((file,CSharpSyntaxTree.ParseText(File.ReadAllText(path),options).GetRoot()));
        }
        // Miejsca parametrów, w których metoda przyjmuje nazwę ikony, a nie tekst.
        var icons=new Dictionary<string,HashSet<int>>();
        foreach(var (_,root) in trees)
            foreach(var n in root.DescendantNodes())
            {
                var (name,list)=n is MethodDeclarationSyntax m ? (m.Identifier.Text,m.ParameterList) : n is LocalFunctionStatementSyntax l ? (l.Identifier.Text,l.ParameterList) : (null,null);
                if(name==null) continue;
                for(int i=0;i<list.Parameters.Count;i++)
                    if(list.Parameters[i].Type?.ToString()=="string" && Mute.IsMatch(list.Parameters[i].Identifier.Text))
                    { if(!icons.TryGetValue(name,out var set)) icons[name]=set=new HashSet<int>(); set.Add(i); }
            }
        int Rank(string file) { for(int i=0;i<Sections.Length;i++) if(Sections[i].files.Contains(file)) return i; return Sections.Length; }
        var found=new List<Phrase>();
        var seen=new HashSet<string>();
        foreach(var (file,root) in trees.OrderBy(t=>Rank(t.file)).ThenBy(t=>t.file,StringComparer.Ordinal))
        {
            int rank=Rank(file);
            string section=rank<Sections.Length ? Sections[rank].title : Rest;
            foreach(var n in root.DescendantNodes().OfType<ExpressionSyntax>())
            {
                if(!Text(n) || Inner(n) || Quiet(n,icons)) continue;
                foreach(var (text,holes) in Build(n))
                    {
                        string key=text.Trim();
                        if(!Worth(key) || skip.Contains(key) || !seen.Add(key)) continue;
                        found.Add(new Phrase { text=key,section=section,place=file+".cs:"+(n.GetLocation().GetLineSpan().StartLinePosition.Line+1),holes=holes });
                    }
            }
        }
        // „X.Replace("a","b")”: gracz widzi też wersję po zamianie.
        foreach(var (file,root) in trees)
            foreach(var call in root.DescendantNodes().OfType<InvocationExpressionSyntax>())
            {
                if(call.Expression is not MemberAccessExpressionSyntax { Name.Identifier.Text: "Replace" } || call.ArgumentList.Arguments.Count!=2) continue;
                var a=call.ArgumentList.Arguments;
                if(a[0].Expression is not LiteralExpressionSyntax { Token.Value: string old } || a[1].Expression is not LiteralExpressionSyntax { Token.Value: string neu } || old.Length<3) continue;
                foreach(var p in found.ToArray())
                    if(p.text.Contains(old) && p.section.StartsWith("Rasy") && seen.Add(p.text.Replace(old,neu)))
                        found.Insert(found.IndexOf(p)+1,new Phrase { text=p.text.Replace(old,neu),section=p.section,place=p.place,holes=p.holes });
            }
        return found;
    }

    static bool Text(ExpressionSyntax n) => n is InterpolatedStringExpressionSyntax || n.IsKind(SyntaxKind.StringLiteralExpression) || n is BinaryExpressionSyntax b && b.IsKind(SyntaxKind.AddExpression) && Chain(b);
    // Dodawanie jest tekstem, gdy ma w sobie choć jeden napis.
    static bool Chain(ExpressionSyntax n) => n switch
    {
        BinaryExpressionSyntax b when b.IsKind(SyntaxKind.AddExpression) => Chain(b.Left) || Chain(b.Right),
        ParenthesizedExpressionSyntax p => Chain(p.Expression),
        ConditionalExpressionSyntax c => Chain(c.WhenTrue) || Chain(c.WhenFalse),
        InterpolatedStringExpressionSyntax => true,
        _ => n.IsKind(SyntaxKind.StringLiteralExpression),
    };
    // Kawałek większego tekstu wchodzi do niego i nie potrzebuje własnego wpisu.
    static bool Inner(ExpressionSyntax n)
    {
        for(SyntaxNode at=n, up=n.Parent;up!=null;at=up,up=up.Parent)
        {
            if(up is ParenthesizedExpressionSyntax) continue;
            if(up is ConditionalExpressionSyntax c && at!=c.Condition) continue;
            if(up is InterpolationSyntax) return at is ExpressionSyntax e && Options(e)!=null;
            return up is BinaryExpressionSyntax b && b.IsKind(SyntaxKind.AddExpression) && Chain(b) && at is ExpressionSyntax x && Options(x)!=null;
        }
        return false;
    }
    static bool Quiet(ExpressionSyntax n,Dictionary<string,HashSet<int>> icons)
    {
        SyntaxNode at=n;
        for(var up=n.Parent;up!=null;at=up,up=up.Parent)
        {
            switch(up)
            {
                case AttributeSyntax: case ThrowStatementSyntax: case ThrowExpressionSyntax: case CaseSwitchLabelSyntax: case ConstantPatternSyntax: case BracketedArgumentListSyntax: return true;
                case BinaryExpressionSyntax b when b.IsKind(SyntaxKind.EqualsExpression) || b.IsKind(SyntaxKind.NotEqualsExpression): return true;
                case ArgumentSyntax arg when arg.Parent is ArgumentListSyntax { Parent: InvocationExpressionSyntax call } list:
                    string name=call.Expression is MemberAccessExpressionSyntax m ? m.Name.Identifier.Text : call.Expression.ToString();
                    if(Silent.Contains(name) || name=="Replace") return true;
                    if(icons.TryGetValue(name,out var set) && set.Contains(list.Arguments.IndexOf(arg))) return true;
                    break;
                // Krotka (ikona, nazwa, skutek).
                case ArgumentSyntax arg when arg.Parent is TupleExpressionSyntax tuple && tuple.Arguments.Count==3 && tuple.Arguments[0]==arg && Trio(tuple): return true;
                case AssignmentExpressionSyntax s when s.Right==at && Mute.IsMatch(Last(s.Left.ToString())): return true;
                case VariableDeclaratorSyntax v when Mute.IsMatch(v.Identifier.Text): return true;
                // Nazwy modeli wojsk, nie teksty.
                case VariableDeclaratorSyntax v when v.Identifier.Text=="Troops" && v.Ancestors().OfType<ClassDeclarationSyntax>().Any(c=>c.Identifier.Text=="Folk"): return true;
                case FieldDeclarationSyntax f when f.Modifiers.Any(SyntaxKind.ConstKeyword) && Mute.IsMatch(f.Declaration.Variables[0].Identifier.Text): return true;
                case MethodDeclarationSyntax f when Regex.IsMatch(f.Identifier.Text,"(Icon|Face)$"): return true;
                case PropertyDeclarationSyntax p when Mute.IsMatch(p.Identifier.Text): return true;
                case MemberDeclarationSyntax: return false;
            }
        }
        return false;
    }
    static string Last(string s) => s.Substring(s.LastIndexOf('.')+1);
    static bool Trio(TupleExpressionSyntax t) => t.Ancestors().OfType<MethodDeclarationSyntax>().FirstOrDefault()?.ReturnType is TupleTypeSyntax type && Mute.IsMatch(type.Elements[0].Identifier.Text);

    // Wybór między gotowymi słowami w środku zdania: każde daje osobne, pełne zdanie.
    // Długa lista możliwości zostaje wstawką, a jej słowa dostają własne wpisy.
    const int Most=4;
    static List<ExpressionSyntax> Options(ExpressionSyntax e) { var all=Every(e); return all==null || all.Count>Most ? null : all; }
    static List<ExpressionSyntax> Every(ExpressionSyntax e)
    {
        while(e is ParenthesizedExpressionSyntax p) e=p.Expression;
        if(Text(e)) return new List<ExpressionSyntax>{ e };
        if(e is not ConditionalExpressionSyntax c) return null;
        var a=Every(c.WhenTrue); var b=Every(c.WhenFalse);
        if(a==null && b==null) return null;
        // Gałąź bez napisu zostaje wstawką.
        return (a??new List<ExpressionSyntax>{ c.WhenTrue }).Concat(b??new List<ExpressionSyntax>{ c.WhenFalse }).ToList();
    }
    static List<(string text,string[] holes)> Build(ExpressionSyntax n)
    {
        var all=new List<(string text,List<string> holes)>{ ("",new List<string>()) };
        Grow(n);
        return all.Select(a=>(a.text,a.holes.ToArray())).ToList();

        void Put(string s) { for(int i=0;i<all.Count;i++) all[i]=(all[i].text+s,all[i].holes); }
        void Gap(string what)
        {
            for(int i=0;i<all.Count;i++)
            {
                var h=new List<string>(all[i].holes);
                // Dwie wstawki obok siebie to dla słownika jedna.
                if(Regex.IsMatch(all[i].text,@"\{\d+\}$")) { h[^1]+=" + "+what; all[i]=(all[i].text,h); continue; }
                h.Add(what);
                all[i]=(all[i].text+"{"+(h.Count-1)+"}",h);
            }
        }
        void Grow(ExpressionSyntax e)
        {
            while(e is ParenthesizedExpressionSyntax p) e=p.Expression;
            if(e is LiteralExpressionSyntax { Token.Value: string s }) { Put(s); return; }
            if(e is InterpolatedStringExpressionSyntax inter)
            {
                foreach(var part in inter.Contents)
                    if(part is InterpolatedStringTextSyntax t) Put(t.TextToken.ValueText); else Grow(((InterpolationSyntax)part).Expression);
                return;
            }
            if(e is BinaryExpressionSyntax b && b.IsKind(SyntaxKind.AddExpression) && Chain(b)) { Grow(b.Left); Grow(b.Right); return; }
            var options=Options(e);
            if(options==null) { Gap(e.ToString()); return; }
            var before=all; var sum=new List<(string,List<string>)>();
            foreach(var o in options) { all=before.Select(a=>(a.text,new List<string>(a.holes))).ToList(); Grow(o); sum.AddRange(all); }
            all=sum;
        }
    }
    static bool Worth(string s)
    {
        string bare=Regex.Replace(s,@"\{\d+\}","");
        if(!bare.Any(char.IsLetter) || Regex.IsMatch(bare,@"^[IVX\W\d]+$")) return false;
        // Nazwy plików ikon i modeli.
        return !Regex.IsMatch(s,@"^[A-Za-z]+(-([A-Za-z0-9]*|\{\d+\}))+$") && !Regex.IsMatch(s,@"^[a-z]+(\.[a-z]+)+$");
    }
}
