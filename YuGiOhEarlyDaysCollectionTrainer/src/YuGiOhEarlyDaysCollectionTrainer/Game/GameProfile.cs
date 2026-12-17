namespace YuGiOhEarlyDaysCollectionTrainer.Game;

/// <summary>How a piece of game knowledge was established. Surfaced in the UI next to every editable value.</summary>
public enum Evidence
{
    /// <summary>Written to a running game and watched take effect on the game's own screen.</summary>
    Live,

    /// <summary>Transcribed from the collection's own enhancement handler and named by the ROM's save table.</summary>
    SaveTable,

    /// <summary>
    /// Transcribed from the collection's own enhancement handler — the address, width and value the shipped
    /// program itself writes — but not separately watched on screen.
    /// </summary>
    Handler,

    /// <summary>
    /// Published by the cheat-code community (CodeBreaker / GameShark codes, Data Crystal RAM maps) for a
    /// named build; not verified by this trainer beyond what its note says.
    /// </summary>
    Reported,
}

public static class EvidenceText
{
    public static string Tag(Evidence e) => e switch
    {
        Evidence.Live => "[Live]",
        Evidence.SaveTable => "[Handler + save table]",
        Evidence.Handler => "[Handler]",
        _ => "[Reported]",
    };

    public static string Describe(Evidence e) => e switch
    {
        Evidence.Live => "Confirmed against the running game: written and watched take effect on its own screen.",
        Evidence.SaveTable => "The address the collection's own enhancement writes, and listed in the ROM's own table of saved variables.",
        Evidence.Handler => "The address and width the collection's own built-in enhancement writes; not separately watched on screen.",
        _ => "From published cheat codes or RAM maps for a named build. Not verified by this trainer: check the value it shows against the game before you write.",
    };
}

public enum CardStoreKind
{
    /// <summary>One byte per entry holding the number of copies in the trunk.</summary>
    ByteArray,

    /// <summary>A 16-bit word per entry (at a stride of 2 or 4) packing trunk, deck and side-deck copies.</summary>
    PackedWord,
}

/// <summary>The deck as a run of 16-bit card numbers — used to recognise an initialised save, never written.</summary>
public sealed record DeckList(GuestAddress Address, int Count);

/// <summary>
/// Where a game keeps "how many of each card do I own". Entry <i>i</i> sits at
/// <c>Base + i × Stride</c>; <see cref="FirstNumber"/> is the number shown for entry 0.
/// </summary>
public sealed record CardStoreLayout(
    string Noun,
    CardStoreKind Kind,
    GuestAddress Base,
    int Stride,
    int Count,
    int FirstNumber,
    bool NumberIsGameNumber,
    int CopiesShift,
    int CopiesBits,
    int DeckShift,
    int DeckBits,
    int SideShift,
    int SideBits,
    int MaxCopies,
    GuestAddress? TotalWord,
    Evidence Evidence,
    string Note)
{
    /// <summary>No byte value is reserved.</summary>
    public const int NoMarker = -1;

    /// <summary>
    /// Byte value meaning "never owned" in a byte store, or <see cref="NoMarker"/>. The Game Boy titles fill
    /// the trunk with 0xFF and write a count only once a card has been obtained; the collection's own handler
    /// reads 0xFF as zero.
    /// </summary>
    public int EmptyMarker { get; init; } = NoMarker;

    /// <summary>The deck list, where its location is known.</summary>
    public DeckList? Deck { get; init; }

    /// <summary>Bytes of each entry the trainer reads and writes: 1 for a byte array, 2 for a packed word.</summary>
    public int EntryWidth => Kind == CardStoreKind.ByteArray ? 1 : 2;

    public int CopiesFieldMax => (1 << CopiesBits) - 1;

    public uint CopiesMask => (uint)CopiesFieldMax << CopiesShift;

    /// <summary>Total bytes spanned, from the first entry to the end of the last one read.</summary>
    public int SpanLength => (Count - 1) * Stride + EntryWidth;

    public GuestAddress AddressOf(int index) => Base.Offset(index * Stride);

    public static CardStoreLayout Bytes(GuestAddress @base, int count, int firstNumber, bool gameNumber,
        int maxCopies, Evidence evidence, string note, string noun = "card") =>
        new(noun, CardStoreKind.ByteArray, @base, 1, count, firstNumber, gameNumber,
            0, 8, -1, 0, -1, 0, maxCopies, null, evidence, note);

    public static CardStoreLayout Packed(GuestAddress @base, int stride, int count, int firstNumber,
        int copiesShift, int copiesBits, int deckShift, int sideShift, int maxCopies, GuestAddress? totalWord,
        Evidence evidence, string note) =>
        new("card", CardStoreKind.PackedWord, @base, stride, count, firstNumber, false,
            copiesShift, copiesBits, deckShift, deckShift < 0 ? 0 : 2, sideShift, sideShift < 0 ? 0 : 2,
            maxCopies, totalWord, evidence, note);
}

/// <summary>
/// A checksummed save block: the 16-bit word at <see cref="Store"/> must equal the two's-complement
/// negation of the sum of <see cref="WordCount"/> little-endian words starting at <see cref="Start"/>.
/// </summary>
public sealed record ChecksumBlock(string Name, GuestAddress Start, int WordCount, GuestAddress Store);

/// <summary>A single editable number.</summary>
public sealed record ValueField(
    string Key,
    string Name,
    string Group,
    GuestAddress Address,
    int Width,
    uint Min,
    uint Max,
    uint Suggested,
    Evidence Evidence,
    string Note)
{
    /// <summary>
    /// True when the field is packed BCD, least significant byte first — how the Game Boy titles keep life
    /// points (8000 is the bytes <c>00 80 00</c>). A BCD field may be 1–4 bytes wide.
    /// </summary>
    public bool Bcd { get; init; }

    public string Encoding => Bcd ? $"{Width}-byte BCD" : $"{Width * 8}-bit";
}

/// <summary>A run of one-byte unlock flags the collection's own enhancement sets to <see cref="OnValue"/>.</summary>
public sealed record FlagArray(
    string Key,
    string Name,
    GuestAddress Address,
    int Count,
    byte OnValue,
    Evidence Evidence,
    string Note);

/// <summary>A fixed-width ASCII name table inside the cartridge image, in card-store order.</summary>
public sealed record NameTable(int RomOffset, int Stride, int Count, Evidence Evidence, string Note);

/// <summary>Everything the trainer knows about one game in one or more regional builds.</summary>
public sealed record GameProfile(
    GameFamily Family,
    string[] Regions,
    CardStoreLayout? Cards,
    ChecksumBlock[] Checksums,
    ValueField[] Values,
    FlagArray[] Flags,
    NameTable? Names,
    string Notes)
{
    public const string AnyRegion = "*";

    public bool AppliesTo(string region) =>
        Array.IndexOf(Regions, AnyRegion) >= 0 || Array.IndexOf(Regions, region) >= 0;

    public string RegionSummary => Array.IndexOf(Regions, AnyRegion) >= 0
        ? "all regions and languages"
        : string.Join(" / ", Regions.Select(r => r.ToUpperInvariant()));
}

/// <summary>One of the collection's own built-in enhancement options, as its menu offers it.</summary>
public sealed record BuiltInEnhancement(string FamilyKey, string Id, string Name, string Choices);
