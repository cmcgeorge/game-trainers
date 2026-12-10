# Keef the Thief: A Boy and His Lockpick — Clue Book & Strategy Guide

*Naughty Dog (Andy Gavin & Jason Rubin) / Electronic Arts, 1989 · Covers: IBM PC DOS version 1.0 (`KF.EXE`, PC port by Vijay Pande & Alex Hinds) under DOSBox / DOSBox-X. Amiga and Apple IIGS differences are noted where known.*

> **Spoiler levels.** Sections 1–4 are spoiler-light. Section 5 (Walkthrough), section 6 and the artifact and treasure tables in section 7 are full spoilers.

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

**Premise.** Keef is a wisecracking young thief in **Same Mercon**, the jewelled city of the
**Tri-City Area**.

Centuries ago the God-King **Telloc** ruled the world for 666 years from his palace at Tel Empor.
His power came from an idol he forged out of six essences of power. After he fell, the idol was
broken up and scattered. Now the **Magician King** of the northern fortress **Tel Hande** is
gathering the pieces to make himself Emperor.

**Win condition.** Collect the **six artifacts** before he does:
- Arm of Wealth
- Arm of Love
- Gem of Wisdom
- Plate of Strength
- Artifact of Mem
- Globe of Power

Then destroy Telloc's skull and perform **"the gathering"**: cast the spell **Elmus Pastus** in
Telloc's hidden laboratory. Keef becomes the new God-King, and you can keep playing after the
ending.

**What kind of game.** A comedic first-person RPG built on three things:
- **Thievery**: picking locks, disarming traps, stealing from shops and burgling houses.
- **Real-time combat** against groups of monsters.
- **A reagent-mixing magic system.** Spells are recipes you work out from riddles in books.

Almost every line of text is a joke.

**Versions.**

| Platform | Release | Notes |
|---|---|---|
| Apple IIGS | Oct 1989 | The original design platform |
| Amiga | Oct 1989 | Its art files reportedly contain an uncensored barmaid |
| IBM PC (DOS) | Nov 1989 | Supports CGA, EGA, Tandy and VGA graphics, and PC speaker, AdLib, CMS, MT-32 or Tandy sound |

**Running it today.**
- The game is not sold on GOG or Steam. The Internet Archive hosts a playable DOS copy.
- In DOSBox, start the game with `KF.EXE` and give it your hardware on the command line (section
  3.1).
- **Copy protection.** At start-up you must win "Three Card Santi" twice. The manual names it
  that; the screen title in the DOS executable is "The Great Game". The game deals three cards,
  and the manual's dark-red centre pages tell you the fourth. The full answer key is in section
  9.3.

---

## 2. Getting started

### 2.1 Your character

There is no character creation. **New Game** rolls a fresh Keef:

| Value | Roll |
|---|---|
| Attributes and thief skills | 15–19 each |
| Gold | 100–109 |
| Nutrition, Sobriety and Sleep meters | 100 % |
| Maximum Hit Points | Your Constitution |
| Maximum Magic Points | Your Wisdom |

Because the roll is random, you can start new games until you get one you like (section 9.3).

### 2.2 The first hour

1. **Get a weapon.** You start in the jungle with bare hands. **Search** where you stand and take
   a **tree branch**. It is a club.
2. **Go south twice** to reach **Same Mercon**. You arrive at the square inside **The Open Gate**.
3. **Talk to everybody** and **ask about every topic**. The barflies, shopkeepers and wanderers
   give almost all the clues. Use **Show** to sell things (section 4.6).
4. **Buy thief gear.** The shifty dealer in **Weapons R Us** sells lock picks, flint and steel,
   rope, a knife and oil.
5. **Start stealing small.**
   - Reagents from **Nick's Herb Shop**, one at a time.
   - Books and scrolls from his **Book Store**.
   - **Read every book.** They hold the spell recipes and most of the plot.
6. **Burgle the rich houses** on Tel Road, Mem Drive and Marble Street. Wait until the patrol
   guard passes, then go in quickly. Sell the loot to the **Collector** and the **Merchant** at the
   **Pink Dragon**.
7. **Save after every success** (section 9.3). There is only one save slot.

---

## 3. Controls

### 3.1 Starting the DOS game

`KF.EXE` takes hardware keywords on its command line. The shipped launcher is `KEEF.BAT`, which
runs:

```
kf vga mouse adlib single
```

| Keyword | Meaning |
|---|---|
| `vga`, `ega`, `cga`, `tga` | Graphics card. `tga` is Tandy. |
| `adlib`, `mt32`, `cms`, `tandy`, `ibmpc` | Sound device. `ibmpc` is the PC speaker. |
| `mouse` | Use the mouse |
| `single` | Single floppy drive (fewer disk-swap prompts) |

Use a graphics keyword whose art files you actually have:
- `.VG2` files are VGA art; `.EG2` and `.CG2` are EGA and CGA.
- Some distributed copies contain only the VGA set.

### 3.2 Menus and commands

The game is **mouse-and-menu driven**.

| Menu / panel | Contents |
|---|---|
| **File** | About Keef, About Sound, About NDI, **Load**, **Save**, **New Game**, **Music** (toggle), **Fewer** (fewer random monsters), **Easier** (easier random monsters), **Quit** |
| **Status** | Strength, Speed, Constitution, Wisdom, Luck, Charisma, and the Health, Nutrition, Sobriety and Sleep meters, plus Gold, Magic Points, Experience and Level |
| **Abilities** | Disarming, Stealing, Unlocking, lock picks and flints left, and weapon strength / speed / range and armour strength / speed |
| **Inventory** | Weapons, Armor, Spells, Reagents, Artifacts, Items, Books |
| **Score** | Treasure, Magic, Thieving, Quest, Experience, and the total |
| **Sleep** | Sleep where you are. Outdoors this invites an ambush. |

The **action buttons** are:

| Button | Action |
|---|---|
| Look | Look around |
| Search | Search the area |
| Get | Pick something up |
| Enter | Go into a building |
| Talk | Talk to someone |
| Ask | Ask about a topic |
| Show | Offer an item for sale |
| Haggle | Bargain over a price |
| Buy | Buy something |
| Steal | Steal from a person or a display |
| Remove | Disarm a trap |
| Lock | Pick a lock |
| Use | Use, wear or wield an item; read a book |
| Other | Throw something, say a word, shoot a ranged weapon |
| Fight | Start a fight |
| Run | Flee a fight |
| Cast | Cast a spell |
| Mix | Mix a spell |
| Map | Show the map |
| Cancel | Cancel |

Every action button has a **letter key** too.

### 3.3 Keys

The keys below were checked against the DOS program's own keyboard handler in `KF.EXE` (this
repository's decompilation) **[Verified]**, unless a row says otherwise. Where the Apple IIGS or
Amiga cards add something the DOS code does not show, the row says so.

