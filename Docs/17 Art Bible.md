# Art Bible · Wariant B

[[00 Projekt gry|Spis treści]] · [[06 Kierunek graficzny|Pierwsze szkice]] · [[07 Kamera i trzy fronty|Kamera]] · [[03 Rasy i rozwój armii|Rasy]]

**Wersja robocza 01 · do oceny.** Punktem odniesienia jest kreskówkowa baza ludzi z wariantu B. Pierwszy piechur sprawdza, jak te kształty wyglądają w 3D. Proporcje pozostałych postaci i wygląd pozostałych ras są propozycjami.

![[Ludzie-B.png]]

## Co gracz powinien widzieć z daleka

Najpierw rozpoznajemy stronę po kolorze hełmów. Następnie odczytujemy rolę po kształcie broni i nakrycia głowy. Rasę zdradzają proporcje oraz kształt wyposażenia. Gdy dwie armie ludzi spotkają się na moście, obie zachowują znak podkowy i różnią się barwą drużyny.

- **Sylwetka.** Krótkie nogi, duże dłonie w rękawicach i głowa z hełmem zajmująca około połowy wysokości postaci. Oczy są prostymi owalami. Broń wystaje poza obrys tułowia.
- **Światło.** Dwa lub trzy płaskie odcienie na materiale. Światło pada z góry i z lewej. Jasna krawędź metalu wystarczy do odróżnienia go od tkaniny.
- **Linia.** Ciemny brąz na zewnątrz, cieńsze kreski na łączeniach. Z oddalenia zachowujemy przede wszystkim obrys całej postaci. Kreski na trawie i kamieniach mają słabszy kontrast.
- **Ruch.** W marszu czytelny krok i niewielkie kołysanie tarczy. Przed pchnięciem włócznia cofa się, po trafieniu wraca do gardy. W tłumie testujemy, czy da się dostrzec moment uderzenia.

## Piechur ludzi · model 01

![[Piechur-01.png]]

Ten sam model z trzech stron. Kopulasty hełm z jasnym otokiem, okrągła tarcza ze złotą podkową i grot w kształcie liścia tworzą zestaw rozpoznawczy. Z tyłu najważniejszą plamą koloru jest hełm.

### Próba z góry

![[Piechur-53.png]]

Render ortograficzny z Blendera przy nachyleniu 53° używanym w prototypie. W pierwszej próbie twarz chowała się pod hełmem. W tej wersji głowa jest uniesiona o 31°, a włócznia odchylona na bok i do tyłu. Przy obrocie postaci sprawdzamy, czy grot wychodzi poza hełm.

**Próba w małej skali** · Ten sam kadr o szerokości 150 px w notatce.

![[Piechur-53.png|150]]

| Pomiar | Wzorzec piechura |
| --- | --- |
| Wysokość z hełmem | Około 1,6 jednostki Blendera |
| Szerokość hełmu | 0,95 jednostki |
| Średnica tarczy | 0,69 jednostki |
| Długość włóczni | 2,1 jednostki |
| Bryła podstawowa | 5060 trójkątów przed dodaniem obrysu |

### Paleta piechura

| Materiał | Cień | Półton | Światło |
| --- | --- | --- | --- |
| Drużyna niebieska | `#183973` | `#2360BF` | `#408AF2` |
| Złoto | `#B5621B` | `#F4A931` | `#FFDB57` |
| Jasny metal | `#89879A` | `#E3DAC2` | `#FFF5DD` |
| Twarz piechura | `#BB6935` | `#F2A85D` | `#FFCE88` |
| Skóra butów | `#3B221C` | `#693720` | `#96502E` |
| Drzewce | `#593020` | `#92512A` | `#C58041` |

Kontur ma kolor `#2B1A10`. Materiał **Team** łączy hełm, kaftan i pole tarczy. W kolejnych próbach zmieniamy je razem dla czerwonych, zielonych i złotych. Szczególnie ważne będzie odróżnienie złotej drużyny od mosiężnych zdobień.

## Łucznik ludzi · model 01

[Lucznik-01.blend](../Art/Blender/Ludzie/Lucznik-01.blend) · Statyczny model do oceny. Ma 5154 trójkąty przed obrysem. Zachowuje proporcje, paletę, buty, pas i kaftan zaakceptowanego piechura. Spiczasty kaptur oraz trzy jasne lotki pozwalają rozpoznać go od tyłu. Łuk ma osobny punkt obrotu przy lewej dłoni.

![[Lucznik-01.png]]

### Porównanie pod kątem 53°

