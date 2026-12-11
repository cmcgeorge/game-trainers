# Curse of the Azure Bonds — Clue Book & Strategy Guide

*Strategic Simulations, Inc. (SSI) / SSI, under licence from TSR, 1989 · Covers: the IBM PC DOS release, v1.3 (the version string in `START.EXE`), run under DOSBox*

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

**Premise.** Your party travelled south to Tilverton, on the border between Cormyr and the Dalelands, to look for Princess Nacacia of Cormyr. She ran away from an arranged marriage with Gharri, a cleric of Gond, and King Azoun IV has put a large reward out for her. On the road you were ambushed. You wake up in Tilverton about a month later. Your wounds have healed and your equipment is gone, but you have a stash of coins. Each character also has five azure-blue symbols set under the skin of the sword arm (Journal Entry 1). Each symbol belongs to a member of an evil alliance, and each one can take control of you at the worst possible moment.

**Win condition.** Remove all five bonds. Four are broken by dealing with the power behind each one:

| Bond (symbol) | Holder | Where it is broken |
|---|---|---|
| Flaming dagger | The Fire Knives (assassins exiled from Cormyr) | Their hideout under Tilverton |
| Crescent moon with three bars | Dracandros, an exiled Red Wizard of Thay | His tower near Hap |
| Mouth in a palm | Mogion, high priestess of Moander | The Pit of Moander in Yulash |
| Z in a circle on a triangle | Fzoul Chembryl and the Zhentarim | The caves under Zhentil Keep |
| Claws of flame | Tyranthraxus the Flamed One | The ruined temple in Myth Drannor |

The fifth bond fades when Tyranthraxus dies. Along the way you gather three artifacts that let you hurt him: the **Gauntlet of Moander**, the **Helm of Dragons** and the **Amulet of Lathander** (Journal Entries 12 and 35). The game spells the amulet "Lythander" in some places and "Lathander" in others.

**What kind of game it is.** Curse is the second of SSI's AD&D "Gold Box" role-playing games and the sequel to *Pool of Radiance*. It uses 1st-edition AD&D rules. You explore towns and dungeons in first person, with each area a 16×16 grid. You travel between places on an overland map. Fights take place on an overhead tactical grid where you move up to six player characters (plus NPCs) one at a time. The structure is open: after Tilverton you can visit the other bond-holders in more than one order. The rule book (p. 1) says new characters start "as experienced adventurers": everyone begins with 25,000 XP.

**Version notes.**
- This guide covers the DOS version, v1.3. GameBanshee's walkthrough also covers v1.3, which was the build sold on SSI's *Forgotten Realms Archives* CD. Other platforms exist. Where a fact comes from the DOS executable, that's the only version it's confirmed for.
- The game reads three other kinds of save file: *Pool of Radiance* characters, *Hillsfar* characters, and Curse characters that have since been through Hillsfar. See §2.5.
- The game ships with a **Rule Book** and an **Adventurer's Journal**. The journal holds the background, the bestiary, numbered *Journal Entries* and numbered *Tavern Tales*. The game shows a lot of its story by telling you to read entry *n*, so keep the journal open while you play. The journal says plainly that some entries are false.

**Running it today.**
- Run it under **DOSBox**. GOG sells it in its Forgotten Realms collection, which runs the DOS version under DOSBox. Start with `START` from the game folder.
- The game is turn-based, so fast emulation doesn't matter. GameBanshee recommends DOSBox partly because it lets you slow battles down enough to follow them.
- `CURSE.CFG` stores the display mode, sound, save-folder path and intro setting. If you move the game folder and saves start failing, delete `CURSE.CFG` and the game will ask for these settings again (see §9.3).
- **Copy protection: the translation wheel.** At startup the game may show an Espruar (elvish) rune, a Dethek (dwarvish) rune, a number and a path symbol. Line up the two runes on the wheel, then read the code letter through the numbered hole under that path (Rule Book, p. 1). The wheel also translates rune text into English: match the rune on the "Translate from …" tab and read the letter under the dotted path.

---

## 2. Getting started

### 2.1 The Party Creation Menu

| Command | What it does |
|---|---|
| Create New Character | Pick race, gender, roll scores (re-roll as often as you like), pick class and alignment, name (15 characters), design the combat icon, save to disk. |
| Drop Character | Erases a character from the save disk permanently. |
| **Modify Character** | Lets you change a freshly created character's ability scores and hit points. **It's refused for any character who has adventured.** |
| Train Character | Advances a level if the character has the XP and the gold (1,000 gp per level). Only available at a Hall. |
| View Character | Shows the character sheet. |
| Add Character to Party | Loads a character from disk. Asks *From Where: Curse / Pool / Hillsfar*. |
| Remove Character from Party | Writes the character back to disk and takes them out of the party. |
| Load Saved Game / Save Current Game | Up to ten save slots (letters A–J, as in *Pool*). |
| Human Change Class | Dual-classing for humans (see §4.7). |
| Begin Adventuring / Exit to DOS | |

A party is up to **6 player characters**, and the rule book allows NPCs on top of that. A new party starts in an inn on a side street in Tilverton.

### 2.2 Races and classes

Non-humans can multi-class and have level limits. Humans can be paladins and rangers and can dual-class.

| Race | Classes offered | Notes from the rule book |
|---|---|---|
| Human | Cleric, Fighter, Paladin, Ranger, Magic-User, Thief; dual-class | No racial level limits beyond the game's caps. Only race that can be a paladin. |
| Elf | Fighter, Magic-User, Thief, Fighter/Magic-User, Fighter/Magic-User/Thief | Nearly immune to sleep and charm, infravision, good at finding hidden things. **Can't be raised from the dead.** |
| Half-elf | Fighter, Magic-User, Cleric, Thief, Ranger, C/F, C/R, C/MU, F/MU, F/T, MU/T, C/F/MU, F/MU/T | Widest menu. The only non-human cleric, but capped at cleric level 5. |
| Dwarf | Fighter, Thief, Fighter/Thief | Resistant to magic and poison, bonus against man-sized giant-class creatures. No spellcasting. |
| Gnome | Fighter, Thief, Fighter/Thief | Resistant to magic, dodges large giant-class creatures. No spellcasting. |
| Halfling | Fighter, Thief, Fighter/Thief | Resistant to magic and poison. Maximum Strength 17. No spellcasting. |

Half-orc exists as a race code in the engine but is not offered at creation.

**Class requirements and quirks** (Rule Book pp. 5–6):
- **Ranger**: good alignment; STR 13, INT 13, WIS 14, CON 14 minimum. No more than three rangers in a party. Extra damage against giant-class creatures. Gets druid and magic-user spells at 8th and 9th level.
- **Paladin**: Lawful Good; STR 12, INT 9, WIS 13, CHA 17 minimum. Always has the effect of Protection from Evil. Turns undead as a cleric two levels lower. **Heals 2 HP per level once a day** and **cures disease** once a week at levels 1–5, twice at 6–10 and three times at 11. These appear as *Heal* and *Cure* on the View menu. Won't adventure with evil characters. Clerical spells start at 9th level.
- **Thief**: leather armour only. Backstabs (see §4.2). At 10th level can cast from magic-user scrolls with a 75% chance.
- **Fighters, paladins and rangers** roll exceptional Strength (18/01–18/00) and get extra HP from a Constitution of 17 or more.

### 2.3 Level limits in Curse

The game caps every class (Rule Book p. 23). Non-human caps depend on the prime requisite:

| Class | Dwarf | Elf | Gnome | Half-elf | Halfling | Human |
|---|---|---|---|---|---|---|
| Cleric | — | — | — | 5 | — | 10 |
| Fighter (STR ≤16 / 17 / 18+) | 7 / 8 / 9 | 5 / 6 / 7 | 5 / 5 / 6 | 6 / 7 / 8 | 4 / 5 / — | 12 |
| Paladin | — | — | — | — | — | 11 |
| Ranger (STR ≤16 / 17 / 18+) | — | — | — | 6 / 7 / 8 | — | 11 |
| Magic-User (INT ≤16 / 17 / 18) | — | 9 / 10 / 11 | — | 6 / 7 / 8 | — | 11 |
| Thief | 12 | 12 | 12 | 12 | 12 | 12 |

**Every race reaches thief 12.** The "—" for a halfling fighter with 18+ STR is because halflings can't have 18 Strength.

### 2.4 Ability score ranges by race

| Ability | Dwarf | Elf | Gnome | Half-elf | Halfling | Human |
|---|---|---|---|---|---|---|
| STR (male) | 8–18/99 | 3–18/75 | 6–18/50 | 3–18/90 | 6–17 | 3–18/00 |
| STR (female) | 8–17 | 3–16 | 6–15 | 3–17 | 6–14 | 3–18/50 |
| INT | 3–18 | 8–18 | 7–18 | 4–18 | 6–18 | 3–18 |
| WIS | 3–18 | 3–18 | 3–18 | 3–18 | 3–17 | 3–18 |
| DEX | 3–17 | 7–19 | 3–18 | 6–18 | 8–18 | 3–18 |
| CON | 12–19 | 6–18 | 8–18 | 6–18 | 10–19 | 3–18 |
| CHA | 3–16 | 8–18 | 3–18 | 3–18 | 3–18 | 3–18 |

### 2.5 Importing characters

Curse accepts characters from **Pool of Radiance**, from **Hillsfar**, and Curse or Pool characters that have since adventured in Hillsfar.

1. In the old game, **remove** the character from the party so they're written to disk.
2. Copy the character into Curse's `SAVE` folder. The game folder contains `COPYCURS.EXE`, the *"AD&D Character Transfer Utility v1.0"*. It moves character files between Pool (`*.CHA`, `*.SPC`), Curse (`*.GUY`) and Hillsfar (`*.HIL`) save folders. You can also copy the files by hand.
3. In Curse, choose **Add Character to Party** and pick where the character last adventured. A Pool or Curse character who has been through Hillsfar needs **both** games' save files (Rule Book p. 8).

What carries over:
- **Experience and level carry over.** The CRPG Addict's imported Pool characters arrived at levels 6–8. One had banked XP past *Pool*'s cap and could train straight to level 7 in Tilverton's hall.
- **Equipment doesn't.** The story strips everyone's gear (Journal Entry 1), and both the CRPG Addict and a GOG transfer guide report imported characters arriving without their *Pool* items.

Imports have known bugs; see §9.2. The worst is that Enlarge does nothing for an imported character with 18+ Strength.

### 2.6 Building a party

There's no single right answer. These are the trade-offs the game's rules create:

- **New characters start with 25,000 XP.** That's 5th level for a single-class cleric, fighter, paladin, ranger or magic-user, and 6th for a single-class thief (thief level 6 starts at 20,001 XP). **Multi-class characters split XP between their classes**, so a dual-class non-human starts with 12,500 per class: a fighter/thief starts at 4/5.
- **Caps matter more than in *Pool*.** The game runs to level 12, but a dwarf fighter stops at 9 and an elf fighter at 7. A human fighter goes to 12.
- **Mages are the damage dealers.** Fireball, Lightning Bolt, Haste, Hold Person, Cone of Cold and Cloudkill are what win the big fights. Two arcane casters isn't too many.
- **Clerics need level 9** for 5th-level spells (Raise Dead, Flame Strike, Cure Critical Wounds). Only humans can get a cleric past level 5.
- **Bring at least one female character.** Silk, a dark-elf Swanmay in the caves near Hap, will only offer her mark and quest to a party with a woman in it. The Swanmay mark also helps with the Red Plume commander in Yulash.
- **A thief** opens locks, removes traps and backstabs. Any race can take a thief to level 12.

GameBanshee's tested party was three fighters, two casters and one flexible character:
- a human paladin;
- a human fighter or ranger;
- a male dwarf fighter/thief with 18 Strength;
- a human fighter who later dual-classes to cleric;
- a female human cleric who dual-classes to magic-user after level 10;
- a male elf fighter/magic-user with 18 Strength.

**Paladins** are a strong pick. They resist spells and poison better than other characters, carry permanent protection from evil, and get their *Heal* and *Cure* commands. Use **Modify Character** before your first step outside (see §9.1): once a character has adventured, the game won't let you change their scores.

### 2.7 The first hour

1. **Camp and memorize spells** at the starting point. It's safe.
2. **Equip.** Everyone starts with **300 platinum** (= 1,500 gp). Pool your money in a shop and buy armour and weapons at **Weaponers of Cormyr**. The general store sells silver mirrors and flasks of oil.
3. **Collect information.**
   - The innkeeper at the **Windlord's Inn** tells you how you got there (Journal Entry 31).
   - The **high priest of Gond** tries a Remove Curse that fails (Journal Entry 19).
   - The sage **Filani** reads your bonds for half your money (Journal Entry 38).
   - The tavern, **The Curse**, sells drinks that come with tavern tales.
4. **Train** imported characters at the **Hall of Training**. GameBanshee reports that it trains every class.
5. Then try to leave town. Section 5.1 covers what happens next.

---

## 3. Controls

Curse's own quick-start card wasn't available for this guide. The keys below are from the rule book plus the IBM data card for *Pool of Radiance*, which runs on the same engine. Treat the *Pool*-card entries as very likely rather than confirmed for Curse.

### 3.1 General keys

| Key | Effect |
|---|---|
| Highlighted letter of a command | Choose that command (for example **A** for Area, **V** for View). |
| Enter | Select the highlighted character, item or spell in a vertical list. |
| Home / End | Move the highlight up and down a vertical list (*Pool* card). |
| PgUp / PgDn | Next or previous page of a long list (rule book). |
| ↑ | Move forward in the 3-D view. |
| ← / → | Turn left or right. |
| ↓ | Turn around. |
| Numeric keypad 1–9 | Move in that direction on the overland map and in combat. Diagonals work. |
| Esc | Take back a move in combat (*Pool* errata). |
| Alt+Q | Put every character on computer control ("Quick") (*Pool* card). |
| Space | Return all characters to manual control (*Pool* card). |
| Alt+M | Toggle spell use for Quick characters (*Pool* card). |
| Ctrl+S | Sound on/off (*Pool* card). |

