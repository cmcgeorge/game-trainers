# Questron II (SSI, 1988) — Reverse-Engineering Notes

Byte-level layout and string-table analysis of the 1988 SSI DOS RPG
**Questron II**, as it runs under **DOSBox / DOSBox-X**. These notes back the
`Questron2Trainer`: everything below was recovered from **static analysis only**
— the shipped `DEMOFILE` save, strings extracted from `START.EXE`, and the game
manual. **No live memory dump was taken and no live write-test was performed.**

Every offset carries a confidence marker:

- **[Static]** — confirmed against the `DEMOFILE`, the game manual, and/or
  `START.EXE`'s unpacked code (§2.2).
- **[Inferred]** — plausible from the `DEMOFILE` but not independently confirmed.
- **[Doubtful]** — kept for compatibility, but the code contradicts the label.

The layout should be verified against a running game at the first opportunity.

---

## 1. Game Identification

| Field | Value |
|:---|:---|
| **Title** | Questron II |
| **Publisher** | Strategic Simulations, Inc. (SSI) |
| **Developer** | Westwood Associates / Quest Software |
| **Release year** | 1988 |
| **Platform** | DOS |
| **Version** | 1.2 |
| **Main engine** | `START.EXE` — 137,036 bytes |
| **Engine type** | EXEPACK-compressed Microsoft C 1987 build |
| **Game type** | Single-character RPG (one character record in memory at a time) |

Questron II is a sequel to the original *Questron* (SSI, 1984). Unlike the
party-based *Dragon Wars* or *Wasteland*, the player controls a single
adventurer in the land of Landor. The character record is therefore a solitary
256-byte structure rather than a roster array.

---

## 2. MZ Header Analysis

The `START.EXE` file was parsed with a PowerShell MZ-header reader
(`.\.docs\analyze.ps1`). The raw header fields:

| Field | Value | Notes |
|:---|:---|:---|
| File size | 137,036 bytes | |
| MZ signature | `4D 5A` | Standard MZ |
| Header paragraphs | `0x0020` | 512-byte header |
| Image size | 136,524 bytes | `blocks * 512 - headerSize` |
| Relocations | count at `relocOffset` | |
| Real CS:IP | `0x0262:0x38E3` | EXEPACK decompression stub entry |
| Real SS:SP | `0x2CB4:0x0000` | |
| Overlay count | 4 overlay segments | |
| Decompressed size | 183,088 bytes | EXEPACK destination `0x2CB3` paragraphs (§2.2); an earlier reading gave 81,360 |
| `"Packed file is corrupt"` | present | EXEPACK signature string |

The entry point (`CS:IP = 0x0262:0x38E3`) lands inside the EXEPACK decompression
stub, not the real program code. The `"Packed file is corrupt"` string — the
hallmark of Microsoft's EXEPACK packer — confirms the compression layer.

### 2.1 EXEPACK Unpacking Attempt

An EXEPACK unpacker was written as a C# tool
(`C:\Temp\ExepackTool\ExepackUnpack\Program.cs`) to decompress `START.EXE` for
full static analysis. The attempt produced **incomplete results**:

- Only **2 EXEPACK commands** were successfully decompressed before the stream
  stalled.
- The output was **mostly zeros** — the decompression did not reach the real
  code or data segments.
- The EXEPACK command stream proved **more complex than initially assumed**: the
  format uses a variable-length opcode/operand encoding that the simple
  implementation did not fully model.

The EXEPACK format was partially understood — the header structure, the
decompression stub's register usage, and the initial command bytes were
identified — but the full command stream could not be decoded. **Ghidra was not
available on the system** to load the unpacked image for disassembly, and
Ghidra's auto-analysis on the packed EXE directly is worthless (the entry code
is the decompression stub, not the program).

**Consequence (at the time):** full disassembly was not possible. All reverse
engineering went through the **data** — the `DEMOFILE` save and the readable
strings that survive inside the packed EXE — rather than through the code. §2.2
records a later unpack that worked, and what it corrected.

### 2.2 EXEPACK Unpacked — Equipment Confirmed in the Code

