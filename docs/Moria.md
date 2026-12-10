# The Dungeons of Moria (UMoria 5.5.2) — Clue Book & Strategy Guide

*Robert Alan Koeneke (VMS Moria, 1983) and James E. Wilson (UMoria, the C version) / non-commercial freeware, 1983–1994 · Covers: UMoria 5.5.2 (21 July 1994), the 32-bit MS-DOS build compiled with DJGPP v2.01 and PDCurses 2.2 (runs under CWSDPMI), played in DOSBox / DOSBox-X*

> **Spoiler levels.** Sections 1–4 are spoiler-light. Section 5 (Walkthrough) and the maps are full spoilers, as are the monster and item tables in section 7 and the tricks in section 9. Moria rebuilds its dungeon every time you change level, so nothing here spoils a layout. What it spoils is how the game's rules, monsters and items work.

**Where the numbers come from.** Most figures in this guide were read straight out of the UMoria 5.5.2 source code: monster and item stats, spell levels, shop stock, formulas and the Balrog's behaviour. That is the code base this DOS build was compiled from (source tag `v5.5.2`, [github.com/dungeons-of-moria/umoria](https://github.com/dungeons-of-moria/umoria/tree/v5.5.2)). The rest comes from the manual and spoiler files shipped with it. Where those documents disagree with the code, the code wins, and the guide says so.

---

## Contents

