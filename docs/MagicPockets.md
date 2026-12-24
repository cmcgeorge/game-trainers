# Magic Pockets — Strategy Guide & Clue Book

*The Bitmap Brothers / Renegade Software, 1991 (Amiga, Atari ST, Acorn Archimedes, MS-DOS) · Covers: the MS-DOS version, checked against the files of the DOS playable demo. World 1 is covered in detail. Worlds 2–4 are not in the demo, so those notes come from the manual, a published hint file and maps of the Atari ST version, and are marked as such.*

> **Spoiler levels.** Sections 1–4 explain the controls and the rules. Section 5 walks through the levels, section 6 has full maps of World 1, and sections 7–9 give away prize tables, secret rooms, warps and level codes.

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

**Where facts come from.** "Game code" and "game data" mean the program and level files of the DOS demo, which were read, not played: nothing here was tested by running the game. "Manual" is a typed copy of the original manual. "Hint file" is the walkthrough by dELTA tX and Jeff Fabre (JOTD). Both come with the Amiga hard-disk installer package on whdload.de. "ST maps" are Kroah's published maps of the European Atari ST version. **[Verified]** means two independent sources agree or the DOS code or data shows it. **[Reported]** means one source only.

---

## 1. The game at a glance

You are the **Bitmap Kid**, whose magic trousers have bottomless pockets. His four best toys have sunk into them, so he climbs in after them. Each of the four worlds is a corner of "PocketLand", and in each one the locals are playing with one of his toys.

You run, jump and throw things out of your pockets. Small shots kill. The largest shot **traps** an enemy inside it, and bursting the trap gives you a prize. Which prize you get depends on how many enemies you killed since the last one, and learning that count is most of the game.

| World | Pocket power | Best toy | Sections | Final event |
| --- | --- | --- | --- | --- |
| 1. The Cave | Whirlwinds | Bike | 5 | Bike race |
| 2. The Jungle | Clouds | Boxing gloves | 6 | Fight the gorilla |
| 3. The Lake | Ice cubes | Diving helmet | 7 | Find the treasure |
| 4. The Mountain | Snowballs | Space hopper | 8 | Transport to home |

[Verified — manual + game code]

There are no save games. You get five lives per section and a small number of continues. The title tune is an instrumental of Betty Boo's *Doin' the Do*. [Reported — Wikipedia]

---

## 2. Getting started

### Which version do you have?

The DOS copy found on most download sites is a **playable demo**: its own description file says "Playable demo. Requires VGA". It holds the map of **World 1, section 1 only**. [Verified — game files + DOSGames.com, which lists it as a one-level demo]

- When you leave section 1, by the exit or by the warp, the program looks for files the demo doesn't have and drops back to DOS with a disk error. That isn't a fault in your copy. [Verified — game code; not played]
- The rest of World 1's enemies and items are still in the demo's data, which is why this guide can cover all of World 1.
- The demo gives you **one** continue. The Amiga version is reported to give three.

| Version | What differs |
| --- | --- |
| DOS demo | Section 1 only, no level codes |
| Full DOS and US Amiga (1992) | Reported to be the same game. Has an easier new section 1 and level codes. The old European section 1 became section 3 |
| European Amiga and Atari ST (1991) | No level codes. Starts with the harder section 1. Its own section 3 was dropped from the US version |

[Reported — hint file]. **Section numbers in this guide are the DOS/US ones.** The full DOS version may differ in places: the US Amiga version moves the bike, start or exit in sections 4 and 5 compared with the demo's data.

### Running it

1. Run `SETUP.EXE` to pick sound, graphics and controls. It saves them in `POCKETS.INI`, a plain text file.
2. Run `POCKETS.EXE` in DOSBox or DOSBox-X. DOSGames.com offers the demo ready-packed with DOSBox.
3. If it stops with a sound card error, choose **AdLib** or the PC beeper in `SETUP.EXE`.

### Your first five minutes

1. Practise the throw: tap fire for a small whirlwind, hold it for a big one.
2. Kill a few enemies with small shots, then trap one with the largest whirlwind and jump on it. The more you killed first, the better the prize.
3. Pick up milk, coffee and tea whenever you see them.
4. Follow the arrow that flies out with your shots. It points to the toy, and the toy is always near the exit.

