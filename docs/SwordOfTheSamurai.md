# Sword of the Samurai — Clue Book & Strategy Guide

*MPS Labs / MicroProse, 1989 · Covers: the IBM PC DOS game (Microsoft C, EXEPACK-compressed modules `SU`, `START`, `RP`, `DUEL`, `MELEE`, `BATTLE` run by the `OLD.COM` loader) as sold today on GOG and Steam with DOSBox*

> **Spoiler levels.** Sections 1–4 are spoiler-light. Section 5 explains how the end-game "Verdict of History" is scored.

## Contents

1. [The game at a glance](#1-the-game-at-a-glance)
2. [Getting started](#2-getting-started)
3. [Controls](#3-controls)
4. [How the game works](#4-how-the-game-works)
5. [Campaign guide: from samurai to Shōgun](#5-campaign-guide-from-samurai-to-shōgun)
6. [Maps](#6-maps)
7. [Reference](#7-reference)
8. [Tips & strategy](#8-tips--strategy)
9. [Cheats & exploits (no trainer needed)](#9-cheats--exploits-no-trainer-needed)
10. [Sources](#10-sources)

**Where facts come from.** (a) This repository's reverse engineering of the GOG build — the loader, the save format and the end-game scoring routine were decompiled, and the save format was checked against live memory — marked *(code)*; (b) text strings in the unpacked `START.EXE` and `RP.EXE` — marked *(strings)*; (c) the MicroProse **manual** and the IBM **technical supplement** (scans on archive.org, found in the second research pass) — marked *(manual)* and *(tech. supplement)*; and (d) Wikipedia, the GOG store page and a TASVideos submission.

---

## 1. The game at a glance

Japan, the Age of Warring States. You are a young samurai of a minor clan. You serve a daimyō, compete with **three rival samurai** for his favour and the succession, rise from retainer to **hatamoto** (lieutenant) to **daimyō** of your clan, and finally fight to unify Japan's **48 provinces** and **declare yourself Shōgun** *(Wikipedia; GOG; strings)*.

- **Kind of game:** strategy and role-play — politics, family, honour — with four kinds of action sequence: **duels** (one-on-one swordfights), **melees** (small-unit sword fights in castles, villages and rice paddies, including stealth missions), and **battles** (real-time field battles with infantry, cavalry and muskets) *(GOG; code: the separate `DUEL`, `MELEE` and `BATTLE` modules)*.
- **Death is permanent** — but if you have an heir, you can continue as him *(Wikipedia)*.
- **Win condition:** become Shōgun. Your rule is then judged by the **"Verdict of History"**, from a "13-Day" to a "300-Year Shogunate" — §5.4 explains exactly how it is scored *(code)*.

### Version notes

- The 2015 Tommo/Retroism digital re-release (GOG and Steam, Windows/macOS/Linux) runs the DOS game in DOSBox and includes the **manual, a map and a technical supplement** as extras *(GOG; Wikipedia)*.
- Several of the game's systems — the economy, much of the text, honour bookkeeping — live in data/overlay files loaded at run time, which is why some numbers in this guide are described rather than given *(code)*.

### Running it today

Start it from the GOG/Steam launcher. At start-up the game checks for sound hardware (*"No Roland MT-32 MIDI board found / No AdLib sound board found"*) and offers joystick calibration *(strings)*.

**Copy protection:** when you begin, the game asks you to *"prove your worthiness"* by choosing **the crest of a named clan** — *"You have chosen wisely"* or *"…foolishly"* *(strings)*. The crests are printed on the **right-hand pages of the manual, in alphabetical order of clan** — for the Takahashi crest, look near the back. Choose wrongly and you can play only the practice duel, melee and battle encounters, or a **shortened** new game *(tech. supplement)*. (The original game also refused to save, or record to the Scroll of Honour, when the original disk was in the drive — *"Original disk in drive. Save/Restore unavailable."* — because it expected you to play from a backup copy; this does not affect the digital release.)

---

## 2. Getting started

### Opening menu *(strings)*

| Option | What it is |
| --- | --- |
| **New Game** | Create a samurai |
| **Restore Saved Game** | Load a story from `talltale.dat` |
| **Scroll of Honor** | The seven greatest Shogunates so far |
| **Career Choices** — practice encounters | **Duel:** *Kenjutsu Training*; *Miyamoto Musashi vs Sasaki Kojiro*. **Melee:** *Outpost of Ishiyama Hongan-ji*; *Bodyguard vs the Gamblers*. **Battle:** *Skirmish Engagement*; *First Battle of Kawanakajima* |

**Practise every action type first.** The six practice encounters cost nothing and are exactly the duels, melees and battles the campaign will throw at you.

### Creating your samurai *(strings)*

1. **Name** — *"Samurai warrior, please announce the name by which you wish to be known."*
2. **Difficulty level:**

| Level | For |
| --- | --- |
| **Tanto** (dagger) | beginning players |
| **Wakizashi** (short sword) | intermediate players — "more dangerous" |
| **Katana** (long sword) | experienced players only |
| **No-Dachi** (great sword) | master players who want the maximum challenge |

The manual says the longer the blade, the harder the game "and the greater the rewards for success" *(manual)* — but see §5.4: the decompiled end-game score has no difficulty term.

3. **Province and clan** — you start in one of the provinces as a samurai of its clan (§7.1).
4. **Family Advantage** — one of **Swordsmanship**, **Generalship**, **Honor** or **Land**.
5. The crest question (copy protection, above).

**Which advantage?** Honour and army size matter most for your rank *(Wikipedia)*, and land feeds your income and troops *(code: money and troop numbers are derived from your honour, leadership and land)*. Swordsmanship makes the many duels easier; Generalship makes battles easier. A new player who struggles with the duels should take **Swordsmanship**; one comfortable in the action should take **Honor** or **Land**.

### The first hour

Start on **Tanto**. Look after your lord's interests — take the *bold deeds* he offers (§4.4), keep your honour clean, and **marry and have a son early**: an heir lets you continue if you die, and an adult heir is worth a large bonus at the very end (§5.4).

---

## 3. Controls

The game's prompts refer to the **"Selector"** — the fire/select button — e.g. *"Make choice, press Selector"*, *"Press Selector or F1"* *(strings)*. It supports keyboard and joystick (with a three-step calibration: centre, upper-left, lower-right) *(strings)*. MicroProse recommended keyboard **and** joystick together, but everything can be done from the keyboard. Title and credit screens can be skipped with `Enter`, `Space` or joystick button 1 *(tech. supplement)*.

Sound and graphics are set at start-up (*"Music and sound effects enabled / Only sound effects enabled / Silence selected"*) *(strings)*.

The tables below are from the IBM technical supplement *(tech. supplement)*. **"Selector"** is `Enter` or joystick button 1.

### Role-playing (the scrolls and maps)

| Action | Keyboard | Joystick |
| --- | --- | --- |
| Move the cursor | Cursor keys | Stick |
| Select | `Enter` | Button 1 |
| Status Scroll (on/off) | `F1` | — |
| A person's own Status Scroll | From the Status Scroll, move to the portrait and press Selector (again to go back) | |
| Strategic Map (on/off) | `F2` | — |
| Summary Scroll (on/off) | `F3` | — |
| Back to role-playing from a scroll or map | `Esc` | — |
| **Save game** | `Alt`+`S` (Home Option Scroll only) | — |
| **Restore game** | `Alt`+`R` (Home Option Scroll only; abandons the current game) | — |
| Pictures: all / some | `Alt`+`Z` | — |
| Sound: all / effects only / none | `Alt`+`V` | — |
| Re-initialise the joystick | `Alt`+`J` | — |
| Quit to DOS (loses the current game) | `Alt`+`Q` | — |

The supplement's playing tip: check the Status and Summary scrolls often — tracking your rivals is the key to the game — but your spies are not always right, so the Summary can mislead.

### Melee (castles, villages, paddies)

| Action | Keyboard | Joystick |
| --- | --- | --- |
| Move | Cursor keys | Stick |
| Sword attack (enemy close) / bow attack (enemy distant) | `Enter` | Button 1 |
| Pick up / put down (a hostage or object) | `Enter` at the object | Button 1 |
| Pause | `Space` | — |
| Sound level | `Alt`+`V` | — |
| Quit to DOS | `Alt`+`Q` | — |

- **Open a door:** push against it for a second. **Stairs:** walk along them and push against the end for a second.
- **Retreat:** in a village or paddy, walk against the edge of the area; in a castle, push against the outer door at the bottom of the lowest level.
- **Hostages:** stand where the hostage lies and press Selector to pick him or her up; press again to put them down before you fight.
- **Wounds:** one wound slows your movement and attacks badly; a **second wound and you fall** and the melee ends.

### Duel

| Action | Keyboard | Joystick |
| --- | --- | --- |
| Move | Cursor keys only | Stick only |
| Swing the sword | Cursor keys + `Enter` held | Stick + button 1 |
| Parry | Cursor keys + `Backspace` held | Stick + button 2 |
| Pause | `Space` | — |
| Sound level / quit to DOS | `Alt`+`V` / `Alt`+`Q` | — |

The cuts (hold the swing button and move the controller):

| Cut | How | Can it be parried? |
| --- | --- | --- |
| **Overhead cut** | Back to raise the sword, then forward to swing down — left, right or centre depending on where you push | Yes |
| **Slash across** | To one side to hold the sword out, then across to the other side | Yes |
| **Over-the-shoulder cut** | Back to raise the sword, further back until it stops, then forward | **No** |

A duellist **falls at the fourth wound**; your wound indicator is top left, your opponent's top right. To retreat, back off the bottom of the duel area.

### Battle

At the start you see your units at the bottom of the field and the name of their formation; cycle formations with **up/down**, mirror one with **left/right**, and press **`Enter`** (button 1) to choose it and start the battle. When you are attacking, white lines show the routes your units will take unless you re-order them; defending formations have no lines.

| Order (keyboard — the designer's recommended method) | Key |
| --- | --- |
| Choose a unit | Its number key |
| Direct it | Cursor keys (the war-fan cursor drags a line to the destination; the keypad is recommended) |
| Turn and march | `+` |
| March without turning | `-` |
| Turn without marching | `*` |
| Stop in place | The unit's number key again |
| Retreat from the battle | `R` |
| Pause | `Space` |
| Sound level / quit to DOS | `Alt`+`V` / `Alt`+`Q` |

With a joystick: move the war fan to a unit and hold **button 1** (turn and march) or **button 2** (march without turning), drag the line to the destination and release.

Unit types: **infantry** (up to eight spearman symbols; must touch the enemy with its front edge), **archers** (up to four; shoot at range, weak up close, and withdraw in open order when threatened), **cavalry** (up to four; faster and stronger than infantry, front-edge contact), **musketeers** (up to four; shorter range than archers but more damage close in, and better in melee). A unit that takes too much damage **routs**; a routed unit that leaves the field is out of that battle, but one that stops and re-forms can be ordered back in. **The side with the last units on the field wins.**

---

## 4. How the game works

### 4.1 Your attributes *(code; Wikipedia)*

Every samurai has a set of attributes on a **0–128 scale**: personal **swordsmanship**, **generalship**, **honour**, **land**, and the derived **army size** and income. Money and troop numbers are **not stored as raw numbers**: the game derives them from leadership, honour and land (troops ≈ leadership × honour ÷ 128), so raising those raises your army and wealth. The game describes each value in words — *very little · little · barely adequate · satisfactory · commendable · extreme · unsurpassed* *(strings)*.

### 4.2 Age *(code; strings)*

Characters age through **Child · Youth · Young Adult · Mature Adult · Old · Aged**. Age matters because your rivals and your heir age too, and the final score cares whether your heir is a child or an adult (§5.4).

### 4.3 Family *(strings; Wikipedia)*

You can court the daughter of another samurai (*"Courting the daughter of …"*, with her family's honour counted — *BridesHonor*) and name your son (*"You call your son …"*). Your family can be kidnapped and rescued. Establish a family early: with an heir, death or retirement passes the game to him.

From the manual *(manual)*:

- **Two ways to a bride.** A **matchmaker** sometimes announces a marriageable samurai woman at the lord's castle — go there to meet her; if rivals compete, the matchmaker picks on **land holdings and honour**. Or ask a fellow samurai for his daughter; he decides on your honour and your past dealings with him, and if he accepts, **any old hostility he held against you is wiped out**.
- **Marriage moves your honour.** Marrying into a family far below your honour lowers yours; marrying above it can raise it markedly.
- **Heirs.** Your first-born son is your heir. If you die before becoming Shōgun he takes over, but with less experience and smaller assets than you had. Second and third sons can become heir if the first is killed; daughters can be married to peers to improve relations.
- **Retiring.** When you become aged your physical skills fall away and you may retire in favour of your heir. **Never choose Retire without an heir — the game ends.** Eventually age forces retirement.
- **Seppuku** wipes out a great dishonour and lets your heir take over with a clean name.
- **Assassination** (dishonourable option): travel in disguise to the rival's estate and sneak past his guards; reach his room before the alarm and he dies in his sleep, otherwise you must duel him. Get caught and you are ordered to commit seppuku.

### 4.4 Opportunities: bold deeds and campaign actions *(strings)*

Your lord's problems are your chance to win honour:

| Bold deed | Action type (inferred from the situation) |
| --- | --- |
| *Bandits are robbing villages near the lord's castle.* | Melee |
| *At your lord's castle, a swordsman craves a duel.* | Duel |
| *Peasants near your lord's castle hold a hostage.* | Melee |
| *Ronin are menacing travelers near the lord's castle.* | Melee |
| *An assassin has been cornered in your lord's castle.* | Melee |

| Campaign action | Type |
| --- | --- |
| *The lord would like an enemy castle taken.* | Battle/siege |
| *The lord wants the enemy cleared from the pass.* | Battle |
| *The lord wants the enemy invasion force destroyed.* | Battle |
| *Your lord wants the warrior-monks army defeated.* | Battle |

The status screen shows *Bold Deeds Available* and *Campaign Action Available* when you have them *(strings)*.

### 4.5 What everyone else does *(strings — the rivals' activity list)*

Your rivals (and you) can be: drilling or equipping troops, practising kenjutsu, courting, offering a **tea ceremony**, tithing land to a temple, **taxing the peasants** or **inciting** another's peasants, **issuing a challenge**, **kidnapping** a relative or **rescuing** one, **assassinating**, **committing treachery**, committing **seppuku**, choosing **retirement**, considering conquest, defending a fief or helping to defend one. Watch the rivals' status lines — *"dislikes you"*, *"Aggressive"*, *"Whereabouts unknown"* — to see who is plotting.

### 4.6 Honour and dishonour *(Wikipedia; GOG)*

Duels can restore or damage honour. Dishonourable acts — kidnapping, dishonouring other samurai, assassinating a rival or your lord — can get you ahead, but **if exposed they cost honour and land**, serious offences demand **seppuku**, and a **failed attempt on your own lord's life exterminates your family and ends the game**.

### 4.7 As daimyō *(Wikipedia)*

Once you lead your clan the game becomes a wargame across the three southern islands of Japan. Your retainers fight the personal duels and melees for you **without risk to your honour**. The menu then offers **Declare yourself Shogun** (and, always, **Commit Seppuku**) *(strings)*.

---

## 5. Campaign guide: from samurai to Shōgun

### 5.1 Samurai → Hatamoto

- Serve your lord: take every **bold deed** you can win. Duels and melees are the fastest honour.
- Build your **army** (drill and equip) and your **land**; your lord promotes the samurai who is most useful and most honourable. His opinion of the four of you reads *"is the most capable" / "has many fine qualities" / "is an adequate retainer" / "is a disappointment"* *(strings)*.
- **Marry and father a son.**
- Watch the three rivals. The game lets you play dirty (kidnap, dishonour, assassinate), but exposure is costly (§4.6). Use dirty tricks only with a fresh save behind you (§9.3).

### 5.2 Hatamoto → Daimyō

- Keep the lord's favour with **campaign actions** — field battles against invaders, the pass, castles and the warrior-monks.
- Win the lord's favour over your three rivals — they are competing with you for the succession *(Wikipedia)*. Outshine them, or remove them at your own risk (§4.6).

### 5.3 Daimyō → Shōgun

- Conquer neighbouring provinces in battle; your retainers now handle personal fights without honour risk.
- **Keep rival daimyō weak** — their surviving armies cost you points at the end (§5.4).
- **Time it so your son is an adult** (16 or older) when you declare.
- When you hold enough of Japan, **Declare yourself Shogun**. The manual sets the bar: you must control **at least 24 provinces, one of which must be Omi** (the central province with the lake, home of Kyoto); then *Declare yourself Shogun* appears on your Home Option Scroll. The other daimyō then ally against you, and you become Shōgun only by **defeating all of them in battle**. Holding more than 24 makes your later rule more stable, but the more provinces you hold *without* the title, the more prone they are to revolt — whole groups can break away and have to be retaken *(manual)*.

### 5.4 The Verdict of History — how your Shogunate is ranked *(code — the end-game scoring routine in `RP.EXE`)*

When you become Shōgun the game computes a hidden **Shogun-points** score (0–255) and ranks your Shogunate by it:

| Shogun points | Verdict |
| ---: | --- |
| 0–49 | 13-Day Shogunate |
| 51–80 | 5-Year |
| 81–120 | 20-Year |
| 121–152 | 50-Year |
| 153–184 | 100-Year |
| 185–224 | **200-Year** |
| 225–255 | **300-Year** |

The score is the sum of:

| Component | Points |
| --- | --- |
| Your home province's base value | small (≤ about 30; exact table not decoded) |
| **Heir** | none **+0** · a child heir (under 16) **+30** · **an adult heir (16+) +50** |
| Four of your attributes, weighted | up to **40 + 44 + 34 + 34 = 152** at maximum (each is attribute × weight ÷ 128). The manual names the four — **Honor, Generalship, Army size and Land** — but which of them carries which weight was not pinned down in the code. One clue: the heaviest term (**44**) reads the same field of the daimyō record that the rival-weakness term reads as each rival's **army**, so army size very probably carries the 44; how 40, 34 and 34 split among honour, generalship and land is unknown *(inference from this repository's scoring notes)* |
| **Rival weakness** | up to **+54**, if your former rivals' surviving armies total less than 241 — the fewer troops they have left, the more you get |

So maxed attributes plus crushed rivals give about 206 (a **200-Year** Shogunate); it is the **adult heir's +50** that pushes a strong game into the **300-Year** band. **Difficulty level is not part of the score at all.**

**What the manual says.** Its list of factors is: (1) Honor, (2) Generalship, (3) Army size, (4) Land, (5) **Province control — how many provinces you held when you declared**, (6) Rival armies (smaller is better) and (7) Dynasty — whether you have an heir *(manual, "The Verdict of History")*. Two points disagree with the decompiled routine, and this guide follows the code:

- The manual says the three-century Shogunate "is only available to those who play at the highest skill level". The scoring routine contains **no skill-level term**, so on the code's evidence a Tanto game can reach the 300-Year band too. This was read from the code, not confirmed by finishing a game on Tanto.
- The manual's "province control" factor would reward conquering more than the minimum 24. The routine's province term is a small value read from a table, which this repository's notes read as indexed by your **home** province rather than a count; it is small either way (≈30 at most), so extra conquests matter more for the stability of your rule (§5.3) than for the verdict.

The result is recorded on the **Scroll of Honor** (`honor.scl`, the seven best). The game also announces *"You are a Shogun of …"*, how many provinces your land holdings span, what you command, and what *"your former rivals command"* *(strings)*.

---

## 6. Maps

There are 48 provinces on the three southern islands of Japan, bordered by the **East China Sea, Pacific Ocean, Sea of Japan and Inland Sea** *(strings)*. GOG includes the game's **map** as an extra *(GOG)*, and a scan of the boxed game's full-colour map is on archive.org with the manual (`SwordOfTheSamurai-Map.jpg`, §10); no map was extracted from the game data for this guide, so none is reproduced. Use the in-game Strategic Map (`F2`) and travel screens and the printed map. The one province every Shōgun needs is **Omi**, the central province with the lake (§5.3) *(manual)*.

---

## 7. Reference

### 7.1 Provinces and clans *(strings)*

The program lists the 48 provinces and 48 clans in parallel. Paired in that order they match the historical clan seats wherever there is one (Satsuma–Shimazu, Tosa–Chosokabe, Aki–Mori, Mino–Oda, Mikawa–Tokugawa, Kai–Takeda, Echigo–Uesugi, Mutsu–Date…), so this is very likely the starting province → clan table. (Izu's clan is **Kasigi** — the fictional clan from Clavell's *Shōgun*.)

| Province | Clan | Province | Clan | Province | Clan | Province | Clan |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Satsuma | Shimazu | Aki | Mori | Izumi | Miyoshi | Totomi | Imagawa |
| Hizen | Ryuzoji | Izumo | Amako | Kii | Horiuchi | Suruga | Nakamura |
| Higo | Aso | Bingo | Kobayakawa | Yamato | Tsutsui | Izu | Kasigi |
| Hyuga | Takahashi | Hoki | Kikkawa | Omi | Asai | Kai | Takeda |
| Chikuzen | Hosokawa | Bitchu | Matsuya | Ise | Kitabatake | Sagami | Hojo |
| Bungo | Otomo | Mimasaka | Tsuyama | Echizen | Asakura | Echigo | Uesugi |
| Iyo | Todo | Bizen | Ukita | Mino | Oda | Kozuke | Asano |
| Tosa | Chosokabe | Inaba | Yamana | Mikawa | Tokugawa | Musashi | Miyagi |
| Sanuki | Hachisuka | Harima | Ikeda | Kaga | Niwa | Shimosa | Satomi |
| Nagato | Naito | Tango | Ishiki | Hida | Ishikawa | Hitachi | Satake |
| Suwo | Ouchi | Tamba | Hatano | Etchu | Jinbo | Mutsu | Date |
| Iwami | Toida | Settsu | Toyotomi | Shinano | Murakami | Dewa | Mogami |

(Listed in the program's order, top to bottom then left to right — roughly south-west Kyushu to north-east Honshu.)

### 7.2 Ranks and titles *(strings)*

Samurai → Hatamoto → Daimyō → Shōgun. Honorifics on the Scroll: *The Honorable*, *The Most Honorable*. Weapons named in the game: tanto, wakizashi, katana, no-dachi (also the four difficulty levels).

### 7.3 Files

| File | Contents |
| --- | --- |
| `talltale.dat` | Your saved stories (7,650 bytes) — a direct image of the game's state *(code)* |
| `honor.scl` | The Scroll of Honor — seven best Shogunates |

---

## 8. Tips & strategy

1. **Practise the six encounters** from the opening menu before your first real duel.
2. **Honour first.** Bold deeds and duels build it; exposure of dirty tricks destroys it.
3. **Marry early, have a son, keep him alive.** He is your second life and +50 at the end.
4. **Build army and land steadily** — they drive income and troops, and your lord's opinion.
5. **Keep rivals down.** Before declaring yourself Shōgun, beat their armies: every troop they keep costs you points.
6. **Play on Tanto if you want the best Verdict** — difficulty is not in the decompiled score (the manual says otherwise; §5.4).
7. **Save before anything risky** (assassination, kidnapping, a hard duel).
8. **Never fail an attempt on your own lord** — it ends the game.
9. **Learn the over-the-shoulder cut.** It is the one duel stroke that cannot be parried (§3).
10. **Plan for Omi.** No Shōgun without 24 provinces *including* Omi, and then a war against every remaining daimyō at once (§5.3).
11. **Use `F1`–`F3` constantly** — the Status, Strategic Map and Summary scrolls are how you see what your rivals are doing.

**Common mistakes:** declaring Shōgun with a child heir (−20 versus an adult); leaving rival daimyō with big armies; neglecting marriage until your samurai is old; trusting a dishonourable plan without a save.

---

## 9. Cheats & exploits (no trainer needed)

### 9.1 Built-in cheat codes, debug modes and launch switches

**No cheat codes or debug menus are known for this game.** None turned up in the strings of the unpacked `START.EXE` and `RP.EXE` or in this repository's analysis of the loader, the manual and technical supplement document none, and a web search for cheats, exploits and bugs found no cheat listing for the 1989 DOS game. [Verified — repo strings + official docs + web search] The built-in **practice encounters** (§2) and the **Tanto** difficulty are the game's own easy modes.

**Launch switches** — typed after the start command (`SAMURAI` in the original install), separated by spaces, to pre-select the start-up options *(tech. supplement)* [Reported]:

| Switch | Effect |
| --- | --- |
| `/J`, `/NJ` | Joystick / no joystick |
| `/GE`, `/GM`, `/GC`, `/GT` | Graphics: EGA 16-colour, MCGA/VGA 256-colour, CGA 4-colour, Tandy 16-colour |
| `/AI`, `/AT`, `/AA`, `/AR`, `/AN` | Sound card: IBM speaker, Tandy, AdLib, Roland MT-32, none |
| `/V0`, `/V1`, `/V2` | Music and effects / effects only / silence |
| `/P`, `/NP` | Full role-playing pictures / no pictures loaded from disk (faster on slow drives) |
| `/S` | Single floppy drive: skip role-playing between melees and duels to save disk swaps |

The supplement's own example is `SAM /NJ /GC /AI`. On the GOG/Steam release the launcher already starts the game for you, so these only matter if you run it by hand in DOSBox. In play, `Alt`+`V` and `Alt`+`Z` change sound and pictures without restarting (§3).

### 9.2 Gameplay exploits and bugs

| Exploit | Details | Tag |
| --- | --- | --- |
| **Difficulty doesn't affect the Verdict** | The end-game score has no difficulty term — a Tanto game can earn a 300-Year Shogunate exactly as a No-Dachi game can. The manual claims the opposite (300 years only at the highest skill level); the code is followed here, but no one has been found who confirmed it by finishing on Tanto | [Verified] — this repo's decompilation of the scoring routine (conflicts with the manual) |
| **The adult-heir bonus** | +50 for an heir aged 16+ (only +30 for a child) — often worth more than all your attributes' last improvements | [Verified] — repo decompilation; Wikipedia also says the ending depends on honour and an adult heir |
| **Crush the rivals' armies before declaring** | Up to +54 when their surviving armies total under 241 | [Verified] — repo decompilation |
| **A score of exactly 50 is unranked** | An off-by-one gap in the rank thresholds leaves 50 points between "13-Day" and "5-Year" | [Verified] — repo decompilation (harmless) |
| **Retainers fight for you as daimyō** | Once daimyō, underlings handle duels and melees with no risk to your honour | [Reported] — Wikipedia |
| **The uncounterable cut** | In a duel, the over-the-shoulder cut (raise the sword, pull back until it stops, then swing forward) **cannot be parried**; the overhead cut and the slash across can | [Reported] — technical supplement |
| **Speed-run route** | A tool-assisted run of DOS version 445.03 (11 min 37 s) climbed by **raising warriors fast** to lead the four samurai, **assassinating its lord** to become hatamoto, **insulting the leading rival so that he challenged it to a duel** (his heir turned out weaker), then assassinating the daimyō; as daimyō it invaded freely, avoided battles where it could, fought duels for honour, and declared Shōgun at the first chance — the final battle was won by its army without further input. Assassination is a gamble in normal play (caught = seppuku), so save first | [Reported] — TASVideos submission #9512 |
| **Marriage as diplomacy** | A peer who accepts you as son-in-law forgets any earlier hostility; marrying into a more honourable family can raise your honour markedly | [Reported] — manual |

### 9.3 Save and file tricks

- **Save often — but only from home.** Saving and restoring are only available at the **Home Option Scroll** (the one that begins *"Considering the situation, you decide to…"*): **`Alt`+`S`** saves, **`Alt`+`R`** restores and abandons the game in progress *(tech. supplement)*. *"You command your scribe to record the story of your rise to Shogun. Choose a scroll, then enter a title."* There are several scrolls (save slots) *(strings)*. [Verified — supplement + strings]
- **Save-scum the dangerous moments.** Save before an assassination, a kidnapping, a hard duel or a battle; if it goes wrong, restore. Keep at least two scrolls in rotation.
- **Back up `talltale.dat`.** All your scrolls live in that one file in the game folder; copying it aside protects a whole career from a bad overwrite. [Verified — repo analysis of the save file]
- **Copy protection:** answer the crest question from the manual (crests on the right-hand pages, alphabetical by clan) — no patching needed. A wrong answer limits you to the practice encounters or a shortened game, so restart rather than play on *(tech. supplement)*.
- **Don't retire without an heir** — it ends the game *(manual)*.
- **DOSBox speed:** if the action sequences run too fast, lower DOSBox's `cycles` (`Ctrl+F11`); this is general DOSBox practice, not specific to this game.

For direct memory/save editing, see the [Sword of the Samurai trainer](../SwordOfTheSamuraiTrainer/SwordSamuraiTrainer/README.md).

---

## 10. Sources

- This repository's notes for this trainer (in its git-ignored notes folder): the loader/module architecture, the `talltale.dat` save format (checked against live memory), and the decompiled **Verdict of History** scoring routine; plus [`SwordOfTheSamuraiTrainer/SwordSamuraiTrainer/README.md`](../SwordOfTheSamuraiTrainer/SwordSamuraiTrainer/README.md).
- Strings from the unpacked `START.EXE` and `RP.EXE` kept with the trainer (menus, difficulty levels, family advantages, practice encounters, bold deeds, rival activities, provinces and clans, save prompts, copy-protection prompt) — read for this guide.
- Wikipedia, *Sword of the Samurai (1989 video game)*: <https://en.wikipedia.org/wiki/Sword_of_the_Samurai_(1989_video_game)> (credits, structure, dishonourable acts, daimyō phase, endings, re-release).
- GOG store page: <https://www.gog.com/en/game/sword_of_the_samurai> (48 provinces, features, included manual/map/technical supplement).
- *Sword of the Samurai* manual and IBM *Technical Supplement*, MicroProse 1989 — scans with OCR text on archive.org: <https://archive.org/details/swordofthesamuraimanual> (files `SwordOfTheSamurai-Manual.pdf`, `SwordOfTheSamurai-TechnicalSupplement.pdf`, `SwordOfTheSamurai-Map.jpg`). Used for all control tables, launch switches, the crest look-up, skill levels, marriage/heirs/retirement, the Shōgun requirements and the manual's Verdict factors.
- TASVideos submission #9512, *DOS Sword of the Samurai in 11:36.84* (eien86; version 445.03): <https://tasvideos.org/9512S> and its forum thread <https://tasvideos.org/Forum/Posts/534649> (fast route; no glitches used).
- Web search (second pass) for "Sword of the Samurai" cheats/exploits/bugs on DOS: no cheat listing for this game was found.

**Confidence legend:** [Verified] = this repository's decompilation/live evidence, or two independent sources; [Reported] = one outside source.

### Corrections to earlier material in this repo

- There was **no earlier player's guide** for this game in the repository, so there is nothing to correct.
