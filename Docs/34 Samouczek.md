# Samouczek

Gałąź `feature/samouczek`, od `feature/mapy-last-stand` (0.9.1). Wersja 0.9.2.

## Jak działa

- Przy pierwszej grze menu proponuje krótką bitwę. Można ją pominąć, a potem włączyć przyciskiem Samouczek w menu.
- Bitwa toczy się ludźmi przeciw ludziom na mapie pierwszej misji kampanii, na dwóch drogach.
- Wróg wysyła tylko fale: niczego nie kupuje, nie rzuca czarów i nie ma bohatera.
- Podpowiedź z ramką zatrzymuje bitwę i przyjmuje dotyk tylko w ramce. Między podpowiedziami gra się normalnie.
- Złota i many zawsze starcza na to, o co prosi podpowiedź (`Battle.Lend`).
- Zamek wroga zachowuje 75% zdrowia (`Battle.LessonFloor`) do wyboru drugiego perku, najdłużej do 210 sekundy (`Battle.LessonHold`).

Kolejność: perk, cel bitwy, fale, złoto, Targ, koszary II, okrzyk, leczenie, bohater, zaklęcie zamku, drugi perk, wolna gra do zwycięstwa.
Superbroń, obozy, Prastary i inne rasy nie są omawiane.

## Gdzie co zmienić

| Co | Gdzie |
|---|---|
| Siła wroga, mury, złoto, tempo | `Assets/Scripts/Lesson.cs` |
| Teksty i kolejność podpowiedzi | `Script()` w `Assets/Scripts/Ui/LessonScreens.cs` |
| Czy gracz widział propozycję | `game.lesson` w PlayerPrefs |

## Sprawdzanie

- Zasady: `Tools/Testy` (`LessonChecks`).
- Klikanie: gra z `Shots.Player`, parametr `-only samouczek`.
- Osobna wersja: `PrototypeBuild.BuildLesson`, instaluje się obok zwykłej gry.
