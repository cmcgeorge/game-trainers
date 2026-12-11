# Hillsfar — Clue Book & Strategy Guide

*Westwood Associates / Strategic Simulations, Inc. (SSI), 1989 · Covers: IBM PC DOS release, build v1.2 (`MAIN.EXE`, CGA/EGA/Tandy), run under DOSBox*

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

---

## 1. The game at a glance

### Premise

Your adventuring party has made camp outside **Hillsfar**, a trading city on the Moonsea in the
Forgotten Realms. The city's council has been overthrown by the merchant-mage **Maalthiir**, who
calls himself First Lord, and his mercenary **Red Plumes** enforce three rules at the gate: no
weapons, no magic except the First Lord's, and no training up levels inside the walls. You ride in
alone, report to your class's guild, and work for it — with your wits, your reflexes and a set of
lock picks rather than a sword.

### What kind of game it is

Hillsfar is not a Gold Box game, although it shares the AD&D rules, the character files and the
setting with *Pool of Radiance* and *Curse of the Azure Bonds*. There is no party, no tactical
combat and no spellcasting. SSI's own clue book describes it as **five arcade events** strung
together by quests:

| Event | What you do |
| --- | --- |
| **Riding** | Side-scrolling horse ride between camp, the city and the countryside; jump and duck obstacles |
| **Archery** | Tanna's Target Range — aim a drifting crosshair, allow for wind, ten shots |
| **Arena** | One-on-one staff fight against a sequence of sixteen gladiators |
| **Maze running** | Top-down timed looting of buildings, sewers, hedge mazes and ruins, with guards |
| **Lock picking** | Match picks to tumblers, left to right, against a timer |

Around those sit the city itself (a 3-D street view beside an overhead map), the pubs — where
almost every clue comes from — shops, a bank and your guild.

### How you win

Each of the four classes — Cleric, Fighter, Magic-User and Thief — has **three quests**, issued one
after another by that class's guild master (the Temple of Tempus for clerics). The game ships
exactly twelve quest scripts, four classes times three (this repo's teardown of `MAIN.EXE` found
the file-name template and the twelve files that match it). Finishing the third quest of your line
completes the game for that character; no further guild quests are offered, although you can keep
playing. Every quest is **linear**: each step must be done before the next clue appears, and a few
steps branch at random (§5).

A **multi-class** character does not get to choose: the clue book states that one of its classes'
quest lines is assigned at random when it enters Hillsfar, and it gets that line only.

### Where it sits in the saga

Hillsfar comes between *Pool of Radiance* (1988) and *Curse of the Azure Bonds* (1989). A
character can be **imported** from *Pool of Radiance*, played here, and **exported** to *Curse*.
Support for *Curse* characters (its `.GUY` transfer files) was added in the v1.2 release this guide
covers — the v1.2 program's own file-extension table lists `HIL`, `CHA`, `GUY` and `PRE`. Completing
Hillsfar quests gives a transferred character gold, experience and, players report, extra hit
points, and *Curse* has a few extra journal-style notes for characters who visited Hillsfar (§9.2).

### Versions

| Platform | Notes |
| --- | --- |
| **IBM PC (DOS)** | This guide. Build v1.2 (the version string is a literal in the program). CGA, EGA and Tandy graphics; PC speaker sound; 384 KB RAM; keyboard or joystick. Supports import from *Pool of Radiance* and, in v1.2, *Curse of the Azure Bonds*. |
| Commodore 64 | The clue book notes two differences from the IBM version: the rider's tunic colour shows your quest line (red Fighter, purple Thief, blue Cleric), and one Magic-User step is a chest in the Book Store rather than a talk with the owner. |
| Amiga, Atari ST | 1989 conversions (US Gold published the Amiga version in Europe). |
| NES, Famicom, PC-88/98 | Later conversions (1991–1993) with a substantially different presentation; nothing in this guide is checked against them. |

Character files do not move between platforms.

### Running it today

The DOS release runs well in DOSBox. Mount the game folder and run `HILLSFAR.BAT` (it prints a
short "there may be a delay" notice and starts `MAIN.EXE`). Before the title, the program asks two
questions:

| Prompt | Answer |
| --- | --- |
| Graphics mode — 1 CGA, 2 EGA/VGA, 3 Tandy | **2** for colour on any modern setup |
| Number of disk drives — 1 one drive, 2 two drives, 3 3.5-inch disk, 4 hard disk | **4** for a hard-disk or DOSBox install |

`INSTALLH.BAT` is the original floppy-to-hard-disk installer; you do not need it in DOSBox.

**Copy protection.** Boxed copies came with a *translation wheel*: the game shows an Espruar rune
(outer ring) and a Dethek rune (inner ring) plus a path, and you type the word that appears under
that path when the two runes are lined up. OldGames.sk hosts an interactive copy of the Hillsfar
wheel, and reports that three wrong answers end the program. The copy analysed for this repo's
trainer never raised the question at all, so whether you see it depends on your release. Answer it
from the wheel; nothing else is needed.

---

## 2. Getting started

### The camp menu

You start, and return between every trip, at **CAMP OPTIONS**. The v1.2 menu:

| Option | What it does |
| --- | --- |
| Ride current character to Hillsfar | Leave camp and play |
| Load a character to ride to Hillsfar | Load a saved `<name>.HIL` |
| Generate a Hillsfar character | Roll a new character |
| Save your current Hillsfar character | Write the character to disk — **the only save in the game** |
| Remove a Hillsfar character from disk | Delete a saved character |
| Load a pre-rolled character from disk | Load one of the four shipped characters |
| Transfer a character | Import a character from another SSI game |
| View current character | The character sheet |
| Quit to Dos | Exit |

(The printed manual, written for the floppy release, also lists *Make a Hillsfar save game disk*.)

**Save every time you are back at camp.** There is no save in the city or the countryside, and a
death means reloading from the last camp save.

### Creating a character

Generation runs race → gender → class → alignment → ability scores → name.

**Race.** Dwarf, Elf, Gnome, Half-elf, Halfling, Human. The manual's notes: dwarves can be fighters
and thieves at once; elves can be fighters, magic-users, thieves and any combination of those three
and have a better chance of finding hidden things; gnomes can be fighter, thief or fighter/thief;
half-elves can multi-class like elves; halflings resist magic; humans cannot multi-class but have
unlimited advancement. The creation screen only offers combinations the game allows, so trust it
over any list.

