# Clue Books & Strategy Guides

Player's guides for every game this repository has a trainer for: 54 games, one file each. Every guide
follows the same layout:

1. The game at a glance · 2. Getting started · 3. Controls · 4. How the game works ·
5. Walkthrough (or campaign/scenario guide) · 6. Maps · 7. Reference tables · 8. Tips & strategy ·
**9. Cheats & exploits (no trainer needed)** · 10. Sources

Sections 1–4 are spoiler-light; section 5 and the maps are full spoilers.

## How to read section 9

Section 9 covers what you can do **inside the game, without a trainer**:

- **9.1** built-in cheat codes, debug modes and launch switches;
- **9.2** gameplay exploits and bugs;
- **9.3** save and file tricks.

Hex-editing and executable patches are deliberately left out. Each entry carries a confidence tag:

- **[Verified]** means two independent sources agree, or the behaviour was confirmed in the game's own
  code or data, or by playing it. Many guides name the evidence in the tag, e.g. `[Verified — manual + game code]`.
- **[Reported]** means a single source.

Cheats marked *played* were tried in the real game under DOSBox. Others were found by reading the game's
code and have not been play-tested; the guides say so where that applies. Version matters: many cheat lists online mix up platforms, remakes and patch levels,
and each guide states which build it covers.

## Maps

Embedded map images live in [`maps/`](maps/). They were decoded from the games' own data files (or, in
two cases, transcribed from a published map, labelled as such). Text maps inside the guides are decoded
the same way. Where the earlier generated cluebooks contained hand-drawn maps that did not match the
real game, those maps were left out rather than reproduced.

## Guides

