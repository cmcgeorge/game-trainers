# Wizardry: Proving Grounds of the Mad Overlord — Clue Book & Strategy Guide

*Sir-Tech Software, 1981 (Andrew C. Greenberg & Robert Woodhead; IBM PC conversion first released 1984) · Covers: the IBM PC self-booting release ("Wizardry for the IBM-PC", boot loader dated 1987) run from DOS under DOSBox through Takeo Katoh's WIZDOS loader (`WIZ1.BAT` → `wizdos wiz1.dsk`)*

> **Spoiler levels.** Sections 1–4 are spoiler-light. Section 5 (Walkthrough) and the maps in section 6 are full spoilers.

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

**Where the facts come from.** Three kinds of evidence are used and marked where it matters:

- *(data)* — read directly out of this release's own scenario file (`SCENARIO.DATA` inside `WIZ1.DSK`): the ten maze levels, every special square, the 101 items, the 101 monsters, the experience tables and the encounter tables. The same file was also compared byte-for-byte with the original Apple II scenario disk: the mazes, item statistics, monster statistics and experience tables are identical (only monster picture numbers, Boltac's stock counts and three maze bytes differ), so this is the same Proving Grounds that Apple II players knew.
- *(source)* — rules taken from the Pascal source of the Apple II game as reconstructed by Thomas William Ewers (2014) and published with Eric Labelle's *Proving Grounds v3.x* fix project. The IBM release was evidently built from the same program (its code file has the same segment names: `WIZARDRY`, `COMBAT`, `CASTASPE`, `SWINGASW`, `CUTIL`, `UTILITIE`, `SHOPS`, `SPECIALS`, `CASTLE`, `ROLLER`, `CAMP`, `REWARDS`, `RUNNER`, …), but it is a separate compilation and was not disassembled for this guide, so treat small details as "very probably the same" rather than proven for the IBM build.
- *(community)* — walkthroughs, the Let's Play Archive, the CRPG Addict and the Wizardry Wiki; see [Sources](#10-sources).

---

## 1. The game at a glance

The Mad Overlord Trebor rules the castle. The evil archmage **Werdna** has stolen Trebor's **amulet** and hidden in the ten-level maze beneath the castle. You build a party of up to six adventurers, descend, recover the amulet from Werdna on the bottom level and bring it back to the castle. The first four levels are, as the game eventually admits, Trebor's own *proving grounds*; levels 5–10 are Werdna's territory.

- **Kind of game:** first-person, turn-based, party-based dungeon crawl; nothing happens until you press a key. It is one of the founding computer RPGs and is unforgiving: there is no automap, no saving inside the maze, and the game writes every death to disk.
- **The dungeon:** ten levels, each a 20 × 20 grid *(data)*. Coordinates are counted from the stairs to the castle on level 1: **x = squares east, y = squares north** (that is exactly what the DUMAPIC spell reports). The grid **wraps**: walk off one edge where there is no wall and you come in on the opposite side *(source)*.
- **Win condition:** return to the castle with **Werdna's Amulet** in anyone's pack. Every party member then gets 250,000 experience points and the Overlord's **chevron** (`>`) after his name — and must surrender **all equipment and all gold above 9,999** "to pay for the initiation" *(source)*. Plan for that (see [section 5.12](#512-the-end)).

### Version notes

- **Release:** the IBM PC conversion is listed as an April 1984 "PC booter" release by the Wizardry Wiki. The copy covered here identifies itself in its boot block as "Wizardry for the IBM-PC" with a "System bootstrap v2.0 … (C) 1987 RWI, Inc." loader *(data)*.
- **Same game as the Apple II original:** the scenario data is identical (see above). Text in the IBM build is kept in a compressed resource file, and the code also contains Japanese Kana/Kanji text support (a `KANJIREA` code segment, references to `KANA.KEYMAP` and `KANJI.KRN`) that the English game does not use.
- **Not the 1990s "Ultimate Wizardry Archives" DOS version** (a different build that, for example, removed the famous Bishop bug — see section 9) and **not the 2023–24 Digital Eclipse remake**, which has its own guide-worthy differences.

### Running it today

- The game was a self-booting disk. WIZDOS (Takeo Katoh, "Wizardry OS Emulator for DOS, ver 1.00", 1996–98) boots an image of that disk from DOS. `WIZ1.BAT` contains just `wizdos wiz1.dsk`. Run it inside DOSBox or DOSBox-X. WIZDOS's own banner lists its keys: **Ctrl+Alt** exits to DOS, **Ctrl+Left Shift / Ctrl+Right Shift** select disk 1 / disk 2, and it reminds you that you must own an original Wizardry disk *(data: the WIZDOS banner)*.
- **Your whole game lives in `WIZ1.DSK`.** The roster of 20 characters, Boltac's stock and the maze's one-time events are all stored inside the disk image's `SCENARIO.DATA` *(data)*. Copying `WIZ1.DSK` is therefore a complete save game — see [9.3](#93-save-and-file-tricks).
- The game pauses briefly for disk access on almost every action. Raising DOSBox's `cycles` shortens the waits; the in-game **T)ime** command (in the maze) sets the message delay from 1 to 5000 *(source)*.
- No manual-lookup question is known for this release; nothing in this guide relies on bypassing protection.

---

## 2. Getting started

### 2.1 The town

The castle menu offers *(source)*: **A)dventurer's Inn**, **G)ilgamesh's Tavern**, **B)oltac's Trading Post**, the **Temple of C)ant** and the **E)dge of Town**. From the Edge of Town you can enter the **M)aze** (with a party), go to the **T)raining Grounds**, return to the **C)astle** or **L)eave the game**.

| Place | What it is for |
|---|---|
| Training Grounds | Create characters. Type a name to create, inspect or edit that character; type `*ROSTER` to list the roster (20 slots). For an existing character: **I)nspect**, **D)elete**, **R)eroll** (start the character again), **C)hange class**. |
| Gilgamesh's Tavern | **A)dd** a character to the party (up to 6), **R)emove** one, or **#)** inspect one. Characters still "out" in the maze cannot be added (`** OUT **`). |
| Adventurer's Inn | Rest one character at a time. This is where you **level up** and where spells are restored. |
| Boltac's Trading Post | Buy, sell, identify and uncurse items. |
| Temple of Cant | Cure paralysis and stoning; raise the dead and the ashes — for a fee, and not always successfully. |

### 2.2 Making a character

1. In the Training Grounds, type the new name (up to 15 characters); the game also asks for a password for the character.
2. Choose a **race**, then an **alignment** (Good, Neutral or Evil).
3. The game shows your race's base scores and a pool of **bonus points** to add with `+`/`-` (Return moves to the next score; Esc when the points are used up). No score can go above 18.
4. The classes your scores and alignment qualify for are offered. Pick one, then decide whether to keep the character.

**Race base scores** *(source)*:

| Race | STR | I.Q. | PIE | VIT | AGI | LUK | Racial saving-throw bonus vs. *(source)* |
|---|---|---|---|---|---|---|---|
| Human | 8 | 8 | 5 | 8 | 8 | 9 | poison, paralysis and critical hits from monsters |
| Elf | 7 | 10 | 10 | 6 | 9 | 6 | a save category the original code never uses — no practical benefit |
| Dwarf | 10 | 7 | 10 | 10 | 5 | 6 | breath attacks and gas-bomb traps (the largest racial bonus) |
| Gnome | 7 | 7 | 10 | 8 | 10 | 7 | stoning |
| Hobbit | 5 | 7 | 7 | 6 | 10 | 15 | silence and the anti-mage/anti-priest traps |

**Bonus points** *(source)*: usually 7–10. On each roll there is a 1-in-11 chance of +10 more (so 17–20), and a further 1-in-11 chance on top of that (27–29). Rerolling is free, and the whole game is designed around patiently rolling for a high pool.

**Class requirements** (minimum scores, alignment) *(source)*:

| Class | Requirements | Alignment | Notes |
|---|---|---|---|
| Fighter | STR 11 | any | Best hit points (d10 per level), heavy armour, extra attacks with level. |
| Mage | I.Q. 11 | any | Mage spells from level 1; d4 hit points. Starts knowing HALITO and KATINO. |
| Priest | PIE 11 | Good or Evil | Priest spells from level 1; d8 hit points; can DISPEL undead. Starts knowing DIOS and BADIOS. |
| Thief | AGI 11 | Neutral or Evil | Best at inspecting and disarming chest traps. d6 hit points. |
| Bishop | I.Q. 12, PIE 12 | Good or Evil | Both spell lists (slowly), identifies items; d6 hit points. Starts knowing HALITO and KATINO. |
| Samurai | STR 15, I.Q. 11, PIE 10, VIT 14, AGI 10 | Good or Neutral | Fighter with mage spells from level 4; d8 hit points plus an extra roll. |
| Lord | STR 15, I.Q. 12, PIE 12, VIT 15, AGI 14, LUK 15 | Good only | Fighter with priest spells from level 4; d10 hit points; can DISPEL from level 9. |
| Ninja | **17** in all six scores | Evil only | Critical hits, extra attacks, meant to fight unarmed (in practice good weapons and armour still beat bare hands). (Labelle's fan release lowers the requirement to 15; the original code requires 17.) |

**Alignment rule:** a party may not contain both Good and Evil characters; Neutral characters can join either *(source: the tavern refuses with `** BAD ALIGNMENT **`)*. Because Thieves cannot be Good and Lords must be Good, plan your mix before you roll.

**Starting values** *(source)*: age 18 years plus up to 300 weeks; 90–189 gold; starting hit points by class (Samurai 16, Fighter/Lord 10, Priest 8, Thief/Bishop/Ninja 6, Mage 4, adjusted for Vitality and possibly reduced by up to 19%).

### 2.3 Recommended parties

Only the **first three** party members can **F)ight** in melee, and monsters' melee attacks also land only on the first three; the back three must cast, use items or parry *(source)*.

| Party | Line-up | Why |
|---|---|---|
| **Classic (Good/Neutral)** | Fighter (G), Fighter (N), Fighter or Samurai (G/N) · Thief (N), Priest (G), Mage (G/N) | Three tanks, a trap specialist and one caster of each school. Add a Bishop instead of the second Fighter if you want free identification. |
| **Evil** | Fighter, Fighter, Fighter · Thief, Priest, Mage — all Evil | Same shape; opens the Ninja route later (Thieves Dagger, class change). |
| **Late game** | Samurai/Lord front rank · Priest, Mage, Bishop | Once characters have levels to spare, change classes (section 4.4) to build Lords and Samurai with spells already known. |

Race suggestions: Dwarves for Fighters and Priests (STR/VIT/PIE 10), Elves or Gnomes for casters (I.Q. 10 / PIE 10), a Hobbit Thief (AGI 10, LUK 15), Humans for Fighters who might later become Lords.

### 2.4 The first hour

1. **Shopping.** Gold can be passed between characters with T)rade in camp (camp just inside the maze, then come back up) if one character needs more. Boltac's always stocks *(data)*: Long Sword 25, Short Sword 15, Anointed Mace 30, Anointed Flail 150, Staff 10, Dagger 5, Small Shield 20, Large Shield 40, Robes 15, Leather Armor 50, Chain Mail 90, Breast Plate 200, Plate Mail 750, Helm 100; Dios potions 500, Latumofis potions 300, Badios scrolls 500; and, for later, Leather +1, Chain Mail +1, Breast Plate +1 and Shield +1 at 1,500 each, Staff +2 at 2,500 and Copper Gloves at 6,000. Give the front rank Long Swords, shields and the best body armour you can afford; Mages take a Dagger or Staff and Robes.
2. **Rest first?** New characters start with full spells; you do not need the Inn yet.
3. **Into the maze.** You arrive on level 1 at (0,0) facing north, on the stairs to the castle. Fight near the entrance, open chests carefully (section 4.7), and **go home after every fight or two** at first — the stairs are right there.
4. **Level up at the Inn.** Leveling never happens in the maze. Stay in any room (the free Stables restore spells but not hit points) and the game checks each character for a new level.
5. **Make a map** — or use section 6 of this guide.

---

## 3. Controls

All commands are single keys *(source; the IBM build is presumed to use the same keys)*.

### 3.1 In the maze

| Key | Action |
|---|---|
| **F** or **W** | Forward one square — only through an **open** passage. |
| **K** | **Kick**: forward through a **door or a secret door** (also works on open passages). Use it whenever F)orward bumps (`OUCH!`) into something that should be a door. |
| **L** or **A** | Turn left. |
| **R** or **D** | Turn right. |
| **C** | Camp (party screen; spells, items, equipment). |
| **S** | Status — redraw the party list. |
| **Q** | Quick plot on/off (faster screen updates). |
| **T** | Time — set the message delay (1–5000). |
| **I** | Inspect — search the current *room* for bodies of lost party members, and pick them up. |

### 3.2 In camp

`#` inspects a character. On a character: **E)quip**, **D)rop** an item, **T)rade** (items or gold to another member), **R)ead** spell books, **S)pells** (cast), **U)se** an item, **I)dentify** (Bishops only), **L)eave** *(source)*.

### 3.3 In combat

Each living character gets: **F)ight** (front three only), **S)pell**, **P)arry**, **R)un**, **U)se** an item, and **D)ispel** (Priests; Bishops level 4+; Lords level 9+) *(source)*. After everyone has chosen, Return starts the round or **B)ack** lets you redo the orders.

Spells are cast by **typing the spell name** (e.g. `KATINO`), then choosing the target group or character.

### 3.4 At a chest

**O)pen**, **I)nspect**, **C)alfo**, **D)isarm** (type the trap's name), **L)eave** *(source)*.

---

## 4. How the game works

### 4.1 Hit points and levels

- **Experience** is split evenly among the characters still **OK** at the end of a fight *(source)*.
- **Leveling** happens only at the Inn, one level per stay. If you have enough experience for several levels, stay several times *(source)*.
- **Hit points on leveling** are re-rolled from scratch: one class die per level (Fighter/Lord d10, Priest/Samurai d8, Thief/Bishop/Ninja d6, Mage d4; Samurai get one extra die), each modified by Vitality (3: −2, 4–5: −1, 16: +1, 17: +2, 18: +3, minimum 1). If the new total is not higher than your current maximum, you gain exactly 1 *(source)*.
- **Scores change on leveling.** Each of the six scores has a 75% chance to change. It *drops* by 1 if a random roll of 0–129 is below your age in years (an 18 has a 5-in-6 chance to be spared), otherwise it *rises* by 1 (up to 18). A character whose Vitality falls to 2 this way **dies of old age and is lost** *(source)*. Young characters improve; old ones decay.
- **Experience needed** — see the class tables in [7.4](#74-experience-tables). Beyond level 13 each level costs a fixed amount (289,709 for a Fighter, 529,756 for a Ninja) *(data)*.

### 4.2 Combat

- **To hit** *(source)*: a character hits if a d20 roll (0–19) is at least `21 − monster AC − your hit bonus + (monster AC penalties) − 3 × (monster group number)`, clamped to 1–19 — each point is 5%. Your hit bonus is the class base (Fighter, Priest, Samurai, Lord, Ninja: 2 + level÷3; Mage, Thief, Bishop: level÷5) plus Strength (16/17/18: +1/+2/+3; 5/4/3: −1/−2/−3) plus the weapon's to-hit value. Note the group term: in the original code monsters in the **second, third and fourth groups are easier to hit** than the first — a quirk later "fixed" in the fan release.
- **Attacks per round**: Fighters, Samurai and Lords get 1 + level÷5; Ninjas 2 + level÷5; everyone else 1; maximum 10. A weapon's own "swings" value replaces this when it is higher — which is why magic swords (2–4 swings) are worth so much to low-level characters *(source, data)*.
- **Damage** is the weapon's dice plus Strength above 15. Unarmed damage is 2d2 (Ninja 2d4). **Sleeping** monsters take double damage, and so do monsters of the type a weapon is made for (Dragon Slayer, Were Slayer, Mage Masher) *(source)*.
- **Critical hits** (Ninjas, Lord's Garb wearers in theory, Shuriken): after a damaging hit, a chance of 2 % × level (max 50 %) and then a roll the monster's level can resist; success kills outright *(source)*. Monsters with the "critical" ability can do the same to you.
- **Armour Class** starts at 10 and goes down with armour. A monster hits you if its d20 roll beats `20 − your AC − monster level (+ modifiers)` — again 5 % per point *(source)*.
- **Protection items** ("Pro Undead", Mage Masher, Werdna's Amulet…): monsters of the protected type attack the bearer only half as often *(source, data)*.
- **Sleep and hold** (KATINO, MANIFO) never work on monsters of level 5 or more, and KATINO only works on monster types flagged as sleepable (column *Sleep* in the bestiary) *(source)*.
- **Level drain**: undead such as Shades, Vampires and the Vampire Lord remove levels on a hit, and in the original code they can drain the same character repeatedly in one fight *(source)*. A drained character's experience is reset to just above the minimum for the new level.
- **Breath**: a breathing monster does damage equal to half its current hit points to every party member, halved again on a successful save and for those protected against that element *(source)*.
- **Surprise**: either side can be surprised; in this version spells can be cast in the surprise round *(source)*.

### 4.3 Magic

Spells are grouped into **seven spell levels** for each school; a character has a number of **casts per spell level** (not per spell), restored at the Inn *(source)*. There are 21 mage and 29 priest spells — 50 in all *(data)*.

**When each class gets each spell level** (the character level at which the first cast of that spell level appears) *(source)*:

| Spell level | 1 | 2 | 3 | 4 | 5 | 6 | 7 |
|---|---|---|---|---|---|---|---|
| Mage (mage spells), Priest (priest spells) | 1 | 3 | 5 | 7 | 9 | 11 | 13 |
| Bishop — mage spells | 1 | 5 | 9 | 13 | 17 | 21 | 25 |
| Bishop — priest spells | 4 | 8 | 12 | 16 | 20 | 24 | 28 |
| Samurai — mage spells | 4 | 7 | 10 | 13 | 16 | 19 | 22 |
| Lord — priest spells | 4 | 6 | 8 | 10 | 12 | 14 | 16 |

Casts per spell level grow by one per character level (Mage/Priest: casts of spell level *n* = character level − 2(*n* − 1)), to a maximum of 9, and never fall below the number of spells you know at that level *(source)*.

**Learning spells** happens when you level up: for each spell level you have casts in, each unknown spell is learned with a chance of I.Q. ÷ 30 (mage) or Piety ÷ 30 (priest), and the first spell of a newly opened level is always learned *(source)*. High I.Q./Piety therefore means fuller spell books.

**Out-of-combat rules worth knowing** *(source)*:
- **DUMAPIC** reports facing and position; it does not work on level 10.
- **MALOR** in camp asks for a displacement (east, north, down). It can never take you *to* level 10. Landing outside the 20 × 20 grid of a level loses the whole party forever; going above the surface kills everyone; arriving on the surface anywhere except (0,0) drops the party in the castle moat (each character survives by an Agility roll); exactly (0,0) on the surface is a safe trip home. In combat MALOR moves the party to a random square of the level.
- **MILWA** lights the way for a while; **LOMILWA** lasts until you enter a dark area. **MAPORFIC** lasts until you leave the maze.
- **DI** (dead → 1 HP) and **KADORTO** (dead or ashes → full HP) succeed with a chance of 4 × Vitality % (+1). Success costs a point of Vitality (a character at Vitality 3 is lost instead); failure turns the dead to ashes and ashes to lost.
- **LOKTOFEIT** (combat) returns the party to the castle, but strips all items and all gold above 9,999, and succeeds only 2 × caster level % of the time in the original code.

### 4.4 Class change

In the Training Grounds, **C)hange class** is offered for any class your *current* scores and alignment qualify for *(source)*. The character returns to **level 1 with 0 experience**, his scores are reset to the **race base values**, he ages 5–7 years, keeps all known spells (from the next Inn stay he gets as many casts per spell level as he knows spells of that level), and unequips his non-cursed items. Classic uses: Mage or Priest → Fighter/Samurai/Lord to create spell-casting fighters; Fighter → Lord once scores reach the Lord minimums.

### 4.5 Encounters, rooms and treasure

- Each time a level is loaded, the game seeds up to nine **rooms** (squares flagged as "room" in the maze data) with occupants *(source)*. Entering an occupied room starts a fight whose monsters guard a **treasure chest**; after the fight the room is empty until the level is reloaded.
- **Wandering monsters** can appear on any action with a 1-in-99 chance (and kicking into a room square adds a 1-in-8 chance); they carry less treasure *(source)*.
- Which monsters appear depends on the level's encounter table — [7.3](#73-who-lives-where) lists them *(data)*.
- **Fixed encounters** sit on particular squares (marked `!` on the maps) and fire when you enter them while their room is occupied. Some have a limited number of uses that is written back to the disk *(data, source)*: the level 3 encounter room (5 times) and the level 7 Fire Dragons (4 times, but see 5.8); the level 4 guardians and Werdna have no limit.

### 4.6 Special squares

| Symbol | Square | Effect *(source)* |
|---|---|---|
| U / V | Stairs | "Stairs going up/down — take them (Y/N)?" |
| E | Elevator | "Buttons on the wall marked A through …": each letter is a level. |
| T | Teleporter | Instant, silent move (sometimes to another level). |
| C | Chute | Drops the party to another level. |
| P | Pit | Each character takes damage unless his Agility is at least a roll of 0–24 plus the level number (2d8 on level 2, 3d8 on 3, 6d8 on 6, 7d8 on 7). |
| * | Spinner | Turns the party to a random facing. |
| . | Darkness | "It's very dark here" — magical light goes out. |
| x | Anti-magic | Spells fizzle; the effect lasts until you step onto a square of another special type. |
| # | Solid rock | Never reachable on foot; a teleport into it is fatal. |
| letters | Messages, searches, locks | See the key under each map. |

### 4.7 Chests and traps

Trap types *(source)*: **Poison Needle**, **Gas Bomb**, **Crossbow Bolt**, **Exploding Box**, **Splinters**, **Blades**, **Stunner** (paralyses the opener), **Teleporter** (random square on the level), **Anti-Mage** and **Anti-Priest** (paralyse or stone casters), **Alarm** (brings another fight, whose chest you then get).

| Action | How it works *(source)* |
|---|---|
| **I)nspect** | Each character may look once. Chance to name the trap correctly = Agility % (Thief ×6, Ninja ×4, capped at 95 %). On a miss, the inspector may **set the trap off** (if a d20 roll exceeds his Agility) or is told a random, probably wrong, trap name. |
| **C)alfo** | Priest spell, 95 % accurate, no risk. The best way to identify a trap. |
| **D)isarm** | Type the trap name exactly. Success chance = (level − maze level, + 50 for Thieves and Ninjas) out of 70. A failed attempt either just fails (Agility roll) or sets the trap off. Naming the wrong trap normally sets it off — but see section 9.2 for a loophole. |
| **O)pen** | Opens safely only if there is no trap (or on a tiny level ÷ 1000 chance). |

