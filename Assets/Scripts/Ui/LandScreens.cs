using UnityEngine;

// Wybór mapy przed meczem czterech stron oraz odliczanie przypływu i lawin.
public sealed partial class BattleHud
{
    public bool Lands;
    static readonly string[] LandNames={ "Rozdroże","Zalane bagna","Przełęcz lawin" };
    static readonly string[] LandRules={
        "Klasyczna mapa: drogi, obozy i Prastary w środku.",
        "Przypływ na zmianę zalewa boczne drogi i środek. Piesi czekają na brzegu, lotnicy lecą dalej.",
        "Co 45 s na każdy obóz spada lawina i rani wojsko na drodze. Żołnierze właściciela obozu są bezpieczni." };
    static readonly Texture2D[] views=new Texture2D[3];

    public static Rect LandCard(int i) { float w=Mathf.Min(300,(Skin.W-56)/3), h=Mathf.Min(Skin.H-82,w/2+154); return Skin.At(Skin.W/2+(i-1.5f)*(w+8)+4,66+(Skin.H-82-h)/2,w,h); }
    public static Rect LandBack => Skin.At(12,10,112,46);

    void LandScreen()
    {
        Dim(.55f);
        Skin.Bold(Skin.At(W/2-200,8,400,48),"Wybierz mapę",27,Skin.Gold);
        if(Skin.Button(LandBack,"Menu",Skin.Sand)) { Lands=false; return; }
        for(int i=0;i<3;i++)
        {
            var r=LandCard(i);
            bool hit=Skin.Tap(r,out bool down);
            if(down) r=Skin.Grow(r,-3);
            float w=r.width/Skin.U, tall=(w-24)/2;
            Skin.Sheet(r);
            if((int)game.Land==i) Skin.Frame(r,Skin.Gold,4,16);
            var frame=Skin.In(r,12,12,w-24,tall);
            if(!views[i]) views[i]=Resources.Load<Texture2D>("Mapy/Podglad-"+(Land)i);
            if(views[i] && Event.current.type==EventType.Repaint) GUI.DrawTexture(frame,views[i],ScaleMode.ScaleAndCrop,false,0,Color.white,0,10*Skin.U);
            Skin.Frame(frame,Skin.Ink,2,10);
            Skin.Text(Skin.In(r,12,tall+18,w-24,30),LandNames[i],21,Skin.Ink,TextAnchor.MiddleCenter,true);
            Skin.Text(Skin.In(r,16,tall+52,w-32,r.height/Skin.U-tall-60),LandRules[i],16,Soft,TextAnchor.UpperCenter,true);
            if(!hit) continue;
            game.Play(null,true,(Land)i);
            return;
        }
    }

    // Ile do zmiany na mapie i gdzie. Dotknięcie pokazuje to miejsce.
    void LandChip(Rect r)
    {
        bool marsh=b.land==Land.Marsh;
        int left=b.TideLeft, wait=marsh ? b.TideWait : b.SlideWait;
        bool now=marsh ? left>0 : b.elapsed-b.SlideTime<2, soon=wait>0 && wait<=(marsh ? Battle.TideWarning : Battle.SlideWarning);
        if(Skin.Tap(r,out bool down)) { if(marsh && b.TideAtCentre) game.Jump(Vector2.zero); else if(!game.Wide) game.Overview(); }
        Color wave=marsh ? new Color32(74,190,200,255) : new Color32(220,238,252,255);
        Skin.Fill(r,down?Skin.Wood:Skin.Dark,12);
        Skin.Frame(r,now || soon && Mathf.Repeat(Time.unscaledTime*3,1)<.5f ? wave : Skin.Ink,1.6f,12);
        string title=!marsh ? now?"Lawina!":$"Lawina za {wait} s" : left>0 ? $"Odpływ za {left} s" : $"Przypływ za {wait} s";
        string where=!marsh ? "Na wszystkie obozy" : b.TideAtCentre ? left>0?"Środek pod wodą":"Zaleje środek" : left>0?"Boczne drogi pod wodą":"Zaleje boczne drogi";
        Skin.Text(Skin.In(r,10,1,146,19),title,14,Skin.White,TextAnchor.MiddleLeft);
        Skin.Text(Skin.In(r,10,18,146,14),where,11,wave,TextAnchor.MiddleLeft);
        float part=marsh ? left>0 ? left/(float)Battle.TideTime : 1-wait/(float)(Battle.TidePeriod-Battle.TideTime) : 1-wait/(float)Battle.SlidePeriod;
        Skin.Bar(Skin.In(r,10,32,144,5),part,wave);
    }

    // Zapowiedź tuż przed zmianą. Atak na zamek i superbroń są ważniejsze.
    bool LandNews(float mid)
    {
        if(b.TideWait>0 && b.TideWait<=Battle.TideWarning) { Toast(mid,(b.TideAtCentre?"Woda zaleje środek za ":"Woda zaleje boczne drogi za ")+b.TideWait+" s",new Color32(110,220,226,255)); return true; }
        if(b.SlideWait>0 && b.SlideWait<=Battle.SlideWarning) { Toast(mid,$"Lawina przy obozach za {b.SlideWait} s!",Skin.White); return true; }
        return false;
    }
}
