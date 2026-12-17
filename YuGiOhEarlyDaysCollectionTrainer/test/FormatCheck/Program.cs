using System.Buffers.Binary;
using System.IO;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using GameTrainers.Common.Memory;
using YuGiOhEarlyDaysCollectionTrainer.Game;
using YuGiOhEarlyDaysCollectionTrainer.Memory;
using YuGiOhEarlyDaysCollectionTrainer.ViewModels;

namespace FormatCheck;

/// <summary>
/// Headless verification harness for <c>YuGiOhEarlyDaysCollectionTrainer</c>. Exits 0 when every check
/// passes and 1 otherwise so <c>Run.ps1 -Test</c> can gate on it.
///
/// <para>Most groups need nothing but this repository. The "installed game" group reads the player's own
/// <c>yugioh_early_days_collection.exe</c> and <c>assets.pie</c> when they are present and is skipped with a
/// note when they are not; <c>--live</c> additionally attaches to a running game, read-only.</para>
/// </summary>
public static class Program
{
    private static int _passed;
    private static readonly List<string> Failures = [];

    [STAThread]
    public static int Main(string[] args)
    {
        Console.WriteLine("Yu-Gi-Oh! Early Days Collection trainer — format checks");
        Console.WriteLine(new string('-', 72));

        Catalogue();
        ProfileTable();
        GuestAddresses();
        ChecksumArithmetic();
        CardStores();
        ValuesAndFlags();
        ArchiveCipher();
        LocatorOverSyntheticProcess();
        GuestBusTranslation();
        Scanner();
        ViewModels();
        WindowSmokeTest();
        InstalledGame();
        if (args.Contains("--live")) LiveGame();

        Console.WriteLine(new string('-', 72));
        if (Failures.Count == 0)
        {
            Console.WriteLine($"All {_passed} checks passed.");
            return 0;
        }

        Console.WriteLine($"{_passed} passed, {Failures.Count} FAILED:");
        foreach (var f in Failures) Console.WriteLine("  " + f);
        return 1;
    }

    private static void Check(bool ok, string what)
    {
        if (ok) _passed++;
        else Failures.Add(what);
    }

    private static void Eq<T>(T actual, T expected, string what)
    {
        if (EqualityComparer<T>.Default.Equals(actual, expected)) _passed++;
        else Failures.Add($"{what}: expected {expected}, got {actual}");
    }

    private static void Group(string name) => Console.WriteLine($"[{name}]");

    private static GuestAddress A(uint address, int bank = GuestAddress.CurrentBank) => new(address, bank);

    /// <summary>A synthetic host address (kept out of constant folding, which warns about 32-bit nuint).</summary>
    private static nuint H(ulong address) => (nuint)address;

    private static GameProfile Profile(string romId)
    {
        RomCatalog.TryParse(romId, out var rom);
        return ProfileBook.Find(rom)!;
    }

    /// <summary>A guest bus with all of a machine's RAM mapped and zeroed.</summary>
    private static FakeBus BusFor(Platform platform)
    {
        var bus = new FakeBus(platform);
        if (platform == Platform.GameBoyAdvance)
        {
            bus.Map(A(MgbaLayout.EwramBase), MgbaLayout.EwramSize);
            bus.Map(A(MgbaLayout.IwramBase), MgbaLayout.IwramSize);
        }
        else
        {
            bus.Map(A(0xC000), 0x1000);
            for (int bank = 1; bank < 8; bank++) bus.Map(A(0xD000, bank), 0x1000);
            bus.Map(A(0xFF80), SameBoyLayout.HramLength);
        }
        return bus;
    }

    // ------------------------------------------------------------------------------------------
    private static void Catalogue()
    {
        Group("ROM catalogue");
        Eq(RomCatalog.Families.Count, 14, "fourteen games");
        Eq(RomCatalog.KnownIds.Count, 77, "seventy-seven ROM ids");
        Eq(RomCatalog.KnownIds.Distinct().Count(), 77, "ROM ids are distinct");

        foreach (var id in RomCatalog.KnownIds)
        {
            bool ok = RomCatalog.TryParse(id, out var rom);
            Check(ok, $"{id} parses");
            if (!ok) continue;
            Check(rom.Platform == (id.StartsWith("gba_") ? Platform.GameBoyAdvance : Platform.GameBoy), $"{id} platform follows its prefix");
            Eq(rom.Online, id.Contains("_online_"), $"{id} online flag");
        }

        RomCatalog.TryParse("gba_ygo_dm5_us", out var eds);
        Check(ReferenceEquals(eds.Family, RomCatalog.EternalDuelistSoul) && eds.Region == "us" && eds.Deck is null, "dm5_us is The Eternal Duelist Soul, US");
        RomCatalog.TryParse("gbc_ygo_dm4_yuugi_fr", out var dm4);
        Check(ReferenceEquals(dm4.Family, RomCatalog.DuelMonsters4) && dm4.Deck == "Yugi" && dm4.Region == "fr", "dm4_yuugi_fr is the Yugi deck, French");
        RomCatalog.TryParse("gb_ygo_dm_en", out var dm1);
        Check(ReferenceEquals(dm1.Family, RomCatalog.DuelMonsters), "the bare 'dm' token is the first Duel Monsters");
        RomCatalog.TryParse("gba_ygo_wct_2004_online_us", out var wct);
        Check(ReferenceEquals(wct.Family, RomCatalog.Wct2004) && wct.Online, "wct_2004_online_us is the WCT 2004 netplay build");
        RomCatalog.TryParse("gba_ygo_dmi_we_eu", out var we);
        Check(ReferenceEquals(we.Family, RomCatalog.WorldwideEdition), "multi-token family dmi_we resolves");
        Check(eds.Display.Contains("Eternal Duelist Soul") && eds.Display.Contains("North America"), "display names the game and region");

        foreach (var bad in new[] { "", "gba_ygo_dm5", "gba_ygo_dm5_xx", "gba_ygo_nope_us", "nes_ygo_dm5_us", "gb_ygo_dm5_us", "gba_ygo_dm4_bandit_jp", "gba_zzz_dm5_us" })
            Check(!RomCatalog.TryParse(bad, out _), $"\"{bad}\" is rejected");
        Check(!RomCatalog.TryParse(null, out _), "null is rejected");
    }

    // ------------------------------------------------------------------------------------------
    private static void ProfileTable()
    {
        Group("Profile table");
        foreach (var id in RomCatalog.KnownIds)
        {
            RomCatalog.TryParse(id, out var rom);
            Check(ProfileBook.Find(rom) is not null, $"{id} has a profile");
        }

        Check(!ReferenceEquals(Profile("gba_ygo_dm5_us"), Profile("gba_ygo_dm5_jp")), "EDS US and DM5 JP are different programs");
        Check(ReferenceEquals(Profile("gba_ygo_dm7_us"), Profile("gba_ygo_dm7_eu")), "Sacred Cards US and EU share a profile");
        Check(!ReferenceEquals(Profile("gba_ygo_dm7_us"), Profile("gba_ygo_dm7_jp")), "Sacred Cards JP differs");
        Check(ReferenceEquals(Profile("gb_ygo_dm_jp"), Profile("gb_ygo_dm_es")), "all six Duel Monsters languages share a profile");
        Check(ReferenceEquals(Profile("gbc_ygo_dm4_joey_en"), Profile("gbc_ygo_dm4_kaiba_de")), "the three DM4 decks share a profile");
        Check(ReferenceEquals(Profile("gba_ygo_wct_2004_us"), Profile("gba_ygo_wct_2004_online_jp")), "the online build resolves to its game's profile (and is still never written)");

        foreach (var p in ProfileBook.All)
        {
            string who = $"{p.Family.Key}/{string.Join('+', p.Regions)}";
            bool gba = p.Family.Platform == Platform.GameBoyAdvance;

            bool InRam(GuestAddress a, int length)
            {
                ulong s = a.Address, e = s + (ulong)length;
                return gba
                    ? (s >= MgbaLayout.EwramBase && e <= MgbaLayout.EwramBase + MgbaLayout.EwramSize) || (s >= MgbaLayout.IwramBase && e <= MgbaLayout.IwramBase + MgbaLayout.IwramSize)
                    : (s >= 0xC000 && e <= 0xD000) || (s >= 0xD000 && e <= 0xE000) || (s >= 0xFF80 && e <= 0xFFFF);
            }

            if (p.Cards is { } c)
            {
                Check(InRam(c.Base, c.SpanLength), $"{who}: card store lies inside one RAM region");
                Check(c.Count > 0 && c.Stride >= c.EntryWidth, $"{who}: stride covers the entry");
                Check(c.MaxCopies >= 1 && c.MaxCopies <= c.CopiesFieldMax, $"{who}: max copies fits the field");
                Check(c.Kind == CardStoreKind.ByteArray ? c.Stride == 1 && c.CopiesBits == 8 : c.Stride is 2 or 4, $"{who}: stride matches the kind");
                if (c.Kind == CardStoreKind.PackedWord)
                {
                    uint deck = c.DeckShift < 0 ? 0 : 3u << c.DeckShift, side = c.SideShift < 0 ? 0 : 3u << c.SideShift;
                    Check((c.CopiesMask & deck) == 0 && (c.CopiesMask & side) == 0 && (deck & side) == 0, $"{who}: trunk, deck and side fields do not overlap");
                    Check(c.CopiesMask <= 0xFFFF, $"{who}: the trunk field stays inside the low word");
                }
                if (c.TotalWord is { } t) Check(InRam(t, 2), $"{who}: total word is in RAM");
                if (!gba && c.Base.Address >= 0xD000) Check(c.Base.Bank >= 1, $"{who}: a banked store names its bank");
            }

            foreach (var b in p.Checksums)
            {
                Check(gba, $"{who}: only GBA titles carry checksums");
                Check(InRam(b.Start, b.WordCount * 2) && InRam(b.Store, 2), $"{who}: {b.Name} is in RAM");
                ulong end = b.Start.Address + (ulong)b.WordCount * 2;
                Check(b.Store.Address >= end, $"{who}: {b.Name}'s checksum word is not inside its own sum");
            }

            Eq(p.Values.Select(v => v.Key).Distinct().Count(), p.Values.Length, $"{who}: value keys are distinct");
            foreach (var v in p.Values)
            {
                Check(InRam(v.Address, v.Width), $"{who}: {v.Key} is in RAM");
                ulong capacity = v.Bcd ? (ulong)Math.Pow(100, v.Width) - 1 : GuestBusExtensions.MaxForWidth(v.Width);
                Check((v.Bcd ? v.Width is >= 1 and <= 4 : v.Width is 1 or 2 or 4) && v.Min <= v.Max && v.Max <= capacity, $"{who}: {v.Key} range fits its width");
                Check(!v.Bcd || !gba, $"{who}: {v.Key} — only the Game Boy titles use BCD");
                Check(v.Suggested >= v.Min && v.Suggested <= v.Max, $"{who}: {v.Key} suggested value is in range");
                Check(v.Note.Length > 0, $"{who}: {v.Key} says where it came from");
            }

            foreach (var f in p.Flags) Check(InRam(f.Address, f.Count) && f.OnValue != 0, $"{who}: {f.Key} flags are in RAM");
            if (p.Names is not null) Check(gba && p.Cards is not null && p.Names.Count == p.Cards.Count, $"{who}: the name table is as long as the store");
        }

        // Layout facts pinned to what the collection's own handlers write.
        var eds = Profile("gba_ygo_dm5_us");
        Eq(eds.Cards!.Base, A(0x02011C2C), "EDS: card records at 0x02011C2C");
        Eq(eds.Cards.Stride, 4, "EDS: four-byte records");
        Eq(eds.Cards.Count, 820, "EDS: 820 cards");
        Eq(eds.Cards.CopiesMask, 0x3FFu, "EDS: ten-bit trunk field");
        Eq(eds.Cards.DeckShift, 10, "EDS: deck copies at bit 10");
        Eq(eds.Cards.SideShift, 12, "EDS: side-deck copies at bit 12");
        Eq(eds.Cards.TotalWord, A(0x02013CE6), "EDS: total at 0x02013CE6");
        Eq(eds.Checksums[0].Start.Address + (uint)eds.Checksums[0].WordCount * 2, 0x02013D8Cu, "EDS: the summed block ends at 0x02013D8C");
        Eq(eds.Checksums[0].Store, A(0x02013D8E), "EDS: checksum at 0x02013D8E");
        Eq(eds.Cards.Evidence, Evidence.Live, "EDS: the trunk is live-confirmed");

        Eq(Profile("gba_ygo_dm5_jp").Cards!.CopiesMask, 0xFFu, "DM5 JP: eight-bit trunk field");
        Eq(Profile("gba_ygo_dm5_jp").Cards!.DeckShift, 8, "DM5 JP: deck copies at bit 8");
        var trials = Profile("gba_ygo_dmi2_us");
        Eq(trials.Cards!.CopiesMask, 0x07E0u, "7 Trials: six-bit trunk field at bit 5 (the handler keeps 0xF81F)");
        Eq(trials.Checksums.Length, 2, "7 Trials: two nested checksums");
        Eq(trials.Checksums[0].Start.Address + (uint)trials.Checksums[0].WordCount * 2, trials.Checksums[0].Store.Address, "7 Trials: the card block's checksum follows it directly");
        Check(trials.Checksums[1].Start.Address <= trials.Checksums[0].Store.Address
            && trials.Checksums[1].Start.Address + (uint)trials.Checksums[1].WordCount * 2 > trials.Checksums[0].Store.Address,
            "7 Trials: the save block contains the card block's checksum, so order matters");

        Eq(Profile("gb_ygo_dm_en").Cards!.Base, A(0xCAE4), "DM1: card 1 at $CAE4");
        Eq(Profile("gb_ygo_dm_en").Cards!.Count, 365, "DM1: 365 cards");
        Eq(Profile("gbc_ygo_dm2_en").Cards!.Base, A(0xD5A0, 1), "DM2: card 1 at 1:$D5A0");
        Eq(Profile("gbc_ygo_dm2_en").Cards!.Count, 720, "DM2: 720 cards");
        Eq(Profile("gbc_ygo_dm2_en").Cards!.AddressOf(719), A(0xD86F, 1), "DM2: card 720 — the one seen live — is the byte at 1:$D86F");
        Eq(Profile("gbc_ygo_dm3_en").Cards!.Base, A(0xD000, 2), "Dark Duel Stories: card 1 at 2:$D000");
        Eq(Profile("gbc_ygo_dm4_joey_en").Cards!.Base, A(0xD001, 2), "DM4: card 1 at 2:$D001");
        Eq(Profile("gbc_ygo_dm2_en").Values.First(v => v.Key == "deck_capacity").Address, A(0xFFD9), "DM2: deck capacity at $FFD9");
        Eq(Profile("gbc_ygo_dm4_joey_en").Values.First(v => v.Key == "deck_capacity").Address, A(0xFFD7), "DM4: deck capacity at $FFD7");
        Eq(Profile("gba_ygo_dm7_us").Values.First(v => v.Key == "deck_capacity").Address, A(0x02020C3C), "Sacred Cards: deck capacity at 0x02020C3C");
        Eq(Profile("gba_ygo_dm7_us").Values.First(v => v.Key == "duelist_level").Address, A(0x02020C40), "Sacred Cards: duelist level at 0x02020C40");
        Eq(Profile("gba_ygo_dm8_jp").Values.First(v => v.Key == "duelist_level").Address, A(0x0201F740), "Reshef JP: duelist level at 0x0201F740");
        Eq(Profile("gba_ygo_ddm_jp").Values.First(v => v.Key == "money").Address, A(0x0203E304), "DDM: money at 0x0203E304");
        Eq(Profile("gba_ygo_dbt_us").Flags.Sum(f => f.Count), 34, "Destiny Board Traveler: 12 + 12 + 10 flags");
        Eq(Profile("gbc_ygo_mcgb_en").Values.Count(v => v.Key.StartsWith("evolve_capsule")), 6, "Monster Capsule: six capsule slots");
        Check(Profile("gbc_ygo_mcgb_en").Cards is null && Profile("gba_ygo_dbt_jp").Cards is null, "the two board games have no trunk");

        Eq(ProfileBook.BuiltIn.Count, 30, "thirty built-in enhancement options");
        Check(ProfileBook.BuiltIn.All(b => RomCatalog.Families.Any(f => f.Key == b.FamilyKey)), "every built-in option belongs to a game");
        Check(ProfileBook.BuiltIn.Select(b => b.Id).Distinct().Count() == ProfileBook.BuiltIn.Count, "built-in option ids are distinct");
    }