### 4.8 Town services

| Service | Cost and rules *(source)* |
|---|---|
| **Inn** | Stables free (spells only, no healing), Cots 10 gold per week (+1 HP), Economy rooms 50 (+3), Merchant suites 200 (+7), Royal suites 500 (+10). The character keeps paying weekly until healed or out of money. Resting does **not** age characters in this code. |
| **Temple** | Paralysis 100 × level, Stoning 200 × level, Dead 250 × level, Ashes 500 × level gold (one character pays). Curing paralysis/stoning always works. Raising the **dead** succeeds if a d100 roll (0–99) ≤ 50 + 3 × Vitality — certain at Vitality 17+; failure turns the body to **ashes**. Raising **ashes** succeeds if the roll ≤ 40 + 3 × Vitality; failure means the character is **lost and buried**. Every visit adds 1–52 weeks of age. Lost characters cannot be helped. |
| **Boltac** | Sells at list price. Buys identified items for half price and unidentified ones for 1 gold; refuses cursed items. Identifying costs half the price. **Uncursing costs half the price and destroys the item.** Anything you sell that Boltac does not stock without limit goes on his shelf for others to buy. |
| **Bishops** | Identify in camp: success 10 + 5 × level %, but there is a (35 − 3 × level) % chance per attempt that a cursed item curses the Bishop and is forced into his hands. |

### 4.9 Death, bodies and recovery

- When the **whole party dies** in the maze, every character's gold is halved, each non-cursed item may break (a d21 roll above the owner's Luck destroys it), and the bodies stay where they fell — except that, with a chance of (maze level) in 50, their location is lost *(source)*. A second party can walk to that room and use **I)nspect** in the maze to pick them up (up to a full party of six) *(source)*. KANDI (priest level 5) reports where a character is *(source)*.
- The castle's Temple only accepts characters who are back in town.
- **Poison** costs hit points on roughly one step in four until cured (LATUMOFIS, a Latumofis potion, or the Temple); healing items such as the Ring of Healing work on the same one-step-in-four rhythm *(source)*.

---

## 5. Walkthrough

**Coordinates** are (x east, y north) on the level, exactly as DUMAPIC reports them. **Routes** are written as compass steps: `N3` = three squares north, `E` = one square east; a **lower-case** letter (`n`, `e`, …) means that step goes through a door or secret door, so press **K** (kick) instead of F. A step off the edge of the map wraps to the opposite edge. Routes are the shortest paths computed on the decoded maze data, not play-tested keystroke lists: spinners will change your facing, darkness hides the walls and fights interrupt — re-orient with DUMAPIC or the map. Map letters (`a`, `b`, …) refer to the keys under each map in [section 6](#6-maps).

### 5.1 Overview of the quest

| Step | Where | What you need |
|---|---|---|
| 1 | Level 1 statue rooms | Search the statues for the **Bronze Key** and **Silver Key**. |
| 2 | Level 2 | The keys open the smoke and fog rooms holding the **Statuette of the Frog** and the **Statuette of the Bear**. |
| 3 | Level 3 | Pass through to the stairs down. |
| 4 | Level 4 | The Bear statuette opens the way to the stairs to level 5. Through the level 1 elevator you can instead reach the *Testing Grounds* core, beat the guardians and receive the **Blue Ribbon**, which unlocks the express elevator to levels 4–9. |
| 5 | Levels 5–8 | Gain levels; each has stairs down except level 8. |
| 6 | Level 9 | A chute next to the express elevator drops you to level 10. |
| 7 | Level 10 | Seven guardian rooms linked by teleporters lead to **Werdna**. Kill him and take **Werdna's Amulet**. |
| 8 | Home | Use the Amulet (it casts MALOR) or walk; enter the castle with the Amulet to win. |

The **Gold Key** (level 2) and the **Frog statuette** are red herrings for the main quest: no square in the game checks for the Gold Key, and the Frog only opens the room that holds the Gold Key *(data)*.

### 5.2 Level 1 — the entrance level

*Monsters:* Bubbly Slimes, Orcs, Kobolds, Undead Kobolds, Rogues, Bushwackers *(data)*. You arrive at **(0,0)** facing north on the stairs to the castle.

- **Stairs down** at **(0,10)**: `N8 E8 e N2 W9` — north up the west corridor, east along row 8, kick through the door into the dark north–south strip at (9,8), two north, then west along row 10.
- The long east–west corridor on row 9 contains a **teleporter at (5,9)** (and another at (13,4)); both send you to **(15,4)**, inside the walled statue rooms on the east side (x 12–15, y 2–7). This is the only way in (the statue rooms can be left on foot, but not entered): `N8 E8 e N E10 e E4 E` — the `e` after `E10` kicks through a one-way secret door in the east edge and wraps you to (0,9).
- **e — (13,3):** a bronze statuette of a beast with a chicken's body and a cat's head. Answer **Y** to *Search?* to receive the **Bronze Key**. From (15,4): `S W w`.
- **d — (13,5):** a jewelled statue of a hooded figure before an incense altar. Searching it summons **Murphy's Ghost** — every time *(data)*. From (15,4): `N W w`. See [9.2](#92-gameplay-exploits-and-bugs) for why players fight him hundreds of times.
- **b — (13,18):** a silver boar statue with an elvish warning about ghosts and demons. Search for the **Silver Key**: `N8 E8 e N E2 n N9 e E s`.
- The keys can be taken again whenever you want; the game does not run out of them *(data)*.
- **c — (9,12):** "Corridor out of limits — turn back!" marks the dark strip (x 9–10).
- **a — (9,19):** at the far north end of that strip, a small robed man shouts "Begone, strangers!" and casts *MAPIRO MAHAMA DIROMAT*: the party is sent straight back to the castle *(data)*. Harmless — and a free way home.
- **Elevator — (10,8):** buttons A–D take you to levels 1–4. It is reached from the south through the dark strip; the shortest way is `N8 E8 e N7 E N13`, which walks north off the top edge at x = 10 and comes in at the bottom.

### 5.3 Level 2 — keys, statues and smog

*Monsters:* Zombies, Creeping Crud, Gas Clouds, level-1 Mages, Priests and Ninjas, Creeping Coins, Vorpal Bunnies *(data)*. The stairs from level 1 arrive at **(12,7)**; they also lead back up to (0,10) on level 1.

- **i — (8,7), the bronze smoke:** entering without the **Bronze Key** fills the room with bronze-coloured smoke and pushes the party back out. With the key, carry on to the frog. Route from the stairs: `N W N3 W3 S3 s` to the smoke; on to the frog: `E2 s S E S2 E2 N2 W S`.
- **j — (12,4):** a metal frog in a red and blue cape that comes to life and sings "YEAH!!!!". Search: **Statuette of the Frog**.
- **d — (8,12), the silver fog:** without the **Silver Key**, demonic illusions send the party fleeing. With it: `N W N3 W3 n` to the fog, then `E2 n N2 n W2 n E n` to the bear.
- **a — (9,18):** a bear statuette with the sign "I've got a million of 'em" — search for the **Statuette of the Bear** (and indeed you can take as many as you like).
- **e — (4,11)** and **c — (4,12):** doors nobody can break down unless the party carries the **Bear** (4,11) or the **Frog** (4,12) *(data)*. Behind them is a dark room; **b — (4,16)** is another chicken-and-cat statuette whose search yields the **Gold Key** — which nothing in the game uses.
- **h, g, f — (15,11), (14,11), (13,11):** walking west you pass three placards: "A dungeon's dark…", "When it's not lit…", "Watch out, or you'll…" — and the next square, **(12,11)**, is a **pit** (2d8 to anyone who fails an Agility check).
- **Stairs down** at **(16,15)**, a long walk from the arrival point: `N W N3 n N3 E2 N4 E6 S7 W5 N6 E4 S5 W3 N4 E2 S3 W N`.
- The level 2 **elevator stop (10,8)** opens into its own small area; you can't walk to it from the stairs.

### 5.4 Level 3 — the grid

*Monsters:* Vorpal Bunnies, Capybaras, Giant Toads, Coyotes, level-3 Priests, Samurai and Ninjas (the Ninjas can decapitate), Were Bears, Dragon Flies, Rotting Corpses, Ogres, Huge Spiders, Wererats, Boring Beetles, Gas Dragons, Priestesses, with Shades (level drain) appearing as companions *(data)*. Arrive from level 2 at **(15,11)**.

- The level is a 4 × 4 grid of identical rooms separated by corridors on x = 0, 5, 10, 15 and y = 3, 7, 11, 15, 19 (most room entrances are secret doors).
- **Corridor crossings** hold floor mosaics reading "TURN LEFT", "TURN RIGHT" or "TURN AROUND" (letters a–i), **spinners** at (0,3), (0,19), (10,19), (15,3) and **pits** (3d8) at (0,7), (0,11), (5,11), (5,19), (15,19).
- **Stairs down** at **(1,8)**: `E5 S4 E n` — east off the edge to (0,11), south to (0,7) (both crossings are pits), one east, then kick north into the stairs room.
- **Fixed encounter `!` — (13,17):** a guarded room in the north-east; the fight is drawn from level-5 Mages, level-4 Thieves, Killer Wolves and Spirits and happens at most **five times per disk** *(data)*. From the arrival: `N8 W s S W`.
- **Elevator (10,8):** `W4 w s W2 S E2 S` from the arrival.

### 5.5 Level 4 — the Testing Grounds

*Monsters:* level-3 Ninjas through Minor Daimyos — Ogres, Gas Dragons, Werewolves, Shades, Gargoyles, Attack Dogs, Dragon Puppies, Swordsmen, Bishops *(data)*.

Level 4 is two separate areas.

**The outer area (stairs from level 3, arriving at (10,18)).**
- **e — (17,12):** a sliding wall with a bear's image forces the party back unless someone carries the **Statuette of the Bear**.
- **Stairs down** at **(17,7)**: `E7 S5 s S4 e2 s3 w W n2` (the `s` after `S5` is the bear wall). The stairs lead to (0,0) on level 5.

**The core (reach it with the level 1–4 elevator, which stops at (10,8)).**
1. From the elevator go north through two doors: `n2 N4`. **d — (10,14):** "Testing Grounds Control Center — strictly off-limits — do not enter".
2. One more `n` to **b — (10,15):** bells ring and the guardians turn out; the party "is in big trouble". Stepping here arms the guardian squares around it *(data)*.
3. `E2` to **c — (12,15)** "Monster Allocation Center". (The door on the other side, **a — (8,15)**, is signed "Treasure Repository".)
4. `s S2 W` through the allocation center: the squares marked `!` (x 11–12, y 12–14) hold the **guardians**: level-7 Fighters, level-7 Mages, High Priests and a High Ninja *(data)*. They are in place whenever the level is loaded, and the alarm at (10,15) calls them back after you have beaten them, so this fight can be repeated *(source, data)*.
5. `s` to **f — (11,11):** a 10 × 10 control room full of smashed scrying glasses; a panel slams shut behind you and the far door glows orange.
6. `s` to **g — (11,10):** the door vanishes behind you and Trebor's voice congratulates his "loyal and worthy subjects", tells you about the amulet stolen by the wizard in the dungeon below — and gives you the **Blue Ribbon**, which "may be used to access the level transporter on this floor" *(data)*.
7. Leave west through the one-way door (`w`) to (10,10) and go south past the elevator (press Return to ignore its buttons): `s2 S6` to **h — (10,2)** "Private elevator — authorized users only". Then `s2`: **i — (10,1)** turns away anyone without the Blue Ribbon (the party passes out and wakes up outside the door), and the next square is the **express elevator (10,0)**: buttons A–F = levels **4 to 9**.

You do **not** strictly need the Blue Ribbon: the Bear statuette opens the stairs to level 5, and the express elevator's buttons themselves do not check for the ribbon — only the square in front of its level 4 door does. Any party that walks down to level 5 can ride the express elevator from there *(data; route analysis)*.

### 5.6 Level 5

*Monsters:* mostly Swordsmen to Minor Daimyos (Gargoyles, Grave Mists, Werewolves, Shades, Bishops); roughly one group in three is tougher (level-5 Mages, Spirits, Weretigers, Medusalizards, level-6 Ninjas…), and a few are tougher still, up to Lesser Demons and Chimeras *(data)*. Arrive by stairs at **(0,0)** (stairs up to level 4 (17,7)) or by elevator at **(10,0)**.

- **Stairs down** at **(8,8)**: from the stairs `e2 n e S E e E4 N5 n N2 w` (the first two `e` are a secret door and a door); from the elevator `W N5 n N2 w`.
- An **anti-magic area** (`x`) fills the block x 10–16, y 7–12; a dark corridor runs along row 13 and up column 5; a spinner sits at (5,5).
- Walking from the stairs to the elevator: `e2 n e S E e E5`.

### 5.7 Level 6

*Monsters:* level-5 Mages through Bleebs; Lifestealers and Nightstalkers drain levels, Medusalizards stone, Gaze Hounds paralyse, Murphy's Ghosts wander *(data)*. Arrive at **(8,8)** (stairs up to level 5 at the same square).

- **Stairs down** at **(9,18)**, between two **pits** (6d8) at (8,18) and (10,18): `E6 e E e E2 N10 e N E9 s`. They lead to (0,19) on level 7.
- Spinners at (12,11) and (13,4). Elevator at (10,0): `S6 s E S e`.

### 5.8 Level 7

*Monsters:* Weretigers through Master Thieves, including Fire Giants, Gorgons, Lesser Demons, level-8 Ninjas, Murphy's Ghosts and the occasional Fire Dragon group *(data)*. Arrive at **(0,19)**; those stairs climb to (8,8) on level 6 (itself a stairs square to level 5).

- **Stairs down** at **(11,8)**: `N e N5 E4 n2 e2 N e2 E e`. They lead to (0,0) on level 8 — and there are no stairs back up from level 8.
- **Fixed encounter `!` — (2,9): Fire Dragons**, with four uses recorded in the maze data, in a small lair behind secret doors in the west (from the stairs `N e N5 E4 n2 N3 n W w3 s2 e`). Three nearby squares carry the unused messages "It's getting warm…", "…really hot!", "…almost too hot to bear!" (switched off in the data). By the original code's rules a fixed encounter only fires on a square belonging to an occupied *room*, and (2,9) is not a room square, so this lair may never actually produce its dragons — untested *(data, source)*.
- **Teleporters:** (8,11) → (19,0), (6,13) → (13,6), (7,19) → (19,12). **Pits** (7d8) at (8,8) and (13,13). Anti-magic at (5,7). Darkness at x 2–3, y 16–17. Elevator at (10,0).

### 5.9 Level 8 — out of stairs

*Monsters:* Master Thieves through Dragon Zombies: Vampires, Greater Demons, Poison Giants, Hatamoto, High Wizards *(data)*. The stairs from level 7 deposit you at **(0,0)** inside a room where **every square is a spinner** (x 0–7, y 0–1 and y 15–19 form one big wrapped room).

- There are **no stairs** on this level. The way on is the **express elevator at (10,0)**: `N E7 n E n N n N16 E S6 E N5` (the long legs wrap over the top and bottom edges). Two of the `n` steps are one-way passages.
- **Teleporters:** (11,5) → (3,18), (6,0) → (5,5), (11,15) → (14,19). Two dark rooms in the east (x 11–16).
- **Never teleport into the east strip (x 17–19):** it is solid rock *(data)*.

### 5.10 Level 9 and the chute

*Monsters:* Master Thieves through Maelifics — Raver Lords, the High Master, Flacks, Arch Mages, Vampires, Dragon Zombies *(data)*.

- **229 of the 400 squares** on this level are teleporters that dump the party back on **level 1 at (0,5)** *(data)*. The marked `T` area surrounds the few real corridors.
- From the **express elevator (10,0)**: `n w W N` — kick north to (10,1), kick west to (9,1), west to (8,1), north onto **(8,2)**: *A chute!* The party tumbles to **level 10 (0,0)**. This chute is the only way into level 10: MALOR refuses to take you there *(data; source)*.

### 5.11 Level 10 — Werdna's lair

*Monsters (guardian rooms):* Fire Giants, Gorgons, level-8 Bishops and Fighters, level-10 Mages, Master Ninjas, Will o' Wisps, Bleebs, Frost Giants, Fire Dragons, High Priests and Wizards, Hatamoto, Vampires, Greater Demons, Poison Giants, Dragon Zombies, Raver Lords, the High Master, Flacks, Arch Mages, Maelifics *(data)*. DUMAPIC does not work here *(source)*.

- **c — (0,0):** a gold plaque: you are trespassing on the property of the arch-mage Werdna, who cannot be defeated, "so sure am I of this that I give you this clue: CONTRA-DEXTRA AVENUE" — *against the right*. It means it: the teleporter one step east at **(1,0)** (and the one at (19,0)) throws you out to the **castle**, and in each later section the teleporter on the right sends you back to (0,0) *(data)*.
- The level is seven corridor-and-room sections linked by teleporters. The guardian rooms are the "room" squares at x 0–2/y 8–10, x 0–1/y 17–19, x 9–11/y 10–12, x 9–11/y 18–19, x 14–16/y 9–11, x 18–19/y 13–15 and Werdna's room at x 17–19/y 1–3 *(data)*.
- **Route** (each line ends on a teleporter and shows where it sends you):

| From | Steps | Teleporter → arrival |
|---|---|---|
| (0,0) | `N3 E4 N3 W3 N n N2 W` | (0,10) → (2,14) |
| (2,14) | `E3 S2 W5 N4 E2 N2 w W N` | (0,19) → (4,19) |
| (4,19) | `E3 S2 W3 S E6 N n N` | (10,19) → (14,17) |
| (14,17) | `N E2 S3 W3 S W4 S s E S` | (10,11) → (5,10) |
| (5,10) | `S2 E2 S2 E2 N2 E4 N4 E2 N E2 e E` | (19,13) → (18,9) |
| (18,9) | `S3 W2 N3 n N W W` | (14,11) → (12,5) |
| (12,5) | `S2 W5 S2 E8 N3 E2 s` | Werdna's door, (17,3) |

  Teleporters that return you to (0,0) sit at (1,19), (2,8), (8,12), (10,0), (11,18), (17,10) and (18,12) — mostly just to the right of where you arrive *(data)*.
- **a — (3,14):** after the first guardians: "One group of guardians ye have beaten, but many more await ye! Turn back while you still can, mortals!"
- **b — (17,4):** "Lair of the evil wizard Werdna" — the wizard is **in** *(data, Apple text)*.
- **`!` — (17,3): Werdna**, with a **Vampire Lord** and 1–4 **Vampires** *(data)*. His room is re-occupied every time level 10 is loaded, so he can be fought again on later visits *(source)*.

**The fight** *(data, source)*: Werdna is a level-10 mage with 30–120 hit points, AC −7, 70 % magic resistance, resistance to fire and cold, mage and priest spells up to level 7 (TILTOWAIT, MALIKTO, MADALTO…), two 8d5 attacks that can stone, poison, paralyse, critically hit and **drain four levels**, and regenerates 5 hit points a round. The Vampire Lord (AC −5, 20d8 HP, drains 4) and the Vampires (drain 2) are undead.

- Go in at full strength, ideally character level 13+ with MAPORFIC and BAMATU/MASOPIC up.
- Open with **TILTOWAIT** and **MALIKTO** (they hit every group) and **LORTO**; let a Priest or high Bishop **DISPEL** and a Mage **ZILWAN** the vampires; fighters concentrate on Werdna.
- Equipment from the item data that pays off here: the **Mage Masher** doubles damage against mages and gives protection from them (Werdna is a mage-class monster); a **Ring Pro Undead** halves how often the vampires attack its wearer.
- **Empty an inventory slot on everyone** before the fight: in the original code the treasure item goes to a random party member and is simply lost if that character's pack is full — which can mean no amulet *(source; Labelle bug list #035)*.
- If Werdna's group greets you as *friendly*, choose **F)ight**; leaving in peace forfeits the amulet (see 9.2).

### 5.12 The end

**Werdna's Amulet** gives AC −10, regenerates 5 HP, protects against every monster type and resists everything *(data)* — but it is Evil-aligned and cursed, so a non-Evil wearer gets none of that, only the off-alignment penalty, and cannot take it off again *(source)*. Its **U)se** power casts **MALOR** and never wears out; like every non-consumable item it must be **equipped** before it can be used *(data, source)*:

- From Werdna's room (17,3) on level 10, enter **17 west, 3 south, 10 up** to arrive at (0,0) on the surface — the castle. Any other surface square lands you in the moat (section 4.3).
- Or teleport to a nearby level and walk/ride home.

When the party reaches the castle with the amulet: *"You have completed your quest… a boon of 250,000 experience points each… initiated into the Overlord's honor guard… entitled to wear the chevron (>)… however, you must give up all your equipment and most of your money"* — every member loses **all items** and all gold above 9,999 *(source)*. If you want to keep playing with your equipment, the only real defence is a backup of `WIZ1.DSK` made before walking into the castle (section 9.3). You can beat Werdna and earn the chevron again on later runs *(data: the Werdna square has no use limit)*.

---

## 6. Maps

**Provenance.** These ten maps were decoded for this guide directly from the maze records in `SCENARIO.DATA` inside this release's `WIZ1.DSK` (one 894-byte record per level: four wall arrays, the room flags, the special-square index and the special-square table). The decode checks out three ways: every wall agrees when seen from its two sides except a few deliberate one-way walls; every landmark coordinate the Wizardry Wiki lists for levels 1–4 lands on the matching special square; and the records are byte-for-byte the same as on the original Apple II scenario disk. Message texts quoted in the keys come from that Apple disk's message file (the IBM release keeps its text compressed). *(data)*

The SVG maps that the trainer's cluebook generator produces for this game are **not** used: they are placeholder layouts typed into the generator by hand, and they do not match the game (for example they put level 1's entrance at (10,1) and its stairs down at (3,17); the real squares are (0,0) and (0,10)).

