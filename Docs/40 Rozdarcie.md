# Rozdarcie

Gałąź `feature/mapa-rozdarcie`, od `main` 0.11.0. Pomysł Piotra: mapa jest piątym przeciwnikiem. Nie ma baraków, tylko sama niszczy budynki, więc trzeba grać szybciej. Szczegóły poniżej to propozycje do oceny.

## Zasady

| Co | Jak działa | Liczby |
|---|---|---|
| Trzęsienie | rani zamek i koszary wszystkich stron, za każdym razem mocniej | pierwsze po 60 s, co 40 s, zapowiedź 6 s |
| Koszary | mogą się zawalić od trzęsienia; nikt nie dostaje za to złota | −12% pełnego zdrowia, potem +3 punkty za każdym razem, najwyżej 42% |
| Zamek | ziemia go nie dobija, ostatni cios zawsze zadaje rywal | −5%, potem +1 punkt, najwyżej 20%; nie schodzi poniżej 10% |
| Łaska | kto od ostatniego trzęsienia zburzył budynek rywala, tego następne omija | działa raz |
| Rozpadlina | pęka na skrzyżowaniu i rośnie; w chwili trzęsienia rani pieszych nad sobą | promień 3 m, +0,4 m, najwyżej 7 m; 120 obrażeń i 1,5 s ogłuszenia |
| Zachwianie | piechota na całej mapie staje na chwilę, lotnicy lecą dalej | 0,6 s |
| Tempo | superbroń, drugi perk, zmęczenie łuczników i siła obozów przychodzą wcześniej | 62% zwykłego czasu, np. superbroń po 6:12 zamiast 10:00 |

Ulepszenie „Pancerz budynków" osłabia trzęsienie o 8% za poziom. Bez zmian zostają obozy, Prastary i dochód.

Liczby są w `Assets/Scripts/Lands.cs`, testy w `LandChecks.cs` (`Rift`).

## Wygląd i dźwięk

- Modele: `Art/Blender/Kampania/rozdarcie.py`. Układ: `Assets/Editor/MapBuilderRift.cs`, menu Last Stand › Mapa › Ułóż Rozdarcie od nowa.
- Ruch w bitwie: `BattlefieldLands.cs`. Przed trzęsieniem budynki mają kręgi: fioletowy przerywany znaczy, że ziemia uderzy, złoty, że oszczędzi.
- Obraz lekko drży przez około sekundę (`Battlefield.Tremble`).
- Odgłos `trzesienie` w `Art/Audio/sfx.py`.

## Balans

Komputer przeciw komputerowi, poziom zaawansowany. Równy wynik to 25%. Ziarna 77 nie używałem przy strojeniu, więc jest bliższe prawdy.

| Próba | Ludzie | Grzyby | Kamienie | Demony | Nieumarli |
|---|---|---|---|---|---|
| strojenie, 400 meczów, ziarno 11, ±2 punkty | 26% | 26% | 27% | 24% | 23% |
| sprawdzenie, 300 meczów, ziarno 77, ±3 punkty | 22% | 21% | 28% | 24% | 30% |

Mediana meczu to 9,3 min (na Rozdrożu 14,5), a 8 na 10 meczów trwa od 8,5 do 10,2 min. Pierwszy zamek pada po 7,6 min. Ziemia burzy średnio 2,9 z 12 koszar.

Próby innych liczb bez zmiany kodu: `"rozdarcie skrót tempo=70 wstrząs=150"` (procent zwykłego czasu i procent siły trzęsień).

![Rozdarcie w grze](Rozdarcie-gra.png)
