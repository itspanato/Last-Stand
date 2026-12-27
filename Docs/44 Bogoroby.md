# Bogoroby

[[00 Projekt gry|Spis treści]] · [[26 Nieumarli|Nieumarli]] · [[41 Chwała i sklep|Chwała]] · [[43 Wyniki i pomoc na mapach|Wyniki]]

> [!note] Szósta rasa · 26 grudnia 2026
> Gałąź `feature/rasa-bogoroby`, od `feature/wyniki`. Piotr wybrał tę rasę z zaproponowanych pomysłów. Liczby są do oceny po graniu.

## Pomysł

Gnomy wynalazcy, których żaden bóg nie chciał wysłuchać, więc **budują sobie własnego**. Każda nieudana wersja uczy je, jak zrobić następną. Wygląd: drewno, dzwony, złocona blacha i lekko czarny humor. Żadnych symboli prawdziwych religii.

## Prototyp boga

- Rośnie przed zamkiem. Co 30 s dostaje część wybraną przez gracza. Bez wyboru gra dodaje podpowiedzianą.
- Najwyżej cztery części, mogą się powtarzać.

| Część | Co daje |
| --- | --- |
| Nogi | depcze piechotę wokół, idzie o 18% szybciej |
| Ręce | +70% obrażeń zadawanych budynkom |
| Piec | co sekundę pali wrogów w promieniu 2,8 |
| Głowa | wojsko w promieniu 6 bije i chodzi szybciej |

- Można go wysłać już z jedną częścią. W polu jest zawsze jeden, następny zaczyna rosnąć po wysłaniu poprzedniego.
- Zdrowie: 340 i 255 za każdą część. Atak: 24 i 8 za każdą część. Każdy poziom zamku dodaje 12% i powiększa prototyp.

### Pobór

Budowa zabiera ludzi z fal, także wtedy, gdy gotowy prototyp czeka w domu.

| Części | Na budowę idzie |
| --- | --- |
| 1 | co czwarty żołnierz |
| 2 | co trzeci |
| 3 i 4 | co drugi |

### Lekcje

Zniszczony prototyp uczy następne: 20% odporności na rodzaj obrażeń, który go zabił (ostrza, strzały, magia, wieże). Najwyżej trzy lekcje z każdego rodzaju, do końca meczu.

### Sterowanie

- Na ekranie doszedł jeden licznik: następna część, czas i liczba gotowych części.
- Dotknięcie licznika albo prototypu na mapie otwiera stronę z częściami, poborem i lekcjami.
- Przy otwartej stronie dotknięcie drogi wysyła prototyp. Są też przyciski dróg.

**Słabość:** wszyscy widzą, jak prototyp rośnie, i mogą uderzyć, gdy fale są cieńsze.

## Budynki

| Poziom zamku | Co widać |
| --- | --- |
| I | same nogi i pusty tron na rusztowaniu |
| II | tułów z otwartym piecem w piersi |
| III | ręce |
| IV | głowa bez twarzy, która obraca się za wrogami |

Koszary to kuźnie podobne do kaplic, cztery poziomy. Prototyp jest mniejszą wersją tego samego boga.

## Wojsko

| Koszary | Oddział | Umiejętności do wyboru |
| --- | --- | --- |
| I | Pomagier: bije kluczem, naprawia prototyp obok | Skrzynka narzędzi albo Pobór |
| I | Nitownik: co trzeci nit na chwilę unieruchamia | Długie nity albo Ciężki młot |
| II | Kroczący Kocioł: zniszczony wybucha parą | Zawór bezpieczeństwa albo Podwójna blacha |
| III | Kaznodzieja Planów: czyta plany jak modlitwę, daje sąsiadom tarczę | Długie kazanie albo Drobny druk |
| IV | Blaszany Anioł: gnom w domowych skrzydłach zrzuca bomby, zestrzelony spada na wroga | Większe bomby albo Kamikadze z przypadku |

**Matka Nit**, stara konstruktorka w kroczącym fotelu, naprawia prototyp na swojej drodze. Gdy prototyp padnie w promieniu 8 od niej, następny zaczyna z jedną gotową częścią.

## Perki

| Perk | Skutek |
| --- | --- |
| Trzy bożki | każde koszary budują własnego, słabszego bożka i wysyłają go osobno |
| Skradziona boskość | prototyp, który dobije Prastarego, zabiera mu mackę; następne przyciągają nią wrogów co 5 s |
| Jeszcze drga | pokonany prototyp czołga się 10 s, potem wybucha |
| Królik doświadczalny | nogi powstają 2× szybciej, ale prototyp z nogami sam pędzi w największy tłum |
| Fanatycy | zamiast pomagierów; przykuci do prototypu przejmują 75% jego obrażeń |
| Łupy na ołtarz | każdy zburzony budynek wroga od razu daje jedną część |

## Zaklęcie i superbroń

- **Iskra:** piorun kończy budowaną część, naprawia prototyp w polu i razi wrogów przy zamku. Działa też wtedy, gdy wrogów nie ma.
- **Dzień Stworzenia:** bóg wstaje z tronu i przez 40 s idzie do wybranego rywala. Zamek nie ma wtedy obrony. Od 10. minuty, 700 złota, z zapowiedzią i ochroną trafionego, jak inne superbronie.

## Co zmieniłem w zasadach

