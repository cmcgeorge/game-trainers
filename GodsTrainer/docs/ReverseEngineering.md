# Gods (DOS, 1991) — Reverse-Engineering Notes

## 1. Executables & Compression

The shipped DOS installation of **Gods** (The Bitmap Brothers / Renegade Software, 1991; DOS conversion by SteveSnake) consists of five executables and 35 compressed data files:

| File | Size (bytes) | Role |
|---|---:|---|
| `GODS.EXE` | 11,532 | Launcher stub: reads `GODS.INI`, loads sound/graphics overlay, chains `GAME.EXE` |
| `GAME.EXE` | 65,529 | Main engine (Microsoft **EXEPACK**-compressed MZ executable) |
| `EGA.EXE` | 6,345 | Graphics overlay driver |
| `ADL.EXE` | 6,389 | AdLib FM music/SFX driver (`ADLIB.BIN`, `CGODS.MUS`) |
| `BPR.EXE` | 1,622 | PC Speaker sound driver |

### 1.1 EXEPACK Unpacking of `GAME.EXE`

`GAME.EXE` carries an EXEPACK stub at `17C6:0010` (`RB=0x17C6`, `e_cparhdr=0x0020`). Running a standard in-place EXEPACK decompressor (`0xB0`/`0xB1` fill and copy records working backward from `dest_len = 0x17C60`) expands the image cleanly to **142,064 bytes (`0x22AF0`)** and applies **913 relocations** across segments `0x0000` and `0x0DF7`.

### 1.2 Segment Layout (`DGROUP` at `load_seg + 0x0DF7`)

At the unpacked entry point (`0000:0000`), `GAME.EXE` immediately sets up `DS` and `SS`:

```assembly
0000:0000  B8 F7 0D           mov ax, 0x0DF7
0000:0003  8E D8              mov ds, ax
0000:0005  B8 34 1D           mov ax, 0x1D34
0000:0008  8E D0              mov ss, ax
0000:000A  8C C0              mov ax, es
0000:000C  A3 82 00           mov [0x0082], ax
0000:000F  B8 00 04           mov ax, 0x0400
0000:0012  8B E0              mov sp, ax
```

- **Code segment (`CS`)**: `load_seg + 0x0000` (`0x0DF70` = 57,200 bytes)
- **Data segment (`DS` / `DGROUP`)**: `load_seg + 0x0DF7` (unpacked linear offset `0x0DF70`, `0xF090` = 61,584 bytes)
- **Stack segment (`SS`)**: `load_seg + 0x1D34`

Because `DS` remains pinned to `load_seg + 0x0DF7` throughout gameplay, every global variable and runtime table sits at a constant `DGROUP` offset.

---

## 2. Custom LZ77 Block Decompressor (`0000:26B3`)

All 35 `C`-prefixed data files (`CWEAPONS.001`, `COBJECTS.001`, `CLEV1A.MAP`, `CSHOP.PI1`, `CGODS.MUS`, etc.) are compressed with a custom block-based LZ77 scheme decoded at `0000:26B3..26F7`:

1. Read a big-endian `uint16` control word `d` (`xchg al, ah`) and set `cx = 16`.
2. Shift `d <<= 1` on each iteration:
   - **Carry = 0**: Copy 1 literal byte (`movsb`).
   - **Carry = 1**: Read 2 bytes `b0, b1`.
     - If `b0 == 0` and `b1 == 0`: End of stream (`ret`).
     - Match length: `(b0 & 0x0F) + 2`.
     - Lookback distance: `((b0 << 4) & 0x0F00) | b1` (`1..4095` bytes behind `ES:DI`).
3. When `cx` reaches 0, fetch the next 16-bit big-endian control word.

Unpacking all 35 files yields the complete raw asset set, including `WEAPONS.001` (880 bytes) and `OBJECTS.001` (6,288 bytes).

---

## 3. Atari ST Big-Endian Asset Tables (`WEAPONS.001` & `OBJECTS.001`)

Because *Gods* was authored on the Motorola 68000 (Atari ST / Amiga), its binary data files store 16-bit words in **big-endian** order.

### 3.1 `WEAPONS.001` (`DGROUP:0xE29C`, 11 × 80 bytes = 880 bytes)

At `0000:2D7B..2DA7`, `GAME.EXE` loads `CWEAPONS.001` into `DGROUP:0xE29C` and runs a conversion loop over the 11 records (`stride = 0x50 = 80` bytes):

