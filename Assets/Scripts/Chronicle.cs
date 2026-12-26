using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Kronika: zapis wyników Last Stand na urządzeniu, jeden mecz w jednej linii pliku. Nic nie jest wysyłane, bo Courier jest pusty.
// Ten sam plik czyta Tools/Wyniki. Co jest w meczu, opisuje Scores.
public sealed class Chronicle
{
    // Tyle ostatnich meczów trzymamy. Plik skraca się dopiero, gdy urośnie dwa razy.
    public const int Keep=1000;
    public readonly List<Scores.Match> matches=new List<Scores.Match>();
    // Automatyczne testy ekranów nie dopisują niczego do pliku gracza.
    public bool sandbox;
    string path;
    Battle done;
    Scores.Table table;
    public Scores.Table Table => table ??= Scores.Count(matches);

    // ── Wspólna baza graczy, na później ─────────────────────────────────
    // Kto dostarcza paczkę na serwer: dostaje JSON i w głównym wątku zgłasza, czy serwer ją przyjął. Null znaczy, że gra nic nie wysyła.
    public static Action<string,Action<bool>> Courier;
    const string OutboxKey="wyniki.wysylka.v1";
    Outbox.State outbox;
    bool sending;
    Outbox.State Out
    {
        get
        {
            if(outbox!=null) return outbox;
            // Uszkodzony zapis oznacza brak zgody.
            try { outbox=sandbox ? null : JsonUtility.FromJson<Outbox.State>(PlayerPrefs.GetString(OutboxKey,"")); } catch(ArgumentException) { }
            return outbox ??= new Outbox.State();
        }
    }
    public bool Agreed => Out.agreed;
    public int Waiting => Out.waiting.Count;
    void StoreOutbox() { if(sandbox) return; PlayerPrefs.SetString(OutboxKey,JsonUtility.ToJson(Out)); PlayerPrefs.Save(); }
    // Wywoła to dopiero ekran z pytaniem o zgodę, którego jeszcze nie ma.
    public void Agree(bool yes) { if(yes) Outbox.Agree(Out); else Outbox.Withdraw(Out); StoreOutbox(); }
    // Próba po każdym meczu i przy starcie gry. Nieudana paczka czeka na następną próbę.
    public void Send()
    {
        if(Courier==null || sending || !Out.agreed) return;
        var package=Outbox.Pack(Out,matches);
        if(package==null) return;
        sending=true;
        Courier(JsonUtility.ToJson(package),taken=>
        {
            sending=false;
            // Zgoda cofnięta w trakcie wysyłania wyczyściła już kolejkę.
            if(!taken || Out.player!=package.player) return;
            Outbox.Confirm(Out,package);
            StoreOutbox();
            Send();
        });
    }

    public Chronicle() => Read(Path.Combine(Application.persistentDataPath,"wyniki.jsonl"));
    public void Read(string file)
    {
        path=file;
        matches.Clear();
        table=null;
        try
        {
            if(!File.Exists(path)) return;
            var lines=File.ReadAllLines(path);
            foreach(var line in lines)
            {
                // Przerwany zapis psuje najwyżej jedną linię, reszta zostaje.
                try { var m=JsonUtility.FromJson<Scores.Match>(line); if(m?.seats!=null && m.seats.Length>0) matches.Add(m); }
                catch(ArgumentException) { }
            }
            if(matches.Count>Keep) matches.RemoveRange(0,matches.Count-Keep);
            if(lines.Length<=2*Keep) return;
            File.WriteAllText(path+".nowy",Text());
            File.Delete(path);
            File.Move(path+".nowy",path);
        }
        catch(Exception e) when(e is IOException || e is UnauthorizedAccessException) { Debug.LogWarning("Wyniki meczów: "+e.Message); }
    }
    public string Text()
    {
        var s=new System.Text.StringBuilder();
        foreach(var m in matches) s.Append(JsonUtility.ToJson(m)).Append('\n');
        return s.ToString();
    }
    // Wywoływane po każdej klatce bitwy i raz przy wyjściu z niej, wtedy z leaving.
    public void Track(Battle b,bool leaving=false)
    {
        if(b==done || b==null || !Glory.Pays(b) || b.Choosing || !b.Ended && !leaving) return;
        done=b;
        Add(Scores.Of(b,Scores.Game,Application.version,DateTime.UtcNow,0));
    }
    public void Add(Scores.Match m)
    {
        matches.Add(m);
        if(matches.Count>Keep) matches.RemoveAt(0);
        table=null;
        if(Outbox.Add(Out,m)) StoreOutbox();
        if(sandbox) { Send(); return; }
        // Nowa linia także z przodu: oddziela mecz od niedokończonej linii po nagłym wyłączeniu telefonu. Puste linie nic nie znaczą.
        try { File.AppendAllText(path,"\n"+JsonUtility.ToJson(m)+"\n"); }
        catch(Exception e) when(e is IOException || e is UnauthorizedAccessException) { Debug.LogWarning("Wyniki meczów: "+e.Message); }
        Send();
    }
}