**Legend**

```
+---+       wall                     |   wall
+-D-+       door (use K to pass)     D   door
+-S-+       secret door (K)          S   secret door
+ ^ +/+ v + one-way: passable only   > <  one-way: passable only
            in the arrow's direction       in the arrow's direction
U  stairs up         V  stairs down          E  elevator
T  teleporter        C  chute                P  pit
*  spinner           .  darkness             x  anti-magic
#  solid rock        !  fixed encounter      a, b, c...  see the key below the map
```

North is at the top; x runs 0–19 west to east along the top and bottom, y runs 0–19 south to north down the sides. A gap in the outer border means the passage **wraps** to the opposite edge (the same edge is drawn at the top and the bottom, and at the left and the right).

### 6.1 Level 1

Entrance level. Stairs up at (0,0), stairs down at (0,10), elevator (levels 1–4) at (10,8).

```
     0   1   2   3   4   5   6   7   8   9   10  11  12  13  14  15  16  17  18  19
    +---+ ^ +---+---+---+---+---+---+---+---+   +---+---+---+---+---+---+---+---+---+
 19 |       |   |   >   |   >           | a D . |   D       D       D       |   |   | 19
    +---+---+-D-+---+-D-+---+   +   +   +---+   +   +-S-+-S-+---+---+   +   +-S-+-S-+
 18 |       S               D           | .   . |   |   | b |       |       |       | 18
    +-D-+---+-D-+   +---+---+   +   +   +   +   +   +---+---+---+-S-+---+---+   +   +
 17 |   <   |   |   <       |           | .   . |   <   |   D       D       D       | 17
    +---+---+---+   +---+---+---+---+-S-+   +   +   +   +   +---+---+---+---+---+---+
 16 |           |   |           <   |   | . | . |   |   |   <       |       |       | 16
    +   +   +   +-D-+   +   +   +   +   +---+   +   +   +   +   +---+---+-D-+   +   +
 15 |           D   D           |   |   | .   . |   |   |   |   |   D       D       | 15
    +   +   +   +-D-+   +   +   +   +   +   +   +   +   +   +   +   +---+---+-S-+-S-+
 14 |           |   |           |   |   | .   . |   |   |   |   |   <       |   |   | 14
    +---+---+---+   + ^ +---+---+   +   +   +   +   +   +   +   +   +---+---+---+---+
 13 |   >           |   |   |       |   | .   . |   |   |   |   |   |       D       | 13
    +---+-D-+---+   +---+   +---+---+   +   +---+   +   +   +   +   +-D-+-D-+   +   +
 12 |           |       D   D       |   | c     |   |   |   |   |   |   |   |       | 12
    +   +   +   +   +   +   +   +   +-D-+   +   +   +   +   +   +   +   +   +-S-+-S-+
 11 |           |       |   |       |   |       |   |   |   |   |   |   |   |   |   | 11
    +---+---+---+---+---+-D-+---+---+---+   +   +   +   +   +   +   +---+   +---+ ^ +
 10 | V                                         |   |   |   |   |   |   >   |       | 10
    +---+---+---+---+---+---+---+---+---+   +   +-D-+---+-D-+---+-D-+---+-D-+---+---+
  9 >                     T             |                                           > 9
    +---+---+---+---+---+---+---+---+---+   +---+---+---+---+---+---+---+---+---+---+
  8 |                                   D   | E |                                   | 8
    +   +---+---+   +---+---+   +---+---+---+   +   +---+---+---+---+   +---+---+---+
  7 |   |       |   |       |   |       | .   . |   |   >   <       |   |           | 7
    +   +   +   +   +   +---+-D-+---+   +   +   +   + ^ + v +---+   +   +   +---+   +
  6 |   |       |   |   |           |   | .   . |   |   |   >   |   |   |   |   |   | 6
    +   +   +   +   +   +   +   +   +   +   +   +   + ^ +---+-D-+-D-+   +   +   +   +
  5 |   |       |   |   |           |   | .   . |   |   | d D       |   |   |   |   | 5
    +   +   +   +   +   +---+---+---+   +   +   +   + ^ +---+   +   +   +   +   +   +
  4 |   |       |   |                   | .   . |   |   | T D       <   |   |   |   | 4
    +   +   +---+-D-+---+   +   +   +   +   +   +   + ^ +---+   +   +   +   +   +   +
  3 |   |   |           |               | .   . |   |   | e D       |   |   |   |   | 3
    +   +   +   +   +   +   +---+---+---+   +   +   + ^ +---+ v +-D-+---+   +   +   +
  2 |   |   |           |   |           | .   . |   |   <   <   <   D       |   |   | 2
    +   +   +---+---+---+   +   +   +   +   +   +   +---+---+---+---+---+---+   +   +
  1 |   |                   |           | .   . |                               |   | 1
    +   +---+---+---+---+ v +---+-D-+---+   +   +---+---+---+---+---+---+---+---+ v +
  0 | U                                 | .   . < .   .   .   .   .   .   .   .   . | 0
    +---+ ^ +---+---+---+---+---+---+---+---+   +---+---+---+---+---+---+---+---+---+
     0   1   2   3   4   5   6   7   8   9   10  11  12  13  14  15  16  17  18  19
```

| Key | Square | What happens |
|---|---|---|
| `a` | (9,19) | A robed man shouts "Begone, strangers!" and casts *MAPIRO MAHAMA DIROMAT*: the party is sent back to the castle. |
| `b` | (13,18) | Silver statue of a boar with tusks; elvish graffiti warns of ghosts and demons. Search: **Silver Key**. |
| `c` | (9,12) | "\*\*\* Corridor out of limits \*\*\* Turn back!" |
| `d` | (13,5) | Jewelled statue of a hooded humanoid above an altar of burning incense. Search: fight **Murphy's Ghost** (repeatable). |
| `e` | (13,3) | Bronze statuette of a beast with a chicken's body and a cat's head, on an onyx pedestal. Search: **Bronze Key**. |
| `T` | (5,9), (13,4) | Teleport to (15,4) — the way into the statue rooms. |

### 6.2 Level 2

Stairs up at (12,7), stairs down at (16,15), elevator at (10,8) (separate area), pit at (12,11).

```
     0   1   2   3   4   5   6   7   8   9   10  11  12  13  14  15  16  17  18  19
    +---+---+---+---+---+---+---+---+---+---+---+---+---+---+---+---+ v +---+---+---+
 19 |                                                   |                           | 19
    +   +   +   +   +   +   +   +   +   +---+---+---+   +   +---+---+---+---+---+   +
 18 |                                   | a |   |   |   |   |                   |   | 18
    +   +   +---+---+---+---+---+   +---+-D-+-D-+-D-+---+   +   +---+---+---+   +   +
 17 |       | .   .   .   .   . |   |       |   |       |   |   |           |   |   | 17
    +   +   +   +   +---+   +   +   +-D-+---+-D-+---+-D-+   +   +   +---+   +   +   +
 16 |       | . | . | b | . | . |   |                   |   |   |   |   >   |   |   | 16
    +   +   +   +   +-D-+   +   +   +---+---+-D-+---+---+   +   +   +---+   +   +   +
 15 |       | . | . | . | . | . |           |   |           |   |   | V |   |   |   | 15
    +   +   +   +   +   +   +   +   +   +   +   +   +---+---+   +   +   +   +   +   +
 14 |       | . | .   .   . | . |           |   |   |   |   D   |   |       |   |   | 14
    +   +   +   +---+---+---+   +   +   +   +   +   +   +---+   +   +---+---+   +   +
 13 |       > .   .   .   .   . |           |   |   |       |   |               |   | 13
    +   +   +---+---+-D-+---+---+   +---+---+-D-+   +   +   +   +---+---+---+---+   +
 12 |               | c |           | d         |   |       >                       | 12
    +   +   +   +   +-D-+   +   +   +-D-+---+---+-D-+---+---+---+---+---+---+---+---+
 11 |               | e |           |               | P   f   g   h                 | 11
    +---+---+---+---+-D-+---+ v +---+   +---+---+   +---+---+---+---+   +---+ ^ +---+
 10                                 D   |   D   |   |               >   |       |     10
    +---+---+---+---+   +---+ ^ +---+   +---+   +   +   +   +   +   +   +---+---+   +
  9 |       |       |   |           |   |   D   |   |               |   |       |   | 9
    +   +---+   +   +   +   +   +   +   +---+-D-+   +---+   +   +   +   +   +   +   +
  8 |   |   D       |   |           |       | E |       |           |   D       |   | 8
    +   +   +---+-D-+   +   +   +   +-D-+---+---+   +   +   +   +   +   +---+---+   +
  7 |   |   |       |   |           | i         |     U |           |   |       D   | 7
    +   +   +   +---+   +   +   +   +---+---+-D-+ ^ +---+   +   +   +   +   +   +   +
  6 |   |   |           |                   |   |                   |   |       |   | 6
    +   +   +---+---+   +   +   +---+---+---+   +---+---+---+   +   +   +---+---+   +
  5 |   >   |       D   |       |       |           |       |       |   |       |   | 5
    +   +   +   +---+-D-+---+   +   +   +   +   +   +   +   +   +   +   +   +   +   +
  4 |   |   |   |   |       |   |   |   |           | j |   |       |   D       |   | 4
    +---+-D-+   +   +   +   +   +   +---+   +   +   +---+   +   +   +   +---+---+   +
  3         |   |   |       |   |                           |       |   |       D     3
    +   +   +   +   +---+---+   +   +---+---+-D-+---+---+   +---+---+   +   +   +   +
  2         |   <               |   |   |           |   |   |       |   |       |     2
    + ^ +---+   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +---+---+   +
  1 |       |   |               |       |           |       |       |   |       S   | 1
    +   +   +   +---+---+---+---+---+---+---+---+---+---+---+   +   +   +   +   +   +
  0 |       |                                               D       |   S       |   | 0
    +---+---+---+---+---+---+---+---+---+---+---+---+---+---+---+---+ v +---+---+---+
     0   1   2   3   4   5   6   7   8   9   10  11  12  13  14  15  16  17  18  19
```

| Key | Square | What happens |
|---|---|---|
| `a` | (9,18) | Bear statuette: "I've got a million of 'em". Search: **Statuette of the Bear**. |
| `b` | (4,16) | Bronze chicken-and-cat statuette. Search: **Gold Key** (not used anywhere). |
| `c` | (4,12) | Door that "nobody in the party can break down" without the **Statuette of the Frog**. |
| `d` | (8,12) | Silvery fog and visions of demons drive you back unless you carry the **Silver Key**. |
| `e` | (4,11) | Door that needs the **Statuette of the Bear**. |
| `f` | (13,11) | Placard: "Watch out, or you'll…" (the pit is next). |
| `g` | (14,11) | Placard: "When it's not lit…" |
| `h` | (15,11) | Placard: "A dungeon's dark…" |
| `i` | (8,7) | Bronze smoke compels the party to leave unless it carries the **Bronze Key**. |
| `j` | (12,4) | Metal frog in a red and blue cape that sings "YEAH!!!!". Search: **Statuette of the Frog**. |

### 6.3 Level 3

Stairs up at (15,11), stairs down at (1,8), elevator at (10,8). Pits (3d8) and spinners at corridor crossings.

```
     0   1   2   3   4   5   6   7   8   9   10  11  12  13  14  15  16  17  18  19
    +   +-S-+---+---+---+   +-S-+---+---+---+   +-S-+---+---+---+   +-S-+---+---+---+
 19   *                   P                   *                   P                   19
    +   +---+---+---+-S-+   +---+---+---+-S-+   +---+---+---+-S-+   +---+---+---+-S-+
 18 |   |       |       |   |       |       |   |       |       |   |       |       | 18
    +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +
 17 |   |       D       |   |       D       |   |       D !     |   |       D       | 17
    +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +
 16 |   |       |       |   |       |       |   |       |       |   |       |       | 16
    +   +-S-+---+---+---+   +-S-+---+---+---+   +-S-+---+---+---+   +-S-+---+---+---+
 15   a                   b                   c                   d                   15
    +   +---+---+---+-S-+   +---+---+---+---+---+---+---+---+-S-+   +---+---+---+-S-+
 14 |   |       |       |   |                   |       |       |   |       |       | 14
    +   +   +   +   +   +   +---+---+ v +---+---+   +   +   +   +   +   +   +   +   +
 13 |   |       D       |   |           |   D   |       D       |   |       D       | 13
    +   +   +   +   +   +   +   +---+-D-+   +   +   +   +   +   +   +   +   +   +   +
 12 |   |       |       |   |   |   S       |   |       |       |   |       |       | 12
    +   +-S-+---+---+---+   +   +---+---+---+   +-S-+---+---+---+   +-S-+---+---+---+
 11   P                   P |   |   D   D   |   <                 U                   11
    +   +---+---+---+-S-+   +   +   +---+ ^ + v +---+---+---+-S-+   +---+---+---+-S-+
 10 |   |   >   |       |   |   |   |           |       |       |   |       |       | 10
    +   + ^ + v +   +   +   +   +   +   +---+---+   +   +   +   +   +   +   +   +   +
  9 |   |   <   D       |   |       |           |       D       |   |       D       | 9
    +   +---+-D-+   +   +   +---+---+---+---+   +   +   +   +   +   +   +   +   +   +
  8 |   | V |   |       |   |               > E |       |       |   |       |       | 8
    +   +-S-+ v +---+---+   +---+---+---+---+---+---+---+---+---+   +-S-+---+---+---+
  7   P                   e                   f                   g                   7
    +   +---+---+---+-S-+   +---+---+---+-S-+   +---+---+---+-S-+   +---+---+---+-S-+
  6 |   |       |       |   |       |       |   |       |       |   |       |       | 6
    +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +
  5 |   |       D       |   |       D       |   |       D       |   |       D       | 5
    +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +
  4 |   |       |       |   |       |       |   |       |       |   |       |       | 4
    +   +-S-+---+---+---+   +-S-+---+---+---+   +-S-+---+---+---+   +-S-+---+---+---+
  3   *                   h                   i                   *                   3
    +   +---+---+---+-S-+   +---+---+---+-S-+   +---+---+---+-S-+   +---+---+---+-S-+
  2 |   |       |       |   |       |       |   |       |       |   |       |       | 2
    +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +
  1 |   |       D       |   |       D       |   |       D       |   |       D       | 1
    +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +
  0 |   |       |       |   |       |       |   |       |       |   |       |       | 0
    +   +-S-+---+---+---+   +-S-+---+---+---+   +-S-+---+---+---+   +-S-+---+---+---+
     0   1   2   3   4   5   6   7   8   9   10  11  12  13  14  15  16  17  18  19
```