### 3.2 Menus (from the rule book)

| Menu | Commands |
|---|---|
| Adventure | Move, View, Cast, Area, Encamp, Search, Look |
| Camp | Save, View, Magic, Rest, Alter, **Fix**, Exit |
| Alter | Order, Drop, Speed, Icon, Pics, Exit |
| Pics | Monsters On/Off, Animations On/Off |
| View | Items, Spells, Trade, Drop, Heal (paladin), Cure (paladin), Exit |
| Items | Ready, Use, Trade, Drop, Halve, Join, Sell, ID, Exit |
| Magic | Cast, Memorize, Scribe, Display, Rest, Exit |
| Rest | Rest, Add, Subtract, Exit |
| Encounter | Combat, Wait, Flee, Advance / Parlay |
| Parlay | Haughty, Sly, Meek, Nice, Abusive |
| Combat | Move, View, Aim, Use, Cast, Turn, Quick, Done |
| Aim | Next, Prev, Manual, Target, Exit |
| Done | Guard, Delay, Quit, Bandage, Speed, Exit |
| Treasure | View, Take, Pool, Share, Detect, Exit |
| Shop | Buy, View, Take, Pool, Share, Appraise, Exit |
| Temple | Heal, View, Take, Pool, Share, Appraise, Exit |

A few commands that are easy to miss:
- **Search** makes each step take 10 minutes instead of 1. It improves your chance of finding secret doors and avoiding traps, but also raises the random-encounter rate.
- **Look** searches only the square you're standing on.
- **Area** shows an overhead map. It isn't available everywhere.
- **Halve** splits a stack of items; **Join** merges stacks, up to 250.
- **ID** in a shop identifies an item for **200 gp**.
- **Appraise** gets a gem or jewellery valued. Accept the offer to sell it; refuse and it becomes a normal inventory item.
- **Speed** sets how long messages stay on screen. Turning off monster pictures and animations also speeds the game up.

---

## 4. How the game works

### 4.1 Hitting and being hit

- An attack hits if a d20 roll is **at least THAC0 minus the target's AC**. Lower THAC0 is better; lower AC is better.
- Range, attacks from behind, magic weapons, spells and other circumstances adjust the roll.
- **Facing matters.** The first and second attackers on a target strike its front. The third strikes its rear unless all the attackers are adjacent to each other. The fourth and later always strike the rear. **AC is "substantially reduced" against rear attacks**, so surrounding a tough enemy with four characters pays off.
- **Backstab.** A thief backstabs when attacking from exactly opposite the first character who attacked that target. It doesn't work in armour heavier than leather or against targets larger than man-sized. A backstab hits more often and does extra damage.
- You can't fire a missile weapon at an adjacent enemy. You can throw a weapon at one.
- **Moving away from an adjacent enemy gives it a free attack** at your back.

### 4.2 Attacks per round

| Who / what | Attacks |
|---|---|
| Bows (with arrows readied) | 2 per round |
| Light crossbow (with quarrels readied) | 1 per round |
| Thrown darts | 3 per round |
| Fighters and paladins of 7th level or higher | 3 every 2 rounds |
| Rangers of 8th level or higher | 3 every 2 rounds |
| Fighters, paladins and rangers against weak targets | May "sweep" several with one blow |

All of a character's attacks go at the first target. If it falls, you can aim the remaining attacks at another target.

### 4.3 Initiative, fleeing and death

- **Initiative.** Higher Dexterity tends to act earlier. **Delay** holds a character's turn until everyone else has acted.
- **Fleeing a fight.** A character can leave the battlefield only by moving faster than every enemy. At equal speed there's a 50% chance. **If every conscious character flees, the dead and unconscious are lost for good.**
- **Wounds.** At exactly 0 HP a character is unconscious and in no danger. Below that they're dying and bleeding. Use **Bandage** from the Done menu to stop the bleeding. Status can be Okay, Unconscious, Dying, Dead, Fled, Stoned or Gone. **Gone means nothing can bring them back.**
- **Raising the dead.** Raise Dead works on any non-elf. The chance of success depends on Constitution.
- **Concentration.** A caster who was hit recently may not get the **Cast** option that round.

### 4.4 Magic

- **Clerics** can memorize any clerical spell of a level they have access to.
- **Magic-users** (and rangers from 8th level) can only memorize spells written in their spell book.
  - A 5th-level mage starts with six 1st-level, two 2nd-level and one 3rd-level spell in the book.
  - Each new level adds **one** spell.
  - Everything else must be **scribed** from identified scrolls. Cast Read Magic and ready the scroll to identify it. A scroll's spell is used up once scribed or cast.
- **Memorizing time.** Each spell takes 15 minutes per spell level, plus a minimum preparation of 4 hours (spell levels 1–2), 6 hours (levels 3–4) or 8 hours (level 5). An interrupted rest can leave spells unlearned. Scribing takes the same time.
- **Natural healing.** Every 24 uninterrupted hours of rest heals 1 HP.
- **Fix** (from the Camp menu) is the big convenience added in Curse. Every character with 1st-level clerical slots memorizes as many Cure Light Wounds as possible, casts them on the party, then re-memorizes their old spells. It costs game time and can be interrupted by an encounter, so use it somewhere safe.
- **Feeblemind** (enemy mages use it) can only be removed by a **temple's Heal**. GameBanshee reports the nearest temple to Dracandros's tower is in Essembra, at 5,000 gp.

### 4.5 Money, weight and shopping

- **Coin values:** 1 pp = 5 gp = 10 ep = 100 sp = 1,000 cp. Gems and jewellery have no value until appraised.
- **Coins have weight**, and weight cuts movement. A heavy enough load drops a character to 3 squares per turn whatever armour they wear. Convert coin to gems and jewellery, or drop the copper.
- **Pool and Share.** In a shop, *Pool* puts everyone's coins in one pile that purchases come out of; *Share* divides it back out. When coins would overload a character, the game puts them in the pool instead ("Overloaded. Money will be put in Pool.").
- **Training** costs **1,000 gp per level** and takes no game time.
- The CRPG Addict found money "effectively meaningless" by mid-game: he left most treasure behind and could have bought every shop's stock several times over. Don't worry about saving it.

### 4.6 Experience

- Prime requisites boost XP gain. The rule book says a score of **15 or more** "increases the experience" earned. GameBanshee says the bonus is +10% at **16+ in all prime requisites**, which is the AD&D 1st-edition rule. Stephen S. Lee's FAQ for *Pool of Radiance*, which runs on the same engine and was worked out from that game's data, gives the same rule: "Single-classed characters with at least 16 in all primary statistics receive a 10% bonus". So **16, single-class only** is the better-supported reading. It has still not been checked in Curse's own code.
- XP tables are in §7.3. A character who has reached a class's cap keeps earning XP but can't train further.
- A multi-class character's XP is always divided between their classes, even after one class is capped.

### 4.7 Dual-classing (humans only)

A human with the required scores can switch to a new class at a Hall.

- The character stops advancing in the old class.
- Until the new class's level is **higher** than the old class's, they gain no hit points and can't use the old class's abilities.
- After that they have both classes' abilities.
- A dual-class magic-user can't cast magic-user spells while wearing readied armour.

### 4.8 The bonds as a game mechanic

The bonds aren't just story; they force fights and choices.

- **Fzoul's bond** periodically flares and compels you to attack Red Plumes in and around Yulash. GameBanshee: while you carry it, you must fight the Red Plume patrol on the trail every time.
- Bonds are used against you in scripted scenes: the royal carriage in Tilverton, Mogion's ritual, Dracandros on his roof, and Tyranthraxus at the end.
- The bonds **stop you resting** in the final temple. The game's message reads "Your bands will not let you rest" (sic). Prepare before you enter.

### 4.9 Encounters and parley

When you meet a group you can **Combat**, **Wait**, **Flee** or **Advance**, and **Parlay** once you're adjacent. Your tone matters. These parley answers work, according to GameBanshee unless noted:

| Situation | Answer |
|---|---|
| Drow patrols in Hap | **Meek** — they leave you alone. |
| Salamanders in the cave near the tower | **Sly** — they leave you alone. |
| Zhentil Keep priests of Bane | **Nice** |
| Zhentil Keep troops | **Meek** |
| Zhentil Keep mages and their bodyguards | **Sly** |
| Dragons on Dracandros's roof | **Meek**, or attack Dracandros instead of the dragons. |
| Rakshasa leader in Myth Drannor | **Haughty** — he turns against Tyranthraxus (Journal Entry 57). |
| Thri-kreen who ask who your master is | **Tyranthraxus** — they leave. |

The journal backs up the Zhentil Keep answers: Tavern Tale 42 says to "act real humble" around Zhentil Keep soldiers, and Tale 53 says Bane priests must return politeness.

### 4.10 NPCs

- NPCs who join you are run by the computer and have morale: they may run away.
- You can trade items **to** an NPC, but a conscious NPC won't give anything back. You can take items from a dead NPC.
- Curse's NPCs are **Alias** and **Dragonbait** in the Pit of Moander, **Akabar bel Akash** in Hap, and **Dimswart the Sage** in Zhentil Keep's temple.

---

## 5. Walkthrough

> Full spoilers from here on.

**Route summary.**
1. Tilverton → Thieves' Guild → Sewers → Fire Knives' Hideout (**bond 1**).
2. Wilderness to Hap → Dracolich Cave → Red Wizard's Tower (**bond 2**, Helm of Dragons).
3. Yulash → Pit of Moander (**bond 3**, Gauntlet of Moander).
4. Zhentil Keep → Dark Shrine → Beholder Cave (**bond 4**, Amulet of Lathander).
5. Standing Stone.
6. Myth Drannor: Burial Glen → Ruins → Grand Ruined Temple (**bond 5**).

This is the order the grey-robed man at the Standing Stone suggests, and it matches GameBanshee's numbering. The dream after Tilverton names the same order: "the wizard in red, the woman in green and the lord of the black", then the Flamed One. You *can* take Yulash or Zhentil Keep before Hap. Optional areas are listed in §5.17.

Numbers in brackets like *(Journal 22)* are Adventurer's Journal entries; read the entry when the game tells you to.

### 5.1 Tilverton (west half of map 01)

- **Starting room** — safe. Camp, memorize spells and equip.
- **Windlord's Inn** — on your first visit the innkeeper explains that men in red robes brought you in and paid for your rooms *(Journal 31)*. A raving guest mutters about a "flaming giant… blood red mage… glinting knife… plants that walk": a preview of four of the five bond-holders.
- **Weaponers of Cormyr** — arms and armour. A GOG player reports this smithy charges a flat price for most items; see §9.2.
- **Tilverton General Store** — silver mirrors and flasks of oil.
- **The Curse (tavern)**
  - Buy a drink for a tavern tale, or start a brawl for a little XP.
  - On your first visit a young woman with a purple sash slips in, and you're asked to step out. A commotion at the side door leaves an ornate knife behind *(Journal 17)*.
- **Temple of Gond** — healing at the altar for a fee. The high priest's Remove Curse fails painfully *(Journal 19)*.
- **Sage Filani** — offers to read your bonds for **half your funds**. If you lie about how much you have she throws you out, but you can come back. She identifies the Fire Knives, Moander and Zhentarim symbols and hints that the crescent moon resembles a Shadowdale sage's *(Journal 38)*. **You must see her before the next event will trigger.**
- **Hall of Training** — trains all classes.
- **The royal carriage.**
  1. The town exit stays closed until the royal carriage comes; it comes after you've seen Filani.
  2. When you try to leave, your bonds compel you to attack the carriage.
  3. Inside is Giogi Wyvernspur, a mimic impersonating the king, who begs you not to kill him.
  4. Royal guards attack. Surrender or fight; either way, a thief leads you through hidden passages into the Thieves' Guild.
  - Cast freely in this fight, because you can rest straight afterwards.

### 5.2 Thieves' Guild (east half of map 01)

There's no shop down here, so shop in Tilverton first.

1. The guildmaster explains that the Fire Knives hold the princess in their hideout as bait for the king. The carriage attack was part of their plan.
2. The Fire Knives burst in and kill the guildmaster. Allies and enemies look identical in this fight, so open with area spells and then let the computer fight.
3. Take the **sewer map** from the guildmaster's body. GameBanshee identifies it as Journal 4.

Other rooms:
- **Guest book** — signed "O. Ruskettle, Bard of the Realms". You'll meet her in Zhentil Keep.
- **Kennel** — a Fire Knife and fighting dogs.
- **Monkey room** — monkeys, Fire Knives and two mages. Kill the mages first; they cast Stinking Cloud.
- **Treasure room** — the door is stout and you'll probably need **Knock**. It's safe to rest in. Contents:
  - potions of giant strength, invisibility, speed and extra healing;
  - **dust of disappearance** — save it for Oxam's Tower;
  - long sword +1 and banded mail +1;
  - two magic-user scrolls, money and jewels;
  - a **deep red ioun stone** (+1 DEX).
- **A dead woman in green robes** next to a broken staff of Moander, with a note reading "keep watch on the chosen ones".

Exits lead to the wilderness gate and to the sewers.

### 5.3 Tilverton Sewers (map 02)

Random events include troll pieces that regrow into trolls if you stand and watch, and a scrap of paper *(Journal 41)*.

