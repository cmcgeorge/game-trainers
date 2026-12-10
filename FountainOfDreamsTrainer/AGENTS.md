# Repository Guidelines

A WPF (.NET 8, `net8.0-windows`) live-memory trainer for the 1990 DOS RPG *Fountain of Dreams*
(Electronic Arts), running under DOSBox / DOSBox-X. Windows-only (WPF + Win32 memory APIs); the
app manifest requests administrator rights so it can `Read/WriteProcessMemory` on the emulator.

## Project Structure & Module Organization

Three projects in `FountainOfDreamsTrainer.sln`: the WPF app, its test harness, and the shared
`GameTrainers.Common` library it references.

- `src/FountainOfDreamsTrainer/` — the WPF app (`AssemblyName` `FODTrainer`, `RootNamespace`
  `FountainOfDreamsTrainer`), layered by concern:
  - `Game/` — pure data layer, no UI or process dependencies. `CharacterFormat.cs` holds the
    validated **332-byte** character-record offset table (name +0x00, cash +0x14, seven
    attributes ST/IQ/DX/WP/AP/CH/LK at +0x18 — AP is Aptitude, 32 skill-level bytes at +0x24
    (16 Active, then 16 Passive at +0x34), current CON +0x44 (signed int16), MaxCON +0x46,
    profession +0x48 (ARCHTYPE index), readied-weapon slot index +0x4A and three worn-armour
    slot indices +0x4B, rank (the level) +0x4E, sex +0x50, item count +0x52 (uint8, 0..32),
    experience toward the next rank +0x5A (uint32), next-rank threshold +0x5E (uint32),
    inventory 32×6-byte packed slots at +0x62), every field pinned to the unpacked `FOD.EXE`
    and `KEH.EXE` code. Armour class and condition are **derived**, not stored
    (`CharacterRecord.ArmorClass`/`Condition` compute them as `KEH.EXE` does). `CharacterRecord.cs`
    is a typed mutable view over a 332-byte buffer (little-endian ints, plain ASCII names, the
    first item-count slots in use; `RemoveItem` mirrors the game's own removal). `IsValidRecord`
    is the single shared occupancy test used by both `IsOccupied` and the structural scanner: a
    1..18-char NUL-terminated printable-ASCII name starting with a letter, seven attribute bytes
    each in 1..35 (the game's ceiling), a plausible MaxCON (1..999), a rank of at most 99, and a
    profession in 0..6; current CON (negative for the unconscious and dead) and sex (0 is legal)
    are deliberately not checked. `AttributeBook`/`ProfessionBook`/`SkillBook`/`ItemBook`/
    `GameFacts` are reference tables (attribute names from the game's `HDSPCT` file with descriptions from the manual, profession
    CON ranges and starting attributes from the `ARCHTYPE` file, the 32 `HDSPCT` skill entries in
    the game's own order, the 118 `GLOBALS` items in id order, game facts for process detection
    and display). The attribute order ST/IQ/DX/WP/AP/CH/LK was confirmed from `FOD.EXE`'s
    character-creation display strings and cross-checked against `ARCHTYPE`.
  - `Memory/` — `PartyLocator.cs` finds the party by **structure**, not by an anchor: Fountain of
    Dreams has no stable byte-run adjacent to the roster, so it scans for an array of three
    contiguous 332-byte records where occupied slots pack from slot 0. The game's roster actually
    has **five** slots (`CharacterFormat.RosterSlots`; party of up to 5 — 3 created characters
    plus NPCs), so a fourth or fifth member is not located; widening the window is a locator
    change, not a constant edit. Each occupied slot must pass `CharacterRecord.IsValidRecord`.
    (The roster is in fact a static global at `KEH.EXE` `DS:0xBF24`, so a data-group anchor would
    be possible; nobody has built one.) `IMemorySource.cs` is the read-only slice interface
    that `PartyLocator` needs, so the locator can be driven from a fixture in `FormatCheck`;
    `ProcessMemorySource` adapts a live `ProcessMemory` to it. The generic process-memory wrapper
    (`ProcessMemory`/`MemoryRegion`) comes from `GameTrainers.Common.Memory` (imported via csproj
    `<Using>` items), not a local copy.
  - `ViewModels/` — hand-rolled MVVM. `MainViewModel` (attach/scan/detach, poll loop, party-wide
    actions including Freeze Health, party-wide quick actions), `CharacterViewModel` (per-character
    editable fields, CON freeze, max actions, inventory view), `ReferenceViewModel` (read-only
    Attributes/Skills/Professions/Items sub-tabs), `ICharacterHost` (the write channel —
    implemented by `MainViewModel` over live memory), and the row VMs (`NamedValueViewModel`,
    `ItemRowViewModel`). `ObservableObject`/`RelayCommand` are used from
    `GameTrainers.Common.Mvvm` — note `ObservableObject` exposes `SetField(ref field, value)`.
- `test/FormatCheck/` — headless verification harness (console `Exe`), not the app.

Reverse-engineering notes and a strategy guide are in `docs/`. Dot-prefixed dirs are git-ignored
— never commit them.

## Build, Test, and Development Commands

- `.\Run.ps1` — build Release and launch (triggers a UAC prompt). Flags: `-Configuration
  Debug|Release`, `-Clean`, `-NoBuild`, `-NoRun`, `-Test`, `-Publish`.
- `.\Run.ps1 -Test -NoRun` — build and run the verification harness without launching the GUI.
- `dotnet build src\FountainOfDreamsTrainer\FountainOfDreamsTrainer.csproj -c Release` — direct build.
- `dotnet run --project test\FormatCheck` — run the harness directly.

## Coding Style & Naming Conventions

C# with `Nullable` and `ImplicitUsings` enabled, `LangVersion` `latest`; 4-space indent. Use
file-scoped namespaces (`namespace FountainOfDreamsTrainer.Game;`), XML `<summary>` docs on public
types/members, `sealed` classes by default, `const` hex for offsets, and `// --- section ---`
divider comments. No linter/formatter config is committed; match the surrounding file. Keep all
reverse-engineered constants in the `Game/` layer and follow the read-validate-write pattern (each
editor mutates the backing record then pokes only the changed byte range) so a shifted or
partially-loaded layout is never corrupted.

## Testing Guidelines

There is no xUnit/NUnit suite. `FormatCheck` builds synthetic character records with `MakeRecord`,
asserts every parsed field, the name round-trip, `IsValidRecord` (valid accepted, empty/short
buffer rejected, bad name/attributes/MaxCON/rank/profession rejected; dead, sex-0 and
attribute-35 records accepted), the reference tables (AttributeBook, ProfessionBook, SkillBook,
ItemBook — ids pinned to the game's order), signed CON and uint32 experience/threshold
round-trips (an experience write must not touch the mutation bytes), the derived condition and
AC, the inventory layout and `RemoveItem` (count, shift, readied/worn renumbering, nothing else
touched), and `PartyLocator` driven over a `FakeMemorySource` (3-member and solo rosters found
with correct names and slots, empty memory not found, cancellation honoured). When the game
folder is present (first argument, `FOD_GAME_DIR`, or the default scratch path) a final group
checks `ItemBook` against `GLOBALS` record for record, `AttributeBook`/`SkillBook` against
`HDSPCT`, `ProfessionBook` against `ARCHTYPE`, each `DISK1` character's CON, MaxCON, condition,
rank, threshold, profession, AC, inventory and skills, and the two executables' sizes; it is
skipped with a note otherwise (224 checks with the files, 185 without). It returns exit code 0
(pass) or 1 (fail). Add new checks there and keep it exiting 0.

## Commit & Pull Request Guidelines

Commit subjects are imperative, sentence-case summaries; join related changes with a semicolon.
Describe which game state a change reads/writes and how it was confirmed against the save file or
game. No PR template exists.

## Domain Notes

The game's roster is five 332-byte slots (the trainer locates the first three); occupied slots
pack from 0 and are validated by a 1..18-char letter-leading NUL-terminated ASCII name, seven
attribute bytes in 1..35, a plausible MaxCON (1..999), a rank of at most 99, and a profession in
0..6 (the locator and `IsValidRecord` share these checks; editors clamp to the same ranges so an
edit never makes a character un-locatable). Names are plain ASCII. Inventory is 32 packed
6-byte slots at +0x62 with the count at +0x52: byte 0 of a slot is the item id (an index into `GLOBALS`, 0..117), the other 5
bytes are item-specific, and slots at or past the count are unused (the creation program fills
them with `FF 00 00 00 00 00`; the game does not clear a slot it vacates). Never blank a slot in
place — remove through `CharacterRecord.RemoveItem`, which shifts, decrements the count and
renumbers +0x4A..+0x4D as `KEH.EXE`'s own routine (unpacked image 0x1060D) does. No live
memory dump was available — every offset carries a `[Static]` confidence marker, confirmed
against the shipped `DISK1` save file, the `ARCHTYPE` template and the unpacked `FOD.EXE` /
`KEH.EXE` code, but not yet verified against a running game's RAM. There is **no save editor**
and **no teleport** (map position was not identified in static analysis). Skills are one level
byte per `SkillBook` id at `+0x24 + id` (ids 0..15 the Active list, 16..31 the Passive list, in
`HDSPCT` order); the trainer reads them but does not write them. Current CON is the **signed**
word at +0x44 (1+ OK, 0..-59 UNC/SER/CRT/COM in steps of 15, -60 or less DED); Full Heal and
the Freeze Health toggle write those two bytes only, setting CON to MaxCON. Bytes the trainer
must never write: +0x23 (creation bonus points, then the weapon skill in use), +0x53..+0x57 (the
mutation state; +0x54 is the mutated-body-part bitmask), and anything past the item count.
"Max Everything" deliberately leaves experience alone: the game turns any excess over the
threshold into a loop of rank-ups, each granting 2 attribute points that must be placed before
play continues, and attributes stop at 35. Setting values to the trainer's "max" caps is
otherwise safe; the game UI may render very large numbers oddly (cosmetic).
