# Fountain of Dreams — Clue Book & Strategy Guide

*Electronic Arts (designed by David Albert and Robert "Banjo Bob" Hardy) / Electronic Arts, 1990 · Covers: the IBM PC DOS release (`FOD.EXE` + `KEH.EXE`, EGA/VGA/MCGA/Tandy) running under DOSBox / DOSBox-X*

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

**Premise.** Nuclear strikes on Georgia shook the Florida peninsula loose from the mainland. Florida
is now an island, walled off from the coast five miles away. Neutron and chemical weapons emptied
central Florida, and Miami took a second salvo of its own. Fifty years after "The Change", the
island's communities are walled city-states. Mutation is held in check only by a scarce reagent
called **Dream Water**, and that supply is drying up while mutated animals push into settled land.
Legend says a Fountain of Youth lies somewhere on the island, and its water could cure mutation
for good.

**Factions** (from the manual's background chapter):

| Faction | What they are |
|---|---|
| **Miami Police (MPD)** | The only force for order in Miami. Co-chiefs Tockett and Crubbs (a *Miami Vice* joke) hire mercenaries. |
| **The DeSoto family** | Rum bootleggers in a fortified compound, ruled by patriarch Irwin DeSoto. Rumour says the family brew contains Water of Dreams. |
| **The Obeah Orders ("OhOhs")** | A Caribbean voodoo cult that heals freely but trades in "magic" concoctions. Leader: TomTom. |
| **The Bahia Mafia** | Old-fashioned thugs who run guns and fence stolen goods. |
| **The Beachcombers** | A scavenging rabble in north-east Miami, hated by the OhOhs. |
| **The Killer Clowns** | Freebooters trained in the martial art "Slap-Fu", led by founder Kermit Eli and his family. Their base is the Killer Klown Kollege. |
| **The mutants of the Glades** | Animals mutated to human intelligence, living deep in the Everglades marsh. |

**Win condition.** Find the Fountain and stop the Dream Water crisis. In practice that means
settling the Miami factions, destroying the Killer Clowns' leadership, rescuing Granny Astor and
brokering peace with the Glades mutants. The final battle is against **Kiwi Eli** and the
remaining Clowns at the Fountain itself.

**What kind of game it is.** EA's unofficial follow-up to *Wasteland* (1988), with the same
top-down exploration, numbered-option encounters and round-based party combat. Reviewers
disagree on whether it reuses a modified *Wasteland* engine or is a new engine built to imitate
it (Hardcore Gaming 101 says new). The game world is much smaller than *Wasteland*'s: one
overland map of about 20×20 squares holding Miami, your starting compound, the Everglades and
the Kollege, all enclosed by a wall the game calls Mickey's Wall. CRPG Addict finished the game
in about 15 hours and rated its difficulty 4 out of 5.

**Version notes.**
- The PC release ships two programs. `FOD.EXE` is the launcher and party-creation program, and it
  starts the main engine `KEH.EXE`. Game data lives in files named `DMAP`/`FMAP`/`KMAP` (the
  DeSoto compound, Florida/Miami and the Kollege, judging by the names inside them), matching
  `*SCR`/`*PICT`/`*ANI` files, `GLOBALS` (the item table), `WEAPONS`, `SERVICES`, `ARCHTYPE`
  (profession templates) and the save files `DISK1`–`DISK4`.
- System needs: 512 KB RAM; EGA, VGA, MCGA or Tandy 16-colour graphics. There is no mouse
  support and no sound-card support: the only sound is a PC-speaker beep when combat starts
  (QuestBusters; CRPG Addict).
- The game was never re-released digitally. GOG lists it only as a "Dreamlist" request.

**Running it today.**
- Mount the game folder in DOSBox and run `FOD.EXE`. It runs `KEH.EXE` for you.
- The game is turn-based, so emulator speed only affects how fast text scrolls. In combat, `,`
  speeds up the message scroll and `.` slows it down.
- **Copy protection:** none is described in the manual, the QuestBusters write-up or CRPG Addict's
  playthrough, and neither program contains a manual-lookup prompt among its text strings.
- **Back up the folder before your first session** (see §9.3). The game keeps one saved game,
  writes to its own files as you play, and offers no "new game" option once a party exists.

---

## 2. Getting started

### 2.1 Creating the party

Run `FOD.EXE` and press a key at the title screen. The **Character Creation Option** screen offers
`A)dd member`, `E)dit member`, `R)emove member` and `P)lay the game`.

1. **A**, then choose a profession: `1` Survivalist, `2` Vigilante, `3` Medic, `4` Hood,
   `5` Mechanic.
2. The creation screen shows the profession's skills, base attributes, bonus points and a random
   CON. **Press the profession's number again to re-roll CON**, as often as you like (see §9.2).
3. Spend **all** bonus points. Unspent points are lost, and no attribute may exceed 20 at
   creation. Use ↑/↓ to choose an attribute, → to raise it and ← to lower it.
4. Type a name over the default "Ojnab Bob" ("Banjo" spelled backwards). Letters only: no
   digits, hyphens or apostrophes.
5. Highlight SEX and toggle it with ←/→. Sex has no effect on attributes.
6. **Esc** returns to the option screen. Repeat for up to three characters, then press **P**.

You can create or edit characters **only before play begins**. CRPG Addict found no way back to
the creation screen afterwards short of reinstalling, which is why §9.3's backup matters.

### 2.2 The five professions

Base attributes come from the game's `ARCHTYPE` profession file (order ST/IQ/DX/WP/AP/CH/LK).
Bonus points and CON ranges agree between that file and the manual. Starting skills are taken
from the manual.

| # | Profession | Base attributes (ST IQ DX WP AP CH LK) | Bonus pts | CON range | Starting skills (Active / Passive) |
|---|---|---|---|---|---|
| 1 | **Survivalist** | 11 16 11 11 16 11 11 | 21 | 20–25 | Pharmacy, Mechanic / Stealth, Handgun, Gunsmith |
| 2 | **Vigilante** | 11 16 11 11 11 11 11 | 28 | 20–25 | — / Demolitions, Hand to Hand (Brawling), Handgun, Gunsmith |
| 3 | **Medic** | 11 16 11 11 17 11 11 | 20 | 15–20 | Medic (level 2) / Perception, Blades |
| 4 | **Hood** | 11 16 11 11 17 11 11 | 20 | 15–25 | Lockpick (level 2) / Stealth, Handgun |
| 5 | **Mechanic** | 11 16 11 11 16 11 11 | 21 | 15–25 | Bomb/Alarm Disarm, Mechanic / Demolitions, Hand to Hand |

All other starting skills are level 1. The manual prints the Hood's base Aptitude as 16, but the
`ARCHTYPE` file gives 17. Totals come out nearly equal: 108 points for every profession except
the Vigilante, who has 110 but needs five of them just to bring Aptitude up to 16.

`ARCHTYPE` also holds two profession records you cannot pick, **Yuppie** and **Clown**. The game
uses them for NPCs.

### 2.3 Recommended builds

The only published strategy, the QuestBusters guild solution, recommends:

- **Party:** Medic + Vigilante + Survivalist. The Admiral, Enrique Ochoa, joins early and picks
  locks, so you can skip the Hood.
- **Attributes:** every character at **16 or more in DX, IQ and AP**. One character needs **CH
  16** for recruiting. Keep **ST at 16 or less** at creation, because you can raise it later.
  Raise WP and LK to 16 gradually as you level. **DX 23** is singled out as a big edge against
  the Clowns.
- **Skills the solution needs at some point:** Stealth, Pharmacy, Hand to Hand, Lockpick,
  Bomb/Alarm Disarm, Demolitions, Gunsmith, Medic, Handgun, Blades and Perception.

Practical notes from CRPG Addict's two parties (Hood/Mechanic/Medic, then
Vigilante/Survivalist/Medic):
- **Bomb/Alarm Disarm** matters late. The Kollege has bomb-trapped chests that his second party
  could not open. Only the Mechanic starts with the skill, so if you follow the QuestBusters
  party, plan to learn it (skill books, §4.4) or accept missing those chests.
