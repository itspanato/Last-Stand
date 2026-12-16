# Obozy i balans 0.0.9

[[00 Projekt gry|Spis treści]] · [[08 Plan rozwoju]] · [[01 Bitwa i Last Stand]]

## Zasady próby

W Last Stand stoją cztery obozy, po jednym przy środku każdej bocznej drogi. Niebiescy mają bezpośredni dostęp do obozu zachodniego z lewej linii i południowego z prawej. Jednostki przechodzą przez krąg na drodze bez zmiany trasy. W pojedynku i swobodnych testach nie ma obozów.

- **Przejęcie.** Ciężki piechur lub Strażnik musi przez 2 sekundy zapewnić swojej stronie wyłączną obecność w kręgu. Kolejna jednostka tej samej strony może podtrzymać postęp. Liczebność nie przyspiesza przejmowania.
- **Spór.** Uprawnione jednostki różnych stron w kręgu zerują postęp przejmowania i zatrzymują dochód. Pozostałe jednostki walczą, lecz nie blokują przejęcia.
- **Dochód.** Właściciel dostaje 3 złota za każde 5 sekund kontroli. Pusty krąg nadal zarabia. Próba odbicia wstrzymuje wypłatę. Nowy właściciel rozpoczyna własne odliczanie. Po eliminacji strony jej obozy stają się neutralne.
- **Oznaczenia.** Biała flaga oznacza obóz neutralny. Kolor flagi wskazuje właściciela, pasek pokazuje postęp przejęcia, a fioletowy krąg sygnalizuje spór.

## Próba na telefonie

1. Wybierz Last Stand, perk i lewe koszary II. Wznów bitwę i wybierz Obozy → Zachód. Obserwuj nadejście ciężkiej piechoty z drugiej fali.
2. Przy alarmie bazowym przycisk obozów zastępuje alarm. Listę nadal można otworzyć dotknięciem namiotu. Sprawdź, czy na pauzie postęp i czas wypłaty stoją w miejscu.
3. Po meczu porównaj zdrowie zamków, eliminacje jednostek, liczbę przejęć i złoto z obozów. Zamkniętą tabelę można ponownie wyświetlić przyciskiem Wyniki. Od nowa rozpoczyna nowy wybór perka.

## Dobór wypłaty

W pierwszej serii niebieskimi kierował profil wojskowy. Każdy z trzech perków sprawdzono raz przy każdej stawce. Pozostałe profile i rozstawienie były stałe.

| Wypłata za 5 s | Źródło | Warta | Strzelcy | Łączny dochód z 4 obozów na sekundę |
| --- | --- | --- | --- | --- |
| 3 złota | 7 min 08 s | 8 min 31 s | 3 min 44 s | 2,4 |
| 5 złota | 3 min 45 s | 4 min 26 s | 3 min 35 s | 4 |

Na start wybraliśmy 3 złota. Jeden obóz zapewnia równowartość 12% początkowego dochodu zamku. Przy czterech obozach bonus wynosi 48%. Warto sprawdzić, czy to wystarczająca zachęta do rozwijania bocznych koszar.

## Decyzje rywali i przebieg pełnego meczu

W kolejnej serii niebiescy rozegrali po jednym meczu dla każdej kombinacji trzech profili zakupów i trzech perków. Pozostałe strony zachowały swoje profile i pozycje. Sprawdziliśmy, czy rywal, który nie ma obozu, powinien wcześniej kupować koszary II przy bocznej drodze.

| Premia w ocenie zakupu koszar II na boku | Mecze z przejęciem obozu przez czerwonych | Wygrane niebieskich |
| --- | ---: | ---: |
| 0 | 1/9 | 6/9 |
| 7 | 2/9 | 5/9 |
| 12 | 5/9 | 4/9 |

W APK wybraliśmy premię 12. Wszystkie strony sterowane przez komputer stosują tę samą regułę. Premia znika po zdobyciu obozu. Nie zmienia kosztu zakupu ani dochodu. W panelu AI taki wybór można rozpoznać po opisie „Walka o obóz”.

### Wyniki przy wybranych parametrach

Wynik z perspektywy niebieskich i czas według zegara bitwy. Kolumny to perki, wiersze to profile zakupów.

| Profil | Źródło | Warta | Strzelcy |
| --- | --- | --- | --- |
| Gospodarka | Wygrana 4 min 10 s | Porażka 3 min 52 s | Wygrana 3 min 48 s |
| Wojsko | Wygrana 4 min 15 s | Porażka 3 min 09 s | Wygrana 8 min 24 s |
| Technologie | Porażka 2 min 01 s | Porażka 3 min 34 s | Porażka 4 min 13 s |

Wszystkie dziewięć symulacji zakończyło się rozstrzygnięciem. Maksymalnie na mapie było równocześnie 335 jednostek. Warta i profil technologiczny przegrały we wszystkich swoich próbach. Pojedyncze rozstawienie nie wystarcza do oceny balansu. W 0.1.0 warto powtórzyć testy po zamianie miejsc rywali i sprawdzić, czy podczas ręcznej gry wciąż da się odwrócić wynik po stracie pierwszych koszar.
