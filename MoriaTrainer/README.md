
A WPF (.NET 8) trainer for **The Dungeons of Moria (UMoria 5.5.2)**, the single-character
roguelike by Robert Alan Koeneke and James E. Wilson. It attaches to the running game (inside
DOSBox / DOSBox-X), locates the character's stats by **value scanning** (the game is a 32-bit
DPMI program whose heap address changes every session — there is no static anchor), and lets
you edit them live — HP, mana, gold, level, experience, the six stats — with a **freeze** table
that re-writes them every tick. It also ships a **teleport** tab that locates `char_row` /
`char_col` by relative scanning and teleports the way the game does (moving the player marker in
the cave grid as well as the two globals), plus read-only **Maps**,
**Paragraphs** (monster memory), **Items**, and **Reference** (races/classes/spells) tabs.

> Single-player cheat tool for your own game. Nothing here touches other machines or online services.

The offsets and data tables are documented in [.docs/ReverseEngineering.md](.docs/ReverseEngineering.md)
with Confirmed / Inferred / Candidate confidence tags. A strategy guide lives in
[.docs/StrategyGuide.md](.docs/StrategyGuide.md).

---

## Quick start

1. **Launch UMoria** in DOSBox/DOSBox-X and start or load a game (a character must be on-screen
   for the stats to live in memory).
2. **Build & run the trainer:**
   ```powershell
   .\Run.ps1
   ```
   This builds Release and launches `MoriaTrainer.exe`, which requests administrator rights via
   UAC — reading/writing another process's memory needs them, especially if the emulator is
   elevated.
3. **Attach:** pick the emulator process from the dropdown (DOSBox/DOSBox-X/etc. are auto-sorted
   to the top) and click **Attach**.
4. **Pin a stat:** on the **Character** tab, either click a **guided scan** button (e.g. *Current
   HP*) to pre-fill the scanner with the right width and a sensible default, or type the value
   you see on-screen and click **First Scan**. Then change the value in-game (rest, quaff a
   potion, buy something, walk to gain XP…), type the new value, and click **Exact**. Repeat
   until one row remains. Click **Pin selected →** to add it to the freeze table.
5. **Edit or freeze:** on the **Freeze** tab, edit **Target** to poke a new value, or tick
   **Freeze** to re-write it every ~200 ms so the game can't move it back.
6. **Teleport:** on the **Teleport** tab, click **Snapshot Position**, walk one square in a
   cardinal direction in-game, and click the matching **Walked** button. Repeat until two
   candidates remain, pin one as **Col** (it changes on E/W) and one as **Row** (it changes on
   N/S). Then, on a dungeon level, click **Locate Cave** (shared with the Map Reveal tab), type a
   target X/Y and click **Teleport**. Teleport while the game is waiting for a command.

---

## What it can edit

UMoria is a DPMI program whose heap address changes every session, so the trainer never
hard-codes addresses. It uses **Cheat-Engine-style value scanning** (the same model as
`ThePerfectGeneral2Trainer` and `BattleTech1Trainer`) to locate each field by its value, then
pins survivors to a freeze table.

- **Character stats** (via guided scans): Current HP, Max HP, Current Mana, Max Mana, Gold,
  Experience, Level, the six stats (STR/INT/WIS/DEX/CON/CHR), and the Food counter.
- **Any other value** you can see on-screen (the scanner is general — pick Byte/Int16/Int32,
  type a value, narrow by Increased/Decreased/Changed/Unchanged).
- **Freeze** any pinned value so the game can't move it (e.g. freeze Current HP at max for
  invincibility, freeze Gold at 9,999,999, freeze a drained stat at its max).
- **Teleport** the way the game's own teleport does (`misc3.c` `teleport` → `move_rec`): the
  trainer moves the player marker (`cptr` 1) from your cell to the target cell in `cave[]` and
  writes the located `char_row` / `char_col` globals. Dungeon levels only; it refuses walls,
  closed or secret doors, rubble, occupied squares and the town (see *Notes & caveats*).
- **Map Reveal**: finds the `cave[66][198]` grid by its shape (a border of `BOUNDARY_WALL`, only
  floor or rock inside) and applies the game's own magic mapping to the whole level: walls next to
  a floor get the `pl` bit, cells holding a door, stair or item get `fm`. Each flag byte is read and
  only those bits are added; terrain, creatures and objects are never written.
- **Inventory**: type the letter of a pack slot and its tval (from the Items reference); the
  trainer accepts a candidate only if all 34 slots look like real `inven_type` records (44 bytes,
  tval at byte 20), and re-reads a slot before changing its quantity or charges.
