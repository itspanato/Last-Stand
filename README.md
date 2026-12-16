# Last Stand Lab • 0.0.1

## Dokumentacja gry

Otwórz [spis treści](Docs/00%20Projekt%20gry.md) lub cały [folder Docs](Docs/) jako skarbiec w Obsidianie. W Obsidianie działają wewnętrzne odnośniki i podglądy plansz. Git śledzi notatki oraz ilustracje. Ustawienia aplikacji i kosz pozostają lokalne.

## Uruchomienie prototypu

Prototyp offline na Androida ARM64. W Unity 6000.3.30f1 otwórz Assets/Prototype.unity i wybierz Play. Plansza powstaje po uruchomieniu sceny. Wersja testowa obejmuje jedną linię, dwie bazy i automatyczną walkę. Zniszczenie bazy kończy bitwę.

## Pierwszy test

1. Obserwuj spotkanie obu fal na moście. Domyślnie po każdej stronie wychodzi pięć jednostek co sześć sekund.
2. Przesuń mapę palcem, przybliż dwoma palcami. W edytorze przeciągaj lewym przyciskiem myszy i użyj kółka. Widok przywraca początkowy kadr.
3. Naciśnij Pauza, następnie Testy. Dodaj niebieskim dodatkową falę. Zwiń panel i wznów bitwę. Obserwuj, czy przewaga liczebna wystarczy do przełamania obrony.
4. Porównaj kolizje Brak, Miękka i Twarda. Przed każdą próbą wybierz Restart bitwy. Ustawienia pozostają, a losowanie zaczyna od tego samego ziarna.
5. Przyciskiem tempa przełączaj prędkość od 0,5× do 4×. Zmiana liczebności dotyczy nowych fal. Limit wynosi 100 aktywnych jednostek na stronę.

## Przygotowanie APK

Przełącz platformę na Android i wybierz Last Stand → Build test APK. Skrypt w Assets/Editor uruchamia testy BattleChecks, a następnie tworzy ../Builds/LastStand-0.0.1.apk. To lokalna wersja testowa z identyfikatorem com.laststand.laneprototype. Nie zawiera reklam ani funkcji sieciowych.

Logika bitwy jest w Battle.cs, wizualizacja w Battlefield.cs, panel w BattleHud.cs, a kamera i sterowanie czasem w Prototype.cs.
