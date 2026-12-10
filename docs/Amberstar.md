# Amberstar — Clue Book & Strategy Guide

*Thalion Software, 1992 · Covers: IBM PC (DOS) English version, "IBM AT VERSION V1.34 / 22.10.1992", run under DOSBox; Atari ST / Amiga differences are noted where they matter*

> **Spoiler levels.** Sections 1–4 are spoiler-light. Section 5 (Walkthrough), the location table in section 6 and the answer tables in section 7 are full spoilers.

> **How this guide was checked.** Most numbers here (prices, opening hours, experience tables, riddle answers, chest contents, quest rewards) were read directly out of the PC V1.34 data files, not copied from older guides. Where a rule comes from the original Atari ST program code rather than the PC files, the text says so. See section 10 for the sources and what was and was not verified.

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

A thousand years ago the black magician Tarbos fused with a lord of hell and declared himself the God of Chaos. Twelve wizards defeated him at the castle of **Godsbane** and banished him to Lyramion's third moon with a magic jewel, the **Amberstar**. They sealed Godsbane with it and then broke it into **thirteen pieces**: twelve rays, handed to the twelve wizards, and the central lens, guarded by the king's daughter. The pieces were hidden all over the land.

Now **Marmion**, a black magician who made a pact with the demon prince **Bralkur**, has teleported into Godsbane and begun the ritual to bring Tarbos back. Nobody can follow him in except someone who holds the reunited Amberstar.

You begin as a young orphan at your parents' grave in **Twinlake**. Your parents were killed when orcs attacked their coach.

### Win condition

1. Collect all **13 pieces of the Amberstar**.
2. Take them to the **Altar of Reunification** in the Forest of Unity and place twelve of them in the right order. A wrong piece kills the active character, burning them to ash.
3. The reunited Amberstar opens the gate of the **Fortress of Godsbane**.
4. Defeat Bralkur and then Marmion and his twelve black wizards, and thrust the Amberstar into the light of the ritual.

### What kind of game it is

- **Party RPG.** You create one hero. Up to five companions you meet in the world can join you, including two animals.
- **Two views.** The overworld and most buildings are shown top-down in 2D. Towns and dungeons are first-person 3D with an automap.
- **Combat** is turn-based on a tactical grid. The monsters stand in the top three rows and your party in the bottom two.
- **Conversation** works through keywords. You pick words you have learned, or type new ones. Some people speak only Elvish, Dwarvish, Gnomish, Halfling, Orcish or the Animal tongue.
- **Classes come from guilds.** Your hero and several recruits start without a class. You join a guild, and levelling up later also happens in that guild.
- **Day and night matter.** A clock runs, shops keep opening hours, and some people only appear at certain hours.
- **One save slot.** Plan your backups (section 9.3).

### Versions

| Version | Notes |
|---|---|
| Atari ST (1992) | The original. German and English releases. |
| Amiga (1992) | Conversion; reviewers noted it still uses the 16 ST colours. |
| IBM PC / DOS | The version covered here. The title screen reads "IBM AT VERSION · FRANK USSNER – GINO FEHR · V1.34 / 22.10.1992". |
| German CD budget release | Published by TEWI / Computec; its cover text is quoted on The Thalion Source. |

The sequel is *Ambermoon* (1993, Amiga). A third part was planned but never made. In 2023 Jurie Horneman, the lead programmer, published the surviving Atari ST source code on GitHub.

### Running it today

- **Files.** The DOS game folder contains `AMBERSTA.EXE` (byte-identical to `AMBER.EXE` in common distributions), `INTRO.EXE`, `GAME.EXE`, `ENDGAME.EXE`, `MAKECHAR.EXE`, `INSTALL.EXE` and the data files.
- **Always start with `AMBERSTA.EXE` (or `AMBER.EXE`).** It runs the intro and then the game. If you run `GAME.EXE` directly it prints `You must start AMBERSTA.EXE !!!` and quits.
- **Requirements.** The programs check for an 80286, a VGA card and a hard disk (`Need an 80286 CPU`, `Need VGA-Card`, `Need HD`). Default DOSBox settings meet all three.
- **`MAKECHAR.EXE`** is Thalion's "Amberstar Char-Setup", the character creator. When it finishes it tells you to type `AMBERSTA` to start.
- **Copy protection.** On the original release the protection was the installation itself. `INSTALL.EXE` copies the game from the original disks and refuses to work with copies ("Please install AMBERSTAR from your original-disks!"). The game itself asks no manual-lookup questions; none appear in the PC text files.
- **The rune table.** The box included a "rune table" for reading inscriptions written in runes. In the game files these passages are marked as rune text. This guide spells out every rune message you need (sections 5 and 7).

---

## 2. Getting started

### Creating your hero

- Character creation happens in the Char-Setup program. You choose a name, a gender and a portrait, and your attributes are rolled at random. Reviews of the time say the hero starts with 19 rolled attributes and skills.
- **Your hero is a human and starts without a class.** The starting template is a level 0 human with no class, all classes allowed, and Human as the only language.
- **Starting kit:** a knife, clothes, leather shoes, the **house-door key**, 50 gold and 5 rations.
- **Starting skills:**

  | Skill | Current | Maximum |
  |---|---|---|
  | Attack | 10 | 20 |
  | Parry | 10 | 20 |
  | Swim | 45 | 95 |
  | Listen | 2 | 5 |
  | Search | 2 | 5 |

  Every other skill is 0 until you join a guild.
- **Start time and place:** 15 April of year 876, 16:00, in the Twinlake graveyard.
- **Thalion's own beginner tips**, published in PC Player in 1992:
  - Make sure the hero has good **Strength**, because you have to carry a lot.
  - Keep the **Attack** skill at 15 or more.
  - Send the hero to the **Warriors' guild**.

### Races

The race sets each attribute's maximum and which classes are allowed. Your hero is human; the other races only matter for recruits.

| Race | STR | INT | DEX | SPE | CON | CHA | LUC | Anti-magic | Max age | Classes allowed |
|---|---|---|---|---|---|---|---|---|---|---|
| Human | 60 | 60 | 60 | 60 | 60 | 60 | 100 | 0 | 80 | all eight |
| Elf | 30 | 100 | 70 | 80 | 30 | 90 | 100 | 20 | 950 | Warrior, Ranger, White/Grey/Black mage |
| Dwarf | 90 | 30 | 20 | 30 | 100 | 40 | 100 | 100 | 600 | Warrior, Monk |
| Gnome | 40 | 70 | 80 | 50 | 40 | 80 | 100 | 80 | 350 | Thief, Monk, White/Grey/Black mage |
| Halfling | 20 | 40 | 100 | 100 | 20 | 100 | 100 | 40 | 250 | Thief, Monk |
| Half-elf | 45 | 80 | 65 | 70 | 30 | 30 | 100 | 10 | 200 | Warrior, Thief, White/Grey/Black mage |
| Half-orc | 80 | 20 | 50 | 40 | 80 | 20 | 100 | 0 | 50 | Warrior, Thief |

### Classes and guilds

You join a class at its guild. Joining immediately trains you to level 1.

**To join** you need:

- no class yet,
- enough gold for the joining fee,
- a race that allows the class,
- at least the experience shown in the "EXP to join" column.

A brand-new hero has 0 experience, so earn a little first. The sewer and wine-cellar quests in Twinlake are enough.

| Class | Guild (location) | Hours | Join | Level-up | EXP to join | Magic school | HP / level | SP / level | SLP / level | Skill points / level | Extra attack every… |
|---|---|---|---|---|---|---|---|---|---|---|---|
| Warrior | Twinlake | always | 400 | 300 | 30 | — | 18 | — | — | 8 | 4 levels |
| Thief | Twinlake (hidden, see §5.1) | always | 500 | 350 | 40 | — | 10 | — | — | 16 | 8 levels |
| Paladin | Crystal | always | 1,000 | 600 | 50 | White | 16 | 4 | 8 | 10 | 5 levels |
| Ranger | Rangers' guild island (~80/233) | 10–15 | 800 | 450 | 90 | White + Grey | 14 | 2 | 4 | 14 | 6 levels |
| Monk | Temple of Mork (~177/44) | 15–20 | 900 | 500 | 80 | Grey | 12 | 4 | 8 | 10 | 5 levels |
| White mage | White Wizards' tower (~278/167) | 8–18 | 700 | 400 | 70 | White | 8 | 10 | 15 | 12 | 10 levels |
| Grey mage | Grey Wizards' tower (~89/138) | 8–20 | 750 | 450 | 70 | Grey | 8 | 12 | 20 | 12 | 10 levels |
| Black mage | Black Tower (~265/306) | always | 1,200 | 650 | 75 | Black | 8 | 8 | 10 | 12 | 10 levels |

