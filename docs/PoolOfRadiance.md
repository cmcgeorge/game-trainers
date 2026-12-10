# Pool of Radiance — Clue Book & Strategy Guide

*SSI Special Projects (scenario by TSR) / Strategic Simulations, Inc., 1988 · Covers: IBM PC DOS version 1.3 (the GOG release) under DOSBox*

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

Conventions used throughout:

- Coordinates are written **(x, y)**: x counts east, y counts south, and **(0, 0) is the north-west corner** of a 16 × 16 block. This is the game's own system (the official clue book says so, and the numbers match the status line the game prints under the party list).
- Wilderness coordinates are the **game's own overland numbers** (x 2–41), as printed on screen. The official clue book prints the central and eastern wilderness with section-local numbers instead; both are given where it matters.
- "Clue book" means SSI's official *Pool of Radiance Clue Book* (George MacDonald, 1988), which ships as `Cluebook.pdf` with the GOG release. "Lee" means Stephen S. Lee's *Exhaustive Game Information* FAQ (v1.50, 2021), written against version 1.3 and based on the game's own script data. Where they disagree, both readings are given.
- "Journal entry *n*" refers to the numbered entries in the *Adventurer's Journal* that came with the game (`Adventurers Journal.pdf` in the GOG folder). The game tells you which entry to read instead of printing the text, so this guide gives the number, not the text.

---

## 1. The game at a glance

**Premise.** Phlan, a city on the north shore of the Moonsea in the Forgotten Realms, was overrun by a monster army about fifty years ago. A small walled quarter, **New Phlan**, has been re-settled, and its City Council hires adventurers to win back the rest of the ruins one city block at a time. Something is organising the monsters: the Council calls it "the Boss". It is **Tyranthraxus the Flamed One**, a possessing spirit that has taken over an ancient bronze dragon and rules from **Valjevo Castle**, where the **Pool of Radiance** lies.

**How you win.** Kill Tyranthraxus in the inner tower of Valjevo Castle. No other mission is strictly required: the clue book says you need not clear every block or finish every commission, and Lee confirms nothing actually stops you walking to the final fight from the start. In practice you need the levels and magic items the commissions give you. After the final battle the game does not end. You are returned to New Phlan, the Council Clerk pays a large reward, and you can keep exploring.

**What kind of game it is.** The first of SSI's AD&D "Gold Box" role-playing games. You get:

- a party of up to six player characters plus two non-player slots;
- first-person movement through 16 × 16 city blocks and dungeons, and an overhead map for wilderness travel;
- turn-based tactical combat on an overhead battlefield;
- AD&D 1st Edition rules: Vancian spell memorisation, descending Armor Class, saving throws, level drain, racial level limits, and THAC0 borrowed from 2nd Edition.

The adventure is a series of **commissions** handed out by the Council Clerk in City Hall, plus a few you stumble on.

**Versions.**

| Version | Notes |
|---|---|
| 1.0 | The usual abandonware copy. It shows no version number on the credits screen (Lee). NPC mages are more likely to fireball your own party (Lee). The Mendor's Library commission may never resolve (Lee). |
| 1.1 / 1.2 | Floppy releases. Game scripts changed between 1.1 and 1.2 (Lee). Versions before 1.3 cannot be installed more than one directory below the DOS root (Lee). |
| **1.3** | **The GOG release.** The string `version 1.3` sits in this install's `GAME.OVR`, and the game shows it on the credits screen under "Game created by: SSI Special Projects". This guide is written for this version. |
| Commodore 64 1.0 | The password on Yarash's door is **NOTNOW** instead of NOKNOK (clue book). |
| NES | A heavily reworked cartridge port and noticeably easier (Lee). Nothing in this guide is checked against it. |

**Running it today (GOG).**

