# Bitwa i Last Stand

[[00 Projekt gry|Spis treści]] · [[02 Kampania|Kampania]]

## Co robi gracz podczas bitwy

Jednostki wychodzą z koszar falami, poruszają się wyznaczonymi liniami i automatycznie walczą z napotkanym przeciwnikiem. Gracz kieruje całą armią przez decyzje o rozwoju bazy, składzie i sile kolejnych fal oraz podziale zasobów między fronty.

1. Obserwuje, gdzie przesuwa się front i które koszary są zagrożone.
2. Decyduje, czy wydać dostępne środki na wojsko, ulepszenia koszar czy rozwój ekonomii.
3. Ocenia wynik starcia kolejnych fal i reaguje na decyzje przeciwnika.

**Przykład decyzji**  
Lewa linia cofa się pod własne koszary. Na prawej nasze jednostki docierają już pod bazę rywala. Złota wystarczy tylko na jedno ulepszenie. Wzmocnienie lewej strony może uratować koszary, ale inwestycja w prawą daje szansę na przełamanie obrony, zanim przeciwnik zdąży zareagować.

## Last Stand — tryb klasyczny

Inspiracją dla rytmu meczu i zarządzania kilkoma frontami jest *Survival Chaos* z Warcraft III.

- W meczu biorą udział cztery strony, w tym gracz. Każda ma trzy koszary i trzy linie frontu.
- Gracz wybiera rasę, a na początku meczu wybiera perk wpływający na strategię tej rozgrywki.
- W trakcie meczu rozwija ekonomię, ulepsza koszary oraz jednostki i walczy o przewagę na liniach.
- Neutralne obozy leżą po bokach linii. W [[15 Obozy i balans 0.0.9|0.0.9]] ciężka piechota i Strażnik zajmują je automatycznie. Obozy przynoszą złoto.
- Celem jest wyeliminowanie pozostałych stron i utrzymanie własnej bazy. Dokładne warunki eliminacji pozostają otwarte.

## Trasy fal

Koszary automatycznie wysyłają kolejne fale. Każda linia prowadzi do innego rywala.

- **Boki.** Lewa i prawa linia prowadzą do sąsiadów. Po eliminacji sąsiada oddziały idą przez jego bazę dalej po obwodzie mapy do kolejnego przeciwnika.
- **Środek.** Cztery armie spotykają się w centrum. Ocalałe jednostki zwycięskiej strony kontynuują marsz do bazy naprzeciwko ich własnej. Przykładowo armia z północy idzie na południe.

Poza obroną własnej bazy jednostki trzymają się przypisanej trasy. Los środkowej fali po eliminacji przeciwległego gracza pozostaje otwarty.

## Utrata koszar i obrona bazy

Uszkodzone budynki można naprawiać. Zniszczonych koszar nie można odbudować do końca meczu. Linia zachowuje jednak swój licznik i nadal wypuszcza fale w dłuższych odstępach. Sama utrata koszar nie eliminuje gracza.

1. **Automatyczna obrona.** Nowe oddziały przed wymarszem sprawdzają, czy wróg jest w bazie. Jeśli tak, pomagają odeprzeć atak. Po walce ruszają na własne linie.
2. **Płatne posiłki.** Gracz może wydać złoto bitewne na dodatkowych obrońców zagrożonej części bazy, bez czekania na kolejną falę.

Przykładowo po utracie prawych koszar gracz może poczekać na pomoc z lewej strony albo kupić czas, przywołując posiłki. Ręczne przenoszenie całych regularnych fal między liniami nie wchodzi do pierwszej wersji.

## Ekonomia meczu

Złoto pochodzi z dochodu pasywnego, zabójstw, obozów i większych premii za niszczenie wrogich budowli. Gracz zwiększa dochód w zamku, ulepsza każde koszary osobno i bada technologie działające na wszystkie linie. Złoto bitewne jest oddzielne od złota w menu kampanii.

## Bohaterowie

Bohater zaczyna słaby, zdobywa poziomy w trakcie meczu i po śmierci może zostać ponownie przywołany. Wczesne przywołanie daje mu więcej czasu na rozwój. Gracz decyduje, czy już teraz zainwestować w przyszłą siłę bohatera, czy najpierw wzmocnić regularne fale. Robocze zasady opisuje [[13 Bohaterowie 0.0.7|próba ze Strażnikiem]].

## Zachowanie jednostek

Jednostki domyślnie maszerują bez formacji. Strzelcy zatrzymują się w zasięgu celu i nie wycofują się. Pociski domyślnie trafiają, chyba że cel ma zdolność uniku. Bohaterowie mogą preferować określone typy celów.

Docelowo przewidujemy jednostki latające, obrażenia obszarowe, różne typy obrażeń i pancerza oraz automatyczne zdolności zużywające manę jednostki. W [[14 Mana i perki 0.0.8|0.0.8]] testujemy też manę dowódcy w meczu. Błogosławieństwa kampanii pozostają osobnym pomysłem.

Kolizje wymagają testów. Formacja ludzkiej piechoty i krótki teleport rannego elfiego łucznika do tyłu to przykłady talentów.

## Sterowanie

Gracz może dotknąć budynku lub użyć stałego panelu bazy, a po zaznaczeniu jednostki widzi jej statystyki. W grze offline można zatrzymać lub przyspieszyć symulację. Strzałka z wykrzyknikiem wskazuje atak poza kadrem. Zobacz [[07 Kamera i trzy fronty]].

## Równe warunki na starcie

Do meczu nie przechodzą złoto kampanii, poziomy jednostek, talenty, błogosławieństwa ani ewentualne premie za prestiż. Gracz z wieloma ukończonymi kampaniami nie otrzymuje przewagi statystycznej nad debiutantem. Reklamy również nie mogą wpływać na wynik meczu.

Kolejne rasy mają oferować odmienne strategie przy porównywalnej sile. Zasady ich zdobywania opisuje notatka [[03 Rasy i rozwój armii]].

## Do sprawdzenia w prototypie

- Czy na telefonie widać zagrożenie na pozostałych liniach, gdy gracz obserwuje jedną z nich?
- Czy po wydaniu złota gracz potrafi rozpoznać efekt swojej decyzji w kolejnych falach?
- Czy przy czterech armiach bitwa pozostaje czytelna i płynna na słabszym urządzeniu?

Robocza propozycja długości meczu to 15–25 minut. Zaczynamy od gry offline przeciwko komputerowi. Multiplayer rozważymy po premierze, jeśli gracze będą nim zainteresowani.