- **Fire Knife checkpoint** — surrender (they take 75% of your money and jewels and wave you on) or fight.
- **Cloth on the ceiling** — only a thief can climb up for it. It's a swatch of the princess's dress.
- **Otyugh lair.** Something metal glints in a dung pyramid.
  - Attacking brings a large fight that includes neo-otyughs.
  - Instead, bargain. They want the "two fine smelling piles of food" from the otyughs further south.
  - Kill those (four otyughs and a neo-otyugh), carry the piles back, and trade.
  - You get a **piece of jewellery bearing the Zhentarim symbol**, gems and jewellery, and roughly 5,650 XP. Both otyugh rooms are safe to rest in afterwards.
- **Moander's symbol** is burned into a wall.
- **Trolls and crocodiles** in a swampy room. Fireball makes this easy; Stinking Cloud is a fallback. You can visit the secret hall first and come back.
- **Trolls who mistake you for "Bonegrinder"** — after the fight, take bracers AC 4, a girdle of the dwarves, a pink-and-green ioun stone, a flail +1 and a staff sling +1.
- **Secret training hall** of the guild.
- **Former checkpoint** — dead Fire Knives and a **Knight of Myth Drannor**. Tell him you serve no one, or the princess, and he lets you pass. He warns you not to kill the cleric with the hammer (Gharri), who is also trying to rescue her.

### 5.4 Fire Knives' Hideout (map 03) — bond 1

Gharri of Gond got this far on his own rescue attempt, so many Fire Knives are already dead.

1. **Blade barrier** — a whirling cloud of blades left by Gharri. Wait for it to die down; don't walk in.
2. **Held Fire Knives** — frozen by Gharri's Hold Person. Question them *(Journal 26)*.
3. **Secret passage** — the Fire Knives don't know about it. It's safe to rest in.
4. **Torture chamber** — six Fire Knives. Free **Gharri** from the rack. He takes back only his hammer and sends you after Nacacia.
5. **Office** — papers in a rosewood desk *(Journal 9)*, five darts +2, padded armour +1, money.
6. **Library** — a charred body clutching a scrap of paper *(Journal 29)*.
7. **Hospital** — wounded Fire Knives mutter about a hammer-wielding maniac *(Journal 27)*.
8. **Armoury** — a metal box holds:
   - a necklace of missiles and elfin chain mail;
   - long sword +3 *frost brand* and long sword +1 *flame tongue*;
   - mace +2 and flail +2;
   - **bracers AC 10, which are cursed** — identify before wearing.
9. **Checkpoint** — seven Fire Knives.
10. **The leader.**
    - He gloats about the trap *(Journal 11)*, then Nacacia slips free and clubs him.
    - About 20 weak Fire Knives and a mage attack. Spread out so archers can't reach your casters, and kill the mage first.
    - The princess makes the leader release you: **the first bond fades** *(Journal 54)*.
    - King Azoun arrives. Because you were under the Fire Knives' control and saved his daughter, he only **banishes you from Cormyr** *(Journal 53)*. Gharri and Nacacia ride off north.

You wake outside the city after a nightmare of four leering faces, which names your remaining masters in order. **You can't go back into Tilverton**, so finish your training and shopping beforehand.

### 5.5 The wilderness and the towns

The overland map runs from Tilverton in the south-west to Phlan in the north-east. Most towns are **menu towns**: choose the inn, tavern, shop, temple or hall from a list.

| # | Place | What's there (GameBanshee's map numbering) |
|---|---|---|
| 1 | Tilverton | Start. Closed to you after the hideout. |
| 2 | Tilver's Gap | Hippogriffs on your first passage. |
| 3 | Ashabenford | Menu town. Searching finds a **dark pit** (map 12). |
| 4 | Standing Stone | The grey-robed man (see §5.13). Patrols here bring strong monsters such as ogres. |
| 5 | Essembra | Menu town with a **temple** (Heal for Feeblemind). Searching finds a **twisting cavern** (map 12). Rest here before Hap. |
| 6 | Hap | Drow-occupied village. Black dragons may attack on your first trip. |
| 7 | Hillsfar | Menu town. Searching finds an **eerie block of ruins** (map 16). |
| 8 | Red Plume patrol | Forced fight on the trail while you carry Fzoul's bond. |
| 9 | Yulash | Bond 3. |
| 10 | Zhentil Keep | Bond 4. |
| 11 | Phlan | Menu town, reached by water; river pirates may attack once. Searching finds an **unconquered part of the city** (map 06). |
| 12 | Teshwave | Menu town, **no training hall**. Searching finds **ruins** (map 16). |
| 13 | Voonlar | Menu town. Searching finds a **war-blasted quarter** with Moander cultists and a Bit o' Moander (map 06). |
| 14 | Shadowdale | Menu town. Searching finds a **dank cavern** where drow have kidnapped the magistrate's daughter (map 12). |
| 15 | Shadow Gap | An inn under attack by displacer beasts. Win and read Journal 58. |
| 16 | Dagger Falls | Menu town, **no training hall**. Has a small magic shop (wands, scrolls, potions) whose owner points you at **Oxam's Tower**. |
| 17 | Myth Drannor | The endgame. |

Wilderness events found in the game's own script:
- **Daggerdale farm** — ettins attack a farm. Save the family for a home-cooked meal.
- **Zhentarim monster army** — Zhentarim officers mistake you for the mercenaries hired to lead bugbears and worgs against Dagger Falls *(Journal 36)*. You can attack the leaders, march on Dagger Falls or Teshwave, or **slip away to warn Dagger Falls**. Warning the town earns you the keys to the city and a feast.
- **Centaurs** offer hospitality.
- **Lizard men** ambush you from a riverbank.
- **Green-robed cultists** follow "the chosen ones" towards Yulash.
- **Fire Knives in disguise** ambush you.
- **The bridge** — "Your way is blocked by an impassable chasm." An old man guarding a narrow bridge cackles that you must answer him "before the other side ye see". The script holds three questions — "What is your quest?", "What is your favorite fruit?" and "What does this mean?" — followed by "You may pass." It is a *Monty Python* joke. Which answers the game accepts is not recorded in any source we found, and the script's answer check has not been decoded. Save first.
- **A skeletal avenger** — the script has a wilderness scene where a skeletal shape steps out of a copse. By its hissing voice it's the dracolich Crimdrac (see §5.6). It complains that you deprived it of its tutor, presumably Dracandros, and attacks. When this triggers isn't documented by our sources. Tavern Tale 41 mentions "something huge and skeletal" with a lair to the south.

### 5.6 Hap and the Dracolich Cave (map 10) — the way to Dracandros

**Hap.** The drow have taken the village and the people are hiding. Answer drow patrols **meek** to avoid fights.

- **Akabar bel Akash** — the merchant-mage the Harpers mention *(Journal 42)*, found at the inn or the Temple of Sune. He joins you for the fight against the efreeti.
- **The barn** — the efreeti and its drow helpers. Every drow patrol you beat in town beforehand means fewer helpers here, though at least four always appear. Kill the drow clerics and mages before the efreeti.
- **Reward** — a **map to the caves**. The villagers explain that the drow will only stop if the wizard's tower is raided.

**The Dracolich Cave.** Drow patrols, some with salamanders. Salamanders can only be hurt by spells and magic weapons. Drow long swords work like +3 weapons down here, but **all drow equipment rots away in sunlight**.

- **Scratched arrows** — searching (Look) finds arrows that point west and then south. They appear to mark the way towards Silk.
- **Silk** — four drow women offer to escort you to her. Silk is a dark elf with a white streak in her hair and a swan on her hand.
  - **If you have a female character**, Silk asks you to get part of a black dragon's heart, or drive the dragons out of the tower *(Journal 44)*.
  - Accepting puts the **Swanmay mark** on one woman. Some drow patrols then avoid you, and it helps with the Yulash commander.
  - With no women in the party she asks you to come back when you have one.
- **Fighter, cleric and mage barracks** — a dozen drow each.
  - The clerics ask you to leave; staying is deadly unless you can stop Hold Person.
  - The mages throw Lightning Bolt and Stinking Cloud.
  - None of the three gives a reward. Skip them.
- **Salamander chamber (lava tube).**
  - Answer the salamanders **sly** and they ignore you. Any other answer starts a fight worth about 18,000 XP, with no loot from the bodies.
  - Six **fireproof casks** sit among the lava pools. Opening one burns the opener and can fail. Contents include:
    - a scroll of protection from dragon breath and a scroll of protection from paralysis;
    - gauntlets of dexterity and a magic-user scroll;
    - a **long sword +2 dragon slayer** — the "deadly blade" of Journal 24;
    - a **pale blue ioun stone** (+1 STR);
    - mace +3, two-handed sword +2 and bo stick +1.
- **Anhkhegs** — two drow fighters with five anhkhegs.
- **Collapsed tunnel** — the drow bring down the tunnel to their "divine city" rather than let you through.
- **Crimdrac the dracolich.**
  - **Surrender**, and he escorts you to the tower for free.
  - **Fight**, and you face AC −6 and a breath weapon doing 30–60 damage, for roughly 50,000 XP plus loot.
- **Silk again**, after the tower. Bring her the **dragon egg** from the tower lab, or a heart from a roof dragon, for XP and a large payment. GameBanshee got about 50,000 XP, 5,000 pp, 15 gems and 10 pieces of jewellery for the egg.

### 5.7 The Red Wizard's Tower (map 11) — bond 2

The tower has five storeys stacked on one map.

1. **The roof.**
   - Dracandros uses your bonds to make you attack a dragon, which turns out to be an illusion.
   - The assembled black dragons aren't fooled. One of them calls his bluff and dares him to free you, and Dracandros removes his bond: **bond 2 is gone** *(Journal 15)*.
   - Don't attack or flee from the dozen-plus dragons. **Parley meekly**, or attack Dracandros. The dragons leave, Dracandros escapes downstairs, and the roof is safe for resting.
2. **Stair guard** — a dark elf lord with over 100 HP and AC −7. Hold Person and Poison work on him. He drops plate mail +3 and a shield +2.
3. **Wyverns** — four, then six on a lower floor. They can kill with one sting.
4. **Trial of the Sphere** — the sign says one challenger only. You duel a red wizard by steering a sphere of annihilation.
   - Whoever is touched by the sphere is **destroyed permanently**. Surrendering costs items and money.
   - Winning pays a lot of money and random magic items.
   - The script says only a mage can steer it, but GameBanshee had a paladin win. Save first.
5. **An illusory dark elf lord** at the foot of the next stairs. He offers to let you pass if he can pick some of your items; GameBanshee says don't bribe him.
6. **Drow with owlbears.**
7. **A folded note titled "Avoiding Tower Traps".**
   - Reading it can set off an explosive rune that damages the party.
   - The script also has an outcome where the reader avoids the rune and finds a hidden button that bypasses the spike trap on the next stairs.
   - What decides between the two isn't documented.
8. **Bedroom** — random loot.
9. **Mystical laboratory** — reach into the murky pool to take a warm, leathery egg. It doesn't show in your inventory. Take it to Silk.
10. **Stair trap** — the steps flatten into a slide onto spikes, unless you found the button.
11. **Dracandros**, in the courtyard, dragging a bag of loot.
    - He fights with four drow fighters and six efreeti. He becomes immune to missiles and casts Fire Shield, which makes melee attackers take double the damage they deal back.
    - Kill his escorts from cover first, then send healthy fighters at him (32 HP).
    - His **Feeblemind** can only be cured by a temple Heal.
    - Loot (about 90,000 XP in total):
      - the **Helm of Dragons** (quest item);
      - quarterstaff +2, ring of protection +3, bracers AC 2;
      - **wand of fireballs**, wand of ice storm, **ring of wizardry**;
      - a scarlet-and-blue ioun stone (+1 INT);
      - three magic-user scrolls;
      - a **robe of powerlessness, which is cursed**.

From the tower you can go back through the cave or take a secret passage straight to the wilderness.

### 5.8 Yulash (map 04)

Yulash is held by the Red Plumes of Hillsfar against the Zhentarim.

- **Getting in.** Ask permission to enter; you can sneak in, but GameBanshee recommends permission.
- **The commander's waiting room.** Zhentarim spies burst out of the commander's office. Beating them is optional, but it impresses him, and the fight is worth over 35,000 XP plus a broad sword +1 and banded mail +1.
- **The commander.** Beating the spies, having a **Swanmay** in the party, and speaking politely all help.
  - If he likes you, he gives you free run of the city plus a map to the Pit and his checkpoints *(Journal 22, map Journal 52)*.
  - If not, every Red Plume is hostile.
- **Mess hall** — 1 pp buys a meal and Tavern Tale 52.
- **Barracks** — the safest place to rest. Red Plumes won't let you sleep in the street.
- **Weak walls and sinkholes** — floors and walls give way. A character may spot the danger and lead the party around it.
- **Shambling mounds dragging a dead cleric** — fight 4–6 mounds. Take the **wand of defoliation** from the body. It wrecks every plant monster in the next area, so keep it charged.
- **Random encounters** — Zhentarim raiders, renegade Red Plumes, and looters. Talk to looters for city lore *(Journal 34)*, but watch your purse.
- **The Pit** — in the north wall of the north-eastern quarter. **It's a one-way trip; prepare fully before entering.**

### 5.9 The Pit of Moander (map 05, both halves) — bond 3

A cultist collapses the tunnel behind you as you arrive.

1. **Plant monsters** — shambling mounds and vegepygmies. Use the wand of defoliation.
2. **Alias and Dragonbait** — a fighter and a saurial paladin who were once bonded themselves; GameBanshee notes they're the figures on the title screen. Parley to hear Alias's story *(Journal 3)*.
   - They offer to join until you leave the Pit. Alias is a level 6 fighter, Dragonbait a level 7 paladin.