- GOG bundles DOSBox 0.74 and launches `START.EXE` from `dosbox_por_single.conf`. The `[autoexec]` section mounts the install as C: and lays a `cloud_saves` folder over it, so everything the game writes (saves, characters) actually lands in `cloud_saves\POOLRAD\`. Back that folder up.
- `POOL.CFG` holds five lines (quick reference card):

  | Line | Setting | Values |
  |---|---|---|
  | 1 | Graphics | `C` CGA, `E` EGA, `T` Tandy |
  | 2 | Sound | `P` PC speaker, `T` Tandy, `S` silent |
  | 3 | Game data path | e.g. `C:\POOLRAD\` |
  | 4 | Save path | e.g. `C:\POOLRAD\` |
  | 5 | Intro | `F` full, `N` none |

  The GOG copy ships with EGA and PC-speaker sound.
- **Turn the sound off.** Lee notes that sound noticeably slows movement, more than in any later Gold Box game. EGA is the best graphics mode; there is no AdLib or Sound Blaster support at all.
- If messages flash past too fast, slow the game down. Use **Alter → Speed** from the Encamp menu, or **Speed** from the combat Done menu (`F` faster, `S` slower). DOSBox's own Ctrl+F11 / Ctrl+F12 also work. Lee finds about 7,000 DOSBox cycles with a game delay of 1 comfortable; the GOG config uses `cycles=auto`.
- If you move the game to another folder, edit lines 3 and 4 of `POOL.CFG` by hand. Include the drive letter and a trailing backslash. Otherwise you get "Insert disk 3 in drive c:" and a crash (Lee).

**Copy protection.** At start-up the game shows two runic symbols and a path. Find the first symbol on the outside of the **translation wheel** and the second on the inner ring, line them up, and read the word under the path from inside to outside (quick reference card). GOG ships the wheel as a printable PDF (`!Downloads\pool_of_radiance_code_wheel_v2.zip`) and as a small program, `codewheel.exe`. The same wheel is used twice inside the game, to translate an Elvish scroll in Sokal Keep and a Dwarvish door sign in Yarash's pyramid; the answers are in the walkthrough.

---

## 2. Getting started

### 2.1 The Party Creation menu

You see this menu at start-up and again whenever you visit a Training Hall in New Phlan:

| Command | What it does |
|---|---|
| Create New Character | Pick race, gender, class, alignment and name. Abilities are rolled; you can re-roll as often as you like. Then choose a portrait and combat icon. |
| Drop Character | Deletes a character's file for good. |
| **Modify Character** | Lets you set ability scores and hit points by hand. The rule book allows it only while the character has 0 XP and only starting gear. The clue book says "not after he has gone up a level". Lee found it still works on a 1st-level character who has not earned any experience yet. |
| Train Character | Raises a level once the character has enough XP (Training Halls only, 1,000 gp). |
| View Character | Shows the character sheet. |
| Add Character To Party / Remove Character From Party | Moves characters between the party and the save directory. |
| Load Saved Game / Save Current Game | Saved games use slots A–J. |
| Begin Adventuring | Returns you to the game. |
| Exit to DOS | Quits. |

New characters start with **30–180 gold pieces** (rule book). The GOG save folder also holds a ready-made sample party you can load at once: Thrender Grone (dwarf fighter), Bakshi (half-elf cleric/fighter/magic-user), Rhiannon (elf fighter/magic-user), Brother Sean (human cleric), Darkstar (human magic-user) and Phineas (halfling thief).

> Only the **first eight letters** of a name identify a character on disk (quick reference card). Two characters whose names share their first eight letters overwrite each other: "Brother Sean" is saved as `BROTHERS`.

### 2.2 Races

Ability ranges and level limits come from Lee's FAQ. "STR" is for males; females have lower Strength caps.

| Race | Classes allowed | Max Strength (male / female) | Level limits in this game | Notes |
|---|---|---|---|---|
| **Human** | Cleric, fighter, magic-user, thief. Single class only. | 18/00 / 18/50 | None beyond the game caps (cleric 6, fighter 8, magic-user 6, thief 9) | The only race that reaches cleric 6, where turning undead gets much stronger. Dual-classing exists only in the sequels. |
| **Dwarf** | Fighter, thief, fighter/thief | 18/99 / 17 | Fighter 7 (STR ≤16), 8 (STR 17), 9 (STR 18) | +1 CON, −1 CHA on the roll. Saving-throw bonus against wands, spells and poison. +1 to hit orcs, goblins and hobgoblins. Harder to hit for ogres, trolls and giants. |
| **Elf** | Fighter, magic-user, thief, and any multi-class of the three | 18/75 / 16 | Fighter 5/6/7 by STR 16/17/18; magic-user 9/10/11 by INT 16/17/18 | +1 DEX, −1 CON on the roll. Can start with DEX 19. 90% resistance to Sleep and Charm. +1 to hit with short/long swords and bows. Can cast in armour when multi-classed. Spots secret doors. |
| **Gnome** | Fighter, thief, fighter/thief | 18/50 / 15 | Fighter 5 (STR ≤17), 6 (STR 18) | Saving-throw bonus. +1 to hit kobolds and goblins. Harder to hit for large creatures. |
| **Half-elf** | Cleric, fighter, magic-user, thief; C/F, C/M, F/M, F/T, M/T, C/F/M, F/M/T | 18/90 / 17 | Cleric 5; fighter 6/7/8 by STR; magic-user 6/7/8 by INT | 30% resistance to Sleep and Charm. The only non-human cleric, which makes it the classic cleric/fighter/magic-user. |
| **Halfling** | Fighter, thief, fighter/thief | 17 / 14 | Fighter 4 (STR ≤16), 5 (STR 17) | −1 STR, +1 DEX on the roll. Saving-throw bonus. Weakest fighter. |

Thieves have no racial level limit. Half-orcs exist in the game's data but cannot be created (Lee).

### 2.3 Classes

| Class | Hit die | Prime | Level cap here | XP bonus | Weapons / armour | Key powers |
|---|---|---|---|---|---|---|
| **Cleric** | d8 | Wisdom | 6 | +10% if single-classed with WIS ≥16 | Club, flail, hammer, mace, staff; any armour and shield | Knows every cleric spell of each level it reaches. Turns undead. Cure Light Wounds is the game's only castable heal. |
| **Fighter** | d10 | Strength | 8 | +10% if single-classed with STR ≥16 | Anything | Exceptional Strength (18/xx). Two attacks every other round from level 7. Can "sweep" several 0-HD foes in one round from level 2. |
| **Magic-user** | d4 | Intelligence | 6 | +10% if single-classed with INT ≥16 | Dagger, darts, staff; no armour unless multi-classed | Starts knowing Detect Magic, Read Magic, Shield and **Sleep**. Learns one new spell per level plus any copied from scrolls. Fireball at level 5. |
| **Thief** | d6 | Dexterity | 9 | +10% if single-classed with DEX ≥16 | Club, dagger, dart, short bow, sling, short/broad/long sword; leather armour only | Lock-picking, traps, climbing walls, backstab (×2 at levels 1–4, ×3 at 5–8, ×4 at 9). |

Multi-class characters split every experience award evenly between their classes, rounding down, even after one class has hit its cap (Lee). They advance more slowly but have more hit points and options early on.

### 2.4 Building a party

The clue book's rule of thumb is that a balanced party needs:

- at least four characters who can fight;
- two who can cast cleric spells;
- two who can cast magic-user spells;
- two with bows;
- one thief.

That is more than six roles, so overlap them with multi-classing.

Two well-tested six-character parties from Lee's FAQ:

| For this game only | If you plan to carry the party into the sequels |
|---|---|
| 4 half-elf cleric/fighter/magic-users | 3 elf fighter/magic-users |
| 1 human cleric | 1 half-elf cleric/fighter/magic-user |
| 1 elf fighter/magic-user/thief | 1 human cleric (female, because one *Curse of the Azure Bonds* quest needs a woman) |
| | 1 elf fighter/magic-user/thief |

Make all fighters male; female Strength caps are much lower. Alignment barely matters. It limits classes (thieves cannot be lawful good or chaotic good) and decides who can wield one lawful-good-only Long Sword +2 in the graveyard. Nothing you do changes it (Lee).

**Ability priorities.**

| Ability | Why it matters |
|---|---|
| Dexterity | The most valuable score for everyone. It gives initiative, Armor Class (−1 to −4 at DEX 15–18) and missile to-hit. |
| Constitution | 16+ gives +2 HP per level. Only fighters benefit above 16 (+3 at 17, +4 at 18). |
| Prime requisite | 16 or more gives single-classed characters +10% XP. |
| Wisdom (clerics) | 17 gives a bonus 3rd-level spell. |
| Charisma (spokesperson) | Improves parley results. With 16 or more, any parley avoids a fight with Podol Plaza's patrols when you are not on the auction mission (Lee). |

Raise scores with **Modify** before the character earns any experience. Lee recommends maxing them if you intend to carry the party into the sequels, which assume very high statistics.

### 2.5 The first hour

1. **Equip.** After creation you are greeted at the docks at (15, 1) and given a short guided tour that ends by the Slums gate at (0, 4). Go to the arms and armour shop (one is at (8, 11)).
   - At a shop, **Pool** everyone's money, buy gear, then **Share** it back out.
   - Fighters and clerics: banded mail and a shield. Lee finds banded mail better value than plate.
   - Pure clerics: a flail. Pure magic-users: a quarterstaff. Everyone else: a long sword.
   - Anyone with a thief class: leather armour, because heavier armour spoils backstabbing.
   - Bows turn up quickly; buy arrows once you have them.
2. **Rest.** Keep at least 1 platinum piece and go to an inn (one is at (4, 12)). The fee covers the whole party for as long as you stay. Rest to memorise spells.
3. **Get commissions.** City Hall's entrance is at (4, 3). The Council Clerk at (5, 5) lists the first commissions: clearing the Slums and Sokal Keep.
4. **Start with the Slums,** through the gate at (0, 4). Avoid the taverns for now: pickpockets and brawls are dangerous to a new party (Lee).

---

## 3. Controls

### 3.1 Movement

| Where | Keys | Effect |
|---|---|---|
| 3-D view (towns, dungeons) and the Area map | ↑ | Step forward (1 minute of game time; 10 minutes in Search mode) |
| | ← / → | Turn left / right (takes no time and never triggers an encounter) |
| | ↓ | Turn around |
| Wilderness map and combat | Numeric keypad 1–9 | Move in the direction the key lies from 5 (e.g. 9 = north-east). One wilderness square takes half a day. |
| Menus | Highlighted letter | Choose that command |
| Vertical menus | Home / End (or ↑ / ↓ in Modify) | Move the highlight; Enter selects |

### 3.2 Menus

| Menu | Commands |
|---|---|
| **Adventure** | **M**ove, **V**iew, **C**ast, **A**rea (overhead map; not available everywhere), **E**ncamp, **S**earch (toggle Search mode), **L**ook (search this square once) |
| **Encamp** | **S**ave, **V**iew, **M**agic, **R**est, **A**lter, Exit |
| Rest | Rest, Increase, Decrease, Exit |
| Alter | Order, Drop (character), Speed, Icon, Pics, Exit |
| **Magic** | Cast, Memorize, Scribe, Display, Rest, Exit |
| View | Items, Spells, Trade, Drop, Exit |
| Items | Ready, Use, Trade, Drop, **Halve** (split a stack), **Join** (merge stacks), Sell, ID, Exit |
| **Shop** | Buy, View, **Take** (pick up coins), **Pool** (gather everyone's money), **Share** (divide it evenly), **Appraise** (value gems and jewellery), Exit |
| **Encounter** | **C**ombat, **W**ait, **F**lee, **A**dvance, **P**arlay |
| Parley attitudes | **H**aughty, **S**ly, **N**ice, **M**eek, **A**busive |
| **Combat** | Move, View, Aim, Use, Cast, Turn (undead), Quick, Done |
| Aim | Next, Prev, Manual, Target, Exit |
| Done | **G**uard, **D**elay, **Q**uit (end this character's turn), **B**andage, Speed, Exit |

### 3.3 Combat hotkeys

| Key | Effect |
|---|---|
| **Alt+Q** | Put the whole party under computer control ("Quick" combat) |
| **Space** | Return everyone to manual control |
| **Alt+M** | Toggle spellcasting for computer-controlled characters |
| Ctrl+S | Sound on/off |
| Esc | Take back a combat move |
| Q (at a character's turn) | Put just that character on Quick. Don't confuse it with **Quit** in the Done menu. |

Under Quick combat, characters with readied bows stand and shoot until enemies close, and readied magic items are used. With magic on, the computer casts spells but tends to abort big area spells if an ally is in the way (clue book).

---

## 4. How the game works

### 4.1 Time, resting and healing

- Time passes as follows:

  | Action | Game time |
  |---|---|
  | One step in the 3-D view | 1 minute |
  | Searching (Look, or each step in Search mode) | 10 minutes |
  | One wilderness square | 12 hours |

  The sun rises at 00:00 and sets at 14:00. Shops and City Hall in New Phlan are open in daylight only (Lee).
- **Resting.** Every 24 uninterrupted hours of rest restores 1 HP to each wounded character (rule book). Memorising any spells takes at least 4 hours, and 6 hours if any are 3rd level. Each area has its own rules about where rest is safe; the walkthrough lists them.
- **There is no "Fix" command** in this game. The automatic heal-and-rest command arrived in later Gold Box games; the Gold Box Companion utility adds one. Heal with Cure Light Wounds after every fight, rest in inns, and use temples for the hard cases.
- **Unconscious, dying, dead.** At 0 HP a character is unconscious. From −1 to −9 HP the character loses 1 HP per round until someone **Bandages** them (any range), cures them, or you win the fight. At −10 the character is dead (Lee).
  - Characters left behind when the party flees a fight are lost for good.
  - **Poison** kills outright on a failed save. Slow Poison revives the victim temporarily; Neutralize Poison is available only at temples.
  - **Raise Dead** is temple-only, can fail (chance depends on Constitution) and permanently costs Constitution.
- **Level drain.** Wights, wraiths, spectres and vampires drain levels. Restoration exists only on scrolls; you find many of them, and the graveyard commission hands out more. Restoration gives the level back, but your XP is reset to the bare minimum for that level.

### 4.2 Experience and training

- **Sources of XP.**
  - **Defeating monsters.** Characters must be conscious at the end of the fight to share in the award.
  - **Treasure.** Money and items count when you take them. Values per piece (Lee):

    | Treasure | XP each |
    |---|---|
    | Copper | 0.005 |
    | Silver | 0.05 |
    | Electrum | 0.5 |
    | Gold | 1 |
    | Platinum | 5 |
    | Gem | 250 |
    | Jewellery | 2,200 |
    | Magic item with a plus | 400 per plus |

    The total is divided among the party.
  - **Commission rewards** from the Council Clerk.
  - **Duels** in New Phlan's Dueling & Hiring Hall, and **tavern brawls** (clue book).
- You get nothing for monsters that run away, or for an enemy that is charmed (blue name) when it dies. You do collect from monsters that **surrender** (Lee).
- **Training is not automatic.** Take the character to the right Training Hall in New Phlan and pay 1,000 gp (200 pp) per level.
- **One level per visit.** If you earn enough for two levels in one class, training drops your XP to 1 point short of the next level and the rest is lost. Train often. A tavern brawl is the traditional way to earn back that last point (Lee).
- **Game level caps:** cleric 6, fighter 8, magic-user 6, thief 9. Racial limits apply on top (§2.2).

XP needed for each level (Lee). Multi-class characters need the full amount in each class.

| Level | Cleric | Fighter | Magic-user | Thief |
|---|---|---|---|---|
| 2 | 1,501 | 2,001 | 2,501 | 1,251 |
| 3 | 3,001 | 4,001 | 5,001 | 2,501 |
| 4 | 6,001 | 8,001 | 10,001 | 5,001 |
| 5 | 13,001 | 18,001 | 22,501 | 10,001 |
| 6 | **27,501** (cap) | 35,001 | **40,001** (cap) | 20,001 |
| 7 | — | 70,001 | — | 42,501 |
| 8 | — | **125,001** (cap) | — | 70,001 |
| 9 | — | — | — | **110,001** (cap) |

### 4.3 Combat

- **To hit.** Each character has a THAC0 ("To Hit Armor Class 0"). You hit if a d20 roll is at least THAC0 minus the target's AC. Lower AC and lower THAC0 are better.
- **Initiative.** Each creature rolls 1d6, adjusted by Dexterity. Whoever acts may spend its whole move and all its attacks before anyone else goes. Haste and Slow do **not** change initiative here (Lee).
- **Leaving melee is costly.** Stepping away from an adjacent enemy gives it a free attack, often at +7 because you lose your Dexterity and shield bonuses and it gets the rear-attack bonus.
- **Guard** gives a free swing at the first enemy that steps next to you. **Delay** lets you act later in the round.
- **Helpless targets die.** Sleep, Hold Person and Stinking Cloud make enemies helpless, and any physical attack on a helpless enemy hits and drops it.
- **Spell interruption.** A caster who takes even 1 point of damage while casting loses the spell. This applies to enemy casters too, so a single arrow or Magic Missile stops them.
- **Missile weapons.** Bows fire two arrows a round. Early in the game that beats a single melee swing.
- **Backstab.** A thief in leather armour wielding a club, dagger or one-handed sword can backstab: +4 to hit and multiplied damage (Lee). It only works on a target that two allies have already attacked, with the thief striking from the side opposite one of them. The clue book's "stalking horse" method sets this up:
  1. A fighter Delays until the monster has moved.
  2. The fighter steps up and attacks, which turns the monster to face him.
  3. The thief attacks from directly behind the monster.
- **Morale.** Monsters check morale once they have lost the share of their strength set for that encounter. Unintelligent ones flee; smarter ones may surrender. Bless gives +5 morale, Curse −5.
- **Fleeing the battlefield.** You escape automatically if you are faster than every enemy that can see you, with a 50% chance if you are equally fast.
- **Party Strength.** Random encounters are scaled to it. It is the sum over the party of: 0.4 × cleric level, 0.8 × magic-user level, 0.5 per point of AC below 0, 0.5 per point of THAC0 below 21, and 0.1 × current HP. A fresh, equipped party scores about 15; a strong end-game party scores 120–140 (Lee).

### 4.4 Magic

- **Clerics** know every spell of each level they can cast and pray for them each day. **Magic-users** keep a spellbook. They begin with Detect Magic, Read Magic, Shield and Sleep, gain one new spell per level, and can **Scribe** more from scrolls; copying a spell uses up that line of the scroll. Read Magic is needed first to identify a magic-user scroll.
- Spells are memorised in camp (**Encamp → Magic → Memorize**, then **Rest**). A rest that is interrupted can leave spells unlearned.
- **Wisdom bonus spells** only appear once the cleric can cast that spell level.
- Spells cast from scrolls are cast at level 6 (Lee).
- **The spells that win the game:**

  | Spell | Why it matters |
  |---|---|
  | **Sleep** | No saving throw. Hits up to nine creatures in a 3 × 3 area. Does not affect anything of 6+ levels or hit dice (Lee). Aim it behind the enemy front line so it misses your own fighters. |
  | **Hold Person** | Cleric version holds up to 3 humanoids; magic-user version up to 4. |
  | **Stinking Cloud** | A 2 × 2 cloud. Monsters the AI considers vulnerable refuse to enter it, so it can block a doorway (Lee). |
  | **Fireball** | Clears hordes. Its radius is larger inside walls (clue book). |
  | **Haste** | Doubles moves and attacks. Ages the target one year. |
  | **Cure Light Wounds** | The only castable heal. |
  | **Protection from Evil** | Most monsters are evil. |
  | **Prayer** | A party-wide bonus that also penalises the enemy. |
  | **Enlarge** | Raises a target's Strength, up to 18/00 when cast by a 6th-level magic-user. |
  | **Knock** | Needed for several sealed doors. |

  The full spell list is in §7.4.

### 4.5 Money, encumbrance and shops

- **Coins.** 10 cp = 1 sp, 20 sp = 1 gp, 2 ep = 1 gp, 1 pp = 5 gp. Shops always accept platinum when gold is asked for.
- **Weight.** Every 10 coins, gems or pieces of jewellery weigh 1 lb. You carry up to your Strength allowance at full movement (12); over it your base move drops to 9, 6 and then 3 (Lee). Heavy armour also limits movement.
- **Convert coins.** Swap heavy coins for platinum, gems or jewellery. The jeweller sells pieces worth 75–50,000 gp. Buying something cheap with pooled money is a quick way to turn copper into gold (Lee).
- **Gems and jewellery** must be **Appraised** at a shop. Sell them at once for full value; if you keep them, they become ordinary items that later sell at half value (Lee).
- **Identify** costs 200 gp per item at a shop. **Detect Magic** at least tells you which items are magical.
- **Temples** (Tyr, Sune and Tempus in New Phlan, plus a hidden temple of Ilmater in Podol Plaza) all charge the same (Lee):

  | Service | Cost (gp) |
  |---|---|
  | Cure Light Wounds | 100 |
  | Cure Serious Wounds | 350 |
  | Cure Critical Wounds | 600 |
  | Cure Blindness | 1,000 |
  | Cure Disease | 1,000 |
  | Neutralize Poison | 1,000 |
  | Stone to Flesh | 2,000 |
  | Remove Curse | 3,500 |
  | Raise Dead | 5,500 |

  Restoration and Resurrection are **not** sold. Resting at an inn is far cheaper than buying cures (clue book).

### 4.6 Parleying and encounters

When you meet monsters you can fight, wait, flee, advance or parley. Parley results depend on the attitude you pick, a random roll and your spokesperson's Charisma. Attitude matters by area:

- **Most of the ruined city:** an **Abusive** attitude usually works best (Lee).
- **Wilderness:**

  | Area | Best attitude (Lee) |
  |---|---|
  | Western wilderness | Nice |
  | Central and eastern wilderness | Abusive |

  The clue book gives a related rule: Abusive for intelligent hostile creatures, Nice for neutral or friendly ones.
- **Waiting** often lets weaker monsters slip away, especially if you surprised them.
- Many areas are "cleared" only after a set number of random encounters has been beaten. You can provoke one deliberately by walking into a wall (§9.2).

### 4.7 NPCs

Up to two non-player characters can join. You cannot steer them in combat; they check morale and may run away; they take a share of the treasure and sometimes magic items; and some betray you near the end. They also raise Party Strength, which makes random encounters bigger (Lee).

Hire them at the Dueling & Hiring Hall at (8, 1). Zero to seven are on offer each visit (Lee):

| NPC | Class | Notable gear |
|---|---|---|
| Hero | Fighter 4 | Plate Mail +1 |
| Theurgist | Magic-user 4 | Ring of Protection +1, the only one in the game that also improves saving throws |
| Robber | Thief 4 | Leather Armor +1 |
| Curate | Cleric 4 | — |
| Swordsman, Warrior | Fighter 3 / Fighter 2 | — |
| Acolyte | Cleric 1 | — |
| Evoker | Magic-user 2 | — |

Plot NPCs who offer to join include:

| NPC | Where |
|---|---|
| Skullcrusher | Cadorna Textile House |
| Dirten, gnome cleric 6 | Bishop Braccio, New Phlan |
| Princess Fatima | Kobold Caves |
| Cadorna | Valjevo Castle |
| Genheeris | Inner tower |

---

## 5. Walkthrough

Coordinates are (x, y) within each 16 × 16 block, with (0, 0) at the north-west corner. Rewards and encounter details come from Lee's FAQ unless the clue book is named; experience figures assume a party of six.

### 5.0 Suggested order and what each commission pays

You do not have to follow the Council's order. Any commission completed before it is offered still pays, except where noted. A sensible route:

1. Slums.
2. Kuto's Well and its catacombs. This is optional, but a good place to level up if the Slums' troll fight or the Sokal Keep ambush is too hard.
3. Sokal Keep. Clearing it opens boat travel.
4. Mendor's Library.
5. Podol Plaza (the auction).
6. Cadorna Textile House.
7. Kovel Mansion.
8. Wealthy Area and Temple of Bane.
9. The wilderness missions: Nomad Camp, Kobold Caves, Yarash's Pyramid and then Lizard Man Keep, Buccaneer Base.
10. Zhentil Keep Outpost.
11. Valhingen Graveyard, as late as possible.
12. Stojanow Gate.
13. Valjevo Castle.

| # | Commission (from the Council Clerk) | Reward (per character) |
|---|---|---|
| 1 | Clear the Slums | 450 XP, 1 jewellery, 50 pp, 250 gp |
| 2 | Clear Sokal Keep | 1,308 XP, 3 jewellery, 250 pp |
| 3 | Recover books from Mendor's Library. Resolved when the basilisk and spectre are beaten. | 208 XP, 200 pp, 250 gp |
| 4 | Learn what is auctioned in Podol Plaza. Must be offered first; a mistake can make it permanently unwinnable. | 208 XP, 200 pp, 250 gp |
| 5 | See Junior Councilman Cadorna. Needs #2 done. | 833 XP, 20 gems |
| 6 | See Bishop Braccio (Temple of Bane) | Praise only; you keep what you find |
| 7 | Clear Kovel Mansion. Needs #2 done. | 191 XP, 3 gems, 80 pp |
| 8 | Keep the nomads from joining the Boss | 983 XP, 2 jewellery, 6 gems |
| 9 | Keep the kobolds from joining the Boss | 1,041 XP, 25 gems |
| 10 | End the Stojanow River pollution (Yarash) | 5,708 XP, 15 jewellery, 250 pp |
| 11 | Keep the lizard men from joining the Boss | 2,466 XP, 5 jewellery, 15 gems, 50 gp |
| 12 | Rescue the heir of the house of Bivant (Buccaneer Base) | 3,208 XP, 5 jewellery, 25 gems, Two-Handed Sword +1/+3 vs undead, Restoration scrolls |
| 13 | Diplomatic mission to the Zhentil Keep Outpost | 2,125 XP, 5 jewellery, 7 gems |
| 14 | Take Stojanow Gate | 3,666 XP, 10 jewellery |
| 15 | Lead the assault on Valjevo Castle and defeat Tyranthraxus | 45,000 XP, 100 jewellery, 200 gems |
| — | Defeat Norris the Gray (Kuto's Well) | 208 XP, 200 pp, 250 gp |
| — | Clear Podol Plaza / Cadorna Textile House / Wealthy Area | 208–249 XP plus coin each |
| — | Each of the five important Mendor's books | 66–100 XP plus 80–120 pp each |
| — | Clear Valhingen Graveyard | 9,791 XP, 25 jewellery, 15 gems, plus coin for each undead "kill score" point |

The graveyard commission is offered once Party Strength is at least 19 and at least four main quests are done. Accepting it formally, which needs Party Strength 37 or more, also gives a Two-Handed Sword +1/+3 vs undead and Restoration scrolls.

### 5.1 New Phlan (the civilized area)

The hub. There are no random encounters. Key places, numbered as in the clue book's key:

| Location | Square(s) | Use |
|---|---|---|
| Boat | (15, 1) | To Sokal Keep at first. Later also to the wilderness east (35, 29) or west (20, 29), or across the bay (26, 27). After Sokal Keep, fares are 1 pp. |
| Passenger dock | (11, 1) | Choose your destination |
| Training Halls | Cleric (5, 0), magic-user (7, 0), fighter (8, 0), thief (9, 0) | Train (1,000 gp); add, remove and create characters; load and save |
| Dueling & Hiring Hall | (8, 1) | Duel a copy of one of your own characters for XP; hire NPCs |
| Temples | Tyr (10, 4), Sune (1, 1), Tempus (1, 13) | Healing, Raise Dead, Remove Curse and so on (§4.5) |
| Bishop Braccio | (10, 5) | Introduces Dirten and the Temple of Bane mission once you are summoned |
| City Hall entrance | (4, 3) | Proclamations are posted here; they refer to Adventurer's Journal entries |
| Council Clerk | (5, 5) | Commissions and rewards |
| Junior / Senior / Head Councilman | (6, 5) / (5, 6) / south of these | Cadorna's missions, then Head Councilman Werner von Urslingen's Stojanow Gate mission |
| Council chambers | (6, 10) | The final commission |
| Inns | Several in the south-west, e.g. (4, 12) | 1 pp buys the whole party unlimited safe rest |
| Taverns | e.g. (8, 9) | Tavern tales, gambling, brawls, and pickpockets |
| Shops | Arms & armour (8, 11); general goods; silver shop (10, 13); jeweller (8, 10) | The general shop sells mirrors, oil, holy symbols and holy water. The silver shop has silver arms and the 25,000 gp **fine composite long bow**. |

Things to know:

- **Taverns.** Pickpockets can take 20% of your money and some light items. Gambling loses your stake 30% of the time and doubles it 20% of the time. Brawls are worth XP, but if you win one the city guard confronts you afterwards (Lee).
- **Useful tavern tales.** Of the Journal's 23 tales, Lee finds #1, #3, #8 and #23 worth reading. #23 is the one about the silver dragon.
- **Angering the guard.** You annoy the city guard by:
  - resting outside an inn;
  - forcing your way into a closed shop, City Hall or the Bishop's office;
  - brawling;
  - bringing the Mad Man from Mendor's Library into town.

  If you fight the guard, shops and temples refuse you until you next complete a commission. The temple of Tempus attacks you on every visit until then.
- **The general shop's wooden holy symbol of Tempus** is recommended by the clue book against vampires. Lee could not see it make a difference.

### 5.2 The Slums

**Commission #1.** Enter at (0, 4) from New Phlan; you arrive at (15, 4).

- **To clear the block:** defeat 15 random encounters, all nine set encounters, and deal with Ohlo, either by doing his errand or by killing him.
- **Resting:** safe in any room whose set encounter you have beaten, and anywhere once the block is clear. Do **not** kill the fortune-teller at (3, 5); it makes the Slums' random encounters bigger and more frequent.
- **Exits:** west to Kuto's Well. The stairs at (6, 10) lead into the old Rope Guild, where the Area map does not work and encounters are tougher.

| Square | Encounter | Loot |
|---|---|---|
| (13, 1) | Orcs arguing over papers | Clerical scroll (2 × Cure Light Wounds) |
| (10, 1) | Goblin armsmaster and pupils | Leather Armor +1 |
| (13, 10) | **Ohlo**, a magic-user. Parley Nice or Meek and accept his errand: fetch a potion from a booth in the Rope Guild, at (15, 12), by saying his name, **OHLO**. Haughty, Abusive or attacking starts a big fight. | 1 jewellery, 150 pp and one **random magic item** |
| Stable | Search | Short Bow +1, 20 Arrows +1, 2 gems, 100 gp |
| (7, 0) | Feeding kobolds | **Bracers AC 6** |
| (3, 3) | Orc leaders and 16 orcs | 3 Broad Swords +1, Chain Mail +1, Flail +1 |
| (0, 2) | Hobgoblins with gold; search after the fight | Ring of Protection +1, Short Bow +1, 500 gp |
| (0, 0) | Secret room behind an illusory wall, entered from the east; search | 2 jewellery, 4 gems, Short Bow +1, 20 Arrows +1, coin |
| (0, 7), (1, 5), (3, 11) | Guard posts and a gathering of monster leaders | — |
| Empty-looking room | Search for the goblins' hoard | Shield +1, magic-user scroll (Magic Missile) |
| **(0, 14)** | **4 trolls and 2 ogres** tossing a grain sack | 3 random magic items |

**The trolls and ogres** are the Slums' real test. The clue book calls it a coming-of-age fight. Lee's method:

1. Cast Bless, then put both ogres to sleep. Sleep works on ogres about half the time; trolls are immune.
2. The sleeping ogres block the corridor. Kill the front troll with focused fire, then **stand a character on its body** so it cannot regenerate and get up.
3. Shoot the trolls behind with bows, trying to bring them down at about the same time. A troll that falls early can stand up again.
4. Finish the ogres last.

If you are not ready, come back after a magic-user knows Stinking Cloud, or hire two NPCs with bows.

### 5.3 Sokal Keep

**Commission #2.** Take the boat from the docks; it is free until the Keep is cleared.

1. Just inside, **search the elf skeleton at (6, 13)**. It carries a scroll of three Elvish words. Translated with the wheel they read **LUX**, **SHESTNI** and **SAMOSUD**.
2. **Undead patrols** of 6 skeletons and 6 zombies roam the courtyard. Parley and say **SHESTNI** before you have dealt with Ferran, **SAMOSUD** afterwards, and they leave you alone. Beating four patrols in combat makes resting safe, but they return at full strength whenever you re-enter the Keep. Turning undead rarely works below cleric level 6.
3. In the old **barracks**, the wailing haunts of the original defenders answer only to **LUX**. They point you to a loose floorboard at (4, 4): search there for the defenders' diary (Journal entry 3) and 5 gems.
4. **Ferran Martinez**, a spectre, rises at the chapel altar. **Do not fight him.** He drains two levels per hit. Parley, say **LUX**, and **tell the truth**. He explains Phlan's fall, tells you about the armoury cache, gives you SAMOSUD for the way out, and passes on. That completes the commission. If you say the wrong word, leave the Keep and come back to reset him.
5. **The armoury.** Behind an illusory wall in the north-east is a sealed room; the treasure is in its corner at (12, 0): Long Sword +1, Chain Mail +1, Mace +2, Shield +1. The old smithy at (15, 6) holds a Hammer +1 (search).
6. **The orc and hobgoblin ambush.** The first time you step into the courtyard squares marked 9 on Lee's map, 4 orc leaders, 15 hobgoblins and 31 orcs attack. One of them carries Journal entry 57. To win:
   - enter from the **south-eastern** door;
   - fall back to the three-square choke point behind you;
   - cast Bless and form a line;
   - let them come, then use Sleep and Hold Person.

   Only the leaders have bows, and they run out of arrows after about four rounds. You can skip this fight until you are stronger.
7. Avoid or Sleep the **huge scorpions at (2, 11)** and the **poisonous frogs** in the old smithy. Their bites kill on a failed save, and only a temple can cure it.

Afterwards the dock offers boats into the wilderness.

### 5.4 Kuto's Well and the catacombs

No commission, but the Council pays for **Norris the Gray**. The well area is a monster "neutral zone".

- Avoid searching near the well buildings. Climbing down the **well at (7, 7)** sets off two waves of Norris's kobolds.
- **Clearing:** 10 random encounters. Resting is safe only after that. Lee notes this is so even after Norris is dead, which contradicts the clue book.
- **(7, 13):** a lizard man and giant lizards guard a door that has been nailed shut.
- **(7, 14):** behind it sits a **wide-eyed woman** on a rug. The clue book calls her a hag. She warns that "an evil spirit from an unholy pool" guides your enemies, then vanishes. **Search** the room: under the rug are Banded Mail +1, Quarter Staff +1 and **Bracers AC 4**.
- **Catacombs.** Kobold archers snipe at you until Norris falls. Norris, with 5 lizard men and 9 kobold leaders, meets you at the first of his ambush points you reach. Sleep does not work on Norris himself; Hold Person and Sleep handle his gang. He carries a Long Sword +1 and a note (Journal entry 50).
- **His hoard is at (13, 1)** of the catacombs: 20 gems, 2,300 silver and 92 gold. Lee warns it can vanish if you leave Kuto's Well without taking it. After Norris dies, the catacombs are a safe place to rest.

### 5.5 Mendor's Library

**Commission #3.** Reached from Kuto's Well.

The library is magically sealed. Bring **Knock**: bashing and lock-picking are unreliable even at 18/00 Strength. If no one knows Knock, a hired Theurgist can cast it, but don't dismiss him inside or you may be locked in (Lee). Equip **mirrors** before you go in, and if possible get everyone magic weapons. Resting is safe everywhere except the garden.

| Section | What's there |
|---|---|
| Philosophy | Search repeatedly for *Fyerdetha's Discourses on Power* (Journal 7) and *Urgund's Description of Darkness* (Journal 19) |
| History | Search repeatedly for *The History of the North* (Journal 8), *Lex Geographica* (Journal 37, which includes maps of the region) and *The Grand Historian's Records of the Arts of War* (Journal 21) |
| Mathematics | Nothing useful |
| Rhetoric | A **basilisk**. With mirrors equipped its gaze is reflected harmlessly. Loot: Potion of Giant Strength, Potion of Healing, **Cloak of Displacement**, clerical scroll (2 × Restoration) |
| Storeroom (12, 10) | Five frightened kobolds who surrender and draw you a map of part of the Cadorna Textile House (Journal 10) |
| (8, 11) | A jar under the floorboards: 3 Potions of Extra Healing |
| (11, 12) | The **Mad Man**. His ravings hint at the Boss: "wrapped in fire", "the castle of flowers", "not human". He will join, but causes trouble in town. |
| (13, 13) | Search: the **Manual of Bodily Health** (+1 Constitution, permanently) |
| Garden | Green slime. A nuisance, nothing more. |

The clue book suggests staying in Search mode, because a spot may need several searches. The first time you leave with any book, the **librarian's spectre** attacks. It drains levels and needs magic weapons; cast Protection from Evil first. The basilisk's Restoration scroll fixes a drain. Beating the basilisk and the spectre resolves the commission. The Council keeps asking for books afterwards, but only the five above pay.

### 5.6 Podol Plaza

**Commission #4**, the auction, and the way to Stojanow Gate. Reached from Kuto's Well, or from the wilderness square (24, 28) west of Phlan.

- **The auction.** Once you have the commission, choose **"Disguise party as monsters"** as you enter and go straight to the auction squares. If challenged, a **Sly** answer is safest. Meek or Nice gives you away.
  - When the bidding starts you can stand and listen, move closer, or listen to gossip.
  - The winning bidder is a magic-user, **Garwin**, with an ogre. He takes the "powerful" item, which turns out to be only a Wand of Fear, and vanishes in a cloud of darkness.
  - Simply seeing the auction start completes the mission; you cannot win the item.
  - Striding in boldly, or losing your disguise, makes this commission and clearing the plaza impossible for good.
- **Clearing the block:** 10 random encounters in the open plaza, fought while not on the auction mission.
- **The Pit (4, 8)**, a monster tavern. A drunk buccaneer challenges one of you: accept the duel. Sleep works on him. You keep his Long Sword +1 and Chain Mail +1. Attacking him outright brings the whole bar down on you.
- **Orc priest of Bane (14, 8).** Fight him, or play along and come back two hours later for a fight with his recruits. Either way you collect **6 leather holy symbols of Bane**, which open the Temple of Bane (§5.9).
- **Hidden temple of Ilmater (1, 15)**, behind wizard-locked doors; Knock works every time. It sells the usual temple services and is a safe place to rest.

### 5.7 Cadorna Textile House

**Commission #5**, Junior Councilman Porphyrys Cadorna's family treasure. Reached from Podol Plaza, Mendor's Library or the wilderness square (24, 28).

Fastest route, if you have a thief:

1. With the commission in hand, send the **thief alone down the dry well at (1, 3)** marked "Thieves only". It needs a Climb Walls roll. Anyone else falls for 15d6 damage, and the Ring of Feather Falling does not prevent it.
2. At the bottom, the guild master **Restal** offers to slip you into the textile house. Accept. This skips the drum-signal ambush in the courtyard.
3. **High priestess Grishnak's temple.** Fight Grishnak and her hobgoblins for two magic-user scrolls and the **brass key**.
4. **(2, 15):** free **Skullcrusher**, Cadorna's missing man, with the brass key. He joins and points to a **secret door** in the east wall by (11, 14).
5. **(12, 14):** the **ogre chieftain** with 22 hobgoblins guards the sealed **Cadorna family treasure**.
6. **Do not open the box.** Take it back down the thieves' well. Restal will open it, take half, and **forge a new seal**. Your share includes the **Gauntlets of Ogre Power** (Strength 18/00).
7. Hand the box to the Council. If the seal looks intact, the clerk pays you. If you broke it openly, Cadorna confronts you at City Hall and bears a grudge. Opening it yourself gives the full contents, including the Gauntlets.

Other notes:

- **Clearing the block:** beat the ogre and the 10 non-hobgoblin random encounters (poisonous frogs, scorpions, ghouls with a wight, skeletons and zombies with a wight). Then walk around once more so the game notices.
- Hobgoblin patrols in the south-central part never stop until the ogre dies.
- Skullcrusher leaves when you pass the City Hall entrance (Lee).

### 5.8 Kovel Mansion (the thieves' guild)

**Commission #7.** Reach it by boat across the bay and enter the city's north side, or from the wilderness squares (26, 26) and (26, 27).

- **Traps and ambushes.**
  - Move in **Search mode** and let a thief in leather deal with traps. Find Traps also works.
  - Lee notes the traps do little damage even when they go off.
  - Thieves ambush you in pairs until about 21 have been killed. You cannot rest until the guild is cleared.
- **Quick clear (Lee):**
  1. Spring the trap on the **weapon pile at (3, 4)** on purpose, to draw out an ambush of 6th-level thieves. Its loot: 2 Daggers +1, Hammer +1, Morning Star +1, Scimitar +1, Short Sword +1, **Shield +2**, Chain Mail +1, and a cursed **Broad Sword −2**. Don't equip it unidentified.
  2. Two thieves flee from (6, 5). Follow the one going **south** into the main ambush of 18 thieves.
  3. Kill any one more thief.
- **Loot:**

  | Square | Contents |
  |---|---|
  | (10, 9) | Pile with **Leather Armor +4** and a Short Sword +2 |
  | (14, 10) | Three locked cabinets: papers (Journals 14 and 23), 1,500 silver, and 1,800 gold behind a needle trap |
  | (3, 13) | Trapped cabinet with **six scrolls**, including Fireball, Haste, Hold Person, Slow and Animate Dead |
  | (6, 7) | Four trapped caskets: 35 gems and 1 jewellery in all |

- **Clues:**
  - **(10, 12):** young thugs beating an old thief. Defeat them and he hands over papers (Journal 48).
  - **(8, 14):** the guild's files (Journals 38 and 51).
  - **(5, 14)** and **(4, 5):** maze maps labelled "NW Castle" and "NE Castle" (Journals 41 and 29). Keep them for Valjevo Castle.

### 5.9 Wealthy Area and Temple of Bane

**Commission #6** (Bishop Braccio). Take the boat across the bay and enter the south side, or use the wilderness square (26, 27). Bishop Braccio lends you **Dirten**, a 6th-level gnome cleric.

- **Wealthy Area.**
  - The block is cleared by fighting the orcs in any of the mansions.
  - Searching inside the mansions finds two lots of 3 jewellery, and under a trap door a Potion of Extra Healing, a **Ring of Feather Falling** and a cleric scroll.
  - At (6, 8), six orcs and an ogre carry Journal 53. At (14, 8), cowering goblin slaves tell you, if you let them go, that you need a holy symbol of Bane to enter the temple.
  - Four-orc patrols with a black-hand shield device roam the streets. **Parley with them** rather than fight; any attitude sends them on their way. The temple then lets you in without question.
- **Temple of Bane.**
  - A blind orc at the door checks for a leather holy symbol. Carry one from Podol Plaza or from the orc patrols, or have met a patrol peacefully. Otherwise fight the 8 door guards.
  - Inside, Mace, the half-orc high priest, lets you search because he wants you to find Ilmater's lost treasures for him. **Go into Search mode** and find the three hidden caches under trap doors. Lee's map puts them at about (5, 5), (9, 12) and (12, 9); see §6.9.

    | Cache | Contents |
    |---|---|
    | 1 | Scrolls: Animate Dead, Prayer, Fireball, Stinking Cloud and others |
    | 2 | Potion of Giant Strength, Potion of Speed, Wand of Magic Missiles (20 charges), and the **Dust of Disappearance**. **Save the Dust for the final battle.** |
    | 3 | Eight +1 weapons |

  - As soon as you find the third cache, **Mace** attacks with 55 orcs, some of them archers. Fireball works well; a choke point works too.
  - Defiling the altar makes him attack at once. Mace carries a Mace +1 and Journal 25.
  - Dirten stays behind at the temple after the battle. Leave him out of the party at that moment if you want to keep him (Lee).
- **Resting** is unsafe anywhere in either block until both are cleared.

### 5.10 The wilderness

Clearing Sokal Keep opens boat trips. There are also city-edge squares next to Phlan:

| Square | Leads to |
|---|---|
| (25, 27) | Phlan itself |
| (26, 27) | North (Kovel Mansion), South (Wealthy Area) or Boat (New Phlan) |
| (25, 26), (26, 26) | City Gates (Kovel Mansion) or Graveyard (Valhingen) |
| (24, 28) | North (Podol Plaza) or South (Cadorna Textile House) |
| (20, 29) and (35, 29) | Boat landings back to New Phlan |

The danger depends only on your **x coordinate**. Each step has a 5% chance of an encounter; 1 in 21 of those is a monster lair instead.

| Region | x range | Landmarks | Most dangerous random monsters |
|---|---|---|---|
| Western | 2–15 | Silver dragon's den (10, 9); Buccaneer Base (12, 31), which appears only once you have the Bivant commission; Zhentil Keep Outpost (3, 32), which you can enter only with the diplomatic pouch; ankhegs at (8, 24), which attack the first time you step there | Thri-kreen (clue book); giant snakes, whose bite is deadly poison (Lee) |
| Central | 16–28 | Nomad Camp (25, 11); rowboat (19, 14) to Sorcerer's Isle and Yarash's Pyramid (19, 16); Phlan (25, 27) | Driders, which cast Fireball |
| Eastern | 29–41 | Kobold Caves (32, 15); Lizard Man Keep (37, 8) | Wyverns and phase spiders (deadly poison) |

The clue book prints the central and eastern maps with their own local numbers. Subtract 13 from central x and 26 from eastern x to match its labels; the clue book gives the Nomad Camp as 12, 11, for example.

- Outdoor fights are large and have no choke points. Avoid them unless you want the experience.
- Parley **Nice** in the west and **Abusive** in the centre and east to avoid most intelligent groups (Lee).
- Resting outdoors is interrupted 10% of the time per 8 hours.
- The Stojanow River below Lake Kuto is impassable until Yarash is dead.

**The silver dragon's den (10, 9).** Tavern tale #23 tells of it. State your name and intent, then ask for advice or offer service. The dragon, named Diogenes in the game's text, asks you to fetch a bottle from the kobold caves. Never attack him. Journal entry 4 is a map to his cave, but the game never refers to it.

### 5.11 Nomad Camp (commission #8)

The camp at (25, 11) is always visible.

1. Cross the tripwire ring and let the nomads approach. **Parley**, accept the feast, and listen to chief Hassad (Journal 55).
2. Agree to stay. Rest in your hut **inside the tripwire** until the kobolds come.
3. Two waves of kobolds attack, with 2–14 nomads fighting beside you. **Never hit a nomad**, or both sides turn on you.
4. At the third wave, accept the chief's offer to "finish this together". Beat 53 kobolds with Hassad's help.

Reward: **5,000 gp, a Two-Handed Sword +2 and a Wand of Magic Missiles** (35 charges). Refusing the last wave earns only 500 gp. Attacking the nomads also completes the mission and their leaders carry good gear, but the reward is worse overall (Lee).

### 5.12 Kobold Caves (commission #9)

The caves are at (32, 15); kobold patrols attack as you approach. Use the **large cave** entrance. It avoids the water trap at (6, 13), which costs 20% of money and light items, and you can rest there before the wyvern.

- **Fighting conditions.**
  - Low ceilings: in fights against only kobolds you suffer −2 to hit and damage, humans and elves lose movement, and the kobolds gain +2 to hit.
  - Traps: move in Search mode and disarm with a thief. Being led by a kobold bypasses them.
- **The wyvern** in the big cavern carries a deadly poison sting. Prepare Stinking Cloud or Mirror Image. Its nest at (14, 6) holds 2 random magic items, 2 jewellery, 2 gems and coins.
- **A drunken kobold at (12, 9)**, if you came in through the large cave, takes you to the king as "guests". The kobold who offers a truce at (8, 12) does the same; refuse him and a deadfall trap drops on you.
- **Other finds.**

  | Square | What's there |
  |---|---|
  | (15, 3) | Search for a crippled kobold; give him water for his story (Journal 20) |
  | (6, 11) | Mine tailings hide a map (Journal 42) |
  | (1, 3) | **Princess Fatima** fights fanatically and joins until you leave the caves (Journal 16) |

- **The throne room.** Three waves with no rest in between:
  1. 4 trolls and 46 kobolds.
  2. 5 wild boars and 53 kobolds.
  3. 2 envoys, 2 trolls, 2 boars and 8 kobolds. The envoys each carry a **Two-Handed Sword +2**.

  Ballistas fire on you between waves. Bring at least two Fireballs, one each for the first two waves, and Stinking Cloud for the third. When the game asks whether to end combat, choose **Continue Combat** for a round or two to cure and buff. The clue book and Lee both recommend it.
- **(10, 1): the king's fate.** He fell into his own spiked pit. Seeing this completes the commission.
- **(12, 0): the brass bottle.** Search for it. When the efreet Samir asks if you are vampires, answer **No**. He returns to the bottle, which you keep (666 XP), and he fights for you against the vampire in Valhingen Graveyard. The clue book's advice is the same: "tell the truth".
- **(13, 1): the kobold treasure trove.** Two useful magic-user scrolls and a mountain of copper.

### 5.13 Sorcerer's Isle: Yarash's Pyramid (commission #10)

Take the rowboat at (19, 14) to the island at (19, 16). The mad wizard **Yarash** is poisoning the Stojanow River while he breeds mutant lizard men.

**Level 1 is a maze you never need to enter.** Each half has six one-off encounters, including driders, minotaurs, 7th-level fighters and thieves. Use **teleporter set A** instead. Next to each set-A teleporter is a pile of stones. Throwing a stone into a teleporter flips the direction of the whole set: each set-A teleporter has two destinations depending on that setting, and every use flips it again. The clue book's route:

1. From the entrance corridor, walk to the first alcove, turn right, step forward and teleport.
2. Walk down the hall, turn right at the junction and go to the end. Throw a stone, then teleport.
3. Follow the corridor to its end. Throw a stone, then teleport.
4. Walk down the hall. Throw a stone, then teleport.

You arrive on level 3. Set-B teleporters only drop intruders into the maze.

**Levels 2 and 3** have no random encounters and are safe to rest on.

- **Level 1 extras.** A crazed priest in the far south of level 1 can, if parleyed Nice or Meek repeatedly, show you a tunnel he has dug: a permanent exit to the outside. A dead man's journal lies on level 1 (Journal 26).
- **The password door.** Over the door is a sign, "Don't forget the password", followed by six Dwarvish runes. Translated with the wheel they spell **NOKNOK** (NOTNOW in the C64 1.0 release). Say it. Any other answer brings a mutant lizard man who hits every character for 201 damage.
- **The pump machinery.** Break it, then leave the room promptly. If it does not all break at once it explodes for 3d10 damage on everyone.
- **The pumping room: three chained lizard-man slaves.** Parley **Nice** or Meek and free them. They explain Yarash's plan and give you their tribe's friend-word **SAVIOR** (Journal 35). Any other approach gets barrels of mutagen thrown at you for 201 damage each.
  - The clue book's Lizard Man Keep page says these slaves are "on the second level". Its own pyramid page and Lee both place them on level 3, next to Yarash's office.
- **Yarash's office.** Yarash and 6 mutant lizard men attack on sight. Yarash uses a **Wand of Paralyzation**, so disable him first; you get the wand (23 charges), Bracers AC 4, potions and a Potion of Speed. Search his desk for five letters (Journals 27, 33, 40, 49 and 56).
- **The colour dial** beside the office (teleporter set C):

  | Setting | Destination |
  |---|---|
  | Copper, Silver, Gold | One of three **treasure rooms**, each holding coins and 3 **random magic items** |
  | Blue | One-way exit from the pyramid |

  GameBanshee lists specific items for each room; Lee's reading of the game data says they are random.

Killing Yarash and wrecking the pumps ends the pollution. The river valley blooms again.

### 5.14 Lizard Man Keep (commission #11)

The keep is at (37, 8). An old wizard's field blocks **all** spellcasting, including from items, over the whole keep and its catacombs. Swamp and low tunnels give extra combat penalties.

1. **Do the pyramid first.** With the slaves freed, an old lizard man meets you at the first of the storeroom, servants' quarters or central keep that you enter. Parley and give the friend-word **SAVIOR** (Journal 31).
2. The usurper **Drythh** then challenges the old chief. Say **Yes** and pick a champion; your best fighter duels Drythh alone. Win, and the tribe stays out of the war: commission complete.
3. Without the friend-word you must kill at least 40 of the 50 lizard men. That includes an ambush of 20 lizard men and 4 giant lizards in the central keep, at −3 to hit and damage.
4. **Afterwards, loot the catacombs.** The first time you go down, every giant lizard left attacks. Each pool hides lizard men until they are all dead; then swim the pools for treasure. Pools **P4, P5 and P6** each hold a **Shield +2**, and the others hold 1,000 gp and 1,000 sp each. Before the duel, searching (3, 8) on the surface finds 1 jewellery, 1 gem and 1,000 gp.

### 5.15 Buccaneer Base (commission #12)

The base at (12, 31) appears only once you have the commission to rescue the heir of Bivant, and you cannot return once it is resolved. You arrive at the merchants' camp, where you can rest as long as you like.

- **Quiet route (Lee):**
  1. Buy a **pass** from the huckster at (2, 11). It costs 25% of the active character's money, so make someone poor the active character.
  2. Show it to the two guards at (7, 11) and meet the captain at (7, 12).
  3. Either buy the boy, for 75% of the party's money and 10% of its light items, or attack the captain and his 4 fighters. Killing him gives **Long Sword +4, Shield +2, Plate Mail +3** without alerting the base.
- **Rescue route (clue book):**
  1. Scout the slave pen (7, 6–8), the animal pen gate (11, 6) and the front gate.
  2. **Release the animals.** The stampede keeps the guards busy for an hour.
  3. Walk into the pen, take the boy (he has a heart-shaped birthmark on his left shoulder) and leave by the front gate at once. The longer you stay, the more buccaneer waves you meet.
- **Assault route:** fight wave after wave of buccaneers. It is easier than it looks (Lee) and captures the base.
- Don't run from a fight while you have the boy; you may leave him behind and fail.

### 5.16 Zhentil Keep Outpost (commission #13)

Councilman Cadorna, now Senior Councilman, sends you to the outpost at (3, 32) with a sealed diplomatic pouch. It secretly proposes an alliance and asks the Zhentarim to return you "with your heads on a pike".

1. The commandant gives you a tour and shows you to your quarters at (5, 0). Stay there.
2. **Dinner at 14:00.** Ask about **Magic**, then **Mention** the Pool (Journal 46), and ask about Old Phlan. He links "Tirantikus" with Tyranthraxus.
3. Back in your room, **set a watch**. Without one, a hidden assassin strikes first for 8d4+8 damage. Two waves of corporals and aides follow.
4. Leave the outpost by any means other than surrender and the mission counts as done. The Council then learns Cadorna is a traitor.

For loot, roam until the full garrison attacks:

| Who | Carries |
|---|---|
| Dwarven fighter (first wave) | **Gauntlets of Ogre Power**, Long Sword +1, Chain Mail +1 |
| The commandant | Plate Mail +2, Shield +1, Ring of Fire Resistance, 3 Potions of Extra Healing, Long Sword +1, and a **Javelin of Lightning** he will throw if he gets the chance |
| His mage, Al-Hyam Dazid | Bracers AC 3, Ring of Fire Resistance, Wand of Lightning (20 charges) |

Kill the commandant and the rest surrender.

### 5.17 Valhingen Graveyard

**Do this late.** The graveyard is reached from the wilderness squares north of Phlan, (25, 26) and (26, 26), by choosing Graveyard. Undead numbers scale with your Party Strength, but you are still far better off strong.

**Preparation:**

- Fireball for as many characters as possible, or 6th-level clerics.
- Magic weapons for everyone. Lee prefers shields to the Council's two-handed sword.
- Every Restoration scroll you own.
- Protection from Evil, Prayer, Enlarge and Mirror Image before each set fight.

Resting is never safe until the graveyard is cleared; ghouls interrupt. Short trips with rests outside work well.

**Order of play (Lee):**

1. **Skeleton zone** (the west).
   - Claws at (6, 4) drag at you.
   - 15 skeletons guard the mausoleum at (5, 6). A giant skeleton at (7, 6) guards a chest with 12 jewellery, 10 gems and 4 Restoration scrolls.
   - 30 skeletons guard the tower at (1, 12).
   - Poison gas at (1, 13).
   - The skeleton-raising spectre is at (0, 15).
2. **Zombie zone** (the south).
   - 15 zombies guard the tower at (5, 9); the zombie-raising spectre is at (4, 10).
   - 25 zombies guard a mausoleum at (10, 15). The ju-ju zombie at (9, 15) carries a Wand of Lightning Bolt and Restoration scrolls.
3. **Wight zone** (the east and centre).
   - A wight army at the tower (9, 5). Fireball, with Ring of Fire Resistance or Resist Fire on anyone caught in the blast, is the tool.
   - The wight-raising spectre is at (9, 7).
   - A wraith at (15, 8) guards a paladin's crypt: Hammer +3, Sling of Seeking +2 and scrolls.
   - The mummies at (9, 11) guard nothing and are best skipped. Their fear aura paralyses.
4. **Vampire's lair** (the north).
   - Defeat the 2 spectres at (9, 1). Searching the knight's tomb at (8, 2) then gives Plate Mail +2, a Long Sword +2 (lawful good only), Ring of Fire Resistance, Shield +1 and 4 Restoration scrolls.
   - Visit the **coffin at (12, 4)**, read the scroll (Journal 43) and **sanctify** it.
5. An evil magic-user at (8, 9) offers help. **Don't let him join**: he betrays you to the vampire. Send him away and fight him for a Ring of Protection +2.
6. Pass through the wall at (15, 1) and fight the **vampire** and his wolves at (14, 0).
   - Counter his charm gaze with good saving throws and Dispel Magic or Charm Person.
   - The **efreet** from the Kobold Caves bottle appears to help.
   - He flees as mist. His lair holds 12 gems, 9,000 gp, a Wand of Magic Missiles (33 charges) and 5 Restoration scrolls.
7. **Return to the coffin and kill him a second time**, this time with only a third of his hit points. If you left the graveyard without sanctifying the coffin, he comes back at full strength with 15 wolves. The second death clears the graveyard.

### 5.18 Stojanow Gate (commission #14)

Head Councilman Werner von Urslingen asks you to take the gate. It is reached from Podol Plaza. You can rest south of the gate as long as you stay out of the bugbears' area and away from the wall.

1. In daylight, a merchant drives a wagon past. **Buy the wagon for 250 gp.**
2. Approach the gate with it. The 15 bugbears usually take you for a supply run: **pay their 15 gp toll** and you are let through to the north side.
   - Don't linger by the wall. The tower guards shout warnings and the bugbears grow suspicious.
   - Refusing the toll makes them hostile.
3. Assault the **west tower** (4, 7) and **east tower** (11, 7) separately, with surprise. Each holds a magic-user, an aide and 3 ettins; the east tower's level-6 mage has a Ring of Protection +2.
4. Return south and defeat the bugbears. **Do not choose Flee** against them coming from the north: Lee reports it crashes the game.

Without the wagon, open the barred gates with **Knock**, or by sheer Strength, under a hail of rocks, then fight everything together. Once both towers and the bugbears are beaten, Phlan's guards take the gate. Collect your reward and rest before the castle.

### 5.19 Valjevo Castle

The castle grounds are four quadrant maps around a poisonous **hedge maze**, with the **inner tower** in the middle. You enter in the south-west from Stojanow Gate.

**Passwords:**

| Who asks | Answer |
|---|---|
| Patrols and guard posts, with a **Meek** parley | **HARASH** |
| Patrols and guard posts, with a **Haughty** or **Abusive** parley | "My authority is **TYRANTHRAXUS**" |
| Hedge-maze gate | **RHODIA** |

The gate password is written in Dwarvish runes, and the list of both in Elvish and Dwarvish, so the wheel translates them.

**The alarm** goes off if you are caught doing something suspicious. It lasts 1–2 hours, and patrols of hill giants with a 6th-level fighter roam meanwhile. Wait it out in a safe room:

| Quadrant | Safe rooms |
|---|---|
| South-west | Smokehouse, coal store |
| North-west | Officers' quarters, once the giants are dealt with |
| North-east | Armoury |
| South-east | Old building |

| Quadrant | Location | What to do |
|---|---|---|
| South-west | **Laundry (12, 13)** | Parley Nice and the washerwomen disguise you. Then tie them up or leave politely. A disguise lets you pass patrols that ask for the password. |
| South-west | Smithy | At night you can take any common weapon or armour. By day a smith and 3 fire giants work here. |
| South-west | **Chapel of Bane (1, 2)** | A priest demands you accept Bane's blessing, which harms non-evil characters. Lee advises attacking outright: the level-5 cleric carries **Mace +3, Plate Mail +1 and a Necklace of Missiles**. |
| South-west | **Altar of Bane (1, 0)** | **Take nothing.** The coins and the two lawful-evil Long Swords +3 brand you a blasphemer: guards attack on sight and the disguise stops working. |
| North-west | Barracks; officers' quarters (1, 3) | Fire giants and hill giants. Parley bluffs them. Search (0, 2) for 200 gp and a Potion of Speed. |
| North-east | **Fire giant barracks (9, 1)** | A Haughty or Sly parley makes them show you the **password list** (also at (8, 0)). |
| North-east | Kitchen | Kill the gnoll overseer and a freed slave hands you the gate password, RHODIA. |
| North-east | Records office; scribes' office | Records reveal the Red Wizards of Thay's alliance and Tyranthraxus's aims. In the scribes' office, beating the two envoys (each with a Two-Handed Sword +2) uncovers proof of **Cadorna's treachery** and a note: "you shall know me by my flaming aura". |
| South-east | **Cell (14, 10)** | **Cadorna**, captured. Free him and he follows you and gives you RHODIA. Leave him and he raises the alarm. Killing him earns only a word of recognition from the Clerk (Lee). |
| South-east | **Well (15, 10)** | Dive in. A character with good Constitution (12 at least) finds a **Long Sword +2 "Flame Tongue"**. Lee notes the flame does nothing extra in this game. |
| South-east | Snake house (14, 3) | 5 giant snakes. Unavoidable if you enter. |

**The hedge maze.**

- **Getting in.** The maze gates are on the north-west and south-east sides. Give the guards **RHODIA**, or use Knock. Forcing a gate brings boulders and the alarm.
- **Hedges kill.** Each time you push through a hedge, a random character must save against poison or take 201 damage.
- **Teleporters.** Each sends you to one of the other three at random.
- **Patrols.** During an alarm, giant snakes roam the maze.
- **Shortcut.** Enter from the north-west and risk one hedge, cutting through the eastern wall at (10, 14) (Lee).
- **Directions.** Cadorna mutters "left right right" about the hedge. Journal entry 15 is an inexact map of the south-east part. Kovel Mansion's maps (Journals 29 and 41) cover the north-east and north-west.
- **Notable rooms:**

  | Who | Where | Notes |
  |---|---|---|
  | **Al-Hyam Dazid** | North-west of the maze | He studies the source of Tyranthraxus's power. Threaten him twice and he hands over his notes (Journal 30). Fight him for Bracers AC 3, a Ring of Fire Resistance and a Wand of Lightning. |
  | Fire giants arguing about frogs and toads | — | Answer "No" (toads are frogs) and they let you walk away. |
  | Hill giant tower guards | — | Leave you alone if Haughty and invoking TYRANTHRAXUS. |
  | 8 trolls | North-east tower | Skip unless you want the fight. |
  | **The false Tyranthraxus** | His throne room | An actor hired to impersonate the Boss. The clue book draws his room as part of the inner tower's lower level. Parley Meek or Nice and you are allowed to leave, though Lee says leaving sets off the alarm. Fight him and his two thieves for **Long Sword +5, Ring of Protection +3 and Gauntlets of Ogre Power**. An Abusive parley makes him confess, and lets you take his treasure, only if your party is *weak*; Lee reads this as reversed logic in the script. |

### 5.20 The inner tower and Tyranthraxus

Resting is safe anywhere in the inner tower until the final room.

- **Lower level.** The **medusa** (30 HP) is pointless to fight: little XP and no treasure. If you do fight, equip mirrors. On the upper level, a trap door drops into her room; glancing down it can petrify, and jumping costs 3d6 damage per character.
- **Waiting room.** A messenger serves Genheeris and Tyranthraxus. Parley Nice and he is sent in to Genheeris.
- **Genheeris**, Tyranthraxus's second in command, a 7th-level mage. If you frighten him, by killing the messenger or by a Haughty, Sly or Abusive parley, he offers to join if you promise to attack Tyranthraxus at once. He brings a **Wand of Lightning** (56 charges) but cannot re-memorise spells (Lee), and slips away before the end if you don't go straight in.
- **The audience hall.** The ceiling is open to the sky and a glowing pool lies in the centre. Prepare first:
  - Cast long-lasting buffs **before** you step in: **Dust of Disappearance**, Enlarge and Resist Fire.
  - **Fight 1:** twelve 8th-level fighters, each in Plate Mail +2 with a Two-Handed Sword +2 and Ring of Protection +3. Hold Person and Stinking Cloud do better than Fireball here (GameBanshee). Animate Dead on their corpses can add allies (Lee).
  - **Between fights:** when asked to end combat, keep fighting for a few rounds to cure and buff. Add Bless, Protection from Good, Mirror Image, Blink, Haste and Prayer.
  - **The offer:** the dragon offers each character command of his armies. Answer **attack** for every character. Anyone who agrees defects, and evil NPCs always do. If everyone accepts, the game ends.
  - **Fight 2: Tyranthraxus** in the bronze dragon's body. His stats (Lee):

    | Attribute | Value |
    |---|---|
    | Armor Class | −4 |
    | Hit points | 80 |
    | Magic resistance | 100%: offensive spells do not work on him |
    | Melee | 2d10 extra fire damage on every hit |
    | Defences | Displaced (your first melee attack always misses); fear aura |
    | Breath | Lightning bolt for up to 80 damage (save for half). Certain in round 1, 50% after that. |

    **Spread out** so the breath catches as few characters as possible. Use **Protection from Good** (the dragon body is lawful good) and Resist Fire against the fire aura. Win with magic weapons; Hasted fighters are best. Lee found the **Wand of Paralyzation** still works on him despite his magic resistance (he gets a save), and that under the Dust of Disappearance he cannot use his breath.
- **Victory.** The spirit leaves the dragon, tries to seize one of you, and is dragged into the Pool (Lee). You are returned to New Phlan. Visit City Hall for the Crown Jewels of Ancient Phlan and the final commission reward. You can then keep playing, or prepare the party for *Curse of the Azure Bonds* (§9.3).

---

## 6. Maps

**Where the maps come from.** The wall plans below are the game's own level geometry. The trainer project decoded them from the `GEO*.DAX` files in the game folder and matched each one against the printed maps in the official clue book; the match scores are in [`PoolOfRadianceTrainer/docs/reverse-engineering.md`](../PoolOfRadianceTrainer/docs/reverse-engineering.md) §7a. So the walls are what the game actually has. The gold squares were hand-placed from the clue book key and Lee's FAQ. A few of them sit a square away from where Lee puts the location; the walkthrough text gives Lee's coordinates.

**Key for the block maps:**

| On the map | Meaning |
|---|---|
| Dark slate square | Floor |
| Light grey bar | Wall. **Doors, archways and illusory walls are drawn exactly like walls.** Use the walkthrough and the in-game Area command to find the openings. |
| Mid-grey square | Solid: a square the party can never stand on |
| Blue square | Water (New Phlan harbour) |
| Gold square with a dot | A keyed location from the tables in §5 |

All block maps are 16 × 16 with (0, 0) at the top-left (north-west). New Phlan's map is 16 wide and 15 tall.

### 6.1 New Phlan

![New Phlan](maps/PoolOfRadiance/01-new-phlan-map.svg)

The gold squares follow the clue book's 24-point key: boat, dock, temples, training halls, City Hall rooms, inns, taverns and shops (§5.1). The blue squares east of the sea wall are the harbour.

### 6.2 The Slums

![Slums](maps/PoolOfRadiance/02-slums-map.svg)

The same block as text. This version shows doors (`+`) and the illusory wall (`~`) that hides the treasure room at (0, 0). It is after Lee's FAQ, as transcribed in the trainer's strategy guide; its walls agree square for square with the decoded game data.

```
     0  1  2  3  4  5  6  7  8  9 10 11 12 13 14 15      ECL Script 20
   #################################################
 0 #12~        #        + 6   #     #        #     #  0
   ####  #++#++#        #     #     #        #     #
 1 #     #  #11#        #     #    2#       1+     #  1
   #++####  ####  ################++##########     #
 2 #10#           + 5  5#     +     +        +     #  2
   #  #  #######++####++#     ####++#######  #     #
 3 #  #  #    9#  #     +     #           #  #     #  3
   ####  ####++#  #     #     #           #  #######
 4 +E2      #     +     #     #           #  #   E1+  4
   #######  #++#  ##########++#++##########++#++####
 5 #  +14#  # 8#           #  #     #        #     #  5
   #  ####  ####     #######  #     #        #     #
 6 #  #     +        #     #  #     #        #     #  6
   #  ####++##########     #  #     #        #     #
 7 #13#        #     +     +  #     #        +     #  7
   #++#        #     ####  ####++###################
 8 #  +    7   +        #  #  #                    #  8
   #  #        #######  ####  #     ##########     #
 9 #  #        #     #        #     #        #     #  9
   #  ####++####     #        #     #        #     #
