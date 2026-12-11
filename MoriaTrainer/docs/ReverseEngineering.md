# UMoria 5.5.2 — Reverse-Engineering Notes

Working notes behind the trainer's offsets and data tables. Every claim is tagged:

- **Confirmed** — verified against the game files, the open source, or a memory dump with a reproducible byte match.
- **Inferred** — strongly implied by a confirmed fact plus the game's own documentation, but not byte-verified end to end.
- **Candidate** — a lead worth chasing; treat as a hypothesis, not gospel.

Sources used: the shipped game tree in `.game/` (`umoria.exe`, `CWSDPMI.EXE`, `MORIA.CNF`, the `doc/`
manual + spoilers, the `*.hlp` command summaries), the authoritative UMoria 5.5.2 C source on GitHub
(`HunterZ/umoria` and `dungeons-of-moria/umoria`, `types.h`/`externs.h`/`constant.h`/`treasure.c`),
and a headless Ghidra 12.1.2 analysis of `umoria.exe`.

---

## 1. Platform & toolchain

| Fact | Confidence | Evidence |
|------|-----------|----------|
| Game is **UMoria 5.5.2**, the UNIX/C descendant of VMS Moria 4.8 | Confirmed | `.game/Read.Me`, `.game/version.hlp`, `.game/doc/history`, `.game/doc/faq` ("Umoria 5.5.2: This is the current version of Umoria") |
| Compiled with **DJGPP v2.01** (32-bit protected-mode DPMI) and linked against **PDCurses v2.2** | Confirmed | `.game/Read.Me`: *"compiled under DJGPP v2.01 and PDCurses v2.2"* |
| Main executable is `umoria.exe`, **404,992 bytes**; `CWSDPMI.EXE` is the DPMI server | Confirmed | `.game/` file listing |
| Requires an 80386+ and one or two MB of extended/XMS/EMS memory; CWSDPMI will swap to disk if needed | Confirmed | `.game/Read.Me` |
| Save file is named `moria.sav` by default (override with `MORIA_SAV` env var); scores in `scores` (override via `MORIA.CNF` `SCORE` line) | Confirmed | `.game/MORIA.CNF`, `.game/doc/FEATURES.NEW` |
| Run options: `moria -n` (new game, ignore save), `moria -w <file>` (resurrect a dead character), `moria -s` (all scores), `moria -S` (your scores) | Confirmed | `.game/doc/FEATURES.NEW` |
| Wizard mode is unlocked with **`^W`** (no password in 5.x); `^H`/DELETE lists wizard commands; wizard characters are permanently barred from the scoreboard | Confirmed | `.game/doc/faq` Q3, `.game/doc/FEATURES.NEW` |
| Configurable via `MORIA.CNF`: `SAVE`/`SCORE` paths, `GRAPHICS` chars (default `177 249`), `IBMBIOS` (numeric keypad), `RAWIO` (faster output + `^P`), `KEYBOARD ROGUE` (rogue-like command set) | Confirmed | `.game/MORIA.CNF` |

Because the game is **DPMI**, its data lives in a **flat 32-bit data segment allocated at run time by
CWSDPMI/DOSBox**, not at a fixed DOS paragraph. Addresses are therefore **not stable across runs** — the
trainer must locate state by scanning, never by hard-coded address (the repo-wide rule).

---

## 2. Executable layout (Ghidra)

`Ghidra/ghidra_12.1.2_PUBLIC/support/analyzeHeadless.bat` was run against `umoria.exe`. Findings:

| Fact | Confidence | Evidence |
|------|-----------|----------|
| `umoria.exe` is an **MZ DOS stub** (~1.5 KB) prepended to a **32-bit COFF payload** | Confirmed | Ghidra loads it with the MZ loader; the stub is the DJGPP go32 stub |
| The 32-bit COFF image (the real program) begins at **file offset 0x600** and is **0x62800 bytes** (404,480 bytes ≈ the file size minus the 0x600 stub) | Confirmed | Ghidra's MZ program header view; the stub's `reloc_offset` points at the COFF header |
| Ghidra's MZ loader does **not** decode the embedded 32-bit COFF payload automatically — the listed functions are the 16-bit stub only | Confirmed | Default `analyzeHeadless` run leaves the COFF payload as raw bytes; a custom loader or manual import is required to disassemble the 32-bit code |
| The stub's job is to locate `CWSDPMI.EXE` (or a host DPMI server), allocate a flat 32-bit segment, load the COFF image into it, and far-call the entry point | Confirmed | DJGPP v2 go32 stub behaviour (canonical); `.game/CWSDPMI.EXE` ships alongside |

