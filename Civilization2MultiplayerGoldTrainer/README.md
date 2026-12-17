# Civilization II Multiplayer Gold Edition — Live Trainer and Save Editor

A Windows-only C#/WPF trainer for **Sid Meier's Civilization II Multiplayer Gold Edition** (MicroProse,
1998 — the CD build, `5.2.5f Multiplayer 16-November-98`). It attaches straight to `civ2.exe` — no
emulator — and **finds everything by itself**: one click resolves the civilizations, cities, units and
map with no value searching.

The same window also opens a **saved game** (`.SAV`) or scenario (`.SCN`) and edits it offline. A
Civilization II save is the game's memory written to disk byte for byte, so there is one editor here
with two things it can be pointed at, not two tools.

It edits the treasury, tax and science rates, government, research goal and research points of any
civilization; grants and removes advances; resizes and renames cities, fills their food and shield
boxes, changes what they are building, and adds or removes buildings and Wonders of the World; heals,
refreshes, promotes and retypes units; reveals the map; and can hold a treasury, your units' movement,
their health and your cities' production against the turn.

Single-player cheat tool for your own game. It never writes to the game's code, only to its data, and
detaching leaves nothing patched or held.

Reverse-engineering notes and a strategy guide live in [`docs/`](docs/):
[ReverseEngineering.md](docs/ReverseEngineering.md) · [StrategyGuide.md](docs/StrategyGuide.md). The
player's clue book is [`../docs/Civilization2MultiplayerGold.md`](../docs/Civilization2MultiplayerGold.md).

---

## Getting the game to run on 64-bit Windows

The CD version does not run as shipped on a 64-bit Windows, for three separate reasons. None of them
involves the trainer, but you cannot train a game that will not start.

1. **The installer is 16-bit.** `SETUP.EXE` is an InstallShield 5 launcher that 64-bit Windows cannot
   run as-is. The game needs no registry entries, so installing is a file copy: unpack `data1.cab`
   (an InstallShield 5 cabinet — the header and 959 file records are in the `.cab` itself) into a
   folder you can write to, **not** under `Program Files`, because the game writes its saves and
   `CIV2.DAT` beside its executable.
2. **It will not start without its disc.** At start-up `civ2.exe` walks every drive letter, and for
   each one Windows reports as a CD-ROM it looks for `civ2\civ2.exe`; with none found it shows
   *"We were unable to find the Civilization II Multiplayer Gold CD-ROM"* and exits. Mount the disc
   image. If you have a BIN/CUE, the first track is `MODE1/2352`: keep the 2,048 data bytes at offset
   16 of each 2,352-byte sector and you have an ISO Windows mounts natively. (The eleven audio tracks
   are the music; an ISO does not carry them.)
