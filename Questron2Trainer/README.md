# Questron II — Live Trainer

A WPF (.NET 8) trainer for the 1988 SSI DOS RPG **Questron II**. It attaches to the
running game (inside DOSBox / DOSBox-X), locates the single character record in the
emulated memory, and lets you edit it live — HP, Food, Gold, five attributes
(Charisma, Strength, Agility, Stamina, Intelligence), rank, readied weapon and
worn armour, spell charges, and name — with per-vital **freeze** toggles and one-click
**max** actions.

**Playing the game?** The player's guide (walkthrough, reference tables, tips and any built-in cheats) is [docs/Questron2.md](../docs/Questron2.md).

> Single-player cheat tool for your own game. Nothing here touches other machines or online services.

The record layout was reverse-engineered from static analysis of the shipped
`DEMOFILE` save (the demo character "The Thing": HP 200, Food 188, Gold 162, all
attributes 15, rank Plebe) and cross-checked against the game manual and strings
extracted from `START.EXE`. No live memory dump was available, so every offset
carries a confidence marker: **[Static]** (confirmed against the DEMOFILE, the
manual and/or `START.EXE`'s unpacked code) or **[Inferred]** (plausible from the DEMOFILE but not independently
confirmed). See [docs/Questron2-Reverse-Engineering.md](docs/Questron2-Reverse-Engineering.md).

---

## Quick start

1. **Launch Questron II** in DOSBox/DOSBox-X and play past the title screen (the
   character record only lives in memory once the game is loaded).
2. **Build & run the trainer:**
   ```powershell
   .\Run.ps1
   ```
   This builds Release and launches `Q2Trainer.exe`, which requests administrator
   rights via UAC — reading/writing another process's memory needs them, especially
   if the emulator is elevated.
3. **Attach:** pick the emulator process from the dropdown (DOSBox/DOSBox-X/etc. are
   auto-sorted to the top) and click **Attach**. It scans memory and finds the
   character automatically.
4. **Edit:** change any field on the character sheet. Edits are written to the game
   *immediately* (they take effect when the game next reads the field — e.g. opening
   the character screen in-game).

If the scan finds nothing, make sure the game is loaded past the title screen, then
click **Re-scan**.

---

## What it can edit

The trainer decodes a **256-byte** character record:

- **Identity** — name (16-byte ASCII field) and rank (`+0x4C`: 0 Plebe, 1 Adventurer,
  2 Scout, 3 Apprentice, 4 Knight). The manual's "LEVEL" ("how far along you are in
  the quest") is this rank name. The editor stops at Knight, because loading a save
  caps the rank there. Baron (5) comes only with the ending.
- **Vitals** — HP, Food, and Gold (all `uint16` LE).
- **Attributes** — Charisma, Strength, Agility, Stamina, Intelligence (one byte each,
  1–80). 80 is the game's own ceiling: its raise-attribute routine and its save loader
  both clamp there. Mesron's promotions alone take Strength from 15 to 35.
- **Equipment** — the readied weapon (`+0x0C`, 0 = Dagger … 13 = Crossbow) and the
  worn armour (`+0x0D`, 0 = Rawhide … 6 = Ribbed Plate). Both are indexes into the
  14-weapon and 7-armour tables in the order `START.EXE` stores them; `0xFF` means none.
  Both offsets were read from the game's own code (see the RE notes). Earlier versions
  wrote `+0x10`/`+0x11` instead, which most likely hold the saved map position, and
  listed only ten weapons.
- **Spells** — eight spell-charge bytes (one per spell, 0–99 each).

### Freeze toggles

The toolbar has **Freeze HP**, **Freeze Food**, and **Freeze Gold** checkboxes. While
a vital is frozen the poll loop re-pins its value every tick, so it never drops in
play. Toggle it off to let the value move again.

### Quick actions

- **Toolbar** (party-wide): Full Heal, Max Attributes, Max Spells, Max Gold, Max
  Everything.
- **Character sheet** (per-character): same actions repeated for convenience.

