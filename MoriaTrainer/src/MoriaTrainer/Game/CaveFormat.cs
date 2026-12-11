namespace MoriaTrainer.Game;

/// <summary>
/// One cell of <c>cave[MAX_HEIGHT][MAX_WIDTH]</c> (<c>source/variable.c</c>) and the pure logic behind the
/// Map Reveal tab. The cell is <c>source/types.h</c> <c>cave_type</c>: <c>int8u cptr; int8u tptr; int8u fval;</c>
/// followed by the one-bit fields <c>lr, fm, pl, tl</c>. Both branches of the <c>#if</c> (<c>unsigned int</c>
/// bit-fields, or <c>unsigned char</c> ones under <c>MSDOS</c>) give the same 4-byte cell under DJGPP's GCC,
/// which packs bit-fields from bit 0 into the byte after <c>fval</c>. <c>save.c</c> stores the same four
/// flags in that order (<c>lr &lt;&lt; 4 | fm &lt;&lt; 5 | pl &lt;&lt; 6 | tl &lt;&lt; 7</c>).
/// </summary>
public static class CaveFormat
{
    // --- cell layout ----------------------------------------------------------
    /// <summary><c>cptr</c>: <c>m_list</c> index of the creature on the cell (1 = the player, 0 = none).</summary>
    public const int CptrOff  = 0;

    /// <summary><c>tptr</c>: <c>t_list</c> index of the object/door/stair/trap on the cell (0 = none).</summary>
    public const int TptrOff  = 1;

    /// <summary><c>fval</c>: the terrain (see the <c>Fval*</c> constants).</summary>
    public const int FvalOff  = 2;

    /// <summary>The byte holding the four one-bit flags.</summary>
    public const int FlagsOff = 3;

    /// <summary><c>lr</c>: part of a room that is lit when entered.</summary>
    public const byte FlagLr = 0x01;

    /// <summary><c>fm</c>: field mark — the object (door, stair, item) on this cell is known.</summary>
    public const byte FlagFm = 0x02;

    /// <summary><c>pl</c>: permanent light — the cell is drawn on the map.</summary>
    public const byte FlagPl = 0x04;

    /// <summary><c>tl</c>: temporary light (the player's lamp).</summary>
    public const byte FlagTl = 0x08;

    // --- cptr values (constant.h MIN_MONIX) --------------------------------------
    /// <summary><c>cptr</c> of a cell with no creature on it.</summary>
    public const byte CptrNone = 0;

    /// <summary>
    /// <c>cptr</c> of the player's own cell: <c>m_list</c> index 1 is the player, monsters start at
    /// <c>MIN_MONIX</c> 2 (<c>constant.h</c>). Monsters attack whichever cell holds it
    /// (<c>creature.c</c> <c>make_move</c>: <c>if (c_ptr-&gt;cptr == 1) make_attack(monptr)</c>).
    /// </summary>
    public const byte CptrPlayer = 1;

    // --- fval values (constant.h) ----------------------------------------------
    public const byte FvalNullWall     = 0;
    public const byte FvalDarkFloor    = 1;
    public const byte FvalLightFloor   = 2;
    public const byte FvalCorrFloor    = 3;  // corridors, and open or broken doors (generate.c place_open_door)
    public const byte FvalBlockedFloor = 4;  // closed/locked/stuck/secret door or rubble
    public const byte FvalMaxOpenSpace = 3;  // MAX_OPEN_SPACE: the player can stand on fval <= 3
    public const byte FvalMaxCaveFloor = 4;  // MAX_CAVE_FLOOR: fval <= 4 is floor
    public const byte FvalTmp1Wall     = 8;  // only during generation
    public const byte FvalTmp2Wall     = 9;  // only during generation
    public const byte FvalGraniteWall  = 12; // MIN_CAVE_WALL
    public const byte FvalMagmaWall    = 13;
    public const byte FvalQuartzWall   = 14;
    public const byte FvalBoundaryWall = 15; // the permanent wall around the level (generate.c place_boundary)

    // --- the town (generate.c generate_cave) ----------------------------------------
    /// <summary>
    /// Rows the town uses: <c>cur_height = SCREEN_HEIGHT</c> (22). The town is the top-left 22 × 66 corner of
    /// the same <c>cave</c> array (same 198-cell row stride); <c>blank_cave</c> zeroes the rest.
    /// </summary>
    public const int TownRows = 22;

    /// <summary>Columns the town uses: <c>cur_width = SCREEN_WIDTH</c> (66).</summary>
    public const int TownCols = 66;

    /// <summary>Byte offset of cell (<paramref name="row"/>, <paramref name="col"/>) within the grid.</summary>
    public static int CellOffset(int row, int col) => (row * PlayerFormat.CaveCols + col) * PlayerFormat.CaveCellSize;

    /// <summary>
    /// True for the terrain a finished dungeon level holds inside its border: a floor (1..4) or a granite,
    /// magma or quartz wall (12..14). <c>fill_cave</c> turns every leftover 0/8/9 into granite before
    /// <c>place_boundary</c> runs (<c>generate.c</c> <c>cave_gen</c>).
    /// </summary>
    public static bool IsInteriorTerrain(byte fval) =>
        fval is >= FvalDarkFloor and <= FvalMaxCaveFloor or >= FvalGraniteWall and <= FvalQuartzWall;

