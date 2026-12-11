# Fountain of Dreams (1990) — Reverse-Engineering Notes

Live-memory layout and file format analysis of the 1990 Electronic Arts post-apocalyptic RPG **Fountain of Dreams**, as it runs under **DOSBox**. These notes back the `FountainOfDreamsTrainer`: everything below was recovered from static analysis of save files, the game's internal data files, and strings extracted from the packed executables.

**Note:** No live testing was performed. All addresses and offsets are based on static analysis of `DISK1` saves and the unpacked `KEH.EXE`/`FOD.EXE`. That includes the data-group locator (§2): it is pinned to the executables' own instructions and exercised against the real unpacked image in a synthetic guest, but it has never been run against a live DOSBox.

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

**Empty slots and order.** A slot is free when its name byte is 0 — the game's own test (`0x7110`, `cmp byte [bx+0xBF24],0`). The rest of a free slot keeps stale data. Occupied slots are **not packed**: "Store a member" frees the slot in place (the far routine at `0x1045A` writes the 0 at `0x1047D`, decrements the count and shifts the marching order), and the next recruit or retrieved member takes the *first* free slot (`0x70F2`). Which slots are in the party, and in what order, is the marching order in front of the roster (§2.1). Earlier versions of the trainer assumed packing and scanned a 3-slot window, so a fourth or fifth member was never shown, and a gap left by storing a member made it show only the members after the gap.

### 2.1 The save block, the party money and the marching order

`DISK1`..`DISK4` are each a verbatim image of one 0xEC0-byte block at `DS:0xBEEA`: the loader reads the file straight into it (`0x01E3`–`0x01F1`, `mov ax,0xBEEA` / `mov ax,0xEC0`) and the saver writes it straight back (`0x882D`–`0x8870`). The startup code zeroes `DS:0xBE8C`–`0xDDF0` (`0xE6EE`), so the whole block is BSS. Its fields, by `DS:` offset (file offset = `DS` − `0xBEEA`):

| `DS:` | File | Size | Field | Evidence |
|:---:|:---:|:---:|:---|:---|
| `0xBEEA` | `0x00` | 4 | Save sequence number | The loader opens every `DISK` file and keeps the highest (`0x01BE`–`0x033A`); the saver stores a running counter here (`0x883C`–`0x8850`). `DISK1`: 1, the others 0. |
| `0xBEF8` | `0x0E` | 4 | **Party money** (uint32) | See below. `DISK1`: 175; `DISK2`–`DISK4` (fresh games): 100. |
| `0xBF1B` | `0x31` | 1 | **Party count** | Incremented on recruiting (`0xD888`) and retrieving (`0x7246`), decremented on storing (`0x10480`); "There is no room in the party." at 5 (`0xD719`). `DISK1`: 3. |
| `0xBF1C` | `0x32` | 5 | **Marching order** | Roster slot numbers, leader first; the first *count* are live. `DISK1`: 0, 1, 2. The **R**eorder command (manual, "Character Roster Options"; `0xD2F9`) zeroes the count while the player picks the new order (`0xD33D`) and rebuilds it one pick at a time. |
| `0xBF24` | `0x3A` | 5 × 332 | **Roster** | The record layout below. |
| `0xC5A0` | `0x6B6` | 256 | **Per-person flags** | Indexed by record `+0x49`: bit 0 in the party (set on joining, `0xD895`; cleared on storing, `0x10475`), bit 1 dead (set, for example, when the stat-setting routine drives CON to −60, `0x959F`). `DISK1`: flags 40, 41 and 250 have bit 0; 250 (Ojnab Bob) also bit 1. |

Outside the block, `DS:0xDAE8` holds five near pointers to the members' records in marching order — entry *k* is `0xBF24 + order[k] × 0x14C` (built after a load at `0x0391`–`0x03A4`, and kept by every roster change). A save file never carries it; only the running game does.

**Money is one party-wide pool, not per character.** The uint32 at `DS:0xBEF8` is the only money the game shows or spends: the status screen prints `Cash: $%lu` from it (`0xD2A0`, string `DS:0x1788`); a shop greets the buyer by name but prints the pool (`"%s, you have $%lu"`, `0xB4AB`, string `DS:0x1200`), checks a price against it (`0xB6DD`) and subtracts it (`0xB7BF`); selling adds to it (`0xB9BD`), so does picking up Dollars (`0x80C6`, a 16-bit amount), and services subtract from it (`0xBEC5`). The game's own stat-setting routine (`0x94C2`, case 7 at `0x9665`) clamps a new value to 0..`0xF423F` (999,999). `FOD.EXE` starts a new game at $100 (`0x0298`, `mov word [0x232C],0x64` — its own copy of the block is at `DS:0x231E`).

The record's `+0x14` is **not** a balance. It is the purse an NPC brings: recruiting (`0xD712`) copies the NPC's first 0x54 bytes into a free slot and adds that word pair to the pool (`0xD87A`–`0xD884`). Nothing else reads it, and characters made in `FOD.EXE` carry 0. `DISK1` shows the arithmetic: $100 (new game) + 25 (Junior) + 50 (Ignatz Krebs) = **175**, the saved pool. Retrieving a stored member (`0x71AE`) does not credit it again. Earlier versions of the trainer edited `+0x14` as "Cash", which changed nothing the game shows; the trainer now edits the pool and only displays the purse.

### Locating the roster

The roster is a static global, so the trainer finds `KEH.EXE`'s **data group** rather than the records' shape (`GameLocator`, `PartyLayout`):

