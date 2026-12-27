# Projekt gry

**Dokument projektowy (GDD) · wersja robocza 0.1 · 16 grudnia 2026**

Gracz dowodzi armią, która sama maszeruje i walczy. Obserwuje, na których liniach zyskuje przewagę, i decyduje, gdzie wydać ograniczone zasoby. Może ratować zagrożone koszary, wzmocnić natarcie na innym froncie albo zainwestować w dochód, który przyda się za kilka fal.

Gra ma dwa niezależne tryby. W kampanii gracz rozwija ulubione rasy przez wiele bitew. W Last Stand każdy zaczyna mecz bez premii za wcześniejszą grę.

**Last Stand** to robocza nazwa trybu klasycznego. Tytuł całej gry pozostaje otwarty.

## Spis treści

| Notatka | Co w niej znajdziesz |
| --- | --- |
| [[01 Bitwa i Last Stand]] | Decyzje gracza, linie, koszary, perki i warunki rywalizacji |
| [[02 Kampania]] | Mapa, cele misji, ukryte ścieżki, czas i prestiż |
| [[03 Rasy i rozwój armii]] | Złoto, talenty, błogosławieństwa i odblokowywanie ras |
| [[04 Reklamy i druga szansa]] | Zasady monetyzacji i pomysł cofania bitwy |
| [[05 Otwarte decyzje]] | Pytania do kolejnych rozmów i testów |
| [[06 Kierunek graficzny]] | Pierwsza plansza i sylwetki czterech ras |
| [[07 Kamera i trzy fronty]] | Widok bitwy i sterowanie na telefonie |
| [[08 Plan rozwoju]] | Etapy produkcji i kryteria zatwierdzenia fundamentów |
| [[09 Ekonomia i rozwój bazy 0.0.3]] | Zakupy i testy pierwszego meczu z ekonomią |
| [[10 Obrona bazy 0.0.4]] | Naprawy, posiłki, skutki utraty koszar i test alarmu |
| [[11 Cztery strony 0.0.5]] | Mapa, sterowanie, centrum i trasy po eliminacji |
| [[12 Decyzje rywali 0.0.6]] | Priorytety zakupów, obrona frontów i podgląd AI |
| [[13 Bohaterowie 0.0.7]] | Strażnik, awanse i ponowne przywołanie |
| [[14 Mana i perki 0.0.8]] | Perki startowe, zaklęcia na linii i zdolności jednostek |
| [[15 Obozy i balans 0.0.9]] | Przejmowanie obozów, wyniki i testy całego meczu |
| [[16 Pełny mecz 0.1.0]] | Minimapa, przerwy w grze, rewanż i pomiary wydajności |
| [[17 Art Bible]] | Styl frakcji, paleta, proporcje i pierwsze modele ludzi w 3D |
| [[18 Ludzie]] | Opis ludzi |
| [[22 Lud Grzybni]] | Druga rasa: zarodniki, wojsko, perki i pomiary siły |
| [[23 Kamienny Krąg]] | Trzecia rasa: nakładające się aury, runy, perki i pomiary siły |
| [[24 Demony]] | Czwarta rasa: portal, spaczona ziemia, para bohaterów, perki i pomiary siły |
| [[25 Pięć mechanik 0.6.0]] | Zaklęcie zamku, superbroń, potwór w środku, drugi perk, rozkazy bohatera i balans |
| [[26 Nieumarli]] | Piąta rasa: dzwon katedry, kości poległych, dzwonnik, perki i pomiary siły |
| [[44 Bogoroby]] | Szósta rasa: prototyp boga z części, pobór, lekcje z porażek, perki i pomiary siły |
| [[47 Paladyni Świtu i Księżycowe Elfy]] | Rasy jedenasta i dwunasta według opisu Piotra, zmiany po balansie |
| [[48 Rój]] | Siódma rasa: śluz, wylęgarnie, mutacje i perki |
| [[49 Sieć]] | Ósma rasa: łączenie maszyn, rdzenie i perki |
| [[50 Łowcy Głów]] | Dziewiąta rasa: trofea, zwierzyna i perki |
| [[51 Bezcieleśni]] | Dziesiąta rasa: dusze, koszmary, Prastary i perki |
| [[52 Balans dwunastu ras]] | Wyniki na siedmiu mapach i miejsca z liczbami |
| [[53 Wersja 0.13.0]] | Co łączy, jakie są paczki |
| [[61 Wersja 0.14.1]] | Wersja główna: system tłumaczeń i łatwiejsze Rozdarcie na drabinie |
| [[58 Wersja 0.14.0]] | Poprzednia wersja główna: drabina, Śnieżyca, klasyczne Rozdroże i prostsze menu |
| [[60 Tłumaczenie gry]] | Języki: jak tłumaczyć po kawałku, polecenia i zapis |
| [[54 Wersja 0.13.1]] | Poprzednia wersja główna: bez pierwszej kampanii, wszystkie rasy otwarte |
| [[39 Przed premierą]] | Lista rzeczy do zrobienia przed publikacją w Google Play |
| [[40 Rozdarcie]] | Mapa z trzęsieniami ziemi i krótszym meczem |
| [[57 Śnieżyca]] | Mapa, na której zamieć ukrywa wrogów i ich budynki |
| [[27 Poziomy trudności]] | Średni i zaawansowany komputer: zasada, wybór i pomiary |
| [[55 Drabina trudności]] | Dziesięć stopni wspólnych dla wszystkich ras: losowa mapa, karty ras, zasady, nagrody i pomiary |
| [[28 Krainy ras i wygląd ludzi]] | Warianty otoczenia baz i propozycja oprawy ludzi |
| [[31 Tryb fabularny]] | Pierwsza kampania, usunięta w 0.13.1: misje, zegar, odrodzenie, talenty i miejsca do zmian |
| [[41 Chwała i sklep]] | Waluta gracza: nagrody za mecz, premie, odblokowywanie ras i miejsca do zmian |

## Najważniejsze ustalenia

| Obszar | Kampania fabularna | Last Stand |
| --- | --- | --- |
| Cel | Pokonać głównego antagonistę | Wyeliminować pozostałe strony konfliktu |
| Układ bitwy | Zależy od misji | Cztery strony, każda ma trzy linie i trzy koszary |
| Rozwój | Osobny postęp każdej rasy | Ulepszenia obowiązują w danym meczu |
| Zasoby | Złoto wspólne dla ras, punkty talentów osobne | Własna ekonomia meczu |
| Specjalne zdolności | Talenty jednostek i błogosławieństwa ras | Wybór perka na początku meczu |
| Odblokowania | Część ras zdobywana tylko w kampanii | Część ras zdobywana tylko w Last Stand |

Cztery rasy dostępne na starcie to **elfy, ludzie, orkowie i nieumarli**.

## Platforma i produkcja

Pierwszą platformą jest **Android**, a planowanym miejscem publikacji **Google Play**. Grę tworzymy w Unity, kod w C#, a modele i animacje możemy przygotowywać w Blenderze. W prototypie testujemy poziomy ekran i przesuwaną kamerę izometryczną. Docelowy wygląd i sterowanie ocenimy w etapie 0.1.X.

## Jak czytać i poprawiać dokument

Główna treść opisuje ustalenia. Fragmenty oznaczone jako **propozycja** lub **przykład** można zmienić albo odrzucić. [[05 Otwarte decyzje]] zbierają pytania do rozstrzygnięcia. Liczby z przykładów nie wyznaczają balansu gry.
