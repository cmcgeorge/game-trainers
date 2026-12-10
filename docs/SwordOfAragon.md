# Sword of Aragon — Clue Book & Strategy Guide

*Strategic Simulations, Inc. (SSI), 1989 · Covers: IBM PC / MS-DOS **version 1.0** (the compiled QuickBASIC 3.0 build, as re-issued on SSI's CD compilations) running under DOSBox. The 1990 Amiga port plays the same game but is not what this guide was checked against.*

> **Spoiler levels.** Sections 1–4 are spoiler-light. Section 5 (Campaign guide) and the event lists in sections 6–7 are full spoilers.

## Contents

1. [The game at a glance](#1-the-game-at-a-glance)
2. [Getting started](#2-getting-started)
3. [Controls](#3-controls)
4. [How the game works](#4-how-the-game-works)
5. [Campaign guide](#5-campaign-guide)
6. [Maps](#6-maps)
7. [Reference](#7-reference)
8. [Tips & strategy](#8-tips--strategy)
9. [Cheats & exploits (no trainer needed)](#9-cheats--exploits-no-trainer-needed)
10. [Sources](#10-sources)

A note on numbers: wherever the printed rule book and the game program disagree, this guide uses the
program's own figures (read out of `SWORD.EXE` and checked against hundreds of saved units) and says so.
Section 10 explains the confidence tags used in section 9.

---

## 1. The game at a glance

**Premise.** You are the only child of the Duke of Aladda, a knight who turned a goblin-plagued village in
the north-west of Aragon back into a city. In **April 871 QJ** an orc war party kills him, and you inherit a
city of 1,500 people, a small army and his treasury. Your father's testament asks you to do what he could
not: reunite the shattered Aragonian Empire and take the imperial throne in **Tetrada**, held by the
tyrant Lucinian III and his son Lucinian IV.

**What kind of game it is.** A hybrid of fantasy wargame, kingdom manager and light role-playing game:

| Layer | What you do |
|---|---|
| **World map** (24 × 24 hexes, one turn = one month) | Govern your cities (development, tax, conscription), raise and equip units, hire hero characters, march armies, answer story encounters. |
| **Tactical battle** (24 × 24 hexes, one turn ≈ 15 minutes) | Fight every engagement on a hex battlefield: movement, entrenching, missile fire, melee, spells, morale. |
| **Role-playing** | Your character and every hired hero gains levels; casters learn spells as they level; story encounters ask you to make choices (pardons, alliances, bribes) that can award score points. |

**Win condition.** Conquest. The Notebook in the rule book says the ruler of all Aragon was marked by three
symbols of authority — the **Amulet of Aladda**, the **Crown of the West(realm)** and the **Sceptre of the
East(realm)** — and the game ends in victory when you take Tetrada and its emperor. In the one fully
documented winning campaign (CRPG Addict, 2013) the player held all three relics, won the final battle
that delivered both Tetrada and Estallah, and the victory screen appeared at the **end of that month**,
not at the end of the battle. A 1989 walkthrough (Danny Low, *The Electronic Gamer*) took Tetrada and
killed Lucinian **before** fetching the Sceptre, and only "was crowned Emperor" after recovering the
Sceptre from the Dersh and returning to Tetrada with all three — which suggests the relics are required,
not just helpful. That walkthrough is written as a story "with liberties", so treat this as
[Reported]. Your **score** (out of 500) is a record of deeds, not a requirement:
one player reports finishing with 490/500, and play can continue after the win.

**How you lose.** The game's own "GAME OVER" texts cover four endings: your character **dies of wounds**;
is **killed by an assassin**; **dies of old age/illness** ("some people think that the cause was the Probean
Pox"); or "is **deposed by popular demand** (because of terrible luck in battle). All levels were lost."
Your character's fate is the game — henchmen can die and be replaced, you cannot.

**Versions.**

| Release | Notes |
|---|---|
| MS-DOS, 1989, v1.0 | The original. CGA, EGA/VGA (16 colours), Tandy and Hercules graphics; PC speaker sound. Needs 384 K. |
| Amiga, 1990 | Same design; reportedly much better sound. |
| SSI CD compilations | *The Definitive Wargame Collection* (1995) and *Twenty Wargame Classics* (1996) carried the DOS game; the text-only manual on the CD tells you to install from the CD. |

No modern store release is mentioned by any of the sources consulted (a 2013 article notes only a GOG
wish-list entry). A player reports that it runs in DOSBox without special settings.

**Running it today.**

* Install (or copy) the game into one folder with its `terrain\` sub-folder; run **`SWORD`**. The game is
  four programs (`SWORD.EXE` front end, `ARAGON.EXE` world map, `HEXWAR.EXE` battles, `WINDOW.EXE`
  graphics) plus the QuickBASIC run-time `BRUN30.EXE`, which must be present.
* Optional letters after `SWORD` force the display or silence the sound: `C` CGA, `H` Hercules, `T` Tandy,
  `E` EGA/VGA, `V` sound off — e.g. `SWORD EV`.
* The setup screen asks for disk layout (pick **3-hard**), then lets you press **Z** to set the **monster
  difficulty** (Easy / Average / Expert; Average is the default).
* Under CGA you are asked for a Mono / Color / RGB monitor; a Microsoft- or Logitech-compatible mouse is
  optional (left button = ENTER, right button = ESCAPE).
* Battles are long — reviewers complained that a single battle can take up to 90 minutes. Use the in-game
  **`+`** key to speed up messages and give DOSBox more CPU cycles if animations crawl.

**Copy protection.** Every start, the game draws a city crest, asks you to identify the city from the
poster, and then asks for the **first word** of one of that city's four summary lines in the Notebook
(`First word of: LOCATION`, `RESOURCES`, `ECONOMY` or `RULER`). You get at least one retry
(`wrong word--try again`) before `wrong word--too bad!`. You do not need the poster — the prompt tells you
which field it wants, so use the column below. This table is stored verbatim in `SWORD.EXE` and agrees
with the rule book's Notebook entries for all 13 cities.

| City | LOCATION | RESOURCES | ECONOMY | RULER |
|---|---|---|---|---|
| Aladda | NORTHWEST | LUMBER | FARMING | YOU |
| Marinia | NORTHWEST | RIVER | TRAPPING | GARDWELL |
| Brocada | NORTH | GALATION | FISHING | PETROV |
| Sur Nova | FOOTHILLS | FOREST | LOGGING | UNKNOWN |
| Paritan | NORTH | HARBOR | SMUGGLING | PITLAG |
| Nuralia | NORTH | RICH | AGRICULTURE | WILFREED |
| Tentula | SOUTHEAST | LAKE | FISHING | TANTALA |
| Zarnix | JUSTINID | MINERALS | UNKNOWN | GNARDIX |
| Lucedia | SOUTHEAST | GOOD | FARMING | COUNCIL |
| Pudawala | EAST | DALATION | FISHING | EL-IKHOM |
| Sothold | NORTHEAST | EXCELLENT | FARMING | STRUMBERG |
| Estallah | NORTHEAST | DALATION | COMMERCE | LANDRATOZ |
| Tetrada | NORTHEASTERN | BORDER | COMMERCE | LUCINIAN |

Without the poster, work down the column the prompt names; each column has at most 13 distinct words.
The seven wilderness regions (Tranavan, Gernok, Xafanta, Khalikha, Char, Medeval, Dersh) are never asked.
Note one quirk: the Notebook files **Tentula** under "Southeast Aragon", but the city actually sits in the
**south-west** of the map (section 6) — the answer is still `SOUTHEAST`.

---

## 2. Getting started

### 2.1 Setup sequence

| Step | Screen | Do this |
|---|---|---|
| 1 | Set-up | Choose `3-hard` (or your floppy layout) and the Program/Data/Save drives. |
| 2 | Set-up | `Z` → `E`asy, `A`verage or `X`pert monster difficulty. |
| 3 | Set-up | `ENTER`, then `Y` at "Everything Okay?". |
| 4 | Copy protection | Type the first word (section 1). |
| 5 | Start menu | `N`ew Game, `O`ld Game, `D`emo, or `Q`uit to DOS. |
| 6 | New game | Pick a class by its initial letter, name your character (up to 16 characters; the game offers Wintrick, Kintreth, Roddeth, Pentrane or Millione), confirm. |
| 7 | New game | "Do you want the standard units?" — answer **Yes** until you know the game. |

A save letter that is already in use must be **erased** (`Z` on the Old Game screen) before a new game
can be saved under it.

### 2.2 Choosing a class

All five classes lead the same campaign; what changes is your starting level, how fast you level, which
troops are cheap, and the henchmen you start with.

| Class | Starts at | Levels | Purchase discount (from the game's own cost data) | Character |
|---|---|---|---|---|
| **Warrior** | 6th | fastest | **Infantry −50 %** (infantry only — mounted infantry pays full price) | A solid fighter; your infantry also starts at 1st level. Easiest opening. |
| **Knight** | 5th | medium | **Cavalry and Mounted Infantry −25 %** (the rule book mentions only cavalry) | The strongest single fighter; cavalry and mounted infantry start at 1st level. |
| **Ranger** | 4th | medium | **Bowmen and Horse Bowmen −25 %** (rule book; not cross-checked in saves) | Weaker fighter who also casts nature spells; bow units start at 1st level. |
| **Priest** | 3rd | slowest | none | Heals and rallies; fights adequately in a pinch. |
| **Mage** | 2nd | slowest | none | Must avoid melee early; becomes the most powerful character in the game. |

Discounted prices are rounded half away from zero (11 × 0.75 = 8.25 → 8; 50 × 0.75 = 37.5 → 38). Hired
characters are never discounted.

**Recommendations.** For a first game take the **Warrior** (cheapest big army, fastest levels, and the
standard set-up gives you five casters) or the **Knight** (mobile shock army). Whatever you choose, plan to
hire priests and especially mages: experienced players agree that a handful of high-level mages with
*Pyrotechnics* decide the late game.

### 2.3 The standard starting armies

Every class starts with exactly **100 soldiers** (the history text says 80; the program gives 100).
Henchman names start with the letter of their class, which makes them easy to spot in lists.

| Your class | Henchmen | Units (men — equipment) |
|---|---|---|
| Warrior | Roland (Ranger), Phantas (Priest), Pomar (Priest), Mekilo (Mage), Miscon (Mage) | 1st Spearmen (40 — mail, small shield, sword, spear, thrown spear) · 2nd Javelins (30 — chain, large shield, sword, javelins) · 1st Bowmen (30 — chain, small shield, mace, short bow) |
| Knight | Keth (Knight), Roush (Ranger), Palaro (Priest) | 1st Cavalry (20 — mail, kite shield, mace, lance, light horse, leather barding) · 1st Mounted (15 — chain, large shield, sword, spear, light horse, leather barding) · 2nd Javelins (30 — leather, large shield, sword, javelins) · 1st Bowmen (35 — leather, mace, short bow) |
| Ranger | Warnok (Warrior), Rhinone (Ranger), Pardek (Priest), Markes (Mage) | 1st Spearmen (30) · 2nd Javelins (40) · 1st Bowmen (30 — chain, mace, short bow) |
| Priest | Krill (Knight), Ruthion (Ranger), Milenga (Mage) | 1st Spearmen (40) · 2nd Javelins (30) · 1st Bowmen (30) |
| Mage | Richerd (Ranger), Perth (Priest), Mandina (Mage) | 1st Spearmen (40) · 2nd Javelins (30) · 1st Bowmen (30) |

You also start with **6,500 gold pieces**. Declining the standard units gives you the money instead and
you buy everything yourself.

### 2.4 The first hour

1. **The orcs come at once.** The war party that killed your father is waiting outside Aladda, and the
   first battle is fought on the Aladda battlefield. Entrench your infantry inside the walls with the
   bowmen and casters behind them, let the orcs break against the line, then send units out after the
   stragglers. In the CRPG Addict's game this battle returned his father's **Bow of Accurate Archery** and
   a little gold, and a knight volunteered to join him. Beating the orcs is your first Chronicle entry
   ("…avenges the late Duke of Aladda…") and your first 5 points of score.
2. **Develop Aladda before you march.** On the City Status screen (`C` with the cursor on Aladda) press
   `D` and buy **Agriculture** repeatedly — it costs only 60 gp per step and Aladda has room for five
   more steps before the price jumps. Then Lumber (100), Commerce (200), Mining and Manufacture (250).
   Structure and Fortification earn nothing but store surplus food and deter raids. See section 7.2.
3. **Leave tax at 30 %** (or drop it to 25 %) while morale and loyalty climb.
4. **Spend what is left on training** (`U` → `T`). A unit that trains does nothing else that month.
5. **Early local quests.** News of nearby monsters arrives in the first months: a **minotaur** that has
   carried off a merchant's daughter north-west of Aladda, a **cyclops** holding captives south-west of the
   city, and **goblins** holding a boy to ransom between Marinia and Brocada. These are worth gold,
   experience and score. (Players consistently report the kidnapped boy is already dead when you arrive.)
6. **Do not march in winter** (December–February). Go into the first winter in Aladda, re-equipping,
   training and developing.

---

## 3. Controls

Nearly every prompt is answered with the **first letter** of the option shown on the bottom line.
`ENTER`, `ESCAPE` or `SPACE` leaves a menu; `ESCAPE` aborts a move, make or purchase.

### 3.1 Everywhere

| Key | Action |
|---|---|
| Arrow keys / numeric keypad (NumLock on) | Move the flashing cursor |
| `+` / `-` | Faster / slower message display |
| `V` | Sound on/off |
| `ENTER` / `ESC` / `SPACE` | Leave the current menu; `ENTER` also pages long lists |
| Mouse left / right | `ENTER` / `ESCAPE` |

### 3.2 World map (main menu)

| Key | Option | When |
|---|---|---|
| `N` | **Next** — end the month (`Y` to confirm) | always |
| `S` | **Show** — every unit's level, movement, hits, AC vs hand/missile, equipment; pick a number for the full Unit Data screen. Casters show their spell initials in brackets. | always |
| `M` or `SPACE` | **Move** the units under the cursor | always |
| `I` | **Info** → `C` city summary (your cities; vassals show last month's tribute) or `D` Chronicle of Deeds | always |
| `Q` | **Quit** — optionally save (letters A–Y), then return to the game-select screen or exit | always |
| `C` | **City** status | cursor on a friendly city |
| `U` | **Unit** menu | cursor on a friendly city |
| `C` | **Camp** (needs about half movement left) | cursor not on a city |

The status line names what the cursor is over: *Player City*, *Vassal City*, *Ally City*, *Oppon City*,
*Under Siege*, *Defeated City*, *Undeveloped Hex*, *Unexplored Hex*.

**Selecting units.** At any "which units?" prompt you may type numbers and ranges (`1,3-5,7`), `A` for
all, `-3` for "the first three", or a trailing range such as `8-` for "8 onwards".

**Moving on a hex grid.** The map is drawn as offset squares but behaves as hexes: pressing *east*
alternates north-east and south-east, so you cannot travel in a straight east–west line. Watch the cursor.

### 3.3 City Status screen

| Key | Option |
|---|---|
| `D` | **Develop** → `A`gricult, `L`umber, `M`ining, `X` Manufac, `C`ommerce, `S`tructure, `F`ortific (then `Y` to pay) |
| `C` | **Conscript** — draft peasants into the recruit pool (cost per head shown) |
| `T` | **Tax** — new rate 0–80 % |

### 3.4 Unit menu (`U`, in a friendly city)

| Key | Option | Notes |
|---|---|---|
| `M` | **Make** | New unit from recruits: pick type, number (`A` = all), name, then equipment slot by slot |
| `H` | **Hire** | A character: `W`/`K`/`R`/`P`/`M`; price rises with level |
| `R` | **Reinforce** | Add recruits; many raw recruits dilute a veteran unit's level |
| `D` | **Decommission** | Return men to the pool and sell their equipment for a refund |
| `E` | **Equip** | Buy/sell armour, weapons, horses |
| `T` | **Train** | Buy experience; several trainings may be needed per level |
| `S` | **Show** | List units |
| `N` | **Name** | Rename a unit |

A unit set to train cannot be reinforced, decommissioned or re-equipped until next month.

### 3.5 Tactical battle

| Key | Option |
|---|---|
| `M` or `SPACE` | **Move** the units in the cursor hex (then a sub-option, below) |
| `S` | **Show** units |
| `L` | **List** — both armies' numbers, hits, % effective, gold, victory points and Bless/Prayer bonus (updated only at the start of your turn) |
| `H` | **Hex** — terrain, foliage, features, defence bonus vs hand and missile, elevation |
| `N` | **Next** turn (`Y` to confirm) |
| `Q` | **Quit** the battle — shows the current victory level; not allowed before turn 7 (some battles later) |
| `A` | **AutoMV** — let the computer play your turn: `F`anatic, `A`ttack, `M`oderate or `D`efense |
| `+` `-` `V` | Message speed and sound |

**Move sub-options** (only those the unit can use are offered):

| Key | Option | Notes |
|---|---|---|
| `S` | **Supply** | Buy missile/spell ammunition mid-battle (costs gold — keep some in the treasury) |
| `A` | **Attack** | Missile fire; it is the default — move the cursor to the target and press `ENTER`. Hits **every** unit in the target hex. Range bands: Short, Medium, Long; no fire at Over Long. |
| `C` | **Cast** | Rangers, Priests, Mages; pick the spell by initial |
| `N` | **Normal** | Units follow the cursor; `ESC` steps back one hex |
| `F` | **Force** | +50 % movement this move; costs stamina and morale |
| `E` | **Entrench** | Needs at least half movement; protects against hand and missile attacks |

Moving into an enemy produces a melee attack, reported as **Hand**, **Charge** or **Overrun**; the "spec"
bonus of spears, lances, halberds and pikes applies to charge and overrun combat.

At the start of a battle you place your units one by one ("Select position of…"); the game can also
place them at random ("Random placement of…") — players report `ESC` does this, which is handy when
your army is larger than the placement area.

---

## 4. How the game works

### 4.1 The month

`Next` ends the month. Events are rolled (weather, raids, immigration, food shortages, mine discoveries,
unrest, story encounters), production, population, morale, loyalty and health are updated, taxes are paid
into your treasury, maintenance is deducted, movement is restored, and units assigned to training gain
their experience. **Check the City Status screen at the start of every month**: its weather block shows
the extra movement cost per hex this month and the attrition percentage.

### 4.2 Cities

| Figure | Meaning |
|---|---|
| Population | Grows or shrinks monthly; feeds recruits and production |
| Morale | How happy the people are |
| Loyalty | How loyal they are to you |
| Health | Disease and famine show here |
| Tax | 0–80 %. Higher tax lowers morale and loyalty, lower tax raises them |
| Store | Goods in storage (needs Structure) |
| Trade | Goods imported/exported last month; can affect income |
| Recruit | Men available to make or reinforce units |
| Income | Tax collected from this city last month |

Morale and loyalty are **not capped at 100** — saved games show long-held cities at 130–160. Each
column on the screen gives the current total and the change since last month.

**Development.** Seven categories: five produce income — Agriculture, Lumber, Mining, Manufacture,
Commerce — and two do not: **Structure** (stores agricultural surplus, buffers famine) and
**Fortification** (defence bonus, fewer humanoid attacks). Each shows `Devel` (built), `Resrc` (the natural
ceiling) and `Cost` (per step). **While Devel is below Resrc a step costs the listed price; once Devel
reaches Resrc the price rises steeply** ("you must begin to pay overtime…"). So the efficient policy is to
bring every category up to its ceiling and stop there. Development also raises morale and loyalty. There is
no borrowing — you need the gold in hand.

A city's tax income is simply the tax rate applied to each category's production: in the first month
Aladda at 30 % takes in about 523 gp.

**Conscription** buys extra recruits at a stated price per head, at the cost of population, morale and
loyalty. It is an emergency measure (but see section 9.2).

### 4.3 Weather, movement and attrition

* Each month has a global **movement** surcharge per hex and an **attrition** percentage: the share of a
  unit's men lost **per hex entered** outside a friendly city.
* **December, January and February** are attrition months; bad weather can cause attrition at other times.
* **Camp** (`C` off-city, with about half movement left) shields units from attrition, but they move more
  slowly the following month.
* The river along the whole western edge (the Garroth) cannot be crossed.

### 4.4 Conquest, vassals and allies

* To take a city you must win the battle for it by at least a **Decisive** victory.
* Some cities become **vassals** instead — through story events or siege. A vassal pays tribute every
  month and defends itself, but provides **no recruits**, and you cannot develop it. Vassal and alliance
  offers depend on events whose timing is random.
* An **ally** simply exists; allied armies may join your battles but the AI tends to leave them idle.
* Undefended or thinly held cities attract wandering monsters. Garrison what you keep; abandon what
  you cannot hold (the manual explicitly suggests looting off-track cities and leaving).

### 4.5 Building an army

**Cost formula.** A unit's price per man is the troop type's price plus the price of every item it
carries; training and monthly upkeep add up the same way. Upkeep is per man per month and **rises 10 % per
level**. Example (from the game's data): *2nd Javelins* = Infantry 4 + leather 8 + large shield 6 +
sword 4 + javelin 5 = **27 gp a man**; upkeep 0.3 + 0.2 + 0.1 + 0.2 + 0.4 = 1.2 gp a man per month at level 0.

**Equipment rules.** Some items need a minimum level (plate armour and long bows 3rd, compound bows 5th,
pikes 4th, two-handed swords 3rd, halberds 1st, heavy horses and mail barding 2nd). The game silently
closes off illegal combinations: a shield rules out a two-handed sword, halberd or pike; a bowman with any
shield or with mail/plate cannot use a long or compound bow. Stripping shields and heavy armour is how
veteran infantry get pole-arms and two-handers.

**Stacking.** 200 points per hex: foot 2 per man, light horse 4, medium 5, heavy 6 — so 100 foot, 50 light
cavalry or 33 heavy cavalry per hex. Missile fire hits every unit in a hex, so huge stacks are also huge
targets.

**Levels and training.**

* Units and heroes gain experience in battle (the battle's victory points decide how much) and by
  **Train**. Several trainings may be needed for one level, and a unit cannot be trained past its
  commander's level ("Unit cannot exceed Commander Level").
* **Reinforcing dilutes**: many raw recruits added to a veteran unit lower the whole unit's level. Prefer
  new units; top veterans up only a little.
* Players report that soldiers gain little from levels beyond about 10–12, and that heroes reached by hire
  start at roughly half your own level.

**Heroes.** At most **20 characters** including you, and the number you may hold is gated by your own
level ("You need a level to Hire more."). A character leader has a **Range** and **Morale** value: every
combat turn, Morale is added to each unit within Range (3 range points = 1 hex).

**Unit types at a glance** (rule book's own summary):

| Type | Strengths | Weaknesses |
|---|---|---|
| Infantry | Most hits per man, heavy armour, pole-arms, short-range missiles, levels fastest, cheapest | Slowest; missiles weaker than bowmen; hits less hard than cavalry |
| Mounted Infantry | Very fast, good attack and armour, missile capable | Expensive; fights worse than foot infantry |
| Cavalry | Best movement, hardest hitting, can use crossbows | Most expensive; poor missile; fewer men per hex; slowed by some terrain |
| Bowmen | Excellent missile range and damage, cheaper than cavalry | Few hits, poor armour and melee; level slowly |
| Horse Bowmen | Very fast, excellent missiles | Very expensive; levels slowest of all |

### 4.6 Tactical combat

* The battlefield is 24 × 24 hexes. Cities and some special places use **named battlefields** (there are
  23, one or two per location: Aladda, Brocada, Char, Dersh, Estallah, Gernok, Lucedia, Marinia, Medeval,
  Nuralia, Paritan, Pudawala, Sothold, Sur Nova, Tentula, Tetrada, Tranavan, Xafanta, Zarnix); battles in
  open country use one of 22 terrain templates (plain, rough, hill, brush, forest, streams, paths…) chosen
  by the world-map hex.
* **Victory** depends on comparative losses, control of the ground around the **centre hex (12,12)**, and
  time taken. The ladder is *Marginal → Decisive → Conclusive → \*Total\** victory (mirrored for defeat).
* A battle lasts at most **23 turns** according to the rule book (one player reports it ending after
  turn 24, counted as a defeat for the attacker — either way, an attacker who dawdles loses).
* `Quit` is allowed from turn 7. Because `List` only updates at the start of your turn, quit **at the start
  of your turn**, not after moving.
* The losing side often offers to give up with much of its force intact. Treasure scales with enemy
  losses; players report that fighting on for one more round before accepting pays more.
* Morale matters: units can be **dispersed** (they leave the field but are not necessarily dead) or
  **eliminated**. Fear can disperse; missile fire cannot.
* Missile fire can be stopped by **line of fire** (the game reports "Line of Fire Blocked."); players find
  the rule hard to predict.

### 4.7 Magic

Rangers, Priests and Mages gain one spell per level up to 12th (ladder in section 7.6). Spells are cast
only in battle, cost supply (ammunition) that is restocked with `Supply`, can fail, and most grow with the
caster's level. The big ones: **Bless** and **Prayer** (army-wide defence), **Cure** (heals everyone in the
hex — players rate it above *Heal*), **Fear** and **Confuse** (break and dislodge defenders), **Pyro**
(multi-hex damage that never harms your own side — the late-game killer), **Teleport** (moves a whole stack),
**Quake** and **Disint** (knock down walls; *Disint* also damages **every** unit in the hex, yours included),
and **Gate** (summons a troll or demon).

### 4.8 Score and the end of the game

* The City Status screen shows **Score (500)**. Points are awarded for deeds — slaying named monsters,
  winning set-piece battles, recovering the relics, honourable choices in encounters. They are recorded in
  the Chronicle of Deeds (`I` → `D`).
* In one recorded campaign (the save files that came with the analysed install) the score went: orcs 5
  → after the minotaur 15 → after taking and holding Paritan 40 → after the Crown and the dragon 140 →
  after freeing the giants' captives 150 → after the demon horde at Sur Nova 160 → after clearing the Char
  and returning the Wand 170. A CRPG Addict playthrough reports +50 for the dragon, +50 for the Amulet,
  +60 for the Sceptre, +20 for Lucedia's surrender, +25 for Trollhome and +10 for an old man who hails you as
  rightful ruler.
* Score does not decide whether you win; it is your rating at the end.
* **One player's full 500-point list** (a Cheatbook reader submission, reprinted on Cyberly — credited to
  "Louie" on its walkthrough page and "David K." on its cheats page; called "the points list" below). It notes that taking cities "out of
  order" or missing the right choice changes which points are available, so treat it as one route's
  ledger, not a fixed table. Danny Low finished with 450/500 and adds that conquering a city scores only
  when the story needs it (no points for Nuralia, points for Gernok). [Reported]

  | Deed | Pts | Deed | Pts |
  |---|---:|---|---:|
  | Orcs at Aladda (dig in and wait) | 5 | Khalikha horse-bowmen rescued from trolls | 10 |
  | Cyclops | 10 | Trollhome | 25 |
  | Minotaur | 10 | Zarnix | 20 |
  | Marinia (as Malacon's vassal) | 10 | Amulet (north of Zarnix) | 50 |
  | River crossing to Paritan | 10 | Aragon the demigod | 0 |
  | Paritan | 15 | Pudawala (uncertain) | 10 |
  | Old man at the crossing after Paritan | 10 | Lucedia | 20 |
  | Brocada (with the Duke's remnants) | 15 | Dersh (the Sceptre) | 60 |
  | Monastery (trust the monks) | 10 | Sothold river crossing | 15 |
  | Giants at the ford to Sur Nova | 5 | Estallah | 10 |
  | Sur Nova | 5 | Tetrada | 40 |
  | Dragon on the approach to Gernok | 50 | Uniting East and West (end of game) | 25 |
  | Gernok (the Crown) | 50 | Char (needs Tentula first, for the Wand) | 10 |

  Zero-point stops on his route: the goblin camp north-east of Marinia (the captive can't be saved),
  Nuralia, Pitlag's mountain camp, the Tranavan elves, Tentula, the priests west of Sur Nova, the orcs and
  wizards at the southern tip of the elf woods, Xafanta, the Medeval elves and the approach to Tetrada.

---

## 5. Campaign guide

> Full spoilers from here on. Events are scripted but their **timing varies from game to game** (one
> player saw Pitlag take Brocada within a year in one game and after three years in another), and some
> only trigger after you have achieved something else. Facts from the game's data files are stated
> plainly; facts known only from players' reports say so.

### 5.1 The shape of the campaign

Aragon is split by the north–south **Luftgar Mountains** into the **Westrealm** (Aladda, Marinia, Brocada,
Paritan, Nuralia, Sur Nova, Tentula) and the **Eastrealm** (Tetrada, Estallah, Sothold, Pudawala, Lucedia).
The monster homelands sit in and around the mountains: goblins in **Gernok**, dwarves in **Xafanta**, orcs in
the pass fortress **Zarnix**, giants in the **Char**, titans and trolls in the **Dersh**, elves in the
**Tranavan** (west) and **Medeval** (east) forests, and horse-nomads on the **Khalikha** plains.

The arc is: secure the west → break the mountain strongholds (and gather the three relics there) →
cross into the east → final battle for Tetrada. The game gently steers you **north first**: moving too far
south too early draws warnings from your advisers.

### 5.2 Opening year (871 QJ)

| Month | Plan |
|---|---|
| April | Win the orc battle. Develop Aladda (Agriculture first). Train. |
| May–Aug | Hunt the minotaur (north-west) and cyclops (south-west); answer the goblin ransom (between Marinia and Brocada) if you want the gold. Keep the army together — lone units die to random encounters. |
| Sep–Nov | First conquest in the north-west (Marinia), or wait for the Marinia events (5.3). Hire characters as your level allows. |
| Dec–Feb | Winter in Aladda: no marching. Recruit, equip, train, develop. |

### 5.3 The Westrealm

**Marinia (1,4)** — 1,200 people, morale 50, loyalty 30, health 30, 315 gp. Poor swampland under the old,
sick Duke Gardwell, whose soldiers plunder their own people. The usual first target. In a documented game
the duke died of a pox, Marinia fell into civil war, and its cavalry captain **Malacon** — sent away "on
patrol" — offered to take the city with your backing in return for vassalage. Taking that deal makes
Marinia a vassal; wait too long and Malacon can die and the option is gone. Malacon may later call for
help: players keep a fast unit (horse bowmen or mounted troops) in Aladda to answer. Assaulting Marinia
directly is harder than its size suggests — the defenders cluster in the city and must be shot down.

**Brocada (6,1)** — 2,600 people, **7,150 gp** treasury, General Petrov (honest and fair). A militia that
trains weekly but is reported to fight badly. In the CRPG Addict's game **Pitlag of Paritan** sailed an
armada against Brocada and took it (leaving 550+ men there, including 100 cavalry); exiled Brocadan forces
later helped retake it, after which the old guard ruled it as **his vassal**.

**Paritan (10,2)** — 4,450 people, 5,250 gp, Lord Pitlag, a pirate with the best-run army in the west and
designs on Brocada or Nuralia. When his fleet is away, Paritan is lightly held — strike then. The Tranavan
elves dislike Pitlag; in one game 100 elf soldiers joined the assault. His cavalry is dangerous to foot
troops and heroes; his foot is slow to close with archers, so shoot. Expect **Pitlag to try to retake
Paritan** shortly after (the Chronicle records "Pitlag's attempted return… destroying the last of his
troops"). If Pitlag escapes, he can turn up again later in the east (5.5).

**Nuralia (15,2)** — 3,250 people, 1,200 gp, Duke Wilfreed. A professional but poorly led army, loyalty to
its duke only **5**, harried by Gernok goblins. A dead end east of Paritan. The defenders tend to sit in
the city; siege it with enough units (siege success depends on how many units you commit, plus luck) for
a chance of vassalage, or storm it with archers.

**Tranavan Forest (10,7)** — 150 elves under Queen Trinangel, fortification 8. Their emissary asks you to
**limit lumbering**; agreeing keeps them friendly (they then help against Pitlag), at the cost of lumber
income. Attacking them is not recommended.

**Sur Nova (4,12)** — 3,400 people, rich land, **no army of its own**, plagued by monsters from the
mountains and the Khalikha plains. In the documented game, giants blocked the southern passes; freeing
the captives they held ("Groo liberates many people from the clutches of a large band of fiendish, deadly
giants!") persuaded Sur Nova to join without a fight. Later an **evil priest and demon horde** gathers to
attack Sur Nova — destroy it. After Sur Nova is yours an adviser reports that Aladda is safe from random
attacks, and new information (the monastery, Tentula) becomes available.

**The monastery.** For a donation (1,000 gp in the documented game) the monks tell you of an alternative
mountain route — guarded by a goblin army and a **dragon** (5.4). **Where:** east of Sur Nova along the road,
then a square or two south (the points list); Danny Low found it "while searching for the monsters around Sur Nova"
and gained several clerics soon after. Trust the monks (10 points in the points list). [Reported — two
accounts, consistent but not precise]

**Monsters around Sur Nova** (Danny Low): **Demon Mages** in the swamps just west of Sur Nova, **Horrids** in
the Tranavan forest just north of the trail to Gernok, and **trolls** in the mountains to the south-east —
he names these the hardest fights of the clearing campaign. [Reported]

**Khalikha Plains (no city hex)** — nomad horse-archers. In the documented game, skirmishes ended when
the player rescued nomads from **trolls**; their chieftain **Jantri Khali** united the plains clans, paid
5,000 gp and offered an alliance. One player reports triggering the nomad encounter on the road about a
third of the way from Sur Nova toward Zarnix by shuttling a single unit back and forth; another found it
does not appear if you have already attacked the trolls.

**Trolls and Trollhome.** Trolls near Sur Nova may demand **2,000 gp**. One player paid, then tracked
down **Trollhome** and destroyed it with reinforcements (25 points and over 8,000 gp in treasure).
**Where:** in the mountains off the Sur Nova–Zarnix road (the points list), which fits Danny Low's "trolls in the
mountains to the south-east" of Sur Nova. [Verified — two independent accounts agree on the area; no exact
hex is given]

**Tentula (6,21)** — 5,700 people, morale only 10, Baron Tantala, a famously idle city on the Great Blue
Lake. It is not undefended (one player took it against about 500 defenders, in December, to avoid a winter
march home), it can sometimes be had as a vassal for small tribute, and it suffers constant giant raids
from the neighbouring Char.

**The Char (11,22)** — giants, titans and trolls. Clearing it ("The giants of the Char are eliminated from
the western plains") yields the **Wand of the Lake Goddess**, and returning the Wand "greatly helped
Tentula to prosper" (both are Chronicle entries in the recorded campaign).

### 5.4 The Luftgar strongholds and the three relics

**The dragon of the north.** On the mountain route to Gernok waits a dragon — the largest entry in the
game's opponent table — but a strong army kills it in a few rounds: one player took **72,000 gp and 50
points**. Chronicle: "Songs of wonder are sung of … the slayer of the dragon of the north!" It sits on
the south-west approach to Gernok (the points list); Danny Low reached it by the trail running north-east from Sur
Nova through the Tranavan Forest, found it "remarkably easy to kill" with infantry, and says its hoard was
huge. [Verified — three accounts agree it is easy and rich]

**Gernok (15,8)** — goblin homeland (750 goblins at the start, fanatical morale 125), the source of the raids
on the north coast. Taking it awards **the Crown of the Westrealm** ("The Crown of the Westrealm graces the
head of … the heir to the throne!"). Goblins will counter-attack it afterwards, and recruitment there is slow.

**Xafanta (10,15)** — the dwarves of the Lastrul Plateau under the Grand Trow Heben Stenthumble; mining
ceiling 20, and a very large treasure for so few defenders. Many players leave the dwarves alone (one
hoped for an alliance against the orcs). Others use them as a gold and experience mine — see section 9.2.

**Zarnix (13,18)** — the orc fortress in the **Justinid Pass**, the only real route through the central
Luftgar, ruled by Gnardix "the Great Hatred". Expect two big battles. Bring entrenching infantry, massed
bows, and casters with Quake for the walls. Orcs will raid it after you take it — garrison it, because it is
also your road east.

**The tablet north of Zarnix — the Amulet.** In a clearing north of Zarnix stands a stone tablet that names
you the true heir; your ancestor's ghost tells you that you need the Crown and the Sceptre, and gives you the
**Amulet of Aladda** (+50 points). The amulet binds itself to the wearer for life. **Where:** a few squares
north up the road from Zarnix, then west (the points list); "just north of Zarnix in a plain in the mountains", found
by a cavalry reconnaissance in spring (Danny Low). [Verified — two accounts agree]

**Aragon, the demigod.** Players report that a demigod named **Aragon** blocks the road east of Zarnix until
you carry the Amulet; defeating him is worth 10 points in one report, while the points list calls him an
optional fight worth **0**. (The game's opponent table does contain a single "Aragon" entry next to the
Dragon.)

**Dersh (15,21)** — titans and trolls, the hardest stronghold; it lies due west of Lucedia (Danny Low). Titans have long-range missiles and demon
allies; one player lost three heroes there. The reward is **the Sceptre of the Eastrealm** (+60 points).
Titans and giants return to attack it once or twice a year — a player who held it with an army found these
fights a reliable source of experience and gold.

**Medeval Forest (15,13)** — the eastern elves, hostile to all men (structure 12, fortification 10). Optional;
one player used it as a training ground, leading with a large-shield unit to soak up arrows.

### 5.5 The Eastrealm

While you fight in the mountains, the east moves on its own. In the documented game Lucinian enlarged his
army, installed his own man as Earl of Estallah after an assassination, and **took Sothold**.

**Lucedia (20,20)** — 7,500 people, 7,500 gp, ruled by the Council of the Wise and Strong (priests and
Frahali knights who distrust each other). Once you hold the Sceptre, Lucedians on the road demand it; one
player refused, fought them, and Lucedia then surrendered without a battle (+20 points). Another player
reports that waiting after Zarnix triggers further Lucedian events, including (by moving in and out of the
hex one north of the city) an offer from the knights to attack the Dersh together.

**Pudawala (21,16)** — 9,800 people, the richest purse after Tetrada (**12,500 gp**), a fiercely independent
free state under the Pasha El-Ikhom. It may offer an alliance for about 2,000 gp. Conquering it seems to
cost score: one player who did so reloaded, and a walkthrough reportedly ties the last 10 points to how you
treat Pudawala.

**Sothold (20,11)** — 16,500 people, 10,500 gp, Baron Strumberg (your father once served him) with a strong,
disciplined army. If Lucinian has taken it, the exiled Strumberg's armies help you liberate it. **Pay
Strumberg's people on the road:** Danny Low's walkthrough met former supporters of the Baron outside the
city who showed a way around the main defences for 2,000 gold, letting him take the Imperials from the rear;
the Cheatbook points list says to offer money to the former ruler's daughter on the road, after which a
siege takes the city in a couple of turns as a vassal. [Verified — two accounts of a paid approach on the
road; they differ on who you pay]

**Estallah (21,8)** — 12,500 people, a superb harbour (commerce ceiling 35), a corrupt earl, and well-paid,
well-led mercenaries. In the documented game an Estallan force allied with the player against Lucinian — and
then turned out to be led by **Pitlag**, expelled from Paritan years before, who betrayed the alliance.

**Tetrada (21,4)** — 31,500 people, 15,420 gp, walls (fortification 10), and the emperor's family. The final
battle.

### 5.6 The final battle

Every account agrees there is a **steep difficulty spike** here. In the documented win the final battle
against the combined forces of Tetrada and Estallah took three attempts and four hours; another player with
over 1,000 men (seven veteran archer battalions, three mages) was wiped out in two enemy attacks.

What worked:

1. **Come with numbers** — the winning army had over 2,000 men — and with **high-level casters**. One player
   who brought ten high-level mages reports Tetrada fell in minutes; another advises at least three mages
   able to cast Pyro.
2. **Bless every round.** Four priests casting Bless each turn sharply cut losses to arrows.
3. **Screen the bows.** Heroes, infantry and cavalry walk in front so the bowmen can get close.
4. Drive the defenders back into the city, **ring it with archers**, cast Fear and Confuse on anything that
   comes out, and ride it down with cavalry and heroes.
5. **Do not run out the clock** — a battle that times out is a loss for the attacker.
6. The enemy surrendered at about 25 % strength. The victory screen appears when you **end the month**
   after taking Tetrada.

---

## 6. Maps

There is no decoded world map for this game: the world-terrain file (`ARAGON.HT?`) stores four values per
hex whose meaning has not been worked out, and no map images were extracted for it. The trainer's own
strategy guide contains an ASCII map whose city positions are exact but whose mountains, forests and
coasts were sketched by hand from the Notebook; that terrain is **not verified against game data** and
shows things no source confirms (for example an open coastal corridor from Nuralia to Tetrada, whereas
players describe only two ways east — the Justinid Pass at Zarnix and a mountain route by Gernok), so it
is not reproduced here.

**City locator.** The positions below are the coordinates the game itself stores for each city
(x = west → east, y = north → south). Terrain is deliberately left blank. Remember the map behaves as
hexes, so diagonal distances are shorter than this square grid suggests.

```
       x:  0  1  2  3  4  5  6  7  8  9 10 11 12 13 14 15 16 17 18 19 20 21 22 23
 y  0      .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .   (Galation Sea north)
 y  1      .  .  .  .  .  . BR  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .
 y  2      .  .  .  .  .  .  .  .  .  . PA  .  .  .  . NU  .  .  .  .  .  .  .  .
 y  3      .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .
 y  4      . MA  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  . TT  .  .
 y  5      .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .
 y  6      .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .
 y  7      .  .  .  .  .  . AL  .  .  . TR  .  .  .  .  .  .  .  .  .  .  .  .  .   <- you start at Aladda
 y  8      .  .  .  .  .  .  .  .  .  .  .  .  .  .  . GE  .  .  .  .  . ES  .  .
 y  9      .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .
 y 10      .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .
 y 11      .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  . SO  .  .  .
 y 12      .  .  .  . SN  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .
 y 13      .  .  .  .  .  .  .  .  .  .  .  .  .  .  . ME  .  .  .  .  .  .  .  .
 y 14      .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .
 y 15      .  .  .  .  .  .  .  .  .  . XA  .  .  .  .  .  .  .  .  .  .  .  .  .
 y 16      .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  . PU  .  .
 y 17      .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .
 y 18      .  .  .  .  .  .  .  .  .  .  .  .  . ZA  .  .  .  .  .  .  .  .  .  .   <- Zarnix, Justinid Pass
 y 19      .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .
 y 20      .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  . LU  .  .  .
 y 21      .  .  .  .  .  . TE  .  .  .  .  .  .  .  . DE  .  .  .  .  .  .  .  .
 y 22      .  .  .  .  .  .  .  .  .  .  . CH  .  .  .  .  .  .  .  .  .  .  .  .
 y 23      .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .   (Great Blue Lake south)

AL Aladda    MA Marinia   BR Brocada   PA Paritan   NU Nuralia   SN Sur Nova   TE Tentula
TR Tranavan  GE Gernok    XA Xafanta   CH Char      ZA Zarnix    ME Medeval    DE Dersh
SO Sothold   ES Estallah  TT Tetrada   PU Pudawala  LU Lucedia   (Khalikha Plains: no city hex)
```

**Geography from the Notebook** (for orientation, not hex-exact):

* The **Luftgar Mountains** run north–south through the middle; the **Justinid Pass** (Zarnix) is the only
  real route through their centre. Players report a second, goblin- and dragon-guarded mountain route in
  the north by Gernok (the monks of the monastery tell you about it).
* **Rivers:** the **Garroth** forms the impassable western edge, flowing north from the Great Blue Lake to
  the Galation Sea; the smaller **Garrish** runs from Xafanta past Aladda (which it splits east/west) to the
  sea; the **Tranaro** flows north out of the Tranavan Forest; the **Soth** flows east out of Medeval and
  divides the Eastrealm; the **Baudom** flows from the Dersh past Lucedia into the Dalation Ocean.
* **Seas:** Galation Sea to the north, Dalation Ocean to the east, Great Blue Lake to the south.
* **Regions:** Khalikha steppe between the Luftgar and the Garroth south of Sur Nova; the rugged Char hills
  east of Khalikha; the forested Dersh near the south-east coast.

---

## 7. Reference

### 7.1 Cities and regions at the start

From the game's new-game table. "Gold" is the city's own treasury (roughly what a conquest can loot).
Populations differ slightly from the Notebook (e.g. Brocada 2,600 vs 2,000; Sothold 16,500 vs 15,625); the
game's figures are given.

| City | Pos | Pop | Ruler | Morale | Loyalty | Health | Gold | Notes |
|---|---|---|---|---|---|---|---|---|
| **Aladda** | 6,7 | 1,500 | You | 75 | 52 | 85 | 150 | Your capital; tax 30 % (all others 25 %) |
| Marinia | 1,4 | 1,200 | Gardwell, Duke | 50 | 30 | 30 | 315 | Swampy, poor; predatory army |
| Brocada | 6,1 | 2,600 | Petrov, General | 50 | 25 | 80 | 7,150 | Militia; rich purse |
| Sur Nova | 4,12 | 3,400 | none | 35 | 25 | 60 | 350 | No army; rich land; monster-plagued |
| Paritan | 10,2 | 4,450 | Pitlag, Lord | 55 | 50 | 45 | 5,250 | Pirates; best western army |
| Nuralia | 15,2 | 3,250 | Wilfreed, Duke | 40 | 5 | 60 | 1,200 | Professional army, poorly led |
| Tranavan | 10,7 | 150 | Trinangel, Queen | 10 | 25 | 100 | 500 | Western elves |
| Gernok | 15,8 | 750 | Grimlock | 125 | 110 | 20 | 150 | Goblins; **Crown** |
| Xafanta | 10,15 | 850 | Heben Stenthumble | 20 | 10 | 80 | 7,500 | Dwarves; wealthy |
| Khalikha | — | 1,200 | unknown | 50 | 10 | 70 | 100 | Horse nomads |
| Tentula | 6,21 | 5,700 | Tantala, Baron | 10 | 25 | 20 | 1,240 | Idle; giant raids |
| Char | 11,22 | 1,250 | unknown | 100 | 60 | 40 | 315 | Giants; **Wand of the Lake Goddess** |
| Zarnix | 13,18 | 1,850 | Gnardix | 125 | 125 | 25 | 250 | Orc fortress; the pass |
| Medeval | 15,13 | 750 | unknown | 70 | 25 | 80 | 750 | Eastern elves |
| Dersh | 15,21 | 500 | unknown | 100 | 70 | 30 | 755 | Titans, trolls; **Sceptre** |
| Lucedia | 20,20 | 7,500 | Council of the Wise and Strong | 25 | 10 | 50 | 7,500 | Theocracy |
| Pudawala | 21,16 | 9,800 | El-Ikhom, Pasha | 25 | 10 | 50 | 12,500 | Free state |
| Sothold | 20,11 | 16,500 | Strumberg, Baron | 100 | 30 | 40 | 10,500 | Strong army |
| Estallah | 21,8 | 12,500 | Landratoz, Earl | 50 | 15 | 70 | 7,500 | Mercenaries; harbour |
| Tetrada | 21,4 | 31,500 | Lucinian III | 25 | 25 | 100 | 15,420 | The throne |

### 7.2 Development potential

Starting `Devel / Resrc` and the cost of one step while below the ceiling, per category, from the game's
data. Use it to decide which conquests are worth developing. (Structure and Fortification produce no
income.)

| City | Agriculture | Lumber | Mining | Manufacture | Commerce | Structure | Fortification |
|---|---|---|---|---|---|---|---|
| Aladda | 8/13 @60 | 4/5 @100 | 3/4 @250 | 4/5 @250 | 4/5 @200 | 2/3 @250 | 1/2 @500 |
| Marinia | 4/6 @100 | 0/0 | 0/0 | 1/1 @250 | 1/1 @300 | 2/3 @360 | 1/1 @750 |
| Brocada | 4/8 @60 | 0/0 | 1/2 @500 | 1/3 @150 | 2/7 @200 | 4/6 @360 | 2/4 @750 |
| Sur Nova | 4/10 @100 | 1/6 @250 | 2/6 @500 | 1/3 @350 | 1/6 @400 | 4/6 @360 | 1/4 @750 |
| Paritan | 2/6 @100 | 5/8 @150 | 0/0 | 1/3 @250 | 10/16 @300 | 8/12 @400 | 6/8 @500 |
| Nuralia | 12/20 @60 | 2/9 @250 | 1/6 @500 | 1/3 @150 | 4/8 @400 | 6/8 @300 | 4/6 @500 |
| Tranavan | 0/3 @150 | 0/20 @50 | 0/2 @500 | 0/3 @500 | 0/3 @500 | 12/16 @200 | 8/8 @250 |
| Gernok | 2/2 @200 | 0/0 | 3/13 @500 | 1/2 @350 | 1/2 @500 | 12/12 @360 | 8/12 @750 |
| Xafanta | 2/12 @250 | 0/0 | 4/20 @500 | 1/3 @350 | 0/4 @500 | 12/16 @360 | 10/15 @750 |
| Khalikha | 2/12 @80 | 0/0 | 0/0 | 0/1 @350 | 2/5 @400 | 0/1 @360 | 0/1 @750 |
| Tentula | 4/8 @100 | 0/0 | 0/0 | 1/3 @350 | 0/4 @400 | 6/12 @360 | 2/6 @750 |
| Char | 1/2 @80 | 1/7 @250 | 0/1 @500 | 1/1 @350 | 0/1 @600 | 3/3 @360 | 4/4 @750 |
| Zarnix | 1/2 @80 | 0/1 @250 | 0/8 @500 | 1/1 @300 | 2/12 @200 | 2/3 @360 | 4/5 @750 |
| Medeval | 5/5 @150 | 0/0 | 0/0 | 0/1 @500 | 0/1 @500 | 12/12 @200 | 10/10 @250 |
| Dersh | 1/1 @80 | 0/2 @250 | 2/2 @500 | 0/1 @350 | 0/1 @600 | 12/16 @360 | 8/10 @750 |
| Lucedia | 12/20 @80 | 0/0 | 1/10 @500 | 10/15 @350 | 2/3 @400 | 8/10 @360 | 6/10 @750 |
| Pudawala | 20/26 @100 | 5/10 @250 | 8/14 @500 | 5/14 @350 | 8/10 @400 | 11/14 @360 | 8/10 @750 |
| Sothold | 8/28 @100 | 4/8 @250 | 5/10 @500 | 8/15 @350 | 10/20 @350 | 12/12 @360 | 7/9 @750 |
| Estallah | 2/4 @80 | 0/0 | 0/0 | 10/20 @350 | 25/35 @350 | 10/15 @360 | 8/10 @750 |
| Tetrada | 4/5 @300 | 0/0 | 0/0 | 25/40 @350 | 40/75 @350 | 16/16 @360 | 10/10 @750 |

Standouts: **Sothold** (agriculture headroom 20 steps), **Nuralia** and **Lucedia** (cheap agriculture),
**Sur Nova** (room in everything), **Pudawala**, and the eastern commerce giants **Estallah** and **Tetrada**.
Marinia, Char, Dersh and Khalikha are poor investments — vassalise or garrison lightly.

### 7.3 Troop types and characters

Prices per man; upkeep per man per month at level 0 (+10 % per level). "Carry" is weight capacity.
Values are the game's own; where the rule book's Appendix I prints something different it is in brackets
(the program's figures are the ones it charges).

| Type | Buy | Train | Upkeep | Carry |
|---|---|---|---|---|
| Infantry | 4 | 2 | 0.3 | 30 |
| Mounted Infantry | 8 | 3 | 0.5 | 25 |
| Cavalry | 16 | 4 [5] | 1.0 | 20 |
| Bowmen | 12 | 4 | 0.6 | 35 |
| Horse Bowmen | 20 | 5 [6] | 0.8 | 25 |
| Warrior | 40 | 12 [8] | 1.0 | 35 |
| Knight | 80 | 16 | 2.0 | 30 |
| Ranger | 100 | 20 [10] | 2.5 | 30 |
| Priest | 120 | 25 [12] | 3.0 | 20 |
| Mage | 160 | 30 [20] | 4.0 | 10 |

Character prices are base figures; the hire price rises with the character's level.

### 7.4 Equipment

Buy / train / upkeep per man, weight, minimum level. The rule book's training column is consistently
higher than what the game charges; the game's values are shown.

| Slot | Item | Buy | Train | Upkeep | Wt | Min lvl | Notes |
|---|---|---|---|---|---|---|---|
| Armour | Robe | 2 | 0 | 0 | 1 | 0 | Lightest; least protection |
| | Leather | 8 | 0 | 0.2 | 2 | 0 | |
| | Chain | 20 | 1 | 0.5 | 3 | 0 | |
| | Mail | 40 | 2 | 1.0 | 4 | 0 | Blocks long/compound bows |
| | Plate | 80 | 3 | 1.5 | 6 | 3 | Blocks long/compound bows |
| Shield | Small | 2 | 0 | 0 | 1 | 0 | Any shield blocks 2-hand, halberd, pike, long/compound bow |
| | Large | 6 | 1 | 0.1 | 3 | 0 | |
| | Kite | 8 | 1 | 0.2 | 4 | 0 | |
| Weapon | Dagger | 0 | 0 | 0 | 0 | 0 | Default |
| | Mace | 2 | 0 | 0.1 | 0 | 0 | |
| | Sword | 4 | 1 | 0.2 | 1 | 0 | |
| | Halberd | 6 | 2 | 0.3 | 2 | 1 | +4 spec (rule book text says 2nd level for infantry) |
| | 2-Hand sword | 8 | 2 | 0.2 | 2 | 3 | |
| Pole | Spear | 2 | 1 | 0.3 | 1 | 0 | +2 spec |
| | Pike | 4 | 2 | 0.4 | 4 | 4 | +6 spec |
| | Lance | 10 | 2 | 0.6 | 2 | 0 | +2 spec |
| Missile | Thrown spear | 3 | 1 | 0.3 | 1 | 0 | +1 spec at adjacent range |
| | Javelin | 5 | 2 | 0.4 | 2 | 0 | +2 spec at adjacent range |
| | Sling | 1 | 2 | 0.1 | 0 | 0 | |
| Bow | Crossbow | 8 | 1 | 0.4 | 2 | 0 | Cavalry can use it |
| | Short bow | 5 | 3 | 0.6 | 1 | 0 | |
| | Long bow | 15 | 5 | 0.8 | 2 | 3 | |
| | Compound bow | 25 | 8 | 1.0 | 3 | 5 | Longest range |
| Horse | Light | 50 | 2 | 1.5 | carries 10 | 0 | Stacks at 4 pts/man |
| | Medium | 75 | 3 | 2.0 | carries 20 | 0 | 5 pts/man |
| | Heavy | 100 | 4 | 2.5 | carries 25 | 2 | 6 pts/man; big shock bonus |
| Barding | Leather | 10 | 0 | 0.6 | 5 | 0 | |
| | Chain | 20 | 1 | 0.8 | 8 | 0 | |
| | Mail | 40 | 2 | 1.0 | 12 | 2 | |

"Spec" is the special bonus shown on the Unit Data screen: for hand weapons it applies to charge and
overrun combat, for missiles when firing at an adjacent hex. Priests and mages have inherent bonuses in
both.

### 7.5 Unit stacking quick reference

| Mount | Points per man | Max men per hex |
|---|---|---|
| On foot | 2 | 100 |
| Light horse | 4 | 50 |
| Medium horse | 5 | 40 |
| Heavy horse | 6 | 33 |

### 7.6 Spells

One spell per level, by class (the rule book's Appendix II and the in-game spell menus agree):

| Lvl | Ranger | Priest | Mage |
|---|---|---|---|
| 1 | Grow | Vigor | Light |
| 2 | Dry | Light | Slow |
| 3 | Light | Rally | Confuse |
| 4 | Wither | Xhaust | Fear |
| 5 | Mud | Bless | Mud |
| 6 | Vigor | Heal | Bridge |
| 7 | Rally | Fear | Haste |
| 8 | Xhaust | Prayer | Pyro |
| 9 | Heal | Tower | Quake |
| 10 | Fear | Quake | Teleport |
| 11 | Bridge | Cure | Disint |
| 12 | Tower | Disint | Gate |

| Spell | Effect |
|---|---|
| Bless | Defensive bonus to the caster's whole army for one turn (scales with level) |
| Bridge | Creates a crossing over a river hex |
| Confuse | Tries to dislodge entrenched enemies from a hex |
| Cure | Restores a percentage of lost hits to **every** unit in the caster's hex |
| Disint | Damages structures, walls and **all** units in the target hex — including yours |
| Dry | Reduces mud in a hex |
| Fear | Lowers morale of all enemies in a hex; can disperse them |
| Gate | Summons a troll or demon that fights for you (arrives with no movement) |
| Grow | Thickens vegetation (fails on bare ground) |
| Haste | More movement for selected units in the caster's hex; costs stamina, can cause damage if stamina goes negative; cast before moving (it is a percentage of current movement) |
| Heal | Restores hits to one unit in the caster's hex |
| Light | Lights a radius around the caster and reveals every unit in lit hexes (not behind obstacles) |
| Mud | Adds mud to a hex (dashed lines) |
| Prayer | Army-wide defensive bonus that carries over turns, decaying 75 % per turn |
| Pyro | Multi-hex attack around the target; never harms your own or allied units; damage, range and area grow with level |
| Quake | Reduces structures and walls in a hex; harms no units |
| Rally | Restores morale to all units in the caster's hex |
| Slow | Cuts enemy movement in a hex on their **next** turn |
| Teleport | Moves everything in the caster's hex (caster included) to a new destination; range grows with level |
| Tower | Builds a fortification in a clear, non-town hex |
| Vigor | Restores stamina to all units in the caster's hex |
| Wither | Reduces vegetation |
| Xhaust | Drains stamina from an enemy unit |

### 7.7 Opponents

The game's opponent table holds generic infantry, elite, heavy, cavalry, bowmen, horse-bowmen, priest and
mage formations for its various armies, plus four single named monsters: the **Cyclops**, the **Minotaur**,
**Aragon** the demigod and the **Dragon** (the last two with by far the largest figures in the table; the
individual columns have not been decoded). Races and forces you will meet: orcs (Zarnix), goblins (Gernok), giants (Char),
titans and trolls (Dersh, Trollhome), demons (summoned by enemy priests and by your own *Gate*), cultists
and evil priests, elves (Tranavan, Medeval), dwarves (Xafanta), nomad horse-archers (Khalikha), pirates and
human city armies.

### 7.8 Hard limits

| Limit | Value |
|---|---|
| Units | 60 |
| Characters (including you) | 20, gated by your level |
| Stacking | 200 points per hex |
| Tax | 0–80 % |
| Battle length | 23 turns (rule book); quit allowed from turn 7 |
| Score | 500 maximum |
| Save letters | A–Y |
| Start | April 871 QJ, Aladda, 6,500 gp, 100 soldiers |

---

## 8. Tips & strategy

**Economy**

* Develop every city you keep up to its `Resrc` line, cheapest categories first, and then stop. Early
  development pays for itself many times over.
* Expect most of your money to come from **battle treasure**, not taxes — city income is modest. Keep a few
  hundred gold in reserve at all times: resupplying archers and casters mid-battle costs gold, and with an
  empty treasury they run dry.
* Low tax plus Agriculture and Structure keeps morale and loyalty up; high-loyalty cities are quieter.
* Vassals give gold with no garrison, no development and no monster attacks — ideal for distant or poor
  cities. Hold and develop the cities that produce recruits.

**Army**

* Move as **one big army**. Single scouting units get eaten by random encounters; only garrisons stay
  behind.
* Combined arms win: infantry (pikes/spears) to hold and to stop cavalry, bowmen to grind, cavalry and
  heavy heroes to finish, priests to Bless/Rally/Cure, mages for Fear, Confuse, Pyro and Teleport.
* Put a priest and a mage (or a ranger with bow units) in every major stack.
* Re-check equipment at unit levels 1, 2, 3, 4 and 5 — that is when halberds, heavy horses and mail
  barding, long bows and plate, pikes, and compound bows unlock.
* **Replace losses with new units** rather than diluting veterans; use priests' healing to keep elite units
  alive.
* Train in winter. A trained unit is locked for the month anyway.
* Strip expensive equipment from a hero or unit before decommissioning to get the refund.
* Title your heroes ("Lord…", "Archmage…") so they are easy to find in long placement lists.

**Battle**

* Defending: entrench infantry and fighter heroes on the walls, bows and casters behind, cavalry held back
  to counter-attack, Slow/Mud/Fear on the attackers, then charge when their momentum dies.
* Attacking a city: if the garrison sorties, form a line and beat it in the open first; if it stays inside,
  stand just outside its archers' reach and shoot, protect your bows and casters, then send the heavy units
  through the gap.
* Shoot at **stacks** — every unit in the hex takes the volley. Conversely, do not pile all your units into
  one hex when enemy archers are about.
* Watch the turn counter: a battle that times out is lost by the attacker.
* `List` at the start of your turn tells you whether a Decisive result is in reach before you quit.
* Fighting one extra round when the enemy is about to give up usually means more loot and experience.

**Common mistakes**

* Marching in December–February (attrition per hex entered).
* Leaving newly conquered monster cities without a garrison — the monsters come back.
* Treating Disint as a free nuke — it hits your own units in the hex.
* Going south too early before the north is secure.
* Arriving at Tetrada with low-level casters.

---

## 9. Cheats & exploits (no trainer needed)

Tags: **[Verified]** = two independent sources agree, or this repository's own analysis of the game's files
confirms it; **[Reported]** = a single source. Player reports below come mostly from the CRPG Addict's 2013
playthrough and its comment threads; each is attributed.

### 9.1 Built-in cheat codes, debug modes and launch switches

**No built-in cheat codes are known for Sword of Aragon.** A sweep of every readable string in the three
game programs (`SWORD.EXE`, `ARAGON.EXE`, `HEXWAR.EXE`) shows no cheat or debug text, and none of the web
sources consulted mentions one. Caveat: the program is compiled QuickBASIC that cannot be disassembled
usefully, so a hidden key cannot be ruled out with certainty. [Verified — repo analysis plus web sources]

What the game does offer:

| Switch / option | How | Effect | Tag |
|---|---|---|---|
| Display / sound letters | `SWORD C`, `H`, `T`, `E`, `V` (combinable, e.g. `SWORD EV`) | Force CGA, Hercules, Tandy or EGA/VGA; `V` turns sound off | [Verified — rule book and program text] |
| Monster difficulty | Set-up screen: `Z`, then `E`asy / `A`verage / e`X`pert | Sets the strength of computer-controlled forces. One player says it changes only enemy hit points, not the AI; another says the hard level adds quests and vassal options — the two reports conflict. | Setting [Verified]; effects [Reported] |
| Demo | Start menu: `D` | Runs the game's demonstration mode | [Verified — option text in `SWORD.EXE`]; contents unconfirmed |
| AutoMV | Tactical menu `A` | Lets the computer fight your side for a turn (Fanatic / Attack / Moderate / Defense) — useful for routine mop-ups | [Verified — rule book and program text] |

### 9.2 Gameplay exploits and bugs

**Money and experience**

* **Xafanta as a gold mine.** The dwarves of Xafanta hold a huge treasure for so few defenders (one player
  put it at about 84,000 gp, suspecting a data error). Players report taking it, abandoning the city so the
  dwarves reoccupy it, and attacking again for the same treasure — one camped outside and "repeatedly
  demolished" it while training troops elsewhere. The Cheatbook points list gives the same trick (about
  84,000 per conquest, using Pyro at the city's single entrance and retaking it repeatedly). [Verified —
  two players (AAY, Ryan) independently plus the Cheatbook list; the game's data does give Xafanta a
  7,500 gp treasury with only 850 inhabitants]
* **Solo Pyro mage vs. Xafanta.** Several players report that a single mage with *Pyrotechnics* can
  conquer Xafanta alone and gain many levels and much gold in one fight. [Verified — three independent
  player reports (Ake109, Alberto, Prodigal)]
* **One more round.** When the enemy is about to surrender, playing one more round yields more treasure
  (treasure scales with enemy losses) and heals units. [Verified — the CRPG Addict and commenter Atom]
* **Recurring counter-attacks as income.** Holding the Dersh with an army: titans or giants return once or
  twice a year, each time worth about 15,000 gp and good experience. [Reported — commenter Atom]
* **Hidden monster lairs.** Evil bases hidden off the roads spawn monster attacks; finding and destroying
  them ends those attacks and pays tens of thousands of gold. [Reported — commenter lvdogma]
* **Patrol for experience.** Patrolling near newly conquered cities fights monsters that are weaker than
  city garrisons — cheap experience and loot. A variant: walk the army out half its movement looking for
  random encounters and walk back. [Verified — rule book "General Strategies" and commenter AAY]
* **Equipment refund.** Decommissioning sells a unit's equipment back; strip a hero's gear before
  dismissing him to recover part of the cost. [Verified — rule book and commenter AAY]
* **Negative recruiting.** Entering a negative number of recruits in Sur Nova is reported to give a large
  army boost "at the cost of the town". [Reported — commenter A.M.J. Hunt; exact screen not stated]
* **Mass conscription.** Late in the game, conscripting large numbers from the southern towns is reported
  to bring in a lot of cash, and the conscripts, armed with nothing, made cheap fodder for the final
  battles. [Reported — anonymous commenter, 2020]
* **Hero hiring.** Repeatedly hiring warriors is reported to give them fresh moves and to level heroes
  quickly. [Reported — commenter Alberto; details unclear]

**AI blind spots and tactical tricks**

* **The AI is passive.** Enemy units dither, retreat into cities and send archers out in small groups;
  allied armies tend to sit still. Standing just outside a city garrison's bow range and shooting until it
  surrenders works repeatedly. [Verified — CRPG Addict and contemporary reviews summarised on Wikipedia]
* The AI tends to head for the **centre of the battlefield**, which is also what decides territorial
  control. [Verified — two players independently (AAY and an anonymous commenter)]
* **Teleport hit-and-run.** Casters stacked with bowmen teleport into range, fire, and teleport back out
  of line of sight. [Reported — anonymous commenter]
* **Seeing the unseen.** Using `Show` while moving the cursor is reported to reveal units in hexes you
  cannot otherwise see. [Reported — commenter AAY]
* **Random deployment.** Pressing `ESC` at the placement step places your units automatically — useful
  when the army is bigger than the deployment area. [Reported — commenter Ryan; the game's own "Random
  placement of…" message confirms the feature exists]
* **An empty Aladda.** After Sur Nova is taken an adviser says Aladda is safe from random attacks, so its
  garrison can march. [Reported — commenter AAY]
* **The AI picks targets by type.** The computer prefers to attack knights, cavalry and infantry; archers and
  spell-casters rank low, so with sensible positioning and stacking your bow units and casters "will never be
  attacked". [Reported — Danny Low's 1989 walkthrough]
* **Morale tells you who will break.** A unit at morale 1 or less is panicked: it runs if you try to move it,
  and stacking it with steady units panics them too. At morale 2 it can still attack but will be dispersed
  whatever the result. [Reported — Danny Low]
* **Split big units.** Every attack costs stamina, so one 100-man unit facing ten enemy units can tire before
  it finishes them and then be attacked freely; two 50-man units avoid that. [Reported — Danny Low]
* **Farm the nomad encounter.** The rare Khalikha encounter (horse-bowmen under troll attack, worth 10 points
  and an alliance) can be coaxed out by shuttling units back and forth on the road about a third of the way
  from Sur Nova to Zarnix — swapping units between two adjacent stacks works. [Verified — CRPG Addict
  commenter and the Cheatbook points list independently]
* **Timing beats force at Marinia.** March on Marinia as soon as you hear the old Duke has died: earlier and
  the Duke still rules, later and Malacon has taken it; only while the rabble holds the city can you win
  Malacon as a vassal. [Verified — Danny Low and the points list agree; the CRPG Addict's game matches]

**Bugs to avoid**

* **Level overflow.** One player reports that characters at level 128 cast spells as if they were level 1
  (while keeping their hit points), and that the game hangs if a character reaches level 256 — do not level
  anyone that high. [Reported — commenter Alberto]
* **Heroes stranded in the sea.** At the start of a month new heroes can appear in the top-left corner of
  the map on water, stuck there and still counting against your 20-character limit; reload the previous
  month's save. [Reported — commenter AAY]
* **Line of fire.** "Line of Fire Blocked." appears in situations where the terrain does not obviously
  block. Expect it, and move archers rather than retrying. [Reported — CRPG Addict]

### 9.3 Save and file tricks

* **Save often, especially before every battle.** `Q` offers a save under any letter **A–Y**; answer **Yes**
  to "Return to GAME select screen?" and use **Old Game** to carry on. With 25 letters you can keep a
  rolling set of saves and reload a lost battle. [Verified — rule book and program text]
* **Back up a save by copying its four files.** Each letter is a set: `ARAGON.HS<L>` (kingdom), `ARAGON.HR<L>`
  (army roster), `ARAGON.HI<L>` (Chronicle) and `ARAGON.HT<L>` (world map). Copy all four together to a
  backup folder to protect a campaign or branch it (copy them back, or rename all four to another free
  letter, to restore). The save menu only offers A–Y; the `Z` files are the game's own scratch copy, so
  leave them alone. [Verified — repo analysis of the save files]
* **Erase before reusing a letter.** A letter in use must be erased (`Z` on the Old Game screen) before a
  new game can be started on it. [Verified — rule book and program text]
* **Easy mode.** Choose **Easy** monster difficulty, play a **Warrior** (half-price infantry, fastest levels,
  five caster henchmen) and accept the standard units. [Verified — rule book and program data]
* **Speed.** Use `+` to shorten message delays, and raise DOSBox's CPU cycles if battles drag; nothing in
  the game is known to depend on processor speed. [Reported — reviews note slow battles]
* **Copy protection.** Answer it from the table in section 1 rather than hunting for the poster. The
  CRPG Addict suspected that a wrong answer had no consequence in his copy; the program does contain a
  final "too bad!" refusal, so use the table. [Verified — answer key from `SWORD.EXE` and the rule book]

For direct memory/save editing, see the [Sword of Aragon trainer](../SwordOfAragonTrainer/README.md).

---

## 10. Sources

**Confidence legend.** Facts stated without qualification in sections 1–8 come from the rule book, from the
game's own data (read out of the executables and checked against saved games by this repository's
analysis), or from two agreeing sources. Player reports are attributed as such. In section 9,
**[Verified]** = two independent sources or this repository's analysis of the game files; **[Reported]**
= one source.

**This repository**

* [Sword of Aragon trainer README](../SwordOfAragonTrainer/README.md)
* [Reverse-engineering notes](../SwordOfAragonTrainer/docs/RE.md) — copy-protection answer key, unit and
  equipment price tables, the class discounts (proved over 623 saved units), city and starting-army tables,
  save-file layout, hard limits.
* [Earlier strategy guide](../SwordOfAragonTrainer/docs/StrategyGuide.md) — cross-checked, not copied;
  corrections noted below.
* Strings read directly from `SWORD.EXE`, `ARAGON.EXE` and `HEXWAR.EXE` (menus, game-over texts, the
  new-game city and development table, opponent table) and the Chronicle of Deeds files of the 15 saves in
  the analysed install.

**Rule book**

* *Sword of Aragon* rule book (SSI, 1989; text edition distributed with the CD compilations,
  `saragon.pdf`): set-up, menus, the Notebook of the Duke of Aladda, Appendix I (units and equipment)
  and Appendix II (spells).

**Web**

* The CRPG Addict, *Game 107: Sword of Aragon (1989)* —
  https://crpgaddict.blogspot.com/2013/07/game-107-sword-of-aragon-1989.html
* The CRPG Addict, *Sword of Aragon: The Empire Grows* —
  https://crpgaddict.blogspot.com/2013/07/sword-of-aragon-empire-grows.html
* The CRPG Addict, *Sword of Aragon: A Chronicle of Deeds* —
  https://crpgaddict.blogspot.com/2013/07/sword-of-aragon-chronicle-of-deeds.html
* The CRPG Addict, *Sword of Aragon: A Conqueror's Mentality* —
  https://crpgaddict.blogspot.com/2013/07/sword-of-aragon-conquerors-mentality.html
* The CRPG Addict, *Sword of Aragon: Won!* — https://crpgaddict.blogspot.com/2013/07/sword-of-aragon-won.html
* The CRPG Addict, *Sword of Aragon: Final Rating* —
  https://crpgaddict.blogspot.com/2013/07/sword-of-aragon-final-rating.html
  (the reader comments on these six posts are the source of most player tips in sections 5 and 9;
  commenters are named where cited)
* Wikipedia, *Sword of Aragon* — https://en.wikipedia.org/wiki/Sword_of_Aragon (release history, review
  summary)
* Black Gate, *Vintage Bits: Sword of Aragon* (2013) —
  https://www.blackgate.com/2013/04/24/vintage-bits-sword-of-aragon/ (CD compilations, DOSBox note, elves
  and lumber)
* Danny Low, *Sword of Aragon Walkthru*, The Electronic Gamer, 1989 (written as a chronicle of "Arthur of
  Aladda"; 450/500 points) — copy on the *Fan Club* CD at discmaster:
  https://discmaster.textfiles.com/view/10989/FANCLUB1.ISO/losung/aragon.txt (timing at Marinia, AI target
  priority, morale, the monastery and Sur Nova monsters, the Amulet's and the Dersh's locations, relic order)
* *Sword of Aragon* 500-point list and tips (Cheatbook reader submission mirrored on Cyberly; credited to
  "Louie" on the walkthrough page and "David K." on the cheats page):
  https://www.cyberly.org/game-cheats/pc-walkthroughs/sword-of-aragon.html and
  https://www.cyberly.org/game-cheats/pc/sword-of-aragon.html (500-point ledger, monastery, Trollhome,
  Amulet and dragon locations, encounter farming, Xafanta, Sothold)

**Corrections to the earlier in-repo strategy guide**

* It says score comes "from conquests and from victory margins in battle"; the saves and player reports
  show score is awarded for story deeds (monsters slain, relics, encounters). The battle-summary "Battle
  Score" governs experience, not the 500-point score.
* It calls Tentula "undefended-ish"; a player took it against about 500 defenders.
* It says taking Gernok "removes the goblin raids on the north coast permanently, which retires several
  garrisons"; players report goblins attacking Gernok itself after the conquest.
* It presents Marinia as an "easy Decisive win"; players found the assault hard and the Malacon vassal
  event the better route.
* Its world map's mountains, forests and coasts are hand-drawn (only the city positions are data), and the
  open north-coast corridor it shows is not supported by any source.
* It omits the tactical `Show` command, the Hand/Charge/Overrun melee modes, and the relic locations.

**Not verified**

* Whether all three relics are strictly required for the victory screen. One commentator describes them as
  making the throne "easier" to claim; Danny Low's walkthrough held Tetrada without the Sceptre and was
  crowned only after bringing all three back, which points the other way (§1). No source states the rule.
* The Ranger's bowmen discount (stated by the rule book; no Ranger save was available to confirm it, and
  no web source discusses it).
* What the difficulty setting changes, and what the Demo option shows (no web source describes either).
* Exact hexes of the cyclops and the hidden monster lairs. The monastery (east of Sur Nova on the road, then
  south), Trollhome (mountains off the Sur Nova–Zarnix road) and the Amulet (north of Zarnix, then west) are
  now located roughly from two accounts each, but without coordinates.