3. **Giant slugs** — their acid can do 60 damage. Evade them, or kill them before the mounds that shield them.
4. **A dead Zhentarim** carrying a scroll *(Journal 46)*: Fzoul's letter to Mogion.
5. **Cultists and vegepygmies** — kill the cultists first.
6. **Mogion's altar.**
   - Mogion paralyses you through your bonds and draws on them to open a rift for Moander.
   - The ritual **burns out Moander's bond: bond 3 is gone**.
   - Then you fight Mogion, cultists and mounds. You start far away, so open with Fireball. Silence works well on Mogion; Stinking Cloud and Hold Person work on the cultists.
   - Mogion drops plate mail +3, shield +2, mace +2, a cloak of displacement, and an incandescent blue ioun stone (+1 WIS).
   - **Three Bits o' Moander** come through the rift; use the wand again.
   - You also find the **Gauntlet of Moander** (quest item, not shown in inventory).
7. **Behind the altar** — gloves of thievery, a clerical scroll, gems and jewels, and a map of the upper level *(Journal 20)*.
8. **Getting out.** The way out is sealed until Mogion is dead. Afterwards a large force of cultists, vegepygmies and mounds blocks the exit, and the Pit gets more dangerous the longer you stay. Leave soon after looting.
   - **When you leave, Zhentil Keep attacks Yulash and you can't go back.**

### 5.10 Zhentil Keep (map 07) and the Dark Shrine (map 08)

**General approach.**
- Be **nice** to priests of Bane, **meek** to soldiers, and **sly** to mages. Your bond still forces some fights.
- **If a patrol beats you:**
  1. You're tried in the **Court of Zhentil**.
  2. The fine is **95% of your money and 20% of your other items**.
  3. Then you fight your way out of the **arena**.
- Guards question you on arrival *(Journal 32)*, and you hear gossip about "the little thief".

**Places in the city:**
- Zhentil Inn ("No Red Plumes allowed!").
- Weapon shop and equipment shop.
- **Zhentil Magic Shop** — wands, potions, magic arrows and darts of the hornet's nest.
- **The Gorge and Grog Shop** — drinks and tavern tales. Also takes bets on the arena at 1 pp a time *(Journal 23)*.
- **Courthouse** and **arena**.
- A private home — entering starts a repeatable patrol fight.
- The magistrate's office — breaking in brings two waves of 15 soldiers.
- A legless soldier from Yulash, in a cart, recognizes you.
- A pickpocketing chance on drunken soldiers *(Journal 21)*.

**Olive Ruskettle**, the halfling bard, makes you an offer *(Journal 50)*:
1. Accept, and she leads you through a hole in the temple wall and tells you about Dimswart *(Journal 51)*.
2. She leaves you at his cell.
3. **Dimswart the Sage** explains the bonds, the five factions and the three artifacts *(Journal 12)*. He joins as a non-combatant, and you need him to get out. His cell is safe to rest in.

At the temple door, agreeing to "go with" the priests also gets you inside; fighting brings two waves of clerics and fighters.

**Inside the Dark Shrine:**
- **Treasure box under the altar** — a small door below the altar hides a trapped box. You need a trap-finding spell to disarm it safely. Contents:
  - a **long sword +2 *berserker*, which is cursed** (the wielder attacks friends);
  - a wand of paralysation and 20 arrows +1;
  - money and jewels.
- **Patrols** — Zhentarim fighters, clerics and mages. Possible loot: plate mail +2, flail +1, broad sword +1, light crossbow +1, quarrels +1.
- **Sealed doors** — a cleric seals the temple behind you. You can't leave until you accept the hooded woman's offer.
- **Scrying room** — mirrors show gryphons, manticores, a beholder, a hooded woman and Olive.
- **The hooded woman** appears once Dimswart is with you and offers the only way out. Each refusal brings another patrol, so you can explore first. Accepting leads into the Beholder Cave.

### 5.11 The Beholder Cave — bond 4

None of the sixteen maps in §6 is confirmed as this cave.

1. **Dexam's speech.** You wake to **Dexam**, a beholder of the Mulmaster faction, who means to cut the secret of the bonds out of you *(Journal 30)*.
2. **Fzoul arrives.** Fzoul Chembryl turns up and claims you *(Journal 7)*. Dexam blasts him to ash, and **Fzoul's bond fades: bond 4 is gone**.
3. Now you're useless to Dexam. He orders his minions to kill you and leaves. **Don't rest in the starting room.**

Exploring the cave:
- Ogres, otyughs, minotaurs with priests, gryphons and manticores roam the cave. Several groups come with a dark elf lord.
- **A dead elf fighter** has a trapped leather pouch: cast a trap-finding spell or let a character disarm it. It holds a map *(Journal 59)*. Once you have it, the **Area** command works here.
- **A one-way teleporter** throws you back to the pouch room, with damage.
- **A "beholder" in the shadows that seems not to notice you** is a gas spore. Dimswart shouts a warning; hitting it covers the party in choking gas.

**Dexam's last stand:** Dexam, the hooded woman (a **medusa**) and minotaurs.
- Spells don't affect Dexam, and melee hits don't interrupt his casting.
- Buff before the fight: Bless, Prayer, Enlarge, Haste. Fireball a path through, and try to kill Dexam by the end of round two.
- Fighting in the western room works better than in the hall.
- Expect to reload.
- Dexam's body yields the **Amulet of Lathander** (quest item).

Olive meets you at the exit and takes Dimswart away. Afterwards **Zhentil Keep is sealed** while its factions settle scores.

### 5.12 Optional: Oxam's Tower (map 09)

The magic-shop owner in Dagger Falls points you here. It's hard; GameBanshee suggests waiting until four bonds are gone.

**The tower:**
- A sitting room and a treasure room, each with random loot.
- Minotaurs dropping plate mail +1 and a battle axe +1.
- Five upper floors, topped by a high priest of Bane with otyughs and Zhentil fighters. Silence the priest. Loot is plate mail +2 plus random treasure.

**The dungeon:**
- Three medusae with griffons (kill the medusae first), an arrow trap, and a one-way teleporter back to the entrance.
- About 15 Zhentil fighters, three otyughs, and a medusa with ogres and griffons.
- A **gas spore** — leave it alone.

**The caverns.** Save at the entrance.
- **A beholder** tells you that you weren't invited to the conference. Spells don't work on it.
- **A dark elf lord** carries an invitation.
- **Cowering guards** are rakshasas. They're immune to most magic, and they carry invitations too.
- **Three beholders** around a floating object are worth about 60,000 XP if you kill them without losing anyone to disintegration. Their list shows rakshasas and drow attending, and efreeti, vampires and liches declining.
- **The conference.** Rakshasas, drow, priests and beholders sit round a table discussing your fate.
  - GameBanshee calls it **unwinnable** unless you use the **dust of disappearance** from the Thieves' Guild first. With the dust, enemies can't target you with spells and can only melee you when adjacent.
  - Victory pays about 76,500 XP per character.
- **The treasure room** beyond is large and random; save before entering.

### 5.13 The Standing Stone

Earlier visits:
- The grey-robed man says you still serve four masters and to come back when three more are dead.
- He hints "seek red to the south", "seek green to the north-west" and "seek black to the north".

With four bonds gone, he reveals himself as **Tyranthraxus**, gloats, and tells you to meet him in **Myth Drannor**.

### 5.14 Myth Drannor I — the Burial Glen (map 13)

**General notes.**
- Random encounters: thri-kreen, giant spiders (which can kill in one bite) and phase spiders (poisonous, and hard to hit after they strike).
  - When thri-kreen ask who your master is, answer **Tyranthraxus** and they leave.
  - Carry Neutralize Poison.
- Resting is blocked at first; GameBanshee found it became possible after about ten random battles.
- **Knights of Myth Drannor** — parley nicely and they promise a diversion during the final assault. Their visible effect is unclear.

**Don't loot the graves.** Respecting the dead changes what you get here.

- **An elven spirit** greets you and tells you to say "**Krrkik**" in front of a glowing red web *(Journal 25)*.
  - **It's a trap.** Entering the web, with or without the word, sticks you fast and brings four giant spiders. Then the "spirit" turns out to be a rakshasa.
  - Hacking the web down still brings the spiders, but not the rakshasa.
- **The princess's spirit.**
  - If you haven't disturbed any graves, she offers a blessing: better to-hit while in the glen.
  - If you have, she offers forgiveness, provided you kneel.
  - **Refusing either one curses you**: your weapons "twist in your hands" for as long as you're in Myth Drannor.
- **A thri-kreen digging up an elf's grave**, with jewellery on the skeleton's wrist. Leave the jewellery.
- **Spider lairs** — fights in three places. In one, spiders have piled up bones. Choose **"replace in crypts"** rather than looting them.
- **The thri-kreen building** — enter from the west and the three groups come at you one after another; enter from the east and you fight them in three places. The last group drops random treasure.
- **A friendly "Red Plume"** tells a sad story and offers his ancestor's bow *(Journal 33)*. It's another rakshasa leading you into an ambush with six phase spiders. Spells can't touch the rakshasa, so cut a path to him. The reward is a **long bow +3** and 20 arrows +3.
- **A nameless figure** warns that Tyranthraxus now needs to share you with no one. Catch him by surprise or never be free *(Journal 56)*. This is Nameless, the bard who made the first bonds.
- **The spirits' court** — two suits of armour guard the stairs. Don't touch them.
  - If the glen's spirits are content, you meet the queen, who gives you:
    - **12 blessed crossbow quarrels** (one hit kills a rakshasa) and a **light crossbow +5**;
    - a ring of invisibility and a ring of protection +2;
    - a scroll of protection from paralysis and a staff sling +3.
  - If they aren't content, you get cursed gifts instead.

The east edge of the glen leads to the city ruins.

### 5.15 Myth Drannor II — the Ruins (map 14)

The ruins are the last place with rakshasas; spend your blessed quarrels here. **Once you enter the temple you can't leave or rest**, so finish preparing before then. Choose between the woods and the path on the way in; they put you in at different points.

- **Tirsheya**, a shabby rakshasa, says his clan rival Birsheya cheats at dice and asks you to help break into the clan storehouse for proof *(Journal 5)*.
  - At the storehouse, margoyles and hell hounds guard the door. Then Beyrha and other rakshasas arrive demanding Tirsheya's head.
  - Pick a side. The storehouse gives random treasure either way.
- **A man chased by hell hounds** — save him and he tells you about a cache in a ruined building to the north-east. It holds a **long sword +5**, a **girdle of giant strength** (STR 24) and gauntlets of dexterity.
- **A child running into dense brush** with a hell hound behind — a rakshasa ambush with hell hounds and margoyles.
- **Nameless** confirms the temple lies to the north and that a direct approach is dangerous.
- **Margoyles torturing a small animal in a doorway.** Attack and the doorway falls on you and a rakshasa appears. Play dead to ambush the rakshasa instead.
- **The gambling house** — rakshasas and margoyles. Fight for random treasure, or leave, but it'll be empty when you come back.
- **The rakshasa lord** — answer **haughty**. His clan will strike at Tyranthraxus's followers during your attack *(Journal 57)*. Any other answer means a big fight.
- **Exits** — the gate back to the glen, the temple gate, and a **sewer entrance** into the temple.

### 5.16 Myth Drannor III — the Grand Ruined Temple (map 15) — bond 5

**No resting in here.**
- Buff before you go in.
- Save often. GameBanshee suggests reloading to dodge random fights.
- Carry wands and healing potions.
- The **Helm of Dragons** keeps telling you which way Tyranthraxus is.

1. **The ambush.** Coming through the sewer puts you in the kitchen, and the sewer collapses behind you. Wherever you enter, **you must walk into the foyer** to set off the main scene; until you do, the door to Tyranthraxus stays locked.
2. **The artifacts are lost.** Tyranthraxus drags you through your bonds to the chapel altar *(Journal 48)*:
   - He has your three artifacts handed to his priest, who appears to throw them into the Pool of Radiance.
   - The bonds, he says, now work like the Pool: he can jump into your bodies.
3. **Nameless intervenes.**
   - The priest throws back his hood. He is **Nameless**, and he tosses the artifacts back to you.
   - Tyranthraxus strikes him down. With his last breath Nameless reads a parchment that weakens the bonds.
   - Tyranthraxus flees, and his minions attack.
4. **The temple.**
   - Priests of Bane, margoyles and hell hounds.
   - An elegant bedroom with lots of loot and XP.
   - A library with almost nothing in it.
5. **Tyranthraxus.**
   - He has possessed a **storm giant**. In the game data his record is AC −7, 100 HP and THAC0 1.
   - His lightning bolts do around 50–60 damage. A couple of dozen margoyles and about ten high priests back him; the priests cast Hold Person.
   - Buff with Haste, Bless, Prayer, Enlarge and Protection from Evil. Fireball the priests and margoyles to clear a lane, then send hasted, enlarged fighters with your best weapons at the giant.
   - The CRPG Addict's killing blow came from a fighter with the long sword +5 and the girdle of giant strength.
6. **The ending.**
   - His spirit rises from the giant and tries to escape through the Pool. The Amulet stops him from possessing you, and the Gauntlet shatters the Pool.
   - "Tyranthraxus is slain this day."
   - **Your final bond fades.** The Knights of Myth Drannor take you to a feast in Shadowdale.

### 5.17 Optional areas and the shared side dungeons

