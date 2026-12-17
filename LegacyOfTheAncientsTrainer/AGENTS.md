# Repository Guidelines

A WPF (.NET 8, `net8.0-windows`) live-memory trainer for **Legacy of the Ancients** (Quest Software /
Electronic Arts, 1987; the 1989 IBM PC version by Al DeYoung), a single-character DOS RPG run under
DOSBox / DOSBox-X. Windows-only (WPF + Win32 memory APIs); the app manifest requests administrator
rights so it can `Read/WriteProcessMemory`.

**Status: built from static analysis only, and never run against the game.** The layout came from a
shipped `CHAR.DAT` and the manual. Read *Domain Notes* before changing or extending anything.

## Project Structure & Module Organization

Three projects in `LegacyOfTheAncientsTrainer.sln`: the WPF app, its harness, and the shared
`GameTrainers.Common` library it references (both `GameTrainers.Common.Memory` and
`GameTrainers.Common.Mvvm`, via csproj `<Using>` items — note their `ObservableObject` uses `SetField`).

- `src/LegacyOfTheAncientsTrainer/` — the app (`AssemblyName` `LoATrainer`, `RootNamespace`
  `LegacyOfTheAncientsTrainer`):
  - `Game/` — pure data, no process access.
    - `CharacterFormat.cs` — the 382-byte record's offset table, each offset tagged `[Static]` or
      `[Inferred]`, plus the ceilings the quick actions write and the limits the scan accepts.
    - `CharacterRecord.cs` — a typed mutable view over one record (little-endian `INTEGER` and `LONG`
      accessors, the space-padded name), and `IsValidRecord`, the predicate the locator and the poll
      loop both use.
    - `GameFacts.cs` — module and file names, emulator process-name hints, and manual-derived constants.
    - `SpellBook`, `WeaponBook`, `ArmorBook`, `ItemBook`, `MonsterBook`, `LocationBook` — reference
      tables for the UI. Display only: nothing in them maps to an address.
  - `Memory/CharacterLocator.cs` — structural scan, then an anchor scan; `Memory/IMemorySource.cs` is
    the seam the harness fakes a process through.
  - `ViewModels/` — hand-rolled MVVM. `MainViewModel` owns the process handle, the scan and the 600 ms
    poll; `CharacterViewModel` owns the record and writes one field at a time through `ICharacterHost`.
- `test/FormatCheck/` — headless harness (console `Exe`). **121 checks**, no game needed.

It has a structural `CharacterLocator`, **no save editor**, **no teleport**, and no `docs/` folder of
its own. The player's guide is `../docs/LegacyOfTheAncients.md`.

## Build, Test, and Development Commands

- `.\Run.ps1` — build Release and launch (triggers a UAC prompt). Flags: `-Configuration Debug|Release`,
  `-Clean`, `-NoBuild`, `-NoRun`, `-Test`, `-Publish`.
- `.\Run.ps1 -Test -NoRun` — build and run the harness without launching the GUI.
- `dotnet build src\LegacyOfTheAncientsTrainer\LegacyOfTheAncientsTrainer.csproj -c Release`
- `dotnet run --project test\FormatCheck`

## Coding Style & Naming Conventions

C# with `Nullable` and `ImplicitUsings` enabled, `LangVersion` `latest`; 4-space indent. File-scoped
namespaces, XML `<summary>` docs on public types/members, `sealed` classes by default, `const` hex for
offsets, and `// --- section ---` divider comments. No linter or formatter config is committed; match
the surrounding file. Keep every reverse-engineered constant in `Game/`, with its confidence marker.

## Testing Guidelines

There is no xUnit/NUnit suite. `FormatCheck` runs `Check(...)` assertions and exits 0 (pass) or 1
(fail). Keep it green. It covers the format constants, the reference tables, a record round-trip through
every accessor, `IsValidRecord` against good and deliberately broken records, and the locator over a
`FakeMemorySource` (found, found by structure alone, empty memory, cancellation).

Its fixture is `MakeDemoRecord` — a record built from the values the shipped `CHAR.DAT` holds
("CHRISTOPHER", hit points 200, level 1, every characteristic 15). So the harness proves the code is
consistent with that reading of the save file. **It cannot show that the reading is right, or that
memory looks like the file.**

## Commit & Pull Request Guidelines

Imperative, sentence-case subjects; join related changes with a semicolon. Say which game state a
change reads or writes — and whether it was confirmed against the live game or only against `CHAR.DAT`.

## Domain Notes

