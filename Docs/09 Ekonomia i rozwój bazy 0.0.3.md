# 0.0.3 — ekonomia, koszary i technologie

[[00 Projekt gry|Spis treści]] · [[08 Plan rozwoju]] · [[01 Bitwa i Last Stand|Ustalone zasady]]

> [!note] Wersja zatwierdzona
> Zaczynamy na pauzie, żeby spokojnie wybrać pierwszy zakup. Koszty, składy fal i terminy poniżej są wartościami do pierwszych testów. Wersja 0.0.2 pozostaje bez zmian.

## Cel testu

Gracz obserwuje jedną linię i dysponuje ograniczonym złotem. Czy warto poświęcić kilka słabszych fal, żeby potem szybciej kupować ulepszenia? Czy mając dużo ocalałych jednostek, opłaca się wzmocnić je natychmiast zamiast czekać na posiłki?

## Co już ustaliliśmy

Złoto bitewne znika po meczu. Zamek zwiększa dochód, koszary rozwijamy oddzielnie dla każdej linii, a technologie działają na całą armię. Do treningu pozostaje dostępna swobodna konfiguracja jednostek z 0.0.2.

## Zasady próby

Obie strony zaczynają z **120 złota**. Pierwsza identyczna fala wyrusza w chwili startu. Kolejne wychodzą co 6 sekund i są darmowe. Zakupy są jednorazowe, działają do końca meczu i nie resetują licznika fali. Czas liczymy według zegara bitwy, więc pauza zatrzymuje również dochód.

| Źródło złota | Wartość robocza |
| --- | --- |
| Dochód zamku | 5 złota co sekundę |
| Zabicie piechura lub łucznika | 1 złoto |
| Zabicie ciężkiego piechura lub maga | 2 złota |

Pełna podstawowa fala daje 5 złota za eliminacje. W tym samym czasie między falami zamek wypłaca 30. Nawet przy utracie frontu gracz ma więc środki na reakcję. Dochód z obozów i premie za zniszczenie budowli wprowadzimy wraz z tymi celami. Zniszczenie jedynej bazy w 0.0.3 kończy mecz.

## Zamek — dochód

| Zakup | Koszt | Dochód po zakupie | Zwrot samego ulepszenia |
| --- | ---: | ---: | ---: |
| Targ I | 120 | 7/s | 60 s |
| Targ II, wymaga I | 210 | 10/s | 70 s |

Czas zwrotu liczymy od zakupu, dzieląc koszt przez dodatkowy dochód. Targ II wymaga decyzji, czy można jeszcze raz odłożyć rozwój armii.

## Koszary — skład przyszłych fal

| Poziom | Koszt przejścia | Piechur | Łucznik | Ciężka piechota | Mag |
| --- | ---: | ---: | ---: | ---: | ---: |
| I | Start | 3 | 2 | 0 | 0 |
| II | 120 | 3 | 2 | 1 | 0 |
| III | 200 | 3 | 2 | 1 | 1 |

Kolejny poziom dodaje jednostkę od najbliższej niewysłanej fali. Żołnierze na mapie pozostają bez zmian. Maksymalny poziom daje obecny skład testowy 0.0.2. Koszary przechowują własny poziom, aby później każda z trzech linii mogła rozwijać się osobno.

## Technologie — bieżące i przyszłe jednostki

Badania kupujemy w zamku. Pierwszy test obejmuje dwa niezależne ulepszenia, każde dostępne raz. Efekt działa od następnego ataku, także na jednostki już walczące. Pociski w locie zachowują obrażenia z chwili wystrzału.

| Badanie | Koszt | Efekt |
| --- | ---: | --- |
| Lepsze uzbrojenie | 90 | +2 do ataku każdej własnej jednostki |
| Wzmocniony pancerz | 90 | +1 do pancerza każdej własnej jednostki |

Zachowujemy jeden typ obrażeń i pancerza. Badania nie zmieniają statystyk budynków. Karta powinna pokazać bazę, efekt technologii i czasowe wzmocnienie osobno. Przykładowy mag z uzbrojeniem i aktywnym efektem ma 30 + 2 + 5 = 37 obrażeń przed redukcją.

## Pierwsza minuta

Porównanie zakłada zakupy na starcie, pełne sekundy dochodu i brak nagród za eliminacje.

| Otwarcie | Pierwszy efekt | Kiedy stać nas na kolejny zakup |
| --- | --- | --- |
| Targ I | Od pierwszej wypłaty +2/s | Po 18 s mamy 126 złota na koszary II. Jeśli fala już wyszła, ciężki piechur dołączy w 24. sekundzie. |
| Koszary II | Ciężki piechur w 6. sekundzie | Po 24 s mamy 120 złota na Targ I. |
| Uzbrojenie | Pierwsza fala od razu zyskuje +2 do ataku | Zostaje 30 złota. Po 12 s wystarczy na pancerz, a po 18 s na koszary II, jeśli wcześniej nic więcej nie kupimy. |

