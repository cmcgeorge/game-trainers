# Lords of the Realm — Clue Book & Strategy Guide

*Impressions Software (Impressions Games), 1994 · Covers: the original **Lords of the Realm** for IBM PC DOS, the game the trainer targets (`LORDS.EXE`, from GOG's *Lords of the Realm Royal Edition*, played under DOSBox). It does **not** cover* Lords of the Realm II *(1996), which has different units, rules and cheats.*

> **Spoiler levels.** Sections 1–4 are spoiler-light. Section 5 (Campaign & strategy guide) is mostly strategy, so there is little to spoil, but it does describe how the AI lords behave. There are no story spoilers in this game.

## Contents

1. [The game at a glance](#1-the-game-at-a-glance)
2. [Getting started](#2-getting-started)
3. [Controls](#3-controls)
4. [How the game works](#4-how-the-game-works)
5. [Walkthrough — campaign & strategy guide](#5-walkthrough--campaign--strategy-guide)
6. [Maps](#6-maps)
7. [Reference](#7-reference)
8. [Tips & strategy](#8-tips--strategy)
9. [Cheats & exploits (no trainer needed)](#9-cheats--exploits-no-trainer-needed)
10. [Sources](#10-sources)

---

## 1. The game at a glance

**Premise.** It is the end of spring, AD 1268. In this "what if" history, the King of England and his heir have died in the Barons' War and the barons' alliance has fallen apart. Six nobles each hold one county of England and Wales, and each wants the empty throne. You are one of them. The other five are computer-controlled (or human players) and want the same thing.

**Win condition.** The manual's goal is to defeat the other five nobles. In the Let's Play listed in the sources, the coronation sequence appeared a few turns after the last rival was eliminated.

**What kind of game it is.** A turn-based strategy and economic simulation with three layers:

| Layer | What you do there |
|---|---|
| **County** (16 fields, peasants, food) | Feed people, farm grain/cattle/sheep, assign labour, trade with merchants, raise armies |
| **Kingdom** (map of all counties) | Set taxes, move armies, ship goods by wagon, build castles, send messages, end the turn |
| **Battle / siege** (optional real-time) | Fight field battles yourself or let the computer decide, and run sieges season by season |

Each turn is **one season** (three months), and the six nobles take their turns in a fixed order. Most of the game is economics: happy, well-fed peasants breed, immigrate and pay tax, and that pays for the armies and castles that win the war.

**Versions.**

| Version | Notes |
|---|---|
| DOS floppy (1994) | 4 disks, about 10 MB installed, start with `LORDS`. Saves are about 150 KB each. |
| DOS CD-ROM | Adds a **map of Germany** as an alternative to England (chosen at the start), digitised speech, better animations, full tactical battles in multi-player games, and a status-flag report for multi-player. Start it with `LORDSCD`, not `LORDS`. Running `LORDS` also works, but without the CD features. |
| CD update **1.03** (28 Nov 1995) | Fixes "all known problems" (it names disappearing armies), adds a modem init-string option, and adds `Alt-P` to re-establish a dropped modem link. |
| Amiga (1994) | Same design, no modem play. |
| Re-releases | GOG *Lords of the Realm Royal Edition* and a standalone Steam release. GOG's store page confirms that the Royal Edition includes **both** the CD-ROM and the floppy version of the first game (it calls the CD one the "Windows CD ROM" version), with the choice of England and Wales or Germany. It also includes *Lords of the Realm II* and its Siege Pack, all run under DOSBox. The goodies are the manual, reference card, realm map, historical reference and the castle siege and battle manual. GOG notes German-language support for the CD version only. |

**Running it today.** GOG's build runs under a pre-configured DOSBox. The Steam store page lists only Windows requirements. The game needs a mouse. A Sound Blaster setting is the safe choice in `SETUP`. No manual look-up or disk-check copy protection is documented for this game, and the Amiga review listed in the sources says the Amiga version had none.

**Known pacing issue.** AI turns are slow on a crowded map. Contemporary reviews complain that enemy turns take minutes. Use the in-game speed options (100 % is the fastest) and, if needed, DOSBox's cycles hot-key (see [9.3](#93-save-and-file-tricks)).

---

## 2. Getting started

### 2.1 Setting up a game

1. **Select a game type:** *Start a New Conquest*, *Load a Saved Conquest*, or *Set Up a Modem Conquest*.
2. **Difficulty panel:**
   - **Economy Level** (Novice, Easy, Normal, Hard, Expert). This sets how much food you start with and how often good or bad weather and random events happen. At the easiest setting you will rarely or never see flooded or drought-ruined fields.
   - **Warfare Level** (same five steps). This sets how tough the computer lords are in battles and sieges. Economy and Warfare are set separately. The 1994 readme adds that on harder levels mercenaries may arrive late, but it does not say which of the two settings causes this.
   - **Limited Visibility** on/off. Off lets you see the whole kingdom, including enemy armies on the move. This makes the game much easier.
3. **Number of human players** (1–6). The computer plays the remaining nobles. With several humans on one PC, the floppy version auto-resolves every battle.
4. **Name and shield.** Type a name (up to 15 characters) and pick a shield colour. That colour marks your counties, armies and castles. The playing order of the six nobles is then shown. Right-click to begin.

### 2.2 Your starting county

You start with **one county, assigned at random** from **six possible starting counties**. It has a small population, a little stored food and **sixteen fields** farmed with some mix of grain, cattle and sheep. Some fields may start barren.

Check your position on the Map of the Realm before doing anything else:

- **A central county** has more borders. More borders mean more sources of immigrants, more neighbouring counties to expand into, and more routes for invaders.
- **The south-westernmost county** has harsher weather overall and only **one** border for immigration. That makes it a slower, safer start. *(On the England map this should be Cornwall, whose only land neighbour is Devon. That identification is ours, not the readme's.)*
- A county's size on the map does not matter, except that armies and wagons take longer to cross a large one.

### 2.3 The first hour (first two years)

The official tutorial's plan works well:

1. **General screen.** Leave rations at **Normal**. Feed the people from whichever food you intend to give up (the tutorial eats the sheep) and keep the cattle alive for **dairy**, which is free food eaten before anything else.
2. **Fields screen.** For the first year use one field for cattle, two or three for grain and one for any sheep you have not yet eaten. Leave **the rest fallow**, because fallow fields raise fertility for the whole county. Assign spare men as **serfs** to start reclaiming any barren fields.
3. **Labour.** Click a figure in the *Need* column to match the *Now* number. Do not over-plant grain early. **Harvest needs far more men than sowing**, and an autumn labour shortage leaves grain rotting in the field.
4. **Trade.** No merchants exist on turn 1. Twelve arrive from overseas over time, at least one new one per season. When the first one reaches you, **buy grain**, which is the cheapest food.
5. **Defence.** Once your fields are fertile, the people are well fed and fairly happy, and **population is above about 800**, raise a **50-peasant army** and park it **on the town cross**. A county with no army on its town cross can be taken by any enemy who walks onto it.
6. **Industry.** Then put spare men on **iron mining**, then on **armour and weapons**, then on stone and timber for a castle. One Amiga Format tip is that output only becomes significant at about 1,000 people.

### 2.4 Recommended approach

No single build is "correct". The two community-tested food plans are:

- **Dairy-led** (tutorial; Steam-forum veteran): most people fed by the dairy of a large cattle herd, a little grain for armies, and grain bought from merchants. The labour demand is steady.
- **Wool-for-cash** (Amiga Format): do not eat the sheep. Sell their wool for gold and buy grain with it, keeping a grain reserve for seasons with no merchant.

Pick one main food per county rather than an even three-way split. Amiga Format's advice is to specialise each county, because a mixed county runs short of labour for everything at once.

---

## 3. Controls

The game is mouse-driven. **Left-click** executes. **Right-click** closes a pop-up panel, cancels the current special command (needed before you can pick things up from a holding area) and returns from a county screen to the kingdom map. Confirmations use a pair of gauntlets: **thumbs-up** confirms and **thumbs-down** cancels.

### 3.1 Keyboard

| Key | Effect |
|---|---|
| Arrow keys (main block, **not** the numeric pad) | Move the mouse pointer |
| `;` (semicolon) | Same as left mouse button |
| `Enter` | Same as right mouse button |
| `Y` / `N` | Answer a gauntlet confirmation |
| `Alt-X` | Quit to DOS (after confirmation). Does **not** save. On some screens the confirmation appears when you leave the screen. |
| `Space` | Modem games only: open the chat window on both machines (from the Kingdom map) |
| `Esc` | Close the modem chat window |
| `Alt-P` | Modem games, CD update 1.03: re-establish a disrupted link (not on the Battle Summary panel) |

### 3.2 Kingdom-level icon bar (bottom of screen)

| Icon | Command |
|---|---|
| Map of Britain (far left) | Map of the Realm (overview; click a county to jump there) |
| "i" | Game controls: restart (castle), quit (doorway), options, load (blue diskette), save (red diskette) |
| Coins | Treasury: crowns, stone, wood, iron, arms; tithe rate; *Dispatch Message*; steward on/off |
| Knight and arrow | Move armies (the pointer becomes a mailed fist; right-click to cancel) |
| Wagon | Ship goods from one of your counties to another |
| "S" | Summary lists (armies, castles, counties), Steward's Report, *Go-To* arrow |
| Empty field / bandit | Thieves: jumps to each spot where outlaws, rebels or enemy armies are eating your food |
| Castle | Castle summary for this county: progress, materials, demolish, repair, build or design new |
| Shield | End turn |

The **Map of the Realm** has a compass rose that toggles five overlay icons: flags (large, small or off), armies, battles, castles and merchants (wagons).

### 3.3 County-level icons (right edge)

General · Fields · Labour · Trade · Create Army · County History · Doorway (back to the kingdom).

### 3.4 Field battle icons

| Icon | Effect |
|---|---|
| Rank/file | Toggle the selected unit between a horizontal line and a column |
| Hourglass | Start or pause the battle (orders can also be given while it runs) |
| Soldier + arrow | Move the selected unit(s). Click an enemy unit to attack it. |
| Archer | Pick a target for missile units (they can move **or** shoot, not both) |
| Battlefield | Whole-field overview (no orders); click to jump there |
| Face | Unit labels: type (two-letter code), morale hearts, men remaining, or none |
| Soldier with flag | Retreat. This ends the battle, costs men and badly hurts morale. |
| Hands with flag | Offer quarter. If accepted you win with no more losses, but the enemy goes home intact. |

### 3.5 Siege screen icons

Assign tasks (three soldiers) · Position units · Attack with units · Aim (keeps the red target lines visible) · Go-To arrow (back to the siege overview) · Gate (leave). Siege-unit icons: catapult, trebuchet, siege tower, ladder, battering ram, fighter unit.

### 3.6 Castle design screen (16 icons)

Build walls · Change wall height · Build keep · Build towers · Build gatehouse · Build hall · Build moat · Place flag · Shovel (clear one section) · Clear screen · Floorplan view · Foundation/projection view · View castle · Save or load design · Info box · Exit.

---

## 4. How the game works

### 4.1 Turns and seasons

- One turn = one season. When your turn begins, the season shown is **just ending**. Your decisions apply to the **next** season. In particular, the **winter** turn is when you lay out the grain fields that will be sown in spring.
- The coloured border on most screens shows the season: light green for spring, dark green and gold for summer, gold and red for autumn, blue and white for winter.
- Winter is harsh: more people and animals die.

### 4.2 Population, health and happiness

| Statistic | Scale | What drives it |
|---|---|---|
| **Population** | headcount (blue = current, red/black = change) | Births minus deaths (season, health, happiness), immigration from happier neighbouring counties, emigration to them. Your peasants never move between your own counties, only to and from foreign ones. Conscription shows up as a drop. |
| **Health** | 10 levels, *Diseased* to *Perfect Health* | Mainly rations, over several seasons. One lean season does little harm, and one triple-ration season does little good. Plague is a random event. |
| **Happiness** | 0–40 hearts | Food, health, **tax**, **conscription** (drops in the season after you raise an army), **ale**, random events. Above neighbouring counties → immigrants, and sometimes whole neutral counties ask to join you. |

**Danger thresholds (Technical Supplement):**

- Happiness **5 or below**: some peasants may revolt and turn outlaw. The lower it is, the larger the share that revolts.
- Happiness **below 5 for more than four seasons**: you lose the county (you get a warning first).
- A message about highway robbers appearing means your taxes are too high.

**Rules of thumb reported by a long-time player (Steam forum, not in the manual):** a tithe of 20 is neutral, 15 gives about +1 heart per season and 10 about +2. Normal rations are neutral, double gives +1 per season (and faster health recovery), and triple gives +2.

### 4.3 Food

- Three storable foods: **grain** (sacks), **sheep**, **cattle**. Cattle also give **dairy**, which is **always eaten first**, costs nothing, and cannot be stored, sold or moved.
- **Rations** range from none through quarter and half to normal, double and triple. The screen shows the level you asked for and the level actually achievable. The game remembers your target and returns to it when food arrives.
- **The food slider** sets what share comes from each food. After the manual went to print the colours changed: **blue = sheep, green = grain, red = cattle**.
- **Armies eat first**, both yours and any enemy or outlaw army in the county. If anyone starves, it is the peasants.
- Eating breeding stock is a trap. A small flock or herd grows slowly, so eating it down can take years to undo, and a slaughtered cow gives no more dairy.

### 4.4 Fields

Every county has exactly **16 fields**. A field is **grain, cattle, sheep, fallow** or **barren**. Flood and drought ruin a field temporarily and kill what is on it.

| Topic | Rule |
|---|---|
| Sowing | **12 sacks** sow one grain field. The best yield is 10 sacks per sack sown, so **120 sacks per field** at most. Labour, fertility and weather decide the real figure (shown in the field's corner). |
| Calendar | Sown in spring, grows through summer and autumn, harvested just before winter. Changing a sown field's use destroys the crop. |
| Seed | No stored grain means no sowing. No animals means you must buy or ship some in before a cattle or sheep field does anything. |
| Livestock density | More than **three animals pictured per field** means overgrazing and slower growth. Adding more fields to a herd makes it more productive. (The 1.03 readme notes the tutorial was wrong to suggest otherwise.) |
| New herds | Bought lambs or calves **vanish at season's end** unless at least one field of the right type exists. |
| Fertility | Set by the **proportion of fallow fields** (barren ones do not count). It runs from *terrible* to *ideal*. Flowers under the fields mean rising fertility and weeds mean falling, with 1–4 symbols for the speed. Rotation is automatic, so only the number of fallow fields matters. |
| Barren land | Too few serfs or too-low fertility turns fields barren. Serfs reclaim them slowly. |

### 4.5 Labour

Nine jobs: **shepherds, cattle herders, serfs** (field upkeep and reclaiming), **grain farmers**, **builders, miners** (iron), **quarriers** (stone), **foresters** (timber), **armourers** (weapons and armour, which need iron; pick the type with the button on the bar).

- The *Need* column is the labour for the best result next season. It swings hard for grain: sowing and especially harvest need many hands, summer needs few. Cattle needs are steadier.
- **Skill builds with tenure.** The last four jobs show an efficiency %. Moving people in and out resets it, so a stable workforce produces much more.
- At most **two units of each good** can be produced per season (Technical Supplement). The marker turns white when two were made last season. The labour screen is per county, so the cap is presumably per county too, but the source does not say so.
- **One unit of weapons or armour equips 50 men.**
- Builders need **both** stone and timber. Each county's need shows how many men would finish all construction there by next season.

### 4.6 Trade and merchants

Nine goods: **cattle, sheep, grain, wool, ale, iron, stone, timber, weapons/armour**.

| Kind | Goods | Rule |
|---|---|---|
| **Local** | grain, ale, cattle, sheep, wool | Usable only in the county where bought, unless shipped by wagon |
| **Global** | stone, timber, iron, arms | Usable in any county you own, wherever bought |

- **Twelve merchants** eventually arrive. Each follows a **fixed route**, never shares a county with another merchant, always carries at least one kind of food, and **keeps the same goods list for the whole game**. A merchant who would not sell grain last year will not sell it this year. Some counties see merchants much more often than others.
- Merchant names include Mr. Goldpenny, Jock McTooth, Little Frank, Flemish Bill, Weasel Willy and Bernard Slap (from the game's own text files).
- **Gossip** button: news, sometimes useful, about how other counties are doing.
- **Ale**: one purchase per county per season. It is drunk the following season and adds at most **+3 happiness**, shown when you buy. It cannot be shipped.
- **Wagons** carry goods between your counties one stretch of road per turn. Enemy armies and outlaws can destroy them, so escort valuable convoys.

### 4.7 Money

- The currency is the **crown**. Income comes mostly from the **tithe**. After the manual went to print it was changed to **crowns per hundred people**, so a big population is the only route to a big, stable income. The Technical Supplement says the rate applies to all your counties.
- Spending goes on merchants, mercenaries, army wages each season, bribes to neutral counties, and steward fees.
- **Unpaid troops** lose morale, and unpaid mercenaries leave.

### 4.8 Armies

| Rule | Detail |
|---|---|
| Conscripts | Never more than **50 %** of a county. Minimum army **50** men, so you need at least **100** people. Bigger drafts make the people unhappier and the conscripts' morale lower. Very unhappy peasants refuse to serve. |
| Weapons | Without weapons you can only raise peasants. Each unit type needs its weapon. **Knights need swords and armour.** Mixed armies are fine. |
| Mercenaries | Offered when you open *Create Army*, only for that season. They bring their own weapons, do not upset your peasants, and are hired in groups of **50**. Their morale starts at **15 or more** but never exceeds **25**. **Only one mercenary group per army.** They leave if unpaid, if army morale falls too low, or **the moment you order a retreat**. They are named by origin in game (e.g. "Swedish Swordsmen", "Irish Spearmen"). |
| Disbanding | Normal armies only in their **home county**. **Mercenary-only armies anywhere.** |
| Movement | Roads are fastest, fields slower, forest and water impassable. **One move per turn.** The trail of dots is grey on road, red on fields and gold on a possible target. You cannot attack while standing on another army or castle, and an obstacle just before the target blocks the attack. CD version: an army that has moved shows a stiff flag. |
| Food | An army eats from the county it is in. In an enemy county it eats **his** food. |
| Pillage | Crossing a farmed field offers to ruin it, and marching onto a house lets you kill those peasants. |
| Discontent | A phrase on the army panel (and at siege start) warns of mutiny risk, based on morale, health and unit types. Armies that stay demoralised desert and become **outlaws**. |

### 4.9 Field battles

- **Auto-resolve** (based on numbers, weapons and morale) or **fight it yourself** in real time. The battlefield is twice the screen in each direction.
- **Marshes** slow units and weaken them in combat. Flank attacks have an advantage, and attacks from the rear a bigger one.
- A unit whose **morale hits 0 flees** and takes no further orders.
- Retreating costs men and morale. A small army may be wiped out or scatter, and an all-mercenary army deserts in contempt.

**Unit statistics (official battle reference card):**

| Unit (weapon) | Attack | Defence | Notes |
|---|---|---|---|
| Peasant (pitchfork) | 1 | 0 | No weapon needed |
| Spearman (spear) | 2 | 2 | Cheap in wages; good defenders |
| Archer (long bow) | 1 | 0 | Missile: **longer range** |
| Swordsman (sword) | 3 | 2 | |
| Maceman (mace) | 3 | 1 | Cheap in wages; good attackers |
| Crossbowman (crossbow) | 1 | 0 | Missile: **more damage** |
| Axeman (battle-axe) | 4 | 1 | Good attackers and defenders (Amiga Format) |
| Knight (sword + armour) | 4 | 4 | Costly; best for flanking |

Wages follow ability (card note 1). Missile units shoot only while they are not in melee.

### 4.10 Conquest and defence of counties

These rules changed after the manual was printed. The Castle Siege & Battle Manual and Technical Supplement are correct.

- A county is taken by capturing its **town cross**, or its **castle** if it has one.
- **Only counties adjacent to your own can be conquered.** You can still fight elsewhere, but you cannot keep what you win.
- **Neutral counties:** a poor one may ask to join as soon as your army crosses the border. Otherwise an envoy greets or threatens you and you may be offered a **bribe** option. If that fails, attack the town cross, where the peasants will fight.
- **A rival's county with no army on its town cross** falls without a fight. Its happiness then drops if the people liked their old lord and rises if they did not.
- **Losing a central county splits your kingdom.** You keep only the larger part.
- **Castle site = county centre.** One castle per county, built close to the town cross. As soon as you pick the site, it is the point an enemy must take, so **move your garrison from the cross into the castle**.
- Neutral counties never keep castles. If you are evicted from a county, any castle you built there is demolished.

### 4.11 Castles

| Rule | Detail |
|---|---|
| Building | Needs stone, timber and builders. **Materials are taken from stock when construction starts**, even before builders are assigned. Stone and wood bought this season reach the castle at season's end. Large designs take a long time. |
| Food | A castle stocks itself during construction (not from county stores). In a siege the stock falls each season, and it refills the season after a siege ends. Amiga Format puts it at about **two seasons of food for a full garrison**. |
| Capacity | Fixed by the design. **Halls** add room for men and supplies. An army too big for the castle must be split. |
| Garrison | A finished castle is **empty** until you move an army onto it. An empty castle in any state falls to any army that walks in. A castle still under construction but occupied is fought over as a field battle. |
| Damage | A Repair button appears after a siege. **An unrepaired castle soon crumbles away.** A castle under repair defends in its damaged state. |
| Demolish | Returns some, not all, stone and timber. |
| Design | Walls come in **three heights** (taller is harder to climb but costs more). **Towers** are required wherever more than two walls meet. Four tower types, two keep shapes, three gatehouse sizes, two hall sizes, moat. The **flag** (the central defensive point the attacker must take) goes on a gatehouse, tower or keep, and a design cannot be saved without one. Five historical designs from Edward I's reign are supplied, with room for nine of your own. |

### 4.12 Sieges

**Attacking.** March next to the castle and confirm. On the siege overview you can leave it as a **passive blockade** (gate icon) or open the attack screen with the Go-To arrow. Divide the army into:

- **Foragers**, who feed the besiegers. Too few and a long siege ends in hunger and mutiny.
- **Workers**, who build siege engines. Engines are ready **one turn** after you assign workers, and stronger engines need more men.
- **Fighters**, who man ladders and towers, assault breaches, or **fill the moat**. Filling one moat section takes a full season under fire. **All fighters have equal ability in a siege, whatever their weapon.**

| Engine | Use |
|---|---|
| Ladder | Cheap. Low walls only. Must have a fighter unit "aimed" at it, one unit per ladder. |
| Siege tower | Fairly cheap. Low and medium walls, same aiming rule. |
| Catapult | Hurls rocks. Damages walls. |
| Trebuchet | The larger stone-thrower. Heavier damage. |

While the outer wall stands, the stone-throwers (catapult and trebuchet) are the only engines that can hit the inner structures.
| Battering ram | Gatehouses and keeps only. Little effect on walls and towers. |

Darker grey sections on the plan are the weaker (lower) walls and towers. Ladders and towers work properly only against the heights the manual lists for them. Placing units closer improves reach but increases losses. Aim ladders and towers before infantry.

**The attacker wins when** the garrison is starved into surrender, **or** every defender is dead, **or** every defender at the flag point is killed, **or** the flag point is destroyed. Results play out at season's end (the horse icon speeds up the replay).

**Defending.** Each season you choose: **Ask for quarter** (the enemy may refuse), **Attempt escape** (needs a gatehouse in the outer wall; you lose the castle but keep the army), **Sally** (fight a field battle), or **Hold fast**. You also set the garrison's rations. A relief army that beats the besiegers lifts the siege automatically.

### 4.13 The Steward

Available once you hold **three counties**. He is all-or-nothing (every county or none) and is switched on and off from the Treasury's stewardship button. At the start of each of your turns he reallocates **farm labour only** and reports over- or under-staffed counties and ration changes. Troubled counties' flags flash on the Map of the Realm. He does **not** reclaim fields, build, handle production or act on his own warnings, and he works best if you keep some idle men for harvest. He costs a few crowns per county per season. Not available in multi-player.

The **Steward's Report** (appearing each spring at a frequency you set, or on demand from the *S* screen) ranks the six nobles by overall standing, castles, treasury, counties, troops, population and happiness.

### 4.14 Diplomacy and the rival lords

You send one message per dispatch. Against computer lords **only the message's style matters**, not its text. In the Let's Play, a flattering message followed by an alliance request was accepted. While an alliance holds, that lord will not attack you, but he may break it. **If you break an alliance yourself, the other lords trust you less and may never ally with you again.**

| Lord | Temperament (Technical Supplement: most to least aggressive) |
|---|---|
| The Knight | Most aggressive |
| The Baron | |
| The Countess | |
| The Earl | |
| The Bishop | Most peaceful. Expect sermons; attacking him is "the same as attacking the Church". |

---

## 5. Walkthrough — campaign & strategy guide

There is no story or fixed scenario. Each game is a fresh free-for-all on the England-and-Wales map (or Germany on the CD version) with random starting counties. This section is a phase-by-phase plan.

### 5.1 Opening (years 1–2): one county, no army

**Goal:** turn a poor county into a growing, happy one before anyone notices you.

- **Turn 1:** rations Normal. Fields: one cattle field, two or three grain fields, sheep on one field if you keep them, and **everything else fallow**. Labour: match *Need* on grain and cattle and put the remainder on serf duty if any field is barren. Consider lowering the tithe a notch to pull in immigrants.
- **Every turn:** revisit the Fields screen. Grain labour needs swing by season, and the autumn harvest is the big one.
- **First merchant:** buy grain, and cattle if the money allows, but leave room in the budget. In the Let's Play, the player spent his cash on cows, and **400 Irish Spearmen** were offered the next season with no money left to hire them. That army "would have mopped up" the neighbouring counties. **Big mercenary offers early are game-changing; keep a reserve.**
- **Winter turn:** decide next year's grain acreage now, since sowing happens in spring.

### 5.2 Early expansion (years 2–4): first army, second and third counties

1. **Raise a defence force** once population passes about 800: 50 peasants **on the town cross**. Without it any noble can walk in.
2. **Start iron** (miners) and then **armourers**. Weapons need at least some iron in stock. Keep the same men on the job so their efficiency climbs.
3. **Look at your neighbours on the map.** Starving neutral counties may **join you voluntarily** when your army crosses their border. Rich ones may accept a bribe. Otherwise attack the town cross: the peasants fight, but armed troops beat peasant mobs several times their size (in the Let's Play, 200 Danish mercenary swordsmen beat 633 peasants and lost 46).
4. Rival-held counties **with no army on the town cross** can simply be walked into.
5. After each conquest, spend a few seasons nursing the county: fix rations, fields and labour, and **ship food in by wagon** from your core. Conquered counties are often starving.
6. With three counties, consider the **Steward** to cut down on farm micro-management.

### 5.3 Mid-game (years 4–10): castles, arms industry, the first rival

- **Castles where they matter.** A completed, garrisoned castle means the county cannot fall without a siege. Start with a **small, simple design** so it finishes quickly, and extend it later. Choose the site carefully: it becomes the county's centre as soon as you pick it.
- **Arms output is capped at two units (100 weapons) of each type per season.** The labour screen is per county, so spreading armourers across several counties should multiply output (an inference, not stated in the manual). Also buy weapons whenever a merchant sells them cheap.
- **Pick off the weakest rival first.** The **Knight** is the most aggressive lord and often over-extends with peasant armies. Breaking his last army and walking into his undefended counties is the classic first kill.
- **Use alliances to close fronts.** Flatter a lord you are not ready to fight and then ask for an alliance (it worked in the Let's Play with the Countess). Do not break alliances casually, because the reputation hit is permanent.
- **Keep a mobile army plus garrisons**, not a dozen weak stacks. Small split-off armies with low morale **mutiny and turn outlaw**, as the Let's Play repeatedly found.

### 5.4 Late game: sieges and the end

The AI lords build castles too, and from here most of the game is sieges.

1. **Bring two armies.** One besieges, and the second sits **on the county's town cross or castle approaches** to fight the peasant relief armies the AI keeps raising. The Let's Play player used this throughout and lost almost nothing to relief attempts.
2. **Divide the besiegers:** enough foragers to keep food positive, workers on **trebuchets** (or catapults), and the fighters. For assaults, remember that **all fighters are equal in a siege**, so cheap troops do the climbing as well as knights would.
3. **Moats:** aim a fighter unit at the moat section to fill it (one season). Then ladders or towers, or batter the gatehouse with a ram.
4. **Starvation works.** A castle holds only a few seasons of food, and a blockaded garrison eventually asks for quarter or mutinies. Each season, check the defenders' men and food figures on the siege overview.
5. **Watch your own besiegers' morale and food.** "Mutiny is imminent" ends sieges, and winter makes it worse.
6. **Finishing:** once the last rival is eliminated, keep pressing *End Turn*. The coronation sequence followed a few turns later in the Let's Play.

### 5.5 Per-setting notes

| Setting | What changes for you |
|---|---|
| Economy Novice/Easy | More starting food, fewer floods, droughts and bad events. Best for learning farming. |
| Economy Hard/Expert | Lean starts and frequent bad weather. A grain reserve and a second food source are mandatory. |
| Warfare low | Computer armies fight and besiege less well. |
| Warfare high | Tougher AI in battle and siege. Fight your field battles manually and lean on archers and crossbows. |
| Any harder level | Mercenaries may arrive late (1994 readme). |
| Limited Visibility on | You only see your counties, your armies' surroundings and areas near your castles. Gossip and rumoured battles are your only intelligence. |
| Germany map (CD) | Same rules on a different map. |
| Hot-seat (2–6 humans) | Each player takes a turn in order. Floppy version auto-resolves all battles. No Steward. Messages appear at season's end. |
| Modem/null-modem (2 players) | The master alone can save or load. Saves are separate from single-player saves (`.MSV`; `.MSG` for the Germany map). The game autosaves `LASTTURN.MSV` every turn. |

---

## 6. Maps

No maps have been extracted for this game. `docs/maps/` has no Lords of the Realm folder, and the trainer's own `docs/` contains no map images. The game's terrain grid (`CONQUEST.MAP`, a 128 × 100 tile file, per this repo's RE notes) has not been rendered, and this guide does not draw one from memory.

What to use instead:

- **In game:** the *Map of the Realm* (Map of Britain icon) shows every county border, road and forest. Its compass rose toggles overlays for ownership flags, armies, battles, castles and merchant wagons. Moving the pointer names each county.
- **Paper map:** GOG's *Royal Edition* goodies include the original "realm map" and reference card.

Useful geography facts from the official documentation:

- The England map has **32 counties** of England and Wales (the manual says thirty; the Technical Supplement corrects this to 32).
- There are **six possible starting counties**. Central ones have many borders, and the south-westernmost has one border and harsher weather.
- Counties' names follow (largely modern) English and Welsh counties. **23 of the 32 are known**. Eighteen come from the game's own county-name list in `TEXTCAST.ENG`, read by this repo's reverse engineering in this order: Cornwall, Devon, Somerset, Dorset, Wiltshire, Hampshire, Sussex, Kent, Middlesex, Gloucestershire, Oxfordshire, Buckinghamshire, Cambridgeshire, Northamptonshire, Herefordshire, Staffordshire, Leicestershire, Nottinghamshire. Five more were named in a live game recorded in the same notes: Dyfed, Powys and Gwynedd in Wales, plus Cheshire and Lancashire. The remaining nine names were not extracted, and a web search found no published list. Read them off the Map of the Realm by moving the pointer over each county. **[Verified]** for the 23 names (game data); the rest are unconfirmed.
- Merchant routes and road layout make some counties much busier trading posts than others. Sheep-and-wool economies pay best on busy routes.

---

## 7. Reference

### 7.1 Key numbers

| Item | Value | Source |
|---|---|---|
| Nobles | 6 (you + 5) | Manual |
| Counties (England map) | 32 | Technical Supplement |
| Fields per county | 16 | Manual |
| Grain to sow one field | 12 sacks | Manual |
| Maximum grain yield | 10 : 1, so 120 sacks per field | Manual |
| Ideal livestock per field | up to 3 animals pictured | Manual |
| Health scale | 10 levels | Manual |
| Happiness scale | 0–40 hearts | Manual |
| Revolt risk | happiness ≤ 5 | Technical Supplement |
| County lost | happiness < 5 for more than 4 seasons | Technical Supplement |
| Tithe unit | crowns per 100 people | Technical Supplement |
| Ale | 1 purchase per county per season, ≤ +3 happiness | 1994 readme |
| Merchants | 12 in total, at least one new per season | Manual, readme |
| Min army / max draft | 50 men / 50 % of county | Manual |
| Weapons per unit | 50 | Technical Supplement (also how this repo's trainer found arms stored in memory) |
| Production cap | 2 units per good per season (presumably per county) | Technical Supplement |
| Mercenary group size | 50 | Technical Supplement |
| Mercenary morale | 15–25 | Technical Supplement |
| Mercenary groups per army | 1 | Manual |
| Steward unlocks at | 3 counties | Readme |
| Castle designs | 5 historical + 9 of your own | Manual |
| Game start | late spring, AD 1268 | Technical Supplement |

### 7.2 Goods

| Good | Local/global | Produced by | Used for |
|---|---|---|---|
| Grain | Local | Grain fields | Food, seed (12 sacks per field) |
| Cattle | Local | Cattle fields | Dairy (free food), beef, sale |
| Sheep | Local | Sheep fields | Wool, mutton, sale |
| Wool | Local | Live sheep | Sale only |
| Ale | Local | **Merchants only** (cannot be produced) | Happiness (≤ +3 per season) |
| Iron | Global | Miners | Weapons and armour |
| Stone | Global | Quarriers | Castles, repairs |
| Timber | Global | Foresters | Castles, repairs |
| Weapons/armour | Global | Armourers (need iron) | Equip soldiers (50 per unit) |

### 7.3 Weapons → troop types

| Weapon | Troop | Melee A/D | Role |
|---|---|---|---|
| — | Peasants | 1/0 | Fodder, garrison filler, cheap siege fighters |
| Spears | Spearmen | 2/2 | Cheap, steady defenders; held off knights in the Let's Play |
| Swords | Swordsmen | 3/2 | All-rounders |
| Maces | Macemen | 3/1 | Cheap attackers |
| Battle-axes | Axemen | 4/1 | Hard-hitting attackers |
| Long bows | Archers | 1/0 | Long-range fire |
| Crossbows | Crossbowmen | 1/0 | Shorter range, more damage |
| Swords + armour | Knights | 4/4 | Elite, expensive, fast flankers |

### 7.4 Siege engines

| Engine | Damages castle? | Best against |
|---|---|---|
| Ladder | No | Low walls |
| Siege tower | No | Low and medium walls |
| Catapult | Yes | Walls; inner works over an intact wall |
| Trebuchet | Yes (heavier) | Walls; inner works over an intact wall |
| Battering ram | Yes | Gatehouses and keeps only |

### 7.5 Castle components

| Component | Variants | Effect |
|---|---|---|
| Wall | 3 heights | Taller is harder to scale, costs more stone and labour. Built with battlements and arrow slits. |
| Tower | Large/small × round/square | Strengthens walls. Required where more than two walls meet. |
| Keep | Square, round | Strong heart of the castle |
| Gatehouse | Small, medium, large | Entrance. Needed in the outer wall to **sally or escape**. |
| Hall (wooden) | Small, large | Raises capacity for men and supplies |
| Moat | — | Must be filled before the wall behind it can be approached |
| Flag | One per design | The central point the enemy must take. Place it on a gatehouse, tower or keep, away from the outer edge. |

### 7.6 The rival lords

| Lord | Aggression rank (1 = most) |
|---|---|
| The Knight | 1 |
| The Baron | 2 |
| The Countess | 3 |
| The Earl | 4 |
| The Bishop | 5 |

### 7.7 Files

| File | Contents |
|---|---|
| `LORDS.EXE` / `LORDSCD` | Game (floppy / CD launcher) |
| `SETUP` | Sound-card configuration |
| `BLUEPRT1.DAT` | Your saved castle designs (per this repo's RE notes) |
| `LASTTURN.MSV` | Modem-game autosave, written every turn |
| `*.MSV` / `*.MSG` | Modem saves (England / Germany map) |

---

## 8. Tips & strategy

**Economy**

- **Happiness is the master statistic.** It drives immigration, voluntary annexations, conscription tolerance and tax income. Watch it in every county every turn.
- **Never eat your seed corn.** Keep at least 12 sacks per grain field you intend to sow, plus a reserve for droughts and empty merchant seasons.
- **Do not eat breeding stock.** Eat grain and keep cattle for dairy. Feeding everyone from dairy zeroes the food table.
- **Leave fields fallow on purpose.** Fertility depends only on how many fields are fallow. Overgrazed or over-cropped counties go barren.
- **Lay out grain on the winter turn**, and never re-purpose a field that is already sown.
- **Keep the same men on the same jobs.** Shuffling workers resets their efficiency.
- **Learn your merchants.** Each sells the same goods all game. Note who sells grain, iron and cheap weapons and where they pass.
- **Sheep only on trade routes.** Wool is worth something only if a merchant who buys it passes by. Large AI sheep farms can depress wool prices late in the game (Steam forum).

**War**

- **Always garrison the town cross** (or the castle once its site is chosen).
- **Any weapon roughly doubles a man's value** (Amiga Format). Peasant armies are only for screening, garrisons and siege assaults.
- **Archers early, enemy archers first, keep archers out of melee**, surround enemies, and lure them into marshes (Amiga Format). The AI is slow to re-form, which leaves it exposed to sustained archery (Let's Play).
- **Mercenaries are the fastest army in the game.** Hire them when the cash is there, and never order a retreat with mercenaries in the army.
- **Fight battles yourself when it matters.** Auto-resolve is fine against peasants but wastes elite troops in close fights.
- **Spearmen counter knights.** The Bishop's spearmen killed 40 knights for 22 losses in the Let's Play.
- **Feed your armies from the enemy.** An army in a hostile county eats that county's food and leaves yours alone.

**Castles**

- Small first, extend later. A huge design can take years.
- Towers, gatehouses and keeps strengthen the surrounding squares. Space them no more than two squares apart and build concentric rings (Amiga Format).
- Put the flag **deep inside**, never on the outer wall.
- Always include a gatehouse in the outer wall, or you cannot sally or escape.
- If you will not sally, garrison with peasants and save your weapons.

**Common mistakes**

- Spending all your cash just before a big mercenary offer appears.
- Splitting armies into many small, low-morale stacks, which turn outlaw.
- Building castles you never garrison. An empty castle falls to anyone who walks in.
- Forgetting the repair button after a siege. Damaged castles crumble.
- Breaking alliances, which burns your credibility with every lord.

---

## 9. Cheats & exploits (no trainer needed)

Tags: **[Verified]** = confirmed by two independent sources (counting Impressions' manual, Technical Supplement and readme files as primary sources) or by this repo's own analysis of the game. **[Reported]** = one source only. Version caveats are given where known.

### 9.1 Built-in cheat codes, debug modes and launch switches

**No built-in cheat code, debug menu or cheat launch switch is confirmed for this game.** This repo's reverse-engineering of `LORDS.EXE` found no cheat or debug handler. The only "hidden" system it found is the **DIVERGANCE** desync checker used in modem games, which is not a cheat. Be careful with online lists: most "Lords of the Realm cheats" pages are for *Lords of the Realm II* (hex offsets for crowns, maces, pikes and so on), and none of those apply here.

| Item | How | Effect | Tag |
|---|---|---|---|
| "nazis on parade" | Reportedly typed during play | Reportedly gives an instant castle | **[Reported], doubtful.** Two cheat sites list it in the same words, "During play, type in nazis on parade for an instant castle": GameRevolution and CheatCC, seen in search results because both pages refuse automated access. They look like copies of one reader submission rather than independent confirmations. Neither names a version. No manual, readme or player source mentions it, and this repo's analysis of `LORDS.EXE` found no cheat handler at all. The CD build's executable was not analysed. Try it if you like, but do not expect it to work. |
| Limited Visibility **off** | Difficulty panel at game start | Shows every army, castle and battle on the map. It is effectively an "intel cheat". | [Verified] (manual + tutorial) |
| Economy **Novice** | Difficulty panel | More starting food, and floods/droughts become rare or absent | [Verified] (manual + Technical Supplement) |
| Event window off | Game Options panel | Hides the weather/event pop-up (convenience only) | [Reported] (Technical Supplement) |
| `LORDSCD` vs `LORDS` | CD version launch | `LORDSCD` enables the CD extras (Germany map, speech, full multi-player battles) | [Reported] (CD reference card) |
| `Alt-P` | Modem game, CD 1.03 | Re-establishes a dropped link | [Reported] (1.03 readme) |

### 9.2 Gameplay exploits and bugs

| Exploit / bug | How it works | Tag |
|---|---|---|
| **Castle-demolish stone and timber overflow** | With as little as 1 stone and 1 timber, start a small castle (one tower with a flag) and assign builders. Then *Extend this castle* with walls, towers and halls until the design calls for about 100 stone and 100 timber, build it without water, and immediately *Demolish this castle*. The merchant/inventory screen then shows over **65,000** stone and timber. The source warns to keep your treasury at or below about 30,000 crowns when doing this, or a glitch forces a restart. | **[Reported]** (Cyberly; the same trick is summarised by CheatCC, probably from the same reader submission). A second wording on the cheat sites says to leave the castle screen and demolish the castle *before it is built*. A further web search (December 2026) found no player report outside the cheat sites. The official 1994 readme's note that stone and wood are allocated to castles at the end of the season, not at once, may be why demolishing an unbuilt design pays out stone and timber it never received; that link is our guess. The figure quoted (65,473) is what a 16-bit counter shows when it wraps below zero, which fits how the game stores stone and wood (16-bit counts, per this repo's trainer research). This guide has not tested it. Save first. |
| **Peasants storm castles as well as knights** | In a siege assault every fighter has equal ability whatever his weapon, so take castles with cheap peasant fighters plus engines and keep your elite troops for the field. An Amiga reviewer found AI castles could be taken "by a band of peasants" for this reason. | [Verified] (official Castle Siege & Battle Manual + Amiga review) |
| **Feed your armies on the enemy** | Armies eat from the county they stand in, and armies eat before peasants. Park a large army in an enemy county and it lives off his stores and starves his peasants, while your own counties keep their food. The official Q&A even suggests it as a way to save supplies. | [Verified] (manual + Technical Supplement) |
| **Disposable mercenary armies** | A mercenary-only army may disband **in any county**, unlike conscripts, which must go home. Hire, fight one campaign, disband on the spot and stop paying wages. There is no conscription unhappiness either. | [Verified] (1994 readme + 1.03 readme) |
| **Starving neutrals join for free** | Marching any army across the border of a poor neutral county can make it ask to join without a fight. Annex starving neighbours with a token force. | [Verified] (manual + Technical Supplement) |
| **Walk into undefended rival counties** | A rival county with no army on its town cross falls the moment your army reaches the cross. The AI often leaves interior counties empty. | [Verified] (Technical Supplement + Let's Play) |
| **Relief-army trap** | While one army besieges, park a second one on the county's town cross. The AI keeps sending small (often peasant) armies to break the siege, and they run into it. | [Reported] (Let's Play) |
| **Strip captured castles for cash** | Demolish captured castles you will not defend and sell the returned stone and timber. Their prices stay fairly stable, and the money buys mercenaries or cattle. | [Reported] (Steam forum) |
| **Split/merge wage bug** | Splitting and recombining armies can make the game charge seasonal wages even when the treasury is empty. The unpaid troops then lose morale, and each split lowers morale further. Reorganise only when you have gold. | [Reported] (Steam forum) |
| **Unattackable army on a ruined castle** | An AI army moved onto a destroyed castle site and could neither be attacked nor attack. A one-off glitch. | [Reported] (Let's Play) |
| **Ranged + knights steamroller** | 200 mercenary crossbowmen plus 200 knights (about 10,000 crowns) beat almost anything, and AI armies tend to retreat from it. | [Reported] (Amiga review). Matches the Let's Play's experience with archers and knights. |

### 9.3 Save and file tricks

- **Unlimited saves.** The game saves as many games as disk space allows. Save before every attack, siege assault or big merchant purchase. If the battle or the season goes badly, reload and try again. **[Verified]** (manual)
- **Re-roll your start.** The starting county is assigned at random each game, and the *i* menu has a **restart** (castle) icon. Restart until you get the kind of start you want, central for fast growth or the south-west corner for a quiet one. **[Verified]** (manual + readme)
- **Back up your castle designs.** Your designs are stored in `BLUEPRT1.DAT` (this repo's RE notes). Copy it to keep favourite designs between installs or to share them. **[Reported]**
- **Modem games:** the game autosaves `LASTTURN.MSV` every turn, so a dropped connection does not lose the game. Only the master machine can save or load. **[Reported]** (1.03 readme)
- **Difficulty as a cheat.** Economy and Warfare levels are independent. Novice Economy with Limited Visibility off is the gentlest way to learn. Pushing Warfare down alone makes sieges and battles easier without changing the farming game. **[Verified]** (manual)
- **DOSBox speed.** The in-game Options panel has game-speed and scroll-speed sliders (100 % = fastest). If AI turns still drag, raise DOSBox's CPU cycles (`Ctrl+F12` in standard DOSBox; `Ctrl+F11` lowers them). This only shortens waiting. It does not change the rules.

For direct memory/save editing, see the [Lords of the Realm trainer](../LordsOfTheRealmTrainer/Trainer/README.md).

---

## 10. Sources

**This repository**

- `LordsOfTheRealmTrainer/docs/ReverseEngineering.md`: executable layout, the DIVERGANCE desync table, goods, unit and siege vocabulary recovered from the game's text files, merchant and lord names, file names, and the treasury/goods findings.
- `LordsOfTheRealmTrainer/Trainer/LordsGame.cs`: confirms weapons are tracked in batches of 50 and stone/wood/iron as 16-bit counts.
- `LordsOfTheRealmTrainer/docs/StrategyGuide.md`: earlier guide. Cross-checked, and corrected where the official documents disagree (see notes below).

**Official documentation (Impressions, 1994–95)**

- *Lords of the Realm* Game Manual (English), scan: <https://archive.org/details/Lords_of_the_Realm_-_Manual>
- *Burgbelagerungs- und Gefechtshandbuch* (Castle Siege & Battle Manual, German edition): <https://archive.org/details/00576-lords-of-the-realm-1994-burgbelagerungs-und-gefechtshandbuch>
- *Technisches Begleitheft mit Spielanleitung* (Technical Supplement & Tutorial, including Q&A and post-print rule changes, German edition): <https://archive.org/details/00577-lords-of-the-realm-1994-technisches-begleitheft-mit-spielanleitung>
- *Gefechtsübersichtskarte* (Battle Reference Card, with the unit attack/defence table): <https://archive.org/details/00579-lords-of-the-realm-1994-gefechtsubersichtskarte>
- *CD-ROM Referenzkarte* (CD install and new features): <https://archive.org/details/00581-lords-of-the-realm-1994-cd-rom-referenzkarte>
- `README` additional notes, 12 Oct 1994: <https://discmaster.textfiles.com/view/21962/PowerPlay0198.iso/Readlords.txt>
- CD-ROM Update 1.03 README, 28 Nov 1995: <https://discmaster.textfiles.com/view/33877/PCP%20-%20Special%20-%201997-01%20-%20Strategiespiele.bin/PATCHES/LORDSOF/README.TXT>

**Community and press**

- Amiga Format "Gamebusters" tips: <https://discmaster.textfiles.com/file/1030/amigaformatcd02.iso/comms/afwebpages/amigaformat/issue71/af71gamebusters/lor.html?html=true>
- Amiga review (lysator): <https://lysator.liu.se/amiga/al/guide/al101/LORDS_OF_THE_REALM.html>
- Steam community discussion by a long-time player: <https://steamcommunity.com/app/254920/discussions/0/1777136225013452984>
- Let's Play Archive, "Lords of the Realm" by Spermy Smurf: <https://archive.org/details/lparchive-epub-lords-of-the-realm> (original: <https://lparchive.org/Lords-of-the-Realm>)
- Cyberly cheat page: <https://www.cyberly.org/game-cheats/pc/lords-of-the-realm-1.html>
- CheatCC page (search summary only; the page refused automated access): <https://www.cheatcc.com/articles/lords-of-the-realm-cheats-codes-cheat-codes-walkthrough-guide-faq-unlockables-for-pc-pc/>
- GameRevolution cheat page (search summary only; the page refused automated access): <https://www.gamerevolution.com/?p=29578>
- CheatCC page with the same "nazis on parade" wording (search summary only; refused automated access): <https://www.cheatcc.com/?p=94589>
- Wikipedia: <https://en.wikipedia.org/wiki/Lords_of_the_Realm>
- GOG *Lords of the Realm Royal Edition*: <https://www.gog.com/en/game/lords_of_the_realm_royal_edition>
- Steam store page: <https://store.steampowered.com/app/254920/>

**Confidence legend**

- Mechanics in sections 2–4 come from the official manual, Technical Supplement, battle card and readme files unless a community source is named. Where the German Technical Supplement's post-print rule changes contradict the English manual, the rule changes are used: 32 counties, tithe per 100 people, food-slider colours, conquest via the town cross or castle site, adjacency rule.
- **[Verified] / [Reported]** apply in section 9 as defined there.
- Where this repo's earlier strategy guide disagrees with the official documents, the documents win. In particular, ale **cannot be brewed** (it is bought only), there are **five** difficulty steps, not three, and the **Knight**, not the Baron, is the most aggressive lord.
