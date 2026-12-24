# Ulepszenia ludzi

[[00 Projekt gry|Spis treści]] · [[18 Ludzie]] · [[19 Perki ludzi]] · [[09 Ekonomia i rozwój bazy 0.0.3]]

> [!note] Wersja 0.1.7 · 24 grudnia 2026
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

Każde ma 6 poziomów za **100, 175, 275, 400, 550 i 700** złota. Perk dodaje w swojej gałęzi poziomy VII i VIII za 850 i 1000, opis w [[19 Perki ludzi]].

| Ulepszenie | Za poziom | Kogo dotyczy |
| --- | --- | --- |
| Walka wręcz | +2 obrażeń | Piechur i włócznik. Ciężka piechota, rycerz i gryf dostają +3 |
| Walka dystansowa | +2 obrażeń | Łucznik. Kusznik dostaje +3, a wieża +4 |
| Magia | +5 obrażeń | Mag. Kapłan dostaje +4 do ataku i leczenia |
| Pancerz jednostek | +1 pancerza | Wszystkie jednostki |
| Pancerz budynków | −8% otrzymywanych obrażeń i **+10% zdrowia** | Zamek (+280 HP) i koszary (+130 HP) |

**Cecha ludzi:** każde ulepszenie doprowadzone do VI poziomu daje całej armii **+4% obrażeń**. Komplet pięciu to +20%.

**Bohater** nie korzysta z ulepszeń obrażeń ani z tej premii. Jego siła zależy od poziomu: każdy awans daje +60 HP i +6 obrażeń zamiast wcześniejszych +45 i +4. Pancerz jednostek nadal na niego działa. Awans wymaga teraz więcej eliminacji: 20 na drugi poziom i o 12 więcej na każdy następny.

**Start:** 150 złota zamiast 120, żeby od razu dało się kupić koszary II.

Targ dostaje trzeci poziom: 120, 210 i 350 złota za dochód 7, 10 i 14 na sekundę. Trzy poziomy targu, wszystkie koszary, pięć ulepszeń, Posiłki i umiejętności kosztują razem około 18 800 złota, a dodatkowe poziomy z perka do 1850 więcej.

## Posiłki

Każdy poziom dodaje jednego żołnierza do oddziału z panelu Obrona i podnosi jego cenę o 45 złota.

| Poziom | Koszt | Kto dochodzi |
| --- | ---: | --- |
| I | 150 | ciężka piechota |
| II | 250 | mag |
| III | 400 | jeździec gryfa |
| IV, tylko Wojenne Obozy | 550 | ciężka piechota |
| V, tylko Wojenne Obozy | 700 | mag |

## Umiejętności jednostek

Każdy rodzaj żołnierza uczy się **jednej z dwóch** umiejętności za **700 złota**. Wybór jest na cały mecz i działa od następnej fali. Jednostka z perka uczy się tego samego co ta, którą zastępuje.

| Jednostka | Pierwsza | Druga |
| --- | --- | --- |
| Piechurzy | Tarcze: −30% obrażeń od pocisków | Pobór: +1 żołnierz w każdej fali |
| Łucznicy | Kute groty: +5 obrażeń | Długi strzał: +1,5 zasięgu |
| Ciężka piechota | Tarany: podwójne obrażenia budynkom | Kute zbroje: +35% HP |
| Magowie | Wielki wybuch: większy promień | Mróz: trafieni idą o 40% wolniej przez 2 s |
| Jeźdźcy gryfów | Uderzenie z nieba: rani wokół celu | Twarde pióra: +40% HP |

## Zasady przeciw impasowi

- **Pogoń za liderem, 2.–14. minuta.** Gdy jedna strona zarobiła co najmniej 10% więcej niż druga w kolejności, jej żołnierze dają za eliminację 3 razy więcej złota. Lidera pokazuje złoty pasek pod jego zamkiem.
- **Obozy rozstrzygają końcówkę.** Od 10. minuty każdy obóz daje całej armii właściciela +4% ataku. Premia rośnie o 4 punkty co minutę, najwyżej do 24% za obóz.
- **Ochrona na starcie.** Budynki dostają na początku 30% obrażeń. Ochrona znika stopniowo do 10. minuty.
- Podwójne złoto za obronę bazy działa tylko przez pierwsze 5 minut.

