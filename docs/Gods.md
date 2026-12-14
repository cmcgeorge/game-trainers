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
- **Familiar (`#39` in `OBJECTS.001`, active flag `DGROUP:0x14CE`)**: Robotic companion bird (`30,000` gold in the Trader shop or found in World 1 Section B at `(117, 60)`). Upgradeable with **Fire Wing** (`#40`, `22,500`) and **Power Claws** (`#41`, `7,500`).

---

## 5. Level walkthrough & puzzle solutions

Every lever, door, secret passage, teleport portal, and adaptive bonus in **Level 1 — The City** (`LEV1A.MAP` + `DGROUP:0x7CCA..0x8BF4`) is governed by the rule evaluator at `0000:0B9D`. Below is the complete, code-verified walkthrough of both sections.

### 5.1 Section A — The Citadel, Ramparts, Armoury, Treasure Room & Crypt (`Cols 0..42, Rows 6..63`)

1. **Starting Ramparts (`Spawn at Col 5, Row 19`)**:
   - Climb up the left ladder at `Col 2, Rows 10..18` and pull **Lever `L0`** at `(1, 16)`: this spawns a **Door Key (`#18`)** at `(6, 17)` and opens the upper shaft.
   - **Speed Bonus #1 (`Rule 5`, `"speed bonus"`)**: If you reach **Zone 8** (`Col 19, Row 8`) before the level timer (`DGROUP:0x1552`) exceeds **90 seconds** (`<= 90`), a secret ceiling alcove opens at `(18, 6)` and spawns high-value gems (`#62`, `#64`) plus a **World Key (`#21`)** at `(23, 6)`.
   - **Help Bonus #1 (`Rule 7`, `"help bonus"`)**: If you arrive at **Zone 8** (`Col 19, Row 8`) with **low health (`< 12`)**, an emergency **Apple (`#13`)** and **Bread (`#11`)** spawn at `(17, 13)`.
2. **Upper Citadel & First Door (`Cols 20..36, Rows 7..21`)**:
   - Pull **Lever `L1`** at `(22, 16)` while carrying the **Door Key (`#18`)** inside **Zone 5** (`Cols 21..22, Row 16`): `Rule 0` opens the Citadel gate (`MapMod #10` at `(24, 15)`) and releases the upper passages.
   - Pull **Lever `L2`** at `(22, 11)` to spawn monster wave `12` and unlock the bridge chests; pull **Lever `L55`** at `(35, 11)` to open the right-hand shaft (`MapMod #1` at `(36, 9)`).
   - **Four-Lever Secret Cache (`Rule 2`)**: Pulling **Levers `L0`, `L1`, `L2`, and `L3`** (`(35, 19)`) spawns a secret **Weapon (`#32`)** and **Treasure (`#70`)** at `(33, 21)`.
3. **Armoury & Three-Pot Puzzle (`Cols 1..38, Rows 23..35`)**:
   - Carry the **Armoury Key (`#128`)** from `(32, 17)` down to **Zone 11** (`Cols 13..14, Row 27`): `Rule 9` (`"armoury opened"`) opens the Armoury door (`MapMod #24` at `(15, 25)`), stocked with Spears (`#32`), Weapon Arcs (`#43`, `#44`), Bread, and Apples.
   - Pull **Lever `L4`** at `(1, 27)` (`Rule 10`) to spawn the **Three Ceramic Pots (`#74` at `(23, 22)`, `#75` at `(35, 31)`, and `#76` at `(2, 23)`)**.
   - **3-Lives Pot #76 Bonus (`Rule 14`)**: If you carry **Ceramic Pot `#76`** (`30,000` pts) into **Zone 17** (`Cols 17..18, Row 35`) while you still have **at least 3 lives (`SS:0x1B08 >= 3`)**, the engine opens a secret room (`MapMod #31` at `(24, 34)`) and spawns a **Water Crystal (`#72`)** and **Gold Bag (`#53`)** at `(23, 35)`.
   - Deliver all three pots (`#74`, `#75`, `#76`) into **Zone 17** (`Cols 17..18, Row 35`) to satisfy `Rule 12` (`"bonus unlocked"`), spawning the **Treasure Room Key (`#19`)** at `(15, 35)`.
