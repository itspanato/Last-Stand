# Pięć mechanik 0.6.0

[[00 Projekt gry|Spis treści]] · [[13 Bohaterowie 0.0.7|Bohaterowie]] · [[24 Demony|Demony]]

> [!note] Wersja 0.6.0 · 24 grudnia 2026
> Gałąź `feature/moce-i-balans`, od wersji 0.5.0. Piotr zatwierdził pięć pomysłów i zlecił ich zrobienie razem z balansem. Liczby i drobne decyzje poniżej są propozycjami do oceny po graniu.

## Zaklęcie zamku

Mocne uderzenie obszarowe przy własnym zamku. Ratuje przed jedną wielką falą, nie przed całym oblężeniem.

- Gotowe po 1:15, potem co 2:30. **Nic nie kosztuje**, omija pancerz i nie rani budynków.
- Siła rośnie z poziomem murów, a pod koniec długiego meczu słabnie razem z wieżami.
- Bez wrogów w zasięgu nie da się go zmarnować.

| Rasa | Zaklęcie | Działanie |
| --- | --- | --- |
| Ludzie | Deszcz strzał | 6 salw przez 3 s wokół zamku |
| Lud Grzybni | Chmura zarodników | 6 s, spowalnia i osłabia, wyrasta 5 grzybków |
| Kamienny Krąg | Gniew kamieni | jeden wstrząs i 2,5 s ogłuszenia |
| Demony | Piekielna szczelina | najmocniejsza, ale obejmuje tylko zagrożoną drogę |

Klawisz leży nad paskiem many. Zaklęcie jest też pierwsze na stronie „Obrona”, którą otwiera alarm o ataku.

## Superbroń

Od **10. minuty**, za **700 złota**. Leci 15 s i wszyscy widzą cel: odliczanie pod paskiem zamku, krąg na ziemi i migający znak na minimapie.

- Zabiera 35% pełnego zdrowia zamku, a z każdą minutą meczu o 12 punktów więcej, najwyżej 80%.
- Zabiera też 50% zdrowia koszar i 200 HP każdemu obrońcy w pobliżu.
- Następny strzał tej samej strony po 90 s.
- **W jeden zamek leci naraz jeden pocisk, a po trafieniu cel ma 15 s spokoju.** Bez tej zasady trzej rywale burzyli zdrowy zamek w kilka sekund.
- Gdy cel upadnie wcześniej, złoto wraca.

| Rasa | Superbroń | Dodatek |
| --- | --- | --- |
| Ludzie | Płonący głaz | koszary tracą 80% zamiast 50% |
| Lud Grzybni | Wielki kapelusz | zostawia 5 grzybków |
| Kamienny Krąg | Spadający menhir | ogłusza obrońców na 3 s |
| Demony | Czaszka zagłady | zostawia spętanego demona |

## Walka o środek

Prastary, kamienny olbrzym, budzi się na środku mapy czterech stron w 3. minucie, a potem 2:30 po każdej śmierci. Z czasem jest silniejszy.

- Nagrodę bierze strona, która zadała mu **najwięcej ran**, a nie ta, która trafiła ostatnia.
- Do wyboru w 15 s: **złoto** (150 i 10 za każdą minutę meczu) albo **potwór** z 60% zdrowia, który idzie środkiem na zamek naprzeciwko. Bez wyboru wpada złoto.
- W pojedynku i na Rozdrożu potwora nie ma. Rozdroże to klasyczna mapa bez dodatków, a na pozostałych mapach czterech stron Prastary budzi się jak dawniej (`Battle.Haunted`).

## Drugi perk

Od **6. minuty** każda strona wybiera drugi perk z pozostałych pięciu swojej rasy. Wybór zatrzymuje bitwę i można go odłożyć. Nowe oddziały dostają go od następnej fali, bohater od razu, a wojsko w polu zostaje przy starym.

## Linia bohatera

Na stronie „Bohater” dotknięcie linii daje rozkaz. Bohater wraca pod zamek bez walki, o 35% szybciej, i rusza nową linią. Rozkaz jest darmowy, a kosztem jest czas poza walką.

## Rywale

Komputer rzuca zaklęcie dopiero na dużą falę albo przy ginącym zamku. Superbroń kieruje w zamek, który od niej padnie, a poza tym w najsilniejszego rywala. Bohatera przerzuca na linię w dużych kłopotach albo do potwora. Każdy rywal bierze inny drugi perk.

## Pomiary

Komputer grał sam ze sobą na mapie czterech stron, każda rasa raz. Równy wynik to 25%.

| Ludzie | Lud Grzybni | Kamienny Krąg | Demony |
| --- | --- | --- | --- |
| 24% | 28% | 23% | 26% |

