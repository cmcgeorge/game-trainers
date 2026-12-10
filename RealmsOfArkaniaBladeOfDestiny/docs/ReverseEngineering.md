# Realms of Arkania: Blade of Destiny — Reverse Engineering Notes

Reverse-engineering notes for **Realms of Arkania: Blade of Destiny** (Attic Entertainment Software / Sir-Tech Software, 1992/1993 — German title: *Das Schwarze Auge: Die Schicksalsklinge*), English CD-ROM DOS release **v3.09** as shipped by GOG (`C:\Program Files (x86)\GOG Galaxy\Games\Realms of Arkania`).

Every offset and structure documented here was recovered from:
1. Static analysis and headless Ghidra 12.1.2 disassembly of `BLADEM.EXE` and `GEN.EXE`.
2. Direct binary extraction of `BLADE.DAT` using the 308-entry internal filename directory embedded in `BLADEM.EXE` (`DGROUP:0x525B`).
3. Byte-for-byte alignment against the shipped character files (`ARBOSH.CHR`, `RHENAYA.CHR`, `HJALDIS.CHR`, `TALIMEE.CHR`, `TAMION.CHR`, `YARANO.CHR`) and save game (`START___.GAM`).
4. Cross-referencing with the community *Bright Eyes* (`bright_eyes` / `schick` v3.02de rewrite) structural disassembly.
5. **Live verification against DOSBox 0.74** running `BLADEM.EXE`: locating `DGROUP`, resolving guest linear address `0` via the emulated BIOS Data Area, following the far pointer at `DGROUP:0xBC28` to the 7-slot hero roster on the far heap, and reading both the 6 starting heroes and the Thorwal world state (`town = 1`, `X = 9`, `Y = 8`, `17 Praios 15 Hal`).

---

## 1. Executables & Ghidra 12.1.2 Analysis

### 1.1 File Inventory

| File | Size (bytes) | Description |
|---|---:|---|
| `BLADEM.EXE` | 553,696 (`0x872E0`) | Main game engine (English v3.09), Borland C++ 1991 16-bit real-mode MZ + VROOMM overlays |
| `GEN.EXE` | 61,012 (`0xEE54`) | Standalone character generator, Borland C++ 1991 16-bit real-mode MZ |
| `INTRO.EXE` | 46,456 (`0xB578`) | Intro sequence player |
| `SOUND.COM` | 15,764 (`0x3D94`) | Sound driver TSR |
| `BLADE.DAT` | 4,723,042 (`0x481182`) | Master resource archive containing 305 packed game assets (`ITEMS.DAT`, `ITEMNAME`, `TEXT.LTX`, `MONNAMES`, maps, graphics, LTX strings) |
| `START___.GAM` | 19,212 (`0x4B0C`) | Shipped starting save game in Thorwal (6 heroes, 17 Praios 15 Hal, 08:03) |
| `*.CHR` | 1,754 (`0x06DA`) each | Individual hero files (`ARBOSH.CHR`, `RHENAYA.CHR`, `HJALDIS.CHR`, `TALIMEE.CHR`, `TAMION.CHR`, `YARANO.CHR`) |

### 1.2 MZ Header & Borland VROOMM Overlay Structure (`BLADEM.EXE`)

`BLADEM.EXE` is **not** compressed with LZEXE or PKLITE. Its MZ header (`e_cparhdr = 0x0220`, header size `0x2200 = 8,704` bytes) declares:
- **Base Resident MZ Image**: `e_cp = 304` pages (`155,472` bytes, file offsets `0x00000..0x25F4F`), with `1,827` relocations (`e_crlc = 1827` at `0x003E`), entry point `CS:IP = 0000:0000`, initial stack `SS:SP = 22CD:1000`.
- **Borland VROOMM Overlay Section (`FBOV`)**: Immediately following the resident image at file offset **`0x25F50`** is a `398,224`-byte (`0x61390`) Borland `FBOV` overlay payload (`553,696 - 155,472 = 398,224` bytes) containing the dynamically swapped game modules (save/load, town locations, shops, temples, tavern, travel, dungeons, combat, spellcasting, and status screens).

Running Ghidra 12.1.2 headless (`analyzeHeadless.bat`) against both executables (`x86:LE:16:Real Mode`, image base `1000:0000`) yields:
- **`GEN.EXE`**: **351 functions** across 7 code blocks (`CODE_0` `1000:0000..3479`, `CODE_1` `1347:000a..76cf`, …, `CODE_6` `1c0a:0000..23b3`) and 1 data block (`DATA` `1c0a:23b4..4843`, size `0x2490`).
- **`BLADEM.EXE`**: **568 functions** in the resident image across 124 segment blocks:
  - Resident code segments `CODE_0` (`1000:0000`, size `0x47C1`) through `CODE_11` (`20c6:0009`, size `0x1257`).
  - VROOMM overlay stub segments `CODE_12` (`21ec:0000`) through `CODE_116` (`2468:0000`) — 105 small thunk segments (`0x10..0xF0` bytes each, starting with `CD 3F` = `INT 3Fh` Borland overlay manager call).
  - **`CODE_117` (`246b:0000..246b:bb1f`, size `0xBB20` = 47,904 bytes)**: the single resident data segment **`DGROUP`**, starting at image paragraph **`0x146B`** (Ghidra segment `1000 + 146B = 246B`, file offset `0x2200 + 0x146B0 = 0x168B0`).

