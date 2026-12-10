# Fountain of Dreams Trainer

A live-memory trainer for **Fountain of Dreams** (Electronic Arts, 1990), the post-apocalyptic
RPG set in the irradiated ruins of Florida.

## Quick Start

1. Launch Fountain of Dreams in **DOSBox** or **DOSBox-X**.
2. Run `.\Run.ps1` (builds and launches the trainer; a UAC prompt appears because the trainer
   needs admin rights to read/write the game's memory).
3. Pick the DOSBox process from the drop-down and click **Attach**.
4. The trainer scans the emulator's memory for the party roster and displays each character.
5. Edit attributes, cash, constitution, rank (level), experience, and more; changes take effect
   live.

## What It Does

- **Auto-locates the party** by structural scan — no manual value searching (unlike Cheat Engine).
  The locator sweeps the emulator's address space for the 332-byte character records by their
  shape (name, attributes in range, plausible MaxCON/rank/profession). The game's party holds up to
  **five** (the three characters you create plus recruited NPCs); the locator finds and shows the
  first **three** roster slots, so a fourth or fifth member is not shown.
- **Live editing**: attributes (ST/IQ/DX/WP/AP/CH/LK — AP is **Aptitude**; up to 35, the game's
  own ceiling), cash, current CON/MaxCON, rank (the game's name for level), experience toward the
  next rank, and the next-rank threshold — all written back to the game immediately. Armour
  class and condition (OK/UNC/SER/CRT/COM/DED) are shown as the game computes them; AC is not
  stored, so it is not editable — change what the character wears instead.
- **Freeze Health**: pins current CON to MaxCON each tick so the party never dies.
- **Quick actions**: Full Heal, Max Attributes, Max Money, Max Everything (attributes to 35,
  MaxCON to at least 99 with CON full, max money; experience is left alone, because the game
  would spend a huge value as dozens of rank-ups at once) — per character or party-wide.
- **Inventory**: view the 32 inventory slots by item name, and remove an item the way the game
  does when you discard it (later items move up a slot; the item count and the readied/worn
  slot indices are kept in step).
- **References tab**: browse attributes, skills, professions, and items. Items are the game's own
  118-entry `GLOBALS` table in id order; skills are the game's own `HDSPCT` table (16 Active and
  16 Passive entries, including mutations and a few entries the manual never mentions).

## Character Record Layout

The 332-byte record was reverse-engineered from the shipped `DISK1` save file, the `ARCHTYPE`
profession template file, and the code of both executables after unpacking them (`FOD.EXE`'s
new-character routines; `KEH.EXE`'s character sheet, healing, rank-up and inventory code):

| Offset | Size | Field |
|--------|------|-------|
| 0x00   | 20   | Name (null-terminated ASCII + quote text) |
| 0x14   | 4    | Cash (uint32 LE) |
| 0x18   | 7    | Attributes: ST, IQ, DX, WP, AP (Aptitude), CH, LK (1 byte each; at most 20 at creation, 35 after rank-ups) |
| 0x24   | 32   | Skill levels: 16 Active at 0x24, 16 Passive at 0x34 (one byte per `HDSPCT` entry) |
| 0x44   | 2    | Current CON (signed int16 LE; 0 and below = UNC..COM, -60 or less = DED) |
| 0x46   | 2    | MaxCON (uint16 LE) |
| 0x48   | 1    | Profession (index into `ARCHTYPE`, 0-6) |
| 0x4A   | 4    | Inventory slot of the readied weapon, then of three worn armour pieces (0xFF = none) |
| 0x4E   | 1    | Rank — the level (1-99) |
| 0x50   | 1    | Sex (0 other, 1 male, 2 female) |
| 0x52   | 1    | Number of items carried (0-32) |
| 0x54   | 4    | Mutation state (+0x54 is a bitmask of mutated body parts) — never written |
| 0x5A   | 4    | Experience toward the next rank (uint32 LE) |
| 0x5E   | 4    | Experience needed for the next rank (uint32 LE) |
| 0x62   | 192  | Inventory: 32 slots x 6 bytes, packed; byte 0 = item id (index into `GLOBALS`) |

Every row from 0x24 down is pinned to the game's own code and to the shipped `DISK1`, whose
three characters decode to CON -60/25 (Ojnab Bob, dead), 15/15 and 17/17, ranks 1, 2 and 3,
professions Mechanic, Yuppie and Hood, and their starting kits. Armour class is not stored: the
game sums the AC of the worn pieces, or uses the profession's base AC when nothing is worn.

An earlier version of this table had CON at 0x23 (that byte is the creation program's unspent
bonus points, and in play the id of the weapon skill in use), armour class at 0x44 (the low byte of current
CON), profession at 0x1F, level at 0x50 (the sex byte), experience at 0x54 (the mutation mask —
"max experience" mutated the character), a 16-bit threshold, a "rank" at 0x52 (the item count),
and 27 inventory slots at 0x80. All of those were wrong.

See `docs/FountainOfDreams-Reverse-Engineering.md` for the full analysis.

## Architecture

- **`src/FountainOfDreamsTrainer/Game/`** — game-knowledge layer: `CharacterFormat` (offset
  constants), `CharacterRecord` (typed mutable view), `AttributeBook`, `ProfessionBook`,
  `SkillBook`, `ItemBook`, `GameFacts`.
- **`src/FountainOfDreamsTrainer/Memory/`** — `IMemorySource` interface and `PartyLocator`
  (structural scan, like Wasteland's).
- **`src/FountainOfDreamsTrainer/ViewModels/`** — hand-rolled MVVM (`MainViewModel`,
  `CharacterViewModel`, `ReferenceViewModel`, row view models).
- **`test/FormatCheck/`** — headless verification harness (run with `.\Run.ps1 -Test -NoRun`).
- References `GameTrainers.Common` for shared `ProcessMemory`/`MemoryRegion` and
  `ObservableObject`/`RelayCommand`.

## Build & Test

```powershell
.\Run.ps1                           # Build Release + launch
.\Run.ps1 -Configuration Debug      # Build Debug + launch
.\Run.ps1 -Test -NoRun              # Run tests without launching
.\Run.ps1 -Clean                    # Clean + build + launch
.\Run.ps1 -Publish                  # Single self-contained exe
```

## Game Info

- **Title**: Fountain of Dreams
- **Publisher**: Electronic Arts
- **Year**: 1990
- **Platform**: DOS
- **Engine**: Microsoft C 1988, EXEPACK-compressed (`KEH.EXE` = main engine, 78,403 bytes;
  `FOD.EXE` = character creation launcher, 19,515 bytes)
- **Party size**: Up to 5 — the 3 characters you create plus recruited NPCs (the trainer shows
  the first 3 roster slots)
- **Professions**: Survivalist, Vigilante, Medic, Hood, Mechanic (playable); Yuppie, Clown (NPC)
