# Magic Pockets — Live Trainer

A WPF (.NET 8) live-memory trainer for the 1991 Bitmap Brothers / Renegade Software DOS action-platformer **Magic Pockets**. It attaches to the running emulator (DOSBox / DOSBox-X), locates `POCKETS.EXE`'s single data segment (`DGROUP`) via static string anchors and corroborating validators, and reads/writes all player state live — Lives, Damage Taken, Invulnerability Timer, Score, High Score, Gold Stars, Golden Chalices, Candy Charge, Whirlwind Weapon Charge, Charge Rate/Step, Power-Up Tier, Pocket Special Item, Smart Bomb and Teleport Charges, Suit/Vehicle State, World/Stage, and the Stage Countdown Timer — with per-field **freeze** toggles and one-click **max** actions.

**Playing the game?** The player's guide (walkthrough, reference tables, tips and any built-in cheats) is [docs/MagicPockets.md](../docs/MagicPockets.md).

> Single-player cheat tool for your own game. Nothing here touches other machines or online services.

All offsets were reverse-engineered directly from the unpacked `POCKETS.EXE` 16-bit x86 disassembly (after decompressing the Rob Northern Computing ProPack `RNC\x01` container). Every constant is pinned to its exact `CS:IP` instruction operand and carries a **[Static]** confidence marker. See [docs/ReverseEngineering.md](docs/ReverseEngineering.md) and [docs/StrategyGuide.md](docs/StrategyGuide.md).

---

## Quick start

1. **Launch Magic Pockets** in DOSBox or DOSBox-X (`POCKETS.EXE`).
2. **Build & run the trainer:**
   ```powershell
   .\Run.ps1
   ```
   This builds Release and launches `MagicPocketsTrainer.exe`, which requests administrator rights via UAC so it can call `ReadProcessMemory` / `WriteProcessMemory` on the emulator.
3. **Attach:** pick your DOSBox / DOSBox-X process from the dropdown and click **Attach & Locate**. The locator sweeps guest RAM for the asset filename table at `DGROUP:0x8CAB`, verifies at least two of four corroborating `DGROUP` literals, validates the 153-byte live state window (`DGROUP:0x8B75..0x8C0D`), and begins polling every 250 ms.
4. **Edit:** change any field in the **Live Trainer** tab. Each edit writes only the 1 or 2 bytes belonging to that field so the game's 50 Hz interrupt timer is never overwritten with stale adjacent bytes.

---

## What it can edit

The trainer maps a **153-byte** (`0x99`) contiguous player-state window inside `DGROUP` (`0x8B75..0x8C0D`):

- **Player Vitals & Score**
  - **Lives** (`DGROUP:0x8C0A`, `byte`) — decremented on death at `0000:4635`, incremented by extra-life pickups (`0x66`) at `0000:58D2` and 10,000-point thresholds at `0000:09FE`.
  - **Damage Taken** (`DGROUP:0x8BB3`, `byte`) — incremented on enemy contact at `0000:45D1` and `0000:263A`.
  - **Invulnerability / Status Timer** (`DGROUP:0x8BA1`, `byte`) — `0x66` (102 ticks) grants spawn/teleport invulnerability (`0000:0C47`/`072E`); `0` is normal vulnerable; `0x45` is dying.
  - **Score & High Score** (`DGROUP:0x8B75` / `0x8B79`, `uint16` LE) — rendered into 5 HUD digits via the divisor table `[1, 10, 100, 1000, 10000]` at `DGROUP:0xEDCC` (`0000:0A10`).
  - **Gold Stars Collected** (`DGROUP:0x8BFE`, `uint16` LE, `0..6`) — incremented by star pickup `0x14` at `0000:5795`; collecting 6 lights the HUD star row for the end-of-stage bonus.
  - **Golden Chalices** (`DGROUP:0x8C0D`, `byte`) — incremented by chalice pickup `0x56` at `0000:56E4`.
  - **Candy / Sweet Charge** (`DGROUP:0x8BF0`, `uint16` LE, `0..100`) — spawns a major bonus item when it reaches `100` (`0x64`) at `0000:4000`.
