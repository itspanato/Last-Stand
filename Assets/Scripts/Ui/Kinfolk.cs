// Nazwy, twarze i opisy sześciu nowszych ras. Zasady są w Kin i plikach poszczególnych ras.
public sealed partial class Folk
{
    // Skutek umiejętności zależy tylko od jej rodzaju, więc rasa podaje same nazwy.
    static string Effect(Kin.Art art,string who) => art switch
    {
        Kin.Art.More => "+1 "+who+" w każdej fali",
        Kin.Art.Fast => "Atakują o 28% szybciej",
        Kin.Art.Strong => "+5 obrażeń",
        Kin.Art.Far => "+1,4 zasięgu",
        Kin.Art.Tough => "+35% HP",
        Kin.Art.Wide => "Rani większy obszar wokół celu",
        Kin.Art.Venom => "Trafiony traci 4 HP/s, pancerz nie pomaga",
        Kin.Art.Shield => "−30% obrażeń od strzał i bełtów",
        Kin.Art.Ram => "Podwójne obrażenia budynkom",
        Kin.Art.Leech => "Leczy się o 40% zadanych obrażeń",
        Kin.Art.Slime => "Trafieni idą wolniej",
        Kin.Art.Numb => "Trafieni biją o 25% słabiej przez 3 s",
        Kin.Art.Frost => "Trafieni idą o 40% wolniej przez 2 s",
        Kin.Art.Pierce => "Ataki omijają pancerz",
        Kin.Art.Thorns => "Oddaje 30% obrażeń z walki wręcz",
        _ => "",
    };
    static string[,] Skills(Race race,string who,params string[] names)
    {
        var all=new string[10,2];
        for(int i=0;i<10;i++) { all[i,0]=names[i]; all[i,1]=Effect(Kin.ArtOf(race,i/2,i%2+1),who); }
        return all;
    }
    // Ulepszenia, które mają inne słowa niż u ludzi. Pusta nazwa oznacza zwykły opis.
    (string icon,string name,string effect) KinTech(Upgrade item,Magic perk)
    {
        if(this==Swarm) switch(item)
        {
            case Upgrade.Melee: return ("Wrecz","Kły i kolce","+2–4 ataku całego roju");
            case Upgrade.Evolve: return ("Matka-Roju-0","Ewolucja","Cały rój: +10% HP i ataku");
            case Upgrade.Slime: return ("Koszary-Roj-II-0","Śluz","+1 HP/s, szybciej rośnie i dalej sięga");
        }
        if(this==Net) switch(item)
        {
            case Upgrade.Ranged: return ("Dystans","Dystans","+2–4 ataku strzelcom, +4 wieży");
            case Upgrade.Link: return ("Kolos-Sieci-0","Złącza",$"Kolosy +{Battle.LinkStep}% HP i ataku");
        }
        if(this==Hunters) switch(item)
        {
            case Upgrade.Ranged: return ("Dystans","Łuki","+2–3 łucznikom, +4 wieży");
            case Upgrade.Magic: return ("Magia","Magia","+5 ataku zaklinaczy");
            case Upgrade.Tracks: return ("Tropiciel-0","Tropienie",$"Trofea częściej o {Battle.TrophyStep}%");
        }
        if(this==Bodiless) switch(item)
        {
            case Upgrade.Manifest: return ("Bezksztaltny-0","Manifestacja","Następny stopień: Szept, Cień, Postać, Zgroza");
            case Upgrade.Melee: return ("Wrecz","Pazury","+2–4 ataku, bez śniących");
            case Upgrade.Magic: return ("Magia","Sny",perk.Has(Perk.Puppeteers)?"+4 ataku marionetkarzy":"+5 ataku śniących");
            case Upgrade.Souls: return ("Koszary-Bezcielesni-II-0","Głód dusz","Prastary wysysa o 2 HP więcej");
        }
        if(this==Paladins) switch(item)
        {
            case Upgrade.Ranged: return ("Dystans","Oszczepy","+2 oszczepniczkom, +4 wieży");
            case Upgrade.Magic: return ("Magia","Śpiew","+5 ataku kantorek");
            case Upgrade.Glare: return ("Mlotnik-0","Rozbłysk",$"Rozbłysk leczy o {Battle.FlareStep} HP więcej");
        }
        if(this==Moon) switch(item)
        {
            case Upgrade.Ranged: return ("Dystans","Łuki","+2 łuczniczkom, +4 wieży");
            case Upgrade.Magic: return ("Magia","Gwiazdy","+5 ataku tkaczek");
            case Upgrade.Well: return ("Zamek-Ksiezyc-II-0","Studnia Księżyca",$"+{Battle.WellStep} many każdej jednostki");
            case Upgrade.Rest: return ("Nalia-0","Medytacja","Mana wraca: co 2 s, potem co sekundę");
        }
        return default;
    }

