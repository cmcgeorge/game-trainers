# BeachHead 2000 — Clue Book & Strategy Guide

*Digital Fusion, Inc. / WizardWorks, 2000 · Covers: the Windows game as shipped in the Steam "BeachHead Gold Edition" (Digital Fusion, 2025; folder `509610`, front end `Bh.exe`, level scripts `beachhead\Level_00`…`Level_60`), with the DDrawCompat/dgVoodoo wrappers it includes*

> **Spoiler levels.** Sections 1–4 are spoiler-light. Section 5 lists the contents of every level.

## Contents

1. [The game at a glance](#1-the-game-at-a-glance)
2. [Getting started](#2-getting-started)
3. [Controls](#3-controls)
4. [How the game works](#4-how-the-game-works)
5. [Campaign & level guide](#5-campaign--level-guide)
6. [Maps](#6-maps)
7. [Reference](#7-reference)
8. [Tips & strategy](#8-tips--strategy)
9. [Cheats & exploits (no trainer needed)](#9-cheats--exploits-no-trainer-needed)
10. [Sources](#10-sources)

**Where facts come from.** Most of this guide is taken from the game's **own help screens** (the `scn\*.PCX` pages shown by the in-game HELP and STATS buttons), the shipped `readme.txt`, and the plain-text **level scripts** in `beachhead\`. Those are marked *(help)*, *(readme)* and *(level files)*.

---

## 1. The game at a glance

You are the lone defender of a beach, sitting in a reinforced-concrete bunker with a twin-barrel anti-aircraft gun and an anti-tank cannon. Wave after wave of landing craft, tanks, APCs, helicopters, fighter-bombers and heavy bombers come at you. Destroy them before they destroy you *(help: Game Overview)*.

- **Kind of game:** first-person shooting gallery / arcade defence, a loose remake of the 1983 *Beach Head* *(Wikipedia)*.
- **Goal:** survive as many levels as possible and score the most points. The level scripts run from `Level_01` to `Level_60` *(level files)*; Wikipedia describes the game as having no ending.
- **Your health** is the **SHIELD** percentage — the protection the bunker still gives you. At 0 % you are exposed and killed *(help: Scoring)*.
- **The enemy's health** is the **ENEMY** percentage on the HUD — the strength left in the attacking force. Every enemy you destroy knocks a fixed percentage off it (§4.3) *(help)*.

### Version notes

- The Gold Edition bundles BeachHead 2000, BeachHead 2002 and BeachHead Desert War, each complete, with **DDrawCompat** (a DirectDraw wrapper) for modern Windows, a **Level Editor** for custom battles, and community leaderboards *(Steam store page)*.
- The level scripts in `beachhead\` are what the game plays. A second set in the `Original Levels` folder (the Level Editor's source copies) is identical **except Level 1**, which there has a very different, much easier setup (1000/50/50 ammo, artillery) — treat that folder as editor material, not the real level 1 *(level files)*.

### Running it today

- Launch from Steam. The game was designed for **4:3, 640×480**; expect pillarboxing *(Steam page)*.
- It runs full-screen by default. To play in a window, swap the bundled wrappers: back up the root `ddraw.dll` (DDrawCompat), copy `DDraw.dll`, `D3D9.dll` and `dgVoodoo.conf` from the `dgVoodoo\` subfolder into the game root, and set `FullScreenMode = false` (and `CaptureMouse = false`) in `dgVoodoo.conf`. Reverse the swap to go back *(this repo's trainer README; tested by its author)*.

---

## 2. Getting started

### The front end *(help: Game Interface)*

| Button | Function |
| --- | --- |
| **FILE** | Save, load, start, continue, and exit a game |
| **PLAY** | Play directly |
| **OPTIONS** | Screen resolution and control device |
| **HELP** | Game instructions: overview, goals, tips, weapons, scoring, controls |
| **SCORES** | Best scores and the **STATS** pages (one data sheet per enemy unit — §7.2) |
| **CREDITS** / **QUIT** | Credits; quit to Windows |

### The HUD *(help)*

| Element | Meaning |
| --- | --- |
| **SHIELD** (top left) | Your bunker's remaining protection, 100 % = full |
| **Level n m:ss** (top centre) | Current level and the level timer |
| **ENEMY** (top right) | Remaining enemy strength, 100 % = full |
| **AMMO** (bottom left) | Rounds left for the current weapon |
| Artillery icon | Artillery support is available — press `A` |
| **SCORE** (bottom centre) | Points |
| **MISSILES** (bottom right) | Missiles remaining |

### First hour

Play the first few levels with the **mouse** (§3). Learn to switch between the AA gun and the cannon with `Space`, and to fire missiles with `M` only at aircraft. Level 1 gives you only 150 AA rounds and no cannon shells or missiles; level 2 adds three missiles; level 4 is the first with cannon shells *(level files)*.

---

## 3. Controls

### Keyboard *(help: Game Controls — Keyboard)*

| Key | Action |
| --- | --- |
| `Space` | **Toggle weapons** (AA gun ⇄ AT cannon) |
| `M` | **Shoot a missile** |
| `G` | **Hand gun** (single-shot auto) |
| `A` | **Artillery barrage** (when the artillery icon is shown) |
| `P` | Pause / resume |
| `Esc` | Back to the game interface (quit the game) |
| `Tab` | Toggle screen resolution |
| `1` / `2` / `3` | Screen resolution: large / medium / small |
| `4` | Sky map on/off |
| `S` | Sound on/off |

### Mouse *(help)*

Move the mouse to aim; **left button** fires — one click, one shot; hold for continuous fire at the weapon's rate. Moving the mouse forward aims up. `R` or `I` reverses the up/down axis; `+` / `-` changes the left-right (traverse) speed — five sensitivity levels, X axis only *(help; readme)*.

### Joystick *(help)*

Move the stick to aim, pull the trigger to fire; all keyboard commands still work. Note that up/down is the opposite of the mouse: pulling back aims up. `R`/`I` and `+`/`-` work the same way.

### Developer keys *(readme — "Message from the Programmer", Ken Elhardt)*

| Key | Effect |
| --- | --- |
| `F` | Toggle the score display to a **frames-per-second** counter |
| `.` or `>` | Dial in the processor clock rate (for the benchmark) |
| `L` | Toggle the **frame limiter** (an `L` after the fps figure means it is on; it caps the game at 30–35 fps) |
| `1`–`4` | Lower resolution to raise frame rate when there are many units on screen |

---

## 4. How the game works

### 4.1 Your weapons *(help: Weapons)*

| Weapon | Key | Best against | Weak against |
| --- | --- | --- | --- |
| **AA gun** — twin-barrel 30 mm "Artemis", rapid fire | default, `Space` to toggle | Aircraft, troops and other soft targets | Armour |
| **AT cannon** — 76 mm anti-tank gun, slow-firing | `Space` to toggle | Tanks, APCs, landing craft, troop clusters (especially loaded vehicles) | Fast aircraft (a single slow shot rarely hits) — though it can hit a **hovering** helicopter |
| **Heat-seeking missiles** | `M` | Fast aircraft: fighters and bombers | — (limited supply) |
| **Hand gun** — .45 M1911, desperation weapon | `G` | Troops at close range | Armour, aircraft, long range |

**Missiles** home on the nearest heat source *in the direction you shot* and twist to intercept. Aimed at the ground they fly straight like any other weapon, and they work on armour and troop concentrations too *(help)*. The level header's ammunition line gives your **Bullets / Projectiles / Missiles** — AA rounds, cannon shells and missiles *(level files)*.

### 4.2 Shield and damage *(help: Scoring)*

Each enemy weapon removes a fixed percentage of your shield per hit:

| Ammunition | Shield damage per hit |
| --- | --- |
| Bomb | 5 % |
| Rocket | 5 % |
| Tank gun shell | 5 % |
| Hand grenade | 5 % |
| Bullet (rifle, MG, aircraft gun) | 1 % |

Faster and more stable weapons (an attack helicopter hovering) land more hits and so do damage faster. **Soldiers are the special danger:** if enough of them reach the bunker and surround you, their close-range fire kills you **regardless of how much shield you have left** *(help: Weapons)*.

### 4.3 Enemy strength and scoring *(help: Scoring; STATS pages)*

Every enemy unit is worth a share of the enemy's total strength, and the points for destroying it are proportional. The help page states values per unit; the per-unit STATS pages show the same values ×10, which is how the score counter counts.

| Target | Points (STATS) | Enemy strength removed | Damage it can do to you |
| --- | ---: | ---: | --- |
| Soldier | 10 | 1 % | 1 %/bullet, 5 %/grenade |
| Tank (M48) | 50 | 5 % | 5 %/shell |
| B-52 bomber | 50 | 5 % | 5 %/bomb |
| Fighter-bomber | 100 | 10 % | 5 %/bomb, 1 %/bullet |
| Attack helicopter (AH-1) | 100 | 10 % | 5 %/rocket, 1 %/bullet |
| APC (M113), loaded | 80 | 8 % | none |
| APC, empty | 20 | 2 % | none |
| Transport helicopter (S-65), loaded | 100 | 8 % | none |
| Transport helicopter, empty | 20 | 2 % | none |
| Troop barge, loaded | 100 | 10 % | none |
| APC barge, loaded | 100 | 10 % | none |
| Tank barge, loaded | 70 | 7 % | none |
| Any barge, empty | 20 | 2 % | none |
| **C-130 transport (friendly)** | **−100** | — | none — **it drops ammunition and supplies for you** |

(The help's text table gives a loaded troop helicopter 8 points and 8 %, while the S-65's own data sheet says 100 points — the only disagreement between the two.) The key lesson: **a loaded transport is worth its cargo** — an APC carrying 6 troops is worth 8 points (6 + 2) in the help's units, an empty one only 2.

### 4.4 The enemy *(help: Weapons; STATS)*

| Unit | Armour / notes | Vulnerable to |
| --- | --- | --- |
| **Landing craft** (troop, APC and tank barges) | 12 mm; troops are protected while the gate is shut | **Cannon and missiles only** |
| **APC (M113)** | Carries 6 troops; unloads them anywhere on the beach, in front of or behind your position | Cannon and missiles only |
| **Tank (M48)** | Thick front armour; a hit on engine or wheels only immobilises it — it keeps shooting. Only a direct hit on the front/body or turret destroys it | Cannon at short range, cannon to the rear/sides at long range, missiles |
| **Soldiers** | The most vulnerable *and* the most dangerous targets; numerous, attack from all directions | Everything, including friendly fire |
| **Attack helicopter (AH-1)** | 30 mm chain gun and 10 rockets; slow but can hover and change direction quickly | AA gun, missiles; cannon when it hovers |
| **Transport helicopter (S-65)** | Unarmed; lands troops behind the beach to surprise you | Most weapons |
| **Fighter-bomber** | Two 500 lb bombs and a 30 mm gun; very hard to hit | Missiles, AA gun |
| **B-52 bomber** | High-altitude carpet bombing (9 × 500 lb) | Missiles, AA gun |
| **C-130 (friendly)** | Drops ammunition and supplies | **Don't shoot it** (−100) |

The enemy also **learns**: the help warns that later levels use better tactics, smarter individual weapons and better-coordinated attacks *(help: Tips)*.

### 4.5 Level scripts *(level files)*

Each level is a plain-text file that sets:

- `Ammo <bullets> <projectiles> <missiles>` — your starting AA rounds, cannon shells and missiles.
- `Time <n>` — the **level timer** (the Level Editor's help screen labels the TIME box exactly that, and the HUD shows it as `m:ss`). The help screen gives no unit; the shipped levels use 60–200, which reads naturally as seconds (120 = 2:00), but that is an inference.
- `Aggression <tank> <jet> <heli-gun> <heli-rocket>` — 1 (timid) to 9 (vicious).
- `Artillery <0|1>` — whether you get the `A` artillery barrage.
- A list of unit slots (infantry barges, vehicle barges, tanks, APCs, bombers, jets, attack helicopters, transport helicopters, C-130), each either **present at the start** (`Visible 1`) or **arriving later** after a `Delay`, some flagged `Revive`.

What the Level Editor's own help screen (`scn_editor\BHeditorhelp.pcx` in the Gold Edition) says about these fields *(editor help)*:

- **Delay** is "the time delay for an object to appear on the scene", entered in the editor as **0 (no delay) or 1–5 units of delay between waves**. The level files store it in hundreds (100–3,000 in the shipped levels), so the editor's 1–5 is a coarser scale over the same field; the exact conversion was not established.
- **Revive** is the editor's **"Lives"** box: *"the number of times an object appears or reappears on the scene (after it has been destroyed)."* The shipped levels only ever use `0` and `1`, so read `Revive 1` as "this unit comes back after you destroy it"; whether a larger number would bring it back more often was not tested.
- **Vehicle barges and vehicles are linked**: there are six vehicle barges and at most six vehicles in them — all six can be tanks, or a mix of tanks and **up to three APCs**.
- The editor's buttons install, play-test, load, save and clear sets of levels.

---

## 5. Campaign & level guide

### 5.1 How the campaign escalates *(level files)*

| Phase | Levels | What changes |
| --- | --- | --- |
| **Training** | 1–5 | Small waves, little or no cannon ammunition. Level 1: three infantry barges, 150 AA rounds, nothing else. Missiles appear from level 2 |
| **Armour arrives** | 5–10 | Vehicle barges and tanks from level 5, APCs from level 6; level 10 opens with six attack helicopters at heli-gun aggression 8 |
| **Artillery and combined arms** | 11–20 | `A` artillery support on most levels; everything at once from level 16 |
| **Full assault** | 21–34 | Tanks in sixes, bombers in threes, jets in waves of up to ten (levels 27 and 32) |
| **Long battles** | 35–46 | Time rises to 150–200; aggression mostly 6–8 on all four axes |
| **Maximum aggression** | 47–60 | Aggression 9/9/9/9 from level 48 on; cannon ammunition shrinks again (as low as 3 shells on level 60) while the waves stay huge |

### 5.2 Level table *(level files)*

Abbreviations: **IB** infantry barge, **VB** vehicle barge, **Tk** tank, **APC**, **Bmb** bomber, **Jet**, **AH** attack helicopter, **TH** transport helicopter. "Ammo B/P/M" = AA rounds / cannon shells / missiles. "Aggr T/J/HG/HR" = tank / jet / helicopter-gun / helicopter-rocket aggression (1–9). "At start" = slots present when the level begins; "Later" = slots that arrive after a delay; "Revive" = how many of those later slots carry the `Revive 1` flag. Every level also has a C-130 entry. (`Level_00`, not listed, is a tiny 60-second script with three vehicle barges and three tanks; the HUD numbers levels from 1, so it does not appear to be part of normal play.)

| Lvl | Time | Ammo B/P/M | Aggr T/J/HG/HR | Artillery | At start | Later | Revive |
|---|---|---|---|---|---|---|---|
| 1 | 90 | 150/0/0 | 2/2/2/2 | — | 3 IB | 1 Bmb, 1 Jet, 1 AH, 1 TH | — |
| 2 | 120 | 120/0/3 | 3/3/3/2 | — | 2 AH | 4 IB, 1 Bmb, 1 TH | 3 IB |
| 3 | 120 | 200/0/5 | 3/3/3/2 | — | 3 AH | 4 IB, 1 Bmb, 1 TH | 4 IB |
| 4 | 120 | 200/5/5 | 3/3/3/2 | — | 2 Jet | 4 IB, 1 Bmb, 1 TH | 3 IB |
| 5 | 120 | 200/5/5 | 2/2/3/2 | — | 2 VB, 2 Tk, 2 Jet | 4 IB, 1 Bmb, 1 TH | 3 IB |
| 6 | 120 | 200/5/5 | 3/3/3/2 | — | 2 Jet | 4 IB, 2 VB, 2 APC, 1 Bmb, 1 TH | 3 IB, 2 VB, 2 APC |
| 7 | 120 | 200/6/8 | 3/3/3/2 | — | 4 Jet | 4 IB, 3 VB, 3 APC, 1 Bmb, 1 TH | 3 IB, 3 VB, 3 APC |
| 8 | 120 | 200/6/8 | 3/3/2/2 | — | 4 Jet, 3 AH | 4 IB, 3 VB, 3 APC, 1 Bmb, 1 TH | 4 IB, 2 VB, 2 APC |
| 9 | 120 | 200/5/5 | 3/3/3/3 | — | 2 VB, 2 Tk, 2 Bmb, 3 AH | 4 IB, 1 TH | 4 IB |
| 10 | 120 | 200/5/7 | 3/3/8/7 | — | 6 AH | 4 IB, 3 VB, 3 Tk, 1 Bmb, 3 TH | 3 IB, 3 VB, 3 Tk, 2 TH |
| 11 | 120 | 200/8/8 | 4/3/4/3 | yes | 2 IB, 4 AH | 4 IB, 3 VB, 3 Tk, 1 Bmb | 4 IB, 3 VB, 3 Tk |
| 12 | 120 | 200/6/2 | 3/5/4/3 | yes | 2 Jet, 3 AH | 4 IB, 6 VB, 3 Tk, 3 APC, 1 Bmb | 4 IB, 3 VB, 3 APC |
| 13 | 120 | 200/8/8 | 4/3/4/3 | yes | 2 IB, 6 AH | 4 IB, 3 VB, 3 Tk, 3 Bmb | 4 IB, 3 VB, 3 Tk, 3 Bmb |
| 14 | 120 | 200/8/8 | 4/4/4/3 | yes | 2 IB, 4 AH | 4 IB, 6 VB, 3 Tk, 2 APC, 1 Bmb | 4 IB, 5 VB, 3 Tk, 2 APC |
| 15 | 120 | 200/0/13 | 5/6/5/3 | — | 5 Jet | 4 IB, 3 VB, 1 Bmb, 4 Jet, 2 TH | 4 Jet, 2 TH |
| 16 | 120 | 200/10/10 | 4/4/4/4 | yes | 4 IB, 4 VB, 2 Tk, 2 APC, 2 Bmb, 3 Jet, 5 AH | 1 VB, 2 TH | 2 TH |
| 17 | 120 | 200/10/10 | 4/4/4/4 | yes | 4 IB, 5 VB, 3 Tk, 2 APC, 2 Bmb | 2 Jet, 4 AH, 2 TH | 2 Jet, 3 AH, 2 TH |
| 18 | 120 | 200/10/10 | 5/5/4/4 | yes | 4 IB, 5 VB, 3 Tk, 2 APC, 2 Bmb | 2 Jet, 4 AH, 2 TH | 2 Jet, 3 AH, 2 TH |
| 19 | 120 | 200/10/10 | 5/3/4/3 | yes | 4 IB, 5 VB, 3 Tk, 2 APC, 2 Bmb | 4 Jet, 4 AH, 2 TH | 4 Jet, 4 AH, 2 TH |
| 20 | 120 | 250/10/10 | 5/4/6/4 | yes | 6 IB, 3 AH | 6 VB, 6 Tk, 3 APC, 3 Bmb, 2 Jet, 1 AH, 2 TH | 6 VB, 3 Tk, 3 APC, 2 Jet, 2 TH |
| 21 | 120 | 200/12/12 | 5/4/5/4 | — | 3 AH | 4 IB, 6 VB, 6 Tk, 3 APC, 3 Bmb, 2 Jet, 1 AH, 2 TH | 4 IB, 5 VB, 4 Tk, 2 APC, 3 Bmb, 2 Jet, 2 TH |
| 22 | 120 | 200/12/12 | 5/5/5/4 | yes | 3 Bmb, 5 Jet | 4 IB, 6 VB, 6 Tk, 2 APC, 4 AH, 2 TH | 4 IB, 6 VB, 6 Tk, 2 TH |
| 23 | 120 | 200/12/10 | 5/5/5/5 | — | 4 IB, 3 Bmb, 5 Jet | 2 IB, 6 VB, 6 Tk, 3 APC, 4 AH, 2 TH | 6 VB, 3 Tk, 3 APC, 2 TH |
| 24 | 120 | 250/14/12 | 5/4/5/3 | — | 1 Jet | 4 IB, 6 VB, 6 Tk, 3 APC, 3 Bmb, 6 Jet, 4 AH, 2 TH | 4 IB, 6 VB, 3 Tk, 3 APC, 2 Bmb, 7 Jet, 4 AH, 2 TH |
| 25 | 120 | 250/14/14 | 5/5/8/6 | — | 3 Jet, 4 AH | 4 IB, 6 VB, 6 Tk, 2 APC, 3 Bmb, 2 Jet, 2 AH, 2 TH | 4 IB, 5 VB, 3 Tk, 2 APC, 1 Jet, 2 AH |
| 26 | 120 | 200/13/12 | 5/5/5/5 | — | 2 Jet | 4 IB, 6 VB, 6 Tk, 3 APC, 3 Bmb, 4 Jet, 4 AH, 2 TH | 4 IB, 6 VB, 3 Tk, 3 APC, 5 Jet, 3 AH, 2 TH |
| 27 | 120 | 200/12/14 | 6/7/6/5 | — | 3 Bmb, 10 Jet | 4 IB, 6 VB, 6 Tk, 3 APC, 2 Jet, 4 AH, 2 TH | 3 VB, 3 APC, 2 Jet |
| 28 | 120 | 220/10/10 | 6/5/6/5 | yes | 3 IB, 4 VB, 4 Tk, 3 Jet, 3 AH | 1 IB, 2 VB, 2 Tk, 3 APC, 3 Bmb, 2 Jet, 1 AH, 2 TH | 1 IB, 2 VB, 2 APC, 1 Jet |
| 29 | 120 | 200/10/10 | 6/5/7/5 | yes | 3 Bmb, 2 Jet, 4 AH | 6 IB, 6 VB, 6 Tk, 3 APC, 2 Jet, 2 AH, 2 TH | 6 IB, 6 VB, 3 Tk, 3 APC, 2 Jet, 2 AH, 2 TH |
| 30 | 200 | 250/10/10 | 6/5/7/6 | yes | 3 IB, 3 VB, 3 Tk, 3 Jet, 4 AH | 3 IB, 3 VB, 3 Tk, 3 APC, 3 Bmb, 2 Jet, 1 AH, 2 TH | 3 IB, 3 VB, 3 APC, 2 AH, 1 TH |
| 31 | 120 | 200/10/10 | 6/6/6/6 | yes | 3 Bmb, 2 Jet, 6 AH | 6 IB, 6 VB, 6 Tk, 3 APC, 2 Jet, 3 TH | 2 Jet, 3 TH |
| 32 | 120 | 220/15/15 | 5/6/7/5 | yes | 10 Jet | 6 IB, 6 VB, 6 Tk, 3 APC, 3 Bmb, 2 Jet, 4 AH, 2 TH | 2 IB, 5 VB, 6 Tk, 2 TH |
| 33 | 120 | 250/20/20 | 7/6/7/5 | yes | 4 IB, 3 VB, 3 Jet, 3 AH | 2 IB, 3 VB, 6 Tk, 3 APC, 3 Bmb, 2 Jet, 1 AH, 2 TH | 2 IB, 3 VB, 3 Tk, 3 APC, 1 TH |
| 34 | 120 | 250/20/20 | 7/5/7/6 | yes | 6 IB, 6 VB, 3 Tk, 3 APC, 3 AH, 2 TH | 3 Tk, 3 Bmb, 5 Jet, 1 AH, 1 TH | 3 Jet, 1 AH, 1 TH |
| 35 | 160 | 250/18/20 | 8/7/5/6 | yes | 6 IB, 2 VB, 2 Tk, 2 AH | 4 VB, 4 Tk, 3 APC, 3 Bmb, 5 Jet, 2 AH, 2 TH | 4 VB, 4 Tk, 3 Bmb, 4 Jet, 2 AH, 2 TH |
| 36 | 160 | 250/15/15 | 6/7/8/6 | yes | 4 IB, 6 VB, 3 Tk, 3 APC, 2 AH, 2 TH | 2 IB, 3 Tk, 3 Bmb, 5 Jet, 4 AH, 1 TH | 2 IB, 3 Jet, 4 AH, 1 TH |
| 37 | 150 | 300/20/20 | 7/6/7/6 | yes | 6 VB, 6 Tk, 3 Jet, 4 AH, 2 TH | 6 IB, 3 APC, 3 Bmb, 2 Jet, 1 TH | 5 IB, 2 Bmb, 2 Jet |
| 38 | 160 | 300/20/20 | 7/7/7/6 | yes | 6 IB, 6 VB, 3 Tk, 3 APC, 1 AH | 3 Tk, 3 Bmb, 5 Jet, 3 AH, 2 TH | 2 Bmb, 5 Jet, 3 AH, 2 TH |
| 39 | 160 | 300/20/20 | 7/6/7/7 | yes | 3 IB, 3 VB, 3 Tk, 2 Jet, 1 AH, 1 TH | 3 IB, 3 VB, 3 Tk, 3 APC, 3 Bmb, 3 Jet, 3 AH, 2 TH | 3 IB, 3 VB, 3 Tk, 3 Jet, 2 AH, 2 TH |
| 40 | 200 | 300/10/20 | 7/6/7/7 | yes | 6 IB, 3 VB, 3 APC, 1 Bmb, 2 AH, 2 TH | 3 VB, 6 Tk, 2 Bmb, 5 Jet, 4 AH | 2 Bmb, 5 Jet, 4 AH |
| 41 | 200 | 350/22/22 | 7/6/7/7 | — | 5 IB, 4 VB, 2 Tk, 2 APC, 4 Jet, 3 AH | 1 IB, 2 VB, 4 Tk, 1 APC, 3 Bmb, 1 Jet, 1 AH, 2 TH | 3 Bmb, 1 TH |
| 42 | 200 | 300/22/22 | 7/7/7/6 | yes | 2 IB, 2 Bmb, 3 Jet, 6 AH | 4 IB, 6 VB, 6 Tk, 3 APC, 1 Bmb, 2 Jet, 2 TH | 3 IB, 5 VB, 2 Tk, 3 APC, 1 Bmb, 2 TH |
| 43 | 200 | 350/25/25 | 8/7/8/7 | yes | 6 IB, 5 VB, 3 Tk, 2 APC, 3 Jet, 1 AH, 1 TH | 1 VB, 3 Tk, 1 APC, 3 Bmb, 3 Jet, 3 AH, 2 TH | 2 Bmb, 3 Jet, 2 AH, 2 TH |
| 44 | 200 | 350/30/30 | 8/7/8/7 | yes | 6 IB, 6 VB, 6 Tk, 3 Jet, 1 AH, 1 TH | 3 APC, 3 Bmb, 4 Jet, 3 AH, 2 TH | 3 Bmb, 4 Jet, 3 AH, 2 TH |
| 45 | 200 | 350/25/25 | 8/7/8/7 | yes | 6 IB, 5 VB, 3 Tk, 2 APC, 2 AH | 1 VB, 3 Tk, 1 APC, 3 Bmb, 9 Jet, 4 AH, 2 TH | 1 VB, 1 APC, 3 Bmb, 9 Jet, 3 AH, 2 TH |
| 46 | 200 | 350/30/30 | 8/8/8/8 | yes | 6 VB, 3 Tk, 3 APC, 5 Jet | 6 IB, 3 Tk, 3 Bmb, 4 AH, 2 TH | 6 IB, 3 Bmb, 4 AH, 2 TH |
| 47 | 200 | 400/30/25 | 9/8/9/8 | — | 3 IB, 3 VB, 3 Tk, 1 Jet, 3 AH, 3 TH | 3 IB, 3 VB, 3 Tk, 3 APC, 3 Bmb, 5 Jet, 3 AH | 3 IB, 3 VB, 3 Tk, 2 Bmb, 5 Jet, 3 AH |
| 48 | 200 | 400/30/30 | 9/9/9/9 | yes | 6 IB, 6 VB, 3 Tk, 3 APC, 5 Jet, 4 AH, 2 TH | 3 Tk, 3 Bmb, 1 TH | 3 Bmb |
| 49 | 200 | 400/38/35 | 9/9/9/9 | yes | 6 IB, 5 Jet, 2 AH, 2 TH | 6 VB, 6 Tk, 3 APC, 3 Bmb, 4 Jet, 4 AH, 1 TH | 6 VB, 6 Tk, 3 Bmb, 4 Jet, 4 AH, 1 TH |
| 50 | 200 | 400/40/40 | 9/9/9/9 | yes | 6 IB, 6 VB, 3 Tk, 3 APC, 4 Jet, 3 AH, 2 TH | 3 Tk, 3 Bmb, 5 Jet, 3 AH, 1 TH | 3 Bmb, 5 Jet, 3 AH, 1 TH |
| 51 | 200 | 400/15/25 | 9/9/9/9 | — | 6 IB, 6 VB, 6 Tk, 4 Jet, 6 AH | 3 APC, 3 Bmb, 3 Jet, 2 TH | 3 Bmb, 3 Jet, 2 TH |
| 52 | 200 | 350/10/20 | 9/9/9/9 | — | 6 IB, 6 VB, 3 Tk, 3 APC, 6 Jet, 3 AH, 3 TH | 3 Tk, 3 Bmb, 5 Jet, 3 AH | 3 Bmb, 5 Jet, 3 AH |
| 53 | 200 | 350/12/15 | 9/9/9/9 | — | 3 IB, 3 VB, 3 Tk, 3 Bmb, 7 Jet, 3 AH, 2 TH | 3 IB, 3 VB, 3 Tk, 3 APC, 5 Jet, 3 AH | 3 IB, 3 VB, 3 APC, 2 Jet, 3 AH |
| 54 | 200 | 300/15/15 | 9/9/9/9 | yes | 3 IB, 4 VB, 4 Tk, 3 Bmb, 6 Jet, 3 AH, 2 TH | 3 IB, 2 VB, 2 Tk, 3 APC, 5 Jet, 3 AH | 3 IB, 2 VB, 2 Tk, 2 Jet, 3 AH |
| 55 | 200 | 280/5/18 | 9/9/9/9 | yes | 3 Bmb, 8 Jet, 3 AH, 2 TH | 6 IB, 6 VB, 6 Tk, 3 APC, 4 Jet, 3 AH | 6 IB, 6 VB, 3 Tk, 3 APC, 4 Jet, 3 AH |
| 56 | 200 | 250/5/13 | 9/9/9/9 | yes | 6 IB, 2 VB, 2 APC, 3 Jet, 3 AH | 4 VB, 6 Tk, 1 APC, 3 Bmb, 5 Jet, 3 AH, 2 TH | 4 VB, 3 Tk, 1 APC, 3 Bmb, 5 Jet, 3 AH, 2 TH |
| 57 | 200 | 250/6/10 | 9/9/9/9 | — | 4 IB, 3 VB, 3 Tk, 3 Jet, 3 AH, 1 TH | 2 IB, 3 VB, 3 Tk, 3 APC, 3 Bmb, 5 Jet, 3 AH, 2 TH | 2 IB, 3 VB, 3 Tk, 4 Jet, 3 AH, 2 TH |
| 58 | 200 | 200/6/10 | 9/9/9/9 | yes | 6 IB, 3 VB, 3 Tk, 4 Jet, 2 AH, 3 TH | 3 VB, 3 Tk, 3 APC, 3 Bmb, 5 Jet, 4 AH | 3 VB, 3 APC, 3 Bmb, 5 Jet, 4 AH |
| 59 | 200 | 200/6/10 | 9/9/9/9 | yes | 1 IB, 6 VB, 6 Tk, 2 Bmb, 6 AH, 3 TH | 5 IB, 3 APC, 1 Bmb, 8 Jet | 5 IB, 8 Jet |
| 60 | 200 | 200/3/10 | 9/9/9/9 | — | 4 IB, 6 VB, 3 Tk, 3 APC, 3 Bmb, 7 Jet, 6 AH, 3 TH | 2 IB, 3 Tk, 5 Jet | 2 IB, 5 Jet |

### 5.3 Notes on notable levels

- **Level 1:** AA rounds only — no cannon, no missiles. **Barges are vulnerable only to cannon and missiles** *(help)*, so you cannot sink the three opening barges; cut the troops down as the gates open and as they cross the sand, then deal with the bomber, jet and helicopters that follow.
- **Levels 3–4:** the first attack-helicopter and jet openers; save missiles for the jets.
- **Level 10:** six attack helicopters at the start with heli-gun aggression 8 and heli-rocket 7 — the first real test. Use the AA gun and the cannon on hovering choppers; spend missiles freely.
- **Level 15:** **no cannon shells at all** but 13 missiles, five jets at the start and four more later — a pure air-defence level.
- **Levels 27 and 32:** ten jets at once. Missiles, and lead your AA bursts.
- **Level 30:** the first 200-time level with artillery; a long combined-arms battle.
- **Levels 55–60:** huge waves with very little cannon ammunition (3–6 shells on 57–60). Use missiles on armour and landing craft (they work against ground targets when fired at the ground), and save the AA gun for troops and helicopters.

---

## 6. Maps

There is a single battlefield — the beach in front of your bunker — and no map to draw. The `4` key toggles the on-screen **sky map**, which helps you see incoming aircraft *(help)*.

---

## 7. Reference

### 7.1 Your weapons

See §4.1. Starting amounts for each level are in §5.2.

### 7.2 Enemy and friendly unit data *(help: STATS pages)*

| Unit | Weight | Armour | Armament | Crew | Points |
| --- | --- | --- | --- | --- | --- |
| Assault troop (marines) | — | — | Assault rifle, hand grenades | — | 10 |
| LTCs assault ship (landing craft) | 500–1000 t | 12 mm | none | 2 | tank 20/70, troop 20/100, APC 20/100 (empty/full) |
| M113 APC | 24,600 lb | 12–18 mm | none (6 troops) | 2 | 20 empty / 80 full |
| M48 tank | 104,000 lb | 12.7–120 mm | M41 90 mm gun | 4 | 50 |
| AH-1 attack helicopter | 9,500 lb | 12–18 mm | M230 30 mm chain gun, M157/7 rocket launcher | 2 | 100 |
| S-65 transport helicopter | 34,500 lb | 12–18 mm | none | 2 | 20 empty / 100 full |
| Fighter-bomber | 58,000 lb | — | 2 × Mk 82 500 lb bombs, M61 30 mm gun | 1 | 100 |
| B-52 bomber | 58,000 lb (as printed) | — | 9 × Mk 82 500 lb bombs | 5 | 50 |
| C-130 transport (friendly) | 175,000 lb | — | none | 4 | **−100** |

---

## 8. Tips & strategy

1. **Prioritise.** The help screens stress target priority above all: early on it hardly matters, later it decides whether a level is winnable *(help: Tips)*. A sensible order: whatever is shooting you hardest right now (hovering attack helicopters, tanks with a line on you) → loaded transports before they unload → bombers before they reach release → infantry closing on the bunker.
2. **Kill transports while they are full.** A loaded barge, APC or troop helicopter is worth five times as much as an empty one and takes its whole cargo with it (§4.3).
3. **Never let soldiers swarm the bunker** — enough of them up close kill you whatever your shield.
4. **Right weapon, right target:** AA for aircraft and troops; cannon for armour, barges and hovering helicopters; missiles for fast jets and bombers (and for armour when you are out of shells).
5. **Tanks die only from the front/turret.** Hitting the tracks or engine just immobilises them.
6. **Leave the C-130 alone.** It is on your side, drops ammunition and supplies, and costs 100 points if shot down.
7. **Use the artillery (`A`)** when the icon shows — it is a free barrage on the beach.
8. **Lower the resolution (`1`–`3`)** if the frame rate drops in big battles *(readme)*.
9. **Ammunition is finite per level.** Short, aimed bursts with the AA gun; don't waste cannon shells on jets.

**Common mistakes:** firing the cannon at fast jets; shooting the C-130; ignoring the troops that a transport helicopter drops *behind* the bunker; wasting missiles on soldiers early in a level.

---

## 9. Cheats & exploits (no trainer needed)

### 9.1 Built-in cheat codes, debug modes and launch switches

- **No cheat codes are documented** in the game's help screens or readme, and none were found in the shipped files for this guide. A second-pass web search found the reader-submitted tips below; none comes from the developer, and none was tested for this guide on the Steam build.

| Reported trick | How | What it is said to do | Tag |
| --- | --- | --- | --- |
| **Space + fire / Space + M** | Keep pressing the weapon-toggle key (`Space`) together with fire — one site says the shoot button, the other says `M` (the missile key) | The gun "fires continuously" with unlimited bullets | [Reported] — GameRevolution and Cyberly cheat pages; the two descriptions differ and may be one reader tip copied twice |
| **`X` key** | Press `X` | "keeps your ammunition supplies locked at the present level" | [Reported] — a December 2000 comment by the reviewer on ATPM's review of the **Mac** version; not confirmed on Windows |

  Codes found on cheat sites for **BeachHead 2002** and **Desert War** (for example unlimited ammo on `2`, level skip on `+`) belong to those games; they are not known to work in BeachHead 2000, even though the Gold Edition bundles all three.
- **Programmer's benchmark keys** — `F` (fps display), `.`/`>` (clock-rate dial), `L` (frame limiter on/off) — are documented in the shipped readme. They change display and frame pacing, not difficulty. [Reported — official readme]
- **The Level Editor.** The Gold Edition ships an official **Level Editor** (advertised on the Steam page) for building custom battles; the level files it works with are plain text (§4.5). Building yourself an easier level — more ammunition, lower aggression, artillery on — is a supported way to practise. Back up `beachhead\Level_nn` before overwriting any real level. [Verified — Steam page + the files in the install]
- **Editing the level files by hand** is the oldest "cheat" for this game and works in any text editor: raise the three numbers after `Ammo`, lower the four after `Aggression` (each must stay 1–9), set `Artillery` to 1, or shorten the `Delay` under the `C130` block so supply drops come sooner. [Verified — ATPM's 2000 review (Mac version) and Cyberly's reader tips, plus the files themselves]

### 9.2 Gameplay exploits and bugs

| Exploit | Details | Tag |
| --- | --- | --- |
| **Full transports are jackpots** | Loaded troop barges and APC barges are worth 100 points and 10 % of enemy strength each, versus 20 points/2 % empty — shoot transports before they unload | [Verified] — help Scoring page and the unit STATS pages agree |
| **Missiles against ground targets** | Fired at the ground, missiles fly straight and hit armour and troop clusters — useful on late levels with almost no cannon shells | [Reported] — help |
| **Cannon versus hovering helicopters** | A single slow cannon shot can bring down a hovering attack helicopter | [Reported] — help |
| **Pause is unrestricted** | `P` pauses at any moment, so you can stop to plan when a big wave appears | [Reported] — help |
| **Shoot a tank's back deck** | A cannon hit on a tank's rear deck or grille sets off a large fireball that can kill troops standing nearby | [Reported] — Cyberly reader tip |
| **Barges before they land** | Shell the boats before they reach the beach, then machine-gun the troops as they wade ashore; a direct missile hit on a loaded barge kills the soldiers in it | [Reported] — two Cyberly reader tips (different submitters); consistent with the help's scoring, which pays more for loaded transports (§4.3) |
| **Only two missiles at a time** | No more than two of your missiles can be in flight at once, so don't ripple-fire | [Reported] — ATPM reviewer (Mac version) |
| **Level 56 may not end** | On the Mac version, level 56 sometimes believed one enemy was still alive after all were destroyed, blocking levels 57–60 | [Reported] — ATPM review (Mac version); not confirmed on Windows |
| **After level 60** | There are only 60 distinct levels; finishing level 60 replays it | [Reported] — ATPM reviewer (Mac version) |

No duplication bugs are known. Some reader "hints" on cheat sites mention a handgun and shooting supply crates — things this game's help screens do not have — so those tips probably belong to a later BeachHead game.

### 9.3 Save and file tricks

- **Save from the FILE menu** — the front end offers save, load and continue *(help)*. Save after a hard level so a later failure doesn't send you back.
- **Back up the level folder** (`beachhead\Level_*`) before using the Level Editor on the real level files; Steam's *Verify integrity of game files* restores the originals if you forget.
- **Frame rate.** If the game stutters, lower the resolution (`1`–`3`) or toggle the frame limiter (`L`) *(readme)*.

For direct memory/save editing, see the [BeachHead 2000 trainer](../BeachHead2000Trainer/README.md).

---

## 10. Sources

- The game's own help and data screens, `scn\OVERVIEW.PCX`, `TIPS.PCX`, `WEAPONS.PCX`, `SCORING.PCX`, `HELPA/B/C/X/Y.PCX` and the unit STATS pages (`*DATA.PCX`) in the Steam install — read for this guide.
- `readme.txt` (updates as of 05/19/2000, with Ken Elhardt's programmer notes) in the Steam install.
- The level scripts `beachhead\Level_00`…`Level_60` — summarised for §5.2 with a script; the table is this guide's own summary of the files.
- Steam store page, *BeachHead Gold Edition*: <https://store.steampowered.com/app/2950610>.
- Wikipedia, *Beach Head 2000*: <https://en.wikipedia.org/wiki/Beach_Head_2000>.
- This repository: [`BeachHead2000Trainer/README.md`](../BeachHead2000Trainer/README.md) (windowed-mode recipe, level-file format) and `src/BeachHead2000Trainer/Game/GameFacts.cs`.
- The Level Editor's help screen, `scn_editor\BHeditorhelp.pcx` in the Steam install (TIME = level timer, Delay units, Lives/Revive, barge/vehicle limits) — read for the second pass.
- Gregory Tetrault, review of the Mac version and reader comments, *About This Particular Macintosh* 6.12 (Dec 2000; comments to 2006): <https://www.atpm.com/6.12/beach-head.shtml> (level-file editing, the `X` key comment, the level 56 bug, two-missile limit, 60 levels).
- Cyberly, *Beach Head 2000* cheats and reader tips: <https://www.cyberly.org/game-cheats/pc/beach-head-2000.html>.
- GameRevolution, *Beach Head 2000 PC cheats* ("Unlimited Ammo"): <https://www.gamerevolution.com/guides/29150-beach-head-2000-pc-cheats> (page refused automated access; the entry is known from the search listing only).

**Corrections to the trainer's reference tables (`GameFacts.cs`):** it lists right mouse = cannon and Space = missiles; the game's own help says **Space toggles weapons and `M` fires missiles**. It also describes the C-130 as an enemy "bonus target"; the game's data sheet says it is a **friendly supply aircraft worth −100 points**.

**Confidence legend:** [Verified] = two independent sources or this repository's own file/binary evidence; [Reported] = one source. Reports about the **Mac** version (ATPM) are marked as such; the Mac and Windows games share the level files but were not shown to share every behaviour.
