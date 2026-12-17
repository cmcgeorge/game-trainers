namespace MortalKombatTrilogyTrainer.Game;

/// <summary>A Kombat Zone / arena stage entry in <c>MKTRILW.EXE</c>'s 30-stage pointer table at <c>0x0057EEA8</c>.</summary>
public sealed record StageInfo(
    short Id,
    string InternalName,
    string DisplayName,
    string OriginGame,
    bool HasStageFatality,
    bool HasUppercutTransition,
    string Notes)
{
    public string ComboLabel => $"#{Id:D2} — {DisplayName} ({OriginGame})";
}

/// <summary>
/// Complete 30-stage Kombat Zone catalogue (<c>ID 0..29</c>) extracted from <c>MKTRILW.EXE</c>
/// pointer table at <c>0x0057EEA8..0x0057EF1F</c> (<c>DGROUP:0x4EEA8..0x4EF1F</c>) and string block
/// at <c>0x0057EF24..0x0057F209</c> (<c>DGROUP:0x4EF24..0x4F209</c>). [Confirmed]
/// </summary>
public static class StageBook
{
    public static readonly IReadOnlyList<StageInfo> All = new StageInfo[]
    {
        new( 0, "KOMBAT ZONE: THE SUBWAY",       "The Subway",                "MK3",  true,  true,  "Stage Fatality knocks opponent onto third rail & oncoming train; uppercut knocks through ceiling into The Street (#1)."),
        new( 1, "KOMBAT ZONE: THE STREET",       "The Street",                "MK3",  false, false, "Urban street under Outworld merger portal; uppercut destination from The Subway (#0)."),
        new( 2, "KOMBAT ZONE: JADE'S DESERT",    "Jade's Desert",             "UMK3", false, false, "Windy sand dunes with Cyrax stuck waist-deep in quicksand in the background."),
        new( 3, "KOMBAT ZONE: THE ROOF",         "The Rooftop",               "MK3",  false, false, "Gargoyle-flanked skyscraper rooftop overlooking Shao Kahn's Fortress; uppercut destination from The Bank (#15)."),
        new( 4, "KOMBAT ZONE: THE BALCONY",      "Shao Kahn's Balcony",       "MK3",  false, false, "Motaro's sub-boss arena overlooking the green Soul Chamber below."),
        new( 5, "KOMBAT ZONE: THE BRIDGE",       "The Bridge",                "MK3",  false, false, "Windswept city overpass strewn with paper flying past burning buildings."),
        new( 6, "KOMBAT ZONE: THE SOUL CHAMBER", "The Soul Chamber",          "MK3",  false, true,  "Swirling green soulnado inside giant spiked skull; uppercut knocks opponent up to The Balcony (#4)."),
        new( 7, "KOMBAT ZONE: THE BELLTOWER",    "The Bell Tower",            "MK3",  true,  false, "Bell Tower wooden floor; Stage Fatality knocks opponent down through multiple wooden floors onto iron spikes."),
        new( 8, "KOMBAT ZONE: THE TEMPLE",       "The Temple / Church",       "MK3",  false, false, "Stained-glass cathedral altar with Shadow Priests and candelabras."),
        new( 9, "KOMBAT ZONE: THE GRAVEYARD",    "The Graveyard",             "MK3",  false, false, "Haunted cemetery with Holland / Vogel / Beran / Ed Boon / John Tobias tombstones."),
        new(10, "KOMBAT ZONE: THE PIT III",      "The Pit III",               "MK3",  true,  false, "Shao Kahn's throne room stone bridge; Stage Fatality knocks opponent into spinning saw blades."),
        new(11, "KOMBAT ZONE: THE WATERFRONT",   "The Waterfront",            "UMK3", false, false, "Sunset river pier overlooking the city skyline; uppercuts can knock opponent into Scorpion's Lair."),
        new(12, "KOMBAT ZONE: SCORPION'S LAIR",  "Scorpion's Lair",           "UMK3", true,  false, "Hellfire lava cavern; Stage Fatality knocks opponent into the boiling lava river."),
        new(13, "KOMBAT ZONE: THE CAVE",         "Kahn's Kave",               "UMK3", false, true,  "Subterranean cavern containing Shao Kahn's Lost Treasures monoliths."),
        new(14, "KOMBAT ZONE: JADE'S DESERT",    "Jade's Desert (Variant)",   "UMK3", false, false, "Secondary stage slot pointing to Jade's Desert."),
        new(15, "KOMBAT ZONE: THE BANK",         "The Bank",                  "MK3",  false, true,  "Marble lobby with Shao Kahn emblem; uppercut knocks opponent through ceiling onto The Rooftop (#3)."),
        new(16, "KOMBAT ZONE: LOST",             "Scislac Busorez (Lost Portal)", "UMK3", false, false, "Blue-lit Outworld portal bridge (anagram of 'Classic Sub-Zero')."),
        new(17, "KOMBAT ZONE: THE ARMORY",       "The Armory",                "MK2",  false, false, "Outworld weapon forge with molten vats and suspended MK dragon hooks."),
        new(18, "KOMBAT ZONE: KAHN'S ARENA",     "Kahn's Arena",              "MK2",  false, false, "Coliseum throne room with chained Sonya and Kano in the background."),
        new(19, "KOMBAT ZONE: WASTELAND",        "The Wasteland",             "MK2",  false, false, "Purple-sky Outworld shoreline strewn with impaled warriors."),
        new(20, "KOMBAT ZONE: LIVING FOREST",    "The Living Forest",         "MK2",  false, false, "Haunted Outworld woods with roaring human-faced trees."),
        new(21, "KOMBAT ZONE: THE PORTAL",       "The Portal (MK2)",          "MK2",  false, false, "Swirling purple dimensional vortex guarded by Shadow Priests."),
        new(22, "KOMBAT ZONE: KOMBAT TOMB",      "Kombat Tomb",               "MK2",  true,  false, "Blood-red Outworld chamber with ceiling spikes; Stage Fatality uppercuts opponent onto ceiling spikes (hold Down on both controllers to slide down)."),
        new(23, "KOMBAT ZONE: THE TOWER",        "The Tower (Evil Monastery)","MK2",  false, false, "Floating Outworld spire with hovering Shadow Priest."),
        new(24, "KOMBAT ZONE: THE DEAD POOL",    "The Dead Pool",             "MK2",  true,  false, "Acid dungeon with hanging chains; Stage Fatality or Hold LP+LK+D+HP uppercut knocks opponent into green acid."),
        new(25, "KOMBAT ZONE: THE PIT II",       "The Pit II",                "MK2",  true,  false, "Long stone bridge spanning Outworld chasm; Stage Fatality sends victim tumbling onto concrete below."),
        new(26, "KOMBAT ZONE: KUNG FU PART I",   "The Courtyard (MK1)",       "MK1",  false, false, "Shang Tsung's Island tournament courtyard with cheering Shaolin monks (internally labelled 'KUNG FU PART I')."),
        new(27, "KOMBAT ZONE: GORO'S LAIR",      "Goro's Lair",               "MK1",  false, false, "Subterranean dungeon with glowing yellow eyes and hanging skeletons."),
        new(28, "KOMBAT ZONE: THE PIT",          "The Pit (MK1)",             "MK1",  true,  false, "Original stone bridge over bed of spikes; any standard uppercut on 'Finish Him/Her' knocks opponent onto spikes."),
        new(29, "KOMBAT ZONE: PIT BOTTOM",       "The Pit Bottom",            "MK1",  false, false, "Spiked floor at the bottom of The Pit where secret fights take place."),
    };

    /// <summary>Looks up a Kombat Zone by ID (<c>0..29</c>), or returns <see langword="null"/> if out of range.</summary>
    public static StageInfo? FindById(int id) =>
        id >= 0 && id < All.Count ? All[id] : null;
}
