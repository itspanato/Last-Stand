using UnityEngine;

// Drabina trudności na ekranie: wybór rasy i stopnia, pasek przed meczem, wynik i odznaki. Zasady i liczby są w Ladder.
public sealed partial class BattleHud
{
    // Ekran drabiny w menu. Zostaje otwarty pod wyborem mapy, więc stamtąd wraca się do niego.
    public bool Climbing;
    // Stopień wybrany przez gracza. Zero znaczy najwyższy otwarty.
    int rung;
    public int Rung => rung>0 ? rung : Glory.Open(Vault.save,game.Race);

    // Pierwszy z trzech przycisków obok „Graj”. Pokazuje odznakę i stopień rasy, którą gracz gra teraz.
    public static Rect LadderKey => Skin.At(Mathf.Max(24,Skin.W*.06f)+346,138,250,52);
    void LadderButton()
    {
        if(Skin.Key(LadderKey,Skin.Gold,out var face,16)) { Climbing=true; rung=0; return; }
        int won=Glory.Won(Vault.save,game.Race);
        Rungs(Skin.In(face,12,3,34,41));
        Skin.Text(Skin.In(face,54,2,140,26),"Drabina",19,Skin.Ink,TextAnchor.MiddleLeft);
        Skin.Text(Skin.In(face,54,25,won>0?142:186,17),Folk.Of(game.Race).name+": "+(won==Ladder.Steps?"cała zdobyta":"stopień "+(won+1)),12.5f,Skin.Ink,TextAnchor.MiddleLeft);
        if(won>0) Medal(Skin.In(face,200,4,40,40),won);
    }

    // Znak drabiny: dwie żerdzie i cztery szczeble.
    static void Rungs(Rect r)
    {
        float u=r.width/Skin.U/34;
        var wood=new Color32(196,122,62,255);
        for(int layer=0;layer<2;layer++)
        {
            float edge=layer==0 ? 1.7f*u : 0;
            Color c=layer==0 ? Skin.Ink : wood;
            for(int i=0;i<4;i++) Skin.Fill(Skin.Grow(Skin.In(r,4*u,(5+9*i)*u,26*u,4.4f*u),edge),layer==0?c:Color.Lerp(wood,Skin.Sand,.45f),2);
            for(int i=0;i<2;i++) Skin.Fill(Skin.Grow(Skin.In(r,(4+20*i)*u,1.7f*u,5.6f*u,37.6f*u),edge),c,3);
        }
    }

    // Odznaka: szara przed pierwszą wygraną, potem brąz, srebro i złoto.
    static readonly Color[] Metals={ new Color32(170,154,128,255),new Color32(214,138,76,255),new Color32(212,222,234,255),new Color32(255,199,64,255) };
    static readonly string[] Pennants={ "","brązowy proporzec","srebrny proporzec","złoty proporzec" };
    static void Medal(Rect r,int won)
    {
        var metal=Metals[Ladder.Medal(won)];
        float u=r.width/Skin.U/40;
        // Dwie wstążki pod krążkiem.
        if(won>0) for(int i=0;i<2;i++)
        {
            var ribbon=Skin.In(r,(9+13*i)*u,27*u,9*u,15*u);
            Skin.Fill(ribbon,Skin.Ink,3); Skin.Fill(Skin.Grow(ribbon,-1.4f),i==0?Skin.Red:Skin.Blue,2);
        }
        var disc=Skin.In(r,3*u,0,34*u,34*u);
        Skin.Fill(disc,Skin.Ink,99);
        Skin.Fill(Skin.Grow(disc,-1.8f),Color.Lerp(metal,Skin.Ink,.3f),99);
        Skin.Fill(Skin.Grow(disc,-4.2f*u),metal,99);
        Skin.Fill(Skin.In(disc,8*u,5*u,18*u,3*u),new Color(1,1,1,.4f),99);
        Skin.Text(disc,won>0?won.ToString():"–",19*u,Skin.Ink);
    }

