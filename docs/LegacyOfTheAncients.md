# Legacy of the Ancients — Clue Book & Strategy Guide

*Quest Software / Electronic Arts, 1987 (IBM PC version © 1987–1989) · Covers: IBM PC DOS version (EA installer dated 1989, "IBM version by Al DeYoung") run from a hard-disk install under DOSBox*

> **Spoiler levels.** Sections 1–4 are spoiler-light. Section 5 (Walkthrough) and the maps are full spoilers.

**How facts are marked in this guide.** Much of what circulates about this game was written for the Commodore 64 version, so every non-obvious claim says where it comes from:

- **[Game]** — read directly out of the PC version's own files (message text in `TWNDR.EXE`, `CASDR.EXE`, `DUN.EXE`, `OUT.EXE`, `MUS.EXE`, the gambling and training programs, the museum message file `MUSMSG.TXT`, the fortune-teller file `TWNMSG.TXT`, and the name tables in `LEGACY.DAT`/`OUTDAT.DAT`/`TOWN*.BSV`).
- **[Manual]** — the original EA manual (Apple/C64 text, which the PC version follows).
- **[Cyberly]** — Perry Eidelbus's walkthrough (posted on comp.sys.cbm, so probably written against the C64 version).
- **[CRPGA]** — The CRPG Addict's three 2010 posts (his winning run was the DOS version).
- **[Scorpia]** — Scorpia's review in *Computer Gaming World* #43 (January 1988), written from the Apple II/C64 versions; it doubles as a hint sheet.
- **[VGMaps]** — the *Legacy of the Ancients* atlas on VGMaps: 17 maps ripped from the C64 version by "George s", with coins and key items labelled.

Where sources disagree, the guide says so; where only one source exists, treat the detail as "probably right, check in your game".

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

**Premise.** You are a poor peasant on the planet **Tarmalon**. By the roadside you find a dead man clutching a large leather scroll, with a gold band on his wrist and two green coins nearby. You take all three — and find yourself in front of the **Galactic Museum**, one of many museums built across the galaxy by a vanished race, the **Ancients** [Game: opening text]. The gold armband carries a recorded message from the dead man, a museum agent: the scroll is the **Wizards' Compendium**, an evil artifact made long ago by Tarmalon's wizards. It cannot be burned or cut; you must find a way to render its magic harmless before it destroys the world [Game: `MUSMSG.TXT`; Manual].

**Win condition.** Recover the Compendium from the warlord who ends up holding it, neutralise it with the **four guard jewels**, and bring it back to the museum. The Caretaker then awards you the **Galactic Medal of Honor** and puts the Compendium on display, flanked by the jewels [Game: `MUSMSG.TXT`, `CELDRV.EXE` ending text].

**What kind of game.** A single-character, menu-driven fantasy RPG from the team behind *Questron*, built on an updated version of that engine:

- **Top-down** overland map, towns and castles; **first-person** museum and dungeons.
- **No experience points.** Your **level** (1 to 10) is raised only by the museum **Caretaker** as you complete quests and view exhibits; hit points rise only when your level does [Manual; CRPGA; Cyberly; Scorpia].
- Attributes rise through **mini-games** (training schools, Stones of Wisdom), exhibits, and special encounters.
- **Coins are keys.** Each museum exhibit needs a jeweled coin of the right kind; exhibits give items, gold, clues, stat boosts and **gateways** to distant places [Manual]. The exhibits come in coin **sets** that open in order — jade, then topaz, then amethyst and sapphire, and so on — and you must view every exhibit in a set before the next kind of coin starts turning up [Scorpia].
- Money matters a great deal: spells are consumed when cast and must be re-bought, and healing herbs are expensive.

**Version notes.**

| Version | Notes |
|---|---|
| Apple II, Commodore 64 | Original 1987 releases. The C64 version is the one most fans remember and most web hints were written for. |
| IBM PC (DOS) | Covered here. Title screen says © 1987–1989 Quest Software; installer/configurator © 1989 EA. Compiled Microsoft BASIC, split into separate programs for menu, overland, towns, castles, dungeons, museum, gambling and training [Game]. CGA graphics (Home of the Underdogs calls it "the best CGA RPG ever made"). |
| Sequel | *The Legend of Blacksilver* (1988), set on Bantross — one of the world names on the copy-protection wheel. Never ported to the PC. |

### Running it today

The game is not sold on GOG or Steam. A DOS hard-disk install looks like this:

- `LEGACY.BAT` simply runs `MENU`; start the game from its own directory, because every module loads the shared run-time `LEGLIB.EXE` and stops with "Cannot find file in PATH" if it is not reachable [Game].
- `CONFIGUR.EXE` only sets up disk drives (hard disk, 360K or 720K floppies). There are no graphics or difficulty options in it [Game].
- The main menu offers *play a game*, *simple instructions*, *game credits* and a **sound on/off** toggle [Game].
- Characters live in **`CHAR.DAT`** in the game directory — one 3,444-byte file holding up to **eight** characters [Game; Manual]. Back it up (see §9.3).
- DOSBox defaults work. The arcade-style training school and the Flip-Flop timer run in real time, so very high cycle settings can make them harder; if a mini-game feels too fast, try lowering cycles (Ctrl+F11) — an untested suggestion, not a documented feature.

**Copy protection — the museum access code.** Every time you enter the museum from the countryside, the game shows a **World**, a **Stone** and a **Ring** number and asks for a numeric access code read off the code wheel (the "obsidian code-disk" of the story) [Manual; Game: `OUT.EXE` prompt "Enter museum access code"]. If you do not have the wheel, see the answer key in §9.3.

---

## 2. Getting started

### Creating a character

1. From the main menu choose **1. play a game**, then **2. start a new game** [Game].
2. Type a name of **up to 14 letters** [Game]. That is all — there are no races, classes or rolled stats.
3. You start with all five characteristics at **15**, **200 hit points**, **level 1**, bare hands, flimsy hide armour, the leather scroll, the gold armband and **two jade coins** [Manual; Game: opening and ending text].

Other menu options: **restart a game** (continue a saved character) and **erase a character**. With eight characters on file, you must erase one before starting another [Game].

### The five characteristics

| Characteristic | Effect (manual) | How it is raised |
|---|---|---|
| Strength | More damage in combat | Surviving the Knight's Test and similar trials; the Wizard of Arovyn will not talk to you until it is high enough [Game; Cyberly] |
| Endurance | Less damage taken when hit | **Armor training** schools in Grand Ledge and Thompson Crossing; Wizard of Potions [Scorpia; Cyberly] |
| Dexterity | Hit more often, dodge more | **Weapons training** schools in Alanville and Laingsburg; Wizard of Potions [Scorpia; Cyberly] |
| Intelligence | Spells succeed more often (low INT makes attacks "fizzle") | Stones of Wisdom [Manual; Game; Cyberly] |
| Charm | Lower prices from merchants [Manual; Scorpia] | Returning the Tulip (+10), Casandra's gift (+15) [Game] |

There is no "build" to choose: everyone plays the same character. What matters is the **order** in which you raise things. Intelligence pays off first (every spell you buy works more often), then Endurance and Dexterity for the long fights.

### The first hour

1. **Explore the museum** you start in. Read the plaques; the Caretaker greets you and tells you to explore [Game].
2. **Spend your jade coins.** There are **three** jade exhibits and you start with two coins [Scorpia; VGMaps]:
   - *Art of Weaponry* gives you a stone **knife**, and on a later visit the bladed **staff of sacrifice** — both yours to keep [Game; CRPGA].
   - *Thornberry* is a gateway to the town of Thornberry and gives you some gold for the trip [Game; Scorpia].
   - The *Flower Fountain* pays you gold in return for a promise to find its stolen Tulip [Game; Scorpia].

   Buy a third jade coin from a merchant. Town merchants offer coins at random, and you only learn which kind after paying; jade coins are offered early [Scorpia].
3. **Find the town services** (see §4.4): buy food first — one "day" of food feeds you for one day of travel on foot [Game].
4. **Earn a stake.** Food-store keepers offer **mail delivery** jobs (about 100 gold per letter, per CRPGA); blackjack is the steadiest early income (§9.2).
5. **Bank your gold.** You can deposit at any branch and withdraw at any other, and gold in the bank survives your death [Manual; Game: fortune "Keep money in the bank in case of death"].
6. **Avoid** Ocean Sprayfish, Sea Swallows, Desert Scrabblers and Mountain Rock Beetles early on [Manual].
7. Buy **Magic Flame** and **Firebolt** spells as soon as you can afford a stack of each — magic is "your most powerful weapon" [Manual].

---

## 3. Controls

### Movement

| Key | Museum and dungeons (first-person) | Everywhere else (top-down) |
|---|---|---|
| Up arrow | Walk forward | North |
| Down arrow | Walk backward | South |
| Left / Right arrow | Turn in place | West / East |

