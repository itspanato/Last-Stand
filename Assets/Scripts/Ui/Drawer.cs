using UnityEngine;

// Szuflada zakupów. Każdy zakup to cały wiersz z ikoną, skutkiem i ceną, więc łatwo w niego trafić.
public sealed partial class BattleHud
{
    const float DW=372;
    Rect box;
    Rect D(float x,float y,float w,float h) => Skin.In(box,x,y,w,h);
    static readonly Color Soft=new Color32(116,86,64,255);

    void Drawer(float open)
    {
        box=Skin.At(W-(DW+4)*open,4,DW,H-8);
        Skin.Zone(box);
        Skin.Sheet(box);
        bool tabs=shown<=Page.Hero;
        string title=shown==Page.Camps?"Obozy":shown==Page.Rival?Teams[rival]:shown==Page.Army?"Ulepszenia armii":shown==Page.Units?"Jednostki":shown==Page.Defence?"Obrona":shown==Page.Hero?"Bohater":"Koszary";
        Skin.Text(D(16,9,190,42),title,22,Skin.Ink,TextAnchor.MiddleLeft);
        var purse=D(206,13,104,34);
        Skin.Fill(purse,Skin.Ink,12);
        Skin.Icon(Skin.In(purse,3,2,30,30),"Zloto");
        Skin.Text(Skin.In(purse,34,0,64,34),b.economies[0].Gold.ToString(),19,Skin.Gold,TextAnchor.MiddleLeft);
        if(Skin.Key(D(318,8,46,44),Skin.Red,out var face)) { Close(); return; }
        Skin.Text(face,"×",30,Skin.White);
        if(tabs)
        {
            Tab(0,Page.Army,"Armia","Wrecz"); Tab(1,Page.Units,"Oddziały","Gwiazda"); Tab(2,Page.Gate,"Koszary","Koszary-II-0");
            Tab(3,Page.Defence,"Obrona","Pancerz"); Tab(4,Page.Hero,"Bohater","Korona");
        }
        switch(shown)
        {
            case Page.Army: ArmyPage(); break;
            case Page.Units: if(unit>=0) SkillPage(); else UnitsPage(); break;
            case Page.Gate: GatePage(); break;
            case Page.Defence: DefencePage(); break;
            case Page.Hero: HeroPage(); break;
            case Page.Camps: CampsPage(); break;
            case Page.Rival: RivalPage(); break;
        }
    }
    void Tab(int i,Page p,string name,string icon)
    {
        var r=D(10+i*70.6f,54,68,50);
        bool on=shown==p;
        if(Skin.Tap(r,out bool down) && !on) Open(p);
        Skin.Fill(r,on?Skin.Wood:down?Skin.Shade:Skin.Sand,10);
        Skin.Icon(Skin.In(r,20,1,28,28),icon);
        Skin.Text(Skin.In(r,1,30,66,16),name,12,on?Skin.White:Soft);
    }

