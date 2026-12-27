# Drabina trudności

[[00 Projekt gry|Spis treści]] · [[27 Poziomy trudności]] · [[41 Chwała i sklep]] · [[43 Wyniki i pomoc na mapach]] · [[52 Balans dwunastu ras]]

Wersja 0.14.0, gałąź `feature/drabina-karty`. Drabina zastępuje kampanię na start: gracz ma cel, a gra nie potrzebuje misji ani fabuły. Zwykły mecz z wyborem mapy i poziomu rywali zostaje obok niej.

![Drabina, karty i bitwa bez zamku](Drabina-gra.png)

## Zasada

- Jest jedna drabina, wspólna dla wszystkich ras. Ma dziesięć stopni, a na początku otwarty jest pierwszy.
- Wygrana na najwyższym otwartym stopniu otwiera następny. Przegrana niczego nie odbiera, a niższe stopnie można powtarzać.
- Mapę zawsze losuje gra. Rasa jest na początku dowolna, potem jest to jedna z trzech wylosowanych kart, a na końcu jedna z dwóch. Bohatera i perki gracz wybiera sam na każdym stopniu.
- Mapa i karty czekają w zapisie do końca meczu, więc wyjście do menu ich nie zmienia. Po skończonym meczu przychodzą nowe, inne niż przed chwilą.
- Mecz na drabinie płaci Chwałę tak samo jak zwykły. Drabina nie daje dodatkowej Chwały.

## Stopnie

Każdy stopień wnosi jedną nowość, a wcześniejsze zostają do końca.

| Stopień | Rasa | Nowość | Mocny gracz | Słabszy gracz |
|---|---|---|---|---|
| 1 | dowolna | rywale czekają 18 s po każdym zakupie | 94% | 81% |
| 2 | dowolna | rywale czekają 16 s | 84% | 61% |
| 3 | dowolna | rywale czekają 14 s | 77% | 43% |
| 4 | dowolna | do ostatnich koszar: kto straci zamek, walczy dalej | 80% | 43% |
| 5 | 1 z 3 kart | rasa z trzech kart | 80% | 43% |
| 6 | 1 z 3 kart | rywale czekają 13 s | 68% | 38% |
| 7 | 1 z 3 kart | rywale zaczynają z 300 złota zamiast 150 | 62% | 24% |
| 8 | 1 z 2 kart | rasa z dwóch kart | 62% | 24% |
| 9 | 1 z 2 kart | ulepszenia i umiejętności gracza droższe o 15% | 42% | 18% |
| 10 | 1 z 2 kart | wojsko rywali ma o 10% więcej zdrowia i ataku | 19% | 4% |

