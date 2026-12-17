# Yu-Gi-Oh! Early Days Collection — Clue Book & Strategy Guide

*Konami Digital Entertainment / Digital Eclipse, 2025 — fourteen Yu-Gi-Oh! games first released for the Game Boy, Game Boy Color and Game Boy Advance between 1998 and 2004 · Covers: the Steam release (app 3013550, build 18573736; `yugioh_early_days_collection.exe`, 3,287,552 bytes), cross-checked against the executable's ROM and enhancement tables, the menu scripts and cartridge images inside `assets.pie`, and live sessions of three of the games*

> **Spoiler levels.** This is a collection of card and board games, so there is little to spoil. Sections 1–4 explain how the collection and its games work; section 9 lists every built-in cheat.

## Contents

1. [The collection at a glance](#1-the-collection-at-a-glance)
2. [Getting started](#2-getting-started)
3. [Controls](#3-controls)
4. [How the games work](#4-how-the-games-work)
5. [Game-by-game guide](#5-game-by-game-guide)
6. [Maps](#6-maps)
7. [Reference tables](#7-reference-tables)
8. [Tips & strategy](#8-tips--strategy)
9. [Cheats & exploits (no trainer needed)](#9-cheats--exploits-no-trainer-needed)
10. [Sources](#10-sources)

**Where facts come from.** The list of games, regions and netplay builds is the executable's own ROM table (77 ids). The enhancement list is the collection's own menu script. Card counts, starting values and the save layout were read from the cartridge images and from the running games. Statements about how individual games *play* that could not be checked that way are tagged **[Reported]**.

---

## 1. The collection at a glance

- **What it is:** one Windows program that runs fourteen handheld Yu-Gi-Oh! games in emulation (SameBoy for the Game Boy titles, mGBA for the Game Boy Advance ones), with save states, rewind, screen filters, scanned manuals and an "Enhancements" menu of built-in cheats.
- **Regions:** most games ship in several versions — the Japanese original plus English and, for many, French, Italian, German and Spanish. Each version keeps its own save.
- **Online play:** three games have netplay builds — *Duel Monsters 4*, *Dungeon Dice Monsters* and *World Championship Tournament 2004*.

| # | Game | Year | System | Versions |
|---|---|---|---|---|
| 1 | Duel Monsters | 1998 | Game Boy | JP, EN, FR, IT, DE, ES |
| 2 | Duel Monsters II: Dark duel Stories | 1999 | Game Boy Color | JP, EN, FR, IT, DE, ES |
| 3 | Monster Capsule GB | 2000 | Game Boy Color | JP, EN, FR, IT, DE, ES |
| 4 | Dark Duel Stories (Duel Monsters III) | 2000 | Game Boy Color | JP, EN, FR, IT, DE, ES |
| 5 | Duel Monsters 4: Battle of Great Duelists | 2000 | Game Boy Color | Yugi, Kaiba and Joey decks × six languages; netplay |
| 6 | Dungeon Dice Monsters | 2001 | Game Boy Advance | US, EU, JP; netplay |
| 7 | The Eternal Duelist Soul (Duel Monsters 5 Expert 1) | 2001 | Game Boy Advance | US, JP |
| 8 | Duel Monsters 6: Expert 2 | 2001 | Game Boy Advance | JP |
| 9 | The Sacred Cards (Duel Monsters 7) | 2002 | Game Boy Advance | US, EU, JP |
| 10 | Reshef of Destruction (Duel Monsters 8) | 2003 | Game Boy Advance | US, EU, JP |
| 11 | Worldwide Edition: Stairway to the Destined Duel | 2003 | Game Boy Advance | US, EU, JP |
| 12 | World Championship Tournament 2004 | 2004 | Game Boy Advance | US, EU, JP; netplay |
| 13 | Destiny Board Traveler | 2004 | Game Boy Advance | US, JP |
| 14 | 7 Trials to Glory: World Championship Tournament 2005 | 2004 | Game Boy Advance | US, EU, JP |

### Running it today

Install from Steam and launch. On first run it opened in a 1280×720 window; display options are under **OPTIONS** on the main menu. Nothing else is needed — the cartridge images and both boot ROMs are inside `assets.pie`.

---

## 2. Getting started

- **Title screen → main menu.** Press **Enter**. The main menu is a carousel: **PLAY GAMES**, **ONLINE**, **OPTIONS**, **QUIT GAME**.
- **Game selector.** Left/Right walks the boxes in release order (*Duel Monsters 4*'s three decks have a box each). **Enter** plays, **Right Shift** switches version (region/language), **Backspace** opens that game's Enhancements, **Left Shift** deletes that version's save.
- **In a game.** **Esc** opens the pause menu: **Quit Game**, **Load Game** and **Save Game** (the collection's save states — separate from the game's own save), **Instruction Manual**, **Controls**, **Screen Size**, **Filter**.
- **The games save themselves** the way the cartridges did — a floppy-disk icon flashes at the lower right when one writes its battery save.
- **Pick a version before you start.** A save belongs to one version: starting the French ROM does not see the English ROM's progress.

Where to begin, if you have never played any of them:

- For the card game as it is played today, start with **The Eternal Duelist Soul** or **World Championship Tournament 2004**.
- For a story, **The Sacred Cards** — short, forgiving, and it explains its own (simplified) rules.
- **Duel Monsters** through **Duel Monsters 4** are the early Game Boy rule set — fast, strange, and best met in that order.

---

## 3. Controls

Defaults, as shown on the collection's own Controls screen (all can be remapped there):

| Action | Keyboard | Gamepad |
|---|---|---|
| D-pad | Arrow keys | D-pad |
| Confirm (A) | X | A |
| Back (B) | Z | B |
| Fast forward | X | A |
| Rewind | R | Left trigger |
| Game options (pause menu) | Esc | Right trigger |
| Selector: enhancements / switch version / delete save | Backspace / Right Shift / Left Shift | — |

Inside the games the buttons do what they did on the handheld: **A** confirms and advances text, **B** cancels. The Controls screen lists only the buttons the selected game uses; check it for Start and Select where a game needs them.

---

## 4. How the games work

The fourteen games fall into four families, and knowing which one you are in matters more than anything else.

**The Game Boy rule set — Duel Monsters, DM II, Dark Duel Stories, DM 4.** Not the card game you may know. A deck is 40 cards. Each card has a **cost**, a deck's total cost must fit your **deck capacity**, and capacity grows as you win. *Duel Monsters II* starts a new player at capacity 400 with a 40-card starter deck costing 352, and both players at 8000 life points. Cards you have never owned are listed as dashes in the trunk; winning duels is how you fill it. **[Reported]** Monsters are played without tribute in the first three games, and types hold rock-paper-scissors advantages over one another.

**The "Expert" rule set — Eternal Duelist Soul, DM 6, Worldwide Edition, WCT 2004, 7 Trials to Glory.** The real trading-card game rules of their day: tributes, spell and trap zones, a 40-to-60-card main deck plus a side deck, up to three copies of a card, 8000 life points. Progress is a matter of winning duels to earn booster packs. *The Eternal Duelist Soul*'s main menu is **Campaign, Link Battle, Deck Edit, Record, Calendar, Card Trading, Password**.

**The role-playing games — The Sacred Cards, Reshef of Destruction.** You walk a map, talk to people and duel them under simplified rules. Every card has a cost; a card can be used only if its cost is within your **duelist level**, and a deck only if its total cost is within your **deck capacity**. A new *Sacred Cards* game starts at capacity 1600, duelist level 72 and 500 in money. Both numbers rise as you win.

**The board games — Monster Capsule GB, Dungeon Dice Monsters, Destiny Board Traveler.** *Monster Capsule GB* is a capsule-monster strategy game whose consumables are Star Chips and P Capsules. *Dungeon Dice Monsters* is the dice-and-dungeon-path game from the series, with 202 dice to collect and money to buy them. *Destiny Board Traveler* is a four-player board game played with monster cards.

---

## 5. Game-by-game guide

Not walkthroughs — these games are ladders of opponents, and the way up is a better deck — but what each one asks of you.

- **Duel Monsters (1998).** 365 cards. A ladder of duelists; beat each several times to open the next tier. No deck capacity to manage here — only the trunk and the deck.
- **Duel Monsters II (1999).** 720 cards, deck capacity, and the trunk/deck/duel loop: build under capacity, duel, collect the card you win, repeat. The "Dark Stage" opponents are late-game extras the collection can unlock for you (§9).
- **Monster Capsule GB (2000).** Star Chips and P Capsules are the stock you manage; the collection can hold both at their maximum.
- **Dark Duel Stories (2000).** 800 cards. Adds card **construction** from parts, and **[Reported]** a password screen that accepts the eight-digit numbers printed on real cards.
- **Duel Monsters 4 (2000).** 900 cards across three versions; each version can normally *use* only part of the card list, which is what the collection's "Unlock card usage" enhancement lifts.
- **Dungeon Dice Monsters (2001).** Tournament brackets against the cast. Money buys dice.
- **The Eternal Duelist Soul (2001).** 820 cards (the last seven are specials: three rule cards, the three Egyptian Gods and a token). **[Reported]** Campaign opponents come in tiers, and booster packs open up as you beat them. The Japanese *Expert 1* is an earlier, different build with 928 card slots.
- **Duel Monsters 6: Expert 2 (2001).** Japan only; 1,111 card slots. The step between *Eternal Duelist Soul* and *Worldwide Edition*.
- **The Sacred Cards (2002).** Battle City as an RPG, 900 cards. Raise duelist level to use your stronger cards at all.
- **Reshef of Destruction (2003).** The sequel, 800 cards, and much harder. **[Reported]** Life points do not refill between duels unless you go home, and money and capacity come slowly.
- **Worldwide Edition (2003).** 1,082 card slots. **[Reported]** A city map of duelists, with Duel Points as currency.
- **World Championship Tournament 2004.** 1,139 card slots. **[Reported]** Pure duelling against a roster of opponents.
- **Destiny Board Traveler (2004).** Twelve characters, twelve maps, ten link-map types — all unlockable through the collection.
- **7 Trials to Glory (2004).** 1,000 card slots. **[Reported]** A week-by-week tournament calendar and a shop that takes DP.

---

## 6. Maps

There are none worth drawing: eleven of the fourteen are card games played on a fixed field. The three board games (*Monster Capsule GB*, *Dungeon Dice Monsters*, *Destiny Board Traveler*) and the two role-playing games do have boards and overworlds, but their map data was not decoded for this guide, and an invented map would be worse than none.

---

## 7. Reference tables

### Collections and starting values

Read from the cartridges and the running games.

| Game | Cards / dice | A new game starts with |
|---|---|---|
| Duel Monsters | 365 cards | 40-card deck |
| Duel Monsters II | 720 cards | deck capacity 400; deck cost 352; 8000 life points each |
| Dark Duel Stories | 800 cards | — |
| Duel Monsters 4 | 900 cards | — |
| Dungeon Dice Monsters | 202 dice | — |
| The Eternal Duelist Soul (US) | 820 cards | a 40-card starter deck (one of three), empty trunk, 8000 life points each |
| Duel Monsters 5 Expert 1 (JP) | 928 slots | — |
| Duel Monsters 6 Expert 2 | 1,111 slots | — |
| The Sacred Cards | 900 cards | deck capacity 1600, duelist level 72, money 500, 42 trunk cards |
| Reshef of Destruction | 800 cards | — |
| Worldwide Edition | 1,082 slots | — |
| WCT 2004 | 1,139 slots | — |
| 7 Trials to Glory | 1,000 slots | — |

### Where your saves are

`%APPDATA%\Yu-Gi-Oh! Early Days Collection\` holds one battery save per version played, named after the ROM (`gba_ygo_dm5_us.bsav`, `gbc_ygo_dm2_en.bsav`, …), plus `game_settings.json`. Steam Cloud syncs the folder.

### The Enhancements menu

See §9.1 for the full list.

---

## 8. Tips & strategy

- **Use rewind as a teaching tool.** **R** steps back through the last stretch of play. In games where one misplay loses a duel, replaying the turn teaches more than restarting.
- **Save states are separate from saves.** *Save Game* in the pause menu snapshots the whole machine; the game's own save is the battery file. Loading an old state also restores the game's own save area as it was, so do not load a state after progress you want to keep.
- **In the cost-based games, level before power.** In *The Sacred Cards* and *Reshef*, a strong card you cannot afford to field is dead weight. Build to your duelist level and capacity, not to the trunk.
- **In the Game Boy games, watch capacity.** The trunk header shows `deck cost / capacity`. A cheap, consistent deck under capacity beats an expensive one you cannot finish.
- **In the Expert games, three copies is the ceiling.** Nothing is gained from owning more than three of a card except trade fodder.
- **Keep one version.** Switching language starts a separate save.
- **[Reported]** In *Reshef of Destruction*, bank your winnings and go home to heal before a hard duel; the game is balanced around attrition.

---

## 9. Cheats & exploits (no trainer needed)

### 9.1 The Enhancements menu `[Verified — executable hook table + ui/games/enhancements.lua]`

On the game selector, highlight a game and press **Backspace**. Options apply when that game next creates or loads its save. The ones that change your collection — cards, dice, deck capacity, duelist level, unlocks — are, in the collection's own words, "applied to your current save file and can't be reverted"; the infinite-stock and character-select options are not. The complete list:

| Game | Enhancement | Choices |
|---|---|---|
| Duel Monsters | Unlock all cards | Off, 1–9 copies |
| Duel Monsters II | Unlock all cards · Max deck capacity · Dark Stage character | 1–9 · On · Yami Yugi, Yami Bakura, Shadi, Ishizu Ishtar |
| Monster Capsule GB | Infinite P Capsules · Infinite Star Chips | On |
| Dark Duel Stories | Unlock all cards · Max deck capacity · Dark Stage character | 1–9 · On · Yami Yugi, Yami Bakura, Nitemare, Shadi, Marik Ishtar |
| Duel Monsters 4 | Unlock all cards · Unlock card usage · Max deck capacity · Dark Stage character · Secret Stage character | 1–9 · On · On · four duelists per version · Yugi Gonbutori, Kaiser Umiuma |
| Dungeon Dice Monsters | Unlock all dice · Max money | 1, 9, 19 … 99 · On |
| The Eternal Duelist Soul | Unlock all cards | 1–9 |
| Duel Monsters 6 | Unlock all cards | 1–9 |
| The Sacred Cards | Unlock all cards · Max deck capacity · Max duelist level | 1–9 · On · On |
| Reshef of Destruction | Unlock all cards · Max deck capacity · Max duelist level | 1–9 · On · On |
| Worldwide Edition | Unlock all cards | 1–9 |
| WCT 2004 | Unlock all cards | 1–9 |
| Destiny Board Traveler | Unlock all characters · all link map types · all maps | On |
| 7 Trials to Glory | Unlock all cards | 1–9 |

What they write, where it is known: "Max deck capacity" sets 9999 in the Game Boy games, 65534 in *The Sacred Cards* and 65000 in *Reshef*; "Max duelist level" sets 9999; "Max money" sets 65535; the infinite chips and capsules are held at 99. "Unlock all cards" "adds all cards up to the specified number to your Trunk" — in practice the chosen number of each card *counting copies already in your decks*.

### 9.2 Rewind `[Verified — Controls screen]`

**R** runs the game backwards. Nothing stops you from rewinding a lost coin toss, a bad opening hand or a misplay.

### 9.3 Save states `[Verified — pause menu]`

**Esc → Save Game / Load Game** snapshot and restore the whole emulated machine. Save before a hard opponent and reload on a loss.

### 9.4 Card passwords `[Reported]`

Several of the games have a **Password** screen — *The Eternal Duelist Soul* shows it on its main menu — that accepts the eight-digit number printed in the corner of a real Yu-Gi-Oh! card. Which cards a game accepts, and what it requires of you first, varies by game and was not tested here.

### 9.5 Save and file tricks `[Verified — files observed]`

- **Back up a save** by copying its `.bsav` out of `%APPDATA%\Yu-Gi-Oh! Early Days Collection\` while the collection is closed. Steam Cloud will otherwise keep only the newest.
- **Start over** with **Left Shift** on the game selector, which deletes that version's save.
- **Run two playthroughs** of one game by using two versions (say, the US and European ROMs): each has its own file.

---

## 10. Sources

- **Primary:** `yugioh_early_days_collection.exe` (Steam build 18573736, SHA-256 `d4894093ef00a2d33dfec39a3d2d803aa16da4d3eef3acf1859c2bf06f988419`) — the 77-entry ROM table at RVA `0x249E60` and the enhancement handlers it names; `assets.pie` — `ui/games/enhancements.lua` and the 71 cartridge images.
- **Live sessions** of *The Eternal Duelist Soul* (US), *Duel Monsters II* (EN) and *The Sacred Cards* (US), for menus, starting values, the trunk screens and the Controls screen.
- **Published RAM maps and cheat codes** (Data Crystal; libretro-database; Almar's Guides) for the life-point and currency addresses the trainer tags as reported.
- General knowledge of the individual games' rules and campaigns, tagged **[Reported]** wherever it was not checked against the above.

The companion trainer is in [`YuGiOhEarlyDaysCollectionTrainer/`](../YuGiOhEarlyDaysCollectionTrainer/); its reverse-engineering notes are in [`docs/ReverseEngineering.md`](../YuGiOhEarlyDaysCollectionTrainer/docs/ReverseEngineering.md).
