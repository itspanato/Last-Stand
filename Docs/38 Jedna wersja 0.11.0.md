# Jedna wersja 0.11.0

Gałąź `feature/jedna-wersja`. Łączy trzy gałęzie, które powstały równolegle z 0.9.1:

- `feature/samouczek` (0.9.2): [[34 Samouczek]],
- `feature/trzy-mapy` (0.10.0): [[37 Kopalnia, pustynia i wulkan]],
- `feature/dzwiek-muzyka`: [[36 Dźwięk i muzyka]].

Zwykła gra „Last Stand": `PrototypeBuild.Build`, paczka dla telefonów 32- i 64-bitowych ([[33 Telefony 32-bitowe]]).

## Co doszło przy łączeniu

- Kopalnia, burza i lawa mają odgłosy: ostrzeżenie przed burzą i lawą, łoskot przy zmianie lawy, dźwięk zdobycia i utraty kopalni (`BattleEar.cs`).
- W samouczku gra motyw ludzi, także gdy gracz wybrał wcześniej inną rasę.
- Menu podaje sześć map.

## Siły ras na nowych mapach

Poprawki w procentach są w `Lands.cs`: `Climate` to zdrowie żołnierzy, `Vigour` to obrażenia. Bohaterowie, zamki i trzy starsze mapy zostają bez zmian.

| Rasa | Kopalnia | Pustynia | Wulkan |
|---|---|---|---|
| Ludzie | zdrowie 103% | zdrowie 103% | zdrowie 99% |
| Grzyby | bez zmian | bez zmian | zdrowie 101% |
| Kamienie | zdrowie 97% | zdrowie 96% | zdrowie 106%, obrażenia 110% |
| Demony | zdrowie 101% | bez zmian | zdrowie 101% |
| Nieumarli | zdrowie 95% | zdrowie 99% | zdrowie 96%, obrażenia 93% |

Wygrane przed zmianą i po niej, komputer przeciw komputerowi, poziom zaawansowany. Równy wynik to 25%, niepewność ±2 punkty. Wyniki po zmianie to 500 meczów na mapę z ziarnem 77, którego nie używałem przy strojeniu.

| Rasa | Kopalnia | Pustynia | Wulkan |
|---|---|---|---|
| Ludzie | 20% → 26% | 22% → 23% | 29% → 25% |
| Grzyby | 21% → 19% | 18% → 22% | 20% → 24% |
| Kamienie | 36% → 27% | 34% → 29% | 22% → 27% |
| Demony | 19% → 23% | 26% → 25% | 20% → 21% |
| Nieumarli | 31% → 31% | 27% → 27% | 34% → 28% |

Próba innych liczb bez zmiany kodu: `Symulacja 300 piec 11 "wulkan skrót forma=99,101,106,101,96 cios=100,100,110,100,93"` (ludzie, grzyby, kamienie, demony, nieumarli).