Obie postacie stoją w tej samej skali i patrzą w tym samym kierunku. Widać, jak jasny otok hełmu odróżnia piechura od łucznika w pełnym kapturze.

![[Ludzie-para-53.png]]

[[Lucznik-53.png|Trzy ujęcia łucznika z góry]]

### Chód i strzał

[Lucznik-Ruch-01.blend](../Art/Blender/Ludzie/Lucznik-Ruch-01.blend) · 30 klatek na sekundę. Chód w miejscu zajmuje klatki 1–25. W klatkach 31–64 łucznik unosi łuk, napina cięciwę, wypuszcza strzałę i wraca do pozycji wyjściowej. Klatka 49 to moment zwolnienia cięciwy. Lot jest częścią pokazu i nie zadaje obrażeń.

W aplikacji **Piechur** przycisk **Chód** uruchamia ten sam rytm kroków obu postaci. Po wybraniu **Atak** piechur wykonuje pchnięcia co 26 klatek, a łucznik strzela co 33 klatki. **Zwolnij** i **Pauza** ułatwiają sprawdzenie ułożenia dłoni i strzały. **Widok gry** zmienia kąt na 53°. Obie sylwetki można obracać, przeciągając palcem.

## Ciężka piechota ludzi · model 01

[CiezkaPiechota-01.blend](../Art/Blender/Ludzie/CiezkaPiechota-01.blend) · Trzecia jednostka ludzi, zgodna ze statystykami `Type2` (350 HP, wolny marsz, mocny cios). Ma 7796 trójkątów przed obrysem. Zachowuje buty, pas, kaftan, paletę i hierarchię części piechura. Zamknięta przyłbica z dwiema szczelinami, jasny grzebień pióropusza, złoty otok, prostokątna tarcza z podkową oraz młot z kolcem pozwalają odróżnić ją od piechura z każdej strony. Hełm i pole tarczy pozostają w materiale **Team**. Nowy materiał **Plume** (`#C2AD8A` · `#F1E6CC` · `#FFFAF0`) służy tylko pióropuszowi.

![[CiezkaPiechota-01.png]]

### Trzy jednostki pod kątem 53°

![[Ludzie-trojka-53.png]]

[[CiezkaPiechota-53.png|Trzy ujęcia ciężkiej piechoty z góry]]

### Próba ruchu 01

[CiezkaPiechota-Ruch-01.blend](../Art/Blender/Ludzie/CiezkaPiechota-Ruch-01.blend) używa tego samego układu klatek co piechur przy 30 klatkach na sekundę. Klatki 1–25 to cięższy marsz z krótszym krokiem i mocniejszym kołysaniem barków. Klatki 31–61 pokazują zamach znad barku (31–43), uderzenie młotem w ziemię z wykrokiem lewej nogi (44–46), przytrzymanie trafienia (46–50) i powrót do gardy. Obrażenia powinny wejść w klatce 46, oznaczonej markerem **Uderzenie**. Eksport `export_motion.py` zapisuje ruch w `Assets/Footman/HeavyMotion.json`.

## Mag ludzi · model 01

[Mag-01.blend](../Art/Blender/Ludzie/Mag-01.blend) · Czwarta jednostka ludzi, zgodna ze statystykami `Type3` (60 HP, zasięg 5, pocisk z obrażeniami obszarowymi). Ma 6160 trójkątów przed obrysem. Szerokie rondo i spiczasty kapelusz w materiale **Team**, biała broda w materiale **Plume**, długa szata ze złotym obszyciem i kostur z kulą w złotych szponach. Wierzchołek kapelusza jest odchylony do przodu, żeby przy głowie uniesionej o 31° stał prawie pionowo i nie chował się w ujęciu od tyłu. Nowy materiał **Arcane** (`#5B2FA0` · `#9D6CF2` · `#E4D6FF`) mają tylko kula i pocisk, żeby magię dało się odróżnić od złota i barw drużyn.

![[Mag-01.png]]

[[Mag-53.png|Trzy ujęcia maga z góry]]

### Próba ruchu 01

[Mag-Ruch-01.blend](../Art/Blender/Ludzie/Mag-Ruch-01.blend) ma ten sam układ klatek co pozostałe jednostki. Klatki 1–25 to marsz drobnym krokiem pod szatą. Klatki 31–62 pokazują uniesienie kostura (31–41), ładowanie kuli, która rośnie razem z pociskiem (41–46), pchnięcie kosturem i wystrzał w klatce 48, lot pocisku do klatki 57 i powrót. Kula ma osobny węzeł `Kula`, a pocisk węzeł `Pocisk` ukrywany skalą, tak jak strzała łucznika. Eksport zapisuje ruch w `Assets/Footman/MageMotion.json`. Podgląd na telefonie pokazuje wszystkie cztery jednostki w jednym rzędzie.

