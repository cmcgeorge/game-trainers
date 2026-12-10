# Roadwar 2000 — Clue Book & Strategy Guide

*Jeffrey A. Johnson (design) / Strategic Simulations, Inc. (SSI), 1986 · Covers: IBM PC DOS "Version PC 1.0" (PC conversion by Edward Haar) under DOSBox*

> **Spoiler levels.** Sections 1–4 are spoiler-light. Section 5 (Campaign guide) and the maps are full spoilers — section 5.4 gives away the whole endgame, including the password.

## Contents

1. [The game at a glance](#1-the-game-at-a-glance)
2. [Getting started](#2-getting-started)
3. [Controls](#3-controls)
4. [How the game works](#4-how-the-game-works)
5. [Campaign guide](#5-campaign-guide)
6. [Maps](#6-maps)
7. [Reference](#7-reference)
8. [Tips & strategy](#8-tips--strategy)
9. [Cheats & exploits (no trainer needed)](#9-cheats--exploits-no-trainer-needed)
10. [Sources](#10-sources)

---

## 1. The game at a glance

**Premise.** It is 1999. A sect has spread an engineered bacterium across North America, the
bombs that did go off have left cities glowing, and an inoculated invasion force is coming ashore
along the coasts and up through Mexico. Government has collapsed. You lead a road gang — a convoy
of scavenged vehicles and the people riding in them — across the ruins.

**Win condition.** A secret lab, the **Government Underground Biolab (G.U.B.)**, needs eight
scientists who were cut off when the country fell apart. Once your gang controls enough cities, the
G.U.B. makes contact. You find the lab, agree to work for it, then search the continent for the
eight scientists and deliver them. Deliver the last and you win. (Details in §5.4.)

**What kind of game it is.** A turn-based strategy and logistics game with light role-playing
trappings. The "characters" are your vehicles and your crew, graded in five ranks. Most of the play
is moving one square at a time across two overland maps, searching for loot, people and vehicles,
and keeping food and fuel ahead of consumption. Road battles can be fought on a tactical map,
quickly auto-resolved, or resolved abstractly. The CRPG Addict finished it in about 23 hours and
called it a strategy game more than an RPG; *ST-Log*'s reviewer reckoned on "50+ hours".

**Scale.** 120 cities on two 48 × 42 overland maps (West and East); 19 vehicle types; a fleet of up
to 15 vehicles; crew in the hundreds.

**Versions.** Roadwar 2000 first appeared on the Apple II and Commodore 64 in 1986. Wikipedia gives
1986 for the MS-DOS version too, but the PC program's own credits screen reads "Copyright (C)
1986,1987" and its title screen "(C) 1987 S.S.I.". So the PC conversion dates from 1987, which
agrees with this repo's notes.
Westwood Associates later ported it to the Amiga, Atari ST and Apple IIGS, which added mouse menus
and changed several keys (see §3.6). The sequel is *Roadwar Europa* (1987). This guide covers the
PC build that identifies itself as **"Version PC 1.0 — PC Version by Edward Haar"**.

**Running it today.** The game is not sold on GOG or Steam (it sits on GOG's wish-list "dreamlist").
Under DOSBox, mount the game folder and run `START.EXE`. Saves go into the folder you started
from (see §9.3), so start it from inside the game folder. Pick **RGB** at the display prompt.

**Copy protection.** The PC build has no disk check. It does carry a six-question **manual quiz**
(§9.3 has every question and its answer), so keep the manual — or this guide — to hand.

---

## 2. Getting started

### 2.1 The start-up prompts

1. **Press any key** at the title, then at the credits.
2. **Display mode** — `RGB`, `COMPOSITE` or `B/W`. The program's own prompt reads "Press SPACE bar
   to Continue / Press any other key to Change", so Space accepts and any other key cycles. (SSI's
   IBM sheet words this the other way round; the program wins.) RGB is right for DOSBox.
3. **Select keyboard Setup (1 or 2)** — see §3.1. This is the one choice that matters.
4. **Adjust screen? (y/n)** and **Adjust Color?** — `n` unless the picture is off-centre or the
   colours look wrong. You can come back to both later with `Y` (§3.2).
5. **DO YOU WISH TO RECALL A SAVED GAME?** — `Y` loads a save; `N` starts fresh and asks
   **WHAT WILL YOU NAME YOUR GANG?** (up to 20 characters). The game then decides who holds
   each city and starts you off.

### 2.2 What you start with

There is no character creation — you get a gang leader, a handful of men and one car. The CRPG
Addict started with **eight men, one vehicle and 80 cargo spaces** (80 spaces is the carrying
capacity of a sports car), and the manual's J. J. Jennings remembers starting "with 1 hot rod" and
"6 or 8 good old boys". If your whole band is wiped out the game is over ("YOUR BAND IS DEAD AND
SO ARE YOU").

### 2.3 The first hour

The manual's best advice is in the players' notes, and it is right:

1. **Wheels first.** Press `V` (search for vehicles) constantly and take anything with mass —
   capacity grows with the *square* of a vehicle's mass (§4.3).
2. **Then a couple of dozen good men** to protect them — not hundreds. Every crew member eats one
   food every night.
3. **Then food and fuel**, then numbers.
4. **Scout every town before you enter it** (`C`) and leave at once if invaders hold it.
5. **Save often** (`S`). Nothing stops you keeping several saves.

A sound first target: get a **bus** (980 spaces, 101 crew) or a **trailer truck** (2,000 spaces,
101 crew). Everything smaller is a stepping stone.

---

## 3. Controls

### 3.1 Overland movement

`Select keyboard Setup (1 or 2)` chooses how directions are entered.

```
   SETUP 1 — number row (the manual's rosette)        SETUP 2 — numeric keypad "diamond"

          8   1   2                                     Home   Up   PgUp
            \ | /                                           \  |  /
          7 - + - 3                                   Left  -  +  -  Right
            / | \                                           /  |  \
          6   5   4                                     End  Down  PgDn
```

Setup 1 is the scheme the manual, the CRPG Addict and every printed reference use: 1 is north and
the numbers run clockwise. Setup 2 is the numeric keypad. SSI's IBM instruction sheet draws it with
the arrows for the four compass points and Home/End/PgUp/PgDn for the diagonals. The program's own
setup screen draws the same keys by their keypad digits (`7 8 9 / 4 6 / 1 2 3`), so 8 is north, 9
north-east, and so on. Whether the number-row digits also work in Setup 2 has not been checked; use
the keypad. Each move covers 50–75 miles and takes about two hours of game time.

### 3.2 Overland commands

Not every command works from every menu; the game ignores keys that do not apply, so trying a key
costs nothing.

| Key | Command | Notes |
| --- | --- | --- |
| `1`–`8` | Move | Setup 1 rosette above. "NOT ENOUGH GAS", "PROHIBITIVE TERRAIN" and "MAP EDGE" refuse the move |
| `A` | Abandon vehicle | Asks for the vehicle number; the rest renumber |
| `C` | Scout the city | Send scouts by rank. Some do not return; the report can be "NO LUCK" or only "SEEMS TO BE CONTROLLED BY…" |
| `D` | Drop supplies | Food, tires, fuel, guns or medical supplies |
| `E` | Empire status | Controlled cities, scientists with you and at the G.U.B. |
| `F` | Fix tires | Uses spare tires to repair flats |
| `G` | Gang status | Gang stats, then vehicle stats; `<` `>` page through vehicles, `X` exits |
| `H` | Heal with antitoxin | One unit treats 50 crew; everyone is treated at once |
| `I` | Initialise save disk | PC build: only tells you to use DOS `FORMAT` |
| `K` | Check cache | What you have stored in this city |
| `L` | Search for loot | Not in forest or desert |
| `M` | Manpower report | Crew by rank |
| `P` | Search for people | Foot-gangs, cronies, healers, agents, scientists |
| `Q` | Quit |  |
| `R` | Recall saved game | Remember to save first |
| `S` | Save game | Save menu: `L` directory, `D` delete, `S` save, `C` continue, `Q` quit |
| `T` | Transfer to/from cache | Metropolitan areas only |
| `U` | Use Radio Direction Finder | Then `1` or `2` to choose a homer |
| `V` | Search for vehicles | The main way to grow the fleet |
| `X` | Examine supplies | One-screen inventory; shows **stored** fuel (see §4.4) |
| `Y` | Display options | Re-centre the screen, change colours, set message delay 1 (short) – 9 (long) — from SSI's IBM sheet |

After each move the game prompts **WILL YOU MOVE (1-8) OR SEARCH FOR (L)OOT, (P)EOPLE, OR
(V)EHICLES?** — the three searches are the heart of the game.

### 3.3 Encounter prompts

| Situation | Choices |
| --- | --- |
| Foot-gang sighted | `W` wait · `S` send envoys · `L` leave · `F` fire a volley |
| Sending envoys | Number per rank; **0 envoys backs out** to the previous menu |
| Loot found | `T` take it |
| Supplies that will not fit | `T` take or `L` leave the remainder — or, in a city, `C` cache it |
| Salvageable vehicle | `T` take it · `L` leave it. You need someone to drive it; at your vehicle limit the game asks which vehicle to drop |
| Crony offers to join | `Y`/`N` — accepting replaces your current one of that kind |
| Bureaucrats' fine | Pay 10% of your goods, or refuse ("YOU'LL BE SORRY!") |
| Road gang approaching | **FIGHT DETAILED ROAD COMBAT?** `N` = abstract, `Y` = deployment, then tactical or quick |

### 3.4 Road combat — deployment

| Key | Action |
| --- | --- |
| `Y`/`N` | **DO YOU WISH TO AUTO-DEPLOY?** |
| `<` `>` | Previous / next vehicle |
| `G` | Group status |
| `+` `-` | Change mode |
| `A`–`E` | Change crew of that rank (armsmaster … escort) |
| `T` / `I` | Work on topside / interior crew |
| `1` / `2` | Change weapon type (each volley is crossbow or firearm) |
| `D` / `N` / `Q` | On the tactical map: deploy this vehicle / next vehicle / quit |

Before the battle you also choose **(F)acing icons or (V)ehicular icons**, and a **(S)tandard map
or (G)enerated map**.

### 3.5 Road combat — tactical and quick

| Phase | Keys |
| --- | --- |
| Movement | `A` accelerate · `B` brake · `R`/`L` turn right/left · `M` move (ends the vehicle's turn) |
| View map | `1`–`8` scrolls a viewing cursor; `Q` returns |
| Fire | Pick a facing `L`/`R`/`F`/`B`; fire at `T` topside crew, `I` interior crew or `W` wheels; `N` next target, `Q` quit |
| Line of sight | Hold **Ctrl** and press a facing key |
| Damage | `W` damage report (tactical only) |
| Quick combat | **CHOOSE DELAY** 0 (none) – 9 (long). **ENTER RAM RATIO**: 0 never rams; *n* rams vehicles of 1/*n* your mass or less (1 = your mass or less, 2 = half); `H` rams vehicles up to twice your mass. **TARGET PRIORITIES** topside/interior/tires, each 1–8, summing to exactly 10 |

### 3.6 If you have an Amiga, ST or IIGS manual

SSI's later instruction sheet lists changes for those versions that do **not** apply to the PC: no
`I` command, `T` gives game information, `V` is the combat damage report instead of `W`, `O`/`C`
answer OK/Cancel, and most actions work with the mouse.

---

## 4. How the game works

### 4.1 Time, food and fuel

- The day starts at 6 AM; an overland move takes about two hours. Each night **every crew member
  eats one food**. "FOOD LOW!!!" and "STARVING!" are your warnings.
- Every move burns fuel equal to the **fuel consumption** total on the `G` screen (the sum of your
  vehicles' figures). In desert and forest, running dry is death.
- **Winter** (December–February) slows the northern half of the map to a crawl ("BAD WEATHER
  CONDITIONS"). **Snow tires**, found only at tire stores, double your winter range.
- **Specials.** A `*` beside a supply on the `G` screen means you hold its special version:
  - **Snow tires** (beside TIRES).
  - **Food supplements** (beside FOOD) — the journal's vitamin pellets, which halve food
    consumption; "the general public can get pellets only by looting the few shelters that
    contain them".
  - **Fuel additive** (beside FUEL) — roughly halves fuel consumption. In this repo's testing it
    dropped a gang's consumption from 39 to 20 per move. It does run out ("OUT OF FUEL
    ADDITIVES").

### 4.2 Supplies and cargo space

| Supply | Takes a cargo space? | Used for |
| --- | --- | --- |
| Food | yes | One per crew member per night |
| Tires | yes | Repairing flats and battle damage (`F`) |
| Fuel | yes | Moving |
| Guns | yes | One gun arms one man; the rest use crossbows |
| Medical supplies | yes | Paying healers, trading for antitoxin |
| Ammo | **no** | One round per shot; out of ammo, gunmen fall back to crossbows |
| Antitoxin | **no** | `H`: one unit treats 50 crew |

Each metropolitan area can hold a **cache** of up to **255** each of food, tires, fuel, guns and
medical supplies. Use `T` in the town to move supplies in or out and `K` to check.

### 4.3 Vehicles

- **Carrying capacity is exactly 5 × mass².** It is not in the manual; it was measured off the
  engine and holds for all nineteen types (motorcycle mass 1 → 5 spaces, bus 14 → 980, trailer
  truck 20 → 2,000). Doubling mass quadruples cargo, which is why the big vehicles dominate.
- **Fuel in the tanks is free.** Each vehicle carries two moves' worth of fuel in its tank without
  using cargo space.
- **Passenger capacity** (interior + topside) is a hard cap: "YOU HAVE TOO MANY CREW" stops
  recruiting beyond it. The interior figure shown includes the driver.
- **Vehicle limit.** You may own 6 vehicles at first. Each **tactical** road battle you fight to a
  finish raises the limit by one, to a maximum of 15; abstract and quick battles do not.
- **Maintenance.** Body shops repair structure ("YOUR VEHICLES ARE REPAIRED"); spare tires fix
  flats.
- **Improvements.** Six kinds of shop turn up while looting, each permanently improving a vehicle;
  see §7.3. Rival road gangs often drive improved vehicles, which you can capture.

### 4.4 The fuel figure on the `G` screen is not your fuel

The engine stores your total fuel, but the Gang Status screen prints **stored fuel minus two moves'
worth for every vehicle** — the part sitting in the tanks. `X` (Examine Supplies) prints the stored
figure. With nine vehicles burning 49 a move, `G` reads 98 lower than `X`. Plan with `X`.

### 4.5 Crew

- **Ranks**, best first: **armsmaster, bodyguard, commando, dragoon, escort**. Rank is a survival
  multiplier in fire combat, boarding, scouting, and the nightly checks for accident and disease.
- **Recruiting**: search for people (`P`), then send envoys. The better the prospects, the less
  likely they are to join. Crew are **promoted** after battles ("CREW PROMOTIONS").
- **Cronies** — at most one of each; accepting a new one dismisses the old. Each has a hidden skill
  you judge only by results.

| Crony | Effect | Where the manual says they come from |
| --- | --- | --- |
| Doctor | Fewer casualties in foot combat; fewer deaths to disease and accident | Looting hospitals |
| Drill sergeant | Fewer desertions and reckless losses; more promotions | Old military bases |
| Politician | Acts as envoy (often no troops needed); talks bureaucrats' tolls down; can sometimes talk his way out of a cannibal ambush; talks lesser politicians out of offering to replace him | Among the needy |

### 4.6 Disease and healers

The `G` screen shows **HEALTHY** or **DISEASED**. Disease kills crew steadily ("DYING FROM A
DISEASE!"). Cure it with antitoxin (`H`) — everyone must be treated together or they reinfect each
other. **Healers** live mostly in cities and turn up on people searches: they heal your men for
medical supplies and will trade antitoxin for medicine. "If there are no healers, it's time to
move" — the manual.

### 4.7 Cities and residents

Every city is held by one of ten factions (decided afresh at the start of each game). Scout with `C`
before you loot. Residents can fire on you, fine you, or attack; a city you **control** no longer
troubles you, and controlling cities is what eventually brings the G.U.B. to you (§5.4). Cities can
also be destroyed during play — the journal warns of unexploded bombs, the game has "THE BLASTED
RUINS OF…" for a city that has gone, and two cities were nuked in the CRPG Addict's game.

### 4.8 Road combat

When a rival road gang appears ("ROAD GANG APPROACHING. THEY HAVE n VEHICLES.") you choose:

| Mode | How it works | Raises vehicle limit? | Can capture? |
| --- | --- | --- | --- |
| Abstract (`N`) | Instant and bloody, no input | No | No |
| Quick | Tactical rules, auto-resolved, everyone at full speed; you set delay, ram ratio, aiming priority | No | No |
| Tactical | Full manual battle on a tactical map | **Yes, +1** | **Yes** |

Tactical rules worth knowing:

- **Deployment** only in map columns 10–19, never on trees, derricks, rocks, fences, wrecks, water
  or buildings; in farmland never on mud or tilled fields; in cities and on highways only on roads.
  **Set crews first and weapons last** — changing a vehicle's crew resets its weapons to crossbows.
- **Manoeuvrability** is the number of 45° turns per move, minus 1 for every 30 MPH (or part) over
  30 MPH, reduced further in proportion to tires lost. A stopped vehicle cannot turn; one at 10 MPH
  turns freely. Turn and change speed **before** moving — moving ends the vehicle's turn.
- **Terrain.** Off-road squares may cost 10 MPH; mud can make you fishtail; rocks, derricks, trees,
  wrecks and buildings stop and damage you; fences and cacti damage you but give way; water
  destroys the vehicle and everyone aboard.
- **Ramming.** Damage grows with speed; head-on is worst, broadside middling, rear least; each
  vehicle takes damage in inverse proportion to its mass relative to the other's; **fronts are
  reinforced** (half damage when ramming or rammed head-on). A big enough mass difference simply
  destroys the smaller vehicle (an *overrun*).
- **Fire.** Most vehicles fire two volleys per phase, each through a different facing, and only if
  not everyone fired in the first. The four single-volley types are the motorcycle, sidecar,
  tractor and construction vehicle. Crossbows reach 5 squares, guns 10 and are more accurate.
  Protection 5 means complete cover; **tires have protection 4**.
- **Boarding** only onto vehicles orthogonally adjacent or directly ahead or behind. Order: topside
  crew attack boarders, boarders attack topside crew (or the interior once the top is clear), then
  interior crew attack boarders. Kill every defender and the vehicle is yours, crewed by your
  boarders. Every one of your vehicles must keep at least one interior crewman.
- **Aftermath.** The loser's supplies are yours up to your cargo space; the excess is lost at
  random. `G`, `X` and `D` work here, so drop cheap goods before the valuable ones spill.

---

## 5. Campaign guide

### 5.1 Opening — wheels (roughly the first few weeks)

- Search for vehicles (`V`) after almost every move — the manual calls it "the primary means" of
  growing the fleet. Some loot sites are also flagged in the game data as able to yield a vehicle
  (§7.2).
- Prefer mass to speed: one trailer truck (2,000 spaces, 10 fuel a move) beats ten small cars.
- Keep the crew small until you have the cargo space to feed it.
- Stay on roads and in farmland and plains, where loot is common. Avoid ruins (mutants, nothing to
  gain), and never enter desert or forest without fuel for the whole crossing.

### 5.2 Middle game — men, cronies, upgrades

- Once you have a bus or trailer truck and a few hundred spaces of food, recruit up to a couple of
  hundred men. The **needy** join for food and are the cheapest recruits; **mercenaries** will
  usually ally with a stronger gang — never provoke them; **cannibals** ambush envoys.
- Collect all three cronies. A good drill sergeant turns escorts into armsmasters over time.
- Visit the special cities in §5.3 — Indianapolis in particular.
- Caches are optional: the manual and Shay Addams' guide push them, but the CRPG Addict filled many
  caches and then never touched one, and reckons they cost him three hours.
- Learn where the healers are in each region you work.

### 5.3 Special cities and surprises

The manual promises "surprises… specialty shops, side trips, and/or cities of special interest".
The program's own text confirms the following. Where the effect has not been confirmed by play, it
says so.

| Where | What you see | What happens | Source |
| --- | --- | --- | --- |
| Indianapolis | "Home of the Indianapolis 500 auto race" | Upgrades all your vehicles | CRPG Addict post and a reader comment |
| Detroit | "The Motor City" | Vehicle upgrades | One reader comment |
| Pittsburgh | "Steel Country" | Vehicle upgrades | One reader comment |
| Anaheim (Disneyland) | "A vast amusement park. Your men wish to try the rides." | Rides can be hazardous; morale improves and many men are promoted | CRPG Addict; game text |
| Las Vegas | "A row of casinos. Your men want to gamble." | Your men win or lose; morale gain and promotions | CRPG Addict; game text |
| New Orleans | "It's Mardi Gras! Will you join in the fun?" | Some men wander off; morale improves. Only at the right time of year | CRPG Addict; game text |
| California wine country | "Your men wish to indulge… How many bottles will you distribute?" | Outcomes include a revolt, men wandering off drunk, or improved morale. Which city: not confirmed | Game text |
| Dallas/Fort Worth | "The Metroplex" — then "a petrochemical lab… experimental fuel additive. Will you take it?" | Take it: the fuel additive (§4.1). The lab text follows the Dallas line in the program; the pairing is inferred | Game text |
| Houston | "Home of the Johnson Space Center" | The next line in the program is "You have found some food supplements" — probably Houston's gift; unconfirmed | Game text |
| New York City | "The Big Apple… Home of the United Nations" | "You have found some snow tires" sits between those lines; unconfirmed | Game text |
| Louisville | "Fort Knox is nearby. Will you go see it?" | The only outcome text is "Your men fight among themselves over the gold." Decline | Game text |
| Colorado Springs | "Home of Government Mountain" | The manual's Gorgeous George found his drill sergeant at Cheyenne Mountain | Manual players' notes |
| Minneapolis/St Paul, Washington, Chicago | "Home of the Mayo Clinic", "Home of Capitol Hill", "The Windy City" | Welcome lines; no effect confirmed | Game text |
| Amarillo | A military courier plane with an open hatch | A trial-and-error button puzzle flies you to an island compound where enemy papers carry your picture and order "all units to converge on" your gang. No lasting effect | CRPG Addict; game text |
| On Highway 101 | The SSI logo on a building — "Will you visit?" | You meet "Mr. Johnson", who "presses ESC" and restores your game. See §9.1 | Game text; two reader comments |
| Location unknown | "Your men have contracted a strange malady. It is serious but temporary." | "The survivors are made heartier" | Game text |

### 5.4 Endgame — the G.U.B. and the eight scientists (full spoilers)

The sequence, put together from the program's own dialogue and the CRPG Addict's playthrough:

1. **Control cities.** Unclaimed cities can be taken at once. For one held by a local gang or
   invaders, keep looting there and winning the fights that follow until the game asks **WOULD
   YOU LIKE TO TAKE OVER THE TOWN?** (city fights are mostly abstract). **Reborner** towns are taken
   without a fight, but some of your men leave to join them. The CRPG Addict could not take towns
   held by bureaucrats or the lawful National Guard, where looting was also dangerous. Smaller
   cities are easier to hold. How many cities you need is not documented.
2. **The password.** Once you hold enough cities, a random encounter has a voice whisper: *"The
   G.U.B. wants you! The password is* **PANACEA**. *You must find a contact agent to guide you to
   the lab."*
3. **The contact.** In a later random encounter, someone asks whether you have heard of the
   Government Underground Biolab and demands the password. Answer `PANACEA`; you are told **which
   city the lab is in**. The CRPG Addict's lab was in Montreal.
4. **Getting in.** Go to that city and search for people (`P`) repeatedly — usually no more than
   about ten tries — until you are admitted.
5. **Join.** The Chairman explains the mission and asks **WILL YOU JOIN US?** — **answer yes.**
   Refuse and "something strikes you with bone-shattering force from behind… END OF STORY". You
   receive a badge that G.U.B. agents recognise. The program's G.U.B. text also includes the
   manual quiz in §9.3.
6. **Find the scientists.** They turn up on people searches, introducing themselves
   ("Hello. My name is … I think you've been looking for me"); the manual says only that they
   introduce themselves "at the right moment". Expect many fruitless searches. Agents in the
   shadows sometimes whisper a lead: *"X was last seen in Y. Best write that down…"* — **write it
   down.** The CRPG Addict made himself search at least 20 times in every city and visited all
   120.
7. **Deliver them.** Drive each scientist to the G.U.B. city ("Thank you for delivering our
   colleague…"). `E` shows who is with your gang and who is at the lab.
8. **The Radio Direction Finder.** After six or seven deliveries the Director gives you an RDF
   that homes on implants carried by **two** particular scientists. Press `U`, then `1` or `2`. If
   one of the two has already been delivered, that channel simply points at the G.U.B. — the
   CRPG Addict got his RDF after seven deliveries and needed only one channel to find the last
   scientist (in Durango, Mexico).
9. **Win.** Deliver the eighth: **"CONGRATULATIONS, MR. PRESIDENT!"**

The eight scientists: **Myron Smidlapp, Alec Trotier, Pedro Pintero, Gloria Mills, Gabriel
Washington, Donny Dade, Dorothy Macalister, Cheng Lu Sinh.**

---

## 6. Maps

Both overland maps are **48 columns × 42 rows**. Coordinates used below are the engine's own:
**X runs 1–48 west to east, Y runs 0–41 north to south.** The game does not display coordinates;
they are here so the tables and maps can be read together. The two maps meet along the Great
Plains — the West map's eastern edge runs Fargo–Omaha–Wichita–Dallas and the East map's western
edge Minneapolis–Kansas City–Beaumont. Driving across that edge moves you onto the other map; the
exact crossing squares were not mapped.

### 6.1 City overviews

*Provenance: generated from the city table in `START.EXE` — positions and starting supply levels
checked byte for byte against the game. Cities only, no terrain.* Each square is one city, coloured
by starting supply level: **bright gold** 100 or more, **orange** 40–99, **pale gold** under 40.
Cities with a starting supply of 70 or more are labelled. Houston is not drawn (see 6.3).

![West overland map — city positions](maps/Roadwar2000/01-west-overland-map-city-highlights.svg)

![East overland map — city positions](maps/Roadwar2000/02-east-overland-map-city-highlights.svg)

### 6.2 Terrain maps

*Provenance: rendered from the game's own `WEST.MAP` and `EAST.MAP` (2,016 terrain bytes each); for
this guide the render was regenerated from the files and matched row for row.*

```
 .  plains          "  forest         =  road            1  small metropolis
 ,  farmland        x  ruins          O  oilfield        2  large metropolis
 ~  desert       (blank)  impassable: water, mountains,  3  metroplex
                          wilderness, coastline
```

```
WESTERN MAP

              1         2         3         4
     123456789012345678901234567890123456789012345678
    +------------------------------------------------+
  0 | "xxx"xxxxxxxx .................,,,,,,,,,,,1==  | 0
  1 |  2"xxxxxxxxxx  .................,,,,,,,,,,=""  | 1
  2 |   =xxx...xxxx    .................,,,,,,,,=,,  | 2
  3 |"x 2xx,..=1====x  ..... ..........O..,,,,,,=,,  | 3
  4 |"x1,=====,""xxx=x     ...............,=====1=,  | 4
  5 | "=,xx,,,,,,xx""=     ..........======,,,,,,==  | 5
  6 | "=,xx,,,,, x  xx===  .........=......,,,,,,=,  | 6
  7 | "2=======. x   x   ===,,....==.......,,,,,,=,  | 7
  8 | "1,xx,,,"=xxxx   xxxxx======..........,,,,,=,  | 8
  9 | "1,xx..xx=,xxxxxx"..xxO  x......x....,,,,,,=,  | 9
 10 | "="xx...x.=1=====..,xxx     ...."........,,=,  | 10
 11 |"x,=xx.......,,,,,=, x x.... .....,........,=,  | 11
 12 | xx=xx,......====..=.   .....x.,,,,........,,=  | 12
 13 | "x=x  ...===....= ,= =========,,,O,,..,,,,,,1  | 13
 14 |""x=xx .~=......~=  1=xx   xxx =,===========1,  | 14
 15 |""x=,x ~.=......~~==1x""   xxx ==,,,,,,,,,,,,,  | 15
 16 | "x=,==1=.......~~..=x..O xx x 2.O..,,,O,,,,,,  | 16
 17 | "",2,xx...........=x... ,,x   1....,,,,O,,,,,  | 17
 18 |  "11=,xx.........=,x... xxxx  =..,.,,,,,,,,,=  | 18
 19 |   2,1,,xx.~~.....=x.... xxx   =..,,,,,,,,O1=,  | 19
 20 |   x2 1,,xx.~~...=x.....     x =........,,,=,,  | 20
 21 |    1, 1,,xx~.~~=....   x  x x =........,,,=,O  | 21
 22 |    ""  1O,x~~~1 ......  xx  ==,..,,....,,,=O1  | 22
 23 |      , 1O ~~~=. .."x.....  1= ,.,,,.O.,,,,1=O  | 23
 24 |      ,11=   =~.... xx"""x  = ======1=======,,  | 24
 25 |          322======.   xxxx= x ....,=,,,,,O=,,  | 25
 26 |           =,~~~~~,2...   x= x ..OO.1,,,O...==  | 26
 27 |            2=~~~~..=.......= ==============2,  | 27
 28 |            1~1~~~~~~1======1= ....O.....,,=,,  | 28
 29 |            ~~~  ~~~=  .....1===.........,1,,,  | 29
 30 |             ~~~  ~~=xxx....=.. ====.....,1,,,  | 30
 31 |              ~~   ~1xxxx...=... ...===...1,,,  | 31
 32 |               ~~   ~=xxxx..,=.~~ ~~...==2,===  | 32
 33 |               ~~~   ~=xxxx.,1.~~~~  ...==,,,O  | 33
 34 |                ~~~   =xxxx ..=.~~~~....=.=,O   | 34
 35 |                 ~~   ~=xxxxx.=.~~~~...=..O1    | 35
 36 |               ~~~~     =xxxx..=.~~....=....    | 36
 37 |                ~~~~    ,=xxxx..=.~~..=..O,,    | 37
 38 |                 ~~~      =xxx ..1====2..O11    | 38
 39 |                  ~~~ ~    =xx=1=.... .,...     | 39
 40 |                   ~~~~~    ==xx...... .,..     | 40
 41 |                      ~~     ,xx...... ....     | 41
    +------------------------------------------------+
     123456789012345678901234567890123456789012345678
```

```
EASTERN MAP

              1         2         3         4
     123456789012345678901234567890123456789012345678
    +------------------------------------------------+
  0 |======"""" """"""""""""""""""""""""""""""""""  "| 0
  1 | """""=""=======""""""""""""""""""""""""""     "| 1
  2 |"   """==     ""===="""""""""""" """ ".."  """ "| 2
  3 |" """""         """"=""""""""""""""""... """"" ,| 3
  4 |"""" "    "      """"=""""""" """""".1  """""" =| 4
  5 |="""""" """"  """ """"="""""""""""".=""""""""" ,| 5
  6 |,=="""""""""""" "      ="""""""""".=""""",,""" ,| 6
  7 |,,,2=,,,"""""   ""      ="""""1===2==""" ,,""" ,| 7
  8 |,,,=,=",,,",  ,"","   . =""".==.xx=x"=xx,,"".  ,| 8
  9 |,,,=,,==",,,  ",,,   ...2==== ,"xx=x"=x,,,     ,| 9
 10 |,,=,,,,,==,,  ,,,,,, ...1     ,,",=x"=",       ,| 10
 11 |,,=,,,,,,,=2  1==1=,.===.2=1==1==1"",,=        ,| 11
 12 |,,=,,,,,,,,=  ,,=O,21    =O,,,=."==1==2        ,| 12
 13 |,,=,,,,,,,,31,,=,,1    =="O"""1",==1=1,        =| 13
 14 |,,=,,,,,,,=..==,,=O==21,,,,"""1,,3             =| 14
 15 |,,=,,,,,,=,,,==O=O,,=1,2=======22              =| 15
 16 |,=,,,,,,=,,,,=2,1,,2,,"xx""",,1,"              ,| 16
 17 |2=====,,=====,==2==,,O,xxx",,=,                =| 17
 18 |,,,,,,=2=,O,,"=,,",""xxxxx",,2,                ,| 18
 19 |,,,"==="=,,O,,1,,",,"xxxx",,2 "                ,| 19
 20 |====."""=.,,,,=","""xxx"",,=1                  =| 20
 21 |,,""""""=,,,,=,,"""xxx",,===,1                 ,| 21
 22 |,"xxx""=",==1,,""xxxx,,,1"1,,                  ,| 22
 23 |,,,,,,"1==",,=""xxxx.=1=",=,"                  "| 23
 24 |""""",==..".,"=""xx.1."".=" "                  "| 24
 25 |"=====,=,."",,,="===""".="                     =| 25
 26 |=,""".,=.,"=1===2.."..,="                      ,| 26
 27 |,O"O"",=O.=""""..="."""=                       "| 27
 28 |""""""=","=.,,,,""="""=                        "| 28
 29 |""""""=O,"=",",,,,=""=                         ,| 29
 30 |"""O,"=,"=""""".",=" =                         ,| 30
 31 |=1===== =     """""="1                         2| 31
 32 |O     =2O      "  "="=                          | 32
 33 |                   =,"=                         | 33
 34 |                   ="1=                         | 34
 35 |                   2=,=                         | 35
 36 |                    =, 1                        | 36
 37 |                     ==2                        | 37
 38 |                       2                        | 38
 39 |                            2                   | 39
 40 |                          .                     | 40
 41 |                                                | 41
    +------------------------------------------------+
     123456789012345678901234567890123456789012345678
```

On the East map the right-hand column (48) is not the Atlantic coast. Under the engine's indexing
it is the same memory as a "column 0" just west of column 1, one row lower — and that is where
Houston is stored (X 0, Y 32). The `2` at the end of row 31 is Houston's square.

There are only **three metroplexes** — New York City, Los Angeles and Chicago — 38 large metropoli
and 79 small ones. Long Island can be entered only through New York City, and Cape Cod only via the
farmland west of the Cape (manual).

### 6.3 City gazetteer

Supply is the city's **starting** level from the game's data; it falls as you loot the town. Large
cities are effectively inexhaustible; small western towns run dry quickly. Names are spelled as the
game spells them.

**Western map** (north to south)

| City | X | Y | Supply | | City | X | Y | Supply |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| WINNEPEG | 44 | 0 | 15 | | LAS VEGAS | 16 | 22 | 12 |
| VANCOUVER | 3 | 1 | 40 | | TULSA | 46 | 22 | 18 |
| SEATTLE | 4 | 3 | 41 | | BAKERSFIELD | 9 | 23 | 11 |
| SPOKANE | 11 | 3 | 9 | | ALBUQUERQUE | 29 | 23 | 12 |
| TACOMA | 3 | 4 | 13 | | OKLAHOMA CITY | 44 | 23 | 21 |
| FARGO | 44 | 4 | 4 | | S BRB/S MR/LOM | 8 | 24 | 8 |
| PORTLAND | 3 | 7 | 32 | | OXN/SIMI V/VNT | 9 | 24 | 14 |
| SALEM | 3 | 8 | 7 | | AMARILLO | 37 | 24 | 5 |
| EUGN/SPRINGFLD | 3 | 9 | 7 | | LOS ANGELES | 11 | 25 | 187 |
| BOISE | 13 | 10 | 5 | | ANA/S ANA/G GR | 12 | 25 | 49 |
| OMAHA | 46 | 13 | 15 | | RVRSD/SN B/ONT | 13 | 25 | 39 |
| SLT LK CTY/OGD | 21 | 14 | 24 | | PHOENIX | 20 | 26 | 38 |
| LINCOLN | 45 | 14 | 5 | | LUBBOCK | 37 | 26 | 6 |
| PROVO | 21 | 15 | 6 | | SAN DIEGO | 13 | 27 | 47 |
| RENO | 8 | 16 | 5 | | DALLAS/FT WRTH | 45 | 27 | 75 |
| DENVER | 32 | 16 | 41 | | TIJUANA | 13 | 28 | 14 |
| SACRAMENTO | 5 | 17 | 26 | | MEXICALI | 15 | 28 | 9 |
| COLRADO SPRNGS | 32 | 17 | 8 | | TUCSON | 22 | 28 | 14 |
| SANTA ROSA | 4 | 18 | 8 | | EL PASO | 29 | 28 | 12 |
| NAPA/VLJ/FRFLD | 5 | 18 | 9 | | CIUDAD JUAREZ | 29 | 29 | 14 |
| SN FRAN/OAKLND | 4 | 19 | 82 | | WACO | 43 | 29 | 5 |
| STOCKTON | 6 | 19 | 9 | | TEMPLE/KILLEEN | 43 | 30 | 6 |
| WICHITA | 44 | 19 | 11 | | HERMOSILLO | 21 | 31 | 5 |
| SN JOSE/MTN VW | 5 | 20 | 33 | | AUSTIN | 43 | 31 | 14 |
| MODESTO | 7 | 20 | 7 | | SAN ANTONIO | 42 | 32 | 27 |
| SLNS/MONT/SEAS | 5 | 21 | 8 | | CHIHUAHUA | 30 | 33 | 10 |
| FRESNO | 8 | 21 | 13 | | CORPUS CHRISTI | 44 | 35 | 9 |
| VISALIA | 9 | 22 | 7 | | TORREON | 34 | 38 | 10 |
| | | | | | MONTERREY | 39 | 38 | 44 |
| | | | | | MCALN/PHR/EDNB | 43 | 38 | 8 |
| | | | | | BROWNSVILLE | 44 | 38 | 6 |
| | | | | | DURANGO | 32 | 39 | 7 |

**Eastern map** (north to south)

| City | X | Y | Supply | | City | X | Y | Supply |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| QUEBEC | 38 | 4 | 5 | | WILMINGTON | 31 | 16 | 40 |
| MNPLS/ST PAUL | 4 | 7 | 53 | | KANSAS CITY | 1 | 17 | 34 |
| OTTAWA | 31 | 7 | 8 | | CINCINNATI | 17 | 17 | 36 |
| MONTREAL | 35 | 7 | 71 | | ST LOUIS | 8 | 18 | 59 |
| TORONTO | 25 | 9 | 16 | | BALTIMORE | 30 | 18 | 55 |
| HAMILTON | 25 | 10 | 8 | | LOUISVILLE | 15 | 19 | 23 |
| MILWAUKEE | 12 | 11 | 35 | | WASHINGTON,DC | 29 | 19 | 77 |
| GRAND RAPIDS | 15 | 11 | 16 | | RICHMOND | 29 | 20 | 16 |
| FLINT | 18 | 11 | 14 | | NRFK/VA B/PTSM | 30 | 21 | 21 |
| BUFFALO | 26 | 11 | 32 | | NASHVILLE | 13 | 22 | 22 |
| ROCHESTER | 28 | 11 | 25 | | GBRO/W-S/HI PT | 25 | 22 | 21 |
| SYRACUSE | 31 | 11 | 17 | | RALEIGH/DURHAM | 27 | 22 | 16 |
| ALB/SCHEN/TROY | 34 | 11 | 20 | | MEMPHIS | 8 | 23 | 23 |
| DETROIT | 20 | 12 | 109 | | CHARLOTTE | 23 | 23 | 16 |
| WINDSOR | 21 | 12 | 5 | | GRNVL/SPRTNBRG | 21 | 24 | 15 |
| SPFD/CHCP/HLYK | 36 | 12 | 14 | | BIRMINGHAM | 13 | 26 | 22 |
| BOSTON | 39 | 12 | 70 | | ATLANTA | 17 | 26 | 51 |
| CHICAGO | 12 | 13 | 178 | | BEAUMONT | 2 | 31 | 10 |
| GRY/HMND/E CHI | 13 | 13 | 17 | | JACKSONVILLE | 22 | 31 | 19 |
| TOLEDO | 19 | 13 | 20 | | HOUSTON (see above) | 0 | 32 | 76 |
| SCRANTON | 31 | 13 | 17 | | NEW ORLEANS | 8 | 32 | 30 |
| HARTFORD | 36 | 13 | 19 | | ORLANDO | 22 | 34 | 18 |
| PROV/WRWK/PAWT | 38 | 13 | 23 | | TMPA/ST PTRBRG | 20 | 35 | 40 |
| CLEVELAND | 22 | 14 | 48 | | W PM BH/B RATN | 24 | 36 | 15 |
| YNGSTWN/WARREN | 23 | 14 | 14 | | FT LAUD/HLLYWD | 24 | 37 | 26 |
| ALNTN/BTH/EAST | 31 | 14 | 16 | | MIAMI | 24 | 38 | 41 |
| NEW YORK CITY | 34 | 14 | 228 | | | | | |
| AKRON | 22 | 15 | 17 | | | | | |
| PITTSBURGH | 24 | 15 | 57 | | | | | |
| PHILADELPHIA | 32 | 15 | 118 | | | | | |
| NWRK/JERSY CTY | 33 | 15 | 63 | | | | | |
| INDIANAPOLIS | 15 | 16 | 18 | | | | | |
| DAYTON | 17 | 16 | 21 | | | | | |
| COLUMBUS | 20 | 16 | 28 | | | | | |

Canada and Mexico have **eight cities each** — useful for the quiz in §9.3.

---

## 7. Reference

### 7.1 Vehicles

Read from the game's own vehicle table, which differs from the manual's printed table in three
places: the **motorcycle**'s front protection is 1 (manual: 2), the **sidecar**'s front and back
protection are 1 and 1 (manual: 2 and 2), and the **bus**'s topside capacity is 50 (manual: 51).

| Vehicle | Mass | Str | MPH | Man | Brk | Acc | Missile L/R/F/B | Protection L/R/F/B/T | Volleys | Tires | Boarding L/R/F/B | Interior | Topside | Fuel | Spaces |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Motorcycle | 1 | 3 | 100 | 4 | 2 | 2 | 2/2/2/2 | 0/0/1/0/0 | 1 | 2 | 1/1/0/1 | 2 | 0 | 1 | 5 |
| Sidecar | 2 | 5 | 60 | 4 | 2 | 2 | 3/3/3/3 | 0/1/1/1/0 | 1 | 3 | 1/1/0/2 | 3 | 0 | 1 | 20 |
| Compact convertible | 3 | 8 | 80 | 3 | 2 | 1 | 3/3/2/2 | 1/1/1/1/0 | 2 | 4 | 1/2/0/2 | 6 | 0 | 2 | 45 |
| Compact hardtop | 3 | 8 | 70 | 3 | 2 | 1 | 4/4/4/4 | 2/2/2/2/0 | 2 | 4 | 0/1/2/0 | 4 | 4 | 2 | 45 |
| Midsize convertible | 5 | 13 | 90 | 2 | 2 | 1 | 3/3/2/3 | 1/1/1/1/0 | 2 | 4 | 2/3/0/3 | 8 | 0 | 3 | 125 |
| Midsize hardtop | 5 | 13 | 80 | 2 | 2 | 1 | 4/4/5/6 | 2/2/2/2/0 | 2 | 4 | 1/2/2/0 | 5 | 6 | 3 | 125 |
| Sports car convertible | 4 | 10 | 120 | 3 | 2 | 2 | 3/3/2/3 | 1/1/1/1/0 | 2 | 4 | 2/3/0/2 | 6 | 0 | 4 | 80 |
| Sports car hardtop | 4 | 10 | 120 | 3 | 2 | 2 | 4/4/4/4 | 2/2/2/2/0 | 2 | 4 | 0/1/2/0 | 4 | 4 | 4 | 80 |
| Station wagon | 6 | 15 | 80 | 2 | 2 | 1 | 6/6/5/6 | 2/2/2/2/0 | 2 | 4 | 2/3/3/3 | 8 | 9 | 3 | 180 |
| Limousine | 8 | 20 | 100 | 2 | 2 | 1 | 6/6/5/6 | 2/2/2/2/0 | 2 | 4 | 1/2/3/3 | 8 | 9 | 4 | 320 |
| Van | 7 | 18 | 70 | 2 | 2 | 1 | 8/8/5/6 | 2/2/2/2/0 | 2 | 4 | 0/3/3/3 | 11 | 12 | 3 | 245 |
| Pickup truck | 9 | 23 | 80 | 2 | 2 | 1 | 6/6/4/3 | 1/1/2/1/0 | 2 | 4 | 4/5/0/3 | 14 | 2 | 4 | 405 |
| Off-road convertible | 6 | 15 | 70 | 2 | 2 | 1 | 2/2/2/2 | 1/1/1/1/0 | 2 | 4 | 1/2/0/2 | 4 | 0 | 4 | 180 |
| Off-road hardtop | 6 | 15 | 70 | 2 | 2 | 1 | 3/3/3/3 | 2/2/2/2/0 | 2 | 4 | 0/1/2/0 | 4 | 2 | 4 | 180 |
| **Bus** | 14 | 35 | 70 | 1 | 1 | 1 | 26/26/3/5 | 2/2/2/2/0 | 2 | 6 | 0/2/10/0 | 51 | 50 | 10 | **980** |
| Tractor | 10 | 25 | 40 | 2 | 1 | 1 | 3/3/3/3 | 0/0/1/0/0 | 1 | treads | 2/2/0/2 | 3 | 0 | 6 | 500 |
| Construction vehicle | 18 | 45 | 30 | 2 | 1 | 1 | 4/4/4/4 | 0/0/1/0/0 | 1 | treads | 3/3/0/3 | 4 | 0 | 10 | 1,620 |
| Flatbed truck | 16 | 40 | 80 | 1 | 1 | 1 | 14/14/4/4 | 0/0/2/0/0 | 2 | 14 | 6/7/0/4 | 51 | 2 | 8 | 1,280 |
| **Trailer truck** | 20 | 50 | 80 | 1 | 1 | 1 | 14/14/4/8 | 5/5/2/0/0 | 2 | 18 | 0/1/10/5 | 51 | 50 | 10 | **2,000** |

*Str* structure · *Man* manoeuvrability · *Brk* braking · *Acc* acceleration · *Missile* how many
crew can fire through each facing · *Protection* 0 = open air, 5 = complete · *Interior* includes
the driver · *Fuel* per overland move (twice this rides free in the tank) · *Spaces* = 5 × mass².
Treads cannot be shot out. Top armour always starts at 0 and can only be added by improvement.

**Reading the table.** The **bus** fires 26 men out of each side; the **trailer truck** has the
best side armour in the game (5/5) and boards 10 men through its front, which makes it the
capture platform. One trailer truck plus one bus holds 101 + 101 crew and 2,980 spaces for 20 fuel a
move. The **construction vehicle** carries 1,620 but holds only four crew and fires once.

### 7.2 Loot sites

`L` turns up one of 28 sites. The engine weights each site by terrain class; payouts are the table
values in the game data (actual finds vary — the CRPG Addict reports armouries yielding thousands of
rounds, and ammunition always arrives with guns rather than as its own column).

| Site | Plains | Farmland | Class C | Class D | Food | Guns | Vehicle | Tires | Fuel | Medical |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Convenience store | 6 | 6 | 30 | 6 | 10 | | | | | |
| Supermarket | 4 | 4 | 18 | 2 | 50 | | | | | |
| Shopping mall | 2 | 2 | 2 | 2 | 30 | 10 | yes | 10 | 2 | |
| Military base | 4 | 2 | 1 | 2 | 40 | 60 | yes | 20 | 2 | 2 |
| Farm | 26 | 80 | 1 | 6 | 20 | 2 | | | | |
| Ranch | 80 | 26 | 1 | 6 | 15 | 2 | | | | |
| Sporting goods store | 2 | 2 | 6 | 2 | | 5 | | | | |
| Gun shop | 4 | 4 | 2 | 2 | | 20 | | | | |
| Armory | 4 | 2 | 1 | 2 | | 40 | | | | |
| Restaurant | 8 | 10 | 30 | 10 | 10 | | | | | |
| Body shop | 2 | 2 | 6 | 2 | | | yes | | | |
| High school/college | 8 | 10 | 6 | 6 | 30 | | yes | | | |
| Auto dealer | 2 | 2 | 6 | 2 | | | yes | 15 | 2 | |
| Tire store | 2 | 2 | 6 | 2 | | | | 10 | | |
| Junkyard | 2 | 2 | 2 | 2 | | | | 30 | | |
| Gas station | 6 | 6 | 30 | 2 | | | | 2 | 2 | |
| Parking lot | 6 | 6 | 18 | 6 | | | | 10 | 1 | |
| **Fuel storage tank** | 2 | 2 | 1 | **100** | | | | | **100** | |
| Medical center | 4 | 4 | 6 | 2 | | | | | | 2 |
| Hospital | 2 | 2 | 2 | 6 | | | | | | 3 |
| Veterinarian | 6 | 6 | 6 | 2 | | | | | | 1 |
| Cache | 2 | 2 | 6 | 6 | 10 | 10 | | 10 | 10 | 2 |
| Police station | 2 | 2 | 1 | 2 | | 20 | | | 2 | |
| Bus depot | 2 | 2 | 2 | 2 | | | yes | 2 | 2 | |
| Taxi garage | 2 | 2 | 2 | 2 | | | yes | 3 | 2 | |
| Shelter | 2 | 2 | 1 | 2 | 50 | | | | | 1 |
| Drug store | 6 | 6 | 6 | 6 | | | | | | 2 |
| Racing track | 2 | 2 | 1 | 2 | | | yes | 5 | 2 | |

"Vehicle: yes" marks the eight sites the game data flags with what is read as "can yield a vehicle"
(an inference from the data). The **Plains** and **Farmland** columns are certain (farms and
ranches are mirror images, as the manual says they should be). **Class C** looks urban (convenience stores, restaurants and gas
stations peak there) and **Class D** is where fuel storage tanks dominate — most likely roads or
oilfields; which terrain each of those two columns belongs to has not been confirmed. Looting does
not work in forest or desert.

Practical upshot: **food** — farmland, plains and cities; **guns and ammo** — military bases,
armouries, gun shops, police stations; **fuel** — fuel storage tanks (the single richest find)
and oilfields; **tires and snow tires** — tire stores and junkyards; **medical supplies** —
hospitals, medical centres, drug stores, vets; **vehicles** — the eight sites marked "yes".

### 7.3 Improvement shops

Found while looting. The program's lines for the six shops and the six improvements are stored in
the same order, which gives this pairing; it agrees with the manual's hints (foundries for armour,
welding for structure).

| Shop | Improvement |
| --- | --- |
| Speed shop | Maximum speed +1 (= +10 MPH) |
| Performance shop | Acceleration +1 |
| Foundry | Protection +1 |
| Brake shop | Braking +1 |
| Welding shop | Structure +5 |
| Underbody shop | Manoeuvrability +1 |

Improvements stack: the sample save that ships with this copy of the game has a sports car hardtop
raised from 120 to 140 MPH with 5/5/5/5/4 protection.

### 7.4 Terrain

| Terrain | Travel | Notes |
| --- | --- | --- |
| Road | Fast | Interstates; road gangs live along them; many small towns |
| Plains | Slow | Ranches common; people scarce |
| Farmland | Slow | Farms very common |
| Desert | Very slow | Almost nothing; running out of fuel means death; no looting |
| Forest (woods) | Very slow | No habitation; no looting |
| Ruins (devastated areas) | — | Nuked cities; little to gain; mutants |
| Oilfield | — | Fuel; road gangs fight over it |
| Cities | Easy | Three sizes; supplies plentiful but exhaustible |
| Mountains, wilderness, water, swamp, coast | Impassable | |

### 7.5 People

**Crew ranks** (best first): armsmaster, bodyguard, commando, dragoon, escort.

**Foot-gangs** (`P`):

| Foot-gang | Notes |
| --- | --- |
| Mercenaries | Well trained; usually ally with a stronger gang. Never insult them |
| Street gangsters | Mixed bag, usually a strong leader |
| Armed rabble | Scum, but they recruit |
| The needy | Starving; will join for food — cheapest recruits |
| Cannibals | Ambush envoy parties |
| Satanists | Hostile |
| Mutants | Night only; very dangerous |

**City residents**:

| Resident | Behaviour |
| --- | --- |
| No one | Free for the taking |
| Lawful National Guard | Well armed; "all looters are subject to summary execution". Not takeable in the CRPG Addict's game |
| Renegade National Guard | Armed and hostile to all |
| A local gang | Can be fought for control |
| Bureaucrats | Fine you 10% of your goods for looting; a politician helps. Not takeable in the CRPG Addict's game |
| Survivalists | Trigger-happy |
| Reborners | Harmless and generous; taking the town costs you men who join them |
| Satanists | Snipe at passers-by |
| Invaders | Very dangerous regulars; hold coastal and south-western areas. Run unless you are strong |
| The Mob | Do not like intruders |

**Road gangs.** Eleven named turf gangs drive modified vehicles: Furies, Muthuh Truckers,
Motorheads, Hot Rod Lincolns, Hard Hats, Greyhounds, Redneck Yahoos, Dune Buggers, Skulls,
Roughriders and the Invader Death Squad. The manual singles out the Muthuh Truckers and Hot Rod
Lincolns as "really nasty". Generic road gangs — renegade National Guardsmen, road gangsters,
armed rabble and cannibals — roam everywhere; cannibals are "easily dispatched".

---

## 8. Tips & strategy

- **Fuel first.** "Never carry so many other supplies that you have to scrimp on fuel" — Jammer
  Jacques, the manual's best line. Plan every desert or forest crossing before you start it.
- **Mass over speed.** Capacity is 5 × mass². A bus or trailer truck is worth any detour.
- **Ammo and antitoxin are weightless.** Carry plenty and keep the space for food and fuel.
- **Do not let the gang outgrow the fleet.** Passenger capacity is a hard limit and food is a
  nightly tax.
- **Fight road gangs tactically** whenever you can afford the time: only tactical wins raise the
  vehicle limit and only tactical battles let you capture — often already-improved — vehicles.
  The CRPG Addict found a fleet of 15 vehicles and about 400 men "essentially unbeatable".
- **Use mass in combat.** Big rigs can overrun small vehicles; a reader of the CRPG Addict found
  trailer trucks at 50+ MPH flattened small cars without harm. Keep speeds moderate otherwise —
  every 30 MPH over 30 costs a turn of manoeuvrability. Deploy in a **checkerboard** for room to
  manoeuvre.
- **Boarding**: clear a vehicle's topside first, then send men inside.
- **Quick combat settings**: a high ram ratio is safer; ram ratio 0 turns ramming off. Shoot tires
  to cripple, interiors to kill.
- **Scout before entering** (`C`), sending your worst men; leave invader towns alone until you are
  strong.
- **Get all three cronies early** — they cost nothing to keep, and losing one in battle is
  announced ("YOUR DRILL SGT HAS BEEN KILLED!").
- **Write down every whispered hint** about a scientist's whereabouts.
- **Head south before December** unless you have snow tires.
- **Avoid ruins at night**; mutants roam only after dark.
- **Common mistakes:** planning with the `G` screen's fuel figure instead of `X`'s; changing a
  vehicle's crew after setting weapons (it resets them to crossbows); refusing the G.U.B.'s offer
  (fatal); visiting Fort Knox.

---

## 9. Cheats & exploits (no trainer needed)

### 9.1 Built-in cheat codes, debug modes and launch switches

**No cheat codes, debug menu or command-line switches are known for the PC version.** Searches for
Roadwar 2000 cheats turn up only other games, and the program's text contains no debug or cheat
strings. Two built-in features come close:

- **The SSI building on Highway 101** **[Reported]** — the program contains an encounter in which
  you spot the SSI logo on a building off Highway 101, visit, and meet "Mr. Johnson" (presumably
  the designer, Jeffrey A. Johnson), who presses ESC, types away and "you see your game restored". The
  text is certain (it is in the game files); what it does to your gang has not been confirmed. SSI
  was based in Mountain View, which suggests the San Jose/Mountain View area. Two CRPG Addict
  readers half-remember it: cph1776 recalled that San Jose "(where the SSI offices were?)" had "a
  particular advantage" without remembering what it was, and Rowan Lipkovits wrote "If memory
  serves correct… you can visit the SSI offices at Mountain View". The blog's author was not sure.
  So the encounter is real, and is probably met near San Jose, but what the "restore" does is still
  unknown.
- **Display options (`Y`)** **[Reported]** — SSI's IBM sheet says `Y` lets you re-centre the
  screen, change colours and set the message delay from 1 (short) to 9 (long). The matching
  routines are in the program. A short delay makes long sessions much faster.

### 9.2 Gameplay exploits and bugs

| Exploit | How | Tag |
| --- | --- | --- |
| Indianapolis upgrades | Drive into Indianapolis to have your vehicles upgraded. Readers add Detroit and Pittsburgh | Indianapolis **[Verified]** (CRPG Addict post and a separate reader comment); Detroit, Pittsburgh **[Reported]** (one reader) |
| Free promotions | Let your men ride the Anaheim amusement park, gamble in Las Vegas, or join Mardi Gras in New Orleans — morale boosts that promote many men. Some risk: hazardous rides, men wandering off | **[Verified]** (CRPG Addict and the game's text) |
| Fuel additive | Take the experimental fuel additive (petrochemical lab text, filed beside Dallas/Fort Worth): fuel consumption roughly halves until it runs out | Effect **[Verified]** (this repo's live test: 39 → 20 a move); location **[Reported]** (inferred from text order) |
| Tactical-only vehicle limit | The limit rises after a tactical battle even if you lose vehicles in it — vehicles lost during the battle still count until it ends (manual). Use cheap battles against weak gangs (cannibals, armed rabble) to climb from 6 to 15 | **[Verified]** (manual; *ST-Log* review; CRPG Addict) |
| Captured upgrades | Board and capture rival gangs' modified vehicles instead of finding improvement shops | **[Verified]** (manual; this repo's sample save) |
| Overruns | Heavy trucks at speed destroy small vehicles in a ram while taking little damage | **[Verified]** (manual's overrun rule; CRPG Addict reader) |
| Taking cities by attrition | In a gang- or invader-held town keep looting and winning the attacks until the game offers to let you take over | **[Reported]** (CRPG Addict; the prompt is in the game) |
| Reborner towns | Taken without a fight, at the cost of a few men who join the Reborners | **[Verified]** (CRPG Addict and the game's text) |
| Skip the caches | Caches are not required to win; the CRPG Addict filled many and never used one | **[Reported]** |

No duplication bugs, infinite-supply loops or other bugs are documented for this game.

### 9.3 Save and file tricks

- **Save anywhere, reload bad luck** **[Verified]** — the manual urges frequent saves, and the CRPG
  Addict saved "at any time and place" and reloaded after bad breaks. Save before scouting or
  entering an unknown city, before road battles, and before answering the G.U.B.
- **Saves are ordinary files** **[Verified]** — the PC build asks for a save disk in drive A: but
  actually writes `<NAME>.RWS` into the folder `START.EXE` was started from (this repo saved as
  `TEST` and found `TEST.RWS` beside `START.EXE`). Names cannot contain periods or an extension.
  The save menu lists, replaces (after asking) and deletes saves, so you can keep as many named
  saves as you like and copy `.RWS` files elsewhere as backups or branch points. The manual's "one
  game per disk" rule does not apply.
- **The sample save** **[Verified]** — the copy examined for this guide ships with `CHICAGO.RWS`, a
  game in progress: "The Neon Knights", day 261, standing in Chicago with nine vehicles (three
  upgraded trailer trucks), 372 crew and all three cronies. Recall `CHICAGO` at the start-up prompt
  to see the late game without playing the early one. Whether every distribution includes it is not
  known.
- **Re-rolling a new game** **[Verified]** — who holds each city is decided when a new game
  starts: the program's own data has every city empty, while a played save has them spread across
  all ten factions (this repo's comparison), so a restart reshuffles the factions. Where the G.U.B. ends up probably varies too: the CRPG Addict called his Montreal
  lab the unlucky case.
- **DOSBox speed** **[Reported]** — the game is turn-based, so extra speed only shortens waits and
  animations; the CRPG Addict ran his emulator at about 400% speed. Combine that with a short
  message delay (`Y`) and quick-combat delay 0.
- **The manual quiz** **[Verified]** — the program carries six manual-lookup questions, stored with
  the G.U.B. dialogue (when exactly one is asked was not established). The page numbers are those of
  the printed manual. Answers, all checked against the manual:

| Question | Answer |
| --- | --- |
| How many types of cronies are there? (page 8) | **B) 3** |
| What is the carrying capacity of a Sports Car Conv.? (page 7) | **C) 80** |
| Which country has more cities? (page 18) | **C) The same in both** (eight each) |
| What is the last date in the journal? (page 3) | **A) Dec. 25, 1999** |
| What are the mutants? (page 11) | **B) Zombies** |
| What is the first page of the combat rules? | **B) 12** |

For direct memory/save editing, see the [Roadwar 2000 trainer](../Roadwar2000Trainer/README.md).

---

## 10. Sources

**Confidence legend.** **[Verified]** — confirmed by two independent sources, or by this repo's own
analysis of the game files or the running game. **[Reported]** — a single source only. Facts in
sections 4–7 without a tag come from the manual or from the game's own data and text.

**This repository**

- [`Roadwar2000Trainer/docs/reverse-engineering.md`](../Roadwar2000Trainer/docs/reverse-engineering.md)
  — save format and location, the fuel display rule, `5 × mass²`, vehicle/loot/city tables read
  from `START.EXE`, the three manual misprints, fuel-additive and crony tests in the running game,
  map format and the Houston anomaly, and the failed search for how city control is stored.
- [`Roadwar2000Trainer/docs/strategy-guide.md`](../Roadwar2000Trainer/docs/strategy-guide.md) — the
  earlier strategy guide; its maps, gazetteer and vehicle table were re-checked against the game
  files for this guide.
- The game files themselves (`START.EXE`, the `*.R2K` overlays, `WEST.MAP`/`EAST.MAP`,
  `CHICAGO.RWS`): the version string, prompts, key letters, special-city text, endgame dialogue,
  upgrade-shop effects and the manual quiz were read straight out of them.
- `docs/maps/Roadwar2000/*.svg` — city-position maps generated from the game's city table.

**Manuals**

- *Roadwar 2000* rulebook (journal, rules, players' notes, vehicle table, region list) —
  transcription by Soulblazer for Home of the Underdogs, shipped in the game folder as `rw2000.txt`.
- SSI instruction sheet for the Apple IIGS/Atari ST/Amiga and **IBM** versions, with the full
  rulebook scan: <https://www.mocagh.org/ssi/roadwar2kaus-manual.pdf>
- Later WizardWorks reissue manual (Atari ST/Amiga): <https://mocagh.org/ssi/roadwarbonus-roadwar2k-manual.pdf>

**Web**

- The CRPG Addict, "Game 242: Roadwar 2000 (1986)", 20 February 2017, and its reader comments:
  <https://crpgaddict.blogspot.com/2017/02/game-242-roadwar-2000-1986.html>
- Steve Panak, review of *Roadwar 2000* (Atari ST), *ST-Log* 20, June 1988:
  <https://www.atarimagazines.com/st-log/issue20/06_1_REVIEW_ROADWAR_2000.php>
- Wikipedia, *Roadwar 2000*: <https://en.wikipedia.org/wiki/Roadwar_2000>
- GOG dreamlist entry: <https://www.gog.com/dreamlist/game/roadwar-2000-1986>

**Could not be confirmed:** how many cities you must control before the G.U.B. makes contact;
which terrain classes the loot table's last two frequency columns belong to; the effect of the SSI
building visit; which cities give the food supplements, snow tires and wine-country events; when the
manual quiz is asked; and the exact squares where the two overland maps join. A second round of web
searches (December 2026) found nothing on the G.U.B. threshold, and still no cheat codes for any
version. For the SSI building it found only a second half-remembered reader comment (§9.1).

### Corrections to earlier material in this repo

- **The politician** — the trainer's old strategy guide
  ([`Roadwar2000Trainer/docs/strategy-guide.md`](../Roadwar2000Trainer/docs/strategy-guide.md))
  reverses his role. It says a good politician "sometimes talks a rival politician into joining
  instead of fighting". The manual says the opposite: he can "talk a lesser politician out of
  offering to join you". The old guide also calls him "the reason you can walk out of a
  bureaucrat-run town without paying". The manual says only that he *reduces* the bribes you pay to
  bureaucrats.
- **Keyboard Setup 2** — the old guide says both setups use the number row, with Setup 2 merely
  renumbered like a keypad. Setup 2 is the numeric keypad itself: SSI's IBM sheet draws it as the
  arrows plus Home/End/PgUp/PgDn, and the program's setup screen draws the same keys by their keypad
  digits (§3.1).
- **Loot figures** — the old guide's loot section quotes the game-data numbers as if they were
  what a site pays ("Military base, 60", "Fuel storage tank, 100", "Junkyard, 30"). They are the
  table values in `START.EXE`, and real finds vary; the CRPG Addict reports armouries yielding
  thousands of rounds. The old guide also says fuel tanks have "a frequency of 100 on roads", but
  which terrain that column belongs to is not confirmed (§7.2).
- **The generated cluebook's map legend** (`cluebooks/Roadwar2000-cluebook.html`) says "pale gold is
  small, orange is large, and bright gold is a metroplex-scale prize". The colours actually group
  cities by **starting supply level**: under 40, 40–99, and 100 or more (§6.1). That is not city
  size, and a looted big city keeps its colour.