### 1.3 `DGROUP` Proof & Startup Sequence

At the entry point `0000:0000` (file offset `0x02200`):

```nasm
0000:0000  BA 6B 14        mov dx, 0x146B      ; relocated DGROUP paragraph
0000:0003  2E 89 16 E3 01  mov cs:[0x01E3], dx ; save DGROUP in CS
0000:0008  B4 30           mov ah, 0x30        ; DOS Get Version
0000:000A  CD 21           int 0x21
0000:000C  8B 2E 02 00     mov bp, [0x0002]    ; PSP top of memory
0000:0010  8B 1E 2C 00     mov bx, [0x002C]    ; PSP environment seg
0000:0014  8E DA           mov ds, dx          ; DS = DGROUP
```

Because `DGROUP` starts at image paragraph `0x146B`, every initialized global in `DGROUP` has a fixed relationship to `BLADEM.EXE`:

$$\text{file\_offset} = \text{0x168B0} + \text{dgroup\_offset} \quad (\text{for } 0 \le \text{dgroup\_offset} < \text{0xBB20})$$

Uninitialized BSS variables (including the heap pointer table at `DGROUP:0xBC28`) sit immediately above `0xBB20` in the same `DGROUP` segment.

---

## 2. Live Memory Architecture & Automatic Location

### 2.1 Why Static `DGROUP` Anchors Are Not Enough on Their Own

In *Realms of Arkania: Blade of Destiny*, world state (clock, calendar, current town/dungeon, party X/Y coordinates, facing direction, group splits, and merchant/quest state) lives directly inside **`DGROUP`** at `DGROUP:0x2B5C..0x429B`.

However, the **7-slot hero roster** (`7 × 1,754 = 12,278` bytes) does **not** sit inside `DGROUP`. Disassembly of the memory initialization routine in the overlay at file offset `0x85CD2` reveals how the game allocates the roster at startup:

```nasm
; File offset 0x85DAE — Allocate 7 hero slots (7 * 0x06DA = 0x2FF6 = 12,278 bytes)
0x85DAE:  6A 00              push 0x0000         ; high word of size = 0
0x85DB0:  68 F6 2F           push 0x2FF6         ; low word of size  = 12,278 bytes
0x85DB3:  9A 7F 00 4A 22     call far 224A:007F  ; schick_alloc_far(12278) -> DX:AX
0x85DB8:  59                 pop cx
0x85DB9:  59                 pop cx
0x85DBA:  A3 28 BC           mov [0xBC28], ax    ; DGROUP:0xBC28 = offset
0x85DBD:  89 16 2A BC        mov [0xBC2A], dx    ; DGROUP:0xBC2A = segment
```

Across the resident code and overlays, more than **500 instruction sites** index a hero slot `i` (`0..6`) using the exact sequence:

```nasm
69 C0 DA 06        imul ax, ax, 0x06DA      ; slot_offset = slot_index * 1754
C4 1E 28 BC        les  bx, [0xBC28]        ; ES:BX = hero_buffer (from DGROUP:0xBC28)
03 D8              add  bx, ax              ; ES:BX = &heroes[slot_index]
```

### 2.2 Constant `DGROUP` Anchors

`DGROUP` contains multiple immutable ASCII/binary anchors whose relative offsets are invariant:

| Anchor | `DGROUP` Offset | File Offset | Length | Bytes / Content |
|---|---:|---:|---:|---|
| Archive Table Head (Primary) | `0x525B` | `0x1BB0B` | 31 | `"PLAYM_UK\0KDBACK.DAT\0KCBACK.DAT\0"` |
| Borland Copyright Banner | `0x0004` | `0x168B4` | 43 | `"Borland C++ - Copyright 1991 Borland Intl.\0"` |
| Pause String | `0x42B0` | `0x1AB60` | 10 | `"P A U S E\0"` |
| Version String | `0x4506` | `0x1ADB6` | 12 | `"DSA VERSION\0"` |
| Version Number (`3.09`) | `0x4518` | `0x1ADC8` | 10 | `"3.09\0\0\x01\x01\x03\x00"` |
| Archive Filename | `0x49C7` | `0x1B277` | 10 | `"BLADE.DAT\0"` |
| Save Wildcard | `0x43DC` | `0x1AC8C` | 6 | `"*.gam\0"` |

