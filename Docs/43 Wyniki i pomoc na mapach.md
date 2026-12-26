# Wyniki meczów i pomoc na mapach

Gałąź `feature/wyniki`, od `feature/chwala`. Gra zapisuje każdy mecz Last Stand, a rasa, która na jednej mapie wypada tragicznie, może tam dostać więcej złota na start. Reszta rasy zostaje bez zmian.

Zasada od Piotra: rasy nie muszą mieć równych szans. Lekki niebalans zostaje, pomagamy dopiero tam, gdzie jest tragicznie.

## Co się zapisuje

Jeden mecz to jedna linia w pliku `wyniki.jsonl` w folderze danych gry:

- mapa, narożnik startu, poziom rywali, wersja gry, data i długość meczu,
- cztery strony: człowiek czy komputer, rasa, oba perki, bohater, miejsce, zdrowie zamku, chwila upadku, pokonani, obozy, zarobione złoto i pomoc na start,
- czy mecz jest skończony. Wyjście i „Od nowa” zapisują mecz jako przerwany. Nagłe zamknięcie gry w trakcie meczu nic nie zapisuje.

Pojedynki, swobodne testy, samouczek i kampania się nie liczą. W zapisie nie ma nic o osobie ani o telefonie. **Gra niczego nie wysyła.** Zostaje ostatnich 1000 meczów.

## Jak się liczy

- W meczu z człowiekiem liczy się tylko człowiek. Mecz kończy się, gdy padnie jego zamek, więc zwykle nie wiadomo, który rywal by wygrał.
- W meczu samych komputerów liczą się wszystkie cztery strony.
- Przerwane mecze są zliczone osobno i nie zmieniają siły ras.
- Rasę porównujemy ze średnią tej samej mapy. **Tragiczna** jest wtedy, gdy ma najwyżej 60% średniej (przy średniej 25% to 15% wygranych), co najmniej 60 gier i różnica nie jest przypadkiem (95% pewności).

## Jak dać pomoc

1. Zbierz plik: w grze Wyniki, „Kopiuj dane”, albo z symulatora.
2. `dotnet run -c Release --project Tools/Wyniki -- plik.jsonl` pokaże tabelę i wypisze gotową linię dla rasy, która tego potrzebuje. Można podać kilka plików, `wersja=` i `poziom=`.
3. Wklej linię do listy w `MapAids.cs`. `gold=25` to o jedną czwartą złota więcej, `gold=100` dwa razy więcej i to jest największa pomoc. Zaczynaj od 25.
4. Sprawdź w symulatorze i zbieraj dalej.

Program tylko podpowiada, a pomoc zawsze wpisuje człowiek. Dostaje ją każdy, kto gra tą rasą na tej mapie, także komputer. Gracz widzi ją przy wyborze rasy i w tabeli wyników.

Symulator:

- `"kopalnia zapis=plik.jsonl"` dopisuje mecze w tym samym formacie,
- `"kopalnia złoto=nieumarli:50"` próbuje pomocy bez zmiany gry, a `"kopalnia złoto=brak"` ją wyłącza.

## Wyniki symulacji

Komputer przeciw komputerowi, poziom zaawansowany, 400 meczów na mapę, ziarno 2612, lista pomocy pusta. Równy wynik to 25%, błąd ok. ±5 punktów.

| Mapa | Ludzie | Grzyby | Kamienie | Demony | Nieumarli |
|---|---|---|---|---|---|
| Rozdroże | 17% | 26% | 26% | 25% | 32% |
| Zalane bagna | 22% | 23% | 27% | 24% | 29% |
| Przełęcz lawin | 20% | 23% | 25% | 27% | 30% |
| Stara kopalnia | 28% | 21% | 30% | 21% | 26% |
| Pustynia | 24% | 24% | 26% | 24% | 26% |
| Wulkan | 26% | 25% | 29% | 20% | 26% |

Nikt nie wypada tragicznie, więc **lista pomocy jest na razie pusta**. Najsłabsi są ludzie na Rozdrożu, dlatego na nich sprawdziłem siłę pomocy (po 400 meczów, to samo ziarno):

| Złoto na start | Ludzie na Rozdrożu |
|---|---|
| zwykłe 150 | 17% |
| +50% (75) | 28% |
| +100% (150) | 35% |

Złoto działa mocno: dwa razy więcej robi z najsłabszej rasy najsilniejszą. Dlatego `Tools/Wyniki` podpowiada kroki po 25%.

## Pliki

| Plik | Rola |
|---|---|
| `MapAids.cs` | Lista pomocy |
| `Scores.cs` | Zapis meczu, liczenie i ocena, bez Unity |
| `Chronicle.cs` | Plik na urządzeniu |
| `Ui/ScoreScreens.cs` | Ekran Wyniki: tabela, ostatnie mecze, kopiowanie |
| `ScoreChecks.cs` | Testy zasad, w zestawie `Tools/Testy` |
| `Tools/Wyniki` | Zestawienie i podpowiedzi |

Test klikania: `Shots.Player`, potem gra z `-only wyniki`. Używa osobnego pliku i nie rusza wyników gracza.

## Gdy powstanie multiplayer

- Zapis jest gotowy na kilku ludzi w meczu: `Scores.Of` przyjmuje listę ich miejsc. Serwer może przyjmować te same linie, a `id` meczu chroni przed policzeniem go dwa razy.
- Wynik powinien wtedy zapisywać serwer po upadku trzech zamków, żeby znać wszystkie miejsca.
- Listę pomocy warto wtedy pobierać z serwera, żeby poprawka nie wymagała nowej wersji gry.
- Wysyłanie danych z telefonów wymaga zgody gracza i polityki prywatności.
- Wyboru jednej z trzech ras jeszcze nie ma.
