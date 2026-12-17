namespace YuGiOhEarlyDaysCollectionTrainer.Game;

/// <summary>Which emulator core a title runs on.</summary>
public enum Platform
{
    /// <summary>Game Boy / Game Boy Color, emulated by SameBoy.</summary>
    GameBoy,

    /// <summary>Game Boy Advance, emulated by mGBA.</summary>
    GameBoyAdvance,
}

/// <summary>One of the fourteen games in the collection, independent of region and language.</summary>
public sealed record GameFamily(string Key, string Title, string OriginalTitle, int Year, Platform Platform);

/// <summary>
/// A ROM id as the collection names it (<c>gba_ygo_dm5_us</c>), decoded into the game it belongs to, its
/// region/language suffix and whether it is the netplay build.
/// </summary>
public sealed record RomInfo(string Id, GameFamily Family, string Region, string? Deck, bool Online)
{
    public Platform Platform => Family.Platform;

    /// <summary>Human-readable region or language for the suffix.</summary>
    public string RegionName => Region switch
    {
        "jp" => "Japanese",
        "en" => "English",
        "fr" => "French",
        "it" => "Italian",
        "de" => "German",
        "es" => "Spanish",
        "us" => "North America",
        "eu" => "Europe",
        _ => Region,
    };

    public string Display
    {
        get
        {
            string deck = Deck is null ? "" : $" — {Deck} Deck";
            string online = Online ? " (online build)" : "";
            return $"{Family.Title}{deck} [{RegionName}]{online}";
        }
    }
}

/// <summary>
/// The ROM ids the collection can load. The list is the engine's own: <c>yugioh_early_days_collection.exe</c>
/// carries a table of 77 ids at RVA <c>0x249E60</c>, each paired with its enhancement hooks, and
/// <c>FormatCheck</c> compares this catalogue against that table when the game is installed.
/// </summary>
public static class RomCatalog
{
    public static readonly GameFamily DuelMonsters = new("dm1", "Duel Monsters", "Yu-Gi-Oh! Duel Monsters", 1998, Platform.GameBoy);
    public static readonly GameFamily DuelMonsters2 = new("dm2", "Duel Monsters II: Dark duel Stories", "Yu-Gi-Oh! Duel Monsters II: Dark duel Stories", 1999, Platform.GameBoy);
    public static readonly GameFamily MonsterCapsule = new("mcgb", "Monster Capsule GB", "Yu-Gi-Oh! Monster Capsule GB", 2000, Platform.GameBoy);
    public static readonly GameFamily DarkDuelStories = new("dm3", "Dark Duel Stories", "Yu-Gi-Oh! Duel Monsters III: Tri-Holy God Advent", 2000, Platform.GameBoy);
    public static readonly GameFamily DuelMonsters4 = new("dm4", "Duel Monsters 4: Battle of Great Duelists", "Yu-Gi-Oh! Duel Monsters 4: Battle of Great Duelist", 2000, Platform.GameBoy);
    public static readonly GameFamily DungeonDiceMonsters = new("ddm", "Dungeon Dice Monsters", "Yu-Gi-Oh! Dungeon Dice Monsters", 2001, Platform.GameBoyAdvance);
    public static readonly GameFamily EternalDuelistSoul = new("dm5", "The Eternal Duelist Soul", "Yu-Gi-Oh! Duel Monsters 5: Expert 1", 2001, Platform.GameBoyAdvance);
    public static readonly GameFamily DuelMonsters6 = new("dm6", "Duel Monsters 6: Expert 2", "Yu-Gi-Oh! Duel Monsters 6: Expert 2", 2001, Platform.GameBoyAdvance);
    public static readonly GameFamily SacredCards = new("dm7", "The Sacred Cards", "Yu-Gi-Oh! Duel Monsters 7: The Duelcity Legend", 2002, Platform.GameBoyAdvance);
    public static readonly GameFamily ReshefOfDestruction = new("dm8", "Reshef of Destruction", "Yu-Gi-Oh! Duel Monsters 8: Reshef of Destruction", 2003, Platform.GameBoyAdvance);
    public static readonly GameFamily WorldwideEdition = new("dmi_we", "Worldwide Edition: Stairway to the Destined Duel", "Yu-Gi-Oh! Duel Monsters International: Worldwide Edition", 2003, Platform.GameBoyAdvance);
    public static readonly GameFamily Wct2004 = new("wct_2004", "World Championship Tournament 2004", "Yu-Gi-Oh! Duel Monsters Expert 3", 2004, Platform.GameBoyAdvance);
    public static readonly GameFamily DestinyBoardTraveler = new("dbt", "Destiny Board Traveler", "Yu-Gi-Oh! Sugoroku no Sugoroku", 2004, Platform.GameBoyAdvance);
    public static readonly GameFamily SevenTrials = new("dmi2", "7 Trials to Glory: World Championship Tournament 2005", "Yu-Gi-Oh! Duel Monsters International 2", 2004, Platform.GameBoyAdvance);

