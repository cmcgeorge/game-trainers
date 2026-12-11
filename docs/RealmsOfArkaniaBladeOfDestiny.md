# Realms of Arkania: Blade of Destiny — Clue Book & Strategy Guide

*Attic Entertainment Software / Sir-Tech Software (North America) and U.S. Gold (Europe), 1993 — English edition of* Das Schwarze Auge: Die Schicksalsklinge *(Fantasy Productions, 1992) · Covers: IBM PC DOS, English CD release v3.09 (the GOG edition) under DOSBox*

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

A note on wording. Where this guide says **"the game code"** it means one of two things: checks made directly
against the English v3.09 `BLADEM.EXE` and `BLADE.DAT` shipped by GOG, or the *Bright Eyes* project's
line-by-line decompilation of the German v3.02 executable, whose logic the English release shares. Where the two
could differ, the text says which one was checked.

---

## 1. The game at a glance

### Premise

Thorwal, a seafaring Viking-like realm in the north-west of the continent of Arkania, is threatened by an Orc
horde massing on the Orc Skull Steppes. Hetman Tronde Torbensson has studied the old legends and believes the
horde can be turned back if its chieftain is cowed — and the one weapon the Orcs truly fear is **Grimring**,
the sword of the hetman Hyggelik, who led an expedition into the Orcish lands decades ago and never came back.
Hyggelik's tomb, and the sword with it, lie somewhere in enemy territory. The expedition's survivors and their
descendants each kept a piece of a map to it.

### How you win

1. Accept the Hetman's mission in Thorwal.
2. Collect pieces of the treasure map from informants scattered across the Thorwal region (you need **7 of the
   9** real pieces).
3. Find **Hyggelik's Ruin** in the Orcish lands and take Grimring from the undead Hyggelik.
4. Find the **Orcs' Cave** and read the Orcish attack plan it holds.
5. Intercept the Orc army on the road between Phexcaer and Hermit's Lake and win the champions' duel with
   Grimring — **before the deadline** (see below).

### What kind of game it is

A party-based, first-person CRPG built on the German pen-and-paper system *Das Schwarze Auge* ("The Dark Eye").
Up to six heroes (plus one computer-controlled NPC) explore towns and dungeons in a step-based 3D view, travel
overland on a strategic map, and fight turn-based tactical battles on an isometric grid. The rules are dense:
14 attributes (including seven *negative* ones such as Claustrophobia), 52 skills, 85 spells, hunger, thirst,
disease, poison, weather, weapon breakage and a calendar that matters.

### The deadline

The game has a hard time limit, confirmed in the v3.09 executable:

| Date (Arkanian calendar) | What happens |
|---|---|
| 17 Praios, 15 Hal | The shipped starting save begins here, 08:03 in the Temple of Travia, Thorwal. |
| 10 Peraine, 17 Hal | From this day the Orc army is on the road between Phexcaer and Hermit's Lake and the final battle can take place. |
| 17 Peraine, 17 Hal | **Game over** — the Orcs have marched. |

That is roughly 2 years and 9 months of game time (about 1,000 days). It is generous, but long sea voyages,
weeks of convalescence and repeated slow wilderness treks add up. If you reach the Orc camp early **and have
already read the Orcish Document**, the game offers to let you wait for the army, jumping the date forward to
10 Peraine 17 Hal (see §5.9).

### Version notes

- **v3.09 English CD** is the build this guide covers (the version string is in the executable; GOG ships it).
  The German original (v3.02 and earlier), the Amiga version and the CD voice edition share the same design.
- The **2013 remake** (*Blade of Destiny HD*, Crafty Studios) is a different program with its own balance and
  bugs; nothing in this guide is checked against it.
- The printed manual contains at least two rules that do not match the v3.09 program: the experience table
  (§4.4) and the penalty for saving outside a temple (§4.11).

### Running it today

- **GOG edition.** The GOG package runs the game in a bundled DOSBox. The default launcher runs `INTRO` and then
  `BLADEM`; a second shortcut runs `SOUND.BAT` to choose sound hardware. The supplied DOSBox configuration uses a
  fixed CPU speed of 12,000 cycles and 16 MB of memory.
- **Start-up sequence.** The game asks for **Novice** or **Advanced** mode, then a copy-protection
  question, then offers **Generation** (the character generator) or the main game, then a saved game to load
  (*Start* loads the six pregenerated heroes in Thorwal).
- **Copy protection.** Each prompt is one of two kinds: *"Open your manual to page X and enter the word in line Y,
  word Z"*, or *"What is the name of the town to the north/east/south/west of town X (see the four-colour map)?"*.
  GOG includes `passwords.pdf`, an answer list for the manual questions. For a map question, use the overland map
  shown at any signpost or common sense about geography. You get three attempts; in the German v3.02 code every
  attempt draws a fresh random question, so a question you cannot answer is simply skipped by guessing.
- **Speed.** The game has its own *Adjust Performance* setting under Game Options (default 4; 1 is fastest
  combat, 10 slowest). DOSBox's own cycle hotkeys (Ctrl+F11 / Ctrl+F12) also work.

---

## 2. Getting started

### 2.1 Novice or Advanced

| Mode | You handle | The game handles |
|---|---|---|
| **Novice** | Party choice, exploration, combat | All skill and spell increases at level-up; it also highlights the best hero for every skill check (haggling, healing, lockpicking…). |
| **Advanced** | Everything, including where each level's skill/spell increase attempts go and the AT/PA split of combat skills | Nothing extra. |

The mode is chosen every time the program starts; a party can switch by restarting. Advanced mode is
recommended once you understand the system, because the automatic Novice increases spread points thinly.

### 2.2 The pregenerated party

Loading *Start* gives six level-1 heroes (values read from the shipped `.CHR` files):

| Hero | Archetype | Life (LE) | Astral (AE) | Purse | Notable |
|---|---|---:|---:|---:|---|
| Arbosh | Dwarf | 40 | — | 120 D | Best-funded hero; DX 13, ST 13 |
| Rhenaya | Warrior | 30 | — | 3 D | CR 14, solid melee |
| Hjaldis | Thorwalian | 30 | — | 20 D | Low magic resistance |
| Talimee | Silvan Elf | 25 | 25 | 6 S | Archer/caster |
| Tamion | Druid | 30 | 25 | 1 S | Domination magic, healer |
| Yarano | Magician | 25 | 37 | 8 D 3 S | Main spellcaster |

It is a reasonable, balanced party. It lacks a dedicated lockpicker and has only one strong healer.

### 2.3 Creating your own heroes

Choose **Generation** at start-up (or run `GEN.EXE`). Newly created heroes join at the **Temple of Travia in
Thorwal** (*Add Character*). The steps:

1. **Name** (abbreviated if longer than seven letters on some screens) and **sex** (purely cosmetic).
2. Either **Choose Archetype** (the game assigns the minimum attributes — weaker heroes: positives no higher than
   12, negatives no lower than 3) or **New Attributes**, where you place seven dice rolls of 8–13 into the
   positive attributes and seven rolls of 2–8 into the negative ones, then **Select Archetype** from the list
   you qualify for.
3. **Change Attributes** trades points: raising a positive attribute by 1 costs raising negatives by 2; lowering a
   negative by 2 costs 1 positive point. Positives stay within 8–13, negatives within 2–8, and once you move an
   attribute in one direction you cannot reverse it.
4. Magicians choose a school (*Arcane Lore*); in Advanced mode they can trade spell attempts for skill attempts
   (and vice versa) and trade 10 spell attempts for extra astral points.
5. Pick a portrait, distribute skill and spell increase attempts (Advanced), **Save Hero**.

Requirements as printed in the manual (positive values are minimums; the manual prints negative limits either as
a plain number or as "<4"; treat both as ceilings — the shipped Dwarf has Claustrophobia exactly 4, so "<4"
evidently allows 4):

| Archetype | Requirements | Special training | Magic |
|---|---|---|---|
| Jester | CR 12, DX 12, AG 12, SN 7 | Survival techniques | None |
| Hunter | AG 12, IN 12, CL 7 | Missile weapons, hunting | None |
| Warrior | CR 13, ST 12, VT <4 | Combat, survival | None |
| Rogue | CR 12, DX 13, AG 13 | Thievery, city skills | None |
| Thorwalian | CR 12, ST 13, SN 7 | Combat | None |
| Dwarf | DX 12, ST 13, CL <4, AV 7 | Smithing, axes | None |
| Warlock / Witch | CH 13, IN 12, AC <4 | Nature, social, intuition | Non-book magic |
| Druid | CR 13, WD 12, NE <4 | Nature | "Dark" domination spells; no metal armour or weapons |
| Magician | WD 13, CH 12, SN <4 | Survival, science, lore | Full book magic, wand spells, meditation |
| Green Elf | WD 13, AG 12, AV <4 | Nature, social, body, missiles | Natural magic |
| Ice Elf | AG 13, IN 12, AC <4 | Nature, endurance, perception | Yes |
| Silvan Elf | AG 13, IN 13, AV <4 | Nature, survival, bow | Yes |

Starting life: most heroes 30 LE, Magicians 25, Dwarves 40 (manual; the shipped Silvan Elf also starts with 25).
Starting astral energy: Magicians 30, other casters 25 (manual). The **deity** is set by the birth month and gives each hero a patron for temple miracles (§4.10).

### 2.4 Party building

The official cluebook's testers, and practice, agree on a few points:

- **Two or three solid fighters** (Warrior, Thorwalian, Dwarf). A Dwarf brings the most starting money, high magic
  resistance and good lockpicking; put him at the front in dungeons.
- **At least two casters**, ideally of different traditions: a **Magician** (Fulminictus, Ignifaxius, Foramen,
  Penetrating, wand spells) plus an **Elf** or **Druid** (healing, Somnigravis, missiles).
- **A missile user** — any Elf or a Hunter. Crossbows are excellent on Green and Ice Elves.
- Cover the key **skills**: Treat Wounds/Poison/Disease, Herb Lore, Survival/Track (food in the wild), Perception
  and Danger Sense (traps), Locks, Haggle, Tongues (to read the Orcish Document), Swim and Climb.
- One tester's "power party": female Warrior, male Dwarf, Ice Elf, Silvan Elf, Green Elf and a combat Magicienne.
  Another: two Thorwalians, a Rogue, two Magicians and a Hunter.
- One cluebook tester rates the Warlock/Witch as the weakest archetype in this game (few useful spells, weak in melee).

### 2.5 The first hour

