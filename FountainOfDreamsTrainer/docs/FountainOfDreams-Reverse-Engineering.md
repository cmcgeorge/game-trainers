# Fountain of Dreams (1990) — Reverse-Engineering Notes

Live-memory layout and file format analysis of the 1990 Electronic Arts post-apocalyptic RPG **Fountain of Dreams**, as it runs under **DOSBox**. These notes back the `FountainOfDreamsTrainer`: everything below was recovered from static analysis of save files, the game's internal data files, and strings extracted from the packed executables.

**Note:** No live testing was performed. All addresses and offsets are based on static analysis of `DISK1` saves and the `KEH.EXE` engine.

---

## 1. Executable Analysis

Fountain of Dreams is built on a modified version of the *Wasteland* engine. It ships with two primary executables:

| File | Size on disk | Unpacked image (EXEPACK header) | Function |
|:---|:---:|:---:|:---|
| `FOD.EXE` | 19,515 bytes (~19 KB) | 1,777 paragraphs = 28,432 bytes | Character creation launcher and profession selector. |
| `KEH.EXE` | 78,403 bytes (~77 KB) | 7,437 paragraphs = 118,992 bytes | The main game engine. |

Both files are **EXEPACK-compressed** Microsoft C 1988 executables (no relocations in the MZ header, entry at `CS:0012`, the `RB` signature at `CS:0010`, "Packed file is corrupt" near the end). A standard backward EXEPACK decoder (fill/copy commands `B0`/`B2`, the low bit marking the last block) unpacks both completely; nothing is left in place. Unpacking is required before any static analysis of the code, string pools or data segments. In `KEH.EXE`, `DGROUP` is paragraph `0x1124` of the unpacked image (the startup code loads it into `SS`), and the live roster is at `DS:0xBF24`; in `FOD.EXE`, `DGROUP` is paragraph `0x04C3`. Code addresses below are offsets into the unpacked `KEH.EXE` image unless marked `FOD`.

---

## 2. Character Data & Roster

The roster occupies a block in memory (`DS:0xBF24`) and in the `DISK1` save file (from file offset `0x3A`) holding **5 character records** of 332 bytes. The party holds up to 5 members — the 3 characters created in `FOD.EXE` plus NPCs recruited with **H**ire (manual, "The Party & Recruitment"). The code agrees: the find-a-free-slot routine at `0x70F2` loops `i < 5` over `0xBF24 + i × 0x14C`, testing each name byte for zero, and the shipped `DISK1` holds three characters followed by two empty slots (name byte `0x00`, the rest a stale copy of the default character).

**Trainer limitation:** `PartyLocator` scans for a window of **3** records (`CharacterFormat.MaxSlots`), so it finds the first three roster slots; a fourth or fifth member is not located or edited.

### Locating the roster

The roster is a static global (`DS:0xBF24`), so a data-group anchor would work, but the trainer currently uses a **structural scan**, searching for a 3-record window where:
- Occupied slots pack from slot 0 (an empty slot never precedes an occupied one).
- At least one slot is occupied.
- Each occupied record passes a validity test:
    - A printable ASCII name starting with a letter (+0x00).
    - 7 attribute bytes in the range `1..35` (+0x18) — 35 is the game's ceiling, not 20.
    - MaxCON (+0x46) in `1..999`, rank (+0x4E) at most 99, profession (+0x48) in `0..6`.
    - Current CON is not checked: it is legitimately negative for the unconscious and the dead.

### Character Record Layout (332 bytes / 0x14C)

Every field below `0x24` is pinned to code in the unpacked executables as well as to `DISK1`. The three `DISK1` characters are Ojnab Bob (`0x3A`), Junior (`0x186`) and Ignatz Krebs (`0x2D2`).

