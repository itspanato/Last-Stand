# Assety kampanii

[[00 Projekt gry|Spis treści]] · [[21 Mapa i interfejs 0.2.0|Edycja mapy]] · [[28 Krainy ras i wygląd ludzi|Krainy ras]]

> [!note] 25 grudnia 2026 · gałąź `feature/kampania-assety`, oparta na 0.8.0
> Trzy zestawy do układania map fabularnych: góry, bagna i pola. To modele i podłoża. Misji, zasad ani wyboru map kampanii w grze jeszcze nie ma, a dotychczasowe mapy są bez zmian.

## Co jest w zestawach

| Kraina | Modele | Podłoże |
| --- | --- | --- |
| Góry (28) | Szczyty, grzbiet, urwiska z narożnikami w wersji z trawą i ze śniegiem, skalna brama, wodospad, kopalnia z torami i wózkiem, kamienny most, schronisko, zburzona strażnica, ośnieżone świerki | Chłodna hala z płatami śniegu, spękana droga, lodowaty potok |
| Bagna (24) | Cyprysy z porostem, wierzba, martwe drzewo, chata na palach, pomosty, krzywy most, łódka, sieci, totem, latarnie, zatopione ruiny, menhir, oczka wodne, tatarak, lilie | Ciemny mech, grzęzawiska, błotnista grobla, stojąca woda z rzęsą |
| Pola (28) | Siedem zagonów, stodoła, chałupa, spichlerz, sad, topole, wierzba, żywopłot, murek, brama, wóz z sianem, ule, kapliczka, strach na wróble | Działki w różnych odcieniach, dojrzałe trawy, jasny trakt |

![Góry](Kampania/Gory-mapa.png)
![Bagna](Kampania/Bagno-mapa.png)
![Pola](Kampania/Pola-mapa.png)

Wszystkie modele obok siebie: [góry](Kampania/Gory-zestaw.png), [bagna](Kampania/Bagno-zestaw.png), [pola](Kampania/Pola-zestaw.png).

## Jak ułożyć mapę

1. Skopiuj `Assets/Kampania/Przyklad-Gory.prefab`, `Przyklad-Bagno.prefab` albo `Przyklad-Pola.prefab` i otwórz kopię.
2. Przeciągaj prefaby z `Assets/Kampania/Prefabs`. Modele z `Assets/Map/Prefabs` też pasują.
3. Drogi, wody i bruk to obiekty `MapPath`, tak jak na mapach bitew.
4. Mosty mają jezdnię wzdłuż osi X, 4,3 × 5,7 m. Brama skalna stoi nad drogą biegnącą w głąb mapy. Zagony układa się co 4,3 i 3,4 m, urwiska co 3,9 m.

**Last Stand › Kampania › Wypiecz teren przykładów** odświeża podłoże trzech przykładów po zmianie dróg. „Ułóż przykłady od nowa” kasuje w nich ręczne zmiany. Nowa mapa potrzebuje własnego wpisu w `MapBuilderCampaign.cs`.

Barwy podłoża zmienia się w materiałach `Assets/Kampania/Baked/Teren-*.mat`. Ponowny wypiek ich nie nadpisuje.

## Jak zmienić model

Generatory: `Art/Blender/Kampania/gory.py`, `bagna.py`, `pola.py`, wspólne barwy w `wspolne.py`. Po uruchomieniu w Blenderze wybierz **Last Stand › Kampania › Importuj modele**. Zestawy mają własną paletę i materiał, więc import nie rusza `GameArt.asset`.

Podgląd i kontrola: `-batchmode -quit -executeMethod CampaignKit.Run -shots "<katalog>"`. Uwaga, to polecenie układa przykłady od nowa.