- **Lockpick** never rose past 3 for him, and some Kollege locks defeated it. Strength can
  sometimes substitute: attributes can be "used" on doors just like skills.
- XP goes to whoever lands the killing blow, so one character tends to out-level the others.

### 2.4 The first hour

- You start in a **compound north-west of Miami**. Junior and Ignatz Krebs are there and can be
  recruited. A doctor, **DeMedici**, offers free healing and cures mutation.
- **Read §5.1 before using DeMedici's services or leaving anyone behind.** Using them sets up a
  Killer Clown massacre of the compound.
- Head for Miami and the **police station**. Ask about Miami twice and agree to help; the police
  hand over a rifle and explosives.
- Starting gear is modest (CRPG Addict: machetes, leather vests and .22 pistols). Ammunition is
  scarce in shops, so melee weak animals and save bullets for people.

---

## 3. Controls

All commands are single keystrokes. When a menu shows options, press the option's first letter,
or a number for numbered items and topics. Party members are addressed with **F1–F5** in roster
order.

### 3.1 Exploring

| Key | Action |
|---|---|
| Arrow keys / keypad | Move the party (overland, in towns, swimming, climbing) |
| **A** | Character Roster screen: everyone's condition, AC, weapon and ammo |
| **F1–F5** | Open that character's screen |
| **E** | Force an encounter with a visible NPC or monster that isn't already engaging you |
| **Esc** | Dismiss text. **Hold Esc** to make time pass quickly (useful for natural healing) |
| **Q** | Quit/Save menu (below) |

### 3.2 Quit / save menu (Q)

| Key | Action |
|---|---|
| **1** | Quit to DOS **without** saving (you resume from the last save point) |
| **3** | Save and quit to DOS |
| **5** | Save and keep playing ("Just save!") |
| **N** | Nevermind |

### 3.3 Character screen (F1–F5)

| Key | Action |
|---|---|
| First letter of an attribute (S I D W A C L) | Use that attribute, then pick a direction with an arrow key or Space for your own square |
| ↑ / ↓ | Scroll a long inventory |
| ← / → | Switch between the inventory and the Active Skills & Mutations list |
| *number* | Select an item, or use an active skill or mutation (then a direction, Space, or F1–F5 to target a party member) |
| **V** | View the character's affliction |

With an item selected:

| Key | Action |
|---|---|
| **U** | Use the item (arrow key, Space, or a crosshair moved with the cursor keys and confirmed with Return) |
| **T** | Trade the item to another party member (F1–F5) |
| **I** | Ingest it (food and drink only; the item is consumed) |
| **E** | Equip or unequip a weapon or armour |
| **L** | Load or unjam a weapon |
| **D** | Discard. The item is gone for good |
| **Esc** | Cancel |

### 3.4 Roster screen (A)

| Key | Action |
|---|---|
| **R** | Reorder: press F-keys in the order you want the party arranged |
| **B** | Banish a member permanently. You cannot banish your last member |
| **L** | Leave the screen |

### 3.5 Encounters

| Key | Action |
|---|---|
| **H** | Hire: ask the NPC to join |
| **A** | Attack: start combat |
| **U** | Use an item (pick the character with F1–F5, then the item number) |
| **L** | Leave |
| *number* | Pick a conversation topic |

### 3.6 Combat

Every party member's orders are queued first, then the whole round plays out.

