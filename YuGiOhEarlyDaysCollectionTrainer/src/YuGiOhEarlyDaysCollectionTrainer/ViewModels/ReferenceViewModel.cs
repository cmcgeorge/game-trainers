using YuGiOhEarlyDaysCollectionTrainer.Game;

namespace YuGiOhEarlyDaysCollectionTrainer.ViewModels;

/// <summary>One row of the Reference tab's coverage table.</summary>
public sealed record CoverageRow(
    string Title,
    string Year,
    string System,
    string Builds,
    string Collection,
    string Values,
    string BuiltIn,
    string Notes);

/// <summary>One documented field, for the Reference tab's address table.</summary>
public sealed record AddressRow(string Game, string Builds, string What, string Address, string Evidence, string Note);

/// <summary>A key binding of the collection's emulator front end.</summary>
public sealed record ControlRow(string Action, string Keyboard, string Gamepad);

/// <summary>The Reference tab: what the trainer knows about each of the fourteen games, and how it knows it.</summary>
public sealed class ReferenceViewModel
{
    public IReadOnlyList<CoverageRow> Coverage { get; } = BuildCoverage();
    public IReadOnlyList<AddressRow> Addresses { get; } = BuildAddresses();

    /// <summary>
    /// The front end's default bindings, read off its own Controls screen and selector legend. That screen lists
    /// only the buttons the selected game uses, so Start and Select are not claimed here.
    /// </summary>
    public IReadOnlyList<ControlRow> Controls { get; } =
    [
        new("D-pad", "Arrow keys", "D-pad"),
        new("Confirm (A)", "X", "A"),
        new("Back (B)", "Z", "B"),
        new("Fast forward", "X", "A"),
        new("Rewind", "R", "Left trigger"),
        new("Game options / pause menu", "Esc", "Right trigger"),
        new("Selector: enhancements", "Backspace", "—"),
        new("Selector: switch version", "Right Shift", "—"),
        new("Selector: delete save", "Left Shift", "—"),
    ];

    public IReadOnlyList<string> EvidenceLegend { get; } =
    [
        $"{EvidenceText.Tag(Evidence.Live)} — {EvidenceText.Describe(Evidence.Live)}",
        $"{EvidenceText.Tag(Evidence.SaveTable)} — {EvidenceText.Describe(Evidence.SaveTable)}",
        $"{EvidenceText.Tag(Evidence.Handler)} — {EvidenceText.Describe(Evidence.Handler)}",
        $"{EvidenceText.Tag(Evidence.Reported)} — {EvidenceText.Describe(Evidence.Reported)}",
    ];

    public IReadOnlyList<string> Tips { get; } =
    [
        "Start or load a game and reach its main menu before editing: until then the save area is boot-time garbage or 0xFF fill, and the trainer will refuse to write to it.",
        "The collection's own Enhancements menu (Backspace on the game selector) applies when a save is loaded. The trainer edits the running game, so nothing needs restarting.",
        "Life points are redrawn only when they change in-game. After writing them, the on-screen number catches up at the next damage or recovery.",
        "Edits live in the emulated machine's RAM. They reach the save file when the game itself saves — and the trainer keeps the save checksum valid so it will load again.",
        "Nothing is written during online play: the trainer checks for a netplay session before every write and refuses if one is running.",
        "For anything not listed, use the Scanner: guest RAM is tiny, so two or three narrowing steps usually isolate a value, and a pinned address stays valid for that ROM in later sessions.",
        "The Game Boy titles keep many numbers in BCD: a displayed 8000 is stored as the bytes 00 80, so a 16-bit search for it must look for 32768 (0x8000). If an exact search finds nothing, start an unknown-value scan and narrow by Increased / Decreased.",
        "Rewind (R) undoes the game's state, including anything the trainer wrote during the rewound stretch.",
    ];

    private static string SystemName(Platform p) => p == Platform.GameBoy ? "GB / GBC (SameBoy)" : "GBA (mGBA)";

    private static List<CoverageRow> BuildCoverage()
    {
        var rows = new List<CoverageRow>();
        foreach (var profile in ProfileBook.All)
        {
            string collection = profile.Cards is { } c
                ? $"{c.Count:N0} {CardStore.Plural(c.Noun, 2)}, up to {c.MaxCopies} each {EvidenceText.Tag(c.Evidence)}"
                : "—";
            // Numbered runs ("Evolve capsule, slot 1" … "slot 6") are listed once.
            static string Short(string name) => name.Contains(", slot ") ? name[..name.IndexOf(", slot ")] + " slots" : name;
            var parts = profile.Values.GroupBy(v => v.Evidence)
                .Select(g => $"{string.Join(", ", g.Select(v => Short(v.Name)).Distinct())} {EvidenceText.Tag(g.Key)}").ToList();
            parts.AddRange(profile.Flags.Select(f => $"{f.Name} {EvidenceText.Tag(f.Evidence)}"));
            string builtIn = string.Join("; ", ProfileBook.BuiltIn.Where(b => b.FamilyKey == profile.Family.Key).Select(b => b.Name));
            rows.Add(new CoverageRow(profile.Family.Title, profile.Family.Year.ToString(), SystemName(profile.Family.Platform),
                profile.RegionSummary, collection, parts.Count == 0 ? "—" : string.Join("; ", parts),
                builtIn.Length == 0 ? "—" : builtIn, profile.Notes));
        }
        return rows;
    }

    private static List<AddressRow> BuildAddresses()
    {
        var rows = new List<AddressRow>();
        foreach (var p in ProfileBook.All)
        {
            string game = p.Family.Title, builds = p.RegionSummary;
            if (p.Cards is { } c)
                rows.Add(new AddressRow(game, builds, $"Trunk ({c.Count:N0} × {c.Stride} byte{(c.Stride == 1 ? "" : "s")})", c.Base.ToString(), EvidenceText.Tag(c.Evidence), c.Note));
            if (p.Cards?.TotalWord is { } total)
                rows.Add(new AddressRow(game, builds, "Trunk total (16-bit)", total.ToString(), EvidenceText.Tag(p.Cards.Evidence), "Kept in step with the trunk by the same amount the counts change."));
            foreach (var b in p.Checksums)
                rows.Add(new AddressRow(game, builds, $"{b.Name} checksum", b.Store.ToString(), EvidenceText.Tag(Evidence.Handler), $"Negated sum of {b.WordCount:N0} words from {b.Start}."));
            foreach (var v in p.Values)
                rows.Add(new AddressRow(game, builds, $"{v.Name} ({v.Encoding})", v.Address.ToString(), EvidenceText.Tag(v.Evidence), v.Note));
            foreach (var f in p.Flags)
                rows.Add(new AddressRow(game, builds, $"{f.Name} ({f.Count} flags)", f.Address.ToString(), EvidenceText.Tag(f.Evidence), f.Note));
        }
        return rows;
    }
}