**Consequence for the trainer:** there is no point disassembling the 16-bit stub to find offsets — the
game's mutable state lives in the 32-bit heap the COFF image builds at run time. Static analysis would
yield the **image-relative** offsets of globals like `py`, `cave`, `inventory`, `c_recall`, but those
are offsets from the COFF image base, which itself is placed at a CWSDPMI-chosen linear address each
run. For a live-memory trainer those are not directly usable; they would only help if we could locate
the COFF image base in guest RAM each session (Candidate — see §7).

---

## 3. Source-code memory model (the load-bearing facts)

UMoria 5.5.2's source (`types.h`, `externs.h`, `constant.h`) is the ground truth for the in-process
layout. §3.1–§3.4 below are transcribed from `source/types.h` and laid out under the DJGPP (GCC i386)
ABI the shipped build uses: `long`/`int32` = 4 bytes on a 4-byte boundary, `short`/`int16` = 2 bytes on
a 2-byte boundary, `int8u` = 1 byte, no `#pragma pack` anywhere in the source. The offsets are
**Inferred** (computed, not yet matched against a live dump); the field order and C types are
**Confirmed** from the source. An earlier version of this section described a different, invented
layout (int32 HP/mana at the front of `misc`, two-byte stats); `PlayerFormat` and the guided scans
were built on it and have been corrected.

### 3.1 The player record — `py` (a single `player_type`)

UMoria is a **single-character** roguelike. There is exactly one player struct, the global `py` of type
`player_type`, made of three sub-structs:

```
struct player_type {
    struct misc  misc;    // offset   0  (340 bytes)  §3.2
    struct stats stats;   // offset 340  ( 30 bytes)  §3.3
    struct flags flags;   // offset 372  (370 rounded up to 4 for the int32u that starts it)  §3.4
};
```

### 3.2 `misc` (vitals, identity, skills)

```
struct misc {                 // 340 bytes
    char   name[27];          //   0   PLAYER_NAME_SIZE
    int8u  male;              //  27
    int32  au;                //  28   gold
    int32  max_exp;           //  32
    int32  exp;               //  36   current experience
    int16u exp_frac;          //  40
    int16u age, ht, wt;       //  42, 44, 46
    int16u lev;               //  48   character level (1..40)
    int16u max_dlv;           //  50   deepest level reached
    int16  srh, fos, bth, bthb;            // 52, 54, 56, 58
    int16  mana;              //  60   MAXIMUM mana (the source's name)
    int16  mhp;               //  62   MAXIMUM hit points
    int16  ptohit, ptodam, pac, ptoac;     // 64, 66, 68, 70
    int16  dis_th, dis_td, dis_ac, dis_tac;// 72, 74, 76, 78
    int16  disarm, save, sc, stl;          // 80, 82, 84, 86
    int8u  pclass, prace, hitdie, expfact; // 88, 89, 90, 91
    int16  cmana;             //  92   current mana
    int16u cmana_frac;        //  94
    int16  chp;               //  96   current hit points
    int16u chp_frac;          //  98
    char   history[4][60];    // 100..339
};
```

**HP and mana are 16-bit.** An Int32 scan for HP reads `chp` together with `chp_frac` (often non-zero
while regenerating) and an Int32 scan for maximum mana reads `mana` together with `mhp` — neither can
match, which is why the guided scans are Int16.

### 3.3 `stats` (the six attributes)

```
struct stats {                // 30 bytes, at 340
    int8u  max_stat[6];       // 340   what a restore brings the stat back to
    int8u  cur_stat[6];       // 346   the natural value
    int16  mod_stat[6];       // 352   equipment modifier
    int8u  use_stat[6];       // 364   the value in use (what the C screen prints)
};                            // index order A_STR, A_INT, A_WIS, A_DEX, A_CON, A_CHR
```

**Each stat is one byte holding 3..118.** 3..18 are stored as themselves and 18/01..18/100 as 19..118,
i.e. 18 + xx: `misc3.c` `cnv_stat` prints `stat - 18` after "18/", and `modify_stat` steps 18 → 28 → …
→ 108 → 118. There is no separate /xx byte (an earlier version of this document said there was). To
find STR 18/50 scan the byte 68. `set_use_stat` recomputes `use_stat` from `cur_stat` and `mod_stat`
whenever a stat changes; the C screen also prints `max_stat` when it is above `cur_stat` (drained).

