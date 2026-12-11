# Darklands — Clue Book & Strategy Guide

*MicroProse Software, 1992 · Covers: IBM PC DOS, final release 483.07 (the build GOG and Steam sell), run under DOSBox*

> **Spoiler levels.** Sections 1–4 are spoiler-light. Section 5 (Walkthrough) and Section 6 (Maps & locations) are full spoilers, including the endgame and every dwarf puzzle answer.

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

A note on sources: most hard numbers here come from the official **Darklands Clue Book** (MicroProse, 1992), which says its saint and combat data were taken from the game's own code. The manual was printed before the game was finished, and the clue book corrects it where they disagree. The clue book was written for version 6 (483.06). This guide targets the later 483.07, so version notes are called out where the clue book gives them.

---

## 1. The game at a glance

**Premise.** Germany in the 15th century, "as people of the time believed it to be". The Holy Roman Empire is a patchwork of quarrelling princes, free cities, bishoprics and robber-knights. Saints really answer prayers, alchemy really works, and a Satanic conspiracy led by the demon prince **Baphomet** is working its way towards the Apocalypse. You lead a party of up to four adventurers in search of **Fame**.

**What kind of game it is.** Darklands is an open-world party RPG with no class or level system. Each character is built by living through a life: a family background, then a run of five-year careers. After that, skills improve through use. Play moves between four modes:

| Mode | What happens |
| --- | --- |
| Travel map | A continuous map of Greater Germany, with more than 90 cities and many villages, castles, monasteries, mines, shrines and ruins. Random encounters interrupt travel. |
| Interactions | Illustrated text menus for every city district, village, castle and event. The party leader's attributes and skills decide most outcomes. |
| Staying here | Camping or taking up residence, one day at a time: rest, heal, pray for divine favour, mix potions, earn money, guard the camp, or train. |
| Battle | Overhead, real time with pause. Every battle opens paused. |

**Win condition.** There is no "you win" screen and the game never ends. The one fixed storyline is the **witch quest**: a High Sabbat, then the Templar Fortress Monastery, then **Baphomet's Citadel of the Apocalypse**. Destroying Baphomet is the game's biggest achievement and its largest Fame reward. Afterwards you can keep adventuring, or retire the party at any city inn. Retiring shows your Fame and writes a save game, so you can come back out of retirement later. The manual describes a Hall of Fame for your parties' Fame, but the original August 1992 release notes say the manual is wrong and that version had none; whether a later patch added it was not confirmed. The same notes give a yardstick: a moderately successful party reaches Fame in the low hundreds, a very successful one the high hundreds, and a party that has beaten robber-knights, dragons, all three kinds of mine trouble and Baphomet has met every major challenge.

**Versions.** Darklands shipped in August 1992 and was patched repeatedly over the next six months:

| Version | Grey-banner number | `DARKLAND.EXE` date | Notes |
| --- | --- | --- | --- |
| Rev 4 | 483.04 | 08-04-92 | First retail release. |
| Rev 5 | 483.05 | 08-07-92 | |
| Rev 5.1 | 483.051 | 08-07-92 | `DARKLAND.ENM` is dated 08-12-92 (in v5 it is 08-06-92). |
| Rev 6 | 483.06 | 09-15-92 | The version the clue book was written for. It added more artwork and fixed a lot. |
| Rev 7 | 483.07 | 1993 (`README.TXT` dated 26 Feb 1993) | Final official patch. This is the build GOG and Steam sell, and the one the trainer targets. |

To check your version, press **Pause** while the grey banner shows at start-up and read the number. All versions begin with "483." (clue book, *Final Notes*).

**Running it today.** The GOG and Steam releases come set up for DOSBox. On original hardware the game needs about 581 KB of conventional memory plus 176 KB of EMS. It is a PKLITE-compressed, DOS-extended program, so do not try to run the EXE outside its emulator setup. Neither the manual nor the clue book describes a copy-protection check.

**Known leftovers in 483.07** (from player reports, see §9.2): storing more than 255 items with an innkeeper, or carrying more than 64 item types on one character, can silently delete items. Some hired characters also show the wrong hair colour.

---

## 2. Getting started

### 2.1 The start menu

| Option | Key | What it does |
| --- | --- | --- |
| Quickstart | `q` | Starts at once with the default party: **Gretchen**, **Gunther**, **Hans** and **Ebhard**. They are a balanced group of leader/fighter, heavy fighter, alchemist and priest/healer. Random elements are reshuffled each time. |
| Create a New World | `c` | Build your own characters, then start a new world. Characters belong to the world they were made in. |
| The Story Continues | `t` | Load, delete or manage saved games. |
| Heroes of Darklands | `h` | The Hall of Fame, per the manual; you can also clear it here. (The August 1992 release notes say that version had no Hall of Fame — see §1.) |

Choosing *Begin the Adventure* creates the world: secret locations are chosen and your party is placed in **a city somewhere in Greater Germany**. You do not choose the starting city. Save straight away, because saving is what stores the characters you have created.

### 2.2 Character creation, step by step

1. **Gender, name and nickname.** Gender makes only a small difference to starting attributes. Men start with End 13, Str 16, Agl 12, Per 13, Int 12, Chr 12. Women start with End 15, Str 13, Agl 12, Per 13, Int 12, Chr 13. **Friar, Priest and Bishop are male-only.** Some saints work better for women, and St. Agnes needs at least one woman in the party.
2. **Family background (childhood).** Choose one of six. Each makes a small (±1–2) adjustment to a few attributes, grants a few skill points, and gives **EPs** to spend on attributes. Raising an attribute costs double from 30 and triple from 40. The childhood maximum is 40. The on-screen numbers change as you move the highlight, so compare backgrounds before you choose.

   | Background | Childhood EPs |
   | --- | --- |
   | Nobility | 89 |
   | Wealthy Urban | 90 |
   | Town Trades | 93 |
   | Country Crafts | 94 |
   | Urban Commoners | 96 |
   | Country Commoners | 97 |

   Commoners get the most EPs. Nobles and wealthy children get better career options: only they can start as Courtier, Clerk, Travelling Merchant and similar posts at 15.
3. **Occupations, five years at a time, starting at age 15.** Each occupation gives automatic skill increases plus EPs to spend on skills, up to a cap the screen shows as `auto:extra` (for example `2:04` means +2 automatically and up to +4 more with EPs). From a skill value of 49, each point costs 2 EPs. Unspent EPs are lost.
   - **First occupation (age 15–20):** +2 to every skill and 20 extra EPs.
   - **Age 20:** +5 extra EPs, whatever the occupation.
   - **From age 30:** every further occupation costs attributes (see the table below).
4. **Begin adventuring.** The character joins the pool of available adventurers. Add up to **four** to the party, then *Begin the Adventure*.

**Aging penalties during creation** (penalty for that term, cumulative total in brackets):

| Start of term at age | End | Str | Agl | Per | Int | Chr |
| --- | --- | --- | --- | --- | --- | --- |
| 30 | −1 (−1) | −1 (−1) | −1 (−1) | — | — | — |
| 35 | −2 (−3) | −1 (−2) | −2 (−3) | — | — | — |
| 40 | −2 (−5) | −2 (−4) | −2 (−5) | — | — | — |
| 45 | −3 (−8) | −2 (−6) | −2 (−7) | −1 (−1) | — | −1 (−1) |
| 50 | −3 (−11) | −2 (−8) | −3 (−10) | −1 (−2) | — | −1 (−2) |
| 55 | −3 (−14) | −3 (−11) | −3 (−13) | −2 (−4) | −1 (−1) | −2 (−4) |
| 60 | −5 (−19) | −4 (−15) | −4 (−17) | −3 (−7) | −2 (−3) | −3 (−7) |
| 65 | −6 (−25) | −6 (−21) | −4 (−21) | −3 (−10) | −2 (−5) | −3 (−10) |

To avoid aging penalties altogether, **begin adventuring after three occupations (age 30)**. A fourth term costs one point each of End, Str and Agl. That is often worth paying for a big skill jump or a career unlock, such as Alchemist into Master Alchemist. Attributes almost never rise during play, but skills do.

**What is random at creation:** only the alchemical formulas and saints a character picks up along the way, and a small variation in starting money. Everything else is fixed and predictable (clue book).

### 2.3 Occupations and how to unlock them

Only up to 14 occupations are offered at a time, highest status first. The rules below are a summary; the game's own logic is more involved.

| Career | Requirements (summary) |
| --- | --- |
| Recruit | Under 30, once per lifetime. |
| Soldier / Veteran / Captain | Need prior military experience. Captain also needs Per, Int and Chr 20+ plus senior experience. |
| Hunter | Woodwise 15+, plus a rural or noble background at 15 or suitable prior work. |
| Bandit | Age 15, or military or low-status prior work. |
| Peasant / Schulz | Peasant is open to most commoners. Schulz needs peasant experience plus a senior post. |
| Noble Heir / Courtier / Knight / Manorial Lord | Noble Heir needs noble birth or a courtier past. **Knight needs Virtue 16+** and a noble background (age 20+) or a high post. Manorial Lord needs the last 10 years as noble heir, courtier, abbot or bishop. |
| Hermit | Virtue 15+. |
| Novice → Monk/Nun → Abbot/Abbess | Novice once per lifetime. Monk needs Per, Int and Chr 15+ and Religion 5+. Abbot needs Per, Int and Chr 20+ and Religion 15+. |
| Friar / Priest / Bishop | Male only. Priest needs Per, Int and Chr 20+. Bishop needs 25+ in all three. |
| Oblate / Student / Clerk / Professor | Student is open to any 15-year-old. Clerk needs Int 12+ and R&W 15+. Professor needs R&W 20+. |
| Physician | Healing 15+ and an academic background. |
| **Alchemist / Master Alchemist** | Alchemist needs **Int 30+** and an academic or religious background. Master Alchemist needs **Int 35+** and time as an alchemist. Both teach formulas and supply simple components and a starting Philosopher's Stone. |
| Vagabond / Peddler / Local Trader / Travelling Merchant / Merchant-Proprietor | The mercantile ladder. Traders need Int and Speak Common. |
| Laborer / Apprentice / Journeyman / Master Craftsman | Apprentice once per lifetime. Master needs Int 12+. |
| Thief / Swindler | Streetwise 10+ (Thief), or Int 25+ and Streetwise 15+ (Swindler), or a matching background at 15. |

### 2.4 Starting equipment and money

Only the characters in the **initial** party receive starting gear. Characters created later bring nothing; the clue book says this is deliberate, to stop you creating characters, taking their gear and dismissing them.

- **Potions:** one of each formula the character knows. Selling them is the clue book's suggested source of early working capital.
- **Weapon:** decided by the character's single best weapon skill. Edged gives a shortsword, Impact a club, Flail a military flail, Polearm a short spear, Thrown a throwing knife, Bow a short bow, and Missile Device a crossbow.
- **Armour:** decided by the last occupation.

  | Last occupation | Vitals | Limbs |
  | --- | --- | --- |
  | Knight | Brigandine | Chainmail |
  | Veteran | Brigandine | Cuirbouilli |
  | Captain | Brigandine | Studded leather |
  | Soldier | Chainmail | Studded leather |
  | Manorial Lord | Chainmail | Leather |
  | Travelling Merchant | Chainmail | Leather |
  | Schulz | Cuirbouilli | Studded leather |
  | Recruit | Cuirbouilli | Leather |
  | Noble Heir | Studded leather | Leather |
  | Hunter, Bandit | Studded leather | Leather |
  | Thief | Leather | Leather |
  | Courtier, Peddler, Local Trader | Leather | — |

- **Money:** the party starts with about 9 groschen in total.

### 2.5 Building a party

| Role | What it needs | Why |
| --- | --- | --- |
| Everyone | **Str + End 65+**, ideally 70 or more. One melee skill and one missile skill. | Str + End is your carrying capacity. Full plate alone weighs 59. Strength reaching 0 kills a character. |
| Leader / "face" | High Charisma and **Speak Common**. | The leader speaks for the party in interactions and does the bargaining in shops. Changing leader changes prices. |
| Alchemist | **Int 30–35+ and Alchemy 25–35+ from creation.** Read & Write and Latin help too. | Alchemy is very hard to learn later. Intelligence counts directly in every mixing roll. |
| Priest | High **Virtue** (unlocks saints) and **Religion** (faster divine favour regain). | Both can be built up gradually. |
| Healer | One character with very high **Healing**. | Recovery speed uses only the single best Healing skill in the party. One 99 healer beats four 25 healers. |
| Scholar | Latin and Read & Write on one person. | Universities and monasteries respond to these skills. |
| Optional | Artifice (locks and traps; Eater-Water can substitute), Stealth, Woodwise (spotting ambushes), Streetwise, Riding. | The clue book rates Riding the least useful skill and Perception the least useful attribute, except on a high-Perception leader who spots traps and secret doors. |

### 2.6 The first hours

The clue book's sample adventurers, Ebhard and friends, show a safe opening that still works:

1. **Patrol the back streets of your city at night.** The guards stay on the walls and main streets, and the alleys are full of inept thugs. Fighting them builds weapon skills, money and local reputation. Stop when someone's Strength or Endurance runs low.
2. **Heal cheaply.** Camp outside the city: one gate toll is cheaper than several nights at an inn. Avoid sleeping in slums or parks, which costs local reputation.
3. **Learn saints and formulas.** Visit monasteries, and the university once you have the Latin. Buy lockpicks for the best Artifice character and a decent Philosopher's Stone as soon as you can.
4. **Start an alchemy business.** Note which cities sell which components, mix potions while you heal, and sell the surplus (see §4.8 and §9.2).
5. **Take your first quests** only once you have decent armour. Object quests and robber-knight bounties come next (see §5).

---

## 3. Controls

Everything works with mouse or keyboard. On menus, press the **crimson letter** of an option to choose it. The cursor keys and numeric keypad move the highlight and the pointer; keypad 1, 3, 7 and 9 move diagonally.

### 3.1 Universal keys

