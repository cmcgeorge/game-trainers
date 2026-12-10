# Red Baron — Clue Book & Strategy Guide

*Dynamix / Sierra On-Line, 1990 (Mission Builder upgrade 1992) · Covers: IBM PC DOS release, `Red Baron ver. 1.0` with the 1992 Mission Builder files (`RB.EXE`, `PS.EXE`, `RBMB.EXE`), under DOSBox / DOSBox-X*

> **Spoiler levels.** Sections 1–4 are spoiler-light. Section 5 (the campaign and mission guide) describes the historic and custom missions in full.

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

**Where facts come from.** *(manual)* = the Red Baron *Control Documentation* manual; *(READ.ME)* = the release notes shipped with the game (19 Dec 1990); *(TIPS.DOC)* = the 1992 Mission Builder tips file; *(data)* = read out of the game's own data files or executables for this guide or by this repository's reverse engineering.

---

## 1. The game at a glance

Red Baron is a First World War fighter simulator set on the Western Front from **December 1915 to the Armistice**. You fly for the **Royal Flying Corps** or the **German Air Service** in single missions or a full **career**, in which new aircraft arrive on their historical dates, you are promoted, decorated, transferred and occasionally challenged by famous aces — until you are killed, grounded, or survive to the end of the war *(manual)*.