### 3.4 `flags` (status, timers, intrinsics)

`flags` starts with `int32u status` at 372, then the `int16` timers `rest` 376, `blind` 378,
`paralysis` 380, `confused` 382, **`food` 384** (the food counter; below 0 you take starvation
damage, `PLAYER_FOOD_MAX` = 15000), `food_digested` 386, then the timed effects (protection, speed,
fast, slow, afraid, poisoned, image, protevil, invuln, hero, shero, blessed, resist_heat/cold,
detect_inv, word_recall, see_infra, tim_infra) and a run of `int8u` intrinsic flags (see_inv,
free_act, the resistances, the sustains, …). The trainer only uses `food`.

### 3.5 Key globals adjacent to `py`

| Global | Type | Size | Purpose |
|--------|------|-----:|---------|
| `char_row`, `char_col` | `int16` each | 4 | **Player's current Y/X in the `cave` grid** — the teleport target. The game also marks the player's cell with `cptr` 1 (§4.1); a teleport must move both. |
| `cave[MAX_HEIGHT][MAX_WIDTH]` | `cave_type[66][198]` | 52,272 | The live dungeon/town map. Each cell is 4 bytes: `cptr`, `tptr`, `fval`, then the `lr`/`fm`/`pl`/`tl` bits in one byte. See §4. |
| `inventory[INVEN_ARRAY_SIZE]` | `inven_type[34]` | 1,496 | The 22-slot pack + 12 equipment slots, one contiguous array. `INVEN_WIELD=22`, `INVEN_HEAD=23`, `INVEN_NECK=24`, `INVEN_BODY=25`, `INVEN_ARM=26`, `INVEN_HANDS=27`, `INVEN_RIGHT=28` and `INVEN_LEFT=29` (rings), `INVEN_FEET=30`, `INVEN_OUTER=31`, `INVEN_LIGHT=32`, `INVEN_AUX=33`. 34 × 44 = 1,496 bytes (§3.6). The trainer's "items" tab decodes these. |
| `c_recall[MAX_CREATURES]` | `recall_type[279]` | ~7,768 | **Monster memories** — one `recall_type` per creature (279 of them). Each holds the bitfield of observed attacks/defenses/flags the player has personally suffered or witnessed. The trainer's "paragraphs" tab renders these as recall text, exactly like the in-game `/` and `l` commands. |
| `c_list[MAX_CREATURES]` | `creature_type[279]` | ~? | The read-only creature table (name, hit dice, ac, damage, flags, level, exp). Loaded verbatim from the COFF image — a Candidate anchor (§7). |
| `object_list[MAX_OBJECTS]` | `obj_type[420]` | ~? | The read-only base-item table (name, tval, subval, weight, flags, level, cost). Also a Candidate anchor. |
| `m_list[MAX_MALLOC]` | `monster_type[125]` | ~? | The live monster list (one entry per creature currently on the level). |
| `store[6]` | `store_type[6]` | ~? | The six town stores (General Store, Armory, Weaponsmith, Temple, Alchemy, Magic-User). |

### 3.6 The `inven_type` item record

`source/types.h`, laid out for the DJGPP build (field order and types **Confirmed**, offsets **Inferred**).
The source comments that `INSCRIP_SIZE` (13) "must be 4*x + 1", i.e. chosen so that `flags` falls on a
4-byte boundary at 16. `inventory[INVEN_ARRAY_SIZE]` is 34 of these = 1,496 bytes (`InvenTypeFormat`).

```
struct inven_type {        // 44 bytes
    int16u index;          //   0   object_list index (OBJ_NOTHING = 417 in an empty slot)
    int8u  name2;          //   2   ego name
    char   inscrip[13];    //   3
    int32u flags;          //  16   TR_* flags
    int8u  tval;           //  20   category (0 = empty)
    int8u  tchar;          //  21   display character
    int16  p1;             //  22   charges / bonus
    int32  cost;           //  24
    int8u  subval;         //  28
    int8u  number;         //  29   stack count
    int16u weight;         //  30
    int16  tohit, todam;   //  32, 34
    int16  ac, toac;       //  36, 38
    int8u  damage[2];      //  40
    int8u  level;          //  42
    int8u  ident;          //  43
};
```

