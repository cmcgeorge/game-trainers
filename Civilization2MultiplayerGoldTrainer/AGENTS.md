# Repository Guidelines

A WPF (.NET 8, `net8.0-windows`) live-memory trainer **and** save editor for **Sid Meier's Civilization II
Multiplayer Gold Edition** (MicroProse, 1998; the CD build `5.2.5f Multiplayer 16-November-98`, PE
timestamp `0x365099B4`). A native 32-bit Windows target — no DOSBox, no guest-address translation.
Windows-only (WPF + Win32 memory APIs); the app manifest requests administrator rights so it can
`Read/WriteProcessMemory`.

## Project Structure & Module Organization

Three projects in `Civilization2MultiplayerGoldTrainer.sln`: the WPF app, its harness, and the shared
`GameTrainers.Common` library it references (both `GameTrainers.Common.Memory` and
`GameTrainers.Common.Mvvm`, via csproj `<Using>` items — note their `ObservableObject` uses `SetField`).

- `src/Civilization2MultiplayerGoldTrainer/` — the app (`AssemblyName` `Civ2MgeTrainer`, `RootNamespace`
  `Civilization2MultiplayerGoldTrainer`), layered by concern:
  - `Game/` — pure data and logic, no WPF, fully testable.
    - `GameFacts.cs` — process name, the build fingerprint, engine limits, UI presets.
    - `Civ2Layout.cs` — **every recovered offset**, as an RVA or a record offset, each tagged
      `[Confirmed]`/`[Observed]`/`[Reported]`, plus the pure predicates (`ValidateHeader`,
      `ValidateCiv`, `IsLiveCity`, `IsLiveUnit`, `ValidateMapHeader`, the three rule-table checks).
    - `PeImage.cs` — parses the mapped PE header; section ranges are read from the target.
    - `GameLocator.cs` — chain A (module base + RVAs) → chain B (find the rule tables by shape) →
      one validator with three verdicts. Returns a `Civ2Location` or null with `LastError` set.
    - `GameImage.cs` — `IGameImage`, the seam that makes the editor indifferent to where the game
      lives, and `LiveGameImage` (a running process). `SaveFile.cs` is the other implementation.
    - `GameEditor.cs` — **every edit the trainer makes**, written once against `IGameImage`.
    - `RuleSet.cs` — the rules in force, from the running game's tables, from a `RULES.TXT`, or from
      `DefaultRules.cs` (generated from the stock `RULES.TXT`; do not hand-edit).
  - `Memory/IMemorySource.cs` — the seam that lets the locator and `LiveGameImage` be driven over a
    synthetic address space.
  - `ViewModels/` — hand-rolled MVVM. `MainViewModel` owns whatever is open (a process or a save), the
    poll loop and every tab; row view-models own one record each and write field-at-a-time through
    `IGameHost`.
- `test/FormatCheck/` — headless harness (console `Exe`, `net8.0-windows` + `UseWPF` because it
  references the WPF app). **654 checks** with no game present; more with an installed copy; nine more
  with `--live`.

It **has a `GameLocator`**, **has a save editor**, and has **no value scanner**: the world is in static
arrays, so if a locate fails the fix is a better locator, not a scan.

## Build, Test, and Development Commands

- `.\Run.ps1` — build Release and launch (triggers a UAC prompt). Flags: `-Configuration Debug|Release`,
  `-Clean`, `-NoBuild`, `-NoRun`, `-Test`, `-Publish`.
- `.\Run.ps1 -Test -NoRun` — build and run the harness without launching the GUI.
- `dotnet run --project test\FormatCheck` — the harness. `-- --live` adds a read-only attach to a
  running game; `-- --no-install` skips the installed-game group.
- `Civ2MgeTrainer.exe "<path>.SAV"` — opens a save on start-up instead of attaching.

## Coding Style & Naming Conventions

C# with `Nullable` and `ImplicitUsings` enabled, `LangVersion` `latest`; 4-space indent. File-scoped
namespaces, XML `<summary>` docs on public types/members, `sealed` classes by default, `const` hex for
offsets, and `// --- section ---` divider comments. No linter or formatter config is committed; match
the surrounding file. WPF projects do not get `System.IO` implicitly — add the `using`.

