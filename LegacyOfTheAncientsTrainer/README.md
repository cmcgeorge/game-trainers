# Legacy of the Ancients — Live Trainer

A WPF (.NET 8) trainer for the DOS RPG **Legacy of the Ancients** (Quest Software / Electronic Arts,
1987; the 1989 IBM PC version by Al DeYoung). It attaches to the running game inside DOSBox or
DOSBox-X, locates the character record in the emulated memory, and lets you edit it live — name, hit
points, level and the five characteristics (Strength, Endurance, Dexterity, Intelligence, Charm) — with
a **Freeze HP** toggle and one-click **max** actions. Six reference tabs carry the game's spells,
weapons, armour, items, monsters and locations.

> Single-player cheat tool for your own game. Nothing here touches other machines or online services.

**Read this before relying on it.** The record layout was worked out from the game's `CHAR.DAT` save
file and the manual, not from a running game: no live memory dump was available. Every offset carries a
confidence marker — **[Static]** (confirmed against a shipped `CHAR.DAT` and/or the manual) or
**[Inferred]** — and the assumption underneath all of them, that the record in memory is laid out like
the record on disk, **has not been tested against a live session**. Check one edit against the game's
own character screen before trusting the rest.

The player's clue book and strategy guide is
[`../docs/LegacyOfTheAncients.md`](../docs/LegacyOfTheAncients.md).

---

## Quick start

1. **Launch Legacy of the Ancients** in DOSBox / DOSBox-X and play past the title screen, so a
   character is loaded.
2. Run `.\Run.ps1` from this folder. A UAC prompt appears — the trainer needs administrator rights to
   `Read/WriteProcessMemory`.
3. A process whose name looks like an emulator (`dosbox`, `dosbox-x`, `dosbox-staging`, `scummvm`,
   `pcem`, `86box`, `qemu`, `boxer`) is preselected and attached to automatically. Otherwise pick the
   process and click **Attach**.
4. Attaching scans for the character. The status bar reads *"Found character: <name>."* — or
   *"No character found. Make sure the game is loaded (past the title screen), then Re-scan."*

## What it can edit

| Field | Stored as | Range the trainer writes |
| --- | --- | --- |
| Name | 15 bytes of space-padded ASCII at `+0x06` | up to 15 characters |
| Hit points | 2-byte signed integer at `+0x2F` | 0 – 9,999 |
| Level | 2-byte signed integer at `+0x31` | 1 – 10 |
| Strength | 4-byte signed integer at `+0x15` | 1 – 100 |
| Endurance | 4-byte signed integer at `+0x21` | 1 – 100 |
| Dexterity | **2-byte** signed integer at `+0x33` | 1 – 100 |
| Intelligence | 4-byte signed integer at `+0x45` | 1 – 100 |
| Charm | 4-byte signed integer at `+0x5D` | 1 – 100 |

Each edit writes only the bytes of the field that changed.

### Freeze toggle

**Freeze HP** holds hit points at the value they had when it was ticked (or were edited to since),
re-writing them on a 600 ms poll.

### Quick actions

- **Full Heal** — hit points to 9,999. That is the trainer's ceiling, not the character's own maximum
  for its level, which the trainer does not know how to read.
- **Max Characteristics** — all five to 100.
- **Max Everything** — the two above, and level 10.

### Reference tabs

Spells (6), Weapons (9), Armor (5), Items (24), Monsters (44) and Locations (17), transcribed from the
manual and a walkthrough. They are for reading only; nothing in them is tied to an address.

## What it does not do

- **Gold, food, spell charges, inventory, healing herbs and map position are not edited.** Their offsets
  in the record were never identified.
- **There is no save editor.** `CHAR.DAT` is never opened or written. Edits reach disk when the game
  itself saves.
- **There is no teleport.**

## How it finds the character

The game is compiled Microsoft BASIC, and its one character is a **382-byte record** (`CHAR.DAT` is
3,444 bytes: nine of them). The locator tries two things in order:

1. **Structural scan** (primary). It walks every readable region of the emulator looking for a 382-byte
   window that passes `CharacterRecord.IsValidRecord`: the record-size word `0x017E` at bytes 4–5 of the
   header, a printable name of at least two characters that starts with a letter, hit points between 1
   and 9,999, a level between 1 and 20, and all five characteristics between 1 and 999. The record-size
   word is what rejects most stray byte runs.
2. **Anchor scan** (secondary). It looks for the string `LEGACY OF THE ANCIENTS` and searches the 256 KB
   after each hit for a record of the same shape.

The first match wins. The poll loop re-reads that address every 600 ms and ignores a read that no
longer validates.

Two consequences worth knowing:

- A character at **0 hit points** does not validate, so it cannot be found, and a located one stops
  refreshing until its hit points are above zero again.
- If the emulator holds more than one copy of the record — a file buffer as well as the game's working
  copy, say — the trainer edits whichever it met first. Whether that happens has not been established.
  If an edit shows in the trainer but not in the game, that is the first thing to suspect.

## Verification

```powershell
.\Run.ps1 -Test -NoRun
# or:
dotnet run --project test\FormatCheck
```

`FormatCheck` runs **121 checks** with no game present: the format constants, the reference tables, a
record round-trip through every accessor, `IsValidRecord` against good and deliberately broken records,
and the locator driven over a fake address space (found by either strategy, found by structure alone,
nothing found in empty memory, cancellation honoured). It exits 0 on success and 1 on any failure.

It cannot tell you whether the layout matches a running game. Nothing headless can.

## Project layout

```
LegacyOfTheAncientsTrainer.sln
Run.ps1
src/LegacyOfTheAncientsTrainer/     (assembly LoATrainer)
  Game/        CharacterFormat (offsets), CharacterRecord (typed view + validation), GameFacts,
               SpellBook, WeaponBook, ArmorBook, ItemBook, MonsterBook, LocationBook
  Memory/      CharacterLocator, IMemorySource
  ViewModels/  MainViewModel, CharacterViewModel, NamedValueViewModel, ReferenceViewModel
  MainWindow.xaml
test/FormatCheck/
```

It references the shared `GameTrainers.Common` library for process access (`ProcessMemory`,
`MemoryRegion`) and the MVVM base types.

## Notes & caveats

- The game is several programs, not one: `LEGLIB.EXE` (the Microsoft BASIC compiler run-time, v6.00)
  and the modules `MENU.EXE`, `OUT.EXE`, `DUN.EXE`, `TWNDR.EXE`, `CASDR.EXE` and `STDRV.EXE` — by their
  names, the menu and the outdoor, dungeon, town and castle parts of the game. Whether the character
  record keeps its address when the game moves from one to another was never checked; if the character
  stops updating after such a change, click **Re-scan**.
- Characteristics are stored at mixed widths — four are 4-byte, Dexterity is 2-byte — and are not
  contiguous. That is as the save file has them, not a typo.
- A block of five `0x7FFF` values at `+0x110` is noted in the layout as *[Inferred]* (possibly maximums
  or spell data) and is left alone.
