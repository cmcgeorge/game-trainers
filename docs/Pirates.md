# Sid Meier's Pirates! — Clue Book & Strategy Guide

*MicroProse Software, 1987 · Covers: IBM PC DOS, "IBM version 432.02" (the DOS conversion of the original self-booting floppy release: `PIR.EXE` + the `DISK1`/`DISK2`/`DISKS` images), played under DOSBox. This is the original game, not* Pirates! Gold *(1993) or the 2004 remake.*

> **Spoiler levels.** Sections 1–4 are spoiler-light. Section 5 (Campaign & scenario guide) and the maps are full spoilers, including the convoy schedules the original copy protection asked you about.

## Contents

1. [The game at a glance](#1-the-game-at-a-glance)
2. [Getting started](#2-getting-started)
3. [Controls](#3-controls)
4. [How the game works](#4-how-the-game-works)
5. [Campaign & scenario guide](#5-campaign--scenario-guide)
6. [Maps](#6-maps)
7. [Reference](#7-reference)
8. [Tips & strategy](#8-tips--strategy)
9. [Cheats & exploits (no trainer needed)](#9-cheats--exploits-no-trainer-needed)
10. [Sources](#10-sources)

---

## 1. The game at a glance

You are a privateer, pirate or adventurer on the Spanish Main in one of six historical periods between
1560 and 1680. You sail, trade, fight ships, sack towns, duel, court governors' daughters, rescue your
scattered family and dig up buried treasure. There is **no victory screen**: at some point you
**retire**, and the game scores the life you led. Your fortune, rank, land, reputation, wife, family and
health decide what you become — from **Beggar** to **King's Advisor**.

It is an open-ended action–strategy game built from short arcade sequences (sailing, sea battles, fencing,
land battles, taking a sun sight) tied together by menus in ports.

**What wins.** The manual says the quality of your retirement is the sum of your personal fortune, rank,
lands, reputation, wife and "especially pleasing events" such as rescuing family members. Gold in the
ship's hold counts for nothing until you **Divide up the Plunder**, which converts the crew's money into
shares and puts yours into your personal wealth.

**Career length.** The manual puts a typical career at five to ten years of active play. Wounds and
age wear down your health (Fine → Good → Fair → Poor); when health is poor you are advised to retire, and
if you ignore it you eventually cannot recruit a crew.

**Version notes for this build.**

- The 1987 IBM release booted from its own floppy and was disk-copy-protected. The copy here is a DOS
  conversion: `PIR.EXE` (1,983 bytes) opens the disk images as ordinary files, serves the game's raw
  sector reads from them and then runs `DISKP`, the actual game. Because every sector comes from a file,
  the disk check cannot fail.
- The original also asked a manual-lookup question at the start (when does the Treasure Fleet or Silver
  Train reach a given town?). This repo's teardown decoded the program's entire 589-record text table and
  found **no question, prompt or wrong-answer text** in this build, so you go straight into the game. The
  answer key is still printed in [§5.6](#56-the-treasure-fleet-and-silver-train-schedules), because the
  same tables decide where the convoys really sail.
- The loader adds one key the original never had: **F10 quits to DOS from anywhere** (see §3).
- The IBM version has two features the manual's broadsheet calls out as IBM-specific: you can **divide
  your party** and leave men behind (leave them food, or they desert), and **governors ask small favours**,
  a way to earn rank even in peacetime.

**Running it today.** Put `pir.exe`, `diskp`, `disk1`, `disk2` and `disks` in one folder, mount it in
DOSBox and run `PIR` (not `DISKP`) from that folder:

```
mount c C:\path\to\GAMES
c:
cd \PIRATES
pir
```

All four data files must be in the current directory or the loader stops with
`Files DISK1,DISK2,DISKP must be in current dir.`

---

## 2. Getting started

### 2.1 First-run questions

| Question | Choose |
|---|---|
| Graphics: CGA / Tandy-1000 / EGA | **EGA** (the manual says EGA for EGA or VGA machines) |
| Drives: 1 or 2 floppy drives | Either — the loader serves both "disks" |
| Control: Joystick / Keyboard | **Keyboard** unless you have a joystick configured in DOSBox |

### 2.2 The main menu

| Option | What it is |
|---|---|
| **Start a New Career** | The real game, from arrival to retirement. |
| **Continue a Saved Game** | Four save slots on the save disk (`DISKS`). |
| **Command a Famous Expedition** | Six short historical scenarios that end when you divide the plunder (see §5.7). The manual says these are not for novices. |

### 2.3 Creating your captain

1. **Special historical period?** Answering *No, thanks* gives you **1660, The Buccaneer Heroes** — the
   manual calls it the most advantageous era for piracy. The six periods are in §5.5.
2. **Nationality / role.** Your role depends on the era (English Buccaneer, French Corsair, Dutch Trader,
   Spanish Renegade, and so on — §5.5). It sets where you start, your ship(s), crew, money and reputation.
   Your nationality does not bind you: your deeds decide who rewards you and who opens fire. There is no
   Dutch role in 1560.
3. **Family name** — up to nine characters.
4. **Difficulty.** Apprentice, Journeyman, Adventurer or Swashbuckler (§4.1). It sets how helpful your
   officers are and how big a share of the plunder you keep.
5. **Special ability** — one of five (§4.2).

The manual's quick start for a first game: New Career → No special period (1660) → English → Apprentice →
Skill at Fencing.

### 2.4 Recommended first builds

| Goal | Era | Nationality | Ability | Why |
|---|---|---|---|---|
| Learn the game | 1660 | English | Fencing | Many friendly English ports, weak Spanish towns, and fencing decides boardings, town assaults and escapes. |
| Convoy hunter | 1640 or 1660 | French | Navigation | Tortuga sits between Santo Domingo, Cuba and the Florida Channel (the manual's own advice for French privateers). |
| Trader | 1640 or 1680 | Dutch | Wit and Charm | Curaçao and Barbados are the richest non-Spanish markets (manual); charm helps with governors. |
| Long career | any | any | Medicine | Medicine preserves your health and reduces the effect of wounds, so you can keep going longer. |

### 2.5 The first hour

1. Look around the starting port: visit the Governor (news of wars and alliances), the tavern (recruits
   and information) and the merchant. **Do not divide the plunder yet** — the manual warns against it on
   your first visit.
2. Leave town, set sail toward an enemy of your sponsor nation, and **investigate** sails. Hail ships you
   do not want to fight: news is free.
3. Take your first prizes by boarding rather than sinking (you keep the cargo).
4. Sell cargo and surplus ships in a friendly port, report to a friendly governor, then divide the plunder.
5. Use a **trial retirement** (§9.2) to see how your score is building, then return to the sea.

---

## 3. Controls

The IBM version is played with the numeric keypad (or a joystick). The keypad emulates the joystick:
**1–9 are the eight directions**, and **5 or Enter is the trigger**.

### 3.1 General

| Key | Action |
|---|---|
| Keypad 8 / 2 | Move the menu highlight up / down |
| 5 or Enter | Select (trigger) |
| Space | Pause / resume (all action screens) |
| V | Cycle sound: off / background only / all sounds |
| **F10** | **Quit to DOS** — added by the `PIR.EXE` loader, works anywhere |
| Ctrl-Alt-Del | The original "quit" (rebooted the PC); under DOSBox use F10 instead |

### 3.2 Sailing the Caribbean and marching overland

| Key | At sea | On land |
|---|---|---|
| Any direction | Set sail in that direction (from the coast) | March in that direction |
| 4 / 6 | Turn to port / starboard | — |
| No key | Hold course | Stand still |
| 5 / Enter | Information menu (Party Status, Personal Status, Ship's Log, Maps, Cities, Take Sun Sight, Search, Save Game) | Information menu |

Sail straight at the coast to anchor; the crew disembarks automatically. Shoals (breaking water) can
rip the bottom out of a ship — except pinnaces and sloops, which cross them safely.

### 3.3 Sea battles

| Key | Action |
|---|---|
| 4 / 6 | Turn to port / starboard |
| 8 | Full sails (fastest; more exposed to rigging damage) |
| 2 | Battle sails (slower, safer; battles start under battle sails) |
| 5 / Enter | Fire the broadside that faces the enemy |
| Steer into the enemy | Grapple and board (leads to a sword fight) |

Changing sail pauses reloading (the gun crews go aloft).

### 3.4 Fencing

You stand on the **right**; the enemy is on the left.

| Keypad | Move |
|---|---|
| 7 / 4 / 1 | Attack high / mid / low (moves you forward) |
| 7 / 4 / 1 with the trigger (5 / Enter) held | Slash high / mid / low (slower, double damage) |
| 8 / (no key) / 2 | Parry high / mid / low |
| 9 / 6 / 3 | Retreat while parrying high / mid / low |

The broadsheet describes slashes and "move all groups" (§3.5) as *joystick direction with the trigger
held*; it does not spell out the keypad equivalent, so hold 5 or Enter while pressing the direction key.

Retreating off the right edge of the screen ends the fight (you lose whatever you were fighting for).
In EGA the enemy's **shirt colour shows his weapon**: yellow = cutlass, blue = longsword,
green = rapier (you wear white).

### 3.5 Land battles

| Key | Action |
|---|---|
| 5 / Enter | Change the highlighted group (shown in white; your other groups are grey, the enemy red) |
| Direction | Move the highlighted group only |
| Direction with the trigger held | Move all groups together |

There is no fire key. Groups fire muskets automatically when they are **stationary** and an enemy is in
range, and melee automatically when they move into contact.

### 3.6 Other screens

| Screen | Controls |
|---|---|
| Trading / moving cargo | Up/down selects a line; flick **left** to buy or take, **right** to sell or abandon; trigger to finish |
| Sun sight (astrolabe) | Left/right moves the astrolabe under the sun; up/down raises the platform to touch the bottom of the sun; trigger to finish |

---

## 4. How the game works

### 4.1 Difficulty — it is mostly about your share

At each division of plunder, a fixed percentage goes to the officers, of which you are one. Each
officer's share is "a bit over 2%". The number of shares you hold depends on difficulty:

| Difficulty | Your shares | Your cut of the party's gains | Officer help |
|---|---:|---:|---|
| Apprentice | 2 | 5% | Expert officers; the sailing master gives you a dead-reckoning longitude estimate |
| Journeyman | 4 | 10% | Still quite good |
| Adventurer | 6 | 15% | Mediocre |
| Swashbuckler | 8 | 20% | "Drunken gutter swine" |

A further flat 10% goes to your patrons and sponsors, who make it available as capital for your next
voyage. The crew splits the rest equally.

**Crew size does not change your share** (the manual says this rule exists to stop captains leading
their crews into massacres). But the size of each crewman's share affects your **reputation**: large
shares raise it and make recruiting easier; small shares lower it.

### 4.2 Special abilities

| Ability | Effect (manual) |
|---|---|
| Skill at Fencing | Your reflexes make enemy actions seem sluggish. Helps every duel, boarding, town assault and escape. |
| Skill at Navigation | Makes travel faster and easier. |
| Skill at Gunnery | Your broadsides are more likely to hit. |
| Wit and Charm | Helps with governors and other people of high station. |
| Skill at Medicine | Keeps you healthy longer and reduces the effect of injuries, so your career lasts longer. |

### 4.3 Crew, morale and food

- **Mood** (Party Status) runs **Happy! → Pleased → Unhappy → Angry!**. It depends on the party's
  **gold** — the crew cares little about captured ships or cargo — and on time. The manual says it is
  hard to keep a crew pleased for more than a year and almost impossible beyond two.
- Unhappy or angry crews **desert in port**; angry too long and they **mutiny**, and you must fight for
  your command.
- A **small crew is easier to keep happy** (bigger shares each). Converting plundered cargo to gold in a
  high-price town also helps morale.
- **Food:** the panel shows days of food left. When it runs out, men defect. A party you leave behind
  with **Divide Party** deserts if it runs out of food.
- Each ship needs **at least 8 men** to sail; below that you abandon a ship. Each cannon needs **4 men**
  to work it in battle.

### 4.4 Battle morale

In boardings and land battles each side's morale runs **Wild!! → Wild! → Strong → Firm → Angry → Shaken
→ Panic**. Hits you land on the enemy leader lower his side's morale; hits on you lower yours. A side
with high morale can beat a larger side with low morale.

**Surrender:** a leader in **panic** who is hit surrenders, and so does a leader whose force is down to
**one man** when he is hit — regardless of morale. Striking a man who has surrendered may make him fight
on.

### 4.5 Sea battles

- You choose your flagship from your fleet before each battle; only it fights. Its size caps the men and
  guns you can bring.
- Reload speed depends on crew morale; enemy reload speed depends on crew quality (warships, pirates and
  pirate-hunters are better than merchants and fluyts).
- A broadside's effect depends on the guns firing and the size of the target.
- Escape by sailing away until the range opens, or by waiting for nightfall. If you escape from an
  undamaged enemy and have two or more ships, the pursuer may take one of them.
- **Prizes:** after a win you either send a prize crew (8 men; the prize may slow your whole fleet — the
  fleet sails at the speed of its slowest ship) or plunder and sink her. You always take all the gold;
  gold weighs nothing.

### 4.6 Towns

| Arrival | Notes |
|---|---|
| **Sail into harbour** | Forts may fire if the nation is hostile, or if it is wary and the governor dislikes you. |
| **March into town** | When arriving overland. |
| **Attack town** | By sea: sail your flagship to the shore beside the fort, land the men, and fight on the battlements. By land: the garrison may sally out for a land battle, or wait in the fort. |
| **Sneak into town** | Hide the ships and slip in at night. Avoids fort fire, and gives you the best chance of seeing a governor during an amnesty — but you cannot recruit or divide the plunder, and if your reputation is high you may be recognised, fight your way out or be imprisoned. |

In town:

- **Governor** (only towns with more than 600 citizens have one): news of wars and alliances, rewards
  for service, promotions and land, and — with luck and prestige — his daughter. After a visit you
  cannot get in again for a while.
- **Tavern:** recruits on your **first open visit** only (crewmen are "attracted to heroes, not drunks"),
  news, and travellers who sell information about towns and people.
- **Merchant:** buys and sells food, goods, the era's export crop (hides, tobacco or sugar) and cannon;
  repairs ships; buys surplus ships. Big, rich towns have high prices and deep stocks; poor towns have low
  prices and small warehouses.
- **Divide up the Plunder** ends the voyage (§4.1). The crew takes its shares **and** splits the ships,
  cargo and cannon; you keep only your flagship. Refitting takes a few months.

### 4.7 Spanish trade restrictions

Spanish towns may legally trade only with accredited Spanish merchants, but they bend the law depending
on their economy:

| Town economy | Trades with outsiders? |
|---|---|
| Struggling | Almost anyone, except pirates with an extremely evil local reputation. Low prices, little stock. |
| Surviving | Foreigners with a fairly decent local reputation. Modest prices and stock. |
| Prospering | Only captains of high repute. Fairly high prices. |
| Wealthy | Almost always follows the law. High prices, plentiful goods. |

Merchants in non-Spanish towns are usually happy to trade with privateers, pirates and smugglers.

### 4.8 Politics, rank and land

- Attacking a nation's ships or towns makes it **wary**, then **hostile**. Its enemies applaud you; its
  allies are angered.
- War and peace declarations are public; the **end of an alliance is not** — governors know.
- **Military ranks** a governor grants: **Ensign → Captain → Major → Colonel → Admiral**. Then titles of
  nobility: **Baron → Count → Marquis → Duke**. Both lists appear in the game's own text table.
- The more you achieve at one rank, **the more land you receive** at your next promotion.
- You can curry favour with a governor by capturing pirates in his waters. He is dismayed if you take
  his nation's ships near his town, and especially if you plunder his town.
- **Pirate amnesty:** a nation may forgive past piracy; governors may charge for the pardon. Sneaking in
  is the safest way to reach a governor while you are still unpopular.

### 4.9 The calendar

This repo's disassembly shows the game runs a flat **360-day year of twelve 30-day months**, and the
convoy schedule is driven by half-months (15 days). Long voyages, stays in taverns and refits all spend
days.

### 4.10 Navigation

- **Latitude** comes from a sun sight with the astrolabe, at noon (clouds make it hard).
- **Longitude** is dead reckoning: at Apprentice your sailing master estimates it for you; at higher
  levels you guess from how far you have sailed east or west.
- Prevailing winds are easterly trades. You cannot sail straight into the wind. Fore-and-aft rigs
  (pinnace, sloop, barque) sail best on a beam reach; square-riggers on a broad or running reach. In light
  winds small ships are often faster; in strong winds big ships with the wind behind them are faster.
- Storm clouds bring strong winds but can trap you if you sail too close.

### 4.11 Colonies change

Towns grow and decline: trade and smuggling help them; piracy in their waters hurts them; Indian attacks
deplete garrisons; disease cuts garrison and population; gold strikes bring a one-time boom; pirate raids
take the gold and damage the economy. After a major event a town shows "no information" until you visit
it or buy news from a traveller.

---

## 5. Campaign & scenario guide

> Full spoilers from here on.

### 5.1 Opening (first voyage)

- Pick targets your sponsor nation is at war with; check at the governor's first.
- Hunt **merchantmen and fluyts** first: weak guns, good cargo, crews that often give up after a
  broadside or two. Avoid frigates and war galleons until your crew and flagship can take them.
- **Board rather than sink**, and keep a fast flagship. The manual's advice is to match rigs: against a
  fore-and-aft rigged ship you need a sloop or similar, or it will escape upwind.
- Do not let the fleet grow faster than your crew: every prize needs 8 men and may slow you.
- Sell surplus ships and cargo before dividing, then divide before morale collapses.

### 5.2 Middle years (rank, land and a bride)

- Serve one or two nations consistently so their governors keep promoting you; each promotion brings
  land, and the more you do at a rank, the more land comes with the next one.
- Take on the governors' small favours (an IBM-only feature) to earn rank in peacetime.
- Court a governor's daughter when you have the prestige; the manual hints she is also a source of
  inside political information.
- Buy information in taverns to track down your **four lost relatives** (sister, father, mother,
  uncle) and to collect **treasure map pieces** (pirate treasure and the lost Inca treasure). Maps
  show the treasure at the centre; follow the map, then use **Search** on land (a failed search costs a
  day; without the right map piece you always find nothing).

### 5.3 Big targets

- **Convoys:** the Treasure Fleet and Silver Train follow fixed schedules each era (§5.6). The town
  message reads *"The Treasure Fleet is in the harbor!"* or *"The Silver Train is in town!"* when you
  arrive while it is there.
- **Rich towns:** the treasuries in §6.2. Big fortified ports (Cartagena, Havana with four forts) wreck
  ships that sail in; **land nearby and march** instead.
- **Panama** is the richest town in most eras and is defended by a single fort (two in 1680). The
  manual describes it as the Pacific terminus of the silver trade, linked to Nombre de Dios / Puerto
  Bello by a mule trail over the isthmus, and the game data places it just south of those ports: land
  on the Caribbean coast and march. This is Henry Morgan's 1671 raid, which the King's Pirate
  expedition recreates.
- **Gran Granada** (Lake Nicaragua) has a large treasury and **no fort** in every era.
- Do not raid a town just after another pirate raid: the manual notes it will be cleaned out and the
  garrison reinforced. Towns hit by Indian attacks or disease have weaker garrisons.

### 5.4 Late career and retirement

- After every division you may retire. If health permits you can **return to the pirate life**, so a
  trial retirement is a free way to see your current standing (§9.2).
- Retire while your health is still Fair or better; a captain at death's door starts a poor retirement.
- Personal wealth, high rank or a title, land, reputation, family rescued and a good marriage all count.

### 5.5 The six eras

Town counts below are from the era tables in `DISK1` (excluding the two Florida Channel waypoints).

| Era | Towns (Sp/En/Fr/Du) | Roles | The manual's advice |
|---|---|---|---|
| **The Silver Empire, 1560** | 25 / 2 / 3 / 0 | English Seahawk, French Corsair, Spanish Renegade | Extremely challenging; not for novices. Almost everything is Spanish. The only non-Spanish governor is at **St. Augustine** (French) — stay friendly there, because all non-Spanish promotions, titles and land must come from him. Husband your crew and avoid dividing for as long as possible. |
| **Merchants and Smugglers, 1600** | 26 / 2 / 2 / 0 | English Explorer, French Adventurer, Dutch Trader, Spanish Renegade | Like 1560 but Spain slightly weaker and Europe drifting toward peace. Consider smuggling between friendly Spanish ports and **Trinidad**. Dutch traders: keep the crew under twenty (never below eight) and pay them off regularly. |
| **The New Colonists, 1620** | 26 / 4 / 3 / 3 | English Adventurer, French Huguenot, Dutch Privateer, Spanish Renegade | First successful non-Spanish colonies; a well-outfitted force can try for the Treasure Fleet at sea. **Tortuga** and **Petit Goâve** are ideal French bases near the Florida Channel. Watch for Spanish counter-attacks on young colonies. |
| **War for Profit, 1640** | 24 / 7 / 5 / 3 | English Adventurer, French Privateer, Dutch Trader, Spanish Renegade | The heyday for small independent buccaneers; enjoyable at all skill levels. Spain is almost always at war with someone. Friendly English colonies buy loot and fill taverns. |
| **The Buccaneer Heroes, 1660** (default) | 22 / 8 / 6 / 3 | English Buccaneer, French Buccaneer, Dutch Adventurer, Spanish Renegade | The "Golden Age of Buccaneering". English: **Port Royale** is a fine base, **Barbados** the best place to sell large amounts of loot. French: four buccaneer ports on Hispaniola make recruiting easy. **Barbados and Curaçao** are the richest non-Spanish ports. |
| **Pirates' Sunset, 1680** | 20 / 10 / 6 / 3 | English Pirate, French Buccaneer, Dutch Adventurer, Spanish Costa Guarda | Pirate-hunting warships appear more often and non-Spanish ports are bigger and better fortified; trading prospects are the best in fifty years. Take pirate amnesties when offered so you are ready for a sudden peace. Letters of marque are harder to find. |

### 5.6 The Treasure Fleet and Silver Train schedules

Both convoys sail fixed annual routes. Read each entry as *town — month, first or second half*. A convoy
stays in a town until its next listed stop. "Florida Channel" is two map waypoints north of Havana; the
fleet passes the southern one in the listed half-month and the northern one half a month later, then
leaves for Spain. Outside these dates the fleet is in Seville and the train is in Peru, out of reach.

These tables come from the route rows in the game's own data (`DISK1`), decoded by this repo's
teardown, and they agree entry for entry with the itineraries printed in the 1987 manual (archive.org
scan). In **1620 and 1660** both convoys run a month earlier than in the other eras — that is in the
game's own slot arithmetic, not a typo.

**1560**

| # | Treasure Fleet | Silver Train |
|---:|---|---|
| 1 | Cumana — Oct early | Cumana — Apr early |
| 2 | Puerto Cabello — Oct late | Borburata — Apr late |
| 3 | Maracaibo — Nov early | Puerto Cabello — May early |
| 4 | Rio de la Hacha — Nov late | Coro — May late |
| 5 | Nombre de Dios — Dec early | Gibraltar — Jun early |
| 6 | Cartagena — Dec late | Maracaibo — Jun late |
| 7 | Campeche — Jan late | Rio de la Hacha — Jul early |
| 8 | Vera Cruz — Feb early | Santa Marta — Jul late |
| 9 | Havana — Mar early | Cartagena — Aug early |
| 10 | Santiago — Mar late | Panama — Aug late |
| 11 | Florida Channel — Apr late | Nombre de Dios — Oct early |

**1600**

| # | Treasure Fleet | Silver Train |
|---:|---|---|
| 1 | Cumana — Oct early | St. Thome — Apr early |
| 2 | Caracas — Oct late | Cumana — Apr late |
| 3 | Maracaibo — Nov early | Caracas — May early |
| 4 | Rio de la Hacha — Nov late | Puerto Cabello — May late |
| 5 | Santa Marta — Dec early | Coro — Jun early |
| 6 | Puerto Bello — Dec late | Gibraltar — Jun late |
| 7 | Cartagena — Jan early | Maracaibo — Jul early |
| 8 | Campeche — Feb early | Rio de la Hacha — Jul late |
| 9 | Vera Cruz — Feb late | Santa Marta — Aug early |
| 10 | Havana — Mar late | Cartagena — Aug late |
| 11 | Florida Channel — Apr late | Panama — Sep early |
| 12 | | Puerto Bello — Oct late |

**1620**

| # | Treasure Fleet | Silver Train |
|---:|---|---|
| 1 | Caracas — Sep early | St. Thome — Mar early |
| 2 | Maracaibo — Sep late | Cumana — Mar late |
| 3 | Rio de la Hacha — Oct early | Caracas — Apr early |
| 4 | Santa Marta — Oct late | Puerto Cabello — Apr late |
| 5 | Puerto Bello — Nov early | Gibraltar — May early |
| 6 | Cartagena — Dec early | Maracaibo — May late |
| 7 | Campeche — Jan early | Rio de la Hacha — Jun early |
| 8 | Vera Cruz — Jan late | Santa Marta — Jun late |
| 9 | Havana — Feb late | Cartagena — Jul early |
| 10 | Florida Channel — Mar late | Panama — Jul late |
| 11 | | Puerto Bello — Sep early |

**1640**

| # | Treasure Fleet | Silver Train |
|---:|---|---|
| 1 | Caracas — Oct early | Cumana — Apr early |
| 2 | Maracaibo — Oct late | Caracas — Apr late |
| 3 | Rio de la Hacha — Nov early | Gibraltar — May early |
| 4 | Santa Marta — Nov late | Maracaibo — May late |
| 5 | Puerto Bello — Dec early | Rio de la Hacha — Jun early |
| 6 | Cartagena — Jan early | Santa Marta — Jul early |
| 7 | Campeche — Feb early | Cartagena — Jul late |
| 8 | Vera Cruz — Feb late | Panama — Aug late |
| 9 | Havana — Mar late | Puerto Bello — Oct early |
| 10 | Florida Channel — Apr late | |

**1660**

| # | Treasure Fleet | Silver Train |
|---:|---|---|
| 1 | Caracas — Sep early | Cumana — Mar early |
| 2 | Maracaibo — Sep late | Caracas — Mar late |
| 3 | Rio de la Hacha — Oct early | Gibraltar — Apr early |
| 4 | Santa Marta — Oct late | Maracaibo — Apr late |
| 5 | Puerto Bello — Nov early | Rio de la Hacha — May early |
| 6 | Cartagena — Dec early | Santa Marta — Jun early |
| 7 | Campeche — Jan early | Cartagena — Jun late |
| 8 | Vera Cruz — Jan late | Panama — Jul late |
| 9 | Havana — Feb late | Puerto Bello — Sep early |
| 10 | Florida Channel — Mar late | |

**1680**

| # | Treasure Fleet | Silver Train |
|---:|---|---|
| 1 | Caracas — Oct early | Cumana — Apr early |
| 2 | Rio de la Hacha — Oct late | Caracas — Apr late |
| 3 | Santa Marta — Nov early | Maracaibo — May late |
| 4 | Puerto Bello — Nov late | Rio de la Hacha — Jun late |
| 5 | Cartagena — Dec late | Santa Marta — Jul early |
| 6 | Campeche — Jan late | Cartagena — Jul late |
| 7 | Vera Cruz — Feb early | Panama — Aug late |
| 8 | Havana — Mar early | Puerto Bello — Oct early |
| 9 | Florida Channel — Apr late | |

**How to use them**

- **Ambush the fleet where it is weakest and richest:** late in its route — Havana, then the Florida
  Channel in spring — it carries the whole year's treasure. Piet Heyn's 1628 expedition (§5.7) is built
  around exactly this.
- **Take the town the Silver Train is in.** The train ends its route at Puerto Bello (Nombre de Dios
  in 1560) with Peru's silver; arrive while it is there and storm the town.
- The fleet winters at **Cartagena** in December, the best-defended port on the Main — usually a poor
  place to try.

### 5.7 Famous expeditions

Each is a self-contained voyage that ends when you divide the plunder. Forces and difficulty ratings are
the manual's.

| Expedition | Forces | Situation | Manual's rating and advice |
|---|---|---|---|
| **John Hawkins — Battle of San Juan de Ulua, 1569** | Galleon *Jesus of Lubeck*, merchantman *Minion*, four pinnaces; 308 men | Spain at war with France and England; an all-Spanish Caribbean | Fairly difficult. Your flagship is a slow Spanish-type galleon. Peaceful trade opens small Spanish ports but the profits are modest for such a big crew; raids pay better but you cannot take Santiago, Santo Domingo or Panama. Use the privateer anchorages in the Florida Keys and Bahamas for repairs. |
| **Francis Drake — The Silver Train Ambush, 1573** | Merchantman *Pasha*, pinnace *Swan*; 73 men | Spain at war with England | Very difficult. Either trade to build up wealth and crew first, or raid at once and rely on beating enemy leaders sword-to-sword while your band's morale is high. Skill at fencing is advised. |
| **Piet Heyn — The Treasure Fleet, 1628** | Four fast galleons (*Verguide Valk*, *Hollandia*, *Dolfijn*, *Haarlem*), two sloops; 700 men | Holland, England and France at war with Spain | Fairly easy. It is late in the season: hunt off Havana or in the Florida Channel immediately; if you miss the fleet, raid a Spanish port or two. |
| **L'Ollonais — The Sack of Maracaibo, 1666** | One sloop, five pinnaces; 400 men | France at war with England and Spain, allied to Holland; England and Holland at war | Fairly easy. Strong in men, weak at sea: attack ports rather than ships. The Tortuga crew is impatient — one disappointment and mutiny is close, so pick the first target carefully and move fast. |
| **Henry Morgan — The King's Pirate, 1671** | Frigate *Satisfaction*, merchantmen *Lilly* and *Dolphin*, barque *Mayflower*, two sloops, pinnace *Prosperous*; 600 men | England and France at war with Spain | Very easy, but feeding the men and keeping morale up with plunder becomes the real challenge. Morgan took Puerto Bello and sacked Panama. |
| **Baron de Pointis — The Last Expedition, 1697** | Five frigates, one sloop; 1,200 men | France at war with England and Spain | Very easy — the strongest force ever on the Main. The question is how much you can carry off. Play it at Swashbuckler for a challenge. De Pointis historically took Cartagena. |

---

## 6. Maps

### 6.1 The Spanish Main, 1560 and 1660

These maps are **generated from the settlement coordinates in the game's own data** (`DISK1` era
tables, decoded in this repo's `PiratesTrainer`). Each marker sits at the town's map position, scaled
to text (positions are accurate to about one character; long empty stretches of sea have been
shortened vertically). Coastlines are not drawn. `*` Spanish · `+` English · `#` French · `o` Dutch ·
`~` Florida Channel waypoint. A number marks a town whose name would not fit; see the key below each
map.

**1560 — The Silver Empire**

```
                                                 #St.Augustine


                                         Florida Chnl~  #Grand Bahama


                                                            +Nassau
                                     Florida Keys#~Florida Chnl +Eleuthera


                                             *Havana


                                                          *Pr.Principe


                    *Campeche                                   *Santiago
   *Vera Cruz                                                                   *Isabella


                                                                            *Yaguana           *San Juan
             *Villahermosa                                                         *Sant.Domingo
                                                              *Santigo Vega


                                 *Gran Granada
                                                                                     *Coro
                                                           Santa Marta*   *Rio De Hacha                 *Margarita
                                                                                                       *Cumana  *Trinidad
                                                                               *Maracaibo  *1 *Borburata
                                                                   *Cartagena

                                                      *Nombre Dios               *Gibraltar

                                                     *Panama

1 = Pr.Cabello
```

**1660 — The Buccaneer Heroes (the default era)**

```
                                                 *St.Augustine                                    +Bermuda


                                                     ~Florida Chnl


                                                  ~Florida Chnl +Eleuthera


                                             *Havana


                                                          *Pr.Principe


                    *Campeche                                   *Santiago #Tortuga
   *Vera Cruz                                                             #Port-De-Paix


                                                                                               *San Juan
             *Villahermosa                                     Petit Goave##1      *Sant.Domingo         oSt.Martin
                                                              +Port Royale                                oSt.Eustatius
                                                                                                          +St.Kitts
                                                                                                     Nevis+ ++Antigua
                                                                                                            2
                                                                                                              #Guadeloupe


                                                                                                                #Martinique


                                                                                                                     +Barbados
                                               *San.Catalina


                                                                                       oCuracao
                                 *Gran Granada

                                                           Santa Marta*   *Rio De Hacha                 *Margarita
                                                                                                       *Cumana  *Trinidad
                                                                               *Maracaibo     *Caracas
                                                                   *Cartagena

                                                    *Puerto Bello                *Gibraltar

                                                     *Panama

1 = Leogane   2 = Montserrat
```

Names are spelled as the game spells them (its name field is twelve characters, hence "Sant.Domingo",
"Pr.Principe", "Santigo Vega" for Santiago de la Vega, and so on).

### 6.2 Every town in every era

From the same data: nation, starting treasury (thousands of gold), forts and garrison at the start of each
era. Values drift during play as towns are sacked, grow and change hands. Rows are sorted west to east by
map column. Where a town changes name between eras (the game models history this way), both names are
shown.

`Sp`/`En`/`Fr`/`Du` = nation · `50k` = treasury · `2F/350` = forts / soldiers · `—` = not present.

| Town (map col, row) | 1560 | 1600 | 1620 | 1640 | 1660 | 1680 |
|---|---|---|---|---|---|---|
| Vera Cruz (4, 92) | Sp 50k 2F/350 | Sp 45k 2F/300 | Sp 40k 3F/250 | Sp 40k 3F/250 | Sp 35k 4F/300 | Sp 35k 4F/280 |
| Villahermosa (17, 104) | Sp 20k 0F/200 | Sp 20k 0F/180 | Sp 20k 0F/160 | Sp 18k 0F/180 | Sp 15k 0F/150 | Sp 15k 0F/140 |
| Campeche (26, 90) | Sp 40k 1F/250 | Sp 30k 1F/220 | Sp 30k 1F/200 | Sp 25k 2F/220 | Sp 20k 3F/250 | Sp 20k 3F/240 |
| Belize (34, 111) | — | — | — | — | — | En 0k 0F/20 |
| Gran Granada (44, 160) | Sp 15k 0F/250 | Sp 30k 0F/230 | Sp 28k 0F/180 | Sp 25k 0F/220 | Sp 25k 0F/200 | Sp 25k 0F/180 |
| Havana (60, 64) | Sp 50k 3F/250 | Sp 50k 4F/500 | Sp 70k 4F/440 | Sp 65k 4F/420 | Sp 60k 4F/450 | Sp 60k 4F/400 |
| Providence → San Catalina (63, 150) | — | — | En 2k 1F/80 | Sp 0k 2F/140 | Sp 0k 1F/70 | — |
| St. Augustine (65, 4) | Fr 0k 0F/150 | Sp 0k 1F/100 | Sp 0k 1F/80 | Sp 0k 1F/70 | Sp 0k 1F/80 | Sp 1k 2F/90 |
| Florida Keys (65, 49) | Fr 0k 0F/10 | — | Du 0k 0F/30 | Fr 0k 0F/10 | — | — |
| Puerto Bello (70, 184) | — | Sp 10k 2F/150 | Sp 18k 2F/160 | Sp 20k 2F/250 | Sp 15k 2F/250 | Sp 10k 2F/250 |
| Panama (71, 189) | Sp 50k 1F/250 | Sp 70k 1F/250 | Sp 75k 1F/300 | Sp 75k 1F/350 | Sp 80k 1F/400 | Sp 50k 2F/450 |
| Nombre de Dios (72, 184) | Sp 15k 1F/120 | — | — | — | — | — |
| Grand Bahama (75, 33) | Fr 0k 0F/10 | Fr 0k 0F/50 | Du 0k 0F/30 | — | — | — |
| Puerto Principe (78, 79) | Sp 15k 1F/120 | Sp 15k 1F/120 | Sp 10k 2F/130 | Sp 10k 2F/160 | Sp 10k 2F/220 | Sp 10k 2F/220 |
| Nassau (80, 47) | En 0k 0F/10 | — | — | — | — | En 4k 1F/50 |
| Santiago de la Vega → Port Royale (83, 110) | Sp 0k 0F/20 | Sp 0k 0F/20 | Sp 0k 0F/30 | Sp 0k 0F/50 | En 4k 1F/80 | En 22k 2F/120 |
| Eleuthera (85, 50) | En 0k 0F/10 | Fr 0k 0F/50 | En 0k 0F/40 | En 0k 0F/50 | En 1k 0F/20 | En 2k 0F/40 |
| Santiago (86, 91) | Sp 90k 3F/450 | Sp 90k 3F/400 | Sp 60k 3F/360 | Sp 50k 3F/350 | Sp 40k 3F/300 | Sp 35k 2F/300 |
| Cartagena (89, 178) | Sp 40k 4F/400 | Sp 50k 4F/400 | Sp 50k 4F/400 | Sp 50k 4F/400 | Sp 55k 4F/400 | Sp 60k 4F/350 |
| Santa Marta (94, 168) | Sp 12k 1F/80 | Sp 10k 1F/90 | Sp 10k 1F/90 | Sp 10k 0F/100 | Sp 10k 1F/80 | Sp 0k 1F/70 |
| Tortuga (99, 91) | — | — | Fr 0k 0F/70 | Fr 8k 2F/150 | Fr 5k 1F/70 | Fr 10k 1F/80 |
| Port-de-Paix (99, 93) | — | — | — | — | Fr 8k 1F/90 | Fr 10k 2F/150 |
| Petit Goâve (99, 106) | — | — | Fr 0k 0F/50 | Fr 2k 0F/70 | Fr 5k 0F/80 | Fr 4k 0F/100 |
| Rio de la Hacha (99, 166) | Sp 30k 1F/160 | Sp 30k 1F/200 | Sp 25k 1F/200 | Sp 20k 1F/160 | Sp 18k 1F/120 | Sp 4k 1F/120 |
| Leogane (100, 104) | — | — | — | — | Fr 2k 0F/60 | Fr 3k 2F/110 |
| Yaguana (102, 103) | Sp 0k 0F/30 | — | — | — | — | — |
| Maracaibo (105, 174) | Sp 15k 1F/120 | Sp 10k 1F/130 | Sp 12k 1F/140 | Sp 15k 2F/200 | Sp 15k 2F/120 | Sp 0k 3F/150 |
| Isabella → La Vega (107, 93) | Sp 0k 0F/50 | Sp 0k 0F/50 | Sp 0k 0F/10 | Sp 0k 0F/40 | — | — |
| Gibraltar (108, 183) | Sp 0k 0F/50 | Sp 0k 0F/60 | Sp 0k 0F/50 | Sp 0k 0F/60 | Sp 1k 0F/50 | — |
| Santo Domingo (111, 104) | Sp 10k 4F/500 | Sp 10k 4F/400 | Sp 9k 3F/330 | Sp 9k 3F/290 | Sp 8k 3F/280 | Sp 8k 3F/300 |
| Coro (113, 165) | Sp 10k 0F/100 | Sp 0k 0F/80 | Sp 0k 0F/70 | — | — | — |
| Curaçao (116, 159) | — | — | Du 0k 1F/90 | Du 8k 2F/200 | Du 15k 2F/180 | Du 20k 3F/160 |
| Puerto Cabello (121, 174) | Sp 10k 1F/80 | Sp 0k 1F/80 | Sp 0k 1F/70 | — | — | — |
| Borburata → Caracas (125, 173) | Sp 10k 1F/180 | Sp 5k 1F/300 | Sp 5k 1F/250 | Sp 10k 2F/200 | Sp 12k 2F/250 | Sp 10k 2F/250 |
| San Juan (127, 103) | Sp 6k 3F/300 | Sp 6k 3F/280 | Sp 5k 3F/270 | Sp 5k 3F/260 | Sp 4k 3F/250 | Sp 4k 3F/260 |
| Bermuda (131, 3) | — | — | — | En 0k 0F/30 | En 1k 0F/30 | En 2k 0F/30 |
| Cumana (137, 172) | Sp 25k 1F/200 | Sp 15k 1F/200 | Sp 15k 1F/190 | Sp 10k 2F/200 | Sp 10k 2F/180 | Sp 8k 2F/160 |
| Margarita (139, 167) | Sp 25k 1F/130 | Sp 10k 1F/110 | Sp 10k 0F/90 | Sp 6k 0F/90 | Sp 6k 0F/80 | Sp 4k 1F/60 |
| St. Martin (140, 105) | — | — | — | Du 0k 0F/70 | Du 3k 1F/60 | Du 4k 1F/50 |
| St. Eustatius (141, 109) | — | — | — | Du 7k 1F/110 | Du 12k 2F/80 | Du 10k 1F/60 |
| St. Christoph → St. Kitts (141, 111) | — | — | Fr 0k 0F/40 | En 4k 2F/140 | En 6k 2F/100 | En 8k 1F/120 |
| Nevis (142, 113) | — | — | En 0k 0F/40 | En 0k 1F/110 | En 2k 1F/80 | En 2k 1F/100 |
| Montserrat (144, 116) | — | — | — | En 0k 0F/20 | En 2k 1F/60 | En 0k 1F/60 |
| Antigua (145, 114) | — | — | — | En 0k 0F/20 | En 2k 0F/60 | En 2k 0F/60 |
| Guadeloupe (146, 121) | — | — | — | Fr 2k 1F/100 | Fr 10k 2F/160 | Fr 10k 3F/200 |
| St. Thome (146, 187) | — | Sp 0k 0F/40 | Sp 0k 0F/20 | — | — | — |
| Grenada (148, 157) | — | En 0k 0F/10 | — | — | — | — |
| Martinique (149, 134) | — | — | — | Fr 2k 1F/100 | Fr 10k 2F/160 | Fr 10k 3F/200 |
| St. Lucia (149, 138) | — | En 0k 0F/10 | — | — | — | — |
| Trinidad (149, 172) | Sp 0k 0F/10 | Sp 0k 0F/30 | Sp 0k 0F/30 | Sp 0k 0F/40 | Sp 0k 0F/50 | Sp 0k 0F/50 |
| Barbados (156, 146) | — | — | En 2k 1F/70 | En 12k 2F/180 | En 18k 2F/150 | En 15k 3F/180 |

Notes: Gran Granada is spelled "GRAN GRANDA" in the 1680 data — that is MicroProse's typo, not a
transcription error. Map columns run west → east and rows north → south (0–255 scale).

---

## 7. Reference

### 7.1 Ships (manual's gazetteer)

Speed is best speed in leagues per watch, light wind – strong wind. Cargo is burden in tons.

| Ship | Speed | Best point of sailing | Max guns | Typical guns | Max men | Cargo | Notes |
|---|---|---|---:|---|---:|---:|---|
| Pinnace | 9–10 | Broad beam / beam reach | 8 | 2–4 | 64 | 20 | Fastest close-hauled; crosses shoals safely |
| Sloop | 9–10 | Broad or broad beam reach | 12 | 4–6 | 96 | 40 | Very fast and handy in light wind; crosses shoals; slower than big ships in strong wind |
| Barque | 9–12 | Broad beam reach | 16 | 4–6 | 128 | 60 | Largest fore-and-aft rig; oars let it row into the wind |
| Cargo Fluyt | 9–12 | Running reach | 20 | 4–12 | 160 | 80 | Tiny crew, big hold; poor warship; often surrenders quickly |
| Merchantman | 9–12 | Broad reach | 24 | 6–12 | 198 | 100 | Peaceful traders — but converted pirate merchantmen are dangerous |
| Frigate | 9–12 | Broad or running reach | 28 | 26–28 | 224 | 120 | Fast, handy, well-drilled navy crews |
| Fast Galleon | 9–12 | Broad or running reach | 28 | 24 | 224 | 120 | Faster and handier than a Spanish galleon in light wind; poor close-hauled |
| War Galleon | 7–15 | Broad or running reach | 32 | 28–32 | 256 | 140 | Soldiers and noble officers; brave and formidable |
| Galleon (Spanish) | 7–15 | Broad reach | 36 | 20–24 | 288 | 160 | Largest ship; slow to turn, very poor close-hauled |

The game's own ship list also includes a **FORT** entry (used when you fight a town's fort from the sea).

### 7.2 Swords

| Weapon | Reach | Damage per hit | Manual's advice |
|---|---|---|---|
| Rapier | Longest | Least | Good for parry-based fencing |
| Longsword | Medium | Between the other two | A good all-rounder (Captain Sydney's choice) |
| Cutlass | Shortest | Twice a rapier's | The novice's choice: keep attacking high, middle and low |

A **slash** does twice the damage of a normal attack but takes longer. High slashes are slowest with the
longest reach; low attacks are fastest with slightly shorter reach.

### 7.3 Ranks, titles and land

| Order | Military rank (governor grants) | Title of nobility |
|---:|---|---|
| 1 | Ensign (of privateers) | Baron |
| 2 | Captain (of privateers) | Count |
| 3 | Major (colonial militia) | Marquis |
| 4 | Colonel (colonial militia) | Duke |
| 5 | Admiral (of privateers) | |

### 7.4 Status words

| Scale | Values (worst → best) |
|---|---|
| Crew mood | Angry! · Unhappy · Pleased · Happy! |
| Battle morale | Panic · Shaken · Angry · Firm · Strong · Wild! · Wild!! |
| Reputation | Cowardly · Promising · Well Known · Famous · Notorious · Infamous! |
| Health | Poor · Fair · Good · Fine |
| Nation's attitude | Hostile · Wary · (friendly) |
| Town economy | Struggling · Surviving · Prospering · Wealthy |
| Wind | Light · Medium · Strong |

### 7.5 Retirement

The epilogue describes your wealth (from "penniless pauper" to "an extremely wealthy man"), your
standing in the community, your reputation as a captain ("cautious and cowardly" … "brave, bold and
fearless"), wounds, relatives rescued, your bride ("shrewish and pestersome", "friendly and attractive",
"lovely and cheerful", "exciting and beautiful", or none), your age, and your mood ("sad and bitter" …
"happy and fun-loving"). Then it names your new station in life, best first:

King's Advisor · Governor · Lt. Governor · Fleet Admiral · Rich Banker · Plantation Owner · Wealthy
Merchant · General · Sugar Planter · Merchant Captain · Councilmember · Colonel · Shop Owner · Major ·
Tavernkeeper · Sailing Master · Sergeant · Bartender · Sailor · Farm Hand · Rogue · Scoundrel · Pauper ·
Beggar

You can then enter your exploits in the **Pirate Hall of Fame** on the save disk.

**How the score is built.** Neither the manual nor this repo's teardown gives the formula for the
IBM version, and the published figures come from other versions whose scales differ.

- **1987 C64 version** (the same design as this IBM release): C64-Wiki says the score counts your
  fortune, titles, land, your wife's status, age, relatives found, the crew's wealth and the number of
  personal defeats. **King's Advisor comes at just under 200 "Pirate Points"**, and the small-crew trick
  (§9.2) can push a career past 300. **[Reported — C64]**
- **NES port** (1991): the most detailed breakdown, from MI64's NES FAQ, is below. On the NES the scale
  tops out at 100, and Moonjay's NES guide agrees that King's Advisor needs a full 100. Because the C64
  scale is about twice as large, read the table for *what matters and roughly how much*, not as IBM
  figures. **[Reported — NES version]**

| Factor | NES points (MI64) |
|---|---|
| Personal gold | the biggest factor; about 265,000 gold alone would reach 100 |
| Land | about 3–4 points per 1,000 acres |
| Titles — **each nation's title counts separately** | Ensign 1, Captain 3, Major 5, Colonel 7, Admiral 8, Baron 11, Count 12, Marquis 15, Duke 16 (Letter of Marque 0) |
| Wife | none 0, then 3 / 7 / 11 / 15 from the least to the most attractive match |
| Relatives rescued | 0 / 3 / 7 / 11 / 15 for 0–4 |
| Reputation | Cowardly 0 up to Infamous about 11–15 |
| Wounds (the only penalty) | −3, −7, −11, −15, −18, −22, −26, −30, −33 for 1–9 wounds |

In the same FAQ, **health** depends on age and wounds. The age bands are Fine 25–27, Good 28–30, Fair 31–33
and Poor from 34. Wounds push you down the scale: 3 wounds give Good and 6 give Fair, and at 9 your career
ends. In Poor health, dividing the plunder retires you for good. Age and Poor health cost nothing in
the score; only wounds do. All of this is **[Reported — NES version]**. The IBM manual confirms only that
age and wounds wear health down and that you should retire before it is Poor.

TV Tropes' "perfect score is 126 points" refers to the 2004 remake (it mentions the remake's
grandfather and lost-city quests). It does not apply here.

**No named villain in this version.** The relatives are simply held by "evil Spaniards" (MobyGames);
C64-Wiki describes unnamed "notorious Spanish men" who know where each relative is held. The 1987
manual names no arch-enemy. The Marquis de Montalbán belongs to the 2004 remake. The name
does occur in this game's data: MONTALBAN is the first of 24 Spanish surnames on the game disk.
What the game uses that list for was not traced.

### 7.6 Named rivals

The game can put these captains on the horizon, flagged as `(PIRATE)` or `(HUNTER)`: Pegleg, One-Eye,
El Dragon, Rivero, Mansfield, Vasseur, Robert Baal, Le Grand.

### 7.7 Trade goods

Gold (weightless), food, goods (European manufactures), the era's export crop — **hides** (Spanish
ranches, mainly the early eras), **tobacco** or **sugar** — and cannon. Merchants almost never have
ships or cannon for sale, but they buy them and repair yours.

---

## 8. Tips & strategy

- **Read the convoy tables.** One intercepted treasure galleon or a sacked town holding the Silver Train
  is worth a season of merchant-hunting.
- **Small fast flagship, few mouths.** A sloop is the classic early raider; the fleet sails at the speed
  of its slowest ship, and a small crew is easier to keep happy.
- **Board, don't sink.** A sunk ship's cargo is gone. Shake their morale with a broadside or two, then
  grapple.
- **Use the weather gauge.** The ship upwind can attack at will; a small ship upwind can cross a big
  ship's bow or stern and fire with impunity. The manual's Captain Sydney raked a galleon from astern
  with a pinnace and then boarded.
- **Fortified harbours are for marching, not sailing.** Forts fire on ships; land up the coast and march.
- **Ambush on land.** Hide a group of musketeers at the edge of woods or a town (invisible to the enemy),
  show another group in the open to lure the defenders, and shoot them down as they cross marsh or open
  ground. Cavalry is deadly in the open but hindered in woods. Your men only fire when standing still.
- **Lead the duel well and the battle follows.** Hits on the enemy leader swing morale; morale beats
  numbers.
- **Watch food, not just gold.** Running out of food starts desertions.
- **Sell everything before you divide**, except the flagship — the crew takes its share of ships and
  cargo otherwise.
- **Keep one or two nations friendly** so you have somewhere to trade if peace breaks out (manual's
  advice for French buccaneers).
- **Visit governors often** to keep up with wars and alliances, and take amnesties when offered.
- **Common mistakes:** dividing the plunder on your first port visit; sailing into a four-fort harbour;
  dragging slow prizes around; letting the crew stay angry; ignoring health and retiring too late.

---

## 9. Cheats & exploits (no trainer needed)

### 9.1 Built-in cheat codes, debug modes and launch switches

**No built-in cheat codes are known for the 1987 IBM version.** Searches of cheat databases found
nothing for this release; the widely circulated "Pirates!" cheats (the 19 September pirate-speak date
trick, special captain names, Sid Meier in the tavern) belong to the 2004 remake. This repo's teardown of
`DISKP` also found no debug menu in the program's text table.

| Item | How | Effect | Tag |
|---|---|---|---|
| **F10 quit** | Press F10 at any time | The `PIR.EXE` loader restores the interrupt table and returns to DOS — a convenience the original booter lacked | **[Verified]** — this repo's full decode of `PIR.EXE` |
| **No copy-protection question** | — | This DOS conversion goes straight into the game; the manual-lookup question is absent from the program's text table, and the disk check cannot fire because the loader serves every sector from a file | **[Verified]** — this repo's RE |
| **Copy protection answer key** (other builds) | If a build does ask "when did the Treasure Fleet/Silver Train arrive in…", answer from §5.6. A wrong answer gives "a rather unpromising start" (one fan source says 8 men and no cannon instead of 40 men and 8 cannon) | Normal start | **[Verified]** that the question exists in the manual; the starting-crew detail is **[Reported]** (TV Tropes, version mixed) |

### 9.2 Gameplay exploits and bugs

| Trick | How it works | Tag |
|---|---|---|
| **Trial retirement** | Divide the plunder, choose to retire, read your epilogue and station in life, then answer *Return to the pirate life?* to carry on (health permitting). A free progress check. | **[Verified]** — manual ("make a few trial retirements") and the game's own text ("Remain in retirement? / Return to the pirate life?") |
| **Sell first, divide second** | The crew takes a share of ships, cargo and cannon as well as gold, and you keep only your flagship — so sell everything else first and the crew's share comes out of cash. | **[Verified]** — manual's own advice |
| **Small crew at the division** | Your share is fixed by difficulty and ignores crew size, but each crewman's share drives your reputation. Fewer men at the division = bigger shares = better reputation. The C64 community wiki reports players deliberately losing men before dividing to boost their score; the manual explicitly says the fixed share exists to discourage this. | Mechanism **[Verified]** (manual); the "massacre" tactic **[Reported]** (C64-Wiki.de, C64 version) |
| **Last-man surrender** | Reduce the enemy to one man and then hit the leader: he surrenders regardless of morale. Likewise a panicked leader surrenders when hit. | **[Verified]** — manual, fencing chapter |
| **Land-battle ambush** | Enemy troops cannot see your men in woods or towns; lure them across marsh or open ground into hidden musketeers. A decoy group can even draw the garrison out while another storms the fort. | **[Verified]** — manual rules plus Captain Sydney's worked example |
| **Sneak in instead of fighting the fort** | *Sneak into Town* avoids fort fire entirely and is the best way to reach a governor for an amnesty or to trade in a hostile port — at the risk of being recognised if your reputation is high. | **[Verified]** — manual |
| **Shoal escapes** | Pinnaces and sloops cross shoals without risk; other ships may lose their bottom. Use reefs as a shortcut or refuge when sailing small. | **[Verified]** — manual (whether pursuers follow you in is not documented) |
| **Climb the difficulty ladder** | The game offers to advance you to the next difficulty level between voyages (the text table contains "Advance to … level"). Start at Apprentice for the expert officers, then move up for the bigger share. | **[Verified]** — DISKP string table plus C64-Wiki and an NES FAQ reporting the same option |
| **Gold ceiling** | The party's gold is an unsigned 16-bit counter that **saturates at 65,535** — gold taken beyond that is lost. Divide or spend before you reach it. | **[Verified]** — this repo's disassembly of the add-gold routine (static analysis, not live-tested) |
| **Weapon reading** | Shirt colour tells you the enemy's weapon (EGA: yellow cutlass, blue longsword, green rapier), so you can choose reach or damage to suit. | **[Verified]** — IBM Captain's Broadsheet |

No duplication bugs, infinite-money loops or sequence breaks are documented for this version.

### 9.3 Save and file tricks

- **Saving works only in a town** (Check Information → Save Game), in four slots on the save disk. Save
  before every town assault or big duel; if it goes wrong, load the save. **[Verified]** — Captain's
  Broadsheet and the game's menu text.
- **Back up the save disk.** In this DOS conversion the save disk is the ordinary file `DISKS` (an
  18,432-byte image). Copy it to keep a whole set of saves or a Hall of Fame. If the game reports
  *Not an Initialized Save Disk*, initialise it from the save menu. **[Verified]** — this repo's RE of
  `PIR.EXE` (it opens `DISKS` read/write).
- **DOSBox speed.** The action sequences (fencing, sea battles) run in real time; the IBM broadsheet's
  troubleshooting tells owners of fast machines to switch off "turbo". If fencing is too fast under
  DOSBox, lower the emulated CPU speed with **Ctrl+F11** (Ctrl+F12 raises it). **[Reported]** — inference
  from the manual's note; no source measures the effect.
- **Difficulty.** Apprentice makes navigation easier (longitude estimates) and its officers better, at
  the cost of your share (§4.1).

For direct memory/save editing, see the [Pirates! trainer](../PiratesTrainer/README.md).

---

## 10. Sources

**Confidence legend.** **[Verified]** = confirmed by two independent sources or by this repo's own
reverse engineering of the game files. **[Reported]** = one source only. Facts outside §9 are from the
manual or the game data unless the text says otherwise.

**This repository**

- `PiratesTrainer/docs/Pirates-ReverseEngineering.md` — the loader, F10, the calendar, gold, the era and
  convoy tables, and the copy-protection analysis.
- `PiratesTrainer/src/PiratesTrainer/Game/CityBook.cs` and `FleetSchedule.cs` — settlement and convoy
  tables decoded from `DISK1` (used for §5.6 and §6).
- `PiratesTrainer/src/PiratesTrainer/Game/GameFacts.cs` and the `DISKP`/`DISK1`/`DISK2` string tables —
  ranks, titles, retirement stations, status words, rivals, roles.
- `PiratesTrainer/docs/Pirates-StrategyGuide.md` — the earlier guide; cross-checked, see the correction
  notes below.

**Manuals**

- *Sid Meier's Pirates!* manual and IBM *Captain's Broadsheet* (full text):
  <https://archive.org/stream/pirates_201907/Pirates_djvu.txt>
- Manual scan (second edition, October 1987): <https://www.mocagh.org/miscgame/pirates-manual.pdf>

**Web**

- C64-Wiki (German), *Pirates!*: <https://www.c64-wiki.de/wiki/Pirates!> and
  <https://www.c64-wiki.com/wiki/Pirates> (C64 version)
- TV Tropes, *Pirates!*: <https://tvtropes.org/pmwiki/pmwiki.php/VideoGame/Pirates> (mixes versions)
- MobyGames trivia: <https://www.mobygames.com/game/214/sid-meiers-pirates/trivia/>
- Cheatbook entries (2004 game and undated hints): <https://www.cheatbook.de/files/sidmeierspirates.htm>,
  <https://www.cheatbook.de/files/pirates.htm>
- MI64, NES-version FAQ/strategy guide (used to corroborate the difficulty-advance option, and for the
  NES scoring and health tables in §7.5):
  gopher://gopher.endangeredsoft.org/0/gamefaqs-archive/c64/pirates/FAQ_Strategy-Guide-by--mi64.txt
- Moonjay, *A Pirates! guide* v1.02 (NES, 2003–05; retirement score range and job ladder):
  <https://gamefaqs.gamespot.com/nes/587513-pirates/faqs/22512>
- MobyGames, *Sid Meier's Pirates!* ("evil Spaniards" hold your relatives — search snippet):
  <https://www.mobygames.com/game/sid-meiers-pirates>

**Corrections to earlier material in this repo**

- The rank ladder does not stop at Marquis: the game's text table and the manual both go up to
  **Duke**.
- The 1620 Silver Train's last stop is **Puerto Bello, early September** in both the game data and the
  printed 1987 manual. The "Aug early" in the game folder's `Pirates!_Copy Protection Dates.txt` is a
  transcription error in that file, not a disagreement with the manual.
- The earlier guide lists **Barbados** as a final Silver Train stop in 1640, 1660 and 1680. That entry
  comes from the last byte of the route row and is not in the manual; a mule train cannot reach
  Barbados, so it has been left out here.
- There is no "ask for a promotion" action: governors grant rank for deeds, and you cannot revisit the
  same governor straight away.