Follow read-validate-write. Every `GameEditor` operation re-reads the record it is about to touch,
refuses unless it still validates, and writes only the bytes the field owns.

Tooltips on the toggles are **instructions, not hints**: what the control does, when to switch it on
and off, what to expect. `MainWindow.xaml` carries an implicit `ToolTip` style that wraps at 460px and
`ToolTipService.ShowDuration` of 60 s on the `Button` and `CheckBox` styles. Separate paragraphs with
`&#10;&#10;`.

**A control inside a `DataGridTemplateColumn.CellTemplate` must bind with
`UpdateSourceTrigger=PropertyChanged`, or its edits go nowhere** — the row's `BindingGroup` withholds
the update until a commit that never comes. `FormatCheck` parses the XAML and fails on any that does
not.

## Testing Guidelines

There is no xUnit/NUnit suite. `FormatCheck` runs `Check(...)`/`Equal(...)` assertions and exits 0 or 1.
Keep it green. Its fixture is `SyntheticWorld` — a small consistent game that can be laid out as a save
file (`ToSave`) **or** planted in a fake process (`FakeGame`) — which is what lets it assert that the
same edits through either backing leave byte-identical regions. Layout constants are asserted against
the absolute addresses the reverse engineering established (written as `VA - ImageBase`), and against
each other by adjacency.

The installed-game group is **skipped with a note** when no copy is found, never failed. It checks the
executable's fingerprint, reports whether the 64-bit edit-box fix is present, compares the installed
`RULES.TXT` with `DefaultRules` record for record, and parses every save in the folder.

What cannot be headless — the GUI and the live writes — was confirmed by hand against a running game;
`docs/ReverseEngineering.md` §8 is the log. To drive the GUI without a UAC prompt, launch the built exe
with `__COMPAT_LAYER=RunAsInvoker` and use UI Automation.

## Commit & Pull Request Guidelines

Imperative, sentence-case subjects; join related changes with a semicolon. Say which game state a
change reads or writes and how it was confirmed against the live game.

## Domain Notes

**A save file is the game's memory, byte for byte, and the whole design rests on that.** It was
measured: a save the running game wrote matched process memory in every byte of the header, the name
records, the civilization records, all seven map views, the terrain, the units and the cities. So there
is one offset table and one editor. Do not add a parallel "save format" — if a field moves, it moves in
both.

**Only save format version 44 is accepted, and that excludes everything on the disc.** `TUTORIAL.SAV`
and all 41 shipped scenarios are version 39 or 40 with smaller records. `SaveFile.Parse` refuses them
with a message that says to load the file in the game and save it again. Do not "support" them by
adjusting offsets on a guess.

**Addresses were recovered by correlation, not by reading someone's list — and one was still wrong.**
The government-name table was first recorded as `0x5D05C8`: a search printed the eight bytes before the
match and the offset was read from the wrong end. Every static check passed. The first live run showed
every civilization as "Communism" in a game under Despotism. It is `0x5D05C0`. The lesson is the
ordinary one: an address is not confirmed until a value read through it has been compared with the
screen.

**The string pool is walked, not indexed, and a run of NULs is one separator.** The game's lookup skips
to a NUL and then skips *every* NUL that follows. `StringPool.Parse` must agree or every name after the
first such run is one out; the fake pool in the harness has a double NUL planted for exactly this.
`StringPool.Read` goes a page at a time with each read ending on a page boundary, because a process
read is all-or-nothing and a larger read that ran off the end of the pool's allocation loses
everything. The harness caught that; do not "optimise" it back into one big read.

**Granting an advance is the game's own five writes, minus one.** The game's Technology Advance cheat,
diffed, sets the civ's bit (`+0x58`), its per-advance slot (`+0x74`, `0xFF` → 0), its count (`+0x10`),
and the civ's bit in the header's who-knows byte (`+0x9A`), and resets banked research. `GrantTech`
does the first four and leaves the research alone; it clears the research goal only when the advance
granted *was* the goal. Do not also write the header's "first discovered by" table at `+0x36` — the
game's own grant did not.

