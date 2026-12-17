# Yu-Gi-Oh! Early Days Collection — Reverse-Engineering Notes

Target: **Yu-Gi-Oh! Early Days Collection** (Konami, 2025; Steam app 3013550, build 18573736).

| File | Size | Notes |
|---|---|---|
| `yugioh_early_days_collection.exe` | 3,287,552 | PE32+, timestamp `0x682F9E6A` (2025-05-22), SHA-256 `d4894093ef00a2d33dfec39a3d2d803aa16da4d3eef3acf1859c2bf06f988419` |
| `assets.pie` | 5,031,651,467 | encrypted ZIP: 2,388 entries, among them 71 cartridge images |
| `steam_api64.dll` | 300,392 | Steamworks |

Everything below was established against that build. §1–§4 are static; §5–§6 were then confirmed against the
running game; §7 lists what was not done.

---

## 1. The executable

`yugioh_early_days_collection.exe` is a 64-bit MSVC 14.39 build of Digital Eclipse's "Bakesale" engine — the
`.exp` beside it still names the project (`bakesale-project-king\king\out\king_win64_steam`). It is not
packed. `DllCharacteristics = 0x8160` sets `DYNAMICBASE` and `HIGH_ENTROPY_VA`, so **nothing is at a fixed
address**: every address in this document is an RVA.

| Section | RVA | Virtual size | Notes |
|---|---|---|---|
| `.text` | `0x001000` | `0x23AD9C` | engine, UI, Lua, both emulator cores |
| `.rdata` | `0x23C000` | `0x0AB512` | strings, the ROM/hook table |
| `.data` | `0x2E8000` | `0x0223CC` | globals (raw size `0xDE00`) |
| `.pdata` | `0x30B000` | `0x017ACC` | unwind data — the function boundaries used below |

Two emulator cores are linked in, identified by what they are rather than by name:

- **SameBoy** (GB/GBC). The bus-read dispatch at RVA `0x108F60` indexes a 16-entry `read_map` at
  `0x26EC40` by `address >> 12` and then consults a cheat hash — SameBoy's `GB_read_memory` exactly; the
  struct opens with SameBoy's `'SAME'` save-state magic and version 13.
- **mGBA** (GBA). The emulator object's bus callbacks jump through `mCore` function pointers
  (`busRead8/16/32` at `+0x478/+0x480/+0x488`, `busWrite8/16/32` at `+0x490/+0x498/+0x4A0`), and the board
  behind `mCore.board` is laid out as mGBA's `struct GBA`.

The UI is Lua 5.x scripts in the archive (`ui/*.lua`) bound to C++ objects named in the string table
(`g_game`, `g_online_manager`, `gameplay_emulator_offline_cpp`, …).

## 2. `assets.pie`

The first bytes on disk are `F2 89 0B B2 …` with no structure anywhere — the whole file is enciphered.

- The mount routine at RVA `0x5DA50` sets up **miniz** (`mz_zip_reader_locate_file` at `0x2E430`,
  `mz_zip_reader_file_stat` at `0x2DEF0`) with a custom read callback (`0x5E230`) and stores a 32-bit key:
  `mov dword ptr [rdi+0xF0], 0x55D7F83B`.
- The read callback seeks, reads, and — when the key is non-zero — calls `0x5E130(buffer, key, fileOffset,
  count)`.
- `0x5E130` is **MurmurHash3_x86_32 over the 4-byte block offset, seeded with the key**. For each block at
  offset `o = position & ~3` (the low 32 bits of the position — the file is over 4 GiB and the routine uses
  `r8d`):

  ```
  k = o * 0xCC9E2D51;  k = rol(k, 15);  k *= 0x1B873593
  h = key ^ k;         h = rol(h, 13);  h = h * 5 + 0xE6546B64
  h ^= 4;  h ^= h >> 16;  h *= 0x85EBCA6B;  h ^= h >> 13;  h *= 0xC2B2AE35;  h ^= h >> 16
  ```

  and byte `i` of the block is XORed with `(h >> 8i) & 0xFF`. (The compiled code adds `0xFADDAF14` *before*
  the `lea [x + x*4]`; `0xFADDAF14 × 5 = 0xE6546B64 mod 2³²`.)