    /// <summary>
    /// True for terrain the player can stand on: dark, lit or corridor floor (1..3; open and broken doors
    /// are corridor floor). The game's own teleports refuse <c>fval &gt;= MIN_CLOSED_SPACE</c> (4)
    /// (<c>misc3.c</c> <c>teleport</c>, <c>spells.c</c> <c>teleport_to</c>) and a step needs
    /// <c>fval &lt;= MAX_OPEN_SPACE</c> (<c>moria3.c</c> <c>move_char</c>). <c>NULL_WALL</c> (0) satisfies
    /// the game's test but never survives <c>fill_cave</c>, so it is refused here.
    /// </summary>
    public static bool IsOpenFloor(byte fval) => fval is >= FvalDarkFloor and <= FvalMaxOpenSpace;

    /// <summary>
    /// True when (<paramref name="row"/>, <paramref name="col"/>) is inside a dungeon level's permanent wall —
    /// the game's <c>in_bounds</c> (<c>misc1.c</c>) with <c>cur_height</c> 66 and <c>cur_width</c> 198.
    /// </summary>
    public static bool IsInsideDungeon(int row, int col) =>
        row > 0 && row < PlayerFormat.CaveRows - 1 && col > 0 && col < PlayerFormat.CaveCols - 1;

    /// <summary>A short name for an <c>fval</c>, for refusal messages.</summary>
    public static string DescribeFval(byte fval) => fval switch
    {
        FvalNullWall     => "blank (NULL_WALL)",
        FvalDarkFloor    => "dark floor",
        FvalLightFloor   => "lit floor",
        FvalCorrFloor    => "corridor floor",
        FvalBlockedFloor => "a closed or secret door or rubble",
        FvalGraniteWall  => "a granite wall",
        FvalMagmaWall    => "a magma vein",
        FvalQuartzWall   => "a quartz vein",
        FvalBoundaryWall => "the permanent wall",
        _                => $"terrain {fval}",
    };

    /// <summary>
    /// True when <paramref name="grid"/> (at least <see cref="PlayerFormat.CaveBytes"/> bytes) is the cave
    /// array of a dungeon level: every cell of the top and bottom rows and the left and right columns is
    /// <c>BOUNDARY_WALL</c> (a dungeon level is the full 66 × 198; the town is 22 × 66 and fails), and every
    /// other cell holds interior terrain.
    /// </summary>
    public static bool LooksLikeDungeon(ReadOnlySpan<byte> grid)
    {
        int rows = PlayerFormat.CaveRows, cols = PlayerFormat.CaveCols;
        if (grid.Length < PlayerFormat.CaveBytes) return false;
        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                byte fval = grid[CellOffset(r, c) + FvalOff];
                bool border = r == 0 || r == rows - 1 || c == 0 || c == cols - 1;
                if (border ? fval != FvalBoundaryWall : !IsInteriorTerrain(fval)) return false;
            }
        }
        return true;
    }

    /// <summary>
    /// The game's own magic mapping (<c>spells.c</c> <c>map_area</c>) applied to the whole level instead of
    /// the area around the screen: for every floor cell and its eight neighbours, a wall
    /// (<c>fval &gt;= MIN_CAVE_WALL</c>) gets <c>pl</c>, and a cell holding an object (<c>tptr != 0</c>) gets
    /// <c>fm</c>. <c>map_area</c> sets <c>fm</c> only for doors, stairs, rubble and visible traps; the
    /// trainer cannot read <c>t_list</c>, so it marks every object, which for items is what object
    /// detection does (<c>spells.c</c> <c>detect_object</c>). Invisible traps stay hidden (the map draws
    /// them as floor). Returns each cell index with the bits to OR into its flag byte, only for cells
    /// that would change; it never clears a bit and never touches <c>cptr</c>, <c>tptr</c> or <c>fval</c>.
    /// </summary>
    public static List<(int Cell, byte Bits)> RevealBits(ReadOnlySpan<byte> grid)
    {
        int rows = PlayerFormat.CaveRows, cols = PlayerFormat.CaveCols;
        var wanted = new byte[rows * cols];
        for (int r = 1; r < rows - 1; r++)
        {
            for (int c = 1; c < cols - 1; c++)
            {
                if (grid[CellOffset(r, c) + FvalOff] > FvalMaxCaveFloor) continue;
                for (int nr = r - 1; nr <= r + 1; nr++)
                {
                    for (int nc = c - 1; nc <= c + 1; nc++)
                    {
                        int off = CellOffset(nr, nc);
                        if (grid[off + FvalOff] >= FvalGraniteWall) wanted[nr * cols + nc] |= FlagPl;
                        else if (grid[off + TptrOff] != 0) wanted[nr * cols + nc] |= FlagFm;
                    }
                }
            }
        }

        var result = new List<(int Cell, byte Bits)>();
        for (int i = 0; i < wanted.Length; i++)
        {
            byte add = (byte)(wanted[i] & ~grid[i * PlayerFormat.CaveCellSize + FlagsOff]);
            if (add != 0) result.Add((i, add));
        }
        return result;
    }
}