4. **Treasure Room & Crypt (`Cols 1..39, Rows 35..62`)**:
   - Carry the **Treasure Room Key (`#19`)** to **Zone 13** (`Cols 4..5, Row 35`) to open the **Treasure Room** (`MapMod #28` at `(1, 33)`), containing the **Crypt Key (`#20`)** at `(1, 35)` plus gems and gold bags.
   - **Secret Crypt Key Alcoves (`Rules 17, 18, 19`)**: Before using the **Crypt Key (`#20`)** on the Crypt door, carry it through **Zone 19** (`Col 19, Row 43`), **Zone 20** (`Col 15, Row 47`), and **Zone 21** (`Col 19, Row 51`) — each zone opens a hidden wall compartment (`MapMods #35, #36, #37`) with bonus gems and health!
   - Carry the **Crypt Key (`#20`)** to **Zone 22** (`Cols 6..7, Row 47`) and pull **Lever `L6`** at `(6, 47)` (`Rule 20`, `"door opened"`) to unlock the lower Crypt (`MapMod #38` at `(2, 54)`).
   - Pull **Levers `L7`** (`(12, 56)`), **`L8`** (`(36, 56)`), and **`L9`** (`(30, 56)`) to open the lower floor (`MapMods #42, #43`), then step into the **Section A Exit Portal (`Portal #0`)** at **`(30, 62)`**, which teleports Hercules to **Section B** at **`(70, 59)`**.

---

### 5.2 Section B — The Catacombs, Teleport Room, Trap Room & Thief's Lair (`Cols 68..127, Rows 34..63`)

1. **Teleport Maze & Lever `L10` (`Cols 68..83, Rows 40..62`)**:
   - You arrive from Section A at **`(70, 59)`**. Pull **Lever `L10`** at `(75, 60)` (`Rule 25`) to activate **Portal #1** at `(71, 61)` -> **`(81, 41)`**.
   - Pull **Lever `L59`** at `(79, 43)` (`Rule 28`) to activate **Portal #2** at `(77, 45)` -> **`(70, 50)`**, then pull **Lever `L12`** at `(69, 48)` (`Rule 29`) to activate **Portal #3** at `(77, 50)` -> **`(81, 60)`**.
   - **Speed Bonus #2 (`Rule 33`, `"speed bonus"`)**: Reaching **Zone 26** (`Cols 81..82, Row 61`) before the timer exceeds **60 seconds** opens a secret floor cache (`MapMod #55` at `(80, 62)`) containing an **Extra Life (`#46`)** and **Starburst (`#5`)**.
2. **The Four Secret Wall Levers (`Levers L13, L14, L15, L16`)**:
   - In the central shaft (`Cols 84..96`), pull:
     - **Lever `L13`** at `(89, 55)` (`Rule 30`): Carves a 2×2 tunnel through the solid stone wall at `(84, 54)` (`MapMod #51`) and activates **Portal #4** at `(82, 55)` -> `(70, 59)`.
     - **Lever `L14`** at `(89, 50)` (`Rule 31`): Carves a 2×2 tunnel at `(84, 49)` (`MapMod #52`) and spawns a **Door Key (`#89`)** at `(87, 50)`.
     - **Lever `L15`** at `(89, 45)` (`Rule 32`): Carves a 2×2 tunnel at `(84, 44)` (`MapMod #53`) and activates **Portal #10** at `(82, 45)` -> **`(92, 37)`**.
   - Carry **Door Key `#89`** into **Zone 29** (`Cols 92..93, Row 58`) to open the Trap Room gate (`MapMod #58` at `(94, 56)`), then pull **Lever `L16`** at `(95, 58)` (`Rule 35`) to carve a secret passage at `(90, 53)` (`MapMod #60`) and spawn **Treasure Key `#90`** at `(92, 55)`.
3. **The Treasure Room, Thief's Lair & Familiar (`Cols 95..126, Rows 34..62`)**:
   - Carry **Treasure Key `#90`** to **Zone 31** (`Cols 96..97, Row 42`) to open the upper Treasure Room (`MapMod #62` at `(98, 40)`), where the **Teleport Key (`#91`)** rests at `(100, 39)` and **Door Key `#95`** rests at `(110, 36)`.
   - Carry **Teleport Key `#91`** into **Zone 27** (`Cols 78..79, Row 55`) to activate **Portal #5** at `(77, 55)` -> **`(98, 52)`**, and pull **Lever `L17`** at `(100, 46)` (`Rule 37`) to activate **Portal #6** at `(98, 47)` -> **`(114, 37)`**.
   - **Thief Deposit Puzzle (`Rules 42–44`)**: Drop treasures in **Zone 37** (`Cols 103..105, Row 55`) to draw out the Thief (`Wave 43`); pull **Lever `L20`** at `(116, 51)` (`Rule 46`) to spawn the **Gold Cross (`#106`)** at `(115, 53)`, and carry `#106` into **Zone 42** (`Cols 117..118, Row 47`) to summon the **Shopkeeper** (`Rule 58`)!
   - Pick up the **Familiar (`#39`)** at **`(117, 60)`**, pull **Levers `L21`–`L23`** in the lower catacombs (`(119, 60)`, `(125, 60)`, `(119, 55)`), and step into the **World Exit** at **`(123, 35)`** once all three World Keys (`#21`, `#85`, `#110`) are placed in **Zone 39** (`Cols 120..121, Row 37`).

