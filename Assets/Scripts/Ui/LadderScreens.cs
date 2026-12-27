using UnityEngine;

// Drabina trudności na ekranie: wybór stopnia, wylosowana mapa, pasek przed meczem, wynik i odznaki.
// Zasady i liczby są w Ladder, a wybór rasy z kart w RaceCards.
public sealed partial class BattleHud
{
    // Ekran drabiny w menu.
    public bool Climbing;
    // Stopień wybrany przez gracza. Zero znaczy najwyższy otwarty.
    int rung;
    public int Rung => rung>0 ? rung : Glory.Open(Vault.save);

    // Pierwszy z trzech przycisków obok „Graj”. Pokazuje, dokąd gracz doszedł.
    public static Rect LadderKey => Skin.At(Mathf.Max(24,Skin.W*.06f)+346,138,250,52);
    void LadderButton()
    {
        if(Skin.Key(LadderKey,Skin.Gold,out var face,16)) { Climbing=true; rung=0; Vault.Deal(); return; }
        int top=Glory.Top(Vault.save);
        Rungs(Skin.In(face,12,3,34,41));
        Skin.Text(Skin.In(face,54,2,140,26),"Drabina",19,Skin.Ink,TextAnchor.MiddleLeft);
        Skin.Text(Skin.In(face,54,25,140,17),top==Ladder.Steps?"cała zdobyta":$"stopień {top+1} z {Ladder.Steps}",12.5f,Skin.Ink,TextAnchor.MiddleLeft);
        if(top>0) Medal(Skin.In(face,200,4,40,40),top);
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

    // Odznaka: szara przed pierwszą wygraną, potem brąz, srebro, złoto i fiolet z koroną za cały szczyt.
    static readonly Color[] Metals={ new Color32(170,154,128,255),new Color32(214,138,76,255),new Color32(212,222,234,255),new Color32(255,199,64,255),new Color32(160,110,240,255) };
    static readonly string[] Pennants={ "","brązowy proporzec","srebrny proporzec","złoty proporzec","królewski proporzec" };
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
        if(won>=Ladder.Steps) Skin.Icon(Skin.In(disc,4*u,3*u,26*u,26*u),"Korona");
        else Skin.Text(disc,won>0?won.ToString():"–",19*u,Skin.Ink);
    }

    // ── Zasady stopnia ──────────────────────────────────────────────────
    static string RuleIcon(Hurdle h) => h==Hurdle.Gold ? "Zloto" : h==Hurdle.Prices ? "Mlot" : h==Hurdle.Barracks ? "Koszary-II-0" : "Wrecz";
    static string RuleText(Hurdle h) =>
        h==Hurdle.Gold ? $"Rywale zaczynają z {Economy.StartGold*(100+Ladder.Dowry)/100} złota zamiast {Economy.StartGold}" :
        h==Hurdle.Prices ? $"Twoje ulepszenia są droższe o {Ladder.Markup}%" :
        h==Hurdle.Barracks ? "Kto straci zamek, walczy dalej do ostatnich koszar" :
        $"Wojsko rywali ma o {Ladder.Toughness}% więcej zdrowia i ataku";
    static string RestText(int step,Land land) => $"Rywale czekają {Ladder.Rest(step,land)} s po każdym zakupie"+(land==Land.Rift ? " (szybka mapa)" : "");
    static string CardText(int step) => Ladder.Cards(step)==0 ? "Możesz wybrać każdą rasę" : $"Wybierasz rasę z {Ladder.Cards(step)} wylosowanych kart";
    static string CardLabel(int step) => Ladder.Cards(step)==0 ? "Dowolna rasa" : $"1 z {Ladder.Cards(step)} kart";
    // Co nowego wnosi ten stopień.
    static string NewRule(int step,Land land) => Ladder.Newest(step) is Hurdle h ? RuleText(h) : Ladder.Fewer(step) ? CardText(step) : RestText(step,land);
    void Rule(Rect r,string icon,string text,bool fresh,int cards=-1)
    {
        float h=r.height/Skin.U;
        Skin.Card(r,fresh?Skin.Gold:Skin.Sand,8);
        float sign=Mathf.Min(24,h+2);
        if(icon!=null) Skin.Icon(Skin.In(r,17-sign/2,h/2-sign/2,sign,sign),icon); else Fan(Skin.In(r,5,h/2-Mathf.Min(10,h/2-1.5f),26,Mathf.Min(20,h-3)),cards);
        Skin.Text(Skin.In(r,38,0,r.width/Skin.U-(fresh?96:46),h),text,14.5f,Skin.Ink,TextAnchor.MiddleLeft);
        if(fresh) Skin.Text(Skin.In(r,r.width/Skin.U-58,0,50,h),"nowe",12.5f,Skin.Brown,TextAnchor.MiddleRight);
    }
    // Znak kart: tyle, z ilu się wybiera. Dowolna rasa to pełny wachlarz.
    static void Fan(Rect r,int cards)
    {
        int n=cards==0 ? 5 : cards;
        float w=r.width/Skin.U, h=r.height/Skin.U, one=h*.68f, gap=n<2?0:Mathf.Min(one+1.5f,(w-one)/(n-1)), left=(w-one-gap*(n-1))/2;
        for(int i=0;i<n;i++)
        {
            var c=Skin.In(r,left+i*gap,0,one,h);
            Skin.Fill(c,Skin.Ink,3);
            Skin.Fill(Skin.Grow(c,-1.3f),Skin.Paper,2);
            Skin.Fill(Skin.Grow(c,-one*.3f),Skin.Blue,2);
        }
    }