| Key | Square | What happens |
|---|---|---|
| `a` | (0,15) | Floor mosaic: "TURN LEFT." |
| `b` | (5,15) | "TURN RIGHT." |
| `c` | (10,15) | "TURN AROUND." |
| `d` | (15,15) | "TURN AROUND." |
| `e` | (5,7) | "TURN RIGHT." |
| `f` | (10,7) | "TURN LEFT." |
| `g` | (15,7) | "TURN LEFT." |
| `h` | (5,3) | "TURN AROUND." |
| `i` | (10,3) | "TURN RIGHT." |
| `!` | (13,17) | Fixed encounter (5 uses): level-5 Mages, level-4 Thieves, Killer Wolves or Spirits. |

### 6.4 Level 4

Outer area: stairs up at (10,18), stairs down at (17,7). Core: elevators at (10,8) (levels 1–4) and (10,0) (express, levels 4–9).

```
     0   1   2   3   4   5   6   7   8   9   10  11  12  13  14  15  16  17  18  19
    +   +   +   +   +   +   +   +   +   +   +---+   +   +   +   +   +   +   +   +   +
 19                                                                                   19
    +   +   +   +---+---+---+---+---+---+---+---+---+---+---+---+---+---+---+   +   +
 18             |                             U                             |         18
    +   +   +   +   +---+---+---+---+---+---+---+---+---+---+---+---+---+   +   +   +
 17             |   |   D   D   D   |                                   |   |         17
    +   +   +   +   +-D-+---+ ^ +-D-+---+   +---+   +   +   +   +   +   +   +   +   +
 16             |   |   |       |   |   |   |   |                       |   |         16
    +   +   +   +   +-D-+   +   +-D-+-D-+ v +-D-+---+---+   +   +   +   +   +   +   +
 15             |   |   |       |   | a       b       c |               |   |         15
    +   +   +   +   +-D-+   +   +-D-+---+---+-D-+---+-D-+   +   +   +   +   +   +   +
 14             |   |   |       |   |       | d | !   ! |               |   |         14
    +   +   +   +   +-D-+---+---+-D-+   +   +   +   +   +---+   +   +   +   +   +   +
 13             |                   |       |   | !   ! D   |           |   |         13
    +   +   +   +   +---+---+---+ ^ +   +   +   +   +   +---+   +   +   +-D-+   +   +
 12             |   |                       |   | !   ! |               | e |         12
    +   +   +   +   +   +   +   +   +   +   +   + v +---+   +   +   +   +   +   +   +
 11             |   |                       |   | f |                   |   |         11
    +   +   +   +-D-+   +   +   +   +   +   +   + v +   +   +   +   +   +   +   +   +
 10             |   |                       |   < g |                   |   |         10
    +   +   +   +   +   +   +   +   +   +   +-D-+---+   +   +   +   +   +   +   +   +
  9             |   |                       |   |                       |   |         9
    +   +   +   +   +   +   +   +   +   +   +-D-+---+---+---+---+---+---+   +---+---+
  8 |           |   |                       | E |   D   D   D   D   D   D   D   D   | 8
    +   +   +   +   +   +   +   +   +   +   +   +-D-+---+---+---+---+ ^ +---+---+-D-+
  7 |           |   |                       |   |   |                   | V |   >   | 7
    +   +---+---+---+---+---+   +   +   +   +   +-D-+   +   +   +   +   +-S-+   +-D-+
  6 |   |   D   D   D   D   |               |   |   |                   |   |   |   | 6
    +   +-D-+---+---+---+-D-+   +   +   +   +   +-D-+---+---+---+---+---+-S-+---+-D-+
  5 |   |   |           |   |               |   |   S                           S   | 5
    +   +-D-+   +   +   +-D-+   +   +   +   +   +-D-+---+---+---+---+---+---+---+-D-+
  4 |   |   |           |   |               |   |   |                           |   | 4
    +   +-D-+   +   +   +-D-+   +   +   +   +   +-D-+   +   +   +   +   +   +   +-D-+
  3 |   |   |           |   |               |   |   |                           |   | 3
    +   +-D-+---+ v +---+-D-+   +   +   +   +   +-D-+---+---+---+---+ v +---+---+-D-+
  2 |   |   D   D   D   D   |               | h |   D   D   D   D   D   D   D   D   | 2
    +   +---+---+---+---+---+   +   +   +   +-D-+---+---+---+---+---+---+---+---+---+
  1                                         | i |                                     1
    +   +   +   +   +   +   +   +   +   +   +-D-+   +   +   +   +   +   +   +   +   +
  0                                         | E |                                     0
    +   +   +   +   +   +   +   +   +   +   +---+   +   +   +   +   +   +   +   +   +
     0   1   2   3   4   5   6   7   8   9   10  11  12  13  14  15  16  17  18  19
```

| Key | Square | What happens |
|---|---|---|
| `a` | (8,15) | Sign on the door: "Treasure Repository." |
| `b` | (10,15) | Alarm: bells ring, guardian monsters tramp in — "the party gets the idea that they are in big trouble!" |
| `c` | (12,15) | Sign on the door: "Monster Allocation Center." |
| `d` | (10,14) | "\*\*\* Testing Grounds Control Center \*\*\* This area is strictly off-limits. Do not enter." |
| `e` | (17,12) | A sliding wall bearing a bear's image pushes the party out unless it carries the **Statuette of the Bear**. |
| `f` | (11,11) | The 10 × 10 control room with destroyed scrying glasses; a panel slams shut and the far door glows orange. |
| `g` | (11,10) | Trebor's voice congratulates you, explains the quest and gives the **Blue Ribbon**. |
| `h` | (10,2) | Sign: "Private elevator — authorized users only!" |
| `i` | (10,1) | Without the **Blue Ribbon** everybody passes out and wakes up outside the door. |
| `!` | x 11–12, y 12–14 | The guardians: level-7 Fighters, level-7 Mages, High Priests, High Ninja. |

### 6.5 Level 5

Stairs up at (0,0), stairs down at (8,8), express elevator at (10,0). Anti-magic block in the centre-east, spinner at (5,5).

```
     0   1   2   3   4   5   6   7   8   9   10  11  12  13  14  15  16  17  18  19
    +---+---+---+---+---+---+---+---+---+---+---+---+---+---+---+---+---+---+---+---+
 19                                                                                   19
    +---+---+---+---+---+---+---+---+---+---+---+---+---+---+---+ ^ +   +---+---+---+
 18                                     |               <       D   |   |             18
    +   +---+   +---+   +---+   +---+   +   +   +---+---+---+---+ ^ +   +---+   +---+
 17 |   |   |   |   >   |   |   |   |   |       D   |           D   |   |   |   |   | 17
    +   +-D-+   +-D-+   +-D-+   +-D-+   +-D-+-D-+   +---+---+---+ ^ +-D-+-D-+   +-D-+
 16                                             <   >           D   |                 16
    +---+---+---+---+---+---+---+---+---+---+---+   +---+---+---+ ^ +---+---+---+---+
 15 |       |       |       |   |       |       |   |           D   <   |           | 15
    +   +   +   +   +   +   +   +   +   +   +   +   +---+---+---+ ^ +   + v + ^ +   +
 14 |   |       |       |       S   |       |   D   >           D   |           |   | 14
    +-D-+---+---+---+---+---+---+---+---+---+---+   +---+---+---+---+---+---+---+-D-+
 13 |   | .   .   .   .   .   .   .   .   .   .                                     | 13
    +-D-+---+---+---+---+   +---+---+---+---+---+---+---+---+---+---+---+   +---+---+
 12 |       |       |   | . |               | x   x   x   x   x   x   x |   |       | 12
    +   +   +   +   +-S-+   +-S-+   +   +   +   +   +---+---+   +   +   +   +   +   +
 11 |   |       |       | . D   |           S x   x |       | x   x   x |   D       | 11
    +---+---+---+---+   +   +---+   +   +   +   +   +---+   +---+   +   +   +---+---+
 10 |                   | . |               | x   x   x |       | x   x |   |       | 10
    +-D-+---+---+---+---+   +---+---+---+---+   +   +   +   +---+   +   +   +   +   +
  9 |   |               | . |               | x   x   x |   | x   x   x |   D       | 9
    +-D-+-D-+---+---+-D-+   +   +---+---+   +   +---+   + v +   +---+   +   +---+---+
  8 |   |       |       | . |       | V D   | x |   > x   x   x <   | x |   |       | 8
    +   +   +   +   +   +   +---+   +---+   +   +---+   +   +   +---+   +   +   +   +
  7 |   |       |       D   |   |       |   | x   x   x   x   x   x   x |   D       | 7
    +   +---+   +---+---+   +   +---+   +   +---+---+---+-D-+---+---+---+   +---+-S-+
  6 |   |   S   |       |   D       S   |   |                                   |   | 6
    +   +---+---+-S-+---+   +---+---+---+-S-+---+---+---+---+---+---+---+---+---+   +
  5 |                     *             |   |   |           |           <   D   |   | 5
    +---+---+-S-+---+---+---+---+---+---+   +   +   +   +   +   +   +   +---+   +   +
  4 |               |   D   |   S       |   S   |           D           |   D   |   | 4
    +   +---+---+---+-S-+   +   +---+---+   +   +   +   +   +   +   +   +---+   +   +
  3 |       D   <   |   |   |   <       |   |   |           |           |   D   |   | 3
    +---+---+   +   +   +   +   +---+---+   +-D-+---+-D-+---+---+---+-S-+---+   +   +
  2 |       |       |   |   |   S       S   |       |       |   |   |   |   D   |   | 2
    +   +-D-+---+   +-D-+   +---+---+---+   +   +   +   +   +-D-+-D-+-D-+-D-+   +   +
  1 |   |   |   D   |   |   |   |   |   |   |       D       |                   |   | 1
    +   +   +-D-+   +-D-+-D-+-D-+-D-+-D-+   +---+---+---+-D-+   +---+---+---+---+   +
  0 | U S   D   |       >                     E             |   D                   | 0
    +---+---+---+---+---+---+---+---+---+---+---+---+---+---+---+---+---+---+---+---+
     0   1   2   3   4   5   6   7   8   9   10  11  12  13  14  15  16  17  18  19
```

### 6.6 Level 6

Stairs up at (8,8), stairs down at (9,18) between two pits (6d8), express elevator at (10,0), spinners at (12,11) and (13,4).

```
     0   1   2   3   4   5   6   7   8   9   10  11  12  13  14  15  16  17  18  19
    +---+---+---+---+---+---+---+---+---+---+---+---+---+---+---+---+---+---+---+   +
 19 |                                                                           |   | 19
    +   +---+---+   +---+---+   +   +---+-S-+---+   +   +---+---+   +---+---+   +   +
 18 S   D       D   D       D       D P | V | P D       D       D   D       D   S   S 18
    +   +---+---+   +---+---+   +   +---+-S-+---+   +   +---+---+   +---+---+   +   +
 17 |                                                                           |   | 17
    +---+---+---+---+---+---+---+---+---+---+---+---+---+---+---+---+---+---+---+   +
 16 |                           D           D                           <   S   |   | 16
    +   +---+---+---+---+---+---+   +   +   +---+---+---+---+---+---+   +---+-S-+   +
 15 |   |                   |   D           D                       |   |       |   | 15
    +   +   +---+---+---+   +   +---+-D-+---+---+---+   +---+---+---+   +   +   +   +
 14 |   |   |   D       |   |   |   |   |           |   |   |   |   |   |       |   | 14
    +   +   +---+   +   +   +   +-D-+   +-D-+-D-+-D-+   +---+-D-+-D-+   +-D-+---+   +
 13 |   |   |   D       D   |   |   |   |   |   |   |   |   D       |   |       S   | 13
    +   +   +---+---+---+   +   +   +   +---+   +---+   +---+   +   +   +---+---+   +
 12 |   |   |   D       |   |   |   |   |           |   |   D       |   |       S   | 12
    +   +   +---+   +   +   +   +   +   +-D-+---+---+   +---+---+-D-+   +-D-+---+   +
 11 |   |   |   D       D   |   |   |   |             *             |   |       |   | 11
    +   +   +---+---+---+   +   +   +   +-D-+---+---+   +---+---+---+   +   +   +   +
 10 |   |   |   D       |   |   |   |   |           |   |       D   |   |       |   | 10
    +-D-+-D-+---+   +   +   +   +   +   +   +   +   +   +   +   +-D-+-D-+---+-S-+   +
  9 |       |   D       D   |       |   |           |   |       |       <   S   |   | 9
    +   +   +---+---+---+---+---+---+   +---+---+---+---+---+---+   +   +---+---+   +
  8 |       D                         U                         D       S           | 8
    +   +   +---+---+---+---+---+---+   +---+---+---+---+---+---+   +   +---+---+   +
  7 |       |                       |   |       |               |       <   S   |   | 7
    +-D-+-D-+   +---+---+---+-S-+   +   +   +   +   +---+   +   +-D-+-D-+---+-S-+   +
  6 |   |       |               S   |   |   |   |   |   |   |   |   |   |       |   | 6
    +   +---+---+   +---+---+   +   +   +   +   +   +-D-+   +   +   +   +   +   +   +
  5 |   |       D   |   D   |   |   |   |   |   |       |   |       |   |       |   | 5
    +   +   +   +   +   +---+   +   +   +   +   +---+---+   +---+---+   +-D-+---+   +
  4 |   |       |   |       S   |   |   |   |             *         |   |       S   | 4
    +   +---+---+   +---+---+   +   +   +   +   +---+---+   +---+---+   +---+---+   +
  3 |   |       D               |   |   |   |   |       |   |       |   |       S   | 3
    +   +   +   +---+---+-D-+---+   +   +-D-+   +   +-D-+   +-D-+   +   +-D-+---+   +
  2 |   |       |       |   |       |   |   |   |   |   |   |   |   |   |       |   | 2
    +   +-D-+---+   +   +   +   +---+-D-+---+   +   +---+   +---+   +   +   +   +   +
  1 |   |   |   D       D   |   D           D   |                   |   |       |   | 1
    +   +---+---+---+---+---+---+   +   +   +---+---+---+---+---+---+   +---+---+   +
  0 |                           D           D E                         <   S   |   | 0
    +---+---+---+---+---+---+---+---+---+---+---+---+---+---+---+---+---+---+---+   +
     0   1   2   3   4   5   6   7   8   9   10  11  12  13  14  15  16  17  18  19
```

### 6.7 Level 7

Stairs up at (0,19), stairs down at (11,8), express elevator at (10,0). Pits (7d8) at (8,8) and (13,13).

```
     0   1   2   3   4   5   6   7   8   9   10  11  12  13  14  15  16  17  18  19
    +   +---+---+---+---+---+   +---+---+---+---+---+---+   +---+---+---+---+---+   +
 19   U |                   |   | T D               D   |   |                   |     19
    +---+   +   +   +   +   +   +   +---+---+---+---+   +   +   +   +   +   +   + ^ +
 18 |                       |   |   |   D   D   D   |   |   |                       | 18
    +   +   +---+ v +   +   +   +   +-D-+---+---+-D-+   +   +   +   +---+-S-+   +   +
 17 |       | .   . |       |   |   |   |   D   |   |   |   |       |       |       | 17
    +   +   +   +   +   +   +   +   +-D-+-D-+-D-+-D-+   +   +   +   +---+---+   +   +
 16 |       < .   . |       |   |   |   |   |   |   |   |   |       D       |       | 16
    +   +   +---+---+   +   +   +   +-D-+-D-+-D-+-D-+-S-+   +   +   +---+---+   +   +
 15 |                       |   |   |   D   |   D           |                       | 15
    +   +   +   +   +   +   +   +-D-+---+---+---+   +-S-+   +   +   +   +   +   +   +
 14 |                       S   S               S   S   S   S                       | 14
    +---+---+---+---+---+-S-+   +-S-+---+---+---+   +-S-+   +-S-+---+---+---+---+---+
 13                           T                           P                           13
    +---+---+---+---+   +-S-+   +-S-+---+---+---+---+-S-+   +-S-+---+---+---+---+---+
 12 |               S   S   S   S                       S   S   D                   | 12
    +-D-+---+---+---+   +-S-+   +   +-D-+   +   +-D-+   +   +   +---+---+---+---+-D-+
 11 |   |   D   D   D           |   D T D       D   D   |   |   |   D   D   D   |   | 11
    +   +-D-+---+---+-D-+-S-+   +   +-D-+   +   +-D-+   +   +   +-D-+---+---+-D-+   +
 10 |   |   |   D   D   |   |   |                       |   |   |   D   D   |   |   | 10
    +   +-D-+---+---+---+   +   +   +   +   +   +   +   +   +   +---+---+-D-+-D-+   +
  9 |   |   S ! |   D   |   |   |                       |   |   |   D   D   |   |   | 9
    +   +-D-+---+---+-D-+   +   +   +-D-+   +   +-D-+   +   +-S-+-D-+---+---+-D-+   +
  8 |   |   D   D   D   |   |   |   D P D       D V D   |           D   D   D   |   | 8
    +-D-+---+---+---+---+   +   +   +-D-+   +   +-D-+   +   +-S-+   +---+---+---+-D-+
  7 |                   D x S   S                       S   S   S   S               | 7
    +---+---+---+---+---+-S-+   +-S-+---+---+---+---+-S-+   +-S-+   +---+---+---+---+
  6                                                                                   6
    +---+---+---+---+---+-S-+   +-S-+   +---+---+---+-S-+   +-S-+---+---+---+---+---+
  5 |                       S   S   S   S               S   S                       | 5
    +   +   +   +   +   +   +   +-S-+   +---+---+---+-D-+   +   +   +   +   +   +   +
  4 |                       |           D   |   D   |   |   |                       | 4
    +   +   + ^ +---+   +   +   +-S-+-D-+-D-+-D-+-D-+   +   +   +   +-D-+---+   +   +
  3 |       |   <   |       |   |   |   |   |   |   |   |   |       |       |       | 3
    +   +   + v + ^ +   +   +   +   +-D-+-D-+-D-+-D-+   +   +   +   +-D-+---+   +   +
  2 |       D   >   |       |   |   |   |   D   |   |   |   |       |   S   |       | 2
    +   +   +---+---+   +   +   +   +-D-+---+---+-D-+   +   +   +   +---+---+   +   +
  1 |                       |   |   |   D   D   D   |   |   |                       | 1
    +---+   +   +   +   +   +   +   +---+---+---+---+   +   +   +   +   +   +   +---+
  0     >                   |   |   D         E     D   |   |                   |     0
    +   +---+---+---+---+---+   +---+---+---+---+---+---+   +---+---+---+---+---+   +
     0   1   2   3   4   5   6   7   8   9   10  11  12  13  14  15  16  17  18  19
```

| Key | Square | What happens |
|---|---|---|
| `!` | (2,9) | Fire Dragon lair (4 uses in the data; may never trigger — see 5.8). |
| `T` | (8,11), (6,13), (7,19) | Teleport to (19,0), (13,6) and (19,12) respectively. |

### 6.8 Level 8

No stairs. Arrival from level 7 at (0,0) in the spinner room; express elevator at (10,0). The east strip (x 17–19) is solid rock.

