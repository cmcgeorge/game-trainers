# Quest for Glory I: So You Want to Be a Hero — Clue Book & Strategy Guide

*Sierra On-Line, 1989 (first released as **Hero's Quest**) · Covers: IBM PC DOS, EGA, Sierra SCI0 interpreter (versions 1.000–1.200), running under DOSBox / DOSBox-X. The 1992 VGA remake is noted wherever it differs.*

> **Spoiler levels.** Sections 1–4 are spoiler-light. Section 5 (Walkthrough), section 6 and the point list in section 7 are full spoilers.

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

**Premise.** You arrive in the valley of Spielburg as a graduate of the Famous Adventurers'
Correspondence School, hoping to become a Hero. The valley has three problems: brigands raid the
roads, the ogress Baba Yaga has cursed the land and Baron Stefan von Spielburg, and both of the
Baron's children have vanished. You are the Hero the valley has been waiting for.

**Win condition.** The game is finished when you drive Baba Yaga out of the valley and the Baron
holds a ceremony in your honour. On the way you must:

- turn a cursed bear back into **Barnard**, the Baron's son;
- get into the brigands' fortress and lift the curse on the **brigand leader**, who turns out to be
  **Elsa**, the Baron's daughter;
- take the brigand leader's **magic mirror** to Baba Yaga's hut and turn her own curse back on her.

**What kind of game.** An adventure/RPG hybrid. It is a Sierra parser adventure, so you type
commands such as `ask about brigands` or `climb tree`. It also has RPG character stats, real-time
monster fights and a day/night clock. You pick one of three classes (Fighter, Magic User, Thief). Many
puzzles have a different solution for each class. Your score is out of **500 Puzzle Points**.

**You can die.** There are dozens of deaths: monsters, falls, traps, overwork, starvation and
practical jokes. Save often (section 3).

**Versions.**

| Version | Notes |
|---|---|
| *Hero's Quest: So You Want to Be a Hero*, DOS EGA 1.000–1.102 (Oct 1989) | The original SCI0 parser game. |
| *Quest for Glory I*, DOS EGA 1.200 (Sept 1990) | The same game renamed. The "Hero's Quest" name clashed with the *HeroQuest* board game trademark. |
| Amiga, Atari ST, PC-98 ports | Same design. |
| *Quest for Glory I* VGA remake (1992) | A point-and-click remake with new art and combat. It has no typed debug phrase, and some EGA content was removed (e.g. Fred the troll's treasure). |

**Running it today.**
- GOG sells *Quest for Glory 1–5*. GOG's store page says it includes both the VGA remake and the
  original version of QfG1, which is the EGA game this guide covers.
- Steam sells the same *Quest for Glory 1–5* bundle (app 502750). Its store page says the same
  thing: "Includes both: VGA and original version of Quest for Glory 1." Neither store page says
  which EGA release number is included. Everything in this guide applies to 1.000–1.200 unless
  it says otherwise.
- It runs well in DOSBox. The game has its own animation speed control (`+`, `-` and `=`), so
  extra DOSBox cycles are usually unnecessary.
- **Copy protection: none.** No version of the DOS EGA scripts has a copy-protection room.
- At the end, the game exports your hero to a file for *Quest for Glory II*. It offers `a:` as the
  default path. Type a path on a mounted DOSBox drive instead (see section 5.9).

---

## 2. Getting started

### 2.1 Character creation

1. Type a name.
2. Pick a class.
3. Spend **50 bonus points** on stats and skills. They go in steps of 5.

Each class starts with different skills. **A skill your class doesn't have costs 15 points** for
its first 5, which makes it expensive.

| Class | Strengths | Skills only this class starts with | Class-only puzzles |
|---|---|---|---|
| **Fighter** | Strength, Vitality, Weapon Use, Parry | — | Weapon Master lessons, bashing doors, killing monsters for points |
| **Magic User** | Intelligence, Magic | Magic (spells) | Buying and learning spells, Mage's Maze, sleeping at Erana's Peace |
| **Thief** | Agility, Stealth, Pick Locks | Pick Locks, Stealth | Thieves' Guild, burglary, Dag-Nab-It |

**Hybrid characters.** You can buy a skill outside your class, for example Magic for a Fighter or
Pick Locks for anyone. Hybrids can solve more puzzles their own way. They still only collect their
own class's 50 class points (section 7.1). Many players spend a few points to give a Fighter or
Magic User Climbing and Throwing. Both are useful for every class.

**Recommended first builds:**
- **Fighter.** Strength, Vitality and Weapon Use first, then Agility. Some players add 15 points
  for **Magic** to learn Open and Fetch.
- **Magic User.** Raise Magic and Intelligence. Add Throwing, which helps the Spirea seed and
  Healer's nest puzzles even though Fetch also solves them.
- **Thief.** Raise Agility, Stealth and Pick Locks. Climbing and Throwing are already among the
  Thief's skills.

### 2.2 The first hour

The game is gentle in town and dangerous in the forest at night. A good first day:

1. **Walk around town and ask everybody about everything** (`ask about brigands`, `ask about
   Baba Yaga`, …). Several conversations are worth points.
2. **Read the logbook and the Quest Board** at the Adventurers' Guild, and **sign the logbook**.
3. **Buy supplies** at Kaspar's dry-goods shop: **rations** and **empty flasks**. Buy **apples**
   from Hilde in the market. They are horse treats, bear food and giant bait.
4. **Sleep at the Hero's Tale Inn** for 5 silvers. Be there by sunset to meet Abdulla Doo. Sleep
   before the Middle of the Night, or you get tired (section 4.5).
5. **Next day, start training.** Throw rocks, climb, pick the Healer's door lock and spar. Fight
   one or two goblins a day.

---

## 3. Controls

### 3.1 Typing and the menu bar

QfG1 EGA is a **parser game**.
- Type a sentence and press **Enter**.
- The parser understands verbs like `look`, `get`, `ask about`, `talk`, `open`, `climb`, `throw`,
  `cast`, `sneak`, `walk`, `rest`, `sleep`, `pick lock`, `search` and `give`.
- `ask about <topic>` is the key conversation command. Sierra's people usually answer anything you
  ask about **name**, **themselves**, the **brigands**, **Baba Yaga**, **monsters** and **magic**.

**Menu-bar shortcuts** (taken from the game's own menu script):

| Key | Action | Key | Action |
|---|---|---|---|
| **F1** | Help | **Ctrl-C** | Cast a spell |
| **F2** | Sound on/off | **Ctrl-F** | Fight |
| **F3** | Repeat last command | **Ctrl-E** | Escape (from combat) |
| **F5** | Save game | **Ctrl-P** | Pause |
| **F7** | Restore game | **Ctrl-I** or **Tab** | Inventory |
| **F9** | Restart | **Ctrl-S** | Character sheet (stats) |
| **Ctrl-Q** | Quit | **Ctrl-T** | Time of day |
| **Ctrl-V** | Volume | **Ctrl-A** | Types "ask about" |
| **Ctrl-G** | About | **Ctrl-L** | Types "look at" |
| **+** / **=** / **−** | Faster / normal / slower animation | | |

**Movement:**
- Arrow keys or the numeric keypad walk the hero.
- Left mouse button walks to a point; right mouse button looks.
- `sneak` and `walk` switch movement style. Sneaking is slower and quieter.

### 3.2 Combat keys

Monster fights take place on a separate combat screen.

| Key | Action |
|---|---|
| **Up** | Attack |
| **Left / Right** | Dodge |
| **Down** | Block if you carry a shield. Parry if you hold a dagger. Otherwise a random dodge. |
| **Ctrl-C** | Cast. In combat only Flame Dart, Zap, Dazzle and Calm work, and only without a shield. |
| **Ctrl-E** | Escape. You can't escape the bear, Fred the troll, the archery-range fight or the fortress fights. |

### 3.3 Dag-Nab-It (the Thieves' Guild knife game)

| Key | Action |
|---|---|
| Left / Right | Set the throwing angle |
| Up / Down | Set the throwing force |
| Enter | Throw |

---

## 4. How the game works

### 4.1 Stats and skills

Every stat runs from 0 to 100. You improve a skill by **using it**, so climbing makes you a better
climber.

| Stat | What it governs |
|---|---|
| Strength | Melee damage, Health, how much you can carry |
| Intelligence | Mana, learning, conversations. Every puzzle you solve also trains Intelligence. |
| Agility | Hitting, dodging, Stamina, and the dexterity skills |
| Vitality | Health and Stamina |
| Luck | A general modifier on chance |
| Weapon Use | Hitting in combat |
| Parry | Blocking with a shield or parrying with a dagger |
| Dodge | Avoiding blows |
| Stealth | Sneaking past people and monsters |
| Pick Locks | Locks (and noses) |
| Throwing | Rocks, daggers, knocking things down |
| Climbing | Trees, walls, cliffs |
| Magic | Spell power, Mana |

**Derived values** come from the game's own formulas, and the repo's memory dump of a day-1 Thief
matches them:

| Value | Formula |
|---|---|
| Maximum Health | (Strength + 2 × Vitality) ÷ 3 |
| Maximum Stamina | (Agility + Vitality) ÷ 2 |
| Maximum Mana | (Intelligence + 2 × Magic) ÷ 3, or 0 if you have no Magic skill |
| Carrying capacity | 40 + Strength ÷ 2 |

**How practice works.** These details come from the decompiled scripts:
- Each skill attempt has a difficulty. You only learn from attempts **within about 50 points of
  your current skill**, and the closer the difficulty, the more you learn.
- A skill rises by 1–3 points once enough practice builds up.
- Practice also slowly raises the related attributes and your experience.

So an easy training spot eventually stops working, and you have to move on to harder ones
(section 9.2).

**Practice costs Stamina.** Every attempt from Weapon Use upward uses some up. With Stamina at zero,
more effort costs Health, and at zero Health you die of **"overwork"**. Rest before you collapse.

### 4.2 Health, Stamina and Mana

| Resource | Lost by | Regained by |
|---|---|---|
| Health | Wounds, falls, overwork | Rest, sleep, Healing potions |
| Stamina | Fighting, climbing, training | Rest, sleep, Vigor potions |
| Mana | Casting spells | Rest, sleep, Magic (mana) potions |

- **`rest`** passes 10 minutes and restores a little of each.
- **Sleeping** at night restores everything.
- **Erana's Peace** is a magically safe glade where you can sleep in the forest and be fully
  restored.

### 4.3 Money

The currency is **silvers** and **gold**; 1 gold is 10 silvers. You start with a few coins.

**Ways to earn money:**
- odd jobs, such as raking the castle stables for 5 silvers;
- selling to the Healer (section 7.6);
- monster loot, such as goblins (1–10 silvers), brigands (5–25) and trolls (20–50);
- treasure chests;
- the Thief's burglaries;
- rewards. The Healer's ring is worth 6 gold and 2 potions, and the Baron pays 50 gold.

### 4.4 Combat

Random monsters attack in the forest. **Which monsters you meet depends on your experience and the
time of day:**

| Experience | By day | By night |
|---|---|---|
| Under 1000 | Goblin, Saurus, Brigand | Goblin, Brigand, Mantray, Cheetaur |
| 1000–1999 | + Mantray, Cheetaur, Saurus Rex | + Saurus Rex, Troll |
| 2000 and up | Goblin, Brigand, Mantray, Cheetaur, Saurus Rex | Mantray, Cheetaur, Saurus Rex, Troll |

- Sauruses only come out by day and trolls only by night.
- **Early on, stay out of the forest at night.**
- A Fighter scores points for the first kill of each monster type (section 7.1).

### 4.5 Time, sleep and food

The game clock has eight named periods. Press **Ctrl-T** to see which one you are in.

| Period | Starts |
|---|---|
| Dawn | 05:00 |
| Mid-morning | 08:00 |
| Midday | 11:00 |
| Mid-afternoon | 14:00 |
| Sunset | 17:00 |
| Night is still young | 20:00 |
| Middle of the Night | 23:00 |
| Not yet Dawn | 02:00 |

**Sleep:**
- If the Middle of the Night arrives and you haven't slept, you get **"You are getting tired"**.
  Your Stamina stops recovering by itself.
- If it happens again, you get **"You are exhausted from lack of sleep"**. You then lose Stamina
  steadily and fight worse.
- **Safe places to sleep:**
  - your room at the inn (5 silvers);
  - Erana's Peace;
  - the castle, after you rescue Barnard.

  Sleeping in the open forest usually gets you killed.

**Food:** Rations are eaten automatically. Run out and you start to starve. Erana's Peace has fruit
you can eat once a day.

### 4.6 Magic (Magic User, or anyone with the Magic skill)

**Getting spells:**
- You **buy** scrolls from Zara's magic shop or **earn** them in the valley (section 7.3).
- Once you have learned a spell, casting it trains that spell's own skill.
- Better spell skill means more power and a better chance of success.

**Casting:**
- Type `cast <spell>` or press **Ctrl-C**.
- Some spells are aimed, like Fetch or Trigger on a target.

### 4.7 Puzzle Points

Most good deeds score points, and each one only scores once. Each class can reach exactly **500**:
- 450 points are open to every class;
- the other 50 points belong to your class.

The game also **takes points away** for killing the cursed bear (−25), letting the fox die (−10)
and other bad behaviour. The full list is in section 7.1.

---

## 5. Walkthrough

> **Full spoilers from here on.** Points are given in brackets.
>
> The order below follows the CyricZ EGA FAQ and matches the scripts. The game is open-ended, so
> most steps can be done in another order.
>
> Class-specific alternatives are marked **[F]** Fighter, **[M]** Magic User and **[T]** Thief.

### 5.1 Day 1 — the town of Spielburg

**Talk to everyone in town:**
1. Enter town (1). Talk to the **Sheriff** (1).
2. **Hero's Tale Inn:**
   - Question **Shameen** (1). Wait for **Shema** and **order food** (1).
   - Ask about **Abdulla Doo**, a merchant who arrives at night.
3. **Magic shop** (west end of Main Street): question **Zara** (1).
   - **[M]** Buy **Open** (30 silvers) and **Fetch** (40). Buy **Flame Dart** (60) later.
4. **Adventurers' Guild:**
   - Read the **Adventurers' Log** (4) and **sign it** (1).
   - Read the **Quest Board** (6) and question the Guildmaster, **Wolfgang** (1).
5. **Market:** question **Hilde** (1) and **buy apples** (3). Ten apples cost one silver. You
   eventually need **50 apples** for the frost giant.
6. **Dry goods:** question **Kaspar** (1).
7. **Alley off Tavern Street:** question the beggar **Sam** (1) and **give him a silver** (1).
   Ask him about night and the brigands.
8. **Tavern:** take the **note** by the centre stool (2). Leave the drinks alone:

   | Drink | Effect |
   |---|---|
   | Troll's Sweat | Gets you thrown out (−5) |
   | Dragon's Breath | Kills you |

**At sunset:**
1. Be at the inn when **Abdulla Doo** appears. **Question him** (5) and **give him money, food or
   drink** (2).
2. **Stay the night** (1).

### 5.2 Day 2 — the outskirts

1. **Leave town** for the first time (1).
2. **Bruno** loiters outside the gate and sells information. Question him (2).
   - His directions are worth a silver.
   - His "Thieves' Guild" tip is a lie.
   - His "brigand fortress" tip is misleading.
3. **The fox.** Walk the road toward the avalanche and back until you find a **trapped fox**.
   Free it for advice (10). If you let it die you lose 10 points.
4. **The Healer's hut:**
   1. Question the **Healer** about potions, components and her ring (2).
   2. Her lost **ring** is in the **bird's nest** in the tree outside:
      - **[F]** throw rocks at the nest;
      - **[M]** cast Fetch;
      - **[T]** climb the tree and get the nest.

      Return the ring (10) for **6 gold and two Healing potions**.
5. **Heinrich's farm:** question **Heinrich** (1), including about the **leader** (3).
6. **Castle Spielburg:**
   1. Question the gatekeeper **Karl** (5) and go in (1).
   2. Question the **Weapon Master** (1).
      - **[F]** Lessons cost 1 gold each and train Weapon Use and Parry.
      - Beating him in a lesson is worth 10 points.
   3. **Work in the stables** (5). It pays 5 silvers and gives you a bed for the night.

### 5.3 Exploring the valley

These places can be done in any order. Most of them are best done in daylight.

- **Erana's Peace.**
  - Sleeping here is always safe and fully restores you. **[M]** It is worth 5 points the first
    time.
  - Eat **Erana's fruit** (2) once a day.
  - Pick **flowers** for the Healer and for the Dispel Potion.
  - **[M]** Cast **Open** on the runestone to find the **Calm** scroll (4). Non-mages can't use it.
- **Mushroom ring.**
  - Pick the **mushrooms** (3) to sell to the Healer.
  - By **night** you can meet the fairies there (section 5.4).
- **Snow field.** **Brauggi** the frost giant trades the **Glowing Gem** for **50 apples** (8).
- **Spiegelsee**, a lake. Stopping to admire it is worth 1 point.
- **Meep's Peep**, home of the Meeps. Talk to the **Green Meep** (1).
  - **[M]** Ask about magic to learn **Detect Magic** (4).
  - Everyone asks about **green fur** later (5).
- **Flying Falls and Henry the Hermit.**
  - Fill an **empty flask** at the falls to get **Flying Water** (3).
  - Above the falls is Henry's cave door. Reveal it:
    - **[F]** hit the door with rocks three times;
    - **[T]** climb up;
    - **[M]** cast **Detect Magic** to reveal the ladder.
  - **Stand to the right of the door.** It swings outward and knocks careless heroes off the
    cliff.
  - Knock (1), enter (5) and question **Henry** (2). Ask about the cave, magic and the brigands.
  - **[M]** Henry teaches **Trigger** (4).
- **Zauberberg, the wizard Erasmus's mountain.** A **gargoyle** guards the house and asks three
  questions (section 7.7). Answer them, then **enter** (3) and **question Erasmus** (1) and his rat
  familiar **Fenrus**.
  - **[M]** If you have Open, Fetch, Trigger and Flame Dart, play **Mage's Maze** against Erasmus
    (5). Race your token to the exit before his gets there. **Winning (12) teaches Dazzle.**

### 5.4 Baba Yaga, first visit

1. Buy **Undead Unguent** from the Healer for 100 silvers.
2. **Baba Yaga's hut** stands on chicken legs behind a gate guarded by a talking skull,
   **Bonehead**.
   1. Ask Bonehead about a deal and accept (2).
   2. **Give him the Glowing Gem** (10).
   3. Say the rhyme **`Hut of brown, now sit down`** and the hut sits (7).
   4. Enter (2).
3. Baba Yaga demands a **mandrake root**, or else.
4. **The mandrake.**
   1. Go to the **graveyard** during the **Middle of the Night** (from 23:00).
   2. **Rub on the Undead Unguent** before you go in (2). Without it the ghosts drain you.
   3. Pull the **mandrake** from the grave (6).
   - If you pull it at another time of night you still get a root. The game hints you may have
     done it wrong ("You wonder if you did this right").
   - In the EGA version, falling into the open grave is a death.
5. Return to Baba Yaga and **give her the mandrake** (3). She lets you go.

### 5.5 The Dispel Potion (five ingredients)

**The Dryad:**
1. Follow the **white stag** to the **Dryad's tree** in the south-west.
2. Tell her you are a friend of the forest (1).
3. She asks for a seed from the **Spore-Spitting Spirea**, which is to the north. Do **not** hack
   the plant (−10). Get a seed:
   - **[F]** throw rocks;
   - **[M]** cast Fetch;
   - **[T]** climb the rock and `catch seed`.

   The Spirea seed is worth 8 points.
4. **Give the seed to the Dryad** (7). She gives you the **Dispel Potion recipe**, and a
   **magic acorn** drops from her tree. **Take it before you leave the screen** (1), or it is gone.
   Do not eat it (−5).

**Gather the five ingredients:**

| Ingredient | Where |
|---|---|
| **Flowers** | Erana's Peace |
| **Green fur** | Ask the Green Meep about fur at Meep's Peep |
| **Fairy dust** | The mushroom ring at **night**. Say `dance`, dance with the fairies (3), then ask about dust (8). You need an **empty flask**. |
| **Magic acorn** | From the Dryad's tree |
| **Flying water** | Fill an empty flask at Flying Falls |

**Get the potion:**
1. Give the ingredients to the **Healer**. Each one scores points; the green fur, fairy dust and
   flying water are worth 2 apiece, and the acorn 5.
2. Leave, then come back to collect the **Dispel Potion** (7).

> The troll beard and cheetaur claws are **not** potion ingredients. You can sell them to the
> Healer, and she pays two Healing potions for a troll beard.

### 5.6 The cave: the ogre, the kobold and the bear

1. **The ogre** guards the cave mouth. His **chest** holds 1 gold and 43 silvers.
   - **[F]** fight him;
   - **[M]** Calm him;
   - **[T]** open the chest with a lockpick after he is dealt with.
2. **The bear** is chained inside. **Do not kill it (−25).**
   - Feed it a **ration, apple or vegetable**, or **[M]** cast **Calm** (5).
   - Then go past into the kobold's area (2).
3. **The kobold** wears the **key** around his neck. Getting it is worth 7.
   - **[F]** kill him (10);
   - **[M]** kill him with Flame Dart from range (10), or Fetch the key;
   - **[T]** sneak up and lift the key without a fight.
4. **The kobold's chest** is trapped.
   - **[M]** cast Detect Magic, then Trigger or Open it from a distance.
   - Others: save first.

   It holds 6 gold and 10 silvers (5).
5. Go back to the bear and **`unlock manacle`** (25). The bear turns back into **Barnard von
   Spielburg**, the Baron's son, and is magically taken home.
6. **Back at the castle**, see the Baron (10) and question him (3). Ask about himself, his family,
   the brigands and the prophecy. He rewards you with **50 gold**.
   - **[F]** Spend it on **chainmail** (3) at Kaspar's: 500 silvers, less 50 for your old leather
     armour.

### 5.7 The Thief's path (Thieves' Guild and burglary) **[T]**

**Joining the Guild:**
1. At **night**, go into the alley where a coin glints. **Sneak and Slink** jump you.
2. **`make thief sign`** (3). They give you the **password**, which is picked at random each game.
   - If you get mugged instead, you lose 10.
3. Give the password to **Crusher**, the tavern bouncer, to enter the Guild (5).
   - Saying "swordfish" to him is a joke that gets you thrown out.
4. Buy a **Thieves' License** from the Chief for 25 silvers (3).
5. Buy more **lock picks** (15 each) and the **Thieves' Tool Kit** (100, 3 points).

**Burglaries.** Each house is worth 5 points for picking its door at night. Train **Pick Locks
first** and save before each house.

- **Little old lady's house** (the easier one):
  - Search the desk, couch and purse, take the **pearls** and the **silver candlesticks** (1 point
    each).
  - **Pet or feed the cat** (3).
  - Don't threaten the cat and **don't go upstairs**.
- **Sheriff's house:**
  - Take the candelabra and the silver in the desk, and the music box (1 point each).
  - Take the **vase from the mantel BEFORE you move the painting**. The other way round, the vase
    falls and wakes the household.
  - The painting hides the **safe**. Open it and take the bag of silver (1 point each).
  - Don't go through the bedroom doors.

**Fencing and gambling:**
- **Fence** the loot to **Boris** at the Guild (3).
- **Dag-Nab-It.** Play the Chief at his knife game (3). Win a game with a bet of **25 or more** (5).
  Bets over 50 are refused.

Thief alternatives elsewhere: sneak past Toro the minotaur and climb the fortress gate, and lift the
kobold's key.

### 5.8 Spying on the brigands and finding the fortress

1. The tavern **note** sets up a meeting at the **archery range**. Go there at **midday**,
   approaching from the side (12). You overhear **Bruno** and the brigand **Brutus**, and learn
   the password **"Hiden Goseke"**.
2. Deal with them and search for **Brutus's key**.
3. **The secret entrance:**
   1. Go south past the **Antwerp**. Leave the Antwerp alone: if you fight it, it squashes you on
      the next screen unless you raise your weapon.
   2. Find the hidden door in the rock face. Open it with the key, Open, a lockpick or force (10).
   3. Say **`Hiden Goseke`** (5) and go in (2). **Fred the troll** backs off.
   4. **EGA only:** Fred's hoard of 30 silvers and 5 gold is down a side passage. Fred is much
      tougher than an ordinary troll.

### 5.9 The brigand fortress

Save before every room.

1. **The gate.** **Toro the minotaur** guards it.

   | Class | Method | Points |
   |---|---|---|
   | **[F]** | Fight him until he passes out, search him for 50 silvers, then bash the gate | 5 for knocking him out |
   | **[M]** | Cast **Calm** on him, then **Open** on the gate | — |
   | **[T]** | Sneak past (his peripheral vision is poor) and **climb the gate** | — |

   Entering the fortress is worth 8.
2. **The courtyard.**
   - Go **left**. Cross only the bridge marked **"Cross Here"**.
   - **`step over rope`** to avoid the tripwire. The other bridge and the rug are deadly.
3. **The mess hall** (8).
   1. **`close door`**.
   2. Wait for the brigands to start toward you, then **`move chair`**.
   3. When the first brigand passes the table, **`move candelabra`**.
   4. When the last one passes the left-hand chair, **`jump on table`**.
   5. Leave by the far door.
   - If you're caught on the table, grab the rope.
4. **The warlock's room** (8).
   1. The "warlock" is **Yorick**, the old court jester. Question him (2) and **ask about Elsa or
      Yorick** (8). He leaves.
   2. Get through the trick-door room:
      1. Door 1 leads to door 2.
      2. Door 3 leads to door 4.
      3. **Pull the chain** to open door 5.
      4. Go through door 5 to door 6.
      5. **Open door 7, step aside**, then go through it.
   - Trapdoors drop you out of the room. Type `stop` if you start sliding. The FAQs suggest maximum
     game speed for the passage.
5. **The leader's room** (12).
   1. **Throw the Dispel Potion at the brigand leader** (35). She is **Elsa von Spielburg**, the
      Baron's daughter, enchanted by Baba Yaga.
   2. Grab the **Magic Mirror** (10) and the two Healing potions before the door gives way.
   3. Leave by Yorick's passage.

### 5.10 Endgame

1. Return to **Baba Yaga's hut** by way of the Antwerp area. Bonehead lets you in.
2. Inside, type **`hold mirror`** (50). Her own curse bounces back, and she flies off on her mortar.
3. Go to the **castle** for the **Hero ceremony** (25). The ending leads into *Quest for Glory II*.
4. **Export your hero.** After the ending the game offers to save your hero for QfG2:
   - The default path is `a:glory1.sav`.
   - Under DOSBox, type a path on a mounted drive instead, e.g. `c:\glory1.sav`.
   - Keep the file, because QfG2 imports it.

### 5.11 Ways to die (a short checklist)

| Danger | Cause |
|---|---|
| Overwork | Training or fighting with no Stamina left, until Health hits 0 |
| Dragon's Breath | Drinking it at the tavern |
| The Thieves' Guild | Attacking anyone there, walking in front of a thrown knife, or cheating at Dag-Nab-It |
| `pick nose` | Trying it with a low Pick Locks skill |
| Burglary | Being caught: the old lady's upstairs, the Sheriff's bedrooms, or the painting before the vase |
| The fortress | The wrong bridge, the rug, the tripwire, or failing the mess-hall sequence |
| Henry's door | Standing in front of it |
| The graveyard | Going in without Undead Unguent, or falling in the grave (EGA) |
| The forest at night | Sleeping in the open |
| The Antwerp | Fighting it without raising your weapon |

---

## 6. Maps

**No maps are embedded in this guide.** The trainer's generated cluebook contains ten area maps
(`docs/maps/QuestForGlory1/`). They were rejected:
- They are hand-typed placeholder grids with no source.
- They name locations that do not exist in this game: an "Acker Berg Tavern", a "Bakery", a
  "Healer Johann", a "Mead Maze".
- They contradict the walkthrough.

For your own mapping, here is the list of locations with the room numbers the debug teleport
(section 9.1) uses. This is data from the game's scripts, not map geometry.

| Room(s) | Location | Room(s) | Location |
|---|---|---|---|
| 300 | Main Street, Spielburg | 54–55 | Healer's hut (outside / inside) |
| 301 | Hero's Tale Inn | 53 | Heinrich's farm |
| 311 | Adventurers' Guild | 37–41, 141 | Castle Spielburg (141 = Baron's hall) |
| 313 | Little old lady's house | 10 | Erana's Peace |
| 314 | Zara's magic shop | 13 | The ogre |
| 320 | Market | 14–15 | Kobold cave |
| 321 | Sheriff's house | 21–22 | Baba Yaga's hut |
| 322 | Kaspar's dry goods | 28–31 | Zauberberg / Erasmus |
| 331 | Tavern | 32 | Mage's Maze |
| 332 | Thieves' Guild | 45 | Goblin camp |
| 333–334 | Alley | 58 | Brauggi (snow field) |
| 64 | Graveyard | 60 | Meep's Peep |
| 65–68 | Road from the pass to town | 70 | Fairy ring / mushrooms |
| 73 | Archery range | 76 | Dryad |
| 82 | Flying Falls | 83 | Henry's cave |
| 84 | Antwerp / secret door | 87 | Spiegelsee |
| 88–89 | Troll cave (Fred) | 91, 93–97 | Brigand fortress |

The SCI0 town screens are numbered from 300. The older advice that "no room above 97 exists" is
wrong.

---

## 7. Reference

### 7.1 The 500-point list (EGA 1.200)

Every award is paid once. This list comes from the decompiled game scripts, and the totals agree
with the CyricZ EGA FAQ point for point.

**Town — all classes (34 points):**

| Points | Action |
|---|---|
| 1 | Enter town |
| 1 | Question the Sheriff |
| 1 | Question Shameen |
| 1 | Order food at the inn |
| 1 | Stay the night at the inn |
| 5 | Question Abdulla Doo at night |
| 2 | Give Abdulla money, food or drink |
| 1 | Question Zara |
| 4 | Read the Adventurers' Log |
| 1 | Sign the Adventurers' Log |
| 1 | Question the Guildmaster |
| 6 | Read the Quest Board |
| 1 | Question Hilde |
| 3 | Buy apples |
| 1 | Question Kaspar |
| 1 | Question Sam |
| 1 | Give Sam money |
| 2 | Take the note in the tavern |

**Outskirts — all classes (126 points):**

| Points | Action |
|---|---|
| 1 | Leave town for the first time |
| 2 | Question Bruno |
| 10 | Free the fox |
| 12 | Spy on Bruno and Brutus at the archery range |
| 2 | Apply Undead Unguent at the cemetery |
| 6 | Get the mandrake |
| 3 | Healer: get her ring |
| 2 | Healer: question her |
| 10 | Healer: return the ring |
| 1 | Healer: sell mushrooms |
| 1 | Healer: sell flowers |
| 2 | Healer: sell claws |
| 2 | Healer: give her a troll beard |
| 5 | Healer: give her the acorn |
| 2 | Healer: give her the flying water |
| 2 | Healer: give her the green fur |
| 2 | Healer: give her the fairy dust |
| 7 | Healer: receive the Dispel Potion |
| 5 | Castle: question Karl |
| 1 | Castle: enter |
| 1 | Castle: question the Weapon Master |
| 5 | Castle: work in the stables |
| 10 | Castle: see the Baron after freeing Barnard |
| 3 | Castle: question the Baron |
| 25 | Castle: hero ceremony |
| 1 | Farm: question Heinrich |
| 3 | Farm: ask Heinrich about the leader |

**Valley — all classes (290 points):**

| Points | Action |
|---|---|
| 1 | Dryad: agree to help her |
| 7 | Dryad: give her the seed |
| 1 | Dryad: take the acorn |
| 3 | Fairy ring: pick the mushrooms |
| 1 | Fairy ring: question the fairies |
| 3 | Fairy ring: dance |
| 8 | Fairy ring: get the fairy dust |
| 1 | Green Meep: question it |
| 5 | Green Meep: get the green fur |
| 2 | Baba Yaga: deal with Bonehead |
| 10 | Baba Yaga: give Bonehead the gem |
| 7 | Baba Yaga: make the hut sit |
| 2 | Baba Yaga: enter the hut |
| 3 | Baba Yaga: give her the mandrake |
| 50 | Baba Yaga: turn her curse back with the mirror |
| 8 | Get the Spirea seed |
| 2 | Eat Erana's fruit |
| 5 | Cave: feed or Calm the bear |
| 2 | Cave: enter the kobold's area |
| 7 | Cave: get the key |
| 5 | Cave: the kobold's treasure |
| 25 | Cave: free the bear |
| 3 | Erasmus: enter his house |
| 1 | Erasmus: question him |
| 8 | Brauggi's gem |
| 1 | Spiegelsee |
| 3 | Flying water |
| 1 | Knock on Henry's door |
| 5 | Enter Henry's cave |
| 2 | Question Henry |
| 10 | Secret passage: open it |
| 5 | Secret passage: say the password |
| 2 | Secret passage: enter |
| 8 | Fortress: enter |
| 8 | Fortress: the main hall |
| 8 | Fortress: the warlock's room |
| 2 | Fortress: question the warlock |
| 8 | Fortress: ask about Elsa or Yorick |
| 12 | Fortress: the leader's room |
| 35 | Fortress: use Dispel on the leader |
| 10 | Fortress: take the mirror |

**Class points (50 each):**

| Fighter | Magic User | Thief |
|---|---|---|
| Kill the kobold 10 | Kill the kobold 10 | Make the thief sign 3 |
| First kills: goblin 1, saurus 1, brigand 1, mantray 2, saurus rex 4, cheetaur 4, troll 4, ogre 2 | Buy Open 2, Fetch 2, Flame Dart 2 | Enter the Guild 5; join (buy a license) 3; buy the tool kit 3; fence goods 3 |
| Knock out the minotaur 5 | Learn Detect Magic 4, Calm 4, Trigger 4 | Play Dag-Nab-It 3; win with a bet of 25+ 5 |
| Weapon Master lesson 3; beat him 10 | Sleep at Erana's Peace 5 | Old lady's house: break in 5, desk 1, couch 1, purse 1, pearls 1, candlesticks 1, pet/feed the cat 3 |
| Buy chainmail 3 | Play Mage's Maze 5; win 12 | Sheriff's house: break in 5, desk 1, candelabra 1, vase 1, music box 1, painting 1, open the safe 1, safe silver 1 |

**Penalties:**

| Action | Points |
|---|---|
| Kill the bear | −25 |
| Let the fox die | −10 |
| Hack the Spirea with a sword | −10 |
| Get drunk and thrown out of the tavern | −5 |
| Eat the magic acorn | −5 |
| Get mugged by Sneak and Slink (Thief) | −10 |

> The VGA remake's point list is slightly different. It has a known "extra points" bug from the
> Detect Magic scroll for non-mages. In EGA 1.200 that award is restricted to the Magic User.

### 7.2 Monsters

The stats come from the game's own combat scripts. Difficulty is the CyricZ FAQ's rating out of 10.

| Monster | Str / Agi / Vit / Weapon | ≈ Health | Difficulty | Loot / notes |
|---|---|---|---|---|
| Goblin | 30 / 25 / 30 / 30 | 30 | 2 | 1–10 silvers. Good practice. |
| Purple Saurus | 30 / 20 / 25 / 30 | 26 | 3 | Nothing. Daytime only. |
| Brigand | 30 / 40 / 30 / 30 | 30 | 5 | 5–25 silvers |
| Mantray | 50 / 70 / 40 / 50 | 43 | 5 | Nothing |
| Cheetaur | 70 / 70 / 50 / 40 | 56 | 9 | 4–10 claws. Sell them to the Healer. |
| Saurus Rex | 80 / 50 / 100 / 90 | 93 | 8 | Nothing |
| Troll | 80 / 40 / 60 / 65 | 66 | 8 | 20–50 silvers and a beard. Night only. |
| Ogre (one) | 70 / 50 / 50 / 50 | 56 | 7 | Guards the cave chest |
| Toro the minotaur (one) | 80 / 60 / 100 / 70 | 93 | 10 | 50 silvers. Guards the fortress gate. |
| Bear / Barnard (one) | 70 / 40 / 65 / 50 | 66 | 7 | **Never kill** |
| Kobold (one) | Spell duel | — | 6 | Carries the cave key |
| Fred the troll (one) | — | — | "Much tougher than a normal troll" | Guards the secret passage (EGA hoard) |

**Hazards you shouldn't fight:** the Antwerp, the graveyard ghosts and the night gaunts.

### 7.3 Spells

| Spell | Mana | Where you get it | Effect |
|---|---|---|---|
| Open | 2 | Zara, 30 silvers | Opens locks, chests and gates |
| Detect Magic | 2 | The Green Meep (ask about magic) | Shows magic: Henry's ladder, trapped chests |
| Trigger | 3 | Henry the Hermit | Sets off magic and traps from a distance |
| Dazzle | 3 | Erasmus, for winning Mage's Maze | Blinds an opponent |
| Zap | 3 | Known at the start (Magic User) | Charges your weapon for extra damage |
| Calm | 4 | Under the runestone at Erana's Peace (needs Open) | Pacifies a creature (the bear, the ogre, Toro) |
| Flame Dart | 5 | Zara, 60 silvers | A ranged fire bolt. Kills the kobold. |
| Fetch | 5 | Zara, 40 silvers | Brings a small object to you (the nest, the seed, the key) |

In combat, only Flame Dart, Zap, Dazzle and Calm can be cast, and only without a shield. The CyricZ
FAQ warns against Calm in melee.

### 7.4 Debug item and stat numbers

Use these with the debug mode in section 9.1. Inventory item numbers (Alt-I):

| # | Item | # | Item | # | Item |
|---|---|---|---|---|---|
| 1 | silver | 15 | candelabra | 29 | flask of water |
| 2 | gold | 16 | music box | 30 | mushroom |
| 3 | ration | 17 | silver candlestick | 31 | cheetaur claw |
| 4 | mandrake | 18 | pearls | 32 | troll beard |
| 5 | brass key | 19 | gold ring | 33 | chainmail |
| 6 | broadsword | 20 | spirea seed | 34 | healing potion |
| 7 | dagger | 21 | rock | 35 | magic potion |
| 8 | leather armor | 22 | flower | 36 | vigor potion |
| 9 | shield | 23 | lock pick | 38 | dispel potion |
| 10 | paper | 24 | tool kit | 39 | undead unguent |
| 11 | apple | 25 | thieves' license | 40 | magic mirror |
| 12 | vegetable | 26 | empty flask | 41 | magic acorn |
| 13 | glowing gem | 27 | green fur | | |
| 14 | vase | 28 | fairy dust | | |

**Stat and skill numbers (Alt-K):**

| # | Stat | # | Stat | # | Stat |
|---|---|---|---|---|---|
| 0 | Strength | 9 | Pick Locks | 17 | Open |
| 1 | Intelligence | 10 | Throwing | 18 | Detect Magic |
| 2 | Agility | 11 | Climbing | 19 | Trigger |
| 3 | Vitality | 12 | Magic | 20 | Dazzle |
| 4 | Luck | 13 | Experience | 21 | Zap |
| 5 | Weapon Use | 14 | Health | 22 | Calm |
| 6 | Parry | 15 | Stamina | 23 | Flame Dart |
| 7 | Dodge | 16 | Mana | 24 | Fetch |
| 8 | Stealth | | | | |

Health and Stamina are stored internally as **2×** and **4×** the shown value, so enter them in
those units.

### 7.5 Shop prices (EGA 1.200)

| Shop | Prices |
|---|---|
| **Zara's magic shop** | Open 30, Fetch 40, Flame Dart 60. She also sells potions, at higher prices than the Healer. |
| **The Healer** | Healing potion 40, Magic (mana) potion 60, Vigor potion 20, Undead Unguent 100 |
| **Kaspar's dry goods** | Dagger 20, 5 rations for 5, empty flask 2, chainmail 500 (less 50 trade-in for leather armour) |
| **Hero's Tale Inn** | Meal 3, tea 1, room 5 |
| **Hilde (market)** | Vegetables 5 per silver, apples 10 per silver |
| **Tavern** | Ale 1, Troll's Sweat 5 (don't), Dragon's Breath 20 (really don't) |
| **Thieves' Guild** | License 25, lock pick 15, Thieves' Tool Kit 100 |
| **Bruno (outside the gate)** | Directions 1 silver, "Thieves' Guild" 1 gold (a lie), more about Baba Yaga 2 gold, "the fortress" 10 gold (misleading) |