| Where you search | What you find | Map |
|---|---|---|
| Voonlar — war-blasted quarter | Looters, Moander cultists, shambling mounds. Cultists merge into a **Bit o' Moander**. | 06 |
| Phlan — unconquered part of the city | Cultists, mounds and vegepygmies. Good for grinding. | 06 |
| Ashabenford — dark pit | A man with a gem summons "the Protector" (a dracolich). Later he smashes it, releasing salamanders and efreeti. The shards are still worth 15 gems. | 12 |
| Essembra — twisting cavern | Salamanders, efreeti and drow fighters. | 12 |
| Shadowdale — dank cavern | A wounded man says drow took the magistrate's daughter below. Beat two drow groups, then save her from black dragons. Take her home for a reward. **Tarsus** will ferry you back to the surface for a fee. | 12 |
| Hillsfar — eerie block of ruins | Phase spiders, margoyles, priests of Bane, hell hounds, and pirates digging for treasure. | 16 |
| Teshwave — ruins | Find a note, then a pirate treasure map, then the buried treasure, over three random encounters. One teleporter leads into a loop of empty rooms; use **Look** to find a way out. | 16 |

In most of these side areas you can leave almost anywhere by using **Look**.

### 5.18 Journal entries you'll meet

The game tells you to read these. This index says where each turns up, without spoiling the text.

| Entry | Where | Entry | Where |
|---|---|---|---|
| 1 | Start (introduction) | 29 | Hideout library |
| 3 | Pit: Alias's story | 30 | Beholder Cave: Dexam |
| 4 | Thieves' Guild: sewer map | 31 | Tilverton inn |
| 5 | Ruins: Tirsheya | 32 | Zhentil Keep gate |
| 7 | Beholder Cave: Fzoul | 33 | Glen: the "Red Plume" (a trap) |
| 9 | Hideout office | 34 | Yulash looters |
| 11 | Hideout: the leader | 36 | Wilderness: Zhentarim monster army |
| 12 | Dark Shrine: Dimswart | 38 | Tilverton: Filani |
| 15 | Tower roof | 41 | Sewers: paper scrap |
| 17 | Tilverton tavern | 44 | Dracolich Cave: Silk |
| 19 | Temple of Gond | 46 | Pit: dead Zhentarim |
| 20 | Pit: map | 48 | Temple: Tyranthraxus |
| 21 | Zhentil Keep: pickpocketing | 50, 51 | Zhentil Keep: Olive |
| 22, 52 | Yulash commander, map | 53, 54 | Hideout ending |
| 23 | Zhentil Keep arena betting | 56 | Glen: Nameless |
| 25 | Glen: elf spirit (a trap) | 57 | Ruins: rakshasa lord |
| 26, 27 | Hideout | 58 | Shadow Gap inn |
| | | 59 | Beholder Cave map |

Several other entries aren't tied to any event by the sources used here, for example 2, 10, 16, 40, 43 and 47 (Tiamat, and a resurrected Cadorna under Dagger Falls). The journal warns that some entries are false.

---

## 6. Maps

**Where these maps come from.**
- Every map below is **decoded from the game's own level files** (`GEO2`–`GEO6.DAX`) by this repository's trainer, not drawn by hand. The walls, doors and passable edges are the game's.
- The game stores **16 maps**. Several areas share one map, and some areas have no map of their own.

**About the names.** The image files carry the names an earlier pass guessed from monster lists, and **most of those names are wrong**. The headings below re-identify each map:
1. Each level file pairs with the game script of the same number.
2. The script's text was decoded and read: "Sewers of Tilverton", "You are entering the hideout", "Tower of Oxam", and so on.
3. Two shared maps were checked by their shape. Maps 01 and 05 are each split down the middle by an unbroken wall, matching the Tilverton/Thieves' Guild split and the two levels of the Pit.

The file names are kept as they are, so a file name and its heading can disagree.

**Legend.** North is up. Each map is a 16×16 grid, counted from (0, 0) at the north-west corner, x eastward and y southward.

| Colour | Meaning |
|---|---|
| Dark square | Walkable floor |
| Mid-grey square | Sealed or unreachable square |
| Light grey edge | Wall |
| Green edge | Door |
| Gold edge | Passable edge drawn as a wall: an illusory wall or secret passage |