## Strażnik ludzi · bohater · model 01

[Straznik-01.blend](../Art/Blender/Ludzie/Straznik-01.blend) · Bohater dystansowy z `Hero.cs` (160 HP, zasięg 5,8). Ma 7572 trójkąty przed obrysem. Bazuje na rigu łucznika, a korzeń ma skalę 1,3, więc postać jest o 30% wyższa od piechura. Złota korona z pięcioma zębami i niebieskimi klejnotami, brązowe włosy, peleryna drużyny ze złotą lamówką, złoty łuk i złoty pierścień pod stopami pozwalają rozpoznać bohatera w tłumie. Kołczan zniknął, bo zasłaniałaby go peleryna.

![[Straznik-01.png]]

[[Straznik-53.png|Trzy ujęcia Strażnika z góry]]

**Ruch.** [Straznik-Ruch-01.blend](../Art/Blender/Ludzie/Straznik-Ruch-01.blend) używa tego samego marszu i strzału co łucznik: zwolnienie cięciwy przypada na klatkę 49. Eksport zapisuje ruch w `Assets/Footman/HeroMotion.json`. Podgląd na telefonie stawia Strażnika na środku rzędu pięciu jednostek. Osobny, bardziej królewski strzał można dodać w kolejnej próbie.

## Jak rozwijać ludzi

| Rola | Co powinno być widoczne na pierwszy rzut oka |
| --- | --- |
| Piechur | Okrągły hełm, długa włócznia i mała okrągła tarcza |
| Łucznik | Kaptur i wygięty łuk wyraźnie odsunięty od ciała |
| Ciężka piechota | Zamknięta przyłbica, pióropusz, prostokątna tarcza i młot |
| Mag | Szerokie rondo, spiczasty kapelusz, broda i kula na kosturze |
| Strażnik | Korona, peleryna, złoty łuk i pierścień pod stopami. Na próbę 1,3 wysokości piechura |

**Architektura.** Jasne mury, niebieskie dachy, złote zwieńczenia i zaokrąglone wieże powtarzają kształt hełmu. Zamek ma największą bryłę i zamknięty dziedziniec. Koszary I to otwarta wiata z manekinem, II to murowana sala ze skrzyżowanymi mieczami, III mają dwie wieżyczki. Poziom ma być czytelny nawet bez podpisu.

**Teren.** Jasna droga łączy bramę z frontem. Brzegi rzeki, skupiska drzew i większe kamienie porządkują obrzeża. Na drodze zostawiamy wolną przestrzeń na oddziały, cienie i sygnały trafienia.

## Ziemia osady ludzi · próba 03

Ciepły piasek ma trzy odcienie i kilka drobnych śladów. Przy krawędzi placu trawa tworzy nieregularny pas z kępkami różnej wielkości. Kamienie mają cieńszy, cieplejszy kontur. Podłoże zostawia wolne miejsce na własny bruk koszar. Pozostałe wejścia mają dwa rzędy płyt o różnej wielkości i kącie ułożenia. Gęsty bruk i pęknięcia odrzucone w próbie 01 pozostają wyłączone.

W podglądzie **Ziemia osady** przycisk **Koszary** pokazuje sam budynek. **Osada** przywraca widok całego placu. Pozostałe budynki to makiety do oceny skali.

![[Ziemia-osady-bez-budynkow.png]]

![[Ziemia-osady-zblizenie.png]]

Bryły na zrzucie to tylko makiety w skali wieży i koszar z prototypu. Tło ma trawę z referencji `#8CC445`, a mapa meczu ma jeszcze starszy kolor.

**Technika.** `Assets/Settlement/SettlementGround.shader` rysuje całą powierzchnię bez tekstur na jednym quadzie, więc osada to jedno wywołanie rysowania. Wygląd frakcji opisuje zasób `GroundStyle` (`Assets/Settlement/Ludzie.asset`). Nową rasę dodaje się jako nowy zasób z menu **Create › Last Stand › Ziemia osady**, bez zmian w kodzie. `Nieumarli.asset` to wciąż próba 01 i trzeba go przerobić w nowym stylu. W grze nakładkę tworzy `SettlementGround.Create(styl, środek, półosie, ziarno, fundamenty, drogi)`. Fundament ma postać `(x, promień, z, odległość ściany frontowej)`, a droga to odcinek `(ax, az, bx, bz)`. Aplikację **Ziemia osady** buduje `BuildSettlement.Run`.