    // ------------------------------------------------------------------------------------------
    private static void GuestAddresses()
    {
        Group("Guest addresses");
        Check(GuestAddress.TryParse("0x02011C2C", out var a) && a == A(0x02011C2C), "0x-prefixed hex");
        Check(GuestAddress.TryParse("02011c2c", out a) && a == A(0x02011C2C), "bare hex, lower case");
        Check(GuestAddress.TryParse("$CAE4", out a) && a == A(0xCAE4), "$-prefixed hex");
        Check(GuestAddress.TryParse(" 2:D000 ", out a) && a == A(0xD000, 2), "bank:address");
        Check(!GuestAddress.TryParse("9:D000", out _), "bank 9 is refused");
        Check(!GuestAddress.TryParse("", out _) && !GuestAddress.TryParse("xyz", out _) && !GuestAddress.TryParse("123456789", out _), "junk is refused");
        Eq(A(0x02011C2C).ToString(), "0x02011C2C", "GBA address formatting");
        Eq(A(0xCAE4).ToString(), "$CAE4", "GB address formatting");
        Eq(A(0xD000, 2).ToString(), "2:$D000", "banked address formatting");
        Check(GuestAddress.TryParse(A(0xD123, 3).ToString(), out a) && a == A(0xD123, 3), "banked formatting round-trips");
        Eq(A(0xD000, 2).Offset(5), A(0xD005, 2), "offset keeps the bank");

        Check(NumberText.TryParse("8000", out uint n) && n == 8000, "decimal");
        Check(NumberText.TryParse("0x1F40", out n) && n == 8000, "0x hex");
        Check(NumberText.TryParse("$1F40", out n) && n == 8000, "$ hex");
        Check(NumberText.TryParse("99,999,999", out n) && n == 99_999_999, "thousands separators");
        Check(!NumberText.TryParse("-1", out _) && !NumberText.TryParse("abc", out _) && !NumberText.TryParse("", out _), "non-numbers are refused");
    }

    // ------------------------------------------------------------------------------------------
    private static void ChecksumArithmetic()
    {
        Group("Checksums");
        Eq(Checksums.Compute([1, 0, 2, 0, 3, 0]), (ushort)0xFFFA, "negated word sum of 1, 2, 3");
        Eq(Checksums.Compute(new byte[64]), (ushort)0, "an all-zero block sums to zero");
        Eq(Checksums.Compute([0xFF, 0xFF, 0x01, 0x00]), (ushort)0, "the sum wraps at 16 bits");
        Eq(Checksums.Compute([0x34, 0x12]), (ushort)(0x10000 - 0x1234), "words are little-endian");

        var bus = BusFor(Platform.GameBoyAdvance);
        var block = new ChecksumBlock("Test", A(0x02000100), 8, A(0x02000110));
        Eq(Checksums.Verify(bus, block), true, "a zeroed block verifies against a zero checksum");
        bus.WriteValue(A(0x02000104), 2, 0x1234);
        Eq(Checksums.Verify(bus, block), false, "changing a word breaks it");
        Check(Checksums.Fix(bus, [block]), "fix succeeds");
        Eq(Checksums.Verify(bus, block), true, "and the block verifies again");
        Check(bus.TryReadValue(A(0x02000110), 2, out uint stored) && stored == (ushort)(0x10000 - 0x1234), "the stored word is the negated sum");
        int writes = bus.WriteLog.Count;
        Checksums.Fix(bus, [block]);
        Eq(bus.WriteLog.Count, writes, "fixing a valid checksum writes nothing");

        Eq(Checksums.Verify(bus, new ChecksumBlock("Off", A(0x0A000000), 4, A(0x0A000008))), null, "an unreadable block is neither valid nor invalid");
        Check(Checksums.Covers([block], A(0x0200010E), 2), "the last word is covered");
        Check(!Checksums.Covers([block], A(0x02000110), 2), "the checksum word itself is not");
        Check(!Checksums.Covers([block], A(0x020000FE), 2), "the word before the block is not");
        Check(Checksums.Covers([block], A(0x020000FF), 2), "a word straddling the start is");

        // Nested blocks: fixing in declaration order leaves both valid.
        var inner = new ChecksumBlock("Inner", A(0x02000204), 6, A(0x02000210));
        var outer = new ChecksumBlock("Outer", A(0x02000200), 16, A(0x02000220));
        bus.WriteValue(A(0x02000206), 2, 0x00AB);
        Check(Checksums.Fix(bus, [inner, outer]), "nested fix succeeds");
        Check(Checksums.Verify(bus, inner) == true && Checksums.Verify(bus, outer) == true, "inner and outer both verify");
        bus.WriteValue(A(0x02000208), 2, 0x0101);
        Checksums.Fix(bus, [outer, inner]);
        Check(Checksums.Verify(bus, outer) == false, "fixing in the wrong order leaves the outer block stale — which is why order is declared");
    }

