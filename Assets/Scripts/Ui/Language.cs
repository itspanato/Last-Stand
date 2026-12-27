using System.Collections.Generic;
using UnityEngine;

// Język gry. Kod składa wszystko po polsku, a Skin pyta tutaj o każdy napis tuż przed narysowaniem.
// Pliki leżą w Resources/Jezyki i powstają przez Tools/Tlumacz. Język z „gotowy: nie” nie istnieje dla gracza.
public static class Language
{
    const string Key="game.language", Polish="pl", Folder="Jezyki";
    static readonly List<string> codes=new List<string>();
    static readonly Dictionary<string,Words> all=new Dictionary<string,Words>();
    static Words words;
    public static string Code { get; private set; }=Polish;
    // Czy jest w czym wybierać.
    public static bool Choice => codes.Count>1;
    // Nazwa języka jest napisana w tym języku, więc nie ma jej w słowniku.
    public static string Name => words==null ? "Polski" : words.name;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Begin()
    {
        codes.Clear(); all.Clear(); words=null; Code=Polish;
        codes.Add(Polish);
        foreach(var file in Resources.LoadAll<TextAsset>(Folder))
        {
            var w=Words.Parse(file.text);
            all[file.name]=w;
            if(w.ready) codes.Add(file.name);
        }
        string want=PlayerPrefs.GetString(Key,"");
#if LASTSTAND_SHOTS
        // Test w grze: -jezyk en pokazuje także niegotowy język, a -jezyk test sprawdza, czy słownik zna każdy napis.
        var a=System.Environment.GetCommandLineArgs();
        int at=System.Array.IndexOf(a,"-jezyk");
        want=at<0 ? Polish : a[at+1];
        if(want==Trial) foreach(var w in all.Values) { all[Trial]=w.Trial(); break; }
        int to=System.Array.IndexOf(a,"-shots");
        if(want==Trial && to>=0) Application.quitting+=()=>System.IO.File.WriteAllLines(System.IO.Path.Combine(a[to+1],"braki.txt"),Unknown);
        if(all.ContainsKey(want) && !codes.Contains(want)) codes.Add(want);
#endif
        Use(codes.Contains(want) ? want : Guess());
    }
    // Pierwsze uruchomienie: język telefonu, a gdy go nie ma, angielski.
    static string Guess()
    {
        string phone=Application.systemLanguage switch { SystemLanguage.Polish=>Polish, SystemLanguage.English=>"en", SystemLanguage.German=>"de", SystemLanguage.French=>"fr", SystemLanguage.Spanish=>"es", SystemLanguage.Italian=>"it",
            SystemLanguage.Portuguese=>"pt", SystemLanguage.Czech=>"cs", SystemLanguage.Ukrainian=>"uk", SystemLanguage.Russian=>"ru", SystemLanguage.Turkish=>"tr", _=>"en" };
        return codes.Contains(phone) ? phone : codes.Contains("en") ? "en" : Polish;
    }
    static void Use(string code) { Code=code; words=code==Polish ? null : all[code]; }
    public static void Next()
    {
        Use(codes[(codes.IndexOf(Code)+1)%codes.Count]);
        PlayerPrefs.SetString(Key,Code);
        PlayerPrefs.Save();
    }
    public static string Say(string s) => words==null || string.IsNullOrEmpty(s) || s==words.name ? s : words.Say(s);
#if LASTSTAND_SHOTS
    public const string Trial="test";
    // Napisy z ekranu, których nie zna plik języka.
    public static IEnumerable<string> Unknown => (IEnumerable<string>)words?.unknown ?? new string[0];
#endif
}