- **Whirlwind Weapon & Pocket Items**
  - **Weapon Charge** (`DGROUP:0x8B91`, `byte`, `0..31`) — holding Fire charges the attack (`<8` small, `<16` medium, `<24` large, `>=24` maximum whirlwind/ground-pound at `0000:22FE..2328`).
  - **Charge Rate Delay** (`DGROUP:0x8B90`, `byte`, `2..6`) — ticks between charge increments (`6` default, reduced by `2` down to `2` = fastest by power-up `0x18` at `0000:588F`).
  - **Charge Step** (`DGROUP:0x8B93`, `byte`, `1..3`) — charge added per step (`1` default, raised to `3` = fastest by power-up `0x19` at `0000:58A6`).
  - **Power-Up Tier** (`DGROUP:0x8BB1`, `byte`, `0..3`) — incremented by toy pickup `0x1B` at `0000:57BD`.
  - **Pocket Special Item** (`DGROUP:0x8C03`, `byte`) — `0x00` Empty, `0x0E` Bubblegum, `0x1B` Teleport, `0x1D` Snowstorm, `0x27` Laser, `0x40` Smart Bomb (`0000:402E..4076`).
  - **Smart Bomb Charges** (`DGROUP:0x8C02`, `byte`) — set to `4` at `0000:0A90`, `+5` by pickup `0x1A` at `0000:57E4`.
  - **Teleport Charges** (`DGROUP:0x8C09`, `byte`) — incremented by pickup `0x1F` at `0000:5805`, consumed at `0000:4065`.
- **Suit / Vehicle, Stage & Countdown Timer**
  - **Active Suit / Vehicle** (`DGROUP:0x8B98`, `byte`) — `0x00` Normal (On Foot), `0x01` Bicycle (Cave), `0x15` Space Hopper (Jungle), `0x1A` Diving Helmet (River), `0x21` Super Cape Flight (Mountain).
  - **World & Stage** (`DGROUP:0x8B89` / `0x8B8B`, `uint16` LE) — World `1..4` (Cave, Jungle, River, Mountain) and Stage section `1..9`.
  - **Timer Minutes & Seconds** (`DGROUP:0x8BAE` / `0x8BAD`, `byte`) — decremented by the 50 Hz hardware timer ISR at `0000:1E50`; alarm clock pickup `0x2E` adds 15 seconds at `0000:56F5`.

### Freeze toggles & Quick actions

- **Freezes:** Freeze Lives, Freeze Health / Invulnerable, Freeze Max Charge (31), Freeze Bombs & Teleports, and Freeze Stage Timer.
- **Quick actions:** Heal & 9 Lives, Max Weapon Charge, Fill Pockets, Max Score (60,000), Max Everything, and Reload from Game.

---

## How it locates the game

`POCKETS.EXE` is compressed with **RNC ProPack Method 1** (`RNC\x01`). At startup its unpacker stub decompresses a 448,242-byte (`0x6D6F2`) image in place and runs the entry point at `0000:0000`, which executes `mov ax, 0x5DCD / add dx, ax / mov ds, dx / mov es, dx` (`0000:002D..0035`). Every global variable therefore sits at a fixed offset inside `DGROUP`.

`GameLocator` sweeps committed readable memory for the primary anchor at `DGROUP:0x8CAB` (`"data\soundbnk.pin\0data\player.pin"`), computes `candidateDgroup = hit - 0x8CAB`, and requires:
1. At least **2 of 4 corroborating validators** at their exact `DGROUP` offsets (`0x8D4A` sound error literal, `0x8D6F` disk fault literal, `0xED6A` keyboard scancode table, `0xF912` level asset table); and
2. `PocketsFormat.LooksLikeLiveState` passing on the 153-byte window at `DGROUP:0x8B75..0x8C0D`.

Every write re-verifies the primary anchor at `DgroupAddress + 0x8CAB` before touching process memory.

---

## Verification

```powershell
.\Run.ps1 -Test -NoRun
# or:
dotnet run --project test\FormatCheck
```

`FormatCheck` runs **167 checks** covering layout constants, state arithmetic and clamping, exact byte-flush ranges, `LooksLikeLiveState` validation, reference catalogues, `GameLocator` over a synthetic address space (empty memory, insufficient validators, decoy rejection, unreadable-page salvage, cancellation), `PocketsViewModel` editing and freeze restoration, and (when `C:\Temp\pockets_unpacked.bin` is present) verification against the real unpacked `POCKETS.EXE` image.