    // ------------------------------------------------------------------------------------------
    private static void CardStores()
    {
        Group("Card stores");
        foreach (var profile in ProfileBook.All.Where(p => p.Cards is not null))
        {
            var c = profile.Cards!;
            string who = $"{profile.Family.Key}/{string.Join('+', profile.Regions)}";
            var bus = BusFor(profile.Family.Platform);

            Check(CardStore.LooksInitialised(bus, profile, out _), $"{who}: a zeroed save looks initialised");
            var all = CardStore.SetAll(bus, profile, 3);
            Check(all.Ok && all.Changed == c.Count, $"{who}: set-all changes every entry");
            var counts = CardStore.Read(bus, c)!;
            Check(counts.All(x => x.Copies == 3), $"{who}: every entry reads back 3");
            Check(profile.Checksums.All(b => Checksums.Verify(bus, b) == true), $"{who}: checksums verify after the edit");
            if (c.TotalWord is { } total)
                Check(bus.TryReadValue(total, 2, out uint t) && t == 3u * (uint)c.Count, $"{who}: the total moved by the same amount");

            int before = bus.WriteLog.Count;
            var again = CardStore.SetAll(bus, profile, 3);
            Check(again.Ok && again.Changed == 0 && bus.WriteLog.Count == before, $"{who}: repeating the edit writes nothing");

            var one = CardStore.SetCopies(bus, profile, [(5, 1)]);
            // Checksums are only rewritten when the edit actually lands inside a summed block.
            bool summed = Checksums.Covers(profile.Checksums, c.AddressOf(5), c.EntryWidth);
            int expected = 1 + (c.TotalWord is null ? 0 : 1) + (summed ? profile.Checksums.Length : 0);
            // With nested blocks the inner checksum absorbs the change, so the outer word may not move at all.
            int least = 1 + (c.TotalWord is null ? 0 : 1) + (summed ? 1 : 0);
            int wrote = bus.WriteLog.Count - before;
            Check(one.Ok && one.Changed == 1 && wrote >= least && wrote <= expected, $"{who}: a one-card edit writes only what it must ({least}–{expected} writes, made {wrote})");
            Eq(CardStore.Read(bus, c)![5].Copies, 1, $"{who}: the one card reads back");
            Eq(CardStore.Read(bus, c)![6].Copies, 3, $"{who}: its neighbour is untouched");

            var clamped = CardStore.SetCopies(bus, profile, [(0, 5000), (1, -4)]);
            var after = CardStore.Read(bus, c)!;
            Check(clamped.Ok && after[0].Copies == c.MaxCopies && after[1].Copies == 0, $"{who}: counts clamp to 0..{c.MaxCopies}");
            Check(CardStore.SetCopies(bus, profile, [(-1, 2), (c.Count, 2)]).Changed == 0, $"{who}: out-of-range indices are ignored");

            // Uninitialised memory must be refused without a single write.
            var blank = BusFor(profile.Family.Platform);
            var span = blank.ReadBytes(c.Base, c.SpanLength)!;
            Array.Fill(span, (byte)0xA5);
            blank.Write(c.Base, span);
            foreach (var b in profile.Checksums) blank.WriteValue(b.Store, 2, 0xFFFF);
            blank.WriteLog.Clear();
            bool ready = CardStore.LooksInitialised(blank, profile, out string reason);
            var refused = CardStore.SetAll(blank, profile, 3);
            Check(!ready && reason.Length > 0 && !refused.Ok && blank.WriteLog.Count == 0, $"{who}: memory that is not a collection is refused untouched");

            var failing = BusFor(profile.Family.Platform);
            failing.FailWrites = true;
            Check(!CardStore.SetAll(failing, profile, 2).Ok, $"{who}: a failed write is reported");
        }

        // Packed records keep every bit that is not the trunk field.
        var eds = Profile("gba_ygo_dm5_us");
        var gba = BusFor(Platform.GameBoyAdvance);
        var record = eds.Cards!.AddressOf(7);
        gba.WriteValue(record, 4, 0xABCD0000u | (1u << 12) | (2u << 10) | 5u);
        Checksums.Fix(gba, eds.Checksums);
        Check(CardStore.SetCopies(gba, eds, [(7, 9)]).Ok, "EDS: packed edit succeeds");
        gba.TryReadValue(record, 4, out uint packed);
        Eq(packed, 0xABCD0000u | (1u << 12) | (2u << 10) | 9u, "EDS: deck bits, side bits and the upper word survive");
        var entry = CardStore.Read(gba, eds.Cards)![7];
        Check(entry is { Copies: 9, InDeck: 2, InSideDeck: 1 }, "EDS: the record decodes as trunk 9, deck 2, side 1");
        Check(gba.TryReadValue(eds.Cards.TotalWord!.Value, 2, out uint edsTotal) && edsTotal == 4, "EDS: the total rose by the 4 copies added");

        var trials = Profile("gba_ygo_dmi2_us");
        var gba2 = BusFor(Platform.GameBoyAdvance);
        gba2.WriteValue(trials.Cards!.AddressOf(0), 2, 0xF81F);
        Checksums.Fix(gba2, trials.Checksums);
        CardStore.SetCopies(gba2, trials, [(0, 9)]);
        gba2.TryReadValue(trials.Cards.AddressOf(0), 2, out uint w);
        Eq(w, 0xF93Fu, "7 Trials: 0xF81F with nine copies becomes 0xF93F, exactly what the handler writes");

        var jp = Profile("gba_ygo_dm5_jp");
        var gba3 = BusFor(Platform.GameBoyAdvance);
        gba3.WriteValue(jp.Cards!.AddressOf(3), 2, 0x3300);
        CardStore.SetCopies(gba3, jp, [(3, 3)]);
        gba3.TryReadValue(jp.Cards.AddressOf(3), 2, out w);
        Eq(w, 0x3303u, "DM5 JP: 0x3300 with three copies becomes 0x3303");

        // A total that would go negative is clamped, not wrapped.
        var low = BusFor(Platform.GameBoyAdvance);
        low.WriteValue(eds.Cards.AddressOf(0), 2, 9);
        low.WriteValue(eds.Cards.TotalWord.Value, 2, 2);
        Checksums.Fix(low, eds.Checksums);
        CardStore.SetCopies(low, eds, [(0, 0)]);
        Check(low.TryReadValue(eds.Cards.TotalWord.Value, 2, out uint clampedTotal) && clampedTotal == 0, "a total cannot wrap below zero");

        // A stale checksum blocks the edit.
        var stale = BusFor(Platform.GameBoyAdvance);
        stale.WriteValue(A(0x02011C24), 2, 0x7777);
        Check(!CardStore.SetAll(stale, eds, 1).Ok && stale.WriteLog.Count == 1, "EDS: an unverified save block is not edited");

        // Byte stores tolerate a few large counts but not a wall of them.
        var dm1 = Profile("gb_ygo_dm_en");
        var gb = BusFor(Platform.GameBoy);
        gb.Write(dm1.Cards!.AddressOf(0), [200]);
        Check(CardStore.LooksInitialised(gb, dm1, out _), "DM1: one outsized count does not condemn the store");
        var noise = new byte[dm1.Cards.Count];
        new Random(7).NextBytes(noise);
        gb.Write(dm1.Cards.Base, noise);
        Check(!CardStore.LooksInitialised(gb, dm1, out _), "DM1: random bytes are recognised as uninitialised");

        // The Game Boy titles mark a card that was never owned with 0xFF, which reads as zero copies.
        var dm2 = Profile("gbc_ygo_dm2_en");
        var marked = BusFor(Platform.GameBoy);
        var fresh = new byte[dm2.Cards!.Count];
        Array.Fill(fresh, (byte)0xFF);
        fresh[7] = 0;
        fresh[96] = 2;
        marked.Write(dm2.Cards.Base, fresh);
        for (int i = 0; i < 40; i++) marked.WriteValue(dm2.Cards.Deck!.Address.Offset(i * 2), 2, (uint)(i % 2 == 0 ? 8 : 97));
        marked.WriteLog.Clear();
        Check(CardStore.LooksInitialised(marked, dm2, out _), "DM2: a trunk of 0xFF markers with a valid deck is an initialised save");
        var live = CardStore.Read(marked, dm2.Cards)!;
        Check(live[0] is { Known: false, Copies: 0 } && live[7] is { Known: true, Copies: 0 } && live[96] is { Known: true, Copies: 2 }, "DM2: 0xFF decodes as never owned, 0 as owned with none spare");
        Check(CardStore.SetCopies(marked, dm2, [(0, 0), (7, 0)]) is { Ok: true, Changed: 0 } && marked.WriteLog.Count == 0, "DM2: asking for zero copies of a never-owned card writes nothing");
        Check(CardStore.SetCopies(marked, dm2, [(0, 3)]) is { Ok: true, Changed: 1 } && CardStore.Read(marked, dm2.Cards)![0] is { Known: true, Copies: 3 }, "DM2: giving copies of a never-owned card replaces the marker");
        var everything = CardStore.SetAll(marked, dm2, 1);
        Check(everything.Ok && everything.Changed == dm2.Cards.Count && CardStore.Read(marked, dm2.Cards)!.All(x => x.Known && x.Copies == 1),
            "DM2: set-all over markers reaches every card");
        marked.WriteValue(dm2.Cards.Deck!.Address.Offset(10), 2, 9999);
        int markedWrites = marked.WriteLog.Count;
        Check(!CardStore.LooksInitialised(marked, dm2, out string deckReason) && deckReason.Contains("not a card number")
            && !CardStore.SetAll(marked, dm2, 2).Ok && marked.WriteLog.Count == markedWrites + 0, "DM2: a deck slot that is not a card number blocks editing");
        Eq(Profile("gba_ygo_dm7_us").Cards!.EmptyMarker, CardStoreLayout.NoMarker, "the GBA byte stores claim no marker");
        Check(new[] { "gb_ygo_dm_en", "gbc_ygo_dm2_en", "gbc_ygo_dm3_en", "gbc_ygo_dm4_joey_en" }.All(id => Profile(id).Cards is { EmptyMarker: 0xFF, Deck.Count: 40 }), "the four Game Boy card games carry the marker and a 40-card deck list");

        Eq(CardStore.Plural("card", 1), "card", "one card");
        Eq(CardStore.Plural("card", 2), "cards", "two cards");
        Eq(CardStore.Plural("die", 5), "dice", "five dice");

        // Names.
        var table = eds.Names!;
        var raw = new byte[table.Stride * table.Count];
        for (int i = 0; i < table.Count; i++) Encoding.ASCII.GetBytes($"Card {i:D3}", raw.AsSpan(i * table.Stride));
        Encoding.ASCII.GetBytes("7 Colored Fish\0", raw.AsSpan(0));
        var names = CardNames.Decode(raw, table);
        Check(names is { Length: 820 } && names[0] == "7 Colored Fish" && names[819] == "Card 819", "name table decodes");
        raw[table.Stride * 4] = 0x90;
        Check(CardNames.Decode(raw, table) is null, "a non-ASCII entry rejects the table");
        Check(CardNames.Decode(new byte[table.Stride * table.Count], table) is null, "a table of blanks is not a name table");
        Check(CardNames.Decode(new byte[10], table) is null, "a short buffer is rejected");
    }

    // ------------------------------------------------------------------------------------------
    private static void ValuesAndFlags()
    {
        Group("Values and flags");
        var dm2 = Profile("gbc_ygo_dm2_en");
        var capacity = dm2.Values.First(v => v.Key == "deck_capacity");
        var gb = BusFor(Platform.GameBoy);

        var r = ValueOps.Write(gb, dm2, capacity, 1234);
        Check(r.Ok && r.Changed == 1 && ValueOps.TryRead(gb, capacity, out uint v) && v == 1234, "deck capacity writes and reads back");
        Eq(gb.WriteLog[^1], (A(0xFFD9), 2), "it is a two-byte write at $FFD9");
        r = ValueOps.Write(gb, dm2, capacity, 70000);
        Check(r.Ok && ValueOps.TryRead(gb, capacity, out v) && v == 9999 && r.Message.Contains("clamped"), "an out-of-range value clamps to 9999 and says so");
        int writes = gb.WriteLog.Count;
        Check(ValueOps.Write(gb, dm2, capacity, 9999) is { Ok: true, Changed: 0 } && gb.WriteLog.Count == writes, "rewriting the same value writes nothing");
        gb.FailWrites = true;
        Check(!ValueOps.Write(gb, dm2, capacity, 5).Ok, "a failed write is reported");

        // A field inside a checksummed block.
        var we = Profile("gba_ygo_dmi_we_us");
        var points = we.Values.First(x => x.Key == "duel_points");
        Check(Checksums.Covers(we.Checksums, points.Address, points.Width), "Worldwide Edition's Duel Points lie inside the save block");
        var gba = BusFor(Platform.GameBoyAdvance);
        Check(ValueOps.Write(gba, we, points, 5000).Ok && Checksums.Verify(gba, we.Checksums[0]) == true, "writing them re-sums the block");
        gba.WriteValue(A(0x02011C40), 2, 0x4242);
        var blocked = ValueOps.Write(gba, we, points, 6000);
        Check(!blocked.Ok && ValueOps.TryRead(gba, points, out v) && v == 5000, "and they are not written while the block does not verify");

        var lp = we.Values.First(x => x.Key == "lp_player");
        Check(!Checksums.Covers(we.Checksums, lp.Address, lp.Width) && ValueOps.Write(gba, we, lp, 8000).Ok, "life points sit outside the block and need no checksum");

        var money = Profile("gba_ygo_dm7_us").Values.First(x => x.Key == "money");
        var gba2 = BusFor(Platform.GameBoyAdvance);
        Check(ValueOps.Write(gba2, Profile("gba_ygo_dm7_us"), money, uint.MaxValue).Ok && ValueOps.TryRead(gba2, money, out v) && v == 99_999_999, "Sacred Cards money is 32-bit and capped at 99,999,999");

        // Game Boy life points are three bytes of packed BCD.
        Check(ValueOps.TryDecodeBcd([0x00, 0x80, 0x00], out uint bcd) && bcd == 8000, "00 80 00 is 8000 — the bytes read live as a DM2 duel began");
        Check(ValueOps.TryDecodeBcd([0x99, 0x99, 0x00], out bcd) && bcd == 9999, "99 99 00 is 9999 — what the published Dark Duel Stories code writes");
        Check(!ValueOps.TryDecodeBcd([0xFE, 0xCD, 0x0B], out _), "FE CD 0B — the bytes read before the duel — is not BCD");
        Check(ValueOps.EncodeBcd(8000, 3).AsSpan().SequenceEqual(new byte[] { 0x00, 0x80, 0x00 }), "8000 encodes to 00 80 00");
        Check(ValueOps.EncodeBcd(123456, 3).AsSpan().SequenceEqual(new byte[] { 0x56, 0x34, 0x12 }), "123456 encodes to 56 34 12");
        Check(ValueOps.EncodeBcd(5_000_000, 3).AsSpan().SequenceEqual(new byte[] { 0x99, 0x99, 0x99 }), "an oversized value saturates at all nines");
        for (uint n = 0; n < 100_000; n += 37)
            if (!(ValueOps.TryDecodeBcd(ValueOps.EncodeBcd(n, 3), out uint back) && back == n)) { Check(false, $"BCD round trip failed at {n}"); break; }
        Check(true, "BCD round-trips across the life-point range");

        var gbLp = Profile("gbc_ygo_dm2_en").Values.First(x => x.Key == "lp_player");
        Check(gbLp is { Bcd: true, Width: 3 } && gbLp.Address == A(0xD885, 1) && Profile("gbc_ygo_dm2_en").Values.First(x => x.Key == "lp_opponent").Address == A(0xD888, 1), "DM2 life points are 3-byte BCD at 1:$D885 and 1:$D888");
        var duel = BusFor(Platform.GameBoy);
        duel.Write(A(0xD885, 1), [0xFE, 0xCD, 0x0B]);
        Check(!ValueOps.TryRead(duel, gbLp, out _) && !ValueOps.Write(duel, Profile("gbc_ygo_dm2_en"), gbLp, 5000).Ok && duel.WriteLog.Count == 1, "outside a duel the cell is unreadable and is not written");
        duel.Write(A(0xD885, 1), [0x00, 0x80, 0x00]);
        Check(ValueOps.TryRead(duel, gbLp, out uint gbValue) && gbValue == 8000, "in a duel it reads 8000");
        Check(ValueOps.Write(duel, Profile("gbc_ygo_dm2_en"), gbLp, 9500).Ok && duel.ReadBytes(A(0xD885, 1), 3)!.AsSpan().SequenceEqual(new byte[] { 0x00, 0x95, 0x00 }), "writing 9500 stores 00 95 00");
        Check(new[] { "gb_ygo_dm_en", "gbc_ygo_dm2_en", "gbc_ygo_dm3_en", "gbc_ygo_dm4_kaiba_jp" }.All(id =>
        {
            var lp = Profile(id).Values.Where(x => x.Key.StartsWith("lp_")).ToArray();
            return lp.Length == 2 && lp.All(x => x.Bcd && x.Width == 3) && lp[1].Address.Address - lp[0].Address.Address == 3;
        }), "all four Game Boy card games keep two 3-byte BCD life-point cells three bytes apart");

        var dbt = Profile("gba_ygo_dbt_us");
        var flags = dbt.Flags[0];
        var gba3 = BusFor(Platform.GameBoyAdvance);
        gba3.Write(flags.Address.Offset(2), [1]);
        Eq(ValueOps.CountSet(gba3, flags), 1, "one flag already set");
        var unlocked = ValueOps.SetAll(gba3, flags);
        Check(unlocked.Ok && unlocked.Changed == flags.Count - 1 && ValueOps.CountSet(gba3, flags) == flags.Count, "unlock sets the other eleven");
        Check(ValueOps.SetAll(gba3, flags) is { Ok: true, Changed: 0 }, "unlocking again changes nothing");
        gba3.Write(flags.Address.Offset(4), [0x37]);
        Check(!ValueOps.SetAll(gba3, flags).Ok, "bytes that are not flags are refused");
    }

