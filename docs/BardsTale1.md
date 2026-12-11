# The Bard's Tale: Tales of the Unknown, Volume I — Clue Book & Strategy Guide

*Interplay Productions (designed and programmed by Michael Cranford) / Electronic Arts, 1985 · Covers: the IBM PC MS-DOS port (1987, `BARD.EXE` with `.TPW` character files) running under DOSBox. The Apple II, Commodore 64 and Amiga versions play the same quest. The NES version is a different game. The 2018 remaster has its own guide, [BardsTaleTrilogy.md](BardsTaleTrilogy.md).*

> **Spoiler levels.** Sections 1–4 are spoiler-light. Section 5 (Walkthrough) and the maps in section 6 are full spoilers. Section 7.6 (riddle answers) and section 9 also give solutions away.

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

| | |
|---|---|
| **Setting** | Skara Brae, a walled city frozen in endless winter by the evil archmage **Mangar the Dark** |
| **Genre** | First-person, turn-based party dungeon crawler in the tradition of *Wizardry* |
| **Party** | Up to **6 characters** plus a **special slot** ("S") for one summoned, illusory or recruited monster |
| **Classes** | 10: Warrior, Paladin, Rogue, Bard, Hunter, Monk, Conjurer, Magician (choosable at creation), plus Sorcerer and Wizard (reached by changing class) |
| **Races** | 7: Human, Elf, Dwarf, Hobbit, Half-Elf, Half-Orc, Gnome |
| **Magic** | 79 mage spells in four arts (Conjurer, Magician, Sorcerer, Wizard), seven spell levels each, cast by typing a 4-letter code; plus 6 bard songs |
| **World** | The 30 × 30 city and **16 dungeon levels**, each a 22 × 22 grid: Wine Cellar (1), Sewers (3), Catacombs (3), Harkyn's Castle (3), Kylearan's Tower (1), Mangar's Tower (5) |
| **Goal** | Find a way into Mangar's Tower, climb its five levels and kill Mangar. This lifts the winter. |

**What kind of game it is.** *The Bard's Tale* is above all a combat-and-mapping game. The story fits on a page. Most of your time goes on fighting your way up the levels, drawing maps on graph paper and collecting the handful of quest items that open the next dungeon. Riddles are answered by typing words, and most answers are written on walls somewhere else in the game. The manual says outright that mapping is your job. Section 6 of this guide does it for you.

**The quest in one paragraph.** Drink wine at the Scarlet Bard tavern and the barkeep sends you to his cellar. Below it are three levels of sewers, where a magic mouth tells you the name of the Mad God, **Tarjan**. That name gets you into the catacombs under his temple. On their lowest level the undead Witch King holds a jewelled **Eye**. In Harkyn's Castle you collect the **Crystal Sword** and the **Silver Square**. You then set the Eye into a golden statue, which wakes as the Mad God. Defeating him sends you into Kylearan's walled tower. There you kill a Crystal Golem with the Crystal Sword, take the **Silver Triangle**, and meet the good wizard Kylearan, who gives you the **Onyx Key** to Mangar's Tower. The tower adds the **Silver Circle**, a seven-word password and a figurine of Thor. At the top, the three silver shapes open the way to Mangar.

### Version notes

- **IBM PC (MS-DOS), 1987.** Rebecca Heineman, credited then as Bill "Burger" Heineman, says she wrote "all ports to other platforms". The IBM command summary card itself credits the programming to **Troy Worrell**, with illustrations by Todd Camasta, music by Dave Warhol and data compression by Jay Patel. The port supports **keyboard, mouse or joystick** and, through `SETUP`, composite/TV, RGB, EGA or Tandy displays (IBM card). It uses PC-speaker sound. The DOS, Amiga and Mac versions let you pick spells with the mouse from a named list, while other versions make you type the code. RPGClassics' version comparison praises the DOS port's near-instant loading and criticises its palette and speaker noise.
- **Same quest on all home computers.** RPGClassics' PC shrine notes that its information is "also correct for the other home computer versions, but not the NES version". Its puzzle coordinates match the 1986 *Clue Book* and Interplay's own solution text.
- **NES (1991)** is effectively a different game: two mage classes, different items and dungeon contents. Strategy guides written for it, including some posted as "PC" walkthroughs, do not apply.
- **The 2018 *Bard's Tale Trilogy* remaster** (Krome Studios / inXile) rebuilt the game but kept its dungeon layouts and puzzles. It adds a bank, a casino and other conveniences. See [BardsTaleTrilogy.md](BardsTaleTrilogy.md).

### Running it today

- **Getting the DOS version.** The PC release of inXile's 2004 *The Bard's Tale* came packaged with the original trilogy (Wikipedia). Otherwise you need an original copy.
- **DOSBox.** Mount the game folder and run `BARD.EXE`. Defaults are fine.
  - `Ctrl+F11` / `Ctrl+F12` lower and raise emulated CPU speed. Raising it speeds up combat text.
  - In combat, the **`<`** and **`>`** keys slow down or speed up message scrolling, and the space bar skips to the next message (IBM card).
- **Installing from the original disks** (IBM card). On a hard disk: `A:INSTALL C:`, then `CD\BARDTALE` and `BARD`. Run `SETUP` once to pick the display type. Floppy players first make a character disk with `COPYCHAR`; a hard-disk install creates it in the `BARDTALE` folder automatically. Either way the character disk starts with the ready-made **\*ATEAM** party.
- **Saving** works only in the **Adventurer's Guild**. Your characters are written to disk as individual `.TPW` files in the game directory, one per character, 109 bytes each. Section 9.3 covers backing them up.
- **Copy protection.** The IBM card says the 3½-inch release "is unprotected" and tells you to play from a copy; the 5¼-inch instructions also have you copy both disks before play. The CRPG Addict, playing the DOS version, reports that the **Review Board** asks a question at level-up which can only be answered from the **city map printed in the package**. Section 6.1 reproduces the city layout. Treat that question as *Reported*: a dedicated search for this guide found no second description of it, and its exact wording is not documented in any source used here.

---

## 2. Getting started

### 2.1 The Adventurer's Guild

You start in the Guild on **Main Street**, on the east side of town. The Guild is the only place where you can:

- create characters,
- form, reorder or break up a party,
- save to disk.

Each time you **leave** the Guild, the clock jumps to the next morning. Both the Apple II card and the IBM card say so; the IBM card adds that the Guild is the safe place to spend the night.

The manual describes a **pre-built party** called `*ATEAM`, outfitted with starter gear. It is fine for learning the controls. The manual itself advises replacing it with a party built for the later dungeons.

### 2.2 Creating characters

1. Choose a **race**. The race sets the minimum ("genes") of each attribute. The game then adds a random amount ("luck").
2. If you dislike the roll, **re-roll** as often as you like. Then choose a class and a name. On the PC the name can be up to **14 characters** (IBM card).
3. Attributes run from 1 to 18. The manual's *Tips from the Underground* say which 17s and 18s matter:

| Attribute | Effect |
|---|---|
| **ST** Strength | Extra melee damage for fighters |
| **IQ** Intelligence | Bonus spell points for magic users |
| **DX** Dexterity | Harder to hit and strike first; fighters get bonus armour class, but Bards do not |
| **CN** Constitution | Bonus hit points for everyone |
| **LK** Luck | Resisting evil magic; lets Rogues survive a trap they set off |

One PC player's rule of thumb (bardstale.de compendium): keep re-rolling until the five attributes total **at least 69** and the character shows **29+ hit points**.

**Race and class combinations** (RPGClassics PC shrine):

| Race | Cannot be | Strengths (manual) |
|---|---|---|
| Human | — (any class) | All-rounder |
| Elf | Hunter | Slight, "very inclined to magic" |
| Dwarf | Conjurer, Magician | Extremely strong and healthy; excellent fighters |
| Hobbit | Paladin, Hunter | Nimble and dexterous; the natural Rogue |
| Half-Elf | Paladin, Hunter | Elven looks with added human size and strength |
| Half-Orc | Paladin, Bard, Monk | Large, goblin-like, tough |
| Gnome | Paladin, Bard | Dwarf-like but more magically inclined |

### 2.3 The classes in brief

| Class | Role | What matters (manual) |
|---|---|---|
| Warrior | Front line | Uses nearly every weapon; **one extra attack per round every 4 levels** after 1st |
| Paladin | Front line | Most weapons, plus a few only they can use; multiple attacks later; **greatly increased resistance to evil magic** |
| Hunter | Front line | **Critical hits** that kill outright, improving with level |
| Monk | Front line | Fights best unarmed and unarmoured; AC improves with level. The manual calls him "perhaps the best fighter of all after he reaches the 6th level" |
| Bard | Fighter / support | Plays six songs, one per experience level, before needing a drink at a tavern. Needs an instrument equipped |
| Rogue | Utility | Hides in shadows, finds and disarms traps. The Conjurer's **TRZP** spell also disarms traps, so many parties skip him |
| Conjurer | Starting mage | Creation, fire, light, healing, levitation, teleport (APAR) |
| Magician | Starting mage | Enchanting objects: weapon and armour buffs, light, Scry Site, Phase Door, **Restoration** |
| Sorcerer | Advanced mage | Illusions and perception (Mind Jab, Mind Blade, illusory monsters, Second Sight). Needs spell level 3 in one other art |
| Wizard | Advanced mage | Summoning and binding demons and undead. Needs spell level 3 in two other arts |

### 2.4 Recommended party

Only the **first three party members can melee or be hit in melee**. Slots 4–6 can act only with spells, songs and items. Build for that.

| Slot | Classic build (RPGClassics) | Alternative |
|---|---|---|
| 1 | Paladin (or Warrior) | Dwarf Warrior |
| 2 | Monk | Paladin |
| 3 | Hunter | Monk |
| 4 | Bard | Bard |
| 5 | Conjurer | Magician |
| 6 | Magician | Conjurer |

Over the game you will turn the two mages into a Sorcerer, a Wizard and eventually an **Archmage**: a mage who knows all seven levels of all four arts. Several players advise replacing one fighter with a third mage before Mangar's Tower.

### 2.5 The first hour

1. **Garth's Equipment Shoppe** (Main Street, north of the Guild).
   - Use **Pool gold** to put the whole party's gold on one character.
   - Buy armour and weapons for the three front-liners first.
   - Mages need little at this stage. The bard can wait for an instrument until you go underground.
2. **Fight near a temple.** Pick on single monsters and small groups, then heal at a temple. A *Barbarian* gang will wipe out a level 1–2 party, so **run**.
3. **The samurai guardian.** The statue on Rakhir Street, guarding the Scarlet Bard, comes to life as a **Samurai** when attacked.
   - One PC player reports **170 XP per kill**.
   - It returns each time you leave the Guild, which makes it the classic early grinding spot (section 9.2).
4. **Advance.** Visit the **Review Board** (Trumpet Street, next to the Sinister Inn) at 2,000 XP for level 2. It is closed at night.
5. **Recharge.** **Roscoe's Energy Emporium** (corner of Grey Knife and Serpentskin streets, north-west of the Gran Plaz) refills spell points at 15 gold per point. Spell points also come back on their own in daylight in the city.
6. **When to go underground.** Once the monsters roaming the streets at night are no longer a threat, try the **Wine Cellar**: order **wine** at the Scarlet Bard. The manual's own advice is sewers first, then catacombs, then castle, and not to try the catacombs before level 9.

---

## 3. Controls

The tables below follow the official **IBM, Tandy and compatibles command summary card** (Electronic Arts; scan at the Museum of Computer Adventure Game History). Every menu also works with the **mouse** or a **joystick**: click an option in the white requester, or type its first letter. Where a character must be picked, click the name in the cast list or type the party position (1–6). Keys the IBM card does not list are marked "Apple card" or with the player source that reports them.

**Exploring** (city and dungeons):

| Key | Action | Source |
|---|---|---|
| **↑ ↓ ← →** | Move forward / back, turn left / right. You can also point into the view window with the mouse: the pointer becomes an arrow showing where you can go (ahead, round corners, into buildings, through doors); click to go | IBM card |
| **C** | Cast a spell: pick the caster, then click the spell code in the list or type it and press Return. **F1–F6** pick the caster by party position in one step | IBM card |
| **B** | The Bard plays one of his six tunes while travelling. The function key matching the Bard's position does the same | IBM card |
| **P** | Start a fight between party members (needed against possessed or doppelganger members) | IBM card, CRPG |
| **A** / **D** | **A**scend / **D**escend through a portal (dungeons only). Ascending needs a levitation spell in effect; dropping without one hurts | IBM card |
| **?** | Name of the street you are on and the time of day | IBM card |
| **N** | New marching order: type the character for slot 1, then slot 2, and so on (with a mouse, click a name and then its new position) | IBM card |
| **T** | **Time out**: toggles pause on and off. Use it while you map — otherwise time and spell durations keep running | IBM card, CRPG |
| **U** | Use an item (torches, for example, only work once activated) | IBM card |
| **V** | Sound on/off | IBM card |
| **Space** | After the first part of a message, show the next part at once | IBM card |
| **1–6** | View a character. You get **Trade Gold**, **Pool Gold** or **Continue**; Continue shows the equipment list, from which you **T**rade or **D**rop an item, or **E**quip by pressing the item number | IBM card |
| **K** | Kick open the door ahead. The IBM card lists no kick command; walking forward through doors with the arrow keys or mouse is presumably enough there (unconfirmed) | Apple card |
| **Z** | Summons a **Stone Elemental** into the special slot (PC only; section 9.1). Not on the IBM card | CRPG, RPGC, BT.de |

The Apple II card's letter movement (**I**/**J**/**L**) and **E** for "go up" are Apple keys; the PC uses the arrow keys and **A**/**D**.

**Combat menu** (each character, each round):

