# Syndicate Plus (Syndicate + American Revolt) — Clue Book & Strategy Guide

*Bullfrog Productions / Electronic Arts, 1993 (Syndicate and the American Revolt data disk), bundled as Syndicate Plus in 1996 · Covers: the IBM PC DOS release (32-bit DOS/4GW build) as shipped in the GOG "Syndicate Plus" package and run under DOSBox / DOSBox-X — base game `SYNDICAT\MAIN.EXE`, data disk `DATADISK\MAIN.EXE`*

> **Spoiler levels.** Sections 1–4 are spoiler-light. Section 5 (Campaign & scenario guide) and the mission notes are full spoilers.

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

**Premise.** In a corporate-ruled future, crime Syndicates control the population through the CHIP, a
neural implant that makes people see a pleasant world instead of the real one. You are a young executive
of EuroCorp, the European Syndicate, directing squads of up to four cyborg agents from an airship above
the city. Each mission takes place in a living, isometric city full of civilians, traffic, trains and
police (manual, Introduction / Game Overview).

**Win condition.** Take every territory on the world map. The map is split into **50 territories**; you
start with Western Europe only and expand into neighbouring territories by winning the mission offered
there. Conquered territories pay tax, which funds weapons, cyborg modifications and research. Over-tax a
territory and it rebels, costing an extra mission to bring it back. The final mission is the **Atlantic
Accelerator** (manual, Object of the Game and Territories; Wikipedia).

**What kind of game it is.** A real-time tactical squad game wrapped in a light strategy layer:

- **Strategy layer** — world map, tax rates per territory, one research project at a time, buying and
  selling equipment, choosing which four agents to field.
- **Tactical layer** — real-time missions (assassinate, persuade, protect, evacuate, eliminate agents,
  take a weapon, destroy or use a vehicle). Agents are permanent: a dead agent is gone with all of its
  weapons and modifications.

**What Syndicate Plus contains.**

