# Legend of Faerghail — Clue Book & Strategy Guide

*Electronic Design Hannover / reLINE Software (Amiga edition published by Rainbow Arts), 1990 · Covers: the IBM PC DOS hard-disk release (`LOF.EXE`, build stamped 19.06.1990, EGA) running under DOSBox / DOSBox-X — the build the [Legend of Faerghail trainer](../LegendOfFaerghailTrainer/README.md) targets*

> **Spoiler levels.** Sections 1–4 are spoiler-light. Section 5 (Walkthrough) and the maps are full spoilers. Section 7.9 (riddle answers) and parts of section 9 are spoilers too.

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
| **Setting** | The Valley of Faerghail: the county of **Thyn** in the east and the larger county of **Cyldane** in the west, separated by the "Dragon's Tail" mountains. The Dwarven mines of **Khazad Maran** run under the range. |
| **Genre** | First-person, square-by-square party RPG. Combat is turn-based and rank-based, in the style of SSI's *Phantasie*. |
| **Party** | Up to **six** characters. Non-player characters who join you on the road take one of those six slots. |
| **Characters** | 6 races, 12 trades, 5 attributes, 9 trained abilities, 8 languages, 6 schools of magic (127 learnable spells) |
| **Goal** | Carry the Count of Thyn's plea for troops to Count Hagror of Cyldane, find out why the peaceful Elves have turned murderous, and end the threat at its root: the **Mask Bearer**, the dark lord **Balaan** and the great red dragon in the inactive volcano. |
| **Length** | Long. The CRPG Addict played 19 hours and estimated about 15 more to finish. |

### Premise

The manual opens in a tavern in Thyn. The Elves of the valley have started attacking the men of Thyn
without any reason anyone can see, and Thyn has not fought a war in generations. An informant called
**Sarian** tells you, a farmer's son with ambitions, that the Count wants volunteers. The Count sends
you to Cyldane to ask **Count Hagror** for troops and to "find out the reason for the strange behaviour
of the normally peaceful Elves and wipe out this cause". Nothing is said about pay. You leave the
palace with a purse, an empty party roster and directions to the nearest inn.

The deeper story is told by a torn book you find in two halves, *The Legend of Faerghail*. A thousand
years ago the Lord of Darkness, **Balaan**, allied with **Istrildiar**, King of the Dragons. A band of
champions, one from every good race, overthrew them. Balaan was banished to another dimension and the
dragon was sealed in a cave "never to be opened by human hand".

### What kind of game it is

It is an exploration-heavy dungeon crawler with an unusually simulation-minded rule set:

- Rations are eaten daily.
- Morale ("Spirits") sags the longer you are away from shelter.
- Town gates and tavern doors close at sunset.
- Weapons and armour wear out.
- Walking into walls and trees hurts.
- Many fights can be talked out of, if someone in the party speaks the enemy's language.

Puzzles are mostly riddles, keys and placed objects. A handful of steps depend on maps printed in
the original manual.

### Versions

| Version | Notes |
|---|---|
| **Amiga** (Rainbow Arts, 1990) | The original. It has sound and ambient effects. Several Amiga releases have game-breaking bugs: per the CRPG Addict and his readers, English v2.0e is the clean one. |
| **Atari ST** | German only at the time of the CRPG Addict's coverage. |
| **IBM PC DOS** (reLINE, 1990) | A port by Holger Heinrich, according to Olaf Barthel quoted by the CRPG Addict. EGA graphics, no sound. **This guide covers this version.** The copy analysed for the trainer is a 1992 hard-disk repackaging: `LOF.EXE` (315,152 bytes, build stamp `19.06.1990`, internal version string `V8.9-e 09-09-90`) plus `VOR.EXE` (the intro) and `START.BAT`. |

The DOS screens and the manual (written for the Amiga) disagree in several places: trade names,
menu letters and the pause key. Where they differ, this guide follows the DOS program.

### Running it today

- **Start it with `START.BAT`.** It runs the intro (`VOR.EXE`) and then the game. `LOF.EXE` started
  on its own stops with *"Please start LOF with START.BAT!"*.
- **Slow DOSBox down.** The game has **no frame limiter**: it redraws and polls the keyboard as fast
  as the emulated CPU allows. At DOSBox's default `cycles=auto` the wilderness scrolls past faster
  than you can steer, and message pages vanish before you can read them. Set `cycles=fixed 3000` in
  the `[cpu]` section of `dosbox.conf`, or press `Ctrl+F11` in the DOSBox window to slow it in steps
  of about 10% (`Ctrl+F12` speeds it up again). Around 3,000 cycles plays comfortably.
- **Mouse or keyboard.** The game was designed for the mouse: the right button opens the command menu
  and also means "Continue". Every command also has a key (section 3).
- **If the 3-D view is empty,** check the Options menu (`O` → `(G)raphics on`). With graphics switched
  off the dungeon view shows no monsters or chests. A reader of the CRPG Addict suggested this
  explains some "missing graphics" reports.
- **Saving.** Read [section 9.3](#93-save-and-file-tricks) **before** you rely on loading a save. In
  the repo's testing, this release refused to load its own saved games.
- **Copy protection.** The repo's live sessions went straight from the intro to the tavern; no
  manual-lookup question was seen. The original release protected itself through its printed
  material. The map on the back of the manual (the "amulet" map) shows the safe path through a
  deadly maze late in the game, and a family tree answers a riddle. Text-only copies of the manual
  lack both. This guide gives the riddle answers (section 7.9) and points to a written route for the
  maze (section 5, step 12).

---

## 2. Getting started

### 2.1 The tavern in Thyn

You begin in the Inn at Thyn with no companions. The inn menu (DOS letters) is:

| Key | Command | What it does |
|---|---|---|
| `P` | Pick-pocket | Send one character to lift purses. This is risky; see 4.10. |
| `R` | Rest | A night's stay, with or without replenished rations, paid by one character |
| `L` | Look for new character | Roll a new character to your specification |
| `E` | Erase a character | Delete a character from the roster |
| `A` | Add a new character | Recruit a stored character from the roster into the party. The manual calls this "Recruit". |
| `D` | Dismiss a character | Send a party member back to the roster |
| `O` | Open file | Load a saved game |
| `C` | Continue | Leave the inn |

The **roster** holds at most **32** characters, and the party holds **six**. Characters keep their level,
equipment and gold in the roster between sessions.

Your copy may already have a few ready-made characters in the roster. The copy analysed has eleven
Rnk 1 characters (warriors, a rogue, a healer, a magician, a smith, a paladin) and one non-player
warrior, Siegurd. Recruiting a full ready-made party is the fastest start. Rolling your own gives far
better characters.

### 2.2 Rolling characters

`L` opens a search screen. Fix any of **(S)ex**, **(R)ace** and **(T)rade**, then choose **(L)ook
for...**. Each candidate can be **(A)ccepted and included** or **(D)eleted** (keep searching). There is
no limit on re-rolls. Name a character you accept (up to **10 letters**; names must be unique) and it
goes into the roster. Use `A` to put it in the party.

Attributes vary less from roll to roll than in most games of the period, but a patient roller still
gets several 18–19s. All ten ready-made player characters in the analysed roster have 19 in their
main attribute.

### 2.3 Races

| Race | Strengths | Limits |
|---|---|---|
| **Human** | No trade restrictions. | No bonuses either: "Humans are nothing special!" |
| **Half-Elf** | Some Elven advantages, but not all of them. | — |
| **Elf** | Intelligent, superb archers, nearly immune to paralysis | Weak in melee; arrogant |
| **Halfling** | Natural thieves and scouts; good with bow and sling | Not heroic fighters |
| **Dwarf** | Strong and tough; good warriors and smiths; starts speaking **Dwarven** | **Can never be a Magician**; distrusts Elves |
| **Half-Orc** | Nearly as strong as an Orc; starts speaking **Orc** | Not bright; quarrelsome |

The CRPG Addict found these combinations blocked: Elf Paladin, Halfling Barbarian, Dwarf Magician and
Half-Orc Druid. See 9.2 for the reported way round the restrictions.

### 2.4 Trades

| On screen (DOS) | Manual name | Prime attributes | Notes |
|---|---|---|---|
| Warrior | Warrior | Strength, Constitution | Every party needs one. Can break doors down. |
| Barbarian | Barbarian | Strength, Dexterity | Born, not trained. Tougher in the wild. Detests magic. |
| Rogue | Thief | Dexterity | Traps, locks, pick-pocketing and the **Sneak/Stalk** combat action. Leather or Elven chain armour only. Needs **Thieves' picks** to work locks. |
| Smith | Blacksmith | Strength | Repairs the party's weapons and armour in the field (`F`). Needs an **anvil and a hammer**, and uses rations doing it. Casts a short list of trade spells (with anvil and hammer). Leather armour at most. |
| Scout | Ranger | Strength, Wisdom | A warrior variant. Sizes up enemy groups after each combat round. Casts spells from **Rnk 6**. The manual does not say from which list. |
| Priest | Cleric | Wisdom | Defensive and healing magic, cast from memory (no spellbook) |
| Druid | Druid | Wisdom | Elemental and nature magic. "Nature seldom turns on" a party with a druid. |
| Magician | Magician | Intelligence | The heavy attack magic. Bound to a **spellbook**. **No metal armour.** |
| Illusionist (`Illusion.`) | Illusionist | Intelligence, Dexterity | Illusions, utility spells (Magic map, Open locks, Disarm traps). Spellbook. No metal armour. |
| Paladin | Paladin | Strength, Wisdom | A knight. Gains **clerical magic from Rnk 4**. Will not attack a good creature. |
| Healer | Healer | Wisdom, Dexterity | **Always female.** Healing and protective magic only. No metal armour. |
| Monk | Monk | Dexterity, Wisdom, Constitution | No armour, blunt weapons, some thief skills. Can Sneak/Stalk in combat. |

A thirteenth trade, `??`, appears only on **non-player characters** met on the road. They show as
"Rnk 0".

### 2.5 Starting kit

The ready-made characters show what each trade starts with:

| Trade | Starting equipment | Starting spells |
|---|---|---|
| Warrior / Paladin | Leather armour, Small shield, Short sword | — |
| Rogue | Leather armour, Short sword, Thieves' picks | — |
| Smith | Leather armour, Warhammer, Anvil, Sledge-hammer | Disrupt |
| Magician | Robe, Spellbook, Hand axe | Burning hands, Light |
| Healer | Robe, Quarterstaff, Spellbook, Trident | Cure light wounds |

Starting hit points are tiny: **5 to 14 at Rnk 1**. Starting gold is a few coins to about a hundred.

### 2.6 Recommended parties

| Party | Why |
|---|---|
| **Paladin, Magician, Healer (Elf), Priest (Half-Elf), Smith, Rogue** | The party recommended by the mogelpower.de walkthrough. Two healers keep the party alive through the dragon's fire breath at the end (step 16), and the Smith saves trips to town for repairs. |
| **Warrior or Barbarian, Paladin, Rogue, Priest or Healer, Magician, plus a flex slot** | Fill the flex slot with a Scout for enemy intelligence, a Smith for long trips, or a Dwarf for the Dwarven tongue. This is the earlier trainer guide's suggestion. |

Whatever you pick, you want:

- someone with high **Negotiating** who speaks **Orc** (Half-Orcs start with it);
- a **Rogue** for locks and traps;
- at least two characters who can **heal**;
- a **Smith**, unless you enjoy walking back to town for repairs.

Experience goes to whoever did the work, not to the party as a whole. The manual suggests putting
the characters least likely to earn it at the **top** of the list.

### 2.7 The first hour

1. Recruit or roll six characters. Buy **rations** (each character eats about one a day; the inn can
   refill everyone) and **light**: a Tinderbox plus a Lantern and Flasks of oil, or Torches. The game
   tells you when a character "needs a tinderbox" or "a bottle of oil to fill the lantern".
2. Check the trade tools: spellbooks for Magicians, Illusionists and Healers; Thieves' picks for the
   Rogue; anvil and hammer for the Smith. "In order to do magic, one needs his book of magic!"
3. Leave town with `C`. On the way out a town guard gives you **the Amulet**, "a gift from the Count".
   You will use it more than once.
4. It is early morning and the sun is rising **in the east**. You have no compass. Watch the sun and the
   status panel's "Facing …" line, and **map on paper**.
5. Stay near Thyn at first. Fight what you can, retreat from what you can't, and get back inside the
   gates **before sunset**, or you will be sleeping outdoors with bandits (and, at full moon,
   werewolves).
6. Early on a large warrior, **Siegurd**, asks to join. He is a strong non-player character (96 hit
   points in the analysed roster). The walkthroughs note that he soaks up most of the early experience
   and gold, so plan to dismiss him later, in the wilderness.

---

## 3. Controls

The game reads the keyboard through DOS. Letters are not case-sensitive. **Space, Return or the right
mouse button** always means "(C)ontinue".

### 3.1 Moving (wilderness and dungeons)

| Key | Action |
|---|---|
| Cursor Up | Step forward |
| Cursor Left / Right | Turn left / right |
| Cursor Down | The fourth movement action (step back / about-face) |
| End, PgDn, Ins | Also bound to movement actions in the program; their exact effect was not confirmed |

### 3.2 Field commands

| Key | Command | Notes |
|---|---|---|
| `U` | Use item | Choose the character, then the item: potions, scrolls, wands, quest items |
| `C` | Cast spell | Choose the caster, then the spell |
| `F` | Forge | A Smith repairs another character's weapon, armour or shield. Needs his tools and rations. |
| `R` | Rest | 2 / 4 / 6 / 8 periods (¼, ½, ¾ or a whole day), then choose a watchman or none |
| `D` | Dismiss | Only in the wilderness, so the character can reach a tavern. In dungeons only NPCs can be dismissed. |
| `L` | Lure | Drop gold or rations as bait to shake off pursuers |
| `M` | Magic ball | Only once you own the Crystal ball: an automap |
| `P` | Pick lock | A Rogue with his tools works the door in front of you |
| `O` | Options / files | `(S)ave a game`, `(L)oad a game`, `(M)onitor flickering on/off`, `(G)raphics on/off` |
| `S` | **Pause** | "Pause - Game stopped." The manual (Amiga) says `P`, but in the DOS program `P` is Pick lock and `S` pauses. Confirmed by the program code and the mogelpower walkthrough. |
| Right mouse button | The command menu | The same commands as a pop-up menu |

### 3.3 Towns

Entering Thyn or Cyldane offers **(E)mporium, (B)ank, (I)nn, (H)ouse of trades, (T)emple, (C)ontinue**.

| Building | Menu |
|---|---|
| **Emporium** (the Steelstone trading post) | `(B)uy wares`, `(S)ell wares`, `(R)epair wares`, `(G)ather gold` |
| **Bank** | `(D)eposit/open account`, `(W)ithdraw/close account`, `(E)xamine accounts`, `(J)oint deposit` |
| **Inn** | See 2.1 |
| **House of Trades** (the Grand Board of Trades) | `(T)raining`, `(L)earn magic spells`, `(A)nother language`, `(J)oint deposit` |
| **Temple** | `(H)eal character` (`(W)ounds`, `(I)llness`, `(B)oth`), `(R)evive a dead character`, `(J)oint deposit` |

**Joint deposit** (also called "Gather gold") pools the party's coins on one character so a single
person can pay a large bill.

### 3.4 Encounters and combat

| When | Keys |
|---|---|
| Meeting a group | `(A)ttack`, `(G)reet your opponents`, `(T)alk to them`, `(W)ithdraw at once` |
| Talking | Choose a speaker, then `(T)rade wares`, `(W)ithdrawal` (ask to be let go) or `(R)ecruiting` |
| Each round | `(A)ttack!` (watch the round) or `(Q)uick combat` (results table only) |
| Per character | `(D)efend`, `(A)ttack`, `(S)neak`, `(U)se object`, `(P)erform magic`; ranks `1` Kill, `2` Attack, `3` Defence, `4` Retreat |

The game remembers each character's rank and action, and reuses them as defaults in later rounds and
fights.

### 3.5 Character sheet and inventory

Click a party member (or press their number) to see five pages:

1. Rnk, attributes, hit points, magic points, health state, experience, weight
2. Load, rations, gold and inventory
3. Spells, as uses left today out of the daily maximum. Casters only.
4. The nine abilities, in %
5. Languages spoken

`(E)xchange gold/rations` passes coins or food to another character.

In the inventory list:

- `E` marks a worn or wielded item.
- `+` marks an item this character cannot use.
- The percentage is the item's condition.

Selecting an item offers `(P)ut on`/`(P)ut off`, `(U)se it`, `(L)eave it`, or passing it to a
companion.

---

## 4. How the game works

### 4.1 Attributes

| Attribute | Governs |
|---|---|
| **Strength** | Damage dealt and carrying capacity. Prime for Warrior, Barbarian, Paladin. Men are usually stronger. |
| **Intelligence** | Magician-family power; how quickly languages are learned |
| **Wisdom** | Priest, Druid, Scout and Healer magic; casting from memory. Women usually have a little more. |
| **Dexterity** | Armour class, reactions, traps and pockets. Prime for Rogue and Monk. |
| **Constitution** | Hit points and resistance to poison and illness. Women usually have a little more. |

Intelligence is fixed at birth. Training at the House of Trades can raise **Strength, Dexterity,
Constitution and Wisdom**: the game reports "*X* profits from training", followed by
"Strength improves!" and so on. Rare fountains, stones and potions also raise attributes.

### 4.2 Abilities

Every character has nine trained abilities, shown as percentages on sheet page 4:

| Ability | Use |
|---|---|
| **Negotiating** | Buying cheap and selling dear, and parleying with enemies. "Very important." |
| **Attack** | The chance of a heavy blow |
| **Defence** | Parries, feints and dodging spells |
| **Concentration** | Spell effect, and how fast new spells and languages are learned |
| **Pick-pocketing** | Lifting purses in taverns |
| **Stalking** (Sneak) | Creeping round the enemy line to strike from behind |
| **Trap detecting** | Spotting a trap before you walk into it |
| **Trap disarming** | Removing a spotted trap safely |
| **Lock picking** (Open doors) | Opening locked doors without breaking them |

Abilities **improve with use**. The game announces "(Lock picking improves!)", "(Sneaking ability
improves!)", "(Negotiating ability improves!)", "(Concentration improves!)" and similar messages. Haggling
too hard in the Emporium can lower Negotiating ("Negotiating ability decreases!").

