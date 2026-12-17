# Mortal Kombat Trilogy — Reverse Engineering Notes

Target: **Mortal Kombat Trilogy** (Midway Games / Point of View / Avalanche Software, 1996–1997; GOG Windows release).

## 1. Executable & PE Section Layout

The GOG Windows installation of *Mortal Kombat Trilogy* runs natively on 32-bit Windows via `MKTRILW.EXE` (no DOSBox required):

| Property | Value |
|---|---|
| **Executable** | `MKTRILW.EXE` (1,639,936 bytes) |
| **SHA-256** | `d62d90c421b3fe9644d190f8289e336499faa6be8b9b23e84b3adb117a1826a5` |
| **Toolchain** | Watcom C/C++ 32-bit + SciTech MGL (MegaGraph Graphics Library) |
| **Machine** | `IMAGE_FILE_MACHINE_I386` (`0x014C`, 32-bit x86) |
| **ImageBase** | `0x00400000` |
| **Entry Point** | `0x004EB84E` (RVA `0x000EB84E`) |
| **DllCharacteristics** | `0x0000` (**No ASLR** — image and all sections map at fixed virtual addresses) |

### 1.1 PE Section Map

| Section | Virtual Address (`VA`) | Virtual Size | File Offset | Raw Size | Role |
|---|---|---|---|---|---|
| `BEGTEXT` | `0x00410000..0x00513A00` | `0x00103A00` (1,063,424 B) | `0x00000600` | `0x00103A00` | Main 32-bit x86 game engine code |
| `SCODE` | `0x00520000..0x00523200` | `0x00003200` (12,800 B) | `0x00104000` | `0x00003000` | SciTech MGL / DirectDraw / DirectSound glue |
| `DGROUP` | `0x00530000..0x0058A200` | `0x0005A200` (369,152 B) | `0x00107000` | `0x0005A200` | Initialized data, option descriptor tables, character/stage tables, and live match state |
| `.bss` | `0x00590000..0x005C9800` | `0x00039800` (235,520 B) | — | `0` | Uninitialized frame, sprite, and sound buffers |
| `.idata` | `0x005D0000..0x005D1000` | `0x00001000` (4,096 B) | `0x00161200` | `0x00001000` | Win32 imports (`KERNEL32`, `USER32`, `GDI32`, `WINMM`, `DDRAW`, `DSOUND`) |
| `.reloc` | `0x005E0000..0x005F5400` | `0x00015400` (87,040 B) | `0x00162200` | `0x00015400` | Base relocations |

Because `DllCharacteristics == 0x0000`, `DGROUP` is mapped at virtual address **`0x00530000`**, and every `DGROUP` offset `d` corresponds to:
- **Virtual Address**: `0x00530000 + d`
- **File Offset in `MKTRILW.EXE`**: `0x00107000 + d`

---

## 2. Self-Describing Menu Tables (`Game Konfigure` & `Secret Konfigure`)

Searching `DGROUP` for the option screen labels (`"DIFFICULTY:"`, `"BLOOD:"`, `"1 BUTTON FATALITIES:"`) revealed two self-describing 12-byte option descriptor tables that directly map option labels to their global `int16` variables in `DGROUP`.

Each row is a 12-byte struct `(uint32 varVa, uint32 choicesTableVa, uint32 labelVa)`:

### 2.1 Game Konfigure Table (`VA 0x0057D03C`, `DGROUP:0x4D03C`, 8 rows)

| Row | Descriptor VA | Variable VA | `DGROUP` Offset | Label | Choice Strings | Notes |
|---:|---|---|---|---|---|---|
| 0 | `0x0057D03C` | `0x00554554` | `0x24554` | `DIFFICULTY:` | `VERY EASY` (0), `EASY` (1), `MEDIUM` (2), `HARD` (3), `VERY HARD` (4) | Active match mirror at `0x00554552` (`DGROUP:0x24552`) |
| 1 | `0x0057D048` | `0x0055453E` | `0x2453E` | `BLOOD:` | `ON` (0), `OFF` (1) | **Inverted**: `0` = Blood ON, `1` = No Blood (`f_no_blood`) |
| 2 | `0x0057D054` | `0x0055473A` | `0x2473A` | `TIMER:` | `DISABLED` (0), `ENABLED` (1) | Enables/disables the 99-second match timer |
| 3 | `0x0057D060` | `0x0055473C` | `0x2473C` | `AGGRESSOR:` | `OFF` (0), `ON` (1) | Enables/disables the Aggressor meter |
| 4 | `0x0057D06C` | `0x0055473E` | `0x2473E` | `COMBOS P1:` | `OFF` (0), `ON` (1), `AUTO` (2) | Player 1 chain combos |
| 5 | `0x0057D078` | `0x00554740` | `0x24740` | `COMBOS P2:` | `OFF` (0), `ON` (1), `AUTO` (2) | Player 2 chain combos |
| 6 | `0x0057D084` | `0x0055474E` | `0x2474E` | `VS SCREEN:` | `OFF` (0), `ON` (1) | Pre-match Versus / Kombat Kode screen |
| 7 | `0x0057D090` | `0x00554750` | `0x24750` | `BUYIN SCREEN:` | `OFF` (0), `ON` (1) | Continue Buy-In countdown screen |