1. Sweep the emulator for the disk-error prompt `Please close the door on the disk drive.\r\r<space bar> when ready.` (`DS:0xB97F`); subtract the offset to get `DGROUP:0000`.
2. Believe the candidate only when at least **two** of four further literals sit at their own offsets: `\rYou see miles of impassable ocean…` (`DS:0xA834`, the message table scanned at `0xE382`), the storage menu `What do you wish?…1. Retrieve a member…` (`DS:0x0C69`, `0x7181`), `%s, you have $%lu` (`DS:0x1200`) and `Cash: $%lu` (`DS:0x1788`). Each of the five occurs exactly once in the unpacked image. They come from three different stretches of the data group on purpose: `KEH.EXE` on disk is only run-length packed, so the strings survive verbatim in it, but the zero runs between the stretches are compressed — a copy of the packed file lines the anchor up with none of the validators.
3. Read the five slots at `DS:0xBF24` and the money at `DS:0xBEF8`. Every slot must be empty (name byte 0) or pass the record test (a printable name starting with a letter, seven attributes in `1..35`, MaxCON `1..999`, rank ≤ 99, profession `0..6`; current CON and sex are not checked). The count, marching order and member pointers are checked and reported but not required, because the reorder command passes through states where they disagree. An all-empty roster means the game is running with no party loaded yet; the trainer says so rather than falling back.

Every write — a record field or the money — re-reads the anchor first, and a record write also checks that its slot still holds a character with the same person id (`+0x49`), so a member stored and replaced since the scan is never written to. The poll loop re-reads the party state each tick and re-resolves the members (without a sweep) when someone joins, leaves or the order changes.

**Fallback.** Only when no data group is found at all (for instance a guest OS that pages the DOS program's memory, so the 64 KB data group is not one contiguous run in the emulator) does a **structural scan** run, labelled as such. It accepts a five-slot window only if the save header in front of it agrees with it (count = occupied slots, marching order lists exactly those slots). That rejects the "Store a member" list — up to three packed 332-byte records in the current area's far buffer (`[DS:0x1A2E]` + 0x20, count at +0x1E, max 3 at `0x72CD`, copied at `0x7349`) — which has no such header. A copy of a save file (say, in the emulator's own file buffers) *does* carry the header, so a window whose member pointer table also agrees is preferred and called live; any other match is labelled as possibly a copy, where edits change nothing.

### Character Record Layout (332 bytes / 0x14C)

Every field below `0x24` is pinned to code in the unpacked executables as well as to `DISK1`. The three `DISK1` characters are Ojnab Bob (`0x3A`), Junior (`0x186`) and Ignatz Krebs (`0x2D2`).

| Offset | Size | Field | Notes / Evidence |
|:---:|:---:|:---|:---|
| `0x00` | 20 | **Name** | Null-terminated ASCII. Followed by variable-length quote text up to `0x13`. |
| `0x14` | 4 | **Joining purse** | uint32 LE — *not* spendable money (§2.1). Recruiting an NPC adds it to the party pool at `DS:0xBEF8` (`0xD87A`–`0xD884`); nothing reads it afterwards. `DISK1`: 0 (Ojnab Bob, created), 25 (Junior), 50 (Ignatz Krebs). |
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
| `0x49` | 1 | **Person id** | Index into the per-person flags at `DS:0xC5A0` (join `0xD88F`–`0xD895`, store `0x10470`–`0x10475`). An NPC brings its own id; `FOD.EXE` gives created character *i* the id `0xFA + i` (`sub al,6` / `mov [bx+0x23A1],al`, `FOD 0x0401`–`0x0406`). `DISK1`: 250, 41, 40 — so Junior and Ignatz Krebs are recruited NPCs, as their purses and the quote text after their names also show. |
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
- **KEH.EXE Strings**: Display format strings at `0x10DD0` in the image confirm the encoding of the party money (`Cash: $%lu`, §2.1), Rank (`%u`), and attributes (`%3s%2u`). The character sheet (`0xC68D`) prints, in order, the name, `Rank: %u` from `+0x4E`, the condition, ` Con: %3u  MaxCon:  %3u` from `+0x44`/`+0x46` (or the condition word from `DS:0x00CE` — OK, UNC, SER, CRT, COM, DED — when CON is below 1), and `  AC: %3u`.
- **Armour class is computed, not stored** (`0x7D9B`): the sum of `GLOBALS` byte 21 (the AC) over the up to three worn slots (`+0x4B`–`+0x4D`), or, when that is 0, the profession's base AC (ARCHTYPE `+0x7A`). `DISK1`: 0 (Ojnab wears nothing), 1 (Junior's Leather Cap), 1 (Ignatz's Leather Vest).

---

## 6. Trainer Implications

- **Data-group anchor:** The trainer finds `KEH.EXE`'s data group by its literals and reads the party at fixed `DS:` offsets (§2, "Locating the roster"); the structural scan survives only as a labelled fallback.
- **Read-Validate-Write:** Every write re-reads the anchor and, for a record, checks the slot still holds the same person (`+0x49`) immediately before writing, and touches only the bytes of the field edited.
- **Money:** The trainer edits (and can freeze or max) the party pool at `DS:0xBEF8`, clamped to the game's own 0..999,999. The record's `+0x14` purse is displayed, not edited.
- **Calculated Fields:** Armour class and condition are derived by the game (above), so the trainer displays them and never writes them. It writes current CON (`+0x44`, two bytes), MaxCON, rank, experience (`+0x5A`) and the threshold (`+0x5E`) directly; it never writes `+0x23` or the mutation bytes `+0x53`–`+0x57`.
- **Save Editing:** `DISK1` (3,776 bytes) is a verbatim image of the `DS:0xBEEA` block (§2.1): a `0x3A`-byte header (party money at `0x0E`, count at `0x31`, marching order at `0x32`), the five 332-byte roster slots (`0x3A`–`0x6B5`), then the per-person flags and other game state, so the same record logic would apply to it. The trainer has no save editor.
