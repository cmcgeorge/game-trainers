# Sid Meier's Civilization III: Conquests — Clue Book & Strategy Guide

*Firaxis Games / Atari, 2003 · Covers: Windows, the Steam "Civilization III Complete" package running* Conquests *with the final official patch, ruleset v1.22 (`Civ3Conquests.exe`). Most of the epic-game advice also applies to Conquests on CD at v1.22.*

> **Spoiler levels.** Civilization III has no plot. Section 5 covers the epic game phase by phase and each of the nine Conquests scenarios (including their victory conditions and playable sides); section 9 covers the built-in Debug Mode and known exploits.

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

Civilization III is a turn-based 4X game: found cities, explore, research technologies, build
improvements and wonders, trade and fight, from 4000 BC to the near future. *Conquests* (the second
expansion) adds seven civilizations, two new civilization traits (Agricultural, Seafaring), two new
governments (Feudalism, Fascism), new victory modes and **nine historical "conquests"** — standalone
scenarios with their own rules and victory points.

**Ways to win** (Civilopedia, Victory Conditions; press **F8** for the Victory Status screen):

| Victory | Requirement |
|---|---|
| Conquest | Eliminate every other civilization |
| Domination | Own a set share of the world's land and population (the game-setup defaults in `conquests.ini` are **66% land and 66% population**; the Civilopedia text says 70%) |
| Space race | Build the Apollo Program, then the ten spaceship parts, and launch first to Alpha Centauri |
| Cultural | **20,000** culture in one city, or an empire total that scales with map size: 60,000 tiny, 80,000 small, 100,000 standard, 130,000 large, 160,000 huge |
| Diplomatic | Be elected leader at the United Nations (needs a majority of all votes) |
| Histographic | If nobody has won by **2050**, the best average score over the whole game wins |

Optional modes: **Regicide** (lose your King unit and you are out), **Mass Regicide**, **Elimination**
(lose any city and you are out), **Wonder Victory** (game ends when all great wonders are built; winner
on victory points), **Capture the Princess**, and **Victory Locations** (both scored in victory points).

**Version notes.** v1.22 (April 2004) is the final patch; it needs v1.20 underneath and its saves
cannot be loaded in earlier versions. v1.20's fix list includes three things players had been
exploiting (see §9.2): the "double gold" bug, the Forbidden Palace corruption error, and the Secret
Police HQ keeping its bonus after leaving Communism. The Steam Complete package also contains vanilla
Civilization III and *Play the World*; this guide covers the Conquests executable only.

**Running it today.** Launch "Conquests" from the Steam package. In `conquests.ini` (in the
Conquests folder), `KeepRes=1` keeps your desktop resolution and `Video Mode=` sets another one.
Holding **Shift** (or, since v1.20, turning on **Caps Lock**) skips unit animations during AI turns.

---

## 2. Getting started

### 2.1 Setting up a game

1. **World**: size, land mass, water coverage, climate, temperature and age, barbarian activity. Since
   v1.20 you can type a **seed** (top right of the world screen) to regenerate a world exactly, and
   **Play Last World** re-creates your previous random map.
2. **Players**: pick your civilization, opponents and difficulty, and the victory conditions you want.
3. **Difficulty**: Chieftain, Warlord, Regent, Monarch, Emperor, Demigod, Deity, Sid (§7.2).

### 2.2 Picking a civilization

Every civ has **two traits**, starts with two free technologies (one per trait) and has a **unique
unit** (full table in §7.1). Traits, from the Civilopedia:

| Trait | Effect |
|---|---|
| Agricultural | Cheaper "agricultural" improvements (e.g. aqueduct); the city-centre square and irrigated desert give +1 food |
| Commercial | Extra commerce on city-centre squares; less corruption |
| Expansionist | Starts with a scout and can build more; minor barbarians are friendlier |
| Industrious | Workers finish jobs faster; extra shields on city-centre squares |
| Militaristic | Cheaper military improvements (e.g. barracks); units gain combat experience faster |
| Religious | Short anarchy when changing government; cheaper religious improvements (temples, cathedrals) |
| Scientific | Cheaper scientific improvements (libraries, research labs); a free technology at the start of each era |
| Seafaring | Commerce bonus on the centre square of coastal cities; cheaper harbors and commercial docks; faster ships that are less likely to sink |

**Good first civs.** Anything Agricultural, Industrious or Religious is forgiving: food, worker speed
and cheap government changes all matter from turn one. Egypt (Religious/Industrious), the Celts
(Agricultural/Religious), the Iroquois (Agricultural/Commercial) and the Maya (Agricultural/Industrious)
are comfortable picks.

### 2.3 The first 50 turns

1. **Found the capital on turn 1** unless a clearly better site is one move away.
2. Build order: warrior → settler → warrior → settler, with workers in between. Your first priority is
   **more cities**.
3. Pick sites on **rivers and coasts**: a city next to fresh water never needs an aqueduct to grow
   past size 6 (Civilopedia), and the coast allows a harbor.