### 2.2 Secret Konfigure Cheat Table (`VA 0x0057D321`, `DGROUP:0x4D321`, 5 rows + Level Select)

| Row | Descriptor VA | Variable VA | `DGROUP` Offset | Label | Choice Strings | Disassembly Cross-Reference |
|---:|---|---|---|---|---|---|
| 0 | `0x0057D321` | `0x00554718` | `0x24718` | `1 BUTTON FATALITIES:` | `OFF` (0), `ON` (1) | Checked on *Finish Him/Her!* at `0x0041C8E0`: maps single button press (HP/LP/HK/LK/RN) to Fatality 1, Fatality 2, Brutality, Animality, Babality, or Friendship |
| 1 | `0x0057D32D` | `0x00554746` | `0x24746` | `INSTANT AGGRESSOR:` | `OFF` (0), `ON` (1) | Checked at `0x004D9723`: fills the Aggressor bar (`204`) on a single hit |
| 2 | `0x0057D339` | `0x00554744` | `0x24744` | `NORMAL BOSS DAMAGE:` | `OFF` (0), `ON` (1) | Checked in projectile/damage handlers so bosses (Motaro, Shao Kahn, Goro, Kintaro) take normal damage |
| 3 | `0x0057D345` | `0x00554748` | `0x24748` | `LOW DAMAGE:` | `OFF` (0), `ON` (1) | Halves damage dealt by all attacks |
| 4 | `0x0057D351` | `0x0055474A` | `0x2474A` | `HEALTH RECOVERY:` | `OFF` (0), `ON` (1) | Slowly regenerates fighter health during matches |
| — | *(Adjacent)* | `0x0055474C` | `0x2474C` | `LEVEL SELECT` | `OFF` (0), `ON` (1) | Checked at `0x0046CF80` after character selection to open the **SELECT KOMBAT ZONE** menu |

---

## 3. Fighter State Blocks, Health/Turbo/Aggressor Meters & Round Clock

### 3.1 Round Initialization (`0x004841A0..00484220`) & Damage Clamping (`0x004833A0..004833E0`)

Disassembling the round-init and damage-application routines around the `0x00554200..0x00554760` variable cluster pinned the exact fighter struct layout and stride:

```assembly
; Round initialization (0x004841CA..0x004841FC)
004841CA  66 C7 05 4E 42 55 00 A6 00   mov word ptr [0x0055424E], 0x00A6  ; P1 Health = 166 (100%)
004841D3  66 C7 05 EE 46 55 00 A6 00   mov word ptr [0x005546EE], 0x00A6  ; P1 HUD Health Bar = 166
004841DC  66 C7 05 C6 43 55 00 A6 00   mov word ptr [0x005543C6], 0x00A6  ; P2 Health = 166 (100%)
004841E5  66 C7 05 F0 46 55 00 A6 00   mov word ptr [0x005546F0], 0x00A6  ; P2 HUD Health Bar = 166
004841EE  66 C7 05 50 42 55 00 30 00   mov word ptr [0x00554250], 0x0030  ; P1 Run/Turbo = 48 (100%)
004841F7  66 C7 05 C8 43 55 00 30 00   mov word ptr [0x005543C8], 0x0030  ; P2 Run/Turbo = 48 (100%)
```

- **Player Block Stride**: `0x005543C6 - 0x0055424E = 0x0178` (**376 bytes**).
  - **Player 1 Base**: `0x00554234` (`DGROUP:0x24234`)
  - **Player 2 Base**: `0x005543AC` (`DGROUP:0x243AC`)