    // ── Ekran drabiny ───────────────────────────────────────────────────
    // Na tablecie zostaje miejsce w pionie, więc całość schodzi trochę niżej.
    static float LadderDrop => Mathf.Max(0,Skin.H-480)*.4f;
    static Rect LadderSheet => Skin.At(12,62+LadderDrop,Skin.W-24,112);
    // Stopnie są numerowane od 1 i leżą w grupach: dowolna rasa, trzy karty, dwie karty.
    public static Rect LadderStep(int step)
    {
        int groups=0, mine=0;
        for(int s=2;s<=Ladder.Steps;s++) if(Ladder.Fewer(s)) { groups++; if(s<=step) mine++; }
        float w=(Skin.W-24-28-(Ladder.Steps-1)*5-groups*14)/Ladder.Steps;
        return Skin.In(LadderSheet,14+(step-1)*(w+5)+mine*14,38,w,58);
    }
    const float LadderSide=290;
    static Rect LadderRules => Skin.At(12,184+LadderDrop,Skin.W-34-LadderSide,190);
    static Rect LadderMap => Skin.At(Skin.W-12-LadderSide,184+LadderDrop,LadderSide,190);
    static Rect LadderMedals => Skin.At(12,384+LadderDrop,Skin.W-34-LadderSide,86);
    public static Rect LadderPlay => Skin.At(Skin.W-12-LadderSide,384+LadderDrop,LadderSide,86);