Check: the keystream word for block 0 is `0xB608C2A2`, and `F2 89 0B B2 ⊕ A2 C2 08 B6 = 50 4B 03 04` — `PK\3\4`.
`Game/PieArchive.cs` implements it as a seekable stream under `System.IO.Compression.ZipArchive`; nothing
from the archive is committed, and only `FormatCheck` uses it.

Contents that mattered: `roms/*.gb|.gbc|.gba` (71 images), `roms/dmg_boot.bin`, `roms/cgb_boot.bin`,
`ui/games/enhancements.lua` (the built-in cheat menu), `strings/locale.strings`.

## 3. The ROM table and the enhancement hooks

`.rdata` RVA `0x249E60` holds 77 entries of 24 bytes:

```
+0x00  char*  rom id            "gba_ygo_dm5_us"
+0x08  Hook*  hooks
+0x10  u64    hook count
```

and each `Hook` is 16 bytes: a 64-bit word whose low half is a **guest program-counter address** and whose
high half is a flag, then a native handler pointer. For The Eternal Duelist Soul (US):

```
1:0x08064688 → 0x1B310      1:0x0807ED88 → 0x1B310      1:0x08003A44 → 0x1B680      1:0x0802199C → 0x1D800
```

Game Boy hook addresses are `bank << 16 | address` (so `0x44A78` is bank 4, `$4A78` — reading them as file
offsets lands in data). Entries with flag 0 and no handler mark the `ret` of the games' save routines.

So the collection's **built-in cheats are execution hooks**: when the emulated CPU reaches a hooked address —
in practice, just after the game has created or loaded its save — the handler runs and pokes guest RAM
through the emulator's bus callbacks. Each handler receives a context in `RCX`: `[rcx]` is the emulator
object, `[rcx+0x198]` the per-game options document (a JSON-like tree of 48-byte nodes: next-sibling at
`+0x04`, type at `+0x10`, name hash at `+0x14`, first child at `+0x24`, string value at `+0x28`).

The 77 ids are fourteen games × regions/languages, plus `gb_ygo_dm2_jp` and `gb_ygo_mcgb_jp` (the colour
ROMs run in monochrome mode) and netplay builds of DM4, DDM and WCT 2004. Only DM4's netplay build has ROM
images of its own, which is why the archive holds 71 images for 77 ids.

### 3.1 Reading the handlers without reading them

There are about ninety handlers, mostly inlined hash lookups and `atoi`. Rather than decompile them, they
were **executed**: `.docs/probe/trace.py` maps the image into Unicorn, builds a mock context — an options
tree whose values are whatever is wanted ("9", "on"), an emulator object whose six bus callbacks point at
stub addresses — and runs each handler natively, logging every guest read and write the stubs see. The
engine's own string-hash routine (`0x507A0`) is called to build the tree, so the lookups succeed without
knowing the hash. Loops compress to one line:

```
=== 1B310 (dm5_us)
  LOOP x820: R16 02011C2C+4 | W16 02011C2C+4 =9
  W16 02013CE6 = 1CD4
  LOOP x4278: R16 02011C20+2
  W16 02013D8E = C658
```

Running with all-ones guest memory instead of zeros exposes the masks (`FFFF → FC03` is a 10-bit field with
two 2-bit fields above it), and running with one option on at a time separates fields a handler writes
together (deck capacity from duelist level).

One thing this method gets wrong if trusted blindly: with zero-filled memory a 40-card deck of zeros is
"forty copies of card 0", so the Game Boy handlers skip id 0 and it looks unused. It is not — see §6.2.

### 3.2 What the handlers write

Shared handlers give one layout for every regional ROM of a game; where the table names a different handler
per region, the layouts differ.