- **Kind of game:** flight simulation with a career/role-play layer. Single missions are practice; the career is the game.
- **Win condition:** survive the war. Your final standing ranges from *"just another anonymous pilot … a crop duster"* to *"ACE OF ACES! You finish the war as [side]'s top ace"* *(data — the shell's end-of-war texts)*. Beating the historical top scores (Fonck's 75 for the Allies, Richthofen's 80 for Germany) is the ultimate goal *(manual)*.
- **Program structure:** `BARON` starts a front end (`PS.EXE`: menus, career, briefings) that hands each sortie to the simulator (`RB.EXE`) and takes the result back afterwards. The 1992 upgrade adds the **Mission Builder** (`RBMB.EXE`).
- **Copy protection:** none in this release *(the DOSBox compatibility wiki also notes the game has no copy protection)*.

### Version notes

- This build's roster holds **10 careers** *(data: `ROSTER.DAT` header)*; the manual says 15 — the manual describes an earlier or different build.
- The manual says promotion follows score; the **release notes correct this: promotions are based on total victories, not score** *(READ.ME)*.
- This build has **22 flyable fighters** *(data: `FIGHTER.DAT`)*. The **Mission Builder added five of them** — the **Halberstadt D.II, Fokker D.VIII, Siemens-Schuckert D.III, Nieuport 11 and Nieuport 28**, the five aircraft its manual introduces as new — along with new aces for *Dogfight a Famous Ace*, the option to **delete a pilot** from the roster, **Restart Mission** at the end of a sortie, rudder-pedal / second-joystick support (`Alt-J`), `+`/`-` throttle on the main keyboard, and new `.TAP` tapes alongside the old `.VCR` ones *(Mission Builder manual)*. The upgrade also ships revised model files for the Fokker D.VII *(data: file dates)*.
- **Mid-Air Collisions** and **Combat Level** were added to the Realism Panel after the manual was printed *(READ.ME)*.

### Running it today (DOSBox)

Red Baron is sensitive to emulated CPU speed and times the joystick port itself. This configuration was verified to work by this repository's reverse engineering:

```ini
[cpu]
core=normal
cputype=386
cycles=fixed 12000      ; NOT max or auto

[joystick]
joysticktype=2axis      ; not auto
timed=false
```

Why: with `cycles=max` the game's joystick calibration runs out of tries and decides there is no stick, and the simulation runs far too fast. If the stick still isn't seen, plug the controller in **before** starting DOSBox and make sure Windows has it on joystick slot 0 (a pad that has been unplugged and replugged can end up on slot 1). Also turn the **mouse on** under Other Options → Preferences — the shipped preferences have it off, which makes the menu pointer look frozen *(data; this repo's live testing)*.

---

## 2. Getting started

### Main menu

| Option | What it is |
| --- | --- |
| **Dogfight a Famous Ace** | One-on-one against a historical ace (§7.2). Quickest way into the air. |
| **Fly Single Mission** | Choose a mission type, aircraft, sector and date. Practice, and the source of the Best Missions list. |
| **Career Menu** | Start a career, continue one, or view the Top Aces list. |
| **View Airplanes** | The fighters, their dates and the aces who flew them. |
| **Other Options** | Preferences (joystick, mouse, music, sound), credits, demo tapes. |
| **Mission Recorder** | Play back, edit and save `.VCR` tapes. |
| **Mission Builder** (1992) | Build custom missions; play them from Fly Single Mission. |

### Starting a career

Choose your alliance, type a name, then choose to start **early, middle or late in the war** *(manual)*. A new pilot is a junior officer who must follow his flight leader. Leave **Aircraft May Be Damaged** off at first if you are new — the manual recommends it for beginners, with the warning that your score will be very low.

### Your first hour

1. Fly **Dogfight a Famous Ace** against a low-scoring ace (for example Max Immelmann, 17 victories, or Lanoe Hawker, 9) with the **Novice** preset to learn the controls.
2. Watch the shipped manoeuvre tapes in the Mission Recorder (`IMMEL`, `SPLIT_S`, `LOOP`, `BAR_ROLL`, `RETOURN`, `SIDESLIP`, `SLIPTURN`, `HALFLOOP`, `DIVE`, `ZOOM`).
3. Fly a few **Patrol the Front** and **Balloon Busting** single missions, then start a career at **Intermediate**.

---

## 3. Controls

### Flight *(manual)*

| Key | Action |
| --- | --- |
| Keypad `8` / `2` | Nose down / nose up |
| Keypad `4` / `6` | Roll left / right |
| Keypad `7` `9` `1` `3` | Roll + pitch combinations |
| `<` / `>` | Left / right rudder |
| `1` … `9` | Throttle (1 = idle, 9 = full) |
| `+` / `-` | Throttle up / down |
| `Space` | Fire the guns |
| `U` | Clear a gun jam |
| `C` | Time compression on/off (switches itself off when you fire, approach enemies or get near the ground; the flight flies in formation automatically while it is on) |

The keypad can mimic a joystick, with `Space` as button 1 and `Enter` as button 2.

### Views *(manual)*

| Key | Cockpit | External |
| --- | --- | --- |
| `F1` | Forward | Front |
| `F2` | Back | Rear |
| `F3` | Left | Left side |
| `F4` | Right | Right side |
| `F5` | Up | Bottom |
| `F6` | Down | Top |
| `F7` | Chase plane | Chase plane |
| `Return` | Toggle cockpit / external | |
| `Ctrl-F1`…`F10` | Save the current external view | |
| `Alt-F1`…`F10` | Recall a saved view | |

### Simulation

| Key | Action | Source |
| --- | --- | --- |
| `Alt-R` | Realism Panel (`Esc` to exit, *Restore* to cancel) | manual |
| `F10` | Preferences | manual |
| `Alt-J` | Joystick and rudder pedals on/off (`JOYSTICK AND RUDDER PEDALS ENABLED/DISABLED`) | confirmed in play by this repo |
| `Alt-P` | Pause (`SIMULATION PAUSED`) | earlier repo guide; the message exists in `RB.EXE`, key not re-checked |
| `Alt-M` / `Alt-S` | Mouse / sound on/off | earlier repo guide; the messages (`MOUSE ENABLED/DISABLED`, `SOUND ENABLED/DISABLED`) sit in `RB.EXE` right beside the confirmed `Alt-J` message, but the keys are not re-checked. Neither the original manual nor the Mission Builder manual lists `Alt-P`/`M`/`S`; both put **Sound ON/OFF** and **Mouse ON/OFF** in the `F10` Preferences panel, which certainly works |
| `Alt-Q` / `Ctrl-Esc` | Quit to DOS (in the Mission Builder) | Mission Builder manual |
| `Esc` | End-of-mission menu: Continue Flying / Return to Base / Abort / Restart Mission (what is offered depends on the situation — e.g. not in the midst of combat) | earlier repo guide; menu texts in `RB.EXE` |

### Flight-leader orders *(manual)*

| Key | Order |
| --- | --- |
| `A` | Attack (whole flight) |
| `M` | Minor wing attack |
| `D` | Drop below (minor wing drops about 500 ft; ignored at low altitude) |
| `J` | Join (minor wing rejoins) |
| `W` | Warn the flight of enemies — **false warnings make the flight ignore you for the rest of the mission** |

With three aircraft, the third is the minor wing; with four, the third and fourth. Formations: solo, line abreast, line astern, vee, box, echelon, diamond.

### Joystick

Button 1 fires. The game uses its own game-port timing with a small dead zone; a joystick that seems dead is almost always the DOSBox `cycles` problem in §1.

---

## 4. How the game works

### 4.1 The Realism Panel

Thirteen settings, available before a mission or with `Alt-R` in flight. Presets **Novice / Intermediate / Expert** set them all at once *(manual; data — the panel was decoded from `MREAL.PRF` / `CREAL.PRF`)*.

| Setting | On means… | Off means… |
| --- | --- | --- |
| Realistic instruments | Period gauges | Simplified gauges |
| Sun blind spot | Looking into the sun washes out the view | No sun glare |
| Realistic weather | Wind and cloud affect flight | Calm |
| Gun jams allowed | Long bursts can jam | Guns never jam |
| Blackouts allowed | Hard pulls grey/black out the screen | No blackouts |
| Carburettor freezes | Engine can cut at altitude | Never |
| Limited ammunition | Finite rounds | **Unlimited** |
| Limited fuel | About 2½ hours' fuel | **Unlimited** |
| Real navigation | No sector coordinates shown | Coordinates on screen |
| Aircraft may be damaged | Hits and crashes hurt you | **Invulnerable** (manual) |
| Combat level | Easy / Standard / Hard (see below) | — |
| Mid-air collisions | Flying into an aircraft is fatal | You fly through aircraft, balloons and Zeppelins |
| Flight model | Novice / Intermediate / Expert | — |

**Combat level** *(READ.ME)*: on **Easy** flak never hits you, enemies are bigger targets and your aircraft absorbs more hits. **Standard** is in between. **Hard** is the most realistic: the enemy's target area is just engine and pilot, and flak does heavy, possibly fatal damage.

**Flight model** *(manual)*: **Novice** — bank and the aircraft turns, the nose doesn't drop. **Intermediate** — you must hold back-pressure (and some rudder) to turn; landing is harder. **Expert** — spins are possible, aircraft quirks (the Camel's rotary torque) are modelled, and **wings can break** in a hard high-speed pull.

**Locked settings** *(READ.ME)*: some settings cannot be switched off in certain situations — e.g. with *Aircraft May Be Damaged* on and your aircraft fatally shot up, you can't turn it off; the box shows solid.

### 4.2 Scoring

*(manual)*

- Points for completing the mission, for enemy aircraft, balloons and **Zeppelins (worth a lot)**.
- Points lost for members of your flight shot down.
- **Bonus for landing at your own aerodrome** after the mission.
- The total is **multiplied by the score factor**, shown under *Overall Difficulty* on the Realism Panel; more realistic settings raise it.
- **30-second grace period:** realism changes count toward the score factor only if made within the first 30 seconds of the simulation; later changes appear in lightened text and have no bearing on it. The manual's wording covers both directions — "Any changes to the REALISM settings must be made before this period is up in order for the changes to be reflected in the score factor" — though its next sentence speaks only of settings "turned on" late (§9.2). A contemporary review describes the factor as running **up to 100** and the window as the time during which the panel "can be selected"; the manual's account (late changes allowed but greyed and ignored) is the more specific one.

In single missions the score decides your place on the **Best Missions** list. Shooting down a friendly aircraft sends you to a **Board of Inquiry**: in a career the first visit is a mild reprimand, the second a strong one, and the third strips your wings and grounds you permanently *(manual; data — the grounding text)*.

### 4.3 The career

- **Ranks** *(manual; data)*: British — Second Lieutenant → First Lieutenant → Captain; German — Leutnant → Oberleutnant → Rittmeister (or Hauptmann). The shell also contains *Major*; whether a career can reach it was not established.
- **Promotion is by total victories, not score** *(READ.ME — overrides the manual)*.
- **First Lieutenant / Oberleutnant:** you become a flight leader (you and one other aircraft — the shell refuses more: *"You cannot lead more than 1 other plane"*).
- **Captain / Rittmeister:** flights of up to four aircraft and a **personal aircraft** you may paint (wings and fuselage). You must keep an aircraft at least **three months** before requesting another. When a new type arrives, a Captain is offered the chance to exchange *(manual; data)*.
- **Transfers:** request one from the Aerodrome menu (a minimum rank applies) or accept an invitation (temporary or indefinite). After a transfer you must stay **at least four months** *(manual; data)*. Elite units include No. 56 Squadron, the Black Flight, the 94th Aero Squadron, the Storks and Jasta 11 / JG 1.
- **Medals:** the top Allied award is the **Victoria Cross**; for Germany the **Pour le Mérite** ("Blue Max"). The **Red Eagle Order** is the hardest — historically awarded only to Richthofen *(manual)*.
- **Crashes:** you may walk away, be hospitalised, or be killed. Landing or crashing in enemy territory can make you a **prisoner of war**. Hospital or prison can cost **up to six months** *(manual)*.
- **Challenges:** a successful pilot may be challenged by a famous ace to meet at a given place, time and altitude; you may accept or ignore it *(manual)*.
- **End of career:** killed in action, grounded, or surviving to 10 November 1918 *(manual)*.

### 4.4 Gunnery

- Close to **about 30 yards** before opening fire, and fire **short, aimed bursts** — long bursts waste ammunition and jam the guns *(manual)*.
- **Ammunition choice:** **regular** is more accurate and jams less — use it against aircraft; **incendiary** is for balloons and Zeppelins *(manual)*.
- The best shot is from **directly behind** (no deflection); the worst is from the side. For a deflection shot, put the crosshair well ahead of the target's nose and walk the tracers *(manual)*.

### 4.5 Attacking particular targets *(manual)*

| Target | Where to attack from |
| --- | --- |
| Single-seat scout | From behind, ideally out of the sun and from above |
| Two-seater (B.E.2c, Aviatik C.I — gunner in front) | The gunner fires only rearward over the pilot; there is no forward gun |
| Two-seater (R.E.8, Bristol Fighter, D.H.4, Roland C.II, Rumpler C.IV, Junkers J.I) | **Behind and below** — the tail and fuselage block the rear gunner |
| F.E.2b | Large blind area **directly behind** |
| Gotha G.IV / Handley Page | A "tunnel gun" covers the usual blind spot below and behind — no easy angle |
| **Zeppelin** | **Directly behind**: the gondola and top gunners cover everything except directly behind and directly to the side |
| Observation balloon | Approach high above the flak, dive steeply, fire at close range, pull up and away at speed |

---

## 5. Campaign & mission guide

### 5.1 Single-mission types *(manual; data)*

| Mission | Objective | Notes |
| --- | --- | --- |
| **Fly a Historic Mission** | Recreate a famous fight (§5.2) | Most can be flown from either side |
| **Dogfight a Famous Ace** | Duel one ace | Aces bring their reputations; see §7.2 |
| **Dogfight a Squadron** | Straight fight | Pick off stragglers |
| **Patrol the Front** | Fly the patrol, engage what you meet | Bring the flight home |
| **Escort a Bombing Raid** | Keep the bombers alive | Set friendly path points to end over friendly ground |
| **Stop a Bombing Raid** | Intercept before the target | Get altitude first |
| **Hunt a Zeppelin** | Destroy an airship | Incendiary; attack from directly behind |
| **Escort Recon** | Protect the reconnaissance aircraft | Their survival counts |
| **Balloon Defense** | Protect your balloons | Stay above the balloon line |
| **Balloon Busting** | Destroy enemy balloons | One fast diving pass with incendiary |

### 5.2 The eight historic missions *(data — `HISTORIC.DAT`)*

| Mission | Situation | Sides |
| --- | --- | --- |
| **Hawker Meets His Match** | Hawker and a companion engage five Albatros D.IIs; Hawker picks Richthofen's machine and a long turning duel follows | Richthofen (Hawker starts above you) or Hawker (Richthofen below) |
| **Lt. Roth Goes Balloon Hunting** | Roth (Jasta 16, Albatros D.Va) finds six British balloons north of Ypres | Roth (start near three balloons, then work south) or a Camel squadron within sight of Roth |
| **Voss Meets McCudden** | McCudden's flight pounces on a lone German fighter under flak | Voss (escaping below McCudden toward German lines) or McCudden |
| **The Master Meets His End** | Richthofen's last fight: 209 Squadron's Roy Brown follows Richthofen, who is chasing a rookie Camel | Richthofen (overtaking the Camel) or Brown (closing on Richthofen) |
| **Udet Defends A Drachen** | S.E.5s close on German observation balloons as Udet's flight arrives | Udet or the Allied commander |
| **Immelmann's First Victory** | A British raid on Douai; Immelmann finds two bombers at 10,000 ft | Immelmann only (starts above the British) |
| **Frank Luke, Balloon-Buster** | Luke, grounded for going AWOL, takes a Spad after three balloons near the Meuse | Luke (above the balloons) or the German defending squadron |
| **Richthofen Cheats Fate** | Jasta 11 jumps 20 Squadron's F.E.2s; Naval 10's Triplanes arrive to help | Richthofen (above the F.E.2s) or the Triplane commander |

**Tips:** In *Hawker* as Hawker you start below a better aircraft — don't try to out-turn Richthofen; keep the fight level and patient. As Richthofen in *The Master Meets His End*, finish the Camel quickly and break off before Brown settles behind you. As Luke or Roth, take incendiary, make one pass per balloon and stay fast.

### 5.3 Custom missions shipped with the Mission Builder *(data — `CUSTOM\*.CUS`)*

| File | Mission | You fly |
| --- | --- | --- |
| `BARON78` | The Baron's 78th Kill (7 Apr 1918) | Ronald Adam's Camel against the Flying Circus |
| `BISHOP` | Bishop gets a VC (2 Jun 1917) | Bishop's dawn raid on Jasta 5 at Cambrai; return to Vert Galant |
| `CARNAGE` | Carnage Over Dunkirk | Destroy Allied balloons so a Zeppelin can reach Dunkirk; Frank Luke's squadron patrols |
| `DECPASC` | Decision at Passchendaele (20 Nov 1917) | Guy Knocker's Camel; a two-seater below and a Jasta of Albatros D.Vs arriving |
| `ESCAPE` | Escape | Chase an Albatros diving on your fleeing recon aircraft; they head for Bertincourt |
| `FONCK6` | Fonck's six kills (26 Sep 1918) | Spad XIII alongside Fonck against eight Fokkers |
| `KURTSMIS` | Kurt Wintgens' Mistake (25 Sep 1916) | Halberstadt D.II protecting a two-seater |
| `LITLBGDY` | Little's Big Day | Little's Sopwith Triplane against eight Albatros D.IIIs |
| `NIGHTGOT` | Night of the Giants (30 Sep 1917) | A Camel against Gothas raiding London |
| `VOSSLAST` | Voss's last flight (23 Sep 1917) | Voss alone: fly to the battery at G5 and back to St. Marguerite |

### 5.4 Career walkthrough

**Opening (late 1915 – mid 1916).** Early aircraft are fragile and under-powered. Fly as wingman, keep formation, and concentrate on bringing your aircraft home: the landing bonus and survival matter more than kills. Germans have the edge in the "Fokker Scourge" months; British pilots should avoid low fights over German lines.

**Building up (1916–1917).** Each victory counts toward promotion. Once you are a **First Lieutenant / Oberleutnant** you lead a pair — use `A` and `M` sparingly and never false-warn (`W`). Take the backup habit seriously (§9.3). Watch for the 1917 swings: the Albatros D.III (German) and then the S.E.5a and Camel (British) — take the new type when offered.

**Ace (1917–1918).** At **Captain / Rittmeister** you lead four and get a personal aircraft; request transfers to elite units when allowed and accept good invitations. Accept ace challenges only when your aircraft is the equal of his. Note the four-month and three-month lock-outs on transfers and aircraft changes.

**The finish.** The war ends on 10 November 1918. Victories decide your final standing; dying in October throws everything away, so fly more conservatively as the end approaches.

---

## 6. Maps

The game's sector map covers the Western Front; Mission Builder offers five "worlds": **London, Dunkirk, Verdun, Somme and Paris** *(TIPS.DOC)*. No map has been extracted from the game's data for this guide, so none is reproduced. Use the in-game Map of the Front (Aerodrome menu), which highlights each aerodrome and lists its squadrons and aces *(manual)*. With **Real Navigation** off, the sim shows your sector coordinates on screen.

---

## 7. Reference

### 7.1 Flyable fighters *(data — `FIGHTER.DAT`; month/year of service entry)*

The month field in `FIGHTER.DAT` is zero-based; read that way it matches the manual and history (e.g. Albatros D.III "first arrived at the Front in February and March 1917", Sopwith Snipe September 1918, Fokker D.VIII August 1918).

| Allied | In service | Max speed *(manual)* | Armament *(manual)* |
| --- | --- | --- | --- |
| Morane Bullet (monoplane) | Nov 1915 | — | — |
| Airco D.H.2 (pusher) | Feb 1916 | 93 mph | 1 Lewis |
| Nieuport 11 *(MB)* | Jun 1915 | 97 mph | 1 Lewis |
| Nieuport 17 | Apr 1916 | — | — |
| Sopwith Pup | Apr 1916 | 99 mph | 1 Vickers |
| Spad 7 | Jul 1916 | — | — |
| Sopwith Triplane | Jan 1917 | 113 mph | 1 Vickers |
| S.E.5a | May 1917 | 138 mph | 1 Vickers + 1 Lewis |
| Sopwith Camel | Jun 1917 | 115 mph | 2 Vickers |
| Spad 13 | Sep 1917 | — | — |
| Nieuport 28 *(MB)* | Jan 1918 | 122 mph | 1 Vickers |
| Sopwith Snipe | Sep 1918 | 121 mph | 2 Vickers |

| German | In service | Max speed *(manual)* | Armament *(manual)* |
| --- | --- | --- | --- |
| Fokker Eindecker (monoplane) | Nov 1915 | 88 mph | 1 Spandau |
| Halberstadt D.II *(MB)* | May 1916 | 90 mph | 1 Spandau |
| Albatros D.II | Sep 1916 | 109 mph | 2 Spandau |
| Albatros D.III | Feb 1917 | 109 mph | 2 Spandau |
| Albatros D.Va | Jun 1917 | 116 mph | 2 Spandau |
| Pfalz D.III | Jul 1917 | 102 mph | 2 Spandau |
| Fokker Dr.I (triplane) | Aug 1917 | 103 mph | 2 Spandau |
| Fokker D.VII | May 1918 | 114 mph | 2 Spandau |
| Siemens-Schuckert D.III *(MB)* | Jul 1918 | 113 mph | 2 Spandau |
| Fokker D.VIII *(MB)* | Aug 1918 | 127 mph | 2 Spandau |

*(MB)* = added by the Mission Builder upgrade; their speeds and guns are from the Mission Builder manual's specification pages, which also call the Siemens-Schuckert the **D.III** (the game's data file names it only "Siemens Schuckert"). "—" = not legible in the manual copy consulted. Handling notes from the manual: the Camel's rotary torque pulls it hard to the right and makes left turns tricky; the D.VII had unrivalled high-altitude performance; the Dr.I out-turns and out-climbs Allied aircraft but is slow and structurally weak in dives; the Fokker Dr.I, with no vertical stabiliser, can slip-turn (hard rudder, no bank) to reverse direction in about half the usual time.

