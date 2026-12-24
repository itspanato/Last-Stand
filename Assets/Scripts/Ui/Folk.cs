// Wszystko, czym rasy różnią się na ekranie: nazwy, twarze i opisy. Zasady są w Battle i Fungi.
public sealed class Folk
{
    public string name, motto, hero, heroFace, finished, heroTip, ability, second, secondFace, secondTip;
    // Najmocniejsza faza każdego perka.
    public string[] phases={ "początek","środek","koniec","środek","początek","koniec" };
    public string[] army, faces, join, reinforcements, perks, perkFaces, effects;
    public string[,] skills;
    string castle, barracks, ruin;

    static readonly string[] Levels={ "I","II","III","IV" };
    // Kolejność jak w Fighter.Model.
    public static readonly string[] Troops={ "Piechur","Lucznik","Ciezka","Mag","Gryf","Straznik","Halabardnik","Rycerz","Kusznik","Kaplan",
        "Opienka","Kurka","Huba","Muchomor","Kania","Borowik","Purchawka","Pniak-Wojak","Smardz","Sromotnik","Grzybek",
        // Miejsca 21–30 należą do Kamiennego Kręgu.
        null,null,null,null,null,null,null,null,null,null,
        "Chochlik","Podpalacz","Rogacz","Czarnoksieznik","Gargulec","Azar","Nerga","Przywolywacz","Demon-Portalu" };
    public static Folk Of(Race race) => race==Race.Demons ? Demons : race==Race.Fungi ? Fungi : Humans;
    public static Folk Of(Battle b,int team) => Of(b.races[team]);
    public static string PerkName(Perk perk) => perk==Perk.None ? "—" : Of(Races.Of(perk)).perks[(int)Races.Slot(perk)-1];

    public string Castle(int level) => castle+Levels[level];
    public string Barracks(int level) => barracks+Levels[level];
    public string CastleRuin => "Ruiny-"+castle.TrimEnd('-');
    public string BarracksRuin => "Ruiny-"+barracks.TrimEnd('-');

    // Perk zamienia jeden rodzaj wojska: 0 oznacza zwykły skład, dalej kolejne zamiany.
    int Change(Perk perk,int kind)
    {
        // Perki demonów zmieniają sposób gry. Jednostkę podmienia tylko Przywoływacz.
        if(Races.Of(perk)==Race.Demons) return perk==Perk.Summoner && kind==3 ? 1 : 0;
        var slot=Races.Slot(perk);
        return slot==Perk.Halberds && kind==0 ? 1 : slot==Perk.Order && kind==2 ? 2 : slot==Perk.Crossbows && kind==1 ? 3 : slot==Perk.Priests && kind==3 ? 4 : 0;
    }
    public string Name(Perk perk,int kind) { int c=Change(perk,kind); return army[c==0?kind:4+c]; }
    public string Face(Perk perk,int kind) { int c=Change(perk,kind); return faces[c==0?kind:4+c]; }
    // Ikona, nazwa i skutek ulepszenia w słowach rasy.
    public (string icon,string name,string effect) Tech(Upgrade item,Perk perk)
    {
        bool fungi=this==Fungi;
        if(this==Demons) switch(item)
        {
            case Upgrade.Melee: return ("Wrecz","Furia","+2–4 ataku, bez magów");
            case Upgrade.Portal: return ("Portal","Portal",perk==Perk.Summoner?"Demony +20% siły":"Demony +20%, ryzyko +"+Battle.RiskStep+"%");
            case Upgrade.Magic: return ("Magia","Magia",perk==Perk.Summoner?"+4 ataku przywoływaczy":"+5 ataku magów");
            case Upgrade.Walls: return ("Mury","Spaczona ziemia","HP +10%, ziemia +"+Battle.TaintStep+" HP/s");
        }
        switch(item)
        {
            case Upgrade.Melee: return ("Wrecz","Broń biała","+2 ataku walczącym wręcz");
            case Upgrade.Ranged: return ("Dystans","Dystans",perk==Perk.Crossbows?"+3 kusznikom, +4 wieży":perk==Perk.Morels?"+3 smardzom, +4 wieży":fungi?"+2 kurkom, +4 wieży":"+2 łucznikom, +4 wieży");
            case Upgrade.Magic: return ("Magia","Magia",perk==Perk.Priests?"+4 leczenia i ataku kapłanów":fungi?"+3 ataku i +1 jadu muchomorom":"+5 ataku magom");
            case Upgrade.Armor: return ("Pancerz","Pancerz","+1 pancerza całej armii");
            case Upgrade.Walls: return ("Mury","Mury","+10% HP budynków, −8% obrażeń");
            case Upgrade.Guards: return ("Posilki","Większe posiłki","+1 żołnierz w posiłkach");
        }
        return ("Gwiazda",item.ToString(),"");
    }
    public string Join(Perk perk,int level) => "Dołącza "+(Change(perk,level+1)==0 ? join[level-1] : this==Demons ? join[3] : join[level+2]);

