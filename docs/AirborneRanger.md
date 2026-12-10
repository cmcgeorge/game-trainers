# Airborne Ranger — Clue Book & Strategy Guide

*MicroProse Software, 1988 (IBM PC conversion of the 1987 Commodore 64 original) · Covers: IBM PC DOS release, internal version **441.01**, under DOSBox (also the basis of the 2022 Steam/GOG re-release, which runs the DOS game in DOSBox)*

> **Spoiler levels.** Sections 1–4 are spoiler-light. Section 5 (the mission guide) gives away every mission's objective and the tricks for each.

## Contents

1. [The game at a glance](#1-the-game-at-a-glance)
2. [Getting started](#2-getting-started)
3. [Controls](#3-controls)
4. [How the game works](#4-how-the-game-works)
5. [Campaign & mission guide](#5-campaign--mission-guide)
6. [Maps](#6-maps)
7. [Reference](#7-reference)
8. [Tips & strategy](#8-tips--strategy)
9. [Cheats & exploits (no trainer needed)](#9-cheats--exploits-no-trainer-needed)
10. [Sources](#10-sources)

**Confidence tags used in this guide.** Facts marked *(binary)* were read out of `AR.EXE` or confirmed against the running game by this repository's reverse-engineering work. Facts marked *(manual)* come from the MicroProse field manual — the copy consulted is the ZX Spectrum edition (Change 1, October 1988), which shares its mission text with the PC game but not its key layout. Where the two disagree, the PC binary wins and the difference is noted.

---

## 1. The game at a glance

You are one U.S. Army Ranger, flown behind enemy lines in a V-22 Osprey, dropped by parafoil, and given a single objective and a countdown clock. You must complete the objective and then be standing on the **Pickup Point** when the Osprey comes back for you. There is no saving during a mission and no second life: a Ranger who dies or is captured on a veteran mission stays that way on the roster.

- **Kind of game:** top-down action with a strong stealth element. Half of the twelve missions penalise or fail you for shooting — or being seen — before you reach the target area.
- **Structure:** twelve mission types (four each in **Desert**, **Temperate** and **Arctic** terrain), plus a **Campaign** that runs all twelve in a row with one Ranger. Mission maps are generated per mission, so you learn the *kind* of terrain and defences, not a fixed layout *(Wikipedia; manual)*.
- **Win condition:** there is no overall "end" — you build a career for each Ranger on the six-slot roster, earning merit points, promotions (PFC up to Colonel) and decorations. The Campaign is the only route to Colonel and the Medal of Honor *(binary: the promotion and award messages)*.

### Version notes

- The PC build's version string `441.01` is printed in the bottom-left corner of the control-device screen *(binary)*.
- Graphics modes offered: **CGA, Tandy 1000, EGA, MCGA, Hercules**. Sound drivers: PC speaker and Tandy (`IBMSNDS.EXE`, `TANDYSND.EXE`).
- **Three wounds kill you on the PC.** The Spectrum manual says four; the PC code checks `wounds >= 3` in three separate places and instant-death events simply set the counter to 4 *(binary)*.

### Running it today

- Start with `AR.EXE` from the game directory under DOSBox / DOSBox-X. The 2022 Steam release (published by Atari) is "powered by DOSBox" and links a manual from its store page.
- **Copy protection** is a manual look-up: you are shown a ribbon in colour and asked *"Which of the above campaign ribbons is the …?"*; the answer comes from the colour ribbon plate in the manual. Getting it wrong prints *"Wrong. You are obviously too fatigued to undertake a mission at the present time. Please try again after some R & R."* The answer is a picture, not a word, so it cannot be tabulated here — keep the manual's ribbon chart to hand (the list of 23 ribbon names it can ask about is in §7.5). In the sessions used for this repo's reverse engineering, all on Practice Rangers, the check never fired *(binary)*.
- The original two-disk release also checked for a key disk (`ID_A.DAT` / `ID_B.DAT` hold the disk identities); on a hard-disk install this path is not exercised *(binary)*.

---

## 2. Getting started

### The start-up prompts

1. **`SELECT GRAPHICS MODE`** — `1` CGA, `2` Tandy-1000, `3` EGA, `4` MCGA, `5` Hercules. Choose **4 (MCGA)** under DOSBox; it is the clearest.
2. **`SELECT CONTROL DEVICE`** — `1` Joystick, `2` Keyboard – Directional, `3` Keyboard – Rotational. **Directional** moves the Ranger in the direction you press; **Rotational** turns him with left/right and walks with up/down. Directional is much easier.
3. Title and credits — `Enter` past them.

### Ranger assignments

| Option | What it does |
| --- | --- |
| **Assign a Practice Ranger** | A throwaway Ranger. The mission is played and scored on the assessment screen, but nothing is written to `ROSTER.DAT`. Use it to learn a mission. |
| **Assign a Veteran Ranger** | Pick a career Ranger from the six-slot roster, or an empty slot to enlist a new one. Merit points, promotions and decorations accumulate; death or capture is written to the roster. |

### Choosing a mission and difficulty

The mission list shows a **Challenge Level** in the top-right corner as you move the highlight. It is a fixed property of each mission (1 = easiest, 3 = hardest), stored in the program as the digits `2111332222333` *(binary)*. After choosing, you set the separate **Mission Difficulty** slider (`Easy ▬▬▬ Hard`). Higher difficulty is more dangerous and worth more merit points *(manual)*; the slider starts at the easy end.

**Your first hour:** take a Practice Ranger on mission **2 (Steal a Code Book)**, **3 (Disable Enemy Aircraft)** or **4 (Capture an Enemy Officer)** — the game's own easiest rating — at the lowest difficulty. Practise the airdrop, the map screen and crawling. Only then enlist a veteran.

---

## 3. Controls

### Movement and fire *(binary — the game's own keyboard handler, Directional mode)*

| Action | Keys |
| --- | --- |
| North / South / West / East | `↑` `↓` `←` `→`, or keypad `8` `2` `4` `6` |
| Diagonals | keypad `7` `9` `1` `3` |
| **Fire / select / drop pod / jump** | **`Enter`**, keypad `5`, or keypad `0` (`Ins`) |

The game installs its own keyboard interrupt handler and tracks key presses and releases, so **hold** movement keys — a tap shorter than one game tick is not seen.

### Commands *(binary — the in-game command dispatcher)*

| Key | Effect |
| --- | --- |
| `Space` | Toggle upright ⇄ crawling |
| `5` / `6` / `7` | Select a time bomb with a 5 / 10 / 15-second fuse (fire places it) |
| `Backspace` | Use a first-aid kit: removes exactly one wound. Refused with no kit, no wound, or at three wounds |
| `1` | **Recall the Osprey** to the Pickup Point (does nothing in *Create a Diversion*) |

### Weapons and map *(function keys — effect confirmed in code, physical key inferred)*

| Key | Effect |
| --- | --- |
| `F1` | Carbine |
| `F2` | Hand grenade |
| `F3` | LAW rocket |
| `F4` | Knife |
| `F9` (probably) | Map / status screen |

The dispatcher has codes for the four weapons and the map in the usual function-key encoding, which matches the published DOS key list for the weapons. The map key's exact identity was not confirmed on screen — if `F9` does nothing, try the other function keys. After throwing a grenade, firing the LAW or setting a bomb you automatically return to the carbine *(manual; binary)*.

The second research pass looked for the PC key card and did not find it. The manual Atari links from the Steam store (MicroProse's 1987 manual) refers you to "the keyboard overlay" for the weapon and movement keys and to "the MAP key" and "the PICKUP key" by name only, and sends you to the separate *Technical Supplement* for loading — neither card is in that PDF. A VOGONS thread reports trouble switching weapons from the keyboard under DOSBox (the thread itself could not be read); if the function keys seem dead, check that DOSBox is passing them through rather than using them as its own hotkeys.

### Joystick

Move in the direction you want to go; the button fires. Hold the button for grenades — the longer you hold before releasing, the further the grenade flies *(manual)*.

---

## 4. How the game works

### 4.1 The mission sequence

1. **Flight in.** The Osprey flies over the goal area first (a quick reconnaissance — look at the terrain) and then on toward the drop zone. Steer it left/right with the controls *(manual)*.
2. **Supply pods.** Press fire before the jump arrow appears to kick out a **supply pod**; you have **three**, each dropping straight down where you released it *(manual; binary: 3 pods)*.
3. **Jump.** When the jump light/arrow in the bottom-left corner brightens, press fire to jump. **If you never jump, the mission is aborted and nothing is scored.**
4. **Parafoil.** Steer to open ground. Trenches and barbed wire wound you on landing; a minefield — or the badlands south of the drop zone — can end the mission before it starts *(manual)*.
5. **On the ground.** Reach the objective, complete it, and get to the Pickup Point (`X` on the map).
6. **Extraction.** The Osprey comes when the countdown reaches zero, or earlier if you press `1`. It hovers only briefly; miss it and you face death or capture *(manual)*.

### 4.2 Movement and concealment *(manual)*

| Mode | Speed | Visibility | Notes |
| --- | --- | --- | --- |
| **Walking** | Medium | Your head shows above bushes, hedges and trench edges | Recovers stamina |
| **Running** | Fast | Exposed | Fills the fatigue bar; when it is full you drop back to walking. Wounds and weight make you tire faster |
| **Crawling** (`Space`) | Slow | Hidden behind boulders, bushes, hedges, walls | In a trench or ditch you are invisible to anyone not also in it |
| Crawling in water | Slow | Completely hidden | Stay under too long and you start drowning (taking wounds) |

Terrain modifies this: in the **desert** heat shortens how far you can run; in the **Arctic** snow and wind deaden sound, so footsteps and gunfire carry less far *(manual)*.

### 4.3 Wounds and first aid

- Each wound fills one segment of the wound bar. **Three wounds kill you** on the PC *(binary)*; mines, flame-throwers and anti-tank rockets can inflict several wounds at once or kill outright *(manual; binary)*.
- Body armour usually just knocks you down when hit by small-calibre fire *(manual)*.
- A first-aid kit removes one wound. You cannot heal at three wounds *(binary)*.
- Wounds also make you slower and less accurate — the game feeds the wound count into the Ranger's own effectiveness *(binary)*.

### 4.4 Aiming

You move in 8 directions but can aim in **32**. A target crosshair sits in front of you; tap left/right briefly to rotate it a step or two before firing *(manual)*.

### 4.5 Weapons — what kills what *(manual; weights binary)*

| Weapon | Effective against | Notes |
| --- | --- | --- |
| **Carbine** | Unarmoured troops only | 30 rounds per magazine; you start with four magazines |
| **Hand grenade** | Troops, MG nests, wooden doors, lightly armoured objects, barbed wire, minefields | Throw distance depends on how long you hold the button |
| **LAW rocket** | Nearly everything | Long range — you can hit targets off the combat screen by lining up on the map |
| **Time bomb** | All troops and defences | 5/10/15-second fuse; also a good diversion |
| **Knife** | Adjacent troops only | **Silent** — attracts no attention, never runs out |

### 4.6 Equipment and weight

The carried-weight figure on the status panel is exactly the sum of these item weights *(binary — the panel's arithmetic was reproduced to the point)*:

| Item | Weight | Standard pod load |
| --- | --- | --- |
| Carbine magazine | 1 | 3 |
| Hand grenade | 2 | 3 |
| First-aid kit | 3 | 1 |
| Time bomb | 3 | 1 |
| LAW rocket | 6 | 1 |

A pod holds **21** weight points, and the `STANDARD` load fills it exactly (`3 + 6 + 3 + 3 + 6 = 21`). You land carrying **one loaded magazine, three spare magazines, three grenades, one LAW, one time bomb and one first-aid kit** = weight 22. A Ranger cannot carry three pods' worth; a wounded Ranger with two pods' worth can barely run *(manual)*.

### 4.7 The status panel and countdown

```
 CARBINE MAGS  04     WOUNDS      00
 GRENADES      03     FIRST AID   01
 LAW ROCKETS   01     WEIGHT      22
 TIME BOMBS    01     TIME       600
```

The magazine count includes the one in the gun. The clock starts at **600** in the sessions examined *(binary)* and counts down from the moment you land *(manual)*. The map key shows the tactical map with this panel and **pauses the game** *(manual)* — use it to plan.

### 4.8 Scoring, promotion and decorations

The assessment screen reports merit points for soldiers and military targets eliminated, then either the objective award or *"Intelligence reports mission not accomplished."* Stealth missions add a **premature-contact penalty** line *(binary)*. On those missions the elimination points can never outweigh the penalty *(manual)*. Merit points accumulate into the career score on the roster.

Ranks *(binary — the game's own rank table)*: PFC → CPL → SGT → SSG → PSG → SGM → 2LT → 1LT → CPT → MAJ → LTC → **COL**. The roster also uses `KIA` and `POW` for Rangers who did not come back.

Decorations, in ascending order: `COM1` Army Commendation Medal, `COM2` second award, `BSTR` Bronze Star, `SSTR` Silver Star, `DSC` Distinguished Service Cross, `CMH` Congressional Medal of Honor, plus the `(CMPN)` campaign ribbon. The exact merit thresholds for each promotion and award were **not** recovered.

What the manual says about promotion is simply: **"If you complete your mission successfully you can expect to be promoted"** — through the twelve ranks in order, with **Colonel available only on a Campaign**; medals are for "achievement above and beyond the call of duty", with the **Medal of Honor also Campaign-only**. It gives no merit figures. A Ranger on Campaign can't pick his missions, but is eligible for promotions and awards that single-mission Rangers are not *(manual, 1987 edition on Steam)*. No web source with numeric thresholds was found.

### 4.9 Capture and rescue

A Ranger who is surrounded and captured (rather than killed) is listed as `POW`. Captured veterans are held at the P.O.W. camp: completing **Liberate a P.O.W. Camp** with another Ranger returns them to active duty *(manual; Wikipedia)*.

---

## 5. Campaign & mission guide

Briefing summaries below paraphrase the game's own briefing text. "Challenge" is the game's fixed rating (1–3).

### Overview

| # | Mission | Terrain | Challenge | Stealth required? |
| --- | --- | --- | --- | --- |
| 1 | Destroy a Munitions Depot | Desert | 2 | No — loud is fine |
| 2 | Steal a Code Book | Temperate | **1** | Helpful (garrison is alert) |
| 3 | Disable Enemy Aircraft | Arctic | **1** | **Yes — or the jets leave** |
| 4 | Capture an Enemy Officer | Desert | **1** | Helpful |
| 5 | Cut a Pipeline | Temperate | 3 | No |
| 6 | Knock Out Enemy Radar Array | Arctic | 3 | No |
| 7 | Disable SAM Site | Desert | 2 | **Yes — penalty** |
| 8 | Liberate a P.O.W. Camp | Temperate | 2 | **Yes — prisoners may be moved** |
| 9 | Photograph an Experimental Aircraft | Arctic | 2 | **Yes — near the hangar** |
| 10 | Free the Hostages | Desert | 2 | Yes — near the prison |
| 11 | Create a Diversion | Temperate | 3 | **Yes until the buzzer, then the opposite** |
| 12 | Delayed Sabotage | Arctic | 3 | **Yes — near the fuel dump** |
| — | `***CAMPAIGN***` | all | 3 | All of the above, in sequence |

### 1. Destroy a Munitions Depot (Desert, challenge 2)

Three targets: an **ammunition shack**, a **bunker-like explosives magazine** and a **fuel dump** — destroy all three. Intelligence says the enemy stores ammunition compatible with your weapons, so you may be able to **raid the ammo stores before blowing them up** *(manual)*. Command recommends a loud approach because extra merit is awarded per kill, but watch the clock: sneak through fortified areas, move quickly through open ones. Save the LAW or a time bomb for the bunker-like magazine.

### 2. Steal a Code Book (Temperate, challenge 1)

Find the **communications post** — look for the distinctive **radio aerial**, inside the walls of a ruined village — and simply **move next to the radio** to take the code pouch. The garrison is an elite unit "expecting trouble", so approach crawling through cover. No demolition needed.

Tip from the briefing: spread your supply pods along your probable route (between ditches is ideal — dash out, grab, dash back), not all at the drop zone and not near fortifications.

### 3. Disable Enemy Aircraft (Arctic, challenge 1)

Reach the runway and destroy **every jet fighter** there. **If the enemy is alarmed before you arrive, the fighters scramble and the mission fails.** Avoid eliminating anyone on the way — use the **knife** if you must. Follow the **ravines**, crawling, and wait for patrols to pass.

### 4. Capture an Enemy Officer (Desert, challenge 1)

Search the **tents** of the HQ for an officer — he wears a **differently coloured uniform**. Move next to him with a weapon and he will usually surrender. Then **recall the Osprey** and defend yourself and the prisoner. **Don't let the prisoner get hurt** (a wounded officer is worth fewer points) and **don't leave him alone** — he may run. Note: the Pickup Point shown before the capture is for emergencies only; once you capture him it moves to the capture location *(manual)*.

### 5. Cut a Pipeline (Temperate, challenge 3)

Destroy the **pumping station**. It is heavily armoured — **only a time bomb can destroy it** *(manual)*. The PC briefing also warns of **minitanks** near the station; the LAW rocket is your answer to armour.

### 6. Knock Out Enemy Radar Array (Arctic, challenge 3)

You land south of a **partially frozen river**; cross it and destroy as many **radar antennas** as you can. Beware unsafe ice patches. Manual tip: drop **all pods in the top third** of the combat zone, then run lightly loaded as far as you can before going to cover, leaving surprised patrols behind.

### 7. Disable SAM Site (Desert, challenge 2)

Destroy **all SAM launchers** — at least one, up to four depending on difficulty. **Do not eliminate anyone (except with the knife) until you are in the launch-site area.** They may see you, but if you don't shoot they won't go on full alert. Avoiding contact earns a large bonus; premature contact costs a penalty that kills can never offset. Beware **automated mini-bunkers** that fire at any movement: listen for the whine of their motion detectors, and don't stand between a mini-bunker and a moving enemy soldier *(manual)*.

### 8. Liberate a P.O.W. Camp (Temperate, challenge 2)

Prisoners are in **tiger pits**. Blow up the **small concrete pyramid** (the central control module) between the pits to expose the controls, then **walk into the lever to kick it**. Recall the Osprey and defend the prisoners. Show yourself too early and the prisoners are moved away (with a penalty). Any captured veteran Rangers are freed by this mission. If caught in an MG nest's fire zone, **dodge back and forth as you run** *(manual)*.

### 9. Photograph an Experimental Aircraft (Arctic, challenge 2)

Infiltrate the airfield and get into the **hangar** long enough to photograph the aircraft. Elsewhere a low profile isn't essential, but **anyone who sees you enter the hangar will follow and stop you**. Clear or avoid every sentry with sight of the door; the knife is silent. A hand grenade blows a hole in barbed wire or a path through a minefield, at the cost of noise *(manual)*.

### 10. Free the Hostages (Desert, challenge 2)

The hostages are in a **concrete building with an adjacent guard house**. Eliminate the guards, **blow open the prison door with a grenade**, recall the Osprey and defend until it arrives. The enemy would rather kill the hostages and may try to destroy the prison. **Manual tip: recall the plane *before* blowing the door** — the defence period is shorter.

### 11. Create a Diversion (Temperate, challenge 3)

Lie low **until the countdown buzzer sounds**, then fight your way toward the border, causing as much damage as possible; the Pickup Point is in the border zone. Shooting before the alarm is severely penalised. **You cannot recall the Osprey** — it arrives when the clock reaches zero, so manage your route against the clock. The border has turret bunkers, wire, mines and proximity bombs on posts. A LAW fired at a distant target makes a good diversion to pull searching troops away from you *(manual)*.

### 12. Delayed Sabotage (Arctic, challenge 3)

Plant a time bomb at the **aviation fuel dump**. Your bombs are pre-set to go off at midnight whatever fuse you choose. **Do not be seen near the dump** or the bomb will be found. The manual's trick: **catch a guard in a guardhouse, eliminate him and wear his uniform** to approach the dump disguised. Wait until you hear no soldiers moving nearby before going in *(manual)*.

### The Campaign

Runs all twelve missions in sequence with one Ranger. It is the only route to **Colonel** and the **Congressional Medal of Honor** *(binary: the messages exist and the roster's `(CMPN)` marker records it)*. Treat it as a test of resource discipline: every wound and lost first-aid kit matters for the next mission only in the sense that your Ranger must survive all twelve.

---

## 6. Maps

There are **no fixed maps** to print: each mission's map is generated when you play it *(Wikipedia; this repo's reverse engineering found no stored mission maps)*. What is fixed is the shape — a tall north–south strip the Osprey flies along:

```
     ┌──────────────────────────────┐
     │  OBJECTIVE AREA               │  tents / bunkers / target
     │  wire, mines, trenches        │
     │        X  Pickup Point        │  (at or near the objective)
     │  open ground, scattered cover │
     │  DROP ZONE                    │  you jump here
     │  badlands (south)             │  landing here can end the mission
     └──────────────────────────────┘
```
*(Schematic layout described in the manual's airdrop and parafoil sections — not a real map.)*

### Map symbols by terrain *(binary/manual)*

| Desert | Temperate | Arctic |
| --- | --- | --- |
| MG nest, bunker, barbed wire, minefield | MG nest, bunker, barbed wire, minefield | MG nest, bunker, barbed wire, minefield |
| Trench | Ditch | Ravine |
| Wall, tent, guard house | Wall, tent, turret bunker | Wall, hangar, guard house |
| Boulder, bush | Tree stump, pond | Fir tree, snow drift |
| SAM launcher | Manned turret | Radar |
| Ammo shack, explosives magazine, fuel dump, hostage prison | Communications post, tank traps, proximity mines, tiger pit, fuel dump | Aircraft, airstrip, aviation fuel dump, icy pond |

Reading the map: trenches, ditches and ravines are the safe roads; wire, minefields and proximity mines wound on contact (including on landing); walls and bunkers stop bullets; icy ponds are not solid.

---

## 7. Reference

### 7.1 Weapons *(binary weapon codes; manual effects)*

| Code | Weapon | Ammo you land with | Best use |
| --- | --- | --- | --- |
| 0 | Carbine | 4 magazines × 30 rounds | Troops |
| 1 | Hand grenade | 3 | MG nests, doors, wire, minefields, groups |
| 2 | LAW rocket | 1 | Armour, minitanks, long-range diversion |
| 3 | Time bomb | 1 | Structures (only thing that kills the pipeline pump), diversions |
| 4 | Knife | — | Silent kills |

### 7.2 Mission table

See the overview in §5.

### 7.3 Ranks *(binary)*

| Index | Rank | Index | Rank |
| --- | --- | --- | --- |
| 0 | PFC — Private First Class | 6 | 2LT — Second Lieutenant |
| 1 | CPL — Corporal | 7 | 1LT — First Lieutenant |
| 2 | SGT — Sergeant | 8 | CPT — Captain |
| 3 | SSG — Staff Sergeant | 9 | MAJ — Major |
| 4 | PSG — Platoon Sergeant | 10 | LTC — Lieutenant Colonel |
| 5 | SGM — Sergeant Major | 11 | COL — Colonel |

### 7.4 Decorations *(binary)*

| Ribbon code | Award |
| --- | --- |
| `COM1` | Army Commendation Medal |
| `COM2` | Army Commendation Medal (second award) |
| `BSTR` | Bronze Star |
| `SSTR` | Silver Star |
| `DSC` | Distinguished Service Cross |
| `CMH` | Congressional Medal of Honor |
| `(CMPN)` | Campaign ribbon (full twelve-mission campaign) |

### 7.5 Copy-protection ribbon names *(binary)*

The look-up can ask about any of these: Army Achievement Medal, Army Commendation Medal, Army of Occupation Medal, Asiatic-Pacific Campaign, Bronze Star, Distinguished Service Cross, Distinguished Service Medal, European-African Campaign, Good Conduct Medal, Joint Meritorious Unit Award, Korean Service Medal, Legion of Merit, NCO Professional Development, Oversea Service, Presidential Unit Citation, Purple Heart, Silver Star, Soldier's Medal, United Nations Service Medal, Valorous Unit Award, Vietnam Pres. Unit Citation, Vietnam Service Medal, World War II Victory Medal. Match the ribbon colours on screen to the manual's plate.

### 7.6 Enemy defences *(manual)*

| Defence | Notes |
| --- | --- |
| Soldiers / patrols | Wait for patrols to pass; crawl in depressions |
| Machine-gun nests, bunkers | Zig-zag when crossing a fire zone; grenades work on MG nests |
| Automated mini-bunkers | Shoot any movement in their detector's range — including enemy soldiers |
| Minitanks | LAW rocket |
| Turret bunkers, proximity bombs on posts | Border zone of *Create a Diversion* |
| Mines, barbed wire | Wound on contact; a grenade clears a path (noisily) |

---

## 8. Tips & strategy

1. **Plan on the map screen.** It pauses the game. Pick a route through trenches/ditches/ravines before you move.
2. **Crawl by default** near anything hostile; walk to recover stamina in safe ground; run only across short open gaps.
3. **Fire only when you must.** Half of the twelve missions (3, 7, 8, 9, 11, 12) fail or are penalised on premature contact or on being seen; the knife is the quiet option.
4. **Match tool to target:** knife = silence, carbine = troops, grenade = MG nests/doors/wire, LAW = armour, time bomb = structures and diversions.
5. **Heal at one or two wounds**, never wait — at three you are dead.
6. **Drop pods on your route**, spaced out, in open ground (pods landing in a ditch or on a boulder can be damaged and lost — *manual*). Never next to enemy fortifications.
7. **Recall the Osprey as soon as the objective is done** (except in *Create a Diversion*). For defend-the-prisoner missions, recall *before* triggering the defence phase where the briefing allows it.
8. **Learn every mission with a Practice Ranger** first. A veteran's death is permanent.
9. **Don't land badly.** Steer the parafoil to clear ground; a minefield or the southern badlands can end the mission immediately.

**Common mistakes:** never pressing fire at the jump light (mission aborted, nothing scored); landing on wire; grenades against the pipeline pump (only a time bomb works); standing next to a ticking bomb; shooting a sentry on the way to the SAM site.

---

## 9. Cheats & exploits (no trainer needed)

### 9.1 Built-in cheat codes, debug modes and launch switches

- **No player-facing cheat codes are known for the PC version.** A web search turned up only trainer-style lists (e.g. "infinite continues / stage select" entries on a forum list of trainers), not built-in codes.
- **Possible developer resupply key `?` — unconfirmed.** `AR.EXE` contains a leftover routine, in a secondary command-dispatcher block, that answers the `?` key by setting spare magazines, grenades, LAW rockets, time bombs and first-aid kits to **3 each**. The routine exists in the binary, but this repo's analysis did not trace whether the shipped game still routes the key to it, and it was never tested in play. Neither the manual nor any web page found in the second pass mentions it. Try it on a Practice Ranger; don't rely on it. *(This repo's binary evidence for the code; reachability untested.)*
- **Unidentified toggles.** The dispatcher also toggles internal flags on `K` and on one function-key code; their effect (probably a display or sound option) is unknown.
- **No command-line switches** were found; graphics mode and controls are chosen at the start-up prompts.

### 9.2 Gameplay exploits and bugs

| Exploit | How | Tag |
| --- | --- | --- |
| **Map screen as a pause** | The map key pauses the game; use it freely to plan and to catch your breath | [Verified] — manual; this repo's notes |
| **Practice Rangers are free** | A Practice Ranger's result is never written to the roster — rehearse any mission risk-free | [Verified] — this repo's binary/live testing |
| **Raid the enemy's ammo** | In *Destroy a Munitions Depot* the stored ammunition fits your weapons; collect before you destroy | [Reported] — manual |
| **Disguise** | In *Delayed Sabotage*, kill a guard inside a guardhouse and take his uniform to walk up to the fuel dump | [Reported] — manual |
| **Mini-bunkers shoot anything that moves** | Their motion detectors can't tell friend from foe; an enemy soldier moving through their arc draws their fire (the manual warns this works against you, too) | [Reported] — manual |
| **Diversions** | A long-fuse time bomb or a LAW fired at a distant target pulls nearby troops toward the explosion | [Reported] — manual |
| **Recall before the door** | In *Free the Hostages*, recall the Osprey before blowing the prison door to shorten the defence phase | [Reported] — manual |
| **Grenades through obstacles** | A grenade blows a hole in barbed wire or a path through a minefield | [Reported] — manual |
| **Zig-zag through MG fire** | Dodging left and right while running makes it harder for MG nests and bunkers to hit you | [Reported] — manual |
| **Easy has no enemy grenades** | On the C64 version enemy soldiers throw grenades at every difficulty except Easy — one more reason to learn missions at the bottom of the slider | [Reported] — Orphaned Games article (C64 version only; not checked on PC) |
| **Shoot open doors for ammo** | Doors on the map can hide ammunition; the same writer staggers supply pods because the total ammo dropped exceeds what the Ranger can carry | [Reported] — Orphaned Games article (C64) |
| **Lure enemies onto thin ice** | On Arctic maps, draw pursuers across weak spots on frozen ponds | [Reported] — Orphaned Games article (C64) |

No duplication bugs or sequence breaks are known for this game.

### 9.3 Save and file tricks

- **Back up `ROSTER.DAT`.** The six-ranger career roster lives in one 495-byte file in the game folder. The game rewrites it when a veteran's mission ends. Copy it somewhere safe before a risky mission and copy it back (with the game closed) if your Colonel dies — the classic floppy-era "backup disk" habit. [Verified — this repo's analysis of the file]
- **Rescue instead of restore.** If a veteran is captured (`POW`) rather than killed, run *Liberate a P.O.W. Camp* with another Ranger to get him back. [Verified — manual and Wikipedia]
- **Difficulty slider.** The Mission Difficulty slider is a legitimate way to make any mission easier at the cost of merit points; leave it at the far left while learning.
- **Emulator speed.** If the action is too fast to control on your setup, lower DOSBox's `cycles` (e.g. `Ctrl+F11` repeatedly). This is a general DOSBox technique, not something specific to this game.
- **Copy protection:** answer it from the manual's ribbon plate (§1, §7.5); no patching needed.

For direct memory/save editing, see the [Airborne Ranger trainer](../AirborneRangerTrainer/README.md).

---

## 10. Sources

- This repository: [`AirborneRangerTrainer/docs/ReverseEngineering.md`](../AirborneRangerTrainer/docs/ReverseEngineering.md) (EXEPACK unpack, status panel, command dispatcher, roster format, copy protection — read from `AR.EXE` and a live DOSBox session), [`AirborneRangerTrainer/README.md`](../AirborneRangerTrainer/README.md), the trainer's `Game/GameFacts.cs` and `MissionBook.cs`, and the earlier [`StrategyGuide.md`](../AirborneRangerTrainer/docs/StrategyGuide.md).
- *Airborne Ranger Field Manual*, MicroProse, ZX Spectrum edition, Change 1, October 1988 — World of Spectrum: <https://worldofspectrum.org/pub/sinclair/games-info/a/AirborneRanger.pdf> (mission briefings, tactical tips, movement and weapon rules).
- Wikipedia, *Airborne Ranger*: <https://en.wikipedia.org/wiki/Airborne_Ranger> (platforms, randomised maps, POW rescue, ranks).
- Steam store page (Atari re-release, DOSBox): <https://store.steampowered.com/app/1703070>.
- The manual linked from that page (MicroProse, 1987; promotions and awards, copy-protection procedure, "keyboard overlay" and "Technical Supplement" references): <https://store.steampowered.com/manual/1703070>.
- Orphaned Games, "Airborne Ranger" (C64 retrospective — tactics, Easy-level grenade note): <https://orphanedgames.com/articles/Airborne_Ranger/Airborne_Ranger.html>.
- VOGONS thread on keyboard weapon switching in DOSBox (found by search; not readable at the time): <https://www.vogons.org/viewtopic.php?p=263662>.
- Second-pass web searches for the PC keyboard card, promotion thresholds and cheats found nothing further.
- VOGONS thread listing trainer features (no built-in codes): <https://www.vogons.org/viewtopic.php?p=831594>.

**Corrections to the earlier per-trainer guide:** it gave the death threshold correctly (3 wounds on PC) but did not note the manual's four; it described the officer's uniform and the hostages' prison without sources (both now sourced to the manual); and it missed the manual's disguise, ammo-raid and recall-before-the-door tactics.

**Confidence legend:** [Verified] = confirmed by two independent sources or by this repository's own binary/live evidence; [Reported] = one source only (usually the manual); "unconfirmed" = present in code or rumoured but not tested.
