# Might and Magic Book One: The Secret of the Inner Sanctum — Clue Book & Strategy Guide

*New World Computing, 1986 (Apple II original; IBM PC port 1987) · Covers: the IBM PC DOS release (`MM.EXE`, "COPR. 1986,1987 – JON VAN CANEGHEM") run under DOSBox — the build this repository's [Might and Magic 1 trainer](../MightAndMagic1Trainer/README.md) targets*

> **Spoiler levels.** Sections 1–4 are spoiler-light. Section 5 (Walkthrough) and the maps in section 6 are full spoilers, including every riddle answer and both cipher solutions. Section 9 names puzzle answers too.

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

The land of **Varn** is ruled from Castle Alamar by King Alamar, but the man on the throne is not the king. An alien prisoner has escaped and taken a noble's place; the real Alamar is held in a force field deep in the "legendary" sixth castle, Castle Doom. Your party starts in the town of **Sorpigal** knowing none of this. Rumours, statues, castle lords and two scattered ciphers lead you to the truth and to the **Inner Sanctum**, where you learn what Varn really is. The ending links straight into *Might and Magic II*.

### Win condition

Reach the Inner Sanctum on the Astral Plane and be judged "worthy for transfer". The game's own gold cipher (section 5.13) lists the requirements:

- unmask the impostor king (the Eye of Goros, then escape the Soul Maze by naming him);
- return from the Astral Plane through **five different projectors**;
- come back a sixth time carrying the **Key Card** (won from the Volcano God);
- have reached at least **level 9**.

The Data Keeper then rates the party's "performance total" and awards **+500,000 experience**. A late text adds that the Gates to Another World in region B-1 open only for *Might and Magic Book Two*.

### What kind of game it is

- **A first-person, square-grid party RPG** ("blobber"). Up to six adventurers move as one block, one square at a time, turning in 90° steps. The 3-D window shows 3 squares wide by 4 deep (manual).
- **Fifty-five maps, each 16 × 16 squares:** five towns, a 5 × 4 grid of twenty outdoor regions, nine natural caverns, six castles, and fifteen "dimensions" (strongholds, dungeon levels, a maze and a plane). There is no automap; the manual expects you to map on paper.
- **Open world.** Almost all of the middle game can be done in any order you can survive. The outer corners of the map are the most dangerous.
- **Experience is spent, not just earned.** Levels are bought at a training hall once you have the experience.
- **Hard start.** New characters own a club and ten food. *Computer Gaming World*'s Scorpia complained about exactly that.

### Versions

| Platform | Year | Notes |
|---|---|---|
| Apple II | 1986 | The original. The 1987 manual and the official hint book are written for it. |
| **IBM PC (DOS)** | **1987** | **Covered here.** CGA, Hercules, Tandy 1000 and EGA graphics (chosen with `GRAPHSET.EXE`); PC-speaker sound. |
| Commodore 64, Macintosh, several Japanese computers | 1987–1988 | Other computer ports. |
| NES | 1990 (Japan), 1992 (North America) | A substantially reworked console version. Its cheat codes do not apply here. |
| PC Engine CD | 1992 | Japan only. |

The DOS version was later bundled with *Might and Magic VI*'s Limited and Special Editions (Wikipedia) and is still sold digitally as part of series bundles; GOG's forum has active threads about it.

### Running it today

- **DOSBox** runs it without tuning. MM1 is turn-based, so emulator speed only affects animation and message pauses.
- **Graphics.** A DOS install runs `GRAPHSET` once, which asks for the adapter ("1 – CGA, 2 – Hercules, 3 – Tandy 1000, 4 – EGA") and writes the answer to `GACARD.DTA`. Choose **4 (EGA)** under DOSBox for the best colours. Some packaged copies run `GRAPHSET` from their launcher every time.
- **Saving.** You can only save by **signing in at an inn**. Everything about your party is written to `ROSTER.DTA`, the only save file the game uses (section 9.3).
- **Copy protection.** The original floppy release checked for the original disk in drive A ("THERE IS NO AUTHORIZED COPY OF MIGHT AND MAGIC IN DRIVE A"). Digital re-releases start without it. No manual-lookup question appears in the DOS program's text.

---

## 2. Getting started

### 2.1 The main menu

| Key | Action |
|---|---|
| `C` | Create new characters |
| `V` | View all characters on the roster (up to 18 slots) |
| `1`–`5` | Go to a town: 1 Sorpigal, 2 Portsmith, 3 Algary, 4 Dusk, 5 Erliquin. You see the characters lodged at that town's inn. |

At an inn, **Ctrl + the character's letter** adds them to (or removes them from) the party, and `X` leaves the inn. Every new character starts in Sorpigal. A party can only be formed from characters lodged at the same inn.

### 2.2 Rolling a character

1. Press `C`. Seven statistics are rolled, each **3–18**: Intellect, Might, Personality, Endurance, Speed, Accuracy, Luck.
2. Press **Enter to re-roll**, as often as you like. The screen lists the classes the current roll qualifies for.
3. Pick a **class** (1–6), then a **race**. Race changes some statistics (table below). If you dislike the result, press **Esc**: the statistics return to the roll you had before choosing a class, so you can try another race on the same roll.
4. Pick **alignment** (Good, Neutral, Evil), **sex**, and a **name** (up to 15 characters), then answer `Y` to *Save Char*.

**Class requirements.** Each class needs its prime statistics (table in 4.2). This repo's reference data uses a minimum of 12 in each prime statistic; the creation screen is the authority, since it only offers the classes your roll allows. The official hint book advises primes of **15+**.

**Race modifiers and hidden resistances** (official *Adventurer's Guide*, 1987; the manual lists the same resistances in words):

| Race | Statistic changes | Built-in resistance |
|---|---|---|
| Human | none | 70% fear, 25% sleep |
| Elf | +1 Intellect, +1 Accuracy, −1 Might, −1 Endurance | 70% fear |
| Dwarf | +1 Endurance, +1 Luck, −1 Intellect, −1 Speed | 25% poison |
| Half-Orc | +1 Might, +1 Endurance, −1 Intellect, −1 Personality, −1 Luck | 50% sleep |
| Gnome | +2 Luck, −1 Speed, −1 Accuracy | 20% magic |

### 2.3 Building a party

- **One of each class** is the manual's and the hint book's recommendation: Knight, Paladin, Archer, Cleric, Sorcerer, Robber. Only the Robber can reliably open locks and disarm traps.
- **Endurance matters more than anything else.** Every level adds a die roll plus an Endurance bonus to hit points (4.3). Endurance below 9 *costs* hit points every level. Re-roll until your front-liners have 15+.
- **A fast Sorcerer** acts first in combat. That is when Sleep is cast (hint book).
- **Mix the sexes, or plan around it.** The town of Portsmith drains male characters ("MALES ARE DRAINED!"), and one astral brother lives there. The cavern under Portsmith has a Pool of Reversal that swaps a character's sex.
- **Mix the races** for their hidden resistances (manual).
- **Alignment** decides which items a character can use and how the castle prisoners are judged (5.12). Good and Evil items cannot be used by the other alignment.
- **Spare characters.** You can keep up to 18 on the roster. A spare character can hold items at the inn while the party is out (9.3).

### 2.4 The first hour

1. **Equip.** Everyone starts with a club in the backpack and 10 food. Open each character (`1`–`6`) and `E`quip it.
2. **Shop.** In Sorpigal, buy the best weapons and armour you can afford from *B and B Blacksmiths*. Buy food at *Eulard's Fine Foods*. The manual includes a sample map of Sorpigal, and the town's statues are worth searching.
3. **Fight near town.** The hint book notes that the closer you are to town, the safer it is. After **every** fight, press `S` to **Search** the square: most treasure is only found that way (manual).
4. **Rest** (`R`) to restore hit points and spell points. It costs one food per character, and you may be attacked.
5. **Train** at the training hall (Worg's in Sorpigal) as soon as you have the experience. Experience does nothing until you pay to train.
6. **Sign in at the inn** to save, often.
7. **First quest.** Take the stairs to the cavern under Sorpigal and find the elderly man behind a desk (rumour: "SEE MAN IN CAVE BELOW (1,2)"). He asks you to carry a scroll to the wizard Agar in Erliquin (5.2).

---

## 3. Controls

The command letters below are printed by the DOS `MM.EXE` itself. Descriptions come from the 1987 manual.

### 3.1 Exploring

| Key | Command | Notes |
|---|---|---|
| Arrow keys | Move forward / back, turn left / right | The whole party moves one square. Unlocked doors open as you walk through. |
| `O` | Order | Rearrange the marching order. |
| `P` | Protect | List spells currently protecting the party, including remaining light units. |
| `R` | Rest | Restores HP and SP and uses 1 food per character. Protection spells end. "TOO DANGEROUS TO REST HERE!" in some squares. |
| `S` | Search | Find treasure or hidden items on the square. Always do this after a fight. |
| `B` | Bash | Force a locked door. May set off its trap. |
| `U` | Unlock | One character tries to pick the lock. Robbers are the only class with a real chance. Each failure makes a trap more likely. |
| `Q` | Quick reference | HP, SP, AC and condition for the whole party. |
| `1`–`6` | View character | Opens the character sheet (next table). |
| `V` | Volume | Sound on/off (manual; not shown on screen). |

### 3.2 Character sheet

| Key | Command |
|---|---|
| `C` | Cast a spell outside combat: enter the spell **level**, then its **number** (section 7) |
| `E` / `R` | Equip an item from the backpack / remove an equipped item. 6 equipped + 6 backpack slots. |
| `U` | Use an item's special power |
| `D` | Discard a backpack item |
| `T` | Trade gold, gems, food or an item to another character |
| `S` | Share gold, gems or food evenly across the party |
| `G` | Gather all the party's gold, gems and food onto this character (food stops at 40) |
| `#` | View another character |

### 3.3 Encounters

| Key | Option | Effect |
|---|---|---|
| `A` | Attack | Start combat. |
| `B` | Bribe | Monsters name a price (usually all your gold, gems or food). You can refuse. |
| `R` | Retreat | If it works, the party is moved to the **safest** square of the current 16 × 16 map. |
| `S` | Surrender | More likely to work than retreat. The party is moved to a **more dangerous** square and may lose food, gold and gems. The manual notes that surrendering can be the way into a prison or treasure room. |

If you surprise the monsters you may simply walk away. If they surprise you, combat starts at once. Your choice here can shift alignment ("*** ALIGNMENT SLIPS ***").

### 3.4 Combat

| Key | Action |
|---|---|
| `A` | Attack the monster in position A (melee) |
| `F` | Fight: melee attack on a chosen monster in reach |
| `S` | Shoot a missile weapon. Archers can shoot even while in melee. |
| `C` | Cast: spell level, then number, then target |
| `U` | Use an item |
| `B` | Block: better Armour Class for this round |
| `E` | Exchange places with another party member |
| `R` | Retreat (the whole party). Less likely to work than the encounter Retreat, but the chance grows each round. |
| `D` | Delay: message speed 0 (fastest) to 9; default 5. Does not use the turn. |
| `P`, `Q`, `#` | Protect list, quick reference, view character. Do not use the turn. |
| `Ctrl`+`A` | Quick action (manual, "advanced players"): attack A if in melee, otherwise shoot A, otherwise block. |

A `+` beside a character or monster means it can fight hand to hand this round. After combat the party returns to its normal marching order.

### 3.5 Town services

| Place | Menu |
|---|---|
| Blacksmith | `A`–`F` to buy (a `-` marks items this character cannot use), sell, `G` gather gold, `#` switch character. Items sell for half their value (hint book). |
| Food store | Buy food (40 per character maximum). |
| Temple | `A` restore health, `B` uncurse items, `C` restore alignment, `D` make donation |
| Tavern | `A` have a drink, `B` tip the bartender, `C` listen for rumours |
| Training hall | Shows the cost; `A` commence training |
| Inn | Sign in = save and leave the party there |

---

## 4. How the game works

Where a rule comes from this repository's disassembly of `MM.EXE` rather than from the manual, it says so.

### 4.1 Statistics (manual)

| Statistic | What it does |
|---|---|
| Intellect | Sorcerer spell points (Sorcerers and Archers) |
| Might | Melee damage bonus |
| Personality | Cleric spell points (Clerics and Paladins) |
| Endurance | Hit points gained every level (4.3) |
| Speed | Turn order in combat; also improves Armour Class |
| Accuracy | To-hit bonus |
| Luck | "Succeeding when all else fails". GOG players link it to traps and saving throws. |

Ratings start at 3–18. Spells and items can push them past 18. A statistic that drops to **0 kills** the character. Each statistic has a *normal* and a *current* value. Resting restores current to normal, which is why temporary boosts and drains wear off when you sleep.

### 4.2 Classes (manual; hit die from this repo's disassembly)

| Class | Prime statistics | HP per level | Spells | Armour & weapons |
|---|---|---|---|---|
| Knight | Might | 1–12 | none | Anything not restricted by alignment or class |
| Paladin | Might, Personality, Endurance | 1–10 | Cleric, from higher levels | Anything; cannot use missile weapons in melee |
| Archer | Intellect, Accuracy | 1–10 | Sorcerer, from higher levels | Any weapon, chain mail or lighter, **no shield**; can shoot in melee |
| Cleric | Personality | 1–8 | Cleric | Chain mail or lighter, shield; club, mace, flail, staff, great hammer only; no missile weapons |
| Sorcerer | Intellect | 1–6 | Sorcerer | Padded armour only, no shield; club, dagger, staff |
| Robber | none | 1–8 | none | Ring mail or lighter and a shield; one-handed weapons, sling and crossbow; picks locks and disarms traps |

Starting HP equal the class's maximum roll plus the Endurance bonus (manual).

### 4.3 Hit points and Endurance (disassembly — confirmed)

Each level gained adds **one roll of the class die + the Endurance bonus**, with a minimum of 1.

| Endurance | Bonus HP per level | | Endurance | Bonus HP per level |
|---|--:|---|---|--:|
| 40+ | +10 | | 17–18 | +3 |
| 35–39 | +9 | | 15–16 | +2 |
| 30–34 | +8 | | 13–14 | +1 |
| 27–29 | +7 | | 9–12 | 0 |
| 24–26 | +6 | | 7–8 | −1 |
| 21–23 | +5 | | 5–6 | −2 |
| 19–20 | +4 | | under 5 | −3 |

The Pool of Health's permanent Endurance gain (5.14) is therefore the most valuable of the stat boosts.

### 4.4 Experience and training (disassembly)

You level up only by paying at a training hall once your experience reaches the threshold. The maximum level is **200**. There are two experience curves:

- **Group A — Knight, Cleric, Robber:** 1,500 to reach level 2.
- **Group B — Paladin, Archer, Sorcerer:** 2,000 to reach level 2.

Both curves double each level up to level 9, then add a fixed amount per level. The structure is confirmed; the exact numbers below come from constants read off the decompile. They agree with this repo's sample roster (a level 9 Knight with 255,493 XP and a level 9 Sorcerer with 257,318 XP). The manual's own rule of thumb is "about 2,000 for level 2, roughly doubling".

| To reach level | Knight / Cleric / Robber | Paladin / Archer / Sorcerer |
|--:|--:|--:|
| 2 | 1,500 | 2,000 |
| 3 | 3,000 | 4,000 |
| 4 | 6,000 | 8,000 |
| 5 | 12,000 | 16,000 |
| 6 | 24,000 | 32,000 |
| 7 | 48,000 | 64,000 |
| 8 | 96,000 | 128,000 |
| 9 | 192,000 | 256,000 |
| each level after 9 | +150,000 | +200,000 |

New spell levels arrive **every other experience level** (manual), so a Cleric or Sorcerer gets level-2 spells at 3, level-3 at 5 and so on, reaching **spell level 7 at character level 13**. Paladins and Archers start casting later.

### 4.5 Combat rules (disassembly — confirmed)

- **Turn order** follows Speed, fastest first. A "HANDICAP" line shows when one side has been given a speed bonus that round.
- **To hit:** each attack rolls a d20. A natural **20 always hits** and a natural **1 always misses**. Otherwise the roll plus your to-hit bonus must reach a threshold set by the target's Armour Class. Accuracy gives roughly +1 at 13 up to about +7 at 40+, and a penalty below 13.
- **Damage** is rolled **per hit that lands**: the weapon's die plus the weapon's bonus plus a Might bonus on the same scale. Misses do nothing. A round's damage is capped at 255.
- **Extra attacks:** Knights, Paladins and Archers get **1 + level ÷ 8** attacks once they reach level 8 (2 at level 8, 3 at 16, …). Every other class always attacks once.
- **Monsters** use stored figures: their maximum damage is the die and their attack count is fixed (see the bestiary).
- Defensive effects can **halve** damage (the manual's Power Shield does this) or reduce it by 8.
- Hit points at 0 mean **unconscious**; any more damage means **dead**. Dead, eradicated and stoned characters get no experience.

### 4.6 Magic

- Two schools of 47 spells, seven levels each: **Cleric** (Clerics, Paladins) and **Sorcerer** (Sorcerers, Archers). You cast a spell by typing its **level** and its **number** within the level (section 7).
- Spells cost spell points. Many also cost **gems**, which you find; you cannot buy them. Spell points come back when you rest.
- "MAGIC DOESN'T WORK HERE" appears in some places. The hint book warns that some areas resist magic, resting, Surface, Time Distortion or Dispel Magic.
- Several spells only work outdoors (Summon Lightning, Deadly Swarm, Moon Ray, Sun Ray, Acid Rain, Meteor Shower, Fly).

### 4.7 Food, light, age and conditions

- **Food:** a character starts with 10 and carries at most **40**. Each rest uses 1 per character. Create Food (Cleric 3-1) makes 6.
- **Light:** towns are lit; caverns are mostly dark. Each Light spell gives one "light factor", which lights one dark square. Lasting Light gives 20.
- **Age:** characters start at 18 and age as the game goes on. Statistics decline with age, and after about 80 a character can die in their sleep (manual). This repo's save-format notes find a rest counter in each record that rolls over into age, so a lot of resting ages the party. Remedies: the Rejuvenate spell (risky), the Youth Potion, and the Sands of Time in E-1.
- **Conditions** include asleep, blinded, poisoned, diseased, paralysed, unconscious, dead, stoned and eradicated. More than one can apply at once. Temples cure them for gold. The Clerical Retreat in D-2 cures the party, restores alignment and removes curses.
- **Monster special attacks** printed by the game include poison, disease, paralysis, sleep, blindness, stoning, rapid aging, Endurance or Might drain, ability drain, spell-point drain, level drain ("DRAINS LIFEFORCE"), and theft of food, gold, gems, items or a whole backpack.

### 4.8 Alignment and sex

Alignment shifts with your responses to encounters. A Neutral character can enter places restricted to Good or Evil but cannot use restricted items (manual). Temples, the Restore Alignment spell and the Clerical Retreat set it back to the original. The **Shrine of Okzar** under Dusk judges the *party leader's* alignment: it must match the leader's starting alignment.

Sex has no effect on statistics. It matters in Portsmith and at a few events.

### 4.9 Money, items and treasure

- Gold buys equipment, healing and training. Gems power spells and some events.
- Six items can be equipped and six carried. Many magic items have **charges**. Detect Magic (Sorcerer 1-2) shows how many are left. An item that reaches 0 charges in the backpack is useless, and Recharge Item cannot revive it (hint book).
- **Keys have charges too.** The hint book warns "keys do vanish": use them, don't wander about with them.
- **Treasure containers** rank from cloth sack, leather sack, wooden box and wooden chest, through iron and silver boxes and chests, to gold box, gold chest and **black box**. The richer the container, the better the loot and the nastier the trap: darts, arrows, gas, fireball, acid or death ray. Black boxes hold the best items and appear only after hard fights (hint book). A chest offers 1) Open it, 2) Find/remove trap, 3) Detect magic/trap.

