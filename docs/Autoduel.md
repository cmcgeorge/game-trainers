# Autoduel — Clue Book & Strategy Guide

*Origin Systems / Origin Systems (under licence from Steve Jackson Games), 1985 · Covers: the IBM PC DOS version (`AUTODUEL.COM` + `AUTODUEL.OVL`, driver file `drivers`) running under DOSBox / DOSBox-X*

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

**Premise.** It is the autumn of 2030 in the north-eastern United States. Food riots and a second civil
war have left sixteen walled "Fortress Towns" joined by highways that outlaws and cycle gangs own.
You start as a nobody with $2,000 in New York City and no car. Origin based the game on Steve
Jackson Games' *Car Wars* board game. Richard Garriott ("Lord British") and Chuck Bueche ("Chuckles")
are credited as designers.

**What kind of game it is.** A role-playing game in which your character is a *driver* and your
equipment is a *car*. You design cars at an assembly plant (body, chassis, suspension, power plant,
tyres, armour on five facings, up to ten weapons). Then you earn money and **Prestige** in three
ways, which the manual calls careers:

| Career | What you do | What it pays |
|---|---|---|
| Arena duellist | Enter scheduled arena events (Amateur Night, Divisions 5/10/15/20, Unlimited, City Championships) | Prize money, Prestige, Driving and Marksmanship |
| Courier | Carry payloads for the AADA (American Autoduel Association) between towns | Pay on delivery, Prestige |
| Vigilante | Hunt outlaws on the roads and salvage the wrecks | Salvage to sell, Marksmanship, Mechanic |

Town scenes are single screens you walk or drive around. Arena and highway scenes are overhead,
scrolling, real-time vehicle combat.