    void LadderScreen()
    {
        Dim(.6f);
        var save=Vault.save;
        Vault.Deal();
        if(Skin.Button(ShopBack,"Menu",Skin.Sand)) { Climbing=false; return; }
        Skin.Bold(Skin.At(W/2-250,3,500,34),"Drabina trudności",26,Skin.Gold);
        Skin.Bold(Skin.At(W/2-250,35,500,20),"Wygrana otwiera następny stopień. Przegrana niczego nie odbiera.",13.5f,Skin.White);
        int open=Glory.Open(save), top=Glory.Top(save), step=Rung;
        var rank=Skin.At(W-172,8,162,46);
        Skin.Pill(rank,14);
        Medal(Skin.In(rank,8,3,40,40),top);
        Skin.Text(Skin.In(rank,56,0,100,46),$"{top} / {Ladder.Steps}",20,Skin.Gold,TextAnchor.MiddleLeft);

        // Stopnie w grupach według tego, z ilu kart wybiera się rasę.
        var sheet=LadderSheet;
        Skin.Sheet(sheet,14);
        for(int i=1;i<=Ladder.Steps;i++)
        {
            var key=LadderStep(i);
            if(i==1 || Ladder.Fewer(i))
            {
                int last=i;
                while(last<Ladder.Steps && !Ladder.Fewer(last+1)) last++;
                var end=LadderStep(last);
                var group=new Rect(key.x-5*Skin.U,sheet.y+8*Skin.U,end.xMax-key.x+10*Skin.U,sheet.height-14*Skin.U);
                Skin.Card(group,Color.Lerp(Metals[Ladder.Medal(i)],Skin.Paper,.45f),11);
                string label=CardLabel(i);
                float text=Skin.Width(label,15), across=group.width/Skin.U, from=(across-text-36)/2;
                Fan(Skin.In(group,from,5,28,18),Ladder.Cards(i));
                Skin.Text(Skin.In(group,from+36,2,text+4,25),label,15,Skin.Ink,TextAnchor.MiddleLeft);
            }
            if(Skin.Key(key,i<=top?Skin.Green:i==open?Skin.Gold:Skin.Grey,out var face)) rung=i;
            Skin.Text(face,i.ToString(),24,i<=open?Skin.Ink:Skin.Brown);
            if(i>open) Skin.Icon(Skin.In(face,face.width/Skin.U-19,34,17,17),"Klodka");
            if(i==step) Skin.Frame(Skin.Grow(key,2.5f),Skin.Ink,3,13);
        }

        // Zasady wybranego stopnia.
        var rules=LadderRules;
        float wide=rules.width/Skin.U;
        Skin.Sheet(rules,14);
        Skin.Text(Skin.In(rules,16,7,wide-32,24),step<=open ? $"Stopień {step}" : $"Stopień {step}: najpierw wygraj stopień {open}",17,Skin.Ink,TextAnchor.MiddleLeft);
        var fresh=Ladder.Newest(step);
        bool fewer=Ladder.Fewer(step);
        var land=Glory.Ground(save);
        // Im wyższy stopień, tym więcej zasad mieści się w tym samym miejscu.
        int n=0;
        float pitch=Mathf.Min(24.5f,124f/(2+Ladder.Hurdles(step).Length));
        Rect Line() => Skin.In(rules,14,32+pitch*n++,wide-28,pitch-1.5f);
        Rule(Line(),null,CardText(step),fewer,Ladder.Cards(step));
        Rule(Line(),"Klepsydra",RestText(step,land),step>1 && fresh==null && !fewer);
        foreach(var h in Ladder.Hurdles(step)) Rule(Line(),RuleIcon(h),RuleText(h),fresh==h);
        if(n<4) Skin.Text(Skin.In(rules,18,34+24.5f*n,wide-36,36),$"Im krótsza przerwa, tym szybciej rywale się rozwijają. W zwykłej grze średni czekają {Commander.Pause} s, a zaawansowani wcale.",13,Soft,TextAnchor.UpperLeft,true);
        // Najbliższa nagroda od tego stopnia w górę.
        int goal=step;
        while(goal<Ladder.Steps && Ladder.Medal(goal)==Ladder.Medal(goal-1)) goal++;
        Medal(Skin.In(rules,17,158,24,24),goal);
        Skin.Text(Skin.In(rules,50,157,wide-64,24),$"{(goal<=top ? "Zdobyte za" : "Nagroda za")} stopień {goal}: {Pennants[Ladder.Medal(goal)]} przy twoim zamku",14,Soft,TextAnchor.MiddleLeft);

        // Mapa z rozdania. Zmieni się dopiero po skończonym meczu.
        var map=LadderMap;
        Skin.Sheet(map,14);
        Skin.Frame(View(Skin.In(map,10,10,LadderSide-20,96),land),Skin.Ink,2,10);
        Skin.Text(Skin.In(map,12,108,LadderSide-24,24),"Wylosowana mapa: "+LandNames[(int)land],16,Skin.Ink);
        Skin.Text(Skin.In(map,14,132,LadderSide-28,34),LandRules[(int)land],12.5f,Soft,TextAnchor.UpperCenter,true);
        Skin.Text(Skin.In(map,12,165,LadderSide-24,18),"Po każdym meczu nowa mapa i nowe karty",11.5f,Skin.Brown);

        // Odznaki: najwyższy stopień wygrany każdą rasą.
        var medals=LadderMedals;
        Skin.Sheet(medals,14);
        Skin.Text(Skin.In(medals,16,6,wide-32,18),"Odznaki ras: najwyższy stopień wygrany każdą z nich",13,Soft,TextAnchor.MiddleLeft);
        float each=(wide-24)/Races.Count;
        for(int i=0;i<Races.Count;i++)
        {
            int won=Glory.Won(save,(Race)i);
            bool mine=Vault.Owns((Race)i);
            Skin.Icon(Skin.In(medals,12+i*each+(each-46)/2-3,29,46,46),Folk.Of((Race)i).heroFace+"-0",won>0?1:.55f,!mine);
            if(!mine) Skin.Icon(Skin.In(medals,12+i*each+each/2+4,55,20,20),"Klodka"); else if(won>0) Medal(Skin.In(medals,12+i*each+each/2+1,52,24,24),won);
        }

        bool can=step<=open;
        if(Skin.Key(LadderPlay,can?Skin.Green:Skin.Grey,out var play,16,can))
        {
            // Z zamkniętego stopnia przycisk prowadzi na ten, który można teraz zagrać.
            if(can) game.Climb(step); else rung=0;
            return;
        }
        float broad=play.width/Skin.U;
        if(can) Skin.Bold(Skin.In(play,4,8,broad-8,38),"Graj",31,Skin.White); else Skin.Text(Skin.In(play,4,8,broad-8,38),"Zamknięty",24,Skin.Brown);
        Skin.Text(Skin.In(play,4,49,broad-8,22),can?$"stopień {step}, {CardLabel(step).ToLower()}":"wróć na stopień "+open,15,can?Skin.Ink:Skin.Brown);
    }

