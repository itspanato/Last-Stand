using UnityEngine;

// Pełne ekrany: menu, wybór perku, pauza i wyniki. W tle zawsze żyje mapa.
public sealed partial class BattleHud
{
    void Dim(float a) { Skin.Fill(new Rect(0,0,Screen.width,Screen.height),new Color(.09f,.05f,.03f,a)); Skin.Zone(new Rect(0,0,Screen.width,Screen.height)); }

    public void Menu(IGame g)
    {
        Setup(g);
        if(Shop) { ShopScreen(); return; }
        if(Lands) { LandScreen(); return; }
        if(Climbing) { LadderScreen(); return; }
        if(Ledger) { LedgerScreen(); return; }
        if(g.Welcome) { Invite(); return; }
        Dim(.18f);
        float x=Mathf.Max(24,W*.06f);
        Skin.Icon(Skin.At(x+125,6,80,62),"Korona");
        Skin.Bold(Skin.At(x,56,330,64),"LAST STAND",56,Skin.Gold);
        Skin.Bold(Skin.At(x,118,330,24),"Obroń zamek, zburz trzy pozostałe",16,Skin.White);
        // Jeden wybór dla całej gry: działa w bitwie czterech stron i w pojedynku.
        Skin.Bold(Skin.At(x,148,74,42),"Rywale",16,Skin.White,TextAnchor.MiddleLeft);
        for(int i=0;i<2;i++)
        {
            bool on=(int)g.Level==i;
            if(Skin.Key(LevelTab(i),on?Skin.Gold:Skin.Sand,out var tab) && !on) { g.Set((Level)i); return; }
            Skin.Text(tab,LevelNames[i],15.5f,Skin.Ink);
        }
        if(Skin.Key(Skin.At(x,198,330,78),Skin.Green,out var face,20)) { Lands=true; return; }
        Skin.Icon(Skin.In(face,8,3,64,64),Folk.Of(g.Race).Castle(3)+"-0");
        Skin.Bold(Skin.In(face,78,5,240,38),"Graj",32,Skin.White);
        Skin.Text(Skin.In(face,78,43,240,22),$"4 strony, 7 map, {Races.Count} ras",15,Skin.Ink);
        GloryButton();
        if(Shop) return;
        LessonButton();
        if(g.Teaching) return;
        LedgerButton();
        if(Ledger) return;
        LadderButton();
        if(Climbing) return;
        Skin.Bold(Skin.At(x,282,330,24),"Pojedynek: wybierz styl rywala",15,Skin.White);
        string[] icons={ "Targ","Wrecz","Magia" };
        for(int i=0;i<3;i++)
        {
            if(Skin.Key(Skin.At(x+i*111,308,108,78),Skin.Sand,out face,14)) { g.Play((Opening)i,false); return; }
            Skin.Icon(Skin.In(face,31,2,42,42),icons[i]);
            Skin.Text(Skin.In(face,3,46,98,22),Openings[i],14.5f,Skin.Ink);
        }
        if(Skin.Button(Skin.At(x,396,160,46),"Swobodne testy",Skin.Sand,15)) { g.Play(null,false); return; }
        Skin.Bold(Skin.At(x+170,396,160,46),"wersja "+Application.version,13,Skin.Sand,TextAnchor.MiddleRight);
        SoundPanel(true);
    }

