# Repository & Architecture Guidelines — MortalKombatTrilogyTrainer

Target: **Mortal Kombat Trilogy** (Midway Games / Point of View / Avalanche Software, 1996–1997; GOG Windows release).

## Binary & Segment Architecture

- **Native 32-bit Windows PE (`MKTRILW.EXE`, 1,639,936 bytes)**: Compiled with Watcom C/C++ and SciTech MGL (`IMAGE_FILE_MACHINE_I386 = 0x14C`, `ImageBase = 0x00400000`, `DllCharacteristics = 0x0000` meaning **no ASLR**). This trainer attaches directly to `MKTRILW.EXE` (no DOSBox).
- **PE Sections**:
  - `BEGTEXT`: VA `0x00410000..0x00513A00` (file `0x00000600..0x00104000`, 1,063,424 bytes) — 32-bit x86 game engine code.
  - `SCODE`: VA `0x00520000..0x00523200` (file `0x00104000..0x00107000`, 12,288 bytes) — SciTech MGL display/audio glue.
  - `DGROUP`: VA `0x00530000..0x0058A200` (file `0x00107000..0x00161200`, 369,152 bytes) — initialized static data, option descriptor tables, character/stage tables, and the entire runtime match state.
  - `.bss`: VA `0x00590000..0x005C9800` (235,520 bytes) — zero-initialized frame/sprite buffers.
- **Two-tier `DGROUP` location (`GameLocator`)**:
  - **Tier 1 (Direct Fixed-VA Probe)**: Reads directly at `0x00530000` (where non-ASLR `MKTRILW.EXE` maps `DGROUP`).
  - **Tier 2 (Full Process Sweep)**: Sweeps readable process memory for `MktFormat.PrimaryAnchor` at `DGROUP:0x4D17D` (`"DIFFICULTY:\0BLOOD:\0TIMER:\0AGGRESSOR:\0"`).
  - **Corroborating Validators (`MinValidators = 2` of `3`)**:
    - `DGROUP:0x4CAEC`: `"\0STRYKER\0SINDEL\0SEKTOR\0CYRAX\0KUNG LAO\0KABAL\0"`
    - `DGROUP:0x4D2B0`: `"1 BUTTON FATALITIES:\0INSTANT AGGRESSOR:\0NORMAL BOSS DAMAGE:\0"`
    - `DGROUP:0x4EF24`: `"KOMBAT ZONE: THE SUBWAY\0KOMBAT ZONE: THE STREET\0"`
  - Every write path re-verifies `GameLocator.AnchorStillMatches` immediately before writing.

## Critical Data Layout Traps

1. **Player 1 and Player 2 Fighter State Blocks have a 376-byte (`0x0178`) stride**:
   - Player 1 block starts at `DGROUP:0x24234` (VA `0x00554234`) and Player 2 block starts at `DGROUP:0x243AC` (VA `0x005543AC`).
   - Within each fighter block:
     - `+0x00` (`0x24234` / `0x243AC`): Controller state (`0` = inactive, `1` = active human, `2` = character select).
     - `+0x14` (`0x24248` / `0x243C0`): Character ID (`int16` LE, `0..36`).
     - `+0x1A` (`0x2424E` / `0x243C6`): **True Health** (`int16` LE, `0..166` = `0x00..0xA6`). Initialized to `0x00A6` at `0x004841CA` and clamped to `0x00A6` at `0x004833C4`.
     - `+0x1C` (`0x24250` / `0x243C8`): **True Run / Turbo Stamina** (`int16` LE, `0..48` = `0x00..0x30`). Initialized to `0x0030` at `0x004841E9`.
     - `+0x20` (`0x24254` / `0x243CC`): Win Streak (`int16` LE).
2. **True Health (`0x2424E` / `0x243C6`) vs. Animated HUD Bar Display (`0x246EE` / `0x246F0`)**:
   - At `0x004D92F6..004D9349`, the HUD renderer smoothly steps `0x005546EE` (P1) and `0x005546F0` (P2) toward `0x0055424E` and `0x005543C6` by 1..3 units per frame, and does the same for the Turbo display bars (`0x005546F2` / `0x005546F4`) toward `0x00554250` / `0x005543C8`. Always write to the **true** fighter block offsets (`0x2424E` / `0x243C6` and `0x24250` / `0x243C8`), never solely to the HUD animation mirrors.
3. **Round Clock is stored as two separate `int16` digits (`0x23F64` tens, `0x23F66` ones)**:
   - At `0x00478AA8..00478AE6`, `MKTRILW.EXE` decrements the ones digit (`0x00553F66`) once per second; when it goes negative, it resets ones to `9` and decrements the tens digit (`0x00553F64`). Writing `99` to a single word corrupts the clock display; always split seconds into `tens = sec / 10` (`0x23F64`) and `ones = sec % 10` (`0x23F66`).
4. **Aggressor Meter (`0x2475A` P1, `0x2475C` P2) peaks at `204` (`0xCC`)**:
   - Checked at `0x004D9710..004D9782`: each landed or blocked hit increments the fighter's word up to `0x00CC` (`204`), which triggers active Aggressor mode.
5. **Blood flag (`0x2453E`) is inverted (`f_no_blood`)**:
   - In the Game Konfigure descriptor table (`0x0057D03C`), `BLOOD:` points to `0x0055453E` (`DGROUP:0x2453E`) with choice strings `["ON", "OFF"]`, so `0` = Blood Enabled and `1` = No Blood.
6. **Difficulty has both a menu config word (`0x24554`) and an active match mirror (`0x24552`)**:
   - Always write both `0x24554` and `0x24552` (`0` = Very Easy .. `4` = Very Hard) so changes take effect immediately mid-tower.

## Build & Verification

```powershell
dotnet build MortalKombatTrilogyTrainer.sln -c Release
dotnet run --project test/FormatCheck -c Release
```
(`FormatCheck` runs 266 checks with the shipped `MKTRILW.EXE` present, or 230 without.)