- **Trzy bożki:** fala z koszar jest o połowę mniejsza dopiero wtedy, gdy bożek ma pierwszą część. Każdy bożek ma 52% siły zwykłego prototypu. Zburzone koszary go nie budują.
- **Skradziona boskość:** w pojedynku i na Rozdrożu nie ma Prastarego, więc mackę daje dobicie bohatera wroga.
- **Łupy na ołtarz:** gdy prototyp ma komplet, łup naprawia ten w polu.
- **Komputer** wybiera części, wysyła prototyp, rzuca Iskrę i budzi boga tak jak gracz.

## Pomiary

Komputer grał sam ze sobą, w każdym meczu cztery różne rasy z sześciu. Oczekiwana średnia to 25%.

| Seria | Bogoroby | Ludzie | Lud Grzybni | Kamienny Krąg | Demony | Nieumarli |
| --- | --- | --- | --- | --- | --- | --- |
| 220 meczów, liczby końcowe | 26% | 26% | 30% | 21% | 24% | 22% |

- Niepewność wartości Bogorobów to około 3 punkty, innych ras około 4.
- Połowa meczów kończy się przed 14,7 min.
- Przed osłabieniem Bogoroby wygrywały 40% z 300 meczów. Najsilniejszy był sam piec (48% z 80 meczów), najsłabsze same ręce (31%).
- Perki wygrywają od 18% do 38%. Próby na jeden perk są małe, więc to tylko wskazówka.

## Sprawdzone w działającej grze

- Gra testowa na Windows przeszła cały mecz klikaniem: wybór części, wysłanie, lekcja, Iskra, Dzień Stworzenia i wynik (16 sprawdzeń).
- Osobno przeklikane z tą rasą: ogólny interfejs, kampania i sklep.
- **Jeszcze niesprawdzone:** telefon, płynność na nim i to, czy ciasne zakładki sześciu ras wygodnie się klika.
- W kampanii Bogoroby są rasą gracza, ale nie grają wroga, bo trasy były wyważone dla pięciu ras.

## Sklep i wersja próbna

Rasa kosztuje w sklepie 2500 Chwały, tyle co inne płatne. Wersja próbna ma definicję `LASTSTAND_PROBA`: wszystkie rasy są od razu dostępne. Ma osobną nazwę i identyfikator, więc ma własne zapisy i nie nadpisuje zwykłej gry.

## Dla kolejnych prac

- Zasady: `Makers.cs`. Ekran: `Ui/ForgePage.cs`. Widok: `View/Workshops.cs`. Modele: `Art/Blender/Bogoroby`.
- Rasa 5, modele 51–58, profile od `MakerStats`.
- Testy zasad: `dotnet run -c Release --project Tools/Testy`.
- Test klikania: `Shots.Player`, potem gra z `-rasa bogoroby -only bogoroby` albo `-only klik`.
- Wersja próbna: `PrototypeBuild.BuildMakers` (telefon) i `PrototypeBuild.BuildMakersWindows`.

## Co zmienić przy kolejnej rasie

**Zasady** (`Assets/Scripts`)

- `Fungi.cs`: `Race`, `Races.Count`, `Races.All` i wyjątki `WarCamps` oraz `Heroic`.
- `Abilities.cs`: sześć perków na końcu `Perk` i górna granica w dwóch miejscach wyboru perku.
- `UnitStats.cs`: profile oddziałów na końcu listy. Numer pierwszego profilu to stała w pliku rasy.
- `Battle.cs`: numery modeli w `Fighter`, własność `Model` i wybór profilu oddziału.
- `RaceTree.cs`, `Economy.cs`: drzewko ulepszeń, `Upgrades` i premie do ataku.
- `Hero.cs`, `Champions.cs`: bohater i jego cena.
- `Powers.cs`: zaklęcie zamku i superbroń.
- `Commander.cs`: ulepszenia, nazwy oddziałów i decyzje komputera.
- `Lands.cs`: kolumna w tabelach zdrowia na mapach.
- `Campaign/Campaign.cs`: `foeEdge`, warunek odblokowania i lista możliwych wrogów.

**Interfejs i dźwięk**

- `Ui/Folk.cs`: wszystkie nazwy i opisy rasy. `Ui/Drawer.cs`, `Ui/UnitPanel.cs`: teksty zależne od rasy.
- `Ui/Screens.cs`: zakładki ras dzielą 560 punktów. Przy sześciu są już ciasne, przy dziesięciu potrzebny jest inny układ.
- `Sound/Sound.cs`, `Sound/BattleEar.cs`, `Art/Audio/sfx.py`, `music.py`, `check.py`. Nowe odgłosy dopisywać na końcu listy.

**Wygląd**

- `View/Battlefield.cs`: `Heights`, wieże, chaty i rysunek rasy.
- `View/Homelands.cs`, `Realm.hlsl` i dwa shadery ziemi: druga maska ma dwa kanały i oba są zajęte. Siódma rasa potrzebuje w niej trzeciego kanału.
- `View/Grove.cs`: kształty drzew. `Editor/HomelandChecks.cs`: lista nazw. `Editor/IconBaker.cs`: ikony wieży i modeli złożonych.
- `Art/Blender/UI/ikony.py`: ikony zaklęcia i superbroni.

**Narzędzia**

- Nowy plik zasad trzeba dopisać do czterech projektów: `Tools/Symulacja`, `Testy`, `Kampania`, `Wyniki`.
- `Tools/Symulacja/Program.cs`: polska nazwa rasy. `BattleChecks.cs`, `ShotRunner.cs`: testy zasad i klikania.
