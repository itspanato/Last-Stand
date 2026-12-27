# Balans dwunastu ras

Komputer przeciw komputerowi, poziom zaawansowany, cztery losowe rasy w meczu. Równy wynik to 25%.

## Wynik na siedmiu mapach

200 meczów na mapę, ziarno 9701, liczby z wersji 0.13.0. Jedna rasa gra na mapie 54–76 razy, więc pojedyncza kratka może się mylić o około 10 punktów. Ostatnia kolumna jest pewniejsza, ±4 punkty.

| Rasa | Rozstaje | Bagna | Góry | Kopalnia | Pustynia | Wulkan | Rozdarcie | Razem |
|---|---|---|---|---|---|---|---|---|
| Ludzie | 24% | 25% | 27% | 24% | 25% | 27% | 27% | **26%** |
| Grzyby | 25% | 27% | 23% | 25% | 28% | 25% | 24% | **25%** |
| Kamienny Krąg | 30% | 25% | 17% | 21% | 23% | 28% | 24% | **24%** |
| Demony | 20% | 21% | 29% | 14% | 26% | 16% | 33% | **23%** |
| Nieumarli | 28% | 31% | 41% | 21% | 21% | 31% | 25% | **28%** |
| Bogoroby | 33% | 19% | 22% | 24% | 31% | 22% | 28% | **26%** |
| Rój | 25% | 21% | 26% | 18% | 24% | 20% | 32% | **24%** |
| Sieć | 28% | 22% | 28% | 26% | 18% | 26% | 15% | **23%** |
| Łowcy Głów | 20% | 31% | 18% | 27% | 20% | 27% | 23% | **24%** |
| Bezcieleśni | 25% | 20% | 20% | 52% | 21% | 23% | 29% | **27%** |
| Paladyni Świtu | 31% | 38% | 28% | 23% | 34% | 23% | 22% | **28%** |
| Księżycowe Elfy | 12% | 18% | 20% | 29% | 31% | 31% | 20% | **23%** |

Lekki niebalans zostaje celowo. Pomoc dostaje dopiero rasa, która na jakiejś mapie wypada tragicznie ([[43 Wyniki i pomoc na mapach]]), a takiej teraz nie ma. Najbliżej są demony na Kopalni: 14% w tym pomiarze, 19% w poprzednim. Księżycowe Elfy na Rozstajach mają tu 12%, ale razem ze wcześniejszym pomiarem 22% ze 153 gier.

Połowa meczów trwa krócej niż 14–16 minut, a na Rozdarciu 9 minut.

## Rozdroże bez Prastarego

Tabela powyżej jest sprzed usunięcia Prastarego z Rozdroża (27.12.2026). Porównanie 480 meczów przed i po, te same ziarna 7 i 8: mediana meczu została przy około 14,4 min, a żadna rasa nie zmieniła wyniku o więcej niż 6 punktów, przy niepewności ±3–4 punktów w każdym pomiarze.

| Rasa | Przed | Po |
|---|---|---|
| Ludzie | 15% | 18% |
| Grzyby | 24% | 23% |
| Kamienny Krąg | 22% | 17% |
| Demony | 19% | 20% |
| Nieumarli | 36% | 38% |
| Bogoroby | 28% | 29% |
| Rój | 29% | 31% |
| Sieć | 30% | 28% |
| Łowcy Głów | 25% | 21% |
| Bezcieleśni | 21% | 23% |
| Paladyni Świtu | 24% | 30% |
| Księżycowe Elfy | 26% | 24% |

## Śnieżyca i Wulkan w 0.14.0

240 meczów na mapę, ziarno 9701. Na Wulkanie lotnicy omijają już lawę. Jedna kratka może się mylić o około 10 punktów.

| Rasa | Śnieżyca | Wulkan |
|---|---|---|
| Ludzie | 18% | 24% |
| Grzyby | 30% | 30% |
| Kamienny Krąg | 24% | 32% |
| Demony | 19% | 16% |
| Nieumarli | 29% | 21% |
| Bogoroby | 30% | 16% |
| Rój | 28% | 27% |
| Sieć | 37% | 23% |
| Łowcy Głów | 19% | 36% |
| Bezcieleśni | 28% | 17% |
| Paladyni Świtu | 19% | 33% |
| Księżycowe Elfy | 20% | 22% |

## Gdzie są liczby

- `Kin.cs`, `strength`: zdrowie i atak zwykłych żołnierzy sześciu nowych ras w procentach (Rój 102, Sieć 87, Łowcy 85, Bezcieleśni 92, Paladyni 116, Elfy 110). Bohaterowie są poza tym.
- `Lands.cs`, `Climate` i `Vigour`: poprawki zdrowia i ataku ras na mapach, najwyżej 10%.
- `Campaign.cs`, `startEdge` i `lastEdge`: wsparcie w kampanii dla ras, które wolno się rozkręcają.

## Co się zmieniło przy strojeniu

| Rasa | Zmiana |
|---|---|
| Rój | mutacje po 25, 90, 200, 380 i 650 zabitych, mocniejsze Urodzaj, Instynkt i Żywy śluz |
| Łowcy Głów | 28% szansy na trofeum, 8 punktów na start, mocniejszy Strażnik i Cichy strzelec |
| Bezcieleśni | bestie ze Stada tańsze o 30%; po przeniesieniu Prastarego za zamek wojsko silniejsze o 4 punkty |
| Paladyni i Elfy | lista na końcu [[47 Paladyni Świtu i Księżycowe Elfy]] |

Na Rozdarciu mecz jest krótki, a Rój i Bezcieleśni rosną wolno. Bez pomocy wygrywali tam 9% i 4%. Dlatego na tej mapie mutacje przychodzą szybciej, a każde trzęsienie dodaje po 6 dusz do każdej urny.

## Kampania

Misje nowymi rasami wygrywa komputer grający za gracza w 41–100% prób. Wrogami w kampanii nadal jest tylko pięć pierwszych ras. W starszych rasach trudne miejsca zostały: demony w misji bagno-3 (8%) i Kamienny Krąg w bagno-3 i gory-2 (25%).
