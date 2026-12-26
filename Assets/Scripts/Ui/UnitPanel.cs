using UnityEngine;

// Karta dotkniętego żołnierza. Zastępuje na chwilę minimapę.
public sealed partial class BattleHud
{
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
        Skin.Icon(Skin.In(r,11,10,76,76),Folk.Troops[f.Model]+"-"+(f.beast?f.team:f.wild?f.owner:f.team));
        Skin.Text(Skin.In(r,96,10,136,26),v.label,18,Skin.Ink,TextAnchor.MiddleLeft);
        Skin.Text(Skin.In(r,96,34,136,18),hero?$"Poziom {b.HeroOf(f).Level}":f.team==Battle.Wild?"Niczyj":Teams[f.team],13,Soft,TextAnchor.MiddleLeft);
        if(Skin.Key(Skin.In(r,w-54,8,46,44),Skin.Red,out var face)) { b.selected=null; return; }
        Skin.Text(face,"×",28,Skin.White);
        Skin.Bar(Skin.In(r,96,62,180,17),f.hp/(float)Mathf.Max(1,v.maxHp),Skin.Side(f.team));
        Skin.Bold(Skin.In(r,96,61,180,17),$"{f.hp} / {v.maxHp}",12.5f,Skin.White);
        int plus=f.bonus+f.PerkAttack+(f.buff>0?5:0), percent=(f.race==Race.Humans || f.race==Race.Demons || f.race==Race.Undead || f.race==Race.Makers || Kin.New(f.race)?4*f.mastery:0)+f.zeal+f.fury+f.bond, guard=f.armorBonus+f.PerkArmor+f.shell+f.hard+(f.Fortified?2:0);
        if(f.Resonator) plus+=f.Runes/2;
        float pace=v.attackInterval*100/(100+f.swift);
        Cell(r,0,v.projectileSpeed>0?"Dystans":"Wrecz",f.Damage.ToString(),$"{v.damage}{(plus!=0?$" {plus:+0;-0}":"")}{(percent>0?$" +{percent}%":"")}");
        Cell(r,1,"Pancerz",f.Armor.ToString(),$"{v.armor}{(guard>0?$" +{guard}":"")}  {v.armorType.Label.ToLower()}");
        Cell(r,2,"Klepsydra",pace.ToString("0.##").Replace('.',',')+" s",v.damageType.Label.ToLower());
        Cell(r,3,"Gwiazda",v.range.ToString("0.#").Replace('.',','),v.splash>0?"obszar "+v.splash.ToString("0.#").Replace('.',','):"zasięg");
        string skill=f.beast?(f.team==Battle.Wild?$"Kto zada najwięcej ran, bierze {b.PrizeValue} złota albo jego":"Idzie środkiem na zamek naprzeciwko"):Kin.New(f.race) || f.thrall?KinSkill(f):f.race==Race.Makers?MakerSkill(f):f.race==Race.Undead?UndeadSkill(f):f.race==Race.Demons?InfernalSkill(f):f.race==Race.Fungi?FungalSkill(f):f.race==Race.Stones?StoneSkill(f):f.Priest?$"Mana {f.mana}/30, leczy {Battle.Mending+f.bonus} HP":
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
            v.trait==UnitStats.Trait.Frost?"Mróz: spowalnia o 40%":f.venomTime>0?$"Zatruty lub płonie: −{f.venom} HP/s jeszcze {f.venomTime} s":
            KinEffect(f) is string sign?sign:
            f.race==Race.Makers && MakerEffect(f) is string known?known:
            (f.race==Race.Fungi || f.race==Race.Demons || f.race==Race.Undead || f.race==Race.Makers || Kin.New(f.race)) && f.cores==null && !f.keeper && !f.thrall && f.parts==null && !f.Worthless && !f.fiend && !f.beast && !hero && b.economies!=null && f.kind<=Battle.Griffin && b.economies[f.team].Skill(f.kind)>0?"Umiejętność: "+Folk.Of(f.race).skills[2*f.kind+b.economies[f.team].Skill(f.kind)-1,0]:
            f.race==Race.Stones?$"Warstwy: atak {f.rage}, pancerz {f.ward}, tempo {f.haste}, życie {f.life}":
            f.regrow>0?$"Odzyskuje {f.regrow} HP/s":f.state;
        Skin.Text(Skin.In(r,14,194,w-28,22),skill,13.5f,Skin.Ink,TextAnchor.MiddleLeft);
        Skin.Text(Skin.In(r,14,216,w-28,22),effect,13.5f,new Color32(58,120,44,255),TextAnchor.MiddleLeft);
        if(lab && Skin.Button(Skin.In(r,12,242,w-24,46),"Test: +5 ataku na 10 s",Skin.Gold,15)) f.buff=10;
    }
    string UndeadSkill(Fighter f)
    {
        if(f.kind==Hero.Kind) return f.rising>0?"Podnosi się z martwych":b.CanRise(f)?$"Raz wstanie po śmierci z {Battle.RiseShare}% HP":
            f.Has(Perk.Ringer)?"Zbiera siły, żeby znowu wstać z martwych":"Już raz wstał z martwych";
        return f.colossus?$"Złożony z {Battle.ColossusBones} poległych":
            f.Warden?f.raised?"Wstał z martwych, drugi raz już nie wstanie":"Po śmierci wstaje jako strażnik":
            f.raised?"Podniesiony z kości: wróg nic za niego nie dostaje":
            f.kind==3?$"Mana {f.mana}/{Battle.RaiseCost}, potem podnosi {(f.Lich?"dwa ciała":"jedno ciało")} obok":
            f.stats.flying?"Lata: piechota go nie dosięga":"Po śmierci zostawia kości dla dzwonu";
    }
    string InfernalSkill(Fighter f)
    {
        if(f.kind==Hero.Kind)
            return f.close && f.apart?"Więź: atak, obrona i pomoc z daleka naraz":f.close?$"Razem: +{f.bond}% ataku, −{f.guard}% obrażeń":
                f.apart?f.twin?$"Osobno: Azar daje jej +{f.bond}% ataku":"Osobno: Nerga leczy go co 6 s":"Bez drugiego bohatera nie ma premii";
        return f.wild?$"Zerwał pęta! Wypali się za {Mathf.CeilToInt(f.burn)} s":
            f.fiend?"Przywołany z portalu, spętany":
            f.Summoner?"Dzięki niemu demony są zawsze spętane":
            f.kind==3?$"Mana {f.mana}/30, potem wybuch +15":
            f.stats.flying?"Lata: piechota i spaczona ziemia go nie sięgają":
            f.stats.venom>0?$"Podpala: {f.stats.venom} HP/s, omija pancerz":"Każdy zabity daje demonom podwójne złoto";
    }
    string StoneSkill(Fighter f)
    {
        if(f.kind==Hero.Kind) return b.economies!=null?$"Warstwy dla sąsiadów: {b.HeartLayers(f.team)}":"Dodaje warstwy ponad limit";
        return f.Lodestone?$"Aura ataku, po śmierci echo na {Battle.EchoTime} s":
            f.Resonator?$"Warstwy dodają mu {f.Runes/2} obrażeń":
            f.Dimmer?$"Wrogowie obok: −{Battle.GloomStep}% ataku":
            f.kind==0?"Niesie aurę ataku":f.kind==1?"Niesie aurę tempa":f.kind==2?"Niesie aurę pancerza":
            f.kind==3?"Niesie aurę życia":"Lata i niesie wszystkie cztery aury";
    }
    string FungalSkill(Fighter f)
    {
        var v=f.stats;
        if(f.kind==Hero.Kind) return b.heroes[f.team].Required>0?$"Doświadczenie {b.heroes[f.team].Xp} / {b.heroes[f.team].Required}":"Poziom maksymalny";
        return f.sprout?"Młody odrost: nie zostawia zarodnika":
            f.Puffball?$"Po śmierci wybucha: {Battle.BurstDamage+2*f.bonus} obrażeń":
            f.Stump?"Korzenie spowalniają wrogów obok":
            f.Morel?"Jego ofiary odrastają po twojej stronie":
            f.Deathcap?$"Jad {v.venom} HP/s przeskakuje na sąsiadów":
            v.venom>0?$"Jad: {v.venom} HP/s, omija pancerz":
            v.bark?"Kora: −30% od strzał i czarów":
            v.flying?"Lata: piechota go nie dosięga":"Po śmierci zostawia zarodnik";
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
