# Space: 1889 — Clue Book & Strategy Guide

*Paragon Software (under licence from Game Designers' Workshop) / Paragon Software in North America, Empire Software in Europe, 1990 · Covers: the IBM PC DOS release (the `1889.COM` launcher with `SETUP`, `CG`, `M` and `S` programs) running under DOSBox*

> **Spoiler levels.** Sections 1–4 are spoiler-light. Section 5 (Walkthrough) and the maps are full spoilers.

---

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

**Premise.** It is August 1889 in the alternate history of GDW's tabletop game. Edison reached Mars by ether flyer in 1870. Steam-powered flyers lifted by Martian liftwood now carry the British, German and Belgian empires to Mars, Venus, Mercury and the Moon. Your five adventurers meet at a London museum reception for an Egyptian exhibit, and overhear a German expedition's plans for the tomb of Tutankhamen. The trail leads:

- from the tomb, to a star map in the pharaoh's hands;
- to Atlantis and Angkor;
- to a German liftwood conspiracy on Mars and Venus;
- to the kidnapped Thomas Edison aboard a pirate cloudship;
- past the asteroid belt to Europa;
- and finally to the Saurians of a hollow Earth.

**Win condition.** Reach Inner Earth through the North Pole entrance and meet the Saurian Eoger Luirv. The reward is the secret of the ages rather than gold. After the ending text the game exits to DOS.

**What kind of game it is.**

- A top-down, real-time party RPG with five characters who move as one figure.
- Exploration and puzzles are item-driven: you give the right object to the right person, or dig, drop or dynamite on an exact square.
- There is no experience and no levelling. Characters improve only when an NPC teaches a skill in exchange for an item.
- Ground combat is real-time with a pause for orders.
- Space travel is a navigation mini-game, steering by constellations.
- Ship combat is a side-on arcade sequence, with boarding fights.

**Versions.**

| Platform | Notes |
|---|---|
| MS-DOS (1990) | This guide. VGA, EGA, CGA or Tandy graphics; keyboard, mouse or joystick; Covox sound effects, AdLib music |
| Amiga, Atari ST (1991–92, Empire) | Same design, ported by a different programmer. Details may differ; the official cluebook warns of this |
| *Twilight: 2000 & Space 1889* compilation (1996) | DOS re-release |

The official cluebook was written against the IBM PC version.

### Running it today

The game runs well under DOSBox. A configuration used for this repository's live testing:

```
[dosbox]
memsize=16
[cpu]
core=normal
cycles=fixed 6000
[autoexec]
mount c C:\DOSGAMES
c:
cd \S1889
1889
```

- Run `1889`, not `M.EXE` or `SETUP.EXE` directly. `1889.COM` is a small launcher that sets aside the memory for the game state and then chains the other programs.
- **The first run asks five questions** and stores the answers in `1889.CFG`: video mode, input device, sound, money display, and hard or floppy drive. Esc walks back through them. Delete `1889.CFG` to be asked again.
- **Money display.** Choose British notation (£ s d) or plain pennies (240 pennies = £1). Pennies are exact; several online playthroughs quote prices in pennies, so "2,400,000" there means £10,000.
- **Keep the game paused** (GAME → PAUSE) whenever you step away. The clock runs in real time inside cities and buildings, and food is eaten every day.
- The game's own `README` (run `README.COM` in the game folder) lists changes to the manual. The ones that matter in play are in §3 and §4.

**Copy protection.** After the setup questions, an original copy asks for a word from the manual: *"In the manual, type in the word found on page p, paragraph a, line l, word w."* You get **one try**. A wrong word ends the program with "Your permit to own and operate an Ether Flyer has been revoked." The complete answer list, read from the game's own word file, is in [§7.10](#710-copy-protection-answer-key).

### How positions are written in this guide

Every place in this guide is given as *map id (row, column)*:

- the map id is *planet × 100 + area × 10 + map*. For example, 110 is London's street map, 113 the London museum and 400 the surface of Mars;
- planets are 1 Earth, 2 Luna, 3 Mercury, 4 Mars, 5 Venus and 6 the boarded ships;
- map 0 of an area is its main (street) map. Maps 2 and 9 of every city are the shared pub and inn interiors;
- rows count down and columns across from the top-left corner, starting at 0.

All coordinates, item names, prices and NPC positions in this guide were read out of the game's own data files and programs, through the reverse engineering behind this repository's trainer. The trainer's Maps tab shows the square under the mouse, and the PNG maps linked in §6 have rulers.

---

## 2. Getting started

### 2.1 The start menus

After copy protection:

| Menu | Option | What it does |
|---|---|---|
| Main | Continue Saved Game | Load a `NAME.SAV` file |
| Main | Start New Game | Opens the menu below |
| New game | Create Party Disk | Runs the character generator (§2.3) |
| New game | Use Party Disk | Starts with a party you saved in the generator |
| New game | Use Default Characters | Starts at once with the ready-made party (§2.2) |

A new game always begins in the London museum, at the reception, on day 0 with no food.

### 2.2 The default party

The default party covers every essential skill and is a good first party:

| Character | Class | Career | Wealth | Notable attributes and skills |
|---|---|---|---:|---|
| Prof. Wells | Gentry | Inventor | £100 | INT 5. Observation 5, Engineering 5, Science 4. Your navigator and demolition expert |
| Lady Marie | Aristocracy | Dilettante Traveller | £1,600 | END 6. Medicine 6, Wilderness Travel 6, Riding 5, Piloting 5. Your healer |
| Elizabeth | Wealthy Gentry | Detective | £600 | Crime 5, Marksmanship 5, Stealth 4, Tracking 2. Lockpicks and ROB |
| Sydney Webb | Wealthy Gentry | Foreign Agent | £300 | STR 6. Piloting 5, Crime 4, Marksmanship 4 |
| Sir Walter | Aristocracy | Colonial Office | £1,300 | CHA 6, INT 6. Eloquence 6, Observation 6, **Bargaining 5**, Linguistics 5, Trimsman 5. Your talker and buyer |

Every character also receives a **monthly income** into the party account (§4.4): £3 6s 8d for Wells, £53 6s 8d for Lady Marie, £20 for Elizabeth, £10 for Webb and £43 6s 8d for Sir Walter, which is £130 every 30 days in total.

### 2.3 Creating your own party

The character generator holds a **pool of up to 20 characters**. You roll characters into the pool, add five to a party, save the party, and choose **A. USE THIS PARTY** to start.

- **Save the character pool before leaving the generator** (option 7). Unsaved characters are discarded. A Let's Play lost a whole party this way.
- **Re-rolling is free.** The six attributes (1–6) are rolled at random and can be re-rolled as often as you like.
- The manual's promise of recruiting replacements from the pool during play was dropped: the game's README says you **cannot recruit new characters**. A dead character stays dead, so build all five carefully.

**Attributes.**

| Attribute | Governs | Aim for |
|---|---|---|
| Strength (STR) | Health, carrying capacity, melee, weapon strength minimums | 5–6 on everyone (the cluebook calls 5+ "necessary") |
| Agility (AGI) | Stealth, Crime, Marksmanship, Mechanics | 4+ |
| Endurance (END) | Health, resistance to fatigue | 5–6 |
| Intellect (INT) | Observation, Engineering, Science, Gunnery | 4+; 5+ for your navigator and engineer |
| Charisma (CHA) | Eloquence, Theatrics, Bargaining, Linguistics | 4+; 6 for your buyer |
| Social Level (SOC) | Class, starting money, Riding, Piloting, Leadership, Medicine | 4+ |

Social class is SOC − 1 into the list Working Class, Tradesman, Middle Class, Gentry, Wealthy Gentry, Aristocracy.

**Skills.** Each attribute has four skills. The first skill in each group starts at the attribute − 1. A skill may not be raised above its attribute with general points (careers can exceed it). You take **one career plus 6 general points, or two careers plus 2 general points**.

| STR | AGI | END | INT | CHA | SOC |
|---|---|---|---|---|---|
| Fisticuffs | Stealth | Wilderness Travel | Observation | Eloquence | Riding |
| Throwing | Crime | Fieldcraft | Engineering | Theatrics | Piloting |
| Close Combat | Marksmanship | Tracking | Science | Bargaining | Leadership |
| Trimsman | Mechanics | Swimming | Gunnery | Linguistics | Medicine |

The skills that matter, and what the game's code reads them for:

| Skill | Used by |
|---|---|
| **Medicine** | CURE. Without a good healer an unconscious character stays down |
| **Engineering** | Setting dynamite, gunpowder and detonite; it also sets the fuse |
| **Science** | Plotting a COURSE between planets |
| **Crime**, **Stealth** | ROB (both) and lockpicking chests (Crime) |
| **Bargaining** | Every shop price, buying and selling (§4.4) |
| **Linguistics** | Understanding foreign NPCs; garbled speech means the leader's Linguistics is too low |
| **Observation** | STUDY and VIEW |
| **Tracking** | HUNT |
| **Swimming** | Crossing water, together with worn water breathers |
| **Piloting**, **Trimsman**, **Gunnery** | Boats and zeppelins on planet maps; ship combat stations |
| Fisticuffs, Close Combat, Marksmanship, Throwing | Fighting |
| Mechanics, Fieldcraft, Eloquence, Theatrics, Riding, Leadership | Little or no effect found; Fieldcraft 2+ helps in bushes during fights (manual) |

**Careers.** From the manual. A criminal first career limits the second career to criminal careers, Army, Actor or Adventuress. Male-only careers can be attempted by a woman in disguise (an AGI and INT check).

| Group | Career | Requirements | Skills granted |
|---|---|---|---|
| Government | Army (male) | — | By SOC: Close Combat, Marksmanship, Swimming, Leadership, Bargaining; Linguistics, Riding, Eloquence at SOC 5–6 |
| Government | Navy (male) | — | By SOC: Swimming, Gunnery, Mechanics, Close Combat, Marksmanship, Piloting, Leadership, Science, Observation |
| Government | Foreign Office, Agent | INT 4+ | Linguistics 2, Crime 2, Theatrics 2, Observation 1 |
| Government | Foreign Office, Diplomat (male) | SOC 3+, INT 4+ | Bargaining 2, Linguistics 3, Eloquence 1, Observation 1 |
| Government | Colonial Office (male) | SOC 4+ | Bargaining 1, Linguistics 2, Eloquence 1, Observation 1, Theatrics 1, Marksmanship 1 |
| Exotic | Big Game Hunter | AGI 4+, END 5+ | Wilderness Travel 1, Fieldcraft 1, Tracking 2, Marksmanship 2, Linguistics 1 |
| Exotic | Explorer | END 5+, STR 2+ | Wilderness Travel 2, Fieldcraft 1, Marksmanship 1, Linguistics 2, Leadership 1, Swimming 1 |
| Exotic | Dilettante Traveller | SOC 5+ | Linguistics 3, Piloting 1, Science 1, Wilderness Travel 1, Marksmanship 1, Swimming 1 |
| Exotic | Adventuress (female) | INT 4+, CHA 5+ | Close Combat 1, Marksmanship 1, Linguistics 2, Theatrics 2, Eloquence 1, Crime 1, Leadership 1 |
| Exotic | Reporter | INT 4+, CHA 4+ | Observation 1, Theatrics 2, Eloquence 1, Linguistics 2, Wilderness Travel 1 |
| Service | Actor | SOC 4 or less, CHA 5+ | Theatrics 3, Eloquence 1, Linguistics 2, Leadership 1 |
| Service | Personal Servant | SOC 3 or less, CHA 4+ | Close Combat 1, Linguistics 2, Bargaining 1, Medicine 1, Riding 1, Observation 1 |
| Service | Tutor/Governess | SOC 2–4, INT 5+ | Science 2, Linguistics 2, Eloquence 1, Theatrics 1, Leadership 1, Medicine 1 |
| Service | Groundskeeper | SOC 3 or less, END 4+ | Marksmanship 1, Wilderness Travel 1, Tracking 2, Fieldcraft 3 |
| Mercantile | Inventor | INT 4+, AGI 3+ | Science 2, Engineering 2, Mechanics 2 |
| Mercantile | Merchant | SOC 4 or less, CHA 4+ | **Bargaining 3**, Eloquence 1, Linguistics 1, Leadership 2 |
| Mercantile | Mechanic | SOC 3 or less, AGI 4+ | Mechanics 3, Engineering 1, Science 1, Observation 1, Bargaining 1 |
| Mercantile | Engineer | SOC 4 or less, INT 4+ | Engineering 2, Mechanics 2, Science 1, Observation 1 |
| Mercantile | Seaman | SOC 3 or less, STR 3+ | Fisticuffs 1, Throwing 1, Swimming 1, Linguistics 2, Piloting 1, Observation 1 |
| Professional | Detective | SOC 3+, INT 5+ | Close Combat 1, Science 2, Crime 2, Theatrics 1, Tracking 2, Medicine 1 |
| Professional | Doctor | SOC 3–4, INT 4+ | Science 2, **Medicine 3**, Observation 1, Linguistics 1 |
| Professional | Scientist | SOC 4+, INT 5+ | **Science 3**, Engineering 1, Observation 1, Linguistics 2 |
| Criminal | Master Criminal | Second career only, INT 6 | Crime 2, Science 1, Close Combat 1, Marksmanship 1, Theatrics 1, Linguistics 1, Leadership 2, Medicine 1 |
| Criminal | Poacher | SOC 3 or less, AGI 4+ | Marksmanship 1, Close Combat 1, Fieldcraft 2, Tracking 2, Crime 1 |
| Criminal | Smuggler | END 4+, AGI 4+ | Close Combat 1, Piloting 1, Crime 2, Linguistics 1, Bargaining 1, Swimming 1 |
| Criminal | Thief | SOC 3 or less, AGI 5+ | Close Combat 1, Stealth 1, Crime 2, Theatrics 2, Eloquence 1 |
| Criminal | Anarchist | SOC 3 or less, AGI 5+ | Crime 2, Close Combat 1, Eloquence 1, Engineering 1, Theatrics 1, Linguistics 1 |

You can also define up to ten custom careers in the generator: 10 skill points, at most 3 per skill.

**Money at creation.** Starting wealth depends on attributes, careers and Social Level. Two multipliers dominate:

- **Merchant, Adventuress and every criminal career multiply the starting fortune by 10.**
- **Master Criminal as a second career multiplies it by a further 50.**

A thief or anarchist who becomes a Master Criminal starts rich enough to equip the whole party (the RPGCodex Let's Play party was bankrolled this way). Because the monthly income is a thirtieth of each character's starting fortune (§4.4), that character also earns the most for the rest of the game.

### 2.4 A recommended party

| Role | Build | Why |
|---|---|---|
| Healer | Doctor, high SOC and INT | Medicine is the difference between a setback and a dead character |
| Navigator and engineer | Scientist or Inventor, INT 6 | Science for courses, Engineering for every wall you blow |
| Thief | Thief + Master Criminal (INT 6) or Detective | Crime and Stealth for ROB and chests; Master Criminal for money |
| Buyer and talker | Merchant or Diplomat, CHA 6 | Bargaining 4+ makes every purchase cheaper and every sale dearer (§4.4); Linguistics for foreigners |
| Fighter | Navy officer or Big Game Hunter, STR 6 | Fisticuffs or Marksmanship. The character you steer in combat acts far more often than the rest |

Give everyone STR 5–6 and END 5–6. Health is STR + END, and carrying capacity is 100 lb + 20 lb per point of STR.

### 2.5 The first hour

1. **Leave the museum and shop in London** (map 110). London has a pawn shop, weapon shop, market, inn, pub and archaeologist, but **no bank**.
2. **Buy food first**, a few thousand units at the market. It is weightless and costs 8d a unit. With no food, fatigue builds faster.
3. **Weapons and armour** (weapon shop and pawn shop; §5.1 has a list). **USE** each weapon and each piece of armour to equip it.
4. **Tools:** two or three LOCKPICKs, two SHOVELs, ROPE, a LANTERN and a MINERS HAT, DYNAMITE, a DOCTORS BAG, a CAMPING OUTFIT, CONKLINS ATLAS and NAVIGATION EQUIPMENT.
5. **Let your best Bargaining character do the buying** (Sir Walter in the default party). Each point above 3 takes 10% off every price.
6. Start the main quest (§5.1): Claus von Schmelling on London's streets, and Dr Maxwell Raven in the London inn.

---

## 3. Controls

Every command is an icon with one highlighted letter: press the letter. **Esc** or the right mouse button backs out. The arrow keys move; **Home, End, PgUp and PgDn** move diagonally (NW, SW, NE and SE) and page through lists.

### 3.1 Exploration (the main screen)

The status panel on the left shows the day and the place, then the leader's name, gold and **HEALTH: a/b**. Here *a* is current health and *b* is the knock-out line (§4.1). It also shows the weapon in hand and the six attributes. A horse head means the leader is mounted; a skull means unconscious.

| Key | Command | What it does |
|---|---|---|
| **T** | TAKE | Pick up the item (a brown bag) you are on or facing, and choose who carries it. Also how you loot fallen enemies: stand on the bones and press T |
| **D** | DROP | Put an item down. It stays where it falls; up to 100 dropped items per planet. Some puzzles are solved by dropping things |
| **Q** | QUERY | Talk to the NPC the leader faces (§3.2) |
| **C** | CURE | Choose a healer, then a patient. Medicine and a doctor career decide the result; a poor healer can make things worse |
| **I** | ITEMS | Look through the leader's items |
| **U** | USE | Equip a weapon or armour, light a lamp, wear clothing, uniforms or a water breather, dig with a shovel, set explosives, open a chest with lockpicks, drink a potion |
| **V** | VIEW | Describe the square the leader faces. This is how you search coffins, altars and carvings |
| **S** | STUDY | Read an item. Reports, maps and diaries carry the clues |
| **L** | LEAD | Change the party leader. Many checks use the leader's skills |
| **P** | PARTY | Character sheets (§3.3) |
| **F** | FIGHT | Start ground combat |
| **R** | ROB | Pick the pocket of the NPC in front of you (Stealth and Crime). Failure angers the victim and starts a fight |
| **H** | HUNT | The leader tracks the nearest creature (Tracking) |
| **G** | GAME | **S**ave, **L**oad, **P**ause, s**O**und, **Q**uit |

**L is LEAD, not LOAD.** To load a game, open GAME first.

### 3.2 Conversations and shops

| Key | Command | Effect |
|---|---|---|
| T | TALK | Hear what the NPC has to say. Quest-givers state what they want here |
| B | BUY | **I**nfo (pay a bribe for information) or **O**bject (buy an item the NPC sells). Then pay with **M**oney (choose payer and receiver, type the amount) or trade an **I**tem |
| G | GIVE | Hand over an item the NPC wants ("Who will give the item? Who will receive the gratuity?"). Every quest hand-over happens here, and the NPC pays in money, an item or a lesson. "I do not want any items at this time" means the NPC wants nothing |
| L | LEAVE | Back to the map |

- The manual and reference card call the third command SELL. In the DOS program's own icon bar it is **GIVE** (key G), and that is the command to use.
- In MONEY or ITEM you choose what **you** offer, not what you receive.
- NPCs often say more after each deal, so **talk again** after every transaction.
- If speech is gibberish, make someone with better Linguistics the leader.

Shops (signs on the city maps) work through menus: choose who pays, who receives, and what to buy or sell.

### 3.3 The party screen

- **Left/Right** change character.
- **Down** opens the second page: carried weight, PERSON'S WEIGHT, fatigue, food, mental level, the 21 item slots and boat or zeppelin rental days.
- On that page, **G** gives an item to another party member. Items in use are boxed in blue.
- **Enter** changes the marching order.

### 3.4 Ground combat

| Phase | Key | Action |
|---|---|---|
| Fighting | N | Pause and give new orders (N or Esc resumes) |
| Fighting | A | Attack: arrows pick the target, Enter confirms |
| Fighting | R | Reload |
| Fighting | W | Change weapon (Esc = fists) |
| Fighting | B | Block |
| Fighting | F | Flee and regroup (controlled character only) |
| Fighting | Arrows | Move the character you control |
| New orders | Arrows | Select a character |
| New orders | A / R / W / B | Attack / Reload / Weapon / Block |
| New orders | M | Move: place the box, then Enter (not for the controlled character) |

Combat opens in the New Orders phase. **The last character you give orders to becomes the one you control.**

### 3.5 Space and ship combat

| Mode | Key | Action |
|---|---|---|
| Space navigation | C | COURSE: the leader names constellations to steer toward (Science) |
| Space navigation | L, P, G | Lead, party, game |
| Space navigation | Arrows | Fly |
| Ship combat | A | ASSIGN crew to Captain, Helmsman, Trimsman, Top gunner, Low gunner |
| Ship combat | L | LINK to the enemy ship (be alongside it) |
| Ship combat | U | UNLINK |
| Ship combat | B | BOARD a linked ship |
| Ship combat | Arrows | Manoeuvre left/right and climb or dive (no diagonals) |
| Ship combat | Enter | Fire. The gun used depends on relative altitude |

You **cannot load a game in space or during ship combat**, only on the ground.

### 3.6 Mouse and joystick

The README added a full mouse interface. Clicking on the map moves the party in the direction of the arrow pointer, and the right button acts as Esc. The joystick works like the numeric keypad; button 1 opens the icon bar and button 2 accepts. All keyboard commands still work with either.

---

## 4. How the game works

These rules come from the game's code (see the trainer's [reverse-engineering notes](../Space1889Trainer/docs/Space1889-Reverse-Engineering.md)) and its README. Where they differ from the manual, the code wins.

### 4.1 Health

- **Maximum health is STR + END.**
- The knock-out line is **max − ⌈(STR + END) ÷ 2⌉**. This is the *b* in "HEALTH: a/b". At or below it a character is out of action and must be CURED.
- An early guess that *b* equals END is wrong; it only coincides for the default party.
- A new game starts everyone one point below maximum.
- Death drops all of the character's items and empties the record. There are no replacements.
- **Outside FIGHT mode only the party leader takes damage from enemies.** With a tough leader and a healer standing by, you can walk through hostile rooms, pause and CURE the leader repeatedly.

### 4.2 Fatigue

Once per game day every character who can act rolls **(END + 1) six-sided dice**. If the total is below a threshold, fatigue rises by 1. **Fatigue equal to STR, AGI or END knocks the character out.** The threshold starts at 4 and changes:

| Condition | Threshold |
|---|---:|
| On Mars | +1 |
| On Mars with ROUGH LIVING CLOTHING in use | −1 (cancels Mars) |
| On Venus | +2 |
| On Venus with FOUL WEATHER CLOTHING in use | −2 (cancels Venus) |
| In the Atlantis caves (Teotihuacan maps 1 and 7) | +1 |
| Carrying nothing | −1 |
| Riding a horse | −2 |
| Carrying more than your PERSON'S WEIGHT | +1 per 20 lb over |
| Out of food | +1 |

- **Rest** removes fatigue: an inn ("luxurious rooms" for a fee), or a CAMPING OUTFIT used to pitch a tent.
- STRENGTH ELIXER and FOOD PILL (alchemists on Mercury) refresh a fatigued character.

### 4.3 Food

- Food is one party-wide stock (maximum 32,767).
- Each character who is still standing eats **2 units a day**.
- Markets sell it at **8 pennies a unit**, and it weighs nothing. Buy thousands.

### 4.4 Money, Bargaining and income

**Currency.** 12 pennies (d) = 1 shilling (s); 20 shillings = £1; 240d = £1. In the game font, `&` is drawn as a pound sign.

**Each character carries their own money** and pays for their own purchases. The **party account** is a sixth, money-only record ("PARTY ACCT."); banks move money between it and a character.

**Bargaining sets every shop price.** The shop routine adjusts the list price by 10% for every point the dealing character's Bargaining is away from 3. The buyer's Bargaining sets what you pay; the seller's sets what you get:

| Bargaining | You pay | You receive when selling |
|---:|---:|---:|
| 0 | 130% | 70% |
| 1 | 120% | 80% |
| 2 | 110% | 90% |
| 3 | 100% | 100% |
| 4 | 90% | 110% |
| 5 | 80% | 120% |
| 6 | 70% | 130% |

The game's README confirms that the buyer's Bargaining sets the price. The CRPG Addict guessed that Bargaining only affected bribes; the code shows otherwise. Two consequences:

- **Always send your best haggler into shops**, as payer and as seller.
- With Bargaining 4 or more, **a shop buys an item back for more than it sold it**. See §9.2.

**Monthly income.** At the start of a new game every character's monthly income is set to **a thirtieth of their starting wealth**, and on **every day divisible by 30** the sum is paid into the party account. In testing, day 31 paid exactly the default party's £130 (31,200d). Withdraw it at a bank: London has none, but the Earth map has three in the wild, and New York, Princess Christiana, Syrtis Major, Gaaryan, Ausonia, Boreo Syrtis and Venusstadt have banks. The manual describes a different rule (only SOC 5–6, a yearly sum), but the code pays everyone.

**Other income.**

| Source | Amount |
|---|---|
| Quest rewards | Up to £12,750 each (§5.10) |
| Chests opened with lockpicks | Cash; the CRPG Addict collected about £6,250 touring castles and museums |
| Pirate ships destroyed in ship combat | About £6,250 each, paid into the party account when you land at an ether port |
| Gold digging in the San Francisco mines | "You find £… in gold in the ground and add it to your account"; each square only once. Digging works in five of the city's mine maps (1, 3, 4, 6 and 7). The official cluebook just says you can "join the San Francisco gold rush by digging in the caves"; the amount per square is not known |
| Selling loot | Weapons from ordinary enemies sell for small change; a few quest items are worth a lot (§9.2) |

### 4.5 Time

- Time runs **in real time** inside cities and buildings. In testing it was roughly a day every one to two seconds inside the London museum.
- On a planet's surface map **a day passes every six steps** instead.
- Space is the fastest, per the manual. Time freezes during combat.
- **Only GAME → PAUSE stops the clock.**
- The clock counts the PC timer, so DOSBox's cycles setting does not by itself speed up days in cities.

### 4.6 Mental state

MENTAL is insanity. In a fight, a character with MENTAL *m* misbehaves whenever a six-sided die rolls below *m*. The MADNESS POTION adds 2, and nothing in the game lowers it.

### 4.7 Light, water, weight and wear

- **Light.** Some levels are dark (marked in the §6 tables). Someone must have a MINERS HAT, LANTERN or ELECTRIC LAMP **marked in use**: USE it once to switch it on.
- **Water.** The party can walk into deep water only if **every** living character has a WATER BREATHER in use. Otherwise use a boat or zeppelin.
- **Weight.** PERSON'S WEIGHT is 100 lb + 20 lb per point of STR. Carried weight is the sum of the character's items, and anything over PERSON'S WEIGHT adds fatigue (§4.2).
- **Things that only work while in use:** clothing, uniforms, water breathers and lamps. Each character has 21 item slots, and the second party page boxes items in use in blue.

### 4.8 Explosives, digging, chests and doors

- **Explosives.** Walls fall to GUNPOWDER (power 1), DYNAMITE (power 2) and DETONITE (power 8). The character setting the charge uses Engineering, which also sets the fuse time.
  - Put your best engineer in front and step well back.
  - **A party member caught in the blast can die without much notice.** Check everyone before you save.
  - City authorities defuse charges in some places, some areas cannot be destroyed, and dynamite aboard a ship is refused.
- **Digging.** USE a shovel on the square you stand on. Most finds are on one exact square named in a clue. A dug square cannot be dug again ("Somebody already dug in this area").
- **Chests.** There is no OPEN command. Face the chest and USE LOCKPICKs. You find money or nothing, and the lockpicks can break, so carry spares.
- **Locked doors** open only while someone carries the right item (§7.8). Lockpicks and dynamite do not work on them.

### 4.9 Travel on a planet

| Method | Notes |
|---|---|
| On foot | Walk the planet map between cities. Step onto a city to enter it; walk off a city map's edge to leave |
| Horse | Bought at a harbor for **£15** per character. Mounted characters tire less (−2) and are harder to hit |
| Boat / zeppelin | Rented at a harbor for **120 pennies (10s) a day**. A boat crosses water; a zeppelin flies over land and sea |
| Sand boat | Rented in Syrtis Major on Mars to cross the sand sea |

Rental rules:

- Get out by docking at any harbor. Approaching a harbor diagonally (north-west to south-east) worked reliably for one player.
- Unused days are refunded.
- Overdue days must be paid, and until you pay you may land only at the harbor you rented from.
- **On Mars you cannot rent anything without a travel pass.** The item is called SPRITE PASSAGE, and Zoho Winiimolaak gives it to you (§5.5).

### 4.10 Ether flyers

Every planet has exactly one ether port, on the planet map. The first visit needs **UPDATE FLYER**; after that use **USE FLYER** to take off. The design screen sets:

| Part | Options and limits (from the code and manual) |
|---|---|
| Hull size | 1–30. Above 2 needs liftwood lift |
| Lift | Hydrogen, or liftwood. Liftwood is offered only on Mars and is refused on Venus |
| Propeller | Edison, Armstrong or Zeppelin (power 4 at most); Saurian once you carry the PROPELLER (§5.8) |
| Power | Propeller/boiler power. Interplanetary speed rises with power per unit of hull |
| Engine | Speed in ship combat. Needed to catch the Whisperdeath |
| Armour | Incoming hull damage is reduced by half the armour value |
| Guns | A top gun and a low gun, from the European and Martian artillery lists (§7.6) |

- **Earth's port offers hydrogen only.** A minimal first flyer costs about £10,000, which is exactly what Tutankhamen's treasures fetch.
- **Your current flyer counts as trade-in credit** when you redesign it.
- Ports repair damage for a fee. Once you have met Edison (§5.7), they also load AMMONIA and the GLOW CRYSTAL from your packs as fuel.

### 4.11 Space navigation

- Fly with the arrow keys and stop on a planet to enter its atmosphere.
- **COURSE** asks for a destination. The leader then names constellations to steer toward. Good Science and carrying CONKLINS ATLAS and NAVIGATION EQUIPMENT make the course more accurate.
- **The constellations stay put, but the planets orbit**, so re-plot often.
- The chart is 120 × 120 squares. The asteroid belt blocks the way outward until your flyer has the Saurian propeller and its fuel. **Jupiter (Europa) sits in the top-right corner of the chart.**
- Space itself is safe: no encounters and no food or fuel use, per the CRPG Addict.

The manual's Map of the Constellations (p. 56), rows top to bottom, names left to right:

| Row | Constellations |
|---|---|
| 1 | Pisces · Aquarius |
| 2 | Bootes · Ursa Major · Taurus · Virgo |
| 3 | Delphinus · Aries · Little Dipper · Draco · Canis Major |
| 4 | Cepheus · Cassiopeia · Capricorn · Cygnus · Leo · Canis Minor |
| 5 | Aquila · Gemini · Crater · Pegasus · Centaurus · Leo Minor |
| 6 | Perseus · Hercules · Scorpius |
| 7 | Cancer · Regulus · Lepus · Sagittarius |
| 8 | Orion · Andromeda · Libra |

The horizontal spacing is approximate; the manual's pp. 83–84 draw each constellation.

### 4.12 Ship combat

- **Expect an enemy ship every time you take off.** The CRPG Addict met one on every planet at every launch.
- ASSIGN the crew: Captain, Helmsman, Trimsman (Trimsman skill keeps the ship steady), and two gunners (Gunnery).
- You fire with Enter. The top gun fires at equal altitude.
- Hull hits lower your ceiling, and **a ship that cannot reach orbit cannot leave the planet.**
- **Linking (README).** You do not need to disable a ship to link with it; be alongside it and press L. Then BOARD to fight on its deck.
- **You can board a given ship only once per visit.** Leave the atmosphere (land, or fly into space) and come back to try again.
- **Towing does not pay.** You cannot tow a ship to port, despite the manual. The bounty for a destroyed pirate is added to the party account when you next land at an ether port.

### 4.13 Ground combat

- The party splits into five figures, everyone on BLOCK, and the game opens in the New Orders phase. Give orders at once.
- **The character you control acts far more often** than the others. Control your best fighter; the CRPG Addict won most fights with an unarmed Fisticuffs specialist.
- **Characters will not shoot through each other.** Spread out and give every shooter a line. Stray shots hit neighbours.
- The manual adds: armour and shields absorb damage; mounted characters are harder to hit; Fieldcraft 2+ in bushes makes a character harder to hit.
- **Damage.** A weapon removes its damage value from the target's hit points, plus half of its ammunition's bonus (shot +1, shell +1, grapeshot +1, shrapnel +2). Most NPCs have 10 hit points. A character below a weapon's minimum STR is less likely to hit.
- **Venus corrodes metal firearms.** Every pistol, rifle, shotgun or machine gun *in hand* corrodes on Venus. Carry spares unequipped and equip them only when a fight starts.
- **Bystanders such as constables may join in** against you. Some NPCs cannot be attacked, and NPCs can pin you in a corner.
- **No experience.** Ordinary enemies drop only saleable weapons. Avoid pointless fights and kill the **named** NPCs who carry keys, passes and documents.
- To loot the dead, stand on the bones and press T.

---

## 5. Walkthrough

The main plot runs **Earth → Mars → Venus → Mars → (Whisperdeath) → Luna → Mercury → Europa → Inner Earth**. The Earth chain is strictly ordered by the items each step hands on. Named NPCs wander, so look around the position given. Side quests are in §5.10; key items in §5.9.

### 5.1 London

![London](maps/Space1889/02-earth-london.svg)

You start in the museum (113). London's signs: pawn shop (12, 28), market (19, 15), inn (21, 32), pub (30, 18), weapon shop (35, 30) and archaeologist (37, 49). The museum is map 3, through the door at (18, 55). Silbury Hill is map 1, through the door at (17, 64).

**Shopping list.**

| Shop | Buy |
|---|---|
| Market | 2,000–5,000 food |
| Weapon shop | A firearm and ammunition for everyone. Good picks: BOLT ACTION RIFLE (LM) (8 shots, damage 2, range 120); 12-GAUGE LEVER ACTION (5 shots); HEAVY REVOLVER as a sidearm. The MAXIM (£150, 50 shots, damage 3) is the best gun in the game if you can afford it and the 40 lb |
| Pawn shop | BREAST PLATE (protection 3) + HELMET + SHOULDER SCALES; 2–3 LOCKPICKs; 2 SHOVELs; ROPE; LANTERN and MINERS HAT; a case of DYNAMITE; DOCTORS BAG; CAMPING OUTFIT; CONKLINS ATLAS; NAVIGATION EQUIPMENT |

USE every weapon and piece of armour to equip it.

**The quest.**

1. **Claus von Schmelling** walks the streets, starting near 110 (8, 49). He is the German from the reception.
   - BUY → OBJECT → MONEY: he sells the **LONDON REPORT** for **£2,000**. A good thief can try ROB instead (the CRPG Addict did).
   - STUDY the report: the expedition's agent is **Hans Ogleby at the New York inn**.
2. **Dr Maxwell Raven** is in the London inn, 999 (8, 10). Buy the **FEVER SERUM** for **£50**.
3. Optional while here (rewards in §5.10):
   - **Jack the Ripper** roams near 110 (17, 40). Kill him; his SCALPEL goes to **Chief Inspector Doyle**, near 110 (27, 25), for £2,000.
   - **James Alexander Grimes** in the London pub sells MERCHANT SHIP BLUEPRINTS for £200. Keep them: a Martian trades a +1 Bargaining lesson for them.
   - **Museum chests** (113) open with lockpicks. **Heinrich Schliemann** (113 (7, 4)) will buy the Mycenean gold mask you find in Egypt.
   - **Silbury Hill** (maps 111, 114, 115; dark) and **Stonehenge** each hold a treasure, but you need information from later in the game first.
4. Walk out to the Earth map. London's entrance is at 100 (43, 61). Rent a zeppelin or boat at a harbor, for example 100 (41, 49) or (47, 55), and cross to **New York** at 100 (40, 33).

### 5.2 New York and San Francisco

5. **New York inn** (999 (9, 11)). GIVE the report to **Hans Ogleby**: he gives the **LETTERS OF INTRODUCTION** and sends you to San Francisco.
6. Optional in New York:
   - **Dr Vincent Buembats**, in the Army HQ (128 (4, 23), through map 1), teaches +Medicine for a DOCTORS BAG.
   - **Frank Chadwick** (New York inn) buys Venusian BOGWEED.
   - **Giorgio Polo** (Crystal Palace, 123 (5, 9)) buys SHELL GLANDs from Mercury's crabs.
   - **Officer Marcus Rowland** (121 (8, 29)) sells the ALUMINUM FORMULA for £12,750 (§5.10).
   - The alchemist at 120 (9, 12) sells **WATER BREATHERS** (12s each). Buy five now; you need them in Teotihuacan, which has no alchemist.
7. Walk west to **San Francisco**, at 100 (31, 15). It is about five days' walk.
8. **San Francisco pub** (992 (8, 14)). GIVE the letters to **Nathaniel Johanssan**: he gives the **MAPS OF EGYPT**.
   - STUDY them: *"Once inside the lower level of the tomb, to burial chamber — 8 paces north from stairs, 1 pace west."*
   - The official cluebook says 10 paces; the game's own text and dig table say 8.
9. Optional: the San Francisco mines (maps 1, 3, 4, 6, 7, all dark) allow gold digging. **Claude Brumford** in the pub pays £5,000 for the Tin Juggernaut blueprints (§5.10).

### 5.3 Egypt and Tutankhamen's tomb

![Egypt](maps/Space1889/06-earth-egypt.svg)

10. Cross to **Egypt** at 100 (68, 69). The city has a market (13, 27) and an archaeologist (17, 36). The museum is map 1, door at (20, 17). The **false tomb** is map 4, stairs at (41, 15), near the lower-left wall.
11. **False tomb** (maps 154 and 155, dark). Light a lamp, blast the walls with dynamite (your engineer sets the charge) and fight the German expedition.
    - **Ansgaar Wuenschell** (around 155 (4, 3)) drops a **PAPER**: *"Dug and found false tomb. Real tomb still hidden. 14 paces directly south — from Eye of the Desert."*
    - A **HENCHMAN** (around 155 (2, 26)) drops the **KEY** with the pharaoh key ring. You need it for the museum.
    - Henchmen also drop dynamite.
12. On the Egypt map find the **Eye of the Desert**, a sand formation (green to one player's eye) in the north-east. Count 14 paces south, to **150 (37, 49)**, and USE a shovel. Stairs open into Tutankhamen's tomb (156).
13. Go down to the lower level (157). From the stairs count **8 north and 1 west**, to **157 (9, 9)**, and dig. The burial chamber (158) opens.
14. In the burial chamber, **VIEW the sarcophagus**. The scene gives the **STONE TABLET** (a solar-system map in the pharaoh's hands) and **TUTS TREASURES**. **Keep the treasures**: they sell for £10,000 at Bargaining 3, the price of a first ether flyer.
15. **Egypt museum** (151 downstairs, 153 upstairs):
    - The **KEY** opens the upstairs doors.
    - GIVE the fever serum to **Mary Kingsley** (153 (18, 25)). She tells you the Germans poisoned her and kidnapped Zoho Winiimolaak, and gives the **ALFRED C. HOBBS MESSAGE**.
    - Take the **MYCENEAN GOLD MASK** at 153 (21, 3) for Schliemann (£1,000).
    - Downstairs, the **curator** (151 (19, 31)) buys the Ruby Chalice and **Joseph Chamberlain** (151 (3, 27)) asks about Emilie Van Warren (§5.10).

### 5.4 Teotihuacan, Atlantis and Angkor

![Teotihuacan](maps/Space1889/07-earth-teotihuacan.svg)

16. Back to **New York**. **Alfred C. Hobbs** is upstairs in the Crystal Palace: door to map 3 at 120 (35, 63), then 124 (4, 52). GIVE him Mary's message for the **HOBBS LOCKPICKS**.
17. Go to **Teotihuacan** at 100 (49, 19). **Frederick Burnaby** (around 160 (17, 32)) wants news of the Red Captain Freemerchant.
18. The **west pyramid** is map 4, door at 160 (15, 12). Its doors open only while you carry the Hobbs lockpicks. Inside, an Inca guard says *the two tablets must be returned to their sacred altars.*
19. The **east pyramid** is map 3, door at 160 (15, 68).
    - The **TABLET OF SANCTUARY** lies at 163 (4, 4) and the **TABLET OF MORTALS** at 163 (4, 35), in the corner rooms.
    - **DROP** one on each altar square, **163 (13, 17)** and **163 (13, 21)**. **USE does not work.**
    - "You hear a rumbling coming from a pyramid to the west." The inner doors of map 164 open, and the Atlantis entrance appears at **160 (35, 76)**, in the south-east corner.
20. In the west pyramid's inner room take the **ATLANTIS INFO PARCHMENT** (164 (2, 18)) and a spare **WATER BREATHER** (164 (2, 20)).
21. Go to the new entrance at 160 (35, 76); the cluebook says to dynamite the barrier between the pillars if it is blocked. **Everyone USEs a water breather**, then swim through map 161 to map 167.
22. **Atlantis** (167). Find the Red Captain's remains and **VIEW** the square. The scene gives **FREEMERCHANTS ID**, **FREEMERCHANTS DIARY** and the **SCROLLS OF THE ANCIENTS**.
    - The diary reads: *"If I can discover Atlantis, the mystery in Angkor will be solved."*
    - The Atlantians turn hostile; fight or run.
23. Optional: GIVE the ID to **Burnaby** for **BURNABYS MEDAL OF HONOR**, which buys the chalice's location later (§5.10).
24. **Angkor** (100 (52, 88)) has five temples. The great altar is map 8, reached through map 3 (door at 130 (23, 44)). **VIEW the altar** with the scrolls in the party: *"…the secrets of life, wisdom, and immortality lie hidden in the bowels of the sacred companion of the Red Cyclops."* The Red Cyclops is Mars.
    - Take the **STATUE OF QUEEN WILLOW LEAF** (134 (12, 20); temple map 4, door at (19, 18)) and the **ARROW OF KAUNDINYA** (135 (2, 2); map 5, door at (19, 58)). A curator on Mercury pays £10,000 and £5,000 for them.

### 5.5 Your first ether flyer, and Mars

25. **Raise £10,000 or more.** Sell TUTS TREASURES at a pawn shop with your best haggler; at Bargaining 5 they fetch £12,000. Withdraw income from a bank into the buyer's pocket.
26. **Earth's ether port** is at 100 (46, 95), on the east coast near Angkor. Choose UPDATE FLYER the first time. Hull 1–2 with hydrogen lift is all Earth offers.
27. Save. Make your best Science character leader, carrying the Atlas and navigation equipment. USE FLYER, plot a COURSE to Mars and fly the constellations. Expect a pirate at take-off (§4.12).

![Mars](maps/Space1889/13-mars-planet-map.svg)

28. **Mars.** The ether port is at 400 (102, 48). Walk north to **Ausonia** at 400 (92, 41).
29. **Ausonia's caves** are map 4, door at 460 (18, 13), then maps 5 and 6. They are dark, full of High Martian renegades, and need dynamite.
    - Rescue **Zoho Winiimolaak** at 466 (15, 2). He gives his **travel pass (SPRITE PASSAGE)**, which lets you rent at any Martian harbor.
    - He also tells you the only way into the German headquarters is in **German uniforms, found in Venusstadt**.
    - The renegades drop **LIFTWOOD**; keep it (§9.2).

### 5.6 Venus and the German conspiracy

![Venus](maps/Space1889/21-venus-planet-map.svg)

30. **Fly to Venus.** Unequip your firearms before landing (§4.13). Buy FOUL WEATHER CLOTHING for everyone (pawn shops on Venus and Mercury stock it; Venusstadt has no pawn shop, the Thetis and Ganis Mountains do) and USE it.
    - The port is at 500 (24, 57).
    - **Venusstadt** is north at 500 (5, 47), the **Thetis Mountains** south-west at (59, 25) and the **Ganis Mountains** south-east at (62, 88).
    - Harbors: (5, 97), (6, 33), (18, 71), (45, 66), (52, 82). Rent a zeppelin.
31. **Venusstadt German warehouse** (map 1, door at 520 (16, 54)). The guards shoot.
    - **Ghille** (around 521 (14, 6)) takes a bribe of about £50 (BUY → INFO) and points you to **Simon O'Rourke**.
    - O'Rourke (around 521 (21, 7)), for another £50, names **Oberst Hans Kurt at Fort Bismarck** as the mastermind.
    - Take **GERMAN UNIFORMS** from the uniform room: ten lie at 521 rows 2–6, columns 33–37. Take one per character. They weigh 30 lb each.
32. **Thetis Mountains** (510). **Fort Bismarck** is map 1, door at 510 (14, 49).
    - **Every character must have a uniform in use** (USE it). One Let's Play needed to equip every uniform carried, so do not carry spares into the fort.
    - Kill **Oberst Hans Kurt** (511 (3, 6)) for the **GERMAN HQ PASS**.

### 5.7 Back to Mars: von Gruber, Hattabranx and the Worm Cult

33. **Syrtis Major** is at 400 (59, 62). With the travel pass, rent a **sand boat** at the city's harbor (430 (15, 11) or (30, 23)) and cross to the **German headquarters**: map 4, door at 430 (13, 12).
    - In uniform, climb through 434 and 435 to the third floor. The HQ pass opens map 436's doors.
    - **Baron Hasso von Gruber** (436 (6, 23)) sees through the disguise and boasts of the liftwood monopoly. He and his bodyguard carry a heavy revolver and a Gatling gun; one Let's Play needed two reloads.
    - Kill him for the **CASTLE KEY**. All the guards turn hostile afterwards.
34. **Boreo Syrtis** (400 (18, 8)). King Hattabranx's palace is map 1 (door at 470 (12, 51)), and his rooms are map 8 (478), opened by the castle key. Kill **King Hattabranx** (478 (4, 35)) for the **WORM CULT KEY**. Both the CRPG Addict and the Let's Play needed hints at the next step.
35. **Moab** (400 (44, 11)). The old Martian **Teegok Quuglaani** wanders near 420 (18, 17). TALK: he hands over the **WORM CULT MAP** and warns that the cult's god *"only speaks to those who can prove they know the language of the Ancients."*
    - STUDY the map: an X in the south-west of Boreo Syrtis, and a star at the mouth of a beetle *"twelve paces south of an inn."*
36. In **Boreo Syrtis** dig at **470 (32, 36)**, twelve paces south of the inn. The cult's hidden entrance opens. The Worm Cult key opens the doors of map 473.

    ![Boreo Syrtis](maps/Space1889/20-mars-boreo-syrtis.svg)

37. On the lowest level (474) find **Kleuht Na Vriss** (474 (19, 34)) and GIVE him the **SCROLLS OF THE ANCIENTS**.
    - He reveals himself as an alien from Europa, stranded since his ship crashed on Luna and later kidnapped by Martian pirates.
    - He asks you to take his emerald to his friend Professor Tereshkova on Luna.
    - **TAKE THE EMERALD**; it is left on the floor at your feet.

### 5.8 The Whisperdeath, Luna, Mercury and Europa

38. **Take off from Mars.** The Ether Rogue cloudship **Whisperdeath** now waits over Mars.
    - **Do not destroy it.** Get alongside, **LINK** and **BOARD**.
    - It runs: the CRPG Addict could not catch it until he had spent about £62,500 on engine and speed. One Let's Play, richer, caught it easily.
39. Aboard (610), fight or run past the rogues to the cell and talk to **Thomas Alva Edison** (around 610 (12, 4)).
    - He explains that beyond the asteroid belt you would need a propeller of some resilient substance, a fuel such as **ammonia**, and a **six-foot glow crystal** from Mercury.
    - **From now on ether ports load those fuels.**
40. **Luna.** The port is at 200 (3, 5) and the cave entrance at 200 (7, 4).
    - The cave's doors (210) open only while you carry **THE EMERALD**.
    - **Professor Vladimir Tereshkova** (210 (45, 33)) is hostile until you GIVE him the emerald. Then he gives Kleuht's **PROPELLER**.
    - The Bloodrunner pirate here is an easy kill (Let's Play).
41. **Mercury.** The port is at 300 (3, 80).
    - Walk the **banks of the World River** pressing **T** until you find the giant **GLOW CRYSTAL**. That is how the CRPG Addict found it; the manual says glow crystals lie along the left bank.
    - Then take a zeppelin from a riverside harbor to **Princess Christiana** (300 (31, 74)).
42. **Princess Christiana mines.** Map 1, door at 310 (25, 50), then 313 and 314; all dark.
    - On the lowest level (**314**), each dig has a 50% chance of turning up **AMMONIA**.
    - The mine boss, Professor Wisniewski, is hostile and carries the Tin Juggernaut blueprints.
43. At any ether port **UPDATE FLYER** and choose the **Saurian propeller**. The port loads the AMMONIA and GLOW CRYSTAL from your packs.
44. Plot a course outward. The belt no longer stops you. Fly to **Jupiter**, in the top-right corner of the space chart (rows 2–4, columns 116–118).
    - The **Europa** sequence plays: a dead Saurian city, and a message that the Saurians retreated into a **hollow Earth** whose entrance is hidden at the **North Pole**.

### 5.9 Inner Earth and the ending

45. Return to Earth. The **Inner Earth entrance** now exists at **100 (2, 52)**, at the top of the Earth map. It is not there before Europa. The harbor at 100 (8, 54) is the nearest; a zeppelin takes you north.
46. **Inner Earth** (170) is a large maze of friendly Saurian sentries ("You must see Eoger Luirv").
    - Eoger Luirv stands near **170 (47, 95)**.
    - The Let's Play blasted through walls with dynamite and found the goal in a room that looked different behind a wall.
    - Meet him for the ending: the Saurians have guided humanity's great minds for ages, and your party's reward is immortality through rebirth.

**Key items at a glance.**

| Item | Where | Used for |
|---|---|---|
| LONDON REPORT | Claus von Schmelling, London streets (£2,000 or ROB) | Hans Ogleby, New York inn |
| FEVER SERUM | Dr Maxwell Raven, London inn (£50) | Mary Kingsley, Egypt museum 153 |
| LETTERS OF INTRODUCTION | Hans Ogleby | Nathaniel Johanssan, San Francisco pub |
| MAPS OF EGYPT | Johanssan | Dig 157 (9, 9) |
| PAPER | Ansgaar Wuenschell, false tomb 155 | Dig 150 (37, 49) |
| KEY (pharaoh ring) | A henchman, false tomb 155 | Egypt museum doors 153 |
| STONE TABLET, TUTS TREASURES | VIEW sarcophagus, 158 | Clue; £10,000 |
| ALFRED C. HOBBS MESSAGE | Mary Kingsley | Alfred C. Hobbs, New York 124 |
| HOBBS LOCKPICKS | Hobbs | West pyramid doors, 164 |
| TABLETS OF SANCTUARY / MORTALS | East pyramid 163 | DROP on 163 (13, 17) and (13, 21) |
| WATER BREATHER × 5 | Alchemist (New York, San Francisco, or the Earth map) | Swimming to Atlantis |
| SCROLLS OF THE ANCIENTS, DIARY, ID | VIEW the Red Captain, Atlantis 167 | Angkor altar; Kleuht; Burnaby |
| Ether flyer | Earth's ether port, 100 (46, 95) | Space travel |
| SPRITE PASSAGE (travel pass) | Zoho, Ausonia caves 466 | Renting on Mars, including the sand boat |
| GERMAN UNIFORMS | Venusstadt warehouse 521 | Fort Bismarck; German HQ |
| GERMAN HQ PASS | Oberst Hans Kurt, 511 | Doors of 436 |
| CASTLE KEY | Baron von Gruber, 436 | Doors of 478 |
| WORM CULT KEY | King Hattabranx, 478 | Doors of 473 |
| WORM CULT MAP | Teegok Quuglaani, Moab | Dig 470 (32, 36) |
| THE EMERALD | Kleuht Na Vriss, 474 | Luna cave doors; Tereshkova |
| PROPELLER | Tereshkova, Luna 210 | Saurian propeller |
| GLOW CRYSTAL | World River banks, Mercury | Fuel |
| AMMONIA | Dig in Princess Christiana mine 314 | Fuel |

### 5.10 Side quests

Rewards are from the game's NPC data. "+1 skill" lessons are, per the CRPG Addict, a one-point raise.

| Quest | Giver (where) | What to do | Reward |
|---|---|---|---|
| Jack the Ripper | Chief Inspector Doyle, London (27, 25) | Kill Jack the Ripper (London (17, 40)); GIVE Doyle the SCALPEL | £2,000 |
| Homer's proof | Heinrich Schliemann, London museum 113 (7, 4) | MYCENEAN GOLD MASK from the Egypt museum, 153 (21, 3) | £1,000 |
| The ruby chalice | Egypt museum curator, 151 (19, 31) | Give Burnaby's Medal of Honor to **Herr Franz Wortmann** (Thetis Mountains inn) for the location; dig **5 paces east of the Prophet Kazakhstan's tomb**, in Silbury Hill's lowest catacomb, **115 (15, 11)** | £10,000 |
| Burnaby's medal | Frederick Burnaby, Teotihuacan (17, 32) | FREEMERCHANTS ID from Atlantis | BURNABYS MEDAL OF HONOR |
| Stonehenge | — | Dig at **London 110 (30, 61)** on a day divisible by 30; the sun shows on the square that day | GOLD SHIELD (protection 3; the best shield in the game) |
| Galileo's telescope | Sir Norman Lockyer, Ganis Mountains (30, 38) | He swaps the GOLD SHIELD for GALILEOS TELESCOPE; Sir Alec Lifeson (Princess Christiana museum, 318) declares it a fake | Nothing; a joke. Keep the shield |
| Emilie Van Warren | Joseph Chamberlain, Egypt museum 151 (3, 27) | In Syrtis Major's moor (431), from the cave entrance walk 1 N, 1 W, 8 N, 14 E, 10 S, 6 E, 3 N and dig: **431 (18, 23)**. Rescue Emilie in the Lurkers' lair (433); she gives an ORCHID | £1,000 from Chamberlain for the ORCHID |
| Aubochon's cane | Witch Doctor Kur, Moerus Lacus map 7 (6, 15) | The She-Devil of the Desert (Mars map (77, 91)) gives the TALISMAN OF MANGLI DESH, which opens Aubochon palace 414. Kill the Prince (415) for the STEPPE TIGER BONE CANE | **+1 Medicine** from Kur. **Do not** give the cane to Murlark in Aubochon: he is a traitor and gives nothing |
| Prince Jharmook's crown | Prince Jharmook, Ausonia map 1 (18, 27) | Kraaghar Rithall (Moab map 5 (2, 13)) gives the SKRILL PASS. Take the CROWN from the middle of the Skrill Arena, 437 (2, 10) | £12,750 |
| Canal Keepers / Seldon | Miskiita Chkya, Gaaryan map 6 (2, 10) | Kill Volaace Zeenkeer (Ausonia map 7 (8, 11)) for VOLAACES BIBLE. GIVE it to Glaar Skuguu (Gaaryan 453) for PRIEST ROBES, which open 454. Eakijiss Grouvir (454) hands over the AMULET OF SELDON | £12,750 from Miskiita, or £10,000 from Herr Carl Hoffman (Ganis Mountains map 6) |
| Martian unification | Kai Urukta, Syrtis Major map 8 (5, 3) | Carry bajuys: Kai's to Lopkan (Moerus Lacus 3); Lopkan's to Karkem Kubla (Aubochon 3); Karkem's to Ucuz Yuni (Moab 6); Ucuz's to Photho Nhe (Boreo Syrtis 6); Photho's back to Kai. **Do not** give it to Tycuss Nhe (Gaaryan 5) | **+1 Observation** |
| Toruk's son | Toruk the Loyal, Mars map (40, 3) | His bajuy to Zaturo the Champion (Aubochon (30, 32)) for a TALISMAN. TALISMAN to Fazuck the Healer (Moerus Lacus 4) for a seal. Seal to Mynosii Aalum (Boreo Syrtis 7) for INCENSE. INCENSE to Fazuck. Kill the **Sandwing** (Mars map (2, 46)) for its VENOM; venom to Fazuck for the blessed TALISMAN; take it to Toruk | Toruk's healing TALISMAN. USE heals the whole party (§9.2) |
| Liftwood poachers | Jekuyaz, Aubochon map 6 (8, 16) | Kill the liftwood poachers on the Mars map and bring a POACHERS ID | Information: Hattabranx is in league with the Germans. They also drop LIFTWOOD (§9.2) |
| Merchant ship blueprints | Samon Khuratta, Boreo Syrtis (17, 51) | MERCHANT SHIP BLUEPRINTS from James Alexander Grimes, London pub (£200) | **+1 Bargaining** |
| Bison hide | Althar of Thalia, Moerus Lacus (18, 30) | Kill an American bison on the Earth map (around (24–35, 14–28)). The Indians who roam there warn that their tribes forbid it | **+1 Close Combat** |
| Skill teachers (Venus) | Phineas T. Barnum, Venusstadt map 4 | LOCKPICK | +1 Theatrics |
|  | Buffalo Bill Cody, Venusstadt map 6 | LEVER ACTION RIFLE | +1 Marksmanship |
|  | Robert Edwin Perry, Thetis Mountains pub | BREECH LOADING CARBINE | +1 Leadership |
|  | Grigori Rasputin, Thetis Mountains map 7 | BOLT ACTION RIFLE | +1 Stealth |
|  | Guglielmo Marconi, Ganis Mountains pub | MINERAL DETECTOR (a 1,000 lb monster sold on Earth) | +1 Engineering |
| Skill teacher (Earth) | Dr Vincent Buembats, New York Army HQ 128 | DOCTORS BAG | +1 Medicine |
| Angkor treasures | Jonathan Wilson, Princess Christiana museum 318 | ARROW OF KAUNDINYA; STATUE OF QUEEN WILLOW LEAF (Angkor 134/135); SWORD OF URIAH TU (Aubochon map 8, 418 (20, 3)) | £5,000; £10,000; £7,500 |
| Japanese cipher | Hirakaya Nakimatura, Princess Christiana museum 318 | STATUE OF GARUDA for a CIPHER BOOK; Pai Mi Suun in Angkor (8, 54) buys the book. The official cluebook says the statue "is hidden in one of the temples in Angkor", but no copy is placed in Angkor's maps or dropped by anyone in the game data, so it may be unobtainable in this version | £500 |
| Tin conspiracy | Claude Brumford, San Francisco pub | TIN JUGGERNAUT BLUEPRINTS from Professor Wisniewski, Princess Christiana mine 314 (33, 5) | £5,000 |
| Shakespeare | Jules Verne, Moab map 7 | The Governor of Venusstadt (map 5) has the SHAKESPEARIAN WORKS. Verne reads them and returns them; sell them to the **London** museum curator (113 (32, 3)) | £6,000 |
| Life under the sands | Dr Gregory Fairbanks, Moab (6, 72) | Dig at Moab **420 (16, 29)** ("the tail of the scorpion in the south-west") into the lost city (421–424) and bring a GIANT MUSHROOM | £500 |
| Bogweed | Frank Chadwick, New York inn | BOGWEED: six lie in Venusstadt map 8 (528) | £1,000, then £1,500, £750, £500 for further ones |
| Shell glands | Giorgio Polo, New York Crystal Palace 123 | SHELL GLANDs from giant crabs on Mercury's surface | £1,000, £1,500, £2,000, £500 |
| Steppe tiger hide | Thomas Elias Grimes, Teotihuacan pub | A STEPPE TIGER HIDE (dropped by steppe tigers and by Skar and Klaah, all on the Mars map) | £2,500 |
| Glowing fungus | Cyrus Grant, Angkor map 1 (14, 9) | GLOWING YELLOW FUNGUS: seven lie in Luna's cave | £400 |
| Moon-Man war mask | Naporrow Bing, Luna cave (4, 29) | MOON-MAN WAR MASK. The official cluebook only says Bing "lost" it; no copy is placed or dropped in the game data, so this quest may not be completable | ELECTRIC LAMP |
| Oma Jolima | Botanist, Thetis Mountains map 4 | OMA JOLIMA flowers: six grow on the Venus planet map, around rows 10–15, columns 72–87 | £100–£200 each |
| Transparent aluminum | Captain Cooper (New York Army HQ) talks of it; Officer Marcus Rowland, New York 121, sells the formula for £12,750 | Sell it to Ralax (Thetis Mountains (39, 6), £7,500) or Kaaraahn Kaashneek (Boreo Syrtis inn, £5,000). Buying it loses money; the cluebook suggests stealing it instead | £7,500 at best |
| Ravachol | General Andre Foucard, Angkor (31, 31) | Foucard wants proof that Ravachol is dead (official cluebook). Ravachol the Anarchist (San Francisco inn) carries RAVACHOLS WATCH, which he drops (kill him for it); he will also sell information for a bribe of about £20 | None in the data: Foucard's record asks for the watch but lists no reward |
| Martian merchants | Merchants in New York's Crystal Palace and most Martian cities | LIFTWOOD, GUMME, FIRE JEWELS, SPICE, BOGWEED, OIL (tin ore), MOON-MEN MEDALLION | £50–£350 per item, falling with each sale |

Two notes:

- Herr Carl Hoffman (Ganis Mountains) wants the **Amulet of Seldon**, not Burnaby's medal as the cluebook and some guides say. **Herr Franz Wortmann** in the Thetis Mountains inn takes the medal and tells you where the chalice is.
- Jonathan Wilson wants the **Statue of Queen Willow Leaf**, not the Garuda statue.

**Locked doors** are in §7.8, and the scripted dig and drop squares in §7.9.

---

## 6. Maps

**Provenance.** Every map below was decoded from the game's own map files (`A.SYS`, `B.SYS`). The SET, NPC and description files supply the labels, and `M.EXE` supplies the walkability, door and scripted-spot tables. The trainer's decoder reproduces all 144 maps exactly, and its London render matches a Python reference decoder pixel for pixel. The drawings are schematics in flat colours; no game artwork is included.

**Legend (SVG maps):**

| Colour | Meaning |
|---|---|
| pale | walkable |
| dark | walls, buildings, trees and rock |
| blue | water |
| brown | doors |
| gold | exits |
| teal | shops and services |
| orange | stairs and entrances to other maps |
| purple | scripted dig and drop spots |
| pink | entrances a story event reveals (Inner Earth on the Earth map, Atlantis on the Teotihuacan map) |
| red dots | NPCs, at their starting positions; many wander |

The SVGs show positions and names as tooltips when opened in a browser. The trainer's own PNG versions, linked in the tables below, carry rulers every ten squares and cover every sub-level.

How maps connect:

- City maps (map 0 of an area) are left by walking off the edge.
- Other maps are left through an EXIT sign or the stairs.
- The pub (992) and inn (999) interiors are the same in every city, but their NPCs belong to the city you are in.

### 6.1 Earth

![Earth (planet map 100)](maps/Space1889/01-earth-planet-map.svg)

Earth planet map (100 × 108):

| What | Positions |
|---|---|
| Cities | San Francisco (31, 15); New York (40, 33); London (43, 61); Teotihuacan (49, 19); Angkor (52, 88); Egypt (69, 69) |
| Ether port | (46, 95) |
| Banks | (17, 76), (41, 16), (57, 75) |
| Alchemists | (29, 33), (98, 25) |
| Harbors | (8, 54), (16, 88), (32, 7), (37, 37), (41, 49), (47, 55), (54, 25), (61, 62), (64, 96), (95, 74) |
| Inner Earth entrance | (2, 52), after Europa |

![London (110)](maps/Space1889/02-earth-london.svg)
![New York (120)](maps/Space1889/03-earth-new-york.svg)
![Angkor (130)](maps/Space1889/04-earth-angkor.svg)
![San Francisco (140)](maps/Space1889/05-earth-san-francisco.svg)
![Egypt (150)](maps/Space1889/06-earth-egypt.svg)
![Teotihuacan (160)](maps/Space1889/07-earth-teotihuacan.svg)
![Inner Earth (170)](maps/Space1889/08-earth-inner-earth.svg)

### 6.2 Luna and Mercury

![Luna (200)](maps/Space1889/09-luna-planet-map.svg)
![Luna, A Cave (210)](maps/Space1889/10-luna-a-cave.svg)
![Mercury (300)](maps/Space1889/11-mercury-planet-map.svg)
![Princess Christiana (310)](maps/Space1889/12-mercury-princess-christiana.svg)

### 6.3 Mars

![Mars (400)](maps/Space1889/13-mars-planet-map.svg)

Mars planet map (100 × 108):

| What | Positions |
|---|---|
| Cities | Boreo Syrtis (18, 8); Aubochon (33, 60); Moab (44, 11); Syrtis Major (59, 62); Moerus Lacus (60, 32); Ausonia (92, 41); Gaaryan (101, 8) |
| Ether port | (102, 48) |
| Harbors | (12, 52), (35, 98), (70, 49), (100, 76) |

![Aubochon (410)](maps/Space1889/14-mars-aubochon.svg)
![Moab (420)](maps/Space1889/15-mars-moab.svg)
![Syrtis Major (430)](maps/Space1889/16-mars-syrtis-major.svg)
![Moerus Lacus (440)](maps/Space1889/17-mars-moerus-lacus.svg)
![Gaaryan (450)](maps/Space1889/18-mars-gaaryan.svg)
![Ausonia (460)](maps/Space1889/19-mars-ausonia.svg)
![Boreo Syrtis (470)](maps/Space1889/20-mars-boreo-syrtis.svg)

### 6.4 Venus

![Venus (500)](maps/Space1889/21-venus-planet-map.svg)
![Thetis Mountains (510)](maps/Space1889/22-venus-thetis-mountains.svg)
![Venusstadt (520)](maps/Space1889/23-venus-venusstadt.svg)
![Ganis Mountains (530)](maps/Space1889/24-venus-ganis-mountains.svg)

### 6.5 Ships

These are the decks you fight on after boarding. The Whisperdeath is the one the plot needs.

![Whisperdeath (610)](maps/Space1889/25-ship-whisperdeath.svg)
![Bloodrunner (620)](maps/Space1889/26-ship-bloodrunner.svg)
![Aphid (630)](maps/Space1889/27-ship-aphid.svg)
![Hullcutter (640)](maps/Space1889/28-ship-hullcutter.svg)
![Dauntless (650)](maps/Space1889/29-ship-dauntless.svg)
![Hamburg (660)](maps/Space1889/30-ship-hamburg.svg)
![Smallbird (670)](maps/Space1889/31-ship-smallbird.svg)

### 6.6 Every map, with rulers

The PNG schematics live in the trainer's folder. "Dark" maps need a lamp in use.

| Map | Place | Notes |
|---|---|---|
| [110](../Space1889Trainer/docs/maps/map-110.png) · [111](../Space1889Trainer/docs/maps/map-111.png) · [113](../Space1889Trainer/docs/maps/map-113.png) · [114](../Space1889Trainer/docs/maps/map-114.png) · [115](../Space1889Trainer/docs/maps/map-115.png) | London: streets, Silbury Hill 1 (dark), museum, Silbury Hill 2 and 3 (dark) | Chalice dig at 115 (15, 11) |
| [120](../Space1889Trainer/docs/maps/map-120.png) · [121](../Space1889Trainer/docs/maps/map-121.png) · [123](../Space1889Trainer/docs/maps/map-123.png) · [124](../Space1889Trainer/docs/maps/map-124.png) · [128](../Space1889Trainer/docs/maps/map-128.png) | New York: streets, map 1, Crystal Palace (two floors), Army HQ | Hobbs in 124 |
| [130](../Space1889Trainer/docs/maps/map-130.png) · [131](../Space1889Trainer/docs/maps/map-131.png) · [133](../Space1889Trainer/docs/maps/map-133.png) · [134](../Space1889Trainer/docs/maps/map-134.png) · [135](../Space1889Trainer/docs/maps/map-135.png) · [136](../Space1889Trainer/docs/maps/map-136.png) · [137](../Space1889Trainer/docs/maps/map-137.png) · [138](../Space1889Trainer/docs/maps/map-138.png) | Angkor: city and temples | Altar in 138 |
| [140](../Space1889Trainer/docs/maps/map-140.png) · [141](../Space1889Trainer/docs/maps/map-141.png) · [143](../Space1889Trainer/docs/maps/map-143.png) · [144](../Space1889Trainer/docs/maps/map-144.png) · [146](../Space1889Trainer/docs/maps/map-146.png) · [147](../Space1889Trainer/docs/maps/map-147.png) | San Francisco: city and mines (all dark) | Gold digging in the mines |
| [150](../Space1889Trainer/docs/maps/map-150.png) · [151](../Space1889Trainer/docs/maps/map-151.png) · [153](../Space1889Trainer/docs/maps/map-153.png) · [154](../Space1889Trainer/docs/maps/map-154.png) · [155](../Space1889Trainer/docs/maps/map-155.png) · [156](../Space1889Trainer/docs/maps/map-156.png) · [157](../Space1889Trainer/docs/maps/map-157.png) · [158](../Space1889Trainer/docs/maps/map-158.png) | Egypt: city, museum (two floors), false tomb (dark), Tutankhamen's tomb (156 dark), lower level, burial chamber | Digs at 150 (37, 49) and 157 (9, 9) |
| [160](../Space1889Trainer/docs/maps/map-160.png) · [161](../Space1889Trainer/docs/maps/map-161.png) · [163](../Space1889Trainer/docs/maps/map-163.png) · [164](../Space1889Trainer/docs/maps/map-164.png) · [165](../Space1889Trainer/docs/maps/map-165.png) · [166](../Space1889Trainer/docs/maps/map-166.png) · [167](../Space1889Trainer/docs/maps/map-167.png) | Teotihuacan: city, Atlantis (161, 167), east pyramid (163), west pyramid (164), maps 5–6 | Altars in 163 |
| [170](../Space1889Trainer/docs/maps/map-170.png) | Inner Earth | Eoger Luirv near (47, 95) |
| [200](../Space1889Trainer/docs/maps/map-200.png) · [210](../Space1889Trainer/docs/maps/map-210.png) | Luna, A Cave | Tereshkova (45, 33) |
| [300](../Space1889Trainer/docs/maps/map-300.png) · [310](../Space1889Trainer/docs/maps/map-310.png) · [311](../Space1889Trainer/docs/maps/map-311.png) · [313](../Space1889Trainer/docs/maps/map-313.png) · [314](../Space1889Trainer/docs/maps/map-314.png) · [315](../Space1889Trainer/docs/maps/map-315.png) · [316](../Space1889Trainer/docs/maps/map-316.png) · [317](../Space1889Trainer/docs/maps/map-317.png) · [318](../Space1889Trainer/docs/maps/map-318.png) | Mercury, Princess Christiana, mines 311–317 (dark), museum 318 | Ammonia in 314 |
| [400](../Space1889Trainer/docs/maps/map-400.png) | Mars planet map | |
| [410](../Space1889Trainer/docs/maps/map-410.png) · [411](../Space1889Trainer/docs/maps/map-411.png) · [413](../Space1889Trainer/docs/maps/map-413.png) · [414](../Space1889Trainer/docs/maps/map-414.png) · [415](../Space1889Trainer/docs/maps/map-415.png) · [416](../Space1889Trainer/docs/maps/map-416.png) · [417](../Space1889Trainer/docs/maps/map-417.png) · [418](../Space1889Trainer/docs/maps/map-418.png) | Aubochon: city, palace (411, 414, 415), Uriah Tu's tomb (418) | |
| [420](../Space1889Trainer/docs/maps/map-420.png) · [421](../Space1889Trainer/docs/maps/map-421.png) · [423](../Space1889Trainer/docs/maps/map-423.png) · [424](../Space1889Trainer/docs/maps/map-424.png) · [425](../Space1889Trainer/docs/maps/map-425.png) · [426](../Space1889Trainer/docs/maps/map-426.png) · [427](../Space1889Trainer/docs/maps/map-427.png) · [428](../Space1889Trainer/docs/maps/map-428.png) | Moab: city, lost city (421–424), maps 5–8 | Lost-city dig at 420 (16, 29) |
| [430](../Space1889Trainer/docs/maps/map-430.png) · [431](../Space1889Trainer/docs/maps/map-431.png) · [433](../Space1889Trainer/docs/maps/map-433.png) · [434](../Space1889Trainer/docs/maps/map-434.png) · [435](../Space1889Trainer/docs/maps/map-435.png) · [436](../Space1889Trainer/docs/maps/map-436.png) · [437](../Space1889Trainer/docs/maps/map-437.png) · [438](../Space1889Trainer/docs/maps/map-438.png) | Syrtis Major: city, moor (431), Lurkers' lair (433), German HQ (434–436), Skrill Arena (437), map 8 | Lair dig at 431 (18, 23) |
| [440](../Space1889Trainer/docs/maps/map-440.png) · [441](../Space1889Trainer/docs/maps/map-441.png) · [443](../Space1889Trainer/docs/maps/map-443.png) · [444](../Space1889Trainer/docs/maps/map-444.png) · [445](../Space1889Trainer/docs/maps/map-445.png) · [446](../Space1889Trainer/docs/maps/map-446.png) · [447](../Space1889Trainer/docs/maps/map-447.png) · [448](../Space1889Trainer/docs/maps/map-448.png) | Moerus Lacus: city, maps 1–8 (446 is the Canal Keepers' temple) | |
| [450](../Space1889Trainer/docs/maps/map-450.png) · [451](../Space1889Trainer/docs/maps/map-451.png) · [453](../Space1889Trainer/docs/maps/map-453.png) · [454](../Space1889Trainer/docs/maps/map-454.png) · [455](../Space1889Trainer/docs/maps/map-455.png) · [456](../Space1889Trainer/docs/maps/map-456.png) · [457](../Space1889Trainer/docs/maps/map-457.png) · [458](../Space1889Trainer/docs/maps/map-458.png) | Gaaryan: city, maps 1–8 | |
| [460](../Space1889Trainer/docs/maps/map-460.png) · [461](../Space1889Trainer/docs/maps/map-461.png) · [463](../Space1889Trainer/docs/maps/map-463.png) · [464](../Space1889Trainer/docs/maps/map-464.png) · [465](../Space1889Trainer/docs/maps/map-465.png) · [466](../Space1889Trainer/docs/maps/map-466.png) · [467](../Space1889Trainer/docs/maps/map-467.png) · [468](../Space1889Trainer/docs/maps/map-468.png) | Ausonia: city, palace (461), caves 464–466 (dark) | Zoho in 466 |
| [470](../Space1889Trainer/docs/maps/map-470.png) · [471](../Space1889Trainer/docs/maps/map-471.png) · [473](../Space1889Trainer/docs/maps/map-473.png) · [474](../Space1889Trainer/docs/maps/map-474.png) · [475](../Space1889Trainer/docs/maps/map-475.png) · [476](../Space1889Trainer/docs/maps/map-476.png) · [477](../Space1889Trainer/docs/maps/map-477.png) · [478](../Space1889Trainer/docs/maps/map-478.png) | Boreo Syrtis: city, palace (471, 478), Worm Cult (473–474) | Cult dig at 470 (32, 36) |
| [500](../Space1889Trainer/docs/maps/map-500.png) | Venus planet map | |
| [510](../Space1889Trainer/docs/maps/map-510.png) · [511](../Space1889Trainer/docs/maps/map-511.png) · [513](../Space1889Trainer/docs/maps/map-513.png) · [514](../Space1889Trainer/docs/maps/map-514.png) · [515](../Space1889Trainer/docs/maps/map-515.png) · [516](../Space1889Trainer/docs/maps/map-516.png) · [517](../Space1889Trainer/docs/maps/map-517.png) · [518](../Space1889Trainer/docs/maps/map-518.png) | Thetis Mountains: city, Fort Bismarck (511), maps 3–8 | |
| [520](../Space1889Trainer/docs/maps/map-520.png) · [521](../Space1889Trainer/docs/maps/map-521.png) · [523](../Space1889Trainer/docs/maps/map-523.png) · [524](../Space1889Trainer/docs/maps/map-524.png) · [525](../Space1889Trainer/docs/maps/map-525.png) · [526](../Space1889Trainer/docs/maps/map-526.png) · [527](../Space1889Trainer/docs/maps/map-527.png) · [528](../Space1889Trainer/docs/maps/map-528.png) | Venusstadt: city, German warehouse (521), prison (523), governor's mansion (525), bogweed cave (528) | |
| [530](../Space1889Trainer/docs/maps/map-530.png) · [531](../Space1889Trainer/docs/maps/map-531.png) · [533](../Space1889Trainer/docs/maps/map-533.png) · [534](../Space1889Trainer/docs/maps/map-534.png) · [535](../Space1889Trainer/docs/maps/map-535.png) · [536](../Space1889Trainer/docs/maps/map-536.png) · [537](../Space1889Trainer/docs/maps/map-537.png) · [538](../Space1889Trainer/docs/maps/map-538.png) | Ganis Mountains: city, maps 1–8 | |
| [610](../Space1889Trainer/docs/maps/map-610.png) – [670](../Space1889Trainer/docs/maps/map-670.png) | Ships: Whisperdeath, Bloodrunner, Aphid, Hullcutter, Dauntless, Hamburg, Smallbird | |
| [992](../Space1889Trainer/docs/maps/map-992.png) · [999](../Space1889Trainer/docs/maps/map-999.png) | Pub and inn interiors (all cities) | |

The space chart (120 × 120) is not drawn, because its planets orbit and their positions are computed in flight. Europa's trigger is fixed at rows 2–4, columns 116–118.

---

## 7. Reference

All prices are base (Bargaining 3) prices from the game's `ITEMS.DAT`; see §4.4 for the Bargaining adjustment. Where the manual's price list disagrees, the data wins: for example, LOCKPICK 1s rather than the manual's 18s; WATER BREATHER 12s rather than £12; MINERAL DETECTOR £180 16s weighing 1,000 lb.

### 7.1 Firearms

"Shots" is shots per load: 1 means a single-shot weapon. "Dmg" is hit points removed (most NPCs have 10), before the ammunition bonus. "STR" is the minimum Strength before to-hit suffers. "Shops" lists the planets that sell it.

| Weapon | Type | Price | Weight (lb) | Shots | Reload (turns) | Dmg | STR | Range | Shops |
|---|---|---|---:|---:|---:|---:|---:|---:|---|
| SINGLE BARREL | Pistol | 8s | 1 | 1 | 1 | 2 | 2 | 15 | Earth, Mars |
| LIGHT REVOLVER | Pistol | 10s | 1.5 | 6 | 3 | 1 | 1 | 10 | Earth, Mars |
| HEAVY REVOLVER | Pistol | £2 | 2 | 6 | 3 | 1 | 2 | 15 | Earth, Mars |
| LT. MULTI BARREL PISTOL | Pistol | £1 | 0.7 | 2 | 2 | 1 | 1 | 5 | Earth, Mars |
| HVY. MULTI BARREL PISTOL | Pistol | £1 | 2 | 4 | 2 | 2 | 2 | 15 | Earth, Mars |
| BOLT ACTION RIFLE (LM) | Rifle | £2 | 9 | 8 | 4 | 2 | 3 | 120 | Earth, Mars |
| BOLT ACTION CARBINE (LM) | Rifle | £2 6s | 8 | 8 | 4 | 2 | 2 | 90 | Earth, Mars |
| BOLT ACTION RIFLE | Rifle | £2 | 9 | 5 | 5 | 2 | 3 | 120 | Earth, Mars |
| BOLT ACTION CARBINE | Rifle | £1 6s | 8 | 5 | 5 | 2 | 2 | 90 | Earth, Mars |
| LEVER ACTION RIFLE | Rifle | £2 2s 6d | 9 | 12 | 3 | 1 | 2 | 75 | Earth, Mars |
| LEVER ACTION CARBINE | Rifle | £2 | 8 | 6 | 3 | 1 | 1 | 45 | Earth, Mars |
| BREECH LOADING RIFLE | Rifle | £2 | 8 | 1 | 1 | 2 | 3 | 90 | Earth, Mars |
| BREECH LOADING CARBINE | Rifle | £1 18s | 7.5 | 1 | 1 | 2 | 2 | 60 | Earth, Mars |
| MUZZLE LOADING RIFLE | Rifle | 8s | 7 | 1 | 3 | 2 | 3 | 75 | Earth, Mars |
| MUZZLE LOADING CARBINE | Rifle | 6s | 6 | 1 | 2 | 2 | 2 | 45 | Earth, Mars |
| SMOOTHBORE MUSKET | Rifle | 8s | 8 | 1 | 2 | 2 | 3 | 45 | Earth, Mars |
| SMOOTHBORE CARBINE | Rifle | 6s | 7 | 1 | 2 | 2 | 2 | 30 | Earth, Mars |
| HVY. DOUBLE RIFLE | Rifle | £10 | 10.5 | 2 | 1 | **4** | 4 | long | Earth, Mars |
| 20-GAUGE DOUBLE | Shotgun | £2 | 7 | 2 | 1 | 1 | 2 | 30 | Earth, Mars |
| 12-GAUGE DOUBLE | Shotgun | £3 | 9 | 2 | 1 | 1 | 3 | 30 | Earth, Mars |
| 12-GAUGE SCATTERGUN | Shotgun | £5 | 6 | 2 | 1 | 1 | 3 | 15 | Earth, Mars |
| 12-GAUGE LEVER ACTION | Shotgun | £5 | 9 | 5 | 2 | 1 | 3 | 30 | Earth, Mars |
| GATLING 0.50 | Machine gun | £40 | 200 | 36 | 3 | 3 | 0 | 300 | Earth, Mars |
| GATLING 1-INCH | Machine gun | £70 | 250 | 18 | 4 | 4 | 0 | 300 | Earth, Mars |
| MITRAILLEUS | Machine gun | £60 | 300 | 8 | 3 | 3 | 0 | 300 | Earth, Mars |
| GARDNER | Machine gun | £50 | 40 | 20 | 2 | 3 | 0 | 300 | Earth, Mars |
| NORDENFELT 1-BARREL | Machine gun | £20 | 15 | 15 | 2 | 3 | 0 | 300 | Earth, Mars |
| **MAXIM** | Machine gun | £150 | 40 | **50** | 2 | 3 | 0 | 300 | Earth, Mars |

**Ammunition** (1d a round): SHOT (+3 bonus), SHELL (+2), GRAPESHOT (+3), SHRAPNEL (+4). Half the bonus is added to each hit. A weapon takes one kind of ammunition, and buying a BOW AND ARROW comes with 1–40 arrows. The game's README makes no mention of ammunition being refunded when you sell a weapon, and the sale code shows none.

### 7.2 Melee and missile weapons (sold on Venus)

| Weapon | Price | Weight | Dmg | STR | Parry | Notes |
|---|---|---:|---:|---:|---:|---|
| PIKE | 2s 8d | 6 | 2 | 3 | 2 | |
| SPEAR | 1s | 2 | 2 | 3 | 3 | |
| GREAT SWORD | £10 | 6 | 1 | 3 | 4 | |
| SWORD | £2 | 2 | 1 | 3 | 4 | |
| KNIFE | 1s | 1 | 1 | 1 | 5 | |
| MACHETE | 8d | 2 | 1 | 3 | 4 | |
| CLUB | free | 3 | 1 | 3 | 2 | |
| AXE | 2s | 3 | 1 | 4 | 2 | |
| HATCHET | 6d | 1 | 2 | 2 | 3 | |
| BOW AND ARROW | £1 | 2 | 1 | 2 | — | Range 30 |
| JAVELIN | 10d | 2 | 2 | 3 | — | Range 10 |
| THROWING KNIFE | 1s | 0.5 | 1 | 2 | — | Range 5 |
| SWORD OF URIAH TU | (quest) | 12 | **3** | 4 | 3 | Found in Aubochon 418; worth £7,500 to Wilson |

### 7.3 Armour

| Armour | Price | Weight | Protection |
|---|---|---:|---:|
| DOUBLET | 1s | 2 | 1 |
| SHOULDER SCALES | 2s 6d | 2 | 1 |
| MAIL | 18s | 4 | 2 |
| BREAST PLATE | £1 | 6 | 3 |
| HELMET | £1 2s | 2 | 1 |
| SHIELD | 12s | 4 | 1 |
| GOLD SHIELD (Stonehenge) | — | 2 | 3 |

The combination of breastplate, helmet and shoulder scales is cheap and was judged the best by one Let's Play.

### 7.4 Equipment, tools and travel gear

| Item | Price | Weight | Shops | Use |
|---|---|---:|---|---|
| CONKLINS ATLAS | 1s | 0.5 | Earth | Better COURSE plotting |
| NAVIGATION EQUIPMENT | £12 | 8 | Earth | Better COURSE plotting |
| EDISONS ENCYCLOPEDIA | 1s | 1 | Earth | Reference |
| ROBBS MEDICAL COMPANION | 2s | 1 | Earth | Reference |
| DOCTORS BAG | £3 | 10 | Earth | Medicine; Buembats' lesson |
| LOCKPICK | 1s | 0 | Earth | Chests; Barnum's lesson. Breaks sometimes |
| SHOVEL | 2s | 5 | Earth, Mars | Digging |
| CAMPING OUTFIT | £2 | 80 | Earth | Rest anywhere (tent) |
| FOUL WEATHER CLOTHING | 8s | 3 | Mercury, Venus | Cancels Venus fatigue (in use) |
| ROUGH LIVING CLOTHING | £1 | 3 | Mercury, Venus, Mars | Cancels Mars fatigue (in use) |
| MINERS HAT | 8d | 0.3 | Earth, Mars | Light (in use) |
| LANTERN | 1s 5d | 2 | Earth, Mars | Light (in use) |
| ELECTRIC LAMP | — | 1 | — | Light; from Naporrow Bing (Luna) |
| ROPE | 2s | 5 | Earth, Venus, Mars | |
| GUNPOWDER | 10s | 6 | Earth, Mars | Explosive power 1 |
| DYNAMITE | 5s | 0.5 | Earth, Mars | Explosive power 2 |
| DETONITE | 10s | 1 | Earth, Mars | Explosive power 8; dangerous |

### 7.5 Inventions (alchemists)

| Item | Price | Shops | Effect |
|---|---|---|---|
| WATER BREATHER | 12s | Earth, Mars | Walk through deep water (everyone, in use) |
| ANTIBIOTIC | £3 | Earth, Mercury | Cures illness ("You do not need an antibiotic at this point" otherwise) |
| SLEEP GAS | £1 | Earth, Mercury | |
| STRENGTH ELIXER | £2 | Mercury | Refreshes a fatigued character |
| FOOD PILL | £1 | Mercury | Refreshes a fatigued character |
| MINERAL DETECTOR | £180 16s | Earth | Weighs 1,000 lb; wanted by Marconi for +Engineering |
| MADNESS POTION | — | — | +2 MENTAL; avoid |

### 7.6 Ship guns

| Gun | Price | Range | Power | Shops |
|---|---|---:|---:|---|
| 1 POUNDER HRC | £160 | 400 | 2 | Earth, Mars |
| 3 POUNDER HRC | £180 | 400 | 2 | Earth, Mars |
| 6 POUNDER HRC | £220 | 600 | 2 | Earth, Mars |
| 6 POUNDER RBL | £200 | 600 | 4 | Earth, Mars |
| 7PDR MTN HOWITZER | £200 | 600 | 4 | Earth, Mars |
| 9 POUNDER RBL | £250 | 600 | 6 | Earth, Mars |
| 12 POUNDER RBL | £300 | 600 | 8 | Earth, Mars |
| 15 POUNDER RBL | £400 | 600 | 10 | Earth, Mars |
| 20 POUNDER RBL | £500 | 600 | 12 | Earth, Mars |
| 40 POUNDER RBL | £1,000 | 800 | 14 | Earth, Mars |
| 5 INCH HOWITZER | £1,000 | 800 | 14 | Earth, Mars |
| HALE ROCKET | £5 | 600 | 16 | Earth, Mars |
| SWEEPER (Martian) | £200 | 100 | 2 | Mars |
| LIGHT GUN (Martian) | £400 | 300 | 4 | Mars |
| ROD GUN (Martian) | £800 | 400 | 4 | Mars |
| HEAVY GUN (Martian) | £1,000 | 400 | 6 | Mars |
| ROGUE (Martian) | £2,000 | 400 | 8 | Mars |

The HALE ROCKET's power-to-price ratio stands out in the data; how power turns into damage in ship combat was not established.

### 7.7 Valuable loot and who pays most

| Item | Where | Best buyer |
|---|---|---|
| TUTS TREASURES | Tutankhamen's tomb | Any pawn shop: list £10,000 |
| LIFTWOOD | Liftwood poachers (Mars map) and High Martian renegades (Ausonia caves); seven in all | Pawn shop, list £10,000 each (§9.2); merchants offer only £200–300 |
| RUBY CHALICE | Silbury Hill dig | Egypt curator £10,000 (list only £400) |
| CROWN | Skrill Arena | Prince Jharmook £12,750 |
| AMULET OF SELDON | Eakijiss Grouvir | Miskiita Chkya £12,750 |
| STATUE OF QUEEN WILLOW LEAF | Angkor 134 | Jonathan Wilson £10,000 |
| SWORD OF URIAH TU | Aubochon 418 | Jonathan Wilson £7,500 |
| SHAKESPEARIAN WORKS | Governor of Venusstadt | London museum curator £6,000 |
| ARROW OF KAUNDINYA | Angkor 135 | Jonathan Wilson £5,000 |
| TIN JUGGERNAUT BLUEPRINTS | Professor Wisniewski, mine 314 | Claude Brumford £5,000 |
| STEPPE TIGER BONE CANE | Prince of Aubochon | Witch Doctor Kur (+Medicine), or a pawn shop at £1,000 list |
| SPRITE PASSAGE | Zoho | A diplomat in Ausonia map 8 pays £2,500. Sell it only when you no longer need Martian harbors |
| GALILEOS TELESCOPE | Sir Norman Lockyer | Pawn shop, list £200. Lifeson gives nothing |
| MOON-MEN MEDALLION | Moon Men, Luna cave | Pawn shop, list £100 each; a Thetis merchant pays £50–£250 |

### 7.8 Locked doors

| Map | Place | Opens while someone carries |
|---|---|---|
| 153 | Egypt museum, upstairs | KEY (pharaoh key ring) |
| 164 | Teotihuacan west pyramid | HOBBS LOCKPICKS |
| 210 | Luna, A Cave | THE EMERALD or PROPELLER |
| 414 | Aubochon palace | TALISMAN OF MANGLI DESH |
| 436 | German HQ, third floor | GERMAN HQ PASS |
| 437 | Skrill Arena | SKRILL PASS |
| 446 | Moerus Lacus temple | AMULET OF SELDON |
| 453 | Gaaryan map 3 | AMULET OF SELDON |
| 454 | Gaaryan map 4 (Temple of the Keepers) | PRIEST ROBES |
| 473 | Worm Cult | WORM CULT KEY |
| 478 | Hattabranx's rooms | CASTLE KEY |
| 523 | Venusstadt prison | KEY (cast-iron, from a prison guard) |

### 7.9 Scripted spots

| Map | Square | Action | Effect |
|---|---|---|---|
| 150 Egypt | (37, 49) | Dig | Stairs to Tutankhamen's tomb |
| 157 Tomb, lower level | (9, 9) | Dig | Burial chamber opens |
| 158 Burial chamber | the sarcophagus | VIEW | STONE TABLET and TUTS TREASURES (once) |
| 163 East pyramid | (13, 17) and (13, 21) | DROP both tablets | Atlantis entrance at 160 (35, 76); west pyramid's inner doors open |
| 167 Atlantis | the Red Captain's remains | VIEW | Freemerchant's ID and diary, Scrolls of the Ancients (once) |
| 138 Angkor | the altar | VIEW with the scrolls | The "Red Cyclops" clue |
| 110 London | (30, 61) | Dig on a day divisible by 30 | GOLD SHIELD (once) |
| 115 Silbury Hill | (15, 11) | Dig | RUBY CHALICE (once) |
| 420 Moab | (16, 29) | Dig | Lost city of the Moab |
| 431 Syrtis Major moor | (18, 23) | Dig | Lurkers' lair (Emilie Van Warren) |
| 470 Boreo Syrtis | (32, 36) | Dig | Worm Cult entrance |
| 314 Mercury mine | anywhere | Dig | 50% chance of AMMONIA |
| Space chart | rows 2–4, columns 116–118 | Fly into it | Europa; reveals 100 (2, 52) |
| 100 Earth | (2, 52) | Enter | Inner Earth (after Europa) |

### 7.10 Copy-protection answer key

The game picks one of 37 words at random. Find the page, paragraph, line and word it asks for:

| Page | Para | Line | Word | Answer |
|---:|---:|---:|---:|---|
| 8 | 1 | 2 | 1 | hotchkiss |
| 8 | 4 | 2 | 7 | prestige |
| 8 | 4 | 3 | 3 | empire |
| 9 | 1 | 3 | 1 | populist |
| 10 | 2 | 10 | 3 | queer |
| 11 | 3 | 9 | 5 | frugal |
| 11 | 4 | 13 | 8 | savage |
| 12 | 3 | 2 | 9 | artisans |
| 12 | 4 | 5 | 1 | drunken |
| 13 | 1 | 4 | 2 | manifest |
| 13 | 2 | 5 | 2 | blanche |
| 14 | 4 | 1 | 4 | epic |
| 18 | 2 | 3 | 8 | physical |
| 27 | 1 | 2 | 8 | gentry |
| 27 | 4 | 2 | 2 | salary |
| 27 | 4 | 4 | 2 | mess |
| 35 | 1 | 5 | 1 | scorching |
| 40 | 3 | 5 | 2 | garbled |
| 42 | 2 | 2 | 6 | fatigue |
| 45 | 4 | 1 | 4 | strategies |
| 46 | 1 | 3 | 7 | alchemists |
| 51 | 1 | 3 | 1 | eject |
| 53 | 1 | 4 | 7 | permeable |
| 53 | 3 | 4 | 10 | caverns |
| 55 | 4 | 13 | 2 | dock |
| 57 | 1 | 3 | 2 | ether |
| 58 | 3 | 10 | 1 | boiler |
| 60 | 1 | 5 | 7 | goose |
| 61 | 1 | 7 | 1 | stratosphere |
| 64 | 2 | 4 | 2 | altitude |
| 68 | 2 | 6 | 1 | liftwood |
| 69 | 3 | 1 | 5 | brutish |
| 71 | 2 | 2 | 11 | ammonia |
| 71 | 3 | 9 | 5 | bungalows |
| 85 | 1 | 11 | 1 | medieval |
| 85 | 3 | 3 | 3 | quadrillion |
| 86 | 2 | 3 | 4 | scenario |

The prompt "page 8, paragraph 4, line 2, word 7" was seen live and matches *prestige*.

---

## 8. Tips & strategy

**Survival.**

- **Pause the game** (GAME → PAUSE) whenever you stop playing.
- **Save often, under several names, and before every take-off, explosion and named-NPC fight.** You cannot save in combat, and you can only load on the ground.
- **Check that nobody died after every explosion** before you save over a good file.
- **Healer first.** Without Medicine, one bad fight ends the game. Lady Marie (Medicine 6) is the default party's lifeline.
- **Let a tough leader soak damage outside fights.** Only the leader is hurt until you press F.
- **Carry spare firearms unequipped on Venus**, and equip them only when a fight starts.
- **Keep clothing in use**: rough-living on Mars, foul-weather on Venus.

**Efficiency.**

- **Buy food in thousands.** It is weightless and cheap.
- **Let your best haggler do all buying and selling.** Bargaining 5 means 20% off and 20% more.
- **Talk twice.** NPCs often say more after each deal.
- **If an NPC speaks gibberish, change the leader.**
- **Clues are exact.** "14 paces south" means count squares, then dig on that square. The PNG maps in §6.6 have rulers.
- **DROP, don't USE, the Teotihuacan tablets.**
- **Every character wears a uniform** before entering German buildings. Carry no spare uniforms in.
- **Don't shoot down the Whisperdeath.** Link and board it.
- **Take THE EMERALD** after Kleuht's speech. It is easy to leave behind.
- **Carry lights.** The dark levels are London's Silbury Hill, Egypt's tombs, the San Francisco mines, Ausonia's caves and the Mercury mines.
- **Water breathers must be in use**, by everyone, before the party can swim.

**Common mistakes.**

- Pressing L to load: L is LEAD. Open GAME first.
- Selling Tutankhamen's treasures with a poor haggler. Bargaining 0 gets £7,000 instead of £10,000–£13,000.
- Trading the Gold Shield to Lockyer: the telescope is worthless as a quest item.
- Giving the bajuy to Tycuss Nhe, or the cane to Murlark: both are traps.
- Buying the aluminium formula: it costs more than any buyer pays.
- Leaving the game unpaused in a dungeon. Real-time days drain food, and wandering enemies keep hitting the leader.

---

## 9. Cheats & exploits (no trainer needed)

Tags: **[Verified]** = confirmed by two independent sources, or by this repository's own analysis of the game's code and data; **[Reported]** = one source only. Code-derived entries say so; several were not play-tested.

### 9.1 Built-in cheat codes, debug modes and launch switches

**No built-in cheat codes, debug menus or cheat launch switches are known for the DOS version.** No source mentions any, and the strings of all five programs (`SETUP`, `CG`, `M`, `S`, `DRIVER`) contain no debug or cheat text. **[Verified]** (no sources; binary strings). A second research pass searched the web for cheats, exploits and bugs and found no cheat-site entry for the game; Eli's Software Encyclopedia's "Cheats or Easter Eggs" heading for the PC release is empty.

The only switches are ordinary configuration:

| Switch | How | Effect | Tag |
|---|---|---|---|
| `1889.CFG` | Delete it to re-run the five setup questions | Choose video, input and sound, **pounds or pennies display**, and hard disk or floppy | [Verified] (reference card; code) |
| Custom careers | Character generator, custom career option | Up to ten home-made careers, each with 10 skill points (at most 3 per skill) and your own prerequisites. Within those limits you can make a career that grants exactly the skills you want | [Verified] (manual pp. 31–33; `89CAREER.MOD` support in the code) |

### 9.2 Gameplay exploits and bugs

| Exploit | How | Tag |
|---|---|---|
| **Buy low, sell high in any shop** | The price routine charges the buyer list × (1 + (3 − Bargaining)/10) and pays the seller list × (1 − (3 − Bargaining)/10). With Bargaining 4+, a shop pays more for an item than it charges. Sir Walter (Bargaining 5) can buy a MAXIM at £120 and sell it straight back for £180, which is £60 a round trip, as often as you like. Bargaining 6 makes it £105 in and £195 out. +1 Bargaining is available from Samon Khuratta (§5.10) | [Verified] (shop code; README states the buyer's Bargaining sets the price). The loop itself was not play-tested in this repo |
| **Liftwood to the pawn shop** | LIFTWOOD carries a list price of £10,000 and is the "equipment" type that pawn shops buy. Seven logs can be had: five from liftwood poachers on the Mars map, two from the High Martian renegades in Ausonia's caves. Sell them at a pawn shop instead of to the merchants (£200–300) | [Verified] (item data and pawn-shop code); not play-tested |
| **Sell the leftovers** | The pawn shop buys almost anything at list price adjusted by Bargaining: TABLETS OF SANCTUARY and MORTALS (£500 each list), STEPPE TIGER BONE CANE (£1,000), GALILEOS TELESCOPE (£200), MOON-MEN MEDALLIONs (£100 each). The tablets' event is recorded once both are on the altars, and the opened doors are restored from that record on every load. So picking the tablets back up afterwards should not undo anything | [Verified] (item data; story-flag code); the tablet pick-up not play-tested |
| **Tutankhamen pays for your flyer** | TUTS TREASURES list at exactly £10,000, the price of a minimal flyer. The CRPG Addict sold them for exactly that (2,400,000 pence) | [Verified] (item data; CRPG Addict) |
| **Pirate farming** | An enemy ship appears every time you take off, and each one destroyed is worth about £6,250, paid into the party account when you next land at an ether port. The CRPG Addict was "all set" after seven or eight. Take off, kill, land, repeat | [Verified] (CRPG Addict; game README) |
| **Monthly income never stops** | Every character's income (a thirtieth of their starting fortune) is paid every 30 days. Days pass in real time in cities and buildings, about one to two seconds a day in testing. Parking the party somewhere safe, unpaused, earns money for nothing; food costs 80d a day for five characters against the default party's ~£4 a day of income. Rest at an inn now and then to clear fatigue | [Verified] (income code, live-confirmed); idling as a strategy is a deduction |
| **Master Criminal fortune** | A criminal first career (×10) plus Master Criminal second (×50) gives a huge starting purse. Because income is a thirtieth of starting wealth, it also gives the biggest monthly income | [Verified] (manual p. 27; RPGCodex Let's Play; income code) |
| **Only the leader gets hurt** | Outside FIGHT mode only the party leader takes damage. Walk a tough leader through hostile areas, pausing to CURE, and skip the fight entirely | [Verified] (CRPG Addict; RPGCodex Let's Play) |
| **Control the brawler** | The character you steer acts far more often than the rest. A Fisticuffs specialist under your control wins most fights | [Reported] (CRPG Addict) |
| **Link without fighting** | You don't need to disable a ship to LINK; just get alongside and press L. For the Whisperdeath the hard part is catching it (engine size) | [Verified] (game README; cluebook) |
| **Toruk's healing talisman** | Toruk's reward TALISMAN, when USEd, sets every living character to full health and zero fatigue. The code path shows no line removing it, so it appears reusable | [Verified] (code); reusability not play-tested |
| **Steal instead of paying** | ROB Claus von Schmelling for the London Report instead of paying £2,000. The cluebook suggests stealing the aluminium formula rather than buying it from Rowland | [Reported] (CRPG Addict for von Schmelling; cluebook for the formula). Failure starts a fight |
| **Possible money underflow when buying** | Before a purchase the code checks that the buyer has at least the *list* price, then deducts the *Bargaining-adjusted* price. A character with Bargaining under 3 and money between the two could be charged more than they hold. In the code the 32-bit purse then wraps around to an enormous number | Code reading only; untested. What the game shows afterwards is unknown. Save first if you experiment |
| **Venusian weapons sold for fortunes** | One Let's Play sold a Venusian dagger and a bow at Ausonia's weapon shop and received over £1,100,000 each | [Reported] (RPGCodex Let's Play, page 5). The shop-price code does not explain it. The item table lists the BOW AND ARROW at £1 (240d) and the KNIFE at 1s, so the reported sum is thousands of times the list price even if the Let's Play's display was in pence. The thread could not be re-read (the forum refuses automated access), so the trigger is unknown |
| **Mineral detector bug** | The detector weighs 1,000 lb in the data (the manual says 100 lb), so carrying it to Marconi on Venus overloads anyone | [Verified] (item data; CRPG Addict) |

### 9.3 Save and file tricks

| Trick | How | Tag |
|---|---|---|
| **Save files are plain copies of the game** | GAME → SAVE writes `NAME.SAV` into the game folder: one 20,198-byte image of the whole game. Copy `.SAV` files elsewhere to keep any number of backups; the game's list shows all `.SAV` files present | [Verified] (live test: saved file byte-identical to memory) |
| **Save-scum dangerous moments** | Save before explosions, the Whisperdeath, the German HQ and every named-NPC fight. Combat results vary a lot between reloads | [Verified] (CRPG Addict; RPGCodex Let's Play) |
| **Keep a rolled party** | The generator's pool is `89CHARS.DAT`. Parties are saved under a name you type; `DEF.S` is the default party. Copy these files to keep a party you rolled, and re-roll attributes freely until you like them | [Verified] (manual; generator strings) |
| **Save the pool before leaving** | The generator throws away unsaved characters | [Verified] (generator string "CHARACTER POOL NOT SAVED"; RPGCodex Let's Play) |
| **No loading in space** | Load only on the ground. Save on the ground before you take off | [Verified] (README; reference card) |
| **DOSBox pacing** | A fixed cycle count around 6,000 keeps the game responsive. The day clock follows the PC timer, so cycles don't by themselves speed up days in cities. The Let's Play ran at 500–600 cycles because lower stuttered | [Verified] (this repo's live setup; timer code); [Reported] for the Let's Play's figures |
| **Copy protection** | Answer from the key in §7.10 | [Verified] (the game's word file) |

For direct memory/save editing, see the [Space: 1889 trainer](../Space1889Trainer/README.md).

---

## 10. Sources

**Confidence legend.** [Verified] = two independent sources, or this repository's own analysis of the game's code and data. [Reported] = a single source. Unmarked facts in §§1–8 come from the game's own files, as analysed for this repository's trainer, unless a source is named.

**This repository (primary).**

- [Space: 1889 trainer README](../Space1889Trainer/README.md) and [reverse-engineering notes](../Space1889Trainer/docs/Space1889-Reverse-Engineering.md). They cover the state block, character record, health, fatigue and income rules, the map, NPC and item formats, the copy-protection table, the locked-door and dig tables, and the story flags. The fatigue table, income, health line and food rules were confirmed against the running game.
- The trainer's earlier [strategy guide](../Space1889Trainer/docs/Space1889-Strategy-Guide.md), cross-checked and corrected here (see below).
- The trainer project's decoding of the game's text (`1.MSG`–`6.MSG`, `O.MSG`), NPC records (`A.NPC`, `B.NPC`), ground objects (`START.OBJ`/`DEF.S`) and item table (`ITEMS.DAT`). It also covers the decompiled shop, sale and USE routines in `M.EXE`, which give the Bargaining formula, the pawn-shop item types, the affordability check and the healing talisman.
- The game's own `README` (the `README.COM` text in the game folder): no recruiting, the buyer's Bargaining sets prices, load only on the ground, one ether port per planet, linking without disabling, no towing, pirate bounty paid on landing, and mouse and joystick use.

**Manuals and official material.**

- *Space 1889 Game Play Manual* (Paragon/GDW, 1990): <https://www.mocagh.org/miscgame/space1889-manual.pdf>
- *Space 1889: The Official Cluebook* (Paragon, 1991): <https://www.mocagh.org/miscgame/space1889-cluebook.pdf>
- IBM PC/Tandy technical supplement and reference card: <https://mocagh.org/miscgame/space1889-refcard.pdf>

**Playthroughs and reviews.**

- The CRPG Addict, "Game 176: Space 1889 (1990)": <https://crpgaddict.blogspot.com/2015/02/game-176-space-1889.html>
- The CRPG Addict, "Space 1889: Roleplaying Belloq": <https://crpgaddict.blogspot.com/2015/02/space-1889-roleplaying-belloq.html>
- The CRPG Addict, "Space 1889: Won* (with Final Rating)": <https://crpgaddict.blogspot.com/2015/03/space-1889-won-with-final-rating.html>. Re-read for this guide: pirates, leader-only damage, Tut's treasures, chests, the glow crystal, the Whisperdeath.
- RPGCodex, "Let's blindly play Space 1889" (Black Cat, then Crooked Bee): <https://rpgcodex.net/forums/threads/lets-blindly-play-space-1889.59003/>
- Todd Threadgill, *Computer Gaming World* #80 (March 1991) review: <http://www.retroreviews.org/Computer%20Games/Space1889.html>
- Wikipedia, "Space: 1889 (video game)": <https://en.wikipedia.org/wiki/Space:_1889_(video_game)>

**Corrections to the earlier trainer guide and the generated cluebook**, found while writing this guide:

| Earlier claim | Correction (source) |
|---|---|
| Ansgaar Wuenschell carries both the PAPER and the KEY | The KEY is dropped by a henchman in 155 (NPC data) |
| Towing a crippled ship to port pays scrap money | You cannot tow; the pirate bounty is paid on landing (README) |
| Herr Carl Hoffman rewards Burnaby's medal | Hoffman buys the Amulet of Seldon (£10,000); Herr Franz Wortmann takes the medal (NPC data) |
| Jonathan Wilson buys the Garuda statue | He buys the Arrow, the Statue of Queen Willow Leaf (£10,000) and the Sword of Uriah Tu; Nakimatura wants the Garuda statue (NPC data) |
| Transparent aluminium pays "up to £12,750" | Rowland *sells* it for £12,750; buyers pay £7,500 and £5,000 (NPC data) |
| Prince Aubochon's cane, crown, poachers: "Reward" | +1 Medicine from Kur; £12,750 from Jharmook; information from Jekuyaz (NPC data) |
| Rasputin, Perry and Buffalo Bill want a Lebel, a Remington and a Winchester | In-game items: BOLT ACTION RIFLE, BREECH LOADING CARBINE, LEVER ACTION RIFLE (NPC data) |
| Shakespeare manuscripts go to the London curator after Verne | Correct, and the curator pays £6,000 (NPC data) |
| Water breathers from Teotihuacan's alchemist | Teotihuacan has no alchemist; buy them in New York, San Francisco or at an alchemist on the Earth map (map data) |
| Cluebook: dig "10 paces north" in the tomb | The game's text and dig table say 8 north, 1 west, square 157 (9, 9) |

**Not verified.**

- Where the STATUE OF GARUDA and the MOON-MAN WAR MASK come from: neither appears as loot or as a placed object in the data. The official cluebook places the statue in "one of the temples in Angkor" and says nothing of the mask's whereabouts.
- How much gold a San Francisco mine square yields (the cluebook only mentions the "gold rush").
- Whether the glow crystal's location is fixed.
- The exact ending trigger beyond meeting Eoger Luirv. The cluebook's last step agrees with the data: after the Europa message, go to Earth's far north, enter the hollow Earth and find Eoger Luirv.
- Any reward for Ravachol's watch. The cluebook says Foucard wants proof Ravachol is dead; the data lists no reward.
- The Venusian-weapon windfall reported in one Let's Play.
- The second pass ran two web searches (the Garuda statue / war mask / Ravachol; cheats and bugs), re-read the official cluebook's sub-plot list (pp. 12–14) and the CRPG Addict's final post, and tried the RPGCodex thread again (refused). GameFAQs and MobyGames refuse automated access. No cheat-site entry for the game was found.
- Eli's Software Encyclopedia, PC 3½-inch release (empty cheats section): <https://elisoftware.org/wiki/Space_1889_(PC,_3_1/2%22_Disk)_Paragon_Software_-_1990_USA,_Canada_Release>
