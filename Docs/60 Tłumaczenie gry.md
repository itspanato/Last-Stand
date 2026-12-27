# Tłumaczenie gry

[[00 Projekt gry|Spis treści]] · [[39 Przed premierą]] · [[58 Wersja 0.14.0]]

Gałąź `feature/tlumaczenie`. Gra umie działać w wielu językach, a tłumaczyć można po kawałku i przerwać w każdej chwili. Angielski plik jest założony i pusty: 1558 tekstów, około 37 tysięcy znaków.

## Zasada

- Kod gry dalej składa wszystkie teksty po polsku. Podmienia je jedno miejsce, tuż przed narysowaniem napisu (`Skin.Text`). Nowe ekrany nie wymagają niczego dodatkowego.
- Każdy język to jeden plik w `Assets/Resources/Jezyki`. Pod polskim tekstem stoi tłumaczenie.
- Czego brakuje w pliku, to zostaje po polsku. Zepsuty wpis gra pomija.
- Język z wierszem `gotowy: nie` nie istnieje dla gracza. Dopiero gotowy dodaje w menu przycisk języka.
- Przy pierwszym uruchomieniu gra bierze język telefonu. Gdy go nie ma, bierze angielski, a bez angielskiego polski. Polski telefon zawsze zaczyna po polsku.

## Jedna porcja

Polecenia uruchamia się w głównym folderze gry.

1. `dotnet run --project Tools/Tlumacz -- porcja en 60 > porcja.txt` wypisuje 60 następnych tekstów razem z nazwami przetłumaczonymi wcześniej.
2. Pod każdym `>` trzeba dopisać tłumaczenie po `<`. Puste zostaje na później.
3. `dotnet run --project Tools/Tlumacz -- wstaw en porcja.txt` sprawdza porcję i zapisuje ją w grze. Złe wpisy odrzuca i wymienia.
4. Zapis w gicie. Można skończyć na dziś.

Działy idą od nazw do opisów, żeby nazwa jednostki była wszędzie taka sama. Jeden dział wybiera się słowem na końcu: `porcja en 60 Samouczek`.

| Polecenie | Co robi |
|---|---|
| `stan` | postęp w każdym dziale i nowe teksty, których nie ma jeszcze w plikach |
| `zbierz` | dopisuje do plików teksty z kodu, gotowe tłumaczenia zostają |
| `sprawdz en` | wstawki, powtórzenia, polskie litery i za długie teksty |
| `gotowy en`, `ukryj en` | pokazuje język w menu albo go chowa; niepełnego nie pokaże |
| `nowy de Deutsch` | zakłada następny język |

Po każdej zmianie tekstów w grze trzeba uruchomić `zbierz`. Tłumaczenie zmienionego tekstu trafia na koniec pliku, a następna porcja pokazuje je jako podpowiedź.

## Zapis tłumaczenia

- `{0}`, `{1}` to liczby i nazwy, które wstawia gra. Można zmienić ich kolejność, na przykład `{0} za {1} s` na `{0} in {1} s`.
- `{0} {0:soldier|soldiers}` dobiera słowo do liczby. Trzy formy działają jak w językach słowiańskich: 1, 2–4 i reszta.
- `\n` to nowy wiersz.
- Za długi napis zmaleje, więc na przyciskach liczą się krótkie słowa.
- Czcionka gry ma litery łacińskie, cyrylicę i grecki. Chiński, japoński i koreański potrzebują innej.

## Ograniczenia

- Ten sam polski tekst ma w całej grze jedno tłumaczenie.
- Napisy złożone z małych liter, jak „atak: czerwoni”, dostają tłumaczenie nazwy małą literą.
- Nazwa i opis w sklepach to osobna praca, poza grą.

## Gdzie co jest

| Co | Gdzie |
|---|---|
| Podmiana tekstów, wzory, odmiana | `Assets/Scripts/Words.cs`, testy w `LocChecks.cs` |
| Wybór języka i pliki | `Assets/Scripts/Ui/Language.cs` |
| Zbieranie tekstów z kodu | `Tools/Tlumacz/Collect.cs`, wyjątki w `pomin.txt` |

## Sprawdzanie w grze

Gra z `Shots.Player` przyjmuje `-jezyk en`, także gdy język jest niegotowy. `-jezyk test` bierze każdy tekst z pliku w nawias i lekko wydłuża, a napisy nieznane plikowi zapisuje w `braki.txt` w folderze zdjęć. Przycisk języka sprawdza `-only jezyk -jezyk test`.