- **Auto-Detect** (Stats tab): type the Gold and Max HP from the `C` screen; the trainer scans for the
  gold and accepts a hit only when the fields around it fit the `player_type` layout in the UMoria
  source (`types.h`): max HP, current HP, mana, level, a legal race/class pair, six stats in 3..118
  and the food counter. It then pins those fields directly. The offsets were computed from the source
  for the DJGPP build, not read off a running game.

### Read-only reference tabs

- **Maps** — the 51-level descent (town + 50 dungeon levels). Dungeon layouts are **procedurally
  generated**, so there are no fixed maps; the tab documents what each depth contains, what
  items are first found there, and which creatures are native to it (both read from the source
  tables). Jump to the Balrog level with one click.
- **Paragraphs** — the "monster memory" reference, mirroring what the in-game `/` and `l`
  commands print from `c_recall[]`. All 279 creatures, generated from the source's `monsters.c`:
  native level, AC, hit dice, experience, speed, decoded attacks, spells, breaths and weaknesses.
  The Balrog's native level is 100; it appears only from dungeon level 50 on.
- **Items** — the item-category reference (the `tval` byte on each `inven_type`), plus the ego
  weapons (Holy Avenger, Defender, Slay *), crowns, and wearable flags (RA/RC/RF/RL/FA/SI/…).
- **Reference** — the eight races (stat adjustments, hit die, experience factor, allowed
  classes), six classes (hit-die bonus, spell stat, skill-gain rates), and the 62 spells
  (31 mage + 31 priest: in-book letter, level, mana, base fail %, book, damage, and the levels at
  which Rogues, Rangers and Paladins get them), all transcribed from the UMoria 5.5.2 source.

---

## How it finds the character

UMoria 5.5.2 is compiled with DJGPP v2.01 and runs as a **32-bit protected-mode (DPMI)**
program under `CWSDPMI.EXE`. Its mutable state (the `py` struct, `cave[]`, `inventory[]`,
`c_recall[]`) lives in a flat 32-bit data segment that CWSDPMI/DOSBox allocates at a
session-specific linear address. There is no static byte signature to anchor a locator to, so
the trainer has **no `GameLocator`** — it drives `GameTrainers.Common.Memory`'s `MemorySearcher`
as a value scanner instead. See [.docs/ReverseEngineering.md](.docs/ReverseEngineering.md) for
the full reasoning and the image-relative offsets a future COFF-base locator could use.

The teleport feature locates `char_row` / `char_col` (two `int16` globals that track cardinal
moves) by **relative scanning**: snapshot an unknown-value baseline at Int16, walk one square,
narrow by Increased/Decreased, repeat until two candidates remain, then disambiguate by which
direction moves which one. It also needs the cave grid, found by the same shape check as Map
Reveal, because the game keeps the player in two places: the globals, and the cell whose `cptr`
is 1. Monsters attack the cell holding that marker (`creature.c`), and a step moves whatever the
old cell holds (`moria3.c` `move_char` → `move_rec`).

---

## Verified

The game-knowledge layer (the one-byte stat encoding, the `player_type` offsets, the cave cell
constants, and the spell, race, class, creature and level tables, each pinned to values in the
UMoria 5.5.2 source) and the pure
value-scanner helpers (`ScanValue` parse/width-fit/canonicalize, `FrozenValueViewModel` width
guard, `ScanRecipe` ranges) are regression-tested by the headless `FormatCheck` harness:

```powershell
.\Run.ps1 -Test -NoRun     # builds, then runs the FormatCheck harness
# or:
dotnet run --project test/FormatCheck
```

**Playing the game?** The player's guide (walkthrough, reference tables, tips and any built-in cheats) is [docs/Moria.md](../docs/Moria.md).

It exits 0 (pass) or 1 (fail). The live attach/scan/teleport path needs the game running to
exercise — it can't be smoke-tested headlessly.

---

## Project layout