### 4.10 Encounters

- Most random encounters are scaled to the **party's current experience level**; fixed encounters are not (hint book).
- Danger also grows with distance from the centre of Varn. The four corner regions are the worst.
- Monsters "may take up residence at any time" in areas that were once safe (manual), so a cleared area is not necessarily safe.

### 4.11 The dice

Every roll comes from a 32-bit linear-feedback shift register sampled down to the range needed. This repo's disassembly confirms it, and the trainer's roll predictor reproduces it. How the register is seeded has not been established, so do not count on a reload repeating the same luck.

---

## 5. Walkthrough

**Full spoilers from here on.**

### 5.0 Coordinates and the map of Varn

The game gives positions as **X-Y**, both 0–15. **X counts west to east** and **Y counts south to north** (Y 0 is the bottom row). The official 1987 *Adventurer's Guide* prints its maps this way, and so do the plans in section 6. The game's own signs use the same format ("KILBURN, C-3 6-14"; "NOTE: ZAM 12,2"). The Sorcerer spell **Location** (1-7) tells you where you are.

The surface is a grid of twenty 16 × 16 regions. **Letters A–E run west to east and numbers 1–4 run north to south**: a sign in C-1 points "SORPIGAL S.17", and the manual places Sorpigal in **C-2 at 10-10**.

| | A (west) | B | C | D | E (east) |
|---|---|---|---|---|---|
| **1** (north) | Dark Forest: Castle Doom passage, Pool of Health, Dark Rider | Erliquin (13-1); Blackridge Castles N (14-10) and S (11-2); Quivering Forest and the Wizard's Lair; Silver Key; Gates to Another World | Merchant wagons (Merchant's Pass); Ruby Whistle chest; daily fountain | Desert: nomad traders, Gargantuan Scorpion | Dusk (9-11); Dragadune ruins (12-12); Sands of Time; Scale of Judgement |
| **2** | Valley of Fire (dragons); Percella the Druid; Pirates' Cove | Raven's Wood and the Warrior's Stronghold; Ice Princess; Medusa's cave | **Sorpigal (10-10)**; gypsy seer; cave of the thirteen encounters | Pool of Wisdom; Clerical Retreat | Alien crash site and device |
| **3** | Luck Island (Wheel of Luck); the sea serpent | Portsmith (3-3); Castle White Wolf (9-13); Enchanted Forest stronghold; Blithe's Peak; Korin Bluffs cavern | Wyvern Peaks; Lord Kilburn; the Hermit | Guire Grove; Cave of Square Magic | Castle Alamar (14-7); the harper; the lion statue; Diamond Door |
| **4** (south) | Gypsy bridge → Coral Key | Trivia Island; ghost ship *Anarchist* | Volcanic Isles; wreck of the *Jolly Raven* | Algary (7-7); Og; the Winged Beast; Pead Marsh | Swamp of the Dead; Building of Gold / Perilous Peaks; Dragon City |

Town positions other than Sorpigal's come from a 1987 FAQ by Jennifer L. King. They agree with the passage messages in each region's own data.

### 5.1 The overall plan

| Goal | Where | Gives |
|---|---|---|
| Courier scroll | Cavern under Sorpigal → Agar (Erliquin) → Telgoran (Dusk) | 1,000 + 2,500 XP, 1,500 gold, the brothers clue |
| Merchant's Pass | C-1, deserted merchant wagons (5-7) | Entry to the castles |
| Ruby Whistle | C-1 (15-15), found from the astral brothers' clues | Entry to the Enchanted Forest stronghold |
| Lord quests (3 × 7) | Blackridge N and S, White Wolf | Large XP rewards |
| King's Pass | Percella, A-2 (0-15) | Audience with King Alamar |
| Gold Key | Enchanted Forest stronghold level 2, the dog statue | Golden door in Castle Doom |
| Both Queen Idols → Og | Quivering Forest lair L1 and Perilous Peaks L4, both at 0-15 | 25,000 XP; points you to Doom |
| Eye of Goros | The real King Alamar, Castle Doom | Unmasks the impostor |
| Soul Maze | Castle Alamar's throne room | Impostor defeated ("rank 1") |
| Coral Key | Gypsy bridge, A-4 | Opens the volcano, C-4 |
| Key Card | Volcano God (answer GALA) | Opens the Inner Sanctum |
| Five astral projectors | Astral Plane (Astral Spell, Sorcerer 7-1) | Validates the Key Card |
| Inner Sanctum | Astral Plane, sixth visit | +500,000 XP; the ending |

### 5.2 Sorpigal and the courier quest

- **Sorpigal (C-2).** Inn, *B and B Blacksmiths*, *Eulard's Fine Foods*, *Ye Olde Hogge Tavern*, *Temple Moonshadow*, *Otto's Training* (the guildmaster is Worg), a jail ("JAIL, KEEP OUT!" — the hint book says "the wise avoid jailings"), a trap door (Levitate saves you), a passage outdoors and stairs down.
- **The statues.** Sorpigal has eight statues to search (tavern rumour; the hint book says seven are here). Their plaques are hints. One honours **Corak** the mapmaker. One honours **Gala**, "for her brave attempt to work with the savages of the Volcanic Isles" — that is the Volcano God's answer (5.10). One explains the four great beasts and the Wheel of Luck (5.14). One points you to Wizard Ranalou at the Korin Bluffs and the six castles ("but Doom will be quite tough"). One says Og has lost his sight and the idols will help.
- **The leprechaun** (11-3; walk through the wall on his east side) moves the party to any town for **one gem**. This is your only fast travel until a Sorcerer learns Fly.
- **Courier quest.** In the cavern below Sorpigal (stairs down), the elderly man at 1-2 asks for courier service. Take the scroll to **Agar in Erliquin**, who lives *behind* the inn: don't sign in, walk through the back wall. He pays **+1,000 XP** and sends you on to his protégé **Telgoran in Dusk**. Telgoran gives **+2,500 XP and 1,500 gold** and a secret: "THE BROTHERS YOU MUST FIND... PORTSMITH AND ALGARY ARE COMBINED."
- **The Arena** in the same cavern is a safe proving ground; its rewards are "trite" (hint book).

### 5.3 The astral brothers, the Merchant's Pass and the Ruby Whistle

- **Zam** is in a secret room in **Portsmith at 12-2**. Enter through the wall on its west side; the town itself confirms "NOTE: ZAM 12,2". He is the "only living male residing in Portsmith" and his clue is **C-15**. Portsmith drains male characters, so bring women or visit the Pool of Reversal under the town first.
- **Zom** is in **Algary at 1-1** ("NOTE: ZOM 1,1"). His clue is **1-15**.
- Combined: **region C-1, square 15-15**. Fly there and **search**. The chest is marked "PROPERTY OF XX!XX!" and holds the **Ruby Whistle**, 2,000 gold and a note: "THE STRONGHOLD LIES AT B-3,14-2. BLOW TWICE TO ENTER."
- **Merchant's Pass:** search the deserted merchant wagons in **C-1 at 5-7** and fight off the ambush. No castle guard admits you without it ("NO MERCHANTS PASS! BEGONE PEASANTS.").
- **Grind until a Sorcerer learns Fly** (Sorcerer 3-2). It takes you to any outdoor region and lands you on its safest square. The hint book calls flying the safest way to travel, with one exception: walk at Castle Doom.

### 5.4 The castle lords

Each lord gives **seven quests, one at a time**. Accept, complete, and return to the lord to collect experience. You cannot hold two quests at once ("SORRY, YOU'RE ALREADY QUESTED"). The Cleric spell Remove Quest (3-7) releases you.

**Lord Inspectron — Castle Blackridge North (B-1, 14-10)**

| # | Quest | How |
|---|---|---|
| 1 | Find the Ancient Ruins in the Quivering Forest | The Wizard's Lair. Its entrance is in B-1 (12-5 per the 1987 FAQ). The cavern under Erliquin also leads to the Quivering Forest. The hint book says only this castle (Blackridge North) gives passage to the forest; the community walkthrough describes a slide in Blackridge South. |
| 2 | Visit Blithe's Peak and report | B-3, 9-6 |
| 3 | Bring a sample of the desert people's goods | Trade with the nomads in D-1 (10-13) for **Cactus Nectar**. Bring the Desert Map. |
| 4 | Find the Shrine of Okzar in the caves below Dusk | Pray there with a leader whose alignment is unchanged |
| 5 | Find the fabled fountain in Dragadune | Castle Dragadune, 13-15 |
| 6 | Solve the riddle of the ruby | Warrior's Stronghold L1: answer **CRYSTAL** |
| 7 | Defeat the stronghold in the Enchanted Forest | The Minotaur on Enchanted Forest L2 |

**Lord Hacker — Castle Blackridge South (B-1, 11-2).** He is brewing something. The party leader must present the item.

| # | Bring | Where |
|---|---|---|
| 1–3 | Garlic, Wolfsbane, Belladonna | Town shops. Community guides say garlic is in Sorpigal, wolfsbane in Algary, belladonna at Dusk's blacksmith. |
| 4 | The head of a Medusa | The Cavern North of White Wolf (entrance B-2, 8-4). The head is at 15-4 inside. |
| 5 | An eye of a wyvern | Wyvern Peaks, C-3. After the wyverns die, one eye glows. |
| 6 | A dragon's tooth | The red dragons in A-2's Valley of Fire. "The dragon's body disappears, except for a shiny tooth!" |
| 7 | The Ring of Okrim | Defeat the wizard Okrim, Quivering Forest lair L1 (about 12-12). His ghost then bargains for the ring. |

> **Do not ask Lord Hacker for an eighth quest.** "MY BREW IS COMPLETE, GUARDS TAKE THEIR ITEMS AND SEND THEM TO THE PIT!" You lose your backpacks and land in the Pit of Peril. The hint book says "At seven, ask for no more"; the 1987 FAQ describes the loss.

**Lord Ironfist — Castle White Wolf (B-3, 9-13)**

| # | Quest | Notes |
|---|---|---|
| 1 | Find the stronghold in Raven's Wood | B-2. A tree reads "9-9 RAVEN'S LAIR". |
| 2 | Find Lord Kilburn | C-3, 6-14. He gives the **Map of the Desert**; keep a backpack slot free. |
| 3 | Discover the secret of Portsmith | The Succubus Queen's hidden room (about 10-4). The 1987 FAQ says retreating from her still counts. Community advice: do not fight her below level 15. |
| 4 | Find the pirates' secret cove | A-2, about 2-4 — search |
| 5 | Find the wreck of the *Jolly Raven* | C-4, about 8-13 — search |
| 6 | Defeat the pirate ghost ship *Anarchist* | An event in the B-4 waters |
| 7 | Defeat the stronghold in Raven's Wood | Lord Archer, "the Raven", on Warrior's Stronghold L2. Meeting him counts as defeating him; **surrender** and he only takes your gold (5.7). |

The hint book adds that "behind his throne you can remove his force. This brings you great treasure." The castle has a wall button and a chained demon.

**The fifth and sixth castles.** Castle **Dragadune** (E-1) is a ruin with no lord. **Castle Alamar** (E-3) is the impostor's seat (5.11). The "legendary" **Castle Doom** is reached by a secret passage in A-1 (5.9). The wizard **Ranalou**, in the Korin Bluffs cavern (B-3), has six portals, one to each castle.

### 5.5 The nine caverns

| Cavern (official name) | Entrance | What matters |
|---|---|---|
| Under Sorpigal | Sorpigal stairs | Courier quest (old man at 1-2), the Arena, a portal. Beginners' ground. |
| In the Northern Barrier | C-2, 15-11 | "Corridor of Endless Encounters". A crazed wizard says "Encounter the 13, win the prize!" — beat all thirteen for the **Bronze Key**. A wall button turns off the slides that drop you into acid. Jump (Sorcerer 2-4) helps. |
| Under Portsmith | Portsmith stairs (0-8) | **Pool of Reversal** (11-15) changes sex. **Pool of Might** (0-12) gives +Might. A bronze grate needs the Bronze Key. "DEMONS IN CONFERENCE, DO NOT DISTURB!" means what it says. |
| Under Erliquin | Erliquin stairs | Force fields are switched off by typing access code **YICU2ME3** at the wall terminal. The code is written in the cavern under Dusk. A passage leads to the Quivering Forest. |
| Under Dusk | Dusk stairs (14-0) | Trap-filled. **Prism of Precision** (15-15, +Accuracy), **Flame of Agility** (14-5, +Speed), the **Shrine of Okzar** (about 0-15), and behind a tapestry the gold-etched code "YICU2ME3" (2-5). "Character #1 leads the way. Beware, traps abound!" |
| In the Korin Bluffs | B-3 | Wizard **Ranalou**'s six castle portals. **Thundranium** can be found here (hint book). Jump more than once; Levitate saves you from pits. |
| In the Volcanic Isles | C-4, behind the coral slab (Coral Key) | The **Volcano God** and the Key Card (5.10) |
| In the Hawseye Hills ("Cave of Square Magic") | D-3 | The **magic square** (5.14): +2 Intellect, 20 gems, 200 gold, 2,000 XP |
| North of White Wolf | B-2, 8-4 | Spike pits, snake pits, shattered "lifelike" statues, and the **Medusa** whose head Lord Hacker wants (head at 15-4). Second only to the Dusk cavern in difficulty (hint book). |

### 5.6 Regions worth a visit