| Key | Action |
|---|---|
| **A** | Attack; choose the target group by number |
| **S / B / F** | Automatic weapons only: Single shot, Burst, Full auto (Full auto empties the clip) |
| **E** | Evade: harder to hit this round. Also the order for someone out of range |
| **R** | Run (key by the manual's first-letter rule): **G**et closer or **F**lee (with a direction). Any member's Run cancels everyone else's orders |
| **L** | Load or unjam. Loading a part-full weapon throws away the rounds still in it |
| **W** | Switch weapons. The member cannot attack until next round |
| **U** | Use an item, skill or mutation (e.g. Shriek, Stun, Medic) |
| **D / T** | Drop or trade an item. A dropped item ceases to exist |
| **Y / N** | Execute all queued orders / cancel all |
| **Esc** | Cancel one member's order |
| **, / .** | Faster / slower message scrolling |

---

## 4. How the game works

### 4.1 Attributes

| Attr | Name | What the manual says it does |
|---|---|---|
| ST | Strength | Damage with hand-held weapons other than firearms. Also used directly on doors and obstacles |
| IQ | Intelligence | Raises a skill ceiling: each point above 15 allows one extra skill level (which skill group is disputed, below) |
| DX | Dexterity | Harder to hit, more likely to act first, better aim with missile weapons |
| WP | Will Power | Lets a character keep fighting after being knocked unconscious |
| AP | **Aptitude** | "Mental flexibility". Raises the other skill group's ceiling, one level per point above 15 |
| CH | Charisma | Strangers react better; better odds of recruiting NPCs |
| LK | Luck | General fortune: hitting, and not being hit |

**The skill ceiling rule.** A skill's maximum level is roughly *(attribute − 15)*. The manual
contradicts itself about which attribute governs which group. Its attribute chapter says AP
caps Active skills and IQ caps Passive ones. Its skills chapter says the reverse. CRPG Addict
read it the first way (Aptitude 22 allowing 7 active-skill levels). Either way the practical
advice is the same: get both IQ and AP well above 15.

**Level-ups** give CON/MaxCON and **2 attribute points**, which you must spend on the spot.
Experience is never displayed. CRPG Addict found levels came quickly up to about 5 or 6 and
nearly stalled after about 8. The character sheet calls the level "Rank". The game refuses to
raise an attribute past its ceiling ("You have attained the highest level for that attribute").
Reverse engineering of `KEH.EXE` (`0x7C5E`–`0x7C6D`) and `ARCHTYPE` (`+0x2C`) confirms that ceiling
is **35** for all attributes.

### 4.2 Health: CON, condition and afflictions

- **CON** is current hit points and **MaxCON** is the unwounded maximum. Damage that takes CON
  below zero knocks a character **Unconscious (UNC)**, which wears off by itself.
- Worse states are **Serious (SER) → Critical (CRT) → Comatose (COM) → Dead (DED)**. From SER
  onward the character needs medical help or gets steadily worse.
- **Afflicted** characters are poisoned, envenomed, rabid, irradiated or mutated. Their CON
  drains steadily until they are cured. An afflicted character's name is highlighted, and
  **F-key → V** shows the affliction.
- Natural healing happens over time; CRPG Addict saw HP come back while walking. Holding **Esc**
  speeds the clock up. Afflicted characters and anyone at SER or worse **do not heal naturally**.
- **Medic** (skill) dresses wounds and revives the unconscious but does not cure afflictions.
  **Pharmacy** treats poison and venom and identifies drugs. **Doctor** cures rabies and
  radiation sickness. Doctors in town sell cures (§7.6).

### 4.3 Mutation

- Most mutations come from **mutagens** in the bites and stings of mutated animals. The game
  announces "*Name* has been exposed to mutagens!" and later "*Name* has become …". Every
  mutation brings a physical impairment that lowers an attribute (a facial mutation lowers CH,
  a limb mutation lowers DX).
- Mutations do **not** improve with use. Repeated exposure can raise an existing mutation or add
  a new one.
- A mutated character's healing is impaired ("mutations are acting up again").
- **Holding mutation off:** drinking DeSoto rum, or Healing Water, gives
  **two days without mutation trouble**. Rum adds "pink elephants" and random drunken staggering
  ("Hic!").
- **Cures:** Dr DeMedici's "Cure Mutation" costs nothing (§7.6). Stay away from mutant beasts
  and irradiating enemies if you can.

| Mutation | Type | Effect (manual) |
|---|---|---|
| Chameleon | Active | Limited shape-change of body parts (even fingerprints) |
| Corruption | Active | Makes devices break. *Reportedly commented out of the shipped game* |
| Paralytic Touch | Active | A touch in combat paralyses an enemy for a few rounds |
| Stun / Shriek | Active | A shriek stuns hostile creatures: Stun hits one group, Shriek several |
| Camouflage | Passive | Blends into the background, so you are much harder to hit |

### 4.4 Skills and how they grow

There are 20 skills: 8 Active, which you invoke, and 12 Passive, which kick in automatically.

| Active | Use | Passive | Use |
|---|---|---|---|
| Medic | Dress wounds, revive the unconscious | Gunsmith | Repair guns; **unjam** them |
| Lockpick | Open doors, drawers and lids | Perception | Spot hidden drawers and secret doors |
| Climb | Climb any surface | Stealth | Move silently and unseen |
| Pharmacy | Identify drugs; treat poison and venom | Language | Understand foreign tongues and dialects |
| Bomb/Alarm Disarm | Defuse explosives and alarms | Demolitions | Use and identify explosives |
| Mechanic | Repair or sabotage machinery (needs tools) | Hand to Hand | Unarmed fighting, scaled by ST and DX |
| Electronics | Maintain electronics (needs tools) | Blades | Knives, machetes and so on |
| Doctor | Cure rabies and radiation sickness | Handgun | All pistols |
| | | Single Fire Rifle | Old-style rifles |
| | | Automatic Weapon | SMGs and assault rifles |
| | | Swim | Swim where you choose |
| | | Evasion | Dodge attacks |

- **Skills rise through successful use**, up to the attribute ceiling. CRPG Addict saw Gunsmith
  climb from unjamming rifles and Evasion appear and climb from being swung at in big fights.
- **New skills** come from **skill books** (Hardcore Gaming 101 points to the DeSoto compound)
  or from **paid training**. Dr Marino teaches Doctor and Doc Brewhoe teaches Medic and "Folk
  Medicine" (§7.6). Training can answer "not available to you at this time", and CRPG Addict
  never found out why.
- No profession starts with Automatic Weapon, but anyone can fire automatic guns.

### 4.5 Combat

- Encounters start at range. Firearms reach short/medium/long range, and anyone out of range
  can only Evade or **Get closer**.
- **Burst and Full auto can hit targets you didn't select**, including bystanders. Killing
  innocent bystanders **costs** experience ("…loses N experience points for killing innocent
  bystanders").
- **Jams.** Guns jam often. Unjamming is a Gunsmith check, and a failure can **destroy** the
  weapon ("…trashes … while trying to fix it").
- Some weapons simply do nothing against some foes ("…'s weapon is useless against …").
- **Armour** gives AC and absorbs some damage each hit. A helmet, a vest and a body suit can all
  be worn together, and their AC and absorption add up.
- **Explosives** hit every member of a group. They are the dependable answer to Clown mobs and
  the final battle.
- The **killing blow earns the XP**.
- Stu, a CRPG Addict commenter, reports that **enemies scale with the party**, so even a single
  snake can drag on as you level.

### 4.6 Time, money and saving

- A clock and calendar run constantly (hours, minutes, day). Several NPCs are only home at
  certain hours, and the Bahia gun shipment arrives at a fixed time (§5.3).
- **Money** is one shared pool for the whole party (the "Cash:" line), held as a uint32 at
  `DS:0xBEF8` in `KEH.EXE` and clamped to 0..999,999 (`$999,999`) by the game's stat routine
  at `0x94C2`/`0x9665`. Shops greet the buyer by name but display, check, and spend this shared
  pool. Per-character record `+0x14` is **not** a balance — it is the "Joined with" purse an NPC
  brings (characters made in `FOD.EXE` start with 0). When an NPC is recruited, the engine adds
  this purse to the party pool and never reads `+0x14` again. Ammunition is scarce in shops; MPD
  badges sell at the General Store for $99,999.
- **The world is persistent.** Taken items stay taken and dead people stay dead. Leaving a
  location asks "Enter New Location?", and answering **Y** writes the changes to disk and
  makes that moment your new saved game. **Q → 5** saves on demand. The saved game
  (`DISK1`..`DISK4`) is a verbatim image of a single **`0xEC0`-byte save slab** at `DS:0xBEEA`:
  save sequence counter (`0xBEEA`), party cash pool (`0xBEF8`), party count (`0xBF1B`), marching
  order (`0xBF1C`), the five 332-byte roster slots (`0xBF24`), and per-person flags (`0xC5A0`).
  There is **one** active save, and it loads automatically when you start the game.

### 4.7 Recruiting and storing characters

- The party holds up to **5** members in a five-slot roster at `DS:0xBF24` (the up-to-3 characters
  you created in `FOD.EXE` plus recruited NPCs). Slots are 332 bytes each and are **not packed**:
  a slot is free when its name byte is `0x00`, and storing a member frees their slot in place while
  new recruits take the first free slot. Each member has a person ID at `+0x49` (created characters
  receive `0xFA` + slot index; NPCs bring a fixed ID) that indexes the 256 per-person flags at
  `DS:0xC5A0` (bit 0 = in party, bit 1 = dead).
- Use **H**ire in an encounter. An NPC who refuses may change their mind later, especially once
  you carry or have done something they want.
- More NPCs want to join than there are slots, so the game provides **storage** spots: "1.
  Retrieve a member / 2. Store a member". In order of appearance:
  - the **starting compound**, which is risky (§5.1);
  - the **police station**, after the first police job;
  - the **DeSoto Guard House**, if you are nice to Irwin DeSoto;
  - the **OhOh temple**, after Big Daddy's tests.
- The manual warns that one storage spot has a time limit ("well, you'll find out"). That is the
  compound: anyone stored there dies when the Clowns destroy it.

---

## 5. Walkthrough

> Full spoilers from here. This follows the QuestBusters guild solution (*Quest for Clues IV*,
> c. 1991), cross-checked against CRPG Addict's 2014 playthrough. Passwords and combinations were
> checked against the game's own text files where they could be found there (marked ✔).
> Expect to reload. The obstacle courses are trial and error, and CRPG Addict save-scummed
> them (§9.3).

### 5.1 Home: the starting compound

- Junior and **Ignatz Krebs** are here. QuestBusters recruits both later on and parks Junior at
  the police station.
- **Dr DeMedici** heals and cures mutation free of charge. **Warning:** two independent player
  reports say that once you have used his services (or, per one, even talked to him), the
  compound is destroyed by Killer Clowns after you leave. Everyone there dies, **including
  anyone you stored**. The raid is probably meant to happen eventually (CRPG Addict lost the
  compound too). The practical rule: store nobody here, and get healed before you set out.
- After the first police job, use the **police station** for storage instead.

### 5.2 Miami: lay of the land

Miami is three north–south streets lined with shops, private houses, the police station and
faction compounds. Useful places named in the game's data and the solutions:

- **Police station.** Quest-giver; later a storage point and NPC drop-off.
- **General Store.** Really a bar at the south end of town, with a small shop inside. Its
  **south-east door** is the night entrance (§5.3).
- **Bahia Mafia HQ.** East of the police station.
- **The Admiral's house** (Almirante **Enrique Ochoa**). North of the General Store.
- **Guns 'n Clutter.** The gun shop, run by **Diz Astor**. His wife **B.L. Astor** and the
  elderly **Gramps** live nearby.
- **Doc Brewhoe's** (Felix Brewhoe). Healer, trainer and seller of Voodoo Cologne (§7.6).
- **The Clothing Store** (armour) and **Corotos y Cosas**.
- **The OhOh temple.** TomTom Mahut, Big Daddy and Madame Lupe Garoo.
- **The DeSoto compound.** A separate walled area with its own sub-maps.

### 5.3 Police job 1: the Bahia rifle shipment

1. At the police station, ask about **Miami** twice and agree to help. You get a rifle and
   explosives.
2. **After 4 a.m.**, go to the General Store, **Lockpick the south-east door** and tell the
   clerk that **Diz** sent you. You hear about a Bahia gun shipment. (Diz is the gun-shop
   owner.)
3. Visit **Bahia Mafia HQ** east of the police station and accept their job.
4. Visit **the Admiral** north of the General Store and agree to trick the Bahia. You get
   **$2,000 and a better rifle** (the game's item list includes "Ochoa's Rifle"). Recruit him:
   he is a skilled lockpick. CRPG Addict reached the same $2,000 deal by giving the rifle to
   the Mafia, after which Ochoa joined. (QuestBusters writes "the Admiral or Ochoa" as if they
   were two people. The game's character list has only Enrique Ochoa, whom CRPG Addict calls
   *Almirante*, that is Admiral, Ochoa.)
5. Explore until **midnight at the end of Monday**, when the shipment reaches Bahia HQ.
   QuestBusters says "midnight, Monday"; CRPG Addict says "Tuesday at midnight". Then hand
   the Mafia's guns to the police. Reward: **MPD badges**, and the police station opens for
   storage.
   - **Don't clear out the Bahia hideout before the shipment arrives.** CRPG Addict reports that
     doing so fails the job. Turning on the Mafia later also sets off a big fight.

**OhOh temple, first visit.** The crates south of the entrance hold gear. More lies further
south behind a major battle.

### 5.4 The DeSoto compound (police jobs 2 and 3)

The police want the DeSoto rum operation shut down and then the source of its "secret
ingredient" found. Papers inside talk of **"Agua del Cielo"** ✔.

1. **Gate password: `DESOTO`.** Open every desk drawer you pass; they hold cash, ammo and the
   clues CRPG Addict needed (one building holds the combination for a safe in another).
2. **Eastern compound, first house north: Imelda DeSoto.** If she is out, come back between
   **17:00 and 24:00**. Her **brooch** ✔ is in the bushes in front of her house. Return it and
   she joins.
3. **First house south: Mario's.** It is full of stuffed corpses. The closet holds **five pairs
   of Rubber Boots**; give one to every party member, because they are needed in the Kollege
   (§5.8).
4. **Pour rum into the fountain and step in** to get the **DeSoto Vault Key**.
5. **Irwin DeSoto's house** is next to the north. Be polite and the **Guard House** (by the
   Bottling Plant) becomes a storage point.
6. **The building left of Irwin's, beside the Guard House** has the vault downstairs.
   - Use the **Mechanic** skill on the broken machine to blow it up. This wrecks the distillery
     and turns up explosives.
   - Open the vault with the key. The safe combination **`092089`** ✔ yields **$750**.
7. **Guard password: `MURCIELAGO`** ("bat" in Spanish) ✔. The game text stores this word with
   "Bat" next to it, so BAT may also be accepted (unconfirmed). The online transcription's
   spelling "Muricelago" is a typo.
8. **The Bottling Plant** (south-east corner building): go downstairs, **operate the valve**,
   then find the **vault under a table** in the north-east corner and open it. When someone
   spots you, leave by the **east door**.
   - The game's item list has water drawn from **blue, green and violet taps**. Only the
     **violet-tap** bottle, canteen and vial share their item class with "Healing Water", so
     that is the tap worth filling from. This comes from the data file and is unconfirmed in play.

### 5.5 The Astors and the gun shop

1. **B.L. Astor** joins if you give her **Voodoo Cologne**, which Doc Brewhoe has. Ask Brewhoe
   about **Madame Lupe**, and if he asks about a message, answer **`LUKOS`** ✔.
2. While B.L. is in your party, **Guns 'n Clutter refuses your business**.
3. To fix that, see **Gramps Astor**. He sends you for a gun that will square things with the
   shop. Go back into the DeSoto grounds, whose fields are now full of mutants, and search the
   **south-east corner, fourth or fifth row** for the **Elephant Guns**. Give them to the gun
   shop, then report to Gramps.
4. Keep B.L. alive if you can. CRPG Addict lost her in combat, and afterwards Gramps would not
   talk to him, which closed off the normal route to the Granny Astor quest (§5.9).

### 5.6 Wilfred, the sawgrass and the OhOh tests

1. Keep **one party slot free**, and restore everyone to **full CON**. The **sawgrass** of the
   Everglades cuts every character on every step.
   - A **machete** can reportedly cut the sawgrass down and spare the damage. One player cites
     the official hint book for this; see §9.2.
2. Cross to the sawgrass's **west side**. In the middle stands a **hut with mutants**. Wait
   there for **Wilfred**, an OhOh cultist. CRPG Addict met him alongside **Roger Ribbet**, an
   intelligent mutant frog.
3. Background (CRPG Addict): the Beachcombers kidnap OhOhs and trade them to the mutants for
   Dream Water. The mutants need human slaves to bottle it, because touching it takes away their
   speech.
4. Take Wilfred to **TomTom**, then to **Big Daddy** in the OhOh temple. When you wake up, go
   through the **south door** into **four test rooms**. In each, **pour a canteen or a bottle
   of rum over the object in the south-west corner**.
5. You come out of the temple. It now accepts stored characters, and **the OhOhs and
   Beachcombers become friendly**. In CRPG Addict's game, Wilfred persuaded Doc Brewhoe to sell
   Dream Water to the Beachcombers directly if they stopped dealing with the mutants.

### 5.7 Approaching the Killer Klown Kollege

- **Leave one slot open for Granny Astor.**
- **Route:** go past the right-hand (east) side of your home until you hit **Mickey's Wall**,
  then follow it **east** to the Kollege.
- **The artillery problem.** Clown guard towers shell anyone approaching the gate: at least three
  hits of up to 30 HP each, per CRPG Addict. Your options:
  1. **Destroy the towers first from the overland map.** Use a grenade or plastic explosive
     aimed at the corner of the compound. Reportedly the two upper towers are enough (§9.2).
  2. Arrive with **80–100 CON per character** and reload until the damage rolls fall your way.
     This is what CRPG Addict did.
- Get **as close to the main gate as you can** before stepping in.

### 5.8 Inside the Kollege

1. **The Kiwi House** is the small house on the right by the gate. Rescue the caged Clown,
   **Joey Auguste**. He helps you, and the solution says to **keep Joey** to the end. Use the
   **Mechanic Toolkit** here.
2. On the **second floor, avoid the carousel**. If the mirrors trap you, **shoot the mirrors**.
3. **Tiger room:** the safe combination is **`BOZO`** ✔. It holds **excellent armour**.
4. **The unnamed house** is safe to rest in.
5. Check the rooms around the **Big Top** for gear. CRPG Addict also found a garage of cars with
   no use, locked chests his Lockpick couldn't open, and **bomb-trapped chests that need Bomb/Alarm
   Disarm**.

### 5.9 Kermit's Mansion and Granny Astor

1. Head for **Kermit's Mansion** by way of the **Sand Trap**. You are captured and **stripped of
   everything except handguns and their ammo**; CRPG Addict kept only .45 pistols. The
   alternative is fighting about two dozen Clowns.
2. Leaving the **Midway**: **wear the Rubber Boots** to cross the **electrified grill**.
3. At the next corner **guards** appear. Kill them, ignore them, or destroy the **phone**, which
   explodes in CRPG Addict's account.
4. Around the next turn, **destroy the bell**, which acts as an alarm.
5. **Don't use the Egress. Leave the next box alone. Touch the eight ball.** It crashes through
   several walls; follow it into the **Big Top**.
6. In the Big Top:
   - **Don't take the balloons.** The game has a "Gas Balloons" item.
   - Kill the old Clown. CRPG Addict fought two tigers first.
   - **Avoid the traps by walking south along the west edge of the ring.**
   - **Kermit** attacks; he turns out to be a robot. Kill him, then **examine and unlock the
     crate**. The **real Kermit Eli** appears; kill him too.
   - Another Kermit and some **mutant lions** remain. Staying out of the ring probably avoids
     them.
   - Take the **large ring** from Kermit.
7. Go through the **north-east door** to the lockers, where the **big key** opens the **arsenal in
   the basement**.
8. **Jump out of the hole in the back wall, go east, enter the other hole** and follow the
   passage to **Granny Astor**. She joins.

### 5.10 Endgame: the mutants and the Fountain

1. **Bring Granny home to Gramps** in Miami. He asks you to leave her at the **police station**
   for safety.
2. **Gramps Astor and Doc Brewhoe join** for the final mission, so you need two free slots
   (CRPG Addict had to dismiss Ochoa). **Keep Joey.**
3. Go to **Wilfred's shack** in the sawgrass. Doc and Gramps parley with the mutants. Roger
   Ribbet accuses Gramps of betrayal and threatens a nuclear bomb. Gramps reports the Clowns
   destroyed and offers peace if the mutants stop enslaving humans.
4. The frog reveals that **the Fountain is just to the north**, where **Kiwi Eli** and the last
   Clowns wait.
5. **The final battle.** It is hard: CRPG Addict's first try was a wipe within two rounds,
   with the sawgrass having already halved his HP. What finally worked:
   - go back to Miami, sell your spare NPCs' gear, and buy **grenades and plastic explosives**;
   - arrive at full health (machete the grass);
   - have **every character throw an explosive every round**.
6. **Ending:** Doc Brewhoe drinks from the Fountain and grows young again. Gramps concludes that
   the bombs brought the Fountain of Youth to the surface. The game ends on a still picture and
   a text box.

### 5.11 Quest checklist

| # | Quest | Giver | Key items / answers | Reward / result |
|---|---|---|---|---|
| 1 | Bahia rifle shipment | Miami Police | "Diz sent you"; the Admiral's double-cross | $2,000, a better rifle, Ochoa, MPD badges, police storage |
| 2 | Shut down the DeSoto rum | Miami Police | `DESOTO`, Mechanic on the still, `092089`, `MURCIELAGO` | $750, explosives, Rubber Boots, Imelda |
| 3 | DeSoto's secret ingredient | Miami Police | Bottling Plant valve and vault | "Agua del Cielo" water |
| 4 | Recruit B.L. Astor | B.L. Astor | Voodoo Cologne (Brewhoe; answer `LUKOS`) | B.L. joins; gun shop closes to you |
| 5 | Make up with the gun shop | Gramps Astor | Elephant Guns from the DeSoto fields | Shop reopens |
| 6 | Wilfred | Wilfred / TomTom / Big Daddy | Free slot; canteen or rum in 4 rooms | OhOh storage; OhOhs and 'Combers friendly |
| 7 | The Kollege and Granny | — | Rubber Boots, `BOZO`, eight ball | Granny Astor; Kermit dead |
| 8 | Peace and the Fountain | Gramps and Doc Brewhoe | Two free slots, explosives | Kiwi Eli dead; the ending |

---

## 6. Maps

**No maps are embedded in this guide.** No verified map of this game exists in this repository.

- The trainer's generated cluebook contains ten "area maps".
  They were **rejected**. The code that draws them says they "use plausible area layouts": the
  layouts are invented, not decoded from the game's map files. Several name places that are not
  in this game at all. *Quartz* and *Needles* are towns from *Wasteland*, and "Irradiated
  Desert", "Robot Factory", "The Garden" and "Ruined Coast" match nothing in the game or the
  solutions.
- The only published map is a rough sketch of the Killer Klown Kollege in the QuestBusters book
  (*Quest for Clues IV*, p. 130), showing Kermit's Mansion, the Sand Trap entrance and the safe
  "unnamed house".

**Geography in words** (from the solutions and CRPG Addict):
- One overland map of about 20×20 squares, enclosed by **Mickey's Wall**. The ocean is
  impassable, and in some places the game nags you to "Try using the road, friend."
- **Your starting compound** lies north-west of Miami.
- **Miami** has three north–south streets. The General Store/bar is at the south end, Bahia HQ
  is east of the police station, and the Admiral lives north of the General Store.
- The **DeSoto compound** is its own walled area with eastern houses (Imelda's, Mario's,
  Irwin's), a Guard House, the vault building and the Bottling Plant in the south-east corner.
  Mutant-infested fields fill in later.
- The **Everglades / sawgrass**, with Wilfred's hut in the middle of its west side and the
  Fountain just north of it.
- The **Killer Klown Kollege** lies east along Mickey's Wall from the far (east) side of your
  home.

---

## 7. Reference

### 7.1 Weapons

Damage from the manual. The melee figures match the game's `WEAPONS` file exactly. Firearm damage
appears to depend on the ammunition loaded, and the manual warns that customised weapons exist.

| Weapon | Type | Range | Ammo | Damage |
|---|---|---|---|---|
| Cane Knife | Blade | melee | — | 7–15 |
| Carving Knife | Blade | melee | — | 6–13 |
| Machete | Blade | melee | — | 10–18 |
| Meat Cleaver | Blade | melee | — | 7–15 |
| Scalpel | Blade | melee | — | 9–20 |
| Pool Cue | Club | melee | — | 3–10 |
| .22 Handgun | Handgun | short | .22 | 6–15 |
| .38 Police Special | Handgun | short | .38 | 6–18 |
| .45 Colt Pistol | Handgun | short | .45 | 10–19 |
| 9mm Browning Pistol | Handgun | short | 9mm | 11–21 |
| Shotgun | Shotgun | medium | shells | 15–25 |
| Elephant Gun | Rifle | medium | .50 | 15–25 |
| Remington 700 Rifle | Rifle | long | 7.62mm | 8–22 |
| Ochoa's Rifle | Rifle | ? | ? | not listed in the manual |
| Uzi | Automatic | long | 9mm | 14–23 |
| Clown MegaUzi | Automatic | long | 9mm | 14–23 |
| MAC10 | Automatic | long | .45 or 9mm | 12–22 or 14–23 |
| AK-47 Assault Rifle | Automatic | long | 7.62mm | 16–28 |
| M16A1 Assault Rifle | Automatic | long | 5.56mm | 9–24 |
| Flamethrower / Napalm Cannister | Special | ? | napalm | not listed in the manual |
| Grenade | Explosive | short | — | 30–50 |
| TNT | Explosive | medium | — | 20–40 |
| Plastic Explosives | Explosive | medium | — | 40–60 |

**Clip sizes:** .45 — 7 or 30 · 9mm — 13, 30 or 40 · 5.56mm — 20 or 30 · 7.62mm — 5, 18 or 30 ·
shotgun shells — 6 · plus .22, .38 and .50 clips.

### 7.2 Armour

One helmet, one vest and one suit can be worn together, and their values stack. Example: Leather
Cap + Leather Vest + Leather Suit = AC 4, absorbing 6–18 per hit.

| Slot | Item | AC | Absorbs | Source |
|---|---|---|---|---|
| Head | Leather Cap | 1 | 1–2 | manual |
| Head | Riot Helmet | 2 | 2–4 | manual |
| Head | Kevlar Derby | 2 | 2–4 | manual |
| Head | Flo's Chapeau | 3 | ? | game data |
| Head | Obeah Necklace | 1 | ? | game data (stored as headgear) |
| Vest | Leather Vest | 1 | 1–2 | manual |
| Vest | Shagreen Vest | 2 | 2–4 | manual |
| Vest | Garcia Sunday Vest | 2 | ? | game data |
| Vest | Flak Vest | 3 | 3–6 | manual |
| Vest | Kevlar Vest | 4 | 4–8 | manual |
| Suit | Leather Suit | 2 | 2–4 | manual |
| Suit | Shagreen Suit | 3 | 3–6 | manual |
| Suit | Flak Suit | 4 | ? | game data |
| Suit | Kevlar Suit | 4 (manual) / 5 (data) | 4–12 | manual vs game data |
| Suit | Rad Suit | 5 | 5–15 | manual |

The "game data" ACs are the armour-class byte in the `GLOBALS` item table. That byte matches
the manual for every armour the manual lists except the Kevlar Suit.

### 7.3 Complete item list

The game's own item table (`GLOBALS`), grouped:

| Group | Items |
|---|---|
| Money | Dollars |
| Handguns | .22 Handgun, .38 Police Special, .45 Colt Pistol, 9mm Browning Pistol |
| Long guns | Ochoa's Rifle, Elephant Gun, Shotgun, Remington 700 Rifle |
| Automatics | Uzi, Clown MegaUzi (two variants), MAC10, AK-47 Assault Rifle, M16A1 Assault Rifle |
| Ammunition | .22 Clip, .38 Clip, .45 Clip (7/30), .50 Clip, 5.56mm Clip (20/30), 7.62mm Clip (5/18/30), 9mm Clip (13/30/40), Shotgun Shells |
| Explosives & special | Grenade, Plastic Explosives, TNT, Gas Balloons, Flamethrower, Napalm Cannister |
| Melee | Machete, Meat Cleaver, Carving Knife, Cane Knife, Scalpel, Pool Cue |
| Armour | see §7.2 |
| Drink & medicine | DeSoto Rum, DeSoto's XXX Finest, Chateau Pierrot, Brewhoe Nostrum, Voodoo Tonic, Voodoo Elixir, Bandage |
| Water containers | Canteen / Bottle / Vial in every state: empty, sea water, alcohol, Healing Water, blue tap, green tap, violet tap |
| Faction tokens | Miami PD Badge, DeSoto Amulet, Obeah Talisman, Mutant Badge (the game stores all four as one kind of item) |
| Keys | Strongbox Key, DeSoto Vault Key, Clown Master Key, Red Key, Black Key, Garcia's Key |
| Documents | Guard's Journal, Imelda's Letters, Mario's Diary |
| Valuables | Jewelry, Silverware, Imelda's Brooch, Van Gogh painting, Pollack painting, Ojnab painting, Velvet Elvis, Bust of Beethoven |
| Tools & gear | 50' Rope, Shovel, Mechanic Toolkit, Electronics Tools, Spark Plug, Personal Radio, Rubber Boots, Clown Make-up, Voodoo Cologne, Broken Bottle |

### 7.4 People

Names as they appear in the game's map files, with roles from the solutions:

| Name | Where | Role |
|---|---|---|
| Junior, Ignatz Krebs | Starting compound | Recruitable early companions |
| Dr DeMedici | Starting compound | Free healing and mutation cure (§5.1 warning) |
| Tockett & Crubbs | Police station | MPD co-chiefs |
| Enrique Ochoa ("the Admiral") | North of the General Store | Recruitable; skilled lockpick |
| Diz Astor | Guns 'n Clutter | Gun-shop owner; the "Diz sent you" password |
| B.L. Astor | Miami | Recruitable for Voodoo Cologne; closes the gun shop while with you |
| Gramps Astor | Miami | Quest-giver; joins for the endgame |
| Granny Astor | Kermit's Mansion | Rescue target |
| Felix "Doc" Brewhoe | Doc Brewhoe's | Healer and trainer; joins for the endgame |
| Doc Marino | — | Healer and Doctor-skill trainer (§7.6) |
| Lupe Garoo ("Madame Lupe") | — | Ask Brewhoe about her; answer `LUKOS` |
| TomTom Mahut, Big Daddy | OhOh temple | OhOh leaders; Big Daddy sets the four tests |
| Wilfred | Sawgrass hut | Kidnapped OhOh; must be escorted |
| Irwin, Mario & Imelda DeSoto | DeSoto compound | Patriarch / corpse-stuffer / recruitable daughter |
| Capt. Garcia | DeSoto compound | Guard captain (Garcia's Key, Garcia Sunday Vest) |
| Roger Ribbet | Everglades | Spokesfrog of the mutants |
| Joey Auguste | Kiwi House, Kollege | Rescued Clown; keep him |
| Kermit Eli (and his robot double) | Big Top | Clown founder |
| Kiwi Eli | The Fountain | Clown second-in-command; final enemy |
| Eerie Willie Eli, Gaseous Cassius, Nozz Jockey | Kollege | Clowns |
| Peter Bilk, Rupert B, S. Potts, Yankee Brutal Dandy, the Bartender | Miami | Other townsfolk |

### 7.5 Shops

Guns 'n Clutter (weapons and ammo), The Clothing Store (armour), Corotos y Cosas, and the shop
inside the General Store/bar. Shops buy as well as sell. Ammunition stock is thin, and
automatic-weapon ammo rarely drops from enemies.

### 7.6 Healers and trainers

From the game's `SERVICES` file. Prices are in dollars. Whether "Heal" is a flat fee or charged
per point of CON is not confirmed.

| Service | Doc Marino's | Doc Brewhoe's | Dr DeMedici's |
|---|---|---|---|
| Heal | $5 | $7 | **free** |
| Cure Poison | $20 | $70 | **free** |
| Cure Rad Sickness / Rad Fever | $30 | $80 | **free** |
| Cure Rabies | $40 | $90 | **free** |
| Cure Venom | $50 | $100 | **free** |
| Cure Mutation | — | — | **free** |
| Learn Doctor | $1,000 | — | — |
| Learn Medic | — | $1,500 | — |
| Learn Folk Medicine | — | $2,000 | — |

"Folk Medicine" appears nowhere in the manual's skill list.

### 7.7 Afflictions and their fixes

| Affliction | Field fix | Town fix |
|---|---|---|
| Poison, venom | Pharmacy skill | Cure Poison / Cure Venom |
| Rabies, radiation sickness | Doctor skill | Cure Rabies / Cure Rad Sickness |
| Mutation | DeSoto rum or Healing Water holds it off for 2 days | Cure Mutation (DeMedici) |
| Wounds, unconsciousness | Medic skill; rest (hold Esc) | Heal |

### 7.8 Character record and save slab layout

The game stores its party and persistent save state in one **0xEC0-byte (3,776-byte) slab** at `DS:0xBEEA`, mirrored byte-for-byte in save files `DISK1`..`DISK4`:

| `DS:` offset | File offset | Size | Description |
|---|---|---|---|
| `0xBEEA` | `0x00` | 4 | Save sequence counter (uint32 LE) |
| `0xBEF8` | `0x0E` | 4 | **Party cash pool** (uint32 LE; max $999,999) |
| `0xBF1B` | `0x31` | 1 | Party count (1..5) |
| `0xBF1C` | `0x32` | 5 | Marching order (roster slot indices 0..4) |
| `0xBF24` | `0x3A` | 5 × 332 | **5 roster slots** (332 bytes each; empty if name byte is 0) |
| `0xC5A0` | `0x6B6` | 256 | Per-person flags indexed by record `+0x49` (bit 0 = in party, bit 1 = dead) |

**Character record (332 bytes / 0x14C):**
- `+0x00` (20 bytes): Name (NUL-terminated ASCII)
- `+0x14` (4 bytes): Joined purse (uint32 LE; added to party cash pool on recruitment, not a balance)
- `+0x18`..`+0x1E` (7 bytes): Attributes ST, IQ, DX, WP, AP, CH, LK (capped at 20 at creation, 35 ceiling)
- `+0x24`..`+0x33` (16 bytes): Active skill levels (HDSPCT Active list)
- `+0x34`..`+0x43` (16 bytes): Passive skill levels (HDSPCT Passive list)
- `+0x44` (2 bytes): Current CON (signed int16 LE; 0..-59 UNC/SER/CRT/COM, <= -60 DED)
- `+0x46` (2 bytes): MaxCON (uint16 LE)
- `+0x48` (1 byte): Profession index (0 Survivalist, 1 Vigilante, 2 Medic, 3 Hood, 4 Mechanic, 5 Yuppie, 6 Clown)
- `+0x49` (1 byte): Person ID (indexes flags at `DS:0xC5A0`; created characters start at 0xFA + slot)
- `+0x4A` (1 byte): Readied weapon slot index (0xFF = none)
- `+0x4B`..`+0x4D` (3 bytes): Worn armour slot indices (helmet, vest, suit; 0xFF = none)
- `+0x4E` (1 byte): Rank / level (1..99)
- `+0x50` (1 byte): Sex (0 other, 1 male, 2 female)
- `+0x52` (1 byte): Item count (0..32)
- `+0x53`..`+0x57` (5 bytes): Mutation state (pending mutation, body mask, timers)
- `+0x5A` (4 bytes): Experience toward next rank (uint32 LE)
- `+0x5E` (4 bytes): Next-rank threshold (uint32 LE)
- `+0x62` (192 bytes): 32 packed 6-byte inventory slots (byte 0 indexes `GLOBALS`)

---

## 8. Tips & strategy

- **Make a backup of the game folder before you start, and keep rolling ones** (§9.3). The single
  auto-saving slot can lock in a mistake.
- **Re-roll CON at creation** until each character is at the top of their profession's range.
- **Get IQ and AP to 16 or more** on everyone. They cap how far skills can grow, and skills are
  how puzzles are solved.
- **Use attributes as tools.** ST can open what Lockpick can't. Try it on stubborn doors.
- **Avoid mutated animals** when you can. They pay no money and carry mutagens; humans drop loot.
- **Carry rum.** Two days of mutation immunity per drink, and rum is also a puzzle item (the
  DeSoto fountain, the OhOh tests).
- **Melee the small stuff.** Save bullets for people; automatic ammo is the scarcest thing in
  the game.
- **Explosives win the big fights.** Grenades and plastic hit whole groups, which is the answer
  to Clown mobs and Kiwi's last stand. Budget for them.
- **Spread the kills** so the XP goes round, or deliberately feed one character if you prefer a
  single powerhouse.
- **Gunsmith early.** Jams are frequent, and a failed unjam can scrap the gun.
- **Mind the bystanders.** Bursts and full-auto can hit people you didn't target, and killing
  innocents costs XP.
- **Keep party slots free** before the Wilfred job (one), the Kollege (one, for Granny) and the
  endgame (two).
- **Don't banish or drop casually.** Banished characters and dropped items are gone for good.
- **Clock matters.** If someone isn't home, wait. Imelda keeps evening hours, and the General
  Store door wants the small hours.

---

## 9. Cheats & exploits (no trainer needed)

### 9.1 Built-in cheat codes, debug modes and launch switches

**None are known for this game.** The manual documents no switches. Neither the trainer's
reverse-engineering notes nor the text strings of `FOD.EXE` and `KEH.EXE` show a debug menu,
cheat prompt or hidden key. No online source checked for this guide reports a code for the DOS
version. A second round of web searches for this guide (December 2026: cheats, exploits, bugs,
walkthroughs) turned up nothing new. The only "cheat" sheets in circulation are 1990-era
hex-editing notes for the save files, which are out of scope here.

One documented convenience is worth knowing: **hold Esc to make game time pass quickly**,
for example to heal or to wait for an NPC to come home. **[Verified]** (manual; a time-skip
feature in the engine.)

### 9.2 Gameplay exploits and bugs

- **Unlimited CON re-rolls at creation.** Press the profession's number again on the creation
  screen to re-roll starting CON, as many times as you like, and stop on the maximum (25 for
  Survivalist, Vigilante, Hood and Mechanic; 20 for Medic). **[Verified]** (manual; CRPG Addict;
  QuestBusters.) QuestBusters adds that re-rolling also gives "more bonus points". That conflicts
  with the manual, the profession file and CRPG Addict, which all say bonus points are fixed per
  profession.
- **Destroy the Kollege's artillery towers from the overland map.** Instead of walking through
  the shelling, aim a grenade or plastic explosive at the corner of the Clown compound from the
  overland map. A German walkthrough says knocking out the two upper towers is enough.
  **[Verified]** (suggested by CRPG Addict commenter JasonL, then tested and confirmed by the
  blog author; the upper-towers detail is [Reported] by another commenter citing a German
  walkthrough.) Neither the QuestBusters solution nor, per JasonL, the official clue book
  mentions it.
- **Machete through the sawgrass.** Using a machete cuts down the Everglades sawgrass so it stops
  slicing the party each step; reportedly the whole area can be cleared. **[Reported]** (one CRPG
  Addict commenter, citing the hint book.)
- **Free healing and cures at DeMedici, at a price.** Dr DeMedici charges nothing for healing,
  every cure and **Cure Mutation**. **[Verified]** (game's `SERVICES` file; QuestBusters.) The
  catch: using him reportedly triggers the Clown raid that destroys the compound and kills
  anyone stored there. **[Verified]** (two independent player reports: CRPG Addict commenter
  Stu, and the Wasteland Wiki's gameplay notes.)
- **Two days of mutation immunity from a drink.** Drinking DeSoto rum (with "pink elephants")
  or the healing water stops mutations bothering a character for two days. Rum is sold and
  looted far more freely than cures. **[Verified]** (the engine's own messages; CRPG Addict;
  Hardcore Gaming 101.)
- **Train skills by use.** Skills rise with successful use up to the IQ/AP ceiling. CRPG Addict
  raised Gunsmith by unjamming rifles, and raised Evasion until Beachcombers could no longer hit
  him by repeatedly fighting them in one area. **[Verified]** for the mechanic (manual; CRPG
  Addict). **[Reported]** for the Beachcomber evasion farm specifically (CRPG Addict only).
- **Funnel XP with the killing blow.** Experience goes to whoever deals the final hit, so you
  can steer levels onto one character. **[Reported]** (CRPG Addict.)
- **Brute-forcing locks with Strength.** Attributes can be "used" on objects like skills, and a
  strong character can open doors a weak lockpicker can't. **[Verified]** (manual: attributes are
  used with a direction like skills; CRPG Addict: locked doors open to Strength or Lockpick.)
- **Known traps rather than exploits.**
  - Clearing out the Bahia hideout before the rifle shipment arrives fails the first police
    job. **[Reported]** (CRPG Addict.)
  - Losing B.L. Astor seems to stop Gramps from talking, which cost CRPG Addict the normal route
    into the Granny quest. **[Reported]**
  - Unjamming can destroy the gun. **[Verified]** (engine message; CRPG Addict.)
  - Killing bystanders with bursts costs XP. **[Verified]** (engine message; manual warns that
    bursts hit unselected targets.)
  - Enemies scale with party level. **[Reported]** (CRPG Addict commenter Stu.)

### 9.3 Save and file tricks

- **Back up the save files, or better, the whole folder.** The game keeps a single saved game
  and loads it automatically. Once you have started playing there is no way back to party
  creation short of reinstalling (CRPG Addict). Copy `DISK1`–`DISK4` before your first session,
  and restoring them resets the game without a reinstall. **[Reported]** (1990 note by "Dark
  Fiber" hosted on Wasteland Ranger HQ; the underlying single-save behaviour is confirmed by the
  manual, QuestBusters and CRPG Addict.) Each `DISK1`..`DISK4` file (3,776 bytes) is a verbatim
  image of the `0xEC0`-byte save slab at `DS:0xBEEA`, storing the save sequence counter, the
  party cash pool, party count, marching order, five 332-byte roster slots, and per-person flags.
  The manual says the game writes location changes back to disk as you play. **Copying the entire
  game folder** is therefore the safe way to make any number of restore points: before the DeSoto
  compound, before the Kollege approach, before the final battle.
- **Reload by quitting without saving.** Every "Enter New Location? Y" and every **Q → 5**
  becomes the save point. When a fight or a trap goes wrong, press **Q → 1** (quit without
  saving) and restart to drop back to that point. CRPG Addict used this constantly: for the
  obstacle courses, for random Clown ambushes, and to re-roll the Kollege artillery damage until
  it came in low. **[Verified]** (manual; CRPG Addict.)
- **Make a save point on purpose before something risky.** Step out of a location and back in,
  answering **Y**, or use **Q → 5**. Remember it also commits anything bad that has already
  happened. **[Verified]** (manual.)
- **Re-rolling at creation** covers CON only; nothing else at creation is random (see §9.2).
  **[Verified]**
- **Emulator speed** is irrelevant here: the game is turn-based and has a time-skip key (Esc).
  DOSBox-X's own save states work as an alternative to folder copies; this is an emulator
  feature, not part of the game. There are **no difficulty settings**.

For direct memory/save editing, see the [Fountain of Dreams trainer](../FountainOfDreamsTrainer/README.md).

---

## 10. Sources

**Confidence legend.** **[Verified]** means confirmed by two independent sources, or by this
repository's own reading of the game files. **[Reported]** means one source only. A ✔ in the
walkthrough marks a password or combination also found in the game's own text files. Facts
labelled "game data" were read directly from the shipped files.

**Primary**
- *Fountain of Dreams* manual (Electronic Arts, 1990). An OCR text copy shipped alongside the
  local install was used; scan at <https://mocagh.org/ea/fountainofdreams-manual.pdf>. The OCR
  copy is missing the "Time and Money", "How It Works", "Forcing Combat" and "Types of Combat"
  pages.
- Game files of the DOS release, read directly. `ARCHTYPE` gave profession bases, bonus points
  and CON ranges. `GLOBALS` gave the item list and armour/weapon classes. `SERVICES` gave
  healer prices and training. `WEAPONS` confirmed melee damage. `FMAP`/`DMAP`/`KMAP` and the
  `*SCR` files gave NPC names and the passwords `MURCIELAGO`/`LUKOS`/`BOZO`, the combination
  `092089` and "Agua del Cielo". The program text of `FOD.EXE`/`KEH.EXE` gave the menus,
  messages, the two-day rum effect, the bystander XP penalty and unjam breakage.

**Solutions and walkthroughs**
- QuestBusters Guild (ed. Shay Addams), *Quest for Clues IV* (c. 1991), "Fountain of Dreams",
  pp. 128–130 — <https://mocagh.org/hintbook/qfc4.pdf>. The book's coded answers were decoded and
  checked against the game files.
- "Fountain of Dreams Walk-through", a transcription of the QuestBusters text, on Wasteland Ranger
  HQ — <https://wastelandrangerhq.github.io/hq-grid/fountain_walkthru.txt> (index page:
  <https://wastelandrangerhq.github.io/hq-grid/fountain.html>).
- "Dark Fiber", Fountain of Dreams save notes (dated 1990), Wasteland Ranger HQ —
  <https://wastelandrangerhq.github.io/hq-grid/fountain_hexedit.txt>. Used only for its backup
  advice and party-structure facts; its hex recipes are deliberately not reproduced.

**Playthroughs and articles**
- The CRPG Addict, "Game 169: Fountain of Dreams (1990)" —
  <https://crpgaddict.blogspot.com/2014/12/game-169-fountain-of-dreams-1990.html>.
- The CRPG Addict, "Fountain of Dreams: Won! (with Final Rating)" —
  <https://crpgaddict.blogspot.com/2014/12/fountain-of-dreams-won-with-final-rating.html>,
  including reader comments by JasonL (tower demolition), Stu (compound raid trigger, enemy
  scaling), an anonymous commenter (machete vs sawgrass) and Busca (German walkthrough, cut
  content).
- Hardcore Gaming 101, "Fountain of Dreams" — <https://www.hardcoregaming101.net/fountain-of-dreams/>.
- Wasteland Wiki, "Fountain of Dreams" — <https://wasteland.fandom.com/wiki/Fountain_of_Dreams>.
  Seen only through a search summary, because the page refused automated access. Used solely to
  corroborate the DeMedici raid trigger.

**Looked for but unavailable**
- Peter Karsanow's *Fountain of Dreams* FAQ, Guide and Walkthrough, the only other full walkthrough
  known. Wasteland Ranger HQ links to it, but both of its addresses were on GeoCities
  (`geocities.com/hentaihelper/…`) and could not be retrieved, so the walkthrough above still rests
  on QuestBusters and the CRPG Addict.
- Heal pricing remains unconfirmed. The game's `SERVICES` file lists one price per service, and the
  program's shop text ("Which service?", "Price", "Heal whom?") does not say whether Heal is charged
  per point. The attribute ceiling is confirmed as **35** by `KEH.EXE` code (`0x7C5E`–`0x7C6D`) and
  `ARCHTYPE` (`+0x2C`).

**This repository**
- `FountainOfDreamsTrainer/` README, AGENTS.md, and `docs/FountainOfDreams-Reverse-Engineering.md`.
  Static analysis of the unpacked `KEH.EXE`/`FOD.EXE` confirmed that money is a single party-wide
  pool at `DS:0xBEF8` (capped at $999,999 in the engine), while per-character `+0x14` is only the
  joining purse brought by an NPC. The five-slot roster sits at `DS:0xBF24` inside the 0xEC0-byte
  save slab at `DS:0xBEEA` (mirrored in `DISK1`..`DISK4`), using 332-byte records with person ID
  at `+0x49` indexing flags at `DS:0xC5A0`. AP is "Aptitude" (not Appeal), and Brawling and Handgun
  are Passive skills (HDSPCT entries 20 and 22).