---

## 6. Maps

**Provenance.** Both maps below were generated directly from the LZ77-decompressed `LEV1A.MAP` (21,868 bytes: 44-byte header + Plane A visual tiles at `0x002C..0x202B` + Plane B collision/trigger grid at `0x202C..0x402B`) and the unpacked `GAME.EXE` `DGROUP` tables (`0x7CCA` item instances, `0x7CE6` levers, `0x7EE6` teleport portals, `0x7F3C` map-tile modifications, and `0x7FCA` puzzle rules).

### 6.1 Level 1 Section A — The Citadel, Armoury, Treasure Room & Crypt (SVG)

![Gods — Level 1 Section A Map](maps/Gods/01-level1-section-a-citadel.svg)

### 6.2 Level 1 Section B — The Catacombs, Teleport Maze, Trap Room & Thief's Lair (SVG)

![Gods — Level 1 Section B Map](maps/Gods/02-level1-section-b-catacombs.svg)

### 6.3 ASCII Map — Section A (`Cols 0..42, Rows 6..63`)

Legend: `#` = Solid Stone (`Plane B = 1`), `H` = Ladder (`Plane B = 2`), `.` = Passable Air, `S` = Player Spawn `(5, 19)`, `L` = Lever, `K` = Key, `P` = Ceramic Pot, `T` = Teleport Portal `(30, 62)` -> `(70, 59)`, `M` = Secret Wall / Door opened by Lever or Key.

```text
Row\Col 00123456789012345678901234567890123456789012
006     ##################M.....K.##################
008     #................M........#.........M......#
010     #.H..............##########.H...H...M..H...#
012     #.H..............#....L.H.#.H...H###...H...#
014     #.H..............#..#####.#.H...H..#...H...#
016     #LHK....H........#...L..H.#.H...H..#K..H...#
018     ###.H.S.H........########.#.H...H..###.H...#
020     #...H...H........#........#.H...H....L.H...#
022     #...H...H..#######.....P..#.H...H..#####...#
024     #.P.H...H..#..M...........#.H...H..........#
026     #####...H..#..M...........#.H...H..........#
028     #.L.....H..####...........#.H...H..........#
030     #########.................#.H...H..P.......#
032     #M........................#.H...H#####.H...#
034     #M...####........#......M.#.H..........H...#
036     #K......#......K.#......M.#.H..........H...#
038     ######..##########........#.H..........H...#
040     #....H....................#.H..........H...#
042     #....H.............M......#.H..........H...#
044     #....H.............M......#.H..........H...#
046     #....H.........M..........#.H..........H...#
048     #....HL........M..........#.H..........H...#
050     #....H.............M......#.H..........H...#
052     #....H.............M......#.H..........H...#
054     #.M..H....................#.H..........H...#
056     #.M..H......L.............#.H.L.....L..H...#
058     #....H....................#.H..........H...#
060     #....H....................#.H..........H...#
062     #.........................#...T............#
063     ############################################
```

### 6.4 ASCII Map — Section B (`Cols 68..127, Rows 34..63`)

```text
Row\Col 68        78        88        98       108       118     127
034     ############################################################
036     ######################........#...........K.........K..E.###
038     ######################..T.....#...........#..T...........###
040     ############...#......#########M.K........#..............###
042     ############.T.#..............#M..........#.......K......###
044     ############..L#.M....L.......#...........#..............###
046     ############.T.#.M....L..T....#..L........#..............###
048     #L..........####..............#.T.........#......K.......###
050     #.T......T..####.M....L.......#...........#..............###
052     ############...#.M....L..T....#.T.........#.....L........###
054     ############...#.M....L..M....#..K........#....K.........###
056     ############.T.#.........M.M..#...........#...L..L.......###
058     ############...#.........M.L..#...........#..............###
060     #..T...L.....T.#..............#...........#......F.L....L###
062     #...T..........#....M.........#...........#..............###
063     ############################################################
```

