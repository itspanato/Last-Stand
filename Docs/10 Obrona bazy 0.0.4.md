# Obrona bazy 0.0.4

[[00 Projekt gry|Spis treści]] · [[08 Plan rozwoju]] · [[09 Ekonomia i rozwój bazy 0.0.3]]

## Przebieg oblężenia

W meczu z ekonomią przeciwnik najpierw niszczy koszary (600 HP), następnie atakuje zamek (1200 HP). Pierwsza strona, która straci zamek, przegrywa. Swobodny tryb testowy zachowuje poprzednie zasady.

Jednostki w bazie, także te z nowej fali, dają pierwszeństwo wrogom w jej obrębie. Po odparciu ataku wracają do marszu. Przy jednej linii nie sprawdzimy jeszcze pomocy między frontami.

Zniszczenie koszar daje napastnikowi jednorazowo 60 złota. Pozostają ruiny. Nie można już naprawiać ani ulepszać koszar. Czas między falami rośnie z 6 do 10 sekund, a czas już odliczony zostaje zachowany. Skład i premie pozostają bez zmian. Rywal ma własny licznik.

## Panel Obrona

| Akcja | Koszt | Efekt | Ponowne użycie |
| --- | ---: | --- | ---: |
| Naprawa zamku | 40 | do +200 HP | 12 s |
| Naprawa koszar | 40 | do +200 HP | 12 s |
| Posiłki | 75 | 2 piechurów i łucznik | 18 s |

Ceny i czasy są robocze. Każda akcja ma własny licznik czasu bitwy. Posiłki korzystają z technologii, wymagają trzech wolnych miejsc i nie przesuwają regularnej fali. Można je kupić również przed atakiem. Komputer sprawdza potrzeby obronne co sekundę. Naprawia budynki po stracie co najmniej 200 HP i kupuje posiłki przy zagrożeniu. Obowiązują go te same koszty i limity.

## Test na telefonie

Wybierz Wojsko jako otwarcie rywala. Wznów bez zakupów. Po około 38 sekundach przy tempie 1× powinien pojawić się alarm. Dotknij „Do obrony”, zatrzymaj bitwę, kup posiłki i sprawdź stan koszar. Po utracie 200 HP napraw je. Porównaj z próbą bez interwencji. Przycisk Widok przywraca kadr całej mapy.

## Pierwsze symulacje

Czas w sekundach od startu przeciw otwarciu wojskowemu. W ostatniej kolumnie obrońca kupował posiłki przy zagrożeniu i naprawiał ubytki od 200 HP w pierwszej możliwej chwili.

| Otwarcie gracza | Pierwszy alarm | Utrata koszar bez interwencji | Koniec bez interwencji | Koniec z obroną |
| --- | ---: | ---: | ---: | ---: |
| Bez rozwoju | 38,0 | 53,3 | 58,3 | 67,4 |
| Gospodarka | 89,7 | 97,6 | 103,7 | 106,3 |
| Technologie | 67,4 | 93,8 | 97,2 | 100,0 |

W tych trzech próbach obrona opóźniała przegraną o 2,6–9,1 s. Przy otwarciu gospodarczym i tempie 4× od pierwszego alarmu do utraty koszar bez reakcji mijają około 2 sekundy rzeczywiste. Do oceny podczas testów pozostaje czytelność alarmu i przydatność posiłków.
