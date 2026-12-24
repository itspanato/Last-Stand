# Demony

[[00 Projekt gry|Spis treści]] · [[19 Perki ludzi|Perki ludzi]] · [[22 Lud Grzybni|Lud Grzybni]]

> [!note] Czwarta rasa · 24 grudnia 2026
> Gałąź `feature/rasa-demonow`, połączona z `feature/trzecia-rasa` w jedną wersję z czterema rasami. Pomysł rasy jest Piotra. Liczby i drobne decyzje poniżej są propozycjami do oceny po graniu.

## Pomysł

Demony biją najmocniej ze wszystkich i żyją z łupów. Kto dobrze zacznie, ten się rozpędza. Ceną są słabsze mury, mały stały dochód i portal, z którego własny demon może zerwać się z pęt.

- Za zabitych dostają **dwa razy więcej złota**, a za zburzone budynki o połowę więcej. Stały dochód mają o 1 mniejszy.
- Zamek i koszary mają mniej zdrowia niż u ludzi (2200 i 1000). Nie ma wieży.

## Portal

Stoi za zamkiem, w miejscu wieży. Co 30 s wychodzi z niego demon i idzie na zagrożoną linię, a bez zagrożenia na kolejne linie po kolei.

- Każdy poziom portalu daje demonom +20% siły, ale też **+4% ryzyka**. Ryzyko zaczyna się od 12%.
- 3 s przed wyjściem niespętanego demona portal świeci na czerwono, a na ekranie pojawia się ostrzeżenie.
- Niespętany demon atakuje zamek właściciela. Ma czerwony krąg i wypala się po 15 s.
- Licznik na ekranie bitwy pokazuje czas do następnego demona i ryzyko.

## Spaczona ziemia

Wokół zamku ziemia parzy wrogą piechotę: 7 HP na sekundę i +3 za każdy poziom murów. Omija pancerz, nie dosięga latających. Pod koniec długiego meczu stygnie, tak jak u innych ras męczą się wieże.

## Budynki

| Budynek | Czym jest | Jak się rozwija |
| --- | --- | --- |
| Zamek | ludzka głowa wychodząca z ziemi | puste usta i oczy, ogień w ustach, ogień w oczach, na końcu ognisty znak nad głową |
| Koszary | dłoń wyciągnięta prosto w górę | z każdym poziomem bardziej skręcona i ciemniejsza |

Znak to na razie **rogata korona z okiem**. Jest osobnym modelem `Znak-Demony`, więc łatwo go podmienić.

## Wojsko

| Koszary | Oddział | Umiejętności do wyboru |
| --- | --- | --- |
| I | Chochliki | Szał albo Rój |
| I | Podpalacze | Ogniste kule albo Podpalenie |
| II | Rogacz | Taran albo Krwiopijca |
| III | Czarnoksiężnik | Wielki wybuch albo Klątwa |
| IV | Gargulec | Uderzenie z nieba albo Kamienne kolce |

**Furia** to jedno ulepszenie ataku dla wszystkich oprócz magów. Kosztuje od 150 do 1500 złota, więcej niż broń u innych ras.

## Azar i Nerga

Azar walczy wręcz, Nerga strzela. Każde kosztuje 75 złota, a powrót 40.

- **Blisko siebie** (6 m): oboje biją o 25% mocniej i dostają o 25% mniej obrażeń.
- **Daleko od siebie:** Nerga leczy Azara co 6 s o 20% zdrowia, a Azar daje jej +40% ataku.

## Perki

| Perk | Skutek |
| --- | --- |
| Przywoływacz | Zastępuje czarnoksiężnika i bije słabiej. Demony są zawsze spętane, silniejsze i wychodzą co 19 s |
| Dzikie Wrota | Demon co 20 s i o 80% silniejszy, ale ryzyko większe o 5% |
| Żniwa Dusz | Każde 55 dusz zabitych wrogów wypuszcza dodatkowego, spętanego demona |
| Krwawy Pakt | Wszystko tańsze o 22%, ale każde ulepszenie zabiera zamkowi 8% zdrowia (nie poniżej 10%) |
| Bliźniacza Więź | Premie „blisko” i „daleko” działają naraz, z 90% siły. Bohaterowie zaczynają od poziomu 3, rosną do 11 |
| Pełzające Spaczenie | Spaczona ziemia leży też przy własnych koszarach, a po zburzeniu wrogich zajmuje drogę do nich |

## Rywale

Na mapie czterech stron gra każda z czterech ras po razie, a miejsca rywali co mecz się przesuwają. W pojedynku rywal na zmianę ma inną rasę i tę samą co gracz.

## Pomiary

Komputer grał sam ze sobą 360 meczów na czterech stronach (równy wynik to 25%):

- demony wygrywały 24%: tak samo przeciw ludziom, przeciw grzybom i przy trzech rasach naraz,
- mecz trwał zwykle 16–18 minut, a mniej więcej co piąty ponad 20 minut. To dłużej niż cel 12–15, ale mecze samych ludzi też trwają 15 minut,
- najmocniejsze perki to Krwawy Pakt (31%), Spaczenie (30%) i Żniwa (28%), najsłabsze Przywoływacz (17%) i Dzikie Wrota (18%), z błędem około 5%,
- demony rozpędzają się wcześnie: po 5 minutach prowadzą częściej niż inni, ale taki lider wygrywa tylko w około 4 meczach na 10,
- wsparcie dla słabszych (do 5 złota/s) lekko hamuje rozpęd. Bez niego mecze trzech ras były o niewiele krótsze (15,8 zamiast 16,0 minuty), a wynik demonów prawie ten sam.

Mecze samych ludzi oraz ludzi z grzybami dają dokładnie te same wyniki co przed dodaniem demonów.

## Gdzie co jest

- Zasady: `Assets/Scripts/Demons.cs`, koszty w `RaceTree.cs`, liczby jednostek w `UnitStats.cs`.
- Teksty: `Assets/Scripts/Ui/Folk.cs`. Efekty na mapie: `Hell` w `Assets/Scripts/View/Battlefield.cs`.
- Modele: `Art/Blender/Demony/jednostki.py` i `budynki.py`.
- Zdjęcia i test klikania: `Shots.Player`, potem gra z `-rasa demony -only demony` albo `-only klik`.
- Numery demonów: rasa 3, perki 19–24, modele 31–39, profile od `Battle.DemonStats`.
