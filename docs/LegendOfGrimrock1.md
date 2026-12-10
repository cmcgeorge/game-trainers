# Legend of Grimrock — Clue Book & Strategy Guide

*Almost Human, 2012 · Covers: Windows, Steam release v1.3.7 (the final patch). The thirteen-level campaign.*

> **Spoiler levels.** Sections 1–4 are spoiler-light. Section 5 (Walkthrough) is a full spoiler: every secret, puzzle solution and the ending.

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

**Premise.** Every year the king's men gather the strongest prisoners in the realm and throw them
into the **Gaping Maw**, the pit at the top of **Mount Grimrock**. If they ever come back out, they
are pardoned. Nobody has. You control four shackled prisoners with nothing but rags. A voice in your
dreams tells you to go deeper and "find the mechanism".

**Win condition.** Get through thirteen levels of tunnels, temples, a prison and a cemetery, and
destroy the thing at the bottom of the mountain. That thing is a clockwork cube, the voice from your
dreams.

**What kind of game.**
- A **real-time, grid-based, first-person dungeon crawler** in the *Dungeon Master* and *Eye of the
  Beholder* tradition.
- The party of four moves as one square: two in front, two behind.
- The game is made of puzzles (pressure plates, levers, hidden switches, riddles, timed runs),
  **71 secrets**, **7 treasures**, **10 iron doors** and **16 Toorum's notes**.
- There is real-time combat against telegraphed monster attacks.

**Versions.**
- Windows (Steam and GOG) came out in April 2012. Mac, Linux and iPad versions followed.
- **1.3.7** is the final PC patch, and it reports its own version string as `1.3.7`.
- The engine includes a **dungeon editor** and **mod** support. The editor ships with the game and
  community dungeons load from the main menu.

**Running it today.**
- It runs natively on modern Windows, and there is no in-game copy-protection check.
- Settings live in `Documents\Almost Human\Legend of Grimrock\grimrock.cfg`. That is also where the
  developer console is switched on (section 9.1).
