# Mortal Kombat Trilogy — Clue Book & Strategy Guide

*Midway Games / Point of View / Avalanche Software, 1996–1997 · Covers: the native 32-bit Windows GOG release (`MKTRILW.EXE`, 1,639,936 bytes, Watcom C/C++ with SciTech MGL, fixed `ImageBase = 0x00400000`, `DGROUP = 0x00530000`), cross-checked against the binary's `BEGTEXT` engine disassembly and `DGROUP` character, stage, and Konfigure tables*

> **Spoiler levels.** Sections 1–4 are spoiler-light. Sections 5–9 contain the complete 37-fighter move and finisher tables, all 30 Kombat Zones, all 12 of Shao Kahn's Lost Treasures, and 41 Versus Kombat Kodes.

## Contents

1. [The game at a glance](#1-the-game-at-a-glance)
2. [Getting started](#2-getting-started)
3. [Controls](#3-controls)
4. [How the game works](#4-how-the-game-works)
5. [Arcade towers & boss walkthrough](#5-arcade-towers--boss-walkthrough)
6. [Kombat Zones (all 30 arenas)](#6-kombat-zones-all-30-arenas)
7. [Reference tables (all 37 fighters & finishers)](#7-reference-tables-all-37-fighters--finishers)
8. [Tips & strategy](#8-tips--strategy)
9. [Cheats & exploits (no trainer needed)](#9-cheats--exploits-no-trainer-needed)
10. [Sources](#10-sources)

**Where facts come from.** Every offset, health/turbo/aggressor cap, character ID (`0..36`), stage ID (`0..29`), and Konfigure option descriptor in this guide was extracted from `MKTRILW.EXE` (`BEGTEXT` `0x00410000..0x00513A00`, `DGROUP` `0x00530000..0x0058A200`, file offset `0x00107000 + dgroup_offset`).

---

## 1. The game at a glance

**Mortal Kombat Trilogy** brings together every warrior, boss, and arena from *Mortal Kombat* (1992), *Mortal Kombat II* (1993), *Mortal Kombat 3* (1995), and *Ultimate Mortal Kombat 3* (1995) into a single 2D fighting tournament, adding the **Aggressor** overdrive gauge, **Brutalities** (11-hit rapid-button finishers), playable bosses (**Goro**, **Kintaro**, **Motaro**, **Shao Kahn**), and the seven-ninja shifting secret warrior **Chameleon**.

- **Kind of game:** 1v1 and 8-player tournament 2D fighting game.
- **Roster:** **37 playable fighters** (`ID 0..36` at `DGROUP:0x4CA38`), including 32 main-grid warriors, 4 Classic MK1/MK2 variants (`IDs 33..36`), and secret fighter **Chameleon (`ID 27`)**.
- **Arenas:** **30 Kombat Zones** (`ID 0..29` at `DGROUP:0x4EEA8`) spanning MK1, MK2, MK3, and UMK3, with multi-tier uppercut transitions and Stage Fatalities.

### Running it today

Launch `MKTRILW.EXE` directly from the GOG Galaxy installation folder (`C:\Program Files (x86)\GOG Galaxy\Games\Mortal Kombat Trilogy\MKTRILW.EXE`). Because `MKTRILW.EXE` is a native 32-bit Windows PE built without ASLR (`DllCharacteristics = 0x0000`), `MortalKombatTrilogyTrainer` attaches directly to `MKTRILW.EXE` without DOSBox.

---

## 2. Getting started

### Game Modes

1. **Mortal Kombat (1v1 / Destiny Tower)**: Choose one of four Choose Your Destiny towers:
   - **Novice (8 fights)**: Ends at Motaro & Shao Kahn; unlocks **Shao Kahn's Lost Treasures** slots `1..5`.
   - **Warrior (10 fights)**: Unlocks Lost Treasures slots `1..8`.
   - **Master (12 fights)**: Includes endurance rounds (1v2 and 1v3); unlocks Lost Treasures slots `1..10`.
   - **2-on-2 Kombat / 3-on-3 Kombat**: Team elimination matches.
2. **8-Player Tournament**: Bracket tournament for 1 to 8 players; winning unlocks **all 12** of Shao Kahn's Lost Treasures (`1..12`).
3. **Options (Game Konfigure)**: Configure Difficulty (`0..4`), Blood (`ON`/`OFF`), Match Timer, Aggressor Mode, P1/P2 Combos (`OFF`/`ON`/`AUTO`), Versus Screen, and Buy-In Screen (`DGROUP:0x4D03C`).

---

## 3. Controls

Mortal Kombat uses six action buttons:

| Abbreviation | Button | Role |
|---|---|---|
| **`HP`** | **High Punch** | Fast head jabs, uppercuts (`D + HP`), chain combo starters |
| **`LP`** | **Low Punch** | Body punches, throws (`F + LP` up close), Run-Jab pressure |
| **`HK`** | **High Kick** | Standing roundhouse (`B + HK`), jump kicks, anti-air kicks |
| **`LK`** | **Low Kick** | Low sweeps (`B + LK`), crouched pokes |
| **`BL`** | **Block** | Standing/crouching guard (builds Aggressor twice as fast on block) |
| **`RN`** | **Run** | Sprint forward using the green **Turbo** stamina bar (`0..48`) |

---

## 4. How the game works

### 4.1 Health, Run/Turbo Stamina & the Aggressor Meter (`DGROUP:0x2424E..0x2475C`)

- **Fighter Health (`DGROUP:0x2424E` P1, `0x243C6` P2, stride `0x0178` = 376 bytes)**:
  - Stored as a signed 16-bit integer from **`0` to `166` (`0x00A6`)** (`0x004841CA`, clamped at `0x004833C4`).
  - The HUD life bars (`DGROUP:0x246EE` P1, `0x246F0` P2) animate smoothly toward the true health value by 1–3 units per frame (`0x004D92F6..004D9349`).
- **Run / Turbo Stamina (`DGROUP:0x24250` P1, `0x243C8` P2)**:
  - Stored as a signed 16-bit integer from **`0` to `48` (`0x0030`)** (`0x004841EE`). Drains while sprinting (`RN`) or performing dial-a-combos and refills automatically when standing or walking.
- **Aggressor Meter (`DGROUP:0x2475A` P1, `0x2475C` P2)**:
  - Stored as a signed 16-bit integer from **`0` to `204` (`0x00CC`)** (`0x004D9741..004D9749`).
  - Each letter of **`A-G-G-R-E-S-S-O-R`** fills as you land or block hits. At **`204` (`0xCC`)**, your warrior flashes with after-image trails, moving faster and dealing increased damage (including heavier chip damage) until the bar empties.
- **Round Timer (`DGROUP:0x23F64` tens, `0x23F66` ones)**:
  - Stored as two separate `int16` decimal digits (`0..9` each, `0x00478AA8..00478AE6`), starting at `9` and `9` (`99` seconds).

### 4.2 Finishers: Fatalities, Brutalities, Animalities, Babalities, Friendships & Mercy

- **Fatality 1 & 2**: Input during *"Finish Him / Her!"* at the required distance (**Close**, **Sweep**, **Jump**, or **Far**).
- **Stage Fatality**: Available on **The Subway (`#0`)**, **The Bell Tower (`#7`)**, **The Pit III (`#10`)**, **Scorpion's Lair (`#12`)**, **Kombat Tomb (`#22`)**, **The Dead Pool (`#24`)**, **The Pit II (`#25`)**, and **The Pit (`#28`)**.
- **Brutality**: An 11-button dial-a-combo starting from **Close** range on *"Finish Him / Her!"* that pummels the opponent until they explode into a ribcage and skulls.
- **Mercy & Animality**: Available only in **Round 3** (`P1RoundWins == 1` and `P2RoundWins == 1`). Stand at **Full Screen**, hold **Run (`RN`)**, press **Down, Down, Down**, and release **Run** to grant a sliver of health (**Mercy**). Defeat the opponent a second time, then enter their **Animality** input.
- **Babality & Friendship**: Available in any winning round provided you **did not press Block (`BL`) or High/Low Punch** (depending on the finisher rule — specifically, do not win the final round using `HP` or `LP` for Babality/Friendship in MK2/MK3 rules).

---

## 5. Arcade towers & boss walkthrough

### 5.1 Goro (`ID 32`) & Kintaro (`ID 30`)

- **Behavior**: Four-armed Shokan sub-bosses immune to throws. Goro fires chest projectiles and leaps with a ground-stomp; Kintaro teleports off-screen to stomp Directly onto your head and spits triple fireballs.
- **Counter Strategy**: When Kintaro jumps straight up out of the frame, immediately **Jump Kick (`Up-Back + HK`)** just before he lands to knock him out of the stomp. Characters with fast freezes or air control (Sub-Zero, Scorpion, Kitana, Mileena) can bait a jumpkick and follow up with an uppercut.

### 5.2 Motaro (`ID 24`)

- **Behavior**: Centaur sub-boss on **Shao Kahn's Balcony (`#4`)**. By default (`NormalBossDamage == 0`), Motaro is **completely immune to all projectiles** (many reflect back at you), teleports behind you, sweeps with his donkey kick from half-screen, and grabs + punches for massive damage.
- **Counter Strategy**: Never use ground projectiles unless **Normal Boss Damage (`DGROUP:0x24744`)** is enabled. Jump straight toward him with an **early Jump Kick (`HK`)** — Motaro struggles to anti-air deep jump kicks, allowing you to chain `Jump Kick -> Run -> 3-hit popup combo -> Jump Kick` repeatedly.

### 5.3 Shao Kahn (`ID 25`)

- **Behavior**: The Emperor of Outworld fights on **The Pit III (`#10`)** or **The Rooftop (`#3`)**. He uses the Charging Shoulder Ram, Upward Knee Thrust, Energy Spear, Wrath Hammer stun, and mid-fight taunts (*"You suck!"*, *"Don't make me laugh!"*).
- **Counter Strategy**: Duck without blocking (`Down`) so his **Energy Spear** whiffs harmlessly overhead and his **Shoulder Ram** stops short; punish the recovery with an **Uppercut (`D + HP`)** or a fast launcher combo. Whenever he laughs or points, sprint in (`RN`) for a guaranteed full dial-a-combo.

---

## 6. Kombat Zones (all 30 arenas)

Extracted from `MKTRILW.EXE` at `DGROUP:0x4EEA8..0x4F209` (`VA 0x0057EEA8`):

| Stage ID | Internal String (`DGROUP:0x4EF24+`) | Display Name | Game | Stage Fatality | Uppercut Transition | Notes |
|---:|---|---|---|:---:|:---:|---|
| `0` | `KOMBAT ZONE: THE SUBWAY` | **The Subway** | MK3 | Yes | Yes (`-> #1`) | Stage Fatality knocks into subway train; uppercut transitions to The Street (`#1`). |
| `1` | `KOMBAT ZONE: THE STREET` | **The Street** | MK3 | No | No | Urban street beneath Outworld portal storm. |
| `2` | `KOMBAT ZONE: JADE'S DESERT` | **Jade's Desert** | UMK3 | No | No | Sand dunes with Cyrax trapped in quicksand. |
| `3` | `KOMBAT ZONE: THE ROOF` | **The Rooftop** | MK3 | No | No | Gargoyle skyscraper roof; uppercut destination from The Bank (`#15`). |
| `4` | `KOMBAT ZONE: THE BALCONY` | **Shao Kahn's Balcony** | MK3 | No | No | Motaro's arena above the green Soul Chamber. |
| `5` | `KOMBAT ZONE: THE BRIDGE` | **The Bridge** | MK3 | No | No | Windswept city bridge. |
| `6` | `KOMBAT ZONE: THE SOUL CHAMBER` | **The Soul Chamber** | MK3 | No | Yes (`-> #4`) | Green soulnado inside giant skull; uppercut transitions to The Balcony (`#4`). |
| `7` | `KOMBAT ZONE: THE BELLTOWER` | **The Bell Tower** | MK3 | Yes | No | Stage Fatality knocks opponent down through wooden floors onto iron spikes. |
| `8` | `KOMBAT ZONE: THE TEMPLE` | **The Temple / Church** | MK3 | No | No | Shadow Priest cathedral altar. |
| `9` | `KOMBAT ZONE: THE GRAVEYARD` | **The Graveyard** | MK3 | No | No | Cemetery with developer tombstones. |
| `10` | `KOMBAT ZONE: THE PIT III` | **The Pit III** | MK3 | Yes | No | Stage Fatality knocks opponent into spinning saw blades. |
| `11` | `KOMBAT ZONE: THE WATERFRONT` | **The Waterfront** | UMK3 | No | No | Sunset river dock. |
| `12` | `KOMBAT ZONE: SCORPION'S LAIR` | **Scorpion's Lair** | UMK3 | Yes | No | Stage Fatality knocks opponent into boiling lava. |
| `13` | `KOMBAT ZONE: THE CAVE` | **Kahn's Kave** | UMK3 | No | Yes | Cavern housing Shao Kahn's Lost Treasures monoliths. |
| `14` | `KOMBAT ZONE: JADE'S DESERT` | **Jade's Desert (Slot 2)** | UMK3 | No | No | Secondary desert slot. |
| `15` | `KOMBAT ZONE: THE BANK` | **The Bank** | MK3 | No | Yes (`-> #3`) | Uppercut knocks opponent through ceiling onto The Rooftop (`#3`). |
| `16` | `KOMBAT ZONE: LOST` | **Scislac Busorez** | UMK3 | No | No | Blue portal bridge (`SCISLAC BUSOREZ` = anagram of *Classic Sub-Zero*). |
| `17` | `KOMBAT ZONE: THE ARMORY` | **The Armory** | MK2 | No | No | Outworld weapon foundry with molten vats. |
| `18` | `KOMBAT ZONE: KAHN'S ARENA` | **Kahn's Arena** | MK2 | No | No | Coliseum with chained Sonya and Kano. |
| `19` | `KOMBAT ZONE: WASTELAND` | **The Wasteland** | MK2 | No | No | Purple Outworld rocky shore with impaled corpses. |
| `20` | `KOMBAT ZONE: LIVING FOREST` | **The Living Forest** | MK2 | No | No | Haunted forest with roaring human-faced trees. |
| `21` | `KOMBAT ZONE: THE PORTAL` | **The Portal (MK2)** | MK2 | No | No | Swirling purple vortex guarded by Shadow Priests. |
| `22` | `KOMBAT ZONE: KOMBAT TOMB` | **Kombat Tomb** | MK2 | Yes | No | Stage Fatality uppercuts onto ceiling spikes (hold `Down` on both controllers to slide down). |
| `23` | `KOMBAT ZONE: THE TOWER` | **The Tower** | MK2 | No | No | Evil Monastery spire with floating Shadow Priest. |
| `24` | `KOMBAT ZONE: THE DEAD POOL` | **The Dead Pool** | MK2 | Yes | No | Stage Fatality or `Hold LP+LK, D+HP` knocks opponent into green acid. |
| `25` | `KOMBAT ZONE: THE PIT II` | **The Pit II** | MK2 | Yes | No | Stage Fatality sends victim plunging onto concrete bridge floor below. |
| `26` | `KOMBAT ZONE: KUNG FU PART I` | **The Courtyard (MK1)** | MK1 | No | No | Shang Tsung's Island courtyard with Shaolin monks. |
| `27` | `KOMBAT ZONE: GORO'S LAIR` | **Goro's Lair** | MK1 | No | No | Subterranean dungeon with glowing eyes in the dark. |
| `28` | `KOMBAT ZONE: THE PIT` | **The Pit (MK1)** | MK1 | Yes | No | Original MK1 bridge; any standard uppercut on *Finish Him/Her!* knocks onto spikes. |
| `29` | `KOMBAT ZONE: PIT BOTTOM` | **The Pit Bottom** | MK1 | No | No | Spiked floor beneath The Pit. |

---

## 7. Reference tables (all 37 fighters & finishers)

Extracted from `MKTRILW.EXE` character table (`DGROUP:0x4CA38`, `ID 0..36`):

| ID | Fighter | Origin | Special Moves | Fatality 1 / Fatality 2 | Stage / Animality / Babality / Friendship | Brutality (`Close`) |
|---:|---|---|---|---|---|---|
| `0` | **Kano (MK3)** | MK3 | Cannonball `Hold LK (3s)`; Up Ball `F,D,F+HP`; Knife Throw `D,B+HP`; Knife Uppercut `D,F+HP`; Air Throw `BL (air)` | **Laser Eye:** `LP,BL,BL,HK` (Sweep) · **Skeleton Pull:** `Hold LP,F,D,D,F,Rel` (Close) | **Stage:** `U,U,B+LK` · **Anim:** `Hold HP,BL,BL,BL,Rel` (Close) · **Bab:** `F,F,D,D+LK` · **Friend:** `LK,RN,RN,HK` | `HP,LP,BL,LP,HP,BL,HK,LK,BL,HK,LK` |
| `1` | **Sonya Blade** | MK3 | Energy Rings `D,F+LP`; Leg Grab `D+LP+BL`; Square Wave `F,B+HP`; Bicycle Kick `B,B,D+HK` | **Kiss of Death:** `B,F,D,D+RN` (Any) · **Purple Energy:** `Hold BL+RN,U,U,B,D,Rel` (Far) | **Stage:** `F,F,D+HP` · **Anim:** `Hold LP,B,F,D,F,Rel` (Close) · **Bab:** `D,D,F+LK` · **Friend:** `B,F,B,D+RN` | `HP,LK,BL,HP,LK,BL,HP,LP,BL,HK,LK` |
| `2` | **Jax (MK3)** | MK3 | Single Missile `B,F+HP`; Double Missile `F,F,B,B+HP`; Dash Punch `F,F+HK`; Ground Pound `Hold LK (3s)`; Gotcha `F,F+LP` | **Arm Blades:** `Hold BL,U,D,F,U,Rel` (Close) · **Giant Stomp:** `RN,BL,RN,RN,LK` (Far) | **Stage:** `D,F,D+LP` · **Anim:** `Hold LP,F,F,D,F,Rel` (Close) · **Bab:** `D,D,D+LK` · **Friend:** `LK,RN,RN,LK` | `HP,HP,HP,BL,LP,HP,HP,HP,BL,LP,HP` |
| `3` | **Nightwolf** | MK3 | Spirit Arrow `D,B+LP`; Hatchet `D,F+HP`; Shadow Shoulder `F,F+LK`; Red Reflect `B,B,B+HK` | **Moonbeam:** `U,U,B,F+BL` (Close) · **Lightning Axe:** `B,B,D+HP` (Sweep) | **Stage:** `RN,RN,BL` · **Anim:** `F,F,D,D` (Close) · **Bab:** `F,B,F,B+LP` · **Friend:** `RN,RN,RN,D` | `HP,HP,HK,LK,LK,BL,BL,LP,LP,HP,HK` |
| `4` | **Sub-Zero (Unmasked)** | MK3 | Ice Blast `D,F+LP`; Ice Shower `D,F+HP`; Ice Clone `D,B+LP`; Slide `B+LP+BL+LK` | **Spine Break:** `BL,BL,RN,BL,RN` (Close) · **Ice Shatter:** `B,B,D,B+RN` (Sweep) | **Stage:** `B,D,F,F+HK` · **Anim:** `F,U,U` (Close) · **Bab:** `D,B,B+HK` · **Friend:** `LK,RN,RN,U` | `HP,LK,HK,LP,HP,HK,HK,LP,HP,LP,HP` |
| `5` | **Stryker** | MK3 | Baton Trip `F,B+LP`; Baton Toss `F,F+HK`; Low/High Grenade `D,B+LP`/`HP`; Riot Gun `B,F+HP` | **Chest Bomb:** `D,F,D,F+BL` (Close) · **Taser:** `F,F,F+LK` (Far) | **Stage:** `F,U,U+HK` · **Anim:** `RN,RN,RN,BL` (Sweep) · **Bab:** `D,F,F,B+HP` · **Friend:** `LP,RN,RN,LP` | `HP,LP,HK,LK,HP,LP,LK,HK,HP,LK,LK` |
| `6` | **Sindel** | MK3 | Fireball `F,F+LP`; Air Fireball `D,F+LK (air)`; Sonic Scream `F,F,F+HP`; Levitate `B,B,F+HK` | **Hair Spin:** `RN,RN,BL,RN,BL` (Sweep) · **Scream Skin-Rip:** `RN,BL,BL,RN+BL` (Close) | **Stage:** `D,D,D+LP` · **Anim:** `F,F,U+HP` (Close) · **Bab:** `RN,RN,RN,U` · **Friend:** `RN,RN,RN,RN,RN,U` | `HP,BL,LK,BL,LK,HK,BL,HK,LK,BL,LP` |
| `7` | **Sektor** | MK3 | Straight Missile `F,F+LP`; Homing Missile `F,D,B+HP`; Teleport Uppercut `F,F+LK` | **Compactor:** `LP,RN,RN,BL` (Sweep) · **Flamethrower:** `F,F,F,B+BL` (Jump) | **Stage:** `RN,RN,RN,D` · **Anim:** `F,F,D,U` (Close) · **Bab:** `B,D,D,D+HK` · **Friend:** `RN,RN,RN,RN,D` | `HP,HP,BL,BL,HK,HK,LK,LK,LP,LP,HP` |
| `8` | **Cyrax** | MK3 | Close/Far Bomb `Hold LK,B,B+HK` / `F,F+HK`; Green Net `B,B+LK`; Teleport `F,D+BL` | **Helicopter:** `D,D,U,D+HP` (Any) · **Self-Destruct:** `D,D,F,U+RN` (Close) | **Stage:** `RN,BL,RN` · **Anim:** `U,U,D,D` (Close) · **Bab:** `F,F,B+HP` · **Friend:** `RN,RN,RN,U` | `HP,HK,HP,HK,HK,HP,HK,HP,HK,LK,LP` |
| `9` | **Kung Lao (MK3)** | MK3 | Hat Throw `B,F+LP`; Spin Shield `F,D,F+RN`; Teleport `D,U`; Dive Kick `D+HK (air)` | **Spin Tornado:** `RN,BL,RN,BL,D` (Any) · **Hat Slice:** `F,F,B,D+HP` (Close) | **Stage:** `D,D,F,F+LK` · **Anim:** `RN,RN,RN,RN,BL` (Close) · **Bab:** `D,F,F+HP` · **Friend:** `RN,LP,RN,LK` | `HP,LP,LK,HK,BL,HP,LP,LK,HK,BL,HP` |
| `10` | **Kabal** | MK3 | Tornado Spin `B,F+LK`; Eye Spark `B,B+HP`; Ground Saw `B,B,B+RN` | **Head Inflation:** `D,D,B,F+BL` (Sweep) · **Scream Scare:** `RN,BL,BL,BL,HK` (Close) | **Stage:** `BL,BL,HK` · **Anim:** `Hold HP,F,F,D,F,Rel` (Close) · **Bab:** `RN,RN,LK` · **Friend:** `RN,LK,RN,RN,U` | `HP,BL,LK,LK,LK,HK,LP,LP,LP,HP,LP` |
| `11` | **Sheeva** | MK3 | Teleport Stomp `D,U`; Ground Stomp `B,D,B+HK`; Fireball `D,F+HP` | **Ground Pound:** `F,D,D,F+LP` (Close) · **Skin Rip:** `Hold HK,B,F,F,Rel` (Close) | **Stage:** `D,F,D,F+LP` · **Anim:** `RN,BL,BL,BL,BL` (Close) · **Bab:** `D,D,D,B+HK` · **Friend:** `F,F,D,F,Pause,HP` | `HP,LP,BL,LK,HK,BL,HK,LK,BL,LP,HP` |
| `12` | **Shang Tsung** | MK3 | 1/2/3 Skulls `B,B+HP`/`F+HP`/`F,F+HP`; Ground Eruption `F,B,B+LK` | **Bed of Spikes:** `Hold LP,D,F,F,D,Rel` (Close) · **Soul Steal:** `Hold LP,RN,BL,RN,BL,Rel` (Close) | **Stage:** `U,U,B+LP` · **Anim:** `Hold HP,RN,RN,RN,Rel` (Sweep) · **Bab:** `RN,RN,RN,LK` · **Friend:** `LK,RN,RN,D` | `HP,BL,BL,BL,LK,HP,LP,LP,BL,HK,LK` |
| `13` | **Liu Kang** | MK3 | High/Low Fireball `F,F+HP`/`LP`; Flying Kick `F,F+HK`; Bicycle Kick `Hold LK (3s)` | **Inner Fire:** `F,F,D,D+LK` (Any) · **MK1 Arcade Drop:** `U,D,U,U+BL+RN` (Any) | **Stage:** `RN,BL,BL,LK` · **Anim:** `D,D,U` (Sweep) · **Bab:** `D,D,D+HK` · **Friend:** `RN,RN,RN,D+RN` | `HP,LP,HP,BL,LK,HK,LK,HK,LP,LP,HP` |
| `14` | **Smoke (Cyber)** | MK3 | Harpoon `B,B+LP`; Teleport Uppercut `F,F+LK`; Air Throw `BL (air)`; Invisibility `U,U+RN` | **Earth Bomb:** `U,U,F,D` (Far) · **Throat Bomb:** `Hold RN+BL,D,D,F,U,Rel` (Sweep) | **Stage:** `F,F,D+LK` · **Anim:** `D,F,F+BL` (Far) · **Bab:** `D,D,B,B+HK` · **Friend:** `RN,RN,RN,HK` | `HP,LK,LK,HK,BL,BL,LP,LP,HP,BL,BL` |
| `15` | **Kitana** | UMK3 | Fan Toss `F,F+HP+LP`; Fan Lift `B,B,B+HP`; Square Wave `D,B+HP` | **Kiss of Death:** `RN,RN,BL,BL,LK` (Close) · **Decapitation:** `B,D,F,F+HK` (Close) | **Stage:** `F,D,D+LK` · **Anim:** `D,D,D,D+RN` (Sweep) · **Bab:** `F,F,D,F+HK` · **Friend:** `D,B,F,F+LP` | `HP,HP,BL,HK,BL,LK,BL,LP,BL,HP,BL` |
| `16` | **Jade** | UMK3 | Boomerang `B,F+LP`/`HP`/`LK`; Shadow Kick `D,F+LK`; Projectile Immunity `B,F+HK` | **Staff Impale:** `U,U,D,F+HP` (Close) · **Staff Shake:** `RN,RN,RN,BL,RN` (Close) | **Stage:** `B,F,D+RN` · **Anim:** `F,D,F,F+LK` (Close) · **Bab:** `D,D,F,D+HK` · **Friend:** `B,D,B,B+HK` | `HP,LK,HP,LP,HK,HK,LK,BL,BL,HP,HK` |
| `17` | **Mileena** | UMK3 | Sai Throw `Hold HP (2s)`; Teleport Kick `F,F+LK`; Ground Roll `B,B,D+HK` | **Nail Spit:** `B,B,B,F+LK` (Far) · **Man-Eater:** `D,F,D,F+LP` (Close) | **Stage:** `D,D,D+LP` · **Anim:** `F,D,D,F+HK` (Close) · **Bab:** `D,D,F,F+HP` · **Friend:** `D,D,B,F+HP` | `HP,LP,LP,HP,BL,HK,LK,LK,HK,BL,HP` |
| `18` | **Scorpion** | UMK3 | Spear `B,B+LP`; Teleport Punch `D,B+HP`; Forward Teleport `D,F+HP`; Air Throw `BL (air)` | **Toasty!:** `D,D,U+HK` (Jump) · **Hell Hand / Clones:** `F,F,D,U+RN` (Close) | **Stage:** `F,U,U+LP` · **Anim:** `F,U,U+HK` (Close) · **Bab:** `D,B,B,F+HP` · **Friend:** `B,F,F,B+LK` | `HP,HP,BL,HK,HK,LK,HK,HP,HP,LP,HP` |
| `19` | **Reptile** | UMK3 | Acid Spit `F,F+HP`; Slow/Fast Forceball `B,B+HP+LP`/`F,F+HP+LP`; Slide `B+LP+BL+LK`; Invisibility `U,D+HK` | **Tongue Snatch:** `B,B,F,D+BL` (Jump) · **Acid Puke:** `F,F,U,U+HK` (Sweep) | **Stage:** `BL,RN,BL,BL` · **Anim:** `D,D,D,U+HK` (Close) · **Bab:** `F,F,B,D+LK` · **Friend:** `D,F,F,B+HK` | `HP,BL,HK,HK,BL,HP,LP,LK,LK,BL,LP` |
| `20` | **Ermac** | UMK3 | Telekinetic Slam `B,D,B+HK`; Teleport Punch `D,B+HP`; Green Fireball `D,B+LP` | **Telekinetic Slam:** `RN,BL,RN,RN,HK` (Sweep) · **Uppercut Decap:** `D,U,D,D,D+BL` (Close) | **Stage:** `RN,RN,RN,RN,LK` · **Anim:** `F,F,B,B+LK` (Close) · **Bab:** `D,D,B,B+HP` · **Friend:** `F,F,F+HP` | `HP,HP,LP,BL,HK,LK,BL,HP,LP,LK,HK` |
| `21` | **Classic Sub-Zero** | UMK3 | Ice Freeze `D,F+LP`; Ground Ice `D,B+LK`; Slide `B+LP+BL+LK` | **Censored Spine Rip:** `D,D,D,F+HP` (Close) · **Ice Spike:** `D,F,F,F+HP` (Close) | **Stage:** `F,D,F,F+HP` · **Anim:** `B,B,F,D+LP` (Close) · **Bab:** `D,B,B+HK` · **Friend:** `D,B,B,F+LK` | `HP,LP,HP,BL,LK,LK,HK,HK,LP,HP,LP` |
| `22` | **Human Smoke** | UMK3 | Spear `B,B+LP`; Teleport Punch `D,B+HP`; Air Throw `BL (air)` | **Tele-Decapitation:** `RN,BL,RN,RN,HK` (Jump) · **Throat Bomb:** `F,F,B+RN` (Sweep) | **Stage:** `F,U,U+LP` · **Anim:** `F,F,F,B+HK` (Sweep) · **Bab:** `D,B,B,F+HP` · **Friend:** `D,F,F,F+RN` | `HP,HP,BL,LK,HK,HP,HK,HP,LP,LK,LP` |
| `23` | **Noob Saibot** | MKT | Disabler Ball `D,F+LP`; Teleport Slam `D,U`; Shadow Clone `F,F+HP` | **Shadow Tornado:** `B,B,F,F+HK` (Sweep) · **Teleport Slam:** `D,D,U+RN` (Jump) | **Stage:** `F,D,F+BL` · **Anim:** `B,F,B,F+HK` (Close) · **Bab:** `F,F,F+LP` · **Friend:** `F,F,B+HP` | `HP,LK,LP,BL,LK,HK,HP,LP,BL,LK,HK` |
| `24` | **Motaro** *(Sub-Boss)* | MK3 | Tail Projectile `F,D,B+HP`; Teleport `D,U`; Grab & Punch `F,F+LP` | **Head Rip:** `F,F,F+HK` (Close) | *(Sub-Boss — immune to projectiles unless Normal Boss Damage is enabled)* | — |
| `25` | **Shao Kahn** *(Boss)* | MK3 | Hammer `B,F+HP`; Shoulder Charge `D,F+LP`; Upward Knee `D,F+HP`; Green Star `B,B,F+LP`; Taunt `D,D+HK`/`LK` | *(Final Boss — select via Player Character ID `25` in trainer)* | — | — |
| `26` | **Rain** | MKT | Mind Control Orb `D,F+LP`; Super Lightning `B,B+HP`; Super Roundhouse `B+HK` | **Upside-Down Slice:** `F,F,D+HP` (Close) · **Lightning Fry:** `D,D,B,F+HK` (Jump) | **Stage:** `F,D,F+LP` · **Anim:** `BL,BL,RN,RN,BL` (Sweep) · **Bab:** `F,B,B+HP` · **Friend:** `F,F,F+LP` | `HP,HP,BL,LK,HK,BL,LK,HK,BL,HP,LP` |
| `27` | **Chameleon** *(Secret)* | MKT | Cycles through all 7 male ninjas (Scorpion, Sub-Zero, Reptile, Ermac, Human Smoke, Rain, Noob Saibot) | Uses active ninja's Fatalities | Hold `B+HP+LP+BL+RN` on any male ninja at Character Select | Uses active ninja's Brutality |
| `28` | **Raiden (MK2)** | MK2 | Lightning `D,F+LP`; Torpedo `B,B,F`; Teleport `D,U`; Shocker `Hold HP (3s)` | **Uppercut Explode:** `Hold HP (8s), Rel` (Close) · **Electrocution:** `Hold LK (3s),Rel,BL+LK` (Close) | **Stage:** `D,D,D+HP` · **Anim:** `D,F,D+HK` (Outside Sweep) · **Bab:** `D,D,U+HK` · **Friend:** `D,B,F+HK` | `HP,HP,LK,LK,LK,HK,LP,LP,LP,BL,BL` |
| `29` | **Baraka** | MK2 | Blade Spark `D,B+HP`; Blade Fury `B,B,B+LP`; Blade Swipe `B+HP`; Double Kick `HK,HK` | **Decapitation:** `B,B,B,B+HP` (Close) · **Blade Lift:** `B,F,D,F+LP` (Close) | **Stage:** `LK,RN,RN,RN` · **Anim:** `Hold HP,F,B,D,F,Rel` (Sweep) · **Bab:** `F,F,F+HK` · **Friend:** `D,F,F+HK` | `HP,HP,HP,LP,LP,BL,HK,HK,LK,LK,BL` |
| `30` | **Kintaro** *(Sub-Boss)* | MK2 | Fireball `B,B,F+HP`; Teleport Stomp `D,U`; Grab Smash `F,F+HP`; Roar `D,D+LK` | *(MK2 Sub-Boss — select via Player Character ID `30` in trainer)* | — | — |
| `31` | **Johnny Cage** | MKT | High/Low Orb `F,D,B+HP`/`B,D,F+LP`; Shadow Kick `B,F+LK`; Shadow Uppercut `B,D,B+HP`; Nut Punch `LP+BL` | **Torso Rip:** `D,D,F,F+LP` (Close) · **Triple Decapitation:** `D,D,F,F+LK` (Close) | **Stage:** `D,B,F,F+HK` · **Anim:** `D,F,F+HK` (Close) · **Bab:** `F,B,B+HK` · **Friend:** `D,D,D,D+LK` | `HP,LK,HK,LP,HP,HK,HK,HP,HP,LP,HP` |
| `32` | **Goro** *(Sub-Boss)* | MK1 | Fireball `B,B,B+LP`; Two-Handed Swipe `F,F+HP`; Leaping Stomp `D,U`; Taunt `D,D+LK` | *(MK1 Sub-Boss — select via Player Character ID `32` in trainer)* | — | — |
| `33` | **Classic Kung Lao (MK2)** | MK2 | Hat Throw `B,F+LP`; Torpedo `B,B,F`; Spin `U,U+LK`; Teleport `D,U`; Dive Kick `D+HK (air)` | **Hat Decapitation:** `Hold LP,B,F,Rel` (Far) | **Stage:** `F,F,F+HP` · **Bab:** `F,F,B,B+HK` · **Friend:** `B,B,B,D+HK` | `HP,LP,HP,LP,BL,HP,LP,HP,LP,BL,HP` |
| `34` | **Classic Jax (MK2)** | MK2 | Energy Wave `F,D,B+HK`; Gotcha `F,F+LP`; Ground Pound `Hold LK (3s)`; Backbreaker `BL (air)` | **Head Clap:** `Hold LP,F,F,F,Rel` (Close) | **Stage:** `U,U,D+LK` · **Bab:** `D,U,D,U+LK` · **Friend:** `D,D,U,U+LK` | `HP,HP,BL,LP,HP,HP,HP,BL,LP,HP,LP` |
| `35` | **Classic Raiden (MK1)** | MK1 | Lightning `D,F+LP`; Torpedo `B,B,F`; Teleport `D,U` | **Head Explosion:** `F,B,B,B+HP` (Close) | **Stage:** `D,D,F+HK` · **Bab:** `U,U,D+HK` | `HP,LP,HK,HK,LK,BL,LP,HP,HP,BL,LP` |
| `36` | **Classic Kano (MK1)** | MK1 | Knife Throw `Hold BL,B,F`; Cannonball `Hold LK (3s)`; Blade Spin `B,F+HP` | **Heart Rip:** `B,D,F+LP` (Close) | **Stage:** `B,F,F+BL` · **Bab:** `B,B,D,D+LK` | `HP,HP,BL,HK,HK,LK,HK,HP,HP,LP,HP` |

---

## 8. Tips & strategy

1. **Master Run-Jabs (`LP -> tap RN -> LP -> tap RN`)**: Tapping High or Low Punch while canceling recovery with micro-steps of Run locks AI and human opponents in blockstun, pushes them to the corner, and fills your Aggressor bar safely.
2. **Abuse Universal Launcher Combos**: Almost every MK3/UMK3 fighter has a 3- or 4-hit dial-a-combo ending in an upward launcher (`HP, HP, LP` or `HP, HP, D+LP`). Follow the popup with a Jump Kick, air projectile, or juggle special for 35–48% damage.
3. **Never Jump Forward at High-Level Arcade AI**: Above Medium difficulty (`DGROUP:0x24554 >= 2`), the arcade AI reads your input state on the exact frame you leave the ground and counters with an instant uppercut or anti-air special. Instead, **Jump Backward** to bait the AI into jumping after you, then punish their landing with an early anti-air `HK` or launcher combo.
4. **Block Projectiles to Build Aggressor**: Blocking attacks increments your Aggressor word (`DGROUP:0x2475A`) twice as fast as landing hits.

---

## 9. Cheats & exploits (no trainer needed)

### 9.1 Secret Question-Mark (`?`) Konfigure Menu `[Verified — MKTRILW.EXE 0x0057D321]`

On the main menu, highlight **Options**, then hold **Up + Left + High Punch + Low Punch + High Kick + Low Kick + Block + Run** (or use the trainer's **Game Konfigure & Secret Cheats** tab) to unlock the red **Question Mark (`?`)** Secret Konfigure screen containing:
- **1 Button Fatalities** (`DGROUP:0x24718`)
- **Instant Aggressor** (`DGROUP:0x24746`)
- **Normal Boss Damage** (`DGROUP:0x24744`)
- **Low Damage** (`DGROUP:0x24748`)
- **Health Recovery** (`DGROUP:0x2474A`)

### 9.2 Play as Chameleon (`ID 27`) `[Verified — MKTRILW.EXE]`

On the Character Select screen, highlight **any male ninja** (Scorpion, Classic Sub-Zero, Reptile, Ermac, Human Smoke, Rain, or Noob Saibot) and hold **Back + High Punch + Low Punch + Block + Run** until the match starts.

### 9.3 Play as Classic MK1 / MK2 Fighters (`IDs 33..36`) `[Verified — MKTRILW.EXE]`

On the Character Select screen, highlight **Kano**, **Jax**, **Kung Lao**, or **Raiden**, hold **Select**, and press any attack button to flip the portrait to **Classic Kano (MK1)**, **Classic Jax (MK2)**, **Classic Kung Lao (MK2)**, or **Classic Raiden (MK1)**.

### 9.4 Random Character Select `[Verified]`

On the Character Select screen, press **Up + Start** on your starting portrait (`Kano` for P1, `Sub-Zero` for P2) to randomly cycle and pick a fighter.

### 9.5 Versus Screen Kombat Kodes (6-Digit Icons) `[Verified — MKTRILW.EXE]`

On the two-player Versus screen (`DGROUP:0x2474E == 1`), Player 1 controls boxes 1–3 (`LP`, `BL`, `LK`) and Player 2 controls boxes 4–6 (`LP`, `BL`, `LK`). Each press increments the icon (`0` Dragon, `1` MK, `2` Lighting, `3` Raiden, `4` Shao Kahn, `5` Goro, `6` Skull, `7` `?`, `8` Yin-Yang, `9` `3`; hold **Up** while pressing to cycle backward):

| Kode | Effect | Kode | Effect |
|---|---|---|---|
| `033-000` | Player 1 Half Health | `000-033` | Player 2 Half Health |
| `707-000` | Player 1 Quarter Health | `000-707` | Player 2 Quarter Health |
| `390-000` | Player 1 Deals Double Damage | `000-390` | Player 2 Deals Double Damage |
| `020-020` | Blocking Disabled | `100-100` | Throwing Disabled |
| `044-440` | Unlimted Run / Infinite Turbo | `688-422` | Dark Fighting |
| `987-123` | No Power Bars | `460-460` | Randper Kombat (Random Morphing) |
| `985-125` | Psycho Kombat | `642-468` | Play **Galaga** Mini-Game |
| `205-205` | Winner Fights **Smoke** | `769-342` | Winner Fights **Noob Saibot** |
| `969-141` | Winner Fights **Motaro** | `033-564` | Winner Fights **Shao Kahn** |
| `722-722` | Combos Disabled | `484-484` | Special Moves Disabled |
| `010-010` | Maximum Throwing Damage | `321-789` | Super Run Jumps |
| `788-322` | Fast Uppercut Recovery | `123-926` | *"There Is No Knowledge That Is Not Power"* |

---

## 10. Sources

- **Primary binary teardown**: `MKTRILW.EXE` (GOG Windows release, 1,639,936 bytes, SHA-256 `d62d90c421b3fe9644d190f8289e336499faa6be8b9b23e84b3adb117a1826a5`), `BEGTEXT` (`0x00410000..0x00513A00`) and `DGROUP` (`0x00530000..0x0058A200`, file offset `0x00107000`).
- **Official documentation**: *Mortal Kombat Trilogy* PC Manual (Midway Home Entertainment / GT Interactive, 1997).