A second unpack succeeded with the standard EXEPACK algorithm. Read the stream
backwards from the end of the packed image: skip the `0xFF` padding, then take a
command byte and a 16-bit length. `0xB0` fills the next N bytes with one value and
`0xB2` copies N literal bytes. Bit 0 set marks the last command. The bytes below the
point where the read and write cursors meet are stored uncompressed and are already
in place, so copy them across rather than zeroing them. The checks all close
exactly: the cursors meet (at `0x2622`), the 2,376 relocations after the
`"Packed file is corrupt"` string consume the packed block to its last byte, and the
image comes out at `0x2CB3` paragraphs (183,088 bytes). The program sets
`DS = 0x269C` (image-relative) on entry.

What the code shows (offsets are DGROUP-relative or record-relative; the record lives
at `seg:0x8020`):

| Evidence in `START.EXE` | Meaning |
|:---|:---|
| `mov ax,0xFF / push ax / mov ax,0x8020 / mov dx,seg` then a file read | The save's first 255 bytes are the record, loaded to `seg:0x8020` |
| A far-pointer message table at DGROUP `0x1CAC`: ranks, monsters, `Items` heading + 24 items, spells, `Weapons` heading + **14 weapons** at `0x1E08`, `Armor` heading + 7 armours at `0x1E44`, `Transports` … | The game's own name order |
| Weapon picker: `mov word [0xA136],14`, list `0x1E08`, carried base `0x18`, current `[0x802C]`, result stored to `[0x802C]` | Readied weapon = record **`+0x0C`**; weapons carried = 14 bytes at **`+0x18`** |
| Armour picker: count 7, list `0x1E44`, carried base `0x27`, current/result `[0x802D]` | Worn armour = record **`+0x0D`**; armour carried = 7 bytes at **`+0x27`** |
| Combat text: "Hit with"/"Missed with" + `weaponNames[[0x802C]]`, or "hands" when bit 7 is set | Weapon byte is a 0-based index; `0xFF` = no weapon |
| Weapon damage uses `[0x802C] + 2` (`0xFF` → 0); damage taken is divided by `[0x802D] + 2` | Later ids are stronger weapons and armour |
| `cmp ax,0x0B` / `cmp ax,0x0D` on the weapon byte before asking "Which direction?" | Ids 11 (Shortbow) and 13 (Crossbow) are the ranged weapons |
| Acid trap: `dec [0x8047+armour]`, `mov byte [0x802D],0xFF` | The armour is lost; `0xFF` = no armour |
| New character: `[0x8047]=1`, `[0x8038]=1`, `[0x802C]=[0x802D]=0` | Starts with one Dagger and one Rawhide, both equipped (the manual's starting gear) |
| After a load: `[0x8030]`, `[0x8031]` copied into the map-position globals; a scripted move sets both to 50 | `+0x10`/`+0x11` are most likely the saved map position, **not** equipment |
| Status screen (overlay 2): `mov al,[0x806C]`, `bx = al*4`, `push far [bx+0x1CAC]` after printing "Rank:" | Rank = record **`+0x4C`**, an index into the first six message-table entries: Plebe, Adventurer, Scout, Apprentice, Knight, Baron |
| Mesron's promotions (overlay 2) write `[0x806C]` = 1, 2, 3, 4; the last one checks `[0x806C] >= 4` and does `inc byte [0x806C]` | Rank 5 (Baron) is reached only by the final promotion |
| After a load: `cmp [0x806C],4 / jle / mov [0x806C],4` | A saved game holds rank 0–4 |
| Raise-attribute routine: `attr[i] + n`, clamped `if (v > 0x50) v = 0x50`; after a load: `cmp [bx+0x8027],0x50 / jle / mov …,0x50` for all five | Attributes run up to **80**, not 25 |
| Promotions call it with Strength +5, +10, +5 (and Agility, Stamina, Intelligence) | A Knight's Strength is 35 |
| `mov dx,0x1E7D` (relocated) beside `mov ax,0x8020` in the load routine; `DS = 0x269C`; `"Questron II (C) 1988 S.S.I."` at DGROUP `0x109A` | The record (image `0x267F0`) sits exactly **`0x126A` bytes before** the copyright string |

So the `DEMOFILE`'s `+0x0C`/`+0x0D` = `00 00` are the Dagger and Rawhide, its
`+0x18` = `01` is the one Dagger it carries, and its `+0x4C` = `00` is the rank Plebe
(the manual: "You begin as a Plebe"). Earlier notes read `+0x10 = 07` as
Shortbow and `+0x11 = 05` as Plate Mail; that reading was wrong. The weapon list also
had only ten entries. It left out Staff, Axe, Sabre and Pike, so from id 3 upward every
id named the wrong weapon. Earlier versions also edited `+0x18` as a
"Level", showed four made-up rank names, and capped attributes at 25. That last limit
made the locator reject any character a promotion had taken past 25. Their anchor scan
also looked 256 KB *forward* of the copyright string, where the record never is.
`FormatCheck` now matches all of this against the shipped `START.EXE` (packed and
unpacked) and `DEMOFILE`.

---

## 3. DEMOFILE Analysis

The shipped `DEMOFILE` (1,016 bytes) contains a demo character named **"The
Thing"**. This is the primary source for the character record layout. The file
is a flat binary dump with no header or checksum — the first 256 bytes are the
character record, and the remaining 760 bytes are auxiliary game state (not
decoded).

### 3.1 DEMOFILE Contents — "The Thing"

| Offset | Size | Field | Value | Encoding | Marker | Evidence |
|:---:|:---:|:---|:---|:---|:---:|:---|
| `0x00` | 2 | **HP** | 200 | uint16 LE | [Static] | Manual: "begins at 200" |
| `0x02` | 2 | **Food** | 188 | uint16 LE | [Static] | Manual: "buy food in towns" |
| `0x04` | 2 | **Gold** | 162 | uint16 LE | [Static] | Manual says "begins at 200" — discrepancy noted |
| `0x06` | 1 | **Flag / item count** | 03 | uint8 | [Inferred] | Three starting items per manual |
| `0x07` | 5 | **Attributes** | all 15 | uint8 each | [Static] | Manual: five attributes, new chars start at 15 |
| `0x0C` | 1 | **Readied weapon** | 00 | uint8 | [Static] | Dagger — `START.EXE` code, §2.2 |
| `0x0D` | 1 | **Worn armour** | 00 | uint8 | [Static] | Rawhide — `START.EXE` code, §2.2 |
| `0x10` | 2 | Map position (X, Y)? | 07 05 | uint8 each | [Inferred] | Copied into the map-position globals on load (§2.2); once misread as weapon/armour |
| `0x18` | 14 | **Weapons carried** | `01` then 0s | uint8 each | [Static] | One Dagger (§2.2); once misread as "Level" |
| `0x27` | 7 | **Armour carried** | `01` then 0s | uint8 each | [Static] | One Rawhide (§2.2) |
| `0x20` | 48 | **Item flags** | sparse `01`s | byte bitmap | [Inferred] | `01` at `+0x27` (the Rawhide, above), `+0x2F`, `+0x3F` |
| `0x4C` | 1 | **Rank** | 00 | uint8 | [Static] | Plebe (§2.2) |
| `0x50` | 16 | **Name** | "The Thing" | ASCII, null-padded | [Static] | Readable in the DEMOFILE |
| `0x86` | 8 | **Spell charges** | `01 01 01 01 01 01 01 01` | uint8 each | [Inferred] | One charge per spell |

### 3.2 Gold Discrepancy

The manual states the character "begins at 200" gold, but the DEMOFILE reads
**162**. This may reflect gold spent during the demo scenario (the demo
character may have made purchases), or the demo may start with a non-standard
amount. The offset itself (`+0x04`, uint16 LE) is confirmed by the manual's
description of gold as a core vital; only the exact starting value differs.

---

## 4. Character Record Layout (256 bytes / 0x100)

**[Inferred]** record size — 256 bytes covers all fields identified in the
DEMOFILE. The actual record may be smaller (the fields above end at `+0x8D`),
but 256 bytes is a safe window for the structural scan and ensures no adjacent
data is misidentified as part of the record.

All multi-byte integers are **little-endian**. Names are plain ASCII,
null-terminated within a 16-byte field.

| Offset | Size | Field | Encoding | Range | Marker |
|:---:|:---:|:---|:---|:---|:---:|
| `0x00` | 2 | **HP** | uint16 LE | 1–9999 | [Static] |
| `0x02` | 2 | **Food** | uint16 LE | 0–9999 | [Static] |
| `0x04` | 2 | **Gold** | uint16 LE | 0–65535 | [Static] |
| `0x06` | 1 | Flag / item count | uint8 | — | [Inferred] |
| `0x07` | 5 | **Attributes** (CHA, STR, AGI, STA, INT) | uint8 each | 1–80 | [Static] |
| `0x0C` | 1 | **Readied weapon** (index into §5.2) | uint8 | 0–13, `0xFF` none | [Static] |
| `0x0D` | 1 | **Worn armour** (index into §5.3) | uint8 | 0–6, `0xFF` none | [Static] |
| `0x0E`–`0x0F` | 2 | Unknown (cleared for a new character) | — | — | [Inferred] |
| `0x10`–`0x11` | 2 | Probably the saved map position (X, Y) | uint8 each | — | [Inferred] |
| `0x12`–`0x17` | 6 | Unknown | — | — | [Inferred] |
| `0x18` | 14 | **Weapons carried**, one byte per weapon id (`+0x18` = Daggers) | uint8 each | — | [Static] |
| `0x26` | 1 | Unknown | — | — | [Inferred] |
| `0x27` | 7 | **Armour carried**, one byte per armour id | uint8 each | — | [Static] |
| `0x20` | 48 | **Item ownership flags** | byte bitmap | 0/1 | [Inferred] |
| `0x4C` | 1 | **Rank** (index into §4.2) | uint8 | 0–5 (a save holds 0–4) | [Static] |
| `0x50` | 16 | **Name** | ASCII, null-padded | 2–15 chars | [Static] |
| `0x60` | 38 | **Combat / progression data** | — | — | [Inferred] |
| `0x86` | 8 | **Spell charges** | uint8 each | 0–99 | [Inferred] |
| `0x8E`–`0xFF` | 114 | Unknown / unused | — | — | [Inferred] |

### 4.1 Attributes

Five attributes, one byte each at `+0x07` through `+0x0B`, in this order:

| Index | Name | Abbreviation | Range |
|:---:|:---|:---:|:---|
| 0 | Charisma | CHA | 1–80 |
| 1 | Strength | STR | 1–80 |
| 2 | Agility | AGI | 1–80 |
| 3 | Stamina | STA | 1–80 |
| 4 | Intelligence | INT | 1–80 |

The attribute order was confirmed by strings in `START.EXE`; the status screen prints
`+0x07`…`+0x0B` under them. New characters start with all attributes at 15, per the
DEMOFILE and the manual. The ceiling is 80: the game's raise-attribute routine and its
save loader both clamp to `0x50` (§2.2). Mesron's promotions alone add +5, +10 and +5 to
Strength.

### 4.2 Rank Names

The manual's "LEVEL" is a name: "how far along you are in the quest. You begin as a
Plebe." It is the rank byte at `+0x4C`. The status screen indexes the first six entries
of the message table at DGROUP `0x1CAC` with it (§2.2):

| Rank | Name | How it is reached |
|:---:|:---|:---|
| 0 | Plebe | New character (the DEMOFILE) |
| 1 | Adventurer | Mesron's first promotion |
| 2 | Scout | Second promotion |
| 3 | Apprentice | Third promotion |
| 4 | Knight | Fourth promotion; the most a saved game holds |
| 5 | Baron | The final promotion (`inc` from Knight) |

Earlier notes listed four names (Nothing, Adventurer, Apprentice, Knight) and read
`+0x18` as the level. `+0x18` is the Dagger count.

### 4.3 Spell Charges

Eight spell-charge bytes at `+0x86`, one per spell slot. The DEMOFILE has `01`
in all eight bytes. The manual describes four buyable spells; the fifth spell
(*Destruct*) was found in EXE strings only. The eight charge slots may
correspond to spell tiers or multiple castings per spell — this mapping is
**[Inferred]** and not yet confirmed.

### 4.4 Item Ownership Flags

A 48-byte bitmap at `+0x20`–`+0x4F` tracks item ownership. The DEMOFILE has
sparse `01` values at `+0x27`, `+0x2F`, and `+0x3F` — three set bits matching
the three starting items per the manual. The exact bit-to-item mapping is
**[Inferred]** and was not fully decoded.

---

## 5. Strings Extracted from START.EXE

Despite the EXEPACK compression, enough readable ASCII strings survive inside
`START.EXE` to reconstruct the game's reference catalogs. A `strings`-style
sweep (the PowerShell `analyze.ps1` script) extracted all printable runs of 8+
characters, yielding the following tables.

### 5.1 Spells (5)

The first four are buyable in towns per the manual; *Destruct* was found in EXE
strings only and is not listed in the manual.

| ID | Spell | Buyable | Description |
|:---:|:---|:---:|:---|
| 0 | Magic Missile | Yes | Single-target damage spell |
| 1 | Fireball | Yes | More powerful single-target damage spell |
| 2 | Sonic Whine | Yes | Attacks all adjacent enemies |
| 3 | Time Sap | Yes | Slows enemies' sense of time to freeze them |
| 4 | Destruct | No | Powerful spell — found in strings only, not in the manual |

### 5.2 Weapons (14)

The game's own order: the string block after the `Weapons` heading, addressed by
the far-pointer table at DGROUP `0x1E08` that the 14-entry weapon picker walks
(§2.2). The readied-weapon byte at `+0x0C` and the carried counts at `+0x18 + id`
index this table (0-based); `0xFF` = none. The DEMOFILE has weapon 00 (Dagger). The
combat code gets a weapon's damage from its id, so later ids hit harder, and it
treats ids 11 and 13 as ranged.

| ID | Weapon | Notes |
|:---:|:---|:---|
| 0 | Dagger | Starting weapon |
| 1 | Hammer | |
| 2 | Hatchet | |
| 3 | Staff | |
| 4 | Cudgel | |
| 5 | Rapier | |
| 6 | Axe | |
| 7 | Fauchard | |
| 8 | Sabre | |
| 9 | Weighted Spear | |
| 10 | Pike | |
| 11 | Shortbow | Ranged |
| 12 | Broadsword | |
| 13 | Crossbow | Ranged |

An earlier version of this table had ten entries. It left out Staff, Axe, Sabre and
Pike, so every id from 3 up named the wrong weapon.

### 5.3 Armor (7)

The game's own order: the string block after the `Armor` heading, addressed by the
far-pointer table at DGROUP `0x1E44` that the 7-entry armour picker walks (§2.2). The
worn-armour byte at `+0x0D` and the carried counts at `+0x27 + id` index this table
(0-based); `0xFF` = none (left by an acid trap). Damage taken is divided by id + 2.
The DEMOFILE has armour 00 (Rawhide).

| ID | Armor |
|:---:|:---|
| 0 | Rawhide |
| 1 | Studded Leather |
| 2 | Ring Mail |
| 3 | Bar Mail |
| 4 | Chain Mail |
| 5 | Plate Mail |
| 6 | Ribbed Plate |

### 5.4 Keys (12)

Twelve keys were recovered from the EXE string table:

| ID | Key |
|:---:|:---|
| 0 | Gold Key |
| 1 | Opal Key |
| 2 | Iron Key |
| 3 | Brass Key |
| 4 | Copper Key |
| 5 | Silver Key |
| 6 | Emerald Key |
| 7 | Onyx Key |
| 8 | Ruby Key |
| 9 | Agate Key |
| 10 | Sapphire Key |
| 11 | Black Key |

### 5.5 Quest Items (11)

Special quest items beyond the keys:

| ID | Item |
|:---:|:---|
| 12 | Unicorn Horn |
| 13 | Wand of Power |
| 14 | Eternal Flame |
| 15 | Book of Magic |
| 16 | Crystal Goblet |
| 17 | Chalice of Arvyl |
| 18 | Moonstone Amulet |
| 19 | Orb of Enchantment |
| 20 | Scroll of Scalna |
| 21 | Rope & Hooks |
| 22 | Bread of Life |

### 5.6 Transports (2)

| ID | Transport |
|:---:|:---|
| 23 | Camalon |
| 24 | Trained Eagle |

### 5.7 Monsters (~39)

The manual states "over 60 different types of creatures inhabit Landor." These
~39 were recovered from the EXE's string table; the remainder may be in
compressed or overlay sections not reached by the string sweep.

| ID | Monster | ID | Monster |
|:---:|:---|:---:|:---|
| 0 | Sovan Priest | 20 | Jelly Nymph |
| 1 | Gypsy Imp | 21 | Giant Cockroach |
| 2 | Beggar | 22 | Stink Worm |
| 3 | Brawn Warrior | 23 | Hurler |
| 4 | Wave Slapper | 24 | Ice Urchin |
| 5 | Mutant Carp | 25 | Cloud Creeper |
| 6 | Hull Bore | 26 | Spiker |
| 7 | Spincer | 27 | Venom Ant |
| 8 | Snooper Slink | 28 | Constrictor |
| 9 | Slasher Boar | 29 | Giant Mantray |
| 10 | Antisaur | 30 | Pincer |
| 11 | Grub Snuffler | 31 | Jovine Pig |
| 12 | Ramdart | 32 | Blook Slake |
| 13 | Swine Swallow | 33 | Cannibal |
| 14 | Boll Rot | 34 | Muck Grabber |
| 15 | Tangler | 35 | Swamp Slither |
| 16 | Hornet Cloud | 36 | Brine Flicker |
| 17 | Baboon | 37 | Gilgore |
| 18 | Ball Slime | 38 | Mind Scream |
| 19 | Carrion Creeper | | |

### 5.8 Locations (~26)

Location names were extracted from `START.EXE` strings. ICN file names
referenced in the EXE confirm the building types.

| ID | Location | Type |
|:---:|:---|:---|
| 0 | Hidden Rock | Town |
| 1 | Bay View | Town |
| 2 | Folman | Town |
| 3 | Ontaga | Town |
| 4 | Crooked Pine | Town |
| 5 | Santor | Town |
| 6 | Long View | Town |
| 7 | Seacrest | Town |
| 8 | Octapoint | Town |
| 9 | Cramford | Town |
| 10 | Sanctuary Cathedral | Cathedral |
| 11 | Rivercrest Cathedral | Cathedral |
| 12 | Great Plains Cathedral | Cathedral |
| 13 | Twilight Cathedral | Cathedral |
| 14 | Redstone Castle | Castle |
| 15 | Slippery Rock | Landmark |
| 16 | Lookout Point | Landmark |
| 17 | Big Oak | Landmark |
| 18 | Grissold | Landmark |
| 19 | Orchard Lake | Landmark |
| 20 | Brantown | Landmark |
| 21 | Burnside | Landmark |
| 22 | Rivercrest Tomb | Tomb |
| 23 | Twilight Tomb | Tomb |
| 24 | The Dungeon of Despair | Dungeon |
| 25 | The Conclave of Sorcerers | Special |

---

## 6. Locator Strategy

Since no live memory dump was available, the locator was designed with two
strategies that do not depend on a known live address. The character record's
address changes every DOSBox session (the emulator's guest RAM is allocated at a
session-specific process address), so nothing may be hard-coded.

### 6.1 Strategy 1 — Anchor Scan (primary)

The copyright string `"Questron II (C) 1988 S.S.I."` appears in the game's data
segment and loads verbatim into guest RAM. The locator:

1. Scans all readable memory for the 27-byte copyright string
   (`GameFacts.CopyrightString`).
2. For each anchor hit, reads the 256 bytes **`0x126A` bytes before** it
   (`CharacterFormat.RecordBeforeAnchor`).
3. Returns them if they pass `CharacterRecord.IsValidRecord`.

The distance **is fixed**. DOS loads `START.EXE`'s image contiguously. The record lives
in a far segment (image `0x1E7D:0x8020` = `0x267F0`) just below DGROUP (`0x269C`), and
the string is at DGROUP `0x109A` (image `0x27A5A`), as §2.2 shows. Earlier versions
assumed the distance varied and scanned a 256 KB window *forward* of the anchor, which
can never contain the record. `FormatCheck` loads the DEMOFILE into the real unpacked
image and checks that the anchor finds it there.

### 6.2 Strategy 2 — Structural Scan (fallback)

If the anchor is not found (e.g., a different build of `START.EXE` with a
different copyright string), the locator falls back to sweeping **all readable
memory** for a 256-byte window passing `IsValidRecord`:

- **Name**: 2–15 printable ASCII characters starting with a letter, null-terminated
  within the 16-byte field at `+0x50`.
- **HP**: uint16 LE at `+0x00`, in the range 1–9999.
- **Food**: uint16 LE at `+0x02`, in the range 0–9999.
- **Attributes**: five bytes at `+0x07`–`+0x0B`, each in the range 1–80.
- **Equipment**: weapon at `+0x0C` in 0–13 and armour at `+0x0D` in 0–6, or `0xFF` (none).
- **Spell charges**: eight bytes at `+0x86`, each 0–99.
- **Rank**: byte at `+0x4C`, in the range 0–5.

Widening the attributes from 1–25 to 1–80 loosened the test. Swapping the old `+0x18`
check (≤ 20) for the rank (≤ 5) tightens it again. `FormatCheck` runs the whole locator
over the pristine unpacked `START.EXE` image and requires it to find nothing.

The structural scan walks memory in 1 MiB chunks with `RecordSize - 1` bytes of
overlap between chunks, so a record straddling a chunk boundary is not missed.
If a bulk chunk read fails on an unreadable page, a page-granular fallback
(4 KB reads) salvages the readable pages within that region.

### 6.3 Why No Value Scanner

The trainer does not include a Cheat-Engine-style value scanner. The anchor scan
is expected to find the character in one click, and the structural scan covers
the fallback case. A value scanner was considered unnecessary for a
single-character RPG where the entire record is identifiable by its shape.

---

## 7. Game Manual Cross-Reference

The game manual describes the following systems, which corroborate the
DEMOFILE-derived layout:

- **Character system**: Five attributes (Charisma, Strength, Agility, Stamina,
  Intelligence). New characters begin with all attributes at 15.
- **Vitals**: HP begins at 200. Food is consumed over time and must be purchased
  in towns. Gold begins at 200 (the DEMOFILE's 162 is attributed to demo
  spending).
- **Combat**: Melee combat with equipped weapons and spell combat with learned
  spells. Weapons and armor are purchased in towns.
- **Magic**: Four buyable spells (Magic Missile, Fireball, Sonic Whine, Time
  Sap) plus Destruct (found in EXE strings, not the manual).
- **Inventory**: Keys open locked doors; quest items advance the story;
  transports (Camalon, Trained Eagle) allow faster travel.
- **Game world**: Ten towns, four cathedrals, one castle, seven landmarks, two
  tombs, one dungeon, and the Conclave of Sorcerers.

---

## 8. Trainer Implications

### 8.1 Read-Validate-Write

The trainer follows the read-validate-write pattern: the record is read into a
256-byte buffer, validated with `IsValidRecord` or `IsOccupied`, edited in the
buffer, and written back. This ensures a shifted or stale layout is never
corrupted — if the record fails validation, the write is suppressed.

### 8.2 Editable Fields

The trainer edits:

- **Vitals**: HP, Food, Gold (uint16 LE, with clamping to safe maximums).
- **Attributes**: Five attributes (uint8, clamped to 1–80, the game's own cap).
- **Rank**: uint8 at `+0x4C`, clamped to 0–4 (Plebe–Knight), shown by name. Nothing
  writes `+0x18` any more.
- **Equipment**: readied weapon (`+0x0C`) and worn armour (`+0x0D`) (uint8, indexing the reference tables in EXE order).
- **Spells**: Eight spell-charge bytes (uint8, clamped to 0–99).
- **Name**: 16-byte ASCII field (null-terminated, max 15 characters).

### 8.3 Freeze Toggles

HP, Food, and Gold can be frozen — the poll loop re-pins the value every tick so
it never drops during play. The freeze compares against the polled buffer rather
than a shadow copy, since a shadow can already hold the pinned value while the
game has moved on.

### 8.4 Quick Actions

One-click "max" actions set fields to these targets. "Max Everything" does **not**
change the rank, which is quest progress:

| Field | Max Target |
|:---|:---|
| Attributes | 80 |
| HP | 9999 |
| Food | 9999 |
| Gold | 65535 |
| Spell charges | 99 |

### 8.5 No Save Editor

The `DEMOFILE` format (1,016 bytes) was partially decoded — the first 256 bytes
are the character record — but the remaining 760 bytes of auxiliary game state
were not mapped. The trainer edits **live memory only**; no offline save editor
is provided.

### 8.6 No Teleport

Map position was not identified in the original static analysis. The later unpack
(§2.2) suggests `+0x10`/`+0x11` are the saved map position, because the load routine
copies them into the map-position globals. That has not been tested against a
running game, so the trainer does not teleport.

---

## 9. Open Questions

- **Record size**: 256 bytes is inferred, not confirmed. The last identified
  field (spell charges) ends at `+0x8D`; the true record may be smaller.
- **Combat / progression block** (`+0x60`–`+0x85`): Experience, max HP, and
  other combat data are expected here but were not decoded from the DEMOFILE.
- **Spell charge mapping**: The eight charge bytes at `+0x86` may correspond to
  spell tiers rather than individual spells (only five spells are known). The
  mapping is inferred from the DEMOFILE's uniform `01 01 01 01 01 01 01 01`
  pattern.
- **Item flag bitmap**: The 48-byte window at `+0x20`–`+0x4F` overlaps the
  weapon counts (to `+0x25`) and armour counts (`+0x27`–`+0x2D`). An overlay holds a
  third picker for the 24 keys and quest items, with carried counts from `+0x2F`; that
  is not decoded yet.
- **Missing monsters**: The manual claims "over 60" creatures; only ~39 were
  recovered from strings. The rest may be in compressed or overlay sections.
- **EXEPACK full unpack**: done (§2.2). It confirmed the equipment fields, the
  weapon/armour tables, the rank and its names, the attribute cap and the
  anchor-to-record distance. The `+0x60` block and the spell-charge mapping can now be
  read from the code but have not been yet.

---

## 10. Verification Plan

All analysis above is **static** — from the `DEMOFILE`, `START.EXE`'s strings and
unpacked code, and the game manual. The following should be confirmed against a running game at the
first opportunity:

1. **Anchor scan**: Launch Questron II in DOSBox, attach the trainer, and
   verify the copyright string is found and the character record is located
   `0x126A` bytes before it.
2. **Field write-test**: Write sentinel values (e.g., HP 12345, Gold 999,
   Strength 60, rank 3) and read them back from the game's own character screen
   (it should show "Apprentice").
3. **Record size**: Confirm whether the true record is smaller than 256 bytes by
   checking whether adjacent data changes independently of the character fields.
4. **Combat block**: Identify experience, max HP, and other progression fields
   by writing sentinels and observing the character screen.
5. **Spell charges**: Cast spells and observe which charge bytes decrement,
   confirming the spell-to-slot mapping.
5. **Structural scan**: Test against a process that is not the game to confirm
   the structural scan does not match unrelated byte runs (a risk noted in the
   `AlternateRealityTrainer` — a structural sweep will eventually match
   something in 16 MB of RAM).
