// Headless verification for the UMoria trainer. Exercises the game-knowledge layer (the one-byte
// stat encoding and the player_type offsets from source/types.h, the cave cell constants, the 279-creature
// roster, spells, races and classes pinned to values in the UMoria 5.5.2 source) plus the pure value-scanner helpers (ScanValue parse / width-fit / canonicalize,
// FrozenValue width guard, ScanRecipe ranges). Exits 0 on success, 1 on any failure so it can gate
// the build (Run.ps1 -Test). No live process, emulator, or copyrighted game file is touched.

using MoriaTrainer.Game;
using MoriaTrainer.ViewModels;
using GameTrainers.Common.Memory;

int failures = 0;

void Check(string name, object? actual, object? expected)
{
    bool ok = Equals(actual, expected);
    Console.WriteLine($"  [{(ok ? "PASS" : "FAIL")}] {name}: got {Fmt(actual)}, expected {Fmt(expected)}");
    if (!ok) failures++;
}

static string Fmt(object? v) => v switch
{
    null => "null",
    bool b => b ? "true" : "false",
    _ => v.ToString() ?? "null",
};

Console.WriteLine("Player format constants (Confirmed from constant.h):");
Check("game version is 5.5.2", PlayerFormat.GameVersion, "5.5.2");
Check("max character level is 40", PlayerFormat.MaxLevel, 40);
Check("creature roster size is 279", PlayerFormat.MaxCreatures, 279);
Check("object table size is 420", PlayerFormat.MaxObjects, 420);
Check("cave rows is 66", PlayerFormat.CaveRows, 66);
Check("cave cols is 198", PlayerFormat.CaveCols, 198);
Check("backpack pack slots is 22", PlayerFormat.InvenPack, 22);
Check("total inventory slots is 34", PlayerFormat.InvenArraySize, 34);
Check("cave cell size is 4 bytes", PlayerFormat.CaveCellSize, 4);
Check("cave grid bytes is 66*198*4", PlayerFormat.CaveBytes, 66 * 198 * 4);
Check("town is SCREEN_HEIGHT x SCREEN_WIDTH = 22 x 66 (generate.c generate_cave)", (CaveFormat.TownRows, CaveFormat.TownCols), (22, 66));
Check("wield slot is 22", PlayerFormat.InvenWield, 22);
Check("body slot is 25", PlayerFormat.InvenBody, 25);
Check("feet slot is 30", PlayerFormat.InvenFeet, 30);
Check("ring slots are INVEN_RIGHT 28 / INVEN_LEFT 29", (PlayerFormat.InvenRight, PlayerFormat.InvenLeft), (28, 29));
Check("outer/light/aux slots are 31/32/33", (PlayerFormat.InvenOuter, PlayerFormat.InvenLight, PlayerFormat.InvenAux), (31, 32, 33));
Check("slot 33 is labelled Aux, 28 Ring R", (new InvenSlot(33).SlotLabel, new InvenSlot(28).SlotLabel), ("Aux", "Ring R"));
Console.WriteLine();

Console.WriteLine("Cave cell (types.h cave_type, constant.h fval values):");
Check("cell is cptr/tptr/fval/flags at 0/1/2/3", (CaveFormat.CptrOff, CaveFormat.TptrOff, CaveFormat.FvalOff, CaveFormat.FlagsOff), (0, 1, 2, 3));
Check("flag bits lr/fm/pl/tl = 1/2/4/8 (declaration order from bit 0)", (CaveFormat.FlagLr, CaveFormat.FlagFm, CaveFormat.FlagPl, CaveFormat.FlagTl), ((byte)1, (byte)2, (byte)4, (byte)8));
Check("floors 1..4 (MAX_CAVE_FLOOR 4)", (CaveFormat.FvalDarkFloor, CaveFormat.FvalLightFloor, CaveFormat.FvalCorrFloor, CaveFormat.FvalBlockedFloor), ((byte)1, (byte)2, (byte)3, (byte)4));
Check("granite/magma/quartz 12/13/14", (CaveFormat.FvalGraniteWall, CaveFormat.FvalMagmaWall, CaveFormat.FvalQuartzWall), ((byte)12, (byte)13, (byte)14));
Check("boundary wall is 15", CaveFormat.FvalBoundaryWall, (byte)15);
Check("temporary walls 8/9 are not interior terrain", CaveFormat.IsInteriorTerrain(8) || CaveFormat.IsInteriorTerrain(9) || CaveFormat.IsInteriorTerrain(0), false);

// Synthetic dungeon: boundary wall round the edge, granite inside, one 3x3 room at rows 10..12, cols 20..22,
// with a door object (tptr 5) on (11, 23) - a blocked floor - and a lit flag already set on one wall.
static byte[] MakeCave()
{
    var g = new byte[PlayerFormat.CaveBytes];
    for (int r = 0; r < PlayerFormat.CaveRows; r++)
        for (int c = 0; c < PlayerFormat.CaveCols; c++)
        {
            bool border = r == 0 || r == PlayerFormat.CaveRows - 1 || c == 0 || c == PlayerFormat.CaveCols - 1;
            g[CaveFormat.CellOffset(r, c) + CaveFormat.FvalOff] = border ? CaveFormat.FvalBoundaryWall : CaveFormat.FvalGraniteWall;
        }
    for (int r = 10; r <= 12; r++)
        for (int c = 20; c <= 22; c++)
            g[CaveFormat.CellOffset(r, c) + CaveFormat.FvalOff] = CaveFormat.FvalDarkFloor;
    g[CaveFormat.CellOffset(11, 23) + CaveFormat.FvalOff] = CaveFormat.FvalBlockedFloor;
    g[CaveFormat.CellOffset(11, 23) + CaveFormat.TptrOff] = 5;
    g[CaveFormat.CellOffset(11, 21) + CaveFormat.CptrOff] = 1;                     // the player
    g[CaveFormat.CellOffset(9, 20) + CaveFormat.FlagsOff] = (byte)(CaveFormat.FlagLr | CaveFormat.FlagTl);
    g[CaveFormat.CellOffset(9, 21) + CaveFormat.FlagsOff] = CaveFormat.FlagPl;      // already mapped
    return g;
}
var cave = MakeCave();
Check("synthetic level looks like a dungeon", CaveFormat.LooksLikeDungeon(cave), true);
var shifted = new byte[PlayerFormat.CaveBytes + 1];
cave.CopyTo(shifted, 1);
Check("grid read one byte off is rejected", CaveFormat.LooksLikeDungeon(shifted), false);
Check("grid read one byte off at its true start is accepted", CaveFormat.LooksLikeDungeon(shifted.AsSpan(1)), true);
var oldLayout = new byte[PlayerFormat.CaveBytes];                          // the old trainer's guess: fval at byte 0
for (int i = 0; i < oldLayout.Length; i += 4) oldLayout[i] = cave[i + CaveFormat.FvalOff];
Check("grid with fval at byte 0 (old layout) is rejected", CaveFormat.LooksLikeDungeon(oldLayout), false);
var town = (byte[])cave.Clone();
town[CaveFormat.CellOffset(30, 100) + CaveFormat.FvalOff] = 0;             // a cell outside a 22x66 town
Check("grid with a NULL_WALL inside (town / mid-generation) is rejected", CaveFormat.LooksLikeDungeon(town), false);
var noBorder = (byte[])cave.Clone();
noBorder[CaveFormat.CellOffset(65, 197) + CaveFormat.FvalOff] = CaveFormat.FvalGraniteWall;
Check("grid missing one boundary cell is rejected", CaveFormat.LooksLikeDungeon(noBorder), false);