---

## 3. Controls

The demo comes set to the arrow keys and Space. `SETUP.EXE` can change the keys or switch to a joystick.

| Key | Action |
| --- | --- |
| Left / Right | Walk, or steer in the air |
| Up | Jump. You pass up through any platform and land on it if there is room |
| Down | Pick up, use or drop a special item |
| Space, tap | Small shot |
| Space, hold and release | Bigger shot. There are four sizes |
| Hold Space, then Up / Down / a direction | Throw high / low / long. Stand still to aim |
| `P` | Pause |
| `Q` | Give up and go back to the start |
| `Ctrl`+`C` | Quit to DOS |

[Verified — manual + game code and settings file]. `Esc` does nothing during play.

**Spinning.** Jump on top of your own largest whirlwind or cloud, or fall a long way, and the Kid spins. While spinning he can't be hurt and kills what he touches. In the European version you pull Down on the whirlwind to spin. You can't spin while carrying or wearing a special item. [Verified — manual + hint file] The US and PC versions spin without the pull. [Reported — hint file]

---

## 4. How the game works

### Lives, continues and the Bubble

- Touching an enemy costs a life, but you are then safe from further hits for a few seconds. [Verified — manual + game code]
- Every section starts with five fresh lives, so lives saved are worth points but don't carry over. [Verified — manual + game code]
- A **continue** restarts the section with the score you had when you entered it. [Verified — game code]
- If you hang about, the **Bubble** drifts after you. If it catches you it takes all your power-ups. It can be killed, for 5,000 points. [Verified — manual + game code]

### Killing or trapping

Each enemy has hit points: one small shot takes one, bigger shots take more, and a wounded enemy is stunned. The largest shot can trap an enemy, but only for a short time. Burst it before it breaks out:

- Walk into it: one sweet.
- Hit it with a hard spin: five sweets. [Reported — manual]

Tough enemies may need softening up with small shots first.

### The kill count decides the prize

The game counts enemies you kill **without** trapping. When you burst a trapped enemy it pays out by that count, then starts again from zero. The next prize is shown at the bottom of the screen: sweets on the left, power-ups on the right.

- Normally you get a **sweet**. The more kills, the better the sweet.
- Each time you have earned another **5,000 points**, the next burst gives a **power-up** instead.

| Kills since the last burst | Sweet | Points | Power-up |
| --- | --- | --- | --- |
| 0 | Pod | 100 | Silver star |
| 1 | Sugar cane | 200 | Small milk |
| 2 | Ice lolly | 300 | Cocktail |
| 3 | Sweet | 400 | Pop |
| 4 | Chocolate bar | 500 | Coffee |
| 5 | Cup cake | 600 | Tea |
| 6 | Ice cream | 700 | Magic potion |
| 7 | Liquorice allsort | 800 | Fruit drink |
| 8 | Wine gum | 900 | Large milk |
| 9 | Pile of coins | 4 × 1,000 | Gold star |

[Verified — game code + hint file]

After nine kills the sweet stays at coins until you burst something. The power-up list goes round again: ten kills is a silver star, eleven a small milk, and so on.

Enemies that eat sweets lying around leave a power-up when they die, so they are worth a visit. [Reported — manual]

### Silver and gold stars

A **gold star** turns into a special item. Which one depends on how many silver stars you hold, and it uses them all up.

| Silver stars held | Gold star gives |
| --- | --- |
| 0 | Face mask |
| 1 | **Transporter helmet** (secret rooms and warps) |
| 2 | Bitmap shades |
| 3 | Bag of nails |
| 4 | Gasoline |
| 5 | Laser helmet |
| 6 (the most you can hold) | Spiky helmet |

[Verified — game code + manual, which lists the same seven items]

### Secret rooms

Every section has at least two secret rooms, and only a Transporter helmet takes you there. Each helmet you use in the section takes you to the next room. When you have seen them all, the next helmet takes you straight to the exit. Rooms are timed; you are sent back when time runs out. [Verified — manual + game code + hint file]