| Key | Action |
|---|---|
| **F** / **R** | Fight this round / try to Run (not always successful; the CRPG Addict reports about 75 %) |
| **A** | Attack the first or second monster group in melee (party slots 1–3 only) |
| **D** | Defend: lowers the chance of being hit |
| **P** | Attack a party member |
| **U** | Use a magic item (it must already be equipped) |
| **B** | Bard song (one round's worth; Bards only) |
| **C** | Cast a spell: click the code in the list, or type it and press Return |
| **H** | Hide in shadows (Rogues) |
| **`<`** / **`>`** | Slow down / speed up the message scroll |

**In the Guild** (the IBM card's Main Menu; it is only available there):

- **Add a member** — add characters or a saved party (party names start with `*`). Click a name, or highlight it with the up/down arrows and press Return.
- **Remove a member** — takes the character out of the party **and saves him to disk**.
- **Create a member** — race, class, name (up to 14 characters); re-roll until you like the statistics.
- **Delete a member** — the character is gone for good.
- **Save Party** — saves the party *name* and line-up under one `*NAME`; it does not save the characters' progress.
- **Leave Game** — yes/no, then back to DOS.
- **Enter the City** — leave the Guild and play.

The Apple II card arranges the same functions differently (an **E**xit key and a **D**isk sub-menu with **C**reate, **S**ave, **D**elete and **L**eave).

---

## 4. How the game works

### 4.1 Time, day and night

- The game runs in **real time**. Pause with **T** while you map.
- At night, nastier monsters roam the streets, spell points stop regenerating, and **Garth's and the Review Board close**. The temples stay open.
- Spell points regenerate **in the city in daylight**. They do not regenerate in dungeons unless you stand on a regeneration square or carry a Mage Staff.

### 4.2 Combat

- Up to **four monster groups** of up to **99 each**. Only the **first two groups** can melee you or be meleed.
- Only party slots **1–3** fight hand to hand. Slots 4–6 are hit only by spells and breath.
- **Initiative** comes mostly from Dexterity, with luck, level and class also counting. Against breath weapons and casters, the side that acts first usually wins.
- Dead characters are shuffled to the back of the party. Treasure and XP are split among the survivors.
- **The special slot.** It holds a summoned creature (INWO, INOG, LESU, figurines, the Z-key elemental), an illusion (Sorcerer "Wind" spells, which vanish if a foe disbelieves them) or a volunteer. You cannot control it. Monsters tend to attack it first, so it shields your front line.
  - If you attack a real (non-illusory) special, it turns hostile.
- **Doppelgangers** can join your party disguised as one of your members. DIIL reveals them. Party attack (**P**) deals with them.
- **Undead and similar monsters** can age, drain levels, stone or possess characters.
  - Aged and stoned characters can be cured **only at a temple**.
  - **DISP** cures possession. **MIWP** drives a party member insane; the manual calls it "useful for possessions".

### 4.3 Experience and levels

Fixed and random fights give XP. You advance only when you ask the **Review Board** in person. The thresholds below are from the RPGClassics PC shrine (*Reported*):

| Level | Warrior, Paladin, Hunter, Bard, Rogue | Monk, Conjurer, Magician | Sorcerer | Wizard |
|---:|---:|---:|---:|---:|
| 2 | 2,000 | 1,800 | 7,000 | 20,000 |
| 3 | 4,000 | 4,000 | 15,000 | 50,000 |
| 4 | 7,000 | 6,000 | 25,000 | 80,000 |
| 5 | 10,000 | 10,000 | 40,000 | 120,000 |
| 6 | 15,000 | 14,000 | 60,000 | 160,000 |
| 7 | 20,000 | 19,000 | 80,000 | 200,000 |
| 8 | 30,000 | 29,000 | 100,000 | 250,000 |
| 9 | 50,000 | 50,000 | 130,000 | 300,000 |
| 10 | 80,000 | 90,000 | 170,000 | 400,000 |
| 11 | 110,000 | 120,000 | 220,000 | 600,000 |
| 12 | 150,000 | 170,000 | 300,000 | 900,000 |
| 13 | 200,000 | 230,000 | 400,000 | 1,300,000 |
| 14 | 400,000 | 460,000 | 800,000 | 2,600,000 |
| 15 | 600,000 | 690,000 | 1,200,000 | 3,900,000 |
| 16 | 800,000 | 920,000 | 1,600,000 | 5,200,000 |
| 17 | 1,000,000 | 1,150,000 | 2,000,000 | 6,500,000 |
| 18 | 1,200,000 | 1,380,000 | 2,400,000 | 7,800,000 |
| 19 | 1,400,000 | 1,610,000 | 2,800,000 | 9,100,000 |
| 20 | 1,600,000 | 1,840,000 | 3,200,000 | 10,400,000 |
| each level after 20 | +200,000 | +230,000 | +400,000 | +1,300,000 |

### 4.4 Magic

- **Spell levels.** Every magic user knows all **level 1 spells** of his art from the start. A new spell level is learned **at the Review Board, for gold**, once the character's experience level allows it (manual):

| Experience level | 1–2 | 3–4 | 5–6 | 7–8 | 9–10 | 11–12 | 13+ |
|---|---|---|---|---|---|---|---|
| Highest spell level | 1 | 2 | 3 | 4 | 5 | 6 | 7 |

- **Changing art.** A mage with spell level 3 or higher in his current art may change to another art at the Review Board.
  - His **experience resets to 0** and he starts again at level 1. He keeps his attributes, hit points, spell points and every spell he knows.
  - He can **never return** to an art he has left.
  - **Sorcerer** requires spell level 3 in one other art. **Wizard** requires spell level 3 in two other arts.
  - Several veteran guides advise taking each art to spell level 7 before moving on. You level back up quickly at the low end of the table, and you gain extra hit points, spell points and attributes on the way.
- **Archmage** is the informal name for a mage who has all seven levels of all four arts.
- **Spell-point costs** range from 2 (MAFL, STLI) to 22 (GRSU). The full list is in section 7.1.
- **Anti-magic squares** cancel active spells (light spells excepted) and stop casting.
- Some levels block **APAR** (teleport) or **PHDO** (Phase Door). Section 6 notes which.

### 4.5 The Bard

- A Bard can play **one tune per experience level**. After that his throat is dry until he drinks at a tavern (any drink works, from ginger ale at 1 gold upwards).
- A song played while **exploring** lasts a long time and carries on through later fights. A song played **in combat** lasts one round and has a stronger, shorter effect.
- Only one song plays at a time.
- The **Bardsword** reportedly removes the song limit (section 7.3).
- The manual: "Bard songs vary according to the difficulty of the dungeon. When the going gets tough, the Bard goes drinking." Its tip: *start a long-lasting song right before entering a tavern. It's like getting a free spell.*

### 4.6 City services and prices

| Service | Cost | Notes |
|---|---|---|
| **Temple** healing | 10 gold per hit point | Six temples, including the Thief Temple, Temple of Kiosk and Temple of 100 Blessings. The Mad God's temple does not heal |
| Temple cures (per character level, with a cap) | Old 300 (max 3,900) · Possessed 400 (5,200) · Poisoned 500 (6,500) · Insane 600 (7,800) · **Dead 900 (11,700)** · Stoned 1,120 (14,560) | A raised character comes back with 1 HP and keeps his gear, gold and XP (manual) |
| **Roscoe's** | 15 gold per spell point | Refills one caster completely |
| **Garth's** | Sells at list price, buys at half | Unlimited stock of basic gear. A unique item you sell stays in his stock only until someone buys it. Identifies unknown items for a fee. Open by day only |
| **Taverns** | Drinks 1–6 gold | Tipping the barkeep buys a rumour (below). Only the **Scarlet Bard** on Rakhir Street serves wine, and wine leads to the cellar |
| **Review Board** | Free to level up; gold to learn spell levels | Trumpet Street. Closed at night |

**Barkeep rumours by tip** (RPGClassics PC shrine):

| Tip (gold) | Rumour |
|---|---|
| 1–199 | "The guardian can be deadly." |
| 200–299 | "A taste of wine might turn to ready adventure." |
| 300–399 | "Look for the Review Board on Trumpet Street." |
| 400–499 and 700+ | "The gates cannot be scaled, but an entrance always exists." |
| 500–599 | "The Stone Golem has been spoken of twofold." |
| 600–699 | "The Spectre Snare can draw in even the mightiest." |

### 4.7 Dungeon features

- **Grid.** Every dungeon level is a 22 × 22 grid that **wraps**: walk off the north edge and you come back at the south edge, and likewise east and west. Levels go **down** in dungeons and **up** in towers and castles. Positions in this guide are written **E/N**: squares east and north of the level's south-west corner (0E 0N). This is the convention of Interplay's solution and the RPGClassics walkthrough. **Scry Site** (SCSI) or a Kiel's Compass tells you where you are.
- **Stairs** are invisible until you step on them. You are then asked whether to climb them.
- **Portals** are holes in the floor or ceiling that you can see. Going **up** needs a levitation spell (LEVI, MALE). Dropping **down** without levitation causes fall damage.
- **Teleport squares** move you without warning.
- **Spinners** turn you to a random facing without telling you. Use **MACO**, or Kiel's Compass, to know which way you face.
- **Darkness squares** cannot be lit by any spell or torch.
- **Anti-magic squares** cancel your spells.
- **Trap squares** and **trapped chests**: TRZP disarms everything within 3 squares ahead.
- **Magic mouths** speak hints or demand an answer, which you type.
- **Spell-regeneration squares** restore spell points. Two are listed in section 6.
- **Fixed encounters.** Set fights at fixed squares **come back each time you re-enter a level**, and so do the quest items (section 9.2).

### 4.8 Items

- Each character carries **8 items**. Only one item of each type (weapon, shield, armour, helm, gloves, instrument, ring, figurine, wand, misc) can be equipped.
- An item that a class can never use is marked in its view screen.
- **There are no cursed or bad items** (manual). Equip everything you find to learn what it does.
- Items that "cast" a spell are used with **U**. Figurines summon a monster into the special slot.
- Keep a slot free on several characters, or you will not be able to pick up treasure. Quest items cannot be dropped.

---

## 5. Walkthrough

The dungeons must be done in this order, because each one holds what you need for the next:

| # | Dungeon | Entrance | You must get |
|---|---|---|---|
| 1 | Wine Cellar + Sewers 1–3 | Order **wine** at the Scarlet Bard (Rakhir Street) | The Mad God's name, **TARJAN** (Sewers 2) |
| 2 | Catacombs 1–3 | Temple of the Mad God, east side of the Gran Plaz; say **TARJAN** | The **Eye** (Catacombs 3) |
| 3 | Harkyn's Castle 1–3 | North-west corner of the city, through a statue-guarded courtyard | **Crystal Sword** (C1), **Silver Square** (C2), defeat the **Mad God** (C3) |
| 4 | Kylearan's Tower | Only via the Mad God's teleport | **Silver Triangle**, **Onyx Key** |
| 5 | Mangar's Tower 1–5 | Sewers 3 stairs into Mangar's courtyard, or the **Master Key** at the street gates; the **Onyx Key** opens the door | **Silver Circle** (M2), the seven words (M3), **Thor Figurine** (M4), **Mangar** (M5) |

Coordinates below are E/N on each level's own grid. The maps in section 6 show the walls, and their key tables list every special square. The **manual's level 9 guideline for the catacombs** is sound. For the end game, CRPG Addict readers advise arriving several levels above the minimum, typically after grinding the Berserkers (section 9.2), with high-level Magician and Sorcerer spells and at least one Wizard.

### 5.1 Skara Brae

- **Guardian statues** stand at gates on the streets. Walking into one asks whether you want to attack it. Fighting wakes the guardian (the RPGClassics PC walkthrough and the remaster's city data agree on these):
  - **Samurai** on Rakhir Street, north of the Scarlet Bard. The first one you meet, and a good XP source.
  - **Stone Giants** in the south-east, by the Temple of Kiosk and the Archmage Inn.
  - Three **Ogre Lords** on the west side, near Mangar's walls.
  - Around **Harkyn's Castle**: a **Stone Giant**, a **Grey Dragon** and two **Stone Golems**. One player reports the first castle guardian is easy (about 270 XP) "but the others are dangerous".
- **Sinister Street** (east side, running south) is enchanted. Walking it south toward the back gate loops you endlessly. Remember the name: it is a riddle answer in Kylearan's Tower.
- **The city gate** (west, on Westgate Street) is blocked by Mangar's winter.
- **The walled towers.** Kylearan's tower (north-east corner) and Mangar's tower (south-west corner) are behind locked iron gates. The way in comes later.

### 5.2 The Wine Cellar

*Entrance: order wine at the Scarlet Bard. Map: [6.2](#wine-cellar).*

- An easy level of dwarves, kobolds and mad dogs. It is good for early XP: one player reports up to 380 XP and 150 gold per fight at character level 5.
- The two doors marked "Rare wines" and "Fine wines" hold only monsters. There is one trap and one spinner.
- The **stairs down** to the Sewers are at **7E 18N**, in the north-west part of the cellar. The stairs back up to the tavern are at 0E 0N.

### 5.3 The Sewers (3 levels)

*Maps: [Sewers 1](#sewers-level-1), [2](#sewers-level-2), [3](#sewers-level-3).*

**Sewers 1.** You arrive at 7E 18N.

- Inscriptions to write down:
  - "Pass the light at night" (9E 21N)
  - "Golems are made of stone" (17E 7N)
  - "IRKM DESMET DAEM" (19E 10N). It has no known use; even the clue book's narrator can make nothing of it.
- A **spider statue** at 4E 9N fights you if you search the room.
- A teleport at 11E 6N sends you to 12E 16N.
- The **stairs down** are at **17E 14N**, past a patch of magical darkness.

**Sewers 2.** You arrive at 17E 14N.

- At **0E 4N** a beam of focused sunlight blocks the corridor. It burns anyone who passes **by day**. **Wait for night** ("pass the light at night").
- Just beyond, at **3E 4N**, a **magic mouth** tells you about **Tarjan**, a madman who made himself a god and "whose image is locked in stone until made whole again". That name is your key to the catacombs.
- Inscriptions:
  - "Thor is the greatest son of Odin" (12E 1N)
  - "Heed not what is beyond understanding" (18E 10N)
  - "There is no exit until the seven words are said" (10E 12N)
- A teleport at 17E 5N sends you to 20E 1N.
- The way down is by **portal** only, at **21E 11N** or **5E 21N**. Cast **LEVI** and use the descend command.

**Sewers 3.** You arrive under one of those portals.

- Inscriptions:
  - "Seek the snare from behind the scenes" (5E 0N)
  - "The hand of time writes and cannot erase" (7E 13N)
- Teleports: 17E 7N → 17E 11N, 15E 17N → 19E 3N, 13E 0N → 14E 10N. There is a spinner at 4E 10N in a dark patch.
- The 1986 *Clue Book* warns against "an evil place … at mid-point along the eastern wall".
- The long **stairs up at 17E 16N** come out **inside Mangar's courtyard** in the city. They are the back entrance to his tower. They are useless until you have the Onyx Key, but **remember them**. Interplay's solution suggests reaching them later by casting APAR in the Wine Cellar to **17E 16N, 3 levels down**.

### 5.4 The Catacombs (3 levels)

*Entrance: the **Temple of the Mad God** on the east side of the Gran Plaz. Choose to speak to the priest and say **TARJAN**. Maps: [Catacombs 1](#catacombs-level-1), [2](#catacombs-level-2), [3](#catacombs-level-3).*

**Catacombs 1.** You arrive at 0E 0N.

- This level is a survival test: big packs of skeletons, zombies, wights and ghouls. The fixed fights include 66 skeletons at 3E 12N, and 39–52 at 14E 6N and 19E 2N. Holy Water (**HOWA**) and Repel Dead (**REDE**) shine here.
- Inscriptions:
  - "Fifteen doors east and thou art there. On souls they feast in the dark one's lair." (18E 0N)
  - "The ancient witch king yet lives…" (21E 16N)
- **Stairs down at 16E 15N.**

**Catacombs 2.** You arrive at 16E 15N.

- **Avoid the Stasis Chamber at 0E 0N** (south-west corner). It freezes the party in time. The clue book says there is "no chance of escape".
- **Avoid the Soul Sucker at 21E 0N.** Interplay's solution: "You will not be able to defeat him at this stage … fortunately you don't have to."
  - The bardstale.de compendium adds that his passage has one-way doors: the way out is APAR, or PHDO facing north.
  - The same player found a sign at the passage's west end warning that you will "stay forever" if you go on, and again escaped with APAR.
- **Bashar Kavilor**, High Priest of the Mad God, waits in his chambers at **10E 12N**. He is a Master Sorcerer. His pet grey dragon **Sphynx** guards his treasure room at 6E 13N.
- A bodiless voice at 11E 11N recites: "To the tower fly, a mad one die, once lost the eye."
- **Stairs down at 11E 8N.**

**Catacombs 3.** You arrive at 11E 8N. **APAR and Phase Door do not work on this level.**

- The Witch King's area is reached only by **teleports**:
  1. Step on **21E 0N** (south-east corner). You land at 7E 10N.
  2. Make your way to **15E 21N**. You land at 17E 13N.
  3. Find King Aildrek's burial chamber at **20E 19N**.
- **King Aildrek, the Witch King**, is a **Spectre**: he hits hard and drains levels. Kill him and take the glowing **Eye** from among his treasure.
- The teleport at **19E 20N** returns you to the stairs at 11E 8N.
- Message in blood at 16E 20N: "Seek the Mad One's stoney self in Harkyn's domain."

### 5.5 Harkyn's Castle (3 levels, going up)

*Entrance: north-west corner of Skara Brae. Get past the courtyard statues, then enter from the courtyard on the castle's east side. Maps: [Castle 1](#harkyns-castle-level-1), [2](#harkyns-castle-level-2), [3](#harkyns-castle-level-3).*

Before you go: fill the special slot with the strongest monster you can summon. Interplay's solution recommends a Lesser Demon (**LESU**).

**Castle 1.** You arrive at 0E 0N.

- **Golems** stand guard at 6E 8N, 6E 10N, 13E 8N and 13E 10N. A **Jabberwock** has its lair at 21E 2N; the clue book's party skirted it.
- **The Crystal Sword** lies at **19E 0N**, in the south-east.
  - Its dead-end is reached from the **Jabberwock's lair** (21E 2N) through a secret door on the lair's south side, then 21E 1N, 21E 0N and west.
  - Beware the teleport squares at 20E 1N and 14E 7N. They drop you into the **Royal Jail Cell** (11E 0N), whose only exit is a corridor of hot coals (12E–17E 0N) that burns the party on every step.
- **Baron Harkyn's throne** is at 9E 14N, reached up three marble steps from 9E 13N.
  - When asked who sits, choose your **Bard**. A secret door opens toward the stairs. Anyone else gets hurt.
- **Six green-robed warriors** wait in the guard room ("Members only") at **16E 6N**. Kill them and take their **green robes**. They matter on level 3.
- The **Captain of the Guard**, a Master Ninja, waits at 9E 18N.
- The chamber at **15E 11N** is "filled with magical energy" and **regenerates spell points**.
- **Stairs at 0E 19N.** They look as if they go down but actually **ascend** (clue book). If the throne door is shut, PHDO or APAR also get you there.

**Castle 2.** You arrive at 0E 19N. **APAR and Phase Door do not work here.**

- **The wizened man** at **9E 9N** asks a riddle: *"Once man alive / Now living death / It drinketh blood / N' stealeth breath."*
  - Answer **VAMPIRE**.
  - Refuse to answer and he offers to fight you instead (he is a Master Sorcerer).
- Past him, the teleport at **10E 9N** drops you into the south-west corner, where the **Silver Square** floats at **0E 0N**.
- A **magic mouth at 19E 0N** recites an unfinished verse: *"Past warscapes fought by men long dead, and treasures lost on bloodied fields, the One God lifts his thorn-crowned head, and lays a strength on friendly …"*. Answer **SHIELDS** for the **Ybarrashield**: AC 3, and casts YMCA.
  - One older walkthrough says this mouth gives a "Magic Mouth" item instead; the official clue book says shield.
- Other teleports: 11E 5N → 10E 3N, 12E 17N → 6E 3N, 18E 5N → 4E 16N.
- The **portal up** is at **19E 19N** in the north-east. Levitate first.
  - The walls of the squares around it (18E–20E, 18E–20N) **shift as you step on them** ("Something is not quite right here"). Probe from different sides until a path opens.

**Castle 3.** You arrive at 19E 19N.

- **The old man** at **3E 5N** asks which tavern lies off (Night) Archer Street. Answer **SKULL TAVERN**. A wrong answer sets him and a pair of lesser demons on you.
- **The route to the south-east room** (RPGClassics):
  1. Step into the teleport field at **0E 6N**. You land at 10E 20N.
  2. Step at once onto **10E 21N**. You land at 20E 12N.
  - Or just cast APAR. It works on this level.
- **The Barracks** at **12E 5N** ("Official robes are required").
  - **Wear the green robes** and Harkyn's legions take you for one of their own and let you pass.
  - Without the robes you must fight **four groups of 99 Berserkers**. It is a brutal fight but a huge XP payout (section 9.2). Sorcerers' **MIBL** hits every group.
- Wall message at 3E 2N: "The Crystal Sword will leave the crystal guardian in many pieces."
- **The Mad God.** A 15-foot **gold statue** stands at **21E 1N**.
  - Approach it with the **Eye** in the party. The Eye floats into its empty socket and the statue wakes as **Tarjan, the Mad God**.
  - Kill him and you are **teleported inside the gates of Kylearan's Tower**, in the city's north-east corner.
  - Without the Eye the statue "appears harmless".

### 5.6 Kylearan's Tower (1 level)

*Map: [Kylearan's Tower](#kylearans-tower).* The whole level blocks **APAR and Phase Door**, and you must finish it to leave. **Back up your characters first** (section 9.3).

1. **Getting in.** You arrive in the courtyard north-east of the tower door. The clue book's "ritual" is one step **west**, then one step **south**, into the tower. Interplay's version is "go one step forward, turn right, then kick the door down".
2. **First teleports.** Inside (0E 0N), take the teleport at **19E 1N**, then the one at **19E 19N**. You land at 11E 12N.
   - Steer clear of **21E 1N**: it is a **stasis trap** that holds the party for a while.
3. **The golem riddle.** Two inscriptions (9E 10N and 13E 14N) describe a guardian made of earth whose name begins with "rock". At the magic mouth at **13E 10N**, "Name the one of cold, foretold twofold", answer **STONE GOLEM**. You are teleported to 9E 8N.
4. **The endless byway.** Enter the big **dark** area to the south. At the mouth at **12E 2N**, "Name the endless byway", answer **SINISTER**. A door opens near **1E 6N**; the clue book notes the door appears elsewhere, not where you stand.
   - If you leave and come back, you must answer again.
5. **The Silver Triangle.** Leave the dark area to the south-west, follow the long corridor into the second dark maze, and take the **Silver Triangle** at **2E 20N**, at its far north.
6. **The Crystal Golem** at **4E 1N**.
   - Unless the killing blow comes from the **Crystal Sword**, its shards re-form and attack again. Equip the sword on a front-rank fighter (Warrior, Paladin, Hunter or Bard can use it).
   - Interplay: "somebody has to have the crystal sword or he will reappear to block your exit."
7. **The serpent-way.** A voice at 5E 4N warns: "Beware the sting at the tail (south) of the serpent-way." Follow the long snake-shaped corridor. At its end, take the **west** door, **not** the south one.
8. **To Kylearan.** You reach rooms full of spinners and teleports; the way through is to the south-west. The teleport at **14E 18N** leads to the final corridor. **Kylearan** (17E 13N) turns out to be the good wizard. He gives you the **Onyx Key**, the key to Mangar's front door, and warns that "seeing is not always believing".
   - One step north (17E 14N) teleports you to the exit.

### 5.7 Mangar's Tower (5 levels, going up)

*Maps: [M1](#mangars-tower-level-1), [M2](#mangars-tower-level-2), [M3](#mangars-tower-level-3), [M4](#mangars-tower-level-4), [M5](#mangars-tower-level-5).*

**Getting in.**

- *Back door:* climb the stairs at **17E 16N on Sewers 3**. They bring you up inside Mangar's courtyard. Turn right and kick in the tower door.
- *Front gates:* the iron gates north and east of the courtyard open for the **Master Key**, bought on level 3.
- Either way, the tower door itself needs the **Onyx Key**. Without it a magic mouth says "Despised ones, none save Mangar may enter his demesnes."

**Mangar 1.** You arrive at 0E 0N.

- Inscription at 4E 4N:

  > Beyond the lie / Before the slip / A passage north / Will fake a trip / And upward go / To evil's grip / Yet not an inch / Will seem to dip

  It describes the way up: the **magic mouth at 20E 13N** ("Perseverance in all things") quietly **teleports you to the same square on level 2**. Your map will not look as if you moved, so note it carefully.
- Hazards:
  - a block of **spinners** at 18E–20E 8N–10N
  - a dark **"deathfield"** of harm squares (sign at 11E 12N)
  - teleports at 7E 6N → 7E 20N, 0E 18N → 0E 11N, and 8E 3N → 8E 2N
- APAR works on levels 1–3: you can teleport straight up to level 2 instead.

**Mangar 2.** You arrive at 20E 13N.

- A **magic mouth at 4E 15N**: "Two shapes yours, one's around; speak the shape and final found." Answer **CIRCLE** for the **Silver Circle**.
- The room at **15E 11N** "is reeking with magical energy": it **regenerates spell points**.
- Inscription at 15E 10N: "The Spectre Snare can catch a foe and bind him lest his spirit go…"
- Teleport 18E 4N → 8E 4N. A portal down at 21E 17N.
- **Stairs up at 11E 2N**, middle of the south side.

**Mangar 3** — the hardest maze. Phase Door does not work here, but APAR does. You arrive at 11E 2N. The corridors are dark, and there is a **Mongo** fight at every turn (eight fixed ones).

- **The Keymaster** at **19E 12N** sells the **Master Key** for **50,000 gold**.
  - One character must hold the whole sum, so pool your gold first.
  - The key opens the iron gates of both towers, so you can use Mangar's front gates from now on.
  - The clue book's party "collapsed in laughter" at a merchant in such a place, but paid.

**The seven words.** Each is hidden in an etched message on this level, and they must be spoken in order to the **magic mouth at 10E 4N**, one per prompt:

| # | Where etched | Clue | Word |
|---|---|---|---|
| 1 | 9E 7N | "Do not scry, the first is lie." | **LIE** |
| 2 | 13E 8N | "The One God's second is surely with." | **WITH** |
| 3 | 21E 15N | "…the third is passion if you have love and life." | **PASSION** |
| 4 | 19E 9N | "In all the land, the fourth is and" | **AND** |
| 5 | 11E 12N | "…his fifth is almost certainly be." | **BE** |
| 6 | 1E 19N | "…several are ancient but the sixth is forever." | **FOREVER** |
| 7 | 0E 21N | "…the first man is blessed and the last is damned." | **DAMNED** |

Answer all seven ("LIE WITH PASSION AND BE FOREVER DAMNED") and **stairs appear at 3E 9N**, slightly north-west of the mouth. This is the only way up. If you leave and return, you must repeat the password.

Also on this level:

- Teleports: 6E 3N → 14E 3N and 19E 10N → 7E 10N. Harm squares lie at 1E–3E 21N ("You smell burning coals…").

**Mangar 4.** You arrive at 3E 9N. APAR and Phase Door are blocked from here up. "Welcome to Mangar's crypt" (4E 8N).

The route, combining Interplay and RPGClassics with the level data:

1. Cross the dark zone to the teleport at **17E 10N**. It lands you at 15E 3N.
2. Fight your way east. **Two red dragons** sleep at **21E 8N**.
3. Beside them, the **magic mouth at 20E 9N** asks you to name the greatest son of Odin. Answer **THOR** for the **Thor Figurine**, which summons Thor into your special slot.
4. Take the teleport at **21E 10N**. It lands you at 20E 18N.
5. Take the teleport at **11E 16N**. It lands you at 2E 20N, in the north-west.
6. Step on **3E 20N**. **Every wall on the level becomes a door and every door a wall.** The layout maps the same; only the doors move.
7. From the teleport at 1E 20N, make your way through the new doors to the **portal up** in the far **south-west corner (0E 0N)**. Levitate and go up.

Optional: a large black coffin at **12E 8N** holds a **Vampire Lord** if you open it.

**Mangar 5.** You arrive at 0E 0N.

1. **Teleports** move you around the level: 2E 0N → 10E 0N; 21E 2N → 0E 16N; 16E 1N → 13E 1N; and 1E 11N, 4E 10N and 4E 12N all → 0E 15N. Aim for the wide area on the east side.
2. Hazards:
   - The magic mouth at **10E 1N**, "Death to those who would attack the mighty one!", blasts the party.
   - A spot at **20E 1N** can let an evil spirit **possess** a party member. Carry **DISP**.
3. **Mangar's treasure trove** at **0E 17N** is guarded by **two Black Dragons**. It is optional.
4. **The boiling pool** at **21E 10N**: dive in. It scalds a little and carries you to **10E 6N**.
5. **The shapes.** Walk north. At **10E 15N**, three shapes are etched on the north wall. With the **Silver Square, Circle and Triangle** in the party, a door appears ("You see farther… Passage has been granted").
   - Without all three you are turned away. The remaster's data sends you back to level 1.
6. **The hall of harm.** North of that door, the squares 10E 11N–14N hurt the party. Cast **REST** or FLAN at the end.
7. **Mangar** waits at **10E 20N** with **two Demon Lords** (fire breath) and **three Vampire Lords** (level drain, stoning touch).
   - Fill the special slot first. A Wind Dragon, Thor, or a Greater Demon draws their attacks.
   - Open with **MIBL**, DRBR and Mind Blade-type area spells. Keep a caster on **REST**.
   - Anti-magic (**ANMA**) or the Lucklaran song softens their spells and breath.
   - Interplay calls the fight "fairly easy" for a well-levelled party. The CRPG Addict needed many attempts with a thinner one.
8. **The Spectre Snare.** One square further north, **10E 21N** (the room just "behind the scenes" of Mangar's chamber, reachable east-and-north), a magic mouth asks what can bind the mightiest foes. Answer **SPECTRE SNARE**.
   - It is the game's most powerful item: it casts **SPBI** to bind a monster to your party, and has a critical-hit attack.
   - You can collect it before or after the fight. RPGClassics suggests getting it first.

**Victory.** Kylearan appears and congratulates you. Each survivor gets a **300,000 XP** bonus, and the party is returned to the Adventurer's Guild. The game does not end there: you can keep playing, and refight Mangar.

### 5.8 After the game

- Mangar can be fought again, and the levels and their fixed fights reset.
- *The Bard's Tale II: The Destiny Knight* continues the story. CRPG Addict readers discuss carrying Volume I characters and the Spectre Snare into it, but disagree on how useful the Snare remains there.

---

## 6. Maps

**Provenance.**

- **Dungeon maps (6.2).** The walls, doors and secret doors were **decoded from the level files of *The Bard's Tale Trilogy* (2018)**, which reproduces the 1985 levels. They were extracted by this repo's Bard's Tale I trainer and checked edge for edge against those files.
  - The remaster's special squares (stairs, teleports, mouths, item spots) land on the same squares as the coordinates in the 1986 *Clue Book*, Interplay's solution and the RPGClassics PC walkthrough. More than thirty coordinates in section 5 come from those sources, and all of them match. The one exception is a single Mangar 4 teleport, which one player's notes place at 0E 12N rather than 21E 10N.
  - They are not decoded from the DOS `BARD.EXE`, so a square here and there may differ from the 1987 PC build.
- **City map (6.1).** Decoded the same way from the remaster's city file. The remaster-only bank, casino and novelty houses are left out.
  - Cross-checks: the clue book says the Review Board is the second building on the left going south on Trumpet Street; the data has it there. The data also puts Roscoe's at the corner of Grey Knife and Serpentskin north-west of the Gran Plaz, the Mad God's temple on the plaza's east side, the Scarlet Bard on Rakhir Street in the south-east and Harkyn's Castle in the north-west, all matching the period sources.

**Reading the dungeon maps.**

- Each map is a 22 × 22 grid with **north at the top**. The **bottom-left square is 0E 0N**. There are no coordinate labels; count squares from that corner.
- Edges wrap around.
- Legend:
  - **pale grey line** = wall
  - **green line** = door
  - **amber dashed line** = secret door (cast LERE, GRRE or STSI to see it)
  - **amber solid line** = one-way door (the map does not show which way it opens)
- The maps show **walls only**. Stairs, portals, teleports, darkness and riddles are listed in the **key table** under each map.

### 6.1 Skara Brae (city)

Each square is two characters. **North is at the top**, x (east) runs left to right and y (north) is the row number. Street squares carry a two-letter street code.

```
       0  1  2  3  4  5  6  7  8  9 10 11 12 13 14 15 16 17 18 19 20 21 22 23 24 25 26 27 28 29
  29  [] [] [] [] [] [] [] [] [] [] [] [] [] [] [] [] [] [] [] [] [] [] [] [] [] [] [] [] [] []
  28  [] [] [] bh bh bh bh bh bh bh bh bh bh bh bh bh bh bh bh bh bh bh bh bh [] ## hs hs hs []
  27  [] [] bh bh [] ## [] [] [] [] [] gk [] [] [] [] [] sw [] [] [] [] [] bh bh GG hs KT hs []
  26  [] [] bh cy !! GG !! cy cy cy [] gk [] sw sw sw [] sw sw sw sw sw sw [] bh ## hs hs hs []
  25  [] bh bh ## ## ## cy cy TB cy [] gk [] sw [] sw sw sw [] [] [] [] sw [] bh [] ## GG ## []
  24  [] bh bh ## HC GG !! cy cy cy [] gk [] sw sw sw sw sw sw sw sw sw sw [] bh [] [] hs [] []
  23  [] [] bh ## ## ## GG ## [] [] [] gk [] [] [] [] sk [] [] [] sk sw [] [] bh [] [] hs [] []
  22  [] [] mk mk mk mk !! [] sk sk sk sk sk sk sk [] sk sk sk sk sk [] bs bs bs bs bs bs bs []
  21  [] mk mk mk mk mk mk [] sk [] [] gk RO [] sk sk [] [] [] [] sk [] tr [] [] ma [] [] [] []
  20  [] mk [] [] [] [] mk [] sk sk [] gk gk gk [] sk sk sk sk [] sk [] tr RB [] ma [] .. [] []
  19  [] dv dv dv dv [] mk mk mk mk [] [] [] gk [] [] [] [] sk sk sk [] tr SI [] ma .. .. .. []
  18  [] dv [] [] dv [] [] [] [] mk mk DR [] gk T1 T1 T1 T1 [] [] [] [] tr [] ma ma GA .. [] []
  17  [] dv [] na dv dv dv dv dv [] mk [] T2                .. .. .. [] tr [] ma ma .. .. .. []
  16  ## [] [] na [] em [] [] dv [] [] [] T2                MG [] .. [] tr [] [] ma [] [] [] []
  15  GG wg wg na [] em [] [] dv dv dv [] T2       ##       MG [] .. .. tr [] GU ma [] [] [] []
  14  ## [] [] !! [] em em em [] [] dv [] T2                MG [] [] [] tr [] [] ma [] [] [] []
  13  [] .. ## GG ## [] [] em em [] dv dv dv                MG [] [] [] tr [] ma ma .. .. .. []
  12  [] .. [] na te te te [] em [] [] [] [] T3 T3 T3 T3 .. [] bb bb [] tr [] ma ma [] [] [] []
  11  [] .. .. na [] [] te [] em co co [] [] [] [] [] [] .. [] bb bb bb bb bb [] ma ra ra ra []
  10  [] .. .. na .. .. te [] em [] co co co [] [] .. .. .. [] bb [] [] [] si si [] [] ra [] []
   9  [] [] [] na [] [] te [] em em [] [] co [] [] .. [] [] [] bb bb bb bb [] si [] TT ra .. []
   8  [] SK [] na [] [] te [] em em [] [] co co co co co co co [] bb bb [] [] si si [] ra [] []
   7  [] .. .. !! .. [] te [] em em [] [] [] [] [] [] [] [] [] [] [] DB [] .. [] si [] !! .. []
   6  [] [] ## GG ## [] !! [] em em da da da [] [] da da da da [] AY [] da da [] si ## GG ## []
   5  [] [] na na [] .. te [] em em [] [] da da da da [] [] da da da da da da [] si [] ra SB []
   4  [] ## GG ## [] ## GG ## em em [] [] [] [] [] [] fa fa fa fa fa fa !! [] [] si [] ra [] []
   3  [] na na na ## te te [] fa fa fa fa fa fa fa fa fa fa [] fa TK ## GG ## [] si [] ra [] []
   2  [] na MT na GG te [] [] [] [] [] [] [] [] [] [] [] fa fa fa !! GG fa fa [] si [] ra ra []
   1  [] SE na na ## [] [] [] [] [] [] [] [] [] [] [] [] [] [] AI [] ## fa fa [] si ## [] [] []
   0  [] [] [] [] [] [] [] [] [] [] [] [] [] [] [] [] [] [] [] [] [] [] [] [] [] si [] [] [] []
       0  1  2  3  4  5  6  7  8  9 10 11 12 13 14 15 16 17 18 19 20 21 22 23 24 25 26 27 28 29
```

**Key.**

- Buildings and walls:
  - `[]` building: most can be entered, and some hold monsters
  - `##` wall
  - `..` alley
  - blank: the Gran Plaz
  - `GG` locked gate
  - `!!` guardian statue on the street
- Services and landmarks:
  - `GU` Adventurer's Guild
  - `GA` Garth's
  - `RB` Review Board
  - `RO` Roscoe's
  - `MG` Temple of the Mad God
  - `HC` Harkyn's Castle door
  - `KT` Kylearan's Tower door
  - `MT` Mangar's Tower door
  - `SE` sewer stairs (Mangar's courtyard)
- Taverns:
  - `SB` Scarlet Bard (wine → cellar)
  - `SI` Sinister Inn
  - `DB` Dragonbreath
  - `AY` Ask Y'Mother
  - `AI` Archmage Inn
  - `SK` Skull Tavern
  - `DR` Drawnblade
- Temples:
  - `T1` Great Gods
  - `T2` Greatest Gods
  - `T3` Greater Gods
  - `TT` Thief Temple
  - `TK` Kiosk
  - `TB` 100 Blessings

**Street codes** (what the **?** key reports):

| Code | Street | Code | Street |
|---|---|---|---|
| `ra` | Rakhir | `te` | Tempest |
| `bs` | Blacksmith | `fa` | Fargoer |
| `ma` | Main | `bh` | Blue Highway |
| `tr` | Trumpet | `na` | Night Archer |
| `gk` | Grey Knife | `sk` | Serpentskin |
| `sw` | Stonework | `co` | Corbomite |
| `em` | Emerald | `si` | **Sinister** (the endless street) |
| `hs` | Hawk Scabard | `mk` | Marksman |
| `bb` | Bard Blazon | `dv` | Dilvish |
| `da` | Death Archer | `cy` | Courtyard of Harkyn's Castle |
| `wg` | Westgate | `..` | alleyway |

**Guardian statues** (`!!`), by square:

| Square | Guardian | Square | Guardian |
|---|---|---|---|
| 27,7 | Samurai | 4,26 | Stone Giant |
| 22,4 | Stone Giant | 6,24 | Grey Dragon |
| 20,2 | Stone Giant | 6,26 | Stone Golem |
| 3,7 | Ogre Lord | 6,22 | Stone Golem |
| 6,6 | Ogre Lord | 3,14 | Ogre Lord |

### 6.2 Dungeon levels

#### Wine Cellar

![Wine Cellar map](maps/BardsTale1/01-wine-cellar-map.svg)

| Square | What |
|---|---|
| 0E 0N | Stairs up to the Scarlet Bard |
| 1E 1N | Entry message |
| 18E 10N / 17E 12N | "Rare wines" / "Fine wines" doors (monsters only) |
| 10E 11N | Spinner |
| 16E 16N | Trap |
| **7E 18N** | **Stairs down to Sewers 1** |

#### Sewers level 1

![Sewers level 1 map](maps/BardsTale1/02-sewers-level-1-map.svg)

| Square | What |
|---|---|
| 7E 18N | Stairs up to the Wine Cellar |
| **17E 14N** | **Stairs down to Sewers 2** |
| 11E 6N | Teleport → 12E 16N |
| 9E 21N · 17E 7N · 19E 10N | Inscriptions: "Pass the light at night" · "Golems are made of stone" · "IRKM DESMET DAEM" |
| 7E 4N · 13E 9N · 0E 9N · 14E 0N | Flavour messages (etched spider, warm water, "something strange", slime) |
| 4E 9N | Spider statue: search and it attacks |
| 6E 21N, 17E 19N, 8E 16N, 11E 8N, 0E 13N, 21E 10N, 17E 4N, 13E 1N | Fixed fights (spiders, black widows) |
| 15E 3N, 9E 8N, 18E 13N | Traps |
| Darkness | Patches around 0–2E 4–6N, 14–15E 3–8N, 8–9E 8–11N, 16–19E 12–13N, 3–4E 14–15N |

#### Sewers level 2

![Sewers level 2 map](maps/BardsTale1/03-sewers-level-2-map.svg)

| Square | What |
|---|---|
| 17E 14N | Stairs up to Sewers 1 |
| **21E 11N · 5E 21N** | **Portals down to Sewers 3** (levitate) |
| **0E 4N** | **Sunbeam**: burns the party by day. Pass at night |
| **3E 4N** | **Magic mouth: the story of Tarjan** |
| 12E 1N · 18E 10N · 10E 12N | "Thor is the greatest son of Odin" · "Heed not what is beyond understanding" · "There is no exit until the seven words are said" |
| 17E 5N | Teleport → 20E 1N |
| 15E 21N, 21E 16N, 10E 14N, 6E 13N, 20E 13N, 6E 10N, 3E 3N, 20E 0N | Fixed fights (spiders, black widows) |
| 12E 4N, 9E 7N, 6E 19N, 1E 20N | Traps |
| Darkness | Large block at 7–15E 1–9N; north-west corner 0–7E 15–21N |

#### Sewers level 3

![Sewers level 3 map](maps/BardsTale1/04-sewers-level-3-map.svg)

| Square | What |
|---|---|
| 21E 11N · 5E 21N | Portals up to Sewers 2 |
| **17E 16N** | **Long stairs up → Mangar's courtyard in the city** |
| 5E 0N · 7E 13N | "Seek the snare from behind the scenes" · "The hand of time writes and cannot erase" |
| 17E 7N → 17E 11N · 15E 17N → 19E 3N · 13E 0N → 14E 10N | Teleports |
| 4E 10N | Spinner, inside the dark patch at 0–2E 10–13N |
| 8E 20N, 12E 17N, 1E 15N, 11E 9N, 9E 8N, 1E 6N, 2E 1N, 7E 1N | Fixed fights (black widows, Spinner monsters) |
| 3E 6N, 12E 10N | Traps |

#### Catacombs level 1

![Catacombs level 1 map](maps/BardsTale1/05-catacombs-level-1-map.svg)

| Square | What |
|---|---|
| 0E 0N | Stairs up to the temple |
| **16E 15N** | **Stairs down to Catacombs 2** |
| 1E 0N · 18E 10N | Entry message · "burial preparation chamber" |
| 18E 0N · 21E 16N | "Fifteen doors east…" rhyme · "The ancient witch king yet lives…" |
| 10E 11N | Spinner |
| 6E 0N, 9E 0N, 19E 2N, 14E 6N, 18E 9N, 21E 10N, 3E 12N, 6E 16N | Fixed fights (wights, ghouls, 39–66 skeletons, 28–45 zombies) |
| 5E 6N, 21E 12N, 1E 15N, 18E 18N, 17E 20N | Traps |
| Darkness | South-east corner 18–21E 0–3N; the corridor 5–16E 19N |

#### Catacombs level 2

![Catacombs level 2 map](maps/BardsTale1/06-catacombs-level-2-map.svg)

| Square | What |
|---|---|
| 16E 15N | Stairs up to Catacombs 1 |
| **11E 8N** | **Stairs down to Catacombs 3** |
| **0E 0N** | **Stasis Chamber**: avoid (warning sign at 1E 0N) |
| **21E 0N** | **Soul Sucker**: avoid |
| 10E 12N | Bashar Kavilor, High Priest (Master Sorcerer); sign at 11E 18N |
| 6E 13N | Sphynx the grey dragon, guarding the priest's treasure |
| 11E 11N | Voice: "To the tower fly, a mad one die, once lost the eye." |
| 6E 11N | Fixed fight (a horde of wights) |
| 8E 5N, 2E 18N | Spinners |
| 11E 19N | Anti-magic |
| Traps | 4–17E 1N and 5N rows (several), and the 9–11E 16–18N block |

#### Catacombs level 3

![Catacombs level 3 map](maps/BardsTale1/07-catacombs-level-3-map.svg)

*APAR and Phase Door do not work.*

| Square | What |
|---|---|
| 11E 8N | Stairs up to Catacombs 2 |
| **21E 0N** | **Teleport → 7E 10N** (step 1 to the Witch King) |
| **15E 21N** | **Teleport → 17E 13N** (step 2) |
| **20E 19N** | **King Aildrek, the Witch King (Spectre) → the Eye** |
| 19E 20N | Teleport → 11E 8N (back to the stairs) |
| 21E 16N | Teleport → 21E 14N |
| 16E 20N | "Seek the Mad One's stoney self in Harkyn's domain." |
| 9E 9N, 13E 12N, 6E 18N | Spinners |
| 17–20E 13–14N, 20E 18N | Anti-magic block |
| 0E 1N, 9E 3N, 13E 4N, 17E 7N, 5E 8N, 13E 16N, 14E 18N, 0E 21N | Fixed fights (wraiths, ghouls, wights, two packs of 99 skeletons, zombies) |

#### Harkyn's Castle level 1

![Harkyn's Castle level 1 map](maps/BardsTale1/08-harkyns-castle-level-1-map.svg)

| Square | What |
|---|---|
| 0E 0N | Exit to the city |
| **0E 19N** | **Stairs to level 2** (they look like they go down but lead up) |
| **19E 0N** | **Crystal Sword**: reached from the Jabberwock's lair (21E 2N) via the secret door on its south side |
| 11E 0N | Royal Jail Cell; its only exit is the hot-coal corridor 12–17E 0N (harm squares) |
| 20E 1N, 14E 7N | Teleports → jail cell |
| **9E 14N** | **Throne: a Bard sits → secret door** (steps at 9E 13N) |
| 16E 6N | Six green-robed warriors → **green robes** ("Guard room — members only" sign at 16E 8N) |
| 9E 18N | Captain of the Guard (Master Ninja) |
| **15E 11N** | **Spell-point regeneration** |
| 14E 15N | Royal bedroom |
| 6E 8N, 6E 10N, 13E 8N, 13E 10N | Golems |
| 21E 2N | Jabberwock |
| 12E 1N, 12E 2N, 11E 3N, 12E 3N | Spinners |
| 17E 6N, 17E 7N | Anti-magic |
| Traps | 19–21E 8–11N block, 10E 9N, 9E 11N, 9E 17N, 1E 16N, 1E 21N |

#### Harkyn's Castle level 2

![Harkyn's Castle level 2 map](maps/BardsTale1/09-harkyns-castle-level-2-map.svg)

*APAR and Phase Door do not work.*

| Square | What |
|---|---|
| 0E 19N | Stairs down to level 1 |
| **9E 9N** | **Wizened man: VAMPIRE** |
| 10E 9N | Teleport → 1E 0N |
| **0E 0N** | **Silver Square** |
| **19E 0N** | **Magic mouth: SHIELDS → Ybarrashield** |
| **19E 19N** | **Portal up to level 3**; shifting walls at 18–20E 18–20N |
| 11E 5N → 10E 3N · 12E 17N → 6E 3N · 18E 5N → 4E 16N | Teleports |
| 6E 5N · 13E 4N | Library · "Slave quarters" |
| 14E 4N | Fixed fight (Mangar's guards) |
| 10E 2N | Anti-magic |
| 8E 6N, 9–11E 7N, 5–6E 16–20N | Harm squares |
| 14E 5N, 2E 14N, 7E 18N | Traps |

#### Harkyn's Castle level 3

![Harkyn's Castle level 3 map](maps/BardsTale1/10-harkyns-castle-level-3-map.svg)

| Square | What |
|---|---|
| 19E 19N | Portal down to level 2 |
| **3E 5N** | **Old man: SKULL TAVERN** |
| **0E 6N → 10E 20N**, then **10E 21N → 20E 12N** | **Teleport route to the south-east** |
| **12E 5N** | **The Barracks: 4 × 99 Berserkers, unless you wear the green robes** |
| **21E 1N** | **Gold statue: bring the Eye → the Mad God → teleport to Kylearan's courtyard** |
| 3E 2N | "The Crystal Sword will leave the crystal guardian in many pieces." |
| 6E 4N → 0E 0N · 9E 20N, 10E 19N, 11E 20N → 0E 16N | Other teleports |
| 18–20E 0–2N | Spinner block |
| 14E 1N | Anti-magic |
| Traps | 0–6E 0–2N area |

#### Kylearan's Tower

![Kylearan's Tower map](maps/BardsTale1/11-kylearans-tower-map.svg)

*APAR and Phase Door do not work. Much of the level is magically dark.*

| Square | What |
|---|---|
| 0E 0N | Stairs out |
| **19E 1N → 21E 21N** · **19E 19N → 11E 12N** | **First teleports** |
| 21E 1N | Stasis trap: avoid |
| 9E 10N · 13E 14N | Golem clues ("first part of his name means rock" · "Made of earth yet without soul") |
| **13E 10N** | **Magic mouth: STONE GOLEM** → teleport 9E 8N |
| **12E 2N** | **Magic mouth: SINISTER** → opens a door near 1E 6N |
| **2E 20N** | **Silver Triangle** |
| **4E 1N** | **Crystal Golem: kill it with the Crystal Sword** |
| 5E 4N | "Beware the sting at the tail (south) of the serpent-way." |
| 15E 17N → 15E 20N · **14E 18N → 14E 1N** | Teleports toward Kylearan |
| **17E 13N** | **Kylearan → Onyx Key** |
| 17E 14N | Teleport → 0E 0N (exit) |
| 6E 15N | Fixed fight (green dragons) |
| 16E 2N, 11E 12N, 16E 16N, 16E 19N | Spinners |

#### Mangar's Tower level 1

![Mangar's Tower level 1 map](maps/BardsTale1/12-mangars-tower-level-1-map.svg)

| Square | What |
|---|---|
| 0E 0N | Stairs out to the courtyard |
| 4E 4N | "Beyond the lie…" verse |
| **20E 13N** | **Magic mouth "Perseverance in all things" → level 2, same square** |
| 7E 6N → 7E 20N · 0E 18N → 0E 11N · 8E 3N → 8E 2N | Teleports |
| 11E 12N / 14E 13N | "Ahead lies the deathfield!" / "Ahead lies the exit" |
| 18–20E 8–10N | Spinner block |
| Darkness and harm | 8–13E 13–21N |
| 6E 21N, 0E 16N, 19E 11N, 21E 8N, 19E 7N, 0E 3N, 4E 3N | Fixed fights (maze masters, 56 dwarves, evil eyes, master magicians, ghosts, 96 samurai, mercenaries) |

#### Mangar's Tower level 2

![Mangar's Tower level 2 map](maps/BardsTale1/13-mangars-tower-level-2-map.svg)

| Square | What |
|---|---|
| **4E 15N** | **Magic mouth: CIRCLE → Silver Circle** |
| **11E 2N** | **Stairs up to level 3** |
| **15E 11N** | **Spell-point regeneration** |
| 15E 10N · 14E 11N | Spectre Snare verse · "Keep out!" sign |
| 18E 4N | Teleport → 8E 4N |
| 21E 17N | Portal down |
| 0E 4N, 8E 4N, 14E 4N, 9E 16N | Spinners |
| 7E 21N, 13E 18N, 18E 9N, 9E 7N, 6E 6N, 15E 5N, 7E 3N | Fixed fights (97 hobbits, basilisks, a mind shadow, bandersnatches, a soul sucker, samurai, ghouls) |

#### Mangar's Tower level 3

![Mangar's Tower level 3 map](maps/BardsTale1/14-mangars-tower-level-3-map.svg)

*Phase Door does not work; APAR does.*

| Square | What |
|---|---|
| 11E 2N | Stairs down to level 2 |
| **10E 4N** | **Magic mouth: the seven words** |
| **3E 9N** | **Stairs up to level 4 (appear after the password)** |
| **19E 12N** | **The Keymaster: Master Key, 50,000 gold** |
| 9E 7N, 13E 8N, 21E 15N, 19E 9N, 11E 12N, 1E 19N, 0E 21N | The seven word clues (section 5.7) |
| 6E 3N → 14E 3N · 19E 10N → 7E 10N | Teleports |
| 1–3E 21N | Harm squares ("burning coals") |
| 9E 18N, 11E 16N, 3E 12N, 14E 9N, 20E 8N, 20E 4N, 15E 14N, 20E 21N | Mongo fights |
| Darkness | Most of the corridor grid |

#### Mangar's Tower level 4

![Mangar's Tower level 4 map](maps/BardsTale1/15-mangars-tower-level-4-map.svg)

*APAR and Phase Door do not work.*

| Square | What |
|---|---|
| 3E 9N | Stairs down to level 3 |
| **0E 0N** | **Portal up to level 5** |
| 4E 8N | "Welcome to Mangar's crypt" |
| **17E 10N → 15E 3N** · **21E 10N → 20E 18N** · **11E 16N → 2E 20N** · 1E 20N → 12E 14N | Teleports, in route order |
| 21E 8N | Two Red Dragons |
| **20E 9N** | **Magic mouth: THOR → Thor Figurine** |
| **3E 20N** | **Walls ↔ doors switch** |
| 12E 8N | Black coffin: Vampire Lord (optional) |
| 18E 6N, 15E 12N | Spinners |
| 6–12E 5–11N | Fixed fights (ghouls, wraiths, lesser demons, vampires, a spectre, ghosts) |

#### Mangar's Tower level 5

![Mangar's Tower level 5 map](maps/BardsTale1/16-mangars-tower-level-5-map.svg)

*APAR and Phase Door do not work.*

| Square | What |
|---|---|
| 0E 0N | Portal down to level 4 |
| 2E 0N → 10E 0N · 16E 1N → 13E 1N · 21E 2N → 0E 16N · 1E 11N / 4E 10N / 4E 12N → 0E 15N | Teleports |
| 10E 1N | Magic mouth that damages the party |
| 20E 1N | Possession spot |
| **21E 10N** | **Boiling pool: dive → 10E 6N** |
| **10E 15N** | **The three shapes: door opens with all three silver items** |
| 10E 11N–14N | Hall of harm |
| **10E 20N** | **Mangar** (2 Demon Lords, 3 Vampire Lords) |
| **10E 21N** | **Magic mouth: SPECTRE SNARE** |
| 0E 17N | Mangar's treasure trove (two Black Dragons) |
| 10E 10N, 13E 0N, 18E 13N, 20E 5N, 17E 3N | Fixed fights (spectres, storm giants, an archmage, balrogs, ancient enemies) |

---

## 7. Reference

### 7.1 Spells

Codes, costs, ranges and durations are from the manual. **Ranges:**

- **View**: line of sight
- **1 Foe**: one monster
- **Group**: one monster group
- **Char**: one party member
- **Party**: everyone
- **Special**: the S slot
- **30 ft**: 3 squares ahead

**Durations:**

- **Combat**: until the fight ends
- **Short / Medium / Long**: Long is twice Short
- **Indef.**: lasts until you enter the Guild or an anti-magic square

#### Conjurer

| Lv | Code | Name | SP | Range | Dur. | Effect |
|---|---|---|--:|---|---|---|
| 1 | MAFL | Mage Flame | 2 | View | Medium | Floating torch |
| 1 | ARFI | Arc Fire | 3 | 1 Foe | — | Blue flame; damage × caster level |
| 1 | SOSH | Sorcerer Shield | 3 | Self | Combat | Personal armour |
| 1 | TRZP | Trap Zap | 2 | 30 ft | — | Disarms traps ahead and on chests |
| 2 | FRFO | Freeze Foes | 3 | Group | Combat | Slows foes, easier to hit |
| 2 | MACO | Kiel's Magic Compass | 3 | — | Medium | Shows facing |
| 2 | BASK | Battleskill | 4 | Char | Combat | Better weapon skill |
| 2 | WOHL | Word of Healing | 4 | Char | — | Heals 2–8 |
| 3 | MAST | Arcyne's Magestar | 5 | Group | — | Blinds a group for a round |
| 3 | LERE | Lesser Revelation | 5 | View | Long | Light that reveals secret doors |
| 3 | LEVI | Levitation | 4 | Party | Short | Float over traps, up through portals |
| 3 | WAST | Warstrike | 5 | Group | — | 4–16 damage |
| 4 | INWO | Elik's Instant Wolf | 6 | Special | — | Real wolf joins |
| 4 | FLRE | Flesh Restore | 6 | Char | — | Heals 6–24; cures poison and insanity |
| 4 | POST | Poison Strike | 6 | 1 Foe | — | Poisons a monster |
| 5 | GRRE | Greater Revelation | 7 | View | Long | Wider LERE |
| 5 | WROV | Wrath of Valhalla | 7 | Char | Combat | Fights like a Norse hero |
| 5 | SHSP | Shock-Sphere | 7 | Group | — | 8–32 damage |
| 6 | INOG | Elik's Instant Ogre | 9 | Special | — | Real ogre joins |
| 6 | MALE | Major Levitation | 8 | Party | Indef. | Permanent levitation |
| 7 | FLAN | Flesh Anew | 12 | Party | — | FLRE on everyone |
| 7 | APAR | Apport Arcane | 15 | Party | — | Teleport anywhere in the dungeon (E, N, levels up/down), except where shielded |

#### Magician

| Lv | Code | Name | SP | Range | Dur. | Effect |
|---|---|---|--:|---|---|---|
| 1 | VOPL | Vorpal Plating | 3 | Char | Combat | Weapon does +2–8 |
| 1 | AIAR | Air Armor | 3 | Self | Combat | Personal armour |
| 1 | STLI | Sabhar's Steelight | 2 | View | Short | Metal glows; light |
| 1 | SCSI | Scry Site | 2 | Party | — | Tells your location |
| 2 | HOWA | Holy Water | 4 | 1 Foe | — | 6–24 to an undead |
| 2 | WIST | Wither Strike | 5 | 1 Foe | — | Ages a foe |
| 2 | MAGA | Mage Gauntlets | 5 | Char | Combat | +4–16 per hit |
| 2 | AREN | Area Enchant | 5 | 30 ft | Short | Walls call out nearby stairs |
| 3 | MYSH | Ybarra's Mystic Shield | 6 | Party | Medium | Invisible shield for the party |
| 3 | OGST | Oscon's Ogrestrength | 6 | Char | Combat | Ogre-strength damage |
| 3 | MIMI | Mithril Might | 7 | Party | Combat | Party armour bonus |
| 3 | STFL | Starflare | 6 | Group | — | 6–24 fire |
| 4 | SPTO | Spectre Touch | 8 | 1 Foe | — | Drains 12–48 |
| 4 | DRBR | Dragon Breath | 7 | Group | — | 8–32 fire |
| 4 | STSI | Sabhar's Stonelight | 7 | View | Medium | Light; reveals secret doors |
| 5 | ANMA | Anti-Magic | 8 | Party | Combat | Absorbs spells and breath; helps disbelieve |
| 5 | ANSW | Aker's Animated Sword | 8 | Special | Combat | Magic sword fights for you |
| 5 | STTO | Stone Touch | 8 | 1 Foe | — | Often stones a foe |
| 6 | PHDO | Phase Door | 9 | 1 wall | 1 move | Turns the wall ahead to air |
| 6 | YMCA | Ybarra's Mystical Coat of Armor | 10 | Party | Indef. | Air Armor on everyone |
| 7 | REST | Restoration | 12 | Party | — | Full heal; cures poison and insanity |
| 7 | DEST | Deathstrike | 14 | 1 Foe | — | Very likely kills one foe |

#### Sorcerer

| Lv | Code | Name | SP | Range | Dur. | Effect |
|---|---|---|--:|---|---|---|
| 1 | MIJA | Mangar's Mind Jab | 3 | 1 Foe | — | 2–8 × caster level |
| 1 | PHBL | Phase Blur | 2 | Party | Combat | Party hard to hit |
| 1 | LOTR | Locate Traps | 2 | 30 ft | Short | Senses traps ahead |
| 1 | HYIM | Hypnotic Image | 3 | Group | — | Group misses a round |
| 2 | DISB | Disbelieve | 4 | Party | — | Dispels attacking illusions |
| 2 | TADU | Target-Dummy | 4 | Special | Combat | Decoy draws attacks |
| 2 | MIFI | Mangar's Mind Fist | 4 | 1 Foe | — | 3–12 × caster level |
| 2 | FEAR | Word of Fear | 4 | Group | Combat | Weakens attacks |
| 3 | WIWO | Wind Wolf | 5 | Special | — | Illusory wolf |
| 3 | VANI | Kylearan's Vanishing | 6 | Self | Combat | Caster nearly invisible |
| 3 | SESI | Second Sight | 6 | 30 ft | Medium | Senses stairs, specials, anti-magic |
| 3 | CURS | Curse | 5 | Group | Combat | Lowers morale and to-hit |
| 4 | CAEY | Cat Eyes | 7 | View | Indef. | Night vision |
| 4 | WIWA | Wind Warrior | 6 | Special | — | Illusory warrior |
| 4 | INVI | Kylearan's Invisibility | 7 | Party | Combat | VANI on the party |
| 5 | WIOG | Wind Ogre | 7 | Special | — | Illusory ogre |
| 5 | DIIL | Disrupt Illusion | 8 | Party | Combat | Destroys illusions; exposes doppelgangers |
| 5 | MIBL | Mangar's Mind Blade | 8 | All foes | — | **10–40 to every enemy** |
| 6 | WIDR | Wind Dragon | 10 | Special | — | Illusory red dragon |
| 6 | MIWP | Mind Warp | 9 | Char | — | Makes a member insane (frees the possessed) |
| 7 | WIGI | Wind Giant | 12 | Special | — | Illusory storm giant |
| 7 | SOSI | Sorcerer Sight | 11 | 30 ft | Indef. | Permanent SESI |

#### Wizard

| Lv | Code | Name | SP | Range | Effect |
|---|---|---|--:|---|---|
| 1 | SUDE | Summon Dead | 6 | Special | A zombie or skeleton joins |
| 1 | REDE | Repel Dead | 4 | Group | 16–80 to undead |
| 2 | LESU | Lesser Summoning | 8 | Special | Lesser elemental or demon |
| 2 | DEBA | Demon Bane | 8 | 1 Foe | 32–128 to a demon |
| 3 | SUPH | Summon Phantom | 10 | Special | Medium undead |
| 3 | DISP | Dispossess | 10 | Char | Cures possession |
| 4 | PRSU | Prime Summoning | 12 | Special | Medium elemental or demon |
| 4 | ANDE | Animate Dead | 11 | Char | A dead member fights on |
| 5 | SPBI | Baylor's Spell Bind | 14 | 1 Foe | Enslaves a monster into your party |
| 5 | DMST | Demon Strike | 14 | Group | DEBA on a group |
| 6 | SPSP | Spell Spirit | 15 | Special | Higher undead |
| 6 | BEDE | Beyond Death | 18 | Char | Raises a dead character to 1 HP |
| 7 | GRSU | Greater Summoning | 22 | Special | Greater demon |

### 7.2 Bard songs

The DOS song menu shortens some names, for example "Falkens Fury".

| # | Song | Exploring | In combat |
|---|---|---|---|
| 1 | Falkentyne's Fury | — | Berserker rage: party does more damage |
| 2 | The Seeker's Ballad | Light | Better chance to hit |
| 3 | Wayland's Watch | — | Foes do less damage |
| 4 | Badh'r Kilnfest | Heals the Bard while travelling | Heals the party |
| 5 | The Traveller's Tune | Party harder to hit | Party harder to hit (more dexterous) |
| 6 | Lucklaran | Partial anti-magic | Partial anti-magic |

### 7.3 Items

The order and numbering are the game's own item table, numbers 1–127. The trainer read that table from the running DOS game: entries 1–126 match the community item list below name for name, and the Spectre Snare is the community list's 127th.

- **AC** is the armour-class improvement when the item is equipped.
- **Price** is Garth's selling price. He pays half.
- **Usable by:** Wa Warrior, Pa Paladin, Ro Rogue, Ba Bard, Hu Hunter, Mo Monk, Co Conjurer, Ma Magician, So Sorcerer, Wi Wizard. Taken from bardstale.de's item list.
- **Notes** are from the RPGClassics PC shrine. "Use: casts X" means the item casts spell X when used.

Where the two community sources disagree on AC, the bardstale.de value is shown. The main disagreement: RPGClassics gives the plain Helm AC 1.

| # | Item | AC | Usable by | Price | Notes |
|--:|------|--:|-----------|------:|-------|
| 1 | Torch | 0 | All | 5 | Light |
| 2 | Lamp | 0 | All | 15 | Longer-lasting light |
| 3 | Broadsword | 0 | Wa Pa Ba Hu | 80 | Best non-magic sword |
| 4 | Short Sword | 0 | Wa Pa Ro Ba Hu | 30 |  |
| 5 | Dagger | 0 | All | 20 |  |
| 6 | War Axe | 0 | Wa Pa Ba Hu | 70 |  |
| 7 | Halbard | 0 | Wa Pa Hu Mo | 200 | Most damaging non-magic weapon |
| 8 | Mace | 0 | Wa Pa Ro Ba Hu Mo | 60 | Best weapon a Rogue can use (manual) |
| 9 | Staff | 0 | All | 20 |  |
| 10 | Buckler | 1 | Wa Pa Ro Ba Hu Mo Wi | 40 |  |
| 11 | Tower Shield | 2 | Wa Pa Ba Hu | 100 |  |
| 12 | Leather Armor | 2 | Wa Pa Ro Ba Hu Mo Wi | 70 |  |
| 13 | Chain Mail | 3 | Wa Pa Ba Hu | 150 |  |
| 14 | Scale Armor | 4 | Wa Pa Ba Hu | 300 |  |
| 15 | Plate Armor | 5 | Wa Pa | 700 |  |
| 16 | Robes | 1 | All | 40 |  |
| 17 | Helm | 2 | Wa Pa Ba Hu | 50 |  |
| 18 | Leather Gloves | 1 | Wa Pa Ro Ba Hu Mo Wi | 80 |  |
| 19 | Gauntlets | 1 | Wa Pa Hu | 40 |  |
| 20 | Mandolin | 0 | Ba | 130 | Instrument |
| 21 | Harp | 0 | Ba | 130 | Instrument |
| 22 | Flute | 0 | Ba | 130 | Instrument |
| 23 | Mthr Sword | 0 | Wa Pa Ro Ba Hu | 300 |  |
| 24 | Mthr Shield | 3 | Wa Pa Ro Ba Hu Mo | 400 |  |
| 25 | Mthr Chain | 4 | Wa Pa Ba Hu | 500 |  |
| 26 | Mthr Scale | 5 | Wa Pa Ba Hu Co Ma So Wi | 900 |  |
| 27 | Samurai Fgn | 0 | All | 500 | Use: summons a Samurai |
| 28 | Bracers [6] | 4 | All | 600 |  |
| 29 | Bardsword | 0 | Ba | 700 | Unlimited bard songs |
| 30 | Fire Horn | 0 | Ba | 1,200 | Use: fire, 33–46 to one group |
| 31 | Lightwand | 0 | Co Ma So Wi | 1,000 | Use: casts MAFL |
| 32 | Mthr Dagger | 0 | All | 200 |  |
| 33 | Mthr Helm | 2 | Wa Pa Ro Ba Hu | 300 |  |
| 34 | Mthr Gloves | 2 | Wa Pa Ro Ba Hu Wi | 400 |  |
| 35 | Mthr Axe | 0 | Wa Pa Ba Hu Mo | 300 |  |
| 36 | Mthr Mace | 0 | Wa Pa Ro Ba Hu Mo | 300 |  |
| 37 | Mthr Plate | 6 | Wa Pa | 2,000 |  |
| 38 | Ogre Fgn | 0 | All | 300 | Use: summons an Ogre |
| 39 | Lak's Lyre | 0 | Ba | 1,000 | Instrument |
| 40 | Shield Ring | 2 | All | 700 |  |
| 41 | Dork Ring | 0 | All | 100 | Does nothing |
| 42 | Fin's Flute | 2 | Ba | 1,300 | Instrument with AC |
| 43 | Kael's Axe | 0 | Wa Pa Ba Hu | 600 | Poison attack |
| 44 | Blood Axe | 0 | Hu | 700 |  |
| 45 | Dayblade | 0 | Wa Pa Ba Hu Co Ma So | 400 | Use: casts MAFL |
| 46 | Shield Staff | 2 | Wa Pa Hu Co Ma So Wi | 1,000 |  |
| 47 | Elf Cloak | 2 | Wa Pa Ro Ba Wi | 500 |  |
| 48 | Hawkblade | 0 | Wa Pa Ba Hu | 600 |  |
| 49 | Admt Sword | 0 | Wa Pa Ba Hu | 500 |  |
| 50 | Admt Shield | 4 | Wa Pa Ba Hu | 500 |  |
| 51 | Admt Dagger | 0 | All | 300 |  |
| 52 | Admt Helm | 3 | Wa Pa Ba Hu | 400 |  |
| 53 | Admt Gloves | 3 | Wa Pa Ba Hu | 500 |  |
| 54 | Admt Mace | 0 | Wa Pa Ro Ba Hu | 400 |  |
| 55 | Broom | 0 | Co Ma So Wi | 600 | Use: casts MALE |
| 56 | Pureblade | 0 | Pa | 600 | Use: casts FLAN |
| 57 | Exorwand | 0 | Co Ma So Wi | 1,000 | Use: casts DISP |
| 58 | Ali's Carpet | 2 | Ro Mo Co Ma So Wi | 800 | Use: casts MALE |
| 59 | Magic Mouth | 0 | Ro Co Ma So Wi | 1,200 | Use: casts AREN |
| 60 | Luckshield | 2 | All | 800 |  |
| 61 | Giant Fgn | 0 | All | 400 | Use: summons a War Giant |
| 62 | Admt Chain | 5 | Wa Pa Ba Hu | 800 |  |
| 63 | Admt Scale | 6 | Wa Pa | 1,200 |  |
| 64 | Admt Plate | 7 | Wa | 1,600 |  |
| 65 | Bracers [4] | 6 | Ro Ba Hu Mo Co Ma So Wi | 1,000 |  |
| 66 | Arcshield | 3 | Wa Pa Ro Ba Hu Mo | 2,000 | Use: ARFI on a group |
| 67 | Pure Shield | 5 | Pa | 2,000 |  |
| 68 | Mage Staff | 2 | Co Ma So Wi | 5,000 | Slowly regenerates spell points, even in dungeons |
| 69 | War Staff | 0 | Wa Ro Ba Hu Co Ma So Wi | 6,000 |  |
| 70 | Thief Dagger | 0 | Ro | 1,100 | Better chance to hide |
| 71 | Soul Mace | 0 | Hu Wi | 1,500 | Possession attack |
| 72 | Wither Staff | 0 | Ro Hu Mo Wi | 4,000 | Wither attack |
| 73 | Sorcerstaff | 2 | Co Ma So Wi | 8,000 | Use: casts a spell (unconfirmed which) |
| 74 | Sword of Pak | 0 | Wa Hu | 3,000 | Use: casts LESU |
| 75 | Heal Harp | 0 | Ba | 7,000 | Use: casts WOHL |
| 76 | Galt's Flute | 0 | Ba | 10,000 | Use: casts INWO |
| 77 | Frost Horn | 0 | Ba | 12,000 | Use: cold, 52–59 to one group |
| 78 | Dmnd Sword | 0 | Wa Pa Hu | 1,200 |  |
| 79 | Dmnd Shield | 5 | Wa | 1,000 |  |
| 80 | Dmnd Dagger | 0 | Wa Pa Ro Ba Wi | 800 |  |
| 81 | Dmnd Helm | 4 | Wa Pa | 1,100 |  |
| 82 | Golem Fgn | 0 | All | 300 | Use: summons a Golem |
| 83 | Titan Fgn | 0 | All | 600 | Use: summons a Titan |
| 84 | Conjurstaff | 0 | Co Ma So Wi | 8,000 | Halves spell-point costs |
| 85 | Arc's Hammer | 0 | Wa Pa Ba Hu | 4,000 | Use: casts LERE |
| 86 | Staff of Lor | 0 | Co Ma So | 9,000 | Use: casts REST; insanity attack |
| 87 | Powerstaff | 0 | Co Ma So Wi | 12,000 | Use: casts WAST |
| 88 | Mournblade | 0 | Hu | 4,000 | Level-drain attack |
| 89 | Dragonshield | 3 | Wa Pa Hu | 15,000 | Use: casts DRBR |
| 90 | Dmnd Plate | 8 | Wa | 4,000 |  |
| 91 | Wargloves | 5 | Wa Pa Ba | 3,000 |  |
| 92 | Lorehelm | 2 | Wa Pa Ba Wi | 8,000 | Use: casts SOSI |
| 93 | Dragonwand | 1 | Co Ma So Wi | 14,000 | Use: casts DRBR |
| 94 | Kiels Compass | 0 | Wa Ro Ba Hu Mo Co Ma So Wi | 6,000 | Use: casts SCSI |
| 95 | Speedboots | 1 | Ro Ba Mo Co Ma So Wi | 2,000 | Better chance to run |
| 96 | Flame Horn | 0 | Ba | 20,000 | Use: fire, 86–101 to one group |
| 97 | Truthdrum | 0 | Ba | 20,000 | Use: casts a spell (unconfirmed which) |
| 98 | Spiritdrum | 0 | Ba | 30,000 | Use: casts LESU |
| 99 | Pipes of Pan | 2 | Ba | 30,000 | Use: casts GRRE |
| 100 | Ring of Power | 0 | Co Ma So Wi | 40,000 | Use: casts MIBL |
| 101 | Deathring | 1 | Hu Co Ma So Wi | 60,000 | Use: casts ANDE |
| 102 | Ybarrashield | 3 | Wa Pa Ba | 10,000 | Use: casts YMCA (Castle 2 riddle prize) |
| 103 | Spectre Mace | 0 | Wa Hu Wi | 20,000 | Level-drain attack |
| 104 | Dag Stone | 0 | Pa | 10,000 | Use: casts GRRE |
| 105 | Arc's Eye | 0 | Co Ma So Wi | 10,000 | Use: casts SOSI |
| 106 | Ogrewand | 1 | Co Ma So Wi | 30,000 | Use: casts INOG |
| 107 | Spirithelm | 3 | Wa Hu | 50,000 | Use: casts LESU |
| 108 | Dragon Fgn | 0 | All | 800 | Use: summons a Green Dragon |
| 109 | Mage Fgn | 0 | All | 1,000 | Use: summons a Master Wizard |
| 110 | Troll Ring | 0 | All | 80,000 | Slowly regenerates hit points |
| 111 | Troll Staff | 0 | Wa Ro Ba Hu Co Ma So Wi | 100,000 | Slowly regenerates hit points |
| 112 | Onyx Key | 0 | All | 100,000 | **Quest:** opens Mangar's Tower |
| 113 | Crystal Sword | 0 | Wa Pa Ba Hu | 500 | **Quest:** kills the Crystal Golem for good |
| 114 | Stoneblade | 0 | Wa Hu | 70,000 | Stoning attack |
| 115 | Travelhelm | 3 | Wa Pa Ba | 10,000 | Use: casts APAR |
| 116 | Death Dagger | 0 | Wa Ro Ba Hu Mo Wi | 60,000 | Critical-hit attack |
| 117 | Mongo Fgn | 0 | All | 1,000 | Use: summons a Mongo |
| 118 | Lich Fgn | 0 | All | 1,200 | Use: summons a Lich |
| 119 | Eye | 0 | All | 50,000 | **Quest:** wakes the Mad God statue |
| 120 | Master Key | 0 | All | 1,200 | Opens the iron gates of both towers |
| 121 | WizWand | 2 | Wi | 120,000 | Use: casts PRSU |
| 122 | Silvr Square | 1 | All | 1,000 | **Quest:** silver shape |
| 123 | Silvr Circle | 1 | All | 1,000 | **Quest:** silver shape |
| 124 | Silvr Triang | 1 | All | 1,000 | **Quest:** silver shape |
| 125 | Thor Fgn | 0 | All | 2,000 | Use: summons Thor |
| 126 | Old Man Fgn | 0 | All | 1,500 | Use: summons an Old Man |
| 127 | Spectre Snare | 8 | Wa Ba Hu Wi | 200,000 | Use: casts SPBI; critical-hit attack (final reward) |

Items worth chasing, according to the Interplay and RPGClassics notes:

- **Mage Staff**: spell points in dungeons.
- **Conjurstaff**: half-cost spells.
- **Frost / Flame Horn**: group damage, usable by the Bard every round.
- **Kael's Axe**: a top paladin weapon.
- **Bardsword**: no song limit.
- **Ring of Power**: free MIBL.
- **Travelhelm**: APAR for fighters.
- **Death Dagger**: critical hits.

### 7.4 Monsters

Below are all 127 monster names in the order of the game's internal table (read from the running DOS game by the trainer), in rows of 16. The order runs roughly from easy to deadly. Each difficulty tier has its own Conjurer, Magician, Sorcerer and Wizard enemies, which is why those names repeat. Per-monster statistics have not been decoded from the game; the observed figures further down are a player's measurements.

| Row | Monsters |
|---|---|
| 1 | Kobold, Hobbit, Gnome, Dwarf, Thief, Hobgoblin, Conjurer, Magician, Orc, Skeleton, Nomad, Spider, Mad Dog, Barbarian, Mercenary, Wolf |
| 2 | Jade Monk, Half Orc, Swordsman, Zombie, Conjurer, Magician, Sorcerer, Wizard, Samurai, Black Widow, Assassin, Werewolf, Ogre, Wight, Statue, Bladesman |
| 3 | Goblin Lord, Master Thief, Conjurer, Magician, Sorcerer, Wizard, Ninja, Spinner, Scarlet Monk, Doppleganger, Stone Giant, Ogre Magician, Jackalwere, Stone Elemental, Blue Dragon, Seeker |
| 4 | Dwarf King, Samurai Lord, Ghoul, Conjurer, Magician, Sorcerer, Wizard, Azure Monk, Weretiger, Hydra, Green Dragon, Wraith, Lurker, Fire Giant, Copper Dragon, Ivory Monk |
| 5 | Shadow, Berserker, Conjurer, Magician, Sorcerer, Wizard, White Dragon, Ice Giant, Eye Spy, Ogre Lord, Body Snatcher, Xorn, Phantom, Lesser Demon, Fred, Conjurer |
| 6 | Magician, Sorcerer, Wizard, Master Ninja, War Giant, Warrior Elite, Bone Crusher, Ghost, Grey Dragon, Basilisk, Evil Eye, Mimic, Golem, Vampire, Demon, Bandersnatch |
| 7 | Maze Dweller, Mongo, Mangar Guard, Gimp, Red Dragon, Titan, Master Conjurer, Master Magician, Master Sorcerer, Mind Shadow, Spectre, Cloud Giant, Beholder, Vampire Lord, Greater Demon, Master Wizard |
| 8 | Mad God, Maze Master, Death Denizen, Jabberwock, Black Dragon, Mangar, Crystal Golem, Soul Sucker, Storm Giant, Ancient Enemy, Balrog, Lich, Archmage, Demon Lord, Old Man |

**Watch out for:**

- **level drainers**: Wight, Wraith, Spectre, Vampire, Vampire Lord
- **stoners**: Basilisk, Vampire Lord
- the **Doppleganger**, which joins your party disguised as a member
- **dragons**, whose breath hits the whole party (ANMA helps)
- enemy **casters**, which should be killed first (manual)

**Observed armour class and hit points [Reported].** The Adventurers' Guild's *Monster Manual* was compiled by a player who bound monsters into the party with Spell Bind (SPBI) and read their AC and hits off the character screen. It covers 91 of the 127 entries, the platform is not stated, and a hit-point range is simply the lowest and highest the author met (all members of one group share the same figure). "LO" is what the game shows for an armour class below its display range. Lower AC is better, as for your own characters.

| Monster | AC | HP | | Monster | AC | HP | | Monster | AC | HP |
|---|--:|---|---|---|--:|---|---|---|--:|---|
| Kobold | 10 | 4–6 | | Hobbit | 10 | 8 | | Gnome | 9 | 7 |
| Dwarf | 9 | 8–12 | | Thief | 8 | 3–7 | | Hobgoblin | 8 | 4–8 |
| Orc | 7 | 9–13 | | Jade Monk | 7 | 2–9 | | Skeleton | 6 | 8–10 |
| Spider | 6 | 6–10 | | Wolf | 6 | 10–16 | | Barbarian | 6 | 10–14 |
| Mad Dog | 5 | 4–11 | | Mercenary | 5 | 11–14 | | Half Orc | 5 | 14–18 |
| Zombie | 5 | 13 | | Black Widow | 5 | 15 | | Werewolf | 5 | 7 |
| Master Thief | 5 | 10–18 | | Samurai | 4 | 5–17 | | Swordsman | 4 | 13–17 |
| Bladesman | 4 | 14–20 | | Assassin | 4 | 11 | | Ninja | 4 | 9–22 |
| Wight | 4 | 6–21 | | Ogre | 4 | 14–23 | | Statue | 4 | 15–23 |
| Spinner | 4 | 20–26 | | Scarlet Monk | 4 | 13–17 | | Goblin Lord | 3 | 17–22 |
| Doppleganger | 3 | 8–14 | | Ogre Magician | 3 | 16–19 | | Stone Giant | 3 | 2–32 |
| Stone Elemental | 2 | 22–32 | | Ghoul | 1 | 6–16 | | Lurker | 1 | 6–34 |
| Blue Dragon | 1 | 21–31 | | Green Dragon | 1 | 29 | | Berserker | 0 | 17 |
| Azure Monk | 0 | 9–25 | | Ivory Monk | 0 | 16 | | Body Snatcher | 0 | 11 |
| Dwarf King | 0 | 21–35 | | Jackalwere | 0 | 29 | | Seeker | 0 | 16–22 |
| Eye Spy | 0 | 23 | | Fred | 0 | 21 | | Ogre Lord | 0 | 10–55 |
| Wraith | 0 | 16–34 | | Basilisk | −1 | 16 | | Hydra | −1 | 4 |
| Evil Eye | −1 | 65 | | Weretiger | −1 | 11 | | Ice Giant | −1 | 6–48 |
| White Dragon | −1 | 33 | | Phantom | −1 | 27 | | Shadow | −1 | 19 |
| Xorn | −1 | 47 | | Samurai Lord | −1 | 19 | | Mimic | −2 | 23 |
| Copper Dragon | −2 | 21–31 | | Grey Dragon | −2 | 19–57 | | Fire Giant | −2 | 36–37 |
| Lesser Demon | −2 | 44–58 | | Golem | −3 | 13–58 | | Vampire | −3 | 68 |
| War Giant | −3 | 67 | | Warrior Elite | −3 | 23 | | Master Sorcerer | −3 | 19 |
| Demon | −4 | 29 | | Bandersnatch | −4 | 74 | | Mind Shadow | −5 | 67 |
| Mongo | −5 | 33 | | Mad God | −6 | 83 | | Spectre | −6 | 87 |
| Mangar Guard | −6 | 69–74 | | Jabberwock | −7 | 101–106 | | Maze Master | −8 | 11 |
| Soul Sucker | −8 | 109 | | Crystal Golem | −9 | 20 | | Greater Demon | −9 | 16–103 |
| Mangar | LO | 58 | | Demon Lord | LO | 50–255 | | Old Man | LO | 175 |

The lowest-tier enemy casters measured AC 8 / 8 HP (Conjurer), AC 9 / 4–8 (Magician), AC 5 / 3–17 (Sorcerer) and AC 7 / 2–14 (Wizard). Not recorded: Ancient Enemy, Archmage, Balrog, Beholder, Black and Red Dragons, Bone Crusher, Cloud, Storm and Titan giants, Death Denizen, Ghost, Gimp, Lich, Master Conjurer/Magician/Ninja/Wizard, Maze Dweller, Nomad, Vampire Lord and the higher caster tiers.

**Version notes from the fan monster list [Reported].** Marco Cavagna's *Complete Monster List* (bardstale.de) separates the 8-bit and 16-bit editions. In the **16-bit** versions — the DOS game among them — Mangar is accompanied by **three Vampire Lords and two Demon Lords** (the 8-bit versions use two Greater Demons), the Barbarian and the Balrog have their own portraits, and the "Mangar Guard" is spelled correctly. The **Death Denizen** exists only in the monster table and never appears in play.

### 7.5 Set-piece fights

| Where | Foe | Reward or why it matters |
|---|---|---|
| City, Rakhir Street | Samurai (statue) | Early XP; respawns (section 9.2) |
| City, Harkyn's courtyard | Stone Giant, Grey Dragon, 2 Stone Golems | Way into the castle |
| Sewers 1, 4E 9N | The spider statue | Optional |
| Catacombs 2, 10E 12N / 6E 13N | Bashar Kavilor (Master Sorcerer) / Sphynx (grey dragon) | Treasure |
| Catacombs 2, 21E 0N | Soul Sucker | Avoid early |
| Catacombs 3, 20E 19N | King Aildrek (Spectre) | **The Eye** |
| Castle 1, 16E 6N | Six green-robed warriors | **Green robes** |
| Castle 1, 9E 18N | Captain of the Guard (Master Ninja) | — |
| Castle 2, 9E 9N | Wizened man (Master Sorcerer), only if you refuse his riddle | — |
| Castle 3, 12E 5N | 4 × 99 Berserkers (avoidable with robes) | Huge XP: 50,000–60,000 per win, per players |
| Castle 3, 21E 1N | Tarjan the Mad God | Teleport to Kylearan's Tower |
| Kylearan's, 4E 1N | Crystal Golem | Must die to the Crystal Sword |
| Mangar 4, 21E 8N / 12E 8N | Two Red Dragons / Vampire Lord in a coffin | — |
| Mangar 5, 0E 17N | Two Black Dragons | Mangar's treasure trove |
| Mangar 5, 10E 20N | **Mangar** + 2 Demon Lords + 3 Vampire Lords | 300,000 XP each, and the win |

### 7.6 Riddles and passwords

| Where | Asked | Answer |
|---|---|---|
| Temple of the Mad God (city) | The Mad One's name | **TARJAN** |
| Harkyn's Castle 2, 9E 9N | "Once man alive / Now living death / It drinketh blood / N' stealeth breath" | **VAMPIRE** |
| Harkyn's Castle 2, 19E 0N | "…and lays a strength on friendly…" | **SHIELDS** |
| Harkyn's Castle 3, 3E 5N | The tavern off (Night) Archer Street | **SKULL TAVERN** |
| Kylearan's Tower, 13E 10N | "Name the one of cold, foretold twofold" | **STONE GOLEM** |
| Kylearan's Tower, 12E 2N | "Name the endless byway" | **SINISTER** |
| Mangar 2, 4E 15N | "Two shapes yours, one's around…" | **CIRCLE** |
| Mangar 3, 10E 4N | The seven words of the One God, one at a time | **LIE · WITH · PASSION · AND · BE · FOREVER · DAMNED** |
| Mangar 4, 20E 9N | The greatest son of Odin | **THOR** |
| Mangar 5, 10E 21N | What can bind the mightiest foes | **SPECTRE SNARE** |

---

## 8. Tips & strategy

**Party building**

- Three real fighters in slots 1–3. A Monk and a Hunter are the strongest long-term picks (manual tip 6). Paladins resist evil magic.
- Put your **highest-Dexterity** fighters where they act first against dangerous monsters (manual).
- Get a **Sorcerer** early (manual tip 5). Mind Blade (MIBL) is the game's best attack spell, and Second Sight or Sorcerer Sight spots traps and specials.
- Wizards matter late: summoned demons are the strongest specials.
- Plan for an **Archmage**: "You'll need one; you'll want more" (manual).
- Change a mage's art only after spell level 7 in the current art, then change straight away (bardstale.de compendium).

**Exploring**

- **Map everything.** Section 6 does it for you, but keep notes on where *you* have been: magic mouths and fixed fights only trigger when you step on their squares.
- Leave a dungeon when your casters are down to about **a quarter of their spell points** (manual).
- **Before entering a dungeon**, cast your long buffs in the city, where spell points regenerate by day: MALE, YMCA, MACO and LERE/GRRE. Then top up at Roscoe's.
- Keep **MACO** up on levels with spinners. Keep **LEVI or MALE** up wherever there are portals and traps.
- **TRZP every chest** if you have no Rogue. Gas-cloud traps "have doomed many brave but foolish adventurers" (manual).
- Fill the **special slot** before every big fight. Monsters target it first.
- Kill **enemy casters first**. Against multiple groups, leave a single survivor in group 1 or 2 so fewer monsters can reach you (manual tip 4).
- Stay near a temple at night while you are low level.

**Money**

- Gold piles up quickly once you reach the castle. Its main uses are temple fees (raising the dead costs 900 per level, up to 11,700), new spell levels, and the **50,000-gold Master Key**.
- Sell spare finds to Garth for half price.

**Common mistakes**

- Taking the catacombs before level 9.
- Entering Kylearan's Tower without the **Crystal Sword**, or without having made a backup.
- Selling or losing a quest item. The levels reset, so you can fetch the item again (section 9.2).
- Forgetting the green robes and walking into 396 Berserkers unprepared.
- Taking the **south** door at the end of Kylearan's serpent corridor.
- Arriving at the top of Mangar's Tower without all three silver shapes.

---

## 9. Cheats & exploits (no trainer needed)

*Tags:*

- **[Verified]**: confirmed by two independent sources, or by this repository's own evidence.
- **[Reported]**: a single source. Version caveats are given where they apply.

None of these were tested in a live DOS session for this guide.

### 9.1 Built-in cheat codes, debug modes and launch switches

- **Z: free Stone Elemental** **[Verified]**.
  - On the PC version, pressing **Z** while on the city streets puts a **Stone Elemental** into the party's special slot.
  - Sources:
    - Vincent Diaz's note on bardstale.de says "For the MS-DOS version".
    - The RPGClassics PC shrine's cheats page.
    - The CRPG Addict found it while trying keys in the DOS version and "had no idea why" it existed.
  - Commenters disagree on whether it is a deliberate feature or a leftover. One commenter recalls it being "mentioned in the manual", but it is **not** on the IBM command summary card used for section 3. A player of a later mobile port says it does not work there.
  - The elemental is strong enough to carry a low-level party. See the samurai farm in 9.2.
- **T: stop the clock** **[Verified — IBM command card ("Time out. Toggles pause on or off") and the CRPG Addict]**. Pauses the game so time, darkness and spell durations stop while you map or think. It is an ordinary command, not a cheat, but many players never find it.
- **No typed cheat codes, debug menu or command-line switches** are documented for the DOS version in any source consulted, including a web search of cheat sites for this pass. None are recorded in this repository's trainer notes either. `INSTALL`, `SETUP` and `COPYCHAR` are the only extra programs, and they only install the game, choose the display and make a character disk (IBM card).
- **Not for this game.** Cheat-site entries for "The Bard's Tale" that use a held Shift key, temple donations or a controller "debug code" belong to inXile's 2004 action game or its console ports.
- **Character import.** The 1985 Apple II disk utilities could transfer **Wizardry** and **Ultima III** characters into the game (Apple II command card). Interplay's solution calls this "a highly desirable alternative", because imported characters arrive as fairly senior. **Whether the DOS port offers the same transfer is unconfirmed.**

### 9.2 Gameplay exploits and bugs

- **The samurai statue farm** **[Verified]**. The Samurai guardian on Rakhir Street, guarding the Scarlet Bard, **comes back each time you leave the Guild**.
  - Sources:
    - The bardstale.de compendium (170 XP per kill, plus enough gold for a temple visit; level 5 "in about 3 hours").
    - Vincent Diaz's DOS note (a lone character with the **Z** Stone Elemental gets over 1,000 XP per kill).
    - A CRPG Addict commenter ("respawns when you re-enter the inn or adventurers' guild").
  - Diaz adds that the Stone Giant statue is the next target. The elemental struggles with the golems.
- **The Berserker barracks** **[Verified]**. The four groups of 99 Berserkers on Castle 3 (12E 5N) are worth **about 50,000–60,000 XP** per win.
  - Interplay's solution: "60,000 experience points a crack".
  - An Apple II player in the CRPG Addict comments: "over 50,000".
  - The routine: APAR from the castle entrance to the barracks, kill them with MIBL (plus horns), APAR back, leave the castle, and repeat "until your spells run low". Interplay and RPGClassics both describe the room as a repeatable XP source.
  - Take your green robes **off** first, or the guards will treat you as friends.
- **Levels reset when you re-enter** **[Verified]**.
  - RPGClassics: "a level gets totally restored when reentering it, together with all the monsters". Fixed fights and quest-item spots come back, so **a lost Eye, sword or silver shape can be fetched again**.
  - Interplay's berserker routine depends on the same reset.
  - The remaster's level scripts, decoded for this guide, behave the same way: the quest items are re-offered whenever nobody in the party carries one.
- **Free level for 11,700 gold** **[Reported — RPGClassics, repeated by a CRPG Addict commenter]**.
  - When a character is level-drained from N to N−1 and then cured at a temple, his level returns to N but his experience is set to the **minimum for level N+1**. The Review Board then promotes him at once.
  - RPGClassics suggests draining your own characters on purpose. Use party attack (**P**) with a **Spectre Mace** (a warrior with it hits for about 100 at most and drains cleanly) or a low-level Hunter's **Mournblade**, rather than seeking out level-draining undead.
  - The 11,700-gold figure is RPGClassics' own. How the temple prices a drained character at lower levels is not documented.
- **Item cloning by not saving** **[Reported — RPGClassics PC shrine]**.
  1. Load characters A and B.
  2. Hand the item (and all gold) from A to B.
  3. Save B but **not** A.
  4. Reboot.
  - A reloads from disk with his old inventory, and B keeps the copy.
  - It works because characters are written to disk individually when they are removed or saved. Both the Apple II and the IBM command cards say **Remove** also saves that character to disk.
  - The Commodore 64 "pool, remove, re-add" gold trick (Ed Walters) and the Apple II `*ATEAM` gold-farming trick (Tom Greene) are the same idea on other platforms.
  - The Apple II "open the drive door while buying" rare-item duplication cannot work under DOSBox.
- **Healing through a staged fight** **[Reported — CRPG Addict commenters, version unspecified]**. Badh'r Kilnfest heals the party only in combat. Start a party fight (**P**), have everyone **Defend**, and let the Bard play it each round.
- **Waiting in the Guild** **[Reported — Interplay solution]**. Early on, standing in the Adventurer's Guild lets spell points recover with no risk of street encounters. (The game runs in real time.)
- **Bard song before a tavern** **[Reported — official manual tip]**. Start a long exploring song just before you walk into a tavern. The drink refreshes the Bard's voice but the song keeps playing: "It's like getting a free spell."
- **Skipping the night** **[Verified — Apple II and IBM command cards]**. Leaving the Guild moves the clock to the next morning, which skips a dangerous night. The IBM card's own advice: "don't be shy about spending the night in the Adventurer's Guild".
- **Running away** **[Reported — CRPG Addict]**. Fleeing succeeded about 75 % of the time on the DOS version with no penalty noticed, and the party stays on the same square. Use it freely against dragons and caster packs you cannot beat yet.
- **Sequence shortcut** **[Verified — Interplay solution and bardstale.de compendium]**.
  - You do not have to rediscover Mangar's back door: APAR in the Wine Cellar to **17E 16N, 3 levels down**, then take the stairs up.
  - Once you own the **Master Key**, the front gates of both towers open from the street.
- **The Lich square does not work on DOS** **[Reported — Marco Cavagna's monster list]**. On the 8-bit versions, a party that kills Mangar, leaves the level and comes back before entering the Guild finds two Liches on an otherwise silent special square near Mangar's room — the only way to meet a Lich except by summoning one. In the 16-bit versions, DOS included, Kylearan teleports the party straight to the Guild after Mangar dies, which resets the dungeon, so the encounter cannot be reached.

### 9.3 Save and file tricks

- **Back up your `.TPW` files** **[Verified — this repo's trainer, and a PC player's batch file in the bardstale.de compendium]**.
  - Each DOS character is a 109-byte `.TPW` file in the game folder, holding his name, stats, gold and inventory.
  - Copy the folder before Kylearan's Tower, before Mangar's Tower and before any risky fight. Copy back to undo a wipe.
  - The manual itself recommends regular backups once characters reach level 3.
- **Reboot recovery** **[Verified — manual, and a PC player's comment on the CRPG Addict]**.
  - If a favourite character dies, the manual's own suggestion is to turn off the computer and reboot. The whole party returns as it was when last saved, without what it has won since.
  - Under DOSBox that means closing the emulator without saving in the Guild.
  - The flip side, from the official card: quitting **without** saving in the Guild costs everyone their carried **gold**.
- **Save only in the Guild, with a healthy party** **[Verified — manual and compendium]**. The Guild is the only save point. Leave the game through its disk menu.
- **Re-roll freely at creation** **[Verified — manual and bardstale.de compendium]**. Rolling is unlimited. A target of 69+ total attributes and 29+ HP is a good bar (compendium).
- **Spare characters as storage.** Characters outside the party keep whatever they carry. Park quest items or rare gear on a "mule" character and load him when needed.
- **DOSBox speed** **[Verified — DOSBox feature; a CRPG Addict commenter uses it]**. `Ctrl+F12` speeds the emulated CPU, so combat text and walking go faster. `Ctrl+F11` slows it back down.
- **Copy protection.** If the Review Board asks a question about the city, the map in section 6.1 has the street layout. The manual and box map are the original answer key. The disks themselves can be copied: the IBM card tells you to play from copies, and calls the 3½-inch disk unprotected.

For direct memory/save editing, see the [Bard's Tale I trainer](../BardsTale1Trainer/README.md).

---

## 10. Sources

**Confidence legend.**

- **[Verified]**: two independent sources, or this repo's own evidence.
- **[Reported]**: one source only.
- Facts without a tag come from the official manual or clue book, or from the level data described below.

**This repository**

- `BardsTale1Trainer/README.md`, `AGENTS.md` and `src/BardsTale1Trainer/Game/*`:
  - the DOS item table (126 names read from the running game), the 127-entry monster table, the `.TPW` file format
  - the wall grids behind the maps in `docs/maps/BardsTale1/`
  - the extraction from the 2018 remaster's map assets, with the remaster-only bank and casino noted

**Game data**

- *The Bard's Tale Trilogy* (Krome Studios / inXile, 2018), local Steam install, `resources.assets` and `sharedassets0.assets`. These hold the Volume I level files (walls, special squares, scripted events) and the English text of every inscription and riddle. They were used for the coordinates in sections 5–6 and the city map, and cross-checked against the period sources below. Remaster-only content (journal, tutorial, bank, casino, jokes) is excluded.

**Official documents** (transcriptions at The Adventurers' Guild, bardstale.brotherhood.de)

- *The Bard's Tale* manual, Michael Cranford and Bing Gordon, Electronic Arts, 1985 — <https://bardstale.brotherhood.de/talefiles/1/docs/bt1-manual.txt>
- *The Bard's Tale Clue Book*, T. L. Thompson, Electronic Arts, 1986 — <https://bardstale.brotherhood.de/talefiles/1/docs/bt1-clue_book.txt>
- Apple II command summary card — <https://bardstale.brotherhood.de/talefiles/1/docs/bt1-command_summary_card-apple_ii.htm>
- Interplay Productions solution text — <https://bardstale.brotherhood.de/talefiles/1/docs/BT1-Interplay-Solution.txt>
- *Command Summary — The Bard's Tale, IBM, Tandy and Compatibles* (Electronic Arts reference card, scanned by the Museum of Computer Adventure Game History) — <https://mocagh.org/ea/bt1-refcard-ibm.pdf>, listed at <https://mocagh.org/loadpage.php?getgame=bt1>. Source for section 3, the install steps, the 14-letter name limit, the night rule and the port credits.

**Community sources**

- bardstale.de compendium (PC player notes, rev. 1.2, 2004) — <https://bardstale.brotherhood.de/talefiles/1/docs/BT1-Compendium.pdf>
- bardstale.de item list — <https://bardstale.brotherhood.de/talefiles/1/docs/bt1-items.txt>
- bardstale.de cheats: Ed Walters, Vincent Diaz (MS-DOS Z key), Tom Greene — <https://bardstale.brotherhood.de/talefiles/1/docs/BT1-Cheats.pdf>
- bardstale.de *Monster Manual for Bard's Tale I* (AC and hit points observed with Spell Bind, 91 of 127 monsters) — <https://bardstale.brotherhood.de/talefiles/1/docs/bt1-monster_manual.htm>
- Marco Cavagna, *The Bard's Tale I – Complete Monster List* (where each monster appears; 8-bit vs 16-bit differences; the Lich square) — <https://bardstale.brotherhood.de/talefiles/1/docs/BT1_Monster.pdf>
- The Bard's Tale Compendium (poverellomedia), *The Bard's Tale* cheats page — the same four tricks as the bardstale.de file (C64 gold, MS-DOS Z key, Apple II gold and drive-door duplication) — <https://www.bardstale.poverellomedia.com/thebardstale-cheats.html>
- RPGClassics *Bard's Tale* (PC) shrine: walkthrough, cheats, Skara Brae, characters, items, weapons, armour, bard songs, versions — <https://shrines.rpgclassics.com/pc/bardstale1/>
- The CRPG Addict, *The Bard's Tale* posts, March–April 2010 (DOS version), including reader comments:
  - <https://crpgaddict.blogspot.com/2010/03/game-11-bards-tale.html>
  - <https://crpgaddict.blogspot.com/2010/03/bards-tale-not-quite-as-fun-as-i.html>
  - <https://crpgaddict.blogspot.com/2010/03/bards-tale-intense-dungeon-crawling.html>
  - <https://crpgaddict.blogspot.com/2010/03/bards-tale-pleasingly-difficult.html>
  - <https://crpgaddict.blogspot.com/2010/04/bards-tale-won-at-last.html>
- Wikipedia:
  - *The Bard's Tale (1985 video game)* — <https://en.wikipedia.org/wiki/The_Bard%27s_Tale_(1985_video_game)>
  - *The Bard's Tale (2004 video game)*, for the bundled originals — <https://en.wikipedia.org/wiki/The_Bard%27s_Tale_(2004_video_game)>

**Not used.** The GameSurge "strategy guide" (bardstale.de) and a widely copied GameFAQs walkthrough describe the **NES** version: a "HereticProof" item, "grape juice", different routes. They do not apply to the DOS game.

**Web searches made for this pass:** DOS copy protection and the Review Board question; DOS cheats, tricks and bugs. Neither found anything beyond the sources above.

**Gaps.**

- Section 3 now follows the IBM command card. Whether the DOS game still accepts the Apple **K** (kick) key, and how doors are opened from the keyboard, is unconfirmed.
- The DOS copy-protection question was not confirmed word for word (only the CRPG Addict describes it).
- Monster statistics are not decoded from the game. The AC/HP table in 7.4 is a player's observations and is incomplete.
- The two "casts a spell (unconfirmed)" items (Sorcerstaff, Truthdrum) were not identified.

### Corrections to earlier material in this repo

These notes describe the trainer's files and the generated cluebook as committed before this guide was written; some of them are being revised separately.

- **The trainer's spell list** (`BardsTale1Trainer/src/BardsTale1Trainer/Game/Spellbook.cs`) filed the two middle arts under each other's names. It listed MIJA, PHBL, LOTR, HYIM … the "wind" illusions (WIWO, WIWA, WIOG, WIDR, WIGI), MIBL, MIWP and SOSI as **Magician** spells, and VOPL, AIAR, STLI, SCSI … PHDO, YMCA, REST and DEST as **Sorcerer** spells. The manual has it the other way round: Mind Jab, Mind Blade and the wind illusions are **Sorcerer** spells; Vorpal Plating, Phase Door and Restoration are **Magician** spells (section 7.1).
- **The trainer's class descriptions** (`ClassBook.cs`) repeated the swap: Magician as "mental & wind magic (MIND JAB, WIND OGRE…)" and Sorcerer as "illusion and perception magic (MYSTIC SHIELD, PHASE DOOR…)". Mystic Shield and Phase Door are Magician spells; Mind Jab and Wind Ogre are Sorcerer spells. The generated cluebook (`cluebooks/BardsTale1-cluebook.html`) printed the same class table and spell lists.
- **The trainer's spell-level editor** labelled the four spell-level bytes of a `.TPW` record (file offsets `0x51`–`0x54`) Magician, Conjurer, Sorcerer, Wizard. The game stores them **Sorcerer, Conjurer, Magician, Wizard**, so its "Magician" and "Sorcerer" fields edited each other's art. Evidence: the RPGClassics PC hex guide and Bard's Tale Online's DOS character-file guide both give that order, and sample `.TPW` files of a level-2 Magician and a level-2 Conjurer hold their 1 in the third and second byte. The trainer now uses this order.
- **The trainer's race offset** (`PartyFormat.cs` as committed) reads race from record offset `0x59` (`.TPW` file offset `0x69`). In Michael Chappell's BTCE 1.6 character editor (`CHAR.H`) and Bard's Tale Online's DOS `.TPW` specification, race sits at record offset `0x03` (file offset `0x13`), while `0x59`–`0x5A` (file `0x69`–`0x6A`) is the 16-bit battles-won counter.
- **The generated cluebook** also:
  - said Garth's shop can "uncurse" equipment and warned that "unidentified equipment can be cursed". The manual says there are no cursed or bad items (section 4.8). Garth identifies items; nobody uncurses them.
  - called Kylearan's Tower "The Mad One's tower". Kylearan is the good wizard who gives you the Onyx Key; the "Mad One" is **Tarjan**, the Mad God of the catacomb temple and Harkyn's Castle.
  - listed "The city key" as a feature of Mangar's Tower level 5. No such item exists: the tower is opened by the **Onyx Key** (and its street gates by the Master Key), and its top needs the three silver shapes (section 5).
  - gave the quest out of order ("Investigate Kylearan's Tower and Harkyn's Castle", then "push through the castle and catacomb objectives"). The required order is sewers → catacombs → Harkyn's Castle → Kylearan's Tower → Mangar's Tower (section 5).
  - described three songs wrongly: **Badh'r Kilnfest** heals (it is not a "combat enhancement"), the **Traveller's Tune** makes the party harder to hit (not "travel and party support"), and **Lucklaran** is a partial anti-magic shield (not a "luck and survival aid") (section 7.2).
  - said the four arts are learned "in sequence … Magician, Conjurer, Sorcerer, and Wizard". A new character may start as either a Conjurer or a Magician, and Sorcerer and Wizard have the entry rules in section 4.4.
