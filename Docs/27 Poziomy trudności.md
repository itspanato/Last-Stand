# Poziomy trudności

[[00 Projekt gry|Spis treści]] · [[12 Decyzje rywali 0.0.6|Decyzje rywali]] · [[25 Pięć mechanik 0.6.0|Pięć mechanik]]

> [!note] Wersja 0.7.1 · 25 grudnia 2026
> Gałąź `feature/poziomy-trudnosci`. Piotr uznał dotychczasowego przeciwnika za dosyć ciężkiego. Zostaje on jako poziom zaawansowany, a obok jest jeden łatwiejszy, średni.

## Zasada

| Poziom | Jak gra komputer |
| --- | --- |
| Zaawansowany | Tak jak w 0.7.0: może wydać rozkaz co sekundę |
| Średni | Po każdym rozkazie (zakup, naprawa, posiłki, bohater, superbroń) odpoczywa 15 s |

Oba poziomy mają te same ceny, dochód, armię, perki i zaklęcia. Średni rywal nie jest więc sztucznie osłabiony, tylko wolniej naprawia, broni się i rozwija.

Te dwa poziomy dotyczą zwykłej gry. [[55 Drabina trudności|Drabina]] ma własne przerwy i dodatkowe zasady.

## Wybór

Przełącznik „Rywale” jest w menu głównym nad przyciskiem Graj. Działa w bitwie czterech stron i w pojedynku, a gra go zapamiętuje. Nowy gracz zaczyna od średniego. Poziom widać w menu pauzy i w wynikach.

## Pomiary

Gracza udawał komputer, który wydaje rozkaz najwyżej co podaną liczbę sekund. Każda wartość to 120 meczów, w każdym cztery różne rasy. Przy czterech równych stronach wychodzi 25%.

| Tempo gracza | Wygrane z zaawansowanymi | Wygrane ze średnimi |
| --- | --- | --- |
| co sekundę | 24% | 98% |
| co 10 s | 3% | 79% |
| co 15 s | nie mierzono | 21% |

- Połowa meczów ze średnimi kończy się przed około 11 min, z zaawansowanymi przed około 14–15 min.
- Siła jest bardzo czuła na przerwę: przy 10 s gracz działający co 10 s wygrywał 28% z 60 meczów, przy 12 s 42% ze 120. Do strojenia służy jedna liczba, `Commander.Pause`.
- To nie jest pomiar żywego gracza. Czy średni jest naprawdę średni, pokaże dopiero granie.

Symulator: `dotnet run -c Release --project Tools/Symulacja -- 120 piec 21 "skrót średni" 15 10`, na końcu przerwa rywala i przerwa gracza w sekundach.
