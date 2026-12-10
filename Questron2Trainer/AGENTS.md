# Repository Guidelines

A WPF (.NET 8, `net8.0-windows`) live-memory trainer for the 1988 SSI DOS RPG
*Questron II*, running under DOSBox / DOSBox-X. Windows-only (WPF + Win32 memory
APIs); the app manifest requests administrator rights so it can
`Read/WriteProcessMemory` on the emulator.

## Project Structure & Module Organization

Three projects in `Questron2Trainer.sln`: the WPF app, its test harness, and the
shared `GameTrainers.Common` library it references.

- `src/Questron2Trainer/` — the WPF app (`AssemblyName` `Q2Trainer`, `RootNamespace`
  `Questron2Trainer`), layered by concern:
  - `Game/` — pure data layer, no UI or process dependencies. `CharacterFormat.cs`
    holds the 256-byte character-record offset table with **[Static]** and
    **[Inferred]** confidence markers (no live dump was available). `CharacterRecord.cs`
    is a typed mutable view over a 256-byte buffer with LE accessors. `GameFacts.cs`
    holds static game facts (title, publisher, developer, copyright string used as the
    locator anchor, emulator process hints). `SpellBook`/`WeaponBook`/`ArmorBook`/
    `ItemBook`/`MonsterBook`/`LocationBook` are reference tables extracted from
    START.EXE strings and the game manual.
  - `Memory/` — `IMemorySource.cs` is the read-only interface the locator needs
    (exists so the locator can be driven from a fixture in the test harness).
    `CharacterLocator.cs` finds the character by **anchor** (the copyright string
    `"Questron II (C) 1988 S.S.I."`; the record sits exactly
    `CharacterFormat.RecordBeforeAnchor` = `0x126A` bytes *before* it, read and validated
    there) with a **structural scan** fallback (sweeps all readable memory for a
    256-byte window passing `IsValidRecord`). The generic process-memory wrapper
    (`ProcessMemory`/`MemoryRegion`) comes from `GameTrainers.Common.Memory`
    (imported via csproj `<Using>` items), not a local copy.
  - `ViewModels/` — hand-rolled MVVM. `MainViewModel` (attach/scan/detach, poll loop,
    quick actions), `CharacterViewModel` (per-character editable fields, freeze, max
    actions), `NamedValueViewModel` (attribute rows), `ReferenceViewModel` (read-only
    reference tables), `ICharacterHost` (the write channel). Views (`*.xaml`) bind to
    these. `ObservableObject`/`RelayCommand` are used from
    `GameTrainers.Common.Mvvm` — note `ObservableObject` exposes `SetField(ref field,
    value)`.
- `test/FormatCheck/` — headless verification harness (console `Exe`), not the app.

RE notes and a strategy guide live in `docs/`. Dot-prefixed dirs (`.docs/`, `.data/`,
`.game/`) are git-ignored — never commit them.

## Build, Test, and Development Commands

- `.\Run.ps1` — build Release and launch (triggers a UAC prompt). Flags:
  `-Configuration Debug|Release`, `-Clean`, `-NoBuild`, `-NoRun`, `-Test`, `-Publish`.
- `.\Run.ps1 -Test -NoRun` — build and run the verification harness without launching
  the GUI.
- `dotnet build src\Questron2Trainer\Questron2Trainer.csproj -c Release` — direct
  build.
- `dotnet run --project test\FormatCheck` — run the harness directly.

## Coding Style & Naming Conventions

C# with `Nullable` and `ImplicitUsings` enabled, `LangVersion` `latest`; 4-space
indent. Use file-scoped namespaces (`namespace Questron2Trainer.Game;`), XML
`<summary>` docs on public types/members, `sealed` classes by default, `const` hex
for offsets, and `// --- section ---` divider comments. No linter/formatter config is
committed; match the surrounding file. Keep all reverse-engineered constants in the
`Game/` layer and follow the read-validate-write pattern so a shifted layout is never
corrupted.

## Testing Guidelines

There is no xUnit/NUnit suite. `FormatCheck` runs 155 checks without the game folder
and 186 with it. It covers:
- format constants: the equipment, rank and anchor offsets, pinned to the `START.EXE`
  operands they come from;
- reference tables (spells/weapons/armor/items/monsters/locations/ranks), with the 14
  weapons, 7 armours and 6 ranks in EXE order;
- character record round-trip, including that a rank edit never touches the Dagger count
  at `+0x18`;
- `IsValidRecord`: it accepts attributes up to 80, rank Baron and 0xFF "no
  weapon/armour", and rejects attributes of 0 or above 80, rank above 5, weapon above 13,
  armour above 6, HP 0 and malformed names;
- the locator over a `FakeMemorySource`: the record found at the anchor distance and not
  at decoys below or ahead of it, a promoted character found, fallback to the structural
  scan, attributes past 25 found, seven near-miss records rejected, empty memory, and
  cancellation;
