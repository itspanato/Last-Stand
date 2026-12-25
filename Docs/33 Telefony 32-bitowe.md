# Telefony 32-bitowe (wersja 0.8.1)

Na Galaxy A13 gra 0.8.0 się nie instalowała, bo paczka zawierała tylko wersję 64-bitową (`arm64-v8a`). Użytkownicy A13 (SM-A135F) zgłaszają, że ich telefon przyjmuje tylko aplikacje 32-bitowe. Od 0.8.1 paczka zawiera obie wersje, a telefon sam wybiera właściwą.

## Co zmienić w innej gałęzi

W `Assets/Editor/PrototypeBuild.cs`, metoda `BuildPlayer`:

```csharp
PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARMv7 | AndroidArchitecture.ARM64;
```

W `ProjectSettings/ProjectSettings.asset`: `AndroidTargetArchitectures: 3`. Potem trzeba zbudować APK od nowa. Paczka rośnie z około 46 do 68 MB.

## Sprawdzone na emulatorach, 25.12.2026

- Android 11, tylko 32 bity, ekran 1080×2408: 0.8.0 kończy się błędem `INSTALL_FAILED_NO_MATCHING_ABIS`, 0.8.1 się instaluje i działa także w meczu.
- Android 17, 64 bity: ekrany 1080×2408, 720×1280 i 1600×2560.
- Prawdziwy Galaxy A13 nie był sprawdzony. Emulator nie mówi nic o płynności na nim.

## Pułapki emulatora

- Vulkan w emulatorze gubi większość obrazu, także w 0.8.0. Uruchamiać z `-feature -Vulkan`, a Android 11 z `-feature -Vulkan,GLESDynamicVersion`.
- 32-bitowy emulator zgłasza Unity 0 rdzeni procesora. Bez podania liczby wątków znika mapa albo gra się wyłącza. Uruchamiać z `-e unity '-job-worker-count 2'`.
- Przez kilka sekund po starcie widać ciemny ekran powitalny. To nie jest błąd.
