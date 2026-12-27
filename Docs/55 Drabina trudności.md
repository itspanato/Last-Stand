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
| 1 | dowolna | rywale czekają 18 s po każdym zakupie | 91% | 72% |
| 2 | dowolna | rywale czekają 16 s | 84% | 51% |
| 3 | dowolna | rywale czekają 14 s | 77% | 44% |
| 4 | dowolna | do ostatnich koszar: kto straci zamek, walczy dalej | 79% | 44% |
| 5 | 1 z 3 kart | rasa z trzech kart | 79% | 44% |
| 6 | 1 z 3 kart | rywale czekają 13 s | 63% | 34% |
| 7 | 1 z 3 kart | rywale zaczynają z 300 złota zamiast 150 | 58% | 26% |
| 8 | 1 z 2 kart | rasa z dwóch kart | 58% | 26% |
| 9 | 1 z 2 kart | ulepszenia i umiejętności gracza droższe o 15% | 41% | 18% |
| 10 | 1 z 2 kart | wojsko rywali ma o 10% więcej zdrowia i ataku | 20% | 8% |

Wygrane to wynik komputera udającego gracza, patrz [[#Pomiary]]. Komputer bierze rasy po kolei i nie wybiera najlepszej, więc sama zmiana liczby kart nie rusza jego wyniku. Dla porównania zwykła gra na Rozdrożu: poziom średni daje 79% i 54%, a zaawansowany 15% i 5%.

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
| 6 | 13 s | 8 s | 61% | 4% |
| 7 i 8 | 13 s | 8 s | 46% | 3% |
| 9 | 13 s | 8 s | 35% | 0% |
| 10 | 13 s | 8 s | 18% | 0% |

Wygrane są z samego Rozdarcia, po 120 meczów na stopień.

W wersji 0.14.0 wszystkie przerwy na tej mapie były pomnożone przez jej tempo (0,62) i sprawdzone tylko na mocnym graczu. Słabszy wygrywał tam 18% meczów na stopniach 1 i 2 oraz 8% na stopniu 3, a na innych mapach wyraźnie więcej. Poprawka z gałęzi `fix/rozdarcie-drabina` wydłuża więc przerwy na stopniach 1–5.

Jedna liczba nie pasuje tu obu graczom. Słabszy gracz w symulatorze wydaje jeden rozkaz co 10 sekund, więc rywal, który czeka krócej, kupuje częściej od niego. Niskie stopnie są dobrane do słabszego gracza, a wysokie do mocnego. Przerwa 9 s na stopniach 6–10 niewiele by pomogła: słabszy wygrywa przy niej 2–9%, a mocny o 18–27 punktów więcej niż teraz.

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

Komputer gra na miejscu gracza. **Mocny gracz** wydaje do trzech rozkazów co 10 sekund, a **słabszy** jeden. Rasy gracza zmieniają się po kolei, a rywale, perki, styl gry i narożnik są losowe. Mecze rozkładają się po równo na siedem map z wersji 0.13.1, a Śnieżyca jest zmierzona osobno. Wszystkie stopnie grają te same zestawy, więc różnice pokazują trudność, a nie szczęście. Mocny gracz ma 240 meczów na stopień, więc jego wynik jest pewny do około 6 punktów, a słabszy ma 120 meczów i około 9 punktów.

Cel strojenia: stopień 1 łatwiejszy niż średni poziom zwykłej gry, w połowie drabiny wygrana w trochę ponad połowie meczów, a na szczycie prawie tak trudno jak na zaawansowanym.

### Mapy

| Mapa | Stopnie 1–4 | Stopnie 6–7 | Stopnie 9–10 |
|---|---|---|---|
| Rozdroże | 80% | 64% | 35% |
| Zalane bagna | 87% | 59% | 22% |
| Przełęcz lawin | 80% | 56% | 24% |
| Kopalnia | 86% | 64% | 36% |
| Pustynia | 79% | 58% | 24% |
| Wulkan | 84% | 64% | 48% |
| Rozdarcie | 82% | 53% | 24% |

Wersja 0.14.0 ma dodatkowo Śnieżycę i Rozdroże bez Prastarego. Zmierzone osobno, po 120 meczów mocnego gracza na stopień:

| Mapa | Stopień 1 | Stopień 6 | Stopień 10 |
|---|---|---|---|
| Śnieżyca | 94% | 65% | 24% |
| Rozdroże bez Prastarego | 94% | 70% | 18% |

Kontrola na złożonej wersji 0.14.0, inne ziarno, losowo ze wszystkich ośmiu map, po 240 meczów mocnego gracza: 90% na stopniu 1, 61% na 6 i 19% na 10. Stopnie zostają bez zmian, a żadna mapa wyraźnie nie odstaje.

### Rasy

| Rasa gracza | Stopnie 1–4 | Stopnie 9–10 |
|---|---|---|
| Ludzie | 95% | 35% |
| Lud Grzybni | 78% | 38% |
| Kamienny Krąg | 79% | 22% |
| Demony | 88% | 35% |
| Nieumarli | 70% | 30% |
| Bogoroby | 89% | 25% |
| Rój | 84% | 25% |
| Sieć | 80% | 25% |
| Łowcy Głów | 78% | 32% |
| Bezcieleśni | 86% | 35% |
| Paladyni Świtu | 89% | 35% |
| Księżycowe Elfy | 79% | 28% |

Każda rasa ma tu 80 meczów na niższych stopniach i 40 na najwyższych, więc na szczycie różnice do około 15 punktów mogą być przypadkiem.

Karty pomagają, bo gracz bierze silniejszą z wylosowanych ras. Z pierwszych pomiarów wynika, że mocny gracz z najlepszą z trzech kart wygrywałby o około 6 punktów procentowych więcej niż z przypadkową rasą, a z lepszą z dwóch o około 4. Z ulubioną, najsilniejszą rasą byłoby to około 13.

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

Odpadły pomysły, których różnica mieściła się w błędzie pomiaru: rzadsze zaklęcie zamku, słabsze budynki gracza, wcześniejszy drugi perk i wcześniejsze superbronie rywali. Odpadł też Prastary wysyłany zawsze na gracza, bo klasyczne Rozdroże ma być bez niego.

## Jak to stroić

Wszystkie liczby stoją na początku `Assets/Scripts/Ladder.cs`. Jeden wiersz tabeli to jeden stopień: przerwa rywali, przerwa na Rozdarciu, liczba kart i zasada, która dochodzi. Pod tabelą są siły zasad.

- `dotnet run -c Release --project Tools/Symulacja -- 20 drabina 7 "gracz=10x3 losowo"` mierzy całą drabinę na losowych mapach. Pierwsza liczba to mecze na rasę, trzecia to ziarno losowania.
- `"stopnie=1-4,9"` wybiera stopnie, a słowo mapy zamiast `losowo`, na przykład `kopalnia`, jedną mapę.
- `"zasady=brak,Prices,Prices+Gold odpoczynek=10"` mierzy pojedyncze zasady i ich zestawy, a `liczby=Markup:15` próbuje innej liczby bez zmiany gry.
- `"rasa=roj,demony"` zawęża rasę gracza.

Nowa zasada to nowa pozycja w `Hurdle`, jej miejsce w tabeli stopni, warunek `Faces(...)` tam, gdzie działa, oraz ikona i zdanie w `Ui/LadderScreens.cs`. Test pilnuje, żeby każdy stopień miał dokładnie jedną nowość.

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