### 2.3 Resolving `DGROUP:0xBC28` via the Emulated BIOS Data Area

Because `DGROUP:0xBC28` stores a 16-bit real-mode far pointer (`seg:off`), converting `(seg << 4) + off` into a Windows host address requires knowing where **guest linear address `0`** begins inside DOSBox's allocated RAM block (`MemBase`).

As proved in `LegendOfFaerghailTrainer` and `Space1889Trainer`, DOSBox pads its guest allocation so `MemBase` is at a small offset into the large (~16 MB) committed host region. At guest linear `0x00400` (`0040:0000`, the emulated PC BIOS Data Area):
- `0040:0000` (linear `0x400`) holds `uint16` `0x03F8` (`COM1` I/O port base).
- `0040:0013` (linear `0x413`) holds `uint16` `0x0280` (`640` KB conventional memory size).
- Furthermore, since `DGROUP` itself is a real-mode paragraph segment (`DS`), its guest linear address `dgroupHost - guestBase` must be a multiple of 16 (`(dgroupHost - guestBase) & 0x0F == 0`) lying in conventional memory (`0x01000 .. 0x9FFFF`).

Once `guestBase` is pinned:
1. Read `uint16 offset` at `dgroupHost + 0xBC28` and `uint16 segment` at `dgroupHost + 0xBC2A`.
2. Compute `partyGuestLinear = (segment << 4) + offset`.
3. Confirm `0x01000 <= partyGuestLinear <= 0x9FFFF - (7 * 1754)`.
4. Compute `partyHostAddress = guestBase + partyGuestLinear`.

**Live Verification Result**:
Against DOSBox 0.74 running the GOG release of `BLADEM.EXE`:
- `guestBase` located at `0x0FB4E020` (32 bytes into the `0x1001000`-byte host region at `0x0FB4E000`).
- `dgroupHost` located at `0x0FB640F0` (`DS = 0x160D`, guest linear `0x160D0`), passing all validators.
- `DGROUP:0xBC28` read `2E7B:0004` $\rightarrow$ guest linear `0x2E7B4` $\rightarrow$ host `0x0FB7C7D4`.
- All 6 starting heroes (`ARBOSH`, `RHENAYA`, `HJALDIS`, `TALIMEE`, `TAMION`, `YARANO`) and slot 6 (empty NPC guest slot) decoded cleanly at `0x0FB7C7D4 + slot * 0x06DA`.

If the BIOS Data Area cannot be resolved or the far pointer has not been initialized yet, the locator also provides a **structural fallback** that scans readable regions for a contiguous 7-record window (`7 × 1,754` bytes) matching `HeroFormat.LooksLikePartyBuffer`.

---

## 3. Hero Record Format (`struct_hero`, 1,754 / `0x06DA` Bytes)

Each `.CHR` file on disk (`ARBOSH.CHR`, etc.), each hero record inside a `.GAM` save file, and each of the 7 slots at `*[DGROUP:0xBC28]` in live RAM uses the **exact same 1,754-byte (`0x06DA`) binary structure**.

All multi-byte integers are **little-endian**.

### 3.1 Header, Identity, Vital Stats & Economy (`+0x0000 .. +0x00DF`)