```
     0   1   2   3   4   5   6   7   8   9   10  11  12  13  14  15  16  17  18  19
    +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +
 19 | *   *   *   *   *   *   *   * |   |   |   | .   .   .   .   .   . | #   #   # | 19
    +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +
 18 | *   *   *   *   *   *   *   * |   |   |   | .   .   .   .   .   . | #   #   # | 18
    +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +
 17 | *   *   *   *   *   *   *   * |   |   |   | .   .   .   .   .   . | #   #   # | 17
    +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +
 16 | *   *   *   *   *   *   *   * |   |   |   | .   .   .   .   .   . | #   #   # | 16
    +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +
 15 | *   *   *   *   *   *   *   * |   |       | T   .   .   .   .   . | #   #   # | 15
    +---+---+---+---+---+---+---+---+   +---+---+-D-+---+---+---+ v +---+   +   +   +
 14 |   |               |           |   |           |               |   | #   #   # | 14
    +   +   +---+---+   +   +   +   +   +   +   +   +   +---+---+   +   +   +   +   +
 13 |   |   |       |   |           |   |           |   |       |   |   | #   #   # | 13
    +   +   +   +-D-+-D-+---+---+   +   +   +   +   +-D-+-D-+   +   +   +   +   +   +
 12 |   |   |   |               |   |   |           |       |   |   |   | #   #   # | 12
    +   +   +   +   +---+---+   +   +   +   +   +   +---+   +   +   +   +   +   +   +
 11 |   |   |   |   |   D   |   |   |   |               |   |   |   |   | #   #   # | 11
    +   +   +   +   +-D-+---+   +   +   +   +   +   +   +   +   +   +   +   +   +   +
 10 |   |   |   |               |   |   |               |   |   |   |   | #   #   # | 10
    +   +   +   +   +   +   +---+   +   +   +   +   +   +   +   +   +   +   +   +   +
  9 |   |   |   |           |       |   |               |   |   |   |   | #   #   # | 9
    +   +   +   +   +---+   +---+   +   +   +---+   +   +   +   +   +   +   +   +   +
  8 |   |   |   |   |   |       |   |   |   |   |       |   |   |   |   | #   #   # | 8
    +   +   +   +   +   +---+   +   +   +   +   +---+---+   +   +   +   +   +   +   +
  7 |   |   |   |   |       |   |   |   |   |               |   |   |   | #   #   # | 7
    +   +   +   +---+   +   +---+   +   +   +---+---+---+---+   +   +   +   +   +   +
  6 |   |   |                       |   |                       |   |   | #   #   # | 6
    +   +   +---+   +   +   +   +   +   +   +   +   +   +   +---+   +   +   +   +   +
  5 |   |       |                   |   |         T         |       |   | #   #   # | 5
    +   +---+   +---+   +   +   +---+-D-+---+   +   +   +---+   +---+   +   +   +   +
  4 >       |       |           |   D   D   |           |       |       | #   #   # > 4
    +   +   +---+   +---+---+---+-D-+   +-D-+---+---+---+   +---+   +   +   +   +   +
  3 |           |                   |   |                   |           | #   #   # | 3
    +   +   +   +---+---+---+---+---+ ^ +---+---+---+---+---+   +   +   +   +   +   +
  2 |                                                                   | #   #   # | 2
    +---+---+---+---+---+---+---+ ^ +---+---+---+---+---+---+---+---+---+   +   +   +
  1 | *   *   *   *   *   *   *   * |       | .   .   .   .   .   .   . | #   #   # | 1
    +   +   +   +   +   +   +   +   +   +   +---+   +   +   +   +   +   +   +   +   +
  0 | *   *   *   *   *   *   T   * |   |   | E | .   .   .   .   .   . | #   #   # | 0
    +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +
     0   1   2   3   4   5   6   7   8   9   10  11  12  13  14  15  16  17  18  19
```

| Key | Square | What happens |
|---|---|---|
| `T` | (11,5), (6,0), (11,15) | Teleport to (3,18), (5,5) and (14,19) respectively. |

### 6.9 Level 9

Express elevator at (10,0); the chute at (8,2) drops to level 10. Every `T` sends the party to level 1, (0,5).

```
     0   1   2   3   4   5   6   7   8   9   10  11  12  13  14  15  16  17  18  19
    +   +   +   +   +   +   +   +   +   +   +---+   +   +   +   +   +   +   +   +   +
 19   T   T   T   T   T   T |   |   |   |       |   | T   T   T   T   T   T   T   T   19
    +   +   +---+---+---+---+-D-+---+   +---+---+   +---+---+---+---+---+---+   +   +
 18   T   T |               |       |                   |   |               | T   T   18
    +   +   +   +   +---+   +   +   +---+---+---+---+---+   +   +   +   +   +   +   +
 17   T   T |       D   |   D                               |               | T   T   17
    +   +   +-D-+---+---+---+---+---+---+---+---+---+---+---+-D-+---+   +   +   +   +
 16   T   T |       | T   T   T   T   T   T   T   T   T   T |   | T |       | T   T   16
    +   +   +   +   +   +---+---+---+---+   +   +---+---+---+-D-+   +---+---+   +   +
 15   T   T |       | T |               | T   T |               | T   T   T   T   T   15
    +   +   +-D-+---+   +   +---+---+   +   +   +   +---+---+---+   +   +   +   +   +
 14   T   T |       | T |   |       D   | T   T |   | T   T   T   T   T   T   T   T   14
    +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +
 13   T   T |       | T |   |       |   | T   T |   | T   T   T   T   T   T   T   T   13
    +   +   +-D-+---+---+   +---+---+   +   +   +   +   +   +   +   +   +   +   +   +
 12   T   T |       D   <               | T   T |   | T   T   T   T   T   T   T   T   12
    +   +   +   +   +---+   +---+---+   +   +   +   +   +   +   +   +   +   +   +   +
 11   T   T |       | T |   | T   T |   | T   T |   | T   T   T   T   T   T   T   T   11
    +   +   +---+-D-+   +   +   +   +   +   +   +   +---+---+---+   +   +   +   +   +
 10   T   T |       | T |   | T   T |   | T   T |               | T   T   T   T   T   10
    +   +   +   +   +   +---+   +   +---+   +   +---+---+---+-D-+   +   +   +   +   +
  9   T   T |       | T   T   T   T   T   T   T   T   T   T |   | T   T   T   T   T   9
    +   +   +---+-D-+   +   +   +   +   +---+---+---+---+---+-D-+---+---+---+   +   +
  8   T   T |       | T   T   T   T   T |       D       |       |           | T   T   8
    +---+---+---+   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +---+---+
  7             |   | T   T   T   T   T |       |       D       D                     7
    +---+---+-D-+   +   +   +   +   +   +---+---+---+---+---+---+---+   +   +---+---+
  6   T   T |       | T   T   T   T   T   T   T   T   T   T   T   T |       | T   T   6
    +   +   +---+---+   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +
  5   T   T |   D   | T   T   T   T   T   T   T   T   T   T   T   T |       | T   T   5
    +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +---+-D-+   +   +
  4   T   T |   |   | T   T   T   T   T   T   T   T   T   T   T   T |       | T   T   4
    +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +
  3   T   T |   |   | T   T   T   T   T   T   T   T   T   T   T   T |       | T   T   3
    +   +   +-D-+   +---+---+---+---+---+---+---+---+---+---+---+---+-D-+---+   +   +
  2   T   T |   |                   | C     |               |               | T   T   2
    +   +   +   +---+---+---+---+   +   +   +   +---+   +   +   +---+   +   +   +   +
  1   T   T >                   |   D       D   D   |   |           |       | T   T   1
    +   +   +---+---+---+---+-D-+---+-D-+---+-D-+   +---+---+---+---+---+---+   +   +
  0   T   T   T   T   T   T |   |   |   |   | E |   | T   T   T   T   T   T   T   T   0
    +   +   +   +   +   +   +   +   +   +   +---+   +   +   +   +   +   +   +   +   +
     0   1   2   3   4   5   6   7   8   9   10  11  12  13  14  15  16  17  18  19
```

### 6.10 Level 10

Arrival by the chute at (0,0). DUMAPIC does not work; MALOR cannot reach this level.

```
     0   1   2   3   4   5   6   7   8   9   10  11  12  13  14  15  16  17  18  19
    +---+---+   +   +---+---+---+---+   +---+---+---+   +   +   +   +   +   +   +---+
 19 | T   T | #   # |               | # |     T     | #   #   #   #   #   #   #   # | 19
    +   +   +---+   +---+---+---+   +   +   +   +   +   +   +---+---+---+   +   +   +
 18 |       D   | #   #   #   # |   | # |         T | #   # |           | #   #   # | 18
    +   +   +   +   +---+---+---+   +   +---+-D-+---+   +   +   +---+   +   +   +   +
 17 |       |   | # |               | #   # |   | #   #   # |   | # |   | #   #   # | 17
    +---+---+   +   +   +---+---+---+---+---+   +   +   +   +---+   +   +   +   +   +
 16 |           | # |                           | #   #   #   #   # |   | #   #   # | 16
    +   +---+---+   +---+---+---+---+---+---+---+   +   +---+---+---+   +   +---+---+
 15 |   | #   #   #   #   #   #   #   #   #   #   #   # |               | # |       | 15
    +   +   +---+---+---+---+   +   +   +---+---+---+---+   +---+---+---+   +   +   +
 14 |   | # |     a         | #   #   # |                   | #   #   #   # |       | 14
    +   +   +---+---+---+   +   +   +   +   +---+---+---+---+   +---+---+---+   +   +
 13 |   | #   #   #   # |   | #   #   # |   | #   #   #   #   # |           D     T | 13
    +   +---+---+---+---+   +   +   +---+-D-+---+---+   +---+---+   +---+---+   +---+
 12 |                       | #   # | T             | # |           | #   # | T | # | 12
    +---+---+---+---+---+---+   +   +---+   +   +   +   +   +---+---+---+   +---+   +
 11   #   #   #   #   #   #   #   #   # |     T     | # |   | T         | #   #   #   11
    +---+---+---+   +   +---+   +   +   +   +   +   +   +   +   +   +   +---+   +   +
 10 | T         | #   # |   | #   #   # |           | # |   |             T | #   # | 10
    +   +   +   +   +   +   +   +   +   +---+---+---+   +   +   +   +-D-+---+---+   +
  9 |           | #   # |   | #   #   #   #   #   #   # |   |       |   | # |   | # | 9
    +   +   +   +   +   +   +---+---+   +---+---+---+---+   +---+---+   +   +   +   +
  8 |         T | #   # |           | # |                   | #   # |   | # |   | # | 8
    +---+-D-+---+   +   +---+---+   +   +   +---+---+---+---+   +   +   +   +   +   +
  7   # |   | #   #   #   #   # |   | # |   | #   #   #   #   #   # |   | # |   | #   7
    +   +   +---+---+---+   +   +   +---+   +   +   +   +   +   +   +   +---+   +   +
  6   # |               | #   # |           | #   #   #   #   #   # |           | #   6
    +   +---+---+---+   +   +   +---+---+---+   +   +---+   +   +   +---+---+---+   +
  5   #   #   #   # |   | #   #   #   #   #   #   # |   | #   #   #   #   #   #   #   5
    +   +   +   +   +   +   +   +   +   +   +   +   +   +   +   +---+---+---+   +   +
  4   #   #   #   # |   | #   #   #   #   #   #   # |   | #   # |         b | #   #   4
    +---+---+---+---+   +   +   +---+---+---+---+---+   +   +   +   +---+-D-+---+---+
  3 |                   | #   # |                       | #   # |   | # | !         | 3
    +   +---+---+---+---+   +   +   +---+---+---+---+---+   +   +   +   +   +   +   +
  2 |   | #   #   #   #   #   # |   | #   #   #   #   #   #   # |   | # |           | 2
    +   +   +   +   +   +   +   +   +---+---+---+---+---+---+---+   +   +   +   +   +
  1 |   | #   #   #   #   #   # |                                   | # |           | 1
    +   +---+   +   +   +   +   +---+---+---+---+---+---+---+---+---+   +---+---+---+
  0 | c   T | #   #   #   #   #   #   #   #   T   #   #   #   #   #   #   #   # | T | 0
    +---+---+   +   +---+---+---+---+   +---+---+---+   +   +   +   +   +   +   +---+
     0   1   2   3   4   5   6   7   8   9   10  11  12  13  14  15  16  17  18  19
```

| Key | Square | What happens |
|---|---|---|
| `a` | (3,14) | "One group of guardians ye have beaten, but many more await ye! Turn back while you still can, mortals!" |
| `b` | (17,4) | Sign: "Lair of the evil wizard Werdna" — the wizard is in. |
| `c` | (0,0) | The gold plaque: "…Contra-Dextra Avenue" (and "PS — Trebor sux"). |
| `!` | (17,3) | Werdna, the Vampire Lord and Vampires. |
| `T` | (1,0), (19,0) | Teleport to the **castle**. |
| `T` | (1,19), (2,8), (8,12), (10,0), (11,18), (17,10), (18,12) | Teleport back to (0,0). |
| `T` | others | See the route table in 5.11. |

---

## 7. Reference

### 7.1 Spells

Spells are cast by typing their names. Effects below combine the Wizardry Wiki's spell list with the original code *(source)*; "group" means one monster group, "all" means every group. Resistance figures are the chance that a monster of level *L* shrugs the spell off.

**Mage spells**

| Lvl | Spell | Effect | Notes *(source)* |
|---|---|---|---|
| 1 | HALITO | 1d8 fire damage to one monster | |
| 1 | MOGREF | Caster AC −2 for the fight | |
| 1 | KATINO | Puts a group to sleep; sleepers take double damage | Resisted 20 × *L* % — useless against level 5+ and non-sleepable types. |
| 1 | DUMAPIC | Shows facing and position (x east, y north, depth) | Blocked on level 10. |
| 2 | DILTO | A group's AC worsens by 2 | |
| 2 | SOPIC | Caster AC −4 for the fight | |
| 3 | MAHALITO | 4d6 fire to each monster in a group | |
| 3 | MOLITO | 3d6 to each monster in a group | |
| 4 | DALTO | 6d6 cold to each monster in a group | |
| 4 | LAHALITO | 6d6 fire to each monster in a group | |
| 4 | MORLIS | A group's AC worsens by 3 ("fear") | |
| 5 | MAKANITO | Every non-undead monster of level 7 or lower, in all groups, dies — no saving throw | Level 8+ "survive", undead are unaffected. A great clean-up spell on levels 1–7. |
| 5 | MADALTO | 8d8 cold to each monster in a group | |
| 5 | MAMORLIS | All groups' AC worsens by 3 | Bug: the first monster of each group is not affected. |
| 6 | LAKANITO | Suffocates a group | |
| 6 | MASOPIC | Party AC −4 for the fight | |
| 6 | ZILWAN | Destroys one undead monster | |
| 6 | HAMAN | Random boon; caster must be level 13+ and loses a level | Bug: only three of the seven outcomes can occur (the code's "cure", "magic" and "heal" effects). |
| 7 | MALOR | Teleport (see 4.3) | In combat: random square on the level. Cannot reach level 10. |
| 7 | MAHAMAN | Greater random boon; level 13+, costs a level | Bug: only three outcomes can occur (cure, silence the monsters, teleport the monsters away). |
| 7 | TILTOWAIT | 10d10 to every monster | |

**Priest spells**

| Lvl | Spell | Effect | Notes *(source)* |
|---|---|---|---|
| 1 | KALKI | Party AC −1 for the fight | |
| 1 | DIOS | Heals 1d8 | |
| 1 | BADIOS | 1d8 damage to one monster | |
| 1 | MILWA | Light for a short while | |
| 1 | PORFIC | Caster AC −4 for the fight | |
| 2 | MATU | Party AC −2 for the fight | |
| 2 | CALFO | Names a chest's trap (95 % accurate) | Safest way to deal with chests. |
| 2 | MANIFO | Meant to paralyse a group | Bug: actually puts them to sleep, and is resisted 50 + 10 × *L* % — nearly useless. |
| 2 | MONTINO | Silences a group (no spells) | Resisted 10 × *L* %. Bug: the silence never wears off. |
| 3 | LOMILWA | Light until you enter a dark area | |
| 3 | DIALKO | Cures paralysis and sleep | |
| 3 | LATUMAPIC | Meant to identify all monsters | Bug: identifies one group at most. |
| 3 | BAMATU | Party AC −4 for the fight | |
| 4 | DIAL | Heals 2d8 | |
| 4 | BADIAL | 2d8 damage to one monster | |
| 4 | LATUMOFIS | Cures poison | |
| 4 | MAPORFIC | Party AC −2 until you leave the maze | Cast it once per expedition. |
| 5 | DIALMA | Heals 3d8 | |
| 5 | BADIALMA | 3d8 damage to one monster | |
| 5 | LITOKAN | 3d8 fire to each monster in a group | |
| 5 | KANDI | Tells where a character's body is | Camp only. |
| 5 | DI | Raises a dead character with 1 HP | Camp only. Success 4 × VIT % (+1); success costs 1 VIT; failure → ashes. |
| 5 | BADI | Slays one monster | Resisted 10 × *L* %. |
| 6 | LORTO | 6d6 to each monster in a group | |
| 6 | MADI | Full heal and cure (except death) | |
| 6 | MABADI | Reduces one monster to 1–8 HP | |
| 6 | LOKTOFEIT | Escape to the castle; lose all items and gold above 9,999 | Combat. Succeeds only 2 × caster level %. |
| 7 | MALIKTO | 12d6 to every monster | |
| 7 | KADORTO | Raises the dead or ashes with full HP | Camp only. Same 4 × VIT % roll as DI; failure → ashes become lost. |

### 7.2 Items

All 101 items in the game, read from the item records *(data)*; names as stored on the original disk (including the original's own spellings, such as MURASAMA BLADE and SCROLL/KANTINO). *Usable by* uses F M P T B S L N for Fighter, Mage, Priest, Thief, Bishop, Samurai, Lord, Ninja. **AC** values are what the item subtracts from (–) or adds to (+) Armour Class. **To-hit** is added to the hit bonus (5 % per point). **Swings** is the number of attacks the weapon allows (used when higher than the class's own). **Use** powers work through U)se in camp or combat (potions and scrolls straight from the pack, everything else only when equipped); **Invoke** powers are offered when the character equips (see 9.2). **Boltac: always** marks the items Boltac never runs out of; anything else only appears in his shop after somebody sells one. Sell price is half the list price.

