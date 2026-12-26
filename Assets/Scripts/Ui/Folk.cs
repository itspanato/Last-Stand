// Wszystko, czym rasy różnią się na ekranie: nazwy, twarze i opisy. Zasady są w Battle i Fungi.
public sealed partial class Folk
{
    public string name, motto, hero, heroFace, finished, heroTip, ability, second, secondFace, secondTip;
    // Najmocniejsza faza każdego perka.
    public string[] phases={ "początek","środek","koniec","środek","początek","koniec" };
    public string[] army, faces, join, reinforcements, perks, perkFaces, effects;
    public string[,] skills;
    // Zaklęcie zamku i superbroń. key to końcówka nazw ich ikon i modeli.
    public string key, spell, spellTip, weapon, weaponTip;
    public string SpellIcon => "Zaklecie-"+key;
    public string WeaponIcon => "Bron-"+key;
    string castle, barracks, ruin;

    static readonly string[] Levels={ "I","II","III","IV" };
    // Kolejność jak w Fighter.Model.
    public static readonly string[] Troops={ "Piechur","Lucznik","Ciezka","Mag","Gryf","Straznik","Halabardnik","Rycerz","Kusznik","Kaplan",
        "Opienka","Kurka","Huba","Muchomor","Kania","Borowik","Purchawka","Pniak-Wojak","Smardz","Sromotnik","Grzybek",
        "Okruch","Miotacz","Glaz","Runiarz","Kometa","Serce-Kregu","Magnetyt","Dolmen","Rezonator","Gasiciel",
        "Chochlik","Podpalacz","Rogacz","Czarnoksieznik","Gargulec","Azar","Nerga","Przywolywacz","Demon-Portalu","Prastary",
        "Ghul","Kosciany-Lucznik","Plugawiec","Nekromanta","Zjawa","Dzwonnik","Wieczny-Straznik","Lisz","Kosciotrup","Kosciany-Olbrzym",
        "Pomagier","Nitownik","Kociol","Kaznodzieja","Aniol","Matka-Nit","Fanatyk","Prototyp",
        // Nowsze rasy mają po dwanaście miejsc, puste zostają na później.
        "Szczekacz","Plujka","Taranik","Kwasnica","Szaranczak","Matka-Roju","Skoczek","Kolczak","Rozpruwacz",null,null,null,
        "Podlaczony","Nadajnik","Tlocznik","Miotacz-Sieci","Oko","Nadzorca","Blaszak","Automat","Kolos-Sieci",null,null,null,
        "Tropiciel","Lucznik-Kniei","Kat","Zaklinacz","Nocny-Lowca","Pan-Lowow","Cichy-Strzelec","Wilczy-Jezdziec","Straznik-Kniei",null,null,null,
        "Laknacy","Szepczacy","Bezksztaltny","Sniacy","Plaszcznik","Prastary-Z-Pustki","Marionetkarz","Bestia",null,null,null,null,
        "Giermek","Oszczepniczka","Mlotnik","Kantorka","Witrazowy-Lew","Seweryn",null,null,null,null,null,"SiostraMira",
        "Straznik-Ksiezyca","Luczniczka","Rycerz-Polksiezyca","Tkaczka","Srebrna-Sowa","Nalia",null,null,null,null,null,"Irian" };
    public static Folk Of(Race race) => race==Race.Moon ? Moon : race==Race.Paladins ? Paladins : race==Race.Bodiless ? Bodiless : race==Race.Hunters ? Hunters : race==Race.Net ? Net : race==Race.Swarm ? Swarm : race==Race.Makers ? Makers : race==Race.Undead ? Undead : race==Race.Demons ? Demons : race==Race.Stones ? Stones : race==Race.Fungi ? Fungi : Humans;
    public static Folk Of(Battle b,int team) => Of(b.races[team]);
    public static string PerkName(Perk perk) => perk==Perk.None ? "—" : Of(Races.Of(perk)).perks[(int)Races.Slot(perk)-1];

    public string Castle(int level) => castle+Levels[level];
    public string Barracks(int level) => barracks+Levels[level];
    public string CastleRuin => "Ruiny-"+castle.TrimEnd('-');
    public string BarracksRuin => "Ruiny-"+barracks.TrimEnd('-');

