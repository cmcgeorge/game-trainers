namespace XWingTrainer.Game;

/// <summary>Rebel Alliance Starfighter Command commission rank (<c>0..5</c> at <c>.PLT+0x0003</c>).</summary>
public sealed record RankInfo(
    byte Id,
    string Name,
    uint RequiredTourScore,
    string Description);

/// <summary>Kalidor Crescent combat decoration tier (<c>0..6</c> at <c>.PLT+0x0011</c>).</summary>
public sealed record KalidorTierInfo(
    byte Level,
    string Name,
    uint SingleMissionScoreThreshold,
    string Description);

/// <summary>Tour of Duty campaign ribbon (<c>0..4</c> at <c>.PLT+0x000A..0x000E</c>).</summary>
public sealed record TourRibbonInfo(
    int TourIndex,
    string RibbonName,
    string CampaignName,
    int OperationsCount,
    string Citation);

/// <summary>
/// Reference tables for Rebel Alliance ranks, Kalidor Crescent upgrades, and Tour of Duty ribbons,
/// pinned to the score tables in <c>BWING.EXE</c> (<c>DGROUP:0x10F2</c> and <c>DGROUP:0x1106</c>).
/// </summary>
public static class RankMedalBook
{
    /// <summary>[Confirmed] The 6 Rebel Alliance pilot ranks (<c>0..5</c>) and their promotion thresholds at <c>DGROUP:0x10F2</c>.</summary>
    public static readonly IReadOnlyList<RankInfo> Ranks = new RankInfo[]
    {
        new(0, "Flight Cadet",   0u,       "Initial Rebel Alliance Starfighter Command training rank."),
        new(1, "Flight Officer", 20_000u,  "Commissioned line pilot; awarded at 20,000 Tour of Duty points."),
        new(2, "Lieutenant",     50_000u,  "Section lead rank; awarded at 50,000 Tour of Duty points."),
        new(3, "Captain",        100_000u, "Flight leader rank; awarded at 100,000 Tour of Duty points."),
        new(4, "Commander",      250_000u, "Squadron commander rank; awarded at 250,000 Tour of Duty points."),
        new(5, "General",        500_000u, "Highest Starfighter Command rank; awarded at 500,000 Tour of Duty points."),
    };

    /// <summary>[Confirmed] The 7 Kalidor Crescent states (<c>0..6</c>) and their single-mission score thresholds at <c>DGROUP:0x1106</c>.</summary>
    public static readonly IReadOnlyList<KalidorTierInfo> KalidorTiers = new KalidorTierInfo[]
    {
        new(0, "None",             0u,      "No Kalidor Crescent awarded yet."),
        new(1, "Kalidor Crescent", 10_000u, "Base crescent awarded for scoring 10,000+ points in a single Tour mission."),
        new(2, "Bronze Cluster",   12_000u, "First upgrade attached to the Kalidor Crescent (12,000+ single-mission points)."),
        new(3, "Silver Scimitar",  14_000u, "Second upgrade attached to the Kalidor Crescent (14,000+ single-mission points)."),
        new(4, "Golden Wings",     16_000u, "Third upgrade attached to the Kalidor Crescent (16,000+ single-mission points)."),
        new(5, "Diamond Eyes",     18_000u, "Fourth upgrade attached to the Kalidor Crescent (18,000+ single-mission points)."),
        new(6, "Talons of Hoth",   20_000u, "Supreme Kalidor Crescent decoration (20,000+ single-mission points)."),
    };

    /// <summary>[Confirmed] The 5 Tour of Duty completion ribbons (<c>.PLT+0x000A..0x000E</c>) and operation counts (<c>DGROUP:0x10C6</c>).</summary>
    public static readonly IReadOnlyList<TourRibbonInfo> TourRibbons = new TourRibbonInfo[]
    {
        new(0, "Tour 1 Ribbon", "Tour of Duty I: A New Ally",          12, "Awarded for completing all 12 operations of Tour of Duty I (with Alderaanian Starburst on evacuation)."),
        new(1, "Tour 2 Ribbon", "Tour of Duty II: The Great Search",   12, "Awarded for completing all 12 operations of Tour of Duty II (with Mantooine Medallion)."),
        new(2, "Tour 3 Ribbon", "Tour of Duty III: The Gathering Storm", 14, "Awarded for completing all 14 operations of Tour of Duty III (Battle of Yavin / Death Star trench run)."),
        new(3, "Tour 4 Ribbon", "Tour of Duty IV: Imperial Pursuit",   20, "Awarded for completing all 20 operations of Tour of Duty IV (Imperial Pursuit expansion)."),
        new(4, "Tour 5 Ribbon", "Tour of Duty V: B-Wing",              20, "Awarded for completing all 20 operations of Tour of Duty V (B-Wing expansion)."),
    };

    public static string GetRankName(byte rank) =>
        rank < Ranks.Count ? Ranks[rank].Name : $"Rank {rank}";

    public static string GetKalidorName(byte level) =>
        level < KalidorTiers.Count ? KalidorTiers[level].Name : $"Level {level}";
}
