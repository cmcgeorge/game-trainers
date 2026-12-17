namespace Civilization2MultiplayerGoldTrainer.Game;

/// <summary>
/// Facts about the target that are not layout: what the process is called, how to recognise the build
/// the offsets were recovered against, the limits the engine itself enforces, and the presets the UI
/// offers. Everything positional lives in <see cref="Civ2Layout"/>.
/// </summary>
public static class GameFacts
{
    /// <summary>Process name of the game, without ".exe".</summary>
    public const string ProcessName = "civ2";

    /// <summary>Substrings that mark a process as a plausible target when no exact match exists.</summary>
    public static readonly string[] TargetHints = { "civ2" };

    /// <summary>Human-readable name of the game.</summary>
    public const string GameTitle = "Civilization II Multiplayer Gold Edition";

    // --- build fingerprint -----------------------------------------------------------------------

    /// <summary>
    /// PE link timestamp of the build the static offsets were recovered against: the executable on the
    /// Multiplayer Gold Edition CD (1998-11-16 21:31:32 UTC). [Confirmed]
    /// </summary>
    public const uint KnownTimeDateStamp = 0x365099B4;

    /// <summary>File size of that executable, in bytes. [Confirmed]</summary>
    public const int KnownFileSize = 1_970_688;

    /// <summary>The version string that build carries in its own data section (VA 0x005B2DAC).</summary>
    public const string KnownVersionString = "5.2.5f Multiplayer 16-November-98";

    /// <summary>Label for the known build, for status lines.</summary>
    public const string KnownBuildName = "5.2.5f Multiplayer 16-November-98 (the Multiplayer Gold Edition CD)";

    /// <summary>SHA-256 of the unmodified CD executable.</summary>
    public const string OriginalSha256 = "F5196E31A6BC1331E503064B38FEAFC1353141735650079D90F95079EDB04C40";

    // --- engine limits ---------------------------------------------------------------------------

    /// <summary>Civilization slots: slot 0 is the barbarians, 1–7 are the playable civs.</summary>
    public const int MaxCivs = 8;

    /// <summary>City slots in the static city array.</summary>
    public const int MaxCities = 256;

    /// <summary>Unit slots in the static unit array.</summary>
    public const int MaxUnits = 2048;

    /// <summary>
    /// Advance slots in the rules. Under the stock rules that is 88 advances, Plumbing (present but
    /// switched off, with "no" for its prerequisites), Future Technology, and ten spare slots.
    /// </summary>
    public const int TechCount = 100;

    /// <summary>Slot of Future Technology, which the game counts rather than flags.</summary>
    public const int FutureTechId = 89;

    /// <summary>Entries in the improvement table: "Nothing", 38 improvements and 28 wonders.</summary>
    public const int ImprovementCount = 67;

    /// <summary>First improvement id that is a Wonder of the World.</summary>
    public const int FirstWonderId = 39;

    /// <summary>Wonders of the World.</summary>
    public const int WonderCount = 28;

    /// <summary>The Palace: one per civilization, so bulk "add buildings" actions leave it alone.</summary>
    public const int PalaceId = 1;

    /// <summary>
    /// Last ordinary city building. Ids 35–37 are spaceship parts and 38 is Capitalization, none of
    /// which is a building a city can simply own.
    /// </summary>
    public const int LastBuildingId = 34;

    /// <summary>Unit type slots in the rules.</summary>
    public const int UnitTypeCount = 62;

    /// <summary>Forms of government, Anarchy (0) to Democracy (6).</summary>
    public const int GovernmentCount = 7;

    /// <summary>Entries in the leader (tribe) table.</summary>
    public const int LeaderCount = 21;

    /// <summary>
    /// The largest treasury the game keeps. [Confirmed] — a treasury written as 99,999 came back as
    /// 29,999 after one end of turn (clamped to 30,000, then one gold of upkeep).
    /// </summary>
    public const int MaxTreasury = 30_000;

    /// <summary>Largest city size the trainer will write. The engine stores size in one byte.</summary>
    public const int MaxCitySize = 40;

    /// <summary>Research points banked by "Finish research": above any advance's cost, inside an int16.</summary>
    public const int ResearchBank = 30_000;

    /// <summary>Largest value the food and shield boxes are allowed to take (both are signed 16-bit).</summary>
    public const int MaxBox = 30_000;

    /// <summary>Tax, luxury and science rates are stored in tenths and must total ten.</summary>
    public const int RateTotal = 10;

    // --- trainer behaviour -----------------------------------------------------------------------

    /// <summary>Poll / freeze interval.</summary>
    public const int PollIntervalMs = 500;

    /// <summary>Display names of the six difficulty levels, Chieftain (0) to Deity (5).</summary>
    public static readonly string[] Difficulties = DefaultRules.Difficulties;

    /// <summary>Display names of the barbarian activity settings.</summary>
    public static readonly string[] BarbarianLevels = { "Villages only", "Roving bands", "Restless tribes", "Raging hordes" };

    /// <summary>Formats a game year the way the status panel does (4000 B.C., A.D. 1850).</summary>
    public static string FormatYear(int year) => year < 0 ? $"{-year} B.C." : $"A.D. {year}";
}