    // Wiersz zakupu: ikona, nazwa, poziomy, skutek i cena. Zwraca true, gdy zakup ma się odbyć.
    bool Offer(float y,float h,string icon,string name,string effect,int level,int max,int cost,string done=null,string blocked=null)
    {
        var r=D(10,y,DW-20,h);
        int missing=cost-b.economies[0].Gold;
        bool sold=cost==0 || blocked!=null, open=!sold && missing<=0;
        bool hit=Skin.Tap(r,out bool down);
        Skin.Card(r,down?Skin.Shade:open?new Color32(255,250,234,255):Skin.Sand);
        float s=Mathf.Min(h-4,48);
        Skin.Icon(Skin.In(r,5,(h-s)/2,s,s),icon);
        bool pips=max>0;
        Skin.Text(Skin.In(r,58,3,172,h*.42f),name,16.5f,Skin.Ink,TextAnchor.MiddleLeft);
        Skin.Text(Skin.In(r,58,h*.40f,172,pips?h*.32f:h*.52f),effect,12.5f,Soft,TextAnchor.MiddleLeft,!pips);
        for(int i=0;i<max;i++)
        {
            var p=Skin.In(r,58+i*15,h-13,13,7);
            Skin.Fill(p,Skin.Ink,3); Skin.Fill(Skin.Grow(p,-1.2f),i<level?Skin.Green:new Color32(170,142,108,255),2);
        }
        var tag=Skin.In(r,236,(h-42)/2,108,42);
        if(sold) Skin.Text(tag,blocked??done??"Gotowe",15,blocked!=null?Soft:new Color32(58,132,44,255),TextAnchor.MiddleCenter,true);
        else
        {
            Skin.Fill(tag,Skin.Ink,11);
            var c=open?Skin.Gold:Skin.Grey;
            float drop=down&&open?2.4f:0;
            Skin.Fill(Skin.Grow(tag,-1.8f),Color.Lerp(c,Skin.Ink,.4f),9);
            var face=Skin.In(tag,1.8f,1.8f+drop,104.4f,35);
            Skin.Fill(face,c,9);
            Price(face,cost,18,open);
        }
        if(hit && !sold && !open) Say($"Brakuje {missing} złota",Skin.Gold);
        return hit && open;
    }
    bool Crossbows => b.magic[0].Choice==Perk.Crossbows;
    bool Priests => b.magic[0].Choice==Perk.Priests;

    void Tech(float y,Upgrade item,string icon,string name,string effect)
    {
        var e=b.economies[0];
        int level=item==Upgrade.Market?e.Market:e.Tech(item), max=e.Limit(item);
        if(Offer(y,58,icon,name,level>=max && item!=Upgrade.Market && item!=Upgrade.Guards?"Ukończone: cała armia +4% ataku":effect,level,max,e.Cost(item))) b.Buy(0,item);
    }
    void ArmyPage()
    {
        var e=b.economies[0];
        const float y=109,h=60;
        Tech(y,Upgrade.Market,"Targ","Targ",e.Market<e.Limit(Upgrade.Market)?$"Dochód {e.Income} → {Economy.IncomeAt(e.Market+1)} złota/s":$"Dochód {e.Income} złota/s");
        Tech(y+h,Upgrade.Melee,"Wrecz","Broń biała","+2 ataku walczącym wręcz");
        Tech(y+2*h,Upgrade.Ranged,"Dystans","Dystans",Crossbows?"+3 kusznikom, +4 wieży":"+2 łucznikom, +4 wieży");
        Tech(y+3*h,Upgrade.Magic,"Magia","Magia",Priests?"+4 leczenia i ataku kapłanów":"+5 ataku magom");
        Tech(y+4*h,Upgrade.Armor,"Pancerz","Pancerz","+1 pancerza całej armii");
        Tech(y+5*h,Upgrade.Walls,"Mury","Mury","+10% HP budynków, −8% obrażeń");
    }

