using UnityEngine;

public sealed class UnitCard
{
    Rect panel;
    float scale;
    GUIStyle text;
    static readonly Color Gold = new Color32(255,208,126,255);
    static readonly Color Mint = new Color32(121,242,179,255);
    static readonly Color Muted = new Color32(192,208,223,255);

    void Layout()
    {
        Rect safe = Screen.safeArea;
        scale = Mathf.Min(safe.width/896f,safe.height/480f);
        panel = new Rect(safe.center.x-436*scale,Screen.height-safe.yMax+120*scale,318*scale,348*scale);
    }
    public bool Blocks(Vector2 p)
    {
        Layout();
        return panel.Contains(new Vector2(p.x,Screen.height-p.y));
    }
    Rect Box(float x,float y,float w,float h) => new Rect(panel.x+x*scale,panel.y+y*scale,w*scale,h*scale);

    static void Fill(Rect area,Color color)
    {
        Color old = GUI.color;
        GUI.color=color;
        GUI.DrawTexture(area,Texture2D.whiteTexture);
        GUI.color=old;
    }
    void Label(Rect rect,string value,Color color,int size=16,bool center=false)
    {
        text.fontSize=Mathf.RoundToInt(size*scale);
        text.alignment=center?TextAnchor.MiddleCenter:TextAnchor.MiddleLeft;
        text.normal.textColor=color;
        GUI.Label(rect,value,text);
    }
    bool Button(Rect rect,string title)
    {
        bool pressed=GUI.Button(rect,GUIContent.none,GUIStyle.none);
        Fill(rect,new Color32(35,55,76,255));
        Label(rect,title,Gold,17,true);
        return pressed;
    }
    void Row(int index,string name,string value)
    {
        int y=78+index*26;
        Label(Box(14,y,110,26),name,Muted);
        Label(Box(126,y,183,26),value,Color.white);
    }
    public void Draw(Battle b)
    {
        var f=b.selected;
        if(f==null || f.hp<=0) return;
        Layout();
        text ??= new GUIStyle {fontStyle=FontStyle.Bold};
        var v=f.stats;
        Color team=BattleHud.SideColor(f.team);
        Fill(panel,new Color32(9,16,24,251));
        Fill(Box(0,0,318,3),team);
        Label(Box(14,6,250,42),f.kind==Hero.Kind?$"Strażnik · poz. {b.heroes[f.team].Level}":v.label+"  #"+f.id,team,19);
        if(Button(Box(268,5,45,43),"×")) {b.selected=null;return;}
        Fill(Box(14,51,290,21),new Color32(25,41,52,255));
        Fill(Box(14,51,290f*f.hp/v.maxHp,21),new Color32(22,112,79,255));
        Label(Box(14,51,290,21),f.hp+" / "+v.maxHp+" HP",Color.white,15,true);
        Row(0,"Obrażenia",f.Damage+"  ·  "+v.damageType.Label);
        Row(1,"Pancerz",f.Armor+"  ·  "+v.armorType.Label);
        Row(2,"Zasięg",v.range.ToString("0.#")+"  ·  co "+v.attackInterval.ToString("0.##")+" s");
        Row(3,"Obszar",v.splash>0?"Promień "+v.splash.ToString("0.#"):f.Crossbowman?"Do 3 wrogów w linii":"Jeden cel");
        Row(4,"Stan",f.state);
        Row(5,"Cel",f.targetId==-2?"Koszary":f.targetId<0?"Brak":f.targetId==0?"Zamek":"#"+f.targetId);
        Label(Box(14,237,294,25),"Atak bazowy "+v.damage+"   Bonus "+(f.bonus+f.PerkAttack).ToString("+0;-0;0")+(4*f.mastery+f.zeal>0?$"   Armia +{4*f.mastery+f.zeal}%":""),Gold);
        if(f.kind==Hero.Kind)
        {
            var h=b.heroes[f.team];
            Label(Box(14,262,294,25),h.Required>0?$"Doświadczenie  {h.Xp} / {h.Required}":"Poziom maksymalny",Mint);
        }
        else Label(Box(14,262,294,25),f.buff>0?"Wzmocnienie +5  ·  "+Mathf.CeilToInt(f.buff)+" s":
            f.banner>0?$"Sztandar  ·  +{f.PerkAttack} ataku, +{f.PerkArmor} pancerza":f.camps>0?$"Wojenne Obozy  ·  +{10*f.camps}% siły":
            f.zeal>0?$"Obozy  ·  +{f.zeal}% ataku":
            v.trait==UnitStats.Trait.Shield?"Tarcze  ·  −30% od strzał":v.trait==UnitStats.Trait.Ram?"Tarany  ·  2× budynkom":
            v.trait==UnitStats.Trait.Frost?"Mróz  ·  spowalnia o 40%":
            "Brak aktywnych efektów",f.buff>0||f.banner>0||f.camps>0||f.zeal>0||v.trait!=UnitStats.Trait.None?Mint:Muted);
        if(b.economies!=null)
        {
            Label(Box(14,286,294,26),"Pancerz "+v.armor+"  Bonus +"+(f.armorBonus+f.PerkArmor)+
                (f.Fortified?"  Hart +2":""),Gold);
            string skill=f.Priest?$"Mana {f.mana}/30 · Leczy {Battle.Mending+f.bonus} HP":
                f.Knight?(f.chargeWait>0?$"Szarża za {Mathf.CeilToInt(f.chargeWait)} s":"Szarża: 2× cios i ogłuszenie"):
                f.Crossbowman?"Bełt: 100%, 60% i 30% obrażeń":
                f.kind==3?$"Mana {f.mana}/30 · Wybuch +15":
                f.Halberdier?"+50% na ciężkich i bohaterów":
                f.kind==2?"Hart +2 przy HP do 50%":
                v.flying?"Lata: piechota go nie dosięga":
                f.kind==Hero.Kind && f.buff>0?$"Okrzyk +5  ·  {Mathf.CeilToInt(f.buff)} s":
                "";
            Label(Box(14,313,294,26),skill,Mint);
        }
        else if(Button(Box(10,293,298,46),"Test  ·  +5 do ataku na 10 s")) f.buff=10;
    }
}
