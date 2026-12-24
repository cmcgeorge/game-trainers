# Jumpman Lives! — Clue Book & Strategy Guide

*Shamusoft Designs (Dave Sharpless) / Apogee Software, 1991 · Covers: the 45-level registered DOS build `JMAN2.EXE` (Borland Turbo Pascal 6.0, EXEPACK-compressed) under DOSBox, cross-checked against the game's released Turbo Pascal source code*

> **Spoiler levels.** Sections 1–4 are spoiler-light. Section 5 lists every level with its hazards.

## Contents

1. [The game at a glance](#1-the-game-at-a-glance)
2. [Getting started](#2-getting-started)
3. [Controls](#3-controls)
4. [How the game works](#4-how-the-game-works)
5. [Campaign & level guide](#5-campaign--level-guide)
6. [Maps](#6-maps)
7. [Reference](#7-reference)
8. [Tips & strategy](#8-tips--strategy)
9. [Cheats & exploits (no trainer needed)](#9-cheats--exploits-no-trainer-needed)
10. [Sources](#10-sources)

**Where facts come from.** Almost everything here was read from the game's own **source code** (the Turbo Pascal units `JMLIVES!.PAS`, `ROUTINES.PAS`, `WRITESU.PAS`, `GLOBALS.PAS` and the 45 level units `SC01U`…`SC45U`), from the in-game **help** and **story** screens that ship with it, and from this repository's reverse-engineering notes, whose memory offsets — taken from the source's linker map — matched the running `JMAN2.EXE`. Source-derived facts are marked *(source)*. The shipped game is not identical to that source: where the two were found to differ by playing it (the skip and save keys, the length of the Advanced mission), this guide follows the shipped game.

---

## 1. The game at a glance

Saturn's Sagan Institute of Astronomy has been seeded by radicals with hundreds of "Neutronic Interpulsed TechnoBombs". You are the government's top anti-terrorist agent, equipped with JUMP boots (*Jet-controlled Upward Movement Propulsion*). On every screen you must **grab every bomb to defuse it** while avoiding traps — above all the laser-guided **SmartDarts**, which kill on contact *(the game's Story screen)*.

- **Kind of game:** single-screen platformer in the mould of Epyx's 1983 *Jumpman*: girders, ladders, ropes, and a different trap on every screen.
- **Win condition:** clear every screen of a mission with Jumpmen to spare. Remaining Jumpmen are converted to bonus points at the end.
- **Players:** 1–4, taking turns, each with their own lives and score *(source)*.

### Version notes

- Wikipedia describes the original release as three episodes — the first shareware, the other two sold by Apogee. The source contains a small shareware build (two screens) and the full build used here; the full build offers the missions in §2.
- Apogee withdrew the game a few months after its June 1991 release when Epyx, holder of the *Jumpman* copyright, objected *(Wikipedia)*.
- A level **editor** and library manager are in the registered build (`E` on the main menu); the unregistered build says *"The editor is only available in the registered version"* *(source)*. The help screen says the editor needs a Microsoft-compatible mouse. Apogee's hint sheet adds the editor basics: `S` saves the level, `F1`+`F2` together abort, `T` test-plays it; to play your levels normally, store them in a named **library** with the built-in library manager (and extract them again to re-edit). The editor cannot create the built-in levels' special effects (falling bombs, dragons, moving walls, UFOs) *(hint sheet)*.

### Running it today

Run `JMAN2.EXE` under DOSBox. It auto-detects VGA > EGA > CGA; force a mode with `/VGA`, `/EGA` or `/CGA`, and silence it with `/NOSOUND` *(help; source)*. The game reprograms the PC timer to about **290 ticks per second** for its own timing and keeps the DOS clock right by passing every 16th tick on *(source)*, so DOSBox's `cycles` setting affects smoothness but not the speed of the bonus countdown.

---

## 2. Getting started

### Main menu *(source: `Main_Selector`; help)*

| Key | Action |
| --- | --- |
| `↑` / `↓` | Choose the "player of interest" (player 1–4) |
| `←` / `→` | Change that player's input device (keyboard, joystick 1, joystick 2) |
| `C` | Calibrate the joystick **or** redefine keys (depending on the device) |
| `T` | Test the input device |
| `P` | Number of players (press repeatedly) |
| `S` | **Start** |
| `E` | Editor (registered version) |
| `H` | High scores — the Hall of Fame |
| `R` | Story |
| `L` | Help |
| `D` | Credits |
| `O` | Ordering info |
| `Esc` | Quit |
| `Tab` ×4 | **Trainer mode** — see §9.1 |

### Choosing a mission *(source: `Check_It`)*

After `S`, pick a mission by number:

| Key | Mission | Screens | Bonus per Jumpman left at the end |
| --- | --- | --- | --- |
| `1` | **Beginner** | 12 (levels 1–12) | 100 |
| `2` | **Intermediate** | 15 (levels 13–27) | 250 |
| `3` | **Advanced** | 18 (levels 28–45) | 500 |
| `4` | **Grand Loop** | all 45 | 750 |
| `5` | **Randomizer** (spelled "RANOMIZER" on screen) | endless; all 45 shuffled, reshuffled after each pass, always starting with *Fire! Fire!* | none |
| `6` | **Saved game** (only shown if a save exists) | resumes where you saved | — |
| next free number up to `9` | Custom missions made with the editor, listed after the saved game (if any `.JML` files are present) | as built | 500 |

### First hour

Play **Beginner** at the default speed (4). Learn the straight-up jump, the directional jump and ladders on *Nothing to It*, then meet the robots and the invaders. Practise anything that kills you repeatedly in **trainer mode** (§9.1).

---

## 3. Controls

### In play *(source; help)*

| Key | Action |
| --- | --- |
| `←` / `→` | Walk left / right |
| `↑` / `↓` | Climb up / down ladders and ropes |
| `Space` | Jump. With a direction held: jump that way. Alone: jump straight up |
| `1` … `8` | Set speed: `1` fastest, `8` slowest, `4` default. The change takes effect the next time Jumpman beams in (new screen, lost life, etc.) |
| `F1` | Pause / unpause. While paused, `D` saves a 320×200×256 screen image to disk |
| `Esc` | Abort the mission (asks to confirm) and return to the menu — **any high score is lost** |
| `Ctrl`+`Alt`+`Del` | Emergency exit to DOS (handled by the game itself) |

Keys can be redefined with `C` on the main menu; defaults are the arrows and `Space`. Joysticks must be calibrated before starting — the game refuses with *"Joy n not calibrated"* otherwise *(source)*.

---

## 4. How the game works

### 4.1 Bombs, bonus and points *(help; source)*

| Event | Points |
| --- | --- |
| Each bomb collected | **100** (not in Grand Puzzles) |
| Grand Puzzle special bombs | **500** each — four are hidden among the ordinary bombs, which score nothing there |
| Clearing a screen | the remaining **time bonus** |
| Killing creatures | points (amount not documented) |
| End of mission | 100 / 250 / 500 / 750 per Jumpman left (Beginner / Intermediate / Advanced / Grand Loop) |
| Every **10,000** points | an extra Jumpman |

**Time bonus.** Most screens start the bonus at **1500**; three start at **0** (*Invasion*, *Dragon Slayer*, *Gunfighter*). It drops by **100 every 1,100 timer ticks — about every 3.8 seconds** — so it lasts roughly 57 seconds, and it does not fall while you are dying *(source)*. The countdown is in real time, independent of your speed setting.

### 4.2 Lives

You start with **7 Jumpmen** (21 in trainer mode). When a player's Jumpmen run out his game ends and the high-score table is checked; in multi-player games the others continue *(source)*.

### 4.3 Speed

The speed setting sets how many timer ticks pass between movement frames *(source)*:

| Speed | 1 | 2 | 3 | 4 | 5 | 6 | 7 | 8 |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Ticks per move | 3 | 7 | 11 | 15 | 17 | 20 | 27 | 38 |
| Approx. moves/second | 97 | 42 | 26 | 19 | 17 | 15 | 11 | 8 |

Because the bonus drains in real time, a faster speed means more bonus — and less time to react.

### 4.4 SmartDarts *(source: `MoveDots`)*

Most screens allow up to a set number of SmartDarts at once (§5). A dart appears at a random edge and **drifts slowly** across the screen. The moment it lines up with Jumpman's **column or row**, it turns and **fires straight at him at high speed**. A dart that leaves the screen is gone. So:

- When a dart is drifting toward your line, **step out of the line** before it crosses, or be ready to move the instant it turns.
- You are most exposed on ladders and ropes, where you can't sidestep — the help screen's own advice is to scan all four edges, especially when climbing or at the end of a girder.

### 4.5 Movement

Walking is 4 pixels per step; climbing 2. A directional jump follows a fixed arc and a straight-up jump a fixed vertical path *(source)*. Falling too far costs a life. The player record also tracks touching a draggable block, so some screens have blocks that move with you *(source; not examined in detail)*.

---

## 5. Campaign & level guide

"Darts" = the maximum number of SmartDarts on that screen *(source: each level's `Play` call)*. "Featured hazard" is taken from the sprite and variable names in each level's source unit; where a level has no special code, its danger is just its layout plus the darts.

### 5.1 Beginner — levels 1–12

| # | Screen | Bonus | Darts | Featured hazard |
| --- | --- | --- | --- | --- |
| 1 | Nothing to It | 1500 | 1 | None — layout only |
| 2 | Robots | 1500 | 0 | **Two robots** on fixed patrol routes; each time you grab a bomb, an idle robot starts its next run |
| 3 | Invasion | **0** | 0 | Invader ships that fire |
| 4 | Jumping Blocks | 1500 | 0 | Hopping projectiles |
| 5 | Grand Puzzle I | 1500 | 1 | Puzzle screen with four 500-point bombs; ladder tricks |
| 6 | Bombs Away | 1500 | 0 | Falling bombs that explode |
| 7 | Dragon Slayer | **0** | 0 | A dragon (and a spear) |
| 8 | Vampire | 1500 | 0 | Bats |
| 9 | Hailstones | 1500 | 0 | Falling hailstones |
| 10 | Figurit | 1500 | 2 | None — a layout puzzle |
| 11 | Gunfighter | **0** | 0 | A gun-toting rival Jumpman |
| 12 | Follow the Leader | 1500 | 0 | A Jumpman that follows you |

### 5.2 Intermediate — levels 13–27

| # | Screen | Bonus | Darts | Featured hazard |
| --- | --- | --- | --- | --- |
| 13 | Easy Does It | 1500 | 1 | None — layout only |
| 14 | Vine Madness | 1500 | 2 | None — vines/ropes layout |
| 15 | Hopping Heights | 1500 | 0 | Hopping projectiles |
| 16 | Fire! Fire! | 1500 | 1 | Fires |
| 17 | Hotfoot | 1500 | 2 | Explosions under foot |
| 18 | Builder | 1500 | 2 | None — layout only |
| 19 | Ladder Challenge | 1500 | 1 | Special ladders |
| 20 | HereThereEverywhere | 1500 | 2 | Level-specific moving element (uses a second Jumpman sprite) |
| 21 | A Ladder Please | 1500 | 2 | None — layout only |
| 22 | Pyrimid | 1500 | 1 | None — layout only |
| 23 | Round About | 1500 | 2 | Level-specific moving element |
| 24 | In Big Trouble | 1500 | 1 | None — layout only |
| 25 | Jungle | 1500 | **4** | Darts |
| 26 | The Roost | 1500 | 0 | Birds |
| 27 | Grand Puzzle II | 1500 | 0 | Puzzle screen with four 500-point bombs |

### 5.3 Advanced — levels 28–45

| # | Screen | Bonus | Darts | Featured hazard |
| --- | --- | --- | --- | --- |
| 28 | Look Out Below | 1500 | 1 | Girders |
| 29 | Jump and Run | 1500 | **4** | Darts |
| 30 | Now You See It... | 1500 | 2 | Things that disappear |
| 31 | Sreddal | 1500 | 0 | "Ladders" spelled backwards — special ladders |
| 32 | A Bit of Roping.. | 1500 | 1 | None — ropes layout |
| 33 | Figurits Revenge | 1500 | 2 | None — a layout puzzle |
| 34 | Walls | 1500 | 0 | Walls |
| 35 | The Pit | 1500 | 2 | None — layout only |
| 36 | Hellstones | 1500 | 0 | Falling stones (like *Hailstones*) |
| 37 | Zig Zag | 1500 | 0 | Projectiles |
| 38 | The Tree | 1500 | 1 | Falling bombs that explode |
| 39 | Freeze | 1500 | 2 | Freezing hazard |
| 40 | Tarzan | 1500 | 2 | None — ropes/vines layout |
| 41 | Hurricane | 1500 | 0 | A hurricane (uses a second Jumpman sprite) |
| 42 | Going Down? | 1500 | **4** | Darts plus a moving element |
| 43 | Hatchlings | 1500 | 0 | Creatures that hatch and chase you |
| 44 | Roll Me Over | 1500 | 2 | Rolling objects |
| 45 | Grand Puzzle III | 1500 | 3 | Puzzle screen with four 500-point bombs |

### 5.4 Strategy for the zero-bonus screens

*Invasion*, *Dragon Slayer* and *Gunfighter* give no time bonus, so there is no reason to hurry: drop your speed (e.g. `6`–`8`), learn the pattern, and only move when it is safe. Speed changes take effect when you next beam in.

### 5.5 Grand Puzzles

On the three Grand Puzzles the ordinary bombs score nothing; **four special bombs worth 500 each** are hidden among them *(help)*. They are puzzles in the literal sense: **some bombs are traps**, and the order matters. Apogee's own hint sheet gives the solutions *(hint sheet)*:

- **Grand Puzzle I (level 5):** leave the **four bombs in the centre** alone — they do not give you the ladder pieces you need to reach the top. The four bombs **on the top** are the 500-pointers.
- **Grand Puzzle II (level 27):** take them in this order — the four bombs on top; the top 500-point bomb; the bomb to its left; the second and third 500-point bombs; the bomb to the left of the last 500-point bomb; the bomb on the second level from the bottom, on the left; then, once Jumpman has turned **invisible**, the last 500-point bomb.
- **Grand Puzzle III (level 45):** avoid the **red square**. Collect bombs until the square changes colour (yellow in EGA/VGA), then stand just **left of the second bomb from the right on the bottom row**. When the yellow square touches Jumpman the whole screen changes. On the new screen four bombs are worth 500 and **every other bomb is instant death**: take the bomb you are standing next to, the middle bomb on the bottom, the bomb in the upper-left corner, and the bomb at the top of the down rope.

### 5.6 Apogee's hints for other screens *(hint sheet)*

| Screen | Hint |
| --- | --- |
| 4 Jumping Blocks | If a block is about to hit you, jump first in a direction you know is safe — a block can't throw you while you are already jumping |
| 6 Bombs Away | You can climb **up** a down-rope: jump onto it and immediately jump off again, and you land on the next level up without a big jump or the risk of going all the way to the top |
| 7 Dragon Slayer | At the start run to the first bump, stand on it and jump straight up to clear the dragons; do the same at the third bump (the second can be avoided); after the second jump you are clear |
| 8 Vampire | The bats move at the same speed whatever your speed setting, so set the fastest speed you can handle (`3` or `2`) and outrun them |
| 26 The Roost | Hold **Up** at the start; when Jumpman starts up the ladder, pull back down. Collect the upper bombs fast; for the two new bombs that appear at the bottom, climb down quickly and cross to the other side to dodge the birds |
| 33 Figurits Revenge | First take the bomb to his immediate right, then the one in the lower-right corner; four bombs must be taken **in flight** (mid-jump) |
| 39 Freeze, 43 Hatchlings | The monsters move at a fixed rate — raise your speed |
| 41 Hurricane | Stuck at the right-hand side? Jump out of the right edge — Jumpman comes back in on the left |

General rules from the same sheet: there are **two kinds of rope** — one you can climb up, one you only slide down (you can fall off an up-rope, but a down-rope won't let you move sideways) — and you lose a life if you **step** off a ledge, which is why jumping matters.

---

## 6. Maps

The level layouts are compiled into the executable as binary data and **were not decoded**, so no maps are reproduced. Each screen's playfield is 320×168 pixels, with the status lines (JUMPMEN, LEVEL, SCORE, PLAYER, RUN SPEED, BONUS) below it *(source)*.

---

## 7. Reference

### 7.1 Level order and source units *(source)*

The play order does not follow the source file numbering; for reference:

| Levels | Source units, in order |
| --- | --- |
| 1–12 | SC27, SC02, SC06, SC04, SC07, SC03, SC12, SC05, SC11, SC18, SC23, SC21 |
| 13–27 | SC01, SC41, SC43, SC28, SC10, SC08, SC17, SC34, SC38, SC44, SC14, SC39, SC22, SC15, SC13 |
| 28–45 | SC09, SC19, SC24, SC29, SC37, SC31, SC32, SC40, SC30, SC33, SC42, SC20, SC45, SC36, SC25, SC35, SC16, SC26 |

### 7.2 Files

| File | Contents |
| --- | --- |
| `JMLIVES!.SAV` | The single saved game (371 bytes: player count, mission, level, four player records) |
| `JMLIVES!.CFG` | Input devices, key definitions and player count (written when you start a game) |
| `*.JML` | Custom missions from the editor |

---

## 8. Tips & strategy

1. **Scan all four edges**, especially before climbing or stepping to the end of a girder *(help)*. Darts and dropped objects come from the edges.
2. **Get off a dart's line early.** A dart only shoots once it lines up with your row or column.
3. **Use the straight-up jump** to grab bombs above you and to hop over things on your own girder.
4. **Pick your speed per screen.** Learn a screen slowly, then replay it faster for bonus; on the three zero-bonus screens there is no reason to rush.
5. **Watch the 10,000-point thresholds** — an extra Jumpman each time.
6. **Save when asked.** Every fifth screen the game offers *"Save your game now?"* (but not in the Randomizer). There is only one save, so think before overwriting a good one.
7. **Don't press `Esc` to "restart".** Aborting a mission throws away the score and any high-score entry.

**Common mistakes:** climbing a long ladder with a dart drifting toward your column; running at speed 1 on an unfamiliar screen; forgetting that a new speed only applies after you next beam in.

---

## 9. Cheats & exploits (no trainer needed)

### 9.1 Built-in cheat codes, debug modes and launch switches

**Trainer mode — press `Tab` four times in a row on the main menu** (any other key in between resets the count); the whole screen blinks to confirm it. Press it firmly: very quick taps may not register. [Verified — played in the shipped `JMAN2.EXE` under DOSBox; also in the game source and Apogee's own hint sheet, which calls it "Cheat Mode"]

It gives every player **21 Jumpmen** instead of 7 when you start a mission, and lasts until you quit the program.

**Skip a screen — `Ctrl`+`Backspace` during play.** The next screen comes up; you keep your Jumpmen and score but get no time bonus. **You don't need trainer mode for this:** it also works in a normal game. [Verified — played in the shipped `JMAN2.EXE`, with and without trainer mode; the key is on Apogee's hint sheet]

**Keys that don't work here.** The released source code differs from the shipped game: the source skips with `Backspace`+`Esc` and saves on any screen with `Backspace`+`S`. In the shipped game `Backspace`+`Esc` only brings up the "Abort game?" question, `Backspace` alone does nothing, and `Backspace`+`S`, `Ctrl`+`S` and `Alt`+`S` all failed to save. You can only save when the game offers to, after every fifth screen.

**Command-line switches:** `/VGA`, `/EGA`, `/CGA` force a graphics mode; `/NOSOUND` disables all sound. [Verified — help screen and source]

**Pause screenshot:** `F1` to pause, then `D` dumps the screen to disk. [Verified — help screen and source]

No other codes or debug keys exist in the source. Second-pass web searches found no other cheat listings for this game (download archives and Apogee's history pages mention none), so the Tab code and the skip key are the only ones known.

### 9.2 Gameplay exploits and bugs

| Item | Details | Tag |
| --- | --- | --- |
| **Speed for score** | The bonus drains in real time (≈100 points per 3.8 s), so a fast speed setting on a screen you know earns noticeably more | [Verified] — source (timer and bonus code) |
| **No bonus loss while dying** | The bonus countdown pauses during the death animation | [Verified] — source |
| **Randomizer start** | The Randomizer always opens with *Fire! Fire!*, then plays the rest in a shuffled order, reshuffling after each full pass | [Verified] — source |
| **Robots wake on bombs** | On *Robots*, idle robots start moving only when you collect a bomb — study their routes before grabbing the next one | [Verified] — source |
| **Climbing a down-rope** | Jump onto a down-rope and straight off again to reach the level above without a long jump (Apogee's tip for *Bombs Away*) | [Reported] — Apogee hint sheet |
| **Screen wrap on *Hurricane*** | Jumping out of the right edge brings Jumpman back in on the left | [Reported] — Apogee hint sheet |
| **Fixed-speed monsters** | Bats (*Vampire*), freeze monsters (*Freeze*) and hatchlings (*Hatchlings*) move at a fixed rate whatever your setting, so a faster speed simply outpaces them | [Reported] — Apogee hint sheet; consistent with the source's per-player speed table (§4.3) |
| **Grand Puzzle trap bombs** | On the Grand Puzzles some bombs block your way up or kill outright; the sheet's collection orders (§5.5) avoid them | [Reported] — Apogee hint sheet |

### 9.3 Save and file tricks

- **One save slot.** `JMLIVES!.SAV` holds one game. **Copy it** before saving over a good position; copy it back to restore. Reload it with menu option `6`. [Verified — source]
- **Start where you like.** Pick a mission, skip ahead with `Ctrl`+`Backspace`, and answer `Y` to *"Save your game now?"* after any fifth screen. Menu option `6` then starts you there. [Verified — played]
- **21 Jumpmen in a normal game.** A game saved in trainer mode keeps its 21 Jumpmen when you reload it later without the Tab code. [Verified — played]
- **There is no save-anywhere key** in the shipped game, even in trainer mode (9.1).
- **Practise in trainer mode**, then play the real mission normally.
- **DOSBox:** the game paces itself from the reprogrammed PC timer, so `cycles` only needs to be high enough for smooth play.

For direct memory/save editing, see the [Jumpman Lives! trainer](../JumpmanLivesTrainer/README.md).

---

## 10. Sources

- *Jumpman Lives!* Turbo Pascal 6.0 source code (archive.org `jml_src.7z`), a local copy of which was read for this guide: `JMLIVES!.PAS` (mission selection), `WRITESU.PAS` (menu, `Tab` counter, mission menu, save restore), `ROUTINES.PAS` (play loop, bonus timer, darts, trainer-mode keys, save/load), `GLOBALS.PAS` (speed table), `SC01U`–`SC45U` (levels), and the TheDraw help/story screens `MAINHELP.TD`, `JMSTORY.TD`.
- This repository: [`JumpmanLivesTrainer/docs/ReverseEngineering.md`](../JumpmanLivesTrainer/docs/ReverseEngineering.md) (offsets from the source's linker map matched against `JMAN2.EXE` running in DOSBox), [`JumpmanLivesTrainer/README.md`](../JumpmanLivesTrainer/README.md), and the earlier [`StrategyGuide.md`](../JumpmanLivesTrainer/docs/StrategyGuide.md).
- Wikipedia, *Jumpman Lives!*: <https://en.wikipedia.org/wiki/Jumpman_Lives!> (credits, release, episodes, withdrawal).
- Apogee Software, *Jumpman Lives! — Instructions, Hints, Tips and Cheat Mode!* (two-page hint sheet, created by Dave Sharpless), formerly `ftp://ftp.3drealms.com/misc/jumpman.pdf`; archived copy: <https://web.archive.org/web/20151130210957/ftp://ftp.3drealms.com/misc/jumpman.pdf> (cheat mode, Grand Puzzle solutions, per-level hints, level editor keys).
- 3D Realms, *The Apogee Legacy #11 — Dave Sharpless* (2006 interview, which links the hint sheet): <https://web.archive.org/web/20250326064339/https://legacy.3drealms.com/news/2006/03/the_apogee_legacy_11.html> (archived copy; the original site is offline).
- Classic DOS Games and DOS Games Archive entries (shareware vs registered downloads, 45 levels in the commercial version, freeware status, no cheats listed): <https://www.classicdosgames.com/game/Jumpman_Lives.html>, <https://www.dosgamesarchive.com/download/jumpman-lives>.

**Corrections to the earlier per-trainer guide:** its per-level tips were not drawn from the source and several are wrong (robots don't chase — they run fixed routes; the levels' hazards are listed above from the code). It said the bonus should be earned "in under 15 seconds" — the bonus actually lasts about 57 seconds (100 points per ~3.8 s). It described `Backspace` alone as skipping a level — the shipped game needs `Ctrl`+`Backspace`. It omitted the Grand Puzzles' 500-point bombs and the Randomizer's fixed first screen.

**Correction to the first version of this guide (second pass):** it advised collecting every bomb on the Grand Puzzles; Apogee's hint sheet shows some bombs there are traps (they withhold the ladder pieces on *Grand Puzzle I*, and on *Grand Puzzle III*'s second screen every bomb except four is instant death) — §5.5 now follows the sheet. It also gave the trainer-mode skip as `Backspace`+`Esc` and a save-anywhere key, both taken from the source; playing the shipped game showed the skip is `Ctrl`+`Backspace` and the save key does not work. The source also ends the Advanced mission after 15 screens; the shipped game plays all 18.

**Confidence legend:** [Verified] = confirmed by the game's own source/help or this repository's binary evidence (two independent sources where marked); [Reported] = one secondary source.