10 #        #  + 16  #E3      #     #       3+     # 10
   #        #  #     #++############################
11 +E2      +15#     #     #           #           # 11
   ###################  #############  #++#++#++####
12 #     #              #        #  +  +  #  #  +19# 12
   ####  #  ##########  #     #++#  ####  #  #  ####
13 #  #  #  #        #  #     #  #  +  #  #  +     # 13
   #  #++#++#++#  #++#  ####++#++#  ####  #  #     #
14 #20#        #  #           #        #  +  #     # 14
   #++#  ####++#  ##########++#######++#  #  #######
15 #     #              #     #           #        # 15
   #################################################
```

Key, using Lee's in-game location numbers:

| # | Square | What's there |
|---|---|---|
| 1 | (13, 1) | Orcs with a scroll |
| 2 | (10, 1) | Goblin armsmaster (Leather Armor +1) |
| 3 | (13, 10) | Ohlo |
| 5 | (5, 2)–(6, 2) | The stable (search it) |
| 6 | (7, 0) | Kobolds (Bracers AC 6) |
| 7 | (2, 8) | Skulking monsters drop hints about other areas |
| 8 | (3, 5) | The fortune-teller (don't attack her) |
| 9 | (3, 3) | Orc leaders |
| 10 | (0, 2) | Hobgoblins' gold |
| 12 | (0, 0) | Treasure room behind the illusory wall |
| 13 | (0, 7) | Guards |
| 14 | (1, 5) | Monster leaders |
| 11 | (3, 1) | Storage room |
| 15 | (3, 11) | Goblin guards |
| 16 | (4, 10)–(5, 10) | The goblins' hidden hoard (search) |
| 19 | (15, 12) | Ohlo's potion |
| 20 | (0, 14) | Trolls and ogres |
| E1 | (15, 4) | To New Phlan |
| E2 | West edge | To Kuto's Well |
| E3 | (6, 10) | Rope Guild stairs |

### 6.3 Sokal Keep

![Sokal Keep](maps/PoolOfRadiance/03-sokal-keep-map.svg)

As text, with the same provenance as the Slums. `~` marks the illusory walls: the armoury cache sits behind the north-east one.

```
     0  1  2  3  4  5  6  7  8  9 10 11 12 13 14 15      ECL Script 21
   #################################################
 0 #####################################17 14   +  #  0
   #####################################        ####
 1 #####################################14       13#  1
   ##############################################~~#
 2 #           #        +     +        +10         #  2
   #           #        #     #        #           #
 3 #           #    7   #     #        #           #  3
   ####        #        #     #        #        #++#
 4 ####        #16      # 9  9#        #        #  #  4
   ####     #############     #############     ####
 5 #        ####        + 9  9+        ####   10   #  5
   ####++#######        #++#++#        #######++####
 6 #        #           #11 11#           #    6 15#  6
   #        #        ####     ####        #        #
 7 #        #        #  #     #  #        + 6      #  7
   ####  #######     #~~#     #~~#     #######  ####
 8 ####  + 5   #     #           #     #######  ####  8
   ####  #     #     #  #######  #     #############
 9 ####  #     #     #           #     #######  ####  9
   ####  #######     #~~#     #~~#     #######  ####