**Class.** The eleven legal combinations, as the character sheet abbreviates them (read out of the
program's class-name table):

| Single class | Two classes | Three classes |
| --- | --- | --- |
| Cleric | FTR/TH (Fighter/Thief) | FTR/MU/TH |
| Fighter | MU/TH (Magic-User/Thief) | CL/FTR/MU |
| Magic-User | FTR/MU (Fighter/Magic-User) | |
| Thief | CL/FTR (Cleric/Fighter) | |
| | CL/MU (Cleric/Magic-User) | |

No combination of Cleric and Thief exists. A multi-class character keeps a separate level in each
class and splits its experience between them.

**Alignment.** Any of the nine; the middle one prints as *True Neutral*. The manual says alignment
affects how non-player characters treat you. No quest step in the clue book depends on it.

**Ability scores** run 3–19 and are rolled; you can **re-roll as often as you like** before
accepting. Fighters with 18 Strength also roll an exceptional-strength percentile, shown as `18(nn)`.

**Name** — up to 15 characters. The save file is named after the first eight, so two characters
whose names start with the same eight letters will overwrite each other's save.

**Starting experience.** Every character — rolled or pre-rolled — starts with **25,000 experience
points**, which puts a single-class Cleric, Fighter or Magic-User at level 5 and a Thief at level 6
(checked against the four shipped pre-rolled files and a player-generated save). Multi-class
characters split the 25,000 and start lower in each class.

### What each ability actually buys you here

| Ability | Effect in Hillsfar |
| --- | --- |
| **Dexterity** | Steadies the archery crosshair (less drift). Drives thief skills. The single most useful score. |
| **Strength** | Arena damage per hit; makes thrown and shot weapons fly faster at the range, which means less wind drift and easier timing; forcing locks. |
| **Constitution** | Hit points, and natural healing: `1 + (Con − 14)`, minimum 1, maximum 6 hit points per game day (§4.2). |
| Charisma | Sometimes a factor in encounters with non-player characters (manual). |
| Intelligence, Wisdom | Class prerequisites. Of little use inside Hillsfar itself; they matter again if you export to *Curse*. |

### The four pre-rolled characters

Shipped as `CLERIC.PRE`, `FIGHTER.PRE`, `MAGICUSE.PRE` and `THIEF.PRE`. All four are male, human
and Lawful Good, with 25,000 experience.

| Name | Class / level | Str | Int | Wis | Dex | Con | Cha | HP | Gold |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Cleric | Cleric 5 | 18 | 13 | 18 | 18 | 18 | 11 | 37 | 470 |
| Fighter | Fighter 5 | 18(13) | 10 | 18 | 17 | 18 | 17 | 40 | 600 |
| Magic User | Magic-User 5 | 18 | 17 | 18 | 10 | 18 | 18 | 21 | 200 |
| Thief | Thief 6 | 18 | 15 | 13 | 18 | 14 | 10 | 24 | 440 |

They are perfectly good characters. The Magic User's Dexterity of 10 makes archery noticeably
harder; everyone else is well set up for their line.

### Importing a character

*Transfer a character* reads a character saved by another SSI game, copied into the Hillsfar
folder:

* **From *Pool of Radiance*** — *Pool* writes a transfer file (`.CHA`) only when you remove the
  character from the party in a training hall (Gold Box transfer guide).
* **From *Curse of the Azure Bonds*** (v1.2) — remove the character from the *Curse* party so it
  is stored on its own, bring it to Hillsfar, play, then add it back in *Curse* (described by a
  reader on the CRPG Addict blog).

Only one character goes into Hillsfar at a time. Names imported from *Pool* are upper case. Hillsfar
has no use for weapons, armour or magic items from the other game — its own inventory is knock
rings, healing potions, picks, a Rod of Blasting and quest items.

### Recommended builds

| Goal | Build |
| --- | --- |
| Easiest first game | **Thief** (pre-rolled is fine). Picks its own locks — so far fewer chests and doors to force — and its line has one arena fight and one archery gate. |
| Arena-heavy play | **Fighter** with high Strength. Each of its three quests can need an arena win, and exceptional Strength hits harder. Needs archery level 5 in quest 3, so want Dexterity too. |
| Least arcade-dependent | **Cleric**. No arena fight and no archery gate anywhere in its three quests. Lots of riding and maze looting instead. |
| Magic-User | Gets the **wand** at the range, by far the best archery weapon (fast and ignores wind) — useful, because its line has two archery gates and one arena win. |

Whatever the class, roll for **Dexterity** first, then Strength and Constitution. Pick a single
class if you want to choose your quest line.

### Your first hour

1. Generate (or load) a character and **save** at camp.
2. Ride to Hillsfar. Slow down before obstacles until you learn the trail.
3. You arrive at the **Stables** in the north-east corner of the city — also the only way out.
4. Walk the streets and learn the map. Find your **guild** (or the Temple of Tempus) and the
   **Bank**.
5. Talk to the master. Press **R** whenever you forget what he said.
6. Deposit spare gold at the Bank during the day (8 am – 3 pm).
7. Buy two or three healing potions and, if you are not a thief, some knock rings.
8. Do the first step of your quest, ride back to camp, and save.

---

## 3. Controls

The game is played with the keyboard (arrow keys / keypad) or a joystick. **Space** stands in for
the joystick fire button everywhere.

### In the city

| Key | Action |
| --- | --- |
| ↑ | Move forward |
| ← / → | Turn left / right |
| ↓ | Turn around 180° |
| **Space** | **Search / examine** the area in front of you — many quest steps are just this |
| **R** | Recall the last clue you were given |
| **P** | Drink a healing potion |
| **S** | Sound on / off |
| ← (Backspace) or **Esc** | Pause |

### Riding

| Key | Action |
| --- | --- |
| → | Speed up |
| ← | Slow down |
| ↑ | Jump (hay bales, ditches, holes, puddles, fences, bushes, stumps) |
| ↓ | Duck (birds, arrows) |
| Space | Fire the Rod of Blasting, if carried; take an unmarked trail when a **?** shows |

On the overland map, use the arrow keys to highlight a route and **Space** to ride it.

### Archery

| Key | Action |
| --- | --- |
| Arrow keys / keypad | Move the crosshair |
| Space | Shoot (with the bow, time the release against the strength bar) |

### Arena (fighting with a staff)

| Input | Action |
| --- | --- |
| ← | Block left |
| → | Block right |
| ← + Space | Attack left |
| → + Space | Attack right |
| ↑ | Special block |
| ↓ | Special attack |
| P | Drink a healing potion between rounds |

### Lock picking

| Key | Action |
| --- | --- |
| Arrow keys | Choose a pick |
| Space | Flip the pick to its other end |
| Enter | Try the pick on the current tumbler |
| **F** | Force the lock |
| **Z** | Use a knock ring |
| **E** | Leave the lock — only before you have tried any pick |

### Opening a lock without picks

When a non-thief (or a thief without picks) meets a locked door or chest, a menu appears instead of
the pick screen. Options not available to you are not shown:

| Option | Notes |
| --- | --- |
| Leave! Don't try to open this lock | Only offered until you try something else |
| Use physical strength to force it | Uses Strength; may set off a trap |
| Pick the lock with a small object | A stick or scrap of metal; may set off a trap |
| Use a knock ring to open the lock | Always works; uses up the ring |
| Use the magical Chime of Opening | Drops every tumbler at once; must be found first |

### Mazes and buildings

Arrow keys move. Bump into things to interact with them (chests, walls hiding secret doors). The
exit is a **stairway leading down**.

---

## 4. How the game works

### 4.1 Time and the clock

* **One game hour passes every 122 seconds of real time**, so a game day lasts about **49 real
  minutes**. The clock is driven by the computer's real-time clock, not by your actions, and only
  runs while you are playing — not while a menu is waiting for you. (Decoded from the game's clock
  routine in this repo's teardown.)
* The status panel shows `TIME: n am/pm`. Midnight is 12 am.
* **Rest** at your guild to pass time safely; the game tells you how many hours you slept.

**Opening hours** (from the manual; matching the program's own list of eighteen locations):

| Location | Open |
| --- | --- |
| Arena | 8 am – 11 pm |
| Archery range (Tanna's) | 8 am – 3 pm |
| Bank | 8 am – 3 pm |
| Book store | 8 am – 3 pm |
| **Castle** | **never** — break in |
| Cemetery | **12 am – 7 am** only |
| Temple of Tempus | always |
| Stables | always |
| Fighters' Guild | always (to fighters) |
| **Haunted Mansion** | **never** — break in |
| Healer shops | 8 am – 3 pm |
| **Jail** | **never** — break in |
| Mages' Guild | always (to magic-users) |
| Magic shops | 8 am – 3 pm |
| Mages' Tower | 8 am – 3 pm |
| **Pubs** | **5 pm – 7 am** |
| Sewers | always |
| Rogues' Guild | always (to thieves) |

Guilds are always open to their own class and always closed to everyone else. The daytime block
(8 am – 3 pm) and the pub block (5 pm – 7 am) barely overlap, so plan a day as either shops and
range, or pubs. Two quest steps need a building *while it is closed* (the Magic Shop and the Book
Store) — that means breaking in.

### 4.2 Hit points and healing

* You die at 0 hit points. Watch the `HP: current (max)` line on the status panel.
* **Natural healing** happens once every 24 game hours (about 49 real minutes):

| Constitution | 14 or less | 15 | 16 | 17 | 18 | 19 |
| --- | --- | --- | --- | --- | --- | --- |
| HP regained per game day | 1 | 2 | 3 | 4 | 5 | 6 |

* **Healing potions** — press **P** in the city, or between rounds in the arena. Bought from
  Healer shops and from street sellers; also found in chests. You can carry up to 99.
* **Healers** also sell a *cure critical wounds* spell for **500 gold**.
* The ways to die are few: traps, bad falls on the road, and above all a **fight to the death** in
  the arena after being caught for a serious crime. A bout you *choose* to fight ends when one side
  is knocked senseless, not dead.

### 4.3 Gold

* Gold comes mainly from **quest rewards**, then from chests, archery prizes and arena purses.
* **Carried gold is at risk**: passing out drunk, being thrown out of a pub, being robbed after
  losing your horse, and being caught in a maze can all cost some or all of it. **Gold in the Bank
  is never touched.**
* Typical prices players report: healing potions and knock rings around **240–250 gold** each.
  Street sellers also offer items and information; the information is often worthless.
* A few quest steps need gold in hand — a **donation** at the Temple (Cleric 3) and **500 gold or
  more carried** into the Dragon's Lair (Magic-User 2).

### 4.4 Experience and levels

You cannot train in Hillsfar, and you will rarely gain a level here — players report that the
experience on offer is small next to the 25,000 you start with. Experience comes from quest
rewards, archery levels (scaled by class) and arena wins. Players who transfer characters report
that what they gain here carries on into *Curse*.

### 4.5 Riding

* Choose a route on the overland map, then ride a side-scrolling trail. Jump (↑) obstacles, duck
  (↓) birds and arrows, and control speed with ← and →.
* **Crashing** risks losing the horse. How many crashes it takes depends on which horse you have
  (clue book) — the count resets on every trail:

| Horse | How to recognise it | Behaviour | Crashes before it bolts |
| --- | --- | --- | --- |
| **Pokey** | yellow bridle or light-blue saddle blanket | Slower; sometimes slows down by itself | **12** |
| **Faith** | white bridle or green saddle blanket | Does exactly what you tell it — the best horse | 10 |
| Lightning | blue bridle or light-cyan saddle blanket | Speeds up by itself | 7 |
| Jumper | orange bridle or brown saddle blanket | Jumps by itself, sometimes refuses | 5 |

  Players report you can swap horses at the Trading Post.
* If the horse bolts you can **walk on ahead**, **look for a horse**, **wait for a passer-by** (who
  takes you to the Trading Post) or **start walking back**. All of them leave you open to robbery.
* **Birds and arrows appear less often when you gallop at full speed.**
* **Rod of Blasting** — found in mazes; destroys obstacles (not birds or arrows) while riding; one
  rod at a time; 10–15 charges, then it disappears. Fire with Space.
* **Hidden trails.** Sometimes a **?** appears over your horse; press Space to leave the road. The
  clue book lists four: Hermit's Place → **Rock Quarry**, Ruins → **Wizard's Labyrinth**, Shipwreck
  → **Dead Dragon**, and Hillsfar → Big Tree. The first three places can be reached *only* that way.
  If a step sends you to one, ride the parent route until the ? shows.

### 4.6 Archery — Tanna's Target Range

* Pay the entry fee; **practice is free** but scores nothing. Rent a weapon and take **ten shots**
  to beat the scores on the posted list; beat a score to win its purse.
* **Dexterity** reduces crosshair drift. **Strength** makes the missile fly faster, which reduces
  wind drift and makes moving targets easier to time. Read the **windmill** for wind strength.
* Weapons (clue book):

| Weapon | Who | Speed | Wind | Verdict |
| --- | --- | --- | --- | --- |
| Sling | anyone; **the only choice for clerics** | slowest | slight | last resort |
| Dagger | anyone | faster than sling | slight | the best general choice |
| Darts | anyone | faster than dagger | heavy | only in calm air |
| Arrows | anyone | fastest | very heavy | needs careful strength-bar timing |
| **Wand** | **magic-users only** | very fast | **none** | by far the best |

* Targets: the **swinging** target scores least hanging straight down and most at the top of its
  swing; the big **spinning** target can only be hit when it faces you; the **swaying** target
  (moving toward and away from you) can only be hit when hanging straight down and is always worth
  the most. A **bird** counts only on head or body hits and is worth more at higher levels. The
  **mouse** is worth 2,500 points when it is standing up, and is never required. Tanna herself
  cannot be hit.
* There are **ten target levels** described in the clue book; targets stand still on the first few.
  (In the game engine at `0x13AF0`, the character's archery-range level at offset `+0x9F` is actually
  capped at **15**). The score list changes completely when you go up a level. Practise each new level
  once to learn what the targets are worth there.
* Range levels are what quests check: Fighter 1 (gain 2 levels), Magic-User 2 (reach level 3),
  Magic-User 3 (reach level 4), Thief 3 (gain about 4 levels) and Fighter 3 (reach level 5).

### 4.7 The Arena

* Open 8 am – 11 pm. You can enter to fight for money and fame, a quest can send you after a named
  opponent, or you can be thrown in as a punishment. Being **caught in the Castle always ends in
  the arena**, and so can a few street encounters and pub mishaps.
* Everyone fights with a **staff**. There are **sixteen** opponents in a fixed order, of four
  kinds — orc, minotaur, lizard man and knight. Strength decides how much damage your hits do.
* **Every opponent repeats an attack pattern.** Block first and watch; then strike as he *starts*
  his attack, from the same side he attacks from. A hit sometimes stuns, and a stunned opponent can
  be hit again immediately. Several opponents are stunned longer if you hit them straight after a
  particular move. The full list of patterns is in §7.
* Pub gossip (*Listen to gossip*) describes the tells of the first four opponents.
* Go in at full hit points, carry potions if you mean to fight more than one bout, and drink them
  between rounds.
* Losing a bout you entered voluntarily leaves you beaten but alive (players report at 1 HP); losing
  a punishment bout can kill you.

### 4.8 Mazes and buildings

* Each building, sewer, hedge maze or ruin has a **time bar** at the top of the screen.
* Guards (Red Plumes) and guardians appear as the bar runs down. **Being touched costs time, not hit
  points.** Players report guards appearing at about 30% and the exit becoming findable at about
  20%.
* The **exit is a stairway leading down**; it is hidden until late. Leave by it to keep what you
  found.
* When the bar is empty, the **next guard who touches you captures you**: you lose what you
  collected in that maze (one player reports that quest items and clues were kept) and may be
  sentenced to a fight to the death. **In the Castle, capture always means the arena.** Until a
  guard actually touches you, you can still reach the exit.
* Traps include teleporters; players report a **lever** in one chest per building that switches
  them off, and **scrolls of paralysis** that freeze the guards for a while.
* **Secret rooms.** Start in the **upper-left** part of the maze; the secret door is always in a
  **left-hand wall**, and you find it by walking into the wall. The clue book lists eight places
  with one: the **Castle, Mages' Tower, Haunted Mansion, Wizard's Labyrinth, Rogues' Guild, Mages'
  Guild, Fighters' Guild and Temple of Tempus**. Several quest items are only in secret rooms.
* People going about their business in a building do not react to you looting around them.

### 4.9 Locks, chests and picks

* **With picks** (a thief, or anyone travelling with a hired NPC thief): pick the tumblers **one at
  a time, left to right**. Choose the pick whose end matches the tumbler, flip it (Space) if the
  other end is the right one, and press Enter. A wrong pick or wrong end may **break** it. A
  **jammed** tumbler needs several pushes and breaks picks more often. You have a short time limit,
  and running out — or putting the wrong pick into a trapped lock — almost certainly sets off the
  trap. **F** forces, **Z** uses a knock ring, **E** leaves (only before your first try).
* A set of picks is **ten picks** in a pouch; buy or replace them at your guild (repairs are priced
  per broken pick). The clue book's advice: memorise where each pick sits, and you will find that
  some pick ends are never needed.
* **Without picks**, use the menu in §3. Forcing is quick but can set off traps (one player put it
  at roughly three successes in four, and you may simply try again). Knock rings always work and
  are consumed.
* **Hire a rogue.** An NPC thief sometimes offers to pick your locks for **half of the gold you
  find**. Take the offer if you are not a thief. He may disappear partway through; resting at your
  guild or entering the arena also ends the arrangement. With a thief along you meet more locked
  chests.
* The **Chime of Opening** is in the secret room of the **Wizard's Labyrinth (sixth chest)**; if it
  breaks, another can be found in the same place (clue book).
* The manual's hint for the **Jail**: pick the first few tumblers, then press **F** to force the
  last one.

### 4.10 Pubs

The four pubs are the **Dragon's Lair**, the **Rat's Nest**, the **Hydra's Den** and the
**Bugbear's Cave**, all open 5 pm – 7 am. Pubs are where nearly every clue comes from.

* **Listen to gossip** is the key action. Some gossip is false. If a clue you expect does not come,
  **buy a drink first and then listen** — several times if necessary — until someone "notices"
  you.
* When a quest step just says "a pub", any of these also produces the clue: hide in the shadows or
  pick pockets (thief), charm the barmaid (magic-user), give free healings (cleric), buy the house a
  round, buy the barmaid a drink, or offer her gold for information.
* Everyone can also buy a drink (pink lemonade, beer, wine, whiskey) or a meal, gamble, leave a tip,
  arm-wrestle, carve initials, guzzle drinks, brag, climb the walls, charm the barmaid, buy her a
  drink, give gold for information or complain to her. Thieves can also **pick the cellar door**,
  magic-users can **sleep everyone, perform illusions or start a fire**, and clerics can **bless the
  barmaid, donate to the poor or chant**.
* **Drink in moderation.** Guzzling walks you from light-headed through the room spinning to passing
  out, and you wake up without your gold. A meal soaks up some of it. Being thrown out can cost half
  your gold, and hanging around after that can land you in the arena.

### 4.11 Shops and street encounters

* **Magic shops** — buy and sell knock rings; talk to the owner. Quest steps visit one after hours.
* **Healers** — potions and the 500-gold *cure critical wounds*. There is more than one; two quest
  steps name the one in the south-west of the city.
* **Book Store** — read a book; talk to the owner.
* **Bank** — deposit, withdraw, check your balance.
* **Street strangers** sell knock rings, potions and information. A mage called **Wak Rathar**
  offers to show you a trick: sometimes it leaves a pile of gold in front of you, sometimes it
  leaves you in the arena.

### 4.12 How quests progress

* Talk to the master → follow the lead → search, loot or win → report back. The master gives you
  the next lead only when the current step is done; "the guild master is not in" usually means you
  have skipped a step.
* **Search** (Space) in the street outside buildings. Several steps are nothing more than searching
  outside the right door.
* Quest items are always found **in chests**, even when the item is something lying about. The clue
  book identifies them by number ("the 2nd chest"), which appears to count chests in the order you
  open them — when in doubt, open every chest.
* Press **R** to see your last clue.

---

## 5. Walkthrough

> **Full spoilers.** Every quest, step by step.

The order and chest numbers below follow **SSI's official clue book** (Bret Berry & Westwood
Associates), cross-checked against the *Hillsfar Playing Guide* text (headed "US Gold/SSI", author not
credited) found with this copy of the game as `hillsfar.sol`. Where the two disagree, both are
given. "Master" means your own guild master. "Talk" in a shop means *Talk to the owner*. Chest
numbers count the chests in the order you open them.

### 5.1 Thief — the Rogues' Guild

The thief line follows **Swipe**, the Rogues' guildmaster, and his feud with a rival gang, the
**Grey Wolves**.

**Thief Quest 1**

| # | Where | Do this | Result |
| --- | --- | --- | --- |
| 1 | Rogues' Guild | Talk to the master | First lead |
| 2 | Magic Shop | Talk to the owner | Lead to the sewers |
| 3 | Any sewer | Open the **1st chest** (unlocked) | **Poison fungus** |
| 4 | Rogues' Guild | Talk to the master | |
| 5 | Hermit's Place | Open the **2nd chest** | **Misty white liquid** |
| 6 | Rogues' Guild | Talk to the master | Quest 1 complete |

**Thief Quest 2**

| # | Where | Do this | Result |
| --- | --- | --- | --- |
| 1 | Rogues' Guild | Talk to the master | |
| 2 | Any pub | Listen to gossip | Rumour of a stolen **amulet** and a thief hiding in the sewers |
| 3 | Sewer | Open the **1st locked chest** | Pieces of an old **note** |
| 4 | **Dragon's Lair** | Listen to gossip | News of the **Hut** |
| 5 | Hut (countryside) | Open chests | Hint about picking a pub's cellar door |
| 6 | Any pub | **Do not** pick the cellar door — listen to gossip | |
| 7 | **The sewer in the north-west of the city** | Open the **5th locked chest** | A **dead thief** |
| 8 | Rogues' Guild | Talk to the master | |
| 9 | Temple of Tempus — **secret room** | Open the **4th locked chest** | You find the amulet — and it is taken from you |
| 10 | **Healer in the south-west** | Talk to the owner | |
| 11 | Hermit's Place | Open chests | The **Hermit's diary** |
| 12 | Rock Quarry (hidden trail from the Hermit's Place) | Open chests | A **rusty pick** |
| 13 | **Castle — secret room** | Open the **7th chest** | **The amulet** |
| 14 | Rogues' Guild | Talk to the master | Quest 2 complete |

Step 13 is the dangerous one: being caught in the Castle always means the arena. Go in with full
hit points, find the secret room early, and leave with time in hand.

**Thief Quest 3**

| # | Where | Do this | Result |
| --- | --- | --- | --- |
| 1 | Rogues' Guild | Talk to the master | |
| 2 | **Magic Shop, while it is closed** | Break in; open the **4th chest** | A **wolf's-head pick** |
| 3 | Any pub | Listen to gossip | Hint about the Trading Post |
| 4 | Trading Post | Talk to the trader | |
| 5 | Any pub | Listen to gossip | Hint about **Ottis**, an orc who fights in the arena |
| 6 | Arena | **Defeat Ottis** (opponent 5) | |
| 7 | **Bugbear's Cave** | Have a drink and listen to gossip — it may take a while | |
| 8 | Archery range | Go up **about four levels** until Tanna gives you the hint | |
| 9 | Street | **Search outside the Temple of Tempus** | You meet the Grey Wolves' thieves |
| 10 | Mages' Tower — **secret room** | Open chests | The **Book of Arcane Lore** |
| 11 | Street | **Search outside the Dragon's Lair at 4 am** | The Grey Wolves again |
| 12 | Rogues' Guild | Talk to the master | |
| 13 | Any pub | Listen to gossip | |
| 14 | **Dead Dragon** (hidden trail from the Shipwreck) | Open the **5th locked chest** | A **claw-shaped pick** |
| 15 | Street | Search outside the Dragon's Lair (any time) | Next message |
| 16 | Rogues' Guild | Talk to the master | Thief line complete |

*Discrepancies:* the Playing Guide puts step 9 **outside your own guild** rather than outside the
Temple of Tempus, and step 11 at **4 pm** rather than 4 am. Follow the clue book first; if nothing
happens, try the other. One player who finished this line reports a reward of 20,000 gold and a
*Ring of Wishes* that added 9 hit points.

### 5.2 Fighter — the Fighters' Guild

The fighter line involves **Jared**, a friend of the minotaur Taurus, **Hector Sams**, and the
woman **Ariana**.

**Fighter Quest 1**

| # | Where | Do this | Result |
| --- | --- | --- | --- |
| 1 | Fighters' Guild | Talk to the master | |
| 2 | Archery range | **Gain at least two levels** | Next clue |
| 3 | Fighters' Guild | Talk to the master | |
| 4 | Arena | **Defeat the Red Minotaur** (opponent 2) | |
| 5 | Fighters' Guild | Talk to the master | |
| 6 | Cemetery (12 am – 7 am) | Open the **1st chest** (unlocked) | Hint about the Jail |
| 7 | **Jail** (break in) | Open the **2nd chest** (unlocked) | The **documents** |
| 8 | Fighters' Guild | Talk to the master | Quest 1 complete |

For the Jail door: pick the first tumblers, then force the last with **F**.

**Fighter Quest 2** — this quest branches. Which way you go depends on your choices and on the
leads the game gives you; press **R** to check where it is sending you.

| # | Where | Do this | Then |
| --- | --- | --- | --- |
| 1 | Fighters' Guild | Talk to the master | 2 |
| 2 | Street | **Search outside the Castle** | Either 3 (Rat's Nest) or 9 (Cemetery) |
| 3 | **Rat's Nest** | Listen to gossip — hint about the sewers | 4 |
| 4 | Any sewer | The **4th (or perhaps 8th) chest** holds a **beggar** with an arena hint | 5 |
| 5 | Arena | **Defeat Ottis** the orc (opponent 5) | 6 |
| 6 | Hermit's Place | Open chests — a **poster** | 7 |
| 7 | Rat's Nest | **Buy the barmaid a drink** | 8 |
| 8 | Haunted Mansion — **secret room** | Find **Jared** and decide whether to help him | Help → 15; refuse → 17 |
| 9 | Cemetery (12 am – 7 am) | Meet **Maalthiir's daughter**; decide whether to help her | Help → 10; refuse → 3 |
| 10 | Shipwreck | **5th chest** — a **letter** | 11 |
| 11 | **Hydra's Den** | Buy the barmaid a drink | 12 |
| 12 | Hermit's Place | **6th chest** — a hint pointing to the Haunted Mansion | 13 |
| 13 | Haunted Mansion — **secret room** | Find **Jared** and help him | 14 |
| 14 | Mages' Tower — **secret room** | Find **the princess's jewels** | 15 |
| 15 | **Bugbear's Cave** | Buy the barmaid a drink | 16 |
| 16 | Trading Post | Talk to the trader | 17 |
| 17 | Fighters' Guild | Talk to the master | Quest 2 complete |

The Haunted Mansion's secret room is in its upper-left part, behind a left-hand wall. The Playing
Guide's route is the short branch — 1, 2, 3–8, help Jared, then straight to the guild.

**Fighter Quest 3**

| # | Where | Do this | Result |
| --- | --- | --- | --- |
| 1 | Fighters' Guild | Talk to the master | |
| 2 | Street | **Search next door to the Stables** | You meet **Hector Sams** |
| 3 | Cemetery (12 am – 7 am) | Open the **4th chest** | A **map** |
| 4 | Big Tree | Open the **2nd chest** | A **body** |
| 5 | Archery range | **Reach range level 5 or higher** (the hardest archery gate in the game) | |
| 6 | Fighters' Guild | Talk to the master | |
| 7 | Arena | **Defeat Taurus** (opponent 6) | |
| 8 | Any pub | Listen to gossip | Hint about the Healer |
| 9 | **Healer in the south-west** | Talk to the owner | |
| 10 | Rock Quarry (hidden trail from the Hermit's Place) | Open the **3rd chest** (unlocked) | A **bonnet** |
| 11 | Fighters' Guild | Talk to the master | |
| 12 | Any pub | Listen to gossip | Something about the guild |
| 13 | Fighters' Guild | Confront the master | |
| 14 | Ruins | Open the **6th chest** (unlocked) | **Ariana** |
| 15 | Fighters' Guild | Talk to the master | Fighter line complete |

*Discrepancy:* the Playing Guide sends you to the Healer in the **south** of the city at step 9; the
clue book says **south-west**, the same shop as Thief Quest 2.

### 5.3 Magic-User — the Mages' Guild

**Magic-User Quest 1**

| # | Where | Do this | Result |
| --- | --- | --- | --- |
| 1 | Mages' Guild | Talk to the master | |
| 2 | Trading Post | Talk to the trader | |
| 3 | **Dead Dragon** (hidden trail from the Shipwreck) | Open chests | The **squid's remains** |
| 4 | Magic Shop | Talk to the owner | |
| 5 | Dead Dragon | Open chests | Hint about the Hydra's Den |
| 6 | **Hydra's Den** | Listen to gossip | Hint about the trader |
| 7 | Trading Post | Talk to the trader | |
| 8 | Magic Shop | Talk to the owner | |
| 9 | Mages' Guild | Talk to the master | Quest 1 complete |

**Magic-User Quest 2**

| # | Where | Do this | Result |
| --- | --- | --- | --- |
| 1 | Mages' Guild | Talk to the master | |
| 2 | Trading Post | Talk to the trader | |
| 3 | Book Store (8 am – 3 pm) | **Talk to the owner** (on the C64 it is the first chest instead) | |
| 4 | Magic Shop | Talk to the owner | Hint about the archery range |
| 5 | Archery range | **Reach range level 3** | |
| 6 | **Hydra's Den** | Have a drink and listen to gossip | Clue about the Ruins |
| 7 | Ruins | Open the **6th chest** | A **gold pendant** |
| 8 | Hydra's Den | **Charm the barmaid** | |
| 9 | **Dragon's Lair** | **Charm the barmaid** — with **at least 500 gold on you** | |
| 10 | Mages' Guild | Talk to the master | Quest 2 complete |

Withdraw the 500 gold from the Bank during the day before step 9.

**Magic-User Quest 3** — the clue book warns that this quest takes **random paths**. The game tells
you which branch you are on; follow the clue (press **R**) rather than a fixed list.

| # | Where | Do this | Then |
| --- | --- | --- | --- |
| 1 | Mages' Guild | Talk to the master — he says you look tired | Rest, then 2 |
| 2 | Mages' Guild | Talk to the master | Randomly 3 (Magic Shop) or 4 (Book Store) |
| 3 | **Magic Shop, while closed** | **2nd chest** — a **reddish liquid** | 5 (guild) or 6 (quarry) |
| 4 | **Book Store, while closed** | **4th chest** | 7 (Dragon's Lair) or 6 (quarry) |
| 5 | Mages' Guild | Talk to the master | 8 |
| 6 | Rock Quarry | Open chests | 8 |
| 7 | Dragon's Lair | Buy the barmaid a drink | 8 |
| 8 | Archery range | **Reach range level 4** | 9 |
| 9 | **Wizard's Labyrinth** (hidden trail from the Ruins) | **2nd chest** | 10 |
| 10 | Mages' Tower — **secret room** | **1st chest** | 11, 12 or 13 |
| 11 | Ruins | **2nd chest** | 14 |
| 12 | The Hut | **2nd chest** | 14 |
| 13 | Hermit's Place | **2nd chest** | 14 |
| 14 | Arena | **Defeat Taurus** (opponent 6) | 15, 16 or 17 |
| 15 | Any pub | Charm the barmaid | 18 |
| 16 | Mages' Guild | Talk to the master | 18 or 19 |
| 17 | Cemetery (12 am – 7 am) | **6th chest** | 18 |
| 18 | Shipwreck | **7th chest** | 20 |
| 19 | **Rat's Nest** | Buy the barmaid a drink | 20 |
| 20 | Haunted Mansion — **secret room** | **2nd chest** | 21 |
| 21 | Mages' Guild | Talk to the master | Magic-User line complete |

While you are in the Wizard's Labyrinth, find its secret room as well: the **Chime of Opening** is
in its sixth chest.

### 5.4 Cleric — the Temple of Tempus

**Cleric Quest 1**

| # | Where | Do this | Result |
| --- | --- | --- | --- |
| 1 | Temple of Tempus | Talk to the master | |
| 2 | Trading Post | Talk to the trader | |
| 3 | Big Tree | Open the **1st chest** (unlocked) | A **dead man** |
| 4 | Temple of Tempus | Talk to the master | |
| 5 | Trading Post | Talk to the trader | |
| 6 | Hermit's Place | Open chests | The **holy scriptures** |
| 7 | Temple of Tempus | Talk to the master | Quest 1 complete |

**Cleric Quest 2**

| # | Where | Do this | Result |
| --- | --- | --- | --- |
| 1 | Temple of Tempus | Talk to the master | |
| 2 | Any sewer | Open the **1st chest** (unlocked) — a little man is inside. **Do not hand him to the Red Plumes**; show him mercy | Lead to the Dragon's Lair (turning him in loses it) |
| 3 | **Dragon's Lair** | Buy a meal if you like, and listen to gossip | Talk of the Haunted Mansion |
| 4 | Haunted Mansion (break in) | Open the **2nd chest** (unlocked) | A **note** |
| 5 | Hut | Open the **1st unlocked chest** | An **old man** with a hint |
| 6 | Ruins | Open the **1st unlocked chest** | **Magical incense** |
| 7 | Temple of Tempus | Talk to the master | Quest 2 complete |

**Cleric Quest 3**

| # | Where | Do this | Result |
| --- | --- | --- | --- |
| 1 | Street | Rest, then **search outside the Temple** | First clue |
| 2 | Temple of Tempus | Talk to the master; you must eventually make the **donation** to **Serson** | |
| 3 | Mages' Tower (8 am – 3 pm) | Open the **8th chest** | A **wand with blue runes** |
| 4 | Temple of Tempus | Talk to the master | |
| 5 | Street | **Search right outside the Temple** again | Message to go to the Rat's Nest |
| 6 | **Rat's Nest, at 8, 9 or 10 pm** | Listen to gossip | You meet a woman, **Dalma** |
| 7 | Rat's Nest, **the next day** | Listen to gossip | |
| 8 | Temple of Tempus | Talk to the master | |
| 9 | Rat's Nest | Listen to gossip | |
| 10 | Temple of Tempus | Talk to the master | |
| 11 | Rock Quarry (hidden trail from the Hermit's Place) | Open the **3rd unlocked chest** | Dalma, dead — and a hint about a mansion |
| 12 | Haunted Mansion | Open the **6th chest** | **Tina's ring** |
| 13 | Temple of Tempus | Talk to the master | Cleric line complete |

### 5.5 After the third quest

Once your line is finished, the guild has no more work for that character. Ride back to camp,
**save**, and — if you came from *Pool of Radiance* or *Curse* — take the character on to *Curse of
the Azure Bonds*. You can bring another character (a different class, or another member of your
*Curse* party) to Hillsfar to play another line.

---

## 6. Maps

**No maps are reproduced in this guide.** The schematic "district" maps generated for this repo's
Hillsfar cluebook were checked and rejected: they are hand-drawn placeholder grids with no source
in the game's data, and they show places the game does not have (a dock district, a bandit camp,
weapon merchants). The trainer folder carries no other map, and the overland sketch in the trainer's
own strategy guide is likewise unsourced, so it is not used either.

What you can rely on:

* **In the city**, the right-hand half of the screen *is* the map: an overhead plan with you on it.
  It is unlabelled, so learn the landmarks on foot. The message window sits at the bottom of the
  screen while you are in the northern half of the city and at the top in the southern half — a
  handy way to tell where you are.
* You arrive at the **Stables in the north-east corner**, marked by a flashing arrow; that is also
  the only way out.
* Quest steps name a **sewer in the north-west** and a **Healer in the south-west**. One player
  notes that the Fighters' Guild's front door is round the back of the building, and that on the
  city map printed for the digital re-release the building labelled JAIL is not the jail — check
  the zoomed-in inset.

### Overland routes

| From | To | How |
| --- | --- | --- |
| Camp | Hillsfar | Road — the only route out of camp |
| Hillsfar | Trading Post, Hermit's Place, Hut, Ruins, Shipwreck, Big Tree | Roads and marked paths, chosen on the overland map |
| Hillsfar | **Big Tree** | Also an unmarked trail |
| **Hermit's Place** | **Rock Quarry** | Unmarked trail only |
| **Ruins** | **Wizard's Labyrinth** | Unmarked trail only |
| **Shipwreck** | **Dead Dragon** | Unmarked trail only |

Watch for the **?** over your horse on those three parent routes and press Space.

---

## 7. Reference

### 7.1 City locations

The program's own list of eighteen locations, with what each is for.

| Location | Hours | Why you go |
| --- | --- | --- |
| Stables | always | Arrival point; the only way out of the city |
| Temple of Tempus | always | Cleric guild; secret room (Thief 2) |
| Fighters' Guild | always | Fighter guild; secret room |
| Mages' Guild | always | Magic-User guild; secret room |
| Rogues' Guild | always | Thief guild; secret room |
| Pubs (4) | 5 pm – 7 am | Gossip, drink, food, gambling |
| Bank | 8 am – 3 pm | Keep your gold safe |
| Magic shop | 8 am – 3 pm | Knock rings; break in after hours for Thief 3 and Magic-User 3 |
| Healer | 8 am – 3 pm | Potions, *cure critical wounds* (500 gp) |
| Book store | 8 am – 3 pm | Magic-User 2 and 3 |
| Archery (Tanna's Target Range) | 8 am – 3 pm | Prizes; range levels gate five quest steps |
| Arena | 8 am – 11 pm | Purses; three quest lines need wins |
| Mages' Tower | 8 am – 3 pm | Maze with a secret room (Cleric 3, Thief 3, Fighter 2, Magic-User 3) |
| Cemetery (game spelling *Cemetary*) | 12 am – 7 am | Fighter 1–3, Magic-User 3 |
| Sewer | always | Several entrances; Thief 1–2, Cleric 2, Fighter 2 |
| Haunted Mansion | never | Break in; secret room |
| Jail | never | Break in; Fighter 1 |
| Castle | never | Break in; secret room (Thief 2); capture means the arena |

### 7.2 Countryside locations

| Place | Reached by | Used in |
| --- | --- | --- |
| Camp | start | Save, character sheet |
| Trading Post | road | Thief 3; Fighter 2; Magic-User 1, 2; Cleric 1; horse swaps |
| Big Tree | road or hidden trail from Hillsfar | Cleric 1, Fighter 3 |
| Hermit's Place | road | Thief 1, 2; Fighter 2; Magic-User 3; Cleric 1 |
| Rock Quarry | hidden trail from the Hermit's Place | Thief 2, Fighter 3, Magic-User 3, Cleric 3 |
| Hut | road | Thief 2, Magic-User 3, Cleric 2 |
| Ruins | road | Fighter 3, Magic-User 2, 3, Cleric 2 |
| Wizard's Labyrinth | hidden trail from the Ruins | Magic-User 3; Chime of Opening |
| Shipwreck | road | Fighter 2, Magic-User 3 |
| Dead Dragon | hidden trail from the Shipwreck | Thief 3, Magic-User 1 |

### 7.3 Arena opponents

In order, with their repeating attack patterns from SSI's clue book. A step in brackets has a
50% chance of being repeated before the pattern moves on. "Midsection" is an attack to your middle
rather than to either side; head butts and tail attacks are the minotaurs' and lizard men's
extra moves.

| # | Opponent | Kind | Attack pattern | Notes |
| --- | --- | --- | --- | --- |
| 1 | **Lefty**, the left-handed orc | orc | left, left, left, right | Weakest. Gossip: he drops his guard before attacking, and the higher end of his staff is the end coming at you. |
| 2 | **The Red Minotaur** | minotaur | left, head butt, right | Fighter 1. Gossip: his head twitches before each attack — twice before a ram — and a head move to the left means his right is coming. |
| 3 | **Ssslader**, lizard man of the Vast Swamp | lizard man | (right, left), (tail, left) | Gossip: his tongue points the way he will strike; tongue out twice means the tail. Hit him right after the tail and he stays stunned twice as long. |
| 4 | **Morin**, the knight | knight | (left, left), (right, right), midsection | Gossip: the feathers on his helm move before he attacks, and the higher staff end is the one that lands. |
| 5 | **Ottis**, the orc from the Thunder Peaks | orc | left, right | Fighter 2, Thief 3 |
| 6 | **Taurus the Great**, a mighty minotaur | minotaur | (left), head butt, (right) | Fighter 3, Magic-User 3 |
| 7 | **Whiplash** | lizard man | left, right, right, tail | |
| 8 | **Keller**, the Dark Knight | knight | midsection, left, right | |
| 9 | Bone Breaker | orc* | right, left, left | |
| 10 | Smasher | minotaur* | (head butt), left, left | |
| 11 | Hisssa | lizard man* | tail, (left, left), tail, right | Hit him after the second tail: longer stun. |
| 12 | Kallak | knight* | left, left, midsection, right | |
| 13 | Bloodsbane | orc* | right, left, right, left, left | Hit him after the last left: longer stun. |
| 14 | Moooka | minotaur* | head butt, right, left, head butt, head butt | Hit him after the second head butt: longer stun. |
| 15 | *Eroc* (name blurred in the scan) | lizard man* | (left, right), left, tail, tail | |
| 16 | *Scarheart* (name blurred in the scan) | knight* | midsection, left, left, midsection, right | |

\* The kind of opponents 9–16 is inferred: the first eight follow the cycle orc, minotaur, lizard
man, knight, and the later patterns match it (head butts, tails and midsection attacks fall exactly
where the cycle puts minotaurs, lizard men and knights). The program's own descriptive roster
covers opponents 1–8.

### 7.4 Items

| Item | Source | Use |
| --- | --- | --- |
| Knock ring | Magic shops, street sellers, chests | Opens one lock, then is used up (Z on the pick screen). Up to 99. |
| Healing potion | Healers, street sellers, chests | Restores hit points (P). Up to 99. |
| Lock picks | Your guild (a set is ten picks) | Thieves, or anyone with a hired thief. Broken picks are replaced or mended at the guild. |
| Rod of Blasting | Mazes | Destroys riding obstacles; 10–15 charges; one at a time |
| Chime of Opening | Wizard's Labyrinth secret room, 6th chest | Drops all tumblers of a lock at once |
| Scroll of paralysis | Mazes (reported) | Freezes the guards for a while |
| Staff | Arena (issued) | The only weapon you ever fight with |
| Archery weapons | Rented at the range | Sling, daggers, darts, bow and arrows; wand (magic-users) |

**Quest items**, by line: Thief — poison fungus, misty white liquid, old note, Hermit's diary, rusty
pick, amulet, wolf's-head pick, Book of Arcane Lore, claw-shaped pick. Fighter — documents, poster,
letter, the princess's jewels, map, bonnet. Magic-User — squid's remains, gold pendant, reddish
liquid. Cleric — holy scriptures, note, magical incense, wand with blue runes, Tina's ring.

### 7.5 Classes, races and alignments

| Mask on the sheet | Classes | Quest line |
| --- | --- | --- |
| Cleric | Cleric | Cleric |
| Fighter | Fighter | Fighter |
| Magic-User | Magic-User | Magic-User |
| Thief | Thief | Thief |
| FTR/TH, MU/TH, FTR/MU, FTR/MU/TH, CL/FTR, CL/MU, CL/FTR/MU | Multi-class | One of its classes' lines, chosen at random on entering Hillsfar |

| Race | Classes (manual) | Notes |
| --- | --- | --- |
| Dwarf | Fighter, Thief, Fighter/Thief | Sturdy |
| Elf | Fighter, Magic-User, Thief and their combinations | Better at finding hidden things |
| Gnome | Fighter, Thief, Fighter/Thief | |
| Half-elf | Several, including multi-class | |
| Halfling | Fighter, Magic-User, Cleric, Thief | Resists magic |
| Human | Cleric, Fighter, Magic-User, Thief (single class only) | Unlimited advancement |

Alignments: Lawful Good, Lawful Neutral, Lawful Evil, Neutral Good, True Neutral, Neutral Evil,
Chaotic Good, Chaotic Neutral, Chaotic Evil.

### 7.6 Quest requirements at a glance

| Line | Arena wins | Archery | Time-specific steps | Break-ins | Hidden trails |
| --- | --- | --- | --- | --- | --- |
| Thief | Ottis | about +4 levels | Dragon's Lair at 4 am (or 4 pm) | Magic Shop, Castle | Rock Quarry, Dead Dragon |
| Fighter | Red Minotaur; Ottis (one branch); Taurus | +2 levels; level 5 | Cemetery (night) | Jail, Haunted Mansion | Rock Quarry |
| Magic-User | Taurus | level 3; level 4 | Cemetery (night, one branch) | Magic Shop or Book Store (closed), Haunted Mansion | Dead Dragon, Wizard's Labyrinth, Rock Quarry (one branch) |
| Cleric | — | — | Rat's Nest 8–10 pm | Haunted Mansion | Rock Quarry |

---

## 8. Tips & strategy

### General

1. **Save at camp after every success.** It is the only save point, and an arena loss or a capture
   can undo an evening's work.
2. **Bank your gold** before pubs, mazes and long rides. Only carried gold can be lost.
3. **Search everywhere** with Space — outside the Temple, next to the Stables, outside the Dragon's
   Lair. Several quest steps are only a search in the right street.
4. **Press R** when unsure; it repeats the last clue.
5. **Plan around opening hours.** Daytime is for the Bank, shops, Book Store, Mages' Tower and
   range (8 am – 3 pm); evenings and nights are for pubs (5 pm – 7 am) and the Cemetery
   (12 am – 7 am).
6. **Rest at your guild** to skip to the hour you need. Waiting in the street costs about two real
   minutes per game hour.
7. **Know your healing rate.** A Con 19 character heals 6 hit points a game day; Con 14 or less
   heals 1. Low-Con characters should carry potions.
8. **Buy potions and knock rings early.** Every class can buy knock rings, and a ring never fails.

### Riding

9. **Slow down** before obstacles until you know a trail — speed earns nothing, while crashes lose
   horses. Ride flat out only on stretches you know, because fewer birds and arrows appear at full
   gallop.
10. **Keep Pokey or Faith.** Pokey survives twelve crashes per trail, Faith ten; Jumper only five.
11. **Carry a Rod of Blasting** on long rides; look for one in every maze.

### Archery

12. **Practise first** on each new level (free) to learn what the targets are worth.
13. **Daggers** are the best general weapon; **magic-users use the wand**. Avoid darts and arrows in
    wind. Clerics are stuck with the sling — aim very carefully.
14. **Go for the swaying target** when it hangs straight down; it is always worth the most.
15. **Don't level the range for fun.** Several quest steps ask you to *gain* levels from where you
    are; there are only ten target levels, so a range level raised too early can leave too little
    room for a later step (§9.2).

### Arena

16. **Arrive at full hit points** with potions, and drink between rounds.
17. **Block and watch** for the first exchanges. Learn the pattern from §7.3, then strike as the
    opponent begins his move, on the same side.
18. **Follow up a stun** at once — a stunned opponent can be hit again.
19. **Listen to gossip** about the first four opponents before facing them.

### Mazes and locks

20. **Loot the nearest chests first** and keep moving; do not get trapped in a dead-end corridor.
21. **Head upper-left and bump the left-hand walls** for secret rooms.
22. **Find the exit before you get greedy.** When the time bar is empty, the next touch means
    capture.
23. **Memorise your picks' positions**; some pick ends are never used.
24. **Hire the NPC thief** if you are not one. Half the gold is a fair price for reliable locks.

### Common mistakes

| Mistake | Fix |
| --- | --- |
| Trying a pub at noon or the Bank at night | Check §4.1 |
| Turning in the little man in the sewer (Cleric 2) | Show mercy — turning him in loses the lead |
| Picking the cellar door in Thief 2 step 6 | Don't; just listen |
| Going to the Dragon's Lair with under 500 gold (Magic-User 2) | Withdraw first |
| Visiting the Rat's Nest outside 8–10 pm (Cleric 3) | Rest at the Temple until evening |
| Raising archery levels too early | Only advance when a quest asks |
| Guzzling drinks | Passing out costs all carried gold |
| Lingering in the Castle | Capture there always means the arena |
| Two characters with the same first eight letters | They share one save file |

---

## 9. Cheats & exploits (no trainer needed)

Tags: **[Verified]** — confirmed by two independent sources, or by this repo's own analysis of the
DOS v1.2 program and its files. **[Reported]** — one source only. Version notes are given where
they matter.

### 9.1 Built-in cheat codes, debug modes and launch switches

**None are known for the DOS version.** No cheat codes appear in the sources consulted (CRPG Addict,
Gamebanshee, Super Adventures in Gaming, cheat databases), and this repo's teardown of DOS v1.2 —
which unpacked the program and decoded 734 of its text strings — records no debug menu, hidden key
or command-line switch. The only start-up choices are the graphics-mode and drive-count prompts
(§1), which change nothing about play. There is no difficulty setting.

Cheat codes circulated for the **NES** version are Game Genie / Action Replay device codes for that
cartridge; they have nothing to do with the computer versions.

### 9.2 Gameplay exploits and bugs

**Pause the lock-picking screen to study the lock.** **[Reported]** Pausing the game while the
lock-picking screen is up stops the lock's timer: work out which pick and which end fits each
tumbler at leisure, then unpause and enter the picks quickly. The player who found it said it would
have saved him a great deal of trouble. The manual documents the pause key (Backspace or Esc); its
use on the lock screen comes from one player's account (CRPG Addict, platform not stated — probably
DOS).

**An empty time bar is not capture.** **[Verified]** Running out of time in a maze does not end the
visit: you are captured only when a guard touches you afterwards. If you can reach the stairway
without being touched, you keep everything. Stated by both the manual and SSI's clue book; one
player adds that the exit only becomes findable when about 20% of the time is left, so in practice
you are always racing the guards at the end.

**Secret rooms are safe rooms.** **[Reported]** Guards cannot follow you into a building's secret
room, so you can take your time with the chests there, which also tend to hold more gold (CRPG
Addict). The list of buildings with secret rooms is in §4.8.

**Occupants don't react to looting.** **[Verified]** People going about their business inside a
building ignore you; you can walk right past them and empty the chests around them (one DOS player
on Super Adventures in Gaming, and a reader on CRPG Addict).

**Turn off teleport traps.** **[Reported]** One chest in each building holds a lever that switches
off its teleport traps, and *scrolls of paralysis* found when guards appear freeze them for a while
(CRPG Addict).

**Retry forcing.** **[Reported]** A failed attempt to force a chest can simply be tried again; one
player estimated forcing works about three times in four. Each attempt can still set off a trap.

**Voluntary arena bouts are safe practice.** **[Verified]** A bout you choose to fight ends when one
side is knocked senseless (manual); losing one leaves you alive — one player found himself at 1 HP.
Only punishment bouts can kill you. So you can enter, lose, heal and come back to learn a pattern.

**Hit right after special attacks for a longer stun.** **[Verified]** for Ssslader (the game's own
gossip and the clue book both say hitting him right after his tail attack leaves him dizzy for
longer); **[Reported]** for Hisssa, Bloodsbane and Moooka (clue book only — see §7.3).

**Shed an unwanted NPC thief.** **[Reported]** Resting at your guild or entering the arena ends the
hired thief's company — and his claim on half your gold — whenever it suits you (clue book).

**The Chime of Opening comes back.** **[Reported]** If the Chime breaks, another can be collected
from the same chest in the Wizard's Labyrinth's secret room (clue book).

**Archery mouse.** **[Reported]** The mouse at the range is worth a flat 2,500 points at every
level whenever you hit it standing up — a cheap boost to a score on the hard levels (clue book).

**Gallop to dodge.** **[Reported]** Birds and arrows appear less often while the horse is at full
gallop (clue book). Combined with Pokey's twelve-crash allowance, flat-out riding is the fastest way
to get anywhere once you know a trail.

**Rest to skip the clock.** **[Verified]** Resting at your guild advances game time without the
two-real-minutes-per-hour wait (the guild menu offers *Rest for a while* and reports the hours slept;
the clue book recommends it for passing time).

**Hillsfar as a stop on the way to *Curse*.** **[Reported]** Because quest rewards are generous,
players route characters through Hillsfar between games. One reader on CRPG Addict imported his
*Curse* characters one at a time "to farm" the gold and hit-point increases; the blog's author
notes that a *Pool* character run through the guild quests can reach *Curse* a level higher, and
that *Curse* gives a few extra notes to characters who have been to Hillsfar. *Curse* import works
only in v1.2 and later — **[Verified]** (Gamebanshee; the v1.2 program's extension table lists the
*Curse* `.GUY` type). What a transferred character keeps — levels, hit points and experience, but
not Hillsfar's knock rings or potions in any useful way — has not been checked item by item.

**Known trap: archery levels.** **[Reported]** Several quest steps require you to *gain* a number of
range levels from wherever you are, and the clue book says there are only ten target levels (though
static analysis reveals the engine at `0x13AF0` actually caps the level counter at `+0x9F` to **15**).
A reader on CRPG Addict suspected that levelling the range early for its prizes left too few levels to
satisfy a later step. If you are planning a Fighter or Thief line, leave the range alone until a
master sends you there.

**Conflicting reports — read before relying on them.** One player found that broken picks were whole
again after leaving the building; the program itself only talks of replacing or mending picks at
your guild. One player wrote that a Rod of Blasting could not be used by his fighter/thief and
guessed it was for mages only; the manual and clue book place no class limit on it. Treat both as
unconfirmed.

### 9.3 Save and file tricks

**Back up your character file.** **[Verified]** A saved character is a single 188-byte file named
`<first eight letters of the name>.HIL` in the game folder — a plain copy of the character with no
checksum. Copy it somewhere safe before a risky visit (the Castle, a punishment bout, a quest choice
you are unsure of) and copy it back to undo a disaster. The four `.PRE` files are never overwritten,
so a fresh pre-rolled character is always available. In DOSBox, a file copied in from outside may
not show up in the game's load list until you quit to DOS, type `RESCAN` (or press Ctrl+F4), and
start the game again.

**Save-scum the arena and quest choices.** **[Reported]** Arena wins count only once they are saved,
so ride back to camp and save after each important win (CRPG Addict). Likewise save before the
Jared and princess decisions in Fighter 2 and the sewer decision in Cleric 2.

**Re-roll freely.** **[Verified]** Ability scores can be re-rolled as often as you like before you
accept them (manual; CRPG Addict reports needing few rolls for 18 Strength and 18 Dexterity).

**Keep different characters for different lines.** **[Verified]** Because each save is named after
the character, you can keep a thief, a fighter, a magic-user and a cleric side by side and play all
four lines. Give them names that differ within the first eight letters, or they will overwrite each
other (this repo observed the game build the file name from the first eight bytes of the name).

**Transfer workflow for a *Curse* party.** **[Reported]** Remove the character from your *Curse*
party so it is stored on its own, transfer it into Hillsfar, play its line, save, then add it back in
*Curse* (a reader on CRPG Addict). Only one character can be in Hillsfar at a time. Characters from
*Pool of Radiance* must first be removed from the party in a *Pool* training hall to produce a
transfer file (Gold Box transfer guide). Keep a copy of the original files from the other game
before you start.

**DOSBox speed.** **[Reported]** If riding or arena reflexes feel too fast, lower DOSBox's CPU cycles
(Ctrl+F11 lowers, Ctrl+F12 raises). One reader suggested this to buy time in the lock-picking
mini-game; whether the lock and maze timers slow down with the emulator is unconfirmed. The game's
hour clock certainly does not — it follows the computer's real-time clock (**[Verified]** from this
repo's decoding of the clock routine), so slowing DOSBox will not make the shops stay open longer.

**Copy protection.** **[Reported]** If your release asks for the translation-wheel word, use the
wheel that came with it, or the interactive Hillsfar wheel at OldGames.sk; three wrong answers end
the program. The copy analysed in this repo never asked. The GOG release is reported to still check
the word: unlike *Pool of Radiance* on GOG, it does not take any answer. In 2024 a GOG-forum
member released a fan patch for exactly that reason; it is not covered here.

For direct memory/save editing, see the [Hillsfar trainer](../HillsfarTrainer/README.md).

---

## 10. Sources

**Confidence legend.** **[Verified]** — two independent sources, or this repo's own analysis of the
DOS v1.2 program and files. **[Reported]** — one source only. Where SSI's clue book and the Playing
Guide disagree, both are quoted in §5. Facts from this repo's teardown are things the program
itself does; facts from the clue book are SSI's statements about its own game; facts from player
write-ups are one person's experience.

**In this repository**

* `HillsfarTrainer/docs/ReverseEngineering.md` — the clock (122 s per game hour, day rollover), the
  natural-healing formula, the class and alignment tables, the location and arena-roster strings,
  the quest-file and file-extension tables, the character-file format, the archery level cap (15 at `+0x9F`),
  the copy-protection prompt.
* `HillsfarTrainer/docs/StrategyGuide.md` and `HillsfarTrainer/src/HillsfarTrainer/Game/*.cs`
  (`LocationBook`, `ArenaBook`, `ClassBook`, `RaceBook`, `GameFacts`) — opening hours, pub and guild
  menus, controls. Cross-checked against the sources below; corrections are noted in §5–§7.
* The game's own files: the four `.PRE` pre-rolled characters and two `.HIL` saves (starting
  experience, levels and the pre-rolled stat table in §2 were read from them).

**Local game documents** (in the DOS game folder)

* `hillsfar.txt` — a typed-in copy of the original manual ("typed in by Death Jester, edited by
  Parasite"): story, character creation, riding, archery, arena, lock picking, mazes, opening hours.
* `hillsfar.sol` — *Hillsfar Playing Guide* ("US Gold/SSI"), a step-by-step solution for all twelve
  quests; author not credited.

**Published and web sources**

* SSI, *Hillsfar: A Forgotten Realms Action Clue Book* (1989; clue book by Bret Berry & Westwood
  Associates) — hints for every arcade event, horses, all sixteen arena patterns, secret rooms, the
  Chime of Opening, and the complete quest solutions with chest numbers:
  <https://mocagh.org/ssi/hillsfar-cluebook.pdf>
* The CRPG Addict, "Game 91: Hillsfar (1989)" and "Hillsfar: Final Rating" (2013), including reader
  comments — lock-pick pause trick, maze behaviour, arena losses, transfer workflow, prices:
  <https://crpgaddict.blogspot.com/2013/02/game-91-hillsfar-1989.html>,
  <https://crpgaddict.blogspot.com/2013/03/hillsfar-final-rating.html>
* Super Adventures in Gaming, "Dungeons & Dragons Games Vol. 7: Hillsfar" (2025; DOS, digital
  re-release) — maze occupants, prices, the mislabelled jail on the printed map, the code wheel:
  <https://superadventuresingaming.blogspot.com/2025/12/dungeons-dragons-games-vol-7-hillsfar.html>
* GameBanshee, "RPG Spotlight #4: Hillsfar" — v1.2 added *Curse of the Azure Bonds* import:
  <http://www.gamebanshee.com/kpa6r>
* Wikipedia, "Hillsfar" — platforms, release years, credits, reception:
  <https://en.wikipedia.org/wiki/Hillsfar>
* DOS Days, "Hillsfar" — DOS hardware support (CGA/EGA/Tandy, PC speaker, 384 KB):
  <https://dosdays.co.uk/topics/Games/game_hillsfar.php>
* OldGames.sk, Hillsfar translation wheel (interactive):
  <https://oldgames.sk/codewheel/hillsfar>
* Gold Box Forgotten Realms GOG Transfer Guide (fan wiki) — which games export to which, and the
  *Pool* training-hall requirement (seen via a search summary; the page itself could not be
  fetched): <https://goldbox.fandom.com/wiki/Gold_Box_Forgotten_Realms_GOG_Transfer_Guide?oldid=4365>
* DOSBox documentation — cycles hotkeys and `RESCAN`: <https://www.dosbox.com/wiki/Special_Keys>,
  <https://www.dosbox.com/wiki/Commands>

* GOG forum, *Note: copy protection in these games* (stoney81, February 2024): GOG's Hillsfar still
  asks for the wheel word: <https://www.gog.com/forum/forgotten_realms_collection/note_copy_protection_in_these_games>

**Not verified.** The two arena names marked as blurred (opponents 15 and 16) are best readings of
a poor scan. A second round of web searches (December 2026) found no other list of the arena
roster, and no PC cheats or exploits beyond those in §9; the only Hillsfar cheat codes online are
NES Game Genie codes. The thief-line reward (20,000 gold and a *Ring of Wishes*) and horse-swapping at the
Trading Post come from one player each. Whether DOSBox cycle changes slow the lock-pick and maze
timers is untested.