**Wonders are not city buildings.** A city's building bits (`+0x34`) stop at 38. Each wonder stands in
one city and the header's table at `+0xFE` holds its slot (−1 unbuilt). `SetCityImprovement` refuses
ids from 39 up; `SetWonderCity` is a single write and so *moves* a wonder.

**Two unit fields read backwards.** `+0x08` is movement *spent* and `+0x0A` is hit points *lost*. "Full
heal" and "restore movement" both write zero. The grid shows both the raw fields and the derived
"Health" and "Moves left", because the raw ones are what a hex editor shows and the derived ones are
what the game draws.

**The header's unit count is a count of slots.** A dead unit keeps its slot with serial number 0 and an
off-map position. Always filter with `IsLiveUnit`; never loop "the first N units".

**The treasury is capped at 30,000 by the game, at the end of the turn.** 99,999 written came back
29,999. Amounts above the cap are refused, not clamped, so the UI never shows a number that will not
last.

**Reveal and explore are different things and the UI must keep them apart.** The reveal switch (header
`+0x1F`) is the game's own display flag — it is the one byte Cheat ▸ Reveal Map ▸ Entire Map sets.
`ExploreMap` is permanent: a visibility bit per square plus the civ's own view. After `ExploreMap` with
the switch off the game draws the whole world's terrain but **not** rival cities or units. Setting the
city bytes the published notes call "known to" and "apparent size" did not change that (tried live,
reverted). Do not claim otherwise, and do not re-guess those bytes.

**The game repaints only when made to.** Any map-level write needs the player to press C or scroll.
Every status message and tooltip that touches the map says so; keep saying so.

**The trainer does not create or move units.** One step by one unit changes its position, direction,
movement and an attribute bit; the stack links of *both* units on the square it left; the unit flag
and owner nibble of the square it entered; and its civ's view of that square
(`docs/ReverseEngineering.md` §5.4). That is reproducible, and it is not one field — which is the line
this trainer stops at. The game's own Cheat ▸ Create Unit exists.

**The trainer is data-only.** It never writes to the game's code. The 64-bit edit-box fix is a fix to
the *game*, applied when installing it, documented in the README; the harness reports whether an
installed copy has it and does nothing about it. Do not add a patcher without asking.

**The movement hold has a caveat that is the game's, not the trainer's.** Spent movement is handed back
within a poll, but the game moves on when a unit runs out and can end the turn when none is left. The
tooltip tells the player to set *Always wait at end of turn* first. A unit moving twice in one turn
*under the hold* was not actually observed (the turn ended first); the equivalent one-off write was.
Do not strengthen the wording without watching it.

**Writes are refused while more than one human is playing.** `HumanCount(header) > 1` on a live game
means hot-seat or network play. A save file is the user's own and stays editable.

**Chain B is proved on this build only.** Forced to run alone against the real game it found all
fourteen addresses chain A uses. Its premise — that the tables from the unit types to the unit array
keep their distances in another build — is supported by the addresses published for the 5.4.0f patch
but was never run against that executable. The status line says "unrecognised build … check a value
against the game" for a reason.

**Plumbing is switched off in the stock rules and Future Technology is counted, not flagged.** Advance
63 has "no" for its prerequisites, so there are 89 researchable advances, not 90. "Grant every advance"
skips Future Technology.

**The process picker must prefer an exact name match and exclude the trainer.** `Civ2MgeTrainer` and
`Civ2Map` both contain "civ2". `ProcessPicker` ranks Exact above Hint, drops the trainer's own process,
and never auto-selects a hint alone.

Provenance: the record layouts were first worked out by the Civilization II modding community (the
hex-editing notes on the save format; FoxAhead's *Civ2 UI Additions* for the 5.4.0f executable). They
supplied hypotheses. Every offset was re-established here against this build and no code was copied.
