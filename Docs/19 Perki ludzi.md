# Perki ludzi

[[00 Projekt gry|Spis treści]] · [[18 Ludzie]] · [[14 Mana i perki 0.0.8]] · [[15 Obozy i balans 0.0.9]]

> [!note] Wersja 0.1.6 · 24 grudnia 2026
> Na gałęzi `feature/perki-ludzi` działa wszystkie **sześć perków**. Od 0.1.6 każdy pasuje do innej części meczu i podnosi limit ulepszeń w swojej gałęzi. Opis stanu gry i braków na końcu notatki dotyczy wersji 0.1.0, sprzed tych zmian.
>
> Wojenne Obozy działają tylko w Last Stand, bo w pojedynku nie ma obozów. Rywale grają na zmianę dwoma zestawami: Kapłani (czerwoni), Kusznicy (złoci) i Zakon (zieloni) oraz Sztandar, Gwardia i Obozy w tej samej kolejności stron. Pierwszy mecz po uruchomieniu gry to zestaw z Zakonem.

## Zasady wspólne

- Gracz wybiera **jeden z 6 perków** przed pierwszą falą. Perk działa do końca meczu.
- Cel to mecz trwający **12–15 minut**.
- Perk zmieniający jednostkę zastępuje ją wszędzie: w falach z koszar i w posiłkach.
- Rycerz i kapłan zastępują jednostki z koszar II i III, więc bez dodatkowej zasady gracz długo nie widziałby swojego perka. Dlatego **w pierwszej fali na każdej linii wychodzi jeden dodatkowy rycerz lub kapłan**. Kapłan pojawia się znowu dopiero po ulepszeniu koszar, a rycerz wychodzi w każdej z pierwszych 20 fal.
- Perk daje **2 dodatkowe poziomy ulepszeń** ponad zwykły limit w swojej gałęzi. Kosztują 850 i 1000 złota.

| Perk | Co zmienia | Najmocniejsza część meczu | Dodatkowe poziomy |
| --- | --- | --- | --- |
| 1. Zakon Rycerski | Ciężka piechota → rycerz | Początek | Walka wręcz do VIII |
| 2. Kusznicy | Łucznik → kusznik | Środek | Walka dystansowa do VIII |
| 3. Kapłani | Mag → kapłan | Koniec | Magia do VIII |
| 4. Gwardia Królewska | Piechur → włócznik | Środek | Walka wręcz do VIII |
| 5. Wojenne Obozy | Posiłki i złoto zależą od obozów | Początek | Posiłki do V zamiast III |
| 6. Sztandar Króla | Premia wokół bohatera | Koniec | Bohater do poziomu 11 zamiast 8 |

## 1. Zakon Rycerski

| | Ciężka piechota (jest) | Rycerz |
| --- | ---: | ---: |
| Życie | 350 | 330 |
| Obrażenia / odstęp ataku | 25 / 1,4 s | 34 / 1,4 s |
| Szybkość marszu | 1,6 | 2,6 |

- **Szarża.** Po przejściu co najmniej 3 jednostek mapy bez walki pierwszy cios zadaje podwójne obrażenia (68) i ogłusza cel na 1 s. Kolejna szarża jest możliwa po 8 s.
- Podwójny cios działa też na budynki i bohaterów, ale ogłuszenie nie.
- **Mocny od startu, słabiej rośnie.** Rycerz wychodzi na każdej linii w pierwszych 20 falach bez ulepszania koszar, ale Walka wręcz daje mu tylko +1 obrażeń za poziom (ciężkiej piechocie +3).
- Rycerz jest na razie konny.
- Rycerz **przejmuje obozy** tak jak ciężka piechota, ale traci jej zdolność Hart (+2 pancerza przy połowie życia).

## 2. Kusznicy

| | Łucznik (jest) | Kusznik |
| --- | ---: | ---: |
| Życie / zasięg | 75 / 6 | 80 / 6 |
| Obrażenia / odstęp ataku | 12 / 1,1 s | 14 / 2,1 s |
| Obrażenia na sekundę, 1 cel | 10,9 | 6,7 |
| Obrażenia na sekundę, 2 cele | 10,9 | 10,5 |
| Obrażenia na sekundę, 3 cele | 10,9 | 12,4 |

- **Przebicie.** Bełt trafia do 3 wrogów w linii: 100%, 60% i 30% obrażeń (14, 8 i 4). Sięga 3 jednostki za pierwszy cel.
- Budynek zatrzymuje bełt.
- Walka dystansowa daje kusznikowi +3 obrażeń za poziom, a łucznikowi +2.

Pierwsze liczby (18 obrażeń i przebicie 100%, 70% i 50%) dawały za dużą przewagę: kusznicy przeżywali rywali w 84% porównań.

