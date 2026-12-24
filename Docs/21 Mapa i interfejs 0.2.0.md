# Mapa i interfejs 0.2.0

> [!note] Wersja 0.2.0 · 24 grudnia 2026
> Gałąź `feature/wyglad-mapy-ui`, oparta na zasadach z 0.1.7. Zasady gry się nie zmieniły, zmienił się wygląd, kamera i sterowanie.

## Jak zmienić mapę

1. Otwórz `Assets/Map/Mapa-Cztery-Strony.prefab` albo `Mapa-Pojedynek.prefab`.
2. Przeciągaj na scenę prefaby z `Assets/Map/Prefabs`: drzewa, skały, chaty, mosty, płoty, pola, młyn. Można je obracać, skalować, kopiować i usuwać.
3. Drogi, rzeki i bruk to obiekty `MapPath` w grupie „Teren”. Mają listę punktów i szerokość.
4. Po zmianie dróg lub rzek wybierz **Last Stand › Mapa › Wypiecz teren**.

„Ułóż obie mapy od nowa” w tym samym menu kasuje ręczne zmiany i układa mapy z `MapBuilder.cs`.
Zamki, koszary i obozy stawia gra, bo ich miejsca wynikają z zasad bitwy.

## Jak dodać albo zmienić model

1. Generatory są w `Art/Blender`: `Mapa/assety.py`, `Ludzie/budynki.py`, `Ludzie/jednostki.py`, `UI/ikony.py`. Zapisują pliki w `Assets/Models`.
2. W Unity: **Last Stand › Assety › Importuj modele**, a potem **Narysuj ikony**, żeby odświeżyć portrety.

Materiał o nazwie `Team` przyjmuje barwę drużyny. Obcy model też zadziała na mapie, jeśli ma jedną siatkę, jeden materiał i komponent `MapProp`.

## Co widać w bitwie

- Zamek ma cztery wyglądy zależne od sumy ulepszeń: od 4, od 9 i od 16.
- Koszary mają cztery wyglądy, po jednym na poziom. Po zburzeniu zostają ruiny.
- Pasek zdrowia pojawia się nad żołnierzem dopiero po trafieniu.

## Sterowanie

- U góry: złoto, obozy, cztery zamki, czas i fala. Dotknięcie rywala pokazuje jego bazę i plany.
- Na dole: minimapa, trzy linie oraz przyciski pod prawym kciukiem.
- Zakupy są w szufladzie z prawej. Cały wiersz jest przyciskiem. Mapa po lewej stronie zostaje widoczna.
- Dotknięcie zamku, koszar lub obozu na mapie otwiera właściwą stronę szuflady.

## Sprawdzanie

`Shots.Player` buduje wersję na Windows, która sama robi zdjęcia ekranów, klika w przyciski (`-only klik`) i mierzy płynność (`-only tempo`).
