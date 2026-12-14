# Repository Guidelines

A WPF (.NET 8, `net8.0-windows`) live-memory trainer for the 1991 Bitmap Brothers / Renegade Software DOS action-platformer *Magic Pockets*, running under DOSBox / DOSBox-X. Windows-only (WPF + Win32 memory APIs); the app manifest requests administrator rights so it can `Read/WriteProcessMemory` on the emulator.

## Project Structure & Module Organization

Three projects in `MagicPocketsTrainer.sln`: the WPF app, its headless verification harness, and the shared `GameTrainers.Common` library it references.

- `src/MagicPocketsTrainer/` — the WPF app (`AssemblyName` `MagicPocketsTrainer`, `RootNamespace` `MagicPocketsTrainer`), layered by concern:
  - `Game/` — pure data layer, no UI or process dependencies:
    - `PocketsFormat.cs` holds the `DGROUP` layout constants (`0x8B75..0x8C0D`, 153-byte window), the primary anchor (`DGROUP:0x8CAB`), four corroborating `DGROUP` validators (`0x8D4A`, `0x8D6F`, `0xED6A`, `0xF912`), little-endian helpers, and `LooksLikeLiveState`. Every constant carries a **[Static]** marker pinned to its unpacked `CS:IP` operand.
    - `PocketsState.cs` is a typed mutable view over the 153-byte state window that reports the exact `(dgroupOffset, length)` byte slice touched by each setter via a `FlushSlice` callback so the trainer never writes the full 153-byte window over volatile 50 Hz timer bytes.
    - `PowerUpBook.cs` holds the 6 pocket special items (`0x00`, `0x0E`, `0x1B`, `0x1D`, `0x27`, `0x40`), 5 suit/vehicle states (`0x00`, `0x01`, `0x15`, `0x1A`, `0x21`), and 4 worlds.
    - `GameFacts.cs` holds process hints, controls, the 20 entity/pickup type codes decoded from the `0000:56D5..5920` pickup dispatcher, and gameplay tips.
  - `Memory/` — `IMemorySource.cs` is the read-only slice of a target process that `GameLocator` needs so `FormatCheck` can drive it over a synthetic address space. `GameLocator.cs` sweeps for `PocketsFormat.PrimaryAnchor` in 1 MiB chunks (with 4 KB page-by-page salvage when a chunk hits an unreadable page), requires at least 2 of 4 corroborating validators, and validates the 153-byte state window.
  - `ViewModels/` — `MainViewModel` (process picker, attach/re-scan/detach, 250 ms poll loop, anchor re-verification before every write), `PocketsViewModel` (separates the editable `_state` buffer from the read-only `_live` mirror so background polling never overwrites a half-typed text box, plus 5 freeze toggles and quick actions), `ReferenceViewModel`, and `IPocketsHost`.
- `test/FormatCheck/` — headless console verification harness (`FormatCheck.csproj`).
- `docs/` — reverse-engineering notes (`ReverseEngineering.md`) and strategy guide (`StrategyGuide.md`).

## Build, Test, and Development Commands

- `.\Run.ps1` — build Release and launch (triggers a UAC prompt). Flags: `-Configuration Debug|Release`, `-Clean`, `-NoBuild`, `-NoRun`, `-Test`, `-Publish`.
- `.\Run.ps1 -Test -NoRun` — build and run `FormatCheck` without launching the GUI.
- `dotnet build MagicPocketsTrainer.sln -c Release` — build directly.
- `dotnet run --project test\FormatCheck\FormatCheck.csproj -c Release` — run the harness directly.

## Domain Notes

- **RNC ProPack Method 1 (`RNC\x01`) compression:** `POCKETS.EXE` (49,150 bytes), `SETUP.EXE` (22,298 bytes), and all 19 files in `DATA\` (`*.PIN`, `*.PAK`, `*.PAP`) begin with the 18-byte Rob Northern Computing ProPack header (`52 4E 43 01`, big-endian unpacked size, big-endian packed size, big-endian unpacked CRC-16, big-endian packed CRC-16, leeway, chunks). `POCKETS.EXE` unpacks to 448,242 bytes (`0x6D6F2`, CRC-16 `0xD287`).
- **Single `DGROUP` segment:** At entry `0000:002D`, the unpacked executable runs `mov ax, 0x5DCD / mov ds, ax / mov es, ax` (after adding the load segment paragraph), placing `DGROUP` at linear image offset `0x5DCD0` (`0xFA22` = 64,034 bytes).
- **Byte-granular writes are mandatory:** The 50 Hz timer interrupt handler at `0000:1E50` decrements `DGROUP:0x8BAC` (sub-ticks), `0x8BAD` (seconds), and `0x8BAE` (minutes) continuously inside the `0x8B75..0x8C0D` window. Always write only the exact 1- or 2-byte field modified by the user or freeze toggle, and re-check `GameLocator.AnchorStillMatches` immediately before writing.
