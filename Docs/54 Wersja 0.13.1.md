# Wersja 0.13.1

Zastąpiła ją [[58 Wersja 0.14.0]]. To [[53 Wersja 0.13.0]] z dwiema zmianami.

- **Bez kampanii.** Powstanie od zera. Zniknęły misje, plansza świata, ulepszenia, talenty, scenki, zegar i złoczyńca.
- **Wszystkie 12 ras od razu.** Decyduje o tym `Glory.EveryRace`. Wartość `false` przywraca kupowanie ras za Chwałę.

Zapis gracza zostaje: Chwała, wyniki, bohaterowie i kupione rasy. Zapis starej kampanii leży nieużywany w pamięci telefonu.

## Pierwsza kampania

Cała jest w Git pod znacznikiem `v0.13.0`. Opisują ją [[02 Kampania]] i [[31 Tryb fabularny]].

Zostały rzeczy, z których korzysta reszta gry:

- modele gór, bagien i pól z `Assets/Kampania`, bo budują z nich mapy Last Stand,
- bitwa na kilku drogach (`Roads.cs`) i jedna mapa, `Mapy/Mapa-Samouczek`, bo toczy się na nich samouczek.

## Paczki

| Paczka | Jak zbudować |
|---|---|
| Telefon, 32 i 64 bity | `PrototypeBuild.Build` |
| Komputer, z osobnymi zapisami | `PrototypeBuild.BuildWholeWindows` |
