# Stara kopalnia, pustynia i wulkan

Gałąź `feature/trzy-mapy`, od `feature/mapy-last-stand` (0.9.1). Wersja 0.10.0. Ogólne zasady map: [[32 Mapy i obrona]].

## Zasady

| Mapa | Co się dzieje | Liczby |
|---|---|---|
| Stara kopalnia | kopalnia przy środku należy do tego, kto ma tam najwięcej pieszego wojska; zostaje jego po odejściu; gdy budzi się Prastary, praca staje | przejęcie 6 s, 5 złota co sekundę, krąg 6 m |
| Pustynia | burza piaskowa skraca zasięg strzelców, wież, aur i fali Kamiennego Kręgu | pierwsza po 50 s, co 50 s, trwa 16 s, zasięg 75%, zapowiedź 6 s |
| Wulkan | lawa zamyka dwie przeciwległe boczne drogi, a po zmianie otwiera je i zamyka dwie pozostałe; wojsko z zamkniętej drogi idzie przez środek, lotnicy też (nad lawą nie przelatują, ale lawa ich nie parzy) | pierwsza po 60 s, co 50 s, 30 obrażeń na sekundę, zapowiedź 8 s |

Liczby są w `Assets/Scripts/Lands.cs`, testy w `LandChecks.cs`. Komputer sam posyła bohatera po kopalnię (`Commander.cs`).

## Wygląd

- Modele: `Art/Blender/Kampania/kopalnia.py`, `pustynia.py`, `wulkan.py`. Po zmianie: Last Stand › Kampania › Importuj modele.
- Układ map: `Assets/Editor/MapBuilderThree.cs`, menu Last Stand › Mapa › Ułóż kopalnię, pustynię i wulkan od nowa. Barwy ziemi: `CampaignKit.Dress`.
- Ruch w bitwie: `Assets/Scripts/View/BattlefieldLands.cs`. Szyb i lawa stoją w prefabie tylko dla podglądu, w bitwie rysuje je ten plik.
- Ekran wyboru i odliczanie: `Assets/Scripts/Ui/LandScreens.cs`.

## Sprawdzanie

- Klikanie: `-only mapy`, jedna mapa: `-only mapy -mapa Volcano` (nazwy jak w `enum Land`).
- Balans: `Tools/Symulacja`, słowa „kopalnia", „pustynia", „wulkan" w czwartym parametrze.

## Balans

Komputer przeciw komputerowi, poziom zaawansowany. Równy wynik to 25%, niepewność ±2 punkty (Rozdroże ±3).

| Rasa | Rozdroże (200) | Kopalnia (500) | Pustynia (500) | Wulkan (500) |
|---|---|---|---|---|
| Ludzie | 19% | 20% | 22% | 29% |
| Grzyby | 23% | 21% | 18% | 20% |
| Kamienie | 29% | 36% | 34% | 22% |
| Demony | 23% | 19% | 26% | 20% |
| Nieumarli | 31% | 31% | 27% | 34% |

Mediana meczu: kopalnia 14,4 min, pustynia 14,5, wulkan 15,8. Kopalnia zmienia właściciela średnio 28 razy w meczu, daje 6% całego złota, a przez 8% czasu stoi z powodu Prastarego.
To pomiar z 0.10.0. Siły ras wyrównuje wersja 0.11.0: [[38 Jedna wersja 0.11.0]].