    // Perk zamienia jeden rodzaj wojska: 0 oznacza zwykły skład, dalej kolejne zamiany.
    int Change(Perk perk,int kind)
    {
        if(Kin.New(Races.Of(perk))) { int form=Kin.Form(Races.Of(perk),kind,p=>p==perk); return form==kind ? 0 : form-Kin.HeroForm; }
        // Perki demonów zmieniają sposób gry. Jednostkę podmienia tylko Przywoływacz.
        if(Races.Of(perk)==Race.Demons) return perk==Perk.Summoner && kind==3 ? 1 : 0;
        if(Races.Of(perk)==Race.Undead) return perk==Perk.Wardens && kind==0 ? 1 : perk==Perk.Liches && kind==3 ? 2 : 0;
        if(Races.Of(perk)==Race.Makers) return perk==Perk.Fanatics && kind==0 ? 1 : 0;
        var slot=Races.Slot(perk);
        return slot==Perk.Halberds && kind==0 ? 1 : slot==Perk.Order && kind==2 ? 2 : slot==Perk.Crossbows && kind==1 ? 3 : slot==Perk.Priests && kind==3 ? 4 : 0;
    }
    // Oba perki gracza. Żaden rodzaj wojska nie ma dwóch zamian naraz.
    int Change(Magic m,int kind) { int c=Change(m.Choice,kind); return c!=0 || m.Second==Perk.None ? c : Change(m.Second,kind); }
    public string Name(Magic m,int kind) { int c=Change(m,kind); return army[c==0?kind:4+c]; }
    public string Face(Magic m,int kind) { int c=Change(m,kind); return faces[c==0?kind:4+c]; }
    public static string PerkNames(Magic m) => PerkName(m.Choice)+(m.Second==Perk.None?"":" + "+PerkName(m.Second));
    // Ikona, nazwa i skutek ulepszenia w słowach rasy.
    public (string icon,string name,string effect) Tech(Upgrade item,Magic perk)
    {
        bool fungi=this==Fungi;
        var own=KinTech(item,perk);
        if(own.name!=null) return own;
        if(this==Demons) switch(item)
        {
            case Upgrade.Melee: return ("Wrecz","Furia","+2–4 ataku, bez magów");
            case Upgrade.Portal: return ("Portal","Portal",perk.Has(Perk.Summoner)?"Demony +20% siły":"Demony +20%, ryzyko +"+Battle.RiskStep+"%");
            case Upgrade.Magic: return ("Magia","Magia",perk.Has(Perk.Summoner)?"+4 ataku przywoływaczy":"+5 ataku magów");
            case Upgrade.Walls: return ("Mury","Spaczona ziemia","HP +10%, ziemia +"+Battle.TaintStep+" HP/s");
        }
        if(this==Undead) switch(item)
        {
            case Upgrade.Melee: return ("Wrecz","Kości","+2–4 ataku, bez nekromantów");
            case Upgrade.Raise: return ("Nekromancja","Nekromancja",$"Podniesieni +10%, {(perk.Has(Perk.Liches)?"lisze":"magowie")} +4 ataku");
            case Upgrade.Bell: return ("Dzwon","Dzwon",$"Bije co {Battle.BellStep} s częściej"+(perk.Has(Perk.Knell)?$", +{Battle.KnellStep} obrażeń":""));
        }
        if(this==Makers) switch(item)
        {
            case Upgrade.Melee: return ("Wrecz","Narzędzia","+2–3 ataku, bez kaznodziejów");
            case Upgrade.Idol: return ("Prototyp-0","Prototyp",$"+{Battle.IdolStep}% HP i siły prototypu");
            case Upgrade.Magic: return ("Magia","Plany","+4 ataku i tarczy kaznodziejów");
        }
        switch(item)
        {
            case Upgrade.Spores: return ("Zarodnik-0","Płodność","Zarodniki +10% tempa");
            case Upgrade.Sprouts: return ("Grzybek-0","Bujny wzrost","+10% HP i ataku grzybków");
            case Upgrade.Mycelium: return ("Grzybnia","Grzybnia","Zasięg i +1 HP/s na niej");
            case Upgrade.Regrowth: return ("Leczenie","Odrastanie","+1 HP/s całej armii");
            case Upgrade.Melee: return ("Wrecz","Broń biała","+2 ataku walczącym wręcz");
            case Upgrade.Ranged: return ("Dystans","Dystans",perk.Has(Perk.Crossbows)?"+3 kusznikom, +4 wieży":perk.Has(Perk.Morels)?"+3 smardzom, +4 wieży":fungi?"+2 kurkom, +4 wieży":"+2 łucznikom, +4 wieży");
            case Upgrade.Magic: return ("Magia","Magia",perk.Has(Perk.Priests)?"+4 leczenia i ataku kapłanów":fungi?"+3 ataku, +1 jadu":"+5 ataku magom");
            case Upgrade.Armor: return ("Pancerz","Pancerz","+1 pancerza całej armii");
            case Upgrade.Walls: return ("Mury","Mury",this==Stones?"+10% HP, +6 fali zamku":fungi?"+10% HP, −8% obrażeń":"+10% HP budynków, −8% obrażeń");
            case Upgrade.Guards: return ("Posilki","Większe posiłki","+1 żołnierz w posiłkach");
            // Ikona runy pokazuje, kto niesie jej aurę.
            case Upgrade.Rage: return (Face(perk,0)+"-0","Runa Gniewu","+1,5% ataku/warstwę");
            case Upgrade.Ward: return (Face(perk,2)+"-0","Runa Opoki","+0,2 pancerza/warstwę");
            case Upgrade.Haste: return (Face(perk,1)+"-0","Runa Pędu","+1% tempa/warstwę");
            case Upgrade.Life: return (Face(perk,3)+"-0","Runa Życia","+0,3 HP/s na warstwę");
            case Upgrade.Depth: return ("Kometa-0","Runa Głębi","+1 do limitu warstw aur");
            case Upgrade.Reach: return ("Serce-Kregu-0","Runa Zasięgu","+0,4 zasięgu aur");
        }
        return ("Gwiazda",item.ToString(),"");
    }
    public string Join(Magic perk,int level) => "Dołącza "+(Change(perk,level+1)==0 ? join[level-1] : this==Demons ? join[3] : join[level+2]);

