# Śnieżyca

Gałąź `feature/mapa-sniezyca`, od `main` 0.13.1. Pomysł Piotra: tam, gdzie nie mamy jednostek, burza śnieżna zasłania wrogów i ich budynki. Liczby poniżej to propozycje do oceny.

## Zasady

| Co widzi | Zasięg |
|---|---|
| żołnierz i bohater | 7 m, a strzelcy trochę dalej, niż szukają wrogów |
| zamek | 14 m |
| koszary, które stoją | 9 m |
| własny obóz | 8 m |

- Zamieć trwa cały mecz. Opada po jego końcu i dla gracza, którego zamek padł.
- W zamieci nie widać wrogich żołnierzy, budynków, pocisków ani wybuchów i nie słychać walki.
- Gra pamięta ostatni widziany stan. Zdrowie zamku z pytajnikiem („2800?") znaczy, że teraz go nie widać. Tak samo z właścicielem obozu.
- Upadek zamku znają wszyscy. Wystrzelona superbroń oświetla swój cel temu, kto strzelił.
- Komputer gra z tym samym ograniczeniem: nie liczy ukrytych wojsk, a cel superbroni i natarcia wybiera według tego, co widział.

Zasady są w `Assets/Scripts/Fog.cs`, testy w `LandChecks.cs` (`Blizzard`).

## Wygląd

- Modele: `Art/Blender/Kampania/sniezyca.py`. Układ: `Assets/Editor/MapBuilderBlizzard.cs`, menu Last Stand › Mapa › Ułóż Śnieżycę od nowa.
- Zasłona i śnieg: `Assets/Scripts/View/BattlefieldFog.cs`. Mała mapa zakrywa to samo, co ekran.

## Balans

Komputer przeciw komputerowi, poziom zaawansowany, cztery różne rasy, 960 meczów, dokładność ±2,5 punktu. Równy wynik to 25%.

| Ludzie | Grzyby | Kamienie | Demony | Nieumarli | Bogoroby | Rój | Sieć | Łowcy | Bezcielesni | Paladyni | Księżycowe Elfy |
|---|---|---|---|---|---|---|---|---|---|---|---|
| 22% | 22% | 25% | 25% | 26% | 25% | 28% | 27% | 25% | 24% | 25% | 27% |

Bez poprawek zdrowia Demony wygrywały 19%, a Nieumarli 33%. Poprawki mieszczą się między 96% a 104%. Mediana meczu to 14,5 min, tyle co na Rozdrożu.

![Śnieżyca w grze](Sniezyca-gra.png)
