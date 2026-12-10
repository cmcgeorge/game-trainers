# James Clavell's Shōgun (Virgin Games) — Clue Book & Strategy Guide

*Concept by Simon Birrell; Commodore 64 design and code by Steve Lee, graphics by Ian Mathias (credited as "Gang of Five") / Virgin Games, 1986; IBM PC conversion by Synergistic Software, sold by Mastertronic (MobyGames dates the DOS release 1988) · Covers: the IBM PC DOS version (`START.EXE` front end with `SHOGUNI.EXE` CGA and `SHOGUNT.EXE` Tandy builds) under DOSBox / DOSBox-X. This is the real-time arcade-adventure, **not** Infocom's 1989 text adventure of the same name.*

> **Spoiler levels.** Sections 1–4 are spoiler-light. Section 5 explains exactly how the endgame is won.

## Contents

1. [The game at a glance](#1-the-game-at-a-glance)
2. [Getting started](#2-getting-started)
3. [Controls](#3-controls)
4. [How the game works](#4-how-the-game-works)
5. [Walkthrough: how to become Shōgun](#5-walkthrough-how-to-become-shōgun)
6. [Maps](#6-maps)
7. [Reference](#7-reference)
8. [Tips & strategy](#8-tips--strategy)
9. [Cheats & exploits (no trainer needed)](#9-cheats--exploits-no-trainer-needed)
10. [Sources](#10-sources)

**How much of this is certain.** No manual or walkthrough for the **PC** version could be found. Most of what follows comes from this repository's reverse engineering of the Tandy build: the game's complete text table was decoded, and the game logic was read from a Ghidra decompilation **without running the game**. A few points were later confirmed against the running game while building the trainer (noted as *live*). The second pass found the original **Virgin instruction booklet for the Commodore 64 and Amstrad CPC versions** (scanned on archive.org), which describes the same design, the same cast and the same named places. Facts from it are marked *(manual — C64/CPC)*; the PC conversion may differ in details, and where the booklet and the PC code disagree, both are given. Other marks: *(code)* = read from the PC program, *(live)* = seen in the running PC game. Treat exact numbers as the program's, not as play-tested advice.

---

## 1. The game at a glance

You play in feudal Japan, as the Englishman **Blackthorne** by default (the original versions let you pick any of the cast, §2), among about forty named characters from Clavell's novel — **Mariko, Toranaga, Ishido, Omi, Yoshinaka** and the rest — who all live their own lives in real time: taking things, eating, fighting, befriending one another and gathering their own followings *(code: the event ticker's verbs)*.

- **Goal:** become **Shōgun**. The game's own briefing: *"To become Shogun you must … take the Buddha, Scroll & Mirror to …"* — build a large personal following, then bring the three sacred relics to the palace you are sent to *(code; text table)*. The booklet puts it the same way: gather **20 followers**, then you receive orders for your final task — "from the Buddha" in the C64 text, at "the Shogun's Palace … from the Emperor" in the Amstrad text *(manual — C64/CPC)*.
- **Victory message:** *"WELL DONE! SHOGUN — ALL JAPAN HONORS YOU."*
- **Defeat:** the time limit (*"DON'T TAKE TOO LONG!"* … *"YOU HAVE FAILED! YOU MUST DIE! YOUR DEATH IS SLOW AND PAINFUL."*) or death in combat (*"YOU DIE HIDEOUSLY."*). You can also lose the race: **another character can become Shōgun first** (the ticker reports *"… HAS BECOME SHOGUN."*). The C64 booklet says you are then offered the chance to become the new Shōgun's follower — accept and the game ends; refuse and the whole land turns against you for a while, though people "forgive and forget" and you can fight back. The Amstrad booklet says simply that the game ends *(manual — C64/CPC; code: the ticker verb)*.
- **Kind of game:** real-time arcade adventure with simulation underneath: every character is an autonomous agent with a personality.
- **Versions:** Virgin released it on the Commodore 64 and Amstrad CPC in 1986; the DOS conversion followed (MobyGames: Mastertronic, 1988). All share the cast of about forty characters and the same named places *(manual; archive.org's MobyGames metadata)*.

### Running it today

Run the front end (`START`, or the batch file that calls it). It detects the machine and asks *"Are you using joystick or keyboard? (Press the J or K key)"*, may ask you to pick colours with `Space` and confirm with `Enter`, saves the choice in `SETUP.BIN`, and starts the CGA (`SHOGUNI`) or Tandy 16-colour (`SHOGUNT`) build *(code)*. The two builds play identically; only graphics differ. The trainer in this repo was used under **DOSBox-X**. No copy-protection routine was found in the code.

---

## 2. Getting started

1. At *"GAME OR DEMO"* choose the game (the demo plays itself) *(code: text table)*. On the C64 the demo lets you pick a character and watch him play automatically; the booklet suggests Lord Ishido *(manual — C64)*.
2. You start alone. Look around your screen; walk off its edges to reach the neighbouring screens.
3. Spend the first minutes **examining** people (§4.2) and learning where the palaces, the Pawnbroker and any relics are.
4. Start recruiting the easy people — gullible, placid, weak fighters — with gifts (§4.3).

**Who you play.** The booklet says you **choose your character** before the game starts, moving left and right through the cast and pressing FIRE: Blackthorne or any of "the 40 or so characters" on the C64 (the Amstrad version offers Blackthorne and 32 others, excluding priests and bandits). Each starts on a different screen, and your station sets the difficulty: a warlord begins with followers and money, a samurai with fighting skill but no followers, and a peasant or servant from nothing — the hardest route, though the Amstrad text says it also scores highest *(manual — C64/CPC)*. On the PC, every session this repository's trainer was used in had the player in Blackthorne's slot, and the PC text table has the same *GAME OR DEMO* prompt as the C64; whether the PC front end offers the character choice was not confirmed. Personality values are rolled at the start, and the player's health starts at a random value between about 127 and 254 *(code)*.

---

## 3. Controls

*(code — the keyboard and joystick routines)*

| Input | Action |
| --- | --- |
| Arrow keys / keypad (8 directions) | Move; in menus, move the highlight |
| `Space` or `Enter` | **FIRE** — confirm, select a person or option |
| `F1` | Quit |
| `Ctrl`+`S` | Sound on/off |
| Joystick | Move with the stick; button = FIRE. You are asked to centre it at start-up |

To deal with someone, press FIRE and choose them: *"USE JOYSTICK TO CHOOSE PERSON"* (keyboard players use the direction keys). Up to **seven** people near you can be cycled through; if nobody is there you get *"THERE IS NOBODY HERE!"* *(code)*.

**The action icons (C64 and Amstrad booklet).** The original versions put every action on a row of icons; the PC text table carries the same actions and prompts (*SAVE OR LOAD*, *DO YOU WANT TO YIELD?*, *CHOOSE POCKET*), so expect the same set on the PC even though its layout was not checked *(manual — C64/CPC; code)*:

| Icon (C64 order) | What it does |
| --- | --- |
| **Take** | Pick up an object, food or money you walk over. Food and money are used at once (strength and yen) and never take a pocket |
| **Drop** | Drop an object from a pocket |
| **Give** | Give an object or an amount of money to a chosen person |
| **Examine** | Question a person on screen about themselves; repeated questioning can annoy people |
| **Order** | Give a person up to two orders, chosen from a list; *END* if you want only one |
| **Pause** | Pause the game; the C64 shows the whole cast while paused |
| **Befriend** | Show friendship to a chosen person |
| **Attack** | Fight a chosen person; stay as close to your opponent as you can |
| **Yield** | Surrender during a fight (you lose your possessions) |
| **Save/Load** | Save or restore the game (to tape on the C64 and Amstrad; the PC uses named slots, §9.3) |

---

## 4. How the game works

### 4.1 People and their personalities *(code)*

Every character has six traits, rolled at the start. **Examining** someone describes them — *"HE LOOKS … AND …"*, *"SHE SEEMS … BUT …"*:

| Trait | Low ↔ High | What it matters for |
| --- | --- | --- |
| Temper | **HOSTILE** ↔ **PLACID** | How aggressive they are |
| Fighting | **A WEAK FIGHTER** ↔ **A GOOD FIGHTER** | Combat strength |
| Ambition | **UNAMBITIOUS** ↔ **GREEDY** | Whether they seek a powerful master on their own |
| Wealth | **POOR** / **WEALTHY** / **VERY RICH** | How much cash they carry |
| Resolve | **GULLIBLE** ↔ **RESOLUTE** | **Resistance to being recruited** |
| Wits | **A BIT DIM** ↔ **CUNNING** | Theft and deception |

The ideal early recruit is **gullible, placid and a weak fighter**.

Traits are not fixed. The booklet says success in combat raises a person's fighting skill and owning a valuable object raises their ambition, so someone who looks gullible and dim at the start may not stay that way. Rank changes too: a peasant who becomes skilled can be promoted to samurai, and a noble who loses all his followers can drop to peasant. Characters also differ from game to game *(manual — C64/CPC)*.

**The classes, as the booklet describes them** *(manual — C64 text, which it calls "an approximate guide"; the Amstrad text is harsher, telling you to avoid bandits altogether and saying priests have no time for your orders)*:

| Class | Typical behaviour |
| --- | --- |
| Nobles | Very ambitious; rarely become your followers and are quick to gather their own. Even friendly ones won't reliably carry out orders |
| Samurai | Excellent fighters, mostly unambitious and very loyal. Hard to win over, but they stay loyal and obey faithfully |
| Peasants and servants | Poor fighters who yield easily; easily won with gifts and bribes; easily distracted from orders |
| Bandits | Can fight well and are aggressive. They will take orders, but any mischief they do on your behalf rebounds on you |
| Priests | Often clever and can fight; a few can be persuaded into service. Zen Master Ikematsu is the exception and cares nothing for worldly affairs |

### 4.2 The three ways to gain followers *(code)*

1. **Gifts, then persuasion.** Give an item or cash from your own pockets (*CHOOSE POCKET → POCKET OR CASH → HOW MUCH? … YEN*, at most **15 yen per gift**). The reply tells you how it went: *"THANK YOU," SHE CHIRPS* / *HE BEAMS* = accepted gladly; *SHE TAKES / HE SNATCHES YOUR GIFT* = grudging; *"I'M NOT INTERESTED!"* / *"LEAVE ME ALONE!"* = refused. **A gladly accepted gift raises that person's friendliness toward you**, which then counts in your favour when you try to befriend them.
2. **Befriend.** Success depends on your persuasiveness and their friendliness against their **resolve**, plus luck. A leaderless person says *"I HAVE NO MASTER!"*; success gets *"I FOLLOW YOU, GREAT ONE."* Gullible people are easy; resolute people need gifts first.
3. **Defeat them.** Fighting and befriending run through the **same** routine. If you win by a **small margin, the loser yields and joins you**; win by a **large margin and they die** — leaving a gravestone (*"THIS IS THE GRAVE OF …"*) and their belongings on the ground.

Gullible, greedy people also **drift into a following on their own** if a strong master is nearby *(code)*. When your following is big you are told *"YOU HAVE A LARGE FOLLOWING."*; when the world is full, *"SORRY TOO CROWDED!"*.

What the booklet adds *(manual — C64/CPC)*:

- **Befriend from close up.** The nearer you are to the person on screen, the better your chance. If your friendship is not returned they may walk off — or attack you. The Amstrad text adds that befriending costs a little strength (less than fighting), so a tired, hungry character can't do it.
- **Bribes work.** "Some people will do anything for a few yen and a new shield."
- **Capturing a leader brings his people.** Someone who surrenders to you may give you their loyalty (though they won't feel very friendly). If they were of high standing, **their followers switch to you as well**, and your followers can make such captures for you.
- **Yielding costs everything.** Those who yield lose their possessions; when your follower's opponent yields, that follower's respect for you rises, and the reverse is also true.
- **Your follower count is recalculated at intervals**, falling when followers are lured away or killed and rising when others become loyal.

### 4.3 Ordering your followers *(code)*

Choose one of your followers to give an order. First menu: **TAKE · GUARD · ATTACK · BEFRIEND · PROTECT · END**. TAKE opens a second menu: **FOOD · WEAPONS · CASH · VALUABLES · THIS AREA**. Each follower can hold **two queued orders** (*1ST ORDER*, *2ND ORDER*) and answers *"I OBEY."*

The C64 booklet says the first order has priority (the Amstrad text says the last one given does), and it offers a tip: **make the second order "befriend" you, so the follower comes back to you when the first job is done**. Cleverer people pick up a weapon before attacking without being told; duller ones need to be ordered to. People may also ignore you because they are busy with someone else's order, or because they dislike you or the task *(manual — C64/CPC)*.

| Order | Use |
| --- | --- |
| TAKE FOOD / WEAPONS / CASH / VALUABLES | Fetch goods — this, not pickpocketing, is how you strip others of their possessions |
| GUARD (THIS AREA) | Hold a place — a palace, a relic, a crossing |
| ATTACK | Send soldiers at a rival or a dangerous person |
| BEFRIEND | Have a follower recruit for you |
| PROTECT | Bodyguard duty |

### 4.4 Health, food and money *(code)*

- **Health** only falls in **combat** — there is no hunger clock. It shows as an eight-segment bar.
- **Fish** and **cherries** restore **16 health points** each (to a maximum of 255). **Saki** tops up a second value rather than health.
- **Money** is **yen**, carried as a single amount (0–255).
- The **Pawnbroker** buys valuables; prices are **not fixed** — each valuation includes a random element, so an item's worth varies from visit to visit.
- **Inventory is four pockets.** A fifth item is refused: *"DON'T OVERBURDEN YOURSELF!"*

### 4.5 Combat *(code)*

A fight is a score-against-threshold roll each time someone attacks: the attacker's fighting value, terrain, line of sight and a random amount. Standing next to an enemy also drains health continuously (about half the attacker's fighting value plus 0–3 per tick). If **you** are beaten you are asked *"DO YOU WANT TO YIELD? YES NO"* — yielding saves your life but makes you **someone else's follower**, which ends your bid for power.

### 4.6 The clock *(code)*

The game has a fail timer that counts down in **real time** (it is driven by the DOS time-of-day clock, not by game frames). When it reaches zero you lose. The message *"DON'T TAKE TOO LONG!"* appears when the endgame contest opens (§5); the code reviewed did not make clear whether the countdown is running from the start of the game or only from that moment, so treat time as short throughout. The C64/Amstrad booklet does not mention a time limit at all, so it cannot settle the question either.

---

## 5. Walkthrough: how to become Shōgun

### 5.1 The endgame rules *(code; the last step confirmed live)*

1. The victory check runs **whenever you pick up an object**.
2. It first counts your following. Once your personal following is **20 or more** (the game tests "more than 19"), the **become-Shōgun contest opens**: one of four palaces is chosen as the contest location, you are moved there, and you are told *"DON'T TAKE TOO LONG!"*.
3. At the contest palace, the check counts the **sacred relics lying at that location** — the **Buddha, Scroll and Mirror**. When all three are there and you pick up an object, you win: *"WELL DONE! SHOGUN"*, *"ALL JAPAN HONORS YOU."*, and the news ticker reports that you *"HAS BECOME SHOGUN."* *(confirmed in play using the trainer: with the contest open and the three relics placed at the palace, picking up an object there produced the victory message)*.

Two consequences matter:

- **Recruit first, relics second.** Without 20 followers the contest never opens.
- **The relics must be at the palace, not just in your pockets.** The check reads the objects at the palace location, not your inventory. How the game expects them to get there — setting them down yourself, or followers carrying and leaving them — was not traced; if carrying them in doesn't work, have them set down at the palace (for example by followers you order to guard the area, or by **Drop**ping them there yourself — the booklet lists a Drop action) before you pick something up. The booklet says only that at 20 followers you are given "orders … for your final task" (from the Buddha on the C64, from the Emperor at the Shogun's Palace on the Amstrad), so it does not settle this either.

### 5.2 A plan that works with the game's rules

1. **Scout (first minutes).** Walk the nearby screens, examine people, note where the palaces, the Pawnbroker (§6) and any relics are.
2. **Raise cash.** Gather cash and valuables; sell valuables at the Pawnbroker when the offer is good (prices vary).
3. **Snowball.** Gift then befriend the **gullible, placid, weak** people. As followers come in, order some to **BEFRIEND** others and some to **TAKE CASH/VALUABLES** so the army funds itself.
4. **Handle the dangerous people deliberately.** For a strong fighter you want, soften him with gifts or beat him **just enough** to make him yield — send your own soldiers (**ATTACK**) so that you are never the one asked to yield.
5. **Secure the relics.** Locate the Buddha, Scroll and Mirror; have trusted followers **TAKE VALUABLES** or collect them yourself. Don't carry them into fights — if you die you drop everything.
6. **Open the contest.** With 20+ followers, pick up any object to trigger it. You are moved to the contest palace.
7. **Finish fast.** Get the three relics to that palace, set down there, then pick up an object. Keep bodyguards on **PROTECT** and someone on **GUARD THIS AREA**.

### 5.3 Why you shouldn't kill everyone

Every kill is a lost recruit and leaves a grave and scattered goods, and the cast of forty is set up once at the start. With too few people left, you can never reach 20 followers and the contest never opens *(code)*. The booklet adds a twist: being Buddhists, the dead are **reincarnated**, but the bad karma of killing and stealing makes them come back lower in the social order *(manual — C64/CPC)*. The PC code reviewed for this repository showed no respawning, so whether the PC version reincarnates anyone is unconfirmed — either way, a corpse is not a follower.

The booklet also notes a last resort if your position is hopeless: order a follower to kill you (the "honourable way out") — which simply ends that game *(manual — C64/CPC)*.

### 5.4 If someone else gets there first

Rivals build followings too, and any of them can become Shōgun. On the C64, when that happens you are asked whether to become the new Shōgun's follower: **yes** ends the game; **no** makes everyone your enemy for a while, but people forgive and you can rebuild. The Amstrad booklet says the game simply ends *(manual — C64/CPC)*. What the PC version does at that point was not traced in the code. Either way, keep an eye on the news ticker for leaders who are gathering large followings, and send your soldiers against them early.

---

## 6. Maps

### 6.1 Regions *(code — the text table)*

The world has about **128 screens** grouped into **35 named regions**: Heavens Above, Seventh Heaven, The Temple of the Buddha, The Gate of Heaven, Near the Temple, The Smallest Pagoda, The Valley of Whispers, In the Valley, In the Shoguns Palace, The Shoguns Palace, The Night Buddhas Shrine, The Plateau of the Moon, The Door to the Night, The Mountains of Tears, Passage of the Wind, The Dragons Mouth, The Blue Caves, Near to Enlightenment, Zen Masters Palace, Tunnel of Love, The Gate of Dawn, **The Pawnbroker**, Near the River, The Murky River, The Bridge of Dreams, Near the Bridge, The West Palace, The Dark Forest, The Old Palace, The East Palace, On the Shore, Near the Shore, The Gardens of Life, The Rocky Path, The Old Mine.

### 6.2 Overview grid — schematic, not verified against the game

The end of the game's text file carries a small grid of region numbers with exactly **128 non-empty cells** — one per screen. How it should be laid out is **not established**. The earlier repo guide drew it 17 cells wide; laid out that way, regions such as the West Palace and the Shogun's Palace are broken into scattered pieces. Laid out **32 cells wide** (with one empty cell assumed at the start), every region forms a compact block, which strongly suggests 32 is the true width. That layout is shown below. **North/south orientation and walking directions are unconfirmed** (only "walking west lowers the screen number by one" was observed in play).

```
 .  5  2  .  .  .  .  .  .  .  .  .  .  .  .  .  .  . 27 27 27  .  .  .  .  .  .  .  .  .  .  .
 5  3  5  .  .  .  .  .  .  .  .  .  . 14 16 14  .  . 27 27 27  . 24  .  .  .  . 30 30 30  .  .
 .  .  5  . 10 10 10 10  .  .  .  . 14 15 15 15 14  . 27 27 27 33 24  .  .  .  . 30 30 30  .  .
 .  .  4 10 10  9  9 10 10  .  .  . 14  .  .  . 14 14  . 27 27 33 24  .  .  .  . 30 30 34  .  .
 .  .  8 10  9  9  9  9 10  .  . 14 14  .  .  .  . 14 14  . 27 33 24 28 28 28 28 28 34 34  .  .
 .  .  8  8  .  .  9  . 10  . 12 13  .  .  . 19  .  . 21 26 26 25 25 26 26 29 29 34 34 34 32  .
 .  .  8  8  .  .  9  . 12 12 12 17 17 17 17 18 17 17 17 22 26 23  .  .  . 29 29 35 35 32 32 32
 .  .  6  7  .  . 11  .  .  .  .  .  .  . 20  .  .  .  .  .  . 23  .  .  . 29 29 35  .  . 31 31
```

| # | Region | # | Region | # | Region |
| --- | --- | --- | --- | --- | --- |
| 2 | Seventh Heaven | 14 | Mountains of Tears | 26 | Near the Bridge |
| 3 | Temple of the Buddha | 15 | Passage of the Wind | 27 | **West Palace** |
| 4 | Gate of Heaven | 16 | Dragons Mouth | 28 | Dark Forest |
| 5 | Near the Temple | 17 | Blue Caves | 29 | **Old Palace** |
| 6 | Smallest Pagoda | 18 | Near to Enlightenment | 30 | **East Palace** |
| 7 | Valley of Whispers | 19 | **Zen Masters Palace** | 31 | On the Shore |
| 8 | In the Valley | 20 | Tunnel of Love | 32 | Near the Shore |
| 9 | **In the Shoguns Palace** | 21 | Gate of Dawn | 33 | Gardens of Life |
| 10 | **The Shoguns Palace** | 22 | **The Pawnbroker** | 34 | Rocky Path |
| 11 | Night Buddhas Shrine | 23 | Near the River | 35 | Old Mine |
| 12 | Plateau of the Moon | 24 | Murky River | | |
| 13 | Door to the Night | 25 | Bridge of Dreams | | |

The contest palace is chosen from a table of **four** locations *(code)*; which four of the palace regions they are was not decoded.

**Cross-check against the original booklet's map.** The C64/Amstrad booklet has a pictorial "general map" of the landmarks (no grid, no compass) *(manual — C64/CPC)*. Read with the top row of the grid above as the top of that picture, **13 of its 14 labelled landmarks sit where the 32-wide grid puts them**:

| Booklet map position | Landmark | Grid position (row, columns) |
| --- | --- | --- |
| Top left | Temple of the Buddha | row 2, column 2 |
| Left, below the temple | Gate of Heaven | row 4, column 3 |
| Left of centre | Shogun's Palace | rows 3–6, columns 4–9 |
| Bottom left | Smallest Pagoda | row 8, column 3 |
| Lower centre-left | Plateau of the Moon; Door to the Night | rows 6–7, columns 9–12 |
| Centre | Mountain of Tears | rows 2–5, columns 12–19 |
| Bottom centre, under the mountain | Tunnel of Love | row 8, column 15 |
| Top, right of centre | West Palace | rows 1–5, columns 19–21 |
| Lower right of centre | Gate of Dawn; Bridge of Dreams | row 6, columns 19 and 22–23 |
| Top right | East Palace | rows 2–4, columns 28–30 |
| Bottom right | Old Palace | rows 6–8, columns 26–27 |
| Far bottom right | "Beach" | On the Shore / Near the Shore, rows 6–8, columns 30–32 |
| *Right of the mountain, under the West Palace* | *Passage of the Wind* | *row 3, columns 14–16 — inside the mountain block, the one mismatch* |

(Rows and columns counted from 1, top-left.) That agreement is strong support for the 32-wide reading and for treating the top of the grid as the top (north) of the world, with west to the left — which also fits the one in-play observation above. It is still a cross-check against the original versions' booklet, not a test on the PC, so the grid stays labelled schematic.

---

## 7. Reference

### 7.1 Objects *(code — in the game's object order)*

| Object | Kind | Use |
| --- | --- | --- |
| Fish, Cherries | Food | +16 health |
| Saki | Drink | Tops up a second value (not health) |
| Shield, Helmet, Sword | Combat gear | Arm yourself or your followers |
| Cash (two kinds) | Money | Yen |
| Diamond, Prayer Wheel, Gold Mask, Book, Rose | Valuables | Sell to the Pawnbroker, or give as gifts |
| **Buddha, Scroll, Mirror** | **Sacred relics** | **The victory items** |

### 7.2 Character classes *(code)*

Men: Captain, Servant, Lord, Peasant, Bandit, Priest, Zen Master, Samurai. Women: Servant, Lady, Peasant, Bandit, Priestess. Each class rolls its traits from its own template. How each class tends to behave is in §4.1 *(manual — C64/CPC)*.

### 7.3 Named characters *(code)*

Blackthorne (the player in every PC session checked), Mariko, Toranaga, Ishido, Yotaka, Kiku, Rako, Autumn Moon, Jade, Moonlight, Willow, Persimmon, Pine, Koku, Stone, Night Rain, Camellia, Asa, Yoko, Novi, Kogai, Yamaha, Suzuki, Danshichi, Blood, Muraji, Ikematsu, Sky Dragon, Naga, Lion, Hawk, Tiger, Peregrine, Omi, Yoshinaka, Katana, Wakizashi, Tachi, Kozuka, Hachiman.

### 7.4 Message glossary *(code)*

| Message | Meaning |
| --- | --- |
| *I HAVE NO MASTER!* | Leaderless — recruitable |
| *I FOLLOW YOU, GREAT ONE.* | Recruited |
| *I OBEY.* | Order accepted |
| *YOU HAVE A LARGE FOLLOWING.* | You are near the size that opens the contest |
| *SORRY TOO CROWDED!* | Party/world limit reached |
| *DON'T OVERBURDEN YOURSELF!* | Your four pockets are full |
| *DO YOU WANT TO YIELD?* | You have lost a fight |
| *THE BUDDHA SAYS …* | A Buddha message |

---

## 8. Tips & strategy

1. **Read people before acting.** Examine first; recruit the gullible and placid, leave the resolute good fighters until you are strong.
2. **Gift, then befriend.** It is cheaper and safer than fighting, and every glad acceptance makes the next attempt easier.
3. **Fight to recruit, not to kill.** A narrow win conscripts; a crushing win kills.
4. **Let followers do the dangerous work** — ATTACK, TAKE, GUARD — and keep PROTECT bodyguards on you.
5. **Keep food on hand** before any fight; heal by retreating and eating, not by trading blows.
6. **Four pockets only.** Carry food, cash, a gift and the relics; let followers carry the rest.
7. **Don't dawdle.** The clock is real time.
8. **Bring your followers home.** Queue "befriend me" as a follower's second order so he returns after the first job *(manual — C64)*.
9. **Capture leaders, not just men.** A high-ranking captive brings his whole following over to you *(manual — C64/CPC)*.
10. **Watch the ticker for rival leaders** — if one becomes Shōgun first, your game is effectively over (§5.4).

**Common mistakes:** killing potential recruits; yielding (it ends your campaign); carrying relics into risky fights; arriving at the contest palace without having planned how to get the relics set down there.

---

## 9. Cheats & exploits (no trainer needed)

### 9.1 Built-in cheat codes, debug modes and launch switches

**No cheat codes, debug keys or launch switches are known.** The decompiled keyboard routine recognises only movement, FIRE, `F1` (quit) and `Ctrl`+`S` (sound) *(code)*; no command-line options were documented by the analysis. The original C64/Amstrad booklet documents none either. Web searches for cheats turned up nothing for this game — the hits for "Shogun cheats" are for *Shogun: Total War* (2000), a different game whose console codes do not apply here. [Verified — repo code + booklet + web search]

### 9.2 Gameplay exploits and bugs

| Exploit | Details | Tag |
| --- | --- | --- |
| **Narrow victories conscript** | Beating someone by a small margin makes them yield and join you; only a big margin kills | [Verified] — code (shared fight/befriend routine) |
| **Gifts stack** | Each gladly accepted gift raises friendliness, which feeds every later befriend attempt; gift small cash amounts (up to 15 yen a time) repeatedly to a hard target | [Verified] — code |
| **Recruiters snowball** | Followers ordered to BEFRIEND recruit for you; gullible, greedy NPCs also join a strong leader on their own | [Verified] — code |
| **No hunger** | Health only drops in combat; food is purely healing | [Verified] — code |
| **Victory trigger** | The win check runs only when you pick up an object; open the contest and finish it by picking something up at the right moments | [Verified] — code + live test |
| **Pawnbroker prices vary** | Each valuation has a random component — if an offer is poor, come back later | [Verified] — code |
| **Capture a leader, get his army** | When someone of high standing surrenders to you, his followers switch to you too; your followers can make the capture for you | [Reported] — booklet (C64/CPC); not traced in the PC code |
| **Bribes and new gear** | Cash and a shield sway many people — the booklet's own advice — and the PC code's gift routine agrees that glad acceptance builds friendliness | [Verified] — booklet + code |
| **Follower recall trick** | A follower's second order of "befriend" (you) brings him back after his first task | [Reported] — booklet (C64) |
| **Close-range befriending** | Befriending works better the nearer you stand on screen | [Reported] — booklet (C64) |

### 9.3 Save and file tricks

- The game has a **SAVE OR LOAD** option with named slots (*SET FILE NAME. SHOGUN 0*, *SHOGUN 1* …) *(code)*. The code reviewed for this repo found the load path but not the disk-write path for saves, so **check that a save actually appears on disk** before relying on it. (The C64 and Amstrad versions saved to cassette only, so their booklet can't settle what the PC does.)
- **Save before a risky fight or a bold recruitment attempt**, and before opening the contest — if the save works on your copy, it is the only way back from a yield or a death.
- Whatever the in-game save does, **copy the whole game folder** before a long session; restoring the copy is the reliable way back.
- **DOSBox speed** doesn't buy time: the fail timer runs on real time, and the game paces its frames on the system timer.

For direct memory/save editing, see the [Shōgun trainer](../ShogunTrainer/README.md).

---

## 10. Sources

- This repository: [`ShogunTrainer/docs/Shogun-Reverse-Engineering.md`](../ShogunTrainer/docs/Shogun-Reverse-Engineering.md) (file inventory, decoded text table, decompiled mechanics), [`ShogunTrainer/README.md`](../ShogunTrainer/README.md) (live-confirmed offsets and the tested win sequence), `src/ShogunTrainer/Game/ShogunGame.cs` (the 255-byte region grid), and the earlier [`Shogun-Strategy-Guide.md`](../ShogunTrainer/docs/Shogun-Strategy-Guide.md).
- Wikipedia's *Shōgun* disambiguation page confirms the 1986 Virgin game has no article of its own: <https://en.wikipedia.org/wiki/Shōgun_(disambiguation)>.
- *James Clavell's Shogun* instruction booklet, Virgin Games, 1986 — Amstrad CPC and Commodore 64 instructions in one booklet, with credits and the pictorial landmark map. Scan with OCR text on archive.org (item `uta_Shogun_1986_Virgin_10059`): <https://archive.org/details/uta_Shogun_1986_Virgin_10059> (files `Extras/Instructions.pdf`, `Extras/Instructions_djvu.txt`).
- ZZAP!64 review (1986), reprinted as a GameBase64 "game of the week": <https://gb64.com/oldsite/gameofweek/16/gotw_shogun.htm> (20 followers before the final quest; character choice; the icon line; a rival can become Shōgun first).
- Home of the Underdogs, *Shogun* (DOS, Mastertronic): <https://homeoftheunderdogs.net/game.php?id=976> (DOS release; "bland CGA graphics and difficult battles").
- archive.org's MobyGames-derived metadata for the DOS release (`msdos_James_Clavells_Shogun_1986`: developer Gang of Five, publisher Mastertronic, 1988): <https://archive.org/details/msdos_James_Clavells_Shogun_1986>.
- Web searches (second pass) for a walkthrough or cheats found none for this game; cheat-site hits for "Shogun" belong to *Shogun: Total War*.
- No PC-specific manual or walkthrough was found.

**Corrections to the earlier per-trainer guide:** its world map and region-connection graphs lay the 128-screen grid out 17 cells wide, which scatters every region; a 32-wide layout (above) makes each region a solid block, so those maps — and the directions derived from them — are probably wrong. Its embedded map images point at files that are not in the trainer's `docs/` folder. It also states the timer runs from the start; the code only shows it being announced when the contest opens.

**Corrections to the first version of this guide (second pass):** it said there is no character choice and you are always Blackthorne — the original booklet says you pick any of the cast, and that is unconfirmed rather than ruled out on the PC (§2); it said the code showed no respawning without mentioning that the booklet describes reincarnation of the dead (§5.3); and it had no source for the grid's orientation, which the booklet's map now supports (§6.2).

**Confidence legend:** [Verified] = established by this repository's decompilation of the game (and, where noted, a live test), or by two independent sources; [Reported] = one outside source (here usually the C64/Amstrad booklet, which may not match the PC conversion in every detail). "Unconfirmed" = not established either way.