    // ── Przed meczem i po nim ───────────────────────────────────────────
    // Na ekranie perków: rasa, stopień i zasady tego meczu.
    void LadderStrip(float x)
    {
        var r=Skin.At(x+154,6,420,46);
        Skin.Pill(r,12);
        Rungs(Skin.In(r,10,3,33,40));
        var rules=Ladder.Hurdles(b.step);
        float at=416, one=rules.Length>3 ? 34 : 42;
        void Sign(string icon,string text)
        {
            float w=one+(text==null?0:Skin.Width(text,15)+4);
            at-=w;
            var p=Skin.In(r,at,3,w-3,40);
            Skin.Card(p,Skin.Sand,9);
            Skin.Icon(Skin.In(p,2,20-(one-6)/2,one-6,one-6),icon);
            if(text!=null) Skin.Text(Skin.In(p,one-5,0,w-one,40),text,15,Skin.Ink);
        }
        for(int i=rules.Length-1;i>=0;i--) Sign(RuleIcon(rules[i]),null);
        Sign("Klepsydra",Ladder.Rest(b.step,b.land)+" s");
        // Najdłuższe nazwy rasy i mapy muszą się zmieścić obok znaków zasad.
        string place=Mine.name+", "+LandNames[(int)b.land];
        Skin.Text(Skin.In(r,52,3,160,24),"Stopień "+b.step,18,Skin.Gold,TextAnchor.MiddleLeft);
        Skin.Text(Skin.In(r,52,25,at-58,17),place,13*Mathf.Min(1,(at-58)/Skin.Width(place,13)),Skin.White,TextAnchor.MiddleLeft);
    }
    string LadderNote => (b.step==1 ? "" : "Nowe: ")+NewRule(b.step,b.land)+"."+AidNote();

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
        bool won=b.Alive(0), first=Vault.climbed>0;
        Skin.Card(r,won?new Color32(255,226,138,255):Plain);
        Medal(Skin.In(r,8,2,38,38),won?b.step:Glory.Top(Vault.save));
        Skin.Text(Skin.In(r,56,0,564,42),
            !won ? $"Stopień {b.step} czeka na kolejną próbę. Nic nie tracisz, a karty będą nowe." :
            first && b.step==Ladder.Steps ? $"Cała drabina zdobyta! Nowość: {Pennants[Ladder.Medal(b.step)]}." :
            first ? $"Stopień {b.step} zdobyty, stopień {b.step+1} otwarty!"+(Ladder.Medal(b.step)>Ladder.Medal(b.step-1) ? $" Nowość: {Pennants[Ladder.Medal(b.step)]}." : "") :
            Vault.badge>0 ? $"{Mine.name}: nowa odznaka za stopień {b.step}." :
            $"Stopień {b.step} wygrany jeszcze raz.",
            17,Skin.Ink,TextAnchor.MiddleLeft);
    }
}
