# Realms of Arkania: Blade of Destiny — Live Trainer & Save Editor

A Windows WPF live-memory trainer and offline save-game / character editor for **Realms of Arkania: Blade of Destiny** (*Das Schwarze Auge: Die Schicksalsklinge*, Attic Entertainment Software / Sir-Tech, 1992–1993, English DOS CD release v3.09) running under **DOSBox / DOSBox-X**.

**Playing the game?** The player's guide (walkthrough, reference tables, tips and any built-in cheats) is [docs/RealmsOfArkaniaBladeOfDestiny.md](../docs/RealmsOfArkaniaBladeOfDestiny.md).

It automatically locates the party roster and world state in DOSBox guest RAM with a single click—no manual Cheat Engine value scanning is required.

---

## Features

- **One-Click Live Auto-Locator (`GameLocator`)**:
  - Sweeps DOSBox memory for `BLADEM.EXE`'s embedded `BLADE.DAT` archive filename table (`"PLAYM_UK\0KDBACK.DAT\0KCBACK.DAT\0"` at `DGROUP:0x525B`), verifies paragraph alignment and 4 independent `DGROUP` literals (`"Borland C++ - Copyright 1991 Borland Intl.\0"` at `0x0004`, `"P A U S E\0"` at `0x42B0`, `"DSA VERSION\0"` at `0x4506`, and `"BLADE.DAT\0"` at `0x49C7`), resolves guest linear address `0` via the emulated BIOS Data Area (`40:0000` / `40:0013`), and follows the 32-bit real-mode far pointer at `DGROUP:0xBC28` directly to the 7-slot hero buffer (`7 × 1,754 = 12,278` bytes: 6 party slots + 1 NPC slot).
  - Includes a structural 7-record scan fallback if `DGROUP` cannot be resolved.
- **Offline Save & Character Editor (`.GAM` and `.CHR`)**:
  - Opens and saves party save files (`*.GAM`, e.g. `START___.GAM`) and single exported character files (`*.CHR`, 1,754 bytes).
  - Creates a one-shot `.bak` backup before the first write and preserves all unedited bytes (including NPC tail data and portraits) verbatim.
- **Complete 1,754-Byte (`0x06DA`) Hero Editor**:
  - **Identity & Economy**: Name (15 chars), Alias, Archetype/Class (12 classes), Patron Deity (14 Twelvegods), Sex, Level (`1..21`), Experience (`AP`), Purse (`Heller` and `Ducats`), Skill-Up and Spell-Up attempt counters.
  - **Vitals & Armor**: Life Energy (`LE` / `LE Max`), Astral Energy (`AE` / `AE Max`), Magic Resistance (`MR`), Base `AT/PA`, Armor Rating (`RS`), Encumbrance (`BE`), Hunger (`0..100%`), Thirst (`0..100%`), and status flags (`Dead`, `Unconscious`, `Petrified`, `Asleep`, `Panicked`).
  - **14 Attributes**: All 7 positive attributes (`CR`, `WD`, `CH`, `DX`, `AG`, `IN`, `ST` — higher is better) and 7 negative traits (`SN`, `AC`, `CL`, `AV`, `NE`, `CU`, `VT` — lower is better), each with Normal, Current, and Modifier bytes.
  - **Combat `AT/PA` & All 52 Skills**: Direct editing of the 7 melee weapon category `AT`/`PA` tables (`+0x0068` / `+0x006F`) and all 52 skills (`-20..+20`).
  - **All 85 Spells**: Direct editing of all 85 spells (`1..85`) across 12 magic schools (`-20..+20`).
  - **23 Inventory & Equipment Slots**: Full 254-item selector (`0..253` decoded from `BLADE.DAT`'s `ITEMNAME` and `ITEMS.DAT`), stack quantity/charges, `Broken` and `Magic Revealed` flags, plus one-click slot repair and clear.
- **World, Location & Calendar Editor (`DGROUP:0x2B5C` / `.GAM +0x0014`)**:
  - Edit current town (`0..52`, from Thorwal to Prem, Daspota, and Tjolmar), party `X`/`Y` coordinates, facing (`N/E/S/W`), Aventurian date (`Day`, `Month 1..13`, `Year in Hal`), and time-of-day clock (`00:00..23:59`, stored in `1.5`-second ticks). Synchronizes the active party's coordinates and town across both the global header fields and the per-group arrays (`GroupX`, `GroupY`, `GroupDirections`, `GroupTowns`).
- **Live Freezes & Quick Actions**:
  - 500 ms poll timer with toggles for **Freeze LE (HP)**, **Freeze AE (MP)**, **Freeze Money**, and **No Hunger / Thirst**.
  - Per-hero and party-wide one-click actions: **Full Heal & Restore**, **Cure Diseases & Poisons**, **Max Attributes (20 / 0)**, **Max All 52 Skills**, **Max All 85 Spells**, **Give Sword Grimring (#181)**, and **Max Everything**.
- **Built-In Reference Database**:
  - Searchable tables of all 253 obtainable items (with `ITEMS.DAT` weight, category, and value), 85 spells, and 52 skills.

---

## Building, Testing & Running

From this directory:

```powershell
# Build Release and launch the trainer (requests Administrator via UAC)
.\Run.ps1

# Build and run the headless FormatCheck verification suite
.\Run.ps1 -Test -NoRun
```

Or directly via the .NET CLI:

```powershell
dotnet build RealmsOfArkaniaBladeOfDestiny.sln -c Release
dotnet run --project test\FormatCheck\FormatCheck.csproj -c Release
```

---

## Documentation

- `docs\ReverseEngineering.md` — Complete technical teardown of `BLADEM.EXE`, `GEN.EXE`, `BLADE.DAT`, Ghidra 12.1.2 analysis, the `DGROUP` + `0xBC28` far-pointer memory architecture, the 1,754-byte hero record, and the `.GAM` save layout.
- `docs\StrategyGuide.md` — Comprehensive strategy guide, main quest walkthrough (all 9 Grimring map pieces and Hyggelik's Ruin), and reference tables.