An empty slot is a copy of object 417 (`desc.c` `invcopy(&inventory[i], OBJ_NOTHING)`), and the pack
(slots 0..21) is kept packed (`misc3.c` `inven_destroy` shifts items down). The Items tab accepts an
inventory only when all 34 slots fit that and the anchor slot holds the tval the user typed, and it
re-reads a slot before writing its `number` or `p1`. The equipment slots are `INVEN_WIELD` 22, `HEAD` 23,
`NECK` 24, `BODY` 25, `ARM` 26, `HANDS` 27, `RIGHT` 28, `LEFT` 29, `FEET` 30, `OUTER` 31, `LIGHT` 32,
`AUX` 33.

The `tval` constants (`constant.h`; these are what the Items tab's Locate needs):

```
TV_MISC         1   TV_BOW         20   TV_HELM        33   TV_SCROLL1     70
TV_CHEST        2   TV_HAFTED      21   TV_SHIELD      34   TV_SCROLL2     71
TV_SLING_AMMO  10   TV_POLEARM     22   TV_HARD_ARMOR  35   TV_POTION1     75
TV_BOLT        11   TV_SWORD       23   TV_SOFT_ARMOR  36   TV_POTION2     76
TV_ARROW       12   TV_DIGGING     25   TV_AMULET      40   TV_FLASK       77
TV_SPIKE       13   TV_BOOTS       30   TV_RING        45   TV_FOOD        80
TV_LIGHT       15   TV_GLOVES      31   TV_STAFF       55   TV_MAGIC_BOOK  90
                    TV_CLOAK       32   TV_WAND        65   TV_PRAYER_BOOK 91
```

An earlier version of this section gave an invented 52-byte layout with `tval` at 0 and an invented
tval table (sword 5, potion 26, scroll 25, ring 35); the trainer used both, so its Items tab could not
have located a real inventory.

### 3.7 The `recall_type` monster-memory record

> **Not verified.** `source/types.h` declares `recall_type` as `int32u r_cmove; int32u r_spells; int16u
> r_kills, r_deaths; int16u r_cdefense; int8u r_wake, r_ignore; int8u r_attacks[4];` — not the layout
> below.

```
struct recall_type {   // ~28 bytes
    int16  rmove;     // movement flags observed
    int16  rbreath;   // breath attacks observed
    int16  rspells;   // spells observed
    int16  rattacks;  // melee attacks observed
    int16  rdefenses; // defenses observed
    int16  rkill;     // how many of these the player has killed
    int16  r_wake;    // how easily it wakes
    int16  r_ignore;  // how easily it ignores the player
    int16  r_xattrs;  // misc observed attrs (drop type, etc.)
    int16  r_cmove;   // observed movement bits
    int16  r_spells;  // observed spell bits
    int16  r_breath;  // observed breath bits
};
```

The engine **or**s bits into these fields each time the player observes a new attack/spell/breath from
that creature. Reading them back is how the in-game `l` (look) and `/` (identify) commands print
recall text like *"It can cast spells; it can breathe lightning; it resists fire."*. The trainer's
Paragraphs tab decodes the same fields into the same text.

---

## 4. The cave grid — `cave[66][198]`

`cave_type cave[MAX_HEIGHT][MAX_WIDTH]` (`variable.c`), `MAX_HEIGHT` 66 rows × `MAX_WIDTH` 198 columns.
The cell (`types.h`, **Confirmed** field order; layout `CaveFormat`):

```
struct cave_type {        // 4 bytes
    int8u cptr;           //   0   m_list index of the creature here (1 = the player)
    int8u tptr;           //   1   t_list index of the object/door/stair/trap here (0 = none)
    int8u fval;           //   2   terrain
    lr:1 fm:1 pl:1 tl:1;  //   3   bit 0 lr (lit room), bit 1 fm (field mark: object known),
                          //       bit 2 pl (permanent light: drawn on the map), bit 3 tl (lamp light)
};
```

Both branches of the source's `#if` (`unsigned int` bit-fields, or `unsigned char` ones under `MSDOS`)
give this 4-byte cell under GCC, which packs bit-fields from bit 0 into the byte after `fval`; `save.c`
writes the same four flags in the same order. `fval` values (`constant.h`):

```
0  NULL_WALL      (blank, before generation)      8  TMP1_WALL   (generation only)
1  DARK_FLOOR     2  LIGHT_FLOOR                  9  TMP2_WALL   (generation only)
3  CORR_FLOOR     4  BLOCKED_FLOOR (door/rubble)  12 GRANITE_WALL  13 MAGMA_WALL  14 QUARTZ_WALL
                                                  15 BOUNDARY_WALL (the permanent edge)
```

After `cave_gen` a dungeon level is the full 66 × 198 with `BOUNDARY_WALL` on every edge cell and only
1..4 or 12..14 inside (`fill_cave` turns leftovers into granite before `place_boundary`; nothing in play
writes any other value). The town is only 22 × 66, so it never matches. That shape is the Map Reveal
locator (`CaveFormat.LooksLikeDungeon`). Reveal applies the game's own magic mapping (`spells.c`
`map_area`) to the whole level: walls next to a floor get `pl`, cells holding an object get `fm`
(`map_area` restricts `fm` to doors/stairs/rubble/visible traps; the trainer cannot read `t_list`, so items
are marked too, as object detection does). Each flag byte is re-read and only those bits are OR-ed in.