## 3. Kapłani

| | Mag (jest) | Kapłan |
| --- | ---: | ---: |
| Życie / zasięg | 60 / 5 | 75 / 5 |
| Atak co 2,2 s | 30 obrażeń w promieniu 1,6 | 14 obrażeń w promieniu 1,6 |
| Na co idzie mana (30, +3/s) | +15 obrażeń wybuchu za 30 many | Leczenie za 10 many |

- **Leczenie.** Przywraca 30 HP najciężej rannemu i wszystkim rannym w promieniu 2 od niego.
- **Słabszy start, mocny koniec.** Ulepszenie Magia daje +4 do ataku i leczenia za poziom, a poziomów jest 8.
- Nie leczy kapłanów ani budynków. Leczenie nie cofa śmiertelnego ciosu.

Pierwsza wersja, bez obrażeń obszarowych, przeżywała rywali tylko w 20% porównań.

## 4. Gwardia Królewska

| | Piechur (jest) | Włócznik |
| --- | ---: | ---: |
| Liczba w fali | 3 | 2 |
| Życie | 150 | 190 |
| Obrażenia / odstęp ataku | 15 / 0,85 s | 21 / 1,1 s |
| Zasięg | 1 | 1,6 |
| Życie w fali razem | 450 | 380 |

- **Na duże cele.** +50% obrażeń przeciw ciężkiej piechocie, rycerzom i bohaterom.
- Posiłki to 2 włóczników i łucznik za **85 zamiast 75 złota**, bo taki oddział jest wyraźnie silniejszy.
- Włócznik nie przejmuje obozów.

Pierwsze liczby (240 życia i 26 obrażeń) wygrywały w symulacji 26 z 48 meczów, dlatego są niższe.

## 5. Wojenne Obozy

Pomysł Piotra: im więcej obozów kontrolujemy, tym silniejsze i częstsze jest wsparcie. W grze wsparcie to **Posiłki** z panelu Obrona: 2 piechurów i łucznik za 75 złota, co 18 s, wspólny licznik dla całej bazy. Skład rośnie z ulepszeniem Posiłki, opisanym w [[20 Ulepszenia ludzi]].

**Każdy obóz daje posiłkom +10% życia i obrażeń oraz −10% czasu odnowienia. Liczą się najwyżej 3 obozy.**

| Obozy | Życie i obrażenia | Czas odnowienia | Piechur | Łucznik |
| ---: | ---: | ---: | --- | --- |
| 0 | bez zmian | 18 s | 150 HP, 15 | 75 HP, 12 |
| 1 | +10% | 16,2 s | 165 HP, 17 | 83 HP, 13 |
| 2 | +20% | 14,4 s | 180 HP, 18 | 90 HP, 14 |
| 3–4 | +30% | 12,6 s | 195 HP, 20 | 98 HP, 16 |

- Siła jednostek ustala się w chwili wysłania. Utrata obozu osłabia dopiero następne posiłki.
- Czas odnowienia zmienia się od razu po zdobyciu lub utracie obozu, także w trakcie odliczania.
- Obóz w sporze nadal się liczy, dopóki ktoś go nie przejmie.
- Zwykłe fale i bohater nie dostają premii.
- **Szybki start:** perk ma od razu I poziom Posiłków (dodatkowy ciężki piechur bez dopłaty), jednego ciężkiego piechura więcej w pierwszej fali na każdej linii i **4 zamiast 2 złota na sekundę** z obozu.

**Skąd te liczby.** W czacie padło +6% siły, −8% czasu i limit 4 obozów. Na mapie są dokładnie 4 obozy, więc taki limit niczego by nie ograniczał. Fale gracza przechodzą na początku tylko przez 2 z nich. Do dwóch pozostałych docierają dopiero po upadku sąsiada. W typowym meczu byłoby to więc +12% siły i około 15 s, w dodatku dla 3 żołnierzy na tle 45 wysyłanych w tym samym czasie w zwykłych falach.

**Ryzyko.** Nawet przy +10% perk może być za słaby, bo posiłki kosztują złoto. Jeśli test to pokaże, pierwszą poprawką powinien być **dodatkowy ciężki piechur w posiłkach od 2 obozów**, a nie wyższe procenty.

## 6. Sztandar Króla

- Własne jednostki w promieniu **6** od żywego Strażnika mają premię, która rośnie z jego poziomem: **+1 do ataku na początku, +5 na 8. poziomie i +6 na 10. i 11.** Od 4. poziomu dochodzi +1 do pancerza. Sam bohater nie dostaje premii.
- Strażnik ze Sztandarem dochodzi do **poziomu 11**, inni do 8.
- Strażnik wraca po **10 zamiast 15 s**. Koszt powrotu pozostaje 60 złota.
- Perk zaczyna działać po przywołaniu Strażnika za 120 złota, czyli za całe złoto startowe.