    static readonly Folk Humans=new Folk {
        name="Ludzie", motto="Zwarta armia: tarcze, kusze i twarda ciężka piechota.", castle="Zamek-", barracks="Koszary-",
        hero="Strażnik", heroFace="Straznik", finished="Ukończone: cała armia +4% ataku",
        heroTip="Strzela szybko i rani też wrogów tuż obok celu. Doświadczenie zdobywa za pokonanych w pobliżu.",
        army=new[]{ "Piechurzy","Łucznicy","Ciężka piechota","Magowie","Jeźdźcy gryfów","Włócznicy","Rycerze","Kusznicy","Kapłani" },
        faces=new[]{ "Piechur","Lucznik","Ciezka","Mag","Gryf","Halabardnik","Rycerz","Kusznik","Kaplan" },
        join=new[]{ "ciężki piechur","mag","jeździec gryfa","rycerz","kapłan" },
        reinforcements=new[]{ "Dołącza ciężki","Dołącza mag","Dołącza gryf","Dołącza drugi ciężki","Dołącza drugi mag" },
        perks=new[]{ "Zakon Rycerski","Kusznicy","Kapłani","Gwardia Królewska","Wojenne Obozy","Sztandar Króla" },
        perkFaces=new[]{ "Rycerz-0","Kusznik-0","Kaplan-0","Halabardnik-0","Oboz-0","Straznik-0" },
        effects=new[]{
            "Rycerz w każdej linii od pierwszej fali. Broń biała do poziomu VIII.",
            "Bełt przebija do 3 wrogów w linii. Dystans do poziomu VIII.",
            "Kapłani zamiast magów leczą rannych. Magia do poziomu VIII.",
            "2 włóczników: +50% na ciężkich i bohaterów. Broń biała do VIII.",
            "Obóz daje 5 złota i wzmacnia posiłki o 10%. Posiłki do V.",
            "Atak wokół bohatera +1, na końcu +6. Bohater do poziomu 11." },
        key="Ludzie", spell="Deszcz strzał", spellTip="Łucznicy z murów zasypują strzałami wszystkich wrogów wokół zamku.",
        weapon="Płonący głaz", weaponTip="Trebusz kruszy koszary mocniej niż inne superbronie.",
        skills=new[,]{
            {"Tarcze","−30% obrażeń od strzał i bełtów"}, {"Pobór","+1 żołnierz w każdej fali"},
            {"Kute groty","+5 obrażeń"}, {"Długi strzał","+1,5 zasięgu"},
            {"Tarany","Podwójne obrażenia budynkom"}, {"Kute zbroje","+35% HP"},
            {"Wielki wybuch","Większy promień ataku"}, {"Mróz","Trafieni idą o 40% wolniej przez 2 s"},
            {"Uderzenie z nieba","Rani wszystkich wokół celu"}, {"Twarde pióra","+40% HP"} }
    };
    static readonly Folk Demons=new Folk {
        name="Demony", motto="Potężny atak, podwójne łupy i portal, z którego demon może zerwać się z pęt.", castle="Zamek-Demony-", barracks="Koszary-Demony-",
        hero="Azar", heroFace="Azar", finished="Ukończone: cała armia +4% ataku",
        heroTip="Blisko Nergi oboje biją i bronią się o 25% lepiej. Z daleka to on zwiększa jej atak o 40%.",
        second="Nerga", secondFace="Nerga",
        secondTip="Blisko Azara oboje biją i bronią się o 25% lepiej. Z daleka to ona leczy go co 6 s o 20% HP.",
        phases=new[]{ "środek","koniec","środek","początek","koniec","koniec" },
        army=new[]{ "Chochliki","Podpalacze","Rogacze","Czarnoksiężnicy","Gargulce","Przywoływacze" },
        faces=new[]{ "Chochlik","Podpalacz","Rogacz","Czarnoksieznik","Gargulec","Przywolywacz" },
        join=new[]{ "rogacz","czarnoksiężnik","gargulec","przywoływacz" },
        reinforcements=new[]{ "Dołącza rogacz","Dołącza mag","Dołącza gargulec","Dołącza drugi rogacz","Dołącza drugi mag" },
        perks=new[]{ "Dzikie Wrota","Żniwa Dusz","Przywoływacz","Krwawy Pakt","Pełzające Spaczenie","Bliźniacza Więź" },
        perkFaces=new[]{ "Portal","Demon-Portalu-0","Przywolywacz-0","Zamek-Demony-I-0","Koszary-Demony-IV-0","Azar-0" },
        effects=new[]{
            $"Demon co {Battle.GatesPeriod} s zamiast {Battle.PortalPeriod} i o 80% silniejszy, ale częściej zrywa pęta. Portal do poziomu VII.",
            $"Każde {Battle.SoulPrice} dusz zabitych wrogów wypuszcza dodatkowego, zawsze spętanego demona. Furia do VIII.",
            $"Zastępuje czarnoksiężnika, bije słabiej. Demony co {Battle.SummonerPeriod} s, zawsze spętane. Magia do VIII.",
            $"Wszystko tańsze o {Battle.PactDiscount}%, ale każde ulepszenie zabiera zamkowi {Battle.PactBlood}% HP.",
            "Spaczona ziemia też przy twoich koszarach i na drodze do zburzonych. Do poziomu VIII.",
            $"Premie bohaterów „blisko” i „daleko” działają naraz, z {Battle.TwinShare}% siły. Zaczynają od poziomu {Battle.TwinStart}, rosną do 11." },
        key="Demony", spell="Piekielna szczelina", spellTip="Ziemia pęka i płonie wzdłuż zagrożonej drogi. Najmocniejsze zaklęcie, ale obejmuje tylko jedną linię.",
        weapon="Czaszka zagłady", weaponTip="Wypuszcza przy zamku wroga spętanego demona.",
        skills=new[,]{
            {"Szał","Atakują o 1/3 szybciej"}, {"Rój","+1 chochlik w każdej fali"},
            {"Ogniste kule","Ogień rani także obok celu"}, {"Podpalenie","Trafiony płonie: 5 HP/s"},
            {"Taran","Podwójne obrażenia budynkom"}, {"Krwiopijca","Leczy się o 40% zadanych obrażeń"},
            {"Wielki wybuch","Większy promień ataku"}, {"Klątwa","Trafieni biją o 25% słabiej przez 3 s"},
            {"Uderzenie z nieba","Rani wszystkich wokół celu"}, {"Kamienne kolce","Oddaje 30% obrażeń z walki wręcz"} }
    };
    static readonly Folk Undead=new Folk {
        name="Nieumarli", motto="Kto padnie w walce z nimi, zostawia kości. Dzwon katedry podnosi je wszystkie naraz.", castle="Zamek-Nieumarli-", barracks="Koszary-Nieumarli-",
        hero="Dzwonnik", heroFace="Dzwonnik", finished="Ukończone: cała armia +4% ataku",
        heroTip=$"Co {Battle.RingerPeriod} s podnosi kości obok siebie. Raz po przyzwaniu wstaje po śmierci z {Battle.RiseShare}% HP.",
        phases=new[]{ "koniec","środek","początek","początek","środek","koniec" },
        army=new[]{ "Ghule","Kościani łucznicy","Plugawce","Nekromanci","Zjawy","Wieczni strażnicy","Lisze" },
        faces=new[]{ "Ghul","Kosciany-Lucznik","Plugawiec","Nekromanta","Zjawa","Wieczny-Straznik","Lisz" },
        join=new[]{ "plugawiec","nekromanta","latająca zjawa","plugawiec","lisz" },
        reinforcements=new[]{ "Dołącza plugawiec","Dołącza nekromanta","Dołącza zjawa","Dołącza drugi plugawiec","Dołącza drugi mag" },
        perks=new[]{ "Kościany Olbrzym","Dzwon Pogrzebowy","Lisze","Wieczna Straż","Stare Krypty","Dzwonnik Katedry" },
        perkFaces=new[]{ "Kosciany-Olbrzym-0","Dzwon","Lisz-0","Wieczny-Straznik-0","Koszary-Nieumarli-III-0","Dzwonnik-0" },
        effects=new[]{
            $"Gdy dzwon zastanie {Battle.ColossusBones} kości na jednej linii, wstaje z nich jeden olbrzym. Nekromancja do poziomu IX.",
            "Uderzenie dzwonu rani i ogłusza wrogów, którzy stoją przy kościach. Dzwon do poziomu VI.",
            "Lisze zamiast nekromantów podnoszą dwa ciała naraz. Nekromancja do poziomu IX.",
            "2 strażników zamiast 4 ghuli. Poległy strażnik wstaje jako strażnik, nie jako kościotrup. Kości do IX.",
            $"Obóz daje 4 złota, a przy każdym biciu dzwonu wychodzą z niego {Battle.CryptSkeletons} kościotrupy. Posiłki do V.",
            $"Dzwonnik podnosi kości szerzej i co {Battle.WideRingerPeriod} s, a z martwych wstaje co {Battle.RiseAgain} s. Bohater do poziomu 11." },
        key="Nieumarli", spell="Pochód dusz", spellTip="Dusze krążą wokół katedry i ranią wrogów. Kto padnie w pochodzie, od razu wstaje po twojej stronie.",
        weapon="Spadający dzwon", weaponTip="Obrońcy, którzy pod nim zginą, wstają jako twoi.",
        skills=new[,]{
            {"Żarłoczność","Leczą się o 40% zadanych obrażeń"}, {"Horda","+1 ghul w każdej fali"},
            {"Lodowe groty","Trafieni idą o 40% wolniej przez 2 s"}, {"Długi strzał","+1,2 zasięgu"},
            {"Łańcuchy","Trafieni idą wolniej"}, {"Zszyte ciało","+35% HP"},
            {"Wielki wybuch","Większy promień ataku"}, {"Klątwa","Trafieni biją o 25% słabiej przez 3 s"},
            {"Upiorny wir","Rani wszystkich wokół celu"}, {"Eteryczna postać","−30% obrażeń od strzał i bełtów"} }
    };
    static readonly Folk Fungi=new Folk {
        name="Lud Grzybni", motto="Z poległych po 4 s wyrastają grzybki, chyba że wróg zdepcze zarodnik.", castle="Zamek-Grzyby-", barracks="Koszary-Grzyby-",
        hero="Król Borowik", heroFace="Borowik", finished="Ukończone",
        heroTip="Uderza buławą wszystkich obok celu. Doświadczenie zdobywa za wrogów pokonanych w pobliżu.",
        army=new[]{ "Opieńki","Kurki","Huby","Muchomory","Kanie","Purchawki","Pniaki","Smardze","Sromotniki" },
        faces=new[]{ "Opienka","Kurka","Huba","Muchomor","Kania","Purchawka","Pniak-Wojak","Smardz","Sromotnik" },
        join=new[]{ "huba","muchomor","latająca kania","pniak","sromotnik" },
        reinforcements=new[]{ "Dołącza huba","Dołącza muchomor","Dołącza kania","Dołącza druga huba","Dołącza drugi muchomor" },
        perks=new[]{ "Pradawne Pniaki","Smardze","Sromotniki","Purchawki","Czarcie Kręgi","Dwór Borowika" },
        perkFaces=new[]{ "Pniak-Wojak-0","Smardz-0","Sromotnik-0","Purchawka-0","Grzybek-0","Borowik-0" },
        effects=new[]{
            "Pniak spowalnia korzeniami, a po śmierci zostawia 3 grzybki. Broń biała do VII.",
            "Ofiary smardzów odrastają jako twoje grzybki. Dystans do VII.",
            "Jad zabitego przeskakuje na sąsiadów. Magia do VII.",
            "3 purchawki zamiast 4 opieniek. Po śmierci wybuchają. Broń biała do VII.",
            "Obóz daje 4 złota i co 6 s wypuszcza 3 grzybki. Posiłki do V.",
            "Przy królu zarodniki rosną 2× szybciej i nikt ich nie zdepcze. Król do poziomu 11." },
        key="Grzyby", spell="Chmura zarodników", spellTip="Chmura spowalnia i osłabia wrogów, a z ziemi wyrasta kilka grzybków.",
        weapon="Wielki kapelusz", weaponTip="Rozsiewa przy zamku wroga twoje grzybki.",
        skills=new[,]{
            {"Bliźniaki","Z poległej wyrastają 2 grzybki"}, {"Śluz","Trafieni idą wolniej"},
            {"Chmura","Zarodniki ranią także obok celu"}, {"Trucizna","Strzał zatruwa: 4 HP/s"},
            {"Kolce","Oddaje 30% obrażeń z walki wręcz"}, {"Pijawka","Leczy się o 40% zadanych obrażeń"},
            {"Gęsta chmura","Większy promień jadu"}, {"Odrętwienie","Zatruci biją o 25% słabiej przez 3 s"},
            {"Deszcz jadu","Większy promień ataku"}, {"Cień parasola","Leczy swoich pod sobą: 5 HP/s"} }
    };
    static readonly Folk Stones=new Folk {
        name="Kamienny Krąg", motto="Każdy niesie runę, a aury układają się w warstwy. Trzymaj armię razem.", castle="Zamek-Krag-", barracks="Koszary-Krag-",
        hero="Serce Kręgu", heroFace="Serce-Kregu", finished="Ukończone: cała armia +2% ataku",
        heroTip="Dodaje warstwy ponad limit i rani falą wszystkich wokół siebie, także w powietrzu.",
        army=new[]{ "Okruchy","Miotacze","Głazy","Runiarze","Komety","Magnetyty","Dolmeny","Rezonatory","Gasiciele" },
        faces=new[]{ "Okruch","Miotacz","Glaz","Runiarz","Kometa","Magnetyt","Dolmen","Rezonator","Gasiciel" },
        join=new[]{ "głaz","runiarz","latająca kometa","dolmen","gasiciel" },
        reinforcements=new[]{ "Dołącza głaz","Dołącza runiarz","Dołącza kometa","Dołącza drugi głaz","Dołącza drugi runiarz" },
        perks=new[]{ "Chodzące Dolmeny","Rezonatory","Gasiciele","Magnetyty","Święte Menhiry","Serce Kręgu" },
        perkFaces=new[]{ "Dolmen-0","Rezonator-0","Gasiciel-0","Magnetyt-0","Wieza-Krag-0","Serce-Kregu-0" },
        effects=new[]{
            "Dolmen od pierwszej fali: podwójna, szersza aura pancerza. Runa Opoki do poziomu VI.",
            "Rezonator bije tym mocniej, im więcej ma na sobie warstw aur. Runa Pędu do VI.",
            "Gasiciel osłabia wrogów obok o 10% ataku, do 4 warstw. Runa Życia do VI.",
            "2 mocne magnetyty zamiast 3 okruchów. Po śmierci zostawiają aurę na 8 s. Runa Gniewu do VI.",
            "Obóz daje 4 złota i dodaje całej armii jedną warstwę aury. Posiłki do V.",
            "Limit warstw aur +1. Bohater daje więcej warstw w większym kręgu i rośnie do poziomu 11." },
        key="Krag", spell="Gniew kamieni", spellTip="Jeden potężny wstrząs rani i ogłusza wszystkich wrogów wokół zamku.",
        weapon="Spadający menhir", weaponTip="Ogłusza obrońców na 3 sekundy.",
        skills=new[,]{
            {"Granit","+30% HP"}, {"Ostre krawędzie","+25% ataku"},
            {"Odłamki","Pocisk rani także obok celu"}, {"Długi rzut","+1,2 zasięgu"},
            {"Echo opoki","Niesie o 1 warstwę pancerza więcej"}, {"Taran","Podwójne obrażenia budynkom"},
            {"Pieśń życia","O 1 warstwę leczenia więcej i szersza aura"}, {"Mróz","Trafieni idą o 40% wolniej przez 2 s"},
            {"Deszcz skał","Rani wszystkich wokół celu"}, {"Żelazny rdzeń","+40% HP"} }
    };
    static readonly Folk Makers=new Folk {
        name="Bogoroby", motto="Żaden bóg nie chciał ich wysłuchać, więc budują sobie własnego. Każda porażka czegoś ich uczy.", castle="Zamek-Bogoroby-", barracks="Koszary-Bogoroby-",
        hero="Matka Nit", heroFace="Matka-Nit", finished="Ukończone: cała armia +4% ataku",
        heroTip="Naprawia prototyp na swojej drodze. Gdy padnie blisko niej, następny zaczyna z jedną gotową częścią.",
        phases=new[]{ "początek","koniec","środek","początek","koniec","środek" },
        army=new[]{ "Pomagierzy","Nitownicy","Kroczące Kotły","Kaznodzieje Planów","Blaszane Anioły","Fanatycy" },
        faces=new[]{ "Pomagier","Nitownik","Kociol","Kaznodzieja","Aniol","Fanatyk" },
        join=new[]{ "kroczący kocioł","kaznodzieja planów","latający anioł" },
        reinforcements=new[]{ "Dołącza kocioł","Dołącza kaznodzieja","Dołącza anioł","Dołącza drugi kocioł","Dołącza drugi kaznodzieja" },
        perks=new[]{ "Trzy bożki","Skradziona boskość","Jeszcze drga","Fanatycy","Łupy na ołtarz","Królik doświadczalny" },
        perkFaces=new[]{ "Prototyp-0","Prastary-4","Kociol-0","Fanatyk-0","Ruiny-Koszary-Bogoroby","Prototyp-Nogi-0" },
        effects=new[]{
            "Każde koszary budują własnego, słabszego bożka na swoją drogę. Gdy ma choć jedną część, fala z tych koszar jest o połowę mniejsza.",
            $"Prototyp, który dobije Prastarego, zabiera mu mackę. Odtąd każdy co {Battle.PullPeriod} s przyciąga wrogów. W pojedynku wystarczy bohater wroga.",
            $"Pokonany prototyp czołga się jeszcze {Battle.CrawlTime} s, nic go nie zatrzyma, a na końcu wybucha.",
            $"Fanatycy zamiast pomagierów. Przykuci do prototypu biorą na siebie {Battle.FanaticShare}% zadanych mu obrażeń.",
            "Każdy zburzony budynek wroga od razu daje prototypowi jedną część. Gdy brak miejsca, naprawia ten w polu.",
            "Nogi powstają 2× szybciej, ale prototyp z nogami sam rusza i pędzi w największy tłum." },
        key="Bogoroby", spell="Iskra", spellTip="Piorun od razu kończy budowaną część, naprawia prototyp w polu i razi wrogów wokół zamku.",
        weapon="Dzień Stworzenia", weaponTip="Twój zamek w tym czasie się nie broni.",
        skills=new[,]{
            {"Skrzynka narzędzi","Naprawiają prototyp 2× szybciej, +15% HP"}, {"Pobór","+1 pomagier w każdej fali"},
            {"Długie nity","Unieruchamia co drugi strzał, nie co trzeci"}, {"Ciężki młot","+5 obrażeń"},
            {"Zawór bezpieczeństwa","Wybuch pary 2× silniejszy i szerszy"}, {"Podwójna blacha","+35% HP"},
            {"Długie kazanie","Tarcza mocniejsza o 60%"}, {"Drobny druk","Trafieni biją o 25% słabiej przez 3 s"},
            {"Większe bomby","Bomba rani szerzej wokół celu"}, {"Kamikadze z przypadku","Spadając, rani 2× mocniej"} }
    };
}
