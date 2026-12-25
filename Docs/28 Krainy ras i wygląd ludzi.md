# Krainy ras i propozycja wyglądu ludzi

[[00 Projekt gry|Spis treści]] · [[21 Mapa i interfejs 0.2.0|Edycja mapy]] · [[24 Demony|Spaczenie]]

> [!note] Wersja 0.8.0 · 25 grudnia 2026
> Krainy czterech ras zaprojektował Codex w kopii 0.6.0. Tu są przeniesione na 0.7.1 bez zmian zasad gry, a kraina [[26 Nieumarli|Nieumarłych]] doszła przy przenoszeniu. Piąta rasa nie mieści się w kanałach RGBA maski, więc ma osobną teksturę `_Realm5`.

## Co zmienia się w meczu

Wybór rasy zmienia wygląd terenu przy jej zamku, również po zamianie miejsc rywali. Ten sam zakręt rzeki może płynąć między suchymi konarami albo pod wielkimi kapeluszami. Środkowy plac, jego posągi i główny most pojedynku pozostają neutralne. Drogi, brzegi, miejsca budynków, obozy i zasady walki są wspólne.

| Rasa | Krajobraz | Rzeka |
| --- | --- | --- |
| Ludzie | Ciepły trakt, łąka z płowymi kępkami, dęby i świerki | Zielonkawy turkus z jasną pianą |
| Lud Grzybni | Mech, torf, nitki grzybni i kępy wielkich grzybów | Zielony nurt, limonkowe płycizny |
| Kamienny Krąg | Chłodny łupek, skalne uskoki, kryształy i sosny | Lodowy błękit i białe brzegi |
| Demony | Popiół, spękana glina, suche pnie ze śladami żaru | Ciemna czerwień, rdzawa piana |
| Nieumarli | Zeschła trawa, blada droga, martwe wierzby i świerki z nagrobkami | Mętny, ciemny nurt z bladą pianą |

Krajobraz zostaje po utracie zamku. Tylko czynne spaczenie przy zamku demonów ma pomarańczową linię zasięgu. Po zniszczeniu zamku linia i aktywne spaczenie wokół niego znikają. Osobne plamy z perka zachowują swoje działanie.

## Propozycja dla ludzi

![Koncepcja wyglądu ludzi](Ludzie-HD-koncepcja.png)

*Ilustracja koncepcyjna wykonana wbudowanym generatorem obrazów. Modele ludzi w grze pozostały dotychczasowe.*

Proponowany styl to ręcznie malowana miniatura. Przy oddalonej kamerze najważniejsze są duże niebieskie połacie dachu, ciepły mur, jasne otoki hełmów i podkowa. Elementy niebieskie przyjmą w meczu kolor drużyny.

1. **Zamek i koszary II.** Cztery szerokie rzędy łupku na dachu, rozjaśnione krawędzie, cień pod okapem i w głębi bramy. Większe bloki wapienia na narożach, ciemniejszy cokół z mchem. Środek muru pozostaje spokojny.
2. **Piechur i łucznik.** Wyraźny obrys tarczy, liściasty grot, żelazny hełm z ciepłym odbiciem. Łucznika wyróżnia kaptur i łuk, ciężką piechotę pióropusz i szerokie barki. Mosiądz ma wąski jasny blik. Płaszcz ma matowe fałdy.
3. **Światło.** Kierunek światła i rzucanych cieni trzeba ujednolicić. Ciemny punkt styku pod butem i przy cokole przechodzi w miękki cień. Wypalone zacienienie wnęk można zapisać w kolorach wierzchołków. Obrys ograniczyć do dużych brył i elementów, które muszą być czytelne w walce.
4. **Próba na telefonie.** Porównać obecną i nową bazę w identycznym kadrze przy kącie 58° i rozmiarze kamery 13 oraz 5. Sprawdzić rozpoznawanie piechura i łucznika w tłumie i czas klatki w dużej bitwie. Bardziej szczegółowe modele włączać przy zbliżeniu.

Profil mobilny ma już skalę renderowania 1 i MSAA 4×. Pierwszą próbę warto więc zacząć od materiałów, światła i cieniowania. W obecnym shaderze jeden kolor ma trzy stopnie jasności, a cień pod obiektem jest jednolitą elipsą.

## Wersja do sprawdzenia na Androidzie

W Unity wybierz **Last Stand → Build APK krain jako osobną grę**. Paczka trafia do katalogu `../Builds/Krainy`. Gra ma nazwę **Last Stand Krainy** i identyfikator `com.laststand.krainy`, dzięki czemu działa obok zwykłej instalacji i korzysta z osobnych ustawień.

## Jak odtworzyć podglądy

- Gra wczytuje obie mapy z dotychczasowych prefabów. `Homelands.At` wyznacza zasięg krainy i jest wspólne dla modeli oraz maski terenu. `Grove` buduje warianty drzew przy pierwszym użyciu.
- W Unity opcja **Last Stand → Mapa → Sprawdź krainy** sprawdza zamki, koszary, neutralny środek, wodę i podmianę drzew. **Wypiecz detale krain** regeneruje wyłącznie powtarzalną teksturę szczegółów po zmianie jej generatora.
- W trybie wsadowym użyj `-batchmode -executeMethod HomelandChecks.Pictures -shots "<katalog>"` bez `-quit`. Po zapisaniu siedmiu kadrów edytor sam kończy pracę.

> [!note]- Opis użyty do przygotowania koncepcji
> Create a single high-resolution landscape 16:9 art direction proposal for the HUMAN faction of the original mobile 3D strategy game Last Stand. Reference 1 LEFT HALF ONLY shows the current gameplay layout, keep the same compact footprint of one castle with four short corner turrets and a central keep, a single watchtower on the left, barracks to its north, northeast and east on three lanes. Remove HUD and everything from the right panel. Reference 2 shows the recognizable symbols, proportions and equipment to preserve. Upgrade into a premium hand-painted 3D miniature with the warm tactile look of an artisan-made medieval diorama rendered as a crisp game screenshot. One unified view filled edge to edge, fixed orthographic camera high overhead looking down at 58 degrees, no horizon. Castle a little left of center, most imposing silhouette. Depict a small readable squad of charming stout blue human footmen with round horseshoe shields, domed steel helmets and leaf-shaped spearheads, hooded archers with recurved wooden bows, one bulky guard with plume and hammer, and a blue wizard with staff on the near road in the foreground. Preserve strong simple silhouettes with chunky limbs and readable spacing. Broad tiered cobalt blue slate shingles with a lighter painted bevel at edges, ivory limestone rounded blocks warmer on top, smoky shaded recessed mortar, darker stone foundations speckled with moss, oak gate reinforced in dark iron with warm light from narrow windows, worn brushed brass accents and a gold horseshoe over the arch, blue flags catching the same breeze. Afternoon sunlight from upper left, soft cool contact shadows under eaves and boots, subtle occlusion, soft bounced light, controlled value grouping. Muted varied sage and olive meadow around the base, natural clusters of oaks, a wattle fence and wheat sheaves, off-white wildflowers, tiny wheel ruts in the wide pale ochre road and irregular paving stones by the gates. Visually quiet battle lanes. Show high-definition texture painting without visual clutter. Avoid thick black outlines, plastic shine, harsh highlights, neon colors, photorealism, depth blur, text, interface, framing, split screen, watermarks.