1. [The game at a glance](#1-the-game-at-a-glance)
2. [Getting started](#2-getting-started)
3. [Controls](#3-controls)
4. [How the game works](#4-how-the-game-works)
5. [Walkthrough: the descent guide](#5-walkthrough-the-descent-guide)
6. [Maps](#6-maps)
7. [Reference](#7-reference)
8. [Tips & strategy](#8-tips--strategy)
9. [Cheats & exploits (no trainer needed)](#9-cheats--exploits-no-trainer-needed)
10. [Sources](#10-sources)

---

## 1. The game at a glance

**What it is.** Moria is a single-character, turn-based roguelike with ASCII graphics. You create one adventurer in a small walled town that has six shops. Below the town lie the Mines of Moria. Every staircase you take builds a brand-new level 66 squares tall and 198 wide (three screens by three). Each dungeon level is 50 feet deeper than the last. Nothing moves until you act. Death is permanent.

**How you win.** Kill **the Balrog**. In 5.5.2 the game places one "winning monster" on every level generated at **dungeon level 50 (2,500 ft) or deeper**, until you have won. It picks between the Balrog and **Evil Iggy** with equal odds. Iggy is only a decoy: the source itself calls him "not a win creature, just a royal pain". So about half of all levels from 2,500 ft down hold the Balrog. Some web sources give a shallower depth such as 1,950 ft. The code is clear: nothing places the Balrog above level 50, and its own monster-memory text says it is "normally found at depths of 2500 feet". The manual says it "will appear on most levels after level 49".

The game ends the moment the Balrog dies: *"\*\*\* CONGRATULATIONS \*\*\* You have won the game."* You cannot save a winner. You retire by quitting (`Q` with roguelike keys, `Ctrl-K` with original keys), and the score gets a large bonus. There is no need to climb back to town. Section 5.12 covers one trap: dying before you retire takes the win away.

**What kind of game it is.** Moria is a long, attritional dungeon crawl with no story or quests. The strategy is about deciding how deep it is safe to go:

- build a character;
- buy and find equipment;
- identify unknown potions, scrolls, wands and staffs;
- learn every monster (the game keeps a "monster memory" for you);
- dive to 2,500 ft without dying.

The game is famous as the ancestor of *Angband*.

**Versions.** Moria began in 1983 as a VMS Pascal game by Robert Alan Koeneke, with Jimmey Wayne Todd. James E. Wilson ported it to C as **UMoria** in 1987, and version 5.0 (1989) merged the separate ports into one code base. **5.5.2 (21 July 1994)** was the last classic release, and this guide covers it. Release dates are from [Wikipedia](https://en.wikipedia.org/wiki/Moria_(1983_video_game)). Versions 5.3.1 to 5.5.1 play almost identically, and 5.5.2 accepts characters saved by any 5.x version (FAQ Q6). Older versions differ in many details: 4.87, VMS Moria, Amiga Moria 3.0, BOSS, Imoria and others. Do not trust their spoilers for this game. The modern C++ "Umoria Restoration Project" (5.7.x, for Windows, macOS and Linux, from [umoria.org](https://umoria.org/download/)) is a close descendant if you would rather not run DOS.

**This DOS build.** The executable is a 32-bit protected-mode DOS program (DJGPP v2.01, PDCurses 2.2). It needs a 386 or better and the DPMI server **`CWSDPMI.EXE`**, which must sit next to the game or on the `PATH`. DOSBox and DOSBox-X run it without any extra setup. Notes for running it today:

- **No copy protection.** Moria was always free (copying allowed, selling forbidden).
- **Speed settings do not matter.** The game is strictly turn-based, so DOSBox `cycles` only affect how fast the screen redraws.
- **`MORIA.CNF`** sits next to the executable and configures the PC version (`ibmpc/CONFIG.DOC` in the source):
  - `SAVE <file>` and `SCORE <file>`: where your save game and high-score file live. The defaults are `MORIA.SAV` and `MORIA.SCR` in the same folder as `MORIA.CNF`. Add `;n` after the save name (`SAVE c:\games\moria.sav;n`) to stop the game asking for a file name.
  - `KEYBOARD ROGUE` or `KEYBOARD VMS`: which command set is the default. `VMS` means the original set. The sample `MORIA.CNF` that ships with the PC version selects `KEYBOARD ROGUE`.
  - `IBMBIOS`: reads the keyboard through the BIOS so the numeric keypad works.
  - `GRAPHICS 177 249`: draws walls as a solid shaded block and floors as a centred dot instead of `#` and `.`. Change it to `GRAPHICS 35 46` for classic `#` and `.`.
  - `RAWIO`: faster output; also stops DOS from swallowing `Ctrl-P` (previous message) as its printer toggle.
- **Save file.** The game saves only when you press `Ctrl-X` (or when it crashes, as a "panic save").
- **The DJGPP package's own readme** (`m552-386.readme`) adds little to this:
  - The build is UMoria 5.5.2 compiled with DJGPP v2.01 and PDCurses v2.2. The maintainer
    calls it the last official PC release.
  - Its only setup instruction is to edit `MORIA.CNF` for your system. It does not mention the
    keypad, Num Lock or `IBMBIOS`.
  - A missing scores file is created automatically, so deleting it resets the high-score list.
  - A separate 16-bit Borland build (`MOR55288.ZIP`) exists for machines below a 386. It is not
    the version this guide covers.
  - The 5.5.2 source tree has no DJGPP-specific keyboard code. The keypad notes below therefore
    come from the shared PC code, and the readme neither confirms nor contradicts them for this
    build.
- **Keypad (with `IBMBIOS`).** These mappings come from the PC keyboard code in the source (`ibmpc/ms_misc.c`):
  - The keypad digits always move you, in either command set.
  - With **roguelike** keys, **Shift** + keypad runs, and keypad with **Num Lock on** *tunnels*. Leave Num Lock off unless you mean to dig.
  - Keypad `-` and `Del` rest one turn.
  - Keypad `Ins` shows the inventory.
  - Keypad `+` repeats the last message (roguelike keys only).

---

## 2. Getting started

### 2.1 Character creation, step by step

1. **Race:** choose one of eight. Section 2.2 has the table.
2. **Sex:** height and weight only. A female character starts with **+50 gold** "to help offset the weight penalty". This is in the manual and the code.
3. **Roll stats.** `Space` rerolls and `Esc` accepts, as often as you like. Each stat is rolled as **5 + 1d3 + 1d4 + 1d5** (8–17), and then your race's adjustment is added. The game throws away any roll whose 18 dice total under 43 or over 53. Before race and class, your six stats therefore always **sum to between 73 and 83**. Rerolling only moves points between stats, so reroll for the *shape* you want, not for an all-high set.
4. **Class:** only the classes your race allows are offered. The class's stat adjustments are added **after** you accept the roll.
5. **Starting gold** is worked out from social class, a random roll and your stats. Low stats give *more* gold, high Charisma gives more, and you always get at least 80.
6. **Name** your character.

Your hit points for **every level from 1 to 40 are rolled at this point** and stored. The game also rejects rolls whose level-40 total is extreme. Losing and regaining levels later will not re-roll your hit points.

### 2.2 Races

| Race | STR | INT | WIS | DEX | CON | CHR | Hit die | Exp needed | Infravision | Classes allowed |
|---|---|---|---|---|---|---|---|---|---|---|
| Human | 0 | 0 | 0 | 0 | 0 | 0 | 10 | 100% | none | all six |
| Half-Elf | −1 | +1 | 0 | +1 | −1 | +1 | 9 | 110% | 20 ft | all six |
| Elf | −1 | +2 | +1 | +1 | −2 | +1 | 8 | 120% | 30 ft | all but Paladin |
| Halfling | −2 | +2 | +1 | +3 | +1 | +1 | 6 | 110% | 40 ft | Warrior, Mage, Rogue |
| Gnome | −1 | +2 | 0 | +2 | +1 | −2 | 7 | 125% | 40 ft\* | Warrior, Mage, Priest, Rogue |
| Dwarf | +2 | −3 | +1 | −2 | +2 | −3 | 9 | 120% | 50 ft | Warrior, Priest |
| Half-Orc | +2 | −1 | 0 | 0 | +1 | −4 | 10 | 110% | 30 ft | Warrior, Priest, Rogue |
| Half-Troll | +4 | −4 | −2 | −4 | +3 | −6 | 12 | 120% | 30 ft | Warrior, Priest |

\*The manual's table says 30 ft for Gnomes; the game's race table gives them 40 ft.

Relative racial skills, from the manual (1 = worst, 10 = best):

| Race | Disarm | Search | Stealth | Perception | Fighting | Bows | Saving throw |
|---|---|---|---|---|---|---|---|
| Human | 5 | 5 | 5 | 5 | 5 | 5 | 5 |
| Half-Elf | 6 | 7 | 7 | 6 | 4 | 6 | 6 |
| Elf | 8 | 9 | 7 | 7 | 3 | 9 | 7 |
| Halfling | 10 | 10 | 10 | 10 | 1 | 10 | 10 |
| Gnome | 9 | 7 | 9 | 9 | 2 | 8 | 9 |
| Dwarf | 6 | 8 | 3 | 5 | 9 | 5 | 8 |
| Half-Orc | 3 | 5 | 3 | 2 | 8 | 3 | 3 |
| Half-Troll | 1 | 1 | 1 | 1 | 10 | 1 | 1 |

### 2.3 Classes

| Class | Hit die bonus | STR | INT | WIS | DEX | CON | CHR | Extra exp | Magic |
|---|---|---|---|---|---|---|---|---|---|
| Warrior | +9 | +5 | −2 | −2 | +2 | +2 | −1 | +0% | none |
| Mage | +0 | −5 | +3 | 0 | +1 | −2 | +1 | +30% | mage spells (INT), from level 1 |
| Priest | +2 | −3 | −3 | +3 | −1 | 0 | +2 | +20% | prayers (WIS), from level 1 |
| Rogue | +6 | +2 | +1 | −2 | +3 | +1 | −1 | +0% | a few mage spells (INT), from level 5 |
| Ranger | +4 | +2 | +2 | 0 | +1 | +1 | +1 | +40% | most mage spells (INT), from level 3 |
| Paladin | +6 | +3 | −3 | +1 | 0 | +2 | +2 | +35% | all prayers, more slowly (WIS), from level 1 |

- **Hit die.** Your hit die is the race's die plus the class bonus. A Human Warrior rolls d19 per level, a Gnome Mage d7 and a Half-Troll Warrior d21.
- **Experience needed.** The race and class percentages are *added*: a Gnome Ranger needs 125 + 40 = 165% of the base experience. The spoiler file `exp.doc` multiplies them instead (it gets 175% for the same character). The game adds them.
- **Skill growth.** Fighting, bows, saving throw, disarming and magic devices improve with level at class-dependent rates. Warriors gain fighting skill twice as fast as Mages and Priests (`FEATURES.NEW`).

Relative class skills, from the manual (1 = worst, 10 = best):

| Class | Fight | Bows | Save | Stealth | Disarm | Devices | Perception | Search |
|---|---|---|---|---|---|---|---|---|
| Warrior | 10 | 6 | 3 | 2 | 4 | 3 | 2 | 2 |
| Mage | 2 | 1 | 10 | 5 | 6 | 10 | 8 | 5 |
| Priest | 4 | 3 | 6 | 5 | 3 | 8 | 4 | 4 |
| Rogue | 8 | 9 | 7 | 10 | 10 | 6 | 10 | 10 |
| Ranger | 6 | 10 | 8 | 7 | 6 | 7 | 6 | 6 |
| Paladin | 9 | 5 | 4 | 2 | 2 | 4 | 2 | 2 |

**Priests and edged weapons.** The manual says Priests "prefer blunt weapons". The 5.5.2 code has **no penalty** for a Priest using a sword, so this is flavour text only. The same goes for Mages wearing gloves: there is no glove penalty in this version.

### 2.4 Recommended builds

- **First game: Dwarf or Half-Orc Warrior, or a Human Warrior.** You get the most hit points, no spells to fumble, and strong fighting skill growth. The manual itself recommends a warrior or rogue for your first few adventures. A Half-Troll Warrior has the biggest hit die of all (d21) and the worst everything else.
- **Rogue (Halfling, Gnome, Half-Elf or Human).** Excellent stealth, searching and disarming, decent melee and good bows. It gains a few utility spells from level 5, including Detect Monsters, Phase Door and Identify.
- **Ranger (Human, Half-Elf or Elf).** The best archer, with almost the whole mage spell list (everything except Genocide). The catch is +40% experience needed.
- **Priest or Paladin (Dwarf or Human).** Healing, Bless, *Orb of Draining* (a ball spell that does double damage to evil monsters) and Holy Word. Priests do not need the book to *learn* a prayer, only to cast it.
- **Mage (Gnome, Elf or Human).** Fragile early on, but becomes the strongest class once Frost Ball, Haste Self, Teleport Other and Genocide come online.

### 2.5 Your starting kit

Every class starts with these items in the pack. None of them are equipped yet, so **wield and wear them before you leave town**:

- 5 Rations of Food;
- 5 Wooden Torches (4,000 turns of light each);
- a Cloak;
- a Stiletto dagger (1d4);
- plus a class item: **Soft Leather Armour** (Warrior), **[Beginners-Magick]** (Mage, Rogue, Ranger) or **[Beginners Handbook]** (Priest, Paladin).

### 2.6 The first hour

1. Press `i` and `e` to see what you have. Wield the dagger and a torch, and wear the cloak and armour (`w`).
2. **Shop.** Stores are numbered `1`–`6` on the town map; walk onto a number to enter. Prices are base prices before the shopkeeper's mark-up.
   - General Store: Flasks of Oil (3 gp each). They double as a thrown fire weapon (2d6 fire) and as lantern fuel.
   - General Store: a Brass Lantern (35) if you can afford it, plus Iron Spikes and extra food.
   - Weaponsmith: a better weapon. A Sling (5) with Iron Shots, or a Short Bow (50) with Arrows, gives you ranged damage.
   - Armoury: cheap armour bits — a Soft Leather Cap (4), Soft Leather Boots (7) and Leather Gloves (3).
   - Temple: Potions of Cure Light Wounds (15).
   - Alchemist: Scrolls of Phase Door (15).
3. **Save** with `Ctrl-X`, restart and continue. Saving often protects you from crashes; section 9.3 explains what it cannot protect you from.
4. **Go down the single `>` in town.** Level 1 is 50 ft. Learn the symbols (`/` identifies any character on screen) and fight weak monsters. Come back up (`<`) when you are low on hit points, light or food. Hit points and mana regenerate twice as fast while resting (`R` then `*` rests until both are full).
5. **Avoid the town's Battle-Scarred Veteran** (7d8 hit points, AC 30) at character level 1. Townspeople give **no experience** ("since your character grew up in this world of intrigue", says the manual).
6. Once you can afford them, buy **Scrolls of Word-of-Recall** (150 base) from the Temple or Alchemist. They are your ticket home from the deep levels and your ride back down.

---

## 3. Controls

Moria has two complete command sets. You can switch between them at any time with `=` (option 7, "Rogue like command set"), with `MORIA.CNF` (`KEYBOARD ROGUE` or `KEYBOARD VMS`), or by starting the game with `-o` (original) or `-r` (roguelike). The roguelike set is easier if you have no keypad.

### 3.1 Movement

| Direction | Original (keypad) | Roguelike |
|---|---|---|
| North-west / North / North-east | `7` `8` `9` | `y` `k` `u` |
| West / stay / East | `4` `5` `6` | `h` `.` `l` |
| South-west / South / South-east | `1` `2` `3` | `b` `j` `n` |
| Run in a direction | `.` then direction | `Shift` + direction letter |
| Tunnel in a direction | `T` then direction | `Ctrl` + direction letter |
| Move without picking up | `-` then direction | `-` then direction |

Walking into a monster attacks it. Walking into rubble or a wall does nothing unless you tunnel. A count on a tunnel command keeps digging until you break through or something interrupts.

### 3.2 Commands

| Action | Original | Roguelike | Notes |
|---|---|---|---|
| Aim a wand | `a` | `z` | needs a direction |
| Use a staff | `u` | `Z` | |
| Quaff a potion | `q` | `q` | |
| Read a scroll | `r` | `r` | Identify and Recharge scrolls can be cancelled with `Esc` without using them up |
| Eat | `E` | `E` | |
| Fill lamp with oil | `F` | `F` | lantern holds up to 15,000 turns; a flask adds 7,500 |
| Fire/throw | `f` | `t` | wield the launcher, then throw the ammunition |
| Bash door, chest or monster | `B` | `f` | shield bash if you wear a shield |
| Browse a book | `b` | `P` | |
| Cast a mage spell | `m` | `m` | needs the book, light, and not blind or confused |
| Pray | `p` | `p` | as above |
| Learn new spells | `G` | `G` | when `Study` shows on the status line |
| Open door/chest (picks locks) | `o` | `o` | countable |
| Close a door | `c` | `c` | broken doors cannot be closed |
| Jam a door with a spike | `j` | `S` | more spikes, stronger jam |
| Disarm a trap or chest | `D` | `D` | countable; success gives experience |
| Search once | `s` | `s` | countable; stops when something is found |
| Toggle search mode | `S` | `#` | doubles time per move, but also doubles regeneration |
| Rest | `R` | `R` | `R` then a number, or `*` to rest until hit points and mana are full |
| Look (with monster memory) | `l` | `x` | `5` / `.` looks in every direction |
| Identify a screen symbol | `/` | `/` | then offers monster memory for that letter |
| Inventory / equipment | `i` / `e` | `i` / `e` | 22 pack slots |
| Wear/wield / take off | `w` / `t` | `w` / `T` | |
| Drop | `d` | `d` | |
| Swap primary and secondary weapon | `x` | `X` | keep a bow and a melee weapon ready |
| Inscribe an item | `{` | `{` | inscribe a single digit to select the item by that digit |
| Character sheet (screen or file) | `C` | `C` | |
| Locate / scroll the map | `L` | `W` | |
| Reduced map of whole level | `M` | `M` | shows where the stairs are |
| Up / down stairs | `<` / `>` | `<` / `>` | |
| Previous messages | `Ctrl-P` | `Ctrl-P` | a count shows up to 22 messages |
| Redraw the screen | `Ctrl-R` | `Ctrl-R` | |
| Options | `=` | `=` | |
| Scoreboard | `V` | `V` | |
| Version and credits | `v` | `v` | |
| Help | `?` | `?` | |
| Shell to DOS | `!` | `!` | type `EXIT` to return |
| Save and quit | `Ctrl-X` | `Ctrl-X` | |
| Quit **without saving** (kills the character) | `Ctrl-K` | `Q` | for a winner this retires the character |
| Wizard mode | `Ctrl-W` | `Ctrl-W` | see 9.1 — permanently bars the score |

**General rules:**

- Control keys can also be typed as two keystrokes: `^` followed by the letter.
- **Counts.** With roguelike keys, type digits and then the command (`99s` searches 99 times). With original keys, type `#`, the digits, then the command; for a movement count, press `Space` after the number. A count of `0` means 99. Any keypress stops a count, a run or a rest.
- At item prompts, a **lower-case** letter picks the item immediately. An **upper-case** letter describes it first and asks you to confirm. `*` lists all choices.

### 3.3 Options (`=`)

| # | Option | Default | Advice |
|---|---|---|---|
| 1 | Cut known corners when running | on | |
| 2 | Examine potential corners when running | on | turn off when fleeing — the monster cuts the corner |
| 3 | Print self during a run | off | |
| 4 | Stop when map sector changes | off | |
| 5 | Treat open doors as empty space while running | off | |
| 6 | Prompt to pick up objects | off | turn on to stop auto-pickup |
| 7 | Rogue-like command set | off\* | \*the shipped PC `MORIA.CNF` turns it on |
| 8 | Show weights in inventory | off | **turn on** — weapon weight decides your blows |
| 9 | Highlight and notice mineral seams | off | **turn on** if you dig for treasure |
| 10 | Beep for invalid character | on | |
| 11 | Display rest/repeat counts | on | |

Your options are stored in your save file and survive death.

### 3.4 Command-line switches

`moria [-norsw] [savefile]`, from the source and `CONFIG.DOC`:

| Switch | Effect |
|---|---|
| `-n` | Start a new character even if a save file exists |
| `-o` / `-r` | Force the original / roguelike command set |
| `-s` / `-S` | Show all scores / only your scores, then exit |
| `-w` | Start in wizard mode, or **resurrect a dead character** — see 9.1 |

---

## 4. How the game works

### 4.1 Stats and the 18/xx scale

Stats run from 3 to 18, then from 18/01 to **18/100**, the maximum. Internally the game counts 18/xx as 18 + xx, so 18/50 = 68 and 18/100 = 118. The wizard-mode editor uses that scale. Many formulas use thresholds on it.

**Spell stat (INT for Mages, Rogues and Rangers; WIS for Priests and Paladins).** Your mana is roughly this factor × your level + 1 (`spells.doc`):

| INT or WIS | 3–7 | 8–17 | 18–18/49 | 18/50–18/69 | 18/70–18/89 | 18/90–18/99 | 18/100 |
|---|---|---|---|---|---|---|---|
| Mana factor | 0 (no spells at all) | 1 | 1.5 | 2 | 2.5 | 3 | 4 |

**Constitution.** Extra hit points per character level (`con_adj` in the source):

| CON | 3–6 | 7–16 | 17 | 18–18/75 | 18/76–18/98 | 18/99–18/100 |
|---|---|---|---|---|---|---|
| Hit points per level | −4 to −1 | 0 | +1 | +2 | +3 | +4 |

A Mage with INT under 8 or a Priest with WIS under 8 can cast nothing.

When a stat changes, everything that depends on it changes at once. Raise CON and your hit points rise; raise INT or WIS and you get more mana and may be able to learn more spells (`FEATURES.NEW`).

### 4.2 Experience and levels

- You level up by **killing monsters**, **disarming traps and picking locks**, **using an unknown item for the first time** (when that use identifies it), and **casting each spell successfully for the first time**. That last one is worth 4 × the spell's experience value, a nice bonus for high-level spells.
- **Experience per kill = the monster's base experience × the monster's level ÷ your level.** The same kill is worth less as you level up. Section 7.11 lists every monster's base value and level.
- The maximum character level is **40**; the experience cap is 9,999,999. Section 7.3 has the full table, adjusted for your race and class percentage.
- Some monsters and potions **drain experience**, which can cost you levels. A Potion of Restore Life Levels (Temple, 400 base) brings back everything up to your maximum. No spell or prayer in 5.5.2 restores experience, so keep a few potions.

### 4.3 Hit points, healing, food and light

- **Hit points** at each level = your pre-rolled total for that level (see 2.1) + your CON bonus × your level.
- **Regeneration** is faster while resting or in search mode (×2), and with a Regeneration item (×1.5), which also burns food faster. Poison stops hit-point regeneration.
- **Food.** You become *Hungry* below 2,000 food units and *Weak* below 1,000. Below 300 you start fainting, which can be lethal in a fight. If the counter falls below zero you take starvation damage. A Ration of Food gives 5,000; anything over 15,000 is wasted. Being hasted burns food much faster: an extra (speed)² units per turn.
- **Light.** Rooms are often lit; corridors are not. Without a light source you cannot see the map, read, search, pick locks or disarm. A torch lasts 4,000 turns. Torches found in the dungeon carry a random amount. A lantern holds up to 15,000 turns and is refilled with Flasks of Oil (`F`). "Your light is growing faint" appears at 50 turns or less.

### 4.4 Melee combat

- **Hitting.** Your fighting skill, plus your weapon's and stats' bonuses, against the monster's armour class. A "miss" may in fact have reached the target but done no damage. Fighting a monster you cannot see is harder.
- **Damage** per blow is the weapon's dice plus its magical damage bonus, possibly multiplied by a slay (see below), plus a chance of a critical hit.
- **Blows per round** depend on your STR and DEX against the weapon's weight. Most players get this wrong:
  - If STR × 1.5 is less than the weapon's weight in pounds, the weapon is **too heavy**. You get one blow and a to-hit penalty.
  - Otherwise, work out the **ratio = STR value ÷ weapon weight in pounds**, using the internal STR value (18/50 = 68, 18/100 = 118). Then read the table, which is the game's own blows table:

| Ratio (STR ÷ lb) | DEX 3–9 | DEX 10–18 | 18/01–18/49 | 18/50–18/89 | 18/90–18/99 | 18/100 |
|---|---|---|---|---|---|---|
| under 2 | 1 | 1 | 1 | 1 | 1 | 1 |
| 2 to under 3 | 1 | 1 | 1 | 1 | 2 | 2 |
| 3 to under 4 | 1 | 1 | 1 | 2 | 2 | 3 |
| 4 to under 5 | 1 | 1 | 2 | 2 | 3 | 3 |
| 5 to under 7 | 1 | 2 | 2 | 3 | 3 | 4 |
| 7 to under 9 | 1 | 2 | 2 | 3 | 4 | 4 |
| 9 or more | 2 | 2 | 3 | 3 | 4 | 4 |

  *Example:* STR 18/90 (108) with a 12 lb Katana gives a ratio of 108 ÷ 12 = 9, the bottom row. With DEX 18/90 that is 4 blows of 3d4. The same character with a 28 lb Zweihander (4d6) gets a ratio of 3.9 and only 2 blows. **More blows of a lighter weapon usually win.** Turn on option 8 to see weights.

- **Slays and brands.** Only one multiplier applies per blow. The game checks them in this order and uses the first that matches:

| Order | Weapon ability | Multiplier | Applies to |
|---|---|---|---|
| 1 | Slay Dragon (SD) | ×4 | dragons (`d`, `D`) |
| 2 | Slay Undead (SU), Holy Avenger (HA) | ×3 | undead |
| 3 | Slay Animal (SA) | ×2 | animals |
| 4 | Slay Evil (SE), Holy Avenger (HA) | ×2 | evil monsters (includes the Balrog) |
| 5 | Frost Brand (FB) | ×1.5 | monsters marked "hurt by frost" |
| 6 | Flame Tongue (FT) | ×1.5 | monsters marked "hurt by fire" |

- **Fighting barehanded** gives two fist strikes.
- **Bashing** (`B` / `f`) uses your weight and strength, and a shield adds its damage. It can stun a monster for a few free hits, but you may be knocked off balance and lose 2–3 turns. Big monsters often "ignore your bash". The Balrog **can never be stunned**: its 3,000 hit points always beat the stun roll.
- **Armour class** makes you harder to hit, absorbs part of each hit (AC 30 absorbs about 15%), and body armour reduces acid damage. Heavy body armour carries a to-hit penalty shown as `(-n)`.

### 4.5 Missile combat

Wield a launcher, then throw (`f` / `t`) the matching ammunition. The launcher **multiplies** the missile's damage (`FEATURES.NEW`):

| Launcher | Ammunition | Multiplier |
|---|---|---|
| Sling | Rounded Pebbles, Iron Shots | ×2 |
| Short Bow / Long Bow / Composite Bow | Arrows | ×2 / ×3 / ×4 |
| Light Crossbow / Heavy Crossbow | Bolts | ×3 / ×4 |

A bow's own to-hit and to-damage count only when you fire its proper ammunition. Ego ammunition exists (*of Fire*, *of Slay Evil*, *of Slay Animal*, *of Dragon Slaying*). Thrown **Flasks of Oil** burst into fire for 2d6 and cost 3 gp each, the best early ranged attack for any class. Keep a bow as your secondary weapon and swap with `x` / `X`.

### 4.6 Speed

Speed is the single most important deep-dungeon stat.

- **Monster speeds.** In section 7.11, ×1 means a monster acts once per normal player turn, ×2 twice and ×3 three times; 1/2 means every second turn.
- **Your speed.** You are normally ×1. Each **permanent** speed item adds one step, and they stack: a Ring of Speed (+1), Boots of Speed (+1). **Temporary** haste adds one more step, from a Potion of Haste Self, the mage spell Haste Self or a Staff of Speed. Several temporary hastes stack only in duration (FAQ Q5).
- **Displays.** The status line shows *Fast* or *Very Fast*; anything faster still reads *Very Fast*. Carrying more than your weight limit slows you.
- **Key speeds:** the Emperor Lich, ancient dragons, the Ancient Multi-Hued Dragon (AMHD) and Evil Iggy act at ×2. **The Balrog acts at ×3.**

### 4.7 Magic

- **Learning.**
  - Mages, Rogues and Rangers must carry the book that holds a new spell. They choose which spell to learn with `G` when *Study* appears, and can bank choices for later.
  - Priests and Paladins receive a random prayer from those they qualify for, even without the book, but need the book to cast it.
  - Each spell keeps a fixed letter inside its book, so book 1 spell `c` is always Phase Door.
- **Failure chance** = the spell's base failure − 3 × (your level − the spell's level) − 3 × (your stat bonus − 1), never below 5% or above 95%. If you cast **without enough mana**, failure rises by 5% per missing point. Whether or not the spell works, you faint for up to 5 turns per missing point, and there is a 1 in 3 chance you **lose a point of CON**.
- **Casting conditions.** You cannot read spells while blind or confused, or without light.
- **Monster saving throws.** Monsters may resist sleep, confusion, slow, polymorph and teleport-other, and higher-level monsters resist more often. **Undead never sleep**, and neither do monsters marked "no sleep" in section 7.11.
- **Elements.** A bolt or ball does **double damage** to a monster that is hurt by that element, and **one quarter** to a monster that breathes it. Never fire-bolt a fire breather. One quirk: monsters "susceptible to bright light" also take double damage from **lightning**, because the game uses the same flag for both. This covers many undead, eyes and jellies.
- **Ball spells** do full damage on a direct hit, half damage one square away and a third two squares away (FAQ).

Section 7.4 has every spell with its level and mana cost for all five casting classes.

### 4.8 Resistances and breath weapons

- **Breath damage.** Every breath weapon does **one third of the monster's current hit points**; lightning does a quarter. A badly wounded dragon breathes weakly, and a full-strength AMHD (2,080 HP) breathes for 693.
- **Fire and cold.** Damage is divided by 3 with one resistance and by 9 if you have **both** a permanent resistance (from an item) and a temporary one (from a potion or Resist Heat and Cold). Two permanent resistances do not stack.
- **Acid.** Halved if you wear armour for it to corrode, divided by 3 with a resistance and no armour, divided by 4 with both.
- **Lightning.** Divided by 3 with a resistance.
- **Poison gas.** Cannot be resisted in this version.
- Breath and elemental hits also **destroy items** in your pack: lightning breath can damage items too in 5.x.

### 4.9 Monster memory

Every time you see a monster do something, the game records it: attacks, spells, breaths, resistances, movement, the treasure it carries and how many you have killed. Read it with `l` / `x` (look) or `/` + the monster's letter. Kill enough of a kind and the memory starts to show its armour class and hit dice. **The memory survives your character's death** and is inherited by your next character through the save file (manual §11).

### 4.10 Shops and haggling

- **The six shops:** `1` General Store, `2` Armoury, `3` Weaponsmith, `4` Temple, `5` Alchemy shop, `6` Magic shop. Each has one of three possible owners, picked at random. Section 7.5 lists what each shop can stock.
- **Haggling.** Type a price, or `+n` / `-n` to change your last offer; `Return` repeats your last increment. Insult a shopkeeper too often and you are thrown out for a while. If you consistently reach the shopkeeper's final price, the game starts quoting that final price at once. Items under 10 gp do not count towards this.
- **Prices** depend on the owner's greed, your Charisma and **your race against the owner's race**. Owners give their own race the best prices, as low as 95% for Halflings, Gnomes and Dwarves at a same-race shop. Half-Orcs and Half-Trolls are charged the most nearly everywhere.
- **Selling** gives up to the owner's purse limit: 200–300 gp at a General Store, up to 32,000 gp at the best Armoury, Weaponsmith, Alchemist or Magic shop. A shop buys only its own kind of goods, and never items it considers worthless or cursed. **Selling an unknown item identifies it**, and you learn that flavour for good (manual §6.3).
- **Restocking.** Stock turns over every 1,000 game turns that you spend **in the dungeon** (not in town). When you restore a saved game, the shops also turn over once for each real-world day since you saved, up to 10. Something you sold may be gone when you come back.

### 4.11 Identification

Unknown potions, scrolls, wands, staffs, rings and amulets show random flavours (colours, titles, woods, metals, stones) that change from game to game. Ways to learn what they are:

- **use them**, which also gives experience the first time;
- **read Scrolls of Identify** (the mage spell Identify works too);
- **sell one to a shop**;
- **buy one**: items bought in shops are always identified.

The game writes automatic notes on items:

| Note | Meaning |
|---|---|
| `{tried}` | used, but not identified by it |
| `{empty}` | a wand or staff with no charges |
| `{damned}` | known to be cursed |
| `{magik}` | you sensed the item is magical; high-level characters notice this far more often |

Cursed items cannot be removed until you use Remove Curse (scroll, mage spell, priest prayer or Staff of Remove Curse).

### 4.12 The dungeon

- **Size and layout.** Each level is 66 × 198 squares with rooms, corridors, secret doors and mineral veins. **Every staircase builds a brand-new level**; no level is ever stored. Only the town keeps its layout, for the whole life of a character.
- **Stairs.** Each dungeon level is generated with **1–2 up staircases and 3–4 down staircases**. Some may hide behind secret doors. Find them with search, Find Traps/Doors, Detect Doors/Stairs or Magic Mapping. You do not arrive on a staircase.
- **Monsters.** A level starts with roughly 17–32 monsters, more the deeper you go, and new ones wander in over time. Normal monsters never exceed level 40 (2,000 ft). Below that you meet the same top tier more often, plus the winning monster at level 50 and deeper.
- **Objects.** Treasure is generated up to item level 50. One item in 12 is generated as if from a deeper level, and the chance of a level-50 roll grows with depth.
- **Veins.** Quartz veins (`%` with option 9) hold treasure in 1 of 40 squares, magma veins in 1 of 90. Granite holds none and is slow to dig. Permanent rock (the level's outer wall) cannot be dug at all. Treasure shows as `$` (metal) or `*` (gems) embedded in the vein.
- **Trap doors** drop you one level. **Scrolls of Teleport Level** move you one level up or down at random.
- **Word of Recall.** Read in the dungeon, it returns you to town after 26–55 turns. Read in town, it takes you to the **deepest level you have reached**. It is not an emergency escape: use Phase Door or Teleport for that.

**Traps** you may find: open and covered pits, arrow traps, trap doors, sleep gas, "hidden object" squares (harmless: *"Hmmm, there was something under this rock"* leaves you an item), strength darts, teleport runes, rockfalls, corrosion gas, summoning runes, fire traps, acid traps, poison gas, blinding gas, confusion gas, slowing darts, constitution darts, and secret doors. Chests carry their own traps: poison needle, gas, explosion, summoning runes or multiple traps.

### 4.13 Score

Your score is your maximum experience + 100 × your deepest level + gold ÷ 100 + the value of your equipment + 50 × your current level, and it never goes down between saves. A winner who retires gets **+5,000,000 maximum experience and +250,000 gold** added first. Wizard-mode, resurrected and panic-saved characters are never entered on the scoreboard.

---

## 5. Walkthrough: the descent guide

Moria has no plot and no fixed maps, so this "walkthrough" is a depth-by-depth plan of what you meet, what you need and when to move on. The monster and item depths are the game's own figures; section 7 has the full tables. "Level n" is the dungeon level; feet = n × 50.

### 5.1 The town (level 0)

- One screen of streets with six shops and one down staircase, all inside a wall. Day and night alternate every 5,000 game turns. There are 4 townspeople by day and 8 by night.
- **Townspeople to know:**
  - Filthy Street Urchins and Squint-Eyed Rogues steal gold or items.
  - Mean-Looking Mercenaries (5d8 HP) and Battle-Scarred Veterans (7d8 HP, AC 30) can kill a level-1 character.
  - No townsperson gives experience.
- **Shopping priorities**, after the first trip (2.6):
  - Potions of Cure Light, Serious and Critical Wounds (Temple).
  - Phase Door scrolls (Alchemist).
  - Flasks of Oil (General Store).
  - A launcher and ammunition (Weaponsmith).
  - Word-of-Recall scrolls (Temple or Alchemist) as soon as you can afford them.
  - Casters: buy the next spell book as soon as you reach the level for its spells. The Magic shop sells all four mage books; the Temple sells all four prayer books.

### 5.2 Levels 1–5 (50–250 ft): learning the ropes

- **Dangerous here:**
  - The **Floating Eye** (`e`, level 1) never moves, but its **paralysing gaze** hits anyone who stands next to it. Without free action, never step next to it to fight. Kill it with missiles or oil, or leave it alone.
  - **Mushroom patches** (`,`): grey (confusion), yellow (fear), spotted (poison), and **white (level 5, paralysis)**. Kill them from range.
  - **Worm masses** and **Giant White Mice** (`w`, `r`) **breed**. Leave the level rather than farm an exploding population.
  - Novice mages, priests, rogues and warriors (`p`, level 2) — the rogues steal gold.
  - The **Poltergeist** (`G`, level 3) is fast and invisible and moves through walls.
  - The **Radiation Eye** (`e`, level 3) drains STR by touch; the **Disenchanter Eye** (level 5) disenchants equipment.
  - **Creeping Copper Coins** (`$`, level 4) — poisonous, but they drop coins.
- **Aim:** reach character level 8–10, buy a real weapon and armour, a lantern and a ranged attack.
- **Rule of thumb:** dungeon level ≈ half your character level is comfortable early on.

### 5.3 Levels 6–10 (300–500 ft): orcs and thieves

- **Dangerous here:**
  - **Orcs** (`o`, level 6, 9d8 hit points, AC 32) are tough for their depth and common from here on; fight them in corridors.
  - **Bloodshot Eyes** blind you by gaze.
  - **Purple Mushrooms** drain CON.
  - **Red Jellies** and **Red Nagas** drain STR.
  - **Bandits** (level 8) steal gold and teleport away; **Brigands** (level 10) steal items.
  - **Orc Shamans** (level 9) cast wounds and slow.
  - **King Cobras** (level 9) blind and poison.
  - **Disenchanter Molds** (level 10).
- **Useful finds:** wands of Magic Missile and Stinking Cloud, the first ego weapons and armour.
- **Aim:** a Potion stock of Cure Serious and Critical Wounds, and at least one Word-of-Recall.

### 5.4 Levels 11–15 (550–750 ft): the first real threats

- **Dangerous here:**
  - **Nasty Little Gnomes** (`p`, level 11) teleport and summon.
  - **Vorpal Bunnies** (level 11) are fast breeders.
  - The **Grape Jelly** (`J`, level 12) **drains experience by touch** and drains mana. Do not melee it.
  - **Priests** (`p`, level 12) cast **Hold Person** (paralysis).
  - **Air Spirits** (level 12) are fast and invisible.
  - **Magic Users** (level 13) blind and summon.
  - **Hill and Frost Giants**, **Ogres**, **Black Orcs**.
  - **White Dragon Bats** (level 14) breathe frost.
- **Useful finds:** **Potions of Healing** (from level 12); Scrolls of Enchant Weapon and Armour (level 12, also sold by the Alchemist); wands of Lightning Bolts and Stone-to-Mud; rings of Resist Fire and Resist Cold (level 14, also sold in the Magic shop).
- **Aim:** a good main weapon (with a slay if possible), body armour around AC 20 total, and an escape you can always use (Phase Door plus a Teleport scroll or staff).

### 5.5 Levels 16–20 (800–1,000 ft): giants and invisible things

- **Dangerous here:**
  - The **Umber Hulk** (`U`, level 16) confuses with its attacks.
  - **Quasits** (level 16) are invisible, teleport you to them and blink away.
  - **Gelatinous Cubes** eat other monsters.
  - **Trolls** (`T`, level 17) have lots of hit points and hit hard.
  - **Earth Spirits** move through walls.
  - **Stone Giants** and **Uruk-Hai**.
  - The **Disenchanter Ooze**.
  - The **Quylthulg** (`Q`, level 20) is invisible and summons monsters.
- **Useful finds:** amulets of Wisdom and Charisma (level 20); Scrolls of Teleport Level (level 20); wands of Frost Bolts, Teleport Away and Polymorph.
- **Aim:** **See Invisible** soon. It comes from a Ring of See Invisible (level 40), a Crown of Seeing, a Slay Undead / Holy Avenger / Defender weapon, the Amulet of the Magi, or temporarily from Potions of Detect Invisible or the Priest's Sense Invisible. Also get **free action**: Gloves of Free Action, a Crown of Might, a Defender weapon or the Amulet of the Magi.

### 5.6 Levels 21–25 (1,050–1,250 ft): wights and golems

- **Dangerous here:**
  - The **Iron Golem** (`g`, level 22) is slow (×1/3) but has 80d8 hit points and AC 99 — just walk away.
  - **Killer Beetles** (`K`) hit hard.
  - The **Black Ooze** breeds and drains mana.
  - **Banshees** (level 24) are fast, invisible and move through walls.
  - **Forest Wights** (`W`, level 24) **drain experience** by touch.
  - **Berzerkers** and **Giant Trolls**.
- **Level 25 is the classic stat-gain depth.** Potions of Strength, Intelligence, Wisdom, Dexterity, Constitution and Charisma, and Potions of Restore Mana, start appearing here. The FAQ calls level 25 "best for gain stat potions". Wands of Wall Building also appear (section 9.2 shows what they do to monsters that never move).
- **Aim:** stat gains, a stock of Restore Life Levels potions (Temple) for experience drain, and Cure Critical Wounds by the dozen.

### 5.7 Levels 26–30 (1,300–1,500 ft): undead and young dragons

- **Dangerous here:**
  - **White Wraiths** (level 26) and **Vampires** (`V`, level 27) drain experience; Vampires also cast Hold Person and scare.
  - **Mages** (`p`, level 28) blind, confuse, summon and teleport you to them.
  - The **Black Knight** (level 28) and the **Ice Troll**.
  - The **Giant Purple Worm** (level 29, 65d8 hit points, acid and poison).
  - **Young Blue, Green and White Dragons** (`d`, level 29).
  - **Grave Wights** (level 30) and **Skeleton Trolls**.
- **Useful finds:** rings of Strength, Dexterity, Constitution and Intelligence (level 30); wands of Fire Bolts; Heavy Crossbows and Two-Handed Swords.
- **Aim:** resistance to fire and cold on equipment, and a reliable ranged attack.

### 5.8 Levels 31–35 (1,550–1,750 ft): liches and mature dragons

- **Dangerous here:**
  - **Ghosts** (`G`, level 31) are fast, invisible and move through walls.
  - The **Ogre Mage** summons.
  - The **Invisible Stalker** (`E`, level 32) is ×3 speed and invisible.
  - **Ninjas** poison and drain STR.
  - **Barrow Wights**.
  - The **Lich** (`L`, level 34) teleports you to it, drains your mana, blinds, confuses and paralyses.
  - **Master Vampires**.
  - The **Spirit Troll** drains WIS and moves through walls.
  - The **Necromancer** (level 35) summons undead.
  - **Mature White Dragons** and **Young Red and Black Dragons** (level 35).
- **Useful finds:** **Scrolls of Genocide** (level 35); wands of Lightning Balls (level 35, also in the Magic shop).
- **Aim:** permanent speed if you are lucky (Boots of Speed can turn up at any depth as a rare ego item), and enough hit points to survive a mature dragon's breath — up to 213 from a full-health Mature Multi-Hued Dragon.

### 5.9 Levels 36–40 (1,800–2,000 ft): the top of the food chain

All of the deadliest normal monsters live here. Everything below level 40 is the same crowd, met more often:

- the **Young Multi-Hued Dragon** (level 36) and **mature dragons**;
- the **Xorn**, which moves through walls;
- the **Iridescent Beetle** (level 37), whose attack paralyses;
- the **King Lich** and **King Vampire** (level 37);
- **ancient dragons** (`D`, levels 38–40, ×2 speed, 696–840 hit points) and **Black Wraiths**;
- the **Emperor Wight**, at ×2 speed;
- the **Nether Wraith** (level 39), which summons undead and moves through walls;
- the **Sorcerer** (level 39, ×2), which casts one turn in three, including summon monster, summon undead and teleport-to;
- the **Death Quasit** (level 40), ×3 speed and invisible;
- the **Emperor Lich** (level 40), ×2 speed and 1,520 hit points. It eats wand charges in melee and heals itself from them;
- the **Ancient Multi-Hued Dragon** (level 40), ×2 speed and 2,080 hit points. It breathes all five elements for up to 693.

**Useful finds:** Potions of Invulnerability, Scrolls of \*Destruction\*, Staffs of Speed, rings of See Invisible, wands of Cold Balls (all level 40).

How the FAQ handles the two worst monsters:

- **Emperor Lich:** you need speed equal to its ×2, free action, about 10 Cure Critical or Serious Wounds potions, and a ranged spell. Liches take double damage from lightning. Never let it melee you, because it drains wands. Section 8 has the glyph trick.
- **AMHD:** "Usually, you don't" fight it. If you must, get to speed ×3 and pillar-dance (section 8).

### 5.10 Levels 41–49 (2,050–2,450 ft): gearing up for the Balrog

No new monsters, but the best items deepen:

| Item | First found |
|---|---|
| Staff of Mass Polymorph | 46 |
| Staff of Remove Curse | 47 |
| Wand of Acid Balls | 48 |
| Staff of Dispel Evil | 49 |
| Ring of Speed, Amulet of the Magi, Potion of Gain Experience, Scrolls of Mass Genocide, Rune of Protection, \*Enchant Weapon\*, \*Enchant Armour\*, Wands of Drain Life and Fire Balls, Staff of \*Destruction\* | 50 |

Many players farm levels 40–50 for permanent speed and the Amulet of the Magi before going below 2,450 ft.

### 5.11 Level 50 and deeper (2,500 ft+): the Balrog

Each new level from 50 down gets one winning monster, placed **out of your sight and already awake**. It is either the Balrog or Evil Iggy, 50/50. The Balrog is also **invisible** and **moves through walls**, so if you cannot see invisible you will only see its effects. If you would rather not fight the one you got, take the stairs (or read Teleport Level) and try another level.

**Evil Iggy** (`p`):

- ×2 speed, 2,400 hit points, AC 80;
- invisible;
- casts one turn in three: blink, serious wounds, hold person, blindness, fear, summon undead, slow and drain mana;
- touches drain STR and steal items;
- 18,000 base experience. Killing him does **not** win the game. Unlike the Balrog he can be genocided.

**The Balrog** (`B`):

| | |
|---|---|
| Speed | **×3** — it acts three times for each of your turns at normal speed |
| Hit points | **3,000** (always maximum) |
| Armour class | 125 |
| Spells (1 turn in 3) | **fire breath** (current HP ÷ 3, so 1,000 at full health), teleport-to, serious wounds, **hold person**, **blindness**, **summon undead**, **slow**, **drain mana** (heals it 6 HP per point drained) |
| Melee | fire hit 10d12, hit 8d12, and a touch that **eats charges**. It picks a random pack item; if that is a wand or staff, all its charges are drained and the Balrog **heals 100 hit points per charge** (the heal is its level, 100, per charge — the Emperor Lich's 40 per charge works the same way) |
| Immune to | sleep, confusion, slowing and polymorph (its level of 100 always beats the resistance check); Genocide and Mass Genocide; stunning by bashing. Word of Destruction or \*Destruction\* only **removes** it from the level, and the next Balrog you meet is at full health |
| Not immune to | **Teleport Other** (mage spell) and the **Wand of Teleport Away**: no resistance roll, so it always lands, though only about 20 squares away. It buys you a few turns to heal or escape |
| Resists | **fire** (fire attacks do ¼ damage) |
| Weak to | **Slay Evil / Holy Avenger** (×2 in melee), **Orb of Draining** (double damage to evil), frost, acid and lightning balls (full damage) |
| Experience | 55,000 base |

**What to bring.** The manual, the FAQ and `dragon.inf` all agree on most of this; the code adds the rest:

1. **See invisible.** Without it you cannot see or target the Balrog, and you fight unseen monsters at a penalty.
2. **Free action.** It casts Hold Person and Slow. Being paralysed next to a ×3-speed monster ends the game.
3. **Fire resistance, permanent *and* temporary.** A full-strength breath does 1,000 damage. One resistance cuts it to 333, both to 111. `dragon.inf` warns that a mage with under 333 hit points can die to a single breath before drinking Invulnerability.
4. **As much speed as possible.** At ×1 it gets three actions to your one. At ×3 (two permanent speed items plus haste) you act as often as it does. Speed is the difference between a fight and a slaughter.
5. **Healing and cures.** At least 10–15 Cure Critical Wounds or Healing potions, Potions of Invulnerability, cure for blindness (the Cure Light Wounds potion also cures blindness), and Restore Mana for casters.
6. **Damage that is not fire:**
   - Priests and Paladins: Orb of Draining (3d6 + level, doubled against evil — about 100 a cast at level 40), Dispel Evil and Holy Word.
   - Mages: Frost Ball (48).
   - Wands: Drain Life (75), Acid Balls (60), Cold Balls (48), Lightning Balls (32).
   - Melee: a Slay Evil or Holy Avenger weapon with as many blows as possible.
   - Do **not** use fire bolts, fire balls or a Flame Tongue against it.
7. **Escapes.** Phase Door, Teleport, and a way off the level. If it escapes or you flee, the next Balrog you meet is back at full health.

**Tactics:**

- **Retreat when it summons.** Summon undead at 2,500 ft brings wraiths and liches. Fight where you can retreat.
- **Do not put your trust in pillar-dancing.** The FAQ's pillar technique (hit, then step behind a pillar so it cannot see you to breathe or cast) works against the AMHD. The Balrog walks through walls, so a pillar does not reliably block it. Use it at most to make it come to you.
- **Use line of sight.** Monsters only cast and breathe when they can see you within 20 squares. Corridors and doors limit how often it gets to breathe. Glyphs of Warding stop most monsters, but the FAQ warns they are not foolproof.
- **Never stand in melee range without healing in hand.** Two melee blows plus fire is up to 10d12 + 8d12 a round, three rounds per turn at normal speed. Every round of melee also risks the charge-eating touch: one drained 10-charge wand gives it back 1,000 hit points. Device users should never let it reach melee range, and melee characters should carry as few charged wands and staffs as they can manage. Do not drop them on the floor either: the Balrog picks up objects.

### 5.12 After the kill

The message *"You have won the game. You cannot save this game, but you may retire when ready"* appears and your status line shows *\*Winner\**.

- **Retire immediately** by quitting (`Q` roguelike, `Ctrl-K` original). The code clears your winner status if you take lethal damage before you retire, so wandering on is pure risk.
- **The send-off.** On retirement the game shows its crown screen, *"Veni, Vidi, Vici! I came, I saw, I conquered! All Hail the Mighty King!"* (or Queen), and your tombstone reads **"Magnificent"**.
- **The bonus.** It adds 5,000,000 experience and 250,000 gold to your score.
- **No second run.** A retired winner cannot be resurrected.

---

## 6. Maps

**There are no fixed dungeon maps.** Every dungeon level is generated at random when you arrive and discarded when you leave. In-game, `M` shows the whole level at reduced size and `L` / `W` scrolls the full map. Magic Mapping, Sense Surroundings and Detect Doors/Stairs reveal the area around you.

The map file prepared for this guide (`maps/Moria/01-moria-descent-from-town-to-the-balrog.svg`) is **not used**. It is a decorative bar marked only *Town*, *Level 25* and *Level 50 / Balrog* and contains no map information. Section 5 and the depth table in 7.11 replace it.

### 6.1 The town

The town is the one fixed place in the game. For any one character the layout never changes, because it is generated from a seed stored with the character. Between characters, the six shops are shuffled into a grid of two rows of three buildings inside the town wall, and the down staircase is placed at random.

The schematic below is derived from the town-generation code (`generate.c`). Building sizes vary by a few squares and each door is on a random side:

```
+------------------------------------------------------------------+
|                                                                  |
|       [ shop ]          [ shop ]          [ shop ]               |
|                                                                  |
|                                                                  |
|       [ shop ]          [ shop ]          [ shop ]               |
|                                                                  |
+------------------------------------------------------------------+
  one screen: 66 columns x 22 rows; one '>' somewhere in the streets
```

Shop entrances are the digits `1` (General Store), `2` (Armoury), `3` (Weaponsmith), `4` (Temple), `5` (Alchemist) and `6` (Magic shop).

### 6.2 Map legend

From the manual §4. With the default `GRAPHICS 177 249` line in `MORIA.CNF`, the PC build draws walls as a shaded block and floor as a centred dot.

| Symbol | Feature | Symbol | Feature |
|---|---|---|---|
| `.` | floor (or a hidden trap) | `#` | wall |
| `%` | mineral vein (with option 9 on) | `'` | open door |
| `+` | closed door | `^` | known trap |
| `<` | up staircase | `>` | down staircase |
| `:` | rubble (dig or tunnel through) | `;` | loose floor stone |
| `1`–`6` | shop entrances | `@` | you |

| Symbol | Object | Symbol | Object |
|---|---|---|---|
| `!` | potion or flask | `?` | scroll or book |
| `"` | amulet | `=` | ring |
| `$` | money (may be embedded in rock) | `*` | gems (may be embedded) |
| `&` | chest | `~` | lights, tools and miscellaneous |
| `(` | soft armour | `[` | hard armour |
| `)` | shield | `]` | other armour |
| `\|` | sword or dagger | `\` | hafted weapon or digger |
| `/` | polearm | `}` | launcher |
| `{` | ammunition | `,` | food or mushroom |
| `-` | wand | `_` | staff |
| `s` | skeleton (some get up) | | |

Monster letters (manual §4):

| | | | | | |
|---|---|---|---|---|---|
| `a` giant ant | `A` ant lion | `b` bat | `B` **the Balrog** | `c` centipede | `C` gelatinous cube |
| `d` dragon | `D` ancient dragon | `e` floating eye | `E` elemental/spirit | `f` frog | `F` fly |
| `g` golem | `G` ghost | `h` harpy | `H` hobgoblin | `i` icky thing | `j` jackal |
| `J` jelly | `k` kobold | `K` killer beetle | `l` louse | `L` lich | `m` mold |
| `M` mummy | `n` naga | `o` orc or ogre | `O` ooze | `p` human | `P` giant |
| `q` quasit | `Q` quylthulg | `r` rodent | `R` reptile | `s` skeleton | `S` scorpion |
| `t` tick | `T` troll | `U` umber hulk | `V` vampire | `w` worm | `W` wight/wraith |
| `X` xorn | `y` yeek | `Y` yeti | `z` zombie | `$` creeping coins | `,` mushroom patch |

---

## 7. Reference

All tables in this section were generated from the UMoria 5.5.2 source data (`player.c`, `tables.c`, `treasure.c`, `monsters.c`). "Depth" for items and "Lvl" for monsters is the dungeon level at which they normally start to appear. Feet = level × 50.

### 7.1 Races and classes

See sections 2.2 and 2.3.

### 7.2 Class titles at selected levels

| Level | Warrior | Mage | Priest | Rogue | Ranger | Paladin |
|---|---|---|---|---|---|---|
| 1 | Rookie | Novice | Believer | Vagabond | Runner (1st) | Gallant |
| 10 | Warrior(3rd) | Phantasmist | Priest (3rd) | Rogue (1st) | Scout (4th) | Keeper (9th) |
| 20 | Champion-3 | Thaumaturge | Curate (4th) | Expert Rogue | Tracker (4th) | Defender-2 |
| 30 | Lord (2nd) | Mage (5th) | Canon (5th) | Thief (6th) | Guide (5th) | Warder (4th) |
| 40 | Lord Noble | Wizard Lord | Noble Priest | Guildsmaster | Ranger Lord | High Lord |

### 7.3 Experience needed for each level

The total experience needed to reach the level. 100% is a Human Warrior or Rogue, 120% a Dwarf or Half-Troll Warrior, 140% a Half-Elf Mage or Dwarf Priest, and 165% a Gnome Ranger, the slowest combination. Your own factor is the race percentage plus the class percentage from section 2.

| Level | Base (100%) | 120% | 140% | 165% |
|---|---|---|---|---|
| 2 | 10 | 12 | 14 | 16 |
| 3 | 25 | 30 | 35 | 41 |
| 4 | 45 | 54 | 63 | 74 |
| 5 | 70 | 84 | 98 | 115 |
| 6 | 100 | 120 | 140 | 165 |
| 7 | 140 | 168 | 196 | 231 |
| 8 | 200 | 240 | 280 | 330 |
| 9 | 280 | 336 | 392 | 462 |
| 10 | 380 | 456 | 532 | 627 |
| 11 | 500 | 600 | 700 | 825 |
| 12 | 650 | 780 | 910 | 1,072 |
| 13 | 850 | 1,020 | 1,190 | 1,402 |
| 14 | 1,100 | 1,320 | 1,540 | 1,815 |
| 15 | 1,400 | 1,680 | 1,960 | 2,310 |
| 16 | 1,800 | 2,160 | 2,520 | 2,970 |
| 17 | 2,300 | 2,760 | 3,220 | 3,795 |
| 18 | 2,900 | 3,480 | 4,060 | 4,785 |
| 19 | 3,600 | 4,320 | 5,040 | 5,940 |
| 20 | 4,400 | 5,280 | 6,160 | 7,260 |
| 21 | 5,400 | 6,480 | 7,560 | 8,910 |
| 22 | 6,800 | 8,160 | 9,520 | 11,220 |
| 23 | 8,400 | 10,080 | 11,760 | 13,860 |
| 24 | 10,200 | 12,240 | 14,280 | 16,830 |
| 25 | 12,500 | 15,000 | 17,500 | 20,625 |
| 26 | 17,500 | 21,000 | 24,500 | 28,875 |
| 27 | 25,000 | 30,000 | 35,000 | 41,250 |
| 28 | 35,000 | 42,000 | 49,000 | 57,750 |
| 29 | 50,000 | 60,000 | 70,000 | 82,500 |
| 30 | 75,000 | 90,000 | 105,000 | 123,750 |
| 31 | 100,000 | 120,000 | 140,000 | 165,000 |
| 32 | 150,000 | 180,000 | 210,000 | 247,500 |
| 33 | 200,000 | 240,000 | 280,000 | 330,000 |
| 34 | 300,000 | 360,000 | 420,000 | 495,000 |
| 35 | 400,000 | 480,000 | 560,000 | 660,000 |
| 36 | 500,000 | 600,000 | 700,000 | 825,000 |
| 37 | 750,000 | 900,000 | 1,050,000 | 1,237,500 |
| 38 | 1,500,000 | 1,800,000 | 2,100,000 | 2,475,000 |
| 39 | 2,500,000 | 3,000,000 | 3,500,000 | 4,125,000 |
| 40 | 5,000,000 | 6,000,000 | 7,000,000 | 8,250,000 |

### 7.4 Spells and prayers

Damage figures come from the spell code. Ball damage is for a direct hit.

#### Mage spells (Mage, Ranger and Rogue)

Level / mana for each class; `—` = that class can never learn it. Letters restart at `a` in every book and never change. Base book prices are before the shopkeeper's mark-up.

**[Beginners-Magick]** (base price 25 gp)

| Key | Spell | Mage | Ranger | Rogue | Effect |
|---|---|---|---|---|---|
| a | Magic Missile | 1 / 1 | 3 / 1 | — | Bolt, 2d6 |
| b | Detect Monsters | 1 / 1 | 3 / 2 | 5 / 1 | Shows monsters on screen |
| c | Phase Door | 1 / 2 | 3 / 2 | 7 / 2 | Teleport up to 10 squares |
| d | Light Area | 1 / 2 | 5 / 3 | 9 / 3 | Lights the room/area |
| e | Cure Light Wounds | 3 / 3 | 5 / 3 | 11 / 4 | Heals 4d4 |
| f | Find Hidden Traps/Doors | 3 / 3 | 5 / 4 | 13 / 5 | Finds secret doors (and stairs) and traps on screen |
| g | Stinking Cloud | 3 / 3 | 7 / 5 | — | Poison ball, 12 damage |

**[Magick I]** (base price 100 gp)

| Key | Spell | Mage | Ranger | Rogue | Effect |
|---|---|---|---|---|---|
| a | Confusion | 3 / 4 | 7 / 6 | 15 / 6 | Confuses one monster |
| b | Lightning Bolt | 5 / 4 | 9 / 7 | — | Bolt, 4d8 |
| c | Trap/Door Destruction | 5 / 5 | 9 / 8 | 17 / 7 | Destroys adjacent doors and traps |
| d | Sleep I | 5 / 5 | 11 / 8 | 19 / 8 | Puts one monster to sleep |
| e | Cure Poison | 5 / 5 | 11 / 9 | 21 / 9 | Cures poison |
| f | Teleport Self | 7 / 6 | 13 / 10 | — | Teleport up to 5 x your level squares |
| g | Remove Curse | 7 / 6 | 13 / 11 | 23 / 10 | Uncurses worn/wielded items |
| h | Frost Bolt | 7 / 6 | 15 / 12 | — | Bolt, 6d8 |
| i | Turn Stone to Mud | 9 / 7 | 15 / 13 | — | Dissolves one wall square; 100 damage to rock creatures |

**[Magick II]** (base price 400 gp)

| Key | Spell | Mage | Ranger | Rogue | Effect |
|---|---|---|---|---|---|
| a | Create Food | 9 / 7 | 17 / 17 | 25 / 12 | Drops a ration of food |
| b | Recharge Item I | 9 / 7 | 17 / 17 | 27 / 15 | Recharges a wand/staff (weak, risky) |
| c | Sleep II | 9 / 7 | 21 / 17 | — | Sleeps all adjacent monsters |
| d | Polymorph Other | 11 / 7 | 21 / 19 | — | Turns a monster into a random other monster |
| e | Identify | 11 / 7 | 23 / 25 | 29 / 18 | Identifies one item |
| f | Sleep III | 13 / 7 | 23 / 20 | — | Sleeps all monsters in sight |
| g | Fire Bolt | 15 / 9 | 25 / 20 | — | Bolt, 9d8 |
| h | Slow Monster | 17 / 9 | 25 / 21 | — | Slows one monster |

**[The Mages' Guide to Power]** (base price 800 gp)

| Key | Spell | Mage | Ranger | Rogue | Effect |
|---|---|---|---|---|---|
| a | Frost Ball | 19 / 12 | 27 / 21 | — | Ball, 48 |
| b | Recharge Item II | 21 / 12 | 29 / 23 | — | Recharges a wand/staff (stronger) |
| c | Teleport Other | 23 / 12 | 31 / 25 | — | Teleports a monster away |
| d | Haste Self | 25 / 12 | 33 / 25 | — | Haste for 1d20 + level turns |
| e | Fire Ball | 29 / 18 | 35 / 25 | — | Ball, 72 |
| f | Word of Destruction | 33 / 21 | 37 / 30 | — | Destroys everything within 15 squares (the Balrog is removed, not killed) |
| g | Genocide | 37 / 25 | — | — | Removes every monster of one symbol from the level (not the Balrog) |

#### Priest prayers (Priest and Paladin)

Level / mana for each class. Priests and Paladins are *given* prayers at random when they press `G`; they need the book only to cast.

**[Beginners Handbook]** (base price 25 gp)

| Key | Prayer | Priest | Paladin | Effect |
|---|---|---|---|---|
| a | Detect Evil | 1 / 1 | 1 / 1 | Shows evil monsters on screen |
| b | Cure Light Wounds | 1 / 2 | 2 / 2 | Heals 3d3 |
| c | Bless | 1 / 2 | 3 / 3 | +AC and to-hit for 13-24 turns |
| d | Remove Fear | 1 / 2 | 5 / 3 | Cures fear |
| e | Call Light | 3 / 2 | 5 / 4 | Lights the area |
| f | Find Traps | 3 / 3 | 7 / 5 | Finds traps on screen |
| g | Detect Doors/Stairs | 3 / 3 | 7 / 5 | Finds doors and stairs on screen |
| h | Slow Poison | 3 / 3 | 9 / 7 | Slows poison damage |

**[Words of Wisdom]** (base price 100 gp)

| Key | Prayer | Priest | Paladin | Effect |
|---|---|---|---|---|
| a | Blind Creature | 5 / 4 | 9 / 7 | Confuses one monster (despite the name) |
| b | Portal | 5 / 4 | 9 / 8 | Teleport up to 3 x your level squares |
| c | Cure Medium Wounds | 5 / 4 | 11 / 9 | Heals 4d4 |
| d | Chant | 5 / 5 | 11 / 10 | Bless for 25-48 turns |
| e | Sanctuary | 7 / 5 | 11 / 10 | Sleeps adjacent monsters |
| f | Create Food | 7 / 5 | 13 / 10 | Drops a ration of food |
| g | Remove Curse | 7 / 6 | 13 / 11 | Uncurses worn/wielded items |
| h | Resist Heat and Cold | 7 / 7 | 15 / 13 | Temporary fire and cold resistance, 11-20 turns |

**[Chants and Blessings]** (base price 400 gp)

| Key | Prayer | Priest | Paladin | Effect |
|---|---|---|---|---|
| a | Neutralize Poison | 9 / 6 | 15 / 15 | Cures poison |
| b | Orb of Draining | 9 / 7 | 17 / 15 | Ball, 3d6 + your level; double damage to evil |
| c | Cure Serious Wounds | 9 / 7 | 17 / 15 | Heals 8d4 |
| d | Sense Invisible | 11 / 8 | 19 / 15 | Shows invisible monsters for 25-48 turns |
| e | Protection from Evil | 11 / 8 | 19 / 15 | Evil monsters up to your level cannot touch you |
| f | Earthquake | 11 / 9 | 21 / 17 | Randomly turns nearby floor to wall and wall to floor |
| g | Sense Surroundings | 13 / 10 | 23 / 17 | Maps the local area |
| h | Cure Critical Wounds | 13 / 11 | 25 / 20 | Heals 16d4 |
| i | Turn Undead | 15 / 12 | 27 / 21 | Undead up to your level (and some above) flee |

**[Exorcisms and Dispellings]** (base price 800 gp)

| Key | Prayer | Priest | Paladin | Effect |
|---|---|---|---|---|
| a | Prayer | 15 / 14 | 29 / 22 | Bless for 49-96 turns |
| b | Dispel Undead | 17 / 14 | 31 / 24 | 1 to 3 x your level damage to every undead in sight |
| c | Heal | 21 / 16 | 33 / 28 | Heals 200 |
| d | Dispel Evil | 25 / 20 | 35 / 32 | 1 to 3 x your level damage to every evil monster in sight |
| e | Glyph of Warding | 33 / 24 | 37 / 36 | Rune that monsters will not cross (they can break it) |
| f | Holy Word | 39 / 32 | 39 / 38 | Heals 1000, cures poison and fear, restores all stats, 1 to 4 x level damage to evil in sight, 3 turns of invulnerability |

### 7.5 What the shops stock

Each shop picks its stock from a fixed list (`store_choice` in the source), so these are the only things you can ever buy. Prices shown are base values; the owner's mark-up, your Charisma and your race change them.

| Shop | Can stock |
|---|---|
| 1 General Store | Rations of Food (3), Hard Biscuits (1), Beef Jerky (2), Pints of Fine Ale (1) and Wine (2), Flasks of Oil (3), Wooden Torches (2), Brass Lanterns (35), Iron Spikes (1), Cloaks (3), Shovels (15), Picks (50) |
| 2 Armoury | Soft and Hard Leather Caps, Metal Caps, Soft Leather, Soft Studded and Hard Studded Leather, Hard Leather Armour, Hard Leather Ring Mail, Leather Scale Mail, Metal Scale Mail, Chain Mail, Double Chain Mail, Bar Chain Mail (720), Leather Gloves, Gauntlets, Small and Medium Leather Shields, Small Metal Shields, Soft Leather Shoes and Boots |
| 3 Weaponsmith | Misericorde and Stiletto daggers, Small Sword, Longsword, Broadsword, Bastard Sword, Mace, War Hammer, Morningstar, Spear, Pike, Halberd, Broad Axe, Sling, Short Bow, Long Bow, Light Crossbow, Arrows, Bolts, Iron Shots |
| 4 Temple | All four prayer books (25 / 100 / 400 / 800), Potions of Cure Light (15), Serious (40) and Critical (100) Wounds, Heroism, Boldness, Neutralize Poison, Restore Wisdom, **Restore Life Levels (400)**, Scrolls of Blessing, Remove Curse (100), **Word-of-Recall (150)**, Mace, War Hammer, Morningstar |
| 5 Alchemist | Scrolls of Enchant Weapon To-Hit / To-Dam, Enchant Armour (125 each), Identify (50), Light, Phase Door (15), Magic Mapping (40), Treasure and Object Detection, Detect Invisible, Recharging (200), Word-of-Recall (150); Potions of Restore Strength, Intelligence, Dexterity, Constitution and Charisma (300 each), Slow Poison |
| 6 Magic shop | All four mage books (25 / 100 / 400 / 800); Rings of Resist Fire, Resist Cold, Feather Falling, Protection; Amulets of Charisma, Slow Digestion, Resist Acid; Wands of Light, Magic Missile, Stinking Cloud, Wonder, Disarming, Lightning Bolts (600), **Lightning Balls (1,200)**; Staffs of Light, Door/Stair Location, Trap Location, Detect Invisible |

Shop owners (three possible per shop) and the most they will pay for one item:

| Shop | Possible owners (purse) |
|---|---|
| General Store | Erick the Honest (250), Andy the Friendly (200), Lyar-el the Comely (300) |
| Armoury | Mauglin the Grumpy (32,000), Darg-Low the Grim (10,000), Mauglim the Horrible (3,000) |
| Weaponsmith | Arndal Beast-Slayer (10,000), Oglign Dragon-Slayer (32,000), Ithyl-Mak the Beastly (3,000) |
| Temple | Hardblow the Humble (3,500), Gunnar the Paladin (5,000), Delilah the Pure (25,000) |
| Alchemist | Ga-nat the Greedy (12,000), Mauser the Chemist (10,000), Wizzle the Chaotic (10,000) |
| Magic shop | Valeria Starshine (32,000), Gopher the Great! (20,000), Inglorian the Mage (32,000) |

### 7.6 Weapons and launchers

Depth = the dungeon level the item is normally first generated on (deeper finds are common; 1 in 12 items is rolled as if from a deeper level). `store` = sold in town only. Cost is the base value before the shopkeeper's mark-up.

**Swords and daggers**

| Weapon | Damage | Weight (lb) | Depth | Base cost |
|---|---|---|---|---|
| Broken Dagger (-2,-2) | 1d1 | 1.5 | 0 | 0 |
| Broken Sword (-2,-2) | 1d1 | 7.5 | 0 | 0 |
| Dagger (Misericorde) | 1d4 | 1.5 | 0 | 10 |
| Dagger (Stiletto) | 1d4 | 1.2 | 0 | 10 |
| Dagger (Bodkin) | 1d4 | 2 | 1 | 10 |
| Dagger (Main Gauche) | 1d5 | 3 | 2 | 25 |
| Foil | 1d5 | 3 | 2 | 35 |
| Rapier | 1d6 | 4 | 4 | 42 |
| Thrusting Sword (Bilbo) | 1d6 | 8 | 4 | 60 |
| Sabre | 1d7 | 5 | 5 | 50 |
| Small Sword | 1d6 | 7.5 | 5 | 48 |
| Thrusting Sword (Baselard) | 1d7 | 10 | 5 | 80 |
| Backsword | 1d9 | 9.5 | 7 | 150 |
| Cutlass | 1d7 | 11 | 7 | 85 |
| Broadsword | 2d5 | 15 | 9 | 255 |
| Longsword | 1d10 | 13 | 12 | 200 |
| Bastard Sword | 3d4 | 14 | 14 | 350 |
| Katana | 3d4 | 12 | 18 | 400 |
| Two-Handed Sword (Claymore) | 3d6 | 20 | 30 | 775 |
| Two-Handed Sword (Espadon) | 3d6 | 18 | 35 | 655 |
| Executioner's Sword | 4d5 | 26 | 40 | 850 |
| Two-Handed Sword (Flamberge) | 4d5 | 24 | 45 | 1000 |
| Two-Handed Sword (No-Dachi) | 4d4 | 20 | 45 | 675 |
| Two-Handed Sword (Zweihander) | 4d6 | 28 | 50 | 1500 |

**Hafted weapons (blunt)**

| Weapon | Damage | Weight (lb) | Depth | Base cost |
|---|---|---|---|---|
| Wooden Club | 1d3 | 10 | 0 | 10 |
| Cat-o'-Nine-Tails | 1d4 | 4 | 3 | 14 |
| War Hammer | 3d3 | 12 | 5 | 225 |
| Mace | 2d4 | 12 | 6 | 130 |
| Morningstar | 2d6 | 15 | 10 | 396 |
| Flail | 2d6 | 15 | 12 | 353 |
| Lead-Filled Mace | 3d4 | 18 | 15 | 502 |
| Ball and Chain | 2d4 | 15 | 20 | 200 |
| Two-Handed Great Flail | 3d6 | 28 | 45 | 590 |

**Polearms and axes**

| Weapon | Damage | Weight (lb) | Depth | Base cost |
|---|---|---|---|---|
| Javelin | 1d4 | 3 | 4 | 18 |
| Spear | 1d6 | 5 | 5 | 36 |
| Awl-Pike | 1d8 | 16 | 8 | 200 |
| Lance | 2d8 | 30 | 10 | 230 |
| Lucerne Hammer | 2d5 | 12 | 11 | 376 |
| Battle Axe (European) | 3d4 | 17 | 13 | 334 |
| Beaked Axe | 2d6 | 18 | 15 | 408 |
| Pike | 2d5 | 16 | 15 | 358 |
| Broad Axe | 2d6 | 16 | 17 | 304 |
| Fauchard | 1d10 | 17 | 17 | 326 |
| Glaive | 2d6 | 19 | 20 | 363 |
| Halberd | 3d4 | 19 | 22 | 430 |
| Battle Axe (Balestarius) | 2d8 | 18 | 30 | 500 |

**Digging tools (also usable as weapons)**

| Weapon | Damage | Weight (lb) | Depth | Base cost |
|---|---|---|---|---|
| Pick (digging +1) | 1d3 | 15 | store | 50 |
| Shovel | 1d2 | 6 | store | 15 |
| Gnomish Shovel (digging +1) | 1d2 | 5 | 20 | 100 |
| Orcish Pick (digging +2) | 1d3 | 18 | 20 | 500 |
| Dwarven Shovel (digging +2) | 1d3 | 12 | 40 | 250 |
| Dwarven Pick (digging +3) | 1d4 | 20 | 50 | 1200 |

**Launchers and ammunition**

| Item | Multiplier / damage | Weight (lb) | Depth | Base cost |
|---|---|---|---|---|
| Sling | x2 (pebbles, iron shots) | 0.5 | 1 | 5 |
| Short Bow | x2 (arrows) | 3 | 3 | 50 |
| Long Bow | x3 (arrows) | 4 | 10 | 120 |
| Light Crossbow | x3 (bolts) | 11 | 15 | 140 |
| Heavy Crossbow | x4 (bolts) | 20 | 30 | 300 |
| Composite Bow | x4 (arrows) | 4 | 40 | 240 |
| Rounded Pebble | 1d2 | 0.4 | 0 | 1 |
| Iron Shot | 1d3 | 0.5 | 3 | 2 |
| Arrow | 1d4 | 0.2 | 2 | 1 |
| Bolt | 1d5 | 0.3 | 2 | 2 |

### 7.7 Armour

Body armour with a to-hit penalty shows it as `(-n)` in its name. Rusty Chain Mail and Filthy Rags are junk.

**Body armour**

| Item | AC | To-hit | Weight (lb) | Depth | Base cost |
|---|---|---|---|---|---|
| some Filthy Rags | 1 |  | 2 | 0 | 0 |
| Robe | 2 |  | 2 | 1 | 4 |
| Soft Leather Armor | 4 |  | 8 | 2 | 18 |
| Soft Studded Leather | 5 |  | 9 | 3 | 35 |
| Hard Leather Armor | 6 | -1 | 10 | 5 | 55 |
| Woven Cord Armor | 6 | -1 | 15 | 7 | 45 |
| Hard Studded Leather | 7 | -1 | 11 | 7 | 100 |
| Soft Leather Ring Mail | 6 | -1 | 13 | 10 | 160 |
| Hard Leather Ring Mail | 8 | -2 | 15 | 12 | 230 |
| Leather Scale Mail | 11 | -1 | 14 | 14 | 330 |
| Metal Scale Mail | 13 | -2 | 25 | 24 | 430 |
| Chain Mail | 14 | -2 | 22 | 26 | 530 |
| Rusty Chain Mail | 14 | -5 AC -8 | 22 | 26 | 0 |
| Double Chain Mail | 15 | -2 | 26 | 28 | 630 |
| Augmented Chain Mail | 16 | -2 | 27 | 30 | 675 |
| Bar Chain Mail | 18 | -2 | 28 | 34 | 720 |
| Metal Brigandine Armor | 19 | -3 | 29 | 36 | 775 |
| Laminated Armor | 20 | -3 | 30 | 38 | 825 |
| Partial Plate Armor | 22 | -3 | 32 | 42 | 900 |
| Metal Lamellar Armor | 23 | -3 | 34 | 44 | 950 |
| Full Plate Armor | 25 | -3 | 38 | 48 | 1050 |
| Ribbed Plate Armor | 28 | -3 | 38 | 50 | 1200 |

**Shields**

| Item | AC | To-hit | Weight (lb) | Depth | Base cost |
|---|---|---|---|---|---|
| Small Leather Shield | 2 |  | 5 | 3 | 30 |
| Medium Leather Shield | 3 |  | 7.5 | 8 | 60 |
| Small Metal Shield | 3 |  | 6.5 | 10 | 50 |
| Large Leather Shield | 4 |  | 10 | 15 | 120 |
| Medium Metal Shield | 4 |  | 9 | 20 | 125 |
| Large Metal Shield | 5 |  | 12 | 30 | 200 |

**Helms and crowns (crowns carry the special powers in section 7.9)**

| Item | AC | To-hit | Weight (lb) | Depth | Base cost |
|---|---|---|---|---|---|
| Soft Leather Cap | 1 |  | 1 | 2 | 4 |
| Hard Leather Cap | 2 |  | 1.5 | 4 | 12 |
| Metal Cap | 3 |  | 2 | 7 | 30 |
| Iron Helm | 5 |  | 7.5 | 20 | 75 |
| Steel Helm | 6 |  | 6 | 40 | 200 |
| Silver Crown | 0 |  | 2 | 44 | 500 |
| Golden Crown | 0 |  | 3 | 47 | 1000 |
| Jewel-Encrusted Crown | 0 |  | 4 | 50 | 2000 |

**Boots, gloves and cloaks**

| Item | AC | To-hit | Weight (lb) | Depth | Base cost |
|---|---|---|---|---|---|
| Pair of Soft Leather Shoes | 1 |  | 0.5 | 1 | 4 |
| Set of Leather Gloves | 1 |  | 0.5 | 1 | 3 |
| Cloak | 1 |  | 1 | 1 | 3 |
| Pair of Soft Leather Boots | 2 |  | 2 | 4 | 7 |
| Pair of Hard Leather Boots | 3 |  | 4 | 6 | 12 |
| Set of Gauntlets | 2 |  | 2.5 | 12 | 35 |

### 7.8 Magic items, potions, scrolls and food

#### Rings and amulets

Stat rings and amulets have a random bonus; a cursed one has a negative bonus and cannot be removed until uncursed.

**Rings**

| Item | Depth | Base cost | Notes |
|---|---|---|---|
| Ring of Adornment | 7 | 20 | Worthless |
| Ring of Aggravate Monster | 7 | 0 | Cursed: wakes monsters |
| Ring of Feather Falling | 7 | 200 | Less damage from trap doors and pits |
| Ring of Protection | 7 | 100 | AC bonus |
| Ring of Searching | 7 | 250 | +searching |
| Ring of Slow Digestion | 7 | 200 | Food lasts longer |
| Ring of Stupidity | 7 | 0 | Cursed |
| Ring of Teleportation | 7 | 0 | Cursed: random teleports |
| Ring of Weakness | 7 | 0 | Cursed |
| Ring of Resist Cold | 14 | 250 |  |
| Ring of Resist Fire | 14 | 250 |  |
| Ring of Increase Damage | 20 | 100 | +to-dam |
| Ring of Increase To-Hit | 20 | 100 | +to-hit |
| Ring of Constitution | 30 | 400 |  |
| Ring of Dexterity | 30 | 400 |  |
| Ring of Intelligence | 30 | 400 |  |
| Ring of Strength | 30 | 400 |  |
| Ring of See Invisible | 40 | 500 | See invisible monsters (Balrog, ghosts, Evil Iggy) |
| Ring of Sustain Charisma | 44 | 500 |  |
| Ring of Sustain Constitution | 44 | 750 |  |
| Ring of Sustain Dexterity | 44 | 750 |  |
| Ring of Sustain Intelligence | 44 | 600 |  |
| Ring of Sustain Strength | 44 | 750 |  |
| Ring of Sustain Wisdom | 44 | 600 |  |
| Ring of Lordly Protection (ACID) | 50 | 1200 | Resist acid + AC |
| Ring of Lordly Protection (COLD) | 50 | 1200 | Resist cold + AC |
| Ring of Lordly Protection (FIRE) | 50 | 1200 | Resist fire + AC |
| Ring of Slaying | 50 | 1000 | To-hit and to-dam bonus |
| Ring of Speed | 50 | 3000 | Permanent +1 speed; stacks with other speed items |
| Ring of WOE | 50 | 0 | Cursed |

**Amulets**

| Item | Depth | Base cost | Notes |
|---|---|---|---|
| Amulet of Searching | 14 | 250 |  |
| Amulet of Slow Digestion | 14 | 200 |  |
| Amulet of Teleportation | 14 | 0 | Cursed: random teleports |
| Amulet of Adornment | 16 | 20 | Worthless |
| Amulet of Charisma | 20 | 250 |  |
| Amulet of Wisdom | 20 | 300 |  |
| Amulet of Resist Acid | 24 | 250 |  |
| Amulet of DOOM | 50 | 0 | Cursed: lowers all stats |
| Amulet of the Magi | 50 | 5000 | Free action, see invisible, +searching, +3 AC |

#### Potions

| Item | Depth | Base cost | Notes |
|---|---|---|---|
| Potion of Apple Juice | 0 | 1 |  |
| Potion of Blindness | 0 | 0 | Blinds you |
| Potion of Confusion | 0 | 0 | Confuses you |
| Potion of Cure Light Wounds | 0 | 15 |  |
| Potion of Salt Water | 0 | 0 | Empties your stomach |
| Potion of Sleep | 0 | 0 | Puts you to sleep |
| Potion of Slime Mold Juice | 0 | 2 |  |
| Potion of Water | 0 | 0 |  |
| Potion of Boldness | 1 | 10 | Cures fear |
| Potion of Haste Self | 1 | 75 | Temporary +1 speed |
| Potion of Heroism | 1 | 35 | To-hit bonus, +10 HP, cures fear |
| Potion of Resist Cold | 1 | 30 | Temporary cold resistance |
| Potion of Resist Heat | 1 | 30 | Temporary fire resistance |
| Potion of Slow Poison | 1 | 25 |  |
| Potion of Slowness | 1 | 0 | Slows you |
| Potion of Cure Serious Wounds | 3 | 40 |  |
| Potion of Detect Invisible | 3 | 50 | Temporary see invisible |
| Potion of Infra-Vision | 3 | 20 | Temporary infravision |
| Potion of Poison | 3 | 0 | Poisons you |
| Potion of Super Heroism | 3 | 100 | Larger to-hit bonus, +HP, cures fear |
| Potion of Weakness | 3 | 0 | Lowers STR |
| Potion of Cure Critical Wounds | 5 | 100 |  |
| Potion of Neutralize Poison | 5 | 75 |  |
| Potion of Lose Experience | 10 | 0 | Drains experience |
| Potion of Healing | 12 | 200 | Big heal |
| Potion of Charisma | 25 | 300 | Raises CHR |
| Potion of Constitution | 25 | 300 | Raises CON |
| Potion of Dexterity | 25 | 300 | Raises DEX |
| Potion of Intelligence | 25 | 300 | Raises INT |
| Potion of Lose Intelligence | 25 | 0 | Lowers INT |
| Potion of Lose Wisdom | 25 | 0 | Lowers WIS |
| Potion of Restore Mana | 25 | 350 | Refills mana |
| Potion of Strength | 25 | 300 | Raises STR (permanent) |
| Potion of Ugliness | 25 | 0 | Lowers CHR |
| Potion of Wisdom | 25 | 300 | Raises WIS |
| Potion of Invulnerability | 40 | 1000 | A few turns of immunity to damage |
| Potion of Restore Charisma | 40 | 300 |  |
| Potion of Restore Constitution | 40 | 300 |  |
| Potion of Restore Dexterity | 40 | 300 |  |
| Potion of Restore Intelligence | 40 | 300 |  |
| Potion of Restore Life Levels | 40 | 400 | Restores drained experience |
| Potion of Restore Strength | 40 | 300 |  |
| Potion of Restore Wisdom | 40 | 300 |  |
| Potion of Gain Experience | 50 | 2500 | Large experience gain |

#### Scrolls

| Item | Depth | Base cost | Notes |
|---|---|---|---|
| Scroll of Light | 0 | 15 |  |
| Scroll of Object Detection | 0 | 15 |  |
| Scroll of Treasure Detection | 0 | 15 |  |
| Scroll of Blessing | 1 | 15 | Bless |
| Scroll of Darkness | 1 | 0 | Bad: darkens and blinds |
| Scroll of Detect Invisible | 1 | 15 |  |
| Scroll of Identify | 1 | 50 | Title readable without using it up |
| Scroll of Phase Door | 1 | 15 | Short teleport |
| Scroll of Summon Monster | 1 | 0 | Bad: summons monsters |
| Scroll of Aggravate Monster | 5 | 0 | Bad: wakes and hastes monsters |
| Scroll of Create Food | 5 | 10 |  |
| Scroll of Door/Stair Location | 5 | 35 | Shows doors and stairs nearby |
| Scroll of Magic Mapping | 5 | 40 | Maps the local area |
| Scroll of Monster Confusion | 5 | 30 | Your next melee hit confuses |
| Scroll of Sleep Monster | 5 | 35 |  |
| Scroll of Trap Detection | 5 | 35 |  |
| Scroll of Word-of-Recall | 5 | 150 | Dungeon to town, or town to your deepest level, after 26-55 turns |
| Scroll of Remove Curse | 7 | 100 |  |
| Scroll of Teleport | 10 | 40 | Long-range teleport on this level |
| Scroll of Door Creation | 12 | 100 | Doors around you |
| Scroll of Enchant Armor | 12 | 125 |  |
| Scroll of Enchant Weapon To-Dam | 12 | 125 |  |
| Scroll of Enchant Weapon To-Hit | 12 | 125 |  |
| Scroll of Holy Chant | 12 | 40 | Longer bless |
| Scroll of Trap Creation | 12 | 0 | Bad |
| Scroll of Trap/Door Destruction | 12 | 50 |  |
| Scroll of Summon Undead | 15 | 0 | Bad |
| Scroll of Teleport Level | 20 | 50 | Up or down one level at random (never above level 1) |
| Scroll of Holy Prayer | 24 | 80 | Longest bless |
| Scroll of Protection from Evil | 30 | 100 | As the prayer |
| Scroll of Genocide | 35 | 750 | Removes one monster symbol from the level (not the Balrog) |
| Scroll of *Destruction* | 40 | 750 | Destroys the area around you |
| Scroll of Dispel Undead | 40 | 200 |  |
| Scroll of Recharging | 40 | 200 | Recharge a wand/staff (may destroy it) |
| Scroll of *Enchant Armor* | 50 | 500 | Large armour enchant |
| Scroll of *Enchant Weapon* | 50 | 500 | Large weapon enchant |
| Scroll of Curse Armor | 50 | 0 | Bad |
| Scroll of Curse Weapon | 50 | 0 | Bad |
| Scroll of Mass Genocide | 50 | 1000 | Removes all monsters in sight (not the Balrog) |
| Scroll of Rune of Protection | 50 | 500 | Glyph monsters will not cross |

#### Wands (aim with `a` / `z`)

| Item | Depth | Base cost | Notes |
|---|---|---|---|
| Wand of Confuse Monster | 2 | 400 |  |
| Wand of Haste Monster | 2 | 0 | Bad |
| Wand of Heal Monster | 2 | 0 | Bad |
| Wand of Light | 2 | 200 |  |
| Wand of Magic Missile | 2 | 200 | Bolt 2d6 |
| Wand of Slow Monster | 2 | 500 |  |
| Wand of Wonder | 2 | 250 | Random wand effect |
| Wand of Stinking Cloud | 5 | 400 | Poison ball 12 |
| Wand of Sleep Monster | 7 | 500 |  |
| Wand of Stone-to-Mud | 12 | 300 | Dissolves walls |
| Wand of Trap/Door Destruction | 12 | 500 |  |
| Wand of Clone Monster | 15 | 0 | Bad: copies a monster |
| Wand of Lightning Bolts | 15 | 600 | Bolt 4d8 |
| Wand of Disarming | 20 | 500 | Destroys traps and doors in a line |
| Wand of Frost Bolts | 20 | 800 | Bolt 6d8 |
| Wand of Polymorph | 20 | 400 |  |
| Wand of Teleport Away | 20 | 350 | Teleports a monster away |
| Wand of Wall Building | 25 | 400 | Builds walls; kills immobile monsters outright |
| Wand of Fire Bolts | 30 | 1000 | Bolt 9d8 |
| Wand of Lightning Balls | 35 | 1200 | Ball 32 |
| Wand of Cold Balls | 40 | 1500 | Ball 48 |
| Wand of Acid Balls | 48 | 1650 | Ball 60 |
| Wand of Drain Life | 50 | 1200 | 75 to non-undead |
| Wand of Fire Balls | 50 | 1800 | Ball 72 |

#### Staffs (use with `u` / `Z`)

| Item | Depth | Base cost | Notes |
|---|---|---|---|
| Staff of Cure Light Wounds | 5 | 200 |  |
| Staff of Darkness | 5 | 0 | Bad |
| Staff of Detect Invisible | 5 | 200 |  |
| Staff of Light | 5 | 250 |  |
| Staff of Object Location | 5 | 200 |  |
| Staff of Treasure Location | 5 | 200 |  |
| Staff of Door/Stair Location | 10 | 350 |  |
| Staff of Haste Monsters | 10 | 0 | Bad |
| Staff of Sleep Monsters | 10 | 700 |  |
| Staff of Slow Monsters | 10 | 800 |  |
| Staff of Summoning | 10 | 0 | Bad |
| Staff of Trap Location | 10 | 350 |  |
| Staff of Detect Evil | 20 | 350 |  |
| Staff of Starlight | 20 | 400 | Light beams in all directions |
| Staff of Teleportation | 20 | 800 | Teleports you |
| Staff of Curing | 25 | 1000 | Cures blindness, poison, confusion, stun, cuts |
| Staff of Earthquakes | 40 | 350 | Collapses nearby walls |
| Staff of Slowness | 40 | 0 | Bad |
| Staff of Speed | 40 | 1000 | Temporary +1 speed |
| Staff of Mass Polymorph | 46 | 750 | Polymorphs monsters in sight |
| Staff of Remove Curse | 47 | 500 |  |
| Staff of Dispel Evil | 49 | 1200 | Damage to evil in sight |
| Staff of *Destruction* | 50 | 2500 | Destroys the area |

#### Food and mushrooms

Unknown mushrooms appear under random colour names. Food values: you start getting hungry below 2,000 and weak below 1,000; anything above 15,000 is wasted.


| Item | Depth | Base cost | Notes |
|---|---|---|---|
| Hard Biscuit | store | 1 | 500 food |
| Pint of Fine Ale | store | 1 | 500 food |
| Pint of Fine Wine | store | 2 | 400 food |
| Ration of Food | 0 | 3 | 5,000 food |
| Strip of Beef Jerky | store | 2 | 1,750 food |
| Slime Mold | 1 | 2 | 3,000 food |
| Mushroom of Cure Confusion | 6 | 50 | Cures confusion |
| Mushroom of First-Aid | 6 | 5 | Small heal |
| Piece of Elvish Waybread | 6 | 25 | 7,500 food, cures poison, small heal |
| Mushroom of Confusion | 7 | 0 | Bad |
| Mushroom of Minor Cures | 7 | 20 | Heal |
| Mushroom of Poison | 7 | 0 | Bad |
| Mushroom of Weakness | 7 | 0 | Bad: lowers STR |
| Mushroom of Cure Poison | 8 | 60 | Cures poison |
| Mushroom of Blindness | 9 | 0 | Bad |
| Mushroom of Paranoia | 9 | 0 | Bad: fear |
| Mushroom of Cure Blindness | 10 | 50 | Cures blindness |
| Mushroom of Light Cures | 10 | 30 | Heal |
| Mushroom of Cure Paranoia | 12 | 25 | Cures fear |
| Mushroom of Hallucination | 13 | 0 | Bad |
| Mushroom of Unhealth | 15 | 50 | Bad: 10d10 damage and drains CON |
| Mushroom of Major Cures | 16 | 75 | Bigger heal |
| Mushroom of Restore Constitution | 20 | 350 | Restores CON |
| Mushroom of Restoration | 30 | 1000 | Restores all stats |

### 7.9 Ego items and special names

Rare magical versions of ordinary equipment. "Depth" does not apply: the chance of an ego item rises with dungeon level.

**Weapons** (FAQ Q8; manual §8.2):

| Code | Name | Powers |
|---|---|---|
| HA | Holy Avenger | +1–4 STR, +1–4 AC, slay evil (×2) and undead (×3), see invisible, sustains one stat (+1 STR sustains STR, +2 INT, +3 WIS, +4 CON) |
| DF | Defender | +6–10 AC, stealth, regeneration, free action, see invisible, feather fall, resists fire, cold, lightning and acid |
| SD | Slay Dragon | ×4 against dragons |
| SU | Slay Undead | ×3 against undead, see invisible |
| SE | Slay Evil | ×2 against evil |
| SA | Slay Animal | ×2 against animals |
| FT | Flame Tongue | ×1.5 against monsters hurt by fire |
| FB | Frost Brand | ×1.5 against monsters hurt by frost |

**Armour:**

| Item | Powers |
|---|---|
| (R) body armour or shield | resists fire, cold, acid and lightning, extra AC |
| (RF) / (RC) / (RA) / (RL) | resist fire / cold / acid / lightning; acid-resistant armour is not corroded |
| Crown of the Magi | +1–3 INT, resists fire, cold, acid and lightning |
| Crown of Might | +1–3 STR, DEX and CON, free action |
| Crown of Lordliness | +1–3 WIS and CHR |
| Crown of Seeing | see invisible, +10–25 searching |
| Crown of Regeneration | regeneration (faster healing, faster hunger) |
| Crown of Beauty | +1–3 CHR only |
| Helm of Intelligence / Wisdom / Infra-Vision | stat or infravision bonus |
| Gloves of Free Action / of Slaying | free action / to-hit and to-dam bonus |
| Boots of Speed / Stealth / Slow Descent | +1 speed / stealth / feather fall |
| Cloak of Protection / of Stealth | large AC bonus / stealth |
| Amulet of the Magi | free action, see invisible, +searching, +3 AC |

**Cursed names to avoid:**

| Item type | Cursed names |
|---|---|
| Gloves | of Clumsiness, of Weakness |
| Boots | of Slowness, of Noise, of Great Mass (five times the weight) |
| Helms | of Stupidity, of Dullness, of Blindness, of Timidness, of Weakness, of Teleportation, of Ugliness |
| Cloaks | of Irritation, of Vulnerability, of Enveloping |

Cursing or damaging an ego item makes it lose its special power (`FEATURES.NEW`).

### 7.10 Monsters in town

Townspeople give no experience. Speed ×1 = normal.

| Monster | Speed | HP | AC | Notes |
|---|---|---|---|---|
| Battle-Scarred Veteran | x1 | 7d8 | 30 | hurt by frost/fire |
| Blubbering Idiot | x1 | 1d2 | 1 | hurt by frost/fire |
| Filthy Street Urchin | x1 | 1d4 | 1 | evil; touch: steal gold; hurt by frost/fire |
| Mangy-Looking Leper | x1 | 1d1 | 1 | hurt by frost/fire |
| Mean-Looking Mercenary | x1 | 5d8 | 20 | evil; hurt by frost/fire |
| Pitiful-Looking Beggar | x1 | 1d4 | 1 | hurt by frost/fire |
| Singing, Happy Drunk | x1 | 2d3 | 1 | hurt by frost/fire |
| Squint-Eyed Rogue | x1 | 2d8 | 8 | evil; touch: steal item; hurt by frost/fire |

### 7.11 Bestiary — every dungeon monster by depth

How to read the columns:

- **Speed:** ×1 = acts once per normal player turn, ×2 twice, ×3 three times; 1/2 and 1/3 = slower than you.
- **HP:** dice rolled per monster; "(fixed)" = always the maximum.
- **XP:** base value. You get XP × monster level ÷ your level.
- **Notes:** "breathes X" also means it shrugs off X; "resists X" means your X attacks do ¼ damage; "hurt by X" means X attacks do double damage. A "touch" is a melee effect. "Casts …(1 in n)" is how often it casts instead of acting normally.
- **Special weaknesses:** "hurt by light" (the game's "susceptible to bright light") means light beams from a Wand of Light or Staff of Starlight do 2d8 to it, *and* lightning bolts and balls do double damage — the game uses one flag for both. That is why liches and wights take double from lightning. "Hurt by stone-to-mud" means Turn Stone to Mud does 100 damage to it.

| Lvl | Feet | Sym | Monster | Speed | HP | AC | XP | Notes |
|---|---|---|---|---|---|---|---|---|
| 1 | 50 | `i` | Clear Icky-Thing | x1 | 2d5 | 6 | 1 | invisible; hurt by fire |
| 1 | 50 | `e` | Floating Eye | x1 | 3d6 | 6 | 1 | casts drain mana (1 in 13); never moves; touch: PARALYZE; hurt by light |
| 1 | 50 | `c` | Giant White Centipede | x1 | 3d5 | 10 | 2 | animal |
| 1 | 50 | `r` | Giant White Mouse | x1 | 1d3 | 4 | 1 | animal; breeds; hurt by frost/fire/poison |
| 1 | 50 | `c` | Giant Yellow Centipede | x1 | 2d6 | 12 | 2 | animal |
| 1 | 50 | `,` | Grey Mushroom patch | x1 | 1d2 | 1 | 1 | never moves; touch: confuse; hurt by fire/acid; no sleep |
| 1 | 50 | `k` | Kobold | x1 | 3d7 | 16 | 5 | hurt by frost/fire |
| 1 | 50 | `R` | Large Brown Snake | 1/2 | 4d6 | 35 | 3 | animal; hurt by frost/fire/acid |
| 1 | 50 | `R` | Large White Snake | x1 | 3d6 | 30 | 2 | animal; hurt by frost/fire/acid |
| 1 | 50 | `i` | White Icky-Thing | x1 | 3d5 | 7 | 2 | hurt by fire |
| 1 | 50 | `w` | White Worm mass | 1/2 | 4d4 | 1 | 2 | animal; breeds; touch: poison; hurt by frost/fire/acid/light |
| 2 | 100 | `i` | Blubbering Icky-Thing | x1 | 5d8 | 4 | 8 | kills weaker monsters; touch: poison, eat food; hurt by fire |
| 2 | 100 | `y` | Blue Yeek | x1 | 2d6 | 14 | 4 | hurt by frost/fire |
| 2 | 100 | `a` | Giant Black Ant | x1 | 3d6 | 20 | 8 | animal |
| 2 | 100 | `f` | Giant Green Frog | x1 | 2d8 | 8 | 6 | animal; hurt by fire/acid |
| 2 | 100 | `w` | Green Worm mass | 1/2 | 6d4 | 3 | 3 | animal; breeds; touch: corrode; hurt by frost/fire/light |
| 2 | 100 | `R` | Large Black Snake | 1/2 | 4d8 | 38 | 9 | animal; hurt by frost/fire/acid |
| 2 | 100 | `c` | Metallic Green Centipede | x2 | 4d4 | 4 | 3 | animal |
| 2 | 100 | `p` | Novice Mage | x1 | 6d4 | 6 | 7 | casts blink, cause wounds, confuse (1 in 12); hurt by frost/fire |
| 2 | 100 | `p` | Novice Priest | x1 | 7d4 | 10 | 7 | casts cause wounds, scare (1 in 12); hurt by frost/fire |
| 2 | 100 | `p` | Novice Rogue | x1 | 8d4 | 12 | 6 | evil; touch: steal gold; hurt by frost/fire |
| 2 | 100 | `p` | Novice Warrior | x1 | 9d4 | 16 | 6 | hurt by frost/fire |
| 2 | 100 | `,` | Shrieker Mushroom patch | x1 | 1d1 | 1 | 1 | never moves; touch: aggravate; hurt by fire/acid; no sleep |
| 2 | 100 | `h` | White Harpy | x1 | 2d5 | 17 | 5 | evil; hurt by frost/fire |
| 2 | 100 | `J` | White Jelly | x2 | 8d8 | 1 | 10 | never moves; touch: poison; hurt by fire/acid/light; no sleep |
| 2 | 100 | `,` | Yellow Mushroom patch | x1 | 1d1 | 1 | 2 | never moves; touch: fear; hurt by fire/acid; no sleep |
| 3 | 150 | `n` | Black Naga | x1 | 6d8 | 40 | 20 | evil; hurt by fire/poison/acid |
| 3 | 150 | `h` | Drooling Harpy | x1 | 2d8 | 22 | 7 | evil; hurt by frost/fire |
| 3 | 150 | `a` | Giant White Ant | x1 | 3d6 | 16 | 7 | animal |
| 3 | 150 | `l` | Giant White Louse | x2 | 1d1 | 5 | 1 | animal; breeds; hurt by frost/fire/poison/acid/light |
| 3 | 150 | `b` | Huge Brown Bat | x3 | 2d6 | 12 | 4 | animal; hurt by fire/poison/light |
| 3 | 150 | `R` | Large Green Snake | 1/2 | 6d8 | 40 | 10 | animal; hurt by frost/fire/acid |
| 3 | 150 | `c` | Metallic Blue Centipede | x2 | 4d5 | 6 | 7 | animal |
| 3 | 150 | `c` | Metallic Red Centipede | x2 | 4d8 | 9 | 12 | animal |
| 3 | 150 | `G` | Poltergeist | x3 | 2d5 | 15 | 6 | evil, undead; casts blink (1 in 15); invisible; passes walls; touch: fear; hurt by light; no sleep |
| 3 | 150 | `e` | Radiation Eye | x1 | 3d6 | 6 | 6 | casts drain mana (1 in 11); never moves; touch: -STR; hurt by light |
| 3 | 150 | `p` | Scruffy-Looking Hobbit | x1 | 3d5 | 8 | 4 | evil; touch: steal gold; hurt by frost/fire |
| 3 | 150 | `,` | Spotted Mushroom patch | x1 | 1d1 | 1 | 3 | never moves; touch: poison; hurt by fire/acid; no sleep |
| 3 | 150 | `J` | Yellow Jelly | x2 | 10d8 | 1 | 12 | casts drain mana (1 in 15); never moves; touch: poison; hurt by fire/acid/light; no sleep |
| 3 | 150 | `m` | Yellow Mold | x1 | 8d8 | 10 | 9 | never moves; hurt by fire/acid; no sleep |
| 3 | 150 | `w` | Yellow Worm mass | 1/2 | 4d8 | 4 | 4 | animal; breeds; touch: -DEX; hurt by frost/fire/acid/light |
| 4 | 200 | `,` | Black Mushroom patch | x1 | 8d8 | 1 | 8 | never moves; hurt by fire/acid; no sleep |
| 4 | 200 | `J` | Blue Jelly | x1 | 12d8 | 1 | 14 | resists frost; never moves; touch: cold hit; hurt by fire/acid/light; no sleep |
| 4 | 200 | `w` | Blue Worm mass | 1/2 | 5d8 | 12 | 5 | animal; resists frost; breeds; touch: cold hit; hurt by fire/acid/light |
| 4 | 200 | `$` | Creeping Copper Coins | 1/2 | 7d8 | 24 | 9 | touch: poison; no sleep |
| 4 | 200 | `c` | Giant Black Centipede | x1 | 5d8 | 20 | 11 | animal |
| 4 | 200 | `c` | Giant Blue Centipede | x1 | 4d8 | 20 | 10 | animal |
| 4 | 200 | `r` | Giant White Rat | x1 | 2d2 | 7 | 1 | animal; breeds; touch: poison; hurt by frost/fire/poison |
| 4 | 200 | `j` | Jackal | x1 | 3d8 | 16 | 8 | animal; hurt by frost/fire |
| 4 | 200 | `R` | Large Grey Snake | 1/2 | 6d8 | 41 | 14 | animal; hurt by frost/fire/acid |
| 4 | 200 | `r` | Silver Mouse | x1 | 1d1 | 5 | 1 | animal; breeds; touch: eat light; hurt by frost/fire/poison |
| 5 | 250 | `y` | Black Yeek | x1 | 2d8 | 16 | 8 | hurt by frost/fire |
| 5 | 250 | `R` | Copperhead Snake | x1 | 4d6 | 20 | 15 | animal; touch: poison; hurt by frost/fire/acid |
| 5 | 250 | `e` | Disenchanter Eye | 1/2 | 7d8 | 10 | 20 | casts drain mana (1 in 9); never moves; touch: disenchant; hurt by light |
| 5 | 250 | `f` | Giant Black Frog | x1 | 4d8 | 18 | 12 | animal; hurt by fire/acid |
| 5 | 250 | `F` | Giant House Fly | x3 | 3d8 | 16 | 10 | animal; hurt by fire/poison |
| 5 | 250 | `G` | Green Glutton Ghost | x3 | 3d6 | 20 | 15 | evil, undead; casts blink, teleport (1 in 15); invisible; passes walls; touch: eat food; hurt by light; no sleep |
| 5 | 250 | `J` | Green Jelly | x2 | 22d8 | 1 | 18 | resists acid; never moves; touch: corrode; hurt by fire/light; no sleep |
| 5 | 250 | `n` | Green Naga | x1 | 9d8 | 40 | 30 | evil; resists acid; touch: acid hit; hurt by fire/poison |
| 5 | 250 | `i` | Grey Icky-Thing | x1 | 4d8 | 12 | 10 | hurt by fire |
| 5 | 250 | `w` | Red Worm mass | 1/2 | 5d8 | 12 | 6 | animal; resists fire; breeds; touch: fire hit; hurt by frost/acid/light |
| 5 | 250 | `J` | Rot Jelly | x1 | 20d8 | 30 | 15 | never moves; touch: eat food; hurt by fire/acid; no sleep |
| 5 | 250 | `J` | Silver Jelly | x1 | 20d8 | 25 | 15 | never moves; touch: eat light; hurt by fire/acid; no sleep |
| 5 | 250 | `s` | Skeleton Kobold | x1 | 5d8 | 26 | 12 | evil, undead; no sleep |
| 5 | 250 | `,` | White Mushroom patch | x1 | 1d1 | 1 | 5 | never moves; touch: PARALYZE; hurt by fire/acid; no sleep |
| 6 | 300 | `i` | Blue Icky-Thing | x1 | 4d8 | 14 | 12 | resists frost; touch: cold hit; hurt by fire |
| 6 | 300 | `m` | Brown Mold | x1 | 15d8 | 12 | 20 | never moves; touch: confuse; hurt by fire/acid; no sleep |
| 6 | 300 | `$` | Creeping Silver Coins | 1/2 | 12d8 | 30 | 18 | touch: poison; no sleep |
| 6 | 300 | `b` | Giant Brown Bat | x3 | 3d8 | 15 | 10 | animal; hurt by fire/poison/light |
| 6 | 300 | `h` | Grey Harpy | x2 | 3d8 | 20 | 14 | evil; hurt by frost/fire |
| 6 | 300 | `o` | Orc | x1 | 9d8 | 32 | 16 | evil; hurt by frost/fire |
| 6 | 300 | `,` | Purple Mushroom patch | x2 | 1d1 | 1 | 12 | never moves; touch: -CON; hurt by fire/acid; no sleep |
| 6 | 300 | `R` | Rattlesnake | x1 | 6d7 | 24 | 20 | animal; touch: poison; hurt by frost/fire/acid |
| 7 | 350 | `e` | Bloodshot Eye | x1 | 4d8 | 6 | 15 | casts drain mana (1 in 7); never moves; touch: blind; hurt by light |
| 7 | 350 | `F` | Giant Green Fly | x2 | 3d8 | 14 | 15 | animal; hurt by fire/poison |
| 7 | 350 | `f` | Giant Red Frog | x1 | 5d8 | 16 | 16 | animal; touch: -STR; hurt by fire/acid |
| 7 | 350 | `p` | Greedy Little Gnome | x1 | 3d8 | 14 | 13 | evil; touch: steal item; hurt by frost/fire |
| 7 | 350 | `i` | Green Icky-Thing | x1 | 5d8 | 12 | 18 | touch: corrode; hurt by fire |
| 7 | 350 | `G` | Lost Soul | x1 | 2d8 | 10 | 18 | evil, undead; casts teleport, drain mana (1 in 15); invisible; passes walls; touch: -WIS; hurt by light; no sleep |
| 7 | 350 | `J` | Red Jelly | x1 | 26d8 | 1 | 26 | never moves; touch: -STR; hurt by fire/acid/light; no sleep |
| 7 | 350 | `n` | Red Naga | x1 | 11d8 | 40 | 40 | evil; touch: -STR; hurt by fire/poison/acid |
| 7 | 350 | `z` | Zombie Kobold | x1 | 6d8 | 14 | 14 | evil, undead; hurt by fire; no sleep |
| 8 | 400 | `p` | Bandit | x1 | 8d8 | 24 | 26 | evil; touch: steal gold; hurt by frost/fire |
| 8 | 400 | `y` | Brown Yeek | x1 | 3d8 | 18 | 11 | hurt by frost/fire |
| 8 | 400 | `m` | Green Mold | x1 | 21d8 | 14 | 28 | never moves; touch: fear; hurt by fire/acid; no sleep |
| 8 | 400 | `i` | Red Icky-Thing | x2 | 4d8 | 18 | 22 | resists acid; touch: acid hit; hurt by fire |
| 8 | 400 | `p` | Seedy Looking Human | x1 | 8d8 | 26 | 22 | evil; hurt by frost/fire |
| 8 | 400 | `s` | Skeleton Orc | x1 | 10d8 | 36 | 26 | evil, undead; no sleep |
| 9 | 450 | `h` | Black Harpy | x2 | 3d8 | 22 | 19 | evil; hurt by frost/fire |
| 9 | 450 | `i` | Bloodshot Icky-Thing | x1 | 7d8 | 18 | 24 | casts drain mana (1 in 11); touch: corrode; hurt by fire |
| 9 | 450 | `y` | Clear Yeek | x1 | 3d6 | 24 | 14 | invisible; hurt by frost/fire |
| 9 | 450 | `b` | Giant Black Bat | x3 | 2d8 | 18 | 16 | animal; hurt by fire/poison/light |
| 9 | 450 | `r` | Giant Grey Rat | x1 | 2d3 | 12 | 2 | animal; breeds; touch: poison; hurt by frost/fire/poison |
| 9 | 450 | `a` | Giant Red Ant | x1 | 4d8 | 34 | 22 | animal; touch: -STR |
| 9 | 450 | `R` | King Cobra | x1 | 8d8 | 30 | 28 | animal; touch: blind, poison; hurt by frost/fire/acid |
| 9 | 450 | `o` | Orc Shaman | x1 | 7d8 | 15 | 30 | evil; casts cause wounds, slow (1 in 5); hurt by frost/fire |
| 9 | 450 | `Y` | Yeti | x1 | 11d8 | 24 | 30 | evil; resists frost; hurt by fire |
| 10 | 500 | `p` | Brigand | x1 | 9d8 | 32 | 35 | evil; touch: steal item; hurt by frost/fire |
| 10 | 500 | `,` | Clear Mushroom patch | x2 | 1d1 | 1 | 1 | invisible; breeds; never moves; hurt by fire/acid; no sleep |
| 10 | 500 | `$` | Creeping Gold Coins | 1/2 | 18d8 | 36 | 32 | touch: poison; no sleep |
| 10 | 500 | `m` | Disenchanter Mold | x1 | 16d8 | 20 | 40 | casts drain mana (1 in 11); never moves; touch: disenchant; hurt by fire/acid; no sleep |
| 10 | 500 | `F` | Giant Fruit Fly | x2 | 2d2 | 14 | 4 | animal; breeds; hurt by fire/poison |
| 10 | 500 | `c` | Giant Red Centipede | x2 | 3d8 | 26 | 24 | animal; touch: poison |
| 10 | 500 | `t` | Giant White Tick | 1/2 | 15d8 | 40 | 27 | animal; touch: poison; hurt by fire |
| 10 | 500 | `m` | Hairy Mold | x1 | 15d8 | 15 | 32 | never moves; touch: poison; hurt by fire/acid; no sleep |
| 11 | 550 | `H` | Hobgoblin | x1 | 12d8 | 38 | 38 | evil; hurt by frost/fire |
| 11 | 550 | `p` | Nasty Little Gnome | x1 | 4d8 | 10 | 32 | evil; casts blink, teleport, cause wounds, summon monster (1 in 5); hurt by frost/fire |
| 11 | 550 | `o` | Orc Warrior | x1 | 11d8 | 36 | 34 | evil; hurt by frost/fire |
| 11 | 550 | `z` | Orc Zombie | x1 | 11d8 | 24 | 30 | evil, undead; hurt by fire; no sleep |
| 11 | 550 | `r` | Vorpal Bunny | x2 | 2d3 | 10 | 2 | animal; breeds; hurt by frost/fire/poison |
| 12 | 600 | `E` | Air Spirit | x3 | 5d8 | 20 | 40 | invisible; no sleep |
| 12 | 600 | `R` | Black Mamba | x2 | 10d8 | 32 | 40 | animal; touch: poison; hurt by frost/fire/acid |
| 12 | 600 | `a` | Giant Clear Ant | x1 | 3d7 | 18 | 24 | animal; invisible |
| 12 | 600 | `J` | Grape Jelly | x1 | 52d8 | 1 | 60 | casts drain mana (1 in 11); never moves; touch: -EXP; hurt by fire/acid/light; no sleep |
| 12 | 600 | `z` | Human Zombie | x1 | 11d8 | 24 | 34 | evil, undead; hurt by fire; no sleep |
| 12 | 600 | `y` | Master Yeek | x1 | 5d8 | 24 | 28 | casts blink, slow (1 in 8); hurt by frost/fire |
| 12 | 600 | `G` | Moaning Spirit | x1 | 4d8 | 20 | 44 | evil, undead; casts teleport, drain mana (1 in 15); invisible; passes walls; touch: fear, -DEX; hurt by light; no sleep |
| 12 | 600 | `p` | Priest | x1 | 7d8 | 22 | 36 | casts cause wounds, hold person (1 in 5); hurt by frost/fire |
| 12 | 600 | `s` | Skeleton Human | x1 | 12d8 | 30 | 38 | evil, undead; no sleep |
| 12 | 600 | `p` | Swordsman | x1 | 11d8 | 34 | 40 | hurt by frost/fire |
| 13 | 650 | `o` | Black Orc | x1 | 12d8 | 36 | 40 | evil; hurt by frost/fire |
| 13 | 650 | `F` | Giant Gnat | x3 | 1d2 | 4 | 1 | animal; breeds; hurt by fire/poison |
| 13 | 650 | `b` | Giant Long-Eared Bat | x3 | 5d8 | 20 | 20 | animal; hurt by fire/poison/light |
| 13 | 650 | `f` | Giant Red Speckled Frog | x1 | 6d8 | 20 | 32 | animal; hurt by fire/acid |
| 13 | 650 | `K` | Killer Brown Beetle | x1 | 13d8 | 40 | 38 | animal |
| 13 | 650 | `p` | Magic User | x1 | 7d8 | 10 | 35 | casts blink, blind, summon monster (1 in 3); hurt by frost/fire |
| 13 | 650 | `o` | Ogre | x1 | 13d8 | 32 | 42 | evil; hurt by frost/fire |
| 14 | 700 | `g` | Flesh Golem | x1 | 12d8 | 10 | 48 | hurt by frost/fire; no sleep |
| 14 | 700 | `l` | Giant Black Louse | x2 | 1d1 | 7 | 1 | animal; breeds; hurt by frost/fire/poison/acid/light |
| 14 | 700 | `F` | Giant Flea | x2 | 2d2 | 25 | 1 | animal; breeds; hurt by fire/poison |
| 14 | 700 | `F` | Giant White Dragon Fly | x1 | 5d8 | 20 | 54 | animal; breathes frost; touch: cold hit; hurt by fire/poison |
| 14 | 700 | `P` | Hill Giant | x1 | 16d8 | 36 | 52 | evil; hurt by frost/fire |
| 14 | 700 | `K` | Killer Green Beetle | x1 | 16d8 | 45 | 46 | animal |
| 14 | 700 | `s` | Skeleton Hobgoblin | x1 | 13d8 | 34 | 46 | evil, undead; no sleep |
| 14 | 700 | `b` | White Dragon Bat | x3 | 2d6 | 20 | 40 | animal; breathes frost; touch: cold hit; hurt by fire/poison/light |
| 15 | 750 | `g` | Clay Golem | x1 | 14d8 | 20 | 50 | hurt by stone-to-mud; no sleep |
| 15 | 750 | `P` | Frost Giant | x1 | 17d8 | 38 | 54 | evil; resists frost; touch: cold hit; hurt by fire |
| 15 | 750 | `c` | Giant Clear Centipede | x1 | 5d8 | 30 | 30 | animal; invisible |
| 15 | 750 | `a` | Giant Ebony Ant | x1 | 3d4 | 24 | 3 | animal; breeds |
| 15 | 750 | `b` | Giant Grey Bat | x3 | 4d8 | 22 | 22 | animal; hurt by fire/poison/light |
| 15 | 750 | `b` | Giant Tan Bat | x2 | 3d8 | 18 | 18 | animal; touch: fear; hurt by fire/poison/light |
| 15 | 750 | `t` | Giant Yellow Tick | 1/2 | 20d8 | 48 | 48 | animal; touch: poison; hurt by fire |
| 15 | 750 | `n` | Guardian Naga | x1 | 24d8 | 50 | 60 | evil; hurt by fire/poison/acid |
| 15 | 750 | `b` | Huge White Bat | x2 | 3d8 | 12 | 3 | animal; breeds; hurt by fire/poison/light |
| 15 | 750 | `m` | Violet Mold | x1 | 17d8 | 15 | 50 | casts drain mana (1 in 9); never moves; touch: PARALYZE; hurt by fire/acid; no sleep |
| 16 | 800 | `P` | Fire Giant | x1 | 20d8 | 40 | 62 | evil; resists fire; touch: fire hit; hurt by frost |
| 16 | 800 | `C` | Gelatinous Cube | 1/2 | 45d8 | 18 | 36 | resists acid; kills weaker monsters; touch: acid hit; hurt by fire; no sleep |
| 16 | 800 | `r` | Giant Black Rat | x1 | 3d4 | 16 | 3 | animal; breeds; touch: poison; hurt by frost/fire/poison |
| 16 | 800 | `F` | Giant Green Dragon Fly | x1 | 5d8 | 20 | 58 | animal; breathes gas; touch: poison; hurt by frost/fire |
| 16 | 800 | `b` | Green Dragon Bat | x3 | 2d7 | 22 | 44 | animal; breathes gas; touch: poison; hurt by frost/light |
| 16 | 800 | `q` | Quasit | x1 | 5d8 | 30 | 48 | evil; casts blink, teleport, tele-to, cause wounds, scare (1 in 10); invisible; touch: -DEX; no sleep |
| 16 | 800 | `U` | Umber Hulk | x1 | 20d8 | 20 | 75 | evil; touch: confuse; hurt by fire/light |
| 17 | 850 | `E` | Earth Spirit | x1 | 13d8 | 40 | 64 | passes walls; hurt by stone-to-mud; no sleep |
| 17 | 850 | `S` | Giant Brown Scorpion | x1 | 11d8 | 44 | 62 | animal; touch: -STR |
| 17 | 850 | `T` | Troll | x1 | 17d8 | 40 | 64 | evil; hurt by fire |
| 17 | 850 | `E` | Water Spirit | x2 | 8d8 | 28 | 58 | hurt by fire; no sleep |
| 18 | 900 | `E` | Fire Spirit | x2 | 10d8 | 30 | 66 | resists fire; touch: fire hit; hurt by frost; no sleep |
| 18 | 900 | `P` | Stone Giant | x1 | 22d8 | 40 | 80 | evil; hurt by stone-to-mud |
| 18 | 900 | `o` | Uruk-Hai Orc | x1 | 14d8 | 42 | 68 | evil; hurt by frost/fire |
| 19 | 950 | `O` | Disenchanter Ooze | x1 | 6d8 | 15 | 50 | kills weaker monsters; touch: disenchant; hurt by frost/fire/acid; no sleep |
| 19 | 950 | `r` | Giant Spotted Rat | x1 | 4d3 | 20 | 3 | animal; breeds; touch: poison; hurt by frost/fire/poison |
| 19 | 950 | `O` | Grey Ooze | x1 | 6d8 | 10 | 40 | resists frost; kills weaker monsters; touch: cold hit; hurt by fire/acid; no sleep |
| 19 | 950 | `K` | Killer Black Beetle | x1 | 18d8 | 46 | 75 | animal |
| 19 | 950 | `M` | Mummified Kobold | x1 | 13d8 | 24 | 46 | evil, undead; hurt by fire; no sleep |
| 19 | 950 | `m` | Red Mold | x1 | 17d8 | 16 | 64 | resists fire; never moves; touch: fire hit; hurt by frost/acid; no sleep |
| 19 | 950 | `g` | Stone Golem | 1/2 | 28d8 | 75 | 100 | hurt by stone-to-mud; no sleep |
| 20 | 1000 | `P` | Cloud Giant | x1 | 24d8 | 44 | 125 | evil; resists lightning; touch: elec hit; hurt by frost/fire |
| 20 | 1000 | `F` | Giant Black Dragon Fly | x1 | 4d8 | 22 | 58 | animal; breathes acid; touch: blind; hurt by frost/fire/poison |
| 20 | 1000 | `b` | Giant Red Bat | x2 | 5d8 | 24 | 40 | animal; hurt by fire/poison/light |
| 20 | 1000 | `Q` | Quylthulg | x1 | 32 (fixed) | 1 | 200 | casts blink, summon monster (1 in 7); invisible; no sleep |
| 21 | 1050 | `b` | Black Dragon Bat | x3 | 2d8 | 24 | 50 | animal; breathes acid; touch: acid hit; hurt by frost/poison/light |
| 21 | 1050 | `b` | Blue Dragon Bat | x3 | 3d6 | 26 | 54 | animal; breathes lightning; touch: elec hit; hurt by frost/poison |
| 21 | 1050 | `K` | Killer Boring Beetle | x1 | 18d8 | 48 | 70 | animal |
| 21 | 1050 | `M` | Mummified Orc | x1 | 14d8 | 28 | 56 | evil, undead; hurt by fire; no sleep |
| 22 | 1100 | `m` | Black Mold | x1 | 15d8 | 18 | 68 | never moves; hurt by fire/acid; no sleep |
| 22 | 1100 | `S` | Giant Yellow Scorpion | x1 | 12d8 | 38 | 60 | animal; touch: poison |
| 22 | 1100 | `O` | Green Ooze | 1/2 | 4d8 | 5 | 6 | resists acid; breeds; kills weaker monsters; touch: acid hit; hurt by frost/fire; no sleep |
| 22 | 1100 | `g` | Iron Golem | 1/3 | 80d8 | 99 | 160 | hurt by acid; no sleep |
| 22 | 1100 | `K` | Killer Stag Beetle | x1 | 20d8 | 50 | 80 | animal |
| 23 | 1150 | `O` | Black Ooze | 1/3 | 6d8 | 6 | 7 | casts drain mana (1 in 11); breeds; kills weaker monsters; touch: corrode; hurt by frost/fire; no sleep |
| 23 | 1150 | `m` | Crimson Mold | x1 | 16d8 | 18 | 65 | never moves; touch: fear; hurt by fire/acid; no sleep |
| 23 | 1150 | `a` | Giant Silver Ant | x1 | 6d8 | 38 | 45 | animal; resists acid; touch: acid hit |
| 23 | 1150 | `K` | Killer Blue Beetle | x1 | 20d8 | 50 | 85 | animal |
| 23 | 1150 | `b` | Red Dragon Bat | x3 | 3d8 | 28 | 60 | animal; breathes fire; touch: fire hit; hurt by frost/poison/light |
| 23 | 1150 | `p` | Warrior | x1 | 15d8 | 40 | 60 | hurt by frost/fire |
| 24 | 1200 | `G` | Banshee | x2 | 6d8 | 24 | 60 | evil, undead; casts teleport, drain mana (1 in 15); invisible; passes walls; touch: fear, -EXP; hurt by light; no sleep |
| 24 | 1200 | `p` | Berzerker | x1 | 15d8 | 20 | 65 | hurt by frost/fire |
| 24 | 1200 | `W` | Forest Wight | x1 | 12d8 | 30 | 140 | evil, undead; casts scare (1 in 15); touch: -EXP; hurt by fire/light; no sleep |
| 24 | 1200 | `M` | Mummified Human | x1 | 17d8 | 34 | 70 | evil, undead; hurt by fire; no sleep |
| 25 | 1250 | `F` | Giant Blue Dragon Fly | x1 | 6d8 | 24 | 75 | animal; breathes lightning; hurt by frost/fire/poison |
| 25 | 1250 | `t` | Giant Brown Tick | 1/2 | 18d8 | 50 | 70 | animal; touch: poison, blind; hurt by fire |
| 25 | 1250 | `T` | Giant Troll | x1 | 19d8 | 40 | 85 | evil; hurt by fire |
| 25 | 1250 | `K` | Killer Red Beetle | x1 | 20d8 | 50 | 85 | animal; touch: -STR |
| 25 | 1250 | `m` | Wooden Mold | x1 | 25d8 | 50 | 100 | never moves; touch: poison; hurt by fire/acid; no sleep |
| 26 | 1300 | `O` | Clear Ooze | x1 | 4d8 | 14 | 12 | invisible; kills weaker monsters; touch: confuse; hurt by frost/fire/acid; no sleep |
| 26 | 1300 | `b` | Disenchanter Bat | x3 | 4d8 | 24 | 75 | animal; touch: disenchant; hurt by fire/poison/light |
| 26 | 1300 | `S` | Giant Black Scorpion | x1 | 13d8 | 50 | 85 | animal; touch: poison |
| 26 | 1300 | `t` | Giant Fire Tick | x1 | 16d8 | 54 | 90 | animal; resists fire; touch: fire hit; hurt by frost |
| 26 | 1300 | `A` | Giant Grey Ant Lion | x1 | 19d8 | 40 | 90 | animal; kills weaker monsters; hurt by frost/fire |
| 26 | 1300 | `W` | White Wraith | x1 | 15d8 | 40 | 165 | evil, undead; casts scare (1 in 12); touch: -EXP; hurt by fire/light; no sleep |
| 27 | 1350 | `F` | Giant Red Dragon Fly | x1 | 7d8 | 24 | 75 | animal; breathes fire; touch: fear; hurt by frost/poison |
| 27 | 1350 | `K` | Killer Fire Beetle | x1 | 13d8 | 45 | 95 | animal; resists fire; touch: fire hit; hurt by frost |
| 27 | 1350 | `m` | Shimmering Mold | x1 | 32d8 | 24 | 180 | resists lightning; never moves; touch: elec hit; hurt by fire/acid; no sleep |
| 27 | 1350 | `V` | Vampire | x1 | 20d8 | 45 | 175 | evil, undead; casts hold person, scare (1 in 9); touch: -EXP; hurt by fire/light; no sleep |
| 28 | 1400 | `p` | Black Knight | x1 | 25d8 | 60 | 140 | evil; casts serious wounds (1 in 15); hurt by frost/fire |
| 28 | 1400 | `T` | Ice Troll | x1 | 22d8 | 46 | 160 | evil; resists frost; touch: cold hit; hurt by fire |
| 28 | 1400 | `p` | Mage | x1 | 10d8 | 30 | 150 | casts blink, teleport, tele-to, blind, confuse, summon monster (1 in 3); hurt by frost/fire |
| 29 | 1450 | `b` | Giant Fire Bat | x2 | 5d8 | 30 | 85 | animal; resists fire; touch: fire hit; hurt by frost/poison/light |
| 29 | 1450 | `r` | Giant Glowing Rat | x1 | 3d3 | 24 | 4 | animal; resists lightning; breeds; touch: elec hit; hurt by frost/fire/poison |
| 29 | 1450 | `w` | Giant Purple Worm | x1 | 65d8 | 65 | 400 | animal; resists acid; touch: acid hit, poison; hurt by frost/fire |
| 29 | 1450 | `d` | Young Blue Dragon | x1 | 33d8 | 50 | 300 | dragon, evil; breathes lightning; casts scare (1 in 11) |
| 29 | 1450 | `d` | Young Green Dragon | x1 | 32d8 | 50 | 290 | dragon, evil; breathes gas; casts scare (1 in 11) |
| 29 | 1450 | `d` | Young White Dragon | x1 | 32d8 | 50 | 275 | dragon, evil; breathes frost; casts scare (1 in 11); hurt by fire |
| 30 | 1500 | `b` | Giant Lightning Bat | x2 | 8d8 | 34 | 80 | animal; resists lightning; touch: elec hit; hurt by poison |
| 30 | 1500 | `a` | Giant Static Ant | x1 | 8d8 | 40 | 80 | animal; resists lightning; touch: elec hit |
| 30 | 1500 | `A` | Giant White Ant Lion | x1 | 20d8 | 45 | 175 | animal; resists frost; kills weaker monsters; touch: cold hit; hurt by fire |
| 30 | 1500 | `W` | Grave Wight | x1 | 96 (fixed) | 35 | 325 | evil, undead; casts serious wounds, scare (1 in 10); touch: -EXP; hurt by fire/light; no sleep |
| 30 | 1500 | `K` | Killer Slicer Beetle | x1 | 22d8 | 55 | 200 | animal |
| 30 | 1500 | `s` | Skeleton Troll | x1 | 112 (fixed) | 55 | 225 | evil, undead; no sleep |
| 31 | 1550 | `K` | Death Watch Beetle | x1 | 25d8 | 60 | 190 | animal |
| 31 | 1550 | `G` | Ghost | x2 | 104 (fixed) | 30 | 350 | evil, undead; casts teleport, drain mana (1 in 15); invisible; passes walls; touch: fear, -EXP, -INT; hurt by light; no sleep |
| 31 | 1550 | `A` | Giant Black Ant Lion | x1 | 23d8 | 45 | 170 | animal; resists acid; kills weaker monsters; touch: acid hit; hurt by frost/fire |
| 31 | 1550 | `o` | Ogre Mage | x1 | 112 (fixed) | 42 | 250 | evil; casts blink, tele-to, serious wounds, hold person, summon monster, slow (1 in 5); hurt by frost/fire |
| 32 | 1600 | `a` | Giant Hunter Ant | x1 | 12d8 | 40 | 150 | animal |
| 32 | 1600 | `E` | Invisible Stalker | x3 | 19d8 | 46 | 200 | invisible; no sleep |
| 32 | 1600 | `p` | Ninja | x1 | 120 (fixed) | 65 | 300 | evil; touch: poison, -STR; hurt by frost/fire |
| 32 | 1600 | `T` | Two-Headed Troll | x1 | 112 (fixed) | 48 | 275 | evil; hurt by fire |
| 33 | 1650 | `W` | Barrow Wight | x1 | 104 (fixed) | 40 | 375 | evil, undead; casts serious wounds, hold person, scare (1 in 8); touch: -EXP; hurt by fire/light; no sleep |
| 33 | 1650 | `E` | Fire Elemental | 1/2 | 25d8 | 40 | 350 | resists fire; kills weaker monsters; touch: fire hit; hurt by frost; no sleep |
| 33 | 1650 | `s` | Skeleton 2-Headed Troll | x1 | 160 (fixed) | 48 | 325 | evil, undead; no sleep |
| 33 | 1650 | `E` | Water Elemental | x1 | 25d8 | 36 | 325 | kills weaker monsters; hurt by fire; no sleep |
| 34 | 1700 | `E` | Earth Elemental | 1/2 | 30d8 | 60 | 375 | passes walls; kills weaker monsters; hurt by stone-to-mud; no sleep |
| 34 | 1700 | `S` | Giant Red Scorpion | x2 | 18d8 | 50 | 275 | animal; touch: poison |
| 34 | 1700 | `L` | Lich | x1 | 200 (fixed) | 50 | 750 | evil, undead; casts blink, teleport, tele-to, serious wounds, hold person, blind, confuse, scare, slow, drain mana (1 in 5); touch: -DEX, -EXP, EAT CHARGES; hurt by light; no sleep |
| 34 | 1700 | `V` | Master Vampire | x1 | 184 (fixed) | 55 | 700 | evil, undead; casts serious wounds, hold person, scare (1 in 7); touch: -EXP; hurt by fire/light; no sleep |
| 34 | 1700 | `G` | Spirit Troll | x1 | 120 (fixed) | 40 | 425 | evil, undead; invisible; passes walls; touch: -WIS; hurt by light; no sleep |
| 35 | 1750 | `A` | Giant Red Ant Lion | x1 | 23d8 | 48 | 350 | animal; resists fire; kills weaker monsters; touch: fire hit; hurt by frost |
| 35 | 1750 | `d` | Mature White Dragon | x1 | 384 (fixed) | 65 | 1000 | dragon, evil; breathes frost; casts scare (1 in 10); hurt by fire |
| 35 | 1750 | `M` | Mummified Troll | x1 | 144 (fixed) | 38 | 400 | evil, undead; hurt by fire; no sleep |
| 35 | 1750 | `p` | Necromancer | x1 | 136 (fixed) | 40 | 600 | casts teleport, tele-to, serious wounds, hold person, blind, scare, summon undead (1 in 3); hurt by frost/fire |
| 35 | 1750 | `d` | Young Black Dragon | x1 | 256 (fixed) | 55 | 600 | dragon, evil; breathes acid; casts scare (1 in 11) |
| 35 | 1750 | `d` | Young Red Dragon | x1 | 288 (fixed) | 60 | 650 | dragon, evil; breathes fire; casts scare (1 in 10); hurt by frost |
| 36 | 1800 | `A` | Giant Mottled Ant Lion | x2 | 24d8 | 50 | 350 | animal; kills weaker monsters; hurt by frost/fire |
| 36 | 1800 | `W` | Grey Wraith | x1 | 184 (fixed) | 50 | 700 | evil, undead; casts serious wounds, hold person, scare (1 in 8); touch: -EXP; hurt by fire/light; no sleep |
| 36 | 1800 | `d` | Mature Blue Dragon | x1 | 384 (fixed) | 75 | 1200 | dragon, evil; breathes lightning; casts scare (1 in 9) |
| 36 | 1800 | `d` | Mature Green Dragon | x1 | 384 (fixed) | 70 | 1100 | dragon, evil; breathes gas; casts scare (1 in 10) |
| 36 | 1800 | `X` | Xorn | x1 | 160 (fixed) | 80 | 650 | passes walls; hurt by stone-to-mud |
| 36 | 1800 | `d` | Young Multi-Hued Dragon | x1 | 320 (fixed) | 55 | 1250 | dragon, evil; breathes lightning/gas/acid/frost/fire; casts scare (1 in 5) |
| 37 | 1850 | `K` | Iridescent Beetle | x1 | 32d8 | 60 | 850 | animal; touch: PARALYZE |
| 37 | 1850 | `L` | King Lich | x1 | 416 (fixed) | 65 | 1400 | evil, undead; casts blink, teleport, tele-to, serious wounds, hold person, blind, confuse, scare, slow, drain mana (1 in 3); touch: -DEX, -EXP, EAT CHARGES; hurt by light; no sleep |
| 37 | 1850 | `V` | King Vampire | x1 | 304 (fixed) | 65 | 1000 | evil, undead; casts serious wounds, hold person, scare (1 in 7); touch: -EXP; hurt by fire/light; no sleep |
| 37 | 1850 | `d` | Mature Black Dragon | x1 | 464 (fixed) | 55 | 1350 | dragon, evil; breathes acid; casts scare (1 in 9) |
| 37 | 1850 | `d` | Mature Red Dragon | x1 | 480 (fixed) | 80 | 1400 | dragon, evil; breathes fire; casts confuse, scare (1 in 8); hurt by frost |
| 38 | 1900 | `D` | Ancient White Dragon | x2 | 704 (fixed) | 80 | 1500 | dragon, evil; breathes frost; casts hold person, confuse, scare (1 in 9); hurt by fire |
| 38 | 1900 | `W` | Black Wraith | x1 | 400 (fixed) | 55 | 1700 | evil, undead; casts serious wounds, hold person, scare (1 in 7); touch: -EXP; hurt by fire/light; no sleep |
| 38 | 1900 | `W` | Emperor Wight | x2 | 384 (fixed) | 40 | 1600 | evil, undead; casts serious wounds, hold person, scare (1 in 6); touch: -EXP; hurt by fire/light; no sleep |
| 38 | 1900 | `d` | Mature Multi-Hued Dragon | x1 | 640 (fixed) | 65 | 1650 | dragon, evil; breathes lightning/gas/acid/frost/fire; casts hold person, confuse, scare (1 in 5) |
| 39 | 1950 | `D` | Ancient Black Dragon | x2 | 720 (fixed) | 90 | 2500 | dragon, evil; breathes acid; casts hold person, confuse, scare (1 in 7) |
| 39 | 1950 | `D` | Ancient Blue Dragon | x2 | 696 (fixed) | 90 | 2500 | dragon, evil; breathes lightning; casts hold person, confuse, scare (1 in 8) |
| 39 | 1950 | `D` | Ancient Green Dragon | x2 | 720 (fixed) | 85 | 2400 | dragon, evil; breathes gas; casts hold person, confuse, scare (1 in 9) |
| 39 | 1950 | `W` | Nether Wraith | x1 | 464 (fixed) | 55 | 2100 | evil, undead; casts blink, serious wounds, hold person, scare, summon undead (1 in 6); invisible; passes walls; touch: -EXP; hurt by fire/light; no sleep |
| 39 | 1950 | `p` | Sorcerer | x2 | 240 (fixed) | 50 | 2150 | casts blink, teleport, tele-to, serious wounds, hold person, blind, confuse, scare, summon monster, summon undead, slow (1 in 3); hurt by frost/fire |
| 40 | 2000 | `D` | Ancient Multi-Hued Dragon | x2 | 2080 (fixed) | 100 | 12000 | dragon, evil; breathes lightning/gas/acid/frost/fire; casts hold person, blind, confuse, scare, slow (1 in 5) |
| 40 | 2000 | `D` | Ancient Red Dragon | x2 | 840 (fixed) | 100 | 2750 | dragon, evil; breathes fire; casts hold person, blind, confuse, scare (1 in 6); hurt by frost |
| 40 | 2000 | `O` | Crystal Ooze | 1/3 | 12d8 | 30 | 8 | resists frost; invisible; breeds; kills weaker monsters; touch: cold hit; hurt by fire/acid; no sleep |
| 40 | 2000 | `q` | Death Quasit | x3 | 55d8 | 80 | 1000 | evil; casts blink, teleport, tele-to, cause wounds, scare (1 in 10); invisible; touch: -DEX; no sleep |
| 40 | 2000 | `w` | Disenchanter Worm | 1/2 | 10d8 | 5 | 30 | animal; breeds; touch: disenchant; hurt by frost/fire/acid/light |
| 40 | 2000 | `L` | Emperor Lich | x2 | 1520 (fixed) | 75 | 10000 | evil, undead; casts blink, teleport, tele-to, serious wounds, hold person, blind, confuse, scare, slow, drain mana (1 in 2); touch: -DEX, -EXP, EAT CHARGES; hurt by light; no sleep |
| 40 | 2000 | `Q` | Rotting Quylthulg | x2 | 96 (fixed) | 1 | 1000 | casts blink, summon undead (1 in 4); invisible; no sleep |
| 50 | 2500 | `p` | Evil Iggy | x2 | 2400 (fixed) | 80 | 18000 | evil; casts blink, serious wounds, hold person, blind, scare, summon undead, slow, drain mana (1 in 3); invisible; touch: -STR, steal item; no sleep |
| 50+ | 2500 | `B` | Balrog | x3 | 3000 (fixed) | 125 | 55000 | evil; breathes fire; casts tele-to, serious wounds, hold person, blind, summon undead, slow, drain mana (1 in 3); invisible; passes walls; kills weaker monsters; touch: fire hit, EAT CHARGES; no sleep |

---

## 8. Tips & strategy

**Survival basics:**

- **Know when to leave.** A level is disposable. If something you cannot handle is awake and coming, take any staircase. Every staircase leads to a brand-new level.
- **Carry escapes in this order:** Phase Door (short hop), Teleport (across the level), Teleport Level and Word-of-Recall (off the level, with a delay for Recall). Read Recall *before* you are in trouble.
- **Fight in corridors.** In a corridor only one or two monsters reach you at a time, and spell-casters behind them cannot see you. Close doors behind you: non-intelligent monsters cannot open them, and spikes (`j` / `S`) slow down the rest.
- **Do not melee the wrong things.** Floating Eyes (paralysis), Disenchanter Eyes, Molds and Jellies (drain stats or experience by touch), and anything that eats charges or experience.
- **Learn what breeds.** Worm masses, lice, fruit flies, gnats, fleas and rodents multiply. Kill them early or leave the level.
- **Identify by selling.** Sell one of a stack of unknown potions or scrolls to learn the flavour without risking a drink (4.10).
- **Cure Light Wounds potions also cure blindness.** Keep some even late in the game.
- **Mana shortfall costs CON.** Never cast with too little mana unless the alternative is death.
- **Watch your weight.** With option 8 on, check that you are not slowed by your pack. Being overweight slows you as badly as a curse.

**Combat:**

- **Pillar dancing.** The FAQ's technique for monsters as fast as you or slower that cannot pass through walls. Find or dig a single wall square with open floor on four sides. When the monster steps next to you, hit it once, then step round the pillar so it cannot see you. It cannot breathe or cast without line of sight. Do not use this on wall-walkers: ghosts (`G`), Earth spirits and elementals, Xorns, Spirit Trolls, the Nether Wraith and the Balrog.
- **The glyph corridor.** For Priests at Glyph of Warding level (33). Draw two glyphs between you and the monster in a straight corridor, angled so it cannot see you, and fire Orb of Draining down the corridor. Teleport out the moment a glyph breaks. This is the FAQ's emperor-lich method.
- **Missile warriors.** A Light Crossbow (×3, in the Weaponsmith) or a Long Bow (×3) with a stack of ammunition out-damages most early melee. A Heavy Crossbow or Composite Bow (×4) is a top-tier weapon all game.
- **Enchanting.** Since 5.5 a weapon's maximum damage enchantment equals its maximum dice roll, so a dagger can no longer be enchanted to +10 damage. Heavy-dice weapons benefit most (`FEATURES.NEW`).
- **Carry spare spell books.** Winning characters do; monsters steal books and fire burns them (FAQ).

**Long-term plan:**

1. Character levels 1–15 on dungeon levels 1–10.
2. Build up gold and gear on levels 10–20.
3. Farm stat potions around level 25.
4. Get free action, see invisible and resistances.
5. Go deeper only with a Recall scroll in your pack.
6. Before level 50, get speed.

**Common mistakes:**

- Attacking an Emperor Lich in melee: it eats your wands and heals 40 HP a charge (FAQ).
- Using fire on fire-breathers or on the Balrog.
- Reading unknown scrolls in a crowd: Aggravate Monster, Summon Undead and Curse Armour are all possible.
- Selling your only copy of a good item.
- Resting with poison active: poisoned characters do not regenerate. Cure the poison first.

---

## 9. Cheats & exploits (no trainer needed)

Tags: **[Verified]** = confirmed by two independent sources, or by the UMoria 5.5.2 source code that this DOS build was compiled from. **[Reported]** = a single source only. Every item below applies to UMoria 5.x, which includes this 5.5.2 DOS build, unless it says otherwise.

### 9.1 Built-in cheat codes, debug modes and launch switches

**Wizard mode — `Ctrl-W`** [Verified: FAQ Q3, `FEATURES.NEW`, Mike Marcelais' spoilers, source `dungeon.c` / `misc3.c`]

- **Turning it on.** Press `Ctrl-W` at the command prompt, in either command set. No password is needed in 5.x. The game warns *"Wizard mode is for debugging and experimenting. The game will not be scored if you enter wizard mode. Are you sure?"*. Answer `y`. `Ctrl-W` again turns it off.
- **The cost.** The character is marked for good. The status line reads *Is wizard*, and afterwards *Was wizard*. The character can never enter the scoreboard, even after you leave wizard mode. Wizard commands take no game time.
- **The commands.** Help is `Ctrl-H` (original keys) or `\` (roguelike):

| Effect | Original keys | Roguelike keys |
|---|---|---|
| Wizard help | `Ctrl-H` | `\` |
| Cure everything: remove curses, cure blindness, confusion, poison and fear, restore all six stats, end slowness and hallucination | `Ctrl-A` | `Ctrl-A` |
| Go to any dungeon level 0–99 (prompts; or give a count) | `Ctrl-D` | `Ctrl-D` |
| Edit the character: all six stats (on the 3–118 scale, 118 = 18/100), hit points, mana, gold, searching, stealth, disarming, saving throw, and more | `Ctrl-E` | `Ctrl-E` |
| Delete every monster in sight (not the Balrog) | `Ctrl-F` | `Ctrl-F` |
| Create random treasure around you (a count sets how many) | `Ctrl-G` | `Ctrl-G` |
| Identify an item | `Ctrl-I` (Tab) | `Ctrl-I` (Tab) |
| Light up the whole level (toggle) | `Ctrl-L` | `*` |
| Map the local area | `:` | `:` |
| Teleport yourself (long range) | `Ctrl-T` | `Ctrl-T` |
| Summon a random monster next to you | `Ctrl-U` | `&` |
| Double your experience; with a count, set experience to that number | `Ctrl-J` / `Enter` / `+` | `+` |
| Print a sample of random objects | `Ctrl-B` | `Ctrl-O` |
| Create any object by entering its internal codes (type, flags, dice...) — the help text warns *"CAN CAUSE FATAL ERROR"*. Item codes are in `constant.h` and `treasure.c` (FAQ Q17) | `@` | `@` |

The FAQ notes that a chest created with the "win" flag set does not give an instant win: the flag is cleared when the chest is opened.

**Launch switches** [Verified: source `main.c`, `ibmpc/CONFIG.DOC`, `FEATURES.NEW`]

| Switch | Effect |
|---|---|
| `moria -w` | Starts the game and enters wizard mode at once (with the same confirmation). |
| `moria -w <savefile>` | **Resurrects a dead character** from a save left at its death. It asks *"Resurrect a dead character?"*, then restores the full character in **town** with 0 hit points (starvation and poison reset so you do not die at once). The character is tagged *Resurrected*, cannot score, and is *not* put in wizard mode. Retired winners cannot be resurrected. Mike Marcelais' spoilers also describe this. |
| `moria -w<number>` | Wizard start with a fixed random seed. A debugging aid; no gameplay effect for normal play. |
| `moria -n` | Ignore the existing save and roll a new character. |
| `moria -o` / `-r` | Force the original / roguelike keys. |
| `moria -s` / `-S` | Show the scoreboard (all / yours). |

**Configuration switches.** The `MORIA.CNF` options in section 1 (`KEYBOARD`, `GRAPHICS`, `IBMBIOS`, `RAWIO`, `SAVE`, `SCORE`) change presentation only; none of them is a cheat.

**No other built-in codes exist.** The source holds no typed cheat codes or hidden menus beyond wizard mode. Lists of "Moria cheats" online that use other keys belong to other versions. For example, PC-Moria 4.8x needed a compile-specific wizard password (FAQ Q3).

### 9.2 Gameplay exploits and bugs

- **Identify by selling** [Verified: manual §6.3, source `store2.c`]. Sell one unknown item to a shop that buys that kind. The sale identifies it and you learn the flavour for good. It is cheaper than Identify scrolls for potions and scrolls you have several of.
- **Free looks at Identify and Recharge** [Verified: manual (`r` command), source `scrolls.c`]. Reading an unknown scroll that turns out to be Identify or Recharge lets you press `Esc` at the item prompt, and the scroll is not used up. You learn the scroll and keep it.
- **Real-time shop restocking** [Verified: source `save.c`]. Shops turn over their stock every 1,000 turns you spend in the dungeon, *and* once per real-world day since your last save when you restore (up to 10 days). Save, come back the next day, and every shop has new stock. Since DOSBox takes the date from your PC, this follows your system clock.
- **Haggling autopilot** [Verified: manual §6.3, `FEATURES.NEW`, source `store1.c` (FAQ Q16)]. Keep accepting the final offer and the shop stops haggling and quotes final prices directly. Use `+n` / `-n` and `Return` to haggle quickly. Bad behaviour (insults) resets this and can get you thrown out.
- **Same-race shopping** [Verified: source `tables.c` / `store1.c` price table; manual race notes]. Owners charge their own race least. Halflings, Gnomes and Dwarves get 95% at a same-race owner, and Humans, Half-Elves and Elves 100%. Half-Trolls pay 110–135% and Half-Orcs 110–125% depending on the owner. Each shop has one of three owners of different races (section 7.5), so a different owner can mean a different price.
- **Weak characters start richer; women start richer** [Verified: manual §2 and §2.2, source `create.c`]. Starting gold *drops* with high stats and rises with Charisma, and female characters get +50. Worth knowing when you weigh a reroll.
- **First-cast and first-use experience** [Verified: `exp.doc`, source `magic.c` / `prayer.c`]. Each spell's first successful cast pays 4 × its experience value. Each unknown item's first identifying use pays experience. Learning and casting every spell once is free experience.
- **Wand of Wall Building kills monsters that never move** [Verified: FAQ Q9, source `spells.c`]. Building a wall on a monster that cannot move deals 3,000 damage, killing it outright. That covers Floating Eyes, jellies, molds, mushroom patches and the like, for full experience; the Shimmering Mold (level 27, 180 base XP) is a good target. Wall-walkers are immune, and other monsters take 4d8 and dig out.
- **Fresh level on demand** [Verified: manual §5 (`<`/`>`), source `generate.c`]. Every staircase builds a new level, and levels below 50 contain the Balrog only half the time. At 2,500 ft you can stair-hop until you get the winning monster you want (or avoid it), and anywhere you can flee a bad level the same way.
- **Diving with Recall** [Verified: manual §9, source `dungeon.c`]. Word-of-Recall takes you to your *deepest* level reached. Trap doors and Teleport Level scrolls set that depth too, so a character can dive far below their comfort zone and come home. This is also a quick way to get killed.
- **Line-of-sight casting** [Verified: FAQ Q13–Q14, source `creature.c`]. Monsters only cast spells or breathe when they can see you and are within 20 squares. Pillars, corners and closed doors are therefore true protection against breath. This is the basis of the pillar dance and the glyph corridor (section 8).
- **Wrong-element trap** [Verified: source `spells.c`, `spells.doc`]. A monster that breathes an element takes only ¼ damage from bolts and balls of it. The Balrog breathes fire, so fire attacks are nearly wasted. Frost, acid and lightning, Orb of Draining, Drain Life and Slay Evil are not.
- **Teleport Other ignores the Balrog's resistances** [Verified: source `spells.c`; manual §10 lists the Balrog's immunities and Teleport Other is not among them]. Sleep, confusion, slowing and polymorph all fail against a level-100 monster. Teleport Other (mage, level 23) and the Wand of Teleport Away have no resistance check, so they always throw it about 20 squares away. That is time to heal, re-haste or read Recall.
- **Breath scales with the monster's current hit points** [Verified: `dragon.inf`, source `creature.c`]. Wound a dragon from range first and its breath gets weaker with every hit.
- **Version debunks** [Verified: FAQ Q15, `FEATURES.NEW`]:
  - The **Grape Jelly trick** (letting a jelly drain you so you re-level with better stats) was a 4.87 trick. It does nothing in 5.x, because stat changes apply instantly.
  - **Circling** a same-speed monster in a diamond pattern to get free hits was removed.
  - **Bumping walls** to find an invisible monster in rock no longer works: you must tunnel into the wall to attack it.
  - **Rerolling hit points** by losing and regaining levels does not work: all 40 levels of hit points are rolled at creation (source `create.c`).

### 9.3 Save and file tricks

- **Save-scumming by copying the save file** [Verified: [Wikipedia](https://en.wikipedia.org/wiki/Moria_(1983_video_game)), source `save.c`]. The game writes the save only when you press `Ctrl-X` and does **not** delete it when loading. A copy of `MORIA.SAV` taken outside the game can be restored after a death. The copy also carries your monster memory and options.
  - On death the game overwrites the save with your dead character, flagged as dead. Restore your copy *before* starting a new character.
  - This defeats Moria's permadeath design; how much of it you use is up to you.
- **Resurrection without a backup** [Verified: see 9.1]. If you forgot to copy the save, `moria -w MORIA.SAV` revives the dead character in town as long as you have not started a new one. The trade-off is that it can never score again.
- **Unlimited rerolls at creation** [Verified: manual, source `create.c`]. `Space` rerolls stats, history and gold as often as you like. The six stats always sum to 73–83 before modifiers, so you are choosing a distribution, not fishing for an all-18 character.
- **Panic saves** [Verified: source `save.c` / `death.c`]. If the game crashes it writes a "panic save". You can keep playing it, but it is never scored.
- **Keep the monster memory** [Verified: manual §11]. A dead character's save still holds the monster memory, so do not delete `MORIA.SAV` after a death. The next character inherits everything your previous ones learned.
- **DOSBox settings** — there is nothing to gain. The game is turn-based, so emulator speed changes nothing in play; only the Num Lock state matters, for the keypad (section 1). Moria has no difficulty setting.

For direct memory/save editing, see the [Moria trainer](../MoriaTrainer/README.md).

---

## 10. Sources

**Primary (game code and shipped documentation):**

- UMoria 5.5.2 source, tag `v5.5.2`: [github.com/dungeons-of-moria/umoria/tree/v5.5.2](https://github.com/dungeons-of-moria/umoria/tree/v5.5.2). These files were read directly:
  - `source/player.c`: races, classes, spells, experience, starting kit;
  - `source/tables.c`: shops, owners, prices, the blows table;
  - `source/treasure.c`: every item;
  - `source/monsters.c`: every monster and its attacks;
  - `source/generate.c`: the town, stairs, and Balrog / Evil Iggy placement;
  - `source/creature.c`, `spells.c`, `magic.c`, `prayer.c`, `wands.c`, `scrolls.c`: combat, breath and spell rules;
  - `source/misc1.c`–`misc3.c`, `moria3.c`, `moria4.c`: blows, failure, stat thresholds, bashing, experience;
  - `source/store2.c`, `save.c`, `death.c`, `main.c`, `dungeon.c`, `wizard.c`: shops, saving, score, launch switches, wizard mode.
- Documentation shipped with the source, in `doc/` and `files/`:
  - the *Dungeons of Moria* manual by Koeneke and Wilson (`moria1.txt`, `moria2.txt`, June 1994);
  - the rec.games.roguelike.moria FAQ by David Grabiner (`faq`, 5.5.2 edition, July 1994);
  - `FEATURES.NEW` and `dragon.inf`;
  - `exp.doc` and `spells.doc` by Mike Marcelais;
  - `origcmds.hlp`, `roglcmds.hlp`, `owizcmds.hlp` and `rwizcmds.hlp`;
  - `ibmpc/MORIA.CNF` and `ibmpc/CONFIG.DOC`.

**Secondary:**

- [Wikipedia: Moria (1983 video game)](https://en.wikipedia.org/wiki/Moria_(1983_video_game)) — history and release dates; save-file backup as a save-scumming method.
- [Mike Marcelais' Moria spoilers, wizard-mode page](https://beej.us/moria/mmspoilers/wizardmode.html), hosted on [Beej's Moria page](https://beej.us/moria/) — wizard commands and `moria -w` resurrection.
- [umoria.org downloads](https://umoria.org/download/) — modern 5.7.x builds.
- [`m552-386.readme`](https://www.beej.us/moria/files/pc/80386-5.5.2/m552-386.readme.txt), the readme of the DJGPP 5.5.2 DOS package (hosted on Beej's Moria page). Added in the second research pass for the DOS build notes in section 1. It says nothing about keypad behaviour, so that part rests on the source alone. No new cheats turned up; section 9 was already built from the source and the FAQ.
- This repository: [`MoriaTrainer/docs/ReverseEngineering.md`](../MoriaTrainer/docs/ReverseEngineering.md), for the toolchain of this DOS build (DJGPP v2.01, PDCurses 2.2, CWSDPMI).

**Not used, and why:**

- `MoriaTrainer/docs/StrategyGuide.md` and the generated Moria cluebook. They were written without the source and contain many errors: monster depths, spell lists, the Balrog's depth and properties, race/class limits, the blows table, the town layout, and claims that levels persist or that you must return to the surface to win. Wherever they disagree with the source, this guide follows the source.
- The `docs/maps/Moria/` SVG. See section 6.

**Confidence legend.** Unmarked facts are drawn from the 5.5.2 source or its own documentation. In section 9, **[Verified]** = two independent sources, or the 5.5.2 source code; **[Reported]** = one source only. Where the shipped manual or spoiler files disagree with the code, the guide says so and follows the code. Examples: Gnome infravision, how experience percentages combine, and the Priest's "blunt weapons".
