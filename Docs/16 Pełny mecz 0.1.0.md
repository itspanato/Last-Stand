# Pełny mecz 0.1.0

[[00 Projekt gry|Spis treści]] · [[08 Plan rozwoju]] · [[07 Kamera i trzy fronty]]

## Cel wersji

Pierwszy etap poprawek całego meczu Last Stand. Zasady rozwoju armii, ceny i układ mapy pozostają takie jak w 0.0.9. Wersja służy sprawdzeniu przebiegu kolejnych rozgrywek. Zatwierdzenie fundamentów pozostaje zaplanowane na 0.2.0.

## Sterowanie

- **Minimapa.** Kolory wskazują strony, większe znaczniki to zamki i bohaterowie. Biała ramka oznacza widoczny obszar. Dotknięcie przybliża wybrany punkt. Karta jednostki, obozy i raport AI czasowo zasłaniają minimapę.
- **Alarm.** Nazwa linii z wykrzyknikiem prowadzi do bazy i otwiera obronę. Powrót przywraca położenie kamery i przybliżenie sprzed alarmu. Wybranie innego celu na minimapie lub skrótu kamery zastępuje zapamiętany widok.
- **Przerwa.** Menu lub przycisk Wstecz podczas bitwy z ekonomią otwiera wybór między powrotem, restartem a wyjściem. Przejście aplikacji w tło zatrzymuje czas. Po powrocie trzeba wznowić grę. Nie ma trwałego zapisu meczu po zamknięciu procesu przez Androida.
- **Wynik.** Ekran końcowy pokazuje rozstrzygnięcie, czas, wyniki stron, własne straty, szczytową liczbę jednostek i średnią liczbę klatek na sekundę podczas aktywnej gry. Zagraj ponownie tworzy nową bitwę na pauzie w tempie 1× i otwiera wybór perka.

## Testy automatyczne

Wersja budowana w tle przez Unity sprawdza dwa kolejne mecze z tymi samymi profilami jednostek co w grze. Za niebieskich gra profil wojskowy. Test kontroluje stan początkowy, zasoby, eliminacje, aktywność bohatera, użycie many, przejmowanie obozów oraz zatrzymanie czasu po zakończeniu. Między meczami następuje reset.

| Środowisko | Perk | Wynik niebieskich | Czas gry | Szczyt jednostek |
| --- | --- | --- | --- | ---: |
| Edytor Unity | Źródło | Porażka | 4 min 18 s | 308 |
| Edytor Unity | Warta | Porażka | 2 min 46 s | 329 |

Osobne scenariusze sprawdzają zwycięstwo po upadku trzeciego wrogiego zamku, przegraną po utracie własnej bazy i remis przy jednoczesnym braku ocalałych zamków.

## Wyszukiwanie celów

W zwykłym marszu oddziały sprawdzają sąsiednie pola mapy. Obrona bazy i profile o większym zasięgu nadal używają całej listy. Kolejność rozstrzygania remisów przy jednakowej odległości pozostaje taka sama.

Próba poza Unity na komputerze obejmowała trzy mecze z różnymi perkami. Pełne przeszukiwanie zajęło łącznie około 22 sekund, a wyszukiwanie lokalne około 15 sekund. W obu wariantach otrzymano te same czasy rozstrzygnięcia, zdrowie zamków, przejęcia i zyski z obozów. Pomiary dotyczą samej symulacji bez renderowania. Wyniki rozgrywek w osobnym środowisku .NET i w edytorze Unity różniły się. Przyczyna pozostaje do sprawdzenia. Nie zakładamy identycznych powtórek na różnych urządzeniach.

## Próby na telefonie

- [ ] Zmienić kadr z centrum na boczny front i wrócić po alarmie.
- [ ] Przy 4× przejść na chwilę do innej aplikacji i sprawdzić, czy zegar pozostaje zatrzymany.
- [ ] Sprawdzić, czy po anulowaniu wyjścia zachowana jest wcześniejsza pauza lub prędkość.
- [ ] Po meczu zapisać urządzenie, tempo, czas, szczyt jednostek i średni FPS. Zanotować momenty wyraźnego spowolnienia.
- [ ] Wybrać Zagraj ponownie i sprawdzić nowy perk, 120 złota, 60 many oraz brak postępu poprzedniego bohatera.