| Key | Action |
|---|---|
| Arrow keys | Move and turn (the four sides of the on-screen "Movement Sword") |
| `+`, `=` or **PgUp** | Go **up** (stairs, ladders, the Mem Santi lift) |
| `-`, `_` or **PgDn** | Go **down** |
| Space | Turn the page when a list has more than seven entries. On the **Mix** screen, Space steps to the next of the four magic shapes, skipping any the game marks as unavailable (presumably the ones whose scroll you have not read). Apple IIGS card: also attack in combat |
| 1–7 | Pick an entry in the text area, counting top to bottom, left to right |
| Letters (either case) | Press the action button whose letter is shown. The letters come from the game's data. The Amiga card lists A Ask, B Buy, C Cast, E Enter, F Fight, G Get, H Haggle or Search, L Lock or Look, M Mix, O Other, P Map, R Remove or Run, S Show or Steal, T Talk, U Use, Esc Cancel. One letter never means two buttons at the same moment **[Reported — Amiga card; the DOS letters are stored as data and were not read out]** |
| Up / Down, then **Q** | In a highlighted list, move the highlight and select it |
| W, A, S, R, T, I | In the inventory list: jump to Weapons, Armor, Spells, Reagents, arTifacts, Items. The six keys are in the code; that they map to these pages follows from the menu order **[Inferred]** |
| Return / Esc | OK / Cancel in dialogs **[Reported — Apple IIGS and Amiga cards]** |
| After **Cast**, first letter of a spell | "Qwik-Cast" **[Reported — Apple IIGS card]** |
| **Mix** screen letters | **D** Dragon's Drool, **P** Peppermint Sprigs, **T** Scorpion Tail, **S** Skunk Juice, **O** Eye of Owl, **H** Rhino Horn, **G** Glow Grass, **W** Wart Weed, **K** Kiki Root, **B** Black Pearl, **R** Narcissus Root, **E** Phoenix Egg. Read from the DOS reagent table; either case works |

---

## 4. How the game works

### 4.1 Attributes, skills and meters

**Attributes:**

| Attribute | Use |
|---|---|
| Strength | Melee damage |
| Speed | Who strikes first. Heavy armour lowers it. |
| Constitution | Your **maximum Hit Points** |
| Wisdom | Your **maximum Magic Points** |
| Luck | A modifier on random checks |
| Charisma | Prices and reactions |

**Thief skills:**

| Skill | Use |
|---|---|
| Disarming | Removing traps |
| Stealing | Pilfering without being caught |
| Unlocking | Picking locks |

**Survival meters** (0–100 %):
- **Nutrition.** At 0 you starve.
- **Sobriety.** Drunk Keef bumbles ("stay away from open flames").
- **Sleep.** An exhausted Keef hurts himself and fumbles traps.

**Growth.** Skills improve with use. Winning fights gives experience, and a level-up raises your
attributes. Attributes cap at **100**, and the level caps at **24**. Each of the six artifacts sets
one attribute to 100 % when you get it. Gold caps at **9,999**.

### 4.2 Thievery

**Unlocking (Lock):**
- Every failed attempt wears your **lock pick** down. The warnings escalate from "attempt is
  fouled", to "go buy a new one", to the pick hurting you.
- Carry spares.
- The spell **Dranus Liqus** opens any door with no chance of failure.

**Disarming (Remove):**
1. Choose a method from a long menu, such as "Using knife to jam spikes" or "Squirting oil into
   cracks".
2. A correct method with enough skill disarms the trap.
3. A wrong method hurts you, or kills you outright.

- "You're doing it totally wrong! Try something different" means the method is wrong.
- "I hope you will forgive this trap for killing you. Just business, nothing personal" reportedly
  means the **right method with too little skill, Health or Sleep**. Reload, rest, and try the same
  method again.
- **Always disarm before you take the loot.**

**Stealing (Steal):**
- You can steal from shop displays (meals, rooms, reagents, scrolls, horses) and from people.
- If you fail in a shop, a guard comes for you.
- Same Mercon's streets are **patrolled**. Burgle a house just after the guard walks off-screen,
  and be quick.

**Searching (Search)** finds hidden doors, scrolls, weapons and gold. Search everywhere,
especially in dungeons. **Huvius Vacuumus** finds things your own searching misses.

### 4.3 Combat

- Fights are **real-time** and first person, against groups. Press **Space** (or click) to swing.
- A **triangle under the enemy** shows its condition, from white (healthy) to brown (nearly dead).
- **Run** can be tried **once per fight**, and **never** in a fight you started.
- Use **ranged weapons** (bows, crossbow, bola, throwing dagger, sling) to "Shoot … with distance
  weapon" before a fight starts. The Tel Hande crossbowmen must be shot from cover.
- **Hide behind obstacles** to catch your breath.
- **A failed cast drains all your current Magic Points**, so don't gamble a big spell in a pinch.

### 4.4 Magic: reagents, elements and the four orders

Every spell is a **recipe**: 1–3 reagents burned inside one of **four magic shapes**. You can only
use a shape after you have read its **scroll**. Each reagent stands for an **element**, and the
riddles in the in-game books tell you which.

| Reagent | Element | Book riddle (paraphrased) |
|---|---|---|
| Narcissus Root | SELF | the flower named for a Greek boy |
| Peppermint Sprigs | HEALING | the garden plant that masks bad tastes |
| Glow Grass | LIGHT | plants that pierce the darkness |
| Dragon's Drool | FIRE | beasts of fire and flame |
| Scorpion Tail | HATRED | the weapon of the deadly desert beast |
| Eye of Owl | SIGHT | the bird that sees best at night |
| Black Pearl | FOCUS | something especially dark and dense |
| Wart Weed | POWER | an "invasion of the body" |
| Kiki Root | MAGNIFICATION | the reagent that grows underground |
| Skunk Juice | PROTECTION | the animal everyone runs from |
| Rhino Horn | OPENING | the beast that ploughs through any door |
| Phoenix Egg | INFINITE | the bird reborn from its ashes |

**The four orders:**

| Order (shape) | Scroll | On the Mix screen |
|---|---|---|
| Circle of Perfect Unity | Scroll of Unity | the circle with the **flame** |
| Pyramid of Directed Power | Scroll of Power | the **triangle** in the circle |
| Cube of Irresistible Force | Scroll of Force | the **square** in the circle |
| Pentagram of Infinite Conveyance | Scroll of Infinity | the **star** in the circle |

**How to cast:**
1. **Mix.** Pick the reagents, check the correct shape is selected, and ignite them. A purple flash
   means success; anything else "fizzles".
2. **Cast** the spell, or Qwik-Cast it in combat.

Spells cost Magic Points. Sleeping, or simply not casting, restores them. The full recipe list is in
section 7.1.

**Experiment.** The books invite you to find unrecorded spells in every order. The game has 26
spells in all, and the books document only 18.

### 4.5 Health, food, sleep and drink

| Need | How to meet it |
|---|---|
| **Health** | Walk the streets of Same Mercon: Health regenerates as you walk. Or sleep, buy a heal at the **Black Cross**, or cast Bandus Aidus or Takus Tylenus. |
| **Food** | Buy or steal a **Good meal** at the Drunk'n Dragon. Al Handratta also sells food. |
| **Sleep** | Rent (or steal) a **Room for the night** at the Drunk'n Dragon. Sleeping outdoors is free but invites an **ambush**. |
| **Drink** | Optional. Too much hurts your performance, and the **Death Drink** lives up to its name. |

### 4.6 Money and selling