- [ ] Położyć ziemię pod zamkiem i koszarami w `Battlefield` i sprawdzić ją z jednostkami przy kamerach 53° i 58°.
- [ ] Ocenić na telefonie, czy obrys i kępki są czytelne w małej skali.
- [ ] Przerobić nieumarłych w stylu próby 02, potem dobrać orków i elfów.

## Koszary ludzi · poziom II · model 02

[Koszary-II-02.blend](../Art/Blender/Ludzie/Koszary-II-02.blend) · Wersja robocza po pierwszej ocenie. W porównaniu z modelem 01 brama jest szersza o 39% i wyższa o 43%. Głębokość sali i dachu zmalała o 19%. Nad wejściem zostały skrzyżowane miecze, teraz na niebieskim tle. Przy wejściu stoją włócznie z tarczą piechura i sztandar. Okna pozostają na bocznych ścianach.

Cień i siedem płyt przed bramą są częścią modelu, więc obracają się razem z nim. Cień jest płaski i ma stały kierunek względem budynku. Dla tej wersji czwarta wartość fundamentu w SettlementGround wynosi −1. Wyłącza to dodatkowe płyty i losowe kamyki przy bramie. Model ma 8874 trójkąty przed obrysem, a siatka w Unity ma 17 382 z obrysem.

![[Koszary-II-02.png]]

[[Koszary-II-02-53.png|Blender 53°]] · [[Koszary-II-Unity-58.png|Unity 58°]] · [[Koszary-II-Unity-obrot.png|Po obrocie]] · [[Koszary-II-Unity-v1.png|Pierwsza wersja w Unity]]

**Unity.** `Art/Blender/Ludzie/export_building.py` zapisuje model w `Assets/Buildings/KoszaryLudzi-II.json`. Menu **Last Stand › Budynki › Importuj z Blendera** (`BuildBuildings.Import`) buduje z niego siatkę `KoszaryLudzi-II.asset`, materiał `Budynki.mat` z shaderem `LastStand/Footman` i prefab `KoszaryLudzi-II.prefab`. Kontur jest odwróconą powłoką w tej samej siatce, więc budynek to jedno wywołanie rysowania. Front patrzy w −Z, w stronę kamery gry. **Zrzut koszar** stawia prefab na ziemi osady ludzi.

![[Koszary-II-Unity-53.png]]

- [ ] Wstawić prefab w miejsce brył z `Battlefield` i dodać przekolorowanie dachu dla czerwonych.
- [ ] Zrobić koszary I (wiata z manekinem) i III (dwie wieżyczki) na tej samej bryle.

## Wieża ludzi · model 02

[Wieza-02.blend](../Art/Blender/Ludzie/Wieza-02.blend) · Wieża zachowuje jeden wygląd przez cały mecz. Otwarta drewniana galeria pod niebieskim dachem odróżnia ją od baszt zamku. Jasny kamień, złote wykończenia i proporce nawiązują do koszar. Siatka z konturem ma 15 604 trójkąty.

![[Wieza-02.png]]

[[Wieza-Unity-53.png|Unity 53°]] · [[Wieza-Unity-58.png|Unity 58°]] · [[Wieza-Unity-bok.png|Niska kamera]] · [[Wieza-Unity-v1.png|Poprzednia wersja]] · [Model 01](../Art/Blender/Ludzie/Wieza-01.blend)

- [ ] Wstawić wieżę do `Battlefield` w miejsce makiety i sprawdzić skalę przy jednostkach.

## Zamek ludzi · cztery poziomy

Zamek jest głównym budynkiem bazy. Zapewnia dochód i dostęp do badań. Jego zniszczenie kończy mecz dla właściciela. Punktem odniesienia dla poziomu II jest [pierwszy zamek](../Art/Blender/Ludzie/Zamek-01.blend). Przy kolejnych ulepszeniach rośnie główna sala, a brama pozostaje w tym samym miejscu.

![[Zamek-I-IV-Unity.png]]

| Poziom i model | Co widać z góry | Trójkąty z konturem |
| --- | --- | ---: |
| [I](../Art/Blender/Ludzie/Zamek-I-02.blend) | Drewniane umocnienia, otwarte przednie baszty i niski zamek | 35 952 |
| [II](../Art/Blender/Ludzie/Zamek-II-02.blend) | Cztery kamienne baszty narożne, szeroka brama z herbem i boczna sala | 45 508 |
| [III](../Art/Blender/Ludzie/Zamek-III-02.blend) | Wyższy donżon, dwa skrzydła i złote wykończenia | 52 852 |
| [IV](../Art/Blender/Ludzie/Zamek-IV-02.blend) | Dodatkowe wieżyczki i złota korona z błękitnym kryształem | 56 028 |

