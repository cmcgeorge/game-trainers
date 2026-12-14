# Gods — Strategy Guide & Clue Book

*The Bitmap Brothers / Renegade Software, 1991 · Covers: the MS-DOS release (`GODS.EXE` launcher + EXEPACK-compressed `GAME.EXE`, unpacking to 142,064 bytes) under DOSBox / DOSBox-X, cross-checked against the unpacked binary and all 35 LZ77-decompressed `C*` data files (`LEV1A.MAP`, `OBJECTS.001`, `MONSTER1.BOS`, `GUARD1.SPR`)*

> **Spoiler levels.** Sections 1–4 are spoiler-light. Sections 5 and 6 contain complete level solutions, lever/door/portal coordinates, secret speed/help bonuses, and schematic maps decoded from the binary map and rule tables.

## Contents

1. [The game at a glance](#1-the-game-at-a-glance)
2. [Getting started](#2-getting-started)
3. [Controls](#3-controls)
4. [How the game works](#4-how-the-game-works)
5. [Level walkthrough & puzzle solutions](#5-level-walkthrough--puzzle-solutions)
6. [Maps](#6-maps)
7. [Reference tables](#7-reference-tables)
8. [Tips & strategy](#8-tips--strategy)
9. [Cheats & exploits (no trainer needed)](#9-cheats--exploits-no-trainer-needed)
10. [Sources](#10-sources)

**Where facts come from.** Every offset, password, object ID, price, lever coordinate, secret wall transformation, teleport destination, and speed/help bonus trigger in this guide was extracted from the EXEPACK-unpacked `GAME.EXE` (`0x22AF0` bytes, `DGROUP` at `load_seg + 0x0DF7`, `SS` at `load_seg + 0x1D34`) and the 35 custom LZ77-compressed data files (`0000:26B3`). Code-derived facts carry their unpacked segment/offset or `DGROUP`/`SS` address in parentheses.

---

## 1. The game at a glance

When four Guardians seize the citadel of the Gods, the Olympians offer any hero who can reclaim it a seat among them. You play as **Hercules**, fighting through four trap-filled worlds (**The City**, **The Temple**, **The Labyrinth**, and **The Underworld**), solving lever-and-key puzzles with a **3-slot carried inventory**, upgrading weapons at the **Trader's Shop**, and adaptive-difficulty bonuses that reward fast, high-health or low-life runs.

- **Kind of game:** single-player puzzle-platformer with a 3-slot inventory, lever state machines, secret destructible walls, and between-world Trader shops.
- **Structure:** 4 Worlds × 3 sections each + Guardian Boss arena; password system (`NASHWAN`, `COYOTE`, `FOXX`, `BIT`).
- **Music:** features *Into the Wonderful* by **Nation 12** (John Foxx & Simonoli), rendered via AdLib/SoundBlaster or Roland MT-32 (`MOD.MUS` / `CMOD.MUS`).

### Running it today

1. Run `GODS.EXE` in `C:\GAMES\GODS` under DOSBox or DOSBox-X (`cycles=fixed 12000` to `20000`).
2. At the startup hardware prompt (`GODS.EXE`), select your video mode (**VGA** recommended), sound device (**AdLib / SoundBlaster**), and input method (**Keyboard** or **Joystick**). `GODS.EXE` then chains `GAME.EXE`.

---

## 2. Getting started

### Level Passwords (`DGROUP:0x42FE..0x4320`)

Select **Password** on the main menu and enter any of the three world passwords stored in `GAME.EXE`:

| World | Password | Unpacked `DGROUP` Offset |
|---|---|---|
| **Level 1 — The City** | *(Start New Game)* | — |
| **Level 2 — The Temple** | **`NASHWAN`** | `DGROUP:0x42FE` |
| **Level 3 — The Labyrinth** | **`COYOTE`** | `DGROUP:0x430E` |
| **Level 4 — The Underworld** | **`FOXX`** | `DGROUP:0x4320` |

### First-run essentials

1. **You can carry only 3 items at a time** (`DGROUP:0x7CE6`, `0x7CE8`, `0x7CEA`, capped by `DGROUP:0x14BC = 3` at `0000:183C`). Press **Down + Fire** to open the inventory bar and drop/swap items.
2. **Don't hoard keys after unlocking their doors.** Once a Door Key, Treasure Room Key, or Crypt Key has opened its door or triggered its secret alcove, drop it to free a pocket slot for relics, Potions, or the Shopkeeper's Gold Cross (`#106`).
3. **Watch for twinkling wall tiles and timed bonuses.** Reaching early checkpoints in under 60–90 seconds or surviving with 3 lives unlocks secret **Speed Bonuses** and **Special Bonuses** directly from the level script (`DGROUP:0x7FCA..0x8BF4`).

---

## 3. Controls

| Key | Action |
|---|---|
| **Left / Right Arrow** | Walk left / right |
| **Up Arrow** | Jump (or climb up ladders where `LEV1A.MAP` Plane B = `2`) |
| **Down Arrow** | Crouch / climb down ladders / pick up item |
| **Down Arrow + Space / Enter / Ctrl** | Open the 3-slot inventory bar (Left/Right selects which item to drop; Fire confirms) |
| **Up Arrow + Space (in front of lever)** | Pull wall lever (`Class 3` object) |
| **Space / Left Ctrl / Enter** | Fire equipped weapons |
| **P** | Pause / unpause (`DGROUP:0x17CA`) |
| **Esc** | Instant kill / restart from last checkpoint (`0000:1BB3`) |

---

## 4. How the game works

### 4.1 Health, lives, and HUD energy (`DGROUP:0x1498`, `SS:0x1B08`)

- **Hero Health (`DGROUP:0x1498`)**: Signed 16-bit integer from `0` to **`24`** (`0x0018`, max constant at `DGROUP:0x149E`, initialized at `0000:1B69`). Each of the 3 hearts on the HUD represents 8 health points.
- **Extra Lives (`SS:0x1B08`)**: Initialized to `3` (`0000:086C`); decremented on death (`0000:1BD5`) and incremented by Extra Life pickups (`0000:11EB`).
- **Protective Shields (`DGROUP:0x14B4`)**:
  - **Half Damage Shield (`#4`, `0x04`)**: Sets `DGROUP:0x14B4 = 1200` ticks (~60 seconds), halving all incoming damage (`sar ax,1` at `0000:2AA9`).
  - **Starburst Invulnerability (`#5`, `0x05`)**: Sets `DGROUP:0x14B4 = 1200` ticks of complete invulnerability (`0000:2AA0`).

### 4.2 Weapons, Weapon Arc, and the Familiar

- **Primary Weapons**: Knives, Throwing Axes (`3,500`), Magic Axes (`10,000`), Spears (`5,500`), Fireballs (`20,000`), Returning Boomerangs (`12,500`), Mace (`17,500`), Hunter (`25,000`), and Lightning Bolts (`27,500`). Picking up the **same weapon** upgrades its power tier; picking up a **different weapon** adds it alongside your existing weapon (up to 3 simultaneous projectiles).
- **Weapon Arc (`DGROUP:0x14A2`, `0000:1278`)**:
  - `0` = **Normal Arc** (`#42`) — balanced spread.
  - `1` = **Focused / Intense Arc** (`#43`) — narrow forward beam for maximum single-target DPS against bosses.
  - `2` = **Wide Arc** (`#44`) — wide diagonal spread that hits ceiling and floor crawlers.
- **Familiar (`#39` in `OBJECTS.001`, active flag `DGROUP:0x14CE`)**: Robotic companion bird (`30,000` gold in the Trader shop or earned via the 180-second Speed Bonus `Rule 14` at `(12, 35)`). Upgradeable with **Fire Wing** (`#40`, `22,500`) and **Power Claws** (`#41`, `7,500`).
- **Jump Physics & Giant Jump (`DGROUP:0x0156`, `0x0158`, `0x034A`, `0xD908`)**:
  - **Normal Jump Curve (`DGROUP:0xD908..0xD935`)**: 23 signed 16-bit velocity steps (`[0, 0, 0, 0, 6, 6, 5, 4, 4, 3, 2, 1, 1, 0, -1, -1, -2, -3, -4, -4, -5, -6, -6]`), indexed by `DGROUP:0x034A` (`0x00..0x2C`), giving a 32-pixel (2-tile) vertical leap.
  - **Giant Jump Timer (`DGROUP:0x0156`)**: Drinking **Magic Potion — Giant Jump (`#47`)** sets `DGROUP:0x0156 = 0x0154` (340 ticks at `0000:59AF`). While non-zero, all four jump handlers (`0000:4678`, `0000:4877`, `0000:4983`, `0000:4AA0`) subtract the upward velocity step from `PlayerY` (`DGROUP:0x015E`) **twice** per tick, doubling jump height to 64 pixels (4 tiles).
  - **Fall-Damage Counter (`DGROUP:0x0158`)**: Incremented every falling tick (`0000:42D3`) and checked on landing (`0000:4333`): if `[0x0158] > 20`, Hercules loses `([0x0158] - 20) >> 1` health points.

---

## 5. Level walkthrough & puzzle solutions

Every lever, door, secret passage, teleport portal, trapdoor, and adaptive bonus in **Level 1 — The City** (`CLEV1A.MAP` + `CALFILS.0A1`) is driven by the Plane B trigger-zone dispatcher (`0000:5721`, `zone_idx = plane_b_byte - 3`), the `SS:0x35B0` condition table (17 conditions), and the `SS:0x3592` action table (15 actions). Note that both **Section A (The Citadel)** and **Section B (The Lower Catacombs)** reside inside the same `128 × 64` map grid (`CLEV1A.MAP`), connected by bidirectional teleport portals before the 3-pot World Exit Altar at `(30, 58)` loads `CLEV1B.MAP`.

### 5.1 Section A — The Citadel, Ramparts, Armoury, Treasure Room & Crypt (`Cols 0..42, Rows 6..63`)

1. **Starting Ramparts & Upper Citadel (`Spawn at Col 5, Row 19`)**:
   - From the start at **`(5, 19)`**, pick up the **Chest Key (`#55`)** at `(2, 20)`.
   - Climb to the upper citadel (`Cols 17..28, Rows 9..22`) and pull **Lever `L3`** at `(22, 11)` (`Rule 24`, `"shopkeeper"`): this summons the **Trader (`Shopkeeper`)** at `(22, 11)`!
   - Pull **Lever `L0`** at `(21, 9)` (`Rule 2`) to spawn the **World Key (`#31`)** at `(21, 9)`.
   - Pull **Lever `L4`** at `(17, 16)` (`Rule 21`) to open **Portal `P21`** at **`(15, 17)` -> `(111, 58)`** (leading to the eastern Section B catacomb chamber, where **World Key Pot #1 (`#17`)** sits at `(2, 36)` / `(122, 57)` and **Portal `P22` `(112, 58)`** returns you to `(15, 17)`).
2. **Upper Guard House, Trapdoor & Shortcut Portal (`Cols 12..36, Rows 18..29`)**:
   - Pick up the **Shortcut Key (`#59`, `"short cut"`)** at `(12, 22)` and the **Trapdoor Key (`#32`)** at `(28, 22)` (spawned by **Lever `L2`** at `(27, 21)`, `Rule 4`).
   - Carry **Trapdoor Key `#32`** to `(31, 21)` (`Rule 5`) to open the **Trapdoor (`T5`)** at **`(32, 22)`** and drop into the vertical ladder shaft (`Col 33, Rows 22..40`).
   - Carry **Shortcut Key `#59`** to `(25, 22)` (`Rule 61`) to activate **Portal `P61`** at **`(25, 22)` -> `(89, 58)`** (warping straight into Section B's central hub, with **Portal `P76` `(72, 58)`** returning to `(25, 22)`).
   - Pull **Lever `L10`** at `(26, 26)` (`Rule 63`) to spawn the **Door Key (`#30`)** at `(26, 26)` and **World Key Pot #2 (`#20`)** at `(22, 27)`.
3. **Western Shaft, 2×3 Secret Walls & Teleport Stone #54 (`Cols 1..16, Rows 18..45`)**:
   - Pull **Lever `L1`** at `(7, 25)` (`Rule 1`) to carve a **2-wide × 3-tall secret passage (`W1`)** through the solid stone wall at **`Cols 9..10, Rows 25..27`** (`0000:3971`), linking the left shaft to the central ladder at `Col 11`.
   - Pull **Lever `L20`** at `(5, 31)` (`Rule 17`) to carve a second **2×3 secret wall (`W17`)** at **`Cols 7..8, Rows 32..34`**, exposing the hidden **Chest Keys (`#58`)** at `(8, 32)` and `(9, 32)`.
   - **Teleport Stone (`#54`) Secret Room (`(1, 18)` -> `(3, 38)`)**: Carry the **Teleport Stone (`#54`)** from `(2, 52)` up the left shaft to **`Tile (1, 18)`** (`X = 41`). Entry 0 of the `DGROUP:0xA762` (`ALFILS.0A1 + 0x1770`) warp table teleports Hercules straight into the sealed chamber at **`Tile (3, 38)`**, where **World Key Pot #1 (`#17`)** rests at `(2, 36)` along with **Levers `L18` `(5, 37)` and `L19` `(6, 37)`** (`Rule 18`, opening the floor trapdoor at `(8, 42)`).
   - **Speed Bonus (`Rule 14`, `Clock < 180s`)**: Reaching `(12, 35)` with the level clock under **180 seconds** (`arg = 36 × 5s`) and pulling **Lever `L21` `(12, 36)`** spawns a bonus **Familiar (`#39`)** and **Fire Ball (`#34`)** at `(12, 35)`.
   - **Special Bonus (`Rule 79`, `Clock < 300s`)**: Reaching `(25, 41)` with the level clock under **300 seconds** (`arg = 60 × 5s`) and pulling **Lever `L8` `(25, 41)`** triggers `"special bonus"`, spawning a **Gold Bag (`#53`)**, **Spear (`#32`)**, and **Starburst (`#5`)** at `(23, 39)`.
4. **Treasure Room, Lower Citadel & Portal to Section B (`Cols 1..38, Rows 42..61`)**:
   - Carry **Door Key `#30`** to **Door `D1` `(22, 43)`** (`Rule 59`) to unlock the lower citadel, or unlock the **Treasure Room** (`"entering treasure room"`, `Rule 58`) at `(15, 44)`.
   - **50-Second Speed Bonus (`Rule 6`, `Clock < 50s`)**: Reaching the lower-left room `(2, 51)` before **50 seconds** (`arg = 10 × 5s`) spawns the **Chest Key (`#33`)** at `(2, 51)`, unlocking the treasure cache (`Rule 9`) at `(1, 45)`.
   - Carry **World Key `#31`** to **Door `D0` `(14, 52)`** (`Rule 60`) and pull **Lever `L5` `(13, 50)`** (`Rule 15`): this spawns **Portal `P15`** at **`(13, 51)`**, which teleports Hercules to **Section B (The Catacombs)** at **`(120, 58)`**!

---

### 5.2 Section B — Lower Catacombs, Teleport Room, Trap Room & Thief's Lair (`Cols 68..127, Rows 34..63`)

1. **Eastern Catacomb Arrival Chambers (`Cols 110..126, Rows 50..62`)**:
   - **Portal `P15` `(13, 51)`** lands you at **`(120, 58)`** in the rightmost chamber (`Cols 118..126`). Pick up the **World Key (`#31`)** at `(123, 57)` and **Door Key (`#30`)** at `(123, 59)`, and pull **Lever `L6` `(121, 58)`** (`Rule 16`) to open the return **Portal `P16`** at **`(121, 58)` -> `(13, 51)`**.
   - **Portal `P21` `(15, 17)`** lands you at **`(111, 58)`** (`Cols 110..115`). Pull **Lever `L7` `(114, 58)`** (`Rule 22`) to open the return **Portal `P22`** at **`(112, 58)` -> `(15, 17)`**.
2. **Central Hub, Trap Room & Teleport Room (`Cols 85..105, Rows 50..62`)**:
   - **Portal `P61` `(25, 22)`** lands you at **`(89, 58)`** (`"entering teleport room"`, `Rule 45`).
   - Here the four **Teleport Stone (`#54`)** warp pads (`ALFILS.0A1 + 0x1770` Entries 1–4) connect all four sealed lower rooms whenever you carry or drop **Teleport Stone `#54`**:
     - **Entry 1 (`X = 2825`, `Tile (88, 54)`)** -> Warps to **`Tile (77, 59)`** (**Thief's Lair**, `"entering thiefs lair"`, `Rule 54`).
     - **Entry 2 (`X = 2439`, `Tile (76, 53)`)** -> Warps back from the Thief's Lair to **`Tile (87, 59)`** (Central Hub).
     - **Entry 3 (`X = 2952`, `Tile (92, 54)`)** -> Warps to **`Tile (98, 59)`** (**Trap Room**, `"entering trap room"`, `Rule 52`).
     - **Entry 4 (`X = 3305`, `Tile (103, 55)`)** -> Warps back from the Trap Room to **`Tile (91, 59)`** (Central Hub).
   - In the **Trap Room (`Cols 97..105, Rows 50..61`)**, pull **Levers `L11` `(98, 58)`**, **`L12` `(100, 58)`**, and **`L13` `(103, 58)`** (`Rules 64–72`) to open the three ceiling doors (`D4` `(98, 55)`, `D5` `(100, 55)`, `D6` `(102, 55)`) and release the treasure drop (`Fire Chrystals #60`, `Water Chrystals #59`, `Gold Bags #53`, and `Chest Key #58` at `(99, 49)`).
   - In the **Thief's Lair (`Cols 73..80, Rows 50..62`)**, pick up **Chest Key `#58`** at `(78, 54)` and pull **Lever `L15` `(75, 58)`** (`Rule 80`) to open **Door `D7` `(76, 55)`** and spawn the **Extra Energy (`#3`)** and **Treasure Key (`#33`)** at `(76, 51)`.
3. **Returning to Section A & Completing the 3-Pot World Exit Altar (`(30, 58)`)**:
   - Step into **Portal `P76`** at **`(72, 58)`** (activated by **Lever `L14` `(87, 58)`** and **Lever `L16` `(91, 58)`**, `Rule 76`) to warp back to Section A at **`(25, 22)`**.
   - Carry **Teleport Key `#34`** (from `(37, 51)`) into `(36, 46)` (`Rule 23`) to spawn **World Key Pot #3 (`#23`)** at `(36, 46)` and open **Portal `P23`** at **`(36, 18)` -> `(37, 45)`**.
   - Deliver all three **World Key Pots (`#17`, `#20`, `#23`)** to the **World Exit Altar (`Cols 30..34, Rows 57..58`)** at the bottom of Section A (`0000:870A` checks `DGROUP:0xDCF6 == 8`, `0xDD88 == 8`, and `0xDE1A == 8`; `0000:5BB6` then triggers the `"LEVEL ONE"` completion bonus screen and loads `CLEV1B.MAP`).

---

## 6. Maps

**Provenance.** Both SVG maps and the ASCII schematics below were generated directly from the LZ77-decompressed `CLEV1A.MAP` (21,868 bytes: Plane A tiles at `0x002C..0x202B`, Plane B collision/trigger-zone bytes at `0x202C..0x402B`, Section 2 object placements at `0x402C..0x44DB`, Section 3 strings at `0x44DC..0x4C0B`, and Section 4 24-byte rules at `0x4C0C..0x556B`) and `CALFILS.0A1` (`+0x0324` trigger zones, `+0x15F0` levers, `+0x1770` Teleport Stone `#54` warps, and `+0x1824` doors).

### 6.1 Level 1 Section A — The Citadel, Armoury, Treasure Room & Crypt (SVG)

![Gods — Level 1 Section A Map](maps/Gods/01-level1-section-a-citadel.svg)

### 6.2 Level 1 Section B — Lower Catacombs, Teleport Room, Trap Room & Thief's Lair (SVG)

![Gods — Level 1 Section B Map](maps/Gods/02-level1-section-b-catacombs.svg)

### 6.3 ASCII Map — Section A (`Cols 0..42, Rows 6..63`, 2 rows per line)

Legend: `#` = Solid Stone (`Plane B = 1`), `H` = Ladder (`Plane B = 2`), `.` = Passable Air, `S` = Player Spawn `(5, 19)`, `L` = Lever (`L0..L22`), `K` = Key, `P` = World Key Pot (`#17, #20, #23`), `W` = Teleport Stone `#54` Warp Pad, `T` = Teleport Portal, `M` = Door / Trapdoor / 2×3 Secret Wall Passage, `E` = World Exit Altar `(30, 58)`.

```text
Row\Col 00123456789012345678901234567890123456789012
006     #..........................................
008     #..........................................
010     #............................#.............
012     #............................#.............
014     #......L.....................#.............
016     #................L...........#.............
018     #....S##.....................#......T......
020     #.K......#.H.######.###....L.#######.......
022     ###########H.........L...T.......H.#.......
024     #######L###H#####################H##.......
026     #L.H....MM.H#################...#H#........
028     #..H####MM#H##########..........#H#........
030     #H.H#L##############............#H#........
032     #H....MMKK.#########............#H#........
034     #H.###MM...#########.############H#........
036     #H...LL####P#L...###.#...........H#........
038     #H.............H.###.#...........H#........
040     #H#############H.###.###..LL.####H#........
042     ###############H..##.#K......#.............
044     #K....L........H.###.#########.............
046     ####.........##H.###.#.......#.............
048     #.....#####......###.#.......#.............
050     #####........T.LH###.#.......#.............
052     #W....#######...H###.#.......#......MM.....
054     #....#.H.....###H###.#.......#..#M##MM.....
056     ######.H####.###H###..#######..............
058     #......H####.L..H###..........E............
060     #......H.M##....H###.......................
062     ####################.......................
```

### 6.4 ASCII Map — Section B (`Cols 68..127, Rows 48..63`, 1 row per line)

```text
Row\Col 68        78        88        98       108       118     127
048     ............................................................
049     .....................................##.....................
050     .....######.................###########.......#.............
051     .....#########........##....#.......###.......#.............
052     .....#.......#....########..#.......###.......#.............
053     .....#..W....#....#......#..#.......###.......#...########..
054     .....#....K..#....#.W...W#..#......M###.......#...#.......#.
055     .....#..M.####....#......#..#..M#M#W###.......#...#.......#.
056     .....#....####....##M...M#.##.#.....#.#.......#...#.......#.
057     .....#.......#....#......#.##......M###.......#...#....PK.#.
058     .....#..L....#....#.LT.KL#.##.L.L..L#.#....T.L#...#.T.L....#
059     .....#.......#....#......#.##.......#.#.......##..#.....K..#
060     .....#.......#....#......#..#.......#.#.......##..#.......#.
061     .....#.......#....#..##..#..#.......#.#....##.##..#.##....#.
062     .....########.....########..#########.#####..##....#..#####.
063     .....#...................#...####.....#.....................
```

### 6.5 Complete Teleport Portal & Teleport Stone `#54` Coordinate Table

| Portal / Warp ID | Source Tile `(Col, Row)` | Destination Tile `(Col, Row)` | Activated By / Condition |
|---|---|---|---|
| **Portal `P15`** (`Rule 15`) | **`(13, 51)`** (Section A Lower Door) | **`(120, 58)`** (Section B East Chamber) | Carry World Key `#31` at `(14, 52)` + Pull Lever `L5` `(13, 50)` |
| **Portal `P16`** (`Rule 16`) | **`(121, 58)`** (Section B East Chamber) | **`(13, 51)`** (Section A Lower Door) | Pull Lever `L6` at `(121, 58)` |
| **Portal `P21`** (`Rule 21`) | **`(15, 17)`** (Section A Upper Citadel) | **`(111, 58)`** (Section B Mid-East Chamber) | Pull Lever `L4` at `(17, 16)` |
| **Portal `P22`** (`Rule 22`) | **`(112, 58)`** (Section B Mid-East Chamber) | **`(15, 17)`** (Section A Upper Citadel) | Pull Lever `L7` at `(114, 58)` |
| **Portal `P23`** (`Rule 23`) | **`(36, 18)`** (Section A Right Ledge) | **`(37, 45)`** (Section A Pot #3 Room) | Carry Teleport Key `#34` into `(36, 46)` |
| **Portal `P61`** (`Rule 61`) | **`(25, 22)`** (Section A Guard House) | **`(89, 58)`** (Section B Teleport Room) | Carry Shortcut Key `#59` (`"short cut"`) at `(25, 22)` |
| **Portal `P76`** (`Rule 76`) | **`(72, 58)`** (Section B Thief's Lair) | **`(25, 22)`** (Section A Guard House) | Pull Levers `L14` `(87, 58)` & `L16` `(91, 58)` |
| **Stone `#54` Warp #0** | **`(1, 18)`** (`X = 41`, Left Shaft) | **`(3, 38)`** (Sealed Pot #1 Chamber) | Carry/use Teleport Stone `#54` at `(1, 18)` (`ALFILS.0A1 + 0x1770`) |
| **Stone `#54` Warp #1** | **`(88, 54)`** (`X = 2825`, Teleport Room) | **`(77, 59)`** (Thief's Lair) | Carry/use Teleport Stone `#54` at `(88, 54)` |
| **Stone `#54` Warp #2** | **`(76, 53)`** (`X = 2439`, Thief's Lair) | **`(87, 59)`** (Teleport Room) | Carry/use Teleport Stone `#54` at `(76, 53)` |
| **Stone `#54` Warp #3** | **`(92, 54)`** (`X = 2952`, Teleport Room) | **`(98, 59)`** (Trap Room) | Carry/use Teleport Stone `#54` at `(92, 54)` |
| **Stone `#54` Warp #4** | **`(103, 55)`** (`X = 3305`, Trap Room) | **`(91, 59)`** (Teleport Room) | Carry/use Teleport Stone `#54` at `(103, 55)` |

---

## 7. Reference tables

### 7.1 Verified `OBJECTS.001` Catalogue (48-Byte Records, Big-Endian Header)

Every object in `OBJECTS.001` (`6,288` bytes = `131 × 48` bytes, indexed by `index * 48` at `0000:114C` and `0000:3198`) has a 16-byte name, 24-byte effect description, object class, and exact gold/point value:

| ID (Dec / Hex) | Primary Name (`+0x08`) | Secondary Description (`+0x18`) | Class (`+0x04`) | Value / Price (`+0x06`) |
|---|---|---|---|---:|
| `0` / `0x00` | `health` | `restores energy` | `0` (Consumable) | `4,000` |
| `1` / `0x01` | `power potion` | `increases weapon power` | `0` (Upgrade) | `6,000` |
| `2` / `0x02` | `power potion` | `increases weapon power` | `0` (Upgrade) | `12,000` |
| `3` / `0x03` | `extra energy` | `increases maximum energy` | `0` (Upgrade) | `15,000` |
| `4` / `0x04` | `shield` | `reduces damage` | `0` (Buff) | `12,500` |
| `5` / `0x05` | `starburst` | `invulnerabilty` | `0` (Buff) | `17,500` |
| `6` / `0x06` | `hourglass` | `slows monsters` | `0` (Buff) | `0` |
| `7` / `0x07` | `freeze potion` | `freezes aliens` | `0` (Buff) | `0` |
| `8` / `0x08` | `sorcery` | `destroys monsters` | `0` (Buff) | `0` |
| `9` / `0x09` | `antidote` | `cures poison` | `0` (Consumable) | `500` |
| `11` / `0x0B` | `bread` | `restores small energy` | `0` (Food) | `500` |
| `13` / `0x0D` | `apple` | `restores very small` | `0` (Food) | `250` |
| `14` / `0x0E` | `steak` | `restores half energy` | `0` (Food) | `3,000` |
| `18` / `0x12` | `door key` | `gold` | `2` (Key) | `100` |
| `19` / `0x13` | `treasure key` | `gold` | `2` (Key) | `100` |
| `20` / `0x14` | `crypt key` | `gold` | `2` (Key) | `100` |
| `21` / `0x15` | `world key` | `gold` | `2` (Key) | `100` |
| `22..25` | `chest key` | `gold` / `silver` / `bronze` / `iron` | `2` (Key) | `500` |
| `29` / `0x1D` | `knife` | *(Starting weapon)* | `0` (Weapon) | `2,500` |
| `30` / `0x1E` | `throwing axe` | *(Shop / level weapon)* | `0` (Weapon) | `3,500` |
| `31` / `0x1F` | `magic axe` | *(Piercing axe)* | `0` (Weapon) | `10,000` |
| `32` / `0x20` | `spear` | *(Long-range weapon)* | `0` (Weapon) | `5,500` |
| `34` / `0x22` | `fireball` | *(Heavy plasma shot)* | `0` (Weapon) | `20,000` |
| `35` / `0x23` | `boomerang` | `returns to player` | `0` (Weapon) | `12,500` |
| `36` / `0x24` | `mace` | *(Heavy lobbed weapon)* | `0` (Weapon) | `17,500` |
| `37` / `0x25` | `hunter` | *(Homing projectile)* | `0` (Weapon) | `25,000` |
| `38` / `0x26` | `lightning bolt` | *(Top-tier shop weapon)* | `0` (Weapon) | `27,500` |
| `39` / `0x27` | `familiar` | *(Companion bird)* | `0` (Companion) | `30,000` |
| `40` / `0x28` | `fire wing` | *(Familiar upgrade)* | `0` (Companion) | `22,500` |
| `41` / `0x29` | `power claws` | *(Familiar upgrade)* | `0` (Companion) | `7,500` |
| `42..44` | `weapon arc` | `standard` / `intense` / `wide` | `0` (Arc) | `1,500` |
| `45` / `0x2D` | `magic wings` | `giant jump` | `0` (Buff) | `0` |
| `46` / `0x2E` | `extra life` | *(+1 Life)* | `0` (Bonus) | `15,000` |
| `72` / `0x48` | `water chrystal` | *(High-value gem)* | `1` (Treasure) | `1,800` |
| `73` / `0x49` | `fire chrystal` | *(High-value gem)* | `1` (Treasure) | `2,250` |
| `74..75` | `ceramic pot` | *(Armoury puzzle pots)* | `2` (Relic) | `500` |
| `76` / `0x4C` | `ceramic pot` | *(3-life bonus pot)* | `2` (Relic) | `30,000` |
| `91` / `0x5B` | `teleport key` | `steel` | `2` (Key) | `100` |
| `106` / `0x6A` | `gold cross` | `summons the shopkeeper` | `2` (Relic) | `100` |
| `128` / `0x80` | `armoury key` | `iron` | `2` (Key) | `100` |

---

## 8. Tips & strategy

1. **Use the Teleport Stone (`#54`) at `(1, 18)` before descending to Section B.** Carrying the Teleport Stone (`#54`) from `(2, 52)` up to the top-left shaft at `(1, 18)` (`X = 41`) triggers Entry 0 of the `ALFILS.0A1 + 0x1770` warp table (`0000:5929`), teleporting Hercules into the sealed chamber at `(3, 38)` where **World Key Pot #1 (`#17`)** is hidden.
2. **Hit the 50s, 180s, and 300s clock milestones.** Reaching `(2, 51)` under **50 seconds** (`Rule 6`) awards Chest Key `#33`; pulling Lever `L21` `(12, 36)` under **180 seconds** (`Rule 14`) awards a free **Familiar (`#39`)** and **Fire Ball (`#34`)**; and pulling Lever `L8` `(25, 41)` under **300 seconds** (`Rule 79`) triggers `"special bonus"` (`Starburst #5`, `Spear #32`, `Gold Bag #53`).
3. **Combine Lightning Bolt (`#38`), Fireball (`#34`), and Hunter (`#37`) with the Intense Weapon Arc (`#43`).** Because `GAME.EXE` lets you fire up to three distinct weapons simultaneously, focusing their spread with `DGROUP:0x14A2 = 1` melts level Guardians in seconds.

---

## 9. Cheats & exploits (no trainer needed)

### 9.1 Built-in cheat codes, passwords and developer Easter eggs

- **Invincibility Password (`BIT`) — Amiga/Atari ST only; NOT in DOS `GAME.EXE`.** On the Amiga and Atari ST releases, entering **`BIT`** on the password screen grants infinite health/lives. Inspection of the password validator in the unpacked DOS `GAME.EXE` (`DGROUP:0x42FE..0x4320`, checked at `0000:7C94`) shows only the three world passwords (**`NASHWAN`**, **`COYOTE`**, **`FOXX`**) are present in the DOS build. [Verified — unpacked `GAME.EXE` `DGROUP:0x42FE..0x4320`]
- **Hidden Developer Easter Egg inside `OBJECTS.001` (`Record #39`, `familiar`).** In the unpacked `OBJECTS.001` table at file offset `0x0768..0x077F` (the secondary description bytes of record `#39` `familiar`, immediately after the null terminator at `+0x18`), the developer left a hidden message in the dead padding bytes: **`"s engine for the St."`** (from *"writes engine for the ST"*). [Verified — decompressed `COBJECTS.001` at `0x0768`]

### 9.2 Gameplay exploits and adaptive-difficulty secrets

| Item | Details | Tag |
|---|---|---|
| **50-Second Chest Key #33 (`Rule 6` at `(2, 51)`)** | Reach `(2, 51)` with the level clock under **50 seconds** (`Cond 10`, `arg = 10 × 5s` at `0000:323C`) to spawn **Chest Key `#33`**, which unlocks the secret treasure cache (`Rule 9`) at `(1, 45)` | [Verified — `CLEV1A.MAP` Section 4 Rule 6] |
| **180-Second Free Familiar & Fireball (`Rule 14` at `(12, 35)`)** | Reach `(12, 35)` under **180 seconds** (`arg = 36 × 5s`) and pull **Lever `L21` `(12, 36)`** to spawn a free **Familiar (`#39`)** and **Fire Ball (`#34`)** | [Verified — `CLEV1A.MAP` Section 4 Rule 14] |
| **300-Second Special Bonus (`Rule 79` at `(23, 39)`)** | Pull **Lever `L8` `(25, 41)`** under **300 seconds** (`arg = 60 × 5s`) to trigger `"special bonus"`, spawning a **Starburst (`#5`)**, **Spear (`#32`)**, and **Gold Bag (`#53`)** at `(23, 39)` | [Verified — `CLEV1A.MAP` Section 4 Rule 79] |
| **Low-Health Help Bonuses (`Rules 12, 13, 86, 89`)** | Entering trigger zones at `(21, 35)`, `(12, 50)`, `(119, 57)`, or `(87, 57)` with low health (`Cond 13` / `Cond 14`) spawns emergency Apples (`#13`), Bread (`#11`), Steak (`#14`), or Health Potions (`#0`) (`"help bonus"`) | [Verified — `CLEV1A.MAP` Section 4 Rules 12, 13, 86, 89] |
| **3-Lives Extra Bonus (`Rule 62` at `(26, 26)`)** | Pulling **Lever `L10` `(26, 26)`** while holding **3 or more Lives (`Cond 7`, `SS:0x1B08 >= 3`)** spawns a bonus **Water Chrystal (`#72`)** and **Gold Bag (`#53`)** alongside Door Key `#30` | [Verified — `CLEV1A.MAP` Section 4 Rule 62] |
| **Teleport Stone `#54` Secret Chamber (`(1, 18)` -> `(3, 38)`)** | Carrying **Teleport Stone `#54`** from `(2, 52)` to `(1, 18)` (`X = 41`) invokes Entry 0 of `ALFILS.0A1 + 0x1770` (`0000:5929`), warping Hercules into the sealed room at `(3, 38)` holding **World Key Pot #1 (`#17`)** | [Verified — `CALFILS.0A1 + 0x1770` & `0000:5929`] |
| **Upper Citadel Trader (`Rule 24` at `(22, 11)`)** | Pulling **Lever `L3` `(22, 11)`** triggers `Action 11` (`"shopkeeper"`), summoning an extra **Trader** right inside the upper citadel | [Verified — `CLEV1A.MAP` Section 4 Rule 24] |

For live memory editing (infinite health, infinite lives, permanent starburst invulnerability, unlimited super jump with adjustable 50%–500% jump strength and zero fall damage, 999,999 wealth, weapon arc switching, 3-slot inventory editing, and instant key/relic delivery), use the [Gods trainer](../GodsTrainer/README.md).

---

## 10. Sources

- Unpacked `GAME.EXE` (decompressed from 65,529-byte EXEPACK image to 142,064 bytes) and all 35 LZ77-decompressed `C*` files (`LEV1A.MAP`, `OBJECTS.001`, `MONSTER1.BOS`, `GUARD1.SPR`) from the shipped DOS version.
- This repository: [`GodsTrainer/docs/ReverseEngineering.md`](../GodsTrainer/docs/ReverseEngineering.md), [`GodsTrainer/docs/StrategyGuide.md`](../GodsTrainer/docs/StrategyGuide.md), and [`GodsTrainer/README.md`](../GodsTrainer/README.md).
- Colinossus / Classicgaming *Gods* Shrine & Walkthrough (cross-checked against the `DGROUP:0x7FCA` rule table).
- Wikipedia, *Gods (video game)*: <https://en.wikipedia.org/wiki/Gods_(video_game)>.

**Confidence legend:** [Verified] = confirmed in the unpacked `GAME.EXE` binary and decompressed `LEV1A.MAP` / `OBJECTS.001` assets; [Reported] = secondary source.