1. **Shop in Thorwal.** The developers recommend the arms dealer **Grollo** (#26 on the Thorwal key), the
   merchant **Ardo Stoerrebrandt-Grassberg** (#33) and **Minna Musporeiken's** herb shop (#35, across from the
   Temple of Peraine). Buy armour for every body slot, a weapon and a spare, torches or a lantern plus a
   tinderbox, two sets of lockpicks, rope, food and waterskins, a healing potion and Four-leaf Loneberries for
   everyone.
2. **Visit taverns.** Before long a tavern announcement says the Hetman is looking for heroes.
3. **See the Hetman** at the Hetman's Ottaskin (#46, high above the west of town). Accept the mission. Asking
   about payment gets you a **writ** (letter of introduction) that admits you to the **Armory** (#42), where the
   town pays for equipment up to a budget of 10–60 ducats. In the game code that budget grows with how boldly
   you answer the gate guards and the Hetman; the "one question" reply is the one that hands over the writ at
   once. The Hetman names **Isleif Olgardsson in Felsteyn** as your first lead.
4. **Clear the first dungeon.** At the Fortress entrance in the south-west (#40, "Old Ugdalf") bark at the young
   guard and insist on seeing **Master Dramosch**. The academy's cellars have been invaded by brigands and a
   student is missing (§5.5.1). Stay on the upper levels until your heroes have a level or two.
5. **Listen at the Four Winds** (#38): the tale of the **Ship of the Dead** told there is useful if you ever meet
   that ship at sea.

---

## 3. Controls

The game is mouse-driven: left-click to select, right-click (or Esc) to open or close menus and to stop
travelling. The keyboard covers most actions.

### 3.1 General keys

| Key | Action |
|---|---|
| Arrow keys | Move forward / back, turn left / right in the 3D view; move the cursor in menus |
| Page Up | Open the option menu (character generator, review screens) |
| Page Down | Close the menu |
| Esc / right mouse button | Back out of a menu or dialogue; stop travelling and make camp |
| Return / Space | Confirm |
| P | Pause; any other key resumes |
| Double-click a portrait | Review that hero |
| Click a portrait, then another | Swap the two heroes' marching positions |

### 3.2 Main screen icons

| Icon | Use |
|---|---|
| Split Team / Unite Team / Next Team | Divide the party into independent groups (time passes for all of them); reunite only when both are on the same square. Many dungeon puzzles need one hero holding a lever while the others move. |
| Game Options | Load, Save, Erase Character, **Examine Map** (the collected treasure-map pieces), View Diary, Adjust Performance, Toggle Sound, End Game |
| Map | The automap of the current town or dungeon level |
| Cast Spell | Cast a healing or utility spell outside combat |
| Camp | Make camp: guard duty, Use Talent, Magic, Sleep |
| Visit Market | Appears on market squares |
| Open Door / Close Door / Open Chest | In dungeons. Locked doors: Break Down (put your strongest heroes in front), Pick Lock (lockpicker in front), or cast **Foramen** (unlocks permanently) |

### 3.3 Review screen (right-click for options)

Change Name, Use Object, Drop Object (dropped items are gone for good), Sickness, Poisoning, Use Talent, Cast
Spell, AT/PA values, Skills, Magic Skills (the last three only in Advanced mode). Drag an item onto the mouth icon
to eat, drink or take a herb or potion; onto the eye icon to examine it. Hand an item to another hero by selecting
it and scrolling to that hero with the arrows under the portrait. Identical stackable items merge into one slot.

### 3.4 Combat options and movement-point (MP) costs

| Option | Cost | Notes |
|---|---:|---|
| Move | 1 MP per square | No diagonals; up to 8 MP per round unless encumbered. Leaving the arena edge flees (the hero is out for that fight and the party may end up split). |
| Attack | 3 MP, ends turn | Melee needs an adjacent target. Missile or thrown attacks need a straight, unobstructed line of up to 10 squares, the weapon in the right hand and ammunition in the left. Modes: Aggressive, Normal, Careful. |
| Guard | 3 MP, ends turn | Strikes anything that moves adjacent; better parry |
| Cast Spell | 5 MP, ends turn | Needs a straight, unblocked line |
| Use Item | 3 MP, ends turn | Only the item in the left hand |
| Change Weapon / Exchange Item | 2 MP | Swap the right- or left-hand item; the turn continues |
| Check Values | — | Current AT, PA, armour, weapon, LE, AE, poisons, spells |
| Wait | ends turn | |
| Repeat Options | — | Repeat last round's orders |
| Computer Fight | — | Auto-battle, with or without magic; any key takes control back |
| Quit & Reload | — | Abandon the fight and load a save |

Hit-display colours: red + number = a hero was hit; green + number = an enemy was hit; blue = a hero fumbled;
orange = an enemy fumbled; light red = absorbed by armour; yellow = parried; brown = weapon broke; pink = hero
unconscious.

### 3.5 Camp options

Set Guard Duty (three shifts; guards sleep less), Replenish Stocks (hunt/find water; two tries a night, each hero
once), Use Skill (Treat Wounds/Poison/Disease, Alchemy with set, containers, herbs and recipe), Use Magic
(Meditate, Wand Spell, Cast Spell), Gather Herbs, Sleep (heroes wake at 08:00). The party camps automatically at
20:00 when travelling.

---

## 4. How the game works

### 4.1 Attributes

Seven **positive** attributes (higher is better; new heroes 8–13, the level-up ceiling is 20) and seven
**negative** traits (lower is better; new heroes 2–8). Each is shown as a base value and a current value; the
current value moves with wounds, illness, drink, herbs and magic.

| Abbr. | Attribute | What it does |
|---|---|---|
| CR | Courage | Initiative, will, basic Attack, magic resistance |
| WD | Wisdom | Book learning; the basis of most magic; magic resistance |
| CH | Charisma | Influence; social skills; drops when drunk |
| DX | Dexterity | Locks, traps, fine work, spell weaving |
| AG | Agility | Dodging; basic Attack and Parry |
| IN | Intuition | Perception, many skills, basic Parry, magic |
| ST | Strength | Carrying capacity (100 × ST ounces), heavy weapons, damage, basic AT/PA |
| SN | Superstition | Lowers magic resistance |
| AC | Acrophobia | Fear of heights: cliffs, bridges, ledges |
| CL | Claustrophobia | Panic in narrow passages |
| AV | Avarice | Greed: heroes may grab loot rashly |
| NE | Necrophobia | Fear of the undead; heroes may refuse to fight them and flee |
| CU | Curiosity | Heroes fiddle with dangerous objects |
| VT | Violent Temper | Quick to draw a weapon in conversation |

### 4.2 Derived values

- **Life Energy (LE, "life points").** At 5 or less a hero is unconscious; at 0 the hero dies. Regained by
  sleep, herbs, potions, healing skills and magic.
- **Astral Energy (AE, "astral points").** Powers spells; regained by sleep, magic potions and meditation.
- **Magic Resistance (MR).** In the game code: (WD + CR + level) ÷ 3 − 2 × SN, plus an archetype modifier,
  recalculated at each level-up.
- **Attack / Parry.** Basic AT comes from CR, AG and ST; basic PA from IN, AG and ST. Each melee weapon skill
  adds its value, which you may split between AT and PA (never below the basic values). Missile and thrown
  values cannot be redistributed. A negative weapon skill is subtracted from the basic values.
- **Encumbrance.** Up to 100 × ST ounces (16 oz = 1 lb in the game's own units). Carrying more costs movement
  points in combat and slows travel.
- **Armour (AR/RS).** 0 (naked) to about 11; subtracted from each hit's damage. Armour also hinders AT/PA.

### 4.3 Skills and checks

Skills range from −20 to +18 and are checked against three attributes ("rolling" three d20). They come in seven
groups; the per-level increase limits from the manual are:

| Group | Max increase per level | Examples |
|---|---:|---|
| Combat | +1 | Swords, Axes, Missile Weapons |
| Body | +2 | Climb, Swim, Stealth, Carouse |
| Social | +2 | Haggle, Human Nature, Streetwise |
| Nature | +2 | Track, Orientation, Herb Lore, Survival |
| Lore | +3 | Alchemy, Tongues, Arcane Lore |
| Craftsmanship | +2 | Treat Wounds, Locks, Cheat, Pickpocket |
| Intuition | +1 | Danger Sense, Perception |

Each skill gets at most three failed increase attempts per level. In Novice mode the game spends the attempts
automatically. The full skill list is in §7.3.

### 4.4 Experience and levels

Experience comes from fights (with a **bonus the first time you beat a monster type**), solved tasks, informants
and quest steps. The thresholds in the v3.09 executable follow the Dark Eye rule *50 × L × (L+1)*:

| To reach level | Adventure points needed (more than) | To reach level | Adventure points needed (more than) |
|---:|---:|---:|---:|
| 2 | 100 | 12 | 6,600 |
| 3 | 300 | 13 | 7,800 |
| 4 | 600 | 14 | 9,100 |
| 5 | 1,000 | 15 | 10,500 |
| 6 | 1,500 | 16 | 12,000 |
| 7 | 2,100 | 17 | 13,600 |
| 8 | 2,800 | 18 | 15,300 |
| 9 | 3,600 | 19 | 17,100 |
| 10 | 4,500 | 20 | 19,000 |
| 11 | 5,500 | | |

> The printed manual gives 5,000 / 15,000 / 30,000 / 50,000 / 75,000 for levels 2–6 — exactly 50 times the real
> values. The table above is the one in the program.

What happens at a level-up (game code; it fires the next time the party has enough AP and is not inside a building such as a temple, inn or shop, nor in a fight):

1. Raise one positive attribute by 1 (to at most 20).
2. Pick one negative trait to reduce: the game rolls a d20 three times and lowers the trait by 1 if any roll is at
   or under its current value — so high negatives are *easier* to reduce.
3. Gain life: non-casters +1d6 LE; casters roll 1d6+2 and split it between LE and AE as you choose.
4. Magic resistance is recalculated.
5. New skill (and spell) increase attempts are granted. Advanced-mode Magicians may trade 10 spell attempts for
   3–8 permanent AE.

### 4.5 Combat

- Turn order depends on surprise and on Courage. Each combatant acts once per round, but may chain several
  actions back-to-back while it has movement points.
- Every combatant **parries automatically once per round** — a hero attacked by two enemies can only parry one.
  Keep fighters shoulder to shoulder or with their backs to a wall so they cannot be surrounded on four sides.
- **Enemies stop advancing once they make contact.** Engage with your fighters to pin the enemy, then shoot and
  cast from behind.
- **Fumbles** have three possible results: the fumbler hits himself for 1–6, the opponent gets a free strike, or
  the weapon breaks. Weapons also break in normal use according to their breakage factor (BF); a smith repairs
  them.
- Skeletons are best fought with striking weapons (axes, maces); the Silver Mace does extra damage to them.
  Zombies spread disease — finish them quickly.
- Demons (Heshtots) can only be harmed by magic or blessed weapons.
- Computer Fight is convenient for mopping up but sends wounded heroes back into the fray and lets elves walk into
  melee with crossbows. Position everyone first, then automate.

### 4.6 Magic

- Any hero can try any spell whose value is at least −5; in practice only the casting archetypes have usable
  values. Spell values range from −20 to +18.
- Casting costs astral points and requires a spell check against three attributes. In combat only quick spells
  work and each costs 5 MP.
- **Increase attempts per level:** Magicians 40, Druids and Warlocks 25, Elves 20. Spells of your own tradition
  rise by up to 2 per level, others by 1; a Magician's school spells by 2 and his "house spells" by 3.
- **Meditation** (Magicians, or other casters carrying a Thonnys flower) converts life points into astral points
  in camp.
- **Wand spells** (Magicians only) permanently enchant the Magician's wand with astral energy. The developers single
  out **Wand Spell #2**, which gives a permanent light and makes torches unnecessary. A wand spell attempt uses up
  that camp's magic.
- Useful spells for this quest: **Fulminictus** (reliable damage), **Ignifaxius** (fire lance), **Lightning**
  (blinds), **Somnigravis** (sleep), **Balm** and **Rest the Body** (healing), **Pure and Clear** (fast-acting
  poisons), **Foramen** (unlocks), **Fiat Lux** (light), **Penetrating** and **Transversalis** (see through and
  teleport past walls), **Acceleratus** (extra speed in combat), **Analyze** / **Odem Arcanum** (identify magic).

### 4.7 Health: wounds, disease, poison, food

- Untreated wounds can turn into **Tetanus**; get Treat Wounds done soon after a fight.
- A hero who is diseased or poisoned **does not regenerate at all** while sleeping (game code) — cure first, then
  rest.
- Regeneration per sleep (game code): 1d6 LE (and 1d6 AE for casters) plus a quality modifier for the
  accommodation — better inn rooms help, bad camp sites hurt. Casters get the better of the two rolls applied to
  LE. *Rest the Body* doubles the amount; Tarnele ointment adds 1 LE.
- Healers in town treat wounds, illness and poison; failed cures cost only part of the fee.
- Feed and water heroes from the review screen. Starving or dehydrated heroes lose life. Carry rations and full
  waterskins; a hero with good Survival and Track can hunt and find water in camp.
- Cold weather calls for winter coats and boots; marching in winter without them risks frostbite.
- Drink lowers Charisma and other values for a while; Carouse resists it.

### 4.8 Travel

- **On foot** about 30 miles a day on roads, about 15 in pathless wilderness. Put a nature-skilled hero in
  front: he or she spots herbs, tracks and hazards and leads the way.
- **Forced March** pushes on past nightfall, at the cost of a long rest afterwards (not twice in a row).
- **A good place to rest** is offered now and then — take it; you sleep better and may hunt well there.
- **Ships** leave from harbour signposts. Book a passage (the cabin and the ship's condition matter — longships
  make you row, luxurious ships let you heal), then board before departure. The **Harbour Master** lists the
  upcoming sailings for a tip. In the game code ships leave at 9 o'clock. Swafnild Egilsdotter, one of the
  informants, can only be met in harbours.
- **Splitting the team** lets a fast group travel while the wounded recover, but time passes for everyone.

### 4.9 Money, shops and banking

- 1 ducat (D) = 10 silver crowns (S) = 100 copper bits (B). The party's money is pooled.
- **Buying** — select items, then *Haggle* for a discount (enter a percentage; 0 pays the shelf price). Up to 50%
  is possible for a good haggler; three insulting offers get you thrown out, and an offended merchant may warn
  others.
- **Selling** — merchants pay about half their own selling price (some pay less), broken weapons and damaged armour fetch next to nothing, and you can haggle up to 50% more (game code).
- **Prices drift** (game code): every 10 units of an item the party buys raise its base price by 10%, every 10
  sold lower it by 10%.
- **Smiths** repair weapons and armour; work may take time and occasionally fails.
- **Banking** — Stover Stoerrebrandt's office in Thorwal (#53) is a money exchange and loan office. In the game
  code deposits earn 5% a year, loans cost 15%, you may borrow up to 200 S a month, and a debt over 100 D brings
  trouble after a week.
- **Taverns** let a skilled hero earn money with Cheat, Acrobatics or an Instrument (with an instrument in hand);
  a caught cheat is barred from that tavern.

### 4.10 Temples and miracles

Temples offer Add/Let Go/Erase Character, Load/Save Game, **Donate** and **Ask for Miracle**.

- A miracle needs the god's goodwill, which you build with **donations** (entered in silver crowns). In the game
  code a god will not answer at all until enough has been given, each request uses up some goodwill, temples in
  **Clanegh** give a small bonus, and **Swafnir grants no miracles**.
- Plundering shrines and corpses angers the gods; destroying the Orc idol on the Thoss–Liskor river walk pleases
  them (cluebook). Reporting to the Hetman with map pieces in hand also earns goodwill with all the gods (game
  code).
- Miracles by god (game code, summarised): **Tsa** heals one hero, heals the whole group or **resurrects**; her
  only temple is in Thorwal and the cluebook calls it the place to pray for a resurrection. **Peraine** heals or
  cures disease; **Travia** sates the group or protects it at night; **Rondra** raises swords for three days or
  blocks all magic; **Ingerimm** reduces the breakage factor of every weapon; **Praios** raises courage, gives a
  big MR bonus or lifts a curse; **Hesinde** lifts transformations; **Firun/Ifirn** make hunting succeed or
  remove hunger; **Efferd** finds water and helps swimming; **Phex** (who demands far more goodwill than the others) boosts thieving skills or Dexterity;
  **Rahja** raises Seduce and Dance (sometimes permanently). For most gods the luckiest possible result is a resurrection.

### 4.11 Saving

- You can save anywhere from Game Options, or in any temple.
- **Saving outside a temple costs every hero 1 adventure point** in v3.09 (the warning says so on screen). The
  printed manual's "50 experience points" is wrong for this version.
- There are six save slots plus *Start*.

### 4.12 Time and the calendar

Twelve 30-day months named after the gods — Praios (roughly July), Rondra, Efferd, Travia, Boron, Hesinde, Firun,
Tsa, Phex, Peraine, Ingerimm, Rahja — plus five cursed *Nameless Days*. Boron to Tsa is winter: travel is slow
and cold. Years count from the reign of Emperor Hal (the game starts in 15 Hal). Click the time display for the
date. Shops, the arsenal and some offices keep opening hours.

---

## 5. Walkthrough

**Full spoilers from here on.** The world is open: apart from the steps marked *required*, you can do things in
any order, and many informants only talk to you after someone else has mentioned them. Locations of key towns,
inns and taverns come from the official cluebook; game-code notes are labelled.

### 5.1 The quest at a glance

```
Thorwal: tavern announcement -> Hetman Tronde (mission, writ, armory)
   -> Imperial Fortress under Thorwal (training dungeon, optional)
   -> informants across the region -> map pieces (7 of 9 needed)
        side quests: Dark Mage's Ruins, druid Gorah, Temple of the Nameless God
   -> Examine Map: "the way can now be found"
   -> Hyggelik's Ruin (Phexcaer-Vilnhome / Phexcaer-Skelellen routes) -> Grimring      [required]
   -> Orcs' Cave (Skelellen-Phexcaer wilderness route) -> Orcish Document (read it)    [required]
   -> Orc army camp (Phexcaer-Hermit's Lake road), 10-16 Peraine 17 Hal -> champion duel [required]
```

### 5.2 Thorwal and the mission

- The game begins in the Temple of Travia (#20). Equip yourself (§2.5), then wait in the taverns for the
  announcement about the Hetman.
- At the Hetman's Ottaskin (#46) the guards ask your business. In the game code the bold answers ("We are the
  heroes the Hetman is looking for!") make the Hetman more generous later.
- Hetman Tronde explains the threat and Grimring. Accept. Asking your "one question" about payment earns the writ
  for the **Armory** (#42, open 08:00–19:00). The writ doubles as the **letter of introduction** that Jurge
  Thorfinsson in Skjal demands; if you did not get it now, the Hetman hands one over when you return after Jurge
  has asked for it.
- He sends you to **Isleif Olgardsson in Felsteyn**.
- Other Thorwal services worth knowing: Temple of Tsa (#18, resurrection), Temple of Peraine (#41), healers Andra of
  the Bodir (#13) and Noro Mystico (#25, the "Strangers' Quarter"), Stoerrebrandt's bank (#53), the Academy of
  Magic (#43), the harbour (S3).

### 5.3 The informants and the nine map pieces

There are nine genuine pieces. Hjore Ahrensson's piece is a faulty copy and does not count. Once you hold **seven**
genuine pieces, open **Game Options → Examine Map**; a hero announces that the way can now be found (game code).
Until then Hyggelik's Ruin cannot be found.

| # | Holder | Where | How to get the piece |
|---:|---|---|---|
| 1 | **Jurge Thorfinsson** | Skjal | Only cooperates with a letter of introduction from the Hetman (go back to Thorwal for it). Refers you to Yasma, Ragna, Swafnild and Algrid. |
| 2 | **Isleif Olgardsson** | Felsteyn | Hyggelik's descendant; the Hetman's first lead. Gives a piece and further contacts. |
| 3 | **Ragna Firunjasdotter** | Vidsand | Ask *politely* to look at it. Refers you to Isleif, Swafnild, Jurge and Phexcaer. |
| 4 | **Beorn Hjallasson** | Angbodirtal (near the ferry, on the way to Felsteyn) | Needs rough handling; *especially abusive* treatment makes him hand over his piece. The NPC Erwo of Gollbrinck is an old friend of his and helps. |
| 5 | **The Dark Mage** | His ruins on the Rybon–Thoss road | Stole Yasma Thinmarsdotter's piece. Yasma (formerly of Clanegh, now in **Thoss**) tells you exactly where his fortress is. Defeat him (§5.5.8). |
| 6 | **Eliane Windenbek** | Varnhome — ask for her in any Varnhome tavern | Wants the **Temple of the Nameless God** on Hjalland destroyed. Bring the small black figurine from its altar as proof (§5.5.11). |
| 7 | **Swafnild Egilsdotter** | Captain of the *Pride of Hjalland*; met by chance in harbours (people say she lives in Skjal, but she is never home) | On a second meeting in the same harbour she remembers a map piece and asks you to sail with her to fetch it. |
| 8 | **Treborn Kollberg** | Travelling merchant on the roads; later at home in Clanegh | Sells his piece (bought from Algrid Trondesdotter). In the game code it costs 60 D on the road and 75 D in Clanegh. |
| 9 | **Tiomar Swafnildsson** | Brendhil (Manrek island) | Gives his piece in return for a **letter of introduction from Umbrik Sevenstones**. Mentioning Jurge and old Isleif helps. |
| — | Hjore Ahrensson | Ottarje | Dying; only one visit is possible — **do not mention the Hetman**. Refers you to Beorn, Yasma and Phexcaer. His piece is a faulty copy. |
| — | **The Unicorn** | Near Hermit's Lake | Keep calm and never draw weapons. It may return after a week with a *randomly chosen* piece — possibly one you already have. |

Other contacts:

- **Umbrik Sevenstones**, a reclusive druid in **Orvil**: says nothing until you defeat the dark druid **Gorah**
  and bring the rune-covered bone (§5.4). Then he writes the letter for Tiomar.
- **Algrid Trondesdotter** (Hjalsingor): sold her piece to Treborn; points you to Tiomar.
- **Asgrimm Thurboldsson** (Breida): knows addresses, but loves talking about his grandfather.
- **Olvir Gundridsson**, a travelling skald met on almost any road: owns no piece, but if you sit through his
  songs he names up to three contacts at random.

### 5.4 Side quests that lead to map pieces

**Gorah the dark druid (for Umbrik → Tiomar).** On the Orvil–Rovik road a wolf pack attacks a shepherd's flock;
the shepherd tells you about Gorah. Umbrik in Orvil also mentions him. Gorah's forest clearing is on the
**Ottarje–Orvil** route. When you arrive he is summoning something. Missile fire from the edge is pointless —
charge into melee against his wolves and win fast, because harpies, a sabre-toothed tiger and finally the summoned
demon arrive if you dawdle. Search his cabin for the **rune bone** (for Umbrik), potions, recipes and magic items
(including the Ring with the Blue Gem).

**The Dark Mage (Yasma's stolen piece).** Talk to Yasma in Thoss, then follow the Rybon–Thoss road (harpies on the
way). See §5.5.8.

**Eliane's quest.** Ask for Eliane in a Varnhome tavern; she sends you to destroy the cult site on **Hjalland**
(reached via Ljasdahl). See §5.5.11.

### 5.5 Dungeons and adventure sites

Cluebook map pages are given as "CB p." (printed page numbers of the official GOG `Cluebook.pdf`).

#### 5.5.1 Imperial Fortress / Old Ugdalf (Thorwal) — five levels, CB p. 80–84

The warriors' academy of Master Dramosch; brigands have tunnelled into the bricked-up lower floors. *The starter
dungeon.*

- **Level 1:** raising the alarm triggers fights; brigand stores (hoes, shovels, ropes, torches, oil, crowbars);
  a **shrine to Phex — do not plunder the altar**; a larder (food, beer, wine, brandy); six or more brigands and a
  pirate; two chests.
- **Level 2:** a brigand band; weapons cache (spears, halberds, double fleurs); a pit to a shaft with iron steps;
  four chests.
- **Level 3:** a shaft down to level 4; a **bottomless pit — do not enter**; a dead warrior; a collapsed corridor;
  skeletons; two chests.
- **Level 4:** collapses (one passable underwater), suckers attack, a dead dwarf, and a **shaft up to Gurthag's
  smithy** in Thorwal.
- **Level 5:** a demon, skeletons (more keep coming), an old safe room, an orc hook. Leave until you are stronger.

#### 5.5.2 The Abandoned Mine (Prem) — CB p. 95

Collapsed tunnels can be cleared; a tool depot (hoes, shovel, ropes, hammers, torches, pot helm); dead adventurers
with a few items; fool's gold; skeletons in the old common room. Parts of the ceiling cave in as you pass — in the
game code each cave-in tests Stealth and, if two or more heroes fail, costs the group 1d6+4 LE and some hours.
**Every cave-in you live through is paid out as adventure points when you leave** (8 AP per hero per cave-in, 5 if
you lost someone). See §9.2.

#### 5.5.3 Dwarven Fortress (Upper Orcam) — two levels, CB p. 86–87

- **Level 1:** a collapsed (clearable) corridor; a **statue of Ingerimm — pull its arm to deactivate the trap
  doors**; trap doors drop you to level 2; an angry Dwarf; a crossbow-bolt trap; a chest.
- **Level 2:** another Ingerimm statue; a section you can only pass by **moving backwards**; a realistic
  **painting of the corridor hides a pit** — keep walking into the picture with your heaviest hero in front until
  it breaks; a spear trap; passages that open from the other side; a chest.

#### 5.5.4 Goblin Cave (Felsteyn–Orkanger mountain road) — CB p. 85

The road itself is plagued by brigands; you can turn the tables and raid their camp. In the cave: a rubbish heap
(searching costs 5 CH), a harmless cave bear, a drunk goblin, a **hard fight with eight giant Stagga beetles**
(bring spare weapons), bats, a hole with a rat (a bite means a stubborn disease), a freshly gutted boar (carve up
to ten rations), dead goblins, and the goblins' treasure trove.

#### 5.5.5 Wolf's Lair (Ottarje–Orvil route) — CB p. 88

A silver helmet (in the game code a magic helmet every archetype may wear); the wolf's larder of corpses (swords,
orc hook, daggers, chainmail, rope, shovel, lantern, book); a skeleton with a sabre and brandy; corridors in
danger of collapse; a **crack in the wall holding an amulet that protects against hunger and thirst**; a dung heap
(−5 CH if searched); a dead elf with a longbow, gear and a potent healing potion.

#### 5.5.6 Spiders' Cave (path off the Ottarje–Skjal road) — two levels, CB p. 89–90

Followers of the spider demon **Mactans**.

- Robes lie in chests A, E and F on level 1: if **every** hero wears one you are attacked less and earn adventure
  points.
- A riddle teleports you to level 2. The cluebook gives the answer as "Spiderweb"; **the v3.09 executable stores
  it as `SPIDERNET`** — use that.
- A statue of the spider demon is engraved S, N, A, T, C, A, M. A second riddle's answer is **MACTANS** (in the
  executable) and teleports you back to level 1.
- A big spider fight: **take the crystal it leaves**.
- On level 2: the **spider egg cache** — burn it only after exploring everything and defeating the high priest,
  then leave at once through the fissure (#6) or suffocate.
- Treasure includes the Ring with the Red Gem (Magic Armor), a magic spear and a javelin.

#### 5.5.7 Tumbledown Inn (Daspota–Ottarje road) — two levels, CB p. 91–92

Undead and their masters in the cellars of an abandoned inn. Avoid it unless healthy and well armed.

- **Level 1:** sticky fluid (low damage); a trap door; a gap only one hero at a time can pass (**Split Team**, then
  reunite); a stone block that one hero must hold open (split the team, use *Next Team* when the others stand in
  front of the block); a **raven statue — break it** to open the western corridor; two sorcerers and three mummies;
  four zombies; two chests.
- **Level 2:** a raving chained prisoner; a dead adventurer; more sticky fluid; 4 zombies, a mummy and a magician;
  a lever; a lift upstairs; the **torturer raises the alarm**; a crossbow trap; **a trap that turns one hero to
  stone unless deactivated**; four chests. In the game code the Death-Head Belt (Necrophobia −4), the Silver Mace
  and magic silver jewellery are found here.

#### 5.5.8 The Dark Mage's Ruins (Rybon–Thoss road) — three levels, CB p. 93–94

You need Yasma's directions to find it.

- **Levels 1–2:** Orcs guard a **bag of magic dust — use it on level 1 to open the wall at #2**; an elf woman gives
  you an Elixir of Courage; a sorcerer and an orc.
- **Level 3:** another Elixir of Courage; a sorcerer and an orc; **the Dark Mage** — a hard fight; he carries an
  amulet (the cluebook says +5 CR; the game code's item notes describe a blue amulet with MR +5) and **the map
  piece**; a teleporter pair (#4 → #5); a chest. The cluebook also lists an unbreakable two-handed sword here.

#### 5.5.9 Daspota and the Daspota Treasure — CB p. 56, 105–106

**Daspota** is a pirates' nest: apart from the Cards Den (a map-maker) every house you enter means a fight — and
loot. The cluebook testers recommend it as a levelling ground after a level or two: clear one house, sail back to
Varnhome to save in the temple and sell, repeat. Do not overload yourselves; expect second waves.

On the **Daspota–Rybon** road a dying adventuress reveals the **Daspota Treasure**, a dungeon on the
**Rybon–Thoss** road:

- **Level 1:** 80 rations; a trap door that a lever can secure; a secret wall compartment with a golden key and
  30 D; a book; a barrel of brandy; sleeping quarters (clothing and 41 D); a door that will not open if you pull
  levers two and three first — **explore the rest of the level before using levers and the trap door**; a
  crossbow flurry; a chest.
- **Level 2:** a lever hidden in a hole — **do not pull it** (acid rain); three pirates; the **Treasure of
  Daspota**: 500 D, a chainmail shirt, two pieces of gold jewellery, two potent healing potions, two potent magic
  potions and an Elixir of Strength; a pit; a falling blade; a chest. Daspota is also where the cluebook places
  several magic weapons (magic bastard sword, unbreakable orc hook, magic short sword, Herb-Lore sickle).

#### 5.5.10 The Ship of the Dead (random encounter at sea) — CB p. 96–98

The ghost ship from the Four Winds tavern tale can appear during a sea voyage. Letters on the plans link the decks.

- **1st lower deck:** a crossbow; a trap door; chests; a riddle whose answer is **MARBO** gives a **gold key** for
  chest A on the 2nd upper deck.
- **2nd and 3rd lower decks:** an amulet of light (Fiat Lux); a dead adventurer (sword, dagger, gold jewellery,
  lockpicks); a fight that yields an amulet of Fire's Bane; a trap.
- **Upper decks:** **Ardora of Gryphon's Ford**, a 7th-level warrior woman, is held captive — free her and she
  joins you; a sabre; trap doors. Chest A holds **a demon**; after beating it, **leave the ship immediately** or it
  drags you down.

#### 5.5.11 Temple of the Nameless God (island of Hjalland) — two levels, CB p. 99–100

- **Level 1:** **destroy the statues of the Nameless God — never touch them**; a lever that **deactivates the
  traps in the western half**; crossbow traps (12 bolts at once), a trap door; three chests.
- **Level 2:** more statues (destroy); a lever that *activates* traps (leave it); the priests attack; a lever that
  must be held down by one hero (split the party) to raise the stone block; a **crystal on a chest that only magic
  can destroy (Ignifaxius or Destructibo)**; the **altar — smash it but keep the small black figurine for
  Eliane**; the final fight with the high priest; four chests. The blue coronet (MR +2) is found here (game code).

#### 5.5.12 Pirates' Cave (Manrek island) — CB p. 101

Do not eat the soup; the barrelled water is safe. A lever must be held (split party): the position it is held in
opens either the secret doors or the illusionary wall. Offer a **net or trident** to the statue of Swafnir (Use
Object): it disarms the trap behind the secret door but arms the one in the corridor at #7. **Ignore the boat** — it
sails into a maelstrom. Fifteen chests.

#### 5.5.13 The Dragon's Hoard (Runin island) — three levels, CB p. 102–104

- **Level 1:** rats in a wall hole; a **dead dwarf with chainmail, a hammer, a healing potion and the Girdle of
  Might**; a **loose brick hiding a lever that deactivates the traps**; a pressure plate (careful); a **bowl for
  donations** (see §9.2); a demon; spontaneous-pain trap; two chests.
- **Level 2:** the lever at #1 is red-hot — wear the **fire-protection ring** carried by the zombies at #2 to pull
  it; jets of flame; odd walls; a chest. Stairs lead to the dragon.
- **Level 3:** the dragon offers a deal: fetch a **platinum key** from five pirates (you meet them on level 2) and
  bring it back. It then leaves its lair, but not before giving you **at least four magic items**. The cluebook's
  magic-item table places a sword (AT +2, BF 0), a perfectly accurate throwing dagger and a cursed chainmail (AR +3
  vs undead, −1 LE per turn) in this lair.

#### 5.5.14 Orcs' Cave (Skelellen–Phexcaer wilderness route) — CB p. 107 — *required*

The wilderness route from **Skelellen to Phexcaer** has no side branches once begun: breakneck climbs, a highland
moor that swallows equipment, a lone Temple of Firun, and an elf woman who gives you a healing-potion recipe. On it
lies an Orcish scouting outpost:

- A barrel of orc brew (−1 CH if drunk); incendiary ammunition and a **cannon — destroy both**; latrines; statues
  of the orc gods **Brazoragh** and **Tairach**; a cauldron of slop.
- A door that neither magic nor force opens: **hold the lever at #9 (split party)** to open it.
- A chest that asks a question in Orcish — put a hero with good **Tongues** in front; the answer is **TAIRACH**.
  It holds the **Red Moon Disc**. (The cluebook calls the disc necessary for the final battle; the game code never
  checks for it, so treat it as a trophy.)
- A chest opened with a heavy bronze key holds 853 S.
- The vital find is the **Orcish Document**. *Use* it: a hero must pass a Tongues check (at +4 difficulty) to read
  it; success earns the group 20 AP and reveals where the army will be. You can retry later.

#### 5.5.15 Hyggelik's Ruin — four levels, CB p. 108–111 — *required*

With seven genuine pieces examined, the way opens on the roads out of **Phexcaer** — the game code places the ruin
on the Phexcaer–Vilnhome and Phexcaer–Skelellen routes, and the developers mention a **dragon oak** on the road
from Vilnhome to Phexcaer as the landmark. The approach is a guided trek: a river ford (Swim checks — failures cost
LE, risk disease and may wash away an item), finding the way (Orientation) and clearing a path (Axes).

- **Level 1:** three chests.
- **Level 2:** a **mirrored wall** with a locked door. Split the team so heroes stand directly opposite each
  other across the mirror, then **Unite Team without moving anyone**: the heroes "hold hands" through the mirror,
  a lever appears, and pulling it from the other side opens the door. A chest of gods' statuettes cannot be
  removed. Teleport letters lead to levels 3 and 4.
- **Level 3:** ancient gold coins — **do not take them** or you are bound to the ruin forever. **The undead hetman
  Hyggelik** waits with 8 zombies and 2 skeletons. Win and one hero receives **Grimring, the Blade of Destiny**.
- **Level 4:** more cursed gold (leave it), a rusty pickaxe, unstable rubble, two chests.

Grimring: AT/PA +2, unbreakable, +5 damage against Orcs (cluebook; the damage bonus is also in the game code).

### 5.6 Notable road encounters

| Route | Encounter |
|---|---|
| Rovamund–Nordvest | A dead traveller with an amulet that protects against Ignifaxius (fire) |
| Tjoila–Breida and other streams | Sometimes you must build a bridge — carry rope, a hammer and an axe |
| Bodir river reed marshes | Lost equipment; risk of Numbskull and Blue Cough |
| Felsteyn–Orkanger | Repeated brigand attacks; raid their camp; the Goblin Cave |
| Ottarje–Orvil | Wolf's Lair; Gorah's clearing |
| Ottarje–Skjal | Path to the Spiders' Cave |
| Daspota–Ottarje | The Tumbledown Inn |
| Daspota–Rybon | A dying adventuress tells of the Daspota Treasure |
| Rybon–Thoss | Harpies; the Daspota Treasure; the Dark Mage's Ruins (with Yasma's information) |
| Thoss–Liskor (river walk) | An Orcish monolith across the river: cross by raft and destroy it to please the gods |
| Orvil–Rovik | Wolves attacking a flock; the shepherd tells of Gorah |
| Skelellen–Phexcaer | Firun temple, elf woman (healing-potion recipe), the Orcs' Cave |
| Hermit's Lake area | A swamp that eats time and gear; **the Unicorn**; a rock needle whose summit grants a vision full of information (the climb can kill a poor climber) |
| Phexcaer–Hermit's Lake | Orc ambush (the leader wears an amulet — the cluebook says it guards against transformation magic, the game code's item notes say MR +5); **gryphons pose a riddle — the answer is `WHEEL`** (the wheel of Boron); the Orc army camp at the end of the game |

### 5.7 NPC companions

One NPC can travel with you in the seventh slot. You cannot control NPCs in combat, and each leaves after a while.

| NPC | Where | Notes |
|---|---|---|
| Nariell, 6th-level Huntress | A tavern in Clanegh | Shoots until a hero goes down, then joins the melee with a spear; stays at least two months |
| Erwo of Gollbrinck, 4th-level Rogue | "Down the Hatch", Manrin | Leaves combat below 15 LE; leaves within two months or after you visit Beorn — and helps you get Beorn's piece |
| Curian the Dubious, 9th-level combat Magician | "Alrik's", Overthorn | Casts until a hero is down, then melees; leaves after six months |
| Harika, 7th-level She-Rogue | "The Snapper", Phexcaer | +2 to the party's haggling while she travels with you; heroes may learn Stealth from her |
| Ardora of Gryphon's Ford, 7th-level Warrior Woman | Rescued from the Ship of the Dead; then at the Four Winds, Thorwal | Leaves combat below 8 LE; leaves in a harbour after a month or more |
| Garsvik Thorfinsson, 5th-level Thorwalian | "The Sperm Whale", Prem | Will not fight alone; leaves within two months |

### 5.8 Getting ready for the end

- Make sure the Orcish Document has been **read successfully** (§5.5.14) — otherwise you cannot wait for the army
  and must arrive inside the 10–16 Peraine 17 Hal window.
- Give **Grimring** to your best melee fighter: the champion is whoever holds the sword, and the NPC cannot be the
  champion.
- Heal fully, cure disease and poison, and stock potions — the duel is a single, hard fight.

### 5.9 The final battle

March from **Phexcaer towards Hermit's Lake**. About halfway a gigantic Orcish army camp blocks the road. If you
arrive before 10 Peraine 17 Hal, have read the document and agree to wait, the game advances the calendar to that
date. Your champion, carrying Grimring, faces an **Orc Champion** (cluebook: 50 LP, MR 10, AT 18, PA 14, 10–15
damage per hit). Before the fight the game lets you open the hero's review screen to re-equip.

- **Win:** the Orcs retreat, every hero gains 500 AP (game code), and the game offers a special save "for continued
  play" — the file to import into *Realms of Arkania: Star Trail*.
- **Lose:** the game is over.

### 5.10 A practical order

1. Thorwal: mission, arsenal, Imperial Fortress levels 1–3.
2. Angbodirtal (Beorn) → Felsteyn (Isleif); Goblin Cave if strong enough.
3. Coastal loop: Vidsand (Ragna), Skjal (Jurge — fetch the Hetman's letter if needed), Thoss (Yasma), Varnhome
   (Eliane); buy Treborn's piece whenever you meet him.
4. Daspota for loot and levels; the Daspota Treasure; the Dark Mage's Ruins.
5. Ottarje–Orvil: Gorah, then Umbrik in Orvil, then Tiomar in Brendhil on Manrek (Pirates' Cave nearby).
6. Hjalland: Temple of the Nameless God, then back to Eliane.
7. Swafnild whenever she turns up in a harbour; the Unicorn near Hermit's Lake as a bonus.
8. Examine the map at seven pieces → Hyggelik's Ruin → Orcs' Cave → read the document → the Orc camp.

---

## 6. Maps

No map images are embedded in this guide. The repository has no extracted map set for this game (there is no
`docs/maps/RealmsOfArkaniaBladeOfDestiny/` folder, and the trainer's own docs contain none), and new map geometry
is not drawn here from memory. Use the in-game **automap** and the official cluebook that GOG ships
(`Cluebook.pdf` in the game folder), which has a plan of every town and dungeon. Key lists from those plans are
reproduced in §5.5 and below.

### 6.1 Automap legend (manual)

| Town colour | Meaning | Dungeon colour | Meaning |
|---|---|---|---|
| Black | Unexplored | Black | Unexplored |
| Dark grey | Street or path | Bright orange | Wall |
| Bright orange | Journey point (signpost / exit) | Light green | Trap door in ceiling |
| Green | Meadow | Dark green | Trap door in floor |
| Blue | Water | Light blue | Stairs up |
| Purple | Healer | Blue | Stairs down |
| Light blue | Tavern / inn | Deep red | Door |
| Deep red | House | Purple | Teleport field |
| Orange | Temple | Light brown | Chest |
| Light grey | Merchant | Yellow arrow | Active team |
| Deep green | Smithy | Purple arrow | Inactive team |
| Yellow / purple arrow | Active / inactive team | | |

Cluebook plan legend: SD = secret door (Perception needed), walk-through walls, chutes up and down, stairs, numbered
features, journey points and dungeon exits. North is at the top unless marked.

### 6.2 Where the dungeons are

| Dungeon | Location | Levels | CB pages |
|---|---|---:|---|
| Imperial Fortress (Old Ugdalf) | Thorwal | 5 | 80–84 |
| Abandoned Mine | Prem | 1 | 95 |
| Dwarven Fortress | Upper Orcam | 2 | 86–87 |
| Goblin Cave | Felsteyn–Orkanger | 1 | 85 |
| Wolf's Lair | Ottarje–Orvil | 1 | 88 |
| Spiders' Cave | Ottarje–Skjal | 2 | 89–90 |
| Tumbledown Inn | Daspota–Ottarje | 2 | 91–92 |
| Daspota Treasure | Rybon–Thoss | 2 | 105–106 |
| Dark Mage's Ruins | Rybon–Thoss | 3 | 93–94 |
| Orcs' Cave | Skelellen–Phexcaer | 1 | 107 |
| Temple of the Nameless God | Hjalland island | 2 | 99–100 |
| Dragon's Hoard | Runin island | 3 | 102–104 |
| Pirates' Cave | Manrek island | 1 | 101 |
| Ship of the Dead | At sea (random) | 6 decks | 96–98 |
| Hyggelik's Ruin | Phexcaer–Vilnhome / Phexcaer–Skelellen | 4 | 108–111 |

Town plans: Thorwal 36–37, Tjoila Ferry Station & Tjoila 38, Breida 39, Peilinen 40, Rovamund 41, Nordvest 42,
Kravik & Skelellen 43, Efferdun 44, Merske 45, Serske & Rukian 46, Angbodirtal & ferry 47, Auplog & Bodon 48,
Vilnhome 49, Upper Orcam 50, Felsteyn 51, Phexcaer 52–53, Groenvelden & Vaermhag 54, Varnhome 55, Daspota 56,
Rybon 57, Ottarje 58, Skjal 59, Prem 60–61, Aryn & Runinshaven 62, Runinshaven Lighthouse & Treban 63, Kord 64,
Guddasunden 65, Hjalsingor 66, Rovik 67, Orvil 68, Ala 69, Tjanset 70, Thoss 71, Orkanger 72, Clanegh 73,
Ljasdahl 74, Liskor 75, Tyldon & Vidsand 76, Overthorn 77, Brendhil & Manrin 78.

### 6.3 Thorwal directory (cluebook key)

| # | Place | Type | # | Place | Type |
|---:|---|---|---:|---|---|
| 1 | Caught and Captured | Inn | 30 | Gilded Apple | Inn/Tavern |
| 2 | Red Morrow | Tavern | 31 | Temple of Phex | Temple |
| 3 | Lost Bit | Tavern | 32 | Gunn Beornsson | Smith |
| 4 | Perainidan Bulker | Healer | 33 | Ardo Stoerrebrandt-Grassberg | Chandler |
| 5 | T. Garaldsson III | — | 34 | Steep Stairs | Tavern |
| 6 | Gurthag | Smith | 35 | Minna Musporeiken | Herbalist |
| 7 | Olverja Egilsdotter | Chandler | 36 | Magic Mirror | Tavern |
| 8 | Golden Eel | Inn | 37 | Morissa's | Inn/Tavern |
| 9 | Uppo of Alderhusen | Chandler | 38 | Four Winds | Inn/Tavern |
| 10 | Herzach the Bloody | Smith | 39 | Stormy Rock Cellar | Tavern |
| 11 | Fjolnir Phexgnade | Chandler | 40 | Fortress entrance / Old Ugdalf | Dungeon |
| 12 | Liskolf the Soft | Weapons/Armour | 41 | Temple of Peraine | Temple |
| 13 | Andra of the Bodir | Healer | 42 | Armory | Arsenal |
| 14 | Sword and Sorcery | Inn/Tavern | 43 | Academy of Magic | — |
| 15 | Temple of Swafnir | Temple | 44 | Wharf | — |
| 16 | Brin Kaerben | Chandler | 45 | Tower of Dark Grey Basalt | — |
| 17 | Drunken Emperor | Tavern | 46 | Hetman's Ottaskin | Hetman Tronde |
| 18 | Temple of Tsa | Temple | 47 | Iron Yard | — |
| 19 | The Randy Boar | Tavern | 48 | Ioman Grounds | — |
| 20 | Temple of Travia (start) | Temple | 49 | Palisades | — |
| 21 | Last Hero | Tavern | 50 | Random Thorwalian | Encounter |
| 22 | Dragonship | Tavern | 51 | Magistrate's Building | — |
| 23 | Boisterous Welsher | Tavern | 52 | Waystation | — |
| 24 | Efferd's Drink | Inn | 53 | Stover Stoerrebrandt's | Bank / exchange |
| 25 | Noro Mystico | Healer | 54 | New Empire Embassy | — |
| 26 | Grollo | Weapons/Armour | 55 | Old Empire Embassy | — |
| 27 | Private house (break in?) | — | 56 | Windmill | — |
| 28 | Northwind | Inn | 57 | Hjaldingard Tower | — |
| 29 | Hetman Oremo | Inn | | | |

Exits: S1 to Tjoila Ferry Station, S2 to Serske, S3 harbour, S4 to Vaermhag. Breaking into private houses is
possible but getting caught means jail.

---

## 7. Reference

### 7.1 Archetypes

See §2.3 for requirements. In the cluebook testers' words: Dwarves have good axe and missile skills, strength,
magic resistance, lockpicking and perception and start with the most money; Warriors have the best sword skills,
can use any weapon and wear the heaviest armour; Ice and Green Elves have good missile skills and useful magic and
can wear armour and use crossbows; Druids have good magic resistance and domination magic and can use poison, bows
and Alchemy; combat Magicians have the strongest attack magic and can raise combat spells by up to 4 points a
level when combat is their school.

### 7.2 Deities

| God | Domain (manual) | Notes |
|---|---|---|
| Praios | Sun, law, justice | Patron of the Central Empire |
| Rondra | War, storms, honourable duels | Temples raise combat values (cluebook) |
| Efferd | Sea, wind, rain | |
| Travia | Hearth, hospitality, marriage | Temples heal; sanctuary |
| Boron | Death and sleep | Symbol: the broken wheel |
| Hesinde | Wisdom, magic, art | |
| Firun | Winter and hunting | Rarely answers; pray to Ifirn instead |
| Tsa | Life, youth, resurrection | Her only temple is in Thorwal |
| Phex | Merchants, thieves, night | A heavy purse helps |
| Peraine | Healing and fertility | Temples heal and cure illness |
| Ingerimm | Fire and smithing | Temples bless weapons (cluebook) |
| Rahja | Love, wine, ecstasy | |
| Swafnir | Thorwalian demigod of the sea, a whale | No miracles (game code) |
| Ifirn | Firun's daughter, intercessor | |

### 7.3 Skills

In-game names as shown in v3.09 (with the attributes each is checked against, from the manual).

| Group | Skills |
|---|---|
| Combat | Unarmed, Cutting Weapons, Pointed Weapons, Swords, Axes, Pole Arms, Two-Handed Swords, Missile Weapons, Thrown Weapons |
| Body | Acrobatics (CR/AG/ST), Climb (CR/AG/ST), Physical Control (CR/IN/AG), Ride (CH/AG/ST), Stealth (CR/IN/AG), Swim (CR/AG/ST), Self Control (CR/ST/ST), Dance (CH/AG/AG), Hide (CR/IN/AG), Carouse (WD/IN/ST) |
| Social | Convert (WD/IN/CH), Seduce (IN/CH/CH), Haggle (CR/WD/CH), Streetwise (WD/IN/CH), Lie (CR/IN/CH), Human Nature (WD/IN/CH), Evaluate (WD/IN/IN) |
| Nature | Track (WD/IN/AG), Bind (DX/AG/ST), Orientation (WD/IN/IN), Herb Lore (WD/IN/DX), Animal Lore (CR/WD/IN), Survival (IN/DX/AG) |
| Lore | Alchemy (CR/WD/DX), Ancient Tongues (WD/WD/IN), Geography (WD/WD/IN), History (WD/WD/IN), Ritual (WD/IN/CH), Tactics (CR/WD/CH), Read/Write (WD/WD/DX), Arcane Lore (WD/WD/DX), Tongues (WD/IN/CH) |
| Craftsmanship | Train Animals (CR/IN/CH), Drive (IN/CH/DX), Cheat (CR/CH/DX), Treat Poison (CR/WD/IN), Treat Disease (CR/WD/CH), Treat Wounds (WD/CH/DX), Instrument (WD/IN/DX), Locks (IN/DX/DX), Pickpocket (CR/IN/DX) |
| Intuition | Danger Sense (WD/IN/IN), Perception (WD/IN/IN) |

Skills used by the quest: **Tongues** (Orcish Document, the Orc chest), **Swim** and **Orientation** (way to
Hyggelik), **Stealth** (Prem mine), **Climb** (rock needle), **Treat Wounds/Poison/Disease**, **Locks**, **Haggle**.

### 7.4 Spells

The 85 spells by school, with their in-game (v3.09) names. The manual's longer names are in brackets where they
differ notably.

| School | Spells |
|---|---|
| Dispell | Domination, Destruction (Destructibo), Gardianum, Illusions, Transformation |
| Domination | Ball and Chain, Bambaladam, Evil Eye, Great Need, Confusion, Master Animals, Horriphobus, Astral Theft, Respondami, Meekness, Somnigravis, Dance! |
| Demonology | Blood and Fury, Banish Spirits, Conjure Spirits, Heptagon, Summon Crows, Skeletarius |
| Elements | Conjure Elemental, Nihilatio, Solidirid |
| Movement | Acceleratus, Foramen, Motoricus, Without Trace, Transversalis, Walk on Ice |
| Healing | Balm (Balm of Roond), Witch Spit, Pure and Clear, Rest the Body, Heal Animal |
| Clairvoyance | Eagle's Eye, Analyze, Attributes, Exposami, Odem Arcanum, Penetrating, Sensibal |
| Illusion | Chameleony, Duplication, Camouflage, Witch's Knot |
| Combat | Lightning, Darkness' Power (Ecliptifactus), Iron Rust, Fulminictus, Ignifaxus (Ignifaxius), Plumbumbarum, Terror Broom, Terror Power, Accurate Eye |
| Communication | Witch's Eye, Necropathia |
| Transformation | Eagle, Wolf; Arcano (Psychostabilis); Magic Armor (Armatrutz); Increase CH; Fire's Bane; Increase DX; Increase AG; Increase IN; Increase ST; Increase WD; Increase CR; Mutabili; Paralyze; Salother; Ocean's Floor; Visibili |
| Transmutation | Abvenenum, Aeolitus, Burn!, Claudibus, Darkness, Freeze Soft, Fiat Lux, Melt Solid, Silentium, Calm the Storm |

### 7.5 Melee weapons (cluebook)

Groups: EDG = cutting/edged, PTD = pointed, SWD = swords, AXE = axes, POL = pole arms, 2HD = two-handed. Prices in
silver crowns; weights in ounces.

| Weapon | Group | Damage | AT/PA mod | Weight | Price |
|---|---|---|---|---:|---:|
| Barbarian War Axe | AXE | 6–16 | −1/−4 | 150 | 110 |
| Basilisc's Tongue | PTD | 2–7 | −2/−3 | 25 | 25 |
| Bastard Sword | 2HD | 6–11 | −1/−2 | 140 | 110 |
| Bec de Corbin | EDG | 5–10 | −1/−2 | 90 | 110 |
| Brabak Bully | EDG | 6–11 | −1/−2 | 120 | 80 |
| Catchogre | PTD | 3–8 | −2/−3 | 30 | 95 |
| Cudgel | EDG | 2–7 | −1/−3 | 60 | 5 |
| Cutlass | EDG | 4–9 | −1/0 | 70 | 40 |
| Dagger | PTD | 2–7 | −2/−3 | 20 | 20 |
| Double Fleurs | POL | 4–9 | −1/−1 | 80 | 95 |
| Double Kunchomer | EDG | 7–12 | −1/−3 | 150 | 125 |
| Epee | PTD | 4–9 | 0/−1 | 40 | 55 |
| Foil | PTD | 4–9 | 0/−1 | 30 | 50 |
| Goupillon | EDG | 6–21 | −3/−4 | 240 | 110 |
| Grain Flail | EDG | 3–8 | −2/−3 | 100 | 20 |
| Halberd | AXE | 5–10 | −1/−3 | 150 | 75 |
| Hatchet | AXE | 5–10 | 0/−3 | 120 | 45 |
| Heavy Dagger | PTD | 3–8 | −1/−2 | 30 | 30 |
| Knife | PTD | 1–6 | −3/−4 | 10 | 5 |
| Kunchomer | EDG | 5–10 | 0/−1 | 70 | 70 |
| Mace | EDG | 5–10 | 0/−2 | 110 | 50 |
| Mengbilar | PTD | 2–7 | −3/−4 | 20 | 110 |
| Morning Star | EDG | 6–11 | −1/−3 | 120 | 50 |
| Obsidian Dagger | PTD | 1–6 | −2/−3 | 30 | 50 |
| Orc Hook | AXE | 6–11 | −1/−3 | 120 | 60 |
| Pike | POL | 4–9 | −1/−4 | 150 | 50 |
| Quarterstaff | POL | 2–7 | 0/−1 | 70 | 15 |
| Rapier | PTD | 4–9 | 0/−1 | 35 | 60 |
| Rondracomb | 2HD | 4–14 | −2/−2 | 145 | 140 |
| Sabre | EDG | 4–9 | 0/0 | 60 | 60 |
| Scythe | EDG | 4–9 | −3/−4 | 100 | 35 |
| Seal Slayer | EDG | 4–9 | 0/0 | 70 | 60 |
| Short Sword | SWD | 3–8 | 0/−1 | 40 | 45 |
| Sickle | EDG | 3–8 | −3/−4 | 30 | 25 |
| Skraja | AXE | 4–9 | 0/−2 | 90 | 50 |
| Spear | POL | 4–9 | 0/−3 | 80 | 30 |
| Sword | SWD | 5–10 | 0/0 | 80 | 85 |
| Trident | POL | 4–9 | 0/−3 | 90 | 45 |
| Tuzakian | 2HD | 7–12 | −2/−2 | 135 | 200 |
| Two-handed Sword | 2HD | 6–16 | −2/−3 | 160 | 135 |
| War Axe | 2HD | 6–16 | −1/−4 | 150 | 110 |
| Warhammer | EDG | 7–12 | −2/−4 | 150 | 100 |
| Whip | EDG | 1–6 | 0/−6 | 60 | 30 |
| Wolf Knife | EDG | 4–9 | 0/−1 | 50 | 90 |

The Sword and Sabre (no penalties) are the best general-purpose one-handers; Dwarves want an axe, Warriors a
two-hander or bastard sword. Druids may not use metal weapons.

### 7.6 Distance weapons (cluebook)

| Weapon | Group | Damage | AT/PA mod | Weight | Price (S) |
|---|---|---|---|---:|---:|
| Crossbow | Missile | 7–12 | 0/0 | 200 | 125 |
| Cutting Tooth | Thrown | 5–10 | 0/0 | 50 | 50 |
| Francesca | Thrown | 4–9 | −1/−3 | 60 | 35 |
| Long Bow | Missile | 5–10 | 0/0 | 30 | 50 |
| Short Bow | Missile | 4–9 | 0/0 | 20 | 45 |
| Sling | Missile | 3–8 | 0/0 | 10 | 15 |
| Throwing Axe | Thrown | 4–9 | −1/−4 | 120 | 35 |
| Throwing Knife | Thrown | 1–6 | −3/−4 | 10 | 10 |
| Throwing Star | Missile | 2–7 | 0/0 | 15 | 25 |

Arrows cost 5 bits each, bolts 8 bits.

### 7.7 Armour (cluebook)

| Piece | Slot | Protection (AR) | Hindrance AT/PA | Weight | Price (S) |
|---|---|---:|---|---:|---:|
| Boots | Feet | 0 | 0/0 | 75 | 9 |
| Shoes | Feet | 0 | 0/0 | 40 | 1 |
| Snow Shoes | Feet | 0 | 0/0 | 40 | 5 |
| Pants | Legs | 0 | 0/0 | 30 | 2 |
| Shirt | Torso | 1 | 0/0 | 30 | 2 |
| Chainmail Armor | Arms | 1 | 0/−1 | 80 | 50 |
| Leather Armor | Arms | 1 | 0/0 | 70 | 40 |
| Plate Armor | Arms | 2 | −2/−1 | 100 | 60 |
| Chainmail Shirt | Torso | 4 | −2/−2 | 320 | 200 |
| Winter Coat | Torso | 2 | −2/−2 | 120 | 50 |
| Leather Harness | Torso | 3 | −1/−2 | 180 | 80 |
| Quilt Armor | Torso | 2 | −1/−1 | 120 | 50 |
| Robe, simple | Torso | 0 | 0/0 | 50 | 5 |
| Robe, extravagant | Torso | 0 | 0/0 | 200 | 200 |
| Scale Armor | Torso | 5 | −5/−4 | 480 | 1,000 |
| Toadskin | Torso | 3 | −3/−3 | 150 | 60 |
| Iron Shield | Shield | 2 | −2/−1 | 200 | 45 |
| Shield | Shield | 1 | −1/0 | 140 | 25 |
| Iron Helmet | Head | 3 | −3/−2 | 180 | 80 |
| Leather Cap | Head | 1 | −1/0 | 90 | 40 |
| Pot Helm | Head | 2 | −2/−1 | 100 | 50 |

The "Chainmail/Leather/Plate Armor" entries of 70–100 oz are the arm pieces (the game's item data puts them in the
arm slot); the full-body protection is the Chainmail Shirt, Leather Harness or Scale Armor.

### 7.8 Magic items (cluebook, with game-code notes)

| Item | Where | Power |
|---|---|---|
| Amulet | Ship of the Dead | Fiat Lux (light) |
| Amulet | Various (e.g. the corpse on the Rovamund–Nordvest road) | Fire's Bane in combat (fire protection) |
| Amulet | Various (Dark Mage, the orc leader near Hermit's Lake) | MR +5 in combat |
| Amulet | Wolf's Lair | No hunger or thirst |
| Bastard Sword | Daspota | Breakage factor −5 |
| Chainmail Armor | Dragon's Hoard | AR +3 vs undead, but −1 LE per game turn (cursed) |
| Chainmail Armor | Daspota Treasure | AR 5, AT/PA −3 |
| Cursed Helmet | Various (Goblin Cave, Ardora) | AR 1, CH −1 |
| Death-Head Belt | Tumbledown Inn | Necrophobia −4 (game code) |
| Girdle of Might | Dragon's Hoard (dead dwarf) | ST +5 |
| Grimring | Hyggelik | AT/PA +2, unbreakable, +5 damage vs Orcs |
| Healing Potion / Potent Healing Potion | Shops, chests | 10 LP / 11–30 LP |
| Magic Potion / Potent Magic Potion | Shops, chests | 10 AP / 30 AP |
| Javelin | Spiders' Cave | AT/PA +1 |
| Magic Wand, Obsidian Dagger, Witch's Broom | Various | Count as magical weapons (can hurt demons) |
| Orc Hook | Daspota | Unbreakable |
| Ring with Blue Gem | Gorah | Arcano Psychostabilis |
| Ring with Red Gem | Spiders' Cave | Magic Armor |
| Sabre | Many places | +1 damage vs undead, BF 0 in combat |
| Short Sword | Daspota | AT +2, PA −1, unbreakable |
| Sickle | Daspota | Herb Lore +3 |
| Silver Coronet | A wilderness cavern | Protects against hunger and thirst |
| Silver Helmet | Wolf's Lair | Wearable by every archetype (game code) |
| Silver Mace | Tumbledown Inn | +4 damage vs skeletons (game code) |
| Spear | Spiders' Cave | Increased accuracy |
| Sword | Dragon's Hoard | AT +2, BF 0 |
| Throwing Dagger | Dragon's Hoard | Perfect accuracy |
| Two-handed Sword | Dark Mage's Ruins (cluebook; the game code's note says the Orcs' Cave) | Unbreakable |

The cluebook also recommends **Shurin-bulb poison** on swords and on a Magician's wand for hard fights.

### 7.9 Herbs (cluebook prices)

| Herb | Price | Effect |
|---|---|---|
| Atmon | 30 D | Temporary increase of all Body skills |
| Belmart | 12 D | Neutralises disease (preventive against disease and poison) |
| Donf | 20 D | Heals certain diseases (best against paralysis) |
| Finage | 8 D | Restores an attribute lowered by magic or disease |
| Four-leaf Loneberry | 7 S | Restores 1–6 LE; stacks up to 99 per slot |
| Gulmond | 6 D | Raises strength and endurance |
| Ilmen Leaf | 11 D | Calming hallucinogen; potion ingredient |
| Joruga | 18 D | Prevents and cures rabies |
| Kairan | 40 D | Ingredient of many magic potions |
| Mandrake | 8 S | Ingredient of many potions and elixirs |
| Menchal | 20 D | Halves poison effects |
| Olgin Root | 50 D | One week of immunity to all poisons and diseases |
| Shurin Bulb | 8 D | Poison |
| Tarnele | 5 S | +1 LE regeneration overnight |
| Thonnys | 35 D | Lets Elves, Witches and Druids meditate |
| Whirlweed | 7 D | Restores 10 LE |

### 7.10 Poisons (manual)

| Poison | Effect |
|---|---|
| Arax | Concentrated cave-spider venom: light damage, lowers combat values |
| Bane Dust | Slowly drains a caster's astral energy |
| Black Lotus | Pollen for a very potent inhaled poison |
| Fear Poison | Works like a successful Horriphobus |
| Golden Glue | Acidic contact poison on door handles and chest locks |
| Kukris | Deadly, nearly instant, very expensive |
| Shurin Bulb | Strong but very slow |
| Sleeping Poison | Puts the victim to sleep until struck |
| Toadstool Poison | From slimy toadstools |

### 7.11 Diseases (manual)

| Disease | Cause | Treatment |
|---|---|---|
| Tetanus | Infected wounds, monster bites, rusty weapons | Treat it early; deadly if ignored |
| Numbskull | Staying wet and cold too long | Almost any healing herb; can turn into Blue Cough |
| Blue Cough | Follows Numbskull | Only bed rest |
| Paralysis | Mostly from undead | Fast treatment with Donf |
| Battlefield Fever | Ghouls and undead; dangerous for elves | Joruga root together with Gulmond leaf |
| Frostbite | Marching in extreme cold | Prevention only: good shoes, warm clothes |
| Rabies | Animal bites | Bed rest and Joruga root; the victim may attack companions |

### 7.12 Creatures (cluebook)

LP = life points, MR = magic resistance, AC = armour, Att = attacks per round, HP = damage per hit, MP = movement.

**Chance encounters, humanoids**

| Creature | LP | MR | AC | Att | AT | PA | HP | MP |
|---|---|---|---:|---:|---|---|---|---:|
| Brigands | 30–54 | −4–0 | 3 | 1 | 11–12 | 8–10 | 5–10 | 8 |
| Brigand Leaders | 35–72 | 3–5 | 3 | 1 | 13–15 | 10–12 | 11–16 | 8 |
| Goblins | 11–40 | −4–4 | 2 | 1 | 7–13 | 6–9 | 3–9 | 7 |
| Orcs | 8–45 | −12–8 | 2 | 1 | 9–14 | 5–10 | 3–8 | 8 |
| Ogres | 31–50 | −3–2 | 3 | 1 | 9 | 3 | 8–18 | 10 |
| Pirates | 30–54 | −5–0 | 3 | 1 | 10–12 | 8–9 | 5–10 | 8 |
| Pirate Captain #1 | 39–84 | 1 | 3 | 1 | 15 | 12 | 9–14 | 8 |
| Pirate Captain #2 | 35–60 | 0 | 3 | 1 | 13 | 10 | 6–11 | 8 |

**Dungeon encounters**

| Creature | LP | MR | AC | Att | AT | PA | HP | MP |
|---|---|---|---|---:|---|---|---|---:|
| Dark Mages | 27–55 | 5–10 | 2 | 1 | 8–10 | 7–10 | 4–9 | 8 |
| Demon | 20 | 10 | 0 | 2 | 12 | 8 | 2–12 | 8 |
| Demon: Heshtot | 20 | 10 | 0 | 1 | 13 | 8 | 1–6 | 8 |
| Druids | 30–42 | 3–6 | 2 | 1 | 8 | 7 | 4–9 | 8 |
| Magicians | 27–55 | 7–10 | 2 | 1 | 8–10 | 7–10 | 4–9 | 8 |
| Mummies | 35–45 | 15 | 2 | 1 | 7 | 7 | 10–15 | 8 |
| Rogues | 30–48 | −2 | 3 | 1 | 10–12 | 7–9 | 5–10 | 8 |
| Skeletons | 15–25 | 12 | 1/4 | 1 | 7 | 7 | 5–10 | 8 |
| Thorwalians | 30–54 | −5–0 | 3/4 | 1 | 10–13 | 8–10 | 5–10 | 8 |
| Thorwalian Leader | 35–60 | 0 | 4 | 1 | 13 | 10 | 5–10 | 8 |
| Torturers | 41 | −1 | 2 | 1 | 13 | 12 | 5–10 | 8 |
| Zombies | 20 | 10 | 0 | 1 | 7 | 0 | 3–8 | 2 |

**Special places and opponents**

| Creature | Where | LP | MR | AC | AT | PA | HP | MP |
|---|---|---|---|---:|---|---|---|---:|
| Cultists | Nameless temple | 32–48 | −1–2 | 3 | 11–12 | 8–11 | 5–10 | 8 |
| High Priests | Nameless temple | 30–55 | 10 | 2 | 10 | 10 | 4–9 | 8 |
| Priests | Nameless temple | 31–42 | 4–5 | 2 | 8 | 7 | 4–9 | 8 |
| Cave Spiders | Spiders' Cave | 25–45 | 6 | 1 | 8 | 0/8 | 4–9 | 4 |
| Spider Demons | Spiders' Cave | 45 | 6 | 1 | 10 | 8 | 4–9 | 4 |
| City Guards | Towns | 30–48 | −1–2 | 3 | 9–12 | 9–11 | 5–10 | 8 |
| Guard Captains | Towns | 34–54 | 4 | 3 | 14 | 11 | 6–11 | 8 |
| Veterans | Towns | 40–90 | 6 | 3 | 16 | 14 | 7–12 | 8 |
| Dwarven Veterans | Dwarven mine | 80 | 8 | 4 | 16 | 15 | 9–14 | 8 |
| Dwarves | Dwarven mine | 60 | 6 | 4 | 13 | 11 | 7–12 | 8 |
| Estorik | Special | 50 | 0 | 4 | 13 | 10 | 5–10 | 8 |
| Gorah | Special | 55 | 9 | 2 | 13 | 10 | 5–10 | 8 |
| Orc Champions | Final battle | 50 | 10 | 2 | 18 | 14 | 10–15 | 8 |

**Animals and others**

| Creature | LP | MR | AC | Att | AT | PA | HP | MP |
|---|---|---|---:|---:|---|---|---|---:|
| Dire Wolves | 15–25 | 0 | 2 | 1 | 9–10 | 4 | 2–7 | 12 |
| Forest Gnomes | 22–32 | 7–12 | 6 | 1 | 14 | 6 | 7–12 | 11 |
| Harpies | 40 | 10 | 2 | 1 | 15 | 10 | 5–10 | 15 |
| Forest Lions | 20 | 4 | 1 | 1 | 11 | 6 | 5–10 | 9 |
| Forest Spiders | 16–21 | 7 | 1 | 1 | 9 | 0 | 2–7 | 3 |
| Stagga Beetles | 40 | 10 | 5 | 2 | 8 | 7 | 2–7 | 3 |
| Steppe Dogs | 6–11 | −2 | 1 | 1 | 5 | 2 | 1–6 | 9 |

Notes from the cluebook: Forest Lions and the Sabre-toothed Tiger attack twice per round and can split their
attacks; Harpies can turn friendly mid-fight; Cave Dragons breathe on anyone within five paces; Cave Spider bites
lower AT, PA, Agility and Dexterity; Heshtot demons can only be banished with magical or blessed weapons.

### 7.13 Towns and settlements

The 52 places in the game's own list: Thorwal, Serske, Breida, Peilinen, Rovamund, Nordvest, Kravik, Skelellen,
Merske, Efferdun, Tjoila, Rukian, Angbodirtal, Auplog, Vilnhome, Bodon, Upper Orcam, Phexcaer, Groenvelden,
Felsteyn, Hermit's Lake, Orkanger, Clanegh, Liskor, Thoss, Tjanset, Ala, Orvil, Overthorn, Rovik, Hjalsingor,
Guddasunden, Kord, Treban, Aryn, Runinshaven, Ottarje, Skjal, Prem, Daspota, Rybon, Ljasdahl, Varnhome,
Vaermhag, Tyldon, Vidsand, Brendhil, Manrin, Tjoila Ferry Station, Angbodirtal Ferry Station, Hjalland Farm and
Runin Lighthouse.

Highlights: **Thorwal** (capital, ~7,000 people, everything), **Prem** (~2,300, the Free Combat School, the
Abandoned Mine, Premian Brandy), **Phexcaer** ("City of Thieves", ~2,500, in the middle of the Orcish lands —
guard your purse), **Upper Orcam** (about 100 dwarf miners; the Dwarven Fortress), **Daspota** (pirates; every
house a fight), **Clanegh** (devout; Treborn's home; miracles slightly easier), **Varnhome** (last civilised
port before Daspota; Eliane), **Skelellen** (end of the road; wilderness beyond).

---

## 8. Tips & strategy

- **Take notes.** People mention people; the cluebook testers stress keeping a list of who told you about whom.
- **Marching order matters.** In towns lead with your most charismatic, socially skilled hero; in the wilderness
  with your best nature skills; in dungeons with your two strongest heroes and a lockpicker carrying spare
  lockpicks.
- **Cover every body slot** with armour; a bare foot is an opening.
- **Pin, then shoot.** Engage with fighters so enemies stop moving, keep archers and casters one square back.
- **Spread the load.** Over-encumbered heroes may have one movement point in a fight. Loot can be fetched later.
- **Keep two Whirlweeds per hero** and stacks of Four-leaf Loneberries; a healing potion in the **left hand** can
  be used instantly in combat.
- **Treat wounds after every fight** — tetanus and fever are common killers.
- **Cure before sleeping.** Diseased or poisoned heroes do not regenerate.
- **Prepare for travel:** fill bellies and waterskins, repair gear, rest, buy herbs, and put the right leader in
  front. In winter wear coats and boots.
- **Ships save time.** A fast, pricey ship is often worth a day's wait for the departure.
- **Fights early, levels early.** The bonus for the first fight against a new monster type rewards variety.
  Large first fights pay more.
- **A broken weapon is a liability** — the cluebook warns that one which breaks again before repair can be lost;
  carry a spare and visit smiths.
- **Do not plunder shrines or bodies** if you hope for miracles; donate regularly at the temples of your heroes'
  gods.
- **Watch the calendar.** Count on the late-game marches through Orcish country taking weeks.
- **Never touch the gold coins in Hyggelik's Ruin**, never the statues of the Nameless God, and ignore the boat in
  the Pirates' Cave.
- **Split-team puzzles** (levers that must be held, narrow passages, the mirror) appear in at least six
  dungeons; reunite afterwards.

---

## 9. Cheats & exploits (no trainer needed)

Tags: **[Verified]** = confirmed by two independent sources or by binary evidence (this repository's checks of the
v3.09 executable, or the decompiled game code); **[Reported]** = one source only.

### 9.1 Built-in cheat codes, debug modes and launch switches

- **No built-in cheat codes, debug menu or developer keys are known for this version.** The Bright Eyes
  decompilation of the German v3.02 executable — which covers the whole resident program and its overlays — has no
  cheat or debug input path beyond one compiled-out debug stub, and no cheat codes for the DOS game turned up in
  the cheat sites consulted. **[Verified]** as far as the German code shows. For the English v3.09 build, a
  second-pass search of `BLADEM.EXE` and `GEN.EXE` for debug, cheat or test strings found none, and further web
  searches (English and German) and the CRPG Addict's play-through turned up no cheat keys either. The English
  binary's key handling itself was not disassembled.
- **No command-line switches are documented.** GOG's launcher simply runs `INTRO` then `BLADEM`; you can run
  `BLADEM` alone to skip the intro, and `GEN` for the character generator (also reachable from the in-game
  start menu).
- **Difficulty:** *Novice* mode is the game's easy setting (automatic level-ups and best-hero selection); chosen at
  every start. **[Verified]** (manual; start-up prompt in the program).

### 9.2 Gameplay exploits and bugs

**Donation-bowl money (Dragon's Hoard, Runin).** **[Verified]** — reported by a cheat site ("enter 999999 and you
will receive money instead of donating it") and explained by the decompiled code: the bowl on level 1 reads up to
six digits into a 16-bit number and multiplies it by ten, so large entries wrap round to a *negative* donation,
which is then subtracted from your purse — i.e. added to it.

- Entering **999999** adds 27,018 bits (about **270 D**); entering **3277** adds the maximum, 32,766 bits
  (**327 D 6 S 6 B**).
- Step off the square and back on to use the bowl again.
- Caveat: the overflow arithmetic was checked in the German v3.02 code; the cheat report concerns the English
  release, and the cluebook confirms the bowl's location in the English game.

**Unlimited adventure points in the Abandoned Mine (Prem).** **[Verified]** — a cheat site reports "about 400
experience every time you leave the cavern"; the decompiled code shows why: every collapsing-ceiling square you
trigger adds to a counter, the counter is paid out on leaving as **8 AP per hero per cave-in** (5 if the group lost
a member), and the squares re-trigger whenever you step back onto them. Each cave-in risks 1d6+4 LE to the group
and some hours when two or more heroes fail a Stealth check, so keep everyone healthy and stealthy. The counter is
a single byte that resets each time you enter, so leave before about 250 cave-ins in one visit or it wraps to zero.

**Girdle of Might strength stacking.** **[Verified]** — reported as "change which hand the Girdle of Strength is in
repeatedly to increase your strength by five points each time … don't overdo it or you'll die"; the decompiled code
confirms it: moving the girdle from one equipped slot to another (e.g. right hand to left hand) applies its +5 ST
bonus again without removing the old one, and taking it off later removes only 5. The girdle lies on the dead
dwarf on level 1 of the Dragon's Hoard. **Stop well short of 127 ST**: the value is stored in a signed byte and
wraps round to a large negative number.

**Saving anywhere is nearly free.** **[Verified]** (v3.09 executable and decompiled code; the on-screen warning
says the same) — saving outside a temple costs each hero only **1 adventure point**, not the 50 the manual
threatens. Save before every risky choice.

**Waiting for the Orc army.** **[Verified]** (decompiled code; the v3.09 executable contains the same 10 Peraine 17
Hal check) — with Grimring in hand and the Orcish Document read, arriving early at the Orc camp lets you wait: the
calendar jumps to 10 Peraine 17 Hal and the final duel starts. There is no need to burn time.

**Re-rolling starting money.** **[Reported]** (official cluebook, testers' strategy section) — money is assigned when you
select an archetype. In the generator, pick *Change Attributes*, back out with Esc or the right button without
changing anything, and *Select Archetype* again: the money is rolled anew. The tester reports up to 200 D for a
Dwarf, 100 D for a Warrior and about 20 D for others. Not checked against `GEN.EXE`.

**Herb gathering for profit.** **[Reported]** (official cluebook, "I need money!") — a hero with good Herb Lore
gathers herbs in camp on every trek; sell them in town with your best haggler. Whirlweed and Atmon are valuable.

**Tavern income.** **[Verified]** (manual and decompiled code) — Cheat, Acrobatics and Instrument earn money in
taverns. A caught cheat is barred from that tavern.

**Luring fights for experience.** **[Verified]** (official cluebook; the CRPG Addict: "Every time I sleep without
setting a watch, an enemy attacks me") — travel between towns and sleep without posting guards: "Monsters can't
resist a sleeping party!" Combine with the first-encounter experience bonus.

**Temple donations do buy miracles.** **[Reported]** (a CRPG Addict commenter, German release) — offering money at
a temple works, but "it better be a lot of ducats if you expect wonders"; another commenter calls the return on a
large donation worthwhile. The rules are in section 4.10.

**Daspota house-clearing.** **[Reported]** (official cluebook) — nearly every house in Daspota holds bandits and
stolen loot; clear one at a time and sail to Varnhome's temple to save and sell between raids.

**Reported but not reproducible in the code:**

- *Quitting the final fight counts as a win.* **[Reported]** (Scorpia's review in *Computer Gaming World*, as
  quoted by the CRPG Addict, who did not see it himself; Wikipedia repeats it). In the decompiled German v3.02 code,
  *Quit & Reload* during the final duel returns a non-zero result, which the game treats as a defeat; if the bug
  existed, it was in an earlier release. Not tested in v3.09 — do not rely on it.
- *"Unlimited strength"* listed on cheat sites is the same Girdle of Might trick described above.

No item-duplication or character export/import trick could be confirmed from any source for this version.

### 9.3 Save and file tricks

- **Save-scum the random rolls.** **[Verified]** (manual and decompiled code: the rolls happen at the moment
  of the event) — level-up life gains (1d6, or 1d6+2 for casters), the d20 rolls for reducing a negative trait,
  each skill and spell increase attempt, haggling, miracle requests and the Unicorn's *random* map piece are all
  rolled on the spot. The level-up screen appears automatically once the party is outside a building with enough
  AP: save in a temple first, then step outside; reload if the rolls disappoint.
- **Character re-rolling.** **[Verified]** (manual) — *New Attributes* rerolls everything as often as you like;
  *Change Attributes* converts negative-trait points into positive ones at 2 : 1 within the 8–13 / 2–8 limits.
  Building heroes by hand (rather than *Choose Archetype*) gives better attributes.
- **Back up your files.** Saved games are the `*.GAM` files in the game folder; heroes made with the generator are
  `*.CHR` files (the six pregenerated ones ship as `ARBOSH.CHR`, `RHENAYA.CHR`, `HJALDIS.CHR`, `TALIMEE.CHR`,
  `TAMION.CHR`, `YARANO.CHR`, and `START___.GAM` is the shipped starting game). Copy them elsewhere before
  experimenting; the game keeps its working copies in the `TEMP` folder while it runs, so copy files only when
  the game is not running.
- **Copy protection.** Answer manual questions from GOG's `passwords.pdf`; town-direction questions from the
  overland map. Three wrong answers end the program — just start again.
- **DOSBox speed.** Raise cycles (Ctrl+F12) to hurry long travel animations; lower them (Ctrl+F11) if combat
  animation becomes hard to follow. Within the game, *Adjust Performance* 1 makes combat faster.
- **Carry the party on.** After victory the game offers a save "for continued play" to import into *Star Trail*.
  Keep that file and a copy of it. Mixing language versions is untidy: a CRPG Addict commenter who imported a
  German save into the English *Star Trail* saw "funny effects with the exp on the character screens"
  **[Reported]**. No trick that exploits the import (for example re-importing for extra money or items) was found
  in any source.

For direct memory/save editing, see the [Realms of Arkania: Blade of Destiny trainer](../RealmsOfArkaniaBladeOfDestiny/README.md).

---

## 10. Sources

**Local primary sources (GOG edition, `C:\Program Files (x86)\GOG Galaxy\Games\Realms of Arkania\`)**

- *Realms of Arkania User's Guide* (`MANUAL.PDF`) — rules, controls, archetypes, skills, spells, herbs, diseases,
  hints.
- *Realms of Arkania: Blade of Destiny Clue Book* (`Cluebook.pdf`, Sir-Tech, by Brenda Garno) — strategies, the
  quick walkthrough and map-piece locations, Who's Who, NPCs, item/herb/creature tables, and the key to every town
  and dungeon plan. Printed page numbers are cited as "CB p.".
- `passwords.pdf` — copy-protection answer list (not reproduced here).
- The game data itself: `BLADEM.EXE` (v3.09) and `BLADE.DAT` — the experience table, the deadline and Orc-camp date
  checks, the out-of-temple save penalty and the riddle answers (`SPIDERNET`, `MACTANS`, `MARBO`, `TAIRACH`,
  `WHEEL`) were read directly from the executable; skill, spell, town and item names from `TEXT.LTX` and
  `ITEMNAME`; the copy-protection prompts from `FIGHTTXT.LTX`; the starting party from the shipped `.CHR` files.

**This repository**

- [Trainer README](../RealmsOfArkaniaBladeOfDestiny/README.md) and
  [reverse-engineering notes](../RealmsOfArkaniaBladeOfDestiny/docs/ReverseEngineering.md) — file formats, the
  start date (17 Praios 15 Hal, verified live) and calendar.
- The trainer's existing [StrategyGuide.md](../RealmsOfArkaniaBladeOfDestiny/docs/StrategyGuide.md) was consulted
  but **not relied on**: its informant list, town table (e.g. listing Prem as town 47 instead of `TownBook`'s 39),
  skill and spell lists and item numbers disagree with the game data and the official cluebook.

**Web**

- Bright Eyes project (decompilation of the German v3.02 *Schicksalsklinge*):
  <https://github.com/Henne/Bright-Eyes> (`src/custom/schick/rewrite_m302de/`) — used for the level-up, regeneration,
  market, bank, temple-miracle, map-piece, final-battle, deadline, donation-bowl, Prem-mine and girdle logic.
- Cyberly game-cheats page, "Realms of Arkania: Blades of Destiny":
  <https://www.cyberly.org/game-cheats/pc/realms-of-arkania-blades-of-destiny.html> — donation bowl, Prem cavern,
  Girdle of Strength, seven-piece rule, German deadline date.
- SuperCheats PC page (title of the "Girdle of Strength Glitch" and the donation-bowl tip seen in search results;
  the page itself refused automated access):
  <https://www.supercheats.com/pc/realmsofarkaniabladeofdestinycheats.htm>
- Wikipedia, *Realms of Arkania: Blade of Destiny*:
  <https://en.wikipedia.org/wiki/Realms_of_Arkania:_Blade_of_Destiny> — release history, time limit, Star Trail
  import, the reported final-fight bug, the 2013 remake.
- The CRPG Addict, "Realms of Arkania: Won!" and "Realms of Arkania: Blade of Destiny" (final rating 44), February
  2020, with reader comments — sleeping without a watch, Scorpia's final-fight report, temple donations, the
  Star Trail import, the GOG version feeling easier:
  <https://crpgaddict.blogspot.com/2020/02/realms-of-arkania-won.html> and
  <https://crpgaddict.blogspot.com/2020/02/realms-of-arkania-blade-of-destiny.html>
- Second-pass web searches: the CRPG Addict's posts; English cheat sites for temple, tavern and import tricks
  (only the Cyberly items above came back); a German search for *Schicksalsklinge* bugs and duplication (only
  reviews of the 2013 remake). GameFAQs refused automated access, so its FAQs were not consulted.

**Confidence legend**

- **[Verified]** — two independent sources, or binary/decompiled-code evidence.
- **[Reported]** — a single source; not independently confirmed.
- "Game code" in §§4–5 — the Bright Eyes decompilation of German v3.02 and/or direct checks of the English v3.09
  files; where only the German code was examined, its logic is assumed to carry over to v3.09.