| Offset | Size | Type | Field | Notes & Confirmed Values |
|---:|---:|---|---|---|
| `+0x0000` | 16 | `char[16]` | `Name` | Null-terminated ASCII display name (15 chars max + NUL), e.g., `"ARBOSH"` |
| `+0x0010` | 16 | `char[16]` | `Alias` | Null-terminated internal/slot name (matches `.CHR` filename), e.g., `"ARBOSH"` |
| `+0x0020` | 1 | `u8` | `ItemsNum` | Count of occupied inventory slots (`0..23`) |
| `+0x0021` | 1 | `u8` | `Archetype` (`typus`) | `0` = Empty slot, `1` = Jester, `2` = Hunter, `3` = Warrior, `4` = Rogue, `5` = Thorwalian, `6` = Dwarf, `7` = Warlock, `8` = Druid, `9` = Magician, `10` = Green Elf, `11` = Ice Elf, `12` = Silvan Elf |
| `+0x0022` | 1 | `u8` | `Sex` | `0` = Male, `1` = Female |
| `+0x0023` | 1 | `u8` | `HeightCm` | Height in cm (e.g., `137` for Arbosh) |
| `+0x0024` | 2 | `u16` | `WeightOz` | Weight in ounces (160 oz = 10 lbs) |
| `+0x0026` | 1 | `u8` | `Deity` (`god`) | `1` = Praios, `2` = Rondra, `3` = Efferd, `4` = Travia, `5` = Boron, `6` = Hesinde, `7` = Firun, `8` = Tsa, `9` = Phex, `10` = Peraine, `11` = Ingerimm, `12` = Rahja, `13` = Swafnir, `14` = Ifirn |
| `+0x0027` | 1 | `s8` | `Level` | Experience level (`1..21`) |
| `+0x0028` | 4 | `s32` | `Experience` (`ap`) | Adventure Points (AP) |
| `+0x002C` | 4 | `s32` | `Money` | Purse in **Heller** (`10 Heller = 1 Silverthaler`, `100 Heller = 1 Ducat`). E.g., `12000` = `120D 0S 0H` for Arbosh |
| `+0x0030` | 1 | `s8` | `RsBonus1` | Armor Rating (RS) protection from equipped armor |
| `+0x0031` | 1 | `s8` | `RsBonus2` | Additional RS bonus (natural/magic) |
| `+0x0032` | 1 | `s8` | `RsBe` | Armor Encumbrance (BE) |
| `+0x0033` | 1 | `u8` | `BpLeft` | Movement Points (BP) remaining in combat |
| `+0x0034` | 42 | `s8[14][3]` | `Attributes` | **14 Attributes**, 3 signed bytes each: `+0` = `Normal` (base/max), `+1` = `Current` (effective), `+2` = `Mod` (temporary modifier).<br>Indices `0..6` (Positive): `0` CR (Courage), `1` WD (Wisdom), `2` CH (Charisma), `3` DX (Dexterity), `4` AG (Agility), `5` IN (Intuition), `6` ST (Strength).<br>Indices `7..13` (Negative): `7` SN (Superstition), `8` AC (Acrophobia), `9` CL (Claustrophobia), `10` AV (Avarice), `11` NE (Necrophobia), `12` CU (Curiosity), `13` VT (Violent Temper). |
| `+0x005E` | 2 | `s16` | `Le` | Current Life Energy (HP) |
| `+0x0060` | 2 | `s16` | `LeMax` | Maximum Life Energy (Max HP) |
| `+0x0062` | 2 | `s16` | `Ae` | Current Astral Energy (MP) |
| `+0x0064` | 2 | `s16` | `AeMax` | Maximum Astral Energy (Max MP) |
| `+0x0066` | 1 | `s8` | `Mr` | Magic Resistance (MR) |
| `+0x0067` | 1 | `s8` | `AtpaBase` | Base Attack/Parry calculation value (`(IN + AG + ST) / 5`) |
| `+0x0068` | 7 | `s8[7]` | `AtWeapon` | Attack (AT) values for the 7 combat weapon categories (`0` Unarmed, `1` Cutting, `2` Pointed, `3` Swords, `4` Axes, `5` Pole Arms, `6` Two-Handed) |
| `+0x006F` | 7 | `s8[7]` | `PaWeapon` | Parry (PA) values for the 7 combat weapon categories |
| `+0x0076` | 1 | `s8` | `WModAt` | Equipped weapon Attack modifier |
| `+0x0077` | 1 | `s8` | `WModPa` | Equipped weapon Parry modifier |
| `+0x0078` | 1 | `s8` | `WType` | Equipped weapon skill category (`0..6`) |
| `+0x0079` | 1 | `s8` | `AttackType` | Combat stance (`0` = Normal, `2` = Aggressive, `-2` = Cautious) |
| `+0x007A` | 1 | `s8` | `LeRegenMod` | Camp LE regeneration bonus |
| `+0x007B` | 1 | `s8` | `Hunger` | Hunger percentage (`0..100`, `0` = full/sated) |
| `+0x007C` | 1 | `s8` | `Thirst` | Thirst percentage (`0..100`, `0` = quenched) |
| `+0x007D` | 1 | `u8` | `FighterId` | Combat sprite/fighter ID |
| `+0x007E` | 1 | `s8` | `FreeExp` | Unspent stat points |
| `+0x007F` | 1 | `s8` | `SkillUps` | Remaining skill advancement attempts at level-up (`ta_rise`) |
| `+0x0080` | 1 | `u8` | `SlotPos` | Party formation slot (`1..6` for active party, `0` = not in party) |
| `+0x0081` | 4 | `u32` | `TempleDeity` | Temple miracle cooldown timer |
| `+0x0085` | 2 | `u16` | `Viewdir` | Portrait/combat facing |
| `+0x0087` | 1 | `u8` | `GroupNo` | Assigned sub-group (`0..5`) |
| `+0x0088` | 1 | `u8` | `ActionId` | Current combat/camp action |
| `+0x008A` | 1 | `s8` | `EnemyId` | Current combat target ID |
| `+0x008B` | 1 | `u8` | `NpcId` | NPC companion ID (`0` = player hero, `1..6` = NPC in slot 6) |
| `+0x009B` | 1 | `s8` | `Drunk` | Intoxication counter (`0` = sober) |
| `+0x009C` | 1 | `s8` | `Calm` | Calmness / panic modifier |
| `+0x00AA` | 1 | `u8` | `Flags1` | Status bitfield 1: bit0 = `Dead`, bit1 = `Asleep`, bit2 = `Petrified`, bit3 = `Breach`, bit4 = `Chamaelioni`, bit5 = `Renegade`, bit6 = `Unconscious`, bit7 = `Tame` |
| `+0x00AB` | 1 | `u8` | `Flags2` | Status bitfield 2: bit0 = `Dull`, bit2 = `Scared`, bit3 = `Dancing`, bit4 = `Duplicate`, bit6 = `Invisible` |
| `+0x00AE` | 40 | `s8[8][5]` | `Disease` | **8 Disease entries** (5 bytes each at `+0x00AE..+0x00D5`; index `0` at `+0x00AE..+0x00B2` is unused padding, and indices `1..7` at `+0x00B3..+0x00D5` correspond to: `1` Tetanus, `2` Numbskull, `3` Blue Cough, `4` Paralysis, `5` Battlefield Fever, `6` Frostbite, `7` Rabies). Byte `+0` of each 5-byte entry is the status (`0` = healthy, `-1` = infected, `1` = recovering). |
| `+0x00D6` | 50 | `s8[10][5]`| `Poison` | **10 Poison entries** (5 bytes each at `+0x00D6..+0x0107`; index `0` at `+0x00D6..+0x00DA` is unused padding, and indices `1..9` at `+0x00DB..+0x0107` are the 9 poisons). Byte `+0` = status (`0` = none, `-1` = poisoned). |

