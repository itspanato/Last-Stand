using UnityEngine;

// Dwa suwaki: muzyka i odgłosy. Ten sam panel stoi w menu i pod pauzą.
public sealed partial class BattleHud
{
    static readonly string[] SoundNames={ "Muzyka","Odgłosy" };
    public static Rect SoundSheet(bool menu) => menu ? Skin.At(Skin.W-318,Skin.H-94,306,86) : Skin.At(Skin.W/2-190,Skin.H/2+138,380,86);
    public static Rect SoundSlider(bool menu,int i) { var r=SoundSheet(menu); return Skin.In(r,92,9+i*35,r.width/Skin.U-154,33); }

    void SoundPanel(bool menu)
    {
        var sheet=SoundSheet(menu);
        Skin.Zone(sheet);
        Skin.Sheet(sheet,14);
        for(int i=0;i<2;i++)
        {
            float old=i==0 ? Sound.Music : Sound.Effects;
            var r=SoundSlider(menu,i);
            Skin.Text(Skin.In(sheet,16,9+i*35,76,33),SoundNames[i],15,Skin.Ink,TextAnchor.MiddleLeft);
            float now=Slider(r,old,out bool released);
            Skin.Text(new Rect(r.xMax+4*Skin.U,r.y,46*Skin.U,r.height),now<=0 ? "brak" : Mathf.RoundToInt(now*100)+"%",14,Skin.Ink);
            if(now!=old) { if(i==0) Sound.Music=now; else Sound.Effects=now; }
            // Próbka głośności po puszczeniu suwaka odgłosów.
            if(released) { PlayerPrefs.Save(); if(i==1) Sound.Touch("miecz"); }
        }
    }
    // Palec może złapać w dowolnym miejscu paska i zjechać poza niego.
    static float Slider(Rect r,float value,out bool released)
    {
        released=false;
        int id=GUIUtility.GetControlID(FocusType.Passive);
        var e=Event.current;
        float knob=22*Skin.U, x=r.x+knob/2, w=r.width-knob;
        bool grab=e.type==EventType.MouseDown && e.button==0 && r.Contains(e.mousePosition) && GUIUtility.hotControl==0;
        if(grab) GUIUtility.hotControl=id;
        if(GUIUtility.hotControl==id && (grab || e.type==EventType.MouseDrag || e.type==EventType.MouseUp))
        {
            value=Mathf.Round(Mathf.Clamp01((e.mousePosition.x-x)/w)*20)/20;
            if(e.type==EventType.MouseUp) { GUIUtility.hotControl=0; released=true; }
            e.Use();
        }
        Skin.Bar(new Rect(r.x,r.center.y-6*Skin.U,r.width,12*Skin.U),(value*w+knob/2)/r.width*(value>0?1:0),Skin.Green);
        var k=new Rect(x+value*w-knob/2,r.center.y-knob/2,knob,knob);
        Skin.Fill(k,Skin.Ink,11); Skin.Fill(Skin.Grow(k,-2),Skin.Gold,9);
        return value;
    }
}
