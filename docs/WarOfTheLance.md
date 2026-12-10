# War of the Lance — Clue Book & Strategy Guide

*Strategic Simulations, Inc. (design & programming David Landrey; initial design & graphics Chuck Kroegel) / SSI (U.S. Gold in Europe), 1989 · Covers: the IBM PC DOS release (1990) run under DOSBox — the build this repo's trainer targets. The rules come from SSI's 1989 rulebook, which is shared by the Apple II, Commodore 64 and PC editions.*

> **Spoiler levels.** This is a strategic wargame with no story to spoil. Sections 1–4 explain the rules. Section 5 is a campaign guide and section 6 describes the map; neither gives away anything you would not see on your first turn.

## Contents

- [1. The game at a glance](#1-the-game-at-a-glance)
- [2. Getting started](#2-getting-started)
- [3. Controls](#3-controls)
- [4. How the game works](#4-how-the-game-works)
- [5. Campaign & scenario guide](#5-campaign--scenario-guide)
- [6. Maps](#6-maps)
- [7. Reference](#7-reference)
- [8. Tips & strategy](#8-tips--strategy)
- [9. Cheats & exploits (no trainer needed)](#9-cheats--exploits-no-trainer-needed)
- [10. Sources](#10-sources)

Source shorthand used throughout: **RB** = SSI's 1989 rulebook (with its appendix, the Ansalon map and the unit-icon chart); **DC** = SSI's *IBM PC and Compatibles Data Card* for the game (1990); **SAG** = Ray Hardgrit's 2026 play-through of the DOS version on *Super Adventures in Gaming*; **RN** = this repo's trainer notes, which decoded the game's own data files (nation, label, menu and unit tables) and summarised the DOS manual text that shipped with the game; **WP** = Wikipedia; **CY** = the Cyberly cheat page; **CGW** = *Computer Gaming World*. Full references are in [section 10](#10-sources). Anything marked *advice* is reasoning from the rules, not a documented fact.

---

## 1. The game at a glance

### Premise

Ansalon, on the world of Krynn, has spent more than a thousand years recovering from the Cataclysm. The dragons were banished, the old alliances decayed into squabbling, and now Takhisis, the Queen of Darkness, has brought the evil dragons back and bound them to the Highlords of **Neraka**. Their dragonarmies and draconian troops are poised to pour out of the Khalkist Mountains. The free nations of men, elves, dwarves and kender — the **Whitestone** side — have to be talked or frightened into an alliance before they are conquered one by one, while heroes quest for the artifacts that can make the dragonlances (RB introduction).

### What kind of game it is

- A **turn-based operational wargame** on a square-grid map of the whole continent. You move armies of infantry, cavalry, fleets, flyers, dragons and wizards, conduct diplomacy with 25-odd nations, and steer a party of questing champions (RB).
- **One or two players.** Two humans can play Highlord against Whitestone at one keyboard. Solo, **you always command Whitestone** against a computer Highlord: the opening menu only lets the computer take the Highlord side (RB, option A; WP).
- **Length:** a full campaign is **6 game years = 30 turns**, five turns a year: `MAR/APR`, `MAY/JUN`, `JUL/AUG`, `SEP/OCT`, `WINTER` (RB; season labels from the game's menu file, RN). WP gives the calendar: the Campaign opens in 348 AC, the Scenario in 349 AC, and play ends at Mar/Apr 354 AC.

### How to win

| Route | Whitestone | Highlord |
| --- | --- | --- |
| **Sudden victory** (game ends at once) | Capture and hold the **capital of Neraka and the tower to its northwest** | Conquer the four **Knight countries** — Solanthus, Caergoth, Gunthar and Northern Ergoth — **plus the Clerist Tower** near Palanthus |
| **Points victory** (at the end of turn 30) | Finish with the net score on the positive side | Finish with the net score on the negative side |

Points are scored for every enemy champion captured or killed, every enemy troop killed, every successful conquest and every alliance. Highlord points count negative and Whitestone points positive, so a net score of zero is a tie. The Victory screen shows each unit type's point value in a column beside its name (RB). WP sums this up as points "calculated from the size of each side's forces"; the rulebook's list above is the more precise statement.

### Version notes

- **Platforms and dates.** Apple II (1989), then MS-DOS and Commodore 64 (1990) (WP). *Computer Gaming World* listed the C64 conversion as received in issue #70 (April 1990) and the IBM conversion in #75 (October 1990) (CGW).
- **Documentation.** The rulebook's loading steps cover only the Apple and C64; PC owners were told to use a separate Data Card (RB). The two-sided *IBM PC and Compatibles Data Card* (© 1990) has since been found (DC). It covers installation, the opening-menu keys, save names and the PC-only changes (a fuller RECON, the keypad `5` and QUAD keys, and an Advance option in combat), all worked into the sections below.
- **The game files.** The DOS data names 28 nations and places, 21 terrain types and 12 unit-type labels, all listed in [section 7](#7-reference) (RN). The Scenario's unit-placement file holds 80 units against the Campaign's 28, and in the Scenario the Highlord's draconians and Nerakan mercenaries start already below full strength (RN).
- **Reception.** Four stars out of five in *Dragon* #158 (WP). It sold only about 15,000 copies (WP; The Digital Antiquarian).

### Running it today

- Run the DOS version under **DOSBox** or DOSBox-X. On the first screen choose your graphics mode; the usual advice is **EGA** (ClassicReload's instructions for the DOS version say the same).
- **Copy protection.** There is none on the disk: the PC Data Card says so and tells you to back the disks up with DOS `DISKCOPY` (DC). Instead the game asks a **verification question** whose answer is in the rulebook (RB). Keep a copy of the rulebook to hand; this guide does not reproduce the answers, and no published answer key for this game was found.
- **Speed.** The game has its own `DELAY(#)` setting (1 fastest, 9 slowest) on the movement menu (RB). If the computer's turns still drag, raise DOSBox's CPU cycles.

---

## 2. Getting started

### 2.1 Booting the game

**Installing (DC).** The PC game runs from a directory called `LANCE`: `MD LANCE`, `CD LANCE`, then copy every file from the original disk into it (`COPY A:*.* C:\LANCE`) and type **`START`**. Under DOSBox, mount the folder holding `LANCE` and type `START` inside it. On floppies you also need a pre-formatted DOS disk for saves.

1. Answer the verification question from the rulebook.
2. Pick the number for your machine configuration (graphics mode) from the list.
3. Choose **NEW** or **SAVED** game (RB).

### 2.2 The opening menu

After the title screens you reach the opening menu (RB; the DOS manual text summarised in RN gives the same options):

| Option | Choices | What it does |
| --- | --- | --- |
| **A) Highlord** | Human / Computer | Who plays the evil side. Whitestone is always human. |
| **B) Game selection** | Scenario / Campaign | **Campaign:** the very start of the war; only Neraka is allied to Highlord and Whitestone has no allies. **Scenario:** later in the war; both sides have allies and Highlord has already conquered several nations. |
| **C) Level of play** | 1–5 | Weights combat in one side's favour: **1 = major Whitestone advantage**, 3 = balanced, 5 = favours Highlord. |
| **D) Strength-HL** | 1–5 | Highlord units start at 1 = 60 %, 2 = 80 %, 3 = 100 %, 4 = 120 %, **5 = 140 %** of full strength. |
| **E) Strength-WS** | 1–5 | The same scale for Whitestone. |
| **F) Replacements-HL** | 1–5 | How many replacements Highlord gets for losses. |
| **G) Replacements-WS** | 1–5 | The same for Whitestone. |
| **H) Alliance level** | 1–5 | The chance that neutral nations agree to an alliance; higher means more likely. |
| **I) Play game** | — | Start. |

> **Note on option D/E.** The scanned rulebook prints 5 = 140 %. This repo's earlier strategy guide, written from a text copy of the DOS manual, gave 5 = 120 % (the same as 4). That is most likely a transcription slip; the effect was not tested.

### 2.3 Which game to start with

- **Against the computer, pick SCENARIO.** The rulebook recommends it because both sides start with allies and troops (RB). In the Campaign, Whitestone starts with no allies at all and has to build its alliance from nothing while the dragonarmies roll out.
- WP describes the Scenario's situation: each side already holds some countries, and the elven kingdom of **Silvanesti is under siege** by dragons and Highlord troops.
- **First game:** Scenario, Level of play 3, default strengths. If you want an easier first war, see [9.3](#93-save-and-file-tricks) for how to stack the setup options in Whitestone's favour.

### 2.4 Your first turn, phase by phase

Each turn runs through a fixed sequence of phases (listed in full in [4.1](#41-the-turn-sequence)). On your first turn:

1. **Read both message screens.** The first lists nations conquered last turn; the second covers the war, quest results and any magic found.
2. **Quest phase.** Your champions are already questing. You only act if one is wounded or captured (see [4.2](#42-quests-and-champions)).
3. **Champion status.** Note each champion's quality rating (the number after the name; higher is better).
4. **Reinforcements and replacements** happen automatically. The map shows you where reinforcements enter.
5. **Subversion.** Optionally post a few allied units to harass the enemy's quest.
6. **Diplomacy — the important part.** Try alliances, then send diplomats to the swing nations (see [4.6](#46-diplomacy)).
7. **Country status and victory screens.** Check who is allied, conquered and neutral, and the score.
8. **Initiative and recovery** are automatic.
9. **Movement, then combat.** Move, designate attacks, and resolve them.

---

## 3. Controls

### 3.1 Cursor and selection

| Action | Keys (RB) |
| --- | --- |
| Move the cursor | Cursor keys, the numeric keypad, or the letter diamond below |
| Select (menu item or map square) | **Space** (or the joystick fire button) |

```
   Letter diamond        Keypad
     U  I  O             7  8  9       up-left    up     up-right
     J     K             4     6       left              right
     N  M  ,             1  2  3       down-left  down   down-right
```

Each menu is a bar along the bottom of the screen: move the highlight to a word and press **Space**.

**IBM PC additions (DC).** The Data Card adds these PC-specific keys and rules:

| Situation | Key or rule |
| --- | --- |
| Opening menu | Cursor keys choose the options; **Space** starts the game |
| Movement phase | Keypad **`5`** centres the cursor on the current screen |
| QUAD | The numeric keypad picks the quadrant to view |
| RECON | Shows **every unit type** under an icon or stack, friendly or enemy, not just an estimate |
| Attacking | An **Advance** option: if you choose it and the attack succeeds, your unit moves into the defeated unit's square; otherwise it holds its position |

SAG recommends the numeric keypad for moving units, because diagonal steps save operation points that a zig-zag on the cursor keys would waste.

### 3.2 Movement-phase menus

| Menu bar | Item | What it does |
| --- | --- | --- |
| `CURSOR GET RECON LAST QUAD MAP MENU` | CURSOR | Move the cursor around the map |
| | GET | Pick up a unit in the cursor square |
| | RECON | Estimate the enemy strength in the cursor square (on the PC it lists every unit type in the stack; DC) |
| | LAST | Jump back to the square where you last selected a unit |
| | QUAD | Centre the cursor on a chosen quadrant of the map |
| | MAP | Switch between the tactical (close-up) and strategic (whole-continent) maps |
| | MENU | Go to the next menu (below) |
| `COMBAT SAVE MENU DELAY(#) JOY/KEY` | COMBAT | End movement and go to the combat phase |
| | SAVE | Save the game in progress |
| | MENU | Back to the previous menu |
| | DELAY(#) | Response speed, cycling 1 (fastest) to 9 (slowest) |
| | JOY/KEY | Switch between joystick and keyboard (may not be offered on every system) |
| `MOVE EXIT ATTACK NEXT ITEM (UN)LOAD PATROL` (after GET) | MOVE | Move the unit square by square until you stop or it runs out of operation points |
| | EXIT | Back to the cursor menu |
| | ATTACK | Order an attack on an adjacent enemy square |
| | NEXT | Cycle through all your units — the quickest way to review your army |
| | ITEM | Pass a magic item to another unit up to 4 squares away |
| | (UN)LOAD | Load or unload troops (fleets, griffons, pegasi and citadels only) |
| | PATROL | Fleets only: toggle automatic engagement of enemy fleets |
| `EXIT ABORT ABORT 1 SQ AUTO MOVE` (after a move) | EXIT | Finish this unit's move |
| | ABORT | Send the unit back to where it started; this sometimes costs it 1 fatigue point |
| | ABORT 1 SQ | Step back one square |
| | AUTO MOVE | Make the next unit from the same stack follow the same path |
| `TARGET UNIT TARGET ALL NO ATTACK EXIT` (after ATTACK) | TARGET UNIT | Attack with the selected unit only |
| | TARGET ALL | Attack with every unit in its square |
| | NO ATTACK | Cancel existing attack orders |
| `DISPLAY UNITS LOAD UNLOAD EXIT` (transports) | DISPLAY UNITS | List what the transport carries |
| | LOAD / UNLOAD | Open the load or unload menus |
| `LOAD UNIT? NO YES EXIT` | NO / YES | Skip to the next candidate, or load the one shown |
| `UNLOAD UNIT EXIT NEXT SQUARE` | UNLOAD UNIT | Unload the unit shown |
| | NEXT SQUARE | Fleets and citadels only: cycle through the legal squares to unload into |
| `TRANSFER TO UNIT? NO YES EXIT` (after ITEM) | NO / YES | Skip to the next unit, or hand the item to the one shown. Fleets, griffons and pegasi cannot pass items on. |

### 3.3 Political-phase menus

| Phase | Menu bar | Notes |
| --- | --- | --- |
| Quest — a party member injured | `REST PARTY WITHDRAW SEEK AID` | See [4.2](#42-quests-and-champions) |
| Quest — a champion still wounded | `REST SEEK AID REJOIN` | |
| Quest — a champion captured | `ESCAPE REMAIN RESCUE` | |
| Subversion | `ADD REMOVE MAP EXIT` | ADD and REMOVE take you to the map |
| Subversion — choosing on the map | `CURSOR GET EXIT`, then `ADD EXIT`; for returns `CURSOR PLACE EXIT` | |
| Diplomacy — alliance screen | `COUNTRY ALLY MAP EXIT` | Try to ally with a neutral country |
| Diplomacy — diplomats screen | `COUNTRY DIPLOMAT TRANSFER MAP EXIT WAR` | WAR is Highlord only |
| Deploying a new ally | `MOVE UNIT EXIT` | Choosing a unit's starting square skips to the next unit without moving it |

### 3.4 Combat menus

| Situation | Menu bar |
| --- | --- |
| Naval battle, after the first round | `CONTINUE COMBAT WITHDRAW` |
| After naval combat | `MOVE UNITS COMBAT` — go back to movement or on to land and air combat |
| Land/air battle, attacker | `RETREAT LIGHT HEAVY ABORT MAP`; on the PC you may also choose to **Advance** into the square if you win (DC) |
| Land/air battle, defender | `RETREAT STAND COUNTERATTACK MAP` |
| Each army with dragons | `DRAGON FEAR ATTACK` |
| Showing the result | `DISPLAY BATTLE? NO YES` — NO lists losses unit by unit; YES plays the battle out graphically |

### 3.5 Reading the screen

**Terrain line.** As the cursor moves, a line at the bottom names the terrain and the nation that owns it, for example `FOREST (SILVANESTI)`. If no nation is shown, the square belongs to nobody and either army may enter it (RB).

**Unit summary.** When you pick a unit, three lines appear above the menu bar (RB example):

```
NERAKA 1ST MERCENARY CAVALRY     #200
QUALITY: 3  FATIGUE: 5  OP: 0   FORT: NO
NO ATTACK   ITEM: ARMOR
```

- **Line 1:** nationality, unit, and the number of troops in it.
- **Line 2:** quality (1–7, higher is better), fatigue (0 rested to 24 exhausted) and operation points (OP) left. Infantry and cavalry show whether they have dug a fort; fleets show PATROL instead.
- **Line 3:** whether the unit has an attack order, any magic item it carries, and any troops a transport is carrying.

**Alliance line.** `GUNTHAR 1 M18` reads as nation, allegiance (1–9), alliance level (L/M/H) and total diplomat rating points sent there — explained in [4.6](#46-diplomacy).

---

## 4. How the game works

All rules in this section are from the rulebook (RB) unless marked otherwise.

### 4.1 The turn sequence

```
Message
Highlord:   Quest -> Champion Status -> Reinforcements/Replacements -> Subversion -> Diplomatic
Whitestone: Quest -> Champion Status -> Reinforcements/Replacements -> Subversion -> Diplomatic
Country Status -> Victory Display -> Initiative -> Recovery
Player 1 Movement -> Player 1 Combat -> Player 2 Movement -> Player 2 Combat
```

"Player 1" is whichever side wins the initiative that turn.

### 4.2 Quests and champions

Your champions are always on a quest for magic. Each has a **quality rating**: better champions move the quest along faster and are more likely to escape if captured. Losing a champion to capture, wounds or death slows the quest.

| Event | Option | Effect |
| --- | --- | --- |
| A party member is wounded | **REST PARTY** | The whole party slows until the champion recovers — a **large** delay |
| | **WITHDRAW** | The champion leaves the quest — a **small** delay; recovers at a fair rate |
| | **SEEK AID** | The champion goes for medical help — a **small** delay and a quick recovery, but risks capture or death if detected |
| A champion is still wounded and off the quest | **REST** | Keep resting |
| | **SEEK AID** | Fast healing, with the same capture/death risk |
| | **REJOIN** | Back on the quest now, but recovers very slowly and may die if hurt again |
| A champion is captured | **ESCAPE** | The prisoner tries to break out — may fail, be wounded or die |
| | **REMAIN** | Leave them in prison for now |
| | **RESCUE** | Divert the party; any rescuer may be captured, wounded or killed, and the quest is delayed |

A healed or rescued champion rejoins the quest automatically.

### 4.3 Magic items

Quests turn up these items. Some are one of a kind, some are only parts for something else, and some "really aren't even magic" (RB).

| Item | Who can get it | Effect |
| --- | --- | --- |
| **Gnomish Technology** (catapults, ballistas…) | Whitestone only | Often **doubles** the combat effectiveness of the stack that has it, but sometimes backfires and **halves** it |
| **Dragon Orb** | Either side | Can turn enemy dragons away from a battle. The effect is somewhat random, and occasionally it drives off your own dragons too |
| **Medallion of Faith** | Whitestone | Inspires all friendly units and raises their combat strength |
| **Minotaur Banner** | Units of Mithas and Kothas only (whichever side they join) | Inspires and strengthens all friendly units in a battle. Cannot be transferred |
| **Dragon Lord Armor** | Nerakan units — mercenaries, leaders and draconians | Protects against damage and reduces the effect of enemy dragon attacks. Issued automatically; cannot be transferred |
| **Solamnic Knight Armor** | All units of the Knight countries and the Tower Knights | Forged by dwarven smiths and enchanted. Issued automatically; cannot be transferred |
| **Dragonlances** | Made only by Whitestone | The strongest artifact: **double** friendly combat strength, **cancel** the enemy dragons' special combat bonus, and can **kill** enemy dragons |
| **The Silver Arm of Ergoth** | — | A component of the dragonlances |
| **The Hammer of Kharas** | — | A component of the dragonlances |
| **Pure Dragon Metal** | — | A component of the dragonlances; the only metal that makes a true lance |

The three dragonlance components are never handed to units. Once found they go to the smiths, who forge lances for the Whitestone troops. Other items sit with a unit and can be passed on with ITEM (up to 4 squares, not by fleets, griffons or pegasi), unless the table says otherwise.

### 4.4 Reinforcements and replacements

**Reinforcements** are forces that belong to no nation but join a side:

| Reinforcement | Side | Details |
| --- | --- | --- |
| **Draconians** | Highlord | **19 units, one per turn**, as long as there is room in or around the Neraka capital. They do get replacements. The appendix lists 9 Baaz (200 troops, quality 3) and 10 Kapak (150, quality 4) — exactly 19. |
| **Wizards** | Both | 3 per side. They travel huge distances each turn and greatly raise the combat strength of friendly units with them. |
| **Soth's undead infantry** | Highlord | 2 units (120, quality 7) from Lord Soth. **No replacements.** |
| **Clerist Tower Knights** | Whitestone | 3 Tower Infantry (140, quality 4). They join as soon as **any one Knight country** allies with Whitestone. **No replacements.** |
| **Citadels** | Highlord | 3 flying fortress cities that arrive **late in the game**. Only flying units (dragons, griffons, pegasi) can attack them. Each carries up to 3 infantry or cavalry plus leaders and wizards, 10 units in all. |
| **Good dragons** | Whitestone | 1 Gold, 1 Bronze, 1 Silver, 2 Copper, 2 Brass. They return once they learn what was done to their eggs — **if Whitestone survives long enough**. |

**Replacements** follow reinforcements. Infantry, cavalry and fleet units get a small, somewhat random number of fresh troops. Only draconians and units of **allied, unconquered** nations get them, and units in cities, ports, forts and towers get more. Options F and G on the opening menu scale the amount.

### 4.5 Subversion

Units on subversion patrol hinder the enemy's quest instead of fighting.

- Only units of allied nations can be posted — no wizards, Soth infantry and the like.
- **More than 5 or 6 units add nothing.**
- A unit taken off patrol can only return to a city, port city, fortress or tower in its own nation.

### 4.6 Diplomacy

Diplomacy has two parts.

**1. Alliance attempts** (`COUNTRY ALLY MAP EXIT`). The screen lists every neutral nation, for example `GUNTHAR 1 M18`:

- **Allegiance, 1–9.** Low numbers lean Whitestone and high numbers lean Highlord. Nations in the middle can be swayed either way.
- **Alliance level, L/M/H.** Within the same allegiance, L is weaker than M and M weaker than H.
- **The last number** is the total diplomat rating points you have sent there.

Choose a COUNTRY and ALLY. If it works, all of that nation's troops and diplomats become yours and you deploy its army.

**2. Negotiation** (`COUNTRY DIPLOMAT TRANSFER MAP EXIT WAR`). Send diplomats to the capitals of neutral nations:

- You receive **two diplomats from every nation allied to you**, each with a rating. The screen also shows spare diplomats: new arrivals, or envoys whose target has since allied.
- Diplomats work best on the **swing nations, allegiance 4, 5 or 6**, and get less persuasive as a nation's allegiance moves toward either extreme.
- You can send several diplomats to one nation, but **only 25 rating points count** per negotiation ("too many cooks spoil the soup").
- **WAR (Highlord only)** — once per turn, Highlord may declare war on a neutral nation. It then allies at once with Highlord *or* Whitestone, depending on its allegiance and a random roll, and that side may deploy its army immediately. This can win Highlord many allies early, but it can backfire: even nations with strong Highlord allegiance sometimes go over to Whitestone.
- **Drift.** As the game goes on and the Highlord's influence spreads, more and more of the unallied nations shift toward Whitestone.
- **You can never move troops into or through a neutral country.** Alliances, conquests and war declarations are what open the roads.

**Deploying a new ally.** When a nation first joins you, its units appear at their starting positions and you may move each one anywhere inside that nation's borders (`MOVE UNIT EXIT`). The fleets at the **Maelstrom** are deployed automatically and cannot move until your movement phase.

### 4.7 Initiative and recovery

- **Initiative.** The side that wins it moves and fights first that turn and gets **+25 % operation points for every unit**.
- **Recovery.** Every unit gets its full operation points back and loses some fatigue. How much depends on the OP it left unused last turn, and:
  - it recovers **slower** if it kept moving, sits in an enemy zone of control, or is far from its home capital;
  - units of nations that have **fleets** are less affected by distance from home;
  - **no fatigue is recovered in winter**;
  - it recovers **faster** in a city, port city, fortress, tower or dwarven fort.
- **Fatigue costs strength:** **−4 % combat strength per fatigue point**, and **−20 %** for a unit that enters combat with **0 OP**.

### 4.8 Movement

**Operation points (OP)** are the number of squares a unit can normally move in a turn. Fatigue builds up somewhat randomly as units move and fight.

| Rule | Detail |
| --- | --- |
| Normal cost | 1 OP per square |
| Forest | 2 OP — but **1 OP for elven and kender** units |
| Air units | 1 OP per square on any terrain |
| Zones of control | The 8 squares around an enemy unit. Moving from one enemy ZOC to another costs **+3 OP** |
| Wizards | **0 OP** — unlimited movement. They can cross any terrain, water included, but must end on land |
| Fatigue-free units | Wizards and citadels never gain fatigue |
| Forbidden | Moving off the map, into a neutral country, or into a square holding enemy troops |
| Mountains | Only **dwarf and ogre** ground units, and wizards, may enter |
| Sea, coast, river, swamp | No ground units, except wizards passing through. Ground troops cross a river only aboard a fleet |
| Fleets | Only on sea, coastal, river and port-city squares |
| Air units over water | May fly over sea, coast and river squares but may not end there (port cities excepted). They always land at the end of the movement phase |
| The Maelstrom | A fleet that enters stops at once. Fleets are flung out of it to a random place, possibly losing ships on the way |
| Enemy patrols | A fleet passing within 1 square of an enemy fleet on PATROL stops until the naval combat phase |

**Transport.**

- Fleets, griffons, pegasi and citadels can carry troops. Each transport takes **1 large unit** (infantry or cavalry) plus up to **9 leaders and/or wizards**; a **citadel** takes 3 large units plus leaders and wizards, 10 in all.
- Fleets load and unload from **adjacent** squares, or the same square in a port city. Citadels load and unload from adjacent squares only. Pegasi and griffons use the **same** square.
- Apart from fleets and citadels, transports only load troops stacked in their own square.

**Stacking.** Most terrain holds **2 infantry and/or cavalry**, plus up to 2 flying units, plus leaders and wizards — at most **10 units** a square. **Cities and ports hold 3** infantry and/or cavalry.

### 4.9 Combat

**Order of battle.** Naval combat is resolved first, then land and air battles.

**Naval combat**

- A naval battle happens when fleets are adjacent, or when enemy fleets are within 4 squares and one of them is on PATROL. A patrolling fleet with enough OP moves in by itself.
- **Patrolling fleets can slip past enemy fleets that are not on patrol.**
- After the first round, each side chooses `CONTINUE COMBAT` or `WITHDRAW`. If both withdraw, the fleets are separated. If only one does, the enemy may follow. Fog can end the battle at any time.
- Lost ships reduce a fleet's damage but **not** what it can carry; troops aboard can suffer losses too.
- **After the naval battles you may go back to movement.** That is how you fight through a blockade and land troops in the same turn.

**Land and air battles**

| Attacker posture | Effect |
| --- | --- |
| RETREAT | Pull back one square instead of fighting. The defender may still counterattack |
| LIGHT | Lower losses on both sides — for harassment and wearing an enemy down |
| HEAVY | Full commitment, heaviest losses on both sides |
| ABORT | Call off the battle without retreating |

| Defender posture | Effect |
| --- | --- |
| RETREAT | Fall back one square. The attacker may still engage, but your losses are reduced |
| STAND | Take the attack and keep **all** defender bonuses. The rulebook says to always STAND in a fortified square (city, port, tower and so on), because the other choices can move you onto worse ground |
| COUNTERATTACK | Can inflict heavy losses, but gives up the defender's bonus |

**Dragons.** Every army that includes dragons chooses:

- **DRAGON FEAR** — the dragons fly over the field and paralyse the enemy with fear, so the enemy fights poorly. Because the dragons stay out of the melee, they risk little.
- **ATTACK** — the dragons join the front line and raise enemy casualties, at the risk of losing them. The army still gets the Dragon Fear effect.

**After the battle.** If the defenders are destroyed, the attacker automatically advances one stack into the square (never into mountains). It may sometimes be allowed to attack again if more enemies are in range.

**Terrain bonuses**

| Defender's terrain | Defender strength bonus |
| --- | --- |
| Dwarven Fort | Very large |
| Dwarven Tunnel, Fortress | Large |
| Fortified City, Port City, Tower | Medium |
| Forest, Mountain, Steppe, Mountain Pass, Tunnel Entrance | Small |

| Attacker's terrain | Defender strength bonus |
| --- | --- |
| River | Medium |
| Stream, Bridge | Small |

**Unit specials**

| Unit | Special rule |
| --- | --- |
| Leaders | Small boost to every unit in the square; cannot attack alone |
| Wizards | Large boost to every unit in the square; cannot attack alone |
| Infantry, cavalry | Dig forts if left in place long enough |
| Cavalry | Small bonus in open terrain (not tunnels, dwarven forts and the like) |
| Dwarves, ogres | Large bonus in mountains; the only ground units allowed there |
| Elves | Large bonus in forest |
| Kender | Large bonus in forest. When attacked by several stacks, they may **taunt** the attackers into charging in one stack at a time |
| Dragons, griffons, pegasi | Bonus in open terrain; the **only** units that can attack citadels |
| Citadels | Act as fortified cities for the troops inside. Only troops in a citadel may attack out of a desert square |
| Fleets | Attack only other fleets, but adjacent land troops can attack them |

**Forts.** Infantry or cavalry left in one square long enough dig in automatically, and the unit summary shows FORT. Forts greatly improve defence and are especially valuable against dragons in open country. Units already in a city, port, tower, fortress or dwarven fortress get no extra fort bonus.

**Surrounded units.** A unit or stack completely surrounded by enemy zones of control loses strength **dramatically** — the way to crack cities and towers.

**Experience.** Troops that see combat may randomly gain quality levels.

### 4.10 Conquest

- Most nations fall when their **capital is captured and held by enemy troops until the beginning of the next turn**. The losing alliance loses that nation's troops and diplomats.
- **Silvanesti** also needs the fortress northwest of the capital and the two towers to the south.
- **Solanthus** also needs the fortress southwest of the capital.
- **Neraka** needs its capital and the tower to the northwest.
- **The Knight countries** (Caergoth, Northern Ergoth, Solanthus and Gunthar) start with high Whitestone allegiance. **None of them counts as conquered until all four have fallen and the Clerist Tower fortress with its infantry has fallen too.**

---

## 5. Campaign & scenario guide

The facts below are from the rulebook (RB) and WP. Everything marked *advice* is strategy reasoned from those rules rather than a documented walkthrough — no published walkthrough for this game was found.

### 5.1 Choosing a start

| | Campaign | Scenario |
| --- | --- | --- |
| Starts | 348 AC (WP) | 349 AC (WP) |
| Highlord | Only Neraka allied | Several allies; several nations already conquered |
| Whitestone | **No allies** | Some allies |
| Notable | You build the alliance from nothing | Silvanesti is besieged by dragons and troops (WP) |
| Recommended for | Two human players, or a hard solo game | **Solo play** (RB) |

### 5.2 Playing Whitestone (solo or two-player)

**Opening — the first year**

1. **Ally the Knight countries first.** They start with high Whitestone allegiance, so they are your cheapest alliances (RB). The first one to join also brings the three **Clerist Tower Knights**.
2. **Send diplomats to the swing nations, allegiance 4–6.** Diplomats are most effective there (RB). *Advice:* because only 25 rating points count per negotiation, spread your diplomats over several nations rather than piling them onto one.
3. **Deploy each new ally defensively.** You may place its units anywhere inside its borders (RB). *Advice:* put infantry in capitals, forts and towers, where STAND keeps the terrain bonus, and give it time to dig forts in open country.
4. **Mind the quest.** Every artifact helps, and the dragonlances above all. When a champion is wounded, WITHDRAW or SEEK AID cost only a small delay, whereas REST PARTY costs a large one (RB). *Advice:* SEEK AID is the fastest heal but risks capture, so use it for low-quality champions and WITHDRAW for your best ones.

**Middle game**

5. **The Highlord's sudden victory is hard to complete.** It needs all four Knight countries *and* the Clerist Tower (RB). *Advice:* holding even one of them blocks it. The **Clerist Tower** (a tower: medium defence bonus, garrisoned by quality-4 Tower Knights) and the island of **Gunthar** (reachable only by sea) are the natural places to dig in.
6. **Solanthus and Silvanesti each need several locations taken.** Solanthus needs its capital plus the southwest fortress; Silvanesti its capital, the northwest fortress and the two southern towers (RB). *Advice:* one stubborn garrison in any of them keeps the whole nation in the war.
7. **Use the terrain.** Dwarven forts give the largest defence bonus in the game; elves and kender are strong in forest, dwarves and ogres in mountains (RB). *Advice:* fight where those bonuses apply, and make the dragonarmies come to you.
8. **Watch fatigue.** −4 % per point, −20 % at 0 OP, and nothing recovers in winter (RB). *Advice:* do not start winter offensives with tired troops; rest them in cities and forts during SEP/OCT.

**Late game**

9. **Time is on your side diplomatically.** As the Highlord's influence spreads, unallied nations drift toward Whitestone (RB). The good dragons join you if you survive long enough (RB).
10. **Dragonlances turn the war.** Once the Silver Arm of Ergoth, the Hammer of Kharas and Pure Dragon Metal are found, your troops get lances that double their strength, cancel the enemy dragons' bonus and can kill dragons (RB).
11. **Going for the kill.** Neraka falls when you hold its capital *and* the tower to the northwest at the start of a turn (RB). *Advice:* bring wizards (free movement, large combat boost) and surround the capital with zones of control before the assault — surrounded stacks lose strength dramatically (RB). Expect a counterattack from the draconians that keep arriving at the capital (RB: 19 over the war).
12. **If you cannot take Neraka,** play for points. Alliances, conquests, kills and captured champions all count (RB). *Advice:* in the final turns avoid HEAVY attacks that cost you as much as the enemy.

### 5.3 Playing Highlord (two-player only)

1. **Front-load your war declarations.** You may declare war on one neutral nation per turn. Early on this can win many allies, but it sometimes backfires, and unallied nations drift toward Whitestone as the game goes on (RB). *Advice:* declare early, while drift is still small.
2. **War is also your key to a neutral's land.** You cannot enter a neutral country. A war declaration makes the nation pick a side at once — so even if it joins Whitestone, it is now an enemy you can invade (RB). *Advice:* this is how you reach a Knight country before it allies on its own terms.
3. **Use subversion against the dragonlance quest.** Post 5–6 allied units (more do nothing) to slow the Whitestone quest (RB). *Advice:* every turn of delay on the lances is a turn your dragons stay decisive.
4. **Use dragons through Dragon Fear.** You get the fear effect while the dragons stay safe. Commit them with ATTACK only when the kill matters. Beware enemy Dragon Orbs and, later, dragonlances, which can kill dragons (RB).
5. **Keep room around the Neraka capital.** Draconian reinforcements arrive only while there is room in or around it (RB). *Advice:* do not jam the capital with other troops.
6. **Spend the irreplaceables carefully.** Soth's undead (quality 7) never get replacements (RB).
7. **The islands need ships.** Gunthar and Northern Ergoth are islands (RB map). *Advice:* line up fleets from whichever coastal nations you win (Sanction has 4; Mithas and Kothas have 4 each) before you commit to the sudden-victory plan. Minotaur infantry is quality 6–7 and gets the Minotaur Banners (RB).
8. **Citadels arrive late.** Only flyers can attack them. Each carries 3 large units plus leaders and wizards, and is the only way to attack out of desert (RB). *Advice:* use them to put troops behind river and mountain lines.

### 5.4 Nation by nation

Locations are read from the rulebook's map of Ansalon; forces from its appendix (base troops / quality). "Capital type" follows the map's legend.

| Nation | Where (RB map) | Capital | Forces (RB appendix) | Notes |
| --- | --- | --- | --- | --- |
| **Blode** | South of Zhakar, north of Silvanesti | Capital | 7 Ogre Inf (130/4) | Ogres can enter and fight well in mountains |
| **Caergoth** | South-west coast of Solamnia | Port city capital | 3 Elite Human Inf (140/5), 2 Elite Human Cav (130/5) | **Knight country** |
| **Goodlund** | South-eastern peninsula | Capital | 4 Kender Inf (130/2) | Kender: forest bonus, taunting |
| **Gunthar** | Small island west of Northern Ergoth | Port city capital | 3 Human Inf (140/3), 2 Elite Human Inf (140/5), 2 Elite Human Cav (130/5), 2 Human Fleet (20/4) | **Knight country**; an island, so it can only be reached by sea |
| **Hylo** | East half of the Northern Ergoth island | Capital | 6 Kender Inf (130/2) | Kender |
| **Kaolyn** | South-west of Solanthus | Dwarven fort capital | 5 Dwarf Inf (180/3) | Very large defence bonus at the capital |
| **Kern** | Small coastal enclave east of Neraka | Capital | 5 Ogre Inf (130/4) | Ogres |
| **Khur** | East of Zhakar, south-east of Sanction | Capital | 5 Human Inf (130/2), 1 Human Cav (130/2) | |
| **Kothas** | Small island in the far east | Port city capital | 4 Minotaur Inf (110/7), 4 Minotaur Fleet (20/5) | Minotaur Banners |
| **Lemish** | South-east of Solanthus | Capital | 4 Human Inf (130/2), 2 Human Cav (130/2) | |
| **Maelstrom** | The whirlpool in the eastern sea | — | 6 Human Fleet (20/4) | Its fleets deploy automatically (RB) |
| **Mithas** | Small island in the far east, north of Kothas | Port city capital | 4 Minotaur Inf (110/6), 4 Minotaur Fleet (20/5) | Minotaur Banners |
| **Neraka** | Centre-east, beyond the mountains east of Throtyl | Capital, plus a tower to the north-west | 8 Mercenary Inf (200/3), 2 Mercenary Cav (150/3); dragons: 2 Red, 2 Blue, 1 Green, 1 Black, 1 White | Highlord's home. The appendix prints a single figure for each dragon (Red/Blue 3, Green/Black 4, White 5) in the base-number column, with no quality |
| **Nordmaar** | North-east, north of Kern | Capital | 4 Human Inf (130/2), 2 Human Cav (130/2) | |
| **Northern Ergoth** | West half of the north-western island | Port city capital | 3 Elite Human Inf (140/5), 2 Elite Human Cav (130/5), 2 Human Fleet (20/4) | **Knight country**; an island |
| **Palanthus** | North coast of Solamnia | Port city capital | 5 Human Inf (130/3), 4 Human Fleet (20/5) | The Clerist Tower lies just to its south-west |
| **Qualinesti** | South of Caergoth, across the strait | Capital | 4 Elf Inf (180/3), 4 Pegasus (84/1) | Elves: forest bonus and 1-OP forest movement |
| **Sanction** | Directly south of Neraka, on a western bay | Port city capital | 3 Human Inf (130/2), 4 Human Fleet (20/4) | |
| **Silvanesti** | The large south-eastern region | Capital, a fortress to the NW and two towers to the S | 6 Elf Inf (180/3), 4 Griffon (240/1), 4 Elf Fleet (20/3) | Must lose all four locations to fall. Besieged at the start of the Scenario (WP) |
| **Solanthus** | Centre of Solamnia | Capital, plus a fortress to the SW | 3 Elite Human Inf (140/5), 2 Elite Human Cav (130/5) | **Knight country**; must lose both locations |
| **Tarsis** | Far south-west, south of Thorbardin | Capital | 3 Human Inf (130/2), 3 Human Cav (130/2) | |
| **Thorbardin** | South of Qualinesti | Dwarven fort capital | 4 Dwarf Inf (180/3) | |
| **Throtyl** | East of Vingaard, toward Neraka | Capital | 7 Hobgoblin Inf (150/2) | |
| **Vingaard** | South-east of Palanthus, north of Solanthus | Capital | 3 Human Inf (130/2), 1 Human Cav (130/2) | |
| **Zhakar** | South of Sanction | Dwarven fort capital | 5 Dwarf Inf (180/3), 4 Griffon (240/1) | |
| **Clerist Tower** | South-west of Palanthus, west of Vingaard | Fortress/tower | 3 Tower Infantry (140/4) join Whitestone (RB) | Must fall for a Highlord sudden victory |

The appendix's "base number" is the number of troops a unit has at full strength. The game's own nation list, in file order, is: Blode, Caergoth, Goodlund, Gunthar, Hylo, Kaolyn, Kern, Khur, Kothas, Lemish, Maelstrom, Mithas, Neraka, Nordmaar, N. Ergoth, Palanthus, Qualinesti, Sanction, Silvanesti, Solanthus, Tarsis, Thorbardin, Throtyl, Vingaard, Zhakar, then Clerist Tower and Soth (RN).

### 5.5 Champions and the artifact race

- **The champions are not named in the rulebook.** The game's own label file carries their names (RN), but the trainer notes did not record them. SAG's DOS play-through names the Whitestone champions it saw in the quest phase: **Tika** and **Berem** (both wounded in the early turns), **Goldmoon, Riverwind, Raistlin, Caramon, Sturm, Flint, Tasslehoff**, and **Laurana**, who was later killed; it also mentions Tanis. These are the heroes of the *Dragonlance* novels. Treat the list as incomplete: it is one player's screen, and no Highlord champions were named [Reported].
- **What matters is quality and time.** Higher-quality champions speed the quest and escape more often (RB). *Advice:* protect your best champions with WITHDRAW rather than gambling them on SEEK AID.
- **Whitestone's goal** is the three lance components. **Highlord's** is to slow that quest with subversion patrols and to make good use of Dragon Orbs and Dragon Lord Armor (RB).

---

## 6. Maps

**No extracted maps exist for this game** in `docs/maps/`, and the trainer does not decode the game's map file, so none are embedded. The repo's earlier strategy guide had a "relational sketch" of Ansalon. It does not match the rulebook map — it put Kern west of Neraka, Hylo next to Goodlund, and Sanction in two places — so it is **not** carried over.

### 6.1 The in-game maps

- **MAP** switches between the **tactical** map (close-up, for moving units) and the **strategic** map (the whole continent).
- **QUAD** centres the cursor on a chosen quarter of the map.
- **RECON** estimates enemy strength in a square before you commit (RB); on the PC it lists every unit type in the stack (DC).

### 6.2 The rulebook's map of Ansalon, in words

*Provenance:* read directly from the "ANSALON" map spread in SSI's 1989 rulebook. Directions are approximate. Light-coloured land belongs to the named nations; the large dark areas belong to **no nation**, so both armies may cross them freely. They include the mountain belt between Solamnia and Neraka, much of the south, and several islands, and they contain a number of unaffiliated fortified cities and towers. For exact geometry use the rulebook map or the game's strategic map.

| Region | What is there |
| --- | --- |
| **North-west islands** | One island holds **Northern Ergoth** (west, port capital) and **Hylo** (east). The small island of **Gunthar** lies to the south-west. Several unaffiliated islands surround them. |
| **Solamnia** (north-west mainland) | **Palanthus** on the north coast, with the **Clerist Tower** in the hills to its south-west. **Vingaard** lies south-east of Palanthus; **Solanthus** in the centre, with a fortress south-west of its capital. **Kaolyn** (dwarven fort) is south-west of Solanthus, **Caergoth** (port) on the south-west coast, **Lemish** to the south-east and **Throtyl** to the east. |
| **The Khalkist heartland** (centre) | Beyond the mountains east of Throtyl: **Neraka** (the map draws its tower just north of the capital; the rulebook text calls it north-west), then **Sanction** (port) directly south. **Zhakar** (dwarven fort) is south of Sanction, **Khur** to its east, and **Blode** to its south. |
| **The north-east** | **Nordmaar**, a large region on the northern coast. **Kern** is a small enclave on the coast east of Neraka. |
| **The eastern sea** | The **Maelstrom** whirlpool sits in open sea east of Kern. The minotaur islands **Mithas** and **Kothas** lie further east. |
| **The south-east** | **Goodlund** on a peninsula south of the Maelstrom. **Silvanesti** covers a large area south of Blode and Khur, with towers north-west and south of its capital. |
| **The south-west** | Across the strait from Caergoth lies **Qualinesti**. Two unaffiliated towers stand between it and **Thorbardin** (dwarven fort) to the south. **Tarsis** is further south. |

**Map legend (RB):** Fortified City, Capital, Port City, Port City Capital, Dwarven Fort Capital, Fortress/Tower.

### 6.3 Unit icons

The rulebook's back cover shows the on-map icons: Human, Ogre, Minotaur, Elf, Dwarf, Kender and Hobgoblin Infantry; Human Cavalry; Draconian; Pegasus; Griffon; Dragon; Wizard; Flying Citadel; Leader; Fleet; and the Whitestone Stack and Highlord Stack markers (RB).

---

## 7. Reference

### 7.1 Special units (RB appendix)

| Side | Units | Base troops | Quality |
| --- | --- | --- | --- |
| Highlord | 9 Baaz Draconian | 200 | 3 |
| Highlord | 10 Kapak Draconian | 150 | 4 |
| Highlord | 2 Soth Undead Infantry | 120 | 7 |
| Highlord | 3 Wizard | 1 | — |
| Highlord | 3 Citadel | 1 | — |
| Whitestone | 3 Tower Infantry | 140 | 4 |
| Whitestone | 1 Gold, 1 Bronze, 1 Silver, 2 Copper, 2 Brass Dragon | 3 each | — |
| Whitestone | 3 Wizard | 1 | — |

Each nation's forces are listed in the table in [5.4](#54-nation-by-nation). The **largest base number in the game is 240** (Griffon), and the highest quality is 7 (Kothas minotaurs and Soth's undead).

### 7.2 Unit types

The game's label file names 12 unit types (RN): `INF`, `CAV`, `FLEET`, `PEGASUS`, `GRIFFON`, `DRAGON`, `CITADEL`, `LEADER`, `DRACONIAN`, `WIZARD`, `DIPLOMAT`, `HERO`.

| Class | Members | Moves | Fights |
| --- | --- | --- | --- |
| Ground | Infantry, cavalry, draconians, leaders, wizards | Land only; mountains only for dwarves, ogres and wizards | Leaders and wizards cannot attack alone |
| Air | Dragons, griffons, pegasi, citadels | 1 OP a square anywhere; always land at the end of movement | Only these can attack citadels |
| Fleet | Fleets | Sea, coast, river, port city | Only against fleets; attackable by adjacent land troops |

### 7.3 Terrain types

The game's 21 terrain names, in file order (RN), with what the rulebook says about each:

| Terrain | Movement (RB) | Defender bonus (RB) |
| --- | --- | --- |
| Grassland | 1 OP | — (presumably the "open terrain" where cavalry and flyers get their bonus) |
| Steppe | 1 OP | Small |
| Forest | 2 OP (elves and kender 1 OP) | Small; large bonus for elves and kender |
| Mountain | Dwarves, ogres and wizards only | Small; large bonus for dwarves and ogres |
| Mtn. Pass | — | Small |
| Tunnel | — | Large (the rulebook table calls it "Dwarven Tunnel") |
| Tunnel Entr. | — | Small |
| River | No ground units unless aboard a fleet; fleets may use it | Medium bonus to a defender attacked from a river |
| Stream | — | Small bonus to a defender attacked from a stream |
| Port City | Stack 3 infantry/cavalry; fleets and air units may end here | Medium |
| Coast | No ground units; fleets only | — |
| Sea | Fleets only | — |
| Maelstrom | Fleets stop on entry, are thrown out at random, and may lose ships | — |
| Glacier | Not described in the rulebook | — |
| Tower | Faster recovery, more replacements | Medium |
| Dwarven Fort | Faster recovery | Very large |
| Fortress | Faster recovery, more replacements | Large |
| Bridge | — | Small bonus to a defender attacked from a bridge |
| Fort. City | Stack 3 infantry/cavalry; faster recovery | Medium |
| Marsh | No ground units (the rulebook calls it "swamp") | — |
| Desert | Only troops inside a citadel may attack out of it | — |

"—" means the rulebook gives no specific rule.

### 7.4 Numbers worth remembering (RB)

| Rule | Value |
| --- | --- |
| Turns | 30 (6 years × 5) |
| Initiative bonus | +25 % OP for all units |
| Fatigue range | 0 (rested) to 24 (exhausted) |
| Fatigue penalty | −4 % combat strength per point |
| Entering combat with 0 OP | −20 % |
| Forest cost | 2 OP (elves/kender 1) |
| ZOC to ZOC | +3 OP |
| Stacking | 2 infantry/cavalry (3 in cities/ports) + 2 flyers + leaders/wizards, max 10 |
| Transport capacity | 1 large unit + 9 leaders/wizards (citadel: 3 large units, 10 total) |
| Item transfer range | 4 squares |
| Diplomats per ally | 2 |
| Diplomat points that count per nation | 25 |
| Useful subversion units | 5–6 |
| Highlord war declarations | 1 per turn |
| Draconian reinforcements | 19, one per turn |
| Quality range | 1–7 |

---

## 8. Tips & strategy

*Advice* except where a source is given.

1. **Diplomacy beats early battles.** You cannot even enter a neutral country (RB), so an alliance is worth more than a won skirmish. Do the diplomatic phase properly every turn.
2. **Read the alliance line.** Allegiance 4–6 nations are where diplomats work best (RB). A Highlord-leaning nation at 8–9 is rarely worth a Whitestone diplomat early on.
3. **Never stack diplomat points past 25** on one nation; the excess is wasted (RB).
4. **STAND in fortified squares, always** (RB). RETREAT or COUNTERATTACK can leave your troops on worse ground.
5. **Let infantry dig in.** Forts matter most in open country against dragons (RB), so leave garrisons in place rather than shuffling them.
6. **Use RECON before you commit,** and LIGHT attacks to wear down a strong position before a HEAVY assault (RB).
7. **Surround before you storm.** A stack completely ringed by enemy zones of control loses strength dramatically (RB). This is the way to take cities and towers.
8. **Wizards are your best units.** They move for free, never tire, and greatly boost the stack they join (RB). Move them to wherever this turn's decisive battle is.
9. **Rest before winter.** Nothing recovers fatigue in winter (RB), so a tired army stays tired until March.
10. **Keep a fleet on PATROL** at each chokepoint. Enemy fleets passing within 1 square are stopped, and patrolling fleets within 4 squares move in on their own (RB).
11. **Avoid the Maelstrom.** A fleet that enters stops and is thrown out at random, possibly losing ships (RB).
12. **Don't waste zero-OP units.** A unit that fights at 0 OP loses 20 % of its strength (RB). Plan moves so your attackers keep some OP.
13. **Gnomish technology is a gamble.** It can halve a stack's strength as easily as double it (RB). *Advice:* give it to a stack whose battle you can afford to lose.
14. **Common mistakes:**
    - forgetting that Solanthus, Silvanesti and Neraka need extra locations held;
    - garrisoning the capital and leaving the second fortress empty;
    - sending a ground army toward mountains it cannot enter (only dwarves, ogres and wizards can);
    - leaving units in an enemy ZOC, where they recover slowly (RB);
    - leaving a capital empty. In SAG's game the computer flew a dragon in and took undefended Caergoth; the local troops then retook it.

---

## 9. Cheats & exploits (no trainer needed)

Tag legend: **[Verified]** = confirmed by two independent sources, or by this repository's own data-file evidence. For documented rules this means the rule appears both in the scanned 1989 rulebook and in the DOS manual text summarised in this repo's trainer notes. **[Reported]** = a single source; untested here.

### 9.1 Built-in cheat codes, debug modes and launch switches

**None are known for this version.** No cheat codes, debug menu or command-line switches appear in the rulebook or the PC Data Card, which documents only `START` (DC). The only cheat page found for the game (CY) lists none, and no other source mentions any. A second research pass ran web searches for cheats, exploits, bugs and the Data Card. It found the Data Card and SAG's play-through, which used no cheats, but nothing new of this kind. The repo's reverse-engineering covered the data files only, not the executable, so the program itself has not been searched for hidden keys. The one legitimate way to change the odds is the opening menu — see [9.3](#93-save-and-file-tricks).

### 9.2 Gameplay exploits and bugs

| Exploit | How | Tag |
| --- | --- | --- |
| **Free movement from ABORT** | Take a unit with **0 OP** and try to move it in any direction; nothing visibly happens. Before leaving the movement menu, pick **ABORT**. The unit gains the OP it would have spent on the square it tried to enter (2 for forest, for instance) and can use them at once. Repeating this can carry a unit across the whole map in one turn, though only into squares it could legally enter. The catch is heavy fatigue, which lowers combat strength (CY). This fits the rulebook's note that ABORT "will sometimes dock your unit 1 fatigue point", but nothing else confirms it. Given the −4 % per fatigue point (RB), it is best used for strategic redeployment, not for units about to fight. | **[Reported]** (CY, PC version; untested) |
| **Dragon Fear without the risk** | Choose DRAGON FEAR instead of ATTACK. The enemy fights poorly and your dragons stay out of the melee, so they risk little (RB; RN). | **[Verified]** |
| **Fight through a blockade and land in one turn** | After naval combat, choose MOVE UNITS to return to movement, then sail on and unload (RB; RN). | **[Verified]** |
| **Patrolling fleets slip past idle ones** | A fleet on PATROL may sail past enemy fleets that are not patrolling (RB). | **[Reported]** |
| **Wizards move for free and never tire** | 0 OP movement over any terrain (they must end on land) and no fatigue (RB; RN). Shuttle them to each turn's key battle for their large combat boost. | **[Verified]** |
| **Encirclement penalty** | A stack wholly surrounded by enemy ZOCs loses strength dramatically (RB). | **[Reported]** |
| **Kender taunting** | Kender attacked by several stacks may goad the attackers into charging one stack at a time (RB). Garrison kender where a multi-stack assault is likely. | **[Reported]** |
| **War declarations as a door-opener (Highlord)** | Declaring war forces a neutral to pick a side at once, which makes it invadable either way (RB; RN). It can backfire. | **[Verified]** |
| **Holding one Knight-country position blocks the Highlord's win** | No Knight country counts as conquered until all four and the Clerist Tower have fallen (RB). | **[Reported]** |
| **Exact recon on the PC** | On the PC, RECON lists every unit type under an icon or stack, your own or the enemy's, where the rulebook only promises an estimate (DC). Use it before every attack: it tells you exactly what you are hitting. SAG notes that the map otherwise shows a stack as a generic shield. | **[Reported]** (DC; PC only) |
| **Advance into the gap** | The PC adds an Advance option when you attack: a successful attack moves the attacker into the beaten unit's square (DC). Use it to push through a line in one turn, or decline it to keep a good defensive square. | **[Reported]** (DC; PC only) |
| **Crowding the Neraka capital** | Draconian reinforcements arrive only "as long as there is room in or around the Neraka capital" (RB). Read literally, a jammed capital would block them; this is untested. | **[Reported]** |

**Bugs:** none documented in any source found.

### 9.3 Save and file tricks

| Trick | How | Tag |
| --- | --- | --- |
| **Save every movement phase** | SAVE is on the `COMBAT SAVE MENU DELAY(#) JOY/KEY` menu and works at any time during the movement phase (RB). Save after moving and before choosing COMBAT; if a key battle goes badly you can reload and plan the turn differently. Whether replaying the same orders gives the same dice has not been tested. | **[Reported]** (RB documents saving; the reload pattern is untested) |
| **Back up your saves** | The disk has no copy protection, and both the rulebook and the PC Data Card tell you to make a backup copy (RB; DC). On the PC each save is a file named by the letter you choose (A–Z), then the month and year, for example `AMAR348` for save A of March 348. You can only save to the drive you started the game from, and you can delete one save by name or a whole letter group (DC). Under DOSBox, copy the save files or the whole `LANCE` folder before a big offensive. | **[Verified]** (RB; DC) |
| **Keep many saves** | Because the save letter is part of the name and the turn date is added, using a new letter each turn keeps a separate save per turn rather than overwriting one slot (DC naming scheme; *advice*). | **[Reported]** (DC) |
| **Stack the setup in Whitestone's favour** | On the opening menu set **C) Level of play = 1** (major Whitestone advantage), **D) Strength-HL = 1** (60 %), **E) Strength-WS = 5** (140 % per RB; see the note in [2.2](#22-the-opening-menu)), **F) Replacements-HL = 1**, **G) Replacements-WS = 5**, and play the **Scenario** (RB; RN). This is the game's own difficulty system, not a cheat. | **[Verified]** (the 5 = 140 % value is RB only) |
| **Alliance level** | H) Alliance level raises the chance of any alliance succeeding (RB; RN). It applies to both sides, but Whitestone does more alliance work in a solo game. *Advice:* a high setting helps the player who is building a coalition from scratch. SAG raised it from 3 to 5 on others' advice "to get things happening faster". | **[Verified]** |
| **Speed up the computer's turns** | Set `DELAY(#)` to 1, the fastest (RB), and raise DOSBox's cycles if the AI is still slow. | **[Reported]** (RB for DELAY) |
| **Copy-protection question** | Answer it from the rulebook. The question list is not reproduced here; the scanned rulebook in [section 10](#10-sources) is the reference. | — |

No hex-editing or executable patches are described here.

For direct memory/save editing, see the [War of the Lance trainer](../WarOfTheLanceTrainer/README.md).

---

## 10. Sources

**Primary**

- *War of the Lance* rulebook, Strategic Simulations, Inc., 1989. It covers the introduction, objectives, Apple and C64 loading, the opening menu, every phase and menu, magic items, reinforcements, movement, combat, the terrain tables, the Ansalon map, the unit appendix, the unit-icon chart and the credits. Scanned copy: <https://www.gamesdatabase.org/game/microsoft-dos/war-of-the-lance> (PDF: <https://www.gamesdatabase.org/Media/SYSTEM/Microsoft_DOS//Manual/formated/War_Of_The_Lance_-_Strategic_Simulations.pdf>).
- **This repository:**
  - `WarOfTheLanceTrainer/README.md`, `AGENTS.md`, `docs/ReverseEngineering.md` and `docs/StrategyGuide.md`, together with the decoded tables in `src/WarOfTheLanceTrainer/Game/GameFacts.cs` (nation, side, unit-type, terrain and season names read from the game's own `NAT.DAT`, `WL2.DAT` and `MENU.DAT`) and the RE notes on `WL.UNT`/`SCEN.UNT` (28 vs 80 placed units) and on the Scenario's battle-worn draconian and mercenary strengths.
  - The earlier `docs/StrategyGuide.md` was written from the DOS manual text and was cross-checked here. Corrections:
    - Strength level 5 is 140 % per the scanned rulebook, not 120 %.
    - Its map sketch is geographically wrong.
    - It said a defender who retreats "halves" its losses; the rulebook only says losses "will be cut".
    - It omitted the alliance (ALLY) step, the allegiance and alliance-level scale and the 25-point diplomat cap, the magic items, the reinforcement rules, the conquest rules for multi-location nations, and the terrain combat table.
  - The RE notes' description of WINTER as "the recovery/replacement turn" also contradicts the rulebook, which says units recover **no** fatigue in winter.

- **DC:** *War of the Lance* IBM PC and Compatibles Data Card (SSI, 1990): installation into `LANCE`, `START`, no copy protection on the disks, opening-menu keys, save-file names, and the PC changes to RECON, the keypad `5` key, QUAD and the Advance option. Scan: <https://www.mocagh.org/ssi/warlance-refcard.pdf> (the same site also holds the rulebook, <https://www.mocagh.org/ssi/warlance-manual.pdf>).

**Secondary**

- **SAG:** Ray Hardgrit, "Dungeons & Dragons Games Vol. 11: Silver Box – War of the Lance (MS-DOS)", *Super Adventures in Gaming*, 16 February 2026. A DOS play-through: the champion names seen in the quest phase, numeric-keypad movement, crossing streams, the alliance-level advice and the dragon taking undefended Caergoth: <https://superadventuresingaming.blogspot.com/2026/02/dungeons-dragons-games-vol-10-silver.html>
- Wikipedia, "War of the Lance (video game)" — designers, platforms and release years, the Campaign/Scenario start years (348/349 AC) and end date (Mar/Apr 354 AC), the Scenario's besieged Silvanesti, sales, and the *Dragon* #158 review: <https://en.wikipedia.org/wiki/War_of_the_Lance_(video_game)>
- Jimmy Maher, "Opening the Gold Box, Part 5: All That Glitters is Not Gold", *The Digital Antiquarian*, 2017 — sales of 15,255 copies: <http://www.filfre.net/2017/03/opening-the-gold-box-part-5-all-that-glitters-is-not-gold/>
- *Computer Gaming World* #70 (April 1990) and #75 (October 1990), "Conversions Received" lists (C64 and IBM versions), from the CGW Museum scans: <https://www.cgwmuseum.org/galleries/issues/cgw_70.pdf>, <https://www.cgwmuseum.org/galleries/issues/cgw_75.pdf>. A text search of issues #56–#84 (OCR text, so a miss is possible) found no review or hints for the game.
- Cyberly, "War of the Lance Cheats & Codes for PC" — the zero-OP ABORT movement trick: <https://www.cyberly.org/game-cheats/pc/war-of-the-lance.html>
- ClassicReload, "War of the Lance" — "choose EGA graphics at the first screen" for the DOS version: <https://classicreload.com/war-of-the-lance.html>

**Tried but unavailable.** MobyGames, Lemon64 and Oldgames.sk refused automated access (HTTP 403). The Dragonlance Fandom wiki, Cheatbook and several other guessed pages returned errors; C64-Wiki has no page for the game. No GameFAQs FAQ, strategy guide or hint book for this game was found. The first pass had no web search. The second pass ran four searches (cheats/exploits/bugs, the Data Card and verification question, and two for the champions' names). They produced the Data Card and SAG, and no cheat sources beyond CY.

**Still unconfirmed.** The full champion lists for both sides and their quality ratings; the verification-question answer key; whether the PC build differs from the rulebook anywhere other than the points the Data Card lists.

**Confidence legend.** Rules and numbers marked RB are SSI's own documentation. [Verified] and [Reported] tags in section 9 are defined at the start of that section. Statements marked *advice* are strategy derived from the documented rules and have not been tested in play.