### 3.2 Skills, Spells, Inventory & Portrait (`+0x0108 .. +0x06D9`)

| Offset | Size | Type | Field | Notes |
|---:|---:|---|---|---|
| `+0x0108` | 52 | `s8[52]` | `Skills` | **52 Skill values** (`-20..20`), indexed `0..51` matching `TEXT.LTX` indices `48..99` (`0` Unarmed .. `51` Perception) |
| `+0x013C` | 1 | `s8` | `SpellUps` | Remaining spell advancement attempts at level-up (`za_rise`) |
| `+0x013D` | 1 | `s8` | `SpellSchool` | Mage specialization school (`0..11`) |
| `+0x013E` | 86 | `s8[86]` | `Spells` | **Spell values** (`-20..20`). Byte `0` (`+0x013E`) is unused padding; indices **`1..85`** (`+0x013F..+0x0193`) correspond 1:1 to `TEXT.LTX` indices `107..191` (`1` Domination .. `85` Calm the Storm) |
| `+0x0194` | 2 | `u16` | `Load` | Carried weight in ounces (recomputed by engine or updated when inventory changes) |
| `+0x0196` | 322 | `ItemSlot[23]` | `Inventory` | **23 Inventory & Equipment slots**, **14 bytes (`0x0E`) each** (`23 × 14 = 322 = 0x0142` bytes, covering `+0x0196..+0x02D7`).<br>Slots `0..6` = Equipped body slots (`0` Head, `1` Arms, `2` Torso, `3` Right Hand / Weapon, `4` Left Hand / Shield, `5` Legs, `6` Feet).<br>Slots `7..22` = 16 Knapsack / Backpack slots. |
| `+0x02D8` | 1,024 | `u8[1024]` | `Portrait` | 32×32 8-bit VGA character portrait bitmap (`0x0400` bytes, `+0x02D8..+0x06D7`) |
| `+0x06D8` | 2 | `u16` | `Padding` | Trailing struct alignment bytes (`0x06D8..0x06D9`) |

### 3.3 14-Byte Inventory Slot Structure (`+0x0196 + slot * 14`)

| Relative Offset | Size | Type | Field | Description |
|---:|---:|---|---|---|
| `+0x00` | 2 | `u16` | `ItemId` | Item ID (`0` = empty, `1..253` = item index into `ITEMNAME` / `ITEMS.DAT`) |
| `+0x02` | 2 | `s16` | `Quantity` | Stack count (for stackable items: arrows, bolts, herbs, rations, torches) or remaining charges |
| `+0x04` | 1 | `u8` | `Flags` | Item instance bitflags: bit0 = `Broken`, bit1 = `HalfEmpty`, bit2 = `Empty`, bit3 = `Magic`, bit4 = `Bit4`, bit5 = `PoisonExp`, bit6 = `PoisonVomic`, bit7 = `MagicRevealed` |
| `+0x05` | 1 | `s8` | `Bf` | Breakage Factor (`BF`) of weapons |
| `+0x06` | 1 | `s8` | `RsLost` | Degraded armor rating points (`0` = pristine) |
| `+0x07` | 1 | `u8` | `LightingTimer` | Burn timer for lit torches/lanterns |
| `+0x08` | 1 | `u8` | `PoisonType` | Weapon poison type (`0` = none) |
| `+0x09` | 1 | `s8` | `PoisonCharges` | Number of poisoned strikes remaining |
| `+0x0A` | 4 | `u8[4]` | `Reserved` | Unused/internal bytes |

