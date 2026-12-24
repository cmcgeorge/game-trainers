# DarkSpyre — Clue Book & Strategy Guide

*Event Horizon Software / Event Horizon Software, 1990 (Amiga conversion 1991) · Covers: the IBM PC DOS release, version 1.01 (`DARKSPYR.COM` + `RUNTIME.1`/`RUNTIME.2`), run under DOSBox*

> **Spoiler levels.** Sections 1–4 are spoiler-light. Section 5 (Walkthrough) and the maps are full spoilers.

## Contents

1. [The game at a glance](#1-the-game-at-a-glance)
2. [Getting started](#2-getting-started)
3. [Controls](#3-controls)
4. [How the game works](#4-how-the-game-works)
5. [Walkthrough](#5-walkthrough)
6. [Maps](#6-maps)
7. [Reference](#7-reference)
8. [Tips & strategy](#8-tips--strategy)
9. [Cheats & exploits (no trainer needed)](#9-cheats--exploits-no-trainer-needed)
10. [Sources](#10-sources)

Source shorthand used throughout: **M** = the game manual (the plain-text transcription that travels with the DOS files, including the Amiga key supplement), **BIN** = this repository's own reading of the DOS v1.01 program files (`RUNTIME.1`, `RUNTIME.2`, `DARKSPYR.COM`) and data files (`OBJ.DAT`, `CR.DAT`), **CA** = The CRPG Addict's 2013 play-through and its reader comments, **CB** = the Cheatbook walkthrough. Full references and the confidence legend are in [section 10](#10-sources).

A note on the folder name: the trainer for this game lives in `DarksypreTrainer/` (a misspelling inherited from the DOS install directory `DARKSYPR`). The game itself is **DarkSpyre**.

---

## 1. The game at a glance

### Premise

Several years after the battle in the Valley of Tears, the three gods of **War**, **Magic** and **Intellect** raised the spiralling tower of DarkSpyre from the ashen ground as the final test of mankind. If no champion passes the test within 300 years the world will be destroyed by lightning and fire. Two hundred years have gone by, ten champions have died inside, and you are next (M). The intro and death screens keep up the conceit: the character generator tells your champion's childhood as a short story, and the "Hall" that appears after death lists the fallen champions with the years they lived (BIN).

### Win condition

Descend through **39 levels**. Five of them hold the **runes of power** (Strength, Agility, Endurance, Accuracy, Talent). On level 36 the five runes unlock five "ports", behind each of which the gods have left a gift. The last three levels are the tests set by each god: **War**, **Intellect** and **Magic**. Clearing the Magic level wins the game (M, CB, CA, BIN — see [§4.8](#48-the-shape-of-the-tower-39-levels) for the exact level numbers).

### What kind of game it is

A **real-time, single-character, top-down dungeon crawl** with strong puzzle content: pressure plates, levers, rolling balls, movable walls, teleporters, keyholes and fireball traps. There is no experience level; you improve by **using** weapons and magic, by drinking certain potions and by invoking certain runes. There is no going back up: once you step through a level's gateway the previous level is gone (M). Monsters do not respawn (CA). The tower is partly random — each new game draws a different selection of levels ([§4.8](#48-the-shape-of-the-tower-39-levels)).

### Version notes

| Item | Detail |
|---|---|
| Version covered | **DarkSpyre v1.01**, © 1990 Event Horizon Software (version string in both `DARKSPYR.COM` and the game program, BIN) |
| Credits (from the game's own credits text) | Created by Event Horizon Software; designed by Christopher L. Straka; programmed by Thomas J. Holmes; art by Jane Yeager and Frank Urbaniak; music by Ed Puskar; produced by James H. Namestka |
| Engine | Borland Turbo C (1988 runtime); `DARKSPYR.COM` is a loader that runs `RUNTIME.2` (intro, copy-protection question, character generator) and then `RUNTIME.1` (the game) |
| Graphics / sound | VGA 16-colour, EGA 16-colour, CGA 4-colour, Tandy 16-colour; AdLib/Sound Blaster FM music, Tandy 3-voice music, PC speaker |
| Amiga | Released 1991. The key list in the shipped manual text is headed "Amiga supplement", but every key in it is also handled by the DOS program (BIN) |
| Sequel | *The Summoning* (Event Horizon, 1992), which replaced the random levels with designed ones (Wikipedia) |

Some secondary sources name Electronic Arts as publisher; the game's own title text and Wikipedia credit Event Horizon Software, which is what this guide follows.

### Running it today

1. Mount the game folder in DOSBox (or DOSBox-X) and run `DARKSPYR`. With no options it auto-detects hardware. To force a mode, add letters after the command — e.g. `DARKSPYR VS` for VGA graphics and Sound Blaster/AdLib music. The full list is in [§9.1](#91-built-in-cheat-codes-debug-modes-and-launch-switches).
2. Hold **Space** while the three opening text messages are on screen to skip the title sequence (M).
3. Default DOSBox `cycles=auto` works. The game runs in real time and never pauses by itself; **P** pauses. The IBM reference card notes that CGA is the fastest graphics mode on a slow machine.
4. The game ships with an installer (`INSTALL.COM`). Saves are written as `SAVE.DIR` plus `DS0.DAT`–`DS8.DAT`. **If the game keeps asking you to "Place your Save Disk into Drive …" and never moves on, the folder has no `SAVE.DIR`:** quit, run `INSTALL` once inside the game folder and answer its questions. That creates the file, and saving then works (tried in DOSBox).

#### The copy-protection question

The disks themselves were never copy-protected: the IBM reference card tells you to make backup
copies. The only check is a manual-lookup question. At start-up the game shows 24 rune symbols and asks **"What are the four runes of *‹attribute›* and the *‹mage›*? — Refer to the back cover of your manual."** The attribute is one of Strength, Agility, Endurance, Accuracy, Talent or Power; the mage is one of Healer, Sorcerer, Wizard, Conjurer, Diviner or Enchanter (BIN). The back cover of the boxed manual carried a 6 × 6 chart of rune quartets.

The runes on the question screen are laid out in **two rows of twelve**. Each rune answers to a **letter key**: the top row, left to right, is **A–L**, the bottom row **M–X** (when you play without a mouse the letters are printed under the runes). Type four letters; **Backspace** removes the last rune. A wrong answer simply clears the boxes and asks the same question again — there is no limit on tries (BIN).

The chart below is the game's own answer rule, computed from the program code rather than copied from a printed manual (BIN). Find the attribute's row and the mage's column, and type the four letters in order:

| Asked for… | Healer | Sorcerer | Wizard | Conjurer | Diviner | Enchanter |
|---|---|---|---|---|---|---|
| **Strength** | E I O W | G L S D | I O W I | K R C N | M U G S | O X K X |
| **Agility** | G N A P | I Q E U | K T I B | M W M G | O B Q L | Q E U Q |
| **Endurance** | I S K I | K V O N | M A S S | O D W X | Q G C E | S J G J |
| **Accuracy** | K X U B | M C A G | O F E L | Q I I Q | S L M V | U O Q C |
| **Talent** | M E G S | O H K X | Q K O E | S N S J | U Q W O | W T C T |
| **Power** | O J Q L | Q M U Q | S P A V | U S E C | W V I H | A A M M |

---

## 2. Getting started

### The start menu

The character generator offers four choices (BIN, menu text):

| Choice | What it does |
|---|---|
| Start game fast with male character | Instant champion; you only type a name (M "Quickstart characters") |
| Start game fast with female character | The same, female. Sex is cosmetic: "The female character suffers no penalties" (M) |
| Generate a character | The story-driven generator below |
| Restore old character | Load a saved game |

### "A Tale of Champions" — the generator

The generator tells your champion's life as a story ("In the far off province of … a child was born") and stops at each decision (M, BIN). Along the way you choose:

- **Sex** (boy or girl) — graphics only.
- **Handedness** (right or left) — your weapon hand matters most in hand-to-hand fighting; you fight better with the dominant hand (M).
- **Starting magic school** — one of the six schools starts at *Novice* (M; the generator's own labels are Healer, Sorcerer, Wizard, Conjurer, Diviner, Enchanter).
- **Starting weapon class** — chosen **at random** by the game (M).
- **How to roll the six attributes** — three methods, below.
- **Your name.**

### Rolling attributes — the actual dice

The manual describes the three methods only in words. The dice the program actually rolls are (BIN):

| Method | What the program rolls | Range per attribute | Average total of six |
|---|---|---|---|
| **1 — Quick** | each attribute = 3d4 + 2d5 | 5–22 | ≈ 81 |
| **2 — Assign** | all attributes start at 0; a pool of **28d5** points (28–140) to spend, max 20 per attribute | 0–20 | pool averages ≈ 84 |
| **3 — Base/Assign** | each attribute = 2d5, plus a pool of **15d5** (15–75) | 2–20 | ≈ 81 |

- Only **Quick** can produce a 21 or 22 — these are the "rare exceptional characters" the manual mentions (M, BIN). Nothing else lets an attribute pass 20 except magic.
- **Assign** gives full control and, on average, slightly more points. The Cheatbook walkthrough recommends Assign and restarting the generator until the pool is **83 or more** (CB) — i.e. reject below-average pools. Pools above 120 cannot all be spent (6 × 20).

### What the attributes really do

| Attribute | Manual says | Program also shows (BIN) |
|---|---|---|
| **Strength** | Melee damage, starting hit points, carrying capacity | Counts fully in maximum hit points |
| **Agility** | How quickly you act and move | — |
| **Endurance** | Hit points; how long you can fight or carry weight before tiring | Counts fully in maximum hit points; it is also your **stamina** — exertion drains the current value and rest restores it ([§4.2](#42-hit-points-stamina-poison-and-confusion)) |
| **Accuracy** | Chance to hit | — |
| **Talent** | Learning spells and reading scrolls | Counts in maximum spell points and in the chance that a not-yet-mastered spell succeeds |
| **Power** | Strength and duration of spells | Counts in maximum spell points |

Maximum hit points = **(Strength + Endurance) × 1.5**, rounded down, plus a bonus that only Ambrosia and Wunjo runes raise. Maximum spell points = **(Talent + Power) × 1.5** plus a bonus from Ambrosia and Berkana runes (BIN). The manual's "+ random number" is really that bonus, which starts at zero. Example: STR 15 / END 11 gives 13 + 26 = 39 hit points — exactly what a live test character showed.

### Recommended builds

- **All-rounder (recommended for a first game):** Endurance 18–20, Strength 16+, Agility 14+, Talent 14+, Power 12+, Accuracy with what is left. Endurance and Strength both buy hit points and both fight fatigue; the Cheatbook advice is to spend least on Accuracy (CB).
- **Caster-leaning:** Talent and Power 17+ for spell points and reliable casting, Endurance still high. Start in **Wizardry** (Fireball) or **Sorcery** (Knock, Zap Away, Hold — the puzzle-solving school).
- Whatever you pick, weapons break constantly, so you will end up using several weapon classes ([§4.3](#43-weapons-and-proficiency)).

### The first hour

1. **Find the spellbook on level 1** (M). Until you have it, every scroll is a one-shot cast. With the book in your inventory, pick up a scroll, drop it onto the book and click: "The scroll magically attaches itself into your spellbook" (M, BIN).
2. Level 1 also teaches the puzzle basics. Its token is easy to miss — CA's readers describe it as grey on a brown floor; the **Sight** spell enlarges objects on the ground (CA).
3. Pick up everything light. Many oddments (driftwood, eggs, ferns, horseshoes) are puzzle keys on later levels (CA, CB).
4. Find the **Raido rune** — usually one per level, sometimes in an awkward place — and decide when to spend it: each Raido saves once (M). (But see Alt+S in [§9.1](#91-built-in-cheat-codes-debug-modes-and-launch-switches).)
5. Drink or keep the **Ambrosia** each level offers: it raises maximum hit points and spell points for good (CA, BIN).

---

## 3. Controls

DarkSpyre is designed for **mouse plus keyboard**; keyboard and joystick modes still use the mouse for some things (M). All keys below were checked against the DOS program's own key tables (BIN); the game reads the keyboard directly, so letters work with or without Shift/Caps Lock.

### Movement and actions

| Key | Action |
|---|---|
| Keypad **1–9** | Walk in eight directions |
| **1 – 6** | Trigger the numbered action bars beside your character (each bar shows its key in blue). In practice 1–3 belong to the right hand and 4–6 to the left (M, CA) |
| **F1 – F7** | Cast a prepared spell (each prepared spell shows its F-key) |
| **T** | Take the item you are standing on |
| **Enter** | Toggle a lever/switch you are standing on |
| **P** | Pause; any key or click resumes |

### Character sheet and information

| Key | Action |
|---|---|
| **A** | Show attributes on the character sheet |
| **W** | Show weapon proficiencies |
| **S** | Show magic proficiencies |
| **−** / **+** (also grey keypad −/+) | Slide the character sheet up / down |
| **Shift+−** / **Shift+plus** | Slide the sheet all the way to the top / bottom (as printed on the IBM reference card) |
| **F8** | Information: name, score, current level, which rune you are heading for (or "in the final mazes"), music and sound status |
| **R** | Restore a saved game |
| **Esc** | Abort the save or restore screen |

### Keys the manual does not list (BIN)

| Key | Action |
|---|---|
| **Alt+S** | Open the save-game screen at any time — see [§9.1](#91-built-in-cheat-codes-debug-modes-and-launch-switches) |
| **Alt+Q** | Quit (asks *Y/N*) |
| **Alt+A** | **Kills your champion on the spot** (hit points set to zero). The IBM card calls it "Abort: abort current game". Do not press it by accident |
| **F9** | Cycles sound: music + effects → effects only → silent |
| **F10** | Toggles palette ("animation colour") cycling, or reports that the mode/memory does not allow it. The card suggests turning it off if the game is slow |
| **J** | Joystick calibration ("Joystick to Center / Upper Left / Lower Right. Press Button") |
| **Space** | Without a mouse, switches the keypad to steering an on-screen pointer (Enter then clicks) |
| **D** | In pointer mode, drops the item under the pointer (IBM card) |

Except for Alt+S, every key in this table is also printed on the *IBM-PC/100% compatibles
Reference Card* that came in the box **[Verified — card + BIN]**. Alt+S is not on the card. The
card also says that, without a mouse or joystick, you pick an item up by moving the pointer onto
it and pressing **Enter**, and put it down the same way. To quit with the mouse, click the disk
icon, then the **DOS** icon on the restore screen. The right mouse button sends the object under
you, or the one on the cursor, straight into your inventory.

### Mouse

| Mouse action | Effect |
|---|---|
| Hold left button near the edge of the play area | Walk that way while held (M) |
| Click an action bar or a prepared spell | Perform it (M) |
| Click your character in the play area while standing on an item | Pick it up — the cursor becomes the item (M) |
| Click the item onto the character picture, a hand, or an inventory box | Wear / hold / store it (M) |
| Click a carried item onto your character in the play area | Drop it; dropping a key into a keyhole or an object into a hole uses it (M) |
| Drag the grey message bar at the top of the character sheet | Resize the play area vs. the sheet (M) |
| The six pictures at the bottom of the sheet | Attributes, weapon proficiencies, magic proficiencies, Restore, Pause, Information (M) |

---

## 4. How the game works

### 4.1 The screen

The top of the screen is the message bar; below it, your character picture (hit points on top), the two hands' action bars, the prepared-spell list and the inventory boxes. Lower down are the attribute/proficiency window, the hit-point / spell-point / encumbrance bars, and a small scroll that prints the name, weight and condition of whatever you select — this is where armour shows its protection rating (M). The edge of every level is drawn as stars and cannot be entered (M).

### 4.2 Hit points, stamina, poison and confusion

- **Hit points and spell points regenerate slowly**, fastest when you stand still out of danger (CA).
- **Endurance doubles as stamina.** Exertion drains your *current* Endurance and rest brings it back toward your natural value (BIN). The manual names fighting and "carrying excessive weight" as what tires you (M); CA found large weapons "cost too much endurance" and that low Endurance made escape nearly impossible. A **Teiwaz potion** restores it (BIN).
- **Encumbrance**: the bar shows carried weight against capacity. Strength (and Endurance) set capacity (M). Over-burdened characters move and react more slowly; one puzzle needed armour removed to move fast enough (CA).
- **Poison** keeps hurting until cured by an Algit potion, Algit or Sowelu rune (M, BIN).
- **Confusion** comes from confusion gas and from the Odin rune's sex change; Sowelu cures it, Algit potions reduce it (BIN).
- **Overhealing:** Ambrosia can push hit points above maximum, up to maximum + 50, until they wear back down (BIN).

### 4.3 Weapons and proficiency

**Seven weapon classes** (the game's own names, BIN; the manual's names in brackets): **Large** (2-handed weapons), **Long edged**, **Projectile**, **Short edged**, **Clubbing** (clubbing and hacking), **Hurled** (small thrown weapons) and **Thrusting** (pole arms). Every weapon offers one to three attacks, and better proficiency replaces them with stronger ones (M) — e.g. a long sword that first offers lunge and cut later adds thrust, slash and block (CA).

**Ten proficiency levels** per class (BIN):

| Level | 1 | 2 | 3 | 4 | 5 | 6 | 7 | 8 | 9 | 10 |
|---|---|---|---|---|---|---|---|---|---|---|
| Name | Beginner | Neophyte | Novice | Average | Skilled | Stalwart | Adept | Savant | Expert | **Master** |

- You start at Beginner in one random class (M). Each new level needs **twice as much practice as the last** (10 × 2^level points, BIN); practice beyond what a level needs is not carried over.
- "%N has gained experience in … weapons" announces each level.
- **Weapons break.** Even magic ones: CA's Whirlwind and Rancor shattered; only a heavy troll club survived. Carry three or four spares (M, CA).
- A **shield** can be swung like a clubbing weapon or thrown (M, CA).
- **Projectile** weapons need bolts, and every bolt takes an inventory box (CB, CA).
- There are named magic weapons — Rancor, Tempor, Whirlwind (long edged), Singe and Mort (clubbing), Scorch (projectile) — most weighing just 1 kg (BIN, `OBJ.DAT`). Special attack names in the program include BERSERK, POISON, FREEZE TIME, SCORCH, SINGE and DEATH (BIN).

### 4.4 Magic

**Six schools** (spell-list names / sheet names, BIN): **Healing** (Healer), **Sorcery** (Sorcerer), **Wizardry** (Wizard), **Conjury** (Conjurer), **Diviny** (Diviner), **Enchantry** (Enchanter).

**Six skill levels** per school: Novice, Average, Skilled, Sage, Maren, Master (BIN). Each needs twice the practice of the one before (20 × 2^level points, BIN). Some spells change form as you advance — the manual calls the system "tiered" (M); e.g. Magic Gas is confusion gas below Skilled and poison gas from Skilled up (BIN, CB).

**Learning and casting:**
1. Spells come on **scrolls**. A scroll can be cast once, or — most of them — copied into the spellbook, after which it crumbles either way (M).
2. **Prepare** a spell from the book; it appears in the spell list with an F-key. Preparing costs spell points (SP).
3. **Cast** it with its F-key; that costs the same amount again (CB, BIN).
4. If you are not yet practised enough, preparing or casting can fail: "needs more practice in preparing / casting that spell". A failed cast still costs its SP. Reading a scroll can fail too — "not skilled enough to understand that scroll" — which costs nothing (BIN).
5. How many spells you can hold prepared at once depends on your skill: "will have to become a more powerful mage to prepare any more spells" (BIN).

**The hidden rule that shapes magic training (BIN):** a school can gain **at most one level per dungeon level**. On arriving at a new level every school becomes eligible again; after it levels up it is locked until the next floor. Weapon classes have no such limit. Practise all your schools on every floor rather than grinding one.

**Spell difficulty (BIN):** each spell has a difficulty number (table in [§7.1](#71-spells)). Once your practice in the spell's school passes it, the spell always works; below it success is a roll helped by Talent and by how close you are. Dispel (400) and Freeze (500) are by far the hardest, which matches the walkthrough's warning that Dispel fails a lot (CB).

### 4.5 Potions and Liquify

- **Liquify** (Healing) needs an **empty flask or chalice in hand** ("needs an empty container in hand to make a potion", BIN).
  - Cast with only the container: a **Jera** (healing) potion (CA, CB).
  - Hold a gem in the other hand and the gem is consumed: **diamond → Ambrosia**, **ruby → Algit** (cure poison) (CA); **emerald → Isa** (poison — throw it), **amethyst → Teiwaz** (CB).
- Drinking (BIN):

| Potion | Effect |
|---|---|
| Jera | Heals a few d4 hit points, scaled by the potion's strength |
| Teiwaz | Restores spent Endurance (stamina) |
| Ambrosia | **Permanently** +2d5 maximum hit points and +2d5 maximum spell points; restores that much SP and heals that much HP, allowing an overheal |
| Algit | Cures poison and reduces confusion |
| Isa | Poisons and confuses the drinker — use it as a thrown weapon |
| Water | Nothing when drunk; at least one door wants a potion of water (CA) |

- **Chalices do not break when thrown, flasks do** — keep chalices for potions you intend to throw (CB).

### 4.6 Runes

Twenty-five runes exist (M, `OBJ.DAT`). The five **power runes** (Uraz/Strength, Ehwaz/Agility, Teiwaz/Endurance, Eihwaz/Accuracy, Inguz/Talent) are quest items for level 36 — keep them. The other twenty are **invoked**: put the rune in a hand and choose INVOKE; it is used up. The effects below come from the game's rune-handling code (BIN), cross-checked against CA and CB where they describe the same rune:

| Rune (English) | Effect when invoked |
|---|---|
| **Raido** (Quest) | Opens the save screen. If you cancel with Esc, **you get the rune back** |
| **Thurisaz** (Gateway) | Takes you straight to the next level. **Refuses from level 36 on** ("You'll not leave so easily, MORTAL!!!") |
| **Jera** (Sustenance) | Heals 10d4 (10–40) hit points, up to maximum |
| **Algit** (Protection) | Cures poison |
| **Sowelu** (Unity) | Cures poison and confusion |
| **Gebo** (Alliance) | Magic Map of the level — free, where the spell costs 60 SP |
| **Ansuz** (Omens) | Compass for 200 seconds — longer than even a Master-level Compass spell |
| **Nauthiz** (Force) | Freezes every active monster for far longer than the Freeze spell (400 time units vs. 40–140) |
| **Dagaz** (Discovery) | Destroys the nearest monsters in range — **up to four** ("%N destroys the …") |
| **Kano** (Opening) | Knock, fired the way you face |
| **Hagalaz** (Progress) | A full-strength Fireball, fired the way you face |
| **Othila** (Severance) | A full-strength Zap Away |
| **Laguz** (Progress) | A strong cloud of confusion gas, fired like the spell |
| **Isa** (Stagnant) | A poison-gas cloud at full strength; it poisons you (CB) |
| **Mannaz** (Illusions) | **+1 level in a random weapon class** (if not already Master) |
| **Perth** (Initiation) | **+1 level in a random magic school** — even one that already advanced on this floor |
| **Wunjo** (Charm) | Permanently +0–9 maximum hit points (heals the same amount) |
| **Berkana** (Enhancement) | Permanently +0–9 maximum spell points (restores the same amount) |
| **Fehu** (Wealth) | Turns into a random object — never armour, a helmet or an amulet (CA: "a random item"; the Cheatbook's "becomes a Knock scroll" is one possible outcome) |
| **Odin** (Hidden) | A gamble: 30 % — your champion **changes sex** ("a funny feeling overcomes you …") and is badly confused; 70 % — one random attribute goes **up or down** by 1 (CA saw both a sex change and a +1 Power) |

The manual spells three of them differently (Keno, Othilia, Sustanance); the game's own item names are Kano, Othila and Jera.

### 4.7 Armour, shields, helmets and amulets

- Armour absorbs damage; it **does not** change the enemy's chance to hit (M).
- Armour shows one of **15 protection ratings**: unarmoured, well-clad, safeguarded, well-protected, stoutly-clad, rugged, mighty, shielded, reinforced, fortified, iron-clad, steel-plated, unyielding, impervious, invincible (M, BIN).
- Items wear down through **seven conditions**: shoddy, poor, fair, good, fine, excellent, perfect (BIN). Plate always keeps some protection however battered; helmets give a little and always keep it (M).
- **All ten helmets weigh 2 kg** and give the same protection (CA, `OBJ.DAT` weights) — pick by looks.
- **Amulets** (Strength, Agility, Endurance, Power, Protection, Hits) are fragile: "Your amulet shatters under the onslaught" (BIN, CA).
- An "Invincible" armour can turn up early (CA reader comment); **Gold Plate weighs only 1 kg** against 47 kg for Field Plate (`OBJ.DAT`).

### 4.8 The shape of the tower: 39 levels

The level sequence is built by the program as follows (BIN; level numbers are what F8 reports):

| Level(s) | What it is |
|---|---|
| **1** | Fixed starting level, the same every game; holds the spellbook |
| 2–4 | Three levels drawn from the first pool |
| **5** | Rune level — **Rune of Strength (Uraz)** |
| 6–10 | Five levels from the second pool |
| **11** | Rune level — **Rune of Agility (Ehwaz)** |
| 12–17 | Six levels from the third pool |
| **18** | Rune level — **Rune of Endurance (Teiwaz)** |
| 19–25 | Seven levels from the fourth pool |
| **26** | Rune level — **Rune of Accuracy (Eihwaz)** |
| 27–34 | Eight levels from the fifth pool |
| **35** | Rune level — **Rune of Talent (Inguz)** |
| **36** | The exchange: the five ports and the gods' gifts |
| **37** | **War** |
| **38** | **Intellect** |
| **39** | **Magic** — clear it to win |

- Each pool holds six or seven hand-built puzzle levels plus the option of a **randomly generated maze**; levels are drawn without repeats, and the last level before each rune level is a random maze unless one already came up in that stretch (BIN). The random mazes are combat-only with no puzzles (CA reader VK, CA).
- This matches the walkthrough's list of fixed levels — level 1, the five rune levels, level 36 and the final three — and its count of 39 levels (CB). The "50 levels" figure quoted in some places counts every possible layout, not the length of a game.
- The **F8** screen tells you which rune you are heading for, or that you are "in the final mazes".

### 4.9 Score

You score for almost everything — kills, weapon and magic advances, finding objects, passing levels (M). In the program, each advance in practice adds up to 50 points, entering a level adds 10 × the level number, and winning adds 5,000 (BIN). The score is a 16-bit number (0–65,535). The shipped Hall of Champions starts with Borel 35,000, Sprig 25,000 and Adam 15,000.

---

## 5. Walkthrough

> Full spoilers from here on.

Because most levels are drawn at random from pools ([§4.8](#48-the-shape-of-the-tower-39-levels)), no two games run through the same middle levels in the same order, and no published source gives a level-by-level solution for them (CA notes that even the walkthrough he consulted had none). This section therefore covers the fixed levels, the puzzle vocabulary every level uses, and the final four levels.

### 5.1 The puzzle vocabulary

The manual's design promise is that "there's nothing in the game that happens 'just because'": traps first appear in their simplest form and later come back in combinations (M). What you will meet (M, CA):

| Element | How it behaves | Tips |
|---|---|---|
| **Pressure (weight) plates** | Open doors or spring traps while weighted | Anything heavy works: you, a monster, a pushed block or ball, a dropped item. Flying and slithering monsters do not trigger them (CB) |
| **Levers and switches** | Stand on them and press **Enter** | Some have three positions, so try each (CA reader) |
| **Rolling balls** | Roll until stopped; can crush you | Rolled the wrong way they can jam a puzzle — save first (CA). **Zap Away** moves a ball or block elsewhere (CB, CA reader VK) |
| **Movable walls / blocks** | Push them | Push one into a teleporter so it lands on a plate in a closed room (CA) |
| **Teleporters** | Move you, or objects thrown in | Skull messages sometimes warn against stepping in; throwing an object in is the alternative (CA reader VK) |
| **Keyholes and holes** | Drop the key or object onto them (M) | Keys, tokens, spheres and odd items (a potion of water, driftwood) are all used this way. **Do not spend an item on a gate until you are sure you do not need it elsewhere** (CB) |
| **Fireball launchers** | Wall vents that fire down corridors; fireballs ricochet | Zig-zag between shots; the off-lever is often at the far end (CA). CA died about 30 times to these |
| **Poison holes** | Gas from small holes next to a chain or lever (M) | If you see holes beside a pull-chain, expect gas |
| **Skulls on the floor** | Hint messages and riddles | Read every one |

Rules of thumb:
- Wandering monsters step on plates and pull the world out of the state you left it in; trapping a monster in a room can hold a plate down for you (CA).
- If a puzzle is impossible, look for a dead end you have created — CA counted four wrong orders for every right one on some lever/plate/teleporter rooms. Save before experimenting.
- Knock, Kano runes and the Chime of Opening open gates without keys (but see the level-36 limit below).

### 5.2 Level 1

- Find the **spellbook** (M). Fill it from every scroll you find from now on.
- Find the **token** (hard to see; Sight helps) (CA).
- Collect the Raido rune and the Ambrosia. Learn the controls here: pick up, store, drop, Enter on levers.

### 5.3 The five rune stretches (levels 2–35)

- **Strength (Uraz), level 5.** The Cheatbook singles out the **driftwood** from level 5 as needed on the **final** level — pick it up and never drop it (CB; a CA reader also names driftwood as a required item).
- **Agility (Ehwaz), level 11; Endurance (Teiwaz), level 18; Accuracy (Eihwaz), level 26; Talent (Inguz), level 35.** Keep every power rune; do not invoke them.
- Level layouts in between vary game to game. Layouts players remember include a level shaped like a dragon, entered at the wing, with fire traps and the exit key in the dragon's mouth (a skull poem gives the hints); a gravestone-shaped level; a zig-zag fireball corridor with an off-lever at the bottom; a level that opens with "This may be your final resting place" (CA).
- Use **Thurisaz** runes to skip a level you cannot solve — they stop working at level 36, so there is no point hoarding them (BIN).
- Spend spare runes that raise skills (**Mannaz**, **Perth**) and maxima (**Wunjo**, **Berkana**) as soon as you find them.
- Before level 36, stockpile: Ambrosia (diamonds + Liquify), healing potions, poison cures (rubies), spare weapons of several classes, and a working save.

### 5.4 Level 36 — the exchange

The manual: the five runes unlock **five magical ports**; behind each is a gift from the gods to help in the final levels (M). CA describes it as a "reward" level where the runes buy advanced equipment, some of it like gear he already had. Use each power rune on its port as you would a key in a keyhole. From this level on **Thurisaz runes** and the **Chime of Opening** refuse to work ("You'll not leave/enter so easily, MORTAL!!!", BIN; the Cheatbook says the chime fails on the last three levels).

### 5.5 Level 37 — War

Musketeers, and fights that break weapons fast — CA ended it with few weapons left (CA). Bring several spare weapons from different classes and plenty of healing.

### 5.6 Level 38 — Intellect

- Opens with a riddle, then a **book-and-bookworm** riddle, then a section of levers, plates, doors and rolling balls (CA).
- The bookworm answer the game accepts is **3.5** (inches). CA first answered 3.75; readers pointed out that the stated thickness of the books already includes their covers (CA).
- **Save-game warning:** CA's saves made inside the lever/door section (and on the next level) failed to reload — a black screen — and his walkthrough source reported the same. Keep a save from **before** entering this level in a separate slot or a backed-up copy ([§9.3](#93-save-and-file-tricks)).

### 5.7 Level 39 — Magic

Skulls mock that earlier champions — Borel and Chesschantra — reached this level and failed (CA). CA's run ended here after a poison-making puzzle followed by a pressure plate that triggered fireballs. The driftwood from level 5 is needed here (CB). Come in with Liquify, gems and containers, full spell points and a save.

### 5.8 The ending

Clearing the Magic level ends the game: "Well fought champion! You have earned the right to survive. Not only for yourself, but for your world as well…" and a 5,000-point bonus before the Hall (BIN). If you die instead, the gods announce that "the final Champion has failed the test" (BIN); the Hall screen then offers **R** to restore a saved game or **Space** for a new character (BIN).

---

## 6. Maps

No maps are included for DarkSpyre, deliberately:

- Only level 1 and the ten fixed levels (the five rune levels, level 36 and the final three) are the same every game; every other level is drawn at random from a pool or generated as a random maze ([§4.8](#48-the-shape-of-the-tower-39-levels)).
- The hand-built layouts ship as 42 map files, but their storage format has not been decoded for this guide, and no map in this repository is derived from them. No map has been drawn from memory or guesswork.

What the game gives you instead:

| Tool | What it shows |
|---|---|
| **Magic Map** spell (Diviny, 60 SP total) | The whole current level (CA cast it on arrival at every level and screenshotted it) |
| **Gebo** rune | The same map for free (BIN) |
| **Compass** spell / **Ansuz** rune | A pulsing aura pointing toward the exit (CB, BIN) |
| **Sight** spell | Makes small items on the floor easier to see |

---

## 7. Reference

### 7.1 Spells

SP per phase is what preparing costs and, again, what casting costs (BIN; the Cheatbook's totals agree for eleven spells — the three exceptions are marked). The manual adds that cost also depends on the skill level the spell is cast at (M). Difficulty: see [§4.4](#44-magic).

| Spell | School | SP per phase | Total SP | Difficulty | Effect |
|---|---|---|---|---|---|
| Liquify | Healing | 4 | 8 *(CB: 10)* | 80 | Makes a potion in an empty flask or chalice; a held gem changes the potion ([§4.5](#45-potions-and-liquify)) |
| Knock | Sorcery | 8 | 16 | 60 | Opens some gates |
| Zap Away | Sorcery | 5 | 10 | 200 | Teleports a block or ball to another part of the level |
| Hold | Sorcery | 15 | 30 | 220 | Stops one monster moving or attacking; strength scales with Sorcery level |
| Fireball | Wizardry | 10 | 20 | 120 | High damage; can bounce off walls; strength scales with Wizardry level |
| Magic Gas | Wizardry | 10 | 20 | 100 | Gas cloud: confusion below Skilled, poison from Skilled up |
| Abstraka | Conjury | 11 | 22 *(CB: 20)* | 140 | Invisibility — complete, with no outline; cast again to cancel (CA, BIN) |
| Disguise | Conjury | 15 | 30 | 150 | Look like a monster; monsters ignore you until you attack (CB, CA) |
| Magic Wall | Conjury | 15 | 30 | 150 | Temporary, movable wall; useful for puzzles at Sage (CB) |
| Compass | Diviny | 15 | 30 | 150 | Aura pointing to the exit; lasts 60 × (skill level + 1) seconds (BIN) |
| Magic Map | Diviny | 30 | 60 *(CB: 30)* | 100 | Map of the whole level |
| Sight | Diviny | 5 | 10 | 80 | Enlarges small items on the ground for a while |
| Dispel | Enchantry | 18 | 36 | 400 | Removes enemy magic; unreliable (CB) |
| Freeze | Enchantry | 20 | 40 | 500 | Stops every active monster briefly; longer with skill (BIN) |

Healing has only one spell (Liquify), but potions do the healing (M, BIN).

### 7.2 Weapons

Weights are the game's own (`OBJ.DAT`, kg). Class names are the game's.

| Weapon | Class | Weight |
|---|---|---|
| Great Scythe | Large | 6 |
| Flamberge | Large | 10 |
| Claymore | Large | 13 |
| Battle Troll | Large | 14 |
| Troll Mace | Large | 14 |
| Rancor *(magic)* | Long edged | 1 |
| Tempor *(magic)* | Long edged | 1 |
| Rapier | Long edged | 2 |
| Sax | Long edged | 4 |
| Scimitar | Long edged | 4 |
| Longsword | Long edged | 5 |
| Saber | Long edged | 5 |
| Saintese | Long edged | 5 |
| Bastard Sword | Long edged | 6 |
| Catalonian | Long edged | 7 |
| Whirlwind *(magic)* | Long edged | 10 |
| Scorch *(magic)* | Projectile | 1 |
| Light Crossbow | Projectile | 9 |
| Heavy Crossbow | Projectile | 12 |
| Bolt (ammunition) | — | 1 |
| Dagger | Short edged | 1 |
| Basalard | Short edged | 2 |
| Scramasax | Short edged | 2 |
| Shortsword | Short edged | 2 |
| Falcata | Short edged | 3 |
| Falchion | Short edged | 3 |
| Mort *(magic)* | Clubbing | 1 |
| Singe *(magic)* | Clubbing | 1 |
| Spike and Chain | Clubbing | 2 |
| Morning Star | Clubbing | 3 |
| Bardiche | Clubbing | 5 |
| Bec de Corbin | Clubbing | 5 |
| Sceptre | Clubbing | 5 |
| War Hammer | Clubbing | 6 |
| Mace | Clubbing | 7 |
| War Axe | Clubbing | 7 |
| Throwing Knife | Hurled | 1 |
| Throwing Spike | Hurled | 1 |
| Throwing Axe | Hurled | 2 |
| Quarterstaff | Thrusting | 2 |
| Spear | Thrusting | 4 |
| Gae Bolga | Thrusting | 5 |
| Glaive | Thrusting | 5 |
| Halberd | Thrusting | 7 |
| Trident | Thrusting | 8 |

*(magic)* = named weapons that the item table lists among the very lightest; which special attacks each carries is not documented here.

### 7.3 Armour, shields, helmets and amulets

| Armour | Weight | | Shield | Weight |
|---|---|---|---|---|
| Furs | 1 | | Buckler | 2 |
| Leather Armor | 3 | | Spiked Buckler | 2 |
| Studded Leather | 4 | | Sun Shield | 2 |
| Banded Armor | 4 | | Shell Shield | 2 |
| Ring Mail | 6 | | Gold Shield | 2 |
| Shell Mail | 7 | | Warboard | 5 |
| Chain Mail | 10 | | Spiked Warboard | 5 |
| Plated Shell | 12 | | Great Shield | 8 |
| Splint Mail | 18 | | | |
| Jet Plate | 18 | | | |
| Field Plate | 47 | | | |
| Gold Plate | 1 | | | |

- **Helmets (2 kg each):** Leather Helm, Splint Helm, Viking Helm, Spartan Helm, Metal Helm, Chain Coif, Shell Helm, Jet Helm, Plate Helm, Gold Helm.
- **Amulets (1 kg each):** Strength, Agility, Endurance, Power, Protection, Hits.
- Spiked shields are the deadliest when swung (M).

### 7.4 Potions, gems, keys and other objects

| Group | Items (weight) |
|---|---|
| Containers | Empty Flask (2), Empty Chalice (2) |
| Potions (2 kg) | Jera, Teiwaz, Ambrosia, Algit, Isa, Water |
| Gems (2 kg) | Diamond, Ruby, Emerald, Amethyst |
| Keys and tokens (1 kg) | Gold Key, Iron Key, Dull Key, Round Key, Sun Key, Cross Key, Jade Key, Iron Token |
| Spheres (1 kg) | Purple, Red, Green, Blue, Gold, Black, White — "a magic sphere hurled" (M); used like keys in puzzles |
| Magic devices | Chime of Opening (1) — opens the door you face; Cheatbook: three uses; refuses from level 36 on (BIN). Horn of Fear (2) — effect not documented |
| Oddments | Clover, Egg, Driftwood (3), Horseshoe (5), Bone, Fern, Onion, Eye of Horus, Rusty Nails, Feather, Broken Glass — puzzle items on later levels (CA, CB) |
| Magic | Spellbook (5); one scroll per spell (14) |

### 7.5 Monsters

All 35 creature types in the game's creature file, in file order, with the six attributes stored for each (same order as yours; monsters can exceed 20) and whether the record marks them as a ranged attacker (BIN, `CR.DAT`; the ranged flag matches the walkthrough's list of shooters). Tactics are from CB and CA.

| Creature | STR | AGI | END | ACC | TAL | PWR | Attack | Notes |
|---|---|---|---|---|---|---|---|---|
| Slime | 8 | 8 | 8 | 8 | 8 | 8 | Melee | Poison on contact; immune to projectiles; slides under gates; does not trip plates. Avoid (CB) |
| Giant Bee | 7 | 7 | 7 | 7 | 3 | 0 | Melee | Early, weak (CA) |
| Giant Bat | 7 | 7 | 7 | 7 | 3 | 0 | Melee | Early, weak (CA) |
| Wraith | 14 | 12 | 20 | 8 | 10 | 0 | Melee | Early; fight at range (CB) |
| Mummy | 10 | 8 | 18 | 8 | 5 | 0 | Melee | |
| Gorilla | 18 | 12 | 12 | 3 | 3 | 0 | Melee | Hits hard, misses often |
| Shadow Warrior | 12 | 20 | 17 | 17 | 5 | 0 | Melee | Fast and accurate |
| Hatchling | 11 | 9 | 13 | 6 | 0 | 0 | Melee | |
| Scorpius | 11 | 12 | 14 | 10 | 6 | 0 | Melee | |
| Lizard | 13 | 12 | 14 | 6 | 3 | 0 | Melee | CA's "lizard men" |
| Centipede | 12 | 12 | 14 | 3 | 0 | 0 | Melee | |
| Troll | 20 | 8 | 12 | 4 | 0 | 0 | Melee | 20 Strength |
| Gargoyle | 14 | 10 | 14 | 16 | 17 | 0 | Melee | Accurate; fight at range (CB) |
| Samurai | 15 | 18 | 18 | 12 | 5 | 0 | Melee | Fast and strong; keep distance or Hold it (CB, CA) |
| Hellhound | 10 | 14 | 14 | 9 | 5 | 0 | Melee | |
| Cyclops | 13 | 9 | 12 | 10 | 10 | 0 | Melee | |
| Gelatinous Cube | 8 | 8 | 8 | 8 | 8 | 8 | Melee | |
| Saw Blade | 7 | 10 | 10 | 10 | 10 | 0 | Melee | |
| Harpy | 8 | 10 | 11 | 14 | 3 | 0 | Ranged | Flies — ignores plates |
| Crystal Knight | 15 | 8 | 20 | 10 | 0 | 0 | Melee | |
| Minotaur | 18 | 13 | 17 | 8 | 8 | 0 | Melee | |
| Stone Golem | 20 | 7 | 18 | 10 | 0 | 0 | Melee | 20 Strength |
| Warrior Maiden | 10 | 16 | 16 | 15 | 12 | 0 | Melee | |
| Evolved Slime | 14 | 8 | 8 | 6 | 6 | 0 | Melee | |
| Manta Ray | 9 | 10 | 9 | 9 | 7 | 0 | Melee | Flies; hurled weapons or Fireball (CB) |
| Jester | 8 | 12 | 12 | 15 | 10 | 10 | Ranged | Walks *and* throws fireballs; its smoke makes you miss; Hold/Freeze it or burn it down fast (CB) |
| Muskateer | 12 | 16 | 13 | 4 | 3 | 0 | Melee | The War level's troops (CA) |
| Crustacean | 6 | 2 | 0 | 0 | 6 | 6 | Melee | Fight at range (CB) |
| Pheonix | 10 | 21 | 13 | 13 | 10 | 10 | Ranged | Very fast |
| Djinn | 8 | 8 | 10 | 12 | 16 | 0 | Ranged | Floats, throws poison gas; weak in melee — close in or Hold it (CB) |
| Gryphon | 12 | 14 | 16 | 13 | 15 | 0 | Ranged | Flies |
| Creeper | 6 | 10 | 12 | 10 | 5 | 0 | Melee | Poison on contact; immune to projectiles; hit once, back off, repeat (CB) |
| Electric Ball | 7 | 10 | 17 | 14 | 14 | 0 | Ranged | Discharges lightning (CA); weak in melee (CB) |
| Beholder | 11 | 14 | 13 | 14 | 15 | 0 | Ranged | Floats and shoots; close to melee or Hold it (CB) |
| Spartan Warrior | 25 | 25 | 25 | 6 | 7 | 0 | Melee | 25 in STR/AGI/END. Freeze it first, or avoid |

The game spells "Pheonix" and "Muskateer" that way. The Cheatbook's monster list also names vultures, banshees, "electric storms" and "crystal ninjas"; there are no such creature records in the game's data — they are probably other names for the harpy, the electric ball and the crystal knight.

### 7.6 Runes — quick list

Power runes (keep for level 36): **Uraz** (Strength), **Ehwaz** (Agility), **Teiwaz** (Endurance), **Eihwaz** (Accuracy), **Inguz** (Talent). Everything else: see the table in [§4.6](#46-runes).

---

## 8. Tips & strategy

**Survival**
- **Pause (P) whenever you need to think.** Nothing else stops the clock.
- Retreat and rest when hurt: hit points, spell points and Endurance all come back while you stand still (CA).
- Watch your load. Heavy armour and big weapons drain Endurance; an exhausted champion cannot run.
- Carry cures: rubies + Liquify make Algit potions; Algit and Sowelu runes cure poison.

**Combat**
- Fight most melee monsters at range: hurled weapons, crossbows, Fireball. Close in on the shooters (djinn, beholders, electric balls), whose melee is weak (CB).
- Never touch slimes; hit creepers once and step back (CB).
- Hit fleeing monsters in the back with thrown axes, daggers or a thrown shield (CA).
- Hold one dangerous monster; Freeze (or a Nauthiz rune) everything when overwhelmed.
- Disguise makes monsters ignore you — useful for moving blocks under the noses of electric balls (CA).

**Skills**
- Practise every magic school a little on every floor — each school can only gain one level per floor ([§4.4](#44-magic)).
- Use the weapon in your hand; breakage forces variety anyway. Keep backups in two or three classes.
- Drink every Ambrosia; liquify every diamond.

**Puzzles**
- Save before trying an untested lever/plate order.
- Throw an object, not yourself, into an unknown teleporter.
- Keep oddments (driftwood above all) until the end.
- Zap Away fixes a ball or block that has rolled somewhere useless.

**Common mistakes**
- Invoking a power rune, or dropping one — you need all five on level 36.
- Hoarding Thurisaz runes past level 35 — they stop working.
- Saving inside the Intellect level's puzzle section ([§5.6](#56-level-38--intellect)).
- Pressing Alt+A.

---

## 9. Cheats & exploits (no trainer needed)

Tags: **[Verified]** = confirmed by two independent sources or by this repository's own reading of the game's program code; **[Reported]** = one source only.

### 9.1 Built-in cheat codes, debug modes and launch switches

**Developer debug mode, unlocked from the copy-protection screen — [Verified] (BIN; played in DOS v1.01 under DOSBox).** The rune-question code contains a back door. On the start-up question ([§1](#the-copy-protection-question)):

1. Type **O A M K**. The game treats it as a wrong answer and asks again.
2. Then type **H V G O**. The game accepts it, *without* checking the real answer, and passes a debug flag to the game program.

The game then accepts these extra keys during play (BIN, from the game's key handler; each does nothing when the flag is off). *Tried* marks the ones pressed in a running game; the others were only read in the code.

| Key | Effect | Tried |
|---|---|---|
| **H** | +100 hit points (up to maximum) | — |
| **C** | +100 spell points (up to maximum) | — |
| **B** | Adds practice to **all six magic schools** at once (and lifts the one-level-per-floor limit for that press) — repeated presses raise every school | Yes — "…has gained experience in Enchanter magery" |
| **X** | Jump to the next level immediately (works on every level, unlike the Thurisaz rune) | Yes |
| **M** | Show the whole level map (the Magic Map display) | Yes |
| **O** | Acts on the door or gate you are facing — the same routine the Chime of Opening uses | — |
| **F11** | Message: "number of used objects: *n* objects out of 100" | — |
| **F12** | Toggles a developer status line (fatigue and confusion counters, weapon and magic practice counters, memory use, creature and door counts, timer) | Yes |

**If your copy does not wait for an answer to the rune question, you cannot use this.** Some copies in circulation, including the one examined for this guide, have been altered to skip the question (it may flash past), and the back door goes with it. It was tested on a copy with the original question put back: O A M K was refused, H V G O was then accepted without the right answer, and the keys marked above worked. In the altered copy, without the back door, `H`, `B`, `X`, `M` and `F12` did nothing.

Still open: whether the flag survives saving and restoring, and whether other versions (the Amiga one in particular) have it. **No published mention of this debug mode was found anywhere**: a web search for DarkSpyre cheats and debug modes (DOS and Amiga) turned up nothing about the game, and neither the IBM reference card, the CRPG Addict nor Cheatbook mentions it.

**Alt+S — save anywhere, no Raido rune needed — [Verified]** (BIN: holding Alt while pressing S opens the same save screen a Raido rune does, with slots 1–9; CA: "ALT-S saves at any time"; tried for this guide, it opened the nine-slot screen and saved with "Game saved."). If it only repeats "Place your Save Disk…", see [§1](#1-the-game-at-a-glance) for the fix. CA suspected it had been added by whoever cracked his copy, and a reader claimed it was not in the original; but in v1.01 it is part of the game's own compiled key handler (the same code path that, without Alt, shows magic proficiencies), not a patch. It is a hidden key: the boxed IBM reference card leaves it out and states that "You CANNOT save your game in DarkSpyre at any arbitrary time". Whether purists use it is up to you — the design intent is one Raido rune per save.

**Launch switches — [Verified]** (BIN, the loader's own usage text). Type them after `DARKSPYR`, run together:

| Letter | Meaning | Letter | Meaning |
|---|---|---|---|
| `V` | VGA graphics | `V1` | Alternate VGA graphics |
| `E` | EGA graphics | `E1` | Alternate EGA graphics |
| `C` | CGA graphics | `X` | EGA graphics on a VGA machine |
| `T` | Tandy graphics | `I` | IBM internal speaker (one voice) |
| `S` | Sound Blaster / AdLib music | `M` | Tandy three-voice music |

Examples from the program: `DARKSPYR VS` (VGA + Sound Blaster), `DARKSPYR ES`, `DARKSPYR CI`, `DARKSPYR TM`.

**Other hidden keys — [Verified]** (BIN): F9 cycles music/effects/silence, F10 toggles palette cycling (turn it off if colour flicker bothers you), J calibrates a joystick, Alt+Q quits. Holding **Space** during the first three title messages skips the intro — **[Verified]** (M and the IBM reference card).

**Name easter egg — [Verified] that it exists, effect inferred** (BIN): a champion named exactly `paul` gets a fixed set of the three values that are otherwise rolled at random and passed, with the champion's sex and name, to the routine that builds the character's picture — i.e. a fixed appearance. Nothing else about the character changes.

No typed cheat codes are known for this game beyond the above; none are listed by CB or CA.

### 9.2 Gameplay exploits and bugs

| Exploit / bug | Details | Tag |
|---|---|---|
| **Free Raido rune on cancel** | Invoke Raido, then press Esc on the save screen: the rune comes back. Use it to check your save slots without spending a save. | [Verified] (BIN) |
| **Thurisaz skips** | A Gateway rune takes you to the next level — skip any puzzle level you cannot crack, up to level 35. From level 36 on it refuses. | [Verified] (BIN; CB "takes you to the next level") |
| **Free skill levels** | Mannaz = +1 random weapon class; Perth = +1 random magic school, ignoring the once-per-floor limit. | [Verified] (BIN) |
| **Permanent maximum boosts** | Ambrosia (+2d5 HP and SP), Wunjo (+0–9 HP), Berkana (+0–9 SP) are permanent. Liquify every diamond into Ambrosia. | [Verified] (BIN; CA for Ambrosia and diamonds) |
| **Ambrosia overheal** | Drinking Ambrosia can push HP above maximum (up to +50) — drink before a big fight. | [Verified] (BIN) |
| **Super-Freeze** | A Nauthiz rune freezes active monsters roughly three to ten times longer than the Freeze spell. | [Verified] (BIN) |
| **Free Magic Map / long Compass** | Gebo = Magic Map (60 SP saved); Ansuz = a 200-second Compass. | [Verified] (BIN; CB for Gebo) |
| **Dagaz multi-kill** | Dagaz destroys up to the four nearest monsters in range, not just one — save it for groups. | [Verified] (BIN; CB "destroys a monster") |
| **Odin gamble** | 70 % chance of ±1 to a random attribute, 30 % chance of a sex change plus heavy confusion. Save first and reload if it goes wrong. | [Verified] (BIN, CA) |
| **Disguise ("mirage")** | While disguised as a monster, monsters ignore you until you attack. | [Verified] (CB, CA) |
| **Zap Away on balls** | Zap Away also moves rolling balls — roll one past a fireball trap, then zap it where it is needed. | [Verified] (CB, CA reader VK) |
| **Monsters as plate weights** | Trap a wandering monster in a room so it keeps a pressure plate down. | [Reported] (CA) |
| **No respawns** | Monsters never come back, so there is no grinding — but a cleared level is safe to rest on. | [Reported] (CA) |
| **Bug: Intellect-level saves** | Saves made in the Intellect level's lever/door section (and the level after) may reload to a black screen. | [Reported] (CA, who says his walkthrough source reported the same) |
| **Bug: saving right after a gateway** | The Cheatbook warns not to save immediately after walking through a portal. Possibly the same problem. | [Reported] (CB) |
| **Bug: palette change on reload** | Saving, quitting and reloading often changes a level's colours. Cosmetic. | [Reported] (CA) |
| **Dead ends** | A ball rolled the wrong way can jam a level for good — reload. | [Reported] (CA) |

### 9.3 Save and file tricks

- **Save files.** The game keeps up to **nine** saves. They are numbered from zero on disk, so slot 1 is `DS0.DAT` and slot 9 is `DS8.DAT`; `SAVE.DIR` is the directory listing their names (BIN). Copy all of them to a backup folder before risky levels — in particular before level 38 ([§5.6](#56-level-38--intellect)). Restore by copying them back. **[Verified]** (BIN)
- **Rotate slots.** With Alt+S or Raido, never overwrite your only save; keep one slot per stretch of the tower. **[Verified]** (BIN, manual)
- **Emulator snapshots.** DOSBox-X (and virtual-machine snapshots) can save the whole emulator state, which sidesteps the Intellect-level save bug. Vanilla DOSBox 0.74 has no save states. **[Reported]** (CA readers suggested this; it is not a game feature).
- **Re-roll at creation.** With the Assign method the pool is 28d5 (average 84). Restart the generator until you get 84 or more; the Cheatbook says 83+. **[Verified]** (BIN + CB)
- **Fish for a 21 or 22.** Only the Quick method can roll an attribute above 20. **[Verified]** (BIN + M)
- **Pause rather than slow down.** P stops the game completely. **[Verified]** (BIN, M) Lowering DOSBox cycles has not been shown to slow the monsters and mainly makes the screen choppier — untested here.
- **No difficulty settings** exist in the game. **[Verified]** (BIN, M)
- **Copy protection:** answer it from the chart in [§1](#the-copy-protection-question); wrong answers cost nothing. **[Verified]** (BIN)

For direct memory/save editing, see the [DarkSpyre trainer](../DarksypreTrainer/README.md).

---

## 10. Sources

**Confidence legend.** Facts marked **BIN** were read from the DOS v1.01 program and data files by this repository (the game program was unpacked and its code read; nothing in this guide comes from guesswork about the code). **M** is the game's own manual. **CA**, **CB** and Wikipedia are external. In section 9, **[Verified]** means two independent sources or this repository's program-code evidence; **[Reported]** means one source.

**This repository**
- [DarkSpyre trainer README](../DarksypreTrainer/README.md), [reverse-engineering notes](../DarksypreTrainer/docs/ReverseEngineering.md) and the trainer's [earlier strategy guide](../DarksypreTrainer/docs/StrategyGuide.md) — the creature and object tables were decoded from `CR.DAT` and `OBJ.DAT`.
- New for this guide, from the DOS v1.01 program files: the key handlers (including Alt+S, Alt+A, F9, F10, J and the debug keys), the copy-protection rule and its back door, the attribute dice, the hit-point and spell-point formulas, skill practice thresholds and the once-per-floor magic rule, spell costs and difficulty values, every rune's effect, potion effects, and the 39-level structure.

**The game's manual**
- The manual text distributed with the DOS files (`darkspyre.txt`): story, character generator, attributes, weapon classes, armour ratings, rune names, saving with Raido, the key list ("Amiga supplement") and mouse controls.

**External**
- The CRPG Addict, "Game 115: DarkSpyre (1990)", 15 September 2013 — <https://crpgaddict.blogspot.com/2013/09/game-115-darkspyre-1990.html>
- The CRPG Addict, "DarkSpyre: Mannaz Naudiz Sowilo" — <https://crpgaddict.blogspot.com/2013/09/darkspyre-mannaz-naudiz-sowilo.html>
- The CRPG Addict, "DarkSpyre: Mazes and Dead-Ends" — <https://crpgaddict.blogspot.com/2013/09/darkspyre-mazes-and-dead-ends.html>
- The CRPG Addict, "DarkSpyre: White Hot Hatred" — <https://crpgaddict.blogspot.com/2013/09/darkspyre-white-hot-hatred.html>
- Cheatbook-DataBase, *DarkSpyre* walkthrough — <https://www.cheatbook.de/wfiles/darkspyre.htm>
- Wikipedia, "DarkSpyre" — <https://en.wikipedia.org/wiki/DarkSpyre> (developer, credits, release years, sequel)
- *DarkSpyre IBM-PC/100% compatibles Reference Card* (Event Horizon Software), scan at the Museum of Computer Adventure Game History — <https://mocagh.org/miscgame/darkspyre-refcard.pdf>. Added in the second research pass. It is the boxed DOS card: install and start-up letters, the full key list (F8–F10, Alt+Q, Alt+A, Shift+−/plus, J, T, A/W/S, Enter, Esc), keyboard-only pointer mode, mouse use, saving with Raido, and "the disks are not copy-protected".
- Second-pass web search for DarkSpyre cheats and debug modes (DOS and Amiga): nothing about this game came back.

**Not consulted.** MobyGames, GameFAQs and the official cluebook (which a CA reader says exists and gives a step-by-step solution to the Intellect level) were not available when this guide was written; an official solution for the hand-built levels may add detail the sources above lack.

**Corrections to earlier repository material.** The trainer's earlier strategy guide placed the final sequence at "levels 38–50"; the game has exactly 39 levels, with War, Intellect and Magic at 37–39. It also stopped weapon proficiency at Expert (Master is level 10), listed ten runes as having unknown effects (all are decoded above), and gave the hit-point formula as Strength + Endurance + random (it is 1.5 × (Strength + Endurance) + a bonus).
