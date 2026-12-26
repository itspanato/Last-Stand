using System;
using System.Collections.Generic;

// Kolejka wyników do wspólnej bazy wszystkich graczy. Bez Unity, więc te same zasady może mieć serwer.
// Dziś nikt nic nie wysyła: nie ma serwera ani pytania o zgodę, więc agreed jest zawsze fałszem i kolejka stoi pusta.
public static class Outbox
{
    [Serializable]
    public sealed class State
    {
        public int version=1;
        // Zgoda gracza. Bez niej nic nie trafia do kolejki, a mecze sprzed zgody nigdy nie zostaną wysłane.
        public bool agreed;
        // Losowy numer nadany przy zgodzie. Nie pochodzi od telefonu, konta ani reklam. Mówi tylko, które mecze są od jednego gracza.
        public string player="";
        public List<string> waiting=new List<string>();
    }
    // Jedna paczka dla serwera. Serwer pomija mecz, którego id już zna, więc ponowne wysłanie niczego nie psuje.
    [Serializable]
    public sealed class Package { public int version=1; public string player; public Scores.Match[] matches; }
    public const int Batch=50, Limit=1000;

    public static void Agree(State s) { if(s.agreed) return; s.agreed=true; s.player=Guid.NewGuid().ToString("N"); s.waiting.Clear(); }
    // Numer znika z telefonu. Serwer musi osobno usunąć mecze zapisane pod nim.
    public static void Withdraw(State s) { s.agreed=false; s.player=""; s.waiting.Clear(); }
    public static bool Add(State s,Scores.Match m)
    {
        if(!s.agreed) return false;
        s.waiting.Add(m.id);
        if(s.waiting.Count>Limit) s.waiting.RemoveRange(0,s.waiting.Count-Limit);
        return true;
    }
    // Najstarsze czekające mecze albo null. Zostają w kolejce, dopóki serwer nie potwierdzi odbioru.
    public static Package Pack(State s,List<Scores.Match> matches)
    {
        if(!s.agreed || s.waiting.Count==0) return null;
        // Mecze, których nie ma już na urządzeniu, nie blokują kolejki.
        s.waiting.RemoveAll(id=>!matches.Exists(m=>m.id==id));
        var list=new List<Scores.Match>();
        foreach(var id in s.waiting)
        {
            if(list.Count==Batch) break;
            // Do siły ras wystarczy dzień, więc godzina gry zostaje na telefonie.
            var m=matches.Find(x=>x.id==id).Copy();
            if(m.time.Length>10) m.time=m.time.Substring(0,10);
            list.Add(m);
        }
        return list.Count==0 ? null : new Package { player=s.player,matches=list.ToArray() };
    }
    public static void Confirm(State s,Package p) => s.waiting.RemoveAll(id=>Array.Exists(p.matches,m=>m.id==id));
}