**Win condition.** Most of the game is an open career, but there is an ending. Once your Prestige is
high enough, a rumour says the **FBI in New York** wants to see you. The FBI sends you on one last
courier run against the crime boss "Mr. Big". Finishing it shows a congratulations screen and a mock
newspaper, and you can keep playing afterwards ([§5.5](#55-the-fbi-mission--the-finale)). Lesser
"special courier tasks", picked up through rumours and passwords, are also scattered through the game
([§5.4](#54-special-courier-tasks-optional)).

**Version notes.**

- Autoduel came out in 1985 for the Apple II, Atari 8-bit and Commodore 64. Ports followed for the
  IBM PC (Wikipedia dates it to 1985, the CRPG Addict's listing to 1987), the Atari ST (1987), and the
  Amiga and Macintosh (1988). Eli's Software Encyclopedia catalogues a 5¼-inch IBM PC retail box with
  a **1988** copyright, needing MS-DOS 2.1, an 8088, 128K and CGA, so the PC date is still unsettled.
- The printed manual is shared by all versions and assumes a joystick. The DOS version can also be
  steered with the **mouse** or the **keyboard**.
- The DOS version keeps up to **four drivers** in a single 18,800-byte file called `drivers`
  (this repository's reverse-engineering notes). The disk versions keep one driver per disk.
- Everything in this guide that comes from the game data was checked against the DOS build the
  trainer targets. Where that evidence disagrees with web sources, this guide follows the DOS build.

**Running it today.**

- Autoduel is not sold on any current store. Steve Jackson Games asked publicly for the source code in
  2018 so that the game could be republished. If you own an original copy, run the DOS version
  under **DOSBox** or **DOSBox-X**.
- **Speed matters.** One DOSBox player found 3,000 cycles too fast to survive on the highway and
  settled on **800–1,100 cycles** ([§9.3](#93-save-and-file-tricks)).
- **Always leave with `Q` (Quit).** If the game ends any other way, such as closing DOSBox or a
  crash, the driver who was in play is lost ([§4.10](#410-saving-and-permadeath)).
- **Copy protection.** None of the sources used for this guide describes a copy-protection question
  in the DOS version.
- **What came in the box.** The manual (*Autoduel Manual & New Driver's Guide*), a player reference
  card, the *AADA Northeast Sector* road map, and a small metal mechanic's toolkit (a miniature wrench,
  pick and screwdriver). The Museum of Computer Adventure Game History photographs the toolkit, and a
  CRPG Addict reader remembers it.

---

## 2. Getting started

### 2.1 Creating a driver

The start menu offers three options. **Continue with Current Driver** resumes a saved driver.
**Activate an Old Driver** switches to another saved driver, and offers to save the current one
first. **Create a New Driver** starts a new one.

1. **Name**: up to 16 letters.
2. **Skills**: share **50 points** between Driving, Marksmanship and Mechanic. No skill can go above
   **99**. There are no dice at creation, so there is nothing to re-roll.

| Skill | What it does | How it rises later |
|---|---|---|
| Driving | Handling and control. The better it is, the less likely you are to spin out and crash | Time on the road; winning arena events |
| Marksmanship | Chance to hit and damage per hit | Successful combat (road kills, arena wins) |
| Mechanic | Chance of finding usable ammo, weapons and parts when you salvage a wreck | $500 lessons at a garage (five days each, gains shrink as the skill rises); successful salvage |

Every new driver also starts with:

- **$2,000** in cash.
- **Health 3**. 3 is perfect health and 0 is death. Health can never rise above 3, but body armour
  adds 3 extra points.
- **Prestige 0**. Its maximum is 99.
- Location: **New York, Friday 1 January 2030**.

**Recommended split.** Mechanic is the only skill you can raise with money, and it only affects
salvage. So put your starting points into **Driving and Marksmanship** and buy Mechanic later.
Players disagree on which of the two matters more:

- Several CRPG Addict readers recommend Driving first, because poor handling makes every fight harder.
- Another says Marksmanship rises much faster in play than Driving does.
- The CRPG Addict won with Marksmanship 99, Mechanic about 75 and Driving about 50.

A split such as **Driving 25 / Marksmanship 25 / Mechanic 0** follows that advice.

### 2.2 The first hour

1. **Buy body armour at the truck stop ($250).** The manual's own first instruction. It gives you
   3 extra hit points. Damaged body armour cannot be repaired, so buying again replaces the set.
2. **Win Amateur Night at the arena.** $2,000 does not buy a car that survives the highway, so
   new drivers start in the arena:
   - The arena lends you and five opponents identical **"Killer Karts"**: light subcompacts with
     one front machine gun.
   - You must enter the arena **on foot**, and you must have **less than $5,000 or Prestige below 6**.
   - The prize is **$1,500**, and you do not keep the Kart.
   - You cannot salvage on Amateur Night.
   - Amateur Night runs once a week at every arena, and on any Saturday without a championship.
     Ask the arena gatekeeper for the schedule. One player remembers the weekly event being on
     **Friday** [Reported]. If so, you could enter on day 0, since 1 January 2030 is a Friday.
   - A tactic from an early player [Reported]: close in on a Kart, then reverse away while firing.
     The opponents line up behind you as they chase.
   - In practice it stops being available once your Prestige reaches 6.
   - Losing in the arena can mean death, and you have no clone yet.
3. **Build a starter car** at an assembly plant (New York, Boston or Pittsburgh). See
   [§7.1](#71-car-construction-tables) for the tables and [§2.3](#23-worked-car-designs) for
   example designs.
4. **Start couriering** at the AADA office, or fight Division 5 events with the new car.
5. **Buy a clone ($5,000) at Gold Cross** as soon as you can. Most early deaths happen before a
   driver can afford one.

The fastest opening, used by the CRPG Addict and many others, is to take a bus to **Atlantic City**
and play blackjack ([§9.2](#92-gameplay-exploits-and-bugs)). From New York the bus goes via
Philadelphia and costs $100 per leg. A rumour in the game itself suggests Atlantic City when you are
short of cash.

### 2.3 Worked car designs

The figures below are added up from the manual's design tables. The assembly-line screen keeps the
real running totals, and shows question marks (`?????`) in any field that goes over a limit. It is
not certain whether the driver's own weight counts towards the limit, so leave yourself a little
spare weight.

**A. Starter courier (about $3,130).** You can afford it after one Amateur Night win.

| Part | Choice | Cost | Weight | Spaces |
|---|---|---:|---:|---:|
| Body | Subcompact (max load 2,300 lb, 7 spaces) | $300 | 1,000 | — |
| Chassis | Standard | $0 | — | — |
| Suspension | Improved (handling class 2) | $300 | — | — |
| Power plant | Small (power 1,000) | $500 | 500 | 3 |
| Tyres | 4 × Standard | $200 | 120 | — |
| Weapon | Machine gun, front | $1,000 | 150 | 1 |
| Ammo | 20 MG rounds | $500 | 40 | — |
| Armour | 30 points (e.g. F10 B8 L5 R5 U2) | $330 | 150 | — |
| **Total** | | **$3,130** | **1,960** | **4 of 7** |

This leaves 3 spaces free for cargo or salvage. The power is just over half the weight, which by the
manual's rule gives 10 mph acceleration. Choosing a **Light** chassis saves $60 but cuts the maximum
load to 2,070 lb.

**B. Hauler (about $5,650).** A balanced courier car with a rear oil jet for escaping.

| Part | Choice | Cost | Weight | Spaces |
|---|---|---:|---:|---:|
| Body | Compact (3,700 lb, 10 spaces) | $400 | 1,300 | — |
| Chassis | Heavy (+10% load → 4,070 lb) | $200 | — | — |
| Suspension | Improved (HC 2) | $400 | — | — |
| Power plant | Medium (power 2,300) | $1,000 | 700 | 4 |
| Tyres | 4 × Heavy-Duty | $400 | 160 | — |
| Weapons | Machine gun front + 20 rounds | $1,500 | 190 | 1 |
| | Oil jet rear + 20 rounds | $450 | 65 | 2 |
| Armour | 100 points | $1,300 | 600 | — |
| **Total** | | **$5,650** | **3,015** | **7 of 10** |

**C. Late-game laser pickup (about $22,100).** This is the design printed in the manual's
car-status example: laser and rocket launcher in front, flamethrower behind. The CRPG Addict also
won the game in a laser-armed pickup.

| Part | Choice | Cost | Weight | Spaces |
|---|---|---:|---:|---:|
| Body | Pickup (6,500 lb, 24 spaces) | $900 | 2,100 | — |
| Chassis | Extra-Heavy (+20% → 7,800 lb) | $900 | — | — |
| Suspension | Heavy (cargo-vehicle HC 2) | $1,350 | — | — |
| Power plant | Super (power 5,000) | $3,000 | 1,100 | 6 |
| Tyres | 4 × Puncture-Resistant | $800 | 200 | — |
| Weapons | Laser front | $8,000 | 500 | 2 |
| | Rocket launcher front + 20 rounds | $1,750 | 315 | 3 |
| | Flamethrower back + 20 rounds | $1,050 | 565 | 3 |
| | Oil jet back + 20 rounds | $450 | 65 | 2 |
| Armour | 177 points (F84 B36 L20 R27 U10) | $3,894 | 1,947 | — |
| **Total** | | **$22,094** | **6,792** | **16 of 24** |

---

## 3. Controls

### 3.1 Universal commands (all versions, from the manual)

| Key | Action |
|---|---|
| `Ctrl-D` | Driver status: skills, money, health and body armour, and whether you have a clone |
| `Ctrl-C` | Car status: components, performance, damage, **ammo per weapon**, value, battery |
| `Ctrl-R` | Roster: every car you own and the town it is stored in |
| `Ctrl-T` | Task status: courier jobs and salvage you are carrying |
| `Ctrl-L` | Location (town, road or arena) and the date |
| `Ctrl-S` | Sound on/off |
| `Space` | Skip the pause after a message |
| `1`–`9`, `0` | Select active weapon 1–10 (only the active weapon fires) |
| Fire button | Fire the active weapon. Holding it fires repeatedly, which wastes ammunition |
| `G` | Get out of the car, or back into it when you are standing next to it |
| `Q` | Quit and save. You restart in the truck stop of your current town, or of the last town you were in if you quit on the road or in the arena |

The status screens pause the game, even in the middle of a fight.

### 3.2 Driving

- **Joystick (the manual's scheme).** Push the stick the way you want to go: the car turns and
  accelerates in that direction. Centre the stick to coast down. Pull against your direction of
  travel to brake hard and then reverse, at up to 20 mph.
- **Mouse (DOS).** The car heads towards the pointer, and the further the pointer is from the car,
  the harder it accelerates. The CRPG Addict found this the easiest DOS control scheme.
- **Keyboard (DOS) [Reported].** Keyboard driving works; the CRPG Addict once played the DOS version
  with the keyboard alone. It behaves like the joystick, not like "turn left/right" car controls:
  - The direction keys are **compass directions on the screen**. "Forward" points the car north,
    and left or right swing it straight to west or east, losing the speed you had.
  - Pressing the key opposite to your heading **brakes and reverses** rather than turning you round.
  - Expect a learning curve. The CRPG Addict found the scheme unintuitive and switched to the mouse.
  - Our sources do not say which physical keys are used (arrow keys or numeric keypad).

### 3.3 Menus

- **Buildings.** Each building shows a numbered menu. You enter a building by driving or walking
  through its door.
- **Assembly line.** Name the car first; pressing `Enter` on an empty name leaves without building.
  Move between components, cycle through the choices, then press **`D`** (Done).
- **Casino.** Bet `0`, or press `Enter` at the wager prompt, to leave.
- **Truck stop room.** Type the number of nights you want to stay.
- **Quitting and reloading on the DOS build.** This repository's trainer uses the following key
  sequence to quit and reload, starting from a town menu:
  1. `Q` — quit.
  2. `Y` — confirm.
  3. `Y` — play again.
  4. `1` — Continue with Current Driver.
  5. Choose the driver's slot number.

---

## 4. How the game works

### 4.1 Time

- The game starts on **Friday 1 January 2030** and counts in days.
- Joe's Bar, truck stops, Gold Cross and the FBI are open around the clock. Shops and the other
  facilities open in daytime only.
- Walking around town takes no time. Each of these uses up the whole day:
  - building a car;
  - buying or selling weapons;
  - having repairs done;
  - getting a clone or a braintape;
  - taking a courier job;
  - fighting an arena event;
  - taking mechanic lessons.
- After any of these the shops are closed, and you need a new day. A new day starts when you sleep at
  a truck stop, take a bus, heal at Gold Cross, or drive a long stretch of road.
- Plan each day around a single "big" action.

### 4.2 Driver statistics

- **Health 0–3**, plus 3 extra points from body armour ($250). Injuries are treated at Gold Cross:
  $100 and one week per point.
- **Prestige 0–99.**
  - It rises with arena wins, courier deliveries (even unpaid ones), defeating outlaws, and certain
    story actions.
  - It falls when you flee an arena, deliver late, fail a job, or act dishonestly, such as selling a
    courier job at Joe's Bar. It never goes below 0.
  - High Prestige opens better courier jobs, the special tasks and, at the top, the FBI.
- **Money** cannot go above **$999,999**. The game stores money in a way that cannot hold more, and
  the casino tells you that you "broke the bank" when you reach it.

### 4.3 Facilities

| Facility | Services and prices |
|---|---|
| **Truck stop** (every town) | Bus to an adjacent town ($100, takes one day); rumours (free, at most one per day per place); battery charge ($50, any level to full); room ($10 a night); body armour ($250). A broke driver may be allowed to sleep in the lobby, which is risky |
| **Assembly line** (New York, Boston, Pittsburgh) | Build a new car. You can own at most **8 cars** |
| **Salvage yard** | Sell a car (you must drive it in); sell weapons off your car (the price depends on value and damage); sell salvaged goods. This is the only good outlet for salvage |
| **Weapon shop** ("Uncle Albert's") | Buy weapons (assembly-line prices, fitting is free); buy ammunition (20-round magazines that cannot be overfilled) |
| **Garage** | Recharge ($50); repair, per component and priced by cost and damage (armour can be part-repaired, tyres can only be replaced); store a car (the $50 fee is paid on collection); retrieve a car ($50); mechanic lessons ($500, five days) |
| **Arena** | Practice alone ($20, in your own car); schedule of events, with the option to enter today's |
| **AADA office** | Road report (outlaw activity on each road out of town); courier tasks (three offered at a time) |
| **Gold Cross** (New York, Boston) | Clone ($5,000, includes one braintape); braintape update ($3,000, at either office); treatment ($100 per point) |
| **Joe's Bar** | Drink ($5, improves the rumours you hear); sell courier tasks or salvage to a fence (cheap, and costs Prestige); rumours from the bartender. "Not entirely safe" |
| **FBI** (New York) | Story only. "If you ever have any business there, you will know who to ask for" |
| **Casino** (Atlantic City) | Draw poker and blackjack, with no betting limit ([§4.11](#411-the-casino)) |
| **Origin Systems** (Manchester), **Panthera Pets** (Philadelphia), **Hotel Baltimore** | Flavour and the occasional special courier destination. The hotel charges $200 a night with no benefit over a $10 truck-stop room |

[§6.2](#62-town-facilities) lists which town has which facility.

### 4.4 Car design rules

The full price tables are in [§7.1](#71-car-construction-tables).

- **Body** sets the base price, the base weight, the **maximum load** (total weight allowed,
  including the body itself) and the number of **spaces**.
- **Chassis** changes the maximum load: Light −10%, Heavy +10%, Extra-Heavy +20%. It changes the
  price by a percentage of the body price: −20%, +50% and +100% respectively.
- **Suspension** sets the handling class (HC). Cars (subcompact to luxury) get HC 1/2/3 with
  Light/Improved/Heavy suspension. Station wagons, pickups and vans get only HC 0/1/2. Better
  suspension adds no weight or space. The manual says money spent on it "is worth it".
- **Power plant.** The ratio of power to total weight sets your acceleration:
  - power at least ⅓ of the weight: **5 mph**;
  - at least ½: **10 mph**;
  - equal to or more than the weight: **15 mph**.
  - Plant type also caps top speed: Small 70, Medium 80, Large and Super 90.
- **Tyres.** All four must be the same type, and you **cannot change the type after the car is
  built**. Choose carefully.
- **Armour** is bought by the point on five facings: front, back, left, right and underbody. Each
  point stops one hit. Price and weight per point grow with body size.
- **Weapons.** Up to **10** per car. Some mountings are restricted:

| Weapon | Allowed mounts |
|---|---|
| Flamethrower | Back or sides, **never front** |
| Anti-tank gun | **Front or back only** (side recoil would spin you) |
| Minedropper, Spikedropper, Oil jet | **Back only** |
| Smokescreen, Paint sprayer | Back or sides, not front |
| Machine gun, Rocket launcher, Recoilless rifle, Laser, Heavy rocket | No restriction stated |

- **Ammunition.** Every weapon holds **20 shots**, except two:
  - The **laser** draws on the battery. A full battery fires it 99 times if you do no driving.
    Lasers stop working when the power plant is destroyed.
  - The **heavy rocket** fires only once.

### 4.5 Damage

- Hits first strip the **armour** on the side that was hit. Then they destroy **weapons** on that
  side. After that:
  - hits from the front reach the **power plant** and then **you**;
  - hits from the side can strike you, the plant or your cargo.
- Turn a stripped side away from the enemy.
- **Tyres** are damaged by mines and spikes, and sometimes by other fire. Damaged tyres spoil the
  handling, and a tyre at 0 DP is lost.
- **Underbody armour** is only hit by mines.
- Ramming a fence, an obstacle or a car fast enough costs **1 point of front armour**.
- **Losing the power plant.** You cannot accelerate or fire lasers. Heavy damage to the plant can
  also knock out the **radar**.
- The radar shows every vehicle within several miles. A blip must be almost on top of you before you
  can see the car itself.

### 4.6 The arena

- Find every opponent, destroy them, then drive out under your own power. A trumpet sounds when the
  last one falls.
- **Fleeing** loses Prestige. If your car is disabled you can try to escape on foot, but you
  **forfeit the car**.
- **Winning** pays prize money and raises Prestige, Driving and Marksmanship.
- **Divisions are set by car value.** A car worth up to $5,000 is a Division 5 car, up to $10,000 a
  Division 10 car, and so on. You may always enter a *higher* division but never a lower one. Each
  division event runs once a week at every arena.
- **Unlimited** has no value cap. Laser-armed vans and luxury cars appear there.
- **City Championships** run at every arena once every **12 weeks**. They are unlimited in car value,
  and each win pays **$9,500 and +3 Prestige**. Arenas keep different schedules, so you can tour
  them and win several championships in each 12-week cycle. The road map also says New York hosts
  the AADA Divisional Championships every six months.
- **Salvage** is possible in the arena if you are quick, though you are very exposed on foot. It is
  never possible on Amateur Night.

### 4.7 The road

- **Roads.** Leave a town through its gates and you are on the highway. `Ctrl-L` names the road you
  are on. When you reach the next town's stone gates, drive between them to enter.
- **Road reports.** The AADA rates each road out of town as lightly, moderately or heavily travelled
  by outlaws.
- **Not everyone is hostile.** If you keep to your side and don't fire, many drivers pass you
  peacefully. If you shoot first, or drive suspiciously, they shoot back.
- **Packs.** Several blips close together on the radar usually means a pack of outlaws. Most outlaws
  give up once you are out of sight.
- **Repopulation.** Bandits come back slowly to a road you have cleared, so a busy road tends to be
  safer.
- **Salvage.** Get out with `G`, walk to the wreck and search it.
  - A wreck is still there if you come back the same day, but it is stripped overnight. Mines and
    spikes are also gone the next day, smoke clears quickly, and oil lasts a few hours.
  - Your Mechanic skill decides how much you find.
  - Salvaged **ammunition** loads straight into your own weapons of the same type. This is easiest
    with machine guns, since so many enemies carry them.
  - Salvaged **weapons and parts** cannot be fitted to your car; sell them at a salvage yard.
  - A load of salvage counts as one cargo.
  - Flamethrower kills often burn, which leaves nothing to salvage.
- **Plan your route.** Many towns have no garage or no weapon shop. If you cannot repair or rearm,
  you may have to sell the car for scrap and take the bus home.

### 4.8 Courier work

- The AADA offers **three** tasks at a time, and you may ask for any of them. The clerk turns you
  down if:
  - your Prestige is too low;
  - your car is too lightly armed for the cargo's value;
  - you lack the spaces or the weight capacity.
- You may carry **no more than three payloads** at once, and salvage counts as one of them.
- **Late delivery** cuts the pay and costs Prestige. Even unpaid or low-paid jobs build Prestige.
- Only **eight towns have an AADA office** (see [§6.2](#62-town-facilities)). A delivery to any other
  town means driving the next leg with no paying cargo.
- **Run short routes and stack jobs.** The CRPG Addict found a $600 run to Dover not worth the trip.
  His advice was to take two jobs on one short, well-travelled route, such as New York ↔ Boston.
- **Special courier tasks** are offered as your Prestige grows, through clues in rumours at truck
  stops and bars. The player reference card says they are "advantageous to pursue"
  (see [§5.4](#54-special-courier-tasks-optional)).

### 4.9 Clones and death

- **Gold Cross sells a clone** in New York or Boston for $5,000, including one braintape. You can
  only have one clone at a time.
- **When you die,** the clone wakes up in the town **where it was made**, with your current money
  and Prestige. It has the **skills from the latest braintape**.
- **Cars.** The clone keeps all your cars except the one you were driving, which is lost.
- **Braintape updates** cost $3,000 at either Gold Cross. Update after big skill gains.
- **Without a clone**, death ends the game and the driver is erased.
- The CRPG Addict quotes the game's own warning: most duellists without clones do not last a month.

### 4.10 Saving and permadeath

- There is no "save game" menu: the game saves **automatically**.
- **Quit only with `Q`.** While a driver is in play, the DOS version marks that driver's entry in
  `drivers` as in use. A proper quit clears the mark. If the session ends any other way, the driver is
  treated as dead next time. The manual warns about this, and the repository's analysis of the save
  file shows the marker (the first byte of the driver's name is zeroed while they are active).
- After quitting you restart in the truck stop of your town, or of the last town you were in.
- Reloading cannot undo a death: the game wipes a driver who dies without a clone. This is why
  players back up their saves ([§9.3](#93-save-and-file-tricks)).

### 4.11 The casino

There is **no maximum bet**.

**Draw poker.** Five-card draw. You may discard all five cards, and an ace-low straight counts. With
no hand you lose your stake. Payouts count your stake in, so "1 for 1" means you get your stake back:

| Hand | Pays |
|---|---|
| Pair | 1 for 1 (break even) |
| Two pair | 2 for 1 |
| Three of a kind | 3 for 1 |
| Straight | 4 for 1 |
| Flush | 5 for 1 |
| Full house | 7 for 1 |
| Four of a kind | 25 for 1 |
| Straight flush | 70 for 1 |

**Blackjack.**

- The dealer draws until above 16, and **wins ties**.
- **Any hand of five cards without busting wins outright.** So does any hand totalling **exactly 21**.
  This applies to the dealer as well as to you.
- A normal win pays **2 for 1**, i.e. even money.
- A two-card **blackjack pays 3 for 1**, which is better than a real casino's 3:2.

---

## 5. Walkthrough

> **Full spoilers from here on.**

Autoduel has no fixed plot order. You are free to build your career however you like, and the "walkthrough" is
really a career plan that ends in the FBI mission.

### 5.1 Phase 1 — the amateur (Prestige 0–5)

1. **New York, day 0.** Buy body armour at the truck stop, then ask the arena for its schedule.
   Win Amateur Night: hug cover, fight one Kart at a time, and don't waste machine-gun bursts.
2. Each win pays $1,500. Once you have about $3,000 or more, build **car A** from §2.3 at the
   Magnum Motors plant in New York.
3. If you plan to gamble ([§9.2](#92-gameplay-exploits-and-bugs)), do it now. Take the bus from
   New York to Philadelphia and on to Atlantic City, at $100 a leg.
4. Practise in the arena ($20) to learn how the new car handles before taking it on the road.

### 5.2 Phase 2 — courier and vigilante (Prestige 5–40)

1. **Buy a clone** at the New York Gold Cross the moment you have $5,000 to spare. From then on,
   **update the braintape** whenever your skills have risen by a good margin.
2. **Work the AADA in New York, Boston, Albany and Philadelphia.** These towns are close together and
   all have AADA offices. Stack two or three jobs bound for the same town.
3. **Repairs and ammunition are the cost of doing business.**
   - Rearm at weapon shops: New York, Albany, Boston, Baltimore, Buffalo, Dover, Pittsburgh,
     Scranton, Syracuse.
   - Repair at garages: New York, Albany, Boston, Atlantic City, Harrisburg, Manchester, Pittsburgh,
     Washington, Watertown.
   - Philadelphia has neither.
   - Repairs often cost more than an early job pays, so try not to get hit. Oil jets and smoke let
     you run instead of fight.
4. **Sell salvage** at the yards in New York, Boston, Buffalo, Dover, Harrisburg, Pittsburgh,
   Scranton or Washington.
5. **Take mechanic lessons** ($500 for five days) when you are waiting for an arena date anyway.
6. **Listen for rumours** everywhere. Buy the $5 drink at Joe's Bar before listening, and write
   down any rumour that names a **town, a building and a key word**.

### 5.3 Phase 3 — the professional (Prestige 40–99)

1. **Move up a car** (design B, then C). Keep the old cheap car **stored in a garage** for low
   division events, because an expensive car cannot enter low divisions
   ([§8](#8-tips--strategy)).
2. **Tour the City Championships.** Nine towns have arenas: Albany, Atlantic City, Boston, Harrisburg,
   Manchester, New York, Pittsburgh, Washington and Watertown. Each holds a championship every 12
   weeks on its own date, worth $9,500 and +3 Prestige. The CRPG Addict won five or six, including
   New York's twice running. Check the schedules, then use cheap truck-stop rooms ($10 a night) to
   wait for the right date.
3. **Clear outlaw-heavy roads** for Marksmanship and salvage. Do this between championships.
4. Keep the braintape current. You will need the money and the habit for the finale.

### 5.4 Special courier tasks (optional)

As your Prestige rises, rumours start pointing you to a particular **building in a particular town**,
where you must say a **password**. Giving it gets you a special courier job. Four passwords appear in
the DOS program's own text.

| Password | Cargo and destination (from the game text) | Where the job is offered |
|---|---|---|
| **SAN ANTONIO ROSE** | A decoy prize, taken to the **Manchester arena** | A **weapon shop**. A rumour the CRPG Addict saw says "Rose" at the **Scranton** weapon shop; this repository's earlier notes place it in **Dover**. Try Scranton first |
| **LITTLE BIG HORN** | Proof that arena duels are being fixed, taken to the **FBI** | The **Buffalo salvage yard**, per this repository's earlier notes (not confirmed elsewhere) |
| **GREAT WHITE WHALE** | A cloned heart, taken to **Gold Cross in Boston** | **New York**, per this repository's earlier notes (not confirmed elsewhere) |
| **RUMPLESTILTSKIN** | The finale: see §5.5 | The FBI gives you this password |

Other rumours mention a courier wanted at **Joe's Bar in Baltimore** (seen by the CRPG Addict) and a
hand wanted at the **Harrisburg arena** (in the game text, per this repository's earlier notes).

**These tasks are not needed to win.** The CRPG Addict never took any of them. The FBI called him in
when his Prestige reached 99, through regular courier work and championships alone. Do them for the
Prestige and pay, not because the ending depends on them.

### 5.5 The FBI mission — the finale

**Trigger.** Once your Prestige is high enough, a rumour tells you that the FBI wants to see you.
The romanfarraday FAQ gives the threshold as **Prestige 95**. The CRPG Addict got the rumour at 99,
the maximum. Go to the **FBI office in New York**; on the 1985 map's town plan it is on the west
side of town.

**The briefing.** One of Mr. Big's men has got inside Gold Cross, and the outlaws plan a bootleg
braintape operation. Your orders:

1. Go to the **Outlaw HQ in Watertown**.
2. Pose as their courier, giving the password **"Rumplestiltskin"**.
3. Take the braintape they hand you and bring it back to the FBI in New York.

The FBI warns you that you will not have a clone to fall back on for this run.

**Preparation.** Read all of this before you accept the mission.

- **Back up your `drivers` file now** ([§9.3](#93-save-and-file-tricks)). At Watertown the outlaws
  tell you they have **killed your clone**, so a death on the way back ends the game.
- Bring your best car **fully repaired**, with full ammunition (or lasers and a full battery), fresh
  body armour and full health.
- **Escape gear matters more than firepower.** The CRPG Addict counted about 6–10 hostile cars on the
  way out and **10–15 on the way back**, against 2–6 on a normal trip.
  - Oil jets and smokescreens let you drive past attackers without fighting them.
  - **You do not have to kill anyone to win.** Racing past opponents that are stuck in oil or smoke
    is enough.

**The route** (the one the CRPG Addict used):

| Leg | Notes |
|---|---|
| New York → **Albany** | Albany has a garage, a weapon shop and an AADA office: **last full service stop**. Repair, recharge and rearm here |
| Albany → **Syracuse** | Syracuse has a weapon shop but **no garage**. Its abandoned downtown buildings shelter muggers, so don't wander |
| Syracuse → **Watertown** | Watertown has a garage and an arena but **no weapon shop**, and more abandoned buildings with muggers. Find the Outlaw HQ in town, say the password and collect the tape |
| Watertown → Syracuse → Albany → **New York** | The way home is far busier. The Addict needed about six reloads to get back, four of them on the **narrow Albany–New York stretch**, where several cars attacked at once. Recharge and rearm in Albany before the last leg |

Once you are exposed as the FBI's courier, outlaws on the street know who you are. Spend no more time
in town, and no more time in bars, than you need.

**The ending.** Deliver the braintape to the FBI in New York. You are told the evidence will put
Mr. Big away for a very long time, and to read tomorrow's paper. A mock newspaper front page follows,
then the "Congratulations for completing AUTODUEL" screen. Your driver stays in play, and you can keep
duelling.

---

## 6. Maps

The repository has **no maps decoded from the game files** for Autoduel. The tables below were
**transcribed from the original 1985 *AADA Northeast Sector* road map** packed with the game. The
scan used is on the Museum of Computer Adventure Game History site:
<https://www.mocagh.org/origin/autoduel-map.jpg>.

- The town list matches the sixteen towns in the DOS program's town data file.
- The CRPG Addict's DOS playthrough agrees with the map wherever the two can be compared: the
  New York–Albany–Syracuse–Watertown route, the New York–Philadelphia–Atlantic City bus route,
  Syracuse having no garage, Watertown having no weapon shop, and Albany having both.

### 6.1 The road network

The roads below are listed as they are drawn on the map. The map gives several roads names, and some
branch off another road just outside a town, as noted.

| # | Road (map name) | Connects |
|---|---|---|
| 1 | North-South Expressway | Watertown — Syracuse |
| 2 | N.Y. State Thruway (west) | Buffalo — Syracuse |
| 3 | N.Y. State Thruway (east; leaves Route 81 just south of Syracuse) | Syracuse — Albany |
| 4 | Route 81 | Syracuse — Scranton |
| 5 | N.Y. State Thruway (south) | Albany — New York |
| 6 | Mass. Turnpike | Albany — Boston |
| 7 | Interstate 93 | Boston — Manchester |
| 8 | Interstate 95 | Boston — Providence |
| 9 | Route 84 | Scranton — New York |
| 10 | Route 91 | Scranton — Harrisburg |
| 11 | Pennsylvania Turnpike (west) | Pittsburgh — Harrisburg |
| 12 | Route 83 | Harrisburg — Baltimore |
| 13 | Pennsylvania Turnpike (east; leaves Route 83 just south of Harrisburg) | Harrisburg — Philadelphia |
| 14 | Balt.-Wash. Parkway | Baltimore — Washington |
| 15 | New Jersey Turnpike | Philadelphia — New York |
| 16 | Atlantic City Expressway | Philadelphia — Atlantic City |
| 17 | Route 13 (leaves the road just south-west of Philadelphia) | Philadelphia — Dover |

**Roads out of each town**, worked out from the table above:

| Town | Roads lead to |
|---|---|
| Watertown | Syracuse |
| Buffalo | Syracuse |
| Syracuse | Watertown, Buffalo, Albany, Scranton |
| Albany | Syracuse, New York, Boston |
| Boston | Albany, Manchester, Providence |
| Manchester | Boston |
| Providence | Boston |
| New York | Albany, Scranton, Philadelphia |
| Scranton | Syracuse, New York, Harrisburg |
| Pittsburgh | Harrisburg |
| Harrisburg | Scranton, Pittsburgh, Baltimore, Philadelphia |
| Philadelphia | New York, Harrisburg, Atlantic City, Dover |
| Atlantic City | Philadelphia |
| Dover | Philadelphia |
| Baltimore | Harrisburg, Washington |
| Washington | Baltimore |

Eight towns are dead ends, reached by a single road: Watertown, Buffalo, Manchester, Providence,
Pittsburgh, Atlantic City, Dover and Washington. A delivery to a dead end always means driving back
out the same way.

### 6.2 Town facilities

These facilities are read from the icon row printed under each town on the 1985 map. ● means the
town has the facility; every town has a truck stop.

| Town | Garage | Weapons | Arena | Salvage | Joe's Bar | AADA | Gold Cross | Assembly | Other |
|---|---|---|---|---|---|---|---|---|---|
| Albany | ● | ● | ● | | ● | ● | | | Muggers in abandoned buildings (CRPG Addict) |
| Atlantic City | ● | | ● | | | | | | **Casino** |
| Baltimore | | ● | | | ● | ● | | | **Hotel** ($200 a night) |
| Boston | ● | ● (catalogue showroom) | ● | ● | ● | ● | ● | ● | |
| Buffalo | | ● | | ● | | ● | | | |
| Dover | | ● | | ● | | | | | |
| Harrisburg | ● | | ● | ● | | | | | |
| Manchester | ● | | ● | | | ● | | | **Origin Systems** |
| New York | ● | ● | ● | ● | ● | ● | ● | ● | **FBI**; vehicle weapons must be covered or unloaded downtown, and the militia enforces it |
| Philadelphia | | | | | ● | ● | | | **Panthera Pets**; no repairs and no weapons |
| Pittsburgh | ● | ● | ● | ● | ● | ● | | ● | |
| Providence | | | | | | | | | Truck stop only |
| Scranton | | ● | | ● | | | | | |
| Syracuse | | ● | | | | | | | Muggers in abandoned buildings |
| Washington | ● | | ● | ● | | | | | |
| Watertown | ● | | ● | | | | | | Muggers in abandoned buildings; Outlaw HQ (finale) |

What the table means for planning:

- **Courier hubs** (towns with an AADA office): Albany, Baltimore, Boston, Buffalo, Manchester,
  New York, Philadelphia, Pittsburgh.
- **Full-service towns**: New York, Boston and Pittsburgh have everything except, in Pittsburgh's
  case, Gold Cross.
- The road map's text says Baltimore has an arena (Irsay Memorial). However, its icon row shows no
  arena icon, and the CRPG Addict did not mention one.

**Town plans.** The map prints small plans of four towns. They show these buildings:

- **New York**: assembly plant, salvage yard, truck stop, garage, AADA, Joe's Bar, Gold Cross, arena,
  weapon shop, and the FBI on the west side.
- **Boston**: Gold Cross, Joe's Bar, weapon shop, truck stop, garage, assembly plant, arena, salvage
  yard, AADA.
- **Pittsburgh**: AADA, Joe's Bar, garage, arena, weapon shop, truck stop, assembly plant, salvage
  yard.
- **Manchester**: garage, AADA, Origin Systems, arena, truck stop.

The plans are art from 1985, and the on-screen layouts may differ in detail.

---

## 7. Reference

### 7.1 Car construction tables

These come from the manual's *Vehicle Design Tables*. The weapon prices, weights, spaces and damage
points were also read out of the DOS program's own data tables and match the manual.

**Bodies**

| Body | Price | Weight (lb) | Max load (lb) | Spaces | Armour $/pt | Armour lb/pt | Handling class (L/I/H susp.) |
|---|---:|---:|---:|---:|---:|---:|---|
| Subcompact | $300 | 1,000 | 2,300 | 7 | $11 | 5 | 1 / 2 / 3 |
| Compact | $400 | 1,300 | 3,700 | 10 | $13 | 6 | 1 / 2 / 3 |
| Mid-sized | $600 | 1,600 | 4,800 | 13 | $16 | 8 | 1 / 2 / 3 |
| Luxury | $800 | 1,800 | 5,500 | 19 | $20 | 10 | 1 / 2 / 3 |
| Station wagon | $800 | 2,100 | 5,500 | 21 | $20 | 10 | 0 / 1 / 2 |
| Pickup | $900 | 2,100 | 6,500 | 24 | $22 | 11 | 0 / 1 / 2 |
| Van | $1,000 | 2,000 | 6,000 | 30 | $30 | 14 | 0 / 1 / 2 |

**Chassis and suspension**

| Option | Effect | Price |
|---|---|---|
| Light chassis | Max load −10% | −20% of body price |
| Standard chassis | — | — |
| Heavy chassis | Max load +10% | +50% of body price |
| Extra-Heavy chassis | Max load +20% | +100% of body price |
| Light suspension | Base handling class | Included |
| Improved suspension | +1 handling class | +100% of body price |
| Heavy suspension | +2 handling class | +150% of body price |

**Power plants**

| Plant | Cost | Weight | Spaces | DP | Power | Top speed |
|---|---:|---:|---:|---:|---:|---:|
| Small | $500 | 500 | 3 | 5 | 1,000 | 70 |
| Medium | $1,000 | 700 | 4 | 8 | 2,300 | 80 |
| Large | $2,000 | 900 | 5 | 10 | 3,600 | 90 |
| Super | $3,000 | 1,100 | 6 | 12 | 5,000 | 90 |

Acceleration is 5 mph if power is at least ⅓ of the weight, 10 mph at ½, and 15 mph at 1×.

**Tyres** (prices and weights are per tyre; all four must match)

| Tyre | Cost | Weight | DP |
|---|---:|---:|---:|
| Standard | $50 | 30 | 4 |
| Heavy-Duty | $100 | 40 | 6 |
| Puncture-Resistant | $200 | 50 | 9 |
| Solid | $500 | 75 | 12 |

Solid tyres are immune to spikes.

**Weapons**

The **DP** column is how many hits the *weapon itself* can take before it is destroyed. It is not the
damage the weapon does.

| Weapon | Cost | Weight | Spaces | DP | Ammo $/round | Ammo lb/round | Mounts | Notes |
|---|---:|---:|---:|---:|---:|---:|---|---|
| Machine gun | $1,000 | 150 | 1 | 3 | $25 | 2 | Any | Cheap all-rounder; its ammo is the commonest salvage |
| Flamethrower | $550 | 465 | 3 | 3 | $25 | 5 | Back/sides | Short range, wide spread; leaves a smoke cloud behind you; burns kills, so they can't be salvaged |
| Rocket launcher | $1,050 | 215 | 3 | 3 | $35 | 5 | Any | Hits harder than the MG but is less accurate; fast targets dodge it |
| Recoilless rifle | $1,550 | 315 | 3 | 5 | $35 | 5 | Any | MG accuracy with rocket punch; "the duellist's favourite" |
| Anti-tank gun | $2,050 | 615 | 4 | 6 | $50 | 10 | Front/back | Hardest hitter short of the laser; very heavy |
| Laser | $8,000 | 500 | 2 | 2 | — | — | Any | Runs off the battery (99 shots on a full charge); useless if the plant is destroyed |
| Minedropper | $550 | 165 | 3 | 3 | $50 | 5 | Back | Kills pursuers and tyres; don't reverse over your own mines |
| Spikedropper | $150 | 40 | 2 | 5 | $20 | 5 | Back | Cheap; no effect on solid tyres |
| Smokescreen | $300 | 40 | 2 | 5 | $10 | 5 | Back/sides | Fire through smoke is much less accurate |
| Paint sprayer | $400 | 25 | 1 | 2 | $10 | 2 | Back/sides | A hit smears the enemy's windscreen until the wipers clear it |
| Oil jet | $250 | 25 | 2 | 3 | $10 | 2 | Back | Slick makes enemies slow down and spin out; the courier's friend |
| Heavy rocket | $200 | 100 | 1 | 2 | — | — | — | Single shot, can kill outright; best at close range |

The manual's text calls the heavy rocket "only $100", but its own table and the DOS program both say
**$200**.

The on-screen tracers tell you what is shooting at you: a dotted line is machine-gun fire, large
dots are a recoilless rifle, dashes are a laser, and rocket shapes are rockets.

### 7.2 Services price list

| Item | Price |
|---|---:|
| Joe's Bar drink | $5 |
| Truck-stop room (per night) | $10 |
| Arena practice | $20 |
| Battery recharge (truck stop or garage) | $50 |
| Retrieve a stored car (paid on collection) | $50 |
| Bus to the next town (takes one day) | $100 |
| Gold Cross treatment (per health point; one week each) | $100 |
| Hotel Baltimore (per night) | $200 |
| Body armour (+3 points) | $250 |
| Mechanic lessons (five days) | $500 |
| Braintape update | $3,000 |
| Clone (includes one braintape) | $5,000 |
| Money cap | $999,999 |

### 7.3 Arena events

| Event | Who may enter | Notes |
|---|---|---|
| Amateur Night | On foot; under $5,000 cash **or** Prestige under 6 (in practice, it ends at Prestige 6) | Loaned Killer Kart, 5 opponents, $1,500 prize, no salvage. Weekly, plus any Saturday without a championship |
| Division 5 / 10 / 15 / 20 | Your own car, valued at or below the division's $ figure (in thousands) | Weekly at each arena. You may enter a higher division than your car's |
| Unlimited | Any car | Laser vans and luxury cars |
| City Championship | Any car | Every 12 weeks per arena; $9,500 and +3 Prestige |

### 7.4 Car design archetypes (from the *New Driver's Guide*)

| Name | Idea |
|---|---|
| Turtle | Maximum armour, small plant. Deadly in the arena, poor at carrying cargo |
| Rabbit | Big plant, light armour, smoke and oil behind. Runs from everything; avoid corners |
| Killer rabbit | A rabbit with heavy weapons facing **back**: get in front and kill the pursuers |
| Kali | At least one weapon facing every direction |
| Flex | A good chassis that upgrades over time, e.g. MG and spikes at first, laser, mines and smoke later |
| Mauler | One or two very heavy front weapons, heaviest armour in front; rams, then fires |
| Hauler | The courier car: moderate armour, one good front gun, one or two weapons to the sides or back |

---

## 8. Tips & strategy

**Money.**

- Early jobs and arena purses often pay less than the repairs they cause. The money comes from:
  - avoiding damage;
  - stacking courier jobs;
  - championship purses;
  - (for many players) the casino.
- Don't overbuy. Your car's value decides your arena **division**. The CRPG Addict locked himself
  out of the lower divisions by buying an expensive car too early.
- You can own up to eight cars. Keep a cheap, well-armed car stored for the low divisions and a big
  car for the road. Retrieving a stored car costs $50.
- Salvage is a minor income. Its main value is **free machine-gun ammunition** taken from the many
  machine-gun-armed outlaws.

**Building.**

- Buy better suspension and leave free spaces. Couriers need cargo space, and so does salvage.
- Choose tyres carefully, because you can never change the type later. Puncture-Resistant or Solid
  tyres stop spikes and mines from crippling a mid-game car.
- Armour the **front and back** heaviest. Most road fights end up nose-to-tail, and enemies tend to
  ram rather than keep their distance.
- **Rear-facing weapons are very strong.** The road AI mostly chases you, firing as it comes. The
  manual's "killer rabbit" design and several players' experience agree on this.

**Fighting.**

- Don't shoot first on the highway. Many drivers are not outlaws and will pass you peacefully.
- Take one opponent at a time, in the arena as on the road.
- Pin enemies against fences and walls. Lead pursuers through your own oil, mines or spikes, and
  avoid theirs. If you must cross a slick, go slowly; at high speed you spin into a wall.
- Use the **radar** to line up shots at cars that are not yet on screen.
- Check `Ctrl-C` for ammunition before every fight. Holding the fire button empties a magazine
  quickly.
- If a side's armour is gone, turn that side away. Any weapon on that side is the next thing to be
  destroyed.

**Survival.**

- Clone first, then upgrade. Without a clone a single bad trip ends the game.
- Make your clone in the town you use as a base. That is where the clone will wake up after a
  death, and a stored car there gets you moving again straight away.
- Update the braintape after big skill gains: a clone restored from an old tape loses everything
  since.
- Check the AADA road report before long trips. Know where the next garage and weapon shop are; see
  [§6.2](#62-town-facilities).

**Time.**

- Every big action uses up a day. Combine repairs and rearming in the same town on the same day where
  you can, then sleep for $10.
- To wait for an arena date, book several nights at the truck stop in one go.

**Common mistakes.**

- Closing DOSBox instead of pressing `Q`. This costs you the driver.
- Taking jobs to towns without an AADA office and then driving back empty.
- Stopping in Philadelphia (no repairs, no weapons) or Providence (truck stop only) with a
  damaged car.
- Going into the abandoned buildings in Albany, Syracuse or Watertown, where you get mugged.
- Starting the finale without a backup of `drivers`.

---

## 9. Cheats & exploits (no trainer needed)

Tags: **[Verified]** means confirmed by two independent sources, or by this repository's own analysis
of the DOS program and save file. **[Reported]** means one source only. Version caveats are given with
each item.

### 9.1 Built-in cheat codes, debug modes and launch switches

**No built-in cheat codes, debug keys, hidden menus or command-line switches are known for the DOS
version.** None appears in:

- the CRPG Addict's three Autoduel posts and their reader comments;
- the GameBanshee and Wikipedia entries;
- the manual and reference card;
- this repository's disassembly notes on `AUTODUEL.COM` and `AUTODUEL.OVL`, which record no debug
  menu.

A second research pass searched the web again for cheats, money tricks and the courier passwords.
It found no cheat-site entry for the game: Eli's Software Encyclopedia's "Cheats or Easter Eggs"
section for the PC box is empty.

A cash trick reported for the **Commodore 64** version involves building a car at the garage whose
cost goes over your available funds. The player who reported it could not make it work on the Amiga.
It has not been confirmed on the PC and is not listed here as a DOS cheat.

### 9.2 Gameplay exploits and bugs

- **The casino as a money machine — [Verified].**
  - The house rules from the manual are generous to the player. Five-card hands and exact 21s win
    outright, a blackjack pays 3 for 1, and draw poker returns your stake on any pair. There is also no
    betting limit.
  - The CRPG Addict played blackjack with a Martingale (double-after-loss) system and won about
    **$50,000**. He says the odds favour the player enough that save-scumming is unnecessary.
  - Other players report reaching any sum they wanted by combining the casino with save-scumming
    ([§9.3](#93-save-and-file-tricks)).
  - A reader's poker method: bet about 10% of your cash, keep any pair, otherwise redraw all five,
    and wait for the 25-for-1 four of a kind [Reported].
  - Getting to Atlantic City: New York → Philadelphia → Atlantic City by bus, $100 a leg.
- **The tax man near the cap — [Reported].**
  - Money cannot go above $999,999 [Verified: DOS money format].
  - One reader warns that winning more than about **$910,000** brings a bill of **$350,000** in back
    taxes and fees. A second reader mentions reaching "max cash … minus taxes".
  - Stop gambling below $900,000.
- **Rear-facing weapons beat the chase AI — [Verified].** Road outlaws nearly always chase you and
  fire as they come. Two separate CRPG Addict readers played whole games with every weapon facing
  back, simply running and firing. The manual's "killer rabbit" design describes the same idea.
- **Reversing with a rear flamethrower — [Verified].** Several players recommend backing towards
  enemies with a back-mounted flamethrower. The flamethrower's wide spread and smoke cloud make it
  very effective at close range; one reader calls the computer version "far too powerful" next to the
  board-game original.
- **You can win without fighting — [Verified].** The manual's courier advice says to lay oil and
  smoke and drive on. The CRPG Addict finished the Watertown finale by racing past enemies stuck in
  oil slicks and smoke, and notes there is no boss fight.
- **Amateur Night as a free first income — [Verified].**
  - Amateur Night needs no car and pays $1,500 per win (manual).
  - You can repeat it while you are under the Prestige limit. The CRPG Addict found it closed at
    Prestige 6. Another reader calls doing Amateur Night "until they won't let you in anymore" a
    vital part of the early game.
  - One reader says you keep any salvage from these fights. The manual says salvage is impossible on
    Amateur Night, so don't count on it.
- **Selling courier jobs at Joe's Bar — [Verified].** Take an AADA job, then sell the cargo to the
  fence at Joe's Bar for quick cash. This is documented in the manual and confirmed by the CRPG
  Addict. It **costs Prestige**, and the manual warns that you "may eventually run afoul of the law".
  Only worth it in an emergency.
- **Skipping the special-courier chain — [Reported].** The FBI finale seems to depend on Prestige
  alone. The CRPG Addict reached Prestige 99 through ordinary courier work and championships, never
  took a special task, and was still called in by the FBI.
- **Stacking courier jobs — [Verified].** You may carry up to three payloads (manual). Taking two or
  three jobs for the same short route pays far better than single long hauls (CRPG Addict).
- **Arenas repeat themselves — [Reported].** One player notes that each arena event plays out the
  same way every time, so a plan that works once keeps working.
- **Firing-angle blind spot — [Reported].** One player says a particular strong opponent can only
  fire along 45° lines while your car can aim at 22.5°. Sit on the in-between angle and he cannot hit
  you. The opponent is not named, and we could not confirm this.
- **Radar aiming — [Reported].** Lining your car up on a radar blip lets you hit cars that are not yet
  on screen.
- **Unconfirmed reports, not recommended.**
  - One reader describes front-mounted flamethrowers, armour beyond the weight limit, and cars that
    pass through solid objects above a certain speed. The manual forbids front flamethrowers, the
    version is unknown, and it most likely involved edited cars.
  - The CRPG Addict saw arena battles start with his car stuck on a fence. That bug was in the
    **C64** version.

### 9.3 Save and file tricks

- **Back up the `drivers` file — [Verified].**
  - The DOS version keeps all four driver slots in the single file `drivers`, in the game folder. It
    has no checksum, and the game only checks its length (repository save-file analysis).
  - Quit with `Q`, then copy the file somewhere safe. Copy it back to restore that point.
  - The CRPG Addict backed up his driver between towns and restored after deaths, about 20 times in
    a full game, a third of them during the finale. Other readers describe the same thing with
    copied disks on the C64.
  - Only copy the file while the game is **not** running. While a driver is in play, the copy on
    disk carries an "in use" mark ([§4.10](#410-saving-and-permadeath)).
- **Back up before the finale — [Verified].** The outlaws kill your clone at Watertown, so without a
  backup a death on the way home is permanent (CRPG Addict; the game's own briefing text).
- **Save-scumming at the casino — [Verified].** Back up `drivers`, gamble, keep the file after wins
  and restore it after losses. Several CRPG Addict readers describe saving after every win. On the
  DOS version you can also use **DOSBox-X save states**, without leaving the casino.
- **Counting cards with save states — [Reported].** One reader says the blackjack game deals from a
  real deck: save a state, draw to see the coming cards, restore, then hit or stand accordingly. The
  CRPG Addict believes there is no deck, so this is disputed.
- **Copying a driver from inside the game — [Reported].** Choosing **Activate an Old Driver** or
  **Create a New Driver** at the start menu offers to save the current driver first (manual; one
  reader). On the disk versions this went to a spare disk. How the DOS version handles it is not
  documented in our sources.
- **DOSBox speed — [Reported].** One DOSBox player found 3,000 cycles fast enough to win arena
  fights but impossible on the road. 1,100 was reasonable, and 800 better still. Slowing the
  emulator makes the real-time road fights easier.
- **Mouse steering — [Reported].** The CRPG Addict found mouse steering much easier than the keyboard
  or a joystick in DOSBox.
- **No re-roll needed.** Character creation is a fixed 50-point allocation with no dice, so there is
  nothing to re-roll.
- **No difficulty settings.** The game has no difficulty options.
- **Not confirmed.** The manual says quitting with `Q` on the road or in the arena puts you back at
  the last town's truck stop. That *could* be a way out of a losing fight, but none of our sources
  says whether your car's damage and ammunition at that moment are kept. Treat it as unconfirmed.

For direct memory/save editing, see the [Autoduel trainer](../AutoduelTrainer/README.md).

---

## 10. Sources

**Confidence legend.** **[Verified]** means two independent sources, or this repository's own
binary or save-file evidence. **[Reported]** means a single source. Untagged facts in §§1–8 come from
the manual, the road map, or this repository's analysis of the DOS program, as stated in the text.

**This repository**

- `AutoduelTrainer/docs/reverse-engineering.md`. The DOS program's memory layout, the
  `drivers` save format (four slots, 18,800 bytes, no checksum, the "in use" marker), the money cap,
  the weapon data tables, the town list, and the special-courier passwords and cargo found in
  `AUTODUEL.OVL`.
- `AutoduelTrainer/docs/strategy-guide.md`. The earlier strategy notes. These were cross-checked,
  and several points are corrected here (see the report).
- `AutoduelTrainer/Trainer/Memory/GameInput.cs`, `MainViewModel.cs`. The DOS quit and reload key
  sequence.
- [Autoduel trainer README](../AutoduelTrainer/README.md).

**Original documentation**

- *Autoduel Manual & New Driver's Guide* (Origin Systems, 1985). Scan:
  <https://mocagh.org/origin/autoduel-manual.pdf>. Source of all game rules, prices and design
  tables.
- *Autoduel Player Reference Card* (C64 edition, 1985). Quit and save rules, and the special
  courier task hint: <https://www.mocagh.org/origin/autoduel-refcard.pdf>.
- *AADA Northeast Sector* road map (1985). Roads, town facilities and town plans:
  <https://www.mocagh.org/origin/autoduel-map.jpg>. Index page:
  <https://www.mocagh.org/loadpage.php?getgame=autoduel>.

**Web**

- The CRPG Addict, "Game 10: AutoDuel (1985)" and its reader comments (DOSBox cycles, poker method,
  firing-angle trick, backing away on Amateur Night, save copying, the toolkit):
  <http://crpgaddict.blogspot.com/2010/03/game-10-autoduel.html>.
- The CRPG Addict, "Revisiting: Autoduel (1985)" (DOS keyboard and mouse controls, the Amateur Night
  limit, the Martingale casino run, division by car value, rear-weapon tactics):
  <http://crpgaddict.blogspot.com/2016/03/revisiting-autoduel-1985.html>.
- The CRPG Addict, "Autoduel: Won! (With Final Rating)" (the FBI trigger at Prestige 99, the
  Watertown route and enemy counts, the ending, the championship purse, the tax warning, card
  counting, Amateur Night on Fridays):
  <http://crpgaddict.blogspot.com/2016/03/autoduel-won-with-final-rating.html>.
- Museum of Computer Adventure Game History, Autoduel page (scans of the manual, reference card, road
  map, box and toolkit): <https://www.mocagh.org/loadpage.php?getgame=autoduel>. The UK edition of
  the manual (<https://www.mocagh.org/origin/autodueluk-manual.pdf>) has the same text as the US one.
- Wikipedia, "Autoduel" (release history, designers, the 2018 source-code request):
  <https://en.wikipedia.org/wiki/Autoduel>.
- GameBanshee, "Autoduel" (summary of the skills and the Mr. Big ending):
  <https://www.gamebanshee.com/games/autoduel.html>.
- romanfarraday, *Autoduel FAQ/Walkthrough* (GameFAQs). The page refused automated access (HTTP 403),
  so only the "Prestige 95" threshold, seen in a search-result excerpt, is used here [Reported]:
  <https://gamefaqs.gamespot.com/pc/581537-auto-duel/faqs/67794>.
- Eli's Software Encyclopedia, entry for the 1988 US/Canada 5¼-inch PC release of *AutoDuel*
  (copyright year, system requirements, empty cheats section):
  <https://elisoftware.org/wiki/AutoDuel_(PC,_5_1/4%22_Disk)_Origin_Systems_-_1988_USA,_Canada_Release>.
- The Museum of Computer Adventure Game History's Autoduel page has a C64 reference card and a
  Macintosh card, but **no IBM PC card**, so the DOS driving keys are still undocumented.
- Second pass: four web searches (the three special-courier passwords; cheats and money tricks; the FBI
  Prestige threshold, twice). None found the GameFAQs text or any other source for the FBI threshold
  or the password-job locations; the Wayback Machine copy of the FAQ could not be fetched with the tools
  available. **Still unconfirmed:** the DOS driving keys, whether the PC version has any copy
  protection, the FBI threshold (95 or 99), and where the San Antonio Rose, Little Big Horn and
  Great White Whale jobs are offered.
- These sites also refused automated access, so nothing from them is used: the Neoseeker copy of
  that FAQ, the Apple II FAQ on GameFAQs, MobyGames, StrategyWiki, Lemon64, the Amiga Hall of Light
  and Abandonia. Readers with a browser may find more detail on the special courier tasks there.
