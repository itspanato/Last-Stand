using UnityEngine;

// Pełne ekrany: menu, wybór perku, pauza i wyniki. W tle zawsze żyje mapa.
public sealed partial class BattleHud
{
    static readonly string[] Perks={ "—","Zakon Rycerski","Kusznicy","Kapłani","Gwardia Królewska","Wojenne Obozy","Sztandar Króla" };
    static readonly string[] PerkFaces={ "","Rycerz-0","Kusznik-0","Kaplan-0","Halabardnik-0","Oboz-0","Straznik-0" };
    // Każdy perk ma swoją najmocniejszą fazę meczu.
    static readonly string[] Phases={ "początek","środek","koniec","środek","początek","koniec" };
    static readonly string[] Effects={
        "Rycerz w każdej linii od pierwszej fali. Broń biała do poziomu VIII.",
        "Bełt przebija do 3 wrogów w linii. Dystans do poziomu VIII.",
        "Kapłani zamiast magów leczą rannych. Magia do poziomu VIII.",
        "2 włóczników: +50% na ciężkich i bohaterów. Broń biała do VIII.",
        "Obóz daje 4 złota i wzmacnia posiłki o 10%. Posiłki do poziomu V.",
        "Atak wokół bohatera +1, na końcu +6. Bohater do poziomu 11."
    };
    void Dim(float a) { Skin.Fill(new Rect(0,0,Screen.width,Screen.height),new Color(.09f,.05f,.03f,a)); Skin.Zone(new Rect(0,0,Screen.width,Screen.height)); }

    public void Menu(IGame g)
    {
        Setup(g);
        Dim(.18f);
        float x=Mathf.Max(24,W*.06f);
        Skin.Icon(Skin.At(x+118,18,92,72),"Korona");
        Skin.Bold(Skin.At(x,78,330,64),"LAST STAND",56,Skin.Gold);
        Skin.Bold(Skin.At(x,142,330,24),"Obroń zamek, zburz trzy pozostałe",16,Skin.White);
        if(Skin.Key(Skin.At(x,182,330,84),Skin.Green,out var face,20)) { g.Play(null,true); return; }
        Skin.Icon(Skin.In(face,8,4,68,68),"Zamek-IV-0");
        Skin.Bold(Skin.In(face,78,8,240,38),"Graj",32,Skin.White);
        Skin.Text(Skin.In(face,78,46,240,22),"4 strony, 3 linie",15,Skin.Ink);
        Skin.Bold(Skin.At(x,276,330,24),"Pojedynek: wybierz styl rywala",15,Skin.White);
        string[] icons={ "Targ","Wrecz","Magia" };
        for(int i=0;i<3;i++)
        {
            if(Skin.Key(Skin.At(x+i*111,302,108,78),Skin.Sand,out face,14)) { g.Play((Opening)i,false); return; }
            Skin.Icon(Skin.In(face,31,2,42,42),icons[i]);
            Skin.Text(Skin.In(face,3,46,98,22),Openings[i],14.5f,Skin.Ink);
        }
        if(Skin.Button(Skin.At(x,392,160,46),"Swobodne testy",Skin.Sand,15)) { g.Play(null,false); return; }
        Skin.Bold(Skin.At(x+170,392,160,46),"wersja "+Application.version,13,Skin.Sand,TextAnchor.MiddleRight);
    }

    void ChoosePerk()
    {
        Dim(.55f);
        float x=(W-836)/2;
        Skin.Bold(Skin.At(x,6,600,46),"Wybierz perk na ten mecz",27,Skin.Gold,TextAnchor.MiddleLeft);
        if(Skin.Button(Skin.At(x+716,8,120,44),"Menu",Skin.Sand)) { game.Menu(); return; }
        for(int i=0;i<6;i++)
        {
            var perk=(Perk)(i+1);
            var r=Skin.At(x+i%3*280,60+i/3*(H/2-30),276,H/2-36);
            bool open=b.Available(perk);
            bool hit=Skin.Tap(r,out bool down);
            if(down) r=Skin.Grow(r,-3);
            Skin.Sheet(r);
            Skin.Card(Skin.In(r,10,10,98,110),new Color32(190,218,250,255),12);
            Skin.Icon(Skin.In(r,11,14,96,96),PerkFaces[i+1],1,!open);
            Skin.Text(Skin.In(r,116,12,150,48),Perks[i+1],19,Skin.Ink,TextAnchor.MiddleLeft,true);
            for(int k=0;k<3;k++)
            {
                bool on=Phases[i]==(k==0?"początek":k==1?"środek":"koniec");
                var p=Skin.In(r,116+k*50,68,47,12);
                Skin.Fill(p,Skin.Ink,6); Skin.Fill(Skin.Grow(p,-1.5f),on?Skin.Green:new Color32(196,166,126,255),6);
            }
            Skin.Text(Skin.In(r,116,84,152,34),open?"Najmocniejszy: "+Phases[i]:"Tylko na 4 strony",12,Soft,TextAnchor.UpperLeft);
            Skin.Text(Skin.In(r,14,124,250,r.height/Skin.U-134),Effects[i],14,Skin.Ink,TextAnchor.UpperLeft,true);
            if(!open) Skin.Fill(r,new Color(.2f,.15f,.1f,.45f),16);
            if(hit && open) { b.Choose(0,perk); game.Base(); return; }
        }
    }

