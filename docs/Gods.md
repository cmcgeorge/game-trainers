# Gods — Clue Book & Strategy Guide

*The Bitmap Brothers / Renegade Software, 1991 · Covers: the MS-DOS release (`GODS.EXE` + `GAME.EXE`) under DOSBox or on a real PC. The walkthrough also fits the Amiga and Atari ST originals. Console differences are noted where they matter.*

> **Spoiler levels.** Sections 1–4 are spoiler-light. Section 5 solves every world, including the hidden bonuses, and Section 6 has full maps.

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

**Where facts come from.** Four sources carry most of this guide: the game **manual** and PC quick-reference card; the **players' guide** the Bitmap Brothers wrote themselves, reprinted in the disk magazine *ST NEWS*; Thomas Chadzelek's fan **walkthrough**; and the level data and notes of ***gods-deluxe***, a fan remake built to match the Amiga and Mega Drive originals. Rules marked **game code** were read from the program and data files of the DOS **demo**, which contains the full game's engine but only one special level. The retail DOS level files were not available, so nobody has checked the walkthrough against them step by step. The published solutions agree with each other, and DOS Days hosts one of them on its page for the DOS game.

**[Verified]** means two independent sources agree, or the game's own code or data confirms it. **[Reported]** means one source.

---

## 1. The game at a glance

Four guardians have taken over the citadel of the gods. The gods promise a favour to any hero who can win it back, and you ask for the biggest one: a seat among them as an equal. You then fight through four levels to collect. *(Manual)*

- **Kind of game:** a side-scrolling platformer with combat, keys, levers and a lot of hidden puzzles. It is slower and more thoughtful than it looks.
- **Structure:** four levels of three "worlds" each. A guardian waits at the end of every level. The levels are **The City**, **The Temple**, **The Labyrinth** and **The Underworld**.
- **Goal of every world:** find the **world key** and carry it to the lever beside the exit door.
- **Guardians:** the Centurion, the Dragon, the Minotaur and the Final Guardian.
- **Winning:** beating the Final Guardian gives you immortality in the form of a shower of extra lives, and the game starts again at The City. The DOS program's own ending text warns that "this time your task will be harder".

**Who is the hero?** The manual only says "a classical hero", and the name Hercules does not appear in the DOS demo's program or data. Wikipedia and later press call him Hercules. [Reported]

**Credits.** Programming by Steve Tall, graphics by Mark Coleman, music by Nation 12 (John Foxx), box art by Simon Bisley. *(Wikipedia)*

**Other versions.** Amiga and Atari ST (1991), then DOS, Acorn Archimedes, PC-98, Mega Drive/Genesis and SNES. *Gods Remastered* by Robot Riot Games came out for Windows in December 2018 and for consoles later. *(Wikipedia)*

---

## 2. Getting started

### Installing and running (DOS)

1. Run `INSTALL` first. It sets graphics, sound, controls and the install folder (`C:\GODS` by default).
2. Type `GODS` to play.
3. The retail game has **manual look-up copy protection**: it asks for a word from a given page and paragraph, so keep the manual to hand. *(DOS Days)*

| Requirement | Details |
|---|---|
| Machine | 80286 or better, 640 KB, DOS 3.0. DOS Days reports the game is not speed-sensitive, so DOSBox's default speed is fine |
| Graphics | Tandy, EGA or VGA |
| Sound | PC speaker, AdLib, Tandy, Sound Blaster, Roland MT-32/LAPC-I |
| Known problem | Some Sound Blaster ViBRA cards give silence *(DOS Days)* |

### Main menu