4. Settle reasonably close together; overlapping city radii are fine.
5. Leave **Despotism** as soon as you can: its tile penalty (any square producing more than two food,
   shields or commerce loses one) holds back everything.
6. Meet your neighbours, swap communications and technologies, and keep your military just strong
   enough not to look weak.

---

## 3. Controls

From the in-game Civilopedia ("Hotkeys" entries).

### 3.1 Game controls

| Key | Action |
|---|---|
| **Shift+Enter** | End turn |
| Ctrl+S / Ctrl+L | Save / load game |
| Ctrl+Shift+Q | Start a new game |
| Ctrl+Q | Retire |
| Esc | Quit |
| Ctrl+C | Civilopedia |
| C | Centre the map on the active unit |
| H | Centre on your capital |
| Z | Zoom in / out |
| Ctrl+G | Map grid on/off |
| Ctrl+Shift+M | Clear map |
| Shift+L | Locate a city |
| F1 | Domestic advisor |
| F2 | Trade advisor |
| F3 | Military advisor |
| F4 | Foreign advisor |
| F5 | Cultural advisor |
| F6 | Science advisor |
| F7 | Wonders of the World |
| F8 | Victory status |
| F9 | Palace |
| F10 | Spaceship |
| F11 | Demographics |
| Ctrl+P / Shift+S | Preferences / audio preferences |
| Shift+G | Change government (revolution) |
| Shift+M | Change mobilization |
| Ctrl+E / Shift+E / Ctrl+Shift+E | Establish embassy / use embassy or spy / plant spy |
| Shift+D | Diplomatic contact |
| E (with a spy/embassy) | Espionage |

**City window:** H hurries production, Shift+click adds to the build queue, G opens the governor.

### 3.2 Unit commands

| Key | Action |
|---|---|
| Keypad 1–9 | Move (Num Lock on) |
| Space | Hold (do nothing this turn) |
| W | Wait until the end of the turn |
| F | Fortify / garrison / sleep |
| Y / Shift+Y | Sentry / sentry until enemy contact |
| G | Go to |
| X or J / Ctrl+X or Ctrl+J | Stack go-to / stack go-to with same units |
| L | Load / unload |
| E | Explore |
| D | Disband |
| Shift+P | Pillage |
| B | Bombard (artillery); build army (leader); build or join a city (settler/worker) |
| P | Airdrop / precision strike |
| T | Airlift |
| U / Shift+U | Upgrade unit / upgrade all obsolete units |
| Ctrl+H | Hurry city production (with a great leader) |

### 3.3 Worker commands

| Key | Action |
|---|---|
| R / Ctrl+R | Build road / road to |
| Shift+R / Ctrl+Shift+R | Build railroad / rail to |
| Ctrl+N | Build road and rail network |
| I / Ctrl+I | Irrigate / irrigate toward a city |
| Shift+I / Ctrl+Shift+I | Improve nearest city / without altering existing improvements |
| M | Mine |
| N | Plant forest |
| Ctrl+F | Fortress or barricade |
| Shift+C | Clear pollution, forest, jungle or marsh |
| Shift+F / Shift+W / Shift+D | Clear all forest / all wetlands / all damage |
| A / Shift+A | Automate / automate on virgin terrain only |

---

## 4. How the game works

### 4.1 Governments

From the Civilopedia; the corruption levels and support figures match the rules data in
`conquests.biq`.

| Government | Worker rate | Hurry method | Corruption / waste | War weariness | Draft | Military police | Free units per town / city / metropolis | Notes |
|---|---|---|---|---|---:|---:|---|---|
| Anarchy | 50% | None | Catastrophic | None | 0 | 0 | 0 / 0 / 0 | No production, taxes or research; no building upkeep |
| Despotism | 100% | Forced labour | Rampant | None | 2 | 2 | 4 / 4 / 4 | −1 on any square producing more than 2 food, shields or commerce |
| Monarchy | 100% | Pay | Problematic | None | 2 | 3 | 2 / 4 / 8 | |
| Feudalism | 100% | Forced labour | Problematic | Low | 2 | 3 | 5 / 2 / 1 | Each unit over the limit costs 3 gold |
| Communism | 100% | Forced labour | Communal (same in every city) | None | 2 | 4 | 6 / 6 / 6 | |
| Fascism | 200% | Forced labour | Nuisance | None | 2 | 4 | 4 / 7 / 10 | Cities lose population when you adopt it; conquered cities lose population and make no culture until assimilated |
| Republic | 100% | Pay | Nuisance | Low | 1 | 0 | 1 / 3 / 4 | Extra commerce; each unit over the limit costs 2 gold |
| Democracy | 150% | Pay | Minimal | High | 1 | 0 | 0 / 0 / 0 | Extra commerce |

"Forced labour" hurrying kills citizens and makes the rest unhappy; "pay" costs gold. Changing
government means a period of anarchy (short for Religious civs).