Jeśli obie strony kupią targ i koszary w najwcześniejszym możliwym momencie, otwarcie gospodarcze daje w 60. sekundzie **48 złota więcej** przed nagrodami za walkę. Otwarcie wojskowe daje w zamian trzy wcześniejsze fale z ciężką piechotą przy zakupie po wysłaniu fali w 18. sekundzie. To konkretny punkt odniesienia do testu.

## Obsługa i przeciwnik

- Na ekranie widać saldo, dochód na sekundę i czas do następnej fali. Dotknięcie zamku lub koszar otwiera zakupy. Skróty działają także przy oddalonej kamerze.
- Każdy zakup pokazuje cenę i zmianę przed zatwierdzeniem. Niedostępny zakup pokazuje brakującą kwotę. Po zakupie widać efekt lub numer pierwszej wzmocnionej fali.
- Komputer stosuje prostą kolejność zakupów, korzystając z tych samych cen i dochodów. W testach wybieramy otwarcie gospodarcze, wojskowe lub technologiczne. Reakcje na sytuację na mapie zostawiamy na etap AI.
- Przed startem wybieramy mecz z ekonomią albo dotychczasowe swobodne testy. Darmowe fale na żądanie i ręczne premie pozostają w swobodnych testach.

## Kiedy uznamy próbę za udaną

- [ ] Na telefonie widać, ile brakuje do zakupu i kiedy wejdzie w życie.
- [ ] Zakup przy dokładnej kwocie działa raz. Zbyt małe saldo i powtórne dotknięcie nie powodują podwójnej opłaty.
- [ ] Pauza i zmiana tempa nie zmieniają dochodu za minutę symulacji. Restart przywraca oba budżety i usuwa ulepszenia.
- [ ] Porównaliśmy trzy otwarcia przeciw temu samemu przeciwnikowi. Po 60 i 120 sekundach zapisaliśmy saldo, straty, zdrowie baz i położenie frontu. Po meczu zapisaliśmy wynik i czas.
- [ ] Jeżeli jedno otwarcie wygrywa bez względu na kolejność zakupów rywala, zmieniamy pojedynczo cenę lub efekt i powtarzamy próbę.

Naprawy, płatne posiłki i zniszczalne koszary pozostają w planie 0.0.4. Pełny wpływ technologii na kilka linii sprawdzimy po dodaniu mapy czterech graczy.

## Pierwsze symulacje 0.0.3

Obie strony kupowały automatycznie przy pierwszej okazji według kolejności z gry. Jeden układ startowy, domyślne statystyki. Czasy w sekundach, wynik z perspektywy niebieskich.

| Niebiescy / czerwoni | Gospodarka | Wojsko | Technologie |
| --- | --- | --- | --- |
| Gospodarka | porażka 130,7 | porażka 99,8 | wygrana 136,0 |
| Wojsko | wygrana 101,5 | wygrana 149,3 | wygrana 99,8 |
| Technologie | porażka 120,2 | porażka 94,8 | wygrana 119,1 |

Przeciw gospodarce poniższe pary oznaczają niebieskich i czerwonych. Front to pozycja najbardziej wysuniętej jednostki każdej strony. Most leży na zerze, zamki na −14 i +14.

| Otwarcie | Czas | Złoto | Straty | HP baz | Front |
| --- | --- | --- | --- | --- | --- |
| Gospodarka | 60 | 163 / 164 | 38 / 37 | 1200 / 1200 | −0,5 / 0,4 |
| Gospodarka | 120 | 389 / 434 | 120 / 82 | 1200 / 1200 | −10,5 / −9,3 |
| Wojsko | 60 | 180 / 161 | 34 / 40 | 1200 / 1200 | 3,1 / 4,0 |
| Wojsko | 120 | mecz zakończony | 59 / 101 | 1200 / 0 | 12,6 / 14,0 |
| Technologie | 60 | 56 / 162 | 39 / 36 | 1200 / 1200 | −0,7 / 0,3 |
| Technologie | 120 | 150 / 432 | 120 / 70 | 164 / 1200 | −12,0 / −12,2 |

Wojsko pokonało obie pozostałe strategie po obu stronach mapy. Dodatkowa próba z atakiem +3 zamiast +2 dała technologiom przewagę nad gospodarką, ale nadal przegrywały z wojskiem. W APK zachowaliśmy +2. Przed zmianą balansu warto sprawdzić inne rozstawienia i kolejności zakupów.