**Begin Quest** starts at Level 1. **Enter Password** resumes at a later level ([§4.8](#48-passwords-and-continuing)). **Top Ten Gods** shows the scores. **Exit to DOS** quits.

### Your first five minutes

You start with no weapon. Walk right and pick up the **knife**, then practise three things before you go on:

- **Facing a lever** (press Up in front of it), then pressing Fire.
- **Jumping onto a ladder:** jump diagonally, then hold Up.
- **Picking things up:** crouch beside the object and press Fire.

The first two levers, (13,58) and (6,44), each clear a set of spikes. World One is there to teach you the controls, so take your time. *(Players' guide)*

### The screen

The bottom panel shows your lives, energy bar, score, money and a three-slot inventory. When you crouch, the inventory opens so you can take or drop items.

---

## 3. Controls

The DOS defaults are the **arrow keys** and **Space** for Fire. `INSTALL` can change them or select a joystick. *(PC quick reference; the demo's settings file has the same defaults.)*

| Action | How |
|---|---|
| Walk | Left / Right |
| Jump | Up-Left / Up-Right |
| Crouch | Down |
| Face the wall (levers, doors) | Up |
| Throw your weapons | Fire |
| Pull a lever or press a button | Face it with Up, then Fire |
| Go through a doorway | Stand in front of it and press Up |
| Climb | Up / Down on a ladder |
| Leave a ladder | Diagonal: steps off beside a platform, otherwise jumps off |
| Jump onto a ladder | Jump diagonally, then hold Up |
| Fire from a ladder | Hold Left or Right, then Fire |
| Pick up an item | Stand by it, crouch, Fire, choose an empty box, stand up |
| Drop an item | Crouch, Fire, choose the item, stand up |
| **P** | Pause (cannot be changed). The program looks for a small "p", so turn **Caps Lock off** if it doesn't work [game code] |
| **Esc** | Quit to the menu (cannot be changed). This ends your game, so don't use it as a "restart room" key |

The Amiga and Atari ST versions pause with the space bar instead.

---

## 4. How the game works

### 4.1 Energy, damage and lives

You start with **three lives** (the display shows two spares) and **24 points** of energy. Each world is divided into zones: when you die you go back to the start of the zone you were in, and you keep your weapons and potions. *(Lives and energy: manual + game code. Restarting: manual.)*

| Healing item | Energy restored |
|---|---:|
| Chicken leg | 2 |
| Apple | 3 |
| Loaf of bread | 4 |
| Small health potion | 12 (half) |
| Large health potion | 24 (all) |

[Verified — game code]

- **Most enemy shots** cost 2 points.
- **Touching a monster** costs 5 points, plus 1 for every 32 hit points it has left. Any monster except a guardian dies when you touch it, so a full energy bar can be spent to clear a dangerous spot. [Verified — game code]
- **The bar lags behind.** Your energy drops at once when you are hit, but the bar on screen falls one point at a time, and you die only when the *bar* is empty. If you eat or drink something in that moment, you can still survive. [Verified — game code]
- **Spikes** usually kill outright.
- **Long falls** hurt in proportion to their length. A drop of about seven map rows is roughly the safe limit (an estimate from the game code, not a measured figure). Use ladders and jump down sideways, platform by platform.
- **Healing is not wasted when you are full**: if you have a familiar, the surplus goes to its energy. [Verified — game code]

### 4.2 Keys

Keys come in two shapes and three colours. The manual gives the code:

| Key | Gold | Bronze | Iron |
|---|---|---|---|
| **Large, oval head** | Teleport door | Room door | Trapdoor or moving block |
| **The other shape** | World or level exit | Treasure room | Ordinary door |

Small chest keys open chests of the matching metal. Carry the right key to the right lever: the lever uses the key up.

**Teleport gems** move you as soon as you touch them. The **shop token** calls the shopkeeper.

### 4.3 Levers

Nearly every lever does something different the **second** time. Pulling a lever down and then putting it back up is often the solution, as the subtitle of the players' guide admits: "To reset or not to reset". Buttons are different: they are single stones that stick out slightly from the wall, and they are easy to walk past.

### 4.4 Your weapons

You can hold **three weapons at once**, and all of them fire together:

1. **One main weapon:** knife, throwing star, mace, axe, spear or lightning bolt. Picking up a new one replaces the old one, *even if the new one is worse*.
2. **Fireballs.**
3. **One of** magic axe, hunter or time bomb.

[Verified — players' guide + walkthrough + gods-deluxe]

Two things decide how good a weapon is, apart from its power:

- **Does it stop on walls?** Weapons that pass through walls can hit things in the next room.
- **Does it stop on monsters?** Weapons that don't stop can hit a whole line of monsters. The players' guide's example: against three monsters in a row, a throwing star (power 2) beats a mace (power 3).

**Powering up.** A small power potion gives **every** weapon you hold +1 power and a second direction of fire. A large one gives +2 and a third direction. After that, each step adds +1 power. Buying a second copy of a weapon does the same as a small potion, but only for that weapon. Potions are therefore nearly always better value. [Verified — players' guide + game code]

**Arcs** set the spread of your shots: *standard*, *intense* (narrow) or *wide*. Use standard as your default. Wide helps with fliers and ceilings, and intense helps against one tough target.

### 4.5 The adaptive help

Gods became known for "learning" how good you are. It is simpler than that. The game does not make monsters tougher when you do well. It leaves **gifts** at set places when you meet a condition, and shows a message such as "help bonus" or "speed bonus". The conditions it can test are your lives, your energy, the time taken, your score, and which items, weapons and levers you have used. [Verified — game code + gods-deluxe]

| Message | When you get it |
|---|---|
| **Help bonus** | You are nearly dead. One early example wants no spare lives, half energy or less, and at least a minute on the clock: it gives an extra life |
| **Lives / health bonus** | You are doing well: several lives, high energy, or both |
| **Speed bonus** | You reached a spot in time |
| **Score bonus** | You passed it with a high enough score |
| **Special bonus** | You solved a hidden puzzle |

**There is also a hidden boost for weak weapons.** From Level 2 on, if the combined power of your weapons is below a target, every hit does extra damage: about an eighth of the shortfall. The targets are **14** on Level 2, **22** on Level 3 and **34** on Level 4. Level 1 has no boost. [Verified — game code + gods-deluxe] It helps, but it does not replace good weapons.

An old tip says to lose a life on purpose before a new level so the monsters go easy on you. The author of gods-deluxe, who studied the game closely, says this is wrong: the only thing you gain is the chance of a help bonus.

### 4.6 Shops

There are seven shops: two on Level 1, two on Level 2, two on Level 3 and one on Level 4. You reach one by walking over a shop token.

- **Trade-ins:** when you buy a weapon that replaces one you hold, you get **half** the old one's value back. Several copies are worth more.
- **Potions marked "carryable"** take up an inventory slot. They work when you **drop** them.
- **Leave room for keys.** You have three slots, and most worlds need two of them.

### 4.7 Potions that change a fight

| Potion | Effect |
|---|---|
| **Small shield** (5,000) | About **15 seconds** of invulnerability. Anything you touch dies, so use it as a weapon. [Verified — manual + game code] |
| **Large shield** (20,000) | The manual says it halves damage for the rest of the world. In the demo's program nothing reads that setting, so it may not work on DOS. Try one before you rely on it |
| **Giant jump** | **20 seconds** of double-height jumps [game code] |
| **Freeze aliens** | Monsters stop for **10 seconds** [game code] |
| **Starburst** | Destroys the monsters on screen |
| **Attract / distract** | Lures or repels monsters, mostly thieves |
| **Familiar** | A small bird that fights for you. A second one refills it; *wings* and *power claws* improve it |

Shields and starbursts are taken away when you meet a guardian. *(Manual)*

### 4.8 Passwords and continuing

There is **no saved game**. Instead, a password restarts you at the **beginning of a level**, in the shop. The manual says you are given one when the game is over. The DOS program's own password screen announces the password for the *next* level, and skips the screen if that password was already made. So you may see each one only once: **write it down at once**.

**On DOS there is no universal password.** The game makes up **three random letters** for each of Levels 2, 3 and 4. They differ from one installation to the next, so passwords from a website won't work for you. [Verified — game code; Cyberly also says they depend on your system, and the two published DOS lists disagree completely: OLT / UME / KDY and TQP / UHG / JVQ]

- The words **NASHWAN, COYOTE** and **FOXX**, often listed for "Gods", are the **Mega Drive/Genesis** passwords. They do nothing on DOS.
- A password start gives you **80,000 gold** and the same shop you would have visited at the end of the previous level. [game code]
- You miss the score rewards you would have earned on the skipped levels. *(Players' guide)*
- **On a Level 4 password, buy maces or fireballs.** Without either you can't break the first block and are stuck in the first room. Press Esc and start again. *(gods-deluxe)*

---

## 5. Walkthrough

**How to read this section.** Each world starts with the short version, then the steps. Numbers in brackets, such as (10,32), are **(column, row)** on the maps in [§6](#6-maps). Those positions come from the gods-deluxe level data, so treat them as a guide on DOS. The steps come from the players' guide and Chadzelek's walkthrough, plus the solution shipped with gods-deluxe.

You never need every bonus. The players' guide says that if a section seems far too hard, it is probably optional.

### Level 1 — The City

#### World One

**In short:** treasure key → treasure room → world key → exit.

1. Take the knife (9,59) and climb to the middle floors. Pull the lever (6,44) to clear the spikes, then collect the **treasure key** on the far left (1,43).
2. Climb on. Pull the lever by the treasure room door (5,31) and go in for the **world key** (10,32) and a **small power potion**.
3. Climb to the top. Pull the lever (7,25) to open the exit.

**Shortcut:** with the treasure key in hand, put both early levers, (13,58) and (6,44), back in the **up** position. A block at the bottom left slides away and reveals a crystal, a power-up and a **teleport gem** (1,53) that takes you to the floor below the treasure room.

**Hidden bonus chain.** Three levers stand on the same floor, at (6,37), (7,37) and (13,37).

1. Pull the middle one (7,37) to remove the spikes, then the right one (13,37). An **iron chest and its key** appear.
2. Put the middle one back up and pull the left one (6,37) for a **fire crystal**.
3. Pull the exit lever within **two minutes** of starting the game. If you are too late, walk almost to the exit and come back, then use the lever again. *(The second method is from gods-deluxe.)*
4. A platform moves at the top left. Press the **hidden button** (1,26) for another fire crystal. This also unlocks a bonus in World Two.

#### World Two

**In short:** trapdoor key (far left) → trapdoor (far right) → pot → room key → stores → world key → exit.

1. Climb the ladder. Jump up left and press the hidden button (7,15), then take the **trapdoor key** at the far left (2,17).
2. Go right along the **top** platforms. The lower route is harder but has more crystals. Pick up the starburst (20,17), press the second hidden button (16,16), and use the key at the lever (26,21).
3. Drop through. Press the third hidden button (32,28) and take the **pot** (35,26).
4. Go down the ladder and collect the second trapdoor key (38,36).
5. Pull the **right** lever (36,38) first, **then the left** (31,38). A teleport gem drops, and it leads to a **second pot** (24,42). The wrong order creates spikes and you lose the second pot.
6. Take the **room key** (33,45). Go to the bottom, open the **stores** (lever at (31,58)) and hand over a pot for the **world key**. The second pot earns a special bonus.
7. Leave the stores and use the exit lever on the right (42,58).

**The treasure room without a key.** There is a **fourth hidden button** at (35,58), under the treasure room. Press all four and the floor opens, dropping everything within reach: an **extra life**, money and a steel chest with its key.

**Giant jump:** if you did the World One bonus chain, press the first hidden button with the trapdoor key in hand and a giant jump potion appears. It gets you to a gold mask and a health potion on the high platforms to the right.

**Another small bonus:** take the two *pots* that stand inside the stores to the exit, not the flasks. A half-energy bonus appears.

**Shop 1 (start of World Three):** buy **throwing stars** and the **standard arc**. Both guides agree on this.

#### World Three

**In short:** giant jump out of the pit → top left key → towers → left to two keys → right to the world key → down to the Centurion.

1. Pull **lever two** (47,46). It closes the trapdoors and clears the spikes from the pit. Drop in for the **giant jump** potion (54,57) and jump up through the shaft. If you miss the jump, wait two minutes and a teleport gem appears (51,52), but you lose the special bonus.
2. Take the **trapdoor key** at the top left (46,34). Use it at the lever (55,34), then **put that lever back up**. The monsters nearby drop a treasure key.
3. Use that key at the next lever (64,39). Because you reset the previous lever, a **shield** appears to protect you as you fall into the lower room. Climb out by the ladder and pull the lever by the door (71,39).
4. Climb the ladders to the towers. From the bridge, **jump left** over the high platforms, even though you can't see where you land. You will find a trapdoor key (77,8), a moving platform, and the **treasure key** (70,10).
5. Go back right. Use the trapdoor key at the lever (90,10) and drop onto a shield. Pull the lever below (93,25) and go through the door to the **world key** (101,7).
6. The door beside it (lever (101,5)) is the treasure room with the **lightning bolt**. See below before you take it.
7. Go down the ladder carrying the world key. A trapdoor key appears at the bottom; use it at (101,27) and drop to the last lever.

If the leap in step 4 worries you, take the **teleport key** (94,12) to the door lever at (101,11) instead. It carries you to the far-left platform, but you miss the gems on the way.

**Hidden passage:** reach the block at the end of the lower floor (75,39) with **more than two lives**, **more than 80,000 points** and within **2 minutes 20 seconds** of entering World Three. The block moves, and the passage behind it holds an extra life.

**Should you take the lightning bolt?** It has power 25 and makes the boss easy, but the shop takes it away afterwards. If you beat the Centurion **without** it, you get a **gold chest and key** instead. The Centurion is easy enough that the chest is the better choice. [Verified — players' guide + walkthrough + gods-deluxe]

#### Guardian: the Centurion

He walks and throws bouncing fireballs. Watch where they bounce **highest** and stand there: they pass over your head. Then step back and forth with him so the distance never changes, and keep firing. [Verified — players' guide + walkthrough]

Afterwards, climb to the temple, touch the shop token, then pull the lever for the exit door.

**Shop 2 (end of Level 1):** buy a **magic axe**, then spend everything else on **small power potions**. This is the **last shop where they cost 6,000**.

### Level 2 — The Temple

#### World One

**In short:** bring the elemental gems to the gem room, one at a time, to lower the world key.

The world key (117,43) sits on a block in the **gem room** that is too high to reach. Each gem lowers it a step.

1. Go right at once and press the hidden button (144,6) to open a trapdoor. Kill the pair of soldiers on the left; if you have more than one life they drop a **gold chest key**.
2. Go down and to the right until a **thief** appears. Don't kill him: let him jump up and steal the **shield** from behind the traps. Then lure him back with the gold key and kill him for the shield.
3. Climb past the traps and **wait for the shield to run out**. Then pull the lever (144,17). A treasure key appears and another thief runs to fetch it. Stand at the far right so your shield or shots don't kill him early, and take the key from him when he reaches you.
4. Go through the door. Collect the chest keys and drop down for the **ice gem** (116,4).
5. Open the gem room with the lever at (117,34). Deliver the **ice gem**, then the **fire gem** (105,54), then the **water gem** (110,40), one at a time. Monsters on the lower floors drop the last two. The players' guide insists on that order.
6. Take the world key and use the exit lever (106,58).

**Treasure room:** the lever at (117,56), with the treasure key. You can only go in once. Look for the gold chest key at the bottom.

**Bonus rooms:** keep pulling the gem room's inner lever (126,46) and a teleport gem appears. Go in with at least 60% energy. The far end has an **extra life**, a large health potion and a **giant jump**. With the giant jump you can reach the world key after only one gem.

#### World Two

**In short:** room key from pit one → teleport key above pit four → down pit three → through the door to the ship room → world key.

1. Ignore the **intense arc** on the way down (42,35) if you have the standard one.
2. Go right and up for the **gold chalice** (56,29), and pull the lever (51,27) to clear the traps below.
3. Climb down into **pit one**, on the left. Pull the lever (50,45) and take the **room key** (46,40).
4. Go back to the top. Walk right, drop into **pit two**, climb out on the right, and jump the gap to **pit four**. Take the **teleport key** (74,40).
5. Drop into **pit three**. Pull the levers at (69,35), (67,39), (65,45) and (67,50) one after another. Each closes the next trapdoor, so you go down one floor at a time.
6. At the bottom, open the side door (room key) and then the teleport door (teleport key). You come out near the ship room.
7. Take the **steel chalice** (82,37), open the ship room (81,35) and collect the **world key** (126,60).
8. Go back to the bottom of pit three. Use the world key on the lever at (64,59) and follow the corridor left to the exit.

**The three chalices:** the **iron chalice** (59,53) is behind trapdoors in pit two. Pull the **right** lever (59,43) first, then the left (57,43). Going down with a shield from the ship room is safest. With all three chalices, walk **under the ship** and a **treasure key** appears. Then leave all three in the room: a **steel chest and key** appear outside. The treasure room is by the lever at (56,43).

**Shop 3:** buy **spears** and, if you can afford them, power potions (they now cost far more). A **small shield** helps with the speed bonus in the second half of World Three.

#### World Three

**Part one: the mosaic.** Four pieces are missing. The first lies in the room (75,22).

1. Go left at once so you aren't trapped in the corner. Pull the left lever (66,25), kill the soldiers for a trapdoor key, then reset the lever. A block rises and takes you to the **door key** (66,22).
2. At the wall on the right, pull **right** (75,24), **left** (72,24), then **right** again. The wall slides away to reveal a corridor with four rooms.
3. Visit them in this order:

| Room | Bring | Get |
|---|---|---|
| **Armoury** (83,25) | Nothing | Skull. Leave the two spears for now |
| **Crypt** (91,25) | Skull | Mosaic piece and a jar of herbs. A lever inside drops the door key you need |
| **Apothecary** (87,25) | Herbs | Mosaic piece and the globe. It also has a lever to reopen the door |
| **Wizard's Study** (79,25) | Globe | Mosaic piece |

4. Go back for the spears, then finish the mosaic. A **teleport stone** takes you to part two.

**Part two: the candle.** This is the hardest part of the level, and a shield helps a lot.

1. Fight left until a trapdoor key drops. Use it at the far-right lever (70,11) and ride the platform up to a second trapdoor key (71,3).
2. Use the second key at the lever (55,11) and go down. Jump the trap and pull the lever at (61,19) to close a trapdoor above.
3. Climb back up and work your way left, closing trapdoors with the levers at (50,9), (52,7) and (46,3). Take the **trapdoor key** (39,4) on the left and the **candle** (52,1) on the right, using the moving platform.
4. Use that key at (38,11), carrying the candle, and drop through. Pick up the **door key** (41,10) on the way: it opens a small treasure room (60,3) with an **extra life**.
5. Go down to the **Study** (37,37). The candle lights it up and reveals the **door key** for the boss.

**The gold cross and the Chapel (well worth it):**

1. Before you leave the trapdoor area, put the three levers at (50,9), (52,7) and (46,3) **back up**. The spikes around the **gold cross** (27,20) disappear.
2. With the cross, climb back up quickly for a very large **speed bonus** that includes extra lives and crystals. gods-deluxe allows 230 seconds from the start of part two; its bundled walkthrough says 300. Either way, don't stop.
3. In the Study, the cross also reveals a **room key**. Use it at (21,39) to enter the Chapel, and jump onto the altar to swap the cross for the **dragon's gem**.
4. Take the treasure key, drop the spare candles, and use the treasure room above.

**In short, before the boss:** candle to the Study, cross to the Chapel, gem to the Dragon.

#### Guardian: the Dragon

**With the gem**, drop it near the entrance, as far right as you can. The Dragon will not pass it and wastes his fire on it. Stand between them and duck the small fireballs from his tail. [Verified — walkthrough + gods-deluxe]

**Without it**, duck and fire in turn. Don't drive him too far right, or the world key can fall off the screen when he dies.

**Shop 4 (end of Level 2):** you will pick up maces on Level 3 whether you want them or not, and they replace your spears. So **trade the spears for one throwing star** now and take the refund. Buy **fireballs** and save the rest.

### Level 3 — The Labyrinth

#### World One

**In short:** use the shortcut, then the treasure room at the bottom.

**The shortcut (recommended first time):**

1. Pull the first lever (12,12) for a starburst, walk a little past it, then **go back to the start**. A trapdoor key is waiting (4,1).
2. Go down, then right until you are under the block at (26,3). It lifts out of the way. You can also open it with no key by getting there in the first **25 seconds** without touching the first lever.
3. Follow the new passage to two fire crystals, a **wide arc**, **three maces** and the **treasure key**. The door takes you near the end of the world.

**The full route** gives more treasure and better weapons:

1. Go right and pull the lever at (31,9). It moves a block.
2. Pull the lever at (29,15). It opens the hive below, and you have **five seconds** before spikes appear. Shoot the **beehive** from the ladder with spears or magic axes, then get out. The **time bomb** in the first pit also works, but it replaces your magic axes and hurts you.
3. Drop down, open the passage (31,15) and the next door (37,15) for **three maces** and the **door key**.
4. Down on the left, use the door key at the lever (7,41) and climb to the three gems at the top left. The **middle** one leads to the **gold bowl**. The left one leads to bees and the right to bats; skip both.
5. Carry the bowl down to where the **teleport key** appears (2,22). Its door leads to a **power potion** and a treasure key.
6. Pull the lever at (21,31) a few times until a room key drops. The room beyond is the **thief's lair**: lure the thief with the attract potion to get his teleport key and open one more treasure room, with an extra life.

**The last treasure room (24,49).** This is where the world key is. Go in slowly, stay by the door and duck. Shoot the **whole ceiling**: it hides treasure, health and a starburst. Then take the **world key** (29,43).

**Shop 5:** buy power potions if you can, or trade the maces for **axes**.

#### World Two

**In short:** three gems, fire, water and ice, to the room with the lamps at the top middle.

1. **Fire gem.** A thief grabs it (49,34) at the start. A freeze potion stops him; so does pulling the first lever (47,29) at once. Otherwise, climb the long ladder, pull the lever on the way (58,15) so the shooters can't reach you, and open the door at (68,24). Pull the lever at (58,47) **twice**, kill the thief and take the gem.
2. **Water gem.** Go down on the right. Pull the levers at (86,28) and (84,28), then the one at (85,36) **twice**: the first opens the door, the second removes the spikes. The gem is at (82,38).
3. **Ice gem.** Open the door at (81,9). Three levers work as a combination: (83,9), (84,9) and (86,9). For the gem (83,6), set the first **up** and the other two **down**.
4. When all three gems are in place, the exit door opens at (71,14).

**Full energy bonus:** reach the top of the long ladder with **full energy and without dying** and a trapdoor key appears (59,10). Take it to the lamp room to open a way down into the treasure room.

**Massive chest, part one:** before taking the gem, pull the ice room levers **left to right**. A block moves on the right. Press the **hidden button** (91,9), then the lever (94,9) for the treasure room and its **gold chest**. The button is the first of three.

#### World Three

**In short:** flask → ceramic pot → trapdoor key → a quick climb → the Minotaur's door.

Leave alone any lever not mentioned here. Several of them only create traps.

1. Go down the first ladder for the **flask** (98,50).
2. Climb right to the upper platform. Pull the lever at (105,32) quickly so a block shields you, and press the **hidden button** over the trapdoor (103,32): that is part two of the massive chest. Take the **ceramic pot** (106,35).
3. **Extra life:** below, pull the lever at (98,39), then run right and pull (101,39). Grab the extra life and get out: spikes follow within seconds, and a speed bonus waits.
4. With both vessels, pull the lever at the far right (122,39). They turn into a **trapdoor key**.
5. Use it at (116,39). You now have **15 seconds** to jump up to the **teleport key** (120,29). Grab the treasure key and the shield, then drop.
6. **Treasure room** (112,39): press the third hidden button (110,53). If you pressed all three, a **massive chest** opens in a shower of crystals and masks.
7. Put the far-right lever (122,39) back up to open the Minotaur's door.

#### Guardian: the Minotaur

He plays like the Centurion, except that he **jumps**. He steps back just before a jump. When you see that, **run under him** to the other side and hit him from behind. *(Players' guide, gods-deluxe.)* Chadzelek's variant is to stand just left of where his shots land and run left when he steps back.

**Shop 6 (end of Level 3):** buy **maces or fireballs** (you need one of them to break blocks), a **hunter** to replace the magic axe, and power potions. The hunter pushes out your *fireballs* if you hold a time bomb.

### Level 4 — The Underworld

#### World One

**In short:** door key → room key → room of traps → world key → up and out.

1. Climb to the top middle and break the block under the **door key** (10,17). Use it at (16,16).
2. The scroll says "I wouldn't go down there". Ignore it. Drop into the pit (18,28): a block slides under you and you get a **fire crystal**. It works **once**, so don't try it again after you die.
3. Go through the door at (24,22), climb down the ladder and break the blocks on the left. Pull the lever (24,29) for a starburst. It also opens the way to the **room key** and **gold chest key** (29,18) above.
4. Go down to the lever at (13,41) and enter the **room of traps**.
5. **At once**, jump up left and pull the lever at (96,54). If you are slow, a block pushes the world key into the traps. Pull it again to close the trapdoor, then take the **world key** (101,55) and the trapdoor key.
6. Too late? Use the trapdoor key to reach the **time bombs** (94,45) and blow the traps up.
7. At the top of the room, take the second trapdoor key and leave.

**Gold chest:** use that key at the lever (4,41). Go down for the **gold chest** and another trapdoor key (1,58), which moves a block further up. On the way to the exit, breakable blocks at the far left hide a hunter and large health potions.

**Extra life:** after using the starburst, climb up and left, get yourself killed, then go to where the room key was. The players' guide says you get a life with full energy. [Reported]

**Shop 7 (last shop, start of World Two):** maces if you don't have them, fireballs, a hunter, **power potions** and **extra lives**. Spend everything.

#### World Two

**In short:** three alchemist's tools: gold bowl, pestle and mortar, lamp. Bring them to his room for the world key.

**First, the free familiar:** climb to the top left for the **room key** (7,1). Use it at (17,10) to enter a bonus room full of blocks and treasure. Take the **oil lamp** (19,59) from the lower right. Then go right and pull the lever at (39,14): the lamp becomes a **familiar**.

1. **Gold bowl.** Go right over the breakable blocks. Shoot as few as possible or you won't be able to climb. The bowl is at the foot of the ladder (62,20). Up the ladder is a treasure key (56,6).
2. **Pestle and mortar.** Open the door at (61,29). Climb for the attract potion and pull the lever (118,51) to destroy the trap. Pull the next lever (120,55) to call a thief, then **drop the potion** by the door. He brings the pestle to you.
3. Open the next door (57,28). Press the hidden button (52,28) with the treasure key for a treasure room with an extra life. Then pull (51,28): the floor drops you to the bottom, and there is no way back.
4. **Lamp.** Go down and left. Break the blocks to find a door key (35,58). Use it at (41,51), climb and break the blocks for the **lamp** (24,49) and a gold chest.
5. Take all three tools to the lever at (54,53). It gives you a trapdoor key and opens the **alchemist's room**. Take the **world key** (57,47) and leave.

**Warning:** if you rely on fireballs and have a familiar, the familiar throws them, too high to break the blocks round the lamp. Carry maces, or let the familiar die first. *(gods-deluxe; Chadzelek also recommends maces here.)*

Your inventory is emptied before World Three, so don't save potions. *(Chadzelek)*

#### World Three

**In short:** spear → door → pit → cave → world key → last door.

1. Monsters near the first ladder drop a **spear**. You **must be carrying it** at the lever (75,33). Let the thief there bring you the **treasure key**, then kill him. Pull the lever once to cover the spikes and again to open the door.
2. Go through, then down the ladder on the right. Pull (76,12), then (81,12), and go through the door.
3. Three levers stand together at (112,12), (113,12) and (114,12). Pull the **left** one to open the pit, then the **middle** one to knock the **trapdoor key** into it.
4. Drop into the pit. A shield appears as you fall. Take the key. The door at the bottom leads to the **treasure room** if you have the treasure key.
5. Return to the door by the ladder (lever (126,10)). It now leads to a **cave** with the **world key** (73,23) and a **large power potion** (76,22).
6. Climb up out of the cave. Press the hidden button at (72,6) with the trapdoor key and shoot the blocks to free the **axes**. They pass through walls and monsters.
7. On your way back right, close the pit with the left lever. Then use the last lever (106,11).

**Easier axes:** if you have maces, the blocks break much faster. To get some, close the pit again with the left lever, then pull the **right** lever (114,12). The thief above fetches the mace and brings it to you. *(Players' guide)*

#### The Final Guardian

A giant skeleton. A **worm** comes out of its skull and kills you on contact, and it also throws small fireballs.

- Fight from the **first platform by the entrance, at its far left edge**. gods-deluxe's walkthrough calls it the only place the worm can't reach you.
- Duck the small fireballs and fire between them.
- Chadzelek's method: when the worm comes out, jump to the middle platform so that it flies past behind you, then drop back to the entrance.
- Expect to lose lives. This is what you saved them for.

When it falls you get about **nine or ten extra lives** and the game restarts at The City.

---

## 6. Maps

**Where the maps come from.** Maps 6.1–6.4 are drawn from the level data of the **gods-deluxe** remake, which follows the Amiga and Mega Drive originals. They are **not** decoded from the retail DOS files, which were not available, so small details may differ. One known difference is a longer first ladder in Level 1, World Two. Area names on the maps are descriptions, not names from the game.

**How to read them.** One square is a tile 32 × 16 pixels. Columns run across the top and rows run down the side. Levers are the small pink squares, and hidden buttons are the pale pink dots.

### 6.1 Level 1 — The City

![Gods — Level 1: The City](maps/Gods/03-level1-the-city.svg)

### 6.2 Level 2 — The Temple

![Gods — Level 2: The Temple](maps/Gods/04-level2-the-temple.svg)

### 6.3 Level 3 — The Labyrinth

![Gods — Level 3: The Labyrinth](maps/Gods/05-level3-the-labyrinth.svg)

### 6.4 Level 4 — The Underworld

![Gods — Level 4: The Underworld](maps/Gods/06-level4-the-underworld.svg)

### 6.5 The DOS demo level

The DOS demo contains one level that is not in the full game. Its data calls it "The 4 A.M. Mix". Its start is on the rooftops, not at the bottom of the citadel. These two maps were decoded from the demo's own files.

![Gods — DOS demo level, main building](maps/Gods/01-level1-section-a-citadel.svg)

![Gods — DOS demo level, separate rooms](maps/Gods/02-level1-section-b-catacombs.svg)

What the demo's data says about its puzzles [Verified — game data]:

| Where | What you need | What it does |
|---|---|---|
| Door at (13,51), lever 5 | Armoury key (1,44) | Leads to the **Armoury**, with the treasure key and the king's skull |
| Door at (6,32), lever 20 | Treasure key | Opens the room with the gold cross and the door key |
| Door at (25,22), lever 7 | Teleport key (2,20) | Leads to the **Teleport Room**. Its stones go on to the **Trap Room** and the **Thief's Lair**, where the funeral urn is |
| Rooftop at (13,18) | Cross, skull **and** urn | A second teleport key appears |
| Door at (15,17), lever 6 | Second teleport key | Leads to the **Crypt**, full of crystals |
| Rooftop at (26–28,16) | Ceramic pot (22,42) | Three extra lives appear |

How the demo ends was not worked out.

---

## 7. Reference

### 7.1 Weapons

Prices and properties are from the Bitmap Brothers' players' guide. The DOS demo's data agrees except where noted.

| Weapon | Price | Power | Stops on walls | Stops on monsters | Notes |
|---|---:|---:|---|---|---|
| Knife | 2,500 | 1 | Yes | Yes | Your first weapon |
| Throwing star | 5,000 | 2 | Yes | No | Good in the early game. The demo's price is 20,000 |
| Mace | 7,500 | 3 | Yes | Yes | **Breaks blocks.** Forced on you on Level 3 |
| Axe | 10,000 | 4 | No | No | gods-deluxe lists 12 and rates it twice as strong as the spear. Worth trying |
| Fireball | 12,500 | 5 | Yes | Yes | Fires as well as your main weapon. Also breaks blocks |
| Hunter | 15,000 | 5 | No | Yes | Homes in on targets. Shop 6 onward |
| Magic axe | 15,000 | 3 | Yes | Yes | Fires as well as your main weapon. The demo's price is 10,000 |
| Spear | 17,500 | 6 | No | No | Best main weapon in the shops by the players' guide's numbers |
| Time bomb | 20,000 | 20 | No (gods-deluxe: yes) | No | Not sold. Hurts you too. Destroys hives and traps |
| Lightning bolt | 30,000 | 25 | No | No | Not sold. End of Level 1 only |

### 7.2 Potions, food and other items

| Item | Price | Notes |
|---|---:|---|
| Chicken / apple / bread | 650 / 1,000 / 1,300 | |
| Weapon arc (any) | 1,000 | Standard, intense, wide |
| Small / large health | 4,000 / 8,000 | |
| Freeze aliens | 4,000 | The demo's price is 0 |
| Small shield | 5,000 | Invulnerability |
| Large shield | 20,000 | Half damage (see [§4.7](#47-potions-that-change-a-fight)) |
| Small power potion | 6,000 on Level 1, then 17,500 | See the note below |
| Large power potion | 12,000 on Level 1, then 32,000 | Not sold in the first two shops |
| Magic wings / power claws | 5,000 / 10,000 | Upgrade the familiar |
| Starburst | 10,000 | |
| Extra life | 20,000 | The demo's price is 10,000 |
| Familiar | 30,000 | |

**Power potion prices jump after Level 1.** The players' guide and gods-deluxe agree on this, give or take 500 on the large one. The author of gods-deluxe adds that the shop at the end of Level 2 charges 20,000 for the small one.

### 7.3 Treasure

| Treasure | Value | Treasure | Value |
|---|---:|---|---:|
| Coins | 2 | Diamond | 500 |
| Crystal | 75 | Gold mask | 800 |
| Jewel | 150 | Water crystal | 1,000 |
| Small bag of gold | 200 | Iron chest | 1,000 |
| Large bag of gold | 400 | Fire crystal | 1,500 |
| Gold plate | 400 | Steel chest | 2,000 |
| Necklace | 500 | Gold chest | 3,000 |

These are the players' guide's figures. The DOS demo uses different ones, mostly higher, but lower for steel (800) and gold (1,800) chests. The full DOS game's values were not checked. Gold is capped at **500,000**. [game code]

### 7.4 What each shop sells

Nearly every shop sells health, arcs, food, starbursts, freeze potions, small shields and power potions. The rest changes. [game code; gods-deluxe agrees closely]

| Shop | Where | Weapons and specials |
|---|---|---|
| 1 | Level 1, before World Three | Knife, throwing star |
| 2 | End of Level 1 | Throwing star, fireball, **magic axe**, extra life. Small power potions only |
| 3 | Level 2, before World Three | Throwing star, magic axe, fireball, **spear**, extra life |
| 4 | End of Level 2 | Throwing star, fireball, spear, **familiar** with wings and claws, large shield, extra life |
| 5 | Level 3, after World One | Throwing star, mace, **axe**, fireball, spear, familiar set, large shield |
| 6 | End of Level 3 | Fireball, spear, axe, **hunter**, mace, familiar set, large shield, extra life |
| 7 | Level 4, after World One | The same as shop 6, and your **last** shop |

### 7.5 Extra lives and crystals for points

| Reward | Given at |
|---|---|
| Extra life | 50,000 · 160,000 · 300,000 · 500,000 · then every 200,000 |
| Fire crystal | 100,000 · 250,000 · 400,000 · 600,000 · then every 200,000 |

[Verified — players' guide + game code]

**The bonus at the end of each world** is 2,000 points for every spare life, 80 for every point of energy, and 1 for every 8 gold you hold. The gold is counted, not taken. [Verified — game code]

### 7.6 Monster types

| Type | What it does |
|---|---|
| **Killer** | Comes for you. Smarter ones follow you around the level |
| **Flier** | Also attacks, and dodges your shots |
| **Thief** | Goes for objects. It will carry one towards you or away from you, and only attacks when there is nothing to steal |

*(Manual)* Weak monsters have around ten hit points. The toughest have 250 or more. *(Players' guide)*

---

## 8. Tips & strategy

- **Thieves are tools.** If something sits behind spikes, wait for a thief. Lure him with treasure or an attract potion, then kill him.
- **Don't shoot everything on sight.** Several keys are carried by the monster you were about to kill, or fall into a trap if you kill it in the wrong place.
- **Reset levers before you give up on a puzzle.** Up, down, and up again is often the solution.
- **Finish the bonus rooms before you leave a world**, and prepare first: some treasure rooms can only be entered once.
- **Eat before you leave a world.** Every point of energy is worth 80 points at the exit, and enough points bring extra lives.
- **Buy power potions at the end of Level 1.** They nearly triple in price afterwards. For most of the game this is your best use of money.
- **Sell weapons you are about to lose.** Trade the spears before Level 3's maces, and the maces for axes later.
- **Check every pickup on the floor.** A knife or mace replaces a better main weapon without asking.
- **Save the small shield for speed runs.** 15 seconds covers most of a dangerous stretch, and you kill whatever you touch.
- **You can fight from a ladder.** Hold Left or Right and fire.
- **Go down sideways.** Long straight falls cost energy.
- **Don't take the time bomb** unless you need it for the hive. It replaces the magic axe or hunter.
- **Bank lives for the last boss.** Chadzelek reached it with about 15 spare.
- **On a first playthrough, use the shortcuts** in Levels 1 and 3. Then learn the hidden puzzles from the levels you already know.

---

## 9. Cheats & exploits (no trainer needed)

### 9.1 Built-in cheats and passwords, by platform

**On DOS there is no known cheat code.** During play, the DOS demo's program checks for only two keys besides the controls: **P** and **Esc**. [Verified — game code] No source gives a DOS code, and people asking for one on the VOGONS forum were only offered file patches and memory tools. One gap remains: the demo leaves out the password screen, so the retail game's screen could not be checked for a secret word.

| Platform | Code | Effect | Status |
|---|---|---|---|
| **DOS** | Your own three-letter passwords | Start at Level 2, 3 or 4, in the shop, with **80,000 gold**. Different on every installation ([§4.8](#48-passwords-and-continuing)) | [Verified — game code] |
| **Mega Drive / Genesis** | Password `MESIENTOTANFELIZ` | Invincibility | [Verified — Almar's Guides + Cheat Happens] |
| **Mega Drive / Genesis** | Passwords `NASHWAN`, `COYOTE`, `FOXX` | Start at Level 2, 3, 4 | [Verified — Almar's Guides + a 1993 Sega newsgroup list] |
| **SNES** | Passwords `SD1`, `MGB`, `BMH` | Start at Level 2, 3, 4 | [Reported — Almar's Guides] |
| **Amiga** | Password `SORCERY` | Unlimited energy, in some early versions only | [Reported — several Amiga cheat lists, which may copy each other] |
| **Atari ST** | Password `SORCERY` | Unlimited energy, in "a few special versions". The *ST NEWS* writer could not get it to work | [Reported — *ST NEWS*, Atari Wiki] |
| **Amiga** | Level 2: `JZS`, `CEL`, `APV`, `MAO`, `ANQ` · Level 3: `SFJ`, `HHO`, `AVJ`, `OTX` · Level 4: `USX`, `DRA`, `LHH`, `PBI` | Start at that level. Two of the lists warn that passwords may be unique to each copy, so don't expect these to work | [Reported — Amiga cheat lists] |
| **Amiga** | The words `MagicPockets` and `Coke` | No known effect. One list says they are in the program and suggests trying them | [Reported — Ami Cheats] |

**None of the console, Amiga or ST codes is known to work on DOS.** The words of five letters or more were searched for in the demo's files, in plain and simply scrambled form, and are not there. Some websites print the Mega Drive words without naming the platform, which is why they turn up as "PC cheats".

Codes for cheat cartridges, file patches and hex edits are left out on purpose.

### 9.2 Gameplay exploits and bugs

"Yes" under *On DOS?* means the trick was confirmed in the DOS demo's program, or in the manual, which covers the IBM version. The demo appears to use the same engine as the full game. None of these tricks was played through on DOS for this guide.

| Trick | Where | On DOS? | Status |
|---|---|---|---|
| **Die in the doorway for millions of points.** See below | End of a world | Cause is in the DOS program | [Verified — Amiga cheat lists + game code] |
| **Heal after a fatal hit.** You die when the bar on screen is empty, not when you are hit. Food or a potion taken while it falls can save you. You have 1.4 seconds at most | Everywhere | Yes | [Verified — game code] |
| **Ram strong monsters.** Contact kills any monster except a guardian. It costs 5 energy, plus 1 for every 32 hit points it has left, so even a 250-point monster costs about half your bar | Everywhere | Yes | [Verified — game code] |
| **Use the small shield as a weapon.** Contact still kills them and costs you nothing | Everywhere | Yes | [Verified — game code + gods-deluxe] |
| **Overheal into the familiar.** Spare energy from food and potions goes to the bird | Everywhere | Yes | [Verified — game code] |
| **Score with unspent gold.** Every exit pays 1 point per 8 gold and leaves you the gold, up to 62,500 points a time | Everywhere | Yes | [Verified — game code] |
| **Let thieves do the fetching.** They carry things out from behind spikes and from places you can't reach | Everywhere | Yes | [Verified — manual + players' guide] |
| **Skip the lightning bolt** and beat the Centurion for a gold chest | Level 1 boss | Not checked | [Verified — players' guide + walkthrough] |
| **Wait two minutes** and a teleport gem saves you the giant jump | Level 1, World Three | Not checked | [Verified — players' guide + gods-deluxe] |
| **Drop the dragon's gem** by the entrance: he won't walk past it | Level 2 boss | Not checked | [Verified — walkthrough + gods-deluxe] |
| **Keep the time bomb.** On the Level 3 shortcut the game says your bomb has been removed, but it hasn't. You can take it into World Two and clear most of the spikes, as long as you don't die first | Level 3 | Not checked | [Reported — gods-deluxe; version not stated] |
| **Score display fault.** After ten or more times round the game, the score starts to show symbols among the digits | Repeat games | Not checked | [Reported — gods-deluxe; version not stated] |

**Die in the doorway, step by step.** The Amiga lists describe it at the exit of Level 2, World One:

1. Finish the world as usual and open the exit door. Two thieves appear as you come down the last ladder. A magic potion released before you climb down helps to bring them to you. *(The lists don't say which potion. Attract is the likely one.)*
2. Have so little energy that touching one of them would kill you.
3. Stand in front of the open door. At the moment they touch you, push **Up** to go through.
4. The bonus counter runs for a long time. You may lose the life, but you start World Two with about **5 million points and 28 extra lives**.

*Why it works:* the exit bonus pays 80 points for each point of energy. The DOS program does not check whether your energy has gone below zero, and it reads a small negative number as about 65,500. That gives about 5.2 million points, which matches the lists' figure. Any exit should do, as long as a touch kills you while the bar still has a little way to fall. The more energy you have before the hit, the more time you get, but it must still be a fatal hit.

**Ways to get stuck, so you can avoid them:**

- Starting Level 4 from a password without maces or fireballs. You can't break the first block. [Reported — gods-deluxe]
- Level 4, World Two, with only fireballs and a familiar. The familiar's shots pass over the blocks. [Reported — gods-deluxe]
- Dropping a shield or starburst in a boss room. It only appears after the boss is dead. [Reported — gods-deluxe]
- Driving the Dragon to the far right before he dies. The world key may fall out of reach. [Reported — players' guide]

### 9.3 Save and file tricks

There is no saved game to edit or copy.

- **Keep your passwords.** The DOS program contains the name of a small file, `PCGODS.DAT`, in the root of the drive, and the message "disk error - password not saved". The full game probably keeps your passwords there. The demo never uses the file, so this is not confirmed. If you move the game to another machine or DOSBox folder, copy the file if you have it, and keep the passwords on paper too.
- **Don't trust password lists.** They belong to the person who made them.

---

## 10. Sources

**Opened and read for this guide**

- *Gods* manual, scanned: <https://www.dosdays.co.uk/media/games/gods/Gods_Manual.pdf>
- *Gods* PC quick reference: <https://www.dosdays.co.uk/media/games/gods/Gods_Quick_Reference.pdf>
- DOS Days, *Gods* page (versions, requirements, copy protection, passwords): <https://www.dosdays.co.uk/topics/Games/game_gods.php>
- *Player's Guide to Gods*, by the Bitmap Brothers with notes by Richard Karsmakers, *ST NEWS* volume 7 issue 1: <https://st-news.com/issues/st-news-volume-7-issue-1/features/players-guide-to-gods>
- Thomas Chadzelek's walkthrough: <https://www-hotz.cs.uni-saarland.de/home/chadzele/Gods/gods.html>. DOS Days hosts a copy
- *gods-deluxe* by jotd666: level data, level code, bundled walkthrough and notes on bugs in the original: <https://github.com/jotd666/gods-deluxe>
- Cyberly, PC passwords: <https://www.cyberly.org/game-cheats/pc/gods.html>
- VOGONS forum, request for DOS cheat codes: <https://www.vogons.org/viewtopic.php?p=366377>
- MyAbandonware, comments listing the Mega Drive words without a platform: <https://www.myabandonware.com/game/gods-15v>
- Cheat Happens, Genesis: <https://www.cheathappens.com/9565-Genesis-Gods_cheats>
- rec.games.video.sega, "Secrets of the Sega Sages", November 1993: <https://groups.google.com/g/rec.games.video.sega/c/t8qO6XVWZC4/m/my-groups>
- *ST NEWS* volume 11, Atari ST cheat list: <https://st-news.com/issues/st-news-volume-11-issues-1-2/features/encyclopaedia-peculatoria-mk-iii/part-1-action-fighter-ivanhoe>
- Amiga cheat lists on Aminet: Cheat Collection <https://aminet.net/game/hint/CheatCollectE.lha>, CheatsCodes <https://aminet.net/game/hint/CheatsCodes.lha>, Ami Cheats <https://aminet.net/game/hint/amicheats.lha> and Amiga Cheat-Box <https://aminet.net/game/hint/ACheatBox-HTML.lha>
- Almar's Guides, SNES: <https://almarsguides.com/retro/walkthroughs/snes/games/gods/> and Genesis: <https://almarsguides.com/retro/walkthroughs/genesis/games/gods/>
- Atari Wiki: <https://atari-wiki.com/index.php?title=Gods>
- Wikipedia: <https://en.wikipedia.org/wiki/Gods_(video_game)>

**Game files read:** the DOS demo's program, weapon table, object table and level files. This is what "game code" and "game data" mean above. The retail DOS level files were not available.

This repository also has a live-memory trainer for the game: [GodsTrainer](../GodsTrainer/README.md).

**Corrections to the earlier version of this guide**

- NASHWAN, COYOTE and FOXX were given as the DOS level passwords and said to be stored in the program. They are not in it. They are the Mega Drive passwords. DOS passwords are three random letters.
- The analysed program and files were described as the full DOS release. They are the DOS demo's, and its one level is not Level 1 of the full game.
- The `BIT` cheat for Amiga and Atari ST was removed. None of the cheat lists read for this guide has it.
- Esc was described as an instant-death key. It quits to the menu.
- The old object table had wrong numbers, names and prices. The tables in §7 replace it.
- The "exploits" in §9.2 were numbered trigger rules from the demo level. They were replaced with tricks for the full game.
- Maps 6.1–6.4 were captioned as retail DOS maps. They come from gods-deluxe. Several labels on the two demo maps named objects that aren't there, and were corrected.
