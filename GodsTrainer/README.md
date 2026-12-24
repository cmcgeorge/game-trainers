# Gods Trainer

Live-memory trainer and reference companion for **Gods** (The Bitmap Brothers / Renegade Software, 1991, DOS conversion by SteveSnake / Mindscape).

**Playing the game?** The player's guide (walkthrough, reference tables, tips and any built-in cheats) is [docs/Gods.md](../docs/Gods.md).

## Quick Start

```powershell
# Build Release and launch the WPF trainer (prompts for UAC so Read/WriteProcessMemory can open DOSBox)
.\Run.ps1

# Run the headless verification harness (295 checks with unpacked assets)
.\Run.ps1 -Test

# Build only
.\Run.ps1 -NoRun
```

1. Launch **Gods** (`GODS.EXE`, which chains `GAME.EXE`) in **DOSBox** or **DOSBox-X** and enter the main menu or start a quest.
2. Click **Attach & Locate** in the trainer. `GameLocator` sweeps guest RAM for the main menu string table at `DGROUP:0xEB63` (`"BEGIN QUEST\0ENTER PASSWORD\0EXIT TO DOS\0TOP TEN GODS\0"`), requires at least 2 of 3 corroborating `DGROUP` literals, and validates the 932-byte player state window (`DGROUP:0x000A..0x03AA`).
3. Edit Health, Lives, Shield Timer, Giant Jump Timer, Jump Strength (`50%..500%`), Gold, 8-digit BCD Score, Level/World, Coordinates, 4 Inventory Slots, and 3 Equipped Weapon Slots live, or toggle **Freeze Health**, **Freeze Lives**, **Freeze Shield**, **Freeze Super Jump**, and **Freeze Gold**.

## Features

- **Vitals, Super Jump, Gold & BCD Score**
  - **Health** (`DGROUP:0x0174`, `int16` LE, `0..24` = 3 hearts × 8 units)
  - **Lives** (`DGROUP:0x0206`, `int16` LE, `0..99`)
  - **Shield Timer** (`DGROUP:0x014A`, `int16` LE, `-1` = off, `>0` = invulnerability ticks) and **Flash Invulnerability** (`DGROUP:0x0154`, `uint16` LE)
  - **Unlimited Super Jump & Adjustable Jump Strength** (`DGROUP:0x0156` Giant Jump 2× ascent timer, `DGROUP:0x0158` fall-damage counter zeroed to prevent fall damage, and `DGROUP:0xD908..0xD935` 23-word jump velocity curve scaled across `50%..500%` presets or custom percentages)
  - **Gold / Treasure** (`DGROUP:0x0176..0x0179`, `uint32` LE, clamped to `500,000` = `0x0007A120`, spent in the Shop)
  - **8-Digit Packed BCD Score** (`DGROUP:0x03A7..0x03AA`, `0..99,999,999`, incremented via `daa` at `0000:0CAB..0CDF`) plus Extra-Life (`0x0168`) and Bonus-Gem (`0x016C`) BCD thresholds
- **Inventory & Weapons**
  - **4 Carried Inventory Slots** (`DGROUP:0x0160..0x0166`, `int16` LE, `-1` = empty, `0..130` = object ID into `OBJECTS.001`)
  - **3 Equipped Weapon Slots** (`DGROUP:0xDCF6`, `0xDD88`, `0xDE1A`, `int16` LE at `+0x00` of each 146-byte weapon slot struct, `-1` = empty, `0..10` = weapon index into `WEAPONS.001`)
- **Stage & Coordinates**
  - **Level Number** (`DGROUP:0x0042`, `1..4`) and **World Sub-Index** (`DGROUP:0x034F`, `0..2`)
  - **Player X/Y** (`DGROUP:0x015C`/`0x015E`), **Checkpoint X/Y** (`0x013C`/`0x013E`), **Respawn X/Y** (`0x0150`/`0x0152`), and **Camera X/Y** (`0x000A`/`0x000C`)
- **Quick Actions & Freezes**
  - **Full Heal (24 HP)**, **99 Lives**, **Invulnerability Shield**, **Super Jump**, **Apply / Reset Jump Strength (`50%..500%`)**, **Max Gold (500,000)**, **Best Loadout (Lightning + Hunter + Magic Axe)**, **Give Key Set**, **+100,000 Score**, and **Max Everything**
  - **200 ms Poll & Freeze Loop** with dirty-suppression so active text boxes are never overwritten mid-keystroke, plus pre-write `AnchorStillMatches` verification.
- **Reference Tab**
  - Complete tables of all 11 weapons from `WEAPONS.001`, 40+ puzzle/shop/treasure objects from `OBJECTS.001`, the 4 levels and guardians, and controls.

## Documentation

- `docs/ReverseEngineering.md` — EXEPACK unpacking of `GAME.EXE`, the custom LZ77 block decompressor (`0000:26B3`), Atari ST big-endian `WEAPONS.001` / `OBJECTS.001` tables, `DGROUP` layout, packed BCD score arithmetic, and the dynamic DOS password file (`\PCGODS.DAT`).
- `docs/StrategyGuide.md` — Gameplay mechanics, Shop economy, weapon combinations, and level walkthroughs.