---

## 4. Global Game Status Block (`DGROUP:0x2B5C..0x429B` & `.GAM` Save Format)

### 4.1 `.GAM` Save File Layout (`save_game` @ `0x28280`, `load_game` @ `0x27C06`)

Disassembly of `load_game` (file offset `0x27C06`) and `save_game` (file offset `0x28280`) proved the exact binary layout of `.GAM` files (such as `START___.GAM`, 19,212 bytes):

| File Offset | Size | Corresponding `DGROUP` | Description |
|---:|---:|---|---|
| `+0x0000` | 12 (`0x0C`) | `DGROUP:0x4506` | `"DSA VERSION\0"` signature |
| `+0x000C` | 4 (`0x04`) | `DGROUP:0x451E` | Version bytes: `01 01 03 00` |
| `+0x0010` | 4 (`0x04`) | Local `s32` | `ChrSectionOffset` (`uint32` LE file offset where packed `.CHR` records start; `0x000020CA = 8,394` in `START___.GAM`) |
| `+0x0014` | 5,952 (`0x1740`) | `DGROUP:0x2B5C..0x429B` | **Global Game Status Block** (copied verbatim from/to `DGROUP:0x2B5C`) |
| `+0x1754` | 2,442 (`0x098A`) | Dynamic arrays | NPC timers, merchant stock arrays, automap visited bits (`0x1754..ChrSectionOffset-1`) |
| `ChrSectionOffset` | $N \times 1,754$ | `*[DGROUP:0xBC28]` | Contiguous 1,754-byte hero records (`6 × 1,754 = 10,524` bytes in `START___.GAM`; total file size `8,394 + 10,524 = 18,918` or `19,212` with trailing camp/quest state; each hero record is checked by `rec[+0x87]` group number and `rec[+0x80]` party slot) |

Note on `START___.GAM` size (`19,212` bytes vs `8,394 + 6 × 1,754 = 18,918` bytes):
In `START___.GAM`, `ChrSectionOffset = 0x20CA (8,394)`, and `19,212 - 8,394 = 10,818` bytes. Let's note why: inside `load_game` (`0x27FDC`), the game reads 1,754 (`0x06DA`) bytes at a time in a loop (`read(handle, hero_slot, 0x06DA)`) while `bytes_read == 0x06DA`! `6 × 1,754 = 10,524` bytes (`0x20CA .. 0x49E5`), followed by `294` trailing bytes (`0x49E6 .. 0x4B0B`, which is less than `0x06DA` or handled before/after). Even better: every hero record inside `.GAM` starts at `ChrSectionOffset + k * 0x06DA` for `0 <= k < TotalHeroes` (`DGROUP:0x2B64`), which matches `START___.GAM` byte-for-byte (`0x20CA + 0*0x6DA = 0x20CA` Arbosh, `+1*0x6DA = 0x27A4` Rhenaya, `+2*0x6DA = 0x2E7E` Hjaldis, `+3*0x6DA = 0x3558` Talimee, `+4*0x6DA = 0x3C32` Tamion, `+5*0x6DA = 0x430C` Yarano)!

### 4.2 World, Location & Calendar Fields in `DGROUP:0x2B5C..0x429B`

Every field in the table below satisfies:

$$\text{gam\_file\_offset} = \text{0x0014} + (\text{dgroup\_offset} - \text{0x2B5C})$$