| Region | What is there |
|---|---|
| A-1 | Dark Forest. **Pool of Health** (12-1, +Endurance). The **Dark Rider** (around 5-2) challenges you to a duel; he is one of the four beasts. An ice block reads "START AT 15-7 AND WALK TO DOOM!". The secret passage to Castle Doom is here (7-15 per the 1987 FAQ). |
| A-2 | Valley of Fire: lava and red dragons (the **Dragon's Tooth**). **Percella the Druid** at 0-15: promise not to help "that demonic menace" and she gives the **King's Pass**; refuse and you meet her pets. Pirates' secret cove (about 2-4). |
| A-3 | **Luck Island** and the **Wheel of Luck** (3-6). The sea serpent, "the One by Water", around 7-9. |
| A-4 | The **gypsy bridge** (4-6): each character names their colour. At least three correct answers let you cross to the **Coral Key** (4-2). A wrong answer eradicates that character (1987 FAQ). Teleporting across does not get the key. Tidal waves. |
| B-1 | Erliquin; both Blackridge castles; the Wizard's Lair ruins; the **Silver Key** (4-7, approach from the west); the **Gates to Another World**. |
| B-2 | Raven's Wood: the Warrior's Stronghold (9-9); the **Ice Princess** (4-4); the Medusa's cave (8-4). |
| B-3 | Portsmith; Castle White Wolf; the sealed Enchanted Forest stronghold (14-2) — blow the Ruby Whistle **twice**; Blithe's Peak (9-6); the Korin Bluffs cavern. |
| B-4 | **Trivia Island** (500 gold to play, or pull the free-chance branch; 50 gems per correct answer — 5.14). The ghost ship *Anarchist*. |
| C-1 | Merchant wagons (5-7); the Ruby Whistle chest (15-15). A talking **fountain** gives a random effect for the day ("TODAY SPELLS!", "TODAY MIGHT!" or poison) (9.2). |
| C-2 | Sorpigal; the **gypsy seer** (9-11), who tells each character their colour; the cave of the thirteen (15-11); statues blocking a path ("smash them"); a white column; a second fountain. |
| C-3 | **Wyvern Peaks** (the eye, about 7-7); **Lord Kilburn** (6-14, the Desert Map); a hermit trader. A sign: "THE FIRST PART IS FEMALE." |
| C-4 | The Volcanic Isles, reached over water (community guides use Walk on Water). The **coral slab** opens with the Coral Key. The *Jolly Raven* wreck. "Crazed natives", who are immune to magic (hint book). A Portal of Power. |
| D-1 | Desert. Without Lord Kilburn's map you get "YOU'RE LOST!!!", whirlwinds and sandstorms. Nomad trading post (10-13, Cactus Nectar). The **Gargantuan Scorpion**, "the One by Sand" (around 10-5). |
| D-2 | **Pool of Wisdom** (10-12, +Personality). The **Clerical Retreat** (Clerics of the North, East and West): cures the party, restores alignment, removes curses. |
| D-3 | **Guire Grove** (0-2, face west): talk to Arenko Guire first, climb every tree without leaving the area, return and choose gold, gems or an item. The Cave of Square Magic. Pead Marsh. |
| D-4 | Algary; **Og** on a checkered field; Paul Pead's gang; the **Winged Beast**, "the One by Air" (around 9-9), which offers to fly you out of the swamp. |
| E-1 | Dusk; the ruins of **Castle Dragadune**; the **Sands of Time** (3-3): turn the hourglass to become younger; guarded by dinosaurs; Etherealize gets you in. The **Scale of Judgement** (9-13). |
| E-2 | The **alien device** (3-13, +Intellect). A crashed craft: answer the alien **B) neutral** (the hint book says "stay neutral around aliens") and it warns that its prisoner is disguised as a noble. |
| E-3 | Castle Alamar (14-7). **Heratio Harper** (around 9-2 per the hint book) sings the day's password. The **lion statue** (12-6 or 12-8) asks for it. A **Diamond Door** opens with the Diamond Key. |
| E-4 | Swamp of the Dead: crypts and coffins (one half-buried corpse rewards help), quicksand. The fabled **Building of Gold** leads into the Dungeon under the Perilous Peaks. **Dragon City**'s town meeting: do not disrupt it unless the party is very strong (community advice: level 25+). |

### 5.7 Strongholds and dungeons

**Deserted Wizard's Lair, Quivering Forest (B-1)** — "you need to go down to go across".
- L1, the Lair of Okrim: gold message 1 (3-14); a **Queen Idol** on a checkered square (0-15); Okrim and his ring (around 12-12). A spinning floor.
- L2, the Labyrinth of Lazzeruth: gold message 4 (12-13). Talking stone faces, mostly jokes. Teleports.

**Warrior's Stronghold, Raven's Wood (B-2)**
- L1: gold message 6 (4-0). The **riddle of the ruby** (6-11): "glass that glitters, rubies that glow, when I twinkle I cast a rainbow". Answer **CRYSTAL** for the **Crystal Key**; a wrong answer teleports you. A silver door (1-5) needs the Silver Key.
- L2: gold message 2 (15-6). Five tests of combat; a boulder says "THERE SHOULD BE 5 TESTS". The fifth is hidden. The hint book says knowing where it is, "plus a jump, is the turn off". The community walkthrough describes a secret door and jumping a conveyor belt to reach a wall button. Then **Lord Archer, the Raven**: "meeting him serves as defeating him. The poor find him rich." Submit with no gold on you.

**Stronghold under the Enchanted Forest (B-3, 14-2; blow the Ruby Whistle twice)**
- L1: gold message 3 (10-15). Minotaur territory. Learn which of the two stairwells down is which.
- L2: gold message 9 (10-4). The **dog statue** (3-4) asks "WHO BE YE?". Answer **I BE ME** (carved in stone in Dragadune) for **+10,000 XP** and the hint "REMEMBER B.J.!". Do **not** desecrate it. **Search** afterwards for the **Gold Key**. The hint book adds: "If no reward, revisit the Brothers. Be swift, as keys do vanish." The **Maze of the Minotaur** (Gray Minotaur, 150+ HP) completes Inspectron's last quest. Etherealize can skip the maze (community guide).

**Dungeon Ruins under Dragadune (E-1)** — take the stairs inside Castle Dragadune.
- L1: gold message 8 (13-12). A "Cult of the New Order". Corak's journal. A passage to the cavern under Dusk. A sign: "THE LAST PART IS THE FIRST."
- L2: "CLERICS OF THE SOUTH JUST BELOW — CORAK".
- L3: gold message 5 (14-11). Strike the gong and find **three tones**: loud, sharp and mellow. A "door number" game with a box, a curtain and a door ("the door is your key"). Then return to the **Clerics of the South**, who "DEEM YOU WORTHY OF ADVANCEMENT": every stat pool works a second time (5.13).

**Dungeon under the Perilous Peaks (E-4, through the Building of Gold)** — the four levels the game files call `pp1`–`pp4`.
- L1, Temple of the Old Order: gold message 7 (8-13). A **crystal grate** needs the Crystal Key. Glass, Ruby, Twinkle and Rainbow rooms. "Club Dead".
- L2: without **Thundranium** you are teleported at random ("WITHOUT EXPERIMENTAL SUBSTANCE THERE IS NO HOPE").
- L3: "a division by five", and teleports that must be taken correctly.
- L4: "DANGER! DUNGEON UNDER CONSTRUCTION" — doors without walls. The second **Queen Idol** (0-15). In Dragon Alley, "jump at four".

### 5.8 Keys and passes

| Key / pass | Where | Opens |
|---|---|---|
| Merchant's Pass | C-1 wagons (5-7) | Castle gates |
| King's Pass | Percella, A-2 (0-15) | King Alamar's guards |
| Ruby Whistle | C-1 chest (15-15) | Enchanted Forest stronghold, B-3 14-2 (blow twice) |
| Silver Key | B-1 (4-7) | Silver door, Warrior's Stronghold L1 |
| Crystal Key | Ruby riddle, Warrior's Stronghold L1 (6-11) | Crystal grate, Perilous Peaks L1 |
| Diamond Key | Ice Princess, B-2 (4-4), first correct answer | Diamond Door, E-3 |
| Bronze Key | Ice Princess, second visit, **or** the thirteen encounters in the Northern Barrier cavern | Bronze grate under Portsmith |
| Gold Key | Dog statue, Enchanted Forest L2 (3-4) | Golden door, Castle Doom |
| Coral Key | Gypsy bridge, A-4 (4-2) | Coral slab, C-4 volcano |
| Key Card | Volcano God | The Inner Sanctum door |
| Thundranium | Korin Bluffs cavern, or found by searching | Steady travel on Perilous Peaks L2 |

The Ice Princess's riddle — "Conqueror of worlds, maker of dreams, the greatest force of all, yet elusive it seems" — is answered **LOVE**. The official guide gives the order: "First diamond, and the second brings bronze."

### 5.9 Og, the Eye of Goros and Castle Doom

1. Collect the **B Queen Idol** and **W Queen Idol**. They lie on checkered squares at **0-15** on Quivering Forest lair L1 and on Perilous Peaks L4. The Ruby Idol is a different item and does not count.
2. Visit **Og** in D-4 (the community walkthrough puts him at 7-1). Without the idols he says "BEGONE!". With them he says "QUEEN TO QUEENS LEVEL 3". Answer **QUEEN TO KINGS LEVEL 1** (official guide). You get **+25,000 XP**, and Og sees "an important prisoner in a castle on Mt. Doom".
3. **Castle Doom.** Enter by the secret passage in A-1. Both the ice block in A-1 and a statue inside say "START AT 15-7 AND WALK TO DOOM!", and the hint book says walking works best there. Inside:
   - "THE ENDLESS SPIRAL!!!" — a circular maze. "JUMP THREE TIMES TO REACH CENTER."
   - "MONSTER BREEDING GROUNDS": demons and devils keep "cloning" until you disable the pulsing machine (the hint book's "generator").
   - "A GOLDEN DOOR REPELS YOU!" without the **Gold Key** ("THE CANINE HAS THE KEY!").
   - Silver message D (1-1), the **silver interleave** (15-0) and the **gold interleave** (15-15).
   - The real **King Alamar**, in an iron suit inside a force field. He gives you the **Eye of Goros**: "Confront him with this Eye of Goros and you shall see his true self."

### 5.10 The volcano and the Key Card

1. Win the **Coral Key** at the gypsy bridge (A-4). First learn each character's colour from the gypsy seer in C-2 at 9-11. There are eight: Red Thorac, Blue Ogram, Green Bagar, Yellow Limra, Purple Sagran, Orange Oolak, Black Dresidion, White Dilithium. Write them down.
2. Cross the water to the Volcanic Isles (C-4) and open the coral slab.
3. In the cavern, the teleports are random until two **stabilisation dials** are set. **Kiss** the shackled maiden and she says "TRY SETTING 1B,2J". The Enchanted Forest dog's "REMEMBER B.J.!" means the same thing. Set dial 1 to **B** and dial 2 to **J**. Releasing her instead leads to a fight with the Volcano God (a Let's Play notes that winning it also yields the card).
4. The **Volcano God** offers A) a challenge, B) a riddle, C) a clue. The riddle is "**WHO WAS BRAVE YET FAILED?**" and the answer is **GALA**. That is the official guide's answer. The game hints at it with the Sorpigal plaque to Gala, who failed with the savages of the Volcanic Isles, and with three checkered signs: "the first part is female" (C-3), "the second part is the most valuable" (the volcano cavern) and "the last part is the first" (under Dragadune). The prize is the **Key Card**.
5. The Volcano God is a 60,000-XP special encounter (220+ HP, AC 30). Fight him only if you can win.

### 5.11 Castle Alamar and the Soul Maze

1. You need the **King's Pass** ("NO KING'S PASS, NO ADMITTANCE!") and the **Eye of Goros**.
2. In E-3, listen for **Heratio Harper** ("distant harp music…"). He sings the day's password: "… IS THE PASSWORD FOR TODAY, LEAVE THE AREA AND CHANGE IT I MAY!". Give it to the **lion statue**. The words in the region's data — *musical, tones, together, clerics, south, deem, worthy* — also form a hint about the Clerics of the South. Which word the lion wants on a given day is not fixed.
3. Without the Eye, the false king sends you to "find the Crypt of Carmenca". The hint book says "In taking his quest you'll waste much time", and lists at least two false quests in the game. Use Remove Quest if you took it.
4. Carry the Eye into the throne room: "YOU'VE DISCOVERED MY TRUE IDENTITY! INTO THE SOUL MAZE YOU GO..."
5. **The Soul Maze.** A being in a silver jumpsuit says you must find "YOUR CAPTOR'S NAME HIDDEN WITHIN THESE WALLS". Map the walls and they spell it: **SHELTEM**. Answer correctly and the impostor is voided: you are "RANK 1 AND ELIGIBLE FOR TRANSFER. FIND INNER SANCTUM."
6. Alamar's prisoner and silver message E (7-13 per the hint book) are also in this castle.

### 5.12 The six prisoners and the Scale of Judgement

Each castle holds one prisoner. Doom's is a shivering child; Alamar's is a weeping maiden in a cage. Each time you choose 1) set free, 2) torment, or 3) leave. The **Scale of Judgement** in E-1 ("WHO WILL CLIMB ON (1-6)?") then rewards each character for how their choices matched their views: "YOUR ACTIONS REFLECT YOUR VIEWS … OF 6". The rewards are statistics and experience. A community guide says each choice is judged against the character's alignment. The obvious reading — Good frees, Evil torments, Neutral leaves — is a common assumption, not something confirmed here. A tavern rumour and the hint book both say **donations help on judgement day**, so give at temples. Wizard Ranalou's portals (Korin Bluffs) reach all six castles quickly.

### 5.13 The two ciphers, solved

**Gold (nine messages, one per stronghold or dungeon level).** Castle Doom's gold interleave is `8,5,3,9,1,4,6,2,7`. Write the messages as rows in that order, then read the words **column by column, top to bottom** (hint book: "put your clues in interleave order … then read top to bottom").

| Order | Message | Found in |
|--:|--:|---|
| 1st | 8 | Dragadune ruins L1, 13-12 |
| 2nd | 5 | Dragadune ruins L3, 14-11 |
| 3rd | 3 | Enchanted Forest L1, 10-15 |
| 4th | 9 | Enchanted Forest L2, 10-4 |
| 5th | 1 | Wizard's Lair L1, 3-14 |
| 6th | 4 | Wizard's Lair L2, 12-13 |
| 7th | 6 | Warrior's Stronghold L1, 4-0 |
| 8th | 2 | Warrior's Stronghold L2, 15-6 |
| 9th | 7 | Perilous Peaks L1, 8-13 |

Decoded, it begins "THE SCOOP: FOR SUCCESSFUL COMPLETION OF BOOK ONE, THESE ARE THE TASKS THAT MUST BE DONE." It goes on to say that riddles, quests, discoveries and training all raise your rating. You must identify the king's true self. You must return from the Astral Plane from five different locations; the sixth visit with a Key Card ends your frustrations. And you must have reached **9th level** before the Inner Sanctum can be claimed. It is signed JVC (Jon Van Caneghem).

**Silver (six messages, one per castle).** The silver interleave is `FEDBAC`. Message A is in Blackridge North (9-5), B in White Wolf (0-1), C in Blackridge South (15-8), D in Doom (1-1), E in Alamar (7-13) and F in Dragadune (10-3). Interleave the six 20-character strings letter by letter in the order F, E, D, B, A, C. Read with `-` and `/` as spaces, they say:

> TO RAISE STATISTICS VISIT: A-1, 12-1; E-1, 9-13; E-2, 3-13; D-2, 10-12; UNDER DUSK, 15-15; 14-5; DRAGADUNE, 1-1; UNDER PORTSMITH, 0-12

### 5.14 Raising statistics, and the optional prizes

