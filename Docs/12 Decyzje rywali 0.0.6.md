# Decyzje rywali 0.0.6

[[00 Projekt gry|Spis treści]] · [[08 Plan rozwoju]] · [[11 Cztery strony 0.0.5]]

## Co sprawdzamy

Czy gracz może wykorzystać to, że rywal wydaje złoto na obronę jednej linii i odkłada rozwój innej? W Last Stand i pojedynku przycisk **AI** pokazuje plan, uzasadnienie, koszt, rezerwę i ostatni zakup. W Last Stand kolor wybiera rywala. Nazwy linii odnoszą się do perspektywy obserwowanego rywala. W pojedynku jest jedna linia.

## Reguły próby

- Czerwoni otwierają targiem, złoci koszarami, a zieloni uzbrojeniem. W pojedynku otwarcie rywala wybiera gracz. Każdy zachowuje preferencję dla swojej specjalizacji.
- Po otwarciu rywal podejmuje maksymalnie jedną decyzję zakupową na sekundę symulacji. Obowiązują wspólne ceny, nagrody, czasy odnowienia i limity. Pauza zatrzymuje decyzje.
- Siła oddziału zależy od pozostałego życia, obrażeń, tempa ataku i ataku obszarowego. Komputer porównuje zbliżające się oddziały z lokalną obroną. Uwzględnia odległość od bazy i ubytki zdrowia koszar.
- Przy ubytku 200 HP pierwszeństwo ma naprawa zamku. Potem komputer rozważa naprawę zagrożonych koszar i posiłki na najtrudniejszej linii. Gdy wróg się zbliża, a posiłki będą niedługo dostępne, może zachować 75 złota na ich zakup.
- Spokojniejszy front pozwala inwestować w dochód, koszary lub badania. Komputer może wspierać natarcie po wykupieniu ulepszeń. Nie odbudowuje ruin.

## Test na telefonie

1. Rozpocznij Last Stand na pauzie. Otwórz AI i sprawdź pierwszy zakup każdego rywala.
2. Ulepsz lewe koszary, wznów i obserwuj czerwonych. Twoja lewa linia to ich prawa.
3. Gdy front się przesunie, sprawdź, czy rywal zmienił cel lub trzyma rezerwę. Porównaj zmianę salda z czasem ostatniego zakupu.
4. W pojedynku sprawdź, jak reaguje ten sam profil na inne otwarcie gracza.

## Wyniki symulacji

Niebiescy powtarzali plany zakupów z 0.0.5 bez napraw i posiłków. Rywale w 0.0.6 decydowali na podstawie stanu mapy. Wyniki z perspektywy niebieskich, czas według zegara bitwy.

| Plan niebieskich | 0.0.5 | 0.0.6 |
| --- | --- | --- |
| Bez zakupów | Porażka 1 min 44 s | Porażka 1 min 33 s |
| Gospodarka | Wygrana 10 min 40 s | Wygrana 5 min 22 s |
| Wojsko | Wygrana 4 min 18 s | Porażka 8 min 45 s |
| Technologie | Porażka 4 min 47 s | Porażka 3 min 18 s |

Osobna próba z nowym algorytmem także po stronie niebieskich objęła dziewięć pojedynków i trzy mecze czterech stron. Wszystkie mecze się zakończyły. W trzech meczach czterech stron niebiescy przegrali przy każdym otwarciu. To pojedyncze próby z ustalonym rozstawieniem. Przed zmianami balansu warto zamienić strony i kolejność wyboru linii przy równych ocenach.

### Próba zamiany profili

Przy tych samych trzech otwarciach niebieskich zmieniono tylko przypisanie profili do pozostałych baz w symulatorze. Kolumny podają otwarcia rywali.

| Czerwoni | Złoci | Zieloni | Wygrane niebieskich |
| --- | --- | --- | --- |
| Gospodarka | Wojsko | Technologie | 0 z 3 |
| Wojsko | Technologie | Gospodarka | 3 z 3 |
| Technologie | Gospodarka | Wojsko | 0 z 3 |

W APK pozostaje pierwszy układ. Wynik zależy od rozmieszczenia profili w tych próbach. Nie przesądza o przewadze konkretnego narożnika ani o skuteczności gracza.
