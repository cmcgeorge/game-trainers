# Mortal Kombat Trilogy — Clue Book & Strategy Guide

*Midway / Point of View, 1997 (PC port of the 1996 PlayStation game) · Covers: the native Windows version sold by GOG (`MKTRILW.EXE`). The PlayStation, Saturn and MS-DOS versions share almost everything here; the Nintendo 64 version is a different game in many details, and those differences are marked*

> **Spoiler levels.** Sections 1–4 are spoiler-light. Section 5 lists every tower opponent and every treasure. Sections 7 and 9 give every move, finisher and code.

## Contents

1. [The game at a glance](#1-the-game-at-a-glance)
2. [Getting started](#2-getting-started)
3. [Controls](#3-controls)
4. [How the game works](#4-how-the-game-works)
5. [Walkthrough: towers, bosses and treasures](#5-walkthrough-towers-bosses-and-treasures)
6. [Maps: the Kombat Zones](#6-maps-the-kombat-zones)
7. [Reference](#7-reference)
8. [Tips & strategy](#8-tips--strategy)
9. [Cheats & exploits (no trainer needed)](#9-cheats--exploits-no-trainer-needed)
10. [Sources](#10-sources)

**Where facts come from.** Two kinds of evidence were compared. The first is the PC game itself: its program code and data tables, marked *(game code)*. The second is published material: the fan site **MKKomplete**, a 1996 PlayStation FAQ by **Rain**, the official **Brady** strategy guide, and fan pages listed in section 10. **[Verified]** means the game's own code or data confirms it, or two independent sources agree. **[Reported]** means one source only. Nothing here was play-tested for this guide.

---

## 1. The game at a glance

*Mortal Kombat Trilogy* collects the fighters and arenas of the first three games and *Ultimate Mortal Kombat 3* into one 2D fighter. It adds a power-up bar called **Aggressor**, an eleven-button finisher called a **Brutality**, four playable bosses, and new or restored moves for many characters.

- **Kind of game:** one-on-one 2D fighter, best of three rounds, for one or two players, plus two-on-two and an eight-player tournament.
- **Fighters:** 37. The select screen shows 32 (28 regular fighters and four bosses). Four "classic" versions and the secret ninja Chameleon are reached with extra inputs (§9.1).
- **Arenas:** 29 that you can choose, plus a final-boss version of the Pit III.
- **Goal alone:** climb one of four towers, beat Shao Kahn at the top (usually after Motaro), then open a box in Shao Kahn's treasure room.

### Version notes

| Version | What is different |
| --- | --- |
| **Windows and MS-DOS** | Ported from the PlayStation game by Point of View; loads faster *(Wikipedia)*. The two PC builds take slightly different command-line switches (§9.1) |
| **PlayStation, Saturn** | Same roster, codes and treasures as the PC. Early PlayStation discs have infinite combos and bugs that later revisions removed *(Wikipedia)* |
| **Nintendo 64** | Different roster (no Goro, Kintaro or classic fighters; Khameleon instead of Chameleon), a 3-on-3 mode, 24 treasures, and many Kombat Kodes that **do nothing on PC** (§9.1) |

### Running it today

GOG lists Windows 10 and 11 as supported *(GOG store page)*. The game starts directly, without DOSBox. GOG adds two helpers *(package files)*:

- **DirectX Settings**, a second entry next to Play in GOG Galaxy (`dxcfg.exe` in the game folder), for display options such as window size and scaling.
- A controller layer with ready-made profiles for Xbox, DualShock, DualSense, Logitech and 8BitDo pads, set up in `dixi.ini`.

| Problem | What to try | Tag |
| --- | --- | --- |
| No sound, or crackling | Start with `/nosfx` or `/nocdda` to find out whether effects or music are at fault | [Verified — the game's own usage text] |
| Keyboard does nothing | In `dixi.ini`, change `keyboardandmouse = FALSE` to `TRUE` | [Reported — GOG forum] |
| Number pad or Enter not recognised | Remap those actions to letter keys in *Options ▸ Keyboard Setup* | [Reported — GOG forum] |
| Pad has no Start button | Assign Start yourself in *Options ▸ Gamepad Setup* | [Reported — GOG forum] |
| Crashes | A fan-made "Kommunity Patch" claims to fix over 200 crashes, the frame rate and music playback. It is unofficial, and forum users report mixed results with controllers | [Reported — its GOG forum thread] |

---

## 2. Getting started

### Main menu *(game code)*

| Entry | What it is |
| --- | --- |
| **MORTAL KOMBAT** | One player against the towers; a second player can join for a versus match |
| **2 ON 2 KOMBAT** | Each side picks two fighters, who fight one after the other |
| **8 PLAYER KOMBAT** | A knockout tournament for eight. The winner opens any of the twelve treasure boxes |
| **OPTIONS** | See below |

The strategy guides also describe 3-on-3. That is the Nintendo 64 game; the PC menu has no such entry.

### Options *(game code)*

| Setting | Choices | Note |
| --- | --- | --- |
| Difficulty | Very Easy, Easy, Medium, Hard, Very Hard | Medium is the default |
| Blood | On, Off | |
| Timer | On, Off | Off removes the 99-second limit |
| Aggressor | On, Off | Off removes the power-up bar |
| Combos P1 / P2 | Off, On, Auto | Set separately for each player |
| Shang Tsung's Morphs | Anyone – Load, Limited – No Load | *Anyone* lets him become any fighter but the game must load them |
| Versus Screen | On, Off | **Leave it on** or you cannot enter Kombat Kodes |
| Buy In Screen, Select Screen, Match Recycle | On/Off or On/Fast | Skip or shorten screens between fights |
| SFX, CD Audio | | Sound and music |

A hidden extra block, the **`?`** menu, is covered in §9.1.

### Choosing a fighter

- The screen opens with player 1 on **Noob Saibot** and player 2 on **Rain** *(game code)*.
- The four **bosses are on the bottom row**: Goro, Shao Kahn, Motaro, Kintaro. Press Down from Sindel, Ermac, Classic Sub-Zero or Stryker. They need no code, but they have no finishers and never fill the Aggressor bar *(game code; MKKomplete)*.
- For a first run, pick a fighter whose main move is one short motion: Noob Saibot, unmasked Sub-Zero, Scorpion and Liu Kang all qualify. Section 9.2 explains why Noob is the easiest of all against the computer.

---

## 3. Controls

### Default keys (GOG version)

[Verified — the shipped control file + the game's own Keyboard Setup screen]

| Action | Player 1 | Player 2 |
| --- | --- | --- |
| Move / jump / duck | Arrow keys | A, D / W / S |
| **HP** High Punch | Numpad 4 | T |
| **LP** Low Punch | Numpad 1 | G |
| **HK** High Kick | Numpad 6 | U |
| **LK** Low Kick | Numpad 3 | J |
| **BL** Block | Numpad 2 | H |
| **RN** Run | Numpad 5 | Y |
| Select | Numpad 7 | Tab |
| Start (pause) | Enter | Space |

**Watch out for the Default button.** The *Default* button in Keyboard Setup loads a different set. It swaps Block and Run (player 1 Block Numpad 5, Run Numpad 2; player 2 Block Y, Run H) and moves player 2's Select to X and Start to Z. A 1990s PC tip page describes that older set, so it was probably the original retail layout.

Keep **Num Lock on**. The game asks Windows for the number-pad digits, and with Num Lock off Windows reports those keys as arrows instead.

### Window menu *(game code)*

Press **Esc** to show the menu bar.

| Menu | Entries |
| --- | --- |
| File | Start Network Game, Exit |
| Screen | Original Size, Full Screen, Screen 2X |
| Options | Keyboard Setup, Gamepad Setup, SFX, Music |
| Help | About |

### Gamepad

*Options ▸ Gamepad Setup* covers two pads. Each action takes one of ten buttons, and Block and Run can each have two. Out of the box HP, LP, HK and LK sit on buttons 3, 1, 4 and 2. Six action buttons plus Start and Select is the minimum for every move and code; a four-button pad cannot do the `?` menu or Chameleon.

### Pause and quit

Start pauses. Rain's PlayStation FAQ says that pressing Select while paused then offers to quit the match, and the PC program contains the same PAUSED and QUIT GAME? prompts. [Verified — Rain + game code]

---

## 4. How the game works

### 4.1 Basic moves

Every fighter has these *(Brady; MKKomplete)*. **F** is towards the opponent, **B** is away.

| Move | Input | Use |
| --- | --- | --- |
| Head-blow | `HP` close | Starts most combos |
| Knee | `HK` or `LK` close | Pushes the opponent away |
| Throw | `LP` close (Brady: `F+LP`) | Beats a blocking opponent; only `B+BL` stops it |
| **Uppercut** | `D+HP` | The best single hit; answers most jump-ins |
| Sweep | `B+LK` | Knocks down a standing blocker |
| Roundhouse | `B+HK` | Strong, long reach; ends many combos |
| Crouch punch, kicks | `D+LP`, `D+LK`, `D+HK` | Quick pokes |
| Jump punch, kick | Punch or kick in the air | Jump kicks start juggles |
| Cross-up kick | Jump over, kick late | Hits from behind; the opponent must turn |
| Run | Hold `RN` | Uses the green bar under your health |

### 4.2 Bars and damage

- **Health:** a full bar is 166 points *(game code)*.
- **Bosses resist damage.** Goro, Kintaro, Motaro and Shao Kahn lose only three quarters of the health a normal fighter would. *Normal Boss Damage* in the `?` menu removes that protection *(game code)*.
- **Run bar:** drains while you run and refills by itself.
- **Aggressor bar:** full at 204 points. An ordinary hit adds 10; a hit the opponent **blocks** adds 28 *(game code)*. So about eight blocked hits or twenty clean ones fill it. Published guides describe the bonus for blocked hits as "twice as fast". Bars stop filling for one player while the other player's is lit.
- **When Aggressor lights up** you move faster and hits do a quarter more damage until it runs out [Verified — game code for the damage; Brady and MKKomplete for speed].

### 4.3 Finishing moves

At "Finish Him!" or "Finish Her!" you have a few seconds to enter one of these. Inputs are in §7.2.

| Finisher | Rule |
| --- | --- |
| **Fatality** (two each; one for classics) | Stand at the listed range |
| **Stage Fatality** | Seven arenas only (§6). Always close |
| **Brutality** | Eleven fixed buttons, close, starting with HP. After the last one the game finishes the chain itself |
| **Babality, Friendship** | Mostly from anywhere |
| **Animality** | Needs a Mercy first (below) |

**Can you block in the last round?** Older games cancelled the Babality and Friendship if you had pressed Block, and MKKomplete and the Brady guide repeat that rule. This game does not check. [Verified — game code + Rain's FAQ, which says so outright]

**Mercy** [Verified — game code + MKKomplete + Rain]

1. It must be the third round (one win each), and only once per match.
2. At "Finish Him!" step back at least half a screen.
3. Hold Run, tap **Down three times** (Rain's list says four; the PC code asks for only two), let go of Run.
4. The loser gets a little health back. Beat them again, then enter your Animality.

### 4.4 Combos

A combo is a fixed string of buttons. Start next to the opponent and tap the buttons quickly; the string continues even if the first hits are blocked. Strings ending in a launcher throw the opponent up, and you can add a jump kick or a special move before they land. Set *Combos* to Off for either player to switch strings off.

---

## 5. Walkthrough: towers, bosses and treasures

### 5.1 The four towers

[Verified — game data; the tower names are from MKKomplete]

After choosing a fighter you pick a tower. Every layout has one endurance fight, except Double Master, which has two. Taller towers also open more treasure boxes.

| Tower | Battles | Treasure boxes you can choose from |
| --- | --- | --- |
| Novice | 8 | 1–4 |
| Warrior | 9 | 1–7 |
| Master | 10 | 1–10 |
| Double Master | 11 | All 12 |

MKKomplete gives 1–6 for Warrior and 1–8 for Master; the figures above come from the PC game's own table.

**The opponents are not random.** Each time, the game picks one of six fixed layouts. Read the first two or three opponents and you know the rest. **SK** is Shao Kahn, **E** followed by a number is an endurance team (§5.2), and "Sub-Zero" alone is the unmasked one.

**Novice (8 battles)**

| Layout | Opponents in order |
| --- | --- |
| 1 | Sindel, Nightwolf, Cage, Raiden, Sektor, E2, Motaro, SK |
| 2 | Reptile, Cage, Sheeva, MK1 Kano, Kabal, E2, Motaro, SK |
| 3 | Sektor, Human Smoke, Raiden, Cage, E11, Goro, Motaro, SK |
| 4 | Reptile, Stryker, MK2 Kung Lao, Sub-Zero, Sektor, E15, Motaro, SK |
| 5 | Jade, Human Smoke, Rain, Scorpion, Sonya, E5, Motaro, SK |
| 6 | Ermac, Mileena, Cyborg Smoke, Classic Sub-Zero, Raiden, E13, Motaro, SK |

**Warrior (9 battles)**

| Layout | Opponents in order |
| --- | --- |
| 1 | MK1 Kano, Sonya, Mileena, Rain, Sheeva, Cyborg Smoke, E2, Motaro, SK |
| 2 | MK1 Raiden, Cyrax, Kung Lao, Scorpion, Sindel, Kitana, E8, Motaro, SK |
| 3 | MK1 Kano, Kabal, MK2 Kung Lao, Cyrax, Stryker, MK2 Jax, E5, Motaro, SK |
| 4 | Cage, Sektor, Kitana, Kung Lao, Kabal, MK1 Kano, E3, Motaro, SK |
| 5 | Kitana, Reptile, Sheeva, Baraka, Kabal, Kung Lao, E6, Motaro, SK |
| 6 | Classic Sub-Zero, Human Smoke, Ermac, Kitana, Mileena, Jade, E14, Motaro, SK |

**Master (10 battles)**

| Layout | Opponents in order |
| --- | --- |
| 1 | Mileena, MK2 Jax, Stryker, Sub-Zero, Noob, Kitana, Kano, E12, Motaro, SK |
| 2 | Sonya, Stryker, Liu Kang, MK2 Kung Lao, Classic Sub-Zero, Nightwolf, Rain, E9, Motaro, SK |
| 3 | Baraka, Kano, Kung Lao, Scorpion, Raiden, Cage, Sheeva, E6, Motaro, SK |
| 4 | MK1 Raiden, Kitana, MK2 Jax, Jade, Kano, Nightwolf, MK2 Kung Lao, Goro, E4, SK |
| 5 | MK1 Raiden, Baraka, Cage, Sheeva, Cyborg Smoke, Cyrax, Jax, E7, Kintaro, SK |
| 6 | Mileena, Ermac, Classic Sub-Zero, Jade, Noob, Sub-Zero, Stryker, Motaro, E1, SK |

**Double Master (11 battles)**

| Layout | Opponents in order |
| --- | --- |
| 1 | Ermac, Nightwolf, Reptile, Liu Kang, MK1 Raiden, Scorpion, Kabal, E6, Kintaro, E16, SK |
| 2 | Ermac, Jade, Sub-Zero, Noob, Sindel, Nightwolf, Kung Lao, E10, E17, Motaro, SK |
| 3 | Scorpion, Classic Sub-Zero, Kitana, MK2 Jax, Rain, Cyborg Smoke, Liu Kang, E7, E18, Motaro, SK |
| 4 | Human Smoke, Noob, Kitana, Jax, Cyrax, Cyborg Smoke, E8, Goro, E18, Motaro, SK |
| 5 | Scorpion, Ermac, Noob, Reptile, Liu Kang, Sonya, Kano, E9, E17, Motaro, SK |
| 6 | Classic Sub-Zero, Mileena, Ermac, Reptile, Jade, Sindel, Cyborg Smoke, E13, Goro, E19, SK |

Shang Tsung is in none of the 24 layouts, which matches Wikipedia's note that he never appears in the towers. Four layouts have no solo Motaro fight: 4 and 5 of Master, 1 and 6 of Double Master.

### 5.2 Endurance teams *(game data)*

The whole team comes at you one after another in the same fight. By the usual *Mortal Kombat* rule you do not get your health back in between, so avoid trading hits.

| Team | Opponents | Team | Opponents |
| --- | --- | --- | --- |
| E1 | Goro, Kintaro | E11 | Baraka, MK1 Kano |
| E2 | Sindel, MK1 Kano | E12 | MK2 Kung Lao, Kung Lao |
| E3 | Noob, Ermac | E13 | MK2 Jax, Jax |
| E4 | Noob, Kintaro | E14 | Sub-Zero, Noob, Rain |
| E5 | Cage, Baraka | E15 | Cage, Raiden |
| E6 | Scorpion, Ermac, Rain | E16 | Baraka, Motaro |
| E7 | Reptile, Nightwolf, Rain | E17 | Goro, Kintaro |
| E8 | Rain, Stryker, Ermac | E18 | Ermac, Kintaro, Reptile |
| E9 | Ermac, Mileena, Classic Sub-Zero | E19 | Kintaro, Motaro |
| E10 | Sektor, Reptile, Rain, Cyrax, Noob | | |

### 5.3 Goro and Kintaro

They turn up only in some layouts, in ordinary arenas.

- **Goro** cannot be thrown or swept, and his attacks hurt a lot even through a block. Keep your distance and jump his fireballs *(Brady)*.
- **Kintaro** leaves the screen and stomps down on you. He tends to hop to one side afterwards, which leaves him open. That is the moment to hit him *(Brady)*.

### 5.4 Motaro — always on the Balcony

[Arena verified — game data + MKKomplete. Tactics from Brady]

- **Never throw projectiles.** He sends them back at you.
- **Jump-kick him out of his own jumps**, then start a combo at once as he gets up. He may block the first hits, but the last ones usually land.
- His standing attacks, the tail swipe included, lose to a well-timed **uppercut**. A quick one even stops his grab.

### 5.5 Shao Kahn — always on his own version of the Pit III

The game calls this arena "Pit City": the Pit III floor with a different backdrop. MKKomplete simply calls it the Pit III. [Verified — game data + MKKomplete]

1. **Duck, without blocking, and wait.** Brady and a player on the Mortal Kombat Online forum both build their plan on this. [Verified — two sources]
2. **When he throws his rising charge, punish it** with your most damaging combo.
3. **Go back to ducking and repeat.**
4. A combo that launches him can be repeated as he starts to get up; Brady rates this the surest way. Projectiles are weaker, but unmasked Sub-Zero's freeze and uppercut, or Liu Kang's low fireballs, can work *(Brady)*.

### 5.6 Shao Kahn's Lost Treasures

Beat Shao Kahn, or win 8 Player Kombat, to choose one box. [Verified — game data + MKKomplete + Brady + Rain]

| Box | Icon | Prize |
| ---: | --- | --- |
| 1 | Dragon | **Tournament Outcome:** your fighter's ending |
| 2 | MK logo | **Battle with Chameleon** |
| 3 | Yin-yang | **MK1 Classic Endurance:** MK1 Kano, MK1 Raiden |
| 4 | 3 | **MK2 Classic Endurance:** MK2 Jax, MK2 Kung Lao |
| 5 | ? | **Random Prize** |
| 6 | Lightning | **Fatality Demonstration One:** 8 finishers |
| 7 | Goro | **Fatality Demonstration Two:** 7 finishers |
| 8 | Raiden | **Fatality Demonstration Three:** 6 finishers |
| 9 | Shao Kahn | **Super Endurance:** Mileena, Cyborg Smoke, Kitana, Sektor, Jade, Cyrax |
| 10 | Skull | **Shokan Champions:** Goro, Kintaro |
| 11 | ? | **Mega Endurance:** Noob Saibot, Rain, Reptile, Scorpion, Classic Sub-Zero, Ermac, Human Smoke, Chameleon |
| 12 | ? | **Supreme Demonstration:** a long show of finishers |

Boxes with Ermac, Noob Saibot, Galaga, Pong or Khameleon belong to the Nintendo 64 list of 24.

---

## 6. Maps: the Kombat Zones

Fighting arenas have no layout worth a map. What matters is which ones have a Stage Fatality and which ones change when you land an uppercut. [Verified — game data + MKKomplete]

| From | Arenas |
| --- | --- |
| MK3 and UMK3 (16) | The Subway, The Street, Jade's Desert, The Roof, The Balcony, The Bridge, The Soul Chamber, The Bell Tower, The Temple, The Graveyard, The Pit III, The Waterfront, Scorpion's Lair, The Cave, The Bank, Lost |
| MK2 (9) | The Armory, Kahn's Arena, Wasteland, Living Forest, The Portal, Kombat Tomb, The Tower, The Dead Pool, The Pit II |
| MK1 (4) | Kung Fu Part I (the courtyard), Goro's Lair, The Pit, Pit Bottom |

### Stage Fatality arenas

There are seven. The input is different for each fighter (§7.2) but the same in all seven arenas, and the range is always **close**. [Verified — game code + MKKomplete + Rain]

**The Subway · The Bell Tower · The Pit III · Scorpion's Lair · Kombat Tomb · The Dead Pool · The Pit**

- On **The Pit** a plain uppercut at "Finish Him!" also knocks the loser off the bridge. [Verified — game code + Rain + MKKomplete]
- **The Pit II has no Stage Fatality** in this game, whatever older lists say.
- **Extra voices:** during the Scorpion's Lair finisher, both players hold **Run** or both hold **High Punch** to hear "Crispy!" in two voices. In the Dead Pool, both hold **Down** for a gurgle. [Verified — game code + Rain; the Kamidogu site gives the same two buttons]

### Uppercuts that change the arena *(game code)*

| Uppercut in | Sends the fight to |
| --- | --- |
| The Subway | The Street |
| The Bank | The Roof |
| The Soul Chamber | The Balcony |
| Scorpion's Lair | The Cave (called Kahn's Kave on the Nintendo 64) |

To choose the arena yourself, use Stage Select (§9.1).

---

## 7. Reference

### 7.1 How to read the inputs

- **U D F B** are directions; F is always towards the opponent. **HP LP HK LK BL RN** are the six buttons.
- `D, F, LP` means one after the other. `B+LK` means together.
- `hold BL, … release BL` means keep it pressed during the part in between. Holding Block during a string that contains Up stops you jumping; most lists treat it as optional, but let go before the last button.
- **Hold times** are approximate. Start holding early, while you are doing something else.

| Range | Meaning |
| --- | --- |
| Close | Touching, or nearly |
| Sweep | Where a sweep just reaches |
| Outside sweep | One step further back |
| Half screen | About one jump away |
| Full screen | Opposite edges |
| Any | Distance is not checked, or barely |

**How this was checked.** The lists below follow MKKomplete, whose author retested them on a late PlayStation disc in January 2025. Each was then compared with the input tables in the PC game:

- **All 32 Brutalities, and every Fatality, Animality, Babality, Friendship and Stage Fatality,** match. [Verified — MKKomplete + game data]
- **Every special move made from a direction motion** matches, for all fighters and bosses. [Verified — same]
- Moves made by holding a button, pressing several together or acting in the air rest on MKKomplete and Rain's FAQ, which agree on nearly all of them. [Verified — two lists]
- **Combos:** 117 of 119 strings match the PC game's button chains. The other two (one each for Jax and Stryker) end in a special move, which the chain tables do not cover. Damage percentages were measured on PlayStation by MKKomplete. [Verified for the buttons, Reported for the damage]

### 7.2 Fighters

#### Baraka

**Specials:** Blade Swipe `B+HP` · Blade Spark `D, B, HP` · Blade Fury `B, B, B, LP` · Blade Spin `F, D, F, BL` (tap BL to keep spinning, B/F to move)

| Finisher | Input | Range |
| --- | --- | --- |
| Fatality 1: Blade Decap | `hold BL, B, B, B, release BL, HP` | Sweep |
| Fatality 2: Blade Impale | `B, F, D, F, LP` | Sweep |
| Babality | `F, F, F, HK` | Any |
| Friendship: Present | `D, F, F, HK` | Any |
| Animality: Vulture | `hold HP, F, B, D, F, release HP` | Sweep |
| Brutality | `HP, HP, HP, LP, LP, BL, HK, HK, LK, LK, BL` | Close |
| Stage Fatality | `hold BL, LK, release BL, RN, RN, RN, RN` | Close |

**Combos:** `HP, HP, B+HP, F+HP` (4 hits, 22%) · `HK, HK, B+HP, F+HP` (4 hits, 23%) · `HK, HK, LK, B+HK` (4 hits, 23%)

#### Cyrax

**Specials:** Green Net `B, B, LK` · Close Bomb Toss `hold LK, B, B, HK` · Far Bomb Toss `hold LK, F, F, HK` · Teleport `F, D, BL` · Air Throw `D, F, BL` while the opponent is in the air, then `LP`

| Finisher | Input | Range |
| --- | --- | --- |
| Fatality 1: Heli-Chopper | `hold BL, D, D, U, D, HP` | Any |
| Fatality 2: Self-Destruct | `hold BL, D, D, F, U, RN` | Close |
| Babality | `F, F, B, HP` | Any |
| Friendship: The Charleston | `RN, RN, RN, U` | Any |
| Animality: Shark | `hold BL, U, U, D, D` | Close |
| Brutality | `HP, HK, HP, HK, HK, HP, HK, HP, HK, LK, LP` | Close |
| Stage Fatality | `RN, BL, RN` | Close |

**Combos:** `HP, HP, LP` (3 hits, 18%) · `HK, HK, B+HK` (3 hits, 19%) · `HP, HP, HK, HP, HK, B+HK` (6 hits, 30%)

#### Ermac

**Specials:** Fireball `D, B, LP` · Teleport Punch `D, B, HP` (also in the air) · Telekinetic Slam `B, D, B, HK`

| Finisher | Input | Range |
| --- | --- | --- |
| Fatality 1: Decap Uppercut | `RN, BL, RN, RN, HK` | Close |
| Fatality 2: Telekinetic Massacre | `hold BL, D, U, D, D, D, release BL, BL` | Sweep |
| Babality | `D, D, B, B, HP` | Any |
| Friendship: Magic Trick | `F, F, F, HP` | Any |
| Animality: Frog | `F, F, B, B, LK` | Close |
| Brutality | `HP, HP, LP, BL, HK, LK, BL, HP, LP, LK, HK` | Close |
| Stage Fatality | `RN, RN, RN, RN, LK` | Close |

**Combos:** `HK, LP` (2 hits, 15%) · `HK, HK, LK, B+HK` (4 hits, 23%) · `HP, HP, B+LP, D+F+LP` (5 hits, 19%) · `HP, HP, B+LP, HK, LK` (5 hits, 24%)

#### Jade

**Specials:** Razor-Rang `B, F, LP` · Razor-Rang (high) `B, F, HP` · Razor-Rang (low) `B, F, LK` · Returning Razor-Rang `B, B, F, LP` · Shadow Kick `D, F, LK` · Projectile Shield `B, F, HK`

| Finisher | Input | Range |
| --- | --- | --- |
| Fatality 1: Staff Shaker | `hold BL, U, U, D, F, release BL, HP` | Close |
| Fatality 2: Staff Impale | `RN, RN, RN, BL, RN` | Close |
| Babality | `D, D, F, D, HK` | Any |
| Friendship: Pogo Stick | `B, D, B, B, HK` | Any |
| Animality: Kitten | `F, D, F, F, LK` | Close |
| Brutality | `HP, LK, HP, LP, HK, HK, LK, BL, BL, HP, HK` | Close |
| Stage Fatality | `B, F, D, RN` | Close |

**Combos:** `HP, HP, D+LP, D+HP` (4 hits, 22%) · `HK, HK, LK, B+HK` (4 hits, 23%) · `HP, HP, D+LP, LK, HK, B+LK, B+HK` (7 hits, 25%)

#### Jax

**Specials:** Single Missile `B, F, HP` · Double Missiles `F, F, B, B, HP` · Gotcha Grab `F, F, LP` (tap LP for more hits) · Quad Slam throw, then tap `HP` · Ground Pound `hold LK 3 s, release LK` · Back Breaker `BL` (in the air, close) · Dash Punch `F, F, HK`

| Finisher | Input | Range |
| --- | --- | --- |
| Fatality 1: Slice 'em Up | `hold BL, U, D, F, U, release BL` | Close |
| Fatality 2: Giant Boot | `RN, BL, RN, RN, LK` | Half to full screen |
| Babality | `D, D, D, LK` | Any |
| Friendship: Jump Rope | `LK, RN, RN, LK` | Any |
| Animality: Lion | `hold LP, F, F, D, F, release LP` | Close |
| Brutality | `HP, HP, HP, BL, LP, HP, HP, HP, BL, LP, HP` | Close |
| Stage Fatality | `D, F, D, LP` | Close |

**Combos:** `HK, HK, B+HK` (3 hits, 19%) · `HP, HP, BL, LP, B+HP` (5 hits, 24%) · `HP, HP, BL, LP, F+HK` (5 hits, 29%) · `HK, HK, D+HP, HP, BL, LP, B+HP` (7 hits, 33%)

#### Johnny Cage

**Specials:** High Green Orb `F, D, B, HP` · Low Green Orb `B, D, F, LP` (the PC game only needs `D, F, LP`) · Shadow Kick `B, F, LK` · Shadow Uppercut `B, D, B, HP` · Red Shadow Kick `B, B, F, HK`

| Finisher | Input | Range |
| --- | --- | --- |
| Fatality 1: Decap Uppercut | `D, D, F, F, LP` | Close |
| Fatality 2: Backbreaker | `D, D, F, F, LK` | Close |
| Babality | `F, B, B, HK` | Any |
| Friendship: To My Best Fan | `D, D, D, D, LK` | Any |
| Animality: Kangaroo | `D, F, F, HK` | Close |
| Brutality | `HP, LK, HK, LP, HP, HK, HK, HP, HP, LP, HP` | Close |
| Stage Fatality | `D, B, F, F, HK` | Close |

**Combos:** `HP, HP, LP, D+LP` (4 hits, 19%) · `HK, LK, HK, LK, LK` (5 hits, 16%, listed as not working on PC)

#### Kabal

**Specials:** Plasma Blast `B, B, HP` (also in the air) · Nomad Dash `B, F, LK` · Ground Saw `B, B, B, RN`

| Finisher | Input | Range |
| --- | --- | --- |
| Fatality 1: Head Inflate | `D, D, B, F, BL` | Sweep to half screen |
| Fatality 2: Heart Attack | `RN, BL, BL, BL, HK` | Close |
| Babality | `RN, RN, LK` | Any |
| Friendship: Marshmallow | `RN, LK, RN, RN, U` | Any |
| Animality: Bony Rhino | `hold HP, F, F, D, F, release HP` | Close |
| Brutality | `HP, BL, LK, LK, LK, HK, LP, LP, LP, HP, LP` | Close |
| Stage Fatality | `BL, BL, HK` | Close |

**Combos:** `HP, HP, D+HP` (3 hits, 13%) · `HK, LK, B+HK` (3 hits, 18%) · `HP, HP, D+LP, D+HP` (4 hits, 17%) · `HP, HP, HK, B+HK` (4 hits, 19%) · `HK, LK, HK, B+HK` (4 hits, 24%) · `LK, LK, HP, HP, D+HP` (5 hits, 15%) · `LK, LK, HP, HP, D+LP, D+HP` (6 hits, 17%) · `LK, LK, HP, HP, HK, B+HK` (6 hits, 18%)

#### Kano

**Specials:** Knife Throw `D, B, HP` · Cannonball `hold LK 3 s, release LK` · Knife Swipe `D, F, HP` · Chokehold `D, F, LP` · Air Throw `BL` (in the air, close) · Upwards Cannonball `F, D, F, HK` · Psycho Cannonball `F, D, F, LK`

| Finisher | Input | Range |
| --- | --- | --- |
| Fatality 1: Skeleton Rip | `hold LP, F, D, D, F, release LP` | Close |
| Fatality 2: Eye Laser | `LP, BL, BL, HK` | Outside sweep |
| Babality | `F, F, D, D, LK` | Any |
| Friendship: Bubblegum | `LK, RN, RN, HK` | Any |
| Animality: Spider | `hold HP, BL, BL, BL, release HP` | Close |
| Brutality | `HP, LP, BL, LP, HP, BL, HK, LK, BL, HK, LK` | Close |
| Stage Fatality | `hold BL, U, U, B, LK` | Close |

**Combos:** `HK, LP` (2 hits, 15%) · `HP, HP, LP` (3 hits, 18%) · `HK, D+LP, D+HP` (3 hits, 19%) · `HP, HP, LP, D+HP` (4 hits, 22%) · `HK, HK, LK, B+HK` (4 hits, 23%) · `HP, HP, HK, LK, B+HK` (5 hits, 26%)

#### Kitana

**Specials:** Fan Throw `F, F, LP+HP` (also in the air) · Fan Lift `B, B, B, HP` · Square Wave Punch `D, B, HP`

| Finisher | Input | Range |
| --- | --- | --- |
| Fatality 1: Kiss of Death | `RN, RN, BL, BL, LK` | Close |
| Fatality 2: Fan Decap | `B, D, F, F, HK` | Close |
| Babality | `F, F, D, F, HK` | Any |
| Friendship: Bubbles | `D, B, F, F, LP` | Any |
| Animality: Bunny | `D, D, D, D, RN` | Sweep |
| Brutality | `HP, HP, BL, HK, BL, LK, BL, LP, BL, HP, BL` | Close |
| Stage Fatality | `F, D, D, LK` | Close |

**Combos:** `HK, HK, LK, B+HK` (4 hits, 23%) · `HP, HP, B+LP, F+HP` (4 hits, 25%)

#### Kung Lao

**Specials:** Hat Throw `B, F, LP` · Teleport `D, U` (then HP or HK to attack) · Dive Kick `D+HK` (in the air) · Whirlwind Spin `F, D, F, RN` (tap RN to keep spinning) · Two Pass Teleport `D, D, U` (then HP or HK to attack)

| Finisher | Input | Range |
| --- | --- | --- |
| Fatality 1: Hat Slice | `F, F, B, D, HP` | Close to sweep |
| Fatality 2: Spin Cycle | `RN, BL, RN, BL, D` | Any |
| Babality | `D, F, F, HP` | Any |
| Friendship: Go Fetch | `RN, LP, RN, LK` | Any |
| Animality: Leopard | `RN, RN, RN, RN, BL` | Close |
| Brutality | `HP, LP, LK, HK, BL, HP, LP, LK, HK, BL, HP` | Close |
| Stage Fatality | `D, D, F, F, LK` | Close |

**Combos:** `HP, LK, B+HK` (3 hits, 18%) · `LK, LK, B+HK` (3 hits, 19%) · `HP, LP, HP, LP, LK, LK, B+HK` (7 hits, 34%)

#### Liu Kang

**Specials:** High Fireball `F, F, HP` (also in the air) · Low Fireball `F, F, LP` · Flying Kick `F, F, HK` · Bicycle Kick `hold LK 4 s, release LK` · Red Bicycle Kick `hold LK 4 s, B, F, release LK`

| Finisher | Input | Range |
| --- | --- | --- |
| Fatality 1: Fire Chi | `F, F, D, D, LK` | Any |
| Fatality 2: Arcade Drop | `hold BL, U, D, U, U, release BL, BL+RN` | Any |
| Babality | `D, D, D, HK` | Any |
| Friendship: Shadow Puppet | `RN, RN, RN, D+RN` | Any |
| Animality: Dragon | `hold BL, D, D, U` | Sweep |
| Brutality | `HP, LP, HP, BL, LK, HK, LK, HK, LP, LP, HP` | Close |
| Stage Fatality | `RN, BL, BL, LK` | Close |

**Combos:** `HP, HP, B+LP` (3 hits, 13%) · `HK, LK, HK, LK` (4 hits, 22%) · `HP, LK, LK, HK, LK` (5 hits, 25%) · `HP, HP, BL, LK, LK, HK, LK` (7 hits, 29%)

#### Mileena

**Specials:** Sai Throw `hold HP 2 s, release HP` (also in the air) · Teleport Kick `F, F, LK` · Ground Roll `B, B, D, HK`

| Finisher | Input | Range |
| --- | --- | --- |
| Fatality 1: Nail Spitter | `B, B, B, F, LK` | Full screen |
| Fatality 2: Man-Eater | `D, F, D, F, LP` | Close |
| Babality | `D, D, F, F, HP` | Any |
| Friendship: Mirror | `D, B, F, HP` | Any |
| Animality: Skunk | `F, D, D, F, HK` | Close |
| Brutality | `HP, LP, LP, HP, BL, HK, LK, HK, BL, HP, LP` | Close |
| Stage Fatality | `D, D, D, LP` | Close |

**Combos:** `HK, HK, D, F, LK` (3 hits, 16%) · `HP, HP, U+LP, D+LP` (4 hits, 22%) · `HK, HK, U+LK, U+HK` (4 hits, 23%) · `HP, HP, HK, HK, D, F, LK` (5 hits, 24%) · `HP, HP, HK, HK, U+LK, U+HK` (6 hits, 30%)

#### Nightwolf

**Specials:** Spirit Arrow `D, B, LP` · Tomahawk Swipe `D, F, HP` · Shoulder Charge `F, F, LK` · Projectile Reflector `B, B, B, HK` · Red Shoulder Charge `B, B, F, HK`

| Finisher | Input | Range |
| --- | --- | --- |
| Fatality 1: Spirit Light | `hold BL, U, U, B, F, release BL, BL` | Close |
| Fatality 2: Lightning Summon | `B, B, D, HP` | Outside sweep |
| Babality | `F, B, F, B, LP` | Any |
| Friendship: Raiden Transformation | `RN, RN, RN, D` | Half to full screen |
| Animality: Wolf | `F, F, D, D` | Close |
| Brutality | `HP, HP, HK, LK, LK, BL, BL, LP, LP, HP, HK` | Close |
| Stage Fatality | `RN, RN, BL` | Close |

**Combos:** `HK, HK, B+HK` (3 hits, 19%) · `HP, HP, LP, HK` (4 hits, 22%) · `HP, HP, LP, D, F, HP` (4 hits, 23%) · `HK, HP, HP, LP, HK` (5 hits, 27%) · `LK, HP, HP, LP, D, F, HP` (5 hits, 28%)

#### Noob Saibot

**Specials:** Disabler Fireball `D, F, LP` (victim cannot block for a while) · Teleport Slam `D, U` (finish with an uppercut) · Shadow Throw `F, F, HP`

| Finisher | Input | Range |
| --- | --- | --- |
| Fatality 1: Fireball Death | `B, B, F, F, HK` | Outside sweep |
| Fatality 2: Teleport Slam Massacre | `hold BL, D, D, U, release BL, RN` | Any |
| Babality | `F, F, F, LP` | Any |
| Friendship: Bowling | `F, F, B, HP` | Half to full screen |
| Animality: Anteater | `B, F, B, F, HK` | Close |
| Brutality | `HP, LK, LP, BL, LK, HK, HP, LP, BL, LK, HK` | Close |
| Stage Fatality | `D, F, BL` | Close |

**Combos:** `HP, HP, LP, HK` (4 hits, 22%) · `LK, LK, LK, LK` (4 hits, 23%)

#### Raiden

**Specials:** Lightning Bolt `D, F, LP` · Torpedo `B, B, F` (also in the air) · Teleport `D, U` · Electric Grab `hold HP 3 s, release HP` (close, fails against the computer [Reported]) · Reverse Lightning Bolt `D, B, LP`

| Finisher | Input | Range |
| --- | --- | --- |
| Fatality 1: Electrocution | `hold LK 3 s, release LK`, then tap `LK+BL` | Close |
| Fatality 2: Explosive Uppercut | `hold HP` about 7 to 8 s, release; start before "Finish Him" appears | Close |
| Babality | `hold BL, D, D, U, release BL, HK` | Any |
| Friendship: Kid Thunder | `D, B, F, HK` | Any |
| Animality: Electric Eel | `D, F, D, HK` | Outside sweep |
| Brutality | `HP, HP, LK, LK, LK, HK, LP, LP, LP, BL, BL` | Close |
| Stage Fatality | `D, D, D, HP` | Close |

**Combos:** `LK, LK, B+HK` (3 hits, 19%) · `HP, HP, LP, LP` (4 hits, 19%) · `HK, HK, LK, B+HK` (4 hits, 23%) · `HP, HP, LP, F+HP` (4 hits, 36%)

#### Rain

**Specials:** Control Orb `D, F, HP` (then steer the victim) · Lightning Lift `B, B, HP` · Super Roundhouse Kick `B+HK`

| Finisher | Input | Range |
| --- | --- | --- |
| Fatality 1: Upside-Down Uppercut | `F, F, D, HP` | Close |
| Fatality 2: Lightning Storm | `D, D, B, F, HK` | Outside sweep |
| Babality | `F, B, B, HP` | Any |
| Friendship: Flowers | `F, F, F, LP` | Any |
| Animality: Elephant | `BL, BL, RN, RN, BL` | Outside sweep |
| Brutality | `HP, HP, BL, LK, HK, BL, LK, HK, BL, HP, LP` | Close |
| Stage Fatality | `F, D, F, LP` | Close |

**Combos:** `HP, HP, LP, HP` (4 hits, 22%) · `HK, HK, LP, HP` (4 hits, 23%) · `HK, HK, LK, HK, B+HK` (5 hits, 29%)

#### Reptile

**Specials:** Acid Spit `F, F, HP` · Slow Forceball `B, B, LP+HP` · Fast Forceball `F, F, LP+HP` · Slide `B+LP+LK+BL` · Invisibility `hold BL, U, D, HK` · Reverse Elbow `B, F, LK`

| Finisher | Input | Range |
| --- | --- | --- |
| Fatality 1: Yummy! | `B, F, D, BL` | Half screen |
| Fatality 2: Acid Puke | `hold BL, F, F, U, U, release BL, HK` | Sweep |
| Babality | `F, F, B, D, LK` | Any |
| Friendship: Snake in the Box | `D, F, F, B, HK` | Close |
| Animality: Ape | `hold BL, D, D, D, U, release BL, HK` | Close |
| Brutality | `HP, BL, HK, HK, BL, HP, LP, LK, LK, BL, LP` | Close |
| Stage Fatality | `BL, RN, BL, BL` | Close |

**Combos:** `HP, HP, D+LP` (3 hits, 18%) · `HK, HK, B+HK` (3 hits, 21%) · `HP, HP, HK, B+HK` (4 hits, 24%)

#### Scorpion

**Specials:** Spear `B, B, LP` · Teleport Punch `D, B, HP` (also in the air) · Air Throw `BL` (in the air, close) · Forward Teleport Punch `D, F, HP` (also in the air)

| Finisher | Input | Range |
| --- | --- | --- |
| Fatality 1: Toasty! | `hold BL, D, D, U, release BL, HK` | Past half screen |
| Fatality 2: Hell Hand | `F, F, B, LP` | Half screen |
| Babality | `D, B, B, F, HP` | Any |
| Friendship: Skull in the Box | `B, F, F, B, LK` | Close |
| Animality: Penguin | `hold BL, F, U, U, release BL, HK` | Close |
| Brutality | `HP, HP, BL, HK, HK, LK, HK, HP, HP, LP, HP` | Close |
| Stage Fatality | `hold BL, F, U, U, release BL, LP` | Close |

**Combos:** `HP, HP, U+LP` (3 hits, 18%) · `HK, HK, LK, LK` (4 hits, 23%) · `HP, HP, HK, B+HK` (4 hits, 24%)

#### Sektor

**Specials:** Missile `F, F, LP` · Homing Missile `F, D, B, HP` · Teleport Uppercut `F, F, LK` (also in the air) · Double Missiles `B, B, F, LP`

| Finisher | Input | Range |
| --- | --- | --- |
| Fatality 1: Compactor | `LP, RN, RN, BL` | Sweep |
| Fatality 2: Flamethrower | `F, F, F, B, BL` | Half screen |
| Babality | `B, D, D, D, HK` | Any |
| Friendship: Hammer Time | `RN, RN, RN, RN, D` | Half to full screen |
| Animality: Bat | `F, F, D, U` | Close |
| Brutality | `HP, HP, BL, BL, HK, HK, LK, LK, LP, LP, HP` | Close |
| Stage Fatality | `RN, RN, RN, D` | Close |

**Combos:** `HK, HK` (2 hits, 15%) · `HP, HP, D+LP` (3 hits, 18%) · `HP, HP, HK, B+HK` (4 hits, 22%) · `HP, HP, HK, HK, B+HK` (5 hits, 26%)

#### Shang Tsung

**Specials:** Single Flaming Skull `B, B, HP` · Double Flaming Skulls `B, B, F, HP` · Triple Flaming Skulls `B, B, F, F, HP` · Volcanic Triple Skulls `F, B, B, LK`

| Finisher | Input | Range |
| --- | --- | --- |
| Fatality 1: Bed of Nails | `hold LP, D, F, F, D, release LP` | Close |
| Fatality 2: Soul Steal | `hold LP, RN, BL, RN, BL, release LP` | Close |
| Babality | `RN, RN, RN, LK` | Any |
| Friendship: Joust | `LK, RN, RN, D` | Any |
| Animality: Cobra | `hold HP, RN, RN, RN, release HP` | Sweep |
| Brutality | `HP, BL, BL, BL, LK, HP, LP, LP, BL, BL, BL` | Close |
| Stage Fatality | `hold BL, U, U, B, LP` | Close |

**Combos:** `HK, HK, B+HK` (3 hits, 19%) · `HP, HP, LP, B+HK` (3 hits, 22%) · `LK, HP, HP, LP, B+HK` (5 hits, 27%)

#### Sheeva

**Specials:** Fireball `D, F, HP` · Ground Pound `B, D, B, HK` · Teleport Stomp `D, U`

| Finisher | Input | Range |
| --- | --- | --- |
| Fatality 1: Nail Driver | `F, D, D, F, LP` | Close |
| Fatality 2: Skin Rip | `hold HK, B, F, F, release HK` | Close |
| Babality | `D, D, D, B, HK` | Any |
| Friendship: Spinning Plates | `F, F, D, F`, pause half a second, `HP` | Any |
| Animality: Scorpion | `RN, BL, BL, BL, BL` | Close |
| Brutality | `HP, LP, BL, LK, HK, BL, HK, LK, BL, LP, HP` | Close |
| Stage Fatality | `D, F, D, F, LP` | Close |

**Combos:** `HP, HP, LP, F+HP` (4 hits, 25%) · `HK, HK, LK, B+HK` (4 hits, 27%) · `HP, HP, LP, HK, HK, LK, B+HK` (7 hits, 42%)

#### Sindel

**Specials:** Single Fireball `F, F, LP` · Double Fireballs `B, B, F, LP` · Banshee Scream `F, F, F, HP` · Levitate `B, B, F, HK` (BL to land) · Air Fireball `D, F, LK` (in the air)

| Finisher | Input | Range |
| --- | --- | --- |
| Fatality 1: Split Ends | `RN, RN, BL, RN, BL` | Sweep |
| Fatality 2: Banshee Screech | `RN, BL, BL, BL+RN` | Close |
| Babality | `RN, RN, RN, U` | Any |
| Friendship: Field Goal | `RN, RN, RN, RN, RN, U` | Any |
| Animality: Wasp | `hold BL, F, F, U, release BL, HP` | Any |
| Brutality | `HP, BL, LK, BL, LK, HK, BL, HK, LK, BL, LP` | Close |
| Stage Fatality | `D, D, D, LP` | Close |

**Combos:** `HP, HP, D+HP` (3 hits, 19%) · `HK, HK, B+HK` (3 hits, 19%) · `HP, HP, LP, HK` (4 hits, 25%) · `HK, HP, HP, D+HP` (4 hits, 27%) · `HK, HP, HP, LP, HK` (5 hits, 33%)

#### Smoke (Cyborg)

**Specials:** Spear `B, B, LP` · Teleport Uppercut `F, F, LK` (also in the air) · Invisibility `hold BL, U, U, RN` · Air Throw `BL` (in the air, close)

| Finisher | Input | Range |
| --- | --- | --- |
| Fatality 1: Armageddon | `hold BL, U, U, F, D` | Half to full screen |
| Fatality 2: Smoke Bomb | `hold BL+RN, D, D, F, U` | Sweep |
| Babality | `D, D, B, B, HK` | Any |
| Friendship: Foghorn | `RN, RN, RN, HK` | Half to full screen |
| Animality: Bull | `D, F, F, BL` | Half to full screen |
| Brutality | `HP, LK, LK, HK, BL, BL, LP, LP, HP, BL, BL` | Close |
| Stage Fatality | `F, F, D, LK` | Close |

**Combos:** `HP, HP, LP` (3 hits, 18%) · `HP, HP, HK` (3 hits, 18%) · `HK, HK, LP` (3 hits, 19%) · `HP, HP, LK, HK, LP` (5 hits, 26%)

#### Smoke (Human)

**Specials:** Spear `B, B, LP` · Teleport Punch `D, B, HP` (also in the air) · Air Throw `BL` (in the air, close)

| Finisher | Input | Range |
| --- | --- | --- |
| Fatality 1: Teleport Decap | `RN, BL, RN, RN, HK` | Half screen |
| Fatality 2: Explosive Possession | `F, F, B, RN` | Half screen |
| Babality | `B, B, F, RN` | Any |
| Friendship: No Smoking Allowed | `D, F, F, F, RN` | Any |
| Animality: Porcupine | `F, F, F, B, HK` | Close |
| Brutality | `HP, HP, BL, LK, HK, HP, HK, HP, HK, LP, LK` | Close |
| Stage Fatality | `hold BL, F, U, U, release BL, LP` | Close |

**Combos:** `HK, LP` (2 hits, 15%) · `HP, HP, U+LP` (3 hits, 18%) · `HK, D+LP, D+HP` (3 hits, 19%) · `HK, HK, LK, B+HK` (4 hits, 23%) · `HP, HP, HK, B+HK` (4 hits, 24%)

#### Sonya

**Specials:** Energy Rings `D, F, LP` · Leg Grab `D+LP+BL` · Square Wave Punch `F, B, HP` · Rising Bicycle Kick `B, B, D, HK`

| Finisher | Input | Range |
| --- | --- | --- |
| Fatality 1: Flame Kiss | `B, F, D, D, RN` | Any |
| Fatality 2: Purple Haze | `hold BL+RN, U, U, B, D` | Half to full screen |
| Babality | `D, D, F, LK` | Any |
| Friendship: Flowers | `B, F, B, D+RN` | Any |
| Animality: Hawk | `hold LP, B, F, D, F, release LP` | Close |
| Brutality | `HP, LK, BL, HP, LK, BL, HP, LP, BL, HK, LK` | Close |
| Stage Fatality | `F, F, D, HP` | Close |

**Combos:** `HP, HP, U+LP` (3 hits, 18%) · `HK, HK, B+HK` (3 hits, 19%) · `HP, HP, LP, B+HP` (4 hits, 22%) · `HK, HP, HP, U+LP` (4 hits, 23%) · `HK, HP, HP, LP, B+HP` (5 hits, 27%) · `HK, HK, HP, HP, U+LP` (5 hits, 27%) · `HK, HK, HP, HP, LP, B+HP` (6 hits, 31%)

#### Stryker

**Specials:** Low Grenade `D, B, LP` · High Grenade `D, B, HP` · Baton Trip `F, B, LP` · Baton Throw `F, F, HK` · Rapid Fire Gun `B, F, HP` · Double Low Grenades `F, D, B, LP` · Double High Grenades `F, D, B, HP`

| Finisher | Input | Range |
| --- | --- | --- |
| Fatality 1: Explosives | `D, F, D, F, BL` | Close |
| Fatality 2: Taser | `F, F, F, LK` | Full screen |
| Babality | `D, F, F, B, HP` | Any |
| Friendship: Crossing Guard | `LP, RN, RN, LP` | Any |
| Animality: T-Rex | `RN, RN, RN, BL` | Sweep |
| Brutality | `HP, LP, HK, LK, HP, LP, LK, HK, HP, LK, LK` | Close |
| Stage Fatality | `hold BL, F, U, U, HK` | Close |

**Combos:** `HP, HP, LP` (3 hits, 18%) · `HK, LK, B+HK` (3 hits, 19%) · `HK, HP, HP, LP` (4 hits, 23%) · `HK, LK, B+LP, B+HK` (4 hits, 23%) · `HK, HP, HP, LP, F, F, HK` (5 hits, 26%)

#### Sub-Zero (Classic)

**Specials:** Freeze `D, F, LP` · Slide `B+LP+LK+BL` · Ground Freeze `D, B, LK`

| Finisher | Input | Range |
| --- | --- | --- |
| Fatality 1: Censored Spine Rip | `D, D, D, F, HP` | Close |
| Fatality 2: Ice Stalagmite | `D, F, F, F, HP` | Close |
| Babality | `D, F, F, HK` | Any |
| Friendship: Snowman in a Box | `HK, RN, RN, U` | Any |
| Animality | none in this game | - |
| Brutality | `HP, LP, HP, BL, LK, LK, HK, HK, LP, HP, LP` | Close |
| Stage Fatality | `F, D, F, F, HP` | Close |

**Combos:** `LK, B+HK, F+LK` (3 hits, 19%) · `HP, HP, D+LP, D+HP` (4 hits, 22%) · `HP, HP, LK, B+HK, F+LK` (5 hits, 26%)

#### Sub-Zero (Unmasked)

**Specials:** Freeze `D, F, LP` · Slide `B+LP+LK+BL` · Ice Clone `D, B, LP` (also in the air) · Ice Shower `D, F, HP` · Ice Shower (in front) `D, F, B, HP` · Ice Shower (behind) `D, B, F, HP`

| Finisher | Input | Range |
| --- | --- | --- |
| Fatality 1: Overhead Ice Shatter | `BL, BL, RN, BL, RN` | Close |
| Fatality 2: Frosty! | `B, B, D, B, RN` | Sweep to outside sweep |
| Babality | `D, B, B, HK` | Any |
| Friendship: Snowman | `LK, RN, RN, U` | Any |
| Animality: Polar Bear | `hold BL, F, U, U` | Close |
| Brutality | `HP, LK, HK, LP, HP, HK, HK, HP, HP, LP, HP` | Close |
| Stage Fatality | `B, D, F, F, HK` | Close |

**Combos:** `HP, HP, B+HK` (3 hits, 19%) · `HK, HK, B+HK` (3 hits, 19%) · `HP, HP, LP, B+HK` (4 hits, 22%) · `HP, HP, LK, HK, B+HK` (5 hits, 26%) · `HP, HP, LP, LK, HK, B+HK` (6 hits, 23%)

### 7.3 Classic fighters

Highlight the modern version and press **Select** (§9.1). They have one Fatality, no Animality, and the two MK1 fighters have no Friendship.

#### Jax (MK2)

**Specials:** Energy Wave `F, D, B, HK` · Air Energy Wave `F, D, HK` (in the air) · Gotcha Grab `F, F, LP` (tap LP for more hits) · Body Slam throw, then tap `HP` · Ground Pound `hold LK 3 s, release LK` · Backbreaker `BL` (in the air, close)

| Finisher | Input | Range |
| --- | --- | --- |
| Fatality 1: Head Smash | `hold LP, F, F, F` | Close |
| Babality | `hold BL, D, U, D, U, release BL, LK` | Any |
| Friendship: Paper Dolls | `hold BL, D, D, U, U, release BL, LK` | Any |
| Brutality | `HP, HP, BL, HK, LP, LP, HP, BL, HK, HK, HP` | Close |
| Stage Fatality | `hold BL, U, U, D, release BL, LK` | Close |

**Combos:** `HP, HP, HP, LP, B+HP` (5 hits, 28%) · `HK, LK, LK, HK, LK, B+HK` (6 hits, 28%)

#### Kano (MK1)

**Specials:** Knife Throw `hold BL, B, F` · Cannonball hold `BL`, full circle `F, D, B, U`, release `BL` · Knife Shield `B, F, HP` (tap HP to spin faster)

| Finisher | Input | Range |
| --- | --- | --- |
| Fatality 1: Heart Rip | `B, D, F, LP` | Close |
| Babality | `B, B, D, D, LK` | Any |
| Brutality | `HP, HP, BL, HK, HK, LK, HK, HP, HP, LP, HP` | Close |
| Stage Fatality | `B, F, F, BL` | Close |

**Combos:** `HK, LK, HK, F+HK` (4 hits, 21%) · `HP, HP, HP, HP` (4 hits, 22%)

#### Kung Lao (MK2)

**Specials:** Hat Throw `B, F, LP` (steer with U/D) · Teleport `D, U` (quickly, then HP or HK to attack) · Dive Kick `D+HK` (in the air) · Whirlwind Spin `hold BL, U, U, LK`, then let go of BL and tap LK to keep spinning · Torpedo `B, B, F` (also in the air)

| Finisher | Input | Range |
| --- | --- | --- |
| Fatality 1: Hat Decap | `hold LP, B, F, release LP`; aim with U/D (one list gives `B, B, F`) | Full screen |
| Babality | `F, F, B, B, HK` | Any |
| Friendship: Magic Trick | `B, B, B, D, HK` | Any |
| Brutality | `HP, LP, HK, HK, LP, LP, LP, LK, LK, BL, HP` | Close |
| Stage Fatality | `F, F, F, HP` | Close |

**Combos:** `HP, LP, LP, D+LP` (4 hits, 27%) · `HK, LK, HK, HK, B+HK` (5 hits, 30%)

#### Raiden (MK1)

**Specials:** Lightning Bolt `D, F, LP` · Torpedo `B, B, F` (also in the air) · Teleport `D, U`

| Finisher | Input | Range |
| --- | --- | --- |
| Fatality 1: Electrocution | `F, B, B, B, HP` | Outside sweep |
| Babality | `hold BL, U, U, D, release BL, HK` | Any |
| Brutality | `HP, HP, HP, HP, BL, HK, HK, LP, HP, HP, HP` | Close |
| Stage Fatality | `D, D, F+HK` | Close |

**Combos:** `HK, B+HK, B+HK` (3 hits, 19%) · `HP, D+LP, D+LP, D+LP` (4 hits, 19%)

### 7.4 Chameleon

He is any male ninja in disguise. Every 7–10 seconds he changes into another: Scorpion, Classic Sub-Zero, Reptile, Ermac, Human Smoke, Noob Saibot or Rain. Whoever he is at that moment, he has that ninja's moves, combos and finishers. Rain notes that he usually will not change in the middle of a special move. See §9.1 for how to pick him. [Verified — MKKomplete + Rain]

### 7.5 Bosses

Selectable by anyone, no finishers. [Verified — MKKomplete + game code]

| Boss | Moves |
| --- | --- |
| **Goro** | Fireball `B, B, B, LP` · Grab and Pound `F, F, HP` · Lariat `B, B, F, HK` · Roar `D, D, LK` |
| **Kintaro** | Fireball `B, B, F, HP` · Grab and Punch `F, F, HP` · Teleport Stomp `D, U` · Roar `D, D, LK` |
| **Motaro** | Fireball `F, D, B, HP` · Grab and Punch `F, F, HP` · Teleport `D, U` |
| **Shao Kahn** | Fireball `B, B, F, LP` · Shoulder Charge `D, F, LP` · Rising Charge `D, F, HP` · Hammer `B, F, HP` · Grab and Punch `F, F, HP` · Taunt `D, D, LK` · Laugh `D, D, HK` |

### 7.6 Shang Tsung's morphs

[Verified — MKKomplete + game data, all 35 inputs]. There is no morph for Human Smoke or Chameleon.

| Fighter | Input | Fighter | Input |
| --- | --- | --- | --- |
| Baraka | `D, D, LK` | Raiden | `D, B, F, LK` |
| Cyrax | `BL, BL, BL` | Reptile | `RN, BL, BL, HK` |
| Ermac | `D, D, U` | Scorpion | `D, D, F, LP` |
| Jade | `F, F, D, D, BL` | Sektor | `D, F, B, RN` |
| Jax | `F, F, D, LP` | Sheeva | `hold LK, F, D, F` |
| Johnny Cage | `B, B, D, LP` | Sindel | `B, D, B, LK` |
| Kabal | `LP, BL, HK` | Smoke (Cyborg) | `F, F, LP` |
| Kano | `F, B, F, BL`, fast | Sonya | `D+LP+BL+RN` |
| Kitana | `F, D, F, RN` | Stryker | `F, F, F, HK` |
| Kung Lao | `RN, RN, BL, RN` | Sub-Zero (Classic) | `BL, BL, RN, RN` |
| Liu Kang | `hold BL, D, B, U, F, D` | Sub-Zero (Unmasked) | `F, D, F, HP` |
| Mileena | `RN, BL, HK` | Goro | `B, B, B, LK` |
| Nightwolf | `hold BL, U, U, U` | Kintaro | `hold LP 3 s, release LP` |
| Noob Saibot | `F, D, D, B, HK` | Motaro | `F, D, B, HP` |
| Rain | `RN, BL, LK` | Shao Kahn | `B, F, HK` |
| Jax (MK2) | `D, F, B, HK` | Kano (MK1) | `hold BL`, full circle back from F |
| Kung Lao (MK2) | `B, D, B, HK` | Raiden (MK1) | `B, B, F, RN` |

### 7.7 Longer combos with special moves

One or two per fighter from the Brady guide, which covers the PlayStation and Nintendo 64 games. [Reported]

| Fighter | Sequence | Result |
| --- | --- | --- |
| Baraka | Jump kick, Blade Swipe seven times | 8 hits, 62% |
| Johnny Cage | Jump kick, Shadow Kick | 2 hits, 22% |
| Cyrax | Far bomb, close bomb, uppercut | 43% |
| Jax | Jump kick, Dash Punch | 2 hits, 22% |
| Kabal | Jump kick, Nomad Dash (Brady: "Web Spin"), `LK, LK, HP, HP, D+HP` | 7 hits, 24% |
| Kano | Jump kick, Cannonball | 2 hits, 22% |
| Kitana | Fan Lift, jump kick, air fan, Square Wave Punch | 3 hits, 22% |
| Kung Lao | Jump kick, Dive Kick | 2 hits, 24% |
| Liu Kang | Jump kick, air fireball, Flying Kick | 3 hits, 28% |
| Mileena | Jump kick, sai, Ground Roll, jump kick | 4 hits, 33% |
| Nightwolf | `HP, HP, LP`, Tomahawk Swipe, Shoulder Charge | 5 hits, 30% |
| Noob Saibot | `HP, HP, LP, HK`, Teleport Slam, `HP`, jump kick | 7 hits, 36% |
| Rain | Super Roundhouse, `LP`, Super Roundhouse, uppercut | 4 hits, 43% |
| Raiden | `HP, HP, LP, LP`, walk in, uppercut | 5 hits, 37% |
| Reptile | Fast Forceball, `HP`, Slow Forceball, uppercut | 4 hits, 30% |
| Scorpion | Jump kick, Teleport Punch, spear, `HP, HP, HK, B+HK` | 7 hits, 29% |
| Sektor | Jump kick, Teleport Uppercut, `HP`, missile | 4 hits, 29% |
| Shang Tsung | Volcanic Skulls, uppercut | 4 hits, 36% |
| Sindel | Jump kick, scream, `HP, HP, LP, HK` | 5 hits, 28% |
| Smoke (Cyborg) | Jump kick, Teleport Uppercut, `HP`, spear, uppercut | 5 hits, 36% |
| Smoke (Human) | Cross-up kick, Teleport Punch, spear, uppercut | 4 hits, 33% |
| Sonya | Jump kick, Leg Grab | 2 hits, 26% |
| Stryker | `LK, HP, HP, LP`, jump kick | 5 hits, 31% |

---

## 8. Tips & strategy

1. **Make them block.** A blocked hit fills Aggressor almost three times as fast as a clean one (§4.2). Pressure is never wasted.
2. **Uppercut jump-ins.** `D+HP` is the standard answer to anyone in the air, and it is the strongest plain hit.
3. **Jump kick first, special second.** Most fighters can follow a jump kick with a rushing special (§7.7). It is an easy 20–25% with no long string to learn.
4. **Throw a player who only blocks.** The defence, `B+BL`, is not the normal block.
5. **Sweep from the edge of your range.** Hit from there and a miss is hard to punish.
6. **Save the run bar** for closing in after a freeze, spear, net or disabler.
7. **In endurance fights, play it safe.** Use projectiles and uppercuts rather than trading hits.
8. **Learn one finisher per fighter, at one range.** Close-range ones are easiest to judge. Fatalities at "sweep" range are where a sweep would just hit.
9. **Know when a fighter cannot do it.** Nightwolf's, Sektor's, Noob's and Cyborg Smoke's Friendships need distance; Scorpion's and Reptile's need you close.
10. **Losing to one opponent repeatedly?** Drop the difficulty. One forum poster found the PlayStation computer opponent much harder than the Nintendo 64 one, even on Easy *(Mortal Kombat Online)*, and the PC game is a port of the PlayStation version.

**Common mistakes:** throwing projectiles at Motaro; standing toe to toe with Shao Kahn instead of ducking; pressing Block as the last button of a string that needed it released; pressing *Default* in Keyboard Setup and finding Block and Run swapped; turning the Versus Screen off and wondering why Kodes do not work.

---

## 9. Cheats & exploits (no trainer needed)

Everything in this section was checked against the PC program or against published lists. **PC** means Windows and MS-DOS.

### 9.1 Built-in cheats, codes and switches

#### The secret `?` menu

On the **Options** screen, with the four blocks showing, hold **Up + Block + Run**. After one to two seconds the screen shakes and a `?` block opens. [Verified — game code + MKKomplete + a PC tip page]

| Option | What it does |
| --- | --- |
| **1 Button Fatalities** | One button at "Finish Him!" does the whole finisher (table below) |
| **Instant Aggressor** | The bar fills at the first hit or blocked hit |
| **Normal Boss Damage** | Bosses take full damage instead of three quarters |
| **Low Damage** | Ordinary hits take only about 2 of 166 health |
| **Health Recovery** | Both fighters slowly refill, about 3–4 points a second. Published lists say "after every hit", but the game runs it on a timer |

[Effects verified — game code]

| Button at "Finish Him!" | Finisher |
| --- | --- |
| High Punch | Brutality |
| Low Punch | Babality |
| High Kick | Fatality 1 |
| Low Kick | Fatality 2 |
| Block | Friendship |
| Run | Animality |

[Verified — game code + MKKomplete + a PC tip page. Rain's FAQ has the two kicks the other way round]

#### A second way to switch on one-button finishers

On the main menu, highlight **2 ON 2 KOMBAT** and hold **Down + Select** for about three seconds. A sound confirms it. [Verified — game code only; no published list has it and it was not play-tested]

#### Command-line switches

Make a shortcut to `MKTRILW.EXE` and add a switch after the closing quote in its *Target* box, for example `"…\MKTRILW.EXE" /treasure`. Several can be combined.

| Switch | Effect | Windows | MS-DOS |
| --- | --- | --- | --- |
| `/f_1butt` | One-button finishers | Yes | Yes |
| `/treasure` | Go straight to Shao Kahn's treasure room | Yes | Yes |
| `/instykill` | During a fight **F3** kills player 1 and **F4** kills player 2 | Yes | Yes |
| `/nosfx`, `/nocdda` | No sound effects, no music | Yes | Yes |
| `/verbose` | Print warnings and messages | Yes | Yes |
| `/showsound`, `/voptions` | Show sound driver settings; select video mode options | Yes | No |
| `/video=xx`, `/debug`, `/network`, `/noPSYQ` | Video mode, debug and network options | No | Yes |

[Verified — the usage text for both versions, found inside the Windows program + MKKomplete]

#### Hidden fighters and select-screen tricks

| Trick | How | Tag |
| --- | --- | --- |
| **Chameleon** | Pick any male ninja, then hold **Back + HP + HK + Block + Run** until the round starts. The attack buttons are the two *high* ones; one PC tip page says High Punch and Low Punch, but the other three sources agree on this version | [Verified — MKKomplete's PC list + Rain + Kamidogu] |
| **Classic fighters** | Highlight **Kano, Raiden, Jax or Kung Lao** and press **Select**, then choose as usual. Gives MK1 Kano, MK1 Raiden, MK2 Jax, MK2 Kung Lao. (Saturn: Start) | [Verified — game code + MKKomplete + Rain] |
| **Play as a boss** | No code. Use the bottom row (§2) | [Verified — game code + Rain] |
| **Random select** | Hold **Up** and press **Start** on **Noob Saibot** (player 1) or **Rain** (player 2). It can land on a boss, never on a classic fighter or Chameleon | [Verified — game code + MKKomplete + Rain] |
| **Stage select** | Hold **Up** and press **Start** on **Sonya**. The screen shakes; choose your fighter, then the arena. Rain's list adds Human Smoke, but the PC game accepts only Sonya | [Verified — game code + MKKomplete + a PC tip page] |

#### Frame-rate readout

Press **N** (or the number pad's **.**) during play to toggle a line showing game and graphics frames per second. Published lists call it "debug coordinates", but the text the Windows program prints is a speed readout. [Verified — game code; the key is also in MKKomplete and a PC tip page]

#### Kombat Kodes

Two-player only. On the Versus screen each player sets three icons with **High Punch, Low Punch and Low Kick**. Each press moves one icon forward; hold **Up** while pressing to go backward. [Verified — game code + MKKomplete]

**Icon for each digit**

| 0 | 1 | 2 | 3 | 4 | 5 | 6 | 7 | 8 | 9 |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Dragon | MK logo | Yin-yang | 3 | ? | Lightning | Goro | Raiden | Shao Kahn | Skull |

So 466-466 means player 1 presses HP four times, LP six times, LK six times, and player 2 does the same.

These 22 are **all** the kodes in the PC game. [Verified — the game's own table; every one except the last two is also in MKKomplete's PC list]

| Kode | Effect |
| --- | --- |
| 100-100 | Throwing disabled |
| 020-020 | Blocking disabled |
| 010-010 | Throwing encouraged: praise messages appear after throws |
| 033-000 | Player 1 starts with half health |
| 000-033 | Player 2 starts with half health |
| 707-000 | Player 1 starts with quarter health |
| 000-707 | Player 2 starts with quarter health |
| 044-440 | "Unikoriv Referri: Sans Power": both start with almost no health, one round only |
| 466-466 | **Unlimited run** |
| 788-322 | Fast uppercut recovery |
| 688-422 | Dark Kombat: the screen is black except when someone is hit |
| 300-300 | Silent Kombat: no music |
| 123-926 | Message: "There is no knowledge that is not power" |
| 987-666 | Message: "Hold flippers during Casino Run" (a pinball tip) |
| 282-282 | Message: "No Fear = EB button, skydive, max countdown" (another) |
| 550-550 | Message: "See the Mortal Kombat Live Tour !!" |
| 717-313 | Message: "Rain can be found in the Graveyard" |
| 448-844 | Message: "Don't jump at me – MXV" |
| 122-221 | Message: "Skunky !! – E.F." |
| 004-400 | Message: "Whatcha gun do ? – E.B." |
| 123-111 | Message: "Jack Gandolfo" |
| 111-123 | Message: "Hayden Fultz" |

#### Codes that do NOT work on PC

These appear in cheat lists, sometimes on PC pages. None of the kodes below is in the PC game's table, and none of the menu names appears in the program. [Verified as absent — game data; platforms from MKKomplete, partly confirmed by Kamidogu and an N64 page]

| Code | Where it belongs |
| --- | --- |
| 642-468 (Galaga), 246-246 (Pong) | Nintendo 64 |
| 688-433 (quick uppercuts) | Printed by one fan page. The PC code for this is 788-322 |
| 987-123 (no power bars), 321-789 (super run jumps), 555-556 (special moves disabled), 722-722 (combos disabled), 484-484 (automatic combos) | Nintendo 64 |
| 460-460 and 444-444 (Randper Kombat), 985-125 (Psycho Kombat), 109-901 (bloody), 227-227 and 022-220 (explosive) | Nintendo 64 |
| 975-310, 024-689, 040-404 (health regeneration variants) | Nintendo 64 |
| 390-000, 000-390, 390-390 (**half** damage, not double) | Nintendo 64 |
| 205-205, 769-342, 969-141, 033-564, 123-321 (winner fights Human Smoke, Noob, Motaro, Shao Kahn, Khameleon) | Nintendo 64 |
| 999-999 (revision number), 300-003 and 200-002 (messages) | Nintendo 64 |
| All arena kodes, such as 880-088 Subway, 343-343 Roof, 919-919 The Pit | Nintendo 64. On PC use Stage select |
| Attract-screen button codes for Khameleon, free play, or blue and red `?` menus (Level Select, Bloody Kombat, Collision Boxes…) | Nintendo 64, although one PC tip page prints a version |
| Hold buttons before the round to become Motaro or Shao Kahn; cyborg Smoke into Human Smoke; Down + Start on Kano for super endurance | Nintendo 64. On PC these fighters are simply on the select screen |
| "Exploding Babality"; Space Invaders; Pong and Galaga after 50 and 100 versus matches | Nintendo 64 |
| Hold Up + L1 + L2 + R1 + R2 (or Up, then L + R) for the `?` menu | PlayStation (Saturn). Same menu as PC's Up + Block + Run |
| Enter BOSS, GORO, TAUNT or FATALITY as a name; button codes using A, B, C, D | Giga Fighters handheld; Game.com |
| GameShark, Action Replay and Code Breaker codes | Console cheat devices only |
| `mk3 666 1000000` and the number codes 1995, 8000, 12345 and so on | The MS-DOS version of *Mortal Kombat 3*, a different game [Reported — GOG forum] |

### 9.2 Gameplay exploits and bugs

| Exploit | Details | Tag |
| --- | --- | --- |
| **Noob Saibot against the computer** | The computer handles his disabler (`D, F, LP`) badly. Hit with it, run in, uppercut, and throw the next one while the opponent is still in the air. The PC tip pairs this with *Health Recovery* and says it works at every difficulty, but not on Motaro, Kintaro or Goro | [Verified — PC tip page + three posters in a forum thread that does not name a platform] |
| **Duck against Shao Kahn** | Crouch without blocking, then punish his rising charge (§5.5) | [Verified — Brady + forum thread] |
| **Teleport into spear** | After Scorpion's or Human Smoke's teleport punch, the computer often fails to block the spear, which leads to a full combo | [Reported — forum; Brady lists the same chain as a combo] |
| **Baraka's Blade Spin** | `F, D, F, BL`, then keep tapping Block. The computer is said never to block it | [Reported — forum] |
| **Bait a projectile** | Jump straight back and kick just before landing. The computer often answers with a projectile; teleport in and attack | [Reported — forum] |
| **Win on time** | Take a lead, then stay half a screen away. The computer tends to hang back and the clock runs out | [Reported — forum] |
| **Feed Aggressor through blocks** | Safe strings against a blocking opponent fill the bar in about eight hits, and the other bar cannot fill while yours is lit | [Verified — game code] |
| **Block freely before a Friendship or Babality** | The old "no blocking" rule is not enforced (§4.3) | [Verified — game code + Rain] |
| **Uppercut off The Pit** | No Stage Fatality input needed | [Verified — game code + Rain + MKKomplete] |
| **Kabal's Animality without Mercy** | Every other Animality first checks that a Mercy was given. In the PC program Kabal's does not, so `hold HP, F, F, D, F, release HP` at close range should work in any winning round | [Game code only; not play-tested] |
| **One-button Animality without Mercy** | With one-button finishers on, the Run button starts the Animality without that check | [Game code only; not play-tested] |
| **The computer fluffs its finishers** | It sometimes tries one its fighter does not have; MK1 Kano just flexes while "Animality" is announced. Harmless | [Reported — GOG forum] |

**Infinite combos.** Early PlayStation discs are known for them, and Wikipedia says the last PC revision matches the corrected PlayStation release. No source found describes one that works on PC, so none is listed.

### 9.3 Save and file tricks

- **Nothing is saved except your controls.** `MKTRILW.INI` holds the keyboard and pad assignments and nothing else; difficulty, sound and the `?` menu go back to their defaults each time you start. [Verified — game code]
- **Back up `MKTRILW.INI`** before trying the *Default* button in Keyboard Setup. *Default* loads a different layout from the one GOG ships, and copying your backup over it brings GOG's back. [Verified — game code + shipped file]
- **No tower save, so use the switches.** `/treasure` replaces a tower run if you only want an ending, a demonstration or the Chameleon fight. `/instykill` with F4 clears any opponent you are stuck on. [Verified — usage text + game code]
- **Losing is not the end.** After you continue, the game returns to the main menu, and choosing the single-player mode again resumes your tower. [Reported — GOG forum]
- **Two setups side by side.** Make one shortcut with `/f_1butt` and one without, so you can switch cheats on only when you want them.

For live editing of health, fighters and arenas, see the [Mortal Kombat Trilogy trainer](../MortalKombatTrilogyTrainer/README.md).

---

## 10. Sources

**Game files read:** `MKTRILW.EXE` (GOG, Windows): input tables, combo chains, Kombat Kode table, tower and endurance tables, treasure table, arena data, menu code and usage text. Also `MKTRILW.INI`, `dixi.ini` and GOG's launcher files. GOG's copy came with no manual, and none was found to check against.

**Pages opened**

- MKKomplete, *Mortal Kombat Trilogy*: [codes](https://icemantraveler.github.io/mkksg/mkt/codes.htm), [moves for PlayStation, Saturn and PC](https://icemantraveler.github.io/mkksg/mkt/default.htm), [finishers](https://icemantraveler.github.io/mkksg/mkt/finishers.htm), [arenas](https://icemantraveler.github.io/mkksg/mkt/arenas.htm), [combos](https://icemantraveler.github.io/mkksg/combos/mkt_ps1.htm).
- Rain, *PlayStation Mortal Kombat Trilogy FAQ*, 26 October 1996: <https://ad.dlh.net/ru/cheats/17723/mortal-kombat-trilogy.html>.
- *Official Mortal Kombat Trilogy Fighter's Kompanion*, BradyGames, 1996 (PlayStation and Nintendo 64), scanned text at the Internet Archive: <https://archive.org/download/brady-games-official-mortal-kombat-trilogy-fighters-kompanion-strategy-guide_20220307/>.
- Cyberly, PC cheats sent in by readers: <https://www.cyberly.org/game-cheats/pc/mortal-kombat-trilogy.html>.
- Kamidogu, *Mortal Kombat Trilogy*: <https://www.kamidogu.com/mortal-kombat-trilogy/>.
- Mortal Kombat Online forum: [code list, 2005](https://www.mortalkombatonline.com/t/classic/mk-trilogy-codes/qG5LSmQBNzR) (the same text as MKKomplete's, so not counted as a second source) and [the computer opponent, 2003](https://www.mortalkombatonline.com/t/classic/the-ai-in-mkt/B2nSQ2w1P4).
- Nintendo 64 cheat page, used only to place codes on the right platform: <https://userpages.umbc.edu/~blanchet/n64/mortal.htm>.
- Wikipedia: <https://en.wikipedia.org/wiki/Mortal_Kombat_Trilogy>.
- GOG: [store page](https://www.gog.com/en/game/mortal_kombat_trilogy); forum threads on [keyboard controls](https://www.gog.com/forum/mortal_kombat/what_are_the_keyboard_controls), [playing with a keyboard](https://www.gog.com/forum/mortal_kombat/can_this_be_played_with_keyboard_controls), [the Start button](https://www.gog.com/forum/mortal_kombat/mk_trilogy_start_button), [computer finishers](https://www.gog.com/forum/mortal_kombat/ai_never_does_fatalities), [the MK3 cheat menu](https://www.gog.com/forum/mortal_kombat/mk3_cheat_menu) and [the Kommunity Patch](https://www.gog.com/forum/mortal_kombat/mortal_kombat_trilogy_kommunity_patch/page1).

**Corrections to the earlier version of this guide**

- **`?` menu:** the input is Up + Block + Run on the Options screen, not an eight-button hold on the main menu.
- **Chameleon** needs High Kick, not Low Punch. **Random select** starts on Noob Saibot and Rain, not Kano and Sub-Zero. **Classic fighters** need Select alone.
- **Kombat Kodes:** 13 of the 24 listed do nothing on PC. 044-440 was called unlimited run (that is 466-466), 390-000 "double damage" (it is half damage, and N64 only) and 010-010 "maximum throwing damage" (published lists describe only praise messages). Eight of the ten icons in the key were wrong, and so were the buttons.
- **Towers:** 8, 9, 10 and 11 battles, not 8, 10 and 12. The treasure boxes per tower were wrong.
- **Moves:** dozens of rows were wrong, among them Kano's rising Cannonball and missing Chokehold, Rain's Control Orb, Scorpion's Hell Hand, Reptile's first Fatality, Noob's Stage Fatality, Classic Sub-Zero's Babality and an Animality he does not have, and several Brutalities.
- **Stage Fatalities:** seven arenas, not eight; the Pit II has none. The Scorpion's Lair uppercut was missing.
- **Shao Kahn** is fought on his own version of the Pit III, never on the Roof; the old sections 5 and 6 disagreed.
- **Block, Friendship and Babality:** the old rule was wrong for this game.
- **Normal Boss Damage** was said to remove Motaro's immunity to projectiles. It only removes the bosses' damage reduction.
- Memory addresses, internal numbers and trainer instructions were removed.