- when a Questron II folder is found (`Q2_GAME_DIR`, a `.game` folder, or
  `C:\Temp\Scratch\Win31DOSBox\C-DRIVE\GAMES\QUESTRON2`), the shipped `DEMOFILE` and
  `START.EXE`. That means the demo character's Dagger, Rawhide and Plebe, and the EXE's
  weapon/armour strings, pointer tables, pickers, load routine, ranged-weapon test, rank
  display, rank and attribute caps and final promotion. It also unpacks the EXE (an
  in-harness EXEPACK decoder) to check the message table by index and the
  anchor-to-record distance, then runs the locator over the real image. It finds nothing
  in the pristine image and finds the DEMOFILE once that is loaded at its real address.
  This group is skipped with a note when the folder is absent. Exits 0 (pass) or 1 (fail). Any parser/format change
must keep the harness green.

## Commit & Pull Request Guidelines

Commit subjects are imperative, sentence-case summaries; join related changes with a
semicolon. Describe which game state a change reads/writes and how it was confirmed
against the game files or manual. No PR template exists.

## Domain Notes

Questron II is a **single-character RPG** (unlike the party-based Dragon Wars or
Wasteland), so there is exactly one 256-byte character record in memory at a time.
The record layout was reverse-engineered from the shipped `DEMOFILE` save (the demo
character "The Thing": HP 200, Food 188, Gold 162, all attributes 15, rank Plebe) and
cross-checked against the game manual and strings extracted from `START.EXE`. No live
memory dump was available, so every offset carries a **[Static]** (confirmed against
the DEMOFILE, the manual and/or the unpacked `START.EXE` code) or **[Inferred]** (plausible but unconfirmed) confidence
marker. The layout should be verified against a running game at the first opportunity.

The game engine is `START.EXE`, an EXEPACK-compressed Microsoft C 1987 build by
Westwood Associates / Quest Software / SSI, version 1.2. Five spells (Magic Missile,
Fireball, Sonic Whine, Time Sap, Destruct), fourteen weapons, seven armor types, twelve
keys, eleven quest items, two transports, ~39 monsters, and ~26 locations were
recovered from the EXE's string table.

**Equipment was checked against the code, not only the strings.** `START.EXE` unpacks
with a standard EXEPACK decoder. The prefix it stores uncompressed is already in place,
so copy it across; the 2,376 relocations then consume the packed block exactly. In the
unpacked code the record lives at `seg:0x8020`, where the load routine reads the save's
first 255 bytes. The code addresses the readied weapon as `[0x802C]` (record `+0x0C`) and
the worn armour as `[0x802D]` (`+0x0D`), both 0-based indexes into the far-pointer message
table at DGROUP `0x1E08` (14 weapons) and `0x1E44` (7 armours); `0xFF` means none. The
weapons carried are 14 count bytes at `+0x18` and the armour carried 7 bytes at `+0x27`.
`WeaponBook`/`ArmorBook` must stay in that order. Ids 11 and 13 (Shortbow, Crossbow) are
the ones the combat code treats as ranged. Do not move the equipment back to
`+0x10`/`+0x11`: the load routine copies those into the map-position globals (DEMOFILE
`07 05`). The `FormatCheck` shipped-files group pins all of this.

**Rank, attributes and the anchor come from the code too.**
- *Rank.* There is no "Level" field. `+0x18` is the Dagger count, and an earlier "Level"
  editor wrote it. The game's "LEVEL" (manual) is the **rank** at `+0x4C` (`[0x806C]`).
  The status screen (an overlay) prints `rankNames[rank]` from the message table at
  DGROUP `0x1CAC`, whose first six entries are Plebe, Adventurer, Scout, Apprentice,
  Knight and Baron. Mesron's promotions write 1–4, the final one increments 4 to 5, and
  loading a save caps the rank at 4. So the editor clamps to `MaxEditableRank` (4),
  validation accepts up to `MaxRank` (5), and "Max Everything" leaves the rank alone:
  real promotions also raise attributes and set story flags.
- *Attributes.* The game's cap is **80**: the raise-attribute routine and the save
  loader both clamp to `0x50`. Promotions add +5/+10/+5 to Strength, so a Knight has 35.
  The old 1–25 range made `IsValidRecord`, and so the locator, reject a promoted
  character.
- *Anchor.* The record's far segment is the image-relative `0x1E7D` and DGROUP is
  `0x269C`, so the record (image `0x267F0`) sits `0x126A` bytes *before* the copyright
  string (DGROUP:`0x109A`). The old 256 KB *forward* window could not reach it.
- Keep the structural fallback strict. It still needs a valid name, HP, food, five
  attributes, real equipment ids, eight spell charges of 99 or less, and a rank of 5 or
  less. The harness runs it over the whole real image to prove it finds nothing.