| Game | Year | Built-in cheats / debug features (details in §9) | Maps in guide |
|---|---|---|---|
| [Airborne Ranger](AirborneRanger.md) | 1988 | [None that work (the leftover `?` resupply key was tried and does nothing)](AirborneRanger.md#9-cheats--exploits-no-trainer-needed) | Schematic (maps are generated per mission) |
| [Alternate Reality: The City](AlternateReality.md) | 1987 (PC) | [None known](AlternateReality.md#9-cheats--exploits-no-trainer-needed) | City map (1) |
| [Amberstar](Amberstar.md) | 1992 | [None on PC](Amberstar.md#9-cheats--exploits-no-trainer-needed) | Coordinate table |
| [Autoduel](Autoduel.md) | 1985 | [None known](Autoduel.md#9-cheats--exploits-no-trainer-needed) | Road and town tables |
| [The Bard's Tale I](BardsTale1.md) | 1985 | [Z summons a free Stone Elemental (DOS); T pauses the clock](BardsTale1.md#9-cheats--exploits-no-trainer-needed) | 16 dungeon levels + city |
| [The Bard's Tale Trilogy (remaster)](BardsTaleTrilogy.md) | 2018 | [Developer menu exists but can't be opened; Vol. III level-skip passwords](BardsTaleTrilogy.md#9-cheats--exploits-no-trainer-needed) | 16 (Vol. I dungeons) |
| [BattleTech: The Crescent Hawk's Inception](BattleTech1.md) | 1988 | [None known](BattleTech1.md#9-cheats--exploits-no-trainer-needed) | Coordinate table |
| [BeachHead 2000](BeachHead2000.md) | 2000 | [No confirmed codes; two reported, untested ammo tricks; official level editor](BeachHead2000.md#9-cheats--exploits-no-trainer-needed) | — (single battlefield) |
| [Civilization II Multiplayer Gold Edition](Civilization2MultiplayerGold.md) | 1998 | [Built-in Cheat menu (Ctrl+K): create units, reveal the map, grant advances, force a government, change money, edit units, cities and kings; `CITYPREF.TXT`; `RULES.TXT`](Civilization2MultiplayerGold.md#9-cheats--exploits-no-trainer-needed) | — (random maps; seven premade worlds ship with the game) |
| [Civilization III: Conquests](Civilization3Conquests.md) | 2003 | [Editor Debug Mode; `conquests.ini` options](Civilization3Conquests.md#9-cheats--exploits-no-trainer-needed) | — (random maps) |
| [Colonization](Colonization.md) | 1994 | [Cheat menu Alt+W, I, N (also in v2.25); `VICEROY -K` starts in cheat mode](Colonization.md#9-cheats--exploits-no-trainer-needed) | — (random maps) |
| [Curse of the Azure Bonds](CurseOfTheAzureBonds.md) | 1989 | [`START STING Wooden`: Alt+X wins fights with full XP, J trains free](CurseOfTheAzureBonds.md#9-cheats--exploits-no-trainer-needed) | 16 |
| [Dark Designs I: Grelminar's Staff](DarkDesigns1.md) | 1990 | [`!` (maximum character) and `$` (+1,000 gold) at the equipment shop](DarkDesigns1.md#9-cheats--exploits-no-trainer-needed) | 5 levels (text) |
| [Darklands](Darklands.md) | 1992 | [None; Basic level shows exact odds](Darklands.md#9-cheats--exploits-no-trainer-needed) | Tables |
| [DarkSpyre](DarkSpyre.md) | 1990 | [Developer debug mode typed at the copy-protection question; Alt+S saves anywhere](DarkSpyre.md#9-cheats--exploits-no-trainer-needed) | — (random levels) |
| [Dragon Wars](DragonWars.md) | 1989 | [None; Bard's Tale I/II character import](DragonWars.md#9-cheats--exploits-no-trainer-needed) | Coordinate tables |
| [Eye of the Beholder](EyeOfTheBeholder1.md) | 1991 | [None known](EyeOfTheBeholder1.md#9-cheats--exploits-no-trainer-needed) | 12 levels (text) |
| [Fountain of Dreams](FountainOfDreams.md) | 1990 | [None known](FountainOfDreams.md#9-cheats--exploits-no-trainer-needed) | Tables |
| [Gods](Gods.md) | 1991 | [None known on DOS (level passwords are three random letters, different on every installation); Amiga, Atari ST, Mega Drive and SNES codes listed](Gods.md#9-cheats--exploits-no-trainer-needed) | 4 full level maps (from the gods-deluxe remake's data) + 2 maps of the DOS demo level |
| [Hillsfar](Hillsfar.md) | 1989 | [None known](Hillsfar.md#9-cheats--exploits-no-trainer-needed) | Route table |
| [Imperialism II](ImperialismII.md) | 1999 | [Developer hooks in the exe; no known way to enable](ImperialismII.md#9-cheats--exploits-no-trainer-needed) | — (random worlds) |
| [Jumpman Lives!](JumpmanLives.md) | 1991 | [Ctrl+Backspace skips a screen, even in a normal game; Tab ×4 for 21 lives](JumpmanLives.md#9-cheats--exploits-no-trainer-needed) | — |
| [Keef the Thief](KeefTheThief.md) | 1989 | [None known; Fewer/Easier toggles](KeefTheThief.md#9-cheats--exploits-no-trainer-needed) | Gazetteer |
| [Knights of Legend](KnightsOfLegend.md) | 1989 | [Launch switches only](KnightsOfLegend.md#9-cheats--exploits-no-trainer-needed) | Descriptions |
| [Legacy of the Ancients](LegacyOfTheAncients.md) | 1987 | [None known](LegacyOfTheAncients.md#9-cheats--exploits-no-trainer-needed) | Links to C64 atlas |
| [Legend of Faerghail](LegendOfFaerghail.md) | 1990 | [Leftover debug keys with Scroll Lock + Insert on (heal, experience, warps); `HOLLI` answers riddles](LegendOfFaerghail.md#9-cheats--exploits-no-trainer-needed) | Descriptions |
| [Legend of Grimrock](LegendOfGrimrock1.md) | 2012 | [Developer console (`console = true` in `grimrock.cfg`)](LegendOfGrimrock1.md#9-cheats--exploits-no-trainer-needed) | Rune board; level notes |
| [Lords of the Realm](LordsOfTheRealm.md) | 1994 | [None confirmed](LordsOfTheRealm.md#9-cheats--exploits-no-trainer-needed) | — |
| [Magic Pockets](MagicPockets.md) | 1991 | [Hidden CGA mode via `POCKETS.INI`; F2 level codes (full DOS/US version only, not the demo)](MagicPockets.md#9-cheats--exploits-no-trainer-needed) | 6 (World 1 sections 1–5, secret-room chart) |
| [Might and Magic I](MightAndMagic1.md) | 1986 | [None](MightAndMagic1.md#9-cheats--exploits-no-trainer-needed) | 55 (every town, dungeon and outdoor area) |
| [Mines of Titan](MinesOfTitan.md) | 1989 | [None known](MinesOfTitan.md#9-cheats--exploits-no-trainer-needed) | — (use the auto-map) |
| [The Dungeons of Moria](Moria.md) | 1983 / 5.5.2 | [Wizard mode (Ctrl-W, `-w`); bars the character from the scoreboard](Moria.md#9-cheats--exploits-no-trainer-needed) | Town schematic (levels are random) |
| [Mortal Kombat Trilogy](MortalKombatTrilogy.md) | 1996 | [Secret `?` menu (Up + Block + Run in Options); `/treasure`, `/instykill` and `/f_1butt` switches; 22 PC Kombat Kodes; Chameleon, classic fighters, stage and random select](MortalKombatTrilogy.md#9-cheats--exploits-no-trainer-needed) | Arena list with stage fatalities and uppercut links; all 24 tower layouts |
| [Pirates!](Pirates.md) | 1987 | [None for this version (listed codes are for the 2004 remake)](Pirates.md#9-cheats--exploits-no-trainer-needed) | Caribbean 1560 & 1660 (text) |
| [Pool of Radiance](PoolOfRadiance.md) | 1988 | [`START STING`: Alt+X wins fights with full XP, J trains free at any XP](PoolOfRadiance.md#9-cheats--exploits-no-trainer-needed) | 27 + text maps |
| [Quest for Glory I](QuestForGlory1.md) | 1989 | [Debug mode: "razzle dazzle root beer" (EGA only)](QuestForGlory1.md#9-cheats--exploits-no-trainer-needed) | Room gazetteer |
| [Questron II](Questron2.md) | 1988 | [None known](Questron2.md#9-cheats--exploits-no-trainer-needed) | Descriptions |
| [Railroad Tycoon](RailroadTycoon.md) | 1990 | [`$` (Shift+4) on the F1 Regional display: +$500,000](RailroadTycoon.md#9-cheats--exploits-no-trainer-needed) | — (random maps) |
| [Realms of Arkania: Blade of Destiny](RealmsOfArkaniaBladeOfDestiny.md) | 1993 | [None known](RealmsOfArkaniaBladeOfDestiny.md#9-cheats--exploits-no-trainer-needed) | Tables |
| [Red Baron](RedBaron.md) | 1990 | [None; Realism Panel turns off damage, ammo and fuel limits](RedBaron.md#9-cheats--exploits-no-trainer-needed) | — |
| [Roadwar 2000](Roadwar2000.md) | 1986 | [None known](Roadwar2000.md#9-cheats--exploits-no-trainer-needed) | 2 overland maps + text |
| [James Clavell's Shōgun](Shogun.md) | 1987 | [None known](Shogun.md#9-cheats--exploits-no-trainer-needed) | Region schematic |
| [Space: 1889](Space1889.md) | 1990 | [None](Space1889.md#9-cheats--exploits-no-trainer-needed) | 31 + ruled PNG set |
| [Sword of Aragon](SwordOfAragon.md) | 1989 | [None](SwordOfAragon.md#9-cheats--exploits-no-trainer-needed) | City-position plot |
| [Sword of the Samurai](SwordOfTheSamurai.md) | 1989 | [None known; launch switches only](SwordOfTheSamurai.md#9-cheats--exploits-no-trainer-needed) | — |
| [Syndicate Plus](SyndicatePlus.md) | 1993 | [Company-name codes (`ROB A BANK`, `NUK THEM`, `COOPER TEAM`, …)](SyndicatePlus.md#9-cheats--exploits-no-trainer-needed) | — |
| [The Perfect General II](ThePerfectGeneral2.md) | 1994 | [None](ThePerfectGeneral2.md#9-cheats--exploits-no-trainer-needed) | — |
| [The Quest](TheQuest.md) | 2006 | [None; World Editor](TheQuest.md#9-cheats--exploits-no-trainer-needed) | World grid table |
| [War of the Lance](WarOfTheLance.md) | 1989 | [None known](WarOfTheLance.md#9-cheats--exploits-no-trainer-needed) | Description of the rulebook map |
| [Wasteland](Wasteland.md) | 1988 | [None](Wasteland.md#9-cheats--exploits-no-trainer-needed) | Direction table |
| [Wasteland Remastered](WastelandRemastered.md) | 2020 | [None](WastelandRemastered.md#9-cheats--exploits-no-trainer-needed) | — (in-game maps) |
| [Wizardry I](Wizardry1.md) | 1981 | [None](Wizardry1.md#9-cheats--exploits-no-trainer-needed) | 10 levels (text) |
| [X-Wing (Collector's CD-ROM)](XWing.md) | 1994 | [In-flight options: unlimited weapons, invulnerability, collisions off (mission not recorded); ready-made General `TOPACE5`; New/Classic missions; built-in hint pages](XWing.md#9-cheats--exploits-no-trainer-needed) | — (open space; in-flight `M` map) |
| [Yu-Gi-Oh! Early Days Collection](YuGiOhEarlyDaysCollection.md) | 2025 (games of 1998–2005) | [Enhancements menu for all 14 games; card-number passwords in nine; special codes in DM1, Dark Duel Stories, DM4, Sacred Cards, Reshef, Destiny Board Traveler and 7 Trials; hold L/R for faster duels; 7 Trials shop glitch; rewind and save states](YuGiOhEarlyDaysCollection.md#9-cheats--exploits-no-trainer-needed) | None (map data not decoded; route, floor and board tables instead) |

"None" refers to built-in cheats only: nearly every guide still documents exploits and save tricks in
§9.2–9.3.

## Related material

- Each trainer's own `docs/` folder holds its reverse-engineering notes and an older strategy guide.
  Where those older guides disagree with these, these are the corrected versions (most guides' §10
  notes the main corrections).
- [`../cluebooks/`](../cluebooks/) holds HTML cluebooks generated earlier from the trainers' data. Several
  contain invented maps and text; prefer these guides.