var reveal = CaveFormat.RevealBits(cave);
var revealByCell = reveal.ToDictionary(x => x.Cell, x => x.Bits);
int Cell(int r, int c) => r * PlayerFormat.CaveCols + c;
Check("walls next to floor get pl: 16-cell ring - door + 3 walls beyond the door (it is a floor too) - 1 pre-mapped", reveal.Count(x => x.Bits == CaveFormat.FlagPl), 16 - 1 + 3 - 1);
Check("wall beyond the door (11,24) gets pl", revealByCell.GetValueOrDefault(Cell(11, 24)), CaveFormat.FlagPl);
Check("wall (9,20) gets pl only", revealByCell.GetValueOrDefault(Cell(9, 20)), CaveFormat.FlagPl);
Check("already-mapped wall (9,21) is not rewritten", revealByCell.ContainsKey(Cell(9, 21)), false);
Check("door cell (11,23) gets fm", revealByCell.GetValueOrDefault(Cell(11, 23)), CaveFormat.FlagFm);
Check("floor cells without objects are untouched", revealByCell.ContainsKey(Cell(11, 21)), false);
Check("rock far from any floor is untouched", revealByCell.ContainsKey(Cell(40, 100)), false);
Check("boundary wall next to no floor is untouched", revealByCell.ContainsKey(Cell(0, 0)), false);
Check("only pl/fm bits are ever added", reveal.All(x => (x.Bits & ~(CaveFormat.FlagPl | CaveFormat.FlagFm)) == 0), true);
// Apply the reveal the way the trainer does (OR into the flag byte) and prove nothing else moved.
var applied = (byte[])cave.Clone();
foreach (var (cellIx, bits) in reveal) applied[cellIx * 4 + CaveFormat.FlagsOff] |= bits;
bool othersSame = true;
for (int i = 0; i < cave.Length; i++)
    if (i % 4 != CaveFormat.FlagsOff && applied[i] != cave[i]) othersSame = false;
Check("reveal leaves cptr/tptr/fval bytes unchanged", othersSame, true);
Check("reveal keeps existing lr/tl bits on (9,20)", applied[CaveFormat.CellOffset(9, 20) + CaveFormat.FlagsOff], (byte)(CaveFormat.FlagLr | CaveFormat.FlagTl | CaveFormat.FlagPl));
Check("a second reveal has nothing left to do", CaveFormat.RevealBits(applied).Count, 0);
Console.WriteLine();

Console.WriteLine("Teleport (misc3.c teleport / moria1.c move_rec, read-validate-write):");
Check("player marker cptr is 1, empty is 0 (constant.h MIN_MONIX 2)", (CaveFormat.CptrPlayer, CaveFormat.CptrNone), ((byte)1, (byte)0));
Check("MAX_OPEN_SPACE is 3", CaveFormat.FvalMaxOpenSpace, (byte)3);
Check("open floor: dark/lit/corridor (1/2/3) yes", CaveFormat.IsOpenFloor(1) && CaveFormat.IsOpenFloor(2) && CaveFormat.IsOpenFloor(3), true);
Check("open floor: blank 0, closed door/rubble 4, walls 12..15 no",
      CaveFormat.IsOpenFloor(0) || CaveFormat.IsOpenFloor(4) || CaveFormat.IsOpenFloor(12) || CaveFormat.IsOpenFloor(13) ||
      CaveFormat.IsOpenFloor(14) || CaveFormat.IsOpenFloor(15), false);
Check("in_bounds: (1,1) and (64,196) inside", CaveFormat.IsInsideDungeon(1, 1) && CaveFormat.IsInsideDungeon(64, 196), true);
Check("in_bounds: rows 0/65, cols 0/197 and negatives outside",
      CaveFormat.IsInsideDungeon(0, 5) || CaveFormat.IsInsideDungeon(65, 5) || CaveFormat.IsInsideDungeon(5, 0) ||
      CaveFormat.IsInsideDungeon(5, 197) || CaveFormat.IsInsideDungeon(-1, 5) || CaveFormat.IsInsideDungeon(5, -1), false);

// Synthetic guest: the MakeCave level plus a monster (m_list 7) on (10,20), a corridor square holding an object on
// (30,100), a lit-floor square on (30,101), and lamp light (tl) on the player's 3x3 with lr kept on one cell.
const ulong TpCave = 0x40000, TpRow = 0x1000, TpCol = 0x1002;
static byte[] MakeTeleportCave()
{
    var g = MakeCave();
    g[CaveFormat.CellOffset(10, 20) + CaveFormat.CptrOff] = 7;
    g[CaveFormat.CellOffset(30, 100) + CaveFormat.FvalOff] = CaveFormat.FvalCorrFloor;
    g[CaveFormat.CellOffset(30, 100) + CaveFormat.TptrOff] = 9;
    g[CaveFormat.CellOffset(30, 101) + CaveFormat.FvalOff] = CaveFormat.FvalLightFloor;
    for (int r = 10; r <= 12; r++)
        for (int c = 20; c <= 22; c++)
            g[CaveFormat.CellOffset(r, c) + CaveFormat.FlagsOff] |= CaveFormat.FlagTl;
    g[CaveFormat.CellOffset(10, 22) + CaveFormat.FlagsOff] |= CaveFormat.FlagLr;
    return g;
}
static FakeGuestMemory MakeGuest(byte[] grid, int row, int col)
{
    var m = new FakeGuestMemory();
    m.Map((nuint)TpCave, (byte[])grid.Clone());
    m.Map((nuint)TpRow, new byte[] { (byte)row, (byte)(row >> 8), (byte)col, (byte)(col >> 8) });   // char_row, char_col
    return m;
}
static TeleportResult Tp(FakeGuestMemory m, int destRow, int destCol) =>
    PlayerTeleport.Execute(m, (nuint)TpCave, (nuint)TpRow, (nuint)TpCol, destRow, destCol);
static byte CptrAt(FakeGuestMemory m, int r, int c) => m.Peek((nuint)TpCave + (nuint)(CaveFormat.CellOffset(r, c) + CaveFormat.CptrOff));
static int Markers(FakeGuestMemory m) => PlayerTeleport.CountPlayerMarkers(m.Read((nuint)TpCave, PlayerFormat.CaveBytes));
static (int Row, int Col) Globals(FakeGuestMemory m)
{
    var b = m.Read((nuint)TpRow, 4);
    return (BitConverter.ToInt16(b, 0), BitConverter.ToInt16(b, 2));
}
nuint CptrAddr(int r, int c) => (nuint)TpCave + (nuint)(CaveFormat.CellOffset(r, c) + CaveFormat.CptrOff);

var tpCave = MakeTeleportCave();
Check("teleport fixture is a dungeon level with one player marker",
      (CaveFormat.LooksLikeDungeon(tpCave), PlayerTeleport.CountPlayerMarkers(tpCave)), (true, 1));