| # | Name | Unidentified as | Type | Price | Usable by | Effects | Align / curse | Boltac |
|---|---|---|---|---|---|---|---|---|
| 0 | BROKEN ITEM | BROKEN ITEM | Misc | - | none | - | - |  |
| 1 | LONG SWORD | SWORD | Weapon | 25 | FSLN | dmg 1d8; to-hit +4 | - | always |
| 2 | SHORT SWORD | SWORD | Weapon | 15 | FTSLN | dmg 1d6; to-hit +3 | - | always |
| 3 | ANOINTED MACE | KNOBBED STICK | Weapon | 30 | FPBSLN | dmg 2d3; to-hit +2 | - | always |
| 4 | ANOINTED FLAIL | STICK W/CHAIN | Weapon | 150 | FPSLN | dmg 1d7; to-hit +3 | - | always |
| 5 | STAFF | STICK | Weapon | 10 | all | dmg 1d5 | - | always |
| 6 | DAGGER | DAGGER | Weapon | 5 | FMTSLN | dmg 1d4; to-hit +1 | - | always |
| 7 | SMALL SHIELD | SHIELD | Shield | 20 | FPTBSLN | AC -2 | - | always |
| 8 | LARGE SHIELD | SHIELD | Shield | 40 | FPSLN | AC -3 | - | always |
| 9 | ROBES | CLOTHING | Armor | 15 | all | AC -1 | - | always |
| 10 | LEATHER ARMOR | ARMOR | Armor | 50 | FPTBSLN | AC -2 | - | always |
| 11 | CHAIN MAIL | ARMOR | Armor | 90 | FPSLN | AC -3 | - | always |
| 12 | BREAST PLATE | ARMOR | Armor | 200 | FPSLN | AC -4 | - | always |
| 13 | PLATE MAIL | ARMOR | Armor | 750 | FSLN | AC -5 | - | always |
| 14 | HELM | HELM | Helm | 100 | FSLN | AC -1 | - | always |
| 15 | DIOS POTION | POTION | Special | 500 | all | Use: casts DIOS; breaks after use | - | always |
| 16 | LATUMOFIS POT. | POTION | Special | 300 | all | Use: casts LATUMOFIS; breaks after use | - | always |
| 17 | LONG SWORD+1 | SWORD | Weapon | 10,000 | FSLN | dmg 1d8+1; to-hit +5; 2 swings | - |  |
| 18 | SHORT SWORD+1 | SWORD | Weapon | 15,000 | FTSLN | dmg 1d6+1; to-hit +4; 2 swings | - |  |
| 19 | MACE+1 | KNOBBED STICK | Weapon | 12,500 | FPBSLN | dmg 2d4+1; to-hit +3; 2 swings | - |  |
| 20 | STAFF OF MOGREF | STAFF | Weapon | 3,000 | MB | dmg 1d6; to-hit +1; Use: casts MOGREF; 25% chance to break per use | - |  |
| 21 | SCROLL/KANTINO | SCROLL | Special | 500 | all | Use: casts KATINO; breaks after use | - |  |
| 22 | LEATHER + 1 | ARMOR | Armor | 1,500 | FPTBSLN | AC -3 | - | always |
| 23 | CHAIN MAIL + 1 | ARMOR | Armor | 1,500 | FPSLN | AC -4 | - | always |
| 24 | PLATE MAIL + 1 | ARMOR | Armor | 1,500 | FSLN | AC -6 | - |  |
| 25 | SHIELD + 1 | SHIELD | Shield | 1,500 | FPTSLN | AC -4 | - | always |
| 26 | BREAST PLATE +1 | ARMOR | Armor | 1,500 | FPSLN | AC -5 | - | always |
| 27 | SCROLL/BADIOS | PAPER | Special | 500 | all | Use: casts BADIOS; 25% chance to break per use | - | always |
| 28 | SCROLL/HALITO | SCROLL | Special | 500 | all | Use: casts HALITO; breaks after use | - |  |
| 29 | LONG SWORD -1 | SWORD | Weapon | 1,000 | FSLN | dmg 1d8; to-hit -1 | cursed |  |
| 30 | SHORT SWORD -1 | SWORD | Weapon | 1,000 | FTSLN | dmg 1d6; to-hit -1 | cursed |  |
| 31 | MACE -1 | KNOBBED STICK | Weapon | 1,000 | FPBSLN | dmg 2d3; to-hit -1 | cursed |  |
| 32 | STAFF +2 | STICK | Weapon | 2,500 | all | dmg 1d4+2; to-hit +2 | - | always |
| 33 | DRAGON SLAYER | SWORD | Weapon | 10,000 | FSLN | dmg 1d10+1; to-hit +1; x2 vs dragons; protection vs dragons | - |  |
| 34 | HELM + 1 | HELM | Helm | 3,000 | FSLN | AC -2 | - |  |
| 35 | LEATHER -1 | ARMOR | Armor | 1,500 | FPTBSL | AC -1 | cursed |  |
| 36 | CHAIN -1 | ARMOR | Armor | 1,500 | FPSLN | AC -2 | cursed |  |
| 37 | BREAST PLATE-1 | ARMOR | Armor | 1,500 | FPSLN | AC -3 | cursed |  |
| 38 | SHIELD -1 | SHIELD | Shield | 1,500 | FPTSL | AC +1 | - |  |
| 39 | JEWELED AMULET | AMULET | Misc | 5,000 | all | Use: casts DUMAPIC | - |  |
| 40 | SCROLL/BADIOS | SCROLL | Special | 500 | all | Use: casts BADIOS; breaks after use | - |  |
| 41 | POTION OF SOPIC | POTION | Special | 1,500 | all | Use: casts SOPIC; breaks after use | - |  |
| 42 | LONG SWORD + 2 | SWORD | Weapon | 4,000 | FSLN | dmg 1d10+2; to-hit +6; 3 swings | - |  |
| 43 | SHORT SWORD +2 | SWORD | Weapon | 4,000 | FTSLN | dmg 1d6+2; to-hit +5; 3 swings | - |  |
| 44 | MACE + 2 | KNOBBED STICK | Weapon | 4,000 | FPBSLN | dmg 1d8+2; to-hit +4; 2 swings | - |  |
| 45 | SCROLL/LOMILWA | SCROLL | Special | 2,500 | all | Use: casts LOMILWA; breaks after use | - |  |
| 46 | SCROLL/DILTO | SCROLL | Special | 2,500 | all | Use: casts DILTO; breaks after use | - |  |
| 47 | COPPER GLOVES | GLOVES | Gauntlets | 6,000 | FSLN | AC -1 | - | always |
| 48 | LEATHER + 2 | ARMOR | Armor | 6,000 | FPTBSLN | AC -4 | - |  |
| 49 | CHAIN + 2 | ARMOR | Armor | 6,000 | FPSLN | AC -5 | - |  |
| 50 | PLATE MAIL + 2 | ARMOR | Armor | 6,000 | FPSLN | AC -7 | - |  |
| 51 | SHIELD + 2 | SHIELD | Shield | 7,000 | FPTSLN | AC -5 | - |  |
| 52 | HELM +2 (EVIL) | HELM | Helm | 8,000 | FSLN | AC -3; Use: casts BADIOS | Evil |  |
| 53 | POTION OF DIAL | POTION | Special | 5,000 | all | Use: casts DIAL; breaks after use | - |  |
| 54 | RING OF PORFIC | RING | Misc | 10,000 | all | Use: casts PORFIC; 5% chance to break per use | - |  |
| 55 | WERE SLAYER | SWORD | Weapon | 10,000 | FSLN | dmg 1d10+1; to-hit +5; 2 swings; x2 vs weres; protection vs weres | - |  |
| 56 | MAGE MASHER | SWORD | Weapon | 10,000 | FTSLN | dmg 1d6+1; to-hit +5; 2 swings; x2 vs mages; protection vs mages | - |  |
| 57 | MACE PRO POISON | KNOBBED STICK | Weapon | 10,000 | FPBSLN | dmg 1d8; to-hit +3; 2 swings; protection vs insects; resists poison | - |  |
| 58 | STAFF/MONTINO | STAFF | Weapon | 15,000 | all | dmg 1d5+1; to-hit +1; Use: casts MONTINO; 10% chance to become a STAFF per use | - |  |
| 59 | BLADE CUSINART' | SWORD | Weapon | 15,000 | FSLN | dmg 1d3+9; to-hit +6; 4 swings | - |  |
| 60 | AMULET/MANIFO | AMULET | Misc | 15,000 | P | Use: casts MANIFO; 10% chance to break per use | - |  |
| 61 | ROD OF FLAME | ROD | Misc | 25,000 | MBS | resists fire; Use: casts MAHALITO; 10% chance to break per use | - |  |
| 62 | EVIL CHAIN + 2 | CHAIN | Armor | 8,000 | FPSLN | AC -5 | Evil |  |
| 63 | NEUT P-MAIL + 2 | PLATE ARMOR | Armor | 8,000 | FPSLN | AC -7 | Neutral |  |
| 64 | EVIL SHIELD +3 | SHIELD | Shield | 25,000 | FPTSLN | AC -5 | Evil |  |
| 65 | AMULET/MAKANITO | AMULET | Misc | 20,000 | all | Use: casts MAKANITO; 5% chance to break per use | - |  |
| 66 | DIADEM OF MALOR | DIADEM | Helm | 25,000 | all | AC -2; Use: casts MALOR; becomes a HELM after use | - |  |
| 67 | SCROLL/BADIAL | SCROLL | Special | 8,000 | all | Use: casts BADIAL; breaks after use | - |  |
| 68 | SHORT SWORD -2 | SWORD | Weapon | 8,000 | FTSLN | dmg 1d6; to-hit +1 | cursed |  |
| 69 | DAGGER + 2 | DAGGER | Weapon | 8,000 | FMTSLN | dmg 1d4+2; to-hit +3; 2 swings | - |  |
| 70 | MACE -2 | KNOBBED STICK | Weapon | 8,000 | FPBSLN | dmg 1d8 | cursed |  |
| 71 | STAFF -2 | STICK | Weapon | 8,000 | all | dmg 1d4; to-hit -2 | cursed |  |
| 72 | DAGGER OF SPEED | DAGGER | Weapon | 30,000 | MN | dmg 1d4; to-hit -1; 7 swings; AC +3 | - |  |
| 73 | CURSED ROBE | ROBE | Armor | 8,000 | all | to-hit -2; AC +2 | cursed |  |
| 74 | LEATHER -2 | ARMOR | Armor | 8,000 | FPTBSLN | - | cursed |  |
| 75 | CHAIN -2 | ARMOR | Armor | 8,000 | FPSLN | AC -1 | cursed |  |
| 76 | BREAST PLATE -2 | ARMOR | Armor | 8,000 | FPSLN | AC -2 | cursed |  |
| 77 | SHIELD - 2 | SHIELD | Shield | 8,000 | FPTSLN | - | cursed |  |
| 78 | CURSED HELMET | HELM | Helm | 50,000 | FSLN | to-hit -2; AC +2 | cursed |  |
| 79 | BREAST PLATE +2 | ARMOR | Armor | 10,000 | FPSLN | AC -6 | - |  |
| 80 | SILVER GLOVES | GAUNTLETS | Gauntlets | 60,000 | FSLN | AC -3 | - |  |
| 81 | EVIL SWORD + 3 | SWORD | Weapon | 50,000 | FSLN | dmg 1d10+3; to-hit +7; 4 swings | Evil |  |
| 82 | EVIL SSWORD + 3 | SWORD | Weapon | 50,000 | FTSLN | dmg 1d6; to-hit +6; 4 swings | - |  |
| 83 | THIEVES DAGGER | DAGGER | Weapon | 50,000 | TN | dmg 1d6; to-hit +5; 4 swings; Invoke: become Ninja; breaks after use | - |  |
| 84 | BREAST PLATE +3 | ARMOR | Armor | 100,000 | FPSLN | AC -7 | - |  |
| 85 | LORDS GARB | ARMOR | Armor | 1,000,000 | L | AC -10; critical hits; x2 vs weres/undead/demons; protection vs mythical/dragons; regenerates 1 HP; Invoke: heal whole party; 50% chance to break per use | - |  |
| 86 | MURASAMA BLADE | WEAPON | Weapon | 1,000,000 | S | dmg 10d5; to-hit +8; 3 swings; Invoke: +1 STR; 50% chance to break per use | - |  |
| 87 | SHURIKEN | WEAPON | Weapon | 50,000 | N | dmg 1d5+10; to-hit +7; 3 swings; critical hits; resists poison/level drain; Invoke: +1 max HP; 50% chance to break per use | Evil |  |
| 88 | CHAIN PRO FIRE | ARMOR | Armor | 150,000 | FPSLN | AC -6; resists fire | - |  |
| 89 | EVIL PLATE + 3 | PLATE ARMOR | Armor | 150,000 | FPSLN | AC -9 | Evil |  |
| 90 | SHIELD + 3 | SHIELD | Shield | 250,000 | FPTSLN | AC -6 | - |  |
| 91 | RING OF HEALING | RING | Misc | 300,000 | all | regenerates 1 HP | - |  |
| 92 | RING PRO UNDEAD | RING | Misc | 500,000 | all | protection vs undead | - |  |
| 93 | DEADLY RING | RING | Misc | 500,000 | all | drains 3 HP | cursed |  |
| 94 | WERDNA'S AMULET | AMULET | Misc | (not for sale) | all | AC -10; protection vs all types; resists fire/cold/poison/level drain/stoning/magic; regenerates 5 HP; Use: casts MALOR; Invoke: heal whole party | Evil, cursed |  |
| 95 | STATUETTE/BEAR | STATUETTE/BEAR | Special | - | none | - | - |  |
| 96 | STATUETTE/FROG | STATUETTE/FROG | Special | - | none | AC -2 | - |  |
| 97 | BRONZE KEY | BRONZE KEY | Special | - | none | - | - |  |
| 98 | SILVER KEY | SILVER KEY | Special | - | none | - | - |  |
| 99 | GOLD KEY | GOLD KEY | Special | - | none | - | - |  |
| 100 | BLUE RIBBON | BLUE RIBBON | Special | - | none | - | - |  |

Notes on the item data *(data, source)*:

- **Plain weapons have built-in to-hit values** (Long Sword +4, Short Sword +3, Flail +3, Mace +2, Dagger +1, Staff 0), so a Long Sword is both the hardest-hitting and the most accurate cheap weapon.
- **LONG SWORD + 2** lists at 4,000 gold, less than the 10,000 of the LONG SWORD+1 it outclasses (1d10+2 and 3 swings); the same is true of SHORT SWORD +2 and MACE + 2.
- The **LORDS GARB**'s critical-hit and double-damage flags do nothing, because the game only reads those flags from weapons *(Labelle bug list #008)*. Its AC −10, regeneration and party-heal power are real.
- The **DEADLY RING**'s hit-point drain never happens in the original code (only the largest regeneration value among your items is used, and a negative value never wins) — but it is cursed, so once equipped it can only be removed by Boltac's uncursing *(source; Labelle WC010)*.
- **SHIELD -1** is not flagged as cursed even though it worsens AC.
- **Quest items:** STATUETTE/BEAR opens level 2 (4,11) and level 4 (17,12); STATUETTE/FROG opens level 2 (4,12); BRONZE KEY level 2 (8,7); SILVER KEY level 2 (8,12); BLUE RIBBON level 4 (10,1). Nothing checks the GOLD KEY.

### 7.3 Who lives where

Wandering and room encounters are drawn from each level's encounter table *(data)*. The left column lists every monster that can lead a group without the game's "tougher group" roll; the right column lists those that need one or more of those rolls (each about 30–35 % likely on levels 5–10). Monster groups can also bring companions (the *Group* column of the bestiary and the team chains, e.g. a Lvl 1 Mage can arrive with Highwaymen).

| Level | Usual group leaders | Only in "tougher" groups |
|---|---|---|
| 1 | Bubbly Slime, Orc, Kobold, Undead Kobold, Rogue, Bushwacker | - |
| 2 | Zombie, Creeping Crud, Gas Cloud, Lvl 1 Mage, Lvl 1 Priest, Creeping Coin, Lvl 1 Ninja, Vorpal Bunny | - |
| 3 | Vorpal Bunny, Capybara, Giant Toad, Coyote, Lvl 3 Priest, Lvl 3 Samurai, Lvl 3 Ninja, Were Bear, Dragon Fly, Rotting Corpse, Ogre, Huge Spider, Wererat, Boring Beetle, Gas Dragon, Priestess | - |
| 4 | Lvl 3 Ninja, Were Bear, Dragon Fly, Rotting Corpse, Ogre, Huge Spider, Wererat, Boring Beetle, Gas Dragon, Priestess, Swordsman, Attack Dog, Gargoyle, Grave Mist, Dragon Puppy, Werewolf, Shade, Bishop, Minor Daimyo | - |
| 5 | Swordsman, Huge Spider, Attack Dog, Gargoyle, Grave Mist, Dragon Puppy, Werewolf, Shade, Bishop, Minor Daimyo | Lvl 5 Mage, Lvl 4 Thief, Killer Wolf, Spirit, Giant Spider, Weretiger, Medusalizard, Lvl 5 Priest, Lvl 6 Ninja, Lvl 7 Mage, Master Thief, Major Daimyo, High Priest, Champ Samurai, Arch Mage, Gaze Hound, Ogre Lord, Troll, Lifestealer, Nightstalker, Wyvern, Lvl 8 Priest, Lvl 10 Fighter, Lvl 7 Thief, Lvl 8 Ninja, Earth Giant, Lesser Demon, Chimera |
| 6 | Lvl 5 Mage, Lvl 4 Thief, Killer Wolf, Spirit, Giant Spider, Weretiger, Medusalizard, Lvl 5 Priest, Lvl 6 Ninja, Lvl 7 Mage | Master Thief, Major Daimyo, High Priest, Champ Samurai, Arch Mage, Gaze Hound, Ogre Lord, Troll, Lifestealer, Nightstalker, Wyvern, Lvl 8 Priest, Lvl 10 Fighter, Lvl 7 Thief, Lvl 8 Ninja, Earth Giant, Lesser Demon, Chimera, Fire Giant, Gorgon, Lvl 8 Bishop, Lvl 8 Fighter, Lvl 10 Mage, Thief, Master Ninja, Murphy's Ghost, Will O' Wisp, Bleeb |
| 7 | Weretiger, Medusalizard, Lvl 5 Priest, Lvl 6 Ninja, Lvl 7 Mage, Master Thief, Major Daimyo, High Priest, Champ Samurai, Arch Mage | Gaze Hound, Ogre Lord, Troll, Lifestealer, Nightstalker, Wyvern, Lvl 8 Priest, Lvl 10 Fighter, Lvl 7 Thief, Lvl 8 Ninja, Earth Giant, Lesser Demon, Chimera, Fire Giant, Gorgon, Lvl 8 Bishop, Lvl 8 Fighter, Lvl 10 Mage, Thief, Master Ninja, Murphy's Ghost, Will O' Wisp, Bleeb, Frost Giant, Fire Dragon, High Wizard |
| 8 | Master Thief, Major Daimyo, High Priest, Champ Samurai, Arch Mage, Gaze Hound, Ogre Lord, Troll, Lifestealer | Nightstalker, Wyvern, Lvl 8 Priest, Lvl 10 Fighter, Lvl 7 Mage, Lvl 7 Thief, Lvl 8 Ninja, Earth Giant, Lesser Demon, Chimera, Fire Giant, Gorgon, Lvl 8 Bishop, Lvl 8 Fighter, Lvl 10 Mage, Thief, Master Ninja, Murphy's Ghost, Will O' Wisp, Bleeb, Frost Giant, Fire Dragon, High Wizard, Hatamoto, Vampire, Greater Demon, Poison Giant, Dragon Zombie |
| 9 | Master Thief, Gaze Hound, Ogre Lord, Troll, Lifestealer, Nightstalker, Wyvern, Lvl 8 Priest, Lvl 10 Fighter, Lvl 7 Mage | Lvl 7 Thief, Lvl 8 Ninja, Earth Giant, Lesser Demon, Chimera, Fire Giant, Gorgon, Lvl 8 Bishop, Lvl 8 Fighter, Lvl 10 Mage, Thief, Master Ninja, Murphy's Ghost, Will O' Wisp, Bleeb, Frost Giant, Fire Dragon, High Priest, High Wizard, Hatamoto, Vampire, Greater Demon, Poison Giant, Dragon Zombie, Raver Lord, The High Master, Flack, Arch Mage, Maelific |
| 10 | Fire Giant, Gorgon, Lvl 8 Bishop, Lvl 8 Fighter, Lvl 10 Mage, Thief, Master Ninja, Murphy's Ghost, Will O' Wisp, Bleeb, Frost Giant, Fire Dragon, High Priest, High Wizard, Vampire, Greater Demon, Poison Giant, Dragon Zombie, Raver Lord, The High Master, Flack, Arch Mage, Maelific | Master Thief, Hatamoto |

### 7.4 Experience tables

Total experience needed to reach each level *(data)*. Each level after 13 adds the amount in the last row.