```
src/MoriaTrainer/
  Game/        PlayerFormat.cs     player_type offsets, stat encoding, inventory slot indices (types.h/constant.h)
               CaveFormat.cs       cave_type cell, cptr/fval values, dungeon-shape check, whole-level magic mapping
               PlayerTeleport.cs   the game's teleport as read-validate-write: move the cptr marker, write char_row/char_col
               InvenType.cs        44-byte inven_type layout and the strict inventory check
               RaceBook.cs         the 8 playable races (player.c race[]: adjustments, hit die, classes)
               ClassBook.cs        the 6 classes (player.c class[]: hit-die bonus, spell stat, skill gains)
               MonsterBook.cs      all 279 creatures, generated from monsters.c (Balrog = c_list 278)
               ItemBook.cs         item categories with their constant.h tvals, ego weapons, crowns, flags
               SpellBook.cs        31 mage spells + 31 priest prayers (player.c + treasure.c + magic.c/prayer.c)
               LevelBook.cs        milestone depths from town to level 50 (native creatures, first items)
               ParagraphBook.cs    recall-paragraph renderer (mirrors in-game / and l commands)
               ScanGuide.cs        14 guided scan recipes (visible stat -> memory field + width + range)
  ViewModels/  MainViewModel       root: process attach, value scanner, freeze table, poll loop, guided scans
               TeleportViewModel   relative-scan teleport (locates char_row/char_col; teleports via PlayerTeleport)
               ParagraphsViewModel monster-memory reference (filter + recall text)
               ItemsViewModel      item-category reference (filter + ego/crowns/flags)
               MapsViewModel       51-level descent reference (selectable detail, jump-to-Balrog)
               ReferenceViewModel  races/classes/spells reference (read-only)
               ScanResultViewModel one surviving scan candidate
               FrozenValueViewModel a pinned address (live/target/freeze, width-guarded writes)
               IScanHost, ScanValue  scan host channel + parse helpers
  App.xaml, MainWindow.xaml         the WPF UI (Character / Freeze / Teleport / Maps / Paragraphs / Items / Reference)
test/FormatCheck/                   headless verification of the game-knowledge layer + scan helpers
.docs/         ReverseEngineering.md, StrategyGuide.md, Proposal.md
.game/         the game itself (umoria.exe, CWSDPMI.EXE, MORIA.CNF, doc/, *.hlp)
```

MVVM plumbing (`ObservableObject`/`RelayCommand`) and the process-memory access layer
(`ProcessMemory`/`MemoryRegion`/`MemorySearcher`) come from the shared `GameTrainers.Common`
library rather than being duplicated here.

---

## Notes & caveats

- **DPMI target:** UMoria's heap address changes every DOSBox session, so the trainer never
  hard-codes addresses. Every field is located by value scanning, never by adding to a fixed base.
- **Stat encoding:** each stat is **one byte** holding 3..118: 3..18 as shown, and 18/01..18/100
  as 18 + xx (18/50 is stored as 68, 18/100 as 118). There is no second byte. The guided
  `str`/`int`/`wis`/`dex`/`con`/`chr` scans use Byte width; for 18/xx type 18 + xx. Up to three
  bytes match a stat: `max_stat`, `cur_stat` and `use_stat` (the `C` screen shows `use_stat`).
- **HP and mana are 16-bit** (`int16` in `types.h`), so their guided scans use Int16. Gold and
  experience are 32-bit.
- **Edits take effect** the next time the game reads the field (e.g. opening the `C` character
  screen, or the next combat round for HP).
- **Teleport** does what the game's own teleport does to memory: it moves the player marker in
  `cave[]` (old cell `cptr` 0, target cell `cptr` 1), clears the lamp-light bit (`tl`) on the
  3 × 3 round the old square, and writes `char_col` / `char_row`. Before writing it re-reads the
  globals and the grid and refuses (writing nothing) unless the grid is a dungeon level, the
  marker is on the globals' square and nowhere else, and the target is inside the permanent wall,
  is floor you can stand on (dark, lit or corridor floor; open doors are corridor floor) and holds
  no creature. Objects, stairs and traps on the target are allowed, as in the game; a trap is not
  set off by landing on it. A failed write is rolled back without ever leaving two markers.
  The rest of the game's teleport is redrawing, which the game does on your next step: the view
  recentres and your lamp lights the new square then, so the screen may not change until you move.
- **No teleport in the town.** The town is a 22 × 66 corner of the same array (`generate.c`), not a
  dungeon-shaped grid, so the cave locator cannot find it and the teleport refuses there.
- **Saves keep the grid as it is.** A save made after a teleport by an older version of this
  trainer (which wrote only the globals) still holds the stray marker, and reloading it adds the
  real one back beside it; the teleport refuses that level until you change level.
- **Layouts:** `player_type`, `cave_type` and `inven_type` offsets are computed from the UMoria
  5.5.2 source for the DJGPP build and pinned by the harness; they have not yet been read off a
  running game.
- **Tested logic:** the game-knowledge layer, the scan helpers and the teleport's checks, write
  order and rollback (over a synthetic cave grid) are verified by `FormatCheck`. The live
  attach/scan/teleport path needs the game running to exercise.
- Requires the **.NET 8 SDK** to build and **Windows** (WPF + memory APIs).
