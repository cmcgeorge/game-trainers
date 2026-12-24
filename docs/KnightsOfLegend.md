# Knights of Legend — Clue Book & Strategy Guide

*Origin Systems (designed and programmed by Todd Porter) / Origin Systems, 1989 · Covers: the IBM PC / Tandy DOS release (EGA, Tandy 16-colour, CGA and Hercules modes), installed to a hard disk and run under DOSBox*

> **Spoiler levels.** Sections 1–4 are spoiler-light. Section 5 (Walkthrough) and the maps are full spoilers.

## Contents

- [1. The game at a glance](#1-the-game-at-a-glance)
- [2. Getting started](#2-getting-started)
- [3. Controls](#3-controls)
- [4. How the game works](#4-how-the-game-works)
- [5. Walkthrough](#5-walkthrough)
- [6. Maps](#6-maps)
- [7. Reference](#7-reference)
- [8. Tips & strategy](#8-tips--strategy)
- [9. Cheats & exploits (no trainer needed)](#9-cheats--exploits-no-trainer-needed)
- [10. Sources](#10-sources)

Source shorthand used throughout: **M** = the Player Manual, **RC** = the IBM/Tandy Player Reference Card, **V** = the "VOLUME" solution (benghai@iss.nus.sg, also distributed by The Spoiler Centre), **CA** = The CRPG Addict's 2013 play-through and its reader comments. Full references are in [section 10](#10-sources).

---

## 1. The game at a glance

### Premise

Ashtalarea is a young duchy on a peninsula of the kingdom of Sondar, cut off from the rest of the realm by the Mountains of Tyme. Fifty years before the game opens (it is the year 1100 by the realm's calendar) the sorcerer **Pildar** waged the War of Darkness against Dwarves, Elves and men. An alliance led by the knight **Seggallion** broke his armies at Shellernoon in 1050, and Pildar withdrew to his Dark Tower on the Isle of Pildar in Lake Eyren. Now Seggallion has disappeared, the Duke (**Fuquan**) has been taken, and monsters roam the woods again. You lead a band of would-be knights out of the Trollsbane Inn in the town of **Brettle** (M).

### Win condition

There are **24 quests**. Each one earns a medal; the 24th — rescuing Seggallion — is only offered once the other 23 are complete (M, V, CA). Completing it plays a closing sequence in which Seggallion is freed and warns of Pildar; the Duke's rescue was left for expansion modules that were never made (CA; the manual itself carries a note that the planned regions of Salynn, Bamidor, Tsadith and Astrikan were never produced).

### What kind of game it is

- A **party-based tactical RPG**. The heart of the game is turn-based, square-by-square combat on large maps, where every fighter is given an attack type, an aim point (high/body/low) and a defence each round, and actions then resolve in speed order. Wounds are tracked per body area and every action costs fatigue (M).
- The story is thin: almost every quest is "recover an item from a band of one monster type, return it, receive a medal and a clue to the next quest" (CA).
- It is **long**. The CRPG Addict needed 96 hours to win; single quest battles of one to four hours are normal (CA). Saving is only possible by paying for a night at an inn (M).

### Version notes

| Item | Notes |
|---|---|
| Platforms | Released October 1989 for Apple II and Commodore 64 (Wikipedia). The DOS date is disputed: Wikipedia says 1990, while The CRPG Addict ("Released 1989 for DOS, Apple II, Commodore 64") and Home of the Underdogs give 1989, the manual says the game shipped four months after its June 1989 CES showing, and the DOS executables carry a 1989 Microsoft run-time copyright. *Dragon* reviewed the Apple II version in March 1990 (#155) and the PC version in May 1990 (#157). This guide covers the DOS version. |
| DOS executables | `KOL.EXE` (launcher), `TITLE.EXE`, `KOLBOOK.EXE` (the menu "book"), `KOLTOWN.EXE` (the game), `MAKEMODE.EXE` (CGA/Hercules graphics converter). |
| Graphics | EGA and Tandy 16-colour by default; CGA and Hercules need `MAKEMODE` to be run first (RC). |
| Sound | None to speak of (CA). |
| Expansions | "Install New Region" exists in the menu, but no region modules were ever released (M note, CA). |
| Reviews | *Dragon* gave the Apple II version "not recommended" because of bugs but the PC version 5/5; *Games International* (June 1990) found it too buggy to finish; Scorpia in *Computer Gaming World* (1991, 1993) called it tactical wargaming with a thin layer of role-playing (Wikipedia's citations). |

### Running it today

- The game is **not sold** on GOG or Steam (GOG lists it only on its community Dreamlist). You need your own copy.
- **Installing**: from the master disk run `INSTALL a: c:` (source drive, then target drive); the game goes into `\KNIGHTS`. Run it with `cd \knights` then `kol` (RC).
- **Graphics mode switches**: `kol e` (EGA), `kol t` (Tandy), `kol c` (CGA), `kol h` (Hercules). CGA and Hercules require `makemode` first, and `makemode` **overwrites the EGA/Tandy graphics files**, so never run it on your only copy (RC).
- **Where saves go**: when a hard-disk player rests at an inn, the game asks whether to save to the hard drive; answer **Yes**. Answering No makes it look for a character disk in drive A: (RC). Characters live in the file `CHARDATA` in the game folder (V edits this file; a hard-disk install contains it).
- **Copy protection**: none is documented. The reference card describes none, VOLUME mentions none, nothing in The CRPG Addict's ten posts on the DOS version or their comment threads refers to one, and the only prompts in the uncompressed launcher (`KOL.EXE`) are disk-swap requests. The reference card also tells you to back up every game disk with "any copy utility" and says new character disks can be made by copying a complete one, which a disk-based protection would not allow. A second-pass web search for the game's copy protection found nothing either. (The game's text lives in compressed data files, so none of this is proof of absence.)
- **Mouse**: every icon needs two clicks (one to highlight, one to select), which many players find awkward under DOSBox (CA). The keyboard can do everything — see [section 3](#3-controls). The right mouse button does the same as Esc (RC).
- **Speed**: combat and text are slow by design. DOSBox's own Ctrl+F11 / Ctrl+F12 lower and raise the emulated CPU speed if the game feels sluggish or too fast (suggested by a CA commenter; these are standard DOSBox hotkeys).
- **Crash on screen changes** (reported once): the CRPG Addict cured DOSBox crashing during display changes by setting `output=surface` in the DOSBox configuration [Reported, CA].

---

## 2. Getting started

### 2.1 The book (main menu)

The game opens on a book; press any key to open it (pressing a key right after typing `kol` skips the title sequence). Choose entries with the arrow keys and Enter, or press the number shown (RC, M):

| Option | What it does |
|---|---|
| Credits / Forward / Dedication | Author's messages. Space returns to the contents page. |
| 4 — Install New Region | Makes a new character disk (floppy players need one before play). Intended for expansions that never shipped. |
| 5 — Character Options | List, create and delete characters; edit a character's picture or great shield. |
| 6 — Play the Game | Pick a party leader from your roster and start at their inn. |
| Run the Intro | Replays the opening sequence. |

### 2.2 Creating a character

1. **Name** — up to sixteen letters and spaces. Only the first four are shown on the play screens (M; CA found five displayed in practice).
2. **Race** — Human, Elven, Dwarven or Kelden.
3. **Sex** — only **male** Dwarves and Kelden adventure (M).
4. **Class** — determines the stat ranges, starting weapon skills and starting gold. There are 33 class choices: 12 human male, 4 human female, 6 elven (offered to either sex), 8 dwarven and 3 Kelden (M). See [7.1](#71-character-classes) for the full table.
5. **Stats** — rolled from the class; choose **Reroll Stats** as often as you like, then **Accept Stats** (M). The manual's "average" columns look unreliable — CA regularly rolled well above them — so reroll freely.
6. **Figure** — pick a combat figure with the left/right arrows and press Enter. The character is saved to the roster (M).

You can keep up to **16 characters** on one character disk and take **six** adventuring at once. Characters can be moved to another character disk by loading them into a party and then resting at an inn with the other disk inserted (M). The **Edit Picture** and **Edit Shield** options let you redraw a character's figure, or the great shield a character wins on a quest, pixel by pixel (M, RC).

### 2.3 Choosing races and classes

Facts that should drive your choices (all from the manual unless marked):

- **Humans** have the most classes. The **Brettle Regular**, **Htron Pirate** and **Poitle Rogue** start with 3,000 gold crowns (GC), as does the dwarven **Digger/Tunneller**; most classes get 1,500 and Usip Elves only 200.
- **Elves** are the archers: Elf Bow (the best bow) can only be trained by a master who demands a skill of 15 or more, so in practice only **Pyar** (Elf Bow 15) and **Usip** (Elf Bow 25) elves can ever improve with it (M table; V).
- **Dwarves** are small, so their armour weighs less and they can wear heavier armour than any other race (M). The Brettle stable will not sell them a horse — buy one in another town [Reported: CA commenter JasonL; V confirms some stables refuse some races].
- **Kelden** are huge, strong and can **fly** in combat (Fly 1, Fly Faster 2, Zoom 3 squares). Their size makes armour heavy for them; a Kelden in plate mail can barely fly (M). Some people will not deal with them: Mornag the Merciless in Htron refuses Kelden (V), and a CA commenter says Zachary Bladeshure, Htron's other trainer, does too. That matters for the Cliff Guard and Far Seeker, who start with Great Sword: Zachary is the only Greatsword trainer below 30 (Rhunholland only teaches above 30), and CA's Far Seeker sat on about 5,000 unspent Adventure Points because no Greatsword trainer would take him [Reported]. Plan to train a Kelden in a second weapon (for example Fistan Stockhard's Great Axe or Nigel Gulliam's Halberd/Great Hammer, both 0–45).
- **Charisma** decides how well the speaker is received; a party member with high Charisma should do the talking (M). V recommends at least **two characters of different races with Charisma above 80**, because some quest givers will not talk to some races.
- **Intellect** governs both reading the enemy (see Foresight, [4.3](#43-combat)) and joining a magic order; V suggests casters have Intellect **70+**.
- **Balance** (the average of Strength and Intellect) is your courage roll against terrifying creatures (M) — characters low in both will freeze in the mid-game until you own the Courage Coat.
- Prejudice exists: the Dark Guard is shunned by most humans and elves (M flavour text), CA's Dark Guard was refused training at Shellernoon, and Johnathon, a Brettle weaponsmith who calls elves "wisps", will not sell to them (CA).

### 2.4 A recommended party

There is no "correct" party, but every source converges on the same shape:

| Slot | Suggestion | Why |
|---|---|---|
| 1 | Kelden (Cliff Guard or Far Seeker) | Strongest melee; flight reaches enemies on ramparts and across water (CA needed a flyer to finish the troll quest). Keep in light armour. |
| 2 | Dwarf (Troll Bane / Orc Bane, or Militia/Levie) | Tough front-liner who can carry plate; Troll Bane has Foresight and Charisma 73 averages. |
| 3 | Human melee with high Charisma (Htron Pirate, Hobean Squire or Brettle Regular) | Speaker for quest givers; Pirate and Regular also bring 3,000 GC. |
| 4 | Elf archer (Pyar or Usip for Elf Bow; Thism female for Quickness) | Missile fire and scouting; the manual wants a third to a half of the party able to shoot. |
| 5 | Archer/scout with high Foresight and Quickness (Olanthan Hunter/Huntress) | Foresight spotter — see [4.3](#43-combat). |
| 6 | Caster with high Intellect (Klvar Elf, Lintle Plainsman/Plainswoman, Htron Pirate) | One or two spellcasters are worth having (M); keep some weapon skill too. |

The manual also warns: **specialise in no more than two weapons per character** — training points are limited by rank (see [4.2](#42-ranks-skill-points-training-and-the-arena)).

### 2.5 The first hour, step by step

1. Choose **Play the Game**, pick your leader, then use the **COMPANION** icon at the Trollsbane Inn to add the rest of the party. The portrait with the **white border** is the speaker; select a different portrait (or press its number key, CA) to change it (M).
2. Leave by the **DOOR** icon. In town you walk with the arrow keys (numeric-keypad 1/3/7/9 for diagonals) and enter a building by stepping to the end of its path (RC).
3. Visit **Ludeman Armorers** (from the inn: south down the main street, west at the junction past the stable, then north to a three-way junction; the armoury is to the west). Buy head, torso and leg armour for everyone and say **yes** to fitting (M). Buy a shield for one-handed fighters.
4. Make sure every fighter has a weapon **in hand or sheathed on the belt**: weapons in the backpack cannot be reached in combat (M). Archers want a melee weapon on the belt.
5. Optionally buy spells at **Astimiah Eckhart's tower** (north-west corner) — but read [4.5](#45-magic) first; there is a strong case for learning spells from several orders before joining one.
6. Eat at the **Lonely Page Pub** (near the inn) — meals restore Nutrition.
7. Talk to everyone. **LISTEN** collects rumours; capitalised words are topics you can raise with **MOUTH** (type the word). Stephanie, Stephen and Hegissa in Brettle have the first three quests (V).
8. **Rest at the Trollsbane Inn** (60 GC per character) to save before leaving. The free Broken Keg Inn near the gate is a gamble: its customers steal (M).
9. Leave through the **gate in the west wall near the north edge** of town and step off the town map to reach the wilderness (M).

---

## 3. Controls

### 3.1 Keyboard

| Key | Effect | Source |
|---|---|---|
| `<` / `>` | Move the highlight between the icons on the icon plaque | RC |
| Enter | Select the highlighted icon / menu entry | RC |
| Esc (or right mouse button) | Step back / undo the last choice | RC |
| Arrow keys | Move a menu highlight; move the party in town and in the wilderness; move combat cursors | RC |
| Numeric keypad 1, 3, 7, 9 | Diagonal movement in town | RC |
| Number keys | Pick an option on the contents page; select party members | RC, CA |
| Space | Next page of text; while choosing a combat target, toggles between the target's picture and a list of its weapon, armour and shield | M |
| Y / N | Answer "pick it up?" prompts in combat | M |
| Ctrl+Q | Quit to DOS (unsaved progress since the last inn is lost) | RC |
| Typed text + Enter | After MOUTH: ask a townsperson about a word | M |

### 3.2 Icons

**General**

| Icon | Effect |
|---|---|
| Swap Disks | Insert the disk shown (floppy play) |
| Spacebar | Continue to the next text screen |
| Door | Enter or leave a building, town or wilderness area |
| Yes / No | Accept or refuse an offer or command |
| U-Turn | Go back a screen; in combat, undo the last order |

**Town**

| Icon | Effect |
|---|---|
| Mouth | Ask an NPC about a typed topic; eat food from the pack |
| Listen (Ear) | Ask for rumours — note capitalised words |
| Rest / Save | Heal at an abbey; save at an inn |
| Companion / View Party | Recruit characters staying at an inn; view the whole party |
| Examine | Look at an item, or at a merchant's stock |
| Anvil | Armourer: fit armour (it must be worn first). Weaponsmith: forge an ingot into a weapon |
| Sell | Sell an item from the pack |
| Train | Train a weapon skill with a weapons master |
| Magic | Ask a wizard for spells or spell modification |
| Give | Hand an item to another party member (it goes to their pack) |
| Armor Up | Equipment screen; put on the examined item |
| Mirror | Character profile |
| Scroll | List the character's spells |
| Medal | Show the quest medals earned |
| Pack | Put the item in the backpack (six pockets) |
| Drop | Drop an item — permanently, outside combat |

**Travel**

| Icon | Effect |
|---|---|
| Road | Advance along the road |
| Signpost | Reverse direction on the road (a beep confirms) |

**Combat**

| Group | Icons |
|---|---|
| Miscellaneous | Drop, Pick Up, Ready (draw from belt), Sheath (bows cannot be sheathed), Switch (swap hand and belt weapons), Rest |
| Movement | Move, then Walk / Run / Sprint, or (flyers) Fly / Fly Faster / Zoom; Land |
| Attack | Magic, Attack (weapon), Fist (unarmed), Load (crossbow), Fire (bow or loaded crossbow) |
| Weapon attack | None, Berserk, Hack, Thrust, Slash |
| Unarmed attack | Kick, Bash, Head Butt, Punch |
| Aim | High Shot, Body Shot, Low Shot |
| Defence | None, Panic, Stand, Back Up, Duck, Dodge, Jump |
| End of orders | Yes (fight the round), U-Turn (review orders), Panic (flee the battle) |

### 3.3 Picture/shield editor

| Key | Effect |
|---|---|
| Arrow keys / keypad | Move the cursor |
| Esc | Switch between the enlarged image and the colour palette |
| D | Start drawing with the current colour |
| U | Stop drawing (move without painting) |
| X | Plot a single dot |
| C | Pick up the colour under the cursor |
| Icons | Load (revert), Save (save and exit), Fill, Slide (right), Shift (up), Reverse (mirror left-right), Flip (upside down) |

---

## 4. How the game works

### 4.1 Statistics

All statistics run 0–100 (rarely above) (M).

| Stat | What it does | Can magic change it? |
|---|---|---|
| Strength | Melee accuracy and damage; feeds Balance and Endurance; carrying weight | Yes, in combat |
| Quickness | When you act in a round; part of your defence number. Armour slows you | Yes, in combat only |
| Size | Height/weight (67 = six feet). Limits armour (you cannot wear armour too small for you); resists knock-back; decides which body areas you can reach (a short fighter cannot hit a giant's head); feeds Body Points | No |
| Health | Resistance to fatigue, injury and disease; feeds Endurance and Body Points | Yes, in combat |
| Foresight | Lets you see an opponent's orders before giving yours (see [4.3](#43-combat)) | Yes; and your use of it improves with rank |
| Charisma | How NPCs and merchants react to the speaker | — |
| Intellect | Lets you *understand* what Foresight shows you; basis for joining a magic order; feeds Balance | Yes |

Derived statistics (M):

| Derived | Formula | Meaning |
|---|---|---|
| Balance | average of Strength and Intellect | Courage against fearsome creatures |
| Endurance | from Strength and Health | Energy pool; how heavy a load you can fight in |
| Body Points | average of Size and Health | Hit points; damage is subtracted from these |

The profile also shows two bars: **Damage** (wounds) and **Nutrition**. Poor nutrition saps Strength, so attacks weaken and you tire faster (M).

### 4.2 Ranks, skill points, training and the arena

- **Rank** is the measure of progress: 25 ranks from Peasant to Knight-Baronet ([7.4](#74-ranks)). Each promotion improves your overall weapon ability and your use of Foresight (M).
- A character may hold **20 skill points per rank level** (Peasant = 1, so a Knight-Baronet can hold 500) across offence and defence skills of up to four weapons (V; CA's final rating confirms leveling comes from spending adventure points on training).
- **Training** happens with weapons masters: about **200 GC per session**; each point of offensive or defensive skill costs **100 Adventure Points**; up to **5 points (500 AP) per session** (M, V).
- Each master teaches four weapons within a **band** (e.g. 0–30), and some insist on a minimum skill before they will teach you (see [7.3](#73-weapons-masters)). CA notes some bands start higher than any other trainer can take you.
- When you have spent all the skill points your rank allows, the master sends you to the **arena**. Decline and no master will train you again (M, V). Arena fights are **one-on-one with no retreat**, against a creature the masters choose; win and you are promoted, lose and you are thrown out and may try again later (M, V). Losing costs the fighter his equipment but not his life, and the party members who are not fighting may each bet up to 99 GC on the result (CA).
- **Where is the arena?** North of Brettle: follow the north road past the three-way junction with the broken tower (Fistan Stockhard's tower), keep north for about two days, and look for a building by the side of the road (V). The CRPG Addict also reached it "up the north road", and a commenter adds that it lies west of the road before the road turns west at the coast.
- The arena admits you only after a trainer has sent you. If you reload a save made before that conversation, the invitation is gone and the arena turns you away; visit the trainer again (CA).

### 4.3 Combat

**Encounters.** A message describes what you have run into (it may be a wandering healer). On foot the fight starts at once; if **everyone is mounted** you may try to ride away, with odds depending on Quickness and the steed (M). CA's draft horses failed about half the time.

**Choosing orders (M).**

1. Every combatant's Foresight plus a random number sets the order in which orders are chosen, **lowest first** — so a high-Foresight character gives orders *after* most enemies have committed.
2. When it is a character's turn, there is a chance (based on Intellect, improved by rank, reduced by wounds and fatigue) to see what the enemies who chose before him are going to do. This shows up when you target them — which is why V uses a high-Foresight archer to "aim" at every enemy in turn to read their intentions before giving orders, and why CA found the information appears only for enemies you can target.
3. You may **redo** all orders after entering them, but everyone's Foresight is halved for ordering purposes each time, so you see less.

**Resolving the round (M).**

| Step | Rule |
|---|---|
| Strike order | Quickness + random, reduced by fatigue, encumbrance and the action chosen; highest acts first. Running/sprinting happens early, walking late. |
| To hit | Attacker's offence skill with the weapon + Strength + roll, against defender's defence skill + Quickness + roll. Higher total wins. |
| Attack penalties | Fatigue, damage, encumbrance, and a further penalty for every hit the attacker took this round. |
| Defence penalties | Fatigue, damage, encumbrance; defence skill is **divided** by the number of attacks already parried this round; shields add a flat bonus. |
| Matchups | Some attack/defence pairs give bonuses — a low slash against a duck gains, a high slash against a duck loses. |
| Hit location | From the aim and the **size difference** between attacker and defender. |
| Damage | Weapon, attack type, Strength and the margin of the hit; then reduced by the armour on the struck location. |
| Incapacitation | A limb at zero is useless; head or torso at zero, or Body Points at zero, knocks the fighter out. |
| Knock-back | A huge blow drops the defender's weapon and pushes him back a square. |
| Bleeding | Wounds keep adding fatigue every round; every hit, even one stopped by armour, adds fatigue. |
| End of round | Unspent energy reduces fatigue; overspending adds it; fatigue beyond Endurance means passing out. Most monsters retreat when tired. |

**Order options.**

| Weapon attack | Effect (M) |
|---|---|
| None | No attack; all effort to defence |
| Berserk | Most damaging; slow, very tiring, forces the Stand defence |
| Hack | Overhead swing; powerful; any defence allowed |
| Thrust | Straight stab; fastest but weakest |
| Slash | Side swing; faster and harder to defend than Hack, less powerful |

Not every weapon allows every attack — see the "Attack" column in [7.2](#72-weapons-armour-and-shields).

| Unarmed attack | Effect (M) |
|---|---|
| Kick | Powerful blow with the feet |
| Bash | Powerful blow with fists or shield |
| Head Butt | Painful — if it hits |
| Punch | Weakest, but most likely to hit |

| Aim | Can hit | Most likely to hit (M) |
|---|---|---|
| High Shot | Head, arms, upper chest — never legs | Arms |
| Body Shot | Anywhere | Chest |
| Low Shot | Legs and lower torso — never head | Legs |

| Defence | Notes (M) |
|---|---|
| None | No defence |
| Panic | Best defence, but no attack at all (it erases any attack you set) |
| Stand | Minimal, cheap |
| Back Up / Dodge | Better than Stand, worse than the rest |
| Duck / Jump | Effective — especially when you know the blow is High (duck) or Low (jump) |

| Movement | Squares | Defence while moving (M) |
|---|---|---|
| Walk | 1 | Some active defence; acts late in the round |
| Run | 1 | None; acts early |
| Sprint | 2 | None; acts early |
| Fly / Fly Faster / Zoom | 1 / 2 / 3 | None; very tiring (Kelden, or anyone wearing a flying item) |

**Missiles.** Each archer brings **20 arrows** to every battle; you never buy them (M). You can only FIRE at targets more than one square away; trees and people block shots, but **standing in a tree square** protects you without spoiling your aim (M). **Doorways** are even better cover: The CRPG Addict found a character in a doorway "invincible to arrows or nearly so", and a commenter (Clarco) says every archer shooting at someone in a tree or doorway misses — though the Addict was hit in trees. Enemies have the same 20-arrow limit, and archers who have run dry can be left to bleed (CA). Crossbows need a LOAD action before each FIRE (M).

**Weapons in hand.** You cannot pull a weapon out of the backpack mid-fight. Carry a bow in hand and a melee weapon sheathed, then SWITCH when the enemy closes (M). Dropped items appear as a sword icon; walk onto the square and PICK UP (M). A knocked-out character's weapon must be picked up by someone else and handed back after the fight (CA).

**Ending a fight.** Win and you share gold, Adventure Points and loot (assign each item to a character). Flee with the **Panic** icon at the end of the order phase and anyone with a weapon in hand may drop it — the monsters keep it. If the whole party falls, the monsters loot the bodies (bandits and orcs may take everything; skeletons rarely bother) and you wake on the wilderness map (M). Characters do not die; defeat costs you equipment and gold (M, CA).

### 4.4 Fear and the Courage Coat

When you face certain powerful creatures, each fighter's **Balance** is tested; failures freeze in terror (M). CA measured roughly a 50 % chance per attack of a character being "paralyzed with fear" against giant-class enemies; fear does not stop defending or moving. Cliff trolls, mist giants, trolls and sledges are all named as fear-causers (V, CA). The **Courage Coat** — the reward for quest 12 — makes its wearer immune (V, CA, where it is also called the "Cloak of Courage").

### 4.5 Magic

**Learning.** Wizards' towers and magic shops sell spells from their own order's list. Anyone can buy those basic spells. To **modify** a spell you must join an order (about **500 GC**; you receive a talisman you must wear or you are not recognised as a member), and you can only modify at towers of your own order. Modifying costs gold **and** Adventure Points; stronger results cost more (M, V).

**The key rule.** Each order only *teaches* spells for its own creature families, but once you join, you may modify **any** spell in your book — so long as you keep its target race. Learn spells from several orders *before* joining one, then reshape them inside your order (V; CA commenter: joining an order blocks buying from other orders).

| Order | Tower | Spells target (V) |
|---|---|---|
| White Pearl | Brettle | Humans, Elves |
| Blue Gem | Tegal Forest | Kelden, Dwarves |
| Black Onyx | Shellernoon | Elementals |
| Secret Storm | Poitle's Lock | Giants (goblins and orcs up to cyclopes and mist giants) |
| Red Mist | Thimblewald | Legendary creatures |
| Dark Stone | Olanthen | Undead |

**How a spell is built.** A spell's name *is* its formula, in the Elven magic tongue (M):

`RACE + STAT + SEVERITY + RANGE (+ DURATION) + SUBCLASS`

- You decide at cast time whether the effect is positive or negative, so one Body spell both heals and wounds.
- Body and Fatigue spells need no duration; they last the whole fight.
- Humans, Elves, Dwarves and Kelden take the subclass `TA` ("all"). Other families need a subclass, and **a spell aimed at a subclass also affects every subclass listed before it** in that family — so aim at the *last* one listed (V; CA commenters Nathan Pym and PetrusOctavianus say the same). For example a Giant spell ending in `RI` (Mist Giant) also hits every lesser giant.
- Powerful spells cost lots of fatigue, so a caster in heavy armour may manage only one or two casts (M).
- What is on sale is limited: CA found Brettle's wizard sold only Body and Fatigue spells for Humans and Elves, usable only in combat.
- **Casting needs empty hands**, according to a CA commenter — the CRPG Addict could not find the Magic icon in combat until he learned this [Reported].

Syllable tables and worked examples are in [7.5](#75-magic-syllables).

### 4.6 Money and services

- **Gold belongs to each character** and cannot be passed between them; only items can be given (M, V, CA).
- **Inns** save the party. Trollsbane (Brettle) costs 60 GC a character; prices elsewhere vary (CA paid 50–100). The free Broken Keg risks theft (M).
- **Abbeys** are the only way to heal wounds fully; the price depends on how badly hurt you are and varies by abbey. Brettle's is St. Paul's Abbey, north-east corner, run by Friar Huxley (M). **Wandering healers** met on the road heal for free — do not run from them (V, CA).
- **Pubs** sell meals; eat in to restore Nutrition, or take food in your pack to eat later from the equipment screen. Pack food is better than the field rations you carry automatically (M).
- **Selling**: almost any merchant buys almost anything from your pack (worn or carried items must be packed first) (M). Selling weapons taken from beaten foes earned CA more than quest rewards did.
- **Armour fitting**: large characters must have armour fitted (it must be worn first); fitting oversized armour also cuts its weight. Armour that is too small can never be fitted (M). CA found fitting adds 10–20 % to the price.
- **Horses** are sold at stables. The party travels at the pace of its slowest member, so buy one for everybody; some stables refuse some races (V).

### 4.7 Wilderness travel

- **Roads**: the ROAD icon walks you along the road; SIGNPOST turns you round (M).
- **Terrain**: plains are easiest, rocky hills hardest; mountains, lakes and seas are impassable; most rivers can be forded anywhere and make good routes (M).
- **Monsters by region**: big giant-kin (stone ogres, cliff trolls) are commonest in hills near mountains; magical creatures such as zombies and djinn in forests (M).
- **Weather**: rain and snow mean fewer encounters but tougher, more desperate monsters (M).
- **Food**: you never starve outdoors, but Nutrition falls, fastest in winter and slowest in late spring and early autumn (M). In practice the system barely bites: CA's Nutrition bar reset at every inn stay and never fell past a third, and a commenter says the seasonal-food rules do nothing noticeable [Reported].
- **Scaling**: several CA commenters say random wilderness encounters grow tougher as your characters rise in rank, while quest monsters stay fixed [Reported].
- **Entry points**: every town and quest site has one entry square; if you are not on it, you cannot go in (V). Quest sites only appear once you hold the quest (CA).
- Night forces camp; time does not seem to pass in towns (CA).

### 4.8 Talking and quests

- **LISTEN** gives rumours; any capitalised word is a topic. **MOUTH** lets you type a topic (M). Only the first four letters of a keyword seem to matter (CA [Reported]).
- When you say the right word, the NPC offers the quest; answering **No** refuses it (V).
- **Only one party member needs to hold a quest** for the party to do it — but that character must be present. V suggests having everyone accept it.

---

## 5. Walkthrough

> Full spoilers from here on.

### 5.1 How every quest works

1. Get the quest giver's keyword (often from the reward of a previous quest) and accept.
2. Ask around to learn where the item is; quest sites appear on the wilderness map only once you hold the quest (CA).
3. Travel there, step onto the site and answer **yes** to "Will you partake?" (V).
4. **Count the enemies** in the opening message — that is how many you must defeat (V, CA).
5. Either **kill them all** (the battle ends and the item is in the loot), or **grab the item** (it shows as a sword on the map), carry it back to the square where you entered and answer yes to fleeing. The second way gives up the battle's experience, and fleeing with the Panic icon anywhere else fails the quest (V; CA and a commenter used the same trick).
6. **Put the quest item in a backpack pocket** straight away — anything in hand can be dropped if you flee a later fight (V).
7. Return to the giver. The completion message appears **once**, as you step into their house — **save at an inn first** so you can reread it, because it holds the next clue (V). You receive a medal; MEDAL shows progress.

The order below is V's numbering. Several groups can be tackled in any order, but the later quests form a single chain (CA).

### 5.2 Quest overview

| # | Giver (where) | Say | Item | Enemies | Site | Reward |
|---|---|---|---|---|---|---|
| 1 | Stephanie (Brettle) | GAVEL | Gavel | Ruffians | River Passing at the Great Wood | Code word **Kydar** |
| 2 | Stephen (Brettle) | STANDARD | Guild standard | Bandits | Krell Way | Code word **Aklom** |
| 3 | Hegissa (Brettle) | KNIGHT | Quill | Ghouls | Klvar Wood | Code word **Moram** |
| 4 | Mayor Benjamin (Brettle) | KAM | Truth Sword | Goblins | South coast by Usip Wood | **Truth Sword** |
| 5 | Biblik the Sage (Htron) | (talk) | Gold crown | Binderaks | Keep on the Tegal River | **Flying Cloak** |
| 6 | Sam the Hermit (Htron) | STOD | Parth oil | Brigands | Fortress by Berthand's Bay | Ask the pirates about NOBJOR |
| 7 | Pegleg (pirates' house, W of Stone Island) | NOBJOR | Ship's wheel | Hobgoblins | Erwenwald | A map |
| 8 | Scotty (next door to Pegleg) | MAP | Pirate hat | Sylphs | Prazen Point | Seek "T.D." |
| 9 | Tulliana Daverland (Htron) | MAP | Iron chest | Minotaurs | Ebbwater | Red ring |
| 10 | Belinda Goldenhair (Olanthen) | (talk) | Golden necklace | Orcs | Mountain of Lorr | Magic ingot |
| 11 | Orofin (Poitle's Lock) | (talk) | Wand | Skeletons | Southern river toward Pauper Valley | Say GOLD to Sedfrey |
| 12 | Sedfrey (Poitle's Lock) | GOLD | Coat of arms | Thugs | Centre of Tegal Forest | **Courage Coat** |
| 13 | Milinya (Thimblewald) | (talk) | Oil of changeling | Muck things | Downing Swamp | The spy's name, **Delmor** |
| 14 | Trimrose (Thimblewald) | DELMOR | Cloak | — | Karg Hill (site at Northwald) | Say FOLLIES to Yardley |
| 15 | Keldinarr, the Kelden (Thimblewald) | VIAL | Vial | — | Windy Run | Say SCALFETH to the warrior soul |
| 16 | Ballaster (Krag Keep) | SCALFETH | Millet | Mist giants | Wesswald | **Deathblade**; say RHORDING at the Fostering |
| 17 | Dunnigen (the Fostering, N Tegal Forest) | RHORDING | Golden chalice | Ogres | The Darkwood, S of Krell Swamp | Say INTHOS at the Hobe |
| 18 | Lord Stiveron (Hobean Keep) | INTHOS | Hidden staff | Stone ogres | SE end of the Downing Mountains | **Speed Boots** |
| 19 | Rodrigard (Sheller Bridge) | BRYOR | Wristband | Ettins | Sheller Ridge | Ask Aurin about GREY |
| 20 | Aurin (next door) | GREY | (never named by the game, CA) | Djinn | Thanakesh Hills | Tell the main guard Aurin sent you |
| 21 | Sheller Elite Guard | AURIN | Shade Ring | Cliff trolls | Westwash | Say SILVER KNOT to Norgan |
| 22 | Lord Norgan (Shellernoon) | SILVER KNOT | Ward | Sledges | Sodden Hills | **Shade Ring**; "seek Dundle" (a bug — see 5.3) |
| 23 | Denswurth (Olanthen) | NORGAN | Statuette | Trolls | Missip Valley, S of the Mytrone Hills | **Great Shield** |
| 24 | Dundle (Assembly Building, Olanthen Barrier) | SEGGALLION | — | Cyclopes | Ghor Hills | The ending; then a black ingot from Dundle |

Sources: V for the whole chain. CA independently confirms quests 1–6 and 9–12 in detail (including the code words KYDAR and AKLOM, the keyword STOD and the enemies of quests 5 and 6), the ettins of quest 19, the rewards of quests 16 and 18, and quests 20–24 (keywords SEGGALLION and NORGAN, the Norgan/Dundle bug). Quests 7, 8, 13–15 and 17, and the keywords for quests 16–19, rest on V alone.

### 5.3 Quest by quest

#### Brettle (quests 1–4)

**1. The gavel.** Stephanie wants the gavel ruffians stole and carried into the Tantowyn. Leave Brettle and follow the River Passing for about a day to where it enters the Great Wood (V); Johnathon the weaponsmith also says they followed the River Passing (CA). There are eight ruffians and they are weak; the gavel lies inside a building in their camp (CA). Reward: the code word **Kydar** — note its first letter (V; CA: the aldermen's password).

**2. The standard.** Stephen's guild standard (CA: the Guild of Knights') was taken by bandits who went north. Follow the road north to the three-way junction with the broken tower, turn left onto the **Krell Way** and walk until a message tells you that you have found them — the bandits' hideout has no map icon (CA). Bandits are hard to hit, so good Foresight helps (V). CA counted twelve, and the standard only turned up in the loot after the last one fell. Reward: **Aklom** (V, CA).

**3. The quill.** Hegissa is a witch (she darkens the room with "Dum'ak", CA); ask her about **KNIGHT**. Thieves took her magic quill into **Klvar Wood**, south-east of Brettle: go along the Sheller Road for a day, then south into the wood. Ghouls guard it; CA found their camp west of the tree house of the elven bow master. Reward: **Moram** (V).

**4. The Truth Sword.** Take the first letters — K, A, M — to Mayor **Benjamin** (CA describes the three words as a password). He asks for the Sword of Truth, stolen by goblins on the south coast near Usip Wood (V). The goblins hide in caves there; lure them out into ambushes rather than following them in (CA). He lets you keep it: **4–32 damage and very light**. No master trains it as such, so it hits poorly against highly skilled foes, though a high Greatsword skill helps a little; it is excellent in the arena (V). CA confirms it is a greatsword, better than the ordinary one.

#### Htron and the pirates (quests 5–9)

**5. The crown.** Talk to **Biblik the Sage** in Htron (CA calls him a Kelden). The gold crown is in a keep somewhere near the middle of the **Tegal River** (V, CA). Its guards are **binderaks**, monkey-like creatures that move three times per round; ambush them, and remember that a well-timed Berserk can kill one outright (CA). Reward: the **Flying Cloak**, which lets any wearer fly in combat like a Kelden (V, CA). CA used it to let an archer escape minotaurs across water.

**6. The parth oil.** Ask **Sam** (CA: "Sam the Hermit", an elf researching reanimation) in Htron about **STOD**. Yommel in Brettle knows where the oil went (CA): brigands hold it in a fortress by **Berthand's Bay** on the far south coast. CA found this the hardest early fight — the brigands would not walk into ambushes, preferred to shoot from range and fled into corners when losing. Sam then tells you to ask the pirates about **NOBJOR** ("Nobjor's Treasure") (V, CA).

**7. The ship's wheel.** The pirates live in a small house **west of Stone Island**. Ask **Pegleg** about NOBJOR. Hobgoblins hold his wheel in **Erwenwald**, just north of the house. He pays with a **map** (V).

**8. The pirate hat.** Take the map next door to **Scotty** and ask about **MAP**. Sylphs (water elementals) hold his hat at **Prazen Point**. Use the terrain to shoot at them where they cannot reach you (V). CA's sylph battle was on an island and he ran out of arrows — bring several archers. Scotty tells you to find someone with the initials **T.D.** (V).

**9. The iron chest.** T.D. is **Tulliana Daverland** in Htron; ask about **MAP**. Minotaurs have built a keep over the chest at **Ebbwater**. They are slow but can knock a character out in one blow (V, CA). CA's party started split between four points of the map, two characters alone; he won on the fourth attempt against 12 minotaurs, and suggests aiming at legs (it reliably connects against dodgers) and using flying characters to escape. V advises softening them with spells first. Reward: a **red ring** (V; CA found it had no noticeable effect).

#### Olanthen (quest 10)

**10. The golden necklace.** **Belinda** (CA: Belinda Goldenhair) in Olanthen sends you to the **Mountain of Lorr** to the east, where orcs hold her necklace (V); CA's recovered item turned out to be a "ruby choker". Reward: a **magic ingot** — forge it into a weapon at a weaponsmith or sell it (V, CA). The smith asks for a name *before* you see what the weapon is; CA's became a halberd. Players have struggled to find this site: a CA commenter reports reaching it from the **bottom-left corner of the nearby outpost by moving diagonally down-left with numeric-keypad 1 (End)** along a one-pixel path into the hills [Reported].

#### Poitle's Lock (quests 11–12)

**11. The wand.** **Orofin** wants the wand (CA: needed against a sea serpent). Of the two rivers outside town, follow the **southern** one toward Pauper Valley; skeletons wait in single-file caves. They are easy — they tend to fall apart from exhaustion if they move much (V, CA). Reward: say **GOLD** to Sedfrey (V).

**12. The coat of arms.** Ask **Sedfrey** about **GOLD**. Thugs (CA counted eight) took his coat of arms to the **centre of Tegal Forest**. Reward: the **Courage Coat** — wear it before facing trolls and giants ([4.4](#44-fear-and-the-courage-coat)) (V, CA).

#### Thimblewald chain (quests 13–15)

**13. The oil of changeling.** **Milinya** in Thimblewald sends you to the **Downing Swamp**, east of town; the site is easy to find. The muck things look worse than they fight. Reward: the spy's name, **Delmor** (V).

**14. The cloak.** Tell **Trimrose** the name **DELMOR**. The cloak is in the **Karg Hill**; the site itself is at **Northwald**. Reward: say **FOLLIES** to **Yardley**, who in turn tells you to talk to the Kelden (V).

**15. The vial.** Ask **Keldinarr** (the Kelden) in Thimblewald about **VIAL**; the site is at **Windy Run**. Reward: say **SCALFETH** to the "warrior soul" (V).

#### Krag Keep, the Fostering and the Hobe (quests 16–18)

**16. The millet.** The warrior soul is **Ballaster** at **Krag Keep**; say **SCALFETH**. Mist giants hold the millet at **Wesswald**, along corridors one person wide, so you fight them one at a time: put your best melee fighter in front, archers and casters behind. You need high weapon skill, and a spell or two that raises skill helps (V). Mist giants cause fear, so the front fighter should wear the Courage Coat (CA commenter). Reward: Ballaster's **Deathblade** (5–27 damage, V; CA calls it a magic halberd), and the word **RHORDING** for the Fostering (V).

**17. The golden chalice.** The Fostering is in the north of the Tegal Forest; **Dunnigen** sends you to the "Wood of Dream" — **the Darkwood**, south of Krell Swamp — where ogres hold the chalice. Use the same one-at-a-time tactics as for the mist giants. Reward: say **INTHOS** at the Hobe (V).

**18. The hidden staff.** **Lord Stiveron** at Hobean Keep sends you to the **south-eastern end of the Downing Mountains**. Stone ogres are tough; use spells or high skill. Reward: **Speed Boots** (V) — four squares of movement per round instead of two (CA).

#### The Sheller chain (quests 19–22)

These must be done in order; each reward names the next contact (CA).

**19. The wristband.** Tell **Rodrigard** at **Sheller Bridge** **BRYOR**. Ettins hold the wristband on **Sheller Ridge**. They hit hard, disable limbs and knock weapons away; CA had to come back later. Reward: talk to **Aurin** about **GREY** (V).

**20. Aurin's errand.** Aurin lives next door (CA: "Aurin the Stalwart", outside Shellernoon). Djinn have stolen something of his — the game never says what (CA) — and taken it to the **Thanakesh Hills**; CA describes the site as a long, narrow bridge leading to a small village. Reward: tell the main guard Aurin sent you (V).

**21. The Shade Ring.** Tell the **Sheller Elite Guard** that Aurin sent you. Cliff trolls hold the **Shade Ring** at **Westwash**; you need the Courage Coat. Reward: say **SILVER KNOT** to **Norgan** (V).

**22. The ward.** **Lord Norgan**, lord of Shellernoon, wants the ward from the **Sodden Hills**. On entry **the party is scattered** — V says into six separate groups; CA found a maze with only one path to the exit, characters starting in different places (one alone in a dead end) and the last sledge waiting at the exit. Strike sledges' **heads** — which needs tall fighters (V). CA spent four hours mapping the maze; a commenter simply ran for the item. Reward: Norgan gives you the **Shade Ring** (it makes monsters struggle to see the wearer, CA) and tells you to "seek the black Dwarf, **Dundle**" (V, CA).

> **Bug.** Norgan's hint is wrong. Dundle will not help yet. The next contact is **Denswurth in Olanthen**: say **NORGAN** to him (CA, confirmed by commenters; one reader never finished the game because of this).

#### Olanthen finale (quests 23–24)

**23. The statuette.** **Denswurth** sends you to the **Missip Valley**, south of the Mytrone Hills, where trolls hold the statuette. They frighten anyone without the Courage Coat (V). CA found three trolls on a rampart that only a **flying** character (Kelden, or anyone with the Flying Cloak) could reach. Reward: the **Great Shield** — strong protection, little weight; its pattern can be redrawn with "Edit Shield" (V, M).

**24. Seggallion.** With all 23 medals, find **Dundle** at the **Assembly Building** in the **Olanthen Barrier**, outside the Mountains of Lorr, and ask about **SEGGALLION** (V, CA). He sends you to the **Ghor Hills**, where cyclopes hold the knight. CA found about half the cyclopes in a field near the start and the rest strung out along a long mountain corridor, where only a few of your fighters can engage at once. Win, and a multi-screen ending follows: Seggallion is freed, warns you about Pildar and hints that the next adventure would be finding the Duke (CA). V says he gives you his shackles as proof; return to Dundle (the "black dwarf") for one more reward — a **black ingot** that forges into a 3–36 damage weapon (V; CA got a magic ingot and forged a battle axe).

---

## 6. Maps

### 6.1 About the maps

The trainer's generated cluebook includes ten "schematic" town maps (`docs/maps/KnightsOfLegend/`). **They are not used here.** Their code (`KnightsOfLegendTrainer/src/.../Game/AreaData.cs`) contains hand-typed 12 × 12 grids with no source, and they contradict the manual — for example they put an arena and a "White Pearl Guild" inside Brettle, whereas the arena is days north of town and Brettle's mage works from a tower in its north-west corner. No map in this guide is drawn from them.

V's original solution came with a quest-location map, but that map is not part of the text copies in circulation, and no other published map of Ashtalarea with a stated source was found (see [section 10](#10-sources) for the sites that could not be read). Note too that many keeps and towns — some with important trainers — are not marked on the in-game map at all (CA commenters), so ask townsfolk for directions. What follows is a **text gazetteer** built only from the manual and the walkthroughs; it gives directions, not geometry.

### 6.2 Brettle directory (from the manual's guided tour)

| Place | Where | Who / what |
|---|---|---|
| Trollsbane Inn | Centre of town; your starting point | Elmu Trollhewer; 60 GC per character, safe |
| Lonely Page Pub | Near the Trollsbane | Meals |
| Stable | South down the main street from the inn, then a few steps west of the junction | Horses (no dwarves, CA) |
| Ludeman Armorers | Continue west, jog north to a three-way junction; the house to the west | Armour, fitting, three sizes of shield |
| St. Paul's Abbey | North-east corner | Friar Huxley, "the Dancing Friar"; healing |
| Astimiah Eckhart's tower | North-west corner | White Pearl spells and spell modification |
| Fortress of Brettle | East edge of town | Hvrad Myth, weapons master |
| Broken Keg Inn | Near the town gate | Free lodging, thieving customers |
| Town gate | West wall, near the north edge | Way out to the wilderness |

CA lists two weapon shops and a bow shop as well; the manual mentions that a Pyar elf runs a shop in Brettle.

### 6.3 Overland gazetteer

Directions as given by the sources; "M (history)" means the manual's history chapter, which describes real map features.

| Place | Location and notes | Source |
|---|---|---|
| Brettle | Below the Pass of Tyme, the only way east through the Mountains of Tyme | M (history) |
| Three-way junction / Fistan's tower | North of Brettle on the north road; a broken tower where the dwarf Fistan Stockhard trains | V, CA |
| Krell Way | The left turn at the three-way junction; a road through the northern swamplands, with Nigel Gulliam's building along it near the Hobe | V, M |
| Arena | About two days north of the junction, beside the road | V, CA |
| Klvar Wood | South-east of Brettle: a day along the Sheller Road, then south | V |
| Great Wood / Tantowyn | About a day from Brettle along the River Passing | V |
| Shellernoon | Fortress town on Lake Eyren, facing Pildar's Dark Tower on its island; Sheller Ridge and Sheller Bridge nearby | M (history), V |
| Sodden Hills | South side of Lake Eyren | M (history) |
| Htron | North coast, on Anchoring Bay | M (history) |
| Stone Island / pirates' house | Pirates live west of Stone Island; Erwenwald lies just north of the house | V |
| Prazen Point | West coast; Olegar Bay a few miles north of it | M (history) |
| Poitle's Lock | Mouth of the Westwash and Enchanted rivers; two rivers outside town, the southern one leading to Pauper Valley | M (history), V |
| Thimblewald | Near the River Downing, raided by the barbarians of the Krag to the north-west; Downing Swamp lies east of town | M (history), V |
| The Hobe (Hobean Keep) | In the Mytrone Hills; one of the Duke's first highways ran there from Brettle, and river trade runs along the Tradewater between the two | M (history) |
| The Darkwood | South of Krell Swamp | V |
| Tegal Forest | The Fostering in its north, Monvin the Elder at "The Portal", thugs' hideout at its centre | V |
| Plains of Lintle | South-east plains holding the six elven woods; Usip Wood on their eastern edge | M (history) |
| Olanthen | Town ringed by a horseshoe of hills (the Olanthen Barrier); Mountain of Lorr to the east | M (history), V |
| Missip Valley | South of the Mytrone Hills | V |
| Ghor Hills | North, home of the Ghor dwarves; a road links them to Brettle and Htron | M (history), V |
| Berthand's Bay | Southern Ashtalarea | V |

---

## 7. Reference

### 7.1 Character classes

Average starting statistics and equipment from the manual's class table (S = Strength, Q = Quickness, Sz = Size, H = Health, F = Foresight, C = Charisma, I = Intellect). The manual's averages look low compared with real rolls (CA). Weapon entries are *offensive / defensive* skill; the one starting skill CA reported (his Dark Guard's Mace 12/5) matches the table. The Olanthan Hunter's and Tegal Amazon's Self Bow figures, garbled in the text transcription of the manual, were read from a scan of the printed DOS manual (class table; the Olanthan Hunter on p. 49, the Tegal Amazon on p. 50): both start at **Self Bow 10**.

| Class | S | Q | Sz | H | F | C | I | GC | Starting weapon skills |
|---|---|---|---|---|---|---|---|---|---|
| **Human male** | | | | | | | | | |
| Krag Barbarian | 80 | 60 | 74 | 73 | 66 | 60 | 60 | 1,500 | Great Sword 10/5, Halberd 5/5 |
| Drezin Ranger | 73 | 66 | 68 | 66 | 66 | 66 | 66 | 1,500 | Broadsword 10/7, Long Bow 10 |
| Krell Warrion | 66 | 60 | 68 | 80 | 60 | 60 | 60 | 1,500 | Battle Axe 12/10 |
| Hobean Squire | 66 | 66 | 73 | 73 | 66 | 66 | 66 | 2,000 | Broadsword 12/5, Self Bow 5 |
| Dark Guard | 66 | 66 | 73 | 73 | 66 | 66 | 66 | 2,000 | Mace 12/5, Light Crossbow 5 |
| Shellernoon Watchman | 66 | 66 | 74 | 66 | 66 | 66 | 66 | 1,500 | Battle Axe 10/7, Long Bow 7 |
| Lintle Plainsman | 53 | 73 | 66 | 63 | 53 | 66 | 73 | 1,500 | Long Bow 12, Longsword 5 |
| Olanthan Hunter | 53 | 80 | 68 | 60 | 73 | 73 | 66 | 1,500 | Self Bow 10, Long Spear 7/5 |
| Brettle Regular | 66 | 66 | 68 | 66 | 66 | 66 | 66 | 3,000 | Long Spear 10/5, Battle Axe 10/10 |
| Duke's Highwayman | 66 | 53 | 72 | 73 | 53 | 60 | 60 | 1,500 | Warhammer 12/7, Longsword 5 |
| Htron Pirate | 66 | 66 | 68 | 73 | 60 | 73 | 73 | 3,000 | Scimitar 12/7, Self Bow 7 |
| Poitle Rogue | 53 | 80 | 68 | 60 | 66 | 60 | 66 | 3,000 | Longsword 10/10, Self Bow 5 |
| **Human female** | | | | | | | | | |
| Ghor Tigress | 60 | 73 | 66 | 60 | 60 | 73 | 66 | 1,500 | Halberd 12/10, Longsword 7/5 |
| Tegal Amazon | 66 | 60 | 68 | 66 | 60 | 66 | 60 | 1,500 | Broadsword 10/10, Self Bow 10 |
| Olanthan Huntress | 53 | 80 | 68 | 60 | 60 | 73 | 66 | 1,500 | Long Bow 12, Short Spear 7/7 |
| Lintle Plainswoman | 46 | 73 | 64 | 60 | 46 | 73 | 73 | 1,500 | Long Bow 10, Longsword 12/7 |
| **Elf male** | | | | | | | | | |
| Brekland Elf | 56 | 80 | 64 | 53 | 60 | 66 | 66 | 1,500 | Longsword 12/5 |
| Klvar Elf | 46 | 66 | 64 | 50 | 46 | 73 | 73 | 1,500 | Longsword 12/5 |
| Melod Elf | 60 | 73 | 61 | 53 | 53 | 73 | 73 | 1,500 | Longsword 12/5 |
| Pyar Elf | 66 | 66 | 65 | 53 | 66 | 66 | 66 | 1,000 | Elf Bow 15 |
| Thism Elf | 53 | 86 | 62 | 53 | 53 | 60 | 66 | 1,500 | Longsword 12/5 |
| Usip Elf | 50 | 66 | 58 | 53 | 46 | 60 | 73 | 200 | Elf Bow 25 |
| **Elf female** | | | | | | | | | |
| Brekland Elf | 50 | 86 | 61 | 60 | 53 | 66 | 66 | 1,500 | Long Bow 12 |
| Klvar Elf | 46 | 73 | 61 | 56 | 46 | 73 | 73 | 1,500 | Long Bow 12 |
| Melod Elf | 60 | 80 | 58 | 60 | 46 | 73 | 66 | 1,500 | Long Bow 12 |
| Pyar Elf | 60 | 73 | 61 | 60 | 53 | 66 | 66 | 1,000 | Elf Bow 15 |
| Thism Elf | 46 | 93 | 60 | 60 | 46 | 60 | 66 | 1,500 | Long Bow 12 |
| Usip Elf | 46 | 73 | 56 | 60 | 46 | 60 | 73 | 200 | Elf Bow 25 |
| **Dwarf (male only; Ghor / Mytrone names)** | | | | | | | | | |
| Ghor Digger / Mytrone Tunneler | 73 | 53 | 52 | 66 | 53 | 60 | 66 | 3,000 | Short Spear 12/7 |
| Ghor Spiderguard / Mytrone Ratguard | 60 | 73 | 54 | 66 | 60 | 66 | 66 | 1,500 | Battle Axe 12/7 |
| Ghor Trollbane / Mytrone Orcbane | 66 | 66 | 56 | 73 | 73 | 73 | 66 | 1,500 | Warhammer 12/7 |
| Ghor Militia / Mytrone Levie | 66 | 60 | 56 | 80 | 66 | 66 | 73 | 1,500 | Battle Axe 5/5, Light Crossbow 10 |
| **Kelden (male only)** | | | | | | | | | |
| Cliff Guard | 80 | 46 | 80 | 60 | 53 | 60 | 60 | 1,250 | Great Sword 10/10 |
| Rock Ranger | 60 | 46 | 82 | 80 | 53 | 60 | 66 | 1,250 | Long Bow 12 |
| Far Seeker | 73 | 53 | 86 | 73 | 60 | 60 | 73 | 1,250 | Great Sword 5/5, Long Bow 5 |

### 7.2 Weapons, armour and shields

**Melee weapons** (M). "Enc" is encumbrance — it sets the fatigue cost of attacking with the weapon.

| Weapon | Attacks allowed | Enc | Damage | Hands |
|---|---|---|---|---|
| Dagger | Hack / Thrust | 10 | 2–4 | 1 |
| Club | Hack / Slash | 15 | 1–6 | 1 |
| Shortsword | Hack / Thrust | 20 | 2–6 | 1 |
| Hand Axe | Hack / Slash | 25 | 3–6 | 1 |
| Quarterstaff | All | 25 | 2–7 | 1 |
| Scimitar | Hack / Slash | 25 | 1–8 | 1 |
| Longsword | All | 35 | 1–8 | 1 |
| Broad Axe | Hack / Slash | 30 | 3–9 | 1 |
| Mace | All | 40 | 4–9 | 1 |
| Broadsword | All | 40 | 3–10 | 1 |
| Short Spear | All | 40 | 2–11 | 1 |
| Battle Axe | All | 40 | 1–12 | 1 |
| Heavy Maul | Hack / Slash | 45 | 2–12 | 1 |
| Warhammer | Hack / Slash | 50 | 3–13 | 1 |
| Long Spear | All | 55 | 4–13 | 2 |
| Morningstar | Hack / Slash | 55 | 4–14 | 2 |
| Halberd | All | 60 | 4–15 | 2 |
| Bastard Sword | Hack / Slash | 60 | 3–17 | 2 |
| War Maul | Hack / Slash | 62 | 3–18 | 2 |
| Great Hammer | Hack / Slash | 66 | 4–19 | 2 |
| Flail | Hack / Slash | 70 | 5–20 | 2 |
| Great Axe | Hack / Slash | 70 | 2–24 | 2 |
| Great Sword | Hack / Slash | 75 | 3–24 | 2 |

**Missile weapons** (M; all two-handed)

| Weapon | Enc | Damage | Note |
|---|---|---|---|
| Self Bow | 30 | 2–13 | |
| Long Bow | 40 | 1–20 | |
| Elf Bow | 40 | 3–22 | Sold in Htron (V); master needs skill 15+ |
| Light Crossbow | 50 | 6–16 | LOAD before each shot |
| Heavy Crossbow | 70 | 8–23 | LOAD before each shot |

**Shields** (M)

| Shield | Enc | Defence bonus |
|---|---|---|
| Small (Buckler) | 20 | 20 % |
| Medium (Target) | 40 | 30 % |
| Large (Kite) | 60 | 40 % |

**Armour** (M). Listed lightest to heaviest; encumbrance per piece, and the weight scales with the wearer's Size.

| Armour | Head enc | Torso enc | Legs enc | Protection |
|---|---|---|---|---|
| Fur | 6 | 54 | 36 | 1–6 |
| Cloth | 5 | 45 | 30 | 1–6 |
| Leather | 8 | 72 | 48 | 2–7 |
| Cuirbolli (boiled leather) | 10 | 90 | 60 | 3–8 |
| Ringmail | 10 | 90 | 60 | 4–9 |
| Scalemail | 12 | 108 | 72 | 5–10 |
| Brigandine | 15 | 135 | 90 | 6–11 |
| Chainmail | 15 | 135 | 90 | 7–12 |
| Platemail | 20 | 180 | 120 | 7–17 |

On the manual's figures, Chainmail weighs the same as Brigandine but protects better, Ringmail the same as Cuirbolli but protects better, and Cloth is lighter than Fur for equal protection. The manual gives no prices, so check the shop before deciding.

### 7.3 Weapons masters

From V's survey of the masters he found; CA commenters independently report the same caps for Elf Bow (70, needs 15), Mace and Dagger (60), Shortsword and Self Bow (55), War Hammer (50), Greatsword (30), Halberd (45) and Scimitar (95 via two trainers). The ranges are the skill band each master teaches (a lower bound above 0 is a **minimum skill** you must already have; "> n" means V only knew it started above n). The manual's own description of Hvrad Myth (Long Spear, Long Bow, Longsword, Battle Axe) does **not** match V's in-game list; trust what Hvrad actually offers you.

| Master | Where | Weapons and bands |
|---|---|---|
| Hvrad Myth | Fortress of Brettle | Longsword 0–30, Broadsword 0–30, Short Spear 0–30, Battle Axe 0–30 |
| Fistan Stockhard | Tower at the three-way junction north of Brettle | Broad Axe 0–45, Hand Axe 0–45, Heavy Crossbow 0–45, Great Axe 0–45 |
| Zachary Bladeshure | A residence in Htron (refuses Kelden, per a CA commenter) | Scimitar 46–95, Greatsword 0–30, Shortsword 0–55, Bastard Sword 0–45 |
| Mornag the Merciless | Htron Training Grounds (refuses Kelden) | Scimitar 0–50, Mace 0–60, Light Crossbow 0–55, War Hammer 0–50 |
| Monvin the Elder | "The Portal", Tegal Forest | Halberd > 45, Morningstar > 55, Flail (unknown), Broadsword > 30 |
| Nigel Gulliam | Building on the Krell Way near the Hobe | Club 0–45, Halberd 0–45, Great Hammer 0–45, Quarterstaff 0–45 |
| Kelmore Stratsmoth | Shellernoon | Long Spear 0–25, Morningstar 0–55, War Maul 0–25, Heavy Maul 0–45 |
| Rhunholland | Rhun Manor, Olanthen | Longsword > 30, Broadsword > 30, Bastard Sword > 45, Greatsword > 30 |
| Tyrolliar Cellana | Klvar Tree House, Klvar Wood | Self Bow 0–55, Elf Bow 15–70, Long Bow 12–35, Dagger 0–60 |

Planning notes:

- **Scimitar** is the only weapon with a band reaching 95: train 0–50 with Mornag, then (once at 46+) 46–95 with Zachary.
- **Elf Bow** needs 15 before Tyrolliar will teach it; **Long Bow** needs 12 (start with a class that has it).
- **Greatsword** past 30, **Longsword/Broadsword** past 30 and **Bastard Sword** past 45 go to Rhunholland in Olanthen.
- V warns that the game was built for expansions and some skills simply have no master in Ashtalarea beyond a certain level.

### 7.4 Ranks

Twenty-five ranks (M); the skill-point allowance is 20 × the rank number (V).

| # | Rank | # | Rank | # | Rank |
|---|---|---|---|---|---|
| 1 | Peasant | 10 | Common-Courtier | 19 | Squire-Adept |
| 2 | Peasant-Serf | 11 | Gentle | 20 | Squire-Candidate |
| 3 | Peasant-Laborer | 12 | Gentle-Wanderer | 21 | Knight |
| 4 | Peasant-Freedman | 13 | Gentle-Adventurer | 22 | Knight-Errant |
| 5 | Peasant-Tradesman | 14 | Gentle-Hero | 23 | Knight-Commander |
| 6 | Common | 15 | Gentle-Armiger | 24 | Knight-Marshal |
| 7 | Common-Apprentice | 16 | Squire | 25 | Knight-Baronet |
| 8 | Common-Journeyman | 17 | Squire-Initiate | | |
| 9 | Common-Master | 18 | Squire-Novice | | |

### 7.5 Magic syllables

All from the manual.

| Race (first syllable) | | Stat (second) | | Severity | | Range | | Duration | |
|---|---|---|---|---|---|---|---|---|---|
| Human | DAY | Strength | DAN | Insignificant | R | Close (touch) | ON | Minimal | A |
| Elf | AR | Quickness | VA | Moderate | L | Long | YR | Short | E |
| Dwarf | TYA | Foresight | DA | Serious | W | | | Medium | I |
| Kelden | KEL | Intelligence | VOR | Great | Y | | | Long | O |
| Elemental | VON | Fatigue | TWE | Tremendous | F | | | Longest | U |
| Giant | KUM | Offensive skill | KUT | | | | | | |
| Legendary | VAR | Defensive skill | AND | | | | | | |
| Undead | VOR | Body (wounds) | NA | | | | | | |

**Subclass suffixes** (the last syllable). Humans, Elves, Dwarves and Kelden always use `TA`. A spell also affects every creature listed *above* its target in the same family (V), so the bottom entry covers the whole family.

| Elementals | | Giants | | Legendary | | Undead | |
|---|---|---|---|---|---|---|---|
| Golem | MU | Goblin | MU | Minotaur | MU | Gremlin | MU |
| Sylph | FE | Orc | FE | Muck Thing | FE | Ghoul | FE |
| Djinn | TI | Hobgoblin | TI | Lizarion | TI | Zombie | TI |
| Salamander | MI | Great Orc | MI | Blom | MI | Skeleton | MI |
| | | Troll | KO | Binderak | KO | | |
| | | Cliff Troll | RA | Sledge | RA | | |
| | | Hill Giant | A | Mist Grub | A | | |
| | | Ettin | UA | Walbar | UA | | |
| | | Ogre | KE | | | | |
| | | Stone Ogre | AT | | | | |
| | | Cyclops | LO | | | | |
| | | Mist Giant | RI | | | | |

**Worked examples** (M)

| Spell | Meaning |
|---|---|
| TYANAWONTA | Serious wound (or healing) to all Dwarves at close range |
| ARNALYRTA | Moderate healing (or wound) to an Elf at long range |
| KUMTWEYYRFE | Great change to an orc's fatigue at long range |
| KELDAYYRITA | Great change to a Kelden's Foresight at long range, medium duration |
| VORVORWYRAMI | Serious change to a skeleton's Intelligence at long range, minimal duration |
| KUMNAFYRKE | Tremendous wound to an ogre at long range |

The manual's appendix also lists syllables for Animal (AN), Dragon (DAK), Reptile (EN) and Spectre (KUN) without subclass tables; nothing in Ashtalarea is known to need them.

### 7.6 Creatures

Family membership comes from the manual's spell tables; "Met" is where the sources report fighting them.

| Creature | Family | Met | Notes |
|---|---|---|---|
| Ruffians, bandits, brigands, thugs, rogues | Human | Quests 1, 2, 6, 12; roads | Bandits and similar may strip a beaten party of everything (M); brigands keep their distance and shoot (CA) |
| Binderak | Legendary | Quest 5 | Monkey-like; moves three squares a round (CA); a commenter says they carry useful weapons |
| Gremlin | Undead | Early random encounters (CA) | |
| Goblin | Giant | Quest 4; wilderness | |
| Orc | Giant | Quest 10 | Strip beaten parties (M) |
| Hobgoblin | Giant | Quest 7 | |
| Troll | Giant | Quest 23 | Causes fear (V) |
| Cliff Troll | Giant | Quest 21; hills | Causes fear (V, CA) |
| Ettin | Giant | Quest 19 | Hits hard, disarms, disables limbs (CA) |
| Ogre | Giant | Quest 17 | |
| Stone Ogre | Giant | Quest 18; hills | Very tough (V) |
| Cyclops | Giant | Quest 24 | Final battle |
| Mist Giant | Giant | Quest 16 | Causes fear (CA); fight in single-file corridors (V) |
| Sylph | Elemental | Quest 8 | Water elementals (V) |
| Djinn | Elemental | Quest 20; forests | |
| Salamander | Elemental | — | Takes little loot (M) |
| Minotaur | Legendary | Quest 9 | Slow, one-hit knockouts (V, CA) |
| Muck Thing | Legendary | Quest 13 | Weak despite looks (V) |
| Sledge | Legendary | Quest 22 | Tree-eating giants (M flavour); weak point the head (V) |
| Walbar | Legendary | Northern forests (M flavour) | Tusked former sailors turned bandits |
| Ghoul | Undead | Quest 3 | |
| Skeleton | Undead | Quest 11 | Collapse from exhaustion; take little loot (M, V, CA) |
| Zombie | Undead | Forests (M) | |

### 7.7 Special items

| Item | From | Effect |
|---|---|---|
| Truth Sword | Quest 4 | 4–32 damage, very light; no trainer (V) |
| Flying Cloak | Quest 5 | Wearer can fly in combat (V, CA) |
| Map | Quest 7 | Quest token for Scotty (V) |
| Red ring | Quest 9 | No effect noticed (CA) |
| Magic ingot | Quest 10 | Forge into a weapon you name (the name does not change how it fights; CA's became a halberd whose power, a commenter says, follows Halberd skill) or sell (V, CA) |
| Courage Coat / Cloak of Courage | Quest 12 | Immunity to fear (V, CA) |
| Deathblade | Quest 16 | 5–27 damage (V); a magic halberd (CA) |
| Speed Boots | Quest 18 | Four squares per round instead of two (CA) |
| Shade Ring | Quest 22 | Monsters have trouble seeing the wearer (CA) |
| Great Shield | Quest 23 | Strong, light; pattern editable (V, M) |
| Black ingot | After quest 24 | Forges into a 3–36 weapon (V) |

### 7.8 People

| Person | Where | Role |
|---|---|---|
| Elmu Trollhewer | Trollsbane Inn, Brettle | Innkeeper |
| Ludeman brothers | Brettle | Armourers |
| Friar Huxley | St. Paul's Abbey, Brettle | Healer |
| Astimiah Eckhart | Tower, Brettle | Mage (White Pearl) |
| Hvrad Myth | Fortress of Brettle | Weapons master |
| Stephanie, Stephen, Hegissa, Mayor Benjamin | Brettle | Quests 1–4 |
| Fistan Stockhard | Tower north of Brettle | Weapons master; ex-Highwayman dwarf (CA) |
| Tyrolliar Cellana | Klvar Tree House | Bow master |
| Biblik the Sage, Sam, Tulliana Daverland | Htron | Quests 5, 6, 9 |
| Zachary Bladeshure, Mornag the Merciless | Htron | Weapons masters |
| Pegleg, Scotty | Pirates' house west of Stone Island | Quests 7, 8 |
| Belinda, Denswurth | Olanthen | Quests 10, 23 |
| Rhunholland | Rhun Manor, Olanthen | Weapons master |
| Dundle (the "black dwarf") | Assembly Building, Olanthen Barrier | Quest 24 |
| Orofin, Sedfrey | Poitle's Lock | Quests 11, 12 |
| Milinya, Trimrose, Keldinarr, Yardley | Thimblewald | Quests 13–15 |
| Ballaster ("the warrior soul") | Krag Keep | Quest 16 |
| Dunnigen | The Fostering, Tegal Forest | Quest 17 |
| Monvin the Elder | The Portal, Tegal Forest | Weapons master |
| Lord Stiveron | Hobean Keep | Quest 18 |
| Nigel Gulliam | Krell Way near the Hobe | Weapons master |
| Rodrigard, Aurin, the Sheller Elite Guard | Sheller Bridge | Quests 19–21 |
| Lord Norgan | Shellernoon | Quest 22 |
| Kelmore Stratsmoth | Shellernoon | Weapons master |

---

## 8. Tips & strategy

### Party management

- **Reroll** every character until the stats that matter for its job are high — it is free and unlimited (M).
- Give the **speaker** role to your highest-Charisma character before entering any shop or house (M).
- Keep **two weapons ready** on every fighter: one in hand, one on the belt (M). Missile users: bow in hand, melee weapon sheathed.
- **Specialise**: two weapons per character at most (M). A character spreading 500 skill points over four weapons ends up mediocre at all of them.
- **Spread the loot** so every character has something to sell — gold cannot be shared (CA).

### Combat

- **Read before you act.** Use an archer's FIRE targeting (or any attack targeting) to look at each enemy: you see its wounds and fatigue, and — if your Foresight/Intellect roll succeeded — its intended move. Press Space on a target to see its weapon and armour (M, V).
- **Counter what you see**: Jump against Low Shots, Duck against High Shots; Back Up when the attack is aimed at the middle; thrust at the square an enemy is about to step into (V).
- **Pick one target and one body area.** Concentrate the party on one enemy and keep hitting the same location: a red chest or head ends it, legs stop it jumping, arms stop it attacking (M, V; a CA commenter lists the same three routes). An enemy badly wounded and resting can be left to bleed (M).
- **Aim at legs** against enemies that keep dodging — CA found low attacks connected reliably.
- **Watch fatigue.** An unwounded fighter who has passed out is as useless as a dead one; step back and REST for a round when the bar is nearly red (M).
- **Ambush points**: doorways and bridges let you take enemies one at a time (CA). Quest maps are big, and enemies scatter into buildings and alleys; lead them to you instead of hunting (CA).
- **Shooting**: fire from tree squares, never across your own fighters or into a melee (M).
- **Flee correctly**: sheathe hand weapons first, then use the Panic icon. Bows and crossbows stay in hand (V, CA).

### Armour and encumbrance

- Start light: low-rank characters tire quickly in heavy armour unless their Endurance is very high (M). CA ran fighters in medium armour and elves in leather.
- **Dwarves** are the ones who can fight in plate (M, CA). **Kelden** who fly should stay light (M).
- Have armour **fitted**; if a character inherits oversized armour, fitting it still cuts the weight (M).

### Economy

- Early gold is tight: sell every captured weapon (CA). Later, once skills hit their caps and horses are bought, gold matters little (CA).
- Do not run from **wandering healers** — they save you an abbey bill (V, CA).
- Always save after a quest "whatever it costs" (CA): losing a fight before the next inn can cost you equipment.

### Common mistakes

- Leaving town with weapons in the backpack (M).
- Fleeing a quest battle with the item in hand — you drop it and the quest fails (V, CA).
- Joining a magic order before buying spells from the others (V, CA commenter).
- Expecting the Dundle lead after quest 22 to work — go to **Denswurth** (CA).
- Thinking you starve outdoors — you don't; Nutrition only costs Strength (M).

---

## 9. Cheats & exploits (no trainer needed)

Tags: **[Verified]** = confirmed by two independent sources (or the manual plus one other); **[Reported]** = one source only. Version: everything below concerns the DOS release unless noted; several community reports do not say which platform they played.

### 9.1 Built-in cheat codes, debug modes and launch switches

**No built-in cheat codes, debug menus or developer keys are known for Knights of Legend.** None appear in the manual or reference card, in the VOLUME solution, in The CRPG Addict's ten-post play-through or its comment threads (where the only "cheats" ever suggested are hex edits and emulator save states), on Cyberly's cheat page (which reproduces VOLUME's save-file edit), or in this repository's notes on the game. For this guide the text inside the DOS programs (`KOL.EXE`, `KOLTOWN.EXE`, `KOLBOOK.EXE`, `TITLE.EXE`, `MAKEMODE.EXE`) was also searched, and it holds no cheat, debug or developer wording. That is not proof: a hidden key with no message attached would not show up that way. Treat any "Knights of Legend cheat code" list you find elsewhere with suspicion. A second research pass ran web searches for cheats, exploits, bugs and copy protection: they returned only Cyberly's save-edit page and an unattributed AI-written "analysis" page, which is not used here.

What does exist:

| Switch / key | Effect | Tag |
|---|---|---|
| `kol e`, `kol t`, `kol c`, `kol h` | Start in EGA, Tandy, CGA or Hercules mode (CGA/Hercules need `makemode` first) | [Verified] (RC; `MAKEMODE.EXE` ships with the game) |
| Any key right after `kol` | Skips the title sequence | [Verified] (RC; M says Space skips the intro sequence) |
| Ctrl+Q | Quit to DOS at once, without saving | [Verified] (RC, V) |

### 9.2 Gameplay exploits and bugs

**Exploits**

| Exploit | How | Tag |
|---|---|---|
| **Moving gold between characters** | Gold cannot be given, but items can. Have a rich character buy an expensive item (plate armour is the usual choice), GIVE it to the poor character, who SELLs it. CA reports new armour sold back at its full purchase price in one post and "loses some money" in the next, so expect a small loss at some shops. | [Verified] (V, CA) |
| **Item duplication with a dummy character** | Characters are saved one by one, so a character who is not saved reverts to their last save. Make a dummy (Brettle Regular, Htron Pirate, Poitle Rogue and Digger/Tunneller all start with 3,000 GC), buy plate armour, collect it on the dummy, save **only the dummy** at an inn and Ctrl+Q. Reload with your real party plus the dummy, have the dummy GIVE everything to the party, and **do not save the dummy**. Sell the goods; the dummy still has them next time. V says it works for any item, including the Truth Sword and Courage Coat — keep one spare copy on the dummy in case you lose one fleeing. | [Reported] (V only) |
| **Grab-and-run quests** | On a quest map, pick up the quest item, walk back to your entry square and accept the offer to flee. The quest counts as done; you forfeit the battle's experience and loot. Fleeing with the Panic icon anywhere else does *not* complete it. | [Verified] (V; CA; a CA commenter ran straight for the ward in quest 22) |
| **Sheathe before fleeing** | Weapons sheathed on the belt are never dropped when the party flees; bows and crossbows stay in hand. Only weapons held in hand are at risk. | [Verified] (RC/M say readied weapons may be dropped; V and CA commenters JasonL, Clarco confirm sheathed weapons and bows are kept) |
| **Free healing** | Do not flee wandering healers met on the road; they heal for free. | [Verified] (M mentions them; V; CA) |
| **Doorway cover** | A character standing in a doorway is all but immune to arrows; tree squares also give cover, less reliably. Park archers in doorways during missile duels. | [Verified] (CA's own observation, seconded by commenter Clarco; M describes tree cover) |
| **Arena betting** | Party members not fighting in the arena may each bet up to 99 GC. Since losing an arena bout costs only the fighter's equipment, The CRPG Addict pointed out that sending in an unequipped fighter and betting against him could net close to 500 GC per bout. He did not try it, and the odds or payout are not documented. | [Reported] (CA, untested; a commenter called it gaming the system) |
| **Skeletons tire themselves out** | The quest 11 skeletons collapse from exhaustion if they move much; CA won the fight without striking a blow. Let them come to you. | [Verified] (V, CA) |
| **Foresight scouting with targeting** | Cycling the target cursor of a high-Foresight archer over every enemy shows each one's planned action before you commit orders — a full read of the enemy's turn. | [Verified] (M describes the mechanic; V and CA use it) |
| **One-family spells** | A spell aimed at the last subclass of a family hits the whole family, so one spell per family covers every giant, every undead, etc. | [Verified] (V; CA commenters Nathan Pym and PetrusOctavianus) |
| **Courage Coat changes random encounters** | A CA commenter, testing with DOSBox save states, found that wearing the Courage Coat swapped a fear-causing random encounter for an ordinary one (e.g. hobgoblins). | [Reported] (CA commenter PetrusOctavianus) |
| **"Secret Storm" club** | One player reports that after joining the **Secret Storm** order, trying to equip the order's necklace talisman made the game ask whether to "eat it here"; answering **No** turned it into a club named "Secret Storm" doing **1–600 damage**, good for one-hit kills. Platform not stated; the manual only says members receive a talisman they must wear. | [Reported] (CA commenter Quarex, 2019) |
| **Diagonal path to the orc quest** | The Mountain of Lorr site is reached via a one-pixel diagonal path from the outpost's bottom-left corner using numeric-keypad 1 (End); a later reader found diagonals unavailable in a C64 emulator. | [Reported] (CA commenter, 2020) |

**Bugs and documentation errors**

| Bug | Effect / workaround | Tag |
|---|---|---|
| **Norgan sends you to the wrong dwarf** | After quest 22 Norgan says to seek Dundle; Dundle has nothing to say until all 23 medals are earned. Go to **Denswurth** in Olanthen and say NORGAN to unlock quest 23. | [Verified] (V records Norgan's Dundle hint; CA and two commenters confirm the dead end and the Denswurth fix) |
| **Manual's class averages** | The "average" stats in the class table look like placeholders; real rolls run higher. | [Reported] (CA) |
| **Hvrad Myth's weapons** | The manual says he teaches Long Spear, Long Bow, Longsword and Battle Axe; V found him teaching Longsword, Broadsword, Short Spear and Battle Axe. | [Reported] (conflict between M and V) |
| **Name length** | The manual says four letters are shown; CA saw five. | [Reported] (CA) |
| **Unreachable training bands** | Some masters demand a minimum skill that no other master in Ashtalarea can give you — and race bans make it worse (Kelden cannot train Greatsword at all if Zachary refuses them). | [Verified] (V, CA) |
| **Hunger does little** | The manual's seasonal food and Nutrition system has almost no visible effect; the bar resets at inns. | [Reported] (CA author and commenter Nathan Pym) |
| **Bought weapons are equipped at once** | A newly bought weapon goes straight into the hand, so re-arrange bow and belt weapon afterwards. | [Reported] (CA) |

### 9.3 Save and file tricks

- **Back up your characters.** Everything lives in the `CHARDATA` file (a hard-disk install keeps it in the game folder; floppy players have a character disk). The reference card itself says any copy utility may be used to duplicate a character disk, so copying `CHARDATA` before a risky quest or the arena is legitimate save-scumming. [Verified] (RC, M; V and CA commenters describe save-scumming).
- **Save before turning in a quest.** The completion text, which contains the next clue, is shown once; save first so you can reload and reread it (V). [Reported]
- **Selective saving.** Resting asks about each party member; only the characters you pay for are saved. Combined with Ctrl+Q this lets you keep one character's progress and roll back another's — the basis of the duplication trick above. [Reported] (V; the per-character prompt is in M)
- **Rerolling.** Stats can be rerolled without limit at creation (M). [Verified] (M, RC)
- **Emulator save states.** DOSBox builds with save states (DOSBox-X has them built in; CA commenters used a patched DOSBox) let you snapshot mid-battle. One commenter used this to test the Courage Coat behaviour. Combat outcomes may not re-roll on reload; test it before relying on it. [Reported] (CA comments)
- **Speed.** If the game runs too slowly or too fast, adjust DOSBox cycles with Ctrl+F11 / Ctrl+F12. There is no difficulty setting in the game. [Reported] (CA commenter; standard DOSBox)
- **No quest-flag editing here.** A quest-status edit of `CHARDATA` circulates with the VOLUME solution; its own author warns that forcing quests to "complete" skips the rewards and the ending. That is file hacking and is left to the trainer.

For direct memory/save editing, see the [Knights of Legend trainer](../KnightsOfLegendTrainer/README.md).

---

## 10. Sources

**Confidence legend.** In section 9, **[Verified]** means two independent sources (or the manual plus one other) agree; **[Reported]** means one source only. Elsewhere, each fact is attributed inline with M, RC, V or CA. Where sources disagree, both versions are given.

**Primary documents (local copies of the original materials)**

- *Knights of Legend Player Manual* (Origin Systems, 1989) — character creation, the class table, statistics, the combat-round rules, weapons/armour tables, ranks, arena, magic language and spell tables, and the history of Ashtalarea.
- *Knights of Legend Player Reference Card*, IBM/Tandy/compatibles — installation, graphics modes and command-line switches, keyboard controls, icon reference, figure editor, saving.
- *Knights of Legend* manual, scan of the printed DOS manual (Origin Systems, 1989), class table pp. 48–50 — the source of the two Self Bow values in [7.1](#71-character-classes): <https://www.gamesdatabase.org/Media/SYSTEM/Microsoft_DOS/manual/Formated/Knights_Of_Legend_-_ORIGIN_Systems.pdf> (listed on <https://www.gamesdatabase.org/game/commodore-64/knights-of-legend>).

**Walkthroughs and play reports**

- "Solution to Knights of Legend" by VOLUME (benghai@iss.nus.sg), distributed as `knights.txt` and by The Spoiler Centre — the 24-quest chain with keywords, weapons-master survey, combat tips, money/duplication trick. Mirrors: <https://www.cyberly.org/game-cheats/pc-walkthroughs/knights-of-legend.html>, <https://www.cyberly.org/game-cheats/pc/knights-of-legend.html>
- The CRPG Addict, Knights of Legend series (2013) and reader comments:
  - <https://crpgaddict.blogspot.com/2013/03/game-94-knights-of-legend-1989.html>
  - <https://crpgaddict.blogspot.com/2013/03/knights-of-legend-sweet-taste-of-victory.html>
  - <https://crpgaddict.blogspot.com/2013/03/knights-of-legend-agony-and-ecstasy.html>
  - <https://crpgaddict.blogspot.com/2013/04/knights-of-legend-hardly-worth-bothr.html>
  - <https://crpgaddict.blogspot.com/2013/04/knights-of-legend-whos-monster.html>
  - <https://crpgaddict.blogspot.com/2013/05/knights-of-legenwait-for-itd.html>
  - <https://crpgaddict.blogspot.com/2013/05/knights-of-legend-questing-by-numbers.html>
  - <https://crpgaddict.blogspot.com/2013/05/knights-of-legend-fearsome-creatures-of.html>
  - <https://crpgaddict.blogspot.com/2013/05/knights-of-legend-won.html>
  - <https://crpgaddict.blogspot.com/2013/05/knights-of-legend-final-rating.html>

**Background**

- Wikipedia, "Knights of Legend" — release dates, platforms, and its review citations (*Dragon* #155, March 1990, and #157, May 1990; *Games International* #15, June 1990; Scorpia in *Computer Gaming World*, October 1991 and October 1993): <https://en.wikipedia.org/wiki/Knights_of_Legend>
- Home of the Underdogs review (gives DOS, 1989): <https://homeoftheunderdogs.net/game.php?id=599>
- GOG Dreamlist entry (the game is not sold there): <https://www.gog.com/dreamlist/game/knights-of-legend-1989>

**Tried but unavailable.** GameFAQs, MobyGames, StrategyWiki, Giant Bomb, RPGWatch and Lemon64 refused automated access (HTTP 403), and the *Computer Gaming World* issue scan was too large to retrieve, so nothing in this guide comes from them. No published map or Origin hint book for the game turned up in the sources that could be read. The second pass ran two web searches (cheats/exploits/bugs; copy protection). Neither found a cheat, a bug report or a description of copy protection beyond what is above, and neither settled the DOS release year (1989 or 1990).

**This repository**

- `KnightsOfLegendTrainer/README.md`, `docs/ReverseEngineering.md` and `docs/KnightsOfLegend-Strategy-Guide.md`. No binary analysis was available to the trainer, so these add no new game data; the earlier strategy guide was cross-checked against the sources above and corrected here (for example: the Flying Cloak is quest 5's reward, the Courage Coat quest 12's; the magic orders' "race" column lists the creatures their spells target, not who may join; you cannot starve in the wilderness).
- The cluebook generated by the trainer and its ten schematic maps were **not** used: its class, spell and armour lists and its maps have no source and contradict the manual.
