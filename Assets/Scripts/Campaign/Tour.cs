using System.Collections.Generic;
using UnityEngine;

// Stan kampanii w grze: zapisy, otwarty ekran i trwająca misja. Zasady i liczby są w Campaign.
public sealed class Tour
{
    public enum Page { Races, Map, Upgrades, Talents }
    const string Key="kampania.v1";
    public readonly Campaign.Book book;
    public Race race;
    public Page page;
    // Wybrana misja na planszy świata, -1 to żadna.
    public int card=-1;
    public bool open, asking;
    // Trwająca misja. Null poza bitwą kampanii.
    public Campaign.Mission mission;
    public Campaign.Result result;
    public readonly List<Race> news=new List<Race>();
    float counted, unsaved;

    public Campaign.Save Save => book.Of(race);
    public Campaign.Mission[] Path => Campaign.Path(race);
    public int Index => Campaign.Index(race,mission);

    static Dictionary<string,Scene> scenes;
    public static Dictionary<string,Scene> Scenes => scenes ??= Scene.Read(Resources.Load<TextAsset>("Kampania/Scenki").text);
    public static Scene SceneOf(Campaign.Mission m) => Scenes.TryGetValue(m.id,out var s) ? s : null;
    public static Texture2D Picture(string name) => Resources.Load<Texture2D>("Kampania/"+name);

    public Tour()
    {
        string json=PlayerPrefs.GetString(Key,"");
        try { book=json=="" ? null : JsonUtility.FromJson<Campaign.Book>(json); }
        catch(System.Exception e)
        {
            // Uszkodzony zapis zostaje pod osobnym kluczem, żeby dało się go odzyskać.
            Debug.LogError("Zapis kampanii jest uszkodzony: "+e.Message);
            PlayerPrefs.SetString(Key+".uszkodzony",json);
        }
        book ??= new Campaign.Book();
        book.Of(Race.Humans);
        Campaign.Unlock(book);
    }
    public void Store()
    {
        unsaved=0;
        PlayerPrefs.SetString(Key,JsonUtility.ToJson(book));
        PlayerPrefs.Save();
    }
    public void Show(Page p) { page=p; card=-1; asking=false; }
    public void Enter(Race r) { race=r; Show(Page.Map); }

    public void Begin(Campaign.Mission m) { mission=m; result=null; counted=0; }
    // Wywoływane po każdej klatce bitwy.
    public void Track(Battle b)
    {
        if(mission==null || result!=null) return;
        float gone=b.elapsed-counted;
        if(gone>0)
        {
            counted=b.elapsed;
            Campaign.Pass(race,Save,mission,b,gone);
            unsaved+=gone;
        }
        if(b.Ended)
        {
            result=Campaign.Finish(book,race,mission,b.hp[0]>0);
            news.AddRange(result.unlocked);
            Store();
        }
        else if(unsaved>=10) Store();
    }
    public void Finish() { mission=null; result=null; open=true; Show(Page.Map); Store(); }
}
