namespace YuGiOhEarlyDaysCollectionTrainer.Game;

/// <summary>
/// The reverse-engineered memory layout of every game in the collection.
///
/// <para><b>Where these numbers come from.</b> The collection ships its own cheats ("enhancements" — unlock
/// all cards, max deck capacity, max money …) implemented as native hooks: a table at RVA <c>0x249E60</c>
/// pairs every ROM id with guest program-counter addresses and x64 handlers, and each handler pokes guest
/// RAM through the emulator's bus callbacks. Running those handlers under a CPU emulator against a mock
/// game object logs exactly which guest addresses the shipped program writes, with what width and value —
/// so the layouts below are the game publisher's own, not inferred from behaviour. Handlers shared by every
/// regional ROM of a game (the Game Boy titles, DDM, Worldwide Edition, WCT 2004, 7 Trials) give one
/// profile for all regions; where the table names a different handler per region the profiles differ.</para>
///
/// <para>Each entry carries an <see cref="Evidence"/> marker saying how far beyond that it was taken.</para>
/// </summary>
public static class ProfileBook
{
    /// <summary>The most copies of a card the collection's own "unlock all cards" menu offers.</summary>
    public const int BuiltInMaxCopies = 9;

    private const string Any = GameProfile.AnyRegion;

    private static GuestAddress A(uint address) => new(address);

    private static ValueField DeckCapacity(uint address, uint max, Evidence evidence, string note) =>
        new("deck_capacity", "Deck capacity", "Duelist", A(address), 2, 0, max, max, evidence, note);

    private static ValueField DuelistLevel(uint address, uint max, Evidence evidence, string note) =>
        new("duelist_level", "Duelist level", "Duelist", A(address), 2, 0, max, max, evidence, note);

    private const string GbLifeNote =
        " Three bytes of packed BCD, least significant first — read live on Duel Monsters II, where both cells became 00 80 00 (8000) as a duel began. Outside a duel the bytes are stale and the trainer shows a dash.";

    /// <summary>The Game Boy titles' life points: two 3-byte BCD cells three bytes apart.</summary>
    private static ValueField[] BcdLifePoints(uint player, uint opponent, string source, int bank = GuestAddress.CurrentBank,
        Evidence evidence = Evidence.Reported) =>
    [
        new("lp_player", "Your life points", "Duel", new GuestAddress(player, bank), 3, 0, 99_999, 8000, evidence, source + GbLifeNote) { Bcd = true },
        new("lp_opponent", "Opponent's life points", "Duel", new GuestAddress(opponent, bank), 3, 0, 99_999, 8000, evidence, source + GbLifeNote) { Bcd = true },
    ];

    private static ValueField[] LifePoints(uint player, uint opponent, uint suggested, string source, int bank = GuestAddress.CurrentBank) =>
    [
        new("lp_player", "Your life points", "Duel", new GuestAddress(player, bank), 2, 0, 65535, suggested, Evidence.Reported, source),
        new("lp_opponent", "Opponent's life points", "Duel", new GuestAddress(opponent, bank), 2, 0, 65535, suggested, Evidence.Reported, source),
    ];

    private static ValueField Money(uint address, string source) =>
        new("money", "Money (domino)", "Currency", A(address), 4, 0, 99_999_999, 99_999_999, Evidence.Reported, source);