"Max" targets: attributes 80 (the game's cap), HP/Food 9999, gold 65535, spell
charges 99. **Max Everything does not change the rank**: rank is quest progress, and
each real promotion also raises attributes and sets story flags.

> Earlier versions had a "Level" field that wrote `+0x18`. That byte is actually the
> number of Daggers carried (`+0x18`…`+0x25` hold one count per weapon). They also
> showed four made-up rank names and capped attributes at 25, so the trainer could not
> find a character once a promotion had raised Strength past 25.

---

## How it finds the character

The character record's live address changes every DOSBox session, so the trainer
never hard-codes it. Instead it tries two strategies in order:

1. **Anchor** — the copyright string `"Questron II (C) 1988 S.S.I."` appears in the
   game's data segment and loads verbatim into guest RAM. `START.EXE` keeps the
   record in a far segment just below that data segment, so the record is always
   exactly `0x126A` bytes **before** the string. The locator reads it there and
   accepts it only if it passes `IsValidRecord`. Earlier versions searched 256 KB
   *forward* of the anchor, where the record never is.
2. **Structural scan** (fallback) — scans all readable memory for a 256-byte window
   that passes `IsValidRecord`: a 2–15 character printable-ASCII name starting with a
   letter, plausible HP and Food (both up to 9,999), five attributes each in 1–80, a
   weapon and armour that are real ids or `0xFF`, eight spell charges in 0–99, and a
   rank in 0–5. Running the locator over the whole unpacked `START.EXE` image finds
   nothing, so the wider attribute range has not made the scan loose.

---

## Verification

```powershell
.\Run.ps1 -Test -NoRun     # builds, then runs the FormatCheck harness
# or:
dotnet run --project test/FormatCheck
```

`FormatCheck` asserts format constants, reference tables (spells, weapons, armor,
items, monsters, locations), character record round-trip (encode/decode all fields),
`IsValidRecord` validation (accepts the demo record, "no weapon/armour", attributes up
to 80 and rank Baron; rejects all-zeros, bad name, HP=0, attributes of 0 or above 80,
rank above 5, out-of-range equipment, 1-char name, 16-byte name with no null), and the
locator driven over a synthetic address space. The locator checks cover: the record
found at the anchor distance rather than at a decoy below or ahead of it, a promoted
character found, the structural fallback with attributes past 25, near-miss records
rejected, empty memory, and cancellation. When a Questron II folder is present
(`Q2_GAME_DIR`, a `.game` folder, or the usual DOSBox scratch folder), it also checks the
shipped files: the `DEMOFILE`'s Dagger, Rawhide and Plebe, and `START.EXE`'s weapon and
armour strings, pointer tables, pickers, load routine, ranged-weapon test, rank display,
rank and attribute caps, and final promotion. It then unpacks the EXE and checks the
message-table entries by index and the anchor-to-record distance. Finally it runs the
locator over the real image, which finds nothing in the pristine image and finds the
DEMOFILE once that is loaded where the game keeps it. It runs 155 checks without the
game folder and 186 with it. Exits 0 (pass) or 1 (fail).

---

## Project layout

```
src/Questron2Trainer/
  Game/        CharacterFormat.cs     the 256-byte offset table with [Static]/[Inferred] markers
               CharacterRecord.cs     typed, mutable view over a 256-byte buffer
               GameFacts.cs           static game facts (title, exe, copyright string, emulator hints)
               SpellBook.cs           5 spells (Magic Missile, Fireball, Sonic Whine, Time Sap, Destruct)
               WeaponBook.cs          14 weapons in EXE order (Dagger … Crossbow)
               ArmorBook.cs           7 armor types (Rawhide … Ribbed Plate)
               ItemBook.cs            25 items (12 keys, 11 quest items, 2 transports)
               MonsterBook.cs         39 monsters extracted from START.EXE strings
               LocationBook.cs        26 locations (towns, cathedrals, castles, tombs, dungeons)
  Memory/      IMemorySource.cs       read-only interface for testability
               CharacterLocator.cs    anchor + structural scan locator
  ViewModels/  MainViewModel, CharacterViewModel, NamedValueViewModel, ReferenceViewModel, ICharacterHost
  App.xaml, MainWindow.xaml           the WPF UI
test/FormatCheck/                     headless verification harness (100 checks)
docs/                                 RE notes and strategy guide
```

MVVM plumbing (`ObservableObject`/`RelayCommand`) and the process-memory access layer
come from the shared `GameTrainers.Common` library rather than being duplicated here.

---

## Notes & caveats

- **No live memory dump was available.** Every offset is marked **[Static]** (confirmed
  against the DEMOFILE and/or manual) or **[Inferred]** (plausible but unconfirmed).
  The layout should be verified against a running game at the first opportunity.
- Edits take effect the next time the game reads the field (e.g. opening the character
  screen).
- The game engine is `START.EXE`, an EXEPACK-compressed Microsoft C 1987 build by
  Westwood Associates / Quest Software / SSI, version 1.2.
- Requires the **.NET 8 SDK** to build and **Windows** (WPF + memory APIs).