    public static Rect LevelTab(int i) => Skin.At(Mathf.Max(24,Skin.W*.06f)+(i==0?76:182),148,i==0?102:148,42);
    public static Rect RaceTab(int i) => Skin.At((Skin.W-836)/2+154+i*(560f/Races.Count),5,560f/Races.Count-3,46);
    void ChoosePerk(bool again=false)
    {
        Dim(.55f);
        float x=(W-836)/2;
        // Na drabinie rasę wybiera się wcześniej, razem ze stopniem.
        bool climb=!again && b.step>0;
        if(climb) LadderStrip(x);
        if(again || game.Teaching) Skin.Bold(Skin.At(x,4,156,46),again?"Drugi perk":"Wybierz perk",23,Skin.Gold,TextAnchor.MiddleLeft);
        else if(HeroTab()) return;
        for(int i=0;i<(again || climb || game.Teaching?0:Races.Count);i++)
        {
            var race=(Race)i;
            var tab=RaceTab(i);
            bool on=b.races[0]==race, mine=Vault.Owns(race);
            // Zablokowana rasa prowadzi do sklepu.
            if(Skin.Key(tab,on?Skin.Green:mine?Skin.Sand:Skin.Grey,out var face) && !on) { if(mine) game.Pick(race); else OpenShop(); return; }
            // Dwanaście ras: na karcie mieści się twarz, a nazwę wybranej widać pod spodem.
            Skin.Icon(Skin.In(face,2,1,39,39),Folk.Of(race).heroFace+"-0",1,!mine);
            if(!mine) Skin.Icon(Skin.In(face,24,22,19,19),"Klodka");
        }
        var folk=Mine;
        if(!again && game.Teaching) Skin.Bold(Skin.At(x+160,4,546,46),"Perk to premia na całą bitwę",22,Skin.White);
        Skin.Bold(Skin.At(x,53,836,22),!again && game.Teaching?"Na początek polecam kartę w złotej ramce, ale możesz wybrać inną.":again?"Bitwa czeka. Drugi perk dostaną nowe oddziały i od razu bohater.":climb?LadderNote:folk.name+": "+folk.motto+AidNote(),15,Skin.White);
        if(again) { if(Skin.Button(Skin.At(x+696,6,140,46),"Później",Skin.Sand)) { EndSecond(); return; } }
        else if(Skin.Button(Skin.At(x+716,8,120,44),climb?"Drabina":"Menu",Skin.Sand)) { game.Menu(); return; }
        for(int i=0;i<6;i++)
        {
            var perk=Races.Pick(b.races[0],(Perk)(i+1));
            var r=Skin.At(x+i%3*280,78+i/3*(H/2-39),276,H/2-45);
            bool mine=again && Mana.Choice==perk, open=b.Available(perk) && !mine;
            bool hit=Skin.Tap(r,out bool down);
            if(down) r=Skin.Grow(r,-3);
            Skin.Sheet(r);
            Skin.Card(Skin.In(r,10,10,98,110),new Color32(190,218,250,255),12);
            Skin.Icon(Skin.In(r,11,14,96,96),folk.perkFaces[i],1,!open);
            Skin.Text(Skin.In(r,116,12,150,48),folk.perks[i],19,Skin.Ink,TextAnchor.MiddleLeft,true);
            for(int k=0;k<3;k++)
            {
                bool on=folk.phases[i]==(k==0?"początek":k==1?"środek":"koniec");
                var p=Skin.In(r,116+k*50,68,47,12);
                Skin.Fill(p,Skin.Ink,6); Skin.Fill(Skin.Grow(p,-1.5f),on?Skin.Green:new Color32(196,166,126,255),6);
            }
            Skin.Text(Skin.In(r,116,84,152,34),open?"Najmocniejszy: "+folk.phases[i]:mine?"Już go masz":"Tylko na 4 strony",12,Soft,TextAnchor.UpperLeft);
            Skin.Text(Skin.In(r,14,122,252,r.height/Skin.U-126),b.four?folk.effects[i]:folk.effects[i].Replace("Prastarego","bohatera wroga"),15,Skin.Ink,TextAnchor.UpperLeft,true);
            if(!open) Skin.Fill(r,new Color(.2f,.15f,.1f,.45f),16);
            if(game.Teaching && !again && i==1) Skin.Frame(Skin.Grow(r,1+2*(.5f+.5f*Mathf.Sin(Time.unscaledTime*6))),Skin.Gold,4,17);
            if(!hit || !open) continue;
            if(!again) { b.Choose(0,perk); game.Base(); return; }
            if(b.ChooseSecond(0,perk)) Say("Drugi perk: "+folk.perks[i],Skin.Gold);
            EndSecond();
            return;
        }
    }

