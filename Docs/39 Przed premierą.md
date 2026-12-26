# Przed premierą

[[00 Projekt gry|Spis treści]] · [[08 Plan rozwoju|Plan rozwoju]] · [[05 Otwarte decyzje|Otwarte decyzje]]

> [!note] Lista rzeczy do zrobienia · stan z 26 grudnia 2026
> Premiera to publikacja w Google Play. Wymagania Google sprawdzone tego dnia, linki są na dole. Przed wysłaniem gry trzeba je sprawdzić jeszcze raz, bo się zmieniają.

**Wymagane** znaczy, że bez tego Google nie wypuści gry albo gra złamie zasady. **Propozycja** to rada, którą można odrzucić.

## 1. Decyzje Piotra

- [x] Połączyć Chwałę, wyniki i Rozdarcie z nowymi rasami: decyzja Piotra, wersja 0.13.0 ([[53 Wersja 0.13.0]]).
- [ ] Czy Bogoroby wchodzą na premierę, czy w późniejszej aktualizacji?
- [ ] Które rasy są darmowe na start? Dziś: ludzie, grzyby i Kamienny Krąg.
- [ ] Tytuł gry. „Last Stand" to nazwa robocza, a w sklepach są już gry o podobnych nazwach.
- [ ] Wiek graczy. Jeśli grupa obejmuje dzieci poniżej 13 lat, dochodzą zasady Google dla rodzin i ograniczenia reklam.
- [ ] Reklama za bohatera w Last Stand. [[04 Reklamy i druga szansa]] mówi „bez reklam dających przewagę w Last Stand", więc wypożyczany bohater nie może być silniejszy od darmowego albo trzeba zmienić tę zasadę.
- [ ] Zbieranie danych: od dnia premiery czy w pierwszej aktualizacji?
- [ ] Czy gra ma mieć angielską wersję? Dziś teksty są po polsku.

## 2. Gra

- [x] Połączyć osobne kopie w jedną wersję: gałąź `feature/wersja-0.13.0`.
- [x] Policzyć balans od nowa po połączeniu: [[52 Balans dwunastu ras]].
- [ ] Sprawdzić na telefonie Chwałę, sklep, bohaterów, wyniki i Rozdarcie. Dotąd były sprawdzane tylko na komputerze.
- [ ] Sprawdzić grę na prawdziwym Galaxy A13: czy się instaluje i czy jest płynna. Dotąd tylko emulator.
- [ ] Zmierzyć na słabszym telefonie pełny mecz: płynność, nagrzewanie i bateria.
- [ ] Sprawdzić aktualizację ze starszej wersji: czy zostają Chwała, kampania i ustawienia.
- [ ] Skończyć kampanię albo oznaczyć ją jako wczesną. Historia, złoczyńca, nazwy misji i plansza świata są tymczasowe.
- [ ] W sklepie bohaterów jest napis „Nowi bohaterowie wkrótce". Dodać choć jednego albo ukryć zakładkę na premierę.

## 3. Reklamy

Dziś reklamę udaje czarny ekran na 3 sekundy (`Ads.Show`).

- [ ] Założyć konto reklamowe, np. AdMob, i podłączyć prawdziwą reklamę z nagrodą.
- [ ] Obsłużyć brak internetu i brak reklamy. Bohatera gracz dostaje dopiero po obejrzeniu całej.
- [ ] **Wymagane z AdMob:** okno zgody na reklamy dla graczy z Europejskiego Obszaru Gospodarczego, Wielkiej Brytanii i Szwajcarii oraz miejsce w ustawieniach, w którym można ją zmienić.
- [ ] W testach używać tylko reklam testowych.

Jeśli reklam nie będzie na premierę, wypożyczanie trzeba wyłączyć albo dać za darmo.

## 4. Zbieranie danych innych graczy

Po co: żeby widzieć, która rasa na której mapie wypada tragicznie.

Gotowe na `feature/wyniki`, opis w notatce „43 Wyniki i pomoc na mapach" na tej gałęzi:

- [x] Zapis meczów na telefonie i ekran Wyniki.
- [x] Losowy numer gracza, bez imienia, konta i danych telefonu.
- [x] Kolejka, która czeka na internet, i cofanie zgody w kodzie.
- [x] Program, który łączy dane wielu osób i odrzuca zepsute zapisy.

Do zrobienia:

- [ ] Serwer z bazą, najlepiej w Unii Europejskiej. Przyjmuje paczki meczów, sprawdza je, pomija powtórki i ma limit wysyłek.
- [ ] Usuwanie danych gracza na jego prośbę. Gracz musi widzieć w grze swój numer, bo inaczej nie da się znaleźć jego meczów.
- [ ] Wysyłka z gry, podpięta do `Chronicle.Courier`.
- [ ] Ekran z pytaniem o zgodę i wyłącznik w ustawieniach. Odmowa niczego w grze nie zabiera. To osobna zgoda niż na reklamy.
- [ ] Ustalić, jak długo trzymamy dane, i wpisać to do polityki prywatności.
- [ ] Wpisać tę wysyłkę do formularza o danych w Google Play.
- [ ] Próba całości z kilkoma telefonami: zgoda, mecz bez internetu, wysłanie, cofnięcie zgody, usunięcie.
- [ ] Później: lista pomocy dla ras pobierana z serwera, żeby poprawka nie wymagała nowej wersji.

## 5. Prywatność

