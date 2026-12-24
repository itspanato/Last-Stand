# Lud Grzybni

[[00 Projekt gry|Spis treści]] · [[19 Perki ludzi|Perki ludzi]] · [[20 Ulepszenia ludzi|Ulepszenia ludzi]]

> [!note] Propozycja drugiej rasy · 24 grudnia 2026
> Wersja 0.3.0, gałąź `feature/druga-rasa`, oparta na 0.2.0. Rasa jest grywalna przeciw ludziom i przeciw sobie. Decyzje poniżej są propozycjami do oceny po graniu.

## Pomysł

Ludzie wygrywają szykiem i jakością. Grzyby wygrywają **miejscem, na którym walczą**. Każdy poległy zostawia zarodnik. Po 4 sekundach wyrasta z niego mały grzybek, chyba że wróg wcześniej zdepcze zarodnik.

- Warto bronić pola bitwy, a nie tylko wysyłać fale.
- Czar leczenia od razu dojrzewa wszystkie zarodniki na linii. Dobrze rzucony po przegranym starciu odwraca walkę.
- Przeciwnik ma odpowiedź: iść do przodu i deptać. Rycerze depczą szerzej niż piechota.
- Grzybek nie zostawia kolejnego zarodnika, a wróg nie dostaje za niego złota ani doświadczenia.

## Wojsko

Rozwój idzie tą samą drogą co u ludzi: koszary I–IV, sześć ulepszeń, dwie umiejętności do wyboru na oddział.

| Koszary | Oddział | Czym się wyróżnia | Umiejętności do wyboru |
| --- | --- | --- | --- |
| I | 4 Opieńki | słabsze od piechura, ale jest ich więcej | Bliźniaki (2 grzybki) albo Śluz (spowalnia) |
| I | 2 Kurki | strzelają zarodnikami z lejka | Chmura (obszar) albo Trucizna (4 HP/s) |
| II | Huba | kora: −30% od strzał i czarów, przejmuje obozy | Kolce (oddaje 30%) albo Pijawka (leczy się o 40% ciosu) |
| III | Muchomor | jad 6 HP/s, który omija pancerz | Gęsta chmura albo Odrętwienie (−25% ataku) |
| IV | Kania | latający parasol, atakuje z góry obszarowo | Deszcz jadu albo Cień parasola (leczy swoich) |

**Król Borowik** walczy wręcz i uderza wszystkich obok celu. Rośnie do poziomu 8, z perkiem do 11.

Każde ulepszenie doprowadzone do poziomu VI daje całej armii 2 HP/s odzyskiwania zdrowia. Ludzie dostają za to 4% ataku.

## Żywe budynki

Budynki grzybów nie są domami, tylko organizmami. Mają 80% zdrowia ludzkich murów, ale działają inaczej:

- **Grzybnia** porasta ziemię wokół zamku i koszar, a zasięg rośnie z poziomem koszar. Wojsko grzybów odzyskuje na niej 2 HP/s, a zarodniki rosną 2× szybciej.
- **Gojenie.** Budynek, który od 8 s nie dostał ciosu, odzyskuje 3 HP/s. Nie zastępuje to płatnej naprawy w czasie oblężenia.
- **Pęknięcie.** Zburzone koszary wypuszczają od razu 5 grzybków.
- **Odrastanie.** Każde koszary raz w meczu odrastają same po 90 s, z 40% zdrowia i na tym samym poziomie. Wróg stojący przy ruinach zatrzymuje licznik, więc warto ich pilnować.

| Budynek | Czym jest | Jak się rozwija |
| --- | --- | --- |
| Zamek | okratek w spróchniałym pniu | jajo, pęknięte jajo, macki, świecąca klatka |
| Koszary | gwiazdosz | rozkłada płaty, potem staje na nich jak na nogach |
| Wieża | palce diabła | pięć macek z rozerwanego jaja |
| Chata | czernidłaki | kępa wysokich dzwonów |

## Perki

| Perk | Skutek |
| --- | --- |
| Pradawne Pniaki | Pniak zamiast huby, co drugą falę od początku. Korzenie spowalniają, po śmierci 3 grzybki |
| Smardze | Smardz zamiast kurki. Jego ofiary odrastają po twojej stronie |
| Sromotniki | Sromotnik zamiast muchomora. Jad zabitego przeskakuje na sąsiadów |
| Purchawki | 3 purchawki zamiast 4 opieniek. Po śmierci wybuchają za 30 obrażeń |
| Czarcie Kręgi | Obóz daje 4 złota i co 6 s wypuszcza 3 grzybki |
| Dwór Borowika | Przy królu zarodniki rosną 2× szybciej, nikt ich nie zdepcze i wyrasta o 1 grzybka więcej |

## Rywale

Na mapie czterech stron zawsze grają dwie strony każdej rasy. Rywal tej samej rasy co gracz w każdym meczu jest gdzie indziej. W pojedynku rywal raz ma inną rasę, a raz tę samą. Swobodne testy zostały przy ludziach.

## Pomiary

Komputer grał sam ze sobą 480 meczów po dwie strony każdej rasy (równy wynik to 25%):

- ludzie wygrywali 26% ±1,5, grzyby 24% ±1,5,
- mecz trwał zwykle około 16 minut, a co dziesiąty ponad 19 minut,
- najsłabsze były perki obozowe obu ras i Gwardia Królewska, a najmocniejsi Kusznicy i Sztandar Króla.

Symulator jest w `Tools/Symulacja`: `dotnet run -c Release -- 40 2v2 7`. Mecze samych ludzi dają dokładnie te same wyniki co w 0.2.0.

## Gdzie co jest

- Zasady: `Assets/Scripts/Fungi.cs`, liczby jednostek w `UnitStats.cs`.
- Nazwy, twarze i opisy obu ras: `Assets/Scripts/Ui/Folk.cs`.
- Modele: `Art/Blender/Grzyby/jednostki.py` i `budynki.py`. `Art/Blender/podglad.py` robi zdjęcie gotowych modeli.

## Do decyzji

- Czy Lud Grzybni jest rasą od początku, czy nagrodą do zdobycia w Last Stand ([[03 Rasy i rozwój armii]] przewiduje takie rasy).
