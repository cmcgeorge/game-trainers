# Star Wars: X-Wing (CD-ROM, 1994) Trainer

Live-memory trainer, `.PLT` pilot file editor, and reference companion for **Star Wars: X-Wing (Collector's CD-ROM Edition, 1994)** (LucasArts / Totally Games — `BWING.EXE` + `BFRONT.OVL` + `BFLIGHT.OVL` running under DOSBox / DOSBox-X).

**Playing the game?** The player's guide (walkthrough, reference tables, tips and any built-in cheats) is [docs/XWing.md](../docs/XWing.md).

## Quick Start

```powershell
# Build Release and launch the WPF trainer (prompts for UAC so Read/WriteProcessMemory can open DOSBox)
.\Run.ps1

# Run the headless verification harness (273 checks with installed game assets)
.\Run.ps1 -Test -NoRun

# Build only
.\Run.ps1 -NoRun
```

1. Launch **Star Wars: X-Wing (Collector's CD-ROM)** (`BWING.EXE`) in **DOSBox** or **DOSBox-X** (or open any `.PLT` pilot file offline).
2. Click **Attach & Locate** in the trainer. `GameLocator` sweeps DOSBox guest RAM for `BWING.EXE`'s mission objective string block at `DGROUP:0x038B` (`"Empire Assault\0Destroy Star Destroyer\0Send Plans\0Recover Plans\0Complete Death Star\0Death Star Fire\0Destroy Death Star\0"`), verifies at least 3 of 4 corroborating `DGROUP` tables (`0x0008` Microsoft C 7.0 runtime banner, `0x10C6` tour length table, `0x10F2` rank score threshold table, `0x1106` Kalidor Crescent threshold table), and resolves both 1,706-byte in-memory pilot buffers (`DGROUP - 0x1BBE` and `DGROUP - 0x26AA`).
3. Toggle in-flight cheats, pin the **Bypass Cheat Disqualification** flag (`DGROUP:0x0C94 = 0`) so missions, promotions, medals, and pilot saves still count, repair or freeze your starfighter's hull/shields/lasers/warheads in flight, or edit your pilot's status, rank, score, medals, Tour of Duty operations, Proving Ground levels, Historical Combat missions, and combat statistics live or offline.

## Features

- **In-Flight Cheats & Disqualification Bypass (`DGROUP:0x0597..0x0599`, `0x0C94`)**
  - **Unlimited Weapons** (`DGROUP:0x0597`, `byte`: `0` = Off, `1` = On)
  - **Invulnerability** (`DGROUP:0x0598`, `byte`: `0` = Off, `1` = On)
  - **Disable Collisions** (`DGROUP:0x0599`, `byte`: `1` = Normal Collision, `0` = No Collision)
  - **Bypass Cheat Disqualification (`DGROUP:0x0C94 = 0`)**: When X-Wing's built-in Invulnerability or Unlimited Weapons options are used, `BFLIGHT.OVL` sets `DGROUP:0x0C94 = 1`, which zeroes post-mission score, blocks Tour of Duty advancement, and prevents pilot saving (`BFRONT.OVL` `0x05CA31`). Pinning `DGROUP:0x0C94 = 0` lets you fly with cheats enabled while keeping full mission credit, promotions, medals, and pilot persistence.
- **In-Flight Starfighter Systems (`[DGROUP:0xBFAE]` / `[DGROUP:0xBFB0]`)**
  - Resolves the active player starfighter struct via `[DGROUP:0xBFAE]` and corroborates it against the space object table entry at `DGROUP:0x9888 + playerIdx * 0x54 + 0x4E`.
  - **Hull Damage Taken** (`+0x0094`, `int32` LE, `0` = undamaged) and **Hull Max Threshold** (`+0x0098`, `int32` LE)
  - **Subsystem Damage Bitmasks** (`+0x009A` / `+0x009B`, `byte`, `0` = all subsystems operational)
  - **Front & Rear Shields** (`+0x00B6` / `+0x00B8`, `int16` LE)
  - **Primary & Secondary Laser Supercharge** (`+0x0112` / `+0x0116`, `byte`, `0x7F` = full green overcharge)
  - **Warhead Launchers 1 & 2** (`+0x0113` / `+0x0117`, `byte`, up to `99` Proton Torpedoes / Concussion Missiles)
  - **200 ms Freeze Loop** for Hull & Subsystems, Shields, Laser Energy, Warheads, and the Cheat Disqualification Bypass, with pre-write `AnchorStillMatches` verification.
- **Live & Offline `.PLT` Pilot Editor (1,706 bytes / `0x06AA`)**
  - Edits either the live in-memory pilot buffers (`DGROUP - 0x1BBE` and `DGROUP - 0x26AA` simultaneously so the Medical Bay / Pilot Registration screen and active duty state stay in sync) or any `.PLT` file on disk (creating a one-shot `.PLT.bak` backup before the first overwrite).
  - **Pilot Status** (`+0x0002`: `0` = Alive / Active Duty, `1` = Captured, `2` = Killed — one-click **Revive Pilot**), **Rank** (`+0x0003`: `0` = Cadet .. `5` = General), **Tour Score** (`+0x0004`, `uint32` LE), **Rookie Number** (`+0x0008`, `uint16` LE), **Tour 1–5 Completion Ribbons** (`+0x000A..0x000E`), and **Kalidor Crescent Medal** (`+0x0011`: `0` = None .. `6` = Talons of Hoth).
  - **Tours of Duty 1–5** (`+0x0280..0x0283`, `+0x02E0..0x0617`): Status, operations completed (`12, 12, 14, 20, 20`), and per-operation high scores across all 78 operations (including Tour 4 *Imperial Pursuit* and Tour 5 *B-Wing*).
  - **Pilot Proving Ground (Maze)** (`+0x0026..0x0035`, `+0x0086..0x0089`) and **Historical Combat** (`+0x00A0..0x027F`): Per-craft levels (`0..8`), completion flags (`6` missions × `4` crafts), and high scores for X-Wing, Y-Wing, A-Wing, and B-Wing.
  - **Combat Record** (`+0x0630..0x06A9`): Total kills, total captures, bonus objectives, 24 per-type kill/capture counters, lasers/warheads fired & hit, and craft lost.
- **Reference Tab**
  - Complete tables of all 4 flyable Rebel starfighters (`CraftBook`), 6 Rebel Alliance ranks and 7 Kalidor Crescent stages with exact `DGROUP` score thresholds (`RankMedalBook`), 24 combat-record ship types, all 78 Tour of Duty operations across Tours 1–5, and all 24 Historical Combat missions (`MissionBook`).
