# Nieumarli

[[00 Projekt gry|Spis treści]] · [[24 Demony|Demony]] · [[25 Pięć mechanik 0.6.0|Pięć mechanik]]

> [!note] Piąta rasa · 25 grudnia 2026
> Gałąź `feature/rasa-nieumarlych`. Od Piotra pochodzi pomysł na rasę i na twierdzę: opuszczona katedra w stylu Notre-Dame, która popada w ruinę. Reszta zasad i wszystkie liczby są propozycjami do oceny po graniu.

## Pomysł

Zwykłe fale nieumarłych są słabe, a pancerza nie da się im kupić. Siła bierze się z poległych: **kto padnie w walce z nimi, po dowolnej stronie, zostawia kości**. Dzwon katedry podnosi wszystkie kości naraz. Najlepiej więc bić się długo w jednym miejscu i trafić z natarciem w uderzenie dzwonu.

## Dzwon i kości

- Kości leżą 32 s, na jedną stronę najwyżej 40.
- Dzwon bije co 22 s. Każdy poziom ulepszenia skraca to o sekundę.
- **Im bardziej zniszczona katedra, tym szybciej bije**, na końcu o 80%. Rasa broni się najzacieklej tuż przed upadkiem.
- Podniesiony kościotrup nie zostawia kości, a wróg nie dostaje za niego złota ani doświadczenia.
- Licznik na ekranie bitwy pokazuje czas do uderzenia, liczbę kości i tempo dzwonu.

## Budynki

| Budynek | Czym jest | Jak się rozwija |
| --- | --- | --- |
| Zamek | opuszczona katedra: jedna wieża runęła, dach się zapadł, iglica leży na dachu | nikt jej nie naprawia; brakujące części dopowiada widmowe światło, kolejno witraże, iglica z drugą wieżą i dach |
| Koszary | rozkopany grób | mauzoleum, krypta z czaszką, ossuarium objęte żebrami olbrzyma |
| Zamiast wieży | dzwonnica | dzwon kołysze się tym mocniej, im bliżej uderzenia |

Ziemia wokół katedry to cmentarz. Nie ma własnego działania, inaczej niż spaczona ziemia demonów.

## Wojsko

| Koszary | Oddział | Umiejętności do wyboru |
| --- | --- | --- |
| I | 4 ghule | Żarłoczność albo Horda |
| I | Kościany łucznik | Lodowe groty albo Długi strzał |
| II | Plugawiec | Łańcuchy albo Zszyte ciało |
| III | Nekromanta: za 30 many podnosi jedno ciało obok | Wielki wybuch albo Klątwa |
| IV | Zjawa, lata | Upiorny wir albo Eteryczna postać |

Umiejętność kosztuje 450 złota.

## Dzwonnik

Garbus z dzwonem na drągu, walczy wręcz i trafia kilku wrogów naraz. Co 8 s podnosi kości w promieniu 5. Kiedy powinien zginąć, klęka na 2 s, nikt go wtedy nie zrani, i wstaje z 45% zdrowia. Działa to raz po każdym przyzwaniu.

## Ulepszenia

Tylko pięć linii, za to dłuższych.

| Linia | Poziomy | Skutek |
| --- | --- | --- |
| Kości | 7 | atak całego wojska oprócz nekromantów |
| Nekromancja | 7 | podniesieni +10% siły, nekromanci +4 ataku |
| Dzwon | 4 | bije o sekundę częściej; najdroższa linia |
| Mury | 6 | zdrowie budynków |
| Posiłki | 3 | więcej żołnierzy w posiłkach |

## Perki

| Perk | Skutek |
| --- | --- |
| Kościany Olbrzym | Dzwon składa 7 kości z jednej linii w jednego olbrzyma |
| Dzwon Pogrzebowy | Uderzenie dzwonu rani i ogłusza wrogów stojących przy kościach |
| Lisze | Zamiast nekromantów. Podnoszą dwa ciała naraz |
| Wieczna Straż | 2 strażników zamiast 4 ghuli. Poległy strażnik wstaje jako strażnik, ale tylko raz |
| Stare Krypty | Obóz daje 4 złota i przy każdym biciu dzwonu wypuszcza 3 kościotrupy |
| Dzwonnik Katedry | Bohater podnosi kości w promieniu 8 co 5 s i wstaje z martwych co 40 s. Rośnie do poziomu 11 |

## Zaklęcie i superbroń

- **Pochód dusz:** duchy krążą wokół katedry i ranią wrogów. Kto w nim padnie, od razu wstaje po stronie nieumarłych.
- **Spadający dzwon:** obrońcy, którzy pod nim zginą, wstają jako żołnierze atakującego. Obok wychodzi 4 kościotrupy.

## Pomiary wersji 0.7.0

Komputer grał sam ze sobą, w każdym meczu cztery różne rasy z pięciu. Oczekiwana średnia to 25%.

| Seria | Ludzie | Lud Grzybni | Kamienny Krąg | Demony | Nieumarli |
| --- | --- | --- | --- | --- | --- |
| 240 meczów, strojenie | 29% | 24% | 26% | 22% | 24% |
| 150 meczów, liczby końcowe | 25% | 27% | 19% | 22% | 33% |

- Druga seria różni się od pierwszej tylko mocniejszym perkiem Stare Krypty (3 kościotrupy zamiast 2). Niepewność jednej wartości to około 4 punkty.
- Połowa meczów kończy się przed 14,7 min, żaden nie trwał 20 minut.
- **Do obserwacji:** nieumarli odpadają pierwsi w około 32% meczów, częściej niż inni. Najsłabszy perk to Stare Krypty (około 15%).
- Siła kościotrupa jest bardzo czuła: jeden punkt ataku i 4 HP potrafią zmienić wygrane z 38% na 19%.
