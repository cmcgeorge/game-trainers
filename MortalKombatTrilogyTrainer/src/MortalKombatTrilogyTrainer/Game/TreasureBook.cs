namespace MortalKombatTrilogyTrainer.Game;

/// <summary>An entry in Shao Kahn's Lost Treasures post-completion reward grid (<c>0x005747FE..0x00574C04</c>).</summary>
public sealed record TreasureInfo(int SlotNumber, string SymbolName, string BannerText, string Description);

/// <summary>A 6-digit Versus Screen Kombat Kode entry.</summary>
public sealed record KombatKodeInfo(string Code, string Effect, string Category);

/// <summary>
/// Shao Kahn's Lost Treasures (<c>DGROUP:0x447FE..0x44C04</c>) and 6-digit Versus Screen Kombat Kodes
/// for <c>Mortal Kombat Trilogy</c>. [Confirmed]
/// </summary>
public static class TreasureBook
{
    /// <summary>The 12 boxes of Shao Kahn's Lost Treasures unlocked after defeating Shao Kahn or winning an 8-player Tournament.</summary>
    public static readonly IReadOnlyList<TreasureInfo> Treasures = new TreasureInfo[]
    {
        new( 1, "Dragon",             "TOURNAMENT OUTCOME",           "Displays your fighter's canonical character ending biography."),
        new( 2, "MK",                 "BATTLE WITH ERMAC",            "Triggers a bonus 1-on-1 secret battle against Ermac."),
        new( 3, "Yin-Yang",           "BATTLE WITH NOOB SAIBOT",      "Triggers a bonus 1-on-1 secret battle against Noob Saibot."),
        new( 4, "3",                  "RANDOM PRIZE",                 "Selects a random reward box from Shao Kahn's Lost Treasures."),
        new( 5, "Question Mark",      "FATALITY DEMONSTRATION ONE",   "Plays an automated theatre demonstration of Fatalities, Babalities, and Friendships."),
        new( 6, "Lightning",          "FATALITY DEMONSTRATION TWO",   "Plays a second automated theatre demonstration of character finishers."),
        new( 7, "Goro",               "FATALITY DEMONSTRATION THREE", "Plays a third extended finisher and Animality demonstration."),
        new( 8, "Raiden",             "SUPER ENDURANCE KOMBAT",       "Pits you against an endurance gauntlet of Classic Sub-Zero, Human Smoke, and secret ninjas."),
        new( 9, "Shao Kahn",          "BATTLE WITH CHAMELEON",        "Triggers a secret battle against Chameleon (cycles through all 7 male ninjas)."),
        new(10, "Skull",              "MK II CLASSIC ENDURANCE",      "Triggers a multi-fighter endurance match against Mortal Kombat II veterans."),
        new(11, "MK1 Dragon",         "OLD SCHOOL KOMBAT",            "Triggers an endurance match against the original Mortal Kombat I roster."),
        new(12, "Trophy",             "SUPREME DEMONSTRATION",        "Plays the complete Supreme Mortal Kombat finisher theatre demonstration (every Fatality, Animality, Brutality, Friendship, and Babality)."),
    };

    /// <summary>Confirmed 6-digit Versus Screen Kombat Kodes (3 digits per player: LP, BL, LK; 1 count = 1 tap).</summary>
    public static readonly IReadOnlyList<KombatKodeInfo> KombatKodes = new KombatKodeInfo[]
    {
        // Gameplay Modifiers
        new("020-020", "Blocking Disabled",                                  "Gameplay"),
        new("100-100", "Throwing Disabled",                                  "Gameplay"),
        new("044-440", "Unlimted Run / No Stamina Drain",                    "Gameplay"),
        new("300-300", "Silent Kombat (No Background Music)",                "Gameplay"),
        new("987-123", "No Powerbars (Invisible Health & Turbo Meters)",     "Gameplay"),
        new("688-422", "Dark Fighting (Lights Out Kombat)",                  "Gameplay"),
        new("460-460", "Randper Kombat (Fighters Morph Randomly)",           "Gameplay"),
        new("985-125", "Psycho Kombat (Dark + Randper + No Blocking/Bars)",  "Gameplay"),
        new("788-322", "Fast Uppercut Recovery",                             "Gameplay"),
        new("033-000", "Player 1 Half Health (50% Life Bar)",                "Handicap"),
        new("000-033", "Player 2 Half Health (50% Life Bar)",                "Handicap"),
        new("707-000", "Player 1 Quarter Health (25% Life Bar)",             "Handicap"),
        new("000-707", "Player 2 Quarter Health (25% Life Bar)",             "Handicap"),
        new("642-468", "Galaga / Pong Mini-Game",                            "Secret"),
        new("123-926", "\"There Is No Knowledge That Is Not Power\" Message","Message"),
        new("999-995", "Revision / Version Information Message",             "Message"),

        // Stage Selection Kodes (winner or next match fights on stage)
        new("880-088", "Fight on The Subway (#0)",                           "Stage Select"),
        new("079-035", "Fight on The Street (#1)",                           "Stage Select"),
        new("343-343", "Fight on The Rooftop (#3)",                          "Stage Select"),
        new("050-050", "Fight on The Balcony / Bell Tower (#4)",             "Stage Select"),
        new("077-022", "Fight on The Bridge (#5)",                           "Stage Select"),
        new("123-901", "Fight on The Soul Chamber (#6)",                     "Stage Select"),
        new("600-040", "Fight on The Temple / Church (#8)",                  "Stage Select"),
        new("666-333", "Fight on The Graveyard (#9)",                        "Stage Select"),
        new("820-028", "Fight on The Pit III (#10)",                         "Stage Select"),
        new("002-003", "Fight on Waterfront (#11)",                          "Stage Select"),
        new("933-933", "Fight on Scislac Busorez / Lost Bridge (#12)",       "Stage Select"),
        new("004-700", "Fight on Kahn's Kave (#13)",                         "Stage Select"),
        new("330-033", "Fight on Jade's Desert (#14)",                       "Stage Select"),
        new("666-444", "Fight on Scorpion's Lair / Noob's Dorfen (#16)",     "Stage Select"),
        new("122-221", "Fight on The Dead Pool (#18)",                       "Stage Select"),
        new("888-888", "Fight on Kombat Tomb (#19)",                         "Stage Select"),
        new("222-222", "Fight on The Wasteland (#20)",                       "Stage Select"),
        new("101-010", "Fight on The Tower / Kahn's Tower (#21)",            "Stage Select"),
        new("202-020", "Fight on The Living Forest (#22)",                   "Stage Select"),
        new("911-911", "Fight on The Armory (#23)",                          "Stage Select"),
        new("550-550", "Fight on The Portal (#25)",                          "Stage Select"),
        new("321-321", "Fight on Kahn's Arena (#26)",                        "Stage Select"),
        new("777-777", "Fight on Goro's Lair (#27)",                         "Stage Select"),
        new("111-111", "Fight on The Courtyard (#28)",                       "Stage Select"),
        new("606-606", "Fight on Star Bridge (#29)",                         "Stage Select"),
    };
}
