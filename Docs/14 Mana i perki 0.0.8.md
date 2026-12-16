# Mana i perki 0.0.8

[[00 Projekt gry|Spis treści]] · [[08 Plan rozwoju]] · [[01 Bitwa i Last Stand]]

## Wybór na starcie

W Last Stand i pojedynku po wybraniu trybu dotknij nazwy jednego perka. Mecz pozostaje na pauzie. Perk działa do końca bitwy, obejmuje pierwszą falę i późniejsze posiłki. Po restarcie wybierasz od nowa. Swobodne testy pozostają bez perków i zaklęć.

| Perk | Efekt | Domyślny profil rywala |
| --- | --- | --- |
| Źródło | 3 zamiast 2 many dowódcy na sekundę | Gospodarka |
| Warta | +1 do pancerza piechurów i ciężkiej piechoty | Wojsko |
| Strzelcy | +2 do ataku łuczników | Technologie |

## Zaklęcia dowódcy

Robocza mechanika meczowa. Każda strona zaczyna z 60 jednostkami many. Limit wynosi 100. Wszystkie linie korzystają z jednej puli. Czas odnowienia jest wspólny dla linii, osobny dla każdego zaklęcia. Pauza zatrzymuje regenerację i odliczanie.

| Zaklęcie | Koszt | Odnowienie | Efekt |
| --- | ---: | ---: | --- |
| Okrzyk | 40 | 12 s | +5 do ataku przez 8 s |
| Leczenie | 50 | 15 s | Do 40 HP każdemu rannemu, bez przekroczenia maksimum |

Wybierz linię i otwórz panel Mana. Liczba celów dotyczy żywych oddziałów przypisanych do tej linii, również Strażnika. Zaklęcie nie obejmuje budynków ani kolejnych fal. Przy braku celów nie tracisz many. Okrzyk nie zmienia pocisków już w locie. Złoty okrąg sygnalizuje wzmocnienie, zielony krzyż leczenie.

Rywal co sekundę rozważa leczenie na linii, na której może przywrócić łącznie przynajmniej 60 HP. W drugiej kolejności rozważa okrzyk dla co najmniej trzech atakujących jednostek. Panel AI pokazuje perk, pozostałą manę i ostatnie zaklęcie.

## Zdolności jednostek

- **Wybuch maga.** Mag ma własne 30 many i odzyskuje 3 na sekundę. Przy pełnej puli automatycznie wydaje ją na kolejny pocisk przeciw jednostce. Większy fioletowy pocisk zadaje dodatkowe 15 obrażeń w zwykłym obszarze rażenia. Atak na budynek nie zużywa many.
- **Hart ciężkiej piechoty.** Przy połowie zdrowia lub poniżej jednostka zyskuje 2 punkty pancerza i niebieską obwódkę. Leczenie powyżej progu wyłącza efekt. Bonus dodaje się do Warty i technologii.

## Próby

Na telefonie sprawdź, czy po zmianie linii widać właściwą liczbę celów. Rzuć okrzyk przed walką w centrum i porównaj efekt z leczeniem po pierwszym starciu. Na pauzie sprawdź kartę maga i ciężkiego piechura.

W symulacjach niebiescy korzystali z wojskowego planu zakupów i automatycznego rzucania zaklęć. Profile, mapa i rozstawienie były stałe. Po jednej próbie dla każdej pary. Wynik z perspektywy niebieskich.

| Perk | Pojedynki wygrane | Last Stand | Rzucone zaklęcia w Last Stand |
| --- | --- | --- | ---: |
| Źródło | 3 z 3 | Wygrana po 4 min 27 s | 21 |
| Warta | 2 z 3 | Porażka po 5 min 29 s | 17 |
| Strzelcy | 3 z 3 | Wygrana po 6 min 12 s | 19 |

Wszystkie 12 prób się zakończyło. Przed zmianami balansu warto sprawdzić inne profile zakupów i ręczne używanie zaklęć. Wartości są robocze.