### Map 01 — Tilverton (west half) and the Thieves' Guild (east half)
![Tilverton and the Thieves' Guild](maps/CurseOfTheAzureBonds/01-tilverton-streets-map.svg)

*Decoded from GEO2 block 1. The halves are separated by an unbroken north–south wall; the Guild's script (block 2) has no map of its own. High confidence.*

### Map 02 — Tilverton Sewers *(file name says "the Pit")*
![Tilverton Sewers](maps/CurseOfTheAzureBonds/02-tilverton-the-pit-map.svg)

*GEO2 block 3. Its script opens with "…the foul smelling, slime covered sewers of Tilverton". High confidence.*

### Map 03 — Fire Knives' Hideout *(file name says "Sewers")*
![Fire Knives' Hideout](maps/CurseOfTheAzureBonds/03-tilverton-sewers-map.svg)

*GEO2 block 4. Its script contains "You are entering the hideout", the torture rack, the blade barrier and the leader. High confidence.*

### Map 04 — Yulash
![Yulash](maps/CurseOfTheAzureBonds/04-yulash-ruined-town-map.svg)

*GEO3 block 16: Red Plume checkpoints, the commander, the barracks and the Pit entrance. High confidence.*

### Map 05 — The Pit of Moander, upper and lower levels *(file name says "Yulash — Tunnels")*
![The Pit of Moander](maps/CurseOfTheAzureBonds/05-yulash-tunnels-map.svg)

*GEO3 block 17. Its script covers the arrival, Alias and Dragonbait. The lower level (Mogion's altar, script block 18) has no map of its own; this map is split down the middle, so the second half is very likely the lower level. Upper level: high confidence. Lower level: inferred.*

### Map 06 — Shared side dungeon: Voonlar's war-blasted quarter and Phlan's unconquered city *(file name says "Temple of Moander")*
![Voonlar and Phlan ruins](maps/CurseOfTheAzureBonds/06-temple-of-moander-map.svg)

*GEO3 block 21. Its script contains both "a war blasted section of the city" and "an unconquered part of the city", plus the cultists who become a Bit o' Moander. Medium-high confidence. It is **not** Mogion's temple.*

### Map 07 — Zhentil Keep
![Zhentil Keep](maps/CurseOfTheAzureBonds/07-zhentil-keep-streets-map.svg)

*GEO4 block 32: the inn, shops, magistrate, Olive, and the temple door. High confidence. The court and arena script (block 35) has no map of its own.*

### Map 08 — The Dark Shrine (Temple of Bane) *(file name says "Upper Level")*
![The Dark Shrine](maps/CurseOfTheAzureBonds/08-zhentil-keep-upper-level-map.svg)

*GEO4 block 33: Dimswart's cell, the sealed doors, the scrying room and the box under the altar. High confidence.*

### Map 09 — Oxam's Tower and caverns *(file name says "Zhentil Keep — Dungeon")*
![Oxam's Tower](maps/CurseOfTheAzureBonds/09-zhentil-keep-dungeon-map.svg)

*GEO4 block 37. Its script names the Tower of Oxam and the Beholder Corps conference and offers "return to Dagger Falls". High confidence. The Beholder Cave (script block 34) has no map of its own, and the sources don't establish which map it borrows.*

### Map 10 — The Dracolich Cave (and possibly Hap) *(file name says "Dracandros — Grounds")*
![The Dracolich Cave](maps/CurseOfTheAzureBonds/10-dracandros-grounds-map.svg)

*GEO5 block 50: Silk, the lava tube and its casks, and Crimdrac. High confidence. Hap's script (block 49) has no map of its own and may share this one; unconfirmed.*

### Map 11 — The Red Wizard's Tower
![The Red Wizard's Tower](maps/CurseOfTheAzureBonds/11-dracandros-tower-map.svg)

*GEO5 block 51: the roof, the Trial of the Sphere, the laboratory and Dracandros. Several storeys are packed onto one grid, which is why only 87 of its 256 squares can be walked on. High confidence.*

### Map 12 — Shared cave map: Ashabenford, Essembra, Shadowdale *(file name says "Dracandros — Vault")*
![Shared cave map](maps/CurseOfTheAzureBonds/12-dracandros-vault-map.svg)

*GEO5 block 53. Its script holds the dark pit, the twisting cavern, the dank cavern, Tarsus, the kidnapped daughter and the gem man. Medium-high confidence. The dracolich Crimdrac is **not** here; he's on map 10.*

### Map 13 — The Burial Glen *(file name says "Outer Ruins")*
![The Burial Glen](maps/CurseOfTheAzureBonds/13-myth-drannor-outer-ruins-map.svg)

*GEO6 block 64: the elven spirits, the red web, the thri-kreen and the spiders' crypts. High confidence.*

### Map 14 — The Ruins of Myth Drannor *(file name says "Inner Ruins")*
![The Ruins of Myth Drannor](maps/CurseOfTheAzureBonds/14-myth-drannor-inner-ruins-map.svg)

*GEO6 block 66: Tirsheya, Beyrha, the storehouse, the hell-hound chase and the sewer into the temple. High confidence.*

### Map 15 — The Grand Ruined Temple *(file name says "Catacombs")*
![The Grand Ruined Temple](maps/CurseOfTheAzureBonds/15-myth-drannor-catacombs-map.svg)

*GEO6 block 67: the kitchen entry, the chapel and the Pool, Nameless, and Tyranthraxus. This is the final area. High confidence.*

### Map 16 — Shared ruins map: Hillsfar and Teshwave *(file name says "Sanctum")*
![Hillsfar and Teshwave ruins](maps/CurseOfTheAzureBonds/16-myth-drannor-sanctum-map.svg)

*GEO6 block 69: "an eerie block of ruins", river pirates and their buried treasure. Medium-high confidence. Tyranthraxus is **not** here; he's on map 15.*

---

## 7. Reference

### 7.1 Weapons (Rule Book p. 25)

Polearms are marked +. Classes: f = fighter (also paladin and ranger), cl = cleric, th = thief, mu = magic-user.

| Weapon | Damage vs man-sized | vs larger | Hands | Classes |
|---|---|---|---|---|
| Axe, hand | 1–6 | 1–4 | 1 | f |
| Bardiche+ | 2–8 | 3–12 | 2 | f |
| Bastard sword | 2–8 | 2–16 | 2 | f |
| Battleaxe | 1–8 | 1–8 | 1 | f |
| Bec de corbin+ | 1–8 | 1–6 | 2 | f |
| Bill-guisarme+ | 2–8 | 1–10 | 2 | f |
| Bo stick | 1–6 | 1–3 | 2 | f |
| Broad sword | 2–8 | 2–7 | 1 | f, th |
| Club | 1–6 | 1–3 | 1 | f, cl, th |
| Dagger | 1–4 | 1–3 | 1 | f, mu, th |
| Dart | 1–3 | 1–2 | 1 | f, mu, th |
| Fauchard+ | 1–6 | 1–8 | 2 | f |
| Fauchard-fork+ | 1–8 | 1–10 | 2 | f |
| Flail | 2–7 | 2–8 | 1 | f, cl |
| Fork, military+ | 1–8 | 2–8 | 2 | f |
| Glaive+ | 1–6 | 1–10 | 2 | f |
| Glaive-guisarme+ | 2–8 | 2–12 | 2 | f |
| Guisarme+ | 2–8 | 1–8 | 2 | f |
| Guisarme-voulge+ | 2–8 | 2–8 | 2 | f |
| Halberd+ | 1–10 | 2–12 | 2 | f |
| Hammer, lucern+ | 2–8 | 1–6 | 1 | f |
| Hammer | 2–5 | 1–4 | 1 | f, cl |
| Javelin | 1–6 | 1–6 | 1 | f |
| Jo stick | 1–6 | 1–4 | 1 | f |
| Long sword | 1–8 | 1–12 | 1 | f, th |
| Mace | 2–7 | 1–6 | 1 | f, cl |
| Morning star | 2–8 | 2–7 | 1 | f |
| Partisan+ | 1–6 | 2–7 | 2 | f |
| Pick, military | 2–5 | 1–4 | 1 | f |
| Pike, awl+ | 1–6 | 1–12 | 1 | f |
| Quarterstaff | 1–6 | 1–6 | 2 | f, cl, mu |
| Ranseur+ | 2–8 | 2–8 | 2 | f |
| Scimitar | 1–8 | 1–8 | 1 | f, th |
| Short sword | 1–6 | 1–8 | 1 | f, th |
| Spear | 1–6 | 1–8 | 1 | f |
| Spetum+ | 2–7 | 2–12 | 2 | f |
| Trident | 2–7 | 3–12 | 1 | f |
| Two-handed sword | 1–10 | 3–18 | 2 | f |
| Voulge+ | 2–8 | 2–8 | 2 | f |
| Composite long bow | 1–6 | 1–6 | 2 | f |
| Composite short bow | 1–6 | 1–6 | 2 | f |
| Long bow | 1–6 | 1–6 | 2 | f |
| Short bow | 1–6 | 1–6 | 2 | f, th |
| Light crossbow | 1–4 | 1–4 | 2 | f |
| Sling | 2–5 | 2–7 | 1 | f, th |
| Staff sling | 2–8 | 3–9 | 2 | f, cl |

- Bows need readied arrows and fire twice a round. The light crossbow needs readied quarrels and fires once.
- **Slings and staff slings need no ammunition.** Anyone allowed to use them can pester a caster they can't reach.
- The armour-and-weapon table (p. 23) restricts magic-users to dagger, dart and staff, and thieves to club, dagger, dart, sling, short bow and one-handed swords.

### 7.2 Armour (Rule Book p. 26)

| Armour | AC | Weight (coins) | Max move |
|---|---|---|---|
| None | 10 | 0 | — |
| Leather | 8 | 50* | 12 |
| Padded | 8 | 100 | 9 |
| Studded leather | 7 | 200 | 9 |
| Ring mail | 7 | 250 | 9 |
| Scale mail | 6 | 400 | 6 |
| Chain mail | 5 | 300 | 9 |
| Splint mail | 4 | 400 | 6 |
| Banded mail | 4 | 350 | 9 |
| Plate mail | 3 | 450 | 6 |
| Small shield | −1 AC | 50 | — |

\*The game's own item data gives leather a weight of **150**, not the rule book's 50 (decoded by this repository from `ITEM*.DAX`). Plate (450) and chain (300) match the book. A heavily loaded character is limited to 3 squares a turn whatever armour they wear.

### 7.3 Experience tables (Rule Book pp. 26–27)

**Cleric** — hit dice d8; at 10th level, 9d8+2. Spell columns are spell levels 1–5.

| Lvl | XP | Spells 1–5 |
|---|---|---|
| 1 | 0 | 1 |
| 2 | 1,501 | 2 |
| 3 | 3,001 | 2 1 |
| 4 | 6,001 | 3 2 |
| 5 | 13,001 | 3 3 1 |
| 6 | 27,501 | 3 3 2 |
| 7 | 55,001 | 3 3 2 1 |
| 8 | 110,001 | 3 3 3 2 |
| 9 | 225,001 | 4 4 3 2 1 |
| 10 | 450,001 | 4 4 3 3 2 |

**Wisdom bonus spells** for clerics, by spell level 1/2/3/4. They only apply at spell levels the cleric already has.

| WIS | Bonus |
|---|---|
| 13 | +1 / – / – / – |
| 14 | +2 / – / – / – |
| 15 | +2 / +1 / – / – |
| 16 | +2 / +2 / – / – |
| 17 | +2 / +2 / +1 / – |
| 18 | +2 / +2 / +1 / +1 |

**Fighter** — d10, then +3 per level after 9th.

| Lvl | XP | Lvl | XP |
|---|---|---|---|
| 1 | 0 | 7 | 70,001 |
| 2 | 2,001 | 8 | 125,001 |
| 3 | 4,001 | 9 | 250,001 |
| 4 | 8,001 | 10 | 500,001 |
| 5 | 18,001 | 11 | 750,001 |
| 6 | 35,001 | 12 | 1,000,001 |

**Paladin** — d10. Clerical spells: 1 first-level spell at 9th, 2 at 10th, and 2 first plus 1 second at 11th.

| Lvl | XP | Lvl | XP |
|---|---|---|---|
| 1 | 0 | 7 | 95,001 |
| 2 | 2,751 | 8 | 175,001 |
| 3 | 5,501 | 9 | 350,001 |
| 4 | 12,001 | 10 | 700,001 |
| 5 | 24,001 | 11 | 1,050,001 |
| 6 | 45,001 | | |

**Ranger** — 2d8 at 1st level. First-level spells: 1 druid at 8th, plus 1 magic-user at 9th, then 2/1 at 10th and 2/2 at 11th.

| Lvl | XP | Lvl | XP |
|---|---|---|---|
| 1 | 0 | 7 | 90,001 |
| 2 | 2,251 | 8 | 150,001 |
| 3 | 4,501 | 9 | 225,001 |
| 4 | 10,001 | 10 | 325,001 |
| 5 | 20,001 | 11 | 650,001 |
| 6 | 40,001 | | |

**Magic-user** — d4. Spell columns are spell levels 1–5.

| Lvl | XP | Spells 1–5 |
|---|---|---|
| 1 | 0 | 1 |
| 2 | 2,501 | 2 |
| 3 | 5,001 | 2 1 |
| 4 | 10,001 | 3 2 |
| 5 | 22,501 | 4 2 1 |
| 6 | 40,001 | 4 2 2 |
| 7 | 60,001 | 4 3 2 1 |
| 8 | 90,001 | 4 3 3 2 |
| 9 | 135,001 | 4 4 3 2 1 |
| 10 | 250,001 | 4 4 4 2 2 |
| 11 | 375,001 | 4 4 4 3 3 |

**Thief** — d6.

| Lvl | XP | Lvl | XP |
|---|---|---|---|
| 1 | 0 | 7 | 42,501 |
| 2 | 1,251 | 8 | 70,001 |
| 3 | 2,501 | 9 | 110,001 |
| 4 | 5,001 | 10 | 160,001 |
| 5 | 10,001 | 11 | 220,001 |
| 6 | 20,001 | 12 | 440,001 |

### 7.4 Spells (Rule Book pp. 18–24)

How to read the columns:
- **When:** C = combat only, K = camp only, B = both.
- **Range** is in squares, or T for touch.
- **Duration:** r = rounds, t = turns (10 minutes), lvl = caster level.

**Cleric, level 1**

| Spell | When | Range | Area | Duration | Effect |
|---|---|---|---|---|---|
| Bless | B | 6 | 5 dia | 6r | Allies +1 to hit. Misses anyone already next to an enemy. |
| Curse | C | 6 | 5 dia | 6r | Enemies −1 to hit, no save. Misses any enemy already next to your side. |
| Cure Light Wounds | B | T | 1 | — | Heals 1–8. |
| Cause Light Wounds | C | T | 1 | — | 1–8 damage, no save. |
| Detect Magic | B | 3 | 1 | 1t | Magic items show with an asterisk. |
| Protection from Evil | B | T | 1 | 3r/lvl | +2 AC and saves against evil attackers. |
| Protection from Good | B | T | 1 | 3r/lvl | +2 AC and saves against good attackers. |
| Resist Cold | B | T | 1 | 1t/lvl | Half cold damage, +3 on saves against cold. |

**Cleric, level 2**

| Spell | When | Range | Area | Duration | Effect |
|---|---|---|---|---|---|
| Find Traps | K | 3 | 1 | 3t | Reveals traps in your path. |
| Hold Person | C | 6 | 1–3 targets | 4r+lvl | Paralyses humanoids. |
| Resist Fire | B | T | 1 | 1t/lvl | Half fire damage, +3 on saves against fire. |
| Silence 15' Radius | C | 12 | 3 dia | 2r/lvl | The target and everyone adjacent can't cast. |
| Slow Poison | K | T | 1 | 1 hr/lvl | Revives a poisoned character until it ends. |
| Snake Charm | C | 3 | all | 5–8r | Paralyses snakes up to the caster's HP total. |
| Spiritual Hammer | C | 3 | 1 | 1r/lvl | A readied magic hammer that strikes at range. |

**Cleric, level 3**

| Spell | When | Range | Area | Duration | Effect |
|---|---|---|---|---|---|
| Cure Blindness | B | T | 1 | — | Ends Cause Blindness. |
| Cause Blindness | C | T | 1 | — | Target's to-hit, AC and saves suffer. |
| Cure Disease | K | T | 1 | — | Ends disease. |
| Cause Disease | C | T | 1 | — | Disease that drains STR and HP. |
| Dispel Magic | C | 6 | 3×3 | — | Ends spells with no specific counter. |
| Prayer | B | 0 | 3 dia | 1r/lvl | Your side +1 to hit and saves, enemies −1. |
| Remove Curse | B | T | 1 | — | Ends Bestow Curse. Lets you un-ready cursed items. |
| Bestow Curse | C | T | 1 | 1t/lvl | Target −4 to hit and saves. |

**Cleric, level 4**

| Spell | When | Range | Area | Duration | Effect |
|---|---|---|---|---|---|
| Cure Serious Wounds | B | T | 1 | — | Heals 3–17. |
| Cause Serious Wounds | C | T | 1 | — | 3–17 damage, no save. |
| Neutralize Poison | K | T | 1 | — | Cures poison properly. |
| Poison | C | T | 1 | — | Save or die. |
| Protection from Evil 10' Radius | B | T | 2 dia | 1t/lvl | +2 AC and saves for the target and adjacent allies against evil. |
| Sticks to Snakes | C | 3 | 1 | 1r/lvl | The target can't attack, move or cast. |

**Cleric, level 5**

| Spell | When | Range | Area | Duration | Effect |
|---|---|---|---|---|---|
| Cure Critical Wounds | B | T | 1 | — | Heals 6–27. |
| Cause Critical Wounds | C | T | 1 | — | 6–27 damage, no save. |
| Dispel Evil | B | T | 1 | 1r/lvl | +7 AC against summoned evil creatures. A hit forces the creature to save or be dispelled. |
| Flame Strike | C | 6 | 1 | — | 6–48 damage, half on a save. |
| Raise Dead | K | 3 | 1 | — | Revives any non-elf. |
| Slay Living | C | 3 | 1 | — | Save or die; 3–17 damage even on a save. |

**Druid, level 1** (rangers of 8th level and up)

| Spell | When | Range | Area | Duration | Effect |
|---|---|---|---|---|---|
| Detect Magic | B | 0 | 1 | 12r | As the cleric spell. |
| Entangle | C | 8 | 4 dia | 1t | Movement drops to 0. Outdoors only. |
| Faerie Fire | C | 8 | 8 dia | 4r/lvl | Enemies' AC worsens by 2. |
| Invisibility to Animals | B | T | 1 | 1t+1r/lvl | Animals −4 to hit you. Doesn't work on intelligent or enchanted beasts. |

**Magic-user, level 1**

| Spell | When | Range | Area | Duration | Effect |
|---|---|---|---|---|---|
| Burning Hands | C | T | 1 | — | 1 damage per caster level, no save. |
| Charm Person | C | 12 | 1 | — | A humanoid switches sides for the fight. |
| Detect Magic | B | 0 | 1 | 2r/lvl | Magic items show with an asterisk. |
| Enlarge | B | ½/lvl | 1 | 1t/lvl | Bigger and stronger, as strong as an ogre at caster level 6. Doesn't work on imported 18+ STR characters (see §9.2). |
| Reduce | B | ½/lvl | 1 | — | Ends Enlarge. |
| Friends | K | 0 | all | 1r/lvl | Caster's CHA +2–8 for a parley. |
| Magic Missile | C | 6+lvl | 1 | — | 2–5 per missile, no save. 1 missile at levels 1–2, rising to 6 at level 11. |
| Protection from Evil | B | T | 1 | 2r/lvl | As the cleric spell. |
| Protection from Good | B | T | 1 | 2r/lvl | As the cleric spell. |
| Read Magic | K | 0 | 1 | 2r/lvl | Identifies a readied scroll. |
| Shield | B | 0 | 1 | 5r/lvl | Blocks Magic Missile. Better AC and saves. |
| Shocking Grasp | C | T | 1 | — | 1–8 +1 per level. |
| Sleep | C | 3+lvl | 1–16 | 5r/lvl | No save. Up to sixteen 1-HD targets, or one 4-HD target. Nothing of 5+ HD. |

**Magic-user, level 2**

| Spell | When | Range | Area | Duration | Effect |
|---|---|---|---|---|---|
| Detect Invisibility | B | lvl | all | 5r/lvl | See invisible targets. |
| Invisibility | B | T | 1 | — | Melee −4 against you, no missile targeting. Ends when you attack. |
| Knock | K | 6 | lvl | — | Opens locks. Castable from the door menu. |
| Mirror Image | B | 0 | 1 | 2r/lvl | 1–4 decoys. |
| Ray of Enfeeblement | C | 1+¼/lvl | 1 | 1r/lvl | STR −25%, plus 2% per level. |
| Stinking Cloud | C | 3 | 2×2 | 1r/lvl | Paralysed 2–5 rounds. On a save, nauseous with worse AC. |
| Strength | K | T | 1 | 6t/lvl | STR +1–8, depending on class. |

**Magic-user, level 3**

| Spell | When | Range | Area | Duration | Effect |
|---|---|---|---|---|---|
| Blink | B | 0 | 1 | 1r/lvl | Can't be hit after acting each round. |
| Dispel Magic | C | 12 | 3×3 | — | As the cleric spell. |
| Fireball | C | 10+lvl | 2 rad (3 indoors) | — | 1d6 per level, half on a save. |
| Haste | B | 6 | 5 dia | 3r+lvl | Double movement and melee attacks. |
| Hold Person | C | 12 | 1–4 targets | 2r/lvl | Paralyses humanoids. |
| Invisibility 10' Radius | B | T | 2 dia | — | Everyone adjacent to the caster turns invisible. |
| Lightning Bolt | C | 4+lvl | 4 or 8 line | — | 1d6 per level, half on a save. **Rebounds off walls.** |
| Protection from Evil 10' Radius | B | T | 2 dia | 2r/lvl | |
| Protection from Normal Missiles | B | T | 1 | 1t/lvl | Immune to non-magical missiles. |
| Slow | C | 9+lvl | 5 dia | 3r+lvl | Affects 1 target per level. Halves movement and attacks. Cancels Haste. |

**Magic-user, level 4**

| Spell | When | Range | Area | Duration | Effect |
|---|---|---|---|---|---|
| Charm Monster | C | 6 | 1+ | — | Any living creature: 2–8 first-level targets, down to 1 of 4th level or above. |
| Confusion | C | 12 | 2–16, 3 rad | 2r+1/lvl | Targets save each round or wander, rage, flee or go berserk. |
| Dimension Door | C | 0 | 1 | — | Teleports the caster on the battlefield. |
| Fear | C | 0 | 6×3 cone | 1r/lvl | Everything in the area flees. |
| Fire Shield (2 types) | B | 0 | 1 | 2r+1/lvl | Melee attackers take double the damage they deal. Choose heat or cold. |
| Fumble | C | lvl | 1 | 1r/lvl | Can't move or attack. Slowed on a save. |
| Ice Storm | C | lvl | 5 dia | — | 3–30 damage, no save. |
| Minor Globe of Invulnerability | B | 0 | 1 | 1r/lvl | Blocks incoming spells of levels 1–3. |
| Remove Curse | B | T | 1 | — | As the cleric spell. |
| Bestow Curse | C | T | 1 | 1t/lvl | As the cleric spell. |

**Magic-user, level 5**

| Spell | When | Range | Area | Duration | Effect |
|---|---|---|---|---|---|
| Cloudkill | C | 1 | 3×3 | 1r/lvl | Kills ≤4 HD outright. 4+1 to 5+1 HD save at −4 or die; up to 6 HD save or die. |
| Cone of Cold | C | 0 | ½/lvl cone | — | (1d4+1) per level, half on a save. |
| Feeblemind | C | 1/lvl | 1 | — | INT and WIS drop to 3. Only a temple Heal cures it. |
| Hold Monster | C | ½/lvl | 1–4 targets | 1r/lvl | Paralyses any living creature. |

### 7.5 Bestiary (from the game's own monster data)

This repository decoded these numbers from the game's monster archives (`MON*CHA.DAX`), so they're the game's own values rather than a transcription.
- **THAC0** is the base value.
- Named NPCs and the armed humans the engine kits out when an encounter is built are stored **unarmoured (AC 10)**. Their real AC in a fight is better.
- **XP** is what one kill pays.
- **Archive** is the set of game files that contains the creature:
  - 1 = wilderness;
  - 2 = Tilverton;
  - 3 = Yulash, the Pit and the Voonlar/Phlan side areas;
  - 4 = Zhentil Keep, the Beholder Cave and Oxam's Tower;
  - 5 = Hap, the caves and the Red Wizard's Tower;
  - 6 = Myth Drannor and the Hillsfar/Teshwave ruins.

| Creature | XP | HP | AC | THAC0 | Archive |
|---|---:|---:|---:|---:|---|
| Dracolich | 13,200 | 66 | −6 | 7 | 1, 5 |
| Beholder | 12,900 | 75 | 0 | 7 | 4 |
| Bit o' Moander | 11,500 | 140 | 0 | 7 | 3 |
| Tyranthraxus | 5,850 | 100 | −7 | 1 | 6 |
| Dark elf lord | 4,900 | 108 | 0 | 10 | 4, 5 |
| Black dragon | 4,250 | 48 | 3 | 12 | 1, 5 |
| Dracandros | 2,850 | 32 | 10* | 16 | 5 |
| Mogion | 2,850 | 60 | 10* | 14 | 3 |
| Giant slug | 2,000 | 60 | 5 | 9 | 3 |
| Zhentarim cleric | 2,000 | 48 | 2 | 18 | 3 |
| Zhentarim mage | 2,000 | 25 | 8 | 19 | 3 |
| Efreeti | 1,950 | 55 | 2 | 10 | 5 |
| Ettin | 1,950 | 70 | 3 | 10 | 1 |
| Shambling mound | 1,800 | 65 | 0 | 10 | 3 |
| Neo-otyugh | 1,500 | 72 | 0 | 9 | 2 |
| High priest | 1,350 | 60 | 10* | 14 | 4, 6 |
| Zhentarim fighter | 1,350 | 58 | 10* | 12 | 3 |
| Rakshasa | 925 | 35 | −4 | 13 | 4, 6 |
| Wyvern | 925 | 42 | 3 | 12 | 5 |
| Priest of Bane | 900 | 48 | 10* | 16 | 6 |
| Hooded medusa | 850 | 42 | 0 | 13 | 4 |
| Salamander | 825 | 42 | 3 | 15 | 5 |
| Zhentil mage | 825 | 19 | 8 | 19 | 4 |
| Thri-kreen | 800 | 33 | 5 | 13 | 6 |
| Otyugh | 700 | 40 | 3 | 12 | 2, 4 |
| Phase spider | 700 | 35 | 5 | 13 | 6 |
| Dark elf cleric | 650 | 42 | 4 | 16 | 5 |
| Dark elf mage | 650 | 20 | 4 | 16 | 5 |
| Zhentil cleric | 625 | 40 | 2 | 18 | 4 |
| Manticore | 525 | 33 | 4 | 14 | 4 |
| Troll | 525 | 36 | 4 | 13 | 2 |
| Displacer beast | 475 | 35 | 2 | 13 | 1 |
| Large vegepygmy | 425 | 30 | 4 | 14 | 3 |
| Minotaur | 400 | 33 | 1 | 13 | 4 |
| Anhkheg | 390 | 40 | 2 | 12 | 5 |
| Griffon | 375 | 42 | 3 | 13 | 4 |
| Red Plume (veteran) | 375 | 40 | 10* | 14 | 3 |
| Zhentil fighter (veteran) | 375 | 40 | 10* | 14 | 4 |
| Cultist (elite) | 350 | 24 | 4 | 19 | 3 |
| Fire Knife | 350 | 26 | 1 | 19 | 1, 2 |
| Margoyle | 350 | 30 | 2 | 13 | 6 |
| Thief | 350 | 24 | 2 | 19 | 2 |
| Giant spider | 315 | 24 | 4 | 15 | 6 |
| Hell hound | 250 | 35 | 4 | 13 | 6 |
| Dark elf fighter | 225 | 38 | 4 | 16 | 5 |
| Knight | 225 | 54 | 4 | 16 | 2 |
| Looter | 225 | 20 | 2 | 19 | 3 |
| Owl bear | 225 | 27 | 5 | 15 | 5 |
| Mage | 205 | 12 | 8 | 20 | 2 |
| Bugbear | 135 | 24 | 5 | 16 | 1 |
| Small vegepygmy | 120 | 15 | 4 | 16 | 3 |
| Ogre | 90 | 21 | 5 | 15 | 4 |
| Worg | 90 | 44 | 5 | 15 | 1 |
| Centaur | 85 | 28 | 4 | 15 | 1 |
| Royal guard | 85 | 21 | 4 | 18 | 2 |
| Crocodile | 60 | 16 | 5 | 16 | 1, 2 |
| Hippogriff | 60 | 25 | 5 | 16 | 1 |
| Lizard man | 50 | 15 | 5 | 16 | 1 |
| Bar patron | 35 | 16 | 5 | 19 | 2 |
| Fighting dog | 35 | 12 | 5 | 16 | 2 |
| Monkey | 20 | 6 | 5 | 18 | 2 |

\*Stored unarmoured; equipped when the encounter is built.

The game also stores records for the NPCs who join you: Alias (fighter, 48 HP), Dragonbait (paladin, 50 HP) and Akabar bel Akash (magic-user, 15 HP).

**Bestiary notes** (from the journal and the walkthrough sources):
- **Trolls** regenerate unless the damage is fire. GameBanshee: kill the rest fast, or stand a character on the square where the troll fell.
- **Shambling mounds** are immune to fire and *strengthened* by lightning. Use the wand of defoliation.
- **Rakshasas** are immune to much magic and die to a blessed crossbow bolt.
- **Thri-kreen** dodge missiles and paralyse with their bite.
- **Phase spiders** can't be hit after they strike.
- **Margoyles** need magic weapons to hit.
- **Medusae** petrify with their gaze.
- **Beholders** negate spells with the central eye and are deadliest at short range. A **gas spore** looks like one and explodes when hit.

### 7.6 Notable items and where they are

| Item | Where |
|---|---|
| Dust of disappearance; deep red ioun stone (+1 DEX) | Thieves' Guild treasure room |
| Bracers AC 4, girdle of the dwarves, pink-and-green ioun stone, staff sling +1 | Sewers, after the Bonegrinder trolls |
| Frost brand long sword +3, flame tongue long sword +1, elfin chain, necklace of missiles; **cursed** bracers AC 10 | Fire Knives' armoury |
| Long sword +2 dragon slayer, pale blue ioun stone (+1 STR), gauntlets of dexterity, mace +3 | Fireproof casks, Dracolich Cave |
| Plate mail +3, shield +2 | Dark elf lord, Red Wizard's Tower |
| Helm of Dragons, wand of fireballs, wand of ice storm, ring of wizardry, ring of protection +3, bracers AC 2, scarlet-and-blue ioun stone (+1 INT); **cursed** robe of powerlessness | Dracandros |
| Wand of defoliation | Dead cleric, Yulash |
| Gauntlet of Moander, cloak of displacement, incandescent blue ioun stone (+1 WIS), plate mail +3 | Mogion, Pit of Moander |
| Wand of paralysation, arrows +1; **cursed** berserker long sword +2 | Box under the Dark Shrine altar |
| Amulet of Lathander | Dexam, Beholder Cave |
| Long bow +3, 20 arrows +3 | Rakshasa ambush, Burial Glen |
| Light crossbow +5, 12 blessed quarrels, ring of invisibility, ring of protection +2, staff sling +3 | The glen's queen, if the spirits are content |
| Long sword +5, girdle of giant strength (STR 24), gauntlets of dexterity | Hidden cache, Ruins of Myth Drannor |

### 7.7 Tavern tales worth acting on

A few tales are useful once you've heard them:

| Tale | Gist |
|---|---|
| 4 | Tilverton's sewer is dangerous. |
| 15, 17 | Shambling mounds smother you; hack them apart quickly. |
| 16, 48 | Keep your distance from beholders. More than three probably means the Mulmaster Beholder Corps. |
| 20, 43 | Shaky walls and sinkholes in Yulash. |
| 42 | Be humble around Zhentil Keep soldiers. |
| 44 | Red Wizards like fire creatures; cold attacks work best against them. |
| 53 | Be polite to Bane priests. |

---

## 8. Tips & strategy

**Party management and resting.**
1. **Rest and Fix after every real fight**, somewhere safe: an inn, a cleared room, the Yulash barracks or the tower roof. Fix turns your clerics' spare slots into healing without your doing it by hand.
2. **Save before every scripted scene.** The Trial of the Sphere and the Pit can both cost you characters, and the Pit is a one-way trip.
3. **Identify before you equip.** Curse has several cursed items: bracers AC 10, the berserker sword and the robe of powerlessness. Detect Magic marks magic items with an asterisk; a shop identifies them for 200 gp.
4. **Train when you can.** After the hideout you can't go back to Tilverton. Teshwave and Dagger Falls have no hall.
5. **Don't bring a party with no women** if you want Silk's quest, the Swanmay mark and the dragon-egg reward.

**Combat.**
6. **Pre-buff before any fight you can see coming.** Haste, Prayer, Bless, Enlarge and Protection from Evil can be cast in camp or as you open. Bless and Curse miss anyone already in melee, so cast them before contact.
7. **Kill casters first.** Fire Knife mages, drow clerics and mages, Zhentarim priests, Mogion and the high priests are each more dangerous than the brutes around them. Silence 15' Radius and Hold Person are the counters.
8. **Mind the fireball radius indoors** (3 squares) **and the lightning-bolt bounce.** Both regularly hurt careless parties.
9. **Use the facing rules.** Put four characters around a big target so the third and fourth strike its weak rear. Line a thief up directly opposite the first attacker for a backstab.
10. **Keep a wand for each threat.** Defoliation for plants, fireballs for crowds, paralysation for big single targets. Don't burn charges on easy random fights.

**Getting through the story.**
11. **Respect the dead in Myth Drannor.** Don't loot graves, put the bones back in the crypts, and accept the spirits' blessing or forgiveness. That's what unlocks the queen's crossbow and blessed quarrels.
12. **Distrust friendly strangers in Myth Drannor.** Both the elf spirit with the magic word and the Red Plume with the heirloom bow are rakshasas.
13. **Before the last temple**, top up HP and spells and save in a separate slot. Carry Neutralize Poison, wands and healing potions, and make sure your best fighter carries the long sword +5 and the girdle of giant strength.
14. **Turn off encounter pictures and animations** (Alter → Pics) and raise message speed if the pace drags.

**Common mistakes.**
- Leaving Tilverton without training imported characters.
- Wearing unidentified bracers.
- Fighting Crimdrac or the drow barracks you don't need to fight.
- Hitting the "beholder" that is really a gas spore.
- Losing a character in the Trial of the Sphere without a save.
- Entering the Pit or the final temple under-prepared.

---

## 9. Cheats & exploits (no trainer needed)

Tags:
- **[Verified]** — confirmed by two independent sources, or by this repository's own evidence from the game files.
- **[Reported]** — one source only.

Everything here applies to the **DOS v1.3** build unless noted; other versions are untested.

### 9.1 Built-in cheat codes, debug modes and launch switches

- **`START STING` — debug mode** [Verified]. Add the word as the first parameter on the command line, with no dash.
  - Simeon Pilgrim, who reverse-engineered the DOS game for his own port, reports that it skips the title screen and lets **Ctrl+D** toggle a debug log written to `DEBUG.TXT`.
  - In debug mode, **Ctrl+Z** dumps each party member's active effects and **Ctrl+C** quits immediately.
  - Both `STING` and `debug.txt` are present as strings in this install's `START.EXE`.

- **`START STING Wooden` — developer test switches** [Verified]. "Wooden" must be the **second** parameter. A reader of Pilgrim's post found it needed a capital W.
  - **The area map works everywhere**, including places that normally refuse the Area command.
  - **Free training**: press **J** in a training hall. The string "Free training on/off" is in `GAME.OVR`. With it on, training:
    - costs nothing;
    - ignores the XP requirement, and grants the XP for the new level;
    - works on unconscious characters;
    - trains every class.
  - **"The Gods intervene!"**: press **Alt+X** or **–** (minus) in combat and every enemy dies. The message string is in `GAME.OVR`. Pilgrim lists this under the Wooden switch, so start with both words. None of the sources says whether a fight ended this way pays XP and treasure as normal.

- **Modify Character at creation** [Verified]. This is a documented feature, not a hidden one. The rule book (p. 7) says it "can change the character's ability scores and hit points" so a new character can match "a favorite AD&D character".
  - It's refused once a character has adventured; `GAME.OVR` contains the message "… can't be modified."
  - In practice it lets you set every score to your race's maximum before you leave the inn.

- **Unlimited re-rolls** [Verified, rule book]. *Roll again* at creation can be repeated as often as you like.

No typed in-game cheat codes are known for this version beyond the switches above.

### 9.2 Gameplay exploits and bugs

- **Item duplication with Remove and Load** [Reported]. Reported by a reader (jakey) on Simeon Pilgrim's blog. Pilgrim replied that it isn't one of the game's built-in cheats.
  1. Remove a character from the party, so they're written to disk, then save the game.
  2. Add the character back and trade them the items you want copied.
  3. Remove them again, so they're written to disk *with* the items.
  4. Load the save from step 1. The rest of the party still has the items.
  5. Add the character, who also has them.

  It works because a removed character is stored in their own `.GUY` file, separate from the saved game. This repository's analysis of the `SAVE` folder shows that layout.

- **Selling arrows one at a time** [Reported]. A GOG player (Garryl) reports that stacked items such as magic arrows and potions sell for about 1/20 of what the same items fetch one by one. A stack of ten arrows +1 cost 480 gold in Zhentil Keep, while each single arrow sold for 60. **Halve** a stack down to single items before selling, or buy stacks and sell singles for profit.

- **Underpriced wand in Zhentil Keep** [Reported]. Garryl also reports that the Zhentil Magic Shop sells a wand of magic missiles for 14,464 gold instead of 80,000: exactly 65,536 less, a 16-bit price overflow. A bargain if your shop shows the same price.

- **Flat prices at Weaponers of Cormyr** [Reported]. The same report says the Tilverton smithy charges 15 gold (3 pp) for most items whatever their listed price. That makes heavy armour cheap at the start.

- **Making an imported fighter's Strength permanent** [Reported]. Two reports in the same GOG thread:
  - Garryl: casting **Strength**, or using the **pale blue ioun stone**, on a character imported from *Pool* with 18 Strength raises them to their race and gender maximum (18/00 for a male human), and **the raise outlives the effect**. Characters created in Curse don't get this.
  - AurelianDragon, separately: ability changes become permanent on import.
  - Curse stores every ability score as a current/maximum pair (this repository's analysis), which fits imported characters arriving with mismatched values.

- **Free-riding NPCs** [Reported]. GameBanshee says that if Alias and Dragonbait join and you then remove them through the Alter menu, the game still treats them as present: you see their comments, but they take no share of the XP.

- **Endless XP in the side dungeons and the wilderness** [Reported]. GameBanshee reports that the optional areas (§5.17) make new enemies on each visit and "can yield as much experience as you want". Phlan's ruins are its grinding suggestion. Since levels are capped (§2.3), this mainly speeds a party to its caps.

- **Replaying the Trial of the Sphere** [Reported]. GameBanshee says the duel can be replayed for its money and random magic items. A loss destroys the duellist permanently, so save before each attempt.

- **Talking past fights instead of winning them** [Reported] (GameBanshee; see §4.9).
  - Surrendering to **Crimdrac** gets you a free escort to the tower.
  - **Sly** salamanders let you take their casks without a fight.
  - Thri-kreen leave if you name **Tyranthraxus** as your master.
  - **Dust of disappearance** turns the otherwise unwinnable Oxam conference into a win.

- **Blessed quarrels kill rakshasas in one hit** [Verified]. The journal's bestiary says a blessed crossbow bolt has slain them, and both GameBanshee and the CRPG Addict confirm the one-hit kills.

Bugs to know about, not exploits:
- **Enlarge does nothing** on a *Pool* import with 18+ Strength ("is unaffected") [Reported]. It works on characters created in Curse.
- **Dwarven imports** may lose a point of Constitution (19 → 18) [Reported].
- **Girdle of dwarvenkind** can strip high-CON bonus HP from imports [Reported].
- **Manual of bodily health** +1 CON can be lost in transfer [Reported].
- **The Tilverton training hall** can leave the interface in the wrong mode. Encamp and break camp to fix it [Reported].

All five come from the same GOG thread. The CRPG Addict also confirms that Feeblemind needs a temple's Heal [Verified, with the rule book].

### 9.3 Save and file tricks

- **Save often, in several slots** [Verified]. There are ten slots, A–J. The *Pool of Radiance* data card documents the slots, and Curse saves are lettered the same way (`SAVGAMA.DAT`). Keep a spare slot from before each one-way area: the Pit, the Dark Shrine and the final temple.

- **Back up the `SAVE` folder** [Verified, from this install]. It holds everything:
  - the saved games (`SAVGAMx.DAT`, the ~13 KB game-state block with coordinates, clock, and quest flags);
  - each party member's record and effects (`CHRDATAn.SAV`, `.FX`, `.ITM`);
  - characters stored on disk (`.GUY`).

  Each `CHRDATAn.SAV` and `.GUY` file is a flat 422-byte (`0x1A6`) character record that directly mirrors the in-memory party representation: Pascal-length name at `0x00`, seven (current, maximum) ability-score pairs at `0x10`–`0x1D` (STR, INT, WIS, DEX, CON, CHA, and exceptional STR %), HP max at `0x78`, seven 16-bit currency fields at `0xFB`–`0x108` (copper, silver, electrum, gold, platinum, gems, jewelry), and class levels at `0x109`–`0x110`. The `.FX` files store 9-byte active-effect records. Copying the folder is a complete backup.

- **Copying characters and gear by file** [Reported]. Pilgrim says he duplicated equipment by copying a character's files and overwriting the originals, rather than by the in-game Remove/Load trick. This is plain file copying; no editing is involved.

- **Moving characters between games** [Verified]. Use `COPYCURS.EXE`, the "AD&D Character Transfer Utility v1.0" in the game folder, or copy the files by hand. Then **Add Character → Pool / Hillsfar**. See §2.5.

- **Scouting with save and reload** [Reported] (GameBanshee).
  - Oxam's Tower's final treasure room rolls random contents: save before you enter and reload for better items.
  - The Dexam fight and the final temple's random encounters are also worth save-scumming.

- **Fixing save errors after moving the game** [Verified]. `CURSE.CFG` has four lines:
  1. display mode (E = EGA);
  2. sound (P = PC speaker);
  3. the full path to the save folder;
  4. intro (F = full).

  The *Pool* data card documents the same format for `POOL.CFG`. If the saved path no longer matches, for example after you change the DOSBox mount, saves fail. Delete `CURSE.CFG` and the game asks for its settings again. Commenters on Pilgrim's blog report this fixed their DOSBox save errors.

- **Speed tweaks** [Verified, rule book].
  - Raise message speed with Alter → Speed, or Done → Speed in combat.
  - Turn off monster pictures and animations with Alter → Pics.
  - In DOSBox, adjust the emulated speed with the usual Ctrl+F11 / Ctrl+F12 keys. GameBanshee used DOSBox precisely to slow battles enough to follow them.

- **Difficulty** — the rule book describes **no difficulty setting** [Verified].

- **Copy protection** — answer the start-up prompt with the translation wheel (§1). Unlike *Pool of Radiance*, whose GOG build takes any answer, two GOG-forum players (2016 and 2017) report Curse answering "incorrect" to everything they typed, even with the wheel. No cause or fix is documented. **[Reported]**

For direct memory/save editing, see the [Curse of the Azure Bonds trainer](../CurseOfTheAzureBondsTrainer/README.md).

---

## 10. Sources

**Confidence legend.**
- Unmarked facts in sections 1–8 come from the sources below.
- Where sources disagree, the text says so: for example, the prime-requisite XP threshold and the weight of leather armour.
- **[Verified]** and **[Reported]** in section 9 are defined at the top of that section.
- "Script text" means text decoded from the game's own `ECL*.DAX` files for this guide. It was used to place events and identify maps; quotations from it are kept short.

**Primary sources (bundled with the game).**
- *Curse of the Azure Bonds Rule Book* and *Adventurer's Journal*, 1989. In this install as `curseazure.pdf`. Used for rules, tables, spells, menus, level limits, journal numbering, the bestiary notes and tavern tales.
- The DOS v1.3 game files:
  - `START.EXE` — version string and the `STING`/`Wooden` switch strings.
  - `GAME.OVR` — "The Gods intervene!", "Free training on/off", training-hall messages, and the ending text.
  - `COPYCURS.EXE` — the transfer utility.
  - `ECL1`–`ECL6.DAX` — event text.
  - `GEO2`–`GEO6.DAX` — maps.
  - `MON*CHA.DAX` — monster statistics.
  - `CURSE.CFG` and `SAVE\`.
- *Pool of Radiance* IBM data card (GOG release): keys and the `.CFG` file format for the same engine.

**This repository.**
- `CurseOfTheAzureBondsTrainer/docs/reverse-engineering.md` — record layout, paired ability scores, DAX/GEO formats, monster and item decoding.
- `CurseOfTheAzureBondsTrainer/src/.../Game/MonsterBook.cs` — the bestiary values.
- The map SVGs in `docs/maps/CurseOfTheAzureBonds/`, generated from `GEO*.DAX` by the trainer's map code.

**Web.**
- GameBanshee, *Curse of the Azure Bonds* walkthrough (covers v1.3):
  - [introduction](https://www.gamebanshee.com/curseoftheazurebonds/walkthrough/introduction.php)
  - [party creation](https://www.gamebanshee.com/curseoftheazurebonds/walkthrough/partycreation.php)
  - [wilderness](https://www.gamebanshee.com/curseoftheazurebonds/walkthrough/wilderness.php)
  - [Tilverton](https://www.gamebanshee.com/curseoftheazurebonds/walkthrough/tilverton.php)
  - [sewers](https://www.gamebanshee.com/curseoftheazurebonds/walkthrough/tilvertonsewers.php)
  - [Fire Knives hideout](https://www.gamebanshee.com/curseoftheazurebonds/walkthrough/firekniveshideout.php)
  - [Hap](https://www.gamebanshee.com/curseoftheazurebonds/walkthrough/hap.php)
  - [Wizard's Tower](https://www.gamebanshee.com/curseoftheazurebonds/walkthrough/wizardstower.php)
  - [Yulash](https://www.gamebanshee.com/curseoftheazurebonds/walkthrough/yulash.php)
  - [Pit of Moander](https://www.gamebanshee.com/curseoftheazurebonds/walkthrough/pitofmoander.php)
  - [Zhentil Keep](https://www.gamebanshee.com/curseoftheazurebonds/walkthrough/zhentilkeep.php)
  - [Beholder Cave](https://www.gamebanshee.com/curseoftheazurebonds/walkthrough/beholdercave.php)
  - [Burial Glen](https://www.gamebanshee.com/curseoftheazurebonds/walkthrough/burialglen.php)
  - [Ruins of Myth Drannor](https://www.gamebanshee.com/curseoftheazurebonds/walkthrough/ruinsofmythdrannor.php)
  - [Grand Ruined Temple](https://www.gamebanshee.com/curseoftheazurebonds/walkthrough/grandruinedtemple.php)
  - [Oxam's Tower](https://www.gamebanshee.com/curseoftheazurebonds/walkthrough/oxamstower.php)
  - [Hillsfar ruins](https://www.gamebanshee.com/curseoftheazurebonds/walkthrough/hillsfarruins.php)
  - [Phlan ruins](https://www.gamebanshee.com/curseoftheazurebonds/walkthrough/phlanruins.php)
  - [Teshwave ruins](https://www.gamebanshee.com/curseoftheazurebonds/walkthrough/teshwaveruins.php)
- Simeon Pilgrim, [*Curse of the Azure Bonds Cheats*](https://simeonpilgrim.com/blog/2006/03/07/curse-of-the-azure-bonds-cheats) (2006, with reader comments). Source for the `STING`/`Wooden` switches, Alt+X/minus, the J key, the Remove/Load duplication report, file copying and the `CURSE.CFG` fix.
- GOG forums:
  - [*Gold Box bugs*](https://www.gog.com/forum/forgotten_realms_collection/gold_box_bugs/page1) (Garryl, AurelianDragon and others, 2016). Source for the shop pricing, arrow selling and import bugs.
  - [*Curse of the Azure Bonds longform walkthrough posted*](https://gog.com/forum/forgotten_realms_collection/curse_of_the_azure_bonds_longform_walkthrough_posted/page1) (2020). Source for the dwarf CON note.
- The CRPG Addict:
  - [*Game 82: Curse of the Azure Bonds*](https://crpgaddict.blogspot.com/2012/12/game-82-curse-of-azure-bonds-1989.html) — imports, Fix, level caps.
  - [*Won!*](https://crpgaddict.blogspot.com/2013/01/curse-of-azure-bonds-won.html) — endgame, storm giant, artifacts.
  - [*Final rating*](https://crpgaddict.blogspot.com/2013/01/curse-of-azure-bonds-final-rating.html) — economy, difficulty.

- Stephen S. Lee, *Pool of Radiance — Exhaustive Game Information* v1.50 (same engine): <http://www.easydamus.com/PoR.pdf>. Used only for the prime-requisite experience rule.
- GOG forum, [*Note: copy protection in these games*](https://www.gog.com/forum/forgotten_realms_collection/note_copy_protection_in_these_games) (Roberto, December 2016; LatelyLucid, June 2017). Reports of Curse's prompt rejecting every answer.

**Not used.** A GameFAQs longform guide exists (<https://gamefaqs.gamespot.com/pc/564786-curse-of-the-azure-bonds/faqs/78365>, linked from the GOG thread above) but refused automated access, as it did in the first pass. One other cheat site returned no usable content. Neither is relied on here.

**Still open after a second round of web searches (December 2026):** the bridge answers; which Adventurer's Journal entries are the false ones (the journal says some are, but no source we found lists them); and whether Curse's code uses 15 or 16 for the experience bonus.