- **There is no "Sell" button.** While talking to someone, use **Show** to offer them an item.
  - You can only sell weapons, armour, spells, reagents and artifacts this way.
  - Shops won't take stolen merchandise.
  - The **Collector** at the Pink Dragon buys antiques listed in her own book, which you can buy at
    the Book Store.
  - The **Merchant** trades rare items.
- **Haggle** works once per store. You must sleep at an inn before you can haggle there again, and
  it can backfire.
- Gold caps at **9,999**.

### 4.7 Score

There are five categories: Treasure, Magic, Thieving, Quest and Experience. The **Total** is the
average of the five.

---

## 5. Walkthrough

> **Full spoilers.** These notes come from a player walkthrough written against the **Amiga**
> version, and are checked against the DOS game's own text.
>
> Directions are step lists: N, S, E, W, U (up), D (down), plus **Search**, **Unlock** and the
> like. They are given **from the named starting point**. The DOS port shares the game's data,
> but the step lists have not been re-walked on DOS, so treat them as **[Reported]**.
>
> Save before every trap.

### 5.1 Recommended order

1. **Same Mercon.** Gear, money, books and reagents. Then the **Palace Treasury** for the
   **Arm of Wealth**.
2. **The Same Mercon bridge guard.** Kill him from range to get the **Passport** to Tel Hande.
3. **The Waterfall.** The mermaid's ring gives the **Arm of Love**. You also find the helm Moe.
4. **Land's End and Al Handratta's hut.** The **Phoenix Egg**, the **Clydesdale** for the hermit's
   key, and the **Gem of Wisdom**.
5. **Tel Hande, part 1.** Its library holds the **Scroll of Infinity** (Pentagram spells, including
   **Phonus Homus**). Its basement holds **Telloc's Skull**.
6. **Mem Santi.** Return the **Shard of Mem**. Raid the treasury for the **Key of Koran**, then go
   through the maze to get the **Artifact of Mem**.
7. **Tel Empor ruins.** The **St. George** sword, **Telloc's Log**, the **Plate of Strength**, and
   throwing the skull into the **Abyss**.
8. **Tel Hande, part 2.** Win the **Contest** for the sword **Bruce**, then kill the **Magician
   King** for the **Globe of Power**.
9. **The gathering.** Say **"Tuna"** outside Tel Empor, climb to Telloc's lab, and cast **Elmus
   Pastus**.

The CRPG Addict notes that **after Same Mercon the artifact quests can be done in almost any
order**. The constraints are the scrolls you need (Pentagram spells for Phonus Homus and Barbus
Rubinus) and the gear (Bruce and good armour for the Magician King).

### 5.2 Same Mercon

**Layout.** From **The Open Gate** square:

| Direction | Leads to |
|---|---|
| West | **West Town Square**: Barbarian Horse Works, Starving Artists, Pink Dragon |
| East | **Bazaar**. North end: Drunk'n Dragon, Black Cross healer, Weapons R Us (with the shifty thief-gear dealer). South end: Nick's **Book Store** and **Herb Shop**. |
| South | **The Palace** of King Mooche and his daughter |
| North | Out to the jungle |

The rich residential streets are **Tel Road** (south from the Bazaar), **Mem Drive** and
**Marble Street** (south from West Town Square).

**Shops worth knowing:**
- **Barbarian Horse Works.** Steal the **Clydesdale** ("Bud the Clydesdale") for Al Handratta. You
  can also kill the horse dealer if you insist.
- **Starving Artists.** Steal the paintings for Stealing practice. One "Porche" is a collector's
  item.
- **Pink Dragon.** Sell loot to the **Collector** or the **Merchant** with **Show**, and talk to
  everyone.
- **Weapons R Us.** Buy picks, flint and steel, rope, a knife and oil, and steal or buy the best
  weapon and armour combination. Wear the **gauntlets**.
- **Book Store and Herb Shop** (both run by Nick).
  - Steal the books, the **Scroll of Unity** and the reagents, one at a time and saving after each.
  - Don't bother with the roses or daffodils.
  - Steal the **Flower of Mem**. It is for the princess.
- **Drunk'n Dragon.** Steal a "Room for the night" and a "Good meal".
  - The **Grim Soldier** sells **David**, the Magic Sling, for about 3,500 gold.

**Burglary targets.** For each one, wait until the patrol guard walks off-screen, then go in.