### 4.3 Languages

There are eight languages: Common, Animal, Orc, Lizard (Troglodyte), Dwarven, Elven, Dark and Magic.
A character either speaks one or doesn't. You need **one speaker** of the right language in the party
to talk to a group:

- **Common** — everyone has it.
- **Orc** — the most useful second language, because Orcs are everywhere.
- **Animal** — wanted by Druids and Scouts.
- **Elven** — the plot is an Elven problem.
- **Dark** — spoken by everything that lives underground and shuns daylight.
- **Magic** — lets a Magician control conjured and fantastic beings.

Languages are taught at the House of Trades for gold. Success depends on Intelligence and
Concentration, and learning raises Concentration.

### 4.4 Time, light and direction

- The day has eight periods: Midnight, Dawn, Early morning, Morning, Midday, Afternoon, Sunset and
  Evening. The status panel shows the time, your heading, the party's Spirits and the ration count.
- **Town gates and tavern doors close at sunset** ("The town gates are closed and locked 'till early
  morning"; "'Drink up' time has passed").
- There is no compass. The sun rises in the east.
- Dungeons need light. Torches burn out, a lantern needs oil, and "a sudden breeze puts out the light!"
  Illusionists and Magicians have light spells.
- The 3-D view does **not** draw a wall that is exactly to your left or right. You have to turn to see
  it. Map carefully.

### 4.5 Food, rest and Spirits

- **Rations.** Each character eats about one ration a day. The program decrements each character's
  rations once per day. The CRPG Addict counted "six per day" for his six-person party. A character
  who has run out eventually starts losing a tenth of their maximum hit points each day; that is an
  inference from the program code, not observed in play. Animals killed in combat often yield rations
  (the `Rt` column of the after-combat table).
- **The inn** sells a night's stay, or a night's stay **with replenished rations**, paid by one
  character. The mogelpower walkthrough counts 84 rations after a refill, which is 14 per character
  for six characters.
- **Resting outdoors** (`R`) restores hit points and magic points. A **watchman** you post does not
  recover that night. A character who is not healthy can't stand watch. With no watch, intruders may
  "search the baggage of the companions". A watchman who wakes may drive them off, or be "killed from
  behind by the intruders!". Characters without enough rations are "not completely rested".
- **Spirits** (morale) runs Good → Satisfactory → Mediocre → Alarming → Bad, and worsens with time on
  the road and with wounds. A reader of the CRPG Addict reports that resting at the inn does **not**
  restore Spirits but resting outdoors does. Push on too long and "the companions are tired and
  won't go on".

### 4.6 Movement hazards

- **Walking into a wall or tree hurts** ("Ouch!"). The CRPG Addict found that three or four bumps
  could kill a weak character. Low DOSBox cycles help here, because holding a key at full speed is
  how most accidental bumps happen.
- Traps are covered in 4.11.
- Some floors spin you round ("you feel light-headed"). Some passages pull you back ("A powerful force
  pulls you back!"). Some floors are slippery.
- Deep water: "You'll sink with that heavy armour!" Take armour off (put it off, don't drop it) before
  diving through a flooded passage.

### 4.7 Encounters, parley and lure

When you meet a group you can attack, greet, talk or withdraw:

- **Greet.** Friendly groups greet you back and pass. Aggressive groups attack anyway.
- **Talk.** Your chosen speaker must share a language with the group and have enough Negotiating.
  Then you can **trade** (wandering traders sell potions and scrolls, usually overpriced), ask to
  **withdraw** (no experience, but Negotiating may improve) or **recruit** them. **Evil creatures will
  not parley.**
- **Lure** (`L`) drops food or gold to delay pursuers. Animals stop for scraps; intelligent monsters
  want gold.

### 4.8 Combat

Your party stands in four ranks facing the enemy's three:

| Rank | Effect |
|---|---|
| **Kil** (Killing) | Closest. Best chance to hurt, and to be hurt. |
| **Att** (Attacking) | Still in reach, a little safer |
| **Def** (Defending) | Blocks attacks. Use it for the wounded. |
| **Ret** (Retreating) | Furthest back. **Best for casters**: the further from the fray, the better the concentration. |

| Action | Notes |
|---|---|
| **Defend** | Blocks incoming blows |
| **Attack** | With the wielded weapon, or fists. Only the enemy's **front line** can be hit in melee. |
| **Sneak/Stalk** | Rogues and Monks only. The character vanishes for a round, reappears behind the enemy and can hit **any** target. Dexterity and Stalking decide success. |
| **Use object** | Wands, magic weapons, staffs, scrolls, rings |
| **Perform magic** | Cast a spell |

**Quick combat** resolves the round and prints one line per character:

- `HP` — hit points lost.
- `W` — the weapon was damaged.
- `A` — armour damaged (the DOS screen labels this column `P`).
- `B` — a skill bonus earned.
- Whether the attack passed or failed.

A Scout in the party also reports the enemy's condition: from "practically no wounds" to "on Death's
door".

After combat, a table shows the gold, rations, experience and hit points gained or lost per character.
Gold is what each character could carry away, not a share of the total. Monsters pick up treasure as
they roam, so killing one can recover loot.

**Experience** depends on what each character achieved: wounds dealt and rounds won. Magicians also
gain experience for each well-cast spell.

**Monster special attacks** you will meet (from the game's combat messages):

| Effect | Remedy |
|---|---|
| Poison | Relieve poison, Cure poison, Antidote I/II, the Temple |
| Paralysis / stun | Rest; the Temple. The CRPG Addict found an Elven mage's stun lasted until he paid the Temple. |
| Petrification ("turns to stone") | "Advanced healing magic", per the manual |
| Disease ("infects") | Cure illness, the Temple (Illness) |
| **Level drain** ("goes down an experience level!") | None known |
| Theft ("steals from") | — |
| **Rust** ("The armour/shield/weapon rusts!") | Repair at the Emporium or by a Smith |
| Life-energy drain | Healing |
| **Werewolf curse** | Remove curse ("is freed from the curse of the werewolf!") |

**Equipment wears.** Condition drops when weapons strike armour or armour is hit. A worn-out weapon
can "break with a loud bang!", and a "miserable" item cannot be used at all.

### 4.9 Magic

- **Magic points** are a daily budget, and every spell costs about the same amount. The manual says
  "each of these spells cost only one magic-point". Only **rest** restores magic points.
- Each spell also has a **maximum number of casts per day**, shown on sheet page 3 as `left / max`.
  For example, Burning hands 8/day, Light 4, Healing (group) once.
- **Magicians and Illusionists** need their spellbook ("In order to do magic, one needs his book of
  magic!"). **Priests** cast from memory. **Smiths** need anvil and hammer.
- Rank matters: a caster in the Ret rank does best, and one in the Kill rank with an Orc on his back
  does worst.
- New spells are bought at the House of Trades. Learning can fail "through insufficient
  concentration", and success raises Concentration.
- Some walls "absorb the magic with a hissing noise", and some rooms are anti-magic.
- The full spell lists are in section 7.4.

### 4.10 Money

- **Levelling costs real money.** Training to the next Rnk at the House of Trades costs about **1,500
  gold** early on (CRPG Addict), or 1,500–2,250 (mogelpower). An early battle pays about 4 gold a head.
  The first hours are about money as much as combat.
- **The Emporium** buys and sells, repairs non-magical gear and haggles:
  - Push the price too far and the trader calls you "impudent" and withdraws the offer.
  - The Emporium cannot appraise or repair **magic** items ("my knowledge, as a tradesman, ends here").
    Use a Smith for those.
  - The Emporium can run out of money.
  - You can buy back what you sold, so it doubles as a store for bulky quest items. The
    walkthroughs use this for the Sarcophagus.
- **The Bank** keeps gold in personal accounts. Deposits are **not perfectly safe**: the program has
  events in which the bank "was robbed after your last visit, and all deposits were stolen", or an
  employee "has run off with 50% of the gold". How often these happen was not determined.
- **Pick-pocketing** in the inn can pay well, but a character caught may be held in custody until your
  next visit to that town, or "lucky" enough to lose the right hand. A first offence gets a warning.
  Each attempt can raise the skill.
- **Information sellers.** Small creatures in the dungeons sell "secrets" for 100–350 gold. The hints
  are real (section 5 quotes several).

### 4.11 Traps

Trap kinds in the program: Knee, Arrow, Stone, Gas, Small bomb, Middle-sized bomb, Pit, Flame, plus
dummies. The deadly variants include:

- spear pits;
- ceiling collapses ("You're buried alive!");
- acid drips;
- crushing tree trunks;
- lava holes.

**Trap detecting** lets a character recognise a trap and "thwart its purpose". **Trap disarming**
removes one; a clumsy disarmer "makes a boob". Illusionists and Druids have trap spells.

### 4.12 Doors and locks

- A **Rogue** with Thieves' picks opens most locks (`P`). A nervous rogue may refuse ("is very nervy
  and doesn't want to break the lock").
- Some doors turn out not to be locked at all.
- Magically locked doors need a key or a spell (Open locks).
- A strong warrior can **break a door down**, at the risk of injury.
- **Gunpowder**, found in the Dwarven mines, blasts through walls and locked doors (section 9.2).

### 4.13 Death

- A character at 0 hit points is **Dead**. The Temple can revive them for a fee, but the revival
  **can fail**: "the body starts to decay!". A body too badly damaged cannot be revived at all.
- If the whole party falls, the game prints "It looks as if this is the end of the story" and
  "Wandering adventurers gather up the remains of your bodies and take them into the next town."

---

## 5. Walkthrough

> **Full spoilers from here.**

**Sources for this route.** The route and its order follow the only complete solution found, the
English walkthrough on mogelpower.de. That source is [Reported]: its directions and step counts were
not re-walked for this guide, and it warns that some item positions are random. The **quoted
in-game text**, the **riddle answers** and the **NPC hints** were read directly from the game's own
data files: the dungeon texts and event scripts in `SYST\`. They are reliable for this DOS build.
Where the walkthrough and the data disagree, the data wins and the disagreement is noted.

### 5.1 The areas

The status panel names eight regions. The number of levels per area comes from the shipped dungeon
files:

| # | Region (as the game names it) | What it is | Levels |
|---|---|---|---|
| 0 | Valley of Faerghail | The overland map: the eastern half around Thyn and the western half around Cyldane | 2 maps |
| 1 | Monastery of Sagacita | The abbey and library in south-west Cyldane | 2 |
| 2 | Sagacita catacombs | Beneath the abbey | 2 |
| 3 | The Mines | **Khazad Maran**, the Dwarven mines under the Dragon's Tail | 7 |
| 4 | The Pyramid | The Elven Pyramid | 4 |
| 5 | The Temple | The Temple of the Dragon Servants, an hour's walk from Thyn | 2 |
| 6 | The Castle | A derelict castle: towers, cellars, crypt | 7 |
| 7 | The Mountain | An inactive volcano. The finale. | 3 |

### 5.2 Key items at a glance

| Item | Where | Used for |
|---|---|---|
| **The Amulet** (of Khazad Maran) | Given by a town guard as you first leave Thyn | Mine door (level 4); the priestess's Healers' staff; the Dwarves' respect |
| **Crystal ball** | Mines, level 1 | `M`: automap |
| **Spade** (rented, 20 gold) | Mines, level 2 | Digging out the **Shaolin's Staff** |
| **Shaolin's Staff** | Mines, level 2 | Bridging the abyss in the volcano |
| **Gunpowder** | Mines, level 3 | Blasting walls and locked doors |
| **Leather pouch** (the "bag") | The old priest at the oracle | Carrying the mask safely |
| **Rope** and **Sarcophagus** | Catacombs, level 2 | The rope gets you out of the catacombs; the sarcophagus is your boat across the lava |
| **Holy water** | Abbey chapel (per the walkthrough) | Putting out the Black Flame in the Pyramid |
| **Keystaff** | Temple of the Dragon Servants, a statue of a rearing dragon | Part of the key to the mountain |
| **Mithril ball** | Temple, level 2 | Catching the vampire in the castle |
| **Elven bow** | The old Elven King, Pyramid | One of the dragon-slaying weapons |
| **Death mask** | The Mask Bearer, Pyramid (picked up with the leather pouch) | The final act |
| **The Emerald** | Castle, fished out of a silver basin with the **Ladle** | Part of the key to the mountain |
| **Hammer of the Gods** (`Gods' hammer`) | Castle basement | The most effective weapon against the dragon |
| **Lump of Adamit** → **Mirrorshield** | Mines, level 6 | Crossing the burning light beam |
| **The Corona** | Mines, level 6 | Part of the key to the mountain |
| **Crystal sword** | Mines, level 7 | A dragon-slaying weapon |
| **Dragon chain / plate / leather** | Pyramid and Mines | "Weapons and armour that bear a very special emblem" |
| **Clay key** | Made in the volcano by the Elementals | The clay door before the dragon |

### 5.3 Thyn to the mines

1. Leave Thyn with your party and take the Amulet from the guard. Siegurd may ask to join ("A large
   warrior asks if he may join you").
2. Head **west** to the mine entrance. Khazad Maran is the direct way through the mountains to
   Cyldane. On **level 1** a hidden corner holds the **Crystal ball**: "A shimmering ball lies hidden
   in a corner." With it, `M` shows an automap of the area around you. It is invaluable in the
   wilderness "tree mazes" too.
3. **Level 2.** Look for a Steel key and gold nuggets. Rent a **spade** ("Rent a spade. For visitors
   to the mines"; 20 gold) and dig out the **Shaolin's Staff**: "Underneath the remains of its
   starved owner you find a strange fighting-staff depicting a dragon's face."
4. **Level 3.** Find the **gunpowder**: "An open sack … contains a black powder that smells like
   sulphur." It blasts through walls and doors here and in later dungeons.
5. Leave through the north-west door (pick the lock or blow it) into the **western** wilderness.
   A second mine entrance lies in the eastern wilderness.

### 5.4 Cyldane, the Elementals and the oracle

6. Go north-west to **Cyldane**. Count Hagror "gives order to the troops to gather", and advises you
   to visit **the library of Sagacita in the south-west** of his county to learn about the Elves.
7. In the maze east of Cyldane, an **old priest** asks to accompany you to the oracle. Make room for
   him and accept. Along the path, four Elementals each ask a riddle:

   | Riddle | Answer |
   |---|---|
   | "The more it gets, the more it eats, and once it has eaten everything it dies…" | **FIRE** |
   | "A father's child, a mother's child, but son of none." | **DAUGHTER** |
   | "I talk without soul, I hear without ears, I talk without mouth, and I'm born in the air." | **ECHO** |
   | "Two little windows, they have no glass…" | **EYES** |

   At the stone circle the oracle speaks: *"Go to him, who submitted to evil and find the face of
   Balaan. Break his imprisoned fire and drown his vision in the dying of life."* This is the whole
   endgame in one sentence.
8. The old priest gives you **a bag** (the Leather pouch) and a warning: *"beware to wear the mask as
   long as it's not in its bag. Before going to the pyramid, go to the cemetery to the south of it
   and remember the name of the last one to die."* Keep the bag.
9. The walkthrough places a **Staff of Age** south of the maze. Elsewhere in the valley you will find:
   - a **sword in a stone**: "He who pulls this sword from the stone will never take seat on
     England's throne". Let your **weakest** character pull; the success message says the sword
     falls out although the puller "is very weak".
   - a **Halfling turned to stone** holding a strange sword. Restored to flesh and blood, he gives
     you the sword, "to help you in fighting the dragon". The walkthrough has a priest carrying the
     **Staff of Life** for this.
   - a **Woodkeeper** who asks if you know how to catch a vampire with a ball of mithril. He hands
     over "a sphere … useful in your cause against the Lord of the castle".
   - an old **high priestess** in a forest clearing who sees your amulet and gives you **a staff**
     (the Healers' staff) to "restore your energy … its power is limited". The walkthrough puts her
     in the south-east of the eastern wilderness. Face north there and use the Amulet.
   - **springs and fountains** that heal or refresh. Some raise an attribute.

### 5.5 The Monastery of Sagacita and its catacombs

10. Enter the abbey from the south. Dark Dwarves have sacked it. **Melian**, a stuttering monk, asks
    you to finish off the remaining Dwarves in exchange for advice. A wounded priest says they have
    gone to plunder the catacombs, and gives a step-count hint: *"Go to the Southernmost corner of
    the Altar, and turn to the South. Make eighteen steps forwards, and you'll be surprised…"*
    - In the south-west a monk offers himself as a guide.
    - The library shelves are signed A–B through W–Z.
    - One half of a torn book lies in a corner. The walkthrough says items appear only in cells 5
      and 7 on the west side.
    - Pick up **Holy water** in the chapel.
    - A note in the dust warns: *"Beware of the twisted riddles asked by Elementals!"*
11. Go down the south-west stairs to level 2. East of the stairs, then north and west, a hole opens in
    the floor ("Would you like to go down?"). Note where you land.
    - **Catacombs level 1:** go to the south-east corner, take the middle of the three west-facing
      cell doors, and go down.
    - **Catacombs level 2:** pick up the **Rope** (in the south-west corner of the large room) and the
      **stone Sarcophagus** (at the end of the east-running hall).
    - The sarcophagus is heavy and valuable. Give it to a spare character, or sell it to the Emporium
      and buy it back before the finale.
    - Climb out at the hole with the rope: "One after another you climb up the rope."
    - The second half of the book is down here. Together the halves tell *The Legend of Faerghail*.
    - A voice tells you to *"Seek in the south of the Dwarven mines. There, you will find what you are
      looking for…"*

### 5.6 Back through the mines; the Temple of the Dragon Servants

12. **Mines, level 4.** A door is guarded by an Elemental with a riddle taken from Schiller's
    *Turandot*: "What is it, that not many like, but directs even the greatest of King's actions… It
    spans the whole Earth and makes life fit…" The answer is **PLOUGH**. Then use the **Amulet** on the
    door.
    - A chained creature, once freed, tells you that *"In order to kill Balaan you will need weapons
      and armour that bear a very special emblem"*. Then the gangway collapses.
    - Dwarven guards demand a greeting ("Are there no greetings unto another, you ignorants!?"). The
      greeting stored with this event in the game's data is **KHAZAD MARAN**.
    - Take the east stairs back out to the eastern wilderness.
13. **The Temple of the Dragon Servants** (enter from the south; the south-east stairs lead to level 2):
    - A **statue of a rearing dragon holding a staff**: take the **Keystaff**.
    - A **Mithril ball** in the south-east room. The in-game scroll from the "Frobozz magic mithril
      ball company" says it "safely and odourlessly catches each vampire if thrown at across short
      distance".
    - Rich rooms around the stairs. The walkthrough reports 500 gold each and a **Staff of Life**,
      plus a **Catchpole's hilt** sword west and south of the dragon statue. The CRPG Addict found
      chests of about 500 gold everywhere.
    - A ragged beggar ("Have pity on a God…") sells hints: a secret door in the south wall of the great
      library leads to the High Priest's rooms, and a southern secret door lets you avoid a guard.
    - A **Fire Elemental** asks *"What lies between myself and my opposite?"*. The answer is **AND**,
      literally the word between "myself" and "my opposite".
    - Then return to Thyn, save, stock up on rations, and sell what you don't need. Saintus (a reader
      of the CRPG Addict) notes that the Golden casket and the oddly named books ("Lord of rinse" and
      others) are sale goods.

### 5.7 The Elven cemetery and the Pyramid

14. North-east of Thyn lies the **Elven cemetery**. The gravestones read Eanor, Endalin, Tomir,
    Finafin and, on **a new stone, Findal**. Findal is "the last one to die".
15. **The Elven Pyramid.** The entrance guard asks about **Findal's family**, which the original manual
    showed as a family tree. A wrong answer brings another question. The names the program accepts:

    | Question | Answer |
    |---|---|
    | Findal's father | **FINDAIL** |
    | Findal's youngest uncle | **SCAGNAR** |
    | Findal's "great parent" (the oldest ancestor) | **AEGANOR** |
    | Findal's great uncle | **TEORLIN** |

    The pairing is the program's own: the guard picks one of the four questions at random and then
    checks your answer against the matching name, in exactly the order of this table (this guide's
    disassembly of `LOF.EXE`). It also agrees with what the CRPG Addict's readers worked out from the
    tree (Scagnar is Findail's only brother). The CRPG Addict's commenters spell the ancestor
    "Alganor"; the program spells it AEGANOR. The check reads only as many letters as the stored
    name has, so type the name in capitals and exactly as shown. A CGW letter quoted there reports
    that in one English Amiga release this guard rejected even correct answers.

    The same check first tests for a fifth word, **HOLLI**, which the guard accepts **whatever he
    asked** — apparently a developer's back door that also answers other riddles in the game
    (section 9.1). Tried in the DOS game: a wrong answer got "That wasn't the right answer", while
    HOLLI was accepted for "Tell me the name of Findal's father!".

16. Inside, the walkthrough's priorities are:
    - **Level 1:** an Elven bathroom makes a quiet place to rest (save first).
    - **Level 2:** an Elven warrior demands *"Say something!"*. Answer **SOMETHING** ("You know it,
      take the key"). That key opens the cell block.
    - In the cells, a **Dwarven prisoner** explains that your amulet is a **forgery**, cast back to
      front from an imprint of the original. He gives you a key and asks after his old companion, a
      Halfling called "Springo". Note that name. Freeing a **lizard warrior** earns you **two maps**.
    - **Levels 2–3:**
      - a library with scrolls (the walkthrough warns: **don't press the button**);
      - a spinning corridor ("turn around when light-headed");
      - a chain of secret doors. The **Fire key** opens the way to the **Water key**, Water to Air,
        and Air to **Earth**. The Earth alcove holds **Dragon armour**, **Dragon chain**, a Holy symbol,
        a Polymorph wand, gold and **Golden caskets**.
    - A whisper warns of a *"once good-willed man [who] had a soft spot for hidden things. Think of
      this at every step in his rooms – it could cost you your life."*
    - **Level 4:** the **Black Flame**. Put it out with **Holy water**: the in-game scroll says that
      water alone only makes "the flames of the dark fires" burn brighter, and holy water breaks the
      bond. The walkthrough's alternative is to blast round it with gunpowder.
    - An Elemental asks: *"Twelve children walk to the fore, and twelve children walk at the rear… there
      were only twelve children. In what formation did the children walk?"* The answer is **CIRCLE**.
    - The **old Elven King** on his throne gives you the **Elven bow**. He tells you that only "gem,
      corona and staff make the key to the mountain", and that you must answer a Dwarven guard's
      riddle to use the amulet ("think about the work of the Dwarves").
    - **The Mask Bearer.** Fight him; he retreats into an alcove in the north wall. His charred remains
      leave a mask that "glows as from an inner fire". **Use the leather pouch** to pick it up ("You
      fold the mask into the leather bag").
    - **Never wear the mask.** The CRPG Addict found that using it turns the wearer into the new Mask
      Bearer. The **Death mask** is for the very end.
    - The walkthrough mentions 3,000 gold on each side of the Mask Bearer's room.
    - Save often in the Pyramid. The walkthrough reports that the game can **lock up** in there.

### 5.8 The derelict castle

17. North and west of the eastern wilderness stands the castle of **Count Covac**, a vampire. Save
    before you go in. The heavy entrance door locks behind you. Important events and hints, in the
    castle's own words:
    - **The talking door.** A carved face asks *"What tries to go up, but stops short, has but one
      foot and cannot walk?"*. The answer stored for this door in the game's data is **STAIRS**. (The
      mogelpower walkthrough gives RULER for a question on this floor. If STAIRS is refused, try that.)
    - **A thirsty skeleton.** Give it something to drink and it tells you about a gangway between the
      towers on the floor above, a secret door in the south, and a stairway in the loft of the
      Soul-hunter.
    - **A chained prisoner who asks for water.** Fill the jug ("Here is a jug of water") and he tells
      you there's a map in his pocket.
    - **A watchdog** blocks a passage. Give it the **Bone** ("The dog is occupied with the bone").
    - **The Emerald** lies at the bottom of a deep silver basin "out of reach without help". The
      **Ladle** reaches it.
    - **A crank-handle** works the hidden mechanism that raises the window shutters in the gallery.
    - **The vampire.** Count Covac plays the organ in a great hall. Throw the **Mithril ball** at him
      ("The sphere sucks, and absorbs the vampire"). You now carry a **Caught vampire**. The walkthrough
      uses it later on level 5 to get past an alcove.
    - **Idrielle.** *"Examine Idrielle's room, it's the key to the Hammer of the Gods and to darkness."*
      Her tomb is in the basement ("the immortal remains of Idrielle, the woman of my heart").
    - **A piece of paper.** It philosophises about evil and ends with *"Good lies to the left of the Lord
      of the castle."*
    - **Two ghosts** argue about "left and middle". One of them is lying.
    - **The Hammer of the Gods.** It is in the basement's south-east, behind floors that keep spinning
      you round. Three buttons are labelled "I double all angles", "Press me and save your feet" and
      "Press me and you lose all your worries" ("Click. You are sorry about your decision…"). The
      walkthrough: switch off the north and west switches of the cross, then go straight north
      between the two central columns. You can leave the castle without the Hammer, but **come back
      for it before the final battle**.
    - **Level 5** is trap-heavy. Regular doors lock behind you and secret doors move. A **Gain level**
      potion lies in the sub-basement (walkthrough). There is a healing fountain in the basement's
      south-west corner.
    - **The way out.** You need the **Door key** (from beyond Idrielle's room) or the large rusted key
      from the cells. The entrance portal "seems to be barred forever" otherwise.

### 5.9 The deep mines

18. Back in Thyn, **buy back the Sarcophagus** if you sold it, and buy at least **350 rations**. Enter
    the **southernmost** mine entrance. The walkthrough takes you down to **level 5** this way.
    - **Level 5:** two gold rooms (about 13,000 gold each) reached with gunpowder.
    - A **spring you can dive through**: put off all equipment first, without dropping it. On the far
      side lies the **Ring of Power**.
    - The prayer-stone motto here: "Thrice is delightful, but four times is devilish."
19. **Level 6.**
    - A **Dwarven blacksmith** waits for an answer. The answer is **SPINGO** ("The blacksmith makes
      way"). The data spells the name SPINGO, although the prisoner in the Pyramid called him
      "Springo". He gives you the **Stone key**.
    - Find the **Lump of Adamit**. Another old blacksmith "makes a mirror-shield out of the clump".
    - Carry the **Mirrorshield** into the burning light beam: "The lightbeam is reflected by your
      shield", where without it "a hot, sharp beam of light burns your skin and armour". Behind it lies
      **the Corona**.
    - **Save and rest here.** The walkthrough reports that you **cannot save on level 7**.
20. **Level 7: the maze.** This is the hazard the manual's printed **amulet map** (the copy protection)
    was for: *"never leave the way shown, because the slightest fault of foot from the path would end
    in destruction"*. The walkthrough gives two routes:
    - an "adventurous" exact move string of about 90 steps. Deviations are fatal. Follow it from the
      mogelpower page, which is too long to reproduce here.
    - a "cautious" one that uses gunpowder and the Smith's **Crystal ball** spell to reveal a detached
      area with the stairs.

    The prizes are:
    - the **Crystal sword**, "reflected … like a glittering diamond" in your torchlight;
    - more **Dragon armour**;
    - a **Staff of sun** (approach it from the east or north);
    - a **Staff of death**;
    - **Elven chain**;
    - gold nuggets.

### 5.10 The inactive volcano (the Mountain)

21. A long tunnel leads south to the south-east of the western wilderness: the volcano, a healing
    spring and (per the walkthrough) the **Stone sword**.

    > **Check before you go on.** The walkthrough is blunt: **without the dragon weapons you can't
    > win.** Have the Hammer of the Gods, the Crystal sword, the Elven bow and the Dragon armour
    > before you enter.
22. **The key to the mountain.**
    - One character holds the **Emerald**, the **Corona** and the **Keystaff**. Use them to combine
      them into one.
    - A disembodied voice in the Pyramid warned that *"The mountain will only open after the night."*
      Wait at the entrance for sunrise.
    - Fit the staff into the cut-out in front of the stone door. *"A beam of light from the morning
      sun strikes the jewel and hits the small metal ring in the stone door."*
23. **Volcano level 1.** Rations, gold and weapons in the central-west rooms.
24. **Volcano level 2** is four sections, one per Element.
    - **Earth.** A **Keeper of Earth** asks *"Which flower blooms only in the cold and is of immense
      complexity?"*. The answer is **ICEFLOWER**, and he gives you **dry clay**.
    - **Water.** A **Water Elemental** gives you "a handful of water", and "the dry clay becomes
      malleable".
    - **Air.** An **Air Elemental** waits for something. Show it the clay and "the guardian makes a
      key". The walkthrough's fallback if you can't find the right Elemental: blast the west wall of
      the north-west corner, go 15 steps west, then south and west to the stairs.
    - **Fire.** A **Fire Elemental** "burns the key with his breath". You now have a hard clay key.

    An ancient hermit you disturb mid-meditation curses you "to search the endless sea of lava". A
    small creature sells a secret for 300–350 gold.
25. **Volcano level 3.**
    - An abyss you cannot cross. "A staff might just fit into the recess at the edge." Use the
      **Shaolin's Staff**: "The staff grows longer and longer … you pull yourselves along it, over the
      abyss."
    - A **sea of lava**. Climb into the **Sarcophagus** ("The group gets into the sarcophagus") and
      float across.
    - A **solid clay door**. Use the clay key ("The door turns to dust").
    - **Equip all the dragon weapons and armour now.**
26. **The dragon.** "A dragon has been welded to the ground in the middle of the room."
    - The walkthrough reports two fire breaths of about **96 damage each**. Characters with fewer hit
      points than that die. That is why the walkthrough wants two healers with 200+ hit points and the
      Healers' staff ready to revive.
    - It also reports that spells don't work in the dragon's room. Attack with everything; the
      **Hammer of the Gods** is the best weapon.
27. **The end.** *"Here lies the body of the great red dragon, steaming deep red blood flows like magma
    out of its wounds."* **Use the Death mask**: *"You throw the mask into the red dragon's boiling
    blood."* This fulfils the oracle ("break his imprisoned fire and drown his vision in the dying of
    life"). After the final
    message, the program appears to store your party in the tavern roster and return to DOS. That
    is read from the program code; it was not seen in play.

---

## 6. Maps

**No maps are embedded for this game.** The ten area maps in the generated HTML cluebook were checked
and rejected:

- They are hand-typed placeholder layouts with no stated source.
- Their area names (a swamp, goblin caves, a wizard's tower, a crypt) don't exist in Legend of
  Faerghail.
- Several of them reuse the same maze.
- Their 20 × 20 grids don't match the game, whose dungeon levels are 36 × 36 squares
  (1,296 locations per level in the program).

No map decoded from the game's own files was available when this guide was written.

What to use instead:

- **The Crystal ball** (Mines level 1) and `M` give a short-range automap. **Magic map** (Illusionist)
  and **Crystal ball** (Smith) map a whole level.
- **The original manual's printed maps.** The amulet map on the back cover gives the deadly route in
  the deep mines, and numbered maps inside match the maps you find in the game: "This map is nearly
  the same as the map in Nr. *n* in the handbook".
- **Graph paper.** Remember that walls directly to your left and right are not drawn. Turn to check
  them.
- Per Olaf Barthel (quoted by the CRPG Addict), the **automap resets** when you re-enter a level on
  the Amiga.

The level counts per area are in section 5.1.

---

## 7. Reference

### 7.1 Health states

`Good`, `Mad`, `Ill`, `Poisoned`, `Blind`, `Stunned`, `Stoned`, `Dead`. Treat them with the matching
cure spell, a potion or the Temple. A werewolf curse is lifted by **Remove curse**.

### 7.2 Spell lists

Names are as the DOS program shows them, with the manual's name in brackets where it differs. **Per
day** is the manual's maximum number of casts per day. The manual's values match the DOS sheet where
checked (Burning hands 8, the Healer example page). **Target:** 1 = one enemy, G = one enemy group,
All = all enemies, C = one companion, P = the whole party, — = no target.

#### Magician

| # | Spell | Per day | Target | Effect |
|---|---|---|---|---|
| 1 | Burning hands | 8 | 1 | A flaming hand; light damage |
| 2 | Light (Bringer of Light) | 4 | — | Torch-length light |
| 3 | Magic arrow | 7 | 1 | An anti-matter arrow that cannot miss; scales with the caster |
| 4 | Shield I | 5 | P | Better armour class, protection from magic |
| 5 | Word of sleep | 6 | G | Puts a group to sleep |
| 6 | Schocking grasp | 6 | 1 | Touch attack; caster must be close |
| 7 | Permanent light | 2 | — | Makes an object glow like a torch, forever |
| 8 | Fireworks | 5 | G | Small blasts that injure and blind |
| 9 | Magic net | 6 | 1 | Hampers one foe |
| 10 | Word of weakening | 8 | All | Weakens enemy attacks |
| 11 | Lightning bolt | 5 | 1 | Lightning strike |
| 12 | Invisibility | 4 | C | Nearly invisible |
| 13 | Fireball | 5 | G | Heavy fire damage to a group |
| 14 | Ray of fire | 5 | All | Aimed bolt of heat |
| 15 | Fading | 6 | P | Blurs the party; harder to target |
| 16 | Haste | 5 | P | Double speed (and, says the manual, double ageing) |
| 17 | Paralyze | 5 | All | Longer-lasting than sleep |
| 18 | Shield II | 4 | P | Stronger Shield I |
| 19 | Slow | 5 | G | Slows a group |
| 20 | Blizzard | 5 | G | Cold damage plus attack and defence penalty |
| 21 | Flame shield | 4 | P | Fire shield; deters intelligent foes |
| 22 | Word of fear | 4 | All | Enemies flee |
| 23 | Word of altering | 4 | G | Transforms creatures. Can backfire. |
| 24 | Word of confusion | 4 | G | Enemies attack each other |
| 25 | Summon elemental | 1 | — | An Elemental fights for you |
| 26 | Icy ray | 3 | 1 | Cold ray that also slows |
| 27 | Petrify (Petily) | 3 | 1 | Turns to stone |
| 28 | Death cloud | 3 | All | Poison cloud |
| 29 | Disintegrate | 3 | 1 | Destroys the target |
| 30 | Word of death | 2 | All | Kills |
| 31 | Mind shock | 3 | All | Usually fatal; the dim-witted survive |
| 32 | Magic shield | 3 | P | Slows missiles |

#### Illusionist

| # | Spell | Per day | Target | Effect |
|---|---|---|---|---|
| 33 | Acid ray I (Acid Ray) | 8 | 1 | Acid jet |
| 34 | Colour rays | 7 | 1 | Damage and/or blinding |
| 35 | Haste | 6 | P | Double speed |
| 36 | Magic lantern | 8 | — | A flame that cannot be blown out |
| 37 | Mud | 5 | All | Enemies bog down |
| 38 | Phantom armour | 6 | P | Phantom plate armour |
| 39 | **Magic map** | 4 | — | Maps the area |
| 40 | **Open locks** | 3 | — | Opens nearly any lock |
| 41 | Blind | 4 | G | Blinds a group |
| 42 | Smoke cloud | 5 | All | Blinding, choking smoke |
| 43 | **Disarm traps** | 3 | — | Disarms a detected trap |
| 44 | Farsightedness | 5 | — | Warns of an attack in advance |
| 45 | Lightning bolt (Lightning) | 5 | 1 | Lightning |
| 46 | Invisibility | 4 | P | Invisible party |
| 47 | Acid ray II (Ray II) | 4 | 1 | Stronger acid ray |
| 48 | Entanglement | 4 | G | Binds a group |
| 49 | Polymorph | 4 | G | Transforms; dragons immune |
| 50 | Surprise | 6 | All | Confuses or disables |
| 51 | Phantom shield | 4 | P | Weaker Magic shield; no magic protection |
| 52 | Flame fist | 4 | 1 | Fiery punch |
| 53 | Heart attack | 4 | 1 | Usually fatal |
| 54 | Slow down | 4 | All | You get two attacks per round on them |
| 55 | Rainbow hues (Rainbow trues) | 3 | G | Random lethal colours |
| 56 | Phantom | 1 | P | A decoy draws all attacks |
| 57 | Sunlight | 3 | G | Burns and blinds; drives off undead |
| 58 | Phantom prison | 3 | G | A protective cage. Its occupants can't act freely. |

#### Druid

| # | Spell | Per day | Target | Effect |
|---|---|---|---|---|
| 59 | Glow | 10 | 1 | Outlines a foe; easier to hit |
| 60 | Enchant weapon | 8 | C | Sharpens a companion's weapon |
| 61 | Animal friendship | 8 | All | Wild animals become friendly |
| 62 | Firetrap | 6 | 1 | Fire burst |
| 63 | Healing I | 6 | C | Light healing |
| 64 | Friendship | 6 | 1 | Befriends a humanoid |
| 65 | Wooden skin | 5 | C | Bark skin plus fast healing |
| 66 | Disarm traps (Remove traps) | 4 | — | Removes a trap |
| 67 | Flicker | 5 | P | Hard to focus on, but you deal less damage |
| 68 | Summon insects | 5 | All | Stinging swarm |
| 69 | Thunderbolt I | 4 | 1 | Nature damage |
| 70 | Thunderbolt II | 4 | All | More of the same |
| 71 | Summon Woodkeeper | 1 | — | A Woodkeeper fights for you |
| 72 | Hailstorm | 4 | All | Hail damage |
| 73 | Cyclone | 4 | All | Heavy damage |
| 74 | Healing II | 5 | C | Stronger healing |
| 75 | Summon elemental | 1 | — | As the Magician's |
| 76 | Fiery aerolite | 4 | G | Meteor storm |
| 77 | Imbecility | 5 | All | Brains "the size of a pea" |
| 78 | Sand storm | 3 | G | Blinds and weakens defence |
| 79 | Death ray | 3 | 1 | Lethal but hard to aim |

#### Priest

| # | Spell | Per day | Target | Effect |
|---|---|---|---|---|
| 80 | Healing I | 10 | C | Light wounds, minor illness |
| 81 | Light | 8 | — | Light |
| 82 | Fear evil | 8 | — | Aura against evil creatures |
| 83 | Blessing | 7 | P | The party hits harder |
| 84 | Fear undead (Fear) | 8 | All | Undead flee |
| 85 | Mental hammer | 6 | 1 | Mind blow |
| 86 | Singing | 6 | P | Lowers enemy morale |
| 87 | Bind persons | 6 | G | Restricts movement |
| 88 | Silence | 10 | All | Stops enemy spellcasting |
| 89 | Relieve poison | 8 | C | Cures light poison, eases heavy |
| 90 | Prayer | 5 | C | Divine help (or divine displeasure) |
| 91 | Remove curse | 1 | C | Lifts curses, including lycanthropy |
| 92 | Healing II | 5 | C | Heavier wounds |
| 93 | Flame punch | 5 | G | Fiery blows |
| 94 | Insect swarm | 4 | All | Hornet swarm |
| 95 | Annihilate evil | 4 | 1 | Destroys an evil being |
| 96 | Blade wall | 4 | 1 | Wall of knives |
| 97 | Summon warrior | 1 | — | A strong ally of your alignment |
| 98 | Earthquake | 3 | All | Swallows the enemy. Risky to the caster. |
| 99 | Protection | 3 | P | Physical protection |

#### Healer

| # | Spell | Per day | Target | Effect |
|---|---|---|---|---|
| 100 | Cure light wounds | 10 | C | = Healing I |
| 101 | Singing | 6 | P | Raises the party's morale, lowers the enemy's |
| 102 | Shield | 6 | C | As the Magician's shield |
| 103 | Stun | 7 | G | Cripples fighting power |
| 104 | Cure serious wounds | 6 | C | = Healing II |
| 105 | Light | 10 | — | Light |
| 106 | Blessing | 6 | P | As Priest |
| 107 | Cure blindness | 1 | C | Cures blindness |
| 108 | Healing III | 4 | C | Heals the heaviest wounds and lethal illness |
| 109 | Cure poison | 1 | C | Nearly all poisons |
| 110 | Refresh | 3 | C | Fully rested, full constitution |
| 111 | Cure illness | 1 | C | Cures sickness |
| 112 | Shelter | 3 | P | Breathing space in combat |
| 113 | Threaten | 4 | All | Like Word of fear |
| 114 | Dispell undead | 5 | All | Against undead |
| 115 | Remove curse | 2 | C | Lifts curses |
| 116 | Restoration | 1 | P | Heals all wounds and sickness; leaves the healer exhausted |
| 117 | Magic cage | 1 | C | Ultimate defence, even against magic |

#### Smith

| # | Spell | Per day | Target | Effect |
|---|---|---|---|---|
| 118 | Disrupt | 4 | All | A din that disrupts enemy casters |
| 119 | Dismay | 4 | G | Panics a group |
| 120 | Enchant weapon | 3 | C | Magic-seeming weapon |
| 121 | Enchant armour | 3 | C | The same for armour |
| 122 | **Crystal ball** | 2 | — | Maps a whole level |
| 123 | Quake | 3 | G | Hammer-quake |
| 124 | Paralyze | 3 | G | Paralysing vibrations |
| 125 | Vibration | 2 | All | Stronger, longer paralysis |
| 126 | Iron sparks | 2 | G | Shower of burning sparks |
| 127 | Titan's fist | 1 | — | Demolishes walls and stone structures |

Paladins (from Rnk 4) draw on clerical magic, and Scouts cast from Rnk 6.

**Not learnable.** The table continues with fourteen effects that monsters and events use. Their
names were left in German in this English build:

| # | Name | Meaning |
|---|---|---|
| 128 | Rang erniedrigen | lower rank |
| 129–130 | Regeneration I–II | regeneration |
| 131 | Drachenatem I | dragon breath |
| 132 | Rang erhöhen | raise rank |
| 133 | Altern | ageing |
| 134 | Lähmen | paralyse |
| 135 | Wiedererwecken | resurrect |
| 136 | Sofortiger Tod | instant death |
| 137 | Vernichten | annihilate |
| 138 | Berzerker | berserker |
| 139 | Flammenfaust | flame fist |
| 140 | Attribut erhöhen | raise attribute |
| 141 | Drachenatem II | dragon breath II |

### 7.3 Items

All 185 items, numbered as in the game's own item table. **Value** is the price field stored in that
table. It matches the shop for the items checked (Leather armour 150, Small shield 50), but the
Emporium's real asking and buying prices move with haggling and condition. Use it as a relative
guide. Some quest items carry token or odd values.

#### Weapons and ammunition

| # | Item | Value | | # | Item | Value |
|---|---|---|---|---|---|---|
| 1 | Club | 100 | | 14 | Broadsword | 80 |
| 2 | War scythe | 70 | | 15 | Bardiche | 120 |
| 3 | Hand axe | 50 | | 16 | Bastard sword | 120 |
| 4 | Footman's flail | 80 | | 17 | Two handed swrd | 456 |
| 5 | Footman's mace | 80 | | 18 | Sling | 5 |
| 6 | Trident | 40 | | 19 | Bullets | 2 |
| 7 | Quarterstaff | 50 | | 20 | Short bow | 60 |
| 8 | Warhammer | 60 | | 21 | Short arrows | 10 |
| 9 | Morningstar | 60 | | 22 | Long bow | 120 |
| 10 | Battle axe | 80 | | 23 | Long arrows | 4 |
| 11 | Battle flail | 110 | | 24 | Crossbow | 100 |
| 12 | Rapier | 30 | | 25 | Bolts | 10 |
| 13 | Short sword | 50 | | 45 | Barbarian axe | 476 |

#### Armour and shields

| # | Item | Value | | # | Item | Value |
|---|---|---|---|---|---|---|
| 26 | Robe | 80 | | 33 | Full plate | 650 |
| 27 | Leather armour | 150 | | 34 | Small shield | 50 |
| 28 | Studded leather | 200 | | 35 | Large shield | 90 |
| 29 | Scale mail | 400 | | 51 | Elven chain | 150 |
| 30 | Chain mail | 300 | | 104 | Dragon chain | 300 |
| 31 | Ring mail | 350 | | 105 | Dragon plate | 400 |
| 32 | Plate mail | 450 | | 106 | Dragon leather | 80 |

#### Magic and named weapons, armour and gear

| # | Item | Value | | # | Item | Value |
|---|---|---|---|---|---|---|
| 73 | Lightbringer | 65 | | 115 | Small shield+ | 40 |
| 75 | Blade of power | 65 | | 116 | Broadsword+2 | 80 |
| 77 | Catchpoles hilt | 65 | | 118 | Large shield+ | 105 |
| 83 | Inquisitor | 65 | | 121 | Broadsword+ | 80 |
| 84 | Stonesword | 250 | | 122 | Broadsword+2 | 80 |
| 85 | Crystal sword | 120 | | 123 | Long arrows+2 | 5 |
| 86 | Gods' hammer | 100 | | 128 | Quarterstaff+ | 40 |
| 87 | Elven bow | 80 | | 131 | Full plate | 600 |
| 88 | David's sling | 1 | | 150 | Mirrorshield | 75 |
| 103 | Shaolin's Staff | 40 | | 171 | Golden sword | 80 |
| 90 | Elven cloak | 40 | | 157 | Sacred dagger | 20 |

#### Tools, light and supplies

| # | Item | Value | | # | Item | Value |
|---|---|---|---|---|---|---|
| 36 | Tinderbox | 4 | | 43 | Anvil | 240 |
| 37 | Torch | 40 | | 44 | Sledge-hammer | 80 |
| 38 | Flask of oil | 10 | | 112 | Spade | 75 |
| 39 | Lantern | 8 | | 113 | Gunpowder | 10 |
| 40 | Spellbook | 60 | | 117 | Rope | 5 |
| 41 | Holy symbol | 10 | | 134 | 12 Rations | 60 |
| 42 | Thieves' picks | 2 | | 89 | Crystal ball | 20 |

#### Potions, scrolls, rings, staffs and wands

| # | Item | Value | | # | Item | Value |
|---|---|---|---|---|---|---|
| 46 | Holy water | 5 | | 64 | Striking staff | 5 |
| 47 | Healing potion | 4 | | 65 | Polymorph wand | 5 |
| 48 | Poison I | 6 | | 66 | Scroll of power | 3 |
| 49 | Antidote I | 25 | | 67 | Healing III | 6 |
| 50 | Shield ring | 1 | | 68 | Ring of power | 2 |
| 52 | Healing II | 6 | | 69 | Healers' staff | 5 |
| 53 | Poison II | 6 | | 70 | Rod of fear | 5 |
| 54 | Antidote II | 25 | | 71 | Gain level | 8 |
| 55 | Protecting ring | 1 | | 72 | Drain level | 6 |
| 56 | Strength potion | 6 | | 74 | Staff of sun | 5 |
| 57 | Heroes' drink | 6 | | 76 | Blizz. sceptre | 5 |
| 58 | Potion of Kybol | 8 | | 78 | Staff of age | 5 |
| 59 | Potion of haste | 10 | | 79 | Staff of death | 5 |
| 60 | Enchant weapon | 3 | | 80 | Ring of shelter | 1 |
| 61 | Friendship ring | 2 | | 81 | Antimagic ring | 2 |
| 62 | Enchant armour | 3 | | 82 | Staff of life | 5 |
| 63 | Ring of Kybol | 2 | | 119 | Magic protect. | 3 |
| 91 | Drum of fear | 40 | | 126 | Protection | 3 |
| 124 | Talisman | 5 | | 129 | Staff of light | 5 |
| 127 | Gnokem Whisky | 6 | | 163 | True scroll | 3 |

Two potions to treat with care: **Poison I/II** are poisons, not cures, and **Drain level** does what
it says. Unidentified potions and scrolls show as "Unknown potion" and "Unknown scroll". The
walkthroughs identify them by offering them for sale at the Emporium, which names the item. The
CRPG Addict, on the Amiga, found that this didn't rename them.

#### Quest items, keys, maps and treasures

| # | Item | Value | | # | Item | Value |
|---|---|---|---|---|---|---|
| 92 | 1st Bookhalf | 12 | | 149 | Stonekey | 4 |
| 93 | 2nd Bookhalf | 12 | | 151 | Steelkey | 4 |
| 94 | The Emerald | 5 | | 152 | Copperkey | 4 |
| 95 | The Corona | 2 | | 154 | Iron key | 4 |
| 96 | The Keystaff | 15 | | 155 | Ring key | 4 |
| 97 | Papyrus scroll | 3 | | 156 | Ruby key | 4 |
| 98 | Mithril ball | 6 | | 158–162 | Keys of fire / water / air / earth / light | 4 |
| 99 | Death mask | 12 | | 164 | Glassy key | 4 |
| 100 | Sarcophagus | 3000 | | 165 | Bone key | 4 |
| 101 | Pergament | 3 | | 166 | Dry clay | 4 |
| 102 | Scroll | 3 | | 167 | Some water | 4 |
| 114 | Leather pouch | 0 | | 168 | Lump of clay | 8 |
| 120 | The Amulet | 0 | | 169–170 | Dry clay key / Wet clay key | 4 |
| 125 | Crystal wedge | 5 | | 172 | Golden figurine | 5 |
| 130 | Document | 3 | | 173 | Diadem | 5 |
| 132 | Bucket of sand | 0 | | 174 | Crank-handle | 5 |
| 133 | Golden key | 4 | | 175 | Seal ring | 2 |
| 137 | Golden casket | 200 | | 176 | Bird's nest | 1 |
| 138 | Chest | 350 | | 177 | Ladle | 3 |
| 139 | Nugget | 10 | | 178 | Caught vampire | 602 |
| 140 | Big Nugget | 70 | | 179 | Tin key | 2 |
| 141, 148 | Lump of Adamit | 55 / 30 | | 180 | Water jug | 15 |
| 142–147 | Blue / Small / Strange map, Map scrap, Old / Boring map | 3 | | 181 | Bone | 1 |
| 153 | Coal sack | 150 | | 182 | Door key | 1 |
| 107–111, 135–136 | Books: Book of herbs, Book of stars, Crafts, Lord of rinse, Orthografy, Count Dracula, The capital | 30–70 | | 183 | Ugly map | 3 |
| 184 | The Ring | 7 | | 185 | The Staff | 22 |

### 7.4 The legendary weapons (in-game lore)

A scroll found in the valley, *Weaponry, Part XV: Magical weapons and armour*, describes the great
weapons. Its entries, in the game's words, condensed:

| Weapon | Lore |
|---|---|
| **David's sling** | Accelerates any missile so fast that no armour stops it |
| **The Elvenbow** | Lets even the clumsiest archer hit with high accuracy |
| **The Hammer of the Gods** | Forged by the gods to break the demons. The god-father threw it round the world and lost it. |
| **The Hilt of power** | Transfers the energy an opponent loses to its wielder |
| **The Executioner's blade** | Kept magically sharp: "a falling feather would be cut in two". A beggar in the Temple mumbles about it. |
| **The Inquisitor** | Can kill an evil opponent with one sweep |
| **The Crystal sword** | Glass-like, but cuts granite. No armour withstands it. |
| **The Lightbringer** | Lets a warrior react at least twice as fast as his opponent |
| **The Shaolin staff** | Burned ironwood. Guides its owner safely through difficult terrain. |
| **The Sword of Stone** | Holds the power of Earth. It destroys either its opponent or its owner. |

A party member's dream foretells "a sword embedded in transparent stone" with a dragon's-head hilt,
a bow and a battle-axe bearing the same dragon motif.

### 7.5 Monsters by area

Read from each area's encounter file:

| Area | Monsters |
|---|---|
| **Valley** (wilderness) | Apes, Ants, Buffalo, Grizzlys, Black bears, Cougars, Rats, Deer, Rattlesnakes, Wolves, Thieves, Bandits, Mercenaries, Tradesmen, Warriors, Orcs, Elven soldiers and officers, Ogres, Dwarves, Woodkeeper, Trolls, Goblins, Giant spiders, Bats |
| **Monastery** | Mercenaries, Magicians, Priests, Goblins, Thieves, Warriors, Bastards, Dwarves (the Dark Dwarves), Giant spiders, Catchpoles |
| **Catacombs** | Mercenaries, Orcs, Bastards, Dwarves, Goblins, Slimes, Gargoyles, Skeletons, Zombies, Spectres, Rats, Poison spiders, Rattlesnakes, Catchpoles |
| **Mines** | Thieves, Magicians, Orcs, Dwarves, Goblins, Giant spiders, Rats, Mercenaries, Catchpoles, Ogres, Bastards, Bats, Bandits, Priests, **Arag Dai**, Poison spiders, Jellies, Executioners, Giant ogres, Trolls, Ghouls, Black deaths, **Moguls**, Skryt-lizards, Minotaurs, Dragonettes, Tomb Guardians |
| **Pyramid** | Bandits, Mercenaries, Tradesmen, Elven officers, soldiers and magicians, Dwarves, Catchpoles, Lizard men and warriors, Gladiators, Arag Dai, Ghouls, Cougars, Dragonettes |
| **Temple** | Lizard priests, Lizard warriors, Priests, Magicians, Illusionists, Mercenaries, Orcs, Goblins, Creeping spies, Ogres, Skryt-lizards, Giants, High priests, Executioners |
| **Castle** | Skeletons, Zombies, Ghouls, Shadows, Magicians, Catchpoles, Creeping spies, Bats, Slime molds, Gargoyles, Rats, Spectres, Arag Dai, Executioners, Black deaths, Poison spiders, **Werewolves**, Giant spiders, Minotaurs, Giant ogres, Phantoms, Foggy horrors, Tomb Guardians, Bloodhunters, Soul seekers |
| **Mountain** | Foggy horrors, Gargoyles, Rattlesnakes, Trolls, Minotaurs, Earthgolems, Bastards, Mercenaries, Slime molds, Earth / Air / Water / Fire elementals, Bats, Magma beings, Dragonettes |

**Special characters:** Siegurd, Eljot, Ihl Kazar, the Mask Bearer, the Dragon, the Elemental
guardians, an Angel, the Woodkeeper, the Phantomfighter and the Werewolf.

The manual's tavern tales describe the **Moguls** (ancestors of Orcs and lesser demons), the **Arag
Dai** (a crafty Orc-ish race from the Lands of the Black Ice) and the **Skryt** dragons, which can
swallow horse and rider.

### 7.6 Traps

| Trap | What happens |
|---|---|
| Knee trap | A character sinks up to the knees |
| Arrow trap | Small arrows from the walls |
| Stone trap | Boulders from the ceiling |
| Gas trap | Green gas; coughing |
| Small / Middle-sized bomb trap | An explosion knocks you down |
| Pit trap | You fall into the abyss, unconscious |
| Flame | A flame singes a character |
| Deadly variants | Spear pit, cave-in ("buried alive"), acid gas, crushing logs, rising spears, acid drip, lava hole |

### 7.7 Languages and who starts with them

| Language | Starts with |
|---|---|
| Common | Everyone |
| Orc | Half-Orcs |
| Dwarven | Dwarves |
| Animal | Siegurd (an NPC) |
| Lizard, Elven, Dark, Magic | Learn them at the House of Trades |

### 7.8 Town services checklist

| Need | Where |
|---|---|
| Buy, sell, repair (non-magic), identify by offering for sale | Emporium |
| Level up, raise attributes, learn spells and languages | House of Trades |
| Heal wounds or illness, revive the dead | Temple |
| Rest, refill rations, recruit, dismiss, pick-pocket, load a game | Inn |
| Store gold (with a small risk) | Bank |

### 7.9 Riddle answers (spoilers)

These are read from the game's own data. **HOLLI** should also be accepted in place of any of them
(section 9.1; it worked on the two riddles tried).

| Where | Question (short) | Answer |
|---|---|---|
| Elementals on the way to the oracle (Cyldane) | "The more it gets, the more it eats…" | **FIRE** |
| ″ | "A father's child, a mother's child, but son of none" | **DAUGHTER** |
| ″ | "I talk without soul, I hear without ears…" | **ECHO** |
| ″ | "Two little windows, they have no glass…" | **EYES** |
| Mines, level 4 (Elemental at the door) | "What is it, that not many like, but directs even the greatest of King's actions…" | **PLOUGH** |
| Mines (Dwarven guard) | "Are there no greetings unto another?" | **KHAZAD MARAN** (stored with the event; untested) |
| Temple of the Dragon Servants (Fire Elemental) | "What lies between myself and my opposite?" | **AND** |
| Elven Pyramid entrance (family tree) | Findal's father / youngest uncle / great parent / great uncle | **FINDAIL / SCAGNAR / AEGANOR / TEORLIN** (pairing confirmed in the program); **HOLLI** answers any of the four |
| Pyramid, cell block (Elven warrior) | "Say something!" | **SOMETHING** |
| Pyramid (Elemental) | "Twelve children walk to the fore…" | **CIRCLE** |
| Castle (talking door) | "What tries to go up, but stops short, has but one foot…" | **STAIRS** (mogelpower gives RULER) |
| Mines, level 6 (Dwarven blacksmith) | (the Halfling's name) | **SPINGO** |
| Volcano, level 2 (Keeper of Earth) | "Which flower blooms only in the cold…" | **ICEFLOWER** |

---

## 8. Tips & strategy

**Party and progression**

- **Roll more characters than you need.** The mogelpower walkthrough suggests creating about twelve
  and keeping the best five or six.
- **Invest in the healers first.** The walkthrough's endgame needs Priests and Healers with **200+
  hit points** to survive the dragon's breath. Raise them to high Rnk early.
- **Teach languages to everyone you can afford.** Each lesson can raise **Concentration**, which
  improves spells and future learning. Orc and Elven pay off soonest.
- **Spend gold on training, not on marginal gear.** Gear turns up in dungeons; levels only come from
  the House of Trades.

**In the field**

- **Keep casters in the Retreat rank** and the wounded in Defence. Use Kill only for front-liners
  with good armour.
- **Talk before you fight.** Let your best negotiator speak when you share a language. `(W)ithdraw at
  once` costs nothing.
- **Plan each day around the sunset curfew.** Reach a town or tavern before the gates close.
- **Rest outdoors with a watchman** to recover Spirits as well as hit points. Make sure everyone has
  rations first.
- **Carry spare light** (tinderbox plus oil or torches) and spare rations into every dungeon.
- **Bring a Smith with anvil, hammer and rations**, or keep coming back to the Emporium. Worn weapons
  break mid-fight.
- **Strip armour before diving through flooded passages**: put it off, don't drop it.

**Items and quests**

- **Never use the Death mask on a character.** Carry it in the leather pouch and use it only on the
  dragon's blood.
- **Hold on to:** the Amulet, the Shaolin's Staff, the Sarcophagus, the Rope, the Mithril ball, the
  Keystaff, the Emerald, the Corona, the Leather pouch, Holy water and Gunpowder.
- **Collect the dragon weapons and armour before the volcano:** the Hammer of the Gods, the Crystal
  sword, the Elven bow and Dragon chain or plate.
- **Buy secrets when you're stuck.** The information sellers' hints are genuine (section 5).

**Common mistakes**

- Walking into walls at full emulator speed.
- Camping outdoors at night near Thyn.
- Trusting the bank with everything.
- Pick-pocketing with a character you can't afford to lose to the magistrate.

---

## 9. Cheats & exploits (no trainer needed)

Tags: **[Verified]** means confirmed by two independent sources, or by this repo's own analysis of the
DOS program and its data files. **[Reported]** means one source only. Several reports come from the
Amiga version and are marked as such. Behaviour differs between versions.

### 9.1 Built-in cheat codes, debug modes and launch switches

**The developers' debug keys.** **[Verified]** (repo binary evidence; `H`, `K`, `R`, `N`, `E`, `O` and
`A` were also pressed in the DOS game under DOSBox).

The repo's reverse-engineering notes record that the game's debug-menu strings are still inside
`LOF.EXE`: "Debugmode activ!", "Enter room-number?", "Enter dungeon-number?" and others. For this
guide the program code around them was traced.

The debug keys are **live in the shipped DOS program and need no patching.** They work only while
you are exploring (wilderness or dungeon, not in town menus), and only while **both Scroll Lock and
Insert are switched on**. The program checks the keyboard's toggle states, not keys held down. In
DOSBox:

1. Press **Scroll Lock** once.
2. Press the grey **Insert** key once. Insert is also a movement key in this game, so expect one
   movement action as you press it.

While both toggles are on, these letters run debug commands. **Tried** marks what was seen in a
running game; the rest is what the code does.

| Key | What the program does | Tried |
|---|---|---|
| `H` | Heals the whole party to full hit points, sets everyone's state to Good, restores magic points and every spell's daily uses, and **adds 25,000 experience to each character** | Yes. It even revived a dead character, and it prints the new totals |
| `O` | "Enter object-number?": accepts 0–185 and offers that item (numbered as in section 7.3) as if you had found it | Question appears; the item itself was not checked |
| `N` | "Enter dungeon-number?" (0–7, the region numbers in section 5.1), then "Enter level-number?": warps the party there | Yes. Dungeon 1, level 1 is the Monastery of Sagacita |
| `R` | Shows "Akt. room: *n*" (your current location number), then "Enter room-number?" (up to 1,295): moves the party to that square on the current level. Entering 0 cancels. | Yes |
| `E` | "Enter special-number?": lists the room numbers on this level that hold that event, or "No more specials found in this level." | Yes |
| `T` | "Enter text-number?": shows that text from the current area's text file | — |
| `K` | Adds 5,000 to each character's second gold total and prints it. This is apparently the bank-account balance the Bank shows (inferred). | Yes, the totals are printed |
| `L` | "Dragon killed.": sets the flag the ending checks for. Don't use it before you have killed the dragon. | — |
| `B` | "Zap!": clears the encounter at your current position (inferred) | — |
| `W` | "Werwolf created!": turns **party member 2** into a werewolf | — |
| `G` | "Character poisoned!": poisons party member 2 | — |
| `P` | "Enter GFX-number?" (0–76): shows a picture | — |
| `A` | **Plays the whole ending** (the volcano, the knighthood, "This is the end of the Legend of Faerghail…"), stores the party in the tavern roster and **quits to DOS** | Yes. The characters keep any experience `H` gave them |
| `D` | Toggles "Debugmode activ!/inactiv!". Its own effects look minor: some extra diagnostic text, and changes to how encounters are handled. | — |

**Cautions.**

- While both toggles are on, `R`, `D`, `L`, `O` and `P` run their debug versions instead of Rest,
  Dismiss, Lure, Options and Pick lock. Switch Scroll Lock off to play normally.
- An event does not fire when `R` drops you on its square. Step off it and back on.
- `N` and `R` can drop you inside solid rock, or onto a level whose events haven't been set up,
  which can soft-lock the game. In this release you may not be able to load a save afterwards (9.3).
  Take a **DOSBox-X save state** first.
- The keys do nothing with Scroll Lock off, and random encounters still happen with it on.
- `A` spoils the ending. Its only practical use is as an exit: this release often refuses to load a
  save (9.3), but characters written to the tavern roster can be added again next time.

**Start-up switches.** **[Verified]** (binary), effects untested. `START.BAT` passes its parameters to
the game. The program looks at the first letter of each one:

- `E`, `C` and `H` select a display mode setting. These are presumably EGA, CGA and Hercules; the
  analysed copy only ships EGA graphics.
- `M` switches something else off.

Nothing suggests these unlock anything.

**HOLLI: a master answer for riddles.** **[Verified]** (this guide's disassembly of `LOF.EXE`, and
played in the DOS game under DOSBox). The word **HOLLI** appears twice in the program, once in each of its two
answer checks, and both treat it exactly like the right answer:

- **The Elven Pyramid guard** (section 5.7). Before looking up the name that matches the question he
  asked, the program compares your answer with HOLLI and lets you through if it matches — whichever
  of the four family-tree questions you got. **Played:** he refused a wrong name and let the party
  past for HOLLI.
- **Every other riddle and password.** Riddle mouths, Elementals and guards keep their answer in the
  area's event data (`SYST\SPEC0`–`SPEC7`). The routine that checks what you type compares it first
  with that stored answer and then with HOLLI, and takes the same "correct" branch for either. All
  the other answers in section 7.9 — FIRE, DAUGHTER, PLOUGH, KHAZAD MARAN, AND, CIRCLE, STAIRS,
  SPINGO, ICEFLOWER and the rest — sit in that event data, so HOLLI should work for each of them
  (only this one checking routine was traced). **Played:** the Mines guard who wants a greeting
  (KHAZAD MARAN) came back after a wrong answer and was gone for good after HOLLI.

It is presumably a tester's or developer's back door. Type it in capitals, as you would any answer.

**No other typed cheat codes are known.** A cheat-site search for this pass found only the gold
tricks in 9.2 (Cyberly), and no cheat-code lists.

**The Options menu** has two switches that matter: `(G)raphics on/off` and `(M)onitor flickering
on/off`. Neither is a cheat. With graphics off you see no monsters or chests, which may explain
"empty dungeon" reports.

### 9.2 Gameplay exploits and bugs

**Re-roll without limit.** **[Verified]** (manual + CRPG Addict). "Look for new character" can be
repeated forever, so keep rolling until a candidate has the attributes you want.

**Bypassing race/trade restrictions.** **[Reported]** (CRPG Addict, DOS). Sex, race and trade can be
chosen in any order on the search screen. Choosing them in reverse order lets you create
combinations that are otherwise blocked, such as an Elf Paladin or a Dwarf Magician. He also made a
female Half-Orc Barbarian, for whom the game has no portrait.

**Endless rations at the inn.** **[Reported]** (mogelpower).

1. Rest at the inn with replenished rations; the walkthrough counts 84 rations afterwards.
2. Give the rations to one character.
3. Dismiss that character to the roster.
4. Rest again, and repeat.

The walkthrough reached 300+ rations this way.

**Haggling for Negotiating.** **[Reported]** (mogelpower).

1. Give one character a valuable item.
2. Have them sell it and keep pushing the price up, then accept.

The Emporium may not be able to pay, but the character's bargaining ability rises. The program does
raise or lower Negotiating as you haggle, and has a message for a trader who has run short of money.

**Withdraw instead of fighting.** **[Verified]** (manual + mogelpower). Let your best negotiator speak
to an encounter and choose **Withdrawal**. You avoid the fight, and per the manual "the parleying
level of a character may grow". The walkthrough says this is repeatable.

**Treasure and monsters reset.** **[Reported]** (CRPG Addict and Olaf Barthel, **Amiga**). Chests in a
dungeon level refill and monsters respawn when you leave and re-enter, so gold can be farmed. Olaf
Barthel notes that on **DOS** wilderness monsters can be cleared for good, which removes food-farming
from wild animals.

**The Amulet gold farm.** **[Reported]** (Cyberly, listed under PC). The guard's **Amulet** gift is
handed out again to a new party: dismiss everyone, reload, re-form the party and leave Thyn again for
another Amulet. The page says an Amulet sells for **800 gold**, and suggests stripping up to 32
roster characters of their starting gold and gear the same way. Caveat for this version: the DOS
item table gives the Amulet a value of **0** (section 7.3), so the 800-gold sale price may belong to
another version; the starting-gold part works on the game's normal rules. Keep one Amulet — you need
it for the quest.

**Gold shuffling instead of the bank.** **[Reported]** (Cyberly). Hand your gold to a character you
then dismiss to the tavern roster; characters keep what they carry there (9.3), and you can call any
of them back, "even in a tavern", to collect it.

**Sell and buy back.** **[Verified]** (mogelpower; Saintus on the CRPG Addict). Items sold to the
Emporium can be bought back. Use the shop as free storage for the heavy Sarcophagus and other quest
items you don't need until later.

**Gunpowder sequence breaks.** **[Verified]** (mogelpower; Saintus on the CRPG Addict). Gunpowder from
the mines blasts through walls and locked doors. It is one use per sack, and you can buy more in the
mines. The walkthrough uses it on several levels to reach gold rooms directly, to bypass the Black
Flame, and to shortcut the deep-mine maze.

**Kill the hoarders.** **[Reported]** (Olaf Barthel via the CRPG Addict). Roaming monsters pick up
treasure, so killing them recovers it. **Lure** is less useful than the manual suggests, because
monsters can get stuck on walls.

**Parley language bug.** **[Reported]** (Olaf Barthel via the CRPG Addict). Parley is said to have an
off-by-one bug: it works only when the enemy and your party do **not** share a language. If talking
fails with the "right" speaker, try someone else.

**Known bugs to plan around.** **[Reported]**

- **The Pyramid can lock up.** Save at several points there (mogelpower).
- **Missing encounters in the mines.** The CRPG Addict's DOS copy "prevented encounters from showing
  up in the dwarven mines". Check the Options graphics switch first.
- **The Pyramid guard rejects correct answers** in one English Amiga release (a CGW letter quoted by
  the CRPG Addict).
- **Amiga copies losing the castle and Pyramid entrances** after the Temple. This was probably a
  corrupted save. The CRPG Addict's readers recommend English v2.0e.

### 9.3 Save and file tricks

**This release may not load its own saves.** **[Verified]** (repo testing plus program analysis).

In the repo's live testing, every attempt to load a saved game, including one written moments earlier,
was refused with *"The file GAMES\GAMEn is not a valid game:"*. Saving itself works: each save is a
13,134-byte file in `GAMES\`, slots 1–5.

The load routine rejects a file whose signature or built-in checksum doesn't match. Two of the four
save files that came with the analysed copy pass that check, so not every save is broken; why the
game's own fresh save failed was not found. In practice:

- **Test early.** Save, then immediately load that slot once. If you get "is not a valid game", don't
  rely on in-game saves on this setup.
- **Never edit a save file.** Any change to it breaks the checksum and makes it unloadable.
- **Use emulator save states.** **[Verified]** (DOSBox-X documentation; suggested by a CRPG Addict
  reader). DOSBox-X can snapshot the whole machine: `Capture` menu → **Save state** / **Load
  state**, or **F11+S** / **F11+L** on Windows (F12 elsewhere), with 100 slots. This sidesteps the
  game's loader completely. Plain DOSBox 0.74 has no save states.
- **Save before resting outdoors** (if your saves load). **[Reported]** (mogelpower). Intruders can
  strip your baggage while you sleep.

**Your characters outlive any save.** **[Verified]** (repo).

- The tavern roster lives in `ROST\ROST`. The game reads it verbatim on start-up, and characters
  stored there keep their Rnk, attributes, gold, spells and equipment.
- The game's **(S)ave and end** option ("Do you really want to save all characters and end the
  game?") stores every party member in the roster and quits. This comes from the program text and
  was not tested. Next session, `A`dd them back at the inn.
- The world itself (opened doors, quest progress) starts fresh when you do this.
- **Back up `ROST\ROST`** (and `GAMES\`) by copying the files before risky sessions.

**Re-rolling at creation.** **[Verified]** (manual + CRPG Addict). See 9.2. The search screen lets you
fix sex, race and trade so that only the attributes are re-rolled.

**Character transfer.** **[Reported]** (manual only). The original manual describes a `TRANSFER`
program for importing characters from *Phantasie I/III* and *Bard's Tale I/II*, which arrive
downgraded. It is **not** in the DOS copy analysed.

**DOSBox speed.** **[Verified]** (repo). The game has no frame limiter.

- Around **3,000 cycles** (`cycles=fixed 3000`, or `Ctrl+F11` / `Ctrl+F12` in the DOSBox window)
  makes the wilderness steerable. Fewer accidental wall bumps means fewer hit points lost.
- You can raise the cycles during long walks through known territory and lower them again for
  dungeons.

**Difficulty.** There are no difficulty settings.

For direct memory/save editing, see the [Legend of Faerghail trainer](../LegendOfFaerghailTrainer/README.md).

---

## 10. Sources

**Confidence legend.**

- **[Verified]** — two independent sources, or this repo's own analysis of the DOS program and its
  data files.
- **[Reported]** — one source only.
- Facts quoted in the walkthrough come from the game's own text files. Route directions come from
  the mogelpower walkthrough.
- Where they disagree (the castle riddle), the game data is preferred and the disagreement is noted.

**In this repository**

- `LegendOfFaerghailTrainer/docs/LegendOfFaerghail-Reverse-Engineering.md`. The program and its
  build, the character record (abilities, languages, the 48-slot inventory, spells), the item and
  spell tables and their numbering, the save and roster files, the failed-load observation, and the
  debug-menu strings (note: the routine that adds 1,000,000 gold and 100,000 XP to each party member
  is the game's victory/ending reward routine rather than a debug-menu handler; the actual debug keys
  are gated by `Scroll Lock` + `Insert` in §9.1).
- `LegendOfFaerghailTrainer/docs/LegendOfFaerghail-Strategy-Guide.md` and `README.md`. Emulator
  speed, party advice and the route outline. Cross-checked here; corrections were made to the field
  command letters, the pause key and the castle riddle answer.
- `LegendOfFaerghailTrainer/src/LegendOfFaerghailTrainer/Game/` (`ItemBook.cs`, `SpellBook.cs`,
  `ReferenceBooks.cs`, `GameFacts.cs`). The item, spell, race, trade, state, language, ability and
  region tables, which were read out of `LOF.EXE`.
- **The game's own files**, analysed for this guide:
  - `LOF.EXE`: menu and message text, the debug-key handler and its keyboard-state check, the
    key-command table (the `S` pause), the save loader's checks, start-up switches, and the ending
    sequence.
  - `SYST\TXT0`–`TXT7` and `SYST\SPEC0`–`SPEC7`: area texts, NPC hints and riddle answers.
  - `SYST\NSC00`–`NSC07` and `SNSC`: monster rosters and special characters.
  - `DNGS\`: levels per area.
  - `ROST\ROST`: the ready-made characters and starting kit.

**Local game documents**

- `lof.txt` in the game folder: a typed-in copy of the original (Amiga) manual. It covers the story,
  races, trades, abilities, languages, combat and the complete spell lists with casts per day. It
  lacks the printed maps and the family tree.

**Web**

- *Legend of Faerghail* walkthrough, mogelpower.de:
  <http://www.mogelpower.de/cheats/loesung.php?id=37962>. The full route, riddle answers, keys
  (`S` = pause), the ration and haggling tricks, and the Pyramid lock-up warning.
- The CRPG Addict:
  - [Game 122: Legend of Faerghail (1990)](http://crpgaddict.blogspot.com/2013/11/game-122-legend-of-faerghail-1990.html)
    — the DOS version, re-rolling, the selection-order trick, wall damage, rations and training costs.
  - [Riddle Me This](https://crpgaddict.blogspot.com/2013/12/legend-of-faerghail-riddle-me-this.html)
    — the Elemental riddles, the Findal family tree, chest respawns and the mask.
  - [Buggin' Out](https://crpgaddict.blogspot.com/2013/12/legend-of-faerghail-buggin-out.html)
    — version bugs, the Temple riddle ("and") and the graphics-off tip.
  - [Final Rating](https://crpgaddict.blogspot.com/2014/01/legend-of-faerghail-final-rating.html).
  - [1990 Loose End #1](https://crpgaddict.blogspot.com/2015/05/1990-loose-end-1-legend-of-faerghail.html)
    — Olaf Barthel's notes: the DOS port, the parley bug, the amulet-map copy protection, respawns.
- [DOSBox-X wiki: saving and loading states](https://github.com/joncampbell123/dosbox-x/wiki/Guide:Saving-and-loading-states-in-DOSBox%E2%80%90X).
- Cyberly, *Legend of Faerghail* (PC) cheats page — the Amulet gold farm and gold shuffling:
  <https://www.cyberly.org/game-cheats/pc/legend-of-faerghail.html>
- Second pass: a cheat-site web search (only Cyberly had anything), a re-read of the mogelpower
  walkthrough (it does not pair the family-tree questions with names), and a disassembly of the two
  answer checks in `LOF.EXE`: the Pyramid guard's (random question 0–3, the matching name, and the
  HOLLI test made first) and the general riddle routine (the event's stored answer, then HOLLI).

**Not verified.**

- The mogelpower step directions (not re-walked; no second route description was found).
- The effects of debug keys `B`, `D`, `G`, `L`, `P`, `T` and `W` (derived from code only).
- HOLLI on riddles other than the Pyramid guard's and the Mines guard's, and the family-tree pairing
  in a running game (both derived from code).
- The starvation rule (inferred from code).
- The KHAZAD MARAN greeting.
- Whether the castle door also accepts RULER.
- Whether the Amulet really sells for 800 gold in any version.

MobyGames could not be fetched.
