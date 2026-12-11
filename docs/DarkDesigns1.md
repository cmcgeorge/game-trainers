# Dark Designs I: Grelminar's Staff — Clue Book & Strategy Guide

*John Carmack / Softdisk (published on Big Blue Disk, "Fun 'N Games" section), 1990 · Covers: IBM PC DOS, CGA, `DARKDES.EXE` (76,112 bytes, LZEXE-packed) with `DDCHARS.DAT` and `DDMAP1–5.DAT`, run under DOSBox / DOSBox-X*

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

A note on where the numbers come from: the game's own text file (`DARKDES.TXT`) explains the
controls and the spells in words, but gives almost no numbers. Most formulas, tables and odds in this
guide were read out of the game's program and data files (the item, monster and map tables, and the
code that uses them) during the reverse-engineering work behind this repository's trainer and for
this guide. Those statements are marked *(from the game code)* where it matters; they were not all
play-tested, and section 10 says what was and was not checked.

---

## 1. The game at a glance

**Premise.** A warlord in the northern mountains is fed endless reinforcements — demons, devils and
chaos creatures — through a gate under Mount Delkeina. Only the long-dead wizard Grelminar could
close such rifts, and his staff still lies somewhere in his ruined castle near the borderland town
of **Taprobale**. You lead a party of up to four adventurers into the castle, find **Grelminar's
Staff** in his private quarters on the top floor, and bring it back to town.

