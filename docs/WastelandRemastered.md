# Wasteland Remastered — Clue Book & Strategy Guide

*inXile Entertainment / Krome Studios, published by inXile Entertainment, 2020 · Covers: the Steam release (app 875800; Unity 64-bit build, patched through v1.18 and the September 2020 macro update) — the build the [Wasteland Remastered trainer](../WastelandRemasteredTrainer/README.md) targets. Windows; also released for macOS, Linux and Xbox One.*

> **Spoiler levels.** Sections 1–4 are spoiler-light. Section 5 (Walkthrough) and the maps are full spoilers.

This is the same game as the 1988 original — same maps, quests, puzzles, passwords and rules — rebuilt with new graphics and sound and a set of quality-of-life changes. This guide covers what is **different** in the remaster and how to play it; for the full area-by-area solution it links to the [Wasteland (DOS) guide](Wasteland.md), which applies to both.

## Contents

- [1. The game at a glance](#1-the-game-at-a-glance)
- [2. Getting started](#2-getting-started)
- [3. Controls](#3-controls)
- [4. How the game works](#4-how-the-game-works)
- [5. Walkthrough](#5-walkthrough)
- [6. Maps](#6-maps)
- [7. Reference](#7-reference)
- [8. Tips & strategy](#8-tips--strategy)
- [9. Cheats & exploits (no trainer needed)](#9-cheats--exploits-no-trainer-needed)
- [10. Sources](#10-sources)

---

## 1. The game at a glance

**Premise and win condition** are unchanged: in 2087 your squad of Desert Rangers investigates disturbances west of Ranger Center, uncovers a robot army built by the pre-war AI at **Base Cochise**, and destroys the base. See [Wasteland §1](Wasteland.md#1-the-game-at-a-glance).

**What kind of game it is.** A turn-based, skill-driven party RPG with a persistent world. The remaster keeps the original's text-heavy, menu-driven design — the commands, the combat rounds, the skill checks — but presents it in 3D with a modern interface.

### What the remaster changes

| Area | Original (DOS) | Remaster |
|---|---|---|
| Graphics | 16-colour 2D tiles and still pictures | 3D models and environments; new character portraits |
| Sound | Minimal | Expanded score (from the 2013 *Original Classic* soundtrack); voiced lines |
| Paragraph book | Separate printed book; "Read paragraph 26" | Built in: the story scenes are shown on screen, **illustrated and fully voiced** (English), and logged in the journal. No printed book needed. |
| Journal | None — keep your own notes | **Journal** with tabs for **Missions**, **Passwords**, **Paragraphs**, **Maps** of visited areas, and **Encounters** |
| Healing | Wait (hold Esc) or walk the desert | New **Camp** command: wait in place until the most-injured Ranger is healed (you can still be attacked; diseases and other conditions block healing) |
| Saving | Save command; the game also writes state on every map change | Save slots, an **AutoSave** and **QuickSave** (F5) slot, save/load from the Pause menu |
| Controls | Keyboard (IJKL/arrows) and basic mouse | Keyboard (WASD or optional ESDF), full mouse, **game controller** |
| Macros | `Ctrl`+F1–F10 | Not available at launch; **added in the September 2020 update** (`Ctrl`+F1–F12; see §3) |
| Inventory | Manual reorder only | Sort by level / alphabetical / equipped, **Trade** several items at once (v1.18) |
| Stats | — | A statistics screen (steps, kills, damage dealt and received, cash earned and spent, infirmary uses, Rangers killed…) |
| Ending | Base explodes; Ranger Center congratulates you | Adds an **epilogue** describing what became of each settlement and faction, based on your choices |
| Character creation | `Space` to re-roll; the manual allows keeping a few points unspent | **Roll Again** button; v1.06 added explicit support for finishing creation **without spending all your skill points** |
| Languages | English | English (voice + text); French, German, Spanish, Italian, Polish, Russian (text) |
| Bugs | Assorted | Many long-standing bugs fixed; at least one spot where the original could trap your party now moves you out automatically ("In the original release, you'd now be stuck!") |

**What did *not* change.** The map layouts, quest structure, NPC dialogue, passwords, skill list and combat rules are the original's — the remaster's data carries the 1988 message set intact, and its built-in manual is the original manual lightly edited. A walkthrough for the original works for the remaster.

### Versions and patches

| Version | Date | Highlights |
|---|---|---|
| 1.0 | 25 Feb 2020 | Release |
| 1.01 | 27 Feb 2020 | Roster/party display fixes, crash on burying a character |
| 1.06 (beta) / 1.07 | 6 / 12 Mar 2020 | Quicksave feedback; finish creation with unspent skill points; saving mid-combat locked out; Luck/DEX/ST/AGL combat bug fixed; unjam bug fixed; crash fixes (Sonic Key, Brygo's, encounter checks) |
| 1.18 | 5 May 2020 | Inventory/skill sorting; multi-item Trade; mouse-wheel paging; disbanded parties now heal; radiation armour works in inventory slot 1; loading a save made in combat no longer adds extra enemies |
| Macro update | 24 Sep 2020 | Keyboard and controller macros |

### Running it today

Buy it on Steam (or play the Xbox / Microsoft Store version, which supports Xbox Play Anywhere cross-save). No emulator or configuration is needed; settings live in the in-game Options (graphics: resolution, fullscreen, SSAO, shadows, bloom; audio: music, SFX, voice-over, mute on focus loss; gameplay: text scroll speed, subtitles, tooltips, language, ESDF controls). There is **no copy protection** and **no separate paragraph book** to keep.

The **original game is not included**; *Wasteland 1 – The Original Classic* is a separate product.

---

## 2. Getting started

### New game and the default party

Choose **New Game**; you start at **Ranger Center** with the four default Rangers — Hell Razor, Angela Deth, Thrasher and Snake Vargas. As in the original they are balanced but not special; you may keep them or replace any of them. The party holds seven: up to four created Rangers plus recruited NPCs ("Hired Guns").

### Creating Rangers

Enter Ranger Center to create or delete characters.

1. Attributes are rolled (each 3–18); press **Roll Again** as often as you like.
2. Name (mixed case is supported since v1.07), sex and nationality. Sex only controls which restrooms a Ranger may enter — bring at least one of each.
3. Spend skill points (equal to IQ). Each skill has a minimum IQ and a first-level cost of 1 or 2 points that doubles every level. Since v1.06 you can finish creation with points left over; they stay on the character for libraries later.

The full attribute and skill tables, and recommended builds, are in [Wasteland §2](Wasteland.md#2-getting-started) and [§4](Wasteland.md#4-how-the-game-works). The short version: **high IQ**, **two medics**, a **gun skill for everyone**, and utility skills (Perception, Picklock, Climb, Bomb Disarm, Demolition) spread across the party.

**Combat Shooting** is listed at creation. In the DOS original it did nothing. The remaster's own tooltip says so and then asks "I wonder what it does now?" The answer is an achievement, **It Finally Does Something**. A GameSkinny review and a Steam community guide both say that is all it does: still no effect on play. Learn it only if you are hunting achievements, and spend scarce points elsewhere.

### The first hour

Your journal opens with three missions: **Investigate Highpool**, **Investigate Ag Center** and **Investigate Rail Nomads** (all west / north-west of Ranger Center). Do them in that order:

1. Check each Ranger's sheet (click their roster line), make sure weapons are equipped and loaded, and set the marching order.
2. **Highpool** — the cave behind the bushes (Perception, a rope), the missing girl Jackie, and the broken water purifier (needs an engine).
3. **Agricultural Center** — help the farmers, kill Harry the Bunny Master.
4. **Rail Nomads** — take the Brakeman's Visa card to Quartz; buy the engine for Highpool.
5. **Radio** for promotions after each success.

The journal ticks off each step and records every password you learn, so note-taking is optional now.

---

## 3. Controls

The remaster is fully mouse-driven (click commands, click a Ranger's roster line to open their stats, mouse wheel to page through long lists) and also supports a game controller. Known keyboard bindings, from inXile's launch-day survival guide and the patch notes:

| Key | Action |
|---|---|
| `W` `A` `S` `D` | Move / choose a direction |
| `E` `S` `D` `F` | Alternative direction keys (enable **ESDF Controls** in Options) |
| Number keys | Open the character pane of the Ranger in that roster position |
| `H` | Open the in-game manual (while a character pane is open) |
| `F2` | Journal (missions and more) |
| `R` | Radio Ranger Center for promotions |
| `C` | Camp |
| `Esc` | On the map, makes time pass faster (healing, waiting); in menus, back / cancel (it also cancels the Single/Burst/Auto choice) |
| `F5` | QuickSave (an on-screen message confirms it) |
| `1`, `2`, `Y`, `N`, `Esc` | Answer Yes/No prompts (only these keys are accepted, since v1.18) |
| `Ctrl` + `F1`–`F12` | Start recording a macro in that slot |
| `Shift` + `Esc` | Stop recording |
| `Shift` + `F1`–`F12` | Play back that macro |

On a controller, holding the **left trigger** opens a radial menu for recording and playing macros. Since v1.18, number keys are no longer accepted when the game asks for a direction.

**Controller** (Xbox Wire survival guide, launch day): **Y** opens the manual from a character pane, **View** opens the journal, **RB** uses the radio, **RT** plus the left stick then **A** selects a Ranger's pane, and **R3** camps.

The full default key map is not published anywhere we could find. The single-letter command keys listed in older community guides (`U` Use, `T` Trade and so on) come from the 1988 original and are unconfirmed for the remaster.

### Command bar

| Command | What it does |
|---|---|
| **USE** | Use an item, skill or attribute in a direction (or on your own square) |
| **ENC** | Encounter menu outside combat — hail or hire someone, reload several Rangers at once |
| **ORDER** | Marching order |
| **DISBAND** | Split into up to four groups; bury the dead. Answer **No** when asked whether to dismiss an NPC permanently, unless you mean it |
| **VIEW** | Switch between groups |
| **RADIO** | Ask Ranger Center for promotions (all candidates must be conscious) |
| **CAMP** | Wait until the most-injured Ranger is healed |
| **JOURNAL** | Missions, passwords, paragraphs, maps, encounters |
| **PAUSE** | Settings, save and load |
| **CHAT** | Talk to someone: type a keyword (a name, place or thing you have heard about) |

Character screens offer **Pool** (gather the group's cash on one Ranger), **Divide** (share it out), **Reorder**, **Sort**, and item actions **Drop**, **Trade** and **Equip/Unequip**.

### Combat commands

**RUN, USE, HIRE, EVADE, ATTACK, WEAPON, LOAD/UNJAM**, plus **MAP** (show the tactical map of the encounter). Automatic weapons ask for Single, Burst (three rounds) or Auto (the whole clip). After everyone has orders the round executes. Combat log speed is set in Options.

### Macros (September 2020 update)

Record with `Ctrl`+F-key, enter commands as normal, stop with `Shift`+`Esc`, play back with `Shift`+F-key. Recording over a slot replaces it. inXile's caveats: a macro may misbehave if a Ranger's abilities or weapon change; inputs that do nothing in the current situation are skipped; and **combat macros must be recorded during an encounter** to work in one.

---

## 4. How the game works

All core rules are the original's — attributes, skills learned at creation and in libraries, skill improvement by use, Radio promotions (+2 MAXCON and 2 attribute points; points put in IQ become skill points), 14-foot hand-to-hand range, simultaneous ranged fire, Single/Burst/Auto, lost rounds on reload, jams, the serious → critical → mortal → comatose → dead wound track, diseases, radiation, persistent world, 30-item inventories where dropped items vanish. They are described in full in [Wasteland §4](Wasteland.md#4-how-the-game-works).

What is different or newly visible in the remaster:

- **Camp** replaces walking in circles or holding Esc to heal. Rangers with a **condition** (disease, radiation, poison) do not heal while camping — take them to an infirmary (e.g. the "LV Infirmary" in Las Vegas; services are **Exam**, **Healing** per CON point and **Curing** per disease).
- **The journal does your note-taking.** Every password is recorded with where you got it and, once used, what it opened. Paragraph scenes you have seen are noted as "Paragraph N".
- **Missions.** The original had no quest log; the remaster tracks fourteen missions (list in §5), each with "good", "bad" and in-between outcomes that feed the epilogue.
- **Combat fixes.** v1.07 fixed a bug in how Luck, Dexterity, Strength and Agility were applied to hand-to-hand and ranged results, so combat odds after that patch follow the attributes as intended. It also fixed a bug that sometimes **auto-unjammed** weapons.
- **Disbanded groups heal** like the main party (v1.18).
- **Radiation armour** works from any inventory slot (it failed in slot 1 before v1.18).
- **Cloning** prompts you to name the clone.
- **Statistics screen** tracks kills, damage by type, cash, diseases contracted, Rangers killed and more.
- **Ranks** run from Private to the joke ranks beyond General Argent, as before; the remaster lists the lieutenant ranks in a more sensible order (2nd Lieutenant before 1st Lieutenant).

---

## 5. Walkthrough

> **Full spoilers from here.**

The solution is identical to the original. Follow **[Wasteland §5 — Walkthrough](Wasteland.md#5-walkthrough)**; all passwords in [Wasteland §7.1](Wasteland.md#71-passwords-and-codes-all-real) work unchanged, and the decoy passwords listed in [Wasteland §9.3](Wasteland.md#93-save-and-file-tricks) are still decoys (the remaster shows you only the real paragraphs, so you are far less likely to meet them).

### Mission journal → walkthrough map

| Journal mission | What completes it | Guide section |
|---|---|---|
| Investigate Highpool | Fix the water purifier and rescue Jackie from the caves | [5.1](Wasteland.md#51-highpool) |
| Investigate Ag Center | Kill Harry, the Bunny Master | [5.2](Wasteland.md#52-agricultural-center) |
| Investigate Rail Nomads | Deliver the Visa card, dig up the Atchison cache, beat the Rail Thieves | [5.3](Wasteland.md#53-rail-nomads-camp) |
| Free Quartz | Rescue Mayor Pedros and Felicia; deal with Ugly | [5.4](Wasteland.md#54-quartz) |
| Murders in Needles | Kill the demon-priest of the Temple of Blood | [5.6](Wasteland.md#56-needles) |
| The Stolen Staff | Return the real Bloodstaff to the Needles Bishop | [5.6](Wasteland.md#56-needles) |
| Trouble in Las Vegas | Find and repair Max in the sewers | [5.8](Wasteland.md#58-las-vegas) |
| Kill Faran Brygo | Fat Freddy's job — refuse it, or fake it with the onyx ring | [5.8](Wasteland.md#58-las-vegas), [5.11](Wasteland.md#511-the-guardian-citadel) |
| Find Redhawk | Rescue Redhawk from the Guardian Citadel and take him home (or give the Junk Master a Grazer bat fetish) | [5.7](Wasteland.md#57-savage-village-the-junkyard-village) |
| Sleeper Base | Explore it and read the personnel files | [5.9](Wasteland.md#59-sleeper-base) |
| Project Darwin | Open it with Secpass 7 and defeat the android Finster | [5.10](Wasteland.md#510-darwin-village-and-project-darwin) |
| Finster's Head | Complete the Mind Maze and take Secpass B | [5.10](Wasteland.md#510-darwin-village-and-project-darwin) |
| Keys to Save the World | Find the Blackstar, Nova, Pulsar and Quasar keys in the Guardian Citadel | [5.11](Wasteland.md#511-the-guardian-citadel) |
| Base Cochise | Repair the reactor panel with the plasma coupler, key the four stations, trigger the self-destruct, escape | [5.12](Wasteland.md#512-base-cochise-endgame) |

Remaster-specific notes along the way:

- **Highpool:** the journal gives you the town's to-do list as soon as you find the note (caves, Jackie, Bobby's dog, the water purifier).
- **Quartz:** Laurie's journal entry spells out the Courthouse route — hostages on the 3rd floor, the back stairway behind the file room on the 1st floor. Failing Felicia's bomb or killing the Mayor is recorded and changes the epilogue.
- **Las Vegas:** v1.07 fixed crashes involving the **Sonic Key** and **Faran Brygo's** hideout — make sure you are patched.
- **Sleeper Base:** the journal notes when a Ranger learns Helicopter Pilot from the simulator, with a reminder to keep that Ranger alive.
- **Base Cochise:** the journal names the station colours and keys (black = Blackstar, yellow = Nova, purple-white = Pulsar, blue-white = Quasar) and reminds you to disband to turn them in order.

### The epilogue

After Cochise is destroyed, the remaster narrates what happened to each place. What decides each outcome:

| Place | Better outcome | Worse outcomes |
|---|---|---|
| Highpool | Purifier fixed, Jackie rescued — the town supplies water to the region (some ill will remains if you had to fight Bobby) | Heavy-handed Rangers → lasting mistrust; problems left alone → a rabies epidemic; the town slaughtered → burned and abandoned |
| Rail Nomads | Rail Thieves dealt with — the Atchisons remember your help | You refused the Brakeman |
| Agricultural Center | Harry dead — fresh food for the region | Varmints unchecked → starvation |
| Quartz | Mayor and Felicia saved and Ugly's gang broken — Quartz prospers | Ugly allowed to leave (he keeps terrorising the town), Felicia lost, or the Mayor killed → struggle, decline or lawlessness |
| Needles | Temple of Blood destroyed — Needles flourishes | Murders unsolved → town abandoned |
| Las Vegas | Brygo alive and grateful (with a hint of future conflict) | Brygo dead → crime bosses fight over the city |
| Mushroom Cloud | Charmaine alive (she mentions "another mission") | Charmaine dead → her cult falls apart |
| Fat Freddy | Killed by you | Survives you (briefly) |
| Sleeper Base / Project Darwin / Savage Village | Varies with what you searched, freed or killed; Redhawk returned home joins the Rangers | Slaughtering the Savage Village leaves it abandoned |

---

## 6. Maps

The remaster has its own **automap**: open **Journal → Maps** to see every area you have visited. That is the map to use.

**No map images are embedded here.** This repo's generated remaster cluebook holds nine area diagrams (Ranger Center, Highpool, Agricultural Center, Rail Nomads Camp, Quartz, Needles, Las Vegas, Darwin, Base Cochise). The code that drew them describes them as "reference layouts… not extracted from live game geometry", and they are 20 × 20 placeholder grids. Several of their landmarks do not exist in the game: an "Agro-Bot", a "Water Pipe" leak, Darwin as the home of the Blackstar key. They were rejected as unreliable. (An earlier version of this note also listed the "Escape Pods" as invented. That was wrong: Base Cochise does have escape pods, and the game prints "ESCAPE POD ACTIVATED" when you use one. The diagram's placement of them is still not game data.)

For relative positions of the towns and bases, see the direction table in [Wasteland §6](Wasteland.md#6-maps) — the world map is the original's.

---

## 7. Reference

Items, weapons, armour, skills, passwords and ranks are the original's: see [Wasteland §7](Wasteland.md#7-reference).

### Journal tabs

| Tab | Contents |
|---|---|
| Missions | Active and completed missions, each with a running log of steps |
| Passwords | Every password learned, where it came from, and what it opened once used |
| Paragraphs | The story scenes ("paragraphs") you have been shown |
| Maps | Automaps of visited areas |
| Encounters | Appears to catalogue creatures met, grouped as animal / mutant / humanoid |

### Remaster-only options

| Option | Where | Effect |
|---|---|---|
| Text Scroll Speed / combat log speed | Options → Gameplay | How fast messages scroll |
| Subtitles, Voice Over | Options | Toggle voiced narration and subtitles |
| Tooltips | Options | Hover help on stats, skills and commands |
| ESDF Controls | Options | ESDF instead of WASD for directions |
| Mute On Focus Loss | Options → Audio | Silence the game when alt-tabbed |
| Language | Options | EN / FR / DE / ES / IT / PL / RU |

### Save files

| Slot | Notes |
|---|---|
| Manual saves | Any number of named slots from the Pause menu |
| AutoSave | Written automatically; cannot be overwritten by a manual save |
| QuickSave | `F5`; cannot be overwritten by a manual save |

On Windows the Steam version keeps its saves in Steam's cloud folder: `Steam\userdata\<your Steam ID>\875800\remote\saves\` (`AutoSave.dat`, `QuickSave N.dat`, …), synchronised by Steam Cloud.

---

## 8. Tips & strategy

Everything in [Wasteland §8](Wasteland.md#8-tips--strategy) still applies. Remaster-specific advice:

- **QuickSave constantly.** `F5` costs nothing, and the world is still permanent: a dead Ranger, a looted room or a killed NPC stays that way.
- **Use Camp, not hospitals, for plain wounds** — but camp somewhere quiet, because random encounters keep coming. Diseased or irradiated Rangers need an infirmary.
- **Read the Passwords tab before guessing.** It lists unused passwords with a hint about where they belong.
- **Check the Missions tab for loose ends** before leaving a town for good — e.g. whether Jackie was rescued or whether Felicia's bomb is still live.
- **Sort and Trade** (v1.18) make spreading ammo and medkits across the party quick; do it after every big fight.
- **Record macros** for repetitive jobs — reloading the whole party, passing time, or repeating a skill attempt. Record combat macros inside a fight.
- **Keep your build up to date.** Several crash fixes (Sonic Key, Brygo's hideout, encounter checks) arrived in v1.07; the stat-application combat bug was fixed then too.
- **Don't count on the old exploits** until you have tried them on a QuickSave (see §9.2).

---

## 9. Cheats & exploits (no trainer needed)

Tags: **[Verified]** = two independent sources, or the game's own data/text; **[Reported]** = a single source (here usually inXile's official patch notes, which are authoritative but still a single source).

### 9.1 Built-in cheat codes, debug modes and launch switches

**No cheat codes, developer console, debug menu or launch switches are known for Wasteland Remastered.** The game's complete text (menus, options, help, every message) was searched for this guide and contains nothing of the kind, and no public source lists any. Built-in features that serve the same purpose:

| Feature | How | Effect | Tag |
|---|---|---|---|
| Macros | `Ctrl`+`F1`–`F12` record, `Shift`+`Esc` stop, `Shift`+F-key play; controller: hold left trigger | Automates repetitive actions (grinding, reloading, passing time). The in-game macro help warns that some keypresses only replay in the state they were recorded in: a macro recorded while walking the map will not work in combat, so record combat macros inside an encounter | **[Verified]** official patch notes, Sep 2020; the in-game MACROS help page |
| Camp | CAMP command, `C` key, or R3 on a controller | Rests until the most-injured Ranger is healed — the remaster's replacement for desert-walking | **[Verified]** game text (command, tooltip, "Camp Until Healed?"); inXile survival guide |
| Fast time | Hold `Esc` on the map | Time passes faster, so wounds heal while you wait | **[Reported]** inXile's launch survival guide (also published on Xbox Wire) |
| QuickSave | `F5` | Instant restore point anywhere outside combat | **[Verified]** game text (QuickSave slot) + patch notes |
| Unspent skill points | Finish creation without spending all points (v1.06+) | Bank points for library-only skills | **[Reported]** official patch notes |

### 9.2 Gameplay exploits and bugs

**Combat Shooting gives only an achievement.** Learning it unlocks *It Finally Does Something*; neither source found an in-game effect. **[Verified]** (GameSkinny review; Steam guide *Starting Out Tips and Tricks*)

**Remaster-specific bugs and exploits (from inXile's patch notes)**

| Exploit / bug | Status | Tag |
|---|---|---|
| **Saving in the middle of combat** — at launch you could save while choosing a Run or Use direction, or while looking at the tactical map, and reload to retry a combat round | Locked out in v1.06/v1.07 | **[Reported]** patch notes |
| Loading a save that had been made in combat added extra enemies to your next fight | Fixed in v1.18 | **[Reported]** patch notes |
| Weapons could **auto-unjam** in some situations | Fixed in v1.07 | **[Reported]** patch notes |
| Luck, Dexterity, Strength and Agility were applied wrongly to hand-to-hand and ranged combat results | Fixed in v1.07 | **[Reported]** patch notes |
| Disbanded groups did not heal | Fixed in v1.18 | **[Reported]** patch notes |
| Radiation armour did not work in inventory slot 1 | Fixed in v1.18 | **[Reported]** patch notes |
| An area where the original could leave the party stuck | The remaster detects it and moves you out ("In the original release, you'd now be stuck!") | **[Verified]** game text |

**The original's exploits in the remaster.** No source has systematically tested these on the remaster. The "status" column says what the evidence supports. Most remaster-era community write-ups (Steam guides and discussions from 2020–22) were written from memory of the 1988 game, and their authors say so. Try each on a QuickSave first.

| Original exploit (details in [Wasteland §9.2](Wasteland.md#92-gameplay-exploits-and-bugs)) | Status in the remaster | Tag |
|---|---|---|
| **Skill improvement by use** (e.g. climbing the dunes south of Needles over and over) | The rule is unchanged: the remaster's own manual still says skills improve as you use them, and the same dune square still exists. A 2022 remaster player adds two observations: weapon and brawling skills only rose against enemies above his level, and brawling stopped at 7. With the macro update the repetition can be automated again. | Rule **[Verified]** game text; the level observation **[Reported]** (Steam guide comment) |
| Macro-driven level grinding | Possible again since the September 2020 macro update (not possible at launch). A Steam guide describes an outside keyboard-macro program pressing Escape for 8–9 hours beside the skylight squares, which give Perception checks and XP. The author says it reaches the level-181 rank, but does not say he tested it in the remaster. A 2020 Steam discussion likewise expected maxed Rangers "with a macro and several days", without having got there. | **[Reported]** (patch notes; two Steam community posts, untested) |
| **Free skill point at rank 8** | Raise a cheap skill (Gamble is the usual choice) to rank 8, then buy one more rank at a library. The cost shows as 255 and the game treats it as −1, so buying the rank *gives* a skill point. Repeat with other skills, staying below 255 points. The guide's author had not confirmed it personally; a 2020 Steam discussion describes the same trick. No patch note mentions fixing it. | **[Reported]** (Steam guide *Secrets & Exploits*; Steam discussion; untested here) |
| **Explosives / rockets as master keys** | The same door-blasting messages are in the remaster's data (the Citadel's bronze doors still need two explosions) | **[Verified]** game text |
| Cloning your Rangers (Sleeper Base) | Still present — the remaster even asks you to name the clone. A Steam guide adds that clones keep skills, stats and XP but start with no gear. | **[Verified]** game text; gear detail **[Reported]** |
| Stripping NPCs | NPCs often refuse to hand over gear, but unconscious, injured or dead NPCs don't resist being stripped. | **[Reported]** (Steam guide) |
| Onyx ring to fool Fat Freddy | Still present and tracked in the mission journal | **[Verified]** game text |
| Desert healing | Superseded by **Camp**, which does the same thing officially. A 2022 player notes that when the party is split, time passes faster for the groups you are not controlling, which helps them recover. | Camp **[Verified]** game text; split-party note **[Reported]** |
| Shop storage / buy-back | A remaster-era guide says high-tier armour can be sold and bought back "at a loss", i.e. shops still keep what you sell. Untested here (shops still buy and sell; v1.18 fixed a display bug after selling a shop's whole stock). | **[Reported]** (Steam guide, untested) |
| Gambling as a pure skill roll | Casinos still offer slots, 3-card monty and High/Low. Gamble is the skill most often suggested for the rank-8 trick above. Whether winnings still depend only on the skill is untested. | Untested |
| "Super loot bags" (poker in Needles) | The Steam guide that describes this original-game trick says outright that it is "not available in the Remaster". | **[Reported]** |
| Unconscious-party lifeline | Untested | Untested |
| Death rewind (quit before the game writes the death) | Replaced by ordinary save/QuickSave: just reload | **[Verified]** game text (save system) |
| Disk-swap duplication (8-bit versions) | Not applicable — no disks; saves are single files | — |
| Decoy paragraphs | Mostly defused: the remaster shows only the real paragraph scenes, so you rarely see a decoy | **[Verified]** game data |

### 9.3 Save and file tricks

- **QuickSave / multiple slots.** Keep a rolling set of manual saves as well as the QuickSave and AutoSave — the latter two cannot be overwritten by a manual save, so a separate manual slot before each big decision is the safest habit. **[Verified]** game text ("You cannot overwrite AutoSave or QuickSave files").
- **Back up the save folder.** Copy `Steam\userdata\<Steam ID>\875800\remote\saves\` to another location before irreversible choices (killing Brygo or Charmaine, letting Ugly go, Base Cochise). Restore with the game closed; Steam Cloud may then ask which copy to keep. **[Verified]** local Steam Cloud manifest for app 875800.
- **Re-roll at creation.** **Roll Again** is unlimited; aim for high IQ first. **[Verified]** game text; original manual.
- **Bank skill points.** Finish creation with some points unspent (v1.06+) to buy Doctor, Energy Weapon or Toaster Repair at a library later. **[Reported]** patch notes.
- **No difficulty setting.** The remaster's options contain no difficulty or "classic rules" switch; the challenge is the original's. **[Verified]** game option text.
- **Paragraph answer key.** Not needed — the remaster displays the real paragraphs and keeps a password log. The full list of real codes is in [Wasteland §7.1](Wasteland.md#71-passwords-and-codes-all-real).

For direct memory/save editing, see the [Wasteland Remastered trainer](../WastelandRemasteredTrainer/README.md).

---

## 10. Sources

**Confidence legend:** **[Verified]** = two independent sources, or the game's own data/text; **[Reported]** = a single source.

**Game data (primary).** The remaster's Unity data files in the Steam install (`Wasteland Remastered_Data\sharedassets0.assets`, `resources.assets`): every menu and option label, the in-game manual and tooltips, the mission and password journal entries, the epilogue texts, the voiced paragraph scenes, and the original 1988 message set. Also the local Steam Cloud manifest for app 875800 (save file names and location).

**This repo**

- [`WastelandRemasteredTrainer/README.md`](../WastelandRemasteredTrainer/README.md) — engine (Unity 2018.4 IL2CPP, 64-bit), process name, character model identical to the original.
- `WastelandRemasteredTrainer/src/WastelandRemasteredTrainer/Game/AreaData.cs` — source of the rejected area diagrams.
- Generated cluebook `cluebooks/WastelandRemastered-cluebook.html` — checked; its area maps and landmark lists are illustrative, not game data.
- [Wasteland (DOS) guide](Wasteland.md) — the shared walkthrough and reference.

**Web**

- Steam store page — https://store.steampowered.com/app/875800/Wasteland_Remastered/ (release date, developers, feature list, languages).
- Steam news feed / patch notes (v1.01, v1.06, v1.07, v1.18, macro update) — https://store.steampowered.com/feeds/news/app/875800/
- Wikipedia, *Wasteland (video game)* — https://en.wikipedia.org/wiki/Wasteland_(video_game) (platforms, 3D models, voice, portraits, cross-save, Krome Studios).
- inXile, "Welcome to Wasteland Remastered" (survival guide, 25 Feb 2020) — keyboard keys H, F2, R, C, Esc and the number keys: https://www.inxile-entertainment.com/news/welcome-to-wasteland-remastered
- Xbox Wire, "Wasteland Remastered survival guide" (25 Feb 2020) — the same guide with the controller buttons: https://news.xbox.com/en-us/2020/02/25/wasteland-remastered-survival-guide/
- Steam community guides by B.O.B. (March 2020; since withdrawn from public listing, and written largely from memory of the original): *Secrets & Exploits* — https://steamcommunity.com/sharedfiles/filedetails/?id=2014048528 — and *Starting Out Tips and Tricks*, with reader comments to 2024 — https://steamcommunity.com/sharedfiles/filedetails/?id=2012453210
- Steam discussion on the Gamble/library skill-point trick and macro grinding (2020; seen through a search summary, because the page is age-gated): https://steamcommunity.com/app/875800/discussions/0/1750150188481305350
- GameSkinny, *Wasteland Remastered* review — Combat Shooting still does nothing except unlock *It Finally Does Something* (seen through a search summary; the page refused automated access): https://www.gameskinny.com/msrj1/wasteland-remastered-review-a-classic-experience-for-modern-gamers
- WeMod achievement list — the achievement's name and description: https://www.wemod.com/cheats/wasteland-remastered-trainers/achievements

**Errors found in earlier repo material**

- The generated remaster cluebook's nine "reference maps" are placeholders with invented landmarks (see §6) and its "Campaign route" is generic; it also repeats the original cluebook's mistakes (see [Wasteland §10](Wasteland.md#10-sources)).
- The cluebook calls the party "up to seven Desert Rangers"; only four are created Rangers, the other three slots are recruited NPCs.
- **Correction to this guide's first version:** it listed the cluebook's Base Cochise "Escape Pods" among the invented landmarks. The pods are real: the game text has "ESCAPE POD ACTIVATED. NEXT POD BEING PREPARED.", and the UHS hints place one just north of the ladder into the station room.

**Not verified.** Whether skill-grinding, the rank-8 skill-point trick, shop buy-back, gambling and the unconscious-party behaviour work exactly as in the original (only community write-ups, untested, describe them); the full default keyboard map beyond the keys listed in §3.