- The first 16 words (`+0x00..+0x1F`) are byte-swapped in place (`xchg al, ah`) to little-endian.
- `+0x06` (`uint16`): Base Power per projectile
- `+0x08` (`uint16`): Upgraded Power
- `+0x0A` (`uint16`): Simultaneous projectiles / beams (`1..3`)
- `+0x20..+0x33`: 20-byte ASCII weapon name and subtitle
- `+0x34..+0x47`: 20-byte ASCII flavour description (e.g. `"refugee from xenon ii"` on Flame)
- `+0x4A` (`uint16` **big-endian**, outside the 16-word swap loop): Shop price in Gold, byte-swapped on the fly when the Shop reads it (`mov ax, [si+0x4A] / xchg al, ah` at `0000:672A`).

| ID | Name | Subtitle / Description | Base Power | Upgraded | Beams | Shop Price |
|---:|---|---|---:|---:|---:|---:|
| 0 | Knife | Throwing Knife | 1 | 10 | 3 | 2,500 |
| 1 | Time Bomb | Goes Bang | 20 | 8 | 1 | 20,000 |
| 2 | Fireball | Magical Projectile | 5 | 9 | 3 | 12,500 |
| 3 | Flame | Refugee from Xenon II | 4 | 4 | 1 | 45 |
| 4 | Lightning Bolt | 2 Beams | 25 | 28 | 1 | 30,000 |
| 5 | Throwing Star | Used by Japanese | 2 | 3 | 3 | 20,000 |
| 6 | Spear | Standard Weapon | 6 | 8 | 3 | 17,500 |
| 7 | Axe | Throwing Axe | 4 | 4 | 1 | 10,000 |
| 8 | Hunter | Homing Missile | 5 | 7 | 1 | 15,000 |
| 9 | Magic Axe | Through Walls | 3 | 4 | 1 | 10,000 |
| 10 | Mace | Standard Weapon | 3 | 5 | 3 | 7,500 |

### 3.2 `OBJECTS.001` (`DGROUP:0x2A38`, 131 × 48 bytes = 6,288 bytes)

At `0000:2DA8..2DD8`, `GAME.EXE` decompresses `COBJECTS.001` and copies 131 records of 48 bytes (`0x30`) into `DGROUP:0x2A38`, byte-swapping the first 6 words (`+0x00..+0x0B`) to little-endian while leaving the 36-byte ASCII name/description (`+0x0C..+0x2F`) intact.

---

## 4. `DGROUP` Variable Map & Code Cross-References

