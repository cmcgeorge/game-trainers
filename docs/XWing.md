# Star Wars: X-Wing (Collector's CD-ROM) — Clue Book & Strategy Guide

*Totally Games / LucasArts, 1993; Collector's CD-ROM edition 1994 · Covers: the MS-DOS Collector's CD-ROM, including* Imperial Pursuit*,* B-Wing *and the bonus missions, as sold by GOG. The 1993 floppy release is mentioned where it differs. The 1998 Windows remake is a different program and is not covered.*

> **Spoiler levels.** Sections 1–4 are spoiler-light. Section 5 names the ships to look for, the reinforcements and the triggers in every mission. Read one operation at a time if you want surprises.

## Contents

1. [The game at a glance](#1-the-game-at-a-glance)
2. [Getting started](#2-getting-started)
3. [Controls](#3-controls)
4. [How the game works](#4-how-the-game-works)
5. [Walkthrough & mission guide](#5-walkthrough--mission-guide)
6. [Maps](#6-maps)
7. [Reference](#7-reference)
8. [Tips & strategy](#8-tips--strategy)
9. [Cheats & exploits (no trainer needed)](#9-cheats--exploits-no-trainer-needed)
10. [Sources](#10-sources)

**Where facts come from.** *(card)* = the Starfighter Reference Card; *(manual)* = the Starfighter Pilot Manual; *(READ.ME)* = the notes shipped on the CD; *(briefing)* = a mission's own briefing or hint text; *(mission data)* = the mission files in the CD release; *(game code)* = read from the program itself; *(1993 notes)* = Pham and Kerr's player notes, written for the floppy version. **[Verified]** means two independent sources agree or the game's own files show it; **[Reported]** means one source only. Nothing here was tested in a running game for this edition.

---

## 1. The game at a glance

You are a new pilot in the Rebel Alliance, flying from a Mon Calamari cruiser in the months around the Battle of Yavin. Train on an obstacle course, practise in a simulator, then fly a campaign in which being shot down can end your career.

- **Kind of game:** cockpit space combat. The skill is as much in managing energy, targets and wingmen as in shooting.
- **What there is to fly:** five Tours of Duty with **78 numbered operations** (12, 12, 14, 20 and 20), **24 Historical Combat missions** (six each for the X-wing, Y-wing, A-wing and B-wing), **six bonus missions** and an eight-level Proving Ground *(game data)*. Eight operations in Tours IV and V come in an A and a B version, so there are 86 different Tour missions.
- **Goal:** finish the Tours. Tour III ends with the Death Star, Tour IV with the fleet's escape, Tour V with the move to Hoth.
- **The ships you fly:** X-wing (all-rounder), Y-wing (slow, tough, ion cannons), A-wing (fastest, lightly armed, missiles) and B-wing (Tour V and its own simulator missions; heavy, with ion cannons and twelve torpedoes).
- **Your pilot is at risk only in Tours of Duty.** The Proving Ground and Historical Combat never kill or capture anyone **[Verified — game code + 1993 notes]**.

### What the CD-ROM edition changed

- Both 1993 expansion disks are included, along with bonus missions, spoken briefings and radio messages, and a newer graphics engine related to TIE Fighter's *(READ.ME; Wikipedia)*.
- Twelve missions were made easier. You can switch between the **New** and **Classic** versions; see [5.1](#51-new-and-classic-missions).
- You can no longer put your own saved pilots in your wingmen's seats, which the floppy version allowed *(Wikipedia; the CD's menus have no text for it)*.

### Copy protection

The floppy release asks you to match three symbols to a code-name from the manual. DOS Days notes that some versions had the check removed. The CD version's menu program **still contains the whole check**, but whether it ever appears was not established. If it does, the page number leads to one of two names; type the one printed under the symbols shown:

| Page | Names | Page | Names |
| ---: | --- | ---: | --- |
| 3 | Mantooine, Corellian | 11 | Briggia, Massassi |
| 4 | Alderaan, Ghorman | 12 | Chandrila, Agamar |
| 5 | Calamari, Gamorr | 13 | Lahara, Yavin |
| 6 | Ithor, Ottega | 14 | Hadar, Condorra |
| 7 | Sullust, Ryloth | 15 | Endaba, Tullianne |
| 8 | Hoth, Dagobah | 16 | Ehapah, Altar |
| 9 | Geedon, Delalt | 17 | Antike, Dargoan |
| 10 | Bimmisaari, Dantooine | 18 | Kashyyyk, Atrivis |

Pages 3–17 were checked against a scan of the 1993 manual. Page 18 is missing from that scan and is taken from the order of the names in the program.

---

## 2. Getting started

### Running it today

The GOG release starts in DOSBox with settings that suit the game: 16 MB of memory, EMS on, and a timed joystick found automatically *(GOG's DOSBox configuration)*. If you set up DOSBox yourself:

- **EMS memory matters.** The game wants at least 900 KB and prefers 2,000 KB. If combat music or radio chatter is missing, too little EMS is the usual reason *(READ.ME)*.
- **Shapes vanish or streak across the screen** in very busy missions. Press `Alt-D` to change the detail level, or wait for it to pass *(READ.ME)*.
- **Stick drifts:** press `Alt-C` to recalibrate.

### Rooms on the concourse

| Room | What it is for |
| --- | --- |
| **Registration** | Create, choose, revive or delete a pilot |
| **Pilot Proving Ground** | Timed obstacle course, eight levels for each fighter |
| **Historical Combat** | Simulator missions; also replays of Tour operations you have completed |
| **Tour of Duty** | The campaign |
| **Film Room** | Replay what you recorded in flight, from any angle |
| **Tech Room** | Rotating ship models with their data |

Press `Esc` outside a mission for general options, including New or Classic missions. In flight, `Esc` opens the combat options *(READ.ME)*.

### A sensible first evening

1. **Register a pilot.** A new pilot is a Flight Cadet.
2. **Fly Proving Ground levels 1 to 5 in one ship.** Level 5 promotes you to Flight Officer. The 1993 notes say that levels 1 and 2 must be passed before you may join a Tour **[Reported]**.
3. **Fly the first few X-wing Historical missions.** *Dev's Sidestep* is mostly parked targets, *Wingmen Are Important* is a straight dogfight, and neither can cost you your pilot.
4. **Fly Y-wing *Prisoners From Kessel* and *Interception And Capture*** before you need ion cannons in Tour I.
5. **Leave the options on New missions** and turn every combat cheat **off** before a Tour. With one on, nothing you achieve is recorded; see [9.1](#91-built-in-cheats-debug-modes-and-switches).
6. **Start Tour I.** Tours may be flown in any order, but the manual recommends going through them in sequence. Back up your pilot file after each success ([9.3](#93-save-and-file-tricks)).

---

## 3. Controls

From the reference card and manual, checked against the CD's READ.ME and an independent keyboard list. Where they disagreed, the card is followed.

### Flight and power

| Key | Action |
| --- | --- |
| Stick, mouse or arrow keys | Steer (up arrow lowers the nose) |
| `Ctrl` + left/right, or hold stick button 2 / right mouse button and move left/right | Roll |
| Stick button 1, left mouse button or `Enter` | **Fire** |
| `\` `[` `]` `Backspace` | Throttle to zero, one third, two thirds, full |
| `+` `-` | Throttle up, down |
| `F9` | Laser recharge setting |
| `F10` | Shield recharge setting |
| `'` or `Shift-F10` | Move stored laser energy to the shields |
| `;` or `Shift-F9` | Move shield energy to the lasers |
| `S` | Shields forward, rear or even |
| `F` | X-wing S-foils open or closed; the lasers do not fire when they are closed |
| `H` | Hyperspace: ends the mission |
| `Alt-E` | Eject |

There is **no match-speed key**. In TIE Fighter that is `Enter`; here `Enter` fires. Use the throttle keys to stay behind a target.

### Weapons and targeting

| Key | Action |
| --- | --- |
| `W` | Next weapon (lasers, ion cannons, torpedoes or missiles) |
| `X` | Firing mode: single, dual, or quad on the X-wing; left, right or both for warheads |
| `U`, `Ctrl`, or a click of button 2 | Target what is in your sights |
| `R` | Target the **nearest enemy fighter**. It never picks transports or shuttles |
| `T` / `Y` | Next / previous target of any kind |
| `Shift-F5` … `Shift-F8` | Store the current target |
| `F5` … `F8` | Recall a stored target |
| `I` | Switch the targeting computer between identification and targeting |
| `Space` | Accept the computer's suggestion, such as targeting an incoming missile |

### Wingmen

Target a friendly ship to give it an order, or an enemy to say what the order is about.

| Key | Order | Key | Order |
| --- | --- | --- | --- |
| `Shift-A` | Attack my target | `Shift-E` | Evade |
| `Shift-I` | Ignore my target | `Shift-W` | Wait here |
| `Shift-C` | Cover me | `Shift-G` | Go ahead (after waiting) |
| `Shift-R` | Report in | `Shift-H` | Head home |

### Views, screens and system keys

| Key | Action |
| --- | --- |
| `1`–`9` | Look around: `8` ahead, `2` behind, `4` left, `6` right, `5` straight up |
| `0` | Switch the side views between wing level and 45° high |
| `.` | Cockpit frame on or off |
| `F1` / `F2` / `F3` or `/` | Cockpit, warhead view, external camera |
| `F4` or `*` | Move the external camera |
| `M` | Map |
| `B` | Mission goals |
| `D` | Damage |
| `C` / `V` | Camera on or off / watch the film |
| `Esc` | In-flight options |
| `Alt-P` | Pause |
| `Alt-D` / `Alt-C` / `Alt-S` / `Alt-M` / `Alt-V` | Detail / calibrate stick / sound / music / version |

In menus, `Enter` skips all the scenes and `Space` skips one.

### Map and Film Room

- **Map:** `Space` switches between 2D and 3D, `H`, `I` and `N` show or hide hostile, Imperial and neutral ships, `C` centres on the selected ship, and the buttons zoom.
- **Film Room:** `P` play, `R` rewind, `A` advance, `L` load, `F` follow or free camera, `C` / `Shift-C` change the camera's ship, `O` / `Shift-O` change the object viewed, `T` track it, `Enter` / `Ctrl` zoom. `E` puts you **into the recorded battle** from that moment; the result is not added to your record *(manual)*.

---

## 4. How the game works

### 4.1 Energy: speed against guns against shields

Engines, lasers and shields share one supply. `F9` and `F10` step each system through five settings, named by the game as *redirected to engines at maximum rate*, *redirected at minimum rate*, *normal*, *increased* and *maximum recharge* *(game code)*.

- **More recharge means less speed.** Setting a system to feed the engines drains it but makes you faster. One hint in the game expects an X-wing, normally 100 MGLT, to reach at least **112** by redirecting shield power *(briefing, Tour IV operation 3)*.
- **Moving stored energy is immediate**, whereas recharging takes time. `'` turns full lasers into shields when you need them now.
- **Overcharged lasers hit harder and reach further.** Dim bolts are weak. Keep the cannons in the brighter upper band *(manual; 1993 notes)*.
- **A good default** is lasers on maximum recharge and shields on normal, pressing `'` as you take hits. Put both on maximum when attacking a large ship and accept the loss of speed *(1993 notes)*.

### 4.2 Shields, hull and sensors

- Shields have a front and a rear half. The display goes from green through yellow and red to nothing; after that you are losing hull and systems *(manual)*.
- **Press `S` three times** to come back to an even split. This also evens out two lopsided halves *(1993 notes)*.
- On the sensor scopes, red is enemy, green friendly, blue neutral, white mines and satellites, yellow missiles. Dots brighten inside 1,500 metres *(manual)*.

### 4.3 Lasers, ion cannons and warheads

| Weapon | On | Use |
| --- | --- | --- |
| Lasers | All | Everything. Normal dogfights happen well inside half a kilometre |
| Ion cannons | Y-wing, B-wing | Disable a ship without destroying it, once its shields are down. Useful range about 0.5 km *(1993 notes)* |
| Proton torpedoes | X-, Y-, B-wing | Large or slow targets, and fighters from close behind |
| Concussion missiles | A-wing | The same, with less damage per shot |

- **Getting a lock:** keep the target in the box. It turns yellow, then red. Locks start at about **6 km for large ships and 2.5 km for small ones** *(manual)*.
- **Disabling is not destroying.** If the goal is to capture a ship, stop firing lasers at it once the shields fail and finish with ions.
- **Missiles coming at you:** press `Space` when the computer asks, so that you can see it, then turn hard or shoot it. One hit on full shields is survivable; avoid pairs *(1993 notes)*.

### 4.4 Goals, identification and going home

- **Every** goal listed under `B` must be met. Wait for the completion message before leaving.
- Many goals need you to **identify** a ship. Set the targeting computer to identification with `I` and fly close; where a briefing gives the distance, it is about 0.02 km.
- Much of the opposition arrives **because of something you did**: identifying a ship, destroying the last fighter of a wave, or hitting a Star Destroyer. Section 5 gives the triggers that matter.
- To finish, press `H` with nothing in your path, or land in a friendly hangar. A large ship in the way will stop the jump.
- **Time limits are real in Historical Combat and not in Tours.** Running out of simulator time ends the mission; Tour operations are not cut off by the clock **[Verified — game code + 1993 notes]**.

### 4.5 Scoring

From the game code:

| Event | Points |
| --- | --- |
| Each laser shot | −1 |
| Each laser hit | +3 |
| Destroying a craft | A fixed value for its type (individual values not established) |
| Capturing a craft | Five times its value for destroying it |
| Mission success | +1,500, or **+7,500** in the Death Star surface missions |
| Losing your ship | −5,000 |

Your score never drops below zero. With one point per shot and three per hit, spraying loses points once fewer than one shot in three hits.

### 4.6 Rank and skill rating

After a **successful Tour operation** the game checks your total Tour score and promotes you **one rank at most** *(game code)*:

| Rank | Tour score must be more than |
| --- | ---: |
| Flight Cadet | — |
| Flight Officer | 20,000 |
| Lieutenant | 50,000 |
| Captain | 100,000 |
| Commander | 250,000 |
| General | 500,000 |

There are quicker ways to the first two promotions:

- Finish **Proving Ground level 5** to become a Flight Officer **[Verified — briefing + 1993 notes]**.
- Finish all **six Historical missions for one ship** to become at least a Flight Officer. Do it for the **X-, Y- and A-wing** to become at least a Lieutenant **[Verified — game code]**.

Your **skill rating** (Rookie, Officer, Veteran, Ace, Top Ace) is separate. It rises with Tour score and by a step each time you complete a Historical mission for the first time *(game code)*.

### 4.7 Medals, ribbons and badges

- **Tour medals** for finishing each Tour: I **The Corellian Cross**, II **The Mantooine Medallion**, III **The Star of Alderaan**, IV **The Shield of Yavin**, V **The Talons of Hoth** **[Verified — game code + a 1993 pilot-file guide]**. The empty sixth place belongs to a Tour that was planned but never released *(Wikipedia)*.
- **Ribbons** for Tour operations, and a **battle patch** for each Historical mission.
- **Flight badge** for finishing all eight Proving Ground levels in one ship.
- **The Kalidor Crescent** is for a high score in **one** successful Tour operation. It improves by one step per mission, and each step has its own threshold **[Verified — game code]**:

| Step | Award | Mission score must be more than |
| ---: | --- | ---: |
| 1 | Kalidor Crescent | 10,000 |
| 2 | Bronze Cluster | 12,000 |
| 3 | Silver Talons | 14,000 |
| 4 | Silver Scimitar | 16,000 |
| 5 | Golden Wings | 18,000 |
| 6 | Diamond Eyes | 20,000 |

Destroying a Star Destroyer after the goals are met is the classic way to reach these scores *(1993 notes)*.

### 4.8 Death, capture and revival

If you are killed or captured in a Tour, the pilot can no longer fly. Registration then offers **Revive** *(game code)*:

- The pilot returns to duty and an interrupted Tour is reopened.
- **Tour score and skill rating go back to zero**, and any rank above Flight Officer is lowered to Flight Officer.
- Completed operations and medals are not touched. Wikipedia also describes the score as lost and the campaign progress as kept.

A backup copy of the pilot file avoids the penalty entirely ([9.3](#93-save-and-file-tricks)).

### 4.9 Wingmen

Wingmen left alone are not very effective, and the game's own hints say so. Give them one target at a time with `Shift-A`, usually the second-most-dangerous one, and order them to wait before you enter a minefield. `Shift-I` keeps them off a ship you want captured, or a last fighter you want left alive.

---

## 5. Walkthrough & mission guide

Titles are the game's own; a few briefings use a slightly different wording. Times count from the start of the mission unless an entry says "after". Goals, arrivals and cargo come from the CD's **New** mission files, tactics from the briefings and hints and, for Tours I–III, from the 1993 notes. Those notes describe the floppy version, so expect small differences in the **New** missions.

**The game has its own hints.** In Tours IV and V, the B-wing Historical missions and all six bonus missions, click the **black page-number box** in the briefing to read them *(briefing)*.

### 5.1 New and Classic missions

The READ.ME lists twelve rebalanced missions. Comparing both sets of files confirms the list and shows what changed **[Verified — READ.ME + mission data]**:

| Mission | What the New version changes |
| --- | --- |
| Tour I, 4 | Bombers launch from frigates after those arrive, instead of on their own |
| Tour I, 8 | The Interceptor waves drop from ten to two |
| Tour I, 10 | Fewer waves; the first comes a minute later and flies worse |
| Tour II, 1 | Most of the counter-attack waits for a trigger; shuttle *Drago* comes 12 seconds after the transport dies instead of four minutes |
| Tour II, 5 | Attackers are less skilled and one bomber fewer is there at the start, though some groups gain waves |
| Tour III, 8 | Your transports are better; the *Priam* and the gunboats are weaker |
| Tour III, 13 and 14 | Enemy skill down a step |
| Tour IV, 20 | Three X-wings instead of two, and far fewer attackers |
| Tour V, 19 | Fewer and less skilled gunboats |
| X-wing Historical 3 | The frigate arrives at 4:30 instead of 4:00 |
| Y-wing Historical 6 | Less skilled TIEs, although some groups gain a wave |

### 5.2 Pilot Proving Ground

Fly through every gate before time runs out. A missed gate costs 15 seconds and a target you shoot gives back 2 *(briefing)*. One or two misses can still be recovered. The gates are only projections, but the platforms are solid.

| Level | Time | What to expect |
| ---: | ---: | --- |
| 1 | 8:30 | Learning the course |
| 2 | 6:00 | Targets on the platforms start to matter |
| 3 | 4:30 | The same with less slack |
| 4 | 3:00 | Not possible on speed alone; you need the time from targets |
| 5 | 5:30 | **Passing makes you a Flight Officer** |
| 6 | 5:00 | Targets shoot back; keep shields forward |
| 7 | 5:00 | Every platform is loaded; find a quiet stretch to recharge |
| 8 | 4:30 | Some panels fire from behind. **Passing earns the ship's flight badge** |

- **Levels 1–6:** full throttle, lasers on increased, shields on normal. **Levels 7–8:** shields up a step as well *(1993 notes)*.
- Use **single fire**. One bolt is enough for a target, so aiming matters more than volume *(1993 notes)*.
- Roll to line up with each platform before you reach it, and shoot the targets on the side of the gun that is about to fire.
- If you have to choose, hitting a platform costs less than missing its gate *(1993 notes)*.
- After level 8 you can continue for score, but the course stays the same. `H` aborts.
- There is also a well-known shortcut: see [9.2](#92-gameplay-exploits-and-bugs).

### 5.3 Historical Combat: X-wing

1. **Dev's Sidestep** (15 min, alone). Destroy every Imperial craft in a training area. Most are parked. Kill the few that move first, then work through the rest without rushing.
2. **Wingmen Are Important** (10 min). Destroy three pairs of TIE Fighters as Red Leader's wingman. Take the pair he is not fighting, or anything on his tail.
3. **Satellites Near Coruscant** (**New**, 8 min). Destroy two transports, the mines and eight satellites. Put dual torpedoes into the transports at once, stop outside mine range and shoot the mines, and leave the satellites until last. The frigate *Sentinel* comes at 4:30.
4. **Beat The Odds** (10 min). Three X-wings against nine TIE Fighters. Give each wingman a target.
5. **Rescue At Mon Calamari** (24 min). The slaves are on freighter *Wiggins* and one of the Xi containers. Clear the ships nearest you, then identify both from about 0.02 km to bring in the rescue freighters *Citadel 1* and *2*. Destroy freighter *Betar* and the Psi containers. The Star Destroyer *Warrior* appears around 2:54; meet its bombers more than 6 km from the freighter. The rescue uses most of the clock.
6. **Farlander's First Mission** (18 min). Y-wings disable the corvette *Talon* and a Storm Unit transport boards it a minute later. Kill TIE groups Gamma and Delta, and stay close to the Y-wings.

### 5.4 Historical Combat: Y-wing

1. **Commerce Raid** (20 min). Destroy freighters *Banthar* and *Deddite* (1:42), container Chi 3, half of the other container groups and the inspector's shuttle *Krayt* (2:54). One torpedo and then lasers will do for most. Destroying *Banthar* calls frigate *Enforcer* about 3½ minutes later, so leave it until late.
2. **Y-wing Gunnery Practice** (15 min, alone, no torpedoes). Destroy all the prototype TIEs. **If one docks with the freighter you have failed**, so stay near it and shoot whatever moves. The two groups beside the containers never move, so finish those last. The frigate *Red Wind* comes at 12:00.
3. **S.O.S. From Corvette Karinne** (9 min). Nine bombers are after the corvette, which needs about seven minutes to escape. Kill groups Beta and Gamma quickly, then put all power into the engines and chase Alpha with single torpedoes.
4. **Prisoners From Kessel** (20 min). Disable five prisoner shuttles; the rescue shuttles arrive at 3:00. Interceptors come from 1:00. Do not be drawn away from the rescue.
5. **Escape From Mytus VII** (17 min). You have about two minutes to kill transport *Omicron 1*, which is docked with freighter *Hampton*. Frigate *Furious* follows about two minutes after, and more transports at 4:00: use dual torpedoes on those. Stay by the freighter; the rescue takes about three minutes.
6. **Interception And Capture** (**New**, 15 min). Ackbar is on **Epsilon 5, the last shuttle** in the target list. Destroy the others, slow to one third to stay behind, identify it and disable it with ions. Shuttle *Hasti* arrives about 36 seconds later; protect it.

### 5.5 Historical Combat: A-wing

1. **Repair Depot Raid** (15 min). Missiles into the two repair docks first, then every parked craft. Your attack starts a seven-minute countdown to the frigate *Virulence*.
2. **Aggressor Squadron Training** (30 min). Fight an X-wing, a Y-wing and an A-wing one at a time, against pilots from Novice to Top Ace. The A-wings carry missiles.
3. **Intercept TIE Bomber Run** (no limit). Three bombers of group Mu must not reach shuttle *Maria*. Move laser energy into the shields, power the engines, pass the TIE Fighters and use your missiles on the bombers. Come back for the fighters afterwards.
4. **Attack Run On Freighters** (17 min). Keep TIEs off the Y-wing while it destroys three Century freighters.
5. **Protect Rebel Starfighters** (15 min). Damaged fighters and shuttles are landing on the cruiser *Cathleen*. Frigate *Terminator* appears at 2:00 and 5:00, and six bombers launch 18 seconds after each arrival. Charge up while it is quiet.
6. **Deep Space Reconnaissance** (23 min). Identify every container. **Dodek and Penta hide TIE Fighters, and Dodek also brings the frigate *Merciless***, so leave those two until last. Half of the fighters in groups Alpha and Beta must die.

### 5.6 Historical Combat: B-wing

1. **Project Shantipole** (12 min). Escort *Prototype 1*, corvette *Shantipole* and shuttle *Falcon*. Kill the transports first. `R` will not find them, so use `T` or the map.
2. **Assault an Imperial Convoy** (no limit). Freighter groups Ocean and Teve, and corvettes *Manx* and *Hornet*. Six torpedoes for the nearest corvette; attack the other with lasers from the side or rear, level with it. Leave neutral ships alone.
3. **Capture the Frigate Priam** (25 min). Tell your wingmen to wait and put all your torpedoes into the *Priam*. Clear the mines, use lasers until its shields fail and then ions. Deal with the Mu gunboats after that.
4. **B-wing Attack on the Shrike** (15 min). Fire everything at once and order the wingmen in. Ignore the TIEs. Once the hull is damaged, single fire gives you the best chance of the final hit. The *Shrike* tries to escape at the buoy.
5. **Attack Death Star Surface** (40 min). Store the four disguised hangar "containers" in target memory. Three torpedoes each, in the order 1, 2, 4, 3. Then destroy every tower within 2 km of the buoy.
6. **Death Star Trench Run** (no limit). Kill TIE group Alpha, charge everything, put power into the engines for the dive and shields forward.

### 5.7 Tour I — A New Ally (12 operations)

1. **Destroy Imperial Convoy** (X-wing). Destroy freighters *Orcim*, *Esorp*, *Arreis* and *Nigiro*; corvette *Bixby* must be **captured**. Freighter *Murtceps* carries TIE Fighters, is not a goal, and brings frigate *Gorgon* about two minutes after it dies. Leave it alone.
2. **ID Reconnaissance Mission** (A-wing, alone, no missiles). Identify 15 ships arriving between the start and 9:00: frigate *Warspite*, ten corvettes, freighters *Ruggert* and *Eichler*, and last the two *Harasser* frigates. Identifying the *Harassers* brings the Star Destroyer *Invincible*, so go home at once. Pass corvettes at an angle, and step through the list to be sure none is missed.
3. **Fly Point During Evacuation** (X-wing). Three *Arroyo* shuttles and frigate *Fugazi* must survive. **Bombers before fighters.** A bomber with hull damage often turns for home, which is as good as a kill here.
4. **Protect Medical Frigate** (X-wing, **New**). The medevac shuttles and corvette *Korolev* must escape. Frigate *Warspite* arrives twice, at **1:12 and 2:54**, launching three bombers within seconds the first time and about a minute later the second. Kill the first three quickly, then get between the second frigate and the corvette. See 9.2 for a trick with the shuttles.
5. **Ambush Imperial Supply Convoy** (X-wing). Torpedo the three *Juno* freighters. Friendly Y-wings arrive at 1:00. The Star Destroyer *Invincible* answers with Interceptors, so do not linger.
6. **Raid for R2 Units** (A-wing). Freighter *Ars Opus* must be captured. The pirates' **transports and shuttles are the danger** (from 2:00); their Y-wings only harass you. `R` skips transports, so check the map.
7. **Recover Stolen X-wings** (Y-wing). Disable all three X-wings with ions; yours is number 2. Protect the three rescue shuttles from Interceptors about 3–4 km out. Cruiser *Maximus* then collects everyone.
8. **Rescue Sullustan Tech Staff** (Y-wing, **New**). The prisoners are on **Lambda 4 and Omicron 5**, the 4th and 11th transports in the list, always. Disable one, protect its rescue, then do the other. The other transports need not die. Do not fire on the frigates; that launches Interceptors.
9. **Diplomatic Summit at Sullust** (A-wing). Frigate *Sor-Sull II*, two shuttles and four transports must survive. Star Destroyer *Invincible* arrives at 3:06. Each group you destroy brings the next, and bombers matter most.
10. **Rescue Sullustan Leader** (Y-wing, **New**). The leader is on **Kappa 5**. At 1.6 km slow to one third, torpedo Kappa 1–4, thin out the Interceptors, then disable Kappa 5 and protect shuttle *Rescue 1*.
11. **Capture Staff from Cygnus** (A-wing). The staff are on transport **Kappa**. Identifying it calls transport *Lightning* and also two TIE Fighters. Protect *Lightning*; leave the parked craft and the docks unless you want a harder fight.
12. **Recover Explosive Warhead** (Y-wing). Clear six mines, disable freighter *Gafra*, and shuttle *Herald* arrives about a minute later. Two transports and two repair shuttles come once it is captured.

### 5.8 Tour II — The Great Search (12 operations)

1. **Rescue from Star's End** (A-wing, **New**). Kill transport *Lambda* within about two minutes without touching freighter *Genue*. Shuttle *Drago* arrives 12 seconds later; keep everything off it until the freighter has jumped. Stay away from the *Intrepid*, which launches more when attacked.
2. **Rescue Wookie Slaves** (X-wing). Identify freighter *Toral* to bring in the Y-wings that disable it. Kill the gunboat pairs, then guard transport *Rescue 1*.
3. **Attack Weapons Convoy** (Y-wing). Corvettes *Hyko* at 1:00, then shuttles, transports, and freighters *Uhuru* and *The Tone*. All must be destroyed. Order wingmen onto transports that are leaving and take the gunboats yourself.
4. **Capture Stolen Freighter** (Y-wing). Disable the shuttles, then the transports, then freighter *Phoenix* if they have not. Protect shuttle *Wilsey*. The *Intrepid* arrives one minute after the capture, so meet its bombers 6 km out.
5. **Protect Captured Satellites** (A-wing, alone, **New**). A new attack group arrives every minute until 8:00; relief comes at 9:00–10:00. TIE Fighters and Interceptors go for freighter *Phoenix*. The bombers go for you, and two missiles together can kill you.
6. **Ambush in the Cron Drift** (X-wing). Freighters *Jeffrey*, *Ojai* and *Magnus* must survive. Gunboat pairs and transports come one after another. Stay between them and the freighters.
7. **Protect a Disabled X-wing** (A-wing). *Blue 1* must not be boarded. An assault shuttle comes at 2:00 and is replaced each time you kill it, three in all. Gunboats only attack you. Do not wander off.
8. **Stop Hyperdrive Replacement** (X-wing). The hyperdrives are on ***Kiam III* and *Kiam V*** *(mission data)*. Identifying *Kiam III* or *Kiam IV* brings Interceptors. Destroy both before they unload at the *Intrepid*.
9. **Take Out Intrepid's Escort** (Y-wing). Destroy three *Viper* corvettes and nine gunboats (Mu, Rho, Tau). They are not replaced. Hitting the *Intrepid* launches much more, so do not.
10. **Destroy the Intrepid** (X-wing). Fly straight in and destroy **both shield towers above the bridge**. Then keep fighters off the Y-wings while they finish it. Hitting the ship launches extra Interceptors.
11. **Deliver Plans to Princess Leia** (X-wing). Find *Tantive IV* among the corvettes by identifying them. That brings shuttle *Maria*, eight gunboats, and the *Immortal* after a minute. Guard *Maria* until it docks, then *Tantive IV* until it jumps.
12. **Protect Princess Leia** (A-wing, half missiles). Same corvette, already under attack. Go straight for the bombers; the Interceptors only want you.

### 5.9 Tour III — The Gathering Storm (14 operations)

1. **Guard Weapons Transfer** (A-wing; the game spells it "Tranfer"). Freighter *Sidral II* and corvette *Frazier* must complete the transfer and jump. Go for bomber groups Gamma and Delta, not the TIE Fighters.
2. **Destroy Repair Dock** (Y-wing). Destroy the dock, transports, shuttles and all TIEs, most of them parked. Frigate *Vulture* arrives two minutes after you hit the dock, so destroy the parked ships **first**. Fly round the minefield rather than through it.
3. **Capture Military Transport** (Y-wing). Transport *Omicron 1* must be captured. Gunboats from 1:00, a boarding transport at 4:00. **Disabling** a gunboat or that transport instead of killing it stops replacements *(1993 notes)*.
4. **Scramble!** (X-wing). Cruiser *Defiance* is under attack by three groups of six bombers. Nothing else matters until they are dead. A second *Immortal* arrives at 6:00.
5. **Intercept and Capture** (Y-wing). X-wings draw off the escort while you disable corvette *Godar*. Shuttle *Rescue 1* comes a minute later; Interceptors arrive one and two minutes after the attack and again after the disabling.
6. **Destroy Imperial Base** (X-wing). All containers and two *Diputs* freighters (4:00), which must not escape. Clear mines until they arrive. The *Priam* comes at 7:00 and bombers at 8:00.
7. **Destroy Priam's Escort** (Y-wing). Corvettes *Dar Es I–III* and transport *Omega*; the third corvette and the transport arrive at 3:00. The corvettes circle the minefield, so wait and let them come to you.
8. **Capture the Frigate Priam** (A-wing, **New**). Stop about 2 km short and use missiles on the mines, then kill the TIEs. Help the Y-wings wear the frigate down. After it is disabled, gunboats arrive a minute later: protect the two *Assault* transports.
9. **Capture Ethar I and II** (X-wing). Kill the gunboats before the Y-wings arrive at 3:00. The *Rogue* shuttles come six minutes after them. More gunboats follow each capture.
10. **Guard Vital Supply Depot** (A-wing). **Half of each** of three container groups must survive. Frigate *Retsub* at 1:30; bombers at 2:00, 4:00 and 6:00; relief at 13:00. If the frigate jumps in right beside the containers, a restart is quicker *(1993 notes)*.
11. **Defend the Independence** (X-wing). Bomber groups Alpha, Beta and Gamma attack the cruiser. Everything else attacks you and can wait.
12. **Begin Death Star Assault** (X-wing). The only goal is the **Comm Sat**. Charge shields, go straight there, fire a torpedo and leave, or stay for points.
13. **Attack Death Star Surface** (X-wing, **New**). Destroy every tower within 2 km of the buoy and four hangar ports disguised as containers. Climb straight above a port, turn over 1.5 km up and dive on it firing; the TIEs lose you for a moment *(1993 notes)*.
14. **Death Star Trench Run** (X-wing, **New**).
    - Charge shields and follow the buoys to the trench. Don't stop to fight.
    - Turn **left** and drop in. R2 boosts your speed.
    - Set lasers and shields to maximum recharge, keep moving laser energy to the shields, and weave.
    - If the shields get low, pull straight up, loop while they recharge, and come back down.
    - Switch to **dual torpedoes** well before the end. If you miss the port, pull up, loop and try again *(1993 notes)*.

### 5.10 Tour IV — Imperial Pursuit (20 operations)

Hints are in the briefing for every mission here.

1. **Evacuate Yavin** (A-wing). Five *Crescent* corvettes must escape. Frigate *Red Wind* arrives at 0:36 and sends bombers in five groups. Meet them close to the frigate but **outside its gun range**. Evade the TIE Fighters while bombers are alive.
2. **Provide Area Protection** (X-wing). Convoy ships pass until 6:00. Enemy transports at **5:00 and 11:00** launch torpedoes at them: dual torpedoes on the first three, lasers on the fourth. Gunboats come in pairs, each after the last pair dies, so kill one and dance with the other. Relief at 14:00.
3. **Evacuate Cruiser Maximus** (X-wing). The **shuttles** are the ships in danger. Redirect shield power to the engines to reach them. TIE Fighter group Theta is the worst threat to them; bombers join in when the *Maximus* is destroyed, which you cannot prevent.
4. **Protect Frigate Anvil** (A-wing). Kill four gunboats, then expect frigate *Firelance* at 2:12, 3:42 and 5:18. Bombers launch within moments of each arrival; ignore Interceptors until they are dead.
5. **Abandon Ship** (X-wing). Corvette *Hart* and three transports evacuate the *Anvil* in about seven minutes. **You must then destroy the *Anvil*.** Kill the Mu gunboats, put two torpedoes into *Viper 7* at 4:54, and save the other four for the next *Viper*.
6. Two versions:
   - **A. Guard Repair Operations** (X-wing). Freighters *Op Mus* and *Jaamn*. Many gunboat groups: leave one alive in each to delay the next. Neutrals arrive around 7:20; let them be.
   - **B. Protect Supply Container** (X-wing). Stay within 8 km of the container. A special corvette, *Assassin 1*, appears at 3:18 and launches a bomber 48 seconds later. Hit it with dual torpedoes first.
7. **Hide and Seek** (Y-wing). The grain is on **Kappa 6**, the sixth transport in the list, arriving at 2:06. Identifying it brings three shuttles and, about five minutes later, three gunboats. Disable it and protect transport *Raider*.
8. Two versions:
   - **A. Clear Minefield** (Y-wing). 42 mines and a probe before friendly ships arrive at 6:54. Lower the detail level for speed, use a few torpedoes on the way in, and fire only when the sight shows a hit.
   - **B. Destroy Comm Area** (X-wing). A Comm Sat and its mines. Six torpedoes can clear six mines on the way in. Dodge the corvettes and gunboats; you can back off and recharge as often as you like.
9. **Guard Cargo Transfer** (A-wing). Six freighters, *Khan* and *Transmor*, must survive. Expect 14 gunboats in pairs and ten transports. The **transports launch torpedoes**, so keep missiles for them.
10. **Grain Snatch** (A-wing). Kill all ten TIE Fighters, then identify every container. A freighter then drops off **Psi 1**: identify it too. A Star Destroyer destroys your freighter *Sarsuma*. **That is meant to happen** and the mission still counts.
11. **Capture Ghorin's Y-wings** (Y-wing). Four torpedoes at corvette *Halifax*, then disable it. Take the Y-wings **in pairs**, since each disabled one calls shuttles for both. One torpedo each will not kill them. Half of each pair is enough.
12. Two versions:
    - **A. Raid Storage Area** (X-wing). All containers and freighters. Two *Figii* freighters leave at once: two torpedoes at the first and the wingman on the other. A third, *Motti*, comes at 5:00; save the last six torpedoes for it.
    - **B. Corvette Alley** (X-wing). Seven *Geedon* corvettes. Let the Y-wings start, then finish what is left. The safe approach is **dead level from behind**.
13. **Grain Exchange** (Y-wing). Freighters *Hugo* and *Grotius*, transports and shuttles must all be disabled and boarded, and the Y-wing escort destroyed. Expect to do most of it yourself. The *Badi Dea* arrives at 13:00, so everyone must be gone by then.
14. **Confirm Grain Delivery** (A-wing). Identify only. The grain is on **Sigma 2**, in the group that arrives at 6:18. Gang up on one TIE Advanced at a time; use missiles on bombers.
15. **Steal TIE Advanced** (A-wing). Clear the mines yourself; the wingmen take the upper containers and the pilots' shuttle *Epsilon*. Only two TIE Advanced are active. Keep at least eight missiles for the corvettes and transport that come later, and protect freighter *Ashanti*.
16. Two versions:
    - **A. Escort Base Convoy** (A-wing). Nine freighters and corvettes must **all** survive. Four gunboats and two more waves, then frigate *Red Wind* at 7:18. Gunboats, then bombers, then Interceptors.
    - **B. Support Allies** (X-wing). Wingmen on the TIE Advanced, you on the bombers. The mission is complete after three corvettes, two freighters and four shuttles have jumped.
17. **Attack Frigate Red Wind** (A-wing). Kill the bombers, then the mines once your corvettes are near the frigate. Help with lasers and missiles. **Do not shoot the container**: gunboats follow if you do.
18. **Capture Imperial Gunboats** (Y-wing). Disable three Tau gunboats. On the way in put six torpedoes into one corvette and two into another. Leave the containers until the mission is complete.
19. **Capture Imperial Corvette** (Y-wing). The target is ***Blade 5*, the fifth ship in the list**, wherever it is. Escorts wait 2 km off. Six torpedoes at the corvette above it, two at *Blade 5*, clear the mines, then disable it.
20. **Defend Ram's Head** (X-wing, **New**). Operation 1 again but harder. Meet the frigate *Darkness* at 0:42 and kill bombers. Corvette *Assassin 8* comes at 9:00 and a transport around 10:30: save torpedoes for both.

### 5.11 Tour V — B-Wing (20 operations)

1. **Protect B-wing Assembly Area** (X-wing). Six B-wings and five containers must survive until relief at 14:00. Gunboat group Mu (three waves) first, six torpedoes for the nearest corvette, wingmen on the second pair of corvettes, then gunboats Rho.
2. **Cover B-wing Evacuation** (X-wing). The *Relentless* arrives at 1:42. Kill the first TIE Fighters, then switch to bombers Beta as they come in range. A rescue corvette comes at 5:00. **Do not hit the Star Destroyer**, even by accident: six Top Ace bombers launch.
3. **Protect B-wing Delivery** (A-wing). Cruiser *Maria* and half of the B-wings must survive. Destroy TIE Fighters Alpha 1–3 and ignore 4–6. The frigate *Metternich* arrives when bombers Beta are dead. Interceptors Gamma attack the B-wings; bombers Delta attack the *Maria*.
4. **Destroy TIE Staging Area** (B-wing, alone). Five Chi containers and six parked TIEs. Three torpedoes per container covers four; laser the last. **Leave one Nu gunboat alive**, because a better group replaces them.
5. **Destroy Secret Weapons Base** (B-wing). Six torpedoes at the *second* corvette in the list. Weaken *Trigger 3*, disable it with ions, and destroy the containers. Kill it **last**: its death brings two more corvettes, then three gunboats, within 20 seconds.
6. **Prisoner Rescue** (Y-wing). The prisoners are on freighter ***Walker***. Kill the three shuttles first; `R` will not find them. **Charge fully before disabling it**, because the frigate *Mayhem* arrives soon after. Then bombers first.
7. **Help Neutrals Out of Ambush** (X-wing). Half of six *Starlifter* freighters must escape. Kill the two corvettes **without torpedoes**; the frigate *Avenger* arrives when they die and needs them all. Then intercept its bombers. Destroying a transport in group Upsilon brings friendly Y-wings.
8. **Escort VIP to Alliance Cruiser** (A-wing). The envoy is on transport *Bardictol*, and two frigates arrive close together. **TIE Fighter groups Alpha and Beta target the envoy**; Interceptors are only a nuisance.
9. **Guard Cargo Pickup** (A-wing). Frigate *Anjisan* arrives at 1:18 with bombers, about 20 in all by the game's own count. Ignore the TIE Advanced. **Destroying the distant container Xi** brings transports, B-wings and X-wings to deal with the frigate.
10. **Probe Capture** (B-wing). Kill gunboats Rho. Escorts wait outside mine range. Identify the freighters: two corvettes arrive and must die, and freighter ***Libom*** follows 3½ minutes later. Identify and disable it, then kill the new corvette and the bombers.
11. Two versions:
    - **A. Destroy Corvette Base** (B-wing). Torpedo the second corvette in the list first. Frigate *Dark Eye* comes two minutes after the first dies. Destroying the tug brings a neutral frigate and Y-wings to help.
    - **B. Destroy Imperial Base** (B-wing). Wingman on the first corvette, six torpedoes each into the second and third, lasers for the first. Then the containers.
12. **Intercept Imperial Attack** (B-wing). Gunboats Rho and Tau are attacking the *Jess* convoy. Save at least six torpedoes. When *Jess 6* is disabled a freighter comes to take it: stop it, then dual torpedoes at the three transports that follow.
13. **Protect B-wing Delivery** (A-wing). Freighter *Radley* must reach cruiser *Cathleen*, which comes after about ten minutes. A new enemy group launches **every minute**, so never let two overlap. Missiles for bombers that get past.
14. Two versions:
    - **A. Capture Imperial Frigate** (X-wing). Bombers until your corvettes leave, then Interceptors. Sit near the *Mayhem* to draw its fire off the B-wings. When it is disabled, gunboat group Mu goes for transport *Storm 1*: stop it.
    - **B. Capture Imperial Officers** (B-wing). The officers are on **Sigma 6**: press `Y` once at the start and store it. Destroy the other transports before disabling it. Identifying it brings gunboats.
15. **Escort B-wings on Attack** (A-wing, half missiles). Clear two squadrons of fighters around the *Juvaini*. Keep the six missiles for gunboats that arrive 2½ minutes after the attack begins.
16. **Attack Probe Calibration Site** (B-wing). Eight containers and every probe. Three torpedoes per container on the near groups, wingmen on others, then gunboats Mu, then the far ones.
17. Two versions:
    - **A. Ambush Imperial Arms Shipment** (A-wing). All corvettes and freighters. Charge first, set wingmen on bombers and gunboats, and hit the corvettes while your own are attacking. When they turn at the mines, time is short.
    - **B. Disrupt Delivery of New TIEs** (B-wing). Four Chi containers. Work through them with your wingman, or three torpedoes each if alone. Then leave; do not fight.
18. **Destroy the Relentless!** (B-wing). Six torpedoes at the first corvette, then three at each shield generator. B-wing Blue arrives after two minutes; protect it. When the hull is damaged, attack with single fire for the final hit.
19. **Operation "Blunt Stick"** (B-wing, half torpedoes, **New**). Press `T` once and store the probe. Charge up, two torpedoes at each of the first three gunboats, clear the rest and destroy the probe. Destroying the container and freighters makes the corvettes leave.
20. Two versions:
    - **A. Save the Cruiser Cathleen** (B-wing). Bombers first; ignore frigate *Dragon*. When corvettes appear, kill the **two in the middle** first. Then the transports, which launch torpedoes.
    - **B. Escape to Hoth!** (B-wing). Four frigates, one after another. All torpedoes into the first, and switch your wingman to the second whenever he has fired. The *Maria* helps with the last.

When an operation has an A and a B version, completing **either** completes the operation *(game code)*. A Tour offers you only one; a 1993 pilot-file guide says the other can be flown in Historical Combat **[Reported]**.

### 5.12 Bonus missions

- **Protect Cargo Transfer** (A-wing). Identify the two Xi containers, which brings four gunboats: attack them at once. Protect the *Renhoek* transports for three trips and the cruiser *Stimsenj'kat*. Bombers before TIE Advanced.
- **Destroy Troop Convoy** (X-wing). A very long target list: 30 transports and 20 freighters. The Star Destroyer *Resolute* arrives around 20 minutes; keep torpedoes for its shield towers.
- **Attack Star Destroyer** (B-wing). The *Kotiate*. Three torpedoes per tower, then ions. Kill the escape shuttles after frigate *Bird of Prey* arrives.
- **Protect Convoy** (X-wing). Three *Qiluiy* corvettes against pirates. Y-wings first, with lasers, then X-wings, transports and gunboats. The A-wings only bother you. Star Destroyer *Darkstar* at 9:00.
- **Attack Imperial Stockyard** (B-wing). Twelve containers. Shuttles first, some of them behind you; torpedoes for corvettes. Gunboats at 6:00 are urgent. Destroying the disabled tug *Empleh* brings X-wings.
- **Protect Your Mothership** (A-wing). Keep the cruiser *Excelsior* alive for about 20 minutes. Bombers, then gunboats Mu, and keep four missiles for gunboats Eta. *Raider* corvettes at 5:00.

---

## 6. Maps

There are no fixed maps to print. Missions take place in open space, and ships are placed by their group, their arrival time and, in many groups, some variation. What you have instead:

- **The in-flight map (`M`).** It opens in 2D; `Space` changes to 3D. Turn off neutral ships with `N` in crowded missions, centre on a ship with `C`, and use the zoom buttons.
- **The two sensor scopes** in the cockpit, front and rear. Keep the target centred in the front one.
- **`B` for the goals**, so that you know which name to look for on the map.

Open the map whenever a goal involves **transports, shuttles or freighters**. The nearest-fighter key `R` never selects them, so it is easy to miss the ship that is about to end the mission *(briefing hints; 1993 notes)*.

The **Pilot Proving Ground** is the one place with a set route, marked by its gates. See [5.2](#52-pilot-proving-ground).

---

## 7. Reference

### 7.1 Rebel fighters

The game gives figures in two places. The training screen is for the first three ships; the Tech Room covers all four. MGLT is speed, SBD is shield strength, RU is hull strength, KTU is engine power.

| | X-wing | Y-wing | A-wing | B-wing |
| --- | --- | --- | --- | --- |
| Top speed (training screen) | 100 MGLT | 80 MGLT | 120 MGLT | Not given |
| Shields / hull (training screen) | 50 SBD / 20 RU | 75 SBD / 40 RU | 50 SBD / 15 RU | Not given |
| Shields (Tech Room) | 50 SBD | 40 SBD | 50 SBD | — |
| Lasers | 4 | 2 | 2 | 3 |
| Ion cannons | — | 2 | — | 3 |
| Warheads | 6 torpedoes | 8 torpedoes | 12 missiles | 12 torpedoes |
| Engine power (Tech Room) | 300 KTU | 250 KTU | 400 KTU | 290 KTU |

- The game contradicts itself on the Y-wing's shields. In play it is the tougher ship, which fits the training screen.
- No B-wing speed or shield figure was found in the game. Its briefings call it almost as fast as an X-wing, with considerably better armour and shields.
- Some operations send you out with **half** the usual warheads; section 5 marks them.

### 7.2 Imperial fighters

| Craft | Speed | Weapons | Shields | Laser hits to kill *(1993 notes)* |
| --- | --- | --- | --- | ---: |
| TIE Fighter | 100 MGLT | 2 lasers | None | 2 |
| TIE Interceptor | 110 MGLT | 4 lasers | None | 3 |
| TIE Bomber | 80 MGLT | 2 lasers, missiles, torpedoes | None | 5 |
| Assault Gunboat | Not established | 2 lasers, 2 ion cannons, 16 missiles | 80 SBD | — |
| TIE Advanced | Faster than an A-wing *(briefing)* | Not established | Yes | — |

Figures are from the Tech Room and training screens unless marked.

### 7.3 Target codes and ship sizes

The targeting computer uses these short codes *(game code)*. The longer names are ordinary usage.

| Code | Craft | Code | Craft |
| --- | --- | --- | --- |
| X-W, Y-W, A-W, B-W | Rebel fighters (pirates and neutrals fly them too) | CRS | Cruiser |
| T/F, T/I, T/B, T/A | TIE Fighter, Interceptor, Bomber, Advanced | FRG | Frigate |
| GUN | Assault Gunboat | CRV | Corvette |
| TRN | Transport | STD | Star Destroyer |
| SHU | Shuttle | MIN | Mine |
| TUG | Tug | COM | Communications satellite |
| CON | Container | NAV | Navigation buoy |
| FRT | Freighter | PRB | Probe |

| Ship | Length | Ship | Length |
| --- | ---: | --- | ---: |
| Star Destroyer | 1,600 m | Container | 70 m |
| Mon Calamari cruiser | 1,200 m | Transport | 25 m |
| Nebulon-B frigate | 300 m | Shuttle | 20 m |
| Corellian corvette | 150 m | Tug | 5 m |
| Freighter | 120 m | | |

### 7.4 Ships worth knowing in advance

The important ship is the same every time you fly the mission *(mission data; hints)*.

| Mission | Ship | Why it matters |
| --- | --- | --- |
| Y-wing Historical 6 | *Epsilon 5* | Carries Ackbar |
| Tour I, 8 | *Lambda 4* and *Omicron 5* | Carry the prisoners |
| Tour I, 10 | *Kappa 5* | Carries the Sullustan leader |
| Tour II, 8 | *Kiam III* and *Kiam V* | Carry the hyperdrives |
| Tour IV, 7 | *Kappa 6* | Carries the grain |
| Tour IV, 14 | *Sigma 2* | Carries the grain |
| Tour IV, 19 | *Blade 5* | The corvette to capture |
| Tour V, 6 | *Walker* | Carries the prisoners |
| Tour V, 10 | *Libom* | Carries the probe |
| Tour V, 14B | *Sigma 6* | Carries the officers |

---

## 8. Tips & strategy

Ranges, hit counts and most tactics in this section come from two sets of player notes written for the 1993 version (Pham and Kerr; Pletcher and Cisko), unless marked otherwise.

### Before the first shot

1. Set lasers and shields to **maximum recharge** and let both fill. Most missions give you some seconds.
2. Then drop shields to normal, keep lasers high, and get your speed back.
3. Open `B` for the goals. Step through the targets once with `T`, and store the ship you must protect and the ship you must reach with `Shift-F5` onwards.
4. Order your wingmen before the fight. They do more good on a named target.

### Dogfights

- **Get close.** Lasers carry about 2 km, but most hits happen inside 0.3 km.
- Use **dual fire** against fighters. Quad fire empties the guns and suits large targets.
- Come in on TIE Fighters and Interceptors **at an angle** and turn tightly inside them. Take bombers head-on.
- **Match a slower target with the throttle.** One third to two thirds is enough to sit behind shuttles, transports and bombers without ramming them.
- When both laser and shield energy are low, fly a **loop or a zig-zag** until they recover. Flying straight is what kills you.
- Hit from behind? Even the shields with `S`, turn, then add laser energy with `'`.

### Escort missions

- Shoot **whatever is shooting at the ship you protect**, not what is shooting at you. Many hints in Tours IV and V say so.
- Bombers launch from about **5 to 6 km**, so meet them well out. Damaging a bomber often makes it leave, and that is enough.
- Transports carry torpedoes in several missions. `R` will not show them.
- Enemy frigates carry their bombers with them. Be there when they arrive, but outside the frigate's own fire.

### Minefields

- **Stop** about **1.3 to 1.4 km** from a mine and fire from there. Drifting closer is what gets you hurt.
- Your lasers reach a mine from about 1.4 km. One in-game hint says 1.5 km for supercharged lasers *(briefing, Tour IV, 8A)*.
- Wait until the sight shows a hit, fire twice, and take the next mine without watching the first one blow up.
- The mouse aims more finely than a stick, and both work at the same time.
- Keep your wingmen out with `Shift-W`, or give them a target elsewhere.

### Large ships

- **Corvettes:** the blind spot is **dead level, from directly behind** *(briefing, Tour IV)*. Six torpedoes at the start, then lasers.
- **Frigates:** their shields hardly seem to recover, so you can back off, recharge and return as often as you like.
- **Star Destroyers:** put three torpedoes into **each of the two shield towers** above the bridge. Then attack from behind, close to the engines, where its fire is thinnest, or disable it with ion cannons.
- At point-blank range you don't need a lock. If you do take one, you can swerve 30 or 40 degrees off after it and the warhead still follows.
- Near the end, change to **single fire**: more separate shots give you a better chance of the last hit and its points.

### Capture missions

- Take the escorts first, then the shields with lasers or torpedoes, then **ion cannons only**. Their useful range is about half a kilometre.
- Ions disable gunboats and anything larger. **TIEs simply blow up**, so don't expect to capture one that way unless the mission is built for it.
- Slow to one third behind the target before you start.
- Expect trouble right after the capture. Recharge **before** the last ion shot.

### Learning a hard mission

- Film it with `C`. The Film Room lets you see what killed the convoy, and `E` lets you take over from that moment.
- Play it once with a cheat option on to learn when things arrive. Nothing is recorded, so nothing is lost. See [9.1](#91-built-in-cheats-debug-modes-and-switches).
- Check the hint pages in Tours IV and V before a second try.

---

## 9. Cheats & exploits (no trainer needed)

Every entry is tagged with its evidence. All of them apply to the **1994 Collector's CD-ROM for MS-DOS** (the GOG release) unless the entry says otherwise. "Game code" means the program was read; none of these were tried in a running game for this guide.

### 9.1 Built-in cheats, debug modes and switches

**In-flight options.** Press `Esc` while flying:

| Option | Effect |
| --- | --- |
| **Unlimited Weapons** | Warheads don't run out |
| **Invulnerable** | You take no damage |
| **Starfighter Collision: off** | You don't collide with other fighters |

They work in every kind of mission **[Verified — manual + game code + several web guides]**. What they cost:

- **The result doesn't count.** No score, completed operation, rank or medal is written to your pilot **[Verified — manual + game code]**.
- **Turning them off again mid-mission doesn't help.** The mission is marked as soon as you leave the options screen with one switched on, or start with one on **[Verified — game code]**.
- **They stay on for the next mission** until you change them **[Verified — READ.ME + game code]**. Check them before every Tour operation.
- Turning collisions off counts as a cheat too, so leave it **on** for a mission you want recorded.

**New or Classic missions.** Press `Esc` outside a flight. New makes twelve missions easier ([list](#51-new-and-classic-missions)) and does **not** affect your record **[Verified — READ.ME + mission data]**.

**The ready-made General, TOPACE5.** Choose this pilot in Registration. He is a General with all five Tour medals and the highest Kalidor award, has finished all five Tours, and has completed the Proving Ground and Historical missions for the X-, Y- and A-wing, though not the B-wing **[Verified — shipped pilot file + GOG forum]**. Because completed operations can be replayed in Historical Combat, he gives you **every completed Tour operation to practise** without risk. The 1993 floppy game and its expansions had TOPACE and TOPACE4 instead. A GOG forum post says the 1998 Windows version has none **[Reported]**.

**Hint pages.** In Tours IV and V, the B-wing Historical missions and all six bonus missions, click the black page-number box in the briefing **[Verified — briefing files]**.

**Take over a film.** In the Film Room, `E` puts you in the cockpit at that moment of the recording. The result isn't recorded **[Verified — manual + independent key list]**.

**No console, code words or start-up switches.** The three options above are changed only by the options screen and by playing back a film. No cheat word was found in any part of the CD program, and GOG's shortcut starts the game with no special switch **[Verified — game code + GOG launcher; a GOG forum answer also says there is no console]**.

**Easter eggs**

- **Rival companies as targets.** In Tour I operation 1, read the freighters backwards: *Nigiro* and *Arreis* are Origin and Sierra; *Orcim* and *Esorp* make MicroProse; *Murtceps* is Spectrum **[Verified — mission data + eeggs.com]**.
- **Ren & Stimpy.** The bonus mission *Protect Cargo Transfer* has *Renhoek* transports and the cruiser *Stimsenj'kat* **[Verified — mission data + eeggs.com]**.
- **Santa Claus** is said to stand in the crowd on the flagship when the computer's date is 25 December **[Reported — several web pages, about the original 1993 game]**. In the CD version the program was found to read the date only to seed its random numbers, and no Santa picture turned up, so don't expect it here.
- **Names in the EJECT light.** Survive for about a minute with the red light flashing and it is said to show names instead **[Reported — eeggs.com]**. No such text was found in the CD program.

**Listed online, but not for this version**

| What you may read | Where it belongs | Here |
| --- | --- | --- |
| Type `WIN` in flight to win the mission | "Early versions" according to Cyberly and GameRevolution **[Reported]** | **Doesn't work.** The CD program has no such word **[Verified — game code]** |
| `RED5` | Half-remembered by one GOG poster; others there connect it with *Jedi Knight* **[Reported]** | **Doesn't work.** Not in the program **[Verified — game code]** |
| Pilot name `BONUS` | *TIE Fighter* **[Reported — CheatCC]** | No |
| `IMACHEATER`, `EWOKSRULE`, `MASTERYODA`, `KILLMENOW`, `THETASTEOFVICTORY`, `HYPERMETO` codes, pilot `FongFong` | *X-Wing Alliance*, 1999 **[Verified — CheatCC + Cheatbook]** | No |
| Shoot out a Star Destroyer's launcher and fly inside | The text talks about TIE Defenders, so it describes *TIE Fighter* | Not supported by anything found for X-Wing |
| Copy your best pilot to make a squad of expert wingmen | The 1993 floppy game **[Verified — both sets of 1993 notes]** and the 1998 version **[Reported — GOG forum]** | No. You can't assign saved pilots on the CD **[Verified — Wikipedia + game code]** |
| Name a copied pilot *Yeager* to see Chuck Yeager's face | Needs the same assigning screen **[Reported — eeggs.com]** | No |
| Install an "ace" pilot file from the CD | An older arrangement **[Reported — Cyberly]** | Not needed. TOPACE5 is already there |

### 9.2 Gameplay exploits and bugs

**Proving Ground backwards.** You can skip most of the course:

1. As soon as you have control, stop with `\` before the first gate.
2. Turn round and fly back **beside** the course, past its last section of three gates and past the section before that. Don't go through any gate yet.
3. Stop, turn round again, and fly **through** the remaining gates to the end.

The level counts as complete, with a large time bonus **[Verified — Select magazine tips, 1994 + Cyberly]**. Both descriptions are of the game in general; nobody was found confirming it for the CD edition.

**Keep one alive.** Many waves arrive only when the last ship of the previous one dies. Leave one TIE or gunboat alive while you finish the goals **[Verified — 1993 notes + the game's hints for Tour IV, 6A]**.

**Disable instead of destroy.** A disabled ship isn't dead, so nothing replaces it. Use the Y-wing's ion cannons on gunboats, shuttles or transports, keep your wingmen off with `Shift-I`, and collect the helpless ships after the goals are met **[Verified — Pham and Kerr + Pletcher and Cisko, both for the 1993 version]**. It doesn't work on TIEs, which explode, or where the goal is to *destroy* the ship.

**Take all the time you want in Tours.** There is no clock cut-off. Finish the goals, wait for the message, then go hunting: a Star Destroyer brings the big scores for the Kalidor Crescent **[Verified — game code + 1993 notes]**. Leave before you lose the ship, or it was all for nothing.

**Rehearse without risk**

- With an in-flight option on, death and capture aren't written to your pilot either, so a cheated flight is a free look at a Tour operation **[Verified — game code; the 1993 notes also suggest practising with invulnerability]**.
- Completed Tour operations can be replayed in **Historical Combat**, where you can't die **[Verified — manual + 1993 notes]**.

**Quick promotions.** Proving Ground level 5 makes you a Flight Officer and the X-, Y- and A-wing Historical sets make you a Lieutenant, all without a Tour **[Verified — see 4.6]**.

**Know the special ship.** Prisoners, grain and target corvettes are always on the same ship, so you needn't identify every craft. The list is in [7.4](#74-ships-worth-knowing-in-advance) **[Verified — mission data + hints]**.

**Useful triggers**

| Mission | Do this | Result |
| --- | --- | --- |
| Tour I, 1 | Leave *Murtceps* alone or until last | No frigate *Gorgon* |
| Tour I, 4 | Send the medevac shuttles home with `Shift-H` | Fewer ships to protect **[Reported — 1993 notes]** |
| Tour III, 10 | Restart if the frigate arrives beside the containers | Saves a lost attempt **[Reported — 1993 notes]** |
| Tour IV, 10 | Let *Sarsuma* go | Its loss is scripted and doesn't fail the mission |
| Tour V, 5 | Kill *Trigger 3* last | The reinforcements come too late to matter |
| Tour V, 7 | Destroy a transport of group Upsilon | Friendly Y-wings arrive |
| Tour V, 9 | Destroy the distant container Xi | Friendly transports, B-wings and X-wings arrive |
| Tour V, 11A | Destroy the tug | A neutral frigate and Y-wings help |
| Tour V, 19 | Destroy the container and freighters | The corvettes leave |

Rows without a tag are **[Verified — mission data, and the game's hints for Tours IV and V]**.

**Lower the detail level.** `Alt-D` gives more speed in crowded missions **[Verified — READ.ME + the hint for Tour IV, 8A]**. Cyberly adds that the lowest level removes obstacles from the Death Star trench **[Reported]**; a Steam reply says that doesn't help in the 1998 version.

### 9.3 Save and file tricks

- **Back up your pilot.** Each pilot is one file named after him, ending in `.PLT`. Copy it after every success. If he is killed or captured, quit and put the copy back; you lose nothing **[Verified — Select magazine tips + 1993 notes]**.
- **Where it is on GOG.** The DOS game saves into its own folder, but GOG's settings redirect new files to **`cloud_saves`** inside the game folder, so look there first *(read from GOG's DOSBox settings; not tested by creating a pilot)*.
- **No backup? Use Revive** in Registration. It costs your score, your rating and any rank above Flight Officer, and keeps medals and completed operations **[Verified — game code + Wikipedia]**.
- **Your own General.** Copy `TOPACE5.PLT` to a new name of up to eight letters, such as `WEDGE.PLT`, and he appears in Registration under that name **[Verified — Cyberly + GOG forum + DOS Days]**. The original stays untouched.

*If you would rather change these things while the game is running, this repository also has an [X-Wing trainer](../XWingTrainer/README.md).*

---

## 10. Sources

### Game files read

From the GOG release of the Collector's CD-ROM: `READ.ME`, the game's three program files, all mission and briefing files (New and Classic), the menu text and graphics indexes, `OPTIONS.CFG`, `TOPACE5.PLT`, and GOG's DOSBox configuration. The game wasn't run.

### Manuals and period notes

- [Starfighter Reference Card](https://dosdays.co.uk/media/games/xwing/X-Wing-QRCard.pdf) and [Starfighter Pilot Manual](https://dosdays.co.uk/media/games/xwing/X-Wing-Manual.pdf), scans at DOS Days (pages 18–19 of the manual are missing)
- [DOS Days: X-Wing](https://dosdays.co.uk/topics/Games/game_xwing.php)
- Pham and Kerr, X-Wing notes, 1993: [general](https://discmaster.textfiles.com/view/21718/PC%20MEDIA%20CD06.iso/share/jdos/xwtips/general.txt) and [missions](https://discmaster.textfiles.com/view/21718/PC%20MEDIA%20CD06.iso/share/jdos/xwtips/mission.txt)
- [Pletcher and Cisko, X-Wing combat notes](https://discmaster.textfiles.com/view/10990/FANCLUB2.ISO/losung/xwcombat.txt)
- [Pilot-file guide from 1993](https://discmaster.textfiles.com/view/31430/CD%20Powerplay%20Issue%205%20(IDG%20Media)(September-October%201995).bin/hints/xwing/utils/xplt/xplt.doc), used for medal names and the A/B operations
- [Select magazine tips, March 1994](https://discmaster.textfiles.com/view/37716/SPSP6.bin/tips/cheats/cheat188.dat)
- [Emperor's Hammer: X-Wing controls](https://sco.emperorshammer.org/sco2/guide/xwi-ctrl.html)
- [Wikipedia: Star Wars: X-Wing](https://en.wikipedia.org/wiki/Star_Wars:_X-Wing_(video_game))

### Cheats and easter eggs

- [Cyberly](https://www.cyberly.org/game-cheats/pc/x-wing.html), [Cheatbook](https://www.cheatbook.de/files/xwing.htm) (the same text as Cyberly, so counted once) and [GameRevolution](https://www.gamerevolution.com/guides/30151-x-wing-pc-cheats)
- CheatCC: [X-Wing](https://www.cheatcc.com/articles/star-wars-x-wing-cheats-cheat-codes-for-dos-and-pc/), [TIE Fighter](https://www.cheatcc.com/articles/star-wars-tie-fighter-collectors-cd-rom-cheats-cheat-codes-for-dos-macintosh-microsoft-windows-and-more/), [X-Wing Alliance](https://www.cheatcc.com/articles/star-wars-x-wing-alliance-cheats-cheat-codes-for-microsoft-windows/); [Cheatbook: X-Wing Alliance](https://www.cheatbook.de/files/xwa-cht.htm)
- GOG forum: [console](https://www.gog.com/forum/star_wars_xwing_and_tie_fighter_series/how_to_bring_down_the_console), [TOPACE](https://www.gog.com/forum/star_wars_xwing_and_tie_fighter_series/xwing_topace_semi_cheat_or_hack), [the cheat penalty](https://www.gog.com/forum/star_wars_xwing_and_tie_fighter_series/disable_cheat_penalty_93_dos_version)
- [Steam discussion of the 1998 version](https://steamcommunity.com/app/354430/discussions/0/1639787494962275097)
- Easter eggs: [eeggs.com](https://eeggs.com/tree/1104.html), [GameSkinny](https://www.gameskinny.com/culture/10-star-wars-game-easter-eggs-you-probably-missed/), [Dork Side of the Force](https://dorksideoftheforce.com/posts/how-often-has-santa-claus-been-in-star-wars)

### Not established

- Whether the symbol check ever appears in the CD version
- B-wing speed, shield and hull figures, and the point value of each ship type
- Whether the backwards Proving Ground run works on the CD edition

### Corrections to the earlier version of this guide

- **All 24 Historical Combat titles were wrong.** They are now the titles in the game's own files, with real objectives.
- **Tour medals** were wrong for three of the five Tours, and steps 3 to 6 of the Kalidor Crescent had the wrong names. Tour summaries described the wrong operations, for example by placing *Grain Snatch* and the capture of the *Priam* in other Tours.
- **Controls:** `Enter` fires and doesn't match speed; `Space`, `E`, `O`, `G`, `Shift-B`, `Shift-G`, `F8` and `Ctrl-Q` were also described wrongly.
- **Energy:** the percentages and the 150 and 180 MGLT speeds had no basis, and nor did a claim that energy transfer recharges twice as fast.
- **TOPACE5** has a Tour score of 9,999, not 514,499.
- **Copy protection** isn't absent from the program; the answer table is now included.
- **Ship data:** laser and target tables were corrected, unsupported B-wing figures removed, and craft that aren't in this game taken out.
- Memory addresses and trainer instructions were removed.
