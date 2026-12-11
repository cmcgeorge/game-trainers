# Repository Guidelines

A WPF (.NET 8, `net8.0-windows`) live-memory trainer for **The Dungeons of Moria (UMoria 5.5.2)**,
the single-character roguelike by Robert Alan Koeneke and James E. Wilson, running under
DOSBox / DOSBox-X. Windows-only (WPF + Win32 memory APIs); the app manifest requests administrator
rights so it can `Read/WriteProcessMemory` on the emulator.

## What makes this trainer different

UMoria 5.5.2 is compiled with DJGPP v2.01 and runs as a 32-bit **protected-mode (DPMI)** program
under `CWSDPMI.EXE`. Its mutable state (the `py` struct, `cave[]`, `inventory[]`, `c_recall[]`)
lives in a flat 32-bit data segment that CWSDPMI/DOSBox allocates at a session-specific linear
address, and — like the sibling DPMI trainers (`ThePerfectGeneral2Trainer`, `BattleTech1Trainer`,
`QuestForGlory1Trainer`, `DarklandsTrainer`) — that heap has **no strong constant static
signature** to anchor a locator to. So there is deliberately **no `GameLocator`**. The dependable
primitive is a Cheat-Engine-style **value scan** via `GameTrainers.Common.Memory.MemorySearcher`,
driven from `MainViewModel`. See `.docs/ReverseEngineering.md` for the full teardown, confidence
tags, and the open Ghidra leads.