| Level | Fighter | Mage | Priest | Thief | Bishop | Samurai | Lord | Ninja |
|---|---|---|---|---|---|---|---|---|
| 2 | 1,000 | 1,100 | 1,050 | 900 | 1,200 | 1,250 | 1,300 | 1,450 |
| 3 | 1,724 | 1,896 | 1,810 | 1,551 | 2,105 | 2,192 | 2,280 | 2,543 |
| 4 | 2,972 | 3,268 | 3,120 | 2,674 | 3,692 | 3,845 | 4,000 | 4,461 |
| 5 | 5,124 | 5,634 | 5,379 | 4,610 | 6,477 | 6,745 | 7,017 | 7,826 |
| 6 | 8,834 | 9,713 | 9,274 | 7,948 | 11,363 | 11,833 | 12,310 | 13,729 |
| 7 | 15,231 | 16,746 | 15,989 | 13,703 | 19,935 | 20,759 | 21,596 | 24,085 |
| 8 | 26,260 | 28,872 | 27,567 | 23,625 | 34,973 | 36,419 | 37,887 | 42,254 |
| 9 | 45,275 | 49,779 | 47,529 | 40,732 | 61,356 | 63,892 | 66,468 | 74,129 |
| 10 | 78,060 | 85,825 | 81,946 | 70,227 | 107,642 | 112,091 | 116,610 | 130,050 |
| 11 | 134,586 | 147,974 | 141,286 | 121,081 | 188,845 | 196,650 | 204,578 | 228,157 |
| 12 | 232,044 | 255,127 | 243,596 | 208,760 | 331,307 | 345,000 | 358,908 | 400,275 |
| 13 | 400,075 | 439,874 | 419,993 | 359,931 | 581,240 | 605,263 | 629,663 | 702,236 |
| each level after 13 | +289,709 | +318,529 | +304,132 | +260,639 | +438,479 | +456,601 | +475,008 | +529,756 |

### 7.5 Bestiary