| `DGROUP` Offset | Status Offset | `.GAM` Offset | Type | Field | Description & `START___.GAM` Value |
|---:|---:|---:|---|---|---|
| `0x2B5D` | `+0x0001` | `+0x0015` | `u8` | `CurrentGroup` | Active group index (`0..5`, value `0`) |
| `0x2B5E` | `+0x0002` | `+0x0016` | `u8[6]` | `GroupMemberCounts` | Member count per group (`06 00 00 00 00 00`) |
| `0x2B64` | `+0x0008` | `+0x001C` | `u8` | `TotalHeroes` | Total active heroes (`6`) |
| `0x2B65` | `+0x0009` | `+0x001D` | `u8` | `Direction` | Facing direction (`0` = North, `1` = East, `2` = South, `3` = West; value `0`) |
| `0x2B66` | `+0x000A` | `+0x001E` | `u8[6]` | `GroupDirections` | Per-group facing direction (`0..3`) |
| `0x2B6C` | `+0x0010` | `+0x0024` | `u16` | `XTarget` | Current party X tile coordinate (`9`) |
| `0x2B6E` | `+0x0012` | `+0x0026` | `u16` | `YTarget` | Current party Y tile coordinate (`8`) |
| `0x2B70` | `+0x0014` | `+0x0028` | `u16[6]` | `GroupX` | Per-group X tile coordinates (`GroupX[CurrentGroup]` mirrors `XTarget`) |
| `0x2B7C` | `+0x0020` | `+0x0034` | `u16[6]` | `GroupY` | Per-group Y tile coordinates (`GroupY[CurrentGroup]` mirrors `YTarget`) |
| `0x2B88` | `+0x002C` | `+0x0040` | `u8` | `LocationType` | Current building/interior type (`0` = None/Street, `2` = Temple in `START___.GAM`) |
| `0x2B89` | `+0x002D` | `+0x0041` | `u8[6]` | `GroupLocationTypes` | Per-group location type |
| `0x2B8F` | `+0x0033` | `+0x0047` | `u8` | `CurrentTown` | Current town index (`0` = Wilderness/Dungeon, `1..52` = Thorwal..Runin Lighthouse; `1` = Thorwal) |
| `0x2B90` | `+0x0034` | `+0x0048` | `u8[6]` | `GroupTowns` | Per-group town index |
| `0x2B96` | `+0x003A` | `+0x004E` | `u8` | `DungeonIndex` | Current dungeon ID (`0` = None, `1..15` = dungeon) |
| `0x2B97` | `+0x003B` | `+0x004F` | `u8[6]` | `GroupDungeons` | Per-group dungeon ID |
| `0x2B9D` | `+0x0041` | `+0x0055` | `u8` | `DungeonLevel` | Current dungeon floor |
| `0x2BAB` | `+0x004F` | `+0x0063` | `u16` | `XPrev` | Previous/return X coordinate (`9`) |
| `0x2BAD` | `+0x0051` | `+0x0065` | `u16` | `YPrev` | Previous/return Y coordinate (`9`) |
| `0x2BE3` | `+0x0087` | `+0x009B` | `s32` | `TimeOfDay` | In-game clock ticks since midnight (`0 .. 129,599`; `5,400` ticks = 1 hour, `90` ticks = 1 minute; `43,504` = `08:03:24` in `START___.GAM`) |
| `0x2BE7` | `+0x008B` | `+0x009F` | `s8` | `DayOfWeek` | Day of week (`0` = Rohalday, `1` = Fireday, `2` = Waterday, `3` = Windsday, `4` = Earthday, `5` = Martketday, `6` = Praiosday; `4` in `START___.GAM`) |
| `0x2BE8` | `+0x008C` | `+0x00A0` | `s8` | `DayOfMonth` | Day of month (`1..30`, or `1..5` in Nameless Days; `17` in `START___.GAM`) |
| `0x2BE9` | `+0x008D` | `+0x00A1` | `s8` | `Month` | Aventurian month (`1..12` = Praios..Rahja, `13` = Nameless Days; `1` = Praios in `START___.GAM`) |
| `0x2BEA` | `+0x008E` | `+0x00A2` | `s8` | `Year` | Year in Hal (`15` Hal in `START___.GAM`) |

### 4.3 Important Detail on Coordinate & Group Synchronization (`0x3F010`)

Disassembly of the group-state sync routine at `0x3F010` shows that when the game saves or switches groups, it copies `Direction` (`0x2B65`), `XTarget` (`0x2B6C`), and `YTarget` (`0x2B6E`) into `GroupDirections[CurrentGroup]`, `GroupX[CurrentGroup]`, and `GroupY[CurrentGroup]`. Conversely, when restoring group state (`0x3EC20`), it copies the per-group array entry back into the active globals.

Therefore, when modifying the party's coordinates or direction (either in live memory or in a `.GAM` file):
- Write both `XTarget`/`YTarget` (`0x2B6C`/`0x2B6E`) **and** the active group's slot `GroupX[CurrentGroup]`/`GroupY[CurrentGroup]` (`0x2B70 + 2*g`, `0x2B7C + 2*g`) so that neither a step nor a group switch reverts the position, while leaving `XPrev`/`YPrev` (`0x2BAB`/`0x2BAD`) untouched so building exit return coordinates are preserved.
- Never rewrite `CurrentTown` across maps on its own in live memory while inside a building (`LocationType != 0`), because town tilemaps are loaded on town entry. Same-map coordinate changes (`X`, `Y`, `Direction`) and calendar/clock edits are completely safe.

---

## 5. `BLADE.DAT` Archive Format & Extracted Game Tables

### 5.1 Archive Directory Structure

`BLADE.DAT` (`4,723,042` bytes) starts with a flat table of **308** little-endian `uint32` file offsets (`0x0000..0x04CF`, where the first entry is `0x000004D0 = 308 × 4`).

