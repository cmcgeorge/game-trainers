# Sid Meier's Colonization — Clue Book & Strategy Guide

*MicroProse Software, 1994 (design: Sid Meier, Brian Reynolds, Jeff Briggs, Douglas Caspian-Kaufman) · Covers: the original IBM PC DOS game (`VICEROY.EXE`) under DOSBox. The copy analysed in this repo reports itself as **version 2.25, 15-Sept-94**; differences in the later **v3.0** patch are noted where they matter. Not* Civilization IV: Colonization *(2008) or FreeCol.*

> **Spoiler levels.** Colonization has no plot to spoil. Section 5 is a campaign guide covering the whole road to independence; section 9 covers the built-in cheat menu and known exploits.

## Contents

1. [The game at a glance](#1-the-game-at-a-glance)
2. [Getting started](#2-getting-started)
3. [Controls](#3-controls)
4. [How the game works](#4-how-the-game-works)
5. [Campaign & scenario guide](#5-campaign--scenario-guide)
6. [Maps](#6-maps)
7. [Reference](#7-reference)
8. [Tips & strategy](#8-tips--strategy)
9. [Cheats & exploits (no trainer needed)](#9-cheats--exploits-no-trainer-needed)
10. [Sources](#10-sources)

---

## 1. The game at a glance

You are the Viceroy of England, France, Spain or the Netherlands in the New World, starting in **1492**
with a ship and a handful of colonists. You explore, found colonies, farm, mine, trap, refine and trade
with Europe, deal with eight native nations and three European rivals, and grow a society strong enough
to **declare independence and defeat the King's Royal Expeditionary Force (REF)**.

**Winning.** The manual is blunt: you win only by gaining independence. Any other ending is "inferior",
however good the score.

**The clock** (manual and the game's own messages):

- Declare independence **before 1800**, or the game ends for scoring in 1800 (you may keep playing, but
  nothing more is scored).
- If the War of Independence is still going on, the game ends in **1850** and the Continental Congress
  sues for peace.
- If you have no colonies at all from 1600 on, the Crown removes you as Viceroy.
- From 1600 there are two turns per year (spring and autumn).

**Losing the war.** You lose if the King's forces hold **all your ports**, **all your colonies**, or
**over 90% of your population**. You win when the REF is destroyed and you hold your colonies.

**Score** (manual):

| Item | Points |
|---|---|
| Each petty criminal or indentured servant | +1 |
| Each free colonist | +2 |
| Each skilled colonist | +4 |
| Each Founding Father in your Congress | +5 |
| Each 1,000 gold in the treasury | +1 |
| Each point of rebel sentiment (%) | +1 |
| Each native settlement you destroyed | −(difficulty + 1) |
| Independence won first | score doubled (+50% if one power beat you, +25% if two did) |
| Liberty bells produced after foreign intervention | +1 each |
| Declared before 1780 | bonus — the earlier the bigger |

The Hall of Fame ranks games by score adjusted for difficulty. Your epitaph names something after you,
from a disease or a stinging insect at the bottom of the scale up to a state, a capital, a nation — and
at the very top a continent.

**Versions.** The v3.0 patch (1995) fixed a list of bugs (several are exploitable in earlier builds,
see §9.2), added a **map editor** (`MAPEDIT`) and documented the **cheat mode** (§9.1). The repo's copy
(v2.25) predates it, but its executable already contains the same cheat mode (§9.1).

**Running it today.** Install to a folder and start with `COLONIZE.BAT` (it runs the opening and then
the game) under DOSBox. MicroProse's troubleshooting notes for lock-ups: `FILES=50`, `STACKS=9,256`,
and EMS memory available. No copy-protection quiz is described in the manual.

---

## 2. Getting started

### 2.1 Start-up choices

| Choice | Options |
|---|---|
| Map | **Start a Game in NEW WORLD** (random), **Start a Game in AMERICA** (the historical map), **CUSTOMIZE New World** (size, land, temperature, climate), Load Game |
| Difficulty | Discoverer · Explorer · Conquistador · Governor · Viceroy |
| Nation | English · French · Spanish · Dutch |
| Name | Type yours (the game suggests one) |

**Difficulty** (manual): Discoverer is for novices; Explorer has slightly stronger, smarter rivals and
less friendly natives; Conquistador is for experienced players; at Governor the rivals are evenly
matched with you; Viceroy "can be won, but not consistently". Difficulty also sets how many Tories a
colony tolerates before a production penalty (10 at Discoverer down to 6 at Viceroy) and the size of the
King's army.

### 2.2 The four nations

| Nation | Special power (manual) | Playing style |
|---|---|---|
| **English** | More immigrants than other nations | Fast population growth; good for a large colonial society |
| **French** | Can live among the natives more peacefully (native alarm builds more slowly) | Peaceful growth next to native villages; easy native training and trade |
| **Spanish** | +50% attack against native villages and cities | Conquest of the Aztec and Inca for treasure |
| **Dutch** | Stable prices in Amsterdam; start with a trading vessel (merchantman) | Trade-led economy; selling in bulk hurts your prices less |

### 2.3 Your first turns

1. **Sail west** and look for a coastal site with good land: food tiles (plains, grassland, prairie,
   savannah), forest for lumber, and if possible hills for ore. Coastal colonies get docks and fish.
2. **Found the first colony quickly** (B with a colonist). Put a colonist on the best food tile and
   another as a carpenter or lumberjack so construction can begin.
3. **Send the ship back to Europe** (sail into a sea lane, or use *Return to Europe*) to sell cargo and
   pick up colonists from the docks.
4. **Meet the natives** with your scout: *Ask to Speak with Chief* (gifts and maps), and note which
   villages teach which skills. Explore **Lost City Rumours** with the scout.
5. Build **docks**, a **stockade** only if you need one (see the stockade trap in §9.2), and start
   refining your first cash crop.

### 2.4 Recommended first game

Discoverer, Dutch or English, on the America map. The Dutch merchantman carries more cargo and your
prices hold up better; the English fill their docks with immigrants. Aim to declare independence well
before 1780.

---

## 3. Controls

Mouse and keyboard; everything except creating trade routes works from the keyboard (manual).

### 3.1 Menus and advisors

Open a menu with **Alt + its highlighted letter** (Alt-G = Game menu). Advisors work from anywhere:

| Key | Report |
|---|---|
| F1 | Terrain information (on the map); item information (in a colony) |
| F2 | Religious Adviser (crosses, immigration) |
| F3 | Continental Congress (rebel sentiment, Founding Fathers, REF size) |
| F4 | Labor Adviser (where every colonist type is) |
| F5 | Economic Adviser |
| F6 | Colony Adviser |
| F7 | Naval Adviser |
| F8 | Foreign Affairs Adviser |
| F9 | Indian Adviser |
| F10 | Current Colonization score |

### 3.2 Map commands

| Key | Command |
|---|---|
| Arrow keys / keypad | Move the active unit |
| A | Activate a unit |
| W | Wait (move it later this turn) |
| Space | No orders this turn |
| F | Fortify (+50% defence) |
| S | Sentry |
| B | Build a colony / join a colony |
| P | Pioneer: clear forest or plough field |
| R | Pioneer: build road |
| G | Go to a named place |
| T | Begin a trade route |
| L / U | Ship or wagon: load / unload the most valuable cargo |
| O | Ship: dump cargo overboard |
| Shift-D | Disband the active unit |
| V / M | View mode / Move mode |
| E | Europe screen |
| Z / X | Zoom in / out |
| H | Show hidden terrain |
| C | Centre the view |
| Esc | Exit game |

### 3.3 Colony screen

| Key | Command |
|---|---|
| Tab | Move between views |
| Arrows | Move within a view |
| Enter | Jobs menu for the selected colonist or unit |
| L | Load the most valuable cargo |
| = / + | Load all / some of the selected cargo |
| U | Unload a ship |
| − / _ | Unload all / some of the selected cargo |
| M, 1, 2, 3 | Multi-function display: toggle; Production, Units, Construction views |
| N | Production numbers on/off |
| C | Construction menu |
| B | Buy the current construction project |
| F1 | Information about the selected item |
| Esc | Back to the map |

### 3.4 Europe screen

Tab/arrows/Enter as above; **L** or **=** buys a full load of the selected cargo; **+** buys some;
**U** or **−** sells cargo from a ship.

---

## 4. How the game works

### 4.1 Colonists

| Type | Notes |
|---|---|
| Petty criminal | One manufactured good per turn in buildings; natives will not teach them |
| Indentured servant | Two manufactured goods per turn; natives **will** teach them |
| Free colonist | Three goods per turn; good in fields and workshops; born when a colony has 200+ surplus food |
| Skilled colonist | Very productive at their own trade, a free colonist at anything else |
| Indian convert | Good field worker, will not work in buildings; leaves if not put to work within 8 turns |

Ways to get experts: recruit or train them in Europe, teach them in your schools, learn from natives
(*Live Among the Natives*), or on-the-job experience. Schools also raise criminals to servants and
servants to free colonists. Four skills — **master sugar, tobacco and cotton planters and the expert
fur trapper** — cannot be hired in Europe (the game's data marks them unavailable).

### 4.2 Production and goods

Sixteen goods: Food, Sugar, Tobacco, Cotton, Furs, Lumber, Ore, Silver, Horses, Rum, Cigars, Cloth,
Coats, Trade Goods, Tools, Muskets.

| Raw | Finished | Buildings (house → shop → factory) | Expert |
|---|---|---|---|
| Sugar | Rum | Distiller's House → Rum Distillery → Rum Factory | Master Distiller |
| Tobacco | Cigars | Tobacconist's House → Shop → Cigar Factory | Master Tobacconist |
| Cotton | Cloth | Weaver's House → Shop → Textile Mill | Master Weaver |
| Furs | Coats | Fur Trader's House → Fur Trading Post → Fur Factory | Master Fur Trader |
| Ore | Tools | Blacksmith's House → Shop → Iron Works | Master Blacksmith |
| Tools | Muskets | Armory → Magazine → Arsenal | Master Gunsmith |
| Lumber | Hammers (construction) | Carpenter's Shop → Lumber Mill | Master Carpenter |
| — | Liberty bells | Town Hall (+ Printing Press → Newspaper) | Elder Statesman |
| — | Crosses | Church → Cathedral | Firebrand Preacher |

Factory-level buildings need **Adam Smith** in your Congress. Silver is sold raw. Horses breed in a
colony with a food surplus (Stables help). Each colonist working inside a colony **eats 2 food a turn**.

**Best terrain** (Colonizopedia): food grows best on **plains**; **grassland** for tobacco,
**prairie** for cotton, **savannah** for sugar; **hills** and **mountains** for ore (mountains also
silver); forests for furs and lumber (clearing a forest turns it into the matching open terrain).
Ploughing and rivers raise yields; special resources (prime timber, beaver, game, fishery, ore and
silver deposits, prime cotton, tobacco and sugar, wheat, minerals) raise them a lot.

### 4.3 Europe, immigration and taxes

- **Crosses** (churches, preachers) move immigrants from the recruitment pool to the docks. You can
  also pay to recruit, or hire trained experts from the "Royal University" (training prices in §7.3).
- **Prices** move with your trading: sell a lot of one good and its price drops. Prices in Amsterdam
  are more stable (the Dutch power).
- **Taxes.** The King raises your tax rate from time to time — after Europe purchases ("in recognition
  of your use of Crown resources"), after certain buildings, and on whim. Each demand lets you **kiss the
  royal pinky ring** (accept) or **hold a party** — the Sons of Liberty throw the named good into the sea,
  rebel sentiment rises, and that good is **boycotted** in your home port until you pay back taxes.
  **Jakob Fugger** wipes all boycotts.

### 4.4 Liberty bells and the Sons of Liberty

- Bells come from the town hall and its statesmen, boosted by printing presses and newspapers.
- **Rebel sentiment** (empire-wide, F3) is your bells averaged against population. You can declare at
  **50%**.
- **Sons of Liberty** (per colony): at **50%** every production in the colony gets **+1**; at **100%**
  another **+1**. The colony's population number is white below 50%, green above, blue at 100%.
- **Tory penalty:** too many Tories in a colony (10 at Discoverer, 6 at Viceroy) costs **−1** on all
  production.

### 4.5 Founding Fathers

Bells also elect Founding Fathers, one at a time, in five categories (Trade, Exploration, Military,
Political, Religious). Each costs more bells than the last. The game data gives each father a
likelihood of being offered in each century; **Fugger, Washington, John Paul Jones, Bolívar and
Las Casas** never appear before 1600. Full list in §7.4.

### 4.6 Natives

| Settlement | Tribes | Notes |
|---|---|---|
| Camps (nomadic) | Apache, Sioux, Tupi | Poorly defended, least valuable goods |
| Villages | Arawak, Cherokee, Iroquois | Better defended |
| Cities | Aztec, Inca | Best defended, richest; most likely to yield large treasure |

- Every tribe has a **capital** (gold star): better defended, more treasure, better goods. Everything
  you do to a capital — good or bad — counts more.
- **Homeland:** camps and villages claim the squares around them (radius 1), cities radius 2. Clearing,
  ploughing, building roads on or working that land without buying it angers them. **Peter Minuit**
  makes native land free.
- **Anger** rises when you attack them or demand tribute, and **alarm** rises with your nearby
  population, colony size and weapons. Trade, gifts and **missions** calm them; time heals.
- **Scouts** can *speak with the chief* (gifts, tales of nearby lands, what they buy and teach),
  *demand tribute*, or attack. **Colonists** can *live among the natives* to learn the village's skill
  — **each village teaches only once**, only to servants and free colonists, never to criminals or to
  colonists who already have a skill.
- **Missionaries** improve relations, convert natives into colonists, and can **incite** a tribe
  against a rival European power. Expert (Jesuit) missionaries do all of this better.
- Capturing a settlement may yield a **treasure train** (needs a galleon — six holds — to carry; or
  the King ships it from a coastal colony for a cut, §9.2).

### 4.7 Lost City Rumours

Exploring a rumour can produce (game text): a **Fountain of Youth** (immigrants line the docks), one of
the **Seven Cities of Cibola** (treasure), ruins with gold, **burial mounds** (empty, trinkets, great
treasure — or a furious tribe if they are sacred), a friendly chief's gift, survivors of a lost colony
who join you, a holy shrine that displeases a tribe, nothing — or **your expedition vanishes**.
A **seasoned scout** is better at exploring rumours (manual's skills chart), and **Hernando de Soto**
makes every rumour come out positive.

### 4.8 Combat

- Each unit has an attack and defence strength (§7.1). **An attacker in the wilderness always gets
  +50%** (surprise) — units in the open are vulnerable.
- **Terrain:** defenders in forest, hills and mountains get a bonus — but only against Europeans,
  because natives get the terrain bonus whenever they fight there.
- **Fortify:** +50% defence. **Stockade +100%, fort +150%, fortress +200%** for units inside.
- **Veterans:** +50%. Soldiers become veterans by winning, by schooling, or by buying them in Europe.
- **Artillery** is two-step: a defeated battery becomes a weaker "damaged" section.
- **European regulars get +50% when attacking a colony** (bombardment); you get the same once a
  foreign power intervenes for you.
- During the revolution the attacker of a colony gets a bonus equal to **his side's popular support in
  that colony** (attack a 60% Sons-of-Liberty colony and you get +60%; the King gets +40%).
- Colonial units get the **ambush bonus** against the King's troops outside colonies in suitable
  terrain.

### 4.9 The War of Independence

- Declare (Game menu) at 50%+ rebel sentiment. It cannot be undone; your home port closes.
- On declaration each colony **musters Continental Army** units from its veteran soldiers according
  to its Sons of Liberty: a colony under 50% is a Tory city and musters none; 90–100% musters many.
- **Custom houses** keep trading (with other ports) at **50%** of normal income.
- Bells now count toward **foreign intervention**: your advisor tells you how many bells a foreign power
  wants; reach it and it sends men-o-war and troops and you gain its bombardment bonus. Bells produced in
  colonies the King occupies raise **Tory** sentiment instead.
- The REF (shown on the F3 report) grows during the game. In the repo's shipped **Viceroy** saves it
  starts at **47 regulars, 25 cavalry, 14 men-o-war and 26 artillery** in 1492.

---

## 5. Campaign & scenario guide

### 5.1 Phase 1 — Landfall (1492–c.1550)

- Found one or two coastal colonies on good food land with forest nearby. Rivers help.
- Use the scout aggressively: chiefs' gifts, rumours (with de Soto if you can), and a map of which
  village teaches what.
- Send **indentured servants and free colonists** to live among natives: a servant who learns becomes
  an expert straight away. The planter skills and expert fur trapper are only available this way (or
  by experience) until you can teach them yourself.
- Sell furs, sugar, tobacco and cotton raw at first; buy tools; start a carpenter.

### 5.2 Phase 2 — Economy (c.1550–1650)

- Refine: one expert in a refining building beats several free colonists. Cigars, rum, cloth and coats
  sell far better than raw crops.
- Build docks (fish), schoolhouse, printing press, and a lumber mill. Get **Peter Stuyvesant** for
  custom houses, **Adam Smith** for factories, and **Pocahontas** if native relations go wrong.
- Grow by immigration (crosses), births (200 surplus food) and training.
- Decide your native policy and stick to it — the manual stresses consistency. Missions keep
  neighbours calm; conquest pays only if you are Spanish or have Cortés.
- Watch the tax rate. Hold parties on goods you no longer need to sell in Europe; never on tools,
  muskets or horses you still need to buy.

### 5.3 Phase 3 — Liberty (c.1650–1750)

- Build town halls with printing presses and newspapers; staff them with **elder statesmen**
  (train them at a university, or buy them in Europe).
- Recruit **Jefferson** (+50% statesmen bells), **Paine** (+bells equal to the tax rate) and
  **Bolívar** (+20% Sons of Liberty everywhere).
- Push every colony toward **100% Sons of Liberty**: +2 production, more Continental Army at
  declaration, and in the war the King gets no popular-support bonus there.
- Keep colonies compact; a few large, well-defended colonies are easier to hold than many small ones.

### 5.4 Phase 4 — Arming (before you declare)

- Stockpile **muskets and horses** and turn colonists into soldiers and dragoons; get veterans (school
  or Europe). Buy or build **artillery**.
- Fortify coastal colonies (fort, then fortress); the King's men-o-war land troops next to them.
- **Paul Revere** lets a colony with stored muskets arm a colonist automatically when attacked;
  **George Washington** promotes every winning non-veteran.
- A fan guide's readiness target: 75%+ rebel sentiment, a fortress at each port, about 3 artillery and
  3 veteran dragoons per colony (CivFanatics; treat as a rule of thumb).

### 5.5 Phase 5 — Revolution

- **Declare early for score** (bonus before 1780; doubled if you are the first power to win), but only
  once you can defend your ports.
- When REF troops land, **attack them in the open on your turn**: your attack gets the wilderness
  bonus and, outside colonies in suitable terrain, the colonial ambush bonus; their bombardment bonus
  only applies when *they* attack a colony.
- Keep artillery and fortified soldiers inside the colonies; strike from inside with dragoons and
  Continental cavalry, then pull back.
- Keep producing bells for **foreign intervention**.
- Do not let the King take more than 90% of your population, every port, or every colony.

### 5.6 Playing each nation

| Nation | Plan |
|---|---|
| English | Build churches and preachers early: the immigration bonus turns crosses into a population lead. William Brewster lets you pick which immigrant comes. |
| French | Settle next to native villages, learn every skill they teach, convert natives with missions. Low alarm lets you work more land safely. |
| Spanish | Find the Aztec and Inca, take their cities (capitals hold the most treasure), and ship the treasure home; Hernán Cortés makes conquered settlements always yield more treasure and ships it free. |
| Dutch | Run a trading economy: the merchantman and stable prices let you sell large volumes. Jan de Witt adds trade with foreign colonies. |

---

## 6. Maps

There are no fixed maps in a normal game: **NEW WORLD** generates a random continent (CUSTOMIZE lets you
set its size, land mass, temperature and climate). **AMERICA** uses the historical map with the native
nations seeded from the game's historical dispersal chart (`TRIBE.TXT`):

| Region of the America map | Tribes |
|---|---|
| Great Plains and the northwest | Sioux |
| Southwest and northern Mexico | Apache |
| Northeast woodlands and Great Lakes | Iroquois |
| Southeast | Cherokee |
| Central Mexico | Aztec |
| Caribbean islands and coasts | Arawak |
| Andes | Inca |
| Amazon basin and Brazil | Tupi |

The standard map is 58 × 72 squares including a one-square border. The v3.0 patch adds `MAPEDIT.EXE`;
custom maps are played through *Start a Game in AMERICA*, which then asks which map to use (the
readme recommends at most 84 native villages and about 15 land masses).

No map images are included in this guide: the random maps change every game, and no verified image of
the AMERICA map is available in this repo.

---

## 7. Reference

### 7.1 Units

From the game's own data file (`NAMES.TXT`): attack / defence ("combat"), movement, cargo holds.

| Unit | Attack | Defence | Moves | Holds | Notes |
|---|---:|---:|---:|---:|---|
| Colonist | 0 | 1 | 1 | — | |
| Soldier | 2 | 2 | 1 | — | Colonist + 50 muskets; veterans +50% |
| Pioneer | 0 | 1 | 1 | — | Colonist + tools; clears, ploughs, builds roads |
| Missionary | 0 | 1 | 2 | — | |
| Dragoon | 3 | 3 | 4 | — | Soldier + horses |
| Scout | 1 | 1 | 4 | — | Colonist + horses |
| Artillery | 7 | 5 | 1 | — | Two-step unit |
| Wagon train | 0 | 1 | 2 | 2 | Overland trade |
| Treasure train | 0 | 0 | 1 | — | Needs six holds (a galleon) |
| Continental Army | 4 | 4 | 1 | — | After declaring |
| Continental Cavalry | 5 | 5 | 4 | — | |
| King's Regulars | 5 | 5 | 1 | — | REF |
| King's Cavalry | 6 | 6 | 4 | — | REF |
| Caravel | 0 | 2 | 4 | 2 | |
| Merchantman | 0 | 6 | 5 | 4 | |
| Galleon | 0 | 10 | 6 | 6 | The only ship that carries treasure |
| Privateer | 8 | 8 | 8 | 2 | Flies no national flag |
| Frigate | 16 | 16 | 6 | 4 | |
| Man-o-War | 24 | 24 | 5 | 6 | REF only (the manual says 6 moves) |
| Braves / armed / mounted / mounted armed | 1/2/2/3 | 1/2/2/3 | 1/1/4/4 | — | Natives |

### 7.2 Buildings

Hammers / tools / minimum colony size, from `NAMES.TXT` in the v2.25 copy.

| Building | Hammers | Tools | Min. pop. |
|---|---:|---:|---:|
| Stockade / Fort / Fortress | 64 / 120 / 320 | 0 / 100 / 200 | 3 / 3 / 8 |
| Armory / Magazine / Arsenal | 52 / 120 / 240 | 0 / 50 / 100 | 1 / 8 / 8 |
| Docks / Drydock / Shipyard | 52 / 80 / 240 | 0 / 50 / 100 | 1 / 4 / 8 |
| Town Hall (3 levels) | 64 / 64 / 120 | 0 / 50 / 100 | 1 / 4 / 8 |
| Schoolhouse / College / University | 64 / 160 / 200 | 0 / 50 / 100 | 4 / 8 / 10 |
| Warehouse / Expansion | 80 / 80 | 0 / 20 | 1 / 1 |
| Stable | 64 | 0 | 1 |
| Custom House | 160 | 50 | 1 |
| Printing Press / Newspaper | 52 / 120 | 20 / 50 | 1 / 4 |
| Weaver / Tobacconist / Distiller: house, shop, factory | 64 / 64 / 160 | 0 / 20 / 100 | 1 / 1 / 8 |
| Fur trader: house, trading post, factory | 56 / 56 / 160 | 0 / 20 / 100 | 1 / 1 / 6 |
| Carpenter's Shop / Lumber Mill | 39 / 52 | 0 / 0 | 1 / 3 |
| Church / Cathedral | 64 / 176 | 0 / 100 | 3 / 16* |
| Blacksmith: house, shop, Iron Works | 64 / 64 / 240 | 0 / 20 / 100 | 1 / 1 / 8 |

\* The v3.0 patch lowered the Cathedral's requirement to 8, "as stated in the manual".

### 7.3 Experts: where to train them

School level and Europe training price from `NAMES.TXT` (— = cannot be bought in Europe).

| Expert | School | Europe price |
|---|---|---:|
| Expert Farmer | Schoolhouse | 1,100 |
| Expert Fisherman | Schoolhouse | 1,000 |
| Expert Lumberjack | Schoolhouse | 700 |
| Expert Ore Miner | Schoolhouse | 600 |
| Expert Silver Miner | Schoolhouse | 900 |
| Master Carpenter | Schoolhouse | 1,000 |
| Hardy Pioneer | Schoolhouse | 1,200 |
| Seasoned Scout | Schoolhouse | — |
| Expert Fur Trapper | Schoolhouse | — (learn from natives) |
| Master Sugar / Tobacco / Cotton Planter | College | — (learn from natives) |
| Master Distiller | College | 1,100 |
| Master Tobacconist | College | 1,200 |
| Master Weaver | College | 1,300 |
| Master Fur Trader | College | 950 |
| Master Blacksmith | College | 1,050 |
| Master Gunsmith | College | 850 |
| Veteran Soldier | College | 2,000 |
| Veteran Dragoon | College | — |
| Firebrand Preacher | University | 1,500 |
| Elder Statesman | University | 1,900 |
| Jesuit Missionary | University | 1,400 |

Immigrant classes and their passage costs in the data: petty criminals 300, indentured servants 400,
peasant farmers 600, skilled craftsmen 800, hardy pioneers 1,450, town merchants 1,500, trained
mercenaries 1,900, educated elite 2,000.

### 7.4 Founding Fathers

Effects from the manual; "Before 1600" = whether the game data allows the father to be offered in the
1500s.

| Father | Category | Effect | Before 1600 |
|---|---|---|---|
| Adam Smith | Trade | Factory-level buildings | Yes |
| Jakob Fugger | Trade | Forgives all boycotts (no back taxes) | No |
| Peter Minuit | Trade | Native land is free | Yes |
| Peter Stuyvesant | Trade | Custom houses | Yes |
| Jan de Witt | Trade | Trade with foreign colonies; detailed foreign reports | Yes |
| Ferdinand Magellan | Exploration | +1 move for all ships; shorter trips to Europe | Yes |
| Francisco Coronado | Exploration | Reveals all existing colonies and their surroundings | Yes |
| Hernando de Soto | Exploration | Lost City Rumours always positive; wider sight | Yes |
| Henry Hudson | Exploration | Fur trappers +100% | Yes |
| Sieur de La Salle | Exploration | Free stockade in every colony that reaches 3 | Yes |
| Hernán Cortés | Military | Conquered settlements always yield (more) treasure; free transport | Yes |
| George Washington | Military | Winning non-veteran soldiers and dragoons are upgraded | No |
| Paul Revere | Military | Undefended colonies arm a colonist with stored muskets | Yes |
| Francis Drake | Military | Privateers +50% | Yes |
| John Paul Jones | Military | A free frigate | No |
| Thomas Jefferson | Political | Statesmen +50% bells | Yes |
| Pocahontas | Political | Resets native tension to content; alarm builds half as fast | Yes |
| Thomas Paine | Political | Bells + tax rate % in all colonies | Yes |
| Simón Bolívar | Political | +20% Sons of Liberty in all colonies | No |
| Benjamin Franklin | Political | King's European wars no longer spread to the New World; Europeans always offer peace | Yes |
| William Brewster | Religious | Choose which immigrant comes; no criminals or servants | Yes |
| William Penn | Religious | Crosses +50% | Yes |
| Jean de Brébeuf | Religious | All missionaries act as experts | Yes |
| Juan de Sepúlveda | Religious | Subjugated natives convert more often | Yes |
| Bartolomé de las Casas | Religious | All existing converts become free colonists | No |

### 7.5 Native tribes

| Tribe | Level | Trade treasure (game data) |
|---|---|---|
| Inca | Civilised (cities) | Jewelled relics |
| Aztec | Advanced (cities) | Gold bars |
| Arawak | Agrarian (villages) | Bone jewellery |
| Iroquois | Agrarian (villages) | Wood carvings |
| Cherokee | Agrarian (villages) | Turquoise |
| Apache | Semi-nomadic (camps) | Beads |
| Sioux | Semi-nomadic (camps) | Beads |
| Tupi | Semi-nomadic (camps) | Gems |

### 7.6 Independent nations

Win the war and your colonies become the **United States of America** (English), **Republic of
Quebec** (French), **Republic of Mexico** (Spanish) or **Republic of Surinam** (Dutch).

---

## 8. Tips & strategy

- **One expert beats several amateurs.** Put experts in their own jobs; move free colonists into
  schools and fields.
- **Food first.** Each colonist inside eats 2 food; a 200-food surplus produces a new colonist.
- **Refine before you sell**, and spread sales across goods to keep prices up.
- **Learn from every village** — each teaches once. Use servants, not free colonists, where you can.
- **Avoid stockades in tiny colonies** you may want to empty later (the stockade trap, §9.2), and think
  twice before taking La Salle.
- **Keep the natives calm** with missions and trade unless you mean to conquer; burning settlements
  costs score (−(difficulty+1) each).
- **Bells early** — they compound: production bonuses, Founding Fathers and the declaration all come
  from them.
- **Declare from strength**, ideally at 100% in your key colonies, with fortresses on the coast.
- **Fight in the open, defend in fortresses.** Never leave artillery outside a colony.
- **Common mistakes:** spreading too many small colonies; holding a party on a good you still need to
  buy; letting the tax rate drift up through constant small purchases; declaring with Tory colonies
  (no Continental Army there, and the King gets a big bonus attacking them).

---

## 9. Cheats & exploits (no trainer needed)

### 9.1 Built-in cheat codes, debug modes and launch switches

**Cheat mode.** With the main map on screen, hold **Alt** and type **W, I, N** (Alt-W, Alt-I, Alt-N in
succession — the letter keys, not the Windows key). A **CHEAT** menu appears on the menu bar; **Alt-W**
turns it off again. **[Verified]** — documented by MicroProse in the v3.0 readme and confirmed by GOG
forum users; the game's own `MENU.TXT` and `DEBUG.TXT` define the menu.

**It works in v2.25 too.** **[Verified — this repo's disassembly of the v2.25 `VICEROY.EXE`]** The
v3.0 readme presents these "development tools" as newly opened up, but the 15-Sept-94 v2.25 executable
already contains the whole sequence. The map's key handler counts Alt-W, then Alt-I, then Alt-N. Any
other key resets the count, and the third key toggles a "cheat" bit in the game-options word and redraws
the menu bar. While the bit is set, pressing Alt-W again (or Alt-I, Alt-K or Alt-N) clears it. The
colony-screen and Europe-screen hot keys below are gated by the same bit. So type the three keys
cleanly, one after another, with nothing in between. That may explain the GOG users who report it
not working. The bit sits in the game-options word that is written into saves, so a game saved with
cheat mode on should still have it when you load it. That last point is a reading of the save format,
not play-tested. The readme warns the tools are unpolished — "use these tools at your own risk".

| CHEAT menu item | Hot key | Effect (v3.0 readme) |
|---|---|---|
| Create Unit | Shift-F1 | Create any unit (pick *Foreign Unit* first to make another nation's). Stacking different nationalities in one square may cause problems. |
| Debug Info Flags | Shift-F2 | Developer overlays (anger levels, AI movement, supply and demand, AI plans) |
| Reveal Map | Shift-F4 | Show any nation's view or the whole map, including inside foreign colonies; *No special view* resets |
| Set Human Player | Shift-F5 | Switch sides, or choose *None* to let the AI play everyone (optionally fully automated; hold the mouse button to regain control at the end of the Dutch turn) |
| Kill Indians | Shift-F6 | Wipes out a chosen tribe |
| Advance Revolution Status | Shift-F7 | Raises rebels to 50%; if already 50%, starts the revolution; then forces foreign intervention; then gives immediate victory |
| Show Strategy / Show Colony Sites / Test Routine / Sound Test / Memory Check | Shift-F8 / F9 / F10 | Developer views |

With the cheat menu active:

| Where | Key | Effect |
|---|---|---|
| Map, View mode | Shift-D | Disband anything — foreign units, any colony, even a native village |
| Colony screen | T | Add a colonist |
| Colony screen | S | Make the selected colonist an expert in his current job |
| Colony screen | $ | +1,000 gold |
| Colony screen | % / ^ | +100 / −100 of the selected commodity |
| Colony screen | ! | All possible buildings |
| Colony screen | Space | A free production turn for this colony |
| Europe screen | $ | +1,000 gold |
| Europe screen | [ / ] | Tax rate −1% / +1% |

**Does cheating affect the score?** The readme does not say. In this repo's reading of the v2.25 code,
the cheat bit is tested only by the cheat menu, its hot keys and the developer displays. No use of it was
found in the scoring code. But the scoring routine itself was not traced, so "no score penalty" is
**unconfirmed**.

**Developer switches that start a game in cheat mode** (v2.25). **[Verified — disassembly]**, not
play-tested. When a new game is set up, the game switches the cheat bit on from turn 1 if either of these
is true:

- `VICEROY.EXE` was started with the switch **`-K`** (or `/K`; the parser accepts `-` or `/`). From
  inside the DOSBox game folder: `VICEROY -K`. Normally `COLONIZE.BAT` starts the intro program
  (`OPENING`), which then runs `VICEROY -o`. To pass the switch, launch `VICEROY` yourself; adding `-o`
  as well (`VICEROY -o -K`) mimics the normal start. Whether the game starts cleanly this way was not
  tested.
- The DOS environment variable `USERNAME` begins with **`BREYNOLDS`** — Brian Reynolds, one of the
  designers. In DOSBox, type `SET USERNAME=BREYNOLDS` before starting the game; DOSBox does not pass on
  your Windows user name.

Neither works in demo mode (`-D`, used by `COLDEMO.BAT`). Typing Alt-W, I, N during play does the same
job, so these switches only save you the key presses.

**Map editor** (v3.0 only): run `MAPEDIT` from the game folder; play the map through *Start a Game in
AMERICA*. **[Verified]** — v3.0 readme and its `MAPEDIT.TXT`. It is not in the repo's v2.25 copy.

**Other reported switches.** A hidden "Spring" nation and editing `NAMES.TXT` are mentioned on cheat
sites but are unconfirmed; the data files themselves warn that altering them "may cause the game to
malfunction". **[Reported]**

### 9.2 Gameplay exploits and bugs

| Exploit / bug | Details | Tag |
|---|---|---|
| **Boycott bypass with U** (pre-v3.0) | In early versions the **U** (unload) key on the Europe screen sold boycotted goods anyway. Fixed in v3.0. | **[Verified]** — v3.0 fix list ("The 'U'nload key working during a boycott") and a cheat site |
| **Tax rate resets on load** (pre-v3.0) | Older versions reset your tax rate (to 0%) when a game was reloaded. Fixed in v3.0. | **[Verified]** — v3.0 fix list and a 1990s Colonization FAQ |
| **Cathedral needs 16 colonists** (pre-v3.0) | The data in v2.25 requires population 16, not the manual's 8; v3.0 corrected it. Not an exploit, but a trap for planners. | **[Verified]** — v3.0 fix list and this copy's `NAMES.TXT` |
| **War never ends after sinking the last man-o-war** (pre-v3.0) | If you sink the King's last man-o-war the REF can no longer be ferried and the game would not end. Fixed in v3.0. | **[Verified]** — v3.0 fix #9 and a fan tips page |
| **Custom houses ignore boycotts** | In the original game a custom house reportedly kept exporting boycotted goods (FreeCol keeps this as an optional "classic" rule). | **[Reported]** — FreeCol documentation; a CivFanatics question went unanswered |
| **Minimise the Crown's cut of treasure** | The Crown always takes a share; how big depends on who carries the treasure (this repo's disassembly of the v2.25 treasure routines):<br>• **Your own galleon** to Europe: the Crown takes your **current tax rate, capped at 50%**.<br>• **The King's ships, without Cortés**: the **larger** of 50% + 5% per difficulty step (Discoverer 50%, Explorer 55%, Conquistador 60%, Governor 65%, Viceroy 70%) and **twice your tax rate**, capped at 90%.<br>• **The King's ships, with Cortés**: free transport, and the cut is just your **tax rate** (capped at 90%).<br>• **After you declare independence**: the treasure is sold to "foreign agents" for its full value.<br>So with a low tax rate your own galleon is by far the best deal. Without Cortés, the King's offer costs at least half the treasure. A fan trick: found a throwaway coastal colony next to the treasure, let the King ship it, then abandon the colony. | Formula **[Verified]** — v2.25 code plus the game's own messages ("Crown takes N% share"); it matches the community's "50%, up to 70%" figure for the default case. Throwaway-colony trick **[Reported]** |
| **Servants straight to experts** | Natives will teach indentured servants, and a taught servant becomes a skilled colonist at once — skipping the servant → free colonist → expert ladder. Each village teaches only once. | **[Verified]** — manual and game text |
| **De Soto rumour farming** | With Hernando de Soto every Lost City Rumour is positive; leave rumours unexplored until you have him, then sweep them with a fast scout. | **[Verified]** — manual/Colonizopedia; the "take Cortés and De Soto first for money" advice is from CivFanatics |
| **Privateer raids during peace** | Privateers fly no flag; the manual says their sponsors "claim no knowledge of their actions". A fan guide reports that attacking with a privateer does not break a peace treaty. | **[Verified]** — manual plus a fan tips page |
| **Missionary before conquest** | A mission placed in a village before you attack it converts some of the natives who flee. | **[Reported]** — CivFanatics thread |
| **Tools price lag** | One player reports that tools given to colonists on the Europe docks do not move the European price until the next turn, allowing cheap bulk buying. | **[Reported]** — single CivFanatics post |
| **Stockade trap** | Once a colony has a stockade, fort or fortress you cannot voluntarily reduce its population below three. With **La Salle**, every colony that reaches 3 gets a free stockade — and is locked in. | **[Verified]** — game text and the manual's La Salle entry |
| **Rebel sentiment is score** | Every point of rebel sentiment is a point of score, and declaring first doubles everything — so bells are worth more than gold (1 point per 1,000) at the end. | **[Verified]** — manual's scoring rules |
| **The AI gets free goods** | AI colonies reportedly receive free tools and muskets when founded — expect them to arm faster than you. | **[Reported]** — fan tips page |

### 9.3 Save and file tricks

- **Saves** are `COLONY00.SAV`–`COLONY09.SAV` in the game folder (the autosave uses slot 9). Copy them
  to keep backups before risky attacks or declaring independence. The format is a flat little-endian
  memory serialization with **no checksum and no encryption**. **[Verified]** — this repo's save-format analysis.
- **Save layout and treasury:** The file begins with a 158-byte (`0x9E`) header, followed by four 52-byte
  player records and a 24-byte block, putting colony records at `0x186`. Because sections after the header
  are count-addressed, nation records begin at `0x186 + 202 · colony_count + 28 · unit_count`. The player's
  treasury is a 32-bit little-endian integer at offset `0x2A` of their nation block. If editing by hand,
  cap gold at 999,999,999 to avoid pushing the UI tax display off-screen. A wandering Treasure unit's value
  is not in the treasury; it is stored in that unit's `profession` byte as `gold / 100` (e.g. `0x32` = 5,000 gold).
  **[Verified]** — confirmed empirically and against executable disassembly.
- **Retire vs Exit.** *Retire* (Game menu) scores the game and offers the Hall of Fame; *Exit* quits
  without scoring. **[Verified]** — manual and in-game menu behaviour.
- **Difficulty.** Lower levels give a smaller REF and tolerate more Tories (10 at Discoverer vs 6 at
  Viceroy). **[Verified]** — manual and scoring rules.
- **DOSBox.** Colonization is turn-based, so emulated speed only affects animation and scrolling; if the
  game locks up, follow the readme's memory advice (`FILES=50`, `STACKS=9,256`, EMS enabled). **[Verified]** — official v3.0 readme.

For direct memory/save editing, see the [Colonization trainer](../ColonizationTrainer/README.md).

---

## 10. Sources

**Confidence legend.** **[Verified]** = confirmed by two independent sources or by the game's own data
files and this repo's analysis. **[Reported]** = one source only. Outside §9, rules come from the manual
and the game's data files unless marked.

**This repository and the game's own files**

- `ColonizationTrainer/docs/Colonization-Reverse-Engineering.md` — save format, REF fields, version
  details.
- `ColonizationTrainer/docs/Colonization-Strategy-Guide.md` — the earlier guide (see corrections).
- The game's data files in the repo's local game folder: `NAMES.TXT` (units, buildings, training,
  fathers, tribes), `GAME.TXT` (messages: rumours, taxes, treasure, deadlines, scoring, epitaphs),
  `MENU.TXT` and `DEBUG.TXT` (the CHEAT menu), `PEDIA.TXT`, `TRIBE.TXT`; `VICEROY.EXE` version string
  "2.25 / 15-Sept-94"; the shipped `COLONY00.SAV` (Viceroy REF size).
- A disassembly of that v2.25 `VICEROY.EXE`, made for this guide with a standard x86 disassembler. It
  covers the map key handler (the Alt-W, I, N sequence and the cheat bit in the game-options word that
  the RE notes list at save offset `0x12`), the command-line parser and new-game set-up (`-K`, the
  `USERNAME` check, demo mode), and the two treasure routines: the King's transport offer and
  treasure arriving in Europe, with the Crown's share. Nothing was patched or run.

**Manual and readme**

- Manual (full text): <https://archive.org/stream/Sid_Meiers_Colonization_manual/Sid_Meiers_Colonization_manual_djvu.txt>
- Version 3.0 readme (fixes, map editor, cheat mode): <https://pieter.com/assets/c/GAMES/COL/README.TXT>;
  1995 copy: <https://discmaster.textfiles.com/view/33878/PC-Player%20-%20Special%20-%201997-01.iso/PATCHES/COLONIZA/2/README.TXT>

**Web**

- GOG forum, "cheat mode": <https://www.gog.com/forum/colonization_sid_meiers/cheat_mode>
- Tomasz Węgrzanowski, "Colonization tips": <https://t-a-w.blogspot.com/2007/05/?m=0>
- CivFanatics, strategy tips: <https://forums.civfanatics.com/threads/wayback-machine-some-strategy-tips.106495/>
- CivFanatics, custom houses: <https://forums.civfanatics.com/threads/custom-houses.33643/>
- CivFanatics, tools trading scheme: <https://forums.civfanatics.com/threads/tools-trading-scheme-for-the-original-col.287863>
- FreeCol documentation (classic rules): <https://freecol.sourceforge.io/docs/node50.html>
- Colonization FAQ (Finnish CD archive): <https://discmaster.textfiles.com/view/33537/Suomen-CD-Gamer-35.iso/COL_FAQ.TXT>
- Cyberly cheat page: <https://www.cyberly.org/game-cheats/pc/colonization.html>

**Corrections to earlier material in this repo** (`Colonization-Strategy-Guide.md` and the trainer's
in-app digest):

- The deadline is not simply "win by 1850 or lose": you must **declare before 1800** or the game ends
  for scoring in 1800; 1850 is the hard stop only if the war is already under way.
- The native-destruction score is **−(difficulty + 1) per settlement destroyed**, not "+1 per
  settlement destroyed, − difficulty level".
- The Cathedral needs a population of **16** in the v2.25 data (8 only after the v3.0 patch).
- The REF figures quoted for Viceroy (47 regulars, 25 cavalry, 26 artillery, 14 men-o-war) match the
  shipped Viceroy save; the Discoverer figures in the earlier guide could not be confirmed and are
  omitted.
- France's and Spain's extra starting units (a hardy pioneer, a veteran soldier) are not stated in the
  manual and could not be confirmed.