    public static readonly IReadOnlyList<GameProfile> All =
    [
        // ---------------------------------------------------------------- Game Boy / Game Boy Color
        new(RomCatalog.DuelMonsters, [Any],
            CardStoreLayout.Bytes(A(0xCAE4), 365, 1, true, BuiltInMaxCopies, Evidence.SaveTable,
                "One byte per card at $CAE4 + (number − 1): ids are zero-based inside the game, as confirmed live on Duel Monsters II. The ROM's save table (bank 4:$46DD) lists $CAE4 for 0x16D bytes; 0xFF means never owned. The deck is 40 words at $CC5B.")
                with { EmptyMarker = 0xFF, Deck = new DeckList(A(0xCC5B), 40) },
            [],
            BcdLifePoints(0xCAB0, 0xCAB3, "Data Crystal RAM map ($CAB0 player, $CAB3 CPU)."),
            [], null,
            "No currency and no deck capacity: the only persistent numbers are the trunk and the deck."),

        new(RomCatalog.DuelMonsters2, [Any],
            CardStoreLayout.Bytes(new GuestAddress(0xD5A0, 1), 720, 1, true, BuiltInMaxCopies, Evidence.Live,
                "One byte per card at $D5A0 + (number − 1) — 720 bytes, saved as four runs by the table at 4:$4CE2; 0xFF means never owned. The deck is 40 zero-based ids at $D8C5. Live: in a new game the 31 distinct cards of the starter deck were the only bytes not 0xFF, and three copies written at offset 719 appeared in the game's trunk as card 720.")
                with { EmptyMarker = 0xFF, Deck = new DeckList(new GuestAddress(0xD8C5, 1), 40) },
            [],
            [
                DeckCapacity(0xFFD9, 9999, Evidence.Live, "16-bit word in HRAM; the last entry of the ROM's save table ($FFD9, 2 bytes). Live: a new game held 400, and 1234 written here appeared in the trunk header as 352/1234. The built-in enhancement writes 9999."),
                .. BcdLifePoints(0xD885, 0xD888, "Published in the Data Crystal RAM map and confirmed live: 100 written to $D888 appeared on the opponent's panel while the player's stayed 8000.", bank: 1, evidence: Evidence.Live),
            ],
            [], null,
            "The Dark Stage opponents are gated by a hook on the game's code rather than by a value in RAM, so the trainer leaves them to the collection's own menu."),

        new(RomCatalog.MonsterCapsule, [Any],
            null, [],
            [
                new("star_chips", "Star Chips", "Inventory", A(0xC2ED), 1, 0, 99, 99, Evidence.Handler,
                    "One byte. The built-in \"infinite Star Chips\" option holds it at 99; the Data Crystal RAM map names the same address."),
                .. Enumerable.Range(0, 6).Select(i => new ValueField($"evolve_capsule_{i + 1}", $"P Capsule, slot {i + 1}",
                    "Inventory", A((uint)(0xC2EF + i)), 1, 0, 99, 99, Evidence.Handler,
                    "One of six consecutive bytes at $C2EF the built-in \"infinite P Capsules\" option (internally \"evolve capsule\") holds at 99.")),
            ],
            [], null,
            "A board game rather than a card game: there is no trunk. Which kind of P Capsule each of the six slots holds was not identified."),

        new(RomCatalog.DarkDuelStories, [Any],
            CardStoreLayout.Bytes(new GuestAddress(0xD000, 2), 800, 1, true, BuiltInMaxCopies, Evidence.Handler,
                "One byte per card at $CFFF + id for ids 1–800 in CGB WRAM bank 2 — the handler selects the bank through SVBK ($FF70) and restores it. The deck is 40 words at $C60A.")
                with { EmptyMarker = 0xFF, Deck = new DeckList(A(0xC60A), 40) },
            [],
            [
                DeckCapacity(0xFFD9, 9999, Evidence.Handler, "16-bit word in HRAM, as in Duel Monsters II. The built-in enhancement writes 9999."),
                .. BcdLifePoints(0xC5C7, 0xC5CA, "GameShark codes and the Data Crystal RAM map for the US build ($C5C7 player, $C5CA CPU); the published code writes 0x99 to each of the low two bytes, i.e. 9999."),
            ],
            [], null,
            "Construction parts and the Dark Stage are event flags the collection drives from its own hooks."),

        new(RomCatalog.DuelMonsters4, [Any],
            CardStoreLayout.Bytes(new GuestAddress(0xD001, 2), 900, 1, true, BuiltInMaxCopies, Evidence.Handler,
                "One byte per card at $D000 + id for ids 1–900 in CGB WRAM bank 2 (the handler leaves id 0 at $D000 alone). The deck is 40 words at $C5F9. All three deck versions share the layout.")
                with { EmptyMarker = 0xFF, Deck = new DeckList(A(0xC5F9), 40) },
            [],
            [
                DeckCapacity(0xFFD7, 9999, Evidence.Handler, "16-bit word in HRAM, two bytes lower than in the earlier games. The built-in enhancement writes 9999."),
                .. BcdLifePoints(0xC5B8, 0xC5BB, "Data Crystal RAM map for the Kaiba Deck version ($C5B8 player, $C5BB CPU); the other two decks are assumed to match."),
            ],
            [], null,
            "\"Unlock card usage\" is a code hook (it skips the version check), not a value, so it stays in the collection's own menu. The online build is never written to."),

        // ---------------------------------------------------------------- Game Boy Advance
        new(RomCatalog.DungeonDiceMonsters, [Any],
            CardStoreLayout.Bytes(A(0x0203E565), 202, 1, false, 99, Evidence.Handler,
                "One byte per die at 0x0203E565; the 15 bytes before it (0x0203E555) are the current dice pool. The built-in menu offers up to 99 of each.", "die"),
            [],
            [
                new("money", "Money", "Currency", A(0x0203E304), 2, 0, 65535, 65535, Evidence.Handler, "16-bit word. The built-in \"max money\" option writes 65535."),
                .. new[] { "Movement", "Attack", "Defense", "Magic", "Trap" }.Select((crest, i) => new ValueField(
                    $"crest_{crest.ToLowerInvariant()}", $"{crest} crests", "Duel", A((uint)(0x0203DD48 + i)), 1, 0, 99, 99, Evidence.Reported,
                    "CodeBreaker codes for the US and European builds: five consecutive crest-pool bytes at 0x0203DD48, live only during a duel.")),
            ],
            [], null,
            "US, European and Japanese builds share one handler, so one layout serves all three."),

        new(RomCatalog.EternalDuelistSoul, ["us"],
            CardStoreLayout.Packed(A(0x02011C2C), 4, 820, 0, 0, 10, 10, 12, BuiltInMaxCopies, A(0x02013CE6), Evidence.Live,
                "820 four-byte records in the game's own trunk order (alphabetical, with seven special cards appended). In the low word, bits 0–9 are trunk copies, bits 10–11 main-deck copies and bits 12–13 side-deck copies. Writing a count and opening Deck Edit showed it, with ALL CARDS following."),
            [new("Save block", A(0x02011C20), 4278, A(0x02013D8E))],
            LifePoints(0x020192E4, 0x0201A048, 8000,
                "CodeBreaker codes for the US build (0x020192E4 player, 0x0201A048 opponent). In a live scan these were the only two 16-bit cells holding 8000 when a duel began, and writes to them stuck; the HUD redraws only on a damage event."),
            [],
            new NameTable(0x22C760, 0x40, 820, Evidence.Live, "64-byte NUL-padded ASCII names in card-store order; entries 0–2 matched the game's Deck Edit screen."),
            "The save block is checksummed: the word at 0x02013D8E is the negated sum of the 4,278 words from 0x02011C20. The trainer refuses to edit unless the stored checksum already verifies, and rewrites it after every change."),

        new(RomCatalog.EternalDuelistSoul, ["jp"],
            CardStoreLayout.Packed(A(0x02002CF0), 2, 928, 0, 0, 8, 8, 12, BuiltInMaxCopies, null, Evidence.Handler,
                "928 two-byte records: bits 0–7 trunk copies, bits 8–9 main-deck copies, bits 12–13 side-deck copies. Duel Monsters 5 Expert 1 is an earlier build with a different save layout and no checksum the handler maintains."),
            [], [], [], null,
            "The Japanese original is not the same program as The Eternal Duelist Soul; nothing from the US profile carries over."),

        new(RomCatalog.DuelMonsters6, ["jp"],
            CardStoreLayout.Packed(A(0x0200BC28), 4, 1111, 0, 0, 10, 10, 12, BuiltInMaxCopies, A(0x0200DCE2), Evidence.Handler,
                "1,111 four-byte records packed like The Eternal Duelist Soul's. Entry 0 appears to be a placeholder: the handler's running total is one less than the sum."),
            [new("Save block", A(0x0200BC20), 4330, A(0x0200DDF4))],
            [], [], null,
            "Same engine generation as The Eternal Duelist Soul with a longer card list and its own checksum."),

        new(RomCatalog.SacredCards, ["us", "eu"],
            CardStoreLayout.Bytes(A(0x02020771), 900, 1, true, BuiltInMaxCopies, Evidence.Handler,
                "One byte per card number at 0x02020770 + number."),
            [],
            [
                DeckCapacity(0x02020C3C, 65534, Evidence.Handler, "16-bit word. The built-in enhancement writes 65534."),
                DuelistLevel(0x02020C40, 9999, Evidence.Handler, "16-bit word. The built-in enhancement writes 9999."),
                Money(0x02020DA0, "CodeBreaker codes for the US build write 99,999,999 as two words at 0x02020DA0; the Data Crystal RAM map agrees."),
                .. LifePoints(0x0202347C, 0x0202347E, 8000, "CodeBreaker / GameShark codes for the US build and the Data Crystal RAM map (0x0202347C player, 0x0202347E CPU)."),
            ],
            [], null,
            "US and European builds share a handler, and published codes independently name the same deck-capacity and duelist-level addresses."),

        new(RomCatalog.SacredCards, ["jp"],
            CardStoreLayout.Bytes(A(0x0201E371), 900, 1, true, BuiltInMaxCopies, Evidence.Handler,
                "One byte per card number at 0x0201E370 + number."),
            [],
            [
                DeckCapacity(0x0201E83C, 65534, Evidence.Handler, "16-bit word. The built-in enhancement writes 65534."),
                DuelistLevel(0x0201E840, 9999, Evidence.Handler, "16-bit word. The built-in enhancement writes 9999."),
            ],
            [], null,
            "The Japanese build keeps the same structure 0x2400 bytes lower in EWRAM."),

        new(RomCatalog.ReshefOfDestruction, ["us", "eu"],
            CardStoreLayout.Bytes(A(0x02021791), 800, 1, true, BuiltInMaxCopies, Evidence.Handler,
                "One byte per card number at 0x02021790 + number."),
            [],
            [
                DeckCapacity(0x02021C1C, 65000, Evidence.Handler, "16-bit word. The built-in enhancement writes 65000."),
                DuelistLevel(0x02021C20, 9999, Evidence.Handler, "16-bit word. The built-in enhancement writes 9999."),
                Money(0x02021DD0, "CodeBreaker codes for the US and European builds write 99,999,999 as two words at 0x02021DD0."),
                .. LifePoints(0x02024258, 0x0202425A, 8000, "CodeBreaker codes for the US and European builds and the Data Crystal RAM map (0x02024258 player, 0x0202425A CPU)."),
            ],
            [], null,
            "US and European builds share a handler, and published codes independently name the same deck-capacity and duelist-level addresses."),

        new(RomCatalog.ReshefOfDestruction, ["jp"],
            CardStoreLayout.Bytes(A(0x0201F2B1), 800, 1, true, BuiltInMaxCopies, Evidence.Handler,
                "One byte per card number at 0x0201F2B0 + number."),
            [],
            [
                DeckCapacity(0x0201F73C, 65000, Evidence.Handler, "16-bit word. The built-in enhancement writes 65000."),
                DuelistLevel(0x0201F740, 9999, Evidence.Handler, "16-bit word. The built-in enhancement writes 9999."),
            ],
            [], null,
            "The Japanese build keeps the same structure 0x24E0 bytes lower in EWRAM."),

        new(RomCatalog.WorldwideEdition, [Any],
            CardStoreLayout.Packed(A(0x02011C2C), 4, 1082, 0, 0, 10, 10, 12, BuiltInMaxCopies, A(0x02013CE6), Evidence.Handler,
                "1,082 four-byte records packed like The Eternal Duelist Soul's, at the same address. Entry 0 appears to be a placeholder."),
            [new("Save block", A(0x02011C20), 4334, A(0x02013DFE))],
            [
                new("duel_points", "Duel Points", "Currency", A(0x02013D7C), 2, 0, 65535, 65535, Evidence.Reported,
                    "CodeBreaker codes and the Data Crystal RAM map. The word lies inside the checksummed save block, so the trainer re-sums the block after writing it."),
                .. LifePoints(0x02018FE4, 0x02019D48, 8000, "CodeBreaker codes for the US/European build and the Data Crystal RAM map (0x02018FE4 player, 0x02019D48 CPU)."),
            ],
            [], null,
            "One handler serves the US, European and Japanese ROMs."),

        new(RomCatalog.Wct2004, [Any],
            CardStoreLayout.Bytes(A(0x02010017), 1139, 0, false, BuiltInMaxCopies, Evidence.Handler,
                "One byte per card at 0x02010017, 1,139 entries, which the handler overwrites unconditionally before re-summing the save block."),
            [new("Save block", A(0x02011C20), 4334, A(0x02013DFE))],
            LifePoints(0x0201BFB4, 0x0201D378, 8000, "CodeBreaker codes for the US build (0x0201BFB4 player, 0x0201D378 opponent)."),
            [], null,
            "The byte array sits outside the checksummed block, but the handler recomputes the checksum anyway and so does the trainer. The online build is never written to."),

        new(RomCatalog.DestinyBoardTraveler, ["us"],
            null, [],
            [
                new("lp_player", "Your life points", "Duel", A(0x02023AF8), 2, 0, 65535, 9999, Evidence.Reported,
                    "CodeBreaker code for the US build (printed with a typo as 0x02923AF8); the collection's own \"win a match\" hook reads the same word."),
                .. Enumerable.Range(0, 3).Select(i => new ValueField($"lp_cpu_{i + 1}", $"Opponent {i + 1}'s life points", "Duel",
                    A((uint)(0x02023B08 + i * 0x10)), 2, 0, 65535, 9999, Evidence.Reported,
                    "CodeBreaker slide code for the US build: three opponents at a stride of 0x10 from 0x02023B08.")),
            ],
            [
                new("characters", "All characters", A(0x0201D770), 12, 1, Evidence.Handler, "Twelve one-byte flags."),
                new("maps", "All maps", A(0x0201DE90), 12, 1, Evidence.Handler, "Twelve one-byte flags."),
                new("link_maps", "All link map types", A(0x0201DEA0), 10, 1, Evidence.Handler, "Ten one-byte flags."),
            ],
            null,
            "A board game: no trunk and no currency, only unlock flags."),

        new(RomCatalog.DestinyBoardTraveler, ["jp"],
            null, [], [],
            [
                new("characters", "All characters", A(0x0201D710), 12, 1, Evidence.Handler, "Twelve one-byte flags."),
                new("maps", "All maps", A(0x0201DEB0), 12, 1, Evidence.Handler, "Twelve one-byte flags."),
                new("link_maps", "All link map types", A(0x0201DEC0), 10, 1, Evidence.Handler, "Ten one-byte flags."),
            ],
            null,
            "The Japanese build's flag arrays sit at different addresses from the US build's."),

        new(RomCatalog.SevenTrials, [Any],
            CardStoreLayout.Packed(A(0x02000008), 4, 1000, 0, 5, 6, -1, -1, BuiltInMaxCopies, null, Evidence.Handler,
                "1,000 four-byte records; trunk copies are the six bits at 5–10 of the low word (the handler keeps mask 0xF81F and ORs in copies << 5)."),
            [
                new("Card block", A(0x02000004), 3081, A(0x02001816)),
                new("Save block", A(0x02000000), 9204, A(0x020047E8)),
            ],
            [
                new("dp", "DP", "Currency", A(0x02001808), 2, 0, 65535, 9999, Evidence.Reported,
                    "A single CodeBreaker source for the US build. The word lies inside the checksummed card block, so the trainer re-sums both blocks after writing it."),
                new("lp_a", "Life points — first candidate", "Duel", A(0x02020AA0), 2, 0, 65535, 8000, Evidence.Reported,
                    "A single CodeBreaker source for the US build names two life-point cells without saying whose each is."),
                new("lp_b", "Life points — second candidate", "Duel", A(0x02020AB0), 2, 0, 65535, 8000, Evidence.Reported,
                    "See the first candidate."),
            ],
            [], null,
            "Two nested checksums, fixed in order: the card block first, then the whole save block that contains it."),
    ];

