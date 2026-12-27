# Tryb fabularny

> Ta kampania nie jest już w grze od wersji 0.13.1 i powstanie od zera. Kod i mapy są w Git pod znacznikiem `v0.13.0`.

**Grywalny szkielet · 25 grudnia 2026**

Kampania działa obok Last Stand i niczego w nim nie zmienia. Historia, złoczyńca, nazwy misji i plansza świata są tymczasowe.

## Jak to działa

- Dziewięć misji na jednej trasie: pola (2 drogi), bagna (3 drogi) i góry (4 drogi). Każda droga ma własne koszary po obu stronach.
- Zegar ma 45 minut i idzie tylko w trakcie bitwy, także przegranej, przerwanej i powtarzanej. Przy tempie 2× idzie dwa razy szybciej. Stoi na pauzie, w menu, na planszy świata i w scenkach.
- W ostatniej misji po upadku zamku wychodzi złoczyńca. Trzeba pokonać także jego. Na razie ma ciało Prastarego.
- Po terminie wrogowie zyskują 8% zdrowia i ataku na minutę.
- Odrodzenie jest dobrowolne. Można je wybrać po terminie albo po pokonaniu złoczyńcy. Mapa i zegar wracają do początku, a złoto, ulepszenia i talenty zostają.
- Każda rasa ma osobny zapis: trasę, zegar, złoto, ulepszenia i talenty.

| Rasa | Warunek |
| --- | --- |
| Ludzie | Od początku |
| Lud Grzybni | Wygrana trzecia misja dowolną rasą |
| Kamienny Krąg | Pierwsze odrodzenie |
| Demony | Pokonany złoczyńca |
| Nieumarli | Złoczyńca pokonany dwiema rasami |

W Last Stand wszystkie rasy są dostępne tak jak wcześniej.

## Gdzie co zmienić

| Co | Gdzie |
| --- | --- |
| Czas, wzrost wrogów, wymuszone odrodzenie (`ForcedMinutes`), nagrody, siła misji, ulepszenia, talenty, warunki ras | `Assets/Scripts/Campaign/Campaign.cs` |
| Rozmowy przed misjami | `Assets/Resources/Kampania/Scenki.txt`, opis formatu jest na początku pliku |
| Plansza świata | `Assets/Resources/Kampania/Mapa-Swiata.png`, proporcje 2:1; miejsca misji to `x` i `y` w `Campaign.cs` |
| Kształt dróg | `Roads` w `Assets/Scripts/Campaign/Roads.cs`, potem menu Last Stand › Kampania › Ułóż mapy misji od nowa |
| Wygląd map | `Assets/Editor/MapBuilderMissions.cs` albo ręcznie w prefabach `Mapa-…` |

Ponowne ułożenie map nadpisuje ręczne zmiany w prefabach misji oraz planszę świata.

## Pomiary

`dotnet run -c Release --project Tools/Kampania` rozgrywa każdą misję 40 razy. Komputer gra obiema stronami, a gracz ma ulepszenia, na które zwykle go stać. W próbie po 100 meczów:

- mediana długości misji to 2,3–3,9 minuty, a cała trasa bez porażek zajmuje około 28 minut z 45,
- komputer w roli gracza wygrywa od 100% na początku do 70–88% w drugiej połowie trasy,
- walka ze złoczyńcą trwa średnio 30 sekund,
- nierówno wypadają pary ras: Kamienny Krąg wygrywa z Grzybnią na Przełęczy tylko 20%, a Demony z Ludźmi w Zatopionych ruinach 20%.

Człowiek gra inaczej niż komputer, więc długość i trudność trzeba potwierdzić na telefonie. Cel to 4–6 minut na misję.

## Testy

- Zasady: `dotnet run -c Release --project Tools/Testy`.
- Klikanie: gra zbudowana przez `Shots.Player` z parametrem `-only kampania`, z opcjonalną `-rasa`.
- APK obok zwykłej gry: `PrototypeBuild.BuildCampaign`.

## Do decyzji

- Obozy na mapie świata, które dają złoto twierdzy. Złoto trafia dziś w jedno miejsce (`Save.gold`), więc obozy da się dołożyć bez przebudowy.
- Wcześniejszy projekt ([[03 Rasy i rozwój armii]]) zakładał złoto wspólne dla ras. Szkielet ma złoto osobne dla każdej rasy, zgodnie z nowszym opisem Piotra.
- Reklam tu nie ma.