| Offset | Size | Field | Notes / Evidence |
|:---:|:---:|:---|:---|
| `0x00` | 20 | **Name** | Null-terminated ASCII. Followed by variable-length quote text up to `0x13`. |
| `0x14` | 4 | **Cash** | uint32 LE. Confirmed `0`, `25`, `50` in test characters. |
| `0x18` | 1 | **ST** (Strength) | At most 20 at creation (ARCHTYPE `+0x20`); rank-up points raise attributes to 35 (ARCHTYPE `+0x2C`, checked at `0x7C60`). |
| `0x19` | 1 | **IQ** | Raises a skill ceiling. |
| `0x1A` | 1 | **DX** (Dexterity) | |
| `0x1B` | 1 | **WP** (Will Power) | |
| `0x1C` | 1 | **AP** (Aptitude) | "Mental flexibility" (manual); `HDSPCT` names it "Aptitude". Raises a skill ceiling. |
| `0x1D` | 1 | **CH** (Charisma) | |
| `0x1E` | 1 | **LK** (Luck) | |
| `0x23` | 1 | *(not CON)* | `FOD 0x0BE5` stores the profession's bonus points here during creation; in play the combat code stores the id of the weapon skill in use (`0x10` + Passive index, `0x14` Brawling; `0x352A`–`0x3583`). `DISK1`: 21, 21 (Blades — Junior's Meat Cleaver), 22 (Handgun — Ignatz's pistol). Never written by the trainer. |
| `0x24` | 16 | **Active skills** | One level byte per `HDSPCT` Active entry (ids 0–15). `KEH.EXE` reads `[record + i + 0x24]` (`0x14A4`). |
| `0x34` | 16 | **Passive skills** | One level byte per `HDSPCT` Passive entry (ids 16–31 in the trainer). `KEH.EXE` reads `[record + i + 0x34]` (`0x14FF`). |
| `0x44` | 2 | **Current CON** | **Signed** int16 LE. `FOD 0x0B72` sets it to MaxCON at creation; the sheet prints it as "Con" (`0xC739`); healing raises it a point at a time up to MaxCON (`0x11E2`–`0x11EE`); `0x90F6` derives the condition: 1+ OK, 0..−59 UNC/SER/CRT/COM in steps of 15, −60 or less DED. `DISK1`: −60 (Ojnab Bob is dead), 15, 17. (Earlier notes called this byte "AC".) |
| `0x46` | 2 | **MaxCON** | uint16 LE. `FOD 0x0B67` rolls it from ARCHTYPE `+0x70`/`+0x72`; each rank-up adds `random(ARCHTYPE +0x7C, +0x7D)`, capped at ARCHTYPE `+0x74` (999; `0x7D03`–`0x7D40`). `DISK1`: 25, 15, 17. |
| `0x48` | 1 | **Profession** | ARCHTYPE index 0–6. `FOD 0x0C37` stores the chosen profession; KEH multiplies it by 128 to reach the ARCHTYPE record (`0x7CC1`, `0x7DEA`). `DISK1`: 4 Mechanic, 5 Yuppie, 3 Hood — and each record's `+0x51` equals that profession's ARCHTYPE `+0x7B` (45, 35, 50), copied there at `FOD 0x0C43`. (Earlier notes put the profession at `0x1F`, which is 0 for all three.) |
| `0x4A` | 1 | **Readied weapon** | Inventory slot index, `0xFF` = none. Junior `4` (Meat Cleaver), Ignatz `0` (9mm Browning Pistol). |
| `0x4B` | 3 | **Worn armour** | Three inventory slot indices (helmet, vest, suit stack), `0xFF` = none. |
| `0x4E` | 1 | **Rank** (the level) | uint8, 1–99. The sheet prints "Rank: %u" from it (`0xC6C3`); rank-up increments it while below `0x63` (`0x7CFA`–`0x7D00`); `FOD 0x0211` sets 1. `DISK1`: 1, 2, 3. |
| `0x50` | 1 | **Sex** | 0 other, 1 male, 2 female. `byte & 3` indexes the pronoun tables "it/him/her" (`DS:0x53C`) and "its/his/her" (`DS:0x542`) (`0x3D12`, `0x7A44`); `FOD 0x0C49` defaults it to 1. `DISK1`: 1, 1, 1. (Earlier notes called this the level.) |
| `0x52` | 1 | **Item count** | uint8, 0–32. `6`, `7`, `8` for the three `DISK1` characters, who carry 6, 7 and 8 items. (Earlier notes read this as a uint16 "Rank"; that was wrong.) |
| `0x53` | 5 | **Mutation state** | `+0x53` a pending mutation (1-based), `+0x54` the bitmask of mutated body parts (`or [rec+0x54], 1<<(m−1)` at `0x7A0C`, which also lowers the matching attribute by 2 and CH by 1), `+0x55`/`+0x56` timing bytes. All 0 in `DISK1`. (Earlier notes read `0x54` as a uint32 experience, so "max experience" set every mutation bit.) |
| `0x5A` | 4 | **Experience** | uint32 LE, experience *toward the next rank*. Awards add to it ("%s gains %ld experience points.", `0x6811`–`0x684B`); at the threshold the rank-up code subtracts the threshold and loops (`0x7CE2`–`0x7D5B`). `FOD 0x0246` zeroes it. `DISK1`: 0, 0, 0. |
| `0x5E` | 4 | **Next-rank threshold** | uint32 LE. After each rank-up KEH stores `table[rank]` from `DS:0x0F06` (ranks 1–13: 1500, 1000, 1500, 4500, 6500, 9500, 11500, 23000, 32000, 44000, 57000, 89000, 119000) or 200,000 beyond that (`0x7BCC`–`0x7BE7`, `0x7D6A`). `FOD 0x0218` sets 1500. `DISK1`: 1500, 1000, 1500 — the table's entries for ranks 1, 2, 3. |
| `0x62` | 192 | **Inventory** | 32 slots × 6 bytes, packed: the first *item count* slots are in use. Byte 0 = item id (index into `GLOBALS`). (Earlier notes put 27 slots at `0x80`; that is slot 5 onward.) |

### Inventory

The inventory is a packed list, not a set of fixed slots, and the code is unambiguous about it:

- **Item lookup.** `mov al,0x18 / mul byte [record + slot*6 + 0x62] / add ax,[0xD1DA] / add ax,0x2A` (`0x0838`, `0x145C`, `0x1597`, `0x1F27`, …): the item byte times 24, plus the loaded `GLOBALS` buffer, plus `0x2A` — exactly the `GLOBALS` record layout (§5).
- **Adding.** `cmp byte [record+0x52],0x20 / jae full` refuses a 33rd item; the new 6-byte entry is copied to slot `[record+0x52]` and the count incremented (`0x1F19`–`0x1F63`; again at `0x813D`–`0x816D` and `0x9CA0`–`0x9CDE`).
- **Removing / replacing** (`0x1060D`, a far routine taking member, slot and new id): if the slot is the readied weapon (`+0x4A`) or one of the three worn pieces (`+0x4B..+0x4D`), that index becomes `0xFF`; indices above a removed slot drop by one. Removal (`id = 0xFF`) then decrements the count and shifts every later slot down one; the vacated last slot is *not* cleared. Replacement writes the new id and zeroes bytes 2–3 of the slot.

Decoded through `GLOBALS`, the shipped characters carry their starting kits: Ojnab Bob — .22 Handgun, two .22 Clips, Machete, Leather Vest, Canteen; Junior — .22 Handgun, three .22 Clips, Meat Cleaver (readied), Leather Cap (worn), Canteen; Ignatz Krebs — 9mm Browning Pistol (readied), four 9mm Clips (13), Cane Knife, Leather Vest (worn), Canteen. A loaded handgun's slot carries a further byte (`9` for the .22s, `11` for the 9mm) at slot offset 2, which may be the rounds loaded; that is unconfirmed.

---

## 3. The ARCHTYPE File (Profession Templates)

The `ARCHTYPE` file (2632 bytes) defines the starting stats for the game's professions. It consists of an 8-byte header followed by 7 records of 128 bytes each.

| Profession | Type | CON Range | Primary Attributes / Skills |
|:---|:---:|:---:|:---|
| **Survivalist** | Player | 20-25 | Pharmacy, Mechanics, Stealth, Handgun, Gunsmith |
| **Vigilante** | Player | 20-25 | Demolition, Brawling, Handgun, Gunsmith |
| **Medic** | Player | 15-20 | Medic (L2), Perception, Blades |
| **Hood** | Player | 15-25 | Lockpick (L2), Stealth, Handgun |
| **Mechanic** | Player | 15-25 | Bomb/Alarm Disarm, Mechanic, Demolition, Brawling |
| **Yuppie** | NPC | 10-20 | |
| **Clown** | NPC | 1-20 | |

**Record structure (+0x08 start):**
- `+0x00`: Name (NUL-terminated)
- `+0x14`: Attributes (7 bytes: ST, IQ, DX, WP, AP, CH, LK)
- `+0x20`: Seven bytes of 20 — the creation-time attribute cap ("no Attribute can exceed 20 at the beginning")
- `+0x2C`: Seven bytes of 35 — the attribute ceiling: spending a rank-up point is refused once an attribute reaches it (`0x7C5E`–`0x7C6D`, "You have attained the highest level for that attribute")
- `+0x33`: Bonus attribute points (21, 28, 20, 20, 21 — the manual's figures); copied to record `+0x23` at creation
- `+0x38`: 16 Active skill levels and `+0x48`: 16 Passive skill levels, both in `HDSPCT` order; `FOD 0x0BED`–`0x0C28` copies them to record `+0x24`/`+0x34`. Decoded at those offsets, all five professions' skills are exactly the manual's (an earlier reading of the Passive bytes by hand-counting went wrong).
- `+0x58`: "Attacks" string followed by combat data
- `+0x70`: CON Min/Max (two uint16 LE), rolled for MaxCON at creation
- `+0x74`: MaxCON cap, uint16 (999 for all seven)
- `+0x7A`: Base AC, used when nothing is worn (0 for all but the Clown's 1)
- `+0x7B`: Copied to record `+0x51` (meaning unknown)
- `+0x7C`/`+0x7D`: MaxCON gained per rank, a random value in this range

---

## 4. Skills and Attributes

The attribute order was confirmed by strings in `FOD.EXE`: `ST, IQ, DX, WP, AP, CH, LK`. The full names come from the attribute table in `HDSPCT` (24-byte records from file offset `0x06`): **Strength, IQ, Dexterity, Will Power, Aptitude, Charisma, Luck**. AP is **Aptitude** ("mental flexibility" in the manual), not Appeal or Perception.

The manual contradicts itself on which of IQ and AP governs which skill list: its attribute chapter says IQ caps Passive skills and AP caps Active skills (one extra level per point above 15); its skills chapter says Active skills rise with IQ and Passive skills with AP.

### The skill table (`HDSPCT`)

`HDSPCT` (1,180 bytes), which both `FOD.EXE` and `KEH.EXE` load, begins with three words — 7, 16, 16 — the number of attributes, Active entries and Passive entries. The 32 skill records (22 bytes: a 20-byte name and a word) start at file offset `0x126`. A leading `*` marks a mutation (both executables test a name's first byte for `*`). A trailing `!!` marks entries the manual never describes, plus Electronics and Corruption, which it does. A character's level in entry *i* is the byte at record `+0x24 + i`.

| Id | Active list (`+0x24`) | Id | Passive list (`+0x34`) |
|:---:|:---|:---:|:---|
| 0 | Medic | 16 | Perception |
| 1 | Lockpick | 17 | Stealth |
| 2 | Forgery!! | 18 | Languages |
| 3 | Climb | 19 | Demolitions |
| 4 | Pharmacy | 20 | Brawling (manual: Hand to Hand) |
| 5 | Bomb/Alarm Disarm | 21 | Blades |
| 6 | Mechanics | 22 | Handgun |
| 7 | Electronics!! (the manual does list it) | 23 | Rifle (manual: Single Fire Rifle) |
| 8 | Cryptography!! | 24 | Auto Weapon (manual: Automatic Weapon) |
| 9 | Pickpocket!! | 25 | Boating!! |
| 10 | FODDY FOD (placeholder) | 26 | Gunsmith |
| 11 | Doctor | 27 | Swim |
| 12 | \*Chameleon (mutation) | 28 | Evasion |
| 13 | \*Shriek (mutation) | 29 | Gambling!! |
| 14 | \*Stun (mutation) | 30 | \*Mutant Recog!! (mutation) |
| 15 | \*Corruption!! (mutation; in the manual) | 31 | \*Camouflage (mutation) |

The manual's 8 **Active** skills are Medic, Lockpick, Climb, Pharmacy, Bomb/Alarm Disarm, Mechanic(s), Electronics and Doctor. Its 12 **Passive** skills are Gunsmith, Perception, Stealth, Language(s), Demolitions, Hand to Hand (Brawling), Blades, Handgun, Single Fire Rifle, Automatic Weapon, Swim and Evasion — **Brawling and Handgun are Passive**, as both the manual and the table put them. The manual's "Paralytic Touch" mutation has no `HDSPCT` entry.

Confirmation: the shipped `DISK1`'s default character (`FOD.EXE`'s "Ojnab Bob", Mechanic attributes) has exactly Bomb/Alarm Disarm and Mechanics at `+0x29`/`+0x2A` and Demolitions and Brawling at `+0x37`/`+0x38` — the manual's Mechanic starting skills.

---

## 5. Data Files and Strings

Analysis of the game's data files recovered the following reference catalogs:

- **GLOBALS** (2,874 bytes): the item table. A word at file offset `0x28` gives the count, **118**, and 118 records of 24 bytes follow from `0x2A`: a 20-byte NUL-padded name, a type byte (`0xC1` weapon, `0xC2` body suit, `0xC6` vest, `0xCA` headgear, `0xC4` liquor, `0xC8` Healing Water, `0xDC` faction token, `0xC0` anything else), a parameter byte (the `WEAPONS` entry for a weapon — 0..23, one each, matching the `WEAPONS` file's count word of 24 — the armour class for armour, the faction for a token) and two further bytes. The record index is the item id stored in inventory slots; id 0 is a "Null Item" placeholder. The armour classes match the manual's table except the Kevlar Suit (manual 4, data 5). The trainer's `ItemBook` is a straight transcription, and `FormatCheck` compares it with the file record for record.
- **HDSPCT** (1,180 bytes): the attribute and skill name table (§4), followed by the affliction names (Poisoned, Irradiated, Rabid, Envenomed).
- **WEAPONS**: Contains attack verbs (e.g., "hits", "slashes").
- **SERVICES**: List of 24 medical and training services available at Doc Marino's, Doc Brewhoe's, and DeMedici's.
- **KEH.EXE Strings**: Display format strings at `0x10DD0` in the image confirm the encoding of cash (`%lu`), Rank (`%u`), and attributes (`%3s%2u`). The character sheet (`0xC68D`) prints, in order, the name, `Rank: %u` from `+0x4E`, the condition, ` Con: %3u  MaxCon:  %3u` from `+0x44`/`+0x46` (or the condition word from `DS:0x00CE` — OK, UNC, SER, CRT, COM, DED — when CON is below 1), and `  AC: %3u`.
- **Armour class is computed, not stored** (`0x7D9B`): the sum of `GLOBALS` byte 21 (the AC) over the up to three worn slots (`+0x4B`–`+0x4D`), or, when that is 0, the profession's base AC (ARCHTYPE `+0x7A`). `DISK1`: 0 (Ojnab wears nothing), 1 (Junior's Leather Cap), 1 (Ignatz's Leather Vest).

---

## 6. Trainer Implications

- **Structural Scanning:** Since `KEH.EXE` is packed and the BSS layout is not fully mapped, the structural scan is the only reliable way to find the roster.
- **Read-Validate-Write:** The trainer uses the 332-byte record size to ensure writes only touch valid character slots.
- **Calculated Fields:** Armour class and condition are derived by the game (above), so the trainer displays them and never writes them. It writes current CON (`+0x44`, two bytes), MaxCON, rank, experience (`+0x5A`) and the threshold (`+0x5E`) directly; it never writes `+0x23` or the mutation bytes `+0x53`–`+0x57`.
- **Save Editing:** `DISK1` (3,776 bytes) is a `0x3A`-byte header, the five 332-byte roster slots (`0x3A`–`0x6B5`), then game state, so the same record logic would apply to it. The trainer has no save editor.
