# Civilization II Multiplayer Gold Edition — reverse-engineering notes

What was established about `civ2.exe`, how, and how sure each part is. Confidence markers used
throughout:

- **[Confirmed]** — written into the running game and seen on its own screens, or changed by one of the
  game's own actions and diffed.
- **[Observed]** — read out of a live game and consistent with what the screen showed.
- **[Reported]** — from the community's published notes on the format; not exercised here.

---

## 1. The target

| | |
| --- | --- |
| Game | Sid Meier's Civilization II Multiplayer Gold Edition (MicroProse, 1998) |
| Executable | `civ2.exe`, 1,970,688 bytes, SHA-256 `F5196E31A6BC1331E503064B38FEAFC1353141735650079D90F95079EDB04C40` |
| Build | `5.2.5f Multiplayer 16-November-98` — the string at VA `0x005B2DAC`, shown in the title of the game's own Game Options dialog |
| PE timestamp | `0x365099B4` (1998-11-16 21:31:32 UTC) |
| Image | 32-bit x86, image base `0x00400000`, `SizeOfImage` `0x265000`, `DllCharacteristics` 0 — **no ASLR** |

Sections:

| Name | VA | Virtual size | Raw size | |
| --- | --- | --- | --- | --- |
| `.text` | `0x00401000` | `0x1A64A4` | `0x1A6600` | code |
| `ASMGRAF` | `0x005A8000` | `0x903` | `0xA00` | hand-written blitters |
| `.rdata` | `0x005A9000` | `0x6690` | `0x6800` | |
| `.data` | `0x005B0000` | `0x934B8` | `0x13C00` | 79 KB initialised, the rest zero-fill — every table of interest is in here |
| `.idata` | `0x00644000` | `0x2336` | `0x2400` | 327 imports |
| `.rsrc` | `0x00647000` | `0x4084` | `0x4200` | |
| `.reloc` | `0x0064C000` | `0x18E20` | `0x19000` | present, but the image is never rebased |

It is an **unoptimised** Microsoft C++ build: every function has a full `push ebp / mov ebp,esp` frame,
locals live on the stack, and branches are chains of `jmp`s. The heap is the **debug** C runtime's —
allocations carry the `0xFDFDFDFD` guard words either side. A source path survives in the data,
`D:\Ss\Franklinton\startup multiplayer.cpp`. None of that matters to the trainer except one thing: code
this literal has stable, recognisable instruction sequences, which §6 uses.

The disc also carries `Civ2Map.exe` (the map editor, 2,449,408 bytes), `XDaemon.dll` (network play) and
the art and sound DLLs. Only `civ2.exe` is the trainer's business.

---

## 2. Getting it installed and running

The supplied media was a BIN/CUE image: one `MODE1/2352` data track of 200,674 sectors, then eleven audio
tracks (the music). The data track becomes an ISO by keeping the 2,048 user bytes at offset 16 of each
2,352-byte sector; all 200,674 sectors carried a valid sync pattern and mode byte.

### 2.1 The installer

`SETUP.EXE` is a **16-bit** (NE) InstallShield 5 launcher, so it does not start on 64-bit Windows. The
payload is `data1.cab`, an InstallShield 5 cabinet with its header in the `.cab` itself (no `.hdr`):

- common header: `'ISc('`, version `0x01005100` (major 5), cabinet descriptor at `0x200`;
- descriptor: file-table offset at `+0x0C`, directory count (70) at `+0x1C`, file count (959) at `+0x28`;
- the file table is `directories + files` 32-bit offsets, each relative to the table;
- a file descriptor is 42 bytes: name offset, directory index, 16-bit flags (`4` = compressed,
  `8` = invalid), expanded size, compressed size, 20 bytes, data offset;
- compressed data is a run of `[uint16 length][raw deflate block]`.

954 of the 959 records are files (five are invalid placeholders); all 954 expanded to exactly their
declared sizes. The installer's script (`setup.ins`) writes only `DefaultLanguage`, `CD Path` and
`Game Path` under `HKLM\Software\MicroProse Software\Civilization II Multiplayer Gold Edition`, and
`civ2.exe` reads only `DefaultLanguage`, falling back to English — so a file copy is a complete install.
Install somewhere writable: the game keeps its saves and `CIV2.DAT` beside the executable.