The teleport feature is unique among the value-scanner trainers: it locates `char_row` /
`char_col` (two `int16` globals that track cardinal moves) by **relative scanning** (snapshot an
unknown-value Int16 baseline, walk one square in-game, narrow by Increased/Decreased, repeat
until two candidates remain, then disambiguate by which direction moves which one) — a workflow
the other DPMI trainers don't need because their games don't expose a single character position
the player can step cardinal directions in. Writing those globals alone is not a teleport: the game
also keeps the player as the cave cell whose `cptr` is 1, monsters attack that cell (`creature.c`),
and a step moves whatever the old cell holds (`moria3.c` `move_char` → `moria1.c` `move_rec`). So
the teleport also needs the cave grid (the Map Reveal tab's shape locator, shared) and does what
`misc3.c` `teleport` does to memory, through `Game/PlayerTeleport`.

## Project Structure & Module Organization

Three projects in `MoriaTrainer.sln`: the WPF app, its test harness, and the shared
`GameTrainers.Common` library it references.

- `src/MoriaTrainer/` — the WPF app (`AssemblyName` and `RootNamespace` `MoriaTrainer`), layered
  by concern:
  - `Game/` — pure data layer, no UI or process dependencies.
    - `PlayerFormat.cs` — the `player_type py` offsets (`misc`, `stats`, `flags`) computed from
      the UMoria 5.5.2 `source/types.h` under the DJGPP i386 ABI (natural alignment), relative to
      `py`; inventory slot indices; the one-byte 3..118 stat encoding (`FormatStat`/`ParseStat`:
      18/xx is stored as 18 + xx); and the cave grid size. `CharacterViewModel`'s
      Auto-Detect adds these offsets to a gold hit and validates the neighbouring fields; the
      guided value scans search by value. The offsets are source-derived, not yet read off a
      running game.
    - `RaceBook.cs` — the 8 playable races, transcribed from `player.c` `race[]` (stat
      adjustments, hit die, experience factor, infravision, and the `rtclass` mask of allowed
      classes — Half-Trolls may be Warriors or Priests).
    - `ClassBook.cs` — the 6 classes from `player.c` `class[]`/`class_level_adj` (hit-die bonus
      added to the race's, spell stat, first spell level, experience factor, skill gains). No
      class has a weapon restriction in the code.
    - `MonsterBook.cs` — all 279 creatures of `c_list`, generated from `monsters.c` (id = `c_list`
      index; Balrog = 278, native level 100, placed only from dungeon level 50). Regenerate it
      rather than hand-editing values.
    - `CaveFormat.cs` — the `cave_type` cell from `types.h` (`cptr`, `tptr`, `fval` at byte 2, then
      the `lr`/`fm`/`pl`/`tl` bits 0x01/0x02/0x04/0x08 in byte 3), the `constant.h` fval values
      (floors 1..4, granite/magma/quartz 12..14, `BOUNDARY_WALL` 15), the dungeon-shape check the
      Map Reveal locator uses, and `RevealBits` — the game's own `map_area` over the whole level,
      which only ever ORs `pl`/`fm` into the flag byte. Also the `cptr` values (0 none, 1 the
      player — `MIN_MONIX` is 2), `MAX_OPEN_SPACE` 3 and `IsOpenFloor` (what the game's teleport
      and `move_char` let the player stand on), `in_bounds` as `IsInsideDungeon`, and the town's
      22 × 66 size.
    - `PlayerTeleport.cs` — the game's `teleport` (`misc3.c`) as read-validate-write over a small
      `IGuestMemory` interface: re-read `char_row`/`char_col` and the grid; refuse unless the grid is
      a dungeon level, the marker is on the globals' square and nowhere else, and the target is
      inside the wall, open floor (1..3) and creature-free; then write old `cptr` 0 → new `cptr` 1 →
      `char_col` → `char_row` (lifting the old marker first, so a failure never leaves two), undo in
      reverse on a failed write, and clear `tl` on the old 3 × 3. `check_view`/`creatures`/panel
      recentring are redraws the game does on the next step; `teleport_flag` belongs to the trap
      handler. The town is refused (it fails `LooksLikeDungeon`).
    - `InvenType.cs` — the 44-byte `inven_type` from `types.h` (`index` 0, `flags` 16, `tval` 20,
      `p1` 22, `subval` 28, `number` 29, `weight` 30) and the strict inventory check the Items tab's
      Locate and its pre-write guard use (empty slots are `OBJ_NOTHING` 417, the pack is packed).
    - `ItemBook.cs` — the item categories with their real `constant.h` tval numbers (sword 23,
      potions 75/76, scrolls 70/71, ring 45, …; the Items tab's Locate depends on them), plus
      the ego weapons (HA/DF/SA/SD/SE/SU/FT/FB), crowns (6), and wearable flags
      (RA/RC/RF/RL/R/FA/SI/PL/TL/SR/RG/FF/BB/HA/DF/ST).
    - `SpellBook.cs` — the 31 mage spells + 31 priest prayers from `player.c` (`spell_names`,
      `magic_spell`), the books from `treasure.c`, effects from `magic.c`/`prayer.c`. The letter is
      the spell's position in its book, so each book restarts at `a`. There is no recall spell.
    - `LevelBook.cs` — 22 milestone depths from town to level 50; each row names creatures native
      to that depth and items first found there (source levels). Dungeon layouts are
      procedurally generated, so there are no fixed maps.
    - `ParagraphBook.cs` — renders the recall paragraph for a creature, mirroring what the
      in-game `/` and `l` commands print from `c_recall[]`.
    - `ScanGuide.cs` — 14 guided scan recipes mapping a visible on-screen number to a memory
      field + the right `ScanWidth` + a typical range + a how-to-read hint.
  - `ViewModels/` — hand-rolled MVVM using `GameTrainers.Common.Mvvm` (`ObservableObject` exposes
    `SetField(ref field, value)`; `RelayCommand`).
    - `MainViewModel` — root: attach/detach, background scan `Task` with cancellation, 200 ms
      poll loop (re-writes frozen pins, live-refreshes a small result set), pin/freeze actions,
      the guided-scan buttons. Implements `IScanHost` and `IDisposable`; owns the `Teleport`,
      `Maps`, `Paragraphs`, `Items`, `Reference` child view-models.
    - `TeleportViewModel` — the teleport feature: locates `char_row` / `char_col` by relative
      scanning with its own `MemorySearcher` (Int16 width), takes the cave grid from
      `DungeonMapViewModel.CaveBase` (its Locate Cave button is the Map Reveal tab's command), and
      teleports through `PlayerTeleport.Execute`. Has its own poll loop for live X/Y. Implements
      `IScanHost` and `IDisposable`.
    - `ParagraphsViewModel` / `ItemsViewModel` / `MapsViewModel` / `ReferenceViewModel` — the
      read-only reference tabs (no live attach needed). Filter and selection bound to the UI.
    - `ScanValue` — decimal/hex parsing + width-fit + canonicalize helpers (pure, unit-tested).
    - `ScanResultViewModel` — one scan candidate (address + live value).
    - `FrozenValueViewModel` — a pinned address: live value, user target poked on edit, freeze
      re-write; rejects an out-of-width target (read-validate-write).
    - `IScanHost` — the write channel the rows use to reach RAM.
  - `App.xaml` / `MainWindow.xaml` — the WPF UI
    (Character / Freeze / Teleport / Maps / Paragraphs / Items / Reference tabs).
- `test/FormatCheck/` — headless verification harness (console `Exe`), not the app.

Reverse-engineering notes and the strategy guide live in `.docs/`; the game itself in `.game/`.
Dot-prefixed dirs are git-ignored — never commit them.

## Build, Test, and Development Commands

- `.\Run.ps1` — build Release and launch (triggers a UAC prompt). Flags: `-Configuration
  Debug|Release`, `-Clean`, `-NoBuild`, `-NoRun`, `-Test`, `-Publish`.
- `.\Run.ps1 -Test -NoRun` — build and run the verification harness without launching the GUI.
- `dotnet build src\MoriaTrainer\MoriaTrainer.csproj -c Release` — direct build.
- `dotnet run --project test\FormatCheck` — run the harness directly.

## Coding Style & Naming Conventions

C# with `Nullable` and `ImplicitUsings` enabled, `LangVersion` `latest`; 4-space indent. Use
file-scoped namespaces (`namespace MoriaTrainer.Game;`), XML `<summary>` docs on public
types/members, `sealed` classes by default, `const` for the counts/widths/offsets, and
`// --- section ---` divider comments. No linter/formatter config is committed; match the
surrounding file. Keep all reverse-engineered constants in the `Game/` layer and follow the
read-validate-write pattern so a shifted layout is never corrupted.

## Testing Guidelines

There is no xUnit/NUnit suite. `FormatCheck` asserts the Confirmed game-knowledge layer (the
one-byte stat encoding, the `player_type` offsets, the cave cell constants, and the spell, race,
class, creature and level tables pinned to values in the UMoria 5.5.2 source), the
value-parsing/width-fit helpers, the frozen-value view-model logic (poke, freeze re-write,
out-of-width rejection), and the teleport over a synthetic guest (`FakeGuestMemory`): the happy
path, every refusal (occupied, wall, closed door, out of bounds, stale or duplicate marker, the
town, bad addresses, unreadable grid) writing nothing, and each failed write rolling back without
ever leaving two player markers. It runs individual `Check(...)` assertions and returns exit code 0
(pass) or 1 (fail). Any parser/format or view-model change must keep the assertions green.

## Commit & Pull Request Guidelines

Commit subjects are imperative, sentence-case summaries; join related changes with a semicolon.
Describe which game state a change reads/writes and how it was confirmed against the source,
the docs, or the live game. No PR template exists.

## Domain Notes

UMoria's heap address changes every DOSBox session, so the trainer never hard-codes addresses —
every field is located by value scanning. Each stat is one byte holding 3..118 (18/xx is stored
as 18 + xx; `types.h` keeps `max_stat`, `cur_stat`, `mod_stat` and `use_stat` arrays, and the `C`
screen shows `use_stat`), so the guided stat scans use Byte width and take 18 + xx for 18/xx. HP
and mana are `int16`; gold and experience `int32`. Editing the level or experience doesn't auto-grant levels or
recalculate HP/mana — those are derived values the engine computes on rest/level-up. The
teleport moves the player marker (`cave[][].cptr = 1`) and writes `char_row` / `char_col`, as the
game's own `teleport` does (`misc3.c`, `moria1.c` `move_rec`), and clears `tl` round the old square;
the screen catches up on the player's next step. Dungeon levels only — the town is a 22 × 66 corner
of the same array and fails the shape check. Saves store `cptr` verbatim (`save.c`), so only a level
change clears a stray marker left by an older build that wrote the globals alone. The Map Reveal
and live Inventory tabs find `cave[]` and `inventory[]` by shape (`CaveFormat`, `InvenTypeFormat`);
their layouts are computed from `types.h`, not yet checked on a running game. `c_recall[]` is not read.