- The Steam package includes `extras\` with the **manual**, a **world map** poster, and **graph
  paper** for hand-mapping (useful in Old School mode).

---

## 2. Getting started

### 2.1 New-game options

These **can't be changed once the game starts**.

| Option | Effect |
|---|---|
| **Difficulty: Easy / Normal / Hard** | Changes combat only. The manual says only that Easy lets you "breeze through the combat". The Grimrock wiki says it scales monster damage, speed and aggressiveness. A player summary adds monster health on Easy, and GOG players report that on Hard monsters hit harder and take longer to kill. Puzzles, items and monster numbers are reported unchanged. Finishing on Hard earns the *Hard Boiled* achievement. |
| **Old School mode** | **Turns off the automap completely**. You map by hand on the supplied graph paper. |
| **Pre-made party** or **create characters** | Every option on the creation screen has a tooltip |

### 2.2 Races

All attributes start at 10 for a Human. The repository's live read of a Human champion confirms the
Human row; the others come from GameBanshee.

| Race | Attributes | Skill points at start | Special |
|---|---|---|---|
| **Human** | Str 10, Dex 10, Vit 10, Will 10 | **4** | — |
| **Minotaur** | Str 15, Dex 6, Vit 14, Will 7 | **1** (GameBanshee and Crimson Tear agree; the trainer's old strategy guide's 3 is wrong) | **Head Hunter**: +3 Attack Power per **skull** carried. Accuracy −4. Eats about 20 % more (Crimson Tear). |
| **Lizardman** | Dex 12, Will 9 (others 10) | 3 | Evasion bonus. Lower energy. |
| **Insectoid** | Str 8, Dex 11, Vit 8, Will 14 | 3 | **Natural Armor**: +5 Protection. Eats about 15 % less (GameBanshee and Crimson Tear). |

A Minotaur's single starting point is the reason to give him the **Skilled** trait: it lifts him to
four, which is what an unskilled Human starts with.

### 2.3 Classes

| Class | Skills |
|---|---|
| **Fighter** | Athletics, Armors, Axes, Maces, Swords, Unarmed Combat |
| **Rogue** | Assassination, Daggers, Dodge, Missile Weapons, Throwing Weapons, Unarmed Combat. Only rogues can backstab. |
| **Mage** | Spellcraft, Fire, Air, Ice and Earth Magic, Staff Defense |

### 2.4 Traits

You pick **two** at creation. The effects are from the game's own talent table.

| Trait | Effect |
|---|---|
| **Skilled** | +3 skill points. The strongest general pick. |
| **Aura** | +15 Energy. Near-essential for a caster. |
| Athletic / Agile / Healthy / Strong Mind | +2 Strength / Dexterity / Vitality / Willpower |
| Tough | +15 Health |
| Aggressive | +4 Attack Power |
| Evasive | +7 Evasion |
| Fist Fighter | +6 Attack Power when unarmed |
| Daemon Ancestor / Cold-blooded / Poison Resistant | +25 Resist Fire / Cold / Poison |
| Head Hunter | Minotaur only (see above) |
| Natural Armor | Insectoid only (see above) |

### 2.5 A party that works

Only the **front row can melee**, and both rows can throw, shoot and cast. A dependable shape:

| Slot | Build |
|---|---|
| Front left | Human Fighter (Skilled + Athletic): Swords, Armors, Athletics |
| Front right | Minotaur Fighter (Skilled + Head Hunter): Axes or Maces, Armors |
| Back left | Human Rogue (Skilled + Agile): Throwing and Missile Weapons, Dodge (or Assassination for Reach Attack) |
| Back right | Human Mage (Skilled + Aura): Spellcraft to 5 first, then Fire (Fireball at 13) |

One mage is plenty for a first run. Two front-liners with real armour keep everyone alive.

### 2.6 The first hour (Level 1)

1. **Take the torch** from its holder. The door opens.
2. **Pick up everything.** Rocks are throwing weapons and weights for pressure plates.
3. **Learn the waltz** on the slow snails: attack, step sideways, attack again (section 4.2).
4. **Rest** (R) only when you need to. Resting eats food.
5. **Find the first Crystal of Life** (south of the Iron Door) and touch it. It heals and
   resurrects.

---

## 3. Controls

**Default keys** (from the manual; rebind them in Options):

| Key | Action |
|---|---|
| **W / S** | Move forward / back |
| **A / D** | Strafe left / right |
| **Q / E** | Turn left / right |
| **R** | Rest (any key interrupts) |
| **Tab** | Map |
| **1 / 2 / 3 / 4** | Character sheets |
| **Esc** | Pause menu |

**Mouse:**
- **Left-click** an item to pick it up, put it in a slot, place it in an alcove, or throw it into
  the view.
- **Right-click** a hand slot to **attack** with the weapon in it. For a mage, right-click the
  **empty hand or a staff/orb** to open the **rune panel**.
- **Right-click** a consumable in the inventory, or drop it on a portrait, to eat or drink it.
- **Drag portraits** to change the marching order.
- **Click walls** to press buttons, pull levers, read inscriptions and take torches.

**Casting:** open the rune panel, click the runes in any order (the set matters, not the order),
then click Cast.

---

## 4. How the game works

### 4.1 Attributes and derived values

| Attribute | Effect |
|---|---|
| Strength | +1 Attack Power per 2 points. **Carry capacity = 3 kg × Strength.** |
| Dexterity | +1 Accuracy per point, and +2 Evasion per point above 12 |
| Vitality | About +2.5 Health per point |
| Willpower | About +2.5 Energy per point |

**Load:**
- **Burdened** (slower, hungrier) from **85 % of capacity**.
- **Overloaded** (can't move) above 100 %.
- **Porter** (Athletics 20) adds 15 kg.

### 4.2 Combat: the waltz

The fighting is **real-time on a grid**. Most monsters wind up, swing at the square in front of
them, then pause.

- **The waltz.** Attack, sidestep, attack the flank, sidestep again. A blow aimed at the square you
  just left hits nothing. The repository's strategy notes call it "how the game is designed to be
  played". Reviewers call it exploitable AI (section 9.2).
- **Doorways, corners and pillars are tools.** Monsters can't cut corners. Pull one enemy out of a
  group.
- **Cooldown decides damage.** Each weapon has a cooldown. Divide attack power by cooldown before
  you swap weapons. The Longbow (19 / 4.5 s) beats the Crossbow (20 / 5.5 s).
- **Rows.** Swap a wounded front-liner to the back. They can keep throwing or shooting.
  **Assassination 12** (Reach Attack) lets a back-row character melee.
- **Energy** fuels spells and special attacks. With no energy, weapons only make basic attacks and
  mages can't cast.
- **Experience** goes to the characters who damaged the monster.

### 4.3 Health, death and Crystals of Life

- If a champion's Health reaches 0, that champion dies.
- **Crystals of Life** resurrect dead champions, fully heal the party and cure conditions. They are
  the **only** way back from death. A used crystal goes dark and recharges in about two minutes
  (Grimrock wiki), so you can use each one as often as you like.
- **On Hard** no source consulted says crystals behave any differently: the difficulty sources only
  describe monster changes. One-use crystals ("Single-Use Crystals") and save-only-at-crystals
  ("Ironman") are **Legend of Grimrock II** options and do not exist in this game.
- Health and Energy regenerate slowly, and faster while **resting**. They **don't** regenerate at
  all while **Diseased** or **Starving**.

### 4.4 Food

- A food bar drains as you act and rest. It goes from green, to yellow (hungry, no penalty yet), to
  red (**starving**). Starving stops regeneration and **halves Attack Power**.
- Food rate depends on race. **Athletics 10** (Endurance) cuts consumption by 25 %, and Burdened
  increases it.
- Some respawning monsters drop food: the snails on Level 6 and the Ice Lizards on Level 9.

### 4.5 Levels and skills

- **Level 2 needs 850 XP.** Each later level costs more; the game's formula grows by a factor of
  about 1.37 per level.
- The **Spirit Mirror Pendant** gives +25 % XP. A **cursed** champion gains **no** XP.
- Each level-up raises Health and Energy and gives **skill points**.
- Skills run **0–50**. The important rewards come at **milestones**, for example:
  - Athletics 10: Endurance;
  - Armors 8 and 16: armour proficiency;
  - Spellcraft 5: Light and Darkness;
  - Fire Magic 13: Fireball;
  - Swords 50: double attack speed;
  - Assassination 12: Reach Attack.

  Commit each character to one weapon skill. Full ladders are in section 7.2.

### 4.6 Magic

- Spells are combinations of **nine runes** on a 3 × 3 board (section 6).
- To cast one you need the **runes** and enough **skill** in its school. Scrolls *show* you the
  combinations, but once you know them you can cast without the scroll, and you can also find them
  by experimenting.
- The **Light** spell (Spellcraft 5) ends your dependence on torches, which burn out.

### 4.7 Alchemy

- You need a **Mortar & Pestle**. The game's **only one** is near the exit of Level 2.
- You also need empty **flasks** and herbs.
- Right-click the mortar to open the mixing panel. Recipes are in section 7.5.

### 4.8 Conditions

| Condition | Effect |
|---|---|
| Poisoned | Damage over time |
| Diseased | No regeneration |
| Paralyzed | Can't act |
| Cursed | No XP |
| Blind | Accuracy −50 |
| Slow | Cooldowns doubled |
| Starving | No regeneration, Attack Power halved |
| Burdened / Overloaded | Load penalties |
| Hastened | Cooldowns halved |
| Rage | Attack Power +10, Evasion −10 |
| Detect Monsters | Shows monsters |
| Invisibility | Hidden |
| Fire / Shock / Poison / Frost Shield | +Resistance |

### 4.9 Collectables tracked by the game

The end-of-game statistics count:
- **secrets found** (71);
- **treasures** (7, plus the "Treasure Hunter" achievement);
- **Toorum's notes** (16, all on Levels 3–10);
- **skulls**, which matter for a Minotaur's Head Hunter;
- **iron doors opened** (10, one each on Levels 1–10).

---

## 5. Walkthrough

> **Full spoilers.** Solutions come from the GameBanshee and Crimson Tear walkthroughs and are
> cross-checked between them. **⚠** marks the places where they disagree. The level names are the
> game's own.
>
> Secrets are numbered across the whole game, **#1–#71**. A few secrets count on the level you
> enter them from but are physically on the level below.

**Secrets per level:**

| Level | Name | Secrets |
|---|---|---|
| 1 | Into the Dark | 3 (#1–3) |
| 2 | Old Tunnels | 6 (#4–9) |
| 3 | Pillars of Light | 9 (#10–18) |
| 4 | Archives | 7 (#19–25) |
| 5 | Hallways | 7 (#26–32) |
| 6 | Trapped | 12 (#33–44) |
| 7 | Ancient Chambers | 9 (#45–53) |
| 8 | The Vault | 6 (#54–59) |
| 9 | Goromorg Temple I | 4 (#60–63) |
| 10 | Goromorg Temple II | 6 (#64–69) |
| 11 | The Tomb | 0 |
| 12 | The Prison | 0 |
| 13 | The Cemetery | 2 (#70–71) |
| | **Total** | **71** |

### 5.1 Level 1 — Into the Dark

1. **Take the torch** from its holder to open the north door.
2. **Hallway pressure plate:** hold it down with a rock or a torch.
3. **The pit** ("something needs to fly"): **throw a rock** onto the floor switch across the pit.
   The pit closes.
4. **The blind statue** ("heal my sight"): put the **two Blue Gems** in its eye sockets. The door
   opens, and the first **Skeleton Warrior** comes out.
5. **The Iron Door** ("use your wits"): press the **two hidden wall switches** in the north-west and
   south-east corners. Reward: **Whitewood Wand** (#3).
6. **Secrets:**
   - **#1:** a wall button in the south-east of the first room. Reward: **Lurker Boots** and a
     shuriken.
   - **#2:** a rectangular button in the dead end north of the Blue Gem area. Reward: a dagger, a
     Tar Bead and two Cave Nettles.
7. **Keys and scrolls:** one Brass Key, two Iron Keys, a Scroll of Fireburst and a Scroll of Poison
   Cloud. The first **Crystal of Life** is south of the Iron Door.

### 5.2 Level 2 — Old Tunnels

1. **#4, rune room:** put a torch in the left wall sconce. Reward: **Iron Basinet**.
2. **"No weapons" room:** place **any weapon** in the alcove opposite the gate. Reward: Grim Cap and
   an Iron Key. A hidden switch here is **#6** (Pointy Shoes).
3. **Skeleton ambush:**
   1. Step on the plate and kill the skeletons.
   2. Flip all **three switches**.
   3. The loot includes a **Bone Amulet**. **Keep it** for the Level 9 Iron Door.
4. **Holding cells:** wall switches swap the cell contents through portals until the **Sack** (with
   an Iron Key inside) turns up.
5. **The pit:** throw an item onto the far switch.
6. **The Iron Door** (patience): stand on the switch facing the statue for about 15 seconds. Reward:
   **3 Fire Bombs**, and then a skeleton legion attacks (#9).
7. **Treasure 1/7, the Golden Chalice:** a hidden switch on the **south side of the central pillar**
   in the room near the end.
8. **Also here:**
   - a **Skull** (Head Hunter);
   - the game's **only Mortar & Pestle**, near the exit;
   - #5: 3 Poison Arrows;
   - #7: a Skull, Phalanx Helmet, Tar Bead and Leather Pants;
   - #8: a Healing Potion, Scroll of Poison Shield and Leather Brigandine.
9. **The exit gate** opens when you **remove the torch**.

### 5.3 Level 3 — Pillars of Light

1. **Entrance riddle** ("pillar of light stands alone in the night"): take the torches from the east
   and west walls and put **three torches in the sconces on the central pillar**.
2. **The inverse pillar:** this time put the torches in the **east and west wall sconces, not the
   pillar**. Together with the lever behind the secret north-west door, this opens the **Iron Door**.
   Reward: **Huntsman's Cloak** (#15).
3. **The sacrifice room:**
   1. Place an item on the closed pit and press the switch. Reward: Silk Hose and an Iron Key.
   2. Do it again with another item. Reward: Nomad gloves (#14).
4. **The spectral relay:** drop an object through the bars onto the plate, then **step aside** so
   the light orb reaches its receptacle.
5. **Keys:**
   - a Brass Key;
   - two Iron Keys for the double door;
   - a **Gold Key**, carried by a **Giant Spider** that a secret wall releases (#16). It opens the
     gold door. Reward: **Knoffer** mace and Ring Boots (#18).
6. **Secrets:**
   - **#10:** the button on the west side of the pillar, then throw an item across the pits. Reward:
     a Short Bow, Broadhead Arrows and a shuriken.
   - **#11:** weigh down all **3 pressure plates** in the spider pits, then press the east button.
     Reward: **Serpent Bracer**.
   - **#12:** Scroll of Invisibility.
   - **#13:** a timed trapdoor-button run. Reward: **Tome of Health** and a shuriken.
   - **#16 and #17:** hidden stairs down to the **Slime Dungeon** on Level 4 (section 5.4).
7. **Toorum's Notes #1–2.** Crystals of Life are here too.

### 5.4 Level 4 — Archives

**The scroll riddle** (the hub room). Match each verse with the scroll that completes it:

| Verse | Completing scroll |
|---|---|
| "Put to sleep" | "but still dreaming" |
| "Eternally imprisoned" | "to depths beyond measure" |
| "Caverns still echoing" | "by his call" |
| "Crimes forgotten" | "but never forgiven" |

The last scroll lets loose about ten groups of Scavengers.

**Beast Gardens:**
- The Skeleton Warriors **respawn by design**. Block the statue's orb by strafing.
- The south-east cage button is **#19**. Reward: Leather Boots, Ring Gauntlets, Pitroot Bread.

**The skeleton lure:** lure a warrior onto each of the three cell plates. The respawning warriors
are described as "slow, unlimited XP" (section 9.2).

**Time and Tide:**
1. Stand on the switch and count three clicks.
2. On the **fourth**, throw a **Throwing Knife** from a weapon hand, so that it flies far enough.
3. Reward: **#20, the Book of Infinite Wisdom** (+5 skill points).

**The moving bridge:** throw a weapon at the far switch. The right-wall button is **#21** (Chitin
Mask).

**Trails of Thought.** Step on the floor squares in keypad positions:
1. 2, 5, 8, 9, 6, 5, 2, 3, 6, 5, 2, 1;
2. press the button;
3. 4, 5, 2, 1, 4, 5, 2, 3, 6, 5, 8, 9, then exit.

**The floor-switch puzzle:** forward, forward, back, right, left.

**#22:** a south-wall switch. Reward: **Venom Edge**, a dagger that fires poison bolts.

**The Gear Key:** a timed platform run and a pit drop into a chamber on Level 5. It opens the
**Iron Door**. Reward: Chitin Greaves (#23).

**The Catacomb:**
- **#24:** a Sack, Leather Gloves, 2 Tar Beads, a Rat Shank, and a Bone Amulet or Necklace (⚠ the
  sources name it differently).
- **#25:** Flarefeather Cap and a Fire Bomb.
- Toorum's Note #3.

**The Slime Dungeon** (reached by the Level 3 hidden stairs):
- A demon statue says "feed me". Put the **Green Gem** in its mouth. Reward: a **Crossbow**, 6 Poison
  Quarrels and 2 Poison Bombs (#17).
- **Treasure 2/7, the Golden Deity Figure,** is in the north-east of the slime maze.

### 5.5 Level 5 — Hallways

1. **The platform puzzle:** switches **right, left, right, middle, left**. Taking the Iron Key sets
   off a Crowern and Wyvern ambush.
2. **The locked lever door (#28):** lever down, right button, lever up, left button. Three Herders
   attack. Reward: Herder Cap and Conjurer's Hat.
   - ⚠ Crimson Tear describes it as "a button, five lever cycles, then a button".
   - Toorum's Note #4 hints at it ("leaving it in an upright position").
3. **Deserted Tunnels:** flip the lever, throw a rock at the floor switch, then run ("your feet may
   never carry you here hastily enough").
4. **The Ornate Key chamber:** put a second object on the shelf **before** you take the key, and the
   ambush doesn't trigger. You need both Ornate Keys to reach the stairs down.
5. **The Iron Door** (rest "in the gaze of the dragons"): stand where the two dragon statues' lines
   of sight cross, and wait about 30 seconds. Reward: **Lurker Vest** (#31).
6. **Secrets:**
   - #26: Scaled Cloak.
   - #27: a pit below. Reward: 2 Fire Bombs and 2 Lightning Bombs.
   - #29: Fist Dagger.
   - #30: a timed lever race. Reward: 3 Fire Arrows, Huntsman Cloak, Grim Cap.
   - **#32, Chamber of Pits:** run the platforms in reverse. Reward: **Brace of Fortitude**.
7. **Scrolls:** Light and Fire Shield. **Toorum's Notes #4–5.**

### 5.6 Level 6 — Trapped

You **can't go back up** until you get through this level.

**Keys:**
- There are **4 Round Keys**. Three open the way on, and the fourth opens the **Iron Door**. Reward:
  **Chitin Mail** (#44).
- The **Ogre** at the entrance drops the **Ogre Hammer** and a **Gold Key**.

**The Vault of the Orb (#33/#34):**
1. Put a torch in the empty sconce at the far east of the main hall.
2. Press the runic block inside.
3. **Drop, don't throw,** an item into the item-only teleporter.
4. Reward: the **Orb of Radiance** (a mage weapon). Two Cave Crabs follow.

**The Walkabout (#38):** walk the outer loop **clockwise three times**.

| Loop | Reward |
|---|---|
| First | A rock |
| Second | A skull |
| Third | A Sack holding a Speed Potion and its recipe |

**The Maze of Madness (#35):** two hidden switches turn off the portals. Reward: the **Spirit Mirror
Pendant** (+25 % XP).

**The Haunted Halls:** #36 (Frostbite Necklace) and #37 (Heavy Shield and Ring Boots).

**The Halls of Fire:** cast **Fireball** at the demon statue, or use the fire sword from the
Fireball Hallway.

**#41, the Fireball Hallway:**
- Three hidden switches. Two open alcoves, and the third reveals stairs up.
- Reward: **Plate Cuirass** and **Plate Gauntlets**, guarded by two Uggardians.

**#42, the pit puzzle:** timed switches around the column. Reward: the **Sword of Nex** and Ring
Mail.

**Treasure 3/7, the Crown of Kings.** A scroll mentions the "westmost" pit. Jump into it to reach the
Golden Grave.

**#43, the Fighter's Challenge:**
1. Carry the **Sword of Nex**.
2. Press the runic symbol at the north dead end of the Halls of Fire.
3. You are teleported into a large Scavenger fight. **Rest first.**
4. Reward: the **Shield of Valor**.
5. A hidden west-wall switch here gives **Treasure 4/7, the Ancient Apparatus**.

**#39 and #40:** pits down to Level 7 (Lurker Pants and a shuriken) and Level 8 (a Full Helmet, by a
two-object switch trick in the Scavenger cage).

**The Treasure Store (Gold Key).** Choose one:
- the **Tome of Fire** (permanent Fire Magic and Resist Fire);
- a Crossbow;
- an alchemy bundle.

You can save the Gold Key for a later treasury instead.

### 5.7 Level 7 — Ancient Chambers

1. **Toorum's Note #6** ("open all but one door, the one where the draft is strongest"). Open every
   door **except the south one**. Reward: Ring Greaves, a Battle Axe and 3 Throwing Knives (#45).
2. **The Maze of Shadows:**
   - Avoid the **lit torches**. A wrong step sends you back to the start.
   - A food-box teleporter secret is **#46**.
   - The marked block inside is **#47** (4 Frost Bombs).
3. **#48:** a pit just after the maze. Reward: the **Bracelet of Tirin** (shorter cooldowns).
4. **#49:** a Shaman Staff and a Scroll of Invisibility, guarded by 3 Uggardians.
5. **#50:** strafe through the poison bolts. Reward: **Boots of Valor**.
6. **#51, the lever puzzle:** reward, the **Assassin's Dagger** (life-stealing). The solution is
   uncertain:
   - ⚠ GameBanshee: of five levers, three click; set them **up, down, up, down, up**.
   - Crimson Tear: west and south levers down, then the centre one down and back up.
7. **The Iron Door:**
   - Sidestep to block the statues' orbs **in sequence**. If you fail you are teleported out and can
     try again.
   - Reward: **Chitin Boots** and a Scroll of Enchant Fire Arrow (#52).
8. **#53:** a timed symbol brick reveals hidden stairs to the Level 8 Vault.
9. **Also here:**
   - a skull, Fire Torc, Hardstone Bracelet, Diviner's Cloak and Scroll of Darkness;
   - **Green Slimes**, which cause **disease**.
10. **Toorum's Notes #6–8.**

### 5.8 Level 8 — The Vault

1. **Getting in:** through the #53 stairs from Level 7. A note by the Crystal shows the secret door.
2. **The Lightning Conduit:** pull the chain, back off, then run in on the second pass.
   - **#54:** pressure plates behind three wall buttons. Reward: Plate Boots and Gauntlets.
   - **#55:** the Ogre room. Reward: the **Lightning Rod** (wand), 3 Lightning Bombs and a **Gear
     Key**.
3. **The Iron Door** (Gear Key, #59): **Helm of Valor** and 4 Frost Quarrels.
4. **The Floor Switch Room:** cover **every** switch with objects. **Keep spare rocks for Level 9.**
5. **The Lightning Room:** shoot the Giant Spider that keeps running over the trigger plates. Shock
   Shield helps.
6. **#57, the Vault of the Dismantler** ("thieves beware"):
   - **Put the room's torch on the pedestal** before you lift **the Dismantler**, the best sword in
     the game.
   - A hidden south-east switch gives **Treasure 5/7, the Golden Dragon**.
7. **#56:** throwing axes and quarrels. **#58:** a Blueberry Pie room.
8. **Toorum's Note #9.**

**Finding your way round the Vault** **[Reported — GameBanshee's Level 8 page]**. GameBanshee numbers
places on its own map, not by secret number, so only the directions are given here:

1. On arrival, take the **Shock Shield** scroll from the wall shelf next to the stairs.
2. An ambush comes out of a hidden door onto the **southern roundabout**. After the fight, push the
   wall switch it reveals: it opens the gate to the conduit.
3. **West wing:** pull the chain on the first gate on your **left**, follow the hall to a wooden
   door, and find its lever in the **north** hall.
4. **East wing:** pull the chain on the gate. In the second room, the lever on the **middle
   column** opens a wooden door to the **south**. Hidden switches in the **north** rooms reveal the
   Plate Gauntlets and Plate Boots in the **east** room.
5. **South wing:** a wall lever opens the central conduit door. A hidden switch in the south chamber
   opens a door into the conduit. A switch in the hall, just to your **left**, opens the hidden
   door at the conduit's end.
6. **Conduit's end:** a hidden switch on the **west** side of the conduit hall opens a door next to
   the **demon statue**. Behind it are the Lightning Rod and the **Gear Key**.
7. The **Iron Door** takes the Gear Key. The stairs down to Level 9 are just beyond it.
8. **The Vault of the Dismantler is not reached from this side.** Its gate is reached through the
   secret entrance stairs on **Level 7**. In the Vault, the Golden Dragon switch is in the
   **south-east corner**.

### 5.9 Level 9 — Goromorg Temple I

**What to bring:**
- 2 rocks, a **Bone Amulet** and 3 torches;
- a skull, a rock, and an arrow or quarrel (for the shelf riddle);
- melee attacks for the **banners**. Tear them down, because some hide items.

**The checkered room:** put objects on every other plate. ⚠ The guides differ on where to start: the
two outer plates by the entrance (Crimson Tear), or the plate in front of the far door
(GameBanshee).

**#60, the Armoury:** smash the barrels, then press the switch. Reward: **Norja** (axe).

**The hallway trap:** move one step at a time. When the walls change, turn round and keep going.

**The Temple Grounds:**
- **Ice Lizards respawn here.** They are a food source and can drop a Gold Key.
- **#61:** Pit Fighter Gauntlets and bombs.

**The Outer Sanctum:**
- An Uggardian carries the Ornate Key.
- Scroll order "III-II-I-III": forward, right, left, forward.
- The portal inscriptions read "Sun of Hatred", "Hands That Slaughter, Eyes That Deceive" and "Three
  Ancient Beings of Deep".

**The pillared hallway** (from the note): 2 left, 1 right, 1 left, 3 right, 2 left, then repeat.

**Loose finds:** the **Circlet of War** (Strength) is on the floor. The **Lurker Hood** is behind the
banners in the Shrakk Torr room.

**#62, the Cuirass of Valor:**
1. In the basement under the pits, put **3 torches** in the sconces.
2. Stand where the shadows meet.
3. Throw one rock **north** and one **east**.

**The four-shelf riddle:**

| Riddle line | Place on the shelf |
|---|---|
| "Game's Bane, with head of steel" | An arrow or quarrel |
| "Tear of the Land" | A rock |
| "Severed Dread" | A skull |
| "Unraveller of Mysteries" | Any key |

**The Iron Door (#63)** ("Made from the dead … Guillotined Man does not need me"): the answer is the
**Bone Amulet**. Reward: **Zhandul's Orb**, the best mage weapon.

**The Treasury (Gold Key).** Take one:
- the Book of Infinite Wisdom;
- Plate Greaves and 2 Frost Bombs;
- a Flarefeather Cap and Serpent Bracer.

⚠ The sources swap which of these is behind the north and south doors.

**The spiral tunnel:** two Ogres ambush you at the corners.

**Toorum's Note #10.**

### 5.10 Level 10 — Goromorg Temple II

**The Inner Sanctum:**
- Two **Round Keys** open two pillars.
- Steer the statue's orb with two switches hidden behind banners.
- **Goromorgs** have a magic shield on top of their health. Use ranged attacks and keep moving.

**The Red Gem:**
- It is hidden behind a tapestry by the north-west gate. Move it to reach the second Round Key.
- Place it on the Iron Door shelf. Reward: the **Crookhorn Longbow** and a Throwing Axe (#64).

**The lever puzzle.** Toorum's Note #14 says the placement of the pillars by the row of levers is
"most peculiar". A pillar near a lever means up, and a far one means down. Left to right the answer
is **down, down, up, down, up**. Reward: an Ornate Key.

**The shrine's Ornate Key:** put a torch or another item on the plate first to skip the ambush. You
lose that fight's XP.

**The portal room:** two Ornate Keys give the **Prison Key**, which you need on Level 12.

**Secrets:**
- **#65:** a pit. Reward: the **Shield of the Elements**.
- **#68:** the north-west pit in the Eastern Cavern. Reward: the **Icefall Hammer**, the best mace.
- **#67, Toorum's chamber:**
  - Contents: the **Ancient Axe**, Hardstone Bracelet, Phalanx Helmet, Notes #15–16 and **Toorum's
    Remains**.
  - Take the remains to a Crystal of Life to earn the "Buddies with Toorum" achievement and unlock
    **Toorum Mode** (section 9.1).

The **Gauntlets and Greaves of Valor** finish the Valor set. **Toorum's Notes #11–16** are on this
level.

### 5.11 Level 11 — The Tomb

The level seals behind you, and the only way on is **down to Level 12**. You come back here later.

1. **The trapped hallway:** the plate floods it with poison. Press the **3 hidden switches** (1 to
   the south-east, 2 to the north) quickly and run north.
2. **The demon-statue hall:** it is safe going in. On the way back, hold the plates down with
   objects.
3. **The throwing puzzle:** time a throw at the far plate past the flickering portal. A hidden
   west-wall switch handles the second gap.
4. **Two Ornate Keys** open the locked door.
5. **The Weapon of Power:**
   1. Remove the wall torch and **every light source**. Darkness cancels Light.
   2. The Weapon appears on the altar.
   3. Taking it **fully heals** the party and opens a portal back to Level 12.
6. **Treasure 7/7, the Goromorg Miniature:** the runic symbol in the east hall.

### 5.12 Level 12 — The Prison

1. The **Prison Key** from Level 10 opens the prison. The dream voice now speaks while you are awake:
   "find the mechanism."
2. **Four Wardens** guard it. They are iron golems with 1200 health and 20 protection, the
   strongest monsters in the game. Fight them **one at a time**, the way you fight Ogres, and deal
   with any Goromorg first.
3. **The mechanism needs four parts** from Level 13. They are heavy, so it takes several trips.

   | Part | Socket |
   |---|---|
   | Steel Gear | West |
   | **Ore** (⚠ one GameBanshee page says "Orb") | North |
   | Infusor | South |
   | Bladed Gear | East |

4. **Placing all four seals you off** from the rest of the dungeon. **Finish all your errands
   first**: secrets, treasures and the Level 13 vault.

### 5.13 Level 13 — The Cemetery

Drop down a pit from Level 12.

| Find | Where |
|---|---|
| Steel Gear | (2) |
| Ore | A shelf (5) |
| Infusor | (7) |
| Bladed Gear | (8) |
| **Secret #70** | A south-east button. Food and 4 Fire Bombs. |
| **Secret #71** | A box of Tar Beads, a Slime Bell and flasks |
| **Treasure 6/7, the Globe of Tetharion** | A hidden switch in a dead end of the northern tunnels |
| Gold Key | Dropped by a Cave Crab |
| The final Crystal of Life | The vault area |

**The final vault (Gold Key).** The four rooms hold:
- torches, alchemy sacks and potions;
- a full **Plate** set;
- 2 Fire Bombs and 2 Lightning Bombs, with the **Fire Blade**.

⚠ The three guides put these behind different compass doors, and disagree whether you get one room
or several.

### 5.14 The final battle

1. With the four parts in place, the voice reveals itself as a **clockwork cube**. It crushes
   anything it touches, and monsters keep spawning.
2. **Retreat through the portal to Level 11** and fetch the **Weapon of Power** if you haven't
   already.
3. **Phase 1.** The cube is **immune to everything**.
   1. Fire the **Weapon of Power** at it. It is **stunned for about 10 seconds**.
   2. Run to the mechanism and pull out **one part**.
   3. Repeat until all four parts are out.
   - Don't let the spawning monsters corner you.
   - Their **Prison Keys** open three supply rooms: a Lightning Rod, 4 Healing Potions and 4
     Lightning Bombs.
4. **Phase 2.** With all four parts out, the cube **glows orange and can be hurt**, but the Weapon
   no longer stuns it.
   - It is **weak to lightning**: Lightning Bolt, the Lightning Rod and Lightning Bombs.
   - Melee is risky.
   - To heal, drop down a pit to the Level 13 Crystal of Life.
5. **Ending.** The cube sparks and falls apart, the mountain shakes, and a beam of light leaves a
   crater where Grimrock stood. The prisoners' fate is left open.

---

## 6. Maps

![Three by three spell rune board](maps/LegendOfGrimrock1/01-three-by-three-spell-rune-board.svg)

**The rune board.** This diagram is generated by the repository's trainer from the game's own spell
table. The letters are the ones the game uses in its rune strings. The manual describes which rune
sits in each square: the four elements are in the corners, Balance is in the centre, and each rune
faces its opposite.

| | Left | Centre | Right |
|---|---|---|---|
| **Top** | **A** Fire | **B** Life | **C** Air |
| **Middle** | **D** Spirituality | **E** Balance | **F** Physicality |
| **Bottom** | **G** Earth | **H** Death | **I** Ice |

**Dungeon maps.**
- No level maps are embedded. The trainer's cluebook has none.
- The in-game **automap** (Tab) draws each level as you explore it, unless you chose Old School mode.
- All thirteen levels are 32 × 32 squares. The Steam `extras\` folder includes printable **graph
  paper** for hand-mapping.
- GameBanshee's walkthrough pages have annotated level maps (section 10).

---

## 7. Reference

### 7.1 Spells

The skill levels, runes and energy costs are from the game's own spell table. The rune letters refer
to the board in section 6.

| Spell | School | Skill | Runes | Energy | Effect |
|---|---|---|---|---|---|
| Light | Spellcraft | 5 | B E | 25 | Light without a torch |
| Darkness | Spellcraft | 5 | E H | 25 | Cancels Light and carried torches (not wall torches) |
| Fireburst | Fire | 2 | A | 15 | Short-range fire |
| Enchant Fire Arrow | Fire | 7 | A B F H | 20 | Enchants the arrows or quarrels in hand |
| **Fireball** | Fire | 13 | A C F | 33 | Ranged area fire |
| Fire Shield | Fire | 16 | A E | 50 | +Resist Fire for the party |
| Shock | Air | 4 | C | 21 | Short-range lightning |
| Enchant Lightning Arrow | Air | 9 | B C F H | 20 | |
| **Lightning Bolt** | Air | 14 | C D | 40 | Strong direct damage |
| Invisibility | Air | 19 | C E H | 35 | |
| Shock Shield | Air | 22 | C E | 55 | +Resist Shock |
| Poison Cloud | Earth | 3 | G | 17 | Area poison (undead are immune) |
| **Poison Bolt** | Earth | 7 | C G | 22 | |
| Enchant Poison Arrow | Earth | 11 | B F G H | 20 | |
| Poison Shield | Earth | 13 | E G | 35 | +Resist Poison |
| Ice Shards | Ice | 3 | G I | 24 | A line of ice spikes |
| Enchant Frost Arrow | Ice | 7 | B F H I | 20 | |
| **Frostbolt** | Ice | 13 | C I | 29 | Can freeze the target |
| Frost Shield | Ice | 19 | E I | 45 | +Resist Cold |

**"Greater" versions.** The schools also grant upgraded spells at higher skill:
- Greater Fireball at Fire 28;
- Greater Lightning Bolt at Air 27;
- Improved Frostbolt at Ice 24;
- Improved Poison Bolt at Earth 23.

The game table also lists **Powerbolt**, which has no runes and can't be cast from the board.

### 7.2 Skill milestones

The values are from the game's upgrade tables. Each skill runs 0–50.

| Skill | Milestones |
|---|---|
| **Athletics** | 2 Str +1 · 5 Vit +2 · 8 Health +10 · **10 Endurance (−25 % food)** · 12 Dex +2 · 16 Str +2 · **20 Porter (+15 kg)** · 22 Vit +2 · 24 Dex +2 · 28 Health +10 · 30 Resist Fire/Cold +10 · 33 Str +2 · 38 Vit +2 · 40 Resist Poison/Shock +10 · 45 Health +10 · **50 Iron Body (Health +100)** |
| **Armors** | 2 Protection +1 · 5 Health +10 · **8 Light Armor proficiency** · 12 Health +10 · **16 Heavy Armor proficiency** · 19 Health +15 · 22 Protection +2 · **25 Shield Expert (shield evasion ×2)** · 28 Health +15 · 33 Evasion +5 · 35 Health +25 · 38 Protection +2 · 44 Health +25 · **50 Armor Master (Protection +25)** |
| **Swords** | 10 Slash · 16 Parry (Evasion +5) · 23 Thrust · 33 Flurry of Slashes · **50 Sword Master (double attack speed)** |
| **Axes** | 10 Chop · 22 Cleave · 33 Rampage · 50 Axe Master (+20 Attack Power) |
| **Maces** | 10 Bash · 20 Crushing Blow · 33 Devastating Blow · **50 Mace Master (ignores armour)** |
| **Daggers** | 10 Stab · 22 Piercing Strike · 33 Flurry · 50 Death Strike |
| **Unarmed Combat** | 11 Jab · 23 Kick · 30 Faster than Lightning (Evasion +20) · 50 Three Point Technique |
| **Assassination** | 8 Backstab · **12 Reach Attack (melee from the back row)** · 20 Improved Backstab · 23 Quick Strike · 31 Improved Critical · 35 Piercing Attack · 45 Improved Quick Strike · 50 Master Assassin |
| **Missile Weapons** | 12 Quick Shot · 24 Improved Quick Shot · 32 Volley (two missiles) · 50 Master Archer (double critical chance) |
| **Throwing Weapons** | 12 Quick Throw · 24 Improved Quick Throw · 32 Double Throw · 50 Throwing Master |
| **Dodge** | 2 Evasion +5 · 5 Evade · 8 Health +15 · **11 Stealth (cloak evasion ×2)** · 17 Light Armor proficiency · 24 Improved Stealth · 28 Resist Poison +20 · 34 Greater Evade · **50 Ninja Master (Evasion +50)** |
| **Staff Defense** | 2 Protection +1 · 5 Evasion +5 · 8 Health +10 · 11 Protection +2 · 14 Light Armor proficiency · 50 Staff Master (Protection +10, Evasion +30) |
| **Spellcraft** | 2 Will +1 · **5 Light and Darkness** · 6 Energy +10 · **10 Combat Caster (casting 25 % faster)** · **18 Improved Combat Caster (50 %)** · Energy +10 at 12, 22, 30, 38, 46 · Will +1 at 8, 15, 26, 34, 42 · **50 Archmage (half energy cost)** |
| **Fire / Air / Ice / Earth Magic** | Spells as in 7.1 · an attribute every few levels (Str / Dex / Will / Vit) · **32 Circle of Protection (+25 resistance for the party)** · 50 Mastery (+100 resistance) |

### 7.3 Weapons

The numbers are from the game's item tables.

| Skill | Weapon | Attack | Cooldown (s) | Weight (kg) |
|---|---|---|---|---|
| Swords | **Dismantler** | 27 | 4.0 | 4.8 |
| | Nex Sword | 24 | 3.8 | 3.2 |
| | Cutlass | 19 | 3.3 | 3.5 |
| | Long Sword | 14 | 3.2 | 3.2 |
| | Fire Blade / Lightning Blade | 14 | 5.0 | 4.0 |
| | Machete | 9 | 3.2 | 2.2 |
| Axes | **Ancient Axe** | 36 | 6.3 | 7.3 |
| | Great Axe | 24 | 5.6 | 8.0 |
| | Battle Axe | 20 | 5.2 | 4.0 |
| | Hand Axe | 10 | 4.5 | 2.4 |
| Maces | Ogre Hammer | 36 | 6.0 | 13.0 |
| | **Icefall Hammer** | 35 | 6.0 | 6.5 |
| | Flail | 25 | 5.0 | 6.5 |
| | Warhammer | 18 | 4.5 | 5.7 |
| | Knoffer | 14 | 4.5 | 5.0 |
| | Cudgel | 12 | 5.0 | 3.8 |
| Daggers | **Assassin Dagger** | 15 | 2.8 | 1.0 |
| | Fist Dagger | 12 | 2.5 | 1.5 |
| | Dagger / Venom Edge | 7 | 2.5 | 0.8 |
| | Knife | 5 | 3.0 | 0.8 |
| Missile | Crossbow | 20 | 5.5 | 1.5 |
| | **Longbow** | 19 | 4.5 | 1.0 |
| | Short Bow | 12 | 4.0 | 1.0 |
| | Sling | 5 | 6.0 | 0.5 |
| Throwing | Throwing Axe | 15 | 5.5 | 0.5 |
| | Shuriken | 11 | 3.5 | 0.1 |
| | Throwing Knife | 8 | 4.0 | 0.2 |
| | Rock | 5 | 4.0 | 1.0 |

**Mage weapons:** the Whitewood Wand (Level 1), Orb of Radiance (6), Lightning Rod (8), Shaman Staff
(7) and **Zhandul's Orb** (9).

### 7.4 Armour

| Set | Protection per piece | Where the pieces are |
|---|---|---|
| **Valor** | **15** | Shield L6 · Boots L7 · Helm L8 · Cuirass L9 · Gauntlets and Greaves L10 |
| Plate | 12 (heavy; needs Armors 16) | Cuirass and Gauntlets L6 · Boots and Gauntlets L8 · Greaves L9 treasury · full set in the L13 vault |
| Chitin | 9 | Mask L4 · Greaves L4 · Mail L6 · Boots L7 |
| Ring | 6 | Various |
| Leather | 4 | Various |
| **Lurker** | 0, but **Evasion +5 each** | Boots L1 · Vest L5 · Pants L6/7 · Hood L9 |

A full set adds a set bonus. **Lurker on the back row, metal on the front** is the usual split.

### 7.5 Alchemy recipes

You need the Mortar & Pestle (Level 2) and an empty flask.

| Potion | Ingredients | Effect |
|---|---|---|
| Healing | Tar Bead | +50 Health |
| Energy | Blooddrop Blossom | +75 Energy |
| Antivenom | Cave Nettle | Cures poison |
| Antidote | Slime Bell + Tar Bead | Cures disease |
| Speed | Milkreed + Blooddrop Blossom | Halves cooldowns |
| Sulphurous | Grim Cap + Blooddrop + Cave Nettle | Attack +10, Evasion −10 |
| Poignant | 2 × Cave Nettle | Poisonous |

### 7.6 Bestiary

Health, XP, protection and evasion are from the game's monster tables.

| Monster | Health | XP | Protection | Evasion | Tactics |
|---|---|---|---|---|---|
| Snail | 90 | 60 | — | −10 | Slow. Practise the waltz on them. |
| Herder (small / normal / big) | 80 / 120 / 300 | 65 / 75 / 95 | — | — | Groups; area damage |
| Scavenger | 100 | 75 | — | +10 | Fast but fragile |
| Crowern | 120 | 90 | — | +10 | Close fast; use ranged attacks |
| Skeleton Warrior / Archer | 120 | 90 | 5 | — | Maces; break line of sight with archers. Poison doesn't work. |
| Wyvern | 200 | 90 | 4 | +10 | Corners |
| Spider | 160 | 175 | — | — | Poisonous; hits fast |
| Shrakk Torr | 180 | 195 | — | **+25** | Hard to hit |
| Green Slime | 450 | 190 | — | −20 | Slow; causes disease |
| Tentacles | 420 | 320 | — | — | Attack from outside their reach |
| Crab | 410 | 450 | 8 | — | Doorways; hits like a truck |
| Uggardian | 235 | 500 | 5 | +10 | Burns at close range. Use cold and Fire Shield. |
| Ice Lizard | 650 | 675 | 5 | +10 | Use fire and Frost Shield. Respawns on L9 (food). |
| Ogre | 700 | 750 | **17** | −10 | Mace Master or Piercing Attack |
| **Warden** | **1200** | 750 | **20** | −10 | Fight one at a time |
| Goromorg | 400 | **1000** | 0 | — | Break the magic shield first |

### 7.7 The seven treasures

| # | Treasure | Level | Where |
|---|---|---|---|
| 1 | Golden Chalice | 2 | A hidden switch on the south side of the central pillar |
| 2 | Golden Deity Figure | 4 | North-east of the Slime Dungeon |
| 3 | Crown of Kings | 6 | The Golden Grave (the "westmost" pit) |
| 4 | Ancient Apparatus | 6 | A hidden switch in the Fighter's Challenge arena |
| 5 | Golden Dragon | 8 | A hidden south-east switch in the Vault of the Dismantler |
| 6 | Globe of Tetharion | 13 | A dead end in the northern tunnels |
| 7 | Goromorg Miniature | 11 | The runic symbol in the east hall |

---

## 8. Tips & strategy

1. **Take Skilled on everyone.** Three skill points at level 1 reach milestones much earlier.
2. **Athletics 10 early** on the front-liners. A quarter less food means more resting.
3. **Spellcraft 5 first on the mage.** Light frees a hand and ends the torch shortage.
4. **Armors 8, then 16**, before you wear heavier armour. Without proficiency, armour carries a
   penalty.
5. **One weapon skill per character.** The milestones are where the power is.
6. **Assassination 12 (Reach Attack)** turns a back-row rogue into a melee fighter.
7. **Rest before a suspicious door, not after every fight.** Food is the real difficulty setting.
8. **Never fight while Starving or Diseased.** Starving halves Attack Power, and neither condition
   regenerates.
9. **Carry rocks.** Pressure plates, far switches and several riddles want throwable or droppable
   weights.
10. **Drop, don't throw,** into item-only teleporters.
11. **Put a decoy on a shelf or plate** before you take a key or treasure. Some ambushes are skipped
    that way.
12. **Do every errand before you seat the fourth mechanism part** on Level 12. It seals you in.

---

## 9. Cheats & exploits (no trainer needed)

**Tags used below.** **[Verified]** means two or more independent sources agree, or this
repository's analysis of the running game confirms it. **[Reported]** means a single source.

### 9.1 Built-in cheat codes, debug modes and launch switches

**The developer console** **[Verified]**. This is the engine's own console.

To turn it on:
1. Quit the game.
2. Open `Documents\Almost Human\Legend of Grimrock\grimrock.cfg` in a text editor.
3. Change `console = false` to **`console = true`**.
4. Set **`consoleKey = 192`**. The default is 220, which is `\` on a US keyboard and `§` on some
   European ones. 192 is the **` / ~** key on a US layout.