Notes on the table (from the game's class data and the Atari ST code):

- **Gains on level-up:**
  - Hit points rise by the class value plus **Constitution ÷ 10**.
  - Spell points rise by the class value plus **Intelligence ÷ 20**.
  - Spell-learning points (SLP) rise by the class value plus **Intelligence ÷ 20**.
- **Attacks per round** = 1 + (level − 1) ÷ the "extra attack" figure. A warrior gets a second attack at level 5.
- **Skill points.** Each level gives you that many points to spend on skills, up to the class's skill maximums (section 4.1).
- **Level cap.** The maximum level is **50**.

**Experience needed.** Reaching level *n* needs *base* × n(n+1)/2 experience. The base is:

| Class | Base |
|---|---|
| Warrior | 30 |
| Thief | 40 |
| Paladin | 50 |
| White and Grey mage | 70 |
| Black mage | 75 |
| Monk | 80 |
| Ranger | 90 |

For example, a warrior needs 30 for level 1, 90 for level 2, 180 for level 3, 300 for level 4 and 1,650 for level 10. The tables for Ranger, Monk and the three mages break at very high levels; see section 9.2.

### Companions you can recruit

| Name | Race / class (level) | Where | How |
|---|---|---|---|
| **Spike** | Dog (animal, L4) | Your family house, in the kitchen | Learn the Animal tongue (Sunny, §5.1). Then *feed* him one ration and ask him to join. |
| **Silk** | Human, no class (wants to be a Thief) | Dancing Dragon tavern, Twinlake | Ask to join. |
| **Torg** | Half-orc Warrior (L2) | Old Villa (Jonathan's house), kitchen | Ask about ORCS, then ask to join. |
| **Gryban** | Human, no class (dreams of being a Paladin; can't afford the fee) | The Jewel guesthouse, Crystal | Ask to join. |
| **Trasric** | Half-elf Black mage (L3) | The Jewel, Crystal (poses as a grain merchant) | Ask about BLACKWIZA, then ask to join (75 % chance). |
| **Melchior** | Human Monk (L4) | Village of Snakesign | Ask to join. |
| **Satine** | Human Grey mage (L5) | Grey Wizards' guild | Talk to **Shandra** in Twinlake first; she won't join before that. |
| **Crag** | Gnome White mage (L6) | White Wizards' guild | Talk to him once, then ask to join. |
| **Boldin** | Halfling Thief (L5) | Entrance hall of Dragon Keep | Ask to join. |
| **Drobanir** | Dwarf Warrior (L6) | Guesthouse of Gemstone | Ask to join. |
| **Sheba** | Human Ranger (L7) | Ships End, inside the whirlpool cave | Ask to join (95 % chance). |
| **Shir'kar** | Cat (animal, L20) | Mera's house (the herb woman) | Ask Mera about the BROOM; after that the cat will join. |

There are more willing companions than free slots, so expect to swap people. Companions who leave go back to where you found them, and their "done" dialogue lets them rejoin.

### Suggested party

- **Hero:** Warrior, as Thalion recommends.
- **Silk:** Thief, joined at the hidden guild.
- **One white-magic healer:** Crag, or a Paladin.
- **One black mage for damage:** Trasric.
- **One grey mage for utility:** Satine. Grey magic gives Light, Armour Protection, Weapons Power, Anti-Magic, Clairvoyance and Levitation.
- **One more fighter:** Torg, Drobanir or Sheba.
- **The animals:** Spike is useful early. Shir'kar, at level 20 with 200 HP, is one of the strongest fighters in the game.

### Your first hours (Twinlake)

1. Read the grave and the statues in the graveyard. Take the **torches** from the barrel in the south-east.
2. Go into town. Your **family house** is reached with the house-door key you start with:
   - Take the tiny key from the chest.
   - Open your father's room with it. You find chainmail, a buckler, boots, a short sword, potions and arrows.
   - Your own room has torches, clothes and arrows.
   - **Keep the Magic Picture** on the wall. Don't sell it; Power Play's tip was "use it, don't sell it".
3. **Lord Chancellor Karwain** in the castle: ask about QUEST, SEWERS and KEY. He gives you the **sewer key** and offers 600 gold for the head of whoever is behind the trouble.
4. **Dancing Dragon tavern:**
   - Take Silk into the party.
   - Breth the landlord offers 100 gold for a bottle of his best wine; it is in the cellar with a slime.
   - Oldamiel the cook will trade a **crystal ball** for his lost ring.
5. Clear the **sewers** (the entrance is by the cemetery in the north-west) and kill the **Rat King**. You get **Felix the cat**, the Rat King's head, and from the drain the **Old Ring** and a **Clock**. Collect the rewards.
6. **Shandra**, the town wizard, is at home from about 20:00 to 11:00. His house is opposite the castle. He gives you the history book, the **laboratory key** and his map. Meeting him also has a hidden benefit (§9.2).
7. Join the Warriors' guild once you have the gold and 30+ EXP.

---

## 3. Controls

The original reference card is not reproduced here. This section describes what the game's control panel does, taken from the game code and from 1992 reviews.

### The control panel

The 3 × 3 icon panel at the bottom right always matches the **numeric keypad**: 7-8-9 is the top row, 4-5-6 the middle and 1-2-3 the bottom. Clicking the **right mouse button** switches the panel between movement icons and action icons.

**2D maps (overworld, houses):**

| | | |
|---|---|---|
| 7 – walk NW | 8 – walk N | 9 – walk NE |
| 4 – walk W | 5 – wait (time passes) | 6 – walk E |
| 1 – walk SW | 2 – walk S | 3 – walk SE |

**3D maps (towns, dungeons):**

| | | |
|---|---|---|
| 7 – turn left | 8 – forward | 9 – turn right |
| 4 – step left | 5 – wait | 6 – step right |
| 1 – about-turn (left) | 2 – back | 3 – about-turn (right) |

**Action panel** (after a right-click):

| | | |
|---|---|---|
| 7 – **Eye**: look at or examine | 8 – **Ear**: listen | 9 – **Mouth**: talk |
| 4 – **Transport**: get on or off a horse, raft, ship, disc or eagle | 5 – **Magic**: cast a spell | 6 – **Camp** |
| 1 – **Automap** (3D maps only) | 2 – (unused) | 3 – **Options** (save, load, music, quit) |

- **Disabled icons.** The Eye is disabled while the active character is blind. Magic is disabled if the active character has no magic school. Camp only works where the map allows resting, and not while swimming.
- **Overweight.** If any party member is carrying too much, the movement icons are disabled and the party cannot move. Check weights before leaving a shop.
- **Mouse movement.** You can also click in the view window to walk in that direction.
- **Character screen.** Right-click a portrait to open that character's sheet, inventory and equipment.
- **Listen (Ear)** tells you roughly how many yards away something is and in which direction.

### Conversation

- Start with **HELLO**. New topics join your word list automatically, and you can also type a word.
- Besides asking about words you can **show** or **give** items, **pay** gold, give food, and ask people to **join**.
- Riddle mouths (stone heads) work the same way: say the word.

### Camp panel

From the camp panel you can **cast spells**, **learn a spell** from a scroll (it costs spell-learning points), **rest** (8 hours) or leave the camp.

---

## 4. How the game works

### 4.1 Attributes and skills

| Attribute | What it does (where known) |
|---|---|
| Strength | Carrying capacity; fighting. |
| Intelligence | Adds INT ÷ 20 to spell points and spell-learning points at each level. |
| Dexterity | Fighting ability. |
| Speed | Order of action in combat. |
| Constitution | Adds CON ÷ 10 hit points at each level. |
| Charisma | Raises the price merchants pay you (§4.7). |
| Luck | Used for chance rolls; the **party's average Luck** decides whether Shandra rescues a wiped-out party (§9.2). |
| Anti-magic | Resistance to hostile magic. |
| Age | Characters die when they pass their race's maximum age. |

**The ten skills:** Attack, Parry, Swim, Listen, Find Traps, Disarm Traps, Pick Locks, Search, Read Magic Scrolls, Use Magic.

Skill maximums by class (current skill can be trained up to these):

| Class | ATK | PAR | SWI | LIS | F-T | D-T | P-L | SEA | RMS | U-M |
|---|---|---|---|---|---|---|---|---|---|---|
| (no class) | 20 | 20 | 95 | 5 | 0 | 0 | 0 | 5 | 0 | 0 |
| Warrior | 95 | 80 | 95 | 50 | 20 | 10 | 15 | 20 | 0 | 0 |
| Paladin | 80 | 95 | 95 | 50 | 30 | 10 | 0 | 10 | 70 | 50 |
| Ranger | 70 | 70 | 95 | 80 | 40 | 40 | 40 | 30 | 30 | 30 |
| Thief | 50 | 50 | 95 | 95 | 95 | 95 | 95 | 95 | 0 | 0 |
| Monk | 60 | 60 | 95 | 60 | 40 | 30 | 35 | 70 | 50 | 60 |
| White mage | 20 | 20 | 95 | 20 | 15 | 15 | 0 | 50 | 95 | 95 |
| Grey mage | 30 | 30 | 95 | 20 | 10 | 10 | 0 | 50 | 95 | 95 |
| Black mage | 40 | 40 | 95 | 20 | 5 | 5 | 0 | 50 | 95 | 95 |

The table shows that only a **Thief** can really pick locks; a Monk or Ranger can at best get to 35–40. Bring a Thief, or a stock of picklocks.

### 4.2 Locks, traps and hidden things

- **Locks.** Each lock or chest has a difficulty. The game subtracts it from the active character's Pick Locks skill and rolls against the remainder.
  - Locks rated 100 can't be picked at all. They need their own key, or for some doors a tool such as a crowbar or pickaxe.
  - A **picklock** item opens any lock below 100, but it can snap.
- **Traps.** There are seven trap types:

  | Trap | Who it hits | Effect |
  |---|---|---|
  | Explosion | Everyone | Damage |
  | Poison darts | The active character | Poison |
  | Green gas | Everyone | Poison |
  | Blinding flash | Everyone | Blindness |
  | Blue gas | Everyone | Paralysis |
  | Basilisk eye | The active character | Turns them to stone |
  | Spores | The active character | Disease |

  Use **Find Traps** and **Disarm Traps** before you open a trapped chest.
- **Hidden chests and illusory walls.** Some chests only appear if the active character passes a **Search** check. Many walls in the game are illusions; *examine* suspicious walls with the Eye.

### 4.3 Magic

- **Schools.** There are three schools you can learn: **White** (healing and curing, plus a few attacks), **Grey** (utility and buffs) and **Black** (elemental attacks in four elements: fire, water, earth, wind).
- **Who learns what.**
  - Paladins learn white magic.
  - Rangers learn white and grey.
  - Monks learn grey.
  - Each mage class learns its own colour.
- **Spell scrolls.** Learning a spell from a scroll at camp costs spell-learning points (SLP). SLP spent are gone for good. A Gemstone wizard warns: *"Any spell learning points you use up are not replaced, … consider very carefully which spells you wish to learn."* The full spell list with costs is in §7.2.
- **Skills.** *Read Magic Scrolls* is used for scrolls and *Use Magic* for casting.
- **Charged items.** Many magic items cast a spell a limited number of times and crumble to dust when their charges run out. A Twinlake wizard warns about exactly this.
- **Special spells** belong to items and monsters only: Mapshow, Banish Demon, Eagle Call, Music, Pick Lock, Spellpoints 1/2, Youth, and so on.

### 4.4 Combat

- **Layout.** Combat takes place on a 6 × 5 grid. Monsters stand in the top three rows and your party in the bottom two. Put fighters in front and casters behind.
- **Fleeing.** You are asked *"Do you want to attack or flee?"* when you meet monsters.
- **Rounds.** Each round you give orders to every character, then the round plays out. Speed decides who acts first.
- **Monster morale.** Monsters flee when enough of their side has fallen.
- **Elements.** Monsters can be immune or vulnerable to particular elements; vulnerable means double damage. Some examples from the monster data:
  - Bralkur is immune to fire, water and wind but vulnerable to **earth**.
  - The Dragon and Sansri are immune to fire and vulnerable to earth.
  - Slimes and the Shadow are vulnerable to **fire**.
  - Marmion is immune to all four elements. Use weapons, **Magic Arrows** or **Desintegration** against him.
- **Monster spells.** Many monsters cast spells that inflict conditions. **Anti-Magic** spells and Anti-magic equipment are your protection.

### 4.5 Conditions and healing

| Condition | Effect | Cure |
|---|---|---|
| Poisoned | Loses 1–5 HP every hour. | Neutralise Poison, Dolden herb, antidote potion, healer |
| Diseased | Each day loses 1 point from a random attribute, and the loss stays. A Gemstone ranger: *"cure it within a day."* | Heal Sickness, packet of herbs, potion, healer |
| Aging | Ages one year **every time you rest**; dies at the race's maximum age. | Rejuvenation, Redplant, healer |
| Stunned, asleep, panicked, irritated, blind, mad | Can't act, or can't use magic. Irritation blocks spellcasting. | Matching spell or herb, healer |
| Petrified, dead, ash, dust | Out of the game. | Healers, or Reincarnation / Conversion of Ashes / Conversion of Dust |

See §7.4 for every healer's prices. Among the healers:

- Snakesign is cheapest for most ailments but only opens 1–7 at night.
- The **Temple of Sobek** in Ships End is by far the cheapest for raising the dead: 100 for death, 250 for ash, 500 for dust.

### 4.6 Time, food and rest

- **The clock.** Each step takes 5 minutes; a day has 288 steps. According to the Atari code, the clock also runs while you stand still.
- **Opening hours.** Shops, guilds and libraries keep opening hours; use the wait icon to pass time.
- **Camping** advances time **8 hours**. Each character who has at least one ration eats **one** and regains **10 % of maximum HP and SP**. A character with no food regains nothing.
  - Food is only used when you camp; you don't starve while walking.
  - Aging characters get a year older every time you camp.
- **Inns** restore HP and SP fully, with meals included.

### 4.7 Money and trade

- **Selling.** A merchant pays **one third of the item's list price plus (the active character's Charisma ÷ 10) per cent of the list price**. A character with 60 Charisma therefore gets about 39 % of the list price. Make your most charming character active before selling.
- **Limited stock.** Merchants have **limited stock** for many goods. Torches, arrows, sling stones, herbs and potions are unlimited.
- **Gems.** The jewel trader **Bothor** in Illien pays **700 gold per gem** and also gives 25 EXP. That is more than a merchant pays, and gems turn up by the dozen in the late game. Drollnur's in Gemstone *sells* gems for 1,500, so never buy them.
- **Never sell a piece of the Amberstar.** Each has a list price of 6,500, and you need all thirteen.

### 4.8 Travel

| Method | Where | Price | Notes |
|---|---|---|---|
| Walking | — | free | |
| Horses | Twinlake stables (6–22h) | **250 per party member** (animals don't count) | Waiting at the edge of town. |
| Raft | Twinlake (10–18h) | 600 | |
| Free rafts | Three rafts are already placed in the world at the start: near the Rangers' guild (~96/242), in the south-east (~314/321), and **Pelanis's raft** on the river north-west of Illien (~118/101), which he offers for the Dragon Keep trip. | free | |
| Free ship | An old ship lies at the quay on the **Windgate island** (~115/324): *"sound enough for short journeys."* | free | |
| Ship | Captain Carlos's shipyard, Crystal (9–20h) | 5,000 | Waits at the quay. |
| Boat | Shipyard of the Far Isles (~43/54, always open) | 2,500 | |
| Magic disc | Tomb of the Pharaoh | — | Jonathan's diary: good over desert, meadows and rivers, but not usable in forests or at sea. |
| Giant eagle | **Flute** from Pelanis in Illien, your reward for the dragon's egg | — | *"It will fly you wherever you wish."* The flute's charges appear to be unlimited. |
| Windgates | Needs a **Wind Necklace** (Temple of Sansri, or dropped by Manyeye) | — | White gates all over Lyramion connect through a hub on the Windgate island. Without the necklace you feel only a draught. |

### 4.9 Languages

Lyramion has seven languages: Human, Elf, Dwarf, Gnome, Halfling, Orc and Animal. A conversation works if anyone in the party speaks the other person's language.

- **Sunny** in Twinlake teaches the **Animal** tongue to the active character as a reward for Felix.
- **Thaer**, the teacher at the Illien guesthouse, teaches **Elvish** for 1,000 gold.
- Otherwise rely on your companions. Shandra speaks six languages but won't join you.

---

## 5. Walkthrough

> Full spoilers from here on. Coordinates are approximate world X/Y values (about ±1 square) worked out from the game data. Where a character in the game gives coordinates, the game's own numbers are quoted.

### Overview — where the 13 pieces are

| # | Piece | How you get it |
|---|---|---|
| 1 | Firlas (Crystal) | Give him his **Bone**, which Spike the dog carries. |
| 2 | Hidden keyhole in Crystal | Orlando's **Old Key**, your reward for his wine goblet. |
| 3 | Lord Drebin's cellar (Crystal) | Free Drebin from the Water Demon's cage; the reward chest. |
| 4 | Frog Pond | Dig on the island, as Mera tells you after you return her broom. |
| 5 | Old Ranger Guild (Five Sisters islands) | Annorel's **Staff of Opening**; the chest on the cellar's second level. |
| 6 | Dragon Keep | The dragon's nest. |
| 7 | Lost Island | Jonathan's hut, reached through the Old Villa's blue light. **Leave only with Jonathan's key.** |
| 8 | Tomb of the Pharaoh | The jewel chest in the grave. |
| 9 | Temple of Sansri | The throne room. The same chest holds the **Document**. |
| 10 | Donner | Give him the **Dwarf Crown** from the old dwarf mine. |
| 11 | Realm of Manyeye | Atacar's pirate treasure chest. |
| 12 | Castle of Manyeye | The tower, after Manyeye. |
| 13 | Kelvin (Illien) | Give him his **Harp** from the Tower of Riddles. |

Firlas's prophecy gives the destination: *"…hurry to the clearing where the many rivers wind; the altar is in the Forest of Unity."* The altar is at about **48/329**.

---

### 5.1 Twinlake

**Graveyard (start)**
- Your parents' grave, the statue of **Bala** and **Sir Marillion's** grave are here.
- A barrel holds three torches.
- **Marillion's tomb** is a small building in the graveyard, with healing and magic fountains that fully restore HP and SP. Two people appear there:
  - **Gwendolyn** comes around midday (roughly 9:00–14:00).
  - **Marillion's ghost** appears around midnight (about 23:00–01:00).
- Ask the ghost about **GWENDOLYN**. He gives you **Marillion's key**, which opens the tomb chest: the **Knight's Armour** and the **Holy Sword**, plus gold.
  - Both items are Paladin-only. The Holy Sword does 20 damage, gives +5 STR and casts Holy Word ×10.
  - Marillion sends you to the Paladins' guild in Crystal.
- Ask Gwendolyn about MARILLION and the ROSE: she needs the **Rose of Sadness** (§5.5).

**Your family house** (house-door key)
- Tiny key, robe, the Magic Picture, and your father's and your own chests (see §2).
- **Spike** the dog is in the kitchen.

**Lord Chancellor Karwain** (castle; audiences at any time)
- Ask QUEST, SEWERS and KEY. You can ask for the sewer key as often as you like.
- Bring him the **Ratking head** for **600 gold and 100 EXP**.
- Afterwards he sends you to Shandra.

**The sewers** (entrance by the cemetery, north-west)
- Giant rats, the bodies of Karwain's two soldiers, and loot:
  - leather armour, boots, a **war axe**, **3 picklocks**, a short bow and arrows;
  - in the drain: an **iron ring**, a gold brooch (cursed, STR+5), the **Old Ring** and a **Clock**.
- The **Rat King** (with three rats) sits behind the altar with Felix tied to it. Killing him gives you **Felix** and the **Ratking head**.

**Sunny** (in the streets)
- Ask about FELIX. Give her Felix and she teaches the active character the **Animal tongue** (+50 EXP).
- Afterwards she sells felt hats for 10 gold.

**Spike**
- With the Animal tongue, give him **one ration** (the *feed* option), then ask him to join.
- **Check his inventory.** His "old bone" is Firlas's lost **Bone of Wisdom**, which is worth a piece of the Amberstar (§5.3).

**Dancing Dragon tavern**
- **Silk** joins at once.
- **Cyriis the cat** speaks only Animal. After the Rat King is dead she reveals the **Thieves' guild**: north of the room with the cellar stairs there is a room with two chimneys, and the wall exactly between them is an illusion.
  - The guild mistress is the landlord's sister.
  - Joining costs 500.
- **Oldamiel** the cook: ask about CRYSTALBALL, YES and QUEST. Give him the **Old Ring** for the **Crystal Ball** (Mapshow, 80 charges) and 75 EXP.
- **Breth's wine cellar** (the door by the stairs):
  - Rats and the **Wineslime**.
  - In the cellar you find a crowbar and torches, empty flasks in the broken glass, and the **Old Winebottle** in a straw crate.
  - Give the bottle to Breth for **100 gold and 100 EXP**. He then tells you about his brother **Orlando** in Crystal.
- **Old Tunnel.** Behind a hidden passage and crowbar doors in the cellar, the **Old Tunnel** runs towards the Old Villa:
  - Chests with Healing scrolls, a picklock, a silver ring (Pick Locks +15) and an Ivory Necklace (CHA +20).
  - A door at the far end needs the **Tunnel Key** from Jonathan's laboratory.
- **Jonathan's son.** A friend of yours in the tavern is Jonathan's son. He tells you about his late father's **old villa**: follow the road north-east from Twinlake.

**Shandra** (house opposite the castle; at home from about 20:00 to 11:00, away fishing during the day)
- Saying HELLO gets you his book (the history of Tarbos), the **laboratory key** and permission to take the **Map of Lyramion** from the dining-room wall.
- **His laboratory** (trapped door) has spell scrolls (Light 1, Armour Protection 1, Weapons Power 1, Magic Compass), four potions and armour.
- **Hidden effect.** Meeting Shandra also switches on his rescue (§9.2), and Satine will now join you.
- **Potions.** Later, ask about POTIONS: for each **empty flask** you give him, he returns a strong healing potion.

**Shops and services**

| Place | Hours | What |
|---|---|---|
| Merchant | 9–17 | Basic weapons and armour; also sells **Bernstein** (amber), needed later in the Swampstation |
| Idla food | 8–18 | 15 gold per ration |
| Sage | 12–16 | Identifies items, 250 |
| Brother Hieronymus, healer | always | |
| Stables | 6–22 | Horses |
| Rafts | 10–18 | |
| Warriors' guild | always | |
| Guesthouse (Dancing Dragon) | always | 25 |

---

### 5.2 The Old Villa — Jonathan Burgand's house (~231/196, north-east of Twinlake)

- **Outside.** Hill orcs roam the grounds. The **Villa key** is hidden *among the branches* of a tree south-west of the house (~223/199).
  - **Careful:** the ground around the villa is full of **trapdoors** that drop you into the cellar.
- **Ground floor:**
  - **Torg**, a half-orc washing dishes for the orcs, will join you.
  - Goblins play cards.
  - A locked, trapped chest holds stolen loot: the **Firebasher** (warrior weapon, Fireball ×20), a whip, a horn helmet, scrolls and potions.
- **Cellar level 1:**
  - The orc gang of chief **Molok** is here: hill orcs and mountain orcs.
  - Crowbar doors, and a sealed corridor ("warrior Olgur disappeared").
  - **A radiant blue light** teleports you to the **Lost Island**. **Don't step into it yet** (see below).
- **Cellar level 2:**
  - A hall of spinners and teleporters.
  - A **stone head** asks the master's name: answer **JONATHAN**. It opens the door to his **laboratory**.
- **The laboratory:**
  - **Compass**, scrolls (including Levitation and Healing 2–3), potions and diary pages.
  - The **Tunnel Key** and the **Signet Ring**, which belongs to Lord Drebin of Crystal.
  - The **Mountain Crystal**.
  - A glass globe showing an island.
- **The Lost Island trap.** Jonathan's diary explains that he built a world inside the globe and that a dragon stole his bag with *"the key to the exit from the world globe."* If you step into the blue light without **Jonathan's Key** you land on the Lost Island, and walking off its edge just teleports you back to the middle. With a single save slot this can end your game.
  - Get Jonathan's Key from the **dragon's nest** in Dragon Keep (§5.8) first.
  - Then go through the light, open the locked hut door with the key, and take the chest. It holds a **piece of the Amberstar**, five potions, scrolls and gold.
  - Leave through the hut's back room, which brings you to the laboratory.

---

### 5.3 Crystal (~233/119, north-east of Twinlake)

**Orlando's wine thieves** (piece #2)
- Ask Breth's brother **Orlando** (in the courtyard behind The Jewel) about his PROBLEM.
- In his wine store, drunk goblins and an orc are gathered around a barrel. A locked, trapped chest there holds his **Wine Goblet** and three empty flasks.
- A corner with no barrel hides a block of stone. **Use the crowbar** on it to open the thieves' **secret tunnel**, full of goblins rolling barrels. It leads out to a sea cave east of the town (~266/131).
- Give him the goblet for the **Old Key** and 150 EXP.
- The key fits a **rusty keyhole in a wall in Crystal**. The chest behind it holds a **piece of the Amberstar** and gold.

**Firlas** (piece #1)
- A bone-reader in a back room. Show and give him the **Bone** from Spike's inventory: **piece** and 100 EXP.
- He also reads your future and points you to the **Forest of Unity** altar.

**The Jewel guesthouse**
- 30 gold a night.
- **Gryban** (would-be paladin) and **Trasric** (black mage) can join.
- **Thonion** (ask about PICTURES and ARTEFACT) studies the windgates and will **pay 5,000 gold and 1,000 EXP for a Wind Necklace**.
- **Olfin** the gnome loves plants. Ask about PLANTS, FLOWER and LEGENDS; he learns of JASMIN and offers everything he owns for the **Rose of Sadness**: 5,000 gold and 300 EXP.
- **Olfin's flowerpots** hide the **Sphere of Opening**, which you need for the Black Tower (§5.12). Trasric tells you this.
- A hollow tree in the garden holds a bag of gold and a parchment.
- The old man in the garden mentions **Kelvin the bard** (§5.17).

**Lord Drebin** (piece #3)
- Drebin vanished during a demonic experiment. His wife says the cellar door only opens with the **seal of his signet ring**; you found the ring in Jonathan's laboratory.
- **Remember the four portraits in the hall**:
  - Calwell, the proud white-bearded man;
  - Leonore, the beauty with blue eyes;
  - Maltor, red-haired, with an eyepatch;
  - Fenora, the sad woman.
- In the cellar, riddle mouths ask for:
  - "the pirate" → **MALTOR**
  - "the blue pearl" → **LEONORE**
  - "the mourner" → **FENORA**
  - "the rooster" → **CALWELL**
- **The Water Demon** sits in a huge tank with ectoplasms and bloodstingers. It is vulnerable to fire, water and wind, and immune to earth. It carries the **Cage Key**.
- Free Drebin. His reward chest holds:
  - a **piece of the Amberstar** and gold;
  - **Icebitter** (20 damage, Ice Ball ×25);
  - the **Staff of Might** (mages, X-Ray ×25);
  - the **Griddle of Thieves** (thief armour, DEX +10);
  - a two-handed sword, a crossbow, a clock and an iron ring.
- Two **blue mushrooms** grow at the edge of a hole in the cellar (see Mera, §5.4).

**Other places**
- **Paladins' guild:** 1,000 to join, 600 per level. Its library (10–20h) sells white scrolls.
- **Merchant of Crystal** (always open). He gets nervous about his back door. Behind it, a locked and trapped chest holds a parchment and another holds gold and goods. The merchant begs you to take the gold and promises not to call the guards.
- **Temple of Bala** (healer).
- **Ewer food:** 12 gold, 7–17h.
- **Captain Carlos's shipyard:** ship for 5,000, 9–20h.
- **Captain Brix's ship** east of town is off limits.

---

### 5.4 Illien, the Grey Wizards and the west

**Grey Wizards' tower** (~89/138, island north-west of Twinlake)
- The riddle mouth asks for the founder's name: **LANDONIS**. The name is on a statue inside, but you can answer straight away and skip the maze.
- **Loot:**
  - a locked chest with four rods: **Staff of Resurrection** (Reincarnation ×8), **Staff of Direction** (Magic Compass ×50), **Wand of Fire** (Fireball ×25) and **Wand of Light**;
  - empty flasks, mushrooms and herbs;
  - the **Guild Key**.
- **The guild:**
  - 8–20h; join 750, level 450.
  - Library 10–20h.
  - **Satine** waits here and joins once you've met Shandra.

**Illien, the village of the elves** (~156/134). Most people speak **Elvish**.
- **Bothor** (Dwarvish) is a jewel trader: **700 gold per gem**.
  - Ask him about the AMBERSTAR (or show him a piece) to get **Bothor's letter** for his uncle **Donner** (§5.10).
  - Later, give him **Donner's letter** and he reveals the password of the old dwarf mine.
- **Samrais** points you to **Pelanis** (EYRIE, DRAGON).
- **Pelanis**, the fifth guardian of the eyrie, explains the **dragon** hunting the giant eagles. Bring him the **dragon's egg** for the **Flute** (Eagle Call) and 1,000 EXP. His raft is on the river to the north-west.
- **Guesthouse:**
  - 10 gold a night.
  - **Kelvin** the bard has lost his harp; ask about HARP.
  - **Thaer** teaches Elvish for 1,000.
- **Shops:**
  - **Lendis** herbs (8–18): Drelben 50, Dolden 100, Blueplant 150, Redplant 200, and a few mushrooms.
  - **Toleis** potions (9–22).
  - Merchant: bows, crossbows, ammunition.
  - Melanor's food: 10 gold.
  - **Temple of the Eagle** (healer).
- **The five guardian statues** give the guardians' names: Tillien, **Gelinda**, Solomon, Elathon, Pelanis. You will need *Gelinda* at Dragon Keep.

**Rangers' guild** (~80/233; Sheba gives "X: 081 Y: 233")
- Registration 10–15h; join 800, level 450. Library 19–22h.
- **Annorel**: ask about the AMBERSTAR or show her a piece. She tells you about the **old guild house on the Five Sisters islands** and gives you the **Staff of Opening** (§5.6).
- She also warns about the **witch on the Plain of Selidor**.

**Mera, the herb woman** (~139/265, south-east of the Rangers' guild)
- Her furniture talks. Ask about the BROOM:
  - the sprites stole it;
  - say her name to the stone head in her garden: **MERA**;
  - you may take her cat, **Shir'kar**.
- **The Sprite Caves** behind the stone head are a maze of spinners, illusory walls, invisible walls and fake rubble.
  - The sprites finally flee and taunt you with the word **ETIRPS**. Reverse it and tell the riddle mouth **SPRITE**.
  - The chest behind it holds the **Broom**, scrolls and potions.
  - Gems and three mushrooms are scattered in the caves. The **Labyrinth Key** opens a side passage.
- Give Mera the broom (+500 EXP). She tells you to dig *"under the large rocks on the island"* of the **Frog Pond**: **piece #4** (~120–127/272–279).
- **Mushrooms.** Mera will take mushrooms at any time, before or after the broom:

  | Mushroom | Price at Lendis | Effect on the active character |
  |---|---|---|
  | Blue mushroom | 50 gold | +5 Strength |
  | Heartsblood mushroom | 25 gold | +5 Speed |

  See §9.2 for how far this goes.
- **The frogs** in the pond are travellers Mera transformed; one used to be a dwarf on his way to Gemstone.

---

### 5.5 The Rose of Sadness (Desert of Sighs, north-east of Crystal)

- **Halls of Peace** (~314/75):
  - The riddle mouth asks for "the most beloved flower": **JASMIN**. Olfin teaches this word.
  - Planthulks guard the doors to the **Garden of Jasmin**.
- **The Garden:** thorny ground hurts the whole party. Collect the four blooms from their altars:
  - **Cloverleaf**
  - **Rose**
  - **Lily**
  - **Forget-me-not**
- **Temple of the Rose:** *"The rose is yours if you bring the four blooms of life."* Use each bloom on its symbol:
  - Cloverleaf for **luck**
  - Rose for **love**
  - Lily for **pain**
  - Forget-me-not for **memory**
- Then take the **Rose of Sadness** from the chest.
- **Choose who gets it.** There is only one rose:
  - **Gwendolyn** gives a **Teleport** scroll, **1,000 EXP**, and the story of the pact between Marmion and Bralkur. The **Document** that seals the pact is hidden behind Sansri's throne. She also tells you about the **three dead trees** on the south coast: cast the teleport between them to reach the snake island.
  - **Olfin** gives **5,000 gold** and 300 EXP.
  - Neither is needed to finish the game. Snakesign can also be reached by ship.

---

### 5.6 The Old Ranger Guild (Five Sisters islands, ~308/108, bay east of Crystal)

- Reach the island by ship or raft.
- Stand on the **grassy hill** (~309/106) and **use the Staff of Opening**; the cellar entrance appears.
- Fight the long-beaked bird things (bloodsuckers) at the nest.
- Small finds are scattered around, including a gem and a silver ring.
- A locked chest with torches holds the **Storage Key**.
- Another chest of old robes includes the **Robe of Nikademus** (mage armour, Use Magic +15, SP +15) and the cursed **Clothes of Moira**.
- **Level 2:**
  - Clear rubble with a **pickaxe**.
  - Open the store room with the Storage Key.
  - The trapped chest holds **seven gems and piece #5**.
  - A dead ranger's kit and dried herbs lie nearby.

---

### 5.7 The White Wizards' tower (~278/167, south-east of Crystal)

- The guild asks you to pass **five tests**: confusion, the eternal stairs, the hall of corpses, slight difference, and delusion.
- **Shortcut:** the riddle mouth at the start asks for the founder's name. Answer **KASIMIR** (from his statue) and *"the short path is clear."*
- Illusory skeletons and walls hide the way.
- **The guild:** 8–18h; join 700, level 400. Library 10–22h.
- **Crag** (gnome white mage) joins.

---

### 5.8 Dragon Keep (~101/78, volcanic island north-west of Illien)

- Take **Pelanis's raft** from the river north-west of Illien.
- **Boldin** the thief is stuck at the entrance and joins you.
- The riddle mouth asks the name of the second guardian: **GELINDA**.
- A statue shows Gelinda on his eagle. The next riddle mouth asks for the eagle's name: **LUGTHIR**. It points you to the **Eagle Key** in a locked, trapped chest.
- Firebirds roam the halls.
- **The Dragon** (450 HP, fire-immune, earth-vulnerable, casts fire spells) waits beside her golden egg in the Hall of Knights.
- **The nest holds:**
  - the **Dragon Egg**;
  - **piece #6**;
  - **Jonathan's Key** (now do the Lost Island, §5.2);
  - a **Brooch of Luck** (LUC +25);
  - four gems and gold.
- Give the egg to Pelanis for the **Flute**.

---

### 5.9 Lost Island (via the Old Villa)

See §5.2. With Jonathan's Key the island is safe. The hut holds **piece #7**.

---

### 5.10 Gemstone, Donner and the old dwarf mine

**Gemstone** (~128/365, far south-west)
- **Drannon's food** (10 gold).
- **Torbus's tools** (10–17): crowbar 150, **pickaxe 300**, spade 250, rope 100.
- **Thelloc's weapons and armour** (8–18). This is the best general shop: Scimitar 10,000 (25 damage), Mithril Mail 7,500, Platemail, Shield of Parry and more.
- **Drollnur's jewels** (10–16).
- **Guesthouse** (15 gold): **Drobanir** joins. Andamael says Bothor has gone to Illien and **Donner** works in his mine north-west of town, across the river.

**Donner's mine** (~89/359)
- A collapsed passage in the mine needs a **pickaxe**. Donner's house lies inside the mine; a chest there holds a rope and another pickaxe.
- A dead adventurer's kit lies here, including a longbow and three picklocks.
- **Donner** speaks only **Dwarvish**:
  - give him Bothor's letter and he replies with **Donner's letter**;
  - give him the **Dwarf Crown** for **piece #10**.
- Take Donner's letter back to Bothor in Illien. Bothor tells you the trick: **say the name of the mine backwards**.

**The old dwarf mine** (~259/225, east of Twinlake)
- The sign in runes reads **DORAS MINE**, so tell the riddle mouth **SAROD**.
- **Level 1:** trapdoors. A **Shadow** (400 HP, fire-vulnerable) drops from the ceiling in one room.
- **Level 2:**
  - the **Mine Key**;
  - gold and two gems;
  - a **Mithril Mail** chest;
  - the locked **Dwarf Crown**, with a piece of the Amberstar set in it. You can't prise it out, so take the whole crown to Donner.
- **Level 3:** a pickaxe passage and mushrooms among the bones.
- Cave spiders, cave rats and a cave troll live down here.

---

### 5.11 Snakesign and the Temple of Sansri (south coast island; village ~216/345, temple ~198/357)

**Snakesign**
- **Melchior** the monk joins you. He gives the Monks' guild coordinates **X 177, Y 044** and teaches MORK.
- **Shi'ra**, an old priestess:
  - Sansri drove the priestesses out and sealed the temple;
  - **"In the middle of the night the entrance to the temple opens"** for her messenger snakes.
- A pale young man warns about **snake symbols on the floor that hurt men but not women**. The game data confirm that these damage traps hit **male characters only**.
- **Services:**
  - healer, 1–7h, cheapest for most cures;
  - **Sage**, 13–15h, identifies for only 100;
  - Sulp food, 5 gold, the cheapest;
  - merchant, which sells the **Packet of Herbs** Atacar wants (§5.16).
- **Tower Inn:** 15 gold a night.

**The temple**
- **Entrance hall:**
  - A statue of a petrified priestess tells you to *"find the eight signs and join them in the right way."*
  - In the entrance, the left tower and the right tower, statues answer the word **SIGN** with one letter each: P, T, E, E, N, S, R, S.
  - The deepest riddle mouth asks for **the word**: **SERPENTS**.
- **The left tower** holds a corpse with metal armour, a morning star and the **Snake Ring** (DEX +10).
- **The sanctum:**
  - Clear rubble with a pickaxe to find a dead winged serpent with the **Gold Key**. It is a hidden find, so the active character needs Search.
  - The key opens the **golden door**, which is trapped for up to 35 damage.
  - A petrified-wood chest holds the **Brooch of Waterwalk** (Swim +95), the **Globe of Harachte** (Light 3 ×100), and a **cursed** "Bi-handed sword" (STR +25 but 0 damage; leave it).
  - **Two patches of glowing moss** give the whole party +1 to +10 **Strength** and +1 to +10 **Intelligence**, once each.
- **The throne room** offers two ways forward:
  - Fight Sansri and her winged snakes. She has 200 HP, is immune to fire and vulnerable to earth, and casts petrify and panic. She yields when beaten.
  - Or **use the Snake Ring on the jewelled snake design** in the floor. It opens a secret corridor, and Sansri *"you really do seem to know everything"* hands over her piece and the pact.
- **Throne-room chests:**
  - **piece #9** and the **Document**, the pact between Marmion and Bralkur;
  - the **Wind Necklace**;
  - **Sansri's Whip** (20 damage) and **Sansri's Collar** (CHA +15), both usable only by women.
- A teleporter takes you back outside, near the signpost on the south coast.
- **Keep the Document.** It casts **Banish Demon** in battle and is the key to beating **Bralkur**: *"Bralkur can only stay in Lyramion as long as the document exists"* and it *"can only be destroyed while Bralkur is watching."*

---

### 5.12 The Black Tower (~265/306, valley in the south-east; Trasric gives "X: 265 Y: 306")

- **Getting there.** The valley is ringed by the Bollgar mountains. Arrive by **ship**, or use the **windgate** just south-east of it (~279/315) if you have the Wind Necklace.
- **Opening the way.** An altar near the tower has a round hole: **use the Sphere of Opening** from Olfin's flowerpot.
- **Inside:**
  - a teleporter maze and skeleton guards;
  - loot: Fireball, Ice Ball and Storm scrolls, a steel helmet, a gold **trident** and picklocks.
- The riddle mouth wants the guild founder: **NICADEMUS** (from his statue on level 2). The answer opens the short route.
- **The guild:**
  - always open; join 1,200, level 650;
  - Luminor, the fire ghost, keeps it warm;
  - the library (10–22h) sells strong black scrolls;
  - a barrel holds three **blue mushrooms**.

---

### 5.13 The Tomb of the Pharaoh (~288/269, great desert in the south-east)

- **Entrance:** the riddle mouth asks whom you wish to serve: **RELANUKH**.
  - Watch out for the falling ceiling trap.
  - Wall drawings show the pharaoh riding a magic disc.
- **The Shrines:**
  - A tool box holds a **pickaxe**, a **spade** and **rope**.
  - The **Sun Key** sits behind a sign reading *"Do not disturb the guardian of the key"*. It opens the iron-sun door.
  - **Red circles** on the floor teleport you to six god rooms, each announced by a voice: NUT, GEB, HARACHTE, BALA, GALA, SOBEK.
- **The God Rooms:** each riddle mouth asks *"In whose name do you demand entry?"*; answer with that god's name. Beat the skeleton and mummy guards to win the god's gift:

  | God | Gift | Stats |
  |---|---|---|
  | Nut | Robe of Nut | Mage robe, HP +10 |
  | Geb | Armour of Geb | Warrior/Paladin, STR +15 |
  | Harachte | Staff of Harachte | Monk, Fire Storm ×6 |
  | Bala | Necklace of Bala | Anti-magic +10 |
  | Gala | Brooch of Gala | Reincarnation ×5 |
  | Sobek | Longbow of Sobek | 20 damage, Attack +10 |

- **Back in the Shrines:** a voice demands *"show me the present from …"* at six barriers. Use each gift on its barrier to clear the path to the grave.
- **The Grave:**
  - secret passages (examine the walls);
  - chests of scrolls, potions, weapons, armour and gold;
  - a sign warns not to disturb **Relanukh**, who rises with skeletons and mummies; he is fire-immune and earth-vulnerable;
  - the **jewel chest** holds a **Diamond, an Emerald, three Rubies and piece #8**.
- **Three doors** (*"only one leads to freedom"*). Two riddle mouths each close one deadly door:
  - *"What does everyone want to become but no-one wants to be?"* → **OLD**
  - *"Hole by hole — but it still holds!"* → **CHAIN**
- **The Magic Disc** lies in a trapped chest in the grave.
- Teleporting lights take you back to the desert, onto a rock near an oasis.

---

### 5.14 The Swampstation (optional; ~171/286, the Gral swamps south-west of Twinlake)

- **Guardhouse:** a half-blind old caretaker has forgotten the password. The chest holds torches, a **Topaz** and a **crowbar**.
- **Channels:**
  - The password is **WATER**. It is written at the bottom of one of Jonathan's diary pages.
  - Swamp rats and the collapsing tunnel are the dangers.
  - A **pickaxe** and a **spade** clear blocked doors.
- **Eight coloured sockets.** Put the matching stone in each:

  | Socket colour | Stone |
  |---|---|
  | Yellow | Bernstein (amber; 1,500 at the Twinlake merchant) |
  | Blue | Topaz |
  | Brown | Earth Stone |
  | Multicoloured | Rainbow Stone |
  | Red | Ruby |
  | White | Diamond |
  | Green | Emerald |
  | Light blue | Mountain Crystal (Jonathan's laboratory) |

  Each stone opens a wall. Separately, a row of **iron wheels** in the channels flushes rubble out of the southern corridors when turned.
- **Rewards:**
  - the **Map Locator**, on the skeleton of the drain-builders' captain; it shows your position anywhere in Lyramion;
  - a **Rune Translation** found in a floating flask;
  - the Earth and Rainbow stones.

---

### 5.15 The Temple of Mork (~177/44, island in the marshes north of Godsbane)

- The stone face asks in whose name you demand entry: **MORK**.
- **Baltar**, head of the temple:
  - ask QUEST or AMBERSTAR: he sends you to **Bothor** and to **Annorel**;
  - ask DOCUMENT and MELGRIM: Melgrim, one of the thirteen wizards, vanished into a huge cave whose only entrance is **the whirlpool to the north-west**; *"Beware of Manyeye!"*
- **Melina** runs the library (13–20h). She identifies potions if you show them to her, and a box of seven potions in her private room is meant for you.
- **The Monks' guild:** 15–20h; join 900, level 500.

---

### 5.16 Into the whirlpool — Manyeye's realm (~145/11, north)

> **Before you go:** carry a **Wind Necklace**. The cave has no other way out: the whirlpool only throws you against the rocks, and the exit is the **windgate in Manyeye's tower**. Manyeye also drops a necklace, but don't count on winning that fight.

- **Getting in.** Sail into the whirlpool by ship. You arrive in a huge cave of wrecked ships.
  - The wrecks hurt you when their masts fall.
  - Krakens and octopi live in the water. The octopus has 999 HP; avoid it.
- **Ships End** (village):
  - **Sheba** joins and gives the Rangers' guild coordinates.
  - Inn 50 gold; food store; **Temple of Sobek**, the cheapest place to raise the dead.
  - In the trading post: the merchant, and **Atacar**, an old pirate with aching bones.
- **Atacar's treasure** (piece #11):
  - Show and give him a **Packet of Herbs** (Snakesign merchant, 250): +500 EXP.
  - He tells you where his **treasure map** is: in a tree next to his brother's grave, the one with fresh flowers, in the Ships End graveyard.
  - The treasure chest in a corner of the cave holds **piece #11**, the **Horn of Food** (Provide Food ×47), the **Orb of Magic**, the **Assassin's Blade** (thief, ATK +15, SPE +10), potions, picklocks and gold.
- **Castle of Manyeye:**
  - Enter by the bone pile. A door slams behind you and becomes a wall.
  - Statues speak one word each: *"THE ONLY WAY TO ESCAPE FROM MANYEYE IS TO MEET HIM. FIND THE SECRET DOORS."*
  - Heaps of armour, weapons, helmets and shields to loot: Mithril Mail, Platemail, the **Gold Helmet** (Anti-magic +15, Reincarnation ×10), the **Shield of Parry**, the **Dagger of Might** (mage weapon) and the cursed **Boots of Moira** (SPE +30). The statue's eyes are two gems.
  - Mutants and skull hunters guard the halls.
- **Level 2:**
  - **The girl in the cage** is a **Doppelgänger** (250 HP, six attacks). Use the **Cell Key** from the store room.
  - The **Master Key** is in a trapped chest.
  - **Melgrim's Diary**; healing herbs; a skull-goblet hall.
  - **The "Transformer room"** (sign: *"TRANSFORMER DEFECTIVE – PLEASE DO NOT USE"*): three lights affect the whole party once each:

    | Light | Effect |
    |---|---|
    | Left | +1 to +15 Dexterity |
    | **Middle** | **−1 to −20 Charisma** ("covered in scars and warts") |
    | Right | +1 to +15 Constitution |

- **The tower:**
  - a teleporter maze. Wall hints: *"If you find no way, then search where it is not possible"* and *"You will see at the centre, the centre, and next to it is the only true way to go."*
  - **Manyeye** himself: 350 HP and almost every black spell up to Bog. He carries the **Gate Key** and a **Wind Necklace**.
  - **Chests:** **piece #12 with ten gems**, three chests of high-level white, grey and black scrolls (including Teleport ×2, Mass Haste and Hurricane), twelve potions, rings and an ivory necklace.
  - **The windgate** takes you out to the hub island.

---

### 5.17 The Tower of Riddles (far south-east island; Saroth's house ~376/361, tower ~364/368)

- **Kelvin's story.** At the Illien guesthouse Kelvin explains that he lost his harp in a riddle bet to the Riddle Master.
- **Saroth's house:** the riddle mouth asks *"Who has sent you?"*: **KELVIN**. Saroth gives you the **Tower Key**.
- **Tower riddles:**

  | Floor | Riddle | Answer |
  |---|---|---|
  | Entrance | *"Everyone listens to it again and again, though it never says a word … in sleep you lie upon it."* | **EAR** |
  | 1st floor, two halves | *"It flew featherless into a tree leafless"* — who ate it? | **SUN** |
  | 1st floor, two halves | *"A woman came mouthless and ate the bird featherless"* — who was flying? | **SNOW** |
  | 2nd floor | *"What has no body but is still visible?"* | **SHADOW** |
  | 2nd floor | *"Neither air nor wind are as fast as I …"* | **THOUGHT** |
  | 3rd floor | *"Once white as snow, then green as clover, then red as blood."* | **CHERRY** |
  | 4th floor | *"It is the most beautiful bridge … because the waters hang over it."* | **RAINBOW** |

  - A blinding light on the 3rd floor sends you back to Saroth's house.
  - On the 4th floor only one of four staircases is right.
- **The spire:** the **Harp** is in a locked chest. *"If you are looking for the fast route, go into the light"* leads outside.
- **Saroth again:** show him the harp and answer his last riddle (*"You do it all the time; it is nothing but it is everything; the greatest riddle"*): **LIFE**. Then **use the harp at the tower entrance**. The chest holds the **Wand of Winds** (Storm ×50), the **Pipe of Levitation** and the **Sickle of Returning** (thrown weapon, 20 damage), plus gold.
- **Play the harp before you give it away.** It casts the special spell *Music*, the hidden jukebox (§9.1).
- **Kelvin:** give him the harp for **piece #13** and 800 EXP.

---

### 5.18 Reuniting the Amberstar (Altar of Reunification, Forest of Unity, ~48/329)

- **Requirements.** The altar only works when the party carries all **13 pieces**: *"Only if thirteen are at the same place may you use the altar."* Orcs patrol the clearing.
- **Placing the pieces.** A voice asks for twelve placements in turn. Choose the piece with the matching name. A **wrong piece kills the active character** (turned to ash).
- **Rewards.** Each correct placement permanently gives the **active character** a +10 bonus. Choose the active character before each step if you want to aim the bonuses (§9.2).

| Step | The voice asks for | Place | Reward for the active character |
|---|---|---|---|
| 1 | Knowledge | **MORK** | Use Magic +10 |
| 2 | The ally | **BRALKUR** | Anti-magic +10 |
| 3 | The master of the sea | **SOBEK** | Read Magic Scrolls +10 |
| 4 | The mother of life | **GALA** | Max HP +10 |
| 5 | Falsehood | **SANSRI** | Max SP +10 |
| 6 | The friend of the eagles | **NUT** | Luck +10 |
| 7 | Evil | **LORD TARBOS** | Intelligence +10 |
| 8 | The power of the earth | **GEB** | Speed +10 |
| 9 | The mother of death | **BALA** | Constitution +10 |
| 10 | The fire | **HARACHTE** | Strength +10 |
| 11 | The traitor | **MARMION** | Dexterity +10 |
| 12 | What is coming | **TALMIT** | Charisma +10 |

Firlas's prayer confirms that Talmit is the goddess of the future. When all twelve are placed, the voice tells you to hurry to Godsbane.

The correct order and the rewards come from the altar's data tables. These are identical in the PC executable and the Atari ST program, and the Atari code shows what each step rewards.

### 5.19 The Fortress of Godsbane and the end (~208/48, north)

- **Nearby.** The **House of the Eternal Guard** (~213/58) is the burnt-out Paladins' outpost. It holds a Mithril Mail, chainmail, swords, shields and potions.
- **The gate** bears *"the impression of a twelve-pointed star"*; the reunited Amberstar opens it.
- **Entrance hall:**
  - teleporters and yellow slimes, which are fire-vulnerable;
  - a chest with three **Salvation**, **Magic Sphere**, two Reincarnation, both Conversion scrolls, **Earthquake**, **Hurricane** and potions.
- **The cellar: Bralkur** (500 HP, demon, immune to fire, water and wind, vulnerable to earth).
  - Use the **Document** (Banish Demon) in this battle.
  - The cellar chest holds the **Staff of Runes** and a **Desintegration** scroll.
- **The tower:**
  - cave trolls;
  - push the **Staff of Runes** into the rune-decorated hole to open the way to the ritual room.
- **The ritual room:**
  - An anti-magic field strips your active spells.
  - **Marmion and twelve black wizards** attack: six of level 8 and six of level 12. Marmion is immune to all four elements and casts Hail Storm, Bog, Earthquake, Tornado, Thunder and Magic Arrows.
  - Afterwards you instinctively thrust the Amberstar into the light. Shandra opens a teleporter home to a celebration in Twinlake, and the end sequence plays.

---

## 6. Maps

**No maps are embedded in this guide.** The ten map images generated for Amberstar in `docs/maps/Amberstar/` were checked against the code that produced them. They are hand-typed 17 × 11 sketches with no source; place names like "Haste", "Grim-path", "Lord Chile's Fortress" and "Umajin" do not exist in the game. They were therefore rejected.

For real maps:

- **In the game:**
  - Every 3D town and dungeon is automapped and saved with your game.
  - Shandra lets you take the **Map of Lyramion** from his wall.
  - The **Crystal Ball** casts Mapshow.
  - The **Map Locator** shows your position.
  - **Clairvoyance** spells reveal the area around you.
- **In the box:** the original release came with a colour map of Lyramion.

### World locations (approximate X/Y from the game data, ±1)

| Place | X / Y | Notes |
|---|---|---|
| Twinlake (city gates) | 210 / 216 | Start |
| Old Villa (Jonathan's house) | 231 / 196 | Trapdoors around it; villa key in a tree at ~223/199 |
| Dwarf mine ("Doras Mine") | 259 / 225 | |
| Crystal | 233 / 119 | |
| Secret tunnel sea exit | 266 / 131 | |
| Old Ranger Guild (Five Sisters) | 308 / 108 | Staff of Opening on the hill at ~309/106 |
| Halls of Peace (Desert of Sighs) | 314 / 75 | |
| Tower of White Wizards | 278 / 167 | |
| Illien | 156 / 134 | |
| Tower of Grey Wizards | 89 / 138 | |
| Dragon Keep (volcanic island) | 101 / 78 | |
| Whirlpool → Realm of Manyeye | 145 / 11 | |
| Temple of Mork (Monks) | 176 / 44 | Melchior: "X 177 Y 044" |
| Fortress of Godsbane | 208 / 48 | |
| House of the Eternal Guard | 213 / 58 | |
| Rangers' guild | 80 / 233 | Sheba: "X 081 Y 233" |
| Mera's house (herb woman) | 139 / 265 | |
| Frog Pond | 120–127 / 272–279 | |
| Swampstation | 171 / 286 | |
| Tomb of the Pharaoh | 288 / 269 | |
| Windgate island (hub, monument, old ship) | 118 / 314 | |
| Black Tower | 265 / 306 | Trasric's figures; sphere altar at ~267/307 |
| Snakesign | 216 / 345 | |
| Temple of Sansri | 198 / 357 | |
| Gemstone | 128 / 365 | |
| Donner's mine | 89 / 359 | |
| House of the Riddle Master | 376 / 361 | |
| Tower of Riddles | 364 / 368 | |
| **Altar of Reunification** (Forest of Unity) | **48 / 329** | |
| Shipyard of the Far Isles | 43 / 54 | Boat 2,500 |

**Windgates** (need the Wind Necklace) stand at about: 46/53, 224/93, 364/83, 47/194, 125/191, 293/220, 368/208, 77/281, 161/273, 279/315 and 225/363. There is one more in Manyeye's tower. All of them connect through the hub on the Windgate island.

---

## 7. Reference

All values below come from the PC V1.34 data files.

### 7.1 Weapons and armour (selected)

The "Classes" column uses W = Warrior, P = Paladin, R = Ranger, T = Thief, M = Monk, Mages = all three mage classes.

**Melee weapons**

| Item | Damage | Hands | Price | Classes | Extras |
|---|---|---|---|---|---|
| Knife | 3 | 1 | 50 | all | |
| Dagger | 4 | 1 | 100 | all | |
| Club | 5 | 1 | 125 | W P R T M | |
| Staff | 5 | 2 | 150 | all | |
| Mace | 6 | 1 | 250 | W P M | |
| Whip | 8 | 1 | 50 | all | |
| Axe | 8 | 1 | 400 | W P R | |
| Shortsword | 8 | 1 | 600 | W P R T | |
| War hammer | 10 | 2 | 1,000 | W P M | |
| Longsword | 10 | 1 | 2,000 | W P R T | |
| War axe | 12 | 2 | 1,500 | W P | |
| Flail | 12 | 1 | 3,000 | W P M | |
| Morning star | 14 | 1 | 4,000 | W P R | |
| Trident | 15 | 2 | 3,000 | W | |
| Two-handed sword | 20 | 2 | 4,000 | W P | |
| **Scimitar** | **25** | 1 | 10,000 | W P R T M | Magic weapon +3 |
| Firebasher | 15 | 2 | 2,500 | W | Fireball ×20 |
| Holy Sword | 20 | 2 | 5,000 | P | STR +5, Holy Word ×10 |
| Icebitter | 20 | 2 | 5,000 | W P R | ATK +5, Ice Ball ×25 |
| Hammer of Mork | 20 | 2 | 1,850 | M | |
| Sansri's Whip | 20 | 1 | 3,250 | women only | HP +10 |
| Assassin's Blade | 18 | 0 | 4,000 | T | ATK +15, SPE +10, X-Ray ×10 |
| Staff of Might | 12 | 1 | 4,000 | Mages | U-M +10, SP +15, X-Ray ×25 |
| Dagger of Might | 10 | 1 | 2,500 | Mages | INT +10, RMS +25, SP +20, Hail Storm ×15 |
| Staff of Life | 15 | 2 | 2,000 | M, Mages | HP +10, Salvation ×6 |
| Bi-handed sword | 0 | 2 | — | **cursed** | STR +25 |

**Ranged weapons**

| Item | Damage | Ammo / notes |
|---|---|---|
| Sling | 5 | Sling stones |
| Shortbow | 10 | Arrows |
| Longbow | 15 | Arrows |
| Crossbow | 20 | Bolts |
| Longbow of Sobek | 20 | ATK +10, Waterfall ×10 |
| Sickle of Returning | 20 | Thrown |
| Dart of Many Uses | 12 | |

**Armour and shields** (defence values)

| Item | Defence | Classes |
|---|---|---|
| Clothes | 1 | all |
| Robe | 2 | all |
| Leather | 4 | all |
| Studded leather | 6 | W P R T M |
| Chainmail | 8 | W P |
| Banded mail | 10 | W P |
| Platemail | 15 | W P (20 kg) |
| **Mithril Mail** | **12** | all (1 kg, magic armour +3) |
| Knight's Armour | 10 | P, HP +10 |
| Armour of Geb | 10 | W P, STR +15 |
| Armour of Endurance | 15 | W P R M, CON +10 |
| Robe of Mork | 15 | M |
| Robe of Nikademus | 12 | Mages, U-M +15, SP +15 |
| Griddle of Thieves | 9 | T, DEX +10, Find Traps +10 |
| Buckler | 2 | |
| Round shield | 5 | |
| Small tower shield | 8 | |
| Tower shield | 12 | |
| Shield of Parry | 8 | PAR +15, CON +10 |
| Gold Helmet | 8 | Anti-magic +15, HP +15, Reincarnation ×10 |
| Helmet of Defence | 7 | Mages, Armour Protection 3 ×5 |

**Jewellery worth wearing**

| Item | Effect |
|---|---|
| Ivory Necklace | CHA +20 |
| Amulet of Speed | SPE +15, Mass Haste ×15 |
| Necklace of Defence | Anti-magic +15 |
| Necklace of Wisdom | Identification ×40 |
| Brooch of Luck | LUC +25, HP +10 |
| Brooch of Sight | X-Ray ×10 |
| Brooch of Waterwalk | Swim +95 |
| Silver Ring | Pick Locks +15 |
| Snake Ring | DEX +10 |
| Gold Ring | Magic Sphere ×10 |

**Cursed items:** the Gold Brooch, the Clothes and Boots of Moira, and the Bi-handed sword.

### 7.2 Spells (SP cost / spell-learning cost)

"Combat" means the spell can be cast in battle. Spells not marked combat-only can be used out of combat. For a few spells the exact place where they can be cast was not decoded.

**White magic**

| Spell | SP | SLP | Target | Combat |
|---|---|---|---|---|
| Healing 1–5 | 2 / 4 / 6 / 8 / 10 | 1 / 2 / 3 / 4 / 5 | one | yes |
| Salvation | 20 | 15 | party | yes |
| Reincarnation | 30 | 20 | one | no |
| Conversion of Ashes | 50 | 25 | one | no |
| Conversion of Dust | 75 | 30 | one | no |
| Neutralise Poison | 5 | 2 | one | yes |
| Heal Stun | 10 | 4 | one | yes |
| Heal Sickness | 15 | 6 | one | yes |
| Rejuvenation | 20 | 8 | one | yes |
| De-Petrification | 30 | 10 | one | yes |
| Wake Up / Calm Panic / Remove Irritation | 5 / 10 / 15 | 2 / 4 / 6 | one | combat only |
| Heal Blindness / Heal Madness | 20 / 30 | 8 / 10 | one | yes |
| Stun / Sleep / Fear / Irritation / Blind | 15 / 10 / 15 / 15 / 20 | 3 / 3 / 6 / 9 / 12 | enemy (Sleep and Blind: a row) | combat only |
| Destroy Undead | 15 | 5 | enemy | combat only |
| Holy Word | 30 | 10 | enemy row | combat only |
| Remove Curse | 25 | 10 | — | no |
| Provide Food | 20 | 15 | — | no |

**Grey magic**

| Spell | SP | SLP | Combat |
|---|---|---|---|
| Light 1 / 2 / 3 | 5 / 8 / 12 | 1 / 3 / 5 | no |
| Armour Protection 1 / 2 / 3 | 10 / 20 / 30 | 2 / 6 / 10 | yes |
| Weapons Power 1 / 2 / 3 | 10 / 20 / 30 | 2 / 6 / 10 | yes |
| Anti-Magic 1 / 2 / 3 | 15 / 30 / 45 | 4 / 8 / 12 | yes |
| Clairvoyance 1 / 2 / 3 | 15 / 30 / 45 | 5 / 10 / 15 | no |
| Invisibility 1 / 2 / 3 | 20 / 40 / 60 | 8 / 16 / 24 | no |
| Magic Sphere | 80 | **95** | no |
| Magic Compass | 5 | 1 | no |
| Identification | 25 | 15 | no |
| Levitation | 10 | 5 | no |
| Haste / Mass Haste | 15 / 30 | 8 / 14 | combat only |
| Teleport | 40 | 20 | no |
| X-Ray Vision | 30 | 20 | no |

**Black magic** (all combat only)

| Element | Spells (SP / SLP) |
|---|---|
| Fire | Beam of Fire 1/1, Wall of Fire 2/2, Fireball 5/4, Fire Storm 15/8, Fire Cascade 25/16 |
| Water | Waterhole 2/2, Waterfall 4/4, Ice Ball 10/8, Ice Shower 30/16, Hail Storm 50/30 |
| Earth | Mud Catapult 4/3, Falling Rock 8/6, Bog 15/12, Landslide 45/15, Earthquake 75/40 |
| Wind | Strong Wind 8/5, Storm 12/10, Tornado 28/20, Thunder 60/30, Hurricane 100/50 |
| (none) | Desintegration 100/35, Magic Arrows 8/15 |

Within each element the spells go from one enemy, to a row, to all enemies.

### 7.3 Potions and herbs

| Item | Effect | Price |
|---|---|---|
| Potion (gentle healing) | Healing 3 | 50 |
| Potion (strong healing) | Healing 5 | 100 |
| Potion (antidote) | Neutralise Poison | 200 |
| Potion | Heal Stun | 250 |
| Potion (gentle magic) | Spellpoints 1 | 400 |
| Potion | "Weapon Balm" (effect not confirmed) | 500 |
| Potion | Youth | 500 |
| Potion (cure illness) | Heal Sickness | 600 |
| Potion (powerful magic) | Spellpoints 2 | 800 |
| Potion (cure blindness) | Heal Blindness | 800 |
| Drelben herb | Heal Stun | 50 |
| Dolden herb | Neutralise Poison | 100 |
| Blueplant | Heal Madness | 150 |
| Redplant | Rejuvenation | 200 |
| Packet of herbs | Heal Sickness | 250 |

Every potion is simply called "Potion". **Melina** at the Temple of Mork tells you which is which, or use a Sage or Identification.

### 7.4 Services

**Healers** (price per cure)

| Healer | Hours | Stun | Poison | Petrify | Disease | Aging | Madness | Blind | Death | Ash | Dust | Curse |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| Br. Hieronymus, Twinlake | always | 50 | 100 | 250 | 300 | 450 | 100 | 150 | 500 | 1,000 | 2,500 | 250 |
| Temple of Bala, Crystal | always | 65 | 120 | 285 | 350 | 600 | 55 | 160 | 1,500 | 3,000 | 6,000 | 150 |
| Healer of Snakesign | 1–7 | 25 | 50 | 300 | 100 | 250 | 500 | 75 | 1,000 | 1,500 | 2,000 | 150 |
| Temple of the Eagle, Illien | always | 250 | 250 | 250 | 250 | 250 | 250 | 250 | 1,000 | 1,500 | 2,000 | 100 |
| Temple of Sobek, Ships End | always | 200 | 300 | 400 | 500 | 600 | 700 | 800 | **100** | **250** | **500** | 1,000 |

**Inns:** Illien 10 · Snakesign 15 · Gemstone 15 · Twinlake 25 · Crystal 30 · Ships End 50.

**Food per ration:** Snakesign 5 · Illien 10 · Gemstone 10 · Crystal 12 · Twinlake 15 · Ships End 30.

**Sages (identify items):** Snakesign 100 (13–15h) · Twinlake 250 (12–16h).

**Guild libraries (scroll shops)**

| Library | Hours | Notable stock |
|---|---|---|
| Paladins, Crystal | 10–20 | Healing 1–5, cures, De-Petrification |
| White Wizards | 10–22 | Salvation, Reincarnation, cures, Sleep |
| Rangers | 19–22 | Conversion of Dust 5,000, Salvation, Invisibility 3, Provide Food |
| Monks | 13–20 | Light, Armour Prot., Weapons Power 3, Anti-Magic 2, Haste, **X-Ray** |
| Grey Wizards | 10–20 | Light, Anti-Magic 3, Clairvoyance 2, Magic Compass, Identification, Haste |
| Black Wizards | 10–22 | Fire Storm, Fire Cascade, Ice Shower, Hail Storm, Bog, Storm, Tornado |

### 7.5 Monsters

| Monster | HP | EXP | Notes |
|---|---|---|---|
| Giant rat | 4 | 15 | Twinlake sewers and cellars |
| Rat King | 15 | 75 | Stun and poison |
| Wineslime | 35 | 150 | Breth's cellar |
| Goblin / Hill orc / Mountain orc | 25 / 40 / 60 | 20 / 25 / 100 | |
| Bridge troll | 40 | 24 | Alone, at 15 % on many overworld squares, repeatable |
| Skeleton / Mummy | 45 / 60 | 40 / 60 | Undead |
| Relanukh (pharaoh) | 180 | 300 | Fire-immune, earth-vulnerable |
| Swamp rat | 65 | 70 | Poison |
| Planthulk | 120 | 80 | Three attacks |
| Trent | 150 | 100 | Fire- and wind-vulnerable |
| Kraken / Octopus | 100 / 999 | 90 / 100 | Water creatures |
| Ectoplasma / Bloodstinger | 80 / 100 | 50 / 75 | Drebin's cellar |
| Water Demon | 150 | 1,250 | Drebin's cellar; carries the Cage Key |
| Winged snake / Sansri | 100 / 200 | 50 / 1,500 | Sansri petrifies and panics |
| Doppelgänger | 250 | 400 | Six attacks |
| Mutant / Skull hunter | 100 / 180 | 100 / 125 | Manyeye's castle |
| Manyeye | 350 | 1,500 | Black magic |
| Sprite | 120 | 50 | Sprite Caves |
| Firebird | 90 | 30 | Dragon Keep |
| Dragon | 450 | 500 | Fire-immune, earth-vulnerable |
| Shadow | 400 | 650 | Old dwarf mine; fire-vulnerable |
| Cave troll / Yellow slime / Purple slime | 200 / 150 / 100 | 150 / 70 / 40 | Slimes are fire-vulnerable |
| Bralkur | 500 | 2,500 | Demon; earth-vulnerable; use the Document |
| Black wizard (L8 / L12) | 64 / 96 | 100 / 200 | |
| Marmion | 200 | 500 | Immune to all four elements |

### 7.6 All riddle and password answers

| Where | Answer |
|---|---|
| Old Villa, stone head | JONATHAN |
| Lord Drebin's cellar | MALTOR (pirate), LEONORE (blue pearl), FENORA (mourner), CALWELL (rooster) |
| Grey Wizards' tower | LANDONIS |
| White Wizards' tower | KASIMIR |
| Black Tower | NICADEMUS |
| Mera's garden | MERA |
| Sprite Caves | SPRITE (not "ETIRPS") |
| Halls of Peace | JASMIN |
| Dragon Keep | GELINDA, then LUGTHIR |
| Old dwarf mine | SAROD |
| Temple of Sansri | SIGN (to each statue), then SERPENTS |
| Temple of Mork | MORK |
| Tomb of the Pharaoh | RELANUKH; god rooms: NUT, GEB, HARACHTE, BALA, GALA, SOBEK; grave: OLD, CHAIN |
| Swampstation | WATER |
| Riddle Master's house | KELVIN |
| Tower of Riddles | EAR · SUN + SNOW · SHADOW · THOUGHT · CHERRY · RAINBOW |
| Saroth's last riddle | LIFE |
| Altar | see §5.18 |

---

## 8. Tips & strategy

**Before you leave Twinlake**
- Finish the Twinlake quests first, as Thalion's own tips advise: the sewers, the wine cellar, Felix, and the Thieves' guild. They give you the experience to join a guild, the early gold, and Spike, Silk and the Animal tongue.
- **Meet Shandra early.** Besides his gifts, it enables his rescue of a wiped-out party (§9.2).
- **Take Spike's bone to Firlas.** It is the easiest piece in the game.

**Watch out for**
- **The Lost Island.** Don't step into the Old Villa's blue light without Jonathan's Key (§5.2).
- **The whirlpool.** Don't enter it without a Wind Necklace (§5.16).

**Managing your party**
- **Charisma sells.** Make your most charming character active before you sell.
- **Aim the altar bonuses** (§5.18). Twelve permanent +10 bonuses on one character add up.
- **Gems go to Bothor**, not to merchants. Sell a spare **Wind Necklace** to Thonion for 5,000 gold and 1,000 EXP; there are two in the game.
- **The Rose of Sadness:** Gwendolyn gives 1,000 EXP plus a teleport, Olfin gives 5,000 gold. Pick what you need more.
- **Stat boosts** you can fit in along the way:
  - Sansri's moss: STR and INT, whole party.
  - Manyeye's transformer: DEX and CON from the outer lights; **avoid the middle light**.
  - Mushrooms to Mera.
- **Choose spells carefully.** Spell-learning points never come back. Pay for utility (Light, Anti-Magic, Clairvoyance, Identification) and the strongest attack in each element, not every tier.

**Camping, food and healing**
- **Carry food and camp.** Resting costs nothing but rations: 10 % of HP and SP per 8 hours. Inns heal fully.
- **Cure disease the same day.** Every day of illness costs an attribute point for good.
- **Aging characters age every time you camp.** Get Rejuvenation or a Redplant quickly.

**Exploring**
- **Search walls.** Illusory walls are everywhere: the Thieves' guild, the Sprite Caves, the Pharaoh's grave, the White Wizards' tower, Manyeye's castle.
- **Keep tools.** A **crowbar**, a **pickaxe** and a **spade** open many blocked doors and passages, and **rope** lets you climb.
- **Opening hours.** Rangers' guild 10–15, Monks' guild 15–20, Snakesign healer 1–7 at night. Use the wait icon.
- **Read runes with this guide.** Inscriptions in runes (marked as such in the text) carry answers: DORAS MINE, the Sansri letters, the Manyeye statues.

**Combat**
- **Element choice matters.** Earth spells crush Bralkur, the Dragon and Sansri. Fire handles slimes and the Shadow. Against Marmion, rely on weapons, Magic Arrows and Desintegration.
- **Anti-Magic first** in any fight with casters.

**Saving**
- **One save slot.** Back up the whole game folder before major dungeons (§9.3).

---

## 9. Cheats & exploits (no trainer needed)

### 9.1 Built-in cheat codes, debug modes and launch switches

**No player-usable cheat codes or debug keys have been found in the PC version (V1.34).** The developer source, the reconstructed shipped Atari ST program and the PC files all point that way (below). But cheat sites do list keys that have not been tested on the PC — see "Cheat lists on the web" further down.

The original developer source contains a set of diagnostic function keys:

- F1 status screen
- F2 and F3 memory views
- F4 modification list
- F5 module stack
- **F6 "increase experience points"**
- F7 view map
- **F8 "change map"**
- F9 save a screenshot
- **F10 "toggle travel mode"**, the developers' "superchicken" mode, which also lights every dungeon

The community reconstruction of the shipped Atari ST program marks all of these as *"only in the debug build, not assembled."* The PC `GAME.EXE` contains none of their screen texts.

**Cheat lists on the web — untested, probably not for the PC.** **[Reported]**
- Cyberly and SuperCheats list Amberstar "cheats" with no platform or version: **Alt+L** full life, **Alt+S** full spell points, **Alt+M** map, **Alt+B** "magic picture", **Alt+U** clock, **Alt+O** coordinates, **Alt+K** compass, **Alt+W** wind chain, **Alt+A** the Amberstar, and plain **D** (final riddle), **F** (sounds), **G** (gold), **H** (heal party), **I** (teleport), **L** (light), **M** (monster coordinates), **Q** (status screen) and **Z** (more experience). The two lists disagree in places.
- The Amiga database Hall of Light (as summarised in search results; its page refused automated access) describes a **debug mode on the Amiga**: type `tempus fugit`, then press **Help** for a debug menu.
- These look like the same developer debug mode. Nothing found for this guide supports them on the PC: neither `tempus fugit` nor any debug-menu text occurs as text in `GAME.EXE` or the data files, the developer source keeps its debug keys out of the shipped build, and the PC keyboard has no Help key. A check of `GAME.EXE` for the usual Alt-key comparisons also came up empty — though that cannot rule out a key handler written another way. Try them only on a backup, and assume they do nothing on the PC until someone confirms otherwise.

**"SCHNISM" Easter egg (Atari ST only).** **[Verified]** for the Atari ST, **not present on PC**.
- The shipped Atari ST program watches for the word *schnism* being typed. Each time it appears it shows the next of eight joke messages, ending with *"Alright, you win. If you enter 'SCHNISM' one more time, the cheatmode will be activated."* … *"Fooled you! (I admit this was a very bad joke.)"* … *"That's it! No more 'SCHNISM's !!!"*
- No cheat is ever enabled.
- These texts are absent from every PC V1.34 file. Only a song called "Ode to Schnism" remains in the PC music list.

**Hidden music jukebox.** **[Verified]**
- PC Player (1992) revealed a hidden menu for listening to all of the game's music, and noted that you can't get into it without the **harp**.
- The game data agree: Kelvin's **Harp** is the only item that casts the special spell *Music*, with charges that appear unlimited. The PC executable holds the list of 19 song titles, among them "Citywalk", "High Seas", "Gwens Lament", "Misty Orc Hop" and "Hasta la Vista".
- Use the harp **before** you give it to Kelvin (§5.17).

**Launch switches.** **[Verified]**
- `AMBERSTA.EXE` starts `GAME.EXE` with an internal argument, and `GAME.EXE` refuses to start without it. `ENDGAME.EXE` is started the same way.
- These are anti-tamper hand-offs between the programs, not cheats.
- No documented command-line options exist.

### 9.2 Gameplay exploits and bugs

**Shandra's rescue — a free "continue" after a total party kill.** **[Verified]** from the Atari ST code; the matching rescue text is in the PC files.
- Once you have spoken to **Shandra** (he gives you his book), a fully wiped-out party is not necessarily game over. The game rolls against the party's **average Luck**, including item bonuses. On a success Shandra resurrects everyone, cures all conditions and restores full HP, and you wake in his house at 7:20 the next day.
- In the Atari code the rescue never switches itself off, despite his speech saying *"I will no longer be able to save you."*
- Raising Luck improves the odds: two **Brooches of Luck** (+25 each), and the altar's +10.

**Mushroom stat stacking at Mera's.** **[Verified]** from the game data and the Atari ST code; not play-tested on PC.
- Each **blue mushroom** you give Mera raises the active character's **Strength by 5**. Each **heartsblood mushroom** raises **Speed by 5**. She accepts them at any time.
- The routine has no ceiling below 32,767, so the bonus can go past the race's maximum.
- **Supply is limited**, because merchants' stock is tracked:
  - **Blue mushrooms:** 10 in the whole game. That is 9 in chests (Black Wizards' guild, Drebin's cellar, White and Grey towers, dwarf mine) and 1 for sale at Lendis.
  - **Heartsblood mushrooms:** 12 in the whole game. That is 10 in chests (including the Sprite Caves) and 2 for sale at Lendis.
- Feeding them all to one character gives up to **+50 STR and +60 SPE**.
- What happens far beyond the race maximum elsewhere in the game was not tested.

**Aim the altar's twelve +10 bonuses.** **[Verified]** from the altar code (Atari) and the identical PC data tables.
- Each correct placement boosts the **active** character (table in §5.18).
- Switch the active character before each placement to put Strength, Constitution, Dexterity and HP on a fighter, and Use Magic, Max SP and Intelligence on a caster.

**Experience-table overflow: free levels late in the game.** **[Verified]** from the game data; not play-tested.
- The stored experience thresholds for five classes collapse to small numbers once the true value would pass 65,535:

  | Class | Threshold at the break | The break comes at level | Next stored threshold |
  |---|---|---|---|
  | Ranger | 63,270 | 37 | 5,250 |
  | Monk | 62,400 | 39 | 4,160 |
  | Black mage | 64,575 | 41 | 6,285 |
  | White / Grey mage | 63,210 | 42 | 4,780 |

- Once a character of these classes passes the break, every remaining level up to 50 needs no further experience, only the guild fee.
- Warriors, Thieves and Paladins are not affected; their highest thresholds are 38,250, 51,000 and 63,750.

**Two Wind Necklaces — sell one.** **[Verified]** from the game data.
- One necklace is in Sansri's throne-room chest and Manyeye carries another.
- **Thonion** at The Jewel buys a necklace for **5,000 gold + 1,000 EXP**. Keep one for the windgates.

**Gem income.** **[Verified]** from the game data.
- Bothor pays **700 gold + 25 EXP per gem** and keeps paying.
- About fifty gems are lying around, mostly in Manyeye's castle, the Sprite Caves, the Old Ranger Guild, Dragon Keep and the dwarf mine.
- Merchants pay less. Buying gems (1,500 at Drollnur's) is always a loss.

**Shandra's potion service.** **[Verified]** from the game data.
- Ask Shandra about POTIONS and give him an **empty flask** (5 gold at several merchants, also found in many cellars). He returns a **strong healing potion** (Healing 5, list price 100) each time.
- Flask supply is limited to merchant stock and the flasks in chests: about thirty in all.

**Charisma pricing.** **[Verified]** from the Atari ST code.
- The sale price is one third of the list price plus (the active character's CHA ÷ 10) %.
- An Ivory Necklace (CHA +20) or Sansri's Collar (CHA +15) worn by the seller is worth a few per cent on every sale.

**Free transport.** **[Verified]** from the starting save data.
- **Three rafts and one ship are already placed in the world** when the game starts (§4.8). You don't have to buy the raft (600) or, for short trips, the ship (5,000).

**The Crystal merchant's back room.** **[Verified]** from the game data.
- A picklockable door behind the counter (lock difficulty 1) leads to two chests: gold and goods, and a parchment.
- The merchant pleads with you to take the gold and leave. No fight or guard event follows in the map data.

**Repeatable bridge-troll fights for early experience.** **[Verified]** that the fights are repeatable; the monster is identified from the data. Brian Burke's walkthrough gives the same advice: walk over, or sail under, bridges to meet single trolls.
- On several overworld squares a single **bridge troll** (40 HP, 24 EXP) attacks at 15 % every time you step on the square.
- The event never switches off, so stepping back and forth there is a safe early experience farm.

**Strip a companion before you part.** **[Reported]** (Brian Burke's walkthrough). Before dismissing a recruit, take the items you want from him; you can recruit him again later where you first met him.

**Leave things in chests.** **[Reported]** from Thalion's tips printed in PC Player 1992.
- Chests don't lose what you leave in them. Leave unusable scrolls in place and come back for them later, instead of overloading the party.

**Skip guild tests with known answers.** **[Verified]** from the game data.
- The Grey, White and Black wizards' towers each have a riddle mouth near the entrance that asks for the founder's name and opens a short route: **LANDONIS**, **KASIMIR**, **NICADEMUS**.
- The White tower's "five tests" can be bypassed entirely this way.

**Things to avoid**
- **The Old Villa's blue light without Jonathan's Key.** This is a dead end that can soft-lock a single-slot save. **[Verified]** from the game data and Jonathan's diary.
- **The whirlpool without a Wind Necklace.** **[Verified]** from the game data: no exit except the tower windgate.
- **The middle light in Manyeye's transformer room** costs the whole party 1–20 Charisma. **[Verified]** from the game data.
- **Wrong pieces at the altar** kill the active character. **[Verified]**
- **Cursed items** (Gold Brooch, Clothes and Boots of Moira, Bi-handed sword) can't be taken off without a curse removal.

### 9.3 Save and file tricks

**Only one save slot.** **[Verified]**
- Reviews from 1992 criticised the single slot, and the game offers only "save the game" and "load an old game".
- Before any risky step, **copy the whole game folder** (it is small). The save is spread over several files: the party file `PARTYDAT.SAV`, plus files the game rewrites as you play, such as the automap.
- Restore by copying the folder back.
- This also lets you "save-scum" difficult fights and riddle attempts.

**DOSBox save states.** **[Verified]**
- DOSBox-X (and some DOSBox forks) can snapshot the whole emulated machine. That gives you extra save slots without touching the game's own save.

**Re-rolling your hero.** **[Reported]**
- Attributes are rolled at creation, which happens in Thalion's `MAKECHAR.EXE` ("Amberstar Char-Setup").
- The Home of the Underdogs' readme for the DOS release says `makechar.exe` *"allows you to modify your character."*
- Whether running it in the middle of a game resets anything was not tested. Back up the folder first and prefer to use it before your first save.

**Passing time.** **[Verified]**
- Use the wait icon (keypad 5) to reach opening hours or the midnight and midday appearances. Camping skips 8 hours at a time.
- The game clock follows the game's own timing, so DOSBox speed (cycles) changes how fast animations and real-time clock ticks feel but gives no gameplay advantage.

**Copy protection.** **[Verified]**
- The original protection was the install-from-original-disks step. Pre-installed copies, such as the common abandonware release, run without it.
- There are no manual-lookup questions in the PC version to answer.

**No difficulty settings exist.** **[Verified]** None appear in the menus or data.

For direct memory/save editing, see the [Amberstar trainer](../AmberstarTrainer/README.md).

---

## 10. Sources

**Primary: the game itself (PC V1.34)**
- The English PC data files were decoded for this guide:
  - the dictionary (`DICTIONA.ENG`);
  - all 152 map texts, map events, chests, shops and opening hours;
  - the 78 character records with their conversation scripts;
  - the class, race and spell tables;
  - the item records;
  - the initial save `PARTYDAT.SAV`.
- These supplied the prices, hours, riddle answers, chest contents, quest rewards, experience tables, race and class limits, and coordinates.
- Strings in `GAME.EXE`, `AMBERSTA.EXE`, `MAKECHAR.EXE` and `INSTALL.EXE` were checked for the launcher, requirements and copy protection details.

**Source code and file formats**
- Jurie Horneman, *amberstar* (original Atari ST source, released 2023): <https://github.com/jhorneman/amberstar>. Includes the debug function keys in `MAIN/STATUS.ASM`.
- Pyrdacor, *Amberstar* (file specifications, the merged shipped-program source and disassembly, all texts): <https://github.com/Pyrdacor/Amberstar>. The altar check, rewards, healing, rest, selling price, guild, Shandra-rescue and SCHNISM routines were read from its English Atari ST source.
  - **Correction:** its *Events* spec has the ChangeStat add/subtract flag inverted. The code adds when the flag is 0.

**Contemporary reviews and tips**
- *The Thalion Source – Amberstar*: <http://thethalionsource.w4f.eu/Tests/astar.htm>. A collection of 1992–93 reviews: Amiga Special, Amiga Magazin, Power Play (with "Power Tipps"), ASM, ST-Magazin, ST-Computer, ST News (Richard Karsmakers), PC Games, Amiga Games, Amiga Joker, PC Joker, PC Player (with Thalion's beginner tips and the jukebox hint), Play Time, CHIP.
- *Thalion Webshrine – Amberstar*: <http://thalion.exotica.org.uk/games/amberstar/amberstar.html>
- Wikipedia: <https://en.wikipedia.org/wiki/Amberstar> and <https://de.wikipedia.org/wiki/Amberstar>
- The Home of the Underdogs `read1st.txt` shipped with the DOS release.

**This repository**
- `AmberstarTrainer/README.md`, `AGENTS.md`, `docs/RE.md` and `docs/StrategyGuide.md` were read and cross-checked. Corrections made in this guide:
  - Horses cost **250 per person**, not 150.
  - "Grylan" and "Boldina" are **Gryban** and **Boldin**, and Gryban is not a paladin.
  - **Manyeye's realm holds two pieces.** Marmion does not drop one.
  - The "assembly" table's place notes were invented, although its order was right.
  - The Magic Disc doesn't work at sea.
  - `PARTYDAT.SAV` is not compressed. It is a plain file in the same layout as Pyrdacor's save spec, in little-endian byte order.
- The generated cluebook and its ten area maps describe places that don't exist in Amberstar and were not used.

**Community walkthrough cross-check (second pass)**
- Brian Burke, *Amberstar* playguide, parts 1 and 2 (originally on the-spoiler.com, now RPG Gamers; platform not stated): <https://rpggamers.com/walkthrough/amberstar> and <https://rpggamers.com/walkthrough/amberstar-part-2>. Compared with section 5:
  - **All thirteen piece locations agree** — Firlas's bone, Orlando's old key and the keyhole chest, Drebin's cellar, the frog-pond island, the Old Ranger Guild chest, the Dragon Keep nest, Jonathan's house on the Lost Island, the Tomb of the Pharaoh chest, Sansri's throne room, Donner and the Dwarf Crown, Atacar's treasure north of Manyeye's volcano, the chest after the teleporter rooms in Manyeye's castle, and Kelvin's harp.
  - **The twelve-step altar order agrees** word for word (Mork, Bralkur, Sobek, Gala, Sansri, Nut, Lord Tarbos, Geb, Bala, Harachte, Marmion, Talmit), as do the Tomb's grave riddles (OLD, CHAIN) and the Sansri sign word (SERPENTS).
  - Small differences: Burke spells the lord "Dreblin" (the game says Drebin), gives Olfin's payment as about 5,500 gold (the data says 5,000 + 300 EXP), and calls the heartsblood mushrooms "red". Burke also notes that the item "Bernstein" is an untranslated German word for amber.
- A German *Komplettlösung* by Maik Rosenthal exists (discmaster.textfiles.com) but was not compared.
- Cheat listings: Cyberly <https://www.cyberly.org/game-cheats/pc/amberstar.html> (read); SuperCheats <https://www.supercheats.com/pc/amberstar.htm> and the Hall of Light Amiga entry <https://hol.abime.net/3257> (seen only as search-result summaries; both refused automated access). Cheatbook's "amber" page is for a different game (*Amber: Journeys Beyond*).
- Web searches made for this pass: a walkthrough (German and English), cheats, and the PC keyboard reference card. **No PC reference card was found**, so section 3 still rests on the game code and the 1992 reviews. GameFAQs and MobyGames were not readable.

**Confidence legend**
- **[Verified]** — confirmed by two independent sources, or by the game's own data or code. Data-derived claims that were not play-tested are marked as such.
- **[Reported]** — a single source only.