- **True Health vs. Animated HUD Bar**:
  - At `0x004D92F6..004D9349`, the HUD renderer compares the animated bar word (`0x005546EE` for P1, `0x005546F0` for P2) against the true health word (`0x0055424E` for P1, `0x005543C6` for P2) and steps the bar toward the true value by 1..3 units per tick.
  - The same animated-bar logic applies to Run/Turbo stamina (`0x005546F2` / `0x005546F4` stepping toward `0x00554250` / `0x005543C8`).
  - Therefore, writing to `0x0055424E` / `0x005543C6` (Health) and `0x00554250` / `0x005543C8` (Turbo) drives both the combat logic and the on-screen life/turbo bars automatically.

### 3.2 Aggressor Meter (`0x004D9710..004D9782`)

```assembly
004D9741  66 01 04 5D 5A 47 55 00      add word ptr [ebx*2 + 0x0055475A], ax
004D9749  66 81 3C 5D 5A 47 55 00 CC 00 cmp word ptr [ebx*2 + 0x0055475A], 0x00CC
```

- `0x0055475A` (`DGROUP:0x2475A`, `ebx = 0`): **Player 1 Aggressor Meter** (`0..204` = `0x00..0xCC`).
- `0x0055475C` (`DGROUP:0x2475C`, `ebx = 1`): **Player 2 Aggressor Meter** (`0..204` = `0x00..0xCC`).
- Reaching `204` (`0xCC`) activates the flashing **AGGRESSOR** state, boosting fighter speed and damage until the bar drains.

### 3.3 Two-Word Round Clock (`0x00478AA8..00478AE6`)

```assembly
00478AC1  66 FF 0D 66 3F 55 00         dec word ptr [0x00553F66]          ; ClockOnes--
00478AC8  79 14                        jns 0x00478ADE
00478ACA  66 C7 05 66 3F 55 00 09 00   mov word ptr [0x00553F66], 0x0009  ; ClockOnes = 9
00478AD3  66 FF 0D 64 3F 55 00         dec word ptr [0x00553F64]          ; ClockTens--
```

- `0x00553F64` (`DGROUP:0x23F64`): **Clock Tens Digit** (`int16` LE, `0..9`).
- `0x00553F66` (`DGROUP:0x23F66`): **Clock Ones Digit** (`int16` LE, `0..9`).

---

## 4. Complete `DGROUP` Gameplay & Konfigure Offset Table (`0x23F64..0x2475C`)