// Happy path: onto an object on a corridor square (the game's teleport allows objects; open doors are corridor floor).
var guest = MakeGuest(tpCave, 11, 21);
var res = Tp(guest, 30, 100);
Check("happy path: Done", (res.Outcome, res.Verdict), (TeleportOutcome.Done, TeleportVerdict.Ok));
Check("happy path: old cell cptr cleared, new cell cptr 1", (CptrAt(guest, 11, 21), CptrAt(guest, 30, 100)), ((byte)0, (byte)1));
Check("happy path: exactly one player marker", Markers(guest), 1);
Check("happy path: char_row/char_col written", Globals(guest), (30, 100));
var after = guest.Read((nuint)TpCave, PlayerFormat.CaveBytes);
bool lampCleared = true;
for (int r = 10; r <= 12; r++)
    for (int c = 20; c <= 22; c++)
        if ((after[CaveFormat.CellOffset(r, c) + CaveFormat.FlagsOff] & CaveFormat.FlagTl) != 0) lampCleared = false;
Check("happy path: tl cleared on the old 3x3 (misc3.c teleport)", lampCleared, true);
Check("happy path: lr kept on (10,22)", after[CaveFormat.CellOffset(10, 22) + CaveFormat.FlagsOff], CaveFormat.FlagLr);
int changed = 0;
for (int i = 0; i < after.Length; i++) if (after[i] != tpCave[i]) changed++;
Check("happy path: only the two cptr bytes and the 9 lit flag bytes changed", changed, 2 + 9);
Check("happy path: the object on the destination is kept", after[CaveFormat.CellOffset(30, 100) + CaveFormat.TptrOff], (byte)9);
Check("happy path: write order lifts the old marker first, then sets the new one, then col, then row",
      guest.WriteLog.Take(4).Select(w => w.Address).ToArray().SequenceEqual(new[] { CptrAddr(11, 21), CptrAddr(30, 100), (nuint)TpCol, (nuint)TpRow }), true);
Check("lit floor is a valid destination", PlayerTeleport.Validate(tpCave, 11, 21, 30, 101), TeleportVerdict.Ok);

// Refusals: nothing may be written.
void Refusal(string name, byte[] grid, int row, int col, int destRow, int destCol, TeleportVerdict expected, string? mentions = null)
{
    var m = MakeGuest(grid, row, col);
    var r = Tp(m, destRow, destCol);
    Check($"{name}: refused as {expected}", (r.Outcome, r.Verdict), (TeleportOutcome.Refused, expected));
    Check($"{name}: nothing written", m.WriteLog.Count, 0);
    if (mentions != null) Check($"{name}: message mentions '{mentions}'", r.Message.Contains(mentions), true);
}
Refusal("occupied destination", tpCave, 11, 21, 10, 20, TeleportVerdict.DestinationOccupied, "m_list index 7");
Refusal("granite destination", tpCave, 11, 21, 40, 100, TeleportVerdict.DestinationBlocked, "granite");
Refusal("closed-door destination (BLOCKED_FLOOR)", tpCave, 11, 21, 11, 23, TeleportVerdict.DestinationBlocked, "closed or secret door");
Refusal("boundary-row destination", tpCave, 11, 21, 0, 50, TeleportVerdict.DestinationOffGrid);
Refusal("destination past the last column", tpCave, 11, 21, 20, 197, TeleportVerdict.DestinationOffGrid);
Refusal("destination off the grid", tpCave, 11, 21, 66, 5, TeleportVerdict.DestinationOffGrid);
Refusal("negative destination", tpCave, 11, 21, -1, 5, TeleportVerdict.DestinationOffGrid);
Refusal("same square", tpCave, 11, 21, 11, 21, TeleportVerdict.SameSquare);
Refusal("stale player cell (globals off the marker)", tpCave, 12, 20, 30, 100, TeleportVerdict.PlayerCellStale, "marker is on row 11, col 21");
Refusal("row and col swapped", tpCave, 21, 11, 30, 100, TeleportVerdict.PlayerCellStale);
Refusal("globals mid-generation (-1, -1)", tpCave, -1, -1, 30, 100, TeleportVerdict.PlayerOffGrid);
var twoMarkers = (byte[])tpCave.Clone();
twoMarkers[CaveFormat.CellOffset(12, 22) + CaveFormat.CptrOff] = CaveFormat.CptrPlayer;   // what the old trainer left behind
Refusal("a second player marker", twoMarkers, 11, 21, 30, 100, TeleportVerdict.ExtraPlayerMarkers);
var noMarker = (byte[])tpCave.Clone();
noMarker[CaveFormat.CellOffset(11, 21) + CaveFormat.CptrOff] = 0;
Refusal("no player marker", noMarker, 11, 21, 30, 100, TeleportVerdict.PlayerCellStale, "no player marker");

// The town (generate.c town_gen): a 22 x 66 corner of the zeroed array, stores as BOUNDARY_WALL blocks, a store door
// on corridor floor, the rest dark floor. It must never be teleported in.
var townGrid = new byte[PlayerFormat.CaveBytes];
for (int r = 0; r < CaveFormat.TownRows; r++)
    for (int c = 0; c < CaveFormat.TownCols; c++)
    {
        bool edge = r == 0 || r == CaveFormat.TownRows - 1 || c == 0 || c == CaveFormat.TownCols - 1;
        bool store = r >= 3 && r <= 7 && c >= 10 && c <= 20;
        townGrid[CaveFormat.CellOffset(r, c) + CaveFormat.FvalOff] = edge || store ? CaveFormat.FvalBoundaryWall : CaveFormat.FvalDarkFloor;
    }
townGrid[CaveFormat.CellOffset(7, 15) + CaveFormat.FvalOff] = CaveFormat.FvalCorrFloor;
townGrid[CaveFormat.CellOffset(15, 30) + CaveFormat.CptrOff] = CaveFormat.CptrPlayer;
Refusal("town", townGrid, 15, 30, 15, 40, TeleportVerdict.NotDungeon, "dungeon levels only");

// Address sanity and unreadable memory.
var bad = MakeGuest(tpCave, 11, 21);
var badRes = PlayerTeleport.Execute(bad, (nuint)TpCave, (nuint)TpRow, (nuint)TpCave + 400, 30, 100);
Check("col pinned inside the cave grid: refused, nothing written", (badRes.Verdict, bad.WriteLog.Count), (TeleportVerdict.BadAddresses, 0));
badRes = PlayerTeleport.Execute(bad, (nuint)TpCave, (nuint)TpRow, (nuint)TpRow + 1, 30, 100);
Check("row and col overlapping: refused, nothing written", (badRes.Verdict, bad.WriteLog.Count), (TeleportVerdict.BadAddresses, 0));
var unmapped = new FakeGuestMemory();
unmapped.Map((nuint)TpRow, new byte[] { 11, 0, 21, 0 });
var unmappedRes = Tp(unmapped, 30, 100);
Check("unreadable grid: ReadFailed, nothing written", (unmappedRes.Outcome, unmapped.WriteLog.Count), (TeleportOutcome.ReadFailed, 0));