| Part | Content | Notes |
|---|---|---|
| **Syndicate** (1993) | 50-territory world campaign | The main game. Starts with 8 agents, a 30,000 budget and only Western Europe |
| **American Revolt** (1993 DOS data disk) | 21 single-player missions to retake the Americas, plus 10 multiplayer maps | Much harder. You start owning Europe, Asia and Africa, with top-tier mods and weapons. Adds an air strike and a cloaking device (Wikipedia; Webb's guide) |
| Multiplayer | Up to 10 network maps ("MULTIPLAYER LEVEL 1–10" in the executable) | Uses NetBIOS networking; not covered in this guide |

**Version notes.**

- The GOG package runs the original DOS executables under an emulator. The base game, two alternate
  sound builds (`SMAIN.EXE`, `GMAIN.EXE`), the intro players and the separate data-disk executable are all
  present; a small launcher (`SYND.EXE`) picks between them (this repo's RE notes).
- The game text exists in English, French and Italian; GOG's wrapper switches language through
  `LANGUAGE.DAT` and a `reset_language.bat` helper (this repo's RE notes).
- Console versions (SNES, Mega Drive/Genesis, Jaguar, 3DO) have different levels, password systems and
  cheats. Nothing in this guide about codes applies to them.

**Running it today.**

- **GOG "Syndicate Plus"** (released 2013) bundles both campaigns with a preconfigured DOSBox-based
  emulator (Wikipedia). EA also gave the DOS version away on Origin in 2015 (Wikipedia).
- **Copy protection:** the manual describes no code-wheel or manual-lookup check, and the GOG build
  starts straight into the game.
- **Speed:** if missions stutter under plain DOSBox, raise the emulated CPU cycles (Ctrl+F12 raises,
  Ctrl+F11 lowers in DOSBox's default key mapping); if everything runs too fast, lower them. See also
  §9.3.
- **Sound:** command-line switches for the sound card exist (see §9.1). Under GOG's setup you should not
  need them.

---

## 2. Getting started

### 2.1 The main menu

| Key | Option | What it does |
|---|---|---|
| F1 | Configure Company | Choose colour (8 options), logo (40 options), company name and your own name |
| F2 | Begin Mission | Go to the world map |
| F3 | Load and Save Game | 10 save slots |
| F4 | Restart Game | Start the campaign over |
| F5 | Quit to DOS | Exit |

(manual, Main Menu Options; the executable also has a **Multiplayer Game** entry.)

If you go straight to **Begin Mission** your Syndicate keeps the default Bullfrog name and logo
(manual, Quickstart). Set your company name *before* you start if you want to use one of the name
cheats in §9.1.

### 2.2 What you start with

| Item | Starting value | Source |
|---|---|---|
| Budget | **30,000** | Executable new-game code; confirmed in three live memory dumps |
| Agents | **8** in the Cryo Chamber, identical attributes; the first 4 are pre-selected | Manual (Team) |
| Agent gear | One **Pistol** each | Manual (Equip); executable |
| Equipment for sale | Persuadertron, Pistol, Shotgun, Scanner, Medikit | Manual (Weapon Details) |
| Mods for sale | Version 1 of each of the six modifications | Manual (Versions) |
| Territory | Western Europe (your home base) | Manual (Quickstart) |

The Cryo Chamber has more slots than the eight agents you start with. The extra slots show as
**Empty** and can only be filled by **persuading enemy agents** during missions (manual, Team). The game
keeps 18 agent slots per Syndicate (executable).

### 2.3 Your first mission (Western Europe)

The manual's Quickstart walks you through it:

1. On the world map, Western Europe is the only territory showing **Brief**. Click the Brief window.
2. On the Mission Brief screen you may buy **Info** (more mission text) and **Enhance** (a clearer
   mission map). Both cost Budget. On the first mission you can only **Accept**.
3. On Team Selection the manual recommends **two agents** for this mission — deselect the other two
   with a right-click on their agent boxes. Two agents are enough, and every agent you leave at home is
   one you cannot lose.
4. Equip sparingly. A Scanner on one agent is worth the price on every mission. A V1 mod or two helps.
5. If the first mission fails, you have no choice but to retry it: agents killed and money spent are
   gone (manual, Mission Failure).

### 2.4 Recommended opening priorities

These are recommendations, not rules:

- **Start research immediately** and keep the single research slot busy at all times (see §4.6). The
  Uzi and the next leg and brain mods are the classic early targets.
- **Raise tax on every territory you win** until its mood drops to *Content*, then stop (see §4.7).
- **Save after every successful mission** in a new slot (manual: press F3 straight after a mission).
- **Use the Persuadertron early**: civilians who survive to the end of a mission are paid out as cash,
  and enemy agents you persuade join your Cryo Chamber with their weapons (manual).

---

## 3. Controls

The game is mouse-driven. Source: the DOS manual (Quickstart, Chapters 3–5).

### 3.1 Keyboard

| Key | Effect |
|---|---|
| F1–F5 | Main menu options (on the main menu only) |
| Esc | Quit to the main menu |
| P | Pause / unpause |
| F1 | Sound effects on/off (in a mission) |
| F2 | Music on/off (in a mission) |
| Ctrl+D | Self-destruct the active agent (needs a **Chest V2 or V3** mod) |
| Space | After a mission ends, go to the Mission Debriefing screen |
| Cursor keys | Scroll the mission view |
| Backspace | Delete a character while typing a name |

### 3.2 Mouse — during a mission

| Action | Effect |
|---|---|
| Left-click an agent's status box | Make it the active agent (box turns orange) |
| Left-click a numbered agent in the city | Make it the active agent |
| Right-click an agent's status box | Centre the view on that agent |
| Left-click the **group icon** (centre of the status boxes) | Group mode: all agents move and act as one; IPA changes apply to all |
| Left-click a single status box | Leave group mode |
| Left-click on the ground / scanner | Move the active agent(s) there |
| Left-click a door | Open it and walk through |
| Left-click a car, truck or train | Get in; click again on the vehicle to stop and get out; trains stop only at the next platform |
| Left-click a weapon icon | Draw that weapon (police now treat the agent as armed) |
| Left-click the drawn weapon again | Holster it |
| Right-click (aiming) | Fire once; hold the button with an automatic weapon |
| Right-click a weapon icon | Drop it (this is also how you place a **Time Bomb**) |
| Left-click over a body (Grab icon) | Pick up its weapons, one click per weapon |
| Left + right buttons together | **Panic Mode**: IPA levels to maximum, weapon drawn and fired automatically |
| Left-click right of an IPA bar's centre line | Inject — raise that level |
| Left-click left of the centre line | Retard — rest that level and reduce dependency |
| Move the cursor to a scanner edge | Scroll the view |
| Right-click a place on the scanner | Jump the view there |

The targeting cursor turns **red** when the target is within range of the drawn weapon.

### 3.3 Mouse — between missions

| Screen | Action | Effect |
|---|---|---|
| World map | Left-click a territory | Show its name, population, tax rate, mood and owner |
| World map | Right-click / left-click the tax arrow | Raise tax by **10%** / by **1%** |
| World map | Click the left arrow | Lower tax |
| Mission Brief | Info / Enhance | Buy more briefing text / a clearer map |
| Team Selection | Right-click an agent box | Deselect (or reselect) that agent |
| Team Selection | Right-click and drag an item onto another agent box | Transfer equipment |
| Team Selection | Click an item → Reload / Sell | Refill ammo cheaply / sell for cash (modifications cannot be sold) |
| Research | Funding + / Funding − | Shorten (to 1 day) or lengthen (to 10 days) development, changing its cost |

---

## 4. How the game works

### 4.1 The mission loop

```
World Map → Mission Brief (buy Info / Enhance) → Team Selection (Team, Equip, Mods, Research)
          → Mission → Debriefing → World Map (set taxes, pick the next flashing territory)
```

After a win, the territory takes your colour and **one or two neighbouring territories flash**: only
those offer a Brief. After a loss nothing new flashes, and agents killed are gone (manual).

**Mission objective types** (from the game's objective text table): *Assassinate*, *Persuade*,
*Protect*, *Evacuate*, *Eliminate agents*, *Take weapon*, *Destroy car*, *Use vehicle*. Persuaded
mission targets and VIPs must physically reach the **evacuation zone** for the mission to count; the
scanner points to the evac zone with the same locator line it uses for targets (manual, Scanner).

**Debriefing statistics:** mission status (completed / failed / withdrew), agents used, new agents
gained, time in mission, value of damage, enemy agents / criminals / civilians / police / guards killed,
people persuaded, hit accuracy. The debriefing also reports research progress and new equipment
(executable strings; manual).

### 4.2 Agents and the Cryo Chamber

- You start with 8 agents; up to 4 go on a mission.
- **Death is permanent** and takes all weapons and modifications with it.
- If all your agents die, the game is over (the "crashing airship" ending).
- The **only** way to add agents is to persuade **enemy agents**. They join with their weapons and
  experience and can be modified like your own.
- Agents gain experience with their weapons across missions (manual, Team).

### 4.3 IPA levels (Intelligence, Perception, Adrenaline)

Each agent has three drug bars you adjust in real time (manual, IPA Levels):

| Level | Controls | High | Low |
|---|---|---|---|
| **Intelligence** | How the agent reacts on its own | Gets itself out of risky situations, especially with high Perception | Walks into danger |
| **Perception** | Accuracy and how early danger is noticed | Accurate, spots threats early | Slow to react, misses |
| **Adrenaline** | Speed of movement and reaction | Fast — but erratic (fires early or wide) if Intelligence is low | Slow |

- The **dark segment** of a bar shows drug used up. When it catches up with the coloured part, the
  effect starts to fade.
- Each injection pushes the **centre line** right: the agent becomes dependent and needs bigger doses
  for the same effect.
- **Retarding** a level (clicking left of the centre line) while the agent is safe reduces dependency;
  the longer an agent rests, the stronger the next boost.
- In group mode an IPA change on one agent applies to all.
- The manual's own tip: raise all levels on agents you leave on lookout; they will defend themselves.

### 4.4 Persuadertron and persuasion points

The Persuadertron turns a target into a follower. **Civilians are always persuaded.** For guards,
police and enemy agents you first need enough followers, counted in **persuasion points**, and the
requirement falls with the version of **Brain** mod on the agent firing (manual, Persuadertron):

| Brain mod | Guard | Policeman | Enemy agent |
|---|---|---|---|
| None | 4 | 8 | 32 |
| V1 | 2 | 4 | 16 |
| V2 | 1 | 3 | 11 |
| V3 | 1 | 2 | 8 |

Points each follower contributes: **civilian 1, guard 3, policeman 4, enemy agent 32.**

Worked examples from the manual:

- No brain mod: 5 civilians (5) + 1 guard (3) = 8 points = enough for **one policeman**.
- Brain V3: 1 civilian (1) + 1 guard (3) + 1 policeman (4) = 8 points = enough for **one enemy agent**.

Once you hold one enemy agent (32 points) you can persuade further agents immediately, even with no
brain mod. **Only persuaded enemy agents enter the Cryo Chamber; every other persuaded person who
survives to the end of the mission earns you money** (manual).

### 4.5 Body modifications

Six modifications, each in three versions (V1 metal → V2 plasteel → V3 cybermesh). Only V1 is
available at the start; V2 and V3 must be researched, and **V3 of a mod only becomes available once V2
of that mod is fully developed**. Mods cannot be sold, and are lost when the agent dies (manual).

| Mod | Effect (manual) | V1 / V2 / V3 (in-game descriptions, paraphrased) |
|---|---|---|
| **Legs** | Faster movement | Servo-assisted metal legs / lighter plasteel legs with better hydraulics and balance / cybermesh legs with synthetic muscle, highest speed |
| **Arms** | Carry more equipment without being slowed | Metal arms for heavier items / plasteel / cybermesh with the best weight loading |
| **Chest** | Survive direct hits; **V2 and V3 contain the self-destruct charge** | Metal cage / plasteel cage with better mobility / cybermesh cage with a low-power shield field |
| **Heart** | Overall strength and durability | Heart stimulator / heart accelerator (rate nearly doubled) / cybernetic heart (triple output) |
| **Eyes** | Earlier hazard awareness, better accuracy | Night-vision enhancer / adds target acquisition and range-finder / neurocybernetic implants with threat identifier |
| **Brain** | Better decisions under pressure; **stronger Persuadertron** | Neural enhancer / CNS device that handles low-level functions / cerebral multiplier linked to tactical data |

Weight matters: carrying heavy weapons (the manual's example is the Flamer; the Minigun is described as
very heavy) slows an agent. Higher-version Arms let it carry more (manual, Speed).

### 4.6 Research

- One project at a time, equipment **or** a mod (manual).
- Equipment research is offered by **category** — the categories in the game are *Automatic*,
  *Heavy*, *Assault* and *Miscellaneous* (executable strings) — and sometimes as individual items.
- Each project's base cost assumes **100% completion in 10 days**. **Funding +** raises the cost and
  shortens development, down to **1 day**. **Funding −** reclaims money and lengthens it, up to the
  10-day maximum. The development graph shows % complete against days (manual).
- The Dev Cost is deducted from the Budget. New designs appear in the Equip/Mods lists when done; the
  debriefing announces them.

### 4.7 Economy: Budget, tax and mood

- One **Budget** pays for everything: equipment, mods, research, Info/Enhance, reloads. It grows from
  tax and from selling equipment.
- Tax is set per territory you own. Clicking the right arrow raises it by 1% (left-click) or 10%
  (right-click). Tax money is **added to the Budget over time**, not at once (manual) — the game
  credits territory income as each day passes (executable).
- Mood ladder, best to worst (executable strings): **Very Happy → Happy → Content → Unhappy →
  Discontent → Rebellious**. Territories you have not yet won show tax and mood as *Unknown*.
- The manual's rule: if a territory is anything less than *Content* and you keep taxing hard, it can turn
  **rebellious** — you then fight an extra mission (with its own costs) to bring it back, and rival
  insurgents may take advantage.
- Population: the more people, the harder the mission but the more tax you can raise (manual,
  Territory Box).
- Running out of money does not end the game, but you go into missions with no new gear or mods
  (manual, Budget).

### 4.8 Police, enemy agents and the city

- **Police** may not fire until weapons are drawn and blood is spilled; once they see a drawn weapon
  they come for you ("Police! Put down your weapons!"). Holster to calm things down. Police are flesh
  and blood and wear body armour (manual).
- An **Access Card** makes police treat the carrier as one of their own and opens some security doors.
- **Enemy agents** open fire on sight, often before you have drawn a weapon.
- **Guards and soldiers** show as grey flashing circles on the scanner; civilians and dead bodies as
  white specks; police as blue; enemy agents as red; your agents and anyone you have persuaded as
  yellow; vehicles as white squares (manual, Scanner).
- Agents can drive cars and trucks and ride trains (manual).

### 4.9 Rival Syndicates

From the manual (Chapter 8):

| Syndicate | Home region | Character |
|---|---|---|
| **EuroCorp** | Europe | You |
| **The Tao** | The Orient | Disciplined, best-equipped (heavy research spending), clean assassinations |
| **I.I.A.** | North America | Ex-CIA; heavy weapons; accepts civilian casualties; "expect no mercy" |
| **The Castrilos** | Caribbean and South America | The most vicious |
| **Sphinx Inc.** | Africa, Middle East, Mediterranean | Not best-equipped, but fight to the last and are hard to kill |
| **Executive Jihad** | Middle East | Few and poorly armed, but kill-hungry |
| **Tasmanian Liberation Consortium** | Australasia | Wayward aim, high civilian casualties, not sadistic |

Rival agents also work in your own territories to destabilise them, and some missions are about rooting
out traitors at home (manual, Object of the Game).

---

## 5. Campaign & scenario guide

### 5.1 How the campaign unfolds

- You can only attack territories that are **flashing** on the world map. Each win unlocks one or two
  neighbours; you choose which to attack next (manual). The exact unlock order is decided by the game.
- **Rebellions** in over-taxed territories add extra missions; keep moods at Content or better and
  you avoid them.
- When several territories flash, you can return later to one you failed (manual's own tip).
- The campaign ends with the **Atlantic Accelerator**, a research station in the ocean where the
  squad fights waves of enemy agents. Winning it completes the conquest (Wikipedia).

### 5.2 Opening game (Western Europe and its neighbours)

1. Win Western Europe with two agents and minimal spending (§2.3).
2. Set tax on Western Europe, start a research project, save.
3. Expand into the neighbouring European territories as they flash. These are the cheapest
   territories to hold because they border your home base; keep them happy, since rival agents work to
   destabilise your home region.
4. Get a **Scanner** on at least one agent and buy **Info** for any mission where the brief is vague.
5. Research priorities that pay off early: the **Uzi** (cheap, accurate enough, plenty of ammo — the
   manual calls it "the mainstay of any offensive force"), then **Legs** and **Brain** upgrades.

### 5.3 Mid game (Africa, Middle East, Asia)

- Expect Sphinx Inc. and the Executive Jihad in Africa and the Middle East, and The Tao across Asia.
  Sphinx agents keep fighting when wounded; Tao agents are the best equipped (manual).
- By now you want **Chest V2** (self-destruct as a last resort), a heavier support weapon, and at least
  one agent with a high-version Brain carrying a Persuadertron to rebuild your roster from enemy agents.
- Keep a reserve in the Budget so that one bad mission (dead agents, lost gear) does not leave you
  unable to re-equip.

### 5.4 Late game (Australasia and the Americas) and the Atlantic Accelerator

- The I.I.A. (North America) favour heavy weapons, and the Castrilos (South America) are the most
  aggressive (manual). Long-range weapons (Long Range rifle, Laser) and the Energy Shield come into
  their own; the Gauss Gun clears vehicles and groups.
- Bring four agents with full mods to the Atlantic Accelerator. The final fight is a sustained
  battle against waves of enemy agents (Wikipedia; Webb's American Revolt notes describe a similar
  defensive set-up for the data disk's version of the territory).

### 5.5 Per-mission notes — base game

**Sources and confidence.** The table below is paraphrased from *TheCompany*'s *Syndicate FAQ and
strategy guide* v1.0 (May 1995, written for the CD release), which transcribes each territory's in-game
briefing and adds the author's tactics. It was cross-checked against an independent walkthrough written
for the 3DO port, which plays the same territories and missions. The **Src** column says which:
**both** = the objective agrees in both walkthroughs (**[Verified]**); **FAQ** = TheCompany's FAQ only
(**[Reported]**). The tactics are TheCompany's unless marked *(3DO)*, and are **[Reported]**: one player's
advice, not checked in the game for this guide. Where the two walkthroughs disagree, the row says so.

The game decides which territories flash next, so play the rows in whatever order they open. Buy
**Info** on the Mission Brief screen when a row says a location is unknown: the extra briefing text often
names the target's location and suggests weapons (manual, Mission Outline).

#### Europe

| Territory | Mission (type) | Objective | Short tactic | Src |
|---|---|---|---|---|
| Western Europe | Mercenary Camp (assassination) | Kill a rogue army colonel who arms his mercenaries with weapons stolen from your division. He stays in the northernmost building and may flee if he spots you. | One agent can do it, with pistol and shotgun (about five militia); park a similarly armed backup outside the camp. The manual's Quickstart also suggests two agents. | both (the second source is the Syndicate Wiki's briefing text, seen as a search snippet) |
| Eastern Europe | Raiders (assassination) | Kill a brainwashed scientist now working for a rival; his implant makes him immune to the Persuadertron. | Small squad, light weapons (heavy weapons are wasted here and a gift to the enemy if lost). Head straight for the installation in the south-west and ignore the rest of the city. | both |
| Central Europe | Urban Assault (combat sweep) | Clear rival Syndicate agents out of a small town. | The town is reached only by the ground car provided; bring it back. Keep a well-equipped squad together, with shotguns and a few Medikits. Police are few and the enemy is under strength. | both |
| Scandinavia | The Milk Run (personnel acquisition) | Persuade two scientists staying in a hamlet near a research complex. | One agent is enough, backup optional. You arrive by sewer raft. Small arms only: no shotguns near the scientists, and pick their bodyguards off carefully so the targets are not hit. | both |

#### Russia and Central Asia

| Territory | Mission (type) | Objective | Short tactic | Src |
|---|---|---|---|---|
| Urals | Clean Sweep (combat sweep) | Clear the remaining enemy agents inside the city limits and return to the pick-up point. | Two agents cover the city quickly: either keep both tight and focus fire on one target at a time, or leave one behind with a longer-ranged weapon to cover the other. Enemy and police are weak. | both (the 3DO text calls it an intelligence raid on unarmed agents) |
| Siberia | Spring Cleaning (combat sweep) | Wipe out at least three defence squads in a town split in two by a rail line. | Full squad; one or two agents with support weapons trail behind as cover. The shuttle train is the only crossing: clear one half completely before moving **the whole squad** across. Never split the squad between the halves. | both |
| Kazakhstan | Scum Patrol (combat sweep) | Sweep a city in anarchy after its mayor's death and clear out at least three rival squads. | Automatics plus some long-range support and Medikits. Keep together, stay out of the crossfire, let the rival squads fight each other, then mop up. | FAQ |
| Mongolia | Snatch and Grab (personnel acquisition) | Persuade Professor Valken, attending a conference in the research labs in the southern sector, then get everyone to the pick-up zone. | Land at the chemical plant in the north. A small squad draws less attention; shotguns do for the slums, but **no shooting inside the research complex**. The labs are reached only from the upper street level, so finding a way up to the walkways comes first. | both |
| Kamchatka | Waterworks (assassination) | Kill a politician's wife, believed to be in the docks of a floating city; an informer may have to be persuaded to reveal where. | A lone assassin with a long-range rifle. If the house is guarded, wait for her to come out and take the shot from range. Police are weak. | both |

#### Middle East

| Territory | Mission (type) | Objective | Short tactic | Src |
|---|---|---|---|---|
| Iraq | Business Initiative (assassination) | Kill a former employee running his own business with stolen company technology. His complex is in the south-west corner, by the railway. | A lone assassin with one or two agents as backup. Rumoured tunnels lead into the complex (shotguns for close quarters down there); on the surface, use the train to approach without alarming the police. | both |
| Iran | Grand Opening (assassination) | Kill a former councillor opening a shopping centre on the north bank of a canal that splits the city. | Secure the nearest bridge before crossing. Uzis against rival agents (at least three Syndicates want the same information), long-range weapons against any bodyguards. | both |
| Arabia | Information Studies (personnel acquisition) | Persuade two reporters in a nearby city. | Three agents: one Persuadertron per reporter, the third watching the rival tactical squad. Do not open fire unless fired on, and keep the reporters out of any crossfire. | both |

#### North Africa

| Territory | Mission (type) | Objective | Short tactic | Src |
|---|---|---|---|---|
| Algeria | Rampage (combat sweep) | Clear every enemy agent from a city after a retail outlet was overrun; at least five rival squads. | Full squad kept tight so you can focus fire. Take the only road bridge early (vehicles only), carry plenty of Medikits and pick up enemy weapons to save ammunition. | both |
| Libya | The Payoff (assassination) | Kill a corrupt mayor meeting his chiefs of staff in the large central building. | Whole squad. Destroy the three rival combat teams first, then split and go in through both entrances, sniping guards at range first. | both |
| Mauritania | Under Guard (personnel acquisition) | Bring a scientist out of a heavily guarded research building. She is most exposed on her occasional walks. | Two agents: a sniper with a long-range rifle clears the guard points along her route from maximum range; the second agent persuades her. A stray shot can kill her, so do not alert the guards. | both |

#### Sub-Saharan Africa

| Territory | Mission (type) | Objective | Short tactic | Src |
|---|---|---|---|---|
| Nigeria | Body Snatchers (personnel acquisition) | Persuade an activist who runs an underground communications network. The drop is only "somewhere in the vicinity". | One agent for a quick, quiet job; add one or two for cover fire if rival Syndicates show up. | both |
| Sudan | Vengeance (assassination) | Kill two street informers selling information to a rival; they hide in separate buildings in the east and south. | Destroy the rival strike squads first, then hunt the targets one at a time (only the first one's location is known). Bring plenty of ammunition. | both |
| Zaire | The Policeman's Ball (personnel acquisition) | Persuade the incoming police captain (in a rival's pocket) and bring him to the landing zone. He is in the north-west, armed, and harder to persuade than a civilian. | One or two agents with light automatics and at least one Persuadertron, kept together. With a bigger squad, lure the rival team into an ambush. Never fire near the target. | both |
| Kenya | Reds Run (escort) | Escort an exposed undercover agent to the rendezvous while three drop ships land about twelve enemy agents to capture her. | Two or three agents with light automatics and long-range weapons. Keep the enemy pinned at long range; no support or area-effect weapons near her. | both |
| Mozambique | The Alleyway (equipment acquisition) | Seize the RLX 240 prototype rocket launcher from a secure room on the roof of the far building of a desert science base. | Your strongest squad. The long approach alley is covered from both sides: keep to one side, and consider sending a lone agent round the flank to the main building. | both |
| South Africa | Every Formation a Parade (assassination) | Kill a military official arriving for an inspection; he is greeted at the north-side transport deck and may flee. | Whole team, kept tight; you are dropped on the perimeter and need transport to get in. Kill the heavy-weapons specialists first (about 30 soldiers, mostly light automatics). An armoured transport collects you afterwards but will not wait. | both |

#### South and East Asia

| Territory | Mission (type) | Objective | Short tactic | Src |
|---|---|---|---|---|
| India | Ransom (assault) | Kill a bandit leader (an ex-army corporal) holding the city to ransom from a complex with one entrance. | Long-range weapons for the perimeter guards, heavy weapons for clusters. Snipe the leader without going in if you can; if you must enter, take the guards one at a time. | both |
| China | Purge (combat sweep) | Wipe out the rival agents infesting a nearby city. | Full squad with automatics; sweep methodically so none are missed. | both |
| Far East | 1st Recon Squad (reconnaissance) | Land at the south-west docks, hold a beachhead, sweep the area clear of rival agents and return to the docks. | Full squad kept together: Uzis with long-range support and Medikits. Expect a hot landing; enemy surveillance spots the craft early. | both |
| Pacific Rim | Walk on the Wild Side (combat sweep) | Remove the rival Syndicates terrorising a town. | Tight squad, light automatics with a long-range or support weapon for cover; sweep methodically. | both (the 3DO text folds it into the China entry) |
| Indonesia | Stir Crazy (raid and rescue) | Break an informer out of the penitentiary; he waits by the lights in the centre of the exercise yard. | Fast in, fast out in the car provided — it is the only way into the yard, so protect it. Guards patrol raised catwalks, two sit in the tower over the big gate and more are in a building east of the prison. Pull up beside him, let him in and leave; passengers can shoot from the car. | both |

#### Australasia

| Territory | Mission (type) | Objective | Short tactic | Src |
|---|---|---|---|---|
| Western Australia | XPPFG Capture (equipment acquisition) | Break into a rival's complex and seize a prototype personal shield generator. | Full squad. First destroy the roaming rival squads with Uzis and Miniguns, then attack the building from two sides at once so the defenders split their fire; long-range weapons pick guards off before they close. | both |
| Northern Territories | Twin Cities (assassination) | Kill two rebel activists in a double city; their exact location is not given. | One or two low-key agents with long-range rifles (stay quiet to keep the police out of it): one flushes the rebels out of the house, the other snipes. Access to the two road bridges is restricted — you need a vehicle to cross, and to reach the pick-up. | both |
| New South Wales | I Shot the Sheriff (combat sweep) | Kill every police officer in a city with a corrupt force. | Whole squad with light automatics; clear house by house, and take the police's weapons when ammunition runs low. Rivals with an interest in the police may send defence squads. | FAQ |

#### North America

| Territory | Mission (type) | Objective | Short tactic | Src |
|---|---|---|---|---|
| Greenland | Supply Line (personnel acquisition) | Assault a military training camp, persuade Mr Carson and take him to the landing strip. | Three agents, one trailing with a long-range weapon. The main gate is the only way in (a ground car is provided). Snipe the guard towers along the fence from maximum range; no heavy or area weapons near Carson. Soldiers rush you as soon as you enter. | both |
| Northeast Territories | EX750 Capture (equipment acquisition) | Take an anti-tank weapon from a locked building in the south of the military base in the south-east of the city. | Full squad split into two groups so one survives if the other is wiped out; long-range or heavy weapons on the perimeter guards, Miniguns on the rest. *(3DO)* if a car blocks the exit, go round the nearest building and shoot it from the side. | both, but the 3DO text calls the prize a laser |
| Northwest Territories | AWOL (personnel acquisition) | Order a group of malfunctioning early-model agents back to base for reprogramming before two rival Syndicates grab them. | Accurate weapons only (no spray or area weapons). The hard part is telling them from enemy agents: check the scanner, and note that yours do not shoot at you *(3DO)*. | both |
| Alaska | Assault the Fortress (assault) | Strike the fortress ahead of the main force: kill the base commander, destroy two APCs and steal the medical rescue vehicle back to the drop zone. | All agents, close-range and area weapons, plus support weapons or explosives for the APCs. A frontal drive through the blast doors in the car provided is the least exposed route (the side entrance to the roof is heavily guarded). **Do not destroy the ambulance** — it is your way out. | both |
| Yukon | The Lady Is a Tramp (personnel acquisition) | Persuade Miss Westwood, at her small house in the south-east, and bring her to the landing zone. | Full squad with the best weapons, several Medikits and at least one Persuadertron; the other agents keep at least two rival Syndicates' squads off the persuading agent. | both |
| Newfoundland | Dragons Breath (combat sweep) | Stop a rival Syndicate's prototype weapon test on a settlement and grab anything worth researching. | Full squad. All four enemy squads carry Flamers — deadly close up, short-ranged — so pin them at long or medium range with automatics. | both |
| California | Chem Corp Plant (personnel acquisition) | Persuade Dr Cauldwell at the plant in the south-east corner of the city and get him out. | Full squad with automatics; long-range weapons for his bodyguards so you do not hit him. Aggressive rival Syndicates are about. | both |
| Rockies | Old MacDonald (raid and rescue) | Destroy the APC in the courtyard that carries the enemy's communications gear, then rescue two prisoners held in an outhouse south of the main complex. | Split the squad: one section takes out the APC with anti-tank weapons and handles the courtyard guards; the other waits by the outhouse and kills its guards once the APC is down. A ground car on the premises is the getaway. | both |
| Colorado | Convoy (assassination) | Kill a government minister travelling by convoy (two APCs and the police car he rides in) from the station to the heliport. | One agent does as well as four. Either hit the convoy head-on with heavy weapons on the police car, or steal a car, follow it and open up with automatics when he steps out for the heliport (precise timing), or combine both. The route is lined with armed police. | both |
| Mid West | The Families (assassination) | Kill the heads of several crime families at their monthly meeting. | One or two agents (a third can hold the police off — they are in the families' pocket and will side with them). Light automatics on the guards, a shotgun or close-assault weapon to clear the house in one go; be quick. | both |
| New England | Anarchy (personnel acquisition) | Persuade three political candidates in the city centre and return to the drop zone. | Large squad with a Persuadertron. Avoid the rival squads and never stand between two of them; mop up afterwards if you like. There are no police. | both |
| Southern States | Sniper (assassination) | Kill a widow on her private island in the west of the city. | One long-range sniper firing from a neighbouring rooftop: the island cannot be reached on foot, and guards patrol it round the clock. | both |

#### Central and South America

| Territory | Mission (type) | Objective | Short tactic | Src |
|---|---|---|---|---|
| Mexico | Deep Zone (equipment recovery) | Recover the scanner carried by a missing agent, somewhere in the south-west of the city, and return it to the landing zone. | Speed first: avoid fights and grab the scanner before the well-equipped rival squads do. If caught, fall back to an ambush and split so the enemy has several targets. | both |
| Colombia | Carry On Doctor (escort) | Steal an ambulance, take it to a doctor and escort him to the executive who needs treatment. | Find the ambulance first; one agent drives it while another guards the doctor. Once there, get out and let the doctor drive himself. | both |
| Venezuela | Behind the Wall (assassination) | Kill a renegade former agent held for interrogation in a safe house between two large buildings. | The only way into the courtyard is over the rooftops and down an access ramp. One or two agents hold the rooftops with long-range weapons; a third goes down with light automatics for the guards and the target. Keep the rival squads away from the house. | both |
| Peru | The Runner (assassination) | Kill a military adviser hiding in a bunker before he can leave. | One or two strike agents, plus one guarding the bunker's rear exit. No vehicle: walk from the drop point near the southern docks to the tunnel entrance. The city is raised on supports — anyone who falls off struggles to get back up. | both |
| Brazil | Deep Strike (sabotage) | Destroy every vehicle at a rival supply base west of the city, including the one you arrive in. | Heavy or close-assault weapons for the vehicles, support or long-range weapons for the guards (one squad). Drive in, get your squad out, then destroy the last car. | both |
| Paraguay | Database (personnel acquisition) | Reach a malfunctioning rival undercover agent before at least three rival squads do and persuade him with the uplink fitted to your Persuadertron; the mission ends when the upload finishes. | One fast agent carrying the Persuadertron. | both |
| Uruguay | Pick and Choose (sabotage) | Break into a compound, destroy the troop-carrier APC, then steal the surveillance APC and drive it to the pick-up point. | One agent is enough: support weapons or a Flamer, plus explosives. Make sure you destroy and steal the right vehicles. | both |
| Argentina | Helping Hand (escort) | Escort a stranded undercover spy to his safe house past at least three rival squads. | Full squad, kept between the spy and the enemy but not so close that stray shots hit him; one agent clears the path ahead. | both |

#### Ocean

| Territory | Mission (type) | Objective | Short tactic | Src |
|---|---|---|---|---|
| Atlantic Accelerator | The Big Black (combat sweep) | Clear the floating research station of all enemy agents: seven rival Syndicates have allied against you, and the station's own security (Gauss Guns and Miniguns) will probably side with them. | Whole squad, fully modified, at least two with heavy or support weapons, plus Medikits and Energy Shields (switch the shields on first *(3DO)*). Ambush smaller groups, keep moving so you are not overwhelmed, and scavenge ammunition from the dead. | both |

### 5.6 American Revolt — mission-by-mission

**Setup.** American Revolt starts later in the story: EuroCorp rules Europe, Asia and Africa, but the
Americas have revolted and rival Syndicates are exploiting the uprising. You start owning the Old World,
with top-tier modifications and weapons, and must retake the Americas. It is considerably harder than
the base game (Wikipedia). It adds two items: an **air strike** called in from a hand-held unit (the
"air raid com", which bombs a wide area over several passes) and a **cloaking device** that makes an
agent look like a civilian (Wikipedia; Webb's guide).

The notes below are paraphrased from Russell Webb's *Syndicate: American Revolt Strategy Guide* (the
only mission-by-mission source found). Objectives marked *(inferred)* are the guide's implied goals, not
quoted briefings. Difficulty is Webb's rating. Treat these as **[Reported]**: one source, not checked
against the game. The numbering follows Webb's list; the game decides which territories flash next.

| # | Territory | Mission name | Difficulty | Objective |
|---|---|---|---|---|
| 1 | Alaska | Defend the Fortress | Easy | Protect an advisor entering a complex *(inferred)* |
| 2 | Northwest Territories | The Hitman | Moderate | Not stated in the guide |
| 3 | Northeast Territories | Guardian Angels | Moderate | Escort an executive *(inferred)* |
| 4 | Greenland | Heal the World | Easy | Obtain the ambulance *(inferred)* |
| 5 | Newfoundland | Hostile Takeover | Moderate | Reach an executive *(inferred)* |
| 6 | Yukon | Police Protection | Difficult | Protect the C.I.U. *(inferred)* |
| 7 | California | We Need You | Difficult | Assassinate a target in the north-west corner *(inferred)* |
| 8 | Rockies | The Driver | Difficult | Clear the road for a car *(inferred)* |
| 9 | Mid West | Meat Grinder | Moderately easy | Not stated in the guide |
| 10 | New England | Science Project | Difficult | Eliminate a target in the far north-west building *(inferred)* |
| 11 | Colorado | There Goes the Cavalry | Difficult | Destroy the cars *(inferred)* |
| 12 | Southern States | Grid Ruin | Moderately easy | Reach the informant quickly *(inferred)* |
| 13 | Mexico | Police Story | Easy | Eliminate a police target *(inferred)* |
| 14 | Atlantic Accelerator | Guard Duty | "Surprisingly easy" | Defend the complex *(inferred)* |
| 15 | Colombia | Madman Returns | Moderately easy | Take the patrolling police car or storm the compound *(inferred)* |
| 16 | Peru | All Quiet | Easy | Reach the exit point *(inferred)* |
| 17 | Venezuela | S.O.P. | Moderate | Clear the squads and reach the eastern fence *(inferred)* |
| 18 | Brazil | Louder Than Words | Moderately easy | Secure the exit in the pod car near the drop point *(inferred)* |
| 19 | Paraguay | Guardian Angels | Difficult | Protect an executive *(inferred)* |
| 20 | Argentina | Refusable Offers | Difficult | Assassinate the primary target *(inferred)* |
| 21 | Uruguay | Medicine Man | Difficult | Clear the doctor's guarded complex *(inferred)* |

**Mission notes (paraphrased from Webb):**

1. **Alaska — Defend the Fortress.** One well-armed agent can do it: two miniguns plus two Gauss guns
   (or a laser). Go into Panic Mode, move east to the edge of the balcony, destroy the military APC and
   then the four agents heading for the advisor before they reach him. Clear the rest of the courtyard;
   destroying the fire truck opens a path.
2. **Northwest Territories — The Hitman.** Agents arrive in waves carrying miniguns, and guard
   buildings hold laser-armed guards. Take 3–4 agents with 2–3 miniguns, and hold a defensible spot —
   the fenced ledge just east of the drop point — to thin the waves before advancing. Be careful near the
   guard buildings.
3. **Northeast Territories — Guardian Angels.** Get into the ambulance and park it in front of the
   executive's car. Destroy the APC through the car gates with lasers or Gauss guns, then post agents on
   both sides of the gate to snipe the police car and the squads closing in. Clear the destination
   (a Gauss guard and a stationary agent group) before leading the executive through. Do not chase his
   car.
4. **Greenland — Heal the World.** Raise Adrenaline and fire briefly at the departing car so the
   civilian stops, then deal with him. Pick off the guards along the perimeter fence with miniguns,
   destroy the black APC to the south, then take a car to the ambulance and leave to the north.
5. **Newfoundland — Hostile Takeover.** Hold a spot just south of the door near the west entry point
   and break the first agent wave with miniguns. Approach the executive slowly, drawing his Gauss-armed
   guards to the building edges where your own Gauss guns can reach them from outside. Persuadertrons are
   recommended.
6. **Yukon — Police Protection.** Four agents with lasers and a minigun each, plus a scanner and an
   air raid com. Several squads head for the C.I.U.: kill those first, defending from the corner
   north-west of the drop point or the building corner due west across the plaza. Use an air strike on
   the south-western platform island (at least six agents) if ammunition runs low.
7. **California — We Need You.** Heavy agent attacks and a heavily guarded target in the north-west.
   Switch between lasers (for APCs) and miniguns (for Gauss and time-bomb carriers). Clear the first
   squads, hold the fenced compound to the south and fire on agents as they round the corner, then go
   for the target — or air-strike it once the agents are gone.
8. **Rockies — The Driver.** Break the agent waves with miniguns. Send one agent to snipe the guards
   around the fire truck blocking the road — keep the truck intact. Clear the pockets of police and
   guards to the west and south-west; bomb the buildings with Gauss guards or take them one agent at a
   time. Lure the four guards in the south-western complex out with gunfire and kill them at the door.
9. **Mid West — Meat Grinder.** An agent assault backed by police and guards with mixed weapons. One or
   two agents with miniguns can manage; keep guns holstered to avoid police attention and use the
   buildings near the drop point as cover. Lasers help against Gauss-armed agents.
10. **New England — Science Project.** Destroy the APC to the north and its agents with lasers first,
    then fall back south behind buildings. When it quietens, climb the ramped building to the north and
    snipe agents and guards. Finally persuade or pick off the target's (about six) guards one by one.
11. **Colorado — There Goes the Cavalry.** Air strikes fall in the first 30 seconds: run west until the
    bombing stops, then return to the drop point to fight the agents coming up the ramp and round the
    southern corner. Four agents with two miniguns, one or two lasers, a scanner and an air raid com.
    Dead guards drop lasers and heavy weapons.
12. **Southern States — Grid Ruin.** Reach the informant fast: after a minute or two the agents along
    the far west perimeter rush him. Use lasers on the main group in his complex before they can aim
    their Gauss guns; an air strike can clear the western agents after the first wave.
13. **Mexico — Police Story.** Bomb the police car in the north-east corner immediately, before it
    starts moving about a minute in. Fight past the agents with sustained minigun and laser fire. The
    guards north of the drop point are dangerous without an air strike there too.
14. **Atlantic Accelerator — Guard Duty.** Put all agents in Panic Mode and air-strike the eastern
    platforms early. One agent with several miniguns holds the corner to the south-east; a second with
    lasers supports. Kill the military guards quickly to avoid air strikes.
15. **Colombia — Madman Returns.** Do not send agents after the car east of the drop point. Either take
    the circling police car or approach the gates and fight the agent truck that intercepts you. If the
    cars are destroyed, air-strike the northern compound. Do not charge into the middle of enemy squads
    early.
16. **Peru — All Quiet.** Max Adrenaline, draw Persuadertrons and persuade every roaming agent,
    policeman and guard. With that following, assault (or air-strike) the guards at the exit point and
    the agent-filled subway.
17. **Venezuela — S.O.P.** Four agents with one or two miniguns each. Max all IPA levels and move east
    towards the fence, away from the Gauss guards west of the drop point. Many enemy agents carry time
    bombs or explosives: pin them with minigun fire and whole squads blow up together. Expect many air
    strikes.
18. **Brazil — Louder Than Words.** Miniguns and one or two lasers against the aggressive agents at the
    drop point, then air strikes on the western agent line and guards to secure the pod-car exit.
19. **Paraguay — Guardian Angels.** Panic Mode on all agents. Send one agent north-east to drive the
    executive into a corner building, then regroup and move the squad north-east out of the air-strike
    zone and clean up with miniguns and lasers. Pre-emptive air strikes south and far west help if time
    allows.
20. **Argentina — Refusable Offers.** Gauss squads come from two or three sides: pin them with miniguns
    before they fire. When the area is clear, get a long-range fix on the target and blow down the walls
    around him, or work through his guards using nearby buildings as cover.
21. **Uruguay — Medicine Man.** The hardest finish in Webb's list: about 53 laser-armed guards hold the
    doctor's complex. Four agents with two miniguns each, a scanner, an air raid com, a Persuadertron and
    lasers or Gauss guns. Hold position north of the drop point by the fence and catch agents as they
    round the corner; after two squads, switch to lasers or Gauss against the south-eastern Gauss squad.
    Use precise air raids on the laser guards, then persuade the rest. Scavenge Gauss guns and lasers from
    the dead, and save money for air raids.

**Recurring advice in Webb's guide:** fight from building corners; carry miniguns for groups and lasers
for vehicles and Gauss-armed enemies; always take a scanner; keep money aside for air strikes; scavenge
heavy weapons from corpses.

---

## 6. Maps

No map images are provided for this game. The repo has no extracted maps for Syndicate, and the mission
maps are compressed game data that has not been decoded. In the game itself:

- The **Mission Brief** map shows the drop zone (flashing red and white) and enemy agents (flashing red);
  the target is only revealed once the mission starts. **Enhance** sharpens it, at a price (manual).
- The in-mission **Scanner** is your live map: it shows buildings, roads and rail, people by type, and a
  locator line to the target and the evacuation zone (§4.8).

The world map's 50 territories are listed in §7.4.

---

## 7. Reference

### 7.1 Weapons

Costs, ammunition, range and per-shot ("Shot") cost as shown on the in-game Weapon Details screen,
transcribed in King Toko's guide (not re-checked in the game for this guide). Range is in the game's own
units; larger is longer. "Shot" is the unit cost of ammunition — what you pay per round when
reloading (manual, Weapon Details).

| Weapon | Class | Cost | Ammo | Range | Shot | Notes (manual) |
|---|---|---|---|---|---|---|
| Persuadertron | Firearm | 5,000 | — | 256 | — | Non-lethal; converts targets (§4.4). Available from the start |
| Pistol | Firearm | 0 | 13 | 1,280 | 0 | Free starter. Cheap, quickly outclassed |
| Shotgun | Firearm | 250 | 12 | 1,024 | 2 | Wide spread, strong up close, short range |
| Uzi SMG | Firearm | 750 | 50 | 1,792 | 2 | Fast fire, plenty of ammo — "the mainstay of any offensive force" |
| Long Range rifle | Firearm | 1,000 | 30 | 6,144 | 2 | Single-shot, very accurate — assassinations and overwatch |
| Flame Thrower | Support | 1,500 | 1,000 | 512 | 1 | Very short range; burning jelly; anti-vehicle and crowds; heavy |
| Mini Gun | Support | 10,000 | 500 | 2,304 | 10 | Devastating rate of fire; an unmodified agent struggles to carry more than one |
| Laser Gun | Support | 35,000 | 5 | 4,096 | 2,000 | Beam cuts through targets and whatever is behind; anti-vehicle, sniping |
| Gauss Gun | Support | 50,000 | 3 | 5,120 | 15,000 | Three long-range explosive rockets; kills tanks and groups |

### 7.2 Equipment

| Item | Cost | Notes (manual) |
|---|---|---|
| Scanner | 500 | Shows people, vehicles and equipment nearby; pinpoints mission objectives with an identifier beam. Available from the start |
| Medikit | 500 | Restores one agent's health; single use. Available from the start |
| Access Card | 1,000 | Opens some security doors; police treat the carrier as police |
| Time Bomb | 25,000 | Timed explosive; kills people and destroys vehicles, but does not damage structures. Drop it with a right-click on its icon, then run |
| Energy Shield | 8,000 | Force field that stops all projectiles; very short life (ammo 200, shot 15 per King Toko) |
| Auto Mapper | — | Named in the game's item table but not described in the manual; its availability in normal play is unconfirmed |
| *Air raid com* | — | **American Revolt only**: calls an air strike over a wide area (Wikipedia; Webb) |
| *Cloaking device* | — | **American Revolt only**: makes the agent look like a civilian (Wikipedia) |

Costs for equipment from King Toko's guide.

### 7.3 Internal item order

The game lists items in this order on the Equip/Mods/Research screens (executable item table): Legs
V1–V3, Arms V1–V3, Chest V1–V3, Heart V1–V3, Eyes V1–V3, Brain V1–V3, Persuadertron, Pistol, Gauss Gun,
Shotgun, Uzi, Mini-Gun, Laser, Flamer, Long Range, Scanner, Medikit, Time Bomb, Access Card, Auto
Mapper, Energy Shield.

### 7.4 Territories

The 50 territories, grouped by region (names from the manual; the executable stores them in the same set,
spelling "Columbia" as "Colombia" in its English table):

| Region | Territories |
|---|---|
| Europe | **Western Europe** (home), Central Europe, Eastern Europe, Scandinavia |
| Russia and Central Asia | Urals, Siberia, Kazakhstan, Mongolia, Kamchatka |
| Middle East | Iraq, Iran, Arabia |
| North Africa | Algeria, Libya, Mauritania |
| Sub-Saharan Africa | Nigeria, Sudan, Zaire, Kenya, Mozambique, South Africa |
| South and East Asia | India, China, Far East, Pacific Rim, Indonesia |
| Australasia | Western Australia, Northern Territories, New South Wales |
| North America | Greenland, Northeast Territories, Northwest Territories, Alaska, Yukon, Newfoundland, California, Rockies, Colorado, Mid West, New England, Southern States |
| Central and South America | Mexico, Colombia, Venezuela, Peru, Brazil, Paraguay, Uruguay, Argentina |
| Ocean | **Atlantic Accelerator** (final mission) |

The territory box shows each territory's name, population, tax rate (unknown until you win it) and owner
(manual).

### 7.5 Mood ladder and tax

| Mood (best → worst) | What to do |
|---|---|
| Very Happy | Room to raise tax |
| Happy | Room to raise tax |
| Content | The safe ceiling — stop raising here |
| Unhappy | Lower tax; rebellion risk (manual: anything below Content) |
| Discontent | Lower tax now |
| Rebellious | Expect a re-conquest mission |

### 7.6 Persuasion quick reference

| Brain | Guard | Police | Agent | Cheapest way to one enemy agent |
|---|---|---|---|---|
| None | 4 | 8 | 32 | 32 points, e.g. a large crowd plus guards and police |
| V1 | 2 | 4 | 16 | e.g. 4 civilians + 3 policemen (16) |
| V2 | 1 | 3 | 11 | e.g. 1 civilian + 1 guard + 2 policemen (12) |
| V3 | 1 | 2 | 8 | 1 civilian + 1 guard + 1 policeman (manual) |

Point values: civilian 1, guard 3, policeman 4, enemy agent 32. The V1 and V2 examples are this guide's
arithmetic from the manual's tables.

---

## 8. Tips & strategy

### 8.1 Economy

- **Tax every territory up to Content after each win**, and check moods every time you are on the world
  map; lower tax the moment a territory reads Unhappy (manual).
- Income arrives over time, so taxing early pays more than taxing late.
- **Sell** what the next mission does not need, **reload** instead of re-buying, and **transfer** gear
  from benched agents rather than buying new (manual).
- Buy **Info** and **Enhance** for hard or unfamiliar missions; skip them on easy ones.
- Keep enough in reserve to re-equip after a disaster: running out of money is not game over, but
  sending agents in with pistols usually leads to it (manual).

### 8.2 Research

- Never leave the research slot idle.
- Use **Funding +** when you need an item for the next mission; **Funding −** when you are saving.
- V3 mods need V2 finished first — plan the order (manual).
- A high-version **Brain** transforms the Persuadertron (§4.4); good Legs keep agents alive.

### 8.3 Squad and loadout

- Two agents are enough for easy missions; fewer agents are easier to watch and cheaper to lose
  (manual).
- Always carry a **Scanner** on one agent.
- One **Medikit** per agent is an emergency heal, not a healing supply.
- Watch weight: an unmodified agent carrying a Minigun or Flamer is slow; get **Arms** mods before
  loading up heavy weapons (manual).
- Give the Persuadertron to the agent with the best Brain mod.

### 8.4 In the mission

- **Draw weapons late, holster early.** Police only engage armed agents (manual).
- Study the scanner first: red dots are enemy agents, grey flashing circles are guards, blue are police,
  the white flashing dot with a locator line is the target (manual).
- **Group mode** for moving; single control for fighting, so you can switch the active agent as hits
  land and keep everyone alive (manual: respond to hits by switching active agent).
- **Grab weapons** from every body, yours and theirs (manual).
- **Rest IPA levels** when safe so boosts work when you need them; Panic Mode is the emergency button
  (manual).
- Persuaded targets and VIPs must reach the evac zone — escort them, do not run ahead (manual).

### 8.5 Common mistakes

- Taking all four agents (and all your gear) into a mission two agents could do.
- Pushing tax past Content and then fighting rebellions.
- Buying a heavy weapon for an agent without Arms mods.
- Firing in front of police without need.
- Losing the agent that carries the only Scanner or Persuadertron.

---

## 9. Cheats & exploits (no trainer needed)

### 9.1 Built-in cheat codes, debug modes and launch switches

#### Company-name cheats (DOS Syndicate)

**How to enter:** Main menu → **Configure Company** (F1) → **Company Name** → type the code exactly,
with the spaces → OK → **Accept**. The DOS executable checks the code when you leave the Configure
Company screen, against **both** the Company Name and Your Name fields, so either field works
(executable code). Set it before starting the campaign. Because the check runs whenever you leave that
screen, it should also take effect if you go back to the main menu mid-campaign (not play-tested).

All six strings sit side by side in the base game's `MAIN.EXE`, and the routine that tests them was read
in this repo's disassembly, so the effects below come from the game's own code, cross-checked against
published cheat lists.

| Code | Effect | Tag |
|---|---|---|
| `NUK THEM` | Lets you attack any territory, not just flashing neighbours | **[Verified]** — string and flag in the executable; "attack any country / all missions" in three independent cheat lists |
| `ROB A BANK` | Sets the Budget to **100,000,000** | **[Verified]** — the code writes exactly 100,000,000; matches every list |
| `TO THE TOP` | `NUK THEM` + `ROB A BANK`, **and** marks every modification and every piece of equipment as researched and available | **[Verified]** — executable. Web lists mention only the territory and money parts |
| `COOPER TEAM` | Everything `TO THE TOP` does, **plus** every agent in the Cryo Chamber gets all modifications at the top version and a full eight-item loadout. By this guide's reading of the item numbering the loadout is heavy weapons, energy shields, a Persuadertron and a time bomb; the exact items are unconfirmed in play | **[Verified]** — executable; lists describe it as "$100 million, all mods and weapons", "full weapons", "unlocks everything" |
| `WATCH THE CLOCK` | Makes game time pass much faster, so research finishes and tax income arrives sooner | **[Verified]** — the flag changes the clock routine to advance in large steps; "speeds up research time" / "speeds up time" in two lists |
| `DO IT AGAIN` | Adds a **REPLAY** button to the Mission Debriefing screen in single-player, so you can replay the mission just played, **and** switches on the **Ctrl+C** mission skip (below) | **[Verified]** for the Replay button and the Ctrl+C link (executable). One list says the replay keeps the items you obtained — **[Reported]** |

Notes:

- The code is re-checked every time you leave Configure Company. Because `ROB A BANK`, `TO THE TOP` and
  `COOPER TEAM` *set* the Budget to 100,000,000 rather than add to it, revisiting the screen with the
  name still in place puts the Budget back to 100,000,000. Renaming the company switches `NUK THEM`,
  `WATCH THE CLOCK` and `DO IT AGAIN` off again. (Executable code; not play-tested for this guide.)
- **`NEARLY THERE`** ("completes all missions except the first") appears in one RISC OS-oriented list.
  The string is **not present** in the DOS executable, so it does not work on the PC.
- **"Mike's Team"** with a particular logo appears on one trivia site; no such string exists in the DOS
  executable. Not a PC cheat.
- **Wrong figures in some lists.** TheCompany's 1995 FAQ says `TO THE TOP` gives "1 million"; the
  executable sets the Budget to 100,000,000, as every other list says. The iconbar article says
  `WATCH THE CLOCK` was added by R-Comp for the RISC OS port. That is wrong for the PC: the string and its
  clock code are in the 1993 DOS executable.
- **American Revolt:** this repo analysed only the base-game executable. Whether the same names work in
  the data disk's separate `MAIN.EXE` is still **unconfirmed**. A further web search (December 2026)
  found the same base-game lists and nothing specific to the data disk, and the one American Revolt
  walkthrough found lists no cheats. The data disk already starts you with top-tier mods and weapons
  (Wikipedia).
- Console versions (SNES, Mega Drive) use passwords, not company names; none of them apply to DOS.

#### Keyboard cheats

| Key | Effect | Tag |
|---|---|---|
| **Ctrl+C** during a mission | Ends the mission as **completed** — but **only with `DO IT AGAIN` as the company name**. The mission's success check calls the same "mission complete" routine it uses when every objective is done if the **C** key is held down *and* the `DO IT AGAIN` flag is set. The check looks only at the C key, not at Ctrl, so a plain C may work too (not play-tested). Without the cheat name the key does nothing. | **[Verified]** — this repo's disassembly of the DOS `MAIN.EXE` (the cheat flag is read in the mission-objective check next to the C-key state), matching two cheat lists (Cyberly, iconbar) that tie it to `DO IT AGAIN` |
| Click a territory, then **Enter** | "Mission select" | **[Reported]** — one list, no detail; may describe how `NUK THEM` is used |

#### Launch switches (DOS executable)

`MAIN.EXE` prints a "Syndicate Help options" list and accepts these switches **[Verified]** (strings in
the executable):

| Switch | Effect |
|---|---|
| `/s` | No sound |
| `/iirq<n>` | Set the sound card IRQ to *n* |
| `/idma<n>` | Set the sound card DMA channel to *n* |
| `/iio<n>` | Set the sound card I/O port to *n* |

An unknown switch prints "Invalid option". There is no debug or level-select switch in the list.

The executable's switch parser also accepts a few letters the help text does not list: `/c<n>`, `/d`,
`/h`, `/l`, `/n<name>` and `/p<n>`. From the code, `/c0`–`/c2` picks one of the game's three text
languages, `/n` stores a name used by the network code, and `/p` stores a number capped at 16. The others
set internal display or set-up flags. None of them touches money, research or missions, so none is a
cheat. They were read from the code and not play-tested. **[Verified]** (executable code) that they exist;
their effects are this guide's reading.

#### Debug modes and difficulty

No developer menu or debug key was found in the strings of the DOS executable. The game has **no
difficulty setting** — the manual's main menu offers only Configure Company, Begin Mission, Load and
Save, Restart and Quit.

### 9.2 Gameplay exploits and bugs

These are documented mechanics that can be pushed further than intended. Tags: **[Verified]** = two
independent sources or this repo's binary evidence; **[Reported]** = one source (the manual counts as
one source).

| Exploit | How | Tag |
|---|---|---|
| **Paid crowds** | Every persuaded person who is not an enemy agent and survives to the end of the mission is paid out as cash. Before finishing a mission, sweep the streets with the Persuadertron and bring a crowd along | [Reported] — manual |
| **Free agents with free gear** | Persuaded enemy agents join your Cryo Chamber with their weapons and experience. With Brain V3, 8 points (1 civilian + 1 guard + 1 policeman) flips an agent, and each converted agent is worth 32 points towards the next | [Reported] — manual's own worked example |
| **Loot and sell** | Grab every weapon from every body (yours and theirs); grabbed weapons can be sold after the mission like bought ones, or reloaded at the reduced reload price | [Reported] — manual |
| **Suicide finish** | An agent with a Chest V2/V3 mod that reaches the target unarmed can press Ctrl+D to complete the mission — useful when you are broke | [Reported] — manual |
| **Self-destruct for loot** | Self-destruct an out-of-ammo agent among enemies early; the blast kills them and your survivors pick up their weapons | [Reported] — manual |
| **Police disguise** | An Access Card makes police treat the carrier as police, so you can walk patrolled streets and open security doors | [Reported] — manual |
| **Replay farming** | With `DO IT AGAIN` as company name, the debriefing offers Replay; replaying a mission is a way to farm persuaded crowds and enemy agents | [Verified] Replay button (executable); farming value **[Reported]** |
| **Lookout agents** | Max an agent's IPA levels and leave it standing: it fires on threats by itself while you handle the others | [Reported] — manual |
| **Research for less** | Funding − lowers a project's cost (it just takes up to 10 days); if you have missions to play meanwhile, the slower, cheaper option costs you nothing | [Reported] — manual |

No duplication bugs or infinite-money glitches for the DOS version could be confirmed from two sources.
One cheat list's "easy money" tip involving the Gauss Gun is too garbled to reproduce and is omitted.

### 9.3 Save and file tricks

- **Save often, in rotating slots.** There are 10 save slots (manual). Save immediately after each
  successful mission (F3 from the main menu) and keep at least one older save in case a run of bad
  missions bleeds your roster or Budget.
- **Back up your saves.** Each slot is a file named `00.gam`–`09.gam` in the game's save folder
  (`c:/synd/save` in the original; the GOG package redirects it into its own folder). Copying the folder
  protects a campaign — and is the only way to keep more than ten points to return to.
- **Failed mission?** Reload the save from before it rather than accept the losses. Dead agents and the
  money spent on them are otherwise gone for good (manual).
- **Restart Game** (F4) starts a fresh campaign; combine with a company-name cheat if you only want to
  explore the later missions.
- **No difficulty setting** exists; the cheats in §9.1 are the only built-in "easy mode".
- **Emulator speed:** under DOSBox, lowering the CPU cycles (Ctrl+F11) slows the real-time missions,
  giving you more time to react; raise them (Ctrl+F12) if the city stutters. Pausing with **P** also lets
  you study the scanner and plan.
- **Language:** if the GOG build starts in the wrong language, use the `reset_language.bat` helper in
  the install folder (this repo's RE notes).

For direct memory/save editing, see the [Syndicate Plus trainer](../SyndicatePlusTrainer/AGENTS.md).

---

## 10. Sources

**This repository**

- `SyndicatePlusTrainer/docs/Syndicate-Reverse-Engineering.md` and
  `SyndicatePlusTrainer/docs/Syndicate-Strategy-Guide.md` — executable layout, item and territory
  tables, starting Budget, save slots. Cross-checked rather than copied (see the note below).
- `SyndicatePlusTrainer/.re_work/` — extracted strings of `SYNDICAT\MAIN.EXE` and the Ghidra
  decompilation of the routines that test the company-name cheats, set up a new game, run the clock and
  draw the debriefing screen. This is the evidence for every **[Verified] (executable)** statement above.
- The original DOS **Syndicate manual** (Electronic Arts, 1993; text by Neil Cook), as hosted by the
  libsyndicate project: <https://ipv4.icculus.org/projects/libsyndicate/ressources/syndicat.pdf>

**Web**

- iconbar.com, *Syndicate cheats* (RISC OS article listing the PC/Amiga company names):
  <https://www.iconbar.com/articles/Syndicate_cheats/index1031.html>
- Cyberly, *Syndicate* PC cheats: <https://www.cyberly.org/game-cheats/pc/syndicate.html>
- Cyberly, *Syndicate Plus* PC cheats: <https://www.cyberly.org/game-cheats/pc/syndicate-plus.html>
- EliteGuías, *Trucos Syndicate (1993)*: <https://www.eliteguias.com/trucos/s/syndicate_1993.php>
- Russell Webb, *Syndicate: American Revolt Strategy Guide*, hosted by Cyberly:
  <https://www.cyberly.org/game-cheats/pc-walkthroughs/syndicate-american-revolt.html>
- TheCompany, *Syndicate FAQ and strategy guide* v1.0 (May 1995; briefings and tactics for all 50
  base-game missions, plus a short cheat list), hosted by Mogelpower:
  <http://www.mogelpower.de/cheats/loesung.php?id=7254>
- Retrogames.onl, *Syndicate (3DO)* (anonymous walkthrough of the 3DO port, used to cross-check the
  mission objectives): <https://www.retrogames.onl/2017/11/syndicate-3do.html>
- Search results only (pages not opened): GameFAQs PC guides by zeldadomer and TheCompany
  (<https://gamefaqs.gamespot.com/pc/564590-syndicate/faqs/35052>, refused automated access); the
  Syndicate Wiki's *Maps (Syndicate)* page (<https://syndicate.fandom.com/wiki/Maps_(Syndicate)>,
  refused), whose search snippets for Western Europe, Iraq and the Urals match the objectives above.
- King Toko, *Syndicate Game Guide Part 00* and *Part 01 (Weapons, Equipment and Items)*:
  <https://kingtoko.com/2012/01/19/syndicate-game-guide-part-00-introduction-overview-objectives-territories-and-rival-syndicates>,
  <https://kingtoko.com/2012/01/19/syndicate-game-guide-part-01-weapons-equipment-and-items/>
- Wikipedia, *Syndicate (1993 video game)*: <https://en.wikipedia.org/wiki/Syndicate_(1993_video_game)>
- Wikipedia, *Syndicate: American Revolt*: <https://en.wikipedia.org/wiki/Syndicate:_American_Revolt>

**Confidence legend**

- **[Verified]** — confirmed by two independent sources, or by this repository's own analysis of the
  game executable.
- **[Reported]** — one source only (a single cheat list, the American Revolt walkthrough, or the manual
  describing a mechanic used as an exploit). Version caveats are stated next to each entry.
- Statements marked *(manual)* are taken from the 1993 DOS manual; *(executable)* from this repo's
  analysis of `SYNDICAT\MAIN.EXE`.

**Corrections to earlier material in this repo.** The RE notes describe `NUK THEM`, `WATCH THE CLOCK`,
`DO IT AGAIN`, `ROB A BANK`, `TO THE TOP` and `COOPER TEAM` as "mission code-names"; the decompiled code
shows they are the company-name cheat codes. The RE notes' territory table also lists an "E. Australia"
that does not exist, omits the Northwest Territories, and merges the Rockies with the Atlantic
Accelerator; §7.4 follows the manual and the executable instead. The RE notes give the Cryo Chamber as
8 records; the game keeps 18 agent slots per Syndicate, 8 of them filled at the start.