**Rate caps (tax / science / luxury sliders).** In the Conquests epic rules there are none: every
government's rate cap in `conquests.biq` is 10 tenths, i.e. **100%**, so you can put the whole of your
commerce into science, tax or luxuries under any government (Anarchy produces no commerce anyway).
Scenarios can set their own caps. Among the shipped Conquests only *Rise of Rome* does: Anarchy 50%,
Despotism 60%, Tribal Council 80%, and 100% for the rest. **[Verified]** — read from the rule files
(the government records' rate-cap field, which sits between the prerequisite tech and the worker rate).
The Civilopedia's government pages list no rate limit, which agrees. The original *Civilization III* and
*Play the World* rule files were not checked, so do not carry this over to them.

### 4.2 Corruption and waste

Corruption (lost commerce) and waste (lost shields) grow with a city's **distance from your palace** and
with the **number of cities** you own, and depend on your government. Remedies (Civilopedia):

- **Courthouse** and **police station** in the city; **police officers** (specialists).
- A **Forbidden Palace** (second centre) and the **Secret Police HQ** reduce it nearby. Since v1.20 the
  Civilopedia notes that every city is still also affected by distance from the real capital.
- A more liberal government (Communism instead flattens corruption across the whole empire).
- A **road, harbor or airport connection** to the capital.
- **We Love the King Day** reduces waste.

Difficulty sets the "optimal number of cities" (§7.2); beyond it corruption climbs quickly.

### 4.3 Workers

Each job has a base cost in worker-turns (from the rules data; terrain multiplies it). A fortress
adds 50% to a square's defence; a barricade doubles it.

| Job | Turns | Job | Turns |
|---|---:|---|---:|
| Road | 6 | Clear forest | 4 |
| Irrigation | 8 | Clear wetlands | 16 |
| Mine | 12 | Plant forest | 18 |
| Railroad | 12 | Clear damage (pollution, craters) | 24 |
| Fortress | 16 | Barricade | 16 |
| Airfield / radar tower / outpost | 1 | | |

Worker efficiency is 50% under Anarchy, 150% under Democracy and 200% under Fascism; Industrious civs'
workers are faster still. **Workers on the same tile pool their work** on a shared job (confirmed by
this repo's disassembly), so stack them on big jobs.

### 4.4 Culture, borders and flipping

Each city accumulates culture from temples, libraries, wonders and so on. Culture expands borders and
counts toward a cultural victory. A city whose population feels it belongs to a culturally stronger
neighbour can **flip** to that civilization — captured cities full of foreign citizens are the usual
victims. Garrisons and your own culture make flips less likely.

### 4.5 Golden ages

A 20-turn **golden age** gives one extra shield or commerce on every square already producing at least
one. It starts the first time either:

- your **unique unit wins a battle** against another civilization (barbarians don't count), or
- you build great wonders matching **both** of your traits (e.g. Egypt — Industrious and Religious —
  with the Pyramids).

### 4.6 Great leaders and armies

- A **military leader** can appear when an **elite** unit wins a battle. Use him to form an **army**
  or to hurry an improvement or small wonder (he disappears either way).
- A **scientific leader** (new in Conquests; the "Allow Scientific Leaders" rule, on by default) can
  appear when any civilization discovers a technology first; Scientific civs get a slightly higher
  chance. Use him in your capital to start an **Age of Science** (+25% research in every city) or to
  hurry any improvement **including a great wonder**.
- **Military leaders can hurry production — but not great wonders.** The editor supplement's line
  "Military leaders can not rush" contradicts the Civilopedia, and the game's own code sides with the
  Civilopedia. In this repo's disassembly of the v1.22 Steam executable, the hurry check
  (`Unit_can_hurry_production`, located with the C3X symbol list) treats the two kinds of leader
  differently. A **military** leader may hurry an ordinary improvement or a small wonder, and is refused
  only for a **great wonder**. A **scientific** leader may hurry anything, great wonders included.
  **[Verified]** — Civilopedia plus the executable. The supplement's note most likely means that
  military leaders cannot rush great wonders; that reading is ours. The same routine also has a path
  for a leader of neither kind, which may hurry wonders. No normal game appears to create one, so it is
  not relied on here.
- An army holds several units, attacks as one and is very hard to kill.

### 4.7 Combat

Each battle is a series of rounds comparing the attacker's attack with the defender's defence, modified
by terrain, fortification, rivers, city walls and other factors. Experience levels add hit points:
conscript, regular, veteran, elite (each step tougher than the last). Bombarding units (catapults,
cannon, artillery, ships, aircraft) wear down defenders' hit points without risking an attacker.
Strategic resources (horses, iron, saltpetre, coal, oil, rubber, aluminium, uranium) gate whole
families of units.

### 4.8 War weariness and mobilisation

Under Republic (low) and Democracy (high), long wars make citizens unhappy and can cause disorder.
With Nationalism you can **mobilise**: cities building military units get +1 shield on every square
already producing one, but you may build only military units and improvements, and you cannot return to
normal until a peace treaty is signed.

### 4.9 Diplomacy and trade

Trade technologies, luxuries, strategic resources, maps, gold and gold per turn (GPT) with the AI.
GPT deals run 20 turns. Breaking a deal early by declaring war (or losing the ability to deliver a
traded resource) damages your **trading reputation** with every AI that knows about it; an AI that
declares war on you breaks the deal without hurting your reputation. Declaring war while you have units
inside the other civ's territory (Right of Passage or not) damages a separate reputation (§9.2).

### 4.10 Victory points

Victory-point games (Conquests scenarios and the VP game mode) score, by default (editor help and
`conquests.ini`): **10 × shield cost** for completing a wonder, the enemy unit's **shield cost**
(multiplier 10 × cost ÷ 10) for destroying it, **5 × research cost** for each advance, **100 × population** for each captured city,
**25 per turn** for each victory location you hold, and **1,000** for returning a captured princess to
your capital.

---

## 5. Campaign & scenario guide

### 5.1 Epic game — ancient era

- **Expand hard.** Settlers, warriors and workers; stop only when new cities would produce almost
  nothing because of corruption.
- Research toward a better government (Monarchy or Republic) and a key resource (bronze, iron, horses).
- Build temples early in border cities (culture and happiness); barracks only where you will build units.
- Pick up cheap ancient wonders that match your traits (golden age trigger) only if you will win the
  race.
- Sell or trade every technology the AI wants; buy what you need.

### 5.2 Middle ages

- Build the **Forbidden Palace** far from your capital, in the middle of your second cluster of cities.
- Courthouses in the most corrupt productive cities; libraries and marketplaces in the core.
- Plan wars around strategic resources and a unique-unit golden age, and fight them with bombardment
  plus stacks that include defenders.
- Turn elite units' victories into military leaders and armies.

### 5.3 Industrial and modern eras

- Factories and power plants in productive cities. **Railroads** (Steam Power plus access to iron and
  coal) cost no movement and raise the output of irrigated and mined squares, so rail your best tiles
  first.
- Decide your victory: domination (watch F8 — you may be closer than you think), space race, culture or
  diplomacy.
- Under Republic or Democracy keep wars short; switch to Communism or Fascism for a long war.

### 5.4 The nine Conquests

Start years, sides and descriptions below are read from the scenario files themselves
(`Conquests\*.biq`). "Playable" lists every side offered at setup.

| # | Conquest | Starts | Playable sides | Goal (scenario description) |
|---:|---|---|---|---|
| 1 | **Mesopotamia** | 4000 BC | Egyptians, Mycenaeans, Babylonians, Medeans, Phoenicians, Sumerians, Hittites | Ends when all seven Wonders of the Ancient World are built, a side reaches **5,500 VP**, or after **160 turns**. Wonder VP are doubled. |
| 2 | **Rise of Rome** | 350 BC | Romans, Egyptians, Macedonians, Goths, Scythians, Persians, Celts, Carthaginians | Rome rises against Carthage while Macedon and Persia fight for Asia Minor. |
| 3 | **Fall of Rome** | AD 324 | Romans, Anglo-Saxons, Ostrogoths, Franks, Sassanids, Huns, Visigoths, Celts, Vandals, Byzantines | The Western and Eastern empires face barbarians and Persia; if either half of the empire **loses 8 cities, it collapses**. Corruption is already rampant. |
| 4 | **Middle Ages** | AD 843 | Magyars, Fatimids, Bulgars, Germans, Rus, Burgundians, Franks, English, Castilians, Danes, Turks, Celts, Cordovans, Norwegians, Poles, Swedes, Byzantines, Abbasids (the Mongols are present but not playable) | Four Western Christian kingdoms each hold a holy relic; returning it to **Jerusalem earns 10,000 VP**. Who rules the greatest kingdom by **1453**? |
| 5 | **Mesoamerica** | AD 300 | Moches, Aztecs, Olmecs, Toltecs, Inca, Maya | Lead the Aztecs, Maya or Inca (or their predecessors) and build an empire before the Conquistadors arrive. |
| 6 | **Age of Discovery** | AD 1490 | French, Maya, Aztecs, Iroquois, English, Inca, Spanish, Portuguese, Dutch | Europeans explore and exploit Africa and the New World with a modified tech tree (naval units, mines and plantations, the Reformation). As the Aztecs, Maya or Inca, hold out for a **one-city cultural victory**. |
| 7 | **Sengoku — Sword of the Shogun** | 1450 (monthly turns) | 18 clans: Otomo, Mori, Ichijo, Urakami, Miyoshi, Oda, Imagawa, Takeda, Hojo, Uesugi, Date, Tokugawa, Shimazu, Ryuzoji, Saito, Matsunaga, Chosokabe, Mogami | Battle and scheme your way to Shogun; firearms arrive with the Portuguese mid-period. |
| 8 | **Napoleonic Europe** | 1800 (monthly turns) | Neapolitans, Prussians, Russians, French, British, Spanish, Swedes, Ottomans, Danes, Austrians, Portuguese, Dutch | France against Europe; Britain is in a **locked alliance** with Portugal, the Netherlands and Naples; the rest are unaligned. |
| 9 | **WWII in the Pacific** | December 1941 (monthly turns) | Chinese, Americans, Japanese, Commonwealth, Dutch | Japan's assault forces are poised against Malaya, the Philippines and Pearl Harbor. |

General advice for all nine:

- **Read the victory conditions and VP locations before your first move** (F8, and the scenario's
  Civilopedia pages). Most are scored on victory points, not on the epic game's victories.
- Starting forces are fixed and the timeline is short; you rarely have time to tech out of trouble.
- Locked alliances (Napoleonic Europe) cannot be broken by diplomacy.

**Introductory conquests** (in the Conquests folder): *Ancient Treasures* (race to find and protect
ancient treasure sites), *The Three Sisters* (deliver a treasure into a volcano past barbarians) and
*New Alliances* (two two-nation alliances fight for Bactar Island) — short tutorials for the new modes.

---

## 6. Maps

Epic games are played on **random maps** generated from the world settings (size, land mass, water,
climate, temperature, age); a typed **seed** reproduces one exactly. Conquests scenarios use their own
fixed maps, shown when you start them. You can make your own maps and rules with the bundled editor
(`Civ3ConquestsEdit.exe`), including a "Reveal Entire Map" scenario option.

No map images are included: random maps differ every game, and the scenario maps are best read in-game
(F8 and the mini-map show VP locations).

---

## 7. Reference

### 7.1 Civilizations

Traits, starting technologies and unique units from the Conquests Civilopedia.

| Civilization | Traits | Starting techs | Unique unit (replaces) |
|---|---|---|---|
| Americans | Expansionist, Industrious | Pottery, Masonry | F-15 (jet fighter) |
| Arabs | Expansionist, Religious | Pottery, Ceremonial Burial | Ansar Warrior (knight) |
| Aztecs | Militaristic, Agricultural | Warrior Code, Pottery | Jaguar Warrior (warrior) |
| Babylonians | Scientific, Religious | Bronze Working, Ceremonial Burial | Bowman (archer) |
| Byzantines | Seafaring, Scientific | Bronze Working, Alphabet | Dromon (galley) |
| Carthaginians | Seafaring, Industrious | Alphabet, Masonry | Numidian Mercenary (spearman) |
| Celts | Agricultural, Religious | Pottery, Ceremonial Burial | Gallic Swordsman (swordsman) |
| Chinese | Militaristic, Industrious | Warrior Code, Masonry | Rider (knight) |
| Dutch | Seafaring, Agricultural | Pottery, Alphabet | Swiss Mercenary (pikeman) |
| Egyptians | Religious, Industrious | Masonry, Ceremonial Burial | War Chariot (chariot) |
| English | Seafaring, Commercial | Alphabet, Pottery | Man-o-War (frigate) |
| French | Commercial, Industrious | Masonry, Alphabet | Musketeer (musketman) |
| Germans | Scientific, Militaristic | Bronze Working, Warrior Code | Panzer (tank) |
| Greeks | Scientific, Commercial | Bronze Working, Alphabet | Hoplite (spearman) |
| Hittites | Expansionist, Commercial | Pottery, Alphabet | Three-Man Chariot (chariot) |
| Incas | Expansionist, Agricultural | Pottery, Masonry | Chasqui Scout (scout; they start with a scout) |
| Indians | Commercial, Religious | Ceremonial Burial, Alphabet | War Elephant (knight) |
| Iroquois | Agricultural, Commercial | Alphabet, Pottery | Mounted Warrior (horseman) |
| Japanese | Religious, Militaristic | Ceremonial Burial, The Wheel | Samurai (knight) |
| Koreans | Commercial, Scientific | Alphabet, Bronze Working | Hwach'a (cannon) |
| Maya | Agricultural, Industrious | Masonry, Pottery | Javelin Thrower (archer) |
| Mongols | Expansionist, Militaristic | Warrior Code, Pottery | Keshik (knight) |
| Ottomans | Scientific, Industrious | Masonry, Bronze Working | Sipahi (cavalry) |
| Persians | Industrious, Scientific | Masonry, Bronze Working | Immortals (swordsman) |
| Portuguese | Expansionist, Seafaring | Pottery, Alphabet | Carrack (caravel) |
| Romans | Militaristic, Commercial | Warrior Code, Alphabet | Legionary (swordsman) |
| Russians | Scientific, Expansionist | Bronze Working, Pottery | Cossack (cavalry) |
| Spanish | Seafaring, Religious | Alphabet, Ceremonial Burial | Conquistador (explorer) |
| Sumerians | Scientific, Agricultural | Bronze Working, Pottery | Enkidu Warrior (warrior; they cannot build spearmen) |
| Vikings | Militaristic, Seafaring | Alphabet, Warrior Code | Berserk (longbowman) |
| Zulus | Expansionist, Militaristic | Warrior Code, Pottery | Impi (spearman) |

The Civilopedia also contains an **Austrian** entry (Militaristic, Industrious; Hussar) used by the
Napoleonic Europe scenario; it is not one of the 31 epic-game civilizations.

### 7.2 Difficulty levels

From the difficulty table in `conquests.biq` (agrees with Firaxis's figures as posted on CivFanatics).
The human player's cost factor is always 10, so a lower AI cost factor means the AI pays less for
everything.

| Level | Content citizens per city | AI cost factor | AI free defensive / offensive units at start | Extra AI start units (editor "start unit 1 / 2") | AI extra free unit support (+ per city) | Optimal number of cities |
|---|---:|---:|---|---|---|---:|
| Chieftain | 4 | 20 | 0 / 0 | 0 / 0 | 0 (+0) | 100% |
| Warlord | 3 | 12 | 0 / 0 | 0 / 0 | 0 (+0) | 95% |
| Regent | 2 | 10 | 0 / 0 | 0 / 0 | 0 (+0) | 90% |
| Monarch | 2 | 9 | 2 / 1 | 0 / 0 | 4 (+1) | 85% |
| Emperor | 1 | 8 | 4 / 2 | 0 / 1 | 8 (+2) | 80% |
| Demigod | 1 | 7 | 6 / 3 | 1 / 2 | 12 (+3) | 70% |
| Deity | 1 | 6 | 8 / 4 | 1 / 2 | 16 (+4) | 60% |
| Sid | 1 | 4 | 12 / 6 | 2 / 4 | 24 (+8) | 50% |

### 7.3 Victory defaults (`conquests.ini`)

| Setting | Default |
|---|---:|
| Culture to win: one city / all cities | 20,000 / 100,000 |
| Domination: land / population | 66% / 66% |
| Victory points: wonder / unit kill / advance / city capture / VP location / princess | 10 / 10 / 5 / 100 / 25 / 1,000 |
| Victory point limit | 50,000 |
| Turn limit | 540 |

### 7.4 Bundled modified rule sets

The `Scenarios` folder ships ready-made rule variants you can start as ordinary games: *Cheaper
Upgrades*, *No Civ Traits*, *No Unique Units*, *Quick Civ*, *With Plague*, *Fall of Rome Improved*,
multiplayer versions of each conquest, and the *MPTournament* rules.

---

## 8. Tips & strategy

- **Out-expand the AI early.** On higher levels it starts with extra units and pays less for everything
  (§7.2); you win by settling faster, not by out-fighting it later.
- **Leave Despotism quickly** — the tile penalty is permanent until you do.
- **Workers are the hidden currency:** roads for commerce, mines and irrigation for growth; stack them
  on big jobs.
- **Rivers and coasts** for city sites; **fresh water** and **harbors** pay for themselves.
- **Build the Forbidden Palace far away**, not next to the capital.
- **Barracks before the war**; veteran units have more hit points.
- **Never attack with a stack that has no defender in it.**
- **Bombard first** with artillery-type units and ships, then attack.
- **Watch your strategic resources** — losing iron or oil mid-war strands a whole army.
- **Sell technology to the AI**; it is the most liquid asset you have.
- **Check F8** regularly: domination may be closer than conquest.
- **Common mistakes:** spacing cities too far apart; chasing wonders you cannot win; long wars as a
  Democracy; leaving captured cities ungarrisoned next to a strong culture.

---

## 9. Cheats & exploits (no trainer needed)

### 9.1 Built-in cheat codes, debug modes and launch switches

Civilization III has **no typed cheat codes and no hotkey that turns on a cheat mode** in a normal game
(CivFanatics; no `CheatMode=` or similar `conquests.ini` line was found). The built-in cheats live in
the scenario editor's **Debug Mode**.

**Debug Mode** **[Verified]** — documented in the official editor help shipped with the game
(`Civ3ConquestsEdit.chm`, "Debug Mode (Scenario Properties)" and "Notes & Tips") and on CivFanatics.

1. Run `Civ3ConquestsEdit.exe` (in the Conquests folder) and open a rules/scenario file — for an
   ordinary game, start from the default rules and save a copy as your own `.biq`.
2. Open **Scenario Properties** and tick **Debug Mode**. Save.
3. Start a game from that file through the main menu's scenario option. You see the whole map.

Debug-mode keys (editor help):

| Where | Key | Effect |
|---|---|---|
| Map | Shift+F1 | Choose a unit and place it on the map |
| Map | $ | +100 gold |
| City screen | a | +1 population |
| City screen | b | Add an improvement |
| City screen | s | +100 shields |
| Science advisor | Shift+right-click | Research the clicked technology |
| Science advisor | + (or =) | Research every technology of the current era |

CivFanatics users add that your nation is named "DEBUG", there is no fog of war, debug mode cannot be
switched on mid-game, a game saved in debug mode reloads in debug mode, and it runs slower (turn off
*Animate AI moves*). **[Reported]**

**Other built-in options**

| Option | How | Tag |
|---|---|---|
| **Reveal Entire Map** | Editor → Scenario Properties → "Reveal Entire Map" (the whole map is known from the start) | **[Verified]** — editor help and CivFanatics |
| **Custom rules** | Editor → Scenario → Custom Rules, then edit any unit, building, government, difficulty level or victory setting and save as a `.biq` | **[Verified]** — editor help |
| **Game-setup victory thresholds** | `conquests.ini` keys such as `one city culture to win`, `domination pct terrain`, `Victory Point Limit`, `Turn Limit` | **[Verified]** — present in the shipped `conquests.ini` |
| **Skip animations** | Hold Shift, or Caps Lock (v1.20+) | **[Verified]** — v1.20 readme |
| `PlayIntro=0`, `QuickStart`, `Max Autosaves=` | `conquests.ini` keys to skip the intro, skip menus, keep more autosaves | **[Reported]** — CivFanatics key list (2003); the shipped ini does not contain them by default |

Not applicable to v1.22: the vanilla-era "save as *multi*" god-mode trick was fixed in vanilla v1.21f,
and the 8 January "Elvis" easter egg is documented for *Play the World* regicide games only.
**[Reported]**

### 9.2 Gameplay exploits and bugs

| Exploit / bug | Details | Tag |
|---|---|---|
| **Double-gold bug** (Conquests 1.00–1.02) | Gold-per-turn deals paid out double. **Fixed in v1.20** — not present in v1.22. | **[Verified]** — v1.20 readme ("Double gold bug is fixed") and the CivFanatics Hall of Fame rules |
| **Forbidden Palace negative corruption** (pre-1.20) | A corruption calculation error gave negative effects from the Forbidden Palace. **Fixed in v1.20.** | **[Verified]** — v1.20 readme |
| **Secret Police HQ after Communism** (pre-1.20) | The HQ kept its corruption / optimal-city bonus after you left Communism. **Fixed in v1.20.** | **[Verified]** — v1.20 readme |
| **GPT for a lump sum, then war** | Sell the AI something for gold per turn, or buy something now for your own GPT, then end the deal by declaring war. You keep what you got, but your **trading reputation is trashed** with every AI that knows — AIs then refuse GPT deals. If the *AI* declares war on you, the deal ends with **no** reputation hit (players provoke this to escape payments). | **[Verified]** — CivFanatics trading-reputation article and Hall of Fame rules |
| **Peace-treaty window** | Signing or renewing peace and declaring war again within 20 turns carries no reputation hit, unless it breaks a GPT deal. | **[Reported]** — CivFanatics trading-reputation article |
| **Cutting a resource to end a deal** | A deal ends early if a traded resource can no longer be delivered; if the AI's side is the one cut (pillaged road), you are not blamed. | **[Reported]** — CivFanatics trading-reputation article |
| **Right-of-Passage backstab** | Move troops in under a Right of Passage, then declare war and attack from inside their territory. Works, but **declaring with any armed unit inside their borders** wrecks your separate RoP reputation. | **[Verified]** — CivFanatics trading-reputation article and Hall of Fame rules |
| **Palace jump** | If your capital is lost (or razed/abandoned), the palace reappears free in the city with the best score (its own and neighbouring citizens and cities, plus units) — a free way to move the capital somewhere more central. | **[Verified]** — CivFanatics "free palace jump" article and Hall of Fame rules (listed for Conquests); one 2004 changes list claims Conquests removed palace-jump exploits, so expect it to behave as a plain relocation |
| **Infinite map trading** | Selling your map to the same AI over and over. | **[Reported]** — CivFanatics Hall of Fame rules |
| **Pop-rushing with joined workers** | Join cheap workers to a city, then hurry by forced labour (Despotism/Communism/Feudalism/Fascism) to spend their population. CivFanatics' competitions treat this "worker dog-piling" as an exploit. | **[Reported]** — CivFanatics |
| **Scientific leader → great wonder** | A scientific leader can hurry any improvement, **including a great wonder**, in the city he stands in. | **[Verified]** — Civilopedia (Leaders) and CivFanatics FAQ |
| **Military leader rush restrictions** | A military leader can hurry ordinary improvements and small wonders (or form an army), but **cannot hurry great wonders** (see §4.6). | **[Verified]** — Civilopedia, executable disassembly (`Unit_can_hurry_production`), and CivFanatics FAQ |
| **Unique-unit golden age on demand** | Choose when to trigger your golden age by holding your unique unit back until you need it; one win against another civ starts it. | **[Verified]** — Civilopedia (Golden Age) |

### 9.3 Save and file tricks

- **Treasury memory obfuscation:** If searching for treasury with an external memory scanner (like Cheat Engine)
  rather than a dedicated trainer, direct value searches will fail. Civ3 stores treasury split across two 32-bit
  integers (`Gold_Decrement` and `Gold_Encoded`) whose sum equals displayed gold; the decrement is initialized
  with a session-specific negative salt. To locate it with a generic scanner, start with an *unknown initial value*
  scan and narrow by *increased* / *decreased* across turns after buying or selling. Memory writes must update
  only `Gold_Encoded` (`target_gold - Gold_Decrement`) to avoid corruption. **[Verified]** — confirmed by executable
  disassembly and memory layout in this repository's trainer.
- **Saves** go to `Conquests\Saves`; the game also autosaves. Reloading to change an outcome works
  (competitions ban it). **[Verified]** — standard behaviour; `conquests.ini` records the latest save.
- **Replay a map:** note the world **seed** or use **Play Last World** to retry the same start with the
  same settings. **[Verified]** — v1.20 readme.
- **Difficulty** is the biggest lever: Chieftain gives four content citizens per city and an AI that
  pays twice what you pay; Sid gives the AI extra settlers, units and a 60% discount (§7.2). **[Verified]** — Civilopedia and editor help.
- **Your own rules:** the shipped *Cheaper Upgrades* or *No Civ Traits* rule sets, or your own `.biq`,
  change the game without any patching. **[Verified]** — editor help and shipped rules files.

For direct memory/save editing, see the [Civilization III: Conquests trainer](../Civilization3ConquestsTrainer/README.md).

---

## 10. Sources

**Confidence legend.** **[Verified]** = confirmed by two independent sources or by the game's own
files (Civilopedia, editor help, rules data, readme). **[Reported]** = one source only.

**The game's own files (Steam "Civilization III Complete", Conquests folder)**

- `readme.txt` — v1.22 and v1.20 change lists.
- `Text/Civilopedia.txt` — hotkeys, traits, governments, victory conditions, short game modes, leaders,
  golden ages, corruption, mobilisation, civilization entries.
- `Civ3ConquestsEdit.chm` — editor help: Debug Mode and its keys, Reveal Entire Map, custom rules,
  victory-point values.
- `EditorSupplement.txt` — Allow Scientific Leaders rule; "Military leaders can not rush" (contradicted
  by the Civilopedia and the executable; see §4.6).
- `conquests.ini` — victory thresholds and VP defaults.
- `conquests.biq` and `Conquests/*.biq` (decompressed with this repo's Civ3 probe) — difficulty table,
  worker-job costs, government records (including the rate cap of every government in the epic game and
  all nine conquests), scenario descriptions, playable sides and start years.

**This repository**

- `Civilization3ConquestsTrainer/docs/ReverseEngineering.md` and `docs/StrategyGuide.md` (the earlier
  guide; see corrections).
- A disassembly of the v1.22 Steam `Civ3Conquests.exe`, made for this guide, of the hurry check
  `Unit_can_hurry_production`. It was located through the C3X program-object list's Steam column and
  read with the C3X header's names for the leader kinds (military = 1, scientific = 2) and the
  improvement flags (wonder, small wonder). It is the evidence for the great-leader hurry rules in §4.6.

**Web**

- CivFanatics Civ3 FAQ: <https://civfanatics.com/civ3/faq/>
- Debug mode threads: <https://forums.civfanatics.com/threads/how-do-you-use-debug-mode.35775>,
  <https://forums.civfanatics.com/threads/help-with-debug-mode.61407/latest>,
  <https://forums.civfanatics.com/threads/no-way-to-reveal-maps-in-civilization-3.509350>
- Cheats overview: <https://www.civfanatics.com/?p=603>
- Hall of Fame rules (exploit list, accepted versions incl. C3C 1.22f): <https://forums.civfanatics.com/threads/hof-rules.75976/>
- Trading reputation: <https://civfanatics.com/civ3/strategy/game-mechanics/trading-reputation/>
- Free palace jump: <https://civfanatics.com/civ3/strategy/game-mechanics/free-palace-jump/>
- Difficulty levels PTW vs Conquests: <https://forums.civfanatics.com/threads/difficulty-levels-ptw-vs-conquests.68642>
- Government breakdown: <https://forums.civfanatics.com/threads/c3c-government-breakdown.67419>
- conquests.ini settings: <https://forums.civfanatics.com/threads/conquests-ini-settings.68520>
- v1.22 patch threads: <https://apolyton.net/forum/civilization-series/civilization-iii/128902-patch-1-22-released>,
  <https://forums.civfanatics.com/resources/civ3-conquests-v1-22-patch-all-languages.13>
- Conquests additions/changes list: <https://forums.civfanatics.com/threads/civ3-conquests-additions-changes-list.104294/post-2319930>
- Easter eggs: <https://civfanatics.com/civ3/easter-eggs/>

**Corrections to earlier material in this repo** (`Civilization3ConquestsTrainer/docs/StrategyGuide.md`):

- **Controls:** End Turn is **Shift+Enter**; **C** centres on the active unit and **H** on the capital;
  F7 is Wonders, F8 Victory Status (with the histograph), F9 Palace, F10 Spaceship, F11 Demographics —
  there is no Espionage advisor key; **B** builds or joins a city (J is a stack go-to); the map grid is
  **Ctrl+G** (Ctrl+Shift+M clears the map).
- **Despotism does not halve work rates** — worker efficiency is 100% under Despotism; it is **Anarchy**
  that halves it.
- **Feudalism** has *low* war weariness (not immunity); **Fascism**'s corruption is *Nuisance*, not high.
- **Traits:** Seafaring's commerce bonus is on coastal **city-centre** squares (plus faster, safer ships),
  not on ocean tiles; Commercial's bonus is on city-centre squares; Industrious adds city-centre shields
  rather than cheap factories.
- **Domination** defaults are 66% land and 66% population in the game setup (`conquests.ini`); the
  Civilopedia text says 70%.
- The **conquests' start dates** in the earlier table do not match the scenario files (e.g. Fall of Rome
  starts AD 324, Mesoamerica AD 300, Napoleonic Europe 1800).
