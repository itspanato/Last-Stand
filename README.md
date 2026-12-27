# Last Stand Lab • 0.1.0

## Dokumentacja gry

Otwórz [spis treści](Docs/00%20Projekt%20gry.md) lub cały [folder Docs](Docs/) jako skarbiec w Obsidianie. W Obsidianie działają wewnętrzne odnośniki i podglądy plansz. Git śledzi notatki oraz ilustracje. Ustawienia aplikacji i kosz pozostają lokalne.

## Uruchomienie prototypu

Prototyp offline na Androida ARM64. W Unity 6000.3.30f1 otwórz Assets/Prototype.unity i wybierz Play. Plansza powstaje po uruchomieniu sceny. W menu wybierz Graj albo Pojedynek.

## Last Stand

Grasz niebieskimi w lewym dolnym rogu. Wybierz linię na dole, kup ulepszenie i wznów grę. Kolorowe przyciski z liczbą HP przybliżają zamki, Centrum pokazuje skrzyżowanie, a Widok całą mapę. Wygrywasz po zniszczeniu trzech wrogich zamków. [Zasady mapy](Docs/11%20Cztery%20strony%200.0.5.md).

## Pełny mecz 0.1.0

Dotknij minimapy, żeby przybliżyć wybrany fragment. Alarm wskazuje zagrożoną linię. Po skoku do obrony przycisk Powrót odtwarza poprzedni kadr. Menu w trakcie meczu zatrzymuje grę i pozwala wrócić, zacząć od nowa lub wyjść. Po rozstrzygnięciu wybierz Zagraj ponownie, żeby wrócić do wyboru perka. [Testy pełnego meczu](Docs/16%20Pe%C5%82ny%20mecz%200.1.0.md).

## Obozy w Last Stand

Ulepsz boczne koszary do II poziomu albo przywołaj na tej linii Strażnika. Kontroluj krąg przez 2 sekundy, aby zdobyć obóz. Dotknij namiotu lub przycisku Obozy. Nazwa kierunku przybliża strefę. Na koniec meczu porównaj przejęcia i zyski czterech stron. [Zasady i wyniki prób](Docs/15%20Obozy%20i%20balans%200.0.9.md).

## Mana i perki

Wybierz perk. Mecz zaczyna się na pauzie. Na dole wybierz linię i otwórz panel Mana. Okrzyk wzmacnia atak, a Leczenie przywraca zdrowie rannym. Magowie mają osobną manę. [Zasady i parametry](Docs/14%20Mana%20i%20perki%200.0.8.md).

## Bohater

W Last Stand wybierz linię i dotknij Bohater → Przywołaj za 120. Przycisk Pokaż bohatera przybliża Strażnika i otwiera kartę. Po śmierci możesz wybrać inną linię i zapłacić 60 złota za powrót po 15 sekundach. [Zasady rozwoju bohatera](Docs/13%20Bohaterowie%200.0.7.md).

## Podgląd AI

Naciśnij AI na górnym pasku i wybierz kolor rywala. Zobaczysz jego budżet, cel, powód decyzji i ostatni zakup. Przycisk działa też w pojedynku i na pauzie. [Decyzje przeciwników](Docs/12%20Decyzje%20rywali%200.0.6.md).

## Pojedynek

Walczysz z jednym rywalem na jednej drodze. Jego styl losuje gra. Zaczynasz od wyboru perku.

## Obrona

Panel Obrona pozwala naprawić zamek lub koszary i kupić posiłki. Alarm „Do obrony” przenosi kamerę do bazy i otwiera panel. Możesz kupować na pauzie. Gdy koszary upadną, zamek nadal wysyła fale co 10 sekund. [Parametry i wyniki testów](Docs/10%20Obrona%20bazy%200.0.4.md).

## Profile jednostek

W Assets/Resources/Units są cztery pliki ScriptableObject. Type0 to piechur, Type1 łucznik, Type2 ciężka piechota, Type3 mag. W Inspectorze ustawisz m.in. HP, obrażenia, pancerz, szybkość marszu, odstęp między atakami, zasięgi, prędkość pocisku i promień efektu. Zmieniaj wartości poza trybem Play.

Wszystkie jednostki korzystają z MediumDamage i MediumArmor. Domyślnie pancerz liczbowy wynosi zero. Dodatni pancerz odejmuje stałą wartość od trafienia, z minimum 1 przy dodatnim ataku. Nie ma tabeli mnożników. Kolejne reguły można dodać w klasach dziedziczących po DamageType i ArmorType.

## Przygotowanie APK

Przełącz platformę na Android i wybierz Last Stand → Build test APK. Skrypt w Assets/Editor uruchamia testy BattleChecks, a następnie tworzy ../Builds/LastStand-0.1.0.apk. To lokalna wersja testowa z identyfikatorem com.laststand.laneprototype. Nie zawiera reklam ani funkcji sieciowych.

Logika bitwy jest w Battle.cs, wizualizacja w Battlefield.cs, panel w BattleHud.cs, a kamera i sterowanie czasem w Prototype.cs.