The same arrow keys answer any "which direction?" prompt [Game: in-game instructions]. (The Apple/C64 manual's `RETURN < > /` layout does not apply to the PC.)

### Commands

Press the **first letter** of a command, or highlight it with the arrows and press **Return**. The last command you used stays highlighted, so **Return repeats it** — handy for `F`ight [Game]. Numbered menus take the number key.

| Key | Command | What it does |
|---|---|---|
| A | Armor | Put on a piece of armour you carry |
| C | Climb | Climb up or down holes in dungeons |
| D | Disembark | Leave your raft and walk |
| E | End | Stop and offer to **save**. Only available in the **wilderness and dungeons** [Manual; Game] |
| F | Fight | Attack an adjacent opponent, or the first target in line with a ready bow; in towns and castles you give a direction |
| G | Gamespeed | How long messages stay on screen (1 = fastest) |
| H | Hold | Choose the inventory item (not weapon/armour) you hold ready to Use |
| I | Inventory | Characteristics, gear, spells, items, days elapsed. Also a convenient **pause** [Manual] |
| L | Leave | Leave a town without walking out — not possible once you have been **discovered** attacking or robbing [Manual] |
| M | Magic | Cast a purchased spell (each cast uses one up) |
| O | Open | Open doors, chests, boxes |
| P | Pass | Do nothing for a turn |
| R | Rob | Steal gold or goods from a merchant |
| S | Speak | Talk to the person beside you (all trading happens this way) |
| T | Take | Pick up an item within reach |
| U | Use | Use the held item |
| W | Weapon | Ready a weapon |
| X | Xamine | Wilderness: terrain, food use and travel speed. Dungeons: reveals hidden traps. Castles: describes what you see [Manual] |

### What "Use" does with each item

The game gives each item its own verb [Game: `LEGACY.DAT`]:

| Item | Verb | Item | Verb |
|---|---|---|---|
| Gold armband | Twist | Tulip | Smell |
| Climbing gear | Ready | Compass | Look at |
| Healing herbs | Eat | Magic ice | Throw |
| Iron / Copper / Brass / Stone key | Use | Scepter | Tap |
| Magic seeds | Eat | Guard jewel | Use |
| Mail | Read | Compendium | Read |
| Crown | Use | | |

---

## 4. How the game works

### 4.1 Levels and hit points

- Levels come only from the **Caretaker**. When you have done enough, entering the museum shows "THE CARETAKER WANTS TO SEE YOU!" and he raises your level [Game].
- The trigger is the museum exhibits. Once you have viewed **all the exhibits of one coin type** and left, the Caretaker asks to see you on your return [Cyberly PC hint; Scorpia: "viewing exhibits is part of the level advancement scheme"].
- **View every exhibit, including the Tapestry.** Scorpia warns that the Tapestry looks useless but must still be activated, because skipping it stalls your advancement. It costs an amethyst coin, the same kind you want for Stones of Wisdom.
- Approximate milestones from the walkthroughs: about level 3 by the Pirates' Lair (CRPGA); **level 7** before the diamond coin becomes available [Scorpia; Cyberly]; **level 10** as the final reward [Scorpia; Cyberly].
- Your hit-point ceiling grows only with level [Manual; Scorpia]; Cyberly reports 3,000 hit points at level 10. No source gives the figures for the levels in between.
- **Death is not the end**: "THE POWERS OF THE MUSEUM RESURRECT YOU FROM THE GRAVE!!" [Game]. CRPGA found you come back with full hit points but very little food and gold — another reason to keep money in the bank.

### 4.2 Combat

- Combat is turn-based: `F`ight an adjacent foe (or `F`ight with a ready bow along a line), or move away to try to disengage [Manual; Game].
- **Weapon type matters.** "A specific type of weapon is most effective against some creatures, so carry several different weapons" [Manual]. Fortune tellers sell these clues (§7.8): bladed staff vs **Maston Leaper** and **Neural Cloud**, club vs **Slash Nettle**, flail vs **Sea Swallow** [Game].
- **Equipment breaks.** Some monsters destroy gear: Knuckles breaks your weapon ("KNUCKLES BROKE YOUR …") and something in the dungeons eats armour ("THE … ATE YOUR …"); CRPGA lost plate mail to a Giant Slug [Game; CRPGA]. Carry spares.
- Some creatures **drain characteristics** — an "ENDURANCE DRAIN" message exists in the dungeon module — or suppress magic [Manual; Game]. Which dungeon monster drains Endurance is not confirmed.
- Many creatures can be **eaten**: after a kill the game may offer the flesh as food, but you can "GROW SICK FROM SOMETHING YOU ATE" and lose hit points [Game].
- **Guards** in towns and castles are tough. Use walls and narrow spots so they attack one at a time, and keep a short escape route [Manual].

### 4.3 Magic

Six spells, bought at magic shops and consumed when cast [Manual; Game]. In-game names in brackets.

| Spell | Where usable | Effect |
|---|---|---|
| Magic Flame | Everywhere | Ranged attack on one target; good against weaker monsters and guards |
| Firebolt | Everywhere | Stronger ranged attack on one target |
| Befuddle [Befuddle spell] | Dungeons only | Confuses and disables a target for 25–35 turns; can backfire ("THE SPELL BACKFIRES!") |
| Psycho Strength [Psyco strength] | Dungeons only | Superhuman strength for 20–30 attacks |
| Kill Flash | Dungeons only | Kills what you are fighting and many nearby monsters |
| Seek [Seek spell] | Wilderness only | Teleports you to the museum's front doors |

- Low Intelligence makes spells fail ("ATTACK FIZZLES") [Game; Cyberly]. Cyberly aims for **INT ≈ 30** before the dungeons.
- **Carrying limits:** up to 100 each of Magic Flame and Firebolt and **20 Kill Flash** [Scorpia]; Cyberly also bought 100 Flames. CRPGA (DOS) gives 99 per spell, so the PC limit may be 99.
- Flame/Firebolt hit roughly ten times harder than the best weapon (CRPGA). Cyberly (C64) paid 19 and 38 gold each in Mazelton. PC prices vary by town and are unconfirmed.
- **Spells are for dungeons.** Combat is spell-oriented in the dungeons and weapon-oriented everywhere else, and spells work less well in the castles [Scorpia].
- Magic shops label spells as "GENERAL PURPOSE", "DUNGEON USE ONLY" and "OUTSIDE USE ONLY" [Game].

### 4.4 Money

Gold comes from gambling, monster hoards, robbing, mail delivery, museum exhibits and the deep levels of castles and dungeons [Manual]. Prices and services differ from town to town, so note which towns are cheapest for what. Check new-equipment prices before selling surplus gear [Scorpia].

| Service | How it works |
|---|---|
| Bank | Deposit anywhere, withdraw anywhere. Deposited gold **earns interest** (CRPGA; Cyberly PC hint) and **survives death** [Manual; Game] |
| Lending association | One loan at a time; you may borrow up to a limit and owe it back **in 120 days**. Partial payment buys **14 more days**. Miss the deadline and the lender comes after you ("YOU OWE ME MONEY!") [Manual; Game] |
| Food store | Food sold by the "day" (one day of travel on foot); the price varies by store and there is a maximum purchase. Keepers also offer **mail-delivery** jobs: deliver to the named town for a reward [Game] |
| Weapons / Armor shops | Buy and sell at fixed prices; better stock appears as the game goes on [Manual] |
| Buy-back shop | Buys used weapons and armour. You **name your price** and haggle: "TOO HIGH!", "MY LATEST OFFER", "FINAL OFFER!!!" [Game]. "Buyback shops pay nicely once you learn to negotiate" [Game: fortune] |
| General store | Rafts and climbing gear [Manual] |
| House of healing | Wound care (restores hit points for a fee) and **healing herbs** — only after you have done a special task in the museum (eat the Juton fruit, §5.3) [Manual; Game] |
| Magic shop | The six spells |
| Fortune teller | Rumours and clues for a fee [Manual; Game] |
| Gambling hall | Blackjack and Flip-Flop [Manual; Game] |
| Training school | 50 gold per session [Game] |

People in towns, and travellers met outdoors, also sell **museum coins** ("WANT A MUSEUM COIN FOR …") [Game]; "Carry gold — merchants might sell you museum coins" [Game: fortune]. Outdoor travellers may sell **food**, **hit-point potions** and second-hand to "magnificent" weapons and armour [Game; CRPGA]. **Farmers, Striders and Pixies** are never hostile and always have something for sale; others, such as Eaton Warriors, may trade one time and attack the next. What you buy is not always worth the price [Scorpia].

### 4.5 Crime and jail

- `R`ob takes gold or goods from a merchant. If no one sees, you can `L`eave town at once; if you are **discovered**, the guards come and you must walk out the hard way [Manual; Game].
- Banks and mints can be robbed ("YOU FIND … BAGS OF GOLD!") but are heavily guarded — "Only the powerful should attempt to rob a bank or mint" [Manual; Game].
- If the guards overwhelm you, you wake up **in jail**. The jailer lets you out for a price — all your gold if need be, a 100-gold loan taken "in your name" from the lender, or your gear [Game].
- Wikipedia notes that guards remember a crime until you reach another town.

### 4.6 Travel

- **Terrain** (shown by `X`amine): grasslands, forest, swamp, desert, mountain foothills, mountains, water, mixed terrain — each with its own travel speed and food use [Game].
- **Mountains** need **climbing gear**. **Water** needs a **raft**, which must stay in the water. Sailing into stormy water warns you, then swamps and sinks the raft [Game]. The open ocean is too rough for normal travel; the fortress across the sea is reached by Pegasus (§5.10).
- **Wandering creatures** approach on the overland map. You can try to `S`peak to travellers (Farmers, Bandits, Pixies, Striders, Eaton Warriors, Huggyns), who may trade or talk instead of fighting [Manual; Game].
- A **compass** item tells you your bearings ("YOUR COMPASS IS WORKING") [Game].

### 4.7 The museum

- The museum is a first-person maze of corridors, knobless doors and pulsing display cases; map it as you go, or use the VGMaps museum map (§6) [Manual; Game]. No monsters roam it [Scorpia].
- Insert the right coin to view an exhibit. You can re-read a plaque, and some exhibits can be re-used [Game].
- Exits are doors to the outside and **gateway exhibits** that send you to a specific place (Thornberry, the Pirates' Lair, Armak, the Four Jewel Dungeon, and by Pegasus to the fortress) [Game].
- "Don't hoard your coins. Use them to view exhibits whenever possible" [Manual].

### 4.8 Dungeons and castles

- **24 dungeon levels** in all, across three dungeons; the deeper, the better the loot [Manual]. Dungeons are first-person, have no automap, and should be mapped on paper.
- Traps: poison gas vents, floor holes, slime splotches, trip wires, ceiling holes and **booby-trapped chests**; "YOU FALL THROUGH A HIDDEN HOLE" drops you a level. `X`amine reports "HIDDEN OBJECTS DETECTED!!!" [Game].
- All three dungeons are **eight levels** deep [Scorpia; CRPGA].
- Chests and boxes hold gold, hit-point boosts, items and coins [Game; Cyberly]. Some boxes are trapped and explode, and there is no way to tell them apart [Scorpia; Game].
- A trap you have revealed with `X`amine stays visible until you leave the dungeon, and you can then walk past it safely [Scorpia].
- **Castles** (Kelfor Castle and the warlord's fortress) are top-down, two-level buildings full of guards, secret passages, locked doors and traps [Game; Manual].
- "Revisit castles and dungeons to pick up more gold and gain access to new areas" [Manual]. Castle chests **do not refill**: a looted chest stays looted, so Kelfor Castle is not an endless money source [Scorpia].

### 4.9 Mini-games

**Blackjack** (gambling halls) [Game: `GMB1.EXE` house rules]:

- Aces count 1 or 11; dealer stands on **17 or more**.
- A **natural blackjack pays double**.
- **Five cards without going over 21 wins** automatically.
- Ties are a push. Bet 0 to quit.
- Win too much and "You broke the bank! The house is closed" — and the guards may come after you [Game; Manual].

**Flip-Flop** (gambling halls) [Game: `GMB2.EXE` instructions]:

- A ball drops through a field of bumpers: **light-blue bumpers bounce it left, violet bumpers bounce it right**, and the bumpers flip back and forth.
- You bet, then pick a bucket (1–6) before the timer runs out. If time runs out, the game drops the ball as if you chose **bucket 6**.
- Payoffs: **buckets 1–2 pay even money, 3–4 pay double, 5–6 pay five times** the bet, plus a **colour bonus** if you also name the right colour.
- **Practice drops are free**, and you can repeat the instructions.

**Stones of Wisdom** (museum exhibit; raises or lowers **Intelligence**) [Game: `STDRV.EXE`; Manual]:

- Liar's dice: you and the dealer each roll five hidden dice, then take turns bidding on how many of a face are showing **between you both**.
- A higher bid is the same count of a higher face (two 4s beats two 3s) or more dice of any face (four 1s beats three 6s).
- Either player may **challenge**. If the bid holds, the bidder wins; if not, the challenger wins. The loser gives up a die and bids first next game; the last player with dice wins the match.
- Intelligence changes at the end of each match. Each extra match costs **50 gold**.
- The game insists "the dealer plays a fair game — he can't see your dice". (Cyberly felt otherwise.)

**Training school** (towns; 50 gold a session) [Game: `SDEFENDR.EXE`]:

- There are four schools and two courses [Scorpia]. **Weapons training** raises **Dexterity** — you shoot the fireballs — at Alanville ("The Academy") and Laingsburg ("Prairie School"). **Armor training** raises **Endurance** — you block the fireballs with a shield, which is slightly easier — at Grand Ledge ("The One Room School") and Thompson Crossing ("Combatorium"). The PC program's own list pairs Armor/Endurance/"Block" and Weapon/Dexterity/"Shoot" [Game], and the school names come from the PC town files.
- You stand in an arena while magic fireballs come at you from all sides. The arrow keys turn you; **either Shift key fires**, and can be held down for repeat fire.
- A session ends after you are **hit five times**. There are **seven levels** (waves of fireballs).
- Your rating can move the stat **up or down**: a poor session can cost you points [Game; Scorpia]. Sessions start at a higher level as the stat rises, so you will eventually hit your own reflex ceiling. Stop there, and save before each visit [Scorpia].
- A free briefing and **practice** rounds are offered first.

---

## 5. Walkthrough

> Full spoilers from here on. The order below follows the plot as the game's own messages lay it out, with routes and numbers from the two complete walkthroughs. Cyberly's author warns that in some games the Caretaker's scepter/crown request never triggered for him; if you seem stuck, keep using exhibits, exploring, and revisiting the Caretaker.

### 5.1 Prologue and the jade exhibits

1. The intro ends at the museum's archway. Inside, the armband's recorded voice gives you the mission, and the Caretaker welcomes you [Game].
2. **The three jade exhibits** (you start with two coins; buy the third from a merchant) [Scorpia; VGMaps]:
   - **Art of Weaponry** → stone knife, then the bladed **staff of sacrifice** ("actually bladed for combat") [Game].
   - **A Typical Town of Tarmalon** → gateway to **Thornberry**, a merchant town split by a stone wall into rich and poor halves, plus gold for the trip [Game; CRPGA].
   - **Enchanted Flower Fountain** → the fountain stopped when a tulip was taken from its gardens. The museum offers to help find it and pays you gold toward the search [Game; Scorpia]. Bring the **Tulip** back later (§5.4) for **Charm +10** [Game]. Cyberly's text says +15; the game's own message says +10.
3. Explore the main continent's towns. Pick up rumours from fortune tellers (§7.8) — they are the game's built-in hint system.

### 5.2 Building a bankroll

- Cyberly recommends a stake of at least **5,000 gold** before attacking Kelfor Castle, mostly for spells: about 100 Flames and 100 Firebolts plus at least ten healing herbs.
- Income sources, best first (§9.2): **blackjack** (keep deposits flowing to the bank), the **Native Currency** and **Flower Fountain** exhibits, monster hoards, mail delivery.
- Upgrade weapons and armour as better stock appears, and carry spares of several weapon types.
- **Expect to lose the Compendium.** At some point in the wilderness you are "AMBUSHED BY BANDITS", knocked out, and wake to find "THE COMPENDIUM IS GONE". A voice tells you "IT WAS INEVITABLE. KEEP TO YOUR QUEST." This is scripted [Game]. Over the following visits the Caretaker traces it to the black market and then to a **warlord** in a fortress across the sea [Game].

### 5.3 Topaz exhibits: herbs, gold and the Pirates' Lair

Once all three jade exhibits are done, topaz coins start turning up. The topaz set is **Herb of Life**, **Native Currency** and **Pirate Treasure** [Scorpia; VGMaps; Cyberly].

- **Herb of Life** — a **Juton bush**. Eat the fruit ("YOU FEEL A TINGLING SENSATION") [Game]. Afterwards the houses of healing will sell you **healing herbs** ("YOU'RE READY FOR HERBS!"); before that they refuse [Game; Manual: "You may only purchase healing herbs once you have accomplished a special task in the Museum"]. Cyberly opened this with his first topaz coin.
- **Native Currency** — the museum's currency room: "You are welcome to a sample" [Game]; "a nice chunk of cash" [Scorpia]. Cyberly: 700–1,500 gold per topaz coin.
- **Pirate Treasure** — the first of the three dungeons (§5.5) [Scorpia].

### 5.4 The Caretaker's request and Kelfor Castle, first visit

**The request.** When you are strong enough, the Caretaker asks you to find the stolen **jeweled Crown and Scepter of Mancella**. Accept ("HELP SEARCH") and he gives you the **Iron key** [Game].

**Reaching the castle.** Baron Kelfor's castle stands on an island in the major inland lake (Tapestry exhibit) [Game]. Buy a raft and sail there; Cyberly calls it "the castle near Alanville" (the VGMaps world map puts Alanville on the lake's south shore), and CRPGA confirms you need a boat.

**Inside** (first visit) [Cyberly unless marked]:

1. The guards leave you alone **until you open a chest**; then they swarm (CRPGA saw the same). Open the **upper-left chest first** — it holds the **Stone key**. Kill guards with Flame (adjacent) and Firebolt (two squares away).
2. The Stone key opens a door on the left: **Casandra the Temptress** — "A lovely young woman stands behind a counter. Magic fills the air." She lets you visit her magical room **once** and offers a choice of **Gold +5,000** or **Charm +15** [Game]. The same scene tells you the castle has many secret passageways, one of which starts **between two flower gardens** [Game].
3. The chests hold roughly 6,000 gold in all, and a locked room near the exit has a chest with about 1,200 more.
4. On the right side are **two secret passages**, marked by breaks in the double wall lines. The top one leads to the **Tulip** in a chest ("Behind the castle gardens lies a special flower" [Game: fortune]). The bottom one leads to a locked door and a plant bearing **Magic seeds** ("IT BEARS SEVERAL SEEDS") [Game]. You can take five later.
5. **Magic seeds** make you **invisible** in the castle ("In the right places, magic seeds make you invisible" [Game: fortune]). Eat one to slip out past the guards.

Labels on the VGMaps C64 map of the ground floor: Stone key (upper left), Casandra (left), Sceptor [sic] (left, below Casandra), Tulip (top right, behind the gardens), "3 seeds" (right) and a **topaz coin** (bottom left). The map says three seeds where Cyberly says five.

The manual's checkpoint: "You have mastered the first part of the castle when you have collected two keys, magic seeds, magic ice, and have seen 'The Temptress.'"

### 5.5 The Scepter and the Crown

- **Scepter** — in a locked room on the castle's ground floor. Cyberly: the door is in the middle of a passage along the **far-left edge**; kill the guards inside, open the chests for the **Scepter** and gold, and eat a seed to escape without a fight. Back at the museum the Caretaker says the Crown "is stored far away from the castle, deep underground" [Game].
- **Crown** — at the bottom of the **Pirates' Lair**. If you find the Crown first, the Caretaker tells you the Scepter "is hidden somewhere on this continent" [Game].

**The Pirates' Lair.**

- The *Pirate Treasure / Pirate's Lair* exhibit (topaz coin) sends you to the largest island of the **Three Sisters**, a chain of islands at the bottom-left of the world map, and promises "a priceless SAPPHIRE" at the bottom [Game]. That island holds the town of **Eagle Hollow** and a museum entrance; the dungeon cave is on a small island to the west, so buy a raft in Eagle Hollow and sail west [Game: fortune; Cyberly; VGMaps].
- The dungeon is **15 × 15** with a **sapphire coin** at the bottom [Manual; Scorpia], eight levels deep [CRPGA; Scorpia; substack review].
- On the bottom level: "YOU FIND A JEWELLED CROWN!!" [Game]. CRPGA came out with more than 10,000 gold.
- Prepare first: dungeon spells, herbs, food, and **spare weapons and armour** (dungeon monsters break and eat them) [Cyberly; CRPGA]. You only find hit points and gold on the way, rarely gear [Cyberly].
- `X`amine every corridor for traps [CRPGA].
- Cyberly reports **+15 Strength** on climbing out.

**Reward.** With both treasures returned, the Caretaker gives you **Magic ice** — "It may help you someday. It works best inside" [Game]. Throw it to freeze nearby water ("WATER FROZEN") [Game].

### 5.6 Stones of Wisdom and the inner museum

- **Amethyst exhibits: Stones of Wisdom and the Tapestry** [Scorpia; VGMaps; Cyberly]. View the Tapestry even though it tells you little — it counts toward your next level [Scorpia]. Kelfor Castle's upper level has an amethyst coin (VGMaps); otherwise buy them from merchants.
- **Stones of Wisdom** — play until your Intelligence is around 30 before the hard dungeons. Each extra match is 50 gold, so bring about 1,000 [Cyberly; Game]. See §8 for bidding odds.
- **Sapphire exhibits: Lost Displays and The Test** [Scorpia; VGMaps; Cyberly]. The **sapphire coin** opens **Lost Displays**: the sealed inner section of the museum, closed long ago because its exhibits were too dangerous ("Museum insurance rates were skyrocketing!") [Game].

### 5.7 Test for Knights (Armak)

- The exhibit drops you at **the very bottom of the catacombs of Armak**; "the way out lies far above". Survivors "emerge virtually unbeatable in battle" [Game].
- Getting out returns you to the museum automatically [Scorpia].
- **Difficulty — sources conflict.** Cyberly used a second sapphire coin here and found it the **easiest** of the three trials, because you only climb up; Scorpia calls it "a tough one … a mean one". Cyberly got **+10 Strength** on getting out. The game prints a Strength bonus when you climb out of a dungeon ("YOU CLIMB OUT OF THE DUNGEON." / "STRENGTH: +") [Game].
- One fortune teller warns "You can't climb up the knight's dungeon. STAY AWAY!" [Game]. Cyberly took it as a warning about difficulty, not a fact.
- Cyberly waited for a **bow** and **plate mail** before attempting it. Bows let you fight castle guards at range.

### 5.8 Kelfor Castle, second level

1. **Get to the upper level.** "Use magic ice and magic seeds to reach the castle's second level" [Manual]. Cyberly: throw the ice at the **river north of the castle** to freeze it ("ICE GLISTENS BENEATH YOU" [Game]).
2. The **private level** ("PRIVATE LEVEL!") is hostile from the first step; a bow helps [Game; Cyberly].
3. **The spiral room.** "You must master the spiral room" [Game: fortune]. "If the spiral disappears when you walk on it, try again while watching your step closely" [Manual]. Cyberly found the **Brass key** by walking the spiral.
4. **The gas trap.** "There's a path around the castle gas trap" [Game: fortune]; "look for a hidden way through" [Manual]. Cyberly: the secret passage is marked by a sparkle in a room corner. Walking into it means "GAS FILLS THE ROOM… YOU FALL ASLEEP" [Game].
5. The **Copper key** is harder to find; Cyberly says it unlocks the **turquoise coin**.
6. **The Wizard of Potions** (behind a locked door) sells a potion for **2,500 gold** and tells you to "CHECK YOUR ATTRIBUTES" [Game]. Cyberly got Dexterity raised to 36 and Endurance +5.
7. Eat a seed before going back downstairs so the ground-floor guards cannot catch you [Cyberly].

Labels on the VGMaps C64 map of the upper level: Copper key (top left), a spiral-patterned room just below it, Brass key and a **topaz coin** (lower left), an **amethyst coin** (right), the Wizard of Potions and the **turquoise coin** (bottom right). Guards on the private level attack on sight; the fortune tellers' hints (seeds, the gas-trap bypass) are the way round them [Scorpia].

### 5.9 The Guardians of the Scroll

1. **Guardian exhibit** (turquoise coin): a wax figure of the **Wizard of Arovyn**, one of the thirteen great wizards, imprisoned deep in Kelfor Castle. "Only the password **'guardians'** will open his door" [Game: `MUSMSG.TXT`]. "Learn the password to the castle wizard's quarters"; "The castle wizards know many answers" [Game: fortunes].
2. Go back to the castle and speak at his door with the password. If your **Strength** is too low he will not confide in you: "SEE ME WHEN YOUR STRENGTH HAS GROWN" [Game]. Do the Knight's Test (§5.7) first.
3. He puts a **magic mark on your forearm** ("ONLY GUARDIANS CAN SEE IT") and sends you to find the **Guardians of the Scroll**, who "are in many towns" — speak only to those with the secret mark [Game].
4. The Guardians are the **healers** ("Healers are more than they seem. Bide your time." [Game: fortune]). A healer who sees your mark says "A DISTANT HEALER AWAITS YOU" [Game].
5. The one you need is in **Eagle Hollow**, the only town on the pirate islands [Cyberly names it; CRPGA describes "a town out on the pirate islands" after visiting every other town; VGMaps' Pirate Isles map shows Eagle Hollow as the islands' one town]. Its shops are pirate-themed, and its healer is "The Surgery" [Game: town data].
6. She welcomes you to the secret society, explains that **four jewels at the bottom of a terrible dungeon** are the only thing that can stop the Compendium, and gives you a **ruby coin** [Game].

> **Sequencing bug (reported).** A commenter on CRPGA (2024) says that rushing the main quest can leave you at level 5 at the point where you should be receiving the ruby coin, so the coin can be missed. If the healer will not give you the coin, go back to the museum and complete outstanding exhibits and Caretaker visits first.

### 5.10 The Four Jewel Dungeon

- The **Four Jewels** exhibit (ruby coin) is the gateway to "Tarmalon's most dangerous dungeon": the museum never charted it, and "nobody has yet emerged alive" [Game].
- Eight levels [CRPGA; Scorpia]. The four jewels are scattered around the bottom level: "YOU FIND A LARGE PULSATING JEWEL!!" [Game; Scorpia]. Reaching the lowest level "has a trick or two to it", so map it accurately [Scorpia].
- **Difficulty — sources conflict, two to one.** Cyberly calls it the **hardest** dungeon and used about 80 Kill Flashes; Scorpia rates it "just as nasty as The Test"; CRPGA found it "actually quite easy". Go in with plenty of Kill Flash, herbs and spare gear.
- Meanwhile the warlord's raids escalate: the Caretaker reports a merchant in **Big Rapids** killed by marauders from across the sea, **Laingsburg** under attack, and the **healer in Holy Point** missing [Game]. Don't count on Holy Point's healer late in the game.
- When you return, the Guardians report: "WE HAVE LOCATED THE COMPENDIUM! … IN A FORTRESS FAR ACROSS THE SEA", and warn that the warlord can now use it against you [Game]. Cyberly was promoted to level 7 around here, and the diamond coin only becomes available at level 7 [Scorpia].

### 5.11 Pegasus

- **Flight of Fancy** exhibit (diamond coin): PEGASUS, a winged horse found frozen to a cliff near the museum [Game]. The diamond coin appears only once you reach **level 7** [Scorpia]; after that it is easy to find in the towns [Cyberly].
- When the time is right "the ice covering PEGASUS cracks apart!" and the horse lowers a wing for you to `C`limb on [Game]. CRPGA had to thaw him first. "One day you will travel high above the sea"; "You can trust the winged horse" [Game: fortunes].
- **Before you fly**, stock up fully: food, all your herbs (40 is the maximum, CRPGA), a full spell load. Make a backup save (§9.3).

### 5.12 The warlord's fortress

1. **Captured.** You are gassed on arrival and wake **in a jail cell** without your weapons and armour [Cyberly; CRPGA; Game: "GAS FILLS THE ROOM… YOU FALL ASLEEP" / "YOU'RE IN A JAIL. YOU SEE A GUARD. HE MAY BE WITHIN HEARING DISTANCE."].
2. **Escape.** `S`peak to get the guard's attention ("SHUT YER TRAP OR I'LL REACH THROUGH AND BOP YOU!"). He walks over, you surprise and kill him, and take a **rod** from the body that unlocks the cell door [Game].
3. **Disguise and re-arm.** A box nearby holds **guard armour** ("YOU PUT ON ARMOR") [Game]; Cyberly calls it yellow guard armour. In disguise, guards may greet you as a soldier or merely eye you warily [Game: "GREETINGS SOLDIER", "THE GUARDS EYE YOU WARILY"]. CRPGA found an axe and plate mail nearby.
4. **Fight through.** Fortress guards are tougher than Kelfor's, fight in groups and resist spells — expect melee [Cyberly; CRPGA; Scorpia]. Scorpia says each guard keeps to an **assigned area** and will not leave it, so you cannot lure them to a choke point. The upside is that you can back off, eat herbs, and return (Cyberly instead describes patrols). Cyberly eats herbs whenever hit points drop near 200.
5. **The warlord** appears at the wall: "YOU FOOL! YOU CAN'T STOP ME!" Sonic magic freezes you while he threatens the "SPELL OF DEATH" on all life outside the fortress [Game].
6. **The Compendium** sits on a scroll stand ("THE COMPENDIUM IS THERE!") [Game]. It attacks you directly, draining hit points and **destroying your healing herbs** (CRPGA). Use the four **Guard jewels** on it to neutralise it, then take it [Cyberly].
7. **Kill the warlord.** Cyberly saw blows of about 150 damage from him; Scorpia found him "not quite so bad as the guards".
8. **Run.** "SECURITY ALERT… OUR LEADER HAS BEEN KILLED… EXPLOSIVE CHARGES SET. SELF-DESTRUCTION IN 5 MINUTES!" Get out before "THE FORTRESS EXPLODES BEHIND YOU!" [Game]. Don't leave the Compendium behind — the game checks ("YOU FORGOT THE …") [Game]. **The way you came in is not the way out**: only one exit stays open, and there are guards in it [Scorpia]. CRPGA notes that the guard-filled way out took him far longer than five real minutes.

### 5.13 Ending

- Take the Compendium home. A Guardian healer met on the way congratulates you ("TAKE THE COMPENDIUM TO THE MUSEUM! OUR WORLD IS SAFE ONCE AGAIN!"), and the game has Pegasus set you down at the museum [Game].
- The Caretaker awards the **Galactic Medal of Honor** and opens a new display: the Compendium, guarded night and day by the four jewels [Game]. A short recap of your deeds plays, ending with the hint that "the adventure awaits" on other planets [Game].
- You are raised to **level 10** [Scorpia; Cyberly — 3,000 hit points]. **Save before viewing the final display**: once the game is finished you cannot do anything more with the character, including saving it [Scorpia]. Cyberly likewise suggests exploring the countryside at full power first.

---

## 6. Maps

**No maps are embedded for this game.** This repository has no decoded map data for *Legacy of the Ancients*: the trainer does not read the town, castle, dungeon or overland map files. Rather than draw geometry, this section points to an external atlas with a stated origin, summarises what it shows, and adds the geography the game itself states.

### External map atlas (VGMaps, C64 version)

VGMaps hosts 17 maps of the game, **ripped from the Commodore 64 version** and credited to "George s" (<https://vgmaps.com/Atlas/C64/index.htm#L>). They have not been checked against the PC data files. The PC port uses the same towns, exhibits, castle keys and dungeons, so the layouts are probably the same, but treat them as a strong guide rather than a PC-verified map.

| Map | Link |
|---|---|
| World of Tarmalon (main continent) | <https://vgmaps.com/Atlas/C64/LegacyOfTheAncients-WorldOfTarmalon.png> |
| Pirate Isles | <https://vgmaps.com/Atlas/C64/LegacyOfTheAncients-PirateIsles.png> |
| Museum (exhibits labelled with the coin each needs) | <https://vgmaps.com/Atlas/C64/LegacyOfTheAncients-Museum.png> |
| Castle Kelfor (both levels, keys and coins labelled) | <https://vgmaps.com/Atlas/C64/LegacyOfTheAncients-CastleKelfor.png> |
| Warlord's Fortress | <https://vgmaps.com/Atlas/C64/LegacyOfTheAncients-WarlordsFortress.png> |
| The 12 towns | `LegacyOfTheAncients-TownOf<Name>.png` in the same folder (e.g. `TownOfAlanville`, `TownOfEagleHollow`) |

The atlas has no dungeon maps. Scorpia found the dungeons "not especially difficult in terms of mapping", except for a trick or two in the Four Jewel Dungeon.

**What the C64 world map shows** (directions only):

- The **museum** is on the north-east coast, with **Holy Point** to its north.
- **Isle City** is on the east coast, despite its name.
- **Laingsburg**, **Thompson Crossing** and **Merchant Square** lie across the north and middle of the continent; **Mazelton** and **Thornberry** are in the west.
- **Kelfor Castle** stands on a small island in the large central lake, with **Alanville** on the lake's southern shore.
- **Big Rapids** is in the south-west, **Grand Ledge** in the south and **Cobbleton** in the south-east.
- **Eagle Hollow** is not on the main continent. It is on the largest of the **Pirate Isles**, a separate map, together with a museum entrance; the pirates' **dungeon cave** is on a small island far to the west.

### World layout (from the game's own text)

- **The Tapestry exhibit** is "the only remaining world map made by Tarmalon natives". It says [Game]:
  - The **museum** is in the north-east of the main continent.
  - **Baron Kelfor's castle** is on an island in the major inland lake.
  - The **Three Sisters** islands, with the large pirates' lair, lie near the bottom left.
- The **pirates' cave** is west of **Eagle Hollow** [Game: fortune].
- **Pegasus** was found frozen to a high cliff near the museum [Game].
- The **warlord's fortress** is "far across the sea" and very hard to reach [Game] — by Pegasus.
- The 12 towns: Isle City, Cobbleton, Alanville, Grand Ledge, Big Rapids, Thornberry, Mazelton, Thompson Crossing, Merchant Square, Laingsburg, Holy Point, Eagle Hollow [Game]. Their positions are given by the VGMaps maps above.

### What to map yourself

| Area | Known size / structure | Notes |
|---|---|---|
| Museum | First-person maze | "Large and complex; you will find it useful to map it" [Manual]; VGMaps map available |
| Pirates' Lair | 15 × 15 per level, 8 levels | Sapphire coin and Crown at the bottom [Manual; CRPGA; Scorpia] |
| Armak (Test for Knights) | 8 levels; start at the bottom, climb out | Exit returns you to the museum [Game; Scorpia] |
| Four Jewel Dungeon | 8 levels | Jewels scattered over the bottom level; tricky route down [CRPGA; Scorpia] |
| Kelfor Castle | Two levels: ground floor and private upper level | Secret passages; spiral room; gas trap [Game; Manual]; VGMaps map available |
| Warlord's fortress | Two map files | Jail, guard posts, scroll stand, self-destruct escape [Game]; VGMaps map available |

The three dungeons add up to the manual's "24 dungeon levels".

---

## 7. Reference

### 7.1 Weapons and armour

Names and order from the game's tables [Game: `LEGACY.DAT`]. Every weapon and armour comes in five qualities: **Shoddy, Fair, Good, Great, Superb** [Game].

| Weapons | Notes |
|---|---|
| Bare hands | Starting weapon |
| Knife | Stone knife from the Art of Weaponry exhibit |
| Leaded club | Club the Slash Nettle [Game: fortune] |
| Bladed staff | Staff of sacrifice from the Art of Weaponry exhibit; the only thing the Maston Leaper fears; neutralises the Neural Cloud [Game] |
| Flail | Flail the Sea Swallow [Game: fortune] |
| War hammer | |
| Bow & arrow | Ranged: hits the first target in the line of fire [Manual]. Cyberly found it invaluable against castle guards |
| Broadaxe | |
| Compound bow | Ranged |

| Armour | |
|---|---|
| Studded hide | |
| Ring mail | |
| Double mail | |
| Plated mail | |
| Mythan plate | |

Better stock appears in shops as the game progresses [Manual]. Prices vary by town, and damage/protection values are not published.

### 7.2 Items

Game order [Game: `LEGACY.DAT`]:

| Item | Purpose |
|---|---|
| Gold armband | The dead agent's bracelet; with the code-disk it is your pass into the museum, and it plays his recorded message [Game] |
| Climbing gear | Lets you cross mountains [Game; Manual] |
| Healing herbs | Restore hit points in the field. Sold by healers after the Juton fruit; at most 40 carried (CRPGA). The Compendium destroys herbs in the final fight |
| Iron key | From the Caretaker when you accept the Crown/Scepter quest [Game] |
| Copper key | Kelfor Castle, upper level, top left (VGMaps); leads to the turquoise coin [Cyberly] |
| Brass key | Kelfor Castle, upper level, near the spiral [Cyberly; VGMaps] |
| Stone key | Kelfor Castle, upper-left chest; opens Casandra's door [Cyberly] |
| Magic seeds | Eat for invisibility in the castle [Game; Cyberly; CRPGA] |
| Mail | Letters to deliver for gold [Game] |
| Tulip | Return to the Flower Fountain exhibit: Charm +10 [Game] |
| Compass | Shows direction; found in a dungeon ("YOU FIND A COMPASS!") [Game] |
| Magic ice | From the Caretaker for the Crown and Scepter; freezes nearby water [Game] |
| Scepter | Mancella's scepter, Kelfor Castle [Game] |
| Guard jewel | Four needed; bottom of the Four Jewel Dungeon [Game] |
| Compendium | The evil scroll |
| Crown | Mancella's crown, bottom of the Pirates' Lair [Game] |

**Transport:** a **raft** from general stores [Manual]; **Pegasus** for the final journey.

### 7.3 Museum coins

The coin-to-exhibit column is **[Verified]**: Scorpia's review and the VGMaps museum map agree on every exhibit, and Cyberly agrees wherever he names a coin. Both describe the Apple/C64 versions.

| Coin | Where from | What it opens |
|---|---|---|
| Jade | Two at the start [Game; Manual]; more from merchants, early [Scorpia] | Art of Weaponry; Thornberry; Flower Fountain |
| Topaz | Merchants [Scorpia]; Kelfor Castle has one on each level (VGMaps) | Herb of Life; Native Currency; Pirate Treasure |
| Amethyst | Merchants [Scorpia]; Kelfor Castle upper level (VGMaps) | Stones of Wisdom; Tapestry |
| Sapphire | Bottom of the Pirates' Lair [Manual; Game; Scorpia]; Cyberly used a second one | Lost Displays (inner museum); The Test / Test for Knights |
| Turquoise | Kelfor Castle upper level, behind the copper-key door [Cyberly; VGMaps] | The Guardian (Wizard of Arovyn) |
| Ruby | The Guardian healer in Eagle Hollow [Game; Cyberly; CRPGA] | Four Jewels |
| Diamond | Merchants in the towns, once you are **level 7** [Scorpia; Cyberly] | Flight of Fancy (Pegasus) |

Town merchants offer coins at random, and you only find out which kind after buying [Scorpia]. Coins also turn up as monster loot [Scorpia; Wikipedia]. The *Welcome*, *Information* and *Ancient Artifact* displays carry no coin label on the VGMaps map.

### 7.4 Museum exhibits

| Exhibit | Coin | What happens |
|---|---|---|
| Welcome to the Famed Tarmalon Museum | — | Introduction: use coins, don't feed the natives |
| The Ancient Art of Weaponry | Jade | Stone knife; later the bladed staff of sacrifice |
| Thornberry — A Typical Town of Tarmalon | Jade | Gateway to Thornberry, plus travelling gold |
| The Enchanted Flower Fountain | Jade | Tulip quest; gold while you search; Charm +10 on return |
| The Herb of Life | Topaz | Juton bush — eat the fruit to unlock healing herbs |
| Native Currency | Topaz | Gold from the currency room |
| The Pirate Treasure / The Pirate's Lair | Topaz | Pirate history; gateway to the largest Three Sisters island |
| Stones of Wisdom | Amethyst | Liar's-dice Intelligence game (50 gold per extra match) |
| Tapestry | Amethyst | World map in words (§6). Little practical use, but **must be viewed** for level advancement [Scorpia] |
| Lost Displays | Sapphire | Opens the dangerous inner section |
| Test for Knights ("The Test") | Sapphire | Gateway to the bottom of Armak |
| Guardian | Turquoise | Wizard of Arovyn wax figure; password "guardians" |
| Four Jewels | Ruby | Gateway to the Four Jewel Dungeon |
| Flight of Fancy (Pegasus) | Diamond | Pegasus |
| Information | — | Not documented |
| Ancient Artifact | — | At the end the Caretaker asks you to look at it and return |

Coins per Scorpia and VGMaps (see §7.3); plaque titles from the PC museum program [Game: `MUS.EXE`]; contents from the museum message file [Game: `MUSMSG.TXT`].

### 7.5 Spells

See the table in §4.3.

### 7.6 Monsters

**Wilderness — 32 kinds** (game order) [Game: `OUTDAT.DAT`]. The manual says six kinds of travelling creature may talk if approached politely, and the other wilderness monsters live in a single terrain type each.

| # | Creature | Notes |
|---|---|---|
| 1 | Pixie | Traveller — never hostile, always sells something [Manual; Scorpia] |
| 2 | Strider | Traveller — never hostile, always sells something [Manual; Scorpia] |
| 3 | Farmer | Traveller — never hostile, always sells something [Manual; Scorpia]; CRPGA bought a museum coin from one |
| 4 | Eaton Warrior | Traveller — may sell (shoddy goods sold as excellent) or attack [Manual; Scorpia] |
| 5 | Bandit | Traveller — may talk; CRPGA bought food from one |
| 6 | Shadow Wisp | |
| 7 | Huggyn | Traveller — may talk [Manual] |
| 8 | Sprayfish | Ocean. **Very dangerous early** [Manual] |
| 9 | Wave Skimmer | |
| 10 | Sea Swallow | Ocean. **Very dangerous early** [Manual]; vulnerable to the flail [Game] |
| 11 | Giant Mantaray | |
| 12 | Wind Stalker | |
| 13 | Scorpod | |
| 14 | Bone Dweller | |
| 15 | Practon Piercer | |
| 16 | Carrion Mangler | |
| 17 | Ventro Flailer | |
| 18 | Stinging Rakish | |
| 19 | Blistopod | |
| 20 | Pit Striker | |
| 21 | Slash Nettle | Club it to death [Game] |
| 22 | Venom Floater | |
| 23 | Pulp Crawler | |
| 24 | Thrust Creeper | |
| 25 | Slime Wierd | (game spelling) |
| 26 | Scrabbler | Desert. **Very dangerous early** [Manual] |
| 27 | Neural Cloud | Use the bladed staff [Game] |
| 28 | Churler | |
| 29 | Rock Beetle | Mountains. **Very dangerous early** [Manual] |
| 30 | Mammoth Screecher | |
| 31 | Mime Ghoul | |
| 32 | Maston Leaper | Fears only the bladed staff [Game] |

**Dungeon — 12 kinds**, listed by the game in three groups of four [Game: `DUN.EXE`]. Which group belongs to which dungeon or depth is not documented.

| Group | Creatures | Known abilities |
|---|---|---|
| 1 | Nerve Streaker, Gnasher Turtle, Tendro Snapper, Night Stalker | |
| 2 | Grappler, Knuckles, Dangler, Mr Potato | **Knuckles breaks your weapon** [Game; CRPGA] |
| 3 | Raker Brute, Blue Lion, Giant Slug, Slime Wart | **Giant Slug dissolves armour** (CRPGA) |

Dungeon monsters appear nowhere else, and some break weapons, eat armour or reduce attribute points [Scorpia]. One drains Endurance [Game message; CRPGA] — which one is unconfirmed. Monsters may "stalk" you or ambush you from the side or behind [Game].

### 7.7 Towns and their shops

Shop signs as stored in each town's data file [Game: `TOWN0`–`TOWNB.BSV`]. Services are only guessed from the names where the name is unambiguous; banks, lenders and some gambling halls have no named sign.

| Town | Shop signs | Notes |
|---|---|---|
| Isle City | Water Snacks, Fluid Motion, Ice Tough, Liquid Illusions, Sail Away, Captain Greed's | Island town |
| Cobbleton | Urban Crunch, Street Shop, City Steel, The Gentle Touch, Honest Abe's, Shady Sarah's, Den O' Delight | |
| Alanville | Yum Yum's, Giant Mart, Slew 'n Slay, Discount Spells, If It Floats, Health Guardians, The Academy, Double-Bucks | South shore of Kelfor's lake (VGMaps); **weapons school** (Dexterity) [Scorpia]; Cyberly's favourite blackjack town (dealer and bank close together) |
| Grand Ledge | Country Fresh, Family Arms, Home Made, Backwoods Spells, Country Herbs, Easy Al's, The One Room School, The Huckster | **Armor school** (Endurance) [Scorpia] |
| Big Rapids | Bertha's Buns, Al's Arms, Anthony's Armor, Hubert's House of Hex, Floyd's Floataway, Soothing Touch, Felicia's Fortunes, Ed's Easy Money | A merchant here is killed in the warlord's raids [Game] |
| Thornberry | Soup Kitchen, The Weapons Club, Poor Man's Armor, Earl's Used Boats, Pedro's, The Cloudy Crystal, The Lucky Winner | Jade-coin gateway town; split by a wall into rich and poor halves [Game] |
| Mazelton | Nibbles & Bits, Man O' Steel, The Body Shop, Razzle Dazzle, Feels So Good, Sincere Secrets | Cyberly: cheapest magic, but no bank |
| Thompson Crossing | Tasty Treat, Hit Me Hurt Me, Heavy Metal, Humble Chuck's, Combatorium, Johnny's Jubilee | **Armor school** (Endurance) [Scorpia]; Cyberly's other recommended blackjack town |
| Merchant Square | Union Foods, Whips & Chains, Lacy's Leather, Wicked Spells, Sadie's Sooth House, Trick or Treat | |
| Laingsburg | Ern's Fairly Decent Grocery, General Weapons, Refurbished Armor, Barber's Bloodletting, Prairie School | **Weapons school** (Dexterity) [Scorpia]; attacked during the warlord's raids [Game] |
| Holy Point | Food for Thought, Saintly Swords, Armageddon Armor, Miracle Magic, Sail Sales, Holy Healers, Bizarre Bazaar, Prophet for Profit, Ye Holy Rollers | Its healer goes missing late in the game [Game] |
| Eagle Hollow | Last Chance, Pirate's Treasure, Captain's Shop, Deadly's, Treasure Cove, The Surgery | The only town on the Pirate Isles (VGMaps); the Guardian healer with the ruby coin [Cyberly; CRPGA] |

### 7.8 Fortune-teller rumours

Every rumour the fortune tellers can give [Game: `TWNMSG.TXT`], grouped by topic and lightly abridged. Most are straight clues; at least one is a scare.

| Topic | Rumours |
|---|---|
| Money | Buy-back shops pay well once you learn to negotiate. · "I see you playing flip-flop and winning a fortune!" (Scorpia calls the C64 blackjack version of this line "the old con job") · The lender gives money at good rates. · Keep money in the bank in case of death. · Many guards protect the mints — it's worth the fight. · Carry gold: merchants might sell you museum coins. |
| Museum | The path to greatness lies through the museum. · Visit ALL the museum displays. · Have you visited each museum display? |
| Herbs and healers | Healers can help you after you find the Juton bush. · You need herbs to succeed in dungeons. · Healers are more than they seem — bide your time. |
| Gear and skills | Carry climbing gear. · Go back to school, you can learn more. · Learn to lie and you'll master the Stones of Wisdom. |
| Monsters | Club the slash nettle. · Flail the sea swallow. · The Maston Leaper fears only a bladed staff. · Use the bladed staff to neutralise the Neural Cloud. |
| Places | The pirate's cave is west of Eagle Hollow. · You can't climb up the knight's dungeon — STAY AWAY! (Cyberly found it the easiest trial; Scorpia found it tough.) |
| Kelfor Castle | Castle doors require four different keys. · Behind the castle gardens lies a special flower. · In the right places, magic seeds make you invisible. · Hidden passageways line the castle — look carefully! · You must master the spiral room. · There's a path around the castle gas trap. · Speak to the temptress in the castle. · The castle wizards know many answers. · Learn the password to the castle wizard's quarters. · Talk to the guardians of the scroll. |
| The quest | Only the 4 jewels can thwart the evil compendium. · One day you will travel high above the sea. · You can trust the winged horse. · The warlord's agents are everywhere — an evil warlord's man was here asking about you. |

### 7.9 Characters you will meet

| Who | Where | Role |
|---|---|---|
| The Caretaker | Museum | From the planet Thagan. Gives quests, keys and levels, reports news [Game; Manual] |
| Casandra the Temptress | Kelfor Castle | One-time gift: Gold +5,000 or Charm +15 [Game] |
| Wizard of Potions | Kelfor Castle, upper level | Stat potion for 2,500 gold [Game] |
| Wizard of Arovyn | Kelfor Castle, behind the password door | Marks you for the Guardians once your Strength is high enough [Game] |
| Guardians of the Scroll | Healers in many towns | Secret society; one gives the ruby coin [Game] |
| The warlord | Fortress across the sea | Final enemy |

---

## 8. Tips & strategy

**Priorities.**

- **Money first, then Intelligence.** A big spell stock is the difference between a castle raid that works and one that kills you, and spells only work if your Intelligence is decent. Bank gold before every risky trip.
- **Carry a weapon of every type you can afford**, plus spare armour for dungeons. Knuckles and the armour-eaters will strip you otherwise.
- **Herbs are your potions.** Eat the Juton fruit as soon as you can open the Herb of Life exhibit.
- **See the Caretaker on every museum visit.** Some of his news only appears if you re-examine his display straight away (Cyberly).
- **View every exhibit in each coin set, Tapestry included.** Levels — and the next kind of coin — depend on it [Scorpia].
- **Save spells for dungeons.** Fight with weapons outdoors and in castles, where spells are less effective [Scorpia].

**Combat.**

- Use Magic Flame on guards next to you and Firebolt on those two squares away (Cyberly).
- In towns and castles, fight from doorways and corridors so guards come one at a time [Manual].
- In dungeons, `X`amine before stepping into each new corridor; climb back up before you run out of spells (CRPGA).

**Stones of Wisdom — bidding odds.** This is simple probability, not a sourced tip. The dealer has five dice you cannot see, and the game states he cannot see yours. For any face, his dice contain on average 5/6 ≈ 0.83 of it.

| Dealer has at least… of a given face | Chance |
|---|---|
| 1 | 60 % |
| 2 | 20 % |
| 3 | 3.5 % |

So a bid of "(your own count + 1) of a face" is a little better than even, and "(your count + 2)" is a long shot worth challenging. "Learn to lie" [Game] — bidding on a face you do not hold makes the dealer over-reach.

**Blackjack.** Because naturals pay double and five cards under 21 always win, play is more favourable than casino blackjack (CRPGA estimated a 115 % return). Keep bets modest, bank winnings well before the table "breaks", and move between tables and towns (§9.2).

**Common mistakes.**

- Carrying all your gold into a fight — death keeps the bank balance and little else.
- Taking a raft into rough water: storms swamp and sink it [Game].
- Ignoring the 120-day loan deadline [Game].
- Quitting without saving: CRPGA lost a key run and had to redo it. Saving is only possible outside (wilderness or dungeon), via `E`nd.

---

## 9. Cheats & exploits (no trainer needed)

**Tags.** **[Verified]** = two independent sources, or the game's own files. **[Reported]** = a single source. Most web hints come from the C64/Apple versions; PC-specific confirmation is noted where it exists. A second research pass added Scorpia's 1988 *Computer Gaming World* review and the VGMaps atlas; GameFAQs, StrategyWiki, MobyGames and Lemon64 refused automated access and could not be checked.

### 9.1 Built-in cheat codes, debug modes and launch switches

- **No built-in cheat codes, debug menus or command-line switches are known for the PC version.** A text scan of every PC executable (`MENU`, `OUT`, `TWNDR`, `CASDR`, `DUN`, `MUS`, `GMB1`, `GMB2`, `STDRV`, `SDEFENDR`, `CELDRV`, `SAVER`, `CONFIGUR`) found no debug or cheat strings. `LEGACY.BAT` just runs `MENU`; `CONFIGUR.EXE` only configures disk drives [Game]. No cheat codes turned up in any web source checked (Cyberly's cheat page, CRPG Addict, Scorpia, Wikipedia, MyAbandonware comments).
- The only "switches" are the main-menu **sound** toggle and the in-game **Gamespeed** command (message duration, 1 = fastest) [Game; Manual].

### 9.2 Gameplay exploits and bugs

| Exploit | How | Tag |
|---|---|---|
| **Favourable blackjack** | Naturals pay double, five cards under 21 win automatically, dealer stands on 17 [Game]. CRPGA estimated a ~115 % return with modest bets; the manual says "smart play can tip the Blackjack odds in your favor". The best steady income in the game | **[Verified]** (game rules text + CRPGA + Manual) |
| **Blackjack pity gold** | If you lose everything at the table, the house says "Rotten luck. Here's five gold to tide you over." You can never be stuck at zero at a blackjack table | **[Verified]** (game text in `GMB1.EXE`; not tested in play) |
| **Avoiding "broke the bank"** | Winning too much closes the table and brings guards [Manual; Game]. CRPGA (DOS) saw this at about **2,000 gold won** at one table; Cyberly (C64) banks 2,000 whenever he reaches **2,500 on hand**, and recommends **Alanville** and **Thompson Crossing**, where dealer and bank are close. The two figures may measure different things (winnings vs. gold carried), so play safe: bank every ~1,500 and spread winnings across towns | Mechanic **[Verified]**; threshold **[Reported]** — two sources, different numbers, no third found |
| **Re-using a dealer** | A CRPGA commenter suggests leaving and returning to the same table and bank to win another ~2,000 — he had seen it work in the sequel and assumed it worked here. No other source mentions it | **[Reported]** (unconfirmed for this game) |
| **Flip-Flop practice** | Practice drops are free, and the bumper layout is on screen before you choose — "Flip Flop can be a gold mine for a player with a sharp eye" [Manual]. Outer buckets pay 5×; a timed-out choice counts as bucket 6 [Game]. Against it: Cyberly thought the odds poor, CRPGA found it too slow, and the fortune teller's "winning a fortune" line is, per Scorpia, a con | Mechanics **[Verified]** (game text + Manual); profitability **disputed** (Manual for, Cyberly against) |
| **Rob, then Leave** | Rob a merchant who is alone, then choose `L`eave from the menu before anyone notices. If you are not discovered, you exit town instantly. Bank the take | **[Verified]** (Manual: "attack merchants who are alone… be prepared to leave town fast" + Cyberly PC hint by Rusty Trimble) |
| **Bank interest** | Gold on deposit earns interest. The PC hint suggests depositing a bankroll and walking back and forth between neighbouring towns to let it grow. The rate is not documented | **[Verified]** that interest exists (CRPGA, DOS + Cyberly PC hint); rate unknown |
| **Fountain gold** | The Flower Fountain (a jade exhibit) pays gold for your promise to find the Tulip [Game; Scorpia]. Cyberly says it pays 100 **every** view until the Tulip is returned, so don't hurry to return it | Gold **[Verified]** (game text + Scorpia); repeat payments **[Reported]** (Cyberly only) |
| **Native Currency exhibit** | "You are welcome to a sample" [Game]; "a nice chunk of cash" [Scorpia]. Cyberly: 700–1,500 gold per topaz coin | Payout **[Verified]**; amount **[Reported]** (Cyberly; unconfirmed on PC) |
| **Casandra's gold** | One visit: take **Gold +5,000** if you need money, or **Charm +15** for better prices for the rest of the game | **[Verified]** (game text + Cyberly) |
| **Chests are the trigger** | On Kelfor Castle's ground floor the guards ignore you until you open a chest. Walk in, plan your route, open chests last, and leave by eating a magic seed (invisibility). (The upper, private level is hostile on sight) | **[Verified]** (Cyberly + CRPGA + Scorpia; seeds also in Manual and fortune text) |
| **No castle farming** | The flip side: castle chests do not refill, so you cannot loot Kelfor repeatedly for money | **[Reported]** (Scorpia) |
| **Cheap death** | The museum resurrects you with full hit points [Game; CRPGA]; only carried gold and food suffer. Keep everything in the bank and death costs little | **[Verified]** |
| **Free food** | Eat what you kill instead of buying food; occasional food poisoning costs a few hit points ("temporary indigestion", says Scorpia) | **[Verified]** (game text + CRPGA + Scorpia) |
| **Seek as a free ride home** | The Seek spell puts you at the museum's front doors from anywhere in the wilderness — use it instead of walking back with a full bag | **[Verified]** (Manual + game spell list) |
| **Knight's Test early** | Cyberly found the Armak trial (start at the bottom, climb out) the easiest of the three and worth +10 Strength, despite the fortune teller's "STAY AWAY!". Doing it before the castle's upper level also helps you meet the Wizard of Arovyn's Strength requirement [Game]. Scorpia, by contrast, calls The Test "a tough one … a mean one"; at least the exit drops you straight back at the museum | **[Reported]**, sources conflict on difficulty (Cyberly vs Scorpia) |
| **Caretaker never asks** | In some games the Caretaker's Crown/Scepter request reportedly never triggered (Cyberly and one of his readers). A likely cause, given Scorpia's account of the level scheme, is an exhibit left unviewed — check the Tapestry first | **[Reported]** bug (one source, two players) |
| **Missing ruby coin** | Rushing the main quest can leave you at level 5 when you should be getting the ruby coin, so you miss it (CRPGA commenter, 2024). No second report found | **[Reported]** bug |
| **Unavoidable ambush** | Don't waste effort guarding the Compendium: the bandit ambush that steals it is scripted and cannot be avoided | **[Verified]** (game text + Scorpia) |
| **Fortress guards stay put** | In the warlord's fortress each guard holds an assigned area, so you can retreat out of reach, eat herbs, and come back in | **[Reported]** (Scorpia; Cyberly describes the guards as patrolling) |
| **Level-gated diamond coin** | Merchants will not offer the diamond coin before level 7 — don't spend gold hunting for it early | **[Verified]** (Scorpia + Cyberly) |

### 9.3 Save and file tricks

- **Back up `CHAR.DAT`.** All eight character slots live in this one file in the game directory [Game]. Copy it before a castle raid, a dungeon descent, the Pegasus flight or a big blackjack session; copy it back (with the game closed) to roll back. This is the only way to "save-scum": the game itself keeps one save per character.
- **Save often — and only where you can.** `E`nd (wilderness and dungeons only) offers the save [Manual; Game]. CRPGA lost progress by quitting without saving.
- **Save before training and gambling.** A bad training session can lower Endurance or Dexterity, so Scorpia recommends saving before each arena visit and stopping once your score plateaus. A MyAbandonware commenter saved before the casino, bet heavily, and reloaded after losses. Either way, back up `CHAR.DAT` and restore it if the session goes badly. **[Reported]** (Scorpia; MyAbandonware user)
- **Save before the final exhibit.** Once you view it the game is over and the level-10 character cannot be saved or used again [Scorpia; Cyberly]. **[Verified]**
- **Clone a character.** Because the file holds eight slots, you can keep a "before" copy of `CHAR.DAT` and an "after" copy side by side and switch between them.
- **Gamespeed 1** makes messages fly by; raise it while learning a mini-game so you can read the results.
- **DOSBox speed.** The training school's fireballs and the Flip-Flop decision timer run in real time. If they feel too fast, lowering DOSBox cycles (Ctrl+F11) may slow them down. This is **untested** — it depends on whether the game times itself by CPU speed.
- **Museum access code (copy protection).** When asked, look up World + Stone + Ring on the code wheel. Without the wheel, use:
  - the **Project 64 transcription** of the wheel, `LACODE10.TXT` (Apple/C64 release), or
  - the **interactive code wheel** at oldgames.sk (listed for the C64), or
  - the C64 code-wheel tables on c64.krissz.hu, which add a useful tip: **type any leading zeros** — the code is refused without them.

  **How the wheel works.** The code depends only on the **difference between the stone's and the world's positions** on their rings, and on the ring number. The PC game's own name tables list the 24 worlds and 24 stones in exactly the wheel's circular order [Game: `OUTDAT.DAT`]. Number them as follows:

  | # | World | # | World | # | Stone | # | Stone |
  |---|---|---|---|---|---|---|---|
  | 0 | Afton | 12 | Zaryl | 0 | Agate | 12 | Aquamarine |
  | 1 | Archolon | 13 | Tarmalon | 1 | Bloodstone | 13 | Amethyst |
  | 2 | Bantross | 14 | Merrill | 2 | Moonstone | 14 | Topaz |
  | 3 | Plensars | 15 | Telgar | 3 | Onyx | 15 | Turquoise |
  | 4 | Mozariq | 16 | Trillaman | 4 | Lapis | 16 | Jade |
  | 5 | Camerun | 17 | Frandor | 5 | Chrysolite | 17 | Opal |
  | 6 | Pharsteln | 18 | Rogan | 6 | Coral | 18 | Sapphire |
  | 7 | Demtratzi | 19 | Thagan | 7 | Diamond | 19 | Garnet |
  | 8 | Estern | 20 | Lornar | 8 | Emerald | 20 | Carnelian |
  | 9 | Hilncrost | 21 | Arivus | 9 | Ruby | 21 | Jacinth |
  | 10 | Ignizt | 22 | Jalfron | 10 | Pearl | 22 | Beryl |
  | 11 | Sathaln | 23 | Glenmore | 11 | Brilliant | 23 | Chrysoprase |

  **Offset = (stone # − world #) mod 24.** For example, Estern (8) and Carnelian (20) give offset 12. Then read the row for that offset and the column for the ring. This is the transcription's "Afton" table re-indexed by offset. The transcription's worked example (Estern/Carnelian/Ring 7 = 33937) and c64.krissz.hu's separate example (Tarmalon/Opal/Ring 5 = 41629, offset 4) both check out.

  | Offset | Ring 1 | Ring 2 | Ring 3 | Ring 4 | Ring 5 | Ring 6 | Ring 7 | Ring 8 | Ring 9 |
  |---|---|---|---|---|---|---|---|---|---|
  | 0 | 634847 | 919358 | 919358 | 19358 | 70439 | 54434 | 54434 | 5372 | 1935 |
  | 1 | 917234 | 680193 | 917234 | 91723 | 03112 | 15439 | 61734 | 6173 | 9193 |
  | 2 | 019358 | 201259 | 806340 | 20125 | 20125 | 68019 | 36939 | 3693 | 3693 |
  | 3 | 600967 | 600967 | 698526 | 26945 | 69852 | 69852 | 63484 | 6348 | 0193 |
  | 4 | 992875 | 411900 | 411900 | 37385 | 41629 | 37385 | 37385 | 2694 | 3729 |
  | 5 | 764660 | 166484 | 287514 | 28751 | 15635 | 76466 | 15635 | 1563 | 8798 |
  | 6 | 643595 | 480240 | 556350 | 84458 | 84458 | 78810 | 02875 | 7881 | 7881 |
  | 7 | 182090 | 820903 | 820903 | 11980 | 51964 | 19647 | 36164 | 6217 | 3012 |
  | 8 | 829041 | 958617 | 958617 | 95861 | 83487 | 34873 | 35859 | 4049 | 6780 |
  | 9 | 014895 | 859037 | 859037 | 47780 | 88290 | 48431 | 04386 | 5501 | 0987 |
  | 10 | 537020 | 932352 | 758630 | 12523 | 25230 | 68923 | 50148 | 1862 | 1862 |
  | 11 | 617466 | 174668 | 118898 | 97319 | 45145 | 51458 | 36219 | 1504 | 5370 |
  | 12 | 741830 | 462129 | 621293 | 91733 | 49037 | 63393 | 33937 | 9496 | 3769 |
  | 13 | 000902 | 710754 | 865949 | 86594 | 16470 | 88145 | 64704 | 7470 | 8108 |
  | 14 | 206581 | 065813 | 704448 | 19805 | 98057 | 64881 | 73324 | 5075 | 9586 |
  | 15 | 175262 | 941732 | 145858 | 67095 | 49206 | 92063 | 62118 | 2503 | 2206 |
  | 16 | 098793 | 680190 | 801907 | 47881 | 92848 | 16272 | 55866 | 5438 | 9985 |
  | 17 | 780562 | 216564 | 056209 | 56209 | 22349 | 76353 | 43876 | 0448 | 7356 |
  | 18 | 168056 | 904234 | 609390 | 58273 | 41980 | 19803 | 19803 | 6678 | 6780 |
  | 19 | 403764 | 037643 | 376435 | 17585 | 64353 | 57487 | 85378 | 4876 | 4168 |
  | 20 | 950984 | 688922 | 688922 | 62950 | 29668 | 62950 | 62950 | 6112 | 6112 |
  | 21 | 843950 | 916219 | 499509 | 49950 | 36173 | 49563 | 36173 | 3617 | 2966 |
  | 22 | 708750 | 501146 | 920677 | 37219 | 37219 | 15090 | 50114 | 1509 | 1509 |
  | 23 | 537292 | 537292 | 417323 | 53564 | 87931 | 87931 | 70875 | 0376 | 7087 |

  **Caveat:** these codes come from the Apple/C64 wheel, which two independent sites reproduce consistently. The PC game uses the same world and stone names in the same order, but the codes themselves could not be found in the PC files, and no source confirms the PC box shipped the same wheel. Some codes are shorter than six digits. If a code is refused, check the wheel. **[Reported]** for the PC.

For direct memory/save editing, see the [Legacy of the Ancients trainer](../LegacyOfTheAncientsTrainer/).

---

## 10. Sources

**Confidence legend.** [Game] = text and tables read directly from the PC version's files (strongest evidence for this version). [Manual] = the original EA manual. [Verified] = two independent sources or the game's own files. [Reported] = one source only. Web walkthroughs were mostly written for the C64 version; where they give numbers (prices, stat gains, gold amounts), treat them as approximate on the PC.

| Source | Used for |
|---|---|
| The PC game files (hard-disk install): `MENU.EXE`, `OUT.EXE`, `TWNDR.EXE`, `CASDR.EXE`, `DUN.EXE`, `MUS.EXE`, `GMB1.EXE`, `GMB2.EXE`, `STDRV.EXE`, `SDEFENDR.EXE`, `CELDRV.EXE`, `SAVER.EXE`, `CONFIGUR.EXE`, `LEGACY.DAT`, `OUTDAT.DAT`, `MUSMSG.TXT`, `TWNMSG.TXT`, `TOWN0`–`TOWNB.BSV` | Commands, item/weapon/armour/spell/monster/town names, shop signs, mini-game rules, museum and castle text, fortune-teller rumours, plot messages |
| *Legacy of the Ancients* manual (EA, 1986/87), Project 64 etext `LOTA10A.TXT` — copy at <https://mirror.cyberbits.eu/textfiles.com/apple/DOCUMENTATION/legacyant.txt> | Commands, characteristics, towns, spells, monsters, dungeon hints |
| Code wheel etext `LACODE10.TXT` (Project 64) — <https://mirror.cyberbits.eu/textfiles.com/apple/DOCUMENTATION/lacode10.txt> | Access-code answer key |
| Interactive code wheel — <https://www.oldgames.sk/codewheel/legacy-of-the-ancients> | Copy-protection help (C64 listing) |
| C64 code-wheel tables and play-online page — <https://c64.krissz.hu/legacy-of-the-ancients/play-online/> | Second check of the code tables; leading-zero tip |
| Scorpia, "Legacy of the Ancients", *Computer Gaming World* #43 (January 1988), pp. 46–47, 50 — <https://archive.org/details/Computer_Gaming_World_Issue_43> | Coin sets and exhibit order, level scheme, training-school towns, spell limits, dungeon/castle rules, fortress, ending |
| VGMaps, *Legacy of the Ancients* atlas (C64 rips by "George s") — <https://vgmaps.com/Atlas/C64/index.htm#L> | Town positions, Pirate Isles, coin per exhibit, castle key/coin locations |
| "The Classic PC Gaming Era (1977-1989) – Legacy of the Ancients" (Substack) — <https://greatestgames.substack.com/p/the-classic-pc-gaming-era-1977-1989-793> | Pirate Isle depth; pointer to the VGMaps atlas |
| MyAbandonware game page (user comments) — <https://www.myabandonware.com/game/legacy-of-the-ancients-ot> | DOS release year; casino save-and-reload comment |
| Perry Eidelbus, *Legacy of the Ancients* walkthrough (Cyberly) — <https://www.cyberly.org/game-cheats/pc-walkthroughs/legacy-of-the-ancients.html> | Route, castle details, coin uses, prices, stat gains, endgame |
| Cyberly PC hints (Rusty Trimble) — <https://www.cyberly.org/game-cheats/pc/legacy-of-the-ancients.html> | Rob-and-Leave, bank interest, level-up trigger |
| The CRPG Addict, "Game 36: Legacy of the Ancients (1987)" — <https://crpgaddict.blogspot.com/2010/12/game-36-legacy-of-ancients-1987.html> | Opening, mail delivery, equipment breakage |
| The CRPG Addict, "Legacy of the Ancients: Mildly Amusing Curio" — <https://crpgaddict.blogspot.com/2010/12/legacy-of-ancients-mildly-amusing-curio.html> | Blackjack odds, break-the-bank, interest, herbs, death, castle |
| The CRPG Addict, "Legacy of the Ancients: Won!" — <https://crpgaddict.blogspot.com/2010/12/legacy-of-ancients-won.html> | Endgame (DOS run), healer location, fortress, level-5 comment |
| Wikipedia, "Legacy of the Ancients" — <https://en.wikipedia.org/wiki/Legacy_of_the_Ancients> | Platforms, coin sources, guards remembering crimes, sequel |
| Home of the Underdogs — <https://homeoftheunderdogs.net/game.php?id=618> | DOS version notes (CGA) |
| This repository: `LegacyOfTheAncientsTrainer/src/LegacyOfTheAncientsTrainer/Game/*` | Cross-check only (its location table spells the knights' catacombs "Armaz"; the game says "Armak") |

**Not verified / open questions.**

- PC shop prices.
- Hit points at each level, and the exact exhibit count behind each level-up (only levels 7 and 10 are pinned down).
- Which dungeon monster drains Endurance.
- The terrain of most wilderness monsters.
- Whether the VGMaps (C64) layouts and the access codes match the PC version exactly.
- The bank-breaking threshold.
- Whether re-using a dealer works.
- The number of magic seeds (3 per VGMaps, 5 per Cyberly).

GameFAQs (including an Apple II guide), StrategyWiki, MobyGames, TV Tropes and Lemon64 all refused automated access, so a fuller FAQ could not be consulted. A second research pass ran two web searches (cheats/exploits/bugs/hit points; the PC code wheel). They found nothing beyond the sources above: no PC price list, no hit-point table, no PC-specific code-wheel scan, and no cheat codes. A search of the dungeon program's text found the "ENDURANCE DRAIN" message with no creature name beside it, so the drainer is still unknown.

### Corrections to earlier material in this repo

This repository has no earlier player guide or generated cluebook for this game. The trainer's reference tables (`LegacyOfTheAncientsTrainer/src/LegacyOfTheAncientsTrainer/Game/`) disagree with the game's own files in these places:

- **`LocationBook`** spells the knights' catacombs **"Armaz"**. The game says **Armak** [Game].
- **`LocationBook`'s training schools are wrong.** It marks Laingsburg and Grand Ledge as "combat" schools, Thompson Crossing as "combat training" and **Mazelton** as the armour school. In the game the **weapons** schools (Dexterity) are **Alanville** ("The Academy") and **Laingsburg** ("Prairie School"), and the **armour** schools (Endurance) are **Grand Ledge** ("The One Room School") and **Thompson Crossing** ("Combatorium"). Mazelton has no school at all; its shop signs are listed in §7.7 [Game; Scorpia].
- **`ItemBook`** does not follow the game's item order. The game's table runs gold armband, climbing gear, healing herbs, iron, copper, brass and stone keys, magic seeds, mail, tulip, compass, magic ice, scepter, guard jewel, compendium, crown (§7.2) [Game: `LEGACY.DAT`]. `ItemBook` also lists a **Raft** as an item. The game's item table has no raft: rafts are bought at general stores and handled as transport (the `D`isembark command), not carried in the inventory list.
- **`GameFacts.HPByLevel`** has gaps. Levels 8 and 9 are stored as 0, and no source found for this guide gives any figure between level 1 (200 hit points) and level 10 (about 3,000, per Cyberly), so the intermediate values are unsourced.
- **`CharacterFormat.NameLength`** allows **15** letters. The game's name prompt allows **14** [Game].
