# Ulepszenia ludzi

[[00 Projekt gry|Spis treści]] · [[18 Ludzie]] · [[19 Perki ludzi]] · [[09 Ekonomia i rozwój bazy 0.0.3]]

> [!note] Wersja 0.1.5 · 23 grudnia 2026
> Zasady z tej notatki są na gałęzi `feature/perki-ludzi`. Liczby są startowe, do prób na telefonie.

## Cel

Ludzie mają być średni przez większość meczu i najsilniejsi z kompletem ulepszeń. Mecz ma trwać **12–15 minut**, a jedna przegrana walka nie powinna go rozstrzygać.

## Koszary, osobno na każdej linii

| Poziom | Koszt | Co wychodzi w fali |
| --- | ---: | --- |
| I | start | 3 piechurów, 2 łuczników |
| II | 150 | + ciężka piechota |
| III | 300 | + mag |
| IV | 500 | + **jeździec gryfa** |

**Jeździec gryfa:** 260 HP, 32 obrażenia co 1,3 s, szybkość 2,6. Atakuje z bliska każdy cel. Trafiają go tylko łucznicy, magowie, bohater, inne gryfy i wieża. Nie przejmuje obozów.

## Pięć ulepszeń dla całej armii

Każde ma 5 poziomów. Kolejne poziomy kosztują **100, 175, 275, 400 i 550** złota.

| Ulepszenie | Za poziom | Kogo dotyczy |
| --- | --- | --- |
| Walka wręcz | +2 obrażeń | Piechur, ciężka piechota, gryf |
| Walka dystansowa | +2 obrażeń | Łucznik i kusznik. Wieża dostaje +4 |
| Magia | +5 obrażeń | Mag. Kapłan dostaje +3 do ataku i leczenia |
| Pancerz jednostek | +1 pancerza | Wszystkie jednostki |
| Pancerz budynków | −10% otrzymywanych obrażeń i **+10% zdrowia** | Zamek (+240 HP) i koszary (+120 HP) |

**Cecha ludzi:** każde ulepszenie doprowadzone do V poziomu daje całej armii **+4% obrażeń**. Komplet pięciu to +20%.

**Bohater** nie korzysta z ulepszeń obrażeń ani z tej premii. Jego siła zależy od poziomu: każdy awans daje +60 HP i +6 obrażeń zamiast wcześniejszych +45 i +4. Pancerz jednostek nadal na niego działa.

**Start:** 150 złota zamiast 120, żeby od razu dało się kupić koszary II.

Targ dostaje trzeci poziom: 120, 210 i 350 złota za dochód 7, 10 i 14 na sekundę. Wszystko razem kosztuje około 11 000 złota zamiast dzisiejszych 1470.

## Tempo i kula śnieżna

| Zasada | Dziś | Propozycja |
| --- | ---: | ---: |
| Odstęp fal | 6 s | **10 s** |
| Odstęp po utracie koszar | 10 s | około 17 s |
| Życie zamku / koszar | 1200 / 600 | **2400 / 1200** |
| Złoto za zburzenie koszar / zamku | 60 / 0 | **75 / 200** dla strony, która zada ostatni cios |
| Obóz | 3 złota co 5 s | **2 złota co sekundę** |
| Złoto za zabicie wroga przy własnej bazie | zwykłe | **podwójne** |
| Wieża przy zamku | brak | **3 najbliższe cele, po 40 obrażeń co sekundę** |

Naprawa za 40 złota przywraca 400 HP zamiast 200. Od 12. minuty wieże słabną i w 15. minucie przestają strzelać, a budynki tracą coraz więcej życia od każdego ciosu. Bez tego dwie silne bazy mogą blokować się bez końca.

## Wyniki symulacji

Wszystkimi stronami grał komputer. Czas liczy się do wygranej lub utraty zamku gracza.

| Wersja 0.1.3, 48 meczów | Wynik |
| --- | ---: |
| Mediana | **13 min** |
| Między 8. a 18. minutą | 31 z 48 |
| Krócej niż 8 minut | 7 z 48 |
| 20 minut lub dłużej | 8 z 48, jeden doszedł do limitu 40 min |
| Wygrane niebieskich | 13 z 48 |

Wcześniejsza próba na innych liczbach pokazała, że same rzadsze fale (10 zamiast 6 s) wydłużają mecz z 5,5 do 10,8 minuty. Bez wieży mecz trwał poniżej 7 minut.

## Na później

- **Szkoły obrażeń i pancerza.** Kod ma już miejsce na typy, ale wszystkie jednostki używają jednego. Wracamy do tego, gdy będzie wiadomo, co wymaga balansu.

## Wpływ na perki

- Kusznicy są słabsi przeciw pojedynczym gryfom, bo ich atak jest wolniejszy.
- Zakon i Kapłani zmieniają jednostki z koszar II i III, więc droższe koszary opóźniają ich pełną siłę.
- Ulepszenie Magia wzmacnia też Kapłanów: +3 do ataku i leczenia za poziom.
