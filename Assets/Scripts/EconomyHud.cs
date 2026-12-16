using UnityEngine;

public partial class BattleHud
{
    static readonly string[] Openings = { "Gospodarka", "Wojsko", "Technologie" };
    static readonly string[] Levels = { "I", "II", "III" };
    bool match;
    int shop = -1;
    Rect Dock => new Rect(bar.xMax - 474 * scale, Screen.height - Screen.safeArea.yMin - 68 * scale, 474 * scale, 56 * scale);
    Rect Shop => Box(Dock, 0, -184, 474, 180);

    public void Menu(System.Action<Opening?> start)
    {
        Layout();
        label ??= new GUIStyle { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
        var r = new Rect(bar.center.x - 306 * scale, Screen.height - Screen.safeArea.center.y - 156 * scale,
                         612 * scale, 312 * scale);
        Fill(r, Slate);
        Fill(Box(r,0,0,612,3),Gold);
        Text(Box(r,0,16,612,46),"LAST STAND   /   0.0.4", Gold, 28);
        Text(Box(r,0,64,612,32),"Mecz z ekonomią   ·   wybierz otwarcie rywala", Color.white, 19);
        for (int i = 0; i < 3; i++)
            if (Button(Box(r,18+i*194,108,188,58), Openings[i], Blue)) start((Opening)i);
        Text(Box(r,0,176,612,34),"Grasz niebieskimi. Wydaj 120 złota i wznów bitwę.", Color.white, 17);
        Fill(Box(r,18,221,576,1),Key);
        if (Button(Box(r,18,237,576,56),"Swobodne testy",Key)) start(null);
    }

    void Wallet(Battle b, bool ended, System.Action focusBase)
    {
        var e = b.economies[0];
        Fill(Box(bar,10,66,852,1),Key);
        Text(Box(bar,8,66,222,34),$"Złoto {e.Gold}   +{e.Income}/s",Gold,18);
        string status = ended ? (b.hp[0] == b.hp[1] ? "Remis" : b.hp[0] > 0 ? "Zwycięstwo" : "Porażka")
                              : $"Fala {b.Wave+1} za {b.UntilWave:0.0} s";
        Text(Box(bar,230,66,216,34),status,Color.white,18);
        if (!ended && b.Threat(0))
        {
            if (Button(Box(bar,446,66,180,34),"!   Do obrony",Red))
            {
                b.selected = null;
                shop = 2;
                focusBase();
            }
        }
        else Text(Box(bar,446,66,180,34),$"Straty {b.kills[1]} / {b.kills[0]}",Blue,17);
        Text(Box(bar,626,66,240,34),"Rywal · "+Openings[(int)b.opponent.Value],Red,17);
    }

    public void SelectShop(int index) => shop = index;

    void DrawShop(Battle b)
    {
        var e = b.economies[0];
        var dock = Dock;
        Fill(dock,Slate);
        if (Button(Box(dock,5,4,148,48),"Zamek",shop==0?Gold:Key))
            shop = shop==0 ? -1 : 0;
        if (Button(Box(dock,158,4,166,48),b.gateHp[0]==0?"Ruiny · 10 s":"Koszary "+Levels[e.Barracks-1],shop==1?Gold:Key))
            shop = shop==1 ? -1 : 1;
        if (Button(Box(dock,329,4,140,48),"Obrona",shop==2?Gold:Key))
            shop = shop==2 ? -1 : 2;
        if (shop < 0) return;
        var r = Shop;
        Fill(r,Slate);
        if (shop == 2)
        {
            Help(b,Aid.Castle,$"Zamek {b.hp[0]}/1200");
            Help(b,Aid.Barracks,$"Koszary {b.gateHp[0]}/{Battle.BarracksMax}");
            Help(b,Aid.Guards,"2 piechurów + łucznik");
        }
        else if (shop == 0)
        {
            Offer(b,0,Upgrade.Market,e.Market==2 ? "Targ II  ·  10/s" :
                $"Targ {Levels[e.Market]}  ·  {e.Income} → {Economy.IncomeAt(e.Market+1)}/s");
            Offer(b,1,Upgrade.Attack,"Atak armii  +2");
            Offer(b,2,Upgrade.Armor,"Pancerz armii  +1");
        }
        else
        {
            Text(Box(r,0,4,474,36),$"Fala {b.Wave+1}   ·   Koszary {Levels[e.Barracks-1]}",Blue);
            Text(Box(r,0,41,474,34),"3 piechurów   ·   2 łuczników",Color.white,18);
            Text(Box(r,0,74,474,34),e.Barracks==1?"Bez wsparcia":e.Barracks==2?
                 "1 ciężki piechur":"1 ciężki piechur   ·   1 mag",Color.white,18);
            if (b.gateHp[0]==0)
                Text(Box(r,0,114,474,52),"Koszary utracone  ·  fale co 10 s",Red,18);
            else Offer(b,2,Upgrade.Barracks,e.Barracks==1?"II   +1 ciężki piechur":"III   +1 mag");
        }
    }

    void Help(Battle b, Aid aid, string title)
    {
        float y = 6 + (int)aid*57;
        int cost = Battle.Price(aid), wait = b.Cooldown(0,aid);
        int missing = cost-b.economies[0].Gold;
        Text(Box(Shop,4,y,216,52),title,Color.white,17);
        var r = Box(Shop,224,y,244,52);
        if (aid==Aid.Barracks && b.gateHp[0]==0) Text(r,"Ruiny",Red,17);
        else if (wait>0) Text(r,$"Za {wait} s",Gold,17);
        else if (!b.CanAid(0,aid)) Text(r,aid==Aid.Guards?"Limit armii":"Pełne zdrowie",Blue,17);
        else if (missing>0) Text(r,$"Koszt {cost}  ·  brak {missing}",Gold,17);
        else if (Button(r,aid==Aid.Guards?$"Posiłki za {cost}":$"+200 HP za {cost}",Gold)) b.Support(0,aid);
    }

    void Offer(Battle b, int row, Upgrade item, string title)
    {
        var e = b.economies[0];
        int cost = e.Cost(item), missing = cost - e.Gold;
        float y = 6 + row*57;
        Text(Box(Shop,4,y,216,52),title,Color.white,18);
        if (cost == 0)
            Text(Box(Shop,224,y,244,52),"Aktywne",Blue,18);
        else if (missing > 0)
            Text(Box(Shop,224,y,244,52),$"Koszt {cost}  ·  brak {missing}",Gold,17);
        else if (Button(Box(Shop,224,y,244,52),$"Kup za {cost}",Gold))
            b.Buy(0,item);
    }
}