    // ------------------------------------------------------------------------------------------
    private static void ArchiveCipher()
    {
        Group("assets.pie cipher");
        // The archive's first four bytes on disk are F2 89 0B B2; a ZIP begins "PK\x03\x04".
        Eq(PieArchive.KeystreamWord(0), 0xB608C2A2u, "keystream word for block 0");
        byte[] head = [0xF2, 0x89, 0x0B, 0xB2];
        PieArchive.Crypt(head, 0);
        Check(head.AsSpan().SequenceEqual("PK\u0003\u0004"u8), "the shipped header decrypts to a ZIP signature");
        Check(PieArchive.KeystreamWord(4) != PieArchive.KeystreamWord(0), "each block has its own keystream word");
        Check(PieArchive.KeystreamWord(0, 1) != PieArchive.KeystreamWord(0), "the key seeds the stream");

        var plain = new byte[1000];
        new Random(3).NextBytes(plain);
        var whole = (byte[])plain.Clone();
        PieArchive.Crypt(whole, 0);
        Check(!whole.AsSpan().SequenceEqual(plain), "encryption changes the data");
        var pieces = (byte[])plain.Clone();
        PieArchive.Crypt(pieces.AsSpan(0, 3), 0);
        PieArchive.Crypt(pieces.AsSpan(3, 510), 3);
        PieArchive.Crypt(pieces.AsSpan(513), 513);
        Check(pieces.AsSpan().SequenceEqual(whole), "the cipher is position-keyed: unaligned pieces match one pass");
        PieArchive.Crypt(whole, 0);
        Check(whole.AsSpan().SequenceEqual(plain), "applying it twice restores the plaintext");

        var shifted = (byte[])plain.Clone();
        PieArchive.Crypt(shifted, 0x1_0000_0000L);
        var same = (byte[])plain.Clone();
        PieArchive.Crypt(same, 0);
        Check(shifted.AsSpan().SequenceEqual(same), "the block offset is the low 32 bits of the position, as in the game's routine");

        // A real ZIP, encrypted the same way, opens through PieArchive.
        string path = Path.Combine(Path.GetTempPath(), $"ygo-formatcheck-{Guid.NewGuid():N}.pie");
        try
        {
            using (var ms = new MemoryStream())
            {
                using (var zip = new ZipArchive(ms, ZipArchiveMode.Create, leaveOpen: true))
                {
                    var e = zip.CreateEntry("roms/test.gba");
                    using var s = e.Open();
                    s.Write(plain);
                }
                var bytes = ms.ToArray();
                PieArchive.Crypt(bytes, 0);
                File.WriteAllBytes(path, bytes);
            }
            using var pie = PieArchive.Open(path);
            var entry = pie.GetEntry("roms/test.gba");
            Check(entry is not null, "the encrypted archive lists its entry");
            if (entry is not null)
            {
                using var s = entry.Open();
                var back = new MemoryStream();
                s.CopyTo(back);
                Check(back.ToArray().AsSpan().SequenceEqual(plain), "and the entry's contents come back intact");
            }
        }
        finally
        {
            File.Delete(path);
        }
    }

    // ------------------------------------------------------------------------------------------
    private static void LocatorOverSyntheticProcess()
    {
        Group("Emulator locator");

        var gb = new FakeCollection("gb_ygo_dm_en", gba: false);
        var r = EmulatorLocator.Locate(gb.Process);
        Check(r.Found, "SameBoy session found through the engine global");
        if (r.Session is { } s)
        {
            Eq(s.Kind, EmulatorKind.SameBoy, "kind is SameBoy");
            Eq(s.RomId, "gb_ygo_dm_en", "ROM id");
            Check(s.Rom is not null && ReferenceEquals(s.Rom.Family, RomCatalog.DuelMonsters), "ROM resolves to Duel Monsters");
            Eq((ulong)s.Emulator, FakeCollection.Emulator, "emulator address");
            Eq((ulong)s.Core, FakeCollection.Gb, "SameBoy struct is inline at +0x1D8");
            Eq((ulong)s.Ram, FakeCollection.GbRam, "work RAM pointer");
            Eq(s.RamSize, SameBoyLayout.DmgRamSize, "8 KiB of work RAM in monochrome mode");
            Check(!s.HasBankedRam && !s.Online, "not banked, not online");
            Eq(s.CartridgeTitle, "YUGIOU", "cartridge title");
            Check(s.Method.Contains("0x3063B8"), "method names the offline global");
            Check(EmulatorLocator.StillValid(gb.Process, s), "session validates");
            Check(gb.Process.RegionWalks == 0, "the global chain needs no region walk");
        }

        var gba = new FakeCollection("gba_ygo_dm5_us", gba: true);
        r = EmulatorLocator.Locate(gba.Process);
        Check(r.Found && r.Session!.Kind == EmulatorKind.Mgba, "mGBA session found");
        if (r.Session is { } m)
        {
            Eq((ulong)m.Core, FakeCollection.GbaBoard, "board pointer");
            Eq((ulong)m.Ram, FakeCollection.Ewram, "EWRAM pointer");
            Eq((ulong)m.Iwram, FakeCollection.Iwram, "IWRAM pointer");
            Eq((ulong)m.Rom0, FakeCollection.GbaRom, "ROM pointer");
            Eq(m.CartridgeTitle, "YU-GI-OH!EDS / AY5E", "cartridge title and game code");
        }

        var cgb = new FakeCollection("gbc_ygo_dm4_joey_en", gba: false, cgb: true);
        r = EmulatorLocator.Locate(cgb.Process);
        Check(r.Found && r.Session!.HasBankedRam && r.Session.RamSize == SameBoyLayout.CgbRamSize, "a Game Boy Color session reports banked RAM");

        // Online play.
        var online = new FakeCollection("gbc_ygo_dm4_online_en", gba: false, online: true, cgb: true);
        r = EmulatorLocator.Locate(online.Process);
        Check(r.Found && r.Session!.Online && r.Session.Method.Contains("0x3063C0"), "a session under the online document is flagged online");
        Check(EmulatorLocator.OnlineSessionActive(online.Process), "the online probe sees it");
        Check(!EmulatorLocator.OnlineSessionActive(gb.Process), "and sees nothing offline");
        var named = new FakeCollection("gba_ygo_wct_2004_online_us", gba: true);
        r = EmulatorLocator.Locate(named.Process);
        Check(r.Found && r.Session!.Online, "an online ROM id is flagged online even under the offline document");

        // Menus.
        var idle = new FakeCollection("gb_ygo_dm_en", gba: false, loaded: false);
        r = EmulatorLocator.Locate(idle.Process);
        Check(!r.Found && r.Status == LocateStatus.NoGameLoaded, "an idle collection reports 'no game loaded'");
        Check(idle.Process.RegionWalks == 0, "and is not swept");
        var halfIdle = new FakeCollection("gba_ygo_dm5_us", gba: true);
        halfIdle.Process.PutU64(FakeCollection.Module + GameFacts.OfflineDocumentRva, 0);
        r = EmulatorLocator.Locate(halfIdle.Process);
        Check(r.Found && r.Session!.Method == "structural sweep", "one idle document alone is not proof of an idle game: the sweep still runs");

        // Unknown ROM id still locates, without a catalogue entry.
        var unknown = new FakeCollection("gba_ygo_future_us", gba: true);
        r = EmulatorLocator.Locate(unknown.Process);
        Check(r.Found && r.Session!.Rom is null && r.Session.RomId == "gba_ygo_future_us", "an unknown ROM id locates with no catalogue entry");

        // Corruptions, one at a time.
        void Rejects(string what, bool isGba, Action<FakeProcess> corrupt)
        {
            var c = new FakeCollection(isGba ? "gba_ygo_dm5_us" : "gb_ygo_dm_en", isGba);
            corrupt(c.Process);
            var res = EmulatorLocator.Locate(c.Process);
            Check(!res.Found, what);
        }

        Rejects("a context whose back-pointer names another document is rejected", false,
            p => p.PutU64(FakeCollection.OfflineCtx + (ulong)GameFacts.ContextDocumentOffset, FakeCollection.OnlineDoc));
        Rejects("a missing 'SAME' magic is rejected", false, p => p.PutU32(FakeCollection.Gb + SameBoyLayout.MagicOffset, 0));
        Rejects("an illegal RAM size is rejected", false, p => p.PutU32(FakeCollection.Gb + SameBoyLayout.RamSizeOffset, 0x3000));
        Rejects("an unreadable RAM pointer is rejected", false, p => p.PutU64(FakeCollection.Gb + SameBoyLayout.RamPointerOffset, 0x1234));
        Rejects("a ROM without a cartridge logo is rejected", false, p => p.PutBytes(FakeCollection.GbRom + SameBoyLayout.CartridgeLogoOffset, [0, 0, 0, 0]));
        Rejects("a core name that is not a core is rejected", false, p => p.PutBytes(FakeCollection.Emulator, Encoding.ASCII.GetBytes("gambatte")));
        Rejects("bus callbacks outside the module are rejected", false, p => p.PutU64(FakeCollection.Emulator + (ulong)GameFacts.EmulatorRead8Offset, 0x1000));
        Rejects("a ROM id with illegal characters is rejected", false, p => p.PutAscii(FakeCollection.RomIdText, "GB YGO DM EN"));
        Rejects("a Game Boy ROM id on the mGBA core is rejected", true, p => p.PutAscii(FakeCollection.RomIdText, "gb_ygo_dm_en"));
        Rejects("a board naming a different CPU is rejected", true, p => p.PutU64(FakeCollection.GbaBoard + MgbaLayout.BoardCpuOffset, FakeCollection.GbaCore));
        Rejects("a ROM without the GBA header byte is rejected", true, p => p.PutBytes(FakeCollection.GbaRom + MgbaLayout.HeaderFixedOffset, [0]));
        Rejects("an unreadable EWRAM pointer is rejected", true, p => p.PutU64(FakeCollection.GbaBoard + MgbaLayout.BoardEwramOffset, 0x4321));

        // Chain B: globals gone (a different build), structural sweep finds the same objects.
        var moved = new FakeCollection("gba_ygo_dm5_us", gba: true);
        moved.Process.PutU64(FakeCollection.Module + GameFacts.OfflineDocumentRva, 0);
        moved.Process.PutU64(FakeCollection.Module + GameFacts.OnlineDocumentRva, 0);
        r = EmulatorLocator.Locate(moved.Process);
        Check(r.Found && r.Session!.Method == "structural sweep" && (ulong)r.Session.Emulator == FakeCollection.Emulator, "with the globals gone the sweep finds the emulator");
        Check(r.Session is { DocumentGlobal: 0 } && EmulatorLocator.StillValid(moved.Process, r.Session), "a swept session validates without a global");
        Check(!EmulatorLocator.Locate(moved.Process, default, allowSweep: false).Found, "and is not found when the sweep is disallowed");

        var noModule = new FakeCollection("gb_ygo_dm_en", gba: false);
        noModule.Process.ModuleBase = 0;
        r = EmulatorLocator.Locate(noModule.Process);
        Check(r.Found && r.Session!.Method == "structural sweep", "with no module base the sweep still locates");

        var relocated = new FakeCollection("gba_ygo_dm5_us", gba: true);
        relocated.Process.ModuleSize = 0x300000;
        r = EmulatorLocator.Locate(relocated.Process);
        Check(r.Found && r.Session!.Method == "structural sweep", "an RVA outside the mapped image is never read; the sweep takes over");

        // A decoy core name in unrelated memory must not win or break the sweep.
        var decoy = new FakeCollection("gba_ygo_dm5_us", gba: true);
        decoy.Process.PutU64(FakeCollection.Module + GameFacts.OfflineDocumentRva, 0);
        decoy.Process.PutU64(FakeCollection.Module + GameFacts.OnlineDocumentRva, 0);
        decoy.Process.Map(0x0000_0100_0000_0000, 0x2000);
        decoy.Process.PutBytes(0x0000_0100_0000_0008, Encoding.ASCII.GetBytes("mgba"));
        decoy.Process.PutBytes(0x0000_0100_0000_0800, Encoding.ASCII.GetBytes("mgba"));
        r = EmulatorLocator.Locate(decoy.Process);
        Check(r.Found && (ulong)r.Session!.Emulator == FakeCollection.Emulator, "decoy core names are not mistaken for the emulator");

        // An unreadable page elsewhere must not hide the real object.
        var holed = new FakeCollection("gb_ygo_dm_en", gba: false);
        holed.Process.PutU64(FakeCollection.Module + GameFacts.OfflineDocumentRva, 0);
        holed.Process.PutU64(FakeCollection.Module + GameFacts.OnlineDocumentRva, 0);
        holed.Process.Map(0x0000_0050_0000_0000, 0x4000);
        holed.Process.BadPages.Add(0x0000_0050_0000_1000);
        r = EmulatorLocator.Locate(holed.Process);
        Check(r.Found, "an unreadable page elsewhere does not stop the sweep");

        var empty = new FakeProcess();
        empty.Map(0x10000, 0x4000);
        r = EmulatorLocator.Locate(empty);
        Check(!r.Found && r.Status == LocateStatus.NotFound, "an unrelated process is 'not found'");

        using var cts = new CancellationTokenSource();
        cts.Cancel();
        bool cancelled = false;
        try { EmulatorLocator.Locate(moved.Process, cts.Token); }
        catch (OperationCanceledException) { cancelled = true; }
        Check(cancelled, "a cancelled sweep stops");

        // StillValid notices every way the session can go stale.
        void Stale(string what, Action<FakeProcess> change)
        {
            var c = new FakeCollection("gba_ygo_dm5_us", gba: true);
            var located = EmulatorLocator.Locate(c.Process).Session!;
            change(c.Process);
            Check(!EmulatorLocator.StillValid(c.Process, located), what);
        }

        Stale("quitting to the selector (emulator pointer cleared) invalidates the session", p => p.PutU64(FakeCollection.OfflineCtx, 0));
        Stale("a different ROM id invalidates the session", p => p.PutAscii(FakeCollection.RomIdText, "gba_ygo_dm6_jp"));
        Stale("a reallocated EWRAM invalidates the session", p => p.PutU64(FakeCollection.GbaBoard + MgbaLayout.BoardEwramOffset, FakeCollection.Iwram));
        Stale("a replaced document invalidates the session", p => p.PutU64(FakeCollection.Module + GameFacts.OfflineDocumentRva, FakeCollection.OnlineDoc));
        Stale("a new emulator object invalidates the session", p => p.PutU64(FakeCollection.OfflineCtx, FakeCollection.Emulator + 8));

        var gbStale = new FakeCollection("gb_ygo_dm_en", gba: false);
        var gbSession = EmulatorLocator.Locate(gbStale.Process).Session!;
        gbStale.Process.PutU64(FakeCollection.Gb + SameBoyLayout.RamPointerOffset, FakeCollection.GbRom);
        Check(!EmulatorLocator.StillValid(gbStale.Process, gbSession), "a reallocated Game Boy RAM block invalidates the session");
    }