    static readonly string[,] Skills={
        {"Tarcze","−30% obrażeń od strzał i bełtów"}, {"Pobór","+1 żołnierz w każdej fali"},
        {"Kute groty","+5 obrażeń"}, {"Długi strzał","+1,5 zasięgu"},
        {"Tarany","Podwójne obrażenia budynkom"}, {"Kute zbroje","+35% HP"},
        {"Wielki wybuch","Większy promień ataku"}, {"Mróz","Trafieni idą o 40% wolniej przez 2 s"},
        {"Uderzenie z nieba","Rani wszystkich wokół celu"}, {"Twarde pióra","+40% HP"}
    };
    static string Kind(Battle b,int kind)
    {
        var perk=b.magic[0].Choice;
        return kind==0 ? perk==Perk.Halberds?"Włócznicy":"Piechurzy" : kind==1 ? perk==Perk.Crossbows?"Kusznicy":"Łucznicy" :
            kind==2 ? perk==Perk.Order?"Rycerze":"Ciężka piechota" : kind==3 ? perk==Perk.Priests?"Kapłani":"Magowie" : "Jeźdźcy gryfów";
    }
    static string Face(Battle b,int kind,int team=0)
    {
        var perk=b.magic[team].Choice;
        string n=kind==0 ? perk==Perk.Halberds?"Halabardnik":"Piechur" : kind==1 ? perk==Perk.Crossbows?"Kusznik":"Lucznik" :
            kind==2 ? perk==Perk.Order?"Rycerz":"Ciezka" : kind==3 ? perk==Perk.Priests?"Kaplan":"Mag" : kind==4 ? "Gryf" : "Straznik";
        return n+"-"+team;
    }
    void UnitsPage()
    {
        var e=b.economies[0];
        Skin.Text(D(16,106,340,20),"Każdy oddział uczy się jednej z dwóch umiejętności.",12.5f,Soft,TextAnchor.MiddleLeft);
        for(int k=0;k<=Battle.Griffin;k++)
        {
            var r=D(10,129+k*68,DW-20,64);
            int skill=e.Skill(k);
            bool open=skill==0 && e.Gold>=Economy.SkillCost;
            if(Skin.Tap(r,out bool down)) unit=k;
            Skin.Card(r,down?Skin.Shade:open?new Color32(255,250,234,255):Skin.Sand);
            Skin.Icon(Skin.In(r,4,2,60,60),Face(b,k));
            Skin.Text(Skin.In(r,70,8,160,24),Kind(b,k),17,Skin.Ink,TextAnchor.MiddleLeft);
            Skin.Text(Skin.In(r,70,33,164,20),skill>0?Skills[2*k+skill-1,0]:$"{Skills[2*k,0]} albo {Skills[2*k+1,0].ToLower()}",12.5f,skill>0?new Color32(58,132,44,255):Soft,TextAnchor.MiddleLeft);
            if(skill>0) Skin.Icon(Skin.In(r,284,12,40,40),"Gwiazda");
            else Price(Skin.In(r,236,11,108,42),Economy.SkillCost,18,open);
        }
    }
    void SkillPage()
    {
        var e=b.economies[0];
        int skill=e.Skill(unit);
        if(Skin.Button(D(12,112,92,44),"Wróć",Skin.Sand)) { unit=-1; return; }
        Skin.Icon(D(120,104,84,84),Face(b,unit));
        Skin.Text(D(206,112,154,40),Kind(b,unit),18,Skin.Ink,TextAnchor.MiddleLeft,true);
        Skin.Text(D(206,150,154,34),skill>0?"Wyuczone na stałe":"Wybór jest na stałe",13,Soft,TextAnchor.MiddleLeft);
        for(int i=0;i<2;i++)
        {
            bool mine=skill==i+1;
            if(Offer(196+i*88,82,"Gwiazda",Skills[2*unit+i,0],Skills[2*unit+i,1],0,0,Economy.SkillCost,null,mine?"Działa od następnej fali":skill>0?"Niewybrane":null))
            { b.Train(0,unit,i+1); return; }
        }
    }