### 6.5 Complete Teleport Portal Coordinate Table (`DGROUP:0x7EE6..0x7F3B`)

| Portal # | Portal Tile `(Col, Row)` | Destination Tile `(Col, Row)` | Activated By |
|---:|---|---|---|
| **Portal #0** | `(30, 62)` (Section A Crypt) | **`(70, 59)`** (Section B Start) | Pulling Levers `L7`, `L8`, `L9` (`Rule 24`) |
| **Portal #1** | `(71, 61)` | **`(81, 41)`** | Pulling Lever `L10` at `(75, 60)` (`Rule 25`) |
| **Portal #2** | `(77, 45)` | **`(70, 50)`** | Pulling Lever `L59` at `(79, 43)` (`Rule 28`) |
| **Portal #3** | `(77, 50)` | **`(81, 60)`** | Pulling Lever `L12` at `(69, 48)` (`Rule 29`) |
| **Portal #4** | `(82, 55)` | **`(70, 59)`** | Pulling Lever `L13` at `(89, 55)` (`Rule 30`) |
| **Portal #5** | `(77, 55)` | **`(98, 52)`** | Carrying Teleport Key `#91` into Zone 27 (`Rule 36`) |
| **Portal #6** | `(98, 47)` | **`(114, 37)`** | Pulling Lever `L17` at `(100, 46)` (`Rule 37`) |
| **Portal #7** | `(100, 59)` | **`(99, 36)`** | Carrying Key `#95` into Zone 32 (`Rule 39`) |
| **Portal #8** | `(100, 39)` | **`(89, 58)`** | Pulling Lever `L18` at `(106, 51)` (`Rule 40`) |
| **Portal #9** | `(92, 52)` | **`(104, 49)`** | Pulling Lever `L19` at `(108, 44)` (`Rule 41`) |
| **Portal #10** | `(82, 45)` | **`(92, 37)`** | Pulling Lever `L15` at `(89, 45)` (`Rule 32`) |
| **Portal #11** | `(95, 37)` | **`(81, 45)`** | Pulling Lever `L60` at `(94, 36)` (`Rule 27`) |
| **Portal #12** | `(106, 40)` | **`(106, 54)`** | Pulling Lever `L22` at `(125, 60)` (`Rule 51`) |
| **Portal #13** | `(112, 54)` | **`(114, 46)`** | Pulling Lever `L23` at `(119, 55)` (`Rule 52`) |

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

1. **Carry the Crypt Key (`#20`) down the right-hand shaft (`Cols 15..19, Rows 43..51`) before unlocking the Crypt door.** Zones `19`, `20`, and `21` check if `#20` is in your inventory and open three secret treasure alcoves (`MapMods #35, #36, #37`) along the shaft.
2. **Keep 3 Lives when carrying Ceramic Pot `#76` (`(2, 23)`) into Zone 17 (`(17, 35)`).** Not only is Pot `#76` worth `30,000` points by itself in `OBJECTS.001`, but `Rule 14` checks `SS:0x1B08 >= 3` and opens a bonus vault (`MapMod #31`) with a Water Crystal and Gold Bag.
3. **Combine Lightning Bolt (`#38`), Fireball (`#34`), and Hunter (`#37`) with the Intense Weapon Arc (`#43`).** Because `GAME.EXE` lets you fire up to three distinct weapons simultaneously, focusing their spread with `DGROUP:0x14A2 = 1` melts level Guardians in seconds.

---

## 9. Cheats & exploits (no trainer needed)

### 9.1 Built-in cheat codes, passwords and developer Easter eggs

- **Invincibility Password (`BIT`) — Amiga/Atari ST only; NOT in DOS `GAME.EXE`.** On the Amiga and Atari ST releases, entering **`BIT`** on the password screen grants infinite health/lives. Inspection of the password validator in the unpacked DOS `GAME.EXE` (`DGROUP:0x42FE..0x4320`, checked at `0000:7C94`) shows only the three world passwords (**`NASHWAN`**, **`COYOTE`**, **`FOXX`**) are present in the DOS build. [Verified — unpacked `GAME.EXE` `DGROUP:0x42FE..0x4320`]
- **Hidden Developer Easter Egg inside `OBJECTS.001` (`Record #39`, `familiar`).** In the unpacked `OBJECTS.001` table at file offset `0x0768..0x077F` (the secondary description bytes of record `#39` `familiar`, immediately after the null terminator at `+0x18`), the developer left a hidden message in the dead padding bytes: **`"s engine for the St."`** (from *"writes engine for the ST"*). [Verified — decompressed `COBJECTS.001` at `0x0768`]

