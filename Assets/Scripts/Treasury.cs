using UnityEngine;

// Skarbiec gracza: zapis Chwały na urządzeniu i wynik ostatniego meczu. Zasady i liczby są w Glory.
public sealed class Treasury
{
    const string Key="chwala.v1";
    public Glory.Save save;
    // Nagroda za właśnie skończony mecz. Null, dopóki trwa albo gdy nie płaci.
    public Glory.Result result;
    // Stopień drabiny zdobyty w tym meczu po raz pierwszy i nowa odznaka rasy. Zero, gdy nic nie doszło.
    public int climbed, badge;
    // Automatyczne testy ekranów grają na zapisie w pamięci i nie ruszają zapisu gracza.
    public bool sandbox;

    public int Amount => save.glory;
    public bool Owns(Race race) => Glory.Owns(save,race);

    public Treasury()
    {
        Read();
        Visit();
    }
    public void Read()
    {
        string json=PlayerPrefs.GetString(Key,"");
        save=null;
        try { save=json=="" ? null : JsonUtility.FromJson<Glory.Save>(json); }
        catch(System.Exception e)
        {
            // Uszkodzony zapis zostaje pod osobnym kluczem, żeby dało się go odzyskać.
            Debug.LogError("Zapis Chwały jest uszkodzony: "+e.Message);
            PlayerPrefs.SetString(Key+".uszkodzony",json);
        }
        save ??= new Glory.Save();
        if(Champions.Find(save.rented)==null) Glory.Return(save);
    }
    void Store()
    {
        if(sandbox) return;
        PlayerPrefs.SetString(Key,JsonUtility.ToJson(save));
        PlayerPrefs.Save();
    }
    static int Today => Glory.Day(System.DateTime.Now);
    // Nowy dzień dolicza premię. Wołane przy starcie i przy każdym wejściu do menu.
    public void Visit()
    {
        if(save.day==Today) return;
        Glory.Visit(save,Today);
        Store();
    }
    public void Begin() { result=null; climbed=badge=0; }
    // Mapa i karty na drabinie. Zapisują się od razu, więc zamknięcie gry nie daje innych.
    static readonly System.Random dice=new System.Random();
    public void Deal()
    {
        if(Glory.Dealt(save)) return;
        Glory.Deal(save,dice);
        Store();
    }
    // Wywoływane po każdej klatce bitwy. Nagroda zapisuje się od razu, więc zamknięcie gry jej nie zabiera.
    public void Track(Battle b)
    {
        // Wypożyczony bohater jest na jeden mecz: liczy się od wyboru perku, więc „od nowa” zaczyna się już bez niego.
        if(save.rented!="" && !b.Choosing && b.champion!=null && b.champion.id==save.rented) { Glory.Return(save); Store(); }
        if(result!=null || !b.Ended || !Glory.Pays(b)) return;
        result=Glory.Finish(save,Glory.Place(b),Today);
        if(b.step>0)
        {
            int before=Glory.Won(save,b.races[0]);
            if(result.place==1 && Glory.Climb(save,b.races[0],b.step)) climbed=b.step;
            if(Glory.Won(save,b.races[0])>before) badge=b.step;
            // Skończony mecz, wygrany czy nie, przynosi nową mapę i nowe karty.
            Glory.Deal(save,dice);
        }
        Store();
    }
    public Champion HeroOf(Race race) => Glory.HeroOf(save,race);
    bool Kept(bool done) { if(done) Store(); return done; }
    public bool Buy(Champion c) => Kept(Glory.BuyHero(save,c));
    public bool Rent(Champion c) => Kept(Glory.Rent(save,c));
    public bool Choose(Champion c) => Kept(Glory.Choose(save,c));
    public bool Buy(Race race)
    {
        if(!Glory.Buy(save,race)) return false;
        Store();
        return true;
    }
}