    void LaneTabs(float y)
    {
        if(!b.four) return;
        for(int l=0;l<3;l++)
        {
            var r=D(10+l*118,y,115,44);
            if(Skin.Button(r,Fronts[l],b.lane==l?Skin.Blue:Skin.Sand,16)) { b.lane=l; game.Front(l); }
        }
    }
    void Troop(float x,float y,int kind,int count,bool faint=false)
    {
        var r=D(x,y,62,66);
        Skin.Card(r,Skin.Sand);
        Skin.Icon(Skin.In(r,5,1,52,52),Face(b,kind),faint?.4f:1);
        Skin.Bold(Skin.In(r,0,45,58,20),"×"+count,16,Skin.White,TextAnchor.MiddleRight);
    }
    void GatePage()
    {
        var e=b.economies[0];
        LaneTabs(110);
        float y=b.four?160:112;
        int level=e.Level(b.lane), slot=b.Active;
        bool stands=b.gateHp[slot]>0;
        Skin.Icon(D(12,y,112,112),stands?$"Koszary-{Levels[level-1]}-0":"Ruiny-Koszary");
        Skin.Text(D(132,y+8,226,30),stands?"Koszary "+Levels[level-1]:"Koszary zburzone",21,Skin.Ink,TextAnchor.MiddleLeft);
        Skin.Bar(D(132,y+42,226,16),b.gateHp[slot]/(float)b.BarracksMax(0),Skin.Blue);
        Skin.Bold(D(132,y+41,226,16),$"{b.gateHp[slot]} / {b.BarracksMax(0)}",12,Skin.White);
        Skin.Text(D(132,y+62,226,40),stands?$"Fala {b.Wave+1} wyrusza za {Mathf.CeilToInt(b.UntilWave)} s":"Bez koszar fale wychodzą co 17 s",13.5f,Soft,TextAnchor.MiddleLeft,true);
        Skin.Text(D(14,y+112,340,20),"Skład każdej fali",13.5f,Soft,TextAnchor.MiddleLeft);
        float x=10;
        Troop(x,y+133,0,b.Footmen(0)); x+=66;
        Troop(x,y+133,1,2); x+=66;
        if(level>1 || b.RidesEarly(0,b.lane)) { Troop(x,y+133,2,1); x+=66; }
        if(level>2) { Troop(x,y+133,3,1); x+=66; }
        if(level>3) Troop(x,y+133,4,1);
        string gain=level==1?"Dołącza "+(b.magic[0].Choice==Perk.Order?"rycerz":"ciężki piechur"):level==2?"Dołącza "+(Priests?"kapłan":"mag"):level==3?"Dołącza jeździec gryfa":"Najwyższy poziom";
        if(Offer(y+206,66,level<4?$"Koszary-{Levels[level]}-0":"Koszary-IV-0",level<4?"Koszary "+Levels[level]:"Koszary IV",gain,0,0,e.Cost(Upgrade.Barracks,b.lane),"Ukończone",stands?null:"Zburzone")) b.Buy(0,Upgrade.Barracks,b.lane);
    }

    static readonly string[] Reinforcements={ "Dołącza ciężki","Dołącza mag","Dołącza gryf","Dołącza drugi ciężki","Dołącza drugi mag" };
    void DefencePage()
    {
        LaneTabs(110);
        float y=b.four?160:112, h=b.four?74:86;
        Help(y,h-4,Aid.Castle,$"Zamek-{Levels[CastleRank(b,0)]}-0","Napraw zamek",$"HP {b.hp[0]} / {b.CastleMax(0)}  ·  +{b.RepairPower}");
        Help(y+h,h-4,Aid.Barracks,b.gateHp[b.Active]>0?$"Koszary-{Levels[b.economies[0].Level(b.lane)-1]}-0":"Ruiny-Koszary","Napraw koszary",$"HP {b.gateHp[b.Active]} / {b.BarracksMax(0)}  ·  +{b.RepairPower}");
        string boost=b.CampBonus(0)>0?$"{b.GuardCount(0)} żołnierzy  ·  +{10*b.CampBonus(0)}% siły":$"{b.GuardCount(0)} żołnierzy pod zamkiem";
        Help(y+2*h,h-4,Aid.Guards,"Posilki","Wezwij posiłki",boost);
        var e=b.economies[0];
        int level=e.Tech(Upgrade.Guards), max=e.Limit(Upgrade.Guards);
        if(Offer(y+3*h+8,72,"Posilki","Większe posiłki",level<max?Reinforcements[level]:"Najwyższy poziom",level,max,e.Cost(Upgrade.Guards))) b.Buy(0,Upgrade.Guards);
    }
    void Help(float y,float h,Aid aid,string icon,string name,string effect)
    {
        int wait=b.Cooldown(0,aid,b.lane);
        string blocked=aid==Aid.Barracks && b.gateHp[b.Active]==0?"Zburzone":wait>0?$"Za {wait} s":b.CanAid(0,aid,b.lane)?null:aid==Aid.Guards?"Limit armii":"Pełne HP";
        if(Offer(y,h,icon,name,effect,0,0,b.Price(0,aid),null,blocked)) b.Support(0,aid,b.lane);
    }