### 2.2 The disc check

`0x00515B10` takes a relative path, and for up to two passes calls `0x00515C3F`, which:

1. gets the drive bitmap and strings (`GetLogicalDrives`, `GetLogicalDriveStringsA`);
2. for each drive, `GetDriveTypeA(root) == 5` (`DRIVE_CDROM`), or it is skipped;
3. builds `root + path` and calls `OpenFile(…, OF_EXIST)`;
4. on success stores the drive letter at `0x006201A0`.

If no drive qualifies it raises the `CDROMNOTFOUND2` dialog (*Repeat Search* / *Cancel*) and, on Cancel,
returns 0. The start-up caller at `0x00533680` passes `"civ2\civ2.exe"` and **abandons start-up on 0**,
so the game does not run without the disc. A second caller at `0x004559EB` runs before the victory
video. The videos are read from the same drive (`civ2\video\…`, `civ2\kings\…`).

The trainer has nothing to do with this; the honest way round it is to mount the disc image, which
Windows reports as a CD-ROM drive. An ISO carries no audio tracks, so there is no CD music that way.

### 2.3 The 64-bit edit-box fault

With the disc mounted the game starts — and dies the first time a text box opens (*Please Enter Your
Name*). Windows logs an access violation, `0xC0000005` at `civ2.exe+0x818F`, then `0xC000041D`
(unhandled exception in a user callback).

`0x0040818F` is `mov eax,[eax+8]` in a three-instruction getter: it was called with a bad `this`. The
caller is the game's edit-control window procedure, and the cause is a mismatch between where a pointer
is stored and where it is read back.

**Creation**, `0x00572270`. The game superclasses the system `EDIT` control as `MSEditBoxClass`:

```
005723AD  call CreateWindowExA            ; a scratch EDIT window
005723BC  call GetWindowLongA(hwnd, -4)   ; its window procedure      -> [0x6414CC]
005723E3  call GetClassLongA(hwnd, -18)   ; GCL_CBWNDEXTRA             -> [0x6414C8]
005723F3  add  eax, 8                     ; new class: that many extra bytes, plus eight
00572431  call RegisterClassA             ; "MSEditBoxClass"
...
005724F1  call SetWindowLongA(hwnd, -4, 0x572531)               ; subclass
00572507  call SetWindowLongA(hwnd, [0x6414C8],     origProc)   ; extra + 0
0057251E  call SetWindowLongA(hwnd, [0x6414C8] + 4, this)       ; extra + 4
```

**Use**, `0x00572531`:

```
0057253A  push 0Ah                        ; <-- hard-coded
00572540  call GetWindowLongA             ; this
0057254F  call GetClassLongA(hwnd, -18)
00572555  sub  eax, 8
00572563  call GetWindowLongA             ; origProc, at (extra + 8) - 8 — computed, correct
```

The original procedure is fetched from a computed offset. The object pointer is fetched from a literal
10, which is `extra + 4` only when the `EDIT` class has **6** extra bytes — true of 32-bit Windows. In a
32-bit process on 64-bit Windows the class has **8**, so the pointer is written at 12 and read from 10:
two bytes of one value and two of the other.

**Fix:** `push 0Ah` → `push 0Ch`. One byte, file offset `0x17193B` (`0A` → `0C`). `Civ2Map.exe` contains
the same routine; the byte is at file offset `0x1C958B`. The byte is an 8-bit immediate, not an
address, so the image's relocation table has nothing to say about it. After the change the name dialog
and the city-name dialog both work (`Civ2Map.exe` was patched on the strength of the identical code
and was not run).

This is a fix to the *game*, applied when installing it. The trainer never writes to code, and the
harness only reports which of the two bytes an installed copy has.

---

## 3. The method: a save is the memory

Civilization II writes its structures to disk without transforming them, so a save file is a map of the
process. The procedure:

1. Start a game, save it, and leave the game where it is.
2. Slide a 16-byte window along the save and look each one up in the module's `.data`; merge hits that
   share one file-to-memory delta.
3. Where a run appears, test the whole section.

On the first save that gave three long runs straight away, and then, section by section:

| Save offset | Length | Memory | Differing bytes |
| --- | --- | --- | --- |
| 12 | 330 | `0x005DA708` | 0 |
| 342 | 1,936 | `0x005D0918` | 0 |
| 2,278 | 11,424 | `0x005D12C0` | 0 |
| 13,702 | 14 | `0x0062E660` | 0 |
| 13,716 … | 7 × area | heap, via `0x005BEA5C`… | 0 (each of the seven) |
| + 7 × area | 6 × area | heap, via `0x005BEA30` | 0 |
| after the locator map | 1,024 | `0x005EAD50` | 0 |
| then | 32 × units | `0x005DAD10` | 0 |
| then | 88 × cities | `0x005D3F60` | 0 |

Nothing in the format is derived, packed or checksummed. That is why one offset table
(`Civ2Layout`) serves the live editor and the save editor, and why the harness can assert that the same
edits through either leave identical bytes.

The record sizes are pinned independently of the save by adjacency: the name records end exactly where
the improvement table starts, which ends exactly where the civilization records start, which end exactly
where the city array starts.

---

## 4. Memory model

All addresses are for this build; the trainer stores them as `VA − 0x400000`.

### 4.1 Static addresses

| Address | What | Size |
| --- | --- | --- |
| `0x005B23C0` | advance table | 100 × 16 |
| `0x005BEA30` | pointer to the terrain block | 4 |
| `0x005BEA58` | eight pointers to the per-civ map views (slot 0 null) | 8 × 4 |
| `0x005BEA78` | pointer to the locator map | 4 |
| `0x005C5308` | pointer to the string pool | 4 |
| `0x005CFDD8` | unit type table | 62 × 20 |
| `0x005D05C0` | government name indices | 7 × 4 |
| `0x005D0918` | tribe-name records | 8 × 242 |
| `0x005D10A8` | improvement table | 67 × 8 |
| `0x005D12C0` | civilization records | 8 × 1,428 |
| `0x005D3F60` | city array | 256 × 88 |
| `0x005DA118` | leader table | 21 × 48 |
| `0x005DA708` | game header | 330 |
| `0x005DAD10` | unit array | 2,048 × 32 |
| `0x0062E660` | map header | 14 |

The government table deserves a note. It was first taken as `0x005D05C8`: a search printed the eight
bytes *before* the match and the offset was read off the wrong end. Every other check still passed. The
trainer's first live run showed every civilization under "Communism" while the game was in Despotism —
the table read two entries late. The address is `0x005D05C0`, and the seven names it yields were checked
against the pool: Anarchy, Despotism, Monarchy, Communism, Fundamentalism, Republic, Democracy.

### 4.2 Game header (330 bytes; save offset = 12 + field)

| Offset | Type | Field | |
| --- | --- | --- | --- |
| `0x03` bit `0x80` | flag | cheat menu enabled | [Confirmed] — set and cleared by Ctrl+K |
| `0x08` bit `0x10` | flag | cheat mode has been used | [Confirmed] — set by the first Ctrl+K, **not** cleared by the second |
| `0x10` | uint16 | turn | [Confirmed] |
| `0x12` | int16 | year (negative = B.C.) | [Confirmed] |
| `0x16` | int16 | slot of the unit awaiting orders | [Observed] |
| `0x1B` | byte | human player's civ | [Confirmed] |
| `0x1F` | byte | reveal map | [Confirmed] — §5.3 |
| `0x20` | byte | difficulty, 0 Chieftain … 5 Deity | [Observed] |
| `0x21` | byte | barbarian activity | [Observed] |
| `0x22` | byte | civs alive, bit per civ | [Observed] |
| `0x23` | byte | human players, bit per civ | [Confirmed] |
| `0x2E` | uint16 | unit slots in use | [Confirmed] |
| `0x30` | uint16 | city slots in use | [Confirmed] |
| `0x36` | byte × 100 | per advance: first civ to discover it | [Reported] — all zero in the games examined |
| `0x9A` | byte × 100 | per advance: bit per civ that knows it | [Confirmed] — §5.2 |
| `0xFE` | int16 × 28 | per wonder: city slot, −1 unbuilt | [Confirmed] |

