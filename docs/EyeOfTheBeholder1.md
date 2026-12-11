# Eye of the Beholder — Clue Book & Strategy Guide

*Westwood Associates / Strategic Simulations, Inc. (SSI), 1991 · Covers: IBM PC DOS, v1.4 (the build `START.EXE` identifies itself as, and the one later re-releases ship), running under DOSBox / DOSBox-X*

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

**Premise.** The Lords of Waterdeep hire your party to find the evil gathering beneath the city. You enter the sewers, the way back collapses behind you, and the only way out is down: through the sewers, the ruins of a dwarven kingdom, the drow-held deeps and finally the lair of **Xanathar**, the beholder crime lord.

**Win condition.** Defeat Xanathar on dungeon level 12. The DOS ending is a short text sequence that drops you back to DOS. Save before the final fight if you want to carry the party into *Eye of the Beholder II*; the game does not save on victory.

**What kind of game it is.** A real-time, grid-based, first-person dungeon crawl in the *Dungeon Master* mould, built on AD&D 2nd Edition rules (THAC0, armour class, saving throws, Vancian spell memorisation). The dungeon has 12 levels. Each is a 32 × 32 grid, and you move one square or turn 90° at a time. There is **no automap**, so map as you go or use [section 6](#6-maps). There are no shops and no money. Equipment comes only from the dungeon floor.

**Party.** You create **four** characters. Up to **two** non-player characters (NPCs) can join later, for a maximum of six. The game itself prints "You may only have six characters in your party" when you try to add a seventh.

**Beholder Bonuses.** Every level hides one optional puzzle the game calls a *special quest*. A "special quest for this level!" message appears when you solve one. Internally the game counts them as **Beholder Bonuses**, and there are 12, the last being how you kill Xanathar. Solve all 12 and the ending prints your party's names and a four-digit password (see [9.1](#91-built-in-cheat-codes-debug-modes-and-launch-switches)).

**Versions.**

| Platform | Year | Notes |
|---|---|---|
| IBM PC (DOS) | 1991 | This guide. `START.EXE` offers CGA, Tandy 16-colour, EGA and VGA graphics and AdLib/Sound Blaster, PC-speaker, Tandy or no sound. |
| Amiga | 1991 | Adds an animated ending. Commenters on the CRPG Addict blog report fewer keyboard shortcuts than DOS. |
| PC-98 | 1992 | Japanese port (Pony Canyon) with a new soundtrack. |
| Super NES | 1994 | Capcom port. |
| Sega CD | 1994 | New soundtrack (Yuzo Koshiro, Motohiro Kawashima). |
| Game Boy Advance | 2002 | A different game in practice: turn-based combat, 3rd-Edition rules, shops. Nothing in this guide's mechanics section applies to it. |

**Running it today.** The DOS program runs well in DOSBox. Launch **`START.EXE`**, which asks for the graphics mode, the sound device and whether to use a mouse. It then runs the intro (`INTRO.EXE`) and the game (`EOB.EXE`). The title menu offers *Load Game in Progress*, *Start a New Party* and *Exit to DOS*. A mouse is strongly recommended. Everything can be done from the keyboard, but inventory work is painful without a mouse.

**Copy protection.** The DOS program has a manual look-up check. It shows a symbol, then asks you to find the page with that symbol and type a given word from a given line (`On the page with this symbol... Find line %d ... Enter word %d` in `EOB.EXE`). Keep the manual to hand. Answering from the manual is the intended way through.

- **When it is asked.** SSI's IBM data card says the check "does not occur at the beginning of the game". Two GOG-forum players place it at level transitions: one at the ladder down from Level 1 and the stairs down from Level 6 (the stairs behind the three-key lock), the other "in the first sewer level and once near the kenku/drow area". Once answered, that transition does not ask again.
- **On GOG.** In 2015 a GOG staff member said the check "should work with anything being typed in", and that a fix had gone into the Windows build first. A player replied that the box cannot be left empty: Enter alone, or Space then Enter, did not work. Two later reports conflict with each other. One GOG-forum poster says the GOG release has no check at all. Another (2025) says the GOG data running under ScummVM 2.9 rejected the words at the Level 1 ladder. Keep the manual PDF open either way.

---

## 2. Getting started

### 2.1 Character generation

Click one of the four empty portrait boxes and choose, in order, **race** (and sex), **class** and **alignment**. Then pick a face and type a name of up to 10 letters. The game rolls ability scores and offers four buttons:

| Button | What it does |
|---|---|
| **RE-ROLL** | Rolls a fresh set of ability scores. |
| **MODIFY** | Lets you adjust the ability scores directly, within your race and class limits ([9.1](#91-built-in-cheat-codes-debug-modes-and-launch-switches)). |
| **KEEP** | Accepts the character. |
| **EXIT** | Abandons this character. |

Clicking a finished character lets you view or delete it. When all four boxes are full, press **P** or click **PLAY**.

**Starting experience.** Every new character starts with **5,000 XP**, split evenly between its classes. That is why single-class fighters, rangers, paladins, mages and clerics start at level 3, thieves start at level 4, dual-class characters at levels 2–3, and triple-class characters at 1–2. These figures come from the game's own start-level table checked against the XP tables in [section 7](#72-classes-and-experience).

**Races and what they may be.**

| Race | Ability adjustments | Allowed classes | Racial maxima (STR, INT, WIS, DEX, CON, CHA) |
|---|---|---|---|
| Human | — | Fighter, Ranger, Paladin, Mage, Cleric, Thief (no multi-class) | 18/00, 18, 18, 18, 18, 18 |
| Elf | DEX +1, CON −1 | Fighter, Ranger, Mage, Cleric, Thief, F/M, F/T, M/T, F/M/T | 18/00, 18, 18, 19, 17, 18 |
| Half-elf | — | Fighter, Ranger, Mage, Cleric, Thief, F/C, F/T, F/M, R/C, C/M, T/M, F/C/M, F/M/T | 18/00, 18, 18, 18, 18, 18 |
| Dwarf | CON +1, CHA −1 | Fighter, Cleric, Thief, F/C, F/T | 18/00, 18, 18, 17, 19, 16 |
| Gnome | INT +1, WIS −1 | Fighter, Cleric, Thief, F/C, F/T, C/T | 18/00, 19, 17, 18, 18, 18 |
| Halfling | STR −1, DEX +1 | Fighter, Cleric, Thief, F/T | 17, 18, 17, 19, 18, 18 |

Exceptional strength (18/01–18/00) is available only to fighters, rangers and paladins of races allowed it, which excludes halflings. Paladins must be human and lawful good. Racial level limits exist (for example, dwarven clerics stop at 10 and halfling fighters at 9), but you will rarely pass level 8 in this game, so they almost never matter.

### 2.2 Recommended parties

Only the **front two** party slots can fight in melee. The back four throw, shoot or cast spells. Plan around that.

| Slot | Recommended | Why |
|---|---|---|
| 1 (front) | Fighter or Paladin, strength 18/xx | The main damage dealer. Many doors have to be forced or pried. |
| 2 (front) | Fighter, Ranger, or Fighter/Cleric (dwarf or half-elf) | Second melee body. A Fighter/Cleric adds healing and Create Food. |
| 3 | Cleric (high WIS) | Healing, Create Food, Remove Paralysis, Neutralize Poison. |
| 4 | Mage (elf or half-elf), or Fighter/Mage | Magic Missile, Fireball, Lightning Bolt, Haste, Invisibility 10'. |

- **A cleric is close to mandatory.** Create Food and Water ends hunger, Remove Paralysis counters the drow and mantis warriors, and Neutralize Poison counters the spiders.
- **Thieves have little to do.** Only a few locks can be picked, every locked door also has a key, and backstabbing is reported not to be implemented. A Fighter/Thief is a reasonable compromise if you want one.
- **Paladins never cast spells in practice.** Their spells start at level 9, which you will not reach. They are still excellent fighters, and they bring a party-wide aura against evil attackers, disease immunity and a daily lay-on-hands.
- **NPCs fill the fifth and sixth slots.** Nine NPCs can join, mostly fighters. Most are found as bones that the dwarven cleric on Level 5 must resurrect. See [7.6](#76-npcs).

### 2.3 The first hour

1. You arrive in the sewers (Level 1). Fallen rubble blocks the way back. Pick up the two **rocks** at the start. Rocks weigh down pressure plates and can be thrown.
2. Kill kobolds and leeches. **Keep every dagger the kobolds drop.** You need at least five: one for the Level 1 special quest and four for the dagger carvings on Level 2.
3. Bring **rations** along and learn how to eat: open a character's inventory and click the ration onto the food plate.
4. Pick up the **halfling bones** (Tod Uphill). They are worth carrying to the dwarven cleric on Level 5.
5. Save often. There is only one save slot (see [9.3](#93-save-and-file-tricks)).

---

## 3. Controls

### 3.1 Movement

The game uses the numeric keypad, and the arrow keys and Home/PgUp duplicate it. SSI's IBM data card gives the keypad layout, and a DOSBox key-mapping recipe on GameBanshee and Shanil Misra's hint file agree with it.

| Keypad | Other key | Action |
|---|---|---|
| **8** | ↑ | Step forward |
| **2** or **5** | ↓ | Step back (the data card lists both keys) |
| **4** | ← | Step left (sidestep) |
| **6** | → | Step right (sidestep) |
| **7** | Home | Turn left 90° |
| **9** | PgUp | Turn right 90° |

The on-screen arrow pad does the same with the mouse. You can move with the keypad even while playing with the mouse. Sidestepping without turning is the key to the "combat dance" in [section 8](#8-tips--strategy).

**Keyboard play (from the IBM data card).** Without a mouse, one item in a character's hands or inventory carries a highlight box, and you act on whatever is highlighted.

| Key | Action |
|---|---|
| **W**, **A**, **S**, **Z** | Move the item highlight up, left, right, down |
| **F1**–**F6** | Jump to that party slot's items (slots are laid out F1 F2 / F3 F4 / F5 F6, as on screen) |
| **Shift+F***n*, then **Shift+F***m* | Swap the characters in slots *n* and *m* |
| **G** / **D** / **T** | Get an item from the floor / drop it / throw it into the 3-D view |
| **M** | Manipulate the 3-D view: push a button, pull a lever. Also gets items that are not on the floor, such as items in niches |
| **U** | Use the highlighted in-hand item: attack, open the spell menu, drink a potion |
| **1**–**5** (top row) | Choose the spell level in the spell menu |
| **<** / **>** | Move the spell cursor |
| **Space** | Cast the highlighted spell (highlight ABORT SPELL and press Space to close the menu) |
| **I** | Open the character's equipment screen |
| **P** | Page between the equipment screen and the character sheet |
| **C** | Camp menu (cursor keys and Enter inside it) |
| **Esc** | Skip most of the animated introduction while the game loads |

### 3.2 Mouse

| Action | How |
|---|---|
| Attack or use a held item | **Right-click** the weapon, spellbook, holy symbol, wand, potion or scroll in a character's hand. |
| Pick up or drop an item | **Left-click** it on the floor, then left-click where to put it. |
| Throw an item | Hold it on the cursor and click the **upper half** of the 3-D view. |
| Put an item in a wall niche or on a plate | Hold it on the cursor and click the niche, shelf, eye socket or plate in the 3-D view. |
| Eat | In the inventory screen, click rations onto the character's food plate. |
| Press a button, pull a lever, open a door | Left-click it in the 3-D view. Stuck doors need several clicks. |
| Open the inventory or character sheet | Click the character's portrait. |
| Cast a spell | Right-click the spellbook (mages) or holy symbol (clerics) in hand, then pick the spell. |
| Read a scroll or drink a potion | Put it in a hand and right-click it. |

### 3.3 Camp menu

Click the **camp** icon to pause and open the camp menu. The option names below are taken from `EOB.EXE`.

| Menu | Options |
|---|---|
| **Camp** | Rest Party, Memorize Spells, Pray for Spells, Scribe Scrolls, Preferences, Game Options |
| **Preferences** | Tunes on/off, Sounds on/off, Bar Graphs on/off (hit points as bars or numbers), Mouse on/off |
| **Game Options** | Load Game, Save Game, Drop Character, Quit Game |

There is no difficulty setting, and there is no quick-save key. You save from Game Options.

---

## 4. How the game works

### 4.1 Real-time combat

- Monsters act in real time whether or not you do. Each character's attack takes effect when you right-click the weapon, after which that hand is "recovering" for a moment.
- **Only the front two characters can make melee attacks.** Characters in slots 3–6 throw, shoot (bow, sling) or cast spells.
- **Attacks go forward only.** Your party cannot hit a monster at its side or behind it without turning to face it. Monsters have the same limitation, and that is what makes sidestepping so effective.
- Spellcasting has an animation delay, and the caster can't act until it finishes. Ice Storm's cross-shaped blast can catch your own party if you cast it at point-blank range.
- Characters at 0 to −9 hit points are unconscious and can be healed. At −10 they are dead.
- **Paralysis** (drow, mantis warriors, mind flayers) wears off after a minute or two. Remove Paralysis clears it at once. A fully paralysed party can still walk away; it is not an automatic game over.

### 4.2 Magic

- **Mages** learn spells by **scribing** scrolls into their spellbook (Camp → Scribe Scrolls). They then **memorize** them while resting.
- **Clerics** need a holy symbol in hand. They **pray** for any spell of their available levels while resting.
- Spells are re-learned only by **resting**. A starving character cannot regain spells.
- Wisdom 13+ gives clerics bonus spells (table in [7.3](#73-ability-score-tables)).
- **Scrolls** can be read once by anyone of the right type: mage scrolls by mages, cleric scrolls by clerics.
- **Wands** are used by right-clicking them in hand and have limited charges.

### 4.3 Food and resting

- Each character has a food meter that drains over time. Eat rations or iron rations. Create Food and Water (cleric level 3) refills everyone.
- With an empty food meter a character loses hit points over time and, if a spellcaster, cannot regain spells.
- **You can rest almost anywhere** except when monsters are near ("You can't rest here, monsters are near."). Monsters may interrupt.
- **"Will you rest until healed?"** Answering Yes keeps the party resting until it heals naturally. The IBM data card notes that spellcasters will have all their spells memorised if monsters interrupt, but the party eats through food quickly.
- **Poison kills during rest.** If anyone is poisoned, the game warns "Poisoned party members will die! Rest anyway?" Cure the poison first with Neutralize Poison or a Cure Poison potion, or slow it with Slow Poison.
- Time has no other cost. There is no time limit.

### 4.4 Doors, keys, walls and puzzles

- Doors open by button, lever, pressure plate, key, or by **forcing**. Strong characters can pry "stuck" doors by clicking them repeatedly.
- **Keys are consumed** when used: silver, gold, dwarven, drow, jeweled, ruby and skull keys. Count keys against locks before using one.
- A thief with **lock picks** can open some locks. Picks can break ("the lock picks break!").
- **Illusory walls** look solid but can be walked through. Many are marked by runes, silver objects, or text such as "illusion, solid illusion".
- **Teleporters** (flashing purple lights, or invisible) move you within a level, and **spinners** turn you without warning. Watch the compass.
- **Pressure plates** react to weight. Drop a rock, dagger or other junk on one to hold it down, or throw an item onto it from a distance.
- **Wall niches** accept items. Several puzzles and most special quests are "put item X in niche Y".

### 4.5 Stone portals

Seven **stone activator** items open magical stone doors ("portals") that link levels. Each stone door frame shows eight carved icons with one blank. Click the matching activator on the blank to step through to the partner door. The portal hub is on Level 7.

| Activator | Found on | Opens the stone door on |
|---|---|---|
| Stone Dagger | Level 2 | Level 7 hub ↔ Level 9 (east side) |
| Stone Scepter | Level 4 | Level 8 ↔ Level 10 |
| Stone Medallion | Level 5 (gift from the dwarves) | Level 4 ↔ Level 7 hub |
| Stone Necklace | Level 5 | Level 5 ↔ Level 7 hub |
| Stone Ring | Level 6 | Level 6 ↔ Level 10 |
| Stone Holy Symbol | Level 11 | Level 11 ↔ Level 7 hub |
| Stone Orb | Level 11 | Level 11 ↔ Level 12 (the only way into Level 12) |

GameBanshee reports that the Level 10 → Level 8 stone door lands you at a stone door that does not work in the other direction. Return to Level 10 by the other door.

### 4.6 Identifying items

Most magic items start unidentified. Detect Magic shows *that* an item is magical. To learn *what* it is, place an **Orb of Power** at an oracle:

- **Oracle of Knowledge** (Level 4) identifies the party's items and does **not** use up the orb.
- **Oracle of Devouring** (Level 9) identifies them but **consumes** the orb.

Orbs of Power are found on Level 9 (inner area), Level 11 and Level 12.

### 4.7 Experience and levels

- Experience is shared among **all** living party members. Multi-class characters split their share again between their classes.
- Progress is fast at first and then very slow. GameBanshee expects most characters to finish around level 7. At that level clerics never reach 5th-level spells, and paladins never cast.

---

## 5. Walkthrough

Levels are described in the order you normally reach them. Coordinates **(x, y)** refer to the maps in [section 6](#6-maps): x counts from 0 at the west edge, y from 0 at the north edge. They are given only for stairs and portals, whose positions were decoded from the game files. Everything else is described in words.

**Monsters by level** (from the monster graphics each level loads):

| Level | Area | Monsters |
|---|---|---|
| 1 | Upper Sewers | Kobolds, giant leeches |
| 2 | Middle Sewers | Skeletons, zombies |
| 3 | Lower Sewers | Flinds, kuo-toa |
| 4 | Upper Dwarven Ruins | Giant spiders |
| 5 | Dwarven Ruins and Camp | Dwarves (neutral), giant spiders |
| 6 | Lower Dwarven Ruins | Kenku, a hostile mage |
| 7 | Drow Upper Reaches | Drow, skeletal lords |
| 8 | Drow Outcasts | Hell hounds, driders |
| 9 | Drow Lower Reaches | Rust monsters, displacer beasts |
| 10 | Xanathar's Outer Sanctum | Mantis warriors (thri-kreen); Shindia the drow |
| 11 | Xanathar's Outer Sanctum, lower | Mind flayers, xorns |
| 12 | Xanathar's Inner Sanctum | Golems, Xanathar |

### 5.1 Level 1 — Upper Sewers

- You start on the two rocks. Rubble blocks the way back.
- A **water-flow lever** early on raises one of two pairs of walls depending on which way you send the water. Either choice leaves the whole level explorable. It decides which side of a later door its opening button is on.
- One pressure plate opens a door to the south while you stand on it. Drop a rock on it to keep it open.
- Two **secret buttons** (one on an east wall, one on a west wall) each remove a wall to the north.
- **Loot.** Dart +2, a shield, an arrow, scattered rations, and the **halfling bones of Tod Uphill** (thief NPC). A wall shelf holds a mage scroll of **Armor** and a cleric scroll of **Bless**.
- **Special quest.** Take the two scrolls off the shelf, then put a **dagger** in the shelf. It turns into **'Guinsoo'**, a +4 dagger.
- **Exits.** Two ladders down to Level 2. One is at (18, 23), behind the door at (17, 23). To open that door, weigh down the floor plate just west of it and press the nearby button. The other is in the far north-west at (1, 5).

### 5.2 Level 2 — Middle Sewers

Silver keys and stuck doors dominate this level. Three silver keys exist for the three silver locks. Taking a silver key also slides away one of three movable walls.

- **Start.** Pick up the silver key near the arrival point. Three doors lead east, north and south.
- **East.** Pits that open and close by lever, button and pressure plate. Throw a rock onto plates you can't reach to close the pits beyond. There are arrows and rations, and the **Potion of Vitality** ends hunger.
- **South.** A wall marked with a rune is illusory. A whisper says "illusion, solid illusion". The eastern mini-maze spins you around, so watch the compass. Two teleporters near illusory walls each move you a few squares and turn you 180°. Walk through the illusory walls next to them to avoid them.
- **North.** Stuck doors (press the nearby button, then click the door repeatedly to pry it open) lead to a 3 × 3 room with a secret passage north. A passage then opens to the west near the three starting doors. The **Stone Dagger** is on that side.
- **The moving room (shuttle).** A one-square room with a button carries you between three wings marked by runes: *entry level*, *correction facility* and *death section*. Close the door and press the button to travel. The level's **gold key** and other loot are in these wings.
- **Cells.** Skeleton cells hold a **bow**, a mage scroll of **Invisibility**, and a button that moves a wall. A lever-and-button pair swaps several movable walls. That mostly releases more undead and gains you little.
- **Dagger carvings.** There are four "odd carvings" (three together, one beside a plate that spins you to face it). "The dagger fits."
- **Special quest.** Put a **dagger** in each of the four carvings. Each one rewards you with rations. The same carvings also open two locked loot rooms.
- **Exits.**
  - Ladders up to Level 1 at (1, 5) and (18, 23).
  - A third ladder up at (1, 29). GameBanshee lists one of this level's ladders without a destination.
  - Ladders down to Level 3 at (1, 3), (27, 4) and (22, 22).
  - A carved portal face at (7, 1).

### 5.3 Level 3 — Lower Sewers

- **Spinners** near the start turn you 180° ("you feel dizzy").
- **Silver keyholes.** Three metal plates take silver keys. Two hide red buttons that summon a kuo-toa behind you, and each of those kuo-toa drops another silver key. The middle plate hides a blue button that opens the way on. One silver key lies on the floor and a flind drops another.
- **Treasure** includes a **red gem** and the dagger **'Backstabber'** +3.
- **Locked door with two keyholes.** Use the southern one. The northern one also summons two kuo-toa.
- **Red-gem doors.** Two doors open when a **red gem** is placed in the slot beside them ("this hole looks like the inside of a jewel box").
- **Pit-and-plate room.** A room in the south of the level is full of plates and pits. Step on the plates in sequence, each one clearing the path to the next. The reward is four arrows, a **Potion of Speed** and a second red gem.
  - Falling through a pit drops you into a sub-level with several kuo-toa and a **Wand of Magic Missile**.
  - A one-way exit there returns you to the room's entrance.
- **Also on this level.** Mage scrolls of **Detect Magic** and **Fireball**, cleric scrolls of **Cause Light Wounds** and **Flame Blade**, healing potions, and the bones of **Anya** (fighter NPC) lying with leather armour, a long sword and a spear.
- **The cat's eyes.**
  - Four shelves each hold a **blue gem**.
  - A wall has four cat's-eye sockets, one already glowing. Fill the empty ones to open the central chamber, which holds the two ladders down.
  - A nearby inscription hints at more: "stay thy hand at the first opportunity, for the second will yield greater reward."
- **Special quest.** After the chamber opens, **remove all the blue gems** from the eyes. You get a **Potion of Extra Healing** and a **Potion of Giant Strength**. Keep the blue gems, because Level 9 converts gems into keys.
- **Exits.**
  - Ladders up to Level 2 at (1, 3), (27, 4) and (9, 18).
  - Ladders down to Level 4 at (8, 6) and (8, 10).
  - A "City of Waterdeep — Rapid Access Transport System" sign.

### 5.4 Level 4 — Upper Dwarven Ruins

- **Spiders.** Giant spiders poison. Kill them at range, or use the dance described in [section 8](#8-tips--strategy). Keep Slow Poison memorised until you find **Cure Poison** potions; two are on this level. **Webs** block several corridors. Cut them with an edged weapon.
- **Dwarven keys** open the level's locked doors.
  - **The four-door room.** Four doors lead to a room with a dwarven key on the floor. Opening one door while the other three are closed also produces a Potion of Healing, and this works once for each door.
  - **The moving-wall rectangle.** Walking clockwise around it pushes the walls ahead of you so you can collect a dwarven key. Walking anticlockwise gets you blocked. A chain stops the walls.
- **Special quest.** Pull the chain to stop the walls while one wall sits on the dwarven key's square (after you have taken the key). GameBanshee reports 3,000 XP.
- **Taghor** (dwarf fighter) is lying wounded. Tend his wounds and he joins you.
- **Drow Cleaver +3.** It is behind a movable wall that opens only when both side rooms beside it are closed. A chain behind it opens the way north.
- **Also here.**
  - A **Ring of Protection +3** and the **Stone Scepter**.
  - Two **Cure Poison** potions, healing potions, maces, and a dwarven helmet and shield.
  - Scrolls of **Slow Poison** and **Flame Arrow**.
  - Some useless jewellery ("of Adornment").
- **Gargoyle levers** ("access control lever") open and close pits. Falling in drops you into a closed pocket of Level 5. Leave it through an illusory wall on its east side.
- **Oracle of Knowledge.** Place an Orb of Power here later to identify items without losing the orb.
- **Exits.**
  - Ladders up to Level 3 at (16, 15) and (16, 19).
  - Stairs down to Level 5 at (4, 12) and (11, 24).
  - The **stone door** to the Level 7 hub (Stone Medallion) on the north edge at (16, 0).
  - An edge passage that wraps around the map.

### 5.5 Level 5 — Dwarven Ruins and the Dwarf Camp

- **Entrance area.** Scale mail, the level's only **dwarven key**, and a cleric scroll of **Prayer**. Three locked doors follow. Picking them, or going round, saves the key for a locked door in a closed-off part of Level 4 reached by stairs from this level.
- **The greed puzzle** ("greed will be your downfall").
  - Pits open behind you as you go, so you cannot back out.
  - Collect two keys, avoid the junk (worthless boots, a cursed axe −3 and a cursed sling −3), and grab the **Ring of Feather Fall**.
  - The treasure room holds a mage scroll of **Invisibility 10'** and **plate mail**. Its second keyhole reveals a one-way portal out.
  - Falling drops you to Level 6. A gargoyle lever resets the pits.
- **The teleporter room** leads to the "difficult" stairs down. Its three levers must all be pulled. GameBanshee's route, with seven teleporters T1–T7:
  1. Go to T3.
  2. Pull the lever north of where you arrive.
  3. Take T5 and pull the lever on the west wall.
  4. Take T1 back to the start, then T3 again.
  5. Take T4, then T6 (spear and iron rations nearby), then T7.
  6. Pull the last lever.
  - Shanil Misra's hint file gives an equivalent route using its own numbering.
- **Elsewhere.** A **Wand of Frost**. Scrolls of **Dispel Magic**, **Hold Person**, **Aid** and **Haste**. The **Stone Necklace** sits on a shelf.
- **The dwarf camp.**
  - **Armun**, the dwarves' spokesman, tells you that the drow under **Shindia** poisoned **King Teirgoh** and carried off **Prince Keirgar**.
  - Agree to help and he gives you six rations and the **Stone Medallion**. **Dohrum** (dwarf fighter) offers to join.
  - The dwarves are neutral, so leave them alone; there are too many to fight.
- **The dwarven cleric** heals the party and **resurrects** the dead, including the bones you carry. Players report no Constitution loss, despite what the manual says. He needs rest between uses.
- **Special quest.** Place **five ordinary rations** in the alcove marked *Pantry*. You get five **iron rations**, once. Do not drink the Potion of Poison lying nearby.
- **Exits.**
  - Stairs up to Level 4 at (4, 12) and (11, 24).
  - Stairs down to Level 6 at (25, 1) and (16, 22). One is the "easy" staircase, whose far end on Level 6 is blocked. The other is the "difficult" one beyond the teleporter room.
  - The **stone door** to the Level 7 hub (Stone Necklace) at (10, 4).

### 5.6 Level 6 — Lower Dwarven Ruins

- **"Store weapons before proceeding."** Weapons laid on the pressure plates hold the eastern door open permanently, and you can take them back afterwards.
- **Kenku and their eggs.** Ten **Kenku eggs** are scattered around the kenku rooms. Kenku keep respawning in parts of this level.
- **The mage.**
  - A dark-robed mage tells you that Xanathar can be beaten only with the dwarves' wand, then attacks with area spells.
  - Lure him into a 2 × 2 space and dance around him.
  - He drops a **Potion of Extra Healing** and a **Wand of Frost**, and there is a scroll of **Hold Person** where he stood.
- **Special quest.** Put all ten **Kenku eggs** in the small **nest** chamber. The surrounding walls vanish and reveal the **Chieftain Halberd +5** (two-handed). You will want eggs later too: one to bribe the drow on Level 7 and three for the Level 10 quest. The RPG Gamers special-quest notes say eggs left here can be fetched later.
- **Darts.**
  - Pressure plates fire darts from the walls. Step on and straight back off, then collect the darts.
  - A shelf holds a dagger and an **Adamantite Dart +4**.
- **The silverware rack** ("silverware rack... be neat").
  - Every dagger or dart placed in a rack shelf removes that wall and reveals the next shelf.
  - The first shelf has a **Wand of Magic Missile**, and one shelf holds a **dwarven key**; loot each shelf before filling it, because the item you place destroys what was there.
  - About 16 of the 23 walls must go.
- **The dwarven lock.**
  - Three **dwarven keys** turn the walls guarding the exit stairs. Two come from the sub-level under the pits ("vertical access shaft"), the third from the silverware rack.
  - Each key used rotates the walls 90°.
- **Also on this level.**
  - A **Mace +3** behind a secret button, a **Dwarven Shield +1**, and scrolls of **Cure Serious Wounds**, **Dispel Magic** and **Flame Blade**.
  - The **Stone Ring**, which is reached later from Level 7.
- **Exits.**
  - Stairs up to Level 5 at (25, 1) and (16, 22), plus (4, 0).
  - Stairs down to Level 7 at (14, 10) and (1, 20), plus (5, 6).
  - The **stone door** to Level 10 (Stone Ring) at (13, 10).

### 5.7 Level 7 — Drow Upper Reaches

You arrive in the north-west. The south-east half is reached only by looping through the inner parts of Levels 8 and 9.

- **The drow patrol.**
  - It meets you on arrival. Choose **Bribe** with a Kenku egg and they let you pass. They take **every** egg you carry, so carry just one.
  - Or fight them with the stairs behind you for a quick retreat. Drow paralyse, so keep Remove Paralysis memorised.
- **Fireball plates.** "It looks like these holes are scorched." Step on and off quickly. The fireballs can also kill drow standing in their path.
- **Skeletal lords.** They take half damage from edged and piercing weapons, so bring the **Mace +3**. A plate releases three of them from rooms that also hold the bones of **Ileria** (cleric NPC, poor stats).
- **The shelf of sacrifice** ("one sacrifice made... thank you for your donation"). Put a junk item on it and press the button to remove a wall. A **pit** nearby is a deliberate "leap of faith" down into the Level 8 inner area.
- **The cell block** ("one battle for glory", "fight for your freedom").
  - A button opens rows of skeletal-lord cells. Entering one cell opens its partner cell.
  - The cells hold banded mail, scrolls of **Lightning Bolt** and **Fear**, **two drow keys**, **two jeweled keys** and a **ruby key**.
  - GameBanshee notes that one cell's own button does nothing. Open it from its partner cell.
  - The ruby key opens the door to the **treasure vault**. Its three levers let you take **one** of: **Bracers of Defense +3**, the **Ring of Wizardry**, or **'Slicer'** (+3 short sword).
- **The portal hub.** Five stone doors face a small room at (12–14, 27–28).
  - North wall: Stone Necklace → Level 5, and Stone Medallion → Level 4.
  - West wall: Stone Holy Symbol → Level 11.
  - Stone Dagger → Level 9.
  - One door has no activator.
- **Special quest.** In the portal room, put a **stone activator** in each of the three niches. You receive three hint scrolls. Make sure you can get each activator back before you rely on it.
- **Also here.** Scrolls of **Fireball**, **Create Food**, **Slow Poison**, **Bless**, **Protection from Evil 10'** and **Remove Paralysis**. A **Ring of Protection +2**. A Luck Stone Medallion, which appears to do nothing.
- **Exits.**
  - Stairs up to Level 6 at (14, 10) and (1, 20).
  - Six stairs down to Level 8 at (22, 16), (28, 16), (11, 18), (12, 20), (15, 20) and (8, 28).
  - The hub portals.

### 5.8 Level 8 — Drow Outcasts (and the inner areas of Levels 8–9)

The quickest way into the main part of Level 8 is to jump into one of the pits on Level 7.

- **Pits and buttons.** Four buttons toggle four pits in a crossed pattern (button 1 → pit 3, 2 → 4, 3 → 1, 4 → 2, counting north to south). One plate holds a **Rock +1**. A **Wand of Lightning** sits on a shelf.
- **Choose one.** Two plates guard a mage scroll of **Ice Storm** and a set of **lock picks**. One plate walls off the picks, the other walls off the scroll. Take the scroll first.
- **Gauntlet of fire.** "Gauntlet of flame. Turn back!" Four plates in a hallway launch fireballs. Dodge them by sidestepping.
- **Hell hounds.** One plate shuts you in with them. Clear them first, then step on it. Another button releases four more.
- **Loot.**
  - The long sword **'Night Stalker'** +3, a flail (good against skeletons), and a **Ring of Sustenance**. GameBanshee says the ring does not stop hunger in this game.
  - The **Scepter of Kingly Might**, which is just a mace.
  - Scrolls of **Invisibility 10'**, **Hold Person**, **Protection from Evil**, **Cure Critical Wounds**, **Neutralize Poison** and **Prayer**.
  - Cursed **Plate Mail of Great Beauty −3**. Leave it.
- **Special quest.** A plate is wired to **12 empty dart traps**. Put a dart in each trap. Afterwards, stepping on the plate fires **Adamantite Darts +5** at you, ten of them in the DOS original, and you can collect them.
- **Inner areas of Levels 8 and 9** (reached by the Level 7 pit, by stairs, and by one-way teleporters). This is a knot of small key-locked rooms:
  - A shelf that turns **any key into a red gem** ("one key for one gem").
  - A shelf that turns **a red or blue gem into a jeweled key** ("one gem for one key").
  - **Drow, ruby and jeweled keys** for the locked doors.
  - A **Drow Bow**, a scroll of **Vampiric Touch**, a scroll of **Raise Dead**, a scroll of **Shield** and a Potion of Extra Healing.
  - A displacer beast or two.
- **Special quest (Level 9 inner).** Runes say the key "lies on the other side". **Throw an item over the runes.** It passes through the wall and hits a hidden button. The wall goes and **three Orbs of Power** wait behind it.
- **Exits.**
  - Six stairs up to Level 7 at (23, 16), (28, 16), (12, 18), (14, 20), (16, 20) and (8, 28).
  - Five stairs down to Level 9 at (20, 4), (18, 13), (18, 16), (19, 22) and (24, 23).
  - Stone doors at (6, 14) and (28, 20): to and from Level 10 (Stone Scepter).

### 5.9 Level 9 — Drow Lower Reaches

- **The donation door** ("be generous... donate sword, donate food, donate armor").
  - Put a weapon, a piece of armour or a shield, a ration, and an arrow, dart or rock on the four plates.
  - The door opens and two displacer beasts attack.
  - Taking a donation back closes the door, so donate junk.
- **Hall of thieves.** Walking down this hall makes your characters drop items onto shelves along the wall. A plate at the far end stops it ("you forgot something"). Then collect everything you lost.
- **Rust monsters.** Their touch destroys metal, magic weapons included. Use missiles and spells, and save first.
- **Glowing rocks.** Two **Rock +1**s are thrown at you in a dead-end corridor. Each one opens a small locked room ("the rock fits!").
- **Beohram's remains.**
  - Behind six illusory walls lie the bones of **Beohram**, a fighter despite his paladin holy symbol.
  - He carries **'Severious'** (+5 long sword, the best blade in the game), plate mail, a helmet and a shield.
- **Oracle of Devouring.** It identifies items but eats the Orb of Power.
- **Loot.**
  - Scrolls of **Stoneskin**, **Invisibility**, **Raise Dead** (two), **Detect Magic**, **Protection from Evil 10'**, **Cure Serious Wounds** and **Dispel Magic**.
  - A **Drow Shield +3** and a **Wand of Fireballs**.
- **Dart plates.** Let the darts hit you and pick them up, nine in all; they supply the Level 8 quest. The "Combination lock — be quick!" room fires magic missiles and is not a working puzzle.
- **Pit puzzle.**
  1. Throw an item north into the centre room, which removes the west wall.
  2. Throw an item west onto the plate behind it, which removes the south wall.
  3. Walk round to the far plate to close the pits.
- **Exits.**
  - Stairs up to Level 8 at (20, 4), (18, 13), (17, 17), (20, 21) and (24, 23).
  - Stairs down to Level 10 at (1, 12), (6, 26) and (6, 28).
  - The **stone door** to the Level 7 hub (Stone Dagger) at (29, 20).

### 5.10 Level 10 — Xanathar's Outer Sanctum

- **Mantis warriors** are fast and paralyse. Keep them out of melee range, and use the Adamantite Darts +5 here.
- **Tyrra** (elf ranger NPC). Her bones lie with a **skull key**, which opens a locked door on this level.
- **The three-lever wall.** A movable wall has three positions. To reach the room behind it, pull the south lever twice, then the west lever twice. The east lever twice puts it back.
- **Traps.** One button casts **Ice Storm** on you. Another, and the "welcome" runes, cast **Fireball** on you. A loose brick summons a mantis warrior behind you ("look behind you!").
- **Weapons on plates.** Three pressure plates hold a door open if you leave weapons on them ("stow yer weapons").
- **Shindia.** The drow who attacked the dwarves.
  - Choose **Hear her out** and she tells you that the cure for King Teirgoh is hidden in the *Room of Levers* on Level 11.
  - Either way she then leaves the game.
- **Prince Keirgar.**
  - He is chained here. **Free him**, take him (in your party) back to the dwarves on Level 5, and he tells them of the secret way into Xanathar's throne room.
  - Killing him, or letting him go, loses him for good.
- **The teleporter corridor.** Seven levers (L1–L7) each change where the teleporter beside them sends you. GameBanshee's shortcut:
  1. Step into T1 without touching L1. You arrive at L5.
  2. Turn around and step into T4. You arrive on a plate that switches all the teleporters off.
- **Loot.** Scrolls of **Neutralize Poison**, **Cone of Cold**, **Remove Paralysis**, **Cure Critical Wounds** and **Flame Blade**. A **Potion of Giant Strength**, a **Ring of Feather Fall**, a **Wand of Frost** and plate mail.
- **Special quest.** Empty the three shelves in the south-east room, then place a **Kenku egg** on each, finishing with the northernmost. Four mantis warriors appear. They are supposed to carry a **Ring of Feather Fall**, a **Ring of Sustenance** and **two Rings of Protection +2**, but drops vary (see [9.2](#92-gameplay-exploits-and-bugs)).
- **Exits.**
  - Stairs up to Level 9 at (1, 12), (6, 26) and (6, 28); one of them leads to a closed pocket with a scroll of Raise Dead.
  - Stone doors at (18, 27) and (24, 27): one to Level 8 (Stone Scepter), one to Level 6 (Stone Ring).
  - A **pit** down to Level 11, the only first-time route there.

### 5.11 Level 11 — Xanathar's Outer Sanctum, Lower

- **Mind flayers** paralyse the whole party at range. Monsters cannot open doors, so step through a door, close it and rest the paralysis off. Or keep Remove Paralysis ready. **Xorns** swarm the eastern maze; one square there is a safe spot they cannot enter.
- **The star rings** ("your fate lies in the stars"; "alignment must be true").
  - You land inside three concentric square walls around the portal block at (14, 11).
  - Each ring has a star on one wall and a button opposite. A button rotates its ring.
  - Line up the stars and the openings, and the outer ring opens on that side. You can open all four sides.
  - Leave the **south** quadrant for last, because its locked doors and the Level 12 portal are there.
- **Kirath** (half-elf mage NPC). His remains carry **Bracers of Defense +2**, the dagger **'Flicka'** +5, a **Ring of Protection +2**, a **Robe of Defense +3** and a stocked spellbook.
- **Key items here.** The **Stone Holy Symbol**, the **Stone Orb**, an **Orb of Power**, two **drow keys**, a **Wand of Lightning**, and scrolls of **Hold Monster** and **Raise Dead**. The east maze has **Banded Armor +3**, the long sword **'Slasher'** +4 and a **Rock +2**.
- **The Room of Levers.** Eight levers on the east wall, L1 (north) to L8 (south). Each lever also flips some of the others.
  - **Wand of Frost.** Set all eight levers **up** and a Wand of Frost appears on the shelf. From the starting position, clicking each lever once does this.
  - **Dwarven Healing Potion.** It sits on the same shelf. Take it; it is the cure for King Teirgoh.
  - **Special quest.** Put any **scroll** on the shelf, then set every lever **down except L2 and L7**. You get 10,000 XP and a clue scroll about "the greatest weakness of the most feared creature". From all-up, click L2, L3, L6 and L8.
- **The Wand of Slivias.** Take the **Dwarven Healing Potion** back to the dwarves on Level 5, using the Stone Holy Symbol portal and the Level 7 hub. They give you the **Wand of Slivias**, which is how the item is spelled in the game.
- **Exits.**
  - The stone door in the central portal block at (14, 11) leads to the Level 7 hub and needs the Stone Holy Symbol. Both Misra and GameBanshee place it where you land.
  - The stone door to Level 12 needs the Stone Orb. It is in the south quadrant, at (4, 28) on the map. GameBanshee adds that an Orb of Power is also needed.

### 5.12 Level 12 — Xanathar's Inner Sanctum

- **Opening rooms.** "Turn back, no trespassing... you were warned."
  - A lamp and a hidden button each remove a wall. Do both **before** stepping on the plate beyond, or it fires a fireball at you.
  - One plate shuts a door and sends four **golems** at you. One golem carries a **skull key**.
- **Teleport buttons.** Several buttons teleport you about the level. Some drop you into a wall niche from which you can only step forward or back.
- **Cursed pedestals.** Taking a potion swaps one of your small items onto the pedestal. Drop small items first, or skip them. A plain pedestal holds a second skull key.
- **The eye pedestals.** If the eyes see you pass between them, three golems are released. Cast **Invisibility 10'** first, or fight them for XP.
- **Room of the Spheres** ("stone for substance, potion for strength, sphere for animation").
  - Put Orbs of Power on the two empty pedestals so the floating eye vanishes, then one on its pedestal.
  - The room opens to the north.
  - A separate three-pedestal machine builds an extra golem from a rock, a Potion of Giant Strength and an Orb of Power. It is only worth doing for XP.
- **Loot.** Potions of Invisibility, Vitality, Extra Healing and Speed. A **Wand of Fireballs**, a **Wand of Magic Missile**, iron rations, and more Orbs of Power.
- **Xanathar.**
  - He offers you a chance to **Surrender**. Refuse: surrendering makes the party drop what it holds, and he attacks anyway.
  - He casts **Death**, **Cause Serious Wounds** and **Fireball**. His death and disintegrate attacks deal about 100 points.
  - **Do not trade blows with him.**
- **The intended kill.** Have a **mage** use the **Wand of Slivias** on him. Only mages can use it.
  - Each hit pushes him back a square and costs him his next action.
  - Drive him south into the **spike trap** at the end of his chamber ("you get spiked!"). Killing him that way is the twelfth Beholder Bonus.
  - It may take several attempts.
- **The fireball beam.** A fireball trap fires from the north when its light beam sees you ("light beam has been broken"). **Invisibility 10'** keeps you hidden, and using the wand does not break it. If a party member dies, the party becomes visible.
- **Afterwards.** The party is teleported out and hailed as heroes. If you completed all 12 Beholder Bonuses you also get the password screen, and the game returns to DOS. To import into *Eye of the Beholder II*, use the save you made **before** this fight.

---

## 6. Maps

**Provenance.** These maps were decoded for this guide from the game's own level files. The wall grid is `LEVELn.MAZ`, which gives four wall faces for each of the 32 × 32 squares. Each face value was classified using the level's wall-type table in `LEVELn.INF` (unpacked from `EOBDATA3–6.PAK`) and the engine's built-in door types (as recorded in ScummVM's EoB1 data tables).

**Cross-checks.**

- Stairs connect at identical coordinates on adjacent levels. For example, Level 1's two ladders down at (1, 5) and (18, 23) meet Level 2's two ladders up at the same squares, and the same holds for Levels 4↔5, 5↔6, 6↔7, 8↔9 and 9↔10.
- Stair and portal counts match the walkthrough. Level 7 has five portal faces at its hub, and two stone doors each on Levels 8, 10 and 11.
- Level 10 has stairs up but none down; its only way down is a pit.
- Levels 11 and 12 have no stairs at all.

**What is not shown.**

- **Movable walls** are drawn in their starting positions. This includes the rotating rings on Level 11, the moving-wall rectangle on Level 4, and every wall a button or lever removes.
- **Teleporters, spinners and invisible triggers** do not appear; they live in the level scripts, not the wall grid.
- **Buttons, levers, niches and wall writing** are not drawn either. They sit on wall faces.
- `+` marks a floor object without saying which kind: a pressure plate, a pit or a drain grate.

North is at the top. Coordinates are (x, y), with x counting from 0 at the left (west) and y from 0 at the top (north).

**Legend**

| Symbol | Meaning |
|---|---|
| `#` | Solid wall |
| `.` | Open floor |
| `D` | Door (closed or open; may be locked, stuck or one-way) |
| `i` | Illusory wall: looks solid, can be walked through |
| `<` | Stairs or ladder **up** (walk into the wall face) |
| `>` | Stairs or ladder **down** |
| `P` | Stone portal (stone door) on this wall block |
| `+` | Floor feature: pressure plate, pit or drain grate |
| `W` | Spider web blocking a corridor (Level 4); cut it to pass |
| `o` | Floor obstacle such as a pedestal (Level 12) |

### Level 1 — Upper Sewers

Down: (1, 5), (18, 23) — No stairs up: the entrance is blocked by rubble.

```
    0         1         2         3
    01234567890123456789012345678901
 0  ################################
 1  #..#############################
 2  #.##############################
 3  #.D.############################
 4  #.#.#..#########################
 5  #>#.D..#########################
 6  ################################
 7  ####################..##########
 8  ####################..##########
 9  ################...##..#########
10  ################.#...#.#########
11  ##########.#####D##.....########
12  ##########.###.....###..########
13  ##########.###D###D#.#D#########
14  #############..#...#.#+#########
15  ##########......#..#...#########
16  #############..##.#..#.#########
17  ##########...##.#.#..#+#########
18  ########.....+D...#D#...#.######
19  ########.#...##.##..##D#.+.#####
20  ########.#######...##...########
21  ######...........##.#...#.######
22  ######.#D##########..#.#..######
23  ######.#........+D>#.....#######
24  ######.#...###...#####D#########
25  ######.#...#.#.##......#########
26  #####...###.......##############
27  #####.......####################
28  #####...########################
29  ################################
30  ################################
31  ################################
```

### Level 2 — Middle Sewers

Up: (1, 5), (18, 23), (1, 29) · Down: (1, 3), (27, 4), (22, 22) · Stone portal: (7, 1)

```
    0         1         2         3
    01234567890123456789012345678901
 0  ################################
 1  #######P########################
 2  ###..#...######..#..############
 3  #>...D...#..####.#.#......######
 4  ###..##D##.#...#.#...#..#.#>.###
 5  #<...D...#.#.#.....##.#...##D###
 6  ###..#...#.#..#.##....#.##...###
 7  ######...#.###.....#.#...#.#.###
 8  ##.#######.#...#.#.#...#...#.###
 9  #####..###.#.##....###...###.###
10  #...D..#####....###...#.####.###
11  #...#..##....#....#...##.....###
12  ##.#####..#.##.##.##D#...#######
13  ##..D..#.#...#.....#.#...#.#..##
14  #####+####.#...#.#.#.#..####..##
15  ###..#.#.#...#...#.#.###...#####
16  ###....#..#######....#.D#..#..##
17  ########..#.......####.#...#..##
18  ####.#.D..#.#######.D..#########
19  ####D###..#.#...###.###.....####
20  ###..D.####.#...###.#.#.#+#+####
21  #.D..####.D.#...###D#.#++...####
22  ###..D.####.##.####.##>#+#.#####
23  ###..####....#...#<..D.+.#+#####
24  #.D..D.##.######.##.##.##..#####
25  ###D#####.#.......#D########...#
26  ###.####..#.#.#####.##.....#...#
27  ####+###.##...#.i......#.i.###i#
28  #.+....#....###i###.##.i.#...i.#
29  #<#+..####..##..###.##.....#####
30  ##+..+#+D...##..###..+##########
31  ################################
```

### Level 3 — Lower Sewers

Up: (1, 3), (27, 4), (9, 18) · Down: (8, 6), (8, 10)

```
    0         1         2         3
    01234567890123456789012345678901
 0  ################################
 1  #.D....#...###............#.D..#
 2  #.#....#.#.#.#.##########...#..#
 3  #<######.#####.#.#...#####.##..#
 4  ####.........#.#..#.#....#.<##D#
 5  ####.#.#####.#.##...###.##.#.#.#
 6  #..#.###>##..#...##.#....###.#.#
 7  #.##.#....##.###....#.##.#...#.#
 8  #....#.....#....#.#.#......###D#
 9  #.##.##....#.##.#.#..#.#####...#
10  #.##..##>###.#..#.##.#.D...D...#
11  #.##.#####.#.####D#...##########
12  #.##.........#....#.#.##########
13  #.######.#####....#.#.....#..###
14  #.#..#.#.#...######...###.D..###
15  #.#..#...#........###...#.###..#
16  #.#...#################.#..#...#
17  #.###.....#..........##.###..#.#
18  #.####..#<#D######D#.##.....#..#
19  #.####.#......#....#.#######...#
20  #...D..#.....##....#.........#.#
21  ########.....##....#...##.##.#.#
22  #.....##......#....#.####.##.#.#
23  ###.##..#######D####..###......#
24  #.#.#..##.......#..+#D##########
25  #.#.#.#...#.##.#.++++.+#.++++.+#
26  #...#.#.#.#.#..#....+..#.......#
27  ##......#.....##++.+.+.#++.+.+.#
28  #.####.##.#.#..#++...+.#.+.....#
29  #...#...#.#.##.#.+.+.++#.+.+.++#
30  #.#.D.#...#....#..+..++#.....+.#
31  ################################
```

### Level 4 — Upper Dwarven Ruins

Up: (16, 15), (16, 19) · Down: (4, 12), (11, 24) · Stone portal: (16, 0) — Webs (`W`) block several corridors. The `W` on the bottom edge is the wrap-around edge passage.

```
    0         1         2         3
    01234567890123456789012345678901
 0  ################P###############
 1  #.............D...D......##..#.#
 2  #.#####D#######...##.###D##..#.#
 3  #.#...#..++++.#...#..##..###W#.#
 4  #D###i#.#####..####..##..#.#.#W#
 5  #.....#.#..........##..###.#...#
 6  #.#D#.#.#..##..#.#..D..#.#.#.#.#
 7  #.D.D.#.#.#...#...#.###..W.#.#.#
 8  #.#D#.#.###.#####.#.D.####...#.#
 9  #.....#.#.....#.#.#.##..##.###.#
10  ###D###.#.....#.###.D...####..##
11  #...###.#.....#...#.####.#.#..##
12  #.##>##.#.....##.#..D..#.#.#W#.#
13  #.##.#..#D#D#D#..#.##..#..##.#.#
14  #.#..#.#..#.#..#.#.#.###.#.#...#
15  #.#..#.#..#.#..#<#.#...#.#.#.#.#
16  #.##D#.###...####...#D####.#.#.#
17  #.#..#.###...#....#.D..###.#.#.#
18  #.#..#.######..#######...#####.#
19  #.#..#.#...#...#<#...#...D+#...#
20  #.####.#...#...#.#...#...#.#.###
21  #.#..#.#...#...#.#...#####W#.#.#
22  #.D..#.#####..##D######....#.#.#
23  #.#..#.#..##..D.+#...##W#####..#
24  #.####.#..#>####.#.+.W..#...#.##
25  #.####.#D##.#..#.#...##.#.....##
26  #..............#######..W...#.##
27  ##D###D##D###D##.#####..#W###W##
28  #...#...#..##+.W.#.....#...#...#
29  #...#...#..#.#.#.#####.#...W.+.#
30  #...#...#..#.W...W.....#...#...#
31  ##############################W#
```

### Level 5 — Dwarven Ruins and Camp

Up: (4, 12), (11, 24) · Down: (25, 1), (16, 22) · Stone portal: (10, 4)

```
    0         1         2         3
    01234567890123456789012345678901
 0  ################################
 1  #.#..#..#..#.i.#..###...#>..####
 2  #.D..#..#.##.#.#..#...#i###.D..#
 3  ####.#..#.+++#...##.###.######.#
 4  #....#####P#####..#.i........#.#
 5  #...#...........#D####.....#D#.#
 6  ##D##..###i###..#.#.#...#..#.D.#
 7  #..#.###.....###....#...##.#####
 8  #..#..##.....#.....##......#####
 9  #D##D#..#...###.....#.#........#
10  #..i.D..#.....D..#..#####.####.#
11  #..###.##...###..#.##...###....#
12  #...<##.......#.#...##...i.....#
13  #D#####..#.#..#.#...##+#######i#
14  #..###...###...##...##+.i......#
15  #..#..#.......#..####...#.#i##.#
16  #..####..#.#..##...#..#.i.i..#.#
17  #.#......#.#.....#####..#.##.#.#
18  #i#..##D##D##D####...#..#....#.#
19  #.####...............##D######.#
20  #....###.+##.....#...#.........#
21  #....i.....#.###.##.##..########
22  #######....#..##>##.##.......###
23  #......#ii###.#####D#####....###
24  #.####.#...<#.#####.#...########
25  #.##.#.#..#######........D...###
26  #.......#.####....#.#.######.###
27  ####.#.......#D####.....D.##.###
28  #..#.###.##..#...##..##.####.###
29  #.##.#.#####.###.D..###..D...###
30  #....#.i.....######...#.########
31  ################################
```

### Level 6 — Lower Dwarven Ruins

Up: (4, 0), (25, 1), (16, 22) · Down: (5, 6), (14, 10), (1, 20) · Stone portal: (13, 10)

```
    0         1         2         3
    01234567890123456789012345678901
 0  ####<###########################
 1  ####.####...........###..<#....#
 2  ###...###.######D##D###.###.#..#
 3  ##.....##.D...##.##...#.#+#.####
 4  #.......#.##..#...#...#...D....#
 5  #D#####D#.#...#...#...###+#.#..#
 6  #+###>#+#.#################.####
 7  #####.###.................D....#
 8  ###.....###...............#.#..#
 9  #...#D#...#..######..##...#.####
10  #..#...#..#..P>...#..#####....##
11  #..#.+.#..#..###..#..#......#D##
12  #.+#...#+.#..######..#..##.#...#
13  #####D#####..........#+.##.#.+.#
14  #....................#.....#...#
15  #....................#.###..#D##
16  ########.#.##D########.#..###.##
17  ####...#.#.##.##.......#..#...##
18  ###.#..#.#.#####..#######.#.####
19  ###.##...#.########.......#.#..#
20  #>..#..##..#...####.#####.#.#..#
21  ####...#..##...####.##.........#
22  #######..####..#<.D.##D####D####
23  ##+....+###########D##....#.#..#
24  ##.############.....+#+++.#....#
25  ##+....+#.#####...+++#++++#+++##
26  #######.######.++++###+...#..+##
27  ##......######.#####++++#####+##
28  ##.#########.#.+++#.++####..#+##
29  ##....########...+#++.##++.+++##
30  ##....########....#.++.#......##
31  ################################
```

### Level 7 — Drow Upper Reaches

Up: (14, 10), (1, 20) · Down: (22, 16), (28, 16), (11, 18), (12, 20), (15, 20), (8, 28) · Stone portal: (12, 27), (13, 27), (14, 27), (11, 28), (15, 28) — The five `P` faces around the small room at (12–14, 28) are the stone-portal hub.

```
    0         1         2         3
    01234567890123456789012345678901
 0  ################################
 1  #......#...##........###########
 2  #..###.#.#.##.#.####.#..D...####
 3  #..###...#.#..#.#..#.#..###.####
 4  ######.###.#.#..#..D.#....#.D.##
 5  ##..+.+#.#...#..#..#.#..#.#.####
 6  ##.#.#.#.###########.#..#.#.####
 7  #..#.#.#.....D.......####.#..D.#
 8  #..#.#.#.###.####.####..#.+#.###
 9  #..#+.+..#.#.###...##...#.+#.D.#
10  #.##.###.#.#.D<#.#....####.#.###
11  #.#..#...#..####...###.....#.+.#
12  #.#..#...##......##....###..#..#
13  #.#######...####....###...#.####
14  #.#...###.#D########.D..#.#....#
15  #.#...###.#..#..+########.###..#
16  #.#.......#..#.#.#...#>##D##>###
17  #.####.##.####...#.###.##..#.###
18  #......##..>####...#.#.##..D.###
19  #.##......##########D#D######.##
20  #<##.#.##.##>.D>#....#.#......##
21  ####.#.##...####..##D#.#D#D#D###
22  #....#..##.####..#####.#.#.#.###
23  ####.##.##.#....#.#.##D##.#.####
24  #..........#.####D#D#...#D#D####
25  #.######.###.#.D....#...#....D.#
26  #..#.#...#...####D#D#...#D#D####
27  ##.#.#.###D#PPP##.#.#####.#.####
28  #..#.#.#>..P...P#####...########
29  #.##D#.###D#...#######.#########
30  #........#.....D.D.D.D.#########
31  ################################
```

### Level 8 — Drow Outcasts (with the Level 8 inner area)

Up: (23, 16), (28, 16), (12, 18), (14, 20), (16, 20), (8, 28) · Down: (20, 4), (18, 13), (18, 16), (19, 22), (24, 23) · Stone portal: (6, 14), (28, 20)

```
    0         1         2         3
    01234567890123456789012345678901
 0  ################################
 1  #####..................D.......#
 2  ######D#D#D#D##D##.##.########.#
 3  ######.#.#.#.#...#.##..D+....#.#
 4  #...#........#.#.#..>###.....#.#
 5  #...##########.#.#############.#
 6  #.###..........#...D....D...#..#
 7  #.#.....######.#.###.#.##...#..#
 8  #.#.##D#.##..#.#.#.#.#..#.+.#..#
 9  #.#.#.+...#..#...i.#.##.#.+.#..#
10  #.#.##.#.###########..#.########
11  #.#.#.....#...........#.....++.#
12  #.#.#.#.#.#.#############D##++.#
13  #.#.#.....#.#...##>..###...#++.#
14  #.#.##P##.#.#...#.##.###...#++.#
15  #...#...###.#D##+.###.########.#
16  ##.##...##..#...##>##D#<....<#.#
17  #+.###D###.#######.#..###D####.#
18  #..#.....#.#<......##.#.....#..#
19  ##.#.....#.###.###...##.....#..#
20  ##..##D###.###<#<###.###.#.#P..#
21  ##.+##.....#####.####.##...##..#
22  ##.###.###.##.##...>#D####.###.#
23  #..#.#.#.#....#...##...#>..#.#.#
24  #..#.D.D.#..#.#.####.#.#######.#
25  ##D###.######.#........##....#.#
26  ##.DDD........################D#
27  ######.###.###.......+D.##.....#
28  #....#..<#.###...######..D.#.#.#
29  #.##.#####.#..####...+D.##.#.#.#
30  #....D...D.#........######.....#
31  ################################
```

### Level 9 — Drow Lower Reaches (with the Level 9 inner area)

Up: (20, 4), (18, 13), (17, 17), (20, 21), (24, 23) · Down: (1, 12), (6, 26), (6, 28) · Stone portal: (29, 20)

```
    0         1         2         3
    01234567890123456789012345678901
 0  ################################
 1  #....D.....D...........##...####
 2  #.#######..###########D##D#.#..#
 3  #.#..#...###..#..#####....#.D..#
 4  #.#..#.#...D..D..D.#<.....#.#..#
 5  #.#....###########.###D##D#.####
 6  #.#D#####..#..#..#.##+.+#.#.#..#
 7  #.#.....D..D..D..D.###.##.#.D..#
 8  #.#.#.############.##+.+#.#.#..#
 9  #.#.#.############D###D##.#.####
10  #...###i.i.i##.###.....##.#...##
11  ###.....+.+...+.##.....##.###+##
12  #>##..#i.i.i##.i#########.+.#+##
13  #.############.#..<#...####.#+##
14  #.##########...#D###.#D#..#.#+##
15  ##+...#.#.#.+###.....#.#..#.####
16  #..+#.#.....#####.####.#.+D.D..#
17  #+.+#.#.....#####<#....####.#..#
18  ##i##.#.....####.##....#.##.#..#
19  #..D#.D.#.#.#.i#D##....###...#i#
20  #..##D########.D.#####.#.i...P.#
21  ###+..#...#..###.###<#D###...#.#
22  ###..##......###.###.#D####.##.#
23  ##############.D.....#..<##....#
24  ####..........#############.####
25  ####.########.###.D..D.#..#.#..#
26  ####.#>....##.#...#..#.#..D.D..#
27  ####.#####.##.#.#.####.#..#.#..#
28  ####.#>..#.#....#.#..#.####.####
29  ####.#####.#.####.#..D.####.#..#
30  ####.......#......####......i..#
31  ################################
```

### Level 10 — Xanathar's Outer Sanctum

Up: (1, 12), (6, 26), (6, 28) · Stone portal: (18, 27), (24, 27) — No stairs down. The way to Level 11 is a pit.

```
    0         1         2         3
    01234567890123456789012345678901
 0  ################################
 1  ################################
 2  ################################
 3  ################################
 4  ################################
 5  ################################
 6  ################################
 7  ################################
 8  ################################
 9  ####.######.......##############
10  #.......###.#####.##############
11  #.##.##.....#.+.#.#########..###
12  #<#.##.######...#.###...#.##.###
13  ###.....##..##.##.#.###.#....###
14  #######.##.##...#.#......#.#####
15  #.+.##......#####.####.###.#####
16  #..+#..#.##.....D...D.......####
17  #...##.#...###.########..##.####
18  ##D###...#..########D#D#..#.####
19  ##.#..##D####..#..#.....########
20  ##.............D..D.....#.....##
21  ##D#..##D####..#..#.....#.....##
22  #+.####......########D###.....##
23  #+.#..#.####...######.##########
24  #+.#..#......#..#...#.#.....####
25  ##.#.###.##.#####.#D#D#D#..#####
26  ##....<#.....#....#.....#...####
27  #######..###.#...#P.....P..#####
28  ##....<#...#.#.#..#.....#...####
29  ##...################.###..#####
30  ##...+................###...####
31  ################################
```

### Level 11 — Xanathar's Outer Sanctum, Lower

Stone portal: (14, 11), (4, 28) — The nested squares around (14, 11) are the three rotating star rings, drawn in their starting position.

```
    0         1         2         3
    01234567890123456789012345678901
 0  ################################
 1  #..####....#..........#...#...##
 2  #..D....##D#######..#.#...##...#
 3  #######.#....#...####D#D###..#.#
 4  #...###.#....#D#............#..#
 5  #.#.D.#.###############D###...##
 6  #...#.#.#...........#...#...#..#
 7  #######.#.#########.#...#.#..#.#
 8  #...###.#.#.......#.#D###..#...#
 9  #.#.##..#.#.##.##.#.#....#...###
10  #...##.##.#.#.+.#.#.####.##.#..#
11  ######.D#.#.#.P.#...#D.#.#...#.#
12  #...#####.#.#...#.#.##.#.#.#...#
13  #.#.D...#.#.#####.#.#..#.#####D#
14  #...###.#.#.......#.#.##.#.#...#
15  #######.#.#########.#.#..#.#...#
16  #...###.#...........#.#..#######
17  #.#.###.#############.####..#..#
18  #...###.D....#D#............#..#
19  #######.####...#.#########..#..#
20  ##....D.#..#####.#.......#####D#
21  ##...##.#..#####.D.#.#.#.D.....#
22  ##...##.D..D...###.......#####D#
23  #########..###.###########..#..#
24  #.......#..###.#..D......#..#..#
25  #.......######.#..##.....##D#..#
26  #..#D#..#....D.#######D##...####
27  #..#.#..#...##.#..###...#.###.##
28  #..#P#..#...##D#..D.#...#..#...#
29  #.......#...#...###.##D###.#...#
30  #.......#...#...###........#...#
31  ################################
```

### Level 12 — Xanathar's Inner Sanctum

Stone portal: (14, 11) — The large open area to the south is Xanathar's chamber.

```
    0         1         2         3
    01234567890123456789012345678901
 0  ################################
 1  #.#DDD.#...#..............D....#
 2  #......D...D.D..###D###D###.##.#
 3  #D#######D##....#.#.###D###.##.#
 4  #.######DoD####D#####.....D....#
 5  #.######...#....#...#.##########
 6  #.######...#....#...#D##...#..##
 7  #.#######.#########.#++D...D...#
 8  #.....+.#.........#.D++#...##..#
 9  #D###############D####D######.##
10  #.#.#...#...#...#.#.##.#.#..#.##
11  #..+D.#.D.#.#.P.#..+D#..+D+.#.##
12  #.#.#...#...#...#.#.##.#.#..#.##
13  #D###############D####D######.##
14  #.#..#...D.#....#.#..#.#..#....#
15  #.D..#.D.#.#....#.D..#.D..#....#
16  #.#..#.D.#.#....#.#..#.#..#o.o##
17  #.####.D.#.#....#.####.#####+###
18  #........#.#....#....#.....#####
19  ##########.##...####D#####..D..#
20  #.......#...#.....#...#..####..#
21  #.......#o.o#.....#...#.....####
22  #.......#...#.....#####........#
23  #.......##.##..................#
24  #........#.#...................#
25  #........#.#...................#
26  #........###...................#
27  #..............................#
28  #..............................#
29  #..............................#
30  #..............................#
31  ################################
```

---

## 7. Reference

### 7.1 Classes

| Class | Prime requisite | Hit die | Armour | Weapons | Notes |
|---|---|---|---|---|---|
| Fighter | STR | d10 | Any | Any | Extra attacks at high level. Exceptional strength. |
| Ranger | STR, DEX, WIS | d10 | Any (light armour needed to fight two-handed) | Any | Fights with a weapon in each hand without penalty in studded leather or lighter. Human, elf or half-elf only. |
| Paladin | STR, CHA | d10 | Any | Any | Human, lawful good. Disease immunity, better saves, a party-wide aura against evil, lay on hands (2 hp × level, daily), turns undead from level 3, cleric spells from level 9. Won't join a party with an evil member. |
| Cleric | WIS | d8 | Any | Blunt weapons only: mace, flail, staff, sling | Needs a holy symbol in hand to cast. Turns undead. |
| Mage | INT | d4 | None | Dagger, dart, staff | Needs a spellbook in hand to cast. |
| Thief | DEX | d6 | Leather only | Most | Picks locks. |

Multi-class combinations: Fighter/Cleric, Fighter/Thief, Fighter/Mage, Fighter/Mage/Thief, Thief/Mage, Cleric/Thief, Fighter/Cleric/Mage, Ranger/Cleric and Cleric/Mage. Which race may take which is in [2.1](#21-character-generation).

### 7.2 Classes and experience

These experience thresholds match GameBanshee's class pages figure for figure. GameBanshee continues the tables past level 10 (fighter 750,000 and 1,000,000 for levels 11–12; ranger 900,000 and 1,200,000; paladin 900,000 at 11; mage 375,000 at 11; thief 220,000 and 440,000 for 11–12). It also lists the hit dice: d10 for fighters, rangers and paladins, d8 for clerics, d6 for thieves and d4 for mages, with small flat gains instead of dice at the top of each table.

| Level | Fighter | Ranger / Paladin | Cleric | Mage | Thief |
|---|---|---|---|---|---|
| 1 | 0 | 0 | 0 | 0 | 0 |
| 2 | 2,000 | 2,250 | 1,500 | 2,500 | 1,250 |
| 3 | 4,000 | 4,500 | 3,000 | 5,000 | 2,500 |
| 4 | 8,000 | 9,000 | 6,000 | 10,000 | 5,000 |
| 5 | 16,000 | 18,000 | 13,000 | 20,000 | 10,000 |
| 6 | 32,000 | 36,000 | 27,500 | 40,000 | 20,000 |
| 7 | 64,000 | 75,000 | 55,000 | 60,000 | 40,000 |
| 8 | 125,000 | 150,000 | 110,000 | 90,000 | 70,000 |
| 9 | 250,000 | 300,000 | 225,000 | 135,000 | 110,000 |
| 10 | 500,000 | 600,000 | 450,000 | 250,000 | 160,000 |

**Spells per day.**

| Level | Cleric (by spell level) | Mage (by spell level) |
|---|---|---|
| 1 | 1 | 1 |
| 2 | 2 | 2 |
| 3 | 2/1 | 2/1 |
| 4 | 3/2 | 3/2 |
| 5 | 3/3/1 | 4/2/1 |
| 6 | 3/3/2 | 4/2/2 |
| 7 | 3/3/2/1 | 4/3/2/1 |
| 8 | 3/3/3/2 | 4/3/3/2 |
| 9 | 4/4/3/2/1 | 4/3/3/2/1 |
| 10 | 4/4/3/3/2 | 4/4/3/2/2 |

Cleric slots are before Wisdom bonuses.

### 7.3 Ability score tables

| STR | To-hit | Damage |
|---|---|---|
| 3 | −3 | −1 |
| 4–5 | −2 | −1 |
| 6–7 | −1 | 0 |
| 8–15 | 0 | 0 |
| 16 | 0 | +1 |
| 17 | +1 | +1 |
| 18 | +1 | +2 |
| 18/01–50 | +1 | +3 |
| 18/51–75 | +2 | +3 |
| 18/76–90 | +2 | +4 |
| 18/91–99 | +2 | +5 |
| 18/00 | +3 | +6 |
| 19 / 20 / 21 / 22 | +3 / +3 / +4 / +4 | +7 / +8 / +9 / +10 |

| DEX | Missile to-hit | AC |
|---|---|---|
| 3 | −3 | +4 |
| 4 | −2 | +3 |
| 5 | −1 | +2 |
| 6 | 0 | +1 |
| 7–14 | 0 | 0 |
| 15 | 0 | −1 |
| 16 | +1 | −2 |
| 17 | +2 | −3 |
| 18 | +2 | −4 |
| 19 | +3 | −4 |

| CON | HP per level (fighter types in brackets) |
|---|---|
| 3 | −2 |
| 4–6 | −1 |
| 7–14 | 0 |
| 15 | +1 |
| 16 | +2 |
| 17 | +2 (+3) |
| 18 | +2 (+4) |
| 19 | +2 (+5) |

| WIS | Bonus cleric spells (levels 1/2/3/4) |
|---|---|
| 13 | 1/–/–/– |
| 14 | 2/–/–/– |
| 15 | 2/1/–/– |
| 16 | 2/2/–/– |
| 17 | 2/2/1/– |
| 18 | 2/2/1/1 |
| 19 | 3/2/1/2 |

### 7.4 Spells

The game's spell list has 46 entries. Mage spells by level: 6 / 3 / 8 / 3 / 3. Cleric spells by level: 5 / 4 / 5 / 5 / 4.

**Three of them don't work in the PC game.** SSI's IBM data card states plainly: "There are no Stinking Cloud, Cloudkill, or Protection from Lightning spells in the game." The names are still in the program's spell list, which is why they appear below. Players agree: the CRPG Addict could not select Protection from Lightning, and the author of a fan patch removed a Stinking Cloud scroll because reading it crashed the game. Don't spend scroll-scribing or prayer choices on them. The same card adds that **Burning Hands hits every monster next to the party**, and that **Invisibility and Invisibility 10' Radius are not lost when a character is hit**. Invisibility 10' Radius ends character by character, not for the whole party at once.

**Mage**

| Lvl | Spell | Effect |
|---|---|---|
| 1 | Armor | The target becomes AC 6 until it has absorbed 8 + caster level damage. Doesn't stack with Shield. |
| 1 | Burning Hands | Hits every monster next to the party (IBM data card). 1–3 + 2 per caster level fire damage. |
| 1 | Detect Magic | Highlights magical items the party carries. |
| 1 | Magic Missile | Never misses. 2–5 damage, plus 2–5 per two caster levels. |
| 1 | Shield | Caster only. Blocks Magic Missile; AC 2 vs. thrown and AC 3 vs. fired missiles. |
| 1 | Shocking Grasp | Charges the hand: 1–8 + 1 per level on the next touch. |
| 2 | Invisibility | One target unseen. Not lost when the target is hit (IBM data card). |
| 2 | Melf's Acid Arrow | 2–8 per hit, with extra arrows at caster levels 3 and 6. |
| 2 | Stinking Cloud | Listed, but **not in the PC game** (IBM data card). A Stinking Cloud scroll is reported to crash the game. |
| 3 | Dispel Magic | Meant to remove spells affecting the party, such as holds. One player found it did nothing ([9.2](#92-gameplay-exploits-and-bugs)). |
| 3 | Fireball | 1–6 per caster level (maximum 10d6) to everything in the target square. |
| 3 | Flame Arrow | 3–30 damage (6–60 at level 10). |
| 3 | Haste | One target per caster level moves and attacks twice as fast. |
| 3 | Hold Person | Holds 1–4 humans, demi-humans or humanoids. |
| 3 | Invisibility 10' Radius | The whole party is invisible. Not lost when hit; it ends one character at a time (IBM data card). |
| 3 | Lightning Bolt | 1–6 per caster level (maximum 10d6); continues into the next square. |
| 3 | Vampiric Touch | 1–6 per two levels, gained by the caster as a temporary buffer. Not against undead. |
| 4 | Fear | Creatures in a two-square cone flee. |
| 4 | Ice Storm | 3–30 damage in a cross-shaped 3 × 3 area. Mind your own party. |
| 4 | Stoneskin | Blocks the next 1–4 + 1 per two levels physical attacks. |
| 5 | Cloudkill | Listed, but **not in the PC game** (IBM data card). |
| 5 | Cone of Cold | 2–5 per caster level over three squares. |
| 5 | Hold Monster | Like Hold Person but works on most monsters. Not undead. |

**Cleric** (P marks the five spells a 9th-level paladin can pray for)

| Lvl | Spell | Effect |
|---|---|---|
| 1 | Bless (P) | Party +1 to hit. Doesn't stack. |
| 1 | Cause Light Wounds | Touch, 1–8 damage. |
| 1 | Cure Light Wounds (P) | Heals 1–8. |
| 1 | Detect Magic (P) | As the mage spell. |
| 1 | Protection from Evil (P) | Evil attackers have a harder time hitting the target. |
| 2 | Aid | As Bless, plus 1–8 temporary hit points. |
| 2 | Flame Blade | Fiery sword in the caster's hand, about 7–10 damage per hit. |
| 2 | Hold Person | Holds humanoids in one square. |
| 2 | Slow Poison (P) | Delays poison until it can be cured. |
| 3 | Create Food & Water | Fills every food meter. |
| 3 | Dispel Magic | As the mage spell. |
| 3 | Magical Vestment | The caster's robe becomes AC 5, improving every three levels above 5th. |
| 3 | Prayer | A stronger Bless that also hinders enemies. |
| 3 | Remove Paralysis | Frees 1–4 characters from paralysis, Hold or Slow. |
| 4 | Cause Serious Wounds | Touch, 3–17 damage. |
| 4 | Cure Serious Wounds | Heals 3–17. |
| 4 | Neutralize Poison | Cures poison. Cannot revive someone already dead. |
| 4 | Protection from Evil 10' | Protection from Evil for the whole party. |
| 4 | Protection from Lightning | Listed, but **not in the PC game** (IBM data card); a player's cleric could not select it. |
| 5 | Cause Critical Wounds | Touch, 6–27 damage. |
| 5 | Cure Critical Wounds | Heals 6–27. |
| 5 | Flame Strike | 6–48 fire damage on the target square. |
| 5 | Raise Dead | Revives a dead non-elf. Chance based on Constitution. |

Level-5 cleric spells are out of reach for most parties (clerics need level 9). Raise Dead and Cure Critical are used from **scrolls**.

### 7.5 Weapons and armour

| Weapon | Hands | Damage vs. small/medium | Damage vs. large | Classes |
|---|---|---|---|---|
| Axe | 1 | 1d8 | 1d10 | Fighter, Thief |
| Flail | 1 | 1d6+1 | 2d4 | Cleric, Fighter, Thief |
| Halberd | 2 | 1d10 | 2d6 | Fighter, Thief |
| Long sword | 1 | 1d8 | 1d12 | Fighter, Thief |
| Mace | 1 | 1d6+1 | 1d6 | Cleric, Fighter, Thief |
| Short sword | 1 | 1d6 | 1d8 | Fighter, Thief |
| Staff | 2 | 1d6 | 1d6 | All |
| Dagger (thrown) | 1 | 1d4 | 1d3 | Fighter, Mage, Thief |
| Dart (thrown) | 1 | 1d3 | 1d2 | Fighter, Mage, Thief |
| Rock (thrown) | 1 | 1d2 | 1d2 | All |
| Spear (thrown) | 1 | 1d6 | 1d8 | Fighter, Thief |
| Bow + arrows | 2 | 1d6 | 1d6 | Fighter, Thief |
| Sling + rocks | 2 | 1d4 | 1d4 | Cleric, Fighter, Thief |

GameBanshee notes that daggers look like melee weapons but can only be thrown.

| Armour | AC adjustment | Classes |
|---|---|---|
| Robe | 0 | All |
| Leather armour | −2 | Cleric, Fighter, Thief |
| Scale mail | −3 | Cleric, Fighter |
| Chain mail | −5 | Cleric, Fighter |
| Banded armour | −6 | Cleric, Fighter |
| Plate mail | −7 | Cleric, Fighter |
| Shield | −1 | Cleric, Fighter, Thief |
| Helmet, leather boots | 0 | All |

GameBanshee notes that **Banded Armor +3 does not stack with Rings of Protection**. A character already wearing a +2 or +3 ring may be better off in plain plate mail.

### 7.6 NPCs

| Name | Race | Class (level) | Alignment | HP | Found | STR / INT / WIS / DEX / CON / CHA |
|---|---|---|---|---|---|---|
| Tod Uphill | Halfling | Thief (5) | CN | 32 | Level 1, as bones | 17 / 11 / 14 / 19 / 18 / 16 |
| Anya | Human | Fighter (4) | CG | 45 | Level 3, as bones | 18/59 / 5 / 11 / 14 / 16 / 9 |
| Taghor | Dwarf | Fighter (5) | NG | 45 | Level 4, wounded | 17 / 11 / 15 / 15 / 19 / 9 |
| Dohrum | Dwarf | Fighter (3) | LG | 28 | Level 5, dwarf camp | 18/29 / 13 / 11 / 16 / 17 / 14 |
| Ileria | Half-elf | Cleric (6) | LG | 52 | Level 7, as bones | 10 / 12 / 9 / 15 / 17 / 17 |
| Beohram | Human | Fighter (7) | LG | 55 | Level 9, as bones | 17 / 9 / 15 / 13 / 18 / 17 |
| Keirgar | Dwarf | Fighter (5) | NG | 45 | Level 10, chained | 18/92 / 15 / 15 / 12 / 19 / 15 |
| Tyrra | Human | Ranger (6) | CG | 45 | Level 10, as bones | 16 / 14 / 16 / 18 / 17 / 7 |
| Kirath | Half-elf | Mage (7) | N | 20 | Level 11, as remains | 11 / 17 / 13 / 18 / 8 / 12 |

Bones become an NPC only at the **dwarven cleric on Level 5** (choose *Resurrect Dead*). An NPC you turn away, or drop from the party, is gone for good.

### 7.7 Notable items and where they are

| Item | Level | Notes |
|---|---|---|
| 'Guinsoo' (+4 dagger) | 1 | Special quest: a dagger placed in the scroll shelf. |
| Dart +2 | 1 | |
| 'Backstabber' (+3 dagger) | 3 | |
| Wand of Magic Missile | 3 (pit sub-level), 6 (silverware rack), 12 | |
| Drow Cleaver (+3 axe) | 4 | |
| Ring of Protection +3 | 4 | |
| Ring of Feather Fall | 5 (greed puzzle), 10 | Prevents pit-fall damage. |
| Wand of Frost | 5, 6 (the mage), 10, 11 (lever room) | |
| Chieftain Halberd (+5, two-handed) | 6 | Special quest: the Kenku nest. |
| Mace +3 | 6 | Your anti-skeleton weapon. |
| Adamantite Dart +4 | 6 | |
| Dwarven Shield +1 | 6 | |
| 'Slicer' (+3 short sword) / Bracers of Defense +3 / Ring of Wizardry | 7 | Take **one** from the treasure vault. The Ring of Wizardry doubles a mage's 4th- and 5th-level spell slots and matters more in the sequels. |
| Ring of Protection +2 | 7, 10, 11 | |
| Adamantite long sword +1 | 7 | Dropped by drow. |
| 'Night Stalker' (+3 long sword) | 8 | |
| Wand of Lightning | 8, 11 | |
| Ring of Sustenance | 8, 10 | Reported not to work in this game. |
| Adamantite Dart +5 (×10) | 8 | Special quest: the dart traps. |
| Orbs of Power | 9 (inner, ×3), 11, 12 | Used at the oracles and in the Room of the Spheres. |
| 'Severious' (+5 long sword) | 9 | With Beohram's bones. |
| Drow Shield +3 | 9 | |
| Wand of Fireballs | 9, 12 | |
| 'Slasher' (+4 long sword) | 11 | |
| 'Flicka' (+5 dagger) | 11 | Kirath's remains. |
| Banded Armor +3 | 11 | |
| Robe of Defense +3, Bracers of Defense +2 | 11 | Kirath's remains. |
| Dwarven Healing Potion | 11 (Room of Levers) | Trade it to the dwarves for the Wand of Slivias. |
| Wand of Slivias | 5 (from the dwarves) | Mages only. Pushes Xanathar back. |

The junk items are the "of Adornment" jewellery, the Luck Stone Medallion, the Scepter of Kingly Might (a plain mace), the Wand of Stick, the Drow Boots and the Plate Mail of Great Beauty (cursed).

### 7.8 Key and gem bookkeeping

| Key or gem | Where it comes from | Where it goes |
|---|---|---|
| Silver keys (3) | Level 2 | Three silver locks on Level 2 |
| Gold key | Level 2 (shuttle wings) | One door on Level 2 |
| Silver keys | Level 3 (floor, flind, kuo-toa) | Level 3 keyhole plates and door |
| Red gems | Level 3 (two) | Level 3 gem doors |
| Blue gems (4) | Level 3 shelves | Level 3 cat's eyes; afterwards, Level 9 gem → jeweled key |
| Dwarven keys | Levels 4, 5, 6 | Locked doors on Levels 4–5; three for the Level 6 exit lock |
| Drow, jeweled and ruby keys | Level 7 cells; Levels 8–9 inner | Level 7 exit doors and vault; Levels 8–9 inner doors |
| Skull keys | Level 10 (with Tyrra); Level 12 (golem, pedestal) | Locked doors on Levels 10 and 12 |

---

## 8. Tips & strategy

- **Dance.** Fight in a 2 × 2 or larger open space. When a monster steps in front of you, attack, sidestep out of its line, turn to face it again and repeat. Monsters attack only straight ahead, so a well-timed dance means almost no damage. It is the single most important technique in the game.
- **Retreat through doors.** Monsters cannot open doors. Shut one between you and a pack to rest, cure paralysis, or split the group.
- **Close range is dangerous for casters.** A caster can't move until a spell animation ends. Cast from a step back, and never cast Ice Storm at a monster in the square next to you.
- **Undead.** Use blunt weapons (Mace +3, flail) against skeletal lords. Clerics turn undead automatically.
- **Paralysers** (drow, mantis warriors, mind flayers). Keep at least one Remove Paralysis memorised from Level 7 on. Kill at range where you can.
- **Rust monsters.** Missiles and spells only. Put away anything metal you care about.
- **Food.** Once a cleric has Create Food and Water you can stop worrying about rations. Keep five ordinary rations for the Level 5 pantry quest.
- **Hoarding plan.** Keep daggers (Levels 1–2), Kenku eggs (Levels 6, 7 and 10), darts (Level 8), blue gems (Level 9 inner) and one spare scroll (Level 11).
- **Count keys before using them.** Keys are consumed, so a key spent early can leave an optional area locked later.
- **Identify for free.** Carry spare Orbs of Power back to the Level 4 Oracle of Knowledge, which doesn't consume them.
- **Before Level 12.** Have Invisibility 10' memorised, the Wand of Slivias in a mage's hand, healing scrolls and potions, and a fresh save **outside** the throne room.
- **Common mistakes.**
  - Drinking unidentified potions; one is Potion of Poison.
  - Picking up cursed junk (the greed puzzle axe and sling, Plate Mail of Great Beauty).
  - Spending the Level 5 dwarven key.
  - Losing the Stone Dagger.
  - Carrying all your Kenku eggs into the drow bribe.

---

## 9. Cheats & exploits (no trainer needed)

**[Verified]** means confirmed by two independent sources, or by this repo's own inspection of the game files. **[Reported]** means one source only. Version caveats are noted where known.

### 9.1 Built-in cheat codes, debug modes and launch switches

- **No cheat codes, debug keys or developer menu are known for the DOS version.** A search of `EOB.EXE`'s text turned up no debug or cheat strings, and a second round of web searches for this guide found none either. The Preferences menu offers only Tunes, Sounds, Bar Graphs and Mouse, and there is no difficulty setting. "Eye of the Beholder" cheat-key lists online belong to *Eye of the Beholder III*, a different engine. The DOS EoB1 entries on cheat sites are executable hex patches, which are out of scope here. **[Verified]** (game files; cheat-site listings)
- **MODIFY at character creation.** After rolling, **MODIFY** lets you set each ability score directly, up to your race and class maximum (the racial maxima are in [2.1](#21-character-generation)). Combined with RE-ROLL, it gives you a party of 18s and 18/00 strength. The CRPG Addict calls it the same attribute modifying the Gold Box games allow; a commenter describes "maxing all my characters with the modify function". **[Verified]** (`EOB.EXE` chargen buttons RE-ROLL / MODIFY / KEEP; CRPG Addict post and comments)
- **Launcher options.** `START.EXE` asks for graphics mode (CGA, Tandy, EGA, VGA), sound device and mouse use, then chains `INTRO.EXE` and `EOB.EXE`. No other command-line switches are documented. **[Verified]** (game files)
- **The "Beholder Bonus" password.** Complete all 12 special quests (Levels 1–11 plus killing Xanathar in the spike trap). The ending then shows "Congratulations on completing all 12 Beholder Bonuses", your party's names, and a four-hex-digit **password** before dropping to DOS. Nobody has documented what the password was for; the usual guess is an SSI promotion that never ran. **[Verified]** (strings in `EOB.EXE`; LP Archive; GOG forum thread)

### 9.2 Gameplay exploits and bugs

**Exploits**

- **The combat dance (AI blind spot).** Monsters attack only straight ahead, and so does your party. Step in, strike, sidestep, turn, repeat, and most fights cost no hit points. A CRPG Addict commenter: "If you're taking damage fighting kobolds… you're not making use of the combat engine." **[Verified]** (GameBanshee gameplay notes; CRPG Addict)
- **Monsters can't open doors.** Close a door between you and pursuers to rest, recover from paralysis or heal. Doors that close on a monster don't crush it; the door simply shuts behind it. **[Reported]** (GameBanshee, Level 11; CRPG Addict for the crushing note)
- **Free healing and resurrection.** The dwarven cleric on Level 5 heals the party and raises the dead for nothing, needing only a rest between uses. Two players report that raised characters do **not** lose the point of Constitution the manual says they should. **[Verified]** for the free service (GameBanshee; CRPG Addict). **[Reported]** for the missing Constitution loss (CRPG Addict post and a commenter).
- **Respawning kenku for XP.** On Level 6 the kenku keep respawning in certain areas. Several players farmed them for levels before going deeper. One closed the doors to the spawn areas, wandered elsewhere, then reopened them to find fresh packs. **[Reported]** (CRPG Addict post and comments, several players)
- **Bribe the drow with one egg.** On Level 7, choose *Bribe* and hand over a Kenku egg to avoid the opening drow fight. The drow take every egg you carry, so carry only one. **[Verified]** (GameBanshee Levels 6 and 7; Shanil Misra's hint file)
- **Four potions from the Level 4 key room.** Opening each of its four doors in turn, with the other three shut, makes a Potion of Healing appear each time. **[Reported]** (GameBanshee)
- **Key ↔ gem converters (Levels 8–9 inner).** One shelf turns any key into a red gem ("one key for one gem"), the other turns a red or blue gem into a jeweled key ("one gem for one key"). GameBanshee says the gem-to-key shelf is repeatable, so spare gems become keys for every jeweled lock. **[Reported]** (GameBanshee; the shelf messages themselves are in the level files)
- **Sequence breaks.**
  - The Level 10 pit drops you straight into Level 11, skipping that level's wall puzzle.
  - A speedrunner reportedly skipped all the side quests and the Wand of Slivias and killed Xanathar with weapons alone.
  - The CRPG Addict notes that **killing the dwarves** also yields the wand, instead of curing the king.
  - **[Reported]** (GameBanshee; CRPG Addict, citing the speedrun)
- **XP concentration.** Experience is split among living party members. The speedrun above let three of four characters die so all experience went to one. **[Reported]** (CRPG Addict)
- **The "ghost party".** If your last survivor is *dropped* (Game Options → Drop Character) instead of killed, the game carries on with nobody alive. You can still pick up items and throw them at enemies. The LP Archive player used this in the Xanathar fight. **[Reported]** (LP Archive). Drop Character itself is a real menu option **[Verified]** (game files).
- **Luring Xanathar into his own trap.** Besides the wand-and-spike-trap method, one player killed Xanathar by luring him into the fireball beam on Level 12 and letting it hit him. **[Reported]** (LP Archive)
- **Invisibility vs. the fireball beam.** Invisibility 10' keeps Level 12's fireball beam from seeing you, and using the Wand of Slivias doesn't break it. A dead party member makes the party visible again. **[Verified]** (GameBanshee; LP Archive)
- **Mantis-ring reloads.** The Level 10 special quest's four mantis warriors are scripted to carry Feather Fall, Sustenance and two Protection +2 rings, but often drop only some of them. Reloading and repeating sometimes gets all four. **[Reported]** (GOG forum, posters who examined the level script). A Steam post quoted on the GOG forum guesses that the drops fail when the game already holds too many items. The suggested remedy is to eat spare food, drink unneeded potions and read unneeded scrolls before the fight. Nobody has tested this; the poster gave no threshold.

**Bugs and version differences**

- **Dart quest reward varies.** The Level 8 quest gave 10 Adamantite Darts +5 in one poster's DOS original but usually 7 in the GOG release. **[Reported]** (GOG forum)
- **Broken cell button.** One Level 7 cell's button does nothing; open that cell from its partner cell. **[Reported]** (GameBanshee)
- **One-way stone door.** The Level 10 → Level 8 stone door arrives at a door that doesn't work back. **[Reported]** (GameBanshee)
- **Level 9 dart plates.** Missed darts don't reach the room they are meant to land in, and one plate never fires. **[Reported]** (GameBanshee)
- **Spells that aren't in the game.** Stinking Cloud, Cloudkill and Protection from Lightning are in the spell list but, in SSI's words on the IBM data card, "There are no Stinking Cloud, Cloudkill, or Protection from Lightning spells in the game." One player's cleric could not select Protection from Lightning (CRPG Addict). A fan-patch author removed a Stinking Cloud scroll because it crashes the game (GOG forum). **[Verified]** that the three spells are absent (data card; CRPG Addict). **[Reported]** for the scroll crash.
- **Dispel Magic** is reported to affect nothing in the game. **[Reported]** (CRPG Addict)
- **The dwarven cleric stops raising the dead.** Two players found that the Level 5 cleric kept saying he needed to rest and never recovered, so he could resurrect only once. The workaround: leave for another level and come back, and he is ready again. **[Reported]** (GOG forum thread *Bugs in EOB1*, 2023, quoting a Steam post; one poster confirmed the workaround). Another poster in the same thread had no trouble raising the dead with a full party; the game asks which member to drop.
- **Missing features.** Fighter/thief backstabbing is reported not to be implemented, and the Ring of Sustenance doesn't stop hunger in this game. **[Reported]** (CRPG Addict comment; GameBanshee)
- **Item duplication.** None is documented for the DOS version. A second round of web searches for this guide (GOG forums, cheat databases, general searches for EoB1 dupes, rations, party-swap and "ghost" tricks) turned up nothing beyond what is listed above. The common "load a character, strip their gear, drop them, reload" dupe belongs to the Gold Box games, which keep separate character files. *Eye of the Beholder* keeps the whole party in its one save file, has no "add character" command, and dropped characters cannot be recovered. **[Verified]** that EoB1 has no character-file loading (game files; CRPG Addict). The "duplicate an item" recipes on cheat sites are hex edits of the *Eye of the Beholder II* save file, copying the code of the item in one hand into the other hand slot, so they are out of scope here. The EoB1 entries on cheat-engine sites are memory editors.

### 9.3 Save and file tricks

- **Make your own save slots.** The game has exactly one save file, `EOBDATA.SAV` in the game folder, and you can save anywhere. Copy that file elsewhere (`EOBDATA.SAV` → `L05-before-greed.SAV`, and so on) to keep several restore points. Copy a backup back in before choosing *Load Game in Progress*. The CRPG Addict backed up his save for the same reason, worried about corrupting his only slot. **[Verified]** (one save filename in `EOB.EXE`; CRPG Addict)
- **Save file architecture (`EOBDATA.SAV`).** `EOBDATA.SAV` has no container or compression header. Slot 0 starts immediately at offset `0x0000`. The party block consists of exactly six contiguous 243-byte (`0x00F3`) character records (totaling 1,458 bytes / `0x05B2`), followed by the current dungeon level ID and active item state. The game loads this party block verbatim into its data segment in live memory and writes it back on save without checksums. **[Verified]** (`EOB.EXE` party loader; `EyeOfTheBeholder1Trainer` `CharacterFormat`):
  - `+0x00`: Slot index (`0..5`).
  - `+0x01`: Active flag (`1` = occupied/active, `0` = empty).
  - `+0x02`: Name (10-byte null-terminated ASCII string).
  - `+0x0D`–`+0x1A`: Six ability scores stored as `[modified, base]` byte pairs: Strength (`+0x0D`), exceptional Strength % (`+0x0F`), Intelligence (`+0x11`), Wisdom (`+0x13`), Dexterity (`+0x15`), Constitution (`+0x17`), and Charisma (`+0x19`).
  - `+0x1B` / `+0x1D`: Current and maximum HP (single bytes; 0 or less = unconscious/dead).
  - `+0x24`: Food saturation meter (0–100; decreases with steps and resting).
  - `+0x27` / `+0x29` / `+0x2A`: Class, race, and alignment enum bytes.
  - `+0x32`–`+0x3A`: Experience points stored as three 32-bit LE integers for multi-class progression.
  - `+0x42`–`+0x44`: Class levels (three single bytes).
  - `+0x48`–`+0xF2`: Carried inventory (27 packed 6-byte item records covering hand slots, quiver, pouch, and backpack).
- **Save-scumming.** **[Verified]** (standard save-reload mechanics; GameBanshee). Save before:
  - pressure-plate gauntlets (Levels 7, 8 and 9);
  - rust monsters;
  - the greed puzzle;
  - Raise Dead attempts (success is partly random);
  - Xanathar.
  Reload the Level 10 mantis quest for the full set of rings.
- **Re-rolling.** RE-ROLL as often as you like, then MODIFY to taste ([9.1](#91-built-in-cheat-codes-debug-modes-and-launch-switches)). **[Verified]** (`EOB.EXE` chargen buttons)
- **The shipped sample party.** The IBM data card's "Getting Started Quickly" tells you to load the included *Save Game In Progress* from the first menu to learn the interface. It is the `EOBDATA.SAV` that ships in the game folder; the copy this repo's trainer was checked against holds a level-3 paladin called MAX and a ranger called AXEL. Your first save overwrites it, so copy it elsewhere first if you want to keep it. **[Verified]** (IBM data card; the shipped save file)
- **Playing under ScummVM instead of DOSBox.** ScummVM runs the original DOS data files. Its engine has extras that the original program lacks, so treat them as an emulator feature, like DOSBox's speed keys. **[Verified]** (ScummVM source code, `engines/kyra/gui/debugger.cpp`)
  - From the main menu, its debug console can **import** an original `EOBDATA.SAV` into a ScummVM slot.
  - In play, it can **save back** to the original format with `save_original`.
  - It can print the current level as an ASCII map (`print_map`) and show your position (`show_position`).
  - It can move the party (`set_position`) and open or close the door in front of you (`open_door`, `close_door`). The code warns that invalid positions "may cause problems". Back up first, and treat those two commands like trainer features.
- **Keep a pre-Xanathar save for the sequel.** *Eye of the Beholder II* imports a party from an EoB1 save, but the game doesn't save after the victory. Keep the save you made just before the final fight. **[Reported]** (GameBanshee Level 12; Wikipedia confirms the import exists)
- **DOSBox speed.** Combat runs in real time on the emulated CPU clock. DOSBox's own cycle keys (**Ctrl+F11** slower, **Ctrl+F12** faster) slow everything down, which buys reaction time for dancing and dodging fireballs. This is an emulator feature, not a game cheat. **[Verified]** (standard DOSBox cycle keys)
- **DOSBox key mapping.** GameBanshee suggests mapping WASD-style keys to the keypad with DOSBox's mapper (**Ctrl+F1**): W→8, S→2, A→7, D→9, Q→4, E→6, plus the reverse mappings. Create your characters first, because the remap also affects name entry. **[Reported]** (GameBanshee)

For direct memory/save editing, see the [Eye of the Beholder trainer](../EyeOfTheBeholder1Trainer/README.md).

---

## 10. Sources

**This repo and the game files**

- **The game files.** `START.EXE` (version string, launcher menus) and `EOB.EXE` (camp and chargen menus, copy-protection prompt, party-size message, Beholder Bonus ending, item-name spellings). `EOBDATA1–6.PAK`: per-level monster sets, `LEVELn.MAZ` wall grids, and `LEVELn.INF` wall-type tables and in-level messages. This guide's maps were decoded from these.
- **The trainer's own material.** `EyeOfTheBeholder1Trainer/README.md` and `AGENTS.md`, and `src/.../Game/SpellBook.cs` (the 46-spell list, which agrees with GameBanshee). The game folder also holds the trainer's local notes (`docs/ReverseEngineering.md`, `docs/StrategyGuide.md`).
- **Shanil Misra ("the Great"), *Hints and spoilers for Eye of the Beholder I*.** A Usenet-era hint file, kept locally as `spoilers.txt` and hosted at RPG Gamers: <https://rpggamers.com/walkthrough/eye-of-the-beholder>.

**Web**

- **ScummVM.** `devtools/create_kyradat/resources/eob1_dos.h` (engine wall-flag presets, chargen start levels, racial maxima): <https://github.com/scummvm/scummvm/blob/master/devtools/create_kyradat/resources/eob1_dos.h>. Also `engines/kyra/engine/eobcommon.cpp` (door wall types).
- **GameBanshee, *Eye of the Beholder* section.**
  - Walkthrough by level: <https://www.gamebanshee.com/eyeofthebeholder/walkthrough/gameplaynotes.php> and the `level-01` … `level-12` and `level-0809-inner` pages.
  - NPCs, classes, races, ability scores, spells, bestiary, weapons, armour and item locations: <https://www.gamebanshee.com/eyeofthebeholder/>.
- **The CRPG Addict.**
  - *Game 189: Eye of the Beholder (1991)*: <https://crpgaddict.blogspot.com/2015/05/game-189-eye-of-beholder-1991.html>
  - *Made it this Far*: <https://crpgaddict.blogspot.com/2015/05/eye-of-beholder-made-it-this-far.html>
  - *Final Rating*: <https://crpgaddict.blogspot.com/2015/06/eye-of-beholder-final-rating.html>
  - Each of these includes its comments.
- **LP Archive, *Eye of the Beholder Trilogy*, Part 12.** Xanathar, the ghost party, the ending: <https://lparchive.org/Eye-of-the-Beholder-Trilogy/Update%2012>
- **SSI, *Eye of the Beholder* IBM PC and Compatibles Data Card** (1991). The keyboard command list, keypad layout, copy-protection timing note, the sample save, and the notes on missing spells, Burning Hands, Invisibility and resting: <https://www.mocagh.org/ssi/eob-refcard.pdf>
- **GOG forum.**
  - *EoB1 special quests (spoiler alert)*: <https://www.gog.com/forum/forgotten_realms_collection/eob1_special_quests_spoiler_alert>
  - *EotB 1 regen items / stone dagger*: <https://www.gog.com/forum/forgotten_realms_collection/eotb_1_regen_items_stone_dagger>
  - *Bugs in EOB1?* (2023): the dwarven-cleric bug and the mantis-ring item-count guess: <https://www.gog.com/forum/forgotten_realms_collection/bugs_in_eob1>
  - *Note: copy protection in these games* (2016–2025): where the EoB1 check is asked, and the GOG/ScummVM reports: <https://www.gog.com/forum/forgotten_realms_collection/note_copy_protection_in_these_games>
  - *Copy protection* (2015, page 2), including the GOG staff reply on the EoB check: <https://gog.com/forum/forgotten_realms_collection/copy_protection>
  - *Unofficial patch 1.9 for Eye of the Beholder*: the crashing Stinking Cloud scroll and the "no copy protection on GOG" report: <https://www.gog.com/forum/forgotten_realms_collection/unofficial_patch_19_for_eye_of_the_beholder/post6>
- **GameBanshee class pages** (experience and hit-dice tables): <https://www.gamebanshee.com/eyeofthebeholder/classes.php>
- **ScummVM source**, `engines/kyra/gui/debugger.cpp` (the EoB debug-console commands): <https://github.com/scummvm/scummvm/blob/master/engines/kyra/gui/debugger.cpp>
- **RPG Gamers, Otto von Chaos Ultra, *Special Quests in Eye of the Beholder*:** <https://rpggamers.com/walkthrough/eye-of-the-beholder-4>
- **Wikipedia, *Eye of the Beholder (video game)*.** Credits, platforms, release dates, sequel import: <https://en.wikipedia.org/wiki/Eye_of_the_Beholder_(video_game)>

**Confidence legend**

| Tag | Meaning |
|---|---|
| **[Verified]** | Two independent sources agree, or the game's own files show it. |
| **[Reported]** | One source only. It may be version-specific. |

**Caveat.** The walkthrough's room-by-room details come mainly from GameBanshee, cross-checked against Shanil Misra's hint file and the text messages inside the level files. Where those disagree, the game's own text and item names win. For example, the wand is spelled **Slivias** in the game, and the sword is **'Severious'**.
