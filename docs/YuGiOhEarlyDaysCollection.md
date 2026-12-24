# Yu-Gi-Oh! Early Days Collection — Clue Book & Strategy Guide

*Konami / Digital Eclipse, 27 February 2025 (Steam and Nintendo Switch) — fourteen Yu-Gi-Oh! games first released for the Game Boy, Game Boy Color and Game Boy Advance between 1998 and 2005 · Covers: the Steam release with its August 2025 update (build 18573736), checked against the collection's own menu scripts, its fourteen scanned manuals and the cartridge images it ships. The Switch release has the same games; its buttons and save handling were not checked.*

> **Spoiler levels.** Sections 1–4 and 8 are safe. Section 5 describes how each game unfolds: the card ladders have little to spoil, but 5.3 (*Monster Capsule GB*), 5.9 (*The Sacred Cards*) and 5.10 (*Reshef of Destruction*) walk through a story to its end. Section 9 lists every built-in cheat, code and known exploit.

## Contents

1. [The collection at a glance](#1-the-collection-at-a-glance)
2. [Getting started](#2-getting-started)
3. [Controls](#3-controls)
4. [How the games work](#4-how-the-games-work)
5. [Game-by-game guide](#5-game-by-game-guide)
   - [5.1 Duel Monsters](#51-duel-monsters) · [5.2 Duel Monsters II](#52-duel-monsters-ii-dark-duel-stories) · [5.3 Monster Capsule GB](#53-monster-capsule-gb) · [5.4 Dark Duel Stories](#54-dark-duel-stories) · [5.5 Duel Monsters 4](#55-duel-monsters-4-battle-of-great-duelists)
   - [5.6 Dungeon Dice Monsters](#56-dungeon-dice-monsters) · [5.7 The Eternal Duelist Soul](#57-the-eternal-duelist-soul) · [5.8 Duel Monsters 6](#58-duel-monsters-6-expert-2) · [5.9 The Sacred Cards](#59-the-sacred-cards) · [5.10 Reshef of Destruction](#510-reshef-of-destruction)
   - [5.11 Worldwide Edition](#511-worldwide-edition-stairway-to-the-destined-duel) · [5.12 WCT 2004](#512-world-championship-tournament-2004) · [5.13 Destiny Board Traveler](#513-destiny-board-traveler) · [5.14 7 Trials to Glory](#514-7-trials-to-glory)
6. [Maps](#6-maps)
7. [Reference tables](#7-reference-tables)
8. [Tips & strategy](#8-tips--strategy)
9. [Cheats & exploits (no trainer needed)](#9-cheats--exploits-no-trainer-needed)
   - [9.1 Built-in cheats, codes and switches](#91-built-in-cheats-codes-and-switches) · [9.2 Gameplay exploits and bugs](#92-gameplay-exploits-and-bugs) · [9.3 Save and file tricks](#93-save-and-file-tricks)
10. [Sources](#10-sources)

**How to read the tags.** **[Verified]** means two independent sources agree, or the game's own code or data confirms it; the tag names the evidence. **[Reported]** means one source. "Manual" is the scan inside the collection; "game code" and "game text" mean the cartridge image the collection runs. Untagged statements in section 5 come from that game's manual.

---

## 1. The collection at a glance

- **What it is:** one program that runs fourteen handheld Yu-Gi-Oh! games in emulation, with save states, rewind, screen filters, scanned manuals, a gallery and an "Enhancements" menu of built-in cheats.
- **What is new in English:** *Duel Monsters*, *Duel Monsters II*, *Monster Capsule GB* and *Duel Monsters 4* were Japan-only until now. *Duel Monsters 6* is included in Japanese only, with an English manual.
- **Online play:** *Duel Monsters 4* at launch, *World Championship Tournament 2004* from the 2 June 2025 patch (1.2.0), *Dungeon Dice Monsters* from the 4 August 2025 update. `[Verified — Steam news + Konami]` No other game has it, and link-cable duels and trades have no replacement in the rest. No later content patch had appeared by December 2026.
- **Achievements:** sixteen, listed in [section 7](#7-reference-tables).

| # | Game | Japan | Overseas | System | Versions in the collection |
|---|---|---|---|---|---|
| 1 | Duel Monsters | 1998 | new here | Game Boy | JP, EN, FR, DE, IT, ES |
| 2 | Duel Monsters II: Dark duel Stories | 1999 | new here | Game Boy Color | JP (colour and monochrome), EN, FR, DE, IT, ES |
| 3 | Monster Capsule GB | 2000 | new here | Game Boy Color | JP (colour and monochrome), EN, FR, DE, IT, ES |
| 4 | Dark Duel Stories (Duel Monsters III) | 2000 | US 2002, Europe 2003 | Game Boy Color | JP, EN, FR, DE, IT, ES |
| 5 | Duel Monsters 4: Battle of Great Duelists | 2000 | new here | Game Boy Color | Yugi, Kaiba and Joey decks, six languages each; online |
| 6 | Dungeon Dice Monsters | 2001 | 2003 | Game Boy Advance | JP, US, EU; online |
| 7 | The Eternal Duelist Soul (Duel Monsters 5 Expert 1) | 2001 | US 2002 | Game Boy Advance | JP, US |
| 8 | Duel Monsters 6: Expert 2 | 2001 | never | Game Boy Advance | JP |
| 9 | The Sacred Cards (Duel Monsters 7) | 2002 | US 2003, Europe 2004 | Game Boy Advance | JP, US, EU |
| 10 | Reshef of Destruction (Duel Monsters 8) | 2003 | 2004 | Game Boy Advance | JP, US, EU |
| 11 | Worldwide Edition: Stairway to the Destined Duel | 2003 | 2003 | Game Boy Advance | JP, US, EU |
| 12 | World Championship Tournament 2004 | 2004 | 2004 | Game Boy Advance | JP, US, EU; online |
| 13 | Destiny Board Traveler | 2004 | US 2005 | Game Boy Advance | JP, US |
| 14 | 7 Trials to Glory: World Championship Tournament 2005 | 2004 | 2005 | Game Boy Advance | JP, US, EU (sold there as *Day of the Duelist*) |

### Running it today

Install from Steam and launch; nothing else is needed. The game is Steam Deck Verified. On first run it opened in a 1280×720 window, and display settings are under **OPTIONS**.

---

## 2. Getting started

- **Main menu:** a carousel of **PLAY GAMES**, **ONLINE**, **OPTIONS** and **QUIT GAME**.
- **Game selector:** Left/Right walks the boxes in release order (each *Duel Monsters 4* deck has its own box). **Enter** plays, **Right Shift** switches version, **Backspace** opens that game's Enhancements, **Left Shift** deletes a save.
- **In a game:** **Esc** opens the pause menu: Quit Game, Load Game and Save Game (the collection's save states), Instruction Manual, Controls, Screen Size (Original, Full, Wide), Filter (Off, TV, Monitor, LCD) and Border.
- **Read the manual once.** The scans are the only rules explanation most of these games have.
- **Pick a version before you start.** Each version keeps its own save, so a game begun in the French version does not appear in the English one.

Where to begin:

- **The card game as people play it:** *The Eternal Duelist Soul* for a gentle ladder, *World Championship Tournament 2004* for the best straight duelling, *7 Trials to Glory* for the largest card list and the most to do.
- **A story:** *The Sacred Cards*. It is short, forgiving and explains its own simplified rules. Leave *Reshef of Destruction* until later; it is far harder.
- **The Game Boy games:** start with *Dark Duel Stories*. The first two are historically interesting but thin.
- **Something different:** *Dungeon Dice Monsters* is the best of the three board games.

---

## 3. Controls

Defaults as shown on the collection's own Controls screen. All can be remapped except Fast Forward. `[Verified — Controls screen + menu script]`

| Action | Keyboard | Gamepad |
|---|---|---|
| D-pad | Arrow keys | D-pad |
| Confirm (A) | X | A |
| Back (B) | Z | B |
| Fast forward (games 1, 2, 4 and 5 only, offline) | X, the same key as Confirm | A |
| Rewind | R | Left trigger |
| Pause menu | Esc | Right trigger |
| Selector: enhancements / switch version / delete save | Backspace / Right Shift / Left Shift | shown on screen |

**Confirm and Fast forward really do share a key.** The collection ties fast forward to the A button in the four Game Boy card games and does not let you move it.

The keyboard defaults for Start, Select, L and R could not be established for this guide. Look at the Controls screen of the game you are playing; it lists only the buttons that game uses. They matter in these games:

| Game | Extra buttons |
|---|---|
| Duel Monsters | Select on the title menu opens the password screen (9.1) |
| Monster Capsule GB | Start: menu · Select: message speed |
| Dark Duel Stories | Start in Construction: second set of parts |
| Dungeon Dice Monsters | L: details · R: rotate the unfolded die · Start/Select: change its shape |
| The Eternal Duelist Soul | L/R: switch deck list · R: draw · Start: change duel phase |
| Duel Monsters 6, Worldwide Edition | L: switch deck · R: sub-menu |
| The Sacred Cards, Reshef of Destruction | hold B: run · L: menu · R: challenge the person you face |
| World Championship Tournament 2004 | Select: change deck · L: remove card · R: add card |
| Destiny Board Traveler | L/R: change character |
| 7 Trials to Glory | L: remove card · R: add card or start a duel |

---

## 4. How the games work

The fourteen games fall into four families.

### The Game Boy rules (Duel Monsters, DM II, Dark Duel Stories, DM 4)

Not the card game you may know. You have a 40-card deck and 8000 life points, and a monster fights with the numbers printed on it. Three ideas run through the family and into the two role-playing games:

- **Field.** Each duel has a terrain, and it strengthens some monster types by about 30% and weakens others. The table is in [section 7](#7-reference-tables).
- **Alignment.** From *Duel Monsters II* on, every monster belongs to one of ten alignments arranged in two wheels. **The superior alignment wins the fight whatever the attack values are.** A small Light monster destroys *Summoned Skull*, because Light beats Fiend. The first game does not have this.
- **Cost.** From *Duel Monsters II* on, each card has a cost, your deck's total must fit your **deck capacity**, and no card may cost more than your **duelist level**.

They also differ in one way that decides your whole deck: **tributes**. The first two games let you play any monster outright. *Dark Duel Stories* and *Duel Monsters 4* require tributes for high-level monsters.

### The "Expert" rules (Eternal Duelist Soul, DM 6, Worldwide Edition, WCT 2004, 7 Trials)

The real trading card game of 2001–2005: 8000 life points, tributes, chains, face-down spells and traps, a main deck of 40 cards or more, a fusion deck and up to three copies of a card. Each game has its own restricted-card list. You begin with a weak ready-made deck and win booster packs, one duel at a time.

### The role-playing games (The Sacred Cards, Reshef of Destruction)

You walk around, talk to people and duel them. The duels use the Game Boy rules with tributes, alignments and fields, not the Expert rules. Cards are gated by cost, duelist level and deck capacity.

### The board games (Monster Capsule GB, Dungeon Dice Monsters, Destiny Board Traveler)

Each has its own rules, explained in [5.3](#53-monster-capsule-gb), [5.6](#56-dungeon-dice-monsters) and [5.13](#513-destiny-board-traveler).

---

## 5. Game-by-game guide

### 5.1 Duel Monsters

*1998, Game Boy. 365 card slots. Rules: the simplest in the collection.*

**How it plays.** You draw up to a five-card hand, play one card a turn **[Reported]**, and attack. Each side has one monster out at a time. There are 315 monsters and 50 spells, no traps and no rituals **[Reported]**. The opponent never plays spells **[Reported]**, so equip and field cards are your unfair advantage. You can also drop a hand monster onto the one in play to fuse them:

- *Gaia the Fierce Knight* + *Curse of Dragon* = *Gaia the Dragon Champion*
- *M-Warrior #1* + *Fire Eye* = *Flame Swordsman*
- *Embryonic Beast* + *Time Wizard* = *Summoned Skull*

**Progress.** Beat every duelist in a stage five times to open the next: Yugi, Tristan, Joey and Bakura; then the boat to Duelist Kingdom; then Duelist Kingdom itself; then a stage shown as "???"; then Maximillion Pegasus. The middle stages hold Weevil, Rex, Mako, Mai, Mokuba, Kaiba, Bandit Keith, the Player Killers and Simon **[Reported]**. Dark Yugi appears after Pegasus **[Reported]**. You win a card for each victory and lose nothing for a defeat, but you must always keep 40 cards.

**Early deck.** Put in every monster with the highest attack or defence you own and nothing clever. There is no cost or capacity, and no limit on copies **[Reported]**, so each good card you win goes straight in. Add equips as they come: they stack on one monster, and a single boosted monster can win the duel alone.

**The hard part** is patience, because each stage is twenty or more duels. Fast forward was made for this game. Spread your wins sensibly: every tenth win over the same duelist pays an extra fixed card, up to the hundredth `[Verified — two web guides]`. Joey's 90th is *Time Wizard* and his 100th *Red-Eyes B. Dragon*; Yugi's are *Curse of Dragon* and *Gaia the Fierce Knight*.

**Version notes.** The passwords for this game's ten or so secret cards differ between languages (9.1). Your duel name cannot be changed later.

### 5.2 Duel Monsters II: Dark duel Stories

*1999, Game Boy Color. 720 cards. Confusingly, this is not the game sold overseas as Dark Duel Stories; that is 5.4.*

**What changed.** Alignments, traps, rituals, duelist level and deck capacity all arrive here. You may play **one monster a turn but any number of spells and traps**, still without tributes. Traps last one turn. A monster takes at most two equips. Your hand refills to five **[Reported]**. A ritual uses up its named monsters, and the ritual card itself is lost for good. A monster destroyed because of its alignment costs its owner no life points.

**Progress.** Five wins over each duelist per stage: Yugi, Tristan, Joey and Bakura; Kaiba Land; the T-Dome; Pegasus. A new game starts with capacity 400 and a deck that costs 352. `[Verified — running game]`

**Early deck.** You have 48 points of capacity to spare. Since a monster's cost is roughly its attack plus defence divided by 100 **[Reported]**, look for monsters whose points are all in one number: a 1500/800 attacker is better value than a 1200/1100 one. Mix alignments so that you always hold an answer. This is where new players lose, since a 2500-attack monster dies to the right 500-attack one.

**The hard part** is Kaiba Land and later, where opponents field big monsters and you cannot. Answer with alignments, not attack. Direct-damage spells are weaker than in the first game.

**After Pegasus.** Beat him five times and a Dark Stage opens with one of Yami Yugi, Yami Bakura, Shadi or Ishizu. The opponent changes only by rare chance after a duel, about 1 in 256 **[Reported]**. The collection's Enhancements menu lets you choose instead. Beating all four is an achievement.

**Passwords** need a deck capacity of at least 600, and each entry costs capacity, right or wrong (50 points **[Reported]**). Save a state first.

### 5.3 Monster Capsule GB

*2000, Game Boy Color. A tactics game with collectable pieces, not cards. The rules below are from the manual and the English game text.*

**The idea.** Kaiba, possessed, has sealed five of Yugi's friends in dolls. Climb the Duel Tower and beat one Dark Master per floor to free them.

**Two currencies matter.** Star Chips buy random Monster Capsules (MCs) from the machines, one chip each, and also open the door to the Dark Master. You begin with five. **Lose all your chips or all your MCs and the game is over.** A destroyed MC is gone for good. There is one save slot: use it before every battle.

**Battle rules.**

- The board is 6×6. You place up to four MCs and move one MC per turn, one square, then attack if an enemy is in range. The player always goes first. Destroy every enemy MC to win.
- Attacks roll two ten-sided dice as a number from 00 to 99. Equal to or under your hit rate is a hit.
- 00 is a super critical for triple damage; 01–09 a critical for double; 95–99 a fumble, which hurts your own MC.
- **Field Power:** an MC attacking from a square of its own type hits harder and more often.
- **Support Effect:** if a second MC of yours also has the target in range, the attack gains the same kind of bonus. This is the most important rule in the game. Move in pairs.
- **Attributes:** Sogen beats Wasteland, Wasteland beats Mountain, Mountain beats Umi, Umi beats Forest, Forest beats Sogen. Yami beats all five, Light beats Yami, and Light is even with the rest.
- Some MCs cast spells: healing, *Spellbinding Circle* (lowers attack), *Eye of Illusion* (turns an enemy on itself) and *Swords of Revealing Light* (freezes enemies for two turns).

**Growing stronger.** Every 100 experience is a level. Experience shrinks as your strongest MC's level rises, so to raise a weak piece, use the pieces you want to raise and leave the strong one out. Six kinds of capsule are used once each: ATK, DEF, HP and SPD add stats, SKL improves range and power, and EVO evolves certain MCs once they are high enough. Save before using one.

**The tower** `[Verified — game text; order also in an archived fan wiki]`

| Floor | Dark Master | Frees | Monster World is mostly | Story |
|---|---|---|---|---|
| 1 | Mokuba | Joey | Forest: bring Forest MCs | a girl kidnapped from a village |
| 2 | Weevil | Bakura | not established | a thief takes your strongest capsule; get it back from the *Great Moth* |
| 3 | Rex Raptor | Tristan | Wasteland: bring Wasteland MCs | a dried-up water supply and King Rex |
| 4 | Mai | Téa | not established | an egg that hatches a cursed dragon |
| 5 | Kaiba | Grandpa | Yami, with every type present | the longest road, ending with the *Blue-Eyes White Dragon* |

Each floor has two halves. On the **Floor Map** you fight other entrants for chips and capsules. Once the door has taken its chips you enter the **World Map**, a scripted adventure where you cannot buy replacements. Go in with a full team of levelled MCs, spare pieces and a save. Holding B with the d-pad runs. GiveUp ends a losing battle at the cost of one chip and no MCs, which is nearly always the right price.

**After the ending**, a basement floor appears on the elevator list. An old fan wiki says that 99 Star Chips put into a machine in Grandpa's shop there yield a Yugi capsule, and that at level 50 an EVO Capsule turns him into Dark Yugi **[Reported]**.

### 5.4 Dark Duel Stories

*Duel Monsters III, 2000; overseas 2002–2003, Game Boy Color. 800 cards. The Game Boy game most people remember.*

**Rules.** The DM II rules plus **tributes**, deck **construction** and real password use. Your hand no longer refills, rituals are not used up, and a fused monster cannot act until its next turn. Deck limits: 40 cards, no card dearer than your duelist level, three copies of a card, and one only of each Exodia part, *Dark Hole*, *Raigeki*, *Swords of Revealing Light*, *Megamorph*, *Brain Control*, *Change of Heart* and *Pot of Greed*.

**Progress.** Five wins over each duelist per stage: `[Verified — manual + web guide]`

1. **Tomino Town 1:** Yugi, Tristan, Joey, Mai, Mako
2. **Tomino Town 2:** Rex, Weevil, Kaiba, Esp Roba, Seeker, Pandora
3. **Ancient Egypt:** Paradox, P. Seto, Slysheen, Ishizu
4. **"?????":** DarkNite, then a Dark Stage of Yami Yugi, Yami Bakura, Nitemare, Shadi and Marik

Each win gives one card **and one card part**.

**Construction.** Two parts, a top and a bottom, make a monster with no effect. There are 9,800 combinations, and this is how you beat the game. The strongest monsters that need no tribute reach roughly 2,000 attack **[Reported]**, well above anything the early stages field. When you do build a tribute monster, prefer level 6 to level 5 and level 8 to level 7, since the tribute is the same.

**Early deck.** Win ten or so duels in Tomino Town 1, build tribute-free attackers from the parts, and fill the rest with low-cost cards that keep you under capacity. Then use **passwords**: they are free here, each real card number works once, and the printed eight-digit code is all you need. One session with the table in [9.1](#91-built-in-cheats-codes-and-switches) gives you *Raigeki*, *Dark Hole*, *Change of Heart* and *Pot of Greed*. They still have to fit your duelist level and capacity.

**The hard part** is Ancient Egypt. The opponents have large monsters and good alignments. Keep one constructed monster in each of the common alignments and save your removal spells for whatever you cannot match.

**Farming.** Enter Grandpa's number, 65437205, and duel him: he pays an extra card and an extra part per win `[Verified — game code + four sites]`.

### 5.5 Duel Monsters 4: Battle of Great Duelists

*2000, Game Boy Color. 900 cards over three versions: Yugi, Kaiba and Joey decks. Online play.*

**Choosing a version.** The three share opponents and rules. They differ in starting deck, in which cards you may *use* (a restricted card shows in blue) and in the Dark Stage. The Yugi Deck lacks Yami Yugi as an opponent, the Kaiba Deck lacks Yami Bakura, and the Joey Deck lacks Marik. Some restrictions lift after you beat Pegasus five times; the Enhancements menu can lift them all.

**Rules.** *Dark Duel Stories* without construction, and closer to the real game. Monsters are placed face down. There is a graveyard. A field multiplies stats by 1.3 and an equip adds 500. Fusion and ritual cards go back to normal after the duel. Your hand holds five, and **you lose if you cannot draw**. The Divine alignment has no weakness. Capacity rises by 5 for every campaign duel, win or lose, up to 9999, so there is no such thing as a wasted duel.

**Progress.** Five wins each:

1. **Town of Domino 1:** Espa Roba, Mako Tsunami, Rex Raptor, Simon Muran, Weevil Underwood
2. **Town of Domino 2:** Arkana, Rare Hunter, Ishizu, Strings
3. **Pegasus**
4. **"?":** the Dark Stage

**Early deck.** Mako, Rex and Weevil each play one kind of monster on a field that suits it, so an alignment chosen for the opponent does more than raw attack: Thunder beats Aqua, Wind beats Earth, Pyro beats Forest. Passwords are free and unlimited in number here, one copy each; use them early.

**The hard part** is Pegasus five times over. Bring removal (*Raigeki*, *Dark Hole*, *Harpie's Feather Duster*) and no more than a handful of tribute monsters.

**Secret duelists.** Yugi Gonbutori and Kaiser Umiuma are reached by code from the very start (9.1), and three of the sixteen achievements live here.

### 5.6 Dungeon Dice Monsters

*2001; overseas 2003, Game Boy Advance. 202 dice. Online play since August 2025. Rules from the manual.*

**The aim.** Each player has a Die Master on a 19×13 board. Hit the enemy Die Master three times and you win. Its three points can never be restored. Getting all five Exodia pieces onto the board also wins.

**A turn.**

1. Choose three dice from your pool of fifteen and roll them. You can pick by hand, or set a main goal and a sub-goal and let the game choose the dice most likely to reach them.
2. Two or more **Summon crests of the same level** let you unfold one of those dice into a monster or item.
3. Every other crest is banked: Movement, Attack, Defense, Magic and Trap.
4. Spend banked crests to move, attack and use abilities.

**Dimensioning.** The chosen die unfolds into six squares of path that must connect to your own path. Start and Select change the unfolded shape and R rotates it. You may summon ten times a game, so ten dice is all the road you will ever have.

**Fighting.** One Movement crest per square (two for flyers), and attacks reach adjacent squares only. A defender may spend a Defense crest to guard and takes attack minus defence; unguarded, it takes the full attack.

| Special type | What it does |
|---|---|
| Flight | Flies over other pieces; two crests per square; can be hit only by flyers or Flying Attack monsters |
| Tunnel | Moves underneath other monsters |
| Flying Attack | Can hit flyers |

**Type wheel:** Spellcaster beats Undead, Undead beats Beast, Beast beats Warrior, Warrior beats Dragon, Dragon beats Spellcaster. The better type gets +10 attack when attacking, or +10 defence when attacked, guarding or not.

**Items** sit on a square and work on **whoever** steps there, friend or enemy. A Medical Aid Kit restores 20 HP. Two Warp Holes link up and stay.

**Winning early.** `[Reported — one played-through log, consistent with the manual]`

- **Level 1 dice first.** Low levels are the easiest to match. A pool of heavy dice rolls nothing for turns on end.
- **Put a high-defence monster**, *Mystical Elf* for example, on the square in front of your Die Master.
- **Then use your path as a wall.** The board is small. If your road cuts the opponent off, he has nowhere to unfold his dice.
- Bank Movement crests and strike with several monsters in one turn.

**Progress.** There is no story. You play **Tournaments** for dice and prize money (no saving inside one), **Free Duels** for a die per win, and shop at **Grandpa's**. The Lunch Selects Tournament, against Yugi's classmates, is the first and easiest. Later sets open as you win earlier ones **[Reported]**. The full list was not established, because the cartridge's text is packed.

### 5.7 The Eternal Duelist Soul

*2001 in Japan as Expert 1; US 2002, Game Boy Advance. 820 cards. The best starting point for the real card game.*

**How it runs.** Pick one of three hidden starter decks. Each campaign duel takes one day, and each win gives a five-card pack of your choice from the packs you have opened. Tuesdays bring *Weekly Yu-Gi-Oh!* and the 21st a magazine, each with cards. The second and fourth Saturdays are tournament days, played as matches with a 15-card side deck, and the National Championship closes the year with four rounds.

**Opponents** `[Verified — game code; the four special rules also on a Japanese cheat site]`

| Stage | Duelists | Opens when you have |
|---|---|---|
| 1 | Yugi, Téa, Tristan, Bakura, Joey | open at the start |
| 2 | Rex Raptor, Mako, Espa Roba, Mai, Weevil | beaten each Stage 1 duelist 2 times |
| 3 | Rare Hunter, Arkana, Umbra & Lumis, Marik, Strings | beaten each Stage 2 duelist 3 times |
| 4 | Kaiba, Ishizu, Yami Bakura, Yami Yugi, Shadi | beaten each Stage 3 duelist 4 times |
| — | Duel Computer | beaten each Stage 4 duelist 5 times |
| — | Simon | won the National Championship twice |
| — | Pegasus | at least one *Toon World* |
| — | Trusdale (Grandpa) | every card in the game |

**Packs** `[Verified — game code + yugioh-world.com]`

| Pack | Opens when |
|---|---|
| Dark Magician, Mystical Elf, Red-Eyes B. Dragon | start |
| Judge Man | 10 wins in Stage 1 altogether |
| Tiger Axe | each Stage 1 duelist 2 times |
| Harpie Lady | each Stage 1 duelist 10 times |
| Blue-Eyes White Dragon / Exodia | Yugi 20 times / Joey 20 times |
| Gate Guardian | 10 wins in Stage 2 altogether |
| Garoozis | each Stage 2 duelist 3 times |
| Great Moth | each Stage 2 duelist 10 times |
| Gemini Elf / Launcher Spider | Mako 20 times / Mai 20 times |
| Relinquished | 10 wins in Stage 3 altogether |
| Blue-Eyes Ultimate Dragon | each Stage 3 duelist 4 times |
| Black Luster Soldier | each Stage 3 duelist 10 times |
| Blue-Eyes Toon Dragon / Battle Ox | Marik 20 times / Umbra & Lumis 20 times |
| Blue Millennium Puzzle | 10 wins in Stage 4 altogether |
| Green Millennium Puzzle | each Stage 4 duelist 10 times |
| Millennium Eye / Buster Blader | Kaiba 20 times / Yami Yugi 20 times |
| Yellow Millennium Puzzle | Simon once |

**Calendar gifts.** Beat the right person on the right day and you get a special pack instead of the usual reward. Both the dates and the opponents are in the US cartridge's code and match a Japanese list for *Expert 1*. `[Verified — game code + menokenkou.work]`

| Date | Beat | Date | Beat |
|---|---|---|---|
| 1 January | Yami Yugi | 20 July | Mako |
| 2nd Monday of January | Mai | 15 September | Arkana |
| 11 February | Rex Raptor | about 23 September | anyone |
| 14 February | Téa or Mai | 2nd Monday of October | Joey |
| 14 March | Yugi, Joey, Bakura or Tristan | 31 October | Rare Hunter |
| about 21 March | anyone | 3 November | Espa Roba |
| 29 April | Weevil | 23 November | Téa |
| 3 May | Bakura | 23 December | Kaiba |
| 4 May | Tristan | 24 December | anyone |
| 5 May | Yugi | 28 June | Simon |

**Early deck.** The limit is 40–60 cards; stay at 40 so you draw your best cards more often. Use passwords on day one (free, one copy each): *Gemini Elf*, *Mechanicalchaser*, *La Jinn* and *7 Colored Fish* are strong attackers that need no tribute, and *Raigeki*, *Dark Hole*, *Change of Heart*, *Pot of Greed*, *Graceful Charity* and *Monster Reborn* are as good as spells get. The numbers are in [9.1](#91-built-in-cheats-codes-and-switches). That deck carries you through Stage 3.

**Worth knowing.**

- *Witch of the Black Forest* and *Sangan* fetch Exodia pieces from your deck when they die. Defend with them, bring them back with *Monster Reborn*, and the fifth piece arrives surprisingly fast.
- *Cyber-Stein* pays 5000 life points to bring out *Blue-Eyes Ultimate Dragon* from the fusion deck. It wins on the spot against an empty field and loses to almost any answer. **[Reported]**

**The hard part** is Stage 4, where the decks are properly built. Take apart their spells and traps with *Harpie's Feather Duster*, *Mystical Space Typhoon* and *Jinzo* before you commit a big monster.

**A trap.** The Rare Hunter can turn up unannounced and take a card from you if you lose; one report puts him around 1 May. `[Verified — game text + one cheat site; date Reported]` Rewind if he does.

**Version notes.** The Japanese *Expert 1* is a different build with 928 card slots. The achievement here is beating Mai.

### 5.8 Duel Monsters 6: Expert 2

*2001, Game Boy Advance, Japanese text only. About 1,100 cards. Rules and structure from the English manual scan.*

**What it is.** The step between *The Eternal Duelist Soul* and *Worldwide Edition*. If you do not read Japanese, play *Worldwide Edition*; it is the same design in English.

**How it runs.** Battle City is fourteen areas. Every duel or conversation uses a day. You can move only to a neighbouring area, and only if someone is there. You choose one of three starter decks, win one five-card pack per duel, and earn Duel Points, which open further pack types. Saturdays hold a match tournament. Decks are 40–60 cards with a side deck of 15 and a fusion deck of 20. Exodia and *Destiny Board* both win outright; activating *Destiny Board* is this game's achievement.

**Getting by without Japanese.** The card art, attack and defence numbers and stars are readable, and the layout matches *Worldwide Edition*, so learn the menus there first. The sub-menu is on R. Card numbers work exactly as in the other games.

**Passwords cost 500 Duel Points per try, right or wrong.** Type carefully, or save a state first.

**Hidden duelists** `[Reported — menokenkou.work]`

| Duelist | How |
|---|---|
| Keith | five or more wins over every duelist who is not hidden |
| Pegasus | own *Toon World* |
| Mokuba | lose ten or more duels |
| Duke | make the other three appear, then beat everyone |

The card limits can be switched off once you have cleared all of the restricted-deck duels.

### 5.9 The Sacred Cards

*2002 in Japan; 2003–2004 overseas, Game Boy Advance. 900 cards. A Battle City role-playing game.*

**Rules.** The Game Boy rules with tributes, fields (±30%) and alignments; see [section 7](#7-reference-tables). Your deck is 40 cards. No card may cost more than your **duelist level**, and the total may not pass your **deck capacity**. You start with level 72, capacity 1600, 500 Domino and 42 cards in the trunk. `[Verified — running game]` Limits: three copies of most cards, two of *Heavy Storm*, one each of the Exodia parts, *Dark Hole*, *Raigeki*, *Harpie's Feather Duster*, *Change of Heart*, *Pot of Greed* and *Monster Reborn*.

**The loop.** Every duel has an **ante**. You stake a card you own at least two of, and a better stake brings a better prize. Losing costs only the staked card. Wins raise capacity, level and money. **You can save only at the PC in your own room**, so use save states. Hold B to run; press R to challenge.

**Good early cards.** Alignment boosters are cheap and add 500 to every monster of theirs: *Witch's Apprentice* (Shadow) and *Hoshiningen* (Light). *Hourglass of Life* gives all your monsters 500 for 1000 life points. *Electric Lizard*, *Toon Dark Magician Girl* and *Dark Hole* followed by a tribute summon will carry you a long way.

**Walkthrough** `[Verified — a complete play log + the game's own dialogue]`

1. **Clock Tower Square.** Kaiba explains the tournament: six locator cards reach the finals. Challenge every bystander.
2. **The alley to the south.** Beat the duelist there, then **Bonz** in the cemetery. He plays Zombies and gives you your first locator.
3. **The second alley.** Espa Roba's brothers, then **Espa Roba** himself, who has *Jinzo*. Locator.
4. **Rex Raptor** will duel you once you hold two locators. Wasteland field and Earth monsters: bring Wind. Locator.
5. **Kaiba Corporation** (optional). The Duel Computer can be fought over and over and is the best steady money in the game.
6. **Card shop basement: Arkana**, on a Yami field. The prize is *Dark Magician*.
7. **The park.** Three of Weevil's disciples, then **Weevil** on Forest. Bring Pyro. Locator.
8. Go back to the card shop. This opens the bridge, the game centre and the aquarium.
9. **The bridge.** A scene with Kaiba, then **Strings** and his *Revival Jam*.
10. **The game centre.** Joey runs off to the aquarium. Beat everybody there, including Takeshi and his girlfriend, then **Mako** at the aquarium. Umi field: bring Thunder, or change the field. That is the sixth locator.
11. Optional duels: Joey, Yugi, and Mai with her Harpies on Mountain.
12. **Joey and Téa are kidnapped.** Clear the Ghouls out of every area. They use Fiends on Yami, so pack Light monsters. The worst of them is **Bandit Keith** in the park.
13. The game shop, where Mai has a lead; then the Kaiba Corporation guard, Mokuba and Kaiba.
14. **Game centre roof.** Choose **Lumis** (easier) or Umbra.
15. **The pier.** Keith and more Ghouls. Yugi faces the possessed Joey.
16. **The art museum. Ishizu and then Seto Kaiba, one after the other, with no chance to save between them.** Make a save state. The reward is *Obelisk the Tormentor*.
17. Optional: Jean-Claude Magnum at the aquarium, on Mai's behalf.
18. **Game shop, stadium, airship.** Marik's stand-in turns out to be **Odion**.
19. **Duel Tower.** The semi-final is **Yugi**. Win it for the second god card, *Slifer*.
20. **Final: Marik**, on Yami with *Ra* and *Thousand-Eyes Restrict*. Light monsters and removal spells win it.

The gods go back to Ishizu afterwards and there is nothing to do after the ending, so finish any collecting first.

**The hard part** is step 16. Go in with a deck heavy on removal, and make a save state between the two duels.

**Passwords** at the shop's machine put one copy *in stock*; you still pay for it, and your level still decides whether you may use it. Two special numbers give money and capacity outright (9.1).

### 5.10 Reshef of Destruction

*2003 in Japan; 2004 overseas, Game Boy Advance. 800 cards. The sequel, and the hardest game in the collection.*

**What changed.** The rules are those of *The Sacred Cards*, but:

- **Life points do not come back between duels.** Only the PC in your room restores them. It is also the only place to save, and 8000 is the maximum.
- Prices are about ten times higher, and shops buy at 5% of value **[Reported]**.
- Capacity creeps up by 3 for a one-time opponent and 1 for a repeatable one **[Reported]**. It starts at 1600.
- The password machine charges 1,000 Domino a go and stocks one copy.
- There is a long list of limited cards, and you may not stake or sell your only copy of a card.

**Grinding, which you will need.** Duke Devlin near the start is weak and can be challenged for ever. Put out one monster with 700 or more defence and let him run out of cards **[Reported]**. Yugi is worth fighting for *Spellbinding Circle* and Exodia parts **[Reported]**. Pack healing spells: because damage carries over, 1000 life points restored is worth more here than anywhere else.

**Walkthrough** `[Verified — a complete play log + the game's own dialogue]`

1. The Millennium Puzzle vanishes. Talk to Téa, then Ishizu.
2. **Kaiba Corporation.** Duel **Rebecca** now; leave it and she is gone. Her Fiends fall to Light. The guard can drop *Pot of Greed*, and the Duel Computer has three levels.
3. **Domino Station.** The conductor and **PaniK** on the Duel Express. His Shadow monsters on Yami lose to Dreams.
4. **Egypt exhibition.** PaniK again, then a Millennium Guardian. *Necklace.*
5. **Domino Pier: the casino ship.** Magnum and Mai, then the guardian in the hold. *Key.* Ishizu revives Slifer.
6. **Italy, the catacombs.** Bonz and the guardian. *Ring.*
7. Before the fourth item, see the optional scenes at the game shop and Kaiba Corporation with Mai, Duke, Tristan and Serenity. Miss them and the robot-monkey side quest is lost.
8. **China, the Great Wall.** The Paradox Brothers (Para, then Dox) and the guardian. *Eye.* Obelisk is revived.
9. **Canada, the fossil site.** Rex, who falls to Wind, and the guardian. *Rod.*
10. **The Galapagos.** Mako and Weevil are optional; the "Mimic of Doom" is not. *Scales.*
11. The attempt to wake Ra fails and the gods turn to stone. Finish the monkey side quest.
12. **The Neo Ghouls take Domino City.** See Kaiba and Espa Roba, then tour the world a second time to gather allies: Weevil and Lumis in China, Rex in Canada, Mako and Strings in the Galapagos, Mai and Arkana on the ship. Bring Light monsters.
13. **Domino Station.** Five duels in a row, then **Bandit Keith**. Heal before you walk in.
14. Pegasus and Reshef are revealed. Visit Duelist Kingdom, then China, which sends you to **Egypt**: Odion (optional), then **Marik**, for *Ra*.
15. **China again: Paradox's trial.** Five guardians with 3000 life points each in a row, plus a puzzle about their order.
16. **Pegasus' castle.** The gondola, then pairs of Chevaliers with 10,000 and 15,000 life points, with two save points. Six impostors block the way, and each needs the Spirit or Soul card won from the real duelist: Espa, Mai, Rex, Mako, Weevil and one more.
17. **Mokuba**, for *Obelisk*.
18. **Pegasus with 20,000 life points, then Reshef with 40,000**, and nothing heals you in between.
19. Afterwards the **Hall of Eternity** offers nine duelists with 30,000 to 60,000 life points **[Reported]**.

**Getting past the end.** Opponents with 40,000 life points cannot be raced. Win on control: *Spellbinding Circle*, *Swords of Revealing Light*, *Dark Hole*, *Harpie's Feather Duster*, healing, and god cards protected by matching alignments. This is also the best use in the collection for the two enhancements that raise capacity and duelist level.

### 5.11 Worldwide Edition: Stairway to the Destined Duel

*2003, Game Boy Advance. About 1,080 cards. The international version of Duel Monsters 6, and the biggest calendar game before 2005.*

**How it runs.** Battle City's fourteen areas. Each duel or conversation uses a day, and you can only step to a neighbouring area where someone is waiting. Win a duel for one five-card pack. **Duel Points** decide how many kinds of pack you may choose from:

| Result | Single duel | Match |
|---|---|---|
| Win | +50 | +150 (300 for a second straight match win) |
| Draw | +20 | −30 |
| Loss | −30 | −50 |

**The week.** Mondays bring *Duelist Weekly* and a special pack; some Mondays also announce a **Target Week**, naming two duelists worth bonus points. Saturdays are Duel Tournaments. Challenge Cups come and go, and once a year the **KC Cup** starts on a Friday in front of the subway station and lasts three days. Miss a day of it and you have withdrawn. `[Verified — manual + game text]`

**Starter decks.** The manual shows a choice of three with different mixes of monsters, magic and traps. A TASVideos author counted six in all, sharing 35 cards and differing in five strong ones, among them an Exodia set and a set of defensive magic **[Reported]**. Save a state before choosing and look at what you are offered.

**The story, such as it is** `[Verified — game text + TASVideos notes]`

1. Duel around the city. Ghouls ambush you between areas and **take a rare card if you lose**: the Rare Hunter, Arkana, and Umbra & Lumis among them.
2. Beat all five Ghouls without a loss and the **Ghouls' Hideout** opens: a possessed Téa leads you in, and you fight through to Arkana, Odion and Marik. One defeat sends you back to the start of it.
3. That opens the **Limitation Tournaments**, each with a rule for your deck: only Warriors and Beast-Warriors; only Spellcasters; only Dragons; only Insects; level 4 or lower; attack under 1000; defence under 1000; Normal Monsters only; no Effect Monsters; no Magic Cards; no Magic or Trap Cards.
4. Passing them all lifts the card limits. There are no credits, so this is the ending.

Keep the best themed cards you draw. You will need a full Insect deck and a deck of monsters under 1000 attack one day, and passwords are the quickest way to build them.

**Early deck.** Passwords cost nothing in this version **[Reported]**, unlike in *Duel Monsters 6*. Add *Goblin Attack Force*, *Slate Warrior* and *Magic Cylinder* to the list given for *The Eternal Duelist Soul*. The numbers are in 9.1.

**Hidden duelists** `[Reported]`: Pegasus appears once you own *Toon World*; Mokuba once you have lost five duels (ten in *Duel Monsters 6*); Marik and Odion through the Hideout.

**Achievement:** win with Exodia. *Sangan*, *Witch of the Black Forest* and five passwords do it in an evening.

### 5.12 World Championship Tournament 2004

*2004, Game Boy Advance. About 1,130 cards. Online since June 2025. No story, no map and no calendar: a grid of opponents and one duel after another.*

**How it runs.** Choose one of three ready decks, choose a name from the grid, duel, take a pack. Decks are 40–60 cards with up to 20 fusions and no side deck. The game saves by itself. There is **no password screen**, so packs are the only source of cards besides the Enhancements menu.

**Unlocking the grid** `[Verified — game code; levels 2–4 also on yugioh-world.com]`

| Opponents | You need |
|---|---|
| **Level 1:** Téa, Tristan, Ryou Bakura, Trusdale, Yugi | nothing |
| **Level 2:** Rex, Espa Roba, Weevil, Bonz, Mako | each Level 1 duelist beaten 3 times, **and** about half the cards of one early pack each: *Blue-Eyes White Dragon* for Rex, *Red-Eyes B. Dragon* for Espa, *Black Skull Dragon* for Weevil, *Barrel Dragon* for Bonz, *Black Luster Soldier* for Mako |
| **Level 3:** Mai, Keith, Joey, Pegasus | each Level 2 duelist beaten 5 times, **and** in your trunk, not in the deck you are using: *Harpie's Feather Duster* for Mai, *Barrel Dragon* for Keith, *Jinzo* for Joey; *Toon World*, *Toon Summoned Skull* and *Blue-Eyes Toon Dragon* for Pegasus |
| **"Ghouls":** Arkana, Rare Hunter, Umbra & Lumis, Strings, Odion at random | each Level 3 duelist beaten 7 times |
| **Marik** | every Ghoul beaten once, and your last five Ghoul duels all won |
| **The five Ghouls by name** | Marik beaten once |
| **Ishizu** | each Ghoul beaten 10 times, then a duel won with a deck of monsters only |
| **Kaiba** | each Ghoul 10 times, plus Bakura, Mai, Joey, Odion and Ishizu 10 times each |
| **Shadi** | each Ghoul 10 times, plus Marik, Bakura, Kaiba and Yugi 10 times each |

**Secret opponents** `[Verified — game code]`. Beat Ishizu, Marik, Kaiba and Shadi fifteen times each. Then win three duels in a row against someone and challenge that person again:

| Beat | To meet |
|---|---|
| Téa, Tristan or Trusdale | Simon |
| Ryou Bakura | Yami Bakura |
| Yugi | Yami Yugi |
| Marik | Yami Marik |
| Kaiba | the Duel Computer |

Once beaten, they stay on the grid. Your final rank comes from beating all five five times.

**Packs** `[Reported]`: ten wins over a duelist opens a pack: Rex, *Relinquished*; Weevil, *Jinzo*; Mako, *The Masked Beast*; Espa, *Toon Summoned Skull*; Bonz, *Thousand-Eyes Restrict*; Joey, *Yamata Dragon*; Mai, *Zombyra the Dark*; Keith, *Dark Ruler Ha Des*; Pegasus, *Guardian Sphinx*; and a Millennium Puzzle pack for each Ghoul. Twenty wins over each secret opponent open packs of only Spells (Simon), only Traps (Yami Bakura), only Effect Monsters (Yami Marik), only monsters (Duel Computer) or everything (Yami Yugi).

**The sticking point** is always the pack condition for Level 2, not the wins. If Rex will not appear after three wins over each Level 1 duelist, buy nothing but the *Blue-Eyes White Dragon* pack until he does.

**Strategy.** This list has *Yata-Garasu*, *Fiber Jar* and *Cyber Jar* alongside the classic removal. A deck of 1800–1900 attackers, every restricted spell you own and as many *Nobleman of Crossout* as the list allows beats most of the grid. For Ishizu's condition, build a second deck of pure monsters and use it on Téa. Each opponent has a theme (Weevil Insects, Mako the sea, Pegasus Toons, Umbra & Lumis masks, Yami Bakura *Destiny Board*), so tune your traps between fights.

**Complete the collection** and a "Limitation" option lets you ignore the restricted list **[Reported]**. Hold **L** while a duel starts to speed it up (9.1).

### 5.13 Destiny Board Traveler

*2004 in Japan; US 2005, Game Boy Advance. A board game for four.*

**The aim.** Be first to the agreed number of **stars**. You get a monster's stars when you **summon** it successfully. Life points matter less: at zero you are out, but you keep your stars, and if three players go out the last one wins.

**A turn.**

1. Your **Summon Dice** has one Star Face and five faces that you fill with cards from your hand. Mashing A before the roll ("Soul Shuffle") improves the odds of the Star Face; B rolls.
2. The card rolled decides everything. Its stars are how many spaces you move, and where you land you try to summon it. A blank face only moves you.
3. Five- and six-star monsters need one tribute already on the board; seven and up need two.
4. If you land on a space another player's monster holds, you **duel** it for the space. The Duel Dice adds luck: one side flips the enemy monster's position, one lowers it by 500 points, and the other four do nothing.
5. Losing a fight costs 200 life points. A knocked-out player's monsters stay on the board as "Creeps".

**The Linkage Map** connects certain spaces, and each board has a **special zone**. Choose both before the game. The game saves when a match ends.

**Characters and their Super Powers.** Whether you may use yours is decided at random each turn, and you must do it before rolling. `[Verified — game text; which secret character has which power is matched by order in the text]`

| Character | Power |
|---|---|
| Yugi | *Change of Heart*: take a monster |
| Joey | roll again |
| Kaiba | destroys cards with 1500 or more attack in everyone else's hand |
| Mai | sees all face-down cards |
| Mokuba | steals one card from every player |
| Pegasus | turns damage back |
| Rebecca | warps every player |
| Dark Magician Girl | calls her master's help |
| Yami Yugi | better chance of the Star Face |
| Yami Bakura | absorbs one eighth of each rival's life points |
| Kaibaman | everyone else loses a turn |
| Grandpa | easier for him to win, harder for the rest |

The last four need a title-screen code (9.1) or the Enhancements menu.

**Boards** `[Verified — game text + two cheat sites for most unlocks]`. You start with Domino Park. Each other board comes from your first win **with** the character shown.

| Board | Special zone | Win with |
|---|---|---|
| Domino Park | +1000 life points | open |
| Domino Pier | a meteor hits one player | Joey |
| Outer Space | leave within five turns or lose 1000 a turn | Kaiba |
| Desert | monsters may dry up | Mai |
| Kaiba Land | event depends on your roll | Mokuba |
| Inside the Puzzle | random warp | Yami Yugi |
| Graveyard | revives a fallen player | Yami Bakura |
| Kaiba Corporation | watch Kaibaman's show and lose a turn | Kaibaman |
| Chicago | shuffles the monsters on the board face down | Dark Magician Girl |
| Above Tibet | draw a new hand of five | Grandpa |
| Toon World | everyone's stars rise to the leader's | Pegasus |
| Mayan Ruins | offer a tribute to break a curse | Rebecca |

**Winning.** Fill the dice with 3- and 4-star monsters. They need no tribute, so nearly every roll scores, while high-star cards stall you. Play Yami Yugi for his Star Face odds. Avoid Toon World when you are ahead and choose it when you like comebacks.

### 5.14 7 Trials to Glory

*World Championship Tournament 2005. Japan 2004; US and Europe 2005, Game Boy Advance. 1,000 card slots. The deepest game in the collection.*

**How it runs.** You walk around Battle City with a card shop, an arena and a bed of your own. You start with 3,000 Duel Points (DP) and **no deck**: buy the Yugi, Seto or Joey Standard pack first, since each is a ready-made deck. Sleeping passes time or skips to a chosen date. Duelists appear on a weekly timetable, and the restricted list changes weekly. Decks hold 40 to 99 cards plus up to 25 fusions.

**The seven trials** are seven trophies. `[Verified — manual + game text]`

| Tournament | How to enter | What to expect |
|---|---|---|
| Weekend Tournament | 100 DP; preliminaries Saturday, final Sunday | the easy income |
| Limited Tournament | seven weekly rounds, a new rule each week | no level 5 or higher; no Equip Spells; no DARK; no WIND; no Traps; no Effect Monsters; and no Spells in the final |
| KC Cup | qualify by clearing Kaiba Corporation's one-turn puzzles, or by unlocking every character and winning seven Weekend Tournaments **[Reported]** | matches, ending with Seto Kaiba; 10,000 DP |
| Sugoroku Cup | beat everyone in Grandpa's shop and talk to him; held on the day he closes the shop | |
| Regional, then National Tournament | three Saturdays of regional rounds, as matches | the big one; the champion is seeded next time |
| Survival Match | 8,000 DP | seven wins, with life points carried over; pays 5,730 DP plus what life points you have left; only until you win it |
| Dark Survival Match | win the Survival Match, hold over 70,000 DP and bring a deck with **no Trap Cards** | a roulette picks the opponent; after each win stop, or go on for a bigger prize |

After the first ending, a "???" area opens on the map. Collecting every trophy gives the true ending **[Reported]**.

**Challenges around town.**

- **The mirror match:** both players use the same deck.
- **Grandpa's Exodia race.**
- **Weevil:** Insects only, on a Forest field. Lose and you leave your Insects behind.
- **Mako:** an Umi deck. Lose and you pay half your DP.
- **Mai:** a Harpie duel for a special pack, with one Harpie card as the stake. Then a rematch against you *without* Harpies or Spells, for a pack and 2,000 DP.
- **Kaiba Corporation puzzles:** win this turn from a set position. Nothing is at stake, and they teach the rules better than any manual.

**Early plan.** Buy the Standard pack whose cards you like. Win the Weekend Tournament, then the next. Spend everything on boxes of one or two packs, not on singles from many, so that you collect complete sets of three. Spend your DP before you duel Mako, not after.

**Strong here:** *Black Luster Soldier – Envoy of the Beginning*, *Chaos Emperor Dragon*, *Yata-Garasu* and *Magical Scientist* are all in the card list. Check the weekly restrictions before entering an event with them.

**The hard part** is the Dark Survival Match. The prize is your remaining life points times the number of matches, and one loss ends it. Decide beforehand where you will stop.

**Passwords.** The card shop has a machine that takes 1,000 DP a go, works once per number, and keeps the fee if you type a wrong one. A second machine takes 10,000 DP with no repeat limit.

---

## 6. Maps

None are drawn here. Eleven of the fourteen games are played on a fixed duel field or a list of opponents. The two role-playing games, *Monster Capsule GB* and *Destiny Board Traveler* do have maps, but their map data has not been decoded, and an invented map would be worse than none. In their place:

- **Route order** for *The Sacred Cards* and *Reshef of Destruction* is in [5.9](#59-the-sacred-cards) and [5.10](#510-reshef-of-destruction).
- **The five floors** of the Duel Tower are tabled in [5.3](#53-monster-capsule-gb).
- **The twelve boards** of *Destiny Board Traveler* and their special zones are in [5.13](#513-destiny-board-traveler).

---

## 7. Reference tables

### Fields

The same table is printed in the first two games' manuals, and the Game Boy games and both role-playing games follow it. A field raises or lowers a monster by about 30%.

| Field | Strengthens | Weakens |
|---|---|---|
| Forest | Beast-Warrior, Beast, Insect, Plant | |
| Wasteland | Zombie, Dinosaur, Rock | |
| Mountain | Dragon, Winged Beast, Thunder | |
| Sogen (plain) | Warrior, Beast-Warrior | |
| Umi (sea) | Fish, Sea Serpent, Thunder, Aqua | Machine, Pyro |
| Yami (dark) | Spellcaster, Fiend | Fairy |

Reptiles are never affected.

### Alignments

*(Duel Monsters II, Dark Duel Stories, Duel Monsters 4, The Sacred Cards, Reshef of Destruction)* The left one always beats the next, whatever the attack values.

- **Shadow → Light → Fiend → Dreams → Shadow**
- **Pyro → Forest → Wind → Earth → Thunder → Aqua → Pyro**
- **Divine** (the god cards, from *Duel Monsters 4* on) has no weakness.

### Card counts and starting values

Read from the cartridges, the manuals and running games.

| Game | Cards | A new game starts with |
|---|---|---|
| Duel Monsters | 365 slots (manual: 350 kinds) | 40-card deck |
| Duel Monsters II | 720 | capacity 400, deck cost 352 |
| Monster Capsule GB | — | 5 Star Chips |
| Dark Duel Stories | 800 | not checked |
| Duel Monsters 4 | 900 | capacity 1600 (manual picture) |
| Dungeon Dice Monsters | 202 dice | 15-dice pool |
| The Eternal Duelist Soul (US / JP) | 820 / 928 slots | one of three hidden decks |
| Duel Monsters 6 | 1,111 slots | one of three decks |
| The Sacred Cards | 900 | capacity 1600, level 72, 500 Domino, 42 trunk cards |
| Reshef of Destruction | 800 | capacity 1600 |
| Worldwide Edition | 1,082 slots | a choice of starter decks |
| WCT 2004 | 1,139 slots | three decks |
| 7 Trials to Glory | 1,000 slots | 3,000 DP and no deck |

### Achievements

Steam lists sixteen; the figure is the share of players who had each one when checked in December 2026. `[Verified — Steam + the collection's own script]`

| Game | Do this | Share |
|---|---|---|
| Duel Monsters | beat Kaiba | 10.1% |
| The Sacred Cards | see the credits | 8.5% |
| Dungeon Dice Monsters | win a tournament | 7.7% |
| The Eternal Duelist Soul | beat Mai | 6.2% |
| Dark Duel Stories | combine two parts in Construction | 5.7% |
| Duel Monsters II | beat all four Dark Stage opponents once | 3.3% |
| Reshef of Destruction | see the credits | 3.2% |
| Destiny Board Traveler | win a match | 3.0% |
| Worldwide Edition | summon Exodia | 2.9% |
| Duel Monsters 4, Yugi Deck | beat Yugi Gonbutori | 2.3% |
| 7 Trials to Glory | summon Exodia | 2.3% |
| Monster Capsule GB | see the credits | 2.2% |
| Duel Monsters 4, Joey Deck | beat Kaiser Umiuma | 2.2% |
| Duel Monsters 4, Kaiba Deck | beat Yami Yugi | 1.8% |
| WCT 2004 | activate *Destiny Board* | 1.8% |
| Duel Monsters 6 | activate *Destiny Board* | 1.7% |

Whether enhancements or save states block achievements was not tested.

---

## 8. Tips & strategy

- **Work out which rule set you are in first.** Half of all early defeats in the Game Boy games come from attacking into the wrong alignment.
- **Use rewind as a teacher.** Step back a turn and try the other play. You learn a game's odd corners far faster than by starting again.
- **Save states and the game's own save are separate things.** A state restores the whole machine, including the cartridge's save as it was then, so do not load an old state after progress you want to keep.
- **Do passwords early.** Nine of the games take printed card numbers, and a handful of them improves a new deck more than twenty duels do.
- **In the cost-based games, level before power.** A strong card you may not use is dead weight. In *The Sacred Cards* and *Reshef*, look at duelist level first and capacity second.
- **In the Expert games, play 40 cards.** Every extra card makes your best ones rarer. Three copies is the ceiling, so further copies are only trunk filler.
- **Beat people evenly.** Nearly every ladder here opens on "each duelist N times", and a favourite opponent will not open anything.
- **Watch the calendar games.** In *The Eternal Duelist Soul*, *Duel Monsters 6*, *Worldwide Edition* and *7 Trials*, a pointless duel can use up the day before a tournament.
- **Never stake or risk your only copy.** Antes, Ghouls, the Rare Hunter and Weevil all take cards for good.
- **Themed opponents repeat.** Mako is always the sea, Rex always Dinosaurs, Weevil always Insects, across a dozen games.

---

## 9. Cheats & exploits (no trainer needed)

Everything here works with the buttons and menus the collection gives you. "Game code" means the code or its effect was found in the cartridge image this collection runs. None of the codes below was typed into the running collection for this guide, so where a trick is known only from the original cartridge, the entry says so.

### 9.1 Built-in cheats, codes and switches

#### The Enhancements menu `[Verified — the collection's menu script + its on-screen text]`

On the game selector, highlight a game and press **Backspace**. The choice takes effect when that game next creates or loads its save. Anything that changes your collection or unlocks something is, in the menu's words, "applied to your current save file and can't be reverted", so back up the save first (9.3). The two infinite-stock options and the stage characters are switches.

| Game | Enhancement | Choices |
|---|---|---|
| Duel Monsters | Unlock all cards | 1–9 copies |
| Duel Monsters II | Unlock all cards · Maximum deck capacity · Dark Stage character | 1–9 · On · Yami Yugi, Yami Bakura, Shadi, Ishizu |
| Monster Capsule GB | Infinite P Capsules · Infinite Star Chips | On |
| Dark Duel Stories | Unlock all cards · Maximum deck capacity · Dark Stage character | 1–9 · On · Yami Yugi, Yami Bakura, Nitemare, Shadi, Marik |
| Duel Monsters 4 | Unlock all cards · Unlock restriction cards · Maximum deck capacity · Dark Stage character · Secret Stage character | 1–9 · On · On · four per version, below · Yugi Gonbutori, Kaiser Umiuma |
| Dungeon Dice Monsters | Unlock all dice · Unlimited money | 1, 9, 19 … 99 · On |
| The Eternal Duelist Soul, Duel Monsters 6, Worldwide Edition, WCT 2004, 7 Trials | Unlock all cards | 1–9 |
| The Sacred Cards, Reshef of Destruction | Unlock all cards · Maximum deck capacity · Maximum duelist level | 1–9 · On · On |
| Destiny Board Traveler | Unlock all characters · all Linkage Map types · all level maps | On |

*Duel Monsters 4*'s Dark Stage choices are Mai, Bandit Keith, Yami Bakura and Marik for the Yugi Deck; Mai, Keith, Yami Yugi and Marik for the Kaiba Deck; Mai, Keith, Yami Yugi and Yami Bakura for the Joey Deck.

"Unlock all cards" tops each card up to the number you choose, counting copies already in your decks. It is the only way to own the link-battle prizes of the first two games, since the collection cannot link them.

#### Passwords made from card numbers

These games accept the eight-digit number printed on a real card. The rules differ:

| Game | Where | Price | Limit | Evidence |
|---|---|---|---|---|
| Duel Monsters II | Password | deck capacity of 600 or more, and each try costs capacity even if wrong (50 **[Reported]**) | 22 of the 720 cards have no number | `[Verified — manual + game code]` |
| Dark Duel Stories | Password | free | each number once | `[Verified — manual + game code]` |
| Duel Monsters 4 | Password | free | each number once | `[Verified — manual + game code]` |
| The Eternal Duelist Soul | main menu | free | one copy per number; about 60 cards have none | `[Verified — manual + game code]` |
| Duel Monsters 6 | sub-menu | 500 Duel Points a try, even if wrong | one copy per number | `[Verified — manual + game code]` |
| Worldwide Edition | sub-menu, Misc | the manual names no price; free **[Reported]** | one copy per number; 60 cards have none | `[Verified — manual + game code]` |
| The Sacred Cards | machine in the card shop | you buy the card it puts in stock | about 12 cards have none | `[Verified — manual + game code]` |
| Reshef of Destruction | machine in the card shop | 1,000 Domino a try, then the card's price | one copy a time | `[Verified — manual + game code]` |
| 7 Trials to Glory | two machines in the card shop | 1,000 DP, each number once; or 10,000 DP with no limit; lost if wrong | which numbers work was not established | `[Verified — manual + game text]` |

*Duel Monsters* has a different kind of password, described below. *Monster Capsule GB*, *Dungeon Dice Monsters*, *WCT 2004* and *Destiny Board Traveler* have no card passwords.

**Numbers worth typing in.** Each tick means the number is in that game's own table. `[Verified — game code; numbers are those on the printed cards]`

| Card | Number | DM II | Dark Duel | DM 4 | Eternal | DM 6 | Worldwide | Sacred, Reshef |
|---|---|---|---|---|---|---|---|---|
| Blue-Eyes White Dragon | 89631139 | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| Dark Magician | 46986414 | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| Dark Magician Girl | 38033121 | | ✓ | ✓ | | | | ✓ |
| Red-Eyes B. Dragon | 74677422 | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| Summoned Skull | 70781052 | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| Buster Blader | 78193831 | | | ✓ | ✓ | ✓ | ✓ | ✓ |
| Barrel Dragon | 81480460 | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| Jinzo | 77585513 | | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| Thousand-Eyes Restrict | 63519819 | | ✓ | ✓ | | ✓ | ✓ | ✓ |
| Gemini Elf | 69140098 | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| Mechanicalchaser | 07359741 | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| La Jinn the Mystical Genie | 97590747 | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| 7 Colored Fish | 23771716 | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| Slate Warrior | 78636495 | | | | | ✓ | ✓ | |
| Goblin Attack Force | 78658564 | | | | | ✓ | ✓ | |
| Cyber-Stein | 69015963 | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| Toon World (brings Pegasus) | 15259703 | | ✓ | ✓ | ✓ | ✓ | ✓ | |
| Sangan | 26202165 | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| Witch of the Black Forest | 78010363 | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| Pot of Greed | 55144522 | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| Graceful Charity | 79571449 | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | |
| Raigeki | 12580477 | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| Dark Hole | 53129443 | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| Change of Heart | 04031928 | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| Monster Reborn | 83764718 | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| Swords of Revealing Light | 72302403 | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| Harpie's Feather Duster | 18144506 | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| Heavy Storm | 19613556 | | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| Mystical Space Typhoon | 05318639 | | ✓ | ✓ | ✓ | ✓ | ✓ | |
| Imperial Order | 61740673 | | | | ✓ | ✓ | ✓ | |
| Mirror Force | 44095762 | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | |
| Magic Cylinder | 62279055 | | | | | ✓ | ✓ | |
| Exodia the Forbidden One | 33396948 | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| Right Leg / Left Leg | 08124921 / 44519536 | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| Right Arm / Left Arm | 70903634 / 07902349 | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |

A card you unlock still has to fit the game's level, capacity and limits.

#### Special codes, game by game

**Duel Monsters**

- **The password screen:** press **Select** on the title menu. `[Verified — two web sources written for the collection]` The original cartridge used Up, Down, B, Down, Down, Up+B, B at the title; that sequence is still in the cartridge data, but both sources say Select replaces it.
- **The passwords** are names, not numbers, and give one copy of a card you cannot win. For the English version, one site lists these **[Reported]**; they are case-sensitive:

  | Password | Card | Password | Card |
  |---|---|---|---|
  | `Heishi Y` | Yaranzo | `Satoshi` | Megasonic Eye |
  | `Kanako H` | Kanan the Swordmistress | `Kazuhiro` | Holy Night Dragon |
  | `Chidatak` | Takriminos | `Takahash` | Three-Legged Zombies |
  | `Kazumi K` | Stuffed Animal | `Nobuhiro` | Flying Penguin |
  | | | `Shikazuk` | Fairy's Gift |

  To type the space, enter eight characters, step back to the seventh and press B. Reports disagree on whether every English password works in the current build. Other languages use different ones.
- **DANGER, the erase code:** Down, Up, B, Down, Down, Right, Up, Up, Up, Up, Down+B at the title **wipes the cartridge save without asking**. In the collection the loss becomes permanent at the next autosave, so quit without playing on if you ever trigger it. `[Verified — game code + two web sources]` Do not press buttons idly on that screen.

**Duel Monsters II** has no special codes. Its number table holds 720 cards and nothing else. `[Verified — game code]` **Grandpa** turns up by rare chance after a win and then pays an extra card for every win **[Reported]**; the sites that describe a code for him are thinking of the next two games.

**Dark Duel Stories** — enter on the Password screen `[Verified — game code + four web sources]`

| Number | Effect |
|---|---|
| 65437205 | Grandpa appears; each win over him pays an extra card and an extra part |
| 42382443 | plays the credits, from the start of the game |
| 70715281 | Dark Stage: Yami Yugi |
| 07119986 | Dark Stage: Yami Bakura |
| 43504084 | Dark Stage: Nitemare |
| 70592699 | Dark Stage: Shadi |
| 06987398 | Dark Stage: Marik |

The five Dark Stage numbers need DarkNite beaten five times. One opponent is present at a time; enter another number to swap.

**Duel Monsters 4** — the same table is in all three versions and the online build `[Verified — game code + three web sources]`

| Number | Effect |
|---|---|
| 17232574 | Grandpa: each win pays an extra random spell, trap or ritual card |
| 19170603 | Secret Stage: Yugi Gonbutori, from the start |
| 83771069 | Secret Stage: Kaiser Umiuma, from the start |
| 44220672 | plays the credits, from the start |
| 71837829 | Dark Stage: Mai |
| 45442120 | Dark Stage: Bandit Keith |
| 18054115 | Dark Stage: Yami Yugi |
| 82659417 | Dark Stage: Yami Bakura |
| 45565702 | Dark Stage: Marik |

The Dark Stage numbers need Pegasus beaten five times, and each version is missing one opponent (5.5).

**The Sacred Cards** — at the password machine, once each per game

| Number | Effect | Evidence |
|---|---|---|
| 62626514 | +50,000 Domino | `[Verified — game code]` |
| 98025229 | +100 deck capacity | `[Verified — game code + yugioh-world.com]` |

A third special number, 25232415, is accepted, but no effect was found in the code.

**Reshef of Destruction** — at the password machine, 1,000 Domino each `[Verified — game code + two web sources]`

| Number | Effect |
|---|---|
| 51404976 | the secret of Ra's Phoenix Mode. Enter it after beating Paradox in China, then go to Egypt for Odion and Marik. You get Phoenix Mode Ra *instead of* the Battle Mode card. |
| 25410867 | a joke: Reshef appears as Goemon Impact |

**Destiny Board Traveler** — on the title screen, on the emulated buttons; the screen flashes when it works. `[Verified — a Steam guide written for this collection + three cheat sites]`

| Character | Code |
|---|---|
| Yami Yugi | R, Left, B, Right, Up+R, Right, Down, A |
| Kaibaman | Down, B, Left, Right, Right, R, Up+R, A |
| Yami Bakura | L, Down, Right, Left+B, R, Down, Down, A |
| Grandpa | L, Right+B, Right, B, R, Left, Down, A |

**7 Trials to Glory** — **the Konami Code** replays the ending: Up, Up, Down, Down, Left, Right, Left, Right, B, A, once you have seen an ending. At home it plays the true ending, out on the city map the ordinary one; a speedrunner's notes say it does nothing in shops, menus or duels. On the title screen it changes the background colour. `[Verified — game code of all three versions + two web sources]`

**The Eternal Duelist Soul, Duel Monsters 6, Worldwide Edition, WCT 2004, Monster Capsule GB, Dungeon Dice Monsters:** no special codes were found, and a Japanese cheat index lists none for the ones it covers.

#### Faster duels: hold a shoulder button

Hold the button **while the duel starts**, and the card animations of the whole duel run several steps at a time. This is the most useful switch in the Expert games, which have no fast forward.

| Game | Hold | Evidence |
|---|---|---|
| The Eternal Duelist Soul | L or R | `[Verified — game code]` |
| Duel Monsters 6 | L or R, from the hand game on; B also hurries things along in a duel | `[Verified — game code + menokenkou.work; B from the manual]` |
| WCT 2004 | L, from choosing the opponent | `[Verified — game code + yugioh-world.com]` |

The same check was not found in *Worldwide Edition* or *7 Trials to Glory*.

#### Emulator helpers

- **Rewind** (R or Left trigger) works in every game and undoes a coin toss, an opening hand or a misplay. `[Verified — Controls screen + menu script]`
- **Fast forward** exists for the four Game Boy card games only, offline. `[Verified — menu script]`
- **Save states:** Esc → Save Game / Load Game. `[Verified — pause menu]`

#### Claims that did not check out

- **45632881, "Make Your Own Card"** for *Dark Duel Stories* is copied on many cheat sites. It is not in the game's number table.
- **The Konami Code for the WCT 2004 credits**, on one site, looks like a mix-up with the 2005 game. The stored button sequence exists only in *7 Trials to Glory*.

### 9.2 Gameplay exploits and bugs

**Rewards you can farm**

| Game | What to do | Evidence |
|---|---|---|
| Duel Monsters | Every 10th win over the same duelist, up to the 100th, pays a fixed extra card. Joey's 90th is *Time Wizard*, his 100th *Red-Eyes B. Dragon*. | `[Verified — a play log + akizakki.com]` |
| Duel Monsters II | The same idea at 10, 20 and 30 wins, then repeating. | **[Reported]** |
| Dark Duel Stories, Duel Monsters 4 | Enter Grandpa's number and duel only him: double rewards for each win. | `[Verified — game code + web sources]` |
| Duel Monsters 4 | Capacity rises 5 a duel even when you **lose**. Losing quickly on fast forward still raises it, up to 9999. | `[Verified — manual]` for the rule |
| The Eternal Duelist Soul | Twenty calendar days pay special packs (5.7). Save a state the day before. | `[Verified — game code + menokenkou.work]` |
| The Sacred Cards | The Duel Computer at Kaiba Corporation can be repeated for good money. Bonz is an easy repeat worth 10 capacity a win. | **[Reported]**, one source each |
| Reshef of Destruction | Duke Devlin: hold the field with one 700-defence monster until he runs out of cards. | **[Reported]** |
| Destiny Board Traveler | For a quick win and achievement: Yami Yugi, a goal of one or two stars, dice full of monsters with four stars or fewer. | `[Reported — Steam guide for the collection]` |

**Safe gambling with antes and purchases.** In *The Sacred Cards* and *Reshef*, a better stake brings a better prize. Save a state, stake the best card you have two of, and reload if you lose. The method was described for the original cartridge with its own save **[Reported]**; a save state does the same thing faster. The same goes for random packs, capsule machines and password fees: save a state first, and a bad result costs nothing.

**7 Trials to Glory: the shop glitch.** `[Verified — two separately written TASVideos submissions on the original US cartridge; not tried in this collection]` In the card shop, set a quantity for one pack (three copies, say), move at once to the neighbouring pack, press A to select it and then B to back out. The quantity is copied to the second pack whether or not you can afford it or the shop has that many.

- **Mild use:** buying packs you do not have the money for.
- **Extreme use:** ordering more copies of a *collection* pack than the shop has makes the game overwrite its own data. One known order, three each of Volume 3, Volume 4 and the *Gemini Elf* spellcaster pack at the start of a new game, makes the game believe it is finished and hands you nearly half of all cards. The Konami Code then plays the credits.
- **The price:** most other orders crash or freeze it, and even the good one resets language and text speed, leaves your DP close to zero and can scramble pictures. Use a version you do not care about, or back up the save.

**One-turn wins**

- **Duel Monsters:** *Tremendous Fire* does 5,000 damage here, so two of them win on the first turn. `[Verified — a play log + akizakki.com]` On the original it was a reward for beating 200 link opponents, so in this collection it comes only from "Unlock all cards".
- **The Eternal Duelist Soul:** *Cyber-Stein* for *Blue-Eyes Ultimate Dragon* (5.7) **[Reported]**. *Cyber-Stein*'s number is in the game; the Ultimate Dragon must come from packs.

**Hidden opponents by losing.** In *Duel Monsters 6* Mokuba joins after ten defeats and in *Worldwide Edition* after five **[Reported]**. Surrendering should serve, though that was not checked.

**Restarting for a better start.** *Dungeon Dice Monsters* gives you random dice for each new game, so start again until the pool suits you **[Reported]**.

**Bugs worth knowing**

- *The Sacred Cards:* about one time in 2,000, the game forgets to give you the ante card you won. Fixed in *Reshef* **[Reported]**.
- *Duel Monsters:* equips stacked past 10,000 points corrupt the numbers **[Reported]**.
- *Reshef of Destruction:* a new game always starts with the same random sequence, so identical play gives identical results **[Reported]**.
- *The Eternal Duelist Soul:* copying cards by interrupting a link trade **[Reported]** belongs to real hardware. The collection has no link play for that game, so it cannot be done here.

No exploit beyond the ones listed was found for *Monster Capsule GB*, *Worldwide Edition* or *WCT 2004*.

### 9.3 Save and file tricks

- **Two kinds of save.** Each version of each game has a battery file, which the game writes itself, and separate save states made from the pause menu. `[Verified — files observed]`
- **Back up before anything irreversible.** Close the collection and copy the `.bsav` file for that game out of `%APPDATA%\Yu-Gi-Oh! Early Days Collection\`. Files are named after the version, for example `gba_ygo_dm5_us.bsav`. Put it back to undo an enhancement or a bad glitch. Steam Cloud syncs the folder, so keep your copy somewhere else. `[Verified — files observed]`
- **Run two playthroughs** by using two versions of a game: the US and European ones, say, each have their own file. In *Duel Monsters 4*, all three decks and all six languages are separate. `[Verified — files observed]`
- **Start over:** press Left Shift on the selector. The prompt says it resets the game's progress and deletes only the autosave. `[Verified — on-screen text]`
- **A state carries the save with it.** Loading an old state brings back the cartridge save as it was at that moment. If the game then saves, newer progress is gone.
- **States beat the "one save point" games.** *The Sacred Cards* and *Reshef* let you save only at home, and *Dungeon Dice Monsters* not at all during a tournament. A save state works at any moment.

---

## 10. Sources

**From the collection itself.** The Steam build 18573736: its enhancement, controls and achievement scripts and on-screen text; its fourteen English manual scans; and the text, number tables and program code of the cartridge images it runs. Menus and starting values were also seen in running sessions of *The Eternal Duelist Soul*, *Duel Monsters II* and *The Sacred Cards*.

**Collection news and achievements**

- Konami, collection page: <https://www.konami.com/yugioh/earlydayscollection/>
- Steam achievements: <https://steamcommunity.com/stats/3013550/achievements>; patch news from the same app's Steam news feed.
- YuGiOh! World, collection page: <https://www.yugioh-world.com/the-video-games/yu-gi-oh-early-days-collection-info/>

**Play logs and guides**

- Let's Play Archive, Ephraim225's screenshot play-through of *The Sacred Cards* and *Reshef of Destruction*, with chapters on the Game Boy games: <https://lparchive.org/Yu-Gi-Oh-The-Sacred-Cards-%28by-Ephraim225%29/>
- Let's Play Archive, Missile Waster's *Dungeon Dice Monsters* chapter: <https://lparchive.org/Yu-Gi-Oh-The-Sacred-Cards/Update%2005/>
- Destiny Board Traveler guide for the collection, Steam: <https://steamcommunity.com/sharedfiles/filedetails/?id=3437571474>
- YuGiOh! World: *Eternal Duelist Soul* packs <https://www.yugioh-world.com/the-video-games/the-eternal-duelist-soul-for-gba-booster-sets-and-unlocks/>, *Sacred Cards* codes <https://www.yugioh-world.com/the-video-games/the-sacred-cards-information/the-sacred-cards-cheats/>, *WCT 2004* unlocks <https://www.yugioh-world.com/the-video-games/world-championship-tournament-2004-information/world-championship-tournament-2004-cheats/>
- *Monster Capsule GB*, archived Janime wiki page: <https://janimearchive.neoarkcradle.net/a/janime-wiki/yu-gi-oh-monster-capsule-gb/page1/>
- TV Tropes, *Reshef of Destruction*: <https://tvtropes.org/pmwiki/pmwiki.php/VideoGame/YuGiOhReshefOfDestruction>

**Codes and tricks**

- akizakki.com (Japanese), secrets of the four Game Boy card games: <https://akizakki.com/yugioh-dm1-secret>, <https://akizakki.com/yugioh-dm2-secret>, <https://akizakki.com/yugioh-dm3-secret>, <https://akizakki.com/yugioh-dm4-secret>
- menokenkou.work (Japanese), index of tricks for the whole series: <https://menokenkou.work/yugiura/>
- Duel Monsters title codes: <https://kakusi.jp/?p=47595>, <https://siwaayu.hatenablog.com/entry/2019/03/27/091319>
- Duel Monsters 4 numbers: <https://www.imasaragame.com/yugioh4/en/pass0.html>
- Dark Duel Stories: <https://almarsguides.com/retro/walkthroughs/gbc/games/yugiohdarkduelstories/misc/lists/special-codes/>, <https://www.cyberly.org/game-cheats/game-boy-color-gbc/yu-gi-oh-dark-duel-stories.html>, <https://www.chaptercheats.com/cheats/gameboycolor/6084/yugioh-dark-duel-stories-cheat-codes>
- The Eternal Duelist Soul: <https://www.chaptercheats.com/cheats/gameboyadvance/5150/yugioh-the-eternal-duelist-soul-cheat-codes>
- The Sacred Cards: <https://www.chaptercheats.com/cheats/gameboyadvance/10621/yugioh-the-sacred-cards-cheat-codes>
- Reshef of Destruction: <http://gamescheatsbank.blogspot.com/2018/01/cheats-for-reshef-of-destruction-for-gba.html>
- Destiny Board Traveler: <https://www.cheatbook.de/cfiles/yugiohdestinyboardtravelergameboyadvance.htm>, <https://planetcheats.net/cheat20700.html>, <https://uw.netlify.app/details/gba/731>
- 7 Trials to Glory: <https://uw.netlify.app/details/gba/737> and, for the shop glitch, <https://tasvideos.org/5393S> and <https://tasvideos.org/5577S>
- Worldwide Edition: <https://tasvideos.org/9783S>; card numbers for the collection's version: <https://nichegamer.com/yu-gi-oh-early-days-collection-yugioh-worldwide-edition-stairway-to-the-destined-duel-passwords/>

**Read only as a search-result extract** (the pages refuse automated readers): Yugipedia, for free passwords and Mokuba's five losses in *Worldwide Edition* and the ante bug in *The Sacred Cards*; a Yugioh fan wiki, for the link-trade trick; and a CheatCC page, for the *Dungeon Dice Monsters* restart. All are tagged [Reported].

**Corrections to the earlier version of this guide**

- It said monsters need no tribute "in the first three games". *Dark Duel Stories*, the third Game Boy card game, does require tributes; the first two do not.
- It described the rock-paper-scissors advantage as belonging to monster *types*. It belongs to **alignments**, and *Duel Monsters* does not have it.
- It dated all fourteen games 1998–2004 and listed Japanese years only. The last overseas releases were in 2005, and the table now shows both.
- It listed X for both Confirm and Fast forward without comment. The shared key is real, and fast forward exists only in four games.
- It called passwords untested and general. Nine of the games take card numbers, with different prices, and two others (*Duel Monsters*, *Destiny Board Traveler*) have codes of their own.
- It gave each game a single line in section 5, and named no source outside the collection.

**Not established:** the default keyboard keys for Start, Select, L and R; the *Dungeon Dice Monsters* tournament list; the Monster World types of floors 2 and 4 in *Monster Capsule GB*; which numbers *7 Trials to Glory* accepts; whether enhancements affect achievements; and anything specific to the Switch release.

The companion trainer is described in [`YuGiOhEarlyDaysCollectionTrainer/README.md`](../YuGiOhEarlyDaysCollectionTrainer/README.md).
