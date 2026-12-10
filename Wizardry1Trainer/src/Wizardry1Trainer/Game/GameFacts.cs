namespace Wizardry1Trainer.Game;

/// <summary>
/// Static game facts about Wizardry 1: Proving Grounds of the Mad Overlord (Sir-Tech, 1981),
/// used by the trainer's UI and reference tabs.
/// </summary>
public static class GameFacts
{
    public const string GameTitle = "Wizardry: Proving Grounds of the Mad Overlord";
    public const string GameYear = "1981";
    public const string GameDeveloper = "Sir-Tech Software, Inc.";
    public const string GameAuthors = "Andrew C. Greenberg & Robert Woodhead";

    /// <summary>Process names the trainer looks for as emulator hints.</summary>
    public static readonly string[] EmulatorHints =
        { "dosbox", "dosbox-x", "dosbox-staging", "boxer" };

    /// <summary>The launcher batch file name.</summary>
    public const string LauncherBatch = "WIZ1.BAT";

    /// <summary>The disk image name.</summary>
    public const string DiskImage = "WIZ1.DSK";

    /// <summary>The p-system emulator that runs the disk image.</summary>
    public const string EmulatorExe = "WIZDOS.COM";

    /// <summary>Character record size in bytes (TCHAR).</summary>
    public const int RecordSize = CharacterFormat.RecordSize;

    /// <summary>Maximum party size.</summary>
    public const int MaxPartySize = 6;

    /// <summary>Dungeon dimensions (20 x 20 per level).</summary>
    public const int MazeSize = 20;

    /// <summary>Number of dungeon levels.</summary>
    public const int DungeonLevels = 10;

    // --- experience table (scenario record ZEXP) ------------------------------

    /// <summary>Columns per class in <see cref="ExperienceTable"/> (Pascal <c>ARRAY[0..12]</c>).</summary>
    public const int ExperienceColumns = 13;

    /// <summary>
    /// The game's own experience table, verbatim: the scenario's <c>ZEXP</c> record, typed
    /// <c>TEXP = ARRAY[FIGHTER..NINJA] OF ARRAY[0..12] OF TWIZLONG</c> (8 x 13 x 6 = 624 bytes).
    /// <c>SCENARIO.DATA</c>'s table of contents puts it at block 72 (file offset <c>0x9000</c>);
    /// it is identical in the copy extracted from the shipped <c>WIZ1.DSK</c>. Rows are classes in
    /// <see cref="CharacterFormat.ClassNames"/> order. Column <c>n</c> (1..12) is the total
    /// experience a level-<c>n</c> character needs before the Review Board raises them to
    /// <c>n + 1</c>; column 0 is the fixed extra cost of every level beyond 13. Thresholds are per
    /// class -- there is no single table. Read by <c>CHNEWLEV</c> in the Pascal source
    /// (<c>CASTLE2.TEXT</c>); see <see cref="ExperienceForLevel"/>.
    /// </summary>
    public static readonly long[][] ExperienceTable =
    {
        //          [0] step,  L2,    L3,    L4,    L5,     L6,     L7,     L8,     L9,      L10,     L11,     L12,     L13
        new long[] { 289_709, 1_000, 1_724, 2_972, 5_124,  8_834, 15_231, 26_260, 45_275,  78_060, 134_586, 232_044, 400_075 }, // Fighter
        new long[] { 318_529, 1_100, 1_896, 3_268, 5_634,  9_713, 16_746, 28_872, 49_779,  85_825, 147_974, 255_127, 439_874 }, // Mage
        new long[] { 304_132, 1_050, 1_810, 3_120, 5_379,  9_274, 15_989, 27_567, 47_529,  81_946, 141_286, 243_596, 419_993 }, // Priest
        new long[] { 260_639,   900, 1_551, 2_674, 4_610,  7_948, 13_703, 23_625, 40_732,  70_227, 121_081, 208_760, 359_931 }, // Thief
        new long[] { 438_479, 1_200, 2_105, 3_692, 6_477, 11_363, 19_935, 34_973, 61_356, 107_642, 188_845, 331_307, 581_240 }, // Bishop
        new long[] { 456_601, 1_250, 2_192, 3_845, 6_745, 11_833, 20_759, 36_419, 63_892, 112_091, 196_650, 345_000, 605_263 }, // Samurai
        new long[] { 475_008, 1_300, 2_280, 4_000, 7_017, 12_310, 21_596, 37_887, 66_468, 116_610, 204_578, 358_908, 629_663 }, // Lord
        new long[] { 529_756, 1_450, 2_543, 4_461, 7_826, 13_729, 24_085, 42_254, 74_129, 130_050, 228_157, 400_275, 702_236 }, // Ninja
    };

    /// <summary>
    /// Total experience a character of class <paramref name="cls"/> (0 = Fighter .. 7 = Ninja)
    /// must have for the Review Board to raise them to <paramref name="level"/>. Mirrors
    /// <c>CHNEWLEV</c>: a level-<c>n</c> character needs <c>EXP2NEXT[class][n]</c> when
    /// <c>n &lt;= 12</c>, otherwise <c>EXP2NEXT[class][12]</c> plus <c>EXP2NEXT[class][0]</c> once for
    /// each of levels 13..<c>n</c>. Level 1 (or below) needs nothing.
    /// </summary>
    public static long ExperienceForLevel(int cls, int level)
    {
        if (cls < 0 || cls >= ExperienceTable.Length)
            throw new ArgumentOutOfRangeException(nameof(cls), cls, "class must be 0 (Fighter) .. 7 (Ninja)");
        if (level <= 1) return 0;
        var row = ExperienceTable[cls];
        int current = level - 1;                 // the level being reviewed (CHARLEV)
        if (current <= 12) return row[current];
        return row[12] + (long)(current - 12) * row[0];
    }
}