    void HeroPage()
    {
        var h=b.heroes[0];
        int line=h.Body?.lane??b.lane;
        Skin.Card(D(12,112,140,150),Skin.Sand,14);
        Skin.Icon(D(18,114,128,128),"Straznik-0",h.Body==null && h.Recruited?.5f:1);
        Skin.Text(D(162,112,198,30),"Strażnik",22,Skin.Ink,TextAnchor.MiddleLeft);
        Skin.Text(D(162,140,198,22),$"Poziom {h.Level}",16,new Color32(176,104,20,255),TextAnchor.MiddleLeft);
        Skin.Bar(D(162,166,196,14),h.Required==0?1:h.Xp/(float)h.Required,Skin.Gold);
        Skin.Bold(D(162,165,196,14),h.Required==0?"Poziom maksymalny":$"{h.Xp} / {h.Required}",11,Skin.White);
        Stat(162,190,"Leczenie",h.Body!=null?$"{h.Body.hp} / {h.Stats.maxHp}":h.Stats.maxHp.ToString());
        Stat(162,214,"Dystans",(h.Body!=null?h.Body.Damage:h.Stats.damage).ToString());
        Stat(162,238,"Pancerz",(h.Body!=null?h.Body.Armor:h.Stats.armor).ToString());
        Skin.Text(D(16,268,340,40),b.magic[0].Choice==Perk.Banner?$"Sztandar daje +{b.BannerPower(0)} ataku wojsku wokół bohatera i rośnie z poziomem.":
            "Zdobywa doświadczenie za wrogów pokonanych w pobliżu. Po śmierci zachowuje poziom.",13,Soft,TextAnchor.MiddleLeft,true);
        var big=D(12,b.four?364:318,DW-24,62);
        if(h.Body!=null)
        {
            if(b.four) Skin.Text(D(16,314,340,40),"Walczy na linii: "+Fronts[line].ToLower(),15,Skin.Ink);
            if(Skin.Button(big,"Pokaż bohatera",Skin.Blue,20)) { game.HeroView(); b.selected=h.Body; page=Page.None; }
            return;
        }
        LaneTabs(314);
        line=b.lane;
        int wait=b.ReturnIn(0), missing=h.Price-b.economies[0].Gold;
        string verb=h.Recruited?"Przywróć":"Przywołaj";
        if(wait>0) Skin.Button(big,$"Wraca za {wait} s",Skin.Grey,20,false);
        else if(!b.CanSummon(0,line)) Skin.Button(big,"Za dużo wojska na linii",Skin.Grey,18,false);
        else if(missing>0) Skin.Button(big,$"{verb}: {h.Price} złota, brakuje {missing}",Skin.Grey,17,false);
        else if(Skin.Button(big,$"{verb} za {h.Price} złota",Skin.Green,20)) b.Summon(0,line);
    }
    void Stat(float x,float y,string icon,string value)
    {
        Skin.Icon(D(x,y,22,22),icon);
        Skin.Text(D(x+28,y,160,22),value,15.5f,Skin.Ink,TextAnchor.MiddleLeft);
    }

    static readonly string[] Places={ "Zachodni","Północny","Wschodni","Południowy" };
    void CampsPage()
    {
        Skin.Text(D(16,56,340,24),$"Twoje obozy: {b.Owned(0)} z 4  ·  zarobiły {b.campGold[0]} złota",14.5f,Soft,TextAnchor.MiddleLeft);
        for(int i=0;i<4;i++)
        {
            var c=b.camps[i];
            var r=D(10,86+i*74,DW-20,70);
            if(Skin.Tap(r,out bool down)) game.CampAt(i);
            Skin.Card(r,down?Skin.Shade:Skin.Sand);
            Skin.Icon(Skin.In(r,5,2,66,66),"Oboz-"+(c.Owner<0?4:c.Owner));
            Skin.Text(Skin.In(r,80,9,170,26),Places[i],18,Skin.Ink,TextAnchor.MiddleLeft);
            Skin.Text(Skin.In(r,80,36,170,22),c.Contested?"Trwa walka":c.Challenger>=0?"Przejmują: "+Teams[c.Challenger].ToLower():c.Owner<0?"Wolny":Teams[c.Owner],14,Soft,TextAnchor.MiddleLeft);
            if(c.Challenger>=0) Skin.Bar(Skin.In(r,250,28,90,14),c.Progress/(float)Camp.CaptureTicks,Skin.Side(c.Challenger));
            else if(c.Owner>=0) Skin.Text(Skin.In(r,244,0,100,70),$"+{b.CampPay(c.Owner)}/s",18,new Color32(176,104,20,255));
        }
        string bonus=b.CampZeal>0?$"Każdy obóz daje całej armii +{b.CampZeal}% ataku.":b.magic[0].Choice==Perk.Camps?
            (b.CampBonus(0)==0?"Zdobądź obóz, żeby wzmocnić posiłki.":$"Posiłki: +{10*b.CampBonus(0)}% siły, co {b.GuardPeriod(0):0.0} s.".Replace('.',',')):$"Od {Battle.ZealStart/60}. minuty każdy obóz wzmacnia atak armii.";
        Skin.Text(D(18,388,336,70),"Obóz przejmuje ciężka piechota albo bohater po 2 s w kręgu.\n"+bonus,13.5f,Soft,TextAnchor.UpperLeft,true);
    }