    // ------------------------------------------------------------------------------------------
    private static void GuestBusTranslation()
    {
        Group("Guest bus");

        var dmg = new FakeCollection("gb_ygo_dm_en", gba: false);
        var session = EmulatorLocator.Locate(dmg.Process).Session!;
        string? block = null;
        var bus = new LiveGuestBus(dmg.Process, session, () => block);

        Check(bus.TryTranslate(A(0xCAE4), 365, true, out nuint host) && host == H(FakeCollection.GbRam + 0xAE4), "$CAE4 is RAM + 0x0AE4");
        Check(bus.TryTranslate(A(0xD5A1, 1), 1, true, out host) && host == H(FakeCollection.GbRam + 0x15A1), "1:$D5A1 is RAM + 0x15A1");
        Check(bus.TryTranslate(A(0xD5A1), 1, true, out host) && host == H(FakeCollection.GbRam + 0x15A1), "an unbanked $D5A1 is bank 1 on a monochrome machine");
        Check(!bus.TryTranslate(A(0xD000, 2), 1, true, out _), "bank 2 does not exist on a monochrome machine");
        Check(bus.TryTranslate(A(0xFFD9), 2, true, out host) && host == H(FakeCollection.Gb + SameBoyLayout.HramOffset + 0x59), "$FFD9 is inline HRAM");
        Check(!bus.TryTranslate(A(0xFFFF), 1, true, out _), "$FFFF (IE) is not HRAM");
        Check(!bus.TryTranslate(A(0xCFFF), 2, true, out _), "a range straddling $D000 is refused, not clipped");
        Check(!bus.TryTranslate(A(0xA000), 1, false, out _) && !bus.TryTranslate(A(0x0104), 4, false, out _) && !bus.TryTranslate(A(0xFF40), 1, false, out _), "cartridge RAM, ROM and I/O are not mapped");
        Check(!bus.TryTranslate(A(0xC000), 0, false, out _), "a zero-length range is refused");

        Check(bus.WriteValue(A(0xCAE5), 1, 7) && dmg.Process.Read(H(FakeCollection.GbRam + 0xAE5), new byte[1], 1) == 1, "a write lands");
        Check(bus.TryReadValue(A(0xCAE5), 1, out uint v) && v == 7, "and reads back");
        Check(bus.WriteValue(A(0xFFD9), 2, 9999) && bus.TryReadValue(A(0xFFD9), 2, out v) && v == 9999, "HRAM round-trips a word");

        int writes = dmg.Process.Writes;
        block = "read-only mode is on.";
        Check(!bus.WriteValue(A(0xCAE5), 1, 9) && dmg.Process.Writes == writes && bus.LastRefusal == block, "a blocked write touches nothing and records why");
        Check(bus.TryReadValue(A(0xCAE5), 1, out v) && v == 7, "reads still work while writes are blocked");
        block = null;

        var cgb = new FakeCollection("gbc_ygo_dm3_en", gba: false, cgb: true);
        var cgbSession = EmulatorLocator.Locate(cgb.Process).Session!;
        var cgbBus = new LiveGuestBus(cgb.Process, cgbSession, () => null);
        Check(cgbBus.TryTranslate(A(0xD000, 2), 800, true, out host) && host == H(FakeCollection.GbRam + 0x2000), "2:$D000 is RAM + 0x2000 on a Game Boy Color");
        Check(cgbBus.TryTranslate(A(0xD000, 7), 1, true, out host) && host == H(FakeCollection.GbRam + 0x7000), "bank 7 is the last bank");
        cgb.Process.PutBytes(FakeCollection.Gb + SameBoyLayout.CgbRamBankOffset, [5]);
        Check(cgbBus.TryTranslate(A(0xD010), 1, true, out host) && host == H(FakeCollection.GbRam + 0x5010), "an unbanked address follows the game's selected bank");
        cgb.Process.PutBytes(FakeCollection.Gb + SameBoyLayout.CgbRamBankOffset, [0]);
        Check(cgbBus.TryTranslate(A(0xD010), 1, true, out host) && host == H(FakeCollection.GbRam + 0x1010), "bank 0 selects bank 1, as on hardware");
        Eq(LiveGuestBus.RamRegions(cgbSession).Count, 9, "CGB scan regions: WRAM 0, seven banks, HRAM");
        Eq(LiveGuestBus.RamRegions(session).Count, 3, "DMG scan regions: WRAM 0, WRAM 1, HRAM");
        Check(LiveGuestBus.RamRegions(session).All(g => bus.TryTranslate(g.Start, g.Length, true, out _)), "every DMG scan region translates");
        Check(LiveGuestBus.RamRegions(cgbSession).All(g => cgbBus.TryTranslate(g.Start, g.Length, true, out _)), "every CGB scan region translates");

        var gba = new FakeCollection("gba_ygo_dm5_us", gba: true);
        var gbaSession = EmulatorLocator.Locate(gba.Process).Session!;
        var gbaBus = new LiveGuestBus(gba.Process, gbaSession, () => null);
        Check(gbaBus.TryTranslate(A(0x02011C2C), 4, true, out host) && host == H(FakeCollection.Ewram + 0x11C2C), "EWRAM translates");
        Check(gbaBus.TryTranslate(A(0x03007FFC), 4, true, out host) && host == H(FakeCollection.Iwram + 0x7FFC), "the last IWRAM word translates");
        Check(!gbaBus.TryTranslate(A(0x03007FFE), 4, true, out _) && !gbaBus.TryTranslate(A(0x0203FFFF), 2, true, out _), "ranges past the end of a region are refused");
        Check(gbaBus.TryTranslate(A(0x080000A0), 16, false, out host) && host == H(FakeCollection.GbaRom + 0xA0), "the cartridge is readable");
        Check(!gbaBus.TryTranslate(A(0x080000A0), 16, true, out _) && !gbaBus.Write(A(0x080000A0), [0]), "and never writable");
        Check(!gbaBus.TryTranslate(A(0x04000130), 2, false, out _) && !gbaBus.TryTranslate(A(0x0E000000), 1, false, out _), "I/O and cartridge save memory are not mapped");
        Eq(LiveGuestBus.RamRegions(gbaSession).Sum(g => g.Length), 0x48000, "GBA scan regions total 288 KiB");

        // The whole profile path over a located process: a card edit lands in host EWRAM.
        var eds = Profile("gba_ygo_dm5_us");
        Check(CardStore.SetCopies(gbaBus, eds, [(0, 7)]).Ok, "EDS card edit through the live bus");
        var raw = new byte[2];
        gba.Process.Read(H(FakeCollection.Ewram + 0x11C2C), raw, 2);
        Eq(BinaryPrimitives.ReadUInt16LittleEndian(raw), (ushort)7, "the count is in host memory where the layout says");
        Check(gbaBus.TryReadValue(A(0x02013D8E), 2, out uint sum) && sum == (ushort)(0x10000 - 14), "and the checksum covers the count and the total");
    }

