# Bohaterowie 0.0.7

[[00 Projekt gry|Spis treści]] · [[08 Plan rozwoju]] · [[12 Decyzje rywali 0.0.6]]

## Strażnik

W Last Stand i pojedynku każda strona może mieć na polu jednego Strażnika. To roboczy bohater dystansowy oznaczony koroną i złotym okręgiem. Koszt pierwszego przywołania wynosi 120 złota, tyle samo co pierwsza rozbudowa koszar lub targu. Bohater rusza od razu wybraną linią. Nie zmienia trasy na żądanie. Po śmierci można go przywołać na dowolnej własnej linii, również po utracie koszar.

| Parametr | Wartość testowa |
| --- | --- |
| Poziom początkowy / maksymalny | 1 / 8 |
| Zdrowie, atak i pancerz na starcie | 160 HP, 13 obrażeń co sekundę, 0 pancerza |
| Zasięg | 5,8 jednostki mapy |
| Priorytet | Mag w zasięgu strzału, z zachowaniem pierwszeństwa obrony bazy |
| Doświadczenie | 1 XP za wroga pokonanego przez własną stronę w promieniu 9 jednostek od żywego Strażnika |
| XP do kolejnych awansów | 4, 6, 8, 10, 12, 14, 16 |
| Awans | +45 do bieżącego i maksymalnego HP, +4 do ataku, +1 do pancerza na parzystych poziomach |
| Powrót | Po 15 sekundach bitwy za 60 złota, z pełnym HP, zachowanym poziomem i XP |

Badania ataku i pancerza działają także na Strażnika. W nowej bitwie postęp znika. Pauza zatrzymuje odliczanie. Rywale zachowują swoje otwarcia, od 24. sekundy mogą inwestować w bohatera. Przy zagrożeniu wybierają linię wymagającą obrony, w innym przypadku preferują front z największą siłą nacierających oddziałów. Podgląd AI pokazuje zakup i powrót.

## Próba na telefonie

1. Na pauzie wybierz lewą linię. Naciśnij Bohater, przywołaj Strażnika i dotknij Pokaż bohatera.
2. Wznów bitwę, sprawdź licznik XP i zmianę statystyk po awansie. Widok przywraca kadr całej mapy.
3. Po śmierci otwórz panel Bohater, wybierz inną linię i sprawdź, czy po powrocie poziom i częściowy postęp pozostały bez zmian.
4. Porównaj z otwarciem koszarami. Do oceny pozostają szybkość awansu, opłacalność powrotu i widoczność bohatera w tłumie.

## Próba bez innych zakupów

W trzech symulacjach niebiescy przywołali Strażnika od razu i ponawiali przywołanie na tej samej linii, gdy tylko było dostępne. Pierwszy awans nastąpił po 12–17 sekundach. Po minucie Strażnik na lewej linii miał poziom 6, a na środku i prawej poziom 4. We wszystkich trzech próbach niebiescy przegrali.

## Próba z rozwojem armii

W każdej próbie po otwarciu niebieskimi kierował ten sam wojskowy profil AI. Rozstawienie i profile rywali były stałe.

| Pierwszy zakup | Pierwsze przywołanie | Poziom po minucie | Wynik |
| --- | --- | --- | --- |
| Koszary | 38 s | 3 | Porażka po 2 min 47 s |
| Strażnik na lewej | 0 s | 6 | Wygrana po 7 min 57 s |
| Strażnik na środku | 0 s | 6 | Porażka po 2 min 48 s |
| Strażnik na prawej | 0 s | 3 | Porażka po 2 min 27 s |

W tych próbach identyczny poziom bohatera po minucie nie przesądzał o zwycięstwie. Wynik należy sprawdzić przy innym rozmieszczeniu profili rywali.