The first section of each world also hides a way to **skip to the next world**: see [§9.2](#92-gameplay-exploits-and-bugs).

### End of a section

You are paid for enemies killed, lives left, spare silver stars, time, a helmet you are wearing, and for leaving **with the best toy**. A warp pays 200,000. [Verified — game code + hint file]

---

## 5. Walkthrough

Numbers in brackets match the numbered maps in [section 6](#6-maps).

### World 1 — The Cave

Whirlwinds bounce off floors and walls. The world's trick is **dissolving blocks**: hit them with whirlwinds to clear them. Big whirlwinds bounce off and shrink one size each time. The bike kills whatever it touches; tap fire quickly to speed up into a wheelie, then hold fire to stay in it. Cavemen will steal the bike if you are slow. [Verified — manual + hint file]

How many enemies are placed in each section [Verified — game data]:

| Section | Green blobs | Snails | Cavemen | Frogs | Bats |
| --- | --- | --- | --- | --- | --- |
| 1 | 25 | 6 | 9 | 10 | 5 |
| 2 (all areas) | 91 | 30 | 62 | 41 | 60 |
| 3 | 31 | 6 | 7 | 12 | 9 |
| 4 | 17 | 8 | 29 | 9 | 3 |
| 5 | 15 | 3 | 11 | 8 | 16 |
| Bike race | – | 6 | 6 | – | – |

Many of them appear in groups as you move forward, so a quiet cave can fill up behind you.

#### Section 1 — [map](#61-section-1)

A gentle run to the right, and the whole of the demo. There is no bike here.

1. From the start (1), go right past blobs and snails to a **silver star** (2). Keep going past a frog and cavemen to the cocktail (3), then the dip with small milk and coffee (4).
2. The TV (5) shows a map. Cross the blob pit to the sundae (6) and five bats.
3. Climb the arch for the **gold star** on top (7). If the silver star at (2) is your only one, this gives you a Transporter helmet. If you make extra silver stars on the way you get a different item.
4. Drop down the shaft beyond. The left wall is made of dissolving blocks (8). Break through and fall to a hidden chamber (9) with a gum machine and a fruit bowl worth 10,000 at each end. The gum floats you back up.
5. Back in the shaft, take the Laser helmet (10). The tall shaft above it (11) holds two fruit bowls, a 20,000-point cake, a sundae and sweets.
6. Laser your way through the corridor of frogs to the exit (12).

*Secret room 1 (about 15 seconds):* tea, magic potion, fruit drink, large milk, silver star, coffee. *Secret room 2 (about 22 seconds):* gold star on the left, cake in the middle, silver star on the right.

#### Section 2 — [map](#62-section-2)

The largest section, with three exits: bottom (3), top middle (4) and top right (5).

**Quick way out, with the bike:** break the blocks under the start (1) and drop to the slope of blobs. Go right, break the two blocks and spin down into the long corridor. Hurry right to the bike (2) before a caveman takes it, then ride left to the bottom exit (3). [Verified — hint file + game data]

**Worth a detour:**

- A 20,000-point cake (6) is sealed in a tunnel. From the hall with the gum machine (7), throw high to break the first blocks, then float up and clear the rest. [Verified — hint file + game data]
- Large milk near the gum machine (8), and more at (19) and (20).
- A Transporter helmet lying in the open (17).

**Secret rooms:** there are three, shaped like a box, a diamond and a flight of stairs. What is inside depends on which part of the section you came from. From the first area, the diamond holds a **silver chalice** (an extra continue) and a balloon, and the box holds large milk, a silver star and a fruit drink. The stairs can hold one of each of nine power-ups. [Verified — game data]

#### Section 3 — [map](#63-section-3)

This is section 1 in the European versions.

1. Go right along the bottom from the start (1), past the cocktail (2), and climb at the right.
2. Head left through the middle caves, past the TV (3), to the dissolving wall (4).
3. Behind it are a gum machine, silver star and small milk (5). Float up the tall chamber to the **gold star** (6).
4. Go right along the top, past the sweets (7), up to the bike (8), and ride left to the exit (9).

*Secret rooms:* the first has large milk, coins and a mask. The second has a gold star, tea, a bat and a sundae, and is where you warp from. The third has the **golden chalice**.

#### Section 4 — [map](#64-section-4)

1. Start top left (1). Work through two looping tunnels full of cavemen and pick up the coffee (2) and cocktail (4).
2. Head right through the blob caves. The magic potion (6) and a small milk (8) are on the way.
3. Drop down the side passage to the room with a gum machine, silver star, large milk and fruit drink (10).
4. Go back left past the snails to the bike, bottom left (13), then ride right through frogs and cavemen to the exit (14).

Four TVs (3, 7, 9, 12) help if you get lost. In the US Amiga version the bike is on the right and you ride left.

*Secret rooms:* one has a Spiky helmet, large milk and a 1,000-point coin. The other has a sundae, a fruit bowl and Bitmap shades.

#### Section 5 — [map](#65-section-5)

There is no bike here.

1. Take the cocktail beside the start (1), break the blocks (2) and go right to the gum machine (3).
2. Float up past the gold star (4), then go left through the dissolving wall (6) to the second gum machine (7), which sits among cavemen.
3. Float up the shaft and go right through more dissolving blocks (8) to a large milk and two silver stars (9).
4. Go down the long shaft and through the last dissolving wall (11) to the exit (12).

*Secret rooms:* one has large milk and a Laser helmet, the other seven sweets.

#### Bike race

Grab a bike at once, because everyone else wants one. Ride right as fast as you can and finish in the top three for the bonus. Snails slow you down. One player's account says you carry on to World 2 even if you lose. [Verified — manual + game data; carrying on after a loss is Reported — A Slice of Shelf]

### World 2 — The Jungle

- **Clouds** bounce, and the largest lets you spin. It also drops one raindrop, which kills an enemy or makes a **magic plant** grow into a ladder of platforms.
- **Boxing gloves:** one hit kills anything and leaves a sweet, and you can't be hurt by touch.
- **Magic potion:** the largest cloud bursts into four small ones after about five seconds.

[Reported — manual]. Layout notes [Reported — ST maps]:

| Section | Start | Exit | Look for |
| --- | --- | --- | --- |
| 1 | Low branches, left | Hollow, far right, upper branches | Bonus branch above the start: silver star, drinks, coins. TV in the middle |
| 2 | Bottom middle | Upper left | Bonus branches, middle left |
| 3 | Bottom left | Top right | Two wasp swarms; TV in the middle |
| 4 | Bottom left | Top left | Mostly a climb; sundaes above the exit |
| 5 | Top | Ground level | A long way down |
| 6 | Upper left | Bottom right | Go right first, then down |
| Event | Left of the gorilla | – | Flat branch. The faster you win, the bigger the bonus |

### World 3 — The Lake

- **Ice cubes** don't bounce and you can't spin off them, but they trap enemies as usual. They also **freeze water** into a floor, which breaks if you jump on it.
- **Diving helmet:** the Kid can't swim. With the helmet on he can dive, so never drop it in the water.
- **Magic potion:** cubes bounce once for each potion and grow.

[Reported — manual]. Layout notes [Reported — ST maps]:

| Section | Start | Exit | Look for |
| --- | --- | --- | --- |
| 1 | Top left | Under water, right-hand pool | Helmet on a ledge near the far right. The first pools hold a cake, a fruit bowl, a sundae, a silver chalice and the way to World 4 |
| 2 | Left | Back on the left, by water | Run right on the surface for the helmet, then swim back |
| 3 | – | Foot of the flooded left shaft | Islands above water. Gum machine and helmet on the floor; two TVs |
| 4 | Top | Foot of the flooded shaft, bottom right | Helmet about halfway down |
| 5 | Beside the helmet | Under frozen water | Flooded tunnel, then a dark cave |
| 6 | Top left | Top right | All under water |
| 7 | Right | Far left | All under water |
| Event | – | Middle | Chests of gold. Each oxygen bottle adds 15 seconds |

### World 4 — The Mountain

- **Snowballs** don't bounce and you can't spin off them. Push a small one and it grows, and you can roll it over enemies.
- **Space hopper:** bounce on enemies to kill them.
- **Magic potion:** you throw twice as many snowballs.

[Reported — manual]. Layout notes [Reported — ST maps]:

| Section | Start | Exit | Space hopper |
| --- | --- | --- | --- |
| 1 | Left | Far right | On a platform most of the way along |
| 2 | Right | Left | About two thirds of the way |
| 3 | Low, middle | Upper right | Ledge at the far left |
| 4 | Middle bridge | Bottom left | Bottom right |
| 5 | Left | Top right | Tower at top left; zigzag climb |
| 6 | Upper left | Bottom left | Bottom right |
| 7 | Bottom left | Bottom right | – |
| 8 | – | Top left | – (a small cave) |

**Final event:** make yourself a Transporter helmet before the Bubble gets you. That means one silver star, then one gold star, from a small number of enemies. Then race past snowmen on hoppers to the last exit. A starting score that is a multiple of 5,000 helps the silver star come early. See also the fruit drink trick in [§9.2](#92-gameplay-exploits-and-bugs). [Reported — manual for the event, hint file for the tactics]

---

## 6. Maps

Every map has a numbered key, enemy positions and the secret rooms. The section 1 map is drawn straight from the DOS demo. For sections 2–5 the enemies, items, starts and exits come from the demo's data, but the cave shapes come from Kroah's Atari ST maps, because the demo doesn't include them. The demo's objects land on open floor in those caves almost without exception, so the two versions match closely.

### 6.1 Section 1

![World 1, section 1: numbered map with start, stars, hidden chamber and exit](maps/MagicPockets/01-world1-cave-overview.svg)

### 6.2 Section 2

![World 1, section 2: numbered map with three exits, the bike and three secret rooms](maps/MagicPockets/03-world1-section2.svg)

### 6.3 Section 3

![World 1, section 3: numbered map with the gold star, bike and exit](maps/MagicPockets/04-world1-section3.svg)

### 6.4 Section 4

![World 1, section 4: numbered map with four TVs, the bike and exit](maps/MagicPockets/05-world1-section4.svg)

### 6.5 Section 5

![World 1, section 5: numbered map with gum machines, dissolving walls and exit](maps/MagicPockets/06-world1-section5.svg)

### 6.6 Secret rooms and the warp to World 2

![Chart of the World 1 secret rooms and the warp to World 2](maps/MagicPockets/02-world1-warp-chains.svg)

### 6.7 Worlds 2–4

No DOS data was available for these. Kroah's site has full maps of the Atari ST version of every section: <http://bringerp.free.fr/RE/MagicPockets/utility.php5>.

---

## 7. Reference

### 7.1 Power-ups

| Item | Effect |
| --- | --- |
| Silver star | Decides what the next gold star gives. You can hold six |
| Gold star | Becomes a special item (see [§4](#4-how-the-game-works)) |
| Small milk | One life back, up to five |
| Large milk | All lives back |
| Cocktail | Your next shot also throws four of the last sweet you picked up. Needs empty hands |
| Pop | A shower of whichever sweet is due next |
| Coffee | Shots repeat faster, for this section |
| Tea | Shots charge faster, for this section. In the DOS demo one cup is already the maximum |
| Magic potion | Improves the pocket power, by world (see [§5](#5-walkthrough)), for this section |
| Fruit drink | Puts a big sweet at the start of the next section: one drink a sundae (5,000), two a fruit bowl (10,000), three a cake (20,000) |

[Verified — manual + game code]. If you are already full of something, picking it up pays 100–900 points instead. [Verified — game code]

### 7.2 Special items

| Item | Effect |
| --- | --- |
| Face mask | Enemies can't hurt you, for about a minute. No gum while wearing it |
| Transporter helmet | Takes you to a secret room |
| Bitmap shades | Enemies on screen turn into coins |
| Bag of nails | Drop it to scatter five nails. Three uses. Nails stay until something hits them |
| Gasoline | Shots become one to four bouncing fireballs, for about a minute |
| Laser helmet | Fires a beam that goes through several enemies, for about a minute |
| Spiky helmet | Anything that touches you dies, for about a minute |
| Gum machine | Blow a bubble and float. You can't shoot and can still be hurt |
| TV | A small map of the area, with enemies and items. Fire to close it |
| Road drill | Nearby enemies turn into power-ups while you stand still |
| Sweet machine | Five sweets. Secret rooms only |
| Cherry drink | A random bonus, 100–800 points |
| Silver chalice | One extra continue |
| Golden chalice | Start every section fully powered up, but the game gets harder |

[Verified — manual + game code; the chalices are from game code + hint file]

### 7.3 Food

Sundae 5,000 · Fruit bowl 10,000 · Cake 20,000 · Large coin 1,000. The ten sweets are in the table in [§4](#4-how-the-game-works). [Verified — game code + hint file]

### 7.4 Milestones

| Score | Reward | Evidence |
| --- | --- | --- |
| Every 5,000 | The next burst gives a power-up | [Verified — manual + game code] |
| Every 100,000 | Full power and all lives back | [Verified — game code + hint file] |
| 1,000,000 | One extra continue | [Verified — game code] |

Points alone never give you an extra life before 100,000.

### 7.5 Who lives where

| World | Enemies |
| --- | --- |
| Cave | Green blobs, snails, cavemen (the manual's "Rocky People"), frogs, bats |
| Jungle | Wasps, chimps, snakes and others |
| Lake | Crabs, birds, fish, jellyfish, oysters that spit pearls |
| Mountain | Snowmen, eagles and others |

World 1 is [Verified — game data]. The rest is [Reported — ST maps]; the manual says each world has five kinds, and those that couldn't be named with confidence are left out.

---

## 8. Tips & strategy

- **Count your kills.** Decide which prize you want, kill that many with small shots, then trap the next one. The picture at the bottom of the screen shows what is due.
- **Don't trap everything.** Trapping the first enemy you see pays 100 points. Nine kills first pays 4,000.
- **Watch for the 5,000 marks.** When a power-up is due, eight kills gives all your lives back, nine a gold star.
- **One silver star for a room, more for a weapon.** Leave silver stars on the ground if you need a Transporter. Collect five or six for a Laser or Spiky helmet.
- **Tea plus coffee** is the best pair, and both run out at the end of the section, so pick them up early.
- **Fall on purpose.** Falling never hurts, and a long fall starts a spin, which kills and protects you.
- **Throw big whirlwinds at dissolving blocks.** They bounce off one size smaller instead of vanishing, so they can hit again.
- **Reach the toy first.** Follow the arrows. If a thief gets to it before you, kill it or spin into it.
- **Don't linger at the exit** unless you want the Bubble. If you do, 5,000 points is a whole power-up's worth.
- **Look around the start of a section** if you had a fruit drink in the last one: a big sweet is waiting there.
- **The continue screen gives real advice.** Its "REMEMBER" line is picked by how you played. If it says silver stars make mega power-ups, you have been wasting them. [Verified — game code]

---

## 9. Cheats & exploits (no trainer needed)

### 9.1 Built-in cheat codes, debug modes and launch switches

**In short:** the DOS demo has no cheat code. The full DOS version has level codes. DOS also has a hidden graphics mode.

| Item | How | Applies to | Evidence |
| --- | --- | --- | --- |
| **Level codes** | Press `F2` and type the four digits from the table below | Full DOS and US Amiga versions. **Not** the DOS demo, nor the European Amiga and ST versions | [Verified — Cyberly's PC cheat page + hint file] |
| **Hidden fast CGA mode** | Change the first letter of the second line of `POCKETS.INI` to `0` (zero). The game shows a message calling it an "undocumented CGA mode" for very slow machines, then runs with flickering sprites but faster | DOS | [Verified — game code; message seen in the DOS demo] |
| **Other graphics modes** | Same line, first letter: `C` VGA, `M` VGA in greys, `E` EGA, `i` EGA with another palette, `T` Tandy, `4` ordinary CGA | DOS | [Verified — game code] |
| **Typed or command-line cheats** | None. The game reads a command-line letter but nothing uses it, and no key sequence is checked | DOS demo | [Verified — game code] |

**Level codes**

| Section | Cave | Jungle | Lake | Mountain |
| --- | --- | --- | --- | --- |
| 1 | `1053` | `6245` † | `3505` | `8498` |
| 2 | `3425` | `5284` | `0692` | `4370` |
| 3 | `8282` | `4757` | `1786` | `3541` |
| 4 | `4476` | `2818` | `9877` | `2823` |
| 5 | `7766` | `1960` | `7962` | `1286` |
| 6 | – | `6331` | `4125` | `6067` |
| 7 | – | – | `2219` | `5139` |
| 8 | – | – | – | `4400` |
| Final event | `1467` † | `8712` † | `3123` † | `2456` † |

† Only the hint file gives these, so they are [Reported]. Both sources agree on all the others. None could be tried here, because the demo has no code screen (only a leftover "ENTER CODE" text).

Two warnings, both [Reported]:

- A code starts you with **no points**. The last event can hardly be won that way; use `4400` and play into it.
- Don't type a **wrong** code in an underwater Lake section: the diving helmet vanishes and you drown.

**Amiga and Atari ST**

| Item | Works on DOS? | Evidence |
| --- | --- | --- |
| Hold fire as you lose your last life, and the next game is said to start with your old score | **No.** The DOS program clears the score | [Reported — Aminet cheat list and hint file, for the Amiga]; the DOS result is [Verified — game code] |
| Level codes on the European Amiga and ST | – | There are none. The codes above are for the US Amiga version |
| Codes `0011`, `0012`… and the `T`, `S`, `F` and `HELP` keys | **No.** They belong to the modern WHDLoad installer for the Amiga, not to the game | [Verified — WHDLoad notes; absent from the DOS program] |

No other codes for the Amiga, ST or Archimedes were found.

### 9.2 Gameplay exploits and bugs

"Demo" means it can be done in section 1 of the DOS demo.

| Trick | Details | Where | Evidence |
| --- | --- | --- | --- |
| **Pick your prize** | Kill exactly the number in the [§4](#4-how-the-game-works) table, then burst a trapped enemy. When a power-up is due, eight kills refills your lives and nine gives a gold star | All, demo | [Verified — game code + hint file] |
| **Hoard silver stars** | Six silver stars and a gold star give the Spiky helmet; five give the Laser helmet | All, demo | [Verified — game code + manual] |
| **Bubble hunting** | Wait for the Bubble and shoot it: 5,000 points, which is enough to make the next prize a power-up. Fireballs or nails are safest | All, demo | [Verified — game code + hint file] |
| **100,000-point refill** | Hold back an easy bonus until you are low on lives, then cross a 100,000 mark for full power and all lives | All | [Verified — game code + hint file] |
| **Every 100th throw** | Drops a free sweet, and a better one each time. It counts throws, not hits, so tapping fire in a safe place earns it | All, demo | [Verified — game code] |
| **World 1 warp, section 1** | One silver star, then the gold star on the arch, gives a Transporter. In secret room 1 take the silver star. Back in the section, earn a gold star from a trapped enemy for a second Transporter. In room 2 take the **silver star on the right first**, then the gold star on the left. Use that helmet in the room to reach World 2, with a 200,000 bonus | Full DOS and US. In the demo the rooms work, but the warp ends the demo | [Verified — game code and data + hint file] |
| **World 1 warp, section 3** | The same, but bring one silver star into room 2, or trap the bat there to get one | Full DOS and US; section 1 on European versions | [Verified — game data + hint file] |
| **Golden chalice** | In section 3 use a third Transporter in the section itself, **not** inside room 2. Every section then starts fully powered up, but gets harder | As above | [Verified — game code and data + hint file] |
| **Extra continue, Cave** | The silver chalice in section 2's diamond room, reached from the first area | Full DOS | [Verified — game code and data] |
| **World 2 warp** | In section 1, get a second Transporter but don't use it yet. Kill enemies until a gold star is due, then use it without killing any more. In the room take the silver star, trap the snake for the gold star, and transport | Full versions | [Verified — hint file + ST maps] |
| **World 3 warp and extra continue** | In section 1, take the diving helmet back to the **first pools**. Under the start is an air pocket with a silver chalice and a Transporter helmet | Full versions | [Verified — hint file + ST maps] |
| **Two continues and a loop** | In World 4 section 8, one Transporter leads to a room with two silver chalices and another helmet. That one sends you back to World 1 on a harder setting, so the game can be played round again | Full versions | [Verified — game code + hint file + ST maps] |
| **Skip to the exit** | Once you have visited every secret room in a section, the next Transporter takes you to the exit | All | [Verified — manual + hint file] |
| **Four balloons** | Keep a balloon from a secret room. Throw it, then use a cocktail before picking up any sweet, and you get four balloons | Full versions | [Verified — game code + hint file]. That they turn into 5,000 points each is [Reported] |
| **Overfull power-ups** | Keep collecting power-ups you are full of; each pays 100–900 points | All, demo | [Verified — game code] |
| **Helpless gorilla** | Lead it to the far edge of the screen, the left if you can. It is said to be unable to hit you there. Another player just traded blows, hitting while briefly safe after each hit, and won in about nine | World 2 event | [Reported — hint file; A Slice of Shelf] |
| **Fruit drink before the finale** | Drink one in World 4 section 8. The final event then starts with a 5,000-point sundae, so the silver star comes early | World 4 | [Reported — hint file]; the sundae rule itself is [Verified — game code] |
| **Sundae again** | If the finale goes wrong, pick up the fruit drink there, lose your last life and continue: the sundae is said to be back | World 4 | [Reported — hint file]. Not checked on DOS |
| **Masked cloud jump** | With a face mask on you can jump off a cloud without spinning, which reaches a bonus branch in World 2 section 2 | US and PC | [Reported — hint file] |
| **Bug: stuck in the stairs** | In World 1 section 2 a spin through broken blocks can put you in the stairs room without a Transporter. You can't get out and must quit. **Avoid it** | US and PC | [Reported — hint file] |

### 9.3 Save and file tricks

- **There are no save games**, on any version covered here. In the full DOS version, write down level codes instead. [Verified — game code + hint file]
- **`POCKETS.INI` is plain text.** The first letter of line 1 picks the sound: `A` AdLib, `R` Roland, `S` Sound Blaster, `B` beeper, `T` Tandy. Line 2 is graphics (above). A third line starting with a capital `J` selects the joystick. Keep a copy of the working file before changing it, or run `SETUP.EXE` to make a new one. [Verified — game code]
- **Emulator save states** are a way to practise one spot. DOSBox-X has them; plain DOSBox does not.

For live memory editing, see the [Magic Pockets trainer](../MagicPocketsTrainer/README.md).

---

## 10. Sources

**Game files read:** the DOS playable demo (`POCKETS.EXE`, 49,150 bytes, unpacked; `POCKETS.INI`; `FILE_ID.DIZ`; `FILE.TXT`; the level and object files in `DATA`).

**Web pages opened:**

- WHDLoad, *Magic Pockets*, and its installer archive, which holds the typed manual, the hint file by dELTA tX and JOTD, and the version notes: <https://www.whdload.de/games/MagicPockets.html>
- Kroah's Game Reverse Engineering Page, *Magic Pockets* level viewer and Atari ST maps: <http://bringerp.free.fr/RE/MagicPockets/utility.php5>
- Cyberly, *Magic Pockets Cheats & Codes for PC*: <https://www.cyberly.org/game-cheats/pc/magic-pockets.html>
- Aminet, `acheats` (1994 Amiga cheat list): <https://aminet.net/package/game/hint/acheats>
- DOSGames.com, *Magic Pockets* (demo listing): <https://www.dosgames.com/game/magic-pockets/>
- Wikipedia, *Magic Pockets*: <https://en.wikipedia.org/wiki/Magic_Pockets>
- A Slice of Shelf, *Magic Pockets* (a 2025 account of finishing the Amiga version): <https://asliceofshelf.blogspot.com/2025/07/magic-pockets.html>
- Atarimania, *Magic Pockets* (Atari ST entry): <https://www.atarimania.com/game-atari-st-magic-pockets_9890.html>

**Not established:** how the full DOS version's levels differ from the demo's data; the layouts of Worlds 2–4 on DOS; whether the level codes work in a full DOS copy as listed; the hit points of each enemy.

**Corrections to the earlier version of this guide:**

- It called the DOS copy a "1-disk shareware/budget build". It is the playable demo.
- It said 50 points give a star and 10,000 an extra life. Kills decide the prizes, 5,000 points brings a power-up, and lives come back at 100,000.
- Several items were misnamed. There is no Smart Bomb, Super Cape, Teleport Token, Toy Box or Warp Pad. The items it gave those names are the ones in section 7.
- World 3 is The Lake, not "The River", and its power is ice cubes. The World 2 toy is the boxing gloves; the diving helmet belongs to World 3.
- No helmet makes you faster, and `Esc` is not a key in this game.
- The "secret rooms" it listed by map position were mostly the areas of section 2, and the "golden chalices" at stage ends were the exit doors.
- The Amiga "SDD" cheat was removed. No source for it could be found, and it is not in the DOS program.
- The old map and the text grid were wrong or unreadable. Six new maps replace them.