// Failed writes roll back, and no failure ever leaves two player markers.
void Rollback(string name, Action<FakeGuestMemory> fail, TeleportOutcome expected, bool restoredExactly, int expectMarkers)
{
    var m = MakeGuest(tpCave, 11, 21);
    fail(m);
    var r = Tp(m, 30, 100);
    Check($"{name}: {expected}", r.Outcome, expected);
    Check($"{name}: {expectMarkers} player marker(s), never two", Markers(m), expectMarkers);
    if (restoredExactly)
    {
        Check($"{name}: grid restored byte for byte", m.Read((nuint)TpCave, PlayerFormat.CaveBytes).AsSpan().SequenceEqual(tpCave), true);
        Check($"{name}: globals restored", Globals(m), (11, 21));
    }
}
Rollback("old-cell write fails", m => m.FailFrom(CptrAddr(11, 21), 1), TeleportOutcome.RolledBack, true, 1);
Rollback("destination write fails", m => m.FailFrom(CptrAddr(30, 100), 1), TeleportOutcome.RolledBack, true, 1);
Rollback("char_col write fails", m => m.FailFrom((nuint)TpCol, 1), TeleportOutcome.RolledBack, true, 1);
Rollback("char_row write fails (char_col put back)", m => m.FailFrom((nuint)TpRow, 1), TeleportOutcome.RolledBack, true, 1);
Rollback("char_row write and clearing the new marker fail", m => { m.FailFrom((nuint)TpRow, 1); m.FailFrom(CptrAddr(30, 100), 2); },
         TeleportOutcome.Inconsistent, false, 1);
Rollback("destination write and restoring the old marker fail", m => { m.FailFrom(CptrAddr(30, 100), 1); m.FailFrom(CptrAddr(11, 21), 2); },
         TeleportOutcome.Inconsistent, false, 0);
var lampFail = MakeGuest(tpCave, 11, 21);
lampFail.FailFrom((nuint)TpCave + (nuint)(CaveFormat.CellOffset(10, 20) + CaveFormat.FlagsOff), 1);
var lampRes = Tp(lampFail, 30, 100);
Check("a lamp-light write failing does not undo the teleport", (lampRes.Outcome, Globals(lampFail), Markers(lampFail)), (TeleportOutcome.Done, (30, 100), 1));
Check("a lamp-light write failing is reported", lampRes.Message.Contains("lamp-light"), true);
Console.WriteLine();

Console.WriteLine("inven_type (types.h, DJGPP layout):");
Check("struct size is 44", InvenTypeFormat.StructSize, 44);
Check("index/name2/inscrip/flags at 0/2/3/16", (InvenTypeFormat.IndexOff, InvenTypeFormat.Name2Off, InvenTypeFormat.InscripOff, InvenTypeFormat.FlagsOff), (0, 2, 3, 16));
Check("tval/tchar/p1/cost at 20/21/22/24", (InvenTypeFormat.TvalOff, InvenTypeFormat.TcharOff, InvenTypeFormat.P1Off, InvenTypeFormat.CostOff), (20, 21, 22, 24));
Check("subval/number/weight at 28/29/30", (InvenTypeFormat.SubValOff, InvenTypeFormat.NumberOff, InvenTypeFormat.WeightOff), (28, 29, 30));
Check("tohit/todam/ac/toac at 32/34/36/38", (InvenTypeFormat.ToHitOff, InvenTypeFormat.ToDamOff, InvenTypeFormat.AcOff, InvenTypeFormat.ToAcOff), (32, 34, 36, 38));
Check("damage/level/ident at 40/42/43", (InvenTypeFormat.DamageOff, InvenTypeFormat.LevelOff, InvenTypeFormat.IdentOff), (40, 42, 43));
Check("array is 34 x 44 bytes", InvenTypeFormat.ArrayBytes, 34 * 44);
Check("OBJ_NOTHING is 417", InvenTypeFormat.ObjNothing, 417);

// Synthetic inventory: a Food Ration (object 344, tval 80) x5 in slot a, a Dagger (Stiletto) (object 30, tval 23) in
// slot b, the rest of the pack empty, Soft Leather Armor (object 103, tval 36) worn on the body.
static void PutSlot(byte[] arr, int slot, int index, byte tval, byte number, short p1)
{
    int o = slot * InvenTypeFormat.StructSize;
    arr[o + InvenTypeFormat.IndexOff] = (byte)index; arr[o + InvenTypeFormat.IndexOff + 1] = (byte)(index >> 8);
    arr[o + InvenTypeFormat.TvalOff] = tval;
    arr[o + InvenTypeFormat.NumberOff] = number;
    arr[o + InvenTypeFormat.P1Off] = (byte)p1; arr[o + InvenTypeFormat.P1Off + 1] = (byte)(p1 >> 8);
}
static byte[] MakeInventory()
{
    var arr = new byte[InvenTypeFormat.ArrayBytes];
    for (int i = 0; i < PlayerFormat.InvenArraySize; i++) PutSlot(arr, i, InvenTypeFormat.ObjNothing, 0, 0, 0);
    PutSlot(arr, 0, 344, 80, 5, 0);
    PutSlot(arr, 1, 30, 23, 1, 0);
    PutSlot(arr, PlayerFormat.InvenBody, 103, 36, 1, 0);
    return arr;
}
var inv = MakeInventory();
Check("synthetic inventory is accepted with anchor a = Food (80)", InvenTypeFormat.LooksLikeInventory(inv, 0, 80), true);
Check("anchor b = Sword (23) accepted", InvenTypeFormat.LooksLikeInventory(inv, 1, 23), true);
Check("wrong anchor tval rejected", InvenTypeFormat.LooksLikeInventory(inv, 0, 23), false);
var invShift = new byte[InvenTypeFormat.ArrayBytes + 20];
inv.CopyTo(invShift, 20);
Check("array seen through the old tval-at-0 guess is rejected", InvenTypeFormat.LooksLikeInventory(invShift, 0, 80), false);
var gap = MakeInventory();
PutSlot(gap, 0, InvenTypeFormat.ObjNothing, 0, 0, 0);
Check("pack with an item after an empty slot is rejected", InvenTypeFormat.LooksLikeInventory(gap, 1, 23), false);
var badTval = MakeInventory();
PutSlot(badTval, 5, 200, 99, 1, 0);
Check("slot with an unknown tval (99) is rejected", InvenTypeFormat.LooksLikeInventory(badTval, 0, 80), false);
var badEmpty = MakeInventory();
PutSlot(badEmpty, 30, 12, 0, 0, 0);
Check("empty slot that is not OBJ_NOTHING is rejected", InvenTypeFormat.LooksLikeInventory(badEmpty, 0, 80), false);
var zeroStack = MakeInventory();
PutSlot(zeroStack, 0, 344, 80, 0, 0);
Check("occupied slot with a zero stack is rejected", InvenTypeFormat.LooksLikeInventory(zeroStack, 0, 80), false);
Check("IsValidSlot accepts the food slot", InvenTypeFormat.IsValidSlot(inv.AsSpan(0, 44)), true);
Console.WriteLine();


Console.WriteLine("Stat encoding (one byte, 3..118; misc3.c cnv_stat / modify_stat):");
Check("stat min is 3", PlayerFormat.StatMin, 3);
Check("stat max is 118 (18/100)", PlayerFormat.StatMax, 118);
Check("format 3 -> '3'", PlayerFormat.FormatStat(3), "3");
Check("format 18 -> '18'", PlayerFormat.FormatStat(18), "18");
Check("format 19 -> '18/01'", PlayerFormat.FormatStat(19), "18/01");
Check("format 58 -> '18/40'", PlayerFormat.FormatStat(58), "18/40");
Check("format 118 -> '18/100'", PlayerFormat.FormatStat(118), "18/100");
Check("parse '16' -> 16", PlayerFormat.ParseStat("16"), (int?)16);
Check("parse '18' -> 18", PlayerFormat.ParseStat("18"), (int?)18);
Check("parse '18/50' -> 68 (one byte, 18 + xx)", PlayerFormat.ParseStat("18/50"), (int?)68);
Check("parse '18/100' -> 118", PlayerFormat.ParseStat("18/100"), (int?)118);
Check("parse '19' -> null (19 prints as 18/01)", PlayerFormat.ParseStat("19"), (int?)null);
Check("parse '17/50' -> null", PlayerFormat.ParseStat("17/50"), (int?)null);
Check("parse '18/101' -> null", PlayerFormat.ParseStat("18/101"), (int?)null);
Check("every stat 3..118 round-trips through Format/Parse",
    Enumerable.Range(3, 116).All(v => PlayerFormat.ParseStat(PlayerFormat.FormatStat(v)) == v), true);