The archive itself stores no filenames. Instead, `BLADEM.EXE` stores the 308 null-terminated C-strings sequentially at file offset **`0x1BB0B`** (`DGROUP:0x525B`, length `3,287` bytes, ending with `"FX18.VOC\0"` at `0x1C7E1`). Three entries in that table (indices `154`, `155`, and `158`) are empty strings (`"\0"`) whose corresponding offsets in `BLADE.DAT` repeat the next file's offset (zero-length entries). Keeping those three empty entries preserves exact 1:1 alignment across all 308 slots:
- Slot `208`: `ITEMNAME` (offset `0x37F42A`, size `3,818` bytes) — 254 null-terminated English item names (`0..253`).
- Slot `220`: `ITEMS.DAT` (offset `0x3904EA`, size `3,060` bytes) — 255 × 12-byte item property records (`0..254`).
- Slot `209`: `MONNAMES` (offset `0x380314`, size `949` bytes) — 78 null-terminated monster names.
- Slot `14`: `TEXT.LTX` (offset `0x02C308`, size `25,245` bytes) — 836 null-terminated English UI and reference strings (classes, deities, skills, spells, spell schools, towns, weekdays, diseases, and attributes).

(Slot numbers, offsets and sizes re-measured against the GOG `BLADE.DAT` / `BLADEM.EXE`; `FormatCheck` re-reads `ITEMNAME`/`ITEMS.DAT` this way and compares every `ItemBook` row with them. Item `i` is `ITEMNAME` string `i` and `ITEMS.DAT` record `i`; Grimring is **181** — `"THE SWORD GRIMRING.."`, a magic sword — and `BLADEM.EXE` itself compares item IDs against `0xB5` at file offsets `0x2FCE5` (right-hand slot, hero `+0x1C0`) and `0x36E50` (the `+5` damage bonus), never against `0xAF` = 175, which is an `AMULET`.)

### 5.2 Item Pluralization Grammar (`ITEMNAME`)

Strings in `ITEMNAME` use Attic's dot-delimited grammar template so the engine can render singular and plural forms from one string:
- `"SWORD..S"` $\rightarrow$ singular `"SWORD"`, plural `"SWORDS"`
- `"TORCH.ES"` $\rightarrow$ singular `"TORCH"`, plural `"TORCHES"`
- `"THROWING AX.E.ES"` $\rightarrow$ singular `"THROWING AXE"`, plural `"THROWING AXES"`
- `"PAIR.S. OF BOOTS"` $\rightarrow$ singular `"PAIR OF BOOTS"`, plural `"PAIRS OF BOOTS"`

In general, splitting a raw item name on `"."` into parts `p[0], p[1], p[2]`:
- If there are 3 parts (`p[0].p[1].p[2]`): singular is `p[0] + p[1]`, plural is `p[0] + p[2]`.
- If there are 2 parts (`p[0].p[1]`): singular is `p[0]`, plural is `p[0] + p[1]`.
- If there is 1 part: singular and plural are identical.

### 5.3 `ITEMS.DAT` 12-Byte Record Layout

Each of the 254 defined items (`0..253`, terminated by an `0xFF`-filled sentinel at index `254`) occupies 12 bytes in `ITEMS.DAT`:

| Offset | Size | Type | Field | Description |
|---:|---:|---|---|---|
| `+0x00` | 2 | `u16` | `IconId` | Inventory icon index |
| `+0x02` | 1 | `u8` | `CategoryFlags` | Bitfield: `0x01` = Armor, `0x02` = Weapon, `0x04` = Usable/Readable, `0x08` = Food/Drink, `0x10` = Stackable, `0x20` = Herb/Potion, `0x40` = Personal/Special, `0x80` = Undroppable/Quest |
| `+0x03` | 1 | `u8` | `Subtype` | For Armor (`0x01`): body slot (`0` Head, `1` Arms, `2` Torso, `4` Shield, `5` Legs, `6` Feet). For Weapons (`0x02`): weapon skill (`0` Unarmed .. `6` Two-Handed, `7` Missile, `8` Thrown) |
| `+0x04` | 1 | `u8` | `TableIndex` | Index into `WEAPONS.NVF` / `ARMOR.DAT` / `POTIONS` sub-table |
| `+0x05` | 2 | `u16` | `WeightOz` | Item weight in ounces |
| `+0x07` | 1 | `u8` | `PriceUnit` | Currency multiplier (`1` = Heller, `10` = Silverthaler, `100` = Ducats) |
| `+0x08` | 2 | `u16` | `BasePrice` | Base shop price in `PriceUnit`s |
| `+0x0A` | 1 | `u8` | `Rarity` | Shop availability / rarity value |
| `+0x0B` | 1 | `u8` | `MagicFlag` | `1` = innate magic item (e.g., `THE SWORD GRIMRING` #181, `GIRDLE OF MIGHT` #183, `MAGIC BREADBAG` #184), `0` = mundane |