**Win condition.** Walk back into Taprobale with the Staff in any party member's pack. The game
checks every party member's ten pack slots each time you arrive in town; the moment it finds the
Staff you get the *CONGRATULATIONS* screen *(from the game code)*. You do **not** use the Staff —
see the warning in [5.1](#51-before-you-start-three-warnings).

**What kind of game it is.** A small first-person, grid-based dungeon crawler in the Wizardry /
Bard's Tale mould, written by John Carmack for Softdisk's disk magazine before id Software. One town
menu, one castle of five 32 × 32 levels (two castle floors above ground, the ground floor, two
dungeon levels below), turn-based party combat against up to eleven monsters, sixteen spells and an
auto-map. A careful first play-through takes a few evenings.

**Version notes.**

- The game ran from the Big Blue Disk menu; outside it you type `DARKDES` (the manual's own
  "Outside BBD" note).
- **Release dates.** The game was written for the Apple II and released there in 1990. The DOS
  version came out in 1991 on *Big Blue Disk* #52 (February 1991), according to the Catacomb wiki.
  The CRPG Addict also dates the DOS port to 1991. The Apple II version draws the castle in
  monochrome wire-frame; the DOS version has patterned walls. Apple IIGS versions followed.
- **Apple II reports.** One CRPG Addict reader playing the Apple II version found that the Medusa
  Skull did not affect the Golem and vanished after one use. On DOS the skull also breaks after
  most uses (it survives one use in five, section 4.6), so the vanishing is normal. Whether the
  DOS Golem resists the gaze has not been tested.
- The program also carries the titles of the two sequels, *Dark Designs II: Closing the Gate* and
  *Dark Designs III: Retribution*: the engine is shared. One consequence matters to players: the
  Staff has a "close the gate" effect in the code, but it is switched on only in Dark Designs II.
  In this game it always answers *No gate here!* — and the item is used up (see 5.1).
- The manual says you may create "up to twenty" characters; the character file actually holds
  **fifteen** roster slots.

**Running it today.** Copy the six files (`DARKDES.EXE`, `DDCHARS.DAT`, `DDMAP1.DAT`–`DDMAP5.DAT`)
into a folder, mount it in DOSBox and run `DARKDES`. It is a CGA game (320 × 200, four colours)
and runs at default DOSBox settings; it waits for keypresses rather than running in real time, so
CPU speed hardly matters. A growing/shrinking box on screen means "press a key". No copy-protection
check was found in the program.

**What gets saved where.** This matters for save-scumming (section 9.3):

| File | Holds | Written when |
|---|---|---|
| `DDCHARS.DAT` | The 15-slot roster, who is in the party, the party's level/position/facing, and the shop's stock | You press **Q** (town or castle) |
| `DDMAP1–5.DAT` | One castle level each: walls, doors you have unlocked, secret doors you have found, squares you have mapped, chests opened, items taken, guardian groups defeated | Every time you **leave that level** (stairs, falling, Word of Recall) and when you press **Q** |

> **Do not press Ctrl-R at the title screen.** It "resets the game": every character who has not
> won is deleted (the four ready-made characters included), the party is emptied, and all five
> levels are restored — chests refilled, doors re-locked, secret doors hidden again, guardians back,
> the Staff and the third key put back. It also resets the Equipment shop's stock to a fixed list
> that contains **no keys** (see 7.4), which matters a great deal (5.1).

---

## 2. Getting started

### 2.1 The ready-made party

The disk ships with four characters already in the party (two fighters, a priest and a wizard,
per the manual's tutorial). The manual's first lesson is a good first ten minutes:

1. At the title, press any key. You are in Taprobale (the town menu). Press **G** to enter the castle.
2. Press **Up** six times to reach the gate; one more step walks through it into your first fight.
3. **F** to fight. Fighters: **A**, then the letter of a monster. The priest starts in the back rank
   and cannot reach, so press **F** (forward). The wizard: **S**, **A** (Magic Missile), target letter.
4. **Space** (the on-screen prompt; the manual says Return) runs the round.
5. After the fight, press **3** to look at the priest, **S**, **A** (Cure Light Wounds) and a
   character number to heal.
6. Turn round and walk out (8 steps) to return to town. Arriving in town restores everyone's
   magic points.

### 2.2 Creating characters

Town menu **C**. The game rolls **five numbers at once**; you place them on the five attributes with
the arrow keys and Return (placing a number on an attribute that already has one swaps them), or
press **R** to throw the whole set away and roll again. Then pick (F)ighter, (P)riest or (W)izard and
type a name (up to 12 letters). New characters must be **A**dded to the party, given equipment in
the shop and then **Ready**-ed (character number → **I** → **R**) before they are any use.

Each rolled value is `10 + random(0–4) + random(0–4)`, i.e. **10–18**, averaging 14 — measured over
2,000 rolls of the running game for this repository's trainer:

| Value | 10 | 11 | 12 | 13 | 14 | 15 | 16 | 17 | 18 |
|---|---|---|---|---|---|---|---|---|---|
| Chance | 4% | 8% | 12% | 16% | 20% | 16% | 12% | 8% | 4% |

About one roll in five contains an 18, and about half contain a 17 or better. Re-rolling is free and
unlimited, so take the time.

**Starting numbers** *(from the game code)*:

| | Fighter | Priest | Wizard |
|---|---|---|---|
| Body (hit points) | 2 × CON + 2d8 | 2 × CON + 2d6 | 2 × CON + 2d4 |
| Magic points | 0 | (PIE + 0–7) ÷ 4 | (INT + 0–7) ÷ 4 |
| Gold | 100 | 100 | 100 |
| Level / XP to next | 1 / 1,000 | 1 / 1,000 | 1 / 1,000 |

Constitution only counts here — it adds nothing at later levels — so **put a good number in CON at
creation**. A starting caster has 2–6 magic points.

### 2.3 What each attribute really does

The manual's descriptions are right but vague. From the game code:

| Attribute | What it does |
|---|---|
| **Strength** | Every point above 15 adds +1 damage to each melee hit. 15 or less adds nothing. |
| **Dexterity** | Your chance to **dodge** a melee blow: you dodge when DEX beats a 5d6 roll (DEX 14 → 15%, 16 → 31%, 18 → 50%, 20 → 70%). Also decides who acts first. |
| **Constitution** | Starting Body only (2 × CON). |
| **Intelligence** | Wizard magic points at creation. **Also your defence against Stun, Death Ray and the stone gaze** — those land only if the attacker's roll beats your INT (table in 4.5). Worth having on fighters too. |
| **Piety** | Priest magic points at creation, and **how much healing you receive**: every heal adds the *target's* Piety (in combat: + PIE − 13; outside combat: + PIE ÷ 2 − 5). Also lowers the damage you take from Banishment if an enemy priest casts it at you. |

### 2.4 Recommended party and builds

Two fighters, a priest and a wizard (the manual's suggestion) is right.

- **Fighters:** STR 18 and DEX 18 first (damage bonus and a coin-flip dodge), then CON, then INT.
  Fighters also add **half their level** to every hit.
- **Priest:** PIE first (magic points *and* better healing for everyone), then DEX, CON, STR.
- **Wizard:** INT first, then DEX and CON. Wizards have the worst Body growth (+1d4 per level), so a
  good CON at creation is their only cushion.

**First shopping trip (100 gold each; gold is personal and cannot be pooled):**

| Character | Suggested buy | Cost |
|---|---|---|
| Fighter | Battle Axe (40) + Chain Mail (50) | 90 |
| Fighter (defensive) | Long Sword (30) + Shield (25) + Leather Armor (20) | 75 |
| Priest | Mace (15) + Leather Armor (20) + *learn* Cure Light Wounds (50) | 85 |
| Wizard | Staff (10) + Leather Armor (20) + *learn* Magic Missile (50) | 80 |

The **Two Hand Sword** (50) does exactly the same damage as the **Battle Axe** (40) — both roll 2d5 —
so the axe is the better buy. Remember to **Ready** everything.

---

## 3. Controls

### Title screen

| Key | Action |
|---|---|
| any key | Continue to Taprobale (or back into the castle, if you saved there) |
| **Ctrl+R** | Reset the whole game (asks Y/N). See the warning in section 1. |

### Town of Taprobale

| Key | Action |
|---|---|
| **1–4** | Examine a party member (then **I**tems / **S**pells) |
| **A** / **R** | Add a roster character to the party / Remove one |
| **C** / **D** | Create a character / Delete one permanently |
| **H** | Heal at the temple (asks which party member; they pay) |
| **E** | Equipment shop: choose a party member, then (B)uy or (S)ell |
| **L** | Learn spells (choose a priest or wizard) |
| **G** | Go to Grelminar's castle — always starts outside the gate at Ground Level (16, 31), facing north |
| **Q** | Save; then choose to keep playing or quit |

### In the castle

| Key | Action |
|---|---|
| **Up** or **I** | Step forward |
| **Left** / **J**, **Right** / **L** | Turn left / right |
| **Down** or **K** | Turn around |
| **S** | Search the wall you are facing for a secret door (*No Wall!* = found one) |
| **1–4** | A character's sheet: items (use, trade, drop, ready) and spells |
| **Q** | **Save position** ("Position saved, keep playing (Y/N)?") — answering N quits |
| **?** or **F1** | Command summary |
| **Ctrl+S** | Sound on/off (works anywhere) |

### Character sheet

| Key | Action |
|---|---|
| **I** | Items: **U**se, **T**rade (give to another member), **D**rop, **R**eady (right hand, left hand, armour, ring) |
| **S** | Cast a spell outside combat (A–H) |

### Combat

| Key | Action |
|---|---|
| **F** / **R** | Fight / Run away (at the start of the fight) |
| **A** | Attack a monster in the front rank (front-rank characters only) |
| **S** | Cast a spell (A–H), then pick a target: **A–K** = monsters, **1–4** = party |
| **U** | Use an item (potion, wand, scroll, skull) |
| **X** | Exchange the items in your hands (does not use up your turn) |
| **F** / **B** | Move to the front / back rank |
| **Space** | Pass (during orders); start the round (after orders) |
| **Esc** | Go back and re-enter orders |

---

## 4. How the game works

### 4.1 Body, magic and conditions

- **Body** is hit points; **Magic** is spell points. A spell costs its letter's number: A = 1 … H = 8.
- **Magic comes back only in town.** Every time you arrive in Taprobale, every party member's magic
  is refilled. Body is *not* refilled — that is the priest's job or the temple's.
- **Conditions** shown on the status line: *fine*, *KO* (knocked out — the priest's Death's Door
  revives), *STUNED* (wears off), *STONE* (petrified) and *DEAD*.

**Temple prices** *(from the game code)*. Each patient pays out of **their own** purse:

| Condition | Cost |
|---|---|
| Wounded | 1 gold per missing Body point |
| KO | missing Body + 25 |
| Stone | missing Body + 100 |
| Dead | missing Body + 100 × (level ÷ 3, rounded down) — so **free extra for levels 1–2**, 100 for levels 3–5, 200 for 6–8 … |

The temple heals to full and clears every condition, death included. If the patient cannot pay:
*Go earn some more gold!*

### 4.2 Experience and levels

After a victory, **each party member receives (total monster XP × 4) ÷ (number of party members)**.
A four-person party therefore gets the monsters' full XP value *each*; a smaller party gets more.
Each monster is worth `5 × level × (level + 1) + 10` XP (20 for a level-1 kobold, 560 for a level-10
Demon Lord).

You go up **at most one level per fight**, automatically, when your XP passes the "Next" figure:

| To reach level | 2 | 3 | 4 | 5 | 6 | 7 | 8 | 9 | 10 | 11 | 12 | 13 | 14 | 15 | 16 |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| XP above | 1,000 | 2,600 | 5,000 | 8,200 | 13,000 | 20,200 | 31,000 | 47,200 | 71,500 | 108,000 | 162,700 | 244,700 | 367,000 | 551,000 | 828,000 |

Per level: fighters gain **+1d8 Body**; priests **+1d6 Body and +1d4 Magic**; wizards **+1d4 Body and
+1d4 Magic**. Body never exceeds 99. Attributes do not rise with levels.

### 4.3 Combat

Each round you give orders to every character, then everybody acts, roughly in Dexterity order.
**Ranks:** only front-rank characters can make melee attacks, only against the monsters' front rank —
and monsters can only hit your front rank in melee. Spells reach anyone.

How a melee blow resolves *(from the game code)*:

1. **Bless** (if the defender has it): 1 chance in 4 that the blow is simply warded off.
2. **Dodge:** if the defender is not stunned, they dodge when their DEX beats 5d6.
3. **Block:** every shield the defender holds gets a roll; it blocks with chance *protection ÷ 256*
   (Shield 12%, Magic Shield 21%, Spiked Shield 6%).
4. Otherwise **it hits** — there is no separate to-hit roll. Damage is the weapon's dice (table
   below), **doubled 1 time in 8**, plus STR − 15 if STR is above 15, plus half the attacker's
   level for fighters.
5. **Armour** soaks 1 to *rating* points of every hit (Leather 1–2 … Magic Armor 1–8).
6. A magic weapon that hit may then **fire its special effect** (4.6).

With two weapons readied (a light weapon in the left hand), each makes its own attack on the same
target. **Weapon dice** follow one rule: a damage value *n* of 1–7 rolls 1d(*n*+1); 8–20 rolls
2d(*n*÷2).

| Damage value | 3 | 5 | 6 | 7 | 9 | 10 or 11 | 12 or 13 | 14 or 15 |
|---|---|---|---|---|---|---|---|---|
| Dice | 1d4 | 1d6 | 1d7 | 1d8 | 2d4 | 2d5 | 2d6 | 2d7 |

**Running away** succeeds two times in three; the party turns and steps back one square. If it
fails (*You didn't make it!*) the monsters get their round. Running from a guardian group leaves it
where it was.

If everyone is knocked out or dead, *You get eaten. Better luck next time.* — the game quits to DOS
and you restart from your last save.

### 4.4 Spells

Learned in town (**L**), **50 gold × the spell's number** (A = 50 … H = 400). There is **no level
requirement**: a level-1 wizard can buy Death Ray if they have 400 gold — but can only cast it with
8 magic points. Exact effects *(from the game code; "L" = caster's level)*:

**Wizard spells**

| | Spell | MP | Effect |
|---|---|---|---|
| A | Magic Missile | 1 | 1d8 + L damage to one monster (always hits) |
| B | Speed | 2 | Target's DEX +1d6 for the fight (better dodging, acts earlier) |
| C | Strength | 3 | Target's STR +1d6 for the fight |
| D | Stun | 4 | Target is stunned if 4d6 beats its INT (cannot act or dodge for several rounds) |
| E | Lightning Bolt | 5 | L d7 damage to one monster |
| F | Fireball | 6 | L d5 damage to every monster in one column |
| G | Flame Strike | 7 | L d4 damage to every monster you face |
| H | Death Ray | 8 | If 4d7 beats the target's INT: 200 damage (kills anything in this game) |

**Priest spells**

| | Spell | MP | Effect |
|---|---|---|---|
| A | Cure Light Wounds | 1 | Heals 2d5, plus modifiers (below) |
| B | Dispel Undead | 2 | Each undead monster is destroyed if 2d6 ≥ its level − L + 6 |
| C | Bless | 3 | 1 in 4 blows against the target are warded off, for the fight |
| D | Cure Serious Wounds | 4 | Heals 6d8 in combat, 3d8 outside combat, plus modifiers |
| E | Death's Door | 5 | Revives a KO'd character |
| F | Banishment | 6 | Damage (2 × (8 − target's Piety))d6 + L — the lower the target's Piety, the harder it hits |
| G | Word of Recall | 7 | The whole party returns to Taprobale |
| H | Cureall | 8 | Heals 99 (full) |

**Healing modifiers.** Every heal adds the healer's level and the target's Piety: in combat
`+ L + PIE − 13` (never below 0), outside combat `+ L + PIE ÷ 2 − 5`. A potion counts the drinker
as the "healer".

Damage dice are capped at 99 per roll. **Banishment** is devastating against the demons and devils
(Piety 1 → 14d6 + L) and against most undead and Hellhounds (Piety 3 → 10d6 + L), and useless
against anything with Piety 8 or more (only the + L).

### 4.5 Resisting magic

Stun (and the Paralyze Wand), the stone gaze of Medusas, Basilisks and the Medusa Skull, and Death
Ray (and the Wand of Evil) all test the **target's Intelligence**:

| Target INT | 7 | 10 | 12 | 14 | 16 | 18 | 20 |
|---|---|---|---|---|---|---|---|
| Stun / stone lands (4d6 > INT) | 97% | 84% | 66% | 44% | 24% | 10% | 3% |
| Death Ray lands (4d7 > INT) | 99% | 91% | 80% | 64% | 45% | 27% | 14% |

The same table works both ways: your fighters' INT is their protection against being turned to
stone, and low-INT monsters (wolves, ogres, trolls, Basilisks) are easy Stun and Death Ray targets.

Dispel Undead by level difference (monster level − caster level):

| Difference | −3 | −1 | 0 | +1 | +2 | +3 | +4 | +5 |
|---|---|---|---|---|---|---|---|---|
| Destroyed | 97% | 83% | 72% | 58% | 42% | 28% | 17% | 8% |

### 4.6 Items

You carry **ten items** (pack slots A–J) and ready up to four: **right hand** (any weapon or shield),
**left hand** (light items only — dagger, short sword, Hell Dagger, shields), **armour** and **ring**.
Wands, potions, scrolls, the skull and the keys are never readied — they are **U**sed.

**There are no charges.** When you use an item, the game applies the effect and then rolls to see
whether the item survives:

| Item | Effect | Survives a use |
|---|---|---|
| Cureall Potion | Cureall | 99.6% |
| Recall Scroll (priests only) | Word of Recall | 97.7% |
| Extra Healing | Cure Serious Wounds | 95.7% |
| Healing Potion | Cure Light Wounds | 50% |
| Medusa Skull | stone gaze (4d6 vs INT) | 19.5% |
| Wand of Evil (wizards only) | Death Ray | 11.3% |
| Paralyze Wand (wizards only) | Stun | 3.9% |
| Keys 1–3, **the Staff** | — | **never: always used up** |

The keys and the Staff are destroyed **whatever happens** — even on *Doesn't fit!* or *No gate here!*
(5.1).

**Magic weapons** fire a spell-like effect after a hit, with a fixed chance; several also change your
attributes while readied (the item table carries the modifiers):

| Weapon | Special effect on a hit | Chance | Attribute changes while readied |
|---|---|---|---|
| Trident of Pain | Flame Strike (all monsters) | 78% | STR +3, CON +2, PIE −9 |
| Active Axe | Magic Missile | 78% | — |
| Old Dark Sword | Death Ray | 31% | STR +3, CON +3, INT −2, PIE −9 |
| Holy Sword | Dispel Undead | 30% | STR +2, DEX +1, CON +1, INT +1, PIE +5 |
| Gravedigger Axe | Death Ray | 26% | STR +1, CON +1, PIE −4 |
| Vampiric Sword | Cure Light Wounds on the wielder | 20% | STR +1, PIE −2 |
| Electroblade | Lightning Bolt | 20% | — |
| Mangling Mace | Stun | 18% | STR +1 |
| Boom Blade | Fireball | 10% | STR +5 |
| Bone Basher | — | — | STR +2 |
| Striking Staff | — | — | — |
| Strength Ring / Speed Ring | — | — | STR +4 / DEX +4 |

Item tables with damage, prices and who may use what are in section 7.

### 4.7 Money and the shop

- **Gold belongs to each character.** Shop purchases, spell lessons and temple fees come out of the
  chosen character's own purse; there is no way to pool it.
- **Chests always pay 99 gold**, split evenly among the party members (24 each in a party of four).
  The game rolls a large number of dice for a chest and then caps the result at 99.
- **Monsters** drop 0–99 gold each (Wolves, Hellhounds, elementals and the Golem carry none); the
  total is split evenly.
- **Selling** pays half the list price. The shop never restocks what you sell.
- **The shop has limited stock** (7.4). After a reset it sells the basic weapons and armour without
  limit, plus one Magic Shield, two Speed Rings, eight Recall Scrolls, 99 Healing Potions and one
  Mangling Mace — and nothing else.
- Gold is stored as a 16-bit number: never let one character hold more than **65,535**, or it wraps
  round to almost nothing.

### 4.8 Exploring

- **Random encounters:** roughly one chance in 150 on every action in the castle (steps, turns,
  searches). Each level has eight wandering-monster mixes (7.3).
- **Guardian groups:** most rooms have a fixed group (marked **G** on the maps) that attacks as soon
  as you come within sight of its square. Beat it once and it is gone for good; many carry a
  **unique item** that is handed out after the victory ("Who wants …?"). Running away leaves it in
  place.
- **The auto-map** (upper right) fills in the squares you have seen or stood on. A small coloured
  square means "something here".
- **Secret doors** look exactly like wall until you face them and press **S**. The maps in section 6
  show them as `s`; there are 1–5 per level, and several guard the best treasure.
- **Locked doors** look like doors but answer *LOCKED!*. Face one and **U**se the matching key:
  *You unlock it!* opens it on both sides permanently; *Doesn't fit!* means the wrong key. **Either
  way the key is gone.**
- **Stairs** take you up or down and one step forward. **Edges** (Mid Castle Level, east side): step
  off and you fall to the Ground Level, taking damage.

---

## 5. Walkthrough

### 5.1 Before you start: three warnings

1. **Never (U)se the Staff.** In this game its gate-closing power is switched off (it belongs to
   *Dark Designs II*), so it always says *No gate here!* — and like every key it is **destroyed on
   use**. Just carry it home. Likewise never answer **0** (discard) when the game asks who takes the
   Staff or a key, and keep one free pack slot.
2. **Keys are scarce and are used up by any attempt.** Only use a key while facing a door you know
   is locked with *that* key (the maps label locks `#1`, `#2`, `#3`). The castle contains exactly
   **one Key 1** (Mid Castle Level, King and Queen's Bedroom guardians), **one Key 2** (Dungeon
   Level 1, Head Warden's Quarters guardians) and **one Key 3** (Dungeon Level 2, on the altar
   behind the Church of Sharadam).
3. **The route to the Staff passes two Key-3 doors:** the door to the Mid Castle Level's stairway up
   (15–16, 7), and the door from the Top Castle Level's antechamber into Grelminar's quarters
   (8, 11–12). **Check the Equipment shop for keys before you go**: if it sells them (10 gold each), buy at least two Key 3s, a Key 1 and a Key 2,
   plus spares. If it sells none — which is the state the reset routine leaves the shop in — the
   game appears to be one Key 3 short of the Staff. *This conclusion comes from reading the game's
   code and map files, not from a play-through; the original disk's character file may have stocked
   keys.* The copy examined for this guide has the reset stock (no keys) in its character file. The
   CRPG Addict finished the game in about five hours by finding "the right succession of keys". A
   reader there confirms that the altar's Key 3 opens the bedroom door. Neither he nor anyone else
   found in the second research pass mentions a second Key 3, buying keys, or getting stuck, so
   **whether a reset game can be won without an extra key is still unconfirmed**. If you are stuck,
   the trainer linked at the end of section 9 can add a key.

### 5.2 Recommended order

The manual's own hint is the plan: *"Explore the first level, then go up, then go down, then go up."*

1. **Ground Level** — easy monsters (kobolds, goblins, orcs, wolves). Level up to 3–4.
2. **Mid Castle Level** — tougher guardians; the **Giants** in the King and Queen's Bedroom carry
   **Key 1**. The treasury is behind secret doors.
3. **Dungeon Level 1** — **Key 2** from the Head Warden's Quarters; the Medusa Skull, Active Axe and
   Vampiric Sword; the Golem at the stairs down.
4. **Dungeon Level 2** — use Key 1 on the door north of the stairs to reach the Church of Sharadam and
   **Key 3**; the Death Knight's Old Dark Sword.
5. **Mid Castle Level** again — Key 3 on the stairway door, then up.
6. **Top Castle Level** — Key 3 into Grelminar's quarters, through the hall and the lab to the Staff
   room; take the Staff and walk (or Recall) home.

Coordinates below are (X, Y): X runs east, Y runs south, both 0–31, exactly as on the maps in
section 6. Guardian groups are listed with what they carry; "behind s" means you need a secret door.

### 5.3 Ground Level (`DDMAP3`)

You arrive outside the walls at (16, 31). The castle proper sits inside a ring wall; the main gate
is at (15–16, 29–30), with archers' posts either side. Stairs **up** are at (9, 13) at the end of a
north–south hallway on the west side; stairs **down** at (20, 13), at the north end of a short
stairway hall (20, 14–16) on the east side.

- **To the stairs up:** gate → Outside Main Gate → Main Antechamber (14–17, 23–24) → the hallway
  west at (13, 23) → Maintenance Room (8–10, 21–22) → the corridor north → stairway hall (9, 10–14)
  → stairs (9, 13).
- **To the stairs down:** gate → Main Antechamber → Royal Dining Room (14–17, 17–22) → Main Kitchen
  → Big Water Basin → stairway hall (20, 14–16) → stairs (20, 13).

Guardians:

| At | Room | Group | Carries |
|---|---|---|---|
| (10, 29) / (11, 29) | West bastion hallway | Pixie; then 2 Pixies + Evil Unicorn | — |
| (21, 29) | Dead-end hallway past the east bastion (behind `#1` — not worth a key) | 3 Bugbears | — |
| (15, 23) | Main Antechamber | 2 Kobolds, Kobold Leader, Kobold Priest | — |
| (11, 23) | Hallway | 4 Wolves, 2 Goblins | — |
| (10, 24), (12, 22) | Servants' Quarters | 2 Goblins each | — |
| (15, 21) | Royal Dining Room | 4 Goblins, 2 Orcs | — |
| (15, 14) | Royal Council Chamber | 4 Orcs, Orc Chief | — |
| (18, 18) | Main Kitchen | 4 Kobolds | — |
| (19, 15) | Storage Room | 4 Wolves | — |
| (21, 19) | Big Water Basin | Water Elemental | — |
| (18, 22), (20, 20), (22, 24) | Guest Rooms | 3 Ogres; Ogre Mage + Ogre; 2 Ogres + Troll | — |
| (23, 23) | South-East Tower | 2 Kobolds, 2 Kobold Leaders | — |
| (22, 17) | Decayed Room | Manticore | — |
| (10, 16), (10, 19) | Guards' Chambers, Guard Leader Rooms | Evil Fighter each | — |
| (10, 8) | The Armory | 2 Evil Fighters | — |
| (7, 8) | North-West Tower | 4 Kobolds, 2 Kobold Leaders, Kobold Priest | — |
| (14, 9) | Trophy Room | 4 Zombies, Ghost | — |
| (12, 12) | Sealed room (behind `s` at (11, 9–10)) — "a skeleton kneeling … holding an ancient sword that glows brightly" | Ghost wielding the Electroblade | **Electroblade** |
| (19, 11) | Head Priest's Room | 2 Gargoyles | — |
| (21, 11) | Immaculate Hallway | 2 Evil Fighters | — |
| (21, 7) | Black and Red Swirled Altar | 4 Skeletons, 2 Zombies, 2 Kobold Leaders, Evil Cleric (one holds the Striking Staff) | **Striking Staff** |
| (24, 7) | Secret Tower (behind `s`) | 4 Hellhounds | — |
| (15, 5) | **The Gazebo** (behind `#3`) | **4 Flame Devils + Ice Demon** (one wields the Gravedigger Axe) | **Gravedigger Axe** |

Chests (99 gold each): (9, 16) Guards' Chambers, (9, 20) Guard Leader Rooms, (19, 8) Main Offerings
Room — behind a secret door west of the altar at (19–20, 7) — and two in the Secret Tower at (25,
6–7), behind a secret door east of the altar at (22–23, 7).

**The cross.** The gazebo in the courtyard north of the keep (14–16, 3–5) is shaped like a plus sign. It is the
manual's riddle — *"Enter not the cross / Unless your crew is boss"* — and the message scrawled on a
wall of Dungeon Level 1 says the same: *"the great wizard has trapped a major demon in the gazebo. Do
not enter."* Its door is a Key-3 lock. Inside wait four Flame Devils (19d8 Body each, STR 24) and an
Ice Demon. It is entirely optional and costs a Key 3 you probably cannot spare; the prize is the
Gravedigger Axe. Banishment (14d6 + L against these Piety-1 demons) is the tool if you go.

### 5.4 Mid Castle Level (`DDMAP2`)

You arrive at (9, 12) beside the stairs down (9, 13). The level is a ring of towers and halls
around the throne room; the stairs **up** are at (12, 7) at the west end of a short hallway that can
only be entered through the **Key-3 door at (15–16, 7)** from the King and Queen's Bedroom.

- **Short way east** (needs two secret doors): Guard Post (8–9, 9–10) → Army Commander's Room → search
  the east wall at (11, 10) → Secret Escape Hallway (12–15, 10–13) → search the south wall at (15,
  13) → Well Lit Hallway → Throne Room (18–23, 10–19) → north into the **King and Queen's Bedroom**
  (16–22, 7–13). There is also a longer route without secret doors through the southern halls.
- **The treasury:** the Main Treasury (14–15, 8–9) and the Army Commander's Safe (9, 7) are behind
  secret doors — search the west wall of the bedroom at (16, 9) for the treasury, and the west wall of
  the Army Commander's Room at (10, 7) for the safe. Six chests in all, 99 gold each, whatever the
  room text says about being "very rich".
- **The edge:** the throne room's east wall has a hole (23, 15–18, "WARNING!"); one more step east
  (24, 15–18) and you fall to the Ground Level on the same square — the courtyard on the east side
  of the keep — and every party member takes 2d6 damage. A quick if painful way out.

Guardians:

| At | Room | Group | Carries |
|---|---|---|---|
| (8, 10) | Guard Post | 2 Evil Fighters | — |
| (10, 8) | Army Commander's Room | Evil Fighter | — |
| (13, 12) | Archbishop's Room | 2 Gargoyles, Evil Cleric | — |
| (10, 17) | Common Bath | 4 Skeletons, 2 Evil Fighters, Evil Cleric, Evil Mage | — |
| (13, 18) | Royal Antechamber | 2 Wolves, 2 Hellhounds | — |
| (18, 18) | Royal Bath | Water Elemental | — |
| (20, 21) | Royal Dressing Room | 2 Quasits | — |
| (9, 23), (13, 23), (15, 22) | Barracks | 2 Manticores + 2 Evil Fighters; 2 Orc Chiefs + 2 Trolls; 2 Ogres | — |
| (17, 22) | Bodyguard Barracks | 3 Pixies | — |
| (8, 24) | South-West Tower | 2 Ghosts, 2 Mummies | — |
| (24, 24) | South-East Tower ("home of a few trolls") | 4 Trolls | — |
| (7, 7) | Confined Tower | 2 Air Elementals | — |
| (23, 7) | Royal Tower ("one of an undead nature") | Lich Fighter | — |
| (19, 8) | **King and Queen's Bedroom** | **2 Giants** (12d8 Body, Two Hand Swords) | **Key 1** |

### 5.5 Dungeon Level 1 (`DDMAP4`)

You arrive at (20, 12) from the Ground Level's stairs. Stairs **down** are at (5, 18) in the far west,
in a hall the room text calls *Stairway Guarded by Golem*.

- **Key 2:** straight north-east of the arrival, the Head Warden's Quarters (25–27, 4–8): 3 Wolves, a
  Manticore and an Evil Fighter guard it. Collect **Key 2**. A chest sits in the corner at (27, 8).
- **The prison** (21–27, 13–26): Prison Guard Room (3 Trolls), the Main Hall lined with cells, two
  cells behind **Key-1** doors at (22–23, 23) and (25–26, 23) — each holds only a monster group (3
  Manticores; 2 Lizard Men) — and a Secret Guard Room (23–25, 24–26; 2 Ogres + Ogre Mage) behind a
  secret door in the Main Hall's south wall at (24, 23). **Do not spend your Key 1 here.**
- **The Golem** (6, 18) blocks the stairs down: 14d8 Body, STR 22, two Hard Bashes, Shell & Scales
  armour. It is a construct, not undead or demon: Banishment does little (Piety 6) and Death Ray
  needs to beat INT 10 (about 91%). Do **not** hit it with the Striking Staff — the game's code
  specifically reverses that weapon's damage against it.
- **The Medusa Room** (4–6, 12–14, "a chest to the east"): one Medusa (18d8 Body, stone gaze). She
  carries the **Medusa Skull**. High-INT characters in front; against her INT 16, Stun lands about
  24% of the time and Death Ray about 45%.
- **The Natural Caverns** (west edge): two Minotaurs at (1, 12) and four at (2, 22) — one of the
  four wields the **Active Axe**, which you get afterwards. Two chests at (0–1, 22).
- **The south-west rooms:** a secret door in the hallway south of the Library (between (15, 22)
  and (15, 23)) leads to the room of the fighter who "has fulfilled his end of the deal for
  protecting the tower" (5–8, 27–29): 2 Ghosts and a Lich Fighter holding the **Vampiric Sword**.
  Through its east door is the "nasty pet room" (9–11, 28–31): 2 Basilisks (stone gaze) and three
  chests. Through its west door — a Key-1 lock at (4–5, 27) — is the **Treasure Room** with two
  chests at (4, 28–29): 198 gold is not worth your only Key 1.
- Elsewhere: Ancient Stone Room / Humming Stones (17–23, 0–5; 2 Gargoyles + Iron Gargoyle), Old
  Laboratory (5 evil humans), Library (2 Evil Mages), Ogre Mage Room (4 Ogres + Ogre Mage, a chest
  at (17, 13) behind a secret door), Main Guard Room (4 Evil Fighters), Apprentice Quarters (Imp; two
  chests). Fourteen chests on this level, the most in the castle.

### 5.6 Dungeon Level 2 (`DDMAP5`)

You arrive at (4, 18), at the west end of a corridor. The level is the Church of Sharadam and its
servants.

- **To Key 3:** go east along the corridor to (9, 17) and face north: the door to (9, 16) is a
  **Key-1 lock**, and this is where your one Key 1 belongs. North of it: the *WARNING* room (2 Evil
  Fighters; "a lot of voices … a scream to the north"), then the **Church of Sharadam** (5–13, 2–7) with its congregation — **5 Evil Fighters, 2
  Evil Clerics, an Evil Mage and a Lich**, the biggest guardian group in the game. Fireball/Flame
  Strike and Banishment (the clerics and Lich have Piety 4) are the answer. Past the Altar (8–10, 3),
  the square (9, 2) reads *"You see the third key to the north of here laying on a black velvet
  holder"*: step onto (9, 1) for **Key 3**.
- **The Death Knight:** a secret door in the north wall at (9, 0)/(9, 1) leads east to the Death
  Knight Meditating Room (13–15, 2–3). One Death Knight (14d8 Body, STR 20, fighter, Full Plate)
  wielding the **Old Dark Sword**, which you get when he falls.
- **The lich's rooms** (0–5, 2–6), west of the church: Living Quarters with two chests (0–1, 5),
  Guard Room (2 Evil Fighters), a Fire Elemental in the bath.
- **East wing:** Evil Priest Quarters (2 Quasits; an Imp), Meeting Room (2 Gargoyles + 2 Iron
  Gargoyles), Evil Fighters' Quarters; chests at (20, 5), (26, 5–6), (22, 17), (25, 17), (28, 17).
- **The south side** (open without keys): Kitchen (3 Kobolds + Kobold Leader), Cafeteria (2 Evil
  Fighters, 2 Evil Clerics, Evil Mage), the Well (4 Lizard Men + 2 Evil Fighters), the Monster
  Containment Room (4 Evil Fighters) and two open cells (2 Manticores; Ice Demon + Quasit).
- **Locked cells:** behind **Key-2** doors at (14, 20–21) (3 Mummies) and (14, 23–24) (an Evil
  Fighter); the Reinforced Cell (25–27, 20–24) behind a Key-1 *and* a Key-2 door (2 Ettins + 2
  Giants). None holds treasure. In fact **Key 2 opens nothing you need** anywhere in the castle.

### 5.7 Back up, and the Top Castle Level (`DDMAP1`)

Return to the Mid Castle Level, cross to the King and Queen's Bedroom, face west at (16, 7) and
**use Key 3**. Walk the stairway hall west to (12, 7) and up. You arrive at (11, 7) in Grelminar's
outer wing: Guard Room (2 Lich Fighters at (9, 8)), North-West Tower (a Lich Fighter), Antechamber
(3 Gargoyles + Iron Gargoyle at (9, 11)) and an outer corridor round the whole floor (4 Mummies at
(24, 7); 3 Ghosts + Lich Fighter at (7, 24)). None of this leads inside without a key.

**Into Grelminar's quarters:** from the Antechamber, face south at (8, 11) and use **Key 3** — it is
the only way in from the outer wing. Inside:

| At | Room | Group | Carries |
|---|---|---|---|
| (10, 16) | Library | 2 Liches | — |
| (8, 22) | Demon Entrapment Room (behind `s` at (8, 20–21)) — "a pentagram made of silver" | **Demon Lord** wielding the Trident of Pain | **Trident of Pain** |
| (15, 22) | Apprentices' Rooms | 2 Ogre Mages | — |
| (13, 10) | Grelminar's Bedroom (six chests) | 2 Evil Clerics, 2 Evil Mages, Lich | — |
| (15, 9) | Sauna and Jacuzzi | 3 Water Elementals | — |
| (19, 8) | Grelminar's Personal Guard Room | 5 Evil Fighters | — |
| (17, 10), (17, 15) | Grelminar's Hall | 2 Iron Gargoyles each | — |
| (22, 13) | Grelminar's Throne | 2 Lich Fighters, Lich | — |
| (19, 16) | Grelminar's Lab ("a lich working on them") | 2 Imps, 2 Quasits, Lich | — |
| (18, 21) | **Grelminar's Staff Room** | **3-Headed Hydra + 2 Ice Demons** | Cureall Potion |

Three more chests sit at (9, 21–23), between the Demon Entrapment Room and the Study Room.

**The route to the Staff:** Antechamber → Key-3 door at (8, 11–12) → the long hall east along
y = 12–13 → Grelminar's Hall (17–22, 10–15) → past the Throne → south into the Lab (17–22, 16–17) →
the **Warning Hallway** (17–22, 18–19), whose walls read *"heed Grelminar's warnings, I have created
a pet to protect my belongings even after my death, so beware, my pet is not alone, he has demons
that feed it"* → the empty hallway (17, 20–23) → the Staff Room. The pet is a **3-Headed Hydra**
(20d8 Body, STR 22, three Huge Bites — 2d6 each, doubled one time in eight, plus 7) with two **Ice
Demons**. Full Body, full magic, Bless on the front rank, Banishment on the demons (Piety 1), Death
Ray on the Hydra (INT 17 → about 36%). Save with **Q** before you turn the corner.

**The Staff** lies at (20, 22) in the middle of the room: *"You find an item!"* — the game asks who
takes *THE S T A F F*. Give it to someone with a free slot. Do **not** use it.

### 5.8 Endgame

Get home: Word of Recall (priest G, 7 MP) or a Recall Scroll is the safe way; otherwise walk back
down through the Mid Castle Level and out of the gate. On arriving in Taprobale with the Staff in a
pack you see:

> *CONGRATULATIONS! You have retrieved Grelminar's staff! Your band of adventurers must now head
> into the heart of the Warlord of the north's domain … Watch for DARK DESIGNS II: CLOSING THE
> GATE.*

The winning characters are then retired ("You can not use these characters any more"): they stay in
the roster and survive a later Ctrl-R reset, but cannot adventure again. Press Q or Esc to leave.

---

## 6. Maps

These maps were generated for this guide from the game's own level files (`DDMAP1–5.DAT`): walls,
doors, locks and secret doors come from the files' wall grid; stairs, chests, items and edges from
their square codes; guardian positions from the guardian tables stored in the same files. The
wall-grid decoding was verified against the running game for this repository's trainer (see its
[reverse-engineering notes](../DarkDesigns1Trainer/docs/ReverseEngineering.md#6-map-files-ddmap15dat-and-the-live-position)).

**North is up.** X increases to the east (column numbers along the top), Y to the south (row numbers
down the side). Each square is two characters wide; walls sit between squares.

| Glyph | Meaning |
|---|---|
| `--` `\|` | Wall |
| `..` `:` | Door — walk straight through |
| `#1` `#2` `#3` (between rows) / `1` `2` `3` (between columns) | Locked door and the key it needs |
| `ss` / `s` | Secret door — looks like wall until you face it and press **S** |
| `<` `>` | Stairs up / down |
| `$` | Treasure chest (99 gold) |
| `*` | Item square: Key 3 (Dungeon Level 2) or the Staff (Top Castle Level) |
| `!` | Edge — stepping onto it drops you to the level below |
| `G` | Guardian group (tables in section 5) |
| `@` | Where the castle starts: Ground Level (16, 31) |

The stairways line up square-for-square:

```
Top Castle Level (1)   (12, 7) down
Mid Castle Level (2)   (12, 7) up      (9, 13) down
Ground Level     (3)    (9, 13) up     (20, 13) down     start (16, 31)
Dungeon Level 1  (4)   (20, 13) up      (5, 18) down
Dungeon Level 2  (5)    (5, 18) up
```

### 6.1 Ground Level — `DDMAP3.DAT`

```
                          1 1 1 1 1 1 1 1 1 1 2 2 2 2 2 2 2 2 2 2 3 3
      0 1 2 3 4 5 6 7 8 9 0 1 2 3 4 5 6 7 8 9 0 1 2 3 4 5 6 7 8 9 0 1

   0

   1
         --------------------------------------------------------
   2     |                                                       |
           ----------------------------------------------------
   3     | |                       | |                         | |
                                 --  --
   4     | |                     |     |                       | |
                                 --  --
   5     | |                       |G|                         | |
                 ------            #3              ------
   6     | |     |     |                           |    $|     | |
                       ----------------------------
   7     | |     |     |       |           | s  G  s  G $|     | |

   8     | |     |  G  |  G    |           |$|     |     |     | |
                 ----....------            --      ------
   9     | |         | :       :  G        |         |         | |
                       --..ss--
  10     | |         | | | |   |           |         |         | |
                               ----....--------..----
  11     | |         | | | |     |       |  G  :G|   |         | |

  12     | |         | | | |  G  |       |     | |   |         | |
                       --                    --
  13     | |         | |<| |     |       |   |>| |   |         | |
                         ..------        ----
  14     | |         | : |       |  G    |   | | |   |         | |
                       --------
  15     | |         | |       : |       |  G| | |   |         | |

  16     | |         | |$ G    | |       |   | | |   |         | |
                       --------  --....----......
  17     | |         | |       | |       :   :   |G            | |

  18     | |         | |       : |       |G  |   |             | |
                       --------
  19     | |         | |  G    : |       |   |  G|   |         | |
                           ------        --------
  20     | |         | |$  |     |       |   |G  |   |         | |
                     ..----..----
  21     | |         |     |     |  G    |   |   |   |         | |

  22     | |         |     |  G  |       |G  |   |   |         | |
                 ------..----..----....--..----......----
  23     | |     |     :    G    :  G    :         |G    |     | |
                       ..--------        --------..
  24     | |     |     |  G      |       |        G|     |     | |
                       ------------....------------
  25     | |     |     |                           |     |     | |
                 ------                            ------
  26     | |                                                   | |

  27     | |                                                   | |

  28     | |                                                   | |
           --------------..--------    --------#1--------------
  29     |               |G:G      |   |       :G|               |
         ------------------                    ------------------
  30                       | | | | |   | | | | |
                           --------    --------
  31                                  @

```

### 6.2 Mid Castle Level — `DDMAP2.DAT`

```
                1 1 1 1 1 1 1 1 1 1 2 2 2 2 2 2 2
      5 6 7 8 9 0 1 2 3 4 5 6 7 8 9 0 1 2 3 4 5 6

   5
       ------                            ------
   6   |     |                           |     |
             ----------------------------
   7   |  G  | s   |<      3             |G    |
                   --------
   8   |     |$|G  |$ $    |      G      |     |
       ----..--                          ..----
   9       |   :   |$ $ $  s             | |
                   --------          ..--..
  10       |G  |   s       |         |     |
           ....    ------          --
  11       | | |   |     | |       |       |
               ----              --
  12       | | |      G  | |     |         |
                               --
  13       | |>|         s |   |           |
             ----------..ss----
  14       | :                 :           |

  15       | :                 :            !
             ----------....----
  16       | :       |       | |            !
                               --
  17       | |  G    |       |   |          !
                                 --
  18       | |       |G      |  G  |        !
             ----------------      --
  19       | :               |       |     |
                             ------....----
  20       | :                   |         |
             ..--..--..--..--..--
  21       | |   |   |   |   |   |  G      |

  22       | |   |   |   |G  |G  |         |
       ----..                    --------------
  23   |     |G  |   |G  |   |   |       |     |
             ----------------------------
  24   |    G:                           :  G  |
             ----------------------------
  25   |     |                           |     |
       ------                            ------
  26

```

### 6.3 Top Castle Level — `DDMAP1.DAT`

```
                1 1 1 1 1 1 1 1 1 1 2 2 2 2 2 2 2
      5 6 7 8 9 0 1 2 3 4 5 6 7 8 9 0 1 2 3 4 5 6

   5
       ------                            ------
   6   |     |                           |     |
             ----------------------------
   7   |  G  :   :  >|                   :  G  |
                 ----  ------------------
   8   |     |G  :     |     :    G      |     |
       ------..--------#3----            ..----
   9       |     |$ $    |G  |           | |
                             ----------..
  10       |     |$ $ G  |   |G          | |

  11       |  G  |$ $    :   |           | |
           #3--------------------
  12       |                     :       | |

  13       |                     :      G| |
           ..--------------------
  14       | | | | | | | | | |           | |

  15       | | | | | | | | | |G          | |
             --  --  --  --  ----------..
  16       |    G            |    G      | |
             --  --  --
  17       | | | | | | |     |           | |
                             ..----------
  18       | | | | | | |     |           | |
                             ----------..
  19       | | | | | | |     |           | |
           --------------..--..----------
  20       |                 | |         | |
           ss----..--..--..--
  21       |  $|   |   |     | :G        | |

  22       |G $|   |   |  G  | :    *    | |
       ------                            ..----
  23   |     |$|   |   |     | |         |     |
             ----------------------------
  24   |  G  :                           :     |
             ----------------------------
  25   |     |                           |     |
       ------                            ------
  26

```

### 6.4 Dungeon Level 1 — `DDMAP4.DAT`

```
                          1 1 1 1 1 1 1 1 1 1 2 2 2 2 2 2 2 2 2
      0 1 2 3 4 5 6 7 8 9 0 1 2 3 4 5 6 7 8 9 0 1 2 3 4 5 6 7 8
                                           ------
   0                                       |     |
                                         --      --
   1                                     |         |
                   ------------------  --  --  --  --    ----
   2               |   : |     | :   | |   | |G| |   |   |   |

   3               |   | |     | |  $| |   | | | |   |   |   |
           ------                      --  --  --  --  ----..
   4       |     | |   |    G    |  $|   |         |   |     |
                   ----          ----    --      --
   5       |     |     |         |         |     |     |     |
                                           --  --    --
   6       |  G  |     |         |           | |     | :G    |
           --  --      ----..----
   7         | |           | |               | |     | |     |

   8         | |           | |               | |     | |    $|
         --                                            ------
   9     | | | |           | |               | |     | |
       --  --  ------------  ----------------  ------
  10   |                                               |
               ------  ------------  --------  ------
  11   |       |     | |           | |       | |     | |
             ------
  12   |G    |     | | |           | |       | |     | |
         ----                          ----        --  --
  13   | |   :G   $| | |           | | |$  | |<|   |     |
           --                                --
  14   |   | |     | | |           | | |G  |       |  G  |
             ------                        --
  15   |   |         | |           | | |   : |     |     |
       --          --          ----..--ss--        --  --
  16     | |       | | |       |    G    | | |       | |
       --        --    ------                  ------  ------
  17   |   |     |   | |     | |         | | | |   :     :   |
     --    --  --                              ----      ----
  18 |       | |> G  : |     | |         | | | |   :     :   |
     --        --              ----..----      ----      ----
  19 |       |   |   | |     | |$  |G|$  | | | |   :     :   |
     ------      --                            ----      ----
  20 |     | |     | | |     | |   | |   | | | |   :     :   |
       --          --                          ----      ----
  21 | |   | |       | |  G  | |   | |G  | | | |   :     :   |
       --              --..--                  ----      ----
  22 |$ $|G| |       |     |   |   : :   | | | |   :     :   |
     ----            ------    ----ss----      ----      ----
  23 |     | |                     | |     | | |  G1     1G  |
     ----            --------------            ------ss------
  24     |   |       |               |     | |     |     |
         ----          ------------ss        ------
  25                 | |           | |     |        G    |
                                           --------
  26                 | |           | |             |     |
             --------..                            ------
  27         | 1       |           | |
                       ------
  28         |$|    G  |     |     | |

  29         |$|       :G   $|     | |
             ----------      ------
  30                   |    $s       |
                             --------
  31                   |    $|
                       ------
```

### 6.5 Dungeon Level 2 — `DDMAP5.DAT`

```
                          1 1 1 1 1 1 1 1 1 1 2 2 2 2 2 2 2 2 2 2
      0 1 2 3 4 5 6 7 8 9 0 1 2 3 4 5 6 7 8 9 0 1 2 3 4 5 6 7 8 9
             --------------------------
   0         |                     s   |
               --------ss--------  --
   1         | |       |*|       | | | |
     --------..--  ----  ----  --..--
   2 |     :  G  | |         | |     | |
                 --          --          ----------------------
   3 |     |     |             |  G  | | |   :     | |     :   |
           ------              ------    --                  --
   4 |     :   |                 |   | | | | |     | |     | | |
                                           --              --
   5 |$ $  |G  |                 |   | | |   |$    | |    $|   |
     ------                              ..----          ----..
   6       |   |        G        |   | | |     |   | |   |$    |
           ----------      ------              --  --  --
   7                 |     |         | | |       |G: : |       |
                     --..--  --------            --  --
   8                 |  G  | |         | |         : :    G    |
                               --------  ----------  ----------
   9                 |     | | |         |         | |   | |   |

  10                 |     | | |         |         : |   : |   |
                                                         --
  11                 |     | | |         |    G    : |   | :   |
                     --..--
  12                   | |   | |         |         | |   | |   |
                                         ----------  ..------..
  13                   | |   | |         |                     |
                         ----            ..----..--  ..------..
  14                   | s     |         |   | |   | |   | |   |
                         ----------------
  15                   | |     |         |   : |   | |   | :   |
                                             --          --
  16                   | |  G  :    G    |   | :   | |   : |   |
           ------------#1
  17       |             |     |         |   | |  $| |  $| |  $|
             ----------  --------..----------------..----------
  18       |    <|   : |   :                         |
           ------------  ----------------------------
  19                   | |         | |     | |     |
                       ..                              ------
  20                   | |    G    | |  G  | |     |   |     |
                               --#2----..------..--
  21                   | |     |                   |   |     |
                         ------                    ----
  22                   |       :  G                : 1 2  G  |
                     --..------                    ----
  23                 |     |   |                   |   |     |
                               --#2----..------..--
  24                 |  G  |    G  | |     | |  G  |   |     |
                                                       ------
  25                 |     |       | |     | |     |
                     --------------  ------  ------
  26

```

---

## 7. Reference

### 7.1 Weapons, shields and armour

"Classes" uses **F**ighter / **P**riest / **W**izard. "Hands": light items fit either hand,
one-handed weapons only the right, two-handed weapons the right with nothing else. "How to get"
assumes a reset shop (7.4).

| Weapon | Hands | Damage | Classes | Price | How to get |
|---|---|---|---|---|---|
| Dagger | light | 1d4 | F W | 5 | Shop |
| Staff | two-handed | 1d6 | F P W | 10 | Shop |
| Mace | one-handed | 1d7 | F P | 15 | Shop |
| Short Sword | light | 1d8 | F | 20 | Shop |
| Long Sword | one-handed | 2d4 | F | 30 | Shop |
| Battle Axe | two-handed | 2d5 | F | 40 | Shop |
| Two Hand Sword | two-handed | 2d5 | F | 50 | Shop |
| Mangling Mace | one-handed | 2d5 + Stun 18% | F P | 3,000 | Shop (one only) |
| Striking Staff | two-handed | 2d5 | F P W | 2,500 | Altar guardians, Ground Level |
| Vampiric Sword | one-handed | 2d5 + self-heal 20% | F | 2,500 | Lich Fighter, Dungeon Level 1 |
| Active Axe | two-handed | 2d5 + Magic Missile 78% | F | 3,500 | Minotaurs, Dungeon Level 1 |
| Electroblade | one-handed | 2d6 + Lightning 20% | F | 5,000 | Ghost in the sealed room, Ground Level |
| Holy Sword | one-handed | 2d6 + Dispel Undead 30% | F | 7,000 | not found in this game's data |
| Gravedigger Axe | two-handed | 2d6 + Death Ray 26% | F | 5,000 | Gazebo demons, Ground Level |
| Bone Basher | two-handed | 2d6 | F P | 5,000 | not found in this game's data |
| Hell Dagger | light | 2d7 | F P W | 4,000 | not found in this game's data |
| Boom Blade | one-handed | 2d7 + Fireball 10% | F | 5,000 | not found in this game's data |
| Trident of Pain | two-handed | 2d7 + Flame Strike 78% | F | 2,010 | Demon Lord, Top Castle Level |
| Old Dark Sword | one-handed | 2d7 + Death Ray 31% | F | (see 9.2) | Death Knight, Dungeon Level 2 |

"Not found in this game's data" means the item exists in the program's item list but no shop stock,
chest, guardian or map square in Dark Designs I hands it out (it presumably belongs to the sequels).

| Shield | Block chance | Also attacks | Classes | Price | How to get |
|---|---|---|---|---|---|
| Spiked Shield | 6% | 1d4 | F | 35 | Shop |
| Shield | 12% | — | F P | 25 | Shop |
| Magic Shield | 21% | — | F | 2,000 | Shop (one only) |
| Bad Buckler | 12% | 1d7 | F | 4,500 | not found in this game's data |

| Armour | Soaks per hit | Classes | Price | How to get |
|---|---|---|---|---|
| Leather Armor | 1–2 | F P W | 20 | Shop |
| Chain Mail | 1–4 | F P | 50 | Shop |
| Plate Mail | 1–6 | F P | 100 | Shop |
| Full Plate | 1–7 | F | 250 | Shop |
| Magic Armor | 1–8 | F P | 3,000 | not stocked after a reset; not found elsewhere |

### 7.2 Usable items, rings and keys

| Item | Effect | Classes | Price | How to get |
|---|---|---|---|---|
| Healing Potion | Cure Light Wounds; survives 50% | all | 150 | Shop (99) |
| Extra Healing | Cure Serious Wounds; survives 96% | all | 500 | not found in this game's data |
| Cureall Potion | Cureall; survives 99.6% | all | 1,500 | Staff Room guardians |
| Recall Scroll | Word of Recall; survives 98% | P | 1,500 | Shop (8) |
| Paralyze Wand | Stun; survives 4% | W | 2,000 | not found in this game's data |
| Wand of Evil | Death Ray; survives 11% | W | 3,500 | not found in this game's data |
| Medusa Skull | stone gaze (4d6 vs INT); survives 20% | all | 7,000 | Medusa, Dungeon Level 1 |
| Speed Ring | DEX +4 while worn | all | 1,000 | Shop (2) |
| Strength Ring | STR +4 while worn | all | 2,000 | not found in this game's data |
| Key 1 / Key 2 / Key 3 | opens a matching lock; always used up | all | 10 | Mid Castle Giants / Dungeon Level 1 Warden / Dungeon Level 2 altar |
| The Staff | the quest item; **never use it** | all | — | Top Castle Level (20, 22) |

### 7.3 Monsters

All 44 monsters in the game's monster table *(from the game code)*. **Body** and **Gold** are dice
(capped at 99); XP is per monster before the ×4 ÷ party-size share. **Kind** matters for spells:
*undead* fall to Dispel Undead; *demons* (and anything with low PIE) to Banishment. **Class** is the
class the data gives the monster: fighter-class monsters add half their level to their damage, like
your fighters; the wizard- and priest-class ones are presumably the spellcasters (monster spell
choice was not traced). Attacks use the same dice rules as yours (4.3), plus STR − 15.

| Monster | Lvl | XP | Body | Gold | Kind | Class | STR | DEX | INT | PIE | Attacks | Armour |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| Kobold | 1 | 20 | 1d4 | 8 | humanoid | — | 5 | 16 | 7 | 8 | Dagger | Hide |
| Kobold Leader | 2 | 40 | 2d4 | 8d2 | humanoid | — | 16 | 16 | 7 | 8 | Short Sword | Thick Hide |
| Kobold Priest | 3 | 70 | 2d4 | 6d4 | humanoid | — | 10 | 14 | 16 | 8 | Staff | Thick Hide |
| Orc | 2 | 40 | 1d8 | 6d3 | humanoid | — | 14 | 10 | 7 | 8 | Long Sword | Thick Hide |
| Orc Chief | 3 | 70 | 2d8 | 6d5 | humanoid | — | 16 | 16 | 10 | 7 | Long Sword, Shield | Chain Mail |
| Goblin | 1 | 20 | 1d6 | 6d3 | humanoid | — | 10 | 12 | 8 | 8 | Mace | Hide |
| Wolf | 2 | 40 | 2d6 | — | beast | — | 13 | 12 | 3 | 10 | Bite | Thick Hide |
| Skeleton | 1 | 20 | 1d8 | 6d2 | undead | — | 12 | 12 | 8 | 3 | Long Sword | Chain Mail |
| Zombie | 2 | 40 | 2d8 | 6d5 | undead | — | 14 | 10 | 10 | 3 | Long Sword | Chain Mail |
| Ghost | 4 | 110 | 5d8 | 6d5 | undead | — | 10 | 19 | 10 | 3 | Big Claw ×2 | Chain Mail |
| Mummy | 5 | 160 | 6d8 | 6d18 | undead | — | 18 | 10 | 7 | 3 | Hard Bash ×2 | Thick Hide |
| Lich | 10 | 560 | 12d8 | 6d100 | undead | wizard | 18 | 18 | 18 | 4 | Claw ×2, Bite | Plated Hide |
| Lich Fighter | 10 | 560 | 14d8 | 6d50 | undead | fighter | 18 | 18 | 10 | 3 | Long Sword, Shield | Full Plate |
| Pixie | 3 | 70 | 2d8 | 6d15 | humanoid | — | 6 | 19 | 18 | 12 | Dagger, Shield | Hide |
| Bugbear | 4 | 110 | 3d8 | 6d6 | beast | — | 16 | 14 | 7 | 10 | Big Claw ×2, Bite | Thick Hide |
| Lizard Man | 3 | 70 | 3d8 | 6d4 | humanoid | — | 16 | 10 | 13 | 8 | Two Hand Sword | Scales |
| Manticore | 6 | 220 | 8d8 | 6d8 | beast | — | 18 | 18 | 7 | 10 | Big Claw, Big Bite, Spikes | Thick Hide |
| Minotaur | 6 | 220 | 8d8 | 6d16 | humanoid | — | 18 | 16 | 7 | 7 | Battle Axe | Plate Mail |
| Ogre | 4 | 110 | 4d8 | 6d8 | humanoid | — | 17 | 7 | 6 | 9 | Two Hand Sword | Thick Hide |
| Ogre Mage | 5 | 160 | 5d8 | 8d8 | humanoid | wizard | 18 | 12 | 16 | 10 | Long Sword | Thick Hide |
| Troll | 6 | 220 | 7d8 | 6d6 | humanoid | — | 17 | 16 | 8 | 8 | Big Claw ×2, Bite | Scales |
| Evil Fighter | 4 | 110 | 6d7 | 6d10 | humanoid | — | 16 | 12 | 10 | 5 | Long Sword, Shield | Plate Mail |
| Evil Cleric | 6 | 220 | 6d8 | 6d10 | humanoid | priest | 14 | 14 | 17 | 4 | Mace, Shield | Plate Mail |
| Evil Mage | 6 | 220 | 5d8 | 6d12 | humanoid | wizard | 10 | 16 | 17 | 5 | Dagger ×2 | Leather Armor |
| Gargoyle | 6 | 220 | 7d8 | 6d20 | beast | — | 17 | 18 | 4 | 5 | Big Claw ×2, Bite | Plated Hide |
| Iron Gargoyle | 8 | 370 | 9d8 | 6d35 | beast | — | 19 | 20 | 10 | 5 | Big Claw, Tail, Horn | Plated Hide |
| Ettin | 7 | 290 | 9d8 | 6d10 | humanoid | — | 19 | 10 | 7 | 7 | Hard Bash ×2 | Thick Hide |
| Giant | 9 | 460 | 12d8 | 6d20 | humanoid | — | 20 | 10 | 8 | 8 | Two Hand Sword | Chain Mail |
| Golem | 9 | 460 | 14d8 | — | construct | fighter | 22 | 10 | 10 | 6 | Hard Bash ×2 | Shell & Scales |
| Basilisk | 7 | 290 | 8d8 | 6d15 | beast | — | 16 | 10 | 3 | 10 | Big Bite, Gaze | Scales |
| Medusa | 9 | 460 | 18d8 | 6d30 | humanoid | wizard | 10 | 18 | 16 | 6 | Claw ×2, Gaze | Hide |
| Evil Unicorn | 7 | 290 | 8d8 | 6d10 | humanoid | — | 18 | 18 | 12 | 18 | Bash ×2, Horn | Thick Hide |
| Fire Elemental | 8 | 370 | 8d8 | — | beast | — | 16 | 18 | 12 | 10 | Hard Bash ×2 | Thick Hide |
| Air Elemental | 7 | 290 | 8d8 | — | humanoid | — | 12 | 20 | 16 | 10 | Hard Bash ×2 | Shell & Scales |
| Water Elemental | 7 | 290 | 7d8 | — | beast | — | 10 | 13 | 10 | 10 | Hard Bash | Shell & Scales |
| Earth Elemental | 8 | 370 | 11d8 | — | beast | — | 20 | 10 | 12 | 10 | Hard Bash ×3 | Plated Hide |
| Quasit | 5 | 160 | 4d8 | 6d8 | demon | — | 10 | 17 | 16 | 3 | Claw ×2, Bite | Shell & Scales |
| Imp | 4 | 110 | 4d8 | 6d7 | demon | — | 10 | 18 | 10 | 4 | Claw ×2, Tail | Scales |
| Hellhound | 6 | 220 | 6d8 | — | demon | — | 18 | 18 | 7 | 3 | Claw ×2, Big Bite | Thick Hide |
| Ice Demon | 10 | 560 | 15d8 | 6d50 | demon | — | 20 | 16 | 18 | 1 | Tail, Horn, Big Bite | Plated Hide |
| Flame Devil | 10 | 560 | 19d8 | 6d70 | demon | — | 24 | 22 | 10 | 1 | Hard Bash ×2, Huge Bite | Plated Hide |
| Death Knight | 10 | 560 | 14d8 | 6d10 | undead | fighter | 20 | 18 | 14 | 4 | Two Hand Sword ×2 | Full Plate |
| 3-Headed Hydra | 10 | 560 | 20d8 | 6d100 | beast | — | 22 | 12 | 17 | 8 | Huge Bite ×3 | Shell & Scales |
| Demon Lord | 10 | 560 | 20d8 | 6d200 | demon | — | 22 | 22 | 18 | 3 | Battle Axe ×2, Huge Bite | Plated Hide |

The "chaos avatars" of the story never appear: the engine can reflect spells off one, but there is no
such creature in this game's tables. Elementals are listed as beasts or humanoids in the data — no
spell treats them specially.

**Wandering monsters by level.** Each random encounter picks one of the level's eight mixes at
random; within a mix, the first-named monster tends to come in the largest numbers:

| Level | Mixes |
|---|---|
| Ground | Kobolds + Kobold Leaders (± Priest) · Wolves + Goblins · Orcs + Orc Chiefs (± Ogre) · Skeletons, Zombies, Ghosts · Pixies + Imps · Ogres + Ogre Mage · Bugbears + Evil Fighters |
| Mid Castle | Skeletons/Zombies/Ghosts/Mummies (two mixes) · Hellhounds + Imps · Orcs, Orc Chiefs, Evil Cleric · Ogres + Ogre Mages · Trolls + Manticores · Wolves + Bugbears · Hellhounds |
| Top Castle | Mummies + Lich Fighters · Ghosts + Liches · Quasits + Imps · Hellhounds (± Lich Fighters) · Air Elementals · Mummies + Liches · Trolls + Evil Fighters |
| Dungeon 1 | Lizard Men + Basilisks · Trolls + Bugbears · Ogres, Ogre Mages, Ettins · Manticores + Evil Fighters · Evil Fighters/Clerics/Mages · Earth Elementals · Bugbears + Goblins · Evil Fighters |
| Dungeon 2 | Evil Fighters/Clerics/Mages · Evil Fighters, Manticores, Hellhounds · Evil Fighters, Clerics, Liches · Evil Fighters + Mummies · Hellhounds, Imps, Quasits · Ogres + Ogre Mages · Ghosts + Hellhounds · Quasits |

### 7.4 Shop stock after a reset

The shop lists only items it has in stock, and selling never adds to the stock. After Ctrl-R the
stock is set to:

| Stock | Items |
|---|---|
| Unlimited (999) | Dagger, Staff, Mace, Short Sword, Long Sword, Battle Axe, Two Hand Sword, Shield, Spiked Shield, Leather Armor, Chain Mail, Plate Mail, Full Plate |
| 99 | Healing Potion |
| 8 | Recall Scroll |
| 2 | Speed Ring |
| 1 | Magic Shield, Mangling Mace |
| 0 (not sold) | everything else — Magic Armor, all keys, the other potions, wands and rings |

If your copy's shop shows a different list (for example keys), it was not reset.

### 7.5 Chests and guardians per level

| Level | Chests | Secret doors | Guardian groups | Unique items |
|---|---|---|---|---|
| Ground | 5 | 3 | 28 | Electroblade, Striking Staff, Gravedigger Axe |
| Mid Castle | 6 | 5 | 16 | Key 1 |
| Top Castle | 9 | 1 | 16 | Trident of Pain, Cureall Potion, **the Staff** |
| Dungeon 1 | 14 | 5 | 19 | Key 2, Medusa Skull, Active Axe, Vampiric Sword |
| Dungeon 2 | 8 | 3 | 17 | **Key 3**, Old Dark Sword |

---

## 8. Tips & strategy

- **Save with Q before every guardian room** and before the Staff Room. A total party kill dumps you
  to DOS.
- **Free healing:** heal with the priest's spells, walk out of the gate (8 steps from the start),
  and your magic is full again on arrival. Then **G** back in. The manual hints at this.
- **Dexterity is armour.** At DEX 18 half of all blows miss; a Speed spell (+1d6) or Speed Ring (+4)
  pushes that to 70–85%. Stunned characters cannot dodge — kill monster casters early.
- **Intelligence keeps you from being turned to stone.** Put your highest-INT characters in front
  against Medusas and Basilisks, or leave them to spells from the back.
- **Banishment is the priest's best attack spell** against everything with Piety 3 or less: all
  demons and devils, Hellhounds, the undead, Evil Clerics and the Lich (10d6–14d6 + level).
- **Fireball and Flame Strike** scale with level: weak early, the answer to the Church of Sharadam
  and the barracks groups later.
- **Buy the Battle Axe, not the Two Hand Sword** — same 2d5, 10 gold cheaper.
- **Two shields** (one in each hand) each get a block roll, but a character with no weapon cannot
  attack; it is a stopgap for a wounded fighter, nothing more.
- **Healing Potions are coin flips** (50% to survive a use). Recall Scrolls and Cureall Potions
  almost never break — they are the consumables worth money.
- **A smaller party levels faster** (XP is ×4 ÷ party size), but four characters survive far better.
- **Dead characters of level 1–2 are cheap to raise** at the temple (only the missing Body); from
  level 3 it costs 100 gold per three levels.
- **Mind the map file.** Chests you opened and items you took on a level are written to that level's
  file the moment you leave it, but your characters are only written when you press Q. Die after
  leaving a level without saving and the loot from it is gone for good. Press Q after every haul.
- **Keep keys and the Staff in a slot you will not mistake.** "Use" on the wrong door or the wrong
  item wastes them for ever.

---

## 9. Cheats & exploits (no trainer needed)

Tags: **[Verified]** = confirmed by two independent sources, or by this repository's own analysis of
the game's program and data files; **[Reported]** = one source only. Almost every entry here comes
from the game's own files or its manual. A second research pass searched the web for cheats and
walkthroughs and found no published cheat list. The CRPG Addict's play-through and its reader
comments mention no cheat keys, and **no player report of the `!` and `$` shop keys below was
found** (see section 10). Entries that were read out of the code but not tried in a running game
say so.

### 9.1 Built-in cheat codes, debug modes and launch switches

**Equipment shop "max character" key — `!`** **[Verified — found in the game code; not play-tested]**
Version: the DOS `DARKDES.EXE` covered by this guide (76,112 bytes, LZEXE-packed).
1. In town press **E** (Equipment shop) and choose any party member.
2. At *(B)uy or (S)ell equipment?* press **!** (Shift+1 on a US keyboard).
3. At *Select party member (1-4):* press the number of the character to boost.

That character's Strength, Dexterity, Constitution, Intelligence and Piety become **99**, level
**30**, maximum Body and maximum Magic **99**, gold **10,000**, and the next-level threshold
999,999 (experience itself is untouched). Current Body and Magic are not raised: heal at the temple
(cheap — only the missing points) and step into the castle and back out to fill Magic. The code is a
leftover developer routine; the repository's reverse-engineering notes already identified it as the
game's "built-in max-character routine", and its trainer uses the same target values.

What it means in play: DEX 99 dodges every blow that is not against a stunned character, INT 99 makes
you immune to Stun, Death Ray and stone gazes, STR 99 adds 84 damage to every hit. It does not
protect against damage spells. Fighters get 99 Magic but still cannot cast.

**Equipment shop "+1,000 gold" key — `$`** **[Verified — found in the game code; not play-tested]**
Same place: **E**, choose a party member, then press **$** (Shift+4) at *(B)uy or (S)ell
equipment?*. That member gains 1,000 gold and you are returned to the town menu. Repeat as often as
you like, but **stop below 65,535**: gold is a 16-bit number and wraps round to almost nothing.

**Ctrl+R at the title screen — reset the dungeon** **[Verified — manual + game code]**
Documented in the manual (with a warning). After a Y/N prompt it deletes every character that has
not won, empties the party, restores all five levels (chests, items, the Staff, Key 3, locks, secret
doors, guardians) and resets the shop stock (7.4). Useful only to start a completely fresh game.

**Command-line switches:** none are documented in the manual, and none were found. The only
documented switch-like option is Ctrl+S (sound on/off).

### 9.2 Gameplay exploits and bugs

**Free healing through the gate** **[Verified — manual + game code]**
Magic is refilled every time the party arrives in town, and the castle gate is eight steps from
town. Cast all your healing, walk out, walk back in with **G**: full Body for no gold. The manual's
own temple description suggests it.

**Selling the Old Dark Sword wraps your gold round** **[Verified — found in the game code; not
play-tested]**
The Old Dark Sword's list price is 32,768, which the game's arithmetic treats as −32,768. Selling it
"pays" half that, −16,384, added to a 16-bit purse: a seller holding **less than 16,384 gold ends up
with 49,152 more** (100 gold becomes 49,252); a seller holding more simply loses 16,384. You lose the
sword — the best weapon in the game, and the shop never sells it back — so treat it as a one-off
cash injection near the end. If it is readied, ready something else in that hand first (*You are
currently using it!*). The shop's *Available gold* line shows the result. Keep the seller below
65,535 afterwards.

**Run past guardians** **[Verified — game code]**
Running away works two times in three regardless of the party's stats, steps you back one square,
and leaves the guardian group in place. Groups you do not need (the prison cells, the gazebo) can be
skipped this way; groups standing in a corridor you must use cannot.

**The Mid Castle edge as a fire exit** **[Verified — map data + game code]**
Walking east through the hole in the throne room's wall onto (24, 15–18) drops the party to the
same square on the Ground Level — the courtyard east of the keep — at a cost of 2d6 Body to each
member. It is the fastest way out of the Mid Castle Level without Word of Recall.

**Two Hand Sword versus Battle Axe** **[Verified — game code]**
Damage 11 and damage 10 both roll 2d5, so the cheaper axe is strictly as good. Not a bug as such, but
an easy 10 gold.

**Grinding random encounters** **[Reported — CRPG Addict]**
The CRPG Addict notes that you can turn on the spot to grind random encounters. Combined with
saving anywhere, that is why he found the game easy to overpower. The cheapest place to do it is
next to the gate, so you can walk out to town to heal (above).

**Levelling beyond 16** **[Verified — game code; impractical]**
From level 16 the next-level threshold stays at 999,999. Once a character's XP passes it, *every*
victory grants another level (and more Body and Magic). Reaching a million XP is not realistic in
normal play; with the `!` key it is irrelevant.

### 9.3 Save and file tricks

**Save anywhere with Q** **[Verified — game code; the manual calls Q "quit"]**
**Q** in the castle saves the party, its position and the current level, then asks whether to keep
playing; restarting the game puts you back on the same square. Save before every guardian room, the
Staff Room and any key use. If the whole party falls, the game quits to DOS and you restart from the
last Q.

**Back up all six files** **[Verified — repository file-format analysis]**
A complete save consists of `DDCHARS.DAT` (exactly 1,224 bytes = 144-byte header + 15 × 72-byte character
records holding attributes, vitals, gold, status at `+0x3D`, 4 readied items, and 10 carried pack items)
plus `DDMAP1.DAT`–`DDMAP5.DAT` (each exactly 12,648 bytes, read verbatim into memory: 32×32×4 wall grid at
`0x0000`, 32×32 event code array at `0x1000` with bit 7 = mapped, text index tables, and 127 forty-byte
description lines). Copy all six files to a backup folder in DOS or Windows. Restoring only some of them
mixes two points in time — which can be used on purpose:

**Respawning guardians, chests and keys** **[Verified — follows from the repository's file-format
analysis; not play-tested]**
Each level's map records which guardian groups are beaten, which chests are open and whether Key 3 /
the Staff were taken (the game marks looted chests and items by retiring event codes to `0xF7` and `0xF8`
in the 32×32 contents array); the character file records what your characters carry. Copy the five
`DDMAP` files before a raid, take the loot, press **Q**, quit, and copy the old `DDMAP` files back:
your characters keep everything, and the guardians, chests and items are back. That is the only way
to get a second Key 3, a second Electroblade, more Cureall Potions or another round of chest gold
without editing anything. (Doors you unlocked are re-locked too.)

**Re-roll and recycle characters** **[Verified — manual + game code]**
Character creation re-rolls for free with **R**, without limit (2.2). **D**elete and re-create
weak characters at will; only gold and gear are lost.

**Difficulty and speed** **[Verified — game code]**
There is no difficulty setting. The game waits for keypresses, so DOSBox cycles make little
difference; press a key to skip combat messages. Ctrl+S turns the sound off.

For direct memory/save editing, see the [Dark Designs I trainer](../DarkDesigns1Trainer/README.md).

---

## 10. Sources

**Local material (primary)**

- `DARKDES.TXT` — the game's own instructions (title, story, controls, spells, hints, the "cross"
  riddle), shipped with the game (Big Blue Disk "Fun 'N Games" text).
- The game files `DARKDES.EXE`, `DDCHARS.DAT`, `DDMAP1–5.DAT`: the item table, monster table, shop
  stock, map files (walls, square codes, room descriptions, guardian tables, loot and wandering
  monster lists) and the program's combat, magic, shop, temple, levelling and reset code were read
  directly for this guide, using the unpacked executable and tooling from the repository's
  reverse-engineering work.
- This repository's trainer: [README](../DarkDesigns1Trainer/README.md),
  [reverse-engineering notes](../DarkDesigns1Trainer/docs/ReverseEngineering.md) (executable
  unpacking, character file, item "potency" survival odds, the creation dice measured over 2,000
  live rolls, the map format verified against a running game) and the earlier
  [strategy guide](../DarkDesigns1Trainer/docs/StrategyGuide.md), plus its game-knowledge code
  (`ItemBook`, `SpellBook`, `MapFormat`).

**Web**

- Wikipedia, "John Carmack" — game credits (*Dark Designs: Grelminar's Staff*, 1990; *II: Closing
  the Gate*, 1990; *III: Retribution*, 1991; Softdisk): <https://en.wikipedia.org/wiki/John_Carmack>
- Web research for this guide was very limited: the session's web-search budget was already used up
  when this guide was written, and MobyGames refused automated access. No cheat list, walkthrough or
  FAQ for this game could be consulted, so sections 4–9 rest on the game's own files and manual.
  Anything a published source says that is not here was simply not available to check.
- **Second research pass.** One web search for cheats, walkthroughs and reviews found no cheat list
  and no walkthrough. These pages were read:
  - The CRPG Addict, "Game 133: Dark Designs I: Grelminar's Staff (1990)", with its reader comments
    (release years, the win in about five hours, encounter grinding, the Key 3 bedroom door, the
    Apple II Medusa Skull report):
    <https://crpgaddict.blogspot.com/2014/01/game-133-dark-designs-i-grelminars.html>
  - Catacomb wiki, "Dark Designs" (Apple II first, DOS ports, *Big Blue Disk* #52, February 1991;
    Apple II wire-frame graphics): <https://catacomb.miraheze.org/wiki/Dark_Designs>
  - Neither page mentions the `!`/`$` shop keys or a second Key 3.

**Corrections to the earlier per-trainer strategy guide** (worth knowing if you read it):

- It says to buy keys at 10 gold each; a reset shop stocks none (7.4).
- Its "Using the Staff at the Gate" step does not apply to this game — and using the Staff destroys
  it (5.1).
- Its monster list omits the Orc and the Imp, lists a "Chaos Avatar" that has no entry in this game's
  monster table, and its per-level monster groupings are not taken from the game data (see 7.3).
- Its route to the Staff does not mention the two Key-3 doors on the way (5.1).

**Confidence legend**

| Marker | Meaning |
|---|---|
| *(from the game code)* / [Verified — game code] | Read directly from the game's program or data files; numbers exact, behaviour inferred from the code |
| [Verified — manual + game code] | Stated in the manual and confirmed in the code |
| measured | Observed in the running game (creation dice, map/position decoding — via the trainer's live tests) |
| not play-tested | Derived from the code or file format but not tried in a running game |
