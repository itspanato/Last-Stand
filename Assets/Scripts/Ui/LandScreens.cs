using UnityEngine;

// Wybór mapy przed meczem czterech stron oraz odliczanie tego, co dzieje się na mapie.
public sealed partial class BattleHud
{
    public bool Lands;
    static readonly string[] LandNames={ "Rozdroże","Zalane bagna","Przełęcz lawin","Stara kopalnia","Pustynia","Wulkan","Rozdarcie","Śnieżyca" };
    static readonly string[] LandRules={
        "Klasyczna mapa: drogi, obozy i Prastary w środku.",
        "Przypływ na zmianę zalewa boczne drogi i środek. Lotnicy lecą dalej.",
        "Co 45 s lawina rani wojsko przy obozach. Właściciel obozu jest bezpieczny.",
        "W środku stoi kopalnia złota. Zarabia dla tego, kto ma tam najwięcej wojska.",
        "Burza piaskowa skraca zasięg wież, łuczników i magów.",
        "Lawa zamyka dwie boczne drogi i otwiera dwie inne. Ostrzega 8 s wcześniej.",
        "Szybki mecz. Trzęsienia burzą budynki, ale oszczędzają tego, kto burzy cudze.",
        "Zamieć ukrywa wrogów i ich budynki. Widzisz tylko okolice swoich wojsk i budynków." };
    static readonly Texture2D[] views=new Texture2D[LandNames.Length];

    // Dwa rzędy: cztery karty u góry, reszta wyśrodkowana pod nimi.
    public static Rect LandCard(int i)
    {
        const int row=4;
        float w=Mathf.Min(330,(Skin.W-48)/row), h=(Skin.H-76)/2;
        int count=i<row ? row : LandNames.Length-row;
        return Skin.At(Skin.W/2+(i%row-count/2f)*(w+8)+4,62+i/row*(h+6),w,h);
    }
    public static Rect LandBack => Skin.At(12,10,112,46);

    void LandScreen()
    {
        Dim(.55f);
        Skin.Bold(Skin.At(W/2-200,8,400,48),"Wybierz mapę",27,Skin.Gold);
        if(Skin.Button(LandBack,"Menu",Skin.Sand)) { Lands=false; return; }
        for(int i=0;i<LandNames.Length;i++)
        {
            var r=LandCard(i);
            bool hit=Skin.Tap(r,out bool down);
            if(down) r=Skin.Grow(r,-3);
            float w=r.width/Skin.U, tall=r.height/Skin.U-100;
            Skin.Sheet(r);
            if((int)game.Land==i) Skin.Frame(r,Skin.Gold,4,16);
            var frame=Skin.In(r,9,9,w-18,tall);
            if(!views[i]) views[i]=Resources.Load<Texture2D>("Mapy/Podglad-"+(Land)i);
            if(views[i] && Event.current.type==EventType.Repaint) GUI.DrawTexture(frame,views[i],ScaleMode.ScaleAndCrop,false,0,Color.white,0,10*Skin.U);
            Skin.Frame(frame,Skin.Ink,2,10);
            Skin.Text(Skin.In(r,10,tall+10,w-20,26),LandNames[i],19,Skin.Ink,TextAnchor.MiddleCenter,true);
            Skin.Text(Skin.In(r,10,tall+36,w-20,60),LandRules[i],13.5f,Soft,TextAnchor.UpperCenter,true);
            if(!hit) continue;
            game.Play(null,true,(Land)i);
            return;
        }
    }

