# Realms of Arkania: Blade of Destiny — Strategy & Reference Guide

> **There is a newer guide.** [docs/RealmsOfArkaniaBladeOfDestiny.md](../../docs/RealmsOfArkaniaBladeOfDestiny.md) is this repository's current player's guide for the game.
> Where the two disagree, trust that one. This older guide is kept for reference.

A reference and playthrough guide for **Realms of Arkania: Blade of Destiny** (*Das Schwarze Auge: Die Schicksalsklinge*), based on the game tables extracted directly from `BLADE.DAT` (`TEXT.LTX`, `ITEMNAME`, `ITEMS.DAT`, and `MONNAMES`) and `BLADEM.EXE`.

---

## 1. Core Mechanics & The Dark Eye (*Das Schwarze Auge*) Ruleset

### 1.1 Positive & Negative Attributes

Every hero has **7 Positive Attributes** (`0..6`) and **7 Negative Attributes** (`7..13`):

| Index | Abbr | Attribute | Role in Mechanics |
|---:|---|---|---|
| `0` | **CR** | Courage (*Mut*) | Initiative, resisting fear/panic, melee attack calculations |
| `1` | **WD** | Wisdom (*Klugheit*) | Lore skills, spellcasting checks, Astral Energy (AE) growth |
| `2` | **CH** | Charisma (*Charisma*) | Social skills, bargaining, Astral Energy (AE) growth |
| `3` | **DX** | Dexterity (*Fingerfertigkeit*) | Lockpicking, pickpocketing, missile weapons, craft skills |
| `4` | **AG** | Agility (*Gewandtheit*) | Base AT/PA, dodging, body skills, movement points |
| `5` | **IN** | Intuition (*Intuition*) | Perception, danger sense, base AT/PA, spellcasting |
| `6` | **ST** | Strength (*Körperkraft*) | Carrying capacity (`ST × 100` oz), bonus weapon damage, base AT/PA |
| `7` | **SN** | Superstition (*Aberglaube*) | Lowers Magic Resistance; causes panic against undead/demons |
| `8` | **AC** | Acrophobia (*Höhenangst*) | Fear of heights on mountain passes, bridges, and ledges |
| `9` | **CL** | Claustrophobia (*Raumangst*) | Panic and attribute penalties inside narrow dungeons |
| `10` | **AV** | Avarice (*Goldgier*) | Hero may refuse to share loot or rush blindly toward chests |
| `11` | **NE** | Necrophobia (*Totenangst*) | Severe combat penalties or fleeing when fighting undead |
| `12` | **CU** | Curiosity (*Neugier*) | Compels hero to touch traps, levers, or cursed chests |
| `13` | **VT** | Violent Temper (*Jähzorn*) | Hero may berserk or provoke fights during dialogues |

**Key Rule**: You want **high Positive Attributes** (`CR..ST`, ideally `18–20`) and **low Negative Attributes** (`SN..VT`, ideally `0–2`).

### 1.2 Derived Combat Values & Currency

- **Base AT/PA**: $\lfloor (\text{IN} + \text{AG} + \text{ST}) / 5 \rfloor$. Each of the 7 melee weapon skills (`Unarmed`, `Cutting Weapons`, `Pointed Weapons`, `Swords`, `Axes`, `Pole Arms`, `Two-Handed Swords`) splits its skill value between **Attack (`AT`)** and **Parry (`PA`)** on top of `AtpaBase`.
- **Carrying Capacity**: $\text{ST} \times 100$ ounces (`16 oz = 1 lb`). Overburdened heroes suffer movement (`BP`) and combat (`BE`) penalties.
- **Currency**:
  - `1 Ducat (D)` = `10 Silverthaler (S)` = `100 Heller (H)`
  - Internally stored as a single 32-bit signed integer in **Heller** at hero offset `+0x2C`.
- **Calendar & Time**:
  - The game starts on **17 Praios 15 Hal** (`08:03 AM`) in the temple of **Thorwal**.
  - You have roughly **two years** (`730` days) before the Orcish army under the Hetman's warning marches on Thorwal unless you recover **Grimring** (*The Blade of Destiny*) and stop the invasion.

---

## 2. Character Archetypes, Deities & Starting Party

### 2.1 The 12 Archetypes (`1..12`)