    // ── Zasady stopnia ──────────────────────────────────────────────────
    static string RuleIcon(Hurdle h) => h==Hurdle.Monster ? "Prastary-4" : h==Hurdle.Gold ? "Zloto" : h==Hurdle.Health ? "Leczenie" : h==Hurdle.Prices ? "Mlot" : "Wrecz";
    static string RuleText(Hurdle h) =>
        h==Hurdle.Monster ? "Rywale zawsze wysyłają Prastarego na ciebie" :
        h==Hurdle.Gold ? $"Rywale zaczynają z {Economy.StartGold*(100+Ladder.Dowry)/100} złota zamiast {Economy.StartGold}" :
        h==Hurdle.Health ? $"Wojsko rywali ma o {Ladder.Toughness}% więcej zdrowia" :
        h==Hurdle.Prices ? $"Twoje ulepszenia są droższe o {Ladder.Markup}%" :
        $"Wojsko rywali bije o {Ladder.Sharpness}% mocniej";
    static string RestText(int step) => $"Rywale czekają {Ladder.Rest(step)} s po każdym zakupie";
    // Co nowego wnosi ten stopień.
    static string NewRule(int step) => Ladder.Newest(step) is Hurdle h ? RuleText(h) : RestText(step);
    void Rule(Rect r,string icon,string text,bool fresh)
    {
        Skin.Card(r,fresh?Skin.Gold:Skin.Sand,8);
        if(icon!=null) Skin.Icon(Skin.In(r,4,1,24,24),icon);
        Skin.Text(Skin.In(r,34,0,r.width/Skin.U-40,26),text,13.5f,Skin.Ink,TextAnchor.MiddleLeft);
    }

    // ── Ekran drabiny ───────────────────────────────────────────────────
    const int PerRow=6;
    public static Rect LadderRace(int i)
    {
        float w=(Skin.W-24-(PerRow-1)*6)/PerRow;
        return Skin.At(12+i%PerRow*(w+6),60+i/PerRow*110,w,104);
    }
    static Rect LadderSheet => Skin.At(12,284,Skin.W-24,Mathf.Min(Skin.H-294,210));
    // Stopnie są numerowane od 1.
    public static Rect LadderStep(int step)
    {
        float w=(Skin.W-24-214-(Ladder.Steps-1)*5)/Ladder.Steps;
        return Skin.In(LadderSheet,14+(step-1)*(w+5),12,w,44);
    }
    public static Rect LadderPlay { get { var r=LadderSheet; return Skin.In(r,r.width/Skin.U-190,12,176,r.height/Skin.U-26); } }

