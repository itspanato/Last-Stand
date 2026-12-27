using System;
using UnityEngine;

// Wyniki: jak idzie każdą rasą na każdej mapie, ostatnie mecze i pomoc dla ras z MapAids.
public sealed partial class BattleHud
{
    public bool Ledger;
    bool recent;
    int older;
    const int Listed=7;
    Chronicle Log => game.Chronicle;
    static readonly Color Poor=new Color32(248,186,170,255), Rich=new Color32(192,228,160,255), Plain=new Color32(238,220,186,255);

    public static Rect LedgerKey => Skin.At(Mathf.Max(24,Skin.W*.06f)+346,258,250,52);
    void LedgerButton()
    {
        if(Skin.Key(LedgerKey,Skin.Sand,out var face,16)) { Ledger=true; older=0; noteUntil=0; return; }
        Skin.Icon(Skin.In(face,8,2,42,42),"Korona");
        Skin.Text(Skin.In(face,54,0,186,46),"Wyniki",19,Skin.Ink,TextAnchor.MiddleLeft);
    }
    // Dopisek przy wyborze rasy, gdy na tej mapie dostaje ona złoto na start.
    string AidNote()
    {
        int gold=b.four ? MapAids.Gold(b.land,b.races[0]) : 0;
        return gold>0 ? $"  Tutaj +{gold} złota na start." : "";
    }

    public static Rect LedgerTab(int i) => Skin.At(140+i*158,8,150,46);
    public static Rect LedgerCopy => Skin.At(Skin.W-172,8,162,46);
    public static Rect LedgerPage(int i) => Skin.At(Skin.W-172+i*84,Skin.H-54,78,46);
    static string LandName(string id) => Enum.TryParse<Land>(id,out var l) && (int)l<LandNames.Length ? LandNames[(int)l] : id;
    static Folk FolkOf(string id) => Enum.TryParse<Race>(id,out var r) ? Folk.Of(r) : null;

    static string FaceOf(string id) => (FolkOf(id) ?? Folk.Of(Race.Humans)).heroFace+"-0";

