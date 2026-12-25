# Dźwięk i muzyka

Gałąź `feature/dzwiek-muzyka`, na wersji 0.9.1. Zasady bitwy się nie zmieniły.

## Skąd są dźwięki

Wszystkie odgłosy i cała muzyka powstają z obliczeń w `Art/Audio` (Python i numpy). Nie ma w nich cudzych nagrań, próbek ani melodii, więc nie wymagają licencji ani podpisu autora.

- `ls_synth.py`: instrumenty, bębny, pogłos, głośność, zapis przez ffmpeg.
- `sfx.py`: odgłosy. Lista `RECIPES` na dole ma nazwę, liczbę wariantów i głośność w LUFS.
- `music.py`: pięć motywów. Melodia to napis `nuta:długość`, akordy to lista na takty.
- `check.py`: długości, pasma i akordy gotowej muzyki, uruchamiany po zapisie do `out/music`.

```
cd Art/Audio
python sfx.py "../../Assets/Resources/Dzwieki/Odglosy"            # wszystko, kilka sekund
python sfx.py "../../Assets/Resources/Dzwieki/Odglosy" miecz luk  # tylko wybrane
python music.py "../../Assets/Resources/Dzwieki/Muzyka" demony    # bez nazwy: wszystkie rasy, około 1,5 minuty
```

Można też podmienić plik `.ogg` własnym o tej samej nazwie. Obie warstwy muzyki jednej rasy muszą mieć równą długość.

## Muzyka

Każda rasa ma motyw około 1:45-2:00 w dwóch warstwach. `spokoj` gra zawsze, także w menu. `walka` dochodzi, gdy walczy wojsko gracza, wróg jest przy zamku albo zbliża się koniec meczu.

| Rasa | Charakter |
|---|---|
| Ludzie | rycerski marsz: lutnia i flet, w walce rogi i werble |
| Lud Grzybni | figlarny taniec: kalimba i fujarka, w walce marimba i bębny |
| Kamienny Krąg | rytuał na pięć: kamienie i kościany flet, w walce śpiew i wielkie bębny |
| Demony | niski puls smyczków, w walce przester, kowadła i chór |
| Nieumarli | upiorny walc: klawesyn i skrzypce, w walce organy |

## W grze

- `Sound/Sound.cs`: odtwarzanie, 24 głosy, suwaki, dwie warstwy muzyki.
- `Sound/BattleEar.cs`: porównuje stan bitwy klatka po klatce i wybiera odgłos. Tu dodaje się nowe zdarzenia, np. z nowych map: `sound.Play("nazwa")`.
- `Ui/SoundPanel.cs`: suwaki w menu i pod pauzą. Ustawienia zostają w `sound.music` i `sound.effects`.
- Każdy przycisk rysowany przez `Skin` klika sam.
- Brak pliku oznacza ciszę, a nie błąd.

Zmiany we wspólnych plikach to pojedyncze linie w `Prototype.cs`, `Skin.cs`, `BattleHud.cs`, `Screens.cs` i `ShotRunner.cs`.

## Test

Zbuduj `Shots.Player`, potem `LastStand.exe -only dzwiek -rasa demony -shots <folder>`. Test wypisuje `DZWIEK OK` albo `DZWIEK BLAD`, nagrywa to, co wychodzi z gry, do `nagranie.wav` i nie gra na głośnikach.