    /// <summary>The collection's own enhancement menu, from <c>ui/games/enhancements.lua</c> inside <c>assets.pie</c>.</summary>
    public static readonly IReadOnlyList<BuiltInEnhancement> BuiltIn =
    [
        new("dm1", "dm1_unlock_all_cards", "Unlock all cards", "Off, 1–9 copies"),
        new("dm2", "dm2_unlock_all_cards", "Unlock all cards", "Off, 1–9 copies"),
        new("dm2", "dm2_max_deck_capacity", "Max deck capacity", "Off / On"),
        new("dm2", "dm2_dark_stage_character", "Dark Stage character", "Off, Yami Yugi, Yami Bakura, Shadi, Ishizu Ishtar"),
        new("mcgb", "mcgb_infinite_evolve_capsule", "Infinite evolve capsules", "Off / On"),
        new("mcgb", "mcgb_infinite_star_chip", "Infinite star chips", "Off / On"),
        new("dm3", "dm3_unlock_all_cards", "Unlock all cards", "Off, 1–9 copies"),
        new("dm3", "dm3_max_deck_capacity", "Max deck capacity", "Off / On"),
        new("dm3", "dm3_dark_stage_character", "Dark Stage character", "Off, Yami Yugi, Yami Bakura, Nitemare, Shadi, Marik Ishtar"),
        new("dm4", "dm4_unlock_all_cards", "Unlock all cards", "Off, 1–9 copies"),
        new("dm4", "dm4_unlock_card_usage", "Unlock card usage", "Off / On"),
        new("dm4", "dm4_max_deck_capacity", "Max deck capacity", "Off / On"),
        new("dm4", "dm4_dark_stage_character", "Dark Stage character", "Off, plus four duelists that depend on the deck version"),
        new("dm4", "dm4_secret_stage_character", "Secret Stage character", "Off, Yugi Gonbutori, Kaiser Umiuma"),
        new("ddm", "ddm_unlock_all_dices", "Unlock all dice", "Off, 1, 9, 19, 29 … 99"),
        new("ddm", "ddm_max_money", "Max money", "Off / On"),
        new("dm5", "dm5_unlock_all_cards", "Unlock all cards", "Off, 1–9 copies"),
        new("dm6", "dm6_unlock_all_cards", "Unlock all cards", "Off, 1–9 copies"),
        new("dm7", "dm7_unlock_all_cards", "Unlock all cards", "Off, 1–9 copies"),
        new("dm7", "dm7_max_deck_capacity", "Max deck capacity", "Off / On"),
        new("dm7", "dm7_max_duelist_level", "Max duelist level", "Off / On"),
        new("dm8", "dm8_unlock_all_cards", "Unlock all cards", "Off, 1–9 copies"),
        new("dm8", "dm8_max_deck_capacity", "Max deck capacity", "Off / On"),
        new("dm8", "dm8_max_duelist_level", "Max duelist level", "Off / On"),
        new("dmi_we", "dmi_we_unlock_all_cards", "Unlock all cards", "Off, 1–9 copies"),
        new("wct_2004", "wct_2004_unlock_all_cards", "Unlock all cards", "Off, 1–9 copies"),
        new("dbt", "dbt_unlock_all_characters", "Unlock all characters", "Off / On"),
        new("dbt", "dbt_unlock_all_link_map_types", "Unlock all link map types", "Off / On"),
        new("dbt", "dbt_unlock_all_maps", "Unlock all maps", "Off / On"),
        new("dmi2", "dmi2_unlock_all_cards", "Unlock all cards", "Off, 1–9 copies"),
    ];

    /// <summary>The profile for a ROM: a region-specific one when the builds differ, else the shared one.</summary>
    public static GameProfile? Find(RomInfo rom)
    {
        GameProfile? shared = null;
        foreach (var p in All)
        {
            if (!ReferenceEquals(p.Family, rom.Family)) continue;
            if (Array.IndexOf(p.Regions, rom.Region) >= 0) return p;
            if (Array.IndexOf(p.Regions, Any) >= 0) shared = p;
        }
        return shared;
    }
}