| Street | House | Prize | What to do with it |
|---|---|---|---|
| Tel Road | Neopsaws | Dog | Sell to the Merchant |
| Tel Road | Lekihams | Goblet | Sell to the Collector |
| Tel Road | Nepetos | Plate | Sell to the Collector |
| Tel Road | Tikitans | Toothbrush (Telloc's own) | Sell to the Collector |
| Tel Road | Samsongs | Painting | Sell to the Collector |
| Mem Drive | Telfans | Sword **Charles** | Use it until you find better |
| Marble Street | Kells | Gems. **Trap:** brush the embers back. | They turn to money |
| Marble Street | Benreys | Gauntlet **Tortoise**. **Trap:** remove the candles from the wall. | Wear it |
| Marble Street | Megtans | Necklace | Sell to the Collector |
| Marble Street | Nodels | Tea-pot (pre-Empire). **Trap:** stop the tea-pot spilling. | Sell to the Collector |
| Marble Street | Smythes | Necklace | Sell to the Collector |

**The Palace and its Treasury:**
1. **Give the Flower of Mem to the Princess.** Roses earn you a knee where it hurts. The palace is
   then open to you.
2. Go south into the palace. Light your **flint and steel** if it is dark.
3. Go **W, S, S, E**, face north and **Search** to find the hidden door to the **Treasury**.
4. **Disarm the traps** at full Health and Sleep, and save after each. You must leave the palace
   to save.

   | Trap | Method |
   |---|---|
   | Walls | Wave your weapon ahead |
   | Floor | Tap the floor carefully |
   | Right of the pedestal | Put your knife in the hole |
   | Back wall | Twist the upright sword |
   | Front of the pedestal | Push the front panel |
   | Ceiling, Gold Pile | No working method is known. Disarm everything else, carry **Takus Tylenus**, and grab the loot anyway. |

5. **Loot:** the **Arm of Wealth** (artifact; Luck to 100 %), the sword **Yang**, and the **Shard
   of Mem**.
   - The **Scroll of Force** (Cube spells) is here too. The repository's Amiga notes contradict
     themselves: their scroll list puts it in this treasury, their item list in the Mem Santi
     treasury. Joan McKeown's 1990 walkthrough says Same Mercon Treasury twice, and lists it among
     the treasures to take first **[Verified — two sources]**. If it is not here in your game,
     check Mem Santi.
   - McKeown's answer for the **ceiling** and **gold pile** traps is simply "do not remove" them.
     Leave the gold pile alone rather than gamble on Takus Tylenus **[Reported]**.

### 5.3 The Same Mercon bridge and the Passport

A Tel Hande guard watches the **Same Mercon bridge**. Shoot him with a ranged weapon (**Other →
shoot**) to take his **Passport**. You need it to get into Tel Hande. ("You skewer the Tel Hande
guard … another servant of the Magician King bites the big one.")

### 5.4 The Waterfall: Arm of Love

1. At the **headwaters of the Tel Roca river**, the **Mermaid** (Telloc's lover) mourns her two
   lost keepsakes. Both are "in the caves behind the falls".
2. Go into the falls caves:
   - **Mermaid's ring:** from the entrance, N, N, N, E, N, N, W, W, N, Search, N, Search.
   - **Moe** (helm): from the entrance, N, N, N, E, E, E, S, Search, S, Search.
   - McKeown's walkthrough reaches the ring from the helmet room instead **[Reported]**: leave the
     helmet's room, go west twice, north twice, then east; leave that room, go west, and pick the
     locked door in the north wall of the corridor. Four "rotten ladies" wait inside. Search the
     room afterwards for the ring.
3. **Give the ring to the Mermaid.** A new door appears: the **Chamber of Love**. Its route is
   N, N, N, E, N, N, E, N, N, W, N, Search, N.
4. Disarm its traps:

   | Trap | Method |
   |---|---|
   | Torch | Pull the torch forward |
   | Pedestal | Slide the knife under the pedestal |

5. Take the **Arm of Love** (Constitution to 100 %).

### 5.5 Land's End and Al Handratta's hut: Phoenix Egg and Gem of Wisdom

1. **Land's End** is the far south-west corner of the map. Climb **The One Tree**.
   - **Trap:** take the egg *carefully*.
   - Steal the **Phoenix Egg**. Every Pentagram spell needs one.
2. **Al Handratta's hut** is E, E, N, E, N from Land's End. The prophet sells food.
3. **Give him the Clydesdale** from Barbarian Horse Works. He trades it for his **Key** ("I'll name
   him Boo Boo"). He warns that using the key means facing the **three-headed Hydra**.
4. **His library:** from the entrance, N, W, S, Search, S, Search. Take the **Scroll of Power**
   (Pyramid spells).
5. **The Hall of Wisdom:** from the entrance, N, N, E, Search, E, E, S, S, E, (Unlock), E. Take the
   **Gem of Wisdom** (Wisdom to 100 %) and the gauntlet **Hare**.
6. **The stone halls** (N, N, E, Search, E, E, S, S, W, Search, W, D) lead east under the bay to the
   other side of the great door of **Telloc's Library** (section 5.8).

### 5.6 Tel Hande, part 1: library and skull

- Tel Hande is **north**, past the Black Gate. You need the **Passport**.
- **The library:** from the floor-1 exit, W, W, N, N, N, W, N, E, N, W, N, E, E, S, E, U, E, E, S, E,
  S, S, D, S, S, E, D, N, N, N, E, E, U, U, U, N, Search, N. Cast **Huvius Vacuumus** to find the
  **Scroll of Infinity** (Pentagram spells).
- **The basement:** from the floor-1 exit, W, W, W, N, N, D, S, S, E, S, S, Search. Take
  **Telloc's Skull**.

### 5.7 Mem Santi: Artifact of Mem

Mem Santi is the tree-top temple city. From Same Mercon, once the bridge guard is dead, go N, W, N,
N, N, N, W, W, W, W, N, E, then U by the lift.

1. **Temple Foyer.** Give the **Shard of Mem** to the Curator. "He greatly enjoys the return of his
   relics … the guards at the stairs hold robes blessed by Mem himself."
   - **Search** behind the tapestry to find a hidden door.
   - East through the tree tops is the **Naughty Dog office**, an easter egg.
2. **Stair Room** (west through the tree tops). Kill the guards and **Search** to find the robe
   **Achilles**. Wear it.
   - **Down** from here is the **Mem Santi Maze**.
   - **Have Phonus Homus ready before you go down.**
3. **The Back Halls** (north of the foyer, floor 1):
   - **Mem's Second Room:** from the entrance, N, N, N, N, U, N, N, N, W, W, W, Search. Take the
     sword **Yin**.
     - Behind the other hidden doors are guards, a source of gold.
   - **Mem Santi Treasury:** from the floor-1 exit, N, N, N, N, U, N, N, N, E, E, S, Search, S, S,
     U, S, S (Unlock).

     | Trap | Method |
     |---|---|
     | Floor | Use the knife to jam the spikes |
     | Right wall | Use the knife to jam the panel |
     | Ceiling | Squirt oil into the cracks |
     | Right side of the bench | Squirt oil inside the hole |
     | Sceptre | Crush the top of the sceptre |
     | Gem | Remove the gem from its stand |

     Loot: the **Key of Koran**, the scimitar **Bahb el Buhd** and **Used Scrolls** (clues). The
     Scroll of Force is more likely in the Same Mercon Treasury (section 5.2).

     McKeown's walkthrough describes the same approach in words **[Reported]**: from the top of
     the ladder go north to the wall and search the north wall; at the east end of that corridor
     turn south and search. A hidden locked door leads to a short corridor and a ladder up. At the
     top is a narrow room, and the door at its far end opens into the treasury.
4. **The Maze.** There is no shortcut.
   1. Search everywhere for hidden doors. A wrong door just drops you elsewhere in the maze.
   2. Eventually you reach **Mem's First's room**. The high priest will only let you down the
      ladder "over his dead body", so oblige him.
   3. Go **Down** and take the **Artifact of Mem** (Speed to 100 %).
   4. **Cast Phonus Homus** to get out.

### 5.8 Tel Empor: the ruins, Telloc's Library, the Plate of Strength and the Abyss

Tel Empor is in the south-east. "It took Andy 20 hours to enter the data for it", and its six levels
show it. A sign at the bottom warns: "Abandon hope all ye who enter here without the Key of Koran!"

**St. George** (sword, level 5): from the entrance, E, S, S, E, S, D, N, E, E, E, S, S, W, W, W, W,
N, N, E, E, S, W, D, E, E, D, S, Search, S, D, S, E, E, E, E, E, Search, E, S, Search.

**Telloc's Library:**
1. Its great door "may need to be opened from two sides". Use the **Key of Koran** on both the west
   door here and the east door at the end of Al Handratta's stone halls.
2. Route from the level-1 entrance: E, S, S, W, N, D, S, D, E, S, Search, S, S, D, N, N, N, W, W, W,
   N, N, N, W, W, W, S, W, W, N, N, W, use the Key of Koran, W.
3. Cast **Huvius Vacuumus** to find **Telloc's Log**. It holds the fusion recipe and the magic word.

**The Hall of Strength** (level 6):
1. Route: as for St. George as far as level 5, then E, E, N, E, Search, E, E, E, S, Search, Unlock,
   S, Search, Unlock, S, Search, Unlock, S, E, Search, Unlock, E, Search.
2. Cast **Dranus Liqus**, then go E.
3. Disarm the traps:

   | Trap | Method |
   |---|---|
   | Torches | Pull the torch holders forward |
   | Ceiling | Use the rope to secure the loose rock |
   | Front of the pedestal | Push buttons 1 and 3 |
   | Brick | Slip the knife under the brick |

4. Take the **Plate of Strength** (Strength to 100 %).

**The Abyss:**
1. Route: E, S, S, E, E, S, D, N, E, E, E, S, S, W, W, W, W, N, N, E, E, S, W, D, E, E, E, E, E, S,
   U, N, E.
2. Choose **Other** and **throw Telloc's Skull into the Abyss**. It bursts into flames, shrieking.
3. Leave by **Phonus Homus**, or go back N, N, W, W, W, W, W, W, S, S, U, N, W, W, N, N, W, U.

> **This step is mandatory.** The Elmus Pastus spell fails, fatally, if any of Telloc's body is
> still "interfering": "All his body must descend into the abyss."

### 5.9 Tel Hande, part 2: the Contest and the Magician King

- **The Contest** (W, N, N from the exit, then N into the arena).
  - Cast **Barbus Rubinus** and fight the champions one after another. McKeown names them in order
    of appearance: Fluffy, Sugarpie, Sweetheart, Babycakes, Honeybunch, Drufus, The Captain, a
    "wily Cleric", and finally **Gruk** the goblin, who boasts beforehand that he will win.
    She reckons two castings of **Killus Deadus** finish Gruk **[Reported]**.
  - The prize is **Bruce**, "the world's butchest weapon", the best sword in the game.
  - The walkthrough advises **not** trying this until you have the **Plate of Strength**. Recast
    Barbus Rubinus after the third or fourth opponent.
- **The Magician King.**
  1. From the library, go S, U, U, N, Unlock, N to the **tower roof**.
  2. Cast **Barbus Rubinus**, wield **Bruce**, and kill the **Magician King** and his **two blue
     dragons**.
  3. "You find a globe in one of the wizard's pockets." That is the **Globe of Power** (Charisma to
     100 %).

### 5.10 The gathering

1. Check you have all **six artifacts** and the reagents for **Elmus Pastus**: Phoenix Egg, Black
   Pearl and Wart Weed, in the **Pentagram**. Telloc's own diary describes the idol as forged "with
   weed, pearl, & egg".
2. Outside Tel Empor, choose **Other** and say **`Tuna`**. "A staircase of suspended stones
   materializes."
3. Climb to **Telloc's laboratory** and cast **Elmus Pastus**. "The six are one." Keef becomes the
   God-King.

**Failure messages** (all fatal):

| Message | Cause |
|---|---|
| "the location is wrong for a spell of this magnitude" | Not in the lab |
| "you do not possess everything you need" | A missing artifact or reagent |
| Telloc's skull floats before you and says "Chump!" | You never threw the skull into the Abyss |

**Afterwards.** In the ending, Keef marries Babs, the Pink Dragon's waitress, and you are free to
keep wandering.

---

## 6. Maps

No maps are embedded:
- The trainer's cluebook has no map images for this game.
- The repository's notes only sketch the overworld's connections; they are not a map.
- The game itself has an in-game **Map** button, and Nick sells a "Rand MemNally" jungle map.

The route lists in section 5 replace a map. The table below is a gazetteer of the regions.

| Region | Where | What's there |
|---|---|---|
| The Great Jungle | The start, around everything | The tree branch, random monsters |
| Same Mercon | South of the start | The city: shops, houses, palace and treasury |
| Same Mercon bridge | By the city | The Tel Hande guard and his Passport |
| Tel Roca river, headwaters and waterfall | Up-river | The Mermaid and the caves behind the falls |
| Land's End / The One Tree | The far south-west corner | The Phoenix Egg |
| Al Handratta's hut | Near Land's End, on the beach | The hermit, his library, the Hall of Wisdom, the stone halls |
| Tel Empor ruins | The south-east | Six dungeon levels, the Abyss, Telloc's Library, the Hall of Strength, the lab above |
| Mem Santi | The tree tops (a lift goes up) | The temple, back halls, treasury, maze, Naughty Dog office |
| Tel Hande | North, through the Black Gate in the Hande (Shield) Hills | The fortress, library, basement, Contest, tower roof |

---

## 7. Reference

### 7.1 Spell recipes

These recipes come from the in-game books and the walkthrough. The 18 spells documented in the books
are certain. The rest are marked.

| Order | Spell | Reagents | Effect |
|---|---|---|---|
| Circle | **Bandus Aidus** | Narcissus Root + Peppermint Sprigs | A small heal |
| Circle | **Flickus Bickus** | Glow Grass + Dragon's Drool | Light |
| Circle | **Emmus Exesus** | Scorpion Tail | Damages one foe |
| Pyramid | **Generus Elektus** | Glow Grass + Dragon's Drool + Eye of Owl | Brighter light |
| Pyramid | **Huvius Vacuumus** | Eye of Owl + Black Pearl | Finds hidden things in a small area |
| Pyramid | **Cynus Arcenus** | Scorpion Tail + Black Pearl | Kills one foe |
| Pyramid | **Agenus Oranus** | Scorpion Tail + Kiki Root | Damages all foes |
| Pyramid | **Riteus Gardus** | Narcissus Root + Skunk Juice | Protection |
| Cube | **Takus Tylenus** | Narcissus + Peppermint + Wart Weed | A big heal |
| Cube | **Dranus Liqus** | Black Pearl + Rhino Horn | Opens any door, and reveals hidden doors for a while |
| Cube | **Qnus Arudes** | Black Pearl + Wart Weed + Scorpion Tail | Crushes one foe |
| Cube | **Napus Almus** | Kiki Root + Wart Weed + Scorpion Tail | Devastates all foes (costly) |
| Cube | **Mutus Omahaus** | Wart Weed + Skunk Juice + Narcissus | A wall of force |
| Pentagram | **Usus Carus** | Phoenix Egg + Glow Grass + Eye of Owl | Raises Charisma for a while (haggling) |
| Pentagram | **Pizaus Coldus** | Phoenix Egg + Black Pearl + Scorpion Tail | Kills one tough foe |
| Pentagram | **Olus Gayus** | Phoenix Egg + Kiki Root + Scorpion Tail | A banshee strikes a whole party |
| Pentagram | **Lyodus Londus** | Phoenix Egg + Narcissus + Skunk Juice | Near-total protection (costly) |
| Pentagram | **Barbus Rubinus** | Phoenix Egg + Narcissus + Scorpion Tail | Faster, harder melee blows |
| Pentagram | **Phonus Homus** | Phoenix Egg + Eye of Owl + Narcissus Root | Teleports you away. The repository's walkthrough says to your last save position; McKeown's chart says to Same Mercon **[Reported — the two disagree]** |
| Pentagram | **Elmus Pastus** | Phoenix Egg + Black Pearl + Wart Weed | The gathering (endgame only) **[Verified — walkthrough and Telloc's diary text]** |

**Spells the books leave out.** The in-game books invite you to find these by experiment,
reasoning from the element table. Joan McKeown's 1990 walkthrough includes a full spell chart
(compiled by David Walker) that gives them as elements. Translated into reagents with the table in
section 4.4:

| Order | Spell | Elements (chart) | Reagents | MP | Effect (chart) |
|---|---|---|---|---|---|
| Circle | **Nudus Bunsus** | Focus, Self, Opening | Black Pearl + Narcissus Root + Rhino Horn | 1 | "See for yourself!" (the adult joke, 9.2) |
| Pyramid | **Makus Foodus** | Heal, Self, Power | Peppermint Sprigs + Narcissus Root + Wart Weed | 20 | Feeds Keef |
| Cube | **Bigus Litus** | Power, Light, Sight | Wart Weed + Glow Grass + Eye of Owl | 12 | Lights a whole dungeon |
| Cube | **Goodas Newus** | Heal, Self, Infinite | Peppermint Sprigs + Narcissus Root + Phoenix Egg | 20 | Restores all hit points |
| Pentagram | **Killus Deadus** | Focus, Hatred, Fire | Black Pearl + Scorpion Tail + Dragon's Drool | 18 | Attacks one enemy |
| Pentagram | **Wastus Em!** | Magnify, Hatred, Fire | Kiki Root + Scorpion Tail + Dragon's Drool | 20 | Attacks many enemies |

**[Reported — one walkthrough]**, with two checks in its favour:

- The game's internal spell table (read from `KF.EXE` by this repository) lists the 26 spells in
  exactly the chart's sequence: its four Circle spells first, then its six Pyramid, seven Cube and
  nine Pentagram spells.
- The chart's recipes for the spells the books do document (Takus Tylenus, Phonus Homus, Elmus
  Pastus) agree with this table.

Makus Foodus and Takus Tylenus use the same three reagents. The order you burn them in (Pyramid or
Cube) decides which spell you get.

### 7.2 The six artifacts

| Artifact | Where | Attribute set to 100 % |
|---|---|---|
| Arm of Wealth | Same Mercon Palace Treasury | Luck |
| Arm of Love | The Chamber of Love behind the waterfall (after giving the Mermaid her ring) | Constitution |
| Gem of Wisdom | The Hall of Wisdom in Al Handratta's hut (with his key) | Wisdom |
| Artifact of Mem | Mem's First's room, at the bottom of the Mem Santi maze | Speed |
| Plate of Strength | The Hall of Strength, Tel Empor level 6 | Strength |
| Globe of Power | Carried by the Magician King, on the Tel Hande tower roof | Charisma |

### 7.3 The legendary weapons and armour

These come from the *Book of Swords* (thirteen famous items) and where the walkthrough found them.

| Item | Type | Where |
|---|---|---|
| **Bruce** | Sword, the best in the game | The prize for winning the Tel Hande Contest |
| **Bahb el Buhd** | Scimitar | Mem Santi Treasury |
| **Yang** / **Yin** | Twin swords ("divided weak, united strong") | Same Mercon Treasury / Mem Santi, Mem's Second Room |
| **Charles** | Sword ("the disemboweller") | Telfans' house, Mem Drive |
| **St. George** | Sword ("slayer of the 3-headed beast") | Tel Empor, level 5 |
| **David** | The Magic Sling | Sold by the Grim Soldier at the Drunk'n Dragon (~3,500 gold) |
| **Neptune** | Trident | At the Waterfall. Cast **Huvius Vacuumus** to find it **[Reported — McKeown]** |
| **Nischtarr** | Double-bladed weapon | The **Pit of Fiends** outside Tel Empor. A bar patron mentions "a mighty weapon in a pit to the southeast". McKeown says it lies at the far end of the pit, with nasty monsters at every step **[Reported — McKeown]** |
| **Tortoise** / **Hare** | Gauntlets of power | Benreys' house, Marble Street / the Hall of Wisdom |
| **Achilles** | Robe (armour; raises speed) | The Mem Santi Stair Room guards |
| **Moe** | Great helm | The caves behind the waterfall |

**Ordinary weapons.** From weakest to best: Hands, Tree Branch, Spiked Club, Spiked Gloves, Sickle,
Scythe, Dirk, Throwing Dagger, Blessed Axe, Whirling Death, Halberd, Bola, Long Bow, Crossbow,
Holy Bow, Short Sword, Blood Blade.

**Ordinary armour.** Bare Skin, Cloth Robe, Leather Tunic, Light Mail, Silver Ring, Serpent Skin,
Dragon Hide. Also Small and Large Shields, a Leather Cap, an Ogre Skull and Gauntlets.

### 7.4 Shops and services (Same Mercon)

| Shop | Run by | Offers |
|---|---|---|
| Weapons R Us | The Smith, plus a shifty ex-thief "brother" | Weapons and armour. Lock picks, knife, rope, grappling hook, flint and steel, oil. |
| Herb Shop | Nick | Reagents (Phoenix Eggs only occasionally), the Flower of Mem |
| Book Store | Nick | Books (Lore, Swords, the antique catalogue, a jungle map) and scrolls |
| Black Cross | The healer | Partial heal, Full heal, Magic Recharge |
| Drunk'n Dragon | Barkeep | Food, drink, a room for the night |
| Pink Dragon | Barkeep | Drinks. The Collector, Merchant and Historian are here. |
| Barbarian Horse Works | The Barbarian | Horses, including the Clydesdale |
| Starving Artists | The artist | Landscapes, and one "Porche" |

### 7.5 Monsters

Enemies come in **escalating families**: each base creature has several tougher renamed versions.
Examples:
- Minotaur → Minotaur Titan → Minotaur Prince → Minotaur King
- Bear Cub → Black Bear → Grizzly → Huge Bear
- Goblin Bowman → Gremlin Bowman → …

A nastier-sounding name means a harder hitter. With the **Easier** option on, you meet weaker
variants such as the Baby Ogre and the Idiot Swordsman. Named foes include:
- the Hydra under Al Handratta's hut;
- the guards of Mem Santi and Tel Hande;
- the Contest champions;
- the Magician King and his two blue dragons.

### 7.6 Copy-protection cards

There are seven cards: **Mem**, **The Emperor** (Telloc), **The Prophet** (Al Handratta), **The
Magician King**, **Mem's First**, **The Lord of Mercon** (King Mooche) and **The Thief** (Keef).
See 9.3 for the answer key.

---

## 8. Tips & strategy

- **Save after every success, not before every risk.** There is one save slot, and you can't save
  indoors or in dungeons, so a save made after a successful disarm is worth a long walk back
  outside.
- **Full Health and full Sleep before any trap.** Disarming with low Sleep or Health fails even
  with the right method.
- **Read everything.** The books are the spellbook, the treasure catalogue and the plot.
- **Get Huvius Vacuumus and Dranus Liqus early.** Between them they find hidden doors and scrolls
  and open any lock.
- **Carry spare lock picks and flints.** Running out deep in a dungeon is a long walk.
- **Ranged weapons win the first exchange.** Snipe guards and crossbowmen before they close in.
- **Keep Phoenix Eggs in stock.** Every Pentagram spell burns one, including your escape spell
  Phonus Homus.
- **Turn on Fewer and Easier** while you learn the game. They only affect random monsters.
- **Heal by walking** the Same Mercon streets rather than paying the Black Cross.
- **Don't fight the city guards.** "They don't exactly believe in trials."

---

## 9. Cheats & exploits (no trainer needed)

**Tags used below.** **[Verified]** means two or more independent sources agree, or this
repository's analysis of `KF.EXE` confirms it. **[Reported]** means a single source.

### 9.1 Built-in cheat codes, debug modes and launch switches

- **No built-in cheat codes or debug modes are known for any version.** The CRPG Addict's play
  reports mention none, and neither do the Cheatbook and Cyberly pages, which carry only
  McKeown's walkthrough. A string search of the DOS `KF.EXE` turned up nothing of the kind. The
  main keyboard handler, read for section 3.3, handles only movement, paging, item numbers and
  the button letters. Hidden keys elsewhere in the program can't be ruled out.
- **Launch switches** **[Verified]**. `KF.EXE` accepts only hardware keywords (section 3.1).
  `single` reduces disk-swap prompts.
- **Difficulty toggles** **[Verified]**. **File → Fewer** cuts down random monster encounters, and
  **File → Easier** makes random monsters weaker. Both are legitimate game options and the easiest
  way to make the game kinder.
- **Hidden developer room** **[Verified]**. East through the Mem Santi tree tops is the "Naughty
  Dog, Inc. (formerly J.A.M. Software) store", run by Cookie, the Naughty Dog secretary. It is an
  easter egg, not a cheat.
- A 1991 magazine tip suggests hex-editing the save file. That is out of scope here.

### 9.2 Gameplay exploits and bugs

| Exploit | How | Tag |
|---|---|---|
| **Burglary loop** | Wait outside a Same Mercon house until the patrol passes, slip in, steal, leave, and sell to the Collector or Merchant. One player cleared every house for about 4,000 gold. | [Verified] |
| **Free food and lodging** | Steal "Good meal" and "Room for the night" at the Drunk'n Dragon instead of paying | [Verified] |
| **Free healing** | Health regenerates while you walk, so pace the city streets to full health | [Verified] |
| **Free horses** | Steal the Clydesdale (listed at 9,999 gold) from Barbarian Horse Works; it is the quest item for Al Handratta | [Verified] |
| **Free reagents** | Steal reagents from the Herb Shop one at a time, saving after each success | [Verified] |
| **Skill practice** | The Phoenix-egg tree at Land's End gives repeatable steal and disarm practice. The damage you take limits how long you can keep at it. | [Reported] |
| **Guard reset** | After a failed shop theft one guard attacks. Killing him reportedly resets the situation. | [Reported] |
| **Haggling** | Haggle once per shop, then sleep at an inn before haggling there again. Cast **Usus Carus** first for better prices. | [Reported — manual] |
| **Nudus Bunsus** | Casting this joke spell near the barmaid, or near Cookie in the Naughty Dog office, triggers adult jokes. Its recipe is not published. | [Reported] |
| **Correct-but-unlucky disarm** | The "Just business, nothing personal" death message means the right method with too little skill. Retry the *same* method after resting. | [Reported] |
| **Mouse offset** | Clicks register slightly below the pointer, so click a little above an item to equip it. Queued keystrokes can keep moving you after a fight ends. | [Reported] |

**Not found:** no gold-duplication, gambling or bank exploits are reported. The game has no bank or
casino.

### 9.3 Save and file tricks

- **Re-roll Keef** **[Verified]**. New Game rolls attributes and skills from 15 to 19 each, and
  gold from 100 to 109. Start new games until the roll is good.
- **Save-scumming** **[Verified]**:
  - There is **one save slot**, and you **can't save indoors or in dungeons**.
  - The standard routine is: succeed (steal, disarm, sell), walk outside, save, repeat.
  - Reload on any failure.
  - Don't save after dying; reload instead.
  - McKeown's walkthrough adds two refinements **[Reported]**:
    - Save before you question people, write the answers down, then reload. The money spent
      while asking comes back.
    - Save before you enter Tel Empor. You cannot save again until you are back in the jungle.
- **More than one save** **[Verified — repository analysis of the save format]**. The DOS game keeps
  its single save in the file **`SG`** in the game folder (2,000 bytes). Copying `SG` somewhere
  else in DOSBox, or from Windows, gives you as many backup slots as you like. Copy it back to
  restore one. `NNG` is the new-game template; don't overwrite it.
- **Phonus Homus as a rescue rope** **[Reported]**. The spell takes you back to your last save
  position, so you can escape mazes and dungeons with your progress intact.
- **DOSBox.** No game-specific cycles advice is published. The game plays acceptably at
  `cycles=auto`. If combat feels too fast, lower the cycles.
- **Answering the copy protection.** The card game appears every time you start. You need **two
  correct answers**. Find your three cards **in order** in the table below: the first two pick the
  row, the third picks the column, and the cell is the card to click.
  - **Key:** Mem = Mem · Emp = The Emperor · Pro = The Prophet · MK = The Magician King ·
    MF = Mem's First · LM = The Lord of Mercon · Thf = The Thief.
  - The table was transcribed by eye from the manual's low-contrast dark-red pages (Internet
    Archive / mocagh scans). If an answer is refused, re-check your three cards, and compare with
    the scan if you have it.
  - Some re-released copies do not throw you out after a wrong answer.

<details>
<summary><b>Three Card Santi answer key (click to expand)</b></summary>

| 1st card | 2nd card | 3rd: Mem | 3rd: Emp | 3rd: Pro | 3rd: MK | 3rd: MF | 3rd: LM | 3rd: Thf |
|---|---|---|---|---|---|---|---|---|
| Mem | Mem | Emp | MK | LM | Emp | MK | LM | Emp |
| Mem | Emp | MK | Thf | Pro | LM | Emp | MF | Mem |
| Mem | Pro | LM | Pro | Thf | Pro | Thf | MK | Thf |
| Mem | MK | Emp | LM | Pro | Mem | MF | Emp | Thf |
| Mem | MF | MK | Emp | Thf | MF | Pro | Mem | LM |
| Mem | LM | LM | MF | MK | Emp | Mem | Thf | MF |
| Mem | Thf | Emp | Mem | Thf | Thf | LM | MF | MF |
| Emp | Mem | LM | Emp | MF | Emp | MF | Mem | MF |
| Emp | Emp | Emp | Thf | MK | Mem | LM | Pro | Thf |
| Emp | Pro | LM | MK | Pro | Mem | LM | MF | Pro |
| Emp | MK | Pro | Emp | Mem | Mem | Thf | LM | LM |
| Emp | MF | LM | Thf | Thf | Thf | Mem | Mem | Mem |
| Emp | LM | Pro | MK | LM | Thf | Mem | Pro | MK |
| Emp | Thf | Thf | Emp | MK | Thf | Emp | MK | Thf |
| Pro | Mem | Pro | Thf | MK | Emp | LM | Pro | Mem |
| Pro | Emp | Mem | LM | MF | MK | Emp | Mem | Thf |
| Pro | Pro | LM | LM | LM | LM | LM | LM | LM |
| Pro | MK | MK | MF | LM | Mem | Emp | Pro | MF |
| Pro | MF | Emp | MK | Thf | Pro | MF | Mem | MK |
| Pro | LM | Thf | MK | Mem | MF | Emp | LM | Pro |
| Pro | Thf | MF | Pro | Mem | Thf | MF | Pro | Emp |
| MK | Mem | Thf | MF | Pro | Emp | Thf | MF | MK |
| MK | Emp | LM | LM | LM | LM | LM | LM | LM |
| MK | Pro | MF | Thf | Emp | Pro | MF | Thf | Mem |
| MK | MK | MF | Mem | MK | Mem | MK | Thf | MK |
| MK | MF | MK | Emp | Thf | MF | Pro | Mem | LM |
| MK | LM | Pro | Pro | Pro | Emp | Emp | Emp | Mem |
| MK | Thf | Pro | MK | MF | Thf | Mem | Emp | MK |
| MF | Mem | MK | Pro | Emp | Emp | Mem | Thf | Thf |
| MF | Emp | MK | LM | Thf | Mem | Pro | MK | MF |
| MF | Pro | MF | Mem | MF | Mem | MK | Mem | MK |
| MF | MK | LM | MK | Emp | Mem | LM | MK | Pro |
| MF | MF | LM | Thf | Thf | Thf | Mem | Mem | Mem |
| MF | LM | Thf | Emp | MF | Thf | Emp | MF | Thf |
| MF | Thf | Mem | MF | Emp | Thf | MK | Mem | LM |
| LM | Mem | Mem | Mem | Mem | Emp | Emp | Emp | Pro |
| LM | Emp | Pro | MF | Mem | MK | LM | Emp | MF |
| LM | Pro | MF | Pro | Mem | LM | MK | Emp | Thf |
| LM | MK | Thf | Thf | Thf | Mem | Mem | Mem | Emp |
| LM | MF | Emp | MK | Thf | Pro | MF | Mem | MK |
| LM | LM | MK | Emp | Thf | MF | Pro | Mem | LM |
| LM | Thf | LM | LM | LM | Thf | Thf | Thf | Mem |
| Thf | Mem | MF | LM | Thf | Emp | Pro | MK | LM |
| Thf | Emp | Mem | MF | Emp | LM | Pro | Thf | MK |
| Thf | Pro | MK | MK | MK | Pro | Pro | Pro | Emp |
| Thf | MK | Mem | Pro | MF | Mem | Pro | MF | Mem |
| Thf | MF | MK | Emp | Thf | MF | Pro | Mem | LM |
| Thf | LM | Thf | Mem | Emp | Emp | Pro | MK | MK |
| Thf | Thf | MK | Thf | Pro | Thf | Pro | LM | Pro |

Example: you are dealt *The Prophet, The Emperor, The Thief*. Find the row Pro / Emp and read the
"3rd: Thf" column. The answer is **The Thief**.

</details>

For direct memory/save editing, see the [Keef the Thief trainer](../KeefTrainer/KeefTrainer/README.md).

---

## 10. Sources

**Confidence legend:**
- **[Verified]**: two independent sources agree, or this repository's analysis of the DOS `KF.EXE`
  and its `BOOKS` file confirms it.
- **[Reported]**: one source only.

**Sources:**
- **This repository: `KeefTrainer`.** Its analysis of `KF.EXE` and `BOOKS` supplied:
  - the start-up options, menus and stat table;
  - the new-game roll, the level and attribute caps and the gold cap;
  - the save file name and size;
  - the spell table, reagent riddles, shop texts and copy-protection subsystem;
  - the copy-protection chart transcribed from the manual scan.
- **Player walkthrough notes** (Amiga) kept with the repository. These supplied the house list,
  trap solutions, routes and item locations, and are cited as "the walkthrough". They are not
  published here as a link.
- **The CRPG Addict**, *Keef the Thief* posts (Aug 2013):
  - <https://crpgaddict.blogspot.com/2013/08/game-110-keef-thief-boy-and-his.html>
  - <https://crpgaddict.blogspot.com/2013/08/keef-thief-bit-less-grief.html>
  - <https://crpgaddict.blogspot.com/2013/08/keef-thief-won-with-final-rating.html>
- **Apple IIGS manual (Internet Archive).** Used for the menus, keys, combat, saving, haggling, the
  difficulty options and the copy-protection description.
  <https://archive.org/details/stx_Electronic_Arts_Keef_the_Thief_manual>
- **The manual scan with the card chart.** <https://mocagh.org/ea/keefthief-manual.pdf> and
  <https://archive.org/details/keef_the_thief>
- **Playable DOS copy** (DOSBox in the browser).
  <https://archive.org/details/msdos_Keef_the_Thief_1989>
- **Wikipedia** (release history, plot summary, development).
  <https://en.wikipedia.org/wiki/Keef_the_Thief>
- **Dragon #157 review** (copy-protection pages).
  <https://archive.org/stream/DragonMagazine260_201801/DragonMagazine157_djvu.txt>
- **Amiga Magazine Rack** (the hex-edit tip, mentioned and not reproduced).
  <https://amr.abime.net/review_27801>

**Added in the second research pass:**
- **Joan A. McKeown, *Keef the Thief* walkthrough** (© 1990; spell chart compiled by David Walker),
  as hosted by Cheatbook-DataBase. It names no platform. It supplied the full 26-spell chart with
  orders and costs, the Scroll of Force location, the Contest line-up, Neptune and Nischtarr, the
  prose routes and the save tips. It is cited in sections 5, 7 and 9 as "McKeown".
  <https://www.cheatbook.de/wfiles/keefthethief.htm>. The same walkthrough appears on Cyberly:
  <https://www.cyberly.org/game-cheats/pc-walkthroughs/keef-the-thief.html>
- **Amiga reference card** (Museum of Computer Adventure Game History): the action-button letters
  and the Q-to-select rule. <https://mocagh.org/ea/keefthief-refcard.pdf>. No IBM PC card was found.
- **This repository's decompilation of `KF.EXE`** (KeefTrainer): the DOS keyboard handler (arrow
  keys, `+`/`=`/PgUp, `-`/`_`/PgDn, Space, 1–7, letter buttons, the Mix-screen reagent letters) and
  the order of the internal spell table.
- A review on textfiles.com says the IBM version is mouse-driven with keyboard alternatives, but
  lists no keys. <https://mirror.cyberbits.eu/textfiles.com/games/REVIEWS/keef.rev>
- **Not done:** the step lists in section 5 have still not been re-walked on the DOS version.

### Corrections to earlier material in this repo

- **The trainer's old strategy guide** (`KeefTrainer/docs/KeefTheThief-StrategyGuide.md`) says
  that giving the **Clydesdale** to the **Mermaid** gets you "her Key". The Clydesdale goes to **Al
  Handratta**, who swaps it for the Hermit's Key ("I'll name him Boo Boo"). The game's own text and
  McKeown's walkthrough agree. The Mermaid wants only her ring, and gives the Arm of Love for it.
  The Hydra warning in the same paragraph is Al Handratta's line, not hers.
- **The trainer's copy-protection notes** describe a deck of **six** cards. The deck has **seven**:
  Mem, The Emperor, The Prophet, The Magician King, Mem's First, The Lord of Mercon and The Thief
  (section 7.6). One later passage in the same notes already says seven, but the rest still say
  six.
- **The trainer's reverse-engineering notes** (`KeefTrainer/docs/KeefTheThief-ReverseEngineering.md`)
  give the **Elmus Pastus** recipe as unknown. Telloc's diary ("weed, pearl, & egg"), the
  repository's walkthrough and McKeown's chart all agree: **Phoenix Egg + Black Pearl + Wart Weed**
  in the Pentagram.
- **The local Amiga walkthrough** kept with the trainer contradicts itself on the **Scroll of
  Force**: its scroll list says the Same Mercon Treasury, its item list the Mem Santi Treasury.
  McKeown's walkthrough sides with Same Mercon (section 5.2).