    void RivalPage()
    {
        var c=b.commanders[rival];
        var e=b.economies[rival];
        var m=b.magic[rival];
        Skin.Card(D(12,60,120,120),Color.Lerp(Skin.Side(rival),Skin.Paper,.55f),14);
        bool live=b.hp[rival]>0;
        Skin.Icon(D(16,62,112,112),live?$"Zamek-{Levels[CastleRank(b,rival)]}-{rival}":"Ruiny-Zamek");
        Skin.Text(D(142,62,216,26),live?$"Zamek {Mathf.Max(0,b.hp[rival])} HP":"Zamek zburzony",18,Skin.Ink,TextAnchor.MiddleLeft);
        Skin.Bar(D(142,92,212,14),b.hp[rival]/(float)b.CastleMax(rival),Skin.Side(rival));
        Skin.Text(D(142,112,216,22),"Plan: "+Openings[(int)c.style].ToLower(),15,Skin.Ink,TextAnchor.MiddleLeft);
        Skin.Text(D(142,134,216,22),"Perk: "+Perks[(int)m.Choice],15,Skin.Ink,TextAnchor.MiddleLeft);
        Skin.Text(D(142,156,216,22),$"Złoto {e.Gold}, dochód {e.Income}/s",14,Soft,TextAnchor.MiddleLeft);
        if(!live) return;
        for(int k=0;k<4;k++)
        {
            var item=k==0?Upgrade.Melee:k==1?Upgrade.Ranged:k==2?Upgrade.Magic:Upgrade.Armor;
            var r=D(10+k*88.6f,190,86,56);
            Skin.Card(r,Skin.Sand);
            Skin.Icon(Skin.In(r,6,8,40,40),k==0?"Wrecz":k==1?"Dystans":k==2?"Magia":"Pancerz");
            Skin.Text(Skin.In(r,46,0,36,56),e.Tech(item).ToString(),22,Skin.Ink);
        }
        bool saved=c.LastTime==(int)b.elapsed && c.Goal==c.Last;
        Line(256,saved?"Właśnie kupił":c.Cost==0?"Cel":"Zbiera na",c.Goal+(c.Cost>0 && !saved?$" ({c.Cost})":""));
        Line(306,"Dlaczego",c.Reason);
        Line(356,"Ostatni zakup",c.Last+(c.LastTime>0?"  ·  "+Clock(c.LastTime):""));
        Line(406,"Ostatni czar",m.Casts==0?"Jeszcze żaden":(m.LastSpell==Spell.Rally?"Okrzyk":"Leczenie")+"  ·  "+Clock(m.LastTime));
    }
    void Line(float y,string name,string value)
    {
        var r=D(10,y,DW-20,46);
        Skin.Card(r,Skin.Sand);
        Skin.Text(Skin.In(r,12,4,326,16),name,11.5f,Soft,TextAnchor.MiddleLeft);
        Skin.Text(Skin.In(r,12,19,326,22),value,15.5f,Skin.Ink,TextAnchor.MiddleLeft);
    }
}