![[Zamek-II-02.png]]

[[Zamek-Unity-53.png|Unity 53°]] · [[Zamek-Unity-58.png|Unity 58°]] · [[Zamek-Unity-bok.png|Niska kamera]] · [[Zamek-Unity-v1.png|Poprzednia wersja]]

W podglądzie „Ziemia osady” poziom II jest domyślny. Przyciski I–IV zmieniają tylko zamek, w widoku osady i w zbliżeniu. W bitwie przełączanie modeli ma docelowo wynikać z ulepszeń.

Modele generuje `Koncepcje/fort.py`. Po eksporcie przez `export_building.py` wybierz w Unity **Last Stand › Budynki › Importuj z Blendera**. Poziom II zachowuje nazwę `ZamekLudzi`. Pozostałe mają przyrostki `-I`, `-III` i `-IV`. Wieża używa `WiezaLudzi`.

- [ ] Wstawić zamek do `Battlefield`, dobrać skalę względem wieży i koszar i powiązać modele z ulepszeniami.
- [ ] Sprawdzić wydajność z trzema zamkami na ekranie telefonu. W razie potrzeby uprościć cokoły baszt i okna.

## Jak odróżnić kolejne rasy

Próbę zaczynamy od piechura każdej rasy w tym samym kolorze drużyny, pod tym samym kątem i w tej samej skali. Zostawiamy wspólną grubość konturu, podział światła i wielkość broni względem sylwetki.

| Rasa | Sylwetka | Powtórzenie motywu w budynkach |
| --- | --- | --- |
| Ludzie | Zwarte proporcje, koła i łuki | Okrągłe baszty, łukowe bramy |
| Orkowie | Szerokie barki, wielkie dłonie, nierówne naramienniki | Grube belki, kliny i skośne podpory |
| Elfy | Smuklejszy tułów, wydłużone łuki i liście | Wygięte dachy i rozwidlone filary |
| Nieumarli | Wąskie stawy, postrzępiony płaszcz, wystające kości | Ostre łuki, wyszczerbione iglice |

## Plik źródłowy i kolejne próby

[Piechur-01.blend](../Art/Blender/Ludzie/Piechur-01.blend) · Blender 5.2 · Cycles. W repozytorium model leży w `Art/Blender/Ludzie/`. **F12** pokazuje pełne cieniowanie i obrys. Druga kamera w kolekcji Studio służy do próby z góry.

Pierwszy plik pozostaje statycznym wzorcem. Tarcza i włócznia mają osobne punkty obrotu. Przy eksporcie do Unity pomijamy studio i siatki konturu. Materiał w Unity odtwarza obrys na podstawie grubości zapisanej dla każdej części.

### Próba ruchu 01

[Piechur-Ruch-01.blend](../Art/Blender/Ludzie/Piechur-Ruch-01.blend) zawiera ruch osobnych części postaci przy 30 klatkach na sekundę. Klatki 1–25 obejmują dwa kroki w miejscu. Klatki 31–57 pokazują przygotowanie, wykrok z pchnięciem i powrót do gardy. Pełny wyprost przypada na klatki 41–43. Końcowe klatki zamykają obie pętle.

Scena `Assets/FootmanPreview.unity` pokazuje piechura i łucznika obok siebie. Po zmianie klatek w Blenderze skrypt `Art/Blender/Ludzie/export_motion.py` zapisuje geometrię, paletę i ruch w folderze `Assets/Footman` jako `FootmanMotion.json` lub `ArcherMotion.json`. Metoda `BuildFootman.Run` buduje osobną aplikację **Piechur**. Tempo marszu i moment zadawania obrażeń trzeba jeszcze połączyć z symulacją bitwy.

- [x] Porównać sylwetkę z przodu, z boku pod kątem i od tyłu.
- [x] Sprawdzić ujęcie 53° w Blenderze.
- [x] Przyjąć proporcje i kolory piechura po próbie na telefonie.
- [x] Ocenić sylwetkę łucznika obok piechura.
- [ ] Sprawdzić cztery kolory na trawie i drodze przy kamerach 53° i 58°.
- [ ] Przetestować marsz i pchnięcie w tłumie na telefonie, z wyłączonymi paskami zdrowia.