    void LadderScreen()
    {
        Dim(.6f);
        var save=Vault.save;
        if(Skin.Button(ShopBack,"Menu",Skin.Sand)) { Climbing=false; return; }
        Skin.Bold(Skin.At(W/2-250,3,500,34),"Drabina trudności",26,Skin.Gold);
        Skin.Bold(Skin.At(W/2-250,35,500,20),"Wygrana otwiera następny stopień. Przegrana niczego nie odbiera.",13.5f,Skin.White);
        var sum=Skin.At(W-172,8,162,46);
        Skin.Pill(sum,14);
        Skin.Icon(Skin.In(sum,6,4,38,38),"Korona");
        Skin.Text(Skin.In(sum,50,0,106,46),$"{Glory.Climbed(save)} / {Ladder.Steps*Races.Count}",19,Skin.Gold,TextAnchor.MiddleLeft);

        for(int i=0;i<Races.Count;i++)
        {
            var race=(Race)i;
            var folk=Folk.Of(race);
            var r=LadderRace(i);
            float w=r.width/Skin.U;
            bool on=game.Race==race, mine=Vault.Owns(race);
            int won=Glory.Won(save,race);
            bool hit=Skin.Tap(r,out bool down);
            if(down) r=Skin.Grow(r,-2);
            Skin.Sheet(r,12);
            if(on) Skin.Frame(r,Skin.Gold,4,12);
            // Zamek na karcie rośnie razem z drabiną.
            Skin.Icon(Skin.In(r,9,6,60,60),folk.Castle(Ladder.Castle(won))+"-0",1,!mine);
            if(mine) Medal(Skin.In(r,w-52,9,42,42),won); else Skin.Icon(Skin.In(r,w-44,11,32,32),"Klodka");
            Skin.Text(Skin.In(r,8,65,w-16,20),folk.name,14.5f,Skin.Ink);
            Pips(Skin.In(r,10,87,w-20,8.5f),won);
            if(!hit) continue;
            if(!mine) { OpenShop(); return; }
            if(!on) game.Enlist(race);
            rung=0;
            return;
        }

        // Dolny panel: stopnie wybranej rasy, ich zasady i start.
        var sheet=LadderSheet;
        Skin.Sheet(sheet,14);
        int open=Glory.Open(save,game.Race), best=Glory.Won(save,game.Race), step=Rung;
        for(int i=1;i<=Ladder.Steps;i++)
        {
            var key=LadderStep(i);
            if(Skin.Key(key,i<=best?Skin.Green:i==open?Skin.Gold:Skin.Grey,out var face)) rung=i;
            Skin.Text(face,i.ToString(),19,i<=open?Skin.Ink:Skin.Brown);
            if(i>open) Skin.Icon(Skin.In(face,face.width/Skin.U-16,24,15,15),"Klodka");
            // Stopnie z nagrodą mają w rogu krążek jej koloru.
            int prize=Ladder.Medal(i);
            if(prize>Ladder.Medal(i-1)) { var dot=Skin.In(face,3,3,12,12); Skin.Fill(dot,Skin.Ink,99); Skin.Fill(Skin.Grow(dot,-1.4f),Metals[prize],99); }
            if(i==step) Skin.Frame(Skin.Grow(key,2.5f),Skin.Ink,3,13);
        }
        Rules(Skin.In(sheet,14,63,sheet.width/Skin.U-218,113),step);
        bool can=step<=open;
        if(Skin.Key(LadderPlay,can?Skin.Green:Skin.Grey,out var play,16,can))
        {
            // Z zamkniętego stopnia przycisk prowadzi na ten, który można teraz zagrać.
            rung=can ? step : 0;
            if(can) Lands=true;
            return;
        }
        float tall=play.height/Skin.U, wide=play.width/Skin.U;
        Skin.Icon(Skin.In(play,wide/2-34,6,68,68),Folk.Of(game.Race).heroFace+"-0",can?1:.6f);
        if(can) Skin.Bold(Skin.In(play,4,tall-74,wide-8,38),"Graj",30,Skin.White); else Skin.Text(Skin.In(play,4,tall-74,wide-8,38),"Zamknięty",22,Skin.Brown);
        Skin.Text(Skin.In(play,4,tall-34,wide-8,22),can?"stopień "+step:$"najpierw stopień {open}",14.5f,can?Skin.Ink:Skin.Brown);
    }
    // Dziesięć kresek: ile stopni już wygranych.
    static void Pips(Rect r,int won)
    {
        float w=(r.width/Skin.U-(Ladder.Steps-1)*2)/Ladder.Steps;
        for(int i=0;i<Ladder.Steps;i++)
        {
            var p=Skin.In(r,i*(w+2),0,w,r.height/Skin.U);
            Skin.Fill(p,Skin.Ink,3); Skin.Fill(Skin.Grow(p,-1.2f),i<won?Metals[Ladder.Medal(i+1)]:new Color32(196,166,126,255),2);
        }
    }
    // Zasady w dwóch kolumnach. Złota jest ta, która doszła na tym stopniu. Na dole najbliższa nagroda.
    void Rules(Rect r,int step)
    {
        float w=(r.width/Skin.U-6)/2;
        var fresh=Ladder.Newest(step);
        Rule(Skin.In(r,0,0,w,26),"Klepsydra",RestText(step),fresh==null);
        int n=1;
        foreach(var h in Ladder.Hurdles(step)) { Rule(Skin.In(r,n%2*(w+6),n/2*29,w,26),RuleIcon(h),RuleText(h),fresh==h); n++; }
        if(n==1) Skin.Text(Skin.In(r,4,33,r.width/Skin.U-8,42),$"Im krótsza przerwa, tym szybciej rywale się rozwijają.\nW zwykłej grze średni czekają {Commander.Pause} s, a zaawansowani wcale.",13.5f,Soft,TextAnchor.UpperLeft);
        int goal=step;
        while(goal<Ladder.Steps && Ladder.Medal(goal)==Ladder.Medal(goal-1)) goal++;
        var prize=Skin.In(r,0,87,r.width/Skin.U,26);
        Medal(Skin.In(prize,3,0,26,26),goal);
        Skin.Text(Skin.In(prize,36,0,prize.width/Skin.U-42,26),$"{(goal<=Glory.Won(Vault.save,game.Race) ? "Zdobyte za" : "Nagroda za")} stopień {goal}: odznaka i {Pennants[Ladder.Medal(goal)]} przy zamku",13.5f,Soft,TextAnchor.MiddleLeft);
    }