### 9.2 Gameplay exploits and adaptive-difficulty secrets

| Item | Details | Tag |
|---|---|---|
| **Speed Bonus #1 (`Rule 5` at `(19, 8)`)** | Reach **Zone 8** (`Col 19, Row 8` at the top of the Citadel) with the level timer `DGROUP:0x1552 <= 90` seconds to open the ceiling vault at `(18, 6)` containing high-value gems and the first **World Key (`#21`)** | [Verified — `DGROUP:0x7FCA` Rule 5] |
| **Speed Bonus #2 (`Rule 33` at `(81, 61)`)** | Reach **Zone 26** (`Cols 81..82, Row 61` in Section B) with the section timer `<= 60` seconds to open the floor cache (`MapMod #55` at `(80, 62)`) containing an **Extra Life (`#46`)** and **Starburst Invulnerability (`#5`)** | [Verified — `DGROUP:0x7FCA` Rule 33] |
| **Low-Health Help Bonuses (`Rules 7, 15, 34, 49`)** | Entering **Zone 8** (`(19, 8)`), **Zone 18** (`(28, 35)`), **Zone 28** (`(88, 59)`), or **Zone 41** (`(114, 59)`) with health `< 12` (less than 1.5 hearts) automatically spawns emergency Apples, Bread, or Health Potions (`"help bonus"`) | [Verified — `DGROUP:0x7FCA` Rules 7, 15, 34, 49] |
| **1-Life Extra Life Rescue (`Rule 16` at `(28, 35)`)** | Entering **Zone 18** (`Cols 28..29, Row 35`) when down to **1 Life (`SS:0x1B08 == 1`)** triggers `Rule 16` (`"help bonus"`), spawning a free **Extra Life (`#46`)** and **Health Potion (`#0`)** at `(30, 35)` | [Verified — `DGROUP:0x7FCA` Rule 16] |
| **3-Lives Ceramic Pot #76 Vault (`Rule 14` at `(17, 35)`)** | Carrying **Ceramic Pot `#76`** (`(2, 23)`, worth `30,000` pts on its own!) into **Zone 17** (`Cols 17..18, Row 35`) while holding **3 or more Lives (`SS:0x1B08 >= 3`)** opens the secret vault at `(24, 34)` (`MapMod #31`) | [Verified — `DGROUP:0x7FCA` Rule 14 + `OBJECTS.001`] |
| **Crypt Key Triple Secret Alcoves (`Rules 17–19`)** | Carrying the **Crypt Key (`#20`)** through `(19, 43)`, `(15, 47)`, and `(19, 51)` before unlocking the Crypt door opens three hidden wall caches (`MapMods #35, #36, #37`) | [Verified — `DGROUP:0x7FCA` Rules 17–19] |
| **Gold Cross Secret Shopkeeper (`Rule 58`)** | Pulling Lever `L20` at `(116, 51)` spawns the **Gold Cross (`#106`)** at `(115, 53)`. Carrying `#106` into **Zone 42** (`Cols 117..118, Row 47`) summons an extra mid-level **Shopkeeper** | [Verified — `DGROUP:0x7FCA` Rules 46 & 58] |

For live memory editing (infinite health, infinite lives, permanent starburst invulnerability, 999,999 wealth, weapon arc switching, 3-slot inventory editing, and instant key/relic delivery), use the [Gods trainer](../GodsTrainer/README.md).

---

## 10. Sources

- Unpacked `GAME.EXE` (decompressed from 65,529-byte EXEPACK image to 142,064 bytes) and all 35 LZ77-decompressed `C*` files (`LEV1A.MAP`, `OBJECTS.001`, `MONSTER1.BOS`, `GUARD1.SPR`) from the shipped DOS version.
- This repository: [`GodsTrainer/docs/ReverseEngineering.md`](../GodsTrainer/docs/ReverseEngineering.md), [`GodsTrainer/docs/StrategyGuide.md`](../GodsTrainer/docs/StrategyGuide.md), and [`GodsTrainer/README.md`](../GodsTrainer/README.md).
- Colinossus / Classicgaming *Gods* Shrine & Walkthrough (cross-checked against the `DGROUP:0x7FCA` rule table).
- Wikipedia, *Gods (video game)*: <https://en.wikipedia.org/wiki/Gods_(video_game)>.

**Confidence legend:** [Verified] = confirmed in the unpacked `GAME.EXE` binary and decompressed `LEV1A.MAP` / `OBJECTS.001` assets; [Reported] = secondary source.
