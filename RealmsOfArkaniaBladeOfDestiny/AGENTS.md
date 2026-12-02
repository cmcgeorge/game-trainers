# Agent Guidelines — Realms of Arkania: Blade of Destiny Trainer

## Overview

`RealmsOfArkaniaBladeOfDestiny` is a C# / WPF (`net8.0-windows`, `x64`) live-memory trainer and offline `.GAM` / `.CHR` save editor for **Realms of Arkania: Blade of Destiny** (*Das Schwarze Auge: Die Schicksalsklinge*, Attic Entertainment Software / Sir-Tech, 1992–1993, English DOS CD v3.09) running under DOSBox / DOSBox-X. It references `GameTrainers.Common` for `Memory` and `Mvvm`.

## Target Architecture & Memory Model

1. **Executable (`BLADEM.EXE`)**:
   - Unpacked 16-bit Borland C++ 1991 DOS MZ executable (`553,696` bytes: `0x2200` MZ header + `155,472`-byte resident image + `398,224`-byte Borland VROOMM `FBOV` overlay section).
   - `DGROUP` sits at image paragraph `0x146B` (file offset `0x168B0`).
   - Startup (`0x85DAE`) allocates the 7-slot party buffer (`7 × 1,754 = 12,278` bytes: slots `0..5` for the 6 party members, slot `6` for the NPC companion) on the far heap and stores its 32-bit real-mode `seg:off` far pointer at **`DGROUP:0xBC28`**.
2. **Primary Locator (`GameLocator`)**:
   - Scans DOSBox RAM for the 29-byte `BLADE.DAT` filename table anchor `"PLAYM_UK\0KDBACK.DAT\0KCBACK.DAT\0"` at `DGROUP:0x525B`.
   - Verifies at least 2 of 4 corroborating `DGROUP` literals (`0x0004` Borland banner, `0x42B0` `"P A U S E\0"`, `0x4506` `"DSA VERSION\0"`, `0x49C7` `"BLADE.DAT\0"`).
   - Pins guest linear `0` via the emulated BIOS Data Area (`0x03F8` COM1 port at `40:0000` and `640` KB base memory at `40:0013`) and verifies that `DGROUP:0000` is 16-byte paragraph-aligned in guest space.
   - Reads the far pointer at `DGROUP:0xBC28`, resolves `guestBase + (seg << 4) + off`, and validates the 7-record hero array (`HeroFormat.IsValidHeroArray`).
   - Falls back to a structural 7-record scan if `DGROUP` is unavailable.
3. **1,754-Byte (`0x06DA`) Hero Record (`HeroFormat` / `HeroRecord`)**:
   - **Polarity Trap**: Attributes `0..6` (`CR`, `WD`, `CH`, `DX`, `AG`, `IN`, `ST`) are **positive** (higher is better); attributes `7..13` (`SN`, `AC`, `CL`, `AV`, `NE`, `CU`, `VT`) are **negative** traits (lower is better). `MaxAttributes` sets `0..6` to `20` and `7..13` to `0`—never set all 14 to `20`.
   - **Disease & Poison Sign Trap**: In the 8×5-byte disease array (`+0x00AE..+0x00D5`, where slot `0` is unused padding and slots `1..7` at `+0x00B3..+0x00D5` are the 7 diseases) and 10×5-byte poison array (`+0x00D6..+0x0107`, where slot `0` is unused padding and slots `1..9` at `+0x00DB..+0x0107` are the 9 poisons), byte `0` of each entry is `-1` (`0xFF`) when **infected/poisoned**, `0` when healthy, and `+1` when recovering.
   - **Spell Indexing**: `+0x013E..+0x0193` has 86 bytes (`0..85`); index `0` (`+0x013E`) is unused padding and spells are 1-indexed (`1..85` at `+0x013F..+0x0193`).
   - **Dirty-Range Write Discipline**: `HeroRecord` tracks a per-byte `_dirty` bitmap across all 1,754 bytes (`GetDirtyRanges` / `ClearDirtyRange`) so live `WriteChanges` only writes modified byte spans and never overwrites the 1,024-byte portrait (`+0x02D8..+0x06D7`) or untouched live state.
4. **World Status Block (`DGROUP:0x2B5C..0x429B` / `.GAM +0x0014..+0x1753`)**:
   - The 5,952-byte (`0x1740`) block in `.GAM` saves is a verbatim image of `DGROUP:0x2B5C`.
   - When modifying `Direction` (`+0x0009`), `XTarget` (`+0x0010`), `YTarget` (`+0x0012`), or `CurrentTown` (`+0x0033`), `WorldState` also updates the active group's slot (`CurrentGroup` at `+0x0001`) in `GroupDirections` (`+0x000A`), `GroupX` (`+0x0014`), `GroupY` (`+0x0020`), and `GroupTowns` (`+0x0034`) to match `BLADEM.EXE`'s own group-sync routine (`0x3EC20`), while preserving `XPrev`/`YPrev` (`+0x004F`/`+0x0051`) as the building-exit return coordinates.

## Verification

Always keep `test\FormatCheck` green (`.\Run.ps1 -Test -NoRun` or `dotnet run --project test\FormatCheck\FormatCheck.csproj`).