### 4.3 Names and leaders

A **tribe-name record** is 242 bytes: a 16-bit word, then the leader's name, the tribe's plural name and
its adjective as 24-byte fields at `+2`, `+26` and `+50`, then titles. Only the human's record is filled
in (the name typed at the start); a computer civilization's is all zeros and its names come from the
leader table instead.

A **leader record** is 48 bytes. `+0x0C` is the string-pool index of the tribe's plural name ("Romans"),
`+0x0E` the adjective, `+0x10`/`+0x12` the male and female leader names, and the title pairs follow. A
civilization record's `+0x06` is its index into this table: in the test game slots 1–7 held 0, 15, 2,
17, 4, 19, 20 and the game's own *Pick A Player* list read Roman, Japanese, German, Spanish, American,
Carthaginian, Sioux.

### 4.4 Civilization record (1,428 bytes)

| Offset | Type | Field | |
| --- | --- | --- | --- |
| `0x02` | int32 | treasury | [Confirmed] — 50 → 12,345 on the status panel; capped at 30,000 by the game at end of turn |
| `0x06` | uint16 | leader table index | [Observed] |
| `0x08` | int16 | research points banked | [Confirmed] |
| `0x0A` | int16 | advance being researched, −1 none | [Confirmed] |
| `0x10` | byte | advances acquired | [Confirmed] — §5.2 |
| `0x13` | byte | science rate, tenths | [Confirmed] |
| `0x14` | byte | tax rate, tenths | [Confirmed] |
| `0x15` | byte | government | [Confirmed] — written 2, the advisor's banner read "Kingdom of the Romans" |
| `0x20` | uint32 × 8 | treaties | [Reported] |
| `0x40` | byte × 8 | attitudes | [Reported] |
| `0x58` | 13 bytes | advances known, one bit each | [Confirmed] |
| `0x74` | byte × 100 | per advance: `0xFF` unknown, else acquired | [Confirmed] |
| `0xD8` | byte × 62 | units in service, per type | [Observed] |

Luxury is not stored: it is ten minus tax minus science.

### 4.5 City record (88 bytes)

| Offset | Type | Field | |
| --- | --- | --- | --- |
| `0x00`, `0x02` | int16 | x, y | [Confirmed] |
| `0x08` | byte | owner | [Confirmed] |
| `0x09` | byte | size | [Confirmed] — 1 → 5 drew five citizens and "150,000" |
| `0x1A` | int16 | food box | [Confirmed] |
| `0x1C` | int16 | shield box | [Confirmed] |
| `0x20` | char × 16 | name | [Confirmed] — renamed in a save, read back by the game |
| `0x30` | uint32 | squares being worked | [Observed] |
| `0x34` | 5 bytes | buildings, bit *n* = improvement *n* | [Confirmed] |
| `0x39` | int8 | building: unit type ≥ 0, or −improvement | [Confirmed] — −6 showed "Library" |
| `0x4A`, `0x4C`, `0x4E` | int16 | science, tax, trade as last computed | [Observed] |
| `0x50`, `0x51` | byte | food and shields per turn | [Observed] |
| `0x54` | int32 | serial number; 0 = no city | [Observed] |

Wonders are **not** in a city's building bits. Each stands in one city and the header's table at `0xFE`
says which.

### 4.6 Unit record (32 bytes)

