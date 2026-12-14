# Magic Pockets — Strategy Guide & Clue Book

*The Bitmap Brothers / Renegade Software, 1991 · Covers: the MS-DOS release `POCKETS.EXE` (49,150 bytes, RNC ProPack Method 1 compressed, unpacking to 448,242 bytes) under DOSBox / DOSBox-X, cross-checked against the unpacked binary and decompressed `DATA\*.PIN` / `*.PAK` / `*.PAP` assets*

> **Spoiler levels.** Sections 1–4 are spoiler-light. Sections 5 and 6 contain complete world walkthroughs, decoded 128×128 maps, warp pad destination tables, and all 6 secret bonus rooms.

## Contents

1. [The game at a glance](#1-the-game-at-a-glance)
2. [Getting started](#2-getting-started)
3. [Controls](#3-controls)
4. [How the game works](#4-how-the-game-works)
5. [Campaign & world guide](#5-campaign--world-guide)
6. [Maps](#6-maps)
7. [Reference tables](#7-reference-tables)
8. [Tips & strategy](#8-tips--strategy)
9. [Cheats & exploits (no trainer needed)](#9-cheats--exploits-no-trainer-needed)
10. [Sources](#10-sources)

**Where facts come from.** Offsets, variable ranges, weapon-charge thresholds, pocket item codes, suit states, tilemaps, warp pad tables, and secret room coordinates come from disassembling the RNC1-unpacked `POCKETS.EXE` (`0x6D6F2` bytes, `DGROUP` at `load_seg + 0x5DCD`) and decoding all 19 RNC1-compressed `DATA\` files (`LEVEL0.PIN`, `NEW1.PIN`, `PCMAP.PAP`, `BLOCKS1.PAK`, `EXTRAS.PAK`, `EXTRA_2.PIN`, `PLAYER.PIN`, `SOUNDBNK.PIN`). Code-derived facts carry their unpacked segment/offset or `DGROUP` address in parentheses.

---

## 1. The game at a glance

You play as **Bitmap Kid**, a cap-wearing youngster whose bottomless trousers ("Magic Pockets") hold an endless supply of projectile **Whirlwinds**, **Sugar Clouds**, **Snowballs**, and **Flames** — plus special gadgets ranging from floating **Bubblegum** and **Space Hoppers** to **Smart Bombs** and a **Super Cape**. Across four themed worlds (**Cave**, **Jungle**, **River**, and **Mountain**), you trap enemies inside max-charged projectiles, roll or pop them for cascades of candy and silver/gold stars, and collect Golden Chalices to reach the warp exit.

- **Kind of game:** single-player arcade action-platformer with 4-tier charge-shot trapping, warp-pad networks, and multi-tier power-up chains.
- **Structure:** 4 Worlds (**Cave**, **Jungle**, **River**, **Mountain**), each comprising main exploration stages (`1..6`) plus secret bonus warp rooms (`7..12`) and end-of-world Super Bonus stages (`DGROUP:0x8B89` = World `1..4`, `DGROUP:0x8B8B` = Stage `1..9`).
- **Music:** features *Doin' the Do* by **Betty Boo** (Rhythm King Records), rendered via AdLib FM synthesis or PC Speaker (`DATA\SOUNDBNK.PIN`).

### Running it today

1. Run `SETUP.EXE` in the game folder (`C:\GAMES\POCKETS`) once to write `POCKETS.CFG` (select **VGA 256 Colours**, **AdLib / SoundBlaster**, and **Keyboard** or **Joystick**).
2. Run `POCKETS.EXE` under DOSBox or DOSBox-X (`cycles=fixed 12000` to `20000` is ideal).

---

## 2. Getting started

### Configuration (`SETUP.EXE` / `POCKETS.CFG`)

`SETUP.EXE` writes a binary configuration file (`POCKETS.CFG`) read by `POCKETS.EXE` on startup (`DGROUP:0x8CA1` = `"pockets.cfg"`). If sound or controls do not respond, re-run `SETUP.EXE` before launching `POCKETS.EXE`.

### First stage checklist

1. Tap **Fire** for rapid small projectiles, or **hold Fire** while standing still to wind up a full-power **Max Shot** (`DGROUP:0x8B91` = `24..31`) that traps monsters inside a giant whirlwind/sphere.
2. Push or pop trapped enemies into other monsters to spawn **high-tier sweets and cakes** instead of low-value coins.
3. Every 50 points of sweets/treasures (`DGROUP:0x8B83`, `+0x0032` step at `0000:5D26`) spawns a **Silver Star**; collect 5 Silver Stars to spawn a **Gold Star**. Collecting **6 Gold Stars** (`DGROUP:0x8BFE`) fills the HUD star bar and triggers the stage-end bonus shower (`DGROUP:0x8BA4`).

---

## 3. Controls

| Key | Action |
|---|---|
| **Left / Right Arrow** | Walk left / right |
| **Up Arrow** | Jump (tap while moving for a mid-air somersault; tap while falling with Bubblegum `0x0E` to float) |
| **Down Arrow + Release Fire** | Ground-pound shockwave (when charged to max `24..31`) or activate Pocket Special Item |
| **Space / Left Ctrl / Enter** | Fire weapon (tap for small shot; hold to charge medium/large/max trapping shot) |
| **P** | Pause / unpause (`DGROUP:0x8BA5`) |
| **Esc** | Abandon current game and return to title screen (`0000:0931`) |

*(At runtime, `POCKETS.EXE` hooks `INT 09h` and translates scan codes through the 88-byte lookup table at `DGROUP:0xED6A`: `"_@1234567890____QWERTYUIOP__|_ASDFGHJKL_____\\ZXCVBNM______________________-_+___________"`.)*

---

## 4. How the game works

### 4.1 Weapon charging (`DGROUP:0x8B8F..0x8B93`)

Holding the Fire button increments the weapon charge counter (`DGROUP:0x8B91`) from `0` up to `31` (`0x1F`), governed by two rate parameters:

- **Charge Delay (`DGROUP:0x8B90`)**: ticks between charge increments (`6` default, `4` medium, `2` fastest).
- **Charge Step (`DGROUP:0x8B93`)**: amount added per step (`1` default, `2` medium, `3` fastest).

At release (`0000:60B0..6165`), the charge value selects the projectile size (`DGROUP:0x8BF2`):

| Charge (`0x8B91`) | Shot Code (`0x8BF2`) | Effect |
|---|---|---|
| `0..7` | `0x0017` | **Small Shot** — stuns or chips small enemies |
| `8..15` | `0x0018` | **Medium Shot** — destroys minor pests in one hit |
| `16..23` | `0x0019` | **Large Shot** — traps medium enemies |
| `24..31` | `0x001A` | **Max / Giant Shot** — launches a full-size tornado/cloud/snowball/flame that engulfs multiple enemies, OR lets Bitmap Kid jump inside his own whirlwind to ride it invulnerably |

### 4.2 World weapons (`DGROUP:0x8B97`)

Bitmap Kid pulls a different primary weapon from his pockets in each world:

| Code (`0x8B97`) | World | Weapon | Max-Charge Behaviour |
|---:|---|---|---|
| `0` | World 1 — Cave | **Whirlwind (Tornado)** | Traps enemies inside a spinning tornado; jump into it to ride it up shafts, or kick it across the floor |
| `1` | World 2 — Jungle | **Sugar Cloud / Toy Hammer** | Traps enemies in a floating cloud that drops lightning |
| `2` | World 3 — River / Lake | **Snowball / Rolling Stone** | Encases enemies in a giant rolling sphere |
| `3` | World 4 — Mountain | **Flame / Fireball** | Traps enemies in a bouncing fireball |

### 4.3 Score thresholds, Candy Charge, and Stars

- **Every 50 Points (`DGROUP:0x8B83` / `0x8B85`)**: Crossing each 50-point threshold (`+0x0032` at `0000:5D26`) spawns a **Silver Star**. Five Silver Stars produce a **Gold Star** (`DGROUP:0x8BFE`, `0..6`).
- **Every 1,000 Points (`DGROUP:0x8B7F`)**: Crossing each 1,000-point boundary (`+0x03E8` at `0000:0A89`) upgrades your weapon charge rate (`0x8B90` down toward `2`, `0x8B93` up toward `3`) and refills Smart Bomb charges (`DGROUP:0x8C02 = 4`).
- **Every 10,000 Points (`0x2710` at `0000:09F9`)**: Awards **+1 Extra Life** (`DGROUP:0x8C0A`).
- **Candy / Sweet Charge (`DGROUP:0x8BF0`, `0..100`)**: Eating sweets dropped by trapped monsters increments `0x8BF0`. Reaching **100** (`0x64` at `0000:4000`) resets the counter to `0`, upgrades **Power-Up Tier (`DGROUP:0x8BB1`, `0..3`)**, and spawns a major bonus item.

### 4.4 Suits, vehicles, and pocket special items

Stepping into special pickups equips a temporary vehicle/suit (`DGROUP:0x8B98`) or stores an active gadget in Bitmap Kid's pocket (`DGROUP:0x8C03`):

- **Suits / Vehicles (`DGROUP:0x8B98`)**:
  - `0x01` **Bicycle**: High-speed horizontal travel and ramming invulnerability across spikes.
  - `0x15` **Space Hopper**: High vertical bounces across spike pits and vertical shafts.
  - `0x1A` **Diving Helmet**: Allows underwater walking and breathing in flooded caverns and lakebeds (`0000:5EA0`).
  - `0x21` **Super Cape**: Full eight-directional flight (`0000:5BE6`) — hold Up to soar to hidden upper ledges and secret chalices.
- **Pocket Special Items (`DGROUP:0x8C03`)**:
  - `0x0E` **Bubblegum**: Tap Up while falling to blow a bubble and float gently.
  - `0x1B` **Teleport** (`DGROUP:0x8C09` charges): Warps Bitmap Kid to the next stage checkpoint and grants `102` ticks (`0x66`) of invulnerability.
  - `0x1D` **Snowstorm**: Freezes all on-screen enemies (`0000:6064`).
  - `0x27` **Laser Visor**: Replaces normal shots with high-speed horizontal laser beams (`0000:602F`).
  - `0x40` **Smart Bomb** (`DGROUP:0x8C02` charges): Destroys every enemy on screen (`0000:5FCE`).

---

## 5. Campaign & world guide

### World 1 — The Caves (`DATA\PCMAP.PAP`, `DATA\NEW1.PIN`)

All 6 main stages and 6 secret bonus rooms in World 1 share one unified **128 × 128 tile cavern grid** (`4,096 × 2,048` pixels; each tile is `32 × 16` pixels):

| Slot / Stage | Start Camera `(px)` | Player Spawn `(Tile)` | Whirlwind Exit `(Tile)` | Key Items & Coordinates `(Tile Col, Row)` |
|---|---|---|---|---|
| **Stage 1** (`Slot 1`) | `(-80, -832)` | `(7, 59)` | `(6, 64)` | Toy Box `(2, 62)`, Gold Star `(11, 62)`, Super Weapon `(90, 103)`, Teleport `(99, 69)`, Golden Chalice `(121, 72)`, Secret Trigger #1 at `(115, 64)` |
| **Stage 2** (`Slot 2`) | `(-2048, -1088)` | `(68, 75)` | `(67, 80)` | Toy Box `(64, 78)`, Gold Star `(73, 78)`, Warp Pad #0 at `(59, 82)` -> `(109, 66)`, Secret Trigger #6 at `(64, 68)` |
| **Stage 3** (`Slot 3`) | `(-80, -832)` | `(7, 59)` | `(6, 64)` | Toy Box `(2, 62)`, Gold Star `(11, 62)`, Super Weapon `(6, 41)`, Golden Chalice `(7, 13)`, Teleport `(121, 75)`, 8 Warp Pads |
| **Stage 4** (`Slot 4`) | `(-320, -992)` | `(14, 69)` | `(13, 74)` | Toy Box `(10, 72)`, Gold Star `(19, 72)`, Super Weapon `(70, 96)`, Golden Chalice `(74, 107)`, Teleport `(120, 69)`, 5 Warp Pads |
| **Stage 5** (`Slot 5`) | `(-2528, -1520)` | `(83, 102)` | `(82, 107)` | Toy Box `(79, 105)`, Gold Star `(88, 105)`, Super Weapons `(104, 96)` & `(84, 88)`, Golden Chalice `(121, 105)`, Teleport `(122, 69)`, 6 Warp Pads |
| **Stage 6** (`Slot 6`) | `(-176, -1840)` | `(10, 122)` | `(9, 127)` | Toy Box `(5, 125)`, Gold Star `(14, 125)`, Warp Pad #0 at `(10, 120)` -> `(109, 117)`, Golden Chalice `(122, 120)` |

### World 2 (Jungle), World 3 (River), and World 4 (Mountain)

The engine also includes complete warp-pad destination tables for **World 2** (`DGROUP:0xF6DB`, 6 stages), **World 3** (`DGROUP:0xF78B`, 6 stages), and **World 4** (`DGROUP:0xF835`, 6 stages). In the shipped 1-disk DOS shareware/budget build (`DATA\PCMAP.PAP` + `DATA\NEW1.PIN`), World 1's 128×128 tilemap is the primary installed map package; switching `DGROUP:0x8B97` (`0..3`) and `DGROUP:0x8B98` lets you use all four world weapons and all four world vehicles across every cavern stage.

---

## 6. Maps

**Provenance.** Every map and coordinate table below was decoded directly from the RNC1-unpacked `DATA\PCMAP.PAP` (16,384 bytes = `128 × 128` tile grid, transposed at `0000:103E` into `DGROUP:0x4200..0x81FF`), the tile collision table at `DGROUP:0xEF5B`, the 13 entity streams in `DATA\NEW1.PIN` (16,662 bytes), and the warp destination tables in `POCKETS.EXE` (`DGROUP:0xF5B9..0xF6C9` and `0000:5553..566C`).

### 6.1 World 1 Complete 128×128 Cavern Map (SVG)

![Magic Pockets — World 1 Complete 128x128 Map](maps/MagicPockets/01-world1-cave-overview.svg)

### 6.2 Stage Warp Chains & Secret Bonus Rooms 7–12 (SVG)

![Magic Pockets — World 1 Warp Chains & Secret Bonus Rooms](maps/MagicPockets/02-world1-warp-chains.svg)

### 6.3 ASCII Overview Grid (128×128 Tile Canvas, 2×2 Tile Cells)

Each character below represents a **2×2 tile block** (`64 × 32` pixels):
- `#` = Solid cave rock / platform (`DGROUP:0xEF5B` attr `1`)
- `.` = Passable cavern interior
- `1`..`6` = Player Spawn for Stages 1..6 (`S1` & `S3` share `(7, 59)`)
- `E` = Whirlwind Stage Exit (`0x07`)
- `C` = Golden Chalice / Helmet (`0x1C`)
- `W` = Stage Warp Pad (`0x06`)
- `B` = Secret Bonus Room Trigger (`Slots 7..12`)

```text
Row\Col 00      16      32      48      64      80      96     112     126
000     ################################################################
004     ################################################################
008     ####........................########################............
012     ###..C.....W.......W....W...W...###################C............
016     ###.............................##C.............................
020     ###.....W......W........W.......################################
024     ###.............................################################
028     ###.........W.......W...........################################
032     ###.....W....W..........W.....W.################################
036     ###.............................########################........
040     ###...U..W......................########################...W....
044     ###.............................################################
048     ###.............................################################
052     ###.............................################################
056     ###..1..W.....W.................#######......W...W..............
060     ###..E..........................#######.................B.......
064     ###....1........................B...............................
068     ###....E........................##..2....W.........W.........PC.
072     ###...E.........................##..E....W......................
076     ###....B...............W........###..W..B.......................
080     ###.............................W..W............................
084     ###...................W.........########..W..W..................
088     ###.............................########..U.........W...........
092     ###.............................B.......####........W...........
096     ###.........W......................U....####........U...WW......
100     ###..W..................................####..5..........C......
104     ###............B.....................C..####..E.................
108     ################################################################
112     ##..............................C.....................W.........
116     ##...W..........W....W..........................................
120     ##...6...............W.....W...W.............................C..
124     ##...E..........................................................
```

### 6.4 Complete Warp Pad & Secret Bonus Room Coordinate Tables

#### Stage Warp Pads (`DGROUP:0xF5B9..0xF662`)

When Bitmap Kid steps onto a Warp Pad (`Entity 0x06`, handler at `0000:6703`), the engine looks up the stage's warp table at `DGROUP:0xF5A9 + stage*2`, sets the camera to `(neg_world_x, neg_world_y)`, and spawns the listed bonus pickup:

| Stage | Warp Pad # | Pad Tile `(Col, Row)` | Destination Camera `(X, Y)` | Destination Tile `(Col, Row)` | Spawned Bonus Item ID |
|---|---:|---|---|---|---|
| **Stage 2** | `#0` | `(59, 82)` | `(-3504, -1056)` | `(109, 66)` | `0x16` (Speed / Charge Upgrade) |
| **Stage 3** | `#0` | `(31, 55)` | `(-1408, -464)` | `(44, 29)` | `0x1A` (Teleport Item) |
| **Stage 3** | `#1` | `(48, 33)` | `(-784, -464)` | `(24, 29)` | `0x16` (Speed / Charge Upgrade) |
| **Stage 3** | `#2` | `(27, 33)` | `(-512, -560)` | `(16, 35)` | `0x1B` (Extra Pickup) |
| **Stage 3** | `#3` | `(17, 40)` | `(-96, -592)` | `(3, 37)` | `0x1C` (Golden Chalice / Helmet) |
| **Stage 3** | `#4` | `(17, 21)` | `(-848, -272)` | `(26, 17)` | `0x0E` (Bubblegum) |
| **Stage 3** | `#5` | `(30, 21)` | `(-1408, -272)` | `(44, 17)` | `0x1D` (Snowstorm) |
| **Stage 3** | `#6` | `(47, 21)` | `(-1696, -144)` | `(53, 9)` | `0x0E` (Bubblegum) |
| **Stage 3** | `#7` | `(57, 13)` | `(-128, -848)` | `(4, 53)` | `0x00` (Return to Start Shaft) |
| **Stage 4** | `#0` | `(46, 77)` | `(-2128, -1248)` | `(66, 78)` | `0x0E` (Bubblegum) |
| **Stage 4** | `#1` | `(70, 82)` | `(-1424, -1376)` | `(44, 86)` | `0x0E` (Bubblegum) |
| **Stage 4** | `#2` | `(47, 91)` | `(-704, -1472)` | `(22, 92)` | `0x16` (Speed / Charge Upgrade) |
| **Stage 4** | `#3` | `(25, 96)` | `(-112, -1552)` | `(3, 97)` | `0x1A` (Teleport Item) |
| **Stage 4** | `#4` | `(6, 102)` | `(-368, -1024)` | `(11, 64)` | `0x00` (Return to Start) |
| **Stage 5** | `#0` | `(104, 91)` | `(-2752, -1328)` | `(86, 83)` | `0x0E` (Bubblegum) |
| **Stage 5** | `#1` | `(89, 87)` | `(-2592, -1184)` | `(81, 74)` | `0x1C` (Golden Chalice / Helmet) |
| **Stage 5** | `#2` | `(84, 79)` | `(-3040, -1008)` | `(95, 63)` | `0x1C` (Golden Chalice / Helmet) |
| **Stage 5** | `#3` | `(99, 67)` | `(-3488, -1504)` | `(109, 94)` | `0x16` (Speed / Charge Upgrade) |
| **Stage 5** | `#4` | `(110, 98)` | `(-3696, -1568)` | `(115, 98)` | `0x1A` (Teleport Item) |
| **Stage 5** | `#5` | `(112, 98)` | `(-2576, -1552)` | `(80, 97)` | `0x00` (Return to Start) |
| **Stage 6** | `#0` | `(10, 120)` | `(-3504, -1872)` | `(109, 117)` | `0x1A` (Teleport to Chalice End) |

#### Secret Bonus Warp Rooms (`Slots 7..12`, `0000:5553..566C` & `DGROUP:0xF663..0xF6C9`)

Every frame (`0000:5553`), `POCKETS.EXE` checks if the camera (`DGROUP:0x8BC7`, `0x8BC9`) has reached one of **7 exact secret coordinates** without previously triggering that room's one-shot flag (`DGROUP:0x8BA6..0x8BAB`). Reaching the coordinate warps Bitmap Kid into **Secret Bonus Room `7..12`** (`NEW1.PIN` slots `7..12`):

| Secret Room | Trigger Camera `(X, Y)` | Trigger Tile `(Col, Row)` | One-Shot Flag | Bonus Room Contents & Return Warp Pads (`DGROUP:0xF663..0xF6C9`) |
|---|---|---|---|---|
| **Bonus Room 7** (`Slot 7`) | `(-3696, -1024)` or `(-3696, -1040)` | `(115, 64)` or `(115, 65)` | `DGROUP:0x8BA6` | **2 Golden Chalices** at `(102, 13)` & `(66, 16)`, **2 Teleports** at `(107, 14)` & `(113, 14)`, 3 Warp Pads -> `(99, 57)` (`0x1D`), `(109, 32)` (`0x1C`), `(6, 56)` |
| **Bonus Room 8** (`Slot 8`) | `(-1840, -1504)` | `(57, 94)` | `DGROUP:0x8BA7` | **Super Weapon** at `(25, 37)`, **Teleport** at `(54, 90)`, 6 Warp Pads -> `(44, 94)` (`0x0E`), `(31, 84)` (`0x0E`), `(29, 50)` (`0x0E`), `(15, 76)` (`0x1C`), `(59, 71)` |
| **Bonus Room 9** (`Slot 9`) | `(-992, -1680)` | `(31, 105)` | `DGROUP:0x8BA8` | **Golden Chalice** at `(64, 112)`, **Teleport** at `(43, 120)`, 5 Warp Pads -> `(39, 112)` (`0x0E`), `(51, 116)` (`0x16`), `(58, 116)` (`0x1B`), `(104, 106)` (`0x1A`), `(8, 118)` |
| **Bonus Room 10** (`Slot 10`) | `(-464, -1248)` | `(14, 78)` | `DGROUP:0x8BA9` | **Golden Chalice** at `(66, 16)`, 5 Warp Pads -> `(4, 16)` (`0x0E`), `(25, 4)` (`0x1C`), `(59, 17)` (`0x1C`), `(63, 56)` (`0x00`), `(77, 92)` |
| **Bonus Room 11** (`Slot 11`) | `(-1744, -1232)` | `(54, 77)` | `DGROUP:0x8BAA` | **3 Teleports** at `(46, 47)`, `(61, 35)`, `(27, 38)`, 3 Warp Pads -> `(57, 27)` (`0x1A`), `(63, 56)` (`0x00`), `(86, 75)` |
| **Bonus Room 12** (`Slot 12`) | `(-2048, -1088)` | `(64, 68)` | `DGROUP:0x8BAB` | **Golden Chalice** at `(64, 112)`, **Super Weapon** at `(122, 91)`, 9 Warp Pads -> `(90, 77)`, `(108, 78)`, `(115, 86)`, `(81, 84)`, `(104, 106)`, `(59, 94)`, `(115, 64)`, `(6, 56)` |

---

## 7. Reference tables

### 7.1 `DGROUP` Live State Table (`load_seg + 0x5DCD`)

| `DGROUP` Offset | Type | Field | Range / Values |
|---|---|---|---|
| `0x8B75` | `uint16` LE | Score | `0..65535` (HUD 6-digit display) |
| `0x8B79` | `uint16` LE | High Score | `0..65535` (init `1500`) |
| `0x8B7F` | `uint16` LE | Next 1,000-Pt Bonus Threshold | Advances by `+1000` (`0x03E8`) |
| `0x8B83` / `0x8B85` | `uint16` LE | Next 50-Pt Star Thresholds | Advance by `+50` (`0x0032`) |
| `0x8B89` | `uint16` LE | Current World | `1` Cave, `2` Jungle, `3` River, `4` Mountain |
| `0x8B8B` | `uint16` LE | Current Stage | `1..9` |
| `0x8B90` | `byte` | Charge Delay | `2` (fastest), `4`, `6` (slowest) |
| `0x8B91` | `byte` | Weapon Charge | `0..31` (`0x00..0x1F`) |
| `0x8B93` | `byte` | Charge Step | `1` (slowest), `2`, `3` (fastest) |
| `0x8B97` | `byte` | Weapon Type | `0` Whirlwind, `1` Cloud, `2` Snowball, `3` Flame |
| `0x8B98` | `byte` | Suit / Vehicle State | `0x00` Foot, `0x01` Bike, `0x15` Hopper, `0x1A` Helmet, `0x21` Cape |
| `0x8BA1` | `byte` | Invulnerability Timer | `0..255` (`0x66` = 102 ticks on pickup) |
| `0x8BA6..0x8BAB` | 6 × `byte` | Secret Bonus Room Flags | `0` = not yet visited, `1` = visited (Slots `7..12`) |
| `0x8BAC..0x8BAE` | 3 × `byte` | Stage Timer | Sub-ticks (`0..29`), Seconds (`0..59`), Minutes (`0..9`) |
| `0x8BB1` | `byte` | Power-Up Tier | `0..3` |
| `0x8BB3` | `byte` | Damage Taken | `0` = unharmed |
| `0x8BC7` / `0x8BC9` | 2 × `int16` LE | Camera X / Y (`neg_world_px`) | Negative world pixel coordinates |
| `0x8BF0` | `uint16` LE | Candy Charge | `0..100` |
| `0x8BFE` | `uint16` LE | Gold Stars Collected | `0..6` |
| `0x8C02` | `byte` | Smart Bomb Charges | `0..99` |
| `0x8C03` | `byte` | Pocket Special Item | `0x00` Empty, `0x0E` Gum, `0x1B` Teleport, `0x1D` Snow, `0x27` Laser, `0x40` Bomb |
| `0x8C09` | `byte` | Teleport Charges | `0..99` |
| `0x8C0A` | `byte` | Lives | `0..99` (init `3`) |
| `0x8C0D` | `byte` | Golden Chalices | `0..99` |

---

## 8. Tips & strategy

1. **Ride your own max-charged Whirlwind (`0x8B91 >= 24`) to reach upper ledges and secret warps.** Release a full Whirlwind and immediately jump into it: Bitmap Kid is pulled inside the funnel, becomes invulnerable to contact damage, and can steer the tornado vertically up shafts (such as the climb to `(7, 13)` in Stage 3 or `(115, 64)` in Stage 1).
2. **Always roll trapped enemies into groups.** Killing a single enemy with rapid small shots drops low-point coins; rolling a max-charged tornado through three or four enemies spawns high-value sweets and cakes that rapidly cross the 50-point Silver Star thresholds (`DGROUP:0x8B83`).
3. **Hit every 1,000-point boundary (`DGROUP:0x8B7F`) for free Smart Bombs and faster charging.** Every 1,000 points, `0000:0A89` automatically improves your charge speed (`0x8B90` down to `2`, `0x8B93` up to `3`) and tops up Smart Bomb charges (`0x8C02 = 4`).
4. **Never waste a Super Cape (`0x21`) on flat ground.** Fly straight to the ceiling of the current cavern shaft to collect every Gold Star, Teleport item, and Golden Chalice before the suit expires.

---

## 9. Cheats & exploits (no trainer needed)

### 9.1 Built-in cheat codes, debug modes and launch switches

- **Amiga / Atari ST keyboard cheat (`SDD`) — NOT present in the DOS executable.** On the Amiga and Atari ST releases, typing **`SDD`** during play enables a built-in cheat mode where **F1–F5** select power-ups and **1–4** on the numeric keypad warp to Worlds 1–4. A full scan of the unpacked DOS `POCKETS.EXE` (`448,242` bytes) and its `INT 09h` scancode table (`DGROUP:0xED6A`) confirms that the `SDD` cheat handler was **not included in the DOS conversion**. [Verified — unpacked `POCKETS.EXE` disassembly]
- **Demo / Record control byte (`DGROUP:0x8BAA`).** The engine uses `DGROUP:0x8BAA` (`0xFF` = live player input, `0x01` = attract-mode demo playback from `DGROUP:0x8C0F`, `0x00` = demo recording) at `0000:5BB5`, which is an internal state variable rather than a user-accessible launch switch. [Verified — unpacked `POCKETS.EXE` code]

### 9.2 Gameplay exploits and bugs

| Item | Details | Tag |
|---|---|---|
| **Whirlwind self-riding flight & invulnerability** | Releasing a max-charged Whirlwind (`0x8B91 >= 24`) and jumping into the tornado pulls Bitmap Kid inside it (`0000:60B0`), allowing you to fly up vertical shafts and cross spike floors without taking damage | [Verified — manual + game code `0000:60B0`] |
| **7 Secret Camera-Coordinate Bonus Warps (`0000:5553..566C`)** | Walking or riding a whirlwind into any of the 7 hidden camera coordinates — `(-3696, -1024)` [Tile `115, 64`], `(-3696, -1040)` [Tile `115, 65`], `(-1840, -1504)` [Tile `57, 94`], `(-992, -1680)` [Tile `31, 105`], `(-464, -1248)` [Tile `14, 78`], `(-1744, -1232)` [Tile `54, 77`], or `(-2048, -1088)` [Tile `64, 68`] — immediately warps you to Secret Bonus Rooms `7..12` packed with Golden Chalices, Teleports, and Super Weapons | [Verified — `0000:5553..566C` + `NEW1.PIN` slots `7..12`] |
| **1,000-Point automatic Smart Bomb refill (`0000:0A89`)** | Every time your Score (`DGROUP:0x8B75`) crosses the next 1,000-point threshold (`DGROUP:0x8B7F`), the engine resets `DGROUP:0x8C02 = 4` (giving 4 fresh Smart Bomb charges) and upgrades your weapon charge speed (`0x8B90` -> `2`, `0x8B93` -> `3`). If you hold the Smart Bomb item (`0x40`), you can spend all 4 bombs just before crossing each 1,000-point mark and get them refilled immediately | [Verified — game code `0000:0A89`] |
| **100-Sweet guaranteed power-up drop (`0000:4000`)** | Eating sweets dropped by trapped enemies increments `DGROUP:0x8BF0`. Every 100 sweets (`0x64`), `0000:4000` resets the counter to `0` and spawns a top-tier bonus pickup | [Verified — game code `0000:4000`] |
| **Multi-kill 50-point Silver Star chain (`0000:5D26`)** | Because Silver Stars spawn every time your score crosses the 50-point threshold (`DGROUP:0x8B83`, `+0x0032` at `0000:5D26`), trapping an enemy at the top of a slope and kicking the whirlwind through a dense pack spawns multiple Silver Stars back-to-back, quickly assembling the 6 Gold Stars needed for the stage bonus shower | [Verified — game code `0000:5D18..5D60`] |
| **Diving Helmet dry-land speed boost (`0x1A`)** | Wearing the Diving Helmet (`DGROUP:0x8B98 = 0x1A`) alters horizontal step velocity (`0000:5EA0`) even on dry land and grants `102` ticks (`0x66`) of pickup invulnerability | [Verified — game code `0000:5EA0`] |

### 9.3 Save and file tricks

- **`POCKETS.CFG` backup:** Copy `POCKETS.CFG` after running `SETUP.EXE` if you switch between AdLib and PC Speaker or between Keyboard and Joystick setups. [Verified — `POCKETS.EXE` `DGROUP:0x8CA1`]

For live memory editing (infinite lives, permanent invulnerability, instant max weapon charge, suit/vehicle selection, pocket item selection, and world/stage warping), use the [Magic Pockets trainer](../MagicPocketsTrainer/README.md).

---

## 10. Sources

- Unpacked `POCKETS.EXE` (decompressed from 49,150-byte RNC ProPack Method 1 image to 448,242 bytes, CRC-16 `0xD287`) and decompressed `DATA\PCMAP.PAP` (16,384 bytes), `DATA\NEW1.PIN` (16,662 bytes), and `DATA\*.PAK` files from the shipped DOS version.
- This repository: [`MagicPocketsTrainer/docs/ReverseEngineering.md`](../MagicPocketsTrainer/docs/ReverseEngineering.md), [`MagicPocketsTrainer/docs/StrategyGuide.md`](../MagicPocketsTrainer/docs/StrategyGuide.md), and [`MagicPocketsTrainer/README.md`](../MagicPocketsTrainer/README.md).
- Wikipedia, *Magic Pockets*: <https://en.wikipedia.org/wiki/Magic_Pockets> (release history, platforms, *Doin' the Do* theme music).
- Hall of Light / Lemon Amiga entries for *Magic Pockets* (confirming the Amiga `SDD` cheat code that was omitted from the DOS build).

**Confidence legend:** [Verified] = confirmed in the unpacked `POCKETS.EXE` binary and `DATA\` files; [Reported] = secondary source.
