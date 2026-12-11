# Alternate Reality: The City — Clue Book & Strategy Guide

*Paradise Programming (Philip Price) / Datasoft (IntelliCreations), 1985; IBM PC conversion © 1987, 1988 · Covers: the IBM PC MS-DOS release (`AR.EXE` launcher + `CITY.EXE`, 332,160 bytes, EGA/CGA) run under DOSBox / DOSBox-X*

> **Spoiler levels.** Sections 1–4 are spoiler-light. Section 5 (Walkthrough) and the maps are full spoilers.

> **Read this first — the PC version is not the version most of the internet describes.** The IBM PC
> release belongs to the "16-bit" family (with the Atari ST and Macintosh). Datasoft's own handbook for
> those machines warns: *"it's a different game on your ST, MAC, or IBM! About the only thing that
> remains the same is the Map."* Most surviving hint sheets, cheat pages and blog posts were written
> for the Atari 8-bit, Commodore 64 or Apple II. This guide uses the 16-bit handbook and the PC program
> itself (`CITY.EXE`) first, and marks 8-bit-only lore wherever it is repeated. The biggest
> differences: on the PC you **can join guilds and learn spells**, **clothing matters**, the **potion
> table is different**, and you start with a **neutral** alignment.

---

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

### Premise

You are abducted from Earth by an alien ship and walk out through a shimmering portal into the walled
city of **Xebec's Demise**. As you step through, an overhead panel of spinning numbers freezes — those
are your attributes. From then on you are one ordinary person in a living city: shops open and close,
the weather turns, night falls, you get hungry, thirsty, tired, drunk, sick and poor, and the streets
are full of muggers, wizards, ghosts and things that eat you.

### What kind of game it is

| | |
| --- | --- |
| Genre | First-person, **real-time** single-character RPG |
| World | One city, 64 × 64 squares, walled, with 7 inns, 14 taverns, 3 banks, 15 shops, 4 smithies, 2 healers and 12 guilds |
| Party | One character |
| Combat | Real-time encounters with a numbered menu (Attack, Trick, Charm, Offer, Leave, Lunge) |
| Saving | **S** saves; one save per character, and death is permanent |
| Win condition | **None.** The City is a character-building scenario |

The City was the first of six planned *Alternate Reality* scenarios. `CITY.EXE` itself names the
others on its scenario-transfer screen — *Dungeon*, *Arena*, *Wilderness*, *Palace*, *Revelation* and
*Destiny* — and carries the program names `DUNGEON.EXE`, `ARENA.EXE`, `WILDER.EXE` and `PALACE.EXE`.
Only *The Dungeon* was ever released (1987), and only for the Atari 8-bit, Apple II and Commodore 64.
**On the PC, The City is the whole game:** there is no PC scenario to carry your character into.