To średnia z 1000 meczów w czterech seriach (błąd około 1,5%). W ostatnich 200 meczach Krwawy Pakt był już złagodzony. W pojedynczej serii rasa potrafi odejść od średniej o 5 punktów.

- **Długość:** połowa meczów kończy się przed 14,5 min, a 80% mieści się między 13 a 16 min. Żaden nie trwał 20 minut. W 0.5.0 co dwudziesty trwał dłużej.
- **Powrót do gry:** strona prowadząca w 10. minucie wygrywa 35–41% meczów. Równy wynik to 25%, więc przewaga pomaga, ale nie przesądza.
- **Dwie rasy na mapie** (po dwie strony każdej, 48 meczów na parę, błąd 4%): ludzie 23% i grzyby 27%, ludzie 28% i demony 22%, grzyby 20% i demony 30%, kamienie 25% i demony 25%.
- **Perki:** pierwszy i drugi wybór razem dają od 17% do 33%. W 0.5.0 było od 7% do 42%. Najmocniejsze są Pniaki, Przywoływacz i Purchawki.
- **Krwawy Pakt** był najsłabszy (17%), więc zabiera teraz zamkowi 6% zdrowia zamiast 8%. W 200 meczach po zmianie nadal wygrywał około 17%, więc jest do obserwacji.

Co się zmieniło w liczbach, żeby to wyrównać:

- Opieńka 91 → 85 HP, Huba 303 → 285, Grzybek 51 → 46.
- Okruch 115 → 119 HP, Głaz 290 → 301 i atak 22 → 23, Rogacz 280 → 274 HP.
- Obóz daje więcej złota z perkami Wojenne Obozy (5) i Menhiry (4).

Pomiary grał komputer, nie człowiek. Zaklęcie zamku i rozkazy bohatera w rękach gracza mogą być warte więcej.

## Bohaterowie 0.6.1

Piotr zauważył po graniu, że bohaterowie są bardzo słabi. Pomiar to potwierdził: bohater zadawał 4–7% obrażeń swojej strony, a Król Borowik i Azar ginęli średnio po 17–21 s.

| Bohater | Zdrowie na 1. poziomie | Atak na 1. poziomie | Za poziom | Inne |
| --- | --- | --- | --- | --- |
| Strażnik | 160 → 325 | 13 → 28 | +80 HP, +9 ataku | strzela co 0,8 s zamiast 1 s, rani też wrogów tuż obok celu |
| Król Borowik | 260 → 720 | 20 → 32 | +195 HP, +8 ataku | |
| Serce Kręgu | 260 → 720 | 12 → 32 | +178 HP, +10 ataku | fala co 1,6 s zamiast 2,4 s i szersza, o jedną warstwę aur więcej |
| Azar | 210 → 460 | 21 → 32 | +122 HP, +7 ataku | |
| Nerga | 120 → 225 | 15 → 23 | +60 HP, +8 ataku | |

Ceny, czas powrotu i limit poziomów się nie zmieniły.

| Co zmierzono | Przed | Po |
| --- | --- | --- |
| Udział bohatera w obrażeniach strony | 4–7% | 12–15% |
| Życie Strażnika / Borowika / Serca / Azara / Nergi | 65 / 17 / 29 / 21 / 50 s | 93 / 30 / 61 / 35 / 65 s |

Krwawy Pakt obniża teraz ceny o 25% zamiast 22%.

**Balans 0.6.1** (800 meczów, błąd około 1,5%): ludzie 26%, Lud Grzybni 26%, Kamienny Krąg 22%, demony 26%. Połowa meczów kończy się przed 14,6 min, a lider z 10. minuty wygrywa 33–40%. Perki dają od 17% (Gasiciele) do 36% (Bliźniacza Więź). Bliźniacza Więź zyskała najwięcej, bo wzmacnia samych bohaterów, więc jest do obserwacji. Pomiary wyżej dotyczą wersji 0.6.0.

## Gdzie co jest

- Zasady: `Assets/Scripts/Powers.cs` (zaklęcie, superbroń, potwór), `Abilities.cs` (drugi perk), `Hero.cs` (rozkaz). Decyzje rywali: `Commander.cs`.
- Teksty: `Folk.cs`. Ekrany: `BattleHud.cs`, `Drawer.cs`, `Screens.cs`. Efekty: `Storms`, `Dooms` i `Lair` w `View/Battlefield.cs`.
- Modele: `Art/Blender/Mapa/potwor.py`, ikony i pociski w `Art/Blender/UI/ikony.py`.
- Symulator wyłącza pojedyncze zasady czwartym argumentem, na przykład `240 cztery 11 "broń,perk"`.
- Zdjęcia: `Shots.Player`, potem gra z `-only moce` albo `-only klik` i `-rasa …`.
