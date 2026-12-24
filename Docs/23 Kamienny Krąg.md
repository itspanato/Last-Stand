# Kamienny Krąg

[[00 Projekt gry|Spis treści]] · [[22 Lud Grzybni|Lud Grzybni]] · [[20 Ulepszenia ludzi|Ulepszenia ludzi]]

> [!note] Propozycja trzeciej rasy · 24 grudnia 2026
> Wersja 0.4.0, gałąź `feature/trzecia-rasa`, oparta na 0.3.0 i na nowych budynkach grzybów. Decyzje poniżej są propozycjami do oceny po graniu.

## Pomysł

Ludzie wygrywają szykiem, grzyby miejscem walki, a krąg **skupieniem**. Każdy żołnierz niesie runę. Jej aura wzmacnia sąsiadów, a te same aury układają się w warstwy. Pojedynczy kamień jest słaby, a zwarta grupa bardzo mocna.

- Żołnierz nie wzmacnia sam siebie.
- Warstw jednej aury może być najwyżej 3. Runa Głębi podnosi ten limit do 6.
- Aura sięga na 3 pola. Runa Zasięgu dodaje po 0,4.
- Bramy, obozy i bohater dają warstwy ponad limit.

| Aura | Kto ją niesie | Jedna warstwa na początku | Każdy poziom runy |
| --- | --- | --- | --- |
| atak | Okruch | +3,5% ataku | +1,5% |
| pancerz | Głaz | +0,6 pancerza | +0,2 |
| tempo | Miotacz | +3% tempa ciosów | +1% |
| życie | Runiarz | +0,67 HP/s | +0,33 HP/s |

Latająca Kometa niesie wszystkie cztery aury naraz. Pancerz i leczenie po zsumowaniu warstw są zaokrąglane do całych punktów.

## Budynki

Nie ma tu murów, drzwi ani dachów. Zamek i koszary to otwarte kręgi ciemnych głazów, nad którymi wisi obracający się kryształ w barwie strony. Z poziomem krąg rośnie i przybywa lewitujących płyt.

- **Koszary** wypuszczają dwie fale naraz, ale dwa razy rzadziej: co 20 s zamiast 10.
- **Stojące koszary** ładują własne wojsko, które przechodzi obok: 1 lub 2 warstwy każdej aury na 12 s.
- **Zamek** nie ma łuczników. Co 4 s wysyła falę, która rani i spowalnia wszystkich wrogów w promieniu 9.
- **Każde stojące koszary** zmniejszają obrażenia zamku o 5%.

## Wojsko

| Koszary | Oddział | Umiejętności (można mieć obie) |
| --- | --- | --- |
| I | 3 Okruchy | Granit (+30% HP), Ostre krawędzie (+25% ataku) |
| I | 2 Miotacze | Odłamki (obszar), Długi rzut (+1,2 zasięgu) |
| II | Głaz | Echo opoki (+1 warstwa pancerza), Taran (podwójnie w budynki) |
| III | Runiarz | Pieśń życia (+1 warstwa leczenia, szersza aura), Mróz |
| IV | Kometa | Deszcz skał (obszar), Żelazny rdzeń (+40% HP) |

**Serce Kręgu** to nowy typ bohatera: wspiera zamiast walczyć w pojedynkę. Nie wybiera celu, tylko falą rani wszystkich wokół siebie, a sąsiadom daje warstwy ponad limit.

## Ulepszenia

Krąg ma dziewięć technologii zamiast sześciu. Prawie wszystkie kosztują mniej, ale jest ich więcej, niż zwykle da się kupić w jednym meczu.

| Ulepszenie | Poziomy | Ceny |
| --- | --- | --- |
| Runy Gniewu, Opoki, Pędu i Życia, Pancerz, Mury | 4 | 90, 150, 220, 300 |
| Runa Głębi, Runa Zasięgu | 3 | 150, 275, 425 |
| Większe posiłki | 3 | jak u ludzi |
| Umiejętność oddziału | 2 | po 400, można kupić obie |

Dla porównania ludzie płacą 100, 175, 275, 400, 550 i 700 za sześć poziomów, a umiejętność kosztuje 700 i można mieć tylko jedną. Perk odblokowuje w swojej runie poziomy V i VI (390 i 480). Każda technologia doprowadzona do końca daje całej armii 2% ataku.

Liczbę i ceny ulepszeń każdej rasy opisuje jedna tabela w `RaceTree.cs`. Panele i komputer czytają ją same, więc nowa rasa nie wymaga zmian w interfejsie.

## Perki

| Perk | Skutek |
| --- | --- |
| Chodzące Dolmeny | Dolmen zamiast głazu, od pierwszej fali. Podwójna, szersza aura pancerza |
| Rezonatory | Rezonator zamiast miotacza. Bije mocniej za każde 2 warstwy, które ma na sobie |
| Gasiciele | Gasiciel zamiast runiarza. Wrogowie obok mają −10% ataku, do 4 warstw |
| Magnetyty | 2 magnetyty zamiast 3 okruchów. Po śmierci zostawiają aurę ataku na 8 s |
| Święte Menhiry | Obóz daje 3 złota, a kolejne obozy dodają całej armii warstwę: życie, atak, pancerz, tempo |
| Serce Kręgu | Limit warstw +1. Bohater do poziomu 11, szerszy krąg i więcej warstw |

## Rywale

Na mapie czterech stron gra każda rasa, a czwarte miejsce bierze co mecz inna. W pojedynku rywale trzech ras zmieniają się po kolei. Swobodne testy zostały przy ludziach.

## Inspiracja

Z Survival Chaos pochodzą tylko ogólne zasady: rasy różnią się liczbą i ceną ulepszeń, a w jednym meczu nie da się kupić wszystkiego. Nazwy, wygląd i liczby są własne.

## Pomiary

Komputer grał sam ze sobą 180 meczów, w których była każda z trzech ras, a czwarte miejsce brała kolejna (równy wynik to 25%):

- ludzie wygrywali 29% ±3, grzyby 23% ±3, krąg 23% ±3,
- mecz trwał zwykle 16,6 minuty, a co dziesiąty ponad 19,6 minuty, czyli dłużej niż zakładane 12–15,
- perki kręgu wygrywały od 18% (Dolmeny) do 32% (Magnetyty), przy niepewności ±7.

Mecze samych ludzi dają dokładnie te same wyniki co w 0.3.0. Przy łączeniu z nowymi budynkami grzybów ich wojsko dostało około 3% HP, bo w meczach trzech ras przegrywało częściej od pozostałych.

Symulator: `dotnet run -c Release -- 72 trzy 3` w `Tools/Symulacja`. Są też tryby `kamienie`, `kamienie-ludzie` i `kamienie-grzyby`.

## Gdzie co jest

- Zasady aur, fal zamku i bohatera: `Assets/Scripts/Stones.cs`, liczby jednostek w `UnitStats.cs`.
- Ulepszenia wszystkich ras: `Assets/Scripts/RaceTree.cs`.
- Nazwy i opisy: `Assets/Scripts/Ui/Folk.cs`.
- Modele: `Art/Blender/Krag/budynki.py` i `jednostki.py`.
- Zdjęcia: gra z definicją `LASTSTAND_SHOTS` i `-rasa kamienie`.