**Permanent stat boosts** (the silver cipher's list):

| Place | Square | Boost |
|---|---|---|
| Pool of Health, A-1 | 12-1 | Endurance |
| Scale of Judgement, E-1 | 9-13 | Statistics and XP by prisoner choices (5.12) |
| Alien device, E-2 | 3-13 | Intellect |
| Pool of Wisdom, D-2 | 10-12 | Personality |
| Prism of Precision, under Dusk | 15-15 | Accuracy |
| Flame of Agility, under Dusk | 14-5 | Speed |
| Green Clover, Castle Dragadune | 1-1 | Luck |
| Pool of Might, under Portsmith | 0-12 | Might |

The pools' own messages promise **+4** to "those who are worthy". The 1987 King FAQ records +2 for some of them (Health, Agility, Luck), and the walkthrough this repo's trainer uses says +2 Luck. The exact amount is unconfirmed. Each pool works **once per character**, then **once more** after the Clerics of the South (under Dragadune L3) deem you worthy. The D-2 text puts it as "First is free, none more without a fix on the ones of the South".

**Other prizes**

- **Magic square** (Cave of Square Magic, D-3). There are sixteen polyhedra; you can only set sides 1–9, because the ones worth 10–16 are already set. Make every row, column and diagonal total **34** with the "classic" square (Dürer's), then pull the platinum lever at 0-15. The official guide prints:

  | 16 | 3 | 2 | 13 |
  |--:|--:|--:|--:|
  | 5 | 10 | 11 | 8 |
  | 9 | 6 | 7 | 12 |
  | 4 | 15 | 14 | 1 |

  Use the preset 10–16 cells to orient the grid. Reward: "+2 INT, +20 GEMS, +200 GOLD, +2000 EXP".
- **Fabled Fountain of Dragadune** (13-15): converts all the gold you carry into experience. Gather the party's gold first (hint book) (9.2).
- **Wheel of Luck** (A-3, 3-6). It pays gold, gems or experience, and pays more for each of the four great beasts you have killed: the Dark Rider (A-1), the Great Sea Beast (A-3), the Gargantuan Scorpion (D-1) and the Winged Beast (D-4). The plaque warns "all the beasts will become anew". How it works, from the A-3 overlay's code:
  - The beast kills are recorded **per character**: everyone in the party when a beast dies is marked for that beast.
  - A spin pays each character separately. A character with no beast marks gets "LOSER!". Otherwise he has a 1-in-2 chance of nothing and a 1-in-6 chance each of **experience** (2,000 × 2ⁿ), **gold** (500 × 2ⁿ) or **gems** (15 × 2ⁿ), where *n* is the number of beasts he helped kill. With all four that is 32,000 XP, 8,000 gold or 240 gems.
  - Every spin then **wipes that character's beast marks** — "the beasts become anew". The Great Sea Beast checks the same marks, so once they are wiped it surfaces again, and presumably the other three do too. You can spin as often as you like, but only the first spin after a round of beast-hunting pays.
- **Trivia Island** (B-4). 500 gold to enter, or pull the "free trivia chance" branch (15-15 per the 1987 FAQ). Each correct answer earns **50 gems** for the character in slot 1, and the questions can be answered again for more (section 9.2):

  | Question | Answer |
  |---|---|
  | Who rules Castle W.W.? | LORD IRONFIST |
  | Who is the voluptuous one? | LARA (Portsmith's innkeeper's daughter) |
  | Who's lost sight? | OG |
  | Where's the very latest? | CURRENT TRENDS (Erliquin's ironworks) |
  | Who be ye? | I BE ME |

- **Guire Grove** (D-3): climb all the trees and return. The rewards vary. GOG players report a Ruby Idol, which sold for 1,500.
- **Sands of Time** (E-1, 3-3): turn the hourglass to grow younger.
- **Algary's Swaze Pit** (behind the inn): endless encounters for experience. Morango the Mystic, also in Algary, shows your resistances.

### 5.15 The Astral Plane and the Inner Sanctum

1. **Getting there.** Use the Sorcerer's **Astral Spell** (7-1; 7 SP + 5 gems per the manual), which needs spell level 7. The community walkthrough says the Diamond Door in E-3 is another way in. On the Astral Plane every wall is invisible, so map carefully.
2. **Five projectors.** Each "ASTRAL PROJECTOR #n" zaps you back to the ordinary world (the community walkthrough says to Sorpigal). Return and use a different one each time until all five are done.
3. **The door.** On the sixth visit, put the **Key Card** in the slot. If you see "KEY CARD IS REJECTED!", check the gold cipher's requirements: the impostor defeated, all five projectors used, level 9 or higher.
4. **The Inner Sanctum.** The Data Keeper reads your "performance total". If the impostor is still free: "YOU ARE NOT YET WORTHY FOR TRANSFER. RETURN AFTER DEFEATING THE IMPOSTER." Otherwise: **+500,000 XP** and an invitation to the **Gates to Another World** (B-1). The ending text asks players to mail their performance total to New World Computing.

---

## 6. Maps

**Provenance.** These 55 plans are drawn from the game's own maze file, `MAZEDATA.DTA`, as decoded by this repository. Each map stores two co-registered 16 × 16 planes: what is drawn, and what you can actually walk through. Where they disagree you can walk through a wall you can see, and the plans mark those squares. Walls, doors and walk-through walls are exact.

The **numbered green discs** are *not* from the game files. They are landmark coordinates taken from community walkthroughs and the game's text. Most are right. The exceptions are flagged in the captions, and the text above takes precedence. Event squares (stairs, traps, messages) are not in the maze file and are not drawn.

**Legend** (north up; X 0–15 left to right; Y 0–15 bottom to top, as in the game):

| Mark | Meaning |
|---|---|
| Solid dark line | Wall — blocks movement |
| Gold dashes | Door |
| Blue dots | Passable but flagged by the game: a secret door, a one-way passage, or an edge that triggers something |
| Faint dots | Drawn wall you can walk straight through. Indoors this is a secret passage; outdoors it is scrub, trees or a forest edge. |
| Green numbered disc | Landmark (see caption) |
| Red dot | The squares on either side disagree about this edge (one-way). It is drawn as the more solid of the two, so try it from the other side. |

### 6.1 Towns

![Sorpigal](maps/MightAndMagic1/01-plan-of-sorpigal-town-start-sorpigal.svg)
*Sorpigal (C-2, 10-10). 1 = leprechaun (11-3; walk in through his east wall). 2 = a hidden statue (14-14). The walkthrough says it is a frog statue hinting about Og; that description is unconfirmed. The town has 31 walk-through walls.*

![Portsmith](maps/MightAndMagic1/02-plan-of-portsmith-town-portsmit.svg)
*Portsmith (B-3). 1 = Zam's secret room (12-2, enter from the west). 2 = the Succubus Queen's hidden room (10-4) — dangerous. 3 = stairs to the cavern under Portsmith (0-8).*

![Algary](maps/MightAndMagic1/03-plan-of-algary-town-algary.svg)
*Algary (D-4). 1 = Zom (1-1). The Swaze Pit is behind the inn.*

![Dusk](maps/MightAndMagic1/04-plan-of-dusk-town-dusk.svg)
*Dusk (E-1). 1 = Telgoran (8-0). 2 = stairs to the cavern under Dusk (14-0).*

![Erliquin](maps/MightAndMagic1/05-plan-of-erliquin-town-erliquin.svg)
*Erliquin (B-1). 1 = Wizard Agar (2-5), behind the inn.*

### 6.2 The surface of Varn

![A-1](maps/MightAndMagic1/06-plan-of-overworld-a-1-areaa1.svg)
*A-1, Dark Forest. 1 = 15-7, the "START AT 15-7" square. 2 = Pool of Health (12-1).*

![A-2](maps/MightAndMagic1/07-plan-of-overworld-a-2-areaa2.svg)
*A-2, Valley of Fire. 1 = Percella the Druid (0-15). 2 = Pirates' secret cove (2-4).*

![A-3](maps/MightAndMagic1/08-plan-of-overworld-a-3-areaa3.svg)
*A-3, Luck Island. 1 = Wheel of Luck (3-6). The walkthrough's note places the Dark Rider in A-2; he is in A-1 (around 5-2).*

![A-4](maps/MightAndMagic1/09-plan-of-overworld-a-4-areaa4.svg)
*A-4. 1 = the gypsy bridge (4-6); the Coral Key is at 4-2.*

![B-1](maps/MightAndMagic1/10-plan-of-overworld-b-1-areab1.svg)
*B-1, Quivering Forest. 1 = Silver Key (4-7, approach from the west).*

![B-2](maps/MightAndMagic1/11-plan-of-overworld-b-2-areab2.svg)
*B-2, Raven's Wood. 1 = Warrior's Stronghold, "9-9 RAVEN'S LAIR". 2 = Ice Princess (4-4). 3 = the Medusa's cave (8-4).*

![B-3](maps/MightAndMagic1/12-plan-of-overworld-b-3-areab3.svg)
*B-3, Enchanted Forest. 1 = the sealed stronghold (14-2, blow twice). 2 = Blithe's Peak (9-6).*

![B-4](maps/MightAndMagic1/13-plan-of-overworld-b-4-areab4.svg)
*B-4: Trivia Island and the sea.*

![C-1](maps/MightAndMagic1/14-plan-of-overworld-c-1-areac1.svg)
*C-1. 1 = Ruby Whistle chest (15-15). 2 = merchant wagons and the Merchant's Pass (5-7).*

![C-2](maps/MightAndMagic1/15-plan-of-overworld-c-2-areac2.svg)
*C-2 (Sorpigal's region). 1 = the gypsy seer (9-11). 2 = a statue-guarded path (0-2). The walkthrough calls it "the only entrance to Raven's Lair"; that is unconfirmed, and Raven's Lair is entered in B-2.*

![C-3](maps/MightAndMagic1/16-plan-of-overworld-c-3-areac3.svg)
*C-3, Wyvern Peaks. 1 = Lord Kilburn (6-14). 2 = Wyvern's eye (7-7).*

![C-4](maps/MightAndMagic1/17-plan-of-overworld-c-4-areac4.svg)
*C-4, Volcanic Isles. 1 = wreck of the Jolly Raven (8-13).*

![D-1](maps/MightAndMagic1/18-plan-of-overworld-d-1-aread1.svg)
*D-1, the desert (nomad trading post at 10-13).*

![D-2](maps/MightAndMagic1/19-plan-of-overworld-d-2-aread2.svg)
*D-2. 1 = Pool of Wisdom (10-12).*

![D-3](maps/MightAndMagic1/20-plan-of-overworld-d-3-aread3.svg)
*D-3. 1 = Arenko Guire (0-2). 2 = entrance to the Cave of Square Magic (7-13, per the walkthrough).*

![D-4](maps/MightAndMagic1/21-plan-of-overworld-d-4-aread4.svg)
*D-4, Algary's swamp. 1 = Og (7-1, per the walkthrough).*

![E-1](maps/MightAndMagic1/22-plan-of-overworld-e-1-areae1.svg)
*E-1. 1 = Sands of Time (3-3). 2 = Scale of Judgement, drawn at 9-12. The game's own silver cipher says 9-13.*

![E-2](maps/MightAndMagic1/23-plan-of-overworld-e-2-areae2.svg)
*E-2. 1 = the alien device (3-13).*

![E-3](maps/MightAndMagic1/24-plan-of-overworld-e-3-areae3.svg)
*E-3. 1 = Castle Alamar (14-7). The harper and the lion are near 9-2 and 12-6 or 12-8 (hint book).*

![E-4](maps/MightAndMagic1/25-plan-of-overworld-e-4-areae4.svg)
*E-4, Swamp of the Dead. 1 = the Building of Gold (10-5, per the walkthrough). Its note puts Gold Message 7, the crystal grate and Dragon City inside this entrance's dungeon. The first two are on Perilous Peaks L1; the Dragon City meeting is an event in this region.*

### 6.3 The caverns

![Cavern under Sorpigal](maps/MightAndMagic1/26-plan-of-cave-1-cave1.svg)
*Cavern under Sorpigal (`cave1`). 1 = the old man with the courier scroll (1-2).*

![Cavern in the Northern Barrier](maps/MightAndMagic1/27-plan-of-cave-2-cave2.svg)
*Cavern in the Northern Barrier (`cave2`), the Corridor of Endless Encounters. 1 = the slide-control button (11-7).*

![Cavern under Portsmith](maps/MightAndMagic1/28-plan-of-cave-3-cave3.svg)
*Cavern under Portsmith (`cave3`). 1 = bronze grate (8-2). 2 = Demons in Conference (8-7) — leave them alone. 3 = Pool of Reversal (11-15). 4 = Pool of Might (0-12).*

![Cavern under Erliquin](maps/MightAndMagic1/29-plan-of-cave-4-cave4.svg)
*Cavern under Erliquin (`cave4`). 1 = the access-code wall (4-9; code YICU2ME3). 2 = a teleport between the sealed halves (0-5; its partner is at 15-5).*

![Cavern under Dusk](maps/MightAndMagic1/30-plan-of-cave-5-cave5.svg)
*Cavern under Dusk (`cave5`). 1 = Shrine of Okzar (0-15). 2 = secret door to the Flame of Agility (12-5; the Flame is at 14-5). 3 = Prism of Precision (15-15). 4 = the tapestry with the code (2-5).*

![Cavern in the Korin Bluffs](maps/MightAndMagic1/31-plan-of-cave-6-cave6.svg)
*Cavern in the Korin Bluffs (`cave6`). 1 = Wizard Ranalou and the six castle portals (5-15).*

![Cavern in the Volcanic Isles](maps/MightAndMagic1/32-plan-of-cave-7-cave7.svg)
*Cavern in the Volcanic Isles (`cave7`). 1 = the Volcano God (7-11). The walkthrough puts the dials at 6-3 and 8-3.*

![Cave of Square Magic](maps/MightAndMagic1/33-plan-of-cave-8-cave8.svg)
*Cave of Square Magic, Hawseye Hills (`cave8`). The regular grid of walk-through walls is the polyhedron chamber. 1 = the platinum lever (0-15).*

![Cavern north of White Wolf](maps/MightAndMagic1/34-plan-of-cave-9-cave9.svg)
*Cavern North of White Wolf (`cave9`): spike and snake pits and the Medusa (head at 15-4). **Ignore the three numbered discs on this plan.** The walkthrough mistook this cave for the Perilous Peaks dungeon: gold message 7 at 8-13 and the crystal grate belong on map 50, and Dragon City is an E-4 event.*

### 6.4 The castles

![Castle Doom](maps/MightAndMagic1/35-plan-of-castle-doom-doom.svg)
*Castle Doom. 1 = gold interleave (15-15). 2 = silver interleave (15-0). 3 = hidden door to the spiral (4-3). 4 = the prisoner (1-14). 5 = silver message D (1-1).*

![Castle Blackridge North](maps/MightAndMagic1/36-plan-of-castle-blackridge-n-blackrn.svg)
*Castle Blackridge North (Lord Inspectron). 1 = prisoner (12-2). 2 = silver message A (9-5).*

![Castle Blackridge South](maps/MightAndMagic1/37-plan-of-castle-blackridge-s-blackrs.svg)
*Castle Blackridge South (Lord Hacker). 1 = prisoner (13-2). 2 = silver message at 15-8. The plan calls it B; the game's text says it is **message C**. 3 = the dark area leading to the slide (3-11).*

![Castle White Wolf](maps/MightAndMagic1/38-plan-of-castle-white-wolf-whitew.svg)
*Castle White Wolf (Lord Ironfist). 1 = prisoner (12-4). 2 = silver message at 0-1. The plan calls it C; the game's text says it is **message B**.*

![Castle Dragadune](maps/MightAndMagic1/39-plan-of-castle-dragadune-ruins-dragad.svg)
*Castle Dragadune (ruins). 1 = Fabled Fountain, gold to experience (13-15). 2 = Green Clover, Luck (1-1). 3 = prisoner (14-1). 4 = silver message F (10-3). Stairs lead down to the Dungeon Ruins.*

![Castle Alamar](maps/MightAndMagic1/40-plan-of-castle-alamar-alamar.svg)
*Castle Alamar. 1 = prisoner (2-2). 2 = silver message E, drawn at 7-12; the hint book gives 7-13.*

### 6.5 Strongholds and dungeons

![Wizard's Lair L1](maps/MightAndMagic1/41-plan-of-quivering-forest-lair-1-qvl1.svg)
*Deserted Wizard's Lair, Quivering Forest, level 1 (`qvl1`). 1 = Queen Idol (0-15). 2 = Okrim and his ring (12-12). 3 = gold message 1 (3-14). 4 = the Ancient Ruins (12-15).*

![Wizard's Lair L2](maps/MightAndMagic1/42-plan-of-quivering-forest-lair-2-qvl2.svg)
*Wizard's Lair level 2, the Labyrinth of Lazzeruth (`qvl2`). 1 = gold message 4 (12-13).*

![Warrior's Stronghold L1](maps/MightAndMagic1/43-plan-of-ravens-wood-lair-1-rwl1.svg)
*Warrior's Stronghold, Raven's Wood, level 1 (`rwl1`). 1 = ruby riddle / Crystal Key (6-11). 2 = silver door (1-5). 3 = gold message 6 (4-0).*

![Warrior's Stronghold L2](maps/MightAndMagic1/44-plan-of-ravens-wood-lair-2-rwl2.svg)
*Warrior's Stronghold level 2 (`rwl2`). 1 = the tests of combat (6-14). 2 = Lord Archer, the Raven (14-1). 3 = gold message 2 (15-6).*

![Enchanted Forest L1](maps/MightAndMagic1/45-plan-of-enchanted-forest-1-enf1.svg)
*Stronghold under the Enchanted Forest, level 1 (`enf1`). 1 = gold message 3 (10-15).*

![Enchanted Forest L2](maps/MightAndMagic1/46-plan-of-enchanted-forest-2-enf2.svg)
*Enchanted Forest level 2 (`enf2`). 1 = the Minotaur (9-14). 2 = the dog statue / Gold Key (3-4). 3 = gold message 9 (10-4).*

![Under Dragadune L1](maps/MightAndMagic1/47-plan-of-dragadune-underground-1-udrag1.svg)
*Dungeon Ruins under Dragadune, level 1 (`udrag1`). 1 = gold message 8 (13-12).*

![Under Dragadune L2](maps/MightAndMagic1/48-plan-of-dragadune-underground-2-udrag2.svg)
*Dungeon Ruins under Dragadune, level 2 (`udrag2`).*

![Under Dragadune L3](maps/MightAndMagic1/49-plan-of-dragadune-underground-3-udrag3.svg)
*Dungeon Ruins under Dragadune, level 3 (`udrag3`). 1 = the Clerics of the South (0-12). 2 = gold message 5 (14-11).*

![Perilous Peaks L1](maps/MightAndMagic1/50-plan-of-old-order-temple-l1-pp1.svg)
*Dungeon under the Perilous Peaks, level 1 (`pp1`, the Temple of the Old Order). Gold message 7 is at 8-13 (hint book); the crystal grate is on this level.*

![Perilous Peaks L2](maps/MightAndMagic1/51-plan-of-old-order-temple-l2-pp2.svg)
*Perilous Peaks level 2 (`pp2`). Random teleports unless you carry Thundranium.*

![Perilous Peaks L3](maps/MightAndMagic1/52-plan-of-old-order-temple-l3-pp3.svg)
*Perilous Peaks level 3 (`pp3`).*

![Perilous Peaks L4](maps/MightAndMagic1/53-plan-of-old-order-temple-l4-pp4.svg)
*Perilous Peaks level 4 (`pp4`), "under construction". The second Queen Idol is at 0-15 (hint book).*

![The Soul Maze](maps/MightAndMagic1/54-plan-of-the-soul-maze-demon.svg)
*The Soul Maze (`demon`). Its walls spell the answer — a full spoiler.*

![The Astral Plane](maps/MightAndMagic1/55-plan-of-the-astral-plane-astral.svg)
*The Astral Plane (`astral`). In the game every wall here is invisible; this plan shows them.*

---

## 7. Reference

### 7.1 Cleric spells (Clerics and Paladins)

Costs are the 1987 manual's, and they match the DOS program (see the cost note after 7.2). Type: **C** = combat only, **N** = non-combat, **A** = any time, **O** = outdoors only.

| Lvl·No | Spell | Cost | Type | Effect |
|---|---|---|---|---|
| 1·1 | Awaken | 1 SP | C | Wakes all sleeping party members |
| 1·2 | Bless | 1 SP | C | Party fights more accurately this combat |
| 1·3 | Blind | 1 SP | C | Blinds one monster |
| 1·4 | First Aid | 1 SP | A | Heals 8 HP |
| 1·5 | Light | 1 SP | N | One light factor; stacks |
| 1·6 | Power Cure | 1 SP per caster level + 1 gem | A | Heals 1–10 HP per caster level |
| 1·7 | Protection from Fear | 1 SP | A | Party fear resistance for a day |
| 1·8 | Turn Undead | 1 SP | C | Destroys some or all undead |
| 2·1 | Cure Wounds | 2 SP | A | Heals 15 HP |
| 2·2 | Heroism | 2 SP + 1 gem | C | +6 HP and +2 levels for the combat |
| 2·3 | Pain | 2 SP | C | 2–12 damage, one monster (not undead) |
| 2·4 | Protection from Cold | 2 SP | A | Party, one day |
| 2·5 | Protection from Fire | 2 SP | A | Party, one day |
| 2·6 | Protection from Poison | 2 SP | A | Party, one day |
| 2·7 | Silence | 2 SP | C | Stops one monster casting |
| 2·8 | Suggestion | 2 SP | C | One monster stops attacking unless attacked |
| 3·1 | Create Food | 3 SP + 1 gem | N | 6 food to the caster |
| 3·2 | Cure Blindness | 3 SP | A | |
| 3·3 | Cure Paralysis | 3 SP | A | |
| 3·4 | Lasting Light | 3 SP | N | 20 light factors |
| 3·5 | Produce Flame | 3 SP | C | 3–18 fire damage |
| 3·6 | Produce Frost | 3 SP | C | 3–18 cold damage |
| 3·7 | Remove Quest | 3 SP | N | Releases the party from its current quest |
| 3·8 | Walk on Water | 3 SP + 1 gem | N | Walk over water for a day |
| 4·1 | Cure Disease | 4 SP | N | |
| 4·2 | Neutralize Poison | 4 SP | N | |
| 4·3 | Protection from Acid | 4 SP | A | Party, one day |
| 4·4 | Protection from Electricity | 4 SP | A | Party, one day |
| 4·5 | Restore Alignment | 4 SP + 2 gems | N | Back to original alignment |
| 4·6 | Summon Lightning | 4 SP | C, O | 4–32 to up to 3 monsters not in melee |
| 4·7 | Super Heroism | 4 SP + 2 gems | C | +10 HP and +3 levels for the combat |
| 4·8 | Surface | 4 SP + 2 gems | N | Underground → surface |
| 5·1 | Deadly Swarm | 5 SP | C, O | 2–20 to every monster |
| 5·2 | Dispel Magic | 5 SP | A | Cancels all active spells on both sides |
| 5·3 | Paralyze | 5 SP | C | Immobilises monsters in melee |
| 5·4 | Remove Condition | 5 SP + 3 gems | A | Cures everything except dead, stoned, eradicated |
| 5·5 | Restore Energy | 5 SP + 3 gems | A | Restores 1–5 drained levels |
| 6·1 | Moon Ray | 6 SP + 4 gems | C, O | +3–30 HP to each character, −3–30 to each monster |
| 6·2 | Raise Dead | 6 SP + 4 gems | A | Can fail; remote chance of eradication |
| 6·3 | Rejuvenate | 6 SP + 4 gems | N | 1–10 years younger; may backfire |
| 6·4 | Stone to Flesh | 6 SP + 4 gems | A | |
| 6·5 | Town Portal | 6 SP + 4 gems | N | To any town |
| 7·1 | Divine Intervention | 7 SP + 10 gems | C | Full HP and cures for all (not eradication) |
| 7·2 | Holy Word | 7 SP + 5 gems | C | Destroys all undead |
| 7·3 | Protection from Elements | 7 SP + 5 gems | A | Fear, cold, fire, poison, acid, electricity |
| 7·4 | Resurrection | 7 SP + 5 gems | N | Cures eradication; +10 years, −1 Endurance; can fail |
| 7·5 | Sun Ray | 7 SP + 5 gems | C, O | 50–100 to one monster |

### 7.2 Sorcerer spells (Sorcerers and Archers)

| Lvl·No | Spell | Cost | Type | Effect |
|---|---|---|---|---|
| 1·1 | Awaken | 1 SP | C | Wakes sleeping party members |
| 1·2 | Detect Magic | 1 SP | N | Shows magic items and charges left; magic on chests |
| 1·3 | Energy Blast | 1 SP per caster level + 1 gem | C | 1–4 per caster level |
| 1·4 | Flame Arrow | 1 SP | C | 1–6 fire |
| 1·5 | Leather Skin | 1 SP | A | Party harder to hit |
| 1·6 | Light | 1 SP | N | One light factor |
| 1·7 | Location | 1 SP | N | Your exact position — the key to mapping |
| 1·8 | Sleep | 1 SP | C | Up to 5 monsters until hurt |
| 2·1 | Electric Arrow | 2 SP | C | 2–12 |
| 2·2 | Hypnotize | 2 SP | C | One monster stops attacking |
| 2·3 | Identify Monster | 2 SP + 1 gem | C | |
| 2·4 | Jump | 2 SP | N | Party jumps 2 squares forward |
| 2·5 | Levitate | 2 SP | N | Saves you from pits and traps for a day |
| 2·6 | Power | 2 SP | C | +1–4 Might for the combat |
| 2·7 | Quickness | 2 SP | C | +1–4 Speed for the combat |
| 2·8 | Scare | 2 SP | C | One monster hits less |
| 3·1 | Fire Ball | 1 SP per caster level + 1 gem | C | 1–6 per level to 1–5 monsters not in melee |
| 3·2 | Fly | 3 SP | N, O | To any outdoor region, landing on its safest square |
| 3·3 | Invisibility | 3 SP + 1 gem | C | Party much harder to hit |
| 3·4 | Lightning Bolt | 1 SP per caster level + 1 gem | C | 1–6 per level to 1–3 monsters |
| 3·5 | Make Room | 3 SP | C | First five characters can melee |
| 3·6 | Slow | 3 SP | C | All monsters at half speed |
| 3·7 | Weaken | 3 SP + 1 gem | C | All monsters −2 HP, −1 AC |
| 3·8 | Web | 3 SP | C | 1–5 monsters not in melee |
| 4·1 | Acid Arrow | 4 SP | C | 3–30 |
| 4·2 | Cold Beam | 4 SP | C | 4–40 |
| 4·3 | Feeble Mind | 4 SP + 2 gems | C | One monster loses its abilities |
| 4·4 | Freeze | 4 SP | C | One monster stops attacking for the combat |
| 4·5 | Guard Dog | 4 SP | N | No surprise attacks for a day |
| 4·6 | Psychic Protection | 4 SP + 2 gems | A | Immune to mind spells for a day |
| 4·7 | Shield | 4 SP + 2 gems | C | Blocks most missiles |
| 4·8 | Time Distortion | 4 SP + 2 gems | C | Safe retreat from most battles |
| 5·1 | Acid Rain | 5 SP | C, O | 5–50 to all monsters not in melee |
| 5·2 | Dispel Magic | 5 SP | A | |
| 5·3 | Finger of Death | 5 SP + 3 gems | C | Kills one monster (not undead) |
| 5·4 | Shelter | 5 SP + 3 gems | N | A day's rest with no encounters |
| 5·5 | Teleport | 5 SP + 3 gems | N | Moves the party up to 9 squares |
| 6·1 | Dancing Sword | 6 SP + 4 gems | C | 1–30 to every monster, unavoidable |
| 6·2 | Disintegration | 6 SP + 4 gems | C | Destroys one monster |
| 6·3 | Etherealize | 6 SP + 4 gems | N | One square forward through a barrier or force field |
| 6·4 | Protection from Magic | 6 SP + 4 gems | A | Party, one day |
| 6·5 | Recharge Item | 6 SP + 4 gems | N | +1–4 charges to an item with at least 1 left; may destroy it |
| 7·1 | Astral Spell | 7 SP + 5 gems | N | Party to the Astral Plane |
| 7·2 | Duplication | 7 SP + 100 gems | N | Copies one backpack item if there is room; small chance of destroying the original |
| 7·3 | Meteor Shower | 7 SP + 5 gems | C, O | 1–120 to every monster |
| 7·4 | Power Shield | 7 SP + 5 gems | C | Halves all damage to the party |
| 7·5 | Prismatic Light | 7 SP + 5 gems | C | Unpredictable effect on all monsters |

*Cost note.* The tables follow the manual, and the DOS program agrees with it **[Verified — this guide's disassembly of `MM.EXE`]**. The casting routine charges **spell points equal to the spell's level**, except for the four spells flagged "per level" — Power Cure, Energy Blast, Fire Ball and Lightning Bolt — which cost **one point per level of the caster**. It refuses the cast with "NOT ENOUGH SPELL POINTS" or "NOT ENOUGH GEMS" otherwise. Gem costs come from a table in the program (47 entries per school) that matches the manual exactly, Duplication's 100 gems included. A community spell list gives **higher SP costs** for many spells (for example 2 SP for Power Cure, 9 for the level-6 spells, 10 for the level-7 spells and 15 for Divine Intervention); those figures do not match the DOS game. This repo's trainer used that list until it was corrected; it now shows the manual's costs and its test harness checks all 94 against the table in `MM.EXE` (data segment offset `0xC63A`, where bit 7 of a spell's byte marks the four "per level" spells and the low bits are its gem cost).

### 7.3 Items

The game holds 255 items. The table below lists all of them in the game's own order, which groups them by category. Names, prices, damage dice, AC and maximum charges are taken straight from `MM.EXE`. "Dmg 8 (+3)" means a 1–8 damage die with a +3 bonus to hit and to damage (hint book). Effect and class lines come from Andrew Schultz's item FAQ (Apple II data), matched by name. Items sell for **half** their price. Class abbreviations: Kni, Pal, Arc, Cle, Sor, Rob.

¹ The extracted table reads "Dmg 0" for the plain Battle Axe; the official guide lists it as 8/0.

#### 1-handed weapons

| Item | Cost (gp) | Dmg / AC | Charges | Effect · usable by · alignment |
|---|--:|---|--:|---|
| Club | 1 | Dmg 3 | — | All classes |
| Dagger | 5 | Dmg 4 | — | all but Cleric |
| Hand Axe | 10 | Dmg 5 | — | Rob, Arc, Pal, Kni |
| Spear | 15 | Dmg 6 | — | Arc, Pal, Kni |
| Short Sword | 20 | Dmg 6 | — | Rob, Arc, Pal, Kni |
| Mace | 40 | Dmg 6 | — | all but Sorcerer |
| Flail | 40 | Dmg 7 | — | all but Sorcerer |
| Scimitar | 40 | Dmg 7 | — | Rob, Arc, Pal, Kni |
| Broad Sword | 50 | Dmg 7 | — | Rob, Arc, Pal, Kni |
| Battle Axe | 60 | Dmg 8 ¹ | — | Rob, Arc, Pal, Kni |
| Long Sword | 60 | Dmg 8 | — | Rob, Arc, Pal, Kni |
| Club +1 | 30 | Dmg 3 (+1) | — | All classes |
| Club +2 | 100 | Dmg 3 (+2) | — | All classes |
| Dagger +1 | 50 | Dmg 4 (+1) | — | all but Cleric |
| Hand Axe +1 | 75 | Dmg 5 (+1) | — | +1 Luck · Rob, Arc, Pal, Kni · Evil only |
| Spear +1 | 100 | Dmg 6 (+1) | — | +1 Luck · Arc, Pal, Kni · Good only |
| Short Sword +1 | 100 | Dmg 6 (+1) | — | Rob, Arc, Pal, Kni |
| Mace +1 | 125 | Dmg 6 (+1) | — | all but Sorcerer |
| Flail +1 | 200 | Dmg 7 (+1) | — | all but Sorcerer |
| Scimitar +1 | 250 | Dmg 7 (+1) | — | +2 Luck · Rob, Arc, Pal, Kni · Good only |
| Broad Sword +1 | 300 | Dmg 7 (+1) | — | +2 Luck · Rob, Arc, Pal, Kni · Evil only |
| Battle Axe +1 | 300 | Dmg 8 (+1) | — | Rob, Arc, Pal, Kni |
| Long Sword +1 | 300 | Dmg 8 (+1) | — | Rob, Arc, Pal, Kni |
| Flaming Club | 500 | Dmg 3 (+3) | 30 | Fire resistance +20% · All classes |
| Club of Noise | 100 | Dmg 3 | — | Cursed · All classes |
| Dagger +2 | 200 | Dmg 4 (+2) | 25 | all but Cleric |
| Hand Axe +2 | 225 | Dmg 5 (+2) | — | +2 Luck · Rob, Arc, Pal, Kni · Good only |
| Spear +2 | 250 | Dmg 6 (+2) | — | +2 Luck · Arc, Pal, Kni · Evil only |
| Short Sword +2 | 300 | Dmg 6 (+2) | 15 | Rob, Arc, Pal, Kni |
| Mace +2 | 325 | Dmg 6 (+2) | 10 | +1 Personality · all but Sorcerer |
| Flail +2 | 350 | Dmg 7 (+2) | 15 | +1 Personality · all but Sorcerer |
| Scimitar +2 | 400 | Dmg 7 (+2) | — | +1 Might · Rob, Arc, Pal, Kni · Evil only |
| Broad Sword +2 | 400 | Dmg 7 (+2) | — | +1 Might · Rob, Arc, Pal, Kni · Good only |
| Battle Axe +2 | 500 | Dmg 8 (+2) | 10 | Fire resistance +20% · Rob, Arc, Pal, Kni |
| Long Sword +2 | 550 | Dmg 8 (+2) | 10 | Acid resistance +20% · Rob, Arc, Pal, Kni |
| Royal Dagger | 2,500 | Dmg 4 | — | all but Cleric |
| Dagger of Mind | 750 | Dmg 4 (+3) | 20 | +3 Intellect · Sor |
| Diamond Dagger | 800 | Dmg 10 (+4) | — | +4 Might · Sor |
| Electric Spear | 1,200 | Dmg 6 (+3) | 16 | Electricity resistance +40% · Arc, Pal, Kni |
| Holy Mace | 2,000 | Dmg 6 (+4) | 5 | +3 Personality · Cle · Good only |
| Un-holy Mace | 2,000 | Dmg 6 (+4) | 5 | +3 Personality · Cle · Evil only |
| Dark Flail | 600 | Dmg 3 | 10 | Cursed · Cle, Arc, Pal, Kni · Evil only |
| Flail of Fear | 1,600 | Dmg 7 (+3) | 8 | Fear resistance +40% · Cle |
| Lucky Scimitar | 2,200 | Dmg 7 (+4) | — | +5 Luck · Rob, Arc, Pal, Kni |
| Mace of Undead | 500 | Dmg 6 | 5 | Cursed · Cle, Arc, Pal, Kni · Good only |
| Cold Axe | 2,500 | Dmg 8 (+3) | 10 | Cold resistance +40% · Pal, Kni |
| Electric Sword | 2,200 | Dmg 8 (+3) | 10 | Electricity resistance +40% · Arc, Pal, Kni |
| Flaming Sword | 2,200 | Dmg 8 (+3) | 10 | Fire resistance +50% · Arc, Pal, Kni |
| Sword of Might | 8,000 | Dmg 8 (+5) | 30 | +6 Might · Kni |
| Sword of Speed | 7,000 | Dmg 8 (+5) | 20 | +6 Speed · Arc, Pal, Kni |
| Sharp Sword | 6,500 | Dmg 10 (+4) | 5 | Magic resistance +21% · Pal, Kni · Evil only |
| Accurate Sword | 6,500 | Dmg 8 (+6) | 10 | +6 Accuracy · Arc, Pal, Kni · Good only |
| Sword of Magic | 10,000 | Dmg 8 (+5) | 15 | Magic resistance +30% · Rob, Arc, Pal, Kni |
| Immortal Sword | 7,000 | Dmg 8 (+4) | 25 | +5 Luck · Rob, Arc, Pal, Kni · Good only |
| Axe Protector | 8,000 | Dmg 8 (+5) | 15 | Magic resistance +25% · Arc, Pal, Kni |
| Axe Destroyer | 8,000 | Dmg 8 (+5) | 6 | +4 Might · Pal, Kni · Evil only |
| X!XX!X'S Sword | 6,000 | Dmg 8 (+4) | 10 | +15 Luck · Rob, Arc, Pal, Kni |
| Adamantine Axe | 12,000 | Dmg 8 (+5) | 5 | +8 Luck · Arc, Pal, Kni |
| Ultimate Sword | 15,000 | Dmg 20 (+6) | 20 | +10 Might · Rob, Arc, Pal, Kni |
| Element Sword | 12,000 | Dmg 8 (+5) | 10 | Magic resistance +25% · Rob, Arc, Pal, Kni |

#### Missile weapons

| Item | Cost (gp) | Dmg / AC | Charges | Effect · usable by · alignment |
|---|--:|---|--:|---|
| Sling | 10 | Dmg 4 | — | Rob, Arc, Pal, Kni |
| Crossbow | 50 | Dmg 6 | — | Rob, Arc, Pal, Kni |
| Short Bow | 75 | Dmg 8 | — | Arc, Pal, Kni |
| Long Bow | 100 | Dmg 10 | — | Arc, Pal, Kni |
| Great Bow | 250 | Dmg 12 | — | Arc, Pal, Kni |
| Sling +1 | 50 | Dmg 4 (+1) | — | Rob, Arc, Pal, Kni |
| Crossbow +1 | 250 | Dmg 6 (+1) | — | Rob, Arc, Pal, Kni |
| Short Bow +1 | 375 | Dmg 8 (+1) | — | Arc, Pal, Kni |
| Long Bow +1 | 500 | Dmg 10 (+1) | — | Arc, Pal, Kni |
| Great Bow +1 | 1,250 | Dmg 12 (+1) | — | Arc, Pal, Kni |
| Magic Sling | 800 | Dmg 4 (+3) | 10 | Magic resistance +10% · Rob, Arc, Pal, Kni |
| Crossbow +2 | 1,000 | Dmg 6 (+2) | — | +2 Accuracy · Rob, Arc |
| Short Bow +2 | 1,000 | Dmg 8 (+2) | — | Holy resistance +10% · Arc, Pal, Kni · Evil only |
| Long Bow +2 | 1,200 | Dmg 10 (+2) | — | Holy resistance +10% · Arc, Pal, Kni · Good only |
| Great Bow +2 | 2,000 | Dmg 12 (+2) | — | Fear resistance +30% · Arc, Pal, Kni |
| Crossbow Luck | 2,000 | Dmg 6 (+3) | 20 | +3 Luck · Rob, Arc |
| Crossbow Speed | 2,000 | Dmg 6 (+3) | 10 | +4 Speed · Rob, Arc, Pal, Kni |
| Lightning Bow | 3,000 | Dmg 10 (+3) | 10 | Electricity resistance +20% · Arc, Pal, Kni · Good only |
| Flaming Bow | 3,000 | Dmg 10 (+3) | 10 | Fire resistance +20% · Arc, Pal, Kni · Evil only |
| Giant's Bow | 2,000 | Dmg 20 (+3) | — | Arc, Pal, Kni |
| The Magic Bow | 6,000 | Dmg 16 (+4) | 5 | Magic resistance +20% · Arc, Pal, Kni · Good only |
| Bow of Power | 6,000 | Dmg 16 (+4) | 15 | Fear resistance +40% · Arc, Pal, Kni · Evil only |
| Robber's X-Bow | 8,000 | Dmg 10 (+5) | 10 | +4 Speed · Rob |
| Archer's Bow | 12,000 | Dmg 20 (+5) | 10 | +5 Accuracy · Arc |
| Obsidian Bow | 2,000 | Dmg 3 | 3 |  |

#### 2-handed weapons

| Item | Cost (gp) | Dmg / AC | Charges | Effect · usable by · alignment |
|---|--:|---|--:|---|
| Staff | 30 | Dmg 8 | — | all but Robber |
| Glaive | 80 | Dmg 10 | — | Arc, Pal, Kni |
| Bardiche | 80 | Dmg 10 | — | Arc, Pal, Kni |
| Halberd | 100 | Dmg 12 | — | Arc, Pal, Kni |
| Great Hammer | 150 | Dmg 12 | — | Cle, Arc, Pal, Kni |
| Great Axe | 150 | Dmg 12 | — | Arc, Pal, Kni |
| Flamberge | 250 | Dmg 14 | — | Arc, Pal, Kni |
| Staff +1 | 200 | Dmg 8 (+1) | — | +1 Intellect · all but Robber |
| Glaive +1 | 350 | Dmg 10 (+1) | — | +1 Speed · Arc, Pal, Kni · Evil only |
| Bardiche +1 | 350 | Dmg 10 (+1) | — | +1 Speed · Arc, Pal, Kni · Good only |
| Halberd +1 | 500 | Dmg 12 (+1) | — | Arc, Pal, Kni |
| Great Hammer+1 | 550 | Dmg 12 (+1) | — | +1 Personality · Cle, Arc, Pal, Kni |
| Great Axe +1 | 500 | Dmg 12 (+1) | — | Arc, Pal, Kni |
| Flamberge +1 | 600 | Dmg 14 (+1) | — | Arc, Pal, Kni |
| Staff +2 | 600 | Dmg 8 (+2) | 10 | +2 Luck · all but Robber |
| Glaive +2 | 900 | Dmg 10 (+2) | — | +2 Speed · Arc, Pal, Kni · Evil only |
| Bardiche +2 | 900 | Dmg 10 (+2) | — | +2 Speed · Arc, Pal, Kni · Good only |
| Halberd +2 | 1,200 | Dmg 12 (+2) | 20 | +3 Speed · Arc, Pal, Kni |
| Great Hammer+2 | 1,200 | Dmg 12 (+2) | 20 | +2 Personality · Cle, Arc, Pal, Kni |
| Great Axe +2 | 1,200 | Dmg 12 (+2) | 10 | +2 Might · Arc, Pal, Kni |
| Flamberge +2 | 2,000 | Dmg 14 (+2) | 10 | +2 Might · Arc, Pal, Kni |
| Staff of Light | 1,500 | Dmg 8 (+3) | 20 | Holy resistance +40% · all but Robber |
| Cold Glaive | 2,500 | Dmg 10 (+3) | 20 | Cold resistance +40% · Arc, Pal, Kni · Evil only |
| Curing Staff | 2,500 | Dmg 8 (+3) | 12 | Poison resistance +30% · Sor, Cle · Good only |
| Minotaur's Axe | 2,000 | Dmg 3 | — | Cursed · Arc, Pal, Kni |
| Thunder Hammer | 3,500 | Dmg 12 (+4) | 15 | Electricity resistance +40% · Cle |
| Great Axe +3 | 3,500 | Dmg 12 (+3) | 10 | +4 Might · Arc, Pal, Kni |
| Flamberge +3 | 5,000 | Dmg 14 (+3) | 10 | +4 Might · Arc, Pal, Kni |
| Sorcerer Staff | 8,000 | Dmg 8 (+5) | 10 | +4 Intellect · Sor |
| Staff of Magic | 5,000 | Dmg 8 (+4) | 10 | Magic resistance +25% · all but Robber |
| Demon's Glaive | 10,000 | Dmg 10 (+5) | 40 | Acid resistance +50% · Arc, Kni |
| Devil's Glaive | 10,000 | Dmg 10 (+5) | 40 | Cold resistance +50% · Arc, Kni |
| The Flamberge | 15,000 | Dmg 30 (+6) | 10 | +10 Might · Arc, Pal, Kni |
| Holy Flamberge | 20,000 | Dmg 20 (+6) | 15 | Magic resistance +50% · Pal · Good only |
| Evil Flamberge | 20,000 | Dmg 20 (+6) | 15 | Magic resistance +50% · Pal · Evil only |

#### Body armor

| Item | Cost (gp) | Dmg / AC | Charges | Effect · usable by · alignment |
|---|--:|---|--:|---|
| Padded Armor | 10 | AC +1 | — | All classes |
| Leather Armor | 20 | AC +2 | — | all but Sorcerer |
| Scale Armor | 50 | AC +3 | — | all but Sorcerer |
| Ring Mail | 100 | AC +4 | — | all but Sorcerer |
| Chain Mail | 200 | AC +5 | — | Cle, Arc, Pal, Kni |
| Splint Mail | 400 | AC +6 | — | Pal, Kni |
| Plate Mail | 1,000 | AC +7 | — | Pal, Kni |
| Padded +1 | 25 | AC +2 | — | All classes |
| Leather +1 | 60 | AC +3 | — | all but Sorcerer |
| Scale +1 | 120 | AC +4 | — | all but Sorcerer |
| Ring Mail +1 | 250 | AC +5 | — | Fire resistance +5% · all but Sorcerer |
| Chain Mail +1 | 500 | AC +6 | — | Fire resistance +5% · Cle, Arc, Pal, Kni |
| Splint Mail +1 | 1,000 | AC +7 | — | Fire resistance +10% · Pal, Kni |
| Plate Mail +1 | 2,500 | AC +8 | — | Fire resistance +10% · Pal, Kni |
| Leather +2 | 150 | AC +4 | — | Electricity resistance +10% · all but Sorcerer |
| Scale +2 | 300 | AC +5 | — | Cold resistance +10% · all but Sorcerer |
| Ring Mail +2 | 750 | AC +6 | — | Fire resistance +15% · all but Sorcerer |
| Chain Mail +2 | 1,500 | AC +7 | — | Fire resistance +15% · Cle, Arc, Pal, Kni |
| Splint Mail +2 | 2,500 | AC +8 | — | Fire resistance +20% · Pal, Kni |
| Plate Mail +2 | 7,500 | AC +9 | — | Fire resistance +20% · Pal, Kni |
| Bracers AC 4 | 1,000 | AC +4 | — | Rob, Sor, Arc |
| Ring Mail +3 | 2,000 | AC +7 | — | +2 Speed · all but Sorcerer |
| Chain Mail +3 | 4,500 | AC +8 | — | +4 Luck · Cle, Arc, Pal, Kni |
| Splint Mail +3 | 7,500 | AC +9 | — | +2 Might · Pal, Kni |
| Plate Mail +3 | 15,000 | AC +10 | — | Fire resistance +50% · Pal, Kni |
| Bracers AC 6 | 2,500 | AC +6 | 20 | Fear resistance +20% · Rob, Sor, Arc |
| Chain Mail +3 | 4,500 | AC +0 | — | Cursed · Cle, Arc, Pal, Kni |
| Bracers AC 8 | 7,500 | AC +0 | — | Cursed · All classes |
| Blue Ring Mail | 10,000 | AC +9 | 30 | Electricity resistance +60% · all but Sorcerer |
| Red Chain Mail | 15,000 | AC +10 | 30 | Fire resistance +60% · Cle, Arc, Pal, Kni |
| X!XX!X'S Plate | 18,000 | AC +11 | 10 | +10 Luck · Pal, Kni |
| Holy Plate | 25,000 | AC +12 | 30 | Magic resistance +40% · Pal · Good only |
| Un-holy Plate | 25,000 | AC +12 | 30 | Magic resistance +40% · Pal · Evil only |
| Ultimate Plate | 30,000 | AC +13 | 30 | Magic resistance +40% · Sor, Arc, Kni |
| Bracers AC 8 | 7,500 | AC +8 | 40 | Fear resistance +60% · Rob, Sor, Arc |

#### Shields

| Item | Cost (gp) | Dmg / AC | Charges | Effect · usable by · alignment |
|---|--:|---|--:|---|
| Small Shield | 10 | AC +1 | — | Rob, Cle, Pal, Kni |
| Large Shield | 50 | AC +2 | — | Rob, Cle, Pal, Kni |
| Silver Shield | 100 | AC +2 | — | Holy resistance +20% · Rob, Cle, Pal, Kni |
| Small Shield+1 | 100 | AC +2 | — | Rob, Cle, Pal, Kni |
| Large Shield+1 | 200 | AC +3 | — | Rob, Cle, Pal, Kni |
| Large Shield+1 | 200 | AC +0 | — | Cursed · Rob, Cle, Pal, Kni |
| Small Shield+2 | 400 | AC +3 | — | Rob, Cle, Pal, Kni |
| Large Shield+2 | 800 | AC +4 | — | Rob, Cle, Pal, Kni |
| Large Shield+2 | 800 | AC +0 | — | Cursed · Rob, Cle, Pal, Kni |
| Fire Shield | 2,500 | AC +5 | — | Fire resistance +20% · Rob, Cle, Pal, Kni |
| Cold Shield | 2,500 | AC +5 | — | Cold resistance +20% · Rob, Cle, Pal, Kni |
| Elec Shield | 2,500 | AC +5 | — | Electricity resistance +20% · Rob, Cle, Pal, Kni |
| Acid Shield | 2,500 | AC +5 | — | Acid resistance +20% · Rob, Cle, Pal, Kni |
| Magic Shield | 5,000 | AC +6 | 20 | Magic resistance +20% · Rob, Cle, Pal, Kni |
| Dragon Shield | 8,000 | AC +7 | 20 | Magic resistance +10% · Rob, Cle, Pal, Kni |

#### Misc & special

| Item | Cost (gp) | Dmg / AC | Charges | Effect · usable by · alignment |
|---|--:|---|--:|---|
| Rope & Hooks | 10 | — | 30 | not equippable |
| Torch | 2 | — | 1 | not equippable |
| Lantern | 20 | — | 10 | not equippable |
| 10 Foot Pole | 10 | — | — | not equippable |
| Garlic | 5 | — | — | not equippable |
| Wolfsbane | 10 | — | — | not equippable |
| Belladonna | 25 | — | — | not equippable |
| Magic Herbs | 50 | — | 3 | not equippable |
| Dried Beef | 40 | — | 3 | not equippable |
| Robber's Tools | 150 | — | — | +20% Thievery · Rob |
| Bag of Silver | 300 | — | — | All classes |
| Amber Gem | 500 | — | — | All classes |
| Smelling Salt | 50 | — | 3 | not equippable |
| Bag of Sand | 100 | — | 5 | not equippable |
| Might Potion | 200 | — | 3 | not equippable |
| Speed Potion | 200 | — | 3 | All classes |
| Sundial | 500 | — | 50 | not equippable |
| Curing Potion | 350 | — | 4 | not equippable |
| Magic Potion | 500 | — | 2 | not equippable |
| Defense Ring | 500 | — | 30 | +1 Armour Class · All classes |
| Bag of Garbage | 100 | — | — | Cursed · All classes |
| Scroll of Fire | 300 | — | 1 | not equippable |
| Flying Carpet | 500 | — | 10 | +2 Armour Class · Sor |
| Jade Amulet | 600 | — | — | Unknown special effect |
| Antidote Brew | 500 | — | 2 | not equippable |
| Skill Potion | 600 | — | 5 | not equippable |
| Boots of Speed | 800 | — | 10 | +5 Speed · All classes |
| Lucky Charm | 800 | — | 20 | +5 Luck · All classes |
| Wand of Fire | 1,000 | — | 10 | Fire resistance +15% · Sor, Arc |
| Undead Amulet | 800 | — | 20 | Fear resistance +50% · All classes |
| Silent Chime | 400 | — | 20 | not equippable |
| Belt of Power | 600 | — | — | +5 Might · Rob, Pal, Kni |
| Model Boat | 400 | — | 15 | not equippable |
| Defense Cloak | 700 | — | — | +2 Armour Class · All classes |
| Knowledge Book | 1,000 | — | 4 | +2 Intellect · Sor, Cle, Arc, Pal |
| Ruby Idol | 3,000 | — | — | not equippable |
| Sorcerer Robe | 2,500 | — | 20 | +5 Intellect · Sor |
| Power Gauntlet | 3,000 | — | — | +5 Might · all but Sorcerer |
| Cleric's Beads | 3,000 | — | 50 | +5 Personality · Cle |
| Horn of Death | 2,500 | — | 10 | not equippable |
| Potion of Life | 1,500 | — | 2 | not equippable |
| Shiny Pendant | 2,000 | — | 10 | Holy resistance +30% · All classes |
| Lightning Wand | 1,500 | — | 10 | Electricity resistance +20% · Rob, Cle, Arc |
| Precision Ring | 3,000 | — | — | +5 Accuracy · All classes |
| Return Scroll | 2,000 | — | 1 | not equippable |
| Teleport Helm | 5,000 | — | 20 | Magic resistance +10% · All classes |
| Youth Potion | 4,000 | — | 2 | not equippable |
| Bells of Time | 1,000 | — | 50 | not equippable |
| Magic Oil | 3,000 | — | 1 | not equippable |
| Magic Vest | 6,000 | — | 10 | Magic resistance +20% · All classes |
| Destroyer Wand | 7,000 | — | 10 | Magic resistance +10% · Sor, Arc |
| Element Scarab | 6,000 | — | 20 | +5 Personality · All classes |
| Sun Scroll | 3,000 | — | 1 | not equippable |
| Star Ruby | 6,000 | — | 30 | +10 Luck · All classes |
| Star Sapphire | 6,000 | — | 10 | Magic resistance +30% · All classes |
| Wealth Chest | 6,000 | — | 5 | not equippable |
| Gem Sack | 10,000 | — | 10 | not equippable |
| Diamond Collar | 10,000 | — | 10 | Unknown special effect · All classes |
| Fire Opal | 10,000 | — | 10 | Unknown special effect · All classes |
| Unobtainium | 50,000 | — | — | Unknown special effect |
| Vellum Scroll | 10 | — | — | not equippable |
| Ruby Whistle | 500 | — | 200 | +2 Luck · All classes |
| Kings Pass | — | — | — | not equippable |
| Merchants Pass | — | — | — | not equippable |
| Crystal Key | 1,000 | — | 10 | not equippable |
| Coral Key | 300 | — | 10 | not equippable |
| Bronze Key | 500 | — | 20 | not equippable |
| Silver Key | 600 | — | 30 | not equippable |
| Gold Key | 800 | — | 15 | not equippable |
| Diamond Key | 2,000 | — | 20 | not equippable |
| Cactus Nectar | 400 | — | 10 | not equippable |
| Map of Desert | 400 | — | 20 | not equippable |
| Laser Blaster | 2,000 | — | 10 | +5 Accuracy · All classes |
| Dragons Tooth | 1,500 | — | 10 | not equippable |
| Wyvern Eye | 1,000 | — | 20 | not equippable |
| Medusa Head | — | — | — | Cursed · All classes |
| Ring of Okrim | 3,000 | — | 20 | +10 Luck · All classes |
| B Queen Idol | — | — | — | not equippable |
| W Queen Idol | — | — | — | not equippable |
| Pirates Map A | 1,000 | — | — | not equippable |
| Pirates Map B | 2,000 | — | — | not equippable |
| Thundranium | 10,000 | — | 250 | not equippable |
| Key Card | — | — | — | not equippable |
| Eye of Goros | 10,000 | — | 20 | not equippable |
| (useless Item) | — | — | — | not equippable |

### 7.4 Bestiary

The game's monster table holds 195 entries: ten difficulty groups of sixteen that random encounters draw from, sixteen aquatic monsters, and nineteen fixed encounters. All figures are read from `MM.EXE`. "Base HP" is the stored base, and the game adds some when it forms a group. "Max dmg" is the damage die. "Group up to" is the largest group size. Experience is shared by the survivors. Special attacks and treasure bytes are not decoded.

**Groups I–IV** (early game): Flesh Eater, Battle Rat, Slither Beast, Gnome, Goblin, Gremlin, Guardsman, Kobold, Mutant Larva, Orc, Poltergeist, Rabid Jackal, Skeleton, Snake, Sprite, Vampire Bat · Minor Demon, Demon Dog, Dung Beetle, Fire Ant, Ghoul, Gnoll, Hag, Locust Plague, Orc Leader, Rabid Leper, Rotting Corpse, Savage Shrew, Strangling Vine, Thief, Troglodyte, Zombie · Acidic Blob, Centaur, Cleric, Minor Devil, Fire Beetle, Gargoyle, Gargantuan Ant, Dinolizard, Giant Spider, Harpy, Hippogriff, Killer Bees, Pegasus, Shadow Beast, Wild Boar, Wolverine · Barbarian, Caryatid Guard, Cockatrice, Cyclops, Druid, Rhino Beetle, Giant Centipede, Magician, Militiaman, Orc Chieftain, Ogre, Satyr, Swarming Wasps, Unicorn, Werewolf, Wight. Their experience ranges from 50 to 600.

#### Group V

| Monster | Base HP | AC | Max dmg | Attacks | Speed | Group up to | XP |
|---|--:|--:|--:|--:|--:|--:|--:|
| Barbarian Chief | 80+ | 10 | 12 | 3 | 18 | 1 | 800 |
| Basilisk | 30+ | 5 | 15 | 1 | 14 | 4 | 1,000 |
| Celestial Stag | 50+ | 14 | 10 | 3 | 19 | 2 | 700 |
| Dust Demon | 30+ | 9 | 12 | 3 | 15 | 3 | 600 |
| Giant Scorpion | 30+ | 7 | 8 | 3 | 13 | 4 | 600 |
| 5 Headed Hydra | 80+ | 7 | 8 | 5 | 12 | 1 | 1,500 |
| Warrior Cat | 40+ | 6 | 6 | 4 | 17 | 4 | 600 |
| Minotaur | 55+ | 7 | 35 | 1 | 15 | 2 | 1,500 |
| Ogre Chief | 64+ | 9 | 15 | 2 | 15 | 1 | 750 |
| Panthro Mist | 40+ | 7 | 8 | 4 | 18 | 6 | 600 |
| Phantom | 35+ | 7 | 8 | 2 | 10 | 6 | 600 |
| Swordsman | 40+ | 6 | 10 | 2 | 18 | 6 | 600 |
| Troll | 40+ | 6 | 9 | 3 | 12 | 6 | 600 |
| Wood Golem | 30+ | 5 | 15 | 2 | 5 | 3 | 800 |
| Wraith | 35+ | 6 | 6 | 2 | 9 | 6 | 800 |
| Yeti | 50+ | 4 | 10 | 2 | 13 | 6 | 600 |

#### Group VI

| Monster | Base HP | AC | Max dmg | Attacks | Speed | Group up to | XP |
|---|--:|--:|--:|--:|--:|--:|--:|
| Deadly Spores | 10+ | 2 | 1 | 1 | 10 | 15 | 600 |
| Enchantress | 30+ | 6 | 6 | 2 | 15 | 2 | 1,000 |
| Fire Lizard | 40+ | 7 | 10 | 3 | 12 | 4 | 800 |
| Giant Sloth | 40+ | 5 | 8 | 4 | 14 | 3 | 750 |
| Griffin | 45+ | 7 | 8 | 3 | 14 | 8 | 700 |
| Pyro Hydra | 60+ | 7 | 8 | 5 | 12 | 1 | 2,000 |
| Man Eating Mare | 42+ | 6 | 8 | 3 | 14 | 4 | 600 |
| Manticore | 40+ | 6 | 6 | 4 | 12 | 4 | 600 |
| Medusa | 32+ | 5 | 4 | 1 | 9 | 2 | 1,000 |
| Rakshasha | 40+ | 14 | 5 | 3 | 14 | 4 | 3,000 |
| Stone Golem | 50+ | 7 | 40 | 1 | 6 | 3 | 1,500 |
| Cave Troll | 50+ | 7 | 11 | 3 | 10 | 6 | 900 |
| Hill Troll | 50+ | 8 | 12 | 3 | 11 | 5 | 1,100 |
| Warlock | 40+ | 8 | 8 | 1 | 16 | 4 | 800 |
| Werebear | 45+ | 8 | 8 | 4 | 14 | 4 | 800 |
| Wicked Witch | 30+ | 4 | 6 | 2 | 14 | 4 | 1,000 |

#### Group VII

| Monster | Base HP | AC | Max dmg | Attacks | Speed | Group up to | XP |
|---|--:|--:|--:|--:|--:|--:|--:|
| Assassin | 45+ | 6 | 8 | 1 | 19 | 4 | 2,000 |
| Banshee | 40+ | 10 | 10 | 1 | 12 | 2 | 3,000 |
| Cave Giant | 50+ | 10 | 16 | 3 | 12 | 6 | 2,000 |
| Chimera | 60+ | 8 | 5 | 6 | 14 | 4 | 5,000 |
| Air Elemental | 70+ | 7 | 15 | 1 | 20 | 1 | 4,000 |
| Executioner | 60+ | 8 | 12 | 2 | 14 | 1 | 4,000 |
| Gorgon | 55+ | 8 | 12 | 1 | 12 | 4 | 6,000 |
| Lesser Demon | 40+ | 10 | 8 | 4 | 16 | 4 | 2,500 |
| Lesser Devil | 40+ | 8 | 6 | 5 | 16 | 4 | 2,500 |
| Mummy | 50+ | 7 | 20 | 2 | 7 | 6 | 2,000 |
| Necromancer | 35+ | 7 | 8 | 2 | 17 | 4 | 2,000 |
| Specter | 47+ | 8 | 12 | 1 | 12 | 6 | 3,000 |
| White Wolf | 42+ | 10 | 12 | 3 | 14 | 6 | 2,500 |
| Wyvern | 45+ | 7 | 18 | 2 | 12 | 6 | 2,000 |
| Green Dragon | 55+ | 8 | 8 | 3 | 12 | 2 | 6,000 |
| Blue Dragon | 50+ | 8 | 10 | 3 | 13 | 3 | 6,000 |

#### Group VIII

| Monster | Base HP | AC | Max dmg | Attacks | Speed | Group up to | XP |
|---|--:|--:|--:|--:|--:|--:|--:|
| Evil Eye | 65+ | 10 | 10 | 2 | 10 | 2 | 5,000 |
| Earth Elemental | 80+ | 8 | 20 | 1 | 18 | 1 | 4,000 |
| Ghost | 60+ | 10 | 10 | 1 | 10 | 3 | 4,000 |
| Frost Giant | 70+ | 10 | 24 | 1 | 12 | 6 | 5,000 |
| Stone Giant | 80+ | 10 | 10 | 4 | 12 | 6 | 4,000 |
| 8 Headed Hydra | 75+ | 10 | 8 | 8 | 13 | 1 | 7,500 |
| Lava Beast | 50+ | 5 | 12 | 2 | 9 | 6 | 4,000 |
| Mantis Warrior | 70+ | 8 | 12 | 4 | 16 | 3 | 4,000 |
| Naga | 65+ | 8 | 8 | 1 | 15 | 3 | 4,000 |
| Dinobeetle | 200+ | 10 | 50 | 1 | 8 | 4 | 6,000 |
| Sphinx | 60+ | 11 | 10 | 3 | 18 | 2 | 5,000 |
| Vampire | 55+ | 9 | 12 | 2 | 14 | 4 | 5,000 |
| Warrior | 75+ | 12 | 12 | 2 | 14 | 4 | 4,000 |
| Wizard | 60+ | 8 | 6 | 2 | 18 | 2 | 7,000 |
| White Dragon | 65+ | 8 | 12 | 3 | 15 | 3 | 10,000 |
| Gray Dragon | 70+ | 8 | 15 | 3 | 16 | 3 | 10,000 |

#### Group IX

| Monster | Base HP | AC | Max dmg | Attacks | Speed | Group up to | XP |
|---|--:|--:|--:|--:|--:|--:|--:|
| Arch Druid | 65+ | 10 | 8 | 2 | 18 | 1 | 15,000 |
| Chaotic Knight | 90+ | 14 | 15 | 3 | 18 | 2 | 7,000 |
| Greater Demon | 60+ | 15 | 8 | 7 | 19 | 2 | 10,000 |
| Greater Devil | 65+ | 12 | 15 | 4 | 19 | 2 | 10,000 |
| Fire Elemental | 90+ | 9 | 30 | 1 | 20 | 1 | 8,000 |
| Guardian Spirit | 60+ | 8 | 6 | 6 | 16 | 2 | 6,000 |
| Storm Giant | 100+ | 9 | 30 | 2 | 14 | 4 | 10,000 |
| 12 Headed Hydra | 70+ | 10 | 10 | 12 | 16 | 1 | 12,000 |
| Invisible Thing | 50+ | 14 | 10 | 3 | 25 | 4 | 6,000 |
| Mage | 60+ | 10 | 6 | 3 | 20 | 2 | 8,000 |
| Master Thief | 65+ | 12 | 8 | 2 | 20 | 2 | 5,000 |
| Steel Golem | 70+ | 15 | 25 | 2 | 10 | 2 | 7,500 |
| Werephase Mummy | 70+ | 20 | 20 | 2 | 35 | 4 | 8,000 |
| Black Dragon | 75+ | 12 | 18 | 3 | 16 | 2 | 15,000 |
| Red Dragon | 80+ | 12 | 20 | 3 | 15 | 2 | 15,000 |
| XX!XX!XX!XX!XX | 10+ | 20 | 1 | 1 | 18 | 2 | 15,000 |

#### Group X (hardest)

| Monster | Base HP | AC | Max dmg | Attacks | Speed | Group up to | XP |
|---|--:|--:|--:|--:|--:|--:|--:|
| Black Knight | 150+ | 16 | 50 | 3 | 20 | 1 | 10,000 |
| Demon Lord | 150+ | 20 | 50 | 2 | 30 | 1 | 60,000 |
| Arch Devil | 200+ | 16 | 100 | 1 | 30 | 1 | 60,000 |
| Gold Dragon | 150+ | 10 | 20 | 5 | 16 | 1 | 50,000 |
| Silver Dragon | 90+ | 8 | 16 | 4 | 16 | 2 | 20,000 |
| Diamond Golem | 100+ | 15 | 60 | 3 | 12 | 2 | 15,000 |
| 16 Headed Hydra | 100+ | 15 | 12 | 16 | 12 | 1 | 20,000 |
| High Cleric | 100+ | 14 | 16 | 3 | 18 | 1 | 10,000 |
| Kirin | 90+ | 15 | 40 | 4 | 22 | 1 | 14,000 |
| Lich | 80+ | 10 | 10 | 2 | 20 | 1 | 20,000 |
| Arch Mage | 70+ | 12 | 8 | 2 | 25 | 1 | 25,000 |
| Master Archer | 120+ | 10 | 16 | 8 | 18 | 1 | 25,000 |
| Phoenix | 150+ | 13 | 8 | 3 | 24 | 1 | 15,000 |
| Roc | 130+ | 10 | 50 | 3 | 14 | 2 | 15,000 |
| Sand Worm | 200+ | 7 | 200 | 1 | 8 | 3 | 15,000 |
| Titan | 180+ | 13 | 60 | 2 | 30 | 1 | 20,000 |

#### Aquatic

| Monster | Base HP | AC | Max dmg | Attacks | Speed | Group up to | XP |
|---|--:|--:|--:|--:|--:|--:|--:|
| Algae Beast | 1+ | 0 | 6 | 1 | 1 | 15 | 50 |
| Water Rat | 3+ | 1 | 6 | 1 | 6 | 15 | 100 |
| Lamprey | 10+ | 2 | 8 | 1 | 15 | 10 | 200 |
| Giant Leech | 10+ | 2 | 8 | 1 | 3 | 6 | 250 |
| Crocodile | 30+ | 5 | 10 | 2 | 12 | 8 | 300 |
| Giant Crab | 25+ | 9 | 10 | 2 | 12 | 6 | 300 |
| Barracuda | 20+ | 5 | 20 | 1 | 16 | 15 | 350 |
| Giant Squid | 30+ | 5 | 6 | 8 | 14 | 4 | 400 |
| Electric Eel | 30+ | 5 | 8 | 1 | 15 | 10 | 500 |
| Sea Hag | 40+ | 8 | 6 | 3 | 12 | 6 | 500 |
| Hippocampus | 50+ | 12 | 10 | 4 | 18 | 8 | 600 |
| Shark | 40+ | 6 | 30 | 2 | 24 | 15 | 700 |
| Siren | 30+ | 8 | 8 | 2 | 13 | 8 | 700 |
| Water Elemental | 80+ | 12 | 50 | 1 | 30 | 6 | 1,200 |
| Sea Serpent | 100+ | 10 | 100 | 1 | 20 | 3 | 3,000 |
| Sea Dragon | 150+ | 15 | 50 | 4 | 32 | 3 | 20,000 |

#### Special (fixed encounters)

| Monster | Base HP | AC | Max dmg | Attacks | Speed | Group up to | XP |
|---|--:|--:|--:|--:|--:|--:|--:|
| Scorpion | 210+ | 12 | 60 | 2 | 20 | 1 | 12,000 |
| Dark Rider | 210+ | 15 | 50 | 4 | 30 | 1 | 12,000 |
| Winged Beast | 210+ | 12 | 120 | 1 | 30 | 1 | 12,000 |
| Great Sea Beast | 210+ | 12 | 100 | 1 | 30 | 1 | 12,000 |
| Demon King | 240+ | 30 | 50 | 5 | 35 | 1 | 50,000 |
| Succubus Queen | 150+ | 20 | 30 | 3 | 20 | 1 | 10,000 |
| Tyrannosaurus | 240+ | 10 | 200 | 1 | 12 | 3 | 5,000 |
| Alien | 100+ | 15 | 20 | 2 | 15 | 6 | 1,000 |
| Natives | 40+ | 6 | 10 | 2 | 10 | 15 | 200 |
| Volcano God | 220+ | 30 | 40 | 6 | 32 | 1 | 60,000 |
| Paul Pead | 100+ | 10 | 30 | 1 | 19 | 1 | 2,000 |
| Pirate | 40+ | 8 | 20 | 1 | 17 | 15 | 500 |
| Pirate Captain | 80+ | 10 | 20 | 3 | 18 | 1 | 1,000 |
| Gray Minotaur | 150+ | 13 | 30 | 4 | 20 | 1 | 15,000 |
| Lord Archer | 32+ | 15 | 80 | 3 | 21 | 1 | 20,000 |
| Brontasaurus | 200+ | 8 | 150 | 1 | 6 | 3 | 5,000 |
| Stegosaurus | 200+ | 15 | 200 | 1 | 6 | 3 | 5,000 |
| Killer Cadaver | 50+ | 8 | 12 | 3 | 15 | 3 | 1,500 |
| Okrim | 80+ | 11 | 6 | 4 | 18 | 2 | 20,000 |

### 7.5 Tavern rumours

Tip the bartender and listen. The rumours are stored in `MM.EXE`. Some of the most useful:

| Rumour | Meaning |
|---|---|
| SEE MAN IN CAVE BELOW (1,2) | The courier quest (5.2) |
| CHECK WALLS NEAR (12,3) | Sorpigal's leprechaun is behind a walk-through wall |
| AGAR LIVES BEHIND THE INN | Erliquin: skip signing in, walk through |
| THE BROTHERS LIVE BY DOCKS | Zam and Zom |
| TELGORAN IS IN S.E. MAZE | Dusk |
| PORTSMITH AND MEN DON'T MIX | Males are drained there |
| THE MAGIC TOTAL IS 34 | The magic square |
| DUE NORTH IS THE CAVE OF SQUARE MAGIC | D-3 |
| THE ICE PRINCESS HAS THE KEY | B-2 |
| THE CANINE HAS THE KEY | The Gold Key |
| THE QUEEN CAN BE HELPFUL / SIMILAR PIECES OF A PUZZLE MAY NOT BELONG TO THE SAME PUZZLE | The two Queen Idols, not the Ruby Idol |
| THE BEASTS ARE ON THE MAP | The four beasts and the Wheel of Luck |
| DONATIONS HELP ON JUDGEMENT DAY | Give at temples before the Scale of Judgement |
| FIND THE PRISONER | Six castles, six prisoners |
| THE DEMON AND THE MAZE ARE ONE | The Soul Maze |
| DRAGADUNE HOLDS MANY GEMS | — |
| KILBURN IS NEAR THE WYVERN PEAKS | C-3 |
| THE DESERT HAS MANY OASES | — |
| ALL PORTALS ARE CONNECTED / SOME CAVES HAVE MORE THAN ONE EXIT | The blue-and-white cavern portals link the caves |
| ATTACKS SHOULD BE CONCENTRATED | Gang up on one monster |
| VARN IS NOT WHAT IT APPEARS TO BE / THE INNER SANCTUM IS A MYTH | Foreshadowing |

---

## 8. Tips & strategy

**Party and progression**

- Re-roll until every front-liner has high **Endurance** (4.3). It is worth more than any other statistic over the whole game.
- Train the moment you can afford it. Paladins, Archers and Sorcerers need a third more experience than the other classes (4.4).
- Fighters get a second attack at level 8 and a third at 16. This is the big jump in damage output.
- Spellcasters get a new spell level every other character level. Plan the **Fly** (Sorcerer level 5) and **Astral Spell** (Sorcerer level 13) milestones.
- Keep one Robber for locks and traps. Opening a gold chest or black box with anyone else is asking for a death ray.

**Combat**

- Concentrate attacks on the most dangerous monster (hint book; tavern rumour).
- Open with **Sleep** and **Bless**. Let the Archer shoot every round.
- Use **Block** for characters who cannot reach anything.
- Lower **Delay** to 0–2 to make fights much faster.
- When a fight is lost, **surrender** (more likely to work than retreat) or cast **Time Distortion**.
- Keep **Levitate** up in caverns: the Sorpigal trap door, spike pits, snake pits, slime pits and lava pits all check for it.

**Exploration**

- Map on paper, or use the plans in section 6. Cast **Location** whenever you are teleported.
- **Search** after every fight and on any square that looks interesting. In black-and-white checkered rooms, search twice (hint book).
- Prefer **Fly** to walking outdoors. Walk inside Castle Doom.
- Keep the backpacks **empty** before meeting the C-3 hermit or the D-1 traders, and before asking Lord Hacker for anything after his seventh quest. All three take or swap your items.
- Carry a backpack slot free for quest items ("BACKPACKS FULL!" can cost you Kilburn's map).
- Use keys soon after you get them; they have limited charges.

**Money and gems**

- Gems are the real bottleneck for high-level magic. Trivia Island (250 gems for five answers) and the magic square (20) are the reliable sources.
- Sell what you cannot use, at half price.
- Before the Dragadune fountain, Gather all the party's gold onto the character who most needs experience.

**Common mistakes**

- Leaving a fight square without searching.
- Entering Portsmith with an all-male party.
- Walking into the Succubus Queen's room, the Demons in Conference, or the Dragon City meeting too early.
- Taking a castle lord's quest while already on another, or taking the false king's quest.
- Forgetting to note the gypsy's colours before the A-4 bridge. A wrong answer eradicates the character.

---

## 9. Cheats & exploits (no trainer needed)

Legend: **[Verified]** = confirmed by two independent sources, or by this repository's own examination of the game files. **[Reported]** = one source only.

### 9.1 Built-in cheat codes, debug modes and launch switches

- **No built-in cheat codes, debug menu or command-line switches are known for the DOS version.** This guide's search of the text strings in `MM.EXE` found no debug or cheat strings. The only launch-time choice is the graphics adapter in `GRAPHSET.EXE` (CGA, Hercules, Tandy 1000 or EGA). **[Verified]** (this repo's string scan of `MM.EXE` and `GRAPHSET.EXE`)
- **Console codes do not apply.** Game Genie and Action Replay codes, and an item-duplication trick using the Camp and Trade menus, circulate for the **NES** version. That is a different program. **[Verified]** (they are listed only under the NES game at etherealgames.com and gamegenie.53lu.com)
- **The official hint book** (*Adventurer's Guide to Might and Magic Book One*, 1987) prints its answers in a number code. The key is 10 = space, 11 = A … 36 = Z, 37–45 = 1–9, 46 = 0, 47 = comma, 48 = hyphen. The answers in section 5 are decoded from it.

### 9.2 Gameplay exploits and bugs

| Exploit / bug | How it works | Tag |
|---|---|---|
| **Gold into experience** | The Fabled Fountain of Dragadune (E-1 ruins, 13-15) "converts all gold into experience". Gather the party's gold onto one character first to level that character quickly. Combine with the gold sources below. | **[Verified]** (game text; official hint book; 1987 King FAQ; GOG forum) |
| **Trivia Island gem payout** | Each correct answer pays **+50 gems**, always to the character in **slot 1**. Pull the "free trivia chance" branch instead of paying 500 gold (15-15 per the 1987 FAQ). All five answers are in 5.14. The island's code keeps **no record of answered questions**: once you are "in" (paid, or via the branch), stepping back onto a question square asks it again, and each correct answer pays again. The "in" state lasts until you leave the B-4 map. | Payout and free branch **[Verified]** (game text; King FAQ; addictedgamewise); repeat payouts **[Verified — this guide's disassembly of `Areab4.ovr`]**, not play-tested |
| **Wheel of Luck loop** | The Wheel (A-3, 3-6) pays each character according to how many of the four great beasts *he* helped kill: half the time nothing, otherwise 2,000 × 2ⁿ XP, 500 × 2ⁿ gold or 15 × 2ⁿ gems (*n* = beasts killed, so up to 32,000 XP per character). A spin wipes the character's beast marks, and the beasts can then be fought again. So "spin as often as you like" is true but pointless: the repeatable loop is **kill the four beasts → spin → kill them again → spin**. Sign in at an inn before the spin if you want to retry a bad roll. | Scaling and the reset **[Verified]** (game text; King FAQ; addictedgamewise; this guide's disassembly of `Areaa3.ovr`); the other three beasts' reliance on the same marks is inferred from the Sea Beast's code |
| **Endless-encounter XP** | Algary's **Swaze Pit**, behind the inn, gives unending encounters for experience. The cave of the thirteen (C-2) and the Sorpigal Arena are also repeatable fights. | **[Verified]** (official hint book; King FAQ; game text) |
| **Fixed fights come back** | The CRPG Addict's routine on the DOS version: clear the fixed fights in an area until they are exhausted, then sleep at an inn and they are back. Commenters recommend finding an easy fixed fight and repeating it, saving after each win. | **[Reported]** (CRPG Addict and commenters, DOS) |
| **Stat pools twice** | Hear the three tones under Dragadune L3 and return to the Clerics of the South. Every +stat pool, fountain and flame then works a second time for each character. | **[Verified]** (game text; official hint book; addictedgamewise) |
| **Daily fountain buff** | The talking fountain in C-1 gives a random effect for the day, such as "TODAY SPELLS!" or "TODAY MIGHT!"; it can also poison you. One player reports that "spells" grants all spell levels until the next combat. The hint book says drink here is good: "feel free to have your fill". | Fountain **[Verified]** (game text; official hint book); all-spell-levels effect **[Reported]** (GOG forum) |
| **Steal Erliquin's treasure** | Erliquin offers "TOWN TREASURE, STEAL (Y/N)?". Guards may then arrest you: attack, bribe, run or surrender, and the court sentences you to years (aging). The hint book: "The town treasure is surely generous. Use caution if you intend to hoard." Save first. | **[Verified]** (game text; official hint book) |
| **Win by losing** | Several "defeat" quests accept a retreat or surrender. Lord Raven counts as defeated if you **submit**, and he only takes your gold, so carry none. Retreating from the Succubus completes Ironfist's quest 3. Escaping the Raven's stronghold with Time Distortion is also reported to count. | Raven **[Verified]** (official hint book; King FAQ); Succubus retreat **[Reported]** (King FAQ); Time Distortion **[Reported]** (addictedgamewise) |
| **Keep Lord Hacker's quest items** | One player reports that the Medusa head, Wyvern eye, Dragon's tooth and Ring of Okrim stay in your pack after Hacker's quests, in the GOG version. The Ring of Okrim gives +10 Luck when equipped. | **[Reported]** (addictedgamewise) |
| **Crypt grinding in E-4** | Fly to the Swamp of the Dead. A Lich-and-mummies crypt fight there pays 5,000–12,000 XP and can be wiped out by a Cleric's Turn Undead. One player boosted the Cleric with Skill Potions first. Reload if the Lich eradicates someone on the first turn. | **[Reported]** (GOG forum) |
| **Duplication** | The Sorcerer's Duplication spell (7-2, 100 gems) copies any backpack item if there is room. It has a small chance of destroying the original. Copying quest items or consumables saves trips. | **[Verified]** (manual; this repo's spell table) |
| **Gem transfer bug** | Using **Trade** to pass gems between characters can wrap the receiving total around 255, so gems appear to vanish. Use **Share** or **Gather** instead. Posters say gathering everything onto one character restores the real total; one disagreed. The save format stores gems in 16 bits (this repo's sample roster has 2,348 gems on one character), so large totals are normal and the wrap is specific to trading. | Bug **[Reported]** (GOG forum, several posters in one thread); 16-bit gem field **[Verified]** (this repo's save-format work) |
| **Lord Hacker's eighth request** | Not an exploit but a trap. After seven quests, asking him again takes your backpack items and drops you in the Pit of Peril. | **[Verified]** (game text; official hint book; King FAQ) |
| **Greedy traders** | The C-3 hermit and the D-1 nomads take or swap backpack items. Empty your packs first, or leave items with a spare character at the inn. | **[Verified]** (official hint book; GOG forum) |

### 9.3 Save and file tricks

- **The inn is the only save point.** Sign in at any inn to save. Quitting without signing in discards everything since the last sign-in. **[Verified]** (manual; game behaviour as documented)
- **All progress lives in `ROSTER.DTA`.** The game keeps no other save file: the other files are the program, its overlays, the maze and picture data, and the graphics setting. Character records carry their own quest and event progress. A copy of `ROSTER.DTA` is therefore a complete save. Under DOSBox you can copy it on the host before a risky event: the gypsy bridge, the Volcano God, Okrim's bargain, Rejuvenate, Raise Dead, Duplication, Recharge Item, or the Wheel of Luck. Restore the copy while the game is not running. **[Verified]** (game folder contents; this repo's trainer reads and writes the same file)
- **Save-scum random rewards.** The Guire Grove prize, the Wheel of Luck and chest contents are random. Sign in before, and quit without signing in if you dislike the result. GOG players suggest repeating the tree-climbing quest for a better item. **[Reported]** (GOG forum)
- **Re-roll freely at creation.** Enter re-rolls the seven statistics as often as you like. After picking a class, **Esc** returns you to the same roll, so you can try races without losing a good roll. **[Verified]** (manual; creation screen)
- **Spare characters as storage.** The roster holds 18 characters. Characters left at an inn keep their items and gold, so a spare can hold equipment while the party visits the hermit or the traders. Rearranging characters at the inn is also how you swap party members. **[Verified]** (manual: 18 roster slots, parties formed at inns; GOG forum tip)
- **Emulator save states.** Because the game saves only at inns, some players use a DOSBox build with save states (DOSBox-X has them) as extra save slots. **[Reported]** (CRPG Addict commenters)
- **Faster play under DOSBox.** MM1 is turn-based. Speed comes from the in-game **Delay** setting (combat `D`, 0 = fastest), not from DOSBox cycles. Raising cycles only shortens animations. **[Verified]** (manual)
- **No difficulty settings** exist. Random encounters scale with the party's level (hint book), so over-levelling does not make wandering monsters trivial. Fixed encounters do not scale.

For direct memory/save editing, see the [Might and Magic 1 trainer](../MightAndMagic1Trainer/README.md).

---

## 10. Sources

**Game files (IBM PC DOS release)**

- `MM.EXE`: command menus, town service menus, trap and special-attack messages, the eight Sorpigal statue plaques (including "IN HONOR OF GALA"), the tavern rumours, the copy-protection prompt, and the item and monster tables.
- The 55 `.ovr` event overlays: every sign, riddle, quest text, the gold and silver cipher fragments and both interleave keys, as extracted by this repository. Both ciphers were decoded for this guide.
- `MAZEDATA.DTA`: the 55 wall layouts behind the plans in section 6, decoded by this repository.
- `GRAPHSET.EXE`: the graphics-adapter choices.

**This repository**

- [`MightAndMagic1Trainer/README.md`](../MightAndMagic1Trainer/README.md) and `AGENTS.md`: the character-record layout (including the 16-bit gem field), the decoded item and monster tables, and the rules recovered by disassembly. These are the hit dice and Endurance bonus, the two experience curves, d20 combat with automatic 1 and 20, extra attacks for fighters, and the LFSR dice. The trainer's local reverse-engineering notes (maze atlas, overlay text, formulas) were used but are not published.
- *Corrections to the trainer's cluebook and walkthrough data.* Where they disagree with this guide, this guide follows the game's text and the official hint book:
  - Sorpigal is in **C-2** (manual: "Map sector C-2, Surface X=10 Y=10"), not B-4 (walkthrough) or A-1 (maze atlas).
  - The `pp1`–`pp4` maps are the **Dungeon under the Perilous Peaks** (hint book).
  - The `cave9` landmarks belong to the Perilous Peaks dungeon and E-4.
  - Silver messages B and C are swapped (White Wolf holds B; Blackridge South holds C).
  - The Ice Princess gives the **Diamond** key first.
  - The second Queen Idol is on Perilous Peaks L4.
  - The Dark Rider is in A-1, not A-2.
  - The Scale of Judgement is at 9-13.
  - Og's answer is **QUEEN TO KINGS LEVEL 1** (his own line is "QUEEN TO QUEENS LEVEL 3").
  - The Green Clover's message promises +4 Luck, not +2.
  - The Battle Axe's damage is 8, not 0.
  - The trainer's spell table (`Spellbook.cs` as committed, copied from a community list) gave higher spell-point costs than the game charges. `MM.EXE` charges the spell's level, or the caster's level for the four "per level" spells, exactly as the 1987 manual says (cost note in 7.2). The table has since been corrected to the manual's costs, along with two descriptions (Resurrection costs 1 Endurance, not "1 from stats"; Teleport moves the party up to 9 squares in any direction, not 9 squares in a random one).
  - The trainer's auto-fight "in combat" check (`DataSegment.InCombat`, plus its `AGENTS.md`) reads `DS:0xC5DC + [DS:0x3987]` and tests bit 1. In `MM.EXE`, `DS:0xC5DC` is the spell-type flag table (bit 0 = combat-only, bit 1 = non-combat-only, bit 4 = outdoor-only) and `DS:0x3987` is the combat casting routine's spell index, so that test checks whether the last-selected spell was non-combat-only rather than whether a battle is active.
- *Checked in the game files for this pass:* the spell-cost and gem tables and the casting routine in `MM.EXE`; the Wheel of Luck in `Areaa3.ovr` (per-character beast marks, the 50 % "LOSER!" roll, the 2ⁿ payouts and the reset); and Trivia Island in `Areab4.ovr` (the entry flag, the answer check and the 50-gem payment to slot 1).

**Official documentation**

- *Might and Magic Book One* manual, second edition, New World Computing, 1987 (Apple II edition; it includes the sample Sorpigal map that places the town in C-2): https://mocagh.org/nwc/mm1-manual.pdf
- *Adventurer's Guide to Might and Magic Book One*, New World Computing / Cronyn Publications, 1987. The official hint book: maps, tips, coded coordinates and answers. https://mocagh.org/nwc/mm1-hintbook.pdf

**Community sources**

- Jennifer L. King, *Might and Magic* FAQ (1987), mirrored at https://www.cyberly.org/game-cheats/pc-walkthroughs/might-and-magic-faq.html (town and castle coordinates, lord quests, Trivia Island lever, gypsy bridge rules, Lord Hacker's eighth quest)
- addictedgamewise, *Might and Magic 1* walkthrough: https://addictedgamewise.com/?p=5499 (Wheel of Luck beasts and coordinates, Trivia answers, Clerics of the South, GOG quest-item note)
- Let's Play Archive, *Might and Magic*, Update 52 "Deicide Made Easy": https://lparchive.org/Might-and-Magic/Update%2052 (Volcano God options)
- GOG forum, "gem transfering bug in mm1": https://gog.com/forum/might_and_magic_series/gem_transfering_bug_in_mm1
- GOG forum, "MM1 alignment shift", page 2: https://gog.com/forum/might_and_magic_series/mm1_alignement_shift/page2 (gem overflow test, hermit, item storage, Guire Grove reward)
- GOG forum, "found a awesome place to grind in 1": https://gog.com/forum/might_and_magic_series/found_a_awesome_place_to_grind_in_1 (E-4 crypt, C-1 fountain)
- GOG forum, "Tips for 1?": https://gog.com/forum/might_and_magic_series/tips_for_1 (Might Potions, stat cap discussion)
- Andrew Schultz, *Might & Magic I* item FAQ (Apple II data; item effects): http://alexandria.rpgclassics.com/PC/mightandmagic/mightandmagic_1.txt
- Wikipedia, "Might and Magic Book One: The Secret of the Inner Sanctum" (platforms, release years, the *Might and Magic VI* bundle, reception): https://en.wikipedia.org/wiki/Might_and_Magic_Book_One:_The_Secret_of_the_Inner_Sanctum
- The CRPG Addict, "Game 19: Might & Magic I" (DOS version) and its comments (fixed fights reset by sleeping at an inn; save-state DOSBox builds): https://crpgaddict.blogspot.com/2010/07/game-19-might-magic-i.html
- Web search made for this pass: DOS cheats and exploits. It found only the NES codes below and a *Might and Magic VI* well, which do not apply.
- NES-only cheat listings, cited only to rule them out: https://etherealgames.com/nes/m/might-magic-secret-of-the-inner-sanctum/cheats-secrets-tips-tricks/ and https://gamegenie.53lu.com/cheats/nes/might-magic-secret-of-the-inner-sanctum.html

**Confidence.** Text quoted in capitals is the game's own and is treated as confirmed. Rules marked "disassembly" come from this repository's analysis of `MM.EXE`. Coordinates come from the game's own text, the official hint book or the 1987 FAQ unless marked "per the walkthrough", which means the community walkthrough this repo's trainer uses. Section 9 uses [Verified] and [Reported] as defined at its top. Anything called "unconfirmed" could not be checked against the game files or a second source.