    /// <summary>The fourteen games in the order the collection's selector shows them.</summary>
    public static readonly IReadOnlyList<GameFamily> Families =
    [
        DuelMonsters, DuelMonsters2, MonsterCapsule, DarkDuelStories, DuelMonsters4, DungeonDiceMonsters,
        EternalDuelistSoul, DuelMonsters6, SacredCards, ReshefOfDestruction, WorldwideEdition, Wct2004,
        DestinyBoardTraveler, SevenTrials,
    ];

    private static readonly string[] GbLanguages = ["jp", "en", "fr", "it", "de", "es"];

    /// <summary>All 77 ROM ids in the executable's table.</summary>
    public static readonly IReadOnlyList<string> KnownIds = BuildKnownIds();

    private static readonly Dictionary<string, GameFamily> FamilyByToken = new(StringComparer.Ordinal)
    {
        ["dm"] = DuelMonsters,
        ["dm2"] = DuelMonsters2,
        ["mcgb"] = MonsterCapsule,
        ["dm3"] = DarkDuelStories,
        ["dm4"] = DuelMonsters4,
        ["ddm"] = DungeonDiceMonsters,
        ["dm5"] = EternalDuelistSoul,
        ["dm6"] = DuelMonsters6,
        ["dm7"] = SacredCards,
        ["dm8"] = ReshefOfDestruction,
        ["dmi_we"] = WorldwideEdition,
        ["wct_2004"] = Wct2004,
        ["dbt"] = DestinyBoardTraveler,
        ["dmi2"] = SevenTrials,
    };

    private static readonly HashSet<string> Regions = new(StringComparer.Ordinal)
    {
        "jp", "en", "fr", "it", "de", "es", "us", "eu",
    };

    private static List<string> BuildKnownIds()
    {
        var ids = new List<string>(77);
        foreach (var l in GbLanguages) ids.Add($"gb_ygo_dm_{l}");
        ids.Add("gb_ygo_dm2_jp");
        foreach (var l in GbLanguages) ids.Add($"gbc_ygo_dm2_{l}");
        ids.Add("gb_ygo_mcgb_jp");
        foreach (var l in GbLanguages) ids.Add($"gbc_ygo_mcgb_{l}");
        foreach (var l in GbLanguages) ids.Add($"gbc_ygo_dm3_{l}");
        foreach (var deck in new[] { "joey", "kaiba", "yuugi", "online" })
            foreach (var l in GbLanguages) ids.Add($"gbc_ygo_dm4_{deck}_{l}");
        ids.AddRange(["gba_ygo_ddm_eu", "gba_ygo_ddm_jp", "gba_ygo_ddm_us", "gba_ygo_ddm_online_eu", "gba_ygo_ddm_online_jp"]);
        ids.AddRange(["gba_ygo_dm5_jp", "gba_ygo_dm5_us", "gba_ygo_dm6_jp"]);
        ids.AddRange(["gba_ygo_dm7_eu", "gba_ygo_dm7_jp", "gba_ygo_dm7_us"]);
        ids.AddRange(["gba_ygo_dm8_eu", "gba_ygo_dm8_jp", "gba_ygo_dm8_us"]);
        ids.AddRange(["gba_ygo_dmi_we_eu", "gba_ygo_dmi_we_jp", "gba_ygo_dmi_we_us"]);
        ids.AddRange(["gba_ygo_wct_2004_eu", "gba_ygo_wct_2004_jp", "gba_ygo_wct_2004_us",
                      "gba_ygo_wct_2004_online_us", "gba_ygo_wct_2004_online_jp"]);
        ids.AddRange(["gba_ygo_dbt_jp", "gba_ygo_dbt_us"]);
        ids.AddRange(["gba_ygo_dmi2_eu", "gba_ygo_dmi2_jp", "gba_ygo_dmi2_us"]);
        return ids;
    }

    /// <summary>
    /// Decodes a ROM id by its own grammar — <c>{gb|gbc|gba}_ygo_{game}[_{deck}][_online]_{region}</c> — so an
    /// id from a later build still resolves as long as it names a game this catalogue knows.
    /// </summary>
    public static bool TryParse(string? id, out RomInfo info)
    {
        info = null!;
        if (string.IsNullOrEmpty(id)) return false;

        var parts = id.Split('_');
        if (parts.Length < 4 || parts[1] != "ygo") return false;

        Platform platform;
        switch (parts[0])
        {
            case "gb":
            case "gbc":
                platform = Platform.GameBoy;
                break;
            case "gba":
                platform = Platform.GameBoyAdvance;
                break;
            default:
                return false;
        }

        string region = parts[^1];
        if (!Regions.Contains(region)) return false;

        var middle = parts[2..^1].ToList();
        bool online = middle.Remove("online");

        string? deck = null;
        if (middle.Count == 2 && middle[0] == "dm4")
        {
            deck = middle[1] switch
            {
                "joey" => "Joey",
                "kaiba" => "Kaiba",
                "yuugi" => "Yugi",
                _ => null,
            };
            if (deck is null) return false;
            middle.RemoveAt(1);
        }

        if (!FamilyByToken.TryGetValue(string.Join('_', middle), out var family)) return false;
        if (family.Platform != platform) return false;

        info = new RomInfo(id, family, region, deck, online);
        return true;
    }
}