| Offset | Type | Field | |
| --- | --- | --- | --- |
| `0x00`, `0x02` | int16 | x, y | [Confirmed] |
| `0x04` | uint16 | attributes; `0x2000` = veteran | [Confirmed] |
| `0x06` | byte | type | [Confirmed] |
| `0x07` | byte | owner | [Confirmed] |
| `0x08` | byte | movement **spent**, in thirds | [Confirmed] |
| `0x0A` | byte | hit points **lost** | [Confirmed] |
| `0x0B` | byte | last direction moved | [Observed] |
| `0x0F` | int8 | orders: −1 none, 1 fortifying, 2 fortified, 3 sleeping | [Observed] |
| `0x10` | byte | home city slot, `0xFF` none | [Observed] |
| `0x16`, `0x18` | int16 | neighbours in the stack on this square | [Observed] |
| `0x1A` | int32 | serial number; 0 = dead | [Confirmed] |

A dead unit keeps its slot — serial 0, position somewhere like (−200, −200) — and the game reuses the
slot later. The header's unit count is therefore a count of **slots**, not of units.

Movement is in parts of a square, the *road movement multiplier* of `RULES.TXT` (3). A Warriors with one
move showed 6 spent after stepping into forest.

### 4.7 The map

The map header is seven 16-bit words: twice the width, the height, the number of squares, a flat-earth
flag, the seed, and the two dimensions of the locator map. Only squares whose coordinates sum to an even
number exist, and the index of (x, y) is `x/2 + y × width`. Rome at (21, 33) on a 50 × 80 map is square
1660; a unit stepping to (22, 32) changed square 1611.

A terrain record is six bytes:

| Byte | |
| --- | --- |
| 0 | terrain 0–10 in the low nibble (Desert, Plains, Grassland, Forest, Hills, Mountains, Tundra, Glacier, Swamp, Jungle, Ocean); `0x80` river |
| 1 | `0x01` a unit is here, `0x02` city, `0x04` irrigation, `0x08` mine, `0x10` road, `0x20` railroad, `0x40` fortress, `0x80` pollution |
| 2 | which city's radius the square is in |
| 3 | continent number |
| 4 | **visibility**: bit per civ that has seen the square |
| 5 | high nibble: civ occupying the square (`0xF` none); low nibble: fertility |

Each playable civ also has a **view**: one byte a square, its last-seen copy of byte 1.

The terrain block and the seven views are heap allocations. The game replaces them when a game is
started or loaded, so the trainer reads their pointers afresh on every access.

### 4.8 Rule tables and the string pool

The rules are loaded from `RULES.TXT` into static tables, so a scenario's substitutions are simply what
is in memory:

- **unit type**, 20 bytes: name index, flags, then obsolete-with, domain, move, range, attack, defence,
  hit points, firepower, cost, hold, role, prerequisite at `+8`…`+19`. Settlers read `1C 00 03 00 00 01
  14 01 04 00 05 FF` — obsolete with Explosives, land, three movement parts, 0a/1d, 20 hit points, 1f,
  cost 4.
- **improvement**, 8 bytes: name index, cost, upkeep, prerequisite.
- **advance**, 16 bytes: a four-byte abbreviation (`AFl`, `Alp`, `Amp`, …), name index, and at
  `+12`…`+15` category, epoch and the two prerequisites.