    public void ConfirmExit(IGame g)
    {
        Setup(g);
        Dim(.5f);
        var r=Skin.At(W/2-190,H/2-130,380,260);
        Skin.Sheet(r,20);
        Skin.Text(Skin.In(r,0,16,380,40),"Pauza",27,Skin.Ink);
        Skin.Text(Skin.In(r,20,54,340,28),g.Sim.economies==null?"Wyjście i restart kończą tę bitwę.":(g.Sim.step>0?$"Drabina, stopień {g.Sim.step}. ":$"Rywale: {LevelNames[(int)g.Sim.level].ToLower()}. ")+"Wyjście kończy tę bitwę.",14.5f,Soft);
        if(Skin.Button(Skin.In(r,24,92,332,64),"Graj dalej",Skin.Green,23)) { g.Resume(); return; }
        if(Skin.Button(Skin.In(r,24,168,162,60),"Od nowa",Skin.Sand,17)) { g.Restart(); return; }
        if(Skin.Button(Skin.In(r,194,168,162,60),g.Sim.step>0?"Drabina":"Menu główne",Skin.Sand,17)) { g.Leave(); return; }
        SoundPanel(false);
    }

    int Average => activeSeconds>0 ? Mathf.RoundToInt(activeFrames/activeSeconds) : 0;
    void Results()
    {
        Dim(.45f);
        int n=b.Sides;
        bool paid=Vault.result!=null, climb=b.step>0;
        float line=ResultLine(climb);
        var r=ResultSheet(n,paid,climb);
        Skin.Sheet(r,20);
        bool won=b.hp[0]>0;
        Skin.Icon(Skin.In(r,20,12,64,64),won?"Korona":"Czaszka");
        Skin.Text(Skin.In(r,96,12,360,40),b.Outcome,30,won?new Color32(196,112,16,255):Skin.Red,TextAnchor.MiddleLeft);
        Skin.Text(Skin.In(r,96,50,470,24),(climb?$"Drabina, stopień {b.step}":$"Rywale: {LevelNames[(int)b.level].ToLower()}")+$"  ·  czas {Clock(b.elapsed)}  ·  straty {b.playerLosses}  ·  szczyt {b.PeakUnits} jednostek  ·  {Average} FPS",13.5f,Soft,TextAnchor.MiddleLeft);
        if(Skin.Key(Skin.In(r,600,12,46,44),Skin.Red,out var face)) { results=false; return; }
        Skin.Text(face,"×",30,Skin.White);
        string[] head={ "Zamek","Pokonani","Obozy","Złoto z obozów" };
        for(int i=0;i<(b.four?4:2);i++) Skin.Text(Skin.In(r,210+i*108,82,104,22),head[i],13,Soft);
        for(int t=0;t<n;t++)
        {
            var row=Skin.In(r,16,106+t*line,628,line-3);
            Skin.Card(row,Color.Lerp(Skin.Side(t),Skin.Paper,t==0?.45f:.68f));
            Skin.Icon(Skin.In(row,6,1,line-6,line-6),b.hp[t]>0?Folk.Of(b,t).Castle(CastleRank(b,t))+"-"+t:"Czaszka");
            Skin.Text(Skin.In(row,54,0,140,line-3),Teams[t],17,Skin.Ink,TextAnchor.MiddleLeft);
            Skin.Text(Skin.In(row,194,0,104,line-3),Mathf.Max(0,b.hp[t]).ToString(),17,Skin.Ink);
            Skin.Text(Skin.In(row,302,0,104,line-3),b.kills[t].ToString(),17,Skin.Ink);
            if(!b.four) continue;
            Skin.Text(Skin.In(row,410,0,104,line-3),b.captures[t].ToString(),17,Skin.Ink);
            Skin.Text(Skin.In(row,518,0,104,line-3),b.campGold[t].ToString(),17,Skin.Ink);
        }
        if(climb) LadderRow(Skin.In(r,16,108+n*line,628,42));
        if(paid) GloryRow(Skin.In(r,16,108+n*line+(climb?46:0),628,42));
        // Po wygranej na drabinie od razu następny stopień, na tej samej mapie.
        bool next=climb && won && b.step<Ladder.Steps;
        if(Skin.Button(ResultKey(r,0),next?$"Stopień {b.step+1}":"Zagraj ponownie",Skin.Green,21)) { if(next) game.Play(null,true,b.land,b.step+1); else game.Restart(); return; }
        if(Skin.Button(ResultKey(r,1),climb?"Drabina":"Menu główne",Skin.Sand,19)) game.Leave();
    }
}
