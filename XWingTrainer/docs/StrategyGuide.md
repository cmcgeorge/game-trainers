# Star Wars: X-Wing (Collector's CD-ROM, 1994) — Strategy Guide

> **There is a newer guide.** [docs/XWing.md](../../docs/XWing.md) is this repository's current player's guide for the game.
> Where the two disagree, trust that one. This older guide is kept for reference.

*Totally Games / LucasArts (Lawrence Holland & Edward Kilham), 1993 (Collector's CD-ROM edition 1994) · Covers: MS-DOS Collector's CD-ROM release (`BWING.EXE`, `BFRONT.OVL`, `BFLIGHT.OVL`, `IMUSE.ENG`), bundling the base game, *Imperial Pursuit* (Tour IV) and *B-Wing* (Tour V), under DOSBox / DOSBox-X*

> **Spoiler levels.** Sections 1–4 are spoiler-light. Section 5 (the Tour of Duty and Historical Combat campaign guide) describes the operations, capital-ship targets, and the three-stage Death Star trench run in full.

## Contents

1. [The game at a glance](#1-the-game-at-a-glance)
2. [Getting started](#2-getting-started)
3. [Controls](#3-controls)
4. [How the game works](#4-how-the-game-works)
5. [Tour of Duty & mission guide](#5-tour-of-duty--mission-guide)
6. [Maps](#6-maps)
7. [Reference tables](#7-reference-tables)
8. [Tips & strategy](#8-tips--strategy)
9. [Cheats & exploits (no trainer needed)](#9-cheats--exploits-no-trainer-needed)
10. [Sources](#10-sources)

---

## 1. The game at a glance

*Star Wars: X-Wing* places you in the cockpit of the Rebel Alliance's starfighters immediately before and after the Battle of Yavin (*Episode IV: A New Hope*). As rookie pilot **Keyan Farlander** (or any pilot registered at the Desk), you qualify on the **Pilot Proving Ground**, practice tactics in the **Historical Combat Simulator**, and fly up to five **Tours of Duty** aboard the Mon Calamari cruiser *Independence* and later flagships — intercepting Imperial convoys, capturing boarding targets with ion cannons, stealing the Death Star plans, destroying the first Death Star in the Yavin trench, evacuating Yavin 4, and testing Admiral Ackbar's secret **B-Wing** heavy assault fighter.

- **Win condition:** complete the five Tours of Duty (`12 + 12 + 14 + 20 + 20 = 78` operations in total, pinned at `BWING.EXE` `DGROUP:0x10C6`), culminating in the destruction of the Death Star at the end of Tour III and the delivery and combat trials of the B-Wing in Tour V.
- **Program structure:** `BWING.EXE` (291,871 bytes, MZ header `0x1600`, `DGROUP` paragraph `0x3F1C`, file offset `0x407C0`) is a 16-bit Microsoft C 7.0 DOS executable using the Microsoft Overlay Virtual Environment (MOVE) across `BFRONT.OVL` (594,916 bytes — concourse, Registration, Proving Ground menu, Tech Room, Film Room, Historical Combat and Tour briefings) and `BFLIGHT.OVL` (258,366 bytes — 3D Gouraud-shaded flight engine and post-mission debriefing).

---

## 2. Getting started

### Concourse doors aboard the *Independence*

| Door / Area | Purpose |
| --- | --- |
| **Registration** | Create a new pilot (`*.PLT`), select an existing pilot (`TOPACE5.PLT` ships pre-installed), or delete a pilot. |
| **Pilot Proving Ground** | Obstacle-course time trials through 8 progressively faster gate levels per starfighter (`X-Wing`, `Y-Wing`, `A-Wing`, `B-Wing`), with target drones to shoot along the course. |
| **Historical Combat** | Practice combat simulator: 6 standalone missions per starfighter (`24` total). Losses here **never** kill or capture your pilot, and completed missions are check-marked in your pilot record (`.PLT+0x0220`). |
| **Tour of Duty** | The main story campaign across Tours I–V. Select an active Tour to attend the briefing and launch, or review your Pilot Record, Medals, and Ribbons. |
| **Film Room** | Watch recorded gun-camera clips (`.FLM`) captured during flight with `C`. |
| **Tech Room** | Inspect 3D rotatable wireframes and specifications of all Rebel and Imperial starfighters and capital ships. |

---

## 3. Controls

### Flight & throttle

| Key | Action |
| --- | --- |
| **Joystick / Mouse / Arrow Keys** | Pitch nose up/down and yaw/bank left/right |
| **Hold Joystick Button 2 + Left/Right** | Roll starfighter around longitudinal axis |
| `\` (Backslash) | Zero throttle (`0%` speed) |
| `[` | Set throttle to `1/3` (`33%` speed) |
| `]` | Set throttle to `2/3` (`67%` speed) |
| `Backspace` | Full throttle (`100%` speed; also resets speed lock after `Enter`) |
| `+` / `-` (`=` / `-`) | Fine throttle increase / decrease |
| `Enter` | **Match speed** with currently targeted craft |
| `H` | Engage **Hyperspace** to end mission and return to base |

### Weapons & targeting (CMD — Combat Multi-View Display)

| Key | Action |
| --- | --- |
| **Joystick Button 1 / `Space`** | Fire selected weapon (or target incoming warhead when none is locked) |
| `W` | Cycle active weapon system (**Lasers → Ion Cannons → Proton Torpedoes / Concussion Missiles**) |
| `X` | Cycle fire-link mode (**Single → Dual / Fire-Linked → Quad / All Linked**; in warhead mode, cycles single vs dual launch) |
| `T` / `Y` | Cycle through **all** targets in sensor range (forward / backward) |
| `R` | Target **nearest enemy starfighter** |
| `E` | Target **nearest enemy attacker** (craft currently firing at or locked onto you) |
| `U` | Target craft that targeted object is attacking / identify targeted object |
| `I` | Toggle CMD between **Target Display** (wireframe + shields/hull %) and **Identification / Cargo Display** (requires flying within inspection range to scan cargo) |
| `F5` / `F6` / `F7` | Save current target into **Target Memory Preset #1 / #2 / #3** |
| `O` | Cycle nav buoys / mission objectives |

### Power & shield management (ELS — Energy Level System)

| Key | Action |
| --- | --- |
| `F9` | Cycle **Laser Recharge Rate** (`0% → 25% → 50% → 75% → 100%`). Higher settings recharge laser/ion banks faster at the expense of top engine speed |
| `F10` | Cycle **Shield Recharge Rate** (`0% → 25% → 50% → 75% → 100%`). Higher settings charge shields up to full (`200` SBD internal units) at the expense of top engine speed |
| `S` | Cycle **Shield Distribution** (**All Forward → All Rear → Equalized**) |
| `'` (Apostrophe) | **Transfer Laser Energy → Shields** (dumps stored cannon energy directly into shields for an instant emergency boost) |
| `;` (Semicolon) | **Transfer Shield Energy → Lasers** (drains shield charge into the weapon banks for emergency firepower) |

### Wingman commands, views & cockpit utilities

| Key | Action |
| --- | --- |
| `Shift+A` | Order wingmen to **Attack** your current target (`ASSIGN TARGET`) |
| `Shift+I` | Order wingmen to **Ignore** your current target (`IGNORE TARGET`) |
| `Shift+E` | Order wingmen to **Evade** / break off |
| `Shift+W` | Order wingmen to **Wait** / hold position |
| `Shift+G` | Order wingmen to **Go Home** (hyperspace out) |
| `Shift+C` | Order wingmen to **Cover Me** |
| `Shift+R` | Request **Status Report** from targeted friendly craft |
| `Shift+B` | Call for **Reinforcements** (when available in mission script) |
| `.` (Period) | Toggle **Cockpit Art On / Full-Screen HUD View** |
| `Keypad 8 / 2 / 4 / 6 / 5` | Look Up / Down / Left / Right / Ahead from cockpit |
| `M` / `D` / `G` / `C` | Open **In-Flight Map** (`M`), **Damage Control** (`D`), **Mission Briefing Log** (`G`), or toggle **Film Camera** (`C`) |
| `P` | Pause simulation |
| `Alt-D` | Cycle 3D graphics detail level (`Low / Medium / High`) |
| `Esc` | Open **In-Flight Options** or **Abort / End Mission** |

---

## 4. How the game works

### 4.1 The Energy Level System (ELS) — Speed vs. Lasers vs. Shields

- Each notch above `50%` (nominal maintenance) in Lasers (`F9`) or Shields (`F10`) **reduces your maximum engine speed by 12.5%**; dropping both to `0%` diverts all reactor output to sublight engines (`100` MGLT on the X-Wing rises to `150` MGLT at `0%/0%`).
- **Emergency shunt (`'` and `;`):** set **Lasers (`F9`) to `75%` or `100%`**, set **Shields (`F10`) to `50%`**, and tap **`'` (Apostrophe)** whenever your shields take hits — laser banks recharge much faster than shield generators, and `'` converts cannon energy into shield energy immediately.

### 4.2 Shields, Hull & Subsystems (`[DGROUP:0xBFAE]`)

In `BFLIGHT.OVL`, the player's active starfighter state struct is pointed to by `DGROUP:0xBFAE` (and corroborated via the 84-byte space object table at `DGROUP:0x9888` using index `DGROUP:0xBFB0`):

- **Front & Rear Shields (`craft+0x00B6` and `craft+0x00B8`, `int16`):** full charge in either arc is `200` internal units (`BFLIGHT.OVL` `0x08E18`).
- **Hull Damage (`craft+0x0094`, `uint16`) vs. Destruction Threshold (`craft+0x0098`):** starts at `0` (`100%` hull integrity; `BFLIGHT.OVL` `0x08F01`). Once shields collapse on the struck arc, hull damage accumulates toward the subsystem threshold (`craft+0x0096`, `0x090A0`) and destruction threshold (`craft+0x0098`, `0x0912E`).
- **Subsystems (`craft+0x009A..0x009B`, bitmasks):** hull hits above the subsystem threshold clear bits in `craft+0x009A` (`0x090D1`) and `craft+0x009B` (`0x08F61`), knocking out shields, lasers, warheads, engine, CMD, sensors, or hyperdrive.
- **Weapon Energy & Warheads (`craft+0x0112..0x0117`):** primary/secondary cannon energy (`0..127` at `+0x0112` / `+0x0116`, `0x13081`) and warhead launcher counts (`+0x0113` / `+0x0117`, `0x133DE`).

---

## 5. Tour of Duty & mission guide

### 5.1 New vs. Classic Missions in the Collector's CD-ROM (`READ.ME` §XIII)

| Campaign | Rebalanced Operations in X-Wing CD |
| --- | --- |
| **Tour of Duty I (*A New Ally*)** | Operation **#4**, Operation **#8**, Operation **#10** |
| **Tour of Duty II (*The Great Search*)** | Operation **#1**, Operation **#5** |
| **Tour of Duty III (*The Gathering Storm*)** | Operation **#8**, Operation **#13**, Operation **#14** |
| **Tour of Duty IV (*Imperial Pursuit*)** | Operation **#20** |
| **Tour of Duty V (*B-Wing*)** | Operation **#19** |
| **Historical Combat Training** | **X-Wing Mission #3**, **Y-Wing Mission #6** |

### 5.2 The Five Tours of Duty (`78` Operations Total)

| Tour | Title | Ops | Campaign Arc & Key Objectives | Completion Award |
| --- | --- | ---: | --- | --- |
| **Tour I** | **A New Ally** | 12 | Early Rebel hit-and-run raids against Imperial commerce, sealing the alliance with the Mon Calamari, defending the hospital at **Briggia** (Op #8), capturing the Imperial frigate *Priam* (Op #10), and evacuating Rebel personnel after the destruction of Alderaan (Op #12). | **Tour 1 Ribbon** + **Alderaanian Starburst** |
| **Tour II** | **The Great Search** | 12 | Hunting down intelligence on the Empire's secret superweapon: the **Grain Snatch** convoy capture (Op #5), rescuing Princess Leia's intelligence operatives, intercepting the *Devastator*'s couriers, and relaying the stolen **Death Star plans** to the *Tantive IV*. | **Tour 2 Ribbon** + **Mantooine Medallion** |
| **Tour III** | **The Gathering Storm** | 14 | Defending the hidden base at **Yavin 4**, destroying Imperial listening posts and reconnaissance probes, crippling the Star Destroyer *Intrepid* (Op #12), and flying the three-stage **Battle of Yavin / Death Star Attack** (Ops #12–14): clearing the surface deflection towers and executing the **Death Star Trench Run** (`Destroy Death Star` objective at `DGROUP:0x038B`) to fire proton torpedoes into the thermal exhaust port (Op #14). | **Tour 3 Ribbon** + **Medal of Yavin** |
| **Tour IV** | **Imperial Pursuit** | 20 | *Expansion 1:* Evacuating the Yavin 4 base under blockade by Darth Vader's armada, protecting the Rebel fleet as it searches for a new sanctuary, countering TIE Advanced squadrons, and clearing the path to **Echo Base on Hoth** (Op #20). | **Tour 4 Ribbon** + **Shield of Yavin** |
| **Tour V** | **B-Wing** | 20 | *Expansion 2:* Working alongside **Admiral Ackbar** on **Project Shantipole** to rescue the Verpine designers of the **B-Wing** heavy assault starfighter, escorting the prototypes through Imperial ambushes, and leading B-Wing torpedo and ion-cannon strikes against Imperial Star Destroyers and cruisers (Ops #19–20). | **Tour 5 Ribbon** + **B-Wing Wingman Badge** |

### 5.3 Historical Combat Simulator (`24` Missions)

| Starfighter | Mission #1 | Mission #2 | Mission #3 | Mission #4 | Mission #5 | Mission #6 |
| --- | --- | --- | --- | --- | --- | --- |
| **X-Wing** | Dogfight Qualification | Wingman Rescue | Intercept and Capture *(CD New/Classic)* | Ambush at Farfeld | Raid on Imperial Convoy | Attack on the Frigate |
| **Y-Wing** | Ion Cannon Training | Minefield Sweeping | Prisoners of War | Surprise Attack | Scourge of the Belt | Strike at the Star Destroyer *(CD New/Classic)* |
| **A-Wing** | High-Speed Intercept | Reconnaissance Sweep | Protect the Diplomats | Deep Strike Escort | Ambush the Resupply | Battle for the Satellites |
| **B-Wing** | Heavy Weapons Trial | Convoy Neutralization | Assault Gunboat Duel | Corvette Hunter | Defense of Shantipole | Capital Ship Takedown |

---

## 6. Maps

During any sortie, press **`M`** to open the interactive **Tactical Sector Map**, which plots your starfighter, friendly and Imperial flight groups, capital ships, mines, and hyperdrive buoys in 3D projection. Use **`O`** in the cockpit to cycle through the mission's navigation buoys.

---

## 7. Reference tables

### 7.1 Flyable Rebel Alliance Starfighters

| Index | Starfighter | Designation | Role | Top Speed (Nominal) | Shields (SBD) | Hull (RU) | Energy Weapons | Warhead Loadout |
| ---: | --- | --- | --- | ---: | ---: | ---: | --- | --- |
| `0` | **X-Wing** | Incom T-65B | Space Superiority Fighter | `100` MGLT | `50` | `20` | 4 × KX9 Laser Cannons | 2 × MG7 Proton Torpedo Launchers (`6` torpedoes) |
| `1` | **Y-Wing** | Koensayr BTL-A4 | Assault Bomber | `80` MGLT | `75` | `40` | 2 × IX4 Laser Cannons + 2 × SW-4 Ion Cannons | 2 × Flex Tube Proton Torpedo Launchers (`8` torpedoes) |
| `2` | **A-Wing** | Kuat RZ-1 | High-Speed Interceptor | `120` MGLT | `50` | `15` | 2 × RG-9 Laser Cannons | 2 × HM-6 Concussion Missile Launchers (`12` missiles) |
| `3` | **B-Wing** | Slayn & Korpil B-Wing | Heavy Assault Fighter | `91` MGLT | `100` | `60` | 3 × R-9X Laser Cannons + 3 × SW-7a Ion Cannons | 2 × MG9 Proton Torpedo Launchers (`12` torpedoes) |

### 7.2 Rebel Alliance Ranks & Promotion Thresholds (`BWING.EXE` `DGROUP:0x10F2`)

| Rank ID (`.PLT+0x0003`) | Rank Title | Required Cumulative Tour Score (`.PLT+0x0004`) | Command Role |
| ---: | --- | ---: | --- |
| `0` | **Flight Cadet** | `0` | Initial training rank at Registration |
| `1` | **Flight Officer** | `20,000` | Commissioned line starfighter pilot |
| `2` | **Lieutenant** | `50,000` | Element / section leader |
| `3` | **Captain** | `100,000` | Flight leader |
| `4` | **Commander** | `250,000` | Squadron commander |
| `5` | **General** | `500,000` | Senior Starfighter Command officer |

### 7.3 Kalidor Crescent Decorations (`BWING.EXE` `DGROUP:0x1106`)

| Tier (`.PLT+0x0011`) | Decoration | Single-Mission Tour Score Required |
| ---: | --- | ---: |
| `0` | *None* | `< 10,000` |
| `1` | **Kalidor Crescent** | `10,000` |
| `2` | **Bronze Cluster** | `12,000` |
| `3` | **Silver Scimitar** | `14,000` |
| `4` | **Golden Wings** | `16,000` |
| `5` | **Diamond Eyes** | `18,000` |
| `6` | **Talons of Hoth** | `20,000` |

### 7.4 The 24 Target Types Tracked in `.PLT` Kill & Capture Tables (`.PLT+0x0636` & `.PLT+0x0666`)

| Slot | Target Craft / Object | Allegiance | Category | Slot | Target Craft / Object | Allegiance | Category |
| ---: | --- | --- | --- | ---: | --- | --- | --- |
| `0` | **X-Wing** | Rebel | Starfighter | `12` | **Cargo Container** | Neutral / Imp. | Cargo |
| `1` | **Y-Wing** | Rebel | Starfighter | `13` | **Bulk Freighter** | Neutral / Imp. | Freighter |
| `2` | **A-Wing** | Rebel | Starfighter | `14` | **Corellian Corvette** | Rebel / Imp. | Capital Ship |
| `3` | **TIE Fighter** | Imperial | Starfighter | `15` | **Nebulon-B Frigate** | Rebel / Imp. | Capital Ship |
| `4` | **TIE Interceptor** | Imperial | Starfighter | `16` | **Calamari Cruiser** | Rebel | Capital Ship |
| `5` | **TIE Bomber** | Imperial | Starfighter | `17` | **Imperial Star Destroyer** | Imperial | Capital Ship |
| `6` | **Assault Gunboat** | Imperial | Starfighter | `18` | **Escort Carrier** | Imperial | Capital Ship |
| `7` | **Stormtrooper Transport** | Imperial | Transport | `19` | **Calamari Light Cruiser** | Rebel | Capital Ship |
| `8` | **Lambda-Class Shuttle** | Imperial | Shuttle | `20` | **B-Wing** | Rebel | Starfighter |
| `9` | **Escort Shuttle** | Imperial | Shuttle | `21` | **TIE Advanced** | Imperial | Starfighter |
| `10` | **Imperial Tug** | Imperial | Utility | `22` | **Space Mine** | Imperial | Ordnance |
| `11` | **Combat Utility Vehicle** | Neutral / Imp. | Utility | `23` | **Communication Satellite** | Neutral / Imp. | Emplacement |

---

## 8. Tips & strategy

1. **Master the Laser-to-Shield Shunt (`'`):** Keep **Lasers (`F9`) at `75%` or `100%`** and **Shields (`F10`) at `50%`**, and tap **`'` (Apostrophe)** to dump laser bank energy straight into your shields whenever you take fire.
2. **Use `E` and `R` instead of cycling with `T`:** Press **`E`** to snap immediately to the enemy craft locked onto you, or **`R`** to target the nearest enemy fighter.
3. **Shoot Down Incoming Missiles (`Space`):** When warhead lock tones sound, drop your current target or press **`Space`** to lock onto the incoming torpedo/missile and shoot it down.
4. **Match Speed (`Enter`) on Tails, Full Boost (`0%/0%`) on Intercepts:** Drop `F9` and `F10` to `0%` for maximum intercept speed; once within `0.75` km behind a target, restore `F9`/`F10` to `50%` and press **`Enter`**.
5. **Remove Cockpit Framing (`.`) in Tight Turn Fights:** Pressing **`.` (Period)** switches to the unobstructed full-screen HUD view.

---

## 9. Cheats & exploits (no trainer needed)

- **In-Flight Options Cheats (`Esc` → Invulnerability, Unlimited Weapons, Collisions):** Built into the CD-ROM Options panel (`DGROUP:0x0597..0x0599`), but sets the disqualification flag `DGROUP:0x0C94` (`BFLIGHT.OVL` `0x15D31`) so Tour progress, promotions, and medals are skipped at debriefing (`0x03D93`) unless bypassed with `XWingTrainer`. **[Verified]**
- **Shipped `TOPACE5` Pilot (`General`, All Tours Unlocked):** Select **`TOPACE5`** at the Registration door to access any Tour of Duty or Historical mission immediately. **[Verified]**
- **New vs. Classic Missions Toggle (`Esc` on concourse):** Switches the 12 hardest missions to their rebalanced CD-ROM versions without disqualifying Tour progress. **[Verified]**
- **Cloning `.PLT` Pilot Files:** Because `.PLT` files store the pilot's name only in the **filename** (not inside the 1,706-byte binary payload), copying `TOPACE5.PLT` to `<YOURNAME>.PLT` creates a General-rank pilot under your chosen name. **[Verified]**

---

## 10. Sources

- *Star Wars: X-Wing Collector's CD-ROM* `READ.ME` (LucasArts, 1994) and `XWINGCD2.ADV` Thrustmaster Mark II profile.
- *Star Wars: X-Wing Reference Guide* and *The Farlander Papers* (Totally Games / LucasArts, 1993–1994).
- Direct static analysis and binary verification of `BWING.EXE`, `BFRONT.OVL`, `BFLIGHT.OVL`, `OPTIONS.CFG`, and `TOPACE5.PLT`.