5. Save the file and start the game.
6. Press the console key to open a one-line console at the top of the screen.

**Tips:**
- With a non-US keyboard layout, try other keys or a different `consoleKey` value. A German-layout
  player had to experiment.
- On a Mac the same file is in `~/Library/Application Support/Almost Human/Legend of Grimrock/`.

**Commands.** These are Lua statements. **Names are case-sensitive.** Type a command and press
Enter.

| Command | Effect | Tag |
|---|---|---|
| `party:heal()` | Fully heals and restores the party | [Verified] |
| `spawn("item_id")` | Spawns an item (or monster) in front of the party. Examples: `spawn("tome_wisdom")`, `spawn("dismantler")`, `spawn("icefall_hammer")`, `spawn("zhandul_orb")`, `spawn("assassin_dagger")`, `spawn("shield_elements")`, `spawn("longbow")`, `spawn("torch_everburning")`, `spawn("venom_edge")`, `spawn("serpent_bracer")`, `spawn("iron_key")`, `spawn("rock")`, `spawn("ogre")`. Any id from the dungeon editor works, and `spawn "rock"` without parentheses works too. | [Verified] |
| `party:getChampion(1):levelUp()` | Levels up champion 1 (use 1–4) | [Reported] |
| `for c=1,4 do party:getChampion(c):levelUp() end` | Levels up all four | [Reported] |
| Developer helpers: `gainExp`, `teleport`, `learnTalent`, `skipLevel`, `getStuff`, `dumpItems` | Global functions defined by the game's own `Developer.lua`, which the console can call. Their arguments aren't documented anywhere public, so try them on a spare save. | [Verified — repository analysis of the running game] |