    // ------------------------------------------------------------------------------------------
    private static void Scanner()
    {
        Group("Guest scanner");
        var bus = new FakeBus(Platform.GameBoyAdvance);
        bus.Map(A(0x02000000), 0x400);
        bus.Map(A(0x03000000), 0x100);
        GuestRegion[] regions = [new("EWRAM", A(0x02000000), 0x400, true), new("IWRAM", A(0x03000000), 0x100, true)];
        bus.WriteValue(A(0x02000120), 2, 8000);
        bus.WriteValue(A(0x03000040), 2, 8000);
        bus.WriteValue(A(0x02000201), 2, 8000);   // unaligned: ARM code would not keep a word here

        var scan = new GuestScanner();
        Check(!scan.Next(bus, ScanFilter.Changed, 0), "narrowing before a scan does nothing");
        scan.First(bus, regions, 2, 8000);
        Eq(scan.Count, 2, "two aligned cells hold 8000");
        Check(scan.Hits(10).Select(h => h.Address).SequenceEqual([A(0x02000120), A(0x03000040)]), "hits are in address order across regions");

        bus.WriteValue(A(0x02000120), 2, 7500);
        scan.Next(bus, ScanFilter.Decreased, 0);
        Eq(scan.Count, 1, "one decreased");
        var hit = scan.Hits(10)[0];
        Check(hit.Address == A(0x02000120) && hit.Previous == 8000 && hit.Current == 7500, "the hit carries previous and current values");
        scan.Next(bus, ScanFilter.Unchanged, 0);
        Eq(scan.Count, 1, "it is unchanged on the next pass");
        scan.Next(bus, ScanFilter.Exact, 7500);
        Eq(scan.Count, 1, "and equal to 7500");
        scan.Next(bus, ScanFilter.Increased, 0);
        Eq(scan.Count, 0, "nothing increased");

        scan.First(bus, regions, 2, null);
        Eq(scan.Count, (0x400 + 0x100) / 2, "an unknown-value scan takes every aligned cell");
        bus.WriteValue(A(0x03000040), 2, 9000);
        scan.Next(bus, ScanFilter.Changed, 0);
        Check(scan.Count == 1 && scan.Hits(5)[0].Address == A(0x03000040), "changed isolates the cell that moved");

        scan.First(bus, regions, 1, 0x40);
        Check(scan.Count >= 1 && scan.Width == 1, "byte-wide scans work");
        scan.First(bus, regions, 4, 7500);
        Eq(scan.Count, 1, "a 32-bit scan sees the word with zero above it");
        Check(!scan.First(bus, regions, 3, 0), "a three-byte width is refused");
        scan.Reset();
        Check(scan.Count == 0 && !scan.HasBaseline, "reset clears the scan");

        // Game Boy: every offset is a candidate, because 16-bit values sit at odd addresses.
        var gb = new FakeBus(Platform.GameBoy);
        gb.Map(A(0xC000), 0x1000);
        gb.Map(A(0xFF80), 0x7F);
        GuestRegion[] gbRegions = [new("WRAM 0", A(0xC000), 0x1000, true), new("HRAM", A(0xFF80), 0x7F, true)];
        gb.WriteValue(A(0xC5C7), 2, 8000);
        gb.WriteValue(A(0xFFD9), 2, 8000);
        scan.First(gb, gbRegions, 2, 8000);
        Check(scan.Hits(10).Select(h => h.Address).SequenceEqual([A(0xC5C7), A(0xFFD9)]), "odd-address words are found on the Game Boy, in both regions");
        gb.WriteValue(A(0xFFD9), 2, 100);
        scan.Next(gb, ScanFilter.Unchanged, 0);
        Check(scan.Count == 1 && scan.Hits(1)[0].Address == A(0xC5C7), "narrowing reads each region separately");
        Eq(GuestScanner.StepFor(Platform.GameBoy, 4), 1, "Game Boy step is 1");
        Eq(GuestScanner.StepFor(Platform.GameBoyAdvance, 4), 2, "GBA step is 2");
        Eq(GuestScanner.StepFor(Platform.GameBoyAdvance, 1), 1, "byte scans step by 1 everywhere");
    }

    // ------------------------------------------------------------------------------------------
    private static void ViewModels()
    {
        Group("View-models");

        // Values.
        var host = new FakeHost
        {
            Bus = BusFor(Platform.GameBoyAdvance),
            Session = FakeHost.DummySession("gba_ygo_dm7_us"),
            Profile = Profile("gba_ygo_dm7_us"),
        };
        var bus = (FakeBus)host.Bus;
        var game = new GameViewModel(host);
        game.OnSessionChanged();
        Eq(game.Values.Count, host.Profile.Values.Length, "one row per value");
        Check(game.HasValues && !game.HasNothing && game.Summary.Contains("Sacred Cards"), "summary names the game");

        var capacity = game.Values.First(v => v.Field.Key == "deck_capacity");
        Eq(capacity.CurrentText, "0", "current value shown");
        capacity.EditText = "1600";
        capacity.ApplyCommand.Execute(null);
        Check(bus.TryReadValue(A(0x02020C3C), 2, out uint v) && v == 1600 && capacity.CurrentText == "1,600", "Write applies the typed value");
        capacity.EditText = "garbage";
        capacity.ApplyCommand.Execute(null);
        Check(host.LastStatus.Contains("not a number") && bus.TryReadValue(A(0x02020C3C), 2, out v) && v == 1600, "a non-number is reported and nothing is written");
        capacity.MaxCommand.Execute(null);
        Check(bus.TryReadValue(A(0x02020C3C), 2, out v) && v == 65534, "the Set button writes the enhancement's own value");

        capacity.EditText = "half";
        bus.WriteValue(A(0x02020C3C), 2, 2000);
        game.OnPolled();
        Check(capacity.EditText == "half" && capacity.CurrentText == "2,000", "a poll refreshes the mirror and leaves the edit box alone");

        var lp = game.Values.First(x => x.Field.Key == "lp_player");
        Check(lp.IsUnverified && lp.EvidenceTag == "[Reported]", "published addresses are tagged");
        Check(Profile("gbc_ygo_dm2_en").Values.Where(x => x.Key.StartsWith("lp_")).All(x => x.Evidence == Evidence.Live)
            && Profile("gbc_ygo_dm2_en").Cards!.Evidence == Evidence.Live, "DM2's trunk and life points carry the live-confirmed tag");
        lp.EditText = "8000";
        lp.Freeze = true;
        Check(bus.TryReadValue(A(0x0202347C), 2, out v) && v == 8000, "freezing pins the typed value at once");
        bus.WriteValue(A(0x0202347C), 2, 6500);
        game.OnPolled();
        Check(bus.TryReadValue(A(0x0202347C), 2, out v) && v == 8000, "a frozen value is restored after the game changes it");
        host.WriteBlockReason = "read-only mode is on.";
        bus.WriteValue(A(0x0202347C), 2, 100);
        int writes = bus.WriteLog.Count;
        game.OnPolled();
        Check(bus.WriteLog.Count == writes && lp.CurrentText == "100", "a freeze does not write while writes are blocked");
        capacity.EditText = "5";
        capacity.ApplyCommand.Execute(null);
        Check(host.LastStatus.Contains("read-only") && bus.WriteLog.Count == writes, "nor does an explicit Write");
        host.WriteBlockReason = null;
        lp.Freeze = false;
        bus.WriteValue(A(0x0202347C), 2, 4000);
        game.OnPolled();
        Check(bus.TryReadValue(A(0x0202347C), 2, out v) && v == 4000, "unfreezing lets the value move");

        var unread = new FakeHost { Bus = new FakeBus(Platform.GameBoyAdvance), Session = host.Session, Profile = host.Profile };
        var blind = new GameViewModel(unread);
        blind.OnSessionChanged();
        var first = blind.Values[0];
        Eq(first.CurrentText, "—", "an unreadable value shows a dash");
        first.Freeze = true;
        Check(!first.Freeze, "and cannot be frozen");

        var none = new FakeHost();
        var empty = new GameViewModel(none);
        empty.OnSessionChanged();
        Check(empty.HasNothing && empty.Summary.Contains("No game"), "no session, no rows");
        none.Session = FakeHost.DummySession("gba_ygo_future_us");
        empty.OnSessionChanged();
        Check(empty.Summary.Contains("not one this trainer knows"), "an unknown ROM says so");

        var dbtHost = new FakeHost { Bus = BusFor(Platform.GameBoyAdvance), Session = FakeHost.DummySession("gba_ygo_dbt_us"), Profile = Profile("gba_ygo_dbt_us") };
        var dbt = new GameViewModel(dbtHost);
        dbt.OnSessionChanged();
        Check(dbt.Flags.Count == 3 && dbt.Flags[0].StateText == "0 of 12 unlocked", "flag rows show their state");
        dbt.Flags[0].UnlockCommand.Execute(null);
        Eq(dbt.Flags[0].StateText, "12 of 12 unlocked", "unlock all updates the row");

        // Cards.
        var cardHost = new FakeHost { Bus = BusFor(Platform.GameBoyAdvance), Session = FakeHost.DummySession("gba_ygo_dm5_us"), Profile = Profile("gba_ygo_dm5_us") };
        var cardBus = (FakeBus)cardHost.Bus;
        var table = cardHost.Profile.Names!;
        var nameBytes = cardBus.Map(A(MgbaLayout.RomBase + (uint)table.RomOffset), table.Stride * table.Count);
        for (int i = 0; i < table.Count; i++) Encoding.ASCII.GetBytes($"Card {i:D3}", nameBytes.AsSpan(i * table.Stride));
        Encoding.ASCII.GetBytes("7 Colored Fish\0", nameBytes.AsSpan(0));
        Encoding.ASCII.GetBytes("Blue-Eyes White Dragon\0", nameBytes.AsSpan(81 * table.Stride));

        var cards = new CardsViewModel(cardHost);
        cards.OnSessionChanged();
        Check(cards.HasStore && cards.Rows.Count == 820 && cards.HasNames && cards.ShowsDeckColumns, "the grid is built with names");
        Eq(cards.Rows[0].Name, "7 Colored Fish", "row 0 is named from the ROM");
        Check(cards.Summary.Contains("0 of 820") && cards.Summary.Contains("checksum verifies"), "summary reports the store's health");

        cards.Rows[81].Copies = 3;
        cards.Rows[0].Copies = 500;
        Check(cards.Rows[81].IsDirty && cards.Rows[0].Copies == ProfileBook.BuiltInMaxCopies, "edits are pending and clamped");
        cardBus.WriteValue(cardHost.Profile.Cards!.AddressOf(5), 2, 2);
        Checksums.Fix(cardBus, cardHost.Profile.Checksums);
        cards.Refresh(discardEdits: false);
        Check(cards.Rows[81].Copies == 3 && cards.Rows[5].Stored == 2 && cards.Rows[5].Copies == 2, "a refresh keeps pending edits and picks up the game's own changes");
        cards.ApplyCommand.Execute(null);
        var stored = CardStore.Read(cardBus, cardHost.Profile.Cards)!;
        Check(stored[81].Copies == 3 && stored[0].Copies == 9 && !cards.Rows[81].IsDirty, "Write commits the edited rows");
        Check(Checksums.Verify(cardBus, cardHost.Profile.Checksums[0]) == true, "and leaves the checksum valid");

        cards.Filter = "blue-eyes";
        Eq(cards.View.Cast<object>().Count(), 1, "the filter matches by name, case-insensitively");
        cards.BulkCopies = "2";
        cards.SetShownCommand.Execute(null);
        stored = CardStore.Read(cardBus, cardHost.Profile.Cards)!;
        Check(stored[81].Copies == 2 && stored[0].Copies == 9, "set-the-filtered-rows touches only what is shown");
        cards.Filter = "";
        cards.OwnedOnly = true;
        Eq(cards.View.Cast<object>().Count(), 3, "owned-only shows the three owned cards");
        cards.OwnedOnly = false;
        cards.BulkCopies = "1";
        cards.SetAllCommand.Execute(null);
        Check(CardStore.Read(cardBus, cardHost.Profile.Cards)!.All(c => c.Copies == 1), "set-every-entry reaches all 820");
        cards.BulkCopies = "many";
        cards.SetAllCommand.Execute(null);
        Check(cardHost.LastStatus.Contains("not a number"), "a non-numeric copy count is reported");

        cardHost.WriteBlockReason = "an online session is running, and the trainer never writes during netplay.";
        cards.BulkCopies = "5";
        int cardWrites = cardBus.WriteLog.Count;
        cards.SetAllCommand.Execute(null);
        Check(cardBus.WriteLog.Count == cardWrites && cardHost.LastStatus.Contains("netplay"), "nothing is written during online play");
        cardHost.WriteBlockReason = null;

        var noCards = new FakeHost { Bus = BusFor(Platform.GameBoyAdvance), Session = FakeHost.DummySession("gba_ygo_dbt_us"), Profile = Profile("gba_ygo_dbt_us") };
        var noGrid = new CardsViewModel(noCards);
        noGrid.OnSessionChanged();
        Check(!noGrid.HasStore && noGrid.HasNoStore && noGrid.Rows.Count == 0, "a game without a trunk has no grid");

        var dm1Host = new FakeHost { Bus = BusFor(Platform.GameBoy), Session = FakeHost.DummySession("gb_ygo_dm_en"), Profile = Profile("gb_ygo_dm_en") };
        var dm1 = new CardsViewModel(dm1Host);
        dm1.OnSessionChanged();
        Check(dm1.Rows.Count == 365 && dm1.Rows[0].Number == 1 && dm1.Rows[0].Name == "Card 1" && !dm1.HasNames, "Duel Monsters rows are numbered from 1 and fall back to numbers for names");

        // Scanner and pins.
        string pinFile = Path.Combine(Path.GetTempPath(), $"ygo-formatcheck-{Guid.NewGuid():N}.json");
        try
        {
            var scanHost = new FakeHost { Bus = BusFor(Platform.GameBoyAdvance), Session = FakeHost.DummySession("gba_ygo_dm5_us"), Profile = Profile("gba_ygo_dm5_us") };
            var scanBus = (FakeBus)scanHost.Bus;
            scanBus.WriteValue(A(0x020192E4), 2, 8000);
            scanBus.WriteValue(A(0x0201A048), 2, 8000);
            var scanner = new ScannerViewModel(scanHost, pinFile);
            scanner.OnSessionChanged();

            scanner.ValueText = "8000";
            scanner.NewScanCommand.Execute(null);
            Check(scanner.CandidateCount == 2 && scanner.Hits.Count == 2 && scanner.ResultText.Contains("2 candidates"), "a duel-start scan for 8000 finds both life-point cells");
            scanBus.WriteValue(A(0x0201A048), 2, 7200);
            scanner.DecreasedCommand.Execute(null);
            Check(scanner.Hits.Count == 1 && scanner.Hits[0].AddressText == "0x0201A048", "narrowing isolates the one that fell");

            scanner.SelectedHit = scanner.Hits[0];
            scanner.PinLabelText = "Opponent LP";
            scanner.PinSelectedCommand.Execute(null);
            Check(scanner.Pins.Count == 1 && scanner.Pins[0].Label == "Opponent LP" && scanner.Pins[0].CurrentText == "7,200", "the hit pins with its label and value");
            scanner.PinSelectedCommand.Execute(null);
            Eq(scanner.Pins.Count, 1, "the same address is not pinned twice");

            scanner.PinAddressText = "0x020192E4";
            scanner.PinLabelText = "My LP";
            scanner.AddPinCommand.Execute(null);
            Eq(scanner.Pins.Count, 2, "an address can be pinned by typing it");
            scanner.PinAddressText = "nonsense";
            scanner.AddPinCommand.Execute(null);
            Check(scanner.Pins.Count == 2 && scanHost.LastStatus.Contains("not a guest address"), "a bad address is reported");

            var pin = scanner.Pins[0];
            pin.EditText = "1";
            pin.ApplyCommand.Execute(null);
            Check(scanBus.TryReadValue(A(0x0201A048), 2, out uint lpNow) && lpNow == 1, "a pin writes");
            pin.Freeze = true;
            scanBus.WriteValue(A(0x0201A048), 2, 5000);
            scanner.OnPolled();
            Check(scanBus.TryReadValue(A(0x0201A048), 2, out lpNow) && lpNow == 1, "a frozen pin is restored on the next poll");
            pin.EditText = "99999999";
            pin.ApplyCommand.Execute(null);
            Check(scanBus.TryReadValue(A(0x0201A048), 2, out lpNow) && lpNow == 65535, "a pin clamps to its width");

            // Pins are per ROM and survive a round trip through the file.
            scanHost.Session = FakeHost.DummySession("gba_ygo_dm7_us");
            scanner.OnSessionChanged();
            Check(scanner.Pins.Count == 0 && scanner.CandidateCount == 0, "another ROM starts with no pins and no scan");
            scanHost.Session = FakeHost.DummySession("gba_ygo_dm5_us");
            scanner.OnSessionChanged();
            Check(scanner.Pins.Count == 2 && scanner.Pins.Any(p => p.Label == "My LP" && p.Address == A(0x020192E4) && p.Width == 2), "the first ROM's pins come back");

            scanner.RemovePinCommand.Execute(scanner.Pins[0]);
            var reopened = new ScannerViewModel(scanHost, pinFile);
            reopened.OnSessionChanged();
            Eq(reopened.Pins.Count, 1, "a removed pin stays removed in a new instance");

            File.WriteAllText(pinFile, "{ this is not json");
            var damaged = new ScannerViewModel(scanHost, pinFile);
            damaged.OnSessionChanged();
            Eq(damaged.Pins.Count, 0, "a damaged pin file costs the pins, not the session");

            scanHost.Session = null;
            scanHost.Bus = null;
            scanner.OnSessionChanged();
            scanner.NewScanCommand.Execute(null);
            Check(scanHost.LastStatus.Contains("No game"), "scanning with nothing located is reported");
            Check(scanner.AddPin("x", A(0x02000000), 2) is null, "and nothing can be pinned");
        }
        finally
        {
            File.Delete(pinFile);
        }

        // Reference.
        var reference = new ReferenceViewModel();
        Eq(reference.Coverage.Count, ProfileBook.All.Count, "one coverage row per profile");
        Check(reference.Coverage.Any(c => c.Title.Contains("Eternal Duelist Soul") && c.Collection.Contains("820") && c.Collection.Contains("[Live]")), "coverage shows EDS's live-confirmed trunk");
        Check(reference.Addresses.Any(a => a.Address == "0x02013D8E" && a.What.Contains("checksum")), "the address table lists checksum words");
        Check(reference.Addresses.Any(a => a.Address == "2:$D000"), "banked addresses are shown with their bank");
        Check(reference.Coverage.First(c => c.Title == "Monster Capsule GB").Values.Contains("P Capsule slots") && !reference.Coverage.Any(c => c.Values.Contains("slot 2")), "numbered runs are listed once in the coverage table");
        Check(reference.Controls.Count >= 8 && reference.Tips.Count >= 5 && reference.EvidenceLegend.Count == 4, "controls, tips and the evidence legend are present");
    }

