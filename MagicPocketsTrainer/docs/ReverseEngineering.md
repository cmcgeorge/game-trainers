# Magic Pockets — Reverse-Engineering Notes

Target: **Magic Pockets** (Renegade Software / The Bitmap Brothers, 1991, MS-DOS).

---

## 1. Executable & Asset Compression (`RNC\x01`)

Inspecting the game directory reveals that `POCKETS.EXE` (49,150 bytes), `SETUP.EXE` (22,298 bytes), and all 19 data files in `DATA\` (`LEVEL0.PIN`, `NEW1.PIN`..`NEW9.PIN`, `PLAYER.PIN`, `SOUNDBNK.PIN`, `SPRITES.PIN`, `TUNE.PIN`, `CHAR2.PAK`, `EFFECTS.PAK`, `INTRO.PAK`, `MAP.PAK`, `SPR2.PAP`) are compressed with **Rob Northern Computing ProPack Method 1**:

- `POCKETS.EXE` starts with a DOS MZ header (`0x50` bytes) followed by an x86 real-mode RNC Method 1 unpacker stub (`0x0050..0x0263`). At file offset `0x0264`, the embedded `RNC\x01` stream begins:
  - Magic: `52 4E 43 01` (`"RNC\x01"`)
  - Unpacked size (big-endian `uint32`): `0x0006D6F2` (448,242 bytes)
  - Packed size (big-endian `uint32`): `0x0000BD7A` (48,506 bytes)
  - Unpacked CRC-16 (big-endian `uint16`): `0xD287`
  - Packed CRC-16 (big-endian `uint16`): `0xAC5E`
- Decompressing the `RNC\x01` stream produces the exact 448,242-byte (`0x6D6F2`) resident binary image with CRC-16 `0xD287`.

---

## 2. Segment Architecture (`DGROUP` at `load_seg + 0x5DCD`)

Disassembling the unpacked image from `0000:0000`:

```asm
0000:002B  01 AF B8 CD    ; relocatable setup
0000:002D  B8 CD 5D       mov  ax, 0x5DCD       ; patched with load_seg at unpack time
0000:0030  8E D8          mov  ds, ax
0000:0032  8E C0          mov  es, ax
0000:0034  A3 74 8C       mov  [0x8C74], ax     ; saves DGROUP segment at DGROUP:0x8C74
```

- Code and graphics buffers occupy linear offsets `0x00000..0x5DCCF` (384,208 bytes).
- **`DGROUP` starts at linear offset `0x5DCD0`** (paragraph `0x5DCD`) and runs to the end of the unpacked image at `0x6D6F2` (`0xFA22` = 64,034 bytes).
- Because `DS` remains pointed at `DGROUP` throughout the game loop, every global variable and string literal has a constant `DGROUP` offset.

---

## 3. Static `DGROUP` Anchors & Corroborating Validators

Within `DGROUP` (`file_offset = 0x5DCD0 + dgroup_offset`), the following static tables sit at fixed offsets:

| `DGROUP` Offset | Unpacked File Offset | Contents | Role |
|---|---|---|---|
| `0x8CAB` | `0x6697B` | `"data\soundbnk.pin\0data\player.pin"` | **Primary Anchor** (156 bytes after the live state window) |
| `0x8D4A` | `0x66A1A` | `"Error - Sound card not installed."` | **Validator 1** |
| `0x8D6F` | `0x66A3F` | `"Error - Disk fault."` | **Validator 2** |
| `0xED6A` | `0x6CA3A` | `"_@1234567890____QWERTYUIOP__\|_ASDFGHJKL"` | **Validator 3** (104-byte scancode-to-ASCII table read by `0000:1E6C`) |
| `0xF912` | `0x6D5E2` | `"data\level0.pin\0data\new1.pin"` | **Validator 4** (stage asset table) |

---

## 4. Live State Window (`DGROUP:0x8B75..0x8C0D`, 153 bytes)

Every game state variable was traced in the 16-bit disassembly (`0000:0700..0000:5950`):

| `DGROUP` Offset | Type | Field | Disassembly Evidence |
|---|---|---|---|
| `0x8B75` | `uint16` LE | **Score** | Added to by `0000:09B4` (`add [0x8B75], ax`); formatted into 5 decimal digits at `0000:0A10` by dividing against `[1, 10, 100, 1000, 10000]` at `DGROUP:0xEDCC..0xEDD4` and writing HUD glyphs (`+0xBC`) to `DGROUP:0xE6C4..0xE6C8`. |
| `0x8B79` | `uint16` LE | **High Score** | Compared against `[0x8B75]` at `0000:0B2F` (`cmp ax, [0x8B79]`) and updated on game over. |
| `0x8B7F` | `uint16` LE | **Next 1,000-Pt Bonus Threshold** | Initialized to `0x03E8` (1,000) at `0000:0B82`; when `[0x8B75] >= [0x8B7F]` at `0000:09E1`, adds `0x03E8`, calls `0000:0A89`, and if threshold reaches `0x2710` (10,000) at `0000:09F9`, increments `[0x8C0A]` (Lives). |
| `0x8B83` | `uint16` LE | **Star Spawn Threshold 1** | Advances in steps of `0x0032` (50 pts) at `0000:09C0`. |
| `0x8B85` | `uint16` LE | **Star Spawn Threshold 2** | Checked against `[0x8B83]` at `0000:5175` to spawn bonus stars every 50 points. |
| `0x8B89` | `uint16` LE | **World** | `0` = Demo/Attract, `1` = Cave, `2` = Jungle, `3` = River, `4` = Mountain (`0000:077D`, `0000:0B6A`). |
| `0x8B8B` | `uint16` LE | **Stage / Section** | `1..9`; incremented on stage clear at `0000:0753` (`inc word [0x8B8B]`). |
| `0x8B8F` | `byte` | **Weapon Charge Countdown** | Decremented while Fire is held (`0000:22E7`); when it reaches `1`, resets to `[0x8B90]` and adds `[0x8B93]` to `[0x8B91]`. |
| `0x8B90` | `byte` | **Weapon Charge Delay** | Initialized to `6` at `0000:0C42`; pickup `0x18` (`0000:588F`) subtracts `2` down to a minimum of `2` (`cmp byte [0x8B90], 2`). |
| `0x8B91` | `byte` | **Current Weapon Charge** | Clamped to `0x1F` (31) at `0000:22FE`; determines projectile size at `0000:230B..2328` (`<8` small `0x17`, `<16` medium `0x18`, `<24` large `0x19`, `>=24` max whirlwind `0x1A`). |
| `0x8B93` | `byte` | **Weapon Charge Step** | Initialized to `1` at `0000:0C47`; pickup `0x19` (`0000:58A6`) increments up to `3` (`cmp byte [0x8B93], 3`). |
| `0x8B97` | `byte` | **Player Weapon Type** | Initialized to `4` (Cave Whirlwind) at `0000:0C4C`. |
| `0x8B98` | `byte` | **Active Suit / Vehicle State** | `0x00` = Normal (On Foot), `0x01`/`0x03` = Bicycle, `0x15` = Space Hopper, `0x1A` = Diving Helmet, `0x21`/`0x41`/`0x43` = Super Cape Flight (`0000:0738`, `0000:221C`). |
| `0x8BA1` | `byte` | **Player Status / Invulnerability Timer** | Set to `0x66` (102 ticks) on spawn/teleport (`0000:0C47`, `0000:072E`); `0` = normal vulnerable; `0x45` = dying animation (`0000:21FA`, `0000:45DF`). |
| `0x8BA4` | `byte` | **Super Bonus Trigger** | Set to `1` by pickup `0x67` at `0000:58FB`; checked at `0000:22C0` to trigger `0000:0A89`. |
| `0x8BA5` | `byte` | **Pause Flag** | Toggled by `not byte [0x8BA5]` when `'P'` is pressed at `0000:093B`. |
| `0x8BAA` | `byte` | **Control Mode** | `0xFF` = live player control, `0x01` = recorded demo playback, `0x00` = demo recording (`0000:06DB`, `0000:075B`). |
| `0x8BAC` | `byte` | **Timer Sub-Ticks** | `0..49`; decremented by 50 Hz timer ISR at `0000:1E50`; wraps to `0x31` (49) every second. |
| `0x8BAD` | `byte` | **Timer Seconds** | `0..59`; decremented by ISR at `0000:1E57`; wraps to `0x3B` (59) every minute. Pickup `0x2E` adds `15` seconds at `0000:56F5`. |
| `0x8BAE` | `byte` | **Timer Minutes** | `0..59`; decremented by ISR at `0000:1E60`. |
| `0x8BB1` | `byte` | **Power-Up Tier** | `0..3`; incremented by toy pickup `0x1B` at `0000:57BD` (`cmp byte [0x8BB1], 3`). |
| `0x8BB3` | `byte` | **Player Damage Counter** | Cleared on spawn (`0000:0B92`); incremented on hazard/enemy hit at `0000:45D1` and `0000:263A`. |
| `0x8BF0` | `uint16` LE | **Candy / Sweet Charge** | `0..100`; when `>= 0x64` (100) at `0000:4000`, resets to `0` and spawns a major bonus item. |
| `0x8BF2` | `uint16` LE | **Next Shot Size** | `0x17`..`0x1A`, set from `[0x8B91]` at `0000:230B..2328`. |
| `0x8BFE` | `uint16` LE | **Gold Stars Collected** | `0..6`; incremented by star pickup `0x14` at `0000:5795` (`cmp word [0x8BFE], 6`) and drawn to the HUD star bar (`DGROUP:0xE6CE`). |
| `0x8C02` | `byte` | **Smart Bomb Charges** | Set to `4` at `0000:0A90`; `+5` added by pickup `0x1A` at `0000:57E4`. |
| `0x8C03` | `byte` | **Pocket Special Item** | `0x00` = Empty, `0x0E` = Bubblegum, `0x1B` = Teleport, `0x1D` = Snowstorm, `0x27` = Laser, `0x40` = Smart Bomb (`0000:402E..4076`). |
| `0x8C09` | `byte` | **Teleport Charges** | Increment by `1` on pickup `0x1F` at `0000:5805`; decremented when used at `0000:4065`. |
| `0x8C0A` | `byte` | **Lives** | Initialized at `0000:0B5F..0B64`; decremented on death at `0000:4635`; incremented by extra-life pickup `0x66` at `0000:58D2` and 10,000-pt bonus at `0000:09FE`; rendered to HUD at `0000:4733`. |
| `0x8C0D` | `byte` | **Golden Chalices** | Increment by `1` on pickup `0x56` at `0000:56E4`. |

---

## 5. Pickup Entity Dispatcher (`0000:56D5..5920`)

When the Bitmap Brothers Kid touches an item sprite (`[SI+0x12]`), the dispatcher at `0000:56D5` branches on the entity type code:

- `0x14` (`0000:5783`): **Gold Star** — increments `DGROUP:0x8BFE` up to 6 and lights the next HUD star icon.
- `0x16` (`0000:584B`): **Toy / Coin Pickup** — awards score via `0000:5927`.
- `0x17` (`0000:5872`): **Bonus Treasure** — awards score and clears pickup state.
- `0x18` (`0000:588F`): **Fast Charge Rate Power-Up** — subtracts `2` from `DGROUP:0x8B90` (minimum `2`).
- `0x19` (`0000:58A6`): **Charge Power Step-Up** — increments `DGROUP:0x8B93` up to `3`.
- `0x1A` (`0000:57CD`): **Smart Bomb Pack** — adds `5` to `DGROUP:0x8C02` and sets `DGROUP:0x8C03 = 0x40`.
- `0x1B` (`0000:57B1`): **Toy Power-Up** — increments `DGROUP:0x8BB1` up to `3`.
- `0x1F` (`0000:57F2`): **Teleport Pickup** — increments `DGROUP:0x8C09` and sets `DGROUP:0x8C03 = 0x1B`.
- `0x20` (`0000:580D`): **Snowstorm / Freeze Pickup** — sets `DGROUP:0x8C03 = 0x1D`.
- `0x21` (`0000:582C`): **Bubblegum Pickup** — sets `DGROUP:0x8C03 = 0x0E`.
- `0x2D` (`0000:5768`): **Silver Star** — awards bonus points.
- `0x2E` (`0000:56F5`): **Alarm Clock** — adds `15` seconds to `DGROUP:0x8BAD` (carrying into `0x8BAE` minutes).
- `0x56` (`0000:56E4`): **Golden Chalice** — increments `DGROUP:0x8C0D`.
- `0x66` (`0000:58BC`): **Extra Life (Cap)** — increments `DGROUP:0x8C0A` and refreshes the HUD life digit.
- `0x67` (`0000:58E8`): **Super Power Star** — sets `DGROUP:0x8BA4 = 1` (triggers the 1,000-pt weapon/bomb upgrade at `0000:0A89`).