| ID | Archetype | Spellcaster? | Notes |
|---:|---|---:|---|
| `1` | **Jester** | No | High Agility, Acrobatics, Instruments, and Cheat |
| `2` | **Hunter** | No | Wilderness specialist (`Track`, `Survival`, `Missile Weapons`, `Stealth`) |
| `3` | **Warrior** | No | Highest weapon skills and heavy armor proficiency (`Swords`, `Axes`, `Two-Handed`) |
| `4` | **Rogue** | No | Essential thief skills (`Pick Locks`, `Pickpocket`, `Perception`, `Streetwise`) |
| `5` | **Thorwalian** | No | High Strength and Life Energy (`LE`), specialist in `Axes` and `Cutting Weapons` |
| `6` | **Dwarf** | No | Highest base `LE` (`40`), high Magic Resistance, immune to many magical traps, cannot cast spells |
| `7` | **Warlock** | Yes | Witch/Hexer magic, strong domination and curse spells, broom ointment user |
| `8` | **Druid** | Yes | Obsidian dagger ritualist, strong domination and elemental spells |
| `9` | **Magician** | Yes | Highest Astral Energy (`AE`), specialist in one of 12 schools, essential for `Analues` / `Odem Arcanum` / `Transversalis` |
| `10` | **Green Elf** | Yes | Hybrid archer/caster, agile, nature and healing spells |
| `11` | **Ice Elf** | Yes | Northern elf, survival and cold resistance |
| `12` | **Silvan Elf** | Yes | Forest elf archer/caster (`Missile Weapons` + `Fulminictus` / `Balm`) |

### 2.2 The 14 Deities (`1..14`)

`1` **Praios** (Sun, Truth, Law), `2` **Rondra** (Valor, Honor, Swords), `3` **Efferd** (Sea, Wind, Storms), `4` **Travia** (Hearth, Hospitality), `5` **Boron** (Death, Sleep, Ravens), `6` **Hesinde** (Magic, Knowledge, Arts), `7` **Firun** (Winter, Hunting), `8` **Tsa** (Youth, Renewal), `9` **Phex** (Thieves, Commerce, Luck), `10` **Peraine** (Healing, Agriculture), `11` **Ingerimm** (Forge, Fire, Dwarves), `12` **Rahja** (Wine, Ecstasy, Horses), `13` **Swafnir** (Thorwalian Whale God of Sea & Courage), `14` **Ifirn** (Mildness, Spring).

### 2.3 Shipped Starting Party (`START___.GAM`)

| Slot | Name | Archetype | Level | Starting Money | LE | AE |
|---:|---|---|---:|---:|---:|---:|
| `0` | **ARBOSH** | Dwarf (`6`) | 1 | `120 D` (`12,000 H`) | 40 / 40 | 0 / 0 |
| `1` | **RHENAYA** | Warrior (`3`) | 1 | `3 D` (`300 H`) | 30 / 30 | 0 / 0 |
| `2` | **HJALDIS** | Thorwalian (`5`) | 1 | `20 D` (`2,000 H`) | 30 / 30 | 0 / 0 |
| `3` | **TALIMEE** | Silvan Elf (`12`) | 1 | `6 S` (`60 H`) | 25 / 25 | 25 / 25 |
| `4` | **TAMION** | Druid (`8`) | 1 | `1 S` (`10 H`) | 30 / 30 | 25 / 25 |
| `5` | **YARANO** | Magician (`9`) | 1 | `8 D 3 S` (`830 H`) | 25 / 25 | 37 / 37 |

---

## 3. Complete Skill Reference (`0..51`)