    // ------------------------------------------------------------------------------------------
    private static void WindowSmokeTest()
    {
        Group("XAML smoke test");
        try
        {
            var app = new YuGiOhEarlyDaysCollectionTrainer.App();
            app.InitializeComponent();
            var window = new YuGiOhEarlyDaysCollectionTrainer.MainWindow();
            Check(window.DataContext is MainViewModel, "the real window constructs and binds its view-model");
            if (window.DataContext is MainViewModel vm)
            {
                Check(!vm.IsAttached && !vm.IsLocated && vm.WriteBlockReason is not null, "a fresh shell is detached and blocks writes");
                Check(vm.Reference.Coverage.Count > 0 && vm.Cards.HasNoStore && vm.Game.HasNothing, "tabs start empty but populated with reference data");
            }
            window.Close();
        }
        catch (Exception ex)
        {
            Check(false, $"window construction threw {ex.GetType().Name}: {ex.Message}");
        }
    }

    // ------------------------------------------------------------------------------------------
    private static string? FindInstall()
    {
        // YGO_EDC_DIR=none forces the no-game path, to measure what the harness covers without an install.
        if (string.Equals(Environment.GetEnvironmentVariable("YGO_EDC_DIR"), "none", StringComparison.OrdinalIgnoreCase)) return null;
        var candidates = new List<string?>
        {
            Environment.GetEnvironmentVariable("YGO_EDC_DIR"),
            @"C:\Program Files (x86)\Steam\steamapps\common\Yu-Gi-Oh! Early Days Collection",
            @"C:\Program Files\Steam\steamapps\common\Yu-Gi-Oh! Early Days Collection",
        };
        return candidates.FirstOrDefault(d => !string.IsNullOrEmpty(d) && File.Exists(Path.Combine(d, GameFacts.ExecutableName)));
    }

    private sealed class PeFile
    {
        public readonly byte[] Data;
        public readonly uint TimeDateStamp, SizeOfImage;
        public readonly ulong ImageBase;
        public readonly List<(string Name, uint Va, uint VSize, uint Raw, uint RawSize, uint Flags)> Sections = [];

        public PeFile(byte[] data)
        {
            Data = data;
            int pe = BinaryPrimitives.ReadInt32LittleEndian(data.AsSpan(0x3C));
            int count = BinaryPrimitives.ReadUInt16LittleEndian(data.AsSpan(pe + 6));
            TimeDateStamp = BinaryPrimitives.ReadUInt32LittleEndian(data.AsSpan(pe + 8));
            int optional = BinaryPrimitives.ReadUInt16LittleEndian(data.AsSpan(pe + 20));
            ImageBase = BinaryPrimitives.ReadUInt64LittleEndian(data.AsSpan(pe + 24 + 24));
            SizeOfImage = BinaryPrimitives.ReadUInt32LittleEndian(data.AsSpan(pe + 24 + 56));
            int table = pe + 24 + optional;
            for (int i = 0; i < count; i++)
            {
                var s = data.AsSpan(table + i * 40, 40);
                Sections.Add((Encoding.ASCII.GetString(s[..8]).TrimEnd('\0'),
                    BinaryPrimitives.ReadUInt32LittleEndian(s[12..]), BinaryPrimitives.ReadUInt32LittleEndian(s[8..]),
                    BinaryPrimitives.ReadUInt32LittleEndian(s[20..]), BinaryPrimitives.ReadUInt32LittleEndian(s[16..]),
                    BinaryPrimitives.ReadUInt32LittleEndian(s[36..])));
            }
        }

        public int? Offset(uint rva)
        {
            foreach (var s in Sections)
                if (rva >= s.Va && rva < s.Va + s.RawSize) return (int)(rva - s.Va + s.Raw);
            return null;
        }

        public string? SectionOf(uint rva) => Sections.FirstOrDefault(s => rva >= s.Va && rva < s.Va + Math.Max(s.VSize, s.RawSize)).Name;

        public string? CString(ulong va)
        {
            if (va < ImageBase || Offset((uint)(va - ImageBase)) is not { } o) return null;
            int end = Array.IndexOf(Data, (byte)0, o);
            return end < 0 || end - o > 64 ? null : Encoding.ASCII.GetString(Data, o, end - o);
        }
    }