    // Ile do zmiany na mapie i gdzie. Dotknięcie pokazuje to miejsce.
    void LandChip(Rect r)
    {
        string title, where;
        Color wave;
        float part;
        bool now, soon=false, centre=false;
        switch(b.land)
        {
            case Land.Marsh:
                wave=new Color32(74,190,200,255);
                now=b.TideLeft>0; centre=b.TideAtCentre; soon=!now && b.TideWait<=Battle.TideWarning;
                title=now ? $"Odpływ za {b.TideLeft} s" : $"Przypływ za {b.TideWait} s";
                where=centre ? now?"Środek pod wodą":"Zaleje środek" : now?"Boczne drogi pod wodą":"Zaleje boczne drogi";
                part=now ? b.TideLeft/(float)Battle.TideTime : 1-b.TideWait/(float)(Battle.TidePeriod-Battle.TideTime);
                break;
            case Land.Mine:
                centre=true; now=b.MineChallenger>=0;
                wave=now ? Skin.Side(b.MineChallenger) : b.MineOwner>=0 ? Skin.Side(b.MineOwner) : Skin.Gold;
                title=b.MineShut ? "Kopalnia stoi" : b.MineOwner==0 ? $"Kopalnia: +{Battle.MinePay}/s" : b.MineOwner>0 ? "Kopalnia: "+Teams[b.MineOwner].ToLower() : "Kopalnia wolna";
                where=b.MineShut ? "Prastary przepędził górników" : now ? b.MineChallenger==0 ? "Przejmujesz ją!" : "Przejmują: "+Teams[b.MineChallenger].ToLower() : b.MineOwner==0 ? "Broń jej w środku mapy" : "Wyślij wojsko środkiem";
                part=now ? b.MineProgress/(float)Battle.MineTicks : b.MineOwner>=0 && !b.MineShut ? 1 : 0;
                break;
            case Land.Desert:
                wave=new Color32(244,196,112,255);
                now=b.Sandstorm; soon=!now && b.StormWait<=Battle.StormWarning;
                title=now ? $"Burza jeszcze {b.StormLeft} s" : $"Burza za {b.StormWait} s";
                where=now ? $"Zasięg strzałów {Battle.StormSight}%" : "Skróci zasięg strzałów";
                part=now ? b.StormLeft/(float)Battle.StormTime : 1-b.StormWait/(float)(Battle.StormPeriod-Battle.StormTime);
                break;
            case Land.Volcano:
                wave=new Color32(255,140,52,255);
                now=false; soon=b.LavaWait<=Battle.LavaWarning;
                title=$"Lawa za {b.LavaWait} s";
                where="Zamknie: "+LavaSides(b.LavaNext);
                part=1-b.LavaWait/(float)Battle.LavaPeriod;
                break;
            case Land.Rift:
                wave=b.mercy[0] ? Skin.Gold : new Color32(200,110,255,255);
                centre=true; now=b.elapsed-b.QuakeTime<2; soon=b.QuakeWait<=Battle.QuakeWarning;
                title=now ? "Trzęsienie!" : $"Trzęsienie za {b.QuakeWait} s";
                where=now ? b.spared[0] ? "Ziemia cię oszczędziła" : $"Twoje budynki: -{b.shaken[0]} HP" : b.mercy[0] ? "Ominie ciebie" : $"Koszary -{Battle.GateLoss(b.Quakes+1)}%, zamek -{Battle.KeepLoss(b.Quakes+1)}%";
                part=1-b.QuakeWait/(float)Battle.QuakePeriod;
                break;
            case Land.Blizzard:
                wave=new Color32(176,208,240,255);
                now=false;
                part=b.SeenShare(0);
                title=$"Widzisz {Mathf.RoundToInt(100*part)}% mapy";
                where=b.hp[0]<=0 || b.Ended ? "Zamieć opadła" : "Wojsko odsłania teren";
                break;
            default:
                wave=new Color32(220,238,252,255);
                now=b.elapsed-b.SlideTime<2; soon=b.SlideWait<=Battle.SlideWarning;
                title=now?"Lawina!":$"Lawina za {b.SlideWait} s";
                where="Na wszystkie obozy";
                part=1-b.SlideWait/(float)Battle.SlidePeriod;
                break;
        }
        if(Skin.Tap(r,out bool down)) { if(centre) game.Jump(Vector2.zero); else if(!game.Wide) game.Overview(); }
        Skin.Fill(r,down?Skin.Wood:Skin.Dark,12);
        Skin.Frame(r,now || soon && Mathf.Repeat(Time.unscaledTime*3,1)<.5f ? wave : Skin.Ink,1.6f,12);
        Skin.Text(Skin.In(r,10,1,146,19),title,14,Skin.White,TextAnchor.MiddleLeft);
        Skin.Text(Skin.In(r,10,18,150,14),where,11,Color.Lerp(wave,Color.white,.2f),TextAnchor.MiddleLeft);
        Skin.Bar(Skin.In(r,10,32,144,5),Mathf.Clamp01(part),wave);
    }
    // Parzyste drogi biegną z lewej i prawej strony mapy, nieparzyste na górze i na dole.
    static string LavaSides(int roads) => roads==0 ? "lewą i prawą" : "górną i dolną";

    // Zapowiedź tuż przed zmianą. Atak na zamek i superbroń są ważniejsze.
    bool LandNews(float mid)
    {
        if(b.TideWait>0 && b.TideWait<=Battle.TideWarning) { Toast(mid,(b.TideAtCentre?"Woda zaleje środek za ":"Woda zaleje boczne drogi za ")+b.TideWait+" s",new Color32(110,220,226,255)); return true; }
        if(b.SlideWait>0 && b.SlideWait<=Battle.SlideWarning) { Toast(mid,$"Lawina przy obozach za {b.SlideWait} s!",Skin.White); return true; }
        if(b.StormWait>0 && b.StormWait<=Battle.StormWarning) { Toast(mid,$"Burza piaskowa za {b.StormWait} s: krótszy zasięg strzałów",new Color32(250,206,124,255)); return true; }
        if(b.LavaWait>0 && b.LavaWait<=Battle.LavaWarning) { Toast(mid,$"Za {b.LavaWait} s lawa zamknie {LavaSides(b.LavaNext)} drogę!",new Color32(255,150,70,255)); return true; }
        if(b.land==Land.Rift)
        {
            var violet=new Color32(214,140,255,255);
            if(b.elapsed-b.QuakeTime<2.5f) { Toast(mid,b.spared[0]?"Ziemia oszczędziła twoje budynki":b.ruined[0]?"Trzęsienie zburzyło twoje koszary!":$"Trzęsienie! Twoje budynki tracą {b.shaken[0]} HP",b.spared[0]?Skin.Gold:violet); return true; }
            if(b.QuakeWait<=Battle.QuakeWarning) { Toast(mid,b.mercy[0]?$"Trzęsienie za {b.QuakeWait} s ominie ciebie":$"Trzęsienie za {b.QuakeWait} s! Zburz budynek rywala, a cię ominie",b.mercy[0]?Skin.Gold:violet); return true; }
        }
        if(b.land==Land.Mine && !b.MineShut && b.elapsed-b.MineTime<3 && (b.MineOwner==0 || b.MineLost==0))
        {
            Toast(mid,b.MineOwner==0 ? $"Kopalnia jest twoja: +{Battle.MinePay} złota co sekundę" : Teams[b.MineOwner]+" przejęli kopalnię",b.MineOwner==0 ? Skin.Gold : Skin.Side(b.MineOwner));
            return true;
        }
        return false;
    }
}