| `DGROUP` Offset | Virtual Address | Type | Range | Field |
|---|---|---|---|---|
| `0x23F64` | `0x00553F64` | `int16` LE | `0..9` | Round Clock Tens Digit |
| `0x23F66` | `0x00553F66` | `int16` LE | `0..9` | Round Clock Ones Digit |
| `0x24230` | `0x00554230` | `int16` LE | `0..2` | Player 1 Round Wins |
| `0x24232` | `0x00554232` | `int16` LE | `0..2` | Player 2 Round Wins |
| `0x24234` | `0x00554234` | `int16` LE | `0..5` | Player 1 Controller State (`0` = idle, `1` = active, `2` = select) |
| `0x24248` | `0x00554248` | `int16` LE | `0..36` | Player 1 Character ID (`0..36`) |
| `0x2424E` | `0x0055424E` | `int16` LE | `0..166` | **Player 1 True Health** (`0xA6 = 166`) |
| `0x24250` | `0x00554250` | `int16` LE | `0..48` | **Player 1 True Run / Turbo Stamina** (`0x30 = 48`) |
| `0x24254` | `0x00554254` | `int16` LE | `0..999` | Player 1 Win Streak |
| `0x243AC` | `0x005543AC` | `int16` LE | `0..5` | Player 2 Controller State (`+0x0178` from P1) |
| `0x243C0` | `0x005543C0` | `int16` LE | `0..36` | Player 2 Character ID (`0..36`) |
| `0x243C6` | `0x005543C6` | `int16` LE | `0..166` | **Player 2 True Health** (`0xA6 = 166`) |
| `0x243C8` | `0x005543C8` | `int16` LE | `0..48` | **Player 2 True Run / Turbo Stamina** (`0x30 = 48`) |
| `0x243CC` | `0x005543CC` | `int16` LE | `0..999` | Player 2 Win Streak |
| `0x2453E` | `0x0055453E` | `int16` LE | `0..1` | No-Blood Flag (`0` = Blood ON, `1` = Blood OFF) |
| `0x24550` | `0x00554550` | `int16` LE | `0..29` | Current Kombat Zone / Stage ID (`0..29`) |
| `0x24552` | `0x00554552` | `int16` LE | `0..4` | Active Match Difficulty (`0` = Very Easy .. `4` = Very Hard) |
| `0x24554` | `0x00554554` | `int16` LE | `0..4` | Configured Difficulty (`0` = Very Easy .. `4` = Very Hard) |
| `0x246EE` | `0x005546EE` | `int16` LE | `0..166` | P1 Animated HUD Health Bar |
| `0x246F0` | `0x005546F0` | `int16` LE | `0..166` | P2 Animated HUD Health Bar |
| `0x246F2` | `0x005546F2` | `int16` LE | `0..48` | P1 Animated HUD Turbo Bar |
| `0x246F4` | `0x005546F4` | `int16` LE | `0..48` | P2 Animated HUD Turbo Bar |
| `0x24718` | `0x00554718` | `int16` LE | `0..1` | Secret Cheat: **1-Button Fatalities** |
| `0x2473A` | `0x0055473A` | `int16` LE | `0..1` | Game Konfigure: **Match Timer Enabled** |
| `0x2473C` | `0x0055473C` | `int16` LE | `0..1` | Game Konfigure: **Aggressor Mode Enabled** |
| `0x2473E` | `0x0055473E` | `int16` LE | `0..2` | Game Konfigure: **Combos P1** (`0`=Off, `1`=On, `2`=Auto) |
| `0x24740` | `0x00554740` | `int16` LE | `0..2` | Game Konfigure: **Combos P2** (`0`=Off, `1`=On, `2`=Auto) |
| `0x24744` | `0x00554744` | `int16` LE | `0..1` | Secret Cheat: **Normal Boss Damage** |
| `0x24746` | `0x00554746` | `int16` LE | `0..1` | Secret Cheat: **Instant Aggressor** |
| `0x24748` | `0x00554748` | `int16` LE | `0..1` | Secret Cheat: **Low Damage** |
| `0x2474A` | `0x0055474A` | `int16` LE | `0..1` | Secret Cheat: **Health Recovery** |
| `0x2474C` | `0x0055474C` | `int16` LE | `0..1` | Secret Cheat: **Level / Stage Select** |
| `0x2474E` | `0x0055474E` | `int16` LE | `0..1` | Game Konfigure: **Versus Screen Enabled** |
| `0x24750` | `0x00554750` | `int16` LE | `0..1` | Game Konfigure: **Buy-In Screen Enabled** |
| `0x24754` | `0x00554754` | `int16` LE | `0..99` | Remaining Credits / Continues |
| `0x24758` | `0x00554758` | `int16` LE | `0..1` | Free Play / Unlimited Continues |
| `0x2475A` | `0x0055475A` | `int16` LE | `0..204` | **Player 1 Aggressor Meter** (`0xCC = 204`) |
| `0x2475C` | `0x0055475C` | `int16` LE | `0..204` | **Player 2 Aggressor Meter** (`0xCC = 204`) |

---

## 5. Character & Stage Pointer Tables in `DGROUP`

- **37-Character Name Pointer Table (`VA 0x0057CA38`, `DGROUP:0x4CA38`)** and **Ending Biography Table (`VA 0x00574C1E`, `DGROUP:0x44C1E`)**:
  - `0` Kano (MK3), `1` Sonya, `2` Jax (MK3), `3` Nightwolf, `4` Sub-Zero (Unmasked), `5` Stryker, `6` Sindel, `7` Sektor, `8` Cyrax, `9` Kung Lao (MK3), `10` Kabal, `11` Sheeva, `12` Shang Tsung, `13` Liu Kang, `14` Smoke (Cyber), `15` Kitana, `16` Jade, `17` Mileena, `18` Scorpion, `19` Reptile, `20` Ermac, `21` Classic Sub-Zero, `22` Human Smoke, `23` Noob Saibot, `24` Motaro, `25` Shao Kahn, `26` Rain, `27` Chameleon, `28` Raiden (MK2), `29` Baraka, `30` Kintaro, `31` Johnny Cage, `32` Goro, `33` Classic Kung Lao (MK2), `34` Classic Jax (MK2), `35` Classic Raiden (MK1), `36` Classic Kano (MK1).
- **30-Stage Kombat Zone Pointer Table (`VA 0x0057EEA8`, `DGROUP:0x4EEA8`)**:
  - 30 `uint32` pointers into the null-terminated `"KOMBAT ZONE: ..."` string slab at `DGROUP:0x4EF24..0x4F209` (`0` The Subway .. `29` Pit Bottom).