Check("118 fits one byte", ScanValue.FitsWidth(PlayerFormat.StatMax, ScanWidth.Byte), true);
Console.WriteLine();

Console.WriteLine("player_type offsets (types.h under the DJGPP i386 ABI):");
Check("misc.au (gold) at 28 (after name[27] + male)", PlayerFormat.MiscAuOff, 28);
Check("misc.max_exp at 32", PlayerFormat.MiscMaxExpOff, 32);
Check("misc.exp at 36", PlayerFormat.MiscExpOff, 36);
Check("misc.lev at 48", PlayerFormat.MiscLevOff, 48);
Check("misc.mana (max mana) at 60", PlayerFormat.MiscManaOff, 60);
Check("misc.mhp (max HP) at 62", PlayerFormat.MiscMhpOff, 62);
Check("misc.pclass at 88 / prace at 89", (PlayerFormat.MiscPclassOff, PlayerFormat.MiscPraceOff), (88, 89));
Check("misc.cmana at 92", PlayerFormat.MiscCmanaOff, 92);
Check("misc.chp at 96", PlayerFormat.MiscChpOff, 96);
Check("misc size is 340 (history[4][60] at 100)", PlayerFormat.MiscSize, 100 + 4 * 60);
Check("stats.max_stat at 340", PlayerFormat.StatsMaxOff, 340);
Check("stats.cur_stat at 346", PlayerFormat.StatsCurOff, 346);
Check("stats.mod_stat at 352", PlayerFormat.StatsModOff, 352);
Check("stats.use_stat at 364", PlayerFormat.StatsUseOff, 364);
Check("flags at 372 (370 rounded to 4)", PlayerFormat.FlagsOff, 372);
Check("flags.food at 384", PlayerFormat.FlagsFoodOff, 384);
Check("stat names in A_STR..A_CHR order", string.Join(",", PlayerFormat.StatNames), "STR,INT,WIS,DEX,CON,CHR");
Check("food max is PLAYER_FOOD_MAX 15000", PlayerFormat.FoodMax, 15000);
Console.WriteLine();

Console.WriteLine("Monster book (monsters.c c_list):");
Check("roster has all 279 creatures", MonsterBook.Creatures.Count, PlayerFormat.MaxCreatures);
Check("ids are the c_list indices", MonsterBook.Creatures.Select((c, i) => c.Id == i).All(x => x), true);
Check("Balrog id is 278 (last c_list entry)", MonsterBook.BalrogId, 278);
Check("Balrog name", MonsterBook.Balrog.Name, "Balrog");
Check("Balrog c_list level is 100", MonsterBook.Balrog.Level, 100);
Check("Balrog is 75d40, AC 125, 55000 XP", (MonsterBook.Balrog.HitDice, MonsterBook.Balrog.ArmorClass, MonsterBook.Balrog.Exp), ("75d40", 125, 55000));
Check("Balrog is the only IsBalrog entry", MonsterBook.Creatures.Count(c => c.IsBalrog), 1);
Check("Balrog flagged as the win creature", MonsterBook.Balrog.Flags.StartsWith("win creature"), true);
Check("only the Balrog carries the win flag", MonsterBook.Creatures.Count(c => c.Flags.Contains("win creature")), 1);
Check("Evil Iggy is id 277, level 50", (MonsterBook.ById(277)?.Name, MonsterBook.ById(277)?.Level), ("Evil Iggy", (int?)50));
Check("win creatures appear from level 50 (WIN_MON_APPEAR)", MonsterBook.WinCreatureDepth, 50);
Check("no ordinary creature is native below 40", MonsterBook.Creatures.Where(c => !c.IsWinLevelCreature).Max(c => c.Level), MonsterBook.MaxMonsterLevel);
Check("first entry is the Filthy Street Urchin (town)", (MonsterBook.ById(0)?.Name, MonsterBook.ById(0)?.Level), ("Filthy Street Urchin", (int?)0));
Check("Vampire is level 27 (not 9)", MonsterBook.Creatures.Single(c => c.Name == "Vampire").Level, 27);
Check("Vampire drains experience", MonsterBook.Creatures.Single(c => c.Name == "Vampire").Attacks.Contains("lower experience 18d8"), true);
Check("young blue/white/green dragons are level 29", MonsterBook.Creatures.Where(c => c.Name is "Young Blue Dragon" or "Young White Dragon" or "Young Green Dragon").All(c => c.Level == 29), true);
Check("Lich is level 34", MonsterBook.Creatures.Single(c => c.Name == "Lich").Level, 34);
Check("Emperor Lich is level 40, 38d40", (MonsterBook.Creatures.Single(c => c.Name == "Emperor Lich").Level, MonsterBook.Creatures.Single(c => c.Name == "Emperor Lich").HitDice), (40, "38d40"));
Check("Ancient Multi-Hued Dragon breathes all five", MonsterBook.Creatures.Single(c => c.Name == "Ancient Multi-Hued Dragon").Flags.Contains("breathes lightning/poison gas/acid/frost/fire"), true);
Check("Kobold is level 1, 3d7, AC 16", (MonsterBook.ById(16)?.Name, MonsterBook.ById(16)?.Level, MonsterBook.ById(16)?.HitDice, MonsterBook.ById(16)?.ArmorClass), ("Kobold", (int?)1, "3d7", (int?)16));
Check("Floating Eye gazes to paralyse", MonsterBook.Creatures.Single(c => c.Name == "Floating Eye").Attacks, "gaze to paralyse");
Check("creature names are unique", MonsterBook.Creatures.Select(c => c.Name).Distinct().Count(), 279);
Console.WriteLine();