**Nothing here has been confirmed against a running game.** The layout was read out of one `CHAR.DAT`
whose first character has known values, and cross-checked with the manual. That gives the *file* layout
with fair confidence. The trainer then assumes the game keeps the same 382 bytes in memory, in the same
order. The file being exactly nine fixed-length records makes that a reasonable assumption, and it is
still an assumption: how the game reads and writes a record was not examined. The first live session
should check, in this order: that the scan finds a record at all;
that an edited value shows on the game's own character screen; and that it survives a change between
game modules (below). Until then, do not promote any marker to "Confirmed", and do not describe a
feature as working — describe it as written.

**The record-size word is the discriminator.** Bytes 4–5 of an occupied record hold its own size,
382 (`7E 01`). `IsValidRecord` starts there, and it is what keeps a structural sweep of an emulator's
whole address space from matching stray byte runs. An empty `CHAR.DAT` slot has 0 there.

**The characteristics are at mixed widths and are not contiguous.** Strength (`+0x15`), Endurance
(`+0x21`), Intelligence (`+0x45`) and Charm (`+0x5D`) are 4-byte `LONG`s; Dexterity (`+0x33`) is a 2-byte
`INTEGER`, as are hit points (`+0x2F`) and level (`+0x31`). `CharacterFormat.CharacteristicOffsets` and
`CharacteristicSizes` are parallel arrays in manual order — keep them parallel. Do not "tidy" Dexterity
to four bytes: the two bytes after it belong to something else.

**Only eight fields are known.** Name, hit points, level and the five characteristics. Gold, food,
spell charges, healing herbs, inventory, equipment and map position are somewhere in the other ~330
bytes and were never located. `CharacterFormat.MaxGold`, `PlausibleHP` and `OffMaxValues`, and
`GameFacts.MaxSpellCharges` and `MaxHealingHerbs`, are declared and **used by nothing** — they are
notes, not features. Do not wire a control to one of them until its offset has been found; a "Max Gold"
button that writes to a guessed offset is how a trainer corrupts a save.

**The scan and the setters disagree about ranges, on purpose in one direction only.** `IsValidRecord`
accepts levels 1–20 and characteristics 1–999, wider than the 1–10 and 1–100 the setters write, so a
character already edited past the trainer's own ceilings is still found. But it requires hit points of
**1–9,999**, so a character at 0 hit points is neither found nor refreshed — and because the poll loop
skips a record that fails validation *before* it applies the freeze, **Freeze HP cannot bring a
character back from zero**. If that turns out to matter in play, the fix is in `PollTick`'s ordering,
not in loosening the predicate everywhere.

**"Full Heal" writes 9,999, not the character's maximum.** Maximum hit points are not in the eight
known fields. `GameFacts.HPByLevel` has a table by level from a walkthrough, with zeros where it was
silent (levels 8 and 9); it is not used to cap anything. Whether the game tolerates hit points above
the level's maximum is untested.

**The locator returns the first match and stops.** If an emulator's memory holds the record twice — a
DOS file buffer and the game's working copy are the obvious candidates — the trainer edits whichever
comes first in address order. Nobody has looked. If live testing shows an edit landing in the trainer
but not in the game, enumerate *all* matches before suspecting the offsets.

**The game is several programs.** `LEGLIB.EXE` is the Microsoft BASIC compiler run-time (v6.00);
`MENU.EXE`, `OUT.EXE`, `DUN.EXE`, `TWNDR.EXE`, `CASDR.EXE` and `STDRV.EXE` are the game proper, chained
between as the player moves around. A record's address may well change at each hand-over. The trainer
has no anchor re-check and no automatic re-scan — the poll loop just stops refreshing when validation
fails — so the user is told to click **Re-scan**. `RedBaronTrainer` is the repository's worked example
of handling a multi-program game properly.

**The anchor scan is weak and knows it.** It looks for `LEGACY OF THE ANCIENTS` and then searches the
256 KB that follow for a valid record. The modules are EXEPACK-compressed, so there is no reason to
expect that string at a fixed distance from anything; it is a second chance, not a locate.

**Writes are field-sized.** `CharacterViewModel.Poke(offset, length)` sends only the bytes of the field
that changed, through `ProcessMemory.WriteRange`. Keep it that way: the rest of the record is state the
game owns and the trainer does not understand.

**The freeze baseline only moves when the freeze is off.** `RefreshLiveSummary` copies the game's bytes
into the record every poll but updates `_hpFreezeValue` only while Freeze HP is unticked; editing hit
points or healing moves it explicitly. That is what lets the value be pinned rather than chased.

**The process list auto-attaches to anything that looks like an emulator.** `GameFacts.EmulatorHints`
is a substring match (`dosbox`, `scummvm`, `qemu`, …), and the first hit is attached to on start-up. With
two emulators running it takes the first by name. Unlike the native-target trainers there is no exact
match to prefer.
