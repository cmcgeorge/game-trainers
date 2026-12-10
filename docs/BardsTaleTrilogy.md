# The Bard's Tale Trilogy (Remastered) — Clue Book & Strategy Guide

*Krome Studios & inXile Entertainment / inXile Entertainment, 2018 · Covers: the Windows Steam release (app 843260, the Unity 2018.4 build installed for this repo) of the remastered **Tales of the Unknown**, **The Destiny Knight** and **Thief of Fate**, in both default and Legacy mode*

> **Spoiler levels.** Sections 1–4 are spoiler-light. Section 5 (Walkthrough), the maps and the answer tables in section 7 are full spoilers.

> **How this guide was checked.** The remaster stores every map, riddle and event as a plain script inside its own data files, plus its full in-game manual and every message in a localisation table. Wherever this guide gives a riddle answer, a coordinate, a timer or a reward, it was read out of those scripts in the installed game (see section 10). Facts that come only from players are tagged **[Reported]**.

## Contents

1. [The game at a glance](#1-the-game-at-a-glance)
2. [Getting started](#2-getting-started)
3. [Controls](#3-controls)
4. [How the game works](#4-how-the-game-works)
5. [Walkthrough](#5-walkthrough)
   - [5.1 Conventions](#51-conventions-used-in-the-walkthrough)
   - [5.2 Volume I — Tales of the Unknown (condensed)](#52-volume-i--tales-of-the-unknown-condensed)
   - [5.3 Volume II — The Destiny Knight](#53-volume-ii--the-destiny-knight)
   - [5.4 Volume III — Thief of Fate](#54-volume-iii--thief-of-fate)
6. [Maps](#6-maps)
7. [Reference](#7-reference)
8. [Tips & strategy](#8-tips--strategy)
9. [Cheats & exploits (no trainer needed)](#9-cheats--exploits-no-trainer-needed)
10. [Sources](#10-sources)

---

## 1. The game at a glance

**What it is.** A remake of Interplay's three first-person, turn-based party RPGs (1985–1988), rebuilt in Unity and joined into one continuous story. You make a party of up to seven adventurers, explore cities, wilderness and dungeons one grid square at a time, fight in menu-driven rounds, and solve riddles typed in at the keyboard. One party can be carried from the first volume to the last.

| Volume | Setting | Goal |
|---|---|---|
| I — *Tales of the Unknown* | The snowbound city of Skara Brae | Climb Mangar the Dark's tower and kill him, lifting his eternal winter. |
| II — *The Destiny Knight* | The realm of Tangramayne: six cities in a forest wilderness | Recover the seven segments of the Destiny Wand from seven timed **Death Snares**, reforge it as the Scepter, make one Archmage the Destiny Knight, and defeat Lagoth Zanta. |
| III — *Thief of Fate* | The ruins of Skara Brae and seven other dimensions | Kill Brilhasti ap Tarj, then travel through Arboria, Gelidia, Lucencia, Kinestia, Tenebrosia, Tarmitia and finally Malefia to destroy the Mad God Tarjan. |

**What the remaster changed** (from the store page and the in-game manual, F1):

- **One story, one party.** Finishing a volume adds a *Begin Volume II/III* option at any Adventurer's Guild, with three character-transfer choices (section 4.13).
- **Automap and journal.** Every square you walk is mapped; notable squares get icons and journal notes, and a minimap can sit in the 3D view.
- **Merged rules.** Items, spells and features from the later games are available in all three (archery, item charges, a 40-slot shared party inventory). **Legacy Mode** (section 4.12) switches individual behaviours back to the 1980s ones.
- **Save anywhere,** with autosave and quicksave — except inside a timed trap, and except with the *Save at Guild Only* legacy option.
- **Male and female characters,** portraits, a pre-built party (*the A-TEAM*), an in-game manual (F1), the original cloth map (F2), a bestiary (F3) and game statistics (F4).
- **Small story additions:** Longinus the Mad's house and prophecies in Skara Brae, tavern gossip, hints and loot in empty houses, a Scarlet Bard who teaches songs in Volumes II and III, banks and casinos (blackjack) in every city, and a storage room in ruined Skara Brae.
- **Spell search by four-letter code** or by filters, and the remaster's own balance changes — for example Monks use the *Thief of Fate* unarmed-damage table in all three games **[Reported]** (GOG forum, citing the Steam change list).

**Release and patch history** (Steam announcements; GOG release notes as listed on GOGDB):

| Version | Date | What it brought |
|---|---|---|
| launch | 14 Aug 2018 | Volume I (*Tales of the Unknown*) released on Steam. |
| 1.07 – 1.09 | 22 Aug – 4 Sep 2018 | Fixes (a Catacombs exit bug, a Heal All infinite loop, missing chest drops from preset fights); Rogues' hiding improved; OpenGL renderer added. |
| 2.01 – 2.08 | 23 Oct – 9 Nov 2018 | Volume II (*The Destiny Knight*). Patches in this series fixed a random-number bug that repeated dungeon battles, made the Dreamspell offer a choice of dungeon and cure stoning, added bank safe-deposit slots (later cut to 10 in Volume I and 20 in Volume II) and reset shops on transfer. |
| 3.21 – 3.29 | 26 Feb – 10 Apr 2019 | Volume III (*Thief of Fate*) and **Legacy Mode** (options chosen only when starting a game), the *Moderate* transfer and save details. 3.27 stopped NPCs being dismissed with quest items; 3.28 fixed a bug that **reset the events on a level after a failed APAR**. |
| 4.28 | 12–13 Aug 2019 | French, German, Spanish, Polish and Russian; controller support; the in-game bestiary, manual and original maps. |
| 4.29 | 18–19 Sep 2019 | Bug fixes, balance changes and a language override (`-lang=` launch option or a `lang.txt` file). |
| **4.34** | 26 Nov 2019 | Native macOS on Steam; legacy-song and transfer-list fixes. This is the last full release on both stores; a 2023 Steam beta branch only fixes graphics on newer Macs. |

**Running it today.** The remaster is sold on Steam (released 14 August 2018) and GOG, and was later ported to Xbox One. Steam's page notes that its client requires Windows 10 or later. There is no copy protection beyond the store's own. The game supports mouse, keyboard and gamepad. AZERTY users can switch movement to ESDF in the settings. This is **not** inXile's 2004 action RPG *The Bard's Tale* (re-released as *Remastered and Resnarkled*) and **not** *The Bard's Tale IV*. Cheat codes for those games do not work here (section 9.1).

---

## 2. Getting started

### 2.1 Making characters

Characters are created at the **Adventurer's Guild** (Volumes I and II) or the **Refugee Camp** (Volume III). These are also the only places where you can form a party, change who is in it, or save the party roster. Choose a gender, race and class, then roll attributes; you can **re-roll as often as you like** before accepting. Each attribute is rolled from the race's base value up to a maximum of 18.

**Base racial attributes** (the minimum each roll can produce; in-game manual):

| Race | STR | INT | DEX | CON | LCK | Classes allowed at creation |
|---|---|---|---|---|---|---|
| Human | 10 | 6 | 8 | 8 | 5 | all eight |
| Elf | 8 | 9 | 9 | 6 | 6 | all but Hunter |
| Dwarf | 12 | 6 | 7 | 10 | 3 | Warrior, Paladin, Rogue, Bard, Hunter, Monk (no magic users) |
| Hobbit | 4 | 6 | 12 | 5 | 10 | Warrior, Rogue, Bard, Monk, Conjurer, Magician |
| Half-Elf | 9 | 8 | 9 | 7 | 6 | Warrior, Rogue, Bard, Monk, Conjurer, Magician |
| Half-Orc | 11 | 3 | 8 | 11 | 4 | Warrior, Rogue, Hunter, Conjurer, Magician |
| Gnome | 9 | 10 | 7 | 3 | 4 | Warrior, Rogue, Hunter, Monk, Conjurer, Magician |

The eight classes open at creation are Warrior, Paladin, Rogue, Bard, Hunter, Monk, Conjurer and Magician. The other five — Sorcerer, Wizard, Archmage, Chronomancer and Geomancer — are reached by changing class later (section 4.2).

### 2.2 A recommended party

Only the **first four** party slots can hit or be hit in melee; slots 5–7 fight with spells, songs, thrown weapons and bows. A balanced first party:

| Slot | Class | Why |
|---|---|---|
| 1 | Warrior or Paladin (Dwarf/Human) | Toughest front-liner; extra attacks every 4 levels. The Paladin resists evil magic. |
| 2 | Paladin, Warrior or Monk | Second wall. Monks hit very hard unarmed and their AC improves with level. |
| 3 | Hunter or a second fighter | Hunters' critical hits kill outright — huge in Volumes II and III, where monsters have far more hit points. |
| 4 | Bard (Human/Elf/Dwarf/Hobbit/Half-Elf) | Songs are "almost impossible to survive without" (manual). Needs an instrument. |
| 5 | Rogue (Hobbit) | Disarms chest traps, hides and back-stabs. Not strictly required anywhere in the remaster's scripts, but saves a lot of TRZP casts and gold. |
| 6 | Conjurer (Gnome/Elf/Human) | Light, healing, TRZP (100 % trap disarm), later APAR teleport. |
| 7 | Magician (Gnome/Elf/Human) | Damage, armour spells, Phase Door, later Restoration. |

Keep a slot free when you can. The game's own tutorial recommends this, because summoned creatures and monsters that offer to join need an empty slot. Several Volume II puzzles also need free slots (see the Death Snares in section 5.3).

**Mage plan.** Take each caster through **spell level 3+ in Conjurer and Magician**, then Sorcerer, then Wizard. Archmage becomes available from Volume II and needs spell level 3+ in all four of those arts. Go Chronomancer only with a caster you do not mind stripping of spells (section 4.2). You need one Chronomancer in Volume III.

If you would rather skip creation, the guild offers a ready-made party, **the A-TEAM**. The manual's verdict is that its members "might not have the best attributes … but they get the job done".

### 2.3 The first hour (Volume I)

1. Leave the guild (Skara Brae, 24E 15N). **Garth's Equipment Shoppe** is at 26E 18N. Spend everything on armour and weapons for the front four. The loading hint "Be prepared to die a lot with level 1 and 2 characters. Especially at night" is not a joke.
2. Fight what you meet in the streets close to the guild, and kick open **unmarked houses**. In the remaster these hold random fights and also small hints and gear (unless *No Items in Empty Houses* is on).
3. Level up at the **Review Board** (23E 20N; closed at night) and heal at a **Temple** (several; open at night).
4. Your first dungeons should be, in the game's own words, "the sewers, the catacombs and the castle (in that order)". The sewers are reached through the wine cellar of the Scarlet Bard tavern (28E 5N) — the tavern on Rakhir Street, the only one that serves wine. (A second sewer entrance at 1E 1N drops you straight onto the third and deepest sewer level, so do not use it first.)
5. Avoid the **guardian statues** in the streets (section 5.2) until you are stronger: walking into one wakes a Samurai, Ogre Lord, Stone Giant, Golem or Grey Dragon.

---

## 3. Controls

Keys are taken from the in-game manual (F1) and the remaster's button labels. Most menu choices show their hotkey highlighted in yellow, and everything can also be clicked.

### 3.1 Movement and panels

| Key | Action |
|---|---|
| W / Up arrow | Move forward |
| A / Left arrow | Turn left 90° |
| D / Right arrow | Turn right 90° |
| S / Down arrow | Turn around 180° |
| Left mouse in the 3D view | Move in the direction the arrow cursor shows; hold to keep moving |
| Right mouse (hold) in the 3D view | Look around |
| 1 – 7 | Open that party member's character sheet (also casts for a caster when exploring) |
| F1 | In-game manual |
| F2 | The original cloth map |
| F3 | Bestiary |
| F4 | Game statistics |
| F10 | Pause menu (settings, save, load) |
| J | Journal (full automap and notes) |
| M | Toggle minimap |
| ? | Where am I (location, street name, time of day) |
| C | Cast a spell (spells can be picked by typing their four-letter code) |
| B | Play a bard song |
| U | Use an equipped item |
| Q / Z | Go up / down through a portal (up needs levitation) |
| P | Party attack (attack one of your own members — for possessed or hostile allies) |
| N | New party order (or drag names in the party list) |
| `<` / `>` | Slow down / speed up combat message scrolling |

An ESDF movement option exists for AZERTY keyboards (gameplay settings).

### 3.2 Combat commands

At the start of a fight you choose **Fight bravely**, **Advance ahead** (close the range to the nearest group) or **Run away**. Each round, every character then picks one action:

| Command | Who | Notes |
|---|---|---|
| Attack | slots 1–4 | Melee against any of the first four enemy groups within 10'. |
| Defend | anyone | Act no more this round, but harder to hit. |
| Bard song | Bards | Needs an equipped instrument and a voice (see 4.7). |
| Hide in the shadows | Rogues | If it works the rogue cannot be targeted, advances 10' per round, and a strike from the shadows is very likely to be a critical hit. |
| Cast a spell | casters | Type the code or pick from the list. |
| Use an equipped item | anyone | Horns, wands, figurines and so on. |
| Ranged attack | anyone with a bow or thrown weapon | 20' and beyond is always ranged. |
| Party attack | anyone | Hit a party member, including summoned "specials". |
| Equip or unequip | anyone | One item; not allowed under the *Use Unequipped Items* legacy option. |
| Kick dead monsters | anyone | Frees party slots held by dead summoned allies. |

---

## 4. How the game works

### 4.1 Attributes and statistics

| Attribute | Effect (manual) |
|---|---|
| Strength | Melee damage. |
| Intelligence | Bonus spell points for magic users. |
| Dexterity | Harder to hit; more likely to strike first. |
| Constitution | Bonus hit points. |
| Luck | Resisting evil magic, avoiding traps and chest traps. A lucky *leading* character can make the whole party dodge a trap. |

**Armour Class** starts at 10 and goes down as protection improves, to a floor of **−50**. **Hit points** at 0 mean death. A dead character drops to the bottom of the party list. **Spell points** regenerate on their own only in a city or in the wilderness **in daylight**. Otherwise you need Roscoe's Energy Emporium (open at night; expensive) or a magic-regeneration tile in a dungeon.

### 4.2 Levels, spell levels and class changes

You gain experience by winning fights. When a character has enough XP for the next level, an arrow appears beside their name. Levelling happens only at a **Review Board**, in person, and only in daylight. Raising a level generally raises attributes too.

**Spell levels.** Each of the seven schools has spell levels 1–7. A caster becomes eligible for a new spell level every two character levels, and pays gold at the Review Board to learn it (a star beside the name means a new level is available). The game's own code caps a school at **min(7, (level + 1) ÷ 2)**.

| Character level | 1–2 | 3–4 | 5–6 | 7–8 | 9–10 | 11–12 | 13+ |
|---|---|---|---|---|---|---|---|
| Highest spell level | 1 | 2 | 3 | 4 | 5 | 6 | 7 |

**Changing a caster's class** (Review Board; rules from the in-game manual):

| New class | Requirement | Notes |
|---|---|---|
| any other art | At least spell level 3 in the current art | You keep your attributes, statistics and **all spells learned so far**. You can **never return** to an art you left, so master each one first. |
| Sorcerer | Spell level 3+ in one other art | Not available at creation. |
| Wizard | Spell level 3+ in two other arts | Not available at creation. |
| Archmage | Spell level 3+ in Conjurer, Magician, Sorcerer **and** Wizard | Introduced in Volume II. Casts everything from the previous arts. |
| Chronomancer | Must be an Archmage with spell level 3+ (manual) | **Loses every spell learned before** — the game asks you to accept "the sacrifice". The only class that can cast the dimension-travel spells in Volume III. |
| Geomancer | Must be a Warrior, Paladin, Bard, Hunter or Monk (not a Rogue) | Only at Urmech's machine in Kinestia (Volume III). Keeps fighter equipment but loses the class traits: Warriors, Paladins and Monks lose multiple attacks (Monks also their AC bonus), Bards lose their songs, Hunters lose critical hits. |

### 4.3 The fighting classes in brief

| Class | Special ability |
|---|---|
| Warrior | Uses almost every weapon; one extra attack for every 4 levels after the first. |
| Paladin | Many weapons others cannot use; multiple attacks at higher levels; greater resistance to evil magic. |
| Rogue | Finds and disarms chest traps; hides in shadows; critical hits only from the shadows. Identifies items (Volume III only if *Misc Game Differences* is on). |
| Bard | Warrior weapons, no extra attacks; plays one song per experience level before needing a drink. |
| Hunter | Critical hit chance (instant kill) that grows with level. Players report that a flat penalty applies in harder dungeons, so even a 100 % sheet value can miss deep down **[Reported]** (Steam community, as recorded in this repo's trainer notes). |
| Monk | Best unarmed; multiple attacks; AC improves with level. |

### 4.4 Combat

- Enemies appear 10'–90' away; melee range is 10'. Only the **first four party members** and the **first four enemy groups** can take part in melee.
- Initiative mostly follows Dexterity, modified by Luck, level and class. In even fights, the side that strikes first usually wins.
- Dead monsters are removed at the end of each round and fresh groups move up into the front four ranks.
- XP is awarded to **characters only** (summoned monsters take no share), and depends on the difficulty of the fight, the number of enemies killed and the number of survivors. After a win you may find a **chest**.
- Unlike the originals, the remaster does not cap XP per battle, so very large fights give very large rewards **[Reported]** (GOG forum).

### 4.5 Conditions

| Shown as | Condition | Effect | Cure |
|---|---|---|---|
| DEAD | Death | Cannot act. | Temple or spell |
| POIS | Poison | Loses HP while moving and after each combat round. | Temple or spell |
| STON | Petrified | Effectively dead twice: un-petrify, then resurrect. | Temple or spell |
| NUTS | Insane | Random actions; often attacks the party. | Temple or spell |
| PARA | Paralysed | Cannot act. | Temple or spell |
| POSS | Possessed | Fights for the enemy; outside combat starts party attacks. | Temple or spell |
| DRAIN | Level-drained | Loses a level and maximum HP. | **Temple only** |
| OLD | Withered | All attributes drop to 1. | Temple or spell |
| STUN | Stunned | Misses a round. | Wears off |
| HIDE | Hidden in shadows | Cannot be targeted. | Ends on attacking |

A resurrected character keeps their items, gold and XP but comes back with 1 HP.

### 4.6 Magic

- Casting costs spell points. A spell whose cost you cannot meet is shown in red and fizzles. Spells also fizzle in **anti-magic** squares (items still work there).
- The full spell list, with every code, level and cost read from the game data, is in section 7.3.
- **APAR** (Apport Arcane, Conjurer level 7) teleports relative to where you stand, in world directions (north/east/up), not the direction you face.
- **Levitation** (LEVI, Conjurer level 3, and its longer versions) is the only way **up** through a portal, and prevents fall damage when you drop down one.
- **TRZP** disarms any trap or chest trap with a 100 % success rate.

### 4.7 Bard songs

A Bard needs an **equipped instrument** and can play as many tunes as they have **experience levels** before their throat goes dry. A drink at any tavern restores the voice. A song played while exploring lasts a long time, carries into combat, and continues afterwards. A song played *during* combat has a shorter, different effect that ends with the fight, and **some combat songs stack** if played repeatedly. Only one exploration song can run at a time. Song strength grows with the Bard's level (or, with *Game Specific Songs* on, with dungeon difficulty in Volumes I–II). Section 7.4 lists every song.

Volume-specific song teachers: the **Scarlet Bard** at the Greysword Inn in the south end of Ephesus (Volume II), and again in the ruins of the Dragonbreath Inn in Skara Brae (21E 7N, Volume III). Both appear only when *Game Specific Songs* is off. Volume III also has **Bard's Halls** in Celaria Bree and Black Scar, which sell songs and sing ballads that hide puzzle clues.

### 4.8 Items and inventory

- **Shared inventory:** by default the party shares **40** slots, and each character also has personal space for equipped items (11 item types; one of each may be equipped: weapon, offhand, arrow, armour, helm, gloves, ring, boots, instrument, general, figurine; plus suit and container slots in Volume III).
- **Unidentified** items show in red until Garth (for a fee), a Rogue, or — for special powers — Roscoe identifies them.
- **Charges:** charged items show a number. *Items without a number never deplete* — this matches the game's code, which returns before deducting a charge when the count is zero. In the remaster, **Garth will not keep a sold item that is missing charges** ("Garth will not keep it once you leave the shop"), so you cannot recharge items by selling and re-buying them — unless you turn on the *Full XP Requirements* legacy option (section 9.2).
- **Garth** has an unlimited supply of basic gear. Unique items you sell to him stay on sale only until someone buys them.
- There are **no cursed items** ("There are no cursed or bad items, unlike real life" — loading hint).
- **Wineskins** (bought at taverns, 5 gold a serve, up to 10 serves) double as containers in Volume III: you fill them with the Water of Life, dragon blood or tar.

### 4.9 Gold, bank and casino

Gold comes from fights, chests, selling to Garth, and blackjack at the casinos. **Bedder's Bank** branches share one account and pay no interest. It also rents safe-deposit boxes: **10 items for 10,000 gold**, and **10 more for another 50,000**. Keep gold back for spell levels, temples and Roscoe.

### 4.10 Time and opening hours

Time passes even if you do nothing, and the worst monsters walk at night. Leaving an Adventurer's Guild or the Refugee Camp **always turns night into day** (manual).

| Location | Night |
|---|---|
| Adventurer's Guild / Refugee Camp | always open |
| Review Board | closed |
| Garth's Shoppe | closed |
| Bank | closed |
| Casino | closed |
| Roscoe's Energy Emporium | open |
| Tavern | open |
| Temple | open |

### 4.11 Dungeons

- **Stairs** are invisible until you step on them; you are then asked whether to use them. Each level goes **up** in a tower and **down** in a dungeon.
- **Portals** are visible holes in the floor or ceiling. Use them with Q/Z. Dropping through one without levitation hurts.
- **The magic-detection skull** at the top of the view shows what is affecting you. Red means a curse, aura, harm or event timer; blue means a blessing; purple means both. Auras include anti-magic, anti-teleport and anti-Phase-Door.
- **Hazard squares:** darkness, traps, forced encounters, spinners, anti-magic, health drain, magic drain, silence (stops bard songs), turncoat (turns a summoned ally against you), smoke, explosive gas, anti-teleport and magic chains. **Regeneration squares** restore HP or SP.
- **Timed traps** run in **real seconds**. *Pausing does not stop them and you cannot save while one is running.* They come in two kinds: the Death Snares of Volume II, and tripwires.
- Every dungeon level **wraps round**: walk off one edge and you come back on the opposite side.

### 4.12 Legacy Mode

Legacy options are picked when you start a new game. A save that uses any of them shows an icon in the load/save lists.

| Option | What it does (in-game manual and option hints) |
|---|---|
| Individual Inventory | Each character has their own items and gold (16 slots each; fewer with *Misc Game Differences*). You pool or trade gold and items by hand. |
| Misc Game Differences | Volume I gets the special slot "S" for summoned monsters (six character slots), no archery, and no item charges — instead items have a small chance to vanish on each use. Inventories become 8 slots per character in Volume I and 10 in Volume II. Wineskins and Rogue identification are restricted to Volume III. Items and spells are restricted to the volume they came from. |
| Game Specific Songs | Volume I–II songs scale with dungeon difficulty and Volume III songs with the Bard's level. Spell Song, Sanctuary Score and Watchwood Melody get their original Volume II effects back. The Scarlet Bard is removed. |
| Use Unequipped Items | Items can be used in combat without equipping them (as on the C64). Equipping and unequipping in combat is removed. |
| Automap Disabled | No automap — map it yourself on grid paper. With *Misc Game Differences* also on, Volume III still keeps a simple walls-and-doors journal, as the original did. |
| Full XP Requirements | Up to **twice** the XP per level, **plus** "some exploits that helped with levelling": party attack allowed anywhere, the shop buys and sells charged items, and **all events and battles can be repeated** (section 9.2). |
| Save at Guild Only | Saving only inside a guild or camp; autosave only on entering one. Volume III still allows saving anywhere if *Misc Game Differences* is on, as the original did. |
| No Items in Empty Houses | Removes the remaster's hints and random gear from empty city houses. |

### 4.13 Finishing a volume and carrying the party on

When Mangar (Volume I) or Lagoth Zanta (Volume II) is dead, visit any Adventurer's Guild. A **Begin Volume II/III** option appears. You can take your characters across in one of three ways:

| Transfer | Result |
|---|---|
| Full Power Transfer | Characters exactly as they are, with all XP and items. |
| Moderate Power Transfer | Characters are levelled down to suit the new content; inventories kept. |
| Full Reset | Everyone goes back to level 1; inventories cleared. |

Characters waiting in the guild roster are transferred too. Save before you transfer. One player reports that **gold left in the bank does not follow you** into Volume III, so withdraw it first **[Reported]** (Steam discussion, 2021).

---

## 5. Walkthrough

### 5.1 Conventions used in the walkthrough

- **Coordinates** are written **E, N**: squares east and north of the **south-west corner** square of the current map, counting from **0**. So "10E 21N" is the square 10 columns in from the west edge and 21 rows up from the south edge. The automap (J) draws north at the top, so count from its bottom-left corner. These are the coordinates the game's own map files use; they were read out of those files for this guide.
- **Dungeon levels** are numbered the way you meet them: level 1 is the first one you enter, going **down** in a dungeon and **up** in a tower or castle.
- Riddle answers are given in CAPITALS. Where the game accepts more than one spelling, the alternatives are listed.
- Each volume's walkthrough follows a sensible order, but the game does not force it except where noted.

### 5.2 Volume I — Tales of the Unknown (condensed)

*The original DOS Bard's Tale I is covered level by level in the companion guide [BardsTale1.md](BardsTale1.md). The remaster keeps the original dungeon layouts (section 6 has its maps), so that guide's maps and routes apply. This section gives the remaster's quest chain, its coordinates and riddle answers, and the remaster-only details.*

**Skara Brae landmarks (30 × 30 city).**

| Place | Square | Notes |
|---|---|---|
| Adventurer's Guild | 24E 15N | Start; party management; "Begin Volume II" appears here after Mangar dies |
| Garth's Equipment Shoppe | 26E 18N | Closed at night |
| Review Board | 23E 20N | Levels and spell levels; closed at night |
| Roscoe's Energy Emporium | 12E 21N | SP refills, identifies special powers; open at night |
| Bank | 14E 25N | Remaster addition |
| Casino | 13E 6N | Remaster addition; blackjack |
| Scarlet Bard tavern (Rakhir Street) | 28E 5N | The only tavern that serves wine — drink it to find the **wine cellar**, the way into the sewers |
| Sewer entrance | 1E 1N | Leads straight down to **Sewers level 3** |
| Temple of the Mad God | entrance on its west side, 18E 13N–16N | Password for the catacombs (below) |
| Harkyn's Castle | 4E 24N | |
| Kylearan's Amber Tower | 27E 27N | Behind two iron gates (25E 27N, 27E 25N) |
| Mangar's Tower | 2E 2N | Needs the **Onyx Key**; iron gates at 2E 4N and 4E 2N |
| Longinus the Mad's house | 23E 0N | Remaster addition: random prophecies for Volumes II–III |
| City gate | 0E 15N | Blocked by snow until Mangar is dead |

**Guardian statues.** Walking into one wakes its guardian and starts a fight. They are worth avoiding at first and worth killing later.

| Square | Guardian | | Square | Guardian |
|---|---|---|---|---|
| 27E 7N | Samurai | | 4E 26N | Stone Giant |
| 22E 4N | Stone Giant | | 6E 24N | Grey Dragon |
| 20E 2N | Stone Giant | | 6E 26N | Golem |
| 3E 14N | Ogre Lord | | 6E 22N | Golem |
| 3E 7N | Ogre Lord | | 6E 6N | Ogre Lord |

**The quest chain.**

1. **Wine Cellar → Sewers (3 levels).** Mostly spiders, black widows and Spinner monsters. Inscriptions worth noting: "Golems are made of stone" (level 1, 17E 7N) and "Thor is the greatest son of Odin" (level 2, 12E 1N). Both are answers you will need later.
2. **Catacombs (3 levels)** — at the Temple of the Mad God, answer **TARJAN** when the priest asks for "the name of the Mad One". Level 1 has some of the game's best early XP: a pack of **66 Skeletons** at 3E 12N, and others of 39–52. On level 3, King Aildrek's burial chamber (20E 19N) holds a **Spectre**. Kill it for **the Eye**.
3. **Harkyn's Castle (3 levels, going up).**
   - Level 1: the **Crystal Sword** lies at 19E 0N. Berserkers at 16E 6N guard green warrior robes.
   - Level 2: a magic mouth at 9E 9N asks "Once man alive / Now living death / It drinketh blood / N' stealeth breath" — **VAMPIRE** (LICH and VAMPYRE also work); a wrong answer brings a Master Sorcerer. The **Silver Square** is at 0E 0N. A second mouth at 19E 0N asks for the word that ends "…lays a strength on friendly…" — **SHIELDS** (or SHIELD) — and gives the **Ybarrashield**.
   - Level 3: an old man at 3E 5N asks which tavern lies off Night Archer Street — **SKULL** (or SKULL TAVERN). A wrong answer starts a fight with him and two groups of Lesser Demons. At 12E 5N is the game's biggest fixed fight: **four groups of 99 Berserkers** (see section 9.2). The **Mad God statue** is at 21E 1N. Bring the Eye: it flies into the statue's socket and the Mad God wakes up. Beat him and you are teleported into Kylearan's gated courtyard (28E 28N in the city).
4. **Kylearan's Amber Tower (one level).**
   - 13E 10N: "Name the one of cold, foretold twofold!" — **STONE GOLEM** (or STONEGOLEM).
   - 12E 2N: "Name the endless byway and your path shall be guaranteed" — **SINISTER** (a street of Skara Brae). This opens a passage.
   - The **Crystal Golem** at 4E 1N reforms unless the killing blow is struck **with the Crystal Sword**. Equip it on a front-liner who can hit hard.
   - The **Silver Triangle** floats at 2E 20N.
   - Kylearan himself (17E 13N) turns out to be an ally and leaves the **Onyx Key**.
5. **Mangar's Tower (5 levels, going up)** — the Onyx Key opens it.
   - Level 2: at 4E 15N a mouth asks "Two shapes yours, one's around; Speak the shape and final found" — **CIRCLE**. You get the **Silver Circle**.
   - Level 3: eight **Mongo** fights. At 19E 12N an Old Man with two groups of Wraiths guards the **Master Key**, which also opens every iron gate in the city. At 10E 4N, "Speak the seven of the One God, in sequence" — **LIE, WITH, PASSION, AND, BE, FOREVER, DAMNED** (one word per prompt). Some of the words are etched on walls on this level.
   - Level 4: at 20E 9N, "Name the greatest son of Odin" — **THOR**. You get a **Thor Figurine**. Two Red Dragons wait at 21E 8N and a Vampire Lord at 12E 8N.
   - Level 5: at 10E 15N you need **all three silver shapes** (Square, Circle, Triangle), or you are thrown back to level 1. At 10E 21N a magic mouth asks "What can bind the mightiest foes?" — **SPECTRE SNARE** (or SPECTER SNARE); it gives the Spectre Snare item. **Mangar** is at 10E 20N with two Demon Lords and three Vampire Lords. When he dies, a portal back to the guild opens.

**Remaster notes for Volume I.** The Scarlet Bard tavern still hides the cellar. Bank, casino and Longinus are new. With *Misc Game Differences* on you get the original 6+1 party with the special slot "S" for summoned monsters, and no archery.

### 5.3 Volume II — The Destiny Knight

**Story.** Lagoth Zanta has broken the Destiny Wand into seven segments and hidden each one in a **Death Snare**: a puzzle room with a real-time timer. You must reassemble the wand at the Temple of Narn, where one Archmage becomes the **Destiny Knight**, and then face Lagoth.

**The world.** A forest wilderness 32 × 48 squares with six walled cities.

| Place in the forest | Square | What it is |
|---|---|---|
| Tangramayne | 3E 23N | Start city; Dark Domain |
| Ephesus | 15E 41N | Temple of Darkness → The Tombs; Scarlet Bard |
| Philippi | 15E 14N | Dargoth's Tower; Saradon's house |
| Colosse | 22E 32N | The Destiny Stone |
| Corinth | 4E 5N | Oscon's Fortress |
| Thessalonica | 25E 7N | Maze of Dread |
| The Sage's hut | 0E 0N | Sells lore and item information (section 7.7); later Lagoth's lair |
| Temple of Narn | 9E 2N | Where the wand is reforged |
| Kazdek the Stone Man | 25E 19N | Gives the Item of K |
| Fanskar's Castle | 17E 27N | Needs the Master Key |
| Grey Crypt | 8E 31N | Statue asks the crypt's name |
| Saradon's corpse | 29E 45N | Carries the WardStone |

**Recommended order:** Dark Domain → The Tombs (snare 1) → Fanskar's Castle (2) → Dargoth's Tower (3) → Maze of Dread (4) → Kazdek → Oscon's Fortress (5) → Grey Crypt (6) → Destiny Stone (7, plus the Dreamspell) → Temple of Narn → Lagoth Zanta. Saradon's Workshop is optional but holds the Harmonic Staff.

**General rules for the Death Snares** (from the scripts). Each snare's timer starts when you step on its trigger square and runs in **real time**. Pausing does not stop it and you cannot save inside it. If it runs out, the whole party dies and is sent back to the guild. **Save before you enter.**

| Snare | Where | Time limit |
|---|---|---|
| 1 | The Tombs, level 3 | 10 min |
| 2 | Fanskar's Castle | 4 min |
| 3 | Dargoth's Tower, level 5 | 12 min |
| 4 | Maze of Dread, level 3 | 12 min |
| 5 | Oscon's Fortress, level 4 | 12 min |
| 6 | Grey Crypt, level 2 | 15 min |
| 7 | Destiny Stone, level 3 | 30 min |

#### Tangramayne and the Dark Domain

Tangramayne's guild is at 2E 8N, Garth's at 2E 6N, the Review Board at 11E 4N and Roscoe's at 9E 9N. A Volume I party imported with a full transfer is ready for anything here. A fresh party should level in the streets first.

At the east edge (15E 8N) the **Magician to the King** asks you to rescue King Endor's daughter from the Dark Lord. She waits below. The **Dark Domain** has four levels:

- **Level 1:** eight Guardian fights. An old man at 12E 21N gives the clue "Below you now, thrice count the floors / play some light for the double doors". Stairs down are at 14E 21N.
- **Level 2:** a **Winged Creature** at 12E 5N offers to join. **Accept** — keep a slot free — because it is the only way across the chasm on level 4. A Medusa at 13E 10N is optional.
- **Level 3:** a magic mouth at 1E 18N wants **PASS**. Another at 14E 3N asks "Who's the Master of the Mind?" — **MANGAR**.
- **Level 4:** the double doors at 9E–10E 19N open only while a light song is playing: **Watchwood Melody** or **Seeker's Ballad**. The chasm (9E 10N–13N) needs the living Winged Creature in your party. The **Dark Lord** and three Daemons hold the throne room (10E 21N). The **Princess** is next to it at 11E 21N; let her join.

Bring her back alive to the Magician for an XP reward for every member. (If she dies on the way you still get the reward.)

#### Ephesus and The Tombs — Wand segment 1

In Ephesus, the **Scarlet Bard** at the Greysword Inn (south end of town) teaches new songs for gold. The **Temple of Darkness** at 8E 7N leads down into **The Tombs** (3 levels).

- **Level 1:** a magic mouth at 3E 1N announces the Dreamspell: "five magic words you must speak". Collect the words as you go (section 7.6).
- **Level 2:** the **Keymaster** (8E 10N) sells the **Master Key** for **50,000 gold**. Buy it as soon as you can afford it. It opens Fanskar's Castle and the iron gates in Philippi, Colosse and Corinth, and **stops spinners** while carried.
- **Level 3:** an old man doing a fireball trick (13E 0N) asks "The Name of it is the staff of:" — **OLD**. He tells you to ask the Sage about **FANSKAR**.

**Snare 1** (trigger 3E 10N; the teleporter at 21E 4N drops you there; 10 minutes). Wall clues: "And the old shall lead the way", "Pick yer poison, boys", "A party of sick people might escape where the healthy fail", "The won flame in ancient grip might cause the cloudy one to slip". The solution, as the script checks it:

1. Let the **Old Warrior** at 10E 11N join.
2. Have **every** party member drink from the foul fountain at 12E 9N, so everyone is poisoned.
3. Fight the **Toxic Giant** at 10E 7N. Because the whole party is sick, you can tear the **Torch!** out of its body.
4. Equip the Torch! on the Old Warrior and put him in **slot 1**, then return to 3E 10N. The cloudy face lets you pass.
5. The **Wand Segment 1** is at 8E 10N. Cure your poison afterwards.

#### Fanskar's Castle — Wand segment 2

Fanskar's Castle (17E 27N in the forest) only opens to the **Master Key**. Fanskar's bodyguard is at 17E 12N. **Fanskar** and "A Friend" are in his quarters at 20E 21N; kill them. A magic mouth at 21E 20N gives the Dreamspell word **HEAL**.

**Snare 2** (trigger 11E 9N; only 4 minutes). You face three doors in the east wall. The old man in black (13E 12N) says the right-hand door is safe, and the old man in white (13E 6N) says the man in black tells the truth. A mouth (12E 2N) warns: "The white shall lie". Both are lying, so take the **north door — the left-hand one as you face east** (from 12E 10N). The other two doors lead to a fiery cavalcade that kills the whole party. The left door teleports you on to the segment room, and **Wand Segment 2** is at 10E 5N.

#### Philippi, Saradon and Dargoth's Tower — Wand segment 3

In Philippi, **Dargoth's Tower** (13E 2N) is behind an iron gate (13E 4N; Master Key). **Saradon's house** (13E 15N) is behind a second gate (13E 12N) with a stone-shaped keyhole. That gate needs the **WardStone**, which is on Saradon's corpse out in the forest at 29E 45N. Saradon's Workshop holds the **Harmonic Staff** (6E 1N), which restores spell points. It is very useful against Lagoth.

**Dargoth's Tower** (5 levels, going up):

- **Level 2:** a battle test against statues. Winning it is what later earns the Sword of Zar in the Maze of Dread.
- **Level 3:** the Dreamspell word **DISRUPT** (magic mouth at 13E 8N). The mouth at 2E 6N wants three words in sequence: **EARTH, COMPASSED, FOUNTAIN**. Your route out of the level opens after that.
- **Level 5:** **Dargoth** and four Centrons are at 0E 20N. At 9E 12N, "Speak the ten in sequence and find the Death Snare" — **WATER, LIE, SLAVE, GOLD, HATE, ROOSTER, LARGE, EARLY, BARD, WOMEN**. Wall rhymes on this level hint at the later words (for example "Six we know will try to crow" — ROOSTER). The answer teleports you into the snare.

**Snare 3** (trigger 20E 5N; 12 minutes). You need the **Dagger!** token. The statue at **1E 0N** asks for your battle-cry — **HAVOK** (the clue is "Cry havok, and let slip the dogs of war") — and gives it. The route there runs east over the level's wrap-around edge, past a messenger mage (21E 6N) and two Web Dragons (21E 7N). With the Dagger! in the party, stand at **18E 5N**: a voice says "Look at the wall" and it opens. **Wand Segment 3** is one step west at 17E 5N. A letter on a table at 11E 9N reveals Dargoth's alliance with Lagoth.

#### Thessalonica and the Maze of Dread — Wand segment 4

The **Maze of Dread** stairs are at 11E 14N in Thessalonica. A magic mouth asks you to finish "Walk down the stairs to the maze of…" — **DREAD**. This is the home of the Graphnar Fist mercenaries, and has 3 levels. Each level has an **elevator** at 21E 1N (buttons 1–3) that goes straight to any level.

- **Level 2:** the Dreamspell word **MALLET** (10E 9N). A man at 10E 15N asks "…name the false while canst be caught" — **DER** ("red" backwards). If you won Dargoth's statue battle test, he gives you the **Sword of Zar**.
- **Level 3:** the Graphnar Lord and eight Elite Guards (4E 8N); the Arms Master and twelve pupils (10E 11N). "DANGER… real-time Puzzle-Snare" warns the sign at 21E 8N.

**Snare 4** (trigger 4E 16N; 12 minutes). The **Master Alchemist** at 6E 21N gives you a **Vial** each time you visit. The magic mouth at 7E 17N asks "Say to me the value of rote actions" — **ENDURABLE** — and drinks one Vial each time. A voice explains: "repetitiveness is definitely Endurable. At least up to five times". Shuttle between the Alchemist and the mouth **five times**. After the fifth answer you are teleported to the segment: **Wand Segment 4**, 10E 19N.

#### Kazdek, Corinth and Oscon's Fortress — Wand segment 5

**Kazdek** the Stone Man sleeps at 25E 19N in the forest. Wake him by speaking his name — **KAZDEK** — and he gives you the **Item of K**. **Oscon's Fortress** in Corinth (8E 13N, behind the iron gate at 8E 11N) will not let you in **without the Item of K**.

> **Before you go in:** snare 5 needs **three empty party slots**. Leave characters at the guild so you enter with **four or fewer**, and collect them afterwards.

- **Level 1:** a mouth asks you to complete "Pits of Fire. / The land of … / Sword of …" — **FIRE, KRILL, SILENCE**. In return it teaches the word **STILL**.
- **Level 2:** the Dreamspell word **STRIKE** (19E 16N). An old man asks a question whose answer is **DERVAK**. Answering summons **the Last Destroyer**; beat it and new stairs appear.
- **Level 3:** a mouth at 2E 12N says "Say it to ascend" — **STILL**.
- **Level 4:** **Oscon** himself (20E 5N) — "This will be the toughest battle of your lives". Mangar was his brother.

**Snare 5** (trigger 11E 14N; 12 minutes). Three statues — Rock (11E 11N), Paper (8E 14N) and Scissor (14E 14N) — each join your party if you name them: **ROCK**, **PAPER**, **SCISSOR**. Arrange them in **slots 1, 2 and 3 in the order Rock, Paper, Scissor**, then go to the magic mouth at 11E 17N. **Wand Segment 5** is at 11E 10N. Do not step into 15E 14N (fiery cavalcade).

#### The Grey Crypt — Wand segment 6

The **Grey Crypt** is in the forest at 8E 31N. A statue asks you to name the crypt — **GREY**. **No spells work inside**, but items (including wand segments and figurines) still do. It has 2 levels.

- **Level 1:** a Sphinx at 1E 7N wants a creature of the Crypt — **WIZE ONE** or **DEATH SWORD**.
- **Level 2:** the Dreamspell word **SHIELD** (4E 11N). A Vampire Dragon is at 1E 5N. Walking onto 13E 0N removes a spinner (or carry the Master Key).

**Snare 6** (trigger 11E 8N; 15 minutes). Four rooms must be entered in strict order — **room 1 (14E 2N) → room 2 (14E 6N) → room 3 (18E 2N) → room 4 (18E 6N)** — and the whole cycle repeated **three times**. A mistake resets the count ("MISTAKE! Seek knowledge near"). The Blue Mage (11E 4N) and the Grey Mage (21E 4N) hint at the sequence — and they do more than hint: talking to the **Grey Mage** opens the doors on the way to rooms 1 and 3 and closes those to rooms 2 and 4, and the **Blue Mage** does the reverse. So the route alternates between them: Grey Mage → room 1 → Blue Mage → room 2 → Grey Mage → room 3 → Blue Mage → room 4, three times over **[Verified]** (gamerwalkthroughs.com; the level script's door switches and room counter). After the third cycle you are teleported to the forest outside with **Wand Segment 6**.

#### Colosse and the Destiny Stone — Wand segment 7 and the Dreamspell

In Colosse the stone (2E 13N) is behind an iron gate (4E 13N; Master Key). A mage asks for "two things… to split the stone" — **FREEZE**, then **PLEASE**. (A tavern tip says "Traecham solved his task by chilling; he said 'F…'".)

- **Level 1:** a mage tossing a fiery sphere (8E 16N) demands "the plan" — **NEAR** (clue at 7E 4N: "the plan is near"). At **18E 9N** a mouth asks for the Dreamspell words "in order learned". The game expects exactly **SHIELD, MALLET, HEAL, STRIKE, DISRUPT**. Only an **Archmage** can then step forward and learn **ZZGO, the Dreamspell** (Archmage, 100 SP). Stairs down are at 17E 3N.
- **Level 2:** three statues — a pale old man (16E 4N), a small yellow dragon (16E 2N) and a blue lizard (18E 2N) — come to life when you look at them: Deathadren, Gandravalk and a Basilisk.
- **Level 3: Snare 7** (trigger 9E 4N; **30 minutes**).
  1. A magic mouth at 1E 13N: "name the hands which did the deed" — **STORM FISTS**.
  2. At 8E 10N, the riddle "of he who fought the evil one, and cast his fate within the Snare" — **ZEN MASTER**. The Zen Master joins you; put him in **slot 1**.
  3. At 18E 12N: "name to where went evil's call" — **GALE**. You receive **The Ring**. Equip it **on the Zen Master**.
  4. A shifting **door maze** of secret doors fills the block **10E–18E, 4N–8N**. Its start is **18E 7N** (a mouth there complains if the Zen Master is missing, not leading, or not wearing The Ring); its exit is the door north from 16E 8N onto **16E 9N**. With the Zen Master leading and wearing The Ring, walk from the start to the exit. Each time you arrive, the doors rearrange and you are sent back to the snare's start at 9E 4N — **seven runs** in all; after the seventh you are teleported to 16E 11N instead. To get back to the maze each time, return to the magic mouth at 1E 13N and answer **STORM FISTS** again: it teleports you to 14E 8N, a few steps from the start (a wrong answer drops you at 9E 12N). The automap redraws the current layout each time. The seven routes, all starting on 18E 7N and ending with the step north through the door **[Verified]** (gamerwalkthroughs.com, each route replayed against that run's door layout in the level script):

     | Run | Moves from 18E 7N |
     |---|---|
     | 1 | S3, W1, N1, W4, N1, E4, N1, W1, N2 |
     | 2 | S3, W6, N2, W1, N1, E2, S2, E2, N1, W1, N1, E2, N2 |
     | 3 | W1, S1, E1, S2, W8, N4, E3, S2, E3, N3 |
     | 4 | W1, S1, W2, N1, E1, N2 |
     | 5 | S3, W5, N1, E4, N1, W4, N1, E3, N2 (E3/W3 instead of E4/W4 in the middle also works) |
     | 6 | S3, W1, N2, W1, S2, W4, N1, E3, N2, E1, N2 |
     | 7 | S1, W6, S2, W2, N3, E6, N2 |
  5. At 15E 13N: "The one of whom is great in fame, restore to him his proper name" — **ARKAST**. **Wand Segment 7** is at 15E 14N, and you are told to seek Lagoth Zanta at the Sage's hut.

#### The Temple of Narn and Lagoth Zanta

At the **Temple of Narn** (9E 2N), have an **Archmage carrying all seven wand segments** approach the altar. The segments fuse into **The Scepter** and that Archmage becomes the **Destiny Knight**. Non-Archmages get "Nothing happened".

With the Scepter in the party, go to the **Sage's hut** (0E 0N). **Lagoth Zanta** waits with **two groups of 30 Balder Guards**. Good tools for this fight:

- **ZZGO** in combat: it turns illusions real, cures, fully heals, drops AC by 20, adds eight attacks and casts Mangar's Mallet (spell description).
- **Mangar's Mallet** (MAMA, 200–800 damage to every enemy group), and the long-lasting armour spells before you go in (Batchspell casts Mystical Armor among others).
- The **Harmonic Staff** for spell points.
- A Hunter's or hidden Rogue's critical hits, which ignore Lagoth's hit points.

Afterwards, return to a guild to **Begin Volume III**. A full power transfer is the comfortable choice.

### 5.4 Volume III — Thief of Fate

**Story.** Skara Brae has been destroyed by the Mad God Tarjan, who means to unmake reality. An old man in the ruined Review Board sends you, one dimension at a time, to recover the relics of the fallen heroes. You end in Malefia, Tarjan's own realm.

**Travel between dimensions** needs a **Chronomancer**, and each spell works on only one spot in the wilderness. The old man teaches each pair of spells when he sends you off. Every "Apport" spell has a matching "Reditus" spell — its code spelled backwards — that you cast on the **worn runestone ground where you arrived** to come home.

| Dimension | Cast to go (where) | Cast to return | Arrive at | What the old man wants |
|---|---|---|---|---|
| Arboria | **ARBO** at the Twilight Copse, 9E 8N | **OBRA** | Arboria 18E 20N | Valarian's Bow, Arrows of Life |
| Gelidia | **GELI** at Cold Peak, 2E 31N | **ILEG** | Gelidia 3E 15N | Wand of Power, Sphere of Lanatir |
| Lucencia | **LUCE** at the Crystal Spring, 29E 28N | **ECUL** | Lucencia 12E 13N | Crown of Truth, Belt of Alliria |
| Kinestia | **KINE** at the Old Dwarf Mine, 1E 4N | **ENIK** | Ferofist's, 0E 0N | Hammer of Wrath, Ferofist's Helm |
| Tenebrosia | **OLUK** at Shadow Rock, 31E 12N | **KULO** | Nowhere, 8E 14N | Helm of Justice, Sceadu's Cloak |
| Tarmitia | **AECE** in the Vale of Lost Warriors, 15E 16N | **ECEA** | Berlin, 0E 0N | Werra's Shield, Strifespear |
| Malefia | **EVIL** at Sulphur Springs, 31E 0N | **LIVE** | Malefia 10E 0N | Tarjan's death |

(Wilderness coordinates are on the 32 × 32 wilderness map. ARBO and OBRA are learned as Chronomancer level-1 spells; the others the old man teaches outright. Every one costs 10 SP.)

#### The opening: Refugee Camp, ruined Skara Brae and Brilhasti ap Tarj

You start in the **Refugee Camp** (just north of 25E 14N in the wilderness). **Scrapwood Tavern** is at 30E 18N and a small shrine at 1E 11N. **Skara Brae**'s ruins are at 16E 24N; enter facing east. Inside the ruins:

| Place | Square | Notes |
|---|---|---|
| Old Review Board | 23E 20N | The **old man**: quests, levels, Chronomancer conversion |
| Garth's | 26E 18N | |
| Old stables (storage room) | 4E 15N | Store items; the old man's relics end up here later |
| Bank / Casino | 14E 25N / 13E 6N | |
| Ruined Dragonbreath Inn | 21E 7N | The Scarlet Bard sings here (default songs only) |
| Temple of the Mad God | 18E 15N | Passwords below |
| Stairs to the catacombs | 23E 2N | |
| Longinus' house | 23E 0N | Search it twice for two prophecies: "Pray fate blesses you with a thief" and "A maze cares not if it amazes" |

The old man first sends you after **Brilhasti ap Tarj**, a necromancer of Tarjan's who lives beneath the temple. At the Temple of the Mad God the priest accepts four words:

| Say | Effect |
|---|---|
| **TARJAN** | Into the Catacombs (two levels; the second, the Tunnels, has "CHAOS" written in blood at 20E 0N) |
| **CHAOS** | Straight to UnterBrae level 1 |
| **SHADOW** | Straight to UnterBrae level 2 |
| **SWORD** | Straight to UnterBrae level 3 |

So once you know a later answer you can skip the levels before it.

**UnterBrae** (4 levels):

- **Level 1:** "Speak the rhyming word to pass through!" (11E 14N) — **BLUE**. The clues on this level are "The tint of melancholy…", "A splash of a noble's blood…" and "The shade of the winds' home…".
- **Level 2:** "I am nothing, I make nothing, but my opposite creates me even as it destroys me" (1E 3N) — **SHADOW**.
- **Level 3:** "I have no lips, yet my kiss is deadly…" (2E 0N) — **SWORD**.
- **Level 4:** **Brilhasti ap Tarj** with four Dark Guards (1E 20N). Lower the party's AC with songs and spells before the fight and keep a healer casting. A Hunter's or hidden Rogue's critical hit ends the fight fast.

Killing him lifts you back to the Review Board. The old man then gives the **"Brilhasti boost"**. In the game's own words, your warriors "are instantly advanced to level 35, while your mages are given the wisdom of a 5th level Archmage". In practice the remaster simulates the levelling for each character **[Reported]** (GOG forum; see section 9.2). The old man can then make one of your Archmages a **Chronomancer**.

#### Arboria — Valarian's Bow and the Arrows of Life

Cast **ARBO** at the Twilight Copse. You arrive at 18E 20N. **Hawkslayer**, an old friend, is asleep under a tree there and offers to join; he can come along through several dimensions. In Arboria:

- **Ciera Brannia** city (12E 12N; enter facing south): the King's castle (9E 10N), the **Sacred Grove** gate (7E 8N), a Wizard's Guild, temple and taverns. The King wants **Tslotha Garnath's head** before he will open Valarian's tomb. He also tells you Tslotha "can only be killed with the Nightspear… hidden in the top level of Valarian's Tower".
- **Fisherman's hut** (4E 17N): pay him **500 gold or more** and he teaches a caster **GILL (Gilles Gills)**, which lets you breathe underwater. Pay less and he only suggests **Arefolia** leaves (a pile at 18E 18N), which give short-lived water breathing. Buy a **wineskin** at a tavern before you go on.
- **Oak tree** (9E 5N): pick an **Acorn**.
- **Underwater Palace** (5E 17N): cast GILL (it stacks — cast it more than once for a longer stay; without it you drown a little each step). Inside, use your **wineskin** on the glowing spring to collect **Water of Life** (each fill gives two doses).
- **Valarian's Tower** (3E 4N; 4 levels, going up). On level 3 a stone disk blocks the core (around 1E 2N). **Use the Acorn**, then **use the wineskin of Water of Life** on it: an oak grows and lifts the disk. The **Nightspear** waits in a secret closet on level 4 (3E 4N).
- **Festering Pit** (17E 4N; 2 levels). Tslotha Garnath is in his throne room on level 2 (2E 11N). If you kill him without the **Nightspear** in the party he simply rises again. With it, his soul is trapped. Take **Tslotha's Head** and **Tslotha's Heart** from the body.
- Give the King the head. In the **Sacred Grove**, Valarian's tomb door (4E 3N) has a bowl in its chest. **Use Tslotha's Heart** on it, then the **Water of Life**. The heart starts pumping and the door opens. Mind the eternal flame next to it, which burns for 250 damage. **Valarian's Bow** and the **Arrows of Life** lie in the burial chamber (9E 0N).

Return with **OBRA** on the arrival square, and report to the old man.

#### Gelidia — the Wand of Power and the Sphere of Lanatir

Cast **GELI** at Cold Peak. In the frozen hut (5E 12N) a dead man's **diary** says the keep's wards can only be broken by the proper spells. The man was Alendar. The **Ice Keep** is at 10E 6N. Its stone guardian asks your name — **ALENDAR** or **HAWKSLAYER**. Inside, three walls each guard one of the three towers. Each wall is dispelled by casting a sequence of spells at it, and the riddle on the wall tells you the sequence:

| Wall (Ice Keep) | Riddle (abridged) | Cast, in order | Opens | Prize on the top floor |
|---|---|---|---|---|
| Shimmering aurora, 11E 9N | "Lift the veil, then counter it, false door frees, true door" | **LEVI, ANMA, PHDO** | White Tower | **Crystal Lens** (fight 6 White Wizards) |
| Four-armed creature, 0E 9N | "Wolf to sate hunger, a hero true but not one at all, focus its attention, but better not be seen at all" | **INWO, WIHE, FOFO, INVI** | Grey Tower | **Smokey Lens** (7 Grey Wizards) |
| Black wall, 11E 0N | "Bright light, loud thunder, whispered terror term, flaming guide…, join the wall…" | a light spell (MAFL, LERE or GRRE), then **SHSP, FEAR, SUEL, SPBI** | Black Tower | **Black Lens** (5 Black Wizards) |

The towers are small 5 × 5 four-level climbs. One wall carving reads "Cala and Hawkslayer… Anno Uno and eternity", and a crib bears the name "Utor". The **marble slab** at 5E 9N in the keep has three circles. Use the three lenses on it and stairs appear, leading down to the **Ice Dungeon**. A sign there says only "the name of his blood" opens Lanatir's tomb — **CALA** or **UTOR**. The **Wand of Power** and the **Sphere of Lanatir** are at 4E 0N on the lower level.

Return with **ILEG** at the worn ground (3E 15N).

#### Lucencia — the Crown of Truth and the Belt of Alliria

Cast **LUCE** at the Crystal Spring. The town **Celaria Bree** (10E 8N) has a temple, Wizard's Guild, tavern and **Bard's Hall**. The Wizard's Guild ("hall of wizards") is where mages buy **Divine Intervention (DIVA)** — about 50,000 gold per caster according to a remaster walkthrough (section 7.3). The bard's *Flower Ballad* tells which rose means what, which is the key to Alliria's tomb. Places in Lucencia:

| Square | Feature |
|---|---|
| 6E 11N | White rose bush |
| 4E 6N | Blue rose bush |
| 1E 1N | Red rose bush |
| 12E 2N | Yellow rose bush |
| 9E 4N | Bare rose bush (the rainbow rose) |
| near 1E 13N | The (Violet) **Mountain** |
| 4E 3N | **Cyanis' Tower** |
| 0E 7N | **Alliria's Tomb** |

1. Pick one of each coloured rose.
2. **The Mountain** (2 levels). The **Rainbow Dragon** lairs on level 2 (5E 0N). Kill it for the **Crystal Key**, and **use a wineskin on its blood** to collect **dragon blood**.
3. Use the dragon blood on the **bare bush** (9E 4N) and pick the **Rainbow Rose**.
4. **Cyanis' Tower** (3 levels): use the **Crystal Key** on the keyhole on level 1 (6E 4N). Cyanis weeps in a corner on level 3 (3E 2N) and attacks when disturbed. You can **kill him** or **cure his madness by casting FLAN, REST or HEAL on him**. Either way you get the **Magic Triangle**.
5. **Alliria's Tomb** (2 levels): a black crystal blocks the way north on level 1 (6E 15N). Ring the **Magic Triangle** there to shatter it. On level 2, shadowy figures each want one rose:

| Figure | Wants |
|---|---|
| 5E 0N | White Rose |
| 0E 4N | Blue Rose |
| 5E 8N | Red Rose |
| 11E 0N | Yellow Rose |
| 10E 5N ("the Flower of Alliria") | Rainbow Rose |

   Alliria's resting place (9E 5N) then gives the **Crown of Truth** and the **Belt of Alliria**.

Return with **ECUL**.

#### Kinestia — the Hammer of Wrath and Ferofist's Helm

Cast **KINE** at the Old Dwarf Mine. You arrive in **Ferofist's** halls (0E 0N). If Hawkslayer is not already with you, he blocks a hallway at 3E 2N and tests you with a riddle. The answer is **ICEBERG**, and then he joins. Passages lead to the **Barracks** (11E 0N), the **Private Quarter** (17E 4N or 17E 11N) and the **Workshop** (13E 17N).

1. **Right Key**: hidden in a corner of the Barracks (11E 2N).
2. **Left Key**: in the Private Quarter (8E 11N). A dying Ferofist (2E 15N) asks you to destroy what his alliance with the dark one created.
3. In the **Workshop**, the sealed floor portal (2E 3N) has two locks. Use the **Right Key** and turn it **18 times**, then the **Left Key** and turn it **15 times**. The portal opens.
4. Below lies Urmech's Paradise and then the **Viscous Plane** — cast **GILL** — whose portal (0E 0N) rises into Urmech's **Sanctum**.
5. **Urmech** sits on a scrap-metal throne (6E 7N) and asks whether you came for violence:
   - **"No, Accommodate"**: he tells his story and leaves peacefully.
   - **"Yes, Violence"**: you fight him. A broken Urmech can be repaired later if you carry a spanner, a lever, a nut and a bolt.

   His chest (7E 3N) holds **Ferofist's Helm** and the **Hammer of Wrath**. At 6E 2N stands his machine, which turns a **Warrior, Paladin, Bard, Hunter or Monk into a Geomancer** (section 4.2).

Return with **ENIK**.

#### Tenebrosia — the Helm of Justice and Sceadu's Cloak

Cast **OLUK** at Shadow Rock. You arrive in the region called **Nowhere** (8E 14N), where "night is day and day is night". **Black Scar** town (12E 11N) has temples, taverns, a Wizard's Guild and a Bard's Hall. Other places in Nowhere: the **Tar Quarry** (3E 13N), **Shadow Canyon** (11E 2N), the **Dark Copse** (2E 2N), and a door lying flat on the ground at 7E 7N — the way into **Sceadu's Demens**.

1. **Tar Quarry:** in the small building, use a **wineskin** on the fountain of black tar to collect **tar**.
2. **Dark Copse:** use the tar on the dry tree (5E 5N). It bursts into flame, and the **Shadow Door** lies in the ashes.
3. **Shadow Canyon:** "A castle is only as weak as its strongest wall". The canyon has crumbling walls (on the east side of 11E 9N and 1E 9N) that you can break through. The **Shadow Lock** is hidden in a crevice at 3E 7N.
4. At 7E 7N in Nowhere, use the **Shadow Door**, then the **Shadow Lock**. The door springs open.
5. **Sceadu's Demens** (2 levels; level 2 has several crumbling walls). **Sceadu** sits on his throne at 5E 13N on level 2. Defeat him for **Sceadu's Cloak** and the **Helm of Justice**.

Black Scar's Wizard's Guild is where the original game sold **Götterdämmerung (NUKE)**. One remaster player reports buying it about two-thirds of the way through Volume III **[Reported]**. Return with **KULO**.

#### Tarmitia — Werra's Shield and the Strifespear

Cast **AECE** in the Vale of Lost Warriors. You arrive in **Berlin**, the first of eight war-torn cities from different ages: Berlin, Stalingrad, Hiroshima, Troy, Rome, Nottingham, K'un Wang and the Wasteland. "Holes in time" link them. In each city a **ghostly death's-head** asks "Who am I?", and somewhere else a wind whispers a war god's name. Answer correctly and you are carried on to the next city:

| City (death's-head square) | Answer | Whisper heard in this city |
|---|---|---|
| Berlin (7E 4N) | **TYR**, then **WERRA** | ARES |
| Troy | **ARES** | SVARAZIC |
| Stalingrad | **SVARAZIC** | SDIABM |
| Wasteland | **SDIABM** (or PAVLISH) | MARS |
| Rome | **MARS** | ST. GEORGE |
| Nottingham | **ST. GEORGE** | YEN-LO-WANG |
| K'un Wang | **YEN-LO-WANG** | SUSA-NO-O |
| Hiroshima | **SUSA-NO-O** | TYR |

The chain ends back in Berlin, where the death's-head asks for **TYR** and then "my true name" — **WERRA** — and sends you into **Tarmitia** proper. Since you arrive in Berlin, **you can answer TYR and WERRA straight away** and skip the other seven cities (section 9.2).

In Tarmitia, **Werra** (9E 2N) fights you for his shield. When he falls he laughs it off, and then a horde of Black Slayers kills him for real. **Werra's Shield** is in the next room (10E 0N). A portal at 11E 11N returns you to the wilderness by the camp, or cast **ECEA**. (The Strifespear itself turns up in Malefia.)

#### The old man's death, Malefia and Tarjan

When you return from Tarmitia, the old man lies dying: Tarjan has struck him down. He has put **all the relics you brought him in the storage building near the entrance of Skara Brae** (the old stables, 4E 15N). He tells you that Hawkslayer has already gone ahead into Malefia. Collect the relics.

Cast **EVIL** at the stinking Sulphur Springs. **Malefia** has three 22 × 22 levels linked by corner teleporters. A song or spell that lets you avoid or flee random fights (for example Sir Robin's Tune) saves a lot of resources here.

- **Level 1:** Hawkslayer's skeleton (10E 2N) still holds the **Strifespear**.
- Six heroes have been turned into **black-ice statues**. **Use the matching relic** on each statue to free them:

| Level | Square | Statue | Use |
|---|---|---|---|
| 1 | 3E 16N | Alliria | Belt of Alliria |
| 2 | 18E 16N | Valarian | Valarian's Bow |
| 2 | 9E 12N | Lanatir | Sphere of Lanatir |
| 3 | 15E 20N | Sceadu | Sceadu's Cloak |
| 3 | 21E 2N | Ferofist | Ferofist's Helm |
| 3 | 12E 5N | Werra | Werra's Shield |

- When all six are free, the faint outline of a door appears in the north wall at **11E 7N** on level 3. Beyond it are two set battles:
  - at 11E 8N, a sacrifice ceremony: 3 Pit Demons, 20 Black Paladins, a High Priestess and 3 Rock Demons;
  - at 10E 11N: 10 Vortexes, 2 Black Dragons, 20 Tarjan Warriors and Redbeard, followed by a wave of lava.
- At 11E 11N the floor dissolves and you fall into **Tarjan's realm**.
- **Tarjan** (3E 2N) first conjures Lorini, two High Priestesses, 30 Black Slayers and 30 Rock Demons. If you survive, he joins a second fight himself, with 30 Vampire Lords, 30 Black Slayers and 30 Rock Demons. Kill him to finish the trilogy.

Useful in these fights: PREC and ANMA against hostile magic, DIVA (Divine Intervention), NUKE, Earth Maw and Fatal Fist, the stacking combat songs, and hidden Rogues and Hunters for critical hits. In the original game the prophecy "pray fate blesses you with a thief" meant a Rogue was needed to finish Tarjan. The remaster's script for these fights has no class check at all — they are ordinary battles. A one-way gate at 0E 0N of Tarjan's realm returns you to the wilderness.

---

## 6. Maps

**In the game.** The remaster maps every square you walk on. Press **J** for the journal map (with icons for stairs, portals, hazards, regeneration squares and events) or **M** for the minimap. **F2** shows the original cloth map. Teleporters, darkness and spinners can make the party "lose its bearings" (rotating compass icon). While that happens the automap cannot place you reliably. A compass effect (MACO, Kiel's Overture) shows your facing, Scry Site (SCSI) tells you where you are, and — with *Game Specific Songs* off — the Watchwood Melody makes the party resistant to disorientation, so it can keep mapping after teleports. With the *Automap Disabled* legacy option on, you are back to graph paper.

**Volume I maps.** The sixteen dungeon levels of *Tales of the Unknown* are drawn below. *Provenance:* these are the wall, door and secret-door layouts **decoded from the remaster's own map files** (`resources.assets`). The decoding was checked edge for edge against those files (all 30,976 dungeon sides). The same maps illustrate the companion DOS guide [BardsTale1.md](BardsTale1.md), because the remaster keeps the original layouts.

*Legend:* north is up and west is left, so square **0E 0N** is the **bottom-left** corner and each map is 22 × 22 squares. A pale grey edge is a wall, a green edge is a door, and an amber dashed edge is a secret door or a one-way passage. The maps show walls only. Stairs, specials and encounters are listed in section 5.2. Every level wraps round at its edges.

#### Wine Cellar

![Wine Cellar map](maps/BardsTale1/01-wine-cellar-map.svg)

#### Sewers — level 1

![Sewers — level 1 map](maps/BardsTale1/02-sewers-level-1-map.svg)

#### Sewers — level 2

![Sewers — level 2 map](maps/BardsTale1/03-sewers-level-2-map.svg)

#### Sewers — level 3

![Sewers — level 3 map](maps/BardsTale1/04-sewers-level-3-map.svg)

#### Catacombs — level 1

![Catacombs — level 1 map](maps/BardsTale1/05-catacombs-level-1-map.svg)

#### Catacombs — level 2

![Catacombs — level 2 map](maps/BardsTale1/06-catacombs-level-2-map.svg)

#### Catacombs — level 3

![Catacombs — level 3 map](maps/BardsTale1/07-catacombs-level-3-map.svg)

#### Harkyn's Castle — level 1

![Harkyn's Castle — level 1 map](maps/BardsTale1/08-harkyns-castle-level-1-map.svg)

#### Harkyn's Castle — level 2

![Harkyn's Castle — level 2 map](maps/BardsTale1/09-harkyns-castle-level-2-map.svg)

#### Harkyn's Castle — level 3

![Harkyn's Castle — level 3 map](maps/BardsTale1/10-harkyns-castle-level-3-map.svg)

#### Kylearan's Amber Tower

![Kylearan's Amber Tower map](maps/BardsTale1/11-kylearans-tower-map.svg)

#### Mangar's Tower — level 1

![Mangar's Tower — level 1 map](maps/BardsTale1/12-mangars-tower-level-1-map.svg)

#### Mangar's Tower — level 2

![Mangar's Tower — level 2 map](maps/BardsTale1/13-mangars-tower-level-2-map.svg)

#### Mangar's Tower — level 3

![Mangar's Tower — level 3 map](maps/BardsTale1/14-mangars-tower-level-3-map.svg)

#### Mangar's Tower — level 4

![Mangar's Tower — level 4 map](maps/BardsTale1/15-mangars-tower-level-4-map.svg)

#### Mangar's Tower — level 5

![Mangar's Tower — level 5 map](maps/BardsTale1/16-mangars-tower-level-5-map.svg)

**Volumes II and III.** No verified map images are included for *The Destiny Knight* (33 areas) or *Thief of Fate* (71 areas). Use the in-game automap, and the coordinates given throughout section 5 (all read from the game's map files). With the Bard's Tale Trilogy trainer from this repository, its Maps tab draws every one of the 121 areas from your own installation, with your party's position on it.

---

## 7. Reference

### 7.1 Classes at a glance

| Class | Type | Available | Weapons/armour | Signature |
|---|---|---|---|---|
| Warrior | fighter | creation | nearly all | +1 attack per 4 levels after the first |
| Paladin | fighter | creation (Human, Elf, Dwarf) | most, incl. some others can't use | multiple attacks; resists evil magic |
| Rogue | fighter | creation | light | traps, hiding, critical hits from the shadows |
| Bard | fighter | creation (not Half-Orc or Gnome) | warrior weapons | songs (one per level, then a drink) |
| Hunter | fighter | creation (not Elf, Hobbit or Half-Elf) | most | critical hits (instant kills) |
| Monk | fighter | creation (not Half-Orc) | does best unarmed | multiple attacks; AC bonus per level |
| Conjurer | caster | creation | robes, staves | healing, light, TRZP, summons, APAR |
| Magician | caster | creation | robes, staves | enchantment, armour, Phase Door, Restoration |
| Sorcerer | caster | spell lvl 3 in one other art | — | illusions, detection, PREC, Mage Maelstrom |
| Wizard | caster | spell lvl 3 in two other arts | — | demons and undead summons, Wizard War |
| Archmage | caster | lvl 3 in all four arts; from Volume II | — | all earlier spells plus Archmage spells; only an Archmage can learn ZZGO or become Destiny Knight |
| Chronomancer | caster | an Archmage; Volume III | — | dimension travel; loses all previous spells |
| Geomancer | caster | Warrior, Paladin, Bard, Hunter or Monk at Urmech's machine | keeps fighter gear | earth magic |

Race restrictions come from the in-game manual's race pages (section 2.1).

### 7.2 Races

See the base-attribute and class table in section 2.1. In short: **Dwarves** and **Half-Orcs** make the toughest fighters but cannot be casters (Dwarves) or are poor ones (Half-Orc Intelligence 3). **Gnomes** and **Elves** are the natural casters. **Hobbits** are the natural Rogues (Dexterity 12, Luck 10).

### 7.3 Spells

All codes, schools, spell levels and spell-point costs below were **read from the remaster's spell table in the installed game data**. They are the default (non-legacy) values; *Misc Game Differences* restricts spells to the volume they came from. You can cast any spell you know by typing its code. A caster knows every spell of a school up to their spell level in it.

#### Conjurer

| Code | Spell | Lvl | SP |
|---|---|---|---|
| ARFI | Arc Fire | 1 | 3 |
| MAFL | Mage Flame | 1 | 2 |
| SOSH | Sorcerer Shield | 1 | 3 |
| TRZP | Trap Zap | 1 | 2 |
| BASK | Battleskill | 2 | 4 |
| FRFO | Freeze Foes | 2 | 3 |
| MACO | Kiel's Magic Compass | 2 | 3 |
| WOHL | Word Of Healing | 2 | 4 |
| LERE | Lesser Revelation | 3 | 5 |
| LEVI | Levitation | 3 | 4 |
| MAST | Arcyne's Magestar | 3 | 3 |
| WAST | Warstrike | 3 | 5 |
| FLRE | Flesh Restore | 4 | 5 |
| INWO | Elik's Instant Wolf | 4 | 6 |
| POST | Poison Strike | 4 | 6 |
| GRRE | Greater Revelation | 5 | 7 |
| SHSP | Shock Sphere | 5 | 7 |
| WROV | Wrath Of Valhalla | 5 | 7 |
| FLAN | Flesh Anew | 6 | 9 |
| INOG | Elik's Instant Ogre | 6 | 9 |
| MALE | Major Levitation | 6 | 8 |
| APAR | Apport Arcane | 7 | 15 |
| FAFO | Far Foe | 7 | 18 |
| INSL | Elik's Instant Slayer | 7 | 12 |
| REGN | Regeneration | 7 | 9 |

#### Magician

| Code | Spell | Lvl | SP |
|---|---|---|---|
| AIAR | Air Armor | 1 | 3 |
| QUFI | Quick Fix | 1 | 3 |
| SCSI | Scry Site | 1 | 2 |
| STLI | Sabhar's Steelight Spell | 1 | 2 |
| VOPL | Vorpal Plating | 1 | 3 |
| AREN | Area Enchant | 2 | 5 |
| HOWA | Holy Water | 2 | 4 |
| MAGA | Mage Gauntlets | 2 | 5 |
| WIST | Wither Strike | 2 | 5 |
| MIMI | Mithril Might | 3 | 7 |
| MYSH | Ybarra's Mystic Shield | 3 | 6 |
| OGST | Oscon's Ogre Strength | 3 | 6 |
| STFL | Starflare | 3 | 6 |
| DRBR | Dragon Breath | 4 | 7 |
| SPTO | Spectre Touch | 4 | 8 |
| STSI | Sabhar's Stonelight Spell | 4 | 7 |
| ANMA | Anti-Magic | 5 | 8 |
| ANSW | Aker's Animated Sword | 5 | 8 |
| GIST | Giant Strength | 5 | 10 |
| STTO | Stone Touch | 5 | 8 |
| PHDO | Phase Door | 6 | 9 |
| YMCA | Ybarra's Mystical Coat of Armor | 6 | 10 |
| DEST | Death Strike | 7 | 14 |
| ICES | Ice Storm | 7 | 11 |
| REST | Restoration | 7 | 12 |
| SASP | Safety Spell | 7 | 30 |
| STON | Stone To Flesh | 7 | 20 |
| WZWA | Wizard Wall | 7 | 11 |

#### Sorcerer

| Code | Spell | Lvl | SP |
|---|---|---|---|
| HYIM | Hypnotic Image | 1 | 5 |
| LOTR | Locate Traps | 1 | 2 |
| MIJA | Mangar's Mind Jab | 1 | 3 |
| PHBL | Phase Blur | 1 | 2 |
| DISB | Disbelieve | 2 | 4 |
| FEAR | Word Of Fear | 2 | 4 |
| MIFI | Mangar's Mind Fist | 2 | 4 |
| TADU | Target-Dummy | 2 | 4 |
| CURS | Curse | 3 | 5 |
| SESI | Second Sight | 3 | 6 |
| VANI | Kylearan's Vanishing Spell | 3 | 6 |
| WIWO | Wind Wolf | 3 | 5 |
| CAEY | Cat Eyes | 4 | 7 |
| INVI | Kylearan's Invisibility Spell | 4 | 7 |
| WIWA | Wind Warrior | 4 | 6 |
| DIIL | Disrupt Illusion | 5 | 8 |
| MIBL | Mangar's Mind Blade | 5 | 10 |
| WIOG | Wind Ogre | 5 | 7 |
| MIWP | Mind Warp | 6 | 9 |
| WIDR | Wind Dragon | 6 | 10 |
| MAGM | Mage Maelstrom | 7 | 40 |
| PREC | Preclusion | 7 | 50 |
| SOSI | Sorcerer Sight | 7 | 11 |
| WIGI | Wind Giant | 7 | 12 |
| WIHE | Wind Hero | 7 | 16 |

#### Wizard

| Code | Spell | Lvl | SP |
|---|---|---|---|
| FOFO | Fanskar's Force Focus | 1 | 11 |
| REDE | Repel Dead | 1 | 4 |
| SUDE | Summon Dead | 1 | 6 |
| SUEL | Summon Elemental | 1 | 10 |
| DEBA | Demon Bane | 2 | 8 |
| GATE | Gate | 2 | 12 |
| LESU | Lesser Summoning | 2 | 8 |
| DISP | Dispossess | 3 | 10 |
| FLCO | Flame Column | 3 | 14 |
| SUPH | Summon Phantom | 3 | 10 |
| ANDE | Animate Dead | 4 | 11 |
| PRSU | Prime Summoning | 4 | 12 |
| SOWH | Storal's Soul Whip | 5 | 13 |
| SPBI | Baylor's Spell Bind | 5 | 14 |
| BEDE | Beyond Death | 6 | 18 |
| DMST | Demon Strike | 6 | 14 |
| SPSP | Spell Spirit | 6 | 15 |
| GRSU | Greater Summoning | 7 | 22 |
| HERB | Summon Herb | 7 | 25 |
| WIZW | Wacum's Wizard War | 7 | 16 |

#### Archmage

ZZGO is listed under the Archmage school but at "level 0": no spell level teaches it. It is learned only at the Destiny Stone (section 5.3).

| Code | Spell | Lvl | SP |
|---|---|---|---|
| ZZGO | DreamSpell | 0 | 100 |
| HAFO | Oscon's Haltfoe | 1 | 15 |
| MEME | Melee Men | 1 | 20 |
| RIME | Rimefang | 1 | 20 |
| BASP | Batchspell | 2 | 28 |
| WIMA | Wind Mage | 2 | 14 |
| CAMR | Camaraderie | 3 | 26 |
| NILA | Fanskar's Night Lance | 4 | 30 |
| HEAL | Heal All | 5 | 50 |
| BRKR | The Brothers Kringle | 6 | 60 |
| MAMA | Mangar's Mallet | 7 | 80 |

#### Chronomancer

The level-0 spells are the dimension-travel pairs the old man teaches during the quest (section 5.4).

| Code | Spell | Lvl | SP |
|---|---|---|---|
| AECE | Apport Tarmitia | 0 | 10 |
| ECEA | Reditus Tarmitia | 0 | 10 |
| ECUL | Reditus Lucencia | 0 | 10 |
| ENIK | Reditus Kinestia | 0 | 10 |
| EVIL | Apport Malefia | 0 | 10 |
| GELI | Apport Gelidia | 0 | 10 |
| ILEG | Reditus Gelidia | 0 | 10 |
| KINE | Apport Kinestia | 0 | 10 |
| KULO | Reditus Tenebrosia | 0 | 10 |
| LIVE | Reditus Malefia | 0 | 10 |
| LUCE | Apport Lucencia | 0 | 10 |
| OLUK | Apport Tenebrosia | 0 | 10 |
| ARBO | Apport Arboria | 1 | 10 |
| OBRA | Reditus Arboria | 1 | 10 |
| VITL | Vitality | 1 | 12 |
| COLD | Frost Force | 2 | 20 |
| WIFI | Witherfist | 2 | 20 |
| GOFI | God Fire | 3 | 25 |
| STUN | Stun | 3 | 30 |
| FADE | Far Death | 4 | 50 |
| LUCK | Luck Chant | 4 | 45 |
| OLAY | Youth | 5 | 60 |
| WHAT | Identify | 5 | 60 |
| FOTA | Force Of Tarjan | 6 | 70 |
| GRRO | Grave Robber | 6 | 65 |
| FAFI | Fatal Fist | 7 | 100 |
| SHSH | Shadow Shield | 7 | 60 |

#### Geomancer

| Code | Spell | Lvl | SP |
|---|---|---|---|
| EADA | Earth Dagger | 1 | 5 |
| EASO | Earth Song | 1 | 5 |
| EAWA | Earth Ward | 1 | 8 |
| EAEL | Earth Elemental | 2 | 15 |
| TREB | Trebuchet | 2 | 10 |
| WAWA | Wall Warp | 2 | 15 |
| ROAL | Roscoe's Alert | 3 | 20 |
| ROCK | Petrify | 3 | 18 |
| SAST | Sandstorm | 4 | 25 |
| SUSO | Succor Song | 4 | 20 |
| GLST | Glacier Strike | 5 | 40 |
| SANT | Sanctuary | 5 | 30 |
| MABA | Magma Blast | 6 | 50 |
| PATH | Pathfinder | 6 | 40 |
| EAMA | Earth Maw | 7 | 80 |
| JOBO | Jolt Bolt | 7 | 60 |

#### Spells outside the schools

| Code | Spell | SP | How you get it |
|---|---|---|---|
| ZZGO | Dreamspell | 100 | Volume II, Destiny Stone level 1 (Archmages only). In combat it turns illusions real, cures, heals, lowers AC by 20, adds eight attacks and casts Mangar's Mallet. Out of combat it escapes the current dungeon. |
| GILL | Gilles Gills | 10 | Volume III, the Arboria fisherman (500+ gold). Water breathing; it stacks. |
| DIVA | Divine Intervention | 250 | Volume III: taught for gold at the **hall of wizards (Wizard's Guild) in Celaria Bree**, Lucencia **[Verified]** (the Bard's Tale Compendium for the original; a remaster walkthrough on sorcerers.net; the remaster's Celaria Bree map has a Wizard's Guild building, and its "hall of wizards" screen offers "Thou may learn {spell} for {price} gold"). The remaster walkthrough has two characters paying **50,000 gold each** **[Reported]**. No map script teaches it. Same list of combat effects as ZZGO. |
| NUKE | Götterdämmerung | 150 | Volume III; about 2,000 damage to the enemy (spell description). Bought in Volume III **[Reported]**; Black Scar's Wizard's Guild in the original. The remaster's Black Scar map does have a Wizard's Guild, and no map script teaches NUKE, so a guild purchase is the only route the game data leaves open; the remaster's price was not found. |

**Spells worth knowing early:** MAFL/STLI (light), SOSH and MYSH (party armour), TRZP (100 % trap disarm), LOTR/SESI (detect traps within 30'), MACO/SCSI (compass, position), LEVI (portals), PHDO (walk through a wall), APAR (teleport), FLAN and REST (heal and cure), PREC (stop enemy summoning), ANMA (resist enemy spells), MAMA and NILA (Archmage damage).

### 7.4 Bard songs

Song effects are the game's own descriptions, shortened. "Explore" is the effect when played outside combat; "combat" is the effect when played in a fight.

| Song | First volume | Explore / combat effect |
|---|---|---|
| Falkentyne's Fury | I | Combat: berserker rage, more party damage (stacks) |
| Seeker's Ballad | I | Explore: light. Combat: better chance to hit |
| Wayland's Watch | I | Foes do less damage |
| Badh'r Kilnfest | I | Explore: heals the Bard. Combat: heals the party |
| Traveller's Tune | I | Party harder to hit (more agile) |
| Lucklaran | I | Partial anti-magic: protection from spells |
| Archer's Tune | II | Doubles party missile damage; halves enemy missile damage |
| Spell Song | II | Party spells hit harder at close range; enemy spells do less (Volume II legacy: better saving throws) |
| Sanctuary Score | II | Lowers AC and improves flight, dodging, spell and trap resistance |
| Melee March | II | Melee does more damage and takes less |
| Zanduvar Carack | II | Explore: trap protection. Combat: healing |
| Rhyme of Duotime | II | Explore: double SP regeneration. Combat: extra attacks |
| Watchwood Melody | II | Light, may work in anti-magic; resists disorientation (automap after teleports, no spinning) |
| Sir Robin's Tune | III | Explore: lets you run before combat starts. Combat: stops monsters calling for help |
| Safety Song | III | Anti-monster aura: no random encounters |
| Bringaround Ballad | III | Explore: heals the Bard. Combat: heals everyone |
| Kiel's Overture | III | Explore: compass. Combat: casts Trebuchet for one round |
| Minstrel Shield | III | Explore: lower AC. Combat: party takes half damage from attacks |

Volume III's Bard's Halls also sing story ballads (*Dragon Song*, *Flower Ballad*, *Gale of Gods*, *Evil's Bane*) that hide puzzle clues.

### 7.5 Riddle, password and answer table

Every answer below was read from the game's scripts. Alternatives the game accepts are separated by "/".

| Vol. | Where | Prompt (short) | Answer |
|---|---|---|---|
| I | Skara Brae, Temple of the Mad God | the name of the Mad One | TARJAN |
| I | Harkyn's Castle 2, 9E 9N | "Once man alive, now living death…" | VAMPIRE / LICH / VAMPYRE |
| I | Harkyn's Castle 2, 19E 0N | "…lays a strength on friendly…" | SHIELDS / SHIELD |
| I | Harkyn's Castle 3, 3E 5N | tavern off Night Archer Street | SKULL / SKULL TAVERN |
| I | Kylearan's Tower, 13E 10N | "the one of cold, foretold twofold" | STONE GOLEM / STONEGOLEM |
| I | Kylearan's Tower, 12E 2N | "the endless byway" | SINISTER |
| I | Mangar's Tower 2, 4E 15N | "Two shapes yours, one's around" | CIRCLE |
| I | Mangar's Tower 3, 10E 4N | the seven words of the One God | LIE · WITH · PASSION · AND · BE · FOREVER · DAMNED |
| I | Mangar's Tower 4, 20E 9N | greatest son of Odin | THOR |
| I | Mangar's Tower 5, 10E 21N | "What can bind the mightiest foes?" | SPECTRE SNARE / SPECTER SNARE |
| II | Dark Domain 3, 1E 18N | "Speak the word to pass by" | PASS |
| II | Dark Domain 3, 14E 3N | "Master of the Mind" | MANGAR |
| II | Tombs 3, 13E 0N | "the staff of:" | OLD |
| II | Dargoth's Tower 3, 2E 6N | "Speak the three, in sequence" | EARTH · COMPASSED · FOUNTAIN |
| II | Dargoth's Tower 5, 9E 12N | "Speak the ten in sequence" | WATER · LIE · SLAVE · GOLD · HATE · ROOSTER · LARGE · EARLY · BARD · WOMEN |
| II | Dargoth's Tower 5, 1E 0N | battle-cry | HAVOK |
| II | Thessalonica, Maze stairs | "…the maze of…" | DREAD |
| II | Maze of Dread 2, 10E 15N | "name the false" colour | DER |
| II | Maze of Dread 3, 7E 17N | "value of rote actions" (×5) | ENDURABLE |
| II | Forest, Kazdek (25E 19N) | wake the stone man | KAZDEK |
| II | Oscon's Fortress 1 | Pits of… / land of… / Sword of… | FIRE · KRILL · SILENCE |
| II | Oscon's Fortress 2 | the old man's question | DERVAK |
| II | Oscon's Fortress 3, 2E 12N | "Say it to ascend" | STILL |
| II | Oscon's Fortress 4 | the three statues | ROCK, PAPER, SCISSOR |
| II | Forest, Grey Crypt (8E 31N) | name this crypt | GREY |
| II | Grey Crypt 1, 1E 7N | a creature of the Crypt | WIZE ONE / DEATH SWORD |
| II | Colosse, Destiny Stone gate | two things to split the stone | FREEZE, then PLEASE |
| II | Destiny Stone 1, 8E 16N | "what the plan is" | NEAR |
| II | Destiny Stone 1, 18E 9N | the Dreamspell words | SHIELD · MALLET · HEAL · STRIKE · DISRUPT |
| II | Destiny Stone 3, 1E 13N | "name the hands which did the deed" | STORM FISTS |
| II | Destiny Stone 3, 18E 12N | "to where went evil's call" | GALE |
| II | Destiny Stone 3, 15E 13N | "restore to him his proper name" | ARKAST |
| II | Destiny Stone 3, 8E 10N | he who "cast his fate within the Snare" | ZEN MASTER |
| III | Skara Brae, Temple of the Mad God | the name of the Mad One | TARJAN / CHAOS / SHADOW / SWORD (see 5.4) |
| III | UnterBrae 1, 11E 14N | the rhyming word | BLUE |
| III | UnterBrae 2, 1E 3N | "I am nothing, I make nothing…" | SHADOW |
| III | UnterBrae 3, 2E 0N | "I have no lips, yet my kiss is deadly…" | SWORD |
| III | Gelidia, Ice Keep guardian | your name, defender | ALENDAR / HAWKSLAYER |
| III | Gelidia, Ice Dungeon 2, 4E 3N | the name of his blood | CALA / UTOR |
| III | Kinestia, Ferofist's 3E 2N | Hawkslayer's riddle | ICEBERG |
| III | Tarmitia cities | "Who am I?" | see the table in 5.4 (Berlin: TYR, then WERRA) |

### 7.6 The Dreamspell words (Volume II)

| Word | Where you hear it |
|---|---|
| (intro) | The Tombs 1, 3E 1N: "five magic words you must speak" |
| HEAL | Fanskar's Castle, 21E 20N |
| DISRUPT | Dargoth's Tower 3, 13E 8N |
| MALLET | Maze of Dread 2, 10E 9N |
| STRIKE | Oscon's Fortress 2, 19E 16N |
| SHIELD | Grey Crypt 2, 4E 11N |

Speak them at the Destiny Stone as **SHIELD, MALLET, HEAL, STRIKE, DISRUPT**. That is the order the game checks, which is not the order you find them.

### 7.7 The Sage's prices (Volume II, 0E 0N)

The Sage answers questions for gold. Place and character topics:

| Topic | Gold | | Topic | Gold |
|---|---|---|---|---|
| The Tombs | 2,500 | | Grey Crypt | 125,000 |
| Fanskar | 5,500 | | Destiny Stone | 230,000 |
| Dargoth | 10,000 | | Lagoth Zanta | 1,000 |
| Maze of Dread | 48,000 | | Scarlet Bard (not in legacy-songs games) | 3,500 |
| Oscon | 120,000 | | Saradon | 10,000 |
| Kazdek | 5,000 | | | |

Item topics cost **500 each**. What he says about them:

| Item | Effect (Sage) |
|---|---|
| Elf Boots, Luckshield | Luck against bad spells, thrown weapons and dragon breath |
| Death Stars | 16–64 damage, 60' |
| Mage Staff | Regenerates SP, boosts armour |
| Thief Dagger | Better hiding in shadows |
| Kato's Bracer | A monster ally given it is unlikely to turn on you |
| Ag's Arrows / Mithril Arrows / Zen Arrows | 24–96 at 90' / 6–24 at 50' / 40–160 at 70' |
| Ring of Return | Casts Safety Spell (back to the guild, minus your gold) |
| Breathring | Protection from breath attacks |
| Wizhelm | Casts Wizard War |
| Speedboots | Help running from fights |
| Drums of Death | Casts Death Strike |
| Song Axe | Returns when thrown; 64–256 at 80' |
| Trick Brick | Makes a Wizard Wall |
| Aram's Knife | 128–512, thrown at any range |
| Angra's Eye | Casts Batchspell |
| Thor's Hammer | 32–128 at 70', returns |
| Sword of Zar | Throwable to 80' for 96–384 |
| Nospen Ring | Deactivates spinners |
| Ali's Carpet | Permanent levitation |
| Troll Ring | Regenerates HP |
| Bardsword | The Bard never loses their voice |
| Sorcerstaff | Destroys illusions, stops more being summoned, reveals doppelgangers |
| Dayblade | 3–33 damage; reveals the way |
| Figurines | Summon an ally when used: Slayer, Storm Giant, Ogre, Bulldozer, the Kringle Brothers (fill the party), Blast Dragon, Herb, Master Mage, Vanquisher |

### 7.8 Quest items by volume

| Volume | Item | Where | Used for |
|---|---|---|---|
| I | Eye | Catacombs 3, King Aildrek (20E 19N) | Waking the Mad God statue (Harkyn's 3) |
| I | Crystal Sword | Harkyn's 1, 19E 0N | Killing the Crystal Golem for good |
| I | Silver Square / Triangle / Circle | Harkyn's 2 (0E 0N) / Kylearan's (2E 20N) / Mangar's 2 (4E 15N) | Passing 10E 15N on Mangar's 5 |
| I | Onyx Key | Kylearan (17E 13N) | Entering Mangar's Tower |
| I | Master Key | Mangar's 3 (19E 12N) | Every iron gate in Skara Brae |
| II | Master Key | The Tombs 2, Keymaster, 50,000 gold | Fanskar's Castle and the iron gates; stops spinners |
| II | Torch! | Toxic Giant, Tombs 3 | Snare 1 |
| II | Dagger! | Statue, Dargoth's 5 (1E 0N) | Snare 3 |
| II | Vial | Master Alchemist, Maze 3 | Snare 4 |
| II | Item of K | Kazdek (forest 25E 19N) | Entering Oscon's Fortress |
| II | WardStone | Saradon's corpse (forest 29E 45N) | The gate to Saradon's house |
| II | Harmonic Staff | Saradon's Workshop (6E 1N) | Restores spell points |
| II | The Ring | Destiny Stone 3 (18E 12N) | Snare 7 (equip on the Zen Master) |
| II | Wand Segments 1–7 → The Scepter | the seven snares → Temple of Narn | Destiny Knight; Lagoth Zanta |
| III | Acorn, Water of Life, Nightspear | Arboria | Valarian's Tower; Tslotha |
| III | Tslotha's Head / Heart | Festering Pit | The King / Valarian's tomb |
| III | Crystal / Smokey / Black Lens | White / Grey / Black Towers | The Ice Keep slab |
| III | Crystal Key, dragon blood | Rainbow Dragon | Cyanis' Tower; the rainbow rose |
| III | White / Blue / Red / Yellow / Rainbow Rose | Lucencia | Alliria's tomb |
| III | Magic Triangle | Cyanis | Alliria's tomb crystal |
| III | Right Key / Left Key | Kinestia Barracks / Private Quarter | Workshop portal (18 and 15 turns) |
| III | Tar, Shadow Door, Shadow Lock | Tar Quarry, Dark Copse, Shadow Canyon | Sceadu's Demens |
| III | The relics (Bow, Arrows, Wand of Power, Sphere, Crown, Belt, Hammer, Ferofist's Helm, Helm of Justice, Cloak, Werra's Shield, Strifespear) | the dimensions | Freeing the statues in Malefia; also very strong gear |

---

## 8. Tips & strategy

**Party and combat**

- **Armour class wins the early game.** Spend your first gold on armour, helms, shields and gauntlets for slots 1–4. Stack AC-lowering songs and spells (Sanctuary Score, Minstrel Shield, SOSH, MYSH, YMCA) before big fights — the loading screens say it too: "the lower the better".
- **The first blow matters.** High-Dexterity characters act first. In even fights, the side that strikes first usually wins.
- **Kill casters and breathers first.** Monsters "usually attack your most vulnerable characters first". Enemy spellcasters and dragons do the most damage per round, so cast ANMA or PREC if you cannot kill the casters quickly.
- **Leave one weak enemy standing** in a front group if fresh, stronger groups are waiting behind it (game hint: "minimize damage by killing off all but one monster in either of the first two attacking groups").
- **Treat the undead with respect.** Level drain can only be cured at a temple.
- **Watch for the Doppelganger,** which joins your party looking like one of your members. The Sorcerstaff reveals it.
- **Hunters and hidden Rogues** become the best damage dealers in Volumes II and III, where monsters have hundreds of hit points: a critical hit kills regardless of HP. Raise a Hunter early.
- **Do not convert your Bard or Hunter to Geomancer** unless you have a replacement. They lose songs or critical hits for good.

**Magic and resources**

- **Leave a dungeon when your casters are down to about a quarter of their SP** (game hint). SP only regenerates in daylight in cities and the wilderness, at Roscoe's, or on regeneration squares.
- **Plan caster careers.** Reach spell level 3 (character level 5) before switching art, and remember that you can never go back. Sorcerer first ("very useful in dungeons"), then Wizard, then Archmage in Volume II. In Volume III, convert only **one** Archmage to Chronomancer, because the conversion wipes their spells.
- **TRZP every chest you care about** (100 % disarm), or let a high-level Rogue do it. A trapped chest can cost more in healing than it holds.
- **Light and position:** keep a light spell or song running in dungeons. Use Scry Site (SCSI) when teleporters or spinners scramble the map.

**Movement and time**

- **Nights are dangerous** and stop SP regeneration. A quick trip into the guild or camp turns night into day when you walk out.
- **Bards:** start a long exploration song just before stepping into a tavern for a drink. The song keeps running and the drink restores the voice ("like getting a free spell" — game hint).
- **Clear your inventory before a dungeon.** Chests drop nothing if the inventory is full.

**Volume II specifics**

- **Buy the Master Key early** (50,000 gold, The Tombs 2). It opens four strongholds and stops spinners.
- **Save before every Death Snare.** Read every wall message on the way in. Do anything that does not need the timer *before* you step on the trigger square.
- **Collect the Dreamspell words as you go** (section 7.6). ZZGO is the best spell in the volume and makes the Lagoth fight much easier.
- **Enter Oscon's Fortress with no more than four characters** (snare 5 needs three free slots).

**Volume III specifics**

- **Buy a few wineskins.** You fill them with the Water of Life, dragon blood and tar.
- **Learn GILL from the Arboria fisherman** (500+ gold). You need it in the Underwater Palace and on the Viscous Plane.
- **Put relics in the stables or the bank.** You need every relic again in Malefia.
- **Hawkslayer** joins in Arboria (or after the ICEBERG riddle in Kinestia). He is strong — and carries quest items, so take them back before you dismiss him.

---

## 9. Cheats & exploits (no trainer needed)

Tags: **[Verified]** = confirmed by the game's own data in the installed build (scripts, manual text, spell table or program metadata), or by two independent sources. **[Reported]** = one source only. All entries are for the **2018 remaster**, not the 1980s originals.

### 9.1 Built-in cheat codes, debug modes and launch switches

- **No player-usable cheat codes, console or command-line switches are known for this remaster.** Neither the store page nor the in-game manual mentions any. No working code turned up in community threads, and one Steam thread asking for cheats ended with "the answer is no".
- **The "Shift + arrow keys" codes on cheat sites do not belong to this game.** Codes such as *hold Shift, then ←→←→↑↓↑↓* for invulnerability, or ↑↓↑↓←→←→ for "damage ×100", are cheats for inXile's 2004 action game *The Bard's Tale*. Cheat sites list them under that game; TCRF documents that game's own debug menus. A player tried them on the Trilogy (8/13/2018 release, build 4.34) with Caps Lock on and off, in town and in combat, and only managed to spin the party round **[Reported]** (Steam discussion, April 2023).
- **A developer cheat menu exists in the program but is not reachable in normal play** **[Verified — program metadata]**. The game's IL2CPP metadata names a `PlayerState_Cheats` screen with these options:
  - God Mode, Extra Damage, No Random Encounters, No Anti-Magic, Visible Scripts, Auto Torch, Show Status Effects;
  - Shop Sells Everything, Infinite XP, Infinite Gold, Infinite Spellpoints, Unlock All Spells, Spells Always Hit, Fill Automaps, Apport Anywhere;
  - give gold, give a condition, set level and class, create items and monsters, load any map, set time of day, change language, and toggle legacy settings.

  The same metadata also contains `DevTestMode` and `isDebugBuild` flags. No key, menu or launch option that opens this screen in the retail build is documented, and none was found for this guide. Treat it as a curiosity, not a feature.
- **Built-in "passwords" that skip ahead** **[Verified — game scripts]**:
  - **Volume III:** the priest at the Temple of the Mad God accepts **CHAOS**, **SHADOW** or **SWORD** as well as TARJAN. Each sends you straight to UnterBrae level 1, 2 or 3, skipping the Catacombs and the earlier riddles (section 5.4).
  - **Volume III, Tarmitia:** you arrive in Berlin, so answering **TYR** then **WERRA** at Berlin's death's-head (7E 4N) takes you straight into Tarmitia proper, skipping the other seven cities.
- **Easter-egg words** **[Verified — game scripts]**:
  - **Volume I:** say **BURGER** to the priest at the Temple of the Mad God and he declares it "the most unspeakable word". You are thrown into a fight against **four groups of 99** (Ancient Enemies, Jabberwocks, Maze Masters, Gimps) that you cannot run from ("Cowards! You must fight to the death!!"), then a second one (Demon Lords, Soul Suckers, Liches, Balrogs, 99 each). It is suicide for any normal party — save first if you are curious. Saying **JENNELL** there gets a *Princess Bride* joke instead.
  - **Volume III:** the priest still knows BURGER, but only pretends to attack ("Ha ha, fooled you!").
- **Difficulty is set with the Legacy options** (section 4.12) **[Verified — manual]**. To make the game easier, play with all legacy options off: the default rules have lower XP requirements (*Full XP Requirements* raises them up to twofold), an automap, saving anywhere, merged items and level-scaled songs.

### 9.2 Gameplay exploits and bugs

- **The game's own "exploit switch": *Full XP Requirements*** **[Verified — the option's own description]**. This legacy option doubles XP requirements, but also deliberately turns back on "some exploits that helped with levelling":
  - **All events and battles become repeatable.** Fixed fights can be farmed.
  - **Shops buy and sell charged items.** Sell a half-used horn, wand or figurine to Garth and buy it back fully charged.
  - **Party attack is allowed anywhere.**
- **Recharging does *not* work in the default rules** **[Verified — game text]**. Garth warns that an item "is missing N charge(s). Garth will not keep it once you leave the shop". A player asking how to recharge Fire Horns, Dayblades and Lightwands got no other answer **[Reported]** (GOG, 2022).
- **No XP cap per battle, so big fights pay hugely** **[Reported]**. The remaster removed the original's per-battle XP limit, which is most noticeable when farming with *Full XP Requirements* on (GOG forum, 2025). The two famous farms are in the scripts **[Verified]**:
  - **66 Skeletons** on Catacombs level 1 (3E 12N, Volume I);
  - **four groups of 99 Berserkers** on Harkyn's Castle level 3 (12E 5N, Volume I).

  One player reports beating all 396 Berserkers with BT2/BT3 songs on a BT1 Bard, which required editing the save (GOG, 2019).
- **Fast early levelling with a small party plus summons** **[Reported]** (GOG, January 2020; settings: *Full XP Requirements* on, *Misc Game Differences* off). The manual confirms XP goes to "characters only" and depends on how many survive **[Verified]**. Summoned monsters take no share, so one real character plus summons earns as much as a solo player. The recipe is:
  1. Use the Fire Horn on the 66-Skeleton fight (TRZP the trap first).
  2. Leave and re-enter to repeat the fight, levelling a caster to 5.
  3. Switch to the other starting art and level to 5 again.
  4. Switch to Wizard and use Summon Elemental and breath-weapon summons on the 9-Wight fight.

  The poster had **Prime Summoning** within an hour.
- **The Brilhasti boost can be inflated** **[Reported]** (GOG, April 2019, game version 3.28). Killing Brilhasti in Volume III levels your characters up (the game's message says warriors to level 35 and mages to "a 5th level Archmage" **[Verified]**). The remaster *simulates* the levels: a caster gets 13 levels in each art where level-7 spells were never learned, then 5 Archmage levels, **including stat gains each time**. So:
  1. Take a high-stat caster through Conjurer, Magician and Sorcerer to character level 13 in each, **without** buying the level-7 spells.
  2. Switch to Wizard.
  3. Only then kill Brilhasti.

  The poster ended with a level-5 Archmage with 30 in every attribute. The poster suggested a fix; whether a later patch applied it is unknown.
- **Stacking songs for enormous melee damage** **[Reported]** (GOG, March 2019; the manual confirms that "some Bard songs can be played multiple times in combat — stacking the effect" **[Verified]**). Play **Rhyme of Duotime** (extra attacks) and then **Falkentyne's Fury** two or three times. A high-level Monk then hits for thousands of damage. One poster saw 1,300–1,700 per hit in Volume I.
- **Roscoe will sometimes identify an item you cannot afford** **[Reported]** (GOG, March 2019, still present in 3.24 according to the poster). Unconfirmed in current builds.
- **Fixed: events reset by a failed APAR.** Before patch 3.28 a failed Apport Arcane reset the events on the current level (which could re-arm one-time events). GOG's 3.28 release notes list it as fixed, so it does not work in 4.34 **[Reported — release notes]**.
- **Original-only: the Arboria XP repeat.** The Bard's Tale Compendium describes an Apple IIe trick in which, after Arboria, the old man's 600,000-XP award at the Review Board could be collected again by leaving, summoning a creature into slot 1 and coming back. That is a report about the 1988 original; whether the remaster's old man repeats the award was not checked **[Reported — original Apple IIe only]**.
- **The Target Dummy (TADU) soaks up enemy attacks** — monsters prefer it to your party **[Reported]** (GOG, 2022).
- **Zero-charge items never run out** **[Verified]**. Items whose description shows no charge number never deplete. The game's code returns before deducting a charge when the count is zero (this repo's reverse-engineering notes), matching a Steam community guide's advice. (In Volume I with *Misc Game Differences* on, items instead have a small chance to vanish on each use.)
- **Escape hatches** **[Verified — spell and item text]**:
  - **ZZGO** used outside combat "can be used to escape the current dungeon";
  - the **Ring of Return** casts Safety Spell, which takes you to the guild but costs all your gold;
  - **APAR** teleports anywhere on a level except anti-teleport squares.
- **Night-skipping** **[Verified — manual]**. Walking out of an Adventurer's Guild or the Refugee Camp always turns night into day. That ends the dangerous night encounters and restarts SP regeneration.
- **Double-dipping songs** **[Verified — loading hint]**. Start a long song, then go into a tavern for the drink that restores the Bard's voice. The song keeps playing.

### 9.3 Save and file tricks

- **Save often; quicksave before risks.** You can save anywhere in the default rules, except inside a timed trap. Save before every Death Snare, every Review Board class change, the Chronomancer conversion, Geomancer conversion and volume transfers **[Verified — manual]**. With *Save at Guild Only*, autosave happens only when entering a guild.
- **Back up your saves.** On Steam they are in `<Steam folder>\userdata\<your Steam ID>\843260\remote\saves\` (for example `Autosave.dat`). Steam Cloud syncs this folder, so copy it somewhere else to keep a safe snapshot **[Reported]** (Steam discussion, 2018; the same path is recorded in this repo's notes). The **GOG** version keeps them in `C:\Users\<your user name>\AppData\LocalLow\InXile Entertainment\The Bard's Tale Trilogy\saves` **[Verified]** (two GOG forum threads, August and October 2018: one gives the full path, the other the same `LocalLow\InXile Entertainment` parent folder). On macOS a 2023 post gives `/Users/<you>/Application Support/com.krome.BTTrilogy` **[Reported]**.
- **Re-roll freely at creation** **[Verified — manual]**. Attributes can be re-rolled as many times as you like before you accept a character, up to 18 in each.
- **Choose your carry-over carefully** **[Verified — manual]**. A *Full Power Transfer* keeps everything when you start the next volume. *Moderate* levels the party down to suit the content. *Full Reset* starts from level 1 with empty packs. Characters parked in the guild roster come along too. Players report that **banked gold does not carry into Volume III**, so withdraw it first **[Reported]** (Steam, 2021).
- **Park spare gear.** Bank safe-deposit boxes (10 for 10,000 gold, 10 more for 50,000) and, in Volume III, the old stables in Skara Brae hold items you are not carrying **[Verified — manual and game text]**.
- **Legacy options are fixed per save.** Start a separate save to try *Full XP Requirements* (for its repeatable fights and recharging) without committing your main game **[Verified — manual: options are chosen for a game, and saves using them are marked]**.
- **Not covered here:** players do edit saves with a hex editor — gold and item charges, unique-item duplication, songs from other volumes, illegal classes — and report that a bad edit gives a white screen or a hang that F10 can escape. That is save editing, not play, and it is out of scope for this guide.

For direct memory/save editing, see the [Bard's Tale Trilogy trainer](../BardsTaleTrilogyTrainer/README.md).

---

## 10. Sources

**Confidence legend.** **[Verified]** — read from the installed game's own data (map scripts, the in-game manual and localisation text, the spell table, program metadata), or confirmed by two independent sources. **[Reported]** — a single community source; version caveats noted where known. Untagged walkthrough facts (coordinates, answers, item locations, timers) were all read from the game's scripts.

**From the installed game** (Steam, `The Bard's Tale Trilogy`, Unity 2018.4; read-only extraction for this guide):

- The 121 map scripts in `TheBardsTaleTrilogy_Data/resources.assets`: every coordinate, riddle answer (`MatchWord`), item award, snare timer, encounter and password in sections 5 and 7.
- The localisation table in `sharedassets0.assets`: the full in-game manual (F1), the Legacy-option hints, spell, song and item descriptions, tavern tips, loading hints, the Sage's answers and the old man's dialogue.
- The spell table in `level1`: codes, schools, levels and SP costs (section 7.3).
- `il2cpp_data/Metadata/global-metadata.dat`: the developer cheat-menu names (section 9.1).
- Second pass: the Volume II level scripts `map_bt2_dung21_greycrypt` and `map_bt2_dung24_destinystone` (the Grey and Blue Mages' door switches and room counter for snare 6; the seven `SetMazeLayer` door layouts, start, exit and return teleports for snare 7, against which each published route was replayed square by square); a search of all 121 scripts for `TeachSpell` (only GILL and ZZGO are taught by scripts); the Volume III town maps with a `WizardsGuild` building (Ciera Brannia, Celaria Bree, Black Scar); and the localisation keys `RB_HALL_OF_WIZARDS` and `RB_LEARN_SPELL_FOR_X_GOLD`.

**This repository**

- `BardsTaleTrilogyTrainer/docs/ReverseEngineering.md` and `SpellSystem.md`: the spell-level formula, the zero-charge item rule, save locations, the map-file format and the dream-spell table.
- `BardsTale1Trainer` map data: the provenance of the Volume I maps in section 6.

**Web**

- Steam store page, *The Bard's Tale Trilogy*: https://store.steampowered.com/app/843260/
- Steam discussion, "Cheats Don't Work" (2023): https://steamcommunity.com/app/843260/discussions/0/3820784351286435958
- Steam discussion, trainer and cheat request (2019–2023): https://steamcommunity.com/app/843260/discussions/0/1769259642864405083
- Steam discussion, "Quick and easy cheat for all the gold you want" (save location; banked gold and Volume III, 2018–2023): https://steamcommunity.com/app/843260/discussions/0/1733213724902241745
- Steam discussion, Legacy Mode feedback with a reply from inXile (2019): https://steamcommunity.com/app/843260/discussions/0/1640915206490560120
- GOG forum, "[BT1 remaster] Fun with hacking" (2019–2022): https://www.gog.com/forum/the_bards_tale_series/bt1_remaster_fun_with_hacking
- GOG forum, "[BT1 Remaster] Less than an hour in, and I already have Prime Summoning" (2020): https://www.gog.com/forum/the_bards_tale_series/bt1_remaster_less_than_an_hour_in_and_i_already_have_prime_summoning
- GOG forum, "[BT1 remaster] 1000 damage in BT1" (2019): https://www.gog.com/forum/the_bards_tale_series/bt1_remaster_1000_damage_in_bt1
- GOG forum, "[BT3 remaster] Exploiting the Brilhasti Boost" (2019): https://www.gog.com/forum/the_bards_tale_series/bt3_remaster_exploiting_the_brilhasti_boost
- GOG forum, "Bard's Tale Trilogy too easy?" (2025): https://www.gog.com/forum/the_bards_tale_series/bards_tale_trilogy_too_easy
- Gamer Walkthroughs, *Bard's Tale 2: The Destiny Knight* (remaster-era walkthrough; used to cross-check the Volume II route, for the snare 6 route and for the seven snare 7 maze runs, all of which check out against the game scripts): https://gamerwalkthroughs.com/bards-tale-2-the-destiny-knight/
- The Bard's Tale Compendium (poverellomedia): *Thief of Fate* cheats and walkthrough notes (DIVA "at wizards guild" in Lucencia; the Apple IIe Arboria XP repeat) — https://bardstale.poverellomedia.com/thiefoffate-cheats.html ; spell list — https://bardstale.poverellomedia.com/thiefoffate-spells.html
- sorcerers.net, *Bard's Tale Trilogy Remastered* walkthrough, Volume III, Cyanis' Tower page (two characters paying 50,000 gold for Divine Intervention). The site refused automated access; the figure was taken from its search-result text: https://sorcerers.net/Games/Bards-Tale-Trilogy/Walkthrough3/lucencia/cyanis-tower.php
- Steam news for app 843260 (release and patch announcements 2018–2023), read through Steam's public news API: https://api.steampowered.com/ISteamNews/GetNewsForApp/v2/?appid=843260&count=60
- GOGDB, *The Bard's Tale Trilogy* release notes (GOG builds 1.07 to 4.34): https://www.gogdb.org/product/2147483059/releasenotes
- GOG forum, "save game files" (GOG save path, October 2018): https://www.gog.com/forum/the_bards_tale_series/save_game_files ; "the bards tale trilogy save" (August 2018 and macOS 2023): https://gog.com/forum/general/the_bards_tale_trilogy_save
- Web searches made for this pass: DIVA/NUKE locations (two searches) and the GOG save location. PCGamingWiki, TrueAchievements and sorcerers.net refused automated access.
- *The Electronic Gamer* walkthrough of the original *Bard's Tale III* (used only to cross-check the Volume III structure; its spell codes for returning from dimensions are wrong for the remaster): https://discmaster.textfiles.com/view/10989/FANCLUB1.ISO/losung/bardstl3.txt
- TCRF, *The Bard's Tale* (2004) — the different game the circulating Shift-code cheats come from: https://tcrf.net/The_Bard%27s_Tale_(PlayStation_2,_Xbox,_Windows)
- Wikipedia, *The Bard's Tale* series (Xbox One release reference): https://en.wikipedia.org/wiki/The_Bard%27s_Tale_Trilogy
