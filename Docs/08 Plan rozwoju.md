# Plan rozwoju Last Stand

[[00 Projekt gry|Spis treści]] · [[01 Bitwa i Last Stand|Zasady bitwy]] · [[16 Pełny mecz 0.1.0|Wersja testowa]]

**Ostatnia zatwierdzona wersja** — [0.0.9](https://github.com/itspanato/Last-Stand/releases/tag/v0.0.9). Wersja 0.1.0 jest w testach.

## 0.0.X — budujemy działający mecz

Najpierw sprawdzamy mechaniki na telefonie, korzystając z prostych modeli. Poniższa kolejność jest robocza. Możemy dołożyć kolejne wersje, jeśli testy ujawnią problemy.

| Wersja | Cel | Stan |
| --- | --- | --- |
| 0.0.1 | Dwie bazy, jedna linia, automatyczne fale, kamera i panel testowy | Zatwierdzona |
| 0.0.2 | Cztery rodzaje jednostek, pociski, obrażenia obszarowe, karta jednostki, zapis konfiguracji | Zatwierdzona |
| 0.0.3 | Złoto bitewne, rozwój dochodu w zamku, koszary i technologie | Zatwierdzona |
| 0.0.4 | Budynki, naprawy, utrata koszar, obrona i płatne posiłki | Zatwierdzona |
| 0.0.5 | Cztery strony, po trzy linie, centrum i trasy po eliminacji sąsiada | Zatwierdzona |
| 0.0.6 | Przeciwnicy komputerowi zarządzający bazą i reagujący na fronty | Zatwierdzona |
| 0.0.7 | Bohaterowie, doświadczenie i ponowne przywołanie | Zatwierdzona |
| 0.0.8 | Mana, umiejętności aktywne i pasywne oraz perki startowe | Zatwierdzona |
| 0.0.9 | Neutralne obozy, testy przebiegu całego meczu i wstępny balans | Zatwierdzona |

## 0.1.0 — pierwszy pełny mecz Last Stand

Po skompletowaniu mechanik w 0.1.0 przeznaczamy czas na poprawki całego meczu przed dalszą rozbudową gry.

Na telefonie można wybrać perk, rozegrać mecz przeciw trzem komputerowym rywalom, wygrać lub przegrać i zacząć następny. Wszystkie główne mechaniki trybu klasycznego działają razem. Kampania, pełna lista ras i multiplayer pozostają poza tym kryterium.

## 0.1.X — sprawdzamy rozgrywkę i docelowy wygląd

Przygotowujemy reprezentatywny fragment gry w docelowej jakości (vertical slice). Ten etap trwa tyle iteracji, ile potrzeba. Jeśli działa źle, wracamy do projektu mechaniki lub wyglądu przed produkcją kolejnych map i ras.

- [ ] **Decyzje gracza.** Po kilku meczach potrafimy wskazać momenty, w których zmiana wydatków lub obrona innej linii odmieniła wynik. Sprawdzamy też możliwość powrotu po słabym początku.
- [ ] **Tempo.** Mierzymy długość meczu, czas oczekiwania na decyzje i długość końcówki. Oceniamy, czy po porażce chce się zagrać ponownie.
- [ ] **Grafika.** Kilka jednostek, koszary, zamek i fragment otoczenia pokazują docelowe proporcje, materiały, światło, animacje i efekty. Porównujemy je z [[06 Kierunek graficzny|koncepcjami]] na ekranie telefonu.
- [ ] **Kamera i interfejs.** Rozpoznajemy strony i role jednostek po oddaleniu. Da się dostrzec zagrożenie poza kadrem, przejść do niego i kupić ulepszenie bez gubienia sytuacji. Zobacz [[07 Kamera i trzy fronty]].
- [ ] **Dźwięk.** Próbki walki, sygnały interfejsu i motyw muzyczny pasują do świata. Alarm odróżnia się od odgłosów bitwy.
- [ ] **Wydajność.** Sprawdzamy pełny mecz z czterema armiami i docelową oprawą przykładowego fragmentu. Zapisujemy urządzenie, liczbę jednostek, spadki FPS i zachowanie po dłuższej grze.
- [ ] **Rozbudowa.** Na próbę dodajemy jednostkę, umiejętność i wariant mapy. Odnotowujemy, co wymagało zmian we wspólnym kodzie.

## 0.2.0 — decyzja o zatwierdzeniu fundamentów

Autor gry ocenia wersję na telefonie. Wspólnie zatwierdzamy zasady meczu, wygląd, kamerę, sterowanie, interfejs, wydajność i sposób dodawania zawartości. Otwarte problemy zapisujemy z decyzją, które blokują przejście dalej. Duże zmiany pozostają możliwe po 0.2.0, ale mogą wymagać przerobienia wielu gotowych elementów.

## Dalszy kierunek

| Etap | Główny rezultat |
| --- | --- |
| 0.2.X | Pierwsza kompletna rasa i sprawdzony sposób tworzenia kolejnych jednostek, budynków oraz map |
| 0.3.X | Cztery rasy startowe |
| 0.4.X | Fundament kampanii i różne cele misji |
| 0.5.X | Rozwój armii, talenty i błogosławieństwa |
| 0.6.X | Mapy, misje i historia kampanii |
| 0.7.X | Pełna oprawa graficzna, dźwięk i interfejs według przyjętego wzorca |
| 0.8.X | Dobrowolne reklamy i integracje Androida |
| 0.9.X | Beta, optymalizacja i przygotowanie do premiery |
| 1.0.0 | Premiera w Google Play |

Co trzeba zrobić przed 1.0.0: [[39 Przed premierą]].

## Wersjonowanie

Prace bieżące prowadzimy na `develop`. Większe funkcje i poprawki mogą powstawać na `feature/...` i `fix/...`. Po testach i akceptacji autora przenosimy zatwierdzoną wersję na `main`, oznaczamy tagiem i publikujemy na GitHubie APK z opisem zmian. Do wydania trafia ten sam plik, który przeszedł testy.
