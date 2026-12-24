# BattleTech: The Crescent Hawk's Inception — Clue Book & Strategy Guide

*Westwood Associates / Infocom, 1988 · Covers: IBM PC DOS version 1.03 under DOSBox / DOSBox-X (the build the [BattleTech trainer](../BattleTech1Trainer/README.md) targets)*

> **Spoiler levels.** Sections 1–4 are spoiler-light. Section 5 (Walkthrough) and the maps are full spoilers.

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

**Premise.** It is 3028. You are **Jason Youngblood**, a teenage cadet at the **Pacifica Training
School** on the Lyran Commonwealth world of Pacifica. Your father, **Jeremiah Youngblood**, is the
Citadel's Captain of Security and a former Kell Hound. Archon **Katrina Steiner** is visiting on her
way to her daughter Melissa's wedding. Partway through your 'Mech training, House Kurita (the
Draconis Combine) raids the planet, levels the Citadel, and your father is reported dead.

**Goal.** Escape the training grounds, reach the Starport, meet your father's old friend
**Rex Pearce**, recruit the scattered agents of the **Crescent Hawks** (Katrina's covert unit),
repair your father's damaged holodisk to learn a password, find the hidden **Star League cache**
of 'Mech parts your father was guarding, and use its HyperPulse Generator to signal Katrina for
extraction. The game ends when the DropShip arrives.

**What kind of game it is.** A small, linear RPG with two layers:

- an overhead **exploration/RPG layer** — walk (or ride) across Pacifica, enter buildings, take
  classes, shop, trade stocks, recruit and equip a party;
- a **turn-based tactical combat layer** — infantry skirmishes on foot or lance-scale 'Mech
  battles, with heat, ammunition, hit locations and an optional autopilot.

Expect roughly 10–20 hours, much of it in the training compound and the Starport. Combat is
frequent but rarely hard once you have a decent 'Mech or a good personal weapon; the endgame is a
keycard puzzle and a star-map puzzle.

**Version notes.**

| Item | Detail |
| :-- | :-- |
| Version covered | `BattleTech: The Crescent Hawk's Inception`, **Version 1.03**, © 1988 Infocom; program by Westwood Associates (strings in `BTECH.EXE`) |
| Graphics | Setup offers CGA / 64K EGA, Tandy 1000, 256K EGA/VGA, MCGA |
| Sound | PC speaker only |
| Other platforms | Commodore 64, Apple II, Amiga, Atari ST. The C64 version has extra enemy 'Mechs (Javelin, Spider), a different Pacifica map, a cache in a stone desert rather than on an island, and UrbanMechs that appear inside the Arena — do not mix C64 directions with the PC game. |
| Sequel | *BattleTech: The Crescent Hawks' Revenge* (1990, real-time tactics) |
| Title quirk | Packaging prints *Crescent Hawks'* in some places and *Crescent Hawk's* in others. |

**Running it today.** The game is not sold on GOG or Steam. With your own copy:

- Put all files from both disks in one directory and mount it in DOSBox / DOSBox-X.
- At the setup prompts choose **3. 256K EGA/VGA** and **3. Hard disk C:**. Saves then go to the
  hard-disk directory.
- Default DOSBox cycles are fine; the game is turn-based. Load times are the main annoyance on
  real hardware, not under DOSBox.
- The disks also carry a `$VERIFY.EXE` utility. On the Apple II, Infocom's reference card
  describes VERIFY as a check that your player disk is not damaged. The DOS utility is probably
  the same kind of disk check, not copy protection (unconfirmed). You don't need it to play.

**Copy protection.** Two manual-based checks, both answered from the printed manual (answer keys
in [§9.3](#93-save-and-file-tricks) and [§5.7](#57-the-star-league-cache)):

1. A **written quiz**, *"Identify this 'Mech part"*, using a cut-away drawing of a WSP-1A Wasp
   (manual page 13). One walkthrough says you must answer three questions. Another player
   reports the quiz comes back on every visit to the Training Center.
2. The cache's **Map Room** expects you to know the route on the manual's **star map** (page 14).

Some first-run boxes also carried a mail-in contest form: name the hidden 'Mech in the final
complex (the Phoenix Hawk LAM) and receive a Ral Partha miniature. It has no in-game effect.

---

## 2. Getting started

### 2.1 First screens

The game asks whether this is your first time playing and whether to load a saved game. Start new.
You begin in the **training compound** around the Citadel, in the south-east of the continent,
standing among these buildings:

| Building | What it is for |
| :-- | :-- |
| **'Mech Training Center** | The numbered training missions — the main plot track (Gunnery/Piloting) |
| **Citadel** | Ask to see Katrina; the **Hall of Legends** (museum, with hints); **combat classes** (Bow & Blade, Pistol, Rifle) |
| **ComStar station** | Your C-bill account and the **stock market** |
| **Barracks** | Sleep to pass time; later, the holodisk player in the ruins |
| **Lounge** | Social; a fellow cadet meets you here after mission 5 |
| **Weapon shop / Armor shop** | Personal weapons; personal armour and armour repair |
| **Mechit-Lube** | 'Mech repair, ammunition, the Speed Shop (upgrades) and a **Tech apprenticeship** |

### 2.2 Your character

Jason is the only character at the start. Each character has three **attributes** shown as bar
graphs in the lower-left window — **Body, Dexterity, Charisma** per the manual — plus **Armor** and
**Health**, and seven **skills**:

| Group | Skill | Used for |
| :-- | :-- | :-- |
| Combat | **Bow & Blade** | Knives, swords, VibroBlades, bows, crossbows |
| Combat | **Pistol** | Pistols and laser pistols |
| Combat | **Rifle** | Rifles, submachine guns, hand-held missile launchers |
| 'Mech | **Gunnery** | Hitting with 'Mech-mounted weapons |
| 'Mech | **Piloting** | Handling a 'Mech; needed to be a "qualified 'Mech pilot" |
| Other | **Medical** | Healing after combat (better with MedKits / Field Surgery Kits) |
| Other | **Tech** | Salvaging armour, heat sinks, weapons and scrap after 'Mech battles |

Each skill has five levels: **Unskilled → Amateur → Adequate → Good → Excellent**. Instructors
describe small-arms skill as *completely unskilled / an amateur / competent / a whiz / a grand
master*.

### 2.3 The first hour — a recommended order

1. **Pass the written quiz** at the Training Center (see [§9.3](#93-save-and-file-tricks)).
2. **Run training missions 1–2** to learn the movement and pick-up rules (see [§5.1](#51-the-training-compound)).
3. **Open a stock position** at ComStar and save first — the stock market is where most of your
   early money comes from (see [§4.5](#45-money)).
4. **Take one combat class a day** at the Citadel (Rifle first — it covers the hand-held missile
   launcher and the submachine gun).
5. **Buy a personal weapon and armour** before the invasion: an SRM launcher or Inferno plus a
   flak vest/suit is the usual recommendation.
6. **Sleep in the barracks** to pass time between missions — the course needs about a day to
   reset, and combat classes run once a day.

There is no character creation. Jason starts unskilled with about **50 C-bills** (reported by one
player). Your only "build" choices are which skills you pay to train and which 'Mech you take into
each training mission. For Jason, prioritise **Gunnery, Piloting and Rifle**.

> **Train combat skills before the invasion.** Two independent players report that Gunnery,
> Piloting and the small-arms skills rise from training missions, *even failed ones*. One of them
> also reports that these skills stop improving once the Kuritans invade. Medical and Tech can be
> raised about **one level** by a hospital seminar or a Mechit-Lube apprenticeship, and no further
> (*"We've already trained you as high as we can"* / *"You already know all that you can learn
> from a seminar"*). Leave those two roles to the Crescent Hawk agents you recruit later.

---

## 3. Controls

The PC version is keyboard-only. I could not find a scan of the IBM reference card. The bindings
below come from the manual, the game's own prompts, a blog that documents the keyboard version,
and Infocom's **Apple II** reference card, which uses the same scheme. Keys that only the Apple II
card documents are marked *(Apple II card)*.

### 3.1 Exploration

| Key | Action |
| :-- | :-- |
| Numeric keypad `8` `2` `4` `6` | Move north / south / west / east |
| Numeric keypad `7` `9` `1` `3` | Move north-west / north-east / south-west / south-east |
| `W` `D` `X` `A`, `E` `C` `Z` `Q` | Same eight directions on the letter keys around `S` *(Apple II card)* |
| `Space` | Open the **Main Menu** (when not in combat and no other window is open) |
| `8` / `2`, arrow keys, or `W` / `X` | Move a menu highlight up / down |
| `Space` or `Enter` | Select a menu item / confirm |
| `Y` / `N`, or `A` / `D` then `Enter` | Answer a Yes/No prompt *(Apple II card)* |
| Any key | Continue past a text or information screen |
| Walk into a doorway | Enter a building (*"Will you enter the …?"*) |

The first highlighted item in a menu is just where the cursor starts; it is not a hint (Apple II
card).

### 3.2 Main Menu (`Space`)

| Item | Notes |
| :-- | :-- |
| Return to game | Close the menu |
| Change game settings | **Change movement rate** (one / two / four steps per key press), **Set combat speed** (Fastest … Slowest, or Keypress to pause after every action), **Turn sound on/off**, **Change outtake frequency** (the little animated cut-ins), **Quit game** |
| Allocate men in 'Mechs | Assign a **pilot** and a **rider** to each 'Mech, or leave men on foot. Appears once you own a 'Mech. |
| Inspect Character | Health, armour, weapon, skills and kits; also lets you inspect a 'Mech |
| Heal Characters | Rest while your best medic treats the wounded (has a cool-down: *"Your characters need more time to recover"*) |
| Load Game / Save Game | Six slots, *One*–*Six* |
| Show Overhead Map | Large-scale map of areas you have visited; arrow keys scroll, `Space` exits |

### 3.3 Combat

At the start of a fight you choose: fight or flee, whether **the computer fights for you**, combat
messages (**Verbose / Brief / None**) and whether to see combat graphics. If the autopilot is
losing, press `Space` to take over at the start of the next round.

| Command | Infantry | 'Mech | What it does |
| :-- | :--: | :--: | :-- |
| Move | ✔ | — | Move a man up to his movement points |
| Walk | — | ✔ | Normal 'Mech movement, least heat |
| Run | — | ✔ | Farther, more heat; harder to hit but your own aim suffers |
| Jump | — | ✔ | Needs jump jets; crosses rough terrain; lots of heat; still usable when heat blocks walking |
| Clear Moves | ✔ | ✔ | Cancel this unit's queued movement |
| Use Weapon(s) | ✔ | ✔ | Pick a weapon (men carry one), then *Target here* / *Next enemy* |
| Kick | — | ✔ | Physical attack on an adjacent enemy; no weapon heat. Impossible with damaged hips. |
| Computer | ✔ | ✔ | Let the AI enter this unit's orders for the round |
| Scan Unit | ✔ | ✔ | Scan friends or enemies; *Detail Scan* shows a 'Mech's armour, structure, heat and weapons |
| Next Unit | ✔ | ✔ | Give orders to the next member of your group |
| Flee | ✔ | ✔ | Try to break off — not always successful |
| Begin Fight | ✔ | ✔ | Execute the round |

Movement uses a cursor: the game plots the shortest path (shown as arrows). Moves beyond your
remaining points carry over to next round. You can zig-zag by issuing several short legs.

---

## 4. How the game works

### 4.1 Time

Time passes as you move and act. Training missions need about a day to reset between attempts;
combat classes run once a day (*"The next courses won't be offered until tomorrow"*). Sleeping in
the barracks advances the clock. A few story events only happen at a set time — notably the
Kuritan inauguration party in the Starport, which happens **at night**.

### 4.2 Characters and the party

- The party is **Jason, Rex Pearce, and whichever Crescent Hawk agents you find**. A period
  walkthrough notes you will end up with four to six people, and four is enough to win.
- **If Jason or Rex dies, the game is over** (*"… has died. You cannot finish the game without
  him."*). Rex's retinal scan opens the cache.
- Each 'Mech carries a **pilot** and one **rider**. Only a *qualified 'Mech pilot* (trained
  Piloting) can drive. Unpiloted 'Mechs must be abandoned when you move on.
- **Double agents.** At least one recruit may be a Kurita spy. The game drops hints on the Inspect
  screen and when assigning pilots: *"You don't like the way he's acting. He makes you uneasy."*,
  *"… looks very suspicious to you."*, *"Something about … makes you uneasy about putting him in a
  'Mech cockpit."* A spy put in a cockpit will turn his guns on you; a spy left **on foot** in
  combat gets exposed (*"the Dracos didn't shoot at him at all"*) and Rex deals with him.

### 4.3 Personal combat

- Men fight with **one weapon** each; the matching combat skill (Bow & Blade, Pistol or Rifle)
  sets accuracy. A man also wears one suit of armour, so **buying a new weapon or suit replaces the
  one he has**. One player ended up swapping gear by accident this way. You can also hand
  weapons and armour between party members (*"Give … to:"*) or drop them.
- **Armour** has protective points that are depleted by hits and repaired (for C-bills) at an
  armour shop. Heavier suits protect more but reduce mobility; the black-market **ablative** suit
  stops lasers completely and nothing else.
- After winning a ground fight you loot the bodies: *"You dig through the soldiers' pockets and
  find … C-bills in cash, and confiscate their weapons."* You may swap your weapon for a better
  one found on the field.
- A 'Mech that walks over an enemy soldier kills him (*"… is squashed underfoot."*).

### 4.4 'Mech combat

| Rule | Detail |
| :-- | :-- |
| Heat | Firing, running and especially jumping build heat. Too much heat slows or blocks movement and finally **shuts the 'Mech down**. Standing in **water** cools you; the manual notes thrifty pilots cool off this way instead of replacing heat sinks. Lasers and PPCs are the hot weapons. |
| Ammunition | Lasers and PPCs never run out. Autocannons, machine guns and missiles have ammo counts; reloads are bought per weapon at a Mechit-Lube. |
| Hit locations | Head, centre torso, left/right torso, left/right arm, left/right leg, and three **rear** torso locations. Rear armour is thin — keep your front to the enemy. |
| Damage effects | Damaged sensors impair accuracy; destroyed sensors stop the 'Mech firing at all. Leg damage limits movement. Damaged hips prevent kicking. Engine, gyro and sensor damage cannot be fixed at every facility (*"Our facility doesn't have the equipment …"*). Players disagree on whether critical hits can be repaired at all, and on whether a damaged engine actually slows you. |
| Range | Weapons report Short / Med / Long range bands. |
| Moving targets | The more you move, the harder you are to hit — and the worse you shoot. Forest gives cover (thicker is better); open ground is fast but exposed. |
| Pilots eject | A destroyed 'Mech's crew may eject (*"Men eject!"*). |
| Autopilot | *Computer* picks a target, closes and fires everything. Fine against weak opposition; take manual control for hard fights. |

**After a 'Mech battle** your best technician inspects the wrecks:

| Tech skill (rising) | What he can strip from enemy 'Mechs |
| :-- | :-- |
| Low | Armour |
| | Armour and heat sinks |
| | Armour, heat sinks and weapons |
| High | Armour, heat sinks, weapons and structure |

He also *"scrounge[s] together … C-bills worth of scrap metal"* from each destroyed 'Mech. If a
party member is a **qualified pilot without a 'Mech**, you are offered the chance to **salvage a
whole wreck** for him (not every wreck is salvageable). Per one source, captured 'Mechs often
carry damage that cannot be repaired.

### 4.5 Money

The currency is the **C-bill**, held in your ComStar account (shops debit it directly).

| Source | How it works |
| :-- | :-- |
| **Allowance** | While you are enrolled at the school an allowance is credited to your account. Three sources give it as **15 C-bills** per payment, arriving at irregular intervals. It seems to depend on where you stand and can stall until you do something such as take a class (see [§9.2](#92-gameplay-exploits-and-bugs)). |
| **Stock market** | At any ComStar terminal: buy or sell **DefHes** (Defiance Industries of Hesperus), **NasDiv** (Nashan Diversified) and **BakPhar** (Baker Pharmaceuticals). By far the biggest early income. |
| **Arena** (Starport) | Win a duel for a cash prize (details in [§5.3](#53-the-starport)). |
| **Looting** | Cash and weapons from defeated soldiers. |
| **Scrap** | Your technician sells scrap from destroyed 'Mechs. |

The in-game prospectuses describe the three stocks as follows (paraphrased):

| Symbol | Company | Profile |
| :-- | :-- | :-- |
| **DefHes** | Defiance Industries of Hesperus | Largest 'Mech maker in the Commonwealth; consistent growth, exceptional stability |
| **NasDiv** | Nashan Diversified | Huge share of the computer market; good profit potential but government fines add risk |
| **BakPhar** | Baker Pharmaceuticals | In trouble and being circled by Nashan; new ventures will either pay off hugely or bankrupt it. For "spare" cash only. |

How they behave in play: two players describe DefHes and NasDiv as slow, steady growers. CRPG
Addict describes BakPhar as roughly a coin flip each price update, gaining or losing about half
its value. One reader comment says prices update on the same clock as the allowance.

Walkthroughs aim for a few hundred thousand C-bills (one cites ~350,000, another player had about
half a million) by the time you reach the Starport. Speed Shop upgrades alone cost 10,400–17,600
each.

### 4.6 Healing

The medic who is best qualified treats the wounded when you choose **Heal Characters**; even an
untrained man can give minor first aid. Treatment improves with skill and supplies:

| Treatment level | Supplies used |
| :-- | :-- |
| First Aid | Torn cloth strips |
| Advanced First Aid | MedKit |
| Field Surgery | Field Surgery Kit |
| Hospital Surgery | Hospital facilities |

Only someone trained in first aid gets the full benefit of a **MedKit**; only a skilled doctor can
use a **Field Surgery Kit**. Hospitals heal for a flat fee and can rent you a doctor
(*Trainee, Intern, Physician, Hack surgeon, Full surgeon, Specialist, Neurosurgeon*, priced by
calibre).

### 4.7 Repairs (Mechit-Lube)

| Repair | Price |
| :-- | :-- |
| Armour | Quoted per lost armour point |
| Internal structure | Quoted per job — must be repaired before weapons or heat sinks can be remounted |
| Heat sinks | **800 C-bills each** ("special this month") |
| Weapons | **300 C-bills per item** |
| Actuators | **200 C-bills** for all of them |
| Ammunition | A fixed price per reload, per weapon; capped at the weapon's capacity |

If you run short of cash, the shop repairs as much as you can afford. Personal armour is repaired
at armour shops, also priced by lost points.

### 4.8 Random encounters

Travelling the countryside triggers fights (*"Attacking force: … 'Mech, … human. Engage in
combat?"*). One source notes that encounter strength scales with your party — travel with several
'Mechs and you meet 'Mechs; on foot you mostly meet infantry. Walking around in your Lyran
uniform in occupied towns draws trouble; **civilian clothes** from the Starport's clothing store
make you blend in.

---

## 5. Walkthrough

> Full spoilers from here on.

### 5.1 The training compound

**The written quiz.** When you sign up for a mission you must identify parts on a Wasp diagram.
One walkthrough says it asks three questions. One player says it repeats on every visit. Fail and
you are sent away to study (answers in [§9.3](#93-save-and-file-tricks)).

**Training missions.** At the Training Center you pick a 'Mech from **Locust, Wasp or
Chameleon** for each mission. Failed missions can be repeated after the course is reset. Every
attempt, **pass or fail**, trains Gunnery and Piloting, and the compound is the only place those
skills grow (see [§9.2](#92-gameplay-exploits-and-bugs)). Take your time here.

| # | Objective (from the briefings) | Best 'Mech |
| :-: | :-- | :-- |
| 1 | Walk to the far south-east corner of the training ground and back; judged on time. Forest and water slow you. | **Locust** (fastest). One walkthrough's route: east, south through the forest clearing, south-east to the lake, then back west avoiding water and north-west home. |
| 2 | Find a piece of rubble somewhere on the field and bring it back; no time limit. | **Wasp** or **Chameleon** — the Locust has no hands (*"You realize your Locust has no hands and can't pick it up"*). |
| 3 | Destroy a stationary, unarmed Locust shell. | **Chameleon** — its firepower finishes fastest; watch its heat. Standing still improves your aim. |
| 4 | Destroy a group of armed labour robots. | Any; kill the best-armed ones first. |
| 5 | One-on-one duel against a remote-controlled Locust with your **combat computer disabled**. Win while still standing. | Chameleon or a well-handled Wasp. Afterwards fellow cadet **Rick Atlas** invites you to the **Lounge**. |
| 6 | "Your toughest test yet" — several 'Mechs at once. | Chameleon. |
| 7 | Reported as three Locusts; move north-east into the forest so they come at you one at a time. | Chameleon. |

**The Lounge.** After mission 5, visit the Lounge. Rick sees off a drunk technician and hands you a
small electronic device, telling you *"you'll know when you need to."* The text never names it.
After the Citadel falls, the overland map shows an **arrow pointing towards the Starport**. CRPG
Addict credits Rick's device for that arrow, and C64-Wiki's solution says to follow it. (The
electronics store later mentions "your mapper", so it may also count as a terrain mapper;
unconfirmed.)

**The Hall of Legends** (Citadel) contains the game's best early hints: Dr. **Edward Tellhim**,
a brilliant, eccentric scientist who "retired somewhere north on Pacifica"; your father's
**Phoenix Hawk LAM**; and the **Battle of Mallory's World**, where the Kell Hounds hid in the trees
while Jeremiah's LAM drove the Kuritans off.

**The barracks dream.** Sleep after a successful mission and you may dream of a House Marik
raid on the Citadel. It is only a dream — you wake to a summons to the Training Center.

**Before the invasion.** The raid comes **during a training mission, at random** — usually around
the 6th–8th mission (sources disagree). Before mission 6:

- Have your money working in stocks, and **save**.
- Buy a personal weapon (SRM launcher or Inferno) and armour.
- Get Gunnery, Piloting and your small-arms skills as high as you can. One player reports they are
  frozen once the invasion happens.
- Withdraw enough cash to train your future recruits. You can pay for a seminar or apprenticeship
  for them later.

### 5.2 The invasion and escape

During the raid mission, real Kurita 'Mechs — **Jenners** — attack: *"They're trying to actually
kill you! This is no training mission! … They broke down the southeast wall!"* The Citadel is
destroyed. Do not try to win this fight; get out.

Reported escape options:

- **Locust:** take the Locust on what turns out to be the raid mission and run **west** off the
  training ground as soon as the forcefields fail.
- **Chameleon:** fall back into the building when attacked and leave west after the walls come
  down. *The Electronic Gamer* (1989) instead keeps out of range of the Kurita 'Mechs until
  the Citadel falls, then makes for the north-west city gate and slips out by the alleyway just north
  of the Training Building once the fence is down. One source states that if you escape
  *without destroying the Jenners* you keep the 50-ton Chameleon — the only medium 'Mech you can own.

Either way, the story then sends you towards the **Starport**, north-north-west of the Citadel on
the manual's map. One walkthrough's route out of the training ground is "north, then west, then
north-west", alternating jumps and runs in the Chameleon. Follow the arrow on the overland map.
Save as soon as you are clear. One blogger lost his 'Mech in the raid, fled on foot, and was then
killed by five soldiers with swords on the way. Good personal armour and a weapon matter here.

### 5.3 The Starport

The Starport is neutral-but-occupied ground. 'Mechs are not allowed inside: you leave them in the
**parking garage** and pay on the way out (the garage will not park a Kurita 'Mech).

| Building | Use |
| :-- | :-- |
| **Clothing store** | Buy **civilian clothes** (reported at 35 C-bills). Do this first. |
| **ComStar** | Your account and stocks, as before. |
| **Weapon shop / Armor shop** | As in the compound. |
| **Mechit-Lube** | Repairs, ammo, Speed Shop, apprenticeship, and possibly a hidden Crescent Hawk **technician** (see [§5.4](#54-recruiting-the-crescent-hawks)). |
| **Hospital** | Healing, medical seminar, MedKits and Field Surgery Kits, and *Search medical records*, which can turn up a Crescent Hawk doctor once Rex is with you. |
| **Frob's Electronics** | **Holodisk players** (reported 7,000) and **terrain mappers** (6,000). |
| **Theater** | A cheap "adventure holo" — flavour only. |
| **Arena** | 'Mech duels for money; rent an Arena 'Mech or risk your own. |
| **Inaugural Hall** | The Kuritan government's inauguration party — where you meet Rex. |

**Arena details.** Renting costs 50 C-bills plus a 200 C-bill security deposit, charged up front.
A win pays **500 C-bills** and the deposit goes to repairs, so the net gain is about 250 — which is
why walkthroughs quote "250 per win". **If your own 'Mech is destroyed in the Arena it is lost
forever.** For the Arena-theft trick see [§9.2](#92-gameplay-exploits-and-bugs) — but do not use
it until you have finished everything in the Starport.

**Meeting Rex Pearce.**

1. In your Lyran uniform you can only peek into the Inaugural Hall. **Change into civilian
   clothes**, go back, and ask a worker: the inauguration is **tonight** and all dignitaries must
   attend.
2. **Save**, let time pass, and return at night. You slip in, are "escorted out" by a large man —
   who turns out to be **Rex Pearce**, a Crescent Hawk and old friend of your father.
3. Rex gives you your father's box. Your retinal scan opens it: a **biochip** and a **holodisk**.
   Rex explains the mission — recruit the Crescent Hawk agents left behind, find Jeremiah's
   Star League cache of 'Mech parts, and signal Katrina with the homing device you will find
   there. He warns that some agents may be Kurita double agents, and that one agent is in prison.
4. Kuritan soldiers attack the alley and shoot the box out of your hands — this is how the
   holodisk gets damaged. Win the firefight.
5. Rex has a new **25-ton Commando** waiting in the parking garage.

### 5.4 Recruiting the Crescent Hawks

Agents hide in the **hospitals** and **Mechit-Lubes** of Pacifica's towns, plus one in the
**jail**. Their names come from a fixed pool and differ between games, and so does the identity
of the Kurita spy. A given town may have no agent, so check every hospital and Mechit-Lube you
pass, always with Rex in the party.

| Where | How | Notes |
| :-- | :-- | :-- |
| **A hospital** | Bring Rex and choose *Search medical records* (ask about Jeremiah). A doctor recognises Rex and joins. | Your **doctor**. One walkthrough finds one in the mayor's town (see below). |
| **A Mechit-Lube** | Visit with Rex (one guide says to *Talk* and ask to *Apprentice*); a technician recognises him and joins. | Your **technician**. |
| **The jail** (Pacifica Internment Center) | Ask the jailkeeper about Rex's "friend", claiming to be his brother. Show him the Crescent Hawk holocard; Rex knocks out the jailer and you break him out. | A **MechWarrior**. His 'Mech is in the **impound lot**, and you are offered the chance to run for it. |

**Finding the towns.** No road links the towns, so you cross open country. These routes come from
classicgaming.cc, with the directions cross-checked against other walkthroughs:

| Town | Route | Notes |
| :-- | :-- | :-- |
| **Jail town** | From the Starport's **north-east corner**, head east and slightly north, past a large field of rocks. | The jail is in the town's south-west corner. Three other guides also put it north-east of the Starport. |
| **Mayor's town** | From the Citadel ruins go north until you are about halfway to the Starport, then go due west. | The mayor's house is in the town's south-west corner. Its hospital can hold the doctor. Another guide calls it "south-west of the Starport". |
| Further towns | Classicgaming.cc then visits a string of towns to the south-west, west and north-west. One has a theatre, one lies near Tellhim's hut, and one has a ComStar station in its north-east corner. | Check each hospital and Mechit-Lube. |

**Jail warnings — save before you go in.**

- Go **in civilian clothes**. A jailer who recognises the Lyran uniform has you executed.
- **Never go back after the jailbreak** — you will be recognised and executed.
- If a recruit already in your party is the double agent, he can betray you **inside the jail**,
  which is instant death. Reload and expose him first.

**The impound lot.** Try the parked 'Mechs one by one until one starts (*"… but this 'Mech refuses
to start"*); the game's text has you leave with a **Stinger**, whose medium laser covers the rest
of the escape.

**Exposing the spy.** Keep each new recruit **on foot** for a few fights rather than in a cockpit.
The game will tell you when the Kuritans refuse to shoot at someone, and Rex settles it. If the
freed prisoner turns out to be the traitor, one walkthrough suggests reloading from before the
jailbreak. In CRPG Addict's game the spy was flagged as suspicious the moment he joined and
turned on the party in the very next fight.

### 5.5 Viewing the holodisk

You need a holodisk player. Three ways:

1. **The ruined Citadel barracks.** Your old player survived the raid. Rex waits outside.
2. **The mayor's house** in a small town west of the road between the Citadel and the Starport
   (route in [§5.4](#54-recruiting-the-crescent-hawks)). Jason picks
   the lock and watches the disk on the mayor's player; the mayor comes home and you escape in a
   comic scene. Sometimes the mayor has a new security system you cannot pick.
3. **Buy a portable player** at Frob's Electronics (reported 7,000 C-bills). Frob's is sometimes
   sold out.

The message cuts out before the password. Rex adds that Jeremiah's last signal came from the
**north-west**, and suggests finding Dr. Tellhim to repair the disk.

> **You must view the damaged disk before Tellhim's hut will appear on the map.** Two separate
> walkthroughs warn that otherwise the hut never appears.

### 5.6 Dr. Tellhim's hut

**Where:** on the north-west coast. On the manual's Pacifica map grid it is around **47.60–49.20
(north–south) × 36.40 (west–east)** (see [§6](#6-maps)).

**Who to bring:** Rex, your **technician** and your **doctor**. Sarna's write-up says the tech and
doctor need *Excellent* skill. CRPG Addict paid for extra Medical and Tech training for his
recruits to get past the questions, but could not tell whether *Excellent* was really required.
Bring the recruited agents, and train them a level if you can.

**What happens:**

1. A giant holographic face bars the way: *"Answer and be accepted, fail and be dissected."*
2. **Question 1 — mechanics.** Your technician answers. If no one can, machine-gun barrels slide
   out of the walls and you are thrown out.
3. A trap floor drops you a level. **Question 2 — biochemistry and neurology.** Your doctor answers.
4. **Question 3 — tactics at the Battle of Mallory's World.** Rex answers from first-hand
   experience.
5. The face demands to know where your father is. Jason loses his temper and empties a machine gun
   into it. The face is Tellhim in make-up; the gauntlet exists to scare off salesmen.
6. Tellhim repairs the holodisk. You watch the rest of the message and **learn the password**.
   He tells you the cache is in a cave **just south-east of here** — on a small island.

### 5.7 The Star League cache

**Where:** a cave on a small island south-east of the hut — around **55.60 × 39.60** on the
manual's map grid. You need Rex (retinal scan) and the password.

**Entrance.** Rex's eye opens the panel; you type the password; the door opens. A note from your
father is pinned to the wall: *each door needs a red, blue and yellow code, each terminal imprints a
single code, no code is re-used, and the card holds one code of each colour at a time.* He also
says to use the map he gave you in the Map Room. **Take the code key** from the table.

**The keycard doors.** Walk into a **Security Terminal** to imprint its code onto the key. Each
terminal holds one numbered code of one colour; a new code of a colour overwrites the old one, and a
terminal cannot be used twice. Open the eleven doors **A → K** with these combinations:

| Door | Red | Blue | Yellow |
| :--: | --: | --: | --: |
| A | 1 | 3 | 5 |
| B | 2 | 7 | 18 |
| C | 15 | 14 | 11 |
| D | 13 | 31 | 4 |
| E | 25 | 33 | 10 |
| F | 28 | 24 | 16 |
| G | 29 | 12 | 6 |
| H | 20 | 27 | 22 |
| I | 17 | 19 | 26 |
| J | 8 | 9 | 21 |
| K | 30 | 23 | 32 |

The 33 codes use each number from 1 to 33 exactly once, matching the note's "no code is re-used".
Wrong colours give *"Incorrect RED/BLUE/YELLOW code."* A door only says which colour is wrong,
never which code it wants. That is why players without this table report an hour of trial and
error. CRPG Addict counted ten doors on his route, while the walkthroughs list eleven, so you may
not need every one. If a terminal says its power is off, keep exploring; power comes later in the
sequence. There are no random encounters inside the cache. **Save after each door.**

Along the way:

- **A secret passage** (*"Part of the hallway here crumbles away …"*) leads to your father's
  **Phoenix Hawk LAM**. Plug the biochip into the empty socket; the computer greets you as
  Jeremiah. You cannot pilot it, but it is the first hint that he may be alive.
- Boxes of **'Mech gyros** mean you are close. A **ladder** leads down to the huge storeroom:
  *"Congratulations! You have found the hidden Star League cache."* You must find this before you
  can radio Katrina.

**The Map Room.** A hole with a ladder leads down to a huge map painted on the floor. **You cannot
save inside the Map Room**, so save just before.

Walk onto these **seven worlds, in this order**, touching no others:

| Order | World |
| :-: | :-- |
| 1 | **PESHT** (north-east corner) |
| 2 | **BENJAMIN** |
| 3 | **SKYE** |
| 4 | **SUMMER** |
| 5 | **RYERSON** |
| 6 | **KATHIL** |
| 7 | **ACHERNAR** |

These are exactly the seven worlds under the green streak on the manual's star map (page 14),
in order along it. Bumping into a world on the floor map lights it up; one player describes the
worlds turning into squares until the floor matches the manual's map. Then use the **control
panel on the west wall**: *"Password accepted. WHITE code installed."*

**Power and the transmitter.** Climb back up. In the **power room**, use the control panel on the
west side of the large room to switch on the HyperPulse Generator's power. Then go to the
**HyperPulse Generator** room (stairs in the north-west corner) and trigger it.

**Ending.** Katrina acknowledges and a DropShip lands west of the cache. She offers you a
lieutenant's commission; Jason declines, convinced his father is alive and a prisoner of House
Kurita. Katrina lets you, Rex and the others operate as an independent unit — the **Crescent
Hawks** — setting up the sequel.

---

## 6. Maps

**No verified maps are included.** This repository has no decoded map files for this game (the
`.MTP` map format has not been decoded), and the "map" diagram in the trainer's own strategy guide
places the Citadel and the Starport in the wrong corners of the continent, so it is not reused here.

The authoritative map is the **Pacifica map on page 6 of the game manual**, a grid labelled with
numbers rather than letters: **44.40 → 66.80 from north to south** (rows) and **31.60 → 52.40 from
west to east** (columns). The table below reads key places off that map or quotes walkthrough
coordinates in the same grid:

| Place | Grid (N–S × W–E) | Direction | Source |
| :-- | :-- | :-- | :-- |
| **Citadel** / training compound (start) | ≈ 62.00 × 49.20–50.80 | South-east of the continent | Manual map label |
| **Starport** | ≈ 55.60 × 46.00 | North-north-west of the Citadel | Manual map label |
| **Jail town** | — | East and slightly north of the Starport's north-east corner, past a rock field | Four walkthroughs agree on north-east |
| **Mayor's town** | — | Due west of the point halfway between the Citadel and the Starport (so south-west of the Starport) | Two walkthroughs |
| **Dr. Tellhim's hut** | ≈ 47.60–49.20 × 36.40 | North-west coast | Two walkthroughs |
| **Star League cache** | ≈ 55.60 × 39.60 | Small island, south(-east) of the hut | Two walkthroughs; hut script says "just southeast of here" |

In-game, **Show Overhead Map** (Main Menu) displays every area you have already visited.

The manual's **star map** (page 14, Successor States c. 3025) is the Map Room key: the seven
worlds under its green streak are listed in [§5.7](#57-the-star-league-cache).

---

## 7. Reference

### 7.1 BattleMechs

| 'Mech | Tons | Walk / Run / Jump | Heat sinks | Armour | Weapons | Where you meet it |
| :-- | --: | :-- | --: | --: | :-- | :-- |
| **LCT-1V Locust** | 20 | 8 / 12 / — | 10 | 64 | Medium laser (centre torso), 2 machine guns (arms) | Training; the Arena's rental 'Mech. No hands. |
| **WSP-1A Wasp** | 20 | 6 / 9 / 180 m | 10 | 48 | Medium laser (right arm), SRM-2 (left leg) | Training |
| **STG-3R Stinger** | 20 | 6 / 9 / 180 m | 10 | 48 | Medium laser (right arm), 2 machine guns (arms) | Jail impound lot |
| **COM-2D Commando** | 25 | 6 / 9 / — | 10 | 64 | SRM-6, SRM-4, medium laser (left arm) | Rex's gift |
| **Chameleon** | 50 | — | — | — | Laser-heavy training 'Mech; huge firepower, runs very hot; slowest of the three trainers | Training; possibly kept after the raid |
| **Jenner** | 35 | — | — | — | Medium lasers and SRMs (canon JR7-D: 4 medium lasers, SRM-4) | The Kuritan raid; reportedly almost impossible to salvage |
| **UrbanMech** | 30 | — | — | — | Autocannon/10 and small laser (canon UM-R60) | The Arena (opponent, and possibly the rental); Kuritan pursuers after an Arena theft |
| **Phoenix Hawk LAM** | — | — | — | — | — | Your father's, hidden in the cache; cannot be used |

Locust, Wasp, Stinger and Commando statistics are from the manual and the *Weapon and 'Mech
Recognition Guide* included in the box. For the Chameleon, Jenner and UrbanMech, no manual, guide
or walkthrough I found prints the in-game numbers. The tonnages and weapons shown are canon
BattleTech figures, and the game's own text confirms only the Chameleon's heat problem and the
Jenner's role in the raid. Sarna and C64-Wiki agree these are the only 'Mechs in the PC version:
all light 'Mechs apart from the medium Chameleon. The C64 version adds the Javelin and the
Spider.

### 7.2 Speed Shop upgrades (Mechit-Lube)

Each 'Mech can take two upgrades, the second requiring the first. The Speed Shop will not touch the
Chameleon or any other type it does not deal in, and refuses a 'Mech it has already fully modified.

| 'Mech | Upgrade 1 | Upgrade 2 |
| :-- | :-- | :-- |
| Locust | **11,000** — machine guns → 2 medium lasers | **15,800** — smaller engine (slower), + 2 small lasers |
| Wasp | **10,400** — SRM-2 → medium laser, +1 ton armour | **14,000** — jump jets → more medium lasers (runs very hot) |
| Stinger | **12,200** — machine guns → small lasers (more than doubles firepower) | **13,200** — jump jets → +1 ton armour and 2 medium lasers |
| Commando | **13,800** — SRM-4 → 2 medium lasers, +1 ton armour | **17,600** — "Blazing Inferno": SRM-6 tubes → 6 small lasers plus a medium laser |

Prices from Sarna; the modification descriptions match the mechanics' sales pitches in the game.

### 7.3 Personal weapons

| Weapon | Skill | Notes (shopkeeper's pitch, manual) |
| :-- | :-- | :-- |
| Cudgel | Bow & Blade | Basic club |
| Knife | Bow & Blade | Almost free; barely better than a club |
| Sword | Bow & Blade | Much better than a knife |
| VibroBlade | Bow & Blade | Vibrating blade that cuts most armour; Jason's dream weapon |
| Shortbow | Bow & Blade | Weak arrows, but you hit first at range |
| Longbow | Bow & Blade | Hits harder and reaches farther |
| Crossbow | Bow & Blade | Heavy quarrels; "almost as good as a little pistol" |
| Pistol | Pistol | Cheapest firearm |
| Laser pistol | Pistol | 1 charge per shot (manual); scarce |
| Rifle | Rifle | Longer range and harder hits than a pistol |
| Submachine gun ("MachineGun") | Rifle | "The ultimate anti-personnel weapon" |
| Laser rifle | Rifle | 2 charges per shot (manual); the reward from the weapon-shop robbery event |
| SR Missile launcher | Rifle | One of the few hand-held weapons that can damage 'Mech armour (a couple of points); devastating to men |
| Inferno | Rifle | Gel round that **raises a 'Mech's heat** (can cause shutdown) and does no damage to it; murderous against infantry |

The weapon shop groups its stock as *Bows and blades*, *Slug-throwers* and *Anti-'Mech weaponry*.

### 7.4 Personal armour

| Armour | Character |
| :-- | :-- |
| **Flak vest** | Light, no mobility penalty; stops slugs and arrows, some laser protection |
| **Flak suit** | Full-body flak; more protection, less agility |
| **Light environment suit** | Limits mobility; cheaper to repair than flak |
| **Heavy environment suit** | Better absorption than a flak suit; cheap to repair; restrictive |
| **Ablative armour** | Black market. Stops laser fire completely, useless against everything else, no movement penalty, very expensive to repair |

One walkthrough recommends armour of about 40 points.

### 7.5 'Mech weapons

| Weapon (in-game name) | Ammo? | Notes |
| :-- | :--: | :-- |
| Small Laser (`SmallLaser`) | No | ~90 m effective range |
| Medium Laser (`Med Laser`) | No | ~300 m; the standard upgrade weapon |
| Large Laser (`LargeLaser`) | No | ~0.5 km |
| PPC | No | ~0.5 km; the hottest weapon per shot |
| Autocannon /2, /5, /10, /20 (`AutoCann…`) | Yes | 120–700 m depending on size |
| Machine gun | Yes | Anti-infantry; no heat worth mentioning |
| Flamer | — | Close range only |
| LRM 5 / 10 / 15 / 20 (`LRMissile5`, `LRMissil10` …) | Yes | Long-range missiles |
| SRM 2 / 4 / 6 (`SRMissile2` …) | Yes | Short-range missiles |
| Kick | — | Physical attack; no weapon heat |

### 7.6 Services and prices

Prices marked † come from a single walkthrough (classicgaming.cc) and were not found anywhere
else. The rest come from the game's own text or from two sources. The decoded shop scripts in
this repository lost their digits in decoding, so they could not settle the † prices. The manual
says only that courses run "from 75 to 1000+ C-Bills", which matches the first combat-class
price.

| Item / service | Where | Price (C-bills) |
| :-- | :-- | --: |
| Starting cash | — | about 50 (CRPG Addict) |
| Combat class (first / second / third / fourth in a subject) | Citadel | 75 / 200 / 325 / 450 † |
| Tech apprenticeship | Mechit-Lube | 500 |
| Medical seminar | Hospital | 500 † |
| MedKit | Hospital | 75 † |
| Field Surgery Kit | Hospital | 375 † |
| Civilian clothes | Starport clothing store | 35 † |
| Parking-garage release | Starport | 150 † |
| Theatre ticket | Starport | 5 † |
| Terrain mapper | Frob's Electronics | 6,000 |
| Portable holodisk player | Frob's Electronics | 7,000 |
| Arena 'Mech rental + deposit | Arena | 50 + 200 |
| Arena prize | Arena | 500 |
| Heat sink repair | Mechit-Lube | 800 each |
| Weapon repair | Mechit-Lube | 300 each |
| Actuator repair | Mechit-Lube | 200 (all) |

### 7.7 People

| Name | Role |
| :-- | :-- |
| **Jason Youngblood** | You |
| **Jeremiah Youngblood** | Your father; Captain of Security, ex-Kell Hound, LAM pilot |
| **Rex Pearce** | Crescent Hawk and ex-Kell Hound; mandatory companion |
| **Katrina Steiner** | Archon of the Lyran Commonwealth |
| **Dr. Edward Tellhim** | Reclusive inventor; built the cache lock |
| **Rick Atlas** | Older cadet; meets you in the Lounge |
| Recruitable agents | Names come from a fixed pool (the game's name table includes Edward, Russ, Rick, Zeke, Possum, Marco, Rusty, Hunter, Hawk) |

---

## 8. Tips & strategy

**Economy**

- Stocks first. Save, buy, move around for a while, check the price, sell or reload (see
  [§9.2](#92-gameplay-exploits-and-bugs)). BakPhar swings hardest; DefHes and NasDiv are the
  steadier long holds.
- Do your big spending (Speed Shop, armour) before the invasion if you can. After it you rely on
  scrap, loot and the stocks.
- **Grind in the compound.** Repeating training missions, even failing them, is the only way to
  raise Gunnery, Piloting and the weapon skills. There is no deadline before the raid except the
  raid itself, which comes at random from about mission 6.
- Rent in the Arena rather than risk your own 'Mech; a lost Arena match destroys it for good.

**Combat**

- **Lasers over ammunition weapons** for any 'Mech you keep — they never run dry. Every Speed Shop
  upgrade trades ammo weapons or jump jets for lasers and armour.
- **Manage heat.** End turns in water when you can, walk instead of run when you do not need the
  extra distance, and kick a nearly-shut-down enemy instead of firing.
- **Face the enemy.** Rear torso armour is thin.
- **Shoot the glass cannons first.** The manual's advice: a 'Mech "put together like a weapons
  stockpile" usually has little armour.
- **Move every round** when outgunned, stand still when you need to hit.
- After winning, the manual advises regrouping where the fight began.
- On foot, an **Inferno or SRM launcher plus a flak suit** makes most infantry fights easy.

**Party**

- Keep **Jason and Rex** out of the most dangerous positions — losing either ends the game.
- Keep new recruits **on foot** until you trust them.
- Recruit the **doctor** and the **technician**; you need both for Tellhim, and they heal and
  salvage far better than anything you can train yourself. A seminar or apprenticeship can lift
  a recruit's Medical or Tech by a level.
- Some recruits cannot do everything: CRPG Addict's technician and doctor could not pilot, and
  another recruit could pilot but not shoot. Check Piloting and Gunnery on the Inspect screen
  before assigning cockpits.
- Buy a **MedKit** for whoever does first aid and a **Field Surgery Kit** for your doctor.

**Common mistakes**

- Taking the **Locust on mission 2** (no hands) — cadets in the game mock you for it.
- Stealing the Arena 'Mech **before** you have met Rex or finished shopping in the Starport.
- Walking into the **jail in uniform**, with an unexposed spy in the party, or a second time.
- Looking for Tellhim's hut **before viewing the damaged holodisk**.
- Entering the Map Room without saving first.

---

## 9. Cheats & exploits (no trainer needed)

### 9.1 Built-in cheat codes, debug modes and launch switches

**No built-in cheat codes, debug menus or command-line switches are known for the PC version.**
None of the walkthroughs, wikis or the 1989 *Electronic Gamer* solution consulted lists one, and
the game's own text strings (dumped from `BTECH.EXE` v1.03 in this repository) contain no debug or
cheat menu. A second research pass searched the web for cheats, exploits and bugs. Cyberly's page
for the game lists only idle-money tips (see [§9.2](#92-gameplay-exploits-and-bugs)), and the only
other hit was a MobyGames forum thread about a money bug; neither describes a cheat code. What the game does offer:

| Option | How | Effect | Tag |
| :-- | :-- | :-- | :-- |
| Computer-controlled combat | Answer *Yes* to *"Do you want the computer to fight for you?"*, or pick **Computer** for one unit | The AI fights for you; press `Space` to take back control at the next round | **[Verified]** (manual; game text) |
| Fast play | Main Menu → *Change game settings* → movement rate *Four steps*; combat speed *Fastest*; combat messages *None*; outtakes *Infrequently* | Cuts the time spent walking and watching fights. CRPG Addict notes that computer-run fights still take a little while even with graphics and text off. | **[Verified]** (manual; game text) |

There is no difficulty setting.

### 9.2 Gameplay exploits and bugs

| Exploit | How | Caveats | Tag |
| :-- | :-- | :-- | :-- |
| **Stock-market save-scumming** | Save at a ComStar terminal and invest. Walk out and back in (or move around) to let prices change, then check. Sell and save on a gain; reload on a loss. BakPhar moves fastest. Repeat until rich. | Purely a save/reload loop; the stocks themselves are real game features. CRPG Addict says his stock profits "felt like cheating", and a reader had about half a million C-bills by the time he reached the Starport. One source says the Amiga version's market is riskier. | **[Verified]** — *Electronic Gamer* walkthrough (1989), C64-Wiki, the links.net strategy guide, CRPG Addict; the three stocks are in the game's ComStar script |
| **Steal an Arena 'Mech** | Rent a 'Mech for an Arena duel. During the fight, target the spectators' stand (Sarna: *Enemy Spectator*) and blast through it, then walk out through the hole. Escape the **Kurita UrbanMechs** sent after you. You keep the rented **Locust** "free and clear", and your party gets its 'Mechs out of the garage without paying the parking fee. | **The Starport is closed to you for a long time afterwards** ("Every Draconian soldier should have your face memorized"). Do it only after meeting Rex and finishing your Starport business. | **[Verified]** — game's Arena and garage scripts; Sarna; C64-Wiki; two CRPG Addict readers |
| **Drive off with an UrbanMech** | Same trick, when the Arena lends you an UrbanMech instead of a Locust. | **Conflicting:** Sarna lists the UrbanMech as a possible Arena loan, and one CRPG Addict reader says the leased UrbanMech can be stolen this way. But the game's own escape text names a Locust, and C64-Wiki says the loan is "usually" a Locust. | **[Reported]** — conflicting |
| **Keep the Chameleon** | On the raid mission, take the Chameleon and escape. Sarna adds that you must get away **without destroying the Jenners**. *The Electronic Gamer*'s route: hide out of range of the Kurita 'Mechs until the Citadel is destroyed, head for the north-west city gate, and leave by an alleyway just north of the Training Building as soon as the fence is down; the Starport is a short way north-west. | The only way to own a 50-ton 'Mech. The raid comes at random, so take the Chameleon on every mission from about the 6th on, and save before each one. One player reloaded until the escape worked. | **[Verified]** — Sarna, a CRPG Addict reader (Kellandros) and *The Electronic Gamer* ("It _is_ possible, but it's not easy"); the "don't destroy the Jenners" condition is Sarna's only |
| **Free laser rifle** | A random event in a weapon shop: the owner seems nervous and robbers are hiding in the back. When asked if you want to get out, **stay and fight**. Afterwards the wounded owner rewards you with a laser rifle (or "some laser weapons"). | Choosing to flee gets you nothing. | **[Verified]** — game's `WEAPON2` script and the *"take the Laser Rifle?"* prompt in the executable |
| **Salvage income** | Win 'Mech fights with a good technician: he strips armour, heat sinks, weapons and structure, and sells scrap metal for C-bills. A spare qualified pilot can take a salvaged wreck. | Intended mechanic, but the best steady income after the invasion. Jenners are reportedly nearly impossible to salvage. | **[Verified]** — strings in the executable; Sarna; C64-Wiki |
| **Allowance farming** | Leave the game running while the allowance (15 C-bills a time) accumulates. Where you stand matters: a Cyberly tip says to pick a spot in the training compound and wait about an hour, and that it works only at some map locations, never while the game is paused, and not after the compound is attacked. classicgaming.cc likewise says it pays only in certain spots. If deposits (and stock prices) seem to freeze, *The Electronic Gamer* says to take a class at the Training Center and walk around again, after which time starts passing once more; it even suggests failing the introductory test on purpose to keep the pre-invasion clock running. A reader comment says stock prices update on the same clock as the allowance. | **Mostly reconciled.** Idle income works (links.net: roughly every five minutes; CRPG Addict: over 150 C-bills while he cooked; a reader weighted the space bar overnight), but only at some spots and only until the clock stalls. That would explain the reports that it never pays (C64-Wiki, C64) or stops after a few deposits (an Amiga player). Still far slower than stocks. Cyberly adds a Starport version, hiding behind the ComStar building for hours ("about 1.4 million" overnight), which no other source mentions. | **[Verified]** for location-dependent idle income in the compound (Cyberly; classicgaming.cc; links.net; CRPG Addict); **[Reported]** for the stall-and-restart fix (*Electronic Gamer*) and the Starport variant (Cyberly) |
| **Big balances can misbehave** | A MobyGames forum thread titled "24-bit C-Bill glitch" reports strange behaviour when you own a lot of stock; the poster suspected BakPhar. The thread itself could not be read (the site refuses automated access), so the trigger and the effect are unknown. | *Advice:* bank profits in moderation and keep a save from before any very large trade. | **[Reported]** — thread title and a search excerpt only |
| **Replay training to raise Gunnery/Piloting** | Fail and repeat training missions on purpose. Skills go up on every attempt, pass or fail. | This only works in the compound: CRPG Addict found Gunnery, Piloting and weapon skills frozen after the invasion. Do your grinding before mission 6. | **[Verified]** — classicgaming.cc and CRPG Addict |
| **Re-roll the traitor** | If the prisoner you free turns out to be the double agent, reload a save from before the jailbreak. | Whether the spy's identity is re-chosen on reload is unconfirmed. | **[Reported]** — classicgaming.cc only |
| **Arena income** | Win in a rented 'Mech: 250 paid up front, 500 prize, deposit kept for repairs — a steady +250 per win. | Losing costs the full 250. | **[Verified]** — game's Arena script; Sarna |
| **Run from almost everything** | Choose *Flee* (or evade) in random encounters instead of fighting. | CRPG Addict finished a speed-run of about 75 minutes this way, avoiding every fight but one. The manual warns fleeing does not always work. You still need salvage and loot for money later, so don't skip everything. | **[Reported]** — CRPG Addict |
| **Hand-held launchers that never run dry** | Carry a hand-held SRM launcher or Inferno for ground fights. | CRPG Addict's SRM launcher never seemed to run out of ammunition, and links.net says the same of the Inferno. These are two reports about two different weapons, so neither is confirmed. | **[Reported]** — one source per weapon |

### 9.3 Save and file tricks

**Save habits.** Six slots (*One*–*Six*). The safe pattern:

- Save before **every stock trade**, before each **training mission** (the raid is random), before
  the **inauguration party**, before entering the **jail**, before **Tellhim's hut**, after each
  **cache door**, and before the **Map Room** — the game refuses to save inside it (*"You can't
  save the game inside the map room."*). **[Verified]** (game text)
- **Back up your save files** before risky sections by copying them from the game directory (or
  from your copy of Disk 2 on a floppy install). The executable's base save name is `Game0`.
  Saves are version-locked: *"Game saved is invalid. Use only games saved from this version."*
  **[Verified]** (game text)

**DOSBox.** The game is turn-based, so cycles and speed tricks do little. The in-game combat speed
and movement-rate options are the useful knobs.

**Copy-protection answers (from the manual).**

*The written quiz* asks you to name parts on the Wasp cut-away drawing (manual page 13). One
walkthrough says each sitting is three questions. The on-screen pointer picks one labelled part at
a time and you choose its name from a list. The
manual's drawing labels these ten parts; the list also contains decoys (Hip Unit, Weather Seal,
Shoulder Joint, Armor Plating, Myomer Bundle, Antennae Mount, Collective Strut, Stabilizer, Heat
Sink, Venting) that are **not** labelled on the drawing:

| Part (manual label) | Where it is on the Wasp drawing (as you look at it) |
| :-- | :-- |
| Intercooler | Centre of the chest, at the base of the head |
| Torso Mainframe | Upper torso, right of the centre line, behind the cockpit |
| Elbow Actuator | The elbow of the arm on the right |
| Gyro Housing | Middle of the torso, centre line, at waist height |
| Balance Strut | The forearm/wrist of the arm on the right, just above the hand |
| Jump Jet Intake | Side of the torso/hip on the left, above the left leg |
| Leg Mainshaft | Upper part of the leg on the right (thigh to knee) |
| Foot Actuator | The ankle of the leg on the right |
| Foot Casting | The sole of the foot on the right |
| Foot Unit | The foot on the left |

Positions are read from the manual's diagram; the quiz is assumed to point at the same spots.
**[Verified]** — the ten labels appear both on the manual diagram and in the executable's
part-name list.

*The Map Room* answer is in [§5.7](#57-the-star-league-cache): **Pesht, Benjamin, Skye, Summer,
Ryerson, Kathil, Achernar**, in that order. **[Verified]** — the manual's star map, the
classicgaming.cc and links.net walkthroughs, and C64-Wiki.

For direct memory/save editing, see the [BattleTech trainer](../BattleTech1Trainer/README.md).

---

## 10. Sources

**This repository**

- `BattleTech1Trainer/README.md`, `AGENTS.md`, `docs/ReverseEngineering.md`, `docs/StrategyGuide.md`
- The game's own text: strings dumped from `BTECH.EXE` v1.03 and the decoded `.BLD` building
  scripts (Arena, Armor, Barracks, Citadel, Clothes, ComStar, Frob, Garage, Hospital, Hut,
  Instruct, Jail, Lounge, Mayor, Party, Repair, Theater, Training, Viewdisk, Weapon, Weapon2,
  Winscene and the cache scripts) — used for story, shop behaviour, repair prices, traps and the
  double-agent rules
- `BattleTech1Trainer/src/BattleTech1Trainer/Game/` — weapon names and the skill ladder read out
  of the executable

**Manuals and period material**

- Game manual (Infocom, 1988), including the Pacifica map (p. 6), the Wasp diagram (p. 13) and the
  star map (p. 14): <https://www.mocagh.org/infocom/battletech-manual.pdf>
- *Weapon and 'Mech Recognition Guide* (in-box document): <https://mocagh.org/infocom/battletech-guide.pdf>
- *The Electronic Gamer* walkthrough (1989, J. L. Mandel & A. Backer), archived:
  <https://discmaster.textfiles.com/view/10989/FANCLUB1.ISO/losung/btech.txt>

**Web**

- Strategy guide by Rocqueforte O'Leary: <https://links.net/dox/warez/games/battletech/inception/walkthru.html>
- classicgaming.cc walkthrough: <https://classicgaming.cc/pc/battletech/walkthrough>
- Sarna.net game article and location pages: <https://www.sarna.net/wiki/Crescent_Hawks_Inception>,
  [Starport](https://www.sarna.net/wiki/BattleTech:_The_Crescent_Hawks%27_Inception/Starport),
  [Prison](https://www.sarna.net/wiki/BattleTech:_The_Crescent_Hawks%27_Inception/The_Prison),
  [Inventor's Hut](https://www.sarna.net/wiki/BattleTech:_The_Crescent_Hawks%27_Inception/Inventor%27s_Hut),
  [Mayor's House](https://www.sarna.net/wiki/BattleTech:_The_Crescent_Hawks%27_Inception/Mayor%27s_House),
  [Star League Cache](https://www.sarna.net/wiki/BattleTech:_The_Crescent_Hawks%27_Inception/Star_League_Cache),
  [The Citadel](https://www.sarna.net/wiki/BattleTech:_The_Crescent_Hawks%27_Inception/The_Citadel)
- C64-Wiki (stock tactics, platform differences, copy protection):
  <https://www.c64-wiki.com/wiki/BattleTech:_The_Crescent_Hawk%27s_Inception>
- Controls and quiz notes: <https://strangetextsbutcher.blogspot.com/2018/07/battle-tech-from-infocom-crescent-hawks.html>
- Infocom's Apple II reference card (key scheme, VERIFY utility): <https://www.mocagh.org/infocom/battletech-refcard.pdf>
- The CRPG Addict play-through and reader comments (starting cash, allowance, skill training,
  Rick's device, stocks, the spy, the cache):
  [Game 70 intro](https://crpgaddict.blogspot.com/2012/03/game-xx-battletech-crescent-hawks.html),
  [Graduation Was Ruined](https://crpgaddict.blogspot.com/2012/03/battletech-graduation-was-ruined.html),
  [Won](https://crpgaddict.blogspot.com/2012/03/battletech-won.html),
  [Final Rating](https://crpgaddict.blogspot.com/2012/03/battletech-final-rating.html)
- Wikipedia (credits, platforms, the mail-in contest):
  <https://en.wikipedia.org/wiki/BattleTech:_The_Crescent_Hawk%27s_Inception>
- Cyberly, BattleTech: The Crescent Hawk's Inception cheats (idle allowance in the compound, DefHes
  investing, the Starport ComStar idle trick):
  <https://www.cyberly.org/game-cheats/pc/battletech-the-crescent-hawk's-inception.html>
- MobyGames forum, "24-bit C-Bill glitch" (title and search excerpt only; the page refused automated
  access): <https://www.mobygames.com/forum/game/170/thread/263406/24-bit-c-bill-glitch/>
- Second pass: two web searches (in-game stats for the Chameleon, Jenner and UrbanMech; cheats and
  bugs). Neither found the game's own numbers for those three 'Mechs or a second source for the †
  prices in [§7.6](#76-services-and-prices). The Museum of Computer Adventure Game History holds
  only the Apple II reference card, so the IBM card is still unseen. *The Electronic Gamer*
  walkthrough was re-read for the allowance stall and the Chameleon escape route.

**Confidence legend**

- **[Verified]** — confirmed by two independent sources, or by this repository's own evidence from
  the game files (executable strings, decoded building scripts).
- **[Reported]** — a single source; treat as plausible but unconfirmed. Conflicts are noted where
  they exist. Blog reader comments count as single sources, and most of them do not say which
  platform they played.
- Prices marked † in §7.6 come from one walkthrough. Map coordinates are approximate and refer to
  the manual's grid, not to anything the game displays.

### Corrections to earlier material in this repo

The trainer's earlier `docs/StrategyGuide.md` and `docs/ReverseEngineering.md` were cross-checked for this guide. Where they disagree with the manual, the game's text or the walkthroughs, this guide follows the latter:

- **Map geography (strategy guide).** Its map diagram puts the Citadel and the Starport in the wrong corners of the continent, and its grid positions for Dr. Tellhim's hut ("~36–40 × 20–49") and the cache island ("~39–55 × 55–60") do not match the manual's Pacifica map. Use the positions in [§6](#6-maps).
- **Menu key (strategy guide).** It says `Esc` opens the in-game menu. The Main Menu opens with the **space bar** ([§3.1](#31-exploration)).
- **Map Room (strategy guide).** It says the seven planets can be touched "any order". They must be touched **in a fixed order**: Pesht, Benjamin, Skye, Summer, Ryerson, Kathil, Achernar ([§5.7](#57-the-star-league-cache)).
- **"Train an Excellent Tech / Medic" (strategy guide).** You cannot. A Mechit-Lube apprenticeship or a hospital seminar raises Tech or Medical by about one level and then refuses ("We've already trained you as high as we can"), so recruit the Crescent Hawks' technician and doctor instead.
- **Who formed the Crescent Hawks (strategy guide).** It says Jason's father founded the unit. The Crescent Hawks are the covert unit formed by Archon **Katrina Steiner**; Jeremiah Youngblood was the Citadel's Captain of Security, not the unit's founder.
- **Laser pistol and laser rifle (strategy guide).** It lists `LaserPistl` and `LaserRifle` among the **'Mech** weapons. They are **personal** weapons, fired with the Pistol and Rifle skills ([§7.3](#73-personal-weapons)).
- **Attributes (RE notes).** The notes say the game tracks no attributes and call "3 attributes" a confusion with the sequel. The manual names three, **Body, Dexterity and Charisma**, shown as bar graphs beside Armor and Health ([§2.2](#22-your-character)).
- **`$VERIFY.EXE` (RE notes).** The notes label it a copy-protection verifier. On the Apple II, Infocom's reference card describes VERIFY as a check that your disk is not damaged, and the game's copy protection is the manual quiz, so it is most likely a disk check (unconfirmed for DOS).
- **Decoded building scripts.** The repository's decoder for the `.BLD` building scripts drops every digit, so the decoded text loses all prices and numbers (for example the Arena's prize and deposit). That is why several prices in [§7.6](#76-services-and-prices) still rest on a single walkthrough.