| Key | Action |
| --- | --- |
| **F10** or hold the **right mouse button** | Open the menu bar (Game, Party, Orders, Attack). |
| **F1–F5** | Show the character information for box 1–5. Press the same key again to close. |
| **Ctrl+F1…F5** | Make that character the party leader. In battle, **Ctrl+click** the character instead. |
| **F6** | Party information: location, local reputation, Fame, wealth, date and time, Letter of Credit, Philosopher's Stone quality, and a small map. Press **Tab** to cycle through the cities. |
| **F7** | Set or remove an ambush (travel map only). |
| **F8** | Camp (countryside only). |
| **Alt+S / Alt+L** | Save / load game. Saving is unavailable at certain moments. |
| **Alt+C** | Show Changes on or off (messages about temporary changes from potions and saints). |
| **Alt+P** | Pause. |
| **Alt+Q** | Quit to DOS. This does **not** save. |
| **Shift** (hold) in interactions | Help text: the exact success chance on Basic difficulty, a general comment on Standard, nothing on Expert. |

The Game menu also holds the Difficulty (Basic, Standard or Expert), Music, Sound FX and Visuals (Full, Quick or None) toggles.

### 3.2 Character information, inventory and prayer

| Key | Where | Action |
| --- | --- | --- |
| `a` | Equipment scroll | Use (arm) an item, putting it in the In-use box. |
| `u` | Character info | Un-arm (remove) a weapon or armour. |
| `p` | Character info | Use (drink or apply) a potion. |
| `d` | Character info | Discard an item. It is gone for good. |
| `1`–`4` / drag | Item scrolls | Pass items to another party member. |
| `m` / `l` | Saint view | Spend more / less divine favour on the prayer. |
| `p` / `d` | Saint view | Pray now / don't pray. |

### 3.3 Battle

Every battle **opens paused**. Press **Space** (or choose *Resume*) to run it, and press Space again, or select a character, to pause and give new orders. **1–5** select a character; use the top row of number keys, not the keypad. Hold **Shift** with the cursor keys to scroll the battlefield.

**Orders menu**

| Key | Order |
| --- | --- |
| `w` | Walk towards a point. |
| `f` | Flee towards a point. |
| `g` | Travel as group (the party moves as one, following character 1). |
| `q` | Travel single file. |
| `h` | Halt. |
| `u` | Use a door or stairs. Also recalls a character who has gone through a door or stairway: select them with 1–5, then press `u`. |
| `o` | Open a chest. |
| `p` | Pick a lock (needs lockpicks). |
| `d` | Dissolve a lock with Eater-Water, or disarm a trap. |
| `l` | Loot bodies. |
| `t` | Throw a potion. |
| `e` | Enemy info (toggle). |
| `x` | Exit the battlefield (at the edge). |
| `s` | Surrender. |
| `Esc` | Cancel the last order. |
| `Return` | Finish this character's orders. |

**Attack menu** (melee tactics also change attack speed, see §4.6)

| Key | Tactic | Effect |
| --- | --- | --- |
| `a` | Attack | Balanced strikes and parries. |
| `b` | Berserk | All-out attack: faster and more likely to hit, but much easier to hit. |
| `p` | Parry | Defensive: harder to hit you, but slower and less accurate strikes. |
| `v` | Vulnerable | Aims for gaps in the armour: slower strikes with better penetration. |
| `m` | Use missile | Fire the missile weapon at a target. A character attacked in melee switches to their melee weapon. |

If you give no explicit tactic, characters sometimes switch between Attack, Vulnerable and Parry on their own. Parry and Berserk orders are never overridden.

---

## 4. How the game works

### 4.1 Attributes and skills

Attributes run from 10 to 40 for normal humans, with 25 as the average; the game cap is 99. They **almost never rise in play** except temporarily through potions and saints. **Endurance** and **Strength** are each tracked as a current value against a maximum. Endurance is your stamina for battle: at 0 the character collapses. Strength is your health and load: **at 0 the character dies**. Wounds that get past armour cost Strength, which heals slowly without help.

Skills (Edged, Impact, Flail, Polearm, Thrown, Bow and Missile Device weapons; Alchemy, Religion, Virtue, Speak Common, Speak Latin, Read & Write, Healing, Artifice, Stealth, Streetwise, Riding, Woodwise) **improve through risky use**. Success gives better chances and bigger gains, and every point is harder to earn the higher the skill. Going from 20 to 21 is easy; from 95 to 96 is very hard. Weapon skills rise quickly. Alchemy, Virtue and the scholarly skills are slow, so build them at creation. Paid training with tutors (including at universities) runs through the *Train and study* option.

### 4.2 Money and time

- **Coins:** 1 florin (gold) = 20 groschen (silver) = 240 pfennigs (silver small change), and 1 groschen = 12 pfennigs. A Letter of Credit carries money safely, but you have to cash it with a banker.
- **Clock:** the eight monastic "hours" each cover three modern hours. Matins is midnight, then Lauds (3 am), Prime (6 am), Terce (9 am), Sext (noon), Nones (3 pm), Vespers (6 pm) and Compline (9 pm). The calendar is Julian with fixed feast days and no leap years. The year is always "sometime in the 15th century".

### 4.3 Reputation, Fame and difficulty

- **Local reputation** runs from −99 (the guards may try to kill you on sight) to +99 (local heroes). It is mostly per city. Where one lord rules several cities it spreads between them, while Imperial Free Cities keep their own.
  - Staying more than **30 days** at one inn starts to cost reputation.
  - Sleeping in slums is cheap, but it costs reputation and you cannot train there.
- **Fame** is open-ended, starting at 0, and the game shows it as a ladder: Unknown, Barely Known, Slight Reputation, Modest Reputation, Good Reputation, Slight Heroes, Modest Heroes, Great Heroes, Famous Heroes, Storied Heroes, Legendary Heroes.
- **Difficulty:**
  - **Basic** gives the most help but smaller improvement and Fame rewards.
  - **Expert** gives no help but larger improvement and Fame rewards.
  - Rewards are based on the **easiest** level you used over a recent stretch of days or weeks, so a quick "peek" at Basic costs you for the whole period.

**Fame per quest** (Basic / Standard / Expert, from the clue book):

| Quest | Fame |
| --- | --- |
| Object quest | 6 / 10 / 15 |
| Robber-knight (raubritter) | 2 / 3 / 4 **per sponsor** |
| Templar Fortress Monastery | 8 / 13 / 19 |
| High Sabbat | 16 / 25 / 37 |
| Dragon | 22 / 35 / 52 |
| Mine | 42 / 64 / 96 |
| Baphomet's Citadel | 133 / 200 / 300 |

### 4.4 Cities

Every city has a marketplace, an inn, a church and a grove. Cities on a coast or navigable river also have docks. Many have a council hall, fortress or barracks, main square, cathedral, monastery, slums, pawnshop (*Leihhaus*), and guild workshops. Only a few have a university.

- **Marketplace:** foreign traders, goods merchants, pharmacists, bankers, and the offices of the three great trading houses: **Fugger**, **Medici** and the **Hanseatic League**. Note which alchemical components each city sells. Stock lists are random per game but stay fixed for that game.
- **Guilds** (blacksmith, swordsmith, armourer, bowyer, artificer, clothmaker) each have a **quality level**. Quality 30+ is good. Weapons of quality 35+ deal +1 damage, and armour of that quality takes 1 less damage, against average (25) gear. The Dutch clothmakers of Deventer, Zwolle and Elburg sometimes sell studded leather or cuirbouilli, which suits characters too weak for metal armour.
- **Prices:** bigger cities are slightly cheaper for equipment but dearer for food and inns. Once a year, for a week or two, a holiday crowd pushes prices up. Sell then, don't buy.
- **Universities** respond to Intelligence, Perception, Latin and the relevant skill. The staff are arrogant but forgetful, so come back a week or a month later if they turn you away.
- **Churches and cathedrals:** big offerings restore divine favour and can raise Virtue and local reputation. Cathedrals also want relics: donating one gives +30 local reputation.
- **Healers and alchemists** vary from game to game; bigger cities have better odds. Some healers are quacks, so check before you hire one.

### 4.5 The countryside

- **Villages** are usually friendly, and big donations at a village church can pay better than in a city. About **5% are secretly Satanist**: watch for a priest who sets peculiar penances or venerates people who are not saints.
- **Monasteries** may be studious, mercantile or debauched. They are good places to learn saints.
- **Castles** belong to petty lords. Some are robber-knights (*Raubritter*).
- **Mines:** usually only one at a time is in trouble. Watch the rumours and notices.
- **Ruins** may hold quest objects, ancient evil, or a High Sabbat site.
- **Hermits and recluses** have no map icon and move on, so a return visit rarely finds them again.

### 4.6 Combat mechanics (from the clue book)

**Encumbrance.** Only items in use (weapons, armour, shield) count, measured against Str + End.

| Load (% of Str+End) | Level | Agility |
| --- | --- | --- |
| 0–50% | None | normal |
| 51–100% | Light | ×2/3 |
| 101–150% | Laden | ×1/3 |
| over 150% | Overloaded | 1 |

**Attack speed** is weapon speed plus modifiers; higher is slower.

| Modifier | Effect |
| --- | --- |
| Tactic | Berserk +0, Attack +30, Parry +60, Vulnerable +120 |
| Load | light +0, normal +30, laden or overloaded +120 |

A light fighter with a fast weapon making normal attacks might total 75–100. A slow weapon used with Vulnerable tactics by an overloaded character can pass 350, which means three or four times fewer strikes.

**Melee hit chance** = 50 + (attacker skill − target skill) × 2/3 + situational modifiers.

- **Strength and skill:** +2 skill for each point of Strength above the weapon's range, −3 for each point below it, and −2 for each point of skill under the weapon's minimum.
- **Shields:** a defender with no shield loses 5 skill. Small shields add Quality × 2/7, medium Quality × 2/5, large Quality × 2/4.
- **Attacker modifiers:** Vulnerable −5. All-out −(2 + 25% of own skill), to a maximum of −10. **+10 for each friend** attacking the same target, and **−10 for each extra enemy** striking you.
- **Defender modifiers:** a target who is parrying gives −(5 + 25% of their skill). A target attacking all-out gives up to +10.
- **Result:** a 75-point skill edge means you always hit and are never hit. Three against one gives the three +20 each and the one −20. **Gang up.**

**Missile hit chance** = 50 + 2 × (firer skill − target value) / 3.

- **Target value** is twice the target's encumbrance-adjusted Agility, plus a constant, plus a shield bonus: none −5, small 1 + Q×2/7, medium 4 + Q×2/4, large 8 + Q×2/3. **Shields matter far more against missiles than in melee.**
- There is no bonus for high skill or Strength, but higher skill lets you **shoot or throw past** friends and enemies in the way.
- Characters start a battle with missile weapons loaded, so the first shot is fast. Firing one shot from a slow crossbow, then switching weapons, is a standard trick.

**Damage.**

- **Penetration against armour:** penetration below the armour's thickness divides damage by 8; equal to thickness divides it by 3; higher than thickness deals full damage. Vulnerable attacks add 1–4 penetration. A glancing hit (at least 5% of hits) subtracts 1–4.
- **Strength bonus:** +1 damage for having any Strength above the weapon's range, plus 1 per 5 points over. Being under the minimum costs −1 and 1 more per 5 points under.
- **Quality:** ±1 damage for every 10 points of weapon quality against armour quality.
- **Range:** final damage stays between 0 and 40.
- **What a hit removes:** Endurance loss is roughly equal to the damage. Strength loss is 0–20% of that on a non-penetrating hit, 20–50% on an equal hit, and **40–90% on a penetrating hit**.
- **What this means:** penetration is everything. A penetrating halberd hit costs 10–15 Endurance and 4–14 Strength; one that does not penetrate costs about 1 Endurance.

Weapons taken from defeated enemies lose 10 quality points. The military flail tends to break in very strong hands, and missile devices give no bonus for Strength.

**Locks and traps.** You need to be within touching distance to detect anything, so put a high-Perception character first in single file.

- **Locks:** need Artifice plus lockpicks. Without lockpicks you almost never succeed. Eater-Water works or fails regardless of skill.
- **Chest and door traps:** only Artifice disarms them. Eater-Water does not help.
- **Floor plates:** in mines, the Templar monastery and the Citadel they fire missiles or potions. Perception may spot them; nothing disarms them.
- **Pit traps:** cannot be spotted (see §5.5 for escapes).
- **Timing:** you cannot pick or dissolve locks while enemies are nearby.

### 4.7 Healing and recovery

- *Regain strength* (camping or at an inn) heals at a rate set by the **party's best Healing skill**.
- Potions (Essence of Grace) and healing saints heal permanently, but never above a character's normal maximum.
- Boosts from potions and saints last about a day and **do not stack**: each is measured from the normal value. A boost wearing off never drops a character below 1.
- **Aging:** after five years of adventuring, characters aged 30 or more start to lose attribute points. A character whose attribute is aged down to 0 dies.

### 4.8 Alchemy

- **Formulas** belong to one alchemist and cannot be passed between characters; each master writes in a private cipher. Ingredients, the Philosopher's Stone and finished potions are shared across the party.
- **Philosopher's Stone (PStone):** a catalyst for the whole party, shown with a quality on F6. It starts at 0. Most alchemists use 5–15, and 20+ is exceptional. It cannot be bought or sold on the open market, and it is never used up.
- **Mixing** needs at least one day of camping or residence, with *Alchemy work* chosen for the alchemist. Mix out of town: a failed mix can explode, and a failure in a city can land you in serious trouble.
- **Success chance** = 100 + PStone + Intelligence + Alchemy − the formula's magic number, to a maximum of 99%. In other words, if **PStone + Int + Alch ≥ magic number**, success is (nearly) automatic. Making **four or more potions in one batch** lowers the chance, so keep to three or fewer per alchemist per day unless you have a large margin.
- **Each formula** has an inventor's name, a quality (25, 35 or 45), a magic number and a risk level. Higher quality means stronger effects. The full table is in §7.6.
- **Hidden bonus:** every successful **Transformation** batch also adds **1 florin** to the party purse (clue book).
- **Potion types:**
  - **Battle potions** are thrown with `t`.
  - **Equipment potions** improve the item in use for about a day. Removing the item ends the effect.
  - **Personal potions** boost or heal attributes.
  - **Black Cloud** and **Transformation** are mainly for interactions. Transformation is the only potion that purifies evil sites, with a success chance of twice its quality.