Console.WriteLine("Level book (milestone depths):");
Check("level row count is 22", LevelBook.Levels.Count, 22);
Check("depths ascend", LevelBook.Levels.Zip(LevelBook.Levels.Skip(1)).All(p => p.First.Depth < p.Second.Depth), true);
Check("feet is depth x 50", LevelBook.Levels.All(l => l.Feet == l.Depth * 50), true);
Check("town is depth 0", LevelBook.Town.Depth, 0);
Check("town is town", LevelBook.Town.IsTown, true);
Check("balrog level is depth 50", LevelBook.BalrogLevel.Depth, 50);
Check("balrog level is balrog", LevelBook.BalrogLevel.IsBalrogLevel, true);
Check("level 49 is not a Balrog level", new LevelInfo(49, 2450, "", "", "", "").IsBalrogLevel, false);
Check("only the last row is a Balrog level", LevelBook.Levels.Count(l => l.IsBalrogLevel), 1);
Check("ByDepth(0) is town", LevelBook.ByDepth(0)?.IsTown, true);
Check("ByDepth(50) is balrog", LevelBook.ByDepth(50)?.IsBalrogLevel, true);
Check("ByDepth(99) is null", LevelBook.ByDepth(99), null);
Check("vampires listed at their native level 27", LevelBook.ByDepth(27)?.NotableMonsters.Contains("Vampire"), true);
// Each (depth, creature) the Level book names must be that creature's c_list level in monsters.c.
var levelBookCreatures = new (int Depth, string Name)[]
{
    (1, "Kobold"), (1, "Floating Eye"), (2, "Novice Mage"), (3, "Poltergeist"), (5, "Green Naga"),
    (6, "Orc"), (7, "Lost Soul"), (10, "Brigand"), (12, "Swordsman"), (14, "Hill Giant"), (17, "Troll"),
    (20, "Quylthulg"), (25, "Giant Troll"), (27, "Vampire"), (29, "Young Blue Dragon"), (29, "Young White Dragon"),
    (29, "Young Green Dragon"), (30, "Grave Wight"), (34, "Lich"), (34, "Master Vampire"), (35, "Young Black Dragon"),
    (35, "Young Red Dragon"), (35, "Mature White Dragon"), (37, "King Vampire"), (37, "King Lich"),
    (39, "Ancient Blue Dragon"), (40, "Emperor Lich"), (40, "Ancient Red Dragon"), (40, "Ancient Multi-Hued Dragon"),
};
foreach (var (depth, name) in levelBookCreatures)
    Check($"{name} is native to level {depth} and that row exists",
        (MonsterBook.Creatures.Single(c => c.Name == name).Level, LevelBook.ByDepth(depth) is not null), (depth, true));
Console.WriteLine();

Console.WriteLine("Item book (constant.h TV_* values):");
Check("item category count is 31", ItemBook.Items.Count, 31);
Check("tvals are unique", ItemBook.Items.Select(i => i.Tval).Distinct().Count(), ItemBook.Items.Count);
Check("TV_SWORD is 23", ItemBook.ByTval(23)?.Category, "Sword");
Check("TV_HAFTED 21 / TV_POLEARM 22 / TV_DIGGING 25", (ItemBook.ByTval(21)?.Category, ItemBook.ByTval(22)?.Category, ItemBook.ByTval(25)?.Category), ("Hafted Weapon", "Polearm", "Digger"));
Check("TV_RING is 45, TV_AMULET 40", (ItemBook.ByTval(45)?.Category, ItemBook.ByTval(40)?.Category), ("Ring", "Amulet"));
Check("TV_STAFF 55, TV_WAND 65", (ItemBook.ByTval(55)?.Category, ItemBook.ByTval(65)?.Category), ("Staff", "Wand"));
Check("scrolls 70/71, potions 75/76", (ItemBook.ByTval(70)?.Category, ItemBook.ByTval(71)?.Category, ItemBook.ByTval(75)?.Category, ItemBook.ByTval(76)?.Category), ("Scroll", "Scroll", "Potion", "Potion"));
Check("TV_FOOD 80, books 90/91", (ItemBook.ByTval(80)?.Category, ItemBook.ByTval(90)?.Category, ItemBook.ByTval(91)?.Category), ("Food", "Magic Book", "Prayer Book"));
Check("TV_CHEST is 2, TV_SOFT_ARMOR 36", (ItemBook.ByTval(2)?.Category, ItemBook.ByTval(36)?.Category), ("Chest", "Soft Armour"));
Check("old invented tvals are gone (5, 26, 35 as ring)", (ItemBook.ByTval(5), ItemBook.ByTval(26), ItemBook.ByTval(35)?.Category), ((ItemInfo?)null, (ItemInfo?)null, "Hard Armour"));
Check("ego weapons count is 8", ItemBook.EgoWeapons.Count, 8);
Check("crowns count is 6", ItemBook.Crowns.Count, 6);
Check("wearable flags count is 16", ItemBook.WearableFlags.Count, 16);
Console.WriteLine();

Console.WriteLine("Spell book (player.c magic_spell / spell_names, treasure.c books):");
Check("mage spell count is 31", SpellBook.MageSpells.Count, 31);
Check("priest prayer count is 31", SpellBook.PriestPrayers.Count, 31);
Check("indices are 0..30", SpellBook.MageSpells.Select((sp, i) => sp.Index == i).All(x => x) && SpellBook.PriestPrayers.Select((sp, i) => sp.Index == i).All(x => x), true);
Check("first mage spell is Magic Missile, L1, 1 mana, 22% fail", (SpellBook.MageSpells[0].Name, SpellBook.MageSpells[0].MinLevel, SpellBook.MageSpells[0].ManaCost, SpellBook.MageSpells[0].BaseFail), ("Magic Missile", 1, 1, 22));
Check("Magic Missile does 2d6", SpellBook.MageSpells[0].Damage, "2d6");
Check("mage spell 4 is Cure Light Wounds", SpellBook.MageSpells[4].Name, "Cure Light Wounds");
Check("last mage spell is Genocide, L37, 25 mana", (SpellBook.MageSpells[^1].Name, SpellBook.MageSpells[^1].MinLevel, SpellBook.MageSpells[^1].ManaCost), ("Genocide", 37, 25));
Check("Word of Destruction is L33, 21 mana", (SpellBook.MageSpells[29].Name, SpellBook.MageSpells[29].MinLevel, SpellBook.MageSpells[29].ManaCost), ("Word of Destruction", 33, 21));
Check("Fire Ball does 72", SpellBook.MageSpells.Single(sp => sp.Name == "Fire Ball").Damage, "72");
Check("first prayer is Detect Evil", SpellBook.PriestPrayers[0].Name, "Detect Evil");
Check("last prayer is Holy Word, L39, 32 mana", (SpellBook.PriestPrayers[^1].Name, SpellBook.PriestPrayers[^1].MinLevel, SpellBook.PriestPrayers[^1].ManaCost), ("Holy Word", 39, 32));
Check("Orb of Draining is prayer 17", SpellBook.PriestPrayers[17].Name, "Orb of Draining");
Check("no Word of Recall spell or prayer", SpellBook.All.Any(sp => sp.Name.Contains("Recall")), false);
Check("no Invulnerability/Resurrection prayer", SpellBook.PriestPrayers.Any(sp => sp.Name is "Invulnerability" or "Resurrection" or "Restore Life"), false);
Check("each realm has 4 books", (SpellBook.MageSpells.Select(sp => sp.Book).Distinct().Count(), SpellBook.PriestPrayers.Select(sp => sp.Book).Distinct().Count()), (4, 4));
Check("mage book order matches MageBooks", SpellBook.MageSpells.Select(sp => sp.Book).Distinct().SequenceEqual(SpellBook.MageBooks), true);
Check("priest book order matches PriestBooks", SpellBook.PriestPrayers.Select(sp => sp.Book).Distinct().SequenceEqual(SpellBook.PriestBooks), true);
Check("mage book sizes 7/9/8/7 (treasure.c 0x7F/0xFF80/0xFF0000/0x7F000000)",
    string.Join("/", SpellBook.MageSpells.GroupBy(sp => sp.Book).Select(g => g.Count())), "7/9/8/7");
Check("priest book sizes 8/8/9/6 (0xFF/0xFF00/0x1FF0000/0x7E000000)",
    string.Join("/", SpellBook.PriestPrayers.GroupBy(sp => sp.Book).Select(g => g.Count())), "8/8/9/6");