**Toorum Mode** **[Verified]**. This is a hidden solo mode.

To unlock it:
1. Find **Toorum's Remains** (Level 10, secret #67).
2. Take them to a **Crystal of Life**. You earn "Buddies with Toorum".
   - ⚠ One cheat site adds that you must have found all 16 notes before entering Level 11.
     GameBanshee doesn't require it.

To play it:
1. Start a new game and choose **create characters**.
2. Name the **first** character exactly **`Toorum`** and press Enter. A chime confirms it.
3. You play the legendary Toorum **alone**:

   | Stat | Value |
   |---|---|
   | Health / Energy | 95 / 55 |
   | Str / Dex / Vit / Will | 18 / 15 / 16 / 12 |
   | Traits | Tough, Skilled, and Thunderstruck (double movement speed) |
   | Skills | Armors, Axes, Swords, Earth Magic, Fire Magic, Spellcraft. He needs a staff or orb to cast. |

   No notes appear in a Toorum run.

**Toorum Mode without the achievement** **[Reported — Grimrock wiki; not tested here]**. The
Grimrock wiki's *Game Modes* page says an empty text file named `toorum_lives.txt` in the save folder
(`Documents\Almost Human\Legend of Grimrock\`) unlocks the mode. The same page warns that the name
must be typed as `Toorum` with a capital T, and that you must add no other prisoners.

**Other modes and switches.**
- **Old School mode** (no automap) and **Easy / Normal / Hard** are new-game options (section 2.1).
- **No command-line switches are known.**

### 9.2 Gameplay exploits and bugs

| Exploit | How | Tag |
|---|---|---|
| **The "square dance"** | Circle a lone monster around a 2 × 2 area (or just attack and sidestep). Many monsters keep turning to face you and rarely land a blow. Reviewers call it "easily exploitable AI". A quick sidestep can even count as a backstab. | [Verified] |
| **Gate and door trick** | Attack through an open gate, close it while your cooldown runs, then reopen it. Let the gate open fully first, or you hit the gate. It works especially well on crabs. | [Reported] |
| **Stair dance** | Step off and back onto stairs. Monsters can still hit you as you leave or arrive. | [Reported] |
| **Pillar running** | Lead a monster round a pillar to split a group or break pursuit | [Reported] |
| **Endless XP: Level 4 Beast Gardens** | The Skeleton Warriors there respawn by design ("slow, unlimited XP") | [Reported] |
| **Endless food: Level 9 Temple Grounds** | The Ice Lizards respawn, give food and can drop a Gold Key. The Level 6 snails also give food. | [Reported] |
| **Skip ambushes** | Put an item on a key shelf or altar plate before you take what is on it (Level 5 Ornate Key, Level 10 shrine). You lose that fight's XP. | [Reported] |
| **Remote switches** | Throw items onto far pressure plates and switches instead of walking there | [Verified] |
| **Ammunition recovery** | Thrown weapons, arrows and rocks can be picked up again after a fight, so a back-row thrower never runs dry. | [Reported] |
| **XP boost** | Wear the **Spirit Mirror Pendant** (Level 6) on whoever lands the killing blows (+25 % XP). Keep cursed champions off kills; a cursed champion gets no XP. | [Verified] |

**Not found:** no item-duplication or infinite-money bugs are reported for 1.3.7.

### 9.3 Save and file tricks

- **Back up before experiments.** Console commands such as `skipLevel` or `teleport` can break
  scripted events. Keep a clean save from before you use them.
- **Plan at creation; there is no respec.** Skill points and traits are permanent once spent, so
  experiment with a throwaway party before committing to a long run. Skilled on all four champions
  is the standard pick.
- **Difficulty.** Easy makes combat much gentler and leaves puzzles unchanged. It is a legitimate
  way to play for the puzzles.
- **The graph paper and world map** in `extras\` are official. Printing the graph paper makes Old
  School mode manageable.

For direct memory/save editing, see the [Legend of Grimrock trainer](../LegendOfGrimrock1Trainer/README.md).

---

## 10. Sources

**Confidence legend:**
- **[Verified]**: two independent sources agree, or the repository's live reading of the game's own
  Lua tables confirms it.
- **[Reported]**: one source only.

**From the game and this repository:**
- **The game's data, read live.** `LegendOfGrimrock1Trainer/docs/StrategyGuide.md` and
  `ReverseEngineering.md` supplied:
  - the level names and sizes, races and traits, and skill milestone tables;
  - the spell table (runes, levels, energy), weapons, armour and bestiary numbers;
  - the encumbrance, food and XP constants;
  - the end-of-game statistics;
  - the `Developer.lua` helper names and the `grimrock.cfg` console settings.
- **The official manual** (`extras\Legend of Grimrock Manual.pdf`). Used for the premise, new-game
  options, default keys, the rune meanings and positions, races and classes.

**Walkthroughs:**
- **GameBanshee** (walkthrough, secrets, treasures, iron doors, Toorum's notes, Toorum mode, races,
  skills, alchemy): <https://www.gamebanshee.com/legendofgrimrock/walkthrough.php> and the linked
  pages, e.g. `…/walkthrough/level1.php` to `level13.php`, `…/treasures.php`, `…/irondoors.php`,
  `…/toorumsnotes.php`, `…/walkthrough/toorummode.php`, `…/alchemyrecipes.php`.
- **Crimson Tear** (secrets list, spells, character guide, level notes):
  <https://www.crimsontear.com/gaming/legend-of-grimrock/secrets>, `…/spells`, `…/charguide`.
- **Gamepressure** (Levels 11–13):
  <https://www.gamepressure.com/legendofgrimrock/levels-11-13-the-tomb-the-prison-the-cemetery/z339f1>

**Console and cheats:**
- Steam discussion: <https://steamcommunity.com/app/207170/discussions/0/133260492051620467>
- GOG forum (Mac): <https://www.gog.com/forum/legend_of_grimrock_series/log1_enable_console_on_mac_os_x>
- Cyberly cheat page: <https://www.cyberly.org/game-cheats/pc/legend-of-grimrock.html>

**Exploits and difficulty:**
- RPGFan review: <https://www.rpgfan.com/review/legend-of-grimrock/>
- Dungeon-Master.com forum: <https://www.dungeon-master.com/forum/viewtopic.php?p=131276>
- Steam difficulty thread: <https://steamcommunity.com/app/207170/discussions/0/846963165478514785/>

**General:**
- Wikipedia: <https://en.wikipedia.org/wiki/Legend_of_Grimrock>
- Steam store page: <https://store.steampowered.com/app/207170/Legend_of_Grimrock/>

**Added in the second research pass:**
- Grimrock wiki (Fandom), read through its page API: *Game Modes* (what difficulty scales,
  `toorum_lives.txt`, the Hard Boiled achievement, which crystal options are Grimrock II only),
  *Crystal of Life* (about two minutes to recharge) and *Skills*:
  <https://grimrock.fandom.com/wiki/Game_Modes>, <https://grimrock.fandom.com/wiki/Crystal_of_Life>
- GameBanshee, races (starting skill points: Human 4, Lizardman 3, Insectoid 3, Minotaur 1):
  <https://www.gamebanshee.com/legendofgrimrock/races.php>
- Crimson Tear, races (the same skill points; Minotaur food +20 %, Insectoid −15 %):
  <https://www.crimsontear.com/gaming/legend-of-grimrock/races>
- GameBanshee, Level 8 walkthrough (directions through the Vault):
  <https://www.gamebanshee.com/legendofgrimrock/walkthrough/level8.php>
- GOG forum, "Is normal too easy?" (players on what Hard changes):
  <https://www.gog.com/forum/legend_of_grimrock_series/is_normal_too_easy>
- Searched without result: no source found says Crystals of Life work differently on Hard.

### Corrections to earlier material in this repo

- **The generated cluebook** (`cluebooks/LegendOfGrimrock1-cluebook.html`) lists a **Ratling**
  race and an **Alchemist** class. Both belong to *Legend of Grimrock II*. It also leaves out the
  **Lizardman** and says the game has four classes. Grimrock has four races (Human, Minotaur,
  Lizardman, Insectoid) and **three** classes (Fighter, Rogue, Mage), as in section 2.
- **The trainer's old strategy guide** (`LegendOfGrimrock1Trainer/docs/StrategyGuide.md`):
  - It speaks of "the Warden" in the singular. The Prison has **four** Wardens (section 5.12).
  - It gives the Minotaur **3** starting skill points. GameBanshee and Crimson Tear both give
    **1** (section 2.2).
  - Its per-level advice is generalised and cites no source. This guide's walkthrough follows
    GameBanshee and Crimson Tear level by level instead.
