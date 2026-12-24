using UnityEngine;

public partial class BattleHud
{
    static readonly string[] Openings = { "Gospodarka", "Wojsko", "Technologie" };
    static readonly string[] Levels = { "I", "II", "III", "IV", "V", "VI", "VII", "VIII" };
    bool match;
    int shop = -1, unit = -1, leader = -1;
    bool units;
    float leaderTime = -100;
    Rect Dock => new Rect(bar.xMax - 474 * scale, Screen.height - Screen.safeArea.yMin - 68 * scale, 474 * scale, 56 * scale);
    static readonly string[] FrontNames = { "Lewa", "Środek", "Prawa" };
    public static Color SideColor(int t) => t==0?Blue:t==1?Red:t==2?new Color32(255,176,37,255):new Color32(53,223,137,255);
    Rect LaneBar => Box(Dock,-398,0,394,56);
    // The castle panel is taller, because it also holds two tabs.
    Rect Shop => shop==0 ? Box(Dock,0,-230,474,226) : Box(Dock, 0, -184, 474, 180);

    public void Menu(System.Action<Opening?,bool> start)
    {
        Layout();
        label ??= new GUIStyle { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
        var r = new Rect(bar.center.x - 306 * scale, Screen.height - Screen.safeArea.center.y - 193 * scale,
                         612 * scale, 386 * scale);
        Fill(r, Slate);
        Fill(Box(r,0,0,612,3),Gold);
        Text(Box(r,0,16,612,46),"LAST STAND   /   0.1.7", Gold, 28);
        if (Button(Box(r,18,70,576,58),"Last Stand   ·   4 strony, 3 linie", Gold)) start(null,true);
        Text(Box(r,0,144,612,32),"Pojedynek   ·   wybierz otwarcie rywala", Color.white, 19);
        for (int i = 0; i < 3; i++)
            if (Button(Box(r,18+i*194,182,188,58), Openings[i], Blue)) start((Opening)i,false);
        Text(Box(r,0,250,612,34),"Grasz niebieskimi. Wydaj 150 złota i wznów bitwę.", Color.white, 17);
        Fill(Box(r,18,295,576,1),Key);
        if (Button(Box(r,18,311,576,56),"Swobodne testy",Key)) start(null,false);
    }

    void Wallet(Battle b, bool ended, System.Action focusBase)
    {
        var e = b.economies[0];
        Fill(Box(bar,10,66,852,1),Key);
        int help=b.Relief(0), income=e.Income+b.CampPay(0)*b.Owned(0)+help;
        Text(Box(bar,8,66,222,34),help>0?$"Złoto {e.Gold}  +{income}/s  (pomoc {help})":$"Złoto {e.Gold}   +{income}/s",Gold,help>0?15:18);
        string status = ended ? b.Outcome
                              : $"Fala {b.Wave+1} za {b.UntilWave:0.0} s";
        bool loot = !ended && b.elapsed-e.LootTime < 4;
        if(loot) status = $"+{e.Loot} za {(e.Loot==Battle.CastleSalvage?"zamek":"koszary")}";
        if(b.Leader!=leader)
        {
            leader=b.Leader;
            leaderTime=b.elapsed;
        }
        bool news = !ended && !loot && leader>=0 && b.elapsed-leaderTime<6;
        if(news) status = leader==0 ? "Prowadzisz: cel rywali" : $"{Teams[leader]}: {Battle.Bounty}× złota";
        bool zeal = !ended && !loot && !news && b.CampZeal>0 && b.elapsed-Battle.ZealStart<8;
        if(zeal) status = "Obozy wzmacniają atak";
        bool levy = !ended && b.elapsed-b.LevyTime<5;
        if(levy) status = "Pospolite ruszenie!";
        Text(Box(bar,230,66,216,34),status,loot||news||zeal||levy?Gold:Color.white,18);
        if (!ended && b.Threat(0))
        {
            if (Button(Box(bar,446,66,180,34),b.four?"!  "+FrontNames[b.Danger(0)]:"!   Do obrony",Red))
            {
                b.selected = null;
                if(b.four) b.lane=b.Danger(0);
                observer=0;
                shop = 2;
                campList=false;
                focusBase();
            }
        }
        else if(b.four)
        {
            if(Button(Box(bar,446,66,180,34),ended?"Wyniki":$"Obozy {b.Owned(0)}/4",campList?Gold:Key))
            {
                b.selected=null;
                if(ended) { observer=0; campList=false; results=!results; }
                else if(campList) campList=false;
                else OpenCamps();
            }
        }
        else Text(Box(bar,446,66,180,34),$"Straty {b.playerLosses} / {b.kills[0]}",Blue,17);
        string detail=b.four ? FrontNames[b.lane]+" · "+b.gateHp[b.Active]+" HP" : Openings[(int)b.opponent.Value];
        Text(Box(bar,626,66,166,34),detail,b.four?Blue:Red,16);
        if(Button(Box(bar,793,66,69,34),"AI",observer>0?Gold:Key))
        {
            b.selected=null;
            campList=results=false;
            observer=observer>0?0:1;
        }
    }

    void DrawReport(Battle b)
    {
        var r=Report;
        Fill(r,Slate);
        if(b.four)
        {
            for(int t=1;t<=3;t++)
                if(Button(Box(r,6+(t-1)*106,6,102,43),t==1?"Czerwoni":t==2?"Złoci":"Zieloni",
                    t==observer?SideColor(t):Key)) observer=t;
        }
        else Text(Box(r,6,6,312,43),"Przeciwnik",Red);
        if(Button(Box(r,324,6,46,43),"×",Key)) { observer=0; return; }
        var c=b.commanders[observer];
        var e=b.economies[observer];
        Text(Box(r,4,52,368,32),$"{Openings[(int)c.style]}  ·  {e.Gold} złota  +{e.Income}/s",SideColor(observer),17);
        if(b.hp[observer]<=0)
        {
            Text(Box(r,4,116,368,36),"Baza zniszczona",Red);
            return;
        }
        bool saved=c.LastTime==(int)b.elapsed && c.Goal==c.Last;
        string goal=saved ? "Kupiono" : c.Cost==0 ? "Cel" : "Plan";
        Text(Box(r,4,87,368,34),goal+"  ·  "+c.Goal,Gold,18);
        Text(Box(r,4,121,368,30),c.Reason,Color.white,17);
        Text(Box(r,4,151,368,30),$"Koszt {c.Cost}  ·  Rezerwa {c.Reserve}",Color.white,16);
        Fill(Box(r,12,187,352,1),Key);
        Text(Box(r,4,191,368,29),"Ostatni zakup  ·  "+c.LastTime+" s",Gold,16);
        Text(Box(r,4,218,368,34),c.Last,Color.white,18);
        var m=b.magic[observer];
        string last=m.Casts==0?"—":(m.LastSpell==Spell.Rally?"Okrzyk":"Leczenie")+" "+m.LastTime+" s";
        Text(Box(r,4,252,368,28),$"{Perks[(int)m.Choice]}  ·  Mana {m.Mana}  ·  {last}",Blue,16);
    }

    public void SelectShop(int index) => shop = index;

    void DrawShop(Battle b,System.Action<int> visit)
    {
        var e = b.economies[0];
        if(b.four)
        {
            var strip=LaneBar;
            Fill(strip,Slate);
            for(int i=0;i<3;i++)
            {
                string name=FrontNames[i];
                if(b.gateHp[b.Slot(0,i)]==0) name+=" ×";
                if(Button(Box(strip,4+98*i,4,94,48),name,i==b.lane?Blue:Key))
                {
                    b.lane=i;
                    b.selected=null;
                    if(shop<2) shop=1;
                }
            }
            if(Button(Box(strip,298,4,92,48),"Centrum",Key))
            {
                visit(4);
                shop=-1;
                b.selected=null;
            }
        }
        var dock = Dock;
        Fill(dock,Slate);
        if (Button(Box(dock,4,4,79,48),"Zamek",shop==0?Gold:Key))
            shop = shop==0 ? -1 : 0;
        if (Button(Box(dock,87,4,106,48),b.gateHp[b.Active]==0?"Ruiny":"Koszary "+Levels[e.Level(b.lane)-1],shop==1?Gold:Key))
            shop = shop==1 ? -1 : 1;
        if (Button(Box(dock,197,4,84,48),"Obrona",shop==2?Gold:Key))
            shop = shop==2 ? -1 : 2;
        if(Button(Box(dock,285,4,86,48),"Bohater",shop==3?Gold:Key))
            shop=shop==3?-1:3;
        if(Button(Box(dock,375,4,95,48),"Mana "+b.magic[0].Mana,shop==4?Gold:Blue))
            shop=shop==4?-1:4;
        if (shop < 0) return;
        var r = Shop;
        Fill(r,Slate);
        if(shop==4) MagicPanel(b);
        else if(shop==3) HeroPanel(b,visit);
        else if (shop == 2)
        {
            Help(b,Aid.Castle,$"Zamek {b.hp[0]}/{b.CastleMax(0)}");
            Help(b,Aid.Barracks,$"Koszary {b.gateHp[b.Active]}/{b.BarracksMax(0)}");
            Help(b,Aid.Guards,b.magic[0].Choice==Perk.Camps?$"{b.GuardCount(0)} żołnierzy\n"+GuardBoost(b):Guard(b));
        }
        else if (shop == 0)
        {
            if(Button(Box(r,4,4,231,38),"Armia",units?Key:Blue)) { units=false; unit=-1; }
            if(Button(Box(r,239,4,231,38),"Jednostki",units?Blue:Key)) { units=true; unit=-1; }
            if(units) { UnitPanel(b); return; }
            Tile(b,0,Upgrade.Market,"Targ",e.Market,Economy.MaxMarket,
                e.Market<Economy.MaxMarket?$"{e.Income} → {Economy.IncomeAt(e.Market+1)}/s":"");
            Tile(b,1,Upgrade.Melee,"Wręcz",e.Tech(Upgrade.Melee),e.Limit(Upgrade.Melee),"+2 ataku");
            Tile(b,2,Upgrade.Ranged,"Dystans",e.Tech(Upgrade.Ranged),e.Limit(Upgrade.Ranged),Crossbows(b)?"+3, wieża +4":"+2, wieża +4");
            Tile(b,3,Upgrade.Magic,"Magia",e.Tech(Upgrade.Magic),e.Limit(Upgrade.Magic),b.magic[0].Choice==Perk.Priests?"+4 kapłani":"+5 magowie");
            Tile(b,4,Upgrade.Armor,"Pancerz",e.Armor,Economy.MaxTech,"+1 armia");
            Tile(b,5,Upgrade.Walls,"Mury",e.Walls,Economy.MaxTech,"+10% HP, −8% obr.");
        }
        else
        {
            Text(Box(r,0,4,474,36),$"Fala {b.Wave+1}   ·   Koszary {Levels[e.Level(b.lane)-1]}",Blue);
            Text(Box(r,0,41,474,34),Footmen(b)+(Crossbows(b)?"   ·   2 kuszników":"   ·   2 łuczników"),Color.white,18);
            Text(Box(r,0,74,474,34),b.RidesEarly(0,b.lane)?$"1 rycerz do fali {Battle.KnightWaves}":Support(b,e.Level(b.lane)),Color.white,18);
            if (b.gateHp[b.Active]==0)
                Text(Box(r,0,114,474,52),"Koszary utracone  ·  fale co 17 s",Red,18);
            else Offer(b,2,Upgrade.Barracks,Next(b,e.Level(b.lane)));
        }
    }

    static string Footmen(Battle b) => b.Footmen(0)+(b.magic[0].Choice==Perk.Halberds ? " włóczników" : " piechurów");
    static string Guard(Battle b)
    {
        int level=b.economies[0].Tech(Upgrade.Guards);
        return $"{b.GuardCount(0)} żołnierzy"+(level==0?"":$"\nposiłki {Levels[level-1]}");
    }
    static bool Crossbows(Battle b) => b.magic[0].Choice==Perk.Crossbows;
    static string Heavy(Battle b) => b.magic[0].Choice==Perk.Order ? "1 rycerz" : "1 ciężki piechur";
    static string Caster(Battle b) => b.magic[0].Choice==Perk.Priests ? "1 kapłan" : "1 mag";
    static string Support(Battle b,int level) => level==1 ? "Bez wsparcia" :
        Heavy(b)+(level>2?"   ·   "+Caster(b):"")+(level>3?"   ·   1 gryf":"");
    static string Next(Battle b,int level) => level==1 ? "II   +"+Heavy(b) : level==2 ? "III   +"+Caster(b) :
        level==3 ? "IV   +1 jeździec gryfa" : "Najwyższy poziom";

    // Six upgrades share one tab, so the whole tile is the button.
    Rect Cell(int index) => Box(Shop,4+235*(index%2),46+60*(index/2),231,56);

    void Tile(Battle b,int index,Upgrade item,string name,int level,int max,string effect)
    {
        var r=Cell(index);
        int cost=b.economies[0].Cost(item), missing=cost-b.economies[0].Gold;
        bool done=level==max, open=!done && missing<=0;
        if(Button(r,"",open?Gold:Key,open)) { b.Buy(0,item); return; }
        var ink=open?Slate:Color.white;
        Text(new Rect(r.x,r.y+3*scale,r.width,26*scale),done?$"{name} {Levels[level-1]}":$"{name} {Levels[level]} · {effect}",ink,14);
        Text(new Rect(r.x,r.y+28*scale,r.width,24*scale),done?(item==Upgrade.Market || item==Upgrade.Guards?"Ukończone":"Ukończone · armia +4%"):
            open?$"Kup za {cost}":$"Koszt {cost} · brak {missing}",done?Blue:open?Slate:Gold,15);
    }

    static readonly string[,] Skills={
        {"Tarcze","−30% obrażeń od strzał i bełtów"}, {"Pobór","+1 żołnierz w każdej fali"},
        {"Kute groty","+5 obrażeń"}, {"Długi strzał","+1,5 zasięgu"},
        {"Tarany","Podwójne obrażenia budynkom"}, {"Kute zbroje","+35% HP"},
        {"Wielki wybuch","Większy promień ataku"}, {"Mróz","Trafieni idą o 40% wolniej przez 2 s"},
        {"Uderzenie z nieba","Rani wszystkich wokół celu"}, {"Twarde pióra","+40% HP"}
    };
    static readonly string[] Reinforcements={ "+1 ciężki","+1 mag","+1 gryf","+1 ciężki","+1 mag" };
    static string Kind(Battle b,int kind)
    {
        var perk=b.magic[0].Choice;
        return kind==0 ? perk==Perk.Halberds?"Włócznicy":"Piechurzy" : kind==1 ? perk==Perk.Crossbows?"Kusznicy":"Łucznicy" :
            kind==2 ? perk==Perk.Order?"Rycerze":"Ciężka piechota" : kind==3 ? perk==Perk.Priests?"Kapłani":"Magowie" : "Jeźdźcy gryfów";
    }

    // Every kind learns one of two abilities, and the choice is final.
    void UnitPanel(Battle b)
    {
        var e=b.economies[0];
        if(unit>=0) { Abilities(b); return; }
        for(int k=0;k<=Battle.Griffin;k++)
        {
            var r=Cell(k);
            int skill=e.Skill(k), missing=Economy.SkillCost-e.Gold;
            bool open=skill==0 && missing<=0;
            if(Button(r,"",open?Gold:Key)) unit=k;
            Text(new Rect(r.x,r.y+3*scale,r.width,26*scale),Kind(b,k),open?Slate:Color.white,15);
            Text(new Rect(r.x,r.y+28*scale,r.width,24*scale),skill>0?Skills[2*k+skill-1,0]:
                open?"Wybierz umiejętność":$"Umiejętność {Economy.SkillCost}",skill>0?Blue:open?Slate:Gold,15);
        }
        int level=e.Tech(Upgrade.Guards), max=e.Limit(Upgrade.Guards);
        Tile(b,5,Upgrade.Guards,"Posiłki",level,max,level<max?Reinforcements[level]:"");
    }

    void Abilities(Battle b)
    {
        var e=b.economies[0];
        int skill=e.Skill(unit), missing=Economy.SkillCost-e.Gold;
        if(Button(Box(Shop,4,46,100,40),"Wróć",Key)) { unit=-1; return; }
        Text(Box(Shop,108,46,362,40),Kind(b,unit)+(skill>0?"  ·  wyuczone":missing>0?$"  ·  brak {missing}":$"  ·  koszt {Economy.SkillCost}"),Gold,17);
        for(int i=0;i<2;i++)
        {
            bool open=skill==0 && missing<=0, mine=skill==i+1;
            var r=Box(Shop,4,90+68*i,466,64);
            if(Button(r,"",open?Gold:Key,open)) { b.Train(0,unit,i+1); return; }
            Text(new Rect(r.x,r.y+5*scale,r.width,28*scale),Skills[2*unit+i,0]+(mine?"  ·  działa od następnej fali":""),
                open?Slate:mine?Blue:Color.white,18);
            Text(new Rect(r.x,r.y+33*scale,r.width,26*scale),Skills[2*unit+i,1],open?Slate:mine?Color.white:Muted,16);
        }
    }

    void HeroPanel(Battle b,System.Action<int> visit)
    {
        var h=b.heroes[0];
        var r=Shop;
        int line=h.Body?.lane??b.lane;
        string side=b.four?"  ·  "+FrontNames[line]:"";
        Text(Box(r,4,5,466,36),$"Strażnik  ·  Poziom {h.Level}"+side,Gold,20);
        Text(Box(r,4,43,466,30),h.Required==0?"Poziom maksymalny":
            $"XP {h.Xp}/{h.Required}   ·   +1 za pobliską eliminację armii",Color.white,16);
        Text(Box(r,4,75,466,32),h.Body==null?(b.magic[0].Choice==Perk.Banner?
                $"Sztandar: +{b.BannerPower(0)} ataku wokół bohatera, rośnie z poziomem":"Priorytet magów  ·  Po śmierci zachowuje XP"):
            $"HP {h.Body.hp}/{h.Stats.maxHp}   ·   Atak {h.Body.Damage}   ·   Pancerz {h.Body.Armor}",Blue,16);
        var button=Box(r,8,117,458,54);
        if(h.Body!=null)
        {
            if(Button(button,"Pokaż bohatera",Gold))
            {
                b.selected=h.Body;
                visit(5);
                shop=-1;
            }
            return;
        }
        int wait=b.ReturnIn(0), missing=h.Price-b.economies[0].Gold;
        string verb=h.Recruited?"Powrót":"Przywołaj";
        if(wait>0) Text(button,$"Powrót za {wait} s  ·  Koszt {h.Price}",Gold);
        else if(!b.CanSummon(0,line)) Text(button,"Limit jednostek na linii",Gold);
        else if(missing>0) Text(button,$"Koszt {h.Price}  ·  brak {missing}",Gold);
        else if(Button(button,$"{verb} za {h.Price}",Gold)) b.Summon(0,line);
    }

    void Help(Battle b, Aid aid, string title)
    {
        float y = 6 + (int)aid*57;
        int cost = b.Price(0,aid), wait = b.Cooldown(0,aid,b.lane);
        int missing = cost-b.economies[0].Gold;
        Text(Box(Shop,4,y,216,52),title,Color.white,title.Contains("\n")?15:17);
        var r = Box(Shop,224,y,244,52);
        if (aid==Aid.Barracks && b.gateHp[b.Active]==0) Text(r,"Ruiny",Red,17);
        else if (wait>0) Text(r,$"Za {wait} s",Gold,17);
        else if (!b.CanAid(0,aid,b.lane)) Text(r,aid==Aid.Guards?"Limit armii":"Pełne zdrowie",Blue,17);
        else if (missing>0) Text(r,$"Koszt {cost}  ·  brak {missing}",Gold,17);
        else if (Button(r,aid==Aid.Guards?$"Posiłki za {cost}":$"+{b.RepairPower} HP za {cost}",Gold)) b.Support(0,aid,b.lane);
    }

    void Offer(Battle b, int row, Upgrade item, string title)
    {
        var e = b.economies[0];
        int cost = e.Cost(item,b.lane), missing = cost - e.Gold;
        float y = 6 + row*57;
        Text(Box(Shop,4,y,216,52),title,Color.white,18);
        if (cost == 0)
            Text(Box(Shop,224,y,244,52),"Aktywne",Blue,18);
        else if (missing > 0)
            Text(Box(Shop,224,y,244,52),$"Koszt {cost}  ·  brak {missing}",Gold,17);
        else if (Button(Box(Shop,224,y,244,52),$"Kup za {cost}",Gold))
            b.Buy(0,item,b.lane);
    }
}