### 4.9 Religion: saints, divine favour and Virtue

- **Divine Favour (DF)** is a per-character "holy credit" from 0 to 99. Each prayer spends a minimum amount, and some saints cap the maximum. DF returns slowly every day.
  - Better **Religion** skill regains it faster.
  - *Pray for divine favour* in camp, going to confession or mass, and donations all speed it up.
  - Despicable acts can cost DF.
- **Virtue** decides which saints you can call on (each has a minimum). It rises slowly, through virtuous deeds, quest rewards, purifying evil sites and large donations.
- **Prayer chance:** a saint's base chance applies at exactly the minimum Virtue and minimum DF. It rises **1% for every 2 points of Virtue above the minimum** and **1% for every extra DF point spent**, up to the saint's DF cap. Praying on the saint's feast day refunds much of the DF.
- **How to pray:**
  - From the character screen, you get the saint's general effect on one character (occasionally the whole party).
  - From an **interaction menu**, you also get a special effect suited to the situation, such as escaping prison, crossing water, purifying an altar or reading someone's mind. The general effect then goes to the leader. **To use a saint on a problem you must choose the saint from the interaction menu.**
  - Effects last about 24 hours; healing is permanent.
- **Learning saints:** monasteries and universities teach them. Which saints each place knows is randomised every game, so keep notes.

### 4.10 Horses and travel

A fully mounted party travels faster and escapes some overland encounters more easily. A good horse plus Riding lets you take on a travelling knight's joust challenge. Horses can be lost in sewers, over walls, or when swimming. Boats are safer than roads (pirates are the main danger) but slow over short hops.

---

## 5. Walkthrough

> **Full spoilers from here on.** Darklands is open-ended, so this is a progression plan plus a solution for every recurring quest type and the one fixed storyline. Except for the witch quest, quests recur in new places throughout the game.

### 5.1 Progression plan

| Phase | Goals | Activities |
| --- | --- | --- |
| 1. Home city (first months) | Weapon skills, cash, local reputation, lockpicks, a Philosopher's Stone, first saints | Night patrols in the back streets, camping outside to heal, mixing and selling potions, monastery and university visits. |
| 2. Wider Empire | Good armour (look for guilds of quality 30+), horses, a stock of potions | Object quests, robber-knight bounties (collect every sponsor first), riverboat travel. |
| 3. Hard content | Fame, Virtue, top equipment | Dragons, mines, the Wild Hunt. |
| 4. The witch quest | Destroy Baphomet | It starts with a shared dream once the party has modest Fame and power: High Sabbat, then Templar Fortress Monastery, then Citadel of the Apocalypse. |

### 5.2 Object quests

Merchants, foreign traders and pharmacists (and, depending on reputation and Fame, the Fuggers, Medici or Hanse) may ask you to fetch an item. Accepting is free, and failing carries no penalty. You have about a year to reach the item and another year to bring it back. Two sponsors may want the "same" item: if they name the same place there is one item, and if they name different places there are two.

| Destination | How to solve it |
| --- | --- |
| **Forest spring** | No danger: search and take it. |
| **Religious shrine** | The monk hands it over if you ask. A normal offering has the same small chance of raising Virtue as bribing him, so just make the offering. |
| **Mountain lake** | Watch for a few hours first. Bears and spiders are manageable; **vulcans** (fire elementals) are very dangerous. |
| **Other caves** | Bandits, tatzelwurms, a bear, or nothing. Only prayer reveals tatzelwurms. |
| **Dwarf cave** (hardest) | Climb up (Agility matters, so take off armour). The dwarf offers a trade but may want something worth far more than the reward. If you fight, he releases poison mist. Climbing back down is the worst escape; the mist follows you. The only sure way to find his hidden exit is a successful prayer to **St. Cecilia** or **St. Gregory Thaumaturgus**. St. Jude and St. Reinold get you out but do not get you the object. |
| **Pagan altar** | Taking the item is easy, but the guardians attack: wolves, or worse (hell-hounds, the Wild Hunter). **Purify the altar first** with St. Boniface, St. Emydius or St. Raphael, or with Transformation (chance = 2 × quality). Purifying may also raise Virtue. |
| **Ruined building** | Force the basement (Strength or a Thunderbolt). Taking the item wakes skeletal guardians. Purify first, the same way as an altar. |
| **Marketplace office** (in a city) | Sneak past the downstairs guards at night (Stealth, bribery, potions or saints), break the office lock (Artifice plus lockpicks, or Eater-Water or Thunderbolt), and get out. Any fighting badly damages your local reputation and can end in prison. |

### 5.3 Robber-knights (Raubritter)

1. **Collect sponsors first.** Merchants, foreign traders, pharmacists, both banks and the Hanse may each pay you to kill the same robber-knight. Rewards are bigger in bigger cities. Each sponsor pays separately and gives its own 2–4 Fame. Work your way around the nearby marketplaces before attacking. The city government also sponsors raids, but for Fame only, and asking risks being thrown out of the city hall.
2. **Accept the Hanseatic knight** if the Hanse offers him. He costs nothing.
3. **Find the castle.** You are given the nearest city plus a direction. Castles look alike on the map, but the first interaction screen reveals which one is his.
4. **Choose an approach:**
   - **Besiege:** fight the groups going in and out. Every win, and every ambush of his men in the woods, means fewer retainers when he finally sallies out himself.
   - **Smoke or blast:** potions can force him out or blow the gate.
   - **Talk:** if you haven't angered him, you can sometimes talk your way in, or even persuade him to surrender.
   - **Sneak:** climb in, or use a saint to reach an upstairs window. With enough Stealth you may catch him in his bedroom.
   - **Fight through floor by floor.** Check the roof and the dungeon; one robber-knight was found hiding in a cell. When he dies, his men surrender.
5. **Loot every chest.** It costs no reputation or Virtue.
6. **Deadlines:** kill him within a year of accepting, and claim each reward within a year of the kill.

Missiles do little against his plate armour. Use potions, numbers and Vulnerable attacks.

### 5.4 Dragons

A dragon may be ravaging some region at any given time. In the open it simply flies off, so you have to corner it underground or in its lair. Comb the devastated area and check every village, since one may not be ruined. Each dragon has one of four causes:

| Cause | Solution |
| --- | --- |
| Villagers sacrificing maidens to it | Stop the sacrifices, then fight it in its lair. |
| Witches trying to bind it | Find the original lair. Defeat the witches, then the dragon. |
| A mad priest who woke it, then barred its lair with a cross | Remove the priest and his cross, then defeat the returning dragon. |
| A thief stole from its hoard | Recover the treasure from the thief and return it. The dragon goes back to sleep. |

**Fighting it:** spread out so one blast doesn't hit everyone. Dragons are **immune to Arabian Fire and Breath of Death**. **The key tactic: have one character throw high-quality Sunbursts non-stop.** Each one stops the dragon attacking for a moment while everyone else kills it (clue book answers #48 and #29). Possible lair regions are listed in §6.2.

### 5.5 Mines

Only the mine named in rumours or notices has trouble at any one time. Mines are deep, multi-level battlefields with randomised layouts (about 30 possible), dwarf puzzle-doors (answers in §5.8), missile and potion floor traps, and dwarf **pit traps**.

- **Escaping a pit trap:** use a Stone-Tar potion, or pray to St. Dismas, St. Gregory Thaumaturgus, St. Peter or St. Reinold. Climbing out needs excellent Agility, and a human pyramid needs everyone agile. Digging uses the party's average Artifice. Every failed attempt brings a malicious dwarf to torment you. (In version 6 Stone-Tar sometimes failed here; the clue book notes this as a v6 bug.)
- **Before going in:** cast weapon and armour boosts (potions and saints) at the entrance, since they last the whole expedition, and keep some DF in reserve.
- **Lighting:** areas you have explored stay lit until you leave the mine.
- **Identify which of three situations you face** from the first level down and the speaker behind the first puzzle-door:

**The megalomaniac dwarf.** Level 1 holds bears, kobolds or a dwarf. Past the door, a beady-eyed dwarf recites a rhyme about taking all the miners' riches for himself.

- Level 2 has giant spiders and splits into two paths, which reconnect only on level 2:
  - The **treasure path** (gnomes and kobolds, behind a puzzle-door) leads to the endless **gnome fountain**. Fight past it and run for the ladder down; one or two gnomes will follow you down. The bottom level holds the **king's treasure chest**.
  - The **king path** (dwarfs, with an open ladder) leads past a final puzzle-door into the king's realm, which you cannot leave except by winning, losing or surrendering.
- His **red hat** makes him untouchable; he just sends creatures against you. Three ways to beat him:
  - Trade him **his treasure** for the mine. This is the reliable method, so take the treasure path first.
  - Trade him **15 different potions**.
  - **Grab the hat** with exceptional missile skill or Agility. This is easiest right after defeating his creatures.

**The Dark Gate.** Level 1 holds kobolds and gnomes. Past the door, a dwarf drops from the ceiling begging you to pity them. The dwarfs here are on your side.

- Levels 2–5 are linked by plain ladders. A puzzle-door on level 5 guards level 6, where the gate is.
- Side doors on levels 2, 3 and 4 lead to dead-end bonus areas:
  - Level 2: a dwarf gives you a high-quality weapon, and a chest holds potions.
  - Level 3: a dwarf heals you, and a holy symbol restores DF.
  - Level 4: you can find a **relic** that any cathedral will value.
- **Closing the gate:** after each won fight you get one attempt. Use a prayer to **St. Boniface, St. Emydius or St. Raphael** (most reliable), or Firewall (works against some gates; the guardians give a clue), the party's average Strength, or the single best Artifice. Artifice usually beats brute force.

**The dwarf–kobold war.** Bears on level 1. Past the door stands one aggressive dwarf, offering you choices from "push past" to "leave".

- Levels 1 and 2 (bears, then spiders) each have a puzzle-door; talking behind them explains the situation.
- Level 3 (gnomes) has two ladders:
  - **Dripping water, gnomes and tatzelwurms** below: you are near the **kobold** realm.
  - **Gargoyles, with gold or fire showing through cracks**: you are near the **dwarf** realm.
- Pick a side by going through the other side's door:
  - Going through the **red door** attacks the kobolds. They are led by a kobold-king alchemist who throws potions and boosts his guards.
  - Going through the **gold door** attacks the dwarfs and their overseer. This is slightly harder but more rewarding: the grateful kobolds give you potions.
- Skip the deep connecting level. It is full of hell-hounds and gives you nothing.

### 5.6 The Wild Hunt and the schrat

Humbling or killing a lone forest witch, or destroying a High Sabbat or the Templar monastery, may set the **Wild Hunter** on your trail. You can evade him (Woodwise and Stealth), drive him off for a while with a saint, or beat him in battle (he needs high-quality weapons and enormous damage), but he keeps coming back **until you invoke the right saint**. You learn that saint by **befriending the schrat**, a forest spirit the Hunt also pursues. The schrat's fruit also **permanently raises a character's Strength**, with no side effects.

### 5.7 The witch quest (main storyline)

This is the only quest that happens once. It starts with a **dream shared by the whole party**, which comes once the party has modest-to-good power and Fame. You can also stumble into it by finding a witches' ceremony, the Templar monastery, or the **wise woman** in a crumbling manor house. The wise woman gives useful hints only after the dream. She is usually south-west of Magdeburg and east of Goslar, between the river branch and the north slope of the Harz (answer #25).

You must break **at least one** great seal (Sabbat or Templar demon) to enter the Citadel, and **both** to get past its first gate.

#### Phase 1 — the High Sabbat

- **When and where:** a Sabbat can start on the Vernal Equinox (21 March), Holy Thursday (12 April), Ascension (26 May), Corpus Christi (11 June), Midsummer's Eve (21 June), the Autumnal Equinox (22 September), All Hallows' Eve (30 October) or the Last Sabbat (26 December). After each one there is a 50% chance the next date is skipped, so expect four to eight a year.
- **How to find out which:**
  - Ask the witches themselves: a lone witch's hut, or a Satanist village.
  - Ask the wise woman.
  - Pray to **St. Hildegard** (Virtue only 13) at the small stony, ruin-like spots on the map. At a Sabbat site this reveals the next time and place.
  - The candidate sites are listed in §6.2.
- **Inside:** get in by stealth, disguise or boldness. Four rites are going on:
  - **Feast preparation:** baptise or rescue the innocents to ruin it. This earns Virtue with little suspicion, unless you are caught.
  - **Satanic baptism:** can only be ruined secretly with **St. Emydius** or **St. Gregory Thaumaturgus**.
  - **Flying:** sabotage it and you may steal the flying ointment, useful later for a quick escape.
  - **Altar construction:** sabotaging this is the most useful, because it **weakens the demon they summon**.

  Evil you witness and do not foil costs Virtue, and so does running away. Weak parties can wait in the forest at the edge for a long time without being found.
