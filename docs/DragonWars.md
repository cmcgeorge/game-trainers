# Dragon Wars — Clue Book & Strategy Guide

*Interplay Productions (programmed by Rebecca "Burger Becky" Heineman) / Interplay Productions, distributed by Activision, 1989 · Covers: the IBM PC DOS version (`DRAGON.COM` + `DATA1`/`DATA2`) running under DOSBox, including the DOSBox-bundled digital re-releases*

> **Spoiler levels.** Sections 1–4 are spoiler-light. Section 5 (Walkthrough) and the maps are full spoilers. Sections 7 and 9 name item locations and quest solutions, so treat them as spoilers too.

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
| **Setting** | Dilmun, an archipelago on the water-world Oceana (the islands of Forlorn, Sun, Lansk, Quag, King's Isle, the Isle of the Damned, Salvation, Rustic and the Eastern Isles, plus the Magan Underworld beneath them) |
| **Genre** | First-person, turn-based party CRPG in the Bard's Tale mould (it began life as a Bard's Tale sequel) |
| **Party** | Up to **4 created characters + 3 recruited NPCs or summoned creatures = 7 slots** |
| **Character system** | No classes and no dice-rolled stats: you spend **character points (CP)** on 5 attributes and 27 skills |
| **Goal** | Escape the prison-city of Purgatory, gather allies and relics across Dilmun, defeat the sorcerer **Namtar, the Beast from the Pit**, and cast his body into the pit of the Magan Underworld |
| **Saves** | One save slot, stored in the file `DATA1` |