W czacie padło +15% ataku i pancerza. Podstawowy pancerz każdej jednostki wynosi 0, więc procent nic by nie dał. Stałe wartości są takie same jak w badaniach Uzbrojenie i Pancerz i się z nimi sumują.

## Co jest dziś w grze

| Element | W kodzie 0.1.0 | Tylko w dokumentach lub brak |
| --- | --- | --- |
| Obozy | 4, po jednym na każdej bocznej drodze. Ciężka piechota lub Strażnik przejmuje w 2 s. Dają 3 złota co 5 s | Wpływ na wojsko |
| Wsparcie | Posiłki: 75 złota, 18 s, dowolna linia | Zależność od obozów |
| Fale | Co 6 s, po utracie koszar co 10 s. Zawsze 3 piechurów i 2 łuczników, od koszar II ciężka piechota, od III mag | Inny skład zależny od perka |
| Bohater | Strażnik, 8 poziomów, 120 złota, powrót po 15 s za 60 złota | Aura |
| Perki | Trzy wspólne dla wszystkich: Źródło, Warta, Strzelcy | Perki rasy |
| Ulepszenia | Targ I i II, koszary II i III osobno dla linii, Uzbrojenie +2, Pancerz +1 | Talenty z [[03 Rasy i rozwój armii]] dotyczą kampanii |
| Rasy | Brak. Wszystkie strony mają te same jednostki | Opis ludzi w [[18 Ludzie]] |
| Modele | Pięć postaci ludzi, tylko w osobnym podglądzie. Bitwa rysuje proste bryły | Rycerz, kusznik, kapłan, włócznik |

## Co się nie zgadza

1. **Liczba perków.** [[18 Ludzie]] mówi o 9, w czacie ustalamy 6. Notatkę trzeba będzie poprawić po decyzji.
2. **Stare perki.** Źródło, Warta i Strzelcy są nadal w kodzie. Zastąpią je perki ludzi. Ich efekty mogą wrócić jako ulepszenia (propozycja).
3. **Długość meczu.** Symulacje 0.0.9 trwały od 2 do 8,5 minuty, a [[01 Bitwa i Last Stand]] podaje 15–25 minut. Cel 12–15 minut wymaga wydłużenia meczu. W symulacjach grał komputer, więc mecz z człowiekiem trzeba zmierzyć osobno.
4. **Brak formacji.** Jednostki maszerują luzem, a z przodu stoją tylko dlatego, że mają krótszy zasięg. Perki powyżej nie wymagają formacji.
5. **Piechur już ma włócznię.** Włócznik Gwardii musi się wyraźnie różnić sylwetką, na przykład halabardą i większą tarczą.

## Czego brakuje do wdrożenia

- **Wspólne dla wszystkich perków:** nowa lista perków, ekran wyboru na 6 kart (dziś mieści 3 wiersze) i wybór perków dla trzech rywali.

## Siła perków w symulacji 0.1.6

184 mecze, w każdym 4 losowe perki. Wszystkimi stronami grał komputer, do ostatniego zamku.

| Perk | Przeżywa innych | Odpada przed 10. minutą | Wygrywa, jeśli dotrwał do 10. minuty |
| --- | ---: | ---: | ---: |
| Wojenne Obozy | 57% | 17% | 37% |
| Kusznicy | 56% | 23% | 40% |
| Sztandar Króla | 50% | 30% | 38% |
| Zakon Rycerski | 48% | 15% | 16% |
| Gwardia Królewska | 48% | 35% | 41% |
| Kapłani | 41% | 42% | 37% |

Zakon i Obozy rzadko odpadają na początku. Kapłani, Gwardia i Sztandar odpadają częściej, ale po 10. minucie wygrywają dużo częściej niż Zakon. Różnice kilku punktów procentowych mieszczą się w błędzie pomiaru.

## Kolejność wdrażania

1. **Sztandar Króla.** Najmniej zmian i brak nowego modelu. Przy okazji powstają nowa lista perków i ekran wyboru.
2. **Wojenne Obozy.** Też bez nowego modelu.
3. **Gwardia Królewska.** Głównie nowe statystyki.
4. **Kusznicy**, **Zakon Rycerski** i **Kapłani**. Każdy wymaga nowej mechaniki.

Nowe jednostki można testować na prostych bryłach, zanim powstaną modele.

## Decyzje z 23 grudnia 2026

- [x] Perk 5: +10% życia i obrażeń, −10% czasu odnowienia za obóz, limit 3 obozów.
- [x] Rycerz i kapłan wychodzą już w pierwszej fali, po jednym na każdej linii.
- [x] Perki ludzi zastępują Źródło, Wartę i Strzelców.
