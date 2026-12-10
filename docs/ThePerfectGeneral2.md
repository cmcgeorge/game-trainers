# The Perfect General II — Clue Book & Strategy Guide

*Quantum Quality Productions (QQP), 1994 · Covers: the IBM PC DOS CD-ROM release at **version 1.01** (the v1.01 CD plus the ten "Revised" scenarios the update installs on the hard disk), played under DOSBox / DOSBox-X*

> **Spoiler levels.** Sections 1–4 are spoiler-light. Section 5 (Campaign & scenario guide) lists every scenario's forces, reinforcements, weather and objectives, including the "Great Unknown" scenarios the game deliberately keeps secret. This is a wargame, so there is no story to spoil, but if you like discovering a battlefield for yourself, read only the doctrine in 5.1.

## Contents

1. [The game at a glance](#1-the-game-at-a-glance)
2. [Getting started](#2-getting-started)
3. [Controls](#3-controls)
4. [How the game works](#4-how-the-game-works)
5. [Campaign & scenario guide](#5-campaign--scenario-guide)
6. [Maps](#6-maps)
7. [Reference](#7-reference)
8. [Tips & strategy](#8-tips--strategy)
9. [Cheats & exploits (no trainer needed)](#9-cheats--exploits-no-trainer-needed)
10. [Sources](#10-sources)

---

## 1. The game at a glance

### What kind of game it is

*The Perfect General II* (TPG2) is a turn-based, two-sided tactical wargame on a hex map. One side is the **Attacker** (red), the other the **Defender** (blue). In most scenarios each side gets a budget of **buy points**, spends it on a custom army chosen from 16 generic unit types (infantry, bazookas, armoured cars, four weights of tank, three kinds of artillery, aircraft, mines and forts), places the army in its allowed regions, and then fights for **victory point (VP) regions** — mostly towns, airfields and terrain features. The units are deliberately generic ("medium tank", "airplane") rather than specific vehicles; a 1996 review summed the design up as "like chess on a battlefield".

### How you win

- Every turn ends with a **Score** phase. Each VP region you own at that moment adds its value to your score, so holding a town for ten turns is worth ten times its printed value. Ownership is settled **at the end of the turn**, not the moment a unit walks in.
- When the scenario's turn limit runs out, the higher score wins. Long-game scores are converted to a short-game equivalent for the records.
- In **Balanced** play (the default competitive mode) the scenario is played twice with the sides swapped, and the two halves are added together, so a lopsided scenario still produces a fair result.
- A side that is beaten early can **resign** (v1.01, see 4.11) — the current VP ownership is then projected over the remaining turns.
- In a **campaign** the Attacker must achieve a stated goal in each battle to go on to the next (see 4.13).

### What is in the box

| Content | Count | Notes |
|---|---|---|
| Stand-alone scenarios | 80 | 70 on the CD, plus the 10 "Revised" scenarios installed to the hard disk by v1.01. Filed in 12 categories (7.9). |
| Campaigns | 4 | Battle of the Bulge (4 battles), Desert Fox (4), Eclipse of the Rising Sun (9), The Kursk Campaign (3) — 20 campaign battles. |
| Computer opponent | 5 levels | Shown as `Level 1`…`Level 5` in the player setup and battle records. |
| Multiplayer | Hot-seat, modem, null-modem | Two humans on one PC always use full view (no hidden units). |
| Graphics | 2 tile sets, zoom | A schematic "Classic" set and a more detailed "Master" set, each at two zoom levels. |

The CD also carries some 65 narrated video "tip" screens (`VIDEO\TIP*.FLC/PCX/SND`) recorded by the QQP staff credited as "actors"; their content is not transcribed here.

**Credits** (from the in-game *About* screen): designers Bruce Williams Zaccagnino and Andrew Visscher; programmer Andrew Visscher; graphics Timothy R. Cuccolo; 3-D art Jeff Birns; music and sound Ken Norris; historical scenarios Bill Sarubbi; manual Steve Cohen, edited by Peter Alexander.

### Versions

| Version | What changed (from `UPDATE1.DOC`, shipped with v1.01) |
|---|---|
| 1.00 (1994) | Original CD release. |
| 1.01 (CD dated May 1995; also a downloadable patch, `TPG2UP1.ZIP`) | Ten scenarios corrected and installed to `SCEN\` on the hard disk as "- Revised" (Stormy Conflict, Air Superiority, Strike Force Delta, Dual Island Invasion, Little Rivers, Surrounded, 3 Point Assault, Be Quick Be Slow, Fight in the Hills, No Person's Land). With a 1.00 CD they can appear twice in the list — play the ones marked **Revised**. **Alt+O / Alt+S** toggle music / sound effects. Fixed a bug when transporting units with more than 127 units in play (the cap remains 250 units per side). Scenario description viewable during purchase, region selection and on the recon map. Recon-map VP markers get colour-coded shadows showing the current owner. Added **resignation**. |

### Running it today

- **It is a protected-mode program.** `TPG2.EXE` runs under Borland's 16-bit DPMI extender, which the game ships itself (`RTM.EXE`, `DPMI16BI.OVL`), so DOSBox and DOSBox-X need nothing extra.
- **Install from the CD.** `INSTALL.EXE` on the CD offers a **Minimal** install (~6 MB; the CD must stay in the drive for the whole game) or a **Full** install (~30 MB; the CD is needed only while the game starts). It then runs `PGSETUP.EXE`, which sets the sound card, music driver and the path to the CD; run `PGSETUP` again later to change them. Choose the Full install under DOSBox.
- **DOSBox recipe.** Mount the game folder as `C:` and the CD image as a CD drive (for example `imgmount d tpg2.iso -t iso`), run `D:\INSTALL`, then start the game with `TPG2` from the install folder with the CD image still mounted. One widely circulated pre-installed package simply runs `imgmount y "TPG2.iso" -t cdrom` and then `tpg2.exe`, with `machine=svga_s3`, `memsize=63` and `cycles=15000` in its `dosbox.conf` **[Reported]**.
- **Copy protection.** The only check is that the CD (or its image) is present. The program's text contains no manual look-up quiz.
- **Problems on real DOS / old Windows** (from `UPDATE1.DOC`; they do not apply to DOSBox but explain old forum complaints): the title screen locks up with Microsoft mouse driver 9.01 plus a PS/2-style bus mouse under the plain DOS memory manager (use driver 8.2 or another DPMI-providing memory manager); some QEMM set-ups need QEMM unloaded; in a Windows 95 DOS box, set a fixed extended-memory limit (3 MB suggested) or start-up takes over a minute, and expect sound and mouse-edge problems. The game needs only about 500 KB of free conventional memory.

---

## 2. Getting started

### 2.1 The main menu

| Option | What it does |
|---|---|
| About The Perfect General II | Credits. |
| New Game – One Computer | One or two players at one PC, against each other or the computer. Then choose **Play a Single Scenario** or **Play a Full Campaign**. |
| Play by Modem | Modem or null-modem (direct) play; both PCs must run the same version. |
| Reload a Saved Game | Lists `SAVE\*.SAV`; you can also delete saves here. |
| Study Battle Record | Per-player history: graphs of your last 25 scores against each opponent type, your best rank, and that battle's "Officer's Club" top five. |
| Check Top Scores – All Games | The top scores or running averages for every game played, by opponent type. |
| Quit | Back to DOS. |

### 2.2 Setting up a battle

1. **Pick the battle.** The scenario list offers *Play*, *Show Recon Map* and *View Description*. Always read the description: it gives the turn count, both sides' buy points, reinforcement schedule, weather and special rules (Section 5 reproduces these). The campaign list adds *View Campaign*, which shows each battle and its goal.
2. **Rule options** (saved as your defaults with *Save*):

| Option | Choices | What it means |
|---|---|---|
| Game type | Balanced / Player 1 is Attacker / Player 1 is Defender | Balanced plays twice with sides swapped. Campaigns are never Balanced. |
| Game length | Short / Long | Long adds turns and usually more buy points (the "a/b" figures in Section 5 are short/long). Campaigns always use Short. |
| Kill style | Full kill / Partial kill | Full: any hit destroys the target. Partial: hits add damage equal to the firer's *Damage* value; the unit dies once its accumulated damage exceeds its hit points. |
| Hit style | Always hit / Random hit | Random rolls against the hit tables (7.3); unit types and terrain modify the chance. |
| Sighting style | Full view / Limit to LOS | Full view shows every unit (you still need line of sight to *shoot*). LOS hides enemies none of your units can see. Two humans on one PC always get full view. |
| Mines are | Hidden until found / Always visible | Hidden mines are revealed only when a unit tries to enter the hex; the other player still cannot see a mine you found until he finds it too. |
| Environment effects | Variable / Predetermined | Variable: weather events happen only if their percentage chance comes up. Predetermined: every listed event happens. |
| Units in friendly cities | Not repaired / Repaired | Repaired: damaged *vehicles* regain 1 point per turn while they stay in a VP city. |
| Player 1 / Player 2 | Human / Computer (Level 1–5) / Modem | Names are created here and used by the battle records. |
| Delays | Response, Message, Movement | Lower is faster. The *Response* delay is your window to call passing or return fire, so do not set it too low. |

3. **Region selection** (some scenarios): pick the stated number of shaded regions to place in; the same regions are used by later reinforcement events.
4. **Unit purchase.** The top line shows *Buy Points Remaining*, points used and units purchased; the bottom shows how many **placement hexes** and **airfields** you have, and the small world map shades your placement areas white. Arrow buttons raise or lower each unit type. *Done* moves on to placement.
5. **Placement.** Put each unit in a marked hex (one unit per hex). Right-click or Space removes a unit you just placed. New units may go into new forts. Planes must go on a runway, and never on an airfield the enemy controls.

### 2.3 Your first games

- **Learn the turn first.** Start with *Full view*, *Random hit*, *Partial kill*, *Mines always visible* against computer **Level 1**, and play as the Defender, who can sit still and learn the phases.
- **Good first scenarios** (all short): **Surrounded – Revised** (6 turns, 120 v 200 points, no airfields), **Dual Island Invasion! – Revised** (8 turns, 50 points each plus 50 more on each of turns 2–4, both sides invading), **Strategic Strike** (10 turns, small fixed forces — no shopping), and **Little Rivers – Revised** (9 turns, no airfields). The existing trainer guide suggests `QUICK` as the "smallest" battle; it is actually *Be Quick Be Slow*, an 11-turn, 375-point Surgical Strike battle — not a beginner's map.
- **Then the AI levels and the categories.** *Little Jewels* are the short ones; *Set Piece Setup* removes shopping; *Surgical Strike* restricts which units you may buy; *The Great Unknown* hides everything until play begins.
- **Watch the computer play itself.** Set both players to Computer to see how the AI handles a map before you play it. Press **Ctrl+Q** while the computer is thinking to end the game, quit to DOS, or let it continue.

### 2.4 Building an army

There is no single right army — the scenario's terrain, turn count and *Surgical Strike* restrictions decide. These guidelines come from the unit tables in Section 7:

| Role | Buy | Why |
|---|---|---|
| Hold ground cheaply | Infantry (1 pt), Bazookas (3) | Infantry give the most hit points per point (3 HP for 1). Bazookas fire with the *armour/artillery* gun table — 90% at range 1 against anything — and reach 8 hexes against soft targets and 6 against light tanks. |
| Main battle line | Medium Tanks (8), Heavy Tanks (12) | The heavies reach 13 hexes against soft targets and 6 against heavy tanks, have 15 HP, and carry anti-aircraft fire. Mediums are the cheap all-rounder. |
| Breakthrough / anchor | Elephant Tank (15) | 21 HP, 9 damage, the longest gun in the game (16 hexes against soft targets, 8 against heavy tanks) and AA fire, but it moves only 3. |
| Indirect fire | Heavy Artillery (20), Mobile Artillery (14), Light Artillery (9) | Heavy artillery bombards out to 26 hexes; mobile artillery moves 5 and fires the same turn it plots. Artillery that is not plotted can fire directly instead. |
| Scouting and raids | Armoured Cars (5; 6 with MG) | Move 11 — twice a medium tank — and carry passengers; an AC w/MG can fire during movement. |
| Anti-air | Machine Guns, AC w/MG, Heavy and Elephant Tanks | The four AA-capable types (7.1). |
| Shaping | Mines (3), Forts (2) | Mines deny ground (an engineer-built minefield has two charges, so it can stop two units); new units can be placed straight into new forts. |
| Air power | Planes (15) | 66% kill chance (50% against elephant tanks), but 1 HP, they need an airfield you control, and they are worthless on a map without one. |

Practical rules: do not buy more units than you have placement hexes (the purchase screen shows the count, and placement stops at the maximum **[Inferred]**); buy a vehicle for every artillery piece that has to move, since Light and Heavy Artillery have 0 movement; and keep a few cheap units to garrison VP towns you take.

---

## 3. Controls

The game is mouse-driven with keyboard equivalents. Two cursors matter: the **yellow** cursor marks the *current unit*, and the **white** target cursor is what you move to pick a hex, target or destination. Commands also appear as buttons on the right edge of the screen and in the **Orders** menu.

### 3.1 Cursor and selection

| Action | Mouse | Keyboard |
|---|---|---|
| Move the target cursor | Move the mouse | Arrow keys |
| Choose a hex, target or destination | Left button (hold to choose a move destination) | Enter |
| Make the unit under the cursor current | Right button | Ctrl+S (*Select Unit*) |
| Remove a just-placed unit or new fort (placement) | Right button on it | Space |
| Stop a moving unit | Click either button | Any key |
| Call passing fire on a moving enemy | *Fire* button | F |

A moving unit also stops by itself when it sights a new enemy, so you can change its orders.

### 3.2 Phase commands

| Key | Command | Phases |
|---|---|---|
| N | Next Unit (Next Unit Type during placement) | All interactive phases |
| Space | Next Target (or Next Passing Firer in passing fire) | Direct fire, return fire, passing fire, ACMG fire |
| I | Ignore Unit for this phase (or cancel passing/ACMG fire) | All |
| Ctrl+S | Select the unit under the cursor | All |
| Ctrl+P | Phase Complete | All |
| Y | Sentry Unit (skip it permanently; select it to move it again) | Movement |
| Ctrl+F | Fortify (dig in; lost when the unit moves) | Movement |
| Ctrl+E | Give Engineer Orders | Movement |
| T | Load / Unload transported unit | Movement |
| A | Fire an unfired Armoured Car w/MG | Movement |
| — | Clear Off Shore Art Plots | Mobile-artillery plot phase |

When you plot Light or Heavy Artillery the game asks **Barrage** or **Non-Barrage** (4.5).

### 3.3 Menus and other keys

| Control | Effect |
|---|---|
| Game menu | Game control: saving, the auto-save toggle, resignation (v1.01) and the music/sound toggles. |
| Display menu | Display layers, the recon map, and the **LOS** menu: *Show LOS* (grey out everything not visible from one hex), *LOS All Units* (grey out everything none of your units can see), *Exit LOS View*. |
| Zoom / Zin / Zout buttons | Change the map scale. |
| Alt+M | Reset the mouse. |
| Alt+O / Alt+S | Toggle music / sound effects (v1.01). |
| Ctrl+Q (while the computer is thinking) | Menu to end the game, quit to DOS, or let the computer players continue. |

### 3.4 Recon map layers

Reached from the purchase screen, region selection, the scenario list and during play. Toggle: **Placement Locations** (attacker red, defender blue), **Neutral Countries** (white), **Campaign Regions**, **Victory Points** (each region's value, with an owner-coloured shadow in v1.01), **Map Labels**, **Unit Display** (coloured blocks, obeying the sighting rule), and **View Description**.

### 3.5 Modem play

The terminal screen's keys are **F10** connect as primary player (the one who picks the game and rules), **F5** dial, **F6** answer, **F7** hang up, **F8** echo on/off, **F4** exit, **F1** help. During a connected game **F3** sends your opponent a message (F1–F7 pick its "mood") and **F4** drops the connection.

---

## 4. How the game works

### 4.1 The turn

| # | Phase | What happens |
|--:|---|---|
| 0 | Unit Placement | Place newly bought units, reinforcements and new forts. |
| 1 | Mobile Artillery plot + final airplane targeting | Plot Mobile Artillery and any off-shore artillery. A plane given a target last turn now picks its **final** hex, anywhere within 2 hexes of its initial target (ignoring it keeps the initial target). |
| 2 | Artillery Fire | Plotted artillery fires. No input. |
| 3 | Light/Heavy Artillery plot + initial airplane targeting | Plot Light and Heavy Artillery for **next** turn and set **initial** plane targets. Unplotted artillery may instead fire directly later or be picked up by a vehicle; a plane with no target may fly to another friendly airfield in range. |
| 4 | First Direct Fire | Any eligible unit fires at a visible enemy. |
| 5 | Movement | Move, load and unload, fortify, give engineer orders, fire an unfired AC w/MG, assault by moving onto an enemy. The other player may call passing fire on each moving unit. |
| 6 | Second Direct Fire | Last chance to fire this turn — always use it. |
| 7 | Score | VP regions are scored. No input. |

### 4.2 Scoring, ranks and records

- Each VP region's value is added to its owner's score in every Score phase; ownership changes take effect at the end of the turn. Campaign scores of "more than 3,000 points" (Section 5) show how quickly this adds up.
- In Long games the final score is converted to a short-game equivalent.
- Final evaluations award a rank: 2nd Lieutenant, 1st Lieutenant, Captain, Major, Lt. Colonel, Brig. General, Major General, Lt. General, **Perfect General**. The score thresholds for each rank are not documented. A second search (December 2026) of the game's help text, the v1.01 executable's text and the surviving text of the first game's manual found no threshold table either, so the thresholds remain unknown.
- *Study Battle Record* keeps your last 25 results per battle, side and opponent (Human or Computer level 1–5), in the `HISTORY` folder.

### 4.3 Direct fire

- A unit fires at most once per turn — in phase 4 or 6, as return or passing fire, or (AC w/MG only) during movement; the game refuses a second shot ("That unit has already fired!"). A unit that has fired cannot assault.
- **Range** depends on both the firer and the target (7.2): a medium tank reaches 10 hexes against infantry but only 5 against a heavy tank and 3 against an elephant tank.
- **Hit chance** (Random hit) comes from the firer's *attack style* against the target's *defence style* and the range (7.3). Armour and artillery guns start at 90% and fall to 22% at 13 hexes; infantry and engineer weapons are short-ranged and poor against armour; machine guns hit infantry 75% of the time at every range out to their 5-hex maximum but barely scratch armour.
- **Altitude:** a unit firing from higher ground than its target gets extra range (the hit tables include two extra range rows for this).
- **Passing fire** at a moving unit is resolved as if the target were one hex further away.
- **Return fire:** a unit that is shot at may fire back at once; only that unit may respond.
- **Damage:** under Partial kill each hit adds the firer's *Damage* (Infantry 2 … Elephant Tank 9) to the target; the target dies once the total exceeds its hit points.

### 4.4 Assault (overrun)

- Only Armoured Cars, Light, Medium, Heavy and Elephant Tanks can assault, by moving onto an enemy unit; the assaulting unit must not have fired yet. The game asks you to confirm.
- Odds are in 7.4: a heavy tank overruns infantry or artillery 95% of the time but beats an elephant tank only 30% of the time.
- **Any** unit, fired or not, can run over an enemy plane or airfield. Every plane there is captured and destroyed, and the airfield stays yours until an enemy unit enters it, even if you leave.
- At night you may not assault, nor move adjacent to an enemy unit (the game's movement messages).

### 4.5 Artillery

| Type | Plot in | Fires | Bombard range | Notes |
|---|---|---|---|---|
| Mobile Artillery | Phase 1 | Phase 2 of the same turn | 11 | Moves 5; if not plotted, it can fire directly later in the turn. |
| Light Artillery | Phase 3 | Phase 2 of the **next** turn | 13 | 0 movement; must be towed. |
| Heavy Artillery | Phase 3 | Phase 2 of the next turn | 26 | 0 movement; must be towed. |
| Off-shore / off-map artillery | Phase 1 | Phase 2 | Scenario-defined | Granted by scenario rules ("2 offshore shots per turn"); it cannot be ignored — you must plot every shot. |

- **Barrage**: the target hex is under fire for the whole turn; units moving into it can be destroyed, and it blocks line of sight. The game warns you before you move into a barraged hex. **Non-Barrage**: damage only in the artillery-fire phase.
- You can only plot onto locations one of your units can see and that are in range; the cursor greys out the rest.

### 4.6 Air power

- A plane is bought for 15 points, sits on a runway, and attacks in two steps: an initial target in phase 3, then a final hex within 2 hexes of it in phase 1 of the next turn. Kill chance is 66% (50% against elephant tanks).
- Planes cannot attack other planes. Machine Guns, AC w/MG, Heavy Tanks and Elephant Tanks fire anti-aircraft and can shoot an attacking plane down (planes have 1 HP).
- Flight range is set by the scenario (25 or 30 hexes in most briefings). An untargeted plane can rebase in the movement phase, but only to an airfield you own and within range.
- You cannot place planes on an airfield the enemy controls. Many scenarios give a side a free plane each turn "if there is room on the runway" — keep your runways clear.

### 4.7 Movement and terrain

- Movement is paid in fuel: each terrain costs a different amount, and the game refuses a move the unit cannot afford. Roads and railroads give a movement bonus. The *Blood Bath* briefing states that units move 22 hexes along a railway; two briefings note that **light tanks move fastest through woods**.
- Forests block line of sight. Rivers are crossed at bridges, and snow can **freeze rivers** so they can be crossed (*Frozen Rivers*). The game asks for confirmation before you enter a minefield, a barraged hex or a neutral country.
- One unit per hex. Most vehicles can carry most non-vehicle units: drive onto the passenger and press **T**, then unload into a clear hex. Artillery with 0 movement can only move this way.
- **Fortify** (Ctrl+F) gives a unit that stays put a defensive bonus; moving cancels it.

### 4.8 Engineers

Engineers (5 points, move 2) take special orders with **Ctrl+E**. Every order takes **2 turns**:

| Order | Effect |
|---|---|
| Build Minefield | New minefield with 2 charges. |
| Disarm Minefield | Removes a minefield (1 turn if only 1 charge is left). |
| Build a New Bridge | Over a river, but not at a fork. |
| Repair / Destroy Road Bridge or RR Bridge | ±1 strength point; the bridge falls when its last point goes. |
| Repair / Destroy Road or RR Tracks | Cratering a road or railway removes its movement bonus. |
| Build a Fortress | Adds defence in the hex. |
| Clear Forest | Removes a line-of-sight blocker and speeds movement. |

### 4.9 Weather and environment

Briefings list Fog, Rain, Snow, Night and Thaw events by turn, sometimes with a percentage chance (Variable rule). Documented effects: at **Night** you cannot assault or move next to an enemy, and **Snow** can freeze rivers. Each condition has its own screen palette. The historical scenarios also time air reinforcements to the weather — Bastogne, for example, gives the US no aircraft during its opening fog turns. Other effects of fog and rain (on sight or movement) are not documented for this game.

For comparison only, the first game's manual (*The Perfect General*, 1991) gives visibility limits of **25 hexes on a clear day, 10 in fog and 5 at night**. It also says a unit may not move next to a spotted enemy at night, and that clear terrain can move more slowly because of "mud and storms". **[Reported]** for the first game. Whether *The Perfect General II* keeps the same visibility figures is **unconfirmed**. The night movement rule matches this game's own help text.

### 4.10 Reinforcements, neutrals and limits

- Reinforcements arrive as buy points (bought and placed in phase 0) or as fixed units, in named regions, from map edges, through ports and airfields, or in randomly chosen zones. Many scenarios pay **points per town owned** every few turns, which rewards early expansion.
- **Neutral countries**: entering one is allowed (with confirmation) and may be worth big VPs, but the moment you violate its border your opponent receives that country's army as reinforcements.
- At most **250 units per side** can be in play.
- With the Repaired rule, vehicles heal 1 point per turn in a VP city.

### 4.11 Resignation (v1.01)

- After a Score phase a player is *forced* to offer resignation if he has no units and no unconditional reinforcements to come, if the enemy owns every VP region, or if the enemy has achieved the campaign goal. Humans may offer to resign on any turn after the first.
- The opponent sees the projected final score, the number of unowned VP regions and whether the campaign goal is met, and may accept or refuse. On acceptance, the VP ownership from the end of the previous turn is extended over the remaining turns.
- The computer accepts a resignation only if it owns all the VPs and has achieved the campaign goal.

### 4.12 Campaigns

- A campaign is a chain of scenarios, always played short and never Balanced. In each one the Attacker has a goal; reaching it earns the Attacker a bonus and continues the campaign, and failing it gives the Defender a bonus and ends the campaign.
- Goal types: **score more than N points**; **destroy N defender buy points**; **occupy the campaign regions with at least N points of units** (you need not control them); **control all campaign regions** (each occupied by a friendly unit with no enemy in it).
- Surviving units carry over: "*N* unit points have been carried over from the last scenario and have been added to your available buy points." Do not throw your army away in the last turn of a battle.

---

## 5. Campaign & scenario guide

The figures below are taken from the scenario files' own briefings (v1.01). Buy points are written **short/long**; a single figure applies to both, and campaigns always use the short value.

### 5.1 General doctrine

**As the Attacker**

1. *Opening.* Read the reinforcement schedule and work out when the Defender's help arrives — most scenarios are won by striking before it does. Spend on mobility and firepower rather than garrison troops. Put heavy artillery where it can reach the first VP line from your placement area.
2. *The assault rhythm.* Plot Light/Heavy Artillery on the hexes you will attack *next* turn; fire everything in phase 4; move armour up in phase 5 (assault soft targets and artillery, never fresh heavy armour); finish in phase 6. Barrage to block the Defender's sight lines and movement routes.
3. *Middle game.* Take VP regions early — each turn held pays again. Leave a cheap unit in every town you take. Raid airfields with armoured cars: an overrun destroys every plane parked there.
4. *Late game.* With a few turns left, only regions you will still hold at the end of the turn count. In a campaign, weigh the goal against the units you will carry into the next battle.

**As the Defender**

1. *Opening.* Fortify on VP regions and high ground. Put bazookas and infantry in woods and towns where tanks must come close, and keep heavy armour back to fire at range. Spread mines across the approaches.
2. *Middle game.* Use return and passing fire — a target moving through your field of fire is shot at range + 1, but every hit counts. Keep AA units near anything worth bombing. Counter-attack only to retake VP regions before the Score phase.
3. *Late game.* You do not need to win the fight, only to keep the score. Hold, and let the clock work.

### 5.2 Battle of the Bulge campaign

The Attacker is the German army; every goal is an **occupation** goal (get N points of units into the campaign regions; you do not have to control them). The Defender (US) may not buy heavy or elephant tanks in any of these battles.

| # | Battle | Turns | Buy points A / D | Key rules | Campaign goal |
|--:|---|---|---|---|---|
| 1 | Bastogne | 10 | 300 / 125 | No aircraft at start; US planes from turn 5, plus 1 per turn from turn 8 while the US holds the airport. US +25 on turns 2, 5, 6 and 7. Fog turns 1–3 (100/80/70%), rain 4, clear 5–7, snow from turn 8. *Operation Grief*: the computer places 1 engineer on turns 4, 6 and 8 in one of 7 random hexes. | 50 points of units into the western area, or across the river next to Bastogne and Houfalize. |
| 2 | Battle for St. Vith | 10 | 325 / 175 | No aircraft until turn 9, then 2 US planes per turn while the US holds the airport. US +25 on turns 3, 5, 6 and 8. Fog turns 1–3, clear 4–7, rain 8–10. *Operation Grief* engineers appear behind US lines near bridges and junctions on turns 2, 3 and 5. | 50 points to the designated hexes on the west (Ourthe River) side. |
| 3 | Race to the Meuse | 9 | 275 / 150 | US +25 on turns 3, 5 and 7 at 2 of 4 random areas, plus 1 plane per turn on turns 3–7. Fog/rain turns 1–2, clear 3–7, snow 8–9. | 50 points into the campaign regions. |
| 4 | The Panzers Last Chance | 9 | 300 / 160 | US +25 on turns 3 and 5; 1 plane per turn on turns 3–8. Fog turns 1–3 (100/50/25%), rain 4 (50%), clear 5–8, snow 9. | 100 points of units in the campaign regions on the far side of the map. |

*Playing it:* the whole campaign is a race against the weather. The early fog turns are when US air power is absent; push your armour through on turns 1–4 and leave slower infantry to mop up. St. Vith's planes do not arrive until turn 9, so St. Vith is the battle to be bold in. The goals only need units *in* the regions — keep a solid stack alive there at the end rather than spreading out.

### 5.3 Desert Fox campaign

The Attacker is the Axis. In all four battles the Attacker may not buy heavy artillery and the Allied Defender may not buy elephant tanks, heavy artillery or mobile artillery ("the feared mobile 88": only the Axis may select mobile artillery). Plane range is 30 hexes. Port towns let their owner bring reinforcements in by sea instead of from the map edge, and **Tobruk** is the most important of them.

| # | Battle | Turns | Buy points A / D | Key rules | Campaign goal |
|--:|---|---|---|---|---|
| 1 | Siege of Tobruk | 10 | 150 / 150 | Axis +75 on turn 2 (east edge or port), +25 on turns 4, 6, 7 and 8. Allies +20 on turns 4–8 (west edge or port). Hellfire Pass on the east edge is a VP region. | Score more than 3,000 points. |
| 2 | Crusader | 10 | 225 / 250 | The Axis gets only half movement on turn 1. Both sides reinforce on turns 2–7. | Destroy at least 150 defender buy points. |
| 3 | Cauldron | 12 | 250 / 225 | Night on turns 2 and 7. The forts in the Cauldron and Knightsbridge Box are worth 20 apiece; Hellfire Pass is *not* a VP region here. Whoever holds Tobruk may reinforce there. | Control the Cauldron and Tobruk, according to the briefing. The same note also says Bir Hacheim, its surrounding hexes and the 2 airport hexes satisfy the condition — check *View Campaign* for the exact goal. |
| 4 | Montgomery's Stand | 10 | 150 / 150 in the briefing, but really **250 / 200** (v1.01 errata) | No heavy artillery (Axis); no heavy or mobile artillery or elephant tanks (Allies). Axis +50 on turn 2 and +25 on turn 4; Allies +25 on turns 2, 4, 6 and 8. | Occupy the 2 campaign regions — El Alamein and its surrounding hexes, and the area south of El Hammam next to the easternmost airport — with at least 60 points of units. |

*Playing it:* Tobruk's 3,000-point target rewards taking VP regions early and holding them, so drive for the ports in the first few turns, then dig in. In Crusader the goal is destruction, not ground — fight from range with mobile artillery and heavy tanks, and let the Allies counter-attack into you. The Cauldron forts are worth 20 each per turn; take one and fortify it. At El Alamein the flanks are closed (the sea on one side, the Qattara Depression on the other), so the 60 points must go straight through.

### 5.4 Eclipse of the Rising Sun campaign

Nine amphibious battles in the Pacific; the US is the Attacker. Recurring rules: invaders land on beach hexes, often with **half movement on their first turn ashore**; the Attacker gets off-shore naval artillery and free planes while it holds airfields (if there is room on the runway); and in several later battles the Japanese receive small infantry / machine-gun / bazooka groups in hidden spots — caves, jungle and mountains.

| # | Battle | Turns | Buy points A / D | Key rules | Campaign goal |
|--:|---|---|---|---|---|
| 1 | Bloody Ridge (Guadalcanal) | 20 | 110 / 50 | No elephant tanks for the Defender. Long, steady reinforcements for both sides (Japanese 50, 40, 75 and 100 on turns 2–7). US lands on beaches; Japanese arrive from the south, west and east edges. US off-shore shot on odd turns, plane on even turns. | Control Henderson Field, the fighter strip, Bloody Ridge and Kukum on Lunga Point. |
| 2 | New Guinea | 10 | 100 / 100 | Defender: no heavy or elephant tanks, no heavy artillery. US +100 on turn 2; a plane every 2 turns while holding either airport. 10% rain on even turns. | Score 3,500 or more. |
| 3 | Return to Guam | 8 | 100 (in 6 of 9 invasion areas) / 125 | Defender: no heavy or elephant tanks, no heavy artillery. US +50 on turns 2 and 3; off-shore artillery on turns 1–6. | Hold the southern ridge, the airport at Pago Bay, Merizo, Finaguyac and Tarague. |
| 4 | Seizure of Tinian | 6 | 150 (6 of 9 beaches) / 135 | Defender: no heavy tanks, elephant tanks or heavy artillery. US +85 on turn 2; 2 off-shore shots and 1 plane per turn. Japanese pop-up squads in 3 of 5 dense hexes on turns 2–11. | Control the 3 airports. |
| 5 | MacArthur Returns (Luzon) | 12 | 250 (8 of 11 landing sites) / 220 | Defender: no heavy or elephant tanks, no heavy artillery. US +100 on turn 3 and +140 on turn 5; Japanese +110 on turn 3. Airports are VP regions. | Control Manila and the 3 airports. |
| 6 | Mount Suribachi (Iwo Jima) | 8 | 250 / 175 | Defender: no heavy or elephant tanks. No reinforcements. 50% rain from turn 2. VP areas: the 2 airports, the top of Mount Suribachi and Hill 390. | Hold Mount Suribachi and Hill 390. |
| 7 | Operation Iceberg (Okinawa) | 8 | 130 (6 random beaches) / 190 | Defender: no heavy or elephant tanks, no heavy artillery. US +100 on turn 2; 1 off-shore shot per turn; a plane per turn while holding an airfield. | Control all 3 airports. |
| 8 | Operation Olympic (Kyushu, "what if") | 15 | 200 (any beach) / 300 | Defender: no heavy artillery or elephant tanks. US +145 on turns 2 and 4, +50 on turn 6; Japanese +100 on turn 3, +50 on turn 5. 1 bomber shot per turn. The 3 islands with airports act as aircraft carriers. Paratroops on turns 2 and 4 (3 infantry, 2 machine guns, 1 bazooka, 1 engineer in any of 20 hexes). Japanese militia arrive every third turn (turns 4–15) only in areas the Japanese still control. | Hold Kagoshima, Nagasaki and Kokura. |
| 9 | Operation Coronet (Honshu, "what if") | 14 | 100 (7 of 10 beaches) / 225 (anywhere) | No heavy artillery for either side; no heavy or elephant tanks for the Defender. US +100, +175, +100, +175 on turns 2, 4, 5 and 11; Japanese +35, +50, +35, +200 on the same turns. A plane on every even turn, an off-shore shot on every odd turn. | Control Tokyo, Osaka and Kobe. |

*Playing it:* in the landings, never put everything ashore on one beach — the Defender sees where you land and concentrates. Use the first turn's off-shore shots on whatever can see your beaches, and grab an airfield quickly, since it produces a free plane every turn. In Olympic, the militia only arrive in areas the Japanese still control, so overrunning those areas shuts the trickle off **[Inferred from the briefing]**. Coronet's big wave on turn 11 favours the Japanese (200 against 175): take the three cities before it lands.

### 5.5 The Kursk campaign

The Germans attack; the Soviet Defender may not buy heavy or elephant tanks in any of the three battles (so the elephant tank — modelled on the German "Ferdinand", per the briefing — is the Attacker's alone).

| # | Battle | Turns | Buy points A / D | Key rules | Campaign goal |
|--:|---|---|---|---|---|
| 1 | Battle for Orel | 16 | 320 / 240 | Plane range 30. German +60 on turn 2, then small top-ups; Soviets +35 on turns 2 and 3, then +10/15/15 and +50 on turn 16. | Score more than 3,000 points. |
| 2 | The Tigers are Burning | 14 | 375 / 230 | Plane range 25. Germans +40 on turn 2; Soviets +50 on turn 2 and +30 on turns 4, 6, 8, 10 and 12, at the east edge or airports. | Score more than 3,000 points. |
| 3 | The Kursk Salient ("what if") | 14 | 300 / 200 | Plane range 25. Soviets +20 at intervals in designated areas; Germans +50 from the north (turn 5), south (turn 8) and west or north (turn 14). | Destroy 150 buy points of enemy forces. |

*Playing it:* Orel and the Tigers are score goals, so grab VP regions early and hold them; the Soviet reinforcements arrive steadily, so a slow, cautious start loses. Your elephant tanks outrange everything the Soviets can buy — use them to kill at 8–16 hexes rather than leading assaults (they only win 40% of assaults even against other elephant tanks). In the Salient you only need kills; let the Soviets come to you between the two flanking reinforcement groups.

### 5.6 Stand-alone scenarios by category

The game files each scenario under one category (the scenario list's own index; the help file explains each):

- **Historical** — real battles, balanced to their historical odds; "(What if)" versions are campaign battles with different forces.
- **Special Battlefields** — maps from the original tabletop game, designed for playability.
- **Destination Island** — island invasions, sometimes by both sides at once.
- **Even Stevens** — roughly equal starting forces.
- **The Great Unknown** — nothing is revealed in advance; placement locations (and some reinforcements) are random.
- **Infantry Battles** — mostly foot soldiers.
- **Infiltrators!** — no clear front line; placement areas scattered around the map.
- **Little Jewels** — small, quick battles.
- **Mutual Neutral** — neutral countries rich in VPs, whose armies join your opponent the moment you invade.
- **Random Ecstasy** — each side starts with one city and a small force, in random places.
- **Set Piece Setup** — fixed armies instead of buy points.
- **Surgical Strike** — each side may buy only certain unit types.

`Turns` and `Points` are short/long; "Air" is the number of airports. "Revised" marks the v1.01 hard-disk versions.

| Scenario (file) | Turns | Points A / D | Air | Notes |
|---|---|---|---|---|
| **Historical** | | | | |
| Ambush at Tay Ninh (`TAYNINH`) | 10/15 | 100/120 v 200/220 | 5 | Vietnam, 1972. Defender reinforcements are air-dropped (half movement on arrival). Attacker may not buy heavy or elephant tanks, planes or mobile artillery. |
| Berlin's Last Stand (`BERLIN`) | 8/10 | 350/390 v 250/260 (US, west) + 350/380 (Soviets, east) | 12 | "What if" US drive on Berlin with an airdrop on turn 3. Defender carpet-bombing (off-map artillery) on turns 3, 5 and 8; Attacker +20 in Berlin on even turns. |
| Counterattack at Rostov (`ROSTOV`) | 13/18 | 375/400 v 275/300 | 12 | 1941. Rain chance rising to 40%, then snow; reinforcements from several edges. |
| Invasion of Laos (`LAOS`) | 10/15 | 110/130 v 90/110 | 4 | Lam Son 719, 1971. Both sides arrive piecemeal in random zones; Attacker gets a plane every turn and off-shore artillery (3 shots on turns 3, 5, 6 and 12). |
| Liberation of Kuwait (`KUWAIT`) | 15/22 | 300/330 v 200/225 | 6 | Attack overland from the south or land from the sea. Attacker off-shore shot on odd turns 3–21; Defender off-map artillery every fourth turn. |
| MacArthur Returns (What if) (`MCARTHUR`) | 12/24 | 250/300 v 290/340 | 3 | The campaign battle with 30% more Japanese. |
| New Guinea (What if) (`GUIN2`) | 10/20 | 100/125 v 100/125 | — | The campaign battle with a long-game option. |
| Operation Coronet (What if) (`COR2`) | 14/23 | 200/240 v 300/325 | 4 | Larger forces than the campaign finale. |
| Operation Olympic (What if) (`OLYM2`) | 15/22 | 300 v 300 | 6 | The invader at 150% of the campaign version. |
| Panzers at Kiev (`KIEV`) | 12/18 | 370/400 v 300/325 | 20 | 1941 encirclement; 90% rain on turns 8–9. |
| Persian Stalingrad (`PERSIAN`) | 12/30 | 325/360 v 165/190 | 9 | Abadan, 1980. Defender gets small non-armour groups around Abadan every other turn; frequent rain. |
| Quang Tri Province (`QUANGTRI`) | 15/21 | 300/360 v 185/225 | 3 | 1972. Rain on turns 1–4, then 50%. Defender planes from turn 5 and naval gunfire from turn 5 — attack while the weather is bad. |
| Seizure of Tinian (What if??) (`TIN4`) | 6/12 | 75/90 v 70/80 | 3 | Half the campaign forces; landing on 6 of 9 beaches. |
| Skirmish at Khafji (`KHAFJI`) | 9/13 | 50/75 v 60/90 | 11 | 1991. Tiny start, big waves for both sides; Defender off-map artillery every turn from turn 2; night on turns 5 and 9. |
| Stalingrad (`STALIN`) | 14/20 | Attacker listed in three groups (125/200 SE, 250/290 SW, 100/100 in Stalingrad) v 200/250 — check the placement layer, the briefing's columns are ambiguous | 0 | The north-east city pays its owner 30 on even turns, the north-west city 20 on odd turns. |
| The Korsun Pocket (`KORSUN`) | 11/16 | 375/400 v 325/350 | 15 | 1944; snow and rain chances throughout. |
| The Kursk Salient (What if) (`KURSK2`) | 14/22 | 600/700 v 400/500 | 9 | Double the campaign forces; plane range 25. |
| The Panzers Last Chance (What if) (`PANZ2`) | 9/13 | 140/160 v 70/80 | 1 | Americans at 40% of historical strength. |
| **Special Battlefields** | | | | |
| Big River (`BIGRIV`) | 14/21 | 110/140 v 90/125 | 0 | Defend the capital, Issia; both sides get large reinforcements on turns 4 and 7. |
| Coup D'Tat (`COUP`) | 15/30 | 225/250 v 250/280 | 5 | Civil war with no front line: 10 of 15 random set-up zones; ports give 20 points every other turn; airports give a plane per turn. |
| Flank Attack (`FLANK`) | 8/18 | 225/300 v 175/250 | 8 | Centre cities score most; flank cities bring reinforcements (port 15 on odd turns from turn 3, airport cities 10 every other turn). 50% snow on turns 5, 8, 11. |
| Four Points – Four Battles (`FCORNERS`) | 14/30 | 525/575 v 300/400 | 0 | Defender starts in the four corners of the map. |
| Hill Country (`COUNTRY`) | 10/14 | 300/400 v 135/200 | 2 | Take Surinam; the river narrows to a fjord, so go through the mountains past Manaus. Defender +100/160 on turn 6 from the eastern road. |
| Long Desert Winds (`BGAFR`) | 16/24 | 450/500 v 200/260 | 6 | Koroi pays its owner 20 points every turn — take it and hold it. |
| Split Battle (`SPLIT`) | 11/23 | 490/600 v 275/400 | 4 | Assault across the river; no reinforcements. |
| The Bridge Encounter (`BRIDGE`) | 14/22 | 525/600 v 290/400 | — | River valley; Crestone is the key. Defender +100/145 on turn 7 from the west. |
| The Burma Road Miracle (`BURMA`) | 16/24 | 350/400 v 100/150 | 1 | Jungle: the Defender hides in the trees, and artillery and engineers must clear forest to see. Frequent reinforcements both ways. |
| The Great Road Conflict (`ROAD`) | 14/20 | 600/700 v 300/400 | 0 | Defend the road; fog on turns 3 and 6. |
| The Little African Coast (`LTLAFR`) | 12/16 | 325/400 v 140/200 | 0 | Oran (20 a turn), Rabat (30) and Fuijib (20) feed whoever owns them. |
| The Water Center (`SJC1`) | 16/19 | 250/350 v 275/390 | 5 | Race for Dansk and Blight (50 points each from turn 5) and Calfo (30 from turn 6). |
| **Destination Island** | | | | |
| An Important Conflict (`BIGISL`) | 20/27 | 65/90 v 50/75 (random starts) | 10 | Bali, Alo and Tina pay 30 a turn from turn 2, but only with the nearby airport also owned. Attacker off-shore artillery on turns 1–6. |
| Islands Exotica (`HILLISL`) | 19/34 | 210/275 v 220/300 | 6 | 10 points per town owned on turns 3, 6, 9 and 12; Attacker off-shore shot every turn. |
| Islands of One (`ISLOFONE`) | 14/24 | 400/475 v 300/360 | 2 | Join the Attacker's northern and southern forces; Defender off-map artillery on turns 5–12. |
| Of Central Importance (`ISL2`) | 12/30 | 450/475 v 225/260 | — | Simultaneous attack on every island; the Defender's turn-5 wave (250/290) is bigger than the Attacker's (200/250). |
| The Wonder Islands (`MULTI1`) | 14/26 | 400/440 v 250/295 | 7 | Defender reinforces at five towns from turn 3 — take them. Fog on turns 7–9. |
| Tinian Plot (`TIN2`) | 12/21 | 250/290 v 80/110 | 3 | Attacker +100 on turn 6; Defender 10 per town from turn 4. |
| Treasure Islands (`ISLAND`) | 15/17 | 100/125 v 130/155 | 0 | Attacker air-dropped onto interior lakes; Defender must cover the whole island. |
| **Even Stevens** | | | | |
| Big Woods, Big Points (`WOODS`) | 12/18 | 325/375 v 310/340 | 2 | The big VPs are in the woods; the Defender can mass east or west at the start. |
| Kabec (`KABEC`) | 18/23 | 225 v a fixed Defender (20 bazookas, 5 engineers, 2 heavy, 2 elephant and 4 medium tanks, 4 machine guns) | 0 | A tongue-in-cheek, modernised take on an 18th-century British–French battle in Canada. Defender reinforcements on turns 5, 8, 11 and 14 plus a long-range off-map shot every turn. |
| Sparse Islands (`SPARCE`) | 14/23 | 110/150 v 110/150 | 2 | Double invasion, island hopping. |
| The Light Tank's Specialty (`LTANK`) | 11/29 | 240/300 v 230/280 | 2 | Light tanks are fastest through the woods — the key unit here. |
| **The Great Unknown** (nothing revealed in advance) | | | | |
| Classic Frontline (engineer's delight) (`FRONTLIN`) | 11/17 | ? | ? | |
| Misty Rivers (`MISTY`) | 10/15 | ? | ? | |
| Taking it All (`SHORE`) | 16/22 | ? | ? | |
| The Longest – The Bloodiest (`BLOOD`) | 25/36 | ? | ? | |
| **Infantry Battles** | | | | |
| Blood Bath (`BLOODY`) | 9/11 | Fixed: 30 bazookas, 14 MG, 40 infantry, 6 engineers, 2 light artillery v 10 bazookas, 21 MG, 20 infantry, 10 engineers, 8 mines | — | Use the railway — units move 22 hexes along it. |
| Railroad Mayhem (`RAILROAD`) | 14/20 | 110/130 v 70/90 | 3 | Only mines, infantry, machine guns, light artillery, bazookas and engineers. Artillery can cut the railway; engineers can rebuild it. |
| **Infiltrators!** | | | | |
| Forming the Line (`SPOTTY`) | 14/21 | 150/175 v 125/155 | 1 | You start scattered — form a line before moving out. Night on turns 5 and 10. |
| Massacre from the Sky (`AIR2`) | 11/13 | 140/190 v 60/100 | 5 | Control Valleyfield and Carmanville; fog on turns 2, 4 and 6. |
| The Great Bay Battle (`4BRIDGE`) | 10/12 | 400/430 v 190/225 | 2 | Snow every turn except a thaw on turn 7; Hamlord and St. Gilles are the killing ground. Defender long-range off-map artillery on turns 3, 5 and 7. |
| The Power Sweep (`SPOT2`) | 10/10 | 350 v 200, scattered | — | Attacker gets a plane per turn from turn 5 if it owns the airport; Defender +75 on turn 4. Rain on turns 8–9. |
| **Little Jewels** | | | | |
| Arrow Point – The Navy's Hand (`ARROW`) | 16/19 | 400/450 v 150/200 | 0 | The Defender gets 7 off-shore shots every turn; reinforcements depend on holding Booligal and Nowra. |
| Dual Island Invasion! – Revised (`DUALINV`) | 8/14 | 50 v 50 | 1 | Both sides invade at 3 of 5 points; +50 each on turns 2–4. Whoever holds Bindle Airport at the start of turn 4 gets a plane. |
| Just Desserts (`DESERT`) | 12/16 | 300/425 v 200/225 | 1 | Bordertown is central (but a game has been won without it); artillery is effective in the soft sand; the one airport matters. |
| Little Air Superiority (`LAIR`) | 7/11 | 375/425 v 175/225 | 6 | Defender +90/100 on turn 6 in the north-east plus 2 off-shore shots on turns 6–7. |
| Little Gem (`SWAMPED2`) | 9/12 | 275/310 v 175/210 | 0 | Swamp or desert? The farm at the far left is the most valuable VP region. |
| Little Rivers – Revised (`JEWEL2`) | 9/12 | 210/250 v 160/200 | 0 | Attacker +20 in the north-west on turns 2–6; Defender +10 in the south-east on turns 3–9; snow on turns 2, 5, 8. |
| Simply Unusual (`SURR3`) | 7/11 | 325/400 v 250/300 | 0 | Can the Attacker join its separated forces? |
| Surrounded – Revised (`SURR2`) | 6/7 | 120/170 v 200/210 | 0 | The Defender is stronger and can strike Tecko or Esquel; fog on turns 1 and 6. |
| Swamped (`SWAMP`) | 12/17 | 150/175 v 75/100 | 0 | Fight through the swamps; the lower-left and centre towns pay income. Aquidauana "may not be as important as you think". |
| The Black Forest (`BLACK`) | 8/10 | 200/240 SW + 275/300 SE v 290/340 | 2 | A bottleneck: pound it with planes, artillery and light tanks. Snow on turn 6. |
| **Mutual Neutral** | | | | |
| Neutral Supremo (`SUPREM`) | not stated | 90/110 v 50/65 | 0 | Sullivan and Manes are crucial; 10 points per city from turn 2. |
| Should I? (`SHOULD`) | 12/18 | 200/240 v 100/150 | 1 | Everything outside the start areas is neutral. Attacker 5 off-shore shots on turns 4–7. |
| The Neutral Dilemma (`NEUT`) | 16/19 | 275/375 SE + 250/325 NW v 90/140 SW + 275/350 NE | 0 | "Don't even think of not invading." |
| **Random Ecstasy** | | | | |
| Conflicts of Infinity (`SLTEAD`) | 25/44 | 50/70 v 50/70 in random cities | 5 | 15 points per city owned every turn from turn 2 — expand fast. |
| Gung Ho Combat (`CHALLGE`) | 18/32 | 110/120 v 75/85 in random cities | 0 | 10 points per city owned every turn from turn 2. |
| Stormy Conflict – Revised (`STORMY`) | 16/26 | 275/300 v 250/275 | 6 | 5 points per town from turn 5; night on turn 8, snow on turns 9–11. |
| **Set Piece Setup** (fixed armies) | | | | |
| Air Superiority – Revised (`AIR`) | 8/11 | Fixed | 6 | Attacker armour and artillery (4 heavy, 2 elephant tanks, 10 light and 2 heavy artillery, …) against the Defender's 12 planes, 20 bazookas and 10 armoured cars. Attacker 2 off-shore shots on turns 1–2. |
| Frozen Rivers (`FRIVER`) | 17/24 | Fixed, large | 5 | Use the 2 bridges at once; when the river freezes the Attacker can push across anywhere. |
| Mano-A-Mano (`SURROUND`) | 17/19 | Fixed, small | 4 | Both sides get big reinforcements on turn 6; Defender 3 long-range off-map shots on turns 15–17. |
| Now What?? (`NOWWHAT`) | 11/14 | Fixed, two groups each | 2 | Split or join your groups; Darante and Samarovo are pivotal. |
| Octa-Spider (`SPIDER`) | 12/28 | Fixed | 3 | Attacker armour (8 heavy, 6 elephant tanks, 8 mobile artillery) against Defender infantry (30 infantry, 20 bazookas). Town income on turns 4 and 8. |
| Strategic Strike (`STRIKE`) | 10/12 | Fixed, small | 0 | Mechanised against infantry; who controls Namlea? Rain on turns 4–5. |
| Strike Force Delta – Revised (`DELTA`) | 7/12 | Fixed | 1 | Break through two thin channels; Buri Hill may decide it. Attacker +2 heavy tanks, 10 armoured cars and 7 medium tanks from the north on turn 3. |
| The Great Classic (`STAND`) | 9/12 | Fixed | 2 | Massed armour (19 medium, 15 heavy, 12 elephant tanks) against massed artillery (5 mobile, 10 light, 10 heavy). |
| Trapped (`TRAPPED`) | 15/22 | Fixed, very large | 0 | The Defender has enemies front and back; Attacker +8 elephant tanks and 8 armoured cars on turn 8. |
| **Surgical Strike** (restricted purchases) | | | | |
| 3 Points Assault – Revised (`POINT`) | 11/17 | 240/300 v 160/225 | 0 | Attacker only machine guns, light and heavy tanks; Defender only bazookas, light and heavy artillery and infantry. Turn-6 reinforcements are armoured cars and heavy artillery only. |
| Be Quick Be Slow – Revised (`QUICK`) | 11/16 | 375/450 v 110/200 | 0 | Attacker slow and heavy (medium and heavy tanks, all artillery); Defender fast (infantry, armoured cars, light tanks, mobile artillery). +20 each per turn. Control the centre. Night on turn 6. |
| Fight in the Hills – Revised (`HILLS`) | 9/12 | 300/375 v 200/290 | 3 | Attacker AC w/MG, light tanks, mobile artillery; Defender AC w/MG, medium tanks, planes, elephant tanks. |
| No Person's Land – Revised (`PERSON`) | 15/25 | 600/675 v 425/550 | 2 | Long lists of allowed types for both; reinforcements on turns 6 (Attacker) and 7 (Defender). |

Two scenarios carry a different category in their own description text than in the scenario index: *Strike Force Delta* and *Octa-Spider* both call themselves "Random Ecstasy" but are filed (and play) as Set Piece Setup.

---

## 6. Maps

No maps have been extracted from this game's files for this guide, and none are drawn here. The game's own sources are better anyway:

- **In-game recon map** (3.4) — the authoritative picture of every scenario. Turn on *Victory Points*, *Placement Locations*, *Campaign Regions* and *Map Labels* before you spend a point.
- **The printed map book** that came with the game shows the scenario maps; scans circulate with the abandonware releases (the trainer's notes refer to it as `28339_MapB.pdf`).
- The named places on each campaign map follow the history: Bastogne, Houfalize, Clervaux and the Our River (Bastogne); St. Vith, Malmédy, Stoumont and the Ourthe (St. Vith); Dinant, Celles and the Meuse (Race to the Meuse); Tobruk, Gazala, Bir Hacheim, Sidi Rezeg and Hellfire Pass (the first three Desert Fox battles); El Alamein, Alam Halfa Ridge and Ruweisat Ridge (Montgomery's Stand).

---

## 7. Reference

### 7.1 Units

From the shipped `UNITINFO.DOC`; the same cost, hit-point and damage figures sit in the game's own unit table in memory, which the trainer's reverse engineering matched. Order is the document's; on the purchase screen **Mine** comes first.

| Unit | Cost | Move | Bombard range | Hit points | Damage | Repairable | AA fire | Attack style | Defence style |
|---|--:|--:|:-:|--:|:-:|:-:|:-:|:-:|:-:|
| Infantry (INF) | 1 | 1 | — | 3 | 2 | | | Infantry | Infantry |
| Machine Gun (MGUN) | 3 | 1 | — | 3 | 4 | | Yes | MG | Infantry |
| Engineer (ENG) | 5 | 2 | — | 4 | 6 | | | Engineer | Infantry |
| Bazooka (BAZ) | 3 | 1 | — | 3 | 4 | | | Armour | Infantry |
| Armoured Car w/MG (AC w/MG) | 6 | 11 | — | 3 | 4 | Yes | Yes | MG | Armoured car |
| Armoured Car (AC) | 5 | 11 | — | 3 | 2 | Yes | | Armour | Armoured car |
| Light Tank (LTANK) | 6 | 7 | — | 6 | 3 | Yes | | Armour | Armour |
| Medium Tank (MTANK) | 8 | 6 | — | 8 | 4 | Yes | | Armour | Armour |
| Heavy Tank (HTANK) | 12 | 5 | — | 15 | 6 | Yes | Yes | Armour | Armour |
| Mobile Artillery (MobART) | 14 | 5 | 11 | 6 | 6 | Yes | | Armour | Armour |
| Light Artillery (LART) | 9 | 0 | 13 | 1 | 6 | | | Armour | Infantry |
| Heavy Artillery (HART) | 20 | 0 | 26 | 1 | 6 | | | Armour | Infantry |
| Plane | 15 | 40–60 hex round trip | 20–30 | 1 | 66% kill (50% v elephant tank) | | | Plane | Plane |
| Mine | 3 | — | — | — | — | | | — | — |
| Fortification | 2 | — | — | — | — | | | — | — |
| Elephant Tank (ETANK) | 15 | 3 | — | 21 | 9 | Yes | Yes | Armour | Armour |

### 7.2 Maximum firing range (attacker rows, defender columns)

IN infantry · MG machine gun · EN engineer · BZ bazooka · AM AC w/MG · AC armoured car · LT/MT/HT light/medium/heavy tank · MA mobile artillery · LA/HA light/heavy artillery · PL plane · ET elephant tank.

| Firer | IN | MG | EN | BZ | AM | AC | LT | MT | HT | MA | LA | HA | PL | ET |
|---|--:|--:|--:|--:|--:|--:|--:|--:|--:|--:|--:|--:|--:|--:|
| INF | 5 | 5 | 5 | 5 | 1 | 1 | 1 | 1 | 1 | 1 | 5 | 5 | 0 | 1 |
| MGUN | 5 | 5 | 5 | 5 | 2 | 2 | 2 | 0 | 0 | 2 | 5 | 5 | 0 | 0 |
| ENG | 5 | 5 | 5 | 5 | 1 | 1 | 1 | 1 | 1 | 1 | 5 | 5 | 0 | 1 |
| BAZ | 8 | 8 | 8 | 8 | 8 | 8 | 6 | 4 | 2 | 6 | 8 | 8 | 0 | 1 |
| AC w/MG | 5 | 5 | 5 | 5 | 2 | 2 | 2 | 0 | 0 | 2 | 5 | 5 | 0 | 0 |
| AC | 6 | 6 | 6 | 6 | 6 | 6 | 3 | 1 | 0 | 3 | 6 | 6 | 0 | 0 |
| LTANK | 8 | 8 | 8 | 8 | 8 | 8 | 6 | 4 | 2 | 6 | 8 | 8 | 0 | 1 |
| MTANK | 10 | 10 | 10 | 10 | 10 | 10 | 8 | 6 | 5 | 8 | 10 | 10 | 0 | 3 |
| HTANK | 13 | 13 | 13 | 13 | 13 | 13 | 11 | 8 | 6 | 11 | 13 | 13 | 0 | 4 |
| MobART | 13 | 13 | 13 | 13 | 13 | 13 | 11 | 8 | 6 | 11 | 13 | 13 | 0 | 4 |
| LART | 13 | 13 | 13 | 13 | 13 | 13 | 11 | 8 | 6 | 11 | 13 | 13 | 0 | 4 |
| HART | 13 | 13 | 13 | 13 | 13 | 13 | 11 | 8 | 6 | 11 | 13 | 13 | 0 | 4 |
| PLANE | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 |
| ETANK | 16 | 16 | 16 | 16 | 16 | 16 | 13 | 10 | 8 | 13 | 16 | 16 | 0 | 5 |

Planes attack through the air-strike procedure, not direct fire; no unit can fire directly at a plane.

### 7.3 Chance to hit (%) by range

Columns are the target's defence style. `*` marks the normal maximum range; the rows beyond it apply only with the altitude bonus or passing fire (range + 1).

| Range | Armour gun v Armour | v Arm. car | v Infantry | Infantry gun v Armour | v Arm. car | v Infantry | Engineer v Armour | v Arm. car | v Infantry | MG v Armour | v Arm. car | v Infantry |
|--:|--:|--:|--:|--:|--:|--:|--:|--:|--:|--:|--:|--:|
| 1 | 90 | 90 | 90 | 20* | 20* | 75 | 50* | 50* | 65 | 45 | 55 | 75 |
| 2 | 80 | 80 | 80 | 20 | 20 | 65 | 25 | 25 | 50 | 20* | 25* | 75 |
| 3 | 71 | 71 | 71 | 20 | 20 | 50 | 12 | 12 | 35 | 15 | 15 | 75 |
| 4 | 63 | 63 | 63 | | | 35 | | | 20 | 15 | 15 | 75 |
| 5 | 56 | 56 | 56 | | | 20* | | | 10* | | | 75* |
| 6 | 50 | 50 | 50 | | | 10 | | | 5 | | | 75 |
| 7 | 45 | 45 | 45 | | | 5 | | | 2 | | | 75 |
| 8 | 40 | 40 | 40 | | | | | | | | | |
| 9 | 35 | 35 | 35 | | | | | | | | | |
| 10 | 32 | 32 | 32 | | | | | | | | | |
| 11 | 28 | 28 | 28 | | | | | | | | | |
| 12 | 25 | 25 | 25 | | | | | | | | | |
| 13 | 22* | 22 | 22 | | | | | | | | | |
| 14 | 19 | 19 | 19 | | | | | | | | | |
| 15 | 16 | 17 | 17 | | | | | | | | | |
| 16 | | 15* | 15* | | | | | | | | | |
| 17 | | 13 | 13 | | | | | | | | | |
| 18 | | 11 | 11 | | | | | | | | | |

"Armour gun" covers every unit whose attack style is Armour: bazookas, plain armoured cars, all four tanks and all three artillery types. The AC w/MG and machine gun use the MG columns.

### 7.4 Assault odds (%)

Only these five types can assault; every other unit's row is 0.

| Assaulter | IN | MG | EN | BZ | AM | AC | LT | MT | HT | MA | LA | HA | PL | ET |
|---|--:|--:|--:|--:|--:|--:|--:|--:|--:|--:|--:|--:|--:|--:|
| AC | 80 | 80 | 80 | 60 | 45 | 40 | 30 | 20 | 10 | 30 | 80 | 80 | 0 | 5 |
| LTANK | 85 | 85 | 85 | 70 | 55 | 50 | 40 | 30 | 20 | 40 | 85 | 85 | 0 | 10 |
| MTANK | 90 | 90 | 90 | 80 | 65 | 60 | 50 | 40 | 30 | 40 | 90 | 90 | 0 | 20 |
| HTANK | 95 | 95 | 95 | 90 | 75 | 70 | 60 | 50 | 40 | 50 | 95 | 95 | 0 | 30 |
| ETANK | 97 | 97 | 97 | 95 | 85 | 80 | 70 | 60 | 50 | 60 | 97 | 97 | 0 | 40 |

(The PL column is 0 because a plane on an airfield is captured by simply driving onto it — 4.4.)

### 7.5 Value at a glance (derived from 7.1–7.2)

| Unit | Cost | HP per point | Reach v infantry | Reach v heavy tank | Reach v elephant tank |
|---|--:|--:|--:|--:|--:|
| Infantry | 1 | 3.00 | 5 | 1 | 1 |
| Bazooka | 3 | 1.00 | 8 | 2 | 1 |
| Machine Gun | 3 | 1.00 | 5 | — | — |
| Light Tank | 6 | 1.00 | 8 | 2 | 1 |
| Medium Tank | 8 | 1.00 | 10 | 5 | 3 |
| Heavy Tank | 12 | 1.25 | 13 | 6 | 4 |
| Elephant Tank | 15 | 1.40 | 16 | 8 | 5 |
| Mobile Artillery | 14 | 0.43 | 13 | 6 | 4 |
| Light Artillery | 9 | 0.11 | 13 | 6 | 4 |
| Heavy Artillery | 20 | 0.05 | 13 | 6 | 4 |

Under **Full kill** hit points do not matter — one hit kills anything — so cheap units and numbers gain value. Under **Partial kill**, heavies and elephant tanks soak hits.

### 7.6 Rule options: easier and harder settings

| Option | Easier for you | Harder / tournament |
|---|---|---|
| Sighting | Full view | Limit to LOS |
| Mines | Always visible | Hidden until found |
| Hit style | Always hit (your shots never miss — nor the AI's) | Random hit |
| Kill style | Partial kill (fewer sudden losses) | Full kill |
| Repairs | Repaired | Not repaired |
| Environment | Predetermined (weather is known) | Variable |
| Computer | Level 1 | Level 5 |

### 7.7 Ranks

2nd Lieutenant → 1st Lieutenant → Captain → Major → Lt. Colonel → Brig. General → Major General → Lt. General → **Perfect General**.

### 7.8 Campaign goal types

| Goal (as shown on *View Campaign*) | Meaning |
|---|---|
| Score higher than N points | Final score must exceed N. |
| Destroy N defender buy points | Kill units worth N buy points. |
| Conquer land with N buy points | Have units worth N points inside the campaign regions at the end; control is not required. |
| Control all campaign regions | Every campaign region occupied by a friendly unit with no enemy in it. |

### 7.9 Files

| Path | Contents |
|---|---|
| `SAVE\*.SAV` | Saved games (also `AUTOn` auto-saves, "Auto-saved game file, turn N"). |
| `HISTORY\*.H??` | Player battle records and the Officer's Club. |
| `SCEN\` on the hard disk | The ten v1.01 "Revised" scenarios and their recon maps. |
| `SCEN\` on the CD | 90 scenario files (`.SCN` + `.RCN`), 4 campaigns (`.CMP`), `SCENARIO.IDX` and `CAMPAIGN.IDX`. |
| `UNITINFO.DOC`, `UPDATE1.DOC` | The unit tables and the v1.01 release notes. |

---

## 8. Tips & strategy

**Purchasing**

- Read the briefing first: Surgical Strike restrictions, "No heavy or elephant tanks" lines and the airport count change what is worth buying. A plane is 15 wasted points on a map with no airfield you can hold.
- Artillery is powerful and fragile: 1 hit point, infantry defence, and 80–97% assault odds against it. Put it behind a screen and never in reach of enemy armoured cars.
- Bazookas are the cheapest anti-tank weapon: 3 points, the full armour-gun hit table, and 6 hexes' reach against light tanks.
- Machine guns are the infantry killers (75% at every range out to 5 hexes) and anti-aircraft; they cannot even reach medium or heavy tanks.
- If the map has airfields, bring AA (machine guns, AC w/MG, heavy or elephant tanks) to every place the enemy will want to bomb.

**Fighting**

- Use both direct-fire phases. Phase 6 is the last chance each turn; anything that has not fired by then has wasted its turn.
- Plan artillery a turn ahead. Light and Heavy Artillery plotted in phase 3 fire in the *next* turn's phase 2 — aim at where the enemy will be, or at a hex you intend to assault. Barrage both damages and blinds.
- Soften before you assault. Assault odds against fresh armour are poor (a medium tank beats another medium only 40% of the time), but against infantry and artillery they are near-certain.
- Higher ground extends your range; forests block sight. Use *LOS All Units* before moving to see what you will expose.
- Moving through enemy fields of fire invites passing fire; move in bounds from cover to cover, and stop before the last hex the enemy can see.
- At night the enemy cannot assault you or move next to you — a good turn to reposition.

**Holding ground**

- VP regions score every turn: an early capture held to the end is worth more than a late, expensive one.
- Leave a cheap unit in each captured town — ownership is checked at the end of every turn, and an empty town can be walked into.
- Fortify anything that is not going to move this turn.
- Use engineers: mines on the approaches, bridges destroyed behind you, forest cleared in front of your guns.

**Campaigns**

- Surviving units carry over as buy points. On the last turn, do not throw away units you could keep.
- Each battle has a different kind of goal — score, kills or occupation — so check *View Campaign* before you buy.

**Common mistakes**

- Ignoring the reinforcement schedule and being caught by the enemy's turn-6 wave.
- Parking planes where an enemy armoured car can drive onto the runway.
- Forgetting that a unit that has fired cannot assault this turn.
- Setting the Response delay so low that the chance to call passing or return fire flashes by.

---

## 9. Cheats & exploits (no trainer needed)

### 9.1 Built-in cheat codes, debug modes and launch switches

**No cheat codes, debug menus or command-line switches are known for this game.** Searches of the usual cheat collections and FAQ sites found nothing for *The Perfect General II* (results for "Perfect General" cheats belong to *Panzer General II* or *Total War*), and the text in the v1.01 `TPG2.EXE` contains no cheat or debug messages. What the game does offer are options and keys that act as difficulty levers:

| Lever | How | What it does | Tag |
|---|---|---|---|
| Computer level | Rule options → Player → Level 1–5 | Level 1 is the easiest computer opponent. | **[Verified]** (help file, battle records, `TPG2.EXE` text) |
| Generous rules | Rule options | *Full view* shows every enemy unit; *Mines always visible*; *Repaired* heals your vehicles in VP cities; *Predetermined* weather tells you exactly when fog and night fall. | **[Verified]** (help file) |
| Pick the stronger side | Game type → Player 1 is Attacker / Defender | Several scenarios are deliberately lopsided — e.g. *Panzers Last Chance (What if)* gives the Attacker 140 against 70; *Surrounded* gives the Defender 200 against 120. Balanced mode removes this advantage, so choose a single game for an easier win. | **[Verified]** (scenario briefings) |
| Computer v computer | Set both players to Computer; **Ctrl+Q** while the computer thinks | Watch the AI play a scenario through to learn its approach routes, then end or abandon the game. | **[Verified]** (`UPDATE1.DOC`) |
| Fastest play | Delays → Movement 0, Message low | Movement 0 moves units as fast as the PC allows. | **[Verified]** (help file) |
| Handicap screen | Rule options → *Handicap* (if present) | `TPG2.EXE` contains a "Handicap" button label and a screen titled "Percent of buy points each player receives: Player 1 … Player 2", which would let you give yourself more buy points than your opponent. However, the game's own help topic for this screen reads only "Not used.", and the screen has not been seen working in the shipped game. Check your rule-options screen; do not count on it. | **Unconfirmed** (binary text only) |

### 9.2 Gameplay exploits and bugs

| Item | Details | Tag |
|---|---|---|
| Airfield overrun | *Any* unit, even one that has already fired, can drive onto an enemy plane or airfield. Every plane there is captured and destroyed, and the airfield stays yours until an enemy unit enters it, even if your unit moves on. A fast armoured-car raid on an undefended airfield can wipe out several 15-point planes in one move and cut off the enemy's free-plane reinforcements. This is the rule working as designed; how well the computer guards its runways is not documented. | Rule **[Verified]** (help file) |
| Neutral countries | Invading a neutral country gives your opponent its army at once, but its VP regions are often large. Invade late, when the neutral army has little time to reach your scoring regions — or let your opponent invade first. | Rule **[Verified]** (help file, game messages); timing advice is strategy, not a documented exploit |
| Militia/reinforcement choke points | Several briefings make reinforcements conditional on holding a place (Olympic's militia areas, Koroi in *Long Desert Winds*, Oran/Rabat/Fuijib, the island towns in *An Important Conflict*). Taking those places both scores and starves the enemy. | **[Verified]** (scenario briefings) |
| Transport bug with many units (v1.00) | In v1.00, transporting units when more than 127 units were in play was bugged; fixed in v1.01. | **[Verified]** (`UPDATE1.DOC`; version caveat) |
| Faulty scenarios (v1.00) | Ten scenarios were corrected in v1.01. With a v1.00 CD plus the patch, the old and the "Revised" versions both appear in the list; the old ones contain the errors. | **[Verified]** (`UPDATE1.DOC` and the v1.01 scenario index) |
| Montgomery's Stand buy points | The briefing says both sides start with 150 points, but the Attacker actually receives 250 and the Defender 200. | **[Reported]** (`UPDATE1.DOC` only; the v1.01 briefing still says 150) |
| Resignation against the computer | The computer accepts your resignation only if it already owns every VP region and has met the campaign goal; otherwise you must play on. When the computer offers to resign, you may refuse and keep playing to capture the unowned VP regions the offer screen lists. | **[Reported]** (`UPDATE1.DOC`) |

No duplication bugs, infinite-point loops or reliable AI blind spots are documented for this game beyond the items above.

### 9.3 Save and file tricks

- **Save often, especially before a big assault.** *Save* from the Game menu writes `SAVE\<name>.SAV`; the game also has an **auto-save** toggle whose files are labelled by turn ("Auto-saved game file, turn N"). Reload if a turn goes badly. Whether reloading re-rolls the dice for the same orders is not documented, and a further web search (December 2026) found no player report either way — test it in your own game rather than relying on it. **[Verified]** (save and auto-save texts in `TPG2.EXE`)
- **Back up saves and records.** Copy the `SAVE` folder before risky experiments, and the `HISTORY` folder if you care about your Officer's Club standings. **[Verified]** (file paths in `TPG2.EXE`). Deleting a player's file in `HISTORY` should reset that player's record **[Inferred]**.
- **Practise campaign battles separately.** Most campaign battles also exist as stand-alone "(What if)" scenarios (MacArthur Returns, New Guinea, Operation Coronet, Operation Olympic, Seizure of Tinian, The Kursk Salient, The Panzers Last Chance), with different forces. **[Verified]** (scenario index)
- **DOSBox speed.** The game is turn-based, so emulator speed only affects how long you wait. Raising DOSBox's `cycles` shortens "The Computer Is Thinking" pauses; the Delays screen controls animation speed. (General DOSBox behaviour; no game-specific source.)
- **Copy protection** is only the CD check: keep the CD image mounted (Full install needs it only at start-up).

For direct memory/save editing, see the [The Perfect General II trainer](../ThePerfectGeneral2Trainer/README.md).

---

## 10. Sources

**Game data (primary).** The v1.01 release's own files, read from the archive.org copy of the game: `UNITINFO.DOC` (unit, range, hit and assault tables), `UPDATE1.DOC` (v1.01 changes, errata, keys, troubleshooting), `PG2HELP.DAT` (the in-game help: phases, commands, rule options, engineer orders, categories, campaign goals), `SCEN\SCENARIO.IDX` and `CAMPAIGN.IDX` (scenario names and categories), the `.SCN` scenario briefings and `.CMP` campaign files, the CD installer script `TPG2.INF`, and the text strings in `TPG2.EXE` (game messages, ranks, campaign goal formats, save and history paths, the Handicap screen).

- Perfect General II (game files) — <https://archive.org/details/msdos_Perfect_General_II_1994>
- The Perfect General II 1.01 patch — <https://archive.org/details/TPG2UP1_ZIP>
- Perfect General II demo (publisher description: 5 difficulty levels, modem play) — <https://archive.org/details/TPG2DEMOInstaller>

**This repository.**

- [`ThePerfectGeneral2Trainer/docs/ReverseEngineering.md`](../ThePerfectGeneral2Trainer/docs/ReverseEngineering.md) — the `UNITINFO.DOC` transcription and the purchase-screen unit order.
- [`ThePerfectGeneral2Trainer/docs/StrategyGuide.md`](../ThePerfectGeneral2Trainer/docs/StrategyGuide.md) — the earlier guide. It was cross-checked rather than copied; its scenario table guessed scenario contents from file names, and several guesses were wrong (`QUICK` is *Be Quick Be Slow*, `JEWEL2` is *Little Rivers*, `PERSON` is *No Person's Land*, `POINT` is *3 Points Assault*). It also described only the ten hard-disk scenarios, not the 70 on the CD or the four campaigns.
- `ThePerfectGeneral2Trainer/src/ThePerfectGeneral2Trainer/Game/UnitReference.cs`, and the trainer's commit history, which records that the unit-definition table in game memory matches `UNITINFO.DOC`'s costs, hit points and damage.

**Web.**

- *The Perfect General II* review, *Interactive Entertainment* 68 (1996) — <https://discmaster.textfiles.com/view/11566/Interactive%20Entertainment%2068.ISO/archives/14/tpg2.txt>
- DOS Games Archive, *The Perfect General II* ("over 80" scenarios, Classic and Master tile sets, zoom levels) — <https://www.dosgamesarchive.com/download/the-perfect-general-ii>
- Home of the Underdogs, *The Perfect General 2* — <https://homeoftheunderdogs.net/game.php?id=816>
- My Abandonware, *Perfect General II* (CD requirement, v1.01 patch, map book) — <https://www.myabandonware.com/game/perfect-general-ii-2vi>
- Wikipedia (French), *The Perfect General II* (four campaigns, about 100 scenarios) — <https://fr.wikipedia.org/wiki/The_Perfect_General_II>
- Wikipedia, *The Perfect General* (series background) — <https://en.wikipedia.org/wiki/The_Perfect_General>
- *The Perfect General* (1991) manual, OCR text of the Amiga edition, pages 1–33 (visibility limits, night rules; no rank table) — <https://discmaster.textfiles.com/view/942/LSD%20Docs.iso/FILEZ/lsd22.dms/lsd22.adf/PerfectGeneral.doc.pp/PerfectGeneral.doc>

**Confidence legend.** **[Verified]** — confirmed by two independent sources or by the game's own files (help text, release notes, scenario data, executable text). **[Reported]** — a single source only. **[Inferred]** — a reasonable reading of documented rules, not stated outright. **Unconfirmed** — evidence exists but the behaviour has not been seen in play.
