# Gods — Strategy Guide & Clue Book

*The Bitmap Brothers / Renegade Software, 1991 · Covers: the MS-DOS release (`GODS.EXE` launcher + EXEPACK-compressed `GAME.EXE`, unpacking to 142,064 bytes) under DOSBox / DOSBox-X, cross-checked against the unpacked binary, the LZ77-decompressed `C*` data files (`LEV1A.MAP`, `ALFILS.0A1`, `OBJECTS.001`, `WEAPONS.001`), and the full four-level classic map grids (`128×64`, `146×65`, `136×64`, and `128×64` tiles)*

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

Each of the four levels in *Gods* packs **all three Worlds (`World 1`, `World 2`, `World 3`), detached teleport chambers, and the end-of-level Guardian Arena** onto a single unified `32 × 16`-pixel tile grid (`128 × 64` on Levels 1 & 4, `146 × 65` on Level 2, and `136 × 64` on Level 3). Coordinates `(Col, Row)` below match the grid rulers on the four full-level SVG maps in [Section 6](#6-maps).

### 5.1 Level 1 — The City (`128 × 64` Tiles: Worlds 1–3, Stores & Centurion Guardian)

- **World 1 — Outer Citadel (`Cols 0..18, Rows 25..63`, Start `(1, 59)` -> Exit `(10, 26)`)**:
  - Climb from **`(1, 59)`** into the western shaft, pick up the **Treasure Key** at **`(1, 43)`**, and use the **Teleport Gem** at **`(1, 53)` -> `(3, 38)`** (or reset the lower spike levers while holding the Treasure Key to slide open the `(5, 52)` shortcut block).
  - Solve the **Four-Part Bonus Riddle**: pull the iron-chest levers to spawn the **Iron Chest & Key** at **`(11, 37)`**, reset Lever 4 and pull Lever 5 for a Fire Crystal, press the **Secret Wall Button** at **`(1, 26)`**, and unlock the `1×3` Treasure Room gate at `(6, 32)` for **World Key 1** at **`(10, 32)`**.
  - Pull the exit lever within **120 seconds** (to extend the secret moving platform for World 2) and pass through the gate at `(8, 26)` into **`(10, 26)`**.
- **World 2 — Upper Towers, Courtyard & The Stores (`Cols 0..44, Rows 0..63` + `Cols 115..127, Rows 51..63`, Exit `(44, 59)`)**:
  - Grab the **Trapdoor Key** at **`(2, 17)`** and press the **Secret Button** at **`(7, 15)`** (if you also pressed World 1's button `(1, 26)`, a **Giant Jump Potion** spawns at **`(6, 15)`**, letting you reach the upper **Gold Chest Key** at **`(17, 2)`**).
  - Descend the central courtyard (`Cols 20..44`): collect **Pot #1** at **`(35, 26)`**, pull the right lever before the left lever above `(32, 36)` to release the **Teleport Gem** at **`(32, 34)` -> `(24, 44)`**, and claim **Pot #2** at **`(24, 42)`** (taking the return gem at `(25, 42)` -> `(32, 39)`).
  - Press all four **Secret Wall Buttons** (`(7, 15)`, `(16, 16)`, `(32, 28)`, `(35, 58)`) to drop the entire World 2 Treasure Room (`(32..35, 55)`) onto the lower floor, enter **The Stores** via Portal Door **`(29, 59)` <-> `(120, 58)`** with both Pots to unlock **World Key 2** at **`(124, 56)`** plus a Special Bonus, and exit at **`(44, 59)`** (**Shopkeeper Token** at **`(45, 58)`**).
- **World 3 — East Towers, Bridges & Centurion Guardian (`Cols 45..127, Rows 0..63`, Level Exit `(118, 24)`)**:
  - Close the spike-pit trapdoors `(51, 46)` and drink **Giant Jump** at **`(54, 57)`** (or wait 120s for the fallback Teleport Gem at `(51, 52)` -> `(49, 41)`).
  - Climb the twin eastern towers (`Cols 66..103`): leap left across the high sky platforms (`Cols 99 -> 70`) for the **W3 Treasure Key** at **`(70, 10)`** and **Shield Trap Key** at **`(77, 8)`**, or use the **Teleport Key** (`(94, 12)`) at Portal Door **`(99, 12)` -> `(70, 9)`**.
  - Portal Door **`(91, 26)` -> `(99, 6)`** leads to the **W3 Treasure Room** (`(99, 6)` <-> `(36, 18)`), where the **Lightning Bolt** sits at **`(32, 15)`** (skipping the Lightning Bolt and defeating the boss without it awards a secret **Gold Chest & Key** at `(121, 36)`!).
  - Take **World Key 3** at **`(101, 7)`**, descend to `(101, 28)` for the **Boss Key**, open `boss_door` at **`(106, 38)`**, and defeat **The Centurion** (`(107, 38)`) by standing at the apex of his bouncing fireballs. Claim the **Shopkeeper Token** at **`(121, 25)`** and exit through **`(118, 24)`**.

---

### 5.2 Level 2 — The Temple (`146 × 65` Tiles: Worlds 1–3, Mosaic Halls & Dragon Guardian)

- **World 1 — East Temple & Three-Gem Shaft (`Cols 103..145, Rows 0..61` + Bonus Room `Cols 0..18, Rows 45..64`, Start `(139, 7)` -> Exit `(104, 59)`)**:
  - Level 2 flows **right-to-left** from **`(139, 7)`**. Press the **Secret Button** at **`(144, 6)`**, lure the helpful Thief on the upper tier to ferry the shield and **W1 Treasure Key** (`(137, 16)`) safely past the spike pit, and take Portal Door **`(142, 18)` -> `(121, 5)`** to collect the **Ice Gem** at **`(116, 4)`**.
  - Descend the chimney shaft to the **Gem Room** (`(118, 35)` <-> `(124, 47)`): pulling the inner lever twice opens the trapdoor to the **Teleport Gem** at **`(123, 42)` -> `(9, 60)`** (**Secret Bonus Room**, with **Giant Jump** at `(13, 49)` and return gems `(14, 57)`/`(3, 51)`/`(14, 49)` -> `(121, 47)`).
  - Gather the **Water Gem** (`(110, 40)`) and **Fire Gem** (`(105, 54)`), deliver all three Gems **one at a time** to the **3-Gem Altar** at **`(118, 48)`** to lower the platform holding **World Key 1** (`(117, 43)`), raid the **W1 Treasure Room** (`(118, 57)` <-> `(79, 5)`), and exit via **`(104, 59)` -> `(42, 28)`**.
- **World 2 — Sunken Halls & Three Chalices (`Cols 40..84, Rows 28..64` + `Cols 122..145, Rows 52..64`, Exit `(45, 60)`)**:
  - From **`(42, 28)`**, collect the three Chalices across the sunken pits: **Gold Chalice** at **`(56, 29)`**, **Iron Chalice** at **`(59, 53)`** (via the right pit trapdoor), and **Steel Chalice** at **`(82, 37)`**.
  - Carry all three Chalices through the **Ship / Chalice Room** Portal Door **`(82, 36)` <-> `(130, 60)`**: bringing all three spawns the **W2 Treasure Key** at **`(127, 55)`** (for Treasure Room `(54, 44)` <-> `(143, 56)`), and leaving all three Chalices inside the room spawns a bonus Steel Chest & Key when you exit! Grab **World Key 2** at **`(126, 60)`**, use the **Shopkeeper Token** at **`(43, 61)`** (buy a Shield for World 3's speed run), and exit via **`(42, 56)` -> `(73, 25)`**.
- **World 3 — Four-Piece Mosaic, Candle Halls, Chapel & Dragon Guardian (`Cols 16..104, Rows 0..64`, Level Exit `(31, 61)`)**:
  - **Part 1 — The 4-Piece Mosaic (`(68, 24)`)**: Visit the four corridor portal doors (`Cols 79..91, Row 25`) in order — **Armoury** `(83, 25)` <-> `(91, 36)` for the **Skull** `(87, 37)`; **Crypt** `(91, 25)` <-> `(90, 49)` to trade the Skull for **Mosaic Piece #2** `(97, 54)` & **Herb** `(97, 49)`; **Apothecary** `(87, 25)` <-> `(91, 59)` for **Mosaic Piece #1** `(88, 56)` & **Globe** `(83, 61)`; and **Wizard's Study** `(79, 25)` <-> `(103, 12)` to place the Globe on its stand for **Mosaic Piece #4** `(102, 1)` (with **Piece #3** at `(75, 22)`). Completing all 4 tiles at **`(68, 24)`** spawns the **Teleport Gem** at **`(74, 21)` -> `(71, 12)`**.
  - **Part 2 — Upper Candle Halls, Chapel & Dragon Boss**: Ride the moving platform to **Candle #1** (`(52, 1)`) and **Trap Key** (`(39, 4)`), then **return all levers in this section to the UP position** (`"return levers to get cross"`) to clear the spikes guarding the **Cross** at **`(27, 20)`** (reaching the ladder within 230s while holding the Cross awards a massive Extra-Life & Fire-Crystal speed bonus).
  - Bring **Candle #1** to **The Study** (`(32..38, 37)`) to illuminate it and spawn the **Boss Door Key** (`(37, 37)`), trade the **Cross** at **The Chapel** (`(29, 28)`) for the **Dragon Gem** (`(29, 28)`) and **Candles #2 & #3** (`(29..30, 32)` -> **W3 Treasure Key** `(26, 31)` for `(23, 25)` <-> `(137, 43)`).
  - Enter `w3_boss_door` at **`(22, 61)`** and drop the **Dragon Gem** near the right side of the arena (`(28..30, 61)`): the **Dragon Guardian** refuses to walk past the gem, letting you destroy him safely for **World Key 3** (`(29, 56)`), the **Shopkeeper Token** (`(27, 57)`), and Level Exit **`(31, 61)`**.

---

### 5.3 Level 3 — The Labyrinth (`136 × 64` Tiles: Worlds 1–3, Elemental Gems & Minotaur Guardian)

- **World 1 — Labyrinth, Beehive/Bat/Bowl Warps & Thief's Lair (`Cols 0..45, Rows 0..63`, Start `(1, 3)` -> Exit `(35, 49)`)**:
  - From **`(1, 3)`**, pull the Starburst lever (and step back left to `(4, 1)` for the **Shortcut Key**, or reach `(26, 3)` under 25s to open the `(26, 0..3)` shortcut).
  - Enter the **5-Second Beehive Room** (`(30..36, 13..18)`), destroy the hive through the gate with Spears before the 5s spike timer expires, and visit the **Weaponry** (`(38, 16)` <-> `(25, 60)`) for Maces (which shatter `%` **destructible stone blocks**), **Time Bombs**, and **Treasure Key #1** (`(8, 58)`) / **#2** (`(29, 58)`).
  - At the upper-left warp gallery (`Cols 2..6, Row 10`), three **Teleport Gems** lead to the **Bee Room** (`(2, 10)` -> `(15, 60)`), **Bowl Room** (`(4, 10)` -> `(1, 49)`, holding the **Gold Bowl** at **`(3, 50)`** which unlocks the lower trapdoor for the **Teleport Key** at `(2, 22)`), and **Bat Room** (`(6, 10)` -> `(1, 60)`).
  - Loot the **Thief's Lair** (`(17..35, 29..35)`), unlock the **Main Treasure Room** (`(24, 49)`), shoot the upper stone block to drop the Sorcery skull, claim **World Key 1** at **`(29, 43)`**, exit at **`(35, 49)`**, and visit the **Trader Shop** at **`(40, 48)`**.
- **World 2 — Elemental Gem Shafts (`Cols 46..91, Rows 0..63`, Start `(48, 49)` -> Exit `(71, 14)`)**:
  - Climb the central shaft (`Cols 58..61`) and reach the top at **full health without losing a life** (`"reach the top with max energy for a key"`) to spawn the **Trapdoor Key** at **`(59, 10)`**.
  - Collect all three Elemental Gems and bring them to the **3-Gem Door** (`(71, 14)`):
    1. **Fire Gem** at **`(49, 34)`** (warping back via `(66, 25)` <-> `(65, 57)`).
    2. **Water Gem** at **`(82, 38)`** in the lower-right thief pit.
    3. **Ice Gem** at **`(83, 6)`** via the three-lever combination puzzle (`L1`, `L2`, `L3` all DOWN slides open the secret block to the **W2 Treasure Room** `(92, 10)` <-> `(73, 28)` — **press Secret Button #1 at `(91, 9)`** inside!).
  - Delivering all three Gems opens **`(71, 14)` -> `(92, 40)`**.
- **World 3 — Vessel Pits, Mega-Chest & Minotaur Guardian (`Cols 92..135, Rows 0..63`, Level Exit `(132, 8)`)**:
  - Collect both Vessels — **Flask (`w3_pot_1`)** in the lower pit at **`(98, 50)`** and **Vase (`w3_pot_2`)** on the upper ledge at **`(106, 35)`** — and press **Secret Button #2** at **`(103, 32)`**.
  - Trade both Vessels at lever `(122, 38)` for the **Trapdoor Key**, trigger the **15-Second Rising Platform Run** (`"get the key in fifteen seconds"`) to snag the **Boss Key** at **`(120, 29)`** and **W3 Treasure Key** at **`(123, 25)`**.
  - Before entering the boss door, unlock the **W3 Treasure Room** (`(110, 40)` <-> `(109, 54)`) and press **Secret Button #3** at **`(110, 53)`**: if all three buttons (`(91, 9)`, `(103, 32)`, `(110, 53)`) were pressed, the **Enormous Bonus Chest** erupts at `(106, 50)` with 28 Diamonds, Gold Bags, and Fire Crystals!
  - Take Boss Door **`(123, 40)` -> `(102, 4)`** into the upper arena, defeat the jumping **Minotaur Guardian** for **World Key 3** (`(112, 6)`), use the **Shopkeeper Token** (`(127, 8)`), and exit at **`(132, 8)`**.

---

### 5.4 Level 4 — The Underworld (`128 × 64` Tiles: Worlds 1–3, Alchemist Tools & Final Guardian)

- **World 1 — West Underworld & Room of Traps (`Cols 0..33, Rows 14..63` + `Cols 93..106, Rows 30..63`, Start `(12, 31)` -> Exit `(14, 11)`)**:
  - Ignore the misleading clue `"I wouldn't go down there"` (`"don't always believe what you read"`) and drop into the bonus pit at **`(19, 21)`** for a Special Bonus. Collect **Door Key 1** (`(10, 17)`), **Room Key 3** (`(29, 18)`), and **Gold Chest Key** (`(30, 18)`).
  - Descend the left destructible-block caverns to **`(1, 58)`** for **Trapdoor Key #4**, then enter Portal Door **`(11, 42)` <-> `(99, 59)`** into the **Room of Traps** (`Cols 93..106, Rows 30..63`).
  - Pick up the **Time Bombs** at **`(94, 44..46)`** to blow up the spike blocking **World Key 1** at **`(101, 55)`**, conserve your **Trapdoor Key** (`"use your trap key wisely"`) when closing the upper trapdoors to earn **Block Key #5** at **`(98, 33)`**, return via `(100, 33)` -> `(11, 42)`, unlock the western secret chamber `(1..4, 28)`, and climb to World 1 Exit **`(14, 11)`** (**Final Shopkeeper Token** of the game at **`(17, 12)`**).
- **World 2 — Alchemist's Three Tools (`Cols 0..67, Rows 0..63` + Pestle Room `Cols 107..127, Rows 45..63`, Start `(24, 10)` -> Exit `(64, 47)`)**:
  - Climb to **`(7, 1)`** for **Room Key 1**, enter the **Bonus Room** (`(15, 11)` -> `(11, 51)`, exit `(8, 60)` -> `(15, 11)`) to retrieve the **Familiar Oil Lamp** at **`(19, 59)`**, and pull the corridor lever at **`(37, 11)`** (`"release the birds"`) to trade the Oil Lamp for a **Familiar**!
  - Collect **W2 Treasure Key** at **`(56, 6)`** (press **Secret Button** `(52, 28)` to open Treasure Room `(49, 29)`), then gather the **Three Alchemist's Tools** (`"bring the alchemist his tools"`):
    1. **Gold Bowl** at **`(62, 20)`** below the upper breakable-stone bridge.
    2. **Pestle** at **`(114, 60)`** inside the **Pestle Chamber** (`(62, 30)` <-> `(117, 59)`): either lure the Thief with the Attract Monster potion `(117, 51)` (`"careful, that thief can help"`) or wait 60s after resetting the spike lever to spawn the wall-moving key at `(120, 54)`.
    3. **Lamp** at **`(24, 49)`** deep in the lower-left destructible-block labyrinth (leave stepping-stone blocks intact until you loot the upper alcove, then clear the right wall to exit).
  - Carry all three Tools to `(51, 55)` (`"the alchemists room is close but hidden"`) to spawn the **End Trapdoor Key**, climb into the hidden Alchemist's Room `(57..59, 45..47)` to trade all three Tools for **World Key 2** (`(57, 47)`), and exit at **`(64, 47)`**.
- **World 3 — Spear & Pit Halls & Final Guardian (`Cols 68..127, Rows 0..36`, Start `(69, 34)` -> Final Boss `(98, 14)`)**:
  - Pick up the **Spear** (`"you need the spear to progress"`), let the Thief fetch the **W3 Treasure Key** (`(72, 36)`), and toggle `w3_spear_lever` twice to take Portal Door **`(69, 34)` -> `(69, 7)`**.
  - Press the **Axe Secret Button** at **`(72, 6)`** (once you have `w3_trap_door_key`, returning here slides open the ceiling block to powerful **Throwing Axes**!), cross to Portal Door **`(82, 13)` -> `(124, 11)`**, and solve the three-lever **Pit Trap Puzzle** (`Cols 108..116, Rows 7..29`) to drop and claim the **Pit Trap Key** (`(109, 7)`).
  - Exit the pit at **`(108, 29)`** (warping to **W3 Treasure Room** `(124, 29)` if holding the Treasure Key, then `(124, 11)` -> **`(74, 22)`** Cave) to collect the triple weapon power-up and **World Key 3** at **`(73, 23)`**.
  - Close the fatal floor trap on the upper corridor, unlock **`w3_boss_door` at `(101, 12)`** (`"behind this door lies immortality"`), and stand on the **far-left edge of the lower-left platform** (`Cols 88..90, Row 11`) to gun down the **Final Guardian** while dodging its lethal instant-kill head serpent — winning **Immortality and 10 Bonus Lives**!

---

### 5.5 Playable DOS Demo Variant (`CLEV1A.MAP` + `CALFILS.0A1`, `128 × 64` Grid)

In the standalone 1-level playable DOS demo (`CLEV1A.MAP` + `CALFILS.0A1`), every lever, door, secret passage, teleport portal, trapdoor, and adaptive bonus is driven by the Plane B trigger-zone dispatcher (`0000:5721`, `zone_idx = plane_b_byte - 3`, indexing 0-based into the 100 × 24-byte `Section 4` rule table loaded at `DGROUP:0x6FEE`), the `SS:0x35B0` condition table (17 conditions), and the `SS:0x3592` action table (15 actions). Both **Section A (The Citadel, `Cols 0..42, Rows 6..63`)** and **Section B (The Lower Catacombs, `Cols 68..127, Rows 46..63`)** reside inside `CLEV1A.MAP`, connected by three bidirectional teleport portal pairs:

1. **Section A — The Citadel (`Spawn at (5, 19)`)**:
   - Drop left from **`(5, 19)`** for **Teleport Key `#127`** at **`(2, 20)`**, cross the Guard House (`(23, 21)`, Door Key `#16` at `(21, 20)`), and pull **Lever `L7` `(27, 21)`** (`Rule 23`) to open **Portal `P23` `(25, 22)` -> `(89, 58)`**.
   - Descend the western ladder shaft into the **Armoury** (`(2, 43)`) for **Armoury Key `#128`** at **`(1, 44)`** (reaching `(2, 55)` within **50s**, `Rule 5`, spawns **Chest Key `#20`** at `(2, 51)`), grab **Teleport Stone `#54`** at **`(2, 52)`**, and pull **Lever `L5` `(15, 50)`** with `#128` (`Rule 15`) to open **Portal `P15` `(13, 51)` -> `(120, 58)`**.
   - Return from `(120, 58)` with **Treasure Key `#19`** and **Relic #2 (`#86 The King's Skull`)**, pull **Lever `L20` `(5, 31)`** (`Rule 12`) to carve the **2×3 secret wall** at `Cols 6..7, Rows 32..34` for **Relic #1 (`#91 Gold Cross`)** at `(8, 32)` and **Door Key `#18`** at `(9, 32)`, then pull **Lever `L19` `(7, 25)`** (`Rules 13 & 35`) to carve the second **2×3 wall** at `Cols 8..9, Rows 26..28` for **Shop Potion `#83`** at `(11, 27)`. Carrying **Teleport Stone `#54`** to **`(1, 18)`** warps into the sealed `(3, 38)` chamber (`ALFILS.0A1 + 0x1770` Entry 0).
2. **Section B — Lower Catacombs & Final Exit (`(109, 57)`–`(110, 60)`)**:
   - In the **Teleport Room (`(89, 58)`)**, use **Teleport Stone `#54`** across Entries 1–4 (`(88, 54) -> (77, 59)` West Catacombs for **Relic #3 `#74 Funeral Urn`** at `(78, 54)`, `(76, 53) -> (87, 59)`, `(92, 54) -> (98, 59)` Trap Room, `(103, 55) -> (91, 59)`) and return via **Lever `L10` `(91, 58)`** (`Portal P22` `(89, 58) -> (25, 22)`).
   - Bring all three Quest Relics (`#91`, `#86`, `#74`) to the **Upper Citadel Relic Altar** at **`(13, 18)`** (`Rule 40`) to spawn **Teleport Key `#129`** at **`(13, 14)`**, pull **Lever `L6` `(17, 16)`** (`Rule 19`) for **Portal `P19` `(15, 17)` -> `(111, 58)`**, pull **Lever `L26` `(109, 58)`** for **World Key `#131`** at **`(109, 57)`**, and step onto **`(110, 60)`** (`Rule 79`) to finish the demo!

---

## 6. Maps

**Provenance.** Maps 6.1–6.4 render the complete `32 × 16`-pixel tile grids, `Foreground_Block`/`Background_Block` collision overrides, destructible stone blocks, climbable ladders, doors, trapdoors, teleport portals, levers, secret wall buttons, keys, quest relics, shop tokens, and Guardian arenas for all four retail levels of *Gods* (`128 × 64`, `146 × 65`, `136 × 64`, and `128 × 64` tiles). Maps 6.5–6.6 provide zoomed detail views of the playable DOS demo (`CLEV1A.MAP` + `CALFILS.0A1`, 21,868 + 8,760 bytes).

### 6.1 Level 1 — The City: Complete Map (Worlds 1–3, Stores & Centurion Guardian)

![Gods — Level 1: The City Complete Map](maps/Gods/03-level1-the-city.svg)

### 6.2 Level 2 — The Temple: Complete Map (Worlds 1–3, Mosaic Halls & Dragon Guardian)

![Gods — Level 2: The Temple Complete Map](maps/Gods/04-level2-the-temple.svg)

### 6.3 Level 3 — The Labyrinth: Complete Map (Worlds 1–3, Elemental Gems & Minotaur Guardian)

![Gods — Level 3: The Labyrinth Complete Map](maps/Gods/05-level3-the-labyrinth.svg)

### 6.4 Level 4 — The Underworld: Complete Map (Worlds 1–3, Alchemist Tools & Final Guardian)

![Gods — Level 4: The Underworld Complete Map](maps/Gods/06-level4-the-underworld.svg)

### 6.5 Four-Level World & Guardian Quick-Reference Coordinate Table

| Level & Grid Size | Section / World | Start `(Col, Row)` | World Key / Core Relics `(Col, Row)` | Exit / Portal `(Col, Row)` |
|---|---|---|---|---|
| **Level 1 — The City** (`128 × 64`) | **World 1** (Outer Citadel) | `(1, 59)` | Treasure Key `(1, 43)`, Gem `(1, 53)->(3, 38)`, **World Key 1** `(10, 32)` | `(10, 26)` |
| **Level 1 — The City** (`128 × 64`) | **World 2** (Towers & Stores) | `(10, 26)` | Pot #1 `(35, 26)`, Pot #2 `(24, 42)`, Stores `(29, 59)<->(120, 58)`, **World Key 2** `(124, 56)` | `(44, 59)` + Shop `(45, 58)` |
| **Level 1 — The City** (`128 × 64`) | **World 3 & Centurion** | `(45, 58)` | Lightning Bolt `(32, 15)`, **World Key 3** `(101, 7)`, Boss Key `(101, 28)`, **Centurion** `(107, 38)` | Shop `(121, 25)` + Exit `(118, 24)` |
| **Level 2 — The Temple** (`146 × 65`) | **World 1** (East Temple) | `(139, 7)` | Ice Gem `(116, 4)`, Water Gem `(110, 40)`, Fire Gem `(105, 54)`, **World Key 1** `(117, 43)` | `(104, 59)->(42, 28)` |
| **Level 2 — The Temple** (`146 × 65`) | **World 2** (Sunken Halls) | `(42, 28)` | Gold `(56, 29)`, Iron `(59, 53)` & Steel `(82, 37)` Chalices, Ship `(82, 36)<->(130, 60)`, **World Key 2** `(126, 60)` | Shop `(43, 61)` + `(42, 56)->(73, 25)` |
| **Level 2 — The Temple** (`146 × 65`) | **World 3 & Dragon** | `(73, 25)` | 4 Mosaic Tiles -> `(68, 24)`, Candle `(52, 1)`, Cross `(27, 20)`, Dragon Gem `(29, 28)`, **Dragon** `(24, 61)` | **World Key 3** `(29, 56)` + Exit `(31, 61)` |
| **Level 3 — The Labyrinth** (`136 × 64`) | **World 1** (Thief's Lair) | `(1, 3)` | 3 Gems `(2..6, 10)`, Gold Bowl `(3, 50)`, Weaponry `(38, 16)<->(25, 60)`, **World Key 1** `(29, 43)` | `(35, 49)` + Shop `(40, 48)` |
| **Level 3 — The Labyrinth** (`136 × 64`) | **World 2** (Gem Shafts) | `(48, 49)` | Max-HP Key `(59, 10)`, Fire `(49, 34)`, Water `(82, 38)` & Ice `(83, 6)` Gems, Btn #1 `(91, 9)` | `(71, 14)->(92, 40)` |
| **Level 3 — The Labyrinth** (`136 × 64`) | **World 3 & Minotaur** | `(92, 40)` | Flask `(98, 50)`, Vase `(106, 35)`, Btns #2 `(103, 32)` & #3 `(110, 53)`, Boss Key `(120, 29)`, **Minotaur** `(102, 4)` | **World Key 3** `(112, 6)` + Exit `(132, 8)` |
| **Level 4 — The Underworld** (`128 × 64`) | **World 1** (Room of Traps) | `(12, 31)` | Trap Key #4 `(1, 58)`, Traps `(11, 42)<->(99, 59)`, Bombs `(94, 45)`, **World Key 1** `(101, 55)` | `(14, 11)` + Final Shop `(17, 12)` |
| **Level 4 — The Underworld** (`128 × 64`) | **World 2** (Alchemist Halls) | `(24, 10)` | Oil Lamp `(19, 59)`->Familiar `(37, 11)`, Gold Bowl `(62, 20)`, Pestle `(114, 60)`, Lamp `(24, 49)`, **World Key 2** `(57, 47)` | `(64, 47)` |
| **Level 4 — The Underworld** (`128 × 64`) | **World 3 & Final Boss** | `(69, 34)` | Axe Btn `(72, 6)`, Pit Key `(109, 7)`, **World Key 3** `(73, 23)`, Boss Door `(101, 12)`, **Final Guardian** `(98, 14)` | Immortality + 10 Bonus Lives |

### 6.6 Playable DOS Demo (`CLEV1A.MAP`) Detail Map — Section A (The Citadel)

![Gods — Playable DOS Demo Section A Map](maps/Gods/01-level1-section-a-citadel.svg)

### 6.7 Playable DOS Demo (`CLEV1A.MAP`) Detail Map — Section B (Lower Catacombs)

![Gods — Playable DOS Demo Section B Map](maps/Gods/02-level1-section-b-catacombs.svg)

### 6.8 Playable DOS Demo (`CLEV1A.MAP`) Portal & Teleport Stone `#54` Coordinate Table

| Portal / Warp ID | Source Tile `(Col, Row)` | Destination Tile `(Col, Row)` | Activated By / Condition |
|---|---|---|---|
| **Portal `P15`** (`Rule 15`) | **`(13, 51)`** (Section A Lower Door) | **`(120, 58)`** (Section B East Chamber) | Carry Armoury Key `#128` (`(1, 44)`) + Pull Lever `L5` `(15, 50)` |
| **Portal `P16`** (`Rule 16`) | **`(120, 58)`** (Section B East Chamber) | **`(13, 51)`** (Section A Lower Door) | Pull Lever `L8` at `(122, 58)` |
| **Portal `P23`** (`Rule 23`) | **`(25, 22)`** (Section A Guard House) | **`(89, 58)`** (Section B Teleport Room) | Carry Teleport Key `#127` (`(2, 20)`) + Pull Lever `L7` `(27, 21)` |
| **Portal `P22`** (`Rule 22`) | **`(89, 58)`** (Section B Teleport Room) | **`(25, 22)`** (Section A Guard House) | Pull Lever `L10` at `(91, 58)` |
| **Portal `P19`** (`Rule 19`) | **`(15, 17)`** (Section A Upper Citadel) | **`(111, 58)`** (Section B Final Chamber) | Carry Teleport Key `#129` (`Rule 40`, 3 Relics at `(13, 18)`) + Pull Lever `L6` `(17, 16)` |
| **Portal `P21`** (`Rule 21`) | **`(111, 58)`** (Section B Final Chamber) | **`(15, 17)`** (Section A Upper Citadel) | Pull Lever `L9` at `(113, 58)` |
| **Stone `#54` Warp #0** | **`(1, 18)`** (`X = 41`, Left Shaft) | **`(3, 38)`** (Sealed Lever `L21`/`L22` Room) | Carry/use Teleport Stone `#54` at `(1, 18)` (`ALFILS.0A1 + 0x1770`) |
| **Stone `#54` Warp #1** | **`(88, 54)`** (`X = 2825`, Teleport Room) | **`(77, 59)`** (West Catacombs / Urn `#74`) | Pull `L14` `(88, 58)` + Potion `#45` (`Rule 26`), use Stone `#54` at `(88, 54)` |
| **Stone `#54` Warp #2** | **`(76, 53)`** (`X = 2439`, West Catacombs) | **`(87, 59)`** (Teleport Room) | Pull `L11` `(76, 58)` + Urn `#74` (`Rule 27`), use Stone `#54` at `(76, 53)` |
| **Stone `#54` Warp #3** | **`(92, 54)`** (`X = 2952`, Teleport Room) | **`(98, 59)`** (Trap Room) | Pull `L13` `(92, 58)` (`Rule 24`), use Stone `#54` at `(92, 54)` |
| **Stone `#54` Warp #4** | **`(103, 55)`** (`X = 3305`, Trap Room) | **`(91, 59)`** (Teleport Room) | Open `D15` (`L15..L17`, `Rule 28`), use Stone `#54` at `(103, 55)` |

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

- Unpacked `GAME.EXE` (decompressed from 65,529-byte EXEPACK image to 142,064 bytes) and all 35 LZ77-decompressed `C*` files (`LEV1A.MAP`, `ALFILS.0A1`, `OBJECTS.001`, `WEAPONS.001`) from the shipped DOS version.
- Classic 4-level map grids, object associations, and puzzle state machines from Jean-François Fabre's (`jotd666`) open-source `gods-deluxe` classic level preservation (`levels/classic/1.glv`–`4.glv`, `GodsClassicLevel1`–`4`).
- This repository: [`GodsTrainer/docs/ReverseEngineering.md`](../GodsTrainer/docs/ReverseEngineering.md), [`GodsTrainer/docs/StrategyGuide.md`](../GodsTrainer/docs/StrategyGuide.md), and [`GodsTrainer/README.md`](../GodsTrainer/README.md).
- Colinossus / Classicgaming *Gods* Shrine & Walkthrough (cross-checked against the `DGROUP:0x7FCA` rule table).
- Wikipedia, *Gods (video game)*: <https://en.wikipedia.org/wiki/Gods_(video_game)>.

**Confidence legend:** [Verified] = confirmed in the unpacked `GAME.EXE` binary and decompressed `LEV1A.MAP` / `OBJECTS.001` assets; [Reported] = secondary source.