## Tempo i kula śnieżna

| Zasada | Dziś | Propozycja |
| --- | ---: | ---: |
| Odstęp fal | 6 s | **10 s** |
| Odstęp po utracie koszar | 10 s | około 17 s |
| Życie zamku / koszar | 1200 / 600 | **2800 / 1300** |
| Złoto za zburzenie koszar / zamku | 60 / 0 | **75 / 200** dla strony, która zada ostatni cios |
| Obóz | 3 złota co 5 s | **2 złota co sekundę** |
| Złoto za zabicie wroga przy własnej bazie | zwykłe | **podwójne** do 5. minuty |
| Wieża przy zamku | brak | **3 najbliższe cele, po 55 obrażeń co sekundę** |

Naprawa za 40 złota przywraca 400 HP zamiast 200. Od 10. minuty (do wersji 0.4.0 od 12.) wieże i naprawy słabną, w połowie 12. minuty wieże przestają strzelać, a naprawa daje 100 HP. Budynki tracą wtedy coraz więcej życia od każdego ciosu. Bez tego dwie silne bazy mogą blokować się bez końca.

## Powrót do gry

Działa tylko w Last Stand, tak samo dla gracza i rywali.

- **Pomoc.** Od 1. minuty strona, która zarobiła mniej niż najbogatsza, dostaje 1 złota na sekundę za każde 5% straty, najwyżej 5. Pasek złota pokazuje wtedy „pomoc”.
- **Pospolite ruszenie.** Po utracie koszar na ich linię wychodzą od razu dwie dodatkowe fale. Raz na linię w meczu.

Odpuszczanie gospodarki się nie opłaca: gracz, który nigdy nie kupił targu, wygrał 3% z 60 meczów mimo pomocy.

## Równi rywale

W 0.1.6 czerwoni wygrywali 64% meczów. Powodem było otwarcie Gospodarka: na każdym miejscu mapy wygrywało 47% meczów, a Wojsko 18% i Technologie 9%. Pozostali rywale za długo odkładali zakup targu. Teraz otwarcie decyduje tylko o pierwszych zakupach, a potem każdy rywal inwestuje też w dochód.

## Wyniki symulacji

Wszystkimi stronami grał komputer, aż został jeden zamek. Lider to strona, która do 10. minuty zebrała i wydała najwięcej złota.

| | 0.1.5 | 0.1.6 | 0.1.7 |
| --- | ---: | ---: | ---: |
| Mecze z zestawami rywali z gry | – | 92 | 88 |
| Mediana długości | 15,8 min | 13,4 min | **15,4 min** |
| 20 minut lub dłużej | 28% | 4% | **2%** |
| Pierwsza strona odpada | – | 8,1 min | **13,2 min** |
| Lider z 10. minuty wygrywa | 56% | 67% | **53%** |
| Czerwoni wygrywają | – | 64% | **23%** |

Wyniki 0.1.5 pochodzą ze 144 meczów z losowymi perkami.

| Gracz, 80–88 meczów | Bez powrotu do gry | 0.1.7 |
| --- | ---: | ---: |
| Traci pierwsze 2 minuty: wygrywa | 12% | **22%** |
| Traci pierwsze 2 minuty: odpada przed 10. minutą | 36% | **10%** |
| Gra lepiej, +3 złota na sekundę: wygrywa | 61% | **52%** |

## Na później

- **Szkoły obrażeń i pancerza.** Kod ma już miejsce na typy, ale wszystkie jednostki używają jednego. Wracamy do tego, gdy będzie wiadomo, co wymaga balansu.

## Wpływ na perki

- Kusznicy są słabsi przeciw pojedynczym gryfom, bo ich atak jest wolniejszy.
- Zakon i Kapłani zmieniają jednostki z koszar II i III, więc droższe koszary opóźniają ich pełną siłę.
- Ulepszenie Magia wzmacnia też Kapłanów: +4 do ataku i leczenia za poziom.
