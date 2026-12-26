using System;
using System.Collections.Generic;

// Mała pomoc dla rasy, która na jednej mapie wypada tragicznie. Rasa zostaje taka sama, zmienia się tylko jej początek na tej mapie.
// Pomoc dostaje każdy, kto gra tą rasą: gracz i komputer. Działa tylko w Last Stand, nie w pojedynku ani w kampanii.
public sealed class MapAid
{
    public Land land;
    public Race race;
    // Dodatkowe złoto na start w procentach zwykłego. 100 znaczy dwa razy więcej.
    public int gold;
}
public static class MapAids
{
    // ── Lista pomocy ────────────────────────────────────────────────────
    // Jedna linia to jedna rasa na jednej mapie. Kto jej potrzebuje, podpowiada Tools/Wyniki. Przykład:
    // new MapAid { land=Land.Desert,race=Race.Undead,gold=50 },
    public static readonly List<MapAid> All=new List<MapAid>
    {
    };
    // Większa pomoc zmieniałaby rasę, a nie jej początek.
    public const int MaxGold=100;

    public static MapAid Of(Land land,Race race) => All.Find(x=>x.land==land && x.race==race);
    // Ile złota dochodzi na start.
    public static int Gold(Land land,Race race) => Economy.StartGold*(Of(land,race)?.gold ?? 0)/100;
}

public partial class Battle
{
    void Assist()
    {
        if(!four || arena!=null) return;
        for(int t=0;t<Sides;t++) economies[t].Aid(MapAids.Gold(land,races[t]));
    }
}