10 #        #        #  #12 12#  #        + 4      # 10
   #        #        #############        #        #
11 #       8#                             #        # 11
   #######++####  ####           ####  #############
12 ####        +  ####           ####  +        #### 12
   ####        ##########+++++##########        ####
13 #              #### 1  2  2   ####              # 13
   #              ####           ####              #
14 #                 #           #                 # 14
   ####  #######  ####           ####  #######  ####
15 ####  #######  ####   E1 E1   ####  #######  #### 15
   ######################+++++######################
```

Key:

| # | Where | What's there |
|---|---|---|
| 1 | (6, 13) | Dead elf with the three passwords |
| 4 | (13, 10) | Stable |
| 5 | (2, 8) | Fungus room |
| 6 | (14, 6), (13, 7) | Poisonous frogs in the old smithy, the same room as the hammer (15) |
| 7 | (5, 3) | Haunted barracks (say LUX) |
| 8 | (2, 11) | Huge scorpions |
| 9 | (7–8, 4–5) | Orc and hobgoblin ambush |
| 10 | (12, 2), (14, 5) | Armoury |
| 11, 12 | (7–8, 6), (7–8, 10) | Chapel and altar, where Ferran Martinez appears |
| 13 | (15, 1) | Illusory-wall passage |
| 14, 17 | (12, 0) | The hidden cache |
| 15 | (15, 6) | Hammer +1 |
| 16 | (4, 4) | The diary and 5 gems |
| E1 | South side | The boat |

### 6.4 Kuto's Well and the catacombs

![Kuto's Well](maps/PoolOfRadiance/04-kutos-well-map.svg)

The gold square is the well at (7, 7), which leads down to the catacombs.

![Kuto's Well catacombs](maps/PoolOfRadiance/05-kutos-well-catacombs-map.svg)

The catacombs are cut out of rock: the wide grey blocks are solid. Norris's hoard is at (13, 1).

### 6.5 Podol Plaza

![Podol Plaza](maps/PoolOfRadiance/06-podol-plaza-map.svg)

The gold squares mark the Pit at (4, 8), the orc priest at (14, 8) and the hidden temple of Ilmater at (1, 15).

### 6.6 Mendor's Library

![Mendor's Library](maps/PoolOfRadiance/07-mendors-library-map.svg)

Gold squares: the kobold storeroom at (12, 10), the potions at (8, 11), the Mad Man at (11, 12) and the Manual of Bodily Health at (13, 13).

The square marked at (12, 1) as "library door" is misplaced. The decoded walls put the library's sealed north door between (8, 1) and (8, 2), and its south door in column 9.

### 6.7 Cadorna Textile House

![Cadorna Textile House](maps/PoolOfRadiance/09-cadorna-textile-house-map.svg)

No keyed squares are drawn. Use the coordinates in §5.7:

| Square | What's there |
|---|---|
| (1, 3) | Thieves' well |
| (2, 15) | Skullcrusher |
| (11, 14) | Secret door |
| (12, 14) | The ogre and the treasure |

### 6.8 Kovel Mansion

![Kovel Mansion](maps/PoolOfRadiance/08-kovel-mansion-map.svg)

The walls match the clue book's map perfectly (score 1.00). Two gold markers disagree with Lee:

| Location | Marked at | Lee's square |
|---|---|---|
| Trapped weapon pile | (3, 11) | (3, 4) |
| Four caskets | (6, 8) | (6, 7) |

Trust the walkthrough's coordinates.

### 6.9 Wealthy Area and Temple of Bane

![Wealthy Area](maps/PoolOfRadiance/10-wealthy-district-map.svg)

![Temple of Bane](maps/PoolOfRadiance/11-temple-of-bane-map.svg)

The temple's three gold squares mark the entrance at (2, 7), the first cache at (5, 5) and the altar end of the nave at (15, 7). They were hand-placed.

Lee's text map of the block (his FAQ §6.12.2, drawn from the game's script data) puts the markers here, read off his plain-text grid:

| Location | Lee's square |
|---|---|
| Cache 1 (scrolls) | (5, 5) |
| Cache 2 (potions, wand, **Dust of Disappearance**) | (9, 12) |
| Cache 3 (eight +1 weapons) | (12, 9) |
| The altar | (14, 7) and (14, 8) |
| Entrance (E2) | (2, 7) and (2, 8) |

These positions could be a square out. Stay in Search mode and search the squares around each one. Cache 1 agrees with the map's gold square; the map's altar marker sits one square east of Lee's.

### 6.10 Valhingen Graveyard

![Valhingen Graveyard](maps/PoolOfRadiance/12-valhingen-graveyard-map.svg)

The clue book's map adds tombstone symbols that the game data does not contain, so only the walls are shown. The gold squares follow the clue book's numbering; a few are one square off from Lee's positions in §5.17.

### 6.11 Nomad Camp and Kobold Caves

![Nomad Camp](maps/PoolOfRadiance/13-nomad-camp-map.svg)

In the Nomad Camp, the tripwire ring encloses the huts and the stream runs along the east edge. Trees from the clue book are not drawn.

![Kobold Caves](maps/PoolOfRadiance/14-kobold-caves-map.svg)

The two cave mouths are on the south edge: the small cave at (6, 15) and the large cave at (10, 15).

### 6.12 Yarash's Pyramid

![Yarash's Pyramid, level 1](maps/PoolOfRadiance/15-yarashs-pyramid-level-1-west-map.svg)

**Level 1, the whole level.** The file name says "west half", but the block holds all of level 1:

- the entrance corridor runs the full height of the east edge;
- a wall splits the maze into a northern and a southern half.

These match Lee's level-1 map; the clue book draws the two halves side by side as "west" and "east".

![Yarash's Pyramid, levels 2 and 3](maps/PoolOfRadiance/17-yarashs-pyramid-level-2-map.svg)

**Levels 2 and 3.** In Lee's map of the game data, both levels share one block. Level 3 is the walled-off north-west corner: Yarash's office, the dial, the pump room and the password door. Level 2 is the rest. The clue book draws that corner as solid on its level-2 page for the same reason. Treasure rooms 19–21, reached through the dial teleporter, lie within this block too.

The map set also contains drawings labelled "level 1 east" and "level 3". They are not used here, because they do not match the pyramid as Lee's map of the game data describes it.

### 6.13 Lizard Man Keep and catacombs

![Lizard Man Keep](maps/PoolOfRadiance/19-lizard-man-keep-map.svg)

Rubble and swamp are drawn as plain floor. The gold squares mark the six holes down to the catacombs, the stairway, the ambush building and the giant lizards' building, following the clue book's key.

![Lizard Man catacombs](maps/PoolOfRadiance/20-lizard-man-catacombs-map.svg)

### 6.14 Buccaneer Base, Zhentil Keep Outpost, Stojanow Gate

![Buccaneer Base](maps/PoolOfRadiance/21-buccaneers-base-map.svg)

![Zhentil Keep Outpost](maps/PoolOfRadiance/22-outpost-of-zhentil-keep-map.svg)

![Stojanow Gate](maps/PoolOfRadiance/23-stojanow-gate-map.svg)

### 6.15 Valjevo Castle

The four quadrants match the clue book less closely (about 0.5), because most of each is hedge maze drawn in its own style. They are pinned down by their exits: the south-west quadrant leads east and north, the north-west east and south, the north-east west and south, and the south-east west and north.

![Valjevo Castle, south-west (entry)](maps/PoolOfRadiance/24-valjevo-castle-sw-entry-map.svg)

![Valjevo Castle, north-west](maps/PoolOfRadiance/25-valjevo-castle-nw-map.svg)

![Valjevo Castle, north-east](maps/PoolOfRadiance/26-valjevo-castle-ne-map.svg)

![Valjevo Castle, south-east](maps/PoolOfRadiance/27-valjevo-castle-se-map.svg)

The gold square in the south-east quadrant is the well at (15, 10) with the Flame Tongue sword.

![Valjevo Castle, inner tower](maps/PoolOfRadiance/29-valjevo-castle-inner-tower-upper-level-map.svg)

**Inner tower.** The tower's upper floor occupies columns 1–8, rows 4–11 of this block. That 8 × 8 area matches the clue book's upper-level plan at 0.88; the rest of the block has no walls.

Because the block's coordinates are offset from the clue book's, the gold markers here are approximate. They mark the stairs, the trap-door room, the waiting room, Genheeris's office and Tyranthraxus's hall.

A separate drawing labelled "inner tower, lower level" in the map set is not used, because its identification is not confirmed.

### 6.16 The Moonsea wilderness

![Wilderness around Phlan](maps/PoolOfRadiance/30-wilderness-moonsea-overland-map.svg)

**This map is a transcription, not game data.** The game keeps no overland terrain grid in memory, so the trainer project copied this map from a published map; its notes credit the clue book, and the layout matches the map in Lee's FAQ. Treat the terrain as a travel aid.

| Colour | Terrain |
|---|---|
| Light green | Plains |
| Olive | Swamp |
| Dark green | Forest |
| Brown | Hills and mountains |
| Steel blue | River |
| Dark blue | Lake Kuto and the Moonsea |

The gold squares are the landmarks below. The image has no coordinate labels. The numbers are the game's own on-screen coordinates, from Lee; the trainer's own landmark table gives every x two too low.

| Letter | Square | Landmark |
|---|---|---|
| a | (25, 27) | Phlan |
| b | (26, 27) | East of Phlan: Kovel Mansion, Wealthy Area, or the boat |
| c | (25, 26), (26, 26) | North of Phlan: city gates (Kovel) or the graveyard |
| d | (24, 28) | West of Phlan: Podol Plaza or the Cadorna Textile House |
| e | (20, 29), (35, 29) | Boat landings |
| f | (19, 14) | Rowboat to Sorcerer's Isle |
| g | (19, 16) | Yarash's Pyramid |
| h | (25, 11) | Nomad Camp |
| i | (3, 32) | Zhentil Keep Outpost |
| j | (8, 24) | Ankheg ambush |
| k | (10, 9) | Silver dragon's den |
| l | (32, 15) | Kobold Caves |
| m | (37, 8) | Lizard Man Keep |
| n | (12, 31) | Buccaneer Base |

---

## 7. Reference

### 7.1 Where the magic items are

A checklist of the notable magic items and where to find them (after Lee's FAQ, §9.5). "Random" means the game rolls a random magic item when you take the treasure.

| Area | Items |
|---|---|
| New Phlan | Silver shop: fine composite long bow (25,000 gp). City guards and Tempus's priests carry magic gear (see §9.2). |
| Slums | Leather Armor +1; Bracers AC 6; 3 Broad Swords +1, Chain Mail +1, Flail +1; Ring of Protection +1; three Short Bows +1 and Arrows +1; Shield +1; scrolls; Ohlo's reward (1 random); the trolls (3 random) |
| Sokal Keep | Hammer +1; Shield +1, Long Sword +1, Chain Mail +1, Mace +2 |
| Kuto's Well | Banded Mail +1, Quarter Staff +1, Bracers AC 4 (under the rug); Long Sword +1 (Norris) |
| Mendor's Library | Cloak of Displacement, Potion of Giant Strength, Restoration scroll (basilisk); 3 Potions of Extra Healing; Manual of Bodily Health |
| Podol Plaza | Long Sword +1, Chain Mail +1 (the duel in the Pit) |
| Cadorna Textile House | Two magic-user scrolls including Fireball (Grishnak); **Gauntlets of Ogre Power** (the family treasure) |
| Kovel Mansion | Leather Armor +4, Short Sword +2; Shield +2 and seven +1 weapons and armour, plus a cursed Broad Sword −2 in the same pile; six scrolls |
| Wealthy Area | Ring of Feather Falling, Potion of Extra Healing, cleric scroll |
| Temple of Bane | **Dust of Disappearance**, Wand of Magic Missiles (20), Potions of Giant Strength and Speed, eight +1 weapons, scrolls, Mace +1 (Mace) |
| Nomad Camp | Two-Handed Sword +2 and Wand of Magic Missiles (35) as the reward. If you attack the nomads: Long Sword +2, Scale Mail +2, Dagger +2, Bracers (labelled AC 2, really AC 4), Wand of Magic Missiles (50). |
| Kobold Caves | 2 Two-Handed Swords +2 (envoys); 2 random items (wyvern nest); two magic-user scrolls; the Efreeti Bottle |
| Yarash's Pyramid | Bracers AC 4, Wand of Paralyzation (23), Potion of Speed (Yarash); 3 random items in each of the three treasure rooms |
| Lizard Man catacombs | 3 Shields +2 (pools P4–P6) |
| Buccaneer Base | Long Sword +4, Shield +2, Plate Mail +3 (the captain) |
| Zhentil Keep Outpost | Gauntlets of Ogre Power; Plate Mail +2, Shield +1, Ring of Fire Resistance, Javelin of Lightning; Bracers AC 3, Wand of Lightning (20) |
| Valhingen Graveyard | Many Restoration scrolls; Wand of Lightning Bolt (3); Hammer +3, Sling of Seeking +2; Plate Mail +2, Long Sword +2 (lawful good only), Ring of Fire Resistance; Ring of Protection +2; Wand of Magic Missiles (33) |
| Stojanow Gate | Rings of Protection +2 from the level-6 tower mages: one normally, up to three through a script quirk (§9.2) |
| Valjevo Castle | Mace +3, Plate Mail +1, Necklace of Missiles (chapel of Bane); Long Sword +2 Flame Tongue (south-east well); two lawful-evil Long Swords +3 on the altar (**don't**) |
| Hedge maze | Long Sword +5, Ring of Protection +3, Gauntlets of Ogre Power (false Tyranthraxus); Bracers AC 3, Wand of Lightning (Al-Hyam Dazid) |
| Inner tower | Wand of Lightning (56) (Genheeris); 12 × Two-Handed Sword +2, Plate Mail +2, Ring of Protection +3 (the final guards) |

Wilderness monster lairs restock every visit. The thri-kreen lair in the west and the wyvern and giant lizard lairs in the east each hold one random magic item; they are the only repeatable source of random items (Lee).

### 7.2 How some items really behave

These notes are from Lee's FAQ, which is based on the game's own data.

| Item | In this game |
|---|---|
| Gauntlets of Ogre Power | Set Strength to 18/00 |
| Bracers of Defense (AC n) | Set base AC to n. They don't stack with armour. Best on thieves and magic-users, together with a Ring of Protection. |
| Ring of Protection | Adds its bonus to AC only if you wear no magic armour. Only the best ring counts. Almost none add to saving throws; the Theurgist NPC's ring is the exception. Two rings at most. |
| Cloak of Displacement | AC −2, and the first physical attack against you each combat always misses |
| **Dust of Disappearance** | The whole party becomes invisible for 20d10 minutes. Attacking and casting don't end it, and see-invisible does not reveal it. The strongest consumable in the game. |
| Long Sword +2 Flame Tongue | Its special powers don't work. It is simply a +2 sword. |
| Javelin of Lightning | A single shot: 20+1d6 electrical damage in a short 3-square bolt |
| Necklace of Missiles | 6d6 fireballs. Random-treasure necklaces can carry many charges. |
| Wand of Magic Missiles | 2 missiles per charge (2d4+2 damage) |
| Wand of Paralyzation | Holds one monster for 5d4 rounds (save vs paralysis). Ignores magic resistance, Tyranthraxus's included. |
| Manual of Bodily Health | +1 Constitution, permanently, after a month of study. You can use more than one. |
| Potion of Giant Strength | Strength 21 for 50–80 minutes (fighters) |
| Potion of Speed | Haste for 5d4 rounds. Ages the drinker 1 year. |
| Ring of Feather Falling | Doesn't actually stop falling damage |
| Bag of Holding | Up to 5,000 coins of extra capacity. It may take several tries to pick everything up. |
| Efreeti Bottle | The efreet fights for you in the vampire battle |
| Fine composite long bow | Adds your Strength damage bonus to every arrow. The computer does not treat it as a bow in Quick combat. |
| Magic bows | Add their plus to damage as well as to hit (a bug in your favour) |

### 7.3 Spells

**Spells per day by class level** (Wisdom adds extra cleric spells once you can cast that level). This agrees with Lee's tables and with real saved characters examined by the trainer project.

| Level | Cleric (1st/2nd/3rd) | Magic-user (1st/2nd/3rd) |
|---|---|---|
| 1 | 1 | 1 |
| 2 | 2 | 2 |
| 3 | 2/1 | 2/1 |
| 4 | 3/2 | 3/2 |
| 5 | 3/3/1 | 4/2/1 |
| 6 | 3/3/2 | 4/2/2 |

**Cleric spells.** In the "Where" column, C = usable in combat and E = usable in camp or while adventuring.

| Lvl | Spell | Where | Effect and notes |
|---|---|---|---|
| 1 | Bless | E, C | +1 to hit and +5 morale for allies in the area who are not yet in melee. Cast before contact. |
| 1 | Curse | C | −1 to hit and −5 morale for enemies |
| 1 | Cure Light Wounds | E, C | Heals 1d8. The only healing spell you can cast. |
| 1 | Cause Light Wounds | C | 1d8 damage by touch |
| 1 | Detect Magic | E, C | Highlights magic items, including on the treasure screen |
| 1 | Protection from Evil / from Good | E, C | +2 to AC and saves against evil (or good) creatures |
| 1 | Resist Cold | E, C | Half cold damage. Almost nothing here deals cold. |
| 2 | Find Traps | E | Detects traps ahead |
| 2 | Hold Person | C | Paralyses up to 3 humanoids, which can then be killed with one blow |
| 2 | Resist Fire | E, C | Half fire damage, +3 saves. Use it against Tyranthraxus's fire aura. |
| 2 | Silence 15′ Radius | C | Stops spellcasting in the area |
| 2 | Slow Poison | E, C | Temporarily revives a character killed by poison |
| 2 | Snake Charm | C | Charms snakes |
| 2 | Spiritual Hammer | C | A temporary magic hammer that strikes at range |
| 3 | Animate Dead | C | Raises corpses as your fighters, at full hit points and long range. Stronger than the rules intend (Lee). |
| 3 | Cure / Cause Blindness | E, C | |
| 3 | Cure / Cause Disease | E, C | Cures mummy rot |
| 3 | Dispel Magic | E, C | Ends charm, hold and wizard locks |
| 3 | Prayer | C | +1 to hit and saves for you, −1 for enemies, no save |
| 3 | Remove Curse / Bestow Curse | E, C | Remove Curse lets you take off cursed items |

**Magic-user spells.** New magic-users already know Detect Magic, Read Magic, Shield and Sleep.

| Lvl | Spell | Where | Effect and notes |
|---|---|---|---|
| 1 | Burning Hands | C | Fire damage equal to the caster's level, by touch |
| 1 | Charm Person | C | A humanoid fights for you this battle. You get no XP or treasure if it survives (Lee). |
| 1 | Detect Magic | E, C | As the cleric spell |
| 1 | Enlarge | E, C | Raises a character's Strength, up to 18/00 when the caster is level 6. Long-lasting, so cast it before the final fights. |
| 1 | Reduce | C | In this game it only cancels Enlarge (Lee) |
| 1 | Friends | C | +2d4 Charisma briefly |
| 1 | Magic Missile | C | 1d4+1 per missile, with one more missile every other level. Never misses, cannot be interrupted, and is ideal for breaking enemy casters' spells. |
| 1 | Protection from Evil / Good | E, C | As the cleric spells |
| 1 | Read Magic | E | Identifies magic-user scrolls so they can be cast or copied |
| 1 | Shield | E, C | +1 saves and better AC, especially against missiles |
| 1 | Shocking Grasp | C | 1d8 + caster level electrical damage, by touch |
| 1 | **Sleep** | C | No saving throw. Up to 9 enemies in a 3 × 3 area. Nothing of 6+ HD or levels. Short range. |
| 2 | Detect Invisibility | E, C | |
| 2 | Invisibility | E, C | Lasts until the target attacks. Only adjacent enemies can attack an invisible character. |
| 2 | Knock | E | Opens locked and wizard-locked doors and chests |
| 2 | Mirror Image | C | 1d4 decoys. Works less often than it should (Lee). |
| 2 | Ray of Enfeeblement | C | Cuts a foe's melee damage |
| 2 | **Stinking Cloud** | C | A 2 × 2 cloud that leaves victims helpless. Monsters avoid it, so it blocks chokepoints. |
| 2 | Strength | E | +1d4 to +1d8 Strength, depending on class |
| 3 | Blink | C | Hard to hit |
| 3 | Dispel Magic | E, C | As the cleric spell |
| 3 | **Fireball** | C | (caster level)d6, save for half. Bigger radius indoors. No damage cap. |
| 3 | Haste | C | Double movement and attacks. Ages the targets 1 year. |
| 3 | Hold Person | C | Up to 4 humanoids |
| 3 | Invisibility 10′ Radius | E, C | The whole party, until someone attacks. Use it to set up backstabs and opening volleys. |
| 3 | Lightning Bolt | C | (caster level)d6 in a line that rebounds off walls back towards the caster. It can hit the same foe twice, or your own party. |
| 3 | Protection from Evil / Good 10′ | E, C | The area versions |
| 3 | Protection from Normal Missiles | E, C | Immune to non-magical arrows and bolts |
| 3 | Slow | C | Halves enemy movement and attacks |

**Thief skills by level** (Lee's table, before race and Dexterity adjustments; the Dexterity bonus only starts at level 2):

| Lvl | Pick pockets | Open locks | Find/remove traps | Move silently | Hide | Hear | Climb |
|---|---|---|---|---|---|---|---|
| 1 | 30% | 25% | 20% | 15% | 10% | 10% | 85% |
| 3 | 40% | 33% | 30% | 27% | 20% | 15% | 87% |
| 5 | 50% | 42% | 40% | 40% | 31% | 20% | 90% |
| 7 | 60% | 52% | 50% | 55% | 43% | 25% | 94% |
| 9 | 70% | 62% | 60% | 70% | 56% | 30% | 98% |

### 7.4 Bestiary (selected)

From Lee's FAQ. HD = hit dice; HP = the game's set hit points for that monster type; XP = the award for one kill.

| Monster | HD | HP | AC | THAC0 | XP | Notes |
|---|---|---|---|---|---|---|
| Kobold / kobold leader | 0 | 3 / 4 | 7 / 6 | 21 / 19 | 8 / 16 | |
| Orc / orc leader | 1 | 5 / 8 | 6 / 5 | 19 / 16 | 16 / 54 | Leaders carry bows |
| Hobgoblin | 2 | 6 | 5 | 18 | 39 | |
| Gnoll | 2 | 10 | 5 | 16 | 62 | |
| Skeleton | 1 | 5 | 7 | 19 | 19 | Half damage from edged and piercing weapons. Use maces. |
| Zombie | 2 | 10 | 8 | 16 | 40 | |
| Ghoul | 2 | 10 | 6 | 16 | 85 | Paralysing touch; elves immune |
| Lizard man | 3 | 11 | 4 | 16 | 98 | |
| Giant lizard | 4 | 16 | 5 | 16 | 124 | |
| Bugbear | 4 | 16 | 5 | 16 | 200 | |
| Wild boar | 4 | 18 | 7 | 15 | 157 | Keeps fighting briefly below 0 HP |
| Ogre | 5 | 21 | 5 | 15 | 200 | Sleep works about half the time |
| Huge scorpion | 5 | 20 | 4 | 15 | 190 | Poison: save or die. Sleep works. |
| Giant snake | 5 | 25 | 5 | 15 | 260 | Poison: save or die |
| Wight | 5 | 23 | 5 | 15 | 655 | Drains 1 level; silver or magic weapons only |
| Wraith | 6 | 24 | 4 | 15 | 719 | Drains 1 level; magic weapons |
| Juju zombie | 4 | 24 | 6 | 13 | 206 | Magic weapons only; immune to electricity |
| Giant skeleton | 5 | 28 | 2 | 15 | 270 | |
| Troll | 7 | 36 | 4 | 13 | 813 | Regenerates 3 HP a round and rises again; fire does **not** stop it. Stand on the body. Sleep fails; Stinking Cloud may work. |
| Basilisk | 7 | 31 | 4 | 13 | 1,248 | Petrifying gaze; an equipped mirror reflects it |
| Medusa | 6 | 30 | 5 | 13 | 905 | Gaze (mirror) and poisonous bite |
| Mummy | 7 | 33 | 3 | 13 | 1,414 | Fear aura, disease. Magic weapons do half damage; fire does +50%. |
| Spectre | 8 | 38 | 2 | 12 | 2,030 | Drains **2 levels**; magic weapons only |
| Vampire | 9 | 43 | 1 | 14 | 4,316 | Charming gaze, drains levels, regenerates; magic weapons only |
| Drider | 7 | 36 | 2 | 13 | 1,948 | Casts spells, including Fireball. Spread out. |
| Phase spider | 6 | 35 | 7 | 13 | 910 | Deadly poison. Attack it by moving into it rather than with Aim. |
| Thri-kreen | 7 | 33 | 5 | 13 | 1,814 | Dodges 60% of missiles; paralysing bite |
| Wyvern | 9 | 42 | 3 | 12 | 1,345 | Poison sting: save or die |
| Ankheg | 8 | 40 | 2 | 12 | 430 | Acid squirt for 8d4 |
| Hill giant / fire giant | 9 / 12 | 41 / 59 | 4 / 3 | 12 / 9 | 1,892 / 3,644 | Fire giants are immune to fire but not to Stinking Cloud |
| Ettin | 10 | 50 | 3 | 10 | 2,650 | |
| Efreeti | 10 | 55 | 2 | 10 | 2,726 | |
| 8th-level fighter (final guards) | 8 | 87 | 1 | 12 | 1,395 | Two-Handed Sword +2 |
| **Tyranthraxus** (bronze dragon) | 10 | 80 | −4 | 5 | 3,670 | 100% magic resistance, fire aura, displacement, lightning breath for up to 80 |

### 7.5 Ability score effects

From Lee's tables.

| Score | Strength: to hit / damage / carry (coins) | Dexterity: AC / missile and initiative | Constitution: HP per level / raise-dead chance |
|---|---|---|---|
| 15 | 0 / 0 / 712 | −1 / 0 | +1 / 94% |
| 16 | 0 / +1 / 862 | −2 / +1 | +2 / 96% |
| 17 | +1 / +1 / 1,012 | −3 / +2 | +3 (fighters only; others +2) / 98% |
| 18 | +1 / +2 / 1,262 | −4 / +3 | +4 (fighters only; others +2) / 100% |
| 18/51–75 | +2 / +3 / 1,762 | | |
| 18/91–99 | +2 / +5 / 2,512 | | |
| 18/00 | +3 / +6 / 3,512 | | |

Charisma affects only parley reactions; nothing above 18 helps.

### 7.6 Adventurer's Journal entries the game sends you to

The game refers to these entries by number; some contain false information on purpose. This list is after Lee's FAQ.

| Entry | Where you're sent to it |
|---|---|
| 3 | Sokal Keep: the defenders' diary |
| 7, 19 | Mendor's Library, Philosophy section |
| 8, 21, 37 | Mendor's Library, History section |
| 10 | Mendor's Library: the kobolds' map |
| 11, 47 | Cadorna Textile House: diary page; the page by Skullcrusher |
| 14, 23 | Kovel Mansion: cabinet papers |
| 29, 41 | Kovel Mansion: maze maps of north-east and north-west Valjevo |
| 38, 51 | Kovel Mansion: the guild's files |
| 48 | Kovel Mansion: the old thief's papers |
| 16, 20, 28, 42 | Kobold Caves: Princess Fatima; the crippled kobold; the barracks map; the mine tailings |
| 25 | Temple of Bane: Mace's notice |
| 26 | Yarash's Pyramid, level 1: the dead man |
| 27, 33, 40, 49, 56 | Yarash's desk |
| 35 | Pyramid: the freed lizard-man slaves |
| 31 | Lizard Man Keep: the old chieftain |
| 30 | Hedge maze: Al-Hyam Dazid's notes |
| 43 | Valhingen Graveyard: the scroll at the coffin |
| 46 | Zhentil Keep Outpost: dinner talk about the Pool |
| 50 | Kuto's Well catacombs: Norris the Gray |
| 53 | Wealthy Area: orc guards |
| 55 | Nomad Camp: the feast |
| 57 | Sokal Keep: the hobgoblin's note |

Entry 4 (a map to the silver dragon's cave) and entry 15 (a rough map of the south-east hedge maze) are useful but never referenced by the game (Lee).

---

## 8. Tips & strategy

**Party management**

- **Train often.** You gain at most one level per class per visit, and extra XP above the next threshold is thrown away.
- **Heal with spells, rest at inns.** Memorise as many Cure Light Wounds as you can spare, cast them after every fight, and rest at an inn (1 pp). Temples are for poison, disease, petrification, curses and death.
- **Keep the main cleric out of the front line.** Cleric spells take longer to cast and are easily interrupted. Lee puts the most fragile character third from the end of the marching order, since the last positions get flanked.
- **Thieves wear leather.** Heavier armour weakens or blocks the thief skills and backstab. Bracers and rings protect them instead.
- **Make everyone a decent archer.** Two arrows a round beat one sword stroke early on. Later, buy every fighter a **fine composite long bow**, which adds Strength damage to each arrow.

**Treasure and money**

- **Cash in gems and jewellery as soon as you appraise them.** Kept, they sell for half later.
- **Split stacks before selling.** Use Items → Halve. Selling a whole stack gives far less (§9.2).
- **Don't haul coins.** Treasure XP is awarded whether or not you carry the coins. Convert money to platinum or jewellery, or leave copper behind.
- **Detect Magic on every treasure pile.** Magic items look ordinary until identified. Identify the good-looking ones at a shop for 200 gp before equipping anything suspicious; cursed items stick until Remove Curse.

**Combat**

- **Disable, then kill.** Sleep early, then Stinking Cloud and Hold Person, then Fireball. Helpless enemies die to a single blow, and a wall of sleeping or held enemies makes a free choke point.
- **Interrupt casters.** Any damage, even one arrow or one Magic Missile, spoils an enemy spell that round.
- **Fight from a line anchored on walls** and let the enemy come to you. Most monsters have no ranged attack, so Delay until they close.
- **Use Continue Combat** when a fight comes in waves: Kobold Caves, the nomads, the final battle. Keep the combat going a few rounds to cure and buff instead of ending it.
- **Mirrors** equipped by everyone make basilisks and the medusa harmless.

**Planning**

- **Leave the graveyard until last** among the city missions. Its undead scale with you, and everything there drains levels. Use Restoration scrolls soon after a drain: the level comes back, though progress towards the next one is lost.
- **Save the Dust of Disappearance** for the final room.

**Common mistakes**

| Mistake | What it costs |
|---|---|
| Killing the Slums fortune-teller | Bigger and more frequent random encounters in the Slums |
| Striding boldly into Podol Plaza on the auction mission | The commission, permanently |
| Opening Cadorna's box in front of everyone | Cadorna's grudge (Restal can reseal it) |
| Fighting Ferran Martinez | Two drained levels per hit he lands |
| Taking anything from the Altar of Bane in Valjevo | You are a blasphemer to the whole castle |
| Letting the graveyard magic-user join | He betrays you to the vampire |
| Fleeing a fight while you have the Bivant boy | He may be left behind, and the mission fails |
| Forgetting Norris's hoard | It can vanish if you leave Kuto's Well without it |
| Saying anything but "attack" to Tyranthraxus | That character defects to him |
| Fighting the city guard | Shops and temples refuse you until your next commission |

**Saving.** You can save only from the Encamp menu, and load only from the start menu or a Training Hall. Keep a rotation of slots (A–J) and save before every big fight. GameBanshee suggests always keeping one slot that is a safe fallback.

---

## 9. Cheats & exploits (no trainer needed)

Everything here applies to the IBM PC DOS version 1.3, which is the GOG release, unless a note says otherwise.

| Tag | Meaning |
|---|---|
| **[Verified]** | Confirmed by two independent sources, or by evidence in this GOG install (strings in the game files, files on disk) |
| **[Reported]** | A single source, usually Stephen S. Lee's FAQ, which is based on the game's own script data but is still one author |

Several items below are bugs. Use them knowingly and save first.

### 9.1 Built-in cheat codes, debug modes and launch switches

- **Cheat mode: the `STING` launch switch. [Verified]** Start the game as `start STING`. The word must be in capitals. The following keys then work:

  | Key | Effect |
  |---|---|
  | **Alt+X** (in combat) | Wins the battle immediately. In this install's `GAME.OVR` the string `STING` sits right next to the message *"The Gods intervene!"*. |
  | **J** (in a Training Hall) | Training costs nothing |
  | **Ctrl+C** | Quits straight to DOS |

  Sources: Lee's FAQ §2.9.3. The GOG v1.3 install corroborates it: `START.EXE` and `GAME.OVR` both contain the string `STING`. The same switch exists in *Curse of the Azure Bonds* (Simeon Pilgrim's notes).

  Whether a battle won with Alt+X still pays XP and treasure is **not confirmed**. Lee's section on cheat mode says only "immediately win a combat", and a second round of web searches found no one who has checked. Test it on a backed-up save if it matters to you.

  Lee also notes that cheat mode **bypasses the code-wheel prompt**, "though that turns on a number of other cheats as well, which you may not want" **[Reported]**.

  The Cutting Room Floor's page on the DOS game adds three things, seen through a search summary only because the page could not be fetched cleanly. Cheat mode skips the title screen. It gives you area maps everywhere. And the **–** (minus) key kills all enemies just as Alt+X does. **[Reported]** The same minus-key alternative is documented for *Curse*'s debug mode by Simeon Pilgrim.

  **On GOG:** back up `dosbox_por_single.conf` in the game folder. In its `[autoexec]` section, change the last line from `start` to `start STING`. Undo the edit to turn cheat mode off.

  Curse's second switch, `Wooden`, is **not** known to work here. In Pool of Radiance's `START.EXE` the word "Wooden" appears only in the item-name list, as in "Wooden holy symbol".
- **No difficulty setting. [Verified]** The rule book's menus have none, and Lee confirms there is no option. The game scales random encounters to Party Strength instead (§4.3).
- **No developer console or other hidden menus** are documented for this version.

### 9.2 Gameplay exploits and bugs

**Experience and money**

- **Duel yourself for XP. [Verified]** The Dueling & Hiring Hall at (8, 1) lets one character duel a copy of itself for experience (clue book; Lee). The odds are never great, and you cannot copy equipment this way.
- **Brawl for XP. [Verified]** Tavern brawls award experience (clue book; Lee). A brawl is also the traditional way to win back the single XP point that over-training throws away. Lee adds that after you *win* a brawl, the city guard confronts you **[Reported]**, and fighting them closes the shops for a while.
- **Free starting gold from dummy characters. [Verified]** Create throwaway characters (each starts with 30–180 gp), trade their money to your real party, then drop them. Repeat as needed (GameBanshee; Lee, who calls it hardly worth the time).
- **Gamble and reload. [Reported]** Save, gamble in a tavern, and reload if you lose (GameBanshee). Gambling loses your stake 30% of the time and doubles it 20% of the time (Lee).
- **Robbing the city's guards. [Reported]** The city guards and Tempus's temple guards carry good magic gear, for example Two-Handed Swords +2, Plate Mail +2, Rings of Protection +3 and a Wand of Magic Missiles with 67 charges. Lee suggests a strong party can fight them for it. Collecting your next commission reward then wipes out the town's anger. City Hall's guards respawn, so they can be farmed.
- **Graveyard spectres respawn with their treasure. [Reported]** Each of the three undead-raising spectres in Valhingen Graveyard comes back, together with its treasure, every time you re-enter, as long as its type of undead is not wiped out. They are worth 1,516–2,234 XP each plus coin (Lee). Kill one, leave, return, repeat.
- **Lairs restock. [Reported]** Wilderness monster lairs regenerate monsters and treasure on every visit. Three of them include a random magic item, so you can keep rolling for a good one (Lee).
- **Fight Tyranthraxus again. [Reported]** The script that marks Tyranthraxus as defeated writes to the wrong place, so you can return and beat him again for experience (Lee).
- **Stojanow Gate's extra rings. [Reported]** Kill the east tower's guards first: its level-6 mage has one Ring of Protection +2. Then kill the bugbear patrol. A combined tower squad, with two more level-6 mages and two more rings, then confronts you, even though one tower is already empty (Lee's bug list).

**Items**

- **Item duplication with Remove / Save / Load. [Reported]** Lee §2.9.2 gives this method. Back up the save folder first; it is easy to get wrong.
  1. At a Training Hall, Remove one real character and Save the game.
  2. Create a dummy character and trade it the items to be copied.
  3. Remove the dummy, Drop everyone else, and Load the save from step 1.
  4. Add the dummy. It still has the items, and so does the saved party.
  5. Repeat for more copies. When finished, re-add the real character.

  The same trick is reported for *Curse of the Azure Bonds* by a reader of Simeon Pilgrim's blog.
- **Two sets of Gauntlets of Ogre Power from Cadorna's box. [Reported]** After Restal opens and reseals the box, leave the textile house map and come straight back without returning to New Phlan. The "opened" flag resets and he will open it again (Lee).
- **Duel the Pit's buccaneer twice. [Reported]** In Podol Plaza you can beat the buccaneer and take his Long Sword +1 and Chain Mail +1 a second time (Lee's bug list).
- **Harvest NPC gear. [Reported]** Hired Heroes carry Plate Mail +1 and Theurgists a Ring of Protection +1 that really does help saving throws. Lee drily suggests letting them "tragically" die and taking it. While they live, NPCs never hand items back.
- **Keep Skullcrusher and Dirten for free. [Reported]** Neither takes a share of treasure. Skullcrusher leaves only when you pass City Hall's entrance, and Dirten only when the Temple of Bane is cleared. Keep each out of the party at that moment and they stay (Lee).
- **Sell stacks one at a time. [Reported]** A stack sells for roughly a twentieth of its items' separate value. Two healing potions together fetch 20 gp, separately 100 gp each (Garryl, GOG forum). Use Halve.
- **Money overflow. [Reported]** Each coin type is stored as a 16-bit number. Holding more than 65,535 of one kind can lose some when you buy or sell (GOG forum). Keep totals below that.
- **Manual of Bodily Health stacking. [Reported]** Each Manual permanently adds 1 Constitution, and several can be used. With extra copies, by duplication or by restarting the game (§9.3), Lee raises every character to Constitution 22. That gives +5 HP per level, or +7 for single-class fighters, and the extra hit points survive transfer to the sequel. Avoid 21 and 23+: Lee finds hit-point gains go haywire there. A GOG-forum player reports that raising a fighter from 18 to 19 gave only a flat +1 HP, not +1 per level.

**Combat and quests**

- **Raise the dead with Burning Hands. [Reported]** In combat you can target your own dead character with a damage spell. A dead character sits at 0 HP, so a small hit (under 10) turns "dead" into "dying", and Bandage or a cure saves them. Burning Hands always works; Cause Light Wounds needs a touch roll (Lee). Fixed in *Secret of the Silver Blades*, not before.
- **Running from set fights still counts as winning. [Reported]** Several block scripts (the Slums' set encounters, some random encounters in Podol Plaza and the textile house) credit a victory before checking whether you fled. You can, for example, flee the Slums trolls and still get credit, though that is hard because trolls are fast (Lee).
- **Clear the Slums by resting. [Reported]** When rest in the Slums is interrupted, the encounter that appears counts towards the 15 needed to clear the block, even after the real ones are gone. So repeated resting can clear the block without the trolls or Ohlo (Lee).
- **Shrink random encounters. [Reported]** Random encounters scale with Party Strength, which counts AC below 0, good THAC0 and hit points (§4.3).
  - Unequip your best armour or rings before wandering and re-equip them for set fights (Lee).
  - Valhingen Graveyard sets most of its undead numbers when you **enter**, so enter with equipment removed and gear up just inside (Lee).
- **Force encounters cheaply. [Reported]** Holding ↑ against a wall triggers random-encounter checks while using almost no game time. In the wilderness, hold ↓ against the Moonsea. In a dead end, many spawned monsters simply don't fit on the battlefield (Lee). Useful when a block needs a fixed number of random fights to clear.
- **The Wand of Paralyzation works on Tyranthraxus. [Reported]** Despite his 100% magic resistance, he still gets a saving throw (Lee).
- **Dust of Disappearance in the final fight. [Reported]** Under the Dust, the fighters won't act unless someone is adjacent, and Tyranthraxus cannot use his lightning breath (Lee). It counts as "invisible", a stronger state than the spell.
- **Buy the Bivant heir with almost no money. [Reported]** The pass costs 25% of the active character's money, and the boy costs 75% of the party's. Arrive poor, or with money left in a removed character's purse, and both are almost free (Lee).
- **The priest's tunnel out of the pyramid. [Reported]** Parley Nice or Meek with the crazed priest on level 1 until he shows you the wall he has nearly broken through. Say yes, and it becomes a permanent exit, so you skip the maze on the way out (Lee).

**Bugs to avoid**

- Fleeing the bugbears at Stojanow Gate when approaching from the north **crashes the game** [Reported, Lee].
- In Kovel Mansion, setting off the weapon-pile ambush when you have killed 13–17 thieves triggers corrupt ambush numbers [Reported, Lee]. Spring it early or very late.
- In Valjevo Castle, one player found the second staircase near the illusory wall impassable. Reloading an earlier save fixed it [Reported, GOG forum].
- The Ring of Feather Falling does not stop damage from the Cadorna well [Reported, Lee].

### 9.3 Save and file tricks

**Character creation**

- **Re-roll freely. [Verified]** Rolling a new set of scores is instant and unlimited (rule book; clue book: "no crime to roll a few times").
- **Modify Character. [Verified]** Set every ability score, and starting hit points, by hand before the character earns experience (rule book; clue book; Lee). Lee recommends maximising if you plan to play the sequels, which assume very high scores. The clue book warns that very high scores make the game see a powerful party and size encounters to match.

**Saves and files**

- **Fish for hit points on level-up. [Reported]** Save in the Training Hall, train, and if the hit-point roll is poor, Drop everyone and Load again (Lee).
- **Save slots and files. [Verified]**
  - There are ten slots, A–J (reference card).
  - A saved game is `SAVGAM?.DAT` plus `CHRDAT?n.*` files for each party member, where `?` is the slot letter (Lee).
  - Characters you have saved on their own are stored as `NAME.CHA`, `.ITM` and `.SPC`, using the first eight letters of the name. This is what the GOG install shows, and the reference card warns that names sharing their first eight letters overwrite each other.
  - **On GOG all of these live in `cloud_saves\POOLRAD\`.** The DOSBox config lays that folder over the game directory. Copy it to back everything up.
- **Removed characters and reloads. [Reported]** Loading a save deletes any character who had been Removed from the party, outside that save. Back up your character files before swapping party members (Lee).
- **Restart the plot with your veterans. [Reported]** At a Training Hall, Remove everyone, quit to DOS, restart, and Add them again. The story restarts but the characters keep their XP, items and money (Lee). This is also how extra Manuals of Bodily Health are collected.
- **Save states. [Reported]** DOSBox forks with save states (Lee names SVN-Daum) let you save anywhere, though Lee warns they are not completely reliable. The game itself saves only from camp.

**Speed and difficulty**

- **Make the game faster or easier to read. [Reported]** Turn sound off (`S` on line 2 of `POOL.CFG`): sound noticeably slows movement. Adjust DOSBox with Ctrl+F11 / Ctrl+F12; Lee suggests about 7,000 cycles. Set the game's own Speed so messages stay on screen.
- **Challenge mode.** There is no difficulty setting. For a harder game Lee suggests lower starting statistics or self-imposed restrictions. Not using Modify is the obvious one.

**Moving characters to the sequels**

- **Into *Curse of the Azure Bonds*. [Reported]** Remove the characters at a Training Hall first, then run Curse's `COPYCURS.EXE`. Lee's list of what carries over:

  | Kept | Lost or changed |
  |---|---|
  | Experience, ability scores, extra hit points, magic-users' spell knowledge | Ability scores above 18 are cut to 18 (an 18/00 from Gauntlets or Enlarge survives) |
  | | All items and money; everyone starts with 300 pp instead |
  | | Clerics' Animate Dead |

  New Curse characters start with 25,000 XP, so transferring pays off once your characters are past that.
- **Through *Hillsfar*. [Reported]** Hillsfar keeps scores above 18 and passes them on to Curse (Lee).

See the [Curse of the Azure Bonds guide](CurseOfTheAzureBonds.md) and the [Hillsfar guide](Hillsfar.md).

**Copy-protection and in-game answers. [Verified]** Answering copy protection from the manual is fair game.

- At start-up, use the translation wheel. GOG supplies it as `codewheel.exe` and as a printable PDF in `!Downloads`. **On GOG any answer is accepted [Verified]**: Lee writes that "you can enter anything you want at the prompt". Two GOG-forum players said the same in August 2015: one never had to "enter the right code", the other could "just write whatever". Don't assume the same of the sequel: two GOG players report *Curse*'s prompt rejecting answers.
- In-game answers, from the clue book and Lee:

  | Where | Answer |
  |---|---|
  | Sokal Keep scroll | **LUX**, **SHESTNI**, **SAMOSUD** |
  | Yarash's door | **NOKNOK** (C64 1.0: NOTNOW). GameBanshee agrees. |
  | Valjevo maze gate | **RHODIA** |
  | Valjevo patrols, Meek | **HARASH** |
  | Valjevo patrols, Haughty or Abusive | **TYRANTHRAXUS** |
  | Lizard men | **SAVIOR** |

**Gold Box Companion.** This external Windows utility (gbc.zorbus.net) adds a better automap, journal look-ups and a Fix command for DOSBox play (Lee). Its editing features are memory hacking, the same territory as the trainer below.

For direct memory/save editing, see the [Pool of Radiance trainer](../PoolOfRadianceTrainer/README.md).

---

## 10. Sources

**Confidence legend.**

- **[Verified]**: two independent sources agree, or this GOG install itself shows it (strings in `START.EXE` or `GAME.OVR`, the DOSBox config, files in the save folder).
- **[Reported]**: one source only.

Facts in the walkthrough come mainly from the official clue book and Lee's FAQ. Where the two differ, both are given.

**Shipped with the game (GOG, `C:\Program Files (x86)\GOG Galaxy\Games\Pool of Radiance\`)**

- *Pool of Radiance Clue Book*, George MacDonald, SSI 1988 (`Cluebook.pdf`). Area stories, map keys, rest rules, the pyramid teleporters and passwords, tactics and spell notes.
- *Pool of Radiance Rule Book* (`Manual.pdf`): menus, character creation, Modify, combat, magic and resting.
- *IBM and Compatibles Data Card*, rev. 9/92 (`Quick Reference Card.pdf`): keys, `POOL.CFG`, saves, the eight-letter name limit, the code wheel.
- *Adventurer's Journal* (`Adventurers Journal.pdf`): journal entries, tavern tales and proclamations, cited by number only.
- The install itself: the `version 1.3` and `STING` / "The Gods intervene!" strings in `GAME.OVR` and `START.EXE`; `dosbox_por_single.conf`; `POOLRAD\POOL.CFG`; the `cloud_saves\POOLRAD\` files.

**This repository**

- [`PoolOfRadianceTrainer/docs/reverse-engineering.md`](../PoolOfRadianceTrainer/docs/reverse-engineering.md): how the map walls were decoded from `GEO*.DAX` and matched to the clue book (§7a). Also the record format behind the spells-per-day table.
- [`PoolOfRadianceTrainer/docs/strategy-guide.md`](../PoolOfRadianceTrainer/docs/strategy-guide.md): the Slums and Sokal Keep text maps (after Lee). Its other claims were re-checked; see the notes in §6.
- `docs/maps/PoolOfRadiance/*.svg`: the block maps, generated by the trainer's cluebook writer. The pyramid labels were re-checked for this guide by decoding the game's `GEO6`, `GEO7` and `GEO8` level blocks and comparing them with Lee's level maps.

**Web**

- Stephen S. Lee, *AD&D Forgotten Realms Vol. I: Pool of Radiance — Exhaustive Game Information*, v1.50 (2021), written for PC v1.3: <http://www.easydamus.com/PoR.pdf>, also on GameFAQs. Commission rewards, area details, mechanics, the bestiary, item behaviour, the journal list, cheat mode, the duplication method and the bug lists.
- GameBanshee, *Pool of Radiance* walkthrough: <https://www.gamebanshee.com/poolofradiance/>, in particular [gameplay tips](https://www.gamebanshee.com/poolofradiance/walkthrough/gameplaytips.php), [character creation](https://www.gamebanshee.com/poolofradiance/walkthrough/charactercreation.php), [the pyramid](https://www.gamebanshee.com/poolofradiance/walkthrough/pyramid.php) and [the inner tower](https://www.gamebanshee.com/poolofradiance/walkthrough/upperandlowerlevels.php).
- GOG forum, *Gold Box bugs* thread (Garryl, ssjlee, Frank_440, 01kipper and others, 2016–17): <https://www.gog.com/forum/forgotten_realms_collection/gold_box_bugs/page1>. Stack selling, coin overflow, high-Constitution quirks and the Valjevo stair bug.
- Simeon Pilgrim, *Curse of the Azure Bonds Cheats* (2006, with reader comments): <https://simeonpilgrim.com/blog/2006/03/07/curse-of-the-azure-bonds-cheats>. Used only to cross-check that `STING` is the same engine's cheat switch, and for the matching duplication report in the sequel.
- The Cutting Room Floor, *Pool of Radiance (DOS)*: <https://tcrf.net/Pool_of_Radiance_(DOS)>. Seen only through a search summary: cheat mode skips the title screen, gives area maps, and the minus key also kills all enemies.
- Simeon Pilgrim, *Gold Box games Cheat Codes* (2010): <https://simeonpilgrim.com/blog/2010/07/21/gold-box-games-cheat-codes>. Lists `start.exe STING` for this game; says nothing about XP from Alt+X.
- Lee's FAQ was re-read for this revision: §2.4 (GOG accepts any code-wheel answer; cheat mode skips the prompt), §2.9.3 (cheat mode), §6.12.2 (the Temple of Bane map and its three caches).
- GOG forum, *Copy protection* (August 2015, page 2: IoriBranford, Rixasha and others): <https://gog.com/forum/forgotten_realms_collection/copy_protection>. Two players confirming that the GOG build takes any answer.
- GOG forum, *Note: copy protection in these games* (2016–17): <https://www.gog.com/forum/forgotten_realms_collection/note_copy_protection_in_these_games>. The reports of *Curse*'s prompt rejecting answers.

### Corrections to earlier material in this repo

These are errors in the trainer's old strategy guide ([`PoolOfRadianceTrainer/docs/strategy-guide.md`](../PoolOfRadianceTrainer/docs/strategy-guide.md)), its reference tables (`PoolOfRadianceTrainer/src/.../Game/*.cs`) and the generated cluebook (`cluebooks/PoolOfRadiance-cluebook.html`). The right answer is in the section given.

- **Wilderness coordinates.** Every x coordinate in the old guide's landmark list, and in the trainer's wilderness table, is 2 too low; for example, Lizard Man Keep is at (37, 8), not (35, 8). Lee's coordinates match the game's own status line (§6.16).
- **Where SAVIOR comes from.** The trainer's map notes say the friend-word comes from "Yarash's level 2". The chained lizard-man slaves are in the pumping room on **level 3** (§5.13). The official clue book's Lizard Man Keep page also says "second level", but its own pyramid page and Lee both put them on level 3.
- **Slums loot.** The old guide says a hobgoblin magic-user in the Slums drops a Wand of Magic Missiles; no source supports it. It also says Ohlo's errand earns "a monster-blasting necklace". Ohlo pays 1 jewellery, 150 pp and **one random magic item** (§5.2).
- **The Ring of Feather Falling** is found in the **Wealthy Area** (under a trap door in a mansion), not in the Temple of Bane as the old guide says (§5.9). It also doesn't actually stop falling damage (§7.2).
- **Restoration.** The generated cluebook says "Tyr's temple can restore" drained levels. **No temple sells Restoration**; it comes only on scrolls (§4.1, §4.5).
- **Halfling fighters** cap at level **5** (Strength 17) or 4 (Strength 16 or less), not 6 as in the trainer's race table (§2.2).
- **The Kuto's Well woman** is not freed by forcing a door. The door at (7, 13) is nailed shut and guarded by a lizard man and giant lizards. Behind it the wide-eyed woman sits on a rug, gives her warning and vanishes, and the treasure is found by **searching** under the rug (§5.4).
- **The map-drawing kobolds.** The old guide puts "five kobolds at a table" in Kuto's Well. The five surrendering kobolds who draw a map of the Cadorna Textile House are in **Mendor's Library**, in the storeroom at (12, 10) (§5.5).
- **Kovel Mansion.** The old guide, and the gold markers on the generated cluebook's map, put the trapped weapon pile at (3, 11) and the four caskets at (6, 8). Lee has **(3, 4)** and **(6, 7)** (§6.8).
- **Overstated items.** The old guide lists the **Flame Tongue** among the notable weapons. In this game its special powers don't work; it is just a Long Sword +2. It also calls the **Javelin of Lightning** "a key weakness of the final dragon". It is a single shot of 20+1d6 electrical damage (§7.2).
- **Pyramid map labels.** Three of the cluebook's Yarash's Pyramid maps are mislabelled (§6.12). The drawing labelled "level 1, west half" is the whole of level 1. The one labelled "level 2" also holds level 3, in its walled-off north-west corner. The drawings labelled "level 1 east" and "level 3" do not match the game data and are not used.