    static readonly Folk Swarm=new Folk {
        name="Rój", motto="Małe fale są darmowe, resztę potworów kupujesz sztuka po sztuce i sam wybierasz im drogę.", castle="Zamek-Roj-", barracks="Koszary-Roj-",
        hero="Matka Roju", heroFace="Matka-Roju", finished="Ukończone: cała armia +4% ataku",
        heroTip="Rani wszystkich obok celu. Na śluzie leczy się i biegnie szybciej, jak cały rój.",
        phases=new[]{ "początek","środek","koniec","koniec","środek","początek" },
        army=new[]{ "Szczękacze","Plujki","Taraniki","Kwaśnice","Szarańczaki","Skoczki","Kolczaki","Rozpruwacze" },
        faces=new[]{ "Szczekacz","Plujka","Taranik","Kwasnica","Szaranczak","Skoczek","Kolczak","Rozpruwacz" },
        join=new[]{ "taranik","kwaśnica","latający szarańczak","rozpruwacz","kwaśnica" },
        reinforcements=new[]{ "","","","","" },
        perks=new[]{ "Skoczki","Kolczaki","Rozpruwacze","Urodzaj","Żywy śluz","Instynkt" },
        perkFaces=new[]{ "Skoczek-0","Kolczak-0","Rozpruwacz-0","Szczekacz-0","Koszary-Roj-IV-0","Matka-Roju-0" },
        effects=new[]{
            "Szybkie skoczki zamiast szczękaczy, od razu o stopień ewolucji wyżej. Kły do poziomu VII.",
            "Kolczaki strzelają dalej i mocniej niż plujki. Od razu o stopień ewolucji wyżej. Kły do VII.",
            "Rozpruwacze zamiast taraników tną wszystkich obok. Od razu o stopień wyżej. Ewolucja do VI.",
            $"Potwory są o {100-Battle.PlentyPrice}% tańsze, a zakup podnosi cenę o {Battle.PlentyStep}% zamiast {Battle.BreedStep}%. Mury do VII.",
            "Śluz rośnie dwa razy szybciej, leczy dwa razy mocniej i spowalnia wrogów. Śluz do VI.",
            $"Pierwsza mutacja po pierwszym zabitym, a następne wymagają o {100-Battle.InstinctShare}% mniej. Ewolucja do VI." },
        key="Roj", spell="Kwaśny deszcz", spellTip="Kwas pada wokół kopca, rani i spowalnia wrogów.",
        weapon="Zarodek z nieba", weaponTip=$"Pęka przy zamku wroga i wypuszcza {Battle.DoomBrood} twoje potwory.",
        skills=Skills(Race.Swarm,"szczękacz","Szał","Lęg","Rozbryzg","Jad","Czaszka taran","Gruby pancerz","Kałuża kwasu","Otępienie","Chmura skrzydeł","Twardy chityn")
    };
    static readonly Folk Net=new Folk {
        name="Sieć", motto="Ludzie na kablach leczą się sami. Maszyny nie, ale trzy uszkodzone mogą stać się jednym Kolosem.", castle="Zamek-Siec-", barracks="Koszary-Siec-",
        hero="Nadzorca", heroFace="Nadzorca", finished="Ukończone: cała armia +4% ataku",
        heroTip="Człowiek w maszynie dowodzenia. Strzela na odległość i leczy się jak inni podłączeni.",
        phases=new[]{ "początek","środek","koniec","koniec","środek","koniec" },
        army=new[]{ "Podłączeni","Nadajniki","Tłoczniki","Miotacze","Oczy","Blaszaki","Automaty" },
        faces=new[]{ "Podlaczony","Nadajnik","Tlocznik","Miotacz-Sieci","Oko","Blaszak","Automat" },
        join=new[]{ "tłocznik","miotacz","latające oko","tłocznik","miotacz" },
        reinforcements=new[]{ "Dołącza tłocznik","Dołącza miotacz","Dołącza oko","Dołącza drugi tłocznik","Dołącza drugi miotacz" },
        perks=new[]{ "Blaszaki","Automaty","Postęp jest nieunikniony","Zapasowy rdzeń","Wspólne łącze","Szybki spaw" },
        perkFaces=new[]{ "Blaszak-0","Automat-0","Kolos-Sieci-0","Tlocznik-0","Podlaczony-0","Miotacz-Sieci-0" },
        effects=new[]{
            "Blaszaki zamiast podłączonych. Są maszynami, a Kolos z nich bije szerzej. Broń biała do VIII.",
            "Automaty zamiast nadajników. Kolos z nich strzela szybciej. Dystans do VIII.",
            "Ranni ludzie sami wchodzą w najbliższą maszynę. Jest silniejsza, ale powoli się spala. Złącza do VII.",
            "Zniszczony Kolos zostawia po sobie jednego sprawnego Tłocznika. Złącza do VII.",
            $"Ludzie obok maszyn leczą się 2× szybciej i biją o {Battle.LinkFury}% mocniej. Pancerz do VIII.",
            $"Łączenie naprawia maszyny do końca i jest gotowe co {Battle.MergeRestWelding} s. Złącza do VII." },
        key="Siec", spell="Impuls", spellTip="Wyładowanie wokół zamku rani wrogów i na chwilę ich wyłącza.",
        weapon="Spadający rdzeń", weaponTip="Ogłusza obrońców na 2 sekundy.",
        skills=Skills(Race.Net,"podłączony","Płyty","Pobór","Mocny sygnał","Długa antena","Młot","Grubsza blacha","Ciężki pocisk","Chłodziwo","Szeroki promień","Osłona oka")
    };
    static readonly Folk Hunters=new Folk {
        name="Łowcy Głów", motto="Jest ich mało, ale trofea z poległych wrogów zamieniają na lepszą broń dla wszystkich.", castle="Zamek-Lowcy-", barracks="Koszary-Lowcy-",
        hero="Pan Łowów", heroFace="Pan-Lowow", finished="Ukończone: cała armia +4% ataku",
        heroTip="Każdy wróg, który padnie blisko niego z rąk łowców, zostawia trofeum.",
        phases=new[]{ "środek","koniec","początek","początek","środek","koniec" },
        army=new[]{ "Tropiciele","Łucznicy","Kaci","Zaklinacze","Nocni Łowcy","Cisi strzelcy","Wilczy jeźdźcy" },
        faces=new[]{ "Tropiciel","Lucznik-Kniei","Kat","Zaklinacz","Nocny-Lowca","Cichy-Strzelec","Wilczy-Jezdziec" },
        join=new[]{ "kat","zaklinacz","latający Nocny Łowca","kat","zaklinacz" },
        reinforcements=new[]{ "Dołącza kat","Dołącza zaklinacz","Dołącza Nocny Łowca","Dołącza drugi kat","Dołącza drugi zaklinacz" },
        perks=new[]{ "Duch kruka","Ciche łuki","Wilczy trop","Stary dąb","Ostrza Katów","Wielkie Łowy" },
        perkFaces=new[]{ "Kruk-0","Cichy-Strzelec-0","Wilczy-Jezdziec-0","Straznik-Kniei-0","Kat-0","Pan-Lowow-0" },
        effects=new[]{
            "Kruk sam zbiera trofea i zanosi je do bazy. Można go zestrzelić, ale wraca. Tropienie do VI.",
            "Cisi strzelcy zamiast łuczników: strzelają rzadziej, ale mocniej i bardzo daleko. Łuki do VIII.",
            "Wilczy jeźdźcy zamiast tropicieli: szybsi i silniejsi. Broń biała do VIII.",
            $"Strażnik kniei jest o 40% silniejszy i wraca sam po {Battle.KeeperRestOak} s. Mury do VIII.",
            $"Kat dobija już wrogów poniżej {Battle.BladesShare}% zdrowia, a nie {Battle.WoundedShare}%. Broń biała do VIII.",
            $"Zwierzyna daje 2× więcej punktów, a następną wyznaczysz już po {Battle.MarkRestGreat} s. Tropienie do VI." },
        key="Lowcy", spell="Gniew kniei", spellTip="Korzenie i ciernie wokół bazy ranią wrogów i chwytają ich za nogi.",
        weapon="Dzikie Łowy", weaponTip="Widmowy orszak przejeżdża całą drogę i dobija rannych.",
        skills=Skills(Race.Hunters,"tropiciel","Sidła","Twarda skóra","Kute groty","Trucizna","Krwiopijca","Pancerz z kory","Wielki czar","Urok","Zamach skrzydeł","Gęste pióra")
    };
    static readonly Folk Bodiless=new Folk {
        name="Bezcieleśni", motto="Zaczynają jako słabe szepty. Każdy stopień manifestacji daje im potworniejsze ciało.", castle="Zamek-Bezcielesni-", barracks="Koszary-Bezcielesni-",
        hero="Prastary z Pustki", heroFace="Prastary-Z-Pustki", finished="Ukończone: cała armia +4% ataku",
        heroTip="Nie rusza się z bazy. Wysysa życie z wrogów na całej mapie, a za dusze zsyła koszmary i bestie.",
        phases=new[]{ "środek","koniec","koniec","koniec","początek","środek" },
        army=new[]{ "Łaknący","Szepczący","Bezkształtni","Śniący","Płaszczniki","Marionetkarze" },
        faces=new[]{ "Laknacy","Szepczacy","Bezksztaltny","Sniacy","Plaszcznik","Marionetkarz" },
        join=new[]{ "bezkształtny","śniący","latający płaszcznik","bezkształtny","marionetkarz" },
        reinforcements=new[]{ "Dołącza bezkształtny","Dołącza śniący","Dołącza płaszcznik","Dołącza drugi bezkształtny","Dołącza drugi śniący" },
        perks=new[]{ "Marionetkarze","Głębokie Urny","Głodna Pustka","Długi sen","Cienka zasłona","Stado bestii" },
        perkFaces=new[]{ "Marionetkarz-0","Koszary-Bezcielesni-IV-0","Prastary-Z-Pustki-0","Sniacy-0","Laknacy-0","Bestia-0" },
        effects=new[]{
            "Marionetkarz przejmuje wroga z daleka. Jego śmierć uwalnia żołnierza. Sny do poziomu VIII.",
            $"Urna mieści {Battle.UrnDeep} dusz zamiast {Battle.UrnLimit}. Głód dusz do poziomu VI.",
            $"Prastary wysysa życie co {Battle.DrainHungry} s zamiast co {Battle.DrainPeriod}. Głód dusz do VI.",
            "Koszmar, bestia i dominacja kosztują o 35% mniej dusz. Głód dusz do VI.",
            $"O {Battle.ThinVeil} punktów procentowych większa szansa, że cios przejdzie na wylot. Mury do IX.",
            $"Naraz może żyć {Battle.BestiaLimit+3} bestii zamiast {Battle.BestiaLimit}, a każda jest o 30% tańsza. Pazury do VIII." },
        key="Bezcielesni", spell="Szept Otchłani", spellTip="Głosy wokół tesseraktu ranią wrogów i osłabiają ich ciosy.",
        weapon="Wizja Imperium", weaponTip=$"Twoja armia przez {Battle.VisionTime} s jest Zgrozą, a potem na {Battle.FallTime} s spada o stopień.",
        skills=Skills(Race.Bodiless,"Łaknący","Głód","Więcej głosów","Zatrute słowa","Daleki szept","Lepkie ciało","Gęsty kształt","Głęboki sen","Zły sen","Szerokie skrzydła","Niepewny kształt")
    };
    static readonly Folk Paladins=new Folk {
        name="Paladyni Świtu", motto="„Daj mi siłę na jeszcze jeden cios.” Co czwarty cios rozbłyska: bije mocniej i leczy.", castle="Zamek-Paladyni-", barracks="Koszary-Paladyni-",
        hero="Brat Seweryn", heroFace="Seweryn", finished="Ukończone: cała armia +4% ataku",
        heroTip=$"Gdy pierwszy raz straci połowę zdrowia, trzy jego następne ciosy na pewno rozbłysną.",
        phases=new[]{ "koniec","początek","środek","początek","środek","koniec" },
        army=new[]{ "Giermkowie","Oszczepniczki","Bracia Młotnicy","Kantorki","Witrażowe Lwy" },
        faces=new[]{ "Giermek","Oszczepniczka","Mlotnik","Kantorka","Witrazowy-Lew" },
        join=new[]{ "Brat Młotnik","kantorka","latający Witrażowy Lew" },
        reinforcements=new[]{ "Dołącza młotnik","Dołącza kantorka","Dołącza lew","Dołącza drugi młotnik","Dołącza druga kantorka" },
        perks=new[]{ "Wspólna modlitwa","Sąd o świcie","Ostatnia przysięga","Długi szereg","Słoneczna włócznia","Pogromcy bram" },
        perkFaces=new[]{ "Kantorka-0","Seweryn-0","Zamek-Paladyni-III-0","Giermek-0","Oszczepniczka-0","Mlotnik-0" },
        effects=new[]{
            "Rozbłysk przy pełnym zdrowiu leczy pobliskiego sojusznika. Rozbłysk do poziomu VII.",
            "Pierwszy cios każdej jednostki na pewno rozbłyska. Broń biała do poziomu VIII.",
            $"Poniżej 30% zdrowia szansa na Rozbłysk rośnie z {Battle.FlareChance}% do {Battle.FlareOath}%. Rozbłysk do VII.",
            $"Dodatkowy giermek w każdej fali, ale giermkowie mają o {100-Battle.LongRankHealth}% mniej HP. Broń biała do VIII.",
            "Rozbłysk oszczepniczki przebija wroga i rani następnych. Oszczepy do VIII.",
            "Młotnicy rozbłyskują także przy ataku na budynki. Broń biała do VIII." },
        key="Paladyni", spell="Jutrznia", spellTip="Światło poranka rani napastników i leczy obrońców.",
        weapon="Zwierciadło Południa", weaponTip="Ogromne lustro skupia słońce na wrogim zamku.",
        skills=Skills(Race.Paladins,"giermek","Tarcze","Nowicjusze","Ciężkie groty","Długi rzut","Kruszyciele","Poświęcona zbroja","Chór","Pokuta","Grad szkła","Hartowane szkło")
    };
    static readonly Folk Moon=new Folk {
        name="Księżycowe Elfy", motto="„Zanim zgaśnie ostatnia strzała, most ma być nasz.” Każdy żołnierz ma własną manę.", castle="Zamek-Ksiezyc-", barracks="Koszary-Ksiezyc-",
        hero="Nalia", heroFace="Nalia", finished="Ukończone: cała armia +4% ataku",
        heroTip=$"Co {Battle.MoonClock} s walki oddaje po {Battle.NaliaMana} many trzem jednostkom obok, którym brakuje jej najwięcej.",
        phases=new[]{ "początek","środek","początek","koniec","środek","koniec" },
        army=new[]{ "Strażnicy Księżyca","Łuczniczki","Rycerze Półksiężyca","Tkaczki Gwiazd","Srebrne Sowy" },
        faces=new[]{ "Straznik-Ksiezyca","Luczniczka","Rycerz-Polksiezyca","Tkaczka","Srebrna-Sowa" },
        join=new[]{ "Rycerz Półksiężyca","Tkaczka Gwiazd","latająca Srebrna Sowa" },
        reinforcements=new[]{ "Dołącza rycerz","Dołącza tkaczka","Dołącza sowa","Dołącza drugi rycerz","Dołącza druga tkaczka" },
        perks=new[]{ "Pełnia","Srebrne lustra","Bliźniacze gwiazdy","Nów","Przypływ","Spadające gwiazdy" },
        perkFaces=new[]{ "Zamek-Ksiezyc-IV-0","Rycerz-Polksiezyca-0","Luczniczka-0","Straznik-Ksiezyca-0","Nalia-0","Srebrna-Sowa-0" },
        effects=new[]{
            $"Wszystkie jednostki zaczynają z dodatkowymi {Battle.FullMoonMana} punktami many. Gwiazdy do poziomu VIII.",
            $"Pękająca bariera zadaje {Battle.MirrorDamage} obrażeń wrogom obok. Broń biała do VIII.",
            "Pierwsza magiczna strzała każdej łuczniczki trafia dwóch wrogów. Łuki do VIII.",
            $"Kto pierwszy raz zużyje manę, zyskuje {Battle.NewMoonArmor} pancerza do końca życia. Pancerz do VIII.",
            $"Czar Leczenie przywraca też {Battle.TideMana} many. Gwiazdy do VIII.",
            "Polegli oddają połowę niezużytej many trzem sojusznikom obok. Łuki do VIII." },
        key="Ksiezyc", spell="Pełnia nad wieżą", spellTip="Światło księżyca rani napastników i całkowicie odnawia manę obrońców.",
        weapon="Zaćmienie", weaponTip=$"Obrońcy przez {Battle.EclipseTime} s atakują wolniej.",
        skills=Skills(Race.Moon,"strażnik","Srebrne tarcze","Nocna warta","Ostre groty","Sokoli wzrok","Kolczasta włócznia","Księżycowa zbroja","Deszcz gwiazd","Szron","Szeroki lot","Srebrne pióra")
    };
}
