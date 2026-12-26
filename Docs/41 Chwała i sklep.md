# Chwała i sklep

Gałąź `feature/chwala`, od wersji 0.11.0. Chwała to stała waluta gracza: zdobywa ją w Last Stand i w kampanii, a wydaje na rasy i bohaterów. Nie kupuje siły, więc zasady meczu zostają bez zmian.

**Liczby i lista ras na start są propozycją do sprawdzenia w testach.** Wszystkie stoją na początku `Assets/Scripts/Glory.cs`.

## Skąd się bierze

| Źródło | Chwała |
|---|---|
| Mecz Last Stand, miejsca 1–4 | 100 / 60 / 40 / 25 |
| Premia za wygraną | +100 |
| Pierwszy raz pokonany złoczyńca | 500, jednorazowo |

- **Miejsce:** mecz kończy się, gdy padnie zamek gracza, więc każdy rywal, który jeszcze stoi, jest wyżej. Gdy wszystkie zamki padną naraz, gracz jest drugi.
- **Premia:** codziennie dochodzi jedna, czekają najwyżej trzy, a każda wygrana zużywa jedną. Nowy gracz zaczyna z jedną. Doba zmienia się o północy czasu telefonu. Cofnięcie zegara nic nie daje i nic nie blokuje.
- Pojedynek, swobodne testy, samouczek i porzucony mecz nie płacą.
- Oba poziomy rywali płacą tyle samo.
- Nagroda zapisuje się w chwili końca meczu, jeszcze przed ekranem wyników.

## Rasy

- Na start: ludzie, grzyby i Kamienny Krąg. Demony i nieumarli kosztują po 2500.
- Blokada dotyczy Last Stand i pojedynku. Rywale grają wszystkimi rasami od początku.
- Rasa zdobyta w kampanii od razu działa w Last Stand. Jeśli gracz kupił ją wcześniej, wraca tyle Chwały, ile wtedy zapłacił.
- W drugą stronę to nie działa: zakup nie otwiera kampanii tej rasy. Warunki kampanii są w `Campaign.Condition`.
- Gracz ze starszej wersji, który miał wybraną zablokowaną rasę, zaczyna od ludzi.

## Bohaterowie

Decyzja Piotra z 26.12.2026: bohaterów kupuje się za **1000 Chwały** albo wypożycza. Nowych bohaterów jeszcze nie ma. Obecny bohater każdej rasy jest darmowy, a para Azar i Nerga to jeden wybór.

- Bohater należy do jednej rasy. Zakup i wypożyczenie wymagają odblokowanej rasy.
- **Wypożyczenie:** jeden mecz za obejrzenie reklamy. Naraz czeka jeden wypożyczony. Zużywa się przy wyborze perku, więc wyjście przed meczem go nie zabiera, a „Od nowa” zaczyna już bez niego. Potem wraca bohater wybrany wcześniej.
- **Reklama jest zastępcza:** czarny ekran na 3 sekundy. Prawdziwą wstawia się w `Ads.Show`.
- Wybór działa w Last Stand i w pojedynku. Kampania, samouczek i rywale mają darmowych bohaterów.

### Jak dodać bohatera

1. Nowa linia w `Champions.All`: rasa, nazwa, twarz, opis, słabość i liczby. Sklep, wybór i wypożyczenie zadziałają same.
2. Własny wygląd na mapie wymaga modelu i numeru w `Fighter.Model`. Bez tego bohater wygląda jak darmowy.
3. Własna zdolność to nowa zasada w `Battle`. Zdolności darmowych bohaterów (fala Serca Kręgu, dzwon Dzwonnika, dwór Borowika, więź Azara i Nergi) są dziś przypisane do rasy, więc nowy bohater je odziedziczy, dopóki się ich nie rozdzieli.
4. U demonów nowy bohater zastępuje Azara, a Nerga zostaje. Do decyzji, gdy powstanie pierwszy.
5. Najwyżej trzech bohaterów na rasę mieści się na ekranie.

## Gdzie to widać

- **Menu:** licznik w prawym górnym rogu, dotknięcie otwiera sklep. Zielony plus znaczy, że stać gracza na rasę.
- **Wybór rasy przed meczem:** kłódka prowadzi do sklepu i z powrotem.
- **Bohater przed meczem:** złoty przycisk w lewym górnym rogu wyboru perku.
- **Wyniki:** pasek z miejscem, premią i sumą.
- **Po powrocie z kampanii:** okno z nową rasą, zwrotem albo nagrodą za rozdział.

## Pliki

| Plik | Rola |
|---|---|
| `Glory.cs` | Liczby i zasady, bez Unity |
| `Champions.cs` | Spis bohaterów i cena |
| `Ads.cs` | Reklama zastępcza |
| `GloryChecks.cs` | Testy zasad, w zestawie `Tools/Testy` |
| `Treasury.cs` | Zapis `chwala.v1` i wynik ostatniego meczu |
| `Ui/ShopScreens.cs` | Licznik, sklep, pasek nagrody, wieści |
| `Ui/HeroShop.cs` | Zakładka bohaterów, wybór przed meczem, ekran reklamy |
| `Art/UI/chwala.py` | Rysuje ikonę `Chwala.png` |

Test klikania: `Shots.Player`, potem gra z `-only chwala` albo `-only bohaterowie` (ma dwóch bohaterów na próbę, których nie ma w grze). Pozostałe testy ekranów mają wszystkie rasy i nie ruszają zapisu Chwały.

## Dalej

- Wyglądy armii i zamków, reklamy testowe i nagroda za nową rangę (200) dojdą osobno. Rangi jeszcze nie istnieją.
- Nowa rasa trafia do sklepu sama, gdy pojawi się w `Races.All`. Karty dzielą szerokość ekranu, więc od siedmiu ras sklep będzie potrzebował przewijania.
- Kolejny rozdział kampanii potrzebuje własnego klucza w `Glory.Sync`.