| Game | Builds | Collection | Other writes |
|---|---|---|---|
| Duel Monsters | all | bytes at `$CAE4 + id`, ids 0–364; deck 40 words at `$CC5B` | — |
| Duel Monsters II | all | bytes at `$D5A0 + id`, ids 0–719; deck at `$D8C5` | deck capacity word `$FFD9` := 9999 |
| Monster Capsule GB | all | — | `$C2ED` := 99 (star chips); `$C2EF..$C2F4` := 99 (capsules) |
| Dark Duel Stories | all | `SVBK` := 2; bytes at `$CFFF + id`, ids 1–800; deck at `$C60A` | `$FFD9` := 9999 |
| Duel Monsters 4 | all | `SVBK` := 2; bytes at `$D000 + id`, ids 1–900; deck at `$C5F9` | `$FFD7` := 9999 |
| Dungeon Dice Monsters | all | bytes at `0x0203E565`, 202 dice | money word `0x0203E304` := 65535 |
| Eternal Duelist Soul | US | 820 × 4-byte records at `0x02011C2C` | total `0x02013CE6`; checksum §4 |
| DM5 Expert 1 | JP | 928 × 2-byte records at `0x02002CF0` | — |
| DM6 Expert 2 | JP | 1,111 × 4-byte records at `0x0200BC28` | total `0x0200DCE2`; checksum |
| The Sacred Cards | US/EU | bytes at `0x02020770 + id`, ids 1–900 | capacity `0x02020C3C` := 65534; level `0x02020C40` := 9999 |
| The Sacred Cards | JP | bytes at `0x0201E370 + id` | `0x0201E83C`, `0x0201E840` |
| Reshef of Destruction | US/EU | bytes at `0x02021790 + id`, ids 1–800 | capacity `0x02021C1C` := 65000; level `0x02021C20` := 9999 |
| Reshef of Destruction | JP | bytes at `0x0201F2B0 + id` | `0x0201F73C`, `0x0201F740` |
| Worldwide Edition | all | 1,082 × 4-byte records at `0x02011C2C` | total `0x02013CE6`; checksum |
| WCT 2004 | all | bytes at `0x02010017`, 1,139 entries | checksum (recomputed though the bytes lie outside it) |
| Destiny Board Traveler | US | — | 12 + 12 + 10 flag bytes at `0x0201D770`, `0x0201DE90`, `0x0201DEA0` |
| Destiny Board Traveler | JP | — | `0x0201D710`, `0x0201DEB0`, `0x0201DEC0` |
| 7 Trials to Glory | all | 1,000 × 4-byte records at `0x02000008` | two checksums |

Handlers that only steer the game's code — Dark Stage characters, "unlock card usage", Destiny Board,
watch-credits triggers — set emulated registers or raise events and are of no use to a trainer.

### 3.3 Record formats

| Game | Low word of each record |
|---|---|
| EDS (US), DM6, Worldwide Edition | bits 0–9 trunk copies · 10–11 main-deck copies · 12–13 side-deck copies |
| DM5 Expert 1 (JP) | bits 0–7 trunk · 8–9 deck · 12–13 side deck |
| 7 Trials to Glory | bits 5–10 trunk (`word = word & 0xF81F | copies << 5`) |

The "unlock all cards" handlers set the trunk field to *requested − copies already in the decks*, so the
player ends up owning the requested number; the trainer sets the trunk count directly.

## 4. Checksums

The GBA titles from The Eternal Duelist Soul onward guard their save block with a **negated 16-bit word
sum**, and the handlers recompute it after every unlock:

| Game | Summed words | From | Stored at |
|---|---|---|---|
| EDS (US) | 4,278 | `0x02011C20` | `0x02013D8E` |
| DM6 Expert 2 | 4,330 | `0x0200BC20` | `0x0200DDF4` |
| Worldwide Edition, WCT 2004 | 4,334 | `0x02011C20` | `0x02013DFE` |
| 7 Trials — card block | 3,081 | `0x02000004` | `0x02001816` |
| 7 Trials — save block | 9,204 | `0x02000000` | `0x020047E8` |

`stored = (0 − Σ words) & 0xFFFF`. 7 Trials nests: the save block contains the card block's checksum, so
they are fixed in that order (and, because the inner word absorbs any change, the outer one then usually
does not move).

The trainer treats a verifying checksum as proof that a save is loaded — a far stronger test than any
plausibility heuristic — refuses to edit when it does not verify, and rewrites it after every change,
including changes to single values that lie inside a block (Worldwide Edition's Duel Points, 7 Trials' DP).

A "total" word (`0x02013CE6`, `0x0200DCE2`) tracks the trunk. The handlers compute it as the sum of what
they wrote, minus one for DM6 and Worldwide Edition, whose record 0 is evidently a placeholder. The trainer
moves the total by the same amount the counts change instead, which is correct whatever the base.

## 5. Finding the emulator in the process

### 5.1 The chain