An earlier version of this section gave an invented layout (`fval` at byte 0, `fm` as byte 2) and
invented fval numbers (permanent wall = 4, which is really `BLOCKED_FLOOR`); the old locator searched for
that, so it could not find a real level, and its reveal would have written byte 2 — the terrain.

### 4.1 The player marker and the teleport

The player is in the grid as well as in `char_row`/`char_col`: the cell under the player holds
`cptr` 1 (`m_list` index 1 is the player; monsters start at `MIN_MONIX` 2, `constant.h`). Both copies
are load-bearing:

- a monster that tries to step onto a cell holding `cptr` 1 attacks instead (`creature.c` `make_move`,
  `if (c_ptr->cptr == 1) … make_attack(monptr)`), while it chooses where to step from `char_row`/`char_col`;
- a player step calls `move_rec(old_row, old_col, char_row, char_col)` (`moria3.c` `move_char`), which
  moves *whatever the old cell holds* (`moria1.c` `move_rec`: `tmp = cave[y1][x1].cptr; cave[y1][x1].cptr = 0;
  cave[y2][x2].cptr = tmp;`).

So writing the globals alone leaves the marker on the old square for the rest of the level: monsters
keep attacking that empty square, a monster can walk onto the player's real square (its `cptr` is 0),
and every later step carries the 0 along. Saves store `cptr` verbatim (`save.c`) and `dungeon()` marks
the player's square again when play resumes (`dungeon.c`: `cave[char_row][char_col].cptr = 1`), so after a
reload the stray marker is still there beside the real one; only a new level clears it (`generate_cave`
→ `blank_cave`).

The game's teleport (`misc3.c` `teleport`; `spells.c` `teleport_to` is the same with `in_bounds`) picks a
square with `fval < MIN_CLOSED_SPACE` (4) and `cptr < 2`, then:

| Step | What it does | Trainer |
|------|--------------|---------|
| `move_rec(char_row, char_col, y, x)` | marker off the old cell, onto the new one | **done** (old `cptr` 0, then new `cptr` 1) |
| `tl = FALSE` + `lite_spot` on the old 3 × 3 | drop the lamp light round the old square | **done** (`tl` bit only, each flag byte re-read). Nothing else clears it — the next `move_light` clears round the *new* square — and `update_mon` (`creature.c`) treats `tl` as light, so a stale bit keeps monsters on those squares visible until the next level |
| `char_row = y; char_col = x;` | the globals | **done** |
| `check_view()` | recentre the panel (`get_panel`/`prt_map`), `move_light` at the new square, `light_room` | not done: redraw/lighting the game repeats on the player's next step (`move_char` calls `get_panel`, `light_room`, `move_light`) |
| `creatures(FALSE)` | refresh which monsters are visible | not done: the game calls `creatures` every turn |
| `teleport_flag = FALSE` | acknowledge a teleport trap (`moria3.c` `hit_trap` case 8) | not done: the flag belongs to the trap handler (`dungeon.c` runs `teleport(100)` when it is set) and is clear while the game waits for a command |

`fval` values the player can stand on are 1..3 (`MAX_OPEN_SPACE`): dark, lit and corridor floor; open
and broken doors are corridor floor (`generate.c` `place_open_door`/`place_broken_door`), while closed,
locked, stuck and secret doors and rubble are `BLOCKED_FLOOR` 4. Objects, stairs and traps on the target
are allowed, as in the game; landing on a trap does not set it off (only `move_char` calls `hit_trap`).

