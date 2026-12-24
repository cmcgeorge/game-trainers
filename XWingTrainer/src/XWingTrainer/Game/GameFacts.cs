namespace XWingTrainer.Game;

/// <summary>
/// Provenance-tagged facts and executable constants for <c>Star Wars: X-Wing (Collector's CD-ROM, 1994)</c>.
/// All values are <c>[Confirmed]</c> against the shipped <c>BWING.EXE</c> (291,871 bytes),
/// <c>BFRONT.OVL</c> (594,916 bytes), <c>BFLIGHT.OVL</c> (258,366 bytes), and <c>TOPACE5.PLT</c> (1,706 bytes).
/// </summary>
public static class GameFacts
{
    public const string GameTitle = "Star Wars: X-Wing (Collector's CD-ROM, 1994)";
    public const string Developer = "Totally Games / LucasArts (Lawrence Holland & Edward Kilham)";

    /// <summary>[Confirmed] Main resident DOS executable (<c>BWING.EXE</c>, Microsoft C 7.0 + MOVE overlays).</summary>
    public const string MainExecutable = "BWING.EXE";
    public const int BwingExeSize = 291_871;

    /// <summary>[Confirmed] Front-end overlay (<c>BFRONT.OVL</c>) and flight engine overlay (<c>BFLIGHT.OVL</c>).</summary>
    public const string BFrontOverlayName = "BFRONT.OVL";
    public const int BfrontOvlSize = 594_916;
    public const string BFlightOverlayName = "BFLIGHT.OVL";
    public const int BflightOvlSize = 258_366;

    /// <summary>[Confirmed] MZ header size (<c>0x1600</c>) and <c>DGROUP</c> image paragraph (<c>0x3F1C</c>) in <c>BWING.EXE</c>.</summary>
    public const int BwingHeaderSize = 0x1600;
    public const int BwingDgroupParagraph = 0x3F1C;

    /// <summary>[Confirmed] File offset of <c>DGROUP:0000</c> inside <c>BWING.EXE</c> (header <c>0x1600</c> + paragraph <c>0x3F1C * 16</c> = <c>0x407C0</c>).</summary>
    public const int BwingDgroupFileOffset = 0x407C0;

    /// <summary>[Confirmed] Initialized <c>DGROUP</c> size in <c>BWING.EXE</c> (<c>0x4741F - 0x407C0 = 0x6C5F</c> bytes).</summary>
    public const int InitializedDgroupSize = 0x6C5F;

    /// <summary>[Confirmed] Full <c>DGROUP</c> extent including BSS and stack (<c>0xF270</c> bytes).</summary>
    public const int DataSegmentSize = 0xF270;

    /// <summary>DOSBox / DOSBox-X process names scanned when attaching to the running game.</summary>
    public static readonly IReadOnlyList<string> EmulatorProcessNames = new[]
    {
        "DOSBox",
        "dosbox",
        "dosbox-x",
        "DOSBox-X",
        "dosbox-staging",
    };

    /// <summary>Common installation directories for the GOG Collector's CD-ROM release.</summary>
    public static readonly IReadOnlyList<string> DefaultInstallPaths = new[]
    {
        @"C:\Program Files (x86)\GOG Galaxy\Games\Star Wars - X-Wing CD (1994)",
        @"C:\GOG Games\Star Wars - X-Wing CD (1994)",
    };

    /// <summary>[Confirmed] Four flyable Rebel Alliance starfighters in the Collector's CD-ROM edition.</summary>
    public static readonly IReadOnlyList<string> PlayerCrafts = new[]
    {
        "X-Wing",
        "Y-Wing",
        "A-Wing",
        "B-Wing",
    };

    /// <summary>[Confirmed] Number of operations in each of the 5 Tours of Duty (<c>DGROUP:0x10C6</c>).</summary>
    public static readonly IReadOnlyList<byte> TourLengths = new byte[]
    {
        12, // Tour 1: A New Ally
        12, // Tour 2: The Great Search
        14, // Tour 3: The Gathering Storm
        20, // Tour 4: Imperial Pursuit
        20, // Tour 5: B-Wing
    };

    /// <summary>[Confirmed] Tour of Duty score thresholds for promotion to Ranks 1..5 (<c>DGROUP:0x10F2</c>, 5 x uint32 LE).</summary>
    public static readonly IReadOnlyList<uint> RankScoreThresholds = new uint[]
    {
        20_000u,  // Rank 1: Flight Officer
        50_000u,  // Rank 2: Lieutenant
        100_000u, // Rank 3: Captain
        250_000u, // Rank 4: Commander
        500_000u, // Rank 5: General
    };

    /// <summary>[Confirmed] Single-mission score thresholds for Kalidor Crescent enhancements 1..6 (<c>DGROUP:0x1106</c>, 6 x uint16 LE).</summary>
    public static readonly IReadOnlyList<ushort> KalidorScoreThresholds = new ushort[]
    {
        10_000, // 1: Kalidor Crescent
        12_000, // 2: Bronze Cluster
        14_000, // 3: Silver Scimitar
        16_000, // 4: Golden Wings
        18_000, // 5: Diamond Eyes
        20_000, // 6: Talons of Hoth
    };
}