| Category | ID | Skill | Category | ID | Skill |
|---|---:|---|---|---:|---|
| **Combat** | `0` | Unarmed | **Lore** | `26` | Arcana |
| **Combat** | `1` | Cutting Weapons | **Lore** | `27` | Herbal Lore |
| **Combat** | `2` | Pointed Weapons | **Lore** | `28` | Animal Lore |
| **Combat** | `3` | Swords | **Lore** | `29` | Geography |
| **Combat** | `4` | Axes | **Lore** | `30` | History |
| **Combat** | `5` | Pole Arms | **Lore** | `31` | Mysticism |
| **Combat** | `6` | Two-Handed Swords | **Lore** | `32` | Languages |
| **Combat** | `7` | Missile Weapons | **Lore** | `33` | Ancient Tongues |
| **Combat** | `8` | Thrown Weapons | **Lore** | `34` | Read/Write |
| **Body** | `9` | Acrobatics | **Lore** | `35` | Numbers |
| **Body** | `10` | Climb | **Lore** | `36` | Tactics |
| **Body** | `11` | Physical Control | **Craftsmanship** | `37` | Drive |
| **Body** | `12` | Ride | **Craftsmanship** | `38` | Pick Locks |
| **Body** | `13` | Stealth | **Craftsmanship** | `39` | Heal Disease |
| **Body** | `14` | Swim | **Craftsmanship** | `40` | Heal Poison |
| **Body** | `15` | Self Control | **Craftsmanship** | `41` | Treat Wounds |
| **Body** | `16` | Dance | **Craftsmanship** | `42` | Alchemy |
| **Body** | `17` | Hide | **Craftsmanship** | `43` | Forging |
| **Body** | `18` | Carouse | **Craftsmanship** | `44` | Seamanship |
| **Social** | `19` | Convert | **Nature** | `45` | Track |
| **Social** | `20` | Seduce | **Nature** | `46` | Bind |
| **Social** | `21` | Haggle | **Nature** | `47` | Orient |
| **Social** | `22` | Streetwise | **Nature** | `48` | Weather Forecast |
| **Social** | `23` | Lie | **Nature** | `49` | Survival |
| **Social** | `24` | Human Nature | **Intuition** | `50` | Danger Sense |
| **Social** | `25` | Evaluate | **Intuition** | `51` | Perception |

---

## 4. Complete Spell Reference (`1..85`)

| School | IDs | Spells |
|---|---|---|
| **Dispell** (`0`) | `1..5` | `1` Domination, `2` Destructibo, `3` Gardanium, `4` Illusions, `5` Transformation |
| **Domination** (`1`) | `6..17` | `6` Band & Fetter, `7` Bannbaladin, `8` Evil Eye, `9` Great Need, `10` Great Confusion, `11` Harmless, `12` Lord of Animals, `13` Horriphobus, `14` Magical Robbery, `15` Respondami, `16` Meekness, `17` Somnigravis |
| **Demonology** (`2`) | `18..23` | `18` Blood & Fervour, `19` Banish Spirits, `20` Summon Spirits, `21` Heptagon, `22` Crow Call, `23` Skeletarius |
| **Elements** (`3`) | `24..26` | `24` Conjure Elementals, `25` Nihilatio Gravitas, `26` Solidirid |
| **Movement** (`4`) | `27..32` | `27` Axxeleratus, `28` Foramen, `29` Motoricus, `30` Walk on Water, `31` Transversalis, `32` Walk on Ice |
| **Healing** (`5`) | `33..37` | `33` Balm, `34` Cure Witch's Nodes, `35` Clarum Purum, `36` Rest Body, `37` Sleep |
| **Clairvoyance** (`6`) | `38..44` | `38` Eagle's Eye, `39` Analues, `40` Attributes, `41` Exposami, `42` Odem Arcanum, `43` Penetrizzel, `44` Sensibar |
| **Illusion** (`7`) | `45..48` | `45` Chamaelioni, `46` Duplicatus, `47` Harmless Shape, `48` Witch's Knot |
| **Combat** (`8`) | `49..57` | `49` Lightning, `50` Darkness, `51` Iron Rust, `52` Fulminictus, `53` Ignifaxius, `54` Plumbumbarum, `55` Radau, `56` Saft Kraft Monstermacht, `57` Sharp Eye |
| **Communication** (`9`) | `58..59` | `58` Witch's Spit, `59` Necropathia |
| **Transformation** (`10`) | `60..75` | `60` Eagle Wolf, `61` Arcano Psychostabilis, `62` Armatrutz, `63` Increase CH, `64` Firebane, `65` Increase DX, `66` Increase AG, `67` Increase IN, `68` Increase ST, `69` Increase WD, `70` Increase CR, `71` Mutabili, `72` Paralue, `73` Salander, `74` Sea & Merman, `75` Visibili |
| **Transmutation** (`11`) | `76..85` | `76` Abvenenum, `77` Aeolitus, `78` Light, `79` Claudibus, `80` Darkness (Transmutation), `81` Turn to Stone, `82` Flim Flam, `83` Melt Metal, `84` Silentium, `85` Calm the Storm |