### 7.2 Famous aces *(data — `ACE.DAT`; victories as the game records them)*

| German ace | Victories | Allied ace | Victories |
| --- | ---: | --- | ---: |
| Manfred von Richthofen | 80 | Rene Fonck | 75 |
| Ernst Udet | 62 | Edward Mannock | 73 |
| Erich Loewenhardt | 53 | William Bishop | 72 |
| Werner Voss | 48 | Raymond Collishaw | 60 |
| Rudolf Berthold | 44 | James McCudden | 57 |
| Oswald Boelcke | 40 | Georges Guynemer | 54 |
| Lothar von Richthofen | 40 | Donald MacLaren | 54 |
| Eduard Ritter von Schleich ("the Black Knight") | 35 | William Barker | 52 |
| Karl Degelow | 30 | Charles Nungesser | 45 |
| Hermann Goering | 22 | Albert Ball | 44 |
| Max Immelmann | 17 | Roderic Dallas | 32 |
| | | Edward Rickenbacker | 26 |
| | | Frank Luke | 21 |
| | | Lanoe Hawker | 9 |

The game's own biographies characterise them: Richthofen a patient tactician; Udet a superb marksman; Voss "very aerobatic" and a loner; Lothar von Richthofen a reckless hot-head who would charge into a formation alone.