    static readonly Folk Humans=new Folk {
        name="Ludzie", motto="Zwarta armia: tarcze, kusze i twarda ciężka piechota.", castle="Zamek-", barracks="Koszary-",
        hero="Strażnik", heroFace="Straznik", finished="Ukończone: cała armia +4% ataku",
        heroTip="Zdobywa doświadczenie za wrogów pokonanych w pobliżu. Po śmierci zachowuje poziom.",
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
            "Obóz daje 4 złota i wzmacnia posiłki o 10%. Posiłki do V.",
            "Atak wokół bohatera +1, na końcu +6. Bohater do poziomu 11." },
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
        skills=new[,]{
            {"Szał","Atakują o 1/3 szybciej"}, {"Rój","+1 chochlik w każdej fali"},
            {"Ogniste kule","Ogień rani także obok celu"}, {"Podpalenie","Trafiony płonie: 5 HP/s"},
            {"Taran","Podwójne obrażenia budynkom"}, {"Krwiopijca","Leczy się o 40% zadanych obrażeń"},
            {"Wielki wybuch","Większy promień ataku"}, {"Klątwa","Trafieni biją o 25% słabiej przez 3 s"},
            {"Uderzenie z nieba","Rani wszystkich wokół celu"}, {"Kamienne kolce","Oddaje 30% obrażeń z walki wręcz"} }
    };
    static readonly Folk Fungi=new Folk {
        name="Lud Grzybni", motto="Z poległych po 4 s wyrastają grzybki, chyba że wróg zdepcze zarodnik.", castle="Zamek-Grzyby-", barracks="Koszary-Grzyby-",
        hero="Król Borowik", heroFace="Borowik", finished="Ukończone: armia odzyskuje +2 HP/s",
        heroTip="Uderza buławą wszystkich obok celu. Doświadczenie zdobywa za wrogów pokonanych w pobliżu.",
        army=new[]{ "Opieńki","Kurki","Huby","Muchomory","Kanie","Purchawki","Pniaki","Smardze","Sromotniki" },
        faces=new[]{ "Opienka","Kurka","Huba","Muchomor","Kania","Purchawka","Pniak-Wojak","Smardz","Sromotnik" },
        join=new[]{ "huba","muchomor","latająca kania","pniak","sromotnik" },
        reinforcements=new[]{ "Dołącza huba","Dołącza muchomor","Dołącza kania","Dołącza druga huba","Dołącza drugi muchomor" },
        perks=new[]{ "Pradawne Pniaki","Smardze","Sromotniki","Purchawki","Czarcie Kręgi","Dwór Borowika" },
        perkFaces=new[]{ "Pniak-Wojak-0","Smardz-0","Sromotnik-0","Purchawka-0","Grzybek-0","Borowik-0" },
        effects=new[]{
            "Pniak spowalnia korzeniami, a po śmierci zostawia 3 grzybki. Broń biała do VIII.",
            "Ofiary smardzów odrastają jako twoje grzybki. Dystans do VIII.",
            "Jad zabitego przeskakuje na sąsiadów. Magia do VIII.",
            "3 purchawki zamiast 4 opieniek. Po śmierci wybuchają. Broń biała do VIII.",
            "Obóz daje 4 złota i co 6 s wypuszcza 3 grzybki. Posiłki do V.",
            "Przy królu zarodniki rosną 2× szybciej i nikt ich nie zdepcze. Król do poziomu 11." },
        skills=new[,]{
            {"Bliźniaki","Z poległej wyrastają 2 grzybki"}, {"Śluz","Trafieni idą wolniej"},
            {"Chmura","Zarodniki ranią także obok celu"}, {"Trucizna","Strzał zatruwa: 4 HP/s"},
            {"Kolce","Oddaje 30% obrażeń z walki wręcz"}, {"Pijawka","Leczy się o 40% zadanych obrażeń"},
            {"Gęsta chmura","Większy promień jadu"}, {"Odrętwienie","Zatruci biją o 25% słabiej przez 3 s"},
            {"Deszcz jadu","Większy promień ataku"}, {"Cień parasola","Leczy swoich pod sobą: 5 HP/s"} }
    };
}
