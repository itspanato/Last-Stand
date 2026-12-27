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
        string title=shown==Page.Own?OwnTitle:shown==Page.Forge?"Prototyp boga":shown==Page.Weapon?Mine.weapon:shown==Page.Camps?(b.Haunted?"Obozy i środek":"Obozy"):shown==Page.Rival?Teams[rival]:shown==Page.Army?"Ulepszenia armii":shown==Page.Units?"Jednostki":shown==Page.Defence?"Obrona":shown==Page.Hero?"Bohater":"Koszary";
        Skin.Text(D(16,9,190,42),title,22,Skin.Ink,TextAnchor.MiddleLeft);
        var purse=D(206,13,104,34);
        Skin.Fill(purse,Skin.Ink,12);
        Skin.Icon(Skin.In(purse,3,2,30,30),"Zloto");
        Skin.Text(Skin.In(purse,34,0,64,34),b.economies[0].Gold.ToString(),19,Skin.Gold,TextAnchor.MiddleLeft);
        if(Skin.Key(D(318,8,46,44),Skin.Red,out var face)) { Close(); return; }
        Skin.Text(face,"×",30,Skin.White);
        if(tabs)
        {
            Tab(0,Page.Army,"Armia","Wrecz"); Tab(1,Page.Units,"Oddziały","Gwiazda"); Tab(2,Page.Gate,"Koszary",Mine.Barracks(1)+"-0");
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
            case Page.Weapon: WeaponPage(); break;
            case Page.Forge: ForgePage(); break;
            case Page.Own: OwnPageBody(); break;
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
    Folk Mine => Folk.Of(b,0);
    Magic Mana => b.magic[0];
    bool Has(Perk perk) => Mana.Has(perk);
    string OwnCastle => b.hp[0]>0 ? Mine.Castle(CastleRank(b,0))+"-0" : Mine.CastleRuin;
    string OwnBarracks(int lane) => b.gateHp[b.Slot(0,lane)]>0 ? Mine.Barracks(b.economies[0].Level(lane)-1)+"-0" : Mine.BarracksRuin;

    // Rasa z długą listą tanich ulepszeń dostaje kafelki w dwóch kolumnach zamiast szerokich wierszy.
    const int RowsFit=6;
    void Tech(int place,int count,Upgrade item,string icon,string name,string effect)
    {
        var e=b.economies[0];
        int level=item==Upgrade.Market?e.Market:e.Tech(item), max=e.Limit(item);
        if(level>=max && item!=Upgrade.Market && item!=Upgrade.Guards) effect=Mine.finished;
        if(count<=RowsFit) { if(Offer(109+60*place,58,icon,name,effect,level,max,e.Cost(item))) b.Buy(0,item); return; }
        int rows=(count+1)/2;
        float step=362f/rows;
        if(Tile(D(10+177*(place%2),108+step*(place/2),175,step-3),icon,name,effect,level,max,e.Cost(item))) b.Buy(0,item);
    }
    // Kafelek zakupu: to samo co wiersz, tylko węższe.
    bool Tile(Rect r,string icon,string name,string effect,int level,int max,int cost)
    {
        int missing=cost-b.economies[0].Gold;
        bool open=cost>0 && missing<=0, hit=Skin.Tap(r,out bool down);
        float h=r.height/Skin.U;
        Skin.Card(r,down?Skin.Shade:open?new Color32(255,250,234,255):Skin.Sand);
        Skin.Icon(Skin.In(r,3,3,34,34),icon);
        Skin.Text(Skin.In(r,40,2,132,20),name,14.5f,Skin.Ink,TextAnchor.MiddleLeft);
        Skin.Text(Skin.In(r,40,20,132,h-41),effect,11,Soft,TextAnchor.UpperLeft,true);
        for(int i=0;i<max;i++)
        {
            var p=Skin.In(r,7+i*14,h-14,12,7);
            Skin.Fill(p,Skin.Ink,3); Skin.Fill(Skin.Grow(p,-1.2f),i<level?Skin.Green:new Color32(170,142,108,255),2);
        }
        if(cost==0) Skin.Text(Skin.In(r,100,h-22,70,20),"Gotowe",12.5f,new Color32(58,132,44,255),TextAnchor.MiddleRight);
        else
        {
            var tag=Skin.In(r,106,h-23,64,20);
            Skin.Fill(tag,Skin.Ink,8); Skin.Fill(Skin.Grow(tag,-1.5f),open?Skin.Gold:Skin.Grey,7);
            Price(tag,cost,13,open);
        }
        if(hit && cost>0 && !open) Say($"Brakuje {missing} złota",Skin.Gold);
        return hit && open;
    }
    void ArmyPage()
    {
        var e=b.economies[0];
        var techs=e.tree.techs;
        int count=0, place=1;
        foreach(var t in techs) if(OnArmyPage(t.item)) count++;
        count++;
        Tech(0,count,Upgrade.Market,"Targ","Targ",e.Market<e.Limit(Upgrade.Market)?$"Dochód {e.Income} → {e.Income+Economy.IncomeAt(e.Market+1)-Economy.IncomeAt(e.Market)} złota/s":$"Dochód {e.Income} złota/s");
        foreach(var t in techs)
        {
            if(!OnArmyPage(t.item)) continue;
            var words=Mine.Tech(t.item,Mana);
            Tech(place++,count,t.item,words.icon,words.name,words.effect);
        }
    }
    // Posiłki kupuje się tylko w obronie, u każdej rasy.
    static bool OnArmyPage(Upgrade item) => item!=Upgrade.Guards;

    bool Fungal => b.races[0]==Race.Fungi;
    bool Stony => b.races[0]==Race.Stones;
    static string Kind(Battle b,int kind) => Folk.Of(b,0).Name(b.magic[0],kind);
    static string Face(Battle b,int kind) => Folk.Of(b,0).Face(b.magic[0],kind)+"-0";
    void UnitsPage()
    {
        var e=b.economies[0];
        Skin.Text(D(16,106,340,20),e.tree.bothSkills?"Każdy oddział może poznać obie umiejętności.":"Każdy oddział uczy się jednej z dwóch umiejętności.",12.5f,Soft,TextAnchor.MiddleLeft);
        for(int k=0;k<=Battle.Griffin;k++)
        {
            var r=D(10,129+k*68,DW-20,64);
            int skill=e.Skill(k);
            bool done=!e.CanTrain(k,1) && !e.CanTrain(k,2), open=!done && e.Gold>=e.SkillPrice;
            if(Skin.Tap(r,out bool down)) unit=k;
            Skin.Card(r,down?Skin.Shade:open?new Color32(255,250,234,255):Skin.Sand);
            Skin.Icon(Skin.In(r,4,2,60,60),Face(b,k));
            Skin.Text(Skin.In(r,70,8,160,24),Kind(b,k),17,Skin.Ink,TextAnchor.MiddleLeft);
            Skin.Text(Skin.In(r,70,33,164,20),skill>0 && skill<3?Mine.skills[2*k+skill-1,0]:$"{Mine.skills[2*k,0]} {(e.tree.bothSkills?"i":"albo")} {Mine.skills[2*k+1,0].ToLower()}",12.5f,skill>0?new Color32(58,132,44,255):Soft,TextAnchor.MiddleLeft);
            if(done) Skin.Icon(Skin.In(r,284,12,40,40),"Gwiazda");
            else Price(Skin.In(r,236,11,108,42),e.SkillPrice,18,open);
        }
    }
    void SkillPage()
    {
        var e=b.economies[0];
        int skill=e.Skill(unit);
        if(Skin.Button(D(12,112,92,44),"Wróć",Skin.Sand)) { unit=-1; return; }
        Skin.Icon(D(120,104,84,84),Face(b,unit));
        Skin.Text(D(206,112,154,40),Kind(b,unit),18,Skin.Ink,TextAnchor.MiddleLeft,true);
        Skin.Text(D(206,150,154,34),e.tree.bothSkills?"Możesz poznać obie":skill>0?"Wyuczone na stałe":"Wybór jest na stałe",13,Soft,TextAnchor.MiddleLeft);
        for(int i=0;i<2;i++)
        {
            bool mine=(skill&i+1)!=0;
            if(Offer(196+i*88,82,"Gwiazda",Mine.skills[2*unit+i,0],Mine.skills[2*unit+i,1],0,0,e.SkillPrice,null,mine?"Działa od następnej fali":!e.CanTrain(unit,i+1)?"Niewybrane":null))
            { b.Train(0,unit,i+1); return; }
        }
    }

    // Zakładki linii dzielą między siebie całą szerokość szuflady.
    Rect LaneTab(int l,float y) { float w=(351-3*(b.Lanes-1f))/b.Lanes; return D(10+b.OnScreen(0,l)*(w+3),y,w,44); }
    void LaneTabs(float y)
    {
        if(!b.Open) return;
        for(int l=0;l<b.Lanes;l++)
        {
            var r=LaneTab(l,y);
            if(Skin.Button(r,LaneName(l),b.lane==l?Skin.Blue:Skin.Sand,16)) { b.lane=l; game.Front(l); }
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
        float y=b.Open?160:112;
        int level=e.Level(b.lane), slot=b.Active;
        bool stands=b.gateHp[slot]>0;
        Skin.Icon(D(12,y,112,112),OwnBarracks(b.lane));
        Skin.Text(D(132,y+8,226,30),stands?"Koszary "+Levels[level-1]:"Koszary zburzone",21,Skin.Ink,TextAnchor.MiddleLeft);
        Skin.Bar(D(132,y+42,226,16),b.gateHp[slot]/(float)b.BarracksMax(0),Skin.Blue);
        Skin.Bold(D(132,y+41,226,16),$"{b.gateHp[slot]} / {b.BarracksMax(0)}",12,Skin.White);
        Skin.Text(D(132,y+62,226,40),stands?$"Fala {b.Wave+1} wyrusza za {Mathf.CeilToInt(b.UntilWave)} s":b.RegrowLeft(slot) is int left && left>=0?$"Odrosną za {left} s, jeśli wróg odejdzie od ruin":b.Trains(slot)?$"Bez koszar fale wychodzą co {b.Period(b.Active):0} s":"Bez zamku i koszar tą drogą nie wychodzą już fale",13.5f,Soft,TextAnchor.MiddleLeft,true);
        Skin.Text(D(14,y+112,340,20),b.WaveTimes(0)>1?"Dwie fale naraz, ale dwa razy rzadziej":"Skład każdej fali",13.5f,Soft,TextAnchor.MiddleLeft);
        float x=10;
        int twice=b.WaveTimes(0);
        Troop(x,y+133,0,twice*b.Footmen(0)); x+=66;
        Troop(x,y+133,1,2*twice); x+=66;
        if(level>1 || b.RidesEarly(0,b.lane)) { Troop(x,y+133,2,twice); x+=66; }
        if(level>2) { Troop(x,y+133,3,twice); x+=66; }
        if(level>3) Troop(x,y+133,4,twice);
        string gain=level<4?Mine.Join(Mana,level):"Najwyższy poziom";
        if(Offer(y+206,66,Mine.Barracks(Mathf.Min(level,3))+"-0",level<4?"Koszary "+Levels[level]:"Koszary IV",gain,0,0,e.Cost(Upgrade.Barracks,b.lane),"Ukończone",stands?null:"Zburzone")) b.Buy(0,Upgrade.Barracks,b.lane);
    }

    void DefencePage()
    {
        LaneTabs(110);
        // Zaklęcie jest darmowe i stoi pierwsze, bo alarm o ataku otwiera właśnie tę stronę.
        float y=b.Open?158:112, h=b.Open?61:70;
        int calm=b.WardWait(0), foes=b.WardTargets(0);
        if(Free(y,h-3,Mine.SpellIcon,Mine.spell,calm>0?$"{b.WardPower(0)} obrażeń, omija pancerz":$"{b.WardPower(0)} obrażeń  ·  cele: {foes}",b.hp[0]<=0?"Bez zamku":calm>0?$"Za {calm} s":b.CanWard(0)?"Rzuć":"Brak celu",calm==0 && b.CanWard(0))) CastWard();
        y+=h;
        Help(y,h-4,Aid.Castle,OwnCastle,"Napraw zamek",$"HP {b.hp[0]} / {b.CastleMax(0)}  ·  +{b.RepairPower}");
        Help(y+h,h-4,Aid.Barracks,OwnBarracks(b.lane),"Napraw koszary",$"HP {b.gateHp[b.Active]} / {b.BarracksMax(0)}  ·  +{b.RepairPower}");
        if(b.hives[0]!=null)
        {
            // Rój nie ma posiłków, za to kupuje potwory.
            if(Free(y+2*h,h-4,Face(b,0),"Kup potwory","Zamiast posiłków. Ruszą od razu wybraną drogą.","Otwórz",true)) Open(Page.Own);
            return;
        }
        string boost=b.CampBonus(0)>0?$"{b.GuardCount(0)} żołnierzy  ·  +{10*b.CampBonus(0)}% siły":$"{b.GuardCount(0)} żołnierzy "+(b.hp[0]>0?"pod zamkiem":"w bazie");
        Help(y+2*h,h-4,Aid.Guards,"Posilki","Wezwij posiłki",boost);
        var e=b.economies[0];
        int level=e.Tech(Upgrade.Guards), max=e.Limit(Upgrade.Guards);
        if(Offer(y+3*h,h-4,"Posilki","Większe posiłki",level<max?Mine.reinforcements[level]:"Najwyższy poziom",level,max,e.Cost(Upgrade.Guards))) b.Buy(0,Upgrade.Guards);
    }
    // Wiersz bez ceny: gotowy świeci na zielono.
    bool Free(float y,float h,string icon,string name,string effect,string label,bool ready)
    {
        var r=D(10,y,DW-20,h);
        bool hit=Skin.Tap(r,out bool down);
        Skin.Card(r,down?Skin.Shade:ready?new Color32(255,250,234,255):Skin.Sand);
        float s=Mathf.Min(h-4,48);
        Skin.Icon(Skin.In(r,5,(h-s)/2,s,s),icon,ready?1:.6f);
        Skin.Text(Skin.In(r,58,3,172,h*.42f),name,16.5f,Skin.Ink,TextAnchor.MiddleLeft);
        Skin.Text(Skin.In(r,58,h*.40f,172,h*.52f),effect,12.5f,Soft,TextAnchor.MiddleLeft,true);
        var tag=Skin.In(r,236,(h-42)/2,108,42);
        if(ready) { Skin.Fill(tag,Skin.Ink,11); Skin.Fill(Skin.Grow(tag,-1.8f),Skin.Green,9); Skin.Bold(tag,label,18,Skin.White); }
        else Skin.Text(tag,label,15,Soft);
        return hit;
    }
    // Superbroń: jeden strzał, jeden wybrany zamek. Każdy rywal to osobny, duży wiersz.
    void WeaponPage()
    {
        int wait=b.WeaponWait(0), gold=b.economies[0].Gold, power=b.WeaponPower;
        Skin.Card(D(12,58,96,96),Skin.Sand,14);
        Skin.Icon(D(16,62,88,88),Mine.WeaponIcon);
        Skin.Text(D(118,56,242,44),(b.Making(0)?"Bóg wstaje po "+Battle.WeaponFlight+" s i walczy "+Battle.GodTime+" s. Wszyscy widzą cel. ":"Leci "+Battle.WeaponFlight+" s i wszyscy widzą, w kogo celuje. ")+Mine.weaponTip,13,Soft,TextAnchor.MiddleLeft,true);
        Skin.Text(D(118,104,242,20),b.Making(0)?$"Zamek −{power}% w {Battle.GodBlows} ciosach  ·  koszary −{Battle.WeaponBarracks}%":$"Zamek −{power}%  ·  koszary −{(b.races[0]==Race.Humans?Battle.HumanBarracks:Battle.WeaponBarracks)}%",15,Skin.Ink,TextAnchor.MiddleLeft);
        Skin.Text(D(118,124,242,20),b.Making(0)?power<Battle.WeaponLimit?"Depcze i pali  ·  co minutę silniejszy":"Depcze i pali wojsko po drodze":power<Battle.WeaponLimit?$"Wojsko −{Battle.WeaponDamage} HP  ·  co minutę mocniejsza":$"Wojsko −{Battle.WeaponDamage} HP",13,Soft,TextAnchor.MiddleLeft);
        int early=b.WeaponFrom-(int)b.elapsed;
        Skin.Text(D(16,160,340,24),early>0?$"Gotowa od {Clock(b.WeaponFrom)}, jeszcze {Clock(early)}":wait>0?$"Następny strzał za {wait} s":"Wybierz zamek, w który uderzy",15.5f,Skin.Ink,TextAnchor.MiddleLeft);
        float y=190;
        for(int t=1;t<b.Sides;t++,y+=90)
        {
            var r=D(10,y,DW-20,84);
            int shield=b.TargetWait(t); bool live=b.Alive(t), keep=b.hp[t]>0, ready=b.CanFire(0,t), open=ready && gold>=Battle.WeaponCost;
            bool hit=Skin.Tap(r,out bool down);
            Skin.Card(r,down?Skin.Shade:Color.Lerp(Skin.Side(t),Skin.Paper,open?.6f:.8f));
            int health=b.KnownCastle(0,t); bool seen=!b.Blind || !keep || b.SeesCastle(0,t);
            Skin.Icon(Skin.In(r,6,8,68,68),Seat(b,t));
            Skin.Text(Skin.In(r,82,8,150,24),Teams[t],18,Skin.Ink,TextAnchor.MiddleLeft);
            if(!live) { Skin.Text(Skin.In(r,82,34,150,24),"Zamek zburzony",14,Soft,TextAnchor.MiddleLeft); continue; }
            int max=b.CastleMax(t), after=Mathf.Max(0,health-max*power/100);
            // Biały kawałek paska to życie, które zabierze trafienie.
            var bar=Skin.In(r,82,36,146,15);
            Skin.Bar(bar,Health(b,t),Skin.White);
            if(keep && after>0) { var rest=Skin.Grow(bar,-1.5f); rest.width=Mathf.Max(rest.height,rest.width*after/max); Skin.Fill(rest,Skin.Side(t),20); }
            if(!keep) Skin.Text(Skin.In(r,82,54,150,22),b.Fatal(t)?"Ten strzał ich dobije!":"Zostały koszary: "+b.Standing(t),14,b.Fatal(t)?new Color32(190,50,36,255):Soft,TextAnchor.MiddleLeft);
            else Skin.Text(Skin.In(r,82,54,150,22),!seen?$"Ostatnio widziane HP: {health}":after>0?$"HP {health} → {after}":b.Making(0)?"Bóg może go zburzyć!":"Ten strzał go zburzy!",14,after>0 || !seen?Soft:new Color32(190,50,36,255),TextAnchor.MiddleLeft);
            var tag=Skin.In(r,240,18,104,48);
            Skin.Fill(tag,Skin.Ink,11); Skin.Fill(Skin.Grow(tag,-1.8f),open?Skin.Gold:Skin.Grey,9);
            if(ready) Price(tag,Battle.WeaponCost,19,open); else Skin.Text(tag,Clock(Mathf.Max(wait,shield)),19,Skin.Ink);
            if(!hit) continue;
            if(!ready) Say(wait>=shield?$"Superbroń gotowa za {Clock(wait)}":$"W ten zamek można strzelić za {shield} s",Skin.Gold);
            else if(!open) Say($"Brakuje {Battle.WeaponCost-gold} złota",Skin.Gold);
            else if(b.Fire(0,t)) { Say(b.Making(0)?$"Bóg budzi się! Cel: {Teams[t].ToLower()}":$"{Mine.weapon} leci: {Teams[t].ToLower()}!",Skin.Gold); Close(); game.Rival(t); }
        }
    }
    void Help(float y,float h,Aid aid,string icon,string name,string effect)
    {
        int wait=b.Cooldown(0,aid,b.lane);
        string blocked=aid==Aid.Barracks && b.gateHp[b.Active]==0?"Zburzone":aid==Aid.Castle && b.hp[0]<=0?"Zburzony":wait>0?$"Za {wait} s":b.CanAid(0,aid,b.lane)?null:aid==Aid.Guards?"Limit armii":"Pełne HP";
        if(Offer(y,h,icon,name,effect,0,0,b.Price(0,aid),null,blocked)) b.Support(0,aid,b.lane);
    }

    bool twin;
    void HeroPage()
    {
        bool pair=b.Second(0)!=null;
        if(!pair) twin=false;
        var h=b.heroes[twin?4:0];
        int line=h.Body?.lane??b.lane;
        if(!pair)
        {
            Skin.Card(D(12,112,140,150),Skin.Sand,14);
            Skin.Icon(D(18,114,128,128),HeroFace+"-0",h.Body==null && h.Recruited?.5f:1);
        }
        else for(int i=0;i<2;i++)
        {
            // Para bohaterów: dotknięcie twarzy wybiera, o kim mówi strona.
            var one=b.heroes[4*i];
            var r=D(12+72*i,112,68,150);
            bool on=twin==(i==1);
            if(Skin.Tap(r,out _)) twin=i==1;
            Skin.Card(r,on?Skin.Gold:Skin.Sand,14);
            Skin.Icon(Skin.In(r,2,8,64,64),(i==0?HeroFace:Mine.secondFace)+"-0",one.Body==null && one.Recruited?.5f:1);
            Skin.Text(Skin.In(r,2,76,64,22),i==0?HeroName:Mine.second,15,Skin.Ink);
            int back=b.ReturnIn(0,i==1);
            Skin.Text(Skin.In(r,2,100,64,40),one.Body!=null?"walczy":back>0?$"za {back} s":one.Price+" złota",12.5f,one.Body!=null?new Color32(58,132,44,255):Soft,TextAnchor.UpperCenter,true);
        }
        Skin.Text(D(162,112,198,30),twin?Mine.second:HeroName,22,Skin.Ink,TextAnchor.MiddleLeft);
        Skin.Text(D(162,140,198,22),$"Poziom {h.Level}",16,new Color32(176,104,20,255),TextAnchor.MiddleLeft);
        Skin.Bar(D(162,166,196,14),h.Required==0?1:h.Xp/(float)h.Required,Skin.Gold);
        Skin.Bold(D(162,165,196,14),h.Required==0?"Poziom maksymalny":$"{h.Xp} / {h.Required}",11,Skin.White);
        Stat(162,190,"Leczenie",h.Body!=null?$"{h.Body.hp} / {h.Stats.maxHp}":h.Stats.maxHp.ToString());
        Stat(162,214,Stony?"Magia":h.Stats.projectileSpeed==0?"Wrecz":"Dystans",(h.Body!=null?h.Body.Damage:h.Stats.damage).ToString());
        Stat(162,238,"Pancerz",(h.Body!=null?h.Body.Armor:h.Stats.armor).ToString());
        Skin.Text(D(16,268,340,40),b.champion.tip!=null?b.champion.tip:Has(Perk.Banner)?$"Sztandar daje +{b.BannerPower(0)} ataku wojsku wokół bohatera i rośnie z poziomem.":
            Stony?$"Warstwy ponad limit dla sąsiadów: {b.HeartLayers(0)}, w promieniu {b.HeartReach(0):0}. Fala rani wszystkich obok.":Has(Perk.Court)?"W kręgu króla zarodniki rosną 2× szybciej, wyrasta o 1 grzybka więcej i każdy jest silniejszy.":Has(Perk.Twins)?$"Więź: premie „blisko” i „daleko” działają cały czas, z {Battle.TwinShare}% siły.":Has(Perk.Ringer)?$"Co {Battle.WideRingerPeriod} s podnosi kości w promieniu {Battle.WideRinger} i co {Battle.RiseAgain} s może wstać z martwych.":twin?Mine.secondTip:Mine.heroTip,13,Soft,TextAnchor.MiddleLeft,true);
        var big=D(12,b.Open?364:318,DW-24,62);
        if(h.Body!=null)
        {
            if(h.Body.rooted) Skin.Text(D(16,318,340,40),"Ten bohater nie rusza się z bazy, więc nie zmienia drogi.",15,Skin.Ink,TextAnchor.MiddleCenter,true);
            else if(b.Open) OrderTabs(314,h.Body);
            if(Skin.Button(big,"Pokaż bohatera",Skin.Blue,20)) { game.HeroView(twin); b.selected=h.Body; page=Page.None; }
            return;
        }
        LaneTabs(314);
        line=b.lane;
        int wait=b.ReturnIn(0,twin), missing=h.Price-b.economies[0].Gold;
        string verb=h.Recruited?"Przywróć":"Przywołaj";
        if(wait>0) Skin.Button(big,$"Wraca za {wait} s",Skin.Grey,20,false);
        else if(!b.CanSummon(0,line,twin)) Skin.Button(big,"Za dużo wojska na linii",Skin.Grey,18,false);
        else if(missing>0) Skin.Button(big,$"{verb}: {h.Price} złota, brakuje {missing}",Skin.Grey,17,false);
        else if(Skin.Button(big,$"{verb} za {h.Price} złota",Skin.Green,20)) b.Summon(0,line,twin);
    }
    // Żywy bohater dostaje rozkaz: wraca pod zamek i rusza wybraną linią.
    void OrderTabs(float y,Fighter f)
    {
        for(int l=0;l<b.Lanes;l++)
            if(Skin.Button(LaneTab(l,y),LaneName(l),f.lane==l?Skin.Blue:Skin.Sand,16) && b.Order(0,l,f.twin))
                Say(f.recall?"Wraca pod zamek i zmienia linię":"Rusza: "+LaneName(l).ToLower(),Skin.Mint);
        Skin.Text(D(16,430,340,30),f.recall?$"Biegnie pod zamek, potem linia: {LaneName(f.lane).ToLower()}":"Dotknij innej linii, a bohater tam przejdzie",14,Soft);
    }
    void Stat(float x,float y,string icon,string value)
    {
        Skin.Icon(D(x,y,22,22),icon);
        Skin.Text(D(x+28,y,160,22),value,15.5f,Skin.Ink,TextAnchor.MiddleLeft);
    }

    static readonly string[] Places={ "Zachodni","Północny","Wschodni","Południowy" };
    void CampsPage()
    {
        Skin.Text(D(16,56,340,24),$"Twoje obozy: {b.Owned(0)} z 4  ·  zarobiły {b.campGold[0]} złota"+(b.land==Land.Mine?$"  ·  kopalnia {b.mineGold[0]}":""),14.5f,Soft,TextAnchor.MiddleLeft);
        for(int i=0;i<4;i++)
        {
            var c=b.camps[i];
            var r=D(10,82+i*61,DW-20,58);
            if(Skin.Tap(r,out bool down)) game.CampAt(i);
            Skin.Card(r,down?Skin.Shade:Skin.Sand);
            // W zamieci widać tylko ostatniego znanego właściciela.
            bool seen=!b.Blind || b.SeesCamp(0,i);
            int owner=b.KnownCamp(0,i);
            Skin.Icon(Skin.In(r,8,1,56,56),"Oboz-"+(owner<0?4:owner),seen?1:.6f);
            Skin.Text(Skin.In(r,80,5,170,26),Places[b.Place(i)],18,Skin.Ink,TextAnchor.MiddleLeft);
            Skin.Text(Skin.In(r,80,30,170,22),!seen?owner<0?"Ukryty w zamieci":"Ostatnio: "+Teams[owner].ToLower():c.Contested?"Trwa walka":c.Challenger>=0?"Przejmują: "+Teams[c.Challenger].ToLower():c.Owner<0?"Wolny":Teams[c.Owner],14,Soft,TextAnchor.MiddleLeft);
            if(!seen) continue;
            if(c.Challenger>=0) Skin.Bar(Skin.In(r,250,22,90,14),c.Progress/(float)Camp.CaptureTicks,Skin.Side(c.Challenger));
            else if(c.Owner>=0) Skin.Text(Skin.In(r,244,0,100,58),$"+{b.CampPay(c.Owner)}/s",18,new Color32(176,104,20,255));
        }
        // Na Rozdrożu nikt nie śpi w środku, więc opis podchodzi wyżej.
        if(b.Haunted)
        {
            var lair=D(10,326,DW-20,58);
            if(Skin.Tap(lair,out bool held)) game.Jump(Vector2.zero);
            Skin.Card(lair,held?Skin.Shade:b.beast!=null?Skin.Gold:Skin.Sand);
            Skin.Icon(Skin.In(lair,8,1,56,56),"Prastary-4",b.beast!=null?1:.6f);
            Skin.Text(Skin.In(lair,80,5,260,26),"Prastary",18,Skin.Ink,TextAnchor.MiddleLeft);
            Skin.Text(Skin.In(lair,80,30,264,22),b.beast!=null?$"Czeka w środku! Nagroda {b.PrizeValue} złota albo potwór":b.PrizeTeam>=0?Teams[b.PrizeTeam]+" wybierają nagrodę":$"Zbudzi się w środku za {Clock(b.BeastWait)}",14,Soft,TextAnchor.MiddleLeft);
            if(b.beast!=null && b.Sees(0,b.beast.x,b.beast.z,1)) Skin.Bar(Skin.In(lair,170,11,170,13),b.beast.hp/(float)b.beast.stats.maxHp,Skin.Red);
        }
        string bonus=Has(Perk.Menhirs)?"Kolejne obozy dają armii po warstwie: życie, atak, pancerz, tempo.":b.CampZeal>0?$"Każdy obóz daje całej armii +{b.CampZeal}% ataku.":Has(Perk.Crypts)?$"Stare Krypty: z każdego obozu wychodzą {Battle.CryptSkeletons} kościotrupy przy każdym biciu dzwonu.":Has(Perk.Rings)?$"Czarcie Kręgi: obóz co {Battle.RingPeriod} s wypuszcza {Battle.RingSprouts} grzybki.":Has(Perk.Camps)?
            (b.CampBonus(0)==0?"Zdobądź obóz, żeby wzmocnić posiłki.":$"Posiłki: +{10*b.CampBonus(0)}% siły, co {b.GuardPeriod(0).ToString("0.0").Replace('.',',')} s."):$"Od {(b.ZealFrom+59)/60}. minuty każdy obóz wzmacnia atak armii.";
        Skin.Text(D(18,b.Haunted?388:330,336,70),"Obóz przejmuje "+(b.races[0]==Race.Swarm?"taranik, rozpruwacz":b.races[0]==Race.Net?"tłocznik, Kolos":b.races[0]==Race.Hunters?"kat":b.races[0]==Race.Bodiless?"bezkształtny, bestia":b.races[0]==Race.Paladins?"Brat Młotnik":b.races[0]==Race.Moon?"Rycerz Półksiężyca":b.races[0]==Race.Makers?"kroczący kocioł, prototyp":b.races[0]==Race.Undead?"plugawiec, kościany olbrzym":b.races[0]==Race.Demons?"rogacz, demon z portalu":Stony?(Has(Perk.Dolmens)?"dolmen":"głaz"):!Fungal?"ciężka piechota":Has(Perk.Stumps)?"pniak":"huba")+" "+(b.Bodiless(0)?"":"albo bohater ")+"po 2 s w kręgu.\n"+bonus,13.5f,Soft,TextAnchor.UpperLeft,true);
    }

    void RivalPage()
    {
        var c=b.commanders[rival];
        var e=b.economies[rival];
        var m=b.magic[rival];
        Skin.Card(D(12,60,120,120),Color.Lerp(Skin.Side(rival),Skin.Paper,.55f),14);
        bool live=b.hp[rival]>0, plays=b.Alive(rival), seen=!b.Blind || !live || b.SeesCastle(0,rival);
        int health=b.KnownCastle(0,rival);
        Skin.Icon(D(16,62,112,112),live?Folk.Of(b,rival).Castle(b.KnownRank(0,rival))+"-"+rival:Folk.Of(b,rival).CastleRuin);
        Skin.Text(D(142,62,216,26),live?seen?$"Zamek {Mathf.Max(0,health)} HP":$"Ostatnio {health} HP, {Clock(b.UnseenFor(0,rival))} temu":plays?"Zostały koszary: "+b.Standing(rival):"Zamek zburzony",18,Skin.Ink,TextAnchor.MiddleLeft);
        Skin.Bar(D(142,92,212,14),Health(b,rival),seen?Skin.Side(rival):Skin.Grey);
        Skin.Text(D(142,112,216,22),Folk.Of(b,rival).name+", plan: "+Openings[(int)c.style].ToLower(),15,Skin.Ink,TextAnchor.MiddleLeft);
        Skin.Text(D(142,134,216,22),(m.Second==Perk.None?"Perk: ":"Perki: ")+Folk.PerkNames(m),15,Skin.Ink,TextAnchor.MiddleLeft);
        Skin.Text(D(142,156,216,22),$"Złoto {e.Gold}, dochód {e.Income}/s"+(b.forges[rival]!=null?$", prototyp {b.forges[rival].shops[0].Count}/{Battle.PartsLimit}":""),14,Soft,TextAnchor.MiddleLeft);
        if(!plays) return;
        for(int k=0;k<4;k++)
        {
            var item=e.tree.techs[k].item;
            var r=D(10+k*88.6f,190,86,56);
            Skin.Card(r,Skin.Sand);
            Skin.Icon(Skin.In(r,6,8,40,40),Folk.Of(b,rival).Tech(item,m).icon);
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