    private static void InstalledGame()
    {
        Group("Installed game");
        string? dir = FindInstall();
        if (dir is null)
        {
            Console.WriteLine("  (skipped: Yu-Gi-Oh! Early Days Collection is not installed; set YGO_EDC_DIR to point at it)");
            return;
        }

        var exeBytes = File.ReadAllBytes(Path.Combine(dir, GameFacts.ExecutableName));
        var pe = new PeFile(exeBytes);
        bool known = pe.TimeDateStamp == GameFacts.KnownTimeDateStamp;
        if (!known)
        {
            Console.WriteLine($"  (note: installed build has PE timestamp 0x{pe.TimeDateStamp:X8}, not the 0x{GameFacts.KnownTimeDateStamp:X8} this trainer was built against — build-specific checks skipped)");
        }
        else
        {
            Eq((long)exeBytes.Length, GameFacts.KnownFileSize, "executable size");
            Eq(pe.SizeOfImage, GameFacts.KnownSizeOfImage, "SizeOfImage");
            Eq(Convert.ToHexString(SHA256.HashData(exeBytes)).ToLowerInvariant(), GameFacts.KnownSha256, "executable SHA-256");
            Eq(pe.SectionOf(GameFacts.OfflineDocumentRva), ".data", "the offline document global is in .data");
            Eq(pe.SectionOf(GameFacts.OnlineDocumentRva), ".data", "the online document global is in .data");

            // The engine's own ROM table: 24-byte entries of (id pointer, hook table pointer, hook count).
            const uint TableRva = 0x249E60;
            var ids = new List<string>();
            int at = pe.Offset(TableRva)!.Value;
            for (int i = 0; i < 200; i++)
            {
                string? id = pe.CString(BinaryPrimitives.ReadUInt64LittleEndian(exeBytes.AsSpan(at + i * 24)));
                if (id is null || !id.Contains("_ygo_")) break;
                ids.Add(id);
            }
            Eq(ids.Count, 77, "the executable's ROM table has 77 entries");
            Check(ids.OrderBy(x => x).SequenceEqual(RomCatalog.KnownIds.OrderBy(x => x)), "and it is exactly the catalogue");

            // Every address taken from a handler must occur as an immediate in the handler region.
            byte[] region = exeBytes.AsSpan(pe.Offset(0x18000)!.Value, 0x20200 - 0x18000).ToArray();
            bool Has(uint value)
            {
                var needle = new byte[4];
                BinaryPrimitives.WriteUInt32LittleEndian(needle, value);
                return region.AsSpan().IndexOf(needle) >= 0;
            }

            foreach (var p in ProfileBook.All)
            {
                string who = $"{p.Family.Key}/{string.Join('+', p.Regions)}";
                if (p.Cards is { } c)
                {
                    // Handlers index either from the first entry or from one below it (ids counted from 1).
                    Check(Has(c.Base.Address) || Has(c.Base.Address - 1), $"{who}: card base 0x{c.Base.Address:X} (or the address below it) is an immediate in the enhancement handlers");
                    if (c.TotalWord is { } t) Check(Has(t.Address), $"{who}: total word 0x{t.Address:X} is in the handlers");
                }
                foreach (var b in p.Checksums)
                {
                    Check(Has(b.Store.Address), $"{who}: checksum word 0x{b.Store.Address:X} is in the handlers");
                    if (b.Start.Address != MgbaLayout.EwramBase) Check(Has(b.Start.Address), $"{who}: block start 0x{b.Start.Address:X} is in the handlers");
                }
                foreach (var v in p.Values.Where(v => v.Evidence is Evidence.Handler or Evidence.SaveTable && !v.Key.StartsWith("evolve_capsule_") || v.Key == "evolve_capsule_1"))
                    Check(Has(v.Address.Address), $"{who}: {v.Key} at 0x{v.Address.Address:X} is in the handlers");
            }
            foreach (uint words in new uint[] { 4278, 4330, 4334, 9204 })
                Check(Has(words), $"checksum length {words} words is in the handlers");
            foreach (uint count in new uint[] { 820, 928, 1082, 1139, 1000 })
                Check(Has(count), $"record count {count} is in the handlers");
            Check(Has(0xF81F), "7 Trials' keep-mask 0xF81F is in the handlers");
            Check(Has(0xFF70), "the SVBK bank-select register $FF70 is in the handlers");
        }

        string piePath = Path.Combine(dir, GameFacts.ArchiveName);
        if (!File.Exists(piePath))
        {
            Console.WriteLine("  (assets.pie not found beside the executable — archive checks skipped)");
            return;
        }

        using var pie = PieArchive.Open(piePath);
        byte[] Bytes(string name, int limit = int.MaxValue)
        {
            var entry = pie.GetEntry(name) ?? throw new FileNotFoundException(name);
            using var s = entry.Open();
            var buffer = new byte[(int)Math.Min(entry.Length, limit)];
            s.ReadExactly(buffer);
            return buffer;
        }

        var roms = pie.Entries.Where(e => e.FullName.StartsWith("roms/") && (e.FullName.EndsWith(".gb") || e.FullName.EndsWith(".gbc") || e.FullName.EndsWith(".gba"))).ToList();
        Eq(roms.Count, 71, "the archive holds 71 cartridge images");
        Check(RomCatalog.KnownIds.Count(id => roms.Any(e => Path.GetFileNameWithoutExtension(e.Name) == id)) == 71
            && RomCatalog.KnownIds.Where(id => !roms.Any(e => Path.GetFileNameWithoutExtension(e.Name) == id))
                .All(id => id is "gb_ygo_dm2_jp" or "gb_ygo_mcgb_jp" || id.Contains("_ddm_online_") || id.Contains("_wct_2004_online_")),
            "the six ids without an image of their own are the two monochrome-mode entries and the DDM / WCT 2004 netplay builds");
        Check(roms.All(e => RomCatalog.TryParse(Path.GetFileNameWithoutExtension(e.Name), out _)), "every image is named after a catalogue ROM id");

        foreach (var (file, title, code) in new[]
        {
            ("roms/gba_ygo_dm5_us.gba", "YU-GI-OH!EDS", "AY5E"), ("roms/gba_ygo_dm5_jp.gba", "KCEJDM5EX1", "AY5J"),
            ("roms/gba_ygo_dm7_us.gba", "YUGIOH DM7", "AY7E"), ("roms/gba_ygo_dm8_eu.gba", "YUGIOH DM8", "AY8P"),
            ("roms/gba_ygo_dmi_we_us.gba", "YUGIOHWWE", "AYWE"), ("roms/gba_ygo_wct_2004_us.gba", "YWCT2004USA", "BYWE"),
            ("roms/gba_ygo_dmi2_us.gba", "YWCT2005USA", "BY7E"), ("roms/gba_ygo_ddm_us.gba", "YU-GI-OH DDM", "AYDE"),
            ("roms/gba_ygo_dbt_us.gba", "YUGIOU DBT", "BYDE"), ("roms/gba_ygo_dm6_jp.gba", "KCEJDM6EX2", "AY6J"),
        })
        {
            var head = Bytes(file, 0xC0);
            string t = Encoding.ASCII.GetString(head, MgbaLayout.HeaderTitleOffset, 12).TrimEnd('\0');
            string c = Encoding.ASCII.GetString(head, MgbaLayout.HeaderCodeOffset, 4);
            Check(t == title && c == code && head[MgbaLayout.HeaderFixedOffset] == MgbaLayout.HeaderFixedValue, $"{file}: header reads {title} / {code}");
        }

        foreach (var file in new[] { "roms/gb_ygo_dm_en.gb", "roms/gbc_ygo_dm2_en.gbc", "roms/gbc_ygo_dm3_en.gbc", "roms/gbc_ygo_dm4_kaiba_jp.gbc", "roms/gbc_ygo_mcgb_en.gbc" })
        {
            var head = Bytes(file, 0x150);
            Check(head.AsSpan(SameBoyLayout.CartridgeLogoOffset, 4).SequenceEqual(SameBoyLayout.CartridgeLogoPrefix), $"{file}: carries the cartridge logo");
        }

        // The Eternal Duelist Soul's name table, where the profile says it is.
        var eds = Bytes("roms/gba_ygo_dm5_us.gba");
        var table = Profile("gba_ygo_dm5_us").Names!;
        var names = CardNames.Decode(eds.AsSpan(table.RomOffset, table.Stride * table.Count), table);
        Check(names is { Length: 820 }, "EDS: the ROM's name table decodes to 820 names");
        if (names is not null)
        {
            Check(names[0] == "7 Colored Fish" && names[1] == "7 Completed" && names[2] == "Acid Crawler", "EDS: entries 0–2 are the three cards seen in Deck Edit");
            Check(names.Contains("Blue-Eyes White Dragon") && names.Contains("Dark Magician") && names.Contains("Exodia the Forbidden One"), "EDS: the table contains the cards one expects");
            int ordered = names.Take(813).Zip(names.Skip(1)).Count(pair => string.Compare(pair.First, pair.Second, StringComparison.OrdinalIgnoreCase) <= 0);
            Check(ordered >= 805, $"EDS: the first 813 names are in the game's alphabetical trunk order ({ordered} of 812 adjacent pairs agree with a plain sort)");
            Check(names[^1] == "Insect Monster Token" && names[^2] == "The Winged Dragon of Ra", "EDS: seven special cards are appended after the alphabetical run");
        }

        // The Game Boy titles list their saved variables in a table the load routine walks.
        static List<(int Address, int Length)> SaveTable(byte[] rom, int offset)
        {
            var list = new List<(int, int)>();
            for (int o = offset; ; o += 3)
            {
                int address = rom[o] | rom[o + 1] << 8;
                if (address == 0 || list.Count > 64) break;
                list.Add((address, rom[o + 2]));
            }
            return list;
        }

        var dm2 = SaveTable(Bytes("roms/gbc_ygo_dm2_en.gbc"), 0x10CE2);
        Check(dm2.Contains((0xD8C5, 0x50)), "DM2 save table: the 40-card deck at $D8C5");
        Check(dm2.Contains((0xD5A0, 0xC8)) && dm2.Where(e => e.Address is >= 0xD5A0 and < 0xD870).Sum(e => e.Length) == 720, "DM2 save table: 720 trunk bytes from $D5A0");
        Check(dm2.Count > 0 && dm2[^1] == (0xFFD9, 2), "DM2 save table: deck capacity is the last entry, $FFD9 for two bytes");

        var dm1 = SaveTable(Bytes("roms/gb_ygo_dm_en.gb"), 0x106DD);
        Check(dm1.Contains((0xCC5B, 0x50)), "DM1 save table: the 40-card deck at $CC5B");
        Check(dm1.Contains((0xCAE4, 0xFF)) && dm1.Contains((0xCBE3, 0x6E)), "DM1 save table: 365 trunk bytes from $CAE4");

        string lua = Encoding.UTF8.GetString(Bytes("ui/games/enhancements.lua"));
        Check(ProfileBook.BuiltIn.All(b => lua.Contains($"'{b.Id}'")), "every listed built-in enhancement is in the collection's own menu script");
    }

    // ------------------------------------------------------------------------------------------
    private static void LiveGame()
    {
        Group("Live game (read-only)");
        var process = System.Diagnostics.Process.GetProcessesByName(GameFacts.ProcessName).FirstOrDefault();
        if (process is null)
        {
            Console.WriteLine("  (skipped: the collection is not running)");
            return;
        }

        ProcessMemory memory;
        nuint moduleBase;
        uint moduleSize;
        try
        {
            moduleBase = (nuint)(nint)process.MainModule!.BaseAddress;
            moduleSize = (uint)process.MainModule.ModuleMemorySize;
            memory = ProcessMemory.Open(process.Id);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"  (skipped: could not open the process — {ex.Message})");
            return;
        }

        using (memory)
        {
            var source = new ProcessMemorySource(memory, moduleBase, moduleSize);
            var watch = System.Diagnostics.Stopwatch.StartNew();
            var result = EmulatorLocator.Locate(source, default, allowSweep: false);
            watch.Stop();
            Console.WriteLine($"  locate via globals: {result.Status} in {watch.Elapsed.TotalMilliseconds:F1} ms — {result.Detail}");
            if (result.Status == LocateStatus.NoGameLoaded)
            {
                Check(true, "the idle collection is recognised");
                return;
            }
            Check(result.Found, "the running game is located through the engine globals");
            if (result.Session is not { } session) return;

            Console.WriteLine($"  {session.RomId} on {session.Kind}, cartridge \"{session.CartridgeTitle}\", online={session.Online}");
            Check(session.Rom is not null, "its ROM id is in the catalogue");
            Check(EmulatorLocator.StillValid(source, session), "the session validates");

            watch.Restart();
            var swept = EmulatorLocator.Locate(new ProcessMemorySource(memory, 0, 0));
            watch.Stop();
            Console.WriteLine($"  locate via sweep:   {swept.Status} in {watch.Elapsed.TotalMilliseconds:F0} ms");
            Check(swept.Found && swept.Session!.Emulator == session.Emulator && swept.Session.Ram == session.Ram, "the structural sweep finds the same emulator");

            var bus = new LiveGuestBus(source, session, () => "the harness never writes.");
            var profile = session.Rom is null ? null : ProfileBook.Find(session.Rom);
            if (profile?.Cards is { } cards)
            {
                var counts = CardStore.Read(bus, cards);
                Check(counts is not null, "the card store is readable");
                bool ready = CardStore.LooksInitialised(bus, profile, out string reason);
                Console.WriteLine(ready
                    ? $"  trunk: {counts!.Count(c => c.Copies > 0)} of {cards.Count} owned, {counts!.Sum(c => c.Copies)} copies; in deck {counts!.Sum(c => c.InDeck)}"
                    : $"  trunk not initialised: {reason}");
                foreach (var b in profile.Checksums)
                    Console.WriteLine($"  {b.Name} checksum verifies: {Checksums.Verify(bus, b)}");
                if (profile.Names is { } table)
                {
                    var names = CardNames.Load(bus, table);
                    Check(names is not null && names.Length == cards.Count, "card names load from the ROM in memory");
                    if (names is not null) Console.WriteLine($"  names: {names[0]}, {names[1]}, {names[2]} …");
                }
            }
            if (profile is not null)
            {
                foreach (var v in profile.Values)
                    Console.WriteLine($"  {v.Name,-28} {v.Address,-12} = {(ValueOps.TryRead(bus, v, out uint value) ? value.ToString() : "unreadable")}  {EvidenceText.Tag(v.Evidence)}");
            }
            Check(!bus.WriteValue(new GuestAddress(session.Platform == Platform.GameBoy ? 0xC000u : MgbaLayout.EwramBase), 1, 0) && bus.LastRefusal is not null, "the harness's bus refuses to write");
        }
    }
}
