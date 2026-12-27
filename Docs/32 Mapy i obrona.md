# Nowe mapy, miejsce startu i obrona

Gałąź `feature/mapy-last-stand`, od `feature/tryb-fabularny`. Wersja 0.9.1 (0.9.0 była tylko 64-bitowa, patrz [[33 Telefony 32-bitowe]]).

## Obrona

- Wróg przy zamku od strony bocznej drogi: broni atakowana strona i środek. Druga strona idzie dalej swoją drogą.
- Wróg na środku: bronią wszystkie trzy koszary. To mój wybór, Piotr tego przypadku nie opisał.
- Dwie drogi (misje, pojedynek): broni tylko atakowana. Cztery drogi: atakowana i jej sąsiedzi.
- Ta sama zasada dotyczy komputera, bohaterów i dokupionych posiłków. Oddział spoza obrony nadal bije wroga, którego widzi.
- Kod: `Answers` i `Side` w `Assets/Scripts/Lands.cs`, użycie w `Battle.Plan`.

## Miejsce startu

Każdy mecz czterech stron zaczyna się w innym narożniku niż poprzedni. Nazwy Lewa i Prawa zawsze zgadzają się z ekranem (`OnScreen`). Pojedynek i kampania startują jak dawniej z lewej. Testy ustawiają narożnik przez `Prototype.Corner`.

## Mapy

Graj otwiera ekran wyboru mapy. Drogi, osady i obozy są na każdej mapie w tych samych miejscach.

| Mapa | Zasada | Liczby |
|---|---|---|
| Rozdroże | klasyczna mapa bez dodatków; jako jedyna nie ma Prastarego w środku | |
| Zalane bagna | przypływ na zmianę zalewa boczne drogi i środek; piesi czekają na brzegu, złapani w wodzie brną wolniej, lotnicy lecą dalej | pierwszy po 45 s, co 40 s, trwa 14 s, zapowiedź 6 s |
| Przełęcz lawin | na wszystkie cztery obozy spada lawina; rani i spowalnia wojsko na drodze, żołnierze właściciela obozu są bezpieczni | pierwsza po 60 s, co 45 s, 110 obrażeń, zapowiedź 5 s |

Wszystkie liczby są na górze `Assets/Scripts/Lands.cs`.

## Jak zmieniać

- Wygląd: `Assets/Editor/MapBuilderLands.cs`, potem menu Last Stand › Mapa › Ułóż bagna i góry od nowa (nadpisuje `Assets/Resources/Mapy`). Nazwy plików muszą zgadzać się z `enum Land`.
- Nowa mapa: wpis w `Land`, teren w generatorze, nazwa i opis w `Ui/LandScreens.cs`.
- Wspólny kod krain ras dla obu shaderów podłoża: `Assets/Map/Shaders/Realm.hlsl`.

## Sprawdzanie

- Zasady: `Tools/Testy`. Balans: `Tools/Symulacja` z „góry" albo „bagna" w czwartym parametrze.
- Klikanie: gra z `Shots.Player`, parametr `-only mapy`, `-only klik`, `-only kampania`. Nie uruchamiać dwóch naraz.
- Osobna wersja: `PrototypeBuild.BuildLands`, instaluje się obok zwykłej gry.

## Balans

Komputer przeciw komputerowi, poziom zaawansowany, wszystko razem: nowa obrona, narożniki i mapy. Równy wynik to 25%.

| Rasa | Rozdroże przed zmianą (200) | Rozdroże (200) | Bagna (500) | Przełęcz (500) |
|---|---|---|---|---|
| Ludzie | 19% | 19% | 28% | 29% |
| Grzyby | 24% | 23% | 19% | 19% |
| Kamienie | 29% | 29% | 24% | 23% |
| Demony | 26% | 23% | 23% | 25% |
| Nieumarli | 27% | 31% | 32% | 31% |

Niepewność: ±3 punkty przy 200 meczach, ±2 przy 500. Mediana meczu na każdej mapie to około 14,5 minuty, miejsca startu wygrywają po 21–28%.
Nieumarli są najmocniejsi na nowych mapach, Grzyby najsłabsze. Liczb ras nie zmieniałem.

Kampania po 150 meczów na misję: wygrane bez istotnych zmian. Największa różnica to bagno-3 (71% i 65%), gdzie Demony i Kamienie były słabe już przedtem.