Check("every book starts at letter 'a' and runs consecutively",
    SpellBook.All.GroupBy(sp => sp.Realm + sp.Book).All(g => g.Select((sp, i) => sp.Letter == ((char)('a' + i)).ToString()).All(x => x)), true);
Check("Confusion is 'a' in Magick I", (SpellBook.MageSpells[7].Name, SpellBook.MageSpells[7].Book, SpellBook.MageSpells[7].Letter), ("Confusion", "Magick I", "a"));
Check("Prayer is 'a' in Exorcisms and Dispellings", (SpellBook.PriestPrayers[25].Name, SpellBook.PriestPrayers[25].Letter), ("Prayer", "a"));
Check("Rangers learn every mage spell but Genocide", SpellBook.MageSpells.Count(sp => sp.OtherClasses.Contains("Ranger")), 30);
Check("Rangers get Magic Missile at 3", SpellBook.MageSpells[0].OtherClasses, "Ranger 3/1");
Check("Rogues learn 13 mage spells, from level 5", (SpellBook.MageSpells.Count(sp => sp.OtherClasses.Contains("Rogue")), SpellBook.MageSpells[1].OtherClasses.StartsWith("Rogue 5/1")), (13, true));
Check("Paladins learn every prayer", SpellBook.PriestPrayers.All(sp => sp.OtherClasses.StartsWith("Paladin ")), true);
Check("Word of Destruction is not offensive", SpellBook.MageSpells.First(sp => sp.Name == "Word of Destruction").IsOffensive, false);
Check("Magic Missile is offensive", SpellBook.MageSpells.First(sp => sp.Name == "Magic Missile").IsOffensive, true);
Console.WriteLine();

Console.WriteLine("Race & class books (player.c race[] / class[]):");
Check("race count is 8", RaceBook.Races.Count, 8);
Check("first race is Human", RaceBook.Races[0].Name, "Human");
Check("last race is Half-Troll", RaceBook.Races[^1].Name, "Half-Troll");
Check("rtclass masks 3F/3F/1F/0B/0F/05/0D/05", string.Join("/", RaceBook.Races.Select(r => r.ClassMask.ToString("X2"))), "3F/3F/1F/0B/0F/05/0D/05");
Check("Half-Troll can be Warrior or Priest", RaceBook.Races[RaceBook.RaceHalfTroll].AllowedClasses, "Warrior, Priest");
Check("Half-Troll can be Priest (2)", RaceBook.Races[RaceBook.RaceHalfTroll].CanBe(ClassBook.ClassPriest), true);
Check("Half-Troll cannot be Mage", RaceBook.Races[RaceBook.RaceHalfTroll].CanBe(ClassBook.ClassMage), false);
Check("Human can be Mage (1)", RaceBook.Races[0].CanBe(1), true);
Check("Human allows any class", RaceBook.Races[0].AllowedClasses, "any");
Check("Halfling allows Warrior/Mage/Rogue", RaceBook.Races[RaceBook.RaceHalfling].AllowedClasses, "Warrior, Mage, Rogue");
Check("Halfling cannot be Paladin (5)", RaceBook.Races[RaceBook.RaceHalfling].CanBe(ClassBook.ClassPaladin), false);
Check("Gnome allows Warrior/Mage/Priest/Rogue", RaceBook.Races[RaceBook.RaceGnome].AllowedClasses, "Warrior, Mage, Priest, Rogue");
Check("Dwarf allows Warrior/Priest", RaceBook.Races[RaceBook.RaceDwarf].AllowedClasses, "Warrior, Priest");
Check("Half-Orc allows Warrior/Priest/Rogue", RaceBook.Races[RaceBook.RaceHalfOrc].AllowedClasses, "Warrior, Priest, Rogue");
Check("Elf cannot be Paladin", RaceBook.Races[RaceBook.RaceElf].CanBe(ClassBook.ClassPaladin), false);
Check("Elf can be Ranger", RaceBook.Races[RaceBook.RaceElf].CanBe(ClassBook.ClassRanger), true);
Check("race hit dice 10/9/8/6/7/9/10/12", string.Join("/", RaceBook.Races.Select(r => r.HitDie)), "10/9/8/6/7/9/10/12");
Check("race exp factors 100/110/120/110/125/120/110/120", string.Join("/", RaceBook.Races.Select(r => r.ExpFactor)), "100/110/120/110/125/120/110/120");
Check("Half-Troll adjustments +4/-4/-2/-4/+3/-6", (RaceBook.Races[7].Str, RaceBook.Races[7].Int, RaceBook.Races[7].Wis, RaceBook.Races[7].Dex, RaceBook.Races[7].Con, RaceBook.Races[7].Chr), (4, -4, -2, -4, 3, -6));
Check("Human has no infravision, Dwarf 5", (RaceBook.Races[0].Infravision, RaceBook.Races[RaceBook.RaceDwarf].InfraRange), (false, 5));
Check("class count is 6", ClassBook.Classes.Count, 6);
Check("first class is Warrior", ClassBook.Classes[0].Name, "Warrior");
Check("class hit-die bonuses 9/0/2/6/4/6 (added to the race's)", string.Join("/", ClassBook.Classes.Select(c => c.HitDieBonus)), "9/0/2/6/4/6");
Check("Mage hit die is the race's alone", ClassBook.Classes[ClassBook.ClassMage].HitDie, "race + 0");
Check("Half-Troll Warrior hit die is 21", RaceBook.Races[RaceBook.RaceHalfTroll].HitDie + ClassBook.Classes[ClassBook.ClassWarrior].HitDieBonus, 21);
Check("class exp factors 0/30/20/0/40/35", string.Join("/", ClassBook.Classes.Select(c => c.ExpFactor)), "0/30/20/0/40/35");
Check("first spell levels 0/1/1/5/3/1", string.Join("/", ClassBook.Classes.Select(c => c.FirstSpellLevel)), "0/1/1/5/3/1");
Check("Priest notes do not claim a blunt-weapon rule", ClassBook.Classes[ClassBook.ClassPriest].Notes.Contains("Blunt weapons only"), false);
Check("skill gains: Warrior 4/4/2/2/3, Rogue 3/4/3/4/3", (ClassBook.Classes[0].SkillRow, ClassBook.Classes[3].SkillRow), ("4/4/2/2/3", "3/4/3/4/3"));
Check("Warrior primary stats per the manual", ClassBook.Classes[0].PrimeStat, "STR, CON");
Console.WriteLine();

Console.WriteLine("Paragraph book (recall renderer):");
var balrog = MonsterBook.Balrog;
string para = ParagraphBook.Render(balrog);
Check("Balrog paragraph mentions the win condition", para.Contains("WIN CONDITION", StringComparison.OrdinalIgnoreCase), true);
Check("Balrog paragraph mentions its name", para.Contains("Balrog", StringComparison.OrdinalIgnoreCase), true);
Check("Render(unknown id) returns null", ParagraphBook.Render(9999), null);
Check("Balrog paragraph says it appears from level 50", para.Contains("level 50"), true);
Check("Quylthulg paragraph says it has no attacks", ParagraphBook.Render(174)?.Contains("Attacks: none"), true);
var mice = ParagraphBook.Search("Mouse").ToList();
Check("search 'Mouse' finds the Mouse", mice.Count >= 1, true);
Check("search 'Mouse' first result is Giant White Mouse", mice[0].Name, "Giant White Mouse");
Check("search 'undead' finds the Vampire", ParagraphBook.Search("undead").Any(c => c.Name == "Vampire"), true);
Console.WriteLine();

