# Cztery strony 0.0.5

[[00 Projekt gry|Spis treści]] · [[08 Plan rozwoju]] · [[10 Obrona bazy 0.0.4]]

## Mapa Last Stand

| Pozycja | Strona | Otwarcie | Droga gracza |
| --- | --- | --- | --- |
| Lewy dolny róg | Niebiescy | Gracz | Baza |
| Lewy górny róg | Czerwoni | Gospodarka | Lewa |
| Prawy górny róg | Złoci | Wojsko | Środek przez centrum |
| Prawy dolny róg | Zieloni | Technologie | Prawa |

Wszystkie strony walczą ze sobą. Każda ma zamek, wspólne dla swoich trzech linii złoto i technologie oraz trzy osobne koszary. Na starcie każda strona wysyła trzy fale po pięć jednostek. Skład, stan budynku i czas fali liczymy dla każdej linii oddzielnie. Po zniszczeniu koszar obowiązują zasady z 0.0.4.

## Po upadku zamku

- Upadek własnego zamku kończy grę porażką. Zniszczenie ostatniego wrogiego zamku daje zwycięstwo.
- Zlikwidowana strona traci oddziały, pociski, budynki i dochód. Pozostałe strony grają dalej.
- Fale boczne przechodzą przez ruiny sąsiada i kontynuują marsz po obwodzie w dotychczasowym kierunku.
- Środkowe fale czterech stron spotykają się na placu i walczą. Ocalali ruszają na wprost. **Wariant do oceny** po upadku docelowego zamku przechodzą przez jego ruiny i skręcają zgodnie z ruchem wskazówek zegara. Gdy kolejny zakręt prowadziłby do własnej bazy, idą po przekątnej do ostatniego rywala.

## Próba na telefonie

1. W menu wybierz Last Stand. Dotknij Lewej i kup koszary II. Sprawdź, czy tylko z lewej strony do kolejnej fali dołączy ciężki piechur.
2. Wznów bitwę. Przyciskiem Centrum obejrzyj walkę czterech armii. Widok przywraca całą mapę. Kolorowe liczby u góry pokazują zdrowie zamków i przenoszą kamerę do wybranego narożnika.
3. Przy alarmie wybierz Do obrony. Sprawdź zaznaczoną linię. Naprawa koszar i posiłki dotyczą tej linii. Posiłki mają wspólny czas odnowienia dla całej bazy.
4. Po pierwszej eliminacji obserwuj przemarsz przez ruiny. Sprawdź płynność przy 1× i 4× oraz czytelność kolorów po oddaleniu kamery.

Przeciwnicy korzystają z prostych planów wydatków. Wybierają najniższy poziom spośród ocalałych koszar. Bardziej rozbudowaną ocenę zagrożeń planujemy na 0.0.6.

## Pierwsze symulacje

Stałe rozstawienie, domyślne jednostki i ten sam stan początkowy. Niebiescy automatycznie kupowali według wybranego planu bez napraw i posiłków. Trzej rywale korzystali także z obrony. Czas jest liczony według zegara bitwy.

| Niebiescy | Wynik | Czas | Maks. liczba jednostek na mapie | Straty własne / pokonani |
| --- | --- | --- | ---: | --- |
| Bez zakupów | Porażka | 1 min 44 s | 265 | 254 / 136 |
| Gospodarka | Wygrana | 10 min 40 s | 318 | 1824 / 2051 |
| Wojsko | Wygrana | 4 min 18 s | 294 | 620 / 951 |
| Technologie | Porażka | 4 min 47 s | 305 | 873 / 853 |

W każdej próbie mecz się zakończył. Wariant gospodarczy trwał ponad dwa razy dłużej od wojskowego. Przed zmianami cen warto sprawdzić, czy gracz ma jeszcze ciekawe decyzje po wykupieniu ulepszeń. Wyniki pochodzą z symulacji logiki walki, a płynność wymaga osobnego testu na telefonie.