All 101 monster records *(data)*, with names from the original disk. **Lvl** is the monster's level (it drives spell resistance and hit chance); **HP** is its hit-point roll; **Attacks** lists the damage of each physical attack; **Sleep** says whether KATINO can affect the type at all (it still fails against level 5+); **XP** is the experience for one kill, computed with the game's own formula (including the original carry quirk) *(source)*, and is shared among the surviving party members; **Group** is the number that appear. Monster numbers matter only for the fixed encounters mentioned in the walkthrough (#77 Murphy's Ghost, #96 Werdna, #100 the level 4 guardians' leader).

| # | Name | Seen as | Type | Lvl | HP | AC | Attacks | Sleep | Specials | XP | Group |
|---|---|---|---|---|---|---|---|---|---|---|---|
| 0 | Bubbly Slime | Slime | Animal | 1 | 1d3+1 | 12 | 1 | no | - | 55 | 2d2 |
| 1 | Orc | Small Humanoid | Fighter | 1 | 1d4 | 10 | 1d4 | yes | resists fire | 235 | 3d2 |
| 2 | Kobold | Small Humanoid | Fighter | 2 | 2d3+1 | 8 | 1d2+1, 1d2+1 | yes | resists cold | 415 | 2d2+1 |
| 3 | Undead Kobold | Skeleton | Undead | 2 | 2d3+2 | 10 | 1d4+1 | no | resists fire/cold | 230 | 1d6+1 |
| 4 | Rogue | Scruffy Man | Thief | 2 | 2d5+1 | 10 | 1d4, 2d2+1 | yes | - | 380 | 1d4+1 |
| 5 | Bushwacker | Scruffy Man | Fighter | 3 | 3d6+1 | 8 | 1d6+1, 2d4+1 | yes | - | 620 | 1d4+1 |
| 6 | Highwayman | Man In Chain | Fighter | 3 | 3d4+2 | 6 | 1d2+1, 1d2+1, 1d2+1, 1d2+1 | yes | critical hits | 840 | 2d6 |
| 7 | Zombie | Weird Humanoid | Undead | 1 | 1d10+1 | 4 | 1d6 | no | paralyzes | 520 | 1d6+1 |
| 8 | Creeping Crud | Slime | Animal | 3 | 3d4 | 6 | 1d3+1 | no | poisons; resists cold | 550 | 1d6+1 |
| 9 | Gas Cloud | Gas Cloud | Enchanted | 2 | 2d4 | 10 | 1d4 | no | paralyzes; mage spells L2 | 350 | 2d4 |
| 10 | Lvl 1 Mage | Man In Robes | Mage | 1 | 1d4+1 | 4 | 2d2 | yes | mage spells L1 | 475 | 1 |
| 11 | Lvl 1 Priest | Priest | Priest | 1 | 1d8 | 5 | 1d8 | yes | priest spells L1 | 515 | 1d4+1 |
| 12 | Creeping Coin | Small Object | Enchanted | 1 | 1 | 4 | 1 | no | breath; calls for help; resists fire/cold | 920 | 9 |
| 13 | Lvl 1 Ninja | Kimonoed Man | Fighter | 2 | 2d4+2 | 5 | 1d4, 1d4, 1d4 | yes | critical hits | 600 | 2d4 |
| 14 | Vorpal Bunny | Rabbit | Animal | 3 | 3d6+2 | 6 | 1d6, 1d8 | no | critical hits; resists cold | 735 | 2d3+2 |
| 15 | Capybara | Giant Rodent | Animal | 4 | 4d4 | 8 | 1d10 | no | poisons | 520 | 2d4+1 |
| 16 | Giant Toad | Amphibian | Animal | 4 | 4d5 | 7 | 1d4, 1d6, 2d3+2 | no | poisons; resists fire | 795 | 2d2+4 |
| 17 | Coyote | Mangy Dog | Animal | 4 | 4d6 | 8 | 4d4 | no | - | 780 | 4d2 |
| 18 | Lvl 3 Priest | Priest | Priest | 3 | 3d8+1 | 4 | 1d8+2 | yes | poisons; priest spells L2 | 990 | 2d2+3 |
| 19 | Lvl 3 Samurai | Kimonoed Man | Fighter | 3 | 3d6+4 | 5 | 1d4+1, 1d6+1, 1d4+1 | no | mage spells L1 | 795 | 4d2 |
| 20 | Lvl 3 Ninja | Kimonoed Man | Fighter | 3 | 3d8 | 3 | 1d4, 1d4, 1d4, 1d4, 1d4 | no | poisons; critical hits | 1,360 | 2d4+2 |
| 21 | Were Bear | Bear | Animal | 5 | 5d8 | 6 | 3d6+1 | no | poisons; paralyzes; regen 1; resists cold | 1,320 | 2d3+2 |
| 22 | Dragon Fly | Fly | Dragon | 2 | 2d8 | 4 | 1d4, 1d4, 1d6 | yes | breath (fire); 20% magic resist; resists fire | 1,275 | 1d3+1 |
| 23 | Rotting Corpse | Weird Humanoid | Undead | 2 | 2d8 | 6 | 1d3, 1d3, 1d6 | no | paralyzes | 680 | 1d5 |
| 24 | Ogre | Ogre | Fighter | 4 | 4d8+1 | 5 | 2d6 | yes | - | 960 | 1d8 |
| 25 | Huge Spider | Insect | Insect | 2 | 2d8+2 | 6 | 1d6 | yes | poisons | 600 | 1d8 |
| 26 | Wererat | Wererat | Were | 3 | 3d8+1 | 6 | 1d8 | yes | - | 755 | 1d4 |
| 27 | Boring Beetle | Insect | Insect | 5 | 5d8 | 3 | 5d4 | no | - | 1,120 | 1d8 |
| 28 | Gas Dragon | Dragon | Dragon | 5 | 5d8 | 3 | 1d4, 1d4, 3d6 | no | breath (poison); mage spells L1 | 2,075 | 1d4 |
| 29 | Priestess | Priest | Priest | 3 | 3d8+1 | 4 | 1d6+2 | yes | priest spells L2 | 870 | 1d6 |
| 30 | Swordsman | Man In Armor | Fighter | 3 | 3d10 | 3 | 2d7 | yes | - | 960 | 1d6 |
| 31 | Huge Spider | Insect | Insect | 2 | 2d8+2 | 6 | 1d6 | yes | poisons | 600 | 1d8 |
| 32 | Attack Dog | Animal | Animal | 4 | 4d8 | 1 | 1d6 | yes | - | 1,120 | 1d6 |
| 33 | Gargoyle | Gargoyle | Enchanted | 4 | 4d8+4 | 5 | 1d3, 1d3, 1d6, 1d4 | no | 50% magic resist | 2,435 | 1d6 |
| 34 | Grave Mist | Unseen Entity | Undead | 4 | 4d8 | 4 | 1d4, 1d4, 1d8 | no | paralyzes | 1,080 | 1d6 |
| 35 | Dragon Puppy | Animal | Dragon | 5 | 5d10 | 4 | 1d10 | no | breath (cold) | 2,280 | 1d6 |
| 36 | Werewolf | Wolf | Were | 4 | 4d8+3 | 5 | 2d4, 2d4 | no | - | 975 | 1d6 |
| 37 | Shade | Unseen Entity | Undead | 3 | 3d8+3 | 7 | 1d4+1 | no | drains 1 lvl | 875 | 1d6 |
| 38 | Bishop | Priest | Priest | 4 | 4d8 | 4 | 1d10 | yes | mage spells L1; priest spells L3 | 1,135 | 1d6 |
| 39 | Minor Daimyo | Man In Armor | Fighter | 4 | 4d10 | 2 | 1d12 | yes | - | 1,200 | 1d6 |
| 40 | Lvl 5 Mage | Man In Robes | Mage | 5 | 5d4 | 10 | 1d4 | yes | mage spells L3 | 620 | 1d6 |
| 41 | Lvl 4 Thief | Man In Leather | Thief | 4 | 4d8+3 | 10 | 1d6, 2d6 | no | - | 740 | 1d6 |
| 42 | Killer Wolf | Animal | Animal | 6 | 6d8 | 0 | 2d4, 2d4 | no | - | 1,460 | 1d6 |
| 43 | Spirit | Unseen Entity | Mythical | 7 | 7d3+2 | 2 | 1d4 | no | poisons; regen 1; mage spells L3; 25% magic resist | 1,245 | 1d6 |
| 44 | Giant Spider | Insect | Insect | 4 | 4d8+4 | 4 | 2d4 | no | poisons | 960 | 1d6 |
| 45 | Weretiger | Animal | Were | 5 | 5d8 | 4 | 2d6, 2d6, 1d4 | yes | poisons; regen 1 | 1,405 | 1d8 |
| 46 | Medusalizard | Strange Animal | Mythical | 5 | 5d8 | 6 | 1d3 | no | stones | 1,040 | 1d6 |
| 47 | Lvl 5 Priest | Priest | Priest | 5 | 5d8 | 4 | 1d6+2 | no | priest spells L3 | 1,220 | 1d5 |
| 48 | Lvl 6 Ninja | Man In Black | Fighter | 6 | 6d10 | 6 | 1d6, 1d6, 1d6 | no | - | 1,520 | 1d5 |
| 49 | Lvl 7 Mage | Man In Robes | Mage | 7 | 7d4 | 8 | 1d4 | yes | mage spells L4 | 1,000 | 1d6 |
| 50 | Master Thief | Man In Leather | Thief | 4 | 4d6 | 4 | 1d6, 1d6, 2d6 | yes | - | 960 | 1d6 |
| 51 | Major Daimyo | Man In Armor | Fighter | 7 | 7d12 | 0 | 1d10, 1d4 | no | 20% magic resist | 2,340 | 1d5 |
| 52 | High Priest | Priest | Priest | 8 | 8d8 | 3 | 1d8+2 | no | priest spells L5 | 2,160 | 1d6 |
| 53 | Champ Samurai | Man In Armor | Fighter | 10 | 10d10 | 2 | 1d12+2 | no | mage spells L1 | 2,395 | 1d6 |
| 54 | Arch Mage | Man In Robes | Mage | 8 | 8d4+2 | 9 | 1d4 | no | mage spells L2 | 790 | 1d6 |
| 55 | Master Thief | Man In Leather | Thief | 6 | 6d6 | 3 | 1d8, 3d8 | no | - | 1,140 | 1d6 |
| 56 | Gaze Hound | Strange Animal | Animal | 4 | 4d8 | -1 | 1d2 | no | paralyzes | 1,235 | 1d5 |
| 57 | Ogre Lord | Ogre | Mage | 8 | 8d8 | 4 | 1d12 | no | regen 1; mage spells L3 | 1,790 | 1d5 |
| 58 | Troll | Strange Animal | Fighter | 6 | 6d8+6 | 4 | 1d4+4, 1d4+4, 1d4+4 | no | regen 3 | 1,720 | 1d3 |
| 59 | Lifestealer | Unseen Entity | Undead | 5 | 5d8+3 | 3 | 1d4 | no | drains 2 lvl; mage spells L3; priest spells L3; 20% magic resist | 2,240 | 1 |
| 60 | Nightstalker | Unseen Entity | Undead | 5 | 5d8+3 | 4 | 1d6 | no | drains 1 lvl; 25% magic resist | 1,475 | 2d3 |
| 61 | Wyvern | Strange Animal | Animal | 7 | 7d8+7 | 3 | 2d8, 1d6 | no | poisons | 1,540 | 1d6 |
| 62 | Lvl 8 Priest | Priest | Priest | 7 | 7d8 | 3 | 1d8 | no | priest spells L4 | 1,720 | 1d5 |
| 63 | Lvl 10 Fighter | Man In Armor | Fighter | 7 | 7d10 | 0 | 1d12, 1d12 | no | - | 1,900 | 1d6 |
| 64 | Lvl 7 Mage | Man In Robes | Mage | 7 | 7d4 | 8 | 1d4 | no | mage spells L5 | 1,240 | 1d6 |
| 65 | Lvl 7 Thief | Man In Leather | Thief | 7 | 7d6 | 4 | 1d8, 3d8 | no | - | 1,220 | 1d5 |
| 66 | Lvl 8 Ninja | Monk | Fighter | 8 | 8d4 | 4 | 2d6, 1d6 | no | critical hits | 1,020 | 1d3 |
| 67 | Earth Giant | Giant | Giant | 1 | 41 | 9 | 2d8, 2d8 | no | 85% magic resist | 20,435 | 1d5 |
| 68 | Lesser Demon | Demon | Demon | 10 | 10d8 | 4 | 2d6, 2d6, 1d3, 1d3, 1d4+4 | no | mage spells L3; calls for help; 60% magic resist | 5,100 | 1 |
| 69 | Chimera | Strange Animal | Animal | 9 | 9d6 | 2 | 1d3, 1d3, 1d4, 1d4, 2d4, 3d4 | no | breath (fire); resists fire | 3,515 | 1d4 |
| 70 | Fire Giant | Giant | Giant | 11 | 11d8+4 | 3 | 5d6 | no | resists fire | 2,115 | 1d4 |
| 71 | Gorgon | Strange Animal | Mythical | 8 | 8d8 | 2 | 2d6 | no | breath | 2,920 | 1 |
| 72 | Lvl 8 Bishop | Priest | Priest | 8 | 8d8 | 2 | 1d8+4 | no | mage spells L3; priest spells L4 | 2,060 | 1d6 |
| 73 | Lvl 8 Fighter | Man In Armor | Fighter | 8 | 8d10 | -1 | 1d12+2, 1d12+2 | no | - | 2,140 | 1d6 |
| 74 | Lvl 10 Mage | Man In Robes | Mage | 10 | 10d4 | 10 | 1d4 | no | mage spells L5 | 1,400 | 1d6 |
| 75 | Thief | Man In Leather | Thief | 9 | 9d6 | 4 | 1d8, 1d3, 3d8, 2d10 | no | - | 1,640 | 1d5 |
| 76 | Master Ninja | Man In Robe | Fighter | 10 | 10d4 | 3 | 1d10+3, 1d10+3, 1d10+3 | no | critical hits | 1,280 | 1d5 |
| 77 | Murphy's Ghost | Unseen Entity | Undead | 10 | 10d10+10 | -3 | 2 | yes | regen 1; 40% magic resist; resists fire/cold | 4,450 | 1 |
| 78 | Will o' Wisp | Unseen Entity | Enchanted | 10 | 10d8 | -8 | 2d8 | no | 95% magic resist | 42,840 | 1d2 |
| 79 | Bleeb | Strange Animal | Animal | 10 | 10d8 | 0 | 1d8+1, 1d8+1 | no | calls for help; resists fire/cold | 3,300 | 1d8 |
| 80 | Frost Giant | Giant | Giant | 1 | 1d8+50 | 6 | 3d10 | no | 95% magic resist; resists cold | 40,875 | 1d4 |
| 81 | Fire Dragon | Dragon | Dragon | 12 | 12d8 | -1 | 1d4, 1d4, 4d4 | no | breath (fire); mage spells L5 | 5,000 | 1d4 |
| 82 | High Priest | Priest | Priest | 11 | 11d8 | 2 | 1d8, 1d8 | no | priest spells L6 | 3,300 | 1 |
| 83 | High Wizard | Man In Robes | Mage | 12 | 12d4 | 4 | 1d4 | no | mage spells L6; resists fire | 2,395 | 1 |
| 84 | Master Thief | Man In Leather | Thief | 12 | 12d6 | 2 | 1d8, 5d8 | no | - | 1,935 | 1 |
| 85 | Hatamoto | Man In Robes | Fighter | 12 | 12d4 | -1 | 3d8, 3d8, 3d8 | no | critical hits | 1,600 | 1 |
| 86 | Vampire | Unseen Entity | Undead | 11 | 11d8 | -1 | 2d8, 1d4, 1d4 | no | paralyzes; drains 2 lvl; regen 1; mage spells L3; 20% magic resist | 3,330 | 1d4 |
| 87 | Greater Demon | Demon | Demon | 11 | 11d8 | -3 | 2d12, 1d6, 1d4, 1d4, 1d4 | no | poisons; paralyzes; regen 1; mage spells L5; calls for help; 95% magic resist | 44,090 | 1d6 |
| 88 | Poison Giant | Giant | Giant | 1 | 81 | 3 | 4d10 | no | breath (poison); 95% magic resist | 40,840 | 1d4 |
| 89 | Dragon Zombie | Dragon | Undead | 12 | 12d8 | -2 | 1d8, 1d8, 3d12 | no | breath; mage spells L5; 25% magic resist | 5,200 | 1d4 |
| 90 | Raver Lord | Man In Armor | Animal | 15 | 15d10 | 10 | 3d12, 3d12 | no | regen 2; mage spells L5; priest spells L4; resists fire | 4,155 | 1 |
| 91 | The High Master | Conehead | Fighter | 15 | 15d4 | -2 | 3d12, 3d12, 3d6 | no | critical hits; resists fire/cold | 3,000 | 1 |
| 92 | Flack | Strange Animal | Animal | 15 | 15d12 | -3 | 4d8+3 | no | stones; poisons; paralyzes; critical hits; breath (cold); resists fire/cold | 9,200 | 1 |
| 93 | Arch Mage | Man In Robes | Mage | 20 | 20d4 | 0 | 1d4 | no | mage spells L6 | 3,160 | 1 |
| 94 | Maelific | Unseen Being | Undead | 25 | 25d4 | -5 | 1d4, 1 | no | poisons; paralyzes; drains 3 lvl; regen 3; mage spells L7; 50% magic resist | 7,460 | 1 |
| 95 | Vampire Lord | Unseen Entity | Undead | 20 | 20d8 | -5 | 1d4 | no | paralyzes; drains 4 lvl; regen 4; mage spells L6 | 7,320 | 1 |
| 96 | W E R D N A | Man In Robes | Mage | 10 | 10d10+20 | -7 | 8d5, 8d5 | no | stones; poisons; paralyzes; critical hits; drains 4 lvl; regen 5; mage spells L7; priest spells L7; 70% magic resist; resists fire/cold | 15,880 | 1 |
| 97 | High Ninja | Man In Kimono | Fighter | 12 | 12d4 | -1 | 3d8, 3d8, 3d8 | no | critical hits | 1,600 | 1 |
| 98 | High Priest | Priest | Priest | 8 | 8d8 | 2 | 1d8+4 | no | priest spells L5 | 2,200 | 2 |
| 99 | Lvl 7 Mage | Man In Robes | Mage | 7 | 7d4 | 8 | 1d4 | yes | mage spells L4 | 1,000 | 2 |
| 100 | Lvl 7 Fighter | Man In Armor | Fighter | 7 | 7d10 | 0 | 1d12, 1d12 | no | - | 1,900 | 2 |

---

## 8. Tips & strategy

**Party building**
- Roll patiently. A bonus pool of 17+ (about one roll in eleven) is what makes Samurai and Lords possible from the start; the reroll costs nothing.
- Keep at least one Priest from the first day: DIOS/BADIOS at level 1, CALFO for chests at level 3, MAPORFIC at level 7, DI at level 9.
- A Thief with high Agility makes chests survivable early; at Agility 16 his Inspect is 95 % reliable *(source)*. Later a Ninja (or CALFO) takes over.
- High **Vitality** pays twice: more hit points per level and much better resurrection odds — 17+ makes a Temple raise of the dead certain *(source)*.
- Keep characters **young**. Every level-up checks each score against the character's age in years; a character in his twenties gains far more than he loses. Class changes (+5–7 years) and Temple visits (+up to a year) add up *(source)*.

**Exploration**
- Use **K** at any wall you suspect: secret doors (`S` on the maps) are invisible but kick open like ordinary doors *(source)*.
- The **level 1 robed man** at (9,19) is a free ride home to the castle.
- **DUMAPIC** whenever a spinner or darkness has confused you (not on level 10).
- Learn which levels have the elevator: the level 1 elevator (10,8) reaches levels 1–4, the express elevator (10,0) levels 4–9. Most later expeditions can start with an elevator ride.

**Combat**
- Lead with area spells: KATINO on levels 1–3, MAHALITO/MOLITO from level 5, LAHALITO/DALTO later — and **MAKANITO**, which kills every non-undead monster of level 7 or lower outright, without a save *(source)*. On levels 5–7 it ends most fights in one cast.
- Sleeping monsters take double damage; put the group your fighters are attacking to sleep, not the one you are ignoring.
- The back three party slots are safe from melee *(source)*; put the fragile Mage and the wounded there.
- **Run** from level drainers until you can kill them quickly (Shades on levels 3–4, Lifestealers, Nightstalkers, Vampires deeper).
- Use DISPEL on undead: Priests always, Bishops from level 4, Lords from level 9 *(source)*.

**Chests**
- CALFO first; if no Priest, let the Thief inspect; disarm only when you are sure of the name. A Teleporter trap scatters you on the current level, an Alarm brings more monsters, Anti-Mage/Anti-Priest traps can stone your casters *(source)*.
- On deep levels a wrong disarm hurts more: the Crossbow Bolt, Exploding Box, Splinters and Blades traps roll one die per maze level (d8, d8, d6 and d12 respectively) *(source)*.

**Money and items**
- Boltac pays half price only for **identified** items (1 gold otherwise), so identify before selling *(source)*.
- Uncursing destroys the item; there is no way to keep a cursed item's benefits *(source)*.
- Answer **N** when the game offers to *invoke the special power* of a Murasama Blade, Lord's Garb or Shuriken unless you accept a 50 % chance of losing it *(data)*.

**Common mistakes**
- Walking into the Temple with a low-Vitality corpse and no backup: a failed raise turns the dead to ashes and the ashes to *lost*.
- Casting MALOR with a typo: any square outside the 20 × 20 grid kills the whole party permanently *(source)*.
- Arriving at Werdna with full packs: the amulet can be lost *(source)*.
- Leveling at the Inn once per visit when the character has XP for three levels — stay three times.

---

## 9. Cheats & exploits (no trainer needed)

**Tags:** **[Verified]** — confirmed by two independent sources or by evidence from this game's own files; **[Reported]** — one source only. Several items below come from the reconstructed *Apple II* Pascal source; the IBM release was compiled from the same program but was not disassembled for this guide, so those are tagged [Reported] for this build unless something else confirms them.

### 9.1 Built-in cheat codes, debug modes and launch switches

No cheat codes, hidden debug menus or command-line switches are known for this release. WIZDOS takes only the disk-image names as arguments (`WIZDOS [disk1_image] [disk2_image]`) and its hotkeys (Ctrl+Alt to quit, Ctrl+Shift to choose a disk) are loader functions, not cheats *(data: WIZDOS banner)*. The game's own "cheat" text is defensive: the tavern prints `** WRITE-PROTECT CHEAT! **` if the character file cannot be written, a check against players who write-protected their disks to undo deaths *(source)* [Reported].

### 9.2 Gameplay exploits and bugs

**Murphy's Ghost — the classic experience farm.** [Verified] On level 1, searching the hooded statue at **(13,5)** summons Murphy's Ghost, and the square never runs out *(data: the square's search triggers monster #77 with no use limit; Wizardry Wiki walkthrough; CRPG Addict commenters describe grinding it)*. Its only attack does a flat **2 damage**, it is alone, and it is worth **4,450 experience** (computed from the game's experience formula and the ghost's statistics *(data, source)*). The tk421 walkthrough's own figure — about 1,463 experience each for six characters after killing two ghosts — is in line with that. The catches: AC −3 and 20–110 hit points with 1 HP regeneration, 40 % magic resistance and resistance to fire and cold, so it needs fighters with good to-hit — magic swords, Strength 18 — and some patience. Route: section 5.2.

**The level 4 guardians — a harder repeatable fight.** [Verified] The Monster Allocation Center fight (level-7 Fighters and Mages, High Priests, a High Ninja) has no use limit and is re-armed by stepping on the alarm square (10,15) *(data; source)*. A full guardian set (two level-7 Fighters, two level-7 Mages, two High Priests, one High Ninja) is worth about 11,800 experience in total *(computed from the game's formula)*, split among the survivors; the High Priests cast up to level-5 priest spells (BADI included) and the High Ninja can decapitate, so it is not free.

**The Bishop's identify bug ("press 9").** [Reported for this build] In the Pascal game the Bishop's *Identify what item (0 = exit)?* prompt accepts any key, because a test was written with OR instead of AND *(source: Labelle bug #001, quoting co-author Robert Woodhead; Let's Play Archive)*. Pressing a key other than 1–8 writes the identify result outside the item list: per Labelle, **9** gives the Bishop 100,000,000 experience, **S** gives the next character below him 100,000,000 experience and **J** gives that character 100,000,000 gold. How it works in the code: the "identified" flag of non-existent item slot 9 is the top word of the Bishop's experience; that flag is set (to 1, i.e. 100,000,000 XP) only when the identify roll succeeds (10 + 5 × level %), and a failed roll writes 0 there instead. Version caveats: the LPArchive author says the IBM PC version deliberately kept it while the 1990s *Ultimate Wizardry Archives* DOS release removed it (the game only beeps); an older revision of the Wikipedia article, still visible on Wikipedia mirrors, repeats that Woodhead declared the bug a "feature" for the IBM PC release, and the tk421 walkthrough warns that it "does not work in all versions" (not in the *Wizardry Archives*). A quick look at this IBM build's code did not find the same instruction sequence as the Apple build, so it is **not confirmed here** — try it only on a backup copy of `WIZ1.DSK`. Huge experience still has to be turned into levels one Inn stay at a time.

**Thieves Dagger → Ninja.** [Verified] The THIEVES DAGGER (item 83) in this release's data carries special power 17 and is always destroyed when the power is used *(data)*; in the game code power 17 sets the character's class to Ninja *(source)*. The code offers to invoke a carried item's special power when the character equips, and the "become Ninja" effect only changes the class — level, experience, hit points and known spells are kept *(source)*. So a Thief who finds one can become a Ninja without 17s in every score. The Apple code also does not check the bearer's class or alignment before offering the invocation; whether that lets any class use it on the IBM build is untested.

**Free guesses on five trap types.** [Reported] When a chest holds a Crossbow Bolt, Exploding Box, Splinters, Blades or Stunner trap, typing the *wrong* trap name in D)isarm does nothing at all — you can keep guessing among those five without setting it off, whereas a wrong name for any other trap triggers it *(source: Labelle bug #060/WC037, reported by "Reiska42", with the original code)*. If Inspect or CALFO points to one of those five and you are not sure, guessing is free.

**Unlimited quest items.** [Verified] The statue squares that give the Bronze Key, Silver Key, Bear, Frog and Gold Key are repeatable, and the level 4 room that gives the Blue Ribbon hands one out on every visit (the "already has one" check was only added in the fan release) *(data; source; the CRPG Addict mentions keeping spare ribbons on dummy characters)*. Handy if a key item is lost with a dead character.

**The Blue Ribbon is optional.** [Verified] With the Bear statuette you can take level 4's stairs (17,7) down to level 5, and the express elevator's buttons do not check for the ribbon — only the level 4 door in front of it does *(data: route analysis of the decoded maze)*.

**Free trip home from level 1.** [Verified] The robed man at level 1 (9,19) teleports the party to the castle every time *(data: message square of the "back to castle" type, no use limit; Wizardry Wiki)*.

**Rear monster groups are easier to hit.** [Reported] The original to-hit formula subtracts 3 per group number in the wrong direction, so groups 2–4 are 15 % per step easier to hit than group 1 *(source: Labelle bug #019/WC015)*.

**MONTINO silences for good; MAKANITO has no saving throw.** [Reported] Silenced monsters never recover in the original code *(source: Labelle bug #003/WC009)*, and MAKANITO kills every non-undead monster of level 7 or lower with no resistance roll *(source)*.

**Werdna can be "friendly".** [Reported] The flag that should stop a monster group from ever being friendly is ignored in the original code, so a Werdna encounter can open with "a friendly group…" *(source: Labelle bug #034/WC005; a CRPG Addict commenter mentions a friendly Werdna)*. Choose F)ight, or you leave without the amulet.

**Loss of treasure with full packs.** [Reported] The treasure item goes to a random party member and vanishes if that character carries eight items — keep a slot free on everyone *(source: Labelle bug #035/WC033)*.

**Teleporter chests on level 10.** [Reported] The CRPG Addict set off a chest's teleporter trap on level 10 and landed in Werdna's lair, skipping the gauntlet. The trap moves the party to a random square of the current level *(source)* — and level 10 is more than half solid rock, so treat this as a gamble, not a shortcut.

**Starting-gold farm.** [Reported] Create a batch of throwaway characters, move their starting gold to one "cashbag" with T)rade in camp, then delete them in the Training Grounds and repeat *(tk421 walkthrough, platform not stated)*. It works on the game's own rules: every new character arrives with 90–189 gold and the roster has 20 slots *(source)*, so each batch of five helpers is worth roughly 450–950 gold. Slow, but it pays for early armour.

**Famous tricks that are Apple II (or later-version) only.** These circulate as "Wizardry cheats" but do not apply as written to this IBM release:
- **Duplicating characters and items with the boot disk's Transfer utility**, and restoring "out" characters with its **Recover** utility, are Apple II scenario-disk utilities *(tk421; CRPG Addict commenters)*. No such utility has been found in this release. (The IBM program does have a code segment named `UTILITIE`, but in the Apple source that segment is the in-camp code for reading spell books, Bishop identification, KANDI, DUMAPIC and MALOR, not the disk utilities.) Copying `WIZ1.DSK` (9.3) does the same job.
- **Write-protecting the disk** to undo deaths is answered by the game itself (`** WRITE-PROTECT CHEAT! **`); with a disk image, the equivalent is simply restoring a copy.
- **Alignment changes from friendly monsters**, the **50,000-gold-and-keep-your-items** ending and the removal of the Bishop bug belong to the later *Wizardry Archives* releases *(tk421; LPArchive)*.

### 9.3 Save and file tricks

**Back up `WIZ1.DSK`.** [Verified] Everything the game remembers — the 20-character roster, every character's items and gold, Boltac's stock and the maze's used-up one-time events — is stored inside the disk image *(data: the roster and those counters are records in the image's `SCENARIO.DATA`, and the image file's date changes when you play; the Wizardry Wiki notes that original players duplicated their scenario disks for the same reason)*. Quit with Ctrl+Alt (or leave the game at the Edge of Town) and copy the file before:
- raising the dead at the Temple (a failure means ashes or a lost character);
- opening a deep-level chest with an unknown trap;
- MALOR, Werdna, and the final walk into the castle (which strips all equipment).
Restoring the copy is the modern version of the old disk-swapping trick. Copy only while WIZDOS is not running.

**Pulling the plug.** [Reported] On the Apple II, resetting or switching off mid-fight left the party flagged as *out* in the maze rather than dead; the boot disk's Utilities could *recover* such characters *(source: Labelle bug #037; CRPG Addict commenters)*. Quitting WIZDOS mid-maze leaves the same *out* flag (the tavern then answers `** OUT **`), and no recovery utility has been confirmed for this IBM release — so restore your backup instead of relying on this.

**Reroll at creation.** [Reported] The Training Grounds' **R)eroll** recreates a character from scratch, and the bonus-point pool is rolled anew each time; rolling until a 17–20 or 27–29 pool appears is how elite classes are made *(source; Labelle bug list #015 describes the same distribution)*. Nothing is lost by rerolling a brand-new character.

**Speed.** The **T)ime** command sets message delay (1–5000); a high DOSBox `cycles` value shortens the constant disk pauses. There are no difficulty settings.

For direct memory/save editing, see the [Wizardry I trainer](../Wizardry1Trainer/README.md).

---

## 10. Sources

**This release's files** (analysed for this guide; nothing copied into the repository):
- `WIZ1.DSK` from `C:\Temp\Scratch\Win31DOSBox\C-DRIVE\GAMES\WIZ1` — boot block, file directory, `SYSTEM.PASCAL` segment table, and `SCENARIO.DATA` (maze records, item records, monster records, encounter tables, experience tables). `WIZDOS.COM` banner text; `WIZ1.BAT`.

**Reconstructed source and bug research** *(source)*:
- Eric Labelle (Snafaru), *Wizardry Proving Grounds v3.x* project — re-engineered Pascal source by Thomas William Ewers on the project's disk images, per-fix READMEs and the *Coding Bugs and Issues* list: https://github.com/snafaru/Wizardry.Code and https://www.zimlab.com/wizardry/proving-grounds-v3/files/Wizardry-PG-Coding-Bugs-and-Issues-v3.2.pdf
- Original Apple II scenario disk (for message texts, item and monster names, and the byte comparison): Asimov archive, https://mirrors.apple2.org.za/ftp.apple.asimov.net/images/games/rpg/wizardry/wizardry_I/

**Community** *(community)*:
- Wizardry Wiki — game page and walkthrough (levels 1–4 landmarks): https://wizardry.wiki.gg/wiki/Proving_Grounds_of_the_Mad_Overlord and https://wizardry.wiki.gg/wiki/Wizardry:_Proving_Grounds_of_the_Mad_Overlord/Walkthrough ; spell list: https://wizardry.wiki.gg/wiki/Wizardry:_Proving_Grounds_of_the_Mad_Overlord/Spells
- Let's Play Archive, *Wizardry: Proving Grounds of the Mad Overlord* — updates 6, 8 and 9 (level 8 and 10 play, "The Breaking of Wizardry"): https://lparchive.org/Wizardry-Proving-Grounds-of-the-Mad-Overlord/
- The CRPG Addict, "Wizardry: Won! (Seriously)", March 2010, and its comments: https://crpgaddict.blogspot.com/2010/03/wizardry-won-seriously.html
- Wikipedia, *Wizardry: Proving Grounds of the Mad Overlord* (release history, IBM version on UCSD Pascal with an x86 interpreter): https://en.wikipedia.org/wiki/Wizardry:_Proving_Grounds_of_the_Mad_Overlord
- Hardcore Gaming 101, *Wizardry: Proving Grounds of the Mad Overlord*: https://www.hardcoregaming101.net/wizardry-proving-grounds-of-the-mad-overlord/
- tk421.net, *Wizardry I Walkthrough* (Bishop trick and its version caveat, Transfer/Recover utilities, starting-gold farm, Murphy's Ghost figures, *Wizardry Archives* differences): https://www.tk421.net/wizardry/wiz1walk.shtml
- Web searches made for this pass: the Bishop identify bug on the IBM PC; PC cheats and duplication tricks. MobyGames' trivia page appeared in the results but was not readable.

**Not used:** this repository's earlier `Wizardry1Trainer/docs/StrategyGuide.md` and the trainer's generated cluebook maps, whose maps, spell lists, command lists and class requirements do not match the game (see section 6 and below).

**Confidence legend.** *(data)* — read from this release's own files; *(source)* — from the reconstructed Apple II Pascal source, presumed identical in the IBM build; *(community)* — third-party write-ups. In section 9: **[Verified]** = two independent sources or this release's own data; **[Reported]** = one source only, or confirmed only for the Apple II code.

### Corrections to earlier material in this repo

These notes describe the trainer's material as it was committed before this guide was written; some of it is being revised separately.

- **The trainer's old strategy guide** (`Wizardry1Trainer/docs/StrategyGuide.md`):
  - **Maps and stairs were invented.** Its maps are symmetrical placeholder grids, and its "stair and elevator connections" table (party start at (10,1), level 1 stairs down at (3,17), an elevator on level 3 at (10,10) reaching "any previously visited level", Werdna and the amulet at (10,10) on level 10, the Blue Ribbon at (10,3), and stairs between every pair of levels) matches nothing in the scenario data. The real layout: level 1 stairs to the castle at (0,0) and down at (0,10); the **level 1 elevator at (10,8)** serves levels 1–4; the **express elevator at (10,0)** on levels 4–9 serves 4–9; level 8 has **no stairs**, so the express elevator is the only way on; level 10 is reached only by the **chute at (8,2) on level 9**; Werdna's room is at **(17,3)** (sections 5 and 6).
  - **Wrong spell system.** It said each school has 7 levels × 7 spells (98 in all) that are "memorised at camp or at the inn", and put DUMAPIC at mage level 2 as a stair detector. There are **21 mage and 29 priest spells (50)**, a character has a number of casts per spell *level*, and new spells are learned only when he levels up at the Inn, with a chance based on I.Q. or Piety (section 4.3).
  - **Wrong class requirements.** It gave the Samurai no Piety minimum (it needs PIE 10), the Lord AGI 12 with no Piety or Luck minimum (it needs PIE 12, AGI 14 and LUK 15, and must be Good), and the Ninja 15 in every score (it needs **17** in every score and Evil alignment). It also left out the alignment rules for Priests, Thieves, Bishops and Samurai (section 2.2).
  - **Wrong castle menu.** It listed (C)haracter, (G)ilgamesh's, (B)oltac's, (T)emple, (R)eview and (I)nn keys. The castle offers A)dventurer's Inn, G)ilgamesh's Tavern, B)oltac's Trading Post, Temple of C)ant and E)dge of Town; characters are created in the **Training Grounds**, reached from the Edge of Town; and there is **no Review Board** — levels are gained by staying at the Inn (sections 2.1 and 4.1).
  - It also called DUMAPIC a stair detector (a level-1 mage spell, it reports your position and facing) and said the Blue Ribbon is found by opening chests on level 4 (Trebor's voice hands it over at (11,10)).
- **The trainer's experience table** (`Wizardry1Trainer/src/Wizardry1Trainer/Game/GameFacts.cs`, `XpForLevel`: 0, 0, 1,000, 3,000, 6,000, 12,000 …, one list for every class) was invented. The scenario data has a separate table for each class — for example a Fighter needs 1,000 for level 2 and 1,724 for level 3, a Ninja 1,450 and 2,543 (section 7.4).
- **The generated cluebook's maps** (`cluebooks/Wizardry1-cluebook.html`) are placeholder layouts typed into the generator by hand (section 6).