```
[module + 0x3063B8]   offline gameplay UI document  (emu_offline)
[module + 0x3063C0]   online  gameplay UI document  (emu_online)
  document + 0x50     gameplay context — the object the hook handlers receive
    context + 0x000   emulator object, null when no ROM is loaded
    context + 0x028   char* rom id
    context + 0x198   per-game options document
    context + 0x2D0   back-pointer to the document
      emulator + 0x000   core name, inline: "sameboy" / "mgba"
      emulator + 0x07C   guest endianness
      emulator + 0x178   read8, read16, read32, write8, write16, write32 callbacks (8 bytes each)
      emulator + 0x1D8   SameBoy: the GB_gameboy_t itself, inline.   mGBA: mCore*
```

The two globals were found by indexing every pointer in the live process once and walking back from the
emulator object; the code confirms them (`0x7D87: mov rsi,[0x3063B8] … mov rax,[rsi+0x50]; mov rbx,[rax]`).

A trap on the way: the most obvious chain ended at `[module + 0x309410] + 0x128`. That global is the head
of the engine's **allocation-tracking list** (`file, line, size, next, prev` headers) — it pointed at the
gameplay object only because that was the most recent allocation.

The **online** context's emulator pointer is null unless a netplay session is running. That, plus the
`_online_` ROM ids, is what the trainer's write guard keys on.

### 5.2 SameBoy (`GB_gameboy_t`, struct version 13)

| Offset | Field | How it was read |
|---|---|---|
| `+0x0004` | `'SAME'` magic | live |
| `+0x0020` | `cgb_ram_bank` | `read_banked_ram` (`0x108630`) |
| `+0x8038` | `ram_size` (`0x2000` DMG, `0x8000` CGB) | live, DM1 vs DM4 |
| `+0x8088` | `mbc_ram_size` | `read_mbc_ram` |
| `+0x80E1` | HRAM, inline | `read_high_memory`: `byte [rcx + addr − 0x7E9F]` |
| `+0x84D0` / `+0x84D8` | `rom`, `rom_size` | `read_rom` |
| `+0x84F8` | `ram` | `read_ram` (`0x108610`) |
| `+0x8500` / `+0x8508` | `vram`, `mbc_ram` | readers |

Work RAM is one host block: `$C000–$CFFF` is its first 4 KiB, `$D000–$DFFF` is bank *n* at `n × 0x1000`.

### 5.3 mGBA

`emulator + 0x1D8 → mCore`; `mCore + 0x00` is the CPU, `+0x08` the board (`struct GBA`). In the board:
`+0x18` CPU (equal to the core's — used as a cross-check), `+0x20` BIOS, `+0x28` EWRAM, `+0x30` IWRAM,
`+0x38` ROM. Read live with The Eternal Duelist Soul loaded, the ROM pointer resolved to a header reading
`YU-GI-OH!EDS / AY5E`.

### 5.4 The locator

`EmulatorLocator` runs two chains into one validator. Chain A adds the two RVAs to the module base and is
only attempted when they fall inside the mapped image. Chain B, for a build whose globals have moved,
sweeps for the inline core name and then for a context whose document back-pointer closes the loop.
The validator requires: the back-pointer loop, a ROM id of `[a-z0-9_]`, bus callbacks inside the module,
SameBoy's magic and a legal RAM size, mGBA's CPU agreement, and a real cartridge header behind the ROM
pointer. "No game loaded" is only reported when *both* documents are present and idle.

Measured live: chain A in about 1 ms, chain B in 1.3–2.0 s over a ~1 GB working set, both returning the
same emulator.

A locate goes stale without the process exiting — quitting to the selector frees the emulator — so every
poll and every write re-walks the chain (`StillValid`), and a failed walk re-locates.

## 6. Live confirmation

Done on a fresh install with the default keyboard bindings.

### 6.1 The Eternal Duelist Soul (US) — `gba_ygo_dm5_us`

- Before a save exists the block is `0xFF` fill and the checksum does not verify. After choosing a starter
  deck: 38 records with data, deck copies summing to exactly 40, trunk 0, total 0, stored checksum `0x2BAE`
  = computed.
- Trunk counts 7 / 5 / 3 written to records 0–2 with the total and checksum fixed up. **Deck Edit then
  listed "7 Colored Fish" with Trunk 7, Main Deck 1 and ALL CARDS 55**, followed by "7 Completed" and "Acid
  Crawler". The game's own save then succeeded and the block still verified.
- Record order is the game's trunk order: alphabetical for 813 entries, then seven specials (The Monarchy …
  Insect Monster Token). The ROM holds the names in the same order as 64-byte NUL-padded ASCII at file
  offset `0x22C760` — which is how the Cards tab gets names.