    // ── Przed meczem i po nim ───────────────────────────────────────────
    // Na ekranie perków zamiast zakładek ras: rasa, stopień i zasady tego meczu.
    void LadderStrip(float x)
    {
        var r=Skin.At(x+154,5,556,46);
        Skin.Pill(r,12);
        Rungs(Skin.In(r,10,3,33,40));
        Skin.Text(Skin.In(r,52,3,190,24),"Drabina, stopień "+b.step,18,Skin.Gold,TextAnchor.MiddleLeft);
        Skin.Text(Skin.In(r,52,25,190,17),Mine.name,13,Skin.White,TextAnchor.MiddleLeft);
        float at=552;
        void Sign(string icon,string text)
        {
            float w=42+(text==null?0:Skin.Width(text,15)+4);
            at-=w;
            var p=Skin.In(r,at,3,w-3,40);
            Skin.Card(p,Skin.Sand,9);
            Skin.Icon(Skin.In(p,2,2,36,36),icon);
            if(text!=null) Skin.Text(Skin.In(p,37,0,w-42,40),text,15,Skin.Ink);
        }
        var rules=Ladder.Hurdles(b.step);
        for(int i=rules.Length-1;i>=0;i--) Sign(RuleIcon(rules[i]),null);
        Sign("Klepsydra",Ladder.Rest(b.step)+" s");
    }
    string LadderNote => (Ladder.Newest(b.step)==null ? "" : "Nowe: ")+NewRule(b.step)+"."+AidNote();

    // Okno wyników i jego dwa przyciski. Na drabinie dochodzi wiersz ze stopniem, więc strony są trochę niższe.
    static float ResultLine(bool climb) => climb ? 40 : 44;
    public static Rect ResultSheet(int sides,bool paid,bool climb)
    {
        float h=204+sides*ResultLine(climb)+(paid?46:0)+(climb?46:0);
        return Skin.At(Skin.W/2-330,(Skin.H-h)/2,660,h);
    }
    public static Rect ResultKey(Rect r,int i) => Skin.In(r,20+i*314,r.height/Skin.U-80,306,62);
    void LadderRow(Rect r)
    {
        bool won=b.hp[0]>0, first=Vault.climbed>0;
        int best=Glory.Won(Vault.save,b.races[0]);
        Skin.Card(r,won?new Color32(255,226,138,255):Plain);
        Medal(Skin.In(r,8,2,38,38),best);
        Skin.Text(Skin.In(r,56,0,564,42),
            !won ? $"Stopień {b.step} czeka na kolejną próbę. Nic nie tracisz." :
            !first ? $"Stopień {b.step} wygrany jeszcze raz." :
            b.step==Ladder.Steps ? $"Cała drabina zdobyta! {Mine.name}: złoty proporzec." :
            $"Stopień {b.step} zdobyty, stopień {b.step+1} otwarty!"+(Ladder.Medal(b.step)>Ladder.Medal(b.step-1) ? $" Nowość: {Pennants[Ladder.Medal(b.step)]}." : ""),
            17,Skin.Ink,TextAnchor.MiddleLeft);
    }
}