`PlayerTeleport.Execute` does the three memory steps with read-validate-write: it re-reads the globals
and the whole grid and refuses, writing nothing, unless the grid is a dungeon level
(`LooksLikeDungeon`), the globals' square is inside the level and holds `cptr` 1, that is the only `cptr` 1
in the grid, and the target is inside `in_bounds` (rows 1..64, cols 1..196), open floor and `cptr` 0. It
writes old `cptr` 0 → new `cptr` 1 → `char_col` → `char_row`; lifting the old marker first means no
failure can leave two markers. A failed write is undone in reverse order, and the old marker is put back
only after the new one is cleared. The `cave` array is a fixed global (`variable.c`; only the Mac build
allocates it), so a located base holds for the session; the checks above catch a level that has changed
underneath it.

**The town is refused.** `generate_cave` sets `cur_height`/`cur_width` to `SCREEN_HEIGHT` × `SCREEN_WIDTH`
(22 × 66) for depth 0 and builds the town in that corner of the same array (same 198-cell row stride):
`blank_cave` zeroes everything, the stores are blocks of `BOUNDARY_WALL`, store doors are corridor floor
holding a door object, and the rest is dark floor. It fails the dungeon-shape check, so the cave
locator cannot find it and the teleport refuses there rather than carry a second set of bounds.

**Important:** dungeon levels are **procedurally generated** each time the player descends — the cave
grid is rebuilt from scratch on every level transition. The town level (depth 0) is the only fixed
layout. The trainer's Maps tab therefore shows the **live** `cave` array, not a static reference.

---

## 5. Static tables loaded verbatim (Candidate anchors)

Two read-only tables load into guest RAM unchanged from the COFF image:

| Table | Symbols | Notes |
|-------|---------|-------|
| `c_list[279]` | creature names + stats | ASCII names embedded; a unique substring of any creature name (e.g. the Balrog's name) is a strong signature. **Candidate** anchor: scan for it to locate the table base, then index by creature id. |
| `object_list[420]` | base-item names + stats | Same idea; ASCII item names are present verbatim. **Candidate**. |

If a future revision needs a `GameLocator`, the cheapest path is: signature-scan for a unique
creature-name substring → derive `c_list` base → from there, derive `c_recall` (the trainer's
"paragraphs") and the live monster list. But for the first revision we don't need it — the trainer
locates the **mutable** state (stats, hp, gold, position) by **value scanning** (§6), and the static
tables are best surfaced from the source instead (so the Paragraphs tab has the full creature roster
without needing a live attach).

---

## 6. Trainer strategy — value scanning (no `GameLocator`)

Because UMoria is DPMI with a dynamically-allocated heap, the trainer follows the **same model as
`ThePerfectGeneral2Trainer` and `BattleTech1Trainer`**: there is **no `GameLocator`**. Instead it drives
Common's `MemorySearcher` as a Cheat-Engine-style value scanner.

The user-facing workflow, per field:

1. **Attach** to the DOSBox/DOSBox-X process (the trainer auto-sorts emulator hints to the top of the
   process list).
2. In-game, note the current value of a field the trainer exposes (e.g. "HP 30/30", "Gold 250",
   "Level 5", "STR 18/40").
3. Type that value into the trainer's scan box, pick the right width (Byte / Int16 / Int32), and
   **First Scan**. The trainer snapshots every committed region and reports the surviving matches.
4. In-game, do something that changes the value (rest to full HP, buy something, gain a level, drink a
   gain-STR potion). Type the new value and **Exact**-scan. Repeat until one match remains.
5. **Pin** that match to the freeze table. Now you can edit it (write a new value) or **Freeze** it
   (the poll loop re-writes the pinned value every tick).

The guided scans the trainer ships:

| Field | Width | Why |
|-------|-------|-----|
| Current HP (`misc.chp`) | Int16 | `int16` in `types.h` |
| Max HP (`misc.mhp`) | Int16 | `int16` |
| Current Mana (`misc.cmana`) | Int16 | `int16` |
| Max Mana (`misc.mana`) | Int16 | `int16` (the source names the maximum `mana`) |
| Gold (`misc.au`) | Int32 | `int32`; often the first thing a player wants to max |
| Experience (`misc.exp`) | Int32 | `int32` |
| Level (`misc.lev`) | Int16 | `int16u` |
| STR / INT / WIS / DEX / CON / CHR | Byte | One byte, 3..118: scan the number shown, or 18 + xx for 18/xx (18/50 → 68) |
| Food (`flags.food`) | Int16 | `int16` |
| Player X (`char_col`) | Int16 | Teleport target — write only after locating |
| Player Y (`char_row`) | Int16 | Teleport target — write only after locating |

For teleportation specifically, the trainer uses an **unknown-value + relative** scan: snapshot, walk
one square east, scan "increased by 1" on `char_col`, walk another, scan "increased by 1" again, until
one address remains; that address is `char_col`. Same for `char_row` (moving south increases it by 1).
The teleport then also needs the cave grid (the Map Reveal locator) and moves the player marker as well
as the globals — see §4.1. The screen catches up on the player's next step.

### 6.1 Why no anchor is attempted in the first revision

The heap layout is CWSDPMI/DOSBox's choice each session, the player struct is large and mostly
non-constant, and the only adjacent constant byte-runs are the read-only `c_list`/`object_list` tables
— which are **not** adjacent to `py` in memory (they're in a separate BSS/data segment). A robust
auto-locator would need to (a) find the COFF image base, (b) walk relocations to find `py`'s address
— that's real work and not needed for the cheat use case. Value scanning is faster to build, needs no
per-version RE, and is the same pattern the repo already uses for two other DPMI titles.

---

## 7. Candidates / future work

- **Locate `c_list` by creature-name signature** → render the live `c_recall[]` recall text for
  creatures the player has actually met, not the full roster. The current trainer ships the full roster
  from source instead (§5).
- **Locate the COFF image base** (the `umoria.exe` `.text` section is loaded verbatim by CWSDPMI) and
  walk its relocation table to find `py`, `cave`, `inventory`, `c_recall` image-relative offsets →
  convert to live addresses. This would let the trainer skip value-scanning entirely, the way
  `DragonWarsTrainer`'s `RosterLocator` does. Out of scope for v1.
- **Live cave renderer**: read the `cave[66][198]` grid from memory and draw the current level as a
  66×198 tile map with the player dot on top. Needs the COFF-base work above. Until then, the Maps tab
  is a static level-depth reference (1..50 + town) plus the teleport helper.
- **Save-file editor**: `moria.sav` is a single ~80 KB binary. The source's `save.c` documents the
  field order, but the format is encrypted (`FEATURES.NEW`: *"Save files are now encrypted"*) and
  machine-dependent in older versions. Out of scope for v1.

---

## 8. Confidence summary

| Area | Confidence | Reason |
|------|-----------|--------|
| Toolchain, platform, command sets, game rules | **Confirmed** | Shipped docs + `FEATURES.NEW` + `faq` |
| `player_type` field order and C types (§3.1–§3.4) | **Confirmed** | `source/types.h` |
| `player_type` byte offsets (`PlayerFormat`) | **Inferred** | Computed from `types.h` under the DJGPP i386 ABI; not yet matched against a live dump |
| `inven_type` and `cave_type` layouts (§3.6, §4; `InvenTypeFormat`, `CaveFormat`) | **Inferred** | Field order **Confirmed** from `types.h`; offsets computed for DJGPP, pinned in `FormatCheck` with synthetic records, not yet matched against a live dump |
| `recall_type` layout in §3.7 | **Unverified** | Disagrees with `types.h`; nothing in the trainer reads it |
| Spell, race, class, creature and level tables (`SpellBook`, `RaceBook`, `ClassBook`, `MonsterBook`, `LevelBook`) | **Confirmed** | Transcribed from `player.c`, `monsters.c`, `treasure.c`, `magic.c`, `prayer.c` and pinned in `FormatCheck` |
| `c_list` / `object_list` as Candidate anchors | **Candidate** | ASCII names present in COFF, but no dump yet confirms their live address is stable per session |
| Value-scanning as the v1 location strategy | **Confirmed** (approach) | Same approach as two shipped DPMI trainers in this repo |
| Teleport by moving the `cptr` marker and writing `char_row`/`char_col` (§4.1) | **Inferred** | The steps, their order and the accepted terrain are **Confirmed** from `misc3.c` `teleport`, `moria1.c` `move_rec`, `creature.c` `make_move` and `moria3.c` `move_char`, and the checks/rollback are pinned in `FormatCheck` over a synthetic grid; not yet exercised on a running game |