Datasoft's own statement of purpose (16-bit handbook): become familiar with the world, build up your
stats, and develop a character that can handle itself in any situation. Treat "finishing" The City as
reaching that point — see [§5.7](#57-finishing-the-city).

### Version notes

| Topic | 8-bit versions (Atari / C64 / Apple) | IBM PC (this guide) |
| --- | --- | --- |
| Joining guilds, learning and casting spells | Not available | **Available** — 12 guilds, over 40 spells |
| Clothing | Ornamental | Protects against heat, cold and rain |
| Starting alignment | Good (8-bit handbook) | **Neutral, 128 on a 0–255 scale** |
| Cursed items | Cannot be dropped | Become a **personal curse** that stays after you drop the item |
| Potions | Table with Beer, "Cure" and others | 44 potions; different colour/taste table (see [§7.5](#75-potions)) |
| Most likely potion carriers | Gremlins | Ghost and Wizard types |
| Coordinates | Some 8-bit hint sheets count from 0 | Count from 1: square **1N, 1E is the south-west corner** |

### Running it today

**Files.** The PC release is a directory containing `AR.EXE` (launcher), `CITY.EXE` (the game),
`ARFONT`, `ARFONTD`, `SIGNX`, an `EGA\` art folder (a CGA install has `CGA\`), and your characters:
`ARCNAME` (the roster menu, eight slots) plus `ARCCD00`–`ARCCD07` and `ARCSP00`–`ARCSP07` (one pair per
character).

**Starting the game.** `AR.EXE` shows the Datasoft copyright screen, asks `1. Color Graphics` /
`2. Enhanced Color Graphics` / `Q. Exit`, then `Do you use a joystick (y/n)?`, and starts `CITY.EXE`.
You can skip it and run the game directly — the game's own usage message is:

```
CITY 0      CGA with a colour monitor
CITY 1      EGA with a colour monitor   <- use this
```

A monochrome adapter is refused. If the game says `NO JOYSTICK CONNECTED / HIT ESC KEY TO CANCEL`,
press **Esc** and play on the keyboard. With a joystick it asks you to hold the stick at each extreme
and press fire to calibrate.

**DOSBox.** Mount the game directory and run `CITY 1`. This repository's own sessions ran the game
under DOSBox-X with `machine=svga_s3` and `memsize=16` without problems. The game is real-time, so do
not crank `cycles` up to "speed through" it — your windows to answer encounters get shorter, not
longer. Use the game's own **P**ause instead.

**Copy protection.** None in this build. The original 1985 release was a self-booting, disk-keyed
product; the PC conversion reads everything through ordinary DOS files. `CITY.EXE` still contains
floppy-era prompts (`Insert Character Disk into drive B`, `Please start the game from drive A.`), but
with everything in one directory they never appear, and there is no manual-lookup question.

**Digital editions.** No official digital re-release of the PC version could be confirmed while writing
this guide.

---

## 2. Getting started

### The title prompt

```
Hit N to start a new character.
Hit E to resume an existing one.
Hit T for a temporary character.
```

| Key | What it does |
| --- | --- |
| **N** | New character. You type a name (`What is your name?`) and type it again to confirm (`Verify your name:`); mismatches and illegal names are rejected. |
| **E** | Resume — `Restore which character?` lists the roster (`1.`–`8.`). |
| **T** | Temporary character. It can never be saved (`YOU CAN'T SAVE A TEMPORARY CHARACTER` — and if you try, `WHY? ARE YOU TIRED OF PLAYING?`) and can never leave for another scenario. Use it to scout. |

### Rolling your character

You begin in the abduction ship's room. Its single doorway is crossed by an energy field, and the panel
above it shows your attributes spinning. **They freeze the moment you pass through.** The PC handbook
puts every stat on a 0–255 scale (except experience and hit points) and says the computer also sets
four stats you cannot see: **Moral Alignment, Physical Speed, Treasure-Finding and Noticeability**.

Datasoft's own advice: *"if you're lucky enough to enter the portal with high Stats, stop and save that
Character immediately. Make a couple of backups, then reload and play."* On the PC a backup is simply a
copy of the character's files (see [§9.3](#93-save-and-file-tricks)).

What to look for:

| Stat | Why it matters |
| --- | --- |
| **Hit Points** | How hard you are to kill. The Cheatbook tip puts this first: a low-level character dies to a few blows. |
| **Strength** | How much you can carry before you are `Burdened`, and how well you handle heavy weapons and armour. |
| **Skill** | Weapon use. |
| **Intelligence** | Makes **Trick** work, helps identify potions, and gates the better guilds. |
| **Charm** | Makes **Charm** work. Required by every guild. |
| **Wisdom** | Potion identification; required by most guilds. |
| **Stamina** | Staying power; required by most guilds. |

The cheat-page advice for the 8-bit versions — keep hit points high and avoid any stat under 10 — is a
sensible rule of thumb here too.

### What you start with

Some money, three Food Packets and three Water Flasks (hint file) — no weapon and no compass. You stand
in the **City Square**, facing the **Floating Gate**.

### Your first hour

1. **Get a weapon.** The smithy is to the **west** of the Square (Best Armorers, 28N 33E). The shipped
   hint file's advice is to offer slightly under all your money for a **dagger**, and to try a
   **stiletto** if the smith refuses.
2. **Buy a compass** (5 silver at any shop). There is a shop on each side of the Square: Honest
   Trader to the south (25N 36E) and Best Bargain Store to the north (31N 36E).
3. **Visit the nearest guild for a free stat raise** — the Dark Wizards' Guild is just south of the
   Square (22N 34E). Every guild gives a free raise on your first visit ([§4.12](#412-guilds)).
4. **Find cheaper lodging.** The Square is safe but its inn (Traveller's Inn) is expensive. Cheap
   inns: Sleeping Dragon Inn (7N 61E) and Warrior's Retreat (55N 29E).
5. **Save** (**S**) as soon as you are armed, and back up the save.

---

## 3. Controls

### Movement

| Key | Action |
| --- | --- |
| **↑** | Walk forward |
| **↓** | Walk backward |
| **←** / **→** | Turn left / right |

The compass rose (once you own a compass) is drawn bottom-left; the arrow cluster on the right of the
screen mirrors the movement keys.

### Commands

Straight from the game's help panel — *"The commands are: Get, Use, Drop, Cast Spell, Save Game, Pause,
Switch Weapons"*:

| Key | Command | Notes |
| --- | --- | --- |
| **G** | Get | Pick up what is on the ground (`There is something here.`) |
| **U** | Use | Ready a weapon, armour or clothing; drink a saved potion. Ready a new weapon **before** an encounter, not during one. |
| **D** | Drop | Asks `Drop how many?` for stacks. |
| **C** | Cast Spell | `Cast which spell?` — spells come from guild membership ([§4.12](#412-guilds)). |
| **S** | Save Game | `SAVE CHARACTER (Y/N)?` → `You have been saved!` |
| **P** | Pause | Shows `(Paused)`. Stops the clock; use it while mapping or thinking. |
| **W** | Switch Weapons | Swaps primary and secondary (`WEAPONS SWITCHED!`). |
| **Esc** | Cancel | Backs out of prompts and lists. |

List screens (inventory, `Use which item?`, `Cast which spell?`) page with **↓** (next) and **↑**
(previous). The inventory screens include **Ailments**, **Active Magic**, **Weapons** (primary and
secondary) and **Clothing**.

### Menus

Every building and encounter menu is numbered — press the digit. Some examples:

| Where | Menu |
| --- | --- |
| Encounter | `1) Attack  2) Trick  3) Charm  4) Offer  5) Leave  6) Lunge` |
| Potion found | `1) Examine it  2) Taste it  3) Sip it  4) Quaff it  5) Save it` |
| Shop / smithy | `1) Agree to price  2) No Sale  3) Make an offer` |
| Inn counter | `1) Stay the night  2) Check the time  3) Apply for a job` |
| Inn wake-up call | `1`–`9` for 1–9 hours, `A`/`B`/`C` for 10/11/12 hours |
| Tavern entrance | `1) go to the bar  2) get a table  3) sit in a private booth  4) apply for a job` |
| Bank | nine options, `1) Open` … `9) Apply for a job` ([§4.9](#49-money-banks-and-jobs)) |
| Healer | `1) Heal  2) Cleanse  3) Remove delusions  4) Diagnose` |
| Guild | first-visit boost, then membership, spell lessons and curse removal ([§4.12](#412-guilds)) |

---

## 4. How the game works

### 4.1 Attributes

The status bar shows six attributes in the order **STA CHR STR INT WIS SKL**, plus experience, level and
hit points. Everything else is hidden.

| Attribute | Visible? | How it changes |
| --- | --- | --- |
| Stamina | Yes | Green Wizards' first visit; Endurance spell doubles it for 2 days |
| Charm | Yes | Dark Wizards' and Wizards of Chaos' first visits; Charisma (+1) / Ugliness (−2) potions; Glamour spell (+10, 90 min) |
| Strength | Yes | Red Wizards' and Star Wizards' first visits; Strength (+1) / Weakness (−2) potions; a Ghost's touch drains it permanently |
| Intelligence | Yes | Guild of Order first visit; Intelligence (+1) / Dumbness (−2) potions |
| Wisdom | Yes | Light Wizards' and Wizards of Law first visits |
| Skill | Yes | Thieves' Guild first visit; Dexterity spell (+5, 90 min) |
| Physical Speed | No | Blue Wizards' first visit (they also tell you your Speed); **+1 per level**; Fleetness (+1) / Slowness (−2) potions |
| Moral Alignment | No | See [§4.2](#42-moral-alignment) |
| Treasure-Finding | No | Starts at **0**; raised by Treasure-Finding potions and the Luck spell, and **used up** as you find treasure |
| Noticeability | No | Encounter frequency. Raised/lowered by Noticeability/Unnoticeability potions and the Noticeability spell |
| Hiding | No | Assassins' Guild first visit ("hiding and quiet approach … your ability to surprise attackers") |

Each attribute keeps a current value, a maximum and a natural maximum. Drains leave the natural maximum
alone (this repository's testing saw a Wraith take one attribute's current and maximum to 0).

### 4.2 Moral alignment

From the PC handbook:

* You start **Neutral (128)**. It is much easier to fall than to rise, and the lower you go the harder
  the climb back.
* Every evil act lowers it, down to 0.
* **To become or stay Good:** always offer gifts to the poor (**Offer**; presumably to Paupers), work at jobs as often as
  you can, never attack first unless the creature is on the evil list ([§7.8](#78-creatures)), never
  Trick or Charm anything that is not evil, and do not join evil guilds.
* Joining an evil guild lowers your alignment; joining a good one raises it.
* There is no alignment display. The guilds are the gauge: each accepts only a band of alignment
  ([§7.7](#77-guild-membership-requirements)), and a rejection that says your **"Character"** is too
  low or too high refers to alignment, not level. If the Thieves' Guild calls you too low, you are below 64.
* Haggling rudely with merchants, angering a smith and buying rounds in a tavern do **not** affect it.

### 4.3 Levels and experience

Experience comes from fighting (damage and kills) and treasure (per the CRPG Addict's Atari notes). When it reaches the hidden "next level"
threshold you go up a level: Speed rises by 1, maximum hit points rise, and each visible attribute may
rise by 1 — the handbook stresses this is random ("they also might not budge"). The threshold grows
steeply with level.

### 4.4 Time, calendar and weather

* **1 game hour = 4 real minutes** (PC handbook). Walking also costs time: the clock advances one game
  minute for every square you walk.
* The calendar runs minutes → hours → days → months → years "since abduction". There are **twelve
  months**: Rebirth, Awakening, Winds, Rains, Sowings, First Fruits, Harvest, Final Reaping, The Fall,
  Darkness, Cold Winds, Lights.
* Inns tell you the time (`It is NN00 hours.`); a watch lets you check it anywhere.
* **Weather** cycles through Hot, Warm, Cool, Cold and Rainy. **Night and rain bring more, and nastier,
  encounters.** "Bad characters like bad weather" (guidebook).

**Clothing matters on the PC.** Too many clothes in hot weather makes you hot and thirsty — take some
off (sometimes armour too). Cold makes you tired and slow (`Cold!` appears in the condition banner);
if you cannot afford warm clothes, wait indoors in a shop, tavern or inn. Rain makes you cold, so buy a
raincoat. Best garments (handbook): a **Fur-lined Cloak** against cold, a **Dragonskin Raincoat**
against rain (not flame-proof), and a **Fur-lined Raincoat** as the all-weather choice.

### 4.5 Hunger, thirst, fatigue, load and conditions

Your condition shows as banners at the bottom of the screen. The full set in the PC game:

| Group | Banners, mildest first |
| --- | --- |
| Hunger | Hungry → Famished → Starving |
| Thirst | Thirsty → Very Thirsty → Parched |
| Fatigue | Weary → Tired → Very Tired |
| Drink | Tipsy → Drunk → Very Drunk |
| Load | Burdened → Encumbered → Immobilized! |
| Other | Poisoned!, Diseased!, Cold!, Bloated, Cursed! |

* Hunger, thirst and tiredness all slow you down.
* Load is judged against your Strength. Overloaded, you tire quickly, move slowly and struggle to
  escape. Drop heavy things — coins and gems included — or bank them.
* Food Packets and Water Flasks are carried supplies you can eat and drink from when no tavern is near.
  Pemmican (and Dragon meat, 8-bit handbook) adds a Food Packet as well as feeding you.
* Salt Water and Vinegar make you thirsty. Drunkenness makes movement erratic; sleep it off, see a
  healer, or cast Removing Alcohol. Some employers refuse drunks (`We do not hire drunks!`).
* Spell-casting makes you tired very fast; casting when starved and exhausted can kill you.

### 4.6 Encounters and combat

Encounters open in one of five ways, best to worst for you:

| Message | Meaning |
| --- | --- |
| `You have surprised a …` | You get the jump on it |
| `You have noticed a …` | You saw it first |
| `You have encountered a …` | Even |
| `You are noticed by a …` | It saw you first |
| `You are surprised by a …` | It acts first |

Then the menu:

| Option | What it does |
| --- | --- |
| **1 Attack** | Ordinary fighting: decent offence, decent defence. |
| **2 Trick** | Distract it and strike while it is not looking (`You tricked it!` / `Your trick failed!`). Depends on your Intelligence. An **evil act** unless the target is evil. |
| **3 Charm** | Feign friendship, then strike (`You charmed it!` / `You failed to charm it!`). Depends on your Charm. An **evil act** unless the target is evil. |
| **4 Offer** | Give it money or an item. It may refuse (`… thanks you for your offer but refuses it.`). Offering to the poor raises alignment; offering a Merchant five silver may get you a watch. |
| **5 Leave** | Try to disengage (`You didn't escape!`). |
| **6 Lunge** | A two-handed all-out blow — big damage, but almost no defence if it fails. |
| `***NO OPTIONS***` | You cannot act this round; ride it out. |

Things worth knowing:

* Encounters are most likely **just outside doorways** — "shifty characters always hang out around
  doorways" (handbook). This repository's live sessions saw the same thing outside an inn on North Main
  Street, where an encounter came every few steps.
* **Paralysed** means the enemy gets two attacks in a row before you can reply.
* A status word that flashes during a fight means the blow did more than hit-point damage; a flashing
  "Diseased" usually means a Ghost's Bone-Chilling Touch, not an actual illness.
* Creatures steal: `… takes your … and leaves!` or `… grabs your …, but doesn't leave!`. The 8-bit
  handbook warns never to **Leave** a Thief or Mugger, because that is when they rob you.
* You parry automatically; shields improve parrying.
* Each creature type has its own musical theme, which helps you tell evil ones from the rest.

### 4.7 Disease, poison, curses and healing

* **Disease** comes from Brown Mold, Giant Rats, Black Slime and other "nauseating creatures", and
  incubates: you can fall ill two or three days after the bite. Diseases named in the PC game include
  Rabies and Gangrene.
* **Slimed!** If your hit points start dropping **10 at a time** with no poison or disease showing,
  Black Slime got you earlier and you are dying. Get to a healer.
* **Poison** does damage at once, then keeps working "until you die" — cure it with a healer, a Curing
  Poison potion or the Removing Poison spell.
* **Curses (PC rules).** Only weapons and armour can be cursed, and you only find out when you
  **use** the item. The curse then becomes a **personal curse** that stays even after you drop the item.
  It has one of three effects: all weapons become useless, all armour falls off and cannot be worn, or
  all clothing becomes useless. Only a guild can lift it — guilds offer `Remove personal curses` and
  `Remove curses from weapons [and armour]` for a fee that varies by guild.
* **Healers** sell: Heal (Minor Wounds / Wounds / Major Wounds), Cleanse (Cleanse Poisons / Cure
  Diseases / Remove Alcohol), Remove delusions (`Restore Clarity`) and Diagnose (check for disease).
  **Their prices rise with every visit and fall back after 24 hours away from healers.** The 16-bit
  handbook notes that "Restore Sight" was meant for a later scenario.
* Inns restore hit points while you sleep.

### 4.8 Weapons, armour and shields

* No weapon is "the ultimate". Pick by your Strength, Skill and the creature (handbook). A Longsword is
  better offensively than a Sword; the Sword is better defensively (guidebook).
* The **Magical Flamesword** is the only weapon that shows as magical in your inventory. The PC
  handbook says it is "somewhat effective" against Ghosts but "isn't quite as awesome as it sounds.
  Other Weapons are nastier."
* Everything has weight. Heavy gear you are too weak for works poorly and slows you down (Plate is
  heavier than Elfin Mail, a Battle Axe heavier than a Short Sword).
* **Shields are not armour** — they raise your parry chance.
* Which armour is best depends on the foe and its weapon; the handbook says only trial and error will
  tell you.
* Weapons and armour cannot be examined before you pick them up (the handbook corrects the guidebook
  on this).

### 4.9 Money, banks and jobs

**Coins and valuables.** You carry Gold, Silver and Copper coins, Precious Gems and Jewelry. Prices are
quoted and haggled **in coppers**, and every counter shows `Your coins in copper`. The exchange rate is
**1 gold = 10 silver = 100 copper**: the routine that totals your purse multiplies gold by 100 and
silver by 10 **[Verified — read from `CITY.EXE`]**. So the shopkeepers' 5-silver compass costs 50
coppers. Gems and jewellery
are sold at **banks**, and banks disagree wildly — one may call a stone worthless while another
pays well. Appraisals cost a fee, but are **free if you are selling** to that bank.

**Banks.** The menu:

```
1) Open, or 2) Close an account.
3) Make a Deposit or 4) Withdrawal.
5) Look at your Balances.
6) Examine Bank's Books.
7) Appraise or 8) Sell Gems or Jewelry.
9) Apply for a job.
```

* Each bank offers **Low**, **Medium** and **High Risk** accounts. **Examine Bank's Books** shows, for
  each, the minimum balance in coppers, the **average interest in % per day**, and the **mean failure
  rate in % per day**, plus the bank's history of failures. Read it before you deposit.
* If your balance falls below the minimum, the account is closed. If a failure happened while you were
  away, you are told `There has been an account FAILURE since your last visit` — and that account's
  money is gone.
* Money in the bank cannot be stolen on the street, and does not weigh you down.
* The shipped hint file ranks the three banks: **Granite Bank** (28N 39E) low interest, safe;
  **First City Bank** (7N 31E) higher interest, more failures; **Gram's Gold Exchange** (62N 3E)
  highest interest, riskiest.
* 8-bit sources add that failures become far more common after Year Two and can keep you waiting
  inside the bank for a long time; visit in the morning.

**Jobs.** Taverns, inns and banks hire by the hour (`We have an opening for a … for N hours at N
coppers per hour.`). Each job requires a minimum of some stat (`You will need more … to get the job.`),
and you can be hurt on the job. Working is also one of the handbook's ways to **raise alignment**.

| Where | Jobs |
| --- | --- |
| Tavern | Bouncer, Host, Dish Washer |
| Inn | Bellhop, Desk Clerk, Janitor |
| Bank | File Clerk, Coin Roller — the best-paid jobs in the city, and the hardest to get; Coin Roller needs "extremely high morals" |

### 4.10 Shops and smithies

* **Shops** sell clothing (see [§7.4](#74-clothing)) and, at every shop, a **compass for 5 silver** —
  shopkeepers offer it directly (`Well then, how about a compass? I charge only 5 silvers for it.`).
* **Smithies** sell weapons, shields and armour. Stock and prices change daily, and very little is
  cheap. New weapons bought from a smith are never cursed (8-bit guidebook).
* **Haggling.** You are asked for an offer in coppers; the merchant answers `I demand N coppers!`,
  `Would you consider N coppers?` or `AGREED!`. Lowballing repeatedly makes him insult you and then
  refuse to deal with you — but only in **that** shop, and with no alignment penalty. Browsing a smithy
  and leaving without buying gets you sworn at next time, also without penalty.

### 4.11 Inns and taverns

**Inns.** `1) Stay the night` offers a room tier, from cheapest to dearest: the common area floor, a bed
with no bath, a bed with common bath, a room with common bath, a room with bath, a Premium Room, a
Deluxe Room, a Small Suite, a Suite, Our BEST Suite — with `Something Better` / `Something Cheaper` to
step through them. You then set a wake-up call of 1–12 hours. Better rooms *usually* restore more (the
hint file says "not a universal rule"). Inns also tell the time and hire staff.

**Taverns.** Sit at the bar, take a table or a private booth, or ask for work. At the bar you can hail
the barkeeper or waitress, or **buy a round for the house**. The menus change hourly: drinks (Water
Flask, Milk, Beer, Wine, Grog, Spirits, Water, Sarsaparilla, Orange Juice, Grape Juice, Mineral Water)
and food (roasts, stews, pies, bread, cheese, Food Packets, Gruel, Pemmican, a Bowl of Chili, Lasagna,
Lobster …). Water is cheap and two or three drinks fix thirst; food is dearer — Chili is the budget meal.

* Some taverns are **clubs** with dues: `To enter… You must become a member. Dues are N copper coins.`
* **Buying rounds makes friends** in that tavern ("Hip Hip Hooray!"). When you come back hungry,
  thirsty and broke, your friends there feed you for free (`Friend, you look hungry. Let me get you some
  food.` … `On the house.`). Rounds do not change your alignment.
* Taverns play songs; the 8-bit guidebook says songs can contain clues. Lost Tears Tavern has a
  special song at midnight.
* The hint file says food and water are never on the menu at the same time, food is easiest to find on
  even hours and water on odd ones, and almost every tavern sells food at midnight.

### 4.12 Guilds

There are twelve guilds. On the PC each offers four things:

1. **A free stat raise on your first visit** — whether or not you can join. Twelve guilds, twelve free
   raises; this is the best deal in the city ([§5.3](#53-the-guild-tour)).
2. **Membership.** Guilds do not take members every day: if told `we are not accepting applications at
   this time`, come back **another day** (later the same day does not help). When a guild is recruiting
   but refuses you, it names one stat that is too low or too high (`I'm sorry, but your … is too low to
   join our guild.`). Each guild has minimum stats, a Speed requirement (a maximum, for the Blue
   Wizards), an **alignment window** and a minimum **level** — see [§7.7](#77-guild-membership-requirements).
3. **Spell lessons** (`Learn a spell`). You must attend class on a set number of **consecutive days**.
   Missing a day costs an extra make-up lesson that only counts as review, so for the best grasp of a
   spell do not miss any. You can only hold so many spells: to learn a new one you may have to
   `forget a spell`. Spells improve with use, each has a limited number of casts before you must
   relearn it, and casting is tiring.
4. **Curse removal** for a fee ([§4.7](#47-disease-poison-curses-and-healing)).

### 4.13 Potions

There are 44 kinds. When you find one (`You open the potion sack… and see a potion that is … in
colour.`) you may **Examine** it (colour), **Taste** it, **Sip** it (which tells you whether it is
safe, calls for caution, is dangerous, or leaves you unsure), **Quaff** it (the only way to get the
effect) or **Save** it for later. Potions are unstable and can go **POOF!** at any time.

* Time-limited potions appear under **Active Magic**: Protection +1/+2 act as temporary armour for 90
  minutes; the Invulnerability potions improve your odds against one damage type for 8 hours (they do
  not make you immune).
* Stat potions are permanent: Strength, Fleetness, Intelligence and Charisma add **1**; Weakness,
  Slowness, Dumbness and Ugliness subtract **2**.
* Treasure-Finding raises your hidden Treasure-Finding stat, a little per potion.
* Noticeability and Unnoticeability cancel only each other.
* Invisibility hides you from everything except magical and elemental creatures (Wizards, Ghosts,
  Imps …) — and standing undressed in the rain makes you visible again.
* Higher Intelligence and Wisdom make identification easier.

The full PC colour/taste table, and how to use it to identify a potion from a single sip, is in
[§7.5](#75-potions).

---

## 5. Walkthrough

The City has no plot to solve, so this is a campaign plan: the order to do things in, where everything
is, and the few genuine puzzles. Coordinates are `north, east`, counting the south-west corner as
1N, 1E. The full directory of buildings is in [§6.2](#62-directory-of-establishments).

### 5.1 Day one: survive

* Arm yourself at Best Armorers (28N 33E, west side of the City Square), buy a compass at Honest Trader
  (25N 36E) or Best Bargain Store (31N 36E), save, back up.
* The Square (25–31N 32–40E) is the safest part of town. The healer **One Way Soothers** is right next
  to it (28–30N 29–31E) and the safe **Granite Bank** is on its east side (28N 39E).
* Fight only creatures on the evil list ([§7.8](#78-creatures)), only when healthy, and only by day.
  The CRPG Addict's Atari game was rescued by tricking a Gremlin to death and taking its potions, and an
  Atari cheat-page tip calls Gremlins (evil) and Muggers (which attack you, making them fair game) easy
  early prey.
* Avoid Ghosts (permanent Strength loss), Assassins (8-bit sources say one critical blow can kill at any
  level), and the disease carriers (Brown Mold, Black Slime, Giant Rats) until you can afford a healer.
* Get indoors before dark and before rain.

### 5.2 Weeks one and two: money and supplies

* Take jobs whenever you are short — they pay, they raise alignment, and they keep you off the streets
  at night.
* Make friends in a cheap tavern by buying rounds; it is your insurance against going broke.
* Bank your coins. Low-risk accounts at Granite Bank first; read each bank's books before trusting it
  with more.
* Hoard Protection, Fleetness and Treasure-Finding potions; drink Strength, Intelligence and Charisma
  potions as soon as you identify them.

### 5.3 The guild tour

Every guild raises a stat on your first visit. Visit all twelve as early as you can safely travel —
the boosts make everything after easier. Entry directions are from the shipped hint file and the PC
handbook.

| # | Guild | Raises | Door | How to get in |
| --- | --- | --- | --- | --- |
| 1 | **Dark Wizards' Guild** | Charm | 21–23N 34E | Just south of the City Square |
| 2 | **Thieves' Guild** | Skill | 34–37N 44–46E | NE of the Square, by Crimson Row; enter from the west. *Not* 44N 35E — see [§6.1](#61-city-map) |
| 3 | **Star Wizards' Guild** | Hit Points and Strength | 12N 28E | Through the Stellar Maze — see [§5.4](#54-the-stellar-maze-star-wizards-guild) |
| 4 | **Red Wizards' University** | Strength | 15–17N 48–51E | North from 13N 47E, east to 14N 48E, then north |
| 5 | **Assassins' Guild** | Hiding | 3N 56E | North from 2N 57E, then south from 4N 56E |
| 6 | **Physicians' Guild** | Hit Points | 15N 6E | Enter from the west. The game's map also marks a second doorway at 56–57N 33E (untested) |
| 7 | **Light Wizards' Guild** | Wisdom | 5N 3E | Enter from the west |
| 8 | **Green Wizards' Academy** | Stamina | 42–45N 11–14E (hint file: 43N 12E) | Enter from the north. The game's map also marks a second doorway at 44–45N 24–26E (untested) |
| 9 | **Blue Wizards' Guild** | Physical Speed | 48N 19E | Enter from the west. They also tell you your Speed |
| 10 | **Guild of Order** | Intelligence | 50N 58E | — |
| 11 | **Wizards of Law** | Wisdom | 50N 62E | — |
| 12 | **Wizards of Chaos** | Charm | 60N 51E | Enter from the east |

### 5.4 The Stellar Maze (Star Wizards' Guild)

Both Datasoft handbooks give the same route, and it checks out against the PC game's own location
data: it stays inside the region the game calls the *Stellar Maze* (10–18N 21–30E), passes Smiley's
Shop (16N 26E) exactly where the handbook says, and ends on the guild's door. **A compass is
mandatory.** Each "door" below is one square.

1. Start at **10N 21E**, at the end of the long hallway with doors down both sides. Do not go past the
   end of the hall.
2. Face **East**, go through **9** doors.
3. Face **North**, go through **4** doors.
4. Face **West**, **1** door.
5. Face **North**, **2** doors.
6. Face **West**, **2** doors — Smiley's Shop is now west of you.
7. Face **South**, **1** door.
8. Face **West**, **1** door — Smiley's Shop is now north of you.
9. Face **South**, **1** door.
10. Face **West**, **2** doors.
11. Face **North**, **2** doors.
12. Face **West**, **1** door.
13. Face **South**, **4** doors.
14. Face **East**, **5** doors — the fourth is a **secret door** — and you are inside the Star Wizards'
    Guild (12N 28E).

### 5.5 Joining a guild and learning spells (PC only)

Choose a guild by alignment first, because the windows barely overlap
([§7.7](#77-guild-membership-requirements)):

* **Good path** (alignment rising above 128): Light (144, level 5) → Law (152–208, level 6) → Order (176+,
  level 7). Physicians (128–244, level 6) take almost any non-evil character. Joining good guilds pushes
  alignment up further.
* **Neutral path**: Blue (120–192, level 4, Speed **40 or less**) and Star (120–176, level 5); Green
  (96–160, level 4) — but Green also has **maximums** on Intelligence and Wisdom (30) and Charm (40).
* **Evil path**: Thieves and Chaos (64–128, level 3), Red (48–127, level 4), Assassins (16–112, level 5),
  Dark (0–64, level 6). Joining them pushes alignment down.

Spells worth aiming for in The City ([§7.6](#76-spells)):

| Need | Spell (guild) |
| --- | --- |
| Never pay for food or water again | Curing Hunger, Curing Thirst (Green) |
| Healing in the field | Heal Minor Wounds (Thieves), Heal Moderate Wounds (Green), Heal Major Wounds (Law, Physicians, Order, Assassins) |
| Cure disease, poison and drunkenness without a healer | Purification, Removing Poison, Removing Alcohol (Physicians) |
| More treasure | Luck (Star) — Treasure-Finding for 12 hours |
| Fewer fights / easier escapes | Physical Speed (Light, Star, Thieves); Fear (Dark) |
| Shut down Trick- and Charm-proof foes | Confusion (Law, Chaos) |
| Weather control | Fair Weather (Order) stops rain; Heat (Red) warms; Stormy Weather (Blue, Chaos) |

### 5.6 Places you cannot (yet) enter

The City contains attractions meant for the later scenarios. They are **closed**. The PC game's
messages for them include `QUARANTINED! Please leave.`, `Closed by Order of the Palace.` and `Closed due
to Chapter VII of the Bankruptcy Laws.` (which message belongs to which building was not confirmed).

| Place | Where |
| --- | --- |
| The Palace | The walled block at 36–48N 53–63E; Palace Gates at 42N 54E and 43N 62E |
| The Arena | The block at 50–61N 7–25E; Arena Entrance squares at 52N 17E, 62N 17E, 56–57N 7E and 56N 26E |
| Maximum Casino | 35–37N 40–41E, just NE of the Square |
| House of Ill Repute | 36–38N 42–44E, on Crimson Row |
| Jack's Fitness Academy | 5N 55E |
| Dungeon Entrances | 61N 51E and 2N 60E |
| Acrinimiril's Gate | 37N 32E, north of the Square |
| The Floating Gate | 28N 36E, the centre of the City Square, where you arrive |

The PC handbook's only hints about the gates: *Acrinimiril's Gate* "plays an important part" in *The
Dungeon*, and the Floating Gate is listed under "Miscellaneous" with no further word.

### 5.7 Finishing The City

There is no ending screen. On the 8-bit machines a finished City character walked into *The Dungeon*;
on the PC that scenario does not exist (`CITY.EXE` looks for `DUNGEON.EXE`, and carries a `FILE NOT
FOUND!` message for exactly this case). Sensible personal goals:

1. All twelve first-visit guild boosts.
2. Membership of a guild that suits your alignment, with its key spells learned.
3. Gear that fits your Strength — the right weapon for the foe, a full suit of the heaviest armour you
   can carry, a shield, and clothes for every season.
4. A healthy, diversified bank balance and a stock of Protection and Treasure-Finding potions.
5. A level and hit-point total at which night, rain and Ghosts are no longer a threat.

**The Xebec riddle.** The handbook teases: who or what was Xebec, and how did it meet its demise? *"Look
in a good dictionary for a major clue."* A *xebec* is a small three-masted sailing ship — and you
arrived on one of a different kind.

---

## 6. Maps

### 6.1 City map

![Map of Xebec's Demise with known building locations](maps/AlternateReality/01-map-of-xebecs-demise-with-known-building-locations.svg)

*Provenance:* the building markers come from the coordinates in the hint file shipped with the game
(`alternate.txt`), drawn by this repository's trainer. They were cross-checked against the street map
inside `CITY.EXE`: **57 of the 60 markers** sit on squares the game itself marks as that kind of
building. The map shows doors only, not walls or streets. The same map with a built-in legend and hover
notes is at [`../AlternateRealityTrainer/docs/city-map.svg`](../AlternateRealityTrainer/docs/city-map.svg).

**Legend.** North is up and east is right; square 1N, 1E is the bottom-left corner; the faint grid lines
fall every 8 squares. Markers are lettered and colour-coded:

| Marker | Colour | Building |
| --- | --- | --- |
| **I** | green | Inn |
| **T** | amber | Tavern |
| **B** | blue | Bank |
| **S** | purple | Shop |
| **M** | brown | Smithy |
| **H** | crimson | Healer |
| **G** | teal | Guild |

**Corrections — the game's own data disagrees with the hint file in four places:**

| Marker on map | Correct location | Notes |
| --- | --- | --- |
| Guild at **44N 35E** | **Thieves' Guild at 35N 44E** (doors 34–37N 44–46E) | The hint file transposed it; the 8-bit and 16-bit handbooks both give 35N, 44E, and the game's own map has no guild at 44N 35E |
| Smithy at 35N 51E | Knight's Armorers at **36N 51E** | One square off |
| Shop at 9N 52E | Merchant's Grotto, doors at 9N 51E, 9N 53E and 10N 51–53E | Marker sits between two doorways |
| *(missing)* | **Dancing Nymph Tavern at 35N 42E** | The hint file lists 14 tavern squares but counts Mom's Bar twice and leaves this one out |

### 6.2 Directory of establishments

Every building's in-game name, read from `CITY.EXE`'s location table and matched to the squares where
its name appears on your status line. "Door" squares are where the game places the building's entrance.
Prices and entry notes are from the shipped hint file.

#### Inns (7)

| Inn | Door(s) | Notes |
| --- | --- | --- |
| Traveller's Inn | 26N 32E, 25N 32–33E | On the City Square. Prices high |
| Midnight Inn | 24N 32–34E, 23N 32E | Just south of the Square. Reasonable |
| Green Boar Inn | 20N 9–11E, 19N 9E | Reasonable |
| Royal Resort Inn | 4–5N 32E | Very expensive |
| Sleeping Dragon Inn | 7N 60–61E | **Cheap** |
| Lazy Griffin Inn | 52–53N 34E | Reasonable |
| Warrior's Retreat | 55N 29E | **Cheap** |

#### Taverns (14)

| Tavern | Door(s) | Notes |
| --- | --- | --- |
| Tail of the Dog Tavern | 30–31N 40E | On the Square's east side. Expensive |
| Black Devil Tavern | 20N 32–34E, 21N 32E | Reasonable, limited hours |
| Happy Hunter Rest Stop | 25N 8–11E | Reasonable, limited hours; enter from the south |
| Lost Tears Tavern | 13N 14E | Reasonable; special song at midnight |
| Screaming Siren Bar | 10N 45E | Reasonable |
| Flaming Dragon Tavern | 3N 61E | **Cheap** |
| Lusty Lloyds Tavern | 30–31N 61E | Reasonable; reach it from 32N 59E → 32N 60E, then south |
| Club Babylon | 34N 58E | Dues to join, expensive; enter from the north |
| Mom's Bar | 36N 6–7E | Reasonable |
| Misty Mountain Tavern | 55N 2E | Dues to join, limited hours |
| Lost Oasis | 63N 21E | **Cheapest.** Go north at 63N 2E, east along the top to 64N 21E, then south |
| Club (the handbook's "The Club") | 54–55N 34E | Dues to join, limited hours |
| Last Stop | 57N 53E | Reasonable; enter from the south or west |
| Dancing Nymph Tavern | 35N 42E | Not in the hint file; near the Maximum Casino |

#### Banks (3)

| Bank | Door | Hint-file verdict |
| --- | --- | --- |
| Granite Bank | 28N 39E | Lower interest, safe. On the City Square |
| First City Bank | 7N 31E | Higher interest, more likely to lose money |
| Gram's Gold Exchange | 62N 3E | Highest interest, riskiest. Enter from the south at 61N 2E (via Gold Alley) |

#### Shops (14 names, 15 locations)

| Shop | Door(s) | Notes |
| --- | --- | --- |
| Honest Trader | 25N 36E | South side of the City Square |
| Best Bargain Store | 31N 36E | North side of the City Square |
| Smiley's Shop | 16N 26E | Inside the Stellar Maze |
| Adventurer's Outfitters | 13N 4E | Enter going west from 15N 6E |
| Special Imports Store | 14N 1E | Enter going west from 15N 6E |
| Da Place! | 6N 20E and 62N 61E | Two branches |
| Merchant's Grotto | 9N 51E, 9N 53E, 10N 51–53E | |
| General Store | 19N 53–57E | |
| Pauline's Emporium | 37N 47–49E, 38N 47E | |
| Exclusive Outfitters | 44N 20–23E | |
| Rocky's Emporium | 38–41N 8–12E | Many doorways |
| Sunset Market | 56–57N 34E | |
| Betelgeuse Sales | 57N 38–39E | Enter from the north |
| Warrior's Supplies | 60N 27E | |

(`CITY.EXE` also contains the name *Trade Winds*, but no square of the city uses it.)

#### Smithies (4)

| Smithy | Door(s) | Notes |
| --- | --- | --- |
| Best Armorers | 28N 33E | West side of the City Square |
| Occum's Weaponsmiths | 33N 20E | Enter from the north |
| Sharp Weaponsmiths | 10N 55E, 11N 54–55E | |
| Knight's Armorers | 36N 51E | |

#### Healers (2)

| Healer | Door block | Notes |
| --- | --- | --- |
| One Way Soothers | 28–30N 29–31E | Beside the City Square |
| Alpha Omega Healers | 18–20N 4–6E | |

The hint file says healers tend to be open on **odd** hours.

#### Guilds (12)

See the table in [§5.3](#53-the-guild-tour).

### 6.3 Streets and districts

The status line tells you where you are (`You are on North Main Street.`). The named areas, with the
squares the game assigns to each:

| Name | Extent | |
| --- | --- | --- |
| City Square | 25–31N 32–40E | Your starting point; the Floating Gate is at its centre |
| North Main Street | 32–58N 35–37E | From the Square to the Northern Gate |
| South Main Street | 8–24N 31–37E | From the Square towards the Southern Gate |
| Northern Gate / Southern Gate | 58–64N / 1–10N, around 35–37E | |
| Western Gate | 27–29N 1–6E | |
| East Central Avenue | 27–29N 41–63E | East from the Square |
| West Central Avenue | 26–29N 6–31E | West from the Square |
| Royal Walkway | 41–46N 19–53E | Runs past the Palace |
| Stadium Way | 41–51N 16–18E | By the Arena |
| Griffin Road | 31–61N 2–5E | Down the west edge |
| West / East Xebec Lane | 62–63N, 4–33E / 39–63E | Along the north edge |
| Price Commons | 32–40N 18–33E | |
| Crimson Row | 36–40N 38–44E | Casino, House of Ill Repute, Thieves' Guild |
| Stellar Maze | 10–18N 21–30E | Leads to the Star Wizards' Guild |
| Gold Alley | 62–63N 2–3E | Leads to Gram's Gold Exchange |
| Street of Lights | 2–6N 2–5E | Near the Light Wizards' Guild |

Other squares read *an alley*, *a back alley*, *a side street*, *a cul-de-sac*, *an enclosed area*,
*an Alcove*, *a secret alley* or ***a secret passage***. Several of the hint file's odd approach
routes run through squares the game calls a secret passage — 14N 47–49E on the way into the Red
Wizards' University, and 31–33N 60E on the way into Lusty Lloyds Tavern — which explains those
roundabout routes.

### 6.4 Mapping tips

* The **vertical lines on the walls** mark square boundaries; counting them is how you track position
  (PC handbook). On average a square is about six of your steps, fewer if you are fast.
* The PC handbook's centre-spread map shows every wall and door — including one-way doors, secret
  doors, one-way secret doors and one-way walls — but names no buildings. Expect all of those in the
  city.
* Pause (**P**) while you draw.

---

## 7. Reference

### 7.1 Weapons

The game's own item list, in its order: **Stiletto, Dagger, Whip, Short Sword, Flail, Battle Axe, Sword,
Battle Hammer, Longsword, Magical Flamesword.**

* Smithies stock all of these except the Magical Flamesword, which is found, not bought.
* Monsters attack with many other things — switchblades, greatswords, spears, poisoned shuriken,
  strangling wires, a kris, warhammers — but those appear only in their attack messages; the game's item
  list has just the ten weapons above.
* No published numbers exist for weapon damage; the handbook says to judge by Strength, Skill and
  opponent.

### 7.2 Shields

**Small Shield, Shield, Spiked Shield, Tower Shield** and the **War Net** (listed with the shields).
All add parry chance, not armour. The 8-bit guidebook advises carrying a shield as your secondary.

### 7.3 Armour

Eleven materials. Plate/leather-type sets come as four pieces; the mail types come as three.

| Material | Pieces | Sold by smiths? |
| --- | --- | --- |
| Padded | Helmet, Breastplate, Gauntlets, Greaves | Yes |
| Leather | Helmet, Breastplate, Gauntlets, Greaves | Yes |
| Studded | Helmet, Breastplate, Gauntlets, Greaves | Yes |
| Ringmail | Hood, Coat, Leggings | Yes |
| Scalemail | Hood, Coat, Leggings | Yes |
| Splintmail | Hood, Coat, Leggings | Yes |
| Elfinmail | Hood, Coat, Leggings | No — not in the smiths' stock list |
| Chainmail | Hood, Coat, Leggings | Yes |
| Banded | Helmet, Breastplate, Gauntlets, Greaves | Yes |
| Crystal | Helmet, Breastplate, Gauntlets, Greaves | No — not in the smiths' stock list |
| Plated | Helmet, Breastplate, Gauntlets, Greaves | Yes |

Heavier materials (Plate heavier than Elfin Mail, per the handbook) protect more but load you down.

### 7.4 Clothing

Shops build clothing from a quality, a colour, a fabric and a garment:

| Part | Options |
| --- | --- |
| Quality | Cheap, Simple, Fine |
| Garment | Jerkin, Breechcloth, Toga, Robe, Cloak, Vest, Pants, Shirt, Dress, Blouse, Skirt, Socks, Scarf, Raincoat |
| Fabric | Linen, Wool, Silk, Cotton, Satin, **Fur-lined**, **Dragonskin** |
| Colour | Gray, Green, Gold, Orange, Red, Silver, Black, Brown, White, Purple, Plaid, Yellow, Blue, Pink, Striped, Maroon |

Fur-lined Cloak = warmest; Dragonskin Raincoat = driest; Fur-lined Raincoat = best all-rounder.

### 7.5 Potions

This is the **PC** table. It comes from the 16-bit handbook and matches `CITY.EXE`'s own potion data
for all 44 potions — colour, taste and sip rating. (Older tables, including the `alternate.txt` hint
file and the trainer's own potion list, are 8-bit tables and are wrong for the PC in several rows; the
PC has no "Beer" or "Cure" potion, for example.)

Sip: **Safe** · **Caution** · **Unsafe**.

| Colour | Taste | Sip | Potion | Effect |
| --- | --- | --- | --- | --- |
| Amber | Plain | Safe | Curing Poison | Cures poison |
| Amber | Sour | Caution | Spirits | Drunkenness |
| Black | Acidic | Safe | Invulnerability Fire | Better odds vs fire, 8 h |
| Black | Alkaline | Safe | Invulnerability Water | Better odds vs water, 8 h |
| Black | Bitter | Caution | Delusion | You see false changes to your stats; healer or Clear Vision cures |
| Black | Dry | Safe | Invulnerability Power | 8 h |
| Black | Plain | Safe | Invulnerability Sharp | 8 h |
| Black | Plain | Safe | Invulnerability Mental | 8 h |
| Black | Plain | Safe | **Fleetness** | Speed +1, permanent |
| Black | Salty | Safe | Invulnerability Air | 8 h |
| Black | Sour | **Unsafe** | Strong Poison | |
| Black | Sour | Safe | Invulnerability Earth | 8 h |
| Black | Sweet | Safe | Invulnerability Blunt | 8 h |
| Black | Sweet | Safe | Invulnerability Cleric | 8 h |
| Clear | Acidic | **Unsafe** | Acid | Damage; can kill at low hit points; does not linger |
| Clear | Acidic | Safe | Cleansing | Cures disease |
| Clear | Bitter | Safe | Unnoticeability | Fewer encounters |
| Clear | Dry | Safe | Mineral Water | Quenches thirst |
| Clear | Dry | Safe | Invisibility | Unseen by non-magical creatures |
| Clear | Plain | Safe | Water | Quenches thirst |
| Clear | Salty | Caution | Salt Water | Makes you thirsty |
| Green | Sour | Safe | Healing Minor Wounds | |
| Green | Sweet | **Unsafe** | Ugliness | Charm −2 |
| Orange | Plain | Caution | Inebriation | Drunkenness |
| Orange | Sour | Safe | **Protection +2** | Temporary armour, 90 min |
| Orange | Sweet | **Unsafe** | Dumbness | Intelligence −2 |
| Orange | Sweet | Safe | **Protection +1** | Temporary armour, 90 min |
| Red | Acidic | Caution | Vinegar | Makes you thirsty |
| Red | Bitter | Safe | **Strength** | Strength +1, permanent |
| Red | Dry | Caution | Wine | Drunkenness |
| Red | Sweet | **Unsafe** | Deadly Poison | |
| Red | Sweet | Safe | Fruit Juice | Quenches thirst |
| Red | Sweet | Safe | **Treasure-Finding** | Raises Treasure-Finding |
| Silver | Bitter | **Unsafe** | Weak Poison | |
| Silver | Bitter | Safe | **Intelligence** | Intelligence +1, permanent |
| Silver | Plain | Safe | Healing Major Wounds | |
| Silver | Sweet | Safe | **Charisma** | Charm +1, permanent |
| White | Alkaline | **Unsafe** | Poison | |
| White | Alkaline | Safe | Milk | Quenches thirst |
| White | Bitter | **Unsafe** | Slowness | Speed −2 |
| White | Salty | Safe | Healing All Wounds | |
| Yellow | Bitter | **Unsafe** | Noticeability | More encounters |
| Yellow | Dry | **Unsafe** | Weakness | Strength −2 |
| Yellow | Plain | Safe | Healing Wounds | |

**Identifying in one sip.** Where a colour and taste are shared, the sip rating settles it:

| You get… | and the sip says… | It is |
| --- | --- | --- |
| Red, sweet | Safe | Fruit Juice **or Treasure-Finding** — always drink it |
| Silver, bitter | Safe | Intelligence (+1) — drink it |
| Orange, sweet | Safe | Protection +1 — save it for a hard fight |
| Black, sour | Safe | Invulnerability Earth |
| Clear, acidic | Safe | Cleansing — keep it for disease |
| White, alkaline | Safe | Milk |
| Any of the above | Unsafe | The poison or curse twin — discard it |
| Black, plain | Safe | Invulnerability Sharp, Invulnerability Mental or Fleetness — all three are worth drinking |

### 7.6 Spells

PC only. From the 16-bit handbook; every name below also appears in `CITY.EXE`. Times are game time.
Some spells show slightly different names in the game (*The Fireball*, *The Ice Shield*, *Deflecting
Weapons*, *Healing Major Wounds*…).

**Stat spells (all time-limited)**

| Spell | Guilds | Effect |
| --- | --- | --- |
| Dexterity | Law, Thieves, Assassins | Skill +5 (90 min) |
| Endurance | Green | Doubles Stamina (2 days) |
| Glamour | Star | Charm +10 (90 min) |
| Intelligence | Order | Intelligence +5 (90 min) |
| Luck | Star | Raises Treasure-Finding (12 h) |
| Noticeability | Light, Thieves | More encounters (8 h) |
| Physical Speed | Light, Star, Thieves | Better chance to escape (30 min) |
| Stamina | Physicians | Stamina +5 (90 min) |
| Strength | Physicians, Law, Green | Strength +5 (90 min) |
| Wisdom | Order | Wisdom +5 (90 min) |

**Weather spells**

| Spell | Guilds | Effect |
| --- | --- | --- |
| Continual Light | Light, Order, Thieves, Red | Light for 12 h — works only in *The Dungeon* |
| Fair Weather | Order | Stops rain |
| Heat | Red | Warm weather |
| Stormy Weather | Blue, Chaos | Rain |

Weather spells last until the city's normal weather overrides them.

**Healing spells** (instant; no lasting immunity)

| Spell | Guilds | Effect |
| --- | --- | --- |
| Clear Vision | Light | Cures delusions |
| Curing Hunger | Green | Cures all hunger |
| Curing Thirst | Green | Cures all thirst |
| Heal Minor Wounds | Thieves | Up to 5 hit points |
| Heal Moderate Wounds | Green | Up to 8 hit points |
| Heal Major Wounds | Law, Physicians, Order, Assassins | Up to 16 hit points |
| Purification | Physicians | Cures all diseases |
| Removing Poison | Physicians | Cures all poisons |
| Removing Alcohol | Physicians | Cures drunkenness |

**Armour spells (45 minutes)**

| Spell | Guilds | Effect |
| --- | --- | --- |
| Deflect Weapons | Star | Turns aside many weapons |
| Energy Shield | Light | Against power weapons |
| Flame Shield | Red | Against ice weapons |
| Ice Shield | Blue | Against fire weapons |
| Force Field | Physicians | Magical armour |
| Iron Flesh | Order | Magical armour |
| Stone Flesh | Green | Magical armour |

**Weapon spells**

| Spell | Guilds | Effect |
| --- | --- | --- |
| Blindness | Light, Dark, Assassins | Lowers the enemy's Skill |
| Confusion | Law, Chaos | Enemy's Intelligence to 0 (you then cannot Trick or Charm it) |
| Fear | Dark | Enemy tries to run |
| Fireball | Star, Red | Fire damage — best against "fire-damageable" creatures |
| Flame | Red | Fire damage |
| Hotfoot | Red | Fire damage |
| Imprisonment | Law | Lowers the enemy's Speed |
| Inflict Moderate Wounds | Chaos | Moderate damage |
| Inflict Serious Wounds | Dark, Assassins | Major damage |
| Numbness | Blue | Lowers the enemy's Skill and Speed |
| Paralysis | Dark, Chaos, Assassins | Enemy cannot move for 3 turns |
| Poisoning | Chaos, Assassins | Enemy loses hit points every 20 minutes |
| Slowness | Blue, Chaos | Hinders the enemy's escape |
| Water Hammer | Blue | Major damage |

The handbook's only firm advice on which spell beats which creature: a spell is the best way to kill a
Ghost.

### 7.7 Guild membership requirements

From the PC handbook, ordered from most moral to most evil. Stats are minimums; "a–b" gives a minimum
and maximum; otherwise the maximum is 255. Alignment is the hidden 0–255 score (you start at 128).

| Guild | STR | INT | WIS | SKL | STA | CHA | Speed | Alignment | Level | First-visit raise |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Order | 20 | 28 | 0 | 25 | 24 | 26 | 16 | 176+ | 7 | INT |
| Law | 18 | 26 | 26 | 22 | 20 | 24 | 15 | 152–208 | 6 | WIS |
| Light | 10 | 24 | 22 | 18 | 10 | 20 | 18 | 144+ | 5 | WIS |
| Physicians | 10 | 26 | 24 | 26 | 23 | 20 | 15 | 128–244 | 6 | Hit Points |
| Blue | 0 | 0 | 15 | 0 | 0 | 15 | 0–40 | 120–192 | 4 | Speed |
| Star | 18 | 26 | 24 | 24 | 20 | 22 | 17 | 120–176 | 5 | STR + Hit Points |
| Green | 26 | 15–30 | 15–30 | 22 | 24 | 18–40 | 17 | 96–160 | 4 | STA |
| Thieves | 20 | 20 | 0 | 24 | 18 | 15 | 18 | 64–128 | 3 | SKL |
| Chaos | 15 | 15 | 23 | 15 | 23 | 25 | 15 | 64–128 | 3 | CHA |
| Red | 15 | 22 | 18 | 24 | 15 | 23 | 18 | 48–127 | 4 | STR |
| Assassins | 25 | 25 | 18 | 26 | 24 | 22 | 18 | 16–112 | 5 | Hiding |
| Dark | 25 | 25 | 23 | 21 | 23 | 19 | 19 | 0–64 | 6 | CHA |

### 7.8 Creatures

The PC game's full roster of 47 creatures, in the game's own order (the group labels are this guide's).
Alignment notes are from the handbooks: **only the 18 creatures marked Evil may be attacked first, tricked or charmed without
hurting your alignment.**

| Group | Creatures | Alignment |
| --- | --- | --- |
| Robbers | Mugger, Cutthroat, Thief, Robber, Brigand, Master Thief | Neutral (Thieves and Cutthroats named as neutral) |
| Fighters | Fighter, Swordsman, Warrior, Gladiator, Knight, Weaponmaster, Champion | Not evil — let them strike first |
| Townsfolk | Pauper, Courier, Commoner, Merchant, Guard, Nobleman | Not evil. The handbook says gifts to "the Poor" raise alignment — presumably Paupers |
| The Arch-Mage's people | Apprentice, Acolyte, Novice, Wizard, Mage, Arch-Mage | **Lawful** — killing them is "bad news" unless they attack first |
| Killers | **Assassin** | **Evil** |
| Humanoids | **Gnoll**, **Goblin**, **Orc**, **Troll**; Hobbit, Dwarf, Giant | Gnoll, Goblin, Orc, Troll **Evil**; Hobbit, Dwarf, Giant **Good** |
| Beasts | Small Dragon, **Nightstalker**, **Giant Rat**, **Wolf** | Dragons are **not** evil; the other three **Evil** |
| Molds and slimes | **Brown Mold**, **Black Slime** | **Evil**; disease carriers |
| Undead and spirits | **Skeleton**, **Zombie**, **Ghoul**, **Wraith**, **Specter**, **Ghost** | **Evil** |
| Little devils | **Gremlin**, **Imp** | **Evil** |

Notable dangers:

| Creature | Threat | Counter |
| --- | --- | --- |
| Ghost | Bone-Chilling Touch: **permanent** Strength loss | Avoid early. A spell is the best weapon; Trick or Charm may work; the Flamesword is somewhat effective. The only defence against the touch is having Invulnerability **Power, Mental and Cleric** all active |
| Wraith | Drains attributes (this repository's testing saw one attribute's current and maximum taken to 0) | Avoid early |
| Black Slime | "Slimed!" — 10 hit points lost at a time until cured | Healer, fast |
| Giant Rat, Brown Mold | Disease, surfacing days later | Healer, Cleansing potion, Purification spell |
| Assassin | Critical blows (8-bit handbook: can kill outright at any level) | Avoid until strong |
| Thieves, Muggers | Steal coin and items | Bank your money; do not Leave (8-bit advice) |

Ghosts and Wizards are the creatures most likely to carry potions on the PC.

### 7.9 Healer services

| Menu | Options |
| --- | --- |
| 1) Heal | Minor Wounds · Wounds · Major Wounds |
| 2) Cleanse | Cleanse Poisons · Cure Diseases · Remove Alcohol |
| 3) Remove delusions | Restore Clarity |
| 4) Diagnose | Check for disease |

Prices climb with each visit and reset after 24 hours away. Sometimes you are told `It looks as though
the Healer is not here.` — come back later.

### 7.10 Calendar

| # | Month | # | Month |
| --- | --- | --- | --- |
| 1 | Rebirth | 7 | Harvest |
| 2 | Awakening | 8 | Final Reaping |
| 3 | Winds | 9 | The Fall |
| 4 | Rains | 10 | Darkness |
| 5 | Sowings | 11 | Cold Winds |
| 6 | First Fruits | 12 | Lights |

---

## 8. Tips & strategy

**Surviving**

* Save after every good thing that happens, and keep a backup copy of the character files
  ([§9.3](#93-save-and-file-tricks)). Nothing else in the game undoes death.
* Travel by day and in dry weather until you have levels, armour and a healer budget.
* Step out of buildings carefully — doorways are ambush points.
* Check your inventory inside an inn, tavern or shop, not on the street: the clock keeps running and you
  can be surprised.
* Eat and drink before the banners turn serious; hunger and thirst slow you, and slowness gets you
  caught.
* Dress for the weather. A Fur-lined Raincoat is the one garment that never hurts.
* Do not carry more than you need. Excess coin, gems and spare armour make you weary sooner.

**Fighting**

* Open only on the 18 evil creatures. Against everything else let it strike first, and never Trick or
  Charm it.
* Trick and Charm are excellent against evil creatures — they cost no alignment there. Trick needs
  Intelligence; Charm needs Charm. The hint file recommends tricking disease carriers if your
  Intelligence is high, so you never trade blows with them.
* Lunge only when the creature is nearly dead or you are well armoured.
* Run from Ghosts and Wraiths until you can fight with spells.

**Money**

* Haggle freely — the only cost is that shop's goodwill.
* Sell gems at more than one bank; prices differ greatly. Ask for the appraisal by choosing to sell —
  it is free that way.
* Read **Examine Bank's Books** before choosing an account, and spread large sums across banks.
* Bank jobs pay best; any job helps alignment.

**Growing**

* First-visit guild raises are free — get all twelve.
* Decide early whether you are going Good or Evil, because the guild alignment windows are narrow
  and alignment is slow to raise.
* Green Wizards (Curing Hunger/Thirst) or Physicians (cures) take most of the upkeep out of the game.

**Common mistakes**

* Treating 8-bit advice as gospel: on the PC, clothing matters, guilds can be joined, and the potion
  table is different.
* Equipping an unknown weapon without considering curses. On the PC a curse sticks to **you** once you
  use a cursed item, and only a guild can lift it. (The 8-bit habit of readying new weapons as your
  secondary first may still be worth keeping, but there is no PC source saying it protects you.)
* Staying in a tavern or bank until closing. The 8-bit handbook warns: "Never stay in any Tavern
  past closing time". It says your character can then never enter *any* tavern again, and "this goes
  for Banks, also". Whether the PC version does the same is unconfirmed. The PC program does contain
  two "closed" notices, *Closed by Order of the Palace* and *Closed due to Chapter VII of the
  Bankruptcy Laws*. What triggers them was not traced, so don't read them as proof either way. Leave
  before closing anyway.

---

## 9. Cheats & exploits (no trainer needed)

Tags: **[Verified]** = confirmed by two independent sources, or by this repository's own analysis of the
PC program; **[Reported]** = a single source, with any platform caveat stated.

### 9.1 Built-in cheat codes, debug modes and launch switches

* **No cheat codes are known for the PC version.** None of the sources consulted lists one, and the
  game's text contains no cheat prompt.
* **Leftover debugger — not usable.** `CITY.EXE` contains `Welcome to the AR debugger!` and a debug panel
  that prints ` PSTACKPTR=` and some character values **[Verified]** (this repository's reverse
  engineering; the strings are in the shipped program). No key or switch that opens it has been found,
  so as far as anyone knows it cannot be reached.
* **Launch switches.** `CITY 0` (CGA) and `CITY 1` (EGA) skip the `AR.EXE` launcher **[Verified]** (the
  game's own usage message). There are no difficulty or cheat switches.
* **Temporary characters.** **T** at the title screen makes a throwaway character for practice or
  scouting **[Verified]** (game text). It cannot be saved or taken to another scenario.

### 9.2 Gameplay exploits and bugs

* **Free stats from every guild.** The first visit to each of the twelve guilds raises a stat whether or
  not you can join, at no cost **[Verified]** (16-bit and 8-bit handbooks; the PC program's guild
  messages, e.g. *"Master Thieves show you techniques that improve your skill"*). Route in
  [§5.3](#53-the-guild-tour).
* **Play poor in a friendly tavern.** Buy rounds to make friends in a tavern; later, when you are
  hungry, thirsty and broke, they feed you free **[Verified]** (8-bit handbook; 16-bit handbook; the PC
  game's `Friend, you look hungry. Let me get you some food.` / `On the house.` lines). The 16-bit
  handbook adds the trick: **drop all your money just outside the tavern door, then go in "pretending to
  be needy"**, and pick it up again afterwards **[Reported]** (16-bit handbook only — it calls this "a
  minor chance", since the money lies unguarded in the street).
* **A watch for five silver.** Offer a **Merchant** you meet in the street five silver pieces and he may
  give you a watch in exchange **[Verified]** (16-bit handbook; the PC game contains *"The merchant gives
  you a … watch."*). The same message exists for a compass.
* **Trick and Charm the evil 18 without penalty.** Both are "evil acts", but using them on the 18 evil
  creatures costs no alignment **[Verified]** (16-bit and 8-bit handbooks). The CRPG Addict's Atari game
  found that a successful Trick or Charm kills the creature outright, which made them the best early
  weapon for an unarmed character **[Reported]** (Atari 8-bit; not confirmed on the PC).
* **Healer price reset.** Healers raise prices with each visit, but stay away from **all** healers for 24
  hours and prices return to normal **[Verified]** (16-bit and 8-bit handbooks).
* **Bank-shop your gems.** Different banks offer very different prices for the same gem or jewel, and
  one may call it worthless while another pays well **[Verified]** (16-bit handbook; 8-bit guidebook).
  Appraisal is free when you are selling **[Verified]** (PC game text).
* **Haggling has no moral cost.** Insulting offers anger only the shop concerned and never affect
  alignment **[Verified]** (16-bit and 8-bit handbooks).
* **Try the guild again tomorrow.** A guild that is "not accepting applications" may accept you the next
  day **[Verified]** (16-bit handbook; PC game text).
* **Spells replace upkeep (PC only).** Curing Hunger and Curing Thirst (Green Wizards) and the
  Physicians' cures remove the need to buy food, water and healing **[Verified]** (16-bit handbook; the
  spell names are in the PC program; Wikipedia confirms the 8-bit versions lacked guild joining).
* **Bank-failure bug — Atari only, so far as is known.** A cheat-site tip says that on the Atari, banks
  keep calculating interest *and failures* for months after Year One because of a missing check, and
  advises withdrawing everything in the month of Lights **[Reported]** (Cheatbook, Atari; not confirmed
  on the PC). The 8-bit handbook separately warns that failures become much more frequent after Year Two
  **[Reported]** (8-bit).
* **Theft on disengage.** Thieves and Muggers rob you when you try to **Leave** (8-bit handbook); the same
  Cheatbook tip says almost any creature may **[Reported]** (8-bit sources). The PC game does have
  creatures that take items and flee.

**Commonly cited "Alternate Reality" tricks that do not apply here:**

* *The Devourer* is not in The City — no such creature exists in the PC game's creature list.
* *The Floating Gate* has no known use in The City; both handbooks only list it as a landmark.
* 8-bit potion lore (Beer, "Cure", Amber-Plain poison, White-Alkaline "Healing") does not match the PC
  potion table.
* "You cannot join guilds in The City" is true only of the 8-bit versions.

### 9.3 Save and file tricks

* **Re-roll at the portal.** Attributes freeze as you step through the portal. If the numbers are poor,
  do not save; start a new character again. If they are good, **save immediately and back them up**
  before playing **[Verified]** (16-bit handbook; 8-bit guidebook).
* **Back up your character files — the PC version of a backup disk.** A character is three plain files
  in the game directory: `ARCNAME` (the roster), `ARCCD`*nn* and `ARCSP`*nn* (*nn* = roster slot
  `00`–`07`). The game writes them **only when you press S**. Copy all three to another folder after any
  good session; copy them back to undo a death or a disaster **[Verified]** (16-bit handbook: a backup is
  "the only way … of resurrecting" a dead character; this repository's analysis of the PC save files).
  Do not mix an `ARCCD` file from one backup with an `ARCSP` file from another.
* **Level-up gamble.** Back up just before a level-up, and if the random stat gains disappoint, restore
  and earn the level again **[Reported]** (`alternate.txt` hint file). The 16-bit handbook, which
  covers the PC, confirms the gains are random: stats "may move up one point each time you go up a
  level". No PC player report of the reload itself was found in the second research pass.
* **Potion gamble.** Save while carrying unopened potions, back up, then open them; restore if you got
  junk **[Reported]**. The source is `alternate.txt` plus the 8-bit handbook, which says "The Potions
  will be different each time you load your Character". This is not confirmed on the PC, and the
  16-bit handbook does not repeat it.
* **Pause.** **P** stops the clock, the weather and the monsters — use it while mapping, planning, or
  reading this guide **[Verified]** (game text; both handbooks).
* **DOSBox speed.** Do not raise `cycles` to hurry things along: the game runs in real time and an
  encounter gives you only seconds to choose. Pausing is the better tool. There is no difficulty setting.
* **Copy protection.** The PC release has none, so there is nothing to answer.

For direct memory/save editing, see the [Alternate Reality trainer](../AlternateRealityTrainer/README.md).

---

## 10. Sources

**This repository**

* `CITY.EXE` and `AR.EXE` from the IBM PC release (the copy the trainer was built against). All menu
  text, condition banners, the twelve months, the creature list, the item and clothing names, the spell
  names, the building names and their squares, and the potion colour/taste/sip data quoted in this guide
  were read from the program itself. None of the game's data is reproduced beyond names and coordinates.
* [Alternate Reality trainer — reverse-engineering notes](../AlternateRealityTrainer/docs/ReverseEngineering.md)
  (file formats, live tests, the decoded street map, the location-ID → building-name table at `CITY.EXE`
  file offset `0x21C6C`, the debugger strings, the absence of copy protection).
* [Alternate Reality trainer — strategy guide](../AlternateRealityTrainer/docs/StrategyGuide.md) and
  [city map](../AlternateRealityTrainer/docs/city-map.svg).
* `alternate.txt`, a hint file distributed with this copy of the game. It is a scene-edited text derived
  from 8-bit material; its coordinates and approach routes are good (with the corrections in
  [§6.1](#61-city-map)), its potion table is not valid for the PC.

**Datasoft documentation**

* *The Official Adventurer's Survival Handbook to The City* — the 16-bit edition "for Atari ST, Apple
  Macintosh, and IBM PC computers" (written by Mathi B. Tremblay, edited by Thomas J. Clement). The main
  source for PC mechanics: <https://mocagh.org/datasoft/arcity-hintbook.pdf>
* The 8-bit *Adventurer's Survival Handbook* (Commodore 64/128, Apple II, Atari) — transcription:
  <http://eobet.com/alternate-reality/docs/city_cluebook.html>
* *Guidebook to Alternate Reality: The City* — transcription:
  <http://www.eobet.com/alternate-reality/docs/city_guidebook.html>
* Museum of Computer Adventure Game History, document index:
  <https://www.mocagh.org/loadpage.php?getgame=arcity>

**Other**

* Wikipedia, *Alternate Reality: The City* (platforms; 8-bit versions lacked guild joining):
  <https://en.wikipedia.org/wiki/Alternate_Reality:_The_City>
* Wikipedia, *Alternate Reality: The Dungeon* (released 1987 for Atari 8-bit, Apple II and C64 only):
  <https://en.wikipedia.org/wiki/Alternate_Reality:_The_Dungeon>
* The CRPG Addict, "Revisiting: Alternate Reality: The City (1985)" (Atari 8-bit play; Trick/Charm,
  potions, save-scumming): <https://crpgaddict.blogspot.com/2016/02/revisiting-alternate-reality-city-1985.html>
* Cheatbook-DataBase, *Alternate Reality: The City* (one user tip, Atari; bank bug, hidden stats):
  <https://www.cheatbook.de/files/alterrc.htm>

**Second research pass**

* `CITY.EXE` again: the routine that totals your purse in coppers (gold × 100, silver × 10), and the
  two "closed" notices quoted in section 8.
* The 8-bit handbook transcription (eobet.com, above) was re-read for the exact closing-time and
  potion-reload wording.
* Two web searches, one for the closing-time / "Closed by Order of the Palace" rule and one for the
  coin exchange rate, returned nothing about this game. The 8-bit closing-time rule and both reload
  tricks are therefore still unconfirmed on the PC.

**Confidence legend**

| Mark | Meaning |
| --- | --- |
| **[Verified]** | Two independent sources agree, or the fact was read from the PC program by this repository |
| **[Reported]** | One source only; platform noted where it is not the PC |
| "(8-bit)" / "8-bit handbook" | Comes from Atari / C64 / Apple material and may not hold on the PC |
| "untested" | Present in the game's data but not tried in play |