3. **It crashes the moment a text box opens** — naming yourself, naming a city. The game superclasses
   the Windows `EDIT` control and stores its own object pointer in the window's extra bytes at
   *(the EDIT class's extra size) + 4*, but its window procedure reads that pointer back from a
   **hard-coded offset 10**, which assumes the extra size is 6. That was true on 32-bit Windows; on a
   64-bit Windows it is 8, so the pointer is stored at 12, read from 10, and the game dereferences
   garbage (access violation at `civ2.exe+0x818F`). The fix is one byte: at file offset **`0x17193B`**
   of `civ2.exe`, change `0A` to `0C` (`push 0Ah` → `push 0Ch` at `0x0057253A`). The map editor has the
   same code: `Civ2Map.exe`, file offset `0x1C958B`. Keep a copy of the originals.

The harness checks an installed copy for all of this and prints whether the fix is present. Details,
with the disassembly, are in [docs/ReverseEngineering.md](docs/ReverseEngineering.md) §2.

---

## Quick start

1. Start **Civilization II** and begin or load a game.
2. Run `.\Run.ps1` from this folder. A UAC prompt appears — the trainer needs administrator rights to
   `Read/WriteProcessMemory`.
3. The `civ2` process is preselected and marked *← the game* in the list, and the trainer attaches to
   it by itself. (It only ever auto-selects an exact name match — not `Civ2Map`, and never itself.)
4. The status bar should read
   *"Located via static offsets. Playing the Romans; rules read from the running game's own rule tables.
   Build: 5.2.5f Multiplayer 16-November-98 (the Multiplayer Gold Edition CD)."*

If you attach while the game is still at its main menu the trainer says *"Found the game's rule tables,
but no game is in progress"* and waits; start or load a game and it picks it up within a couple of
seconds. It notices a different game or scenario being loaded the same way.

To edit a save instead: **Open save file…**, or pass the file on the command line
(`Civ2MgeTrainer.exe "C:\…\MYGAME.SAV"`, or drag it onto the executable).

---

## What it edits

| Tab | What | Notes |
| --- | --- | --- |
| **Civilizations** | Treasury, **Freeze $**, tax and science rates, government, research goal, research points | One row per living civilization. The game keeps a treasury between 0 and 30,000 and cuts anything larger back at the end of the turn, so larger amounts are refused. Government is written directly — no revolution, no Anarchy. |
|  | Advances | A tick box per advance for the selected civilization. Granting one writes exactly what the game's own *Technology Advance* cheat writes. **Grant every advance** leaves out Future Technology, which the game counts rather than flags. |
| **Cities** | Name, size, food box, shield box, what it is building | Production is every unit type, building and wonder in the rules, whether or not the civilization could normally choose it. |
|  | Buildings and wonders | Tick boxes for the selected city. A wonder stands in exactly one city, so ticking it *moves* it — even out of a rival's city; unticking returns it to unbuilt. |
|  | **Fill shield boxes**, **Fill food boxes**, **Keep my cities' production complete** | Shields are filled to the cost of what the city is building. Food is a separate button on purpose: growth outruns happiness. |
| **Units** | Type, damage, movement spent, veteran | Damage is hit points **lost** and movement is points **spent**, so zero is a fresh unit; the grid also shows health and moves left the way the game's own panel does. |
|  | **Heal all**, **Restore movement**, **Make all veterans**, **Hold my units' movement**, **Hold my units' health** | Yours only. The health hold repairs a unit between battles; it cannot save one that loses a battle. |
| **World** | Reveal the whole map; mark the whole map explored; the cheat marker | See below. |
| **Reference** | The rules in force: unit types, buildings and wonders, advances | Read out of the running game, so a scenario's own units and names are shown — or from the `RULES.TXT` beside a save file. |

**My civ only** (on by default) limits the city and unit grids to your own; untick it to see and edit
everybody's.

### Reveal versus explore

The **reveal** switch is the game's own: it is the single byte *Cheat ▸ Reveal Map ▸ Entire Map* sets.
It changes what is drawn — every square, city and unit — and nothing else; switch it off and the fog is
back. **Mark the whole map explored** is permanent: it sets your civilization's visibility bit on every
square and copies the real terrain into your own map. That makes the whole world's terrain known, but
rival cities and units still appear only once one of your own units has seen them.

Either way the game repaints the map only when something makes it. Press **C** in the game (centre on
the active unit) or scroll, and the change appears.

### The game's cheat marker

Civilization II has a Cheat menu of its own (**Ctrl+K**). Enabling it warns *"this will be recorded in
your game score"* and sets a marker that stays set when cheat mode is switched off again. Nothing this
trainer does sets that marker. The World tab shows it and can clear it.

### Holding movement

**Hold my units' movement** hands a unit its move back within half a second of spending it. The game
moves on to the next unit when one runs out of movement, and can end your turn by itself once no unit
is left to move — so switch on **Always wait at end of turn** in the game's Game Options (Ctrl+O) first,
and come back to a unit with **W**.

---

## Save files

A save is opened whole, edited in memory, and written only when you click **Write save file**. The first
write copies the original to `<name>.bak`; later writes leave that backup alone, so it always holds the
file as the game last wrote it. Closing a file with unwritten edits asks first.

Only **format version 44** — what Multiplayer Gold Edition itself writes — is accepted. Older and newer
editions use different record sizes, so their files are refused with a message saying so. That includes
everything on the disc: `TUTORIAL.SAV` and all 41 scenario files are version 39 or 40, carried over
from the earlier editions. The game reads those itself and what it saves is version 44, so to edit one,
load it in the game and save it again.

Holds and freezes are switched off for a file: they need a game that is running.

---

## How it finds the game

`civ2.exe` is a native 32-bit program that never opted in to address randomisation, and it keeps its
whole world in fixed arrays in its own data section. So the trainer adds the offsets recovered for this
build to wherever Windows loaded the program, and then **proves** the result before using it: the
improvement table must be 67 records and the unit type table 62, each with name indices that run
consecutively — a fingerprint of the game's rule loader that nothing else in the data carries.

For any other build of the game it looks for that same pair of tables by shape instead, derives the
rest of the block from them, finds the map by the shape of its pointer table, and puts the result
through the same validation. Against the real game that second route, forced to run on its own, found
every address the first one uses, in under two milliseconds. It has **not** been tried against a
different build of the game — none was available — so treat a "structural scan" locate with suspicion
until a value or two has been checked against the screen.

The offsets themselves were recovered by saving a game and comparing the file with process memory:
every section of the save matched a block of memory in every byte.

---

## Project structure

```
Civilization2MultiplayerGoldTrainer.sln
Run.ps1
src/Civilization2MultiplayerGoldTrainer/
  Game/        GameFacts, Civ2Layout (every offset), PeImage, GameLocator, GameImage (live and file
               backings), SaveFile, GameEditor (every edit), RuleSet + DefaultRules, GameNotes
  Memory/      IMemorySource — the seam the harness fakes a process through
  ViewModels/  MainViewModel, the row view-models, ProcessPicker
  MainWindow.xaml
test/FormatCheck/   headless verification harness
docs/               reverse-engineering notes and a strategy guide
```

It references the shared `GameTrainers.Common` library for process access and the MVVM base types.

## Build, test, and run

```powershell
.\Run.ps1                 # build Release and launch (UAC prompt)
.\Run.ps1 -Test -NoRun    # build and run the verification harness only
dotnet run --project test\FormatCheck                # the harness directly
dotnet run --project test\FormatCheck -- --live      # plus a read-only attach to a running game
```

The harness runs **654 checks** with no game present. It runs more when it finds an installed copy
(set `CIV2MGE_DIR`, or install to a default location): the executable's fingerprint and patch state,
the installed `RULES.TXT` against the built-in table, and every save in the folder — seven checks per
Multiplayer Gold Edition save. `--live` adds nine against a running game without writing to it.

## Credits

The record layouts of Civilization II have been picked apart by its modding community for a quarter of
a century — the scenario-design forums' hex-editing notes on the save format, and FoxAhead's
*Civ2 UI Additions* for the patched 5.4.0f executable. Those gave this work its starting hypotheses.
Nothing was taken on trust and no code was copied: every offset here was re-established against this
build by correlating a save with memory, and every field the trainer writes was confirmed on the game's
own screens or by diffing one of the game's own actions. The 64-bit edit-box fault is also long known
to that community; the analysis and the one-byte fix described here were worked out from this
executable's own code.
