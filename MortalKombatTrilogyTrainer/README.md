# Mortal Kombat Trilogy Trainer

Live-memory trainer and reference companion for **Mortal Kombat Trilogy** (Midway Games / Point of View / Avalanche Software, 1996–1997; GOG Windows release).

**Playing the game?** The player's guide (walkthrough, reference tables, tips and any built-in cheats) is [docs/MortalKombatTrilogy.md](../docs/MortalKombatTrilogy.md).

## Quick Start

```powershell
# Build Release and launch the WPF trainer (prompts for UAC so Read/WriteProcessMemory can open MKTRILW.EXE)
.\Run.ps1

# Run the headless verification harness (266 checks with MKTRILW.EXE present, 230 without)
.\Run.ps1 -Test

# Build only
.\Run.ps1 -NoRun
```

1. Launch **Mortal Kombat Trilogy** (`MKTRILW.EXE`) from GOG Galaxy or directly from the installation folder.
2. Click **Attach & Locate** in the trainer. `GameLocator` probes the non-ASLR `DGROUP` data section at `0x00530000` (with a full process-memory anchor sweep fallback for `DGROUP:0x4D17D` `"DIFFICULTY:\0BLOOD:\0TIMER:\0AGGRESSOR:\0"`), verifies 3 corroborating `DGROUP` literals, and validates the 2,044-byte gameplay & konfigure state window (`DGROUP:0x23F64..0x24760`).
3. Edit Player 1 & Player 2 Health (`0..166`), Run/Turbo Stamina (`0..48`), Aggressor Meter (`0..204`), Fighter Selection (`0..36`, including Motaro, Shao Kahn, Kintaro, Goro, Chameleon, and Classic MK1/MK2 characters), Round Wins (`0..2`), Win Streak, Round Clock (`0..99s`), Kombat Zone (`0..29`), Credits, and all 8 Game Konfigure + 6 Secret Konfigure Cheat options live, or toggle **Infinite Health**, **Infinite Turbo**, **Max Aggressor**, **One-Hit KO P2**, and **Freeze Clock**.

## Features

- **Player 1 & Player 2 Fighter State (`DGROUP:0x24230..0x2475C`, stride `0x0178`)**
  - **Health** (`DGROUP:0x2424E` P1 / `0x243C6` P2, `int16` LE, `0..166` = `0x00..0xA6`)
  - **Run / Turbo Stamina** (`DGROUP:0x24250` P1 / `0x243C8` P2, `int16` LE, `0..48` = `0x00..0x30`)
  - **Aggressor Meter** (`DGROUP:0x2475A` P1 / `0x2475C` P2, `int16` LE, `0..204` = `0x00..0xCC`, triggers active Aggressor mode at `204`)
  - **Character ID** (`DGROUP:0x24248` P1 / `0x243C0` P2, `int16` LE, `0..36` across all 37 roster slots including bosses **Motaro (`24`)**, **Shao Kahn (`25`)**, **Kintaro (`30`)**, **Goro (`32`)**, secret fighter **Chameleon (`27`)**, and MK1/MK2 Classics `33..36`)
  - **Round Wins** (`DGROUP:0x24230` P1 / `0x24232` P2, `0..2`) and **Win Streak** (`DGROUP:0x24254` P1 / `0x243CC` P2)
- **Match Clock, Kombat Zone & Arcade Credits**
  - **Round Timer** (`DGROUP:0x23F64` tens digit + `0x23F66` ones digit, `0..99` seconds)
  - **Current Kombat Zone / Stage** (`DGROUP:0x24550`, `0..29` across all 30 arenas)
  - **Credits (`DGROUP:0x24754`)** and **Free Play (`DGROUP:0x24758`)**
- **Game Konfigure (`0x0057D03C`) & Secret Konfigure Cheats (`0x0057D321`)**
  - **Difficulty** (`DGROUP:0x24554` config + `0x24552` active mirror, `0` = Very Easy .. `4` = Very Hard)
  - **Blood Enabled** (`DGROUP:0x2453E`, inverted `f_no_blood`), **Match Timer** (`0x2473A`), **Aggressor Mode** (`0x2473C`), **P1/P2 Combos** (`0x2473E`/`0x24740`: Off / On / Auto), **Versus Screen** (`0x2474E`), **Buy-In Screen** (`0x24750`)
  - **1-Button Fatalities** (`DGROUP:0x24718` — press High Punch, Low Punch, High Kick, Low Kick, or Run on *Finish Him/Her!* to trigger Fatality 1, Fatality 2, Brutality, Animality, Babality, or Friendship immediately)
  - **Instant Aggressor** (`DGROUP:0x24746`), **Normal Boss Damage** (`0x24744` — removes boss projectile immunity), **Low Damage** (`0x24748`), **Health Recovery** (`0x2474A`), and **Stage / Level Select** (`0x2474C`)
- **Quick Actions & 150 ms Freeze Loop**
  - **Max P1 (Heal + Turbo + Aggressor + 99s + Cheats)**, **Full Heal P1**, **Weaken P2 (1 HP — One-Hit KO)**, **Enable All 6 Secret Cheats + Free Play**, **Reset Clock (99s)**, plus individual freeze toggles for P1/P2 Health, Turbo, Aggressor, P2 One-Hit KO, and Match Timer.
- **Reference Tabs**
  - **37 Fighters & Move List**: Searchable catalogue of all 37 characters (`ID 0..36`) with special moves, Fatalities, Stage Fatalities, Babalities, Friendships, Animalities, and Brutalities.
  - **30 Kombat Zones, Lost Treasures & Kombat Kodes**: All 30 arenas (`ID 0..29`), all 12 of Shao Kahn's Lost Treasures, and 41 Versus Screen 6-digit Kombat Kodes.

## Documentation

- `docs/ReverseEngineering.md` — PE section map, Game Konfigure & Secret Konfigure descriptor table disassembly, P1/P2 376-byte fighter struct teardown, true vs. HUD animated meters, and the 37-fighter / 30-stage pointer tables.
- `docs/StrategyGuide.md` — Combat mechanics, boss strategies (Goro, Kintaro, Motaro, Shao Kahn), secret characters (Chameleon & Classic fighters), 1-Button Fatality shortcuts, Kombat Kodes, and Shao Kahn's Lost Treasures.
