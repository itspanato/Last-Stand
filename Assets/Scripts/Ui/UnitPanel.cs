using UnityEngine;

// Karta dotkniętego żołnierza. Zastępuje na chwilę minimapę.
public sealed partial class BattleHud
{
    static readonly string[] Troops={ "Piechur","Lucznik","Ciezka","Mag","Gryf","Straznik","Halabardnik","Rycerz","Kusznik","Kaplan" };
    Rect CardArea => Skin.At(6,H-(b.economies==null?304:254),286,b.economies==null?298:248);
    void UnitCard()
    {
        var f=b.selected;
        if(f==null || f.hp<=0 || results) return;
        var v=f.stats;
        const float w=286;
        bool lab=b.economies==null;
        var r=CardArea;
        Skin.Zone(r); Skin.Sheet(r);
        bool hero=f.kind==Hero.Kind;
        Skin.Card(Skin.In(r,10,10,78,78),Color.Lerp(Skin.Side(f.team),Skin.Paper,.5f),12);
        Skin.Icon(Skin.In(r,11,10,76,76),Troops[f.Model]+"-"+f.team);
        Skin.Text(Skin.In(r,96,10,136,26),v.label,18,Skin.Ink,TextAnchor.MiddleLeft);
        Skin.Text(Skin.In(r,96,34,136,18),hero?$"Poziom {b.heroes[f.team].Level}":Teams[f.team],13,Soft,TextAnchor.MiddleLeft);
        if(Skin.Key(Skin.In(r,w-54,8,46,44),Skin.Red,out var face)) { b.selected=null; return; }
        Skin.Text(face,"×",28,Skin.White);
        Skin.Bar(Skin.In(r,96,62,180,17),f.hp/(float)Mathf.Max(1,v.maxHp),Skin.Side(f.team));
        Skin.Bold(Skin.In(r,96,61,180,17),$"{f.hp} / {v.maxHp}",12.5f,Skin.White);
        int plus=f.bonus+f.PerkAttack+(f.buff>0?5:0), percent=4*f.mastery+f.zeal, guard=f.armorBonus+f.PerkArmor+(f.Fortified?2:0);
        Cell(r,0,f.kind==1||f.kind==3||hero?"Dystans":"Wrecz",f.Damage.ToString(),$"{v.damage}{(plus!=0?$" {plus:+0;-0}":"")}{(percent>0?$" +{percent}%":"")}");
        Cell(r,1,"Pancerz",f.Armor.ToString(),$"{v.armor}{(guard>0?$" +{guard}":"")}  {v.armorType.Label.ToLower()}");
        Cell(r,2,"Klepsydra",v.attackInterval.ToString("0.##").Replace('.',',')+" s",v.damageType.Label.ToLower());
        Cell(r,3,"Gwiazda",v.range.ToString("0.#").Replace('.',','),v.splash>0?"obszar "+v.splash.ToString("0.#").Replace('.',','):"zasięg");
        string skill=f.Priest?$"Mana {f.mana}/30, leczy {Battle.Mending+f.bonus} HP":
            f.Knight?(f.chargeWait>0?$"Szarża za {Mathf.CeilToInt(f.chargeWait)} s":"Szarża: podwójny cios i ogłuszenie"):
            f.Crossbowman?"Bełt: 100%, 60% i 30% obrażeń":
            f.kind==3?$"Mana {f.mana}/30, potem wybuch +15":
            f.Halberdier?"+50% na ciężkich i bohaterów":
            f.kind==2?"Hart: +2 pancerza przy połowie HP":
            v.flying?"Lata: piechota go nie dosięga":
            hero?(b.heroes[f.team].Required>0?$"Doświadczenie {b.heroes[f.team].Xp} / {b.heroes[f.team].Required}":"Poziom maksymalny"):"Podstawowa jednostka linii";
        string effect=f.buff>0?$"Okrzyk: +5 ataku jeszcze {Mathf.CeilToInt(f.buff)} s":
            f.banner>0?$"Sztandar: +{f.PerkAttack} ataku, +{f.PerkArmor} pancerza":f.camps>0?$"Wojenne Obozy: +{10*f.camps}% siły":
            f.zeal>0?$"Obozy: +{f.zeal}% ataku":
            v.trait==UnitStats.Trait.Shield?"Tarcze: −30% od strzał":v.trait==UnitStats.Trait.Ram?"Tarany: podwójnie w budynki":
            v.trait==UnitStats.Trait.Frost?"Mróz: spowalnia o 40%":f.state;
        Skin.Text(Skin.In(r,14,194,w-28,22),skill,13.5f,Skin.Ink,TextAnchor.MiddleLeft);
        Skin.Text(Skin.In(r,14,216,w-28,22),effect,13.5f,new Color32(58,120,44,255),TextAnchor.MiddleLeft);
        if(lab && Skin.Button(Skin.In(r,12,242,w-24,46),"Test: +5 ataku na 10 s",Skin.Gold,15)) f.buff=10;
    }
    static void Cell(Rect r,int i,string icon,string value,string detail)
    {
        var c=Skin.In(r,10+134*(i%2),94+49*(i/2),131,46);
        Skin.Card(c,Skin.Sand);
        Skin.Icon(Skin.In(c,4,7,32,32),icon);
        Skin.Text(Skin.In(c,41,3,86,24),value,18,Skin.Ink,TextAnchor.MiddleLeft);
        Skin.Text(Skin.In(c,41,25,86,17),detail,11.5f,Soft,TextAnchor.MiddleLeft);
    }
}
