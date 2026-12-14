# Repository & Architecture Guidelines — GodsTrainer

Target: **Gods** (The Bitmap Brothers / Renegade Software, 1991; DOS port by SteveSnake).

## Binary & Segment Architecture

- **`GODS.EXE` (11,532 bytes) is a launcher stub**: It parses `GODS.INI`, loads the sound driver (`ADL.EXE` / `BPR.EXE`), and chains `GAME.EXE`. Always locate against `GAME.EXE`'s data segment, not `GODS.EXE`.
- **`GAME.EXE` (65,529 bytes) is EXEPACK-compressed**: Unpacked image is 142,064 bytes (`0x22AF0`) with 913 relocations. Entry at `0000:0000` executes `mov ax, 0x0DF7 / mov ds, ax / mov ax, 0x1D34 / mov ss, ax`, placing `DGROUP` at linear offset `0x0DF70` (`0xF090` = 61,584 bytes long).
- **Anchor-first location (`GameLocator`)**:
  - Primary anchor at `DGROUP:0xEB63`: `"BEGIN QUEST\0ENTER PASSWORD\0EXIT TO DOS\0TOP TEN GODS\0"`
  - Corroborating validators (`MinValidators = 2`):
    - `DGROUP:0xE9DE`: `"always\0\0shop.pi1\0lev?*.map\0level?.spr\0\0objects.00?\0weapons.00?\0"`
    - `DGROUP:0xEBCA`: `"abcdefghijklmnopqrstuvwxyz. 0123456789\x08\xffLOADING LEVEL  \0"`
    - `DGROUP:0xEC3B`: `"\x11 Inventory Full - You cannot buy that \x11\0"`
  - Every write path re-verifies `GameLocator.AnchorStillMatches` immediately before writing so exiting `GAME.EXE` back to DOS cannot corrupt guest memory.

## Critical Data Layout Traps

1. **Score is 4-byte little-endian packed BCD (`DGROUP:0x03A7..0x03AA`), NOT binary `uint32`**:
   - At `0000:0CAB..0CDF`, `GAME.EXE` adds score increments byte-by-byte using `adc al, ...` followed by `daa` (Decimal Adjust AL after Addition). Writing raw binary bytes containing nibbles `A..F` breaks the `daa` adder and causes garbled HUD digits at `0000:0C2A..0CA7`. Always use `GodsFormat.ReadBcd32` / `GodsFormat.WriteBcd32`.
2. **Gold IS binary `uint32` LE (`DGROUP:0x0176..0x0179`), capped at `500,000` (`0x0007A120`)**:
   - Unlike Score, Gold is stored as a standard 32-bit unsigned integer (low word `0x0176`, high word `0x0178`), clamped to `0x0007A120` at `0000:0BA6..0BBD`, and converted to decimal by repeated subtraction at `0000:0BC9`.
3. **Equipped Weapon Slots sit at `DGROUP:0xDCF6`, `0xDD88`, and `0xDE1A` (stride `0x92` = 146 bytes)**:
   - Each slot is a 146-byte runtime struct whose first `int16` LE (`+0x00`) holds the weapon ID (`-1` = empty, `0..10` = index into `WEAPONS.001`).
4. **Atari ST Big-Endian Data Files (`CWEAPONS.001`, `COBJECTS.001`)**:
   - All `C*` files are compressed with a custom LZ77 block stream (`0000:26B3`). Unpacked `WEAPONS.001` (11 × 80 bytes at `DGROUP:0xE29C`) is Atari ST big-endian on disk: `GAME.EXE` (`0000:2D92..2DA7`) byte-swaps the first 16 words (`+0x00..+0x1F`) to little-endian on load while leaving the shop price at `+0x4A` big-endian.
5. **DOS Passwords are NOT fixed per level**:
   - Unlike the Amiga/Atari ST releases (`SORCERY`, `aligned`, etc.), the DOS port generates a random 8-letter password (`A..P`) at `0000:1577..15A2` and saves it to `\PCGODS.DAT` (`DGROUP:0xE9D2`). Level skipping is therefore done by writing `DGROUP:0x0042` (Level `1..4`) and `DGROUP:0x034F` (World `0..2`), not by listing static passwords.

## Build & Verification

```powershell
dotnet build GodsTrainer.sln -c Release
dotnet run --project test/FormatCheck/FormatCheck.csproj -c Release
```