    void LedgerScreen()
    {
        Dim(.62f);
        if(Skin.Button(ShopBack,"Menu",Skin.Sand)) { Ledger=false; return; }
        for(int i=0;i<2;i++)
            if(Skin.Button(LedgerTab(i),i==0?"Rasy i mapy":"Ostatnie",recent==(i==1)?Skin.Gold:Skin.Sand,17)) { recent=i==1; older=0; }
        // Dane trafiają do schowka tylko na życzenie gracza. Gra niczego nie wysyła.
        if(Skin.Button(LedgerCopy,"Kopiuj dane",Skin.Sand,16,Log.matches.Count>0))
        {
            GUIUtility.systemCopyBuffer=Log.Text();
            Say("Dane meczów są w schowku",Skin.Gold);
        }
        if(recent) LedgerList(); else LedgerTable();
        Notice();
    }
    void LedgerTable()
    {
        var t=Log.Table;
        SheetTurner(SheetKey);
        int rows=PerSheet, columns=LandNames.Length+1;
        float side=128, w=(W-32-side)/columns, top=62, head=44, h=(H-top-head-64)/rows;
        for(int c=0;c<columns;c++)
            Skin.Bold(Skin.At(16+side+c*w,top,w-4,head),c==0?"Wszystkie":LandNames[c-1],13.5f,Skin.White,TextAnchor.MiddleCenter);
        for(int r=0;r<rows && r+sheet*PerSheet<Races.Count;r++)
        {
            var race=(Race)(r+sheet*PerSheet);
            float y=top+head+r*h, icon=Mathf.Min(36,h-8);
            var name=Skin.At(16,y,side-4,h-4);
            Skin.Card(name,Skin.Paper);
            Skin.Icon(Skin.In(name,4,(h-4-icon)/2,icon,icon),Folk.Of(race).heroFace+"-0");
            Skin.Text(Skin.In(name,icon+8,0,side-icon-14,h-4),Folk.Of(race).name,13.5f,Skin.Ink,TextAnchor.MiddleLeft,true);
            for(int c=0;c<columns;c++)
            {
                var line=c==0 ? t.All(race) : t.Of((Land)(c-1),race);
                int aid=c==0 ? 0 : MapAids.Gold((Land)(c-1),race);
                var cell=Skin.At(16+side+c*w,y,w-4,h-4);
                Skin.Card(cell,line.games==0 ? new Color(Plain.r,Plain.g,Plain.b,.55f) : line.games<5 ? Plain : line.Rate>=.5f ? Rich : line.Rate<.25f ? Poor : Plain);
                float mid=(h-4)/2;
                if(line.games>0)
                {
                    Skin.Text(Skin.In(cell,0,mid-21,w-4,24),Mathf.RoundToInt((float)(100*line.Rate))+"%",18,Skin.Ink);
                    Skin.Text(Skin.In(cell,0,mid+1,w-4,16),line.wins+" z "+line.games,12,Soft);
                }
                else if(aid==0) Skin.Text(Skin.In(cell,0,0,w-4,h-4),"–",17,Soft);
                if(aid>0) Skin.Text(Skin.In(cell,0,h-20,w-4,15),$"+{aid} złota",11,Plum);
            }
        }
        string left=t.abandoned==0 ? "" : $"  Przerwane, bez wpływu na tabelę: {t.abandoned}.";
        Skin.Bold(Skin.At(16,H-52,W-32,22),t.counted==0 ? "Zagraj mecz na cztery strony, a pojawi się tu wynik." : $"Twoje wygrane w Last Stand. Mecze: {t.counted}.{left}",14.5f,Skin.White);
        if(MapAids.All.Count>0) Skin.Bold(Skin.At(16,H-29,W-32,20),"Fioletowy dopisek: rasa jest słaba na tej mapie, więc zaczyna z dodatkowym złotem.",13,Skin.White);
    }
    void LedgerList()
    {
        var all=Log.matches;
        if(all.Count==0) { Skin.Bold(Skin.At(16,H/2-20,W-32,40),"Nie ma jeszcze żadnego meczu.",20,Skin.White); return; }
        float h=Mathf.Min(58,(H-124)/Listed);
        for(int i=0;i<Listed;i++)
        {
            int at=all.Count-1-older-i;
            if(at<0) break;
            var m=all[at];
            var row=Skin.At(16,62+i*h,W-32,h-4);
            var me=Array.Find(m.seats,s=>s.who==Scores.Human) ?? m.seats[0];
            Skin.Card(row,!m.finished ? Plain : me.place==1 ? Rich : me.place==4 ? Poor : Plain);
            float icon=h-10, w=W-32;
            Skin.Text(Skin.In(row,10,0,118,h-4),!m.finished ? "Przerwany" : me.place==1 ? "Wygrana" : me.place+". miejsce",16,Skin.Ink,TextAnchor.MiddleLeft);
            Skin.Icon(Skin.In(row,128,3,icon,icon),FaceOf(me.race));
            Skin.Text(Skin.In(row,134+icon,0,124,h-4),FolkOf(me.race)?.name ?? me.race,14.5f,Skin.Ink,TextAnchor.MiddleLeft,true);
            Skin.Text(Skin.In(row,266+icon,0,132,h-4),LandName(m.map)+(m.step>0?"\nstopień "+m.step:""),14.5f,Skin.Ink,TextAnchor.MiddleLeft,true);
            float x=404+icon;
            Skin.Text(Skin.In(row,x,0,44,h-4),"Rywale",12,Soft,TextAnchor.MiddleLeft);
            x+=50;
            foreach(var s in m.seats) if(s!=me) { Skin.Icon(Skin.In(row,x,3,icon,icon),FaceOf(s.race)); x+=icon+4; }
            string day=DateTime.TryParse(m.time,System.Globalization.CultureInfo.InvariantCulture,System.Globalization.DateTimeStyles.AdjustToUniversal,out var utc) ? DateTime.SpecifyKind(utc,DateTimeKind.Utc).ToLocalTime().ToString("dd.MM HH:mm") : "";
            Skin.Text(Skin.In(row,w-134,0,124,h-4),Clock(m.seconds)+"  ·  "+day,12.5f,Soft,TextAnchor.MiddleRight);
        }
        if(Skin.Button(LedgerPage(0),"Nowsze",Skin.Sand,14,older>0)) older=Mathf.Max(0,older-Listed);
        if(Skin.Button(LedgerPage(1),"Starsze",Skin.Sand,14,older+Listed<all.Count)) older+=Listed;
        Skin.Bold(Skin.At(16,H-52,W-210,40),$"Mecze {older+1}–{Mathf.Min(all.Count,older+Listed)} z {all.Count}",14.5f,Skin.White,TextAnchor.MiddleLeft);
    }
}