- **Winning:** do not eat at the feast unless you have purified it. Stay for the final summoning, then attack before the ritual ends. Beat the demon and the waves of cultists, then **break the great seal**. High witches throw potion-like magic.
- **Listen carefully** for clues to the **Templar monastery's location**, and note **the name of the high witch presiding**. That name is the monastery's password: **Reinhard** (answer #41).

#### Phase 2 — the Templar Fortress Monastery

- **Location:** fixed at the start of each game to one of three sites. They are listed in §6.2.
- **Bring:** Eater-Water or a skilled lockpicker, a high-Perception leader (secret doors are everywhere; Truesight helps), plenty of healing potions, and **DF saved for the evil things inside** rather than spent on healing.
- **Entering:**
  - Outside, St. Gabriel, St. Gertrude of Nivelles or St. Raphael give hints about the hidden entrance, and St. Boniface may weaken the defenders.
  - In the grounds, **say the high witch's name at the tombstones** and the real entrance appears.
  - The first outbuilding yields a **bone**. Keep it.
- **Main courtyard:** the fountain can heal, at a risk. The exits lead in five directions:

  | Direction | Leads to |
  | --- | --- |
  | West | **Dungeon.** Victims of the tower pit trap land in its NW corner; escape before the jailers come. In the SE corner, an animated **skeleton wants his bone**. Give it to him and he tells you the demon's weakness. |
  | North-east | **Special rooms.** A dying **mad monk**: talk about God, hear his confession and see to his last needs, and he whispers how to avoid the tower pit trap. |
  | East | **Secondary courtyard.** Guards here know the day's passwords: **"Captain Satan"** and **"Beelzebub Forever"** (answer #5). |
  | South-west | **Research room.** A writing desk where you may learn new formulas. |
  | South | **Main tower.** Described below. |

- **Main tower, going down:** get through locked and secret doors to overhear the **Preceptor** plotting with a local lord. Defeat and question him. His gear is superb, but his satanic weapon drops to quality 45 in your hands. Further down, rescuing books from a fire can earn knowledge or Virtue.
- **Main tower, going up:**
  - A guardroom, which you pass safely with the passwords. A chest here holds any gear taken from you if you were captured.
  - Next, a choice:
    - **The stair** leads to monks at an evil altar. Beating them may raise Virtue.
    - **The locked door** leads to a **trophy room**. Twist the right head, **the stag** (the monk's clue, answer #23), to disarm the trap beyond the next door.
  - Past that comes the stair up to the **great demon**.
- **The demon:** you get **one chance before the battle** to use potions or saints, during the interaction only. **Its weakness is Fleadust** (answer #35, which is also what the skeleton tells you). Other potions do nothing to it. Some choices can weaken it from its strong form to its weaker one. Killing it **breaks the second seal** and reveals **the Citadel's location**.

#### Phase 3 — Baphomet's Citadel of the Apocalypse

- **Location:** random each game, revealed by beating the Templar demon. The possible regions are listed in §6.2.
- **Preparation:** a very strong party with top-quality weapons and armour, boosted by potions, and many restorative and battle potions. **St. Polycarp** and **Firewall** protect against the flames. Keep DF in hand for the situations inside. Save before you go in.
- **Your goal:** win inside each of the first six gates, **from left to right**, taking a symbolic key from each. Then face a dragon and Baphomet at the seventh.

| Gate | What you face | How to win |
| --- | --- | --- |
| Courtyard | Giant gnomes | Wear them down with heavy missiles and damaging potions, hold some back with Stone-Tar, and gang up on one at a time. |
| 1st | A fire-and-ice gauntlet, then demons | The gauntlet depends on Agility, so remove heavy gear; **Firewall** prevents almost all the damage. Shoot the demons as they close, slow them with Sunburst, and focus fire. |
| 2nd | A lake of fire, then vulcans among walls of fire | Only **St. Cecilia** gets you across the lake unharmed; anything else costs Str and End. Use St. Polycarp or Firewall against the vulcans and close to melee, since their missiles wreck armour. Visit the **shipwreck** ruin afterwards to learn the backstory and get the second key. |
| 3rd | Enemy alchemists on a field of traps | One of the hardest fights in the game. **Spread out** so each thrown potion hits one person, focus missile fire on one alchemist at a time, and send melee fighters at the nearest one. Afterwards, fully heal your best-Perception character and have them walk the trap field slowly, with the toughest character taking any trap that goes off. |
| 4th | Skeletal warriors in the dark | A saint can light the area but may not be worth the DF. The key is easy to find. |
| 5th | Demon locusts in banquet halls, then the **Horseman of Famine** | Use high-damage rather than high-penetration weapons, since locusts have no armour. Dead locusts heal like Essence of Grace. **Offer Famine your money and goods** (answer #45): famine has no power over the wealthy, so he takes the money and gives you the key. Offering a life costs a life only if the party has three or more members. |
| 6th | Goblin lancers of War | Every battle here leaves **permanent wounds**. A **single duel** succeeds at half the champion's best weapon skill, but the demons pick the champion and the winner loses a lot of Str and End permanently. The **least damaging option**: pray to **St. Apollinarius, St. Genevieve or St. Godfrey** and accept the "loss of blood". Everyone loses a lot of Strength at once, but **only 5 points of it is permanent**. |
| 7th | The seven-headed **Hell Dragon**, then **Baphomet** | You can barely reach the dragon in melee. It has quality-99 armour, so fast-firing missiles beat slow heavy ones. It is immune to Arabian Fire and Breath of Death, so use **Thunderbolt**, and keep up a stream of **Sunbursts** as against any dragon. Don't worship it. Then **refuse Baphomet's offers and stay hopeful** (answer #14): hope is the seventh key. |

**Reward:** 133 / 200 / 300 Fame (Basic / Standard / Expert), a large Virtue increase, and the destruction animation. The game carries on afterwards. To retire, return to any inn; retirement also writes a save.

### 5.8 Dwarf puzzle-door answers

There are 36 possible puzzle-doors. They appear at random in mines, and a wrong answer usually sets off a trap. Find your door by its first words or setup. Sandy Petersen designed the puzzles; these answers come from the clue book.

| # | How to recognise it | Answer |
| --- | --- | --- |
| 1 | Lead, gold and silver faces; lead says "Pape mimer aleppe" | **silver** face |
| 2 | Letters-for-numbers sum `ELF + ELF = FOOL`; knobs 5–9 | **7** |
| 3 | Two dwarf paintings: "Brothers and sisters have I none…" | **his son** |
| 4 | Gold, silver and copper statements about Tifsyn's only son (each metal's pair is all true or all false) | **silver** |
| 5 | Gold, silver, copper and lead knobs; "only one statement is wholly true" (four statements) | **silver** |
| 6 | Gold and silver dwarf statues: one always lies, one always tells the truth | touch the **gold** statue |
| 7 | `OTTFFSS?` sequence; knobs A, E, I, O, U | **E** |
| 8 | Four heads; Hootvin; gold and silver knobs | **silver** knob |
| 9 | Six faces, the sixth says "Black is white" | **silver** knob |
| 10 | Six faces: Four calls Six a liar; four keys | **copper** key |
| 11 | Three statues, one of which may lie or tell the truth: "touch the one that cannot be Hardgrep" | **gold** statue |
| 12 | Tifsyn, Hoondit and rust wine: "name Tifsyn's folk" | **dwarf** |
| 13 | Gold dwarf, gold kobold, silver gnome, silver ogre: "push Gymer's face" | the **ogre** |
| 14 | Narm, Nenn, Krocht and their fathers Hod, Elt and Moc: "touch Krocht" | **gold** face |
| 15 | Four masks: "Is Krott a dwarf, kobold or gnome?" | **gnome** |
| 16 | `WITNLIT?` | **S** |
| 17 | "O, HE SAW FOUR STARS IN HEAVEN SINGING ALLELUIA": press the word that does not fit | **IN** |
| 18 | Three heads: "Press the head that cannot be Krusad's" | **copper** head |
| 19 | Six faces, all lying; Repin, Golibert and Hansu | **Face Four** |
| 20 | Brass faces, "all lie or all speak true"; "Dwarfs are tall and willowy" | **silver** key |
| 21 | Three faces each say at least one truth; Gymer's only son is Kizler or Aubyn | **silver** key |
| 22 | Four "if…then" statements about four keys | **lead** key |
| 23 | Silver: "At least one of us three is a liar"; Copper: "Press gold" | **silver** face |
| 24 | Gold: "Silver speaks truth, when he speaks at all"; Copper: "At least one of us is a liar" | **copper** face |
| 25 | `1 2 3 5 7 11 13 17 19 23` | **29** |
| 26 | `1 1 2 3 5 8 13 21 34 55` | **89** (version 6 wrongly accepted 123; 483.07 needs the true answer) |
| 27 | ABCESS, DEFINE, LAUGHING, HIJINKS, UNOPENED, ERSTWHILE, RHYTHM, STUBBLE | **RHYTHM** |
| 28 | `27 64 125 216 343` | **512** |
| 29 | James, John, Matthew, Peter, Stephen, Thomas | **STEPHEN** |
| 30 | `OOO + OOO = AAAH`: press the "H" knob | **0** |
| 31 | Eight brass faces; gold, silver, copper and iron keys | **gold** key |
| 32 | Gold: "Press silver"; Silver: "Exactly one of us speaks the truth" | **gold** face |
| 33 | Dwarf and kobold statues; dwarf: "The statue which opens the door always lies" | the **kobold** |
| 34 | Adam, Seth, Enos … Noah: "press the missing name" | **ENOCH** |
| 35 | Austria, Bavaria, Bohemia, Burgundy, Portugal, Switzerland | **Portugal** |
| 36 | `HOCUS + POCUS = PRESTO`: press "E" | **5** |

---

## 6. Maps

### 6.1 Why no map images are embedded

The repo's generated Darklands cluebook includes ten "regional maps" (`docs/maps/Darklands/01…10-darklands-area-map.svg`). **They are not used here.** They come from hand-typed 20×10 grids in the trainer's `AreaData.cs` with no stated source, and the cluebook itself calls them schematic. They show regions such as "Satanic Cult Lands" and "Final Fortress", with sites like a "Last Inn" and a "Draconite Cave", that do not exist in the game. In Darklands the Templar monastery and Baphomet's Citadel are placed at random from fixed candidate sites each game (§6.2), so no fixed map of them can be right.

The real travel map is one continuous map of Greater Germany, from the North Sea and Baltic down to the Alps and from Burgundy and Lorraine east to Bohemia, Silesia and Prussia. The boxed game came with a colour map whose grid references (columns A–H, rows 1–8) are the ones the clue book uses. In play, **F6** shows a small map with your position, and **Tab** cycles through the cities on it.

### 6.2 Location gazetteer (from the clue book's answers)

These are the fixed candidate sites. The game picks among them each time you create a new world.

**High Sabbat sites** (answer #7). Each Sabbat picks one at random:

| Site | Where |
| --- | --- |
| Totengrund | west of Lüneburg |
| Anjum | north-west of Groningen, in the coastal marshes |
| Bartschsumpf | swamp north of Breslau, south of Posen |
| Bracken | south-south-west of Goslar, southern Harz, just east of the road |
| Hexentanzplatz | south-east of Goslar, southern Harz, along the lower river that rises there |
| Hornisgrinde | due east of Strassburg, in the heights of the Black Forest |
| Raczq | second range of forested hills south of Teschen |
| Feldberg | mountaintop just south of Freiberg-im-Breisgau |
| Watzmann | Kitzbühel Alps peak due south of Salzburg, west of the river that runs past Salzburg into the Inn |
| Achlum | south-east of Görlitz, southern arm of the Riesengebirge, just west of the Görlitz–Kuttenberg road |

**Templar Fortress Monastery** (answer #31). One site is chosen per game:

- **Lugum**, north-west of Flensburg
- **Teufelstein**, high in the Riesengebirge, south-south-west of Görlitz
- **Tafelfichte**, in the Fischbacher Alps north-east of Graz, well south of Wien

**Baphomet's Citadel** (answer #50). The possible regions:

- the Kitzbühel Alps south of Salzburg
- the lake-swamps south of Pressburg and south-east of Wien
- western Franconia, north-east of Frankfurt am Main and west-south-west of Fulda

**Dragon lair regions** (answer #9):

- the geest between Bremen and Hannover
- a Sauerland valley east-north-east of Köln, almost halfway to the Paderborn–Frankfurt road
- deep in the central Harz south-east of Goslar
- the great forest north of the Warthe, north-east of Frankfurt an der Oder and south-south-west of Stettin
- an Erzgebirge peak just west of due north of St. Joachimsthal
- a Böhmerwald peak north of Passau and south-south-west of Bürglitz, just south of the source of the western Moldau
- a hilltop in the mountains west of the Rhine, west-north-west of Freiberg-im-Breisgau and north-north-west of Basel, between two rivers flowing towards Nancy
- the Tauern range south-east of Steyr, south-west of Wien and west-north-west of Graz, near the eastern end of the range

**Wise woman's manor** (answer #25): south-west of Magdeburg and east of Goslar, between the river branch and the north slope of the Harz.

**Other unique sites** reported by players: the **Devil's Bridge** and the **Good Witch** (Cheatbook tips). Unconfirmed by the clue book.

### 6.3 Cities of the Empire

From the clue book's city chart (spellings as printed; the OCR of the per-city guild data is too damaged to reproduce reliably):

Aachen · Augsburg · Bamberg · Basel · Berlin · Brandenburg · Braunschweig · Bremen · Breslau · Bromberg · Brünn · Bürglitz · Danzig · Deventer · Dortmund · Dresden · Duisberg · Elburg · Erfurt · Flensburg · Frankfurt am Main · Frankfurt an der Oder · Freiberg · Freiberg-im-Breisgau · Fulda · Fürstenberg · Görlitz · Goslar · Graz · Groningen · Hall · Hamburg · Hannover · Heidelberg · Kassel · Kempen · Koblenz · Köln · Konstanz · Kufstein · Kuttenberg · Leer · Leipzig · Linz · Lübeck · Lüneburg · Luxemburg · Magdeburg · Mainz · Marienburg · München · Münster · Nancy · Nakskov · Nördlingen · Nürnberg · Nymwegen · Olmütz · Osnabrück · Paderborn · Passau · Posen · Prag · Prenzlau · Pressburg · Regensburg · Rostock · Rottweil · Salzburg · Schleswig · Soest · Speyer · St. Joachimsthal · Stettin · Steyr · Stralsund · Strassburg · Stuttgart · Teschen · Thorn · Vordingborg · Wesel · Wien · Wismar · Wittenberg · Worms · Würzburg · Xanten · Zürich · Zwolle

Watch out for similar names. **Frankfurt am Main** and **Frankfurt an der Oder** are separate cities, and so are **Freiberg** (in Saxony) and **Freiberg-im-Breisgau** (the real-world Freiburg).

---

## 7. Reference

### 7.1 Attributes

| Attribute | What it does |
| --- | --- |
| Endurance (End) | Stamina in battle. You collapse at 0. Counts towards carrying capacity (Str + End). |
| Strength (Str) | Life: **you die at 0**. Gives melee damage and hit bonuses above a weapon's range, and counts towards carrying capacity. |
| Agility (Agl) | Missile defence, climbing and sneaking. Reduced by encumbrance. |
| Perception (Per) | Spotting traps, secret doors and ambushes. Best on the leader. |
| Intelligence (Int) | Alchemy success, academic and religious careers. |
| Charisma (Chr) | The leader's persuasion and bargaining. |
| Divine Favor (DF) | Per-character prayer credit, 0–99 (§4.9). |

### 7.2 Skills

| Skill | Use |
| --- | --- |
| Edged / Impact / Flail / Polearm / Thrown / Bow / Missile Device | Weapon families. Bows fire faster; missile devices (crossbows, arbalests, handguns) hit harder but are heavy. |
| Alchemy | Mixing potions; dealing with alchemists. |
| Religious Training | Faster DF regain; dealing with clergy. |
| Virtue | Unlocks saints; some careers (Knight 16+, Hermit 15+); destroying evil altars. |
| Speak Common | Talking and fast-talking; the leader's key skill. |
| Speak Latin, Read & Write | Universities, monasteries, alchemists. Best combined on one person. |
| Healing | The party's single best value sets the recovery rate. |
| Artifice | Picking locks (with lockpicks), disarming traps, mechanical solutions such as blocking the Dark Gate. |
| Stealth | Sneaking (sometimes one person, sometimes everyone). |
| Streetwise | Urban dealings. Rarely critical. |
| Riding | Outrunning encounters, jousting. The least useful skill. |
| Woodwise | Spotting outdoor ambushes and trouble early. |

### 7.3 Careers (ladders as they appear in the game)

| Group | Careers |
| --- | --- |
| Military | Recruit → Soldier → Veteran → Captain; Hunter; Bandit |
| Rural | Peasant → Schulz |
| Noble | Noble Heir → Courtier / Knight → Manorial Lord |
| Religious | Novice Monk/Nun → Monk/Nun → Abbot/Abbess; Oblate; Hermit; Friar → Priest → Bishop |
| Academic | Student → Clerk → Physician / Professor; Alchemist → Master Alchemist |
| Mercantile | Vagabond, Peddler → Local Trader → Travelling Merchant → Merchant-Proprietor |
| Crafts and low life | Laborer; Apprentice → Journeyman → Master Craftsman; Thief; Swindler |

### 7.4 Weapons and armour

These tables are the clue book's (*Equipment & Combat*, pp. 34–38), read from the page images of the scan rather than its OCR text. The clue book was written for version 6; no later table was found. **[Verified]** that these are the printed figures; the in-game values in 483.07 were not checked against them.

**How to read them** (the clue book's own definitions):

- **Speed** — lower is faster. **Pen** — penetration; higher is better. **Dmg** — roughly the most Endurance damage a penetrating hit can do (Strength damage is less, sometimes much less).
- **Skill** — the weapon skill needed to use it without special penalties. **Str** — the Strength range: below the low figure you take hit and damage penalties, above the high figure you get bonuses.
- **Wgt** — pounds (bulky weapons such as pikes carry an extra penalty). **Rarity** — higher means harder to find, especially in small cities.
- **Price** — the typical price for average (quality 25) gear in a mid-sized (size 5) city; big cities are a little cheaper, quality changes prices a lot, and there is a random element. The clue book does not print the unit.
- **††** — two-handed: no shield while it is in use.

**Weapons**

| Weapon | Speed | Pen | Dmg | Skill | Str | Wgt | Rarity | Price |
| --- | ---: | ---: | ---: | ---: | --- | ---: | ---: | ---: |
| ***Edged*** | | | | | | | | |
| Two-handed sword †† | 95 | 4 | 14 | 19 | 21–31 | 10 | 6 | 660 |
| Longsword | 55 | 3 | 12 | 18 | 19–29 | 6 | 4 | 270 |
| Falchion | 45 | 2 | 10 | 14 | 15–29 | 4 | 4 | 170 |
| Shortsword | 40 | 4 | 8 | 16 | 13–28 | 3 | 5 | 170 |
| Poniard | 30 | 4 | 5 | 10 | 12–27 | 1 | 4 | 80 |
| Dagger | 25 | 3 | 6 | 8 | 11–27 | 1 | 4 | 55 |
| Battleaxe †† | 100 | 3 | 15 | 12 | 22–30 | 8 | 6 | 500 |
| Hand axe | 45 | 2 | 9 | 8 | 15–29 | 4 | 4 | 130 |
| Field axe †† | 65 | 1 | 7 | 8 | 14–28 | 5 | 3 | 30 |
| (small knife) | 25 | 1 | 4 | 7 | 10–75 | 0 | — | — |
| ***Impact*** | | | | | | | | |
| Great hammer †† | 120 | 6 | 11 | 20 | 24–30 | 9 | 7 | 740 |
| Giant cudgel †† | 130 | 5 | 10 | 10 | 27–33 | 15 | 2 | 170 |
| Maul or giant mace †† | 90 | 4 | 12 | 9 | 25–32 | 12 | 3 | 200 |
| Military hammer | 50 | 5 | 8 | 12 | 15–29 | 3 | 5 | 330 |
| Mace | 40 | 4 | 9 | 8 | 14–29 | 4 | 3 | 170 |
| Club | 45 | 3 | 7 | 4 | 16–30 | 5 | 1 | 20 |
| ***Flails*** | | | | | | | | |
| Two-handed flail †† | 130 | 5 | 12 | 18 | 20–35 | 8 | 4 | 170 |
| Military flail | 70 | 4 | 10 | 14 | 17–99 | 4 | 6 | 160 |
| ***Polearms*** | | | | | | | | |
| Pike †† | 140 | 4 | 12 | 21 | 20–32 | 17 | 4 | 170 |
| Halberd †† | 105 | 4 | 15 | 19 | 23–31 | 12 | 5 | 430 |
| Long spear | 85 | 3 | 11 | 12 | 20–32 | 9 | 4 | 130 |
| Short spear | 70 | 3 | 9 | 8 | 17–33 | 7 | 3 | 100 |
| Quarterstaff †† | 40 | 1 | 6 | 10 | 16–33 | 7 | 1 | 12 |
| ***Thrown*** | | | | | | | | |
| Throwing axe | 240 | 2 | 9 | 19 | 20–31 | 3 | 6 | 50 |
| Javelin | 240 | 3 | 8 | 10 | 18–29 | 3 | 5 | 20 |
| Dart | 180 | 3 | 6 | 11 | 16–29 | 1 | 8 | 35 |
| Throwing knife | 240 | 2 | 5 | 30 | 13–50 | 1 | 8 | 40 |
| ***Bows*** | | | | | | | | |
| Composite bow †† | 210 | 6 | 5 | 30 | 22–32 | 7 | 12 | 7600 |
| Longbow †† | 180 | 6 | 5 | 25 | 20–31 | 8 | 10 | 1600 |
| Shortbow †† | 150 | 4 | 5 | 20 | 16–29 | 6 | 3 | 230 |
| ***Missile devices*** | | | | | | | | |
| Crossbow †† | 540 | 6 | 7 | 14 | 18–99 | 9 | 2 | 270 |
| Arbalest †† | 660 | 7 | 8 | 16 | 20–99 | 19 | 5 | 530 |
| Iron handgun †† | 720 | 5 | 9 | 12 | 17–99 | 14 | 6 | 740 |
| Brass handgun †† | 780 | 7 | 9 | 11 | 16–99 | 13 | 9 | 1650 |
| ***Shields*** | | | | | | | | |
| Small shield | — | — | — | — | — | 3 | 3 | 70 |
| Medium shield | — | — | — | — | — | 6 | 4 | 100 |
| Large shield | — | — | — | — | — | 10 | 5 | 130 |

**Armour** (Thickness is compared against a weapon's penetration; higher is better. For full protection a character needs one piece on the vitals and one on the limbs.)

| Armour | Area | Thickness | Wgt | Rarity | Price |
| --- | --- | ---: | ---: | ---: | ---: |
| Plate | Vitals | 5 | 28 | 7 | 2700 |
| Plate | Limbs | 5 | 31 | 7 | 2500 |
| Brigandine | Vitals | 4 | 27 | 3 | 930 |
| Brigandine | Limbs | 4 | 29 | 4 | 930 |
| Chainmail | Vitals | 4 | 23 | 4 | 1200 |
| Chainmail | Limbs | 4 | 26 | 4 | 1130 |
| Scale | Vitals | 3 | 21 | 5 | 900 |
| Scale | Limbs | 3 | 24 | 6 | 1000 |
| Cuirbouilli | Vitals | 2 | 6 | 3 | 450 |
| Cuirbouilli | Limbs | 2 | 8 | 4 | 460 |
| Studded leather | Vitals | 2 | 8 | 3 | 330 |
| Studded leather | Limbs | 2 | 10 | 4 | 370 |
| Leather | Vitals | 1 | 4 | 2 | 100 |
| Leather | Limbs | 1 | 4 | 2 | 100 |
| Padded | Vitals | 1 | 6 | 2 | 70 |
| Padded | Limbs | 1 | 6 | 2 | 70 |
| None | Either | 0 | 1 | — | — |

Plate, brigandine, chainmail and scale count as **metal** armour; the rest are non-metal. **Full plate weighs 59** (28 + 31), so you need Str + End of at least 59 just to wear it unencumbered (§4.6).

What the tables show in play *(clue book's comments, plus arithmetic on the tables)*:

- **Penetration 4–5 or better is the safe choice** for people who hate swapping weapons (clue book): a hit whose penetration is below the armour's thickness does only an eighth of normal damage, rounded down, so any weapon with damage 7 or less can do **nothing** on such a hit. Using the rule in §4.6 (full damage only when penetration is *higher* than thickness, a third when equal): against brigandine or chainmail (thickness 4), only the penetration-5+ weapons — great hammer, giant cudgel, military hammer, two-handed flail, longbow, composite bow, crossbow, arbalest and both handguns — do full damage; penetration-4 weapons do a third. Against plate (thickness 5) only the great hammer, the two big bows, the crossbow, the arbalest and the brass handgun get full damage. (Vulnerable attacks add 1–4 penetration.)
- **Fast weapons suit unskilled fighters**, who otherwise may never land a hit.
- **The military flail and all missile devices give no bonus to the very strong** (their Strength range tops out at 99), and the clue book says a very strong wielder usually breaks the military flail.
- **Cuirbouilli and studded leather** give thickness 2 for a fraction of chainmail's weight — the fallback for characters too weak for metal (§4.4 lists where the Dutch clothmakers sell them).
- **The composite bow** is the rarest and dearest item on the list; the longbow matches its penetration for a fifth of the price.

| Other equipment | Notes |
| --- | --- |
| Rope, grappling hook | Some encounters use rope up, so carry spares |
| **Lockpicks** | The user's Artifice matters far more than the pick's quality, so buy a cheap set early |
| Musical instrument | Boosts St. Cecilia's aid |
| Horses | §4.10 |

Arrows and quarrels can often be recovered after a battle; handgun balls cannot.

### 7.5 Ingredients

Aqua Regia · Brimstone · Choleric Base · Sanguine Base · Melancholic Base · Phlegmatic Base · Solanaceae · Antimoni · Manganes · Zincblende · Zinken · White Cinnabar · Pitchblende · Naphtha · Gum · Alum · Orpiment · Nikel · Marsh Vapor · Camomile · Mondragora · Eastern Black Bean · Gold

Rare ones, such as Marsh Vapor and Manganes, are sold in only a few cities, and which cities is decided per game. Write down where you find them.

### 7.6 Potion formulas

Transcribed from the clue book. Prices are its "typical size-5 city" figures (pfennigs). MN is the magic number; Risk is the chance of serious trouble if a mix fails. Which formulas *you* get offered is random per game, but each formula's recipe is fixed. Verify the recipe on the in-game formula screen before you buy ingredients in bulk; a few OCR readings below may be off by a digit.

| Potion | Formula (inventor) | Q | Value | Ingred. cost | MN | Risk | Ingredients |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Noxious Aroma | al-Razi | 25 | 107 | 93 | 80 | low | 3 Brimstone, 2 Choleric, 1 Sanguine, 1 Melanc. |
| | Gerard of C. | 35 | 141 | 104 | 91 | low | 4 Brimstone, 1 Choleric, 1 Sanguine, 1 Melanc. |
| | Petrus Bonus | 45 | 174 | 128 | 96 | low | 5 Brimstone, 3 Choleric, 1 Sanguine |
| Eyeburn | Solomon | 25 | 88 | 94 | 84 | mod | 1 Aqua Regia, 2 Brimstone, 2 Choleric |
| | Galen | 35 | 116 | 104 | 94 | mod | 1 Solanaceae, 2 Brimstone, 3 Choleric |
| | Nicolas Flammel | 45 | 143 | 99 | 103 | mod | 1 Antimoni, 2 Brimstone, 3 Choleric, 1 Melanc. |
| Sunburst | African | 25 | 306 | 184 | 91 | high | 1 Manganes, 1 Zincblende, 1 Aqua Regia, 1 Zinken, 2 Choleric |
| | Raimundus Lullus | 35 | 401 | 196 | 99 | high | 1 Manganes, 1 White Cinnabar, 1 Aqua Regia, 1 Zinken, 2 Brimstone |
| | Brother Elias | 45 | 497 | 158 | 110 | high | 1 Manganes, 1 Aqua Regia, 1 Zinken, 2 Brimstone |
| Black Cloud | (Or) | 25 | 233 | 142 | 98 | low | 1 Zincblende, 2 Pitchblende, 1 Choleric |
| | (RG) | 35 | 306 | 179 | 105 | low | 1 Naphtha, 1 Pitchblende, 1 Choleric |
| | Michael Scot | 45 | 379 | 90 | 112 | low | 1 Zincblende, 2 Pitchblende, 1 Brimstone, 1 Choleric, 1 Melanc. |
| Stone-Tar | Sina | 25 | 166 | 128 | 109 | mod | 1 Aqua Regia, 1 Gum, 1 Brimstone, 3 Phlegmatic, 1 Melanc. |
| | Albertus Magnus | 35 | 218 | 116 | 121 | mod | 1 Gum, 1 Alum, 1 Brimstone, 3 Phlegmatic, 1 Melanc. |
| | Rob. de Ketene | 45 | 270 | 118 | 133 | mod | 1 Gum, 2 Brimstone, 3 Phlegmatic, 2 Melanc. |
| Fleadust | al-Razi | 25 | 241 | 142 | 114 | low | 1 Antimoni, 1 Orpiment, 1 Nikel, 1 Choleric, 2 Sanguine |
| | Nicolas Flammel | 35 | 316 | 152 | 120 | low | 2 Antimoni, 1 White Cinnabar, 1 Nikel, 1 Choleric, 2 Sanguine |
| | Richard A. | 45 | 391 | 137 | 127 | low | 1 Orpiment, 1 White Cinnabar, 1 Nikel, 1 Choleric, 1 Sanguine |
| Thunderbolt | al-Tamimi | 25 | 401 | 232 | 130 | high | 2 Manganes, 1 Orpiment, 1 Aqua Regia, 4 Choleric |
| | Maimonides | 35 | 527 | 235 | 139 | high | 2 Manganes, 1 Aqua Regia, 1 Brimstone, 4 Choleric |
| | Arnald of V. | 45 | 652 | 216 | 152 | high | 2 Manganes, 1 Aqua Regia, 4 Choleric |
| Eater-Water | Solomon | 25 | 510 | 334 | 137 | mod | 1 Zincblende, 2 Orpiment, 1 Solanaceae, 3 Aqua Regia, 2 Phlegmatic |
| | Alfred of S. | 35 | 670 | 342 | 146 | mod | 2 Antimoni, 5 Aqua Regia, 2 Zinken, 2 Phlegmatic |
| | Gerard of C. | 45 | 829 | 276 | 155 | mod | 2 Orpiment, 3 Aqua Regia, 2 Brimstone, 2 Phlegmatic |
| Arabian Fire | Geber | 25 | 578 | 241 | 160 | high | 1 Manganes, 2 Naphtha, 1 Gum, 4 Choleric, 1 Sanguine |
| | Zadith | 35 | 759 | 229 | 165 | high | 2 Naphtha, 1 Zincblende, 1 Gum, 3 Choleric, 1 Sanguine |
| | Hugh | 45 | 940 | 209 | 170 | high | 2 Naphtha, 1 Gum, 1 Pitchblende, 3 Choleric, 1 Sanguine |
| Breath of Death | Smaragdinus | 25 | 617 | 288 | 189 | high | 1 Marsh Vapor, 2 White Cinnabar, 1 Aqua Regia, 4 Choleric, 4 Melanc. |
| | al-Kindi | 35 | 810 | 257 | 194 | high | 1 Marsh Vapor, 2 White Cinnabar, 1 Alum, 4 Choleric, 4 Melanc. |
| | Simon C. | 45 | 1002 | 238 | 199 | high | 1 Marsh Vapor, 2 White Cinnabar, 1 Camomile, 4 Choleric, 4 Melanc. |
| Deadly Blade | Hayyan | 25 | 298 | 207 | 124 | mod | 1 White Cinnabar, 1 Aqua Regia, 2 Mondragora, 3 Sanguine, 2 Melanc. |
| | Vincent B. | 35 | 391 | 210 | 133 | mod | 1 Antimoni, 2 White Cinnabar, 2 Mondragora, 3 Sanguine, 2 Melanc. |
| | Roger of H. | 45 | 484 | 177 | 142 | mod | 1 White Cinnabar, 2 Mondragora, 1 Pitchblende, 3 Sanguine, 2 Melanc. |
| Strongedge | al-Majriti | 25 | 275 | 210 | 140 | low | 1 Aqua Regia, 1 Gum, 4 Zinken, 2 Sanguine |
| | John of R. | 35 | 361 | 189 | 148 | mod | 1 Aqua Regia, 1 Gum, 1 Nikel, 4 Zinken, 3 Sanguine |
| | Petrus Bonus | 45 | 446 | 168 | 156 | high | 1 Aqua Regia, 1 Gum, 2 Nikel, 4 Sanguine |
| Greatpower | ibn Rushd | 25 | 246 | 187 | 131 | high | 1 Gum, 1 Pitchblende, 3 Zinken, 1 Choleric, 3 Sanguine |
| | Jildaki | 35 | 323 | 170 | 136 | high | 1 Solanaceae, 1 Pitchblende, 2 Zinken, 1 Choleric, 4 Sanguine |
| | Albertus Magnus | 45 | 400 | 146 | 142 | high | 1 Gum, 2 Nikel, 1 Pitchblende, 1 Choleric, 2 Sanguine |
| Trueflight | ibn Umail | 25 | 256 | 200 | 127 | mod | 1 Antimoni, 2 Solanaceae, 1 Alum, 2 Brimstone, 2 Choleric |
| | al-Bitruji | 35 | 336 | 170 | 135 | mod | 1 Antimoni, 2 Solanaceae, 1 Alum, 3 Choleric |
| | John Dausten | 45 | 417 | 154 | 141 | low | 1 Antimoni, 2 Solanaceae, 1 Alum, 1 Choleric |
| Hardarmor | ibn Yazid | 25 | 378 | 264 | 151 | high | 1 Manganes, 1 Aqua Regia, 2 Nikel, 3 Zinken, 4 Sanguine |
| | Brother Elias | 35 | 497 | 249 | 160 | mod | 1 Zincblende, 1 Aqua Regia, 3 Nikel, 2 Zinken, 3 Sanguine |
| | Leonard of M. | 45 | 615 | 225 | 167 | mod | 1 Solanaceae, 1 Aqua Regia, 3 Nikel, 2 Zinken, 1 Sanguine |
| Firewall | Jabir | 25 | 464 | 229 | 117 | mod | 1 Manganes, 1 Naphtha, 3 Nikel, 3 Phlegmatic, 3 Sanguine |
| | Maimonides | 35 | 610 | 203 | 122 | mod | 1 Naphtha, 1 Orpiment, 3 Brimstone, 3 Phlegmatic, 2 Sanguine |
| | Raimundus Lullus | 45 | 755 | 193 | 127 | mod | 1 Naphtha, 2 Antimoni, 1 Orpiment, 1 Phlegmatic, 1 Sanguine |
| Truesight | Arfa Ras | 25 | 230 | 177 | 105 | low | 1 Solanaceae, 3 Mondragora, 1 Phlegmatic, 1 Sanguine |
| | Rufinus of G. | 35 | 302 | 160 | 113 | low | 2 Mondragora, 1 Alum, 1 Camomile, 1 Phlegmatic, 2 Sanguine |
| | Leonard of M. | 45 | 374 | 144 | 120 | low | 1 Solanaceae, 1 Mondragora, 2 Camomile, 1 Phlegmatic |
| New-Wind | Sina | 25 | 287 | 297 (as printed) | 90 | low | 2 E. Black Bean, 1 Mondragora, 1 Choleric, 1 Sanguine |
| | Michael Scot | 35 | 377 | 178 | 99 | low | 2 Solanaceae, 1 Mondragora, 1 Camomile, 1 Choleric, 2 Sanguine |
| | John Rupescissa | 45 | 467 | 198 | 107 | low | 1 E. Black Bean, 1 Solanaceae, 1 Mondragora, 1 Camomile, 1 Choleric |
| Ironarm | Jabir | 25 | 386 | 347 | 110 | low | 1 Manganes, 2 E. Black Bean, 1 Alum, 3 Sanguine |
| | Rob. de Ketene | 35 | 507 | 322 | 115 | low | 2 E. Black Bean, 1 Alum, 1 Zinken, 1 Choleric, 2 Sanguine |
| | Hugh | 45 | 627 | 303 | 120 | low | 2 E. Black Bean, 1 Alum, 1 Nikel, 1 Sanguine |
| Quickmove | Hayyan | 25 | 218 | 205 | 101 | low | 1 E. Black Bean, 1 Solanaceae, 1 Camomile, 1 Phlegmatic, 1 Sanguine |
| | John Dausten | 35 | 286 | 184 | 108 | low | 1 E. Black Bean, 1 Mondragora, 1 Phlegmatic, 2 Sanguine |
| | Richard A. | 45 | 354 | 194 | 116 | low | 1 E. Black Bean, 1 Mondragora, 1 Camomile, 1 Phlegmatic |
| Essence of Grace | Galen | 25 | 228 | 173 | 81 | low | 1 Zincblende, 2 Gum, 3 Phlegmatic, 3 Sanguine |
| | Michael Scot | 35 | 299 | 143 | 90 | low | 1 Zincblende, 2 Camomile, 2 Phlegmatic, 3 Sanguine |
| | Avicenna | 45 | 371 | 131 | 98 | low | 1 Zincblende, 1 Gum, 1 Camomile, 1 Phlegmatic, 1 Sanguine |
| Transformation | (Mo) | 25 | 1150 | 661 | 195 | low | 3 Gold, 1 Manganes, 1 Orpiment, 1 Aqua Regia, 3 Brimstone |
| | Avicenna | 35 | 1510 | 472 | 200 | low | 3 Gold, 1 Antimoni, 1 Orpiment, 1 Aqua Regia, 2 Brimstone |
| | (NA) | 45 | 1869 | 315 | 210 | mod | 1 Gold, 1 Zincblende, 1 Orpiment, 1 Aqua Regia, 1 Brimstone |

*(Inventor names in brackets are the clue book's abbreviations where the full name was not legible.)*

**What each potion does** (effect by quality 25 / 35 / 45):

| Potion | Effect |
| --- | --- |
| Noxious Aroma | Hit: Agility, Perception and all skills at 50%. In the cloud: 75%. Lasts 6 / 9 / 12 s. |
| Eyeburn | Hit: cannot move or take new orders (still fights back), stats at 67%. In the cloud: 75%. Lasts 8 / 11 / 14 s. |
| Sunburst | Blinds everyone on the enemy side who is facing the burst (45° either side), as Eyeburn. Lasts 4 / 6 / 8 s. **The anti-dragon potion.** |
| Stone-Tar | A large slow zone lasting about 4 minutes. Movement through it at 50% / 37% / 25%. Gargoyles fly over it. |
| Fleadust | Skill loss of 5 × (vitals + limbs armour thickness): 10% in leather, 50% in plate. Lasts 25 / 40 / 60 s. **The Templar demon's weakness.** |
| Thunderbolt | A burst like a missile hitting everyone in it: 5–12 / 7–14 / 9–16 damage, penetration 6/3/1, 7/4/2 and 8/5/3 (direct hit / close / edge). Also damages armour quality. |
| Eater-Water | Acid against one target: 5–12 / 7–14 / 9–16 off both armour pieces, then the body once the vitals armour is destroyed. **Dissolves locks.** |
| Breath of Death | Gas cloud whose damage is set against Endurance, not armour: 5–12 / 7–14 / 9–16. |
| Arabian Fire | Always penetrates; full damage on a direct hit, a quarter in the burst: 5–10 / 7–12 / 9–14. Firewall and fire-protection saints count against it. |
| Deadly Blade | Edged or polearm weapon: +3 / +4 / +5 damage for a day. |
| Strongedge | Edged or polearm weapon: +3 / +4 / +5 penetration. |
| Greatpower | Impact, flail or missile-device weapon: +14 / +22 / +30 quality. |
| Trueflight | Thrown or bow skill: +20 / +30 / +40. |
| Hardarmor | Both armour pieces: thickness +1 / +2 / +2 and quality +19 / +22 / +31. The most popular equipment potion. |
| Firewall | Armour quality against flame: +50 / +70 / +90. |
| Truesight | Perception +9–15 / +16–22 / +22–29. |
| New-Wind | Endurance +6–11 / +8–13 / +10–15. |
| Ironarm | Strength +6–11 / +8–13 / +10–15. Strength is what keeps you alive. |
| Quickmove | Agility +6–11 / +8–13 / +10–15 (the clue book prints +10–11 for Q45). |
| Essence of Grace | Heals 50% / 70% / 90% of lost Strength, plus Endurance +9–14 / +15–21 / +22–29. |
| Black Cloud | Smoke screen with many uses in interactions. |
| Transformation | Purifies evil sites (chance = 2 × quality). Each successful batch also earns 1 florin. |

### 7.7 Saints (selected)

The format is `[minimum Virtue, DF range, base success %]`, from the clue book's table, which it says was taken from the game code. Of the ~135 saints, these are the ones you will use most. Healing saints heal permanently; everything else lasts about a day.

**Healing**

| Saint | Stats | Effect |
| --- | --- | --- |
| St. Clare | 33v, 30–70 DF, 20% | Heals 95% of Str and End. |
| St. Damian | 30v, 25–80, 40% | Heals 100% End and 30% Str. Also teaches St. Cosmas. |
| St. Cosmas | 15v, 15–75, 30% | Healing skill +40–79. Teaches St. Damian. |
| St. Luke | 17v, 20–99, 35% | Heals 50% End and 30% Str; Healing +20–39. |
| St. Nicolas of Tolentino | 31v, 25–60, 23% | Heals 50% End and 100% Str. |
| St. Margaret | 46v, 25–75, 45% | Heals 100% End and 50% Str; all attributes +3–6. |
| St. Lucy | 77v, 40–99, 65% | Heals 100% End and 100% Str. |
| St. Raphael | 75v, 40–60, 70% | Full heal; Healing +50–99. Also purifies. |
| St. Sabas the Goth | 64v, 25–99, 50% | Full heal. |
| St. Lazarus | 80v, 50–99, 60% | Heals 30% End and 100% Str. |
| St. Ita | 85v, 10–99, 70% | Heals 50% End and 100% Str. |

**Combat**

| Saint | Stats | Effect |
| --- | --- | --- |
| St. George | 23v, 40–99, 10% | Str +10–14; every weapon skill +25–49. |
| St. Patrick | 22v, 25–99, 15% | Str +12–19; edged, impact and polearm +15–29; +2 armour against flame. |
| St. Andrew the Tribune | 37v, 20–99, 15% | Most weapon skills +15–29. |
| St. Henry | 61v, 30–99, 75% | Int +8–23; every weapon skill +10–19. A reliable buff. |
| St. Michael | 72v, 25–99, 55% | Weapon in use +20. |
| St. Crispin | 28v, 25–99, 35% | Armour quality +10. |
| St. Polycarp | 19v, 10–75, 20% | **Whole party:** armour thickness +11 and quality +90 against flame. Vital for the Citadel. |
| St. Erasmus | 32v, 15–50, 40% | Armour becomes impenetrable to flame. |
| St. Jude | 15v, 20–90, 5% | Every attribute +4–8 and all skills up. |

**Getting out of trouble**

| Saint | Stats | Effect |
| --- | --- | --- |
| St. Gertrude of Nivelles | 26v, 35–99, 30% | In the countryside, moves the party at once to the outskirts of the nearest city. |
| St. Pantaleon | 56v, 25–99, 20% | Same move, plus healing and flame protection for the party. |
| St. Vitus | 48v, 40–99, 65% | Same move. |
| St. Finnian | 24v, 40–99, 35% | Party can cross impassable water for 24 hours. |
| St. Florian | 17v, 25–99, 35% | Same water crossing. |
| St. Julian the Hospitaler | 61v, 40–99, 75% | Same water crossing. |
| St. Milburga | 71v, 35–99, 70% | Water crossing; may fly the party over walls. |
| St. Raymond Penafort | 67v, 10–99, 50% | Water crossing; argues religious law in some encounters. |
| St. Christina the Astonishing | 54v, 50–99, 50% | May levitate the party away from trouble. |
| St. Lutgardis | 60v, 35–99, 50% | May fly the party over obstacles. |
| St. Dismas | 53v, 30–99, 45% | Prison escapes. |
| St. Felix of Nola | 37v, 25–99, 30% | Prison escapes. |
| St. Peter | 58v, 25–75, 55% | Prison escapes. |
| St. Bathildis | 21v, 15–60, 20% | Prison escapes, often at a large cost in money. |
| St. Reinold | 27v, 25–99, 45% | Scaling walls. |
| St. Drogo, St. Genevieve, St. Godfrey, St. Wilfrid, St. Willehad | various | Help prevent ambushes for seven days. |
| St. Cecilia | 41v, 25–99, 50% | Protects against suffocation (the dwarf's mist, the Citadel's lake of fire). An instrument adds local reputation. |

**Interactions and special uses**

| Saint | Stats | Effect |
| --- | --- | --- |
| St. Boniface | 25v, 10–90, 10% | Purifies evil sites. |
| St. Emydius | 31v, 20–99, 55% | Purifies evil sites; ruins the satanic baptism. |
| St. Gregory Thaumaturgus | 74v, 30–99, 80% | Miracles that solve desperate problems; beats the dwarf's mist; pit traps. |
| St. Hildegard | 13v, 25–99, 25% | Glimpses the future: reveals the next Sabbat at a Sabbat site. |
| St. John Nepomuk | 22v, 15–60, 30% | Forces people to tell the truth. |
| St. Martin of Tours, St. Hervé | — | Sense whether someone is good or evil. |
| St. Hubert, St. Aidan, St. Januarius, St. Perpetua, St. Tarachus | — | Avoid trouble with animals or in woodland encounters. |
| St. Edward the Confessor | **5v**, 20–99, 10% | Raises every party member with **Virtue below 20 to 20**, plus small buffs. The clue book does not say whether the Virtue gain is permanent. |
| St. Alexis | 28v, 10–99, 40% | If the party has under 12 pf, it receives 36–108 pf. |
| St. Agnes | 19v, 10–99, 25% | Chr +10–29 and local reputation +10–20. Needs a woman in the party. |
| St. Apollinarius | 78v, 20–50, 70% | At the Citadel's 6th gate (see §5.7). |
| St. Albert the Great | 39v, 25–99, 60% | Int +8–15; Alchemy +30–44. |
| St. Giles of Portugal | 64v, 15–99, 60% | Big Alchemy boost, but each prayer costs **1 Str and 1 Virtue permanently**. |
| St. Raymond Lull | 29v, 10–99, 35% | Int and Alchemy boost, but cuts Str and End to 9. |
| St. Paul the Simple | 70v, 20–80, 60% | Full heal, but halves Int for the day. |

### 7.8 Relics

Relics have no extraordinary powers in the game. Their uses:

- **Donate one to a cathedral** for +30 local reputation.
- **Destroy a satanic village altar** with one, with a chance equal to the party's best Virtue.
- **Cut prayer costs:** carrying a saint's relic can reduce the DF cost of praying to that saint (Christ and Mary relics help with any saint), and a sufficiently virtuous bearer may get small temporary boosts.
- **Fight with some of them:** since version 6, some relics can be armed as weapons.

Known relics: the Thorn of the Crown, St. Mary's Tears, St. Arnulf's Greatsword, St. Catherine's Pain (a poniard), St. Olaf's Battleaxe, St. George's Greatsword, St. Dunstan's Hammer, Spar of St. Erasmus (a club), Spear of Longinus, Staff of St. Patrick (a quarterstaff), St. Hubert's Bow, St. Edward's Ring, St. Emydius' Finger, St. Gabriel's Horn, St. Ita's Needle, St. Kessog's Medallion, St. Odo's Testament, St. Odilia's Oil, St. Raphael's Water, St. Swithbert's Foot, St. Willehad's Shoe, St. Thalelaeus' Spoon.

### 7.9 Enemies: immunities and notes

| Enemy | Notes |
| --- | --- |
| Thugs, brigands, bandits, guards | Weak at low grades; the higher grades need respect. Guards' spears give way to swords at the higher grades. |
| Mercenaries, sergeants, archers | High melee skill; sergeant types carry bows with 6–12 arrows. |
| Raubritter, knights, city lords | Very dangerous in melee. Soften them with potions and missiles, then outnumber them. |
| Alchemists, kobold king | Throw a powerful potion and pre-boost their followers. |
| Evil monks and friars | Saint (or satanic) buffs; their only battle potion is Sunburst. |
| Witches and high witches | Buff their minions. High witches carry Noxious Aroma, Fleadust and Stone-Tar, and the strongest add Eater-Water and Breath of Death. |
| Templars, the Preceptor | Formidable fighters. The Preceptor's weapon is quality 45 in your hands. |
| Bears | High penetration but poorly armoured. Have the one under attack Parry while friends go Berserk on it. |
| Kobolds | Hard to hit with missiles, easy in melee. Their picks penetrate well. |
| **Skeletons** | Hard missile targets. **Immune to Noxious Aroma, Eyeburn, Fleadust and Breath of Death.** |
| **Gnomes (rock elementals)** | Light missiles bounce off. **Immune to Noxious Aroma, Eyeburn, Fleadust, Arabian Fire and Breath of Death.** Use high-quality weapons and Strength bonuses. |
| **Vulcans (fire elementals)** | Up to three accurate fireballs that destroy armour. **Immune to Sunburst and Arabian Fire.** Bring many healing potions. |
| **Gargoyles** | **Immune to Stone-Tar** (they fly over it). |
| **Hell-hounds** | **Immune to Noxious Aroma and Arabian Fire.** |
| **Demons, demon princes** | **Immune to Arabian Fire.** Their magic acts like Eyeburn, Sunburst or Thunderbolt. Saints can weaken them before battle. |
| Demon locusts | Dangerous at range, weak up close. Once killed they heal like Essence of Grace. |
| Wild Hunter | Needs high-quality weapons and huge damage, and is never truly destroyed. |
| **Dragons** | **Immune to Arabian Fire and Breath of Death.** Use Thunderbolt and a stream of Sunbursts. |

---

## 8. Tips & strategy

- **Keep a notebook.** There is no quest log. Note who gave each quest and where; which monastery or university teaches which saint; which market sells which component; and the quality of the guilds in each city. All of these are randomised per game.
- **Build for the long game.** Attributes hardly ever rise in play, so don't trade away Strength and Endurance for a few starting skill points. Do give the alchemist strong Alchemy and Intelligence from the start.
- **Rest smart.** Healing speed comes from the best Healer in the party. Camping outside a city is cheaper than an inn. Don't overstay 30 days at one inn.
- **Pause constantly in battle.** Concentrate fire on one enemy at a time, get several of your fighters onto one foe, and don't let three enemies gang up on one of yours.
- **Penetration first.** A heavy, penetrating weapon beats a fast weapon that can't get through armour. Against plate, use Vulnerable attacks, Strongedge or Deadly Blade, or armour-wrecking Thunderbolts.
- **Watch your weight.** Over 50% of Str + End starts cutting Agility; over 100% adds a +120 speed penalty. Before climbing, swimming or sneaking, take off heavy items.
- **Use potions before fights.** Hardarmor plus Ironarm plus New-Wind on everyone turns a hard battle into an easy one. Spread the potion stock across characters so one fallen character doesn't take it all out of reach.
- **Save DF for interactions.** In mines, the Sabbat, the monastery and the Citadel, a saint chosen from the interaction menu often solves what no potion can.
- **Shields matter more against missiles.** A large shield cuts enemy missile accuracy far more than it helps in melee.
- **Captured gear loses 10 quality.** Weapons stripped from enemies are worse than they looked on them.
- **Don't wander as a weak party.** Early on, stick to cities, safe roads and river boats.
- **Approach odd villages carefully.** A priest with strange penances means a Satanist village.
- **Pick fights you can win.** Mountain-lake quests with vulcans, dwarf caves and the 3rd gate of the Citadel are the classic party-killers.

---

## 9. Cheats & exploits (no trainer needed)

Tags: **[Verified]** means two independent sources, or this repo's own reverse-engineering. **[Reported]** means one source only. "Clue book" is the official MicroProse *Darklands Clue Book* (1992), written for version 6 (483.06). Where a point was version-specific, it is flagged against 483.07.

### 9.1 Built-in cheat codes, debug modes and launch switches

**No cheat codes, cheat keys or developer menus are known for any version.** Cheatbook's Darklands page and its copies list only gameplay tips. The manual and clue book mention no hidden keys; the only command-line switch documented anywhere is `/Q` below. The repo's teardown found no player-reachable debug menu. What does exist:

| Feature | How | What it does | Tag |
| --- | --- | --- | --- |
| **`MEM.LOG` party-power rating** | Open `MEM.LOG` in the game folder with any text editor after playing. It restarts each time you start or load a game. | It is a bug-hunting log. Its sixth column (`pwr`) rates the party's overall power from 1 to 9, counting attributes, skills, equipment and knowledge. The clue book says a party isn't "maxed out" until it shows 9 consistently. A 10 is theoretically possible but was never confirmed. The `evnts` and interaction-name columns also show what the game just processed. | [Reported] (clue book, *Final Notes*) |
| **Version banner** | Press **Pause** while the grey box shows at start-up. | Freezes the banner so you can read the version (for example 483.07). | [Reported] (clue book) |
| **Basic-difficulty help** | Set Difficulty to Basic and hold **Shift** on an interaction option. | Shows the **exact success chance** of each option. Standard gives only a comment; Expert gives nothing. Advancement and Fame rewards are lower while Basic is in effect, and the game remembers the easiest level used over the last stretch of days or weeks, so it is not a free peek. | [Verified] (manual + clue book) |
| **`TAC.TXT` battle dump** | Present in the game folder. | A debug dump of the current tactical battle's parameters: random seed, enemy activation spots, reinforcements. It is interesting but gives no in-game advantage. | [Verified] (this repo's RE notes) |
| **`DARKLAND /Q`** launch switch | Start the game with `DARKLAND /Q` instead of `DARKLAND`. | Turns off **all** animations — the opening sequence and the later victory and defeat animations. It was meant for hard-disk controllers that choke on the animations. To skip only the opening, start normally and tap **Space** at once. | [Reported] (original `README.TXT`, 1 Aug 1992, which cites the technical supplement) |

### 9.2 Gameplay exploits and bugs

**Money**

- **Run an alchemy business.** Almost every formula's typical sale price is well above its typical ingredient cost (see §7.6). The clue book's own sample party funds itself this way: buy components by day, mix while healing, sell, repeat. A CRPG Addict commenter says a high-level alchemist with the right formulas can "manufacture all the money you need in a few days in the inn", and that reloading a new game until the right ingredient sellers appear speeds it up. Transformation sells for the most, but its magic numbers of 195–210 put it out of reach of most alchemists (clue book). Ingredient sources and formula offers are random per game. **[Verified]** (clue book + CRPG Addict comment)
- **Transformation pays twice.** Every successful Transformation batch also adds **1 florin** to the purse, on top of the potions it makes. **[Reported]** (clue book)
- **Sell your starting potions.** The initial party gets one free potion per formula known, which the clue book suggests selling as working capital. A creation tip: an alchemist who leaves creation knowing many formulas arrives with more of them to sell. **[Reported]** (clue book)
- **Stack robber-knight sponsors.** The same Raubritter can be sponsored by several merchants, traders, pharmacists, banks and the Hanse. Each pays and gives Fame separately, so collect every sponsor in the area before you kill him. The clue book's sample party earned over 50 florins from one robber-knight this way. **[Reported]** (clue book)
- **Borrow the Hanseatic knight.** If the Hanse offers a knight for a robber-knight job, take him: he costs nothing. The clue book notes "less than upstanding parties" go from city to city collecting this knight to help with *other* quests first. He may help, leave, or even stay after the robber-knight is dead. **[Reported]** (clue book)
- **Trade by city size.** Big cities have cheaper equipment and stock rarer items. Buy common goods (ingredients, arrows, quarrels) and sell rare ones in large cities; do the opposite at caravans, village smithies and other rural traders. **[Verified]** (clue book's city notes + Cheatbook)
- **Sell during holidays.** Once a year, for a week or two, a city's prices jump. Sell then, and camp outside the walls instead of paying for an inn. **[Reported]** (clue book)
- **Restock merchants at night.** If a merchant lacks an item, raise your local reputation and come back at night, when the stock may differ. The clothmakers' guild sells only at night. **[Reported]** (Cheatbook)
- **Quick-sell with a zero-value item.** Keep something worthless, such as thugs' clothing or a boar tusk, in the inventory as a divider. Hold the sell key to sell everything on the sale side of it in one go. **[Reported]** (Cheatbook)

**Healing and Virtue**

- **Free healing at inns.** At an inn, *catch up on local news and rumours* reportedly restores Endurance fully, for free and in less time than resting. It does not restore Strength, and not at the political centre. **[Reported]** (Cheatbook)
- **Free rest in villages.** The 8-hour rest option in a village reportedly costs nothing and restores Strength every 8 hours instead of every 24. That triples recovery when your Healing is low. **[Reported]** (Cheatbook)
- **Buy Virtue with donations.** Large church offerings restore DF and can raise Virtue and local reputation (clue book), so a rich party can buy Virtue it would otherwise spend months earning. Cheatbook gives a recipe: with at least 6,010 pf and Religion 30+, donate at a well-known church. Each donation is 10% of your money and gives each character +1 to 3 Virtue, scaling with Religion/30. **[Verified]** for the mechanism (clue book + Cheatbook); **[Reported]** for the exact figures (Cheatbook).
- **St. Edward the Confessor as a Virtue floor.** He needs only 5 Virtue and raises every party member below Virtue 20 to 20. That opens saints that need 20 Virtue for low-Virtue characters. The clue book does not say whether the raise is permanent. **[Reported]** (clue book)
- **St. Alexis as emergency money.** With under 12 pf in the purse, a successful prayer grants 36–108 pf. **[Reported]** (clue book)

**Strength**

- **Schrat fruit.** Befriending a schrat being chased by the Wild Hunt gives fruit that **permanently** raises Strength. A CRPG Addict commenter puts it at +4 per encounter. **[Verified]** (clue book + CRPG Addict comment)
- **Repeat it by reloading.** A GOG player reports saving and reloading mid-encounter to take the schrat's Strength gain repeatedly (see the next entry). **[Reported]** (GOG forum, tiny28)

**Save-and-reload loops**

- **Re-run multi-stage events.** A save made partway through a multi-stage event records the event, not your progress through it. Help a caravan beat robbers, loot the bodies, save on the merchants' thank-you screen, then load: you are back before the fight, with the loot and gifts still in your packs. Repeat for more of both. Other players say the same works for other multi-stage events, such as retrying failed persuasion with rogue alchemists and wandering bishops. One said he did this on the GOG release, which is 483.07. **[Verified]** for the mechanism: MicroProse's own release notes say a game saved anywhere other than an inn, a countryside camp or the travel map can hold "a mixture of present and past situations" (original `README.TXT`, Aug 1992) — which is exactly this behaviour; **[Reported]** for the caravan loop itself (GOG forum thread "An exploit with caravans", 2011–2014).
- **Save-scum university lessons.** University tuition gains are random. Save before a paid week of study and reload if the gain is poor; one player got +4 Alchemy in a week this way on version 7. University staff also forget a rebuff after a week or a month, so being turned away isn't final. **[Reported]** (GOG forum, malthaussen; the clue book confirms the forgetful staff)

**Combat**

- **Missile "rapid fire".** Order everyone to shoot, unpause, and pause again while they are raising their bows or guns. Then give each of them *Flee* (`f`) with no target and unpause. They swing their melee weapon at empty air and fire the missile weapon on every other swing. The poster tested it with bows and handguns, not the arbalest. **[Reported]** (GOG forum, tiny28, 2014)
- **Sunburst stun-lock on dragons.** Dragons, including the Hell Dragon at the Citadel's 7th gate, cannot attack while Sunburst-blinded, so one character throwing Sunbursts non-stop shuts them down. **[Reported]** (clue book answer #29; it is the clue book's own advice)
- **Fleadust against the Templar demon.** It is the demon's one weakness; other potions do nothing. **[Reported]** (clue book answer #35)
- **Avoid Arabian Fire and Breath of Death.** They are reportedly much weaker than Thunderbolt despite the manual's claims. They are also useless against dragons, demons, gnomes, hell-hounds and vulcans (several are immune, see §7.9). **[Reported]** (Cheatbook; the immunities are from the clue book)
- **Jump the city gate.** Fighting your way past the gate guards gets you into or out of a city without paying the gate fee or the fine for sneaking at night. The cost is that the city becomes hard to enter again afterwards. **[Reported]** (CRPG Addict)

**Quest shortcuts**

- **Buy the dwarf king off.** Instead of beating him, hand him his own treasure (from the mine's treasure path) or **15 different potions** in exchange for the mine. **[Reported]** (clue book)
- **Pay off Famine.** At the Citadel's 5th gate, offering money and goods costs no lives. A party of one or two loses nothing even if it offers a life. **[Reported]** (clue book answer #45)
- **Cheapest way through the 6th gate.** Praying to St. Apollinarius, St. Genevieve or St. Godfrey and accepting the blood loss costs only 5 points of permanent Strength per character. **[Verified]** (clue book + CRPG Addict comment)

**Version notes and bugs**

- **Fixed in 483.07, don't rely on them:**
  - In version 6, the Fibonacci puzzle-door (puzzle 26) wrongly accepted 123; later versions require 89.
  - In version 6, Stone-Tar sometimes failed to get you out of mine pit traps; the clue book calls this a v6 bug.

  **[Reported]** (clue book)
- **Item-loss bugs still in 483.07.** Avoid these:
  - storing more than 255 items with an innkeeper can lose some or all of them;
  - more than 64 item *types* on one character makes items silently vanish;
  - carrying more than 255 items triggers the "neon hair" graphics bug;
  - one player says pushing an attribute past 99 misbehaves (details not given).

  **[Reported]** (GOG forum thread on historical bugs, several posters)

### 9.3 Save and file tricks

- **Save often, almost anywhere.** **Alt+S** saves at any time except the moments when saving is blocked (*Save game* appears greyed out). Save before any big set-piece: a robber-knight's castle, a mine, the Sabbat, the monastery, the Citadel. Combined with the multi-stage-event behaviour in §9.2, saving partway through events is the main way to save-scum. **[Verified]** (manual + GOG forum)
- **Know which saves are "clean".** The original release notes say only three places give a fully consistent save — **staying at a city inn, camping in the countryside, and the travel map** — and that a save made anywhere else may mix present and past state (still playable). Keep a rolling set of clean saves alongside any mid-event ones. Version **483.07** added saving "at certain times on certain battlefields"; its own `README.TXT` with the details was not found. **[Reported]** (original `README.TXT`, Aug 1992; the 483.07 update notes)
- **Prefer a fresh start on 483.07.** The 483.07 update notes warn that saves from older versions keep any small problems already stored in them, and recommend starting a new game "for the cleanest possible operation". **[Reported]** (483.07 update notes)
- **Re-roll the world.** *Create a New World* or *Quickstart* reshuffles secret locations, which saints each monastery knows, ingredient sources and formula offers. If a game's ingredient sources are poor, starting a new world is the fix the CRPG Addict commenter used. **[Reported]** (manual + CRPG Addict comment)
- **Re-roll random parts of a character.** Creation is deterministic apart from the formulas and saints a character learns and a little starting money (clue book). If you didn't get the formula or saint you wanted, *Kill the character* (the manual's delete option for failed experiments) and build them again. **[Reported]** (inference from the clue book and manual; no player report found)
- **Stop at three terms.** Take three occupations and begin adventuring at age 30 to avoid every creation aging penalty. A fourth term costs one point each of End, Str and Agl, which can be worth it for a career unlock (see §2.2). **[Reported]** (clue book)
- **Retire and come back.** Retiring at an inn shows your Fame and writes a save game; loading that save brings the party back. The manual asks you not to delete it. **[Reported]** (manual)
- **Stash gear before a character retires.** Individual characters can retire at a city inn and be invited back later, but anyone who joins a party — old friend or newcomer — arrives with **no equipment**, only their knowledge. Leave their gear in that inn's storage first (mind the 255-item limit, §9.2). **[Reported]** (original `README.TXT`)
- **Missing companions.** A character shown with "?" marks has an uncertain fate: dead, held prisoner in a nearby city, or waiting at a nearby inn. To free a prisoner, break into the city hall dungeons; if it comes to a fight you must kill **all** the guards. **[Reported]** (original `README.TXT`)
- **Back up the `SAVES` folder.** Copy it to keep characters and worlds safe. **Never delete `SAVES\DEFAULT`**: it is the character-creation template, and new games cannot be created without it. **[Verified]** (this repo's RE notes, citing the game's README). Because `DARKLAND.EXE` is compressed with PKLITE and uses a DOS extender (DOS/16M) that relocates state dynamically into extended memory, live memory addresses shift every run; saved games in `SAVES\` are unencrypted binary files and are the only persistent representation.
- **Difficulty.** Expert gives the biggest Fame and improvement rewards. Dropping to an easier level, even briefly, cuts rewards for a while (§4.3). **[Verified]** (manual + clue book Fame tables)
- **DOSBox speed.** Battles can be paused at any moment (Space, or Alt+P), so emulator speed tricks matter less here than in most real-time games. If the game runs too fast or too slow, DOSBox's own cycle hotkeys (**Ctrl+F11** slower, **Ctrl+F12** faster) adjust the emulated CPU speed, which this repo's Legend of Faerghail trainer also relies on. **[Reported]** (repo `AGENTS.md`, general DOSBox behaviour)
- **Copy protection.** Neither the manual nor the clue book describes any copy-protection check, so there is no answer key to give. **[Verified]** (manual and clue book contain no copy-protection lookup)

For direct memory/save editing, see the [Darklands trainer](../DarklandsTrainer/README.md).

---

## 10. Sources

**Confidence legend:** **[Verified]** means two independent sources, or this repo's own reverse-engineering and binary evidence. **[Reported]** means one source only. Outside section 9, hard numbers come from the clue book unless stated otherwise.

**Primary (official):**
- *Darklands* manual, MicroProse 1992: controls, creation, staying-here options, alchemy and prayer rules, reputation, aging, retirement. Scan at <https://www.mocagh.org/miscgame/darklands-manual.pdf>.
- *Darklands Clue Book*, MicroProse 1992 (ISBN 1-55884-251-9): character-creation charts, city notes, combat formulas, enemy data, the full formula table, the saint table "based on the game's programming", quest solutions, the puzzle answers, version history and `MEM.LOG`. Scan at <https://mocagh.org/miscgame/darklands-hintbook.pdf>. The OCR text of both scans has errors; numbers that were illegible were left out rather than guessed. The weapon and armour tables in §7.4 (clue book pp. 34–38) were read in the second pass from the scan's **page images**, which are clean, rather than from its OCR text.
- Original `README.TXT`, "Darklands Notes — August 1st, 1992" (memory and disk needs, `DARKLAND /Q`, the three clean save locations, `SAVES\DEFAULT`, portals, uncertain fates and prisoners, retirement, no Hall of Fame): copy on the *Classic Fond 01* CD at discmaster — <https://discmaster.textfiles.com/view/4318/ClassicFond01.iso/role-pla/darkland.zip/README.TXT>.
- MicroProse update notes for **483.06** (save-list scrolling, loading from inside the game) and **483.07** (battlefield saves, "hundreds of subtle differences", memory fixes, 176K EMS, how to read the version number): <https://discmaster.textfiles.com/view/12578/CdPlayer94-01.iso/patches/darkland/readme> and <https://discmaster.textfiles.com/view/31345/Chip-Special_Strategische-Simulationen.bin/patches/darkland/readme>.

**This repository:**
- `DarklandsTrainer/docs/ReverseEngineering.md`: target version 483.07 (`README.TXT` dated 26 Feb 1993), the attribute, skill, career, Fame and currency tables read from `DARKLAND.EXE`, `SAVES\DEFAULT` as the creation template, `TAC.TXT`, and memory requirements.
- `DarklandsTrainer/src/DarklandsTrainer/Game/*.cs`: the attribute, skill and Fame tables.
- `DarklandsTrainer/docs/StrategyGuide.md` and the generated `cluebooks/Darklands-cluebook.html`: cross-checked, with the errors listed below.

**Web:**
- GOG forum, "An exploit with caravans" (2011–2014): <https://gog.com/forum/darklands/an_exploit_with_caravans>
- GOG forum, "Missile device rapid fire" (2014–2016): <https://gog.com/forum/darklands/missile_device_rapid_fire>
- GOG forum, "I must know, are any historical bugs fixed" (the GOG build is 483.07; remaining bugs): <https://gog.com/forum/darklands/i_must_know_are_any_historical_bugs_fixed>
- GOG forum, "Questions about getting started in alchemy and religion" (university save-scum, randomised formulas): <https://gog.com/forum/darklands/questions_about_getting_started_in_alchemy_and_religion>
- Cheatbook-DataBase, Darklands (tips; cyberly.org carries a copy, so it is not counted separately): <https://www.cheatbook.de/files/darklands.htm>
- The CRPG Addict, "Darklands: Summary and Rating" (2019) and its reader comments: <https://crpgaddict.blogspot.com/2019/07/darklands-summary-and-rating.html>

**Errors found in this repo's earlier material (corrected here):**
- *StrategyGuide.md* says "up to 5 characters". The manual limits the party to **one to four**; the screen has five character boxes.
- *StrategyGuide.md* says camp with "C". Camp is **F8** (Party menu).
- *StrategyGuide.md* advises starting adventuring at 30–35. The clue book says that **any** term begun at 30 or later costs attributes, so stop at three terms (age 30) to avoid penalties.
- *StrategyGuide.md*'s Alt+0, Alt+D, Alt+M and Alt+F shortcuts are not in the manual. Only Alt+S, Alt+L, Alt+C, Alt+P and Alt+Q are.
- *StrategyGuide.md* says "Battlefield save rules are in effect" on big maps. The 483.07 update notes do confirm that version 7 added saving "at certain times on certain battlefields", but the version-7 `README.TXT` that gives the rules was not found, so the details are still left out.
- The trainer's `AttributeBook` and the generated cluebook describe Divine Favor as **party-wide**. The manual shows it **per character** in each character box.
- `GameFacts`/`ReverseEngineering.md` call the pfennig **copper**. The manual calls it **silver** (the 1 fl = 20 gr = 240 pf ratios are right).
- `ReverseEngineering.md` lists seven canonical hours. The manual has **eight**; Lauds (3 am) is missing.
- The generated cluebook's "Begin around Nuremberg" is wrong: the party starts **in a city chosen by the game**.
- The generated cluebook's ten regional maps are invented and are not used here (see §6.1).

**Could not verify:**
- The exact `README.TXT` notes for 483.07 (only the update disk's summary and the original August 1992 `README.TXT` were found).
- Whether St. Edward's Virtue raise is permanent.
- Whether the in-game weapon and armour figures in 483.07 still match the clue book's version-6 tables (§7.4).
- Per-city guild qualities, universities and cathedrals (same reason).
- The suggested "Hammer of Thor" exploit. No item, saint or potion by that name appears in the manual, the clue book or the repo's string tables. The nearest match is the relic **St. Dunstan's Hammer**, which has no special powers.
