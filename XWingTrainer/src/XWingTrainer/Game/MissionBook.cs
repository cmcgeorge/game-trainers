namespace XWingTrainer.Game;

/// <summary>Metadata for one of the 24 Historical Combat Simulator missions (6 per flyable craft).</summary>
public sealed record HistoricalMissionInfo(
    int CraftIndex,
    string CraftName,
    int MissionIndex,
    string Title,
    string Summary);

/// <summary>Metadata for one of the 5 Tours of Duty in <c>Star Wars: X-Wing</c> Collector's CD-ROM.</summary>
public sealed record TourCampaignInfo(
    int TourIndex,
    string Title,
    int OperationCount,
    string KeyBattles,
    string AwardMedal);

/// <summary>
/// Reference catalogue of the 24 Historical Combat missions (6 per craft across X-Wing, Y-Wing, A-Wing, B-Wing)
/// and the 5 Tours of Duty in <c>Star Wars: X-Wing</c> CD (1994).
/// </summary>
public static class MissionBook
{
    /// <summary>[Confirmed] The 5 Tours of Duty in <c>BWING.EXE</c> (<c>DGROUP:0x10C6</c>: 12, 12, 14, 20, 20 operations).</summary>
    public static readonly IReadOnlyList<TourCampaignInfo> Tours = new TourCampaignInfo[]
    {
        new(0, "Tour I: A New Ally",            12, "Strike at Imperial convoys, Mon Calamari alliance, defense of Briggia, evacuation after Alderaan.", "Alderaanian Starburst"),
        new(1, "Tour II: The Great Search",     12, "Capture of Kessel schematics, Grain Snatch, rescue of Princess Leia's contacts, Death Star plans relay.", "Mantooine Medallion"),
        new(2, "Tour III: The Gathering Storm", 14, "Defense of Yavin 4 base, destruction of Imperial listening posts, and the 3-stage Death Star Trench Run.", "Medal of Yavin"),
        new(3, "Tour IV: Imperial Pursuit",     20, "Evacuation of Yavin 4, defense of the fleet against Darth Vader's armada, and pursuit to Hoth.", "Shield of Yavin"),
        new(4, "Tour V: B-Wing",                20, "Project Shantipole with Admiral Ackbar, delivery of the B-Wing heavy assault fighter, and assault on the Cruiser.", "B-Wing Wingman Badge"),
    };

    /// <summary>[Confirmed] The 24 Historical Combat missions (6 per craft) stored in <c>.PLT+0x00A0</c> and <c>+0x0220</c>.</summary>
    public static readonly IReadOnlyList<HistoricalMissionInfo> HistoricalMissions = new HistoricalMissionInfo[]
    {
        // X-Wing (Craft 0)
        new(0, "X-Wing", 0, "X-Wing Mission 1: Dogfight Qualification",     "Clear two waves of Imperial training drones and TIE Fighters."),
        new(0, "X-Wing", 1, "X-Wing Mission 2: Wingman Rescue",             "Rescue Blue Group X-Wings ambushed by Imperial TIE Fighters and Interceptors."),
        new(0, "X-Wing", 2, "X-Wing Mission 3: Intercept and Capture",      "Disable and escort Imperial freighters carrying Rebel prisoners."),
        new(0, "X-Wing", 3, "X-Wing Mission 4: Ambush at Farfeld",          "Defend Rebel transports from TIE Bomber torpedo strikes."),
        new(0, "X-Wing", 4, "X-Wing Mission 5: Raid on Imperial Convoy",    "Destroy Imperial supply freighters guarded by a Corellian Corvette."),
        new(0, "X-Wing", 5, "X-Wing Mission 6: Attack on the Frigate",      "Lead an X-Wing strike against an Imperial Nebulon-B Frigate."),

        // Y-Wing (Craft 1)
        new(1, "Y-Wing", 0, "Y-Wing Mission 1: Ion Cannon Training",        "Disable Imperial shuttles and freighters using SW-4 ion cannons."),
        new(1, "Y-Wing", 1, "Y-Wing Mission 2: Minefield Sweeping",         "Clear an Imperial minefield and defend the boarding shuttle."),
        new(1, "Y-Wing", 2, "Y-Wing Mission 3: Prisoners of War",           "Disable the transport carrying captured Rebel officers."),
        new(1, "Y-Wing", 3, "Y-Wing Mission 4: Surprise Attack",            "Torpedo run against docked Imperial cargo vessels."),
        new(1, "Y-Wing", 4, "Y-Wing Mission 5: Scourge of the Belt",        "Eliminate Imperial patrol craft hiding in an asteroid field."),
        new(1, "Y-Wing", 5, "Y-Wing Mission 6: Strike at the Star Destroyer", "Coordinate a heavy torpedo strike against an Imperial Star Destroyer."),

        // A-Wing (Craft 2)
        new(2, "A-Wing", 0, "A-Wing Mission 1: High-Speed Intercept",       "Intercept TIE Bombers before they reach the Rebel cruiser."),
        new(2, "A-Wing", 1, "A-Wing Mission 2: Reconnaissance Sweep",       "Inspect an Imperial staging area and evade TIE Interceptor patrols."),
        new(2, "A-Wing", 2, "A-Wing Mission 3: Protect the Diplomats",      "Screen a diplomatic Corellian Corvette against Assault Gunboats."),
        new(2, "A-Wing", 3, "A-Wing Mission 4: Deep Strike Escort",         "Escort Y-Wing bombers through an Imperial fighter screen."),
        new(2, "A-Wing", 4, "A-Wing Mission 5: Ambush the Resupply",        "Destroy Imperial tugs and cargo containers resupplying a frigate."),
        new(2, "A-Wing", 5, "A-Wing Mission 6: Battle for the Satellites",  "Defend Rebel communication relays from waves of TIE Interceptors."),

        // B-Wing (Craft 3)
        new(3, "B-Wing", 0, "B-Wing Mission 1: Heavy Weapons Trial",        "Test the B-Wing's triple ion cannons and twin torpedo launchers."),
        new(3, "B-Wing", 1, "B-Wing Mission 2: Convoy Neutralization",      "Disable an entire Imperial weapons convoy for Rebel boarding teams."),
        new(3, "B-Wing", 2, "B-Wing Mission 3: Assault Gunboat Duel",       "Defeat Imperial Cygnus Assault Gunboats in head-to-head combat."),
        new(3, "B-Wing", 3, "B-Wing Mission 4: Corvette Hunter",            "Destroy two Imperial Corellian Corvettes with heavy proton torpedoes."),
        new(3, "B-Wing", 4, "B-Wing Mission 5: Defense of Shantipole",      "Repel the Imperial assault force attacking the B-Wing research facility."),
        new(3, "B-Wing", 5, "B-Wing Mission 6: Capital Ship Takedown",      "Cripple an Imperial Frigate and Escort Carrier group."),
    };
}