Names are indices into one pool of NUL-separated strings. The lookup at `0x0041BC9C` loads the pool
pointer from `0x005C5308` and walks: skip to a NUL, **skip every NUL that follows**, count one. A run of
NULs is therefore a single separator, and a tokeniser has to agree or every later index is one out. In
the session examined the labels came first and the rule names followed: advances from index `0x36D`,
improvements from `0x3D1`, unit types from `0x414`, terrain from `0x452`, governments from `0x473`
(every third string — the two between are the ruler's titles). Those numbers depend on how many label
strings were loaded, so the trainer never uses them; it follows the indices in the tables.

A second routine of the same shape (near `0x00429EE0`) walks a different pool through `0x005C5E78`.

---

## 5. What the game's own cheats change

The game has a Cheat menu, which makes it its own oracle: snapshot the blocks, use a cheat, diff.

### 5.1 Toggle Cheat Mode (Ctrl+K)

After the warning *"If you enable cheat mode, this will be recorded in your game score"*: header `+0x03`
`33 → B3` and `+0x08` `00 → 10`. Toggling off: `+0x03` back to `33`, `+0x08` unchanged. So `+0x03` bit 7
is "the menu is live" and `+0x08` bit 4 is the lasting marker. What the scoring code does with the
marker was not traced.

### 5.2 Technology Advance (Shift+F6)

Granting the Romans the advance they were researching (9, Ceremonial Burial) changed exactly:

| Where | Change | Meaning |
| --- | --- | --- |
| civ `+0x59` | `01 → 03` | bit 9 of the advances field |
| civ `+0x7D` | `FF → 00` | per-advance slot 9 |
| civ `+0x10` | `01 → 02` | advances acquired |
| civ `+0x08` | `01 → 00` | research points reset |
| civ `+0x0A` | `09 → 0C` | new goal, chosen in the dialog that followed |
| header `+0xA3` | `08 → 0A` | civ 1's bit in the who-knows byte for advance 9 |

The trainer's grant makes the first three and the last of those writes. It leaves banked research
alone, and clears the goal only if the advance granted *was* the goal — in which case the game asks for
a new one at the next end of turn, as it does at the start of a game.

### 5.3 Reveal Map (Shift+F2)

Offers each civ's view, *Entire Map*, or *No Special View*. *Entire Map* changed one byte: header `+0x1F`
`00 → 01`. No square's visibility changed. Writing 0 there and forcing a redraw brought the fog back.

### 5.4 Moving a unit

Not a cheat, but it shows why the trainer does not move units. One step by a unit that shared its square
with another changed: the unit's x, y, direction, movement spent and an attribute bit; **both** units'
stack links; the destination square's unit flag and owner nibble; and the mover's civ's view of that
square. Creating a unit touches still more. All of it is reproducible, and none of it is one field —
which is the line the trainer stops at. The game's own Create Unit (Shift+F1) does the job properly.

---

## 6. The locator

`GameLocator` runs two chains into one validator.

**Chain A** adds the addresses of §4.1 (as RVAs) to the module base.

**Chain B** is for a build whose globals have moved. It reads the module's writable data and looks for
the improvement table by shape — 67 eight-byte records whose name indices run consecutively — and
accepts a candidate only if a unit type table (62 records, consecutive names, a legal domain in each)
sits at the fixed distance before it. Everything from the unit types to the unit array is laid out by
one translation unit, so the rest of that block follows at fixed distances. The other pieces are found
separately: the advance table by its compiled-in abbreviations (`AFl`, `Alp`, `Amp` at a 16-byte stride,
which no rules file can change); the string pool pointer by the opening bytes of the lookup routine,
choosing among candidates the pool in which the unit names actually resolve; and the map by the shape of
its pointer table, believed only when paired with a header whose area the block behind the pointer really
holds as terrain.

**Validation** returns one of three verdicts, because the advice differs:

- *not the game* — the rule tables are not there;
- *no game in progress* — they are, but the header names no living human civ, or there is no map;
- *located*.

Observed live: at the main menu, and all through the new-game dialogs, the rule tables are loaded and
the verdict is *no game in progress*; it becomes *located* when the map appears. Leaving a game with
Game ▸ Quit returns to that main menu rather than to the desktop.

Measured against the running game: chain A, 0.6 ms. Chain B on its own (chain A disabled by a test
switch), 1.8 ms, **agreeing with chain A on all fourteen addresses**.

That agreement is the evidence chain B finds the right things. It is not evidence that the distances it
relies on hold in another build. The addresses the community has published for the later 5.4.0f patch
put its civilization records, city array, header and unit array at one constant offset from this
build's, which is what suggested the block is stable — but that executable was not available here and
none of this has been run against it.

The poll loop re-runs the validator every half second, and separately fingerprints the map header, the
human's civ and the two rule tables: a change means another game or scenario has been loaded, and the
rules are read again.

---

## 7. The save format (version 44)

| Offset | Size | |
| --- | --- | --- |
| 0 | 10 | `CIVILIZE`, `00`, `1A` |
| 10 | 2 | version: 44 here; 39 and 40 for the earlier editions' files on the same disc |
| 12 | 330 | game header |
| 342 | 8 × 242 | tribe-name records |
| 2,278 | 8 × 1,428 | civilization records |
| 13,702 | 14 | map header |
| 13,716 | 7 × area | views of civs 1–7 |
| | 6 × area | terrain |
| | 2 × locator width × height | locator map |
| | 1,024 | a table that sits just past the unit array in memory |
| | 32 × unit slots | units |
| | 88 × city slots | cities |
| | 1,839 in a plain save | tail — not interpreted, carried across untouched |

No checksum, no compression. An edited save was loaded back by the game with every edit in effect (§8).

All 41 scenario files on the disc, and `TUTORIAL.SAV`, are version 39 or 40. Their records are smaller
(the map header of the version-39 tutorial save is at 13,432, not 13,702), so the editor refuses them
rather than guess.

---

## 8. Live confirmation log

Each line is a value written by the trainer (or, for the first block, by a raw write while the layout
was being established) and then read off the game's own screen.

| Written | Seen in the game |
| --- | --- |
| treasury 50 → 12,345 | status panel "12346 Gold" after one turn's income |
| treasury 99,999 | "29999 Gold" after the next end of turn — capped at 30,000, less upkeep |
| city size 1 → 5 | five citizens, "Population 150,000" |
| building bits 2–4 | Barracks, Granary, Temple in the improvement list |
| wonder 0 → city 0 | Pyramids in the improvement list |
| shield box 30 | three full rows in the production box |
| unit movement spent → 0 | the unit was offered again with "Moves: 1" |
| government → Monarchy | Science Advisor banner "Kingdom of the Romans — Imperator Caesar" |
| research goal → Currency, points → 12 | "Researching: Currency", twelve beakers |
| advance: Pottery | Pottery in the advisor's list |
| production → Library, then Fill shield boxes | "Library" with eight full rows |
| MarketPlace ticked; Colossus ticked | both in the improvement list; trade rose |
| reveal switch off | fog returned at the next redraw |
| mark explored (reveal off) | whole world's terrain drawn; rival cities and units not |
| cheat marker cleared | header `+0x08` `10 → 00` |
| **save file**: treasury 7,777, every advance, "Roma Nova" size 8, Great Library | loaded by the game: "7777 Gold", "360,000 People", the full advance list |

Read back from memory rather than seen on screen: healing, veteran status and a type change (Warriors →
Legion). The movement hold was seen to return a unit's spent movement to zero after each real move, but
the game ended the turn before the unit could be re-selected, so a unit moving twice in one turn *under
the hold* was not observed — only the equivalent one-off write was (line 7 above).

---

## 9. Things tried that did not work

- **Showing rival cities after "mark explored".** The city record has bytes at `+0x0C` and `+0x0D…` that
  the published notes call "known to" and "apparent size". Setting civ 1's bit and the size on every
  rival city, then redrawing, drew nothing. The bytes were put back to the zeros they held. Whatever
  makes the game draw a rival city, it is not those two fields alone — do not re-guess them.
- **A two-move test of the movement hold.** See §8. It needs *Always wait at end of turn* set in the
  game first.

## 10. Open questions

- What the scoring code does with the cheat marker.
- What the bytes at city `+0x0C…` really are.
- Whether the block distances of §6 hold in the 5.4.0f patch.
- The barbarian-activity names: the value read 2 in a game started with the dialog's default, and the
  trainer labels 0–3 with the dialog's four options in order. The mapping was not checked option by
  option.
- The 1,024-byte table between the map and the units in a save, and the 1,839-byte tail.

## 11. Reproducing this

Everything here was done with a save file, a hex dump and `ReadProcessMemory`:

1. Start a game, save it, and correlate the file with `.data` in 16-byte windows (§3).
2. Snapshot the header, civilization records, city and unit arrays and the map; use one of the game's
   own cheats; diff (§5).
3. Write a value; look at the game.

`dotnet run --project test\FormatCheck -- --live` repeats the read-only half against a running game:
both locate chains, the rule tables and the header.