Console.WriteLine("ScanGuide (guided scan recipes):");
Check("recipe count is 14", ScanGuide.Recipes.Count, 14);
var chp = ScanGuide.Recipes.First(r => r.Field == "chp");
Check("chp is Int16 (types.h int16 chp)", chp.Width, ScanWidth.Int16);
Check("mhp (max HP) is Int16", ScanGuide.ByField("mhp")?.Width, ScanWidth.Int16);
Check("mhp is labelled Max HP", ScanGuide.ByField("mhp")?.DisplayName, "Max HP");
Check("cmana is Int16", ScanGuide.ByField("cmana")?.Width, ScanWidth.Int16);
Check("mana (max mana) is Int16", ScanGuide.ByField("mana")?.Width, ScanWidth.Int16);
Check("gold is Int32", ScanGuide.ByField("au")?.Width, ScanWidth.Int32);
Check("food is Int16", ScanGuide.ByField("food")?.Width, ScanWidth.Int16);
Check("chp suggested default is 30", chp.SuggestedDefault, 30L);
var lev = ScanGuide.Recipes.First(r => r.Field == "lev");
Check("lev is Int16", lev.Width, ScanWidth.Int16);
Check("lev max is 40 (MaxLevel)", lev.TypicalMax, (long)PlayerFormat.MaxLevel);
var str = ScanGuide.Recipes.First(r => r.Field == "str");
Check("str is Byte", str.Width, ScanWidth.Byte);
Check("str range is '3..118'", str.Range, "3..118");
Check("all six stat recipes are Byte, 3..118",
    new[] { "str", "int", "wis", "dex", "con", "chr" }.Select(ScanGuide.ByField).All(r => r is { Width: ScanWidth.Byte, TypicalMin: 3, TypicalMax: 118 }), true);
Check("str hint tells you to scan 18 + xx", str.HowToRead.Contains("18 + xx"), true);
Console.WriteLine();

Console.WriteLine("ScanValue helpers (parse / fit / canonicalize):");
Check("parse '30' -> 30", ScanValue.TryParse("30", out long v30) ? v30 : -1, 30L);
Check("parse '0x1E' -> 30", ScanValue.TryParse("0x1E", out long vhex) ? vhex : -1, 30L);
Check("parse '1Eh' -> 30", ScanValue.TryParse("1Eh", out long vh) ? vh : -1, 30L);
Check("parse '' -> false", ScanValue.TryParse("", out _), false);
Check("parse '   ' -> false", ScanValue.TryParse("   ", out _), false);
Check("parse 'garbage' -> false", ScanValue.TryParse("garbage", out _), false);
Check("fit 30 in Byte", ScanValue.FitsWidth(30, ScanWidth.Byte), true);
Check("fit 300 in Byte", ScanValue.FitsWidth(300, ScanWidth.Byte), false);
Check("fit 300 in Int16", ScanValue.FitsWidth(300, ScanWidth.Int16), true);
Check("fit 70000 in Int16", ScanValue.FitsWidth(70000, ScanWidth.Int16), false);
Check("fit 70000 in Int32", ScanValue.FitsWidth(70000, ScanWidth.Int32), true);
Check("canonicalize -1 Byte -> 0xFF", ScanValue.Canonicalize(-1, ScanWidth.Byte), (long)0xFF);
Check("canonicalize -1 Int16 -> 0xFFFF", ScanValue.Canonicalize(-1, ScanWidth.Int16), (long)0xFFFF);
Check("canonicalize 30 Int32 -> 30", ScanValue.Canonicalize(30, ScanWidth.Int32), 30L);
Console.WriteLine();

Console.WriteLine("FrozenValueViewModel width guard:");
// A fake host that records writes but never touches real memory.
var writes = new List<(nuint addr, long value, ScanWidth width)>();
IScanHost fakeHost = new FakeHost(writes);
var frozen = new FrozenValueViewModel(fakeHost, (nuint)0x1000, ScanWidth.Byte, 30)
{
    Label = "Current HP"
};
Check("frozen live reads 30", frozen.Live, 30L);
Check("frozen target reads 30", frozen.Target, 30L);
frozen.Target = 50;
Check("set Target=50 writes through host", writes.Count, 1);
Check("write value is 50", writes[0].value, 50L);
Check("write width is Byte", writes[0].width, ScanWidth.Byte);
int before = writes.Count;
frozen.Target = 500;  // doesn't fit Byte -> rejected
Check("set Target=500 (too big for Byte) is rejected", writes.Count, before);
Check("target reverts to 50 after reject", frozen.Target, 50L);
frozen.Frozen = true;
frozen.ApplyFreeze();
Check("ApplyFreeze writes when frozen", writes.Count, before + 1);
Check("ApplyFreeze writes target 50", writes[^1].value, 50L);
frozen.Frozen = false;
int before2 = writes.Count;
frozen.ApplyFreeze();
Check("ApplyFreeze no-op when not frozen", writes.Count, before2);
frozen.RefreshLive(99);
Check("RefreshLive updates Live", frozen.Live, 99L);
Console.WriteLine();

Console.WriteLine();
Console.WriteLine(failures == 0 ? "ALL CHECKS PASSED" : $"{failures} CHECK(S) FAILED");
return failures == 0 ? 0 : 1;

/// <summary>A sparse guest address space for the teleport checks; chosen addresses can be made to fail writes.</summary>
sealed class FakeGuestMemory : IGuestMemory
{
    private readonly List<(nuint Base, byte[] Bytes)> _regions = new();
    private readonly Dictionary<nuint, int> _failFrom = new();
    private readonly Dictionary<nuint, int> _writeCounts = new();

    /// <summary>Every successful write, in order.</summary>
    public List<(nuint Address, byte[] Bytes)> WriteLog { get; } = new();

    public void Map(nuint address, byte[] bytes) => _regions.Add((address, bytes));

    /// <summary>Writes to <paramref name="address"/> fail from the <paramref name="nth"/> one (1-based) on.</summary>
    public void FailFrom(nuint address, int nth) => _failFrom[address] = nth;

    public byte Peek(nuint address) => Read(address, 1)[0];

    public byte[] Read(nuint address, int count)
    {
        foreach (var (b, bytes) in _regions)
            if (address >= b && address + (nuint)count <= b + (nuint)bytes.Length)
                return bytes.AsSpan((int)(address - b), count).ToArray();
        return Array.Empty<byte>();
    }

    public bool Write(nuint address, byte[] data)
    {
        int n = _writeCounts[address] = _writeCounts.GetValueOrDefault(address) + 1;
        if (_failFrom.TryGetValue(address, out int from) && n >= from) return false;
        foreach (var (b, bytes) in _regions)
        {
            if (address < b || address + (nuint)data.Length > b + (nuint)bytes.Length) continue;
            data.CopyTo(bytes, (int)(address - b));
            WriteLog.Add((address, (byte[])data.Clone()));
            return true;
        }
        return false;
    }
}

sealed class FakeHost(List<(nuint, long, ScanWidth)> writes) : IScanHost
{
    public bool Write(nuint address, long value, ScanWidth width)
    {
        writes.Add((address, value, width));
        return true;
    }
    public bool Read(nuint address, ScanWidth width, out long value) { value = 0; return false; }
    public void ReportWriteFailure(nuint address) { }
}
