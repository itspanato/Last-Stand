using UnityEngine;

public partial class BattleHud
{
    static readonly string[] Directions={"Zachód","Północ","Wschód","Południe"};
    static readonly string[] Teams={"Niebiescy","Czerwoni","Złoci","Zieloni"};
    bool campList, results, finished;
    Rect CampPanel => Box(bar,0,108,392,288);
    Rect Score => Box(bar,125,107,622,349);

    public void OpenCamps()
    {
        results=false;
        campList=true;
        observer=0;
        shop=-1;
    }

    static string GuardBoost(Battle b) => b.CampBonus(0)==0 ? "bez premii · zdobądź obóz" :
        $"+{10*b.CampBonus(0)}% siły · co {b.GuardPeriod(0):0.0} s".Replace('.',',');

    void ListCamps(Battle b,System.Action<int> visit)
    {
        var r=CampPanel;
        Fill(r,Slate);
        Text(Box(r,4,4,329,40),$"Obozy {b.Owned(0)}/4   ·   Zysk {b.campGold[0]} złota",Gold,18);
        if(Button(Box(r,339,4,48,40),"×",Key)) { campList=false; return; }
        for(int i=0;i<4;i++)
        {
            var c=b.camps[i];
            int y=50+46*i;
            if(Button(Box(r,6,y,115,41),Directions[i],Key)) { visit(6+i); campList=false; }
            string owner=c.Owner<0?"Neutralny":Teams[c.Owner];
            Text(Box(r,121,y,117,41),owner,c.Owner<0?Color.white:SideColor(c.Owner),16);
            string state=c.Contested?"Spór":c.Challenger>=0?$"{100*c.Progress/Camp.CaptureTicks}%":
                c.Owner<0?"Wolny":$"+{b.CampPay(c.Owner)} złota/s";
            Text(Box(r,238,y,148,41),state,c.Challenger>=0?SideColor(c.Challenger):Gold,17);
        }
        Text(Box(r,4,234,384,24),"Ciężka piechota lub Strażnik · 2 s w kręgu",Color.white,16);
        Text(Box(r,4,258,384,24),b.CampZeal>0?$"Każdy obóz: +{b.CampZeal}% ataku całej armii":b.magic[0].Choice==Perk.Camps?
            $"Posiłki {GuardBoost(b)}":$"Od {Battle.ZealStart/60}. minuty każdy obóz wzmacnia atak armii",Gold,15);
    }

    void ShowResults(Battle b,System.Action restart,System.Action menu)
    {
        var r=Score;
        Fill(r,Slate);
        Fill(Box(r,0,0,622,3),Gold);
        Text(Box(r,8,7,550,43),$"{b.Outcome}   ·   {(int)b.elapsed/60}:{(int)b.elapsed%60:00}",Gold,22);
        if(Button(Box(r,564,6,50,43),"×",Key)) results=false;
        Text(Box(r,4,269,614,28),$"Szczyt: {b.PeakUnits} jednostek    ·    Średnio {AverageFps} FPS    ·    Straty: {b.playerLosses}",Gold,16);
        if(Button(Box(r,8,300,300,43),"Zagraj ponownie",Blue)) { restart(); return; }
        if(Button(Box(r,314,300,300,43),"Menu główne",Key)) { menu(); return; }
        Text(Box(r,6,51,140,34),"Strona",Color.white,16);
        Text(Box(r,146,51,95,34),"Zamek",Color.white,16);
        Text(Box(r,241,51,118,34),"Eliminacje",Color.white,16);
        Text(Box(r,359,51,115,34),"Przejęcia",Color.white,16);
        Text(Box(r,474,51,142,34),"Złoto z obozów",Color.white,16);
        for(int t=0;t<4;t++)
        {
            int y=86+45*t;
            Fill(Box(r,6,y,610,1),Key);
            Text(Box(r,6,y,140,44),Teams[t],SideColor(t),18);
            Text(Box(r,146,y,95,44),b.hp[t].ToString(),Color.white,18);
            Text(Box(r,241,y,118,44),b.kills[t].ToString(),Color.white,18);
            Text(Box(r,359,y,115,44),b.captures[t].ToString(),Color.white,18);
            Text(Box(r,474,y,142,44),b.campGold[t].ToString(),Gold,18);
        }
    }
}