    public void ConfirmExit(IGame g)
    {
        Setup(g);
        Dim(.5f);
        var r=Skin.At(W/2-190,H/2-130,380,260);
        Skin.Sheet(r,20);
        Skin.Text(Skin.In(r,0,16,380,40),"Pauza",27,Skin.Ink);
        Skin.Text(Skin.In(r,20,54,340,28),"Wyjście i restart kończą tę bitwę.",14.5f,Soft);
        if(Skin.Button(Skin.In(r,24,92,332,64),"Graj dalej",Skin.Green,23)) { g.Resume(); return; }
        if(Skin.Button(Skin.In(r,24,168,162,60),"Od nowa",Skin.Sand,17)) { g.Restart(); return; }
        if(Skin.Button(Skin.In(r,194,168,162,60),"Menu główne",Skin.Sand,17)) g.Leave();
    }

    int Average => activeSeconds>0 ? Mathf.RoundToInt(activeFrames/activeSeconds) : 0;
    void Results()
    {
        Dim(.45f);
        int n=b.Sides;
        float h=236+n*44;
        var r=Skin.At(W/2-330,(H-h)/2,660,h);
        Skin.Sheet(r,20);
        bool won=b.hp[0]>0;
        Skin.Icon(Skin.In(r,20,12,64,64),won?"Korona":"Czaszka");
        Skin.Text(Skin.In(r,96,12,360,40),b.Outcome,30,won?new Color32(196,112,16,255):Skin.Red,TextAnchor.MiddleLeft);
        Skin.Text(Skin.In(r,96,50,470,24),$"Czas {Clock(b.elapsed)}  ·  straty {b.playerLosses}  ·  szczyt {b.PeakUnits} jednostek  ·  {Average} FPS",13.5f,Soft,TextAnchor.MiddleLeft);
        if(Skin.Key(Skin.In(r,600,12,46,44),Skin.Red,out var face)) { results=false; return; }
        Skin.Text(face,"×",30,Skin.White);
        string[] head={ "Zamek","Pokonani","Obozy","Złoto z obozów" };
        for(int i=0;i<(b.four?4:2);i++) Skin.Text(Skin.In(r,210+i*108,82,104,22),head[i],13,Soft);
        for(int t=0;t<n;t++)
        {
            var row=Skin.In(r,16,106+t*44,628,41);
            Skin.Card(row,Color.Lerp(Skin.Side(t),Skin.Paper,t==0?.45f:.68f));
            Skin.Icon(Skin.In(row,6,1,38,38),b.hp[t]>0?$"Zamek-{Levels[CastleRank(b,t)]}-{t}":"Czaszka");
            Skin.Text(Skin.In(row,54,0,140,41),Teams[t],17,Skin.Ink,TextAnchor.MiddleLeft);
            Skin.Text(Skin.In(row,194,0,104,41),Mathf.Max(0,b.hp[t]).ToString(),17,Skin.Ink);
            Skin.Text(Skin.In(row,302,0,104,41),b.kills[t].ToString(),17,Skin.Ink);
            if(!b.four) continue;
            Skin.Text(Skin.In(row,410,0,104,41),b.captures[t].ToString(),17,Skin.Ink);
            Skin.Text(Skin.In(row,518,0,104,41),b.campGold[t].ToString(),17,Skin.Ink);
        }
        float y=h-86;
        if(Skin.Button(Skin.In(r,20,y+6,306,62),"Zagraj ponownie",Skin.Green,21)) { game.Restart(); return; }
        if(Skin.Button(Skin.In(r,334,y+6,306,62),"Menu główne",Skin.Sand,19)) game.Leave();
    }
}
