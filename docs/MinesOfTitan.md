# Mines of Titan — Clue Book & Strategy Guide

*Westwood Associates / Infocom, 1989 · Covers: IBM PC DOS release (`TITAN.EXE`, files dated 1989-09-05; the same game also shipped in Activision's *Sci-Fi Power Hits* compilation) under DOSBox / DOSBox-X*

> **Spoiler levels.** Sections 1–4 are spoiler-light. Section 5 (Walkthrough) and the maps are full spoilers. Section 5.8 also summarises the contents of the boxed game's sealed "Secret Dossier", which the game tells you when to open.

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

Source keys used throughout (full list in [§10](#10-sources)): **[M]** Infocom Player's Guide, **[RC]** IBM Command Reference card, **[PH]** the *Sci-Fi Power Hits* manual (includes the Secret Dossier and annotated mine maps), **[CA]** The CRPG Addict's three posts and their comments, **[LP]** the Let's Play Archive playthrough by Spookydonut (its in-game screenshots were read directly; prices, menus and quest text quoted from them are what the DOS game printed), **[WP]** Wikipedia, **[RE]** this repo's reverse-engineering notes on `TITAN.EXE` and `SAVEGAME.DAT`.

---

## 1. The game at a glance

**Premise.** It is 2261 [WP; the dossier letter is dated 31 May 2261 [PH]]. You are **Tom Jetland**, a 22-year-old freighter pilot stranded on Saturn's moon **Titan**: a speck of ring debris punctured your fuel tank on entry, you jettisoned the cargo to save the ship, and Paramount Mining made you hock the ship to pay for the lost mining equipment [M]. Titan's four underground cities are run by Paramount Mining "Controllers". **Cornellius Wrak**, Controller of **Primus**, tells you contact has been lost with the newest city, **Proscenium**, and that the Controllers will pay a reward large enough to redeem your ship from customs to the first party that finds out why [M].

**Win condition.** Discover why contact with Proscenium was cut off [M]. In practice that means following a chain of side quests that hand you two key items (a "finder" and a prototype remote terminal), going down a volcanic vent on the surface into the Titanians' tunnels, and winning one last fight (see [§5](#5-walkthrough)).

**What kind of game it is.** A party-based science-fiction RPG with no character levels: you recruit up to six people from bars, buy their training with credits once they have earned enough experience, and fight on a top-down tactical grid [M][CA]. Cities are explored in first-person 3-D with an overhead mini-map; mines and caves are always shown from overhead [M]. There is no magic; "special" weapons come from the native Titanians. Most of the play time goes into money, training and side quests in three nearly identical cities [CA].

**Lineage.** *Mines of Titan* is a reworked version of Westwood's *Mars Saga* (Commodore 64, 1988, published by Electronic Arts). The setting moved from Mars to Titan, with some new storylines and creatures, while the cities and maps stayed largely the same [WP][CA]. The combat screen is very close to Westwood's *BattleTech: The Crescent Hawk's Inception* [CA]. Credits: original design Louis Castle and Brett Sperry; IBM programming David Dettmer [M].

**Versions.** Released for MS-DOS, Apple II and Commodore 64 [WP]. This guide covers the **DOS** version. The DOS program is `TITAN.EXE` (108,192 bytes) with nine `.OVL` overlays (city, town, surface, mine, computer, gamble, battle, 3-D combat, win) and the data files `DISK1.DAT`, `DISK2.DAT`, `DISKS.DAT` [RE]. Activision later bundled it in *Sci-Fi Power Hits*, installed under `SCIFI\TITAN` [PH]. Differences reported only for the Apple II are flagged as such.

**Running it today.**

- Mount the game folder in DOSBox and run `TITAN` [RC]. At first start the game asks for a **graphics adapter** (a Tandy 1000 mode is among the options) and the **number of disk drives**. Enter **3** when it lives on a hard drive (or a 3.5-inch disk); saved games then go into the current directory [RC]. Pick the adapter that matches DOSBox's emulated card; the Tandy mode needs `machine=tandy`.
- Turn **Num Lock off** if you move with the numeric keypad [RC].
- The title menu offers New Game, Load Game, a **demo**, and the title page [RC].
- **Copy protection:** weapon training sometimes opens with "You want to train, eh? First you need to know your weapon." The screen then shows only a weapon's small picture and asks for one figure from its spec box in the manual, e.g. "What is the barrel length of this weapon?" or "What is the weight of this weapon?" The Let's Play shows it at the **Combat Training Center** [LP]; the CRPG Addict met it in **War Game Room** training [CA]. Match the picture to the drawing beside each spec box, then type the value as printed, unit included (the Let's Play typed `386mm` for the flame thrower) [LP]. The full answer key is in [§7.6](#76-manual-weapon-spec-boxes-copy-protection-answer-key).
- The boxed game came with a **sealed envelope** (the "Secret Dossier"). The manual says not to open it until the game tells you to [M]. In the *Power Hits* manual the dossier is printed from page 151 with the same warning [PH].

---

## 2. Getting started

### 2.1 What you start with

Tom starts alone in a bar in **Primus** [M]. His opening sheet [LP]: male, age 22, **500 credits**; items Fists, a **.22 pistol** and a **flak jacket**; skills Administration, Blade, Cudgel, Handgun and Street at low ranks. Visit Wrak's office ("O" on the map): he offers a mining job and gives you the *Visitor's Guide to Titan* (the second half of the printed manual) [LP][M].

### 2.2 Recruiting

- Recruits are found in **bars, barracks, restaurants and lounges** ("B" on the map) [M]. The bar menu offers *Look for recruits*, *Inspect*, *Rename a party member*, *Drop a party member*, *Load a game* and *Transfer items* [LP]. You browse applications, read each person's background, inspect their attributes and skills, and give them a name. You cannot change their starting numbers, but you can keep browsing [CA][LP].
- Few people will join at first. Better recruits appear as your reputation grows [M].
- **Tom can be dismissed** once at least one other character is in the party [CA].
- Quest progress, speeder reservations and War Game Room access belong to the **party**, not to individuals, so they survive even if every original member is gone [CA].
- **Dead is dead.** A dead character stays in the party (you can still take their items) until you drop them off at a police station, bar, barracks, lounge or restaurant. There is no resurrection [M][CA].

**What each background tends to bring** (observed by the Let's Play author; treat as tendencies, not rules [LP]):

| Background | Typical strengths | Typical weaknesses |
|---|---|---|
| Army | Good health (physical attributes) | Weak elsewhere |
| Marines | Balance of Army and Police; Automatic Weapons, Melee, Rifle [CA] | — |
| Police | Better skills: Handgun, Rifle, Melee, Cudgel, Battle Armor [M][CA] | — |
| Mining | A chance of Mining skill | Poorly paid, weak fighters |
| Merchant | Administration (better prices), some money | Useless in combat |
| Scientist | Programming | — |
| Medical | Medical | — |
| Underground | Street, handguns (author unsure) | — |

### 2.3 Recommended party

- **Size.** The manual warns that a large party is more noticeable and attracts more, and nastier, foes, but lets you field specialists [M]. Players disagree. The CRPG Addict settled on **four** (he believed enemy numbers scale with party size, and experience is split less). Two commenters on his blog recommend a full **six**. Either works. Six is easier to keep alive in the final fight; four trains faster.
- **Must-have roles:**
  1. **Medic.** High **Medical** (capped by **Education**) unlocks the better med kits, which heal the whole party after every fight. This single character replaces most hospital visits [M][CA][LP].
  2. **Programmer.** **Programming** is the plot key: hacking terminals yields the classified Proscenium files, War Game Room access, free speeder reservations and the removal of police warrants [CA].
  3. **Two or three shooters** with high **Agility**, trained in **Rifle** and/or **Automatic Weapons** [M][LP].
  4. Optional: someone with **Administration** or **Charisma**/**Street**, to talk past fights and (Administration) get better prices [M][LP][CA].
- A commenter's short list of skills that matter: Automatic Weapons, Medical, Throwing, Programming, plus maxed Might, Agility and Stamina [CA comments]. That matches the advice above.

### 2.4 The first hour

1. Recruit at least one fighter. Look for someone who already has a weapon skill: characters without one earned no weapon experience in the CRPG Addict's game [CA].
2. Read the police bounty board ("P") and the terminal mail. The first jobs are a stolen university **specimen** (a 20,000 bounty that is never actually paid), an escaped convict worth 2,000, and gun-shop owner **Cybil Graves** (see [§5.1](#51-primus-opening-jobs)).
3. Build credits and experience by fighting the weak street groups (citizens, beggars, muggers, thugs) and selling their gear at a repair shop ("R") [LP][CA].
4. Buy **vac suits** at an armory ("A") before anyone steps onto the surface [M].
5. **Save before leaving a city.** A commenter warns you can get stuck in the wilds [CA comments].

---

## 3. Controls

All commands are single key presses. On most menus you can also type the option's number [RC].

### 3.1 Menus

| Action | Keys (IBM) |
|---|---|
| Move menu highlight up / down | Up / Down arrow, keypad **8** / **2**, or **I** / **M** |
| Choose highlighted item | **Space** or **Enter** |
| Choose by number | Type the number shown |
| Yes / No prompt | **Y** / **N**, or highlight with Left/Right (keypad **4**/**6**, or **J**/**K**) then Space/Enter |
| Open the General Options menu | **Space** or **Enter** when not in combat and no other window is open |
| Continue past a text screen | Any key |

The bar starts on one menu item. That is **not** a hint or a default choice [RC].

### 3.2 Movement

| Key | In cities and on the surface | In caves and tunnels (overhead view) |
|---|---|---|
| **I** / Up / keypad 8 | Move ahead | Turn/move north |
| **J** / Left / keypad 4 | Turn left | Turn/move west |
| **K** / Right / keypad 6 | Turn right | Turn/move east |
| **M** / Down / keypad 2 | — | Turn/move south |

Source: the IBM Command Reference card [RC]. There is no diagonal movement [CA]. (The repo's older strategy guide lists W/A/S/Z, which is not on the IBM card.)

### 3.3 General Options menu

| Option | What it does [M] |
|---|---|
| Continue Adventuring | Close the menu |
| Inspect a Character | Attributes, skills, credits and items. Type another character's number to switch |
| Use an Item | Use something from inventory (weapons only in combat) |
| Preferences | Sound on/off, **Combat Order** (also the marching order in mines and caves), **Combat Speed** 0 (fast) to 9 (slow), **Save Maps** (Always / Never / Prompt Me), **Auto Save Game**, **List Group Items** (party-held objects and information, e.g. a mine code) |
| View Map | Full-size auto-map with an arrow for your position and heading; scroll with the keyboard |
| Examine This Area | Search the square close up for things you would otherwise miss |
| Transfer Items | Move items between characters, or **Drop** them (gone for good). Also **Pool Credits**, **Distribute Credits**, and direct credit transfer [RC] |
| Save Game / Load Game | Five numbered slots plus the auto-save |

### 3.4 Tactical combat orders

| Order | Effect [M] |
|---|---|
| Move | Put the white box where the character should go. Agility sets the range. "Too Far. Try Anyway?" plots a multi-turn route. Moving onto a foe asks **This Spot** (just move there) or **This Opponent** (chase it into melee) |
| Computer Move | The AI runs this character for one turn |
| Use Item | Pick a weapon or other item. Agile characters can use several per turn. Armor is always "in use" |
| Orders | Review orders: **Orders OK**, **Delete Last Order**, **New Orders** |
| Next Character | Go on to the next party member |
| Repeat Orders | Repeat last turn's orders. A character told to chase a now-dead foe may do nothing |
| Begin Combat | Run the turn |
| Flee | Sometimes possible, sometimes not. Nearly impossible once in hand-to-hand |

If the computer is running a fight and you dislike its choices, press **Space**: you get control back next turn [M].

---

## 4. How the game works

### 4.1 Attributes

| Attribute | Shown | What it does [M] |
|---|---|---|
| **Might** | Always | Strength. Decides which (heavier) weapons the character can carry |
| **Agility** | Always | **The most important attribute.** Sets moves per combat turn and ranged accuracy |
| **Stamina** | Always | Punishment soaked before performance drops. When Stamina runs out, Might and Agility start falling |
| **Health** | Always | The **average of Might, Agility and Stamina**. A green bar means full potential. Zero means **permanent death** |
| Wisdom | On inspect | Perception and intuition. "May give an edge" |
| Education | On inspect | Ability to learn academic skills. **Caps how high skills such as Medical can go** |
| Charisma | On inspect | Looks and persuasion. Helps avoid confrontations |
| Sex | On inspect | No effect on play |
| Age | On inspect | Older recruits start with more experience but usually less Might and Stamina |

Attributes are shown as bars. This repo's save-file analysis found them stored on a 0–15 scale [RE]. Because Health is derived, training Might, Agility and Stamina is the only way to raise it.

### 4.2 Skills

The manual lists **16** skills [M] (Wikipedia's "over twenty" does not match the manual):

| Skill | Use [M] | Where to raise it |
|---|---|---|
| Administration | Persuade people, especially authorities. Also lowers shop prices (20% at Tom's starting rank) [LP] | University [LP] |
| Arc Gun | Weapons that spray chemicals or chemical fire in arcs | **War Game Room** [CA] |
| Automatic Weapon | Uzis, model 10 rifles, pulse lasers | **War Game Room** [CA] |
| Battle Armor | Wearing servo-assisted battle armor | **War Game Room** [CA] |
| Blade | Switchblades to short swords and energy blades | Combat Training Center; Personal Development Center [LP] |
| Cudgel | Bats, lead pipes, rubber hoses | Combat Training Center |
| Gambling | Knowledge of the games' rules and odds | **Only through use** [M] |
| Golum | Elite police armor. Each suit is molded to one user | Parallax Combat Training Center after "Gecko sent me" [LP]; see [§5.4](#54-parallax) |
| Handgun | Better skill lets you buy and use stronger handguns | Combat Training Center |
| Medical | Buy and use advanced healing items | **Hospital** [M] |
| Melee | Fists | Combat Training Center; Personal Development Center [LP] |
| Mining | Spot unsafe passages in mines, help with cave-ins. Needed to work a mining laser [LP] | University, 50 credits [CA][LP] |
| Programming | Hack deeper into the computer system | **Computer Center** [M]; University [LP] |
| Rifle | Better skill unlocks stronger rifles | Combat Training Center |
| Street | Talk thugs out of a fight | — |
| Throwing | Thrown weapons and launchers: knives, grenades, bows, grenade launchers | Not on the Combat Training Center price list [LP]. The War Game Room's "Rocket launchers" simulation is the likeliest place (unconfirmed) |

"—" means no source names the training location.

### 4.3 Experience and training

- There are **no character levels**. Fighting and completing jobs fill a hidden experience counter. When it is full, inspecting the character shows "**<name> is eager to learn**", and you may pay to train **one** skill or attribute [M][LP][CA].
- Training costs **credits as well as experience**. Prices appear in the menu of each training establishment, and the purchasing character pays [LP].
- Experience is **individual**. A character only learns from what they actually do, so a non-shooter gains no weapon experience [CA]. One player trick: let a weaponless recruit punch an enemy the others have already beaten down to its last few hit points [CA comments].
- Where training happens, with the prices the Let's Play screenshots show [LP] (shown to whichever character was shopping; whether Administration also discounts training is unconfirmed):

| Building | Trains | Price per course (credits) |
|---|---|---|
| Personal Development Center (D) ("Health Conscious Persons") | Aerobics → Stamina, Personals → Charisma, Weight training → Might, Gymnastics → Agility, Martial arts → Melee, Blade combat → Blade | 150, 100, 250, 300, 150, 200 |
| University (U) | *Increase your wisdom*; *Continue your education* (Education); *Study a specific area*: Administration, Mining, Programming. Some courses need prerequisites [M] | 150; 250; 100, 50, 250 |
| Hospital (H) | Medical. Also heals wounds and sells medical supplies to trained characters [M] | 400 |
| Combat Training Center (T) | Blades, Cudgels, Handguns, Unarmed/melee, Rifles. In Parallax, saying "Gecko sent me" adds **Golum** training | 100, 75, 150, 50, 200; Golum 1,000 |
| Computer Control Center (C) | Programming; also the sysop's back office | 250 |
| War Game Room (W) | Simulations for **Battle armor, Automatic weapons, Arc fire weapons, Rocket launchers**. Needs **Controller Agent** clearance [M], which both playthroughs got by hacking [CA][LP] | No price is shown [LP] |

- Training at the Combat Training Center and War Game Room is presented as a "scenario". A sign warns that some scenarios may be fatal. The War Game Room's simulated fights end "Successful simulation completed" or "No advancement achieved" [LP].
- Refusal messages tell you why: "That skill is the best it can be" (maxed), "One body can only do so much, none of your abilities may be increased" (attribute ceiling), and "Your natural abilities do not allow advancement in this skill. Try increasing your abilities" (a skill capped by an attribute, e.g. Medical by Education) [LP].

- **Caps arrive quickly.** Attributes have a hard ceiling, and Education caps academic skills. The Let's Play author estimated a character can max out about half the skills [LP]. The CRPG Addict hit the ceiling early: experience from the last third of the game had nothing left to buy [CA].

### 4.4 Combat

- When foes appear you are asked whether you want **tactical combat**. Some groups can be walked away from; others force a fight [M]. Passive groups such as citizens only fight if you choose to attack [LP].
- **"No"** to tactical lets the computer play the fight with your best weapons. You then choose whether to watch it [M].
- **Reports conflict on auto-combat.** The Let's Play author always fought tactically because the quick resolution "usually" killed his party. The CRPG Addict found the computer won about 95% of fights and lost fewer characters than he did. Use auto-combat for routine fights and take control of dangerous ones [LP][CA].
- Both sides act **simultaneously** [M]. Agility sets how far a character moves and how many attacks it gets [M].
- **Most weapons need no ammunition** [LP][CA].
- Hit messages as interpreted by the Let's Play author [LP]: nothing shown = clean miss; **Grazed** = armor took it; **Injured** = solid hit, target still has Stamina; **Impaired** = solid hit with no Stamina left; **Killed**.
- **Area weapons hurt your own side.** Thrown explosives landing within roughly 10 feet of your party cause friendly casualties. The CRPG Addict's first attempt at the final battle, throwing all his dynamite at close range, killed his whole party [CA].
- A **party wipe** means Game Over: you restart in the bar with no members and no money [LP][CA]. Reload.
- **Combat Order** in Preferences also sets the marching order in mines and caves. Changing it lets the party squeeze past rocks and broken walls that otherwise block the way [M][CA].

### 4.5 Healing

- Hospitals heal between fights for a fee [M][CA].
- A character with enough Medical can buy **med kits A, B and C** [RE item list][M]. With a good kit, the medic **heals the whole party automatically after each combat**. Several players report kit C restores everyone fully and does not seem to run out [CA][LP]. This makes the steam and lava traps in the caves little more than a nuisance [CA].
- Lesser healing items in the game's item table: Bandage, Injection, Compress, Heal salve, Melder, Mind mend [RE].

### 4.6 Money

Credits come from jobs, bounties, gambling and selling loot [M].

| Source | Notes |
|---|---|
| Bounties (police stations) | Fixed rewards; see [§7.8](#78-jobs-and-bounties) |
| Jobs | Cybil (5,000, plus a further 7,000 when she turns outlaw), Herb (money plus battle armor), Natasha's courier job (5,000 promised) [CA][LP] |
| Selling loot | Repair shops pawn anything, "no questions asked". Munitions shops buy weapons. Items you can't sell (e.g. Golum armor) are hidden from the list [M][LP] |
| Gambling | Slots and Keno, 20-credit bet limit (see below) |

- **Shops show only what the selected character can use.** Higher Handgun/Rifle/Automatic skill unlocks better guns, and higher Medical unlocks better medical items [CA][LP].
- **Administration lowers prices**, so the same item costs different characters different amounts. With his starting Administration, Tom paid 640 for a flak jacket that cost his companions 800: a 20% discount [LP]. Send your Administration specialist to buy.
- **Prices seen in the playthroughs** [LP][CA]:

| Shop | Item | Price (credits) |
|---|---|---|
| Armory | Flak jacket / Vac suit / Reflect | 800 / 1,000 / 3,000 (Tom with Administration: 640 / 800 / 2,400) |
| Armory | Mesh armor / Hydro armor / Battle armor | 4,000 / 5,000 / 7,000 |
| Armory (selling) | Battle armor / Vac suit | 3,625 / 517 offered |
| Munitions | .22 pistol / 9mm pistol / .357 revolver | 71 / 96 / 138 (Tom's discounted prices) |
| Munitions | Target / Sport / Sniper rifle | 400 / 600 / 700 |
| Munitions | Carbine / Magnum rifle / Laser carbine / Blaster | 1,000 / 1,500 / 2,000 / 2,500 |
| Speeder station | Group pass for one trip | 5,000 [CA][LP] |
| Repair shop | Bribing the clerk for gossip | 100, then 150, then 300 as you keep asking |
| Terminal | Login | about 30 [LP] |

  Which items a shop lists depends on the selected character's skills: the Blaster only appeared for the character with the higher Rifle skill [LP]. Leaving Primus through the classifieds also costs at least 5,000 [CA].

### 4.7 Gambling

Casinos ("G") offer **Laser Slots** and **Cosmic Keno**, with a **strict 20-credit limit** on every bet [M][CA]:

- **Slots:** bet 1–20 credits and pull. The winning combinations are printed on the machine [M].
- **Keno:** bet, then mark **1 to 7** numbers on a board numbered 00–79. The computer draws **20**. You win if **at least half** of your numbers are drawn, and more matches pay more [M]. With the maximum 20-credit bet on seven numbers the board's payoff table reads: 4 hits **100**, 5 hits **1,000**, 6 hits **8,000**, 7 hits **140,000** [LP].
- **Gambling skill** rises only by playing [M].
- The random-number seed is stored in the save file [LP][CA comments]. That is the basis of the Keno exploit in [§9.2](#92-gameplay-exploits-and-bugs).

### 4.8 Computers and hacking

- Terminals ("?") are everywhere and act as bank, bulletin board and mail system. Once you are given a computer code, do not forget it [M]. Each login charges a character [LP].
- The terminal main menu offers *Auto map legend*, *Facts on Titan*, *Classifieds*, *System*, *Mail* and *Logoff* [LP]. The mail is where jobs are advertised (Cybil's "Job Op") and where the sysops' quarrel over the interface card can be read [LP].
- Hacking ("breaking into the computer core") is officially a crime [M]. Choosing *System* says "Restricted! Who will hack?" and you pick the character with the most **Programming**. A failed attempt warns that the computer is trying to discover your identity [LP]. A successful one ("You've breached the system!") opens this menu [LP]:

| Entry | What it gives you [LP][CA] |
|---|---|
| Mine closure | Classified orders for Controller agents: the mines were sealed to keep "some unknown force" from getting out. You copy the agents' entry code, which becomes the **Mine shaft code** |
| War Games Roster | Enrols your party, giving **War games clearance** for the War Game Room |
| Golum.C++ | Information on reprogramming Golum armor [CA] |
| Police Records | Wipes your record, fines and warrants, back-up copies included. Works on your own party, not on NPCs [CA] |
| Urgent.Msg | Transmissions from Proscenium: a mine shaft broke into ancient, artificial tunnels |
| Speeder Reservations | Files a prepaid group reservation for one to six passengers. The speeder station then offers *Use your pass card*, so trips cost nothing |
| Sentient Life | A dissection report on a sentient Titanian (a small reddish-brown sack like a partly filled balloon) and the Corporation's order to exterminate the species |
| Tuner | Not recorded by either source |

- What your party has collected this way appears under Preferences → *List Group Items*, e.g. "Finder, Remote terminal, Mine shaft code, War games clearance" [LP].

### 4.9 Travel

- The four cities, in order of founding: **Primus** (first; a note scribbled in the manual adds "secure from critters but not from human predators"), **Progeny** (most populous, biggest police force, "the safest on Titan"), **Parallax** (newest of the finished cities, the frontier; the manual's scribbles add that Nomads buy illegal food and arms there), **Proscenium** (planned to be the largest; still an outpost; mines "apparently more dangerous" because of lava and steam) [M].
- **Speeders** ("S") connect the finished cities. There is no speeder line to Proscenium [M].
- The **surface** ("X" exits) needs **vac suits** [M]. It is home to the native predators and the **Nomads**, escaped convicts and ex-miners in modified vac suits [M]. The Let's Play author recalls the surface map wrapping around at its edges [LP].
- **Mines** ("M" elevators) sit under each city. When the game opens they are all closed: the elevator sign reads "Mine closed due to corrosive gas leaks" and "Without the entry code you'll never get past the security lock" [LP]. The code comes from hacking *Mine closure* (above). It then appears under *List Group Items* [M][LP].

---

## 5. Walkthrough

> **Full spoilers from here on.** No complete published text walkthrough of the DOS version was found. This section reconstructs the quest chain from two complete playthroughs ([CA], and the in-game screenshots of [LP]), their reader comments, and the dossier [PH]. Quoted game text comes from those screenshots. Exact map positions are not given because no source records them. Use the manual's maps ([§6](#6-maps)) and the in-game auto-map.

### Overview of the chain

The quest chain, in the order the sources describe it:

| Step | Where | You get | Needed for |
|---|---|---|---|
| 1. Cybil's job | Primus Munitions → surface Nomads → a landslide | The **finder**; Cybil's box; a cave entrance | Step 4 |
| 2. Interface card | Progeny sysop (Waldo Taylor) → Primus sysop → back to Progeny | The **Remote terminal** | The lift at Proscenium |
| 3. Burned man | A hospital (Parallax in the Let's Play) | The name **Clinton Cain** | Step 4 |
| 4. Clinton Cain | Progeny University | The finder set "for the vents" | Step 5 |
| 5. Volcanic vent | Surface outside Parallax | A rope down into the Titanian tunnels | Step 6 |
| 6. Titanian tunnels | Underground | Visions, weapons, the vent descent, the control panel | Step 7 |
| 7. Proscenium and the lift | End | The final battle | Victory |

Optional money and gear: the specimen trail (no reward, but good loot), Phelos Fletcher, Herb's break-ins, Natasha's courier job, Cybil's bounty, Golum armor, and the hacking that opens the mines, the War Game Room and free speeders.

The CRPG Addict believed only two jobs were strictly required: the **interface card** and **visiting Cain** [CA]. Cain needs the finder you get through **Cybil's** job, so do that one as well.

### 5.1 Primus: opening jobs

**Wrak's office (O).** Accept the Proscenium job. The reward is not paid in advance [CA][LP]. Later visits to a Controller's office offer *"I want to speak to the controller"* (answer: no appointments until further notice) or *Force your way into the office* [LP]; see [§5.8](#58-the-sealed-envelope-secret-dossier).

**The stolen specimen (police bounty, 20,000).** No reward is paid, but the trail gives good fights and loot [LP][CA]:

1. At the **University** you find police lines, wreckage from a firefight, and small smeared footprints of **pink dust** [LP].
2. The **Primus mine elevator** room is choked with the same pink dust, and "pink footsteps lead off to the north" [LP].
3. Near the **Primus Combat Training Center**, a group of agents bursts out shooting; one carries the specimen bottle. The CRPG Addict called them corrupt police. It is a hard fight: each playthrough lost a party member [LP][CA].
4. Afterwards the bottle is broken. When you try to scoop up the remains, the specimen melts into your hand and gives you a vision of incompetent scientists vivisecting you, led by Primus's **Surgeon General**. You come round to find "hopes of a reward have vanished with the specimen" [LP][CA].
5. The agents' loot included a **Mining laser** in the Let's Play, which Cybil's job needs (below) [LP].

**Cybil Graves (Primus Munitions)** [LP][CA]:

- Her terminal mail ("Job Op") offers 1,000 credits up front and 4,000 on completion; inquire at the Munitions Store in Primus [LP].
- Her story: a former associate stole her property and fled on foot toward Progeny. Nomads under a leader named **Boz** killed him and took the package, and will trade it for a **microdisk**. She gives you the disk and the 1,000 [LP].
- Go out onto the surface (vac suits!). A band of Nomads approaches and hands you **a small box with a blinking light**, the **finder**, then fades away "with stiff motions" [LP]. Its screen sits beside the mini-map from then on.
- The finder leads to a **landslide**. You need a **Mining laser** and someone who can operate it (the Let's Play trained everyone in Mining at the University for 50 credits) [LP]. QuestBusters gets the laser from the **Progeny mine** instead: take the mine shaft code from a Progeny terminal, enter the mine, and head for its west wall. On the manual's Progeny mine map (p. 35), go west past two north passages, take the third passage north, then work west, zig-zagging, to the west wall, then a little south and west. Cutting through is done by *Examine*-ing the area with the laser, and QuestBusters adds that Mining experience is also needed to find the vents into the caves [QB].
- Cutting through reveals a dead Nomad clutching Cybil's **metal box**, and a **natural cavern** behind it [LP]. The cavern holds tough monsters and the first Titanian visions (see [§5.6](#56-the-cavern-behind-the-landslide)).
- Return the box for the remaining **4,000** [CA]. **Keep the finder.**

### 5.2 Progeny

Reach Progeny by speeder: 5,000 for a group pass, or free with a hacked reservation (*Use your pass card*) [CA][LP].

**Phelos Fletcher (police bounty, 2,000).** He is hiding in the **Progeny mine elevator** building; dust settling by the dressing-room door gives him away. He drops on you from atop the dressing-room lockers swinging an **energy blade**, but he is weak from exhaustion, and you overpower and capture him for the reward [LP]. This is the "wanted criminal hiding in the mines" the CRPG Addict mentions [CA]. You don't need the mine code for this.

**Warring sysops: the interface card (required)** [CA][LP]:

1. Mail shows **Waldo Taylor**, the Progeny sysop, pleading with the Primus senior systems programmer for an **interface card** he designed. The reply: Waldo will get it "the day Sol freezes over" [LP].
2. In the back office of the **Progeny Computer Control Center**, Waldo says he has built a **remote terminal** that can crack any computer system, but it needs that card. Agree to fetch it [LP].
3. In the back office of the **Primus Computer Control Center** you get three choices: *Try to buy the interface card plans*, *Take the board forcefully*, or *Talk him into giving it to you* (needs Administration or Charisma) [LP][CA].
4. Taking it by force puts a **bounty on your party**, which a hacker can wipe with *Police Records* [CA][LP].
5. Give the card to Waldo. He hands over the prototype **Remote terminal**. **Keep it:** at the very end it operates the lift out of Proscenium [CA][LP].

Both playthroughs agree on the cities: the card comes from **Primus** and the terminal from **Progeny**.

**Herb's armor shop** [LP][CA]: "Herb's the name, protection's the game." Thieves keep robbing his shop and he can't tell how they get in. A bolt fell out of a ventilation shaft, and the shaft leads to a grate with loud music behind it. The thieves are **Nomads** who took only **Hydro Armor**, and you must fight them. Reward: money plus **battle armor** [CA]. Battle armor sells back to an armory for 3,625 apiece [LP].

**Repair-shop gossip** [LP]: clerks talk if you pay them, 100 credits and then more each time you ask. Tips include "there is more than gambling in Parallax, ask for **Derahand**", "the terminals are the key to many things", and "go to the **Parallax** training center and tell them **Gecko** sent you". Neither playthrough followed up Derahand, but QuestBusters' solution does: **Derahand is in the Parallax casino, just east of the exit to the surface, and sells Golum armor for 10,000 credits** [QB].

**"Gecko sent me" only works in Parallax.** In Progeny's Combat Training Center the attendant just says "YEAH? SO!" [LP].

### 5.3 The alien trail: the burned man and Clinton Cain

1. While you wait in a **hospital** (the Let's Play was in Parallax's), orderlies wheel in a badly mutilated man. He whispers that you must stop "these fools". He has been to the Nomads' caverns, **Clinton Cain** told him where the entrance is, the Nomads have made peace with the creatures, and humans must do the same. Then he dies [LP][CA].
2. **Cain is at the University in Progeny.** He greets you as an old friend, as cover, and takes you into a jammed office. "Jerem has failed in his mission", so it is up to you [LP]. Several weeks ago, collecting specimens on the surface, he found a large creature dying of laser wounds that "reached out and touched my mind". Its race has no writing or tools, has evolved through mental powers, and now sees humans as a hostile force to be eliminated. The **overland route is full of hostile forces, so you must navigate the volcanic vents to reach Proscenium**. He **sets your finder for the vents** [LP][CA].

Hacking tells the same story from the company side: *Urgent.Msg* (a Proscenium shaft broke into ancient artificial tunnels) and *Sentient Life* (a sentient Titanian dissected; the Corporation orders extermination) [LP][CA].

### 5.4 Parallax

- **Cybil's second act** [LP][CA]. Cybil Graves is now **wanted** (bounty **3,000**): running guns to the Nomads and trying to release toxic gas into Parallax's air ducts. In a **Parallax armory**, a slim figure in dark brown opens fire with a laser. Show your numbers and it becomes a stalemate.
  - Cybil offers **4,000 credits** on the counter, more than the police bounty, if you let her walk out.
  - The game decides for you: "You decide to do both." You take the money and shoot her as she enters the elevator. The police take her to hospital in critical condition and pay the bounty.
  - Total from the scene: **7,000** [CA][LP].
- **Natasha's courier job** [LP]. At the Parallax **Personal Development Center**, Natasha asks if you're "here about the ad". She offers **5,000** to carry a briefcase to her brother **Rocky** at the training center, and handcuffs it to your wrist.
  - Rocky turns out to have left for **Primus**, with "an additional 2,000" waiting if you catch up. You are given a speeder pass.
  - The metal detector at the speeder station goes off and guards chase you aboard. Then the case starts **ticking**.
  - In Primus, Rocky unlocks the cuffs and remarks that he has no sister. Moments after you leave there is a huge explosion at the **Primus Combat Training Center**, which afterwards reads "Shop closed for repairs".
  - The Let's Play doesn't show whether you are paid. **Finish your Primus weapon training first.**
- **Golum armor** [LP][CA comments][QB]. The best armor. No shop stocks it, but there are two ways to get it: buy it from **Derahand** in the Parallax casino (just east of the exit to the surface) for **10,000** credits [QB], or take it from the **highest-ranked police officers in Parallax**, among the toughest human enemies [CA comments]. QuestBusters also says you will soon have Golum armor "from battles with officers" [QB]. Wearing it needs the **Golum** skill: say "Gecko sent me" at the **Parallax Combat Training Center** and the attendant adds *Train in golum* for **1,000** credits [LP]. One commenter says Programming is also needed. Each suit is molded to one wearer, and hacking (*Golum.C++*) reveals how to reprogram one [M][CA]. Owning it without authorization is a felony [M]. The CRPG Addict won without it.
- **Parallax mine.** The Let's Play found **med kits** among the loot [LP].
- Parallax is where Nomads buy illegal food and arms [M], and the hospital where the Let's Play met the burned man [LP].

### 5.5 The mines

- Each city has a mine under it (elevator "M" in the city, "E" on the mine map). The doors are sealed with "Mine closed due to corrosive gas leaks" and a security lock. The beams and shafts "could be removed from this side. It's almost as if they were there to keep something from getting out" [LP].
- The entry code comes from hacking **Mine closure** at a terminal. It then appears as "Mine shaft code" under *List Group Items* [LP][M].
- Inside you find loose equipment. The Let's Play's messages included "found a box containing tools" and medkits [LP]. The *Power Hits* manual's mine maps mark **boxes of dynamite**, **tools**, **lasers**, **bandages**, spare **vac suits**, "useless items" and cave-ins [PH].
- **Cave-ins:** when one character is caught, another may pull them out ("found a cave in! spookydonut saved TheMostFrench") [LP]. Mining skill is what helps here [M].
- **Dynamite** is an unbuyable throwing weapon that needs no skill and is stronger than hand grenades [CA comments]. It can wipe out your own party at close range [CA]. The CRPG Addict never found a required use for it; the tunnel-sealing at the end happens on its own [CA].

### 5.6 The cavern behind the landslide

The landslide on Cybil's job opens into a **natural cavern**: the "Nomads' caverns" the burned man speaks of, and most likely the cave system near Primus whose spelunker's maps are in the dossier [LP][PH]. The Let's Play found it worse to move around in than the mines [LP]. Exploring it is optional but rewarding.

**What to expect** [LP][CA]:

- Hazards: **volcanic vents**, **lava**, **steam vents** and **acid/corrosive vents** that hurt whoever steps in, again and again. A medic with good kits makes them a nuisance rather than a threat [CA][LP].
- Monsters: Grimers, Dedrans, mud leeches, mutants, scorpion-like creatures, **Titanians** (they do attack), and a **Magmon** that shouts "HALT!!" as you try to leave [LP]. See [§7.7](#77-bestiary).
- **Balloons.** Here and there a character "found a strange object that resembles a small, reddish brown, partially inflated, rubber balloon". These are the remains of the creatures the dossier calls "jelly balloons" [LP][PH].
  - Picking one up gives a vision: a creature separating the object from its body; tunnels carved telekinetically by many creatures; a large door with an intricate panel that a creature "unlocks" with thoughts [LP].
  - Others say "**You gain a mental ability**" and put a weapon in your hands. The Let's Play got **Reaver rifles** and a **Buzz gun**; the CRPG Addict lists a **Render**, a **Synapse Beam**, a **Mind Melt** and a **Reaver Rifle** [LP][CA].
- **Exits:** "found a volcanic vent leading up. Do you wish to follow it?" takes you back to the surface [LP].
- **Blocked passages:** when the party can't get past an obstacle the game asks "**Change order?**" Say yes and rearrange the marching order (also under Preferences → *Combat order*) [LP][CA][M].

### 5.7 Down the volcanic vent to Proscenium

1. With the finder set by Cain, leave **Parallax** by an exit to the surface and follow the finder. You reach "a natural volcanic vent [that] leads into the crust of the moon. Do you wish to rappel into its depths?" [LP]
2. The tunnels below are long and full of steam vents, acid vents, mutants, hunters, Titanians, hists and thrashers. There are more balloons with visions and weapons (two more Reaver rifles and a Buzz gun in the Let's Play). The party will be asked to change order to pass obstacles [LP].
3. **The vent puzzle** (the usual sticking point). The way down is a vent ringed by **four corrosive gas vents**. One step into a corrosive vent "would reduce some of you to a lump of jelly", and you can't move diagonally [LP][CA].
   - The CRPG Addict got through by letting the vents bump his party around until someone landed on the centre vent, at which point the game asked whether to go down [CA].
   - Commenters suggest examining the ground (*Examine This Area*) and using the finder's warmer/colder readings [CA comments], or rearranging the formation to slip through [CA comments].
   - The Let's Play tried a ring formation round the vents before getting past [LP].
   - Save before you try.
4. Below, the Titanians' **control panel** is operated **automatically**. It shuts down the **ancient machine** in a laboratory that had been breeding the "monsters and mutants" [CA].
5. **Proscenium** appears only in a text scene, seen from above [CA][LP]: the smoking remains of "outpost 4B" and the smoldering hole that was the city; the colonists' bodies heaped before a 20-foot armored **arachnid** curled round an egg sac; the city's **mining lift**, with a trench passing within a few feet of it. You never walk Proscenium's streets, although the manual prints a city map of it [M].
6. The **lift is worked by the Remote terminal** from the interface-card job [CA]. Don't arrive without it.
7. At the top the spider and its brood are gone [CA][LP]. The **final battle** is against **four self-healing "abominations"** (slimes) with strong melee attacks [CA]. The Let's Play's final-battle screenshots are the CRPG Addict's own (his party's names appear in them), so for this scene the two are not independent.

**QuestBusters' route through the underground** [QB]. *Quest for Clues IV* prints maps of every underground stage and a short route. The maps are copyrighted and are not reproduced here; this is what they show, in words:

| Stage | Enter at | Leave by | Marked on the map |
|---|---|---|---|
| Cavern 1 | A vent up (V) on the west side, after following Cain's finder from the Parallax surface | The vent down (X) in the far north-east, beside a door cell, steam and lava | Reaver rifle (north), Render (east), Mind Melt (south) |
| Cavern 2 | The vent up in the south-west | The vent down on the east side | Buzz gun (north-east) |
| Cavern 3 | The vent up in the south | The **elevator (E)** in the north-east, which needs the **Remote terminal**. It takes you up into the **Proscenium mines** | Mind Melt, a biolab cell |
| Proscenium mines | The elevator | Using the manual's Proscenium mine map (p. 37), the vent in the **north-east corner** | — |
| Tunnel 1 | The vent up in the south | The vent down in the north-east, between two **biolab cells** | Mind Melt, Buzz guns |
| Tunnel 2 | The vent up near the middle | — | The **final battle (Z)** at the north end; a Buzz gun and a Reaver rifle on the west side |

Two cautions. First, this order puts the Remote-terminal lift **before** the last two tunnels and the final battle, while the sequence above (pieced together from the play-throughs) puts the lift after the control panel; neither could be checked in the game, so trust the map in front of you. Second, QuestBusters' maps do not mark the ring of corrosive gas vents described in step 3, so they do not by themselves solve that square.

**Winning the final battle:**

- Use **conventional firepower** and steady healing. A *Mind mend* healed in the middle of the fight [CA screenshots]. Do **not** throw dynamite or grenades at close range [CA].
- QuestBusters' recipe: **flamethrowers to slow the blobs**, then finish them with chem guns, arc weapons, Mind Melt and Mind Blast [QB].
- **Focus fire** on one slime at a time so your damage outpaces its healing.
- Keep the medic stocked and out of melee. The fight was called "more annoying than hard" [LP].
- **Apple II only:** one player reports that simply retreating from the final battle still brought up the victory text [CA comments]. Not confirmed for DOS.

**The ending** (text only) [LP][CA]: you have destroyed the "grotesque masses" and stopped the Titanian machinery from making more. The machinery could probably be repaired, so you seal the tunnel behind you. You learn that Proscenium's Controllers knew the cause all along and stalled so they could escape. Your party plans to unite the remaining colonies, perhaps make terms with the Nomads, and one day make peace with the Titanians. The Nomad storyline is otherwise left hanging [CA].

### 5.8 The sealed envelope (Secret Dossier)

The game tells you when to open the envelope [M]. A Controller's office offers *Force your way into the office* alongside the polite request that always gets "no appointments until further notice" [LP]. Players report the envelope prompt comes after you **force your way in** [CA comments]. A note scrawled in the manual beside the Controller section reads "If you can ever get in to see the jerk!" [M]. The dossier contains [PH]:

1. **Telegrams to Wrak (28 May 2261):** Proscenium's last message ("safety barrier breached… monsters, never seen… comm-link invaded"); a police recon squad wiped out ("monsters and mutants pouring out of tunnels"); and orders to "deep bury" everything behind a cover story of a **satellite cable breakdown**.
2. **Minutes of the Joint Controllers' meeting (29 May):** miners found a smooth, artificial-looking **tunnel complex 6 km south-south-east of Proscenium's Alpha Adit** on 13 May. Inside was a huge (about 4 m) **vibrating creature** that gave everyone throbbing headaches. New predators began appearing the next day. A spelunker's map of a cave system near Primus was recovered, along with an autopsy of a "jelly balloon".
3. **Letter from Paramount Mining's president, Theodore Farnsworth (31 May):** the company's biologists put a **73% probability** on the dissected jelly balloon being sapient, and the natives are defending their homeland. His orders: ship the computer core to Geneva, destroy the evidence, shut the mines, and **offer a reward for the cause of the blackout to divert suspicion**, expecting that anyone who walks to Proscenium from Parallax "won't come back". The Controllers are to get off Titan within three days. Wrak is his nephew.
4. **The jelly-balloon dissection report**, speculating that the creature has a very large brain.
5. and 6. **Two cave maps "under Primus"**, with sketches of new creatures (see [§6](#6-maps), [§7.7](#77-bestiary)).

The CRPG Addict won without ever being told to open it; the ending repeats the key revelations [CA].

---

## 6. Maps

### 6.1 Maps you can rely on

**In-game auto-map.** *View Map* draws every area you have visited, with an arrow for your position and heading. The Auto-Map Legend can be called up at any computer terminal [RC][M]. City maps use these letters [RC][M]:

| Letter | Establishment | Letter | Establishment |
|---|---|---|---|
| A | Armory (vac suits, armor) | O | Controller's Office |
| B | Bar, Lounge, Restaurant, Barracks (recruit, drop off the dead) | P | Police Station (bounties) |
| C | Computer Center (Programming) | R | Repair Shop (pawn, gossip) |
| D | Personal Development Center (attributes) | S | Speeder Transport Center |
| G | Gambling Casino | T | Combat Training Center |
| H | Hospital (healing, Medical) | U | University |
| M | Mine Elevator | W | War Game Room |
| X | Exit to Surface | ? | Computer Terminal |
| ! | Munition Store (buy and sell weapons) | | |

Saving the map is a separate choice (Preferences → *Save Maps*: Always, Never or Prompt Me) [M]. Set it to **Always**. The Let's Play author found city maps are kept per installation rather than per saved game [LP].

**Printed maps:**

- **The Infocom manual's maps** [M] (Infocom *Player's Guide*, scanned at mocagh.org; see [§10](#10-sources)): city maps of **Primus** (p. 29), **Progeny**, **Parallax** and **Proscenium** (p. 32), and maps of the **Primus** (p. 34), **Progeny** (p. 35), **Parallax** and **Proscenium** mines. In the Infocom edition the mine maps mark only the elevator shafts.
- **The *Sci-Fi Power Hits* manual** [PH] (pp. 142–150) reprints the same maps. Its mine maps are annotated with loot and hazards: **E** elevator, **X** cave-in, **D** box of dynamite, **U** useless items, **T** tools, **L** laser, **B** bandages, **V** vac suit. They also carry many "C" marks the legend doesn't explain. Its dossier pages (pp. 159–160) hold the **two cave maps under Primus**: the first marks an "Up" and a "Down" exit, the second an "Up".

- **QuestBusters' *Quest for Clues IV*** [QB] (pp. 159–160) maps the underground route to the final battle: three caverns and two tunnels, with vents up and down, lava, steam, door and biolab cells, the Remote-terminal elevator and the item drops. [§5.7](#57-down-the-volcanic-vent-to-proscenium) describes them in words.

These scans are copyrighted and are not reproduced here.

### 6.2 Maps not used

The repo has ten generated SVGs under `docs/maps/MinesOfTitan/` ("Landing Site", "Abandoned Station", "Ice Caverns", "Alien City", "Observation Dome", "Shuttle Crash Site", "Alien Temple", "Control Center" and others). **They are deliberately not embedded.** They come from a hand-typed table in the trainer's cluebook code, with no source. Their places, items and puzzles (oxygen, crystals, a crashed shuttle, an escape launch) do not exist in *Mines of Titan*, and the grids are near-copies of one template. The cluebook text that goes with them is wrong in the same way.

### 6.3 Travel network (non-geographic)

| From | To | How |
|---|---|---|
| Primus ↔ Progeny ↔ Parallax | each other | Speeder (5,000 per trip, free after hacking reservations) [CA] |
| Any city | Surface | "X" exits. Vac suits required [M] |
| Any city | Its mine | "M" elevator. Mine code required [M] |
| Landslide (finder) | Natural cavern | Cut open with a Mining laser on Cybil's job [LP] |
| Surface outside Parallax | Titanian tunnels, then Proscenium | Rappel down the volcanic vent Cain sets the finder for, then down the vent ringed by gas vents [LP][CA] |
| Parallax | Proscenium | No speeder. The dossier says only on foot [PH] |

---

## 7. Reference

### 7.1 Item list from the game

Read from `TITAN.EXE`'s item-name table [RE]. Names appear exactly as the game abbreviates them. The table is grouped by type; the weapon groups below follow that order and the manual's class definitions [M]. The group boundaries are **inferred** (the in-game shop is authoritative), but one commenter independently confirms the Synapse beam is a handgun [CA comments].

| Class (skill) | Items |
|---|---|
| Unarmed (Melee) | Fists |
| Automatic (Auto) | Model 10, Uzi, Aslt rifle, Auto carb, Pulse lzr, Part beam, Buzz gun |
| Handguns (Handgun) | .22 pistol, 9mm pistol, .357 rvlvr, .45 calibr, .44 magnum, Mazer, Phazer, Synapse bm |
| Rifles (Rifle) | Target rfl, Sport rfl, Sniper rfl, Carbine, Magnum rfl, Lzr crbne, Blaster, Reaver rfl |
| Thrown/launched (Throwing) | Barb dart, Throw knif, Shuriken, Molotov, Hand gren, Shock sphr, Mind melt, Blow gun, Bow, Comp bow, Crossbow, Gren lnchr |
| Unclear | Acid jet, Flichet |
| Blades (Blade) | Pckt knife, Switch bld, Combat bld, Short swrd, Light bld, Energy bld, Render |
| Clubs (Cudgel) | Rubber hos, Bat, Night stik, Blackjack, Lead pipe, Pulse prod, Marrow bat |
| Arc guns (Arc Gun) | Arc gun, Freeze gun, Synapser, Chem gun, Flm throwr, Stun gun, Paralizer, Mind blast |
| Armor | Flak jackt, Vac suit, Reflect, Mesh armor, Hydro armr, Bttl armor (Battle Armor skill), Golum armr (Golum skill), Lt armor, Med armor, Hvy armor |
| Healing | Bandage, Injection, Compress, Heal salve, Melder, Med kit A, Med kit B, Med kit C, Mind mend |
| Misc | Wallet, Watch, Tools, Rifle sigt |

Notes:

- **Vac suit**: required on the surface [M].
- **Reaver rfl, Render, Synapse bm, Mind melt, Buzz gun**: appear when a balloon object gives a character "a mental ability" in the caves and tunnels [CA][LP]. The best weapon of each type cannot be bought; for example, some surface Nomads carry Synapse beams [CA comments].
- **Molotov**: illegal on Titan, but found in Parallax [M][LP].
- **Golum armr**: taken from elite police [CA comments].
- **Mining lzr, Dynamite**: listed among the "natural attacks" [RE]. Both turn up as loot in the mines [PH][LP].
- Each character can carry up to **nine kinds** of items. Identical items stack: ten grenades count as one kind [M].
- Items marked "Armor?" were left alone by the CRPG Addict; what they are is unconfirmed [CA].

### 7.2 Legal status of weapons (in-world rules from the Visitor's Guide)

| Class | Status [M] |
|---|---|
| Blades | Legal (knives, short swords, energy blades). Switchblades frowned on |
| Cudgels | Legal. "Quite effective against dust worms". Rubber hoses discouraged |
| Handguns | All legal |
| Missile weapons | Bows and blowguns tolerated. Grenade launchers are police and military only |
| Rifles | Legal. More powerful rifles may require proof of marksmanship |
| Arc guns | Special training and a permit required |
| Automatic weapons | Special training and a permit required |
| Thrown | Throwing knives and grenades. Molotov cocktails are illegal |
| Golum armor | Elite police only. Possession without authorization is a felony |

Ordinary Earth explosives don't work in Titan's oxygen-free air, which is why all Titanian firearms use special oxidizer rounds [M].

### 7.3 Armor and protection

From the item table [RE] and the manual [M]: Flak jacket, Vac suit, Reflect, Mesh armor, Hydro armor, Battle armor, Golum armor, Light/Medium/Heavy armor. **Battle armor** needs the Battle Armor skill (War Game Room). It is also the reward for both Progeny jobs [CA]. **Hydro armor** is what the Nomad thieves stole from Herb's shop [LP]. **Golum armor** needs Golum training and is taken from elite police [CA comments]. One commenter claims training a single character in Battle Armor let every armor type be used. That is unconfirmed [CA comments].

### 7.4 Establishments and what they are for

| Building | Use |
|---|---|
| Bar / lounge / restaurant / barracks (B) | Recruit; drop off the dead; Exit to DOS from the Load menu [RC] |
| Controller's Office (O) | The main quest; agent status (War Game Room) [M] |
| Police Station (P) | Bounty board; drop off the dead; turn in criminals |
| Armory (A) | Vac suits, vests and body armor [M] |
| Munition Store (!) | Buy and sell weapons [M] |
| Repair Shop (R) | Pawn any item; gossip and clues [M][LP] |
| Hospital (H) | Healing; Medical training; advanced medical supplies [M] |
| Personal Development (D) | Attribute training (fee for visitors) [M] |
| University (U) | Courses (attributes and academic skills); Clinton Cain is at Progeny's [M][CA] |
| Combat Training (T) | Weapon training [M] |
| Computer Center (C) | Programming; sysop offices [M][LP] |
| War Game Room (W) | Advanced weapon training; agent status needed; copy-protection questions [M][CA] |
| Gambling Casino (G) | Slots and Keno [M] |
| Speeder Transport (S) | Travel between cities [M] |
| Terminal (?) | Bank, mail, bulletin board, hacking, auto-map legend [M][RC] |
| Mine Elevator (M) / Exit (X) | Down to the mine / out to the surface |

### 7.5 Attribute and skill quick card

See [§4.1](#41-attributes) and [§4.2](#42-skills). Training priorities: **Agility > Might = Stamina > Education** (for the medic) on the attribute side. **Rifle/Auto, Medical, Programming, Throwing** on the skill side [M][CA].

### 7.6 Manual weapon spec boxes (copy-protection answer key)

The copy-protection question refers to these boxes, which run along the bottom of the *Visitor's Guide* pages [CA][LP]. It is asked before weapon training at the Combat Training Center and in the War Game Room. The screen shows only the weapon's small **picture** (the same pixel drawing printed in the box) and asks for one value, e.g. "What is the barrel length of this weapon?" or "What is the weight of this weapon?". Type the value as printed, unit included: the Let's Play answered the flame thrower's barrel length with `386mm` [LP]. Values were checked against the page scans [M] (Infocom *Player's Guide* page numbers):

| Page | Weapon | Round | Barrel length | Overall length | Weight |
|---|---|---|---|---|---|
| 16 | Ingram MA10A1S | 9mm or .45 ACP | 5.75" | 10.5" | 6.25 lbs |
| 17 | S&W Model 645 Automatic | .45 caliber | 5" | 8.7" | 37.6 oz |
| 18 | 70P "Papoose" TGT Rifle | 22LR | 16.25" | 35.25" | 3.75 lbs |
| 19 | PARC 47-A Arc Gun | 400V electric field | 375 mm | 412 mm | 107 g |
| 20 | S&W Harrower Blaster | 2.1 mj and sonic pulse | 512 mm | 685 mm | 233 g |
| 21 | PTECH F-4 Flame Thrower | 65.4nz | 386 mm | 652 mm | 216 g |
| 22 | Peacekeeper .357 Magnum | .357 Magnum | 6" | 11.125" | 46 oz |
| 23 | Uzi Semi Automatic Pistol | 9mm or .45 acp | 115 mm | 240 mm | 1.73 kg |
| 24 | PTECH L-14 Laser Carbine | 1.25 megajoule pulse | 410 mm | 620 mm | 175 g |
| 25 | Beretta Model SB-92F | 9mm | 4.92" | 8.54" | 34 oz |
| 26 | S&W Model .44 Magnum | .44 Magnum | 10.625" | 16" | 53.2 (unit not printed) |
| 27 | HK 790 Master Pistol | .85 megajoule pulse | 6" | 7.3" | 28 oz |

### 7.7 Bestiary

**Surface predators** (Visitor's Guide [M]):

| Creature | Description / tactics |
|---|---|
| Crushers | Upright land-roving creatures, 1–2 m tall, olive skin and bristly hair |
| Dust Worms | 2–5 m burrowers with metal-hard skin, hunting just below the surface. **Crushing blows (cudgels) work best** |
| Sand Lions | The largest animals on Titan (1.5–2 m at the shoulder), grey scales, a mandible that can bite a creature in half |
| Scorads | 2 m "purple lobsters" that emit a painful electro-neurological wave over an area. Thought to be the most intelligent native animal |
| Thrashers | Jellyfish-like, with whip tentacles reaching 3 m. Hard shell, soft underside |
| Urchins | 1 m spiny creatures that **fire poisonous spines** accurately |

Native creatures home in on heat and water, so humans in vac suits are prime targets. The guide advises staying close to the city elevators [M].

**Cave and tunnel creatures** (dossier sketches [PH], playthroughs [LP][CA]): **Dedran** (an armored, tortoise-like creature; the Let's Play spells it "Dredan"), **Hist** (serpent), **Mud Leach** (sic; a huge slug), **Magman** ("surfacing in tunnel"; the Let's Play's "Magmon"), a rock-like "Titanian??", plus **Grimers**, mutants, scorpion-like creatures and thrashers [LP]. **Titanians** also attack in groups ("A Titanian and company attacks you!") [LP]. **Hunters** (helmeted, suited figures) appear on the surface and in the tunnels, carrying battle armor and magnum rifles; the Let's Play called them brutal [LP]. In Proscenium: a giant **spider-like creature** laying eggs, and the four self-healing **abominations** of the final battle [CA]. Natural attacks in the game's table include tentacle, mandible, fangs, pincers, spine, gas bomb, death dust, spittle, magma, synapser, shock, slime and mucus [RE].

**The Titanians.** The "**jelly balloons**" of the dossier are small reddish-brown sacks; the balloon-like objects you pick up in the caves are their remains, and they give visions or weapons [PH][LP]. But the Titanian creatures you meet underground ("A Titanian and company attacks you!") are hostile and must be fought [LP].

**Human enemies:** citizens, women and children, drunkards and beggars (passive unless attacked), muggers, thugs, hoodlums, hitmen (some carry particle beams), merchants (who, the Let's Play joked, "consort with burglars"), police officers, "agents", and **Nomads** on the surface ("more deadly than native Titanian life-forms") [M][LP][CA]. Encounters are announced as "<name> and friends is watching you" [LP].

### 7.8 Jobs and bounties

| Job | Giver / place | Reward | Notes |
|---|---|---|---|
| Find out why Proscenium went silent | Wrak, Primus | Enough to redeem your ship | Main quest [M] |
| Stolen specimen | Police, Primus | 20,000 listed, **never paid** | University → Primus mine elevator → agents at the Primus training center; the specimen is lost in the fight [LP][CA] |
| Phelos Fletcher | Police | 2,000, dead or alive | Hiding in the Progeny mine elevator building; captured alive [LP] |
| Microdisk for Boz's Nomads | Cybil Graves, Primus Munitions | 1,000 + 4,000 | Gives you the **finder** [LP][CA] |
| Interface card | Waldo Taylor, Progeny sysop (card held by the Primus sysop) | Remote terminal | Buy the plans, take it by force, or talk him round [CA][LP] |
| Armor-shop break-ins | Herb, Progeny | Money + battle armor | Nomads stole the Hydro Armor [LP][CA] |
| Briefcase for "Rocky" | Natasha, Parallax Personal Development Center | 5,000 + 2,000 promised; payment unconfirmed | A bomb that wrecks the Primus Combat Training Center [LP] |
| Cybil Graves | Police, Parallax | 3,000 + her 4,000 bribe | Scripted: you take both [LP][CA] |
| Visit Clinton Cain | Burned man (hospital) → Progeny University | Finder set "for the vents" | Required [CA][LP] |

---

## 8. Tips & strategy

**Party and training**

1. **Agility first.** It is both your number of actions and your accuracy [M].
2. **Make one medic early** and push Education so Medical can go high. A good med kit heals the whole party after every fight, which saves more money than anything else in the game [M][CA].
3. **Make one hacker early.** Programming opens the mines (the mine code), the War Game Room, free speeders, warrant removal and the plot files [CA][LP].
4. Recruit people who **already have a weapon skill**. Experience is earned per character, and non-shooters learn nothing from gunfights [CA].
5. **Don't over-recruit green characters.** A big party of novices draws more and nastier foes [M].
6. Training money runs short early and becomes useless late, once caps are reached [CA]. Spend on Agility, Medical and the main weapon skill first.

**Combat**

7. Let the computer fight routine battles (watch it at a slow Combat Speed to learn), but take control of anything dangerous [M][CA][LP].
8. Keep explosives away from your own front line [CA].
9. Fleeing from melee is nearly impossible, so decide before the enemy closes [M].
10. A commenter beats the AI by kiting: keep running out of the enemy's reach and shoot whenever they are out of range [CA comments].
11. Against regenerating creatures (the final slimes), **focus fire** [CA].

**Exploration and money**

12. **Walk carefully.** Groups start slightly off-screen, so rushing walks you into them. When "X and friends is watching you" appears, waiting often lets them pass [LP].
13. Strip and sell what you kill. Flak jackets from thugs are a classic early earner [CA comments][LP].
14. Let your **Administration** character do the buying [LP].
15. Loot the **mines**: they hold free dynamite, tools, lasers, bandages and vac suits [PH][LP].
16. **Do your Primus weapon training before Natasha's courier job.** The job ends with the Primus Combat Training Center blown up and "closed for repairs" [LP].
17. **Save before every trip outside a city** and before casinos, scripted meetings and the cave vents [CA comments][LP].
18. Don't chase the specimen bounty for its 20,000: it is never paid. Do it for the fight and the loot (the Let's Play got a Mining laser) [LP].

**Common mistakes**

- Selling or dropping the **finder** or the **Remote terminal**. Both are plot items [CA][LP].
- Arriving at the landslide on Cybil's job without a **Mining laser** and someone with **Mining** skill [LP].
- Crossing the surface without vac suits [M].
- Trying to walk through the corrosive gas vents. One step "would reduce some of you to a lump of jelly" [LP]; get onto the centre vent instead [CA].
- Spending early money at the casino without saving first [LP].

---

## 9. Cheats & exploits (no trainer needed)

Tags: **[Verified]** = confirmed by two independent sources or by this repo's own evidence; **[Reported]** = one source only. Version caveats are noted for each entry.

### 9.1 Built-in cheat codes, debug modes and launch switches

**No built-in cheat codes, debug menus or hidden keys are known for any version.** None of the sources consulted mention one: two full playthroughs, their comment threads, the Cyberly cheat page (which lists only the Keno trick below), the manual and the reference card. This repo's teardown of `TITAN.EXE` records none either [RE], and QuestBusters' solution, found in a second research pass, has none [QB]. The only start-up options are the documented setup prompts (graphics adapter, number of drives, with **3** for a hard drive) and the title menu's demo [RC]. No command-line switches are documented.

Two built-in settings make the game easier to manage:

- **Combat Speed 0–9** (Preferences): 0 runs fights instantly; 9 lets you watch the AI to learn tactics [M]. **[Verified]** (manual; used in [LP])
- **Auto Save Game** (Preferences): auto-saves after won fights and on leaving a city, as a sixth slot [RC]. **[Verified]** (reference card; repo save analysis shows the "Auto" slot [RE])

### 9.2 Gameplay exploits and bugs

**1. Keno seed replay: unlimited money.** **[Verified]** (Cyberly [CY]; two CRPG Addict commenters [CA]; and done on screen in the Let's Play, which reloaded, played the drawn numbers and got "You won 140000!" [LP]). DOS version.

1. Save in front of the casino.
2. Play Keno and write down the 20 winning numbers.
3. Reload, bet the maximum **20 credits**, and mark **7** of those numbers.

The win can be repeated. The board's own payoff table for a 20-credit, seven-number bet tops out at **140,000** for 7 hits, the figure both Cyberly and the Let's Play report [CY][LP]. The manual confirms the rules the trick relies on: 1–7 numbers, 20 drawn, 20-credit limit [M]. The Let's Play split the winnings across the party and went from about 500 credits to tens of thousands per character [LP]. QuestBusters' solution makes the casino its opening move too: save first, raise Gambling (below), then bet 20 credits a game, saving after every big win, until you hold 140,000. It always marks the same seven numbers (33, 34, 35, 36, 37, 39 and 26) and warns that you will be attacked unless you **save as soon as you leave the casino** [QB].

**2. Laser Slots first-spin jackpot.** **[Reported]** [CA]. The CRPG Addict's very first slot pull (17 credits) came up three stars for **8,500**. A commenter suggested the first bet always pays; nobody tested that. Try it from a fresh save.

**3. Auto-repeat gambling to raise Gambling skill.** **[Verified]** ([CA comments, 2025]; [QB]). Gambling only rises through play [M]. A commenter bet the minimum on the maximum number of picks and weighted down the spacebar to auto-replay until the skill maxed. QuestBusters independently gives the same recipe: play Keno 100 times at **1 credit** a game to build the skill, then switch to 20-credit bets, putting a weight on the space bar and coming back half an hour later [QB]. A DOSBox speed-up makes this faster.

**4. Easy experience and loot from passive townsfolk.** **[Verified]** ([LP], [CA]). Citizens and beggars only fight back if you attack them, and they are weak. Both playthroughs used them (and muggers and thugs) to train new recruits and to fill a sack with sellable gear. Expect police attention.

**5. Rob the Primus sysop, then hack the warrant away.** **[Verified]** ([CA]; [LP] screenshots: *Take the board forcefully*, then *Police Records*: "all records are clean as a whistle… everyone should think you paid your fines"). Taking the interface card by force saves money but puts a bounty on your party. A character with good Programming can delete it at a terminal, back-up copies included. It does **not** work for NPC bounties such as Cybil's [CA].

**6. Free speeder travel.** **[Verified]** ([CA]; [LP]: the hack files "a prepaid group reservation for one to six passengers" and the station then offers *Use your pass card* next to *Purchase a pass, 5000 credits*). Since reservations belong to the party, they persist after members change [CA].

**7. War Game Room without agent status, and training with no price tag.** **[Verified]** for the access ([CA]; [LP]: hacking *War Games Roster* "enters yourself and your friends into the roster"; walking in without it gets you identified and your supervisor notified). **[Reported]** for the cost [LP]: the room's simulations (Battle armor, Automatic weapons, Arc fire weapons, Rocket launchers) showed no price. The Let's Play author grinded them, getting "Successful simulation completed" when a character advanced and "No advancement achieved" otherwise. The manual reserves the room for Controller Agents [M].

**8. Golum armor from police officers, or from Derahand.** **[Verified]** that officers carry it (several CRPG Addict commenters; QuestBusters: "you'll soon have Golum armor from battles with officers" [QB]). Kill the highest-ranked officers in Parallax for the best armor in the game. If you would rather pay, **Derahand** in the Parallax casino sells it for 10,000 credits **[Reported]** [QB]. You also need Golum training: say "Gecko sent me" at the Parallax Combat Training Center to unlock *Train in golum* for 1,000 credits [LP]. The Let's Play party ended up carrying *Golum armr* [LP].

**9. Self-healing party.** **[Verified]** ([CA] post and a commenter; [LP]). Once your medic carries a good med kit, the party is fully healed after every fight. The Let's Play author found the kits did not seem to deplete. This makes environmental damage (steam, lava, acid vents) irrelevant.

**10. Vent bump into the descent.** **[Reported]** [CA]. If you can't find the passage-vent square, let the vents shove the party around until someone lands on it and the game asks to go down. A commenter thought this was a bug; another says *Examine This Area* finds it properly [CA comments].

**11. Formation squeeze past obstacles.** **[Verified]** ([CA]; two commenters [CA comments]; the Combat Order option is in the manual [M]). Changing Combat Order (marching order) lets the party pass rocks and broken walls. One player used it to slip through a shortcut near the final fight.

**12. Retreat to win (Apple II).** **[Reported]** (one commenter [CA comments]). Retreating from the final battle displayed the victory text anyway. **Apple II only; untested on DOS.**

**13. Take Cybil's bribe and the bounty.** **[Verified]** ([CA]; [LP] screenshots). Not a choice you make: when you corner her in the Parallax armory, the game has you pocket her 4,000-credit bribe *and* shoot her for the 3,000 bounty. Just don't miss the scene.

**14. Buy the clerks' gossip.** **[Reported]** [LP]. Repair-shop clerks sell rumours for 100, then 150, then 300 credits. Cheap compared with wandering, since they point to Derahand, Gecko's referral and the terminals.

**15. No recruit-and-strip money loop (anti-exploit).** **[Reported]** [CA]. The CRPG Addict found that credits could not be redistributed to or from a newcomer until they had been in the party a while. He read this as a deliberate block on hiring people just to take their money and then dumping them.

**16. Menus remember the last option after loading.** **[Reported]** [LP]. A harmless quirk: after loading a save, menus keep their last-used choice. In combat this means "Next Character" may already be highlighted. Check before pressing Space.

**17. Dumping unwanted gear.** **[Reported]** [QB]. To get rid of weapons and objects you don't want, pawn them at a repair shop, or recruit a new party member, give everything to him and dismiss him.

**Not found:** no item duplication, no shop buy/sell arbitrage, and no mining or ore-selling income were documented by any source. The Mining skill's stated uses are spotting unsafe passages and helping at cave-ins [M].

### 9.3 Save and file tricks

- **Five slots plus the auto-save, all in one file.** Every saved game lives in `SAVEGAME.DAT` in the game directory: five numbered slots and an "Auto" slot. The load menu lets you name and rename them [RC][RE][LP]. Before anything risky (casino runs, the scripted Cybil scene, the vent puzzle, the final battle), **copy the whole file** somewhere safe. Restoring it restores all six slots. **[Verified]** (reference card + repo save-format analysis)
- **Save-scum the casino and the RNG.** Because the seed is in the save, reloading replays the same outcome. That is the Keno trick, and the Let's Play author also saw random-encounter enemy types follow the seed [LP]. If a reload keeps producing a deadly encounter, do something else first (walk a few steps, visit a shop) to move the seed. **[Reported]** for encounter types [LP]
- **Party death costs everything.** A wipe sends you to the bar with no party and no money [LP][CA]. With auto-save on, the game asks whether to auto-save after you lose a character, so you can decline and keep the earlier save [RC]. **[Verified]**
- **Re-roll recruits.** You can't edit a recruit, but you can keep browsing applications until a better one comes up (the Let's Play author went through eight to find a rifleman) [LP][CA]. **[Verified]**
- **Map files.** Turn *Save Maps* to **Always** [M]. The Let's Play author found automaps are kept per installation, not per save, so a reload doesn't erase your mapping [LP]. **[Reported]**
- **DOSBox speed.** Walking one square at a time avoids ambushes but is slow [LP]. Speeding DOSBox up (Ctrl+F12) while creeping, or while auto-repeating gambling, saves real time. Slow it back down (Ctrl+F11) before combat if you play tactically. This is general DOSBox use, not a game-specific claim.
- **Copy protection** is answered, not bypassed: see the spec-box table in [§7.6](#76-manual-weapon-spec-boxes-copy-protection-answer-key).
- **Difficulty settings:** the game has none apart from Combat Speed and the size of your party [M].

For direct memory/save editing, see the [Mines of Titan trainer](../MinesOfTitanTrainer/README.md).

---

## 10. Sources

**Primary**

- **[M]** *Mines of Titan* Player's Guide and *Visitor's Guide to Titan*, Infocom 1989 (scan): <https://www.mocagh.org/infocom/minestitan-manual.pdf>
- **[RC]** *Mines of Titan* Command Reference, IBM PC/Tandy (scan): <https://mocagh.org/infocom/minestitan-refcard.pdf>
- **[PH]** Activision *Sci-Fi Power Hits* manual, Mines of Titan section pp. 111–160, with annotated mine maps and the full "Secret Dossier" (scan): <https://www.mocagh.org/activision/scifipowerhits-manual.pdf>
- **[RE]** This repository: `MinesOfTitanTrainer/docs/ReverseEngineering.md` (the `TITAN.EXE` item table, overlays, and the `SAVEGAME.DAT` slot layout).

**Playthroughs and commentary**

- **[CA]** The CRPG Addict, "Game 102: Mines of Titan (1989)": <https://crpgaddict.blogspot.com/2013/06/game-102-mines-of-titan-1989.html>
- **[CA]** The CRPG Addict, "Mines of Titan: Ship of Theseus": <https://crpgaddict.blogspot.com/2013/06/mines-of-titan-ship-of-theseus.html>
- **[CA]** The CRPG Addict, "Mines of Titan: Won! (With Final Rating)": <https://crpgaddict.blogspot.com/2013/07/mines-of-titan-won-with-final-rating.html> ("[CA comments]" = reader comments on these posts)
- **[LP]** Let's Play Archive, *Mines of Titan* by Spookydonut (10 updates, DOS version): <https://lparchive.org/Mines-of-Titan/>. The in-game screenshots of updates 1–4, 6, 7, 9 and 10 were read directly; prices, menus and quest text in this guide come from them. Update 10's final-battle and ending screenshots come from the CRPG Addict's game, so for the ending [LP] and [CA] are one source.
- **[CY]** Cyberly, Mines of Titan cheats (Keno trick, submitted by "RM"): <https://www.cyberly.org/game-cheats/pc/mines-of-titan.html>
- **[QB]** QuestBusters, *Quest for Clues IV* (1991), "Mines of Titan", pp. 157–160: review, walkthrough (casino, training, the Progeny-mine laser, Derahand's Golum armor, the route to the final battle) and maps of the three caverns and two tunnels (scan): <https://mocagh.org/hintbook/qfc4.pdf>. It is written for the MS-DOS and Apple versions.
- **[WP]** Wikipedia, "Mines of Titan": <https://en.wikipedia.org/wiki/Mines_of_Titan>

**Not used, and why.** The repo's own `MinesOfTitanTrainer/docs/StrategyGuide.md` was cross-checked rather than copied. Its W/A/S/Z key list does not match the IBM reference card, and its claim that the box maps omitted the lower Proscenium mine levels has no source. The trainer's generated cluebook and its ten area maps describe locations that are not in this game and were discarded (see [§6.2](#62-maps-not-used)). Several searches for *Mines of Titan* cheats return *Subterrain: Mines of Titan* (2024), an unrelated game; none of that material is used.

**Confidence legend.** [Verified] = two independent sources or this repo's binary/save evidence. [Reported] = one source only. Facts tagged only with a source key come from that source and were not contradicted by any other. Where sources conflict (for example, auto-combat quality), the guide says so instead of choosing one. Two earlier open questions were settled by the screenshots: the card comes from Primus and the terminal from Progeny, and Proscenium is seen only in a text scene.

**Settled in the second pass:** Derahand sells Golum armor in the Parallax casino [QB], and QuestBusters' cavern and tunnel maps give the order of the underground stages ([§5.7](#57-down-the-volcanic-vent-to-proscenium)).

**Still unverified:** whether Natasha's courier job pays out; what the *Tuner* hacking entry does; training prices with an Administration discount; and the exact procedure for the corrosive-vent square (the sources describe bumping, examining the ground and reforming, and QuestBusters' maps do not mark it). The second pass ran one web search for these names (and one more on *Mars Saga*, the C64 original), which led to *Quest for Clues IV*. GameFAQs, MobyGames and archived copies of them could not be read.