**Premise.** Your party arrives at Dilmun as pilgrims, is stripped of everything at the harbour and dumped naked into Purgatory. Namtar has made himself the power behind King Drake of Kingshome, outlawed magic, and is waging war on the island city-states. You start with nothing — not even a weapon — and work outward from Purgatory, recovering lost magic from the three missing Master Mages (Lanac'toor of High Magic, Zaton of Druid Magic, Mystalvision of Sun Magic) and finally taking on Namtar on Nisir, the Mountain of Salvation.

**What kind of game it is.** Exploration is square-by-square in a 3D window with an automap. Most puzzles have several solutions — a skill, a spell, an attribute check, an item, or simply a fight. The world is non-linear: many areas can be visited in almost any order, and the game is happy to let you wander somewhere you are not strong enough to leave. **Back up your save often** (see 9.3).

**Version notes.**
- The game shipped for Apple II, Commodore 64, Apple IIGS, Amiga and IBM PC (all 1989–90), and later for the NES/Famicom, PC-98 and X68000. This guide follows the **DOS** release. Map locations differ on the NES version, and the Amiga has different controls (F-key macros with an on-screen prompt, gold not taking an inventory slot) according to players' reports.
- On the PC the Old Dock statue hides an "IBM PS/2"; on Apple versions the same item is an Apple computer. It behaves identically.
- **DragonJars** (by Ben Cordes, the author of the most complete walkthrough) is a Java re-implementation of the engine that runs the PC data files, is save-compatible, shows paragraphs automatically, displays maps, adds Ctrl+B "auto-bandage", and fixes several original bugs (listed in 9.2). Everything in this guide describes the **original** DOS engine unless stated otherwise.

**Running it today.**
- The PC game is three files that matter: `DRAGON.COM`, `DATA1` and `DATA2`. Current digital releases are the DOS game bundled with DOSBox (the DragonJars author notes the Steam and GOG builds' data files were reassembled but behave the same).
- In plain DOSBox: mount the folder, run `DRAGON`. The first launch runs the configuration program automatically; run `DRAGON CONFIG` to change graphics/sound/mouse settings later, and press **S** on its main screen to save your choices.
- A mouse is supported for menus and character selection.
- **Copy protection** is the printed **paragraph booklet** at the back of the manual: the game regularly says "read paragraph #N" and much of the story and many clues live only there. No other copy-protection check is mentioned by the manual, the reference card or the walkthroughs. Get a copy of the manual (see Sources). Beware: the booklet deliberately contains **fake paragraphs** that are never referenced by the game — reading ahead can mislead you. The full list of fakes is in 7.10.

---

## 2. Getting started

### 2.1 The default party

On a first start the game offers four ready-made characters. Their opening statistics (read from a live game by this repo's trainer harness) are:

| Name | Sex | STR | DEX | INT | SPR | Health/Stun | Power | AV/DV |
|---|---|---|---|---|---|---|---|---|
| Muskels | M | 21 | 20 | 10 | 10 | 16 | 0 | 5/5 |
| Theb | M | 14 | 24 | 10 | 10 | 14 | 0 | 6/6 |
| Elendil | M | 10 | 16 | 12 | 14 | 12 | 28 | 4/4 |
| Cheetah | F | 11 | 12 | 16 | 13 | 13 | 26 | 3/3 |

You can **B**egin with them, **R**ename them, or **D**elete some or all and **C**reate your own (creation is only possible when the party has 3 or fewer characters, and only at the start of a game — never in a continued game).

### 2.2 Creating characters

Every new character starts with **10 in each attribute, no skills, and 50 CP**. You don't have to spend everything — unspent CP can be saved for later (for example, to afford a magic school). Every level-up grants **+2 CP** (press **X** to spend them).

**Attribute costs (CP per +1):**

| Attribute | Cost | What it does |
|---|---|---|
| Strength (STR) | 1 | Weapon requirements; +1 damage per 5 points above a weapon's requirement; moving rocks, statues and loose walls |
| Dexterity (DEX) | 2 | **AV and DV both = DEX ÷ 4**; missile-weapon requirements; combat initiative |
| Intelligence (INT) | 1 | Replaces DEX when computing AV for attack spells (INT ÷ 4); some puzzle checks |
| Spirit (SPR) | 2 | **Maximum Power = 2 × SPR**; some checks (praying to Irkalla, waking Enkidu) |
| Health | 2 | Maximum Health; maximum Stun equals maximum Health |

**Skill costs** (where two numbers are given, the first buys rank 1 and the second each further rank):

| Skill | Cost | Use |
|---|---|---|
| Arcane Lore, Cave Lore, Forest Lore, Mountain Lore, Town Lore | 1 | Extra knowledge and paragraphs; Arcane Lore is needed to steer the Transportation Nexus and to use the Well of Souls |
| Bandage | 2 | Out of combat, heals a character up to **10 + rank** Health. The most important skill in the game |
| Climb | 1 | Wells, cliffs, holes and rubble |
| Fistfighting | 1 | Unarmed AV bonus **and** damage (see 7.5) |
| Hiding | 2 | Sneaking past guards; must be used before combat |
| Lockpick | 2 | Doors (pass/fail by rank) and chests (odds, see 4.9) |
| Pickpocket | 1 | Lifting items from unwary NPCs |
| Swim | 1 | Crossing rough water without damage |
| Tracker | 1 | Following tracks — several are shortcuts that skip traps or fights |
| Bureaucracy | 1 | Talking your way past officials, guards and suspicious townsfolk |
| Low Magic | 5 / 2 | Required before **any** other magic school |
| High Magic, Druid Magic, Sun Magic | 10 / 2 | Access to the school; each rank adds +1 to spell AV and raises the variable-Power cap (2 × rank) |
| Axes, Flails, Maces, Swords, Two-Handers, Bows, Crossbows, Thrown Weapons | 2 | +1 hidden AV per rank with that weapon class |
| Merchant | — | Exists in the code and a few scripts test it, but it is not offered on the skill screen |

*Costs are from the decompilation-based walkthrough by Ben Cordes; attribute costs also appear on the official reference card.*

### 2.3 Recruitable NPCs

NPCs always join at the same level and stats, no matter when you collect them. A party can hold three.

| NPC | Where | Level | STR/DEX/INT/SPR/Health | Skills | Notes |
|---|---|---|---|---|---|
| **Ulrik** | Purgatory tavern (north-east) | 3 | 20 / 17 / 8 / 14 / 15 | Cave Lore 3, Swim 1, Axes 3 | Strong front-liner; comes with Hand Axe and Leather Armor |
| **Louie** | Slave Camp tavern | 2 | 14 / 16 / 16 / 16 / 15 | Hiding 2, Pickpocket 2 | Good hybrid; wrestle Enkidu with him for Druid Magic. Lost if you massacre the camp or arrive distrusted without Bureaucracy |
| **Valar** | Icarian Triumph tavern, Phoebus (north-east) | 2 | 11 / 14 / 18 / 16 / 19 | Low Magic 1, Sun Magic 1 | Knows all Low Magic plus S:Sun Stroke, Heal, Armor of Light, Guidance |
| **Halifax** | Brews Brothers tavern, Freeport | 6 | 21 / 18 / 14 / 14 / 23 | Arcane Lore 2, Cave Lore 3, Climb 1, Swim 2, Maces 3 | Arrives very late; useful mainly as a spare Arcane Lore user |

Dismissing a character (**D**) deletes them permanently, with everything they carry.

### 2.4 Recommended builds

The game rewards specialists. A party that works well:

- **Two fighters, two casters**, then add Ulrik, Louie (or Valar) and Valar for seven.
- Give **one character Bandage and keep raising it** so that 10 + Bandage stays at or near your fighters' maximum Health. Free full healing after every fight means you rarely spend Power on healing.
- **Lockpick:** one rank is practically mandatory, rank 3 opens nearly everything that matters, rank 4 opens a couple of optional doors.
- **Climb 1** on someone (the Mystic Wood well into the Underworld needs it).
- **Arcane Lore 1** on someone — without it the Transportation Nexus throws you to a random destination.
- **Low Magic 1 on the fighters too** (5 CP) — L:Mage Fire gives everyone a 30' attack, and Low Magic is the gate for the powerful Miscellaneous spells (M:Zak's Speed, M:Kill Ray).
- **High Magic** is the only school you can't get any other way than by building it, and it is needed for the Magic College trials and one Nisir shortcut. **Druid Magic** can be obtained free by wrestling Enkidu. **Sun Magic** comes with Valar; the best area spell in the game (S:Inferno) is Sun Magic, so a few ranks of it pay off.
- **STR:** 16+ gives you a chance in Enkidu's wrestling match and lets you use all flails; 17 all swords; 18 most axes and maces plus most STR puzzles; 24 moves one late statue.
- **DEX 20** is a good target for fighters (+5 AV/DV). Healers can be left at low DEX so their group heals land at the *end* of a round.
- Skip the other Lore skills, Pickpocket and Swim — NPCs supply them and they matter only once or twice.

A sample starting party from the Cordes walkthrough:

| Character | Attributes | Skills at creation |
|---|---|---|
| Fighter | STR 19, DEX 20, INT 10, SPR 10, Health 15 | Low Magic 1, Climb 2, Lockpick 2 |
| Medic | STR 16, DEX 20, INT 10, SPR 10, Health 15 | Low Magic 1, Bandage 4, Tracker 1 |
| Druid | STR 12, DEX 12, INT 13, SPR 19, Health 13 | Low Magic 1, Druid Magic 1, Arcane Lore 1, Bureaucracy 1 |
| High mage/archer | STR 16, DEX 20, INT 10, SPR 10, Health 15 | Low Magic 1, High Magic 1 |

### 2.5 Importing Bard's Tale characters

The DOS version can import characters from **The Bard's Tale I** (`*.TPW` files) and **The Bard's Tale II** (`*.TW` files) with the `DWTRAN` utility on Disk One (the C64 and Apple versions also accept Bard's Tale III). Copy the character files into the Dragon Wars directory, run `DWTRAN`, and follow the prompts. Importing **erases any existing characters and saved game**. Imported characters lose their magic items and most of their power and spells, and receive **12 CP** to distribute with **X** once the game starts.

### 2.6 Your first hour

1. Walk the starter party around Purgatory to learn combat — the city is a safe(ish) training ground.
2. Fight the Drunks outside the north-east tavern and recruit **Ulrik**.
3. Use the **Arena** for free gear (equip it immediately), then the **Black Market** to buy Scale Armor (see 9.2 for a gold trick).
4. Collect the free **Low Magic** scrolls from the Magic Shoppe in the west and read them with **U**se.
5. Recharge Power at the pool in the south; beat the Humbaba for $1000.
6. By level 4–5 you are ready to leave. Save first, and back up `DATA1`.

---

## 3. Controls

### 3.1 Movement

| Key | Action |
|---|---|
| **I** | Step forward |
| **K** or ↑ | Kick forward: step through/open the door ahead, or try to smash a concealed door in the wall in front of you |
| **J** or ← | Turn left |
| **L** or → | Turn right |
| ↓ | Turn around (180°) |

### 3.2 Command keys (exploration)

| Key | Action |
|---|---|
| **1–7** | View a character (General overview — equip/trade/drop items and gold; Abilities; spell lists per school) |
| **C** | Cast a spell (caster → school → Combat/Heal/Misc → spell; variable spells ask for Power) |
| **U** | Use an **I**tem, **S**kill (Lore / Knowledge / Ability) or **A**ttribute |
| **X** | Experience screen — spend CP. Also re-open it after attribute boosts to refresh derived stats |
| **O** | Change marching order |
| **D** | Dismiss a character (permanent!) |
| **S** | Save game (one slot) |
| **Q** | Quit to DOS (save first) |
| **?** | Automap (scroll with I/J/K/L or arrows) |
| **Ctrl+S** | Combat sound on/off |
| **Alt+F1 … Alt+F10** | Record a macro of up to 32 keystrokes on that F-key; press Alt+same F-key again to finish. **F1–F10** replays it. Macros are not saved with the game |
| **Esc** / Space | Back out of a menu; at "press ESC" prompts Space also works |
| ← / → in combat | Slow down / speed up combat messages; any key skips to the next message |

At the title/roster screen: **B** begin a new game, **C** continue the saved game (or create a character on a fresh roster), **D** delete, **R** rename, **V** view.

### 3.3 Combat menu

Each round you choose a party action, then (in Fight or Quick Fight) an order for each character.

| Party action | Effect |
|---|---|
| **F**ight | Full set of individual orders |
| **Q**uick fight | Fewer options (no Block, no Move, no burst/auto fire) but faster |
| **R**un | Everyone tries to flee (−2 DV) |
| **A**dvance | Whole party closes 10' (−2 DV) |

| Individual order | Modifier | Notes |
|---|---|---|
| **A**ttack → **A**ttack / **M**ighty / **D**isarm | Mighty −4 AV, +1d4 damage; Disarm −3 AV, −1 DV | Disarm does 1 damage and makes the foe waste a turn picking up its weapon (some monsters are immune without telling you) |
| Fire mode **S**ingle / **B**urst / **F**ull auto | — | Burst (3 shots) on Tri-Cross and Gatlin Bow; full auto (whole quiver) on the Gatlin Bow only |
| **D**odge | +3 DV | Against everyone, for the round |
| **B**lock | — | Cancels the first melee attack against you; needs a readied melee weapon; Fight mode only |
| **C**ast | — | Pick school, type, spell, target |
| **U**se item | −2 DV | Potions, wands, Dragon Stones, spell-casting weapons and armour |
| **N**ew weapon / **L**oad ammo | −1 DV | |
| **R**un | −2 DV | Individual flight |
| **M**ove **A**head / **B**ehind | −1 / +1 DV | Swaps places in the order; Fight mode only |

---

## 4. How the game works

### 4.1 Health, Stun and death

- Every party member has **Health** (orange/purple bar) and **Stun** (green bar). Most hits remove Stun at full value and Health at half value; some attacks are Stun-only, Health-only, or ignore armour.
- At 0 Stun you are knocked out; at 0 Health you are **dead**. Incapacitated characters drop to the back of the marching order at the end of the round.
- **Stun refills completely after every battle.** Health does not — use Bandage (free, unlimited, out of combat only), healing spells, potions, healers ($4 per point; using one pools all party gold on your first character), or the campfire in the Slave Camp.
- Healing magic restores Stun as well as Health and can revive a stunned character mid-round. A heal targets a **slot**, not a person — if characters swap places before it resolves, it lands on whoever is now in that slot.
- Death is effectively permanent. Resurrection exists (the **Well of Souls**, reached only through the Necropolis, with Arcane Lore), but it is a long, dangerous trip. Reloading is almost always the better answer.

### 4.2 Hitting and being hit

- **To hit:** roll 1d16+2; the attack lands if the roll is ≤ **13 + attacker's AV − defender's DV**. A natural 3 always hits, an 18 always misses. Each +1 AV is worth about 6% more hits.
- **Your AV** = DEX ÷ 4 + weapon modifier + armour penalties + **weapon-skill ranks** (skill ranks are not shown on the character screen but do count) + spells + combat-action modifiers.
- **Spell AV** = INT ÷ 4 + magic-school ranks. Attack spells that "miss" still do **half damage**.
- **Damage:** weapon die (+1d4 for Mighty Blow) **+1 per full 5 points of STR (or DEX, or the listed skill) above the weapon's requirement**. Missile weapons get no attribute bonus (ammunition has no requirement); the quiver/bolts determine damage and the bow determines range.
- **Armour Class reduces damage** by 1 per point per hit — it does **not** make you harder to hit. Heavy armour lowers AV. With AC 20+, ordinary blows often do nothing.
- **Initiative:** each combatant rolls 1d10+1 + DEX every round; ties go to the party.
- **Range:** encounters start at a distance. Only slots 1–4 can melee (and be meleed); missiles and spells work from any slot. Some melee weapons have **reach** (Lance Sword 20', Throw Mace 30', Axe of Kalah 50', Dragon Tooth 60') and simply attack at range.
- When you strike a monster group, damage goes to the first un-hit member; once every member has been hit, the cycle restarts.
- Enemies decide whether to advance only on their own turn, so choosing **Fight** at 20' is usually better than choosing **Advance**: whoever acts after the monsters close in gets a free attack.

### 4.3 Experience and levels

Experience is shared equally among living (including stunned) characters at the end of each battle. The counter resets to 0 at each new level; the amounts needed are:

| Next level | XP needed | Next level | XP needed |
|---|---|---|---|
| 2 | 100 | 8 | 2,800 |
| 3 | 300 | 9 | 3,600 |
| 4 | 600 | 10 | 4,500 |
| 5 | 1,000 | 11 | 5,500 |
| 6 | 1,500 | 12 and every level after | 6,600 |
| 7 | 2,100 | | |

(The formula is 50 × N × (N+1) to go from level N to N+1, capped at 6,600.) A complete game typically ends around level 12–13. Story XP rewards (usually 500) are only converted into levels when the *next* battle ends.

Permanent boosts outside levelling: **+5 CP** from the Leap of Faith in Irkalla's Realm (once per new game, see 9.2), **+3 STR/DEX/INT/SPR** from the Universal God in Salvation (once per character), **Druid Magic 2 + seven spells** from Enkidu (once per character).

### 4.4 Magic

- **Learning:** spells are learned only from **scrolls** (or a few NPC grants). **U**se a scroll; if the reader has the right school, they know the spell forever and the scroll vanishes.
- There are no spell levels: rank 1 in a school lets you learn every spell of that school. **Miscellaneous** spells only need Low Magic.
- **Power** = 2 × SPR. It **never regenerates on its own** — restore it with **Dragon Stones (+20)**, **Dragon's Eyes (+30)**, or the free **refresh pools** (south-central Purgatory, the southern tip of Forlorn, and the Magan Underworld).
- **Variable-Power spells** accept up to **2 × your rank** in that school (Sun Magic 3 → up to a 6-point S:Inferno).
- Summoning spells need a free party slot, last about 4 "hours" per Power point, and **cannot be cast in combat**.
- Light spells (L:Mage Light, S:Radiance, the Magic Lamp, the Lantern) and compass spells (S:Guidance) show icons while active; dark maps need light, and some dungeons need a compass.

### 4.5 Skills in use

- Lore skills fire automatically when relevant ("you notice…"); everything else must be **U**sed at the right square.
- **Attribute checks** are mostly pass/fail thresholds, but four are random rolls you can retry as often as you like: praying to Irkalla (1d20 vs SPR), the harbour jump out of Purgatory (1d20 vs STR, failure costs 1d10 Health), lifting the Tars slab (1d40 vs STR), and wrestling Enkidu (1d8+15 vs STR — STR 15 or less never wins, STR 24 always does, with the odds rising steadily in between).

### 4.6 Items and inventory

- Each character carries **at most 12 items**. Equip one each of armour, shield, gloves, boots, weapon and helm, plus any number of miscellaneous items. Equip a bow/crossbow **before** its ammunition.
- No items are cursed, and there is **no random loot** — every item sits in a fixed place (guards sometimes drop 1d40 gold).
- **Dropping or selling is permanent.** Shops cannot sell back unique items. Discarding a quest item (e.g. the Golden Boots) can make the game unwinnable without starting over.
- Shops pay **half the purchase price** for almost anything, anywhere. Item values differ between copies of "the same" item, because each board carries its own copy of the item data.
- Some items cast spells when **U**sed (Druid's Mace = D:Cure All, Holy Mace = S:Exorcism, The Ring = H:Cloak Arcane, Black Helm = M:Zak's Speed, Healing Potions, wands). Charges can be restored with S:Charger.

### 4.7 Maps, encounters and resets

- **Most boards reset when you leave them**: fixed fights return, softened walls re-form, and some chests refill or vanish. "Unique" events (Humbaba, Mystalvision, the Mud Toad leak, the Lanac'toor statue, Enkidu…) are remembered.
- **Fixed** encounters sit on a particular square; some always have the same foes, others pick foes at random. **Wandering** encounters can occur on any step. Running from a fixed random encounter and stepping back in re-rolls the opponents — a legitimate way to avoid a bad draw.
- Running away moves the party several squares across the map.
- Secret doors look like walls; walk or kick (**K**) into suspicious spots. Black gaps on the automap that you can't reach often hide rooms. Watch for one-way doors, teleporters and spinners.

### 4.8 Travelling around Dilmun

| Link | Requirement |
|---|---|
| Guard Bridge #1 (Forlorn ↔ Isle of the Sun) | Citizenship Papers + a small bribe, or fight |
| Guard Bridge #2 (Sun ↔ Lansk) | Pay customs (greater of $100 or 20% of gold) or fight Pikemen |
| War Bridge (Lansk ↔ Quag) | Governor's Pass, or fight |
| **Transportation Nexus** (Mystic Wood ↔ Quag ↔ King's Isle) | **Arcane Lore**; without it the Mystic Wood Nexus sends you to a random one and the others don't work |
| Mystic Wood well ↔ Magan Underworld | Climb (going up from the Underworld uses the stairs) |
| Phoebus parade ground → Siege Camp (King's Isle) | Enlist (or pay $350 to avoid it) |
| Lansk Undercity ferry ↔ Old Dock (King's Isle) | Kings Ticket ($50, Undercity) / Lansk Ticket ($500, Old Dock) |
| Smuggler's Cove → Necropolis | Bribe Ugly (one-way) |
| Ugly's ship (after you take it) | Necropolis, Freeport, the Eastern Isles, Rustic |
| Snake Pit royal ferry → King's Isle | Show the Signet Ring (lands you in an ambush) |
| Old Dock pilgrim ferry → Pilgrim Dock | Pilgrim Garb |
| Bridge of Exiles → Isle of the Damned | One-way door |
| Magan Underworld stairs | Purgatory (via Apsu Waters), Tars Underground, Lansk Undercity, Necropolis, Mystic Wood, Dwarf Clan Hall, Salvation |

### 4.9 Locks

Locked **doors** are pass/fail: enough Lockpick rank opens them, otherwise you can't (bash with STR, Soften Stone, or find another way). Locked **chests** always have a chance: Lockpick above the chest's difficulty always works; equal gives 95%; each rank short lowers the odds (90, 85, 80, 75, 70, 60, 50%). The hardest chest is difficulty 5, and failing costs nothing but a retry.

---

## 5. Walkthrough

> **Full spoilers from here on.** Directions such as "3N 2E" are steps on the map. Paragraph numbers are given as (p23). The route follows the natural story order; Dilmun is non-linear, so feel free to deviate. Step counts and routes are taken from Ben Cordes's decompilation-based walkthrough, rewritten here; where his coordinates are quoted they use his map grid (x east, y north, origin at the south-west corner).

### 5.1 Purgatory (Forlorn Isle)

You start in the mud in the middle of the city (p14 with Town Lore).

**Recruit Ulrik.** Head east through the gap in the wall, then north, and look west for the tavern. Beat the Drunks outside (you'll probably reach level 2) and recruit **Ulrik**. The barkeep hints at the secret doors in the south-west tower and north-west corner, the swimming escape, Irkalla and the Apsu Waters.

**Equip the party at the Arena** (p4). The Arenamaster gives free basic equipment as long as your party holds fewer than three items per character, then shuts you in with Gladiators. Win and you get **Citizenship Papers**; lose (or run) and you forfeit your gold but keep the equipment. Equip everything before fighting. Good picks: a Battle Axe for Ulrik, Broadswords (STR 12) or Greatswords (STR 17) for fighters, a Bow and Arrows for a back-row character. Beating the Gladiators is a good test: if you can't by level 4, you aren't ready to leave.

**Black Market** (north wall, west of the Arena) sells basic weapons, Scale Armor ($250) and Dragon Stones ($250). Scale Armor (+6 AC) on everyone makes early Dilmun much easier.

**Low Magic Shoppe** (west, past the slave market and the defaced statue of Namtar, p67, p9, p10): all six Low Magic scrolls, free. Take spares — they make good sacrifices for Irkalla.

**Irkalla and the Apsu Waters.** South of the magic shop, follow the wall to a door; beyond it are "strange waters" (p94 with Town Lore) and a statue of Irkalla (p3). **U**se any item to sacrifice it — the sacrificer rolls 1d20 vs SPR; repeat until she is "pleased". This blessing is required to enter Irkalla's Realm in the Underworld. One step south and one west are the **Apsu Waters**, an entrance to the Magan Underworld (see 5.2).

**Clopin and the Humbaba.** In the south-west lives Clopin Trouillefou, self-styled King of Purgatory (p77). Say you are **not** beggars and he sends you to kill the **Humbaba** (north-east corner; restore Power first). It is worth 200 XP, and Clopin then pays **$1000**.

**Power pool:** south-central part of the city — restores all Power for free.

**Escaping Purgatory** — pick one:

| Route | How | Notes |
|---|---|---|
| **The Morgue** (p5, p69) — recommended | South-east corner; **U**se DEX (or Hiding) to hide in the body bags | Everyone rolls 1d20 vs STR or takes 1d10. Lands you beside a healing/Power pool south-east of the Slave Camp **and marks you as a friend of the Slave Camp** |
| **Hole in the wall** | Secret door in the east wall (between the Morgue and the healer), walk south past city guards, **U**se Climb or Swim at the gap, then swim south | Same STR check and the same Slave Camp friendship. Non-swimmers take 1 damage per step, but turning and Bandaging in place are free |
| **North-west secret door** | Kick west twice at the north-west pool to enter the walls, walk to the south-west corner, exit through the next secret door | No Slave Camp friendship — you'll need Bureaucracy there |
| **The Underworld** | Apsu Waters → Magan Underworld → up the stairs to the Tars Underground or the Mystic Wood | Underworld wanderers are dangerous early — run from them |
| **Sell yourself** at the Slave Market (p58) | You wake chained in the Slave Mines (5.3) | Lose all gear and gold until you escape |
| **Fight the gate guards** | The "teeth-kicking" King's Guard + Pikemen south of the start | Hard at low level |

### 5.2 Magan Underworld — first visit

A huge wrapping, dark map (bring light) beneath Dilmun with very tough wandering monsters early on — run from most fights.

- **Refresh Pool:** just north of the Purgatory stairs. Free Power — your main recharge point all game.
- **Exits:** Tars is about 6E of the Purgatory stairs; the Mystic Wood is 3W 2N 8W.
- **The Slicer** (sword, 1d30, +4 AV, +2 AC, STR 17) and 10 Dragon Stones: chest (difficulty 3) in a field of fire between the Clan Hall stairs and Exposition Cavern. Fire squares cost Health — Bandage afterwards.
- **Exposition Cavern** (p127): learn of the quarrel between Irkalla and Nergal and the Sword of Freedom.
- **The Rusty Axe** (1d20, −3 AV), Speed Wand (M:Zak's Speed), 3 Bombs and 10 Dragon Stones: chest (difficulty 3) a little south-west of the Mystic Wood stairs.
- **Irkalla's Realm** (east): you may only enter if someone has been blessed at an Irkalla statue topside.
- **The Leap of Faith:** inside Irkalla's Realm, step over the railing to the north. Nothing hints at it, but every character gains **+5 CP**. Do it early (see 9.2 for repeating it).
- **The Isle of Woe** needs the Golden Boots (later). The **Evil Fairies** on the bridge to Salvation demand nearly all your Health; cast **D:Scare** at them and they never bother you again.

### 5.3 Slave Mines (only if you sold yourself)

Chains give −15 AV and −15 AC, so fight only with magic. Build a **Crude Hammer** (p49):
1. **Rock** — from the 3×3 rock room (1N 1E 2N 4E 2S from your cell); there are Dragon Stones here too.
2. **Battered Cup** — a room to the south-west.
3. **Handle** — an old pick handle in another side room.
4. Fill the cup at the **trickling spring** (south-east), give the water to the **dying man** in the slave quarters (p60, p61), and take his **Laces**.
5. **U**se the parts to make the hammer, **U**se it to break your chains, then recover your gear from the trash pile in the smelly room (gold is gone for good).
A hidden chest along the south wall holds Gauntlets, a Magic Sword, a War Axe and Pierce Bolts. Fight past the guards (p62); the stairs lead to a shack in the Slave Estate. Tracks outside lead straight to the Gaze Demon's door.

### 5.4 Slave Camp (Forlorn)

If you escaped via the Morgue or the bay, you are welcome (p16). Otherwise **U**se Bureaucracy to earn trust. Massacring the camp (p18) loses Louie and all the exposition (the treasure remains, guarded by a Spirit Ward).
- **Louie** joins in the tavern (south-east).
- **Ulm**, the fevered man to the north: heal him with Bandage or L:Lesser Heal (p19) — hints about the secret escape door and the chained Underworld goddess; he leaves D:Greater Heal and S:Sun Stroke scrolls.
- Follow that building's wall north into the trees: a chest (difficulty 1) in the back wall holds Chain Armor, H:Healing, H:Cloak Arcane, H:Sense Traps, D:Scare. (Opening it hides the Dwarf Hammer chest in the Dwarf Ruins — a flag-sharing bug.)
- The **old wizard** (the same building's south door): **U**se any magic skill to be let in. His cache includes Citizenship Papers, Chain Armor, H:Fire Light, War Axe, War Flail, Hammer, Polearm, Ruby Dagger, arrows and Dragon Stones.
- Forest Lore in the south-west woods reveals the **Nature Axe** (1d30, −6 AV).
- Exposition: the blind man Carson (p68), the dice players (p88), the universal shrine (p22). The **campfire** (p63) heals the party.

### 5.5 Side trip: Valar in Phoebus (optional, recommended)

From Purgatory take the Apsu Waters into the Underworld, then the stairs up to the Mystic Wood (p70), exit north and walk about 3E 4N to Phoebus (Goblins block the way). Inside (p26, p25) go 9N 6E 5N to the Icarian Triumph tavern and recruit **Valar**. Return down the Mystic Wood well (Climb). This is also a good moment for the **Leap of Faith** and its +5 CP.

### 5.6 Slave Estate (Forlorn, optional)

First grab the arms cache in the rocks 3W 1S of Purgatory (Chain Armor, broadswords, bow, arrows, Low Magic scrolls, Dragon Stones) — it vanishes once you leave the overworld. The estate is on the north shore.
- Walk east, then north along the lifelike statue garden. The north-east room has a Ruby Dagger and Dragon Stones.
- South (p105), then west past Goblins to the **creaking floorboards** — **U**se STR to break through to a chest (difficulty 3): the **Magic Lamp** (permanent light, unsellable) plus armour.
- West through a secret door: a dangerous snake with H:Fire Light guards more loot; take a **Mirror** from the pile in the south-west.
- Mog's journal (p99) explains the statues. The "master sculptor" is a **Gaze Demon** (p103). Stand one square away and **U**se the Mirror to petrify him without a fight; stepping in shatters your mirrors and starts a hard battle (up to ~110 HP, breath weapon).

### 5.7 Tars Ruins and Tars Underground (Forlorn)

Hard fights for this stage. Run from Spitting Lizards; use H:Elvar's Fire on spider groups.
- **South-west corner:** fight, then scrolls H:Air Summon, H:Elvar's Fire, S:Exorcism, S:Guidance.
- **East edge:** the Guardian Snake guards a **Firesword** and **Large Shield**.
- **Centre murals:** Arcane or Town Lore (p23) — dragons as weapons of deterrence.
- **Stone slab** (north-east): Cave/Mountain Lore, Lockpick or Tracker identifies it; **U**se STR (1d40 vs STR, retry freely) to open the stairs. A pit trap a few squares before it does 8 damage each — avoid it with H:Sense Traps/S:Disarm Trap, or follow the **tracks** 4E of the entrance with Tracker, which bypasses both trap and random fights.
- **Tars Underground** (8×8, wrapping; light and S:Guidance help): 1N 3W 1S through a secret door are the **Stone Arms** (keep them — statue part). 1N 1E 1S leads to a shaft down to the Underworld (Climb). North of the stairs, a tough Adventurers-plus-Wizard fight; behind it a secret room with money, S:Sun Stroke, H:Fire Light, D:Death Curse. 3E 2N: Healing Potion and Dragon Stones. A spinner in the southern corridor can throw you through a wall. In the north-east corner of the Adventurers' room, **U**se Arcane Lore for an easter egg.

### 5.8 Guard Bridge #1 → Isle of the Sun

Beat the guards on the Forlorn side (they're a readiness test). On the bridge map (p12) go 3E 2N to an arms cache (Bladed Flail, Helm, Shield, S:Sun Light). A rock to the west hints at Lanac'toor's statue. At the bridge, **U**se the Citizenship Papers and pay $10 a head, or fight (they can kill and may call for help). The bridge itself (p13) has rats — see 9.2.

### 5.9 Mystic Wood (Isle of the Sun)

Run from most fights here at first.
- 1N then west from the south entrance: **Zaton's grave** — remember it.
- **South-west corner:** chest (difficulty 2) with D:Fire Blast, D:Insect Plague, D:Death Curse, D:Scare.
- A few squares north: **Lagooners/Water Spirits** guard Plate Mail, Gauntlets, a Wand (S:Major Healing), a Great Bow and Dragon Stones.
- East of that chest: the **Transportation Nexus** (Arcane Lore!). The well to the Underworld is 1W 10N 2W from the Nexus.
- North-east: **Mushrooms** — keep them for Nergal.
- From the Mushrooms go 1E 6S, face south to the lake and **U**se Swim: **The Ring** (+2 AV, +2 AC, casts H:Cloak Arcane).
- Tracks north-west of the lake lead (with Tracker) to a spot near the Nexus.
- **Enkidu's shrine** (north-west, p6): pick up the **Beast Horn**, then wake the statue by **U**sing SPR, casting D:Beast Call, or using the Horn (p73). Wrestle him (STR vs 1d8+15, retry freely). The winner gains **Druid Magic 2** and D:Death Curse, Fire Blast, Insect Plague, **Whirl Wind** (only obtainable here), Scare, Greater Healing and Beast Call.
- The island shrine in the lake needs the Golden Boots (5.14).

### 5.10 Phoebus

Home of the Stosstrupen (8d8 Stun-only blows; flee from more than two). Don't enter the building where "smart people don't walk" — ten Stosstrupen.
- Midway up the west wall (about 10N 7W of the entrance) thieves guard a chest (difficulty 2): **D:Create Wall** (required later), H:Poog's Vortex, S:Mithras' Bless, S:Sun Stroke, D:Death Curse.
- North-west: Soldiers and Stosstrupen guard Plate Mail, a Tri-Cross, bolts and the **Magic Shield (+4 AC)**, the best of its kind.
- North-east: Icarian Triumph tavern (**Valar**; barkeep hints about movable statues, the scorpion people, a trap in Freeport, the Lansk dragon). West of it, past rats and wild dogs, a chest (difficulty 1): Mage Cloth, **Magic Plate**, Fire Spear.
- Avoid the south-east parade ground unless you want to be drafted to the Siege Camp (pay $350 to refuse).
- **Mystalvision** (north centre, Temple of the Sun, p66): you can't avoid capture — even if you win, he puts you to sleep. Save Power.

### 5.11 Phoebus Dungeon

After about nine days in the cell, Berengaria frees you (p101) and asks to meet you at the Icarian Triumph.
- East: a prisoner (Lockpick his door) mentions a tortured druid.
- North-west, a sleeping jailor (p102): sneak past with Hiding or fight; failure returns you to your cell.
- North: a hunchback feeding a chained dragon (p104). **Leave him alone** — stopping him lets the dragon destroy Phoebus (p89) and you lose Berengaria and the city.
- West: the **tortured druid** (p106) — Bandage or heal him for the password: **HALIFAX**.
- Armory room (W, S, W, N): low-value gear and a **Shovel** (digs through the later cave-in; Climb also works).
- North-east door: say HALIFAX to the **Magic Mouth** for the vault: Blow Horn, **Magic Ring**, the **Magic Quiver** (1d4 arrows that never run out) and Dragon Stones. Say it again to leave.
- North: **Mystalvision** and his jailers. Hit him with long-range spells (and the Axe of Kalah if you have it). He fades away, leaving S:Armor of Light, S:Major Healing, S:Disarm Trap, S:Holy Aim and D:Wood Spirit.
- Leave through the secret passage to the cave-in (Shovel or Climb) and up the stairs. In town an Ominous Fellow warns you. **Visit the Icarian Triumph again** — otherwise Berengaria never reaches Mud Toad and you lose his scrolls.

### 5.12 Guard Bridge #2 → Isle of Lansk

- South building: sleeping guards. With **Lockpick 3** open the north-west chest directly; otherwise have Louie **Pickpocket** a guard for the key. Bumping walls wakes them (two big fights). Loot: H:Ice Chill, S:Disarm Trap, S:Radiance, a Healing Potion, a **Runed Flail**, Grey Arrows and $500. (This chest can be looted repeatedly — see 9.2.)
- Customs: refuse and fight the Pikemen (recommended), or pay the greater of $100 or 20% of your gold.
- North armory: you're thrown out the first time; the second time, fight Pikemen. Cast a trap spell before the pit room, then loot: **Axe of Kalah**, **Holy Mace**, Gem Helm, Gauntlets, Archer's Bow, Boomerang, Dragon Stones. A tough guard group jumps you on the way out.

### 5.13 Lansk, Lansk Undercity and the War Bridge

**Lansk** (p64, p35) has no random encounters but nasty fixed ones (Civil Servants keep calling for help; Adventurers' mage casts S:Wrath of Mithras from 90').
- **Druid's Mace** (casts D:Cure All): chest (difficulty 2), inner ring, south-west quadrant, west side.
- **Governor's Pass** puzzle: Governor's Office (outer ring, SW quadrant, 3N 3W of the entrance) for Papers → **Department of Lubrication** (outer ring, NW, north side) to stamp them → **Visitor's Information Bureau** (inner ring, SE, south side) to swap them for the Pass. Other offices are red herrings (the Quarter Master tells you that you have inherited Mog's estate — it changes nothing).
- At the Department of Lubrication, **U**se Bureaucracy and offer at least $500 to open the stairs to the Undercity (or come up from the Underworld for free).

**Lansk Undercity** (p121): rowdy and dangerous.
- Four corner statues: Irkalla (p122, NW — **U**se STR to move it: chest with the **Glow Sword** and Dragon Stones), Nergal (p123, NE — hint: he has a sense of humour and lives in the Necropolis), Universal God (p124, SW — Roba and the Sword of Freedom), Enkidu (p125, SE).
- **The sick dragon** in the centre (enter from the east: secret door, then a locked door, p126): **U**se a Healing Potion, cast any healing spell, or use an **Ankh** ($50, Mud Toad) — he gives you the **Dragon Gem**. Never drop it.
- Shops: healer, Exeter's armour, Dr. Death's weapons (east side); behind a secret door in the north-west of the "closed" west building, the **Illegal Magic Shoppe** (D:Create Wall, D:Wood Spirit, D:Cure All for $100 each; Dragon Stones); the **Ministry of EZ Paperwork** (Governor's Pass $200, Kings Ticket $50, Citizenship Papers $100).
- North docks: Kings Ticket ferry to the Old Dock on King's Isle.

**War Bridge**: show the Governor's Pass and you're waved through. A **Murk Tree** waits on the east side — step north before leaving the bridge to sidestep it. The Quag Visitors Bureau (p47) to the north sometimes attacks (1 in 5) with H:Big Chill.

### 5.14 Quag, Mud Toad and the Golden Boots

**Murk Trees** hit for up to 8d10 and can kill outright — **save before every trip across Quag**. From the Quag Nexus, the trees stand roughly 1S 2W (avoidable), 2S 3E (blocks Smuggler's Cove), 4S 4E, 5S 2W, and 6S 3E (blocks the Mud Toad gate).

**City of the Yellow Mud Toad** (p29):
- Turn east inside the gate and follow the wall: a healer, then the **souvenir shop** (p30): Lantern, **Ankh**, Dragon Stones, basic weapons.
- North: the tavern. **Berengaria** (if you met him again in Phoebus) gives S:Rage of Mithras, S:Summon Salamander, S:Holy Aim, S:Armor of Light, S:Major Healing. The barkeep: you need a powerful ally against Namtar; the temple has magic boots; Lanac'toor's statue parts are scattered.
- East of the tavern, Climb the crumbled wall. The **Militia** (p32) attack as you leave — fight at range. Their armory: Lucky Boots, **Mountain Sword** (needs Mountain Lore 2), **Barbed Flail**, H:Reveal Glamour, H:Water Summon.
- North-west: the **Temple of the Mud Toad** (p17) — the priests want the mud leak stopped.
- Centre: **Lanac'toor's statue plinth** (p20) — drop off any statue parts you carry.
- From the statue go 2N 2W to the leaking spring, step back 1E and cast **D:Create Wall**. Return to the temple (p113): the priests give the **Golden Boots** (+2 AC, lets you hop across water gaps). **These are the one item you cannot win without. Never drop them.**
- Leave by the western crumbled wall to avoid the Murk Trees.

### 5.15 Golden Boots errands: Enkidu Totem and the Isle of Woe

- Nexus → Mystic Wood. Walk east to the lake shrine, **U**se the Golden Boots to hop over, **U**se Arcane Lore (p72), then **U**se any weapon to offer blood: the **Enkidu Totem** (passes the Scorpion Bridge later).
- Climb down the well into the Underworld, go to Irkalla's Realm and hop from the east shore to the **Isle of Woe** (p137): Irkalla is chained and asks for the **Silver Key**, which Nergal has.

### 5.16 Smuggler's Cove and the Necropolis

**Smuggler's Cove** (p39) is at the end of a peninsula in north-east Quag. The statue of Irkalla here (p3) also grants her blessing. Kick the door of the west house; "speak their language" with Bureaucracy, or prove you're a thief with Lockpick/Hiding/Pickpocket, and offer at least $50 (p41). **Do not take the west door yet** — the pirates fight to the death and you can't flee. Accept Ugly's offer and take the south door to his boat (p43).

**The Necropolis** (Nergal's palace):
- Close quickly on each of the two **Guardians** (1d6 breath, 50–85 HP). Between them: the **Stone Trunk** (statue part), **Magic Chain**, **Black Helm** (M:Zak's Speed) and Dead Bolts.
- Go south through the door; fixed fights abound — conserve Power. Find the secret door in the north wall just east, then 1S 2E 1S 2E 2N. Re-roll bad fights by running.
- **Stone Demon:** don't attack (over 5,000 HP) — advance fast; it breathes once and flees.
- At the end of the tunnel, buff (H:Cloak Arcane), recharge and save. **Nergal** (p114) sets Goblins, Ghouls, a Wraith and Skeletons on you; use S:Exorcism/Holy Mace on the Wraith and area spells on the rest.
- Win (p115), **feed him the Mushrooms**, then let one character "serve" him (p93). Rewards: the **Silver Key**, the Holy Spear, H:Big Chill, **S:Inferno** (the best attack spell in the game), plus duplicates.
- Exit: east along the north half to a door; the spider corridor beyond is cleared instantly by casting any **fire spell** into the webs. A **Portal of Power** at the end sends you to a random spot in Dilmun (or the Necropolis dock once you own Ugly's boat).

### 5.17 King's Isle — Snake Pit, Kingshome, Siege Camp, Byzanople

Order is flexible. Watch for big Goblin groups on King's Isle.

**Bridge of Exiles and the Snake Pit** (p50, p75). The west door is one-way onto the Isle of the Damned. In the "decaying city":
- **Stone Head** (statue part) on the north-west "Toxic Beach" (p78 is a *fake* paragraph, by the way).
- **Branches** in the northern grove: show them (or use Druid Magic) to the madman on the south shore to learn D:Beast Call.
- Mad artist (p76); dwarf **Josephina** (p81) — the dwarf statue's stolen eyes.
- South room: a sad jester; 1E of him a secret door in the north wall leads to **King Drake's skeleton** (p80) — take the **Signet Ring** and Jewels ($4000). A further secret door south: chest (difficulty 2) with the **Magic Bow** (70', +4 AV), Grand Sword, Crush Mace, Mega Bolt, Luck Wand.
- North-east: show the Signet Ring to the boathouse guard; a secret door leads to a ferry to King's Isle — where guards ambush you and throw you in the **Kingshome Dungeon**.

**Kingshome Dungeon** (needs light and compass): your cell is unlocked. The jester next door is comic relief (p53). The **Vicious Guards** (p65) south can loop you back into your cell if you lose. Head E, N, W to the second door: the **Kingshome Armory** — Dragon Stones, a Black Helm, **Mage Ring** (+4 AC, needs Low Magic 3), Fire Shield, the **Gatlin Bow**, Grey Arrows, Throw Mace, Magic Axe. A hidden tunnel on the east side leads south to Drake's old throne (p42): Crown ($2500 to sell) and $1000; the north branch has a crossbow trap. Lockpick the door north (level 1) up to **Kingshome**.

**Kingshome:** **Namtar** himself greets you in his bedroom (p131) — no fight, just threats and the hint that **Nisir** on the Mountain of Salvation is where you must go. North, then the first door east: Magic Chain, Lucky Boots and a Pole Arm; an art closet nearby holds a Royal Robe and Rare Books. The **wardrobe** in the south-west holds an endless supply of **Pilgrim Garb** (needed for the Old Dock ferry). Leave south (p130); the Signet Ring gets you back in through the front door any time (p15).

**Siege Camp** (enlist in Phoebus, p86, or walk in, p87/p59): Buck Ironhead (p90) sends you to the front. Free healer east of the gate; Silver Arrows in the south-west; **Lance Sword** and **Silver Gloves** in the north-east; a Black Market (Shields, Large Shields). Exit north to the front and accept the Universal God's blessing "in Namtar's name".

**The Siege of Byzanople** (p33). Three ways in:
- **Meet a Princess** (recommended): 1W (p34), run along the walls (1 damage per step — Bandage as you go), Lockpick the north-west door (p21) and *hail* the scouts (p36). Princess Myrilla takes you to Prince Jordan.
- **Fight the Hydra:** 1E 1S 2E, **U**se STR 18+ on a loose rock; the Hydra lurks 1N.
- **The tunnel** with the sappers (p37): 1E 1N; STR 18+ breaks through.

In the dungeon you can fight through, let Princess Myrolla escort you to **Prince Jordan** (p108), or kill her. **Siding with Byzanople** (p109): the treasure vault to the east (H:Dazzle, H:Big Chill, Magic Chain, Magic Shield, Dragon Stones) is free; climb to the courtyard (p110) for shops (Long Mace, Barbed Spear, Plate Mail, Large Shields, Dragon Stones), a Fire Shield chest (difficulty 3), and then the **big battle** at the Siege Camp — 15 Mercenaries, 15 Guards, 5 Royal Guards, 2 Captains. Use S:Inferno and the Gatlin Bow. Losing or running hands victory to Kingshome. **Siding with Kingshome** (kill Jordan or Myrolla, open the gates with Lockpick 2 or D:Soften Stone, p71) also ends the war — and Buck Ironhead throws you in the Kingshome Dungeon. The Byzanople **crypt** (p111) holds zombies and a Magic Axe.

### 5.18 Freeing Irkalla

Nexus → Mystic Wood → well → Underworld. Hop to the Isle of Woe and **U**se the **Silver Key**. Irkalla gives 500 XP and the **Water Potion** and sends you to find the skull of her son **Roba** in the Eastern Isles, then to the dwarves.

### 5.19 Taking Ugly's ship

Back at Smuggler's Cove, bribe your way in again and take the **west** door. Ignore the seven Pirates at first; cast L:Disarm on the four Seadogs (they hit from range), then area spells (S:Inferno, D:Fire Blast, H:Big Chill). Shoot Peggy and Ugly as they approach. Victory (p24) gives the ship *Prairie Madness*, $3000, Heavy Plate, Pilgrim Garb, junk (Hook, Parrot, Old Peg Leg) and the **Jade Eyes**. The ship now sails to the Necropolis, Freeport, Rustic and the Eastern Isles.

### 5.20 Freeport

(p45, p51) Run from Adventurers.
- **Ryan's Armor** near the dock: Scale, Chain, Heavy Plate — and **Large Shields for only $100**.
- City Council (p57); the Tars council-in-exile (p56) points you back to the Tars Underground and suggests using the dragons against Namtar.
- **The "Sword of Freedom"** on the little island (p52, p27) is **Namtar's trap**: whoever takes it is incinerated. H:Reveal Glamour or a trap spell reveals it, but scares the townsfolk into abandoning the city. Simplest: leave it alone (the island is still a handy shortcut).
- South-west: Bewitching Potions (Dragon Stones) and **Magic, Inc.** (H:Dazzle, Mystic Might, Reveal Glamour, Sala's Swift, Vorn's Guard, Cowardice, D:Soften Stone, $1000 each).
- **Brews Brothers** tavern (east): **Halifax**; the barkeep's riddle locates the statue parts — Broken City = Tars Underground (Arms), Broken Tomb = Necropolis (Trunk), Broken Minds = Snake Pit (Head), and the Order of the Sword next door (Hand).
- **Order of the Sword**: a big fight; reward the **Stone Hand**, the **Spell Staff** (+5 AV, +8 AC), **D:Soften Stone** and **S:Charger**.

### 5.21 Lanac'toor's Laboratory

In Mud Toad, add all four parts to the statue: 500 XP and stairs down. The lab is dark, wrapping and full of annoying fights, and softening the wrong wall floods you (1d6). 1W of the entrance is a journal (p107): the Magic College, its master, the Spectacles, and an Underworld portal to seal.

Fast route: from the entrance 4S 2W 1S 1W 1S 2W, cast D:Soften Stone, then 1W 1S and soften again. Inside: 3S for scrolls (**S:Fire Storm, M:Zak's Speed, M:Kill Ray**), 1W for **Lanac'toor's Spectacles**, 2W 1N for a chest (difficulty 4) with the **Dragon Shield** (+5 AC), **Battle Wand** (S:Battle Power) and a group-heal Healing Potion. Soften the south wall in the south-east corner to reach a one-way stair down to the Underworld; casting D:Create Wall on it removes all encounters from the lab.

### 5.22 Rustic: Game Preserve, Scorpion Bridge, Magic College (optional but rewarding)

**Game Preserve** (4W 1S of the landing; enter from the north): snare traps (STR 18 or a weapon to free yourself; or keep a trap spell running). Use Tracker or Hiding at the river ford to meet a stag, then **Old Jack** the warden (p92/p96). Show him the **Signet Ring** (p74) for the **Magic Bow**. South-east, bandits with a spell-casting Leader (75–80 HP) guard Magic Arrows, S:Fire Column and S:Battle Power (p91).

**Scorpion Bridge** (p48): **U**se the Enkidu Totem to pass. Keep to the north; a side tunnel holds a Magic Shield, a Barbed Flail, Bones and gold.

**Magic College:** circle to tracks in the south-west, face the building and **U**se the **Spectacles**. Utnapishtim's trials — act from the doorway; never step into the room:

| Room | Solution |
|---|---|
| 1 — wall of fire | H:Ice Chill (1 point) or H:Big Chill |
| 2 — wall of ice (p141) | Any fire spell (e.g. a 1-point S:Inferno, L:Mage Fire); H:Reveal Glamour or the Spectacles show it is an illusion |
| 3 — gargoyle (p142) | H:Cloak Arcane (or use The Ring) |
| 4 — the Philistine (p143) | Walk to the far corner and fight him with weapons only — the room blocks all magic, including potions. 200–300 HP; bows and the Gatlin Bow shine |
| 5 — granite block on a tripwire (p144) | S:Disarm Trap or D:Soften Stone (H:Sense Traps does **not** work) |
| 6 — fake Utnapishtim (p145) | Ignore him and walk through; attacking ejects you |
| 7 — reward (p146) | Take the **Soul Bowl** (not the Laugh Staff or Sing Ring), plus H:Group Heal and H:Fire Summon |

Then use the **Soul Bowl** at **Zaton's grave** in the Mystic Wood (2W 4S of the Nexus, p79): 500 XP, Druid scrolls (D:Brambles, Greater Healing, Cure All, Create Wall, Invoke Spirit, Beast Call, Wood Spirit), and no more random fights in the Wood.

### 5.23 Dragon Valley

From the ship's Eastern Isles landing, Dragon Valley is 5W 1N (the Sunken Ruins are 1W 1N). Save often: Dragon Warriors (7d8), Fangers (armour-piercing), Cockatrices (breath — kill at range), and Mages casting D:Brambles. Run from Mages-plus-Cockatrice groups.

Shortest useful route (each "fight" is a fixed encounter; anything else is random and can be fled):
1. 1N 3E 3N (fight) 2W (fight) 1S — the **dragon skeleton**: take **Dragon Teeth** (sword, 2d20 at 60', +8 AV, +2 AC) for every front-liner.
2. 2N 3E (fight) 3N 1W 1N 2W 3N (fight) 2W — the **Dragon Queen** (p134). **Don't run** (she has DEX 100 and a 10d12 breath). **U**se the **Dragon Gem**: she grudgingly agrees to answer its next use (p120), +500 XP. Keep the Gem.
3. South-west cache: Dragon's Eyes, Dragon Helm, Dragon Shield, Holy Lance, Dragon Tears ($2500). North-east chest (difficulty 5): H:Sala's Swift, Vorn's Guard, Cowardice.

### 5.24 Sunken Ruins and the Skull of Roba

Above: a fixed fight on the zigzag path; the north door needs Lockpick 4 — or use the secret door 1N of it. A room in the south-west has a **Spiked Flail** (4d20). From the 1×1 central room (enter from the east), **U**se the **Water Potion** to dive.

Below (small, wrapping, with a spinner): 4E (spinner) 3N is a giant clam holding the **Skull of Roba** — **take the whole clam, not the skull**. 4N 2E of the stairs, Lockpick 2 opens **Javy Dones' locker** (Bloated Corpses): **Dragon Plate** (+14 AC), Dragon Sword, Trident. 2S 1W 1N: summoning scrolls and Dragon Stones. Surface and the clam yields **Roba's Skull**.

### 5.25 Dwarf Ruins, Dwarf Clan Hall and the Sword of Freedom

On King's Isle, the ruins' statue has no eyes (p81 hint). **U**se the **Jade Eyes** on it to open the tunnel. (A hidden chest just north of the tunnel, difficulty 4, holds the Dwarf Hammer — but only if you did *not* open the locked chest behind the Slave Camp wizard's house; the two share a flag.)

In the Clan Hall: a crystal wall blocks the forge; the **Gorgon** lurks south of it. Do **not** loot the treasury before reviving the dwarves (p118 automatons, ~150 HP). Go 1E 1N (p119) and cast **D:Soften Stone** on the petrified dwarves (p38, 500 XP). Then loot: Dragon Helm, eight Bombs (2d30), H:Mystic Might, Spiked Flail; behind secret doors in the north hallway's west wall, a Spell Staff, the **Dragon Horn** (12-point S:Rage of Mithras), Crush Mace, a group-heal potion, and $1000. Reach the forge (via the Underworld stairs or by softening around the crystal wall) and **U**se **Roba's Skull** with the smith. The finished sword appears on the **Isle of Woe**: hop there, walk to the calm water on the north shore (p138) and receive the **Sword of Freedom** (1d100, +15 AV, +5 AC).

### 5.26 Old Dock, Pilgrim Dock and Salvation

**Old Dock** (south-east King's Isle): the Lansk ferry ticket costs $500 here. A statue of the patron saint of computing (south-west) moves with **STR 24**: H:Earth Summon, an Ice Wand, Dragon Stones and an **IBM PS/2** (+4 AC when equipped; casts S:Guidance with unlimited charges). Wear **Pilgrim Garb** (whole party) to board the pilgrim ferry (p85/p82).

**Pilgrim Dock:** stay in Garb and pass the checkpoint, or fight Guards and Stosstrupen. Behind a level-3 door, a crying prisoner (p83) hints at the swamp route through Nisir; the first cell has a secret door to a teleporter straight to Salvation. Statue of the Universal God (p84).

(Alternatively, reach Salvation from the Underworld stairs past the fairies — cast D:Scare.)

**Salvation** (p98): change back into real armour.
- East: the **shrine of the Universal God** (p97). **U**se the **Sword of Freedom**: 500 XP and **+3 STR/DEX/INT/SPR** for everyone. Open each character's **X** screen to update Power, and re-equip the sword — it now casts a 10-point S:Inferno.
- West: guards protect a chest (difficulty 5) with a second Dragon Plate, a Dragon Helm, Spiked Mace, Heavy Sword, **Mage Staff** and many Dragon's Eyes. The "temple" (p100) is a two-way staircase to the Underworld near the Refresh Pool — recharge freely. Pits anywhere drop you into the Underworld.
- To skip the last guard fight, step 1S 1E into the cove and **U**se INT (or Mountain Lore), then Climb.
- South-east: **Namtar's tower** (p55). **U**se the **Golden Boots** to jump the chasm; inside, the floor drops you into Nisir.

### 5.27 The Depths of Nisir

32×32, wrapping, full of spinners and teleporters; no treasure. Equip the Dragon Teeth (range matters), keep light and S:Guidance/IBM PS/2 running, and run from most fights (Liches are easy at range; one Young Dragon is fine, two is not). "Icy winds" around the start hurt and cancel light; 1N 2E 2S of the start is a stair back to the Underworld pool if you need to retreat.

Leave the start cavern: go north to the wall, D:Soften Stone, 1N, soften again. Then choose a route:

| Route | Directions | Notes |
|---|---|---|
| **Shortcut** | Turn east through a teleporter, continue east to a spinner intersection, then S or E to a chasm with a railing. Cast a **1-point H:Air Summon** — an elemental ferries you across. East through doors, south (Namtar taunts you); in the south-west corner soften the south wall → Hell on Earth | The only place a summoning spell is needed |
| **The Swamp** | West to the wall, 2S to a locked door (level 1), south through 3×3 rooms to the swamp (p40 is fake; the prisoner's hint is real). Exit south-west → Hell on Earth | Three Soften Stones plus light and compass |
| **Revenge** | West via spinners to the barracks: **Buck Ironhead** (~200 HP, 600 XP), then the burning corridor to **Mystalvision** (150–170 HP, 700 XP), who curses you back near the start | Optional XP |

**Hell on Earth:** an 8×8 room with pit traps (1d8; a trap spell avoids them) around a 4×4 core. Soften your way into the core and follow the spiral to a teleporter.

**The battle plain — point of no return.** Prepare fully (one step north is a final stair to the Underworld pool). Walk south until warned, then **U**se the **Dragon Gem**: the Dragon Queen annihilates Namtar's army (without her you face dozens of Young Dragons, Lizard Warriors, Enforcers and Guards — practically unwinnable). Then kill **Namtar three times** with no rest between:

| Form | Health (approx.) | Behaviour | Tactics |
|---|---|---|---|
| 1 | 750–850 | Charges into melee, 9d8 | Block with the front line, shoot with the Gatlin Bow, zap |
| 2 | ~360 | 2d6 breath; moves only 20'/round; D:Whirl Wind if you close to 10' | Dragon Teeth from range |
| 3 | ~900 | 2d6 breath as main attack; 10d10 Stun at 10' | Dragon Teeth, M:Kill Ray, lots of healing |

Use the Black Helm (M:Zak's Speed), Wand and group-heal potions (S:Major Healing), and the Druid's Mace (D:Cure All). When in doubt, heal.

### 5.28 Endgame — the Magan Underworld

Pick up **Namtar's Dead Body**: you are transported near the Underworld Refresh Pool (use it). All stairs up are now closed. 2S at the choke point: **30 tough Goblins** with a weakened Namtar (210–240 HP) — Block, area spells, then refresh again. Finally go to the fairies' bridge before the Salvation stairs: Namtar rises once more (~1000 HP, 9d8 melee only). Kill him, take the body, step to **any railing** on that island (the Root of Salvation) and **U**se the **Dead Body** to cast it into the pit. You win.

### 5.29 Quest-item checklist

| Item | Where | Used for |
|---|---|---|
| Golden Boots | Mud Toad temple, after D:Create Wall on the leak | Isle of Woe, Enkidu's island, Freeport island, **Salvation chasm (mandatory)** |
| D:Create Wall | Phoebus thieves' chest, Lansk Undercity shop, Zaton | Mud Toad leak |
| D:Soften Stone | Freeport (Magic Inc. / Order of the Sword) | Dwarves, Nisir, many shortcuts |
| Dragon Gem | Lansk Undercity sick dragon (heal it / Ankh / potion) | Dragon Queen, then Namtar's army |
| Mushrooms | Mystic Wood north-east | Nergal |
| Silver Key | Nergal (Necropolis) | Free Irkalla |
| Water Potion | Irkalla | Sunken Ruins dive |
| Roba's Skull (clam) | Sunken Ruins lower level | Dwarven forge |
| Jade Eyes | Ugly's crew | Dwarf Ruins statue |
| Stone Arms / Trunk / Head / Hand | Tars Underground / Necropolis / Snake Pit / Order of the Sword | Lanac'toor's statue → lab |
| Spectacles | Lanac'toor's Lab | Magic College entrance |
| Enkidu Totem | Mystic Wood lake island | Scorpion Bridge |
| Soul Bowl | Magic College | Zaton's grave |
| Signet Ring | King Drake's remains, Snake Pit | Boathouse ferry, Kingshome door, Old Jack |
| Pilgrim Garb | Kingshome wardrobe (unlimited), Ugly's loot | Old Dock pilgrim ferry |
| Governor's Pass / Citizenship Papers / Tickets | Lansk / Arena or Slave Camp / Undercity | Bridges and ferries |
| Sword of Freedom | Isle of Woe after the forge | Universal God blessing; endgame weapon |
| Dead Body | Namtar | Throw into the pit to win |

### 5.30 The minimum route

Strictly, only the **Golden Boots** are mandatory, but in practice you also need **D:Soften Stone** (Nisir), the **Dragon Gem** and Dragon Queen (Namtar's army), and decent armour. A fast practical order with a strong party: Purgatory gear → Underworld (Leap of Faith, Slicer, Rusty Axe) → Mystic Wood (Enkidu, The Ring) → Phoebus armour → Phoebus Dungeon vault (Magic Quiver) → Lansk Undercity (Dragon Gem, D:Create Wall) → Kingshome Dungeon/Kingshome (Gatlin Bow, armour) → Mud Toad (Golden Boots) → Ugly's ship → Freeport (Soften Stone) → Dragon Valley (Teeth, Queen) → Salvation → Nisir (Swamp route) → Endgame. The Sword of Freedom quest is optional.

---

## 6. Maps

No map images are embedded in this guide: no verified, terrain-accurate map set for all 40 boards is available in this repository's exported material. Use these instead:

- **The manual's "Holiday Guide to Oceana and Dilmun"** (page 19) shows the islands and roughly where the cities are. It omits the Eastern Isles.
- **Ben Cordes's annotated maps** of every board, drawn from the decompiled data files, with exits, points of interest and bestiaries: <https://walkthroughs.hitchhikerprod.com/dragon-wars/maps/>. His coordinates are (x, y) with x growing east, y growing north and (0,0) at the south-west corner.
- **DragonJars** can display the full map of the current board straight from the game data.
- The **DragonWarsTrainer** Maps tab draws each board's walls, doors and water decoded from your own `DATA1`/`DATA2` files (see the trainer README).
- In game, the automap (**?**) is reliable — except that the original never draws walls along a board's eastern edge.

### 6.1 Where everything is

| Island / region | Boards | Notes |
|---|---|---|
| **Forlorn** | Purgatory, Slave Camp, Slave Estate (+ Slave Mines below), Tars Ruins (+ Tars Underground), Guard Bridge #1 | Free heal/Power pool at the southern tip; arms cache 3W 1S of Purgatory |
| **Isle of the Sun** | Phoebus (+ Phoebus Dungeon), Mystic Wood, Guard Bridge #2 | Mystic Wood has the Nexus and the well to the Underworld |
| **Isle of Lansk** | Lansk (+ Lansk Undercity), War Bridge | |
| **Quag** | City of the Yellow Mud Toad (+ Lanac'toor's Lab), Smuggler's Cove | Nexus; Murk Trees |
| **Necropolis islet** | Necropolis | Reached by boat only (or by Underworld stairs from the inside) |
| **King's Isle** | Kingshome (+ Kingshome Dungeon), Siege Camp, Byzanople (+ Byzanople Dungeon), Dwarf Ruins (+ Dwarf Clan Hall), Old Dock, Bridge of Exiles | Nexus; Goblin bands |
| **Isle of the Damned** | Snake Pit | One-way in via the Bridge of Exiles |
| **Isle of Salvation** | Pilgrim Dock, Salvation, Depths of Nisir | |
| **Rustic** (by ship) | Game Preserve, Scorpion Bridge, Magic College | |
| **Eastern Isles** (by ship) | Freeport, Sunken Ruins (above/below), Dragon Valley | Dragon Valley is easy to miss — one square on the island map |
| **Below everything** | Magan Underworld | Dark, wrapping; stairs to seven topside locations |

### 6.2 Key Underworld points (Cordes grid)

| Point | Coordinates | |
|---|---|---|
| Stairs to Purgatory (Apsu Waters) | (13,04) | |
| Refresh Pool | (09,14) | Just north of the Purgatory stairs |
| Stairs to Mystic Wood | (02,06) | |
| Stairs to Tars Underground | (19,04) | |
| Stairs to Lansk Undercity | (16,14) | |
| Stairs to Necropolis / Well of Souls | (27,16) / (03,11) | Well only reachable from the Necropolis side |
| Stairs to Dwarf Clan Hall forge | (10,21) | |
| Stairs to Salvation | (19,19) | Past the Evil Fairies (20,20) |
| Entrance to Irkalla's Realm | (26,16) | Needs an Irkalla blessing |
| Leap of Faith | (28,17) | Step north over the railing |
| Isle of Woe | (04,16)–(06,18), hop from (02,17) | Golden Boots |
| The Slicer / Rusty Axe chests | (11,24) / (31,02) | |
| Exposition Cavern | (12,29) | |

---

## 7. Reference

Item and spell data below come from Ben Cordes's tables, which were pulled from the game's data files; where the printed manual disagrees, the data-file value is used and the difference noted.

### 7.1 Spells

**Low Magic** (all six free in the Purgatory Magic Shoppe)

| Spell | Power | Range | Effect |
|---|---|---|---|
| Mage Fire | 2 | 30' | 1d8 to one foe |
| Lesser Heal | 2 | — | 1d4 Health to one |
| Charm | 3 | — | Heal 1–4 and +1 AV for the battle |
| Luck | 3 | — | +2 DV for the battle |
| Disarm | 4 | 30' | Disarms one foe (some are immune) |
| Mage Light | var. | — | Light, 3 "hours" per point |

**High Magic**

| Spell | Power | Range | Target | Effect |
|---|---|---|---|---|
| Fire Light | var. | 30' | 1 | 1d6 per point |
| Ice Chill | var. | 50' | 1 | 1d4 per point |
| Elvar's Fire | 6 | 30' | group | 2d6 |
| Poog's Vortex | 11 | 20' | group | 4d6 |
| Big Chill | 15 | 30' | all | 4d6 |
| Dazzle | 3 | 30' | 1 | Foe loses its next turn |
| Cowardice | 8 | 60' | group | Group flees |
| Healing | 3 | — | 1 | 1d6 |
| Group Heal | 6 | — | party | 1d6 each |
| Mystic Might | 4 | — | 1 | +15 STR for the battle |
| Sala's Swift | 8 (manual: 5) | — | 1 | +8 DEX for the battle |
| Vorn's Guard | 6 | — | party | +2 AC for the battle |
| Cloak Arcane | var. | — | party | +2 AC, 1 "hour" per point |
| Reveal Glamour | 2 | 40' | — | Dispels illusions |
| Sense Traps | var. | — | — | Ignore traps, 2 "hours" per point |
| Air / Earth / Water / Fire Summon | var. | — | — | Summon an elemental (see 7.6) |

**Druid Magic**

| Spell | Power | Range | Target | Effect |
|---|---|---|---|---|
| Death Curse | 6 | 40' | 1 | 3d6 |
| Fire Blast | 12 | 30' | group | 4d6 |
| Insect Plague | 4 | 60' | group | −2 AV and −2 DV (stacks) |
| Whirl Wind | 4 | 40' | group | Pushes group back 30' |
| Brambles | 5 | 60' | group | Group misses its next turn |
| Scare | 4 | 20' | party | +2 AV for the battle; also drives off the Underworld fairies |
| Greater Healing | 4 | — | 1 | 1d6 |
| Cure All | 6 | — | party | 1d8 each — the best group heal |
| Create Wall | 5 | — | — | Builds a wall: seals the Mud Toad leak and the Lanac'toor lab portal |
| Soften Stone | 6 | — | — | Removes a wall square; also un-petrifies |
| Beast Call / Wood Spirit / Invoke Spirit | var. | — | — | Summons (see 7.6) |

**Sun Magic**

| Spell | Power | Range | Target | Effect |
|---|---|---|---|---|
| Sun Stroke | var. | 20' | 1 | 1d8 per point |
| Rage of Mithras | var. | 70' | 1 | 1d6 per point |
| Wrath of Mithras | var. | 90' | group | 1d4 per point (no scroll exists — enemy-only) |
| Inferno | var. | 40' | all | 1d4 per point — the best attack spell |
| Fire Storm | 20 | 60' | all | 6d6 |
| Exorcism | 5 | 50' | undead | 6d6 (in practice one undead at a time) |
| Column of Fire | 5 | 40' | group | Group can't advance for a round |
| Holy Aim | 5 | — | party | +2 AV for the battle |
| Battle Power | 8 | — | party | +10 STR for the battle |
| Mithras' Bless | 5 | — | party | +3 DV for the battle |
| Armor of Light | 6 | — | 1 | +2 DV for the battle (manual says AC) |
| Sun Light | 3 | — | 1 | 1d6 |
| Heal | 4 | — | 1 | 1d8 (manual: 2–8) |
| Major Healing | 6 | — | party | 1d6 each |
| Charger | 8 | — | item | +1 charge to an item |
| Disarm Trap | var. | — | — | Ignore traps, 2 "hours" per point |
| Guidance | var. | — | — | Compass, 3 "hours" per point |
| Radiance | var. | — | — | Light, 2 "hours" per point |
| Summon Salamander | var. | — | — | Summon (see 7.6) |
| Light Flash | 6 | 50' | group | In the manual and the code, but no scroll exists |

**Miscellaneous Magic** (needs only Low Magic)

| Spell | Power | Range | Target | Effect |
|---|---|---|---|---|
| Zak's Speed | 10 | — | party | +15 DEX for the battle |
| Kill Ray | 15 | 50' | 1 | 10d8 |
| Prison | 8 | 60' | group | Holds a group for the battle — in the manual, but no scroll exists |

### 7.2 Where to find spell scrolls (main sources)

| Source | Spells |
|---|---|
| Purgatory Magic Shoppe | All Low Magic |
| Slave Camp (Ulm; chest; wizard) | D:Greater Heal, S:Sun Stroke; H:Healing, Cloak Arcane, Sense Traps, D:Scare; H:Fire Light |
| Guard Bridge #1 cache | S:Sun Light |
| Tars Ruins / Tars Underground | H:Air Summon, Elvar's Fire, S:Exorcism, Guidance / D:Death Curse, S:Sun Stroke, H:Fire Light |
| Mystic Wood chest | D:Death Curse, Fire Blast, Insect Plague, Scare |
| Enkidu (wrestling) | Druid Magic 2 + Death Curse, Fire Blast, Insect Plague, **Whirl Wind**, Scare, Greater Healing, Beast Call |
| Phoebus thieves' chest | D:Create Wall, H:Poog's Vortex, S:Mithras' Bless, S:Sun Stroke, D:Death Curse |
| Mystalvision (Phoebus Dungeon) | S:Armor of Light, Major Healing, Disarm Trap, Holy Aim, D:Wood Spirit |
| Guard Bridge #2 barracks | H:Ice Chill, S:Disarm Trap, S:Radiance |
| Lansk Undercity shop | D:Create Wall, Wood Spirit, Cure All ($100 each) |
| Berengaria (Mud Toad) | S:Rage of Mithras, Summon Salamander, Holy Aim, Armor of Light, Major Healing |
| Mud Toad militia | H:Reveal Glamour, Water Summon |
| Snake Pit madman | D:Beast Call |
| Nergal | H:Big Chill, **S:Inferno**, H:Fire Light, D:Insect Plague, Scare |
| Byzanople vault | H:Dazzle, Big Chill |
| Freeport Magic Inc. / Order of the Sword | H:Dazzle, Mystic Might, Reveal Glamour, Sala's Swift, Vorn's Guard, Cowardice, D:Soften Stone / D:Soften Stone, S:Charger |
| Lanac'toor's Lab | S:Fire Storm, M:Zak's Speed, M:Kill Ray |
| Game Preserve bandits | S:Fire Column, Battle Power |
| Magic College | H:Fire Light, Elvar's Fire, Poog's Vortex, Ice Chill, Big Chill, Dazzle, Group Heal, Fire Summon |
| Zaton's grave | D:Brambles, Greater Healing, Cure All, Create Wall, Invoke Spirit, Beast Call, Wood Spirit |
| Dragon Valley NE chest | H:Sala's Swift, Vorn's Guard, Cowardice |
| Sunken Ruins / Old Dock statue | H:Earth, Air, Water Summon / H:Earth Summon |
| Dwarf Clan Hall | H:Mystic Might |

### 7.3 Weapons

Damage shown is what the engine actually rolls (see the "secondary damage" note in 9.2). Prices are purchase prices; shops pay half.

| Weapon | Class | Price | Damage | AV | AC | Requires |
|---|---|---|---|---|---|---|
| Hand Axe | Axe | 60 | 1d6 | | | STR 5 |
| Battle Axe | Axe | 70 | 1d12 | −1 | | STR 17 |
| War Axe | Axe | 700 | 1d12 | −3 | | STR 18 |
| Rusty Axe | Axe | 2000 | 1d20 | −3 | | STR 18 |
| Axe of Kalah | Axe | 7000 | 1d12, reach 50', returns | +4 | | STR 18 |
| Magic Axe | Axe | 700 | 1d30 | +1 | | STR 20 |
| Nature Axe | Axe | 1500 | 1d30 | −6 | | STR 18 |
| Flail / War Flail / Bladed Flail | Flail | 40 / 400 / 1000 | 1d6 / 1d12 / 1d12 | | | STR 10 |
| Runed Flail | Flail | 2000 | 1d20 | +2 | +1 | STR 14 |
| Barbed Flail | Flail | 2000 | 1d30 | | +2 | STR 16 |
| Spiked Flail | Flail | 3000 | 4d20 | +2 | +1 | STR 16 |
| Dagger / Ruby Dagger | Sword | 30 / 40 | 1d4 | +1 / +3 | | STR 3 |
| Shortsword / Broadsword | Sword | 50 / 60 | 1d6 / 1d8 | +1 | | STR 8 / 12 |
| Firesword | Sword | 900 | 1d12 | +2 | +1 | STR 17 |
| Lance Sword | Sword | 60 | 1d20, reach 20' | +1 | | STR 12 |
| The Slicer | Sword | — | 1d30 | +4 | +2 | STR 17 |
| **Dragon Tooth** | Sword | 6000 | **2d20, reach 60'** | **+8** | +2 | STR 12 |
| **Sword of Freedom** | Sword | — | **1d100** | **+15** | +5 | STR 15 (casts S:Inferno once blessed) |
| Polearm / Kingshome Pole Arm | Two-hander | 90 | 1d10 / 1d20 | +1 / +2 | | STR 13 / 16 |
| Greatsword (Magic Sword) | Two-hander | 80 | 1d12 | +1 | | STR 17 |
| Grand Sword | Two-hander | 5000 | 2d12 | +1 | | STR 22 |
| Mountain Sword | Two-hander | 2000 | 1d30 | +3 | +2 | Mountain Lore 2 |
| Glow Sword | Two-hander | 8000 | 1d30 | +1 | | STR 24 |
| Holy Lance | Two-hander | 9000 | 3d20 | +4 | | STR 13 |
| Heavy Sword | Two-hander | 8000 | 8d8 | −3 | −2 | STR 25 |
| Dragon Sword | Two-hander | 5000 | 4d20 | +3 | | STR 21 |
| Mace / Hammer | Mace | 40 | 1d8 / 1d10 | | | STR 10 / 12 |
| Long Mace (Byzanople) | Mace | 2000 | 1d20, reach 20' | +1 | | STR 15 |
| Holy Mace | Mace | 4000 | 1d20 (casts S:Exorcism) | +2 | +1 | STR 12 |
| Druid's Mace | Mace | 2000 | **1d4** in practice (casts D:Cure All) | +2 | +2 | STR 12 |
| Throw Mace | Mace | 4000 | 2d12, reach 30' | +1 | | STR 18 |
| Crush Mace | Mace | 4000 | 4d10 | | | STR 15 |
| Dwarf Hammer | Mace | — | 1d30, reach 60' | | | STR 20 |
| Spell Staff | Mace | 7000 | 1d10 | +5 | +8 | Low Magic 1 |
| Mage Staff | Mace | 20000 | 1d20 | +10 | | — |

**Missile weapons**

| Bow / crossbow | Price | AV | Range | Rate | Requires |
|---|---|---|---|---|---|
| Bow | 60 | | 20' | 1 | DEX 10 |
| Long Bow | 90 | +1 | 40' | 1 | DEX 14 |
| Great Bow | 310 | +2 | 50' | 1 | DEX 16 |
| Archer's Bow | 900 | +3 | 50' | 1 | DEX 18 |
| Magic Bow | 60 | +4 | 70' | 1 | DEX 10 |
| **Gatlin Bow** | 60 | | 20' | burst / **full auto** | DEX 10 |
| Crossbow | 60 | | 30' | 1 | DEX 12 |
| Tri-Cross | 600 | +1 | 30' | burst | DEX 15 |

| Ammunition | Damage | Notes |
|---|---|---|
| Arrow / White / Silver / Grey / Magic Arrow | 1d6 / 1d8 / 1d12 / 1d20 / 1d20 | |
| **Magic Quiver** | 1d4 | 63 arrows that **refill every round** — with the Gatlin Bow on full auto, ~40–50 damage per round |
| Bolt / Long Bolt / Pierce Bolt / Mega Bolt / Dead Bolt | 1d4 / 1d4 (+20') / 1d6 (+1 AV) / 1d20 / 1d20 | Dead Bolts can be refilled with S:Charger |

Thrown weapons (Javelin, Spear, Holy Spear 1d30, Bombs 1d30/2d30, Fire Spear, Boomerangs, Barbed Spear, Trident 2d20 that returns) must be thrown from slots 1–4 and mostly have to be re-readied after each throw.

### 7.4 Armour

| Body armour | Price | AC | AV | Notes |
|---|---|---|---|---|
| Cloth Armor / Pilgrim Garb / Royal Robe | 25 / 20 / 2000 | +1 | | Garb gets you onto the pilgrim ferry |
| Mage Cloth | 2500 | +3 | | Needs Low Magic 1; casts L:Mage Light |
| Leather / Brigandine | 50 / 80 | +3 / +4 | −1 | |
| Scale Armor | 250 | +6 | −2 | Early-game staple |
| Chain Armor | 310 | +7 | −3 | |
| Magic Chain | 6000 | +7 | | |
| Plate Mail | 3100 | +10 | −5 | |
| Magic Plate | 50000 | +10 | −2 | |
| Heavy Plate | 4000 | +12 | −6 | |
| **Dragon Plate** | 3100 | **+14** | −3 | Best body armour |

| Other armour | AC / AV | Notes |
|---|---|---|
| Gauntlets / Silver Gloves | +2 / +3 | |
| Shield | +2 | STR 10; usable with two-handers and bows |
| Large Shield | +3, −2 AV | $1000 — $100 in Freeport |
| Fire Shield | +2, −2 AV | Worst shield; sells well |
| Magic Shield | +3 (Phoebus copy +4) | |
| Dragon Shield | +5 | |
| Helm / Gem Helm / Black Helm / Dragon Helm | +1 / +2 / +3 / +4 (−1 AV) | Black Helm casts M:Zak's Speed |
| Lucky Boots / Golden Boots | +1 / +2 | |
| The Ring | +2 AC, +2 AV | Casts H:Cloak Arcane |
| Mage Ring | +4 AC, +1 AV | Needs Low Magic 3 |
| Magic Ring | +2 AC, +1 AV | Casts D:Whirl Wind |
| IBM PS/2 | +4 AC | Casts S:Guidance, unlimited |

All "full" shields (everything except the basic Shield) conflict with two-handers and bows.

### 7.5 Fistfighting damage

Unarmed damage by Fistfighting rank: 0 → 1d4, 1 → 1d6, 2 → 3d6, 3 → 5d6, 4 → 3d8, **5 → 5d8**, 6 → 3d10, 7 → 3d12 (rank 5 is actually the best). STR 20 plus Fistfighting 5 makes a formidable early brawler, though you can't Block without a weapon.

### 7.6 Summoned creatures

| Spell | Creature | HP | DEX | Armour | Attack |
|---|---|---|---|---|---|
| Air Summon | Air Element | 12 | 12 | 8 | 1d10 |
| Earth Summon | Earth Element | 15 | 14 | 10 | 1d20 |
| Water Summon | Water Element | 25 | 15 | 11 | 1d20 |
| Fire Summon | Fire Element | 35 | 18 | 15 | 2d20 |
| Beast Call | Beast | 13 | 16 | 7 | 1d12 |
| Invoke Spirit | Spirit | 13 | 18 | 12 | 3d10 |
| Wood Spirit | Wood Spirit | 19 | 16 | 9 | 1d12 |
| Summon Salamander | Salamander | 23 | 24 | 10 | 1d10 |

Summons last about 4 "hours" per Power point, need an empty slot, and can't be cast in combat.

### 7.7 Useful unique items

| Item | Where | Use / value |
|---|---|---|
| Magic Lamp | Slave Estate floorboard chest | Permanent light; unsellable |
| Healing Potion | Tars Underground, Guard Bridge #2, Lanac'toor's Lab, Dwarf Clan Hall | S:Heal (first two) or S:Major Healing (last two) |
| Wand | Mystic Wood Lagooners | S:Major Healing |
| Battle Wand | Lanac'toor's Lab | S:Battle Power |
| Speed Wand | Underworld Rusty Axe cache | M:Zak's Speed |
| Ice Wand | Old Dock statue | 10-point H:Ice Chill |
| Dragon Horn | Dwarf Clan Hall | 12-point S:Rage of Mithras |
| Beast Horn / Blow Horn | Enkidu's statue / Phoebus vault | D:Beast Call / D:Whirl Wind |
| Ankh | Mud Toad shop, $50 | Heals the Lansk dragon |
| Lantern | Mud Toad shop | L:Mage Light |
| Mirror | Slave Estate | Petrifies the Gaze Demon |
| Shovel | Phoebus Dungeon armory | Digs through the dungeon cave-in |
| Jewels / Crown / Dragon Tears / Rare Books | Snake Pit / Kingshome Dungeon / Dragon Valley / Kingshome | Sell for $4000 / $2500 / $2500 / $1000 |
| Dragon Stone / Dragon's Eye | Many places; Stones $250 in shops | +20 / +30 Power |

### 7.8 Shops

| Town | Shop | Notable stock |
|---|---|---|
| Purgatory | Black Market | Basic weapons, bows, armour to Scale, Dragon Stones ($250) |
| Purgatory | Magic Shoppe | All Low Magic, free |
| Lansk Undercity | Dr. Death's / Exeter's / EZ Paperwork / Illegal Magic Shoppe | Weapons; armour to Plate, Shields; passes and tickets; Druid scrolls ($100) and Dragon Stones |
| Mud Toad | Souvenir shop | Lantern, Ankh, Dragon Stones, swords, bows, ammunition |
| Siege Camp | Black Market | Bladed Flail, basic weapons, Chain, Shields, Large Shields |
| Byzanople | Bart's / Marik's | Long Mace, Barbed Spear, flails / Scale, Chain, Plate, Large Shields, Dragon Stones |
| Freeport | Ryan's / Freeport Arms / Bewitching Potions / Magic Inc. | Heavy Plate, **$100 Large Shields** / Bladed Flail, Hammer, Long Mace / Dragon Stones / High Magic scrolls and D:Soften Stone ($1000) |
| Several towns | Healers | $4 per Health point |

### 7.9 Notable foes

| Foe | Where | Notes |
|---|---|---|
| Drunks, Born Losers, Fanatics, Big Dogs | Purgatory | Easy early XP |
| Gladiators | Purgatory Arena | Level-4 readiness test |
| Humbaba | Purgatory NE | 60–110 HP, 3d10; $1000 from Clopin |
| Stosstrupen | Phoebus and elsewhere | 8d8, Stun only |
| Gaze Demon | Slave Estate | Use the Mirror instead |
| Murk Trees | Quag, War Bridge | Up to 8d10 — save first |
| Guardians, Stone Demon | Necropolis | Stone Demon has 5000+ HP — walk past |
| Ugly's crew | Smuggler's Cove | Disarm the Seadogs, then area spells |
| Philistine | Magic College | 200–300 HP in an anti-magic room |
| Dragon Warriors, Cockatrices, Mages | Dragon Valley | Run from Mages + Cockatrices |
| Dragon Queen | Dragon Valley | DEX 100, 10d12 breath — use the Gem, don't fight |
| Young Dragons, Liches | Nisir | Young Dragons 40–420 HP with breath |
| Namtar | Nisir, Underworld | Five fights in all (see 5.27–5.28) |

### 7.10 The paragraph booklet

The manual's booklet has **147 paragraphs**. According to Ben Cordes's decompilation, the game never refers to these **19 fake ones** — they exist to mislead readers who read ahead: **2, 8, 12, 31, 40, 44, 54, 78, 95, 112, 116, 129, 132, 133, 135, 136, 139, 140, 147.** The manual itself warns that some paragraphs are "pure ya-ya" and that acting on them can be hazardous. Notable traps: #8 suggests the Morgue escape won't work (it does), #44 suggests paint repairs Mud Toad (it doesn't — D:Create Wall does), #54 claims Lanac'toor revives (he never does), #112 promises "free" riches in Dragon Valley (they aren't).

---

## 8. Tips & strategy

- **Bandage is your economy.** A dedicated medic whose 10 + Bandage keeps pace with your fighters' Health means free full healing after every fight and far fewer Dragon Stones spent.
- **Give everyone Low Magic.** L:Mage Fire turns fighters into 30' attackers, and Low Magic unlocks the Miscellaneous spells (M:Kill Ray for everyone late in the game).
- **AC beats DV.** Armour subtracts from every hit; pile it on, and hand old armour down to your casters (armour doesn't hinder spellcasting).
- **Range wins fights.** Get bows on the back row early; the Gatlin Bow + Magic Quiver and the 60' Dragon Teeth dominate the late game.
- **Choose Fight, not Advance,** when enemies are 20' away — let them walk into your blows.
- **Heal pre-emptively.** Casting a heal on someone who *might* be stunned this round costs less than reshuffling a downed fighter. Keep slow (low-DEX) healers so group heals land at the end of a round.
- **Watch Health, not just Stun.** Repeated knock-outs and re-heals drain Health at half rate; that is how characters die.
- **Run from bad draws.** Fixed random encounters re-roll if you leave and come back; wandering ones vanish if you flee.
- **Use the free Power.** The Purgatory pool, the Forlorn pool, and especially the Underworld Refresh Pool (reachable from Salvation's staircase late in the game) save hundreds of Dragon Stones.
- **Inventory is tight** (12 items). Sell or drop old gear freely — money is never a problem after Purgatory — but never quest items.
- **Don't fight what you don't need to fight:** Mystalvision in Phoebus (you're captured anyway), the Stone Demon, the Dragon Queen, the Scorpion guards (use the Totem), Ugly's pirates on your first visit.
- **Things that ruin a game:** dropping the Golden Boots or Dragon Gem; stopping the hunchback in the Phoebus Dungeon (loses Phoebus and Berengaria); leaving Phoebus without revisiting the tavern (no Berengaria scrolls later); losing to Prince Jordan (stuck in a cell forever); taking the fake Sword in Freeport. Keep backups.

---

## 9. Cheats & exploits (no trainer needed)

Legend: **[Verified]** = two independent sources, or reverse-engineering/binary evidence; **[Reported]** = a single source. "RE" marks claims that come from Ben Cordes's decompilation of the PC data files.

### 9.1 Built-in cheat codes, debug modes and launch switches

No built-in cheat codes, debug menu or hidden key combinations are known for the DOS version. Ben Cordes decompiled the whole PC game and documents many leftover easter eggs, but no cheats. The command-line switches are limited to:

- **`DRAGON CONFIG`** — re-runs the hardware configuration program (graphics, sound, mouse); press **S** to save the settings. **[Verified]** (IBM reference card; first run does this automatically)
- **`DWTRAN`** — the Bard's Tale I/II character transfer utility (see 2.5). **[Verified]** (IBM reference card; Wikipedia)

Leftovers you can see but not unlock without editing files: the **Merchant** skill (some scripts test for Merchant 2, e.g. the Guard Bridge #2 customs haggle and Ugly's door), the spells **Light Flash** and **Prison** (no scrolls exist), a "Guns" item type, and items that exist only in data (Dragon Wand, Elixir, Great Plate). **[Reported — RE]**

Easter egg you *can* trigger: in the north-east corner of the Adventurers' room in the Tars Underground, **U**se Arcane Lore for a message from the bridge of the starship *Enterprise*. **[Reported — RE]**

**Not DOS features** (so they will not work in the game covered here):

- **Ctrl+B auto-bandage**, a party-data viewer, a state-flag editor and a map dump are conveniences of Ben Cordes's **DragonJars** re-implementation, not of `DRAGON.COM`. **[Verified]** (DragonJars README; the IBM reference card lists no such keys)
- **Alt+E to view the ending** is listed by GameSpot for the **Amiga** version only. **[Reported]**
- GameSpot's "quick cheap Druid Magic" tip (a character with Strength over 20 visits the Mystic Wood via the Underworld) is filed under the **Apple II**, but it is simply the Enkidu wrestling reward described in 9.2, which the DOS game has too.

### 9.2 Gameplay exploits and bugs

**Character-point farming**

- **"Begin new game" keeps your party.** At the load prompt, **B** (instead of **C**) wipes the world and your items but keeps characters' experience, levels, attributes, skills and spells (and NPCs). This is the official restart option. **[Verified]** (IBM reference card; Cordes; ClassicGaming)
- **Repeatable Leap of Faith: +5 CP per character per new game.** In Irkalla's Realm in the Underworld, step over the railing to the north for +5 CP. Combined with the restart above, you can repeat it as often as you like: get a blessing from the Purgatory Irkalla statue (sacrifice any item, retry until she's pleased), dive into the Apsu Waters, walk to Irkalla's Realm, leap, save, restart. Each loop is ~5 CP — enough for Low Magic on a fighter, or two loops for a new magic school. **[Verified]** (Cordes; ClassicGaming; CRPG Addict reader comment)
- **Enkidu for every character.** The Druid Magic 2 + seven spells reward is recorded per character, not per game, so after a restart a different character can wrestle Enkidu. Cordes's decompilation puts the check at STR vs 1d8+15 (STR 15 never wins, STR 24 always wins); ClassicGaming reports needing STR 21+ (22 on Amiga). **[Verified]** that it repeats per character; the exact STR threshold is disputed.
- **Universal God +3 attributes** is once per character and cannot be farmed. **[Reported — RE]**

**Gold and items**

- **Purgatory Arena gear loop.** The Arenamaster hands out free gear whenever your party has fewer than three items per character. Drop surplus items, take the most valuable thing offered (Battle Axes, $35 resale each), run from the Gladiators (you lose only the gold you carry), sell the axes at the Black Market, buy armour, repeat. Enough to put the whole party in Scale Armor before leaving Purgatory. **[Reported]** (Cordes; ClassicGaming confirms the free Arena gear)
- **Infinite Dragon Teeth.** The dead dragon in Dragon Valley never runs out of Dragon Teeth — the best practical weapon in the game, and a bottomless sales item (Cordes: $3000 each; a CRPG Addict reader recalled ~$5000). **[Verified]** (Cordes; ClassicGaming; CRPG Addict reader comment)
- **The Guard Bridge #2 "creaky chest" bug.** The barracks chest's lock is handled like a door, so the game never remembers it was looted: return as often as you like for more Healing Potions, Grey Arrows (1d20), $500 and a Runed Flail (sells for $1000). Healing Potions are a zero-Power heal anyone can use. **[Reported — RE]**
- **Endless Pilgrim Garb** from the Kingshome wardrobe; **endless Papers** from the Lansk Governor's Office (each turns into a $100 Governor's Pass) — slow gold, but unlimited. **[Reported]**
- **Freeport Large Shields** cost $100 instead of $1000 (a data error the DragonJars author "fixed"). Cheap +3 AC. **[Reported — RE]** (Cordes's walkthrough and the DragonJars bug list are by the same author)
- **S:Charger on scrolls.** Scrolls are just single-charge items. Cast S:Charger on a scroll to give it extra charges, and one scroll can teach several characters (give it at least two charges — it disappears when it hits zero). Best uses: spread M:Zak's Speed and M:Kill Ray to everyone; duplicate D:Soften Stone or S:Inferno on a later playthrough. **[Reported]** (Cordes) A 1990 review of the IBM version recommends recording a macro to charge items repeatedly and gives **49 charges** as the most any item can be boosted to. **[Reported]** (Wyvern, rec.games.misc, 1990)
- **S:Charger unlocks hidden powers.** Some items have a spell attached but no charges: the Necropolis Magic Chain and the Underworld Bombs (M:Zak's Speed), the Mage Ring (D:Whirl Wind), the Snake Pit Branches (D:Beast Call), the Luck Wand (L:Luck). Charge them to use them. **[Reported — RE]**

**Experience**

- **Rat grinding on Guard Bridge #1.** Stand on the bridge and hold **Esc**; packs of Rats keep attacking. They die to any hit and give 10 XP each — ideal with a cheap area spell (a 1-point S:Inferno later). Recharge at the Forlorn pool to the south. **[Verified]** (Cordes; CRPG Addict reader comment)
- **Re-rolling fixed encounters.** Many fixed fights pick their monsters at random; flee and step back in to get an easier (or richer) group. **[Verified]** (Cordes; CRPG Addict)
- **Re-enlisting.** You can enlist in Phoebus repeatedly to get a free trip to the Siege Camp, even after the war is over; leaving the camp and returning resets the guards' memory. **[Reported]**

**Combat and movement quirks**

- **Block always works** against the first melee attack, so a whole front line Blocking while archers shoot is a near-risk-free tactic against single big melee foes (Namtar's first form). **[Reported — RE]**
- **Spell targeting picks a slot, not a person** — exploit it by moving a character into a slot you've already targeted with a heal. **[Reported]**
- **Fire clears the Necropolis spider corridor.** One L:Mage Fire (or any fire spell) cast into the webbed hall burns out all the spiders. **[Verified]** (Cordes; ClassicGaming)
- **Sealing Lanac'toor's lab.** Stand on the one-way Underworld staircase, press **Esc** at the exit prompt, then cast D:Create Wall: every encounter in the lab disappears and you can still leave by the stairs. **[Reported — RE]**
- **Freeport fake-sword logic bug.** Revealing the fake Sword of Freedom should empty Freeport, but the townsfolk only flee when you step on one particular square of the island or leave the city — so you can reveal it and keep shopping, as long as you don't leave until you're done. **[Reported — RE]**
- **Walking through walls.** The Tars Underground spinner changes your facing without redrawing the view, so your next step can pass through a wall. D:Soften Stone on a board's outer wall (Kingshome Dungeon, Dwarf Clan Hall) lets you wander off the map until coordinates wrap at 256. Curiosities only. **[Reported — RE]**
- **Purgatory exit bug.** Leaving Purgatory east from the north-east corner puts you on the south side of the bay near the Forlorn pool (but without the Slave Camp friendship flag). **[Reported — RE]**

**Original-engine bugs worth knowing** (all fixed or optional in DragonJars) **[Reported — RE]**

- Reach weapons never use their listed "long range" damage: the Axe of Kalah rolls 1d12 even at 50', the Throw Mace 2d12.
- The **Druid's Mace does only 1d4** — its 1d20 is in the unused secondary slot. Use it as a Cure All wand, not a weapon.
- **Thrown weapons use your Fistfighting skill** for AV, not Thrown Weapons, and can't be thrown from the back row. Don't buy Thrown Weapons ranks.
- Casting a spell scrambles your temporary AV/DV for that round.
- The **Dwarf Hammer** chest in the Dwarf Ruins shares a flag with the locked chest behind the wizard's house in the Slave Camp; open one and the other disappears.
- The automap never draws walls on a board's east edge.
- **Wrong exit squares:** leaving Purgatory to the **north** puts you at (15,5) on the Forlorn map instead of the intended (13,5), and the **Pilgrim Dock** exits land a couple of squares off.
- **Depths of Nisir, icy-winds region:** one spinner is misplaced and one special square carries the wrong event code. If the spinner area there behaves oddly, that is the original data, not your mapping.
- An occasional display glitch in the party panel comes from a wrong screen-region offset (cosmetic).

### 9.3 Save and file tricks

- **Multiple save slots by copying `DATA1`.** On the PC, `DATA1` is a chunk-based archive holding your characters and your one saved game; `DATA2` is static. The party roster consists of seven contiguous 512-byte (`0x200`) records (4 player characters + 3 NPCs), storing attributes as current/base byte pairs, 27 skill levels, Health/Stun/Power, and 12 inventory slots, with names encoded in high-bit ASCII (bit 7 set on all but the last character). Quit the game, copy `DATA1` to a backup name (e.g. `DATA1.TARS`), and copy a backup back over `DATA1` to restore. Do this before every new area, Quag crossing, Dragon Valley and Nisir. It also lets you keep several parties. **[Verified]** (Cordes; the IBM reference card's DWTRAN instructions write imported characters into `DATA1`; confirmed by repository reverse-engineering)
- **Save-scum the random checks.** Irkalla's blessing, the Tars slab, the Purgatory harbour jump and Enkidu's wrestling are all retryable rolls with no penalty for failure; Murk Tree fights and the Nisir battles are where a reload most often saves a character. **[Reported]** (Cordes)
- **Re-roll the party for free.** Creation uses points, not dice, so there's nothing to re-roll — but a new character can't be created in a continued game, so build all four before pressing **B**. **[Verified]** (reference card)
- **Macros:** record **U, [medic], S, A, B, [target]** on Alt+F1 and bandage with a single key; macros are lost when you quit. **[Verified]** (IBM reference card; CRPG Addict)
- **DOSBox speed:** use DOSBox's **Ctrl+F12 / Ctrl+F11** to speed up or slow down the emulated CPU — handy for long walks and rat grinding; slow back down if combat text flies by (the ← / → keys also change combat message speed in game). **[Reported]** (DOSBox documentation)
- **Copy protection:** it is just the manual's paragraph booklet. Use any copy of the manual — and skip the fake paragraphs listed in 7.10. **[Verified]** (manual paragraph book)
- **Difficulty:** there is no difficulty setting. **[Verified]** (reference card and manual)

For direct memory/save editing, see the [Dragon Wars trainer](../DragonWarsTrainer/README.md).

---

## 10. Sources

**Confidence legend:** **[Verified]** — confirmed by two independent sources or by reverse-engineering/binary evidence; **[Reported]** — one source only; "RE" — from Ben Cordes's decompilation of the PC data files (single author, but code-level evidence). Where the printed manual and the decompiled data disagree (spell costs and effects, weapon damage), this guide follows the data.

**This repository**
- `DragonWarsTrainer/README.md`, `AGENTS.md`, and the game-knowledge code (`src/DragonWarsTrainer/Game/RosterFormat.cs`, `SkillBook.cs`, `SpellBook.cs`, `ItemCatalog.cs`, `ItemTemplates.cs`, `MapBook.cs`, `ParagraphBook.cs`, `BoardMap.cs`) — skill/spell names, the board list, Dragon Stone/Eye values. The default party's statistics are asserted by the trainer's `test/FormatCheck` harness against a live memory dump.

**Primary documents**
- *Dragon Wars* manual (Interplay, 1989), including the paragraph booklet — <https://mocagh.org/ea/dragonwars-manual.pdf>
- Reference card, IBM/Tandy & compatibles — <https://mocagh.org/ea/dragonwars-alt-refcard.pdf>
- Reference card, Commodore 64/128 — <https://mocagh.org/ea/dragonwars-refcard.pdf>
- Reference card, Apple IIe/IIc/IIGS — <https://www.mocagh.org/ea/dragonwars-refcard-alt.pdf>

**Walkthroughs and analysis**
- Ben Cordes ("FraterRisus"), *Yet Another Dragon Wars Walkthrough* v3.1 (2025), built on a full decompilation of the PC data files (CC BY-NC-SA 4.0): guide <https://walkthroughs.hitchhikerprod.com/dragon-wars/>, walkthrough <https://walkthroughs.hitchhikerprod.com/dragon-wars/walkthrough/>, magic <https://walkthroughs.hitchhikerprod.com/dragon-wars/magic/>, items <https://walkthroughs.hitchhikerprod.com/dragon-wars/things-and-stuff/>, maps <https://walkthroughs.hitchhikerprod.com/dragon-wars/maps/> (Purgatory, Magan Underworld and Freeport pages consulted)
- DragonJars engine re-implementation and its list of fixed original bugs — <https://github.com/fraterrisus/dragonjars> (re-read for this pass: the Purgatory/Pilgrim Dock exit squares, the Nisir icy-winds spinner and the display offset were added from it; it also notes that the Steam release's data files were reassembled with some differences)
- Jeanne "Wyvern" Harlan-Marriott, review of the IBM version, rec.games.misc, 18 September 1990 (tips; the 49-charge limit) — <https://discmaster.textfiles.com/file/16071/PCPP_GG2.iso/PCPP/hints/drgnwars.txt.htm>
- GameSpot, *Dragon Wars* cheats (Apple II and Amiga tips; seen in search results) — <https://www.gamespot.com/games/dragon-wars/cheats/>
- Web search made for this pass: "Dragon Wars" cheats/exploits/bugs. It found no DOS cheat codes. The TCRF page for the DOS version could not be read (the site served an anti-bot page instead of the article).
- ClassicGaming.cc Dragon Wars walkthrough (DOS) — <https://www.classicgaming.cc/pc/dragon-wars/walkthrough>
- The CRPG Addict, *Dragon Wars* series (2013), including reader comments — <https://crpgaddict.blogspot.com/2013/06/game-100-dragon-wars-1989.html>, <https://crpgaddict.blogspot.com/2013/06/dragon-wars-won.html>
- Wikipedia, *Dragon Wars* — <https://en.wikipedia.org/wiki/Dragon_Wars>
- DOSBox special keys — <https://www.dosbox.com/wiki/Special_Keys>