### 7.3 Squadrons *(data — `ELITE.DAT`)*

Elite units named in the data: No. 24 Squadron, No. 56 Squadron, No. 74 Squadron, The Black Flight, The Storks, 94th Aero Squadron, Fl. Abt. No. 203, Jasta 2, Jasta 11, JG 1.

### 7.4 Medal thresholds — unconfirmed

One web source lists German medal thresholds by total victories (Iron Cross 2nd Class 3, Iron Cross 1st Class 8, Royal Hohenzollern House Order 22, Pour le Mérite 26, Red Eagle Order 70, Pour le Mérite with Oak Leaves 80). **[Reported]** — single source, and the same page mixes in tips that clearly belong to a different *Red Baron* game, so treat these as unconfirmed.

---

## 8. Tips & strategy

1. **Arrive above the fight.** Climb on the way out (time compression makes the climb cost no real time). Altitude is stored speed.
2. **Use the sun.** Attack with the sun behind you; look for the "Hun in the sun" yourself *(manual)*.
3. **Commit to an attack, then break toward an attacker.** If someone dives on you, turn **toward** him — he can't follow you through the turn; turning away hands him your tail. Don't dive straight away unless your aircraft is sturdier *(manual: Boelcke's Dicta)*.
4. **Know your line of retreat.** Wind tends to favour German pilots, making it harder for the Allies to get home from German territory *(manual)*. Break off with fuel and height to spare.
5. **Short bursts, close range, from behind.** About 30 yards *(manual)*.
6. **Match ammo to the mission:** incendiary only for balloons and Zeppelins.
7. **Land at your aerodrome.** It is a scoring bonus and in a career it keeps you out of hospital and prison camps.
8. **Fly for the career.** A long, modest career beats a spectacular short one; victories, not score, earn promotion.
9. **Respect rotary torque.** Camel and Triplane pilots break the way the engine wants to go.
10. **Clouds** can lose a pursuer — and hide enemies *(manual)*.

**Common mistakes:** flying a career with *Aircraft May Be Damaged* off and wondering why the score is tiny; diving hard then pulling hard on Expert (wings off); false-warning your flight; following an enemy deep across the lines low on fuel; forgetting the 30-second grace period when changing realism.

---

## 9. Cheats & exploits (no trainer needed)

### 9.1 Built-in cheat codes, debug modes and launch switches

**No cheat codes, hidden keys or command-line switches are known for this version.** The manual and release notes document none; searching the web found only (a) a joke about turning up the monitor's brightness and (b) a "cheats" page whose file-editing tips clearly belong to a different *Red Baron* game. This guide's string search of `PS.EXE` and `RB.EXE` found no debug menu.

What the game does offer, legitimately, is the **Realism Panel**, which can switch whole systems off:

| Setting (off) | Effect | Tag |
| --- | --- | --- |
| Aircraft May Be Damaged | Your aircraft is invulnerable | [Verified] — manual; this repo's reverse engineering |
| Limited Ammunition | Unlimited rounds | [Verified] — manual; repo RE |
| Limited Fuel | Unlimited fuel | [Verified] — manual; repo RE |
| Gun Jams Allowed | Guns never jam | [Verified] — manual; repo RE |
| Real Navigation | Sector coordinates displayed | [Verified] — manual; repo RE |
| Combat Level = Easy | Flak never hits you; bigger enemy targets; you absorb more hits | [Reported] — READ.ME (the setting's position in the panel was confirmed by this repo) |
| Mid-Air Collisions off | You fly straight through other aircraft, balloons and Zeppelins | [Reported] — READ.ME |

The cost is a lower score factor (and therefore slower career scoring), and the manual warns that flying invulnerable gives a "very low" score.

### 9.2 Gameplay exploits and bugs

| Exploit | Details | Tag |
| --- | --- | --- |
| **Zeppelin's blind spot** | Its guns cover everything except **directly behind** (and directly to the side). Sit behind it with incendiary. A 2023 play-through found Zeppelins "very easy to defeat solo" this way | [Verified] — manual + independent play report |
| **Two-seater blind spot** | Most two-seaters can't hit you **behind and below**; the B.E.2c/Aviatik types have no forward gun at all | [Reported] — manual |
| **Realism grace period** | The manual says realism changes count toward the score factor only within the first **30 seconds** of a sortie. Changes made later are shown in lightened text and "have no bearing on the score factor". Note the READ.ME's lock: once you are fatally hit you can no longer switch *Aircraft May Be Damaged* off. Read literally, the CD-era manual's rule ("Any changes … must be made before this period is up in order for the changes to be reflected in the score factor") means switching realism **off** after 30 seconds would keep the higher factor — but no source says so outright and no one was found who tested it | [Reported] — manual; READ.ME |
| **Time compression as a free climb** | Compression (`C`) runs the dull transit at high speed and keeps the flight in formation; it switches itself off near enemies | [Verified] — manual + play report |
| **False warnings backfire** | `W` with no enemy present makes your flight ignore you for the rest of the mission | [Reported] — manual |
| **Mission Recorder re-entry** | A recorded tape can be re-entered at any point and flown again from there, changing the outcome; saved tapes can be edited and re-saved | [Verified] — manual + 1990s Usenet review |

No duplication or scoring bugs are known.

### 9.3 Save and file tricks

- **Backup Career** (Aerodrome menu) saves a copy of your pilot under another name. If he dies or the Board of Inquiry grounds him, restore the copy from *Continue a Career* and **refly the mission until you are satisfied** — the manual explicitly suggests this. Each backup uses a roster slot (10 in this build). [Verified — manual + Usenet review]
- **Copy the career files.** The roster is `ROSTER.DAT`, and the career realism settings are `CREAL.PRF` (single missions use `MREAL.PRF`). Copying the game folder's `ROSTER.DAT` aside (with the game closed) is an off-game backup of every career. [Verified — this repo's analysis of the files]
- **Make your own demo reel.** Any tape in `TAPES\` whose name starts with `DEMO` is played by Other Options → Watch Demo *(READ.ME)*. Mission Builder tapes do not play in the original VCR *(TIPS.DOC)*.
- **Mission Builder memory.** If a custom mission won't fit, switch worlds: from most free near-memory to least, **London, Dunkirk, Verdun, Somme, Paris**. Non-player aircraft cannot land (they circle while you do). Put a friendly unit's last path point over friendly ground (or it counts as "in jeopardy" and costs score), and put the player's last path point on a friendly aerodrome to make it the home base with a landing bonus and guiding flares. Overcast cloud is always at 15,000 ft; at most 200 custom missions are listed *(TIPS.DOC)*.
- **DOSBox speed.** Use `cycles=fixed 12000` (§1); an unbounded `cycles` makes the sim unplayably fast and hides the joystick.
- **Slow the war down legitimately.** The `F10` Preferences panel has a **Time Scale** slider: towards **LOW** the action is "slower & easier to control", towards HIGH faster (meant for slow PCs). It is a preference, not a Realism setting, so the manual does not tie it to the score factor. [Reported — manual]
- **Restart Mission.** With the Mission Builder installed, a sortie you are unhappy with can be restarted from the end-of-mission choices; the restart wipes the previous result. [Reported — Mission Builder manual]

For direct memory/save editing, see the [Red Baron trainer](../RedBaronTrainer/README.md).

---

## 10. Sources

- *Red Baron Control Documentation* (manual), Dynamix/Sierra — scan at MOCAGH: <https://www.mocagh.org/sierra/redbaron-manual.pdf> (controls, realism panel, scoring, career, aircraft specifications, tactics).
- *Red Baron Mission Builder* manual (with the base game's manual text), from the French *Joystick* magazine's 1997 Red Baron CD — discmaster: <https://discmaster.textfiles.com/file/22625/Joystick.Hors%20serie%20sept%2097.Red%20Baron.iso/redbaron/manual.mvb/manual.pdf> (the five new aircraft and their specifications, new features, `Alt-Q`/`Ctrl-Esc`, the score-factor grace period wording).
- Amiga manual text (partial) on textfiles/discmaster: <https://discmaster.textfiles.com/view/942/LSD%20Docs.iso/FILEZ/lsd25.dms/lsd25.adf/RedBaron.doc.pp/RedBaron.doc>.
- The game's own `READ.ME` (release notes, 19 Dec 1990) and `TIPS.DOC` (Mission Builder, 1992); data files `FIGHTER.DAT`, `ACE.DAT`, `HISTORIC.DAT`, `ELITE.DAT`, `CUSTOM\*.CUS`; strings in `PS.EXE` / `RB.EXE` — read for this guide.
- This repository: [`RedBaronTrainer/docs/RedBaron-Reverse-Engineering.md`](../RedBaronTrainer/docs/RedBaron-Reverse-Engineering.md) (program structure, Realism Panel decoding, joystick and DOSBox findings), [`RedBaronTrainer/README.md`](../RedBaronTrainer/README.md), and the earlier [`RedBaron-Strategy-Guide.md`](../RedBaronTrainer/docs/RedBaron-Strategy-Guide.md).
- Anonymous review, *RED BARON* (textfiles.com game reviews; score factor up to 100, the 30-second panel window): <http://www.textfiles.com/games/REVIEWS/redbaron.rev>.
- Mark D. Manes, Amiga review (comp.sys.amiga.reviews): <https://www.math.uh.edu/~barrett/data/all/RedBaron> (backup pilot, mission re-entry).
- *Almost a Famine* blog, "Red Baron (1990)", Aug 2023: <https://almostafamine.blogspot.com/2023/08/red-baron-1990.html> (Zeppelin rear attack, time-compression quirks).
- Cyberly cheat page (medal list, low reliability): <https://www.cyberly.org/game-cheats/pc/red-baron-1.html>.
- Wikipedia, *Red Baron (1990 video game)*: <https://en.wikipedia.org/wiki/Red_Baron_(1990_video_game)>; DOSBox wiki compatibility entry: <https://www.dosbox.com/wiki/GAMES:Red_Baron>.

**Corrections to the earlier per-trainer guide:** it gave aircraft service months one month early (the `FIGHTER.DAT` month field is zero-based — e.g. the Camel is June 1917, not May); listed only the 11 German aces (the data has 25, including 14 Allied); advised firing from 50–100 yards (the manual says about 30); placed the Zeppelin's blind spots "above and below the nose" (the manual says directly behind); and gave a career roster of unstated size (10 in this build, 15 in the manual).

**Second-pass corrections to this guide:** the first version called the Mission Builder's German late-war fighter the Siemens-Schuckert **D.IV** and listed the five Mission Builder aircraft only as "probable"; the Mission Builder manual names the five and calls the Siemens-Schuckert a **D.III**.

**Confidence legend:** [Verified] = two independent sources or this repository's own binary/live evidence; [Reported] = one source; "unconfirmed" = not established.
