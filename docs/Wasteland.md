# Wasteland — Clue Book & Strategy Guide

*Interplay Productions / Electronic Arts, 1988 (Apple II, C64), IBM PC 1989 · Covers: the IBM PC DOS version (`WL.EXE`, save files `GAME1`/`GAME2`) running under DOSBox / DOSBox-X — the build the [Wasteland trainer](../WastelandTrainer/README.md) targets. Almost everything also applies to the 2013 "Wasteland 1 – The Original Classic" re-release, which repackages the DOS game. For the 2020 remaster see [Wasteland Remastered](WastelandRemastered.md).*

> **Spoiler levels.** Sections 1–4 are spoiler-light. Section 5 (Walkthrough) and the maps are full spoilers.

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

**Premise.** It is 2087. A satellite incident in 1998 triggered a full nuclear exchange; a company of U.S. Army engineers caught in the south-western desert took over a newly built prison, expelled the inmates, and founded the **Desert Rangers** to protect the survivors. You command a squad of Rangers sent out from **Ranger Center** to investigate "disturbances" in the settlements to the west. Those local problems — a broken water purifier, a varmint plague, a bandit takeover, a string of blood-drained corpses — gradually reveal a far bigger threat: **killer robots** pouring out of the north-west, built by a pre-war artificial intelligence at **Base Cochise**.

**Win condition.** Destroy Base Cochise. That means powering up its reactor with a **plasma coupler**, activating four key-locked computer stations with the **Blackstar, Nova, Pulsar and Quasar keys** from the Guardian Citadel, triggering the self-destruct, and getting out alive. Everything before that is preparation: finding the android **Max**, the **Sleeper Base**, **Project Darwin** and its director **Irwin John Finster**, and the Citadel of the **Guardians of the Old Order**.

**What kind of game it is.** A party-based, turn-based RPG viewed from above, with Bard's Tale-style text combat. It was unusual in 1988 for three things that still define it:

- **Skills instead of classes.** Seven attributes plus 35 skills (picklock, climb, medic, demolition, cryptology, toaster repair…). Almost every obstacle can be solved several ways — a skill, an attribute (Strength forces doors), an item, or explosives.
- **A persistent world.** Kill someone, loot a room or blow a door and it stays that way. The game writes changes to disk as you go; there is no "reset the dungeon".
- **The paragraph book.** Most long story text was printed in a numbered book; the game tells you "Read paragraph 26". The book doubled as copy protection and is full of **decoy paragraphs** — an entire fake Mars storyline and fake passwords — that trip up anyone reading ahead. See [§9.3](#93-save-and-file-tricks) for which passwords are real.

**Credits.** Directed by Brian Fargo; designed by Alan Pavlish, Ken St. Andre and Michael A. Stackpole (who wrote the paragraphs); IBM conversion by Michael Quarles (credits poster in Needles; Wikipedia).

**Version notes.**

| Release | Notes |
|---|---|
| Apple II (1988) | Original; floppy-based, save written back to the game disk. |
| Commodore 64 (1988) | No sound or music (C64-Wiki). Same disk-based save model. |
| IBM PC DOS (1989) | This guide. `WL.EXE` plus data files; the world state and party live in two files, `GAME1` and `GAME2`. Has a 28th creation skill, **Combat Shooting**, that does nothing (see §4). |
| Interplay compilations (1995, 1998) | Same DOS game. |
| *Wasteland 1 – The Original Classic* (Steam/GOG, 2013) | DOS game repackaged for modern PCs with higher-resolution support and other updates (Wikipedia). |
| *Wasteland Remastered* (2020) | Full rebuild in Unity; see [its own guide](WastelandRemastered.md). |

**Running it today.** Use the Steam/GOG "Original Classic" package, or run the DOS files in DOSBox / DOSBox-X. The game is turn-based, so emulator speed only affects how fast text and walking animate; the default DOSBox cycles setting is fine. Keep the printed (or PDF) **paragraph book** to hand — the DOS game will not show those texts itself.

**Copy protection.** The DOS version has no code-wheel or manual-lookup prompt; the paragraph book *is* the protection. Without it you miss story and several passwords; with it, beware the decoys.

---

## 2. Getting started

### The starting party

You begin with four pre-made Rangers — **Hell Razor, Angela Deth, Thrasher and Snake Vargas**. The manual is explicit that they have no hidden advantages; they are a balanced, playable party, but a custom party is usually stronger. A party holds **seven**: up to **four player characters** plus up to three recruited NPCs (or more NPCs if you create fewer PCs).

### Creating Rangers

Enter **Ranger Center** (where you start) to Create or Delete characters. Delete one or more of the default four to make room.

1. **Roll attributes.** Each of the seven attributes is rolled 3–18 (a fair 3d6 each, which the repo's trainer confirmed by tallying hundreds of live rolls; a typical roll totals about 73). Press **Space** to re-roll as often as you like, then accept.
2. **Name** (up to 13 letters), **sex** and **nationality** (U.S., Russian, Mexican, Indian, Chinese). Nationality is flavour. Sex only decides which **restroom** a character may enter — which matters at least once (the ladies' room in Scott's Bar, Quartz, holds a clue). Take at least one Ranger of each sex.
3. **Buy skills.** You start with **skill points equal to IQ**. Each skill has a minimum IQ and a first-level cost of 1 or 2 points; every further level of the same skill **doubles** in cost. Skills bought here are a one-shot deal — once you leave you can only learn more at libraries, using points from promotions.

**IQ is the most important creation stat.** It gates the advanced skills, it *is* your starting skill-point pool, and later promotion points put into IQ are the only way to get new skill points. Re-roll until your Rangers have high IQ, then DEX (aiming, locks) and AGL/ST/LK for front-liners.

### Recommended starting builds

| Role | Priorities | Starting skills |
|---|---|---|
| Point man / scout | IQ, DEX, LK, AGL | Perception, Climb, Picklock, Clip Pistol (or Rifle), Swim |
| Medic | IQ ≥ 15, DEX | **Medic**, Perception, Clip Pistol |
| Rifleman | DEX, AGL, IQ | Assault Rifle, Rifle, Clip Pistol, Brawling |
| Technician | IQ ≥ 15, DEX | Bomb Disarm, Demolition, Alarm Disarm or Safecrack, Clip Pistol |

Rules of thumb:

- **Two Medics**, not one. Seriously wounded Rangers get worse every hour until someone with medical skill stabilises them.
- **Everyone needs a gun skill.** Assault Rifle is the long-term workhorse; SMG and Clip Pistol cover the early game.
- **Spread the utility skills.** A skill check only works if the right Ranger is alive, conscious and in the group that is standing there.
- **Skip Combat Shooting** (DOS only): it is offered at creation but the game never uses it.
- **Leave a few points unspent if you like** — libraries later sell advanced skills (Doctor, Energy Weapon, Toaster Repair…) that cannot be bought at creation.

### The first hour

Your orders are to check **Highpool**, the **Agricultural Center** and the **Rail Nomads' Camp**, all west of Ranger Center (Highpool and the Ag Center to the west, the Rail Nomads to the north-west).

1. Before leaving: open each character (number keys), check weapons are loaded and **equipped**, set a marching order with your best Perception user in front, and save.
2. **Highpool** first — it is small and teaches the game's style (talk, search, use a skill, use an item). You will need a **rope** for the cave and, later, an **engine** for the water purifier.
3. **Agricultural Center** next for an easy, well-paid fight (Harry the Bunny Master) and a store that pays well for produce.
4. **Rail Nomads' Camp** — meet the Brakeman, take the Visa card, and buy the $500 engine for Highpool at the trading car once you can afford it.
5. **Radio** Ranger Center for promotions whenever you have made progress — it costs nothing.

---

## 3. Controls

The DOS game is keyboard-driven, with optional mouse support. Key names below come from the original manual as transcribed in this repo's trainer notes; menu commands are chosen by their first letter or with the cursor.

### Movement and general keys

| Key | Action |
|---|---|
| `I` / Up arrow | Move north |
| `J` / Left arrow | Move west |
| `K` / Down arrow | Move south |
| `L` / Right arrow | Move east |
| Mouse | Point the direction arrow and hold the button to walk |
| `Esc` | Cancel a menu; on the map, let time pass (hold it to pass time quickly) |
| `Space` | Toggle the roster/message window off to see the map; used to act "here" when a command asks for a direction |
| `PgUp` / `PgDn` | Scroll back / forward through the message history |
| `1`–`7` | Open that party member's character screen |
| `Shift` + `1`–`7` | Use (an item/skill/attribute) as that member |
| `Ctrl` + `R` | Re-order skills or items on the character screen |
| `Ctrl` + `A` | In an encounter, list enemy groups and their distances |
| Up / Down arrow (`Ctrl`+`K` / `Ctrl`+`J`) | Speed up / slow down combat text |

### Command bar (exploration)

| Command | What it does |
|---|---|
| **Use** | Use an Item, Skill or Attribute in a direction (or `Space` for your own square). "That doesn't seem to work" means *that* method failed — try another, or try the same one again. |
| **Enc**(ounter) | Opens the combat menu outside combat — to hail or hire someone, or to reload several people at once. |
| **Order** | Set marching order (pick 1st, 2nd, 3rd…). Being at the back does not protect anyone in combat. |
| **Disband** | Split the party into up to four groups; also how you **bury** the dead. Disbanding an NPC asks whether to dismiss them *permanently* — answer **No** unless you mean it. |
| **View** | Switch control between separated groups. Groups re-merge by stepping onto the same square. |
| **Radio** | Ask Ranger Center for promotions. Everyone being reviewed must be conscious. |
| **Save** | Save (and optionally quit). |

### Talking

When you meet an NPC you are asked **"What do you want to talk about?"** — type a keyword (a name, place or object you have heard of). Useful openers are names from rumours and earlier conversations; "no response" just means that person knows nothing about it. Some characters only respond if you sit at their table first, or if you start an **Enc**ounter with them.

### Combat commands

| Command | Notes |
|---|---|
| **Run** | Move the whole party, or one Ranger, toward or away from the enemy. A single Ranger who runs off becomes a separate group. |
| **Use** | Use an item, skill or attribute (e.g. Medic on a fallen comrade). |
| **Hire** | Try to recruit a non-hostile NPC. Charisma matters. |
| **Evade** | Much harder to hit this round. Use it for the unarmed, the wounded, and NPCs you need alive. |
| **Attack** | Pick a target group; automatic weapons then ask **Single / Burst / Auto**. |
| **Weapon** | Ready a different weapon (faster than clearing a jam). |
| **Load/Unjam** | Reload or clear a jam — costs the whole round. |

After choosing for everyone, confirm with **Y** (or **N** to start over).

### Macros

`Ctrl`+`F1`…`F10` starts recording a macro in that slot (a "REC.MAC." indicator appears); press the same `Ctrl`+F-key to stop; press the F-key alone to replay. Pressing `Ctrl`+F-key twice erases a slot. The manual's own example is a string of `Esc` presses to pass time. Macros are also what makes the skill-grinding tricks in §9 practical.

---

## 4. How the game works

### Attributes

| Attribute | What it does (manual) | Who needs it |
|---|---|---|
| **ST** Strength | Overpower enemies; lift, move and break things (forcing doors); hand-to-hand damage | Brawlers, door-breakers |
| **IQ** Intelligence | Which skills a character can learn, and starting skill points (= IQ) | Everyone — the key creation stat |
| **LK** Luck | Find more things, avoid damage, better hand-to-hand odds | Everyone, especially the point man |
| **SP** Speed | Moving quickly and escaping tight spots | Scouts |
| **AGL** Agility | Acrobatics, dodging, jumping; better hand-to-hand | Front-liners |
| **DEX** Dexterity | Aiming weapons, picking locks, "thiefly" arts | Shooters and technicians |
| **CHR** Charisma | How NPCs react when you hire, trade or try to look trustworthy | The party's talker |

Also on the sheet: **CON / MAXCON** (hit points; a highlighted value means a disease such as radiation poisoning that time will not cure), **AC** (armour), **SKP** (unspent skill points), **Rank**.

### Skills

Costs are the first-level price; each further level doubles in point cost. Minimum-IQ figures below are reconciled directly with the game's actual requirements in `SkillBook.cs` (with the manual's nominal creation groupings noted where they differ):

**Creation skills (Ranger Center):**

| Skill | Min IQ (`SkillBook.cs`) | Manual IQ | Cost | Use |
|---|---:|---:|---:|---|
| Brawling | 3 (Any) | 3 | 1 | More hand-to-hand attacks per round |
| Climb | 3 (Any) | 3 | 1 | Fences, cliffs, pits, dunes |
| Clip Pistol | 3 (Any) | 3 | 1 | .45 and 9mm pistols (the starting weapons) |
| Knife Fight | 3 (Any) | 3 | 1 | Knife combat |
| Pugilism | 3 (Any) | 3 | 1 | Bare-handed fighting |
| Rifle | 3 (Any) | 3 | 1 | M17 carbine, M19 rifle |
| Swim | 3 (Any) | 3 | 1 | Deep water |
| Knife Throw | 3 (Any) | 6 | 1 | Thrown knives |
| Perception | 10 | 6 | 1 | Hidden objects, traps, anything out of the ordinary |
| Assault Rifle | 10 | 9 | 1 | AK-97, M1989A1 |
| AT Weapon | 10 | 9 | 1 | LAW, RPG-7, sabot rockets |
| SMG | 10 | 9 | 1 | Uzi, MAC 17 |
| Acrobat | 10 | 10 | 1 | Agile escapes (e.g. off the stage in Scott's Bar) |
| Gamble | 11 | 10 | 1 | Casinos; outcome is a straight skill roll |
| Picklock | 11 | 10 | 1 | Locks |
| Silent Move | 11 | 10 | 1 | Sneaking past guards |
| Combat Shooting | 12 | — | 1 | DOS only. Offered at creation (IQ 12), never used by engine |
| Confidence | 12 | 11 | 1 | Talking suspicious people round |
| Sleight of Hand | 12 | 12 | 1 | Tricks to impress (one known use: Scott's Bar) |
| Demolition | 13 | 13 | 1 | Explosives on obstacles without killing party |
| Forgery | 13 | 13 | 1 | Spotting or faking documents |
| Alarm Disarm | 14 | 14 | 1 | Finding and disarming alarm systems |
| Bureaucracy | 14 | 14 | 1 | Officials and red tape |
| Bomb Disarm | 15 | 15 | 2 | Bombs, mines, booby traps — used heavily |
| Medic | 15 | 15 | 2 | Stabilise the seriously wounded in the field |
| Safecrack | 16 | 15 | 2 | Safes and vault doors |
| Cryptology | 17 | 16 | 2 | Codes, ciphers, and computer passwords |
| Metallurgy | 18 | 17 | 2 | Identifying metals; working the Needles silver vein |

**Advanced skills (libraries and special places only):**
- **Helicopter Pilot** (Min IQ 18, cost 3) — taught by simulator in Sleeper Base; flies Guardian Citadel chopper to Base Cochise.
- **Electronics** (Min IQ 19, cost 3) — repair and operate electronic gear, robot terminals, and security panels.
- **Toaster Repair** (Min IQ 20, cost 4) — running joke with real payoffs (broken toasters yield power packs and plasma coupler).
- **Doctor** (Min IQ 21, cost 4) — advanced medicine; cures poison, disease, and revives comatose rangers.
- **Clone Tech** (Min IQ 22, cost 5) — operates clone tanks at Sleeper Base; skill book behind Secpass 3 door.
- **Energy Weapon** (Min IQ 23, cost 5) — wield laser, ion, and meson weapons against late-game robots.
- **Cyborg Tech** (Min IQ 24, cost 6) — cybernetic interface; jacks into Finster's cyborg head at Darwin for the Mind Maze.

**Skills improve with use.** The manual says so outright, and it is the cheapest way to raise them, because bought levels double in price. Using a skill against something difficult (weapon skills against tough enemies, Climb on a hard slope) raises it fastest.

### Promotions and experience

- Experience comes from hard fights and difficult tasks. Reports agree that a kill's experience goes **only to the Ranger who lands the killing blow**.
- Nothing happens automatically: use **Radio** and Ranger Center reviews everyone at once. Unconscious or injured Rangers are skipped. It is free, so radio often.
- Each promotion: **+2 MAXCON** automatically, plus **2 points** to put into any attribute (or MAXCON). **Points put into IQ become skill points** — the only source of new skill points.
- There are 55 ranks, from Private through General Argent and then joke ranks (Imperial Scarscalp, 1st Class Fargo, Photon Stud, Revenant Argent, Supreme Jerk).

### Combat

- Encounters start at a range in feet. **Hand-to-hand works only at 14 feet or less**; beyond that you need missile weapons or must close in with Run.
- Weapons have short (pistols), medium (SMGs) and long (rifles, assault rifles, rockets) range bands.
- **Ranged fire is simultaneous** — killing someone this round does not stop his shot this round.
- **Fire modes:** Single = 1 round; Burst = 3 rounds, slightly better hit and kill chance; Auto = the whole clip, much better chance against the target and those near it.
- **Reloading costs a full round** and **any rounds left in the old clip are lost**. Reload after every fight.
- **Jams** happen (players report roughly one shot in fifty). A jam loses the loaded rounds; unjamming in combat costs a round but reloads.
- **Area weapons** (grenades, TNT, plastic explosive) auto-equip the next one until you run out. **LAW rockets** must be re-equipped after each shot.
- Players report that weapon damage is a pool of six-sided dice and that each point of the target's armour class removes one die — which is why light weapons stop working against late-game robots and power-armoured Guardians.

### Injury, healing and disease

| State | Meaning | What to do |
|---|---|---|
| Lightly wounded | Lost some CON, still acts | Heal at leisure |
| Unconscious | CON below 1; can't act | Recovers on its own with time |
| Serious → Critical → Mortal → Comatose → Dead | Gets **worse** over time | Medic/Doctor at once, or a hospital |
| Dead | Permanent | Bury via Disband — or see the rewind trick in §9.3 |

Stabilising a serious wound drops the victim to "unconscious", after which time heals them. Low Medic levels often fail on critical cases; keep trying (each attempt can succeed) and train a Doctor.

**Hospitals / infirmaries** (Highpool infirmary, Dr. Quack's clinic in Quartz, the Vegas hospital, among others) charge per CON point healed and per disease cured. Diseases in the game: **radiation poisoning, Wasteland Herpes, bug bite, sewer rot, desert dust, rabies**. A highlighted CON value means one of these, and waiting will not cure it.

### Time, distance and the desert

- Maps nest: the big desert map contains towns, which contain buildings and underground levels. A step takes more game time on bigger-scale maps — so time (and healing) passes fastest in the open desert.
- The desert map is roughly 62 × 62 squares. Walking off its edge is refused ("miles and miles of endless wasteland").
- **Heat** builds up during travel ("It's getting warmer… VERY hot!") and eventually causes heat exhaustion — carry canteens and refill them.
- **Radiation**: glowing ground ("The ground seems to glow here") poisons the party. Radiation squares show as symbols at night; a **Geiger counter** reveals them at any time. Darwin Village is ringed by radiation.
- **Rivers** are dangerous: falling into the main river sweeps you downstream and does heavy damage.

### Money, shops and items

- Each Ranger carries **30 items**. Anything you **drop vanishes forever**. If you can't carry something, leave it lying — it will still be there (and may hide more loot underneath).
- Shops buy at about half their price and keep what you sell, so you can buy it back (at full price).
- Random desert fights give no money; cash comes from fixed caches, quest rewards and selling loot.
- **Pool** (gather all the group's cash on one Ranger) and **Div Cash** (share it out) are on the character screen.

### NPCs

NPCs have minds of their own: they sometimes refuse orders in combat (repeat the order) or refuse to hand items over. Several have unique abilities — **Ace** can repair the broken jeep. Dismissing an NPC permanently is irreversible.

---

## 5. Walkthrough

> **Full spoilers from here.** Order follows the game's natural flow; you can do the four early towns in almost any order. Passwords in **bold capitals** are the real ones — see §9.3 for decoys.

### 5.1 Highpool

*Problems on the town's own to-do note: the cave, Jackie, Bobby's dog, the water purifier.*

1. Talk to the kids. **Bobby** admits he hid his sick dog **Rex** in a cave, and his friend **Jackie** went in after it and hasn't come back. The cave is "between the pool and the west cliff wall, kinda between those two trees", behind bushes — **Use Perception** there to find it.
2. Only a 3-inch stump of the children's rope remains, so **tie your own rope** to the tree and climb down.
3. In the cave you must deal with the rabid Rex, and you find **Jackie** (she can join). Bobby attacks you for killing his dog; you can **Evade** him rather than kill him. Killing Highpool's children summons the vengeful **Red Ryder** and turns the town against you.
4. The **water purifier** (a patchwork pump in one of the buildings) has a gaping hole where its engine should be. Buy an **engine** — the Rail Nomads' trading car sells one for about $500 — and Use it on the purifier. The town rewards you with cash and goods (players report over $500 in total).
5. Also here: an **infirmary**, a locked door marked "Mr. Jumbo" (the key hangs beside the door, say the poker players), and a cache under a loose board beneath a bed.

### 5.2 Agricultural Center

1. Outside the sales booth, the farmers (**Miguel**) complain that armoured varmints are eating everything. Choose **Offer to help** (asking for pay gets you coloured glass).
2. The **Old Man** by the satellite dish sends you into the giant-vegetable fields: "Watch out for Harry, the Bunny Master!" Fight through armoured rabbits, rats, possums and moles to the **carrot patch** and kill **Harry**.
3. Your reward is a look at the **Root Cellar** — a long stairway down to an old radio installation with a diary (paragraph 6) and some animals. It exits to the desert.
4. The Ag Center store is reported to pay unusually well for fruit and jewellery — an early money source.

### 5.3 Rail Nomads' Camp

The camp's clans are the **Atchisons, Topekas and Santa Fes** (a paragraph listing "Chattanoogas, Amtraks, Conrails and Hiders" is a decoy).

1. The **Brakeman** greets you and asks you to visit him in the **caboose**. He gives you a **Visa card** (with a dove hologram) for **Head Crusher in Quartz**.
2. The **Engineer** (locomotive) is friendly but dislikes the Brakeman's schemes; he will tell you about the clans — the Atchisons are trustworthy, the Topekas are not.
3. **Trading car** (supplies; the $500 engine), **casino car** ($10 slot machine), and the **Hobo**'s car — give him **Snake Squeezin** and he utters cryptic prophecies (list in §7.6).
4. After Quartz (5.4), return to the **Atchison tent** (nearest the locomotive) and say **CATERPILLAR**. The headman gives you a **shovel**: "Stand on the south rail, west end. Take twelve paces to the south. Dig." The cache holds cash and grenades — and **Rail Thieves** ambush you as you dig. Killing them resolves the camp's "disturbances".
5. Don't say the password at the **Topeka** tent: it is a trap.

### 5.4 Quartz

A bandit gang led by **Ugly** has taken over. The Mayor is held at the **Courthouse** (Quail Trail); the gang's hideout is on **Devastation Row**. Services: **Quartz Emporium** (corner of Moon Rd & Loop Dr — sells axes, TNT, a Geiger counter; buys guns and ammo), **Dr. Quack's emergency clinic**, the **Stagecoach Inn**, a cemetery (locked; restless spirits inside) and **Scott's Bar**.

**Scott's Bar**

- **Head Crusher** sits in the back corner. Sit down at his table and **Use the Visa card**; he gives you **CATERPILLAR** for the Atchisons.
- Scott sells information: "Ugly has three toughs who keep the combination to his vault. They are triplets"; "A guy named Ace is looking for a few good fighters to go back to Vegas with him".
- The **old riddler** north of the bar wants drinks. His three riddles and the answers the game accepts (from its own message text):
  1. "What is often eaten for breakfast, sometimes eaten at lunch, but usually drunk only at dinner?" — **TOAST**.
  2. "What is found in the center of both America and Australia?" — **R** (LETTER R and THE LETTER R are also accepted).
  3. "In just 8 letters, how do you compliment the barmaid?" — **URABUTLN** ("you are a beaut, Ellen"). This answer is also spilled on a tabletop in the far north-east of the bar.
- Say URABUTLN to the barmaid **Ellen**. She replies "**URAQT2**" and gives you the key to **Stagecoach Inn room 18**.
- Kill the knife thugs by the jukebox and one carries a scrawled clue: "GEN QUART THANA TOES" — the hideout password **THANATOS**… which turns out to be out of date (see below).
- A female Ranger can talk to the two women in the **ladies' room**: they tell you Felicia Pedros has been moved to the outlaw hideout. If you step on the **stage** the dancers flee and you must entertain the crowd (players report Acrobat, Sleight of Hand, Knife Throw or Confidence work) or face the bouncers.

**Stagecoach Inn**

- Room 18: **Laurie**, Ellen's daughter, in a wheelchair, asks what her mother said — answer **URAQT2** (or URABUTLN). She tells you the hostages are on the **3rd floor** of the Courthouse, the back stairway starts in the **file room** on the 1st floor, and the gang password is **MUERTE**; take the items on her table (grenades). *Do not* force the door: splintering it kills her.
- If you cannot convince her, the game text shows she asks for a **servomotor** for her chair instead.
- The bums in the alley want Snake Squeezin; one points out a **trap door**, another says the **secret way into the Courthouse is through Housekeeping** at the back of the alley.
- The lobby file cabinet is **booby-trapped** (Bomb Disarm) and holds something useful. Cookie the cook hints: "If you go for the mayor, go to the top floor. You'll need explosives."

**The Courthouse**

- Say **MUERTE** to walk in without a fight, or use the Housekeeping back way, a hidden tunnel under some rocks, or climb the walls of the three-storey glass atrium.
- **Danny Citrine** is tied to a chair, dying — "he needs a drink fast"; save him and he can lead you past the guards back to the cells (he and his father hid the town's cash from the gang).
- **Mayor Pedros** is in a cell on the top floor (opening the cell trips an alarm). The only way down from the top floor is the **vines on the south wall**. Graffiti here reads "Darwin = Proteus" (remember it).
- Silent Move lets the point man take guards down before they react.

**Ugly's hideout (Devastation Row)**

- The door guard wants a password. THANATOS gets the reply that it's an old one — the real one is **KAPUT** (a torn note in the paragraph book has THANATOS scratched out and KAPUT written under it). Alternatively, use a rope and break the **skylight** to drop in on the guards.
- The triplets **Hewey, Dewey and Louie** each wear an ID bracelet: **11, 16 and 27**. The safe is behind the **map of Quartz** on the wall (move it); the combination is **11-16-27**.
- **Felicia Pedros** is wired to a bomb with Ugly holding a dead-man switch. Let him go and he gives you the disarm code (paragraph 26): **11-27-57-04-30**. Or kill him and rely on Bomb Disarm — riskier.
- A **trap door** leads to cells below where **Ace** is held. Ace (rifle-skilled, sent from Vegas to recruit fighters) joins you and can **fix the broken jeep** in the desert near Quartz.

### 5.5 The mine shaft and the cemetery (optional)

The mine shaft (reported south of Quartz) is full of desert creatures and dead miners; walls with pick marks are reported to respond to Metallurgy. The Quartz cemetery is chained shut (Picklock) and haunted; its headstones are in-jokes (Ken St. Andre, "Reserved for Finster").

### 5.6 Needles

A bigger town with a **library**, the **Temple of the Mushroom Cloud** (run by the **Mushroom Bishop**), the police station, an **ammo bunker**, a waste dump, a **howitzer**, Hobo Dogs, Crowley's Occult Shop, Leroy's arms counter, and the private **Acapulco Club** (password **ACAPULCO** — a bum you give Squeezins mumbles about it). Something is murdering townsfolk and draining their blood.

1. **Police station.** Ask the robot clerk for an appointment with the detective, **Spam Shade**. He tells you about the Bloodstaff murders (paragraph 29).
2. **Ammo bunker.** Old, unstable explosives (don't touch the TNT), a booby trap that needs Bomb Disarm, ammo, a power pack, and a body with a neck incision wearing a **ruby ring**.
3. Show the ring to Spam Shade or the **Bishop**: it belonged to the Bishop's second-in-command, sent to investigate the murders. The Bishop explains the **Bloodstaff was stolen** from his temple and will reward its return.
4. A small building with Temple of Blood pamphlets ("Bill Dugan, Representative") holds a **Bloodstaff verification table** — there are fakes; check yours here.
5. **Sand dunes / hills south of town.** Climbing them is good Climb practice, and at the top of one you find a note: "Please help find and return **REDHAWK** to the Savage Village."
6. **Waste dump.** Radioactive; bring a Geiger counter and don't stand on the waste barrels. TNT opens sealed doors here.

**The Temple of Blood**

- Fight through the Blood Guardians. The **holy game grid** is a giant chessboard you must cross on the "one true path": stray once and a voice warns you; stray again and laser turrets fire. UHS says the board has no pattern; it was solved by trial and error. Three published routes agree except for one step each:

  | Source | Route | Moves |
  |---|---|---|
  | Mogelpower | N, W×4, N×2, E×5, S, **E×2**, N×4, W×2, S, W×4, N×2, **E×2** | 30 |
  | UHS hints | N, W×4, N×2, E×5, S, **E×2**, N×4, W×2, S, W×4, N×2, **E** | 29 |
  | C64-Wiki | N, W×4, N×2, E×5, S, **E**, N×4, W×2, S, W×4, N×2, **E×2** | 29 |

  The Mogelpower route matches the majority at each point of difference, and it is the only one exactly **thirty** steps long, which is the answer the robot asks for below. Follow it, but save first and use the one warning to correct course if a step is refused.
- The crowned robot at the end asks "How many steps is the one true path?" — answer **THIRTY** (a prisoner you free from the laser-humming torture bed also tells you).
- Beyond: an island with a hidden **sniper** and laser turrets (control boards can deactivate them), a torture room with a prisoner (**Ralf**, who can join), and the **demon-priest** carrying the **Bloodstaff**.
- To get out, a wall reads "The launch code is **MOTEKIM**": enter it to open the hollowed-out missile and escape through it.
- Return the Bloodstaff to the **Bishop** — he rewards you with gear "to help you survive in Las Vegas". (You will need it back later; see 5.8.)

Also in Needles: the gas station mechanic can repair a jeep if you bring a new engine; "old Ed the engineer" offers train rides.

### 5.7 Savage Village (the Junkyard Village)

- Say **REDHAWK** at the gate (you learn the name from the dune note; it works even before you rescue him).
- The Scavs ask you to **drop your weapons** — it is a test; comply and they hand them back. Refusing starts a fight against a village full of women and children.
- The **Junk Master** (north end of town) wants a gift: a **Grazer bat fetish** works, or bring his son **Redhawk** home from the Guardian Citadel's cells. Either way he tells you **Base Cochise is "way up in the north-west"** in the mountains. Chests here are booby-trapped with poison needles.

### 5.8 Las Vegas

Vegas is overrun by robots and cyborgs, with a fight at almost every intersection — including the **Scorpitron**, a heavy robot best killed with rockets from range. Visit Needles first. Services: **hospital** (west end of Charleston Blvd), **library** (east end of Tropicana Ave — teaches Energy Weapon), Spade's Casino, a jail.

**The factions**

| Who | Where / how in | What they want |
|---|---|---|
| **Faran Brygo** | His hideout; password **KESTREL** and say **Crumb** sent you (Crumb manages Spade's Casino — ask the pit boss) | Find his missing right-hand man, **Max**, who knows how to fight the robots |
| **Fat Freddy** | His office; password **BIRD** (an old beggar suggests it) | Kill Brygo and bring his **onyx ring** — he promises $25,000 |
| **Charmaine** | **Temple of the Mushroom Cloud**; password **OPPENHEIMER** (the posters at the entrance give it away) | The **Bloodstaff** |

**Solution path**

1. Get KESTREL from Crumb and meet **Brygo** (paragraph 7). He sends you to **Charmaine**: tell her **Brygo** sent you.
2. Charmaine knows Max went into the **sewers** using a **Sonic Key** he built, and that he hid a spare on the **old golf course**. She will open the way if you bring her the Bloodstaff — tell the Needles Bishop **DIPSTICK** and he will hand it over.
3. Search the old **golf course** (there is a pond full of lost golf balls) for the hidden **Sonic Key**. Don't confuse it with the four Citadel keys.
4. Give Charmaine the real Bloodstaff (a fake makes her furious). She turns it in a secret compartment and the way to the sewers opens — and tells you Max is a **robot**.
5. **Fat Freddy:** you can refuse him (he gasses you and you fight him), or agree and then either kill Brygo or, better, **take an onyx ring from a Guardian in the Guardian Citadel** and pass it off as Brygo's. Freddy believes you and double-crosses you anyway; kill him. Keeping Brygo alive is the "good" outcome.
6. Also worth doing: rescue Brygo's man from the Vegas jail; read Dave Dawkins's misspelled diary (a Fat Freddy guard). If you are knocked out you may wake up tied in a prison — work the ropes loose.

**The sewers**

- Home of the cyborg **Newmen**. Don't fall into the underground river: it gives the party **sewer rot** (an expensive hospital cure) and dumps you in the Colorado River. Rope, a shovel (hollow walls) or explosives get you past obstacles.
- Robots here drop **laser pistols and power packs**.
- On an **Android Assembly Unit** lies Max, broken up for spare parts. Repair him by installing a **servomotor**, a **fusion cell** and a new **power converter**. He wakes (paragraph 15), tells you to head **north-east across the bridge to a hidden base**, warns you may need equipment from **Project Darwin**, and opens a secret passage out.

### 5.9 Sleeper Base

A long-abandoned pre-war base north-east of the Vegas sewers.

- **Personnel files** on the terminals tell the backstory: Maj. Harrison Edsel's AI was transferred to **Base Cochise**; staff left Project Darwin over **Finster's** experiments.
- Some personnel-file paragraphs exist in contradictory pairs in the book; trust what the screen tells you to read. A faded pre-war wall map in one of the bases marks that base, another almost directly south, and a third at the far western edge.
- **Clone room:** pods and a chemical synthesizer that makes **clone fluid** (needs **Clone Tech**; a library here has the clone-chemistry books). A clone of a Ranger joins the roster with the original's skills and rank — if you have a free slot.
- **Chopper simulator:** missing a part; repair it and a Ranger can learn **Helicopter Pilot**. Keep that Ranger alive — you'll need them for the flight to Cochise.
- Security doors need passes. **Secpass 7** from here opens the **Project Darwin** entrance; **Secpass B** (from Finster's Mind Maze) opens the armoury section later.
- A power controller is missing its converter.
- **Secret rooms** (UHS hints). The UHS hints place a **plasma coupler** here, in secret rooms south of floor 2.
  1. First repair the base and turn the power on at the power grid in the north-east corner of floor 3.
  2. On floor 2, from the officer's room with the desk next to the helicopter simulator, use **Perception** on the south wall where only one square separates you from the blue corridor.
  3. The passages beyond won't open without power, but with the power on their security systems fry you. **Disband** one Ranger, send him to floor 3, and have him switch the power on and off as the others move along the corridor.

### 5.10 Darwin Village and Project Darwin

Darwin Village sits inside a ring of radioactive ground (Geiger counter). It has a library, a general store, the **Black Gilva Tavern**, a lab and a **Black Market**.

1. **Cecil**, the bartender, asks "which one — **CRETIAN** or **PROTEUS**?" CRETIAN opens the **Black Market** (demolitions, AT weapons, Kevlar suits). PROTEUS is for **Project Darwin**'s lower level.
2. In the tavern's back rooms, two sick ex-Darwin workers, **Mad Dog Fargo** and **Metal Maniac**, can be cured — the lab makes **antitoxin** from fruit and chemicals — and recruited. Their story: Finster drove out the sick and never falls ill himself.
3. Open the **Project Darwin** door with **Secpass 7**. Director **Irwin John Finster** shows you a window onto a red, alien landscape — his vision of the world after mankind (paragraph 14).
4. Deep inside, free his **prisoners** and Finster attacks: he is an **android**. Take **Finster's head**.
5. A machine with an android head and a cyber helmet links your mind to an android CPU (players report it needs **Cyborg Tech**). Inside **Finster's Mind Maze**:
   - Number sequences: **32**, then **512**, then **20**.
   - After a maze of teleporters, the owner's name: **Finster**.
   - A question about nothing: **nothing**.
   - A game of virtual baseball; an insane Finster begging to die.
   - "What killed a ship on April 15, 1912?" — **Iceberg**.
   - A moral choice: sacrifice **the one for the many** (the other answer dooms everyone).
   - Kill the plassteel Finster and take **Secpass B**. It tells you to use it in the Sleeper Base for weapons.
   - Forgery or high IQ gets you through the "webs of lies", Bureaucracy out of the showers (reported).

### 5.11 The Guardian Citadel

The **Guardians of the Old Order** hoard pre-war technology in an obsidian fortress. They wear heavy armour and use energy weapons; automatic slugthrowers barely scratch them. Come back with rockets, energy weapons and good armour (the game itself tells you when you're under-equipped).

- **Approach:** a minefield marked by orange flags. The paragraph book offers two contradictory explanations of the flags (one says walk between the flags and the wall, the other says the flags mark the closest an outsider may come) — one is a decoy, so save first and use Perception.
- The 25-foot **bronze doors** need **two** explosions to come down.
- Inside: a museum with display cases (blowing them up destroys the contents — pick or force them), dining hall, armoury (a bomb on a pressure plate around the energy-weapon rack — Bomb Disarm), library with a **technical section**, chapel (relics behind the triptych), cells (Redhawk), the portcullis crank to the Inner Sanctum, and a Guardian wearing the **onyx ring**.
- A note under a mattress reads "**Rosebud**" — the password for the **vault**. The **four keys** (one labelled "Key 4 of 4") are the **Blackstar, Nova, Pulsar and Quasar keys**. **Power armor** is here too.
- On the top level, under a hinged roof hatch, stands a **helicopter** (its pilots fight). A Ranger with **Helicopter Pilot** can fly the party to Base Cochise; the crash landing on Cochise's concrete dome is reported to take out the robots outside.
- Nearby is a **workbench** for broken appliances: with **Toaster Repair**, fix the broken toasters you've collected — things are stuck inside them. Players and the UHS hints both report power packs, keys and, in one toaster, a **plasma coupler**. UHS adds that Toaster Repair is learned at a library once a Ranger has IQ 20. One player remembered the bench as being in Base Cochise; the game text puts it on the same level as the Citadel's helicopter.

### 5.12 Base Cochise (endgame)

Reach it on foot (far north-west) or by helicopter. The base is the AI's robot factory: heavy fights, cyborg patrols, laser turrets and Xenon fusion lasers.

- **Vax** ("Human-cyborg relations") is a friendly cyborg NPC here who reportedly likes toasters.
- Hazards: minefields (Perception), a slippery beam over hot oil (Dexterity), a combat simulator, and a **hollow wall** you must find by testing walls to go deeper (players also report that talking to the base computer drops you in a harder spot).
- **Reactor:** the main power panel is missing a part — install the **plasma coupler** (from a repaired toaster or the Sleeper Base secret rooms).
- **Four computer stations:** black (**Blackstar key**), yellow (**Nova**), purple-white (**Pulsar**), blue-white (**Quasar**). The UHS hints place them in the four corner rooms: **Blackstar in the north-west console, Nova in the north-east, Pulsar in the south-east, Quasar in the south-west**. Each correct key turns off the force field on another console.
- **The activation sequence.** Once all four are keyed, each console has to be pressed **once**, by a Ranger standing at it. Walls seal each station, so **Disband into four groups**, one Ranger per console. Each console's panel offers four buttons: Red, Yellow, Green and Blue. The UHS solution is to press the consoles in the order **north-west, south-east, south-west, north-east**, pressing **Red** at the first, **Yellow** at the second, **Green** at the third and **Blue** at the fourth. A wrong press prints "Incorrect activation sequence. Procedure aborted." and reopens the doors, so you can try again. Save first. **[Reported]**: UHS is the only source for the order; the panel's four colours and the abort message are in the game text.
- **IBM-version prompt bug.** If a console asks about a "security procedure" with no numbered option, press **1**. UHS calls this a bug in the IBM version; the game's text has "Press button to activate safety procedure #1342-666."
- The **self-destruct** then starts a countdown in the top-right corner. Accounts of the timer differ: an earlier reading had roughly an hour on the clock, while UHS says about **a minute**. UHS also says the escape can be made in the time allowed. Treat it as tight. An **escape pod** is just north of the ladder that leads into the station room ("ESCAPE POD ACTIVATED. NEXT POD BEING PREPARED."). Regroup as soon as you can, since split groups move slowly. Take the shortest way out of each console room. Leave the pod heading straight south. Anyone left inside dies in the blast. Keep a separate save from before the sequence: if the base blows up with you in it, the game is over.
- From a neighbouring hilltop the Rangers watch Cochise burn. **Radio** Ranger Center for congratulations and a final promotion.

---

## 6. Maps

**No map images are included for the DOS game.** The repo's map sets were checked and rejected: the only Wasteland area maps generated in this repo (for the remaster's cluebook) are explicitly labelled by their generator as illustrative layouts "not extracted from live game geometry", and several of their landmarks (an "Agro-Bot", a "Water Pipe" leak) do not exist in the game. (Base Cochise's escape pods do exist, but the diagram's placement of them is not game data.) The schematic overworld sketch in the older trainer strategy guide is likewise a guess and contradicts the game's own directions, so it is not reproduced.

What the game itself tells you about where things are:

| Place | Direction / landmark (from the game's own text) |
|---|---|
| Ranger Center | South part of the map; the playing area runs north to the Grand Canyon |
| Highpool | West of Ranger Center; north of the town is open desert, Highpool Creek runs through it |
| Agricultural Center | West of Ranger Center; a satellite dish stands in the compound |
| Rail Nomads' Camp | North-west of Ranger Center |
| Mine shaft | Reported south of Quartz |
| Quartz | Streets include Quail Trail (Courthouse), Devastation Row (gang hideout), Moon Rd & Loop Dr (Emporium) |
| Needles | On the river; sand dunes and hills to the south |
| Las Vegas | Hospital at the west end of Charleston Blvd, library at the east end of Tropicana Ave; golf course and sewers |
| Sleeper Base | North-east of the Vegas sewers, across a bridge |
| Darwin Village / Project Darwin | Surrounded by radioactive ground |
| Guardian Citadel | A black obsidian fortress carved into a mountainside |
| Base Cochise | "Way up in the north-west", in the mountains |

New places appear on the desert map as the story opens them up ("You come upon a little-used trail…"). The square you enter a town from decides where you arrive inside it.

---

## 7. Reference

### 7.1 Passwords and codes (all real)

| Code | Where | Effect |
|---|---|---|
| **CATERPILLAR** | Atchison tent, Rail Nomads | Shovel + dig directions |
| **TOAST**, **R**, **URABUTLN** | Riddler, Scott's Bar (all three confirmed by the game text) | The third is the compliment for Ellen |
| **URAQT2** | Laurie, Stagecoach Inn room 18 | Quartz briefing + items |
| **MUERTE** | Courthouse guards, Quartz | Walk in without a fight |
| **KAPUT** | Ugly's hideout door (THANATOS is the *old* password) | Entry |
| **11-16-27** | Ugly's safe (behind the wall map) | Opens it |
| **11-27-57-04-30** | Felicia's bomb | Disarms it |
| **ACAPULCO** | Private club, Needles | Entry |
| **THIRTY** | Crowned robot, Temple of Blood | Passage after the game grid |
| **MOTEKIM** | Missile, Temple of Blood | Escape route |
| **REDHAWK** | Savage Village gate | Entry |
| **KESTREL** + "Crumb" | Faran Brygo's hideout, Vegas | Audience with Brygo |
| **BIRD** | Fat Freddy's office, Vegas | Entry |
| **OPPENHEIMER** | Temple of the Mushroom Cloud, Vegas | Entry |
| "Brygo" | Charmaine | Information on Max |
| **DIPSTICK** | Mushroom Bishop, Needles | He hands over the Bloodstaff |
| **CRETIAN** | Darwin Village Black Market | Entry |
| **PROTEUS** | Project Darwin lower level | Entry |
| **ROSEBUD** | Guardian Citadel vault | Opens it |

### 7.2 Key quest items

| Item | Source | Used for |
|---|---|---|
| Rope | Shops | Highpool cave, climbing |
| Engine | Rail Nomads trading car (~$500) | Highpool water purifier; jeep repairs |
| Visa card | Brakeman | Head Crusher → CATERPILLAR |
| Shovel | Atchison headman | Rail Nomads cache; hollow walls |
| Snake Squeezin | Vendors (e.g. $15 in Needles) | Bribes for bums and the Hobo; Danny Citrine |
| Servomotor | — | Laurie's wheelchair (alternative); Max's repair |
| Ruby ring | Corpse in the Needles ammo bunker | Opens the Bloodstaff quest with the Bishop |
| Bloodstaff | Demon-priest, Temple of Blood | Bishop, then Charmaine (beware fakes) |
| Sonic key | Vegas golf course pond | Max's route into the sewers |
| Fusion cell, power converter | Sewers / bases | Max's repair; a power controller |
| Android head | Sewers | Part of Max |
| Secpass 7 | Sleeper Base | Project Darwin entrance |
| Finster's head | Project Darwin | Mind Maze |
| Secpass B | Mind Maze | Sleeper Base armoury |
| Clone fluid | Sleeper Base synthesizer | Clone pods |
| Onyx ring | A Guardian in the Citadel | Fool Fat Freddy |
| Blackstar, Nova, Pulsar, Quasar keys | Guardian Citadel | Cochise computer stations |
| Broken toasters | Scattered | Toaster Repair at the workbench |
| Plasma coupler | One of the broken toasters (players; UHS), and the Sleeper Base secret rooms (UHS; one player report of a Sleeper Base safe) | Cochise reactor panel |
| Grazer bat fetish | — | Gift for the Junk Master |
| Geiger counter, Rad suit, Gas mask | Shops / Needles | Radiation, toxic areas |

### 7.3 Weapons

Damage values are community-compiled (Wasteland Wiki weapon tables, as recorded in the repo's trainer catalogue) — **[Reported]**. Ranges and capacities are from the manual. A GOG-forum player (dtgreene, 2020; source not stated) gives the same figures for the weapons he lists: pistols 4d6, rifles 5d6, SMGs 4d6, assault rifles 6d6, and the meson cannon 19d6 with 10 shots. Those rows are therefore backed by two community sources, though neither comes from the game's data.

| Weapon | Skill | Range | Ammo / capacity | Damage |
|---|---|---|---|---|
| Knife | Knife Fight | Melee | — | 3d6 |
| Club | Brawling | Melee | — | 3d6 |
| Ax | Brawling | Melee | — | 3d6 |
| Chainsaw | Brawling | Melee | — | 6d6 |
| Proton ax | Brawling | Melee | — | 14d6 |
| Throwing knife | Knife Throw | Short, thrown | — | 2d6 |
| Spear | Knife Throw | Short, thrown | — | 5d6 |
| M1911A1 .45 pistol | Clip Pistol | Short | .45, 8 rounds | 4d6 |
| VP91Z 9mm pistol | Clip Pistol | Short | 9mm, 18 rounds | 3d6 |
| M17 carbine | Rifle | Long | 7.62mm, 10 rounds | 5d6 |
| M19 rifle | Rifle | Long | 7.62mm, 8 rounds, single shot | 5d6 |
| MAC 17 SMG | SMG | Medium | .45, 30 rounds, selective fire | 4d6 |
| Uzi SMG Mark 27 | SMG | Medium | 9mm, 40 rounds, selective fire | 4d6 |
| AK-97 assault rifle | Assault Rifle | Long | 7.62mm, 30 rounds, selective fire | 6d6 |
| M1989A1 NATO assault rifle | Assault Rifle | Long | 7.62mm, selective fire | 6d6 |
| Flamethrower | — | Medium | — | 11d6 |
| Red Ryder (BB gun) | — | Long | — | joke item; community tables list absurd damage |
| Grenade | (thrown) | Wide area | auto-reloads | 7d6 |
| TNT | Demolition | Wide area | auto-reloads | 5d6 |
| Plastic explosive | Demolition | Wide area | auto-reloads | 10d6 |
| Mangler | — | Medium | — | 4d6 |
| LAW rocket | AT Weapon | Long | single use, re-equip | 10d6 |
| RPG-7 | AT Weapon | Long | rockets | 13d6 |
| Sabot rocket | AT Weapon | Long | — | 7d6 |
| Laser pistol | Energy Weapon | Short | power packs | 6d6 |
| Laser carbine | Energy Weapon | Medium | power packs | 8d6 |
| Laser rifle | Energy Weapon | Long | power packs | 12d6 |
| Ion beamer | Energy Weapon | Medium | power packs | 14d6 |
| Meson cannon | Energy Weapon | Long | power packs | 19d6 |

Ammunition types: **.45 clip**, **9mm clip**, **7.62mm clip**, **power pack** (energy weapons; cannot be bought, so hoard them), **howitzer shell**.

### 7.4 Armour

Leather jacket < bullet-proof shirt < Kevlar vest < Kevlar suit < pseudo-chitin armor < **power armor** (the best; from the Guardian Citadel). The **rad suit** protects against radiation and is reported to be as good as a Kevlar suit; the robe is a disguise. Only one armour can be worn at a time.

### 7.5 Other items

Book, canteen, crowbar, engine, gas mask, Geiger counter, hand mirror, jug, map, match, pick ax, rope, shovel, sledge hammer, Snake Squeezin, android head, antitoxin, Finster's head, chemical, clone fluid, Visa card, fusion cell, Grazer bat fetish, onyx ring, passkey, plasma coupler, power converter, ROM board, room key #18, ruby ring, Secpass 1/3/7/A/B, servo motor, Sonic key, toaster / broken toaster, clay pot, fruit, jewelry, cash. Fruit and jewelry are mostly for selling.

### 7.6 The Hobo's prophecies (Rail Nomads; one per bottle of Snake Squeezin)

| Prophecy | Likely meaning |
|---|---|
| "To the mother who speaks in riddles, comes a child of promise. Aid her and aid justice." | Ellen and Laurie in Quartz |
| "Man before wife, save a life." | Quartz hostages |
| "Twins born by the same hands are twins no more. Wake the sleeper to cure the sick." | The Sleeper Base |
| "Beware the man who has lived longer than the Wasteland." | Finster |
| "Those who guard the past guard the secret to immortality." | The Guardians |
| "A steel storm threatens the City of Gold." | The robots and Las Vegas |
| "One man's dream is another's nightmare, but a machine's dream is everyone's nightmare." | Finster's vision; Cochise |
| "Destroy the wombs and destroy the threat." | Cochise's robot factory |
| "A body is only a box to keep your mind in." | Max; the Mind Maze |
| "Trust the one born beneath the battlefield." | — |

(The paragraph describing the Hobo as long dead is a decoy.)

### 7.7 Ranks

Private, Private 1st class, Specialist, Senior Specialist, Corporal, Lance Corporal, Command Corporal, Grenadier, Fire Grenadier, Grenadier Major, Master Grenadier, Sergeant, Technical Sergeant, Sergeant Major, Master Sergeant, Sergeant Argent, Cadet, Cadet Specialist, Combat Cadet, Command Cadet, Lieutenant, 1st Lieutenant, Fireteam Lieutenant, 2nd Lieutenant, Lieutenant Argent, Captain, Combat Captain, Tech Captain, Command Captain, Captain Argent, Major, Fireteam Major, Specialist Major, Technical Major, Major Argent, Lance Colonel, Lieutenant Colonel, Fireteam Colonel, Division Colonel, Colonel Argent, Lance Commander, Lieutenant Commander, Commander, Technical Commander, Force Commander, Brigadier General, Lieutenant General, Major General, Technical General, General Argent, Imperial Scarscalp, 1st Class Fargo, Photon Stud, Revenant Argent, Supreme Jerk.

---

## 8. Tips & strategy

**Planning**

- Talk before shooting. Many "fights" have a password or a skill solution that is safer and opens more of the town.
- Write down every name and number you see — bracelet numbers, graffiti, tabletop scribbles.
- Rough order that works: Highpool → Ag Center → Rail Nomads → Quartz → Needles → Savage Village → Las Vegas → Sleeper Base → Darwin → Guardian Citadel → Base Cochise. Players report the Citadel can be stormed much earlier if you have enough anti-tank weapons.

**Combat**

- Reload after every fight. Carry a backup weapon so a jam costs nothing (Weapon command, not Unjam).
- Use Single fire on weak enemies; save Auto for groups and emergencies; save rockets for robots and the Scorpitron.
- Put a Ranger on **Evade** if they can't reach the enemy or are badly hurt.
- Enemies tend to focus on badly wounded characters. Rotate the wounded to Evade.
- Give the kill to the Ranger you want to level — experience goes to whoever lands the killing blow.
- Late game, slugthrowers fall off sharply against armour. Get Energy Weapon (Vegas library) and switch to laser rifles, ion beamers and meson cannons; keep an AT Weapon specialist.

**Survival**

- Two medics; later a Doctor. Keep trying Medic on a critical Ranger — attempts can fail and then succeed.
- Heal in the **open desert**, not indoors: time passes much faster per step there.
- Carry a Geiger counter from Quartz on, and a rad suit for the waste dump and Darwin.
- Don't wander into the main river.

**Inventory**

- Never drop quest items to make room; leave the new item lying instead.
- Shops keep what you sell — a sold item can be bought back later (at full price).
- Hoard power packs; they can't be bought.

**Common mistakes**

- Forcing Laurie's door (kills her) or killing Highpool's children (Red Ryder).
- Saying the Atchison password at the Topeka tent.
- Handing Charmaine a fake Bloodstaff — use the Needles verification table.
- Letting the only Helicopter Pilot or the only Clone Tech Ranger die.
- Selling or dropping toasters, keys, passes or the plasma coupler.

---

## 9. Cheats & exploits (no trainer needed)

Tags: **[Verified]** = two independent sources, or this repo's own binary/RE evidence; **[Reported]** = a single source. Version caveats are noted per item.

### 9.1 Built-in cheat codes, debug modes and launch switches

**No cheat codes, debug menu or command-line switches are known for the DOS version.** Nothing of the kind appears in the game's complete message text (extracted for this guide) or in any source consulted. The closest things are built-in features that players use like cheats:

| Feature | How | Effect | Tag |
|---|---|---|---|
| Keyboard macros | `Ctrl`+`F1`–`F10` to record/stop, F-key to replay | Automates any repeated action — the engine behind the grinding tricks below | **[Verified]** manual (via repo transcription); CRPG Addict used them to speed a fight with a high-HP foe |
| Fast time | Hold `Esc` on the map | Passes time quickly (healing, waiting) — but random encounters keep coming | **[Verified]** manual; CRPG Addict |
| Time without encounters | Hold `V` | One player found this passes time without triggering random encounters | **[Reported]** CRPG Addict |
| Restart with your Rangers | The game's own restart | Start the campaign over with the same characters, who keep levels, attributes and skills but lose their equipment. The exact menu path for the DOS build was not confirmed; neither Mogelpower nor the UHS hints give it. Mogelpower also describes a workaround for keeping items that relies on copying floppy disks; it was written for the disk versions and has not been tried on the DOS files. | **[Verified]** Mogelpower; CRPG Addict commenter |

### 9.2 Gameplay exploits and bugs

| Exploit | How it works | Tag / source |
|---|---|---|
| **Skill grinding by use** | Skills rise when used, and bought levels double in cost, so repeated use is the cheap route. The classic spot is the **sand dunes / hills south of Needles**: climb them over and over to push Climb very high. | **[Verified]** manual text; Mogelpower; CRPG Addict |
| **Macro-driven level grinding** | Skill use also earns experience. Record a macro that climbs the hill, replay it for hours, then Radio in — one player reports reaching extreme ranks (level 181). The rank table really does run past General into joke ranks up to "Supreme Jerk". | **[Reported]** CRPG Addict commenter (rank list verified from game text) |
| **Rubble-climbing XP** | In the basement under a Las Vegas casino (UHS calls it "Fargo's casino"; a Steam commenter recalling the original says Spade's) is an area of rubble you need a shovel or TNT to clear. Every Ranger with Climb automatically uses the skill, and earns experience, each time the party walks into it. Keep one Ranger, ideally an NPC, *without* Climb so the party never gets through. Then hold a movement key down and come back later to a large pile of XP. | **[Verified]** (UHS hints; a Steam guide commenter recalling the original) |
| Starting cash from throwaway Rangers | At the very start, create three Rangers, then make a fourth, hand all its equipment to the other three, delete it and create another. Repeat until nobody can carry more, then sell the lot at the Quartz shop. UHS says a couple of rounds buys bulletproof shirts and M17s for everyone and carries you to Needles. | **[Reported]** UHS hints |
| Gambling for money | Give a high-Luck Ranger the Gamble skill and train it at the Rail Nomads' gaming car. Once it reaches 6–8, play at Fat Freddy's casino in Las Vegas "to make a lot of money". | **[Reported]** UHS hints |
| Free skill point at rank 8 | Raise a cheap skill (Gamble is the usual choice) to rank 8, then buy one more rank at a library. The displayed cost wraps to 255, which the game treats as −1, so the purchase *adds* a skill point. Repeat with other skills, staying under 255. Described in 2020 by a Steam guide writer working from memory of the original (and by remaster players); not confirmed for DOS. | **[Reported]** |
| "Super loot bags" (Needles poker) | Win poker hands from an empty seat without looting the bags. Loot one bag, drop a junk item, then loot the second through the "Who wants the loot?" menu. The result reportedly includes top-tier gear plus a few corrupt items that can **crash the game**. Same single source, written from memory and flagged by its author as original-only. Save first if you try it. | **[Reported]** |
| Weapon-skill grinding on tough foes | Weapon skills rise fastest against hard targets; one player gained many levels by repeatedly firing at the Scorpitron. A GOG-forum tester adds that a weapon skill can only rise when the target's armour class is higher than your skill level. | **[Reported]** CRPG Addict; GOG forum (dtgreene) |
| Empty guns as clubs | Attacking with an empty (or jammed) gun makes it a melee weapon, using the gun's skill. The tester found roughly half the normal damage, plus a flat 3 per weapon-skill point, and Brawling's extra attacks apply. An emptied SMG with high skill and Brawling makes a usable club. A meson cannon still holding ammo can't be used this way. | **[Reported]** GOG forum (dtgreene's tests, 2020) |
| AT weapons ignore armour | LAW and RPG rockets ignore defence, so they suit high-armour, low-CON targets, and the AT Weapon skill rises faster than other weapon skills. | **[Reported]** GOG forum (dtgreene) |
| Needles howitzer | Loading shells into the working howitzer reportedly trains a skill (Demolition or AT Weapon — the reporter was unsure which). | **[Reported]** CRPG Addict commenter |
| **Desert healing** | Instead of paying a hospital or waiting indoors, walk around the open desert; each step passes more time there, so unconscious and lightly wounded Rangers recover quickly. Doesn't work on serious wounds or diseases. | **[Verified]** Mogelpower; CRPG Addict; manual (map scale vs. time) |
| Unconscious-party lifeline | Enemies don't target unconscious Rangers, and a fully unconscious party is not wiped unless someone is at least "serious" — characters wake, fire a few shots and drop again, which can win "lost" fights. | **[Reported]** CRPG Addict |
| **Explosives as master keys** | Passwords and keys are optional: TNT, plastic explosive or RPG/LAW rockets blast doors (including steel security doors and the Citadel's bronze gates) open. | **[Verified]** Mogelpower; CRPG Addict |
| Early Citadel raid | With enough anti-tank weapons the Guardian Citadel can be taken right after Quartz, giving power armor and energy weapons absurdly early. | **[Reported]** CRPG Addict commenter |
| Shop storage | Shops keep everything you sell and will sell it back, so a shop can serve as a stash (at a cost: you buy back at about twice what you were paid). | **[Reported]** CRPG Addict (two posts, same author) |
| Ag Center prices | The Agricultural Center store pays unusually well for fruit and jewelry — an early cash source (enough for the $500 Highpool engine). | **[Reported]** CRPG Addict and commenter |
| Gambling is a pure skill roll | There is no mini-game; outcome depends only on Gamble skill, so a high-Gamble Ranger turns the casinos (Rail Nomads casino car, Spade's in Vegas) into a money source. | **[Reported]** CRPG Addict |
| **Cloning your Rangers** | In the Sleeper Base, a Ranger with Clone Tech can make clone fluid and grow a clone of a party member. The clone keeps the original's skills, level and rank and can join as an extra party member — fill the three NPC slots with copies of your best Ranger. | **[Verified]** game text (clone pods, "Release clone", "No room in roster for clone"); behaviour **[Reported]** CRPG Addict |
| Onyx-ring double-cross | Take the onyx ring from a Guardian and give it to Fat Freddy as "proof" that you killed Brygo — keeping Brygo alive. | **[Verified]** game text; remaster journal |
| Killing-blow experience | Experience goes only to the Ranger who lands the kill, so you can deliberately feed kills to one character. (A C64 commenter's claim that melee kills give double XP is unconfirmed.) | **[Reported]** CRPG Addict (two posts, same author) |
| NPC refusals | NPCs sometimes refuse an order; simply repeat it until they comply. | **[Reported]** CRPG Addict |
| **Reload-prompt trap (bug)** | When you activate ammo, any answer other than `N` counts as "yes" — you reload and lose the clip in the gun. Answer deliberately. | **[Reported]** CRPG Addict commenter |
| Failed Bomb Disarm | A failed disarm can kill people next to the bomb — including Felicia. Use Ugly's code if you are not confident. | **[Reported]** CRPG Addict commenter |
| Dupe by disk-swapping (8-bit versions only) | On Apple II/C64, re-loot Ugly's safe or the Needles ammo bunker by inserting a copy of the game disk before answering "Enter new location?", then saving back to the original disk. **Does not translate to the DOS version**, which keeps the party and world in the same `GAME1`/`GAME2` files; no DOS equivalent was found. | **[Verified]** for C64/Apple (C64-Wiki; Mogelpower) |

### 9.3 Save and file tricks

**The death rewind (from the manual).** The game writes changes to disk when you save *or* when you enter a new location. So if a Ranger dies: **do not save and do not step onto a new map**. Quit/restart (in DOSBox, just close the emulator) and you resume from the last save or map transition with the Ranger alive — losing anything gained since. **[Verified]** manual; C64-Wiki ("kept alive by a Reset"); UHS, which notes that the IBM version autosaves on every change of location.

**Back up your saves.** The DOS game keeps its whole state in two files in the game folder, **`GAME1`** and **`GAME2`**; it loads whichever was written more recently. Copy both to another folder before risky fights, one-way doors or irreversible choices, and copy them back to restore. Copy them as a pair. **[Verified]** repo RE notes (file format); CRPG Addict and commenters (backup practice).

**Re-roll freely at creation.** There is no limit on re-rolls. Each attribute is a fair 3d6, so very high rolls are rare but not impossible; one player re-rolled about 250 times for four strong characters. Aim for IQ first. **[Verified]** manual; repo trainer statistics; CRPG Addict.

**DOSBox speed.** DOSBox's own `Ctrl`+`F11` / `Ctrl`+`F12` lower/raise emulated CPU speed. Raising it makes walking, text and macro playback faster; the game is turn-based, so it does not make fights harder. **[Verified]** DOSBox documentation (emulator feature, not a game cheat).

**Answering the paragraph book (copy-protection answer key).** The book mixes real paragraphs with decoys written to catch people reading ahead. Real codes are in §7.1. Known decoys:

| Decoy (in the book) | Real |
|---|---|
| Hideout note TYRANNOSAURUS / AZRAEL, or THANATOS → MORS | THANATOS (old) → **KAPUT** |
| Head Crusher's LADYBUG or LIZARD | **CATERPILLAR** |
| Crumb's PHOENIX or CLOVER | **KESTREL** |
| Charmaine's BUZZARD or PASTEL | **DIPSTICK** |
| Bartender's "HOTSPUR or FALSTAFF" | **CRETIAN or PROTEUS** |
| Bracelets: Hewey 13, Dewey 27, Louie 99 | Hewey **11**, Dewey **16**, Louie **27** → safe **11-16-27** |
| Ugly's bomb code 31-17-54-07-99 | **11-27-57-04-30** |
| Launch code MORTAR or ATOM | **MOTEKIM** |
| TRAITOR, THERMODYNAMISM, GWCD | not used anywhere |
| The Mars / Phobos / Serpioid storyline, Finster's "sister", "Love Slave in Santa Fe", the long-dead Hobo, the clan list with the "Hiders" | not part of the game |

Several decoy words (LADYBUG, LIZARD, BUZZARD, PASTEL, PHOENIX, CLOVER) are recognised by the game itself at the places where the real password is asked — using them will not get you in.

**[Verified]** — the real codes are confirmed by the game's own message text (the remastered edition's data carries the original 1988 message set and marks which paragraphs are actually shown), and several by C64-Wiki, Mogelpower and CRPG Addict.

For direct memory/save editing, see the [Wasteland trainer](../WastelandTrainer/README.md).

---

## 10. Sources

**Confidence legend:** **[Verified]** = two independent sources, or this repo's own binary/RE evidence; **[Reported]** = a single source. Damage tables and anything marked "reported" in the walkthrough come from a single community source.

**This repo**

- [`WastelandTrainer/docs/Wasteland-Reverse-Engineering.md`](../WastelandTrainer/docs/Wasteland-Reverse-Engineering.md) — save files `GAME1`/`GAME2`, character record, item and skill ids decoded from `WL.EXE`.
- [`WastelandTrainer/README.md`](../WastelandTrainer/README.md) — create-screen roll statistics (3d6 model).
- `WastelandTrainer/src/WastelandTrainer/Game/ItemCatalog.cs`, `SkillBook.cs` — item names from `WL.EXE`; damage values from the Wasteland Wiki tables.
- `WastelandTrainer/docs/Wasteland-Strategy-Guide.md` (earlier AI-written guide) — used only for the manual's control keys and skill table; its overworld sketch and generic walkthrough were not used.
- Generated cluebook `cluebooks/Wasteland-cluebook.html` — checked and largely **not** used (see errors below).

**Game data**

- The complete original message set of Wasteland (every map's messages, the paragraph book with its decoys, the manual text) as shipped inside *Wasteland Remastered*'s Unity data (`sharedassets0.assets`, `resources.assets`), together with the remaster's mission and password journal, which records how each quest is solved. Passwords, names, quest steps and quotations in this guide were checked against it.

**Web**

- Wikipedia, *Wasteland (video game)* — https://en.wikipedia.org/wiki/Wasteland_(video_game)
- The CRPG Addict, Wasteland series (2011) — https://crpgaddict.blogspot.com/search/label/Wasteland (posts "Dry Bones Can Harm No One", "I Will Show You Fear in a Handful of Dust", "Breeding Lilacs out of the Dead Land", "Restless Nights…", "A Heap of Broken Images…", "Prison and Place and Reverberation", "We Who Were Living Are Now Dying", "Won!", "Final Rating"), including reader comments.
- Mogelpower.de solution by Felix Bühler and Rolf Ismar (German) — http://www.mogelpower.de/cheats/loesung.php?id=17997
- C64-Wiki, *Wasteland* — https://www.c64-wiki.com/wiki/Wasteland
- Universal Hint System (UHS), *Wasteland* hints — https://www.uhs-hints.com/uhsweb/wastelan. Used: the Temple of Blood chessboard route (…/wastelan/1081), the Base Cochise key placements, console order, IBM prompt bug and escape (…/2402, …/2426, …/2430, …/2450), the plasma coupler's locations (…/2389, …/1664, …/1683), toasters (…/144), saving (…/134), money (…/39, …/158) and the rubble-climbing experience trick (…/167).
- GOG forum, *Your opinion on Wasteland 1's approach to firearm balance* and *Wasteland 1: some results of attribute testing* (dtgreene, 01kipper and others, 2020) — damage dice, gun-as-club and armour findings: https://www.gog.com/forum/wasteland_series/your_opinion_on_wasteland_1s_approach_to_firearm_balance, https://www.gog.com/forum/wasteland_series/wasteland_1_some_results_of_attribute_testing
- Steam community guide *Secrets & Exploits* by B.O.B. (March 2020, written for the remaster largely from memory of the original), with reader comments — https://steamcommunity.com/sharedfiles/filedetails/?id=2014048528. Used only for the rank-8 skill-point and loot-bag reports and the Spade's Casino comment, all tagged [Reported] unless UHS agrees.
- kayahr/wastelib (file formats) — https://github.com/kayahr/wastelib
- DOSBox documentation for the cycle hotkeys — https://www.dosbox.com/wiki/

**Errors found in earlier repo material** (so readers of the old files are not misled):

- The generated cluebook calls Faran Brygo a "Machine Priest" to be stopped — he is the Vegas boss you *help*; the villain is the Cochise AI.
- It says Highpool's "water pipe leak" is fixed with Perception/tools — it is a water **purifier** that needs a new **engine**.
- It invents landmarks ("Agro-Bot", "Core Terminal", "Chubby's Shop") and puts the Sleeper Base *beneath* Las Vegas (it is north-east of the sewers). Its "Escape Pods" are real; the first version of this guide wrongly listed them as invented. The game text has "ESCAPE POD ACTIVATED", and the UHS hints place a pod by the Base Cochise station room.
- It places the Blackstar key in Darwin's lab (all four keys are in the Guardian Citadel) and the Mayor's daughter in the Savage Village (the hostages are in Quartz).
- Its "Metallurgy: dig silver in the Needles mine" note has no support in the game text.
- The older strategy guide's overworld sketch contradicts the game's own directions (e.g. it puts the starting towns in a row with Ranger Center), and its walkthrough deliberately avoids specifics.
- The trainer's skill reference gives minimum IQs that disagree with the manual table for several skills; both are reconciled in §4 above.
