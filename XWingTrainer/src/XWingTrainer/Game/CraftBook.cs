namespace XWingTrainer.Game;

/// <summary>Specification for one of the four flyable Rebel starfighters in <c>Star Wars: X-Wing</c> CD (1994).</summary>
public sealed record FlyableCraftInfo(
    int Index,
    string Name,
    string Designation,
    string Role,
    int TopSpeedMglt,
    int ShieldSbd,
    int HullRu,
    string Lasers,
    string Warheads);

/// <summary>One of the 24 target types tracked in the <c>.PLT</c> Kills/Captures arrays (<c>+0x0636</c> / <c>+0x0666</c>).</summary>
public sealed record TargetTypeInfo(
    int Index,
    string Name,
    string Allegiances,
    string Category);

/// <summary>
/// Reference catalogue of the 4 flyable Rebel starfighters and the 24 target categories
/// tracked by <c>BWING.EXE</c> in <c>.PLT</c> pilot records.
/// </summary>
public static class CraftBook
{
    /// <summary>[Confirmed] The 4 flyable Rebel Alliance starfighters in <c>BWING.EXE</c> order (<c>0..3</c>).</summary>
    public static readonly IReadOnlyList<FlyableCraftInfo> FlyableCrafts = new FlyableCraftInfo[]
    {
        new(0, "X-Wing", "Incom T-65B X-Wing", "Space Superiority Fighter",
            TopSpeedMglt: 100, ShieldSbd: 50, HullRu: 20,
            Lasers: "4 × Taim & Bak KX9 Laser Cannons",
            Warheads: "2 × Krupx MG7 Proton Torpedo Launchers (6 torpedoes)"),
        new(1, "Y-Wing", "Koensayr BTL-A4 Y-Wing", "Assault Starfighter / Bomber",
            TopSpeedMglt: 80, ShieldSbd: 75, HullRu: 40,
            Lasers: "2 × Taim & Bak IX4 Laser Cannons + 2 × ArMek SW-4 Ion Cannons",
            Warheads: "2 × Arakyd Flex Tube Proton Torpedo Launchers (8 torpedoes)"),
        new(2, "A-Wing", "Kuat RZ-1 A-Wing", "High-Speed Interceptor",
            TopSpeedMglt: 120, ShieldSbd: 50, HullRu: 15,
            Lasers: "2 × Borstel RG-9 Laser Cannons",
            Warheads: "2 × Dymek HM-6 Concussion Missile Launchers (12 missiles)"),
        new(3, "B-Wing", "Slayn & Korpil B-Wing", "Heavy Assault Starfighter",
            TopSpeedMglt: 91, ShieldSbd: 100, HullRu: 60,
            Lasers: "3 × Gyrhil R-9X Laser Cannons + 3 × ArMek SW-7a Ion Cannons",
            Warheads: "2 × Krupx MG9 Proton Torpedo Launchers (12 torpedoes)"),
    };

    /// <summary>[Confirmed] The 24 target classes tracked in <c>.PLT</c> kill/capture tables (<c>+0x0636</c> and <c>+0x0666</c>).</summary>
    public static readonly IReadOnlyList<TargetTypeInfo> TargetTypes = new TargetTypeInfo[]
    {
        new(0,  "X-Wing",                  "Rebel Alliance",     "Starfighter"),
        new(1,  "Y-Wing",                  "Rebel Alliance",     "Starfighter"),
        new(2,  "A-Wing",                  "Rebel Alliance",     "Starfighter"),
        new(3,  "TIE Fighter",             "Galactic Empire",    "Starfighter"),
        new(4,  "TIE Interceptor",         "Galactic Empire",    "Starfighter"),
        new(5,  "TIE Bomber",              "Galactic Empire",    "Starfighter"),
        new(6,  "Assault Gunboat",         "Galactic Empire",    "Starfighter"),
        new(7,  "Stormtrooper Transport",  "Galactic Empire",    "Transport / Shuttle"),
        new(8,  "Lambda-Class Shuttle",    "Galactic Empire",    "Transport / Shuttle"),
        new(9,  "Escort Shuttle",          "Galactic Empire",    "Transport / Shuttle"),
        new(10, "Imperial Tug",            "Galactic Empire",    "Utility Craft"),
        new(11, "Combat Utility Vehicle",  "Neutral / Imperial", "Utility Craft"),
        new(12, "Cargo Container",         "Neutral / Imperial", "Cargo"),
        new(13, "Bulk Freighter",          "Neutral / Imperial", "Freighter"),
        new(14, "Corellian Corvette",      "Rebel / Imperial",   "Capital Ship"),
        new(15, "Nebulon-B Frigate",       "Rebel / Imperial",   "Capital Ship"),
        new(16, "Calamari Cruiser",        "Rebel Alliance",     "Capital Ship"),
        new(17, "Imperial Star Destroyer", "Galactic Empire",    "Capital Ship"),
        new(18, "Escort Carrier",          "Galactic Empire",    "Capital Ship"),
        new(19, "Calamari Light Cruiser",  "Rebel Alliance",     "Capital Ship"),
        new(20, "B-Wing",                  "Rebel Alliance",     "Starfighter"),
        new(21, "TIE Advanced",            "Galactic Empire",    "Starfighter"),
        new(22, "Space Mine",              "Galactic Empire",    "Ordnance"),
        new(23, "Communication Satellite", "Neutral / Imperial", "Emplacement"),
    };
}