All prices are in silvers unless they say gold.

### 7.6 What the Healer buys

| Item | She pays |
|---|---|
| Flowers | 5 silvers a flask |
| Mushrooms | 1 gold |
| Cheetaur claws | 5 silvers each |
| Troll beard | 2 Healing potions |
| Empty flasks | 1 silver each |

**What Boris the fence pays (Thieves' Guild):**

| Item | He pays |
|---|---|
| Glowing gem | 250 |
| Pearls | 100 |
| Candelabra | 75 |
| Vase | 40 |
| Gold ring | 35 |
| Music box | 30 |
| Candlestick | 25 |

Don't fence the gem or the ring: they are quest items.

### 7.7 Riddles and passwords

**Erasmus's gargoyle** asks three questions, drawn from this pool:

| Question | Answer |
|---|---|
| Your name | Your hero's name |
| Your quest | `hero` or `glory` |
| Favourite colour | `purple` |
| Whose spell protects the town | `Erana` |
| Whom do you seek | `Erasmus` |
| The Baron's first name | `Stefan` |
| The Thieves' Guild password | `I don't know` |

**Other words and phrases:**

| Phrase | Use |
|---|---|
| `Hut of brown, now sit down` | Makes Baba Yaga's hut sit |
| `Hiden Goseke` | The brigands' secret password (the secret passage) |
| The Thieves' Guild password | Chosen at random from seven words each game. Sneak and Slink tell you. |

**More on the Thieves' Guild password.**

- **EGA.** The game picks one of seven entries (numbered 0–6) from one text resource when a new
  game starts, so it changes from game to game, but not when you restore a save. You must type the
  word Sneak and Slink gave you. The seven possible passwords are **Schwertfisch**, **Ach du
  lieber**, **Schweinhund**, **Antwerp**, **Rheingold**, **Deutschmark** and **Purple Saurus**
  **[Verified]**. The 1.200 game-start script makes the random pick, and the words are text
  resource 257 of the October 1989 *Hero's Quest* floppies. No FAQ consulted lists them. Typing
  `swordfish` gets you thrown out (section 9.1).
- **VGA remake (for comparison).** The remake keeps the same seven words but fixes the password
  as **Schwertfisch**, German for "swordfish". It asks you to pick it from a list: Ach Du Lieber,
  Schweinhund, Antwerp, Rheingold, Schwertfisch, Purple Saurus. If you never learned it,
  Deutschmark takes Schwertfisch's place in the list and every choice fails. This comes from the
  remake's decompiled room script for the tavern.

---

## 8. Tips & strategy

- **Save constantly, and in several slots.** Save before every new screen in the forest, before
  every lock and before every fight. SCI0 saves are free and quick (F5 / F7).
- **Ask about everything.** Conversation points add up to dozens, and the answers carry most of
  the clues.
- **Sleep before 23:00 every night.** Exhaustion is a slow death spiral.
- **Train in safe places first** (section 9.2). A hero with Weapon Use, Agility and Vitality in
  the 50s–60s gets through the valley comfortably. The FAQs suggest about 60 in your main skills
  before the fortress.
- **One or two goblin fights a day** is enough early on. Your Stamina pays for every swing.
- **Keep empty flasks.** You need one for the fairy dust and one for the flying water.
- **Collect 50 apples early.** At ten for a silver they are cheap, and Brauggi's gem is a big
  point chunk.
- **Don't miss the one-chance items.** The Dryad's acorn vanishes if you leave the screen without
  it. The fox can die.
- **Night is for the fairies, the graveyard and the Thieves' Guild.** Otherwise, stay indoors.
- **Hybrids are fun.** A Fighter with Magic, or a Thief with Magic, can solve more puzzles their own
  way and gets more out of QfG2.
- **Keep your export file.** QfG2 imports your hero.

---

## 9. Cheats & exploits (no trainer needed)

**Tags used below.** **[Verified]** means two or more independent sources agree, or the decompiled
game scripts back a FAQ. **[Reported]** means a single source.

### 9.1 Built-in cheat codes, debug modes and launch switches

**The debug mode, "razzle dazzle root beer"** **[Verified]**. It is in every DOS EGA version
(1.000 to 1.200).

To turn it on:
1. At the parser prompt, type **`razzle dazzle root beer`** and press Enter. Nothing visible
   happens.
2. It **switches off every time you change rooms**, so retype it on each new screen.
3. **Typing it twice in the same room turns it off again.**

**Debug keys:**

| Key | Effect |
|---|---|
| `?` | Lists the debug keys |
| **Alt-T** | Teleport. Asks "Which room number?" (room list in section 6). A room number that doesn't exist crashes the game, so save first. |
| **Alt-B** | Shows and sets your silvers (reported maximum 9912) |
| **Alt-K** | Sets one stat or skill. Asks the stat number, then the value (table in 7.4). |
| **Alt-I** | Gives you an inventory item by number (table in 7.4) |
| **Alt-X** | "Makes Ego eXtra special": every stat and spell skill set to 80, experience 1900, Health, Stamina and Mana full |
| **Alt-S / Alt-E** | Show the cast list / the hero's position |
| **Alt-V / Alt-P / Alt-C** | Visual, priority and control screens (developer views) |
| **Alt-M** | Memory display |
| Shift + click | Shows the mouse coordinates |

**Debug mode in the VGA remake.** The remake has **no** typed phrase. Its debug script isn't
shipped, so this code does not work there. Some FAQs say it works "in either edition", which is
wrong for VGA.

**Hidden typed responses** **[Reported — decompiled scripts; the nose death is also in the CyricZ
FAQ]**:

| You type | What happens |
|---|---|
| `pick nose` (with a lockpick) | Rolls your Pick Locks skill against difficulty 40. Success: "You now have an open nose." Failure is a fatal cerebral haemorrhage. It makes a good test of your lock-picking. |
| `swordfish` to Crusher | "You're in the wrong movie", and he throws you out |
| Look at the bug on the opening notice screen | "Congratulations! You have discovered the first bug in this game." |

**Launch switches.** No gameplay command-line switches or configuration-file cheats are known for
the EGA game. The debug phrase above is the only built-in cheat.

### 9.2 Gameplay exploits and bugs

**Stat-training loops** **[Verified]**:

| Skill | Where to train | Notes |
|---|---|---|
| Pick Locks | The **Healer's barred door** | Safe, works in daylight, and nobody minds. It stops paying off at a middling level. `pick nose` is then a risky test at about 40. |
| Climbing | The Healer's tree, the town gate, or the archery target wall at night | Climbing tops out in the high 40s in EGA. No place was found that maxes it. |
| Throwing | Collect a stack of rocks and throw them at a target | Press `+` to speed up the animation. In a fight, back off to the screen edge, throw, close in and repeat. |
| Stealth | In a safe area, type `sneak` and `walk` alternately | |
| Weapon Use / Parry | **Weapon Master lessons** (1 gold each), sparring until your Stamina runs out | Goblin fights near the goblin camp also work. |
| Magic | Cast repeatedly and rest to refill | Practise Open, Detect and Trigger at Henry's door, and Zap, Fetch, Calm and Flame Dart in the forest. |

- **Remember the 50-point window** (section 4.1). Move to harder tasks as you improve.
- **Rest between sets.** Training on empty Stamina costs Health and can kill you ("Death from
  Overwork") **[Verified]**.

**Money:**

| Source | Details | Tag |
|---|---|---|
| **Dag-Nab-It** | Bets over 50 are refused. A win pays double your bet, and a tie on a bet of 25 or less doubles it. Once you are about 100 ahead the Chief gets better. Bet in the 25–45 range and save before each game. | [Verified] — scripts plus a Sierra hints page |
| **Burglary and fencing** | The two houses yield roughly 300+ silvers in loot and cash. All stolen goods fence for about 295 in EGA (much more in VGA). | [Verified] |
| **Fred's hoard** | 30 silvers and 5 gold, EGA only (removed in VGA) | [Verified] |
| **Healer sales** | Flowers, mushrooms, claws and beards are steady income. The "infinite mushroom gold" trick some FAQs mention is **VGA only**. | [Reported] |

**Free food.** Erana's fruit can be eaten once a day and saves rations **[Verified]**.

**Skip the bear fight.** An apple, a vegetable or a ration gets you past the bear without a fight
or a penalty **[Verified]**.

**Bugs:**
- **Alt-T** can throw an "Oops" error and quit to DOS **[Reported]**.
- **Memory fragmentation** can, rarely, kill the hero on a room change with the message "Bitten by
  a program bug". With debug mode on you get a dialog box instead. Saving often is the cure
  **[Reported — scripts]**.

### 9.3 Save and file tricks

- **Save-scumming works everywhere.** Save before each lock, theft, Dag-Nab-It bet, risky climb or
  first fight, and restore on failure. Nothing in the game punishes reloading **[Verified]**.
- **Character creation trick (EGA)** **[Reported]**. On the creation screen, press `+` twice on an
  untrained skill, then `−` once. It is left at 1 instead of costing the full price, which lets you
  dabble in up to four extra skills.
- **Animation speed** **[Verified]**. `+` makes long training sessions (rock throwing, climbing)
  quicker. Some puzzles, like the warlock's passage, are easier at maximum speed. `=` resets it.
- **DOSBox speed.** The EGA game paces itself, so the default `cycles=auto` is fine. If training
  animations crawl, use the game's `+` key rather than raising DOSBox cycles. Timing-sensitive
  scenes are a known **VGA** problem, not an EGA one **[Reported]**.
- **Back up `glory1.sav`.** The export file is what QfG2 imports. Copy it somewhere safe before
  experimenting **[Verified — game script and FAQ]**.
- **No copy protection** to worry about (section 1).

For direct memory/save editing, see the [Quest for Glory I trainer](../QuestForGlory1Trainer/README.md).

---

## 10. Sources

**Confidence legend:**
- **[Verified]**: two independent sources agree, or the decompiled game scripts confirm a
  published FAQ.
- **[Reported]**: one source only.
- Numbers marked as coming from the scripts were read from the community decompilation of the DOS
  EGA 1.200 scripts.

**Sources:**
- **Decompiled SCI scripts.** Sluicebox's decompilations of QfG1 DOS EGA 1.000–1.200 and of the
  VGA 2.000 release. Used for the debug mode, point list, monster stats, prices and formulas.
  <https://github.com/sluicebox/sci-scripts/tree/main/qfg1-dos-1.200/src>
- **CyricZ, *Hero's Quest* EGA FAQ v1.0** (mirror of the GameFAQs FAQ). Used for the walkthrough,
  point list, gargoyle answers and deaths.
  <https://rpggamers.com/walkthrough/hero-s-quest-so-you-want-to-be-a-hero-8>
- **Johnny Vogler, *Hero's Quest* walkthrough (EGA edition).**
  <https://rpggamers.com/walkthrough/hero-s-quest-so-you-want-to-be-a-hero-7>
- **Spoiler Centre cheat file** (debug mode, room and item numbers).
  <https://rpggamers.com/walkthrough/hero-s-quest-so-you-want-to-be-a-hero-cheats>
- **Hill Billy & Golden One walkthrough.**
  <https://rpggamers.com/walkthrough/hero-s-quest-so-you-want-to-be-a-hero-2>
- **Avi Machness point list (VGA)**, used for the EGA/VGA comparison.
  <https://rpggamers.com/walkthrough/hero-s-quest-1-so-you-want-to-be-a-hero-5>
- **Sierra Help.**
  - Debug modes: <https://sierrahelp.com/Cheats/DebugModes.html>
  - Skill hints: <https://sierrahelp.com/Hints/QfG1Skill.html>
  - Technical page: <https://wiki.sierrahelp.com/index.php/Hero%27s_Quest:_So_You_Want_to_Be_a_Hero_Technical>
  - Release notes: <https://wiki.sierrahelp.com/index.php/Quest_for_Glory_I>
- **SCI Wiki, SCI Debug Modes.** <https://sciwiki.sierrahelp.com/index.php/SCI_Debug_Modes>
- **Tartarus (RPGClassics), EGA vs VGA differences.**
  <https://tartarus.rpgclassics.com/qfg1/egavga.shtml>
- **CRPG Addict, revisiting QfG1.**
  <https://crpgaddict.blogspot.com/2014/06/revisiting-quest-for-glory-so-you-want.html>
- **Wikipedia.** <https://en.wikipedia.org/wiki/Quest_for_Glory:_So_You_Want_to_Be_a_Hero>
- **GOG store page.** <https://www.gog.com/en/game/quest_for_glory>
- **This repository.** The `QuestForGlory1Trainer` memory-dump notes confirm the Health, Stamina,
  Mana and carry-weight formulas against a live day-1 Thief.
- **Sluicebox's decompilation of the VGA remake** (`qfg1vga-dos-2.000`), tavern room script
  `rm331.sc`: the fixed Schwertfisch password and the remake's password list (section 7.7).
  <https://github.com/sluicebox/sci-scripts/tree/main/qfg1vga-dos-2.000/src>
- **EGA 1.200 game-start script** `n001.sc` (`InitGame`): the random pick of one of seven passwords.
  <https://github.com/sluicebox/sci-scripts/blob/main/qfg1-dos-1.200/src/n001.sc>
- **Steam store page, *Quest for Glory 1–5*** (both QfG1 versions included).
  <https://store.steampowered.com/app/502750/>
- **Hero's Quest DOS floppy images** (October 1989 release, Internet Archive item
  `001950-HerosQuestSoYouWantToBeAHero`). Text resource 257 holds the seven Thieves' Guild
  passwords; it is stored uncompressed in `RESOURCE.010`.
  <https://archive.org/details/001950-HerosQuestSoYouWantToBeAHero>
- A web search for a published list of the EGA passwords, plus the UHS hints page and the CyricZ
  FAQ, found none, which is why the game data was read directly.

### Corrections to earlier material in this repo

The trainer's own documents were written before this guide and disagree with the game in these
places. This guide follows the decompiled EGA scripts.

- **Old strategy guide** (`QuestForGlory1Trainer/docs/StrategyGuide.md`):
  - It describes the **1992 VGA remake** (mouse controls and all), but the trainer targets the
    **EGA SCI0** game.
  - It says there is "no fail-state" and that you cannot die. The EGA game has dozens of deaths
    (section 5.11).
  - It calls the inn the "Dry Grape Inn". The inn is the **Hero's Tale Inn**, run by Shameen and
    Shema.
  - It frees Elsa with the Magic Mirror plus the Magic Acorn. She is freed with the **Dispel
    Potion** (section 5.9). The mirror is what you take to Baba Yaga.
  - It puts **Barnard** in the brigand dungeon and calls the bear in the cave "Elsa in bear form".
    Barnard **is** the cursed bear in the kobold cave (section 5.6); Elsa is the brigand leader.
  - Its spell list has **Force Bolt**, **Levitate** and **Lightning Ball**. None of them is in
    QfG1 (section 7.3).
  - It invents a **Saurus Rex arena** challenge, a **Fairy Ruby** theft from the magic shop as the
    guild initiation, and a "Day 14–16" point after which the game becomes **unwinnable**. None of
    these is in the game.
  - Its function keys are wrong: it lists F3 to load and F4 to save. Save is **F5** and restore is
    **F7** (section 3).
- **Old reverse-engineering notes** (`QuestForGlory1Trainer/docs/ReverseEngineering.md`):
  - The time-of-day table is wrong; use section 4.5.
  - Most room numbers are wrong. Town rooms are numbered **300 and up** (the inn is 301, the
    tavern 331), and Erana's Peace is room **10**, not 100. The notes put the inn at rooms 21–22,
    which are Baba Yaga's hut. The room list in section 6 comes from the decompiled scripts; use it
    with the debug teleport, and save first.