| `DGROUP` Offset | Type | Field | Code Cross-Reference & Notes |
|---|---|---|---|
| `0x000A` | `int16` LE | Camera X | Viewport scroll X (`0000:0866`) |
| `0x000C` | `int16` LE | Camera Y | Viewport scroll Y (`0000:086C`) |
| `0x0042` | `byte` | Level Number | `1..4` (`0000:0141`, `0000:05C4`) |
| `0x013C` | `int16` LE | Checkpoint X | Saved restart X (`0000:083F`) |
| `0x013E` | `int16` LE | Checkpoint Y | Saved restart Y (`0000:0847`) |
| `0x014A` | `int16` LE | Shield Timer | `-1` (`0xFFFF`) = inactive, `>= 0` = active invulnerability ticks (`0000:0822`, `0000:0A24`) |
| `0x0150` | `int16` LE | Respawn X | Death-restart X (`0000:083B`) |
| `0x0152` | `int16` LE | Respawn Y | Death-restart Y (`0000:0843`) |
| `0x0154` | `uint16` LE | Flash Timer | Post-damage invulnerability countdown (`0000:0190`, `0000:081C`, `0000:0A1A`) |
| `0x0156` | `uint16` LE | Giant Jump Timer | Set to `0x0154` (340 ticks) by Magic Potion #47 (`['magic potion', 'giant jump']`) at `0000:59AF`; decremented at `0000:01E4`; when non-zero, jump handlers (`0000:4678`, `0000:4877`, `0000:4983`, `0000:4AA0`) subtract the velocity step from `PlayerY` **twice** per tick |
| `0x0158` | `int16` LE | Fall-Damage Counter | Incremented every falling tick (`0000:42D3`, `0000:4366`, `0000:43D5`); on landing (`0000:4333`), if `> 20` (`0x14`), subtracts `([0x0158] - 20) >> 1` from `Health` |
| `0x015C` | `int16` LE | Player X | Hercules X coordinate in pixels (`0000:087F`) |
| `0x015E` | `int16` LE | Player Y | Hercules Y coordinate in pixels (`0000:0883`) |
| `0x0160..0x0166` | 4 × `int16` LE | Inventory Slots 0..3 | `-1` (`0xFFFF`) = empty, `0..130` = object ID (`0000:07F8..0802`, `0000:0DA7`) |
| `0x0168..0x016B` | 4-byte BCD | Extra-Life Threshold | Packed 8-digit BCD score for next extra life (`0000:089F..08B5`, `0000:0D10`) |
| `0x016C..0x016F` | 4-byte BCD | Bonus-Gem Threshold | Packed 8-digit BCD score for next bonus gem (`0000:08B7..08CD`, `0000:0D5C`) |
| `0x0174` | `int16` LE | Health | `0..24` (`0x00..0x18`, 3 hearts × 8 units; init `0x18` at `0000:0828`, clamped at `0000:19E2`) |
| `0x0176..0x0179` | `uint32` LE | Gold / Wealth | Clamped to `0x0007A120` = `500,000` at `0000:0BA6..0BBD`; spent in Shop at `0000:65A0`/`66B7` |
| `0x017C` | `int16` LE | Alive Flag | `1` = alive, `0`/`-1` = dead/dying (`0000:082E`, `0000:0914`) |
| `0x019C` | `uint16` LE | Total Firepower | Sum of equipped weapon power (`0000:8AC1`) |
| `0x0206` | `int16` LE | Lives | Init `3` at `0000:07F2`; decremented on death at `0000:091E`; HUD cap `99` at `0000:0B1E` |
| `0x034A` | `uint16` LE | Jump Phase Index | `0x00..0x2C`, stepping by `+2` each tick into the 23-word jump velocity table at `DGROUP:0xD908` (`0000:4662`) |
| `0x034F` | `byte` | World Sub-Index | `0..2` (World 1..3 within the level, `0000:2AC4`) |
| `0x0358` | `byte` | Selected Slot | Highlighted inventory slot `0..3` (`0000:0D9E`) |
| `0x0369` | `byte` | Player Physics State | `0` = Ground, `1` = Vertical Jump, `2` = Forward Jump, `3` = Climb, `4` = Fall (`0000:3FC5`) |
| `0x03A7..0x03AA` | 4-byte BCD | Score | 8-digit packed little-endian BCD (`0..99,999,999`, `daa` adder at `0000:0CAB..0CDF`) |
| `0xD908..0xD935` | 23 × `int16` LE | Jump Velocity Curve | `[0, 0, 0, 0, 6, 6, 5, 4, 4, 3, 2, 1, 1, 0, -1, -1, -2, -3, -4, -4, -5, -6, -6]` (sum of ascent words `4..12` = 32 px; scaled by trainer for `50%..500%` jump strength) |
| `0xDCF6` | `int16` LE | Weapon Slot 0 | `+0x00` of 146-byte (`0x92`) slot 0 struct (`-1` = empty, `0..10` = weapon ID, `0000:89DC`) |
| `0xDD88` | `int16` LE | Weapon Slot 1 | `+0x00` of 146-byte (`0x92`) slot 1 struct (`0000:89DC`) |
| `0xDE1A` | `int16` LE | Weapon Slot 2 | `+0x00` of 146-byte (`0x92`) slot 2 struct (`0000:89DC`) |

---

## 5. Packed BCD Score vs. Binary Gold

A notable implementation detail in `GAME.EXE` is that **Score** and **Gold** sit right next to each other on the HUD yet use completely different numeric encodings:

- **Score (`DGROUP:0x03A7..0x03AA`)** is stored as **4-byte little-endian packed BCD** (`00 00 00 00` to `99 99 99 99`). At `0000:0CAB..0CDF`, score additions use 8086 decimal adjust instructions (`add al, [si] / daa / mov [0x03A7], al` through `adc al, [si+3] / daa / mov [0x03AA], al`), and the HUD renderer (`0000:0C2A..0CA7`) shifts nibbles directly into digit tile indices.
- **Gold (`DGROUP:0x0176..0x0179`)** is stored as a **binary `uint32` LE** (`0..500,000`). At `0000:0BA6..0BBD`, `GAME.EXE` clamps `(DX:AX)` to `0x0007:0xA120` (`500,000`) and converts it to 6 decimal digits by repeated 32-bit subtraction against powers of 10 (`100,000`, `10,000`, `1,000`, `100`, `10`, `1` at `0000:0BDC..0C16`).

---

## 6. Dynamic DOS Passwords (`\PCGODS.DAT`)

On the Amiga and Atari ST, *Gods* uses fixed level passwords (`SORCERY`, `aligned`, etc.). Disassembly of the DOS password routines (`0000:1475..15F2`) proved that the DOS conversion works differently:

1. Upon completing a level (`0000:1577..15A2`), `GAME.EXE` calls the RNG (`0000:25D9`) eight times, masks each byte to `0..15`, and adds `'A'` (`0x41`) to generate a **random 8-character password (`A..P`)** at `DGROUP:0x040C..0x0413`.
2. It then copies the player's current state (level, score, gold, health, lives, weapons) into the password record and writes it to **`\PCGODS.DAT`** (`DGROUP:0xE9D2`) in the root directory of the current drive (`0000:15DD`).
3. Entering a password at the main menu (`0000:1475..154B`) loads `\PCGODS.DAT` and compares the typed characters against the saved 8-letter string.