- [ ] **Wymagane, nawet gdy gra nic nie zbiera:** polityka prywatności na publicznej stronie (nie PDF), z linkiem w Google Play i w samej grze. Podaje kontakt, zbierane dane, komu je przekazujemy, jak długo je trzymamy i jak je usunąć.
- [ ] **Wymagane przed testem zamkniętym:** formularz o bezpieczeństwie danych. Obejmuje też dane, które zbiera dostawca reklam.
- [ ] Dać politykę do sprawdzenia komuś, kto zna RODO (propozycja).

## 6. Paczka dla Google Play

- [x] Gra jest zrobiona pod Androida 16 (API 36), czyli tak, jak Google wymaga od 31 sierpnia 2026.
- [x] Biblioteki w paczce 0.11.0 są przygotowane na strony pamięci 16 KB. Po dodaniu reklam sprawdzić ponownie.
- [ ] **Wymagane:** budować plik AAB. Dziś `PrototypeBuild.cs` robi tylko APK.
- [ ] **Wymagane:** własny klucz podpisu. Paczka 0.11.0 jest podpisana kluczem testowym. Klucz i hasło zapisać w dwóch bezpiecznych miejscach, poza GitHubem.
- [ ] Potwierdzić identyfikator `com.laststand.game`. Po publikacji nie da się go zmienić.
- [ ] Zmienić kompilację IL2CPP z `Debug` na `Release`, żeby gra działała szybciej.
- [ ] Zmieniać numer wersji i paczki przy każdym wysłaniu. Dziś są wpisane na stałe w `PrototypeBuild.cs`.
- [ ] Zbieranie informacji o awariach (propozycja). Na początek wystarczą raporty z Google Play.

## 7. Konto i strona w Google Play

- [ ] **Wymagane:** konto dewelopera, jednorazowa opłata i potwierdzenie tożsamości. Na koncie osobistym Google pokazuje publicznie imię i nazwisko, kraj i e-mail, a gdy gra zarabia, także pełny adres.
- [ ] **Wymagane:** sprawdzić w konsoli, czy nazwa pakietu gry jest zarejestrowana. Google zwykle robi to sam.
- [ ] **Wymagane:** krótki opis (do 80 znaków) i pełny opis.
- [ ] **Wymagane:** ikona 512×512, grafika 1024×500 i co najmniej 2 zrzuty z telefonu. Lepiej dać co najmniej 3 poziome w 1920×1080, bo wtedy Google może polecać grę. Znak gry 512×512 już jest.
- [ ] **Wymagane:** ankieta o treści (kategoria wiekowa), grupa docelowa i informacja, czy są reklamy.
- [ ] Krótki film z gry (propozycja).
- [ ] Spisać pochodzenie wszystkich grafik i czcionek. Dźwięk i muzyka są własne, bez cudzych nagrań.

## 8. Testy z ludźmi

- [ ] Najpierw 3–5 znajomych bez instrukcji (propozycja). Patrzeć, gdzie się gubią i czy chcą zagrać drugi raz.
- [ ] **Wymagane dla kont osobistych założonych po 13 listopada 2023:** test zamknięty, w którym co najmniej 12 osób bierze udział przez 14 dni bez przerwy. Zaprosić około 20, bo ktoś odpadnie.
- [ ] Zbierać uwagi i zapisywać, co zmieniliśmy. Google pyta o to we wniosku o dostęp do publikacji.
- [ ] Złożyć wniosek. Odpowiedź przychodzi zwykle w ciągu 7 dni, czasem później.
- [ ] Poprawić to, co wyszło w testach.

Od startu testu do zgody na publikację trzeba liczyć co najmniej 3 tygodnie.

## 9. Dzień premiery

- [ ] Ostatnia próba na telefonie dokładnie tej wersji, która idzie do sklepu.
- [ ] Zapisać wersję na `main` i na GitHubie.
- [ ] Mieć wybrane miejsce na opinie graczy i odpowiedzi na nie.
- [ ] Codziennie przez pierwszy tydzień sprawdzać awarie, opinie i, jeśli działa, serwer z wynikami.

## Kolejność

1. Decyzje i jedna wersja gry.
2. Próby na telefonach i z kilkoma znajomymi. Równolegle założyć konto w Google Play.
3. Reklamy, zgody i polityka prywatności. Serwer też, jeśli dane mają być od premiery.
4. Plik AAB, klucz i strona w sklepie.
5. Test zamknięty, wniosek i premiera.

## Źródła

- [Testy na nowych kontach osobistych](https://support.google.com/googleplay/android-developer/answer/14151465?hl=en)
- [Wymagana wersja Androida](https://support.google.com/googleplay/android-developer/answer/11926878?hl=en-GB_ALL)
- [Plik AAB](https://developer.android.com/guide/app-bundle)
- [Strony pamięci 16 KB](https://android-developers.googleblog.com/2025/05/prepare-play-apps-for-devices-with-16kb-page-size.html)
- [Formularz o bezpieczeństwie danych](https://support.google.com/googleplay/android-developer/answer/10787469?hl=en)
- [Zasady dotyczące danych i polityki prywatności](https://support.google.com/googleplay/android-developer/answer/10144311)
- [Dane konta dewelopera](https://support.google.com/googleplay/android-developer/answer/13628312?hl=en)
- [Rejestracja nazwy pakietu](https://support.google.com/googleplay/android-developer/answer/16984799?hl=en)
- [Grafiki na stronie w sklepie](https://support.google.com/googleplay/android-developer/answer/9866151?hl=en)
- [Co wypełnić przed sprawdzeniem gry](https://support.google.com/googleplay/android-developer/answer/9859455?hl=en)
- [Grupa docelowa i dzieci](https://support.google.com/googleplay/android-developer/answer/9867159?hl=en)
- [Zgoda na reklamy AdMob](https://developers.google.com/admob/unity/privacy/gdpr)