---

## 5. Main Quest Walkthrough & Treasure Map Pieces

### 5.1 Finding the 9 Pieces of the Treasure Map

Hetman Tronde Torbensson in **Thorwal** tasks you with locating the legendary sword **Grimring** (*The Blade of Destiny*, Item ID `181` — `"THE SWORD GRIMRING"`; Item ID `175` is an `"AMULET"`). To locate **Hyggelik's Ruin** (*Hyggeliks Ruine*, south of **Phexcaer** / **Hermit's Lake**), where Grimring lies buried, you must gather **Pieces of a Treasure Map** from informants, dungeons, and encounters across Thorwal and Orkland. The map pieces are **not inventory items** — `ITEMNAME` has no map-piece entry (Item IDs `182..190` are the `DEATH-HEAD BELT` through the `MEMBERSHIP SCROLL`); the game keeps them outside the inventory and shows them under *Examine Map*:

1. **Swafnild Egilsdotter**: Travels by ship between harbor towns (`Thorwal`, `Prem`, `Hjalsingor`, `Manrek`, `Kord`, `Breida`, `Overthorn`).
2. **Jurge Torfinsson** in **Hjalsingor**: Holds a map piece and information after you ask around in Thorwal/Prem.
3. **Yasma Thinmarsdotter** in **Vaermhag**: Gives a piece once you have spoken to Jurge.
4. **Algrid Trondesdotter** in **Brendhil** (on the island of Manrek): Provides a piece after consulting local informants.
5. **Tiomar Swafnildsson** in **Kord** or **Breida**: Found in taverns after enough reputation/clues.
6. **Rumburak** / **Gersprenz**: Encountered on the road or in taverns around **Phexcaer** / **Rovik**.
7. **Dungeon Chests**: Additional map pieces sit in the **Pirate Cave** on **Runin** (`Runinshaven` / `Runin Lighthouse`), the **Goblin Cave** near **Orvil**, and the **Ruined Inn** (*Verfallene Herberge*) between **Thorwal** and **Phexcaer**.

### 5.2 Recovering Grimring & Defeating the Orcs

- Once at least 7–9 pieces of the map are assembled, travel to **Hyggelik's Ruin** (*Hyggeliks Ruine*) in the mountains near **Phexcaer** / **Hermit's Lake** (*Einsiedlersee*) and recover **Grimring** (`Item ID 181`, `"THE SWORD GRIMRING"`).
- Then locate the **Orcish Lair** (*Orkhöhle*) near **Phexcaer** / **Orkanger**, defeat the Orc Champion with **Grimring** in hand, and return to **Thorwal** before the two-year timer expires to win the campaign and export your party for *Realms of Arkania II: Star Trail*.

---

## 6. Towns & Settlements (`1..52`)

| ID | Town | ID | Town | ID | Town | ID | Town |
|---:|---|---:|---|---:|---|---:|---|
| `1` | Thorwal | `14` | Auplog | `27` | Vaermhag | `40` | Thoss |
| `2` | Serske | `15` | Vilnheim | `28` | Tyldon | `41` | Orvil |
| `3` | Breida | `16` | Bodon | `29` | Vidsand | `42` | Overthorn |
| `4` | Peilinen | `17` | Oberorken | `30` | Brendhil | `43` | Rovik |
| `5` | Rovamund | `18` | Phexcaer | `31` | Manrek | `44` | Hjalsingor |
| `6` | Nordvest | `19` | Groervel | `32` | Ftreba | `45` | Gudersby |
| `7` | Kravik | `20` | Felsteyn | `33` | Kord | `46` | Skjal |
| `8` | Skelellen | `21` | Hermit's Lake | `34` | Treban | `47` | Prem |
| `9` | Merske | `22` | Orkanger | `35` | Runinshaven | `48` | Daspota |
| `10` | Efferdun | `23` | Clanegh | `36` | North Runin | `49` | Ottarje |
| `11` | Tjolmar | `24` | Thoss | `37` | Benbukkula | `50` | Rybon |
| `12` | Rukian | `25` | Ala | `38` | Lissane | `51` | Ljaskvandr |
| `13` | Angbodirtal | `26` | Orvil | `39` | Varnheim | `52` | Runin Lighthouse |
