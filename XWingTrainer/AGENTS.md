# Repository & Architecture Guidelines — XWingTrainer

Target: **Star Wars: X-Wing (Collector's CD-ROM Edition, 1994)** (LucasArts / Totally Games — DOS release running under DOSBox / DOSBox-X).

## Binary & Segment Architecture

- **Executable & Overlay Layout (`BWING.EXE`, `BFRONT.OVL`, `BFLIGHT.OVL`)**:
  - The GOG Collector's CD-ROM launch script (`dosbox_xwingcd_single.conf`) invokes `BWING.EXE` (291,871 bytes), an unpacked 16-bit Microsoft C 7.0 (`1992, Microsoft Corp`) MZ executable using the Microsoft Overlay Virtual Environment (MOVE) with `BFRONT.OVL` (594,916 bytes, front-end concourse / registration / briefing / medal ceremonies) and `BFLIGHT.OVL` (258,366 bytes, 3D spaceflight engine and post-mission debriefing).
  - `BWING.EXE` has an MZ header size of `0x1600` bytes (352 paragraphs) and sets `DGROUP` to image paragraph `0x3F1C`, placing `DGROUP:0000` at file offset **`0x407C0`** (`(0x3F1C + 0x0160) * 16`). Initialized `DGROUP` spans `0x0000..0x6C5E`, followed by BSS (`0x6C60..0xE66E`) and stack (`..0xF270`). Every static variable and table in `BWING.EXE` sits at a constant `DGROUP` offset (`dgroupOffset = fileOffset - 0x407C0`).
- **Anchor-first location (`GameLocator`)**:
  - Primary anchor at `DGROUP:0x038B` (file `0x40B4B`): `"Empire Assault\0Destroy Star Destroyer\0Send Plans\0Recover Plans\0Complete Death Star\0Death Star Fire\0Destroy Death Star\0"`
  - Corroborating validators (`MinCorroboratingValidators = 3` of 4):
    1. `DGROUP:0x0008` (file `0x407C8`): `"MS Run-Time Library - Copyright (c) 1992, Microsoft Corp"`
    2. `DGROUP:0x10C6` (file `0x41886`): `6 bytes` Tour of Duty operation count table (`[12, 12, 14, 20, 20, 0]`)
    3. `DGROUP:0x10F2` (file `0x418B2`): `5 × uint32` LE Rank promotion score threshold table (`[20000, 50000, 100000, 250000, 500000]`)
    4. `DGROUP:0x1106` (file `0x418C6`): `6 × uint16` LE Kalidor Crescent single-mission score threshold table (`[10000, 12000, 14000, 16000, 18000, 20000]`)
  - Structural Sanity Check: Requires `[DGROUP:0x0597] <= 1`, `[DGROUP:0x0598] <= 1`, `[DGROUP:0x0599] <= 1`, and relocated segment words at `DGROUP:0x686E` (`segPilot`) and `DGROUP:0x6A2C` (`segReg`) satisfying `segPilot - segReg == 0x00B5` (`0x3D60 - 0x3CAB` in the unrelocated image).
  - Every live write path re-verifies `GameLocator.AnchorStillMatches` immediately before writing so exiting `BWING.EXE` back to DOS cannot corrupt guest memory.

## Critical Data Layout Details & Traps

1. **Two In-Memory 1,706-byte (`0x06AA`) Pilot Buffers (`DGROUP - 0x1BBE` and `DGROUP - 0x26AA`)**:
   - `BWING.EXE` allocates two separate far data segments immediately before `DGROUP` (`0x3F1C`):
     - **Active Pilot Buffer (`[DGROUP:0x686E]:0x0002`, unrelocated `0x3D60:0002`)** sits at linear **`DGROUP - 0x1BBE`**.
     - **Registration / Concourse Working Pilot Buffer (`[DGROUP:0x6A2C]:0x0066`, unrelocated `0x3CAB:0066`)** sits at linear **`DGROUP - 0x26AA`**.
   - When writing live pilot changes, always write to **both** buffers (`DGROUP - 0x1BBE` and `DGROUP - 0x26AA`) so the Concourse / Pilot Registration / Medical Bay screens and the active duty state never diverge or overwrite each other on save.
2. **Cheat Disqualification Flag (`DGROUP:0x0C94`, `uint16` LE)**:
   - Enabling Invulnerability (`DGROUP:0x0598 = 1`), Unlimited Weapons (`DGROUP:0x0597 = 1`), or No Collisions (`DGROUP:0x0599 = 0`) causes the flight/debriefing code in `BFLIGHT.OVL` (`0x000238`, `0x00083C`, `0x0033AF`, `0x003EE1`) and the pilot-save gate in `BFRONT.OVL` (`0x05CA31`) to check and set `DGROUP:0x0C94`. If `DGROUP:0x0C94 != 0`, mission points are zeroed, Tour operations do not advance, and pilot progress is not saved.
   - Pinning **`DGROUP:0x0C94 = 0`** (`BypassCheatDisqualification`) allows using all in-flight cheats while retaining full mission credit, promotions, medals, and pilot persistence.
3. **Starfighter Collision Polarity (`DGROUP:0x0599`) is Inverted Relative to the Other Two Cheat Flags**:
   - `DGROUP:0x0597` (Unlimited Weapons) is `0` = Off, `1` = On.
   - `DGROUP:0x0598` (Invulnerability) is `0` = Off, `1` = On.
   - `DGROUP:0x0599` (Starfighter Collision) is initialized to **`1`** (`file 0x40D59 = 0x01`, Normal Collision Enabled) and **`0`** disables collisions.
4. **In-Flight Player Craft Struct (`[DGROUP:0xBFAE]` / `[DGROUP:0xBFB0]`)**:
   - `DGROUP:0xBFAE` (`uint16` LE) holds the near `DGROUP` pointer to the player's active starfighter state struct, and `DGROUP:0xBFB0` (`int16` LE) holds the player's object index (`0..39`).
   - Always corroborate `[DGROUP:0xBFAE]` against the space object table entry at `DGROUP:0x9888 + playerIdx * 0x54 + 0x4E` (`XWingFormat.TryResolvePlayerCraftOffset`) before writing hull damage (`+0x0094`, `0` = undamaged), subsystem damage masks (`+0x009A..0x009B`, `0` = operational), front/rear shields (`+0x00B6` / `+0x00B8`), primary/secondary laser charge (`+0x0112` / `+0x0116`), or warhead counts (`+0x0113` / `+0x0117`) so front-end concourse screens are never mistaken for an active flight session.
5. **`.PLT` Pilot File Format (`1,706` bytes = `0x06AA`, no checksum)**:
   - `+0x0002` (`byte`): Status (`0` = Alive, `1` = Captured, `2` = Killed; written at `BFLIGHT.OVL` `0x03ACA`).
   - `+0x0003` (`byte`): Rank (`0` = Cadet .. `5` = General).
   - `+0x0004` (`uint32` LE): Total Tour of Duty Score.
   - `+0x0008` (`uint16` LE): Rookie Number.
   - `+0x000A..0x000E` (`5 bytes`): Tour 1–5 Completion Ribbons (`0` or `1`).
   - `+0x0011` (`byte`): Kalidor Crescent Medal (`0` = None .. `6` = Talons of Hoth).
   - `+0x0026..0x0035` (`4 × uint32` LE) & `+0x0086..0x0089` (`4 bytes`): Pilot Proving Ground high scores and highest completed levels (`0..8`) for X-Wing, Y-Wing, A-Wing, and B-Wing.
   - `+0x00A0..0x021F` (`4 × 16 × uint32` LE, stride `0x40`) & `+0x0220..0x027F` (`4 × 16 bytes`, stride `0x10`): Historical Combat high scores and completion flags (`6` missions per craft).
   - `+0x0280..0x0283` (`4 bytes`): Active Tour index (`0..4`), missions flown, current operation index, and operations completed in active tour.
   - `+0x02E0..0x02E4` (`5 bytes`), `+0x02E8..0x02EC` (`5 bytes`), `+0x02F0..0x02F4` (`5 bytes`), & `+0x02F8..0x0617` (`5 × 25 × uint32` LE): Tour 1–5 status (`0..3`), last operation index, operations completed (`[12, 12, 14, 20, 20]`), and per-operation high scores.
   - `+0x0630..0x06A9`: Combat statistics (`+0x0630` Total Kills, `+0x0632` Total Captures, `+0x0634` Bonus Objectives, `+0x0636..0x0665` 24 × `uint16` Kills by Type, `+0x0666..0x0695` 24 × `uint16` Captures by Type, `+0x0696` `uint32` Lasers Fired, `+0x069A` `uint32` Laser Hits, `+0x069E` `uint32` Laser Craft Hits, `+0x06A2` `uint16` Warheads Fired, `+0x06A4` `uint16` Warhead Hits, `+0x06A6` `uint16` Warhead Craft Hits, `+0x06A8` `uint16` Craft Lost).

## Build & Verification

```powershell
dotnet build XWingTrainer.sln -c Release
dotnet run --project test/FormatCheck/FormatCheck.csproj -c Release
```
(`FormatCheck` runs 273 checks with the installed game folder present, or 212 without.)