- A scan for 8000 as a duel began found exactly two 16-bit cells, `0x020192E4` and `0x0201A048` — the
  addresses published CodeBreaker codes give for player and opponent life points. Writes stuck; the HUD did
  not redraw without a damage event, so the player/opponent assignment rests on the published codes.

### 6.2 Duel Monsters II — `gbc_ygo_dm2_en`

- At the title screen the trunk region is random bytes and `$FFD9` read 50,985: SameBoy randomises RAM at
  boot. This is the case the trainer's guard exists for.
- After name entry: `$FFD9` = 400; the trunk held 689 bytes of `0xFF` and 31 zeros, and the 40 words at
  `$D8C5` named exactly those 31 ids. So **`0xFF` means "never owned"** (the game draws such cards as
  dashes), 0 means "owned, none spare", and **ids are zero-based**.
- 1234 written to `$FFD9`: the trunk header changed from `352/ 400` to `352/1234`.
- 3 written at offset 719: the trunk listed **card 720** with 3 copies. Card number = offset + 1, which
  corrected the first reading of the handler (§3.1).
- As a duel began `$D885` and `$D888` both changed from garbage to `00 80 00`: **3-byte packed BCD**, least
  significant byte first. 100 written to `$D888` appeared on the opponent's panel; the player's stayed
  8000. The Data Crystal map's "2 bytes" understates it, and the published Dark Duel Stories code (0x99 to
  each of two bytes) is the same encoding.
- The ROM lists its own saved variables: the load routine at 4:`$4CB7` walks a table of `(address, length)`
  at 4:`$4CE2` — `$D8C5+50`, `$D5A0+C8` ×3 `+78`, … ending `$FFD9+02`. Duel Monsters has the same table at
  4:`$46DD` (`$CC5B+50`, `$CAE4+FF`, `$CBE3+6E`).

### 6.3 The Sacred Cards (US) — `gba_ygo_dm7_us`

Read only. EWRAM is zero until New Game, then: deck capacity 1600, duelist level 72, money 500, and a trunk
of 858 zeros and 42 ones. No marker byte on the GBA side — a count of 0 is simply none.

### 6.4 The trainer itself

Attached without elevation, the built trainer located EDS through chain A, showed the trunk with names and
"Save checksum verifies", wrote a card count that an independent reader confirmed along with the total and
checksum, followed the switch to DM2 unprompted, refused DM2's title-screen garbage, and wrote DM2's deck
capacity, a card and the opponent's life points — each then seen in the game.

## 7. Not done

- **Card names beyond EDS (US).** The other English GBA ROMs hold names in different shapes — a second
  fixed-width table in another order (Worldwide Edition), six languages per card in sequence (WCT 2004,
  7 Trials), `$0…$5`-tagged blobs (Sacred Cards, Reshef) — and the Game Boy titles use tile encodings.
  Mapping each to its card store needs a live check per game; none was guessed.
- **Per-game play-testing.** Two games were written to and one read; the other eleven rest on the handlers.
- **Life points and currency for most titles** come from published codes and are tagged `[Reported]`. For
  the Japanese GBA builds nothing was published and nothing is offered; the Scanner covers them.
- **Online play** was never entered. The guard was exercised only against synthetic processes.
- **DM3/DM4 save tables** were not located (they are not the simple `(address, length)` form), so their
  `$FFD9`/`$FFD7` deck capacity rests on the handler and on published RAM maps.
- **The `.bsav` files** in `%APPDATA%\Yu-Gi-Oh! Early Days Collection\` are the emulators' battery saves (each is
  the cartridge RAM size plus 16 bytes); their header was not decoded and no editor was written.

## 8. Tools

Python 3 with Capstone, Unicorn and NumPy; the scripts are in the git-ignored `.docs/probe/`
(`pie.py`/`extract.py` for the archive, `romtab.py` for the hook table, `trace.py` for the handler traces,
`sm83.py` for Game Boy disassembly, `live.py`/`gba.py`/`gscan.py` for the live process). Extracted ROMs live
in the git-ignored `.game/`.