Wygrane to wynik komputera udającego gracza, patrz [[#Pomiary]]. Komputer bierze rasy po kolei i nie wybiera najlepszej, więc sama zmiana liczby kart nie rusza jego wyniku. Dla porównania zwykła gra na losowej mapie na średnim poziomie daje 82% i 65%, a zaawansowany na Rozdrożu 15% i 5%.

## Do ostatnich koszar

Pomysł Piotra. Od stopnia 4 strona, która straciła zamek, gra dalej, dopóki stoją jakieś jej koszary. Dotyczy to gracza i rywali tak samo. W zwykłym meczu i na niższych stopniach strona dalej odpada razem z zamkiem.

- **Zostaje:** złoto, zakupy, bohater, posiłki, superbroń, własna mechanika rasy i fale ze stojących koszar.
- **Przepada z zamkiem:** strzały z murów, zaklęcie zamku, naprawa zamku oraz skażona ziemia albo grzybnia wokół niego. Zamku nic już nie odbuduje.
- Droga bez koszar nie wysyła wtedy fal. Zwykle fale idą z zamku także po utracie koszar.
- Wojsko spod zburzonego zamku samo idzie do najbliższych stojących koszar.
- Trzęsienie ziemi nie burzy ostatnich koszar takiej strony, tak jak zwykle nie dobija zamku.
- Wygrać można także bez zamku. Miejsce w wynikach liczy się od utraty ostatnich koszar.

Trudności ta reguła prawie nie zmienia. Przy przerwie 10 s mocny gracz wygrywał 51% meczów z nią i 51% bez niej (po 84 mecze), a mecz trwał tyle samo, około 13 minut. Mniej więcej jeden mecz na sto kończy się wygraną gracza, który stracił zamek.

## Rozdarcie

Mecz na Rozdarciu trwa około 8 minut zamiast 12. Gdyby rywale czekali tam po zakupie tyle samo sekund co na innych mapach, kupowaliby za mało: przy przerwie 12 s mocny gracz wygrywał 94% meczów, a na Rozdrożu 52%. Dlatego ta mapa ma na drabinie własne przerwy, a ekran pokazuje prawdziwą liczbę dla wylosowanej mapy.

| Stopień | Inne mapy | Rozdarcie | Mocny gracz | Słabszy gracz |
|---|---|---|---|---|
| 1 | 18 s | 16 s | 100% | 59% |
| 2 | 16 s | 14 s | 98% | 53% |
| 3–5 | 14 s | 13 s | 98% | 44% |
| 6 | 13 s | 10 s | 89% | 18% |
| 7 i 8 | 13 s | 10 s | 81% | 14% |
| 9 | 13 s | 8 s | 35% | 0% |
| 10 | 13 s | 8 s | 18% | 0% |

Wygrane są z samego Rozdarcia, po 120 meczów na stopień.

W wersji 0.14.0 wszystkie przerwy na tej mapie były pomnożone przez jej tempo (0,62) i sprawdzone tylko na mocnym graczu. Słabszy wygrywał tam 18% meczów na stopniach 1 i 2, 8% na stopniu 3 i 4% na stopniu 6, a na innych mapach 81%, 62%, 42% i 39%. Poprawka z gałęzi `fix/rozdarcie-drabina` wydłuża więc przerwy na stopniach 1–8.

Jedna liczba nie pasuje tu obu graczom. Słabszy gracz w symulatorze wydaje jeden rozkaz co 10 sekund, więc rywal, który czeka krócej, kupuje częściej od niego. Dlatego stopnie 1–5 są dobrane do słabszego gracza, 6–8 pośrodku, a 9 i 10 do mocnego. Próby innych przerw, najpierw mocny gracz, potem słabszy:

| Stopień | 8 s | 9 s | 10 s |
|---|---|---|---|
| 6 | 61% i 4% | 79% i 9% | **89% i 18%** |
| 7 i 8 | 46% i 3% | 66% i 7% | **81% i 14%** |
| 9 | **35% i 0%** | 62% i 5% | 70% i 12% |
| 10 | **18% i 0%** | 37% i 2% | 52% i 4% |

W zwykłym meczu przerwa jest taka sama na każdej mapie i nie warto jej na Rozdarciu skracać. Średni poziom jest tam łatwy dla mocnego gracza (99%), ale dla słabszego taki jak wszędzie: 61%, a na losowej mapie 65%. Przy przerwie 12 s słabszy wygrywa 32%, a przy 9 s tylko 10%.

## Nagrody

| Najwyższy wygrany stopień | Odznaka rasy | Na mapie |
|---|---|---|
| 1–4 | brązowa z numerem stopnia | brązowy proporzec obok zamku gracza |
| 5–7 | srebrna | srebrny proporzec |
| 8–9 | złota | złoty proporzec |
| 10 | królewska, fioletowa z koroną | fioletowy proporzec ze złotym pasem |

Proporzec zależy od najwyższego stopnia gracza. Odznakę zdobywa rasa, którą stopień został wygrany, także wtedy, gdy to powtórka niższego stopnia. Zamek na karcie rasy rośnie razem z kolorem odznaki.

## Gdzie to widać

- **Menu:** złoty przycisk „Drabina” obok „Graj”, z odznaką i numerem stopnia.
- **Ekran drabiny:** dziesięć stopni w trzech grupach, zasady wybranego stopnia, wylosowana mapa i odznaki ras. Złoty pasek pokazuje, co nowego wnosi stopień. Zamknięty stopień można obejrzeć, ale nie zagrać.
- **Karty ras:** osobny ekran przed perkiem. Na niższych stopniach i w zwykłym meczu leży dwanaście kart, a wyżej trzy albo dwie, które odkrywają się po kolei.
- **Perk:** pasek ze stopniem i znakami zasad oraz przycisk „Inna rasa” albo „Inna karta”.
- **W bitwie:** krótki napis na początku i stopień w menu pauzy. Strona bez zamku ma u góry znak koszar i ich liczbę.
- **Po meczu:** wiersz drabiny. Po wygranej zielony przycisk prowadzi od razu na następny stopień.
- **Wyniki:** lista meczów pokazuje stopień pod nazwą mapy.

## Pomiary

Komputer gra na miejscu gracza. **Mocny gracz** wydaje do trzech rozkazów co 10 sekund, a **słabszy** jeden. Rasy gracza zmieniają się po kolei, a rywale, perki, styl gry i narożnik są losowe. Mecze rozkładają się po równo na wszystkie osiem map wersji 0.14.0, a Rozdarcie ma już dłuższe przerwy z poprawki. Wszystkie stopnie grają te same zestawy, więc różnice pokazują trudność, a nie szczęście. Mocny gracz ma 240 meczów na stopień, więc jego wynik jest pewny do około 6 punktów, a słabszy ma 120 meczów i około 9 punktów.

Cel strojenia: stopień 1 łatwiejszy niż średni poziom zwykłej gry, w połowie drabiny wygrana w trochę ponad połowie meczów, a na szczycie prawie tak trudno jak na zaawansowanym.

### Mapy

W każdej kratce jest najpierw mocny gracz, potem słabszy.

| Mapa | Stopnie 1–4 | Stopnie 6–7 | Stopnie 9–10 |
|---|---|---|---|
| Rozdroże | 88% i 65% | 64% i 47% | 29% i 10% |
| Zalane bagna | 78% i 41% | 56% i 38% | 25% i 6% |
| Przełęcz lawin | 79% i 58% | 50% i 25% | 26% i 12% |
| Kopalnia | 80% i 61% | 60% i 34% | 25% i 10% |
| Pustynia | 84% i 55% | 78% i 24% | 32% i 16% |
| Wulkan | 87% i 68% | 77% i 28% | 52% i 32% |
| Rozdarcie | 95% i 57% | 72% i 21% | 20% i 0% |
| Śnieżyca | 80% i 52% | 66% i 32% | 32% i 4% |

Jedna kratka to od 28 do 128 meczów, więc może się mylić nawet o kilkanaście punktów. Łącznie najłatwiejszy dla obu graczy jest Wulkan. Na dwóch najwyższych stopniach słabszy gracz prawie nie wygrywa na Rozdarciu i Śnieżycy.

Kontrola wersji 0.14.0 sprzed poprawki, z innym ziarnem, losowo ze wszystkich ośmiu map, po 240 meczów mocnego gracza: 90% na stopniu 1, 61% na 6 i 19% na 10.

### Rasy

| Rasa gracza | Stopnie 1–4 | Stopnie 9–10 |
|---|---|---|
| Ludzie | 90% | 42% |
| Lud Grzybni | 70% | 30% |
| Kamienny Krąg | 86% | 22% |
| Demony | 81% | 28% |
| Nieumarli | 74% | 32% |
| Bogoroby | 85% | 28% |
| Rój | 92% | 30% |
| Sieć | 84% | 30% |
| Łowcy Głów | 79% | 25% |
| Bezcieleśni | 92% | 45% |
| Paladyni Świtu | 86% | 32% |
| Księżycowe Elfy | 86% | 18% |

Każda rasa ma tu 80 meczów na niższych stopniach i 40 na najwyższych, więc na szczycie różnice do około 15 punktów mogą być przypadkiem.

Karty pomagają, bo gracz bierze silniejszą z wylosowanych ras. Z pierwszych pomiarów wynika, że mocny gracz z najlepszą z trzech kart wygrywałby o około 6 punktów procentowych więcej niż z przypadkową rasą, a z lepszą z dwóch o około 4. Z ulubioną, najsilniejszą rasą byłoby to około 13.

Najtrudniejszym rywalem jest Rój. Gdy jest w meczu, mocny gracz wygrywa na całej drabinie 44% meczów, przy Bezcielesnych 57%, a przy każdej innej rasie od 65% do 73%. Tak samo jest w zwykłym meczu na średnim poziomie: 58%, 67% i od 77% do 89%. Prawdopodobnie dlatego, że te dwie rasy kupują część rzeczy obok zwykłych rozkazów, więc przerwy mniej je spowalniają. To sprawa balansu ras i drabina jej nie zmienia.

### Siła zasad

Na losowych mapach, przy rywalach czekających 13 s, kolejne zasady zmieniały wynik mocnego gracza tak:

| Zasady razem | Wygrane |
|---|---|
| Do ostatnich koszar | 63% |
| i 300 złota rywali na start | 58% |
| i ulepszenia gracza droższe o 10% albo 15% | 45% albo 41% |
| i wojsko rywali mocniejsze o 10%, przy cenach +15% | 20% |
| i wojsko mocniejsze o 8%, 11% albo 15%, przy cenach +10% | 29%, 22% albo 17% |

Najmocniej działa przerwa rywali: 14 s daje 79%, 13 s 63%, a 12 s 54%.

Te próby są z pierwszego strojenia na siedmiu mapach, więc różnią się od tabeli stopni o kilka punktów.

Odpadły pomysły, których różnica mieściła się w błędzie pomiaru: rzadsze zaklęcie zamku, słabsze budynki gracza, wcześniejszy drugi perk i wcześniejsze superbronie rywali. Odpadł też Prastary wysyłany zawsze na gracza, bo klasyczne Rozdroże ma być bez niego.

## Jak to stroić

Wszystkie liczby stoją na początku `Assets/Scripts/Ladder.cs`. Jeden wiersz tabeli to jeden stopień: przerwa rywali, przerwa na Rozdarciu, liczba kart i zasada, która dochodzi. Pod tabelą są siły zasad.

- `dotnet run -c Release --project Tools/Symulacja -- 20 drabina 7 "gracz=10x3 losowo"` mierzy całą drabinę na losowych mapach. Pierwsza liczba to mecze na rasę, trzecia to ziarno losowania.
- Po każdej zmianie trzeba zmierzyć także `gracz=10x1`. Wynik mocnego gracza nie mówi, jak radzi sobie słabszy: tak powstał błąd na Rozdarciu.
- `"stopnie=1-4,9"` wybiera stopnie, a słowo mapy zamiast `losowo`, na przykład `kopalnia`, jedną mapę.
- `"zasady=brak,Prices,Prices+Gold odpoczynek=10"` mierzy pojedyncze zasady i ich zestawy, a `liczby=Markup:15` próbuje innej liczby bez zmiany gry.
- `"rasa=roj,demony"` zawęża rasę gracza.

Nowa zasada to nowa pozycja w `Hurdle`, jej miejsce w tabeli stopni, warunek `Faces(...)` tam, gdzie działa, oraz ikona i zdanie w `Ui/LadderScreens.cs`. Test pilnuje, żeby każdy stopień miał dokładnie jedną nowość. Wyjątkiem jest Rozdarcie: na stopniu 9 rywale czekają tam krócej, choć nowością są droższe ulepszenia.

Nowa mapa sama trafia do losowania, bo rozdanie bierze wszystkie mapy z `Land`. Warto ją wtedy zmierzyć i sprawdzić, czy nie odstaje.

W kodzie zamiast `hp[t]>0` trzeba pytać `Alive(t)`, gdy chodzi o to, czy strona jeszcze gra. Samo `hp[t]` mówi teraz tylko o zamku.

## Pytanie do testerów

Na którym stopniu przestają próbować i dlaczego? Zapis meczu ma pole `step`, a `Tools/Wyniki` pokazuje osobną tabelę: ile meczów, wygranych i przerwanych było na każdym stopniu i ilu graczy na nim utknęło. Mecze z drabiny nie wchodzą do tabel siły ras, bo trudniejsze stopnie zaniżałyby wynik.

## Pliki

| Plik | Rola |
|---|---|
| `Ladder.cs` | Stopnie, karty, zasady i liczby |
| `Fronts.cs` | Reguła „do ostatnich koszar”: `Alive`, `Trains` i marsz do koszar |
| `Glory.cs` | Postęp, odznaki ras, wylosowana mapa i karty w zapisie `chwala.v1` |
| `Treasury.cs` | Zapisuje stopień i nowe rozdanie w chwili końca meczu |
| `Ui/LadderScreens.cs` | Ekran drabiny, odznaki, pasek przed meczem i wiersz w wynikach |
| `Ui/RaceCards.cs` | Karty ras w zwykłym meczu i na drabinie |
| `View/Battlefield.cs` | Proporzec przy zamku |
| `LadderChecks.cs` | Testy zasad, w zestawie `Tools/Testy` |
| `Tools/Symulacja/Climb.cs` | Pomiary drabiny |

Ekrany sprawdza `ShotRunner` z opcją `-only drabina`.
