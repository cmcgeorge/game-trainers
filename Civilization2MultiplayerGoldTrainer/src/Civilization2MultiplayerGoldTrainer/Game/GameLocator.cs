using Civilization2MultiplayerGoldTrainer.Memory;

namespace Civilization2MultiplayerGoldTrainer.Game;

/// <summary>Which route the locator took to find the game state.</summary>
public enum LocateChain
{
    /// <summary>Module base plus the offsets recovered for the known build — no scanning.</summary>
    StaticGlobals,

    /// <summary>The tables re-found by their shape in the module's own data, for a build whose globals moved.</summary>
    StructuralScan,
}

/// <summary>What a set of candidate addresses turned out to be.</summary>
public enum LocateVerdict
{
    /// <summary>The rule tables are there and a game is in progress.</summary>
    Located,

    /// <summary>The rule tables are not at these addresses: wrong build, or not the game at all.</summary>
    NotTheGame,

    /// <summary>The rule tables are there but no game is being played — the main menu, or a game still being set up.</summary>
    NoGameInProgress,
}

/// <summary>Everything a located game exposes. All addresses are absolute and belong to one process.</summary>
public sealed class Civ2Location
{
    public required nuint ModuleBase { get; init; }
    public required PeImage Pe { get; init; }
    public required LocateChain Chain { get; init; }

    /// <summary>Whether the running exe is the build the static offsets were recovered against.</summary>
    public required bool IsKnownBuild { get; init; }

    public required nuint UnitTypes { get; init; }
    public required nuint GovernmentNames { get; init; }
    public required nuint Names { get; init; }
    public required nuint Improvements { get; init; }
    public required nuint Civs { get; init; }
    public required nuint Cities { get; init; }
    public required nuint Leaders { get; init; }
    public required nuint Header { get; init; }
    public required nuint Units { get; init; }

    /// <summary>The advance table, or 0 when it could not be found (names then come from the stock rules).</summary>
    public required nuint Techs { get; init; }

    /// <summary>Address of the pointer to the string pool, or 0 when it could not be found.</summary>
    public required nuint StringPool { get; init; }

    /// <summary>Address of the pointer to the terrain block.</summary>
    public required nuint MapTiles { get; init; }

    /// <summary>Address of the eight view pointers; slot 0 is null.</summary>
    public required nuint MapViews { get; init; }

    public required nuint MapHeader { get; init; }

    /// <summary>A non-fatal note about this locate, or empty.</summary>
    public string Warning { get; init; } = "";
}

/// <summary>
/// Finds Civilization II's game state in a running <c>civ2.exe</c> with no value scanning.
///
/// <para>The game is a native 32-bit image that never opted in to ASLR, and it keeps its whole world
/// — rules, civilizations, cities, units — in static arrays in its own data section. <b>Chain A</b>
/// therefore adds the recovered offsets to the module base the OS reports and then <i>proves</i> the
/// result: the improvement table must be 67 records and the unit type table 62, each with name indices
/// that run consecutively, which is a fingerprint of the game's rule loader that no other block of the
/// data section carries.</para>
///
/// <para><b>Chain B</b> covers a build whose globals moved (the game was patched after this CD was
/// pressed). It reads the module's writable data and looks for that same pair of tables by shape. The
/// tables from the unit types to the unit array are laid out by one translation unit, so finding one
/// fixes the rest; the map, which lives elsewhere, is found by the shape of its pointer table and
/// checked against the terrain it points at. The result goes through exactly the validation chain A
/// gets.</para>
///
/// <para>Validation distinguishes "this is not the game" from "the game is at its main menu", because
/// the two need different advice.</para>
/// </summary>
public sealed class GameLocator
{
    private readonly IMemorySource _mem;

    public GameLocator(IMemorySource mem) => _mem = mem;

    /// <summary>Human-readable note about the last attempt, for the status bar.</summary>
    public string LastError { get; private set; } = "";

    /// <summary>
    /// Skips chain A. Exists so the structural chain can be exercised against the real game, whose
    /// static offsets would otherwise always win; it is never set by the trainer itself.
    /// </summary>
    public bool SkipStaticChain { get; set; }

    /// <summary>Locates the game state, or returns null with <see cref="LastError"/> set.</summary>
    public Civ2Location? Locate()
    {
        LastError = "";

        byte[] header = _mem.Read(_mem.ModuleBase, PeImage.HeaderReadSize);
        var pe = header.Length == PeImage.HeaderReadSize ? PeImage.Parse(header) : null;
        if (pe == null)
        {
            LastError = "Could not read a 32-bit PE header at the module base.";
            return null;
        }
        if (pe.Machine != 0x014C)
        {
            LastError = $"Target is not a 32-bit x86 image (machine 0x{pe.Machine:X4}) — " +
                        $"{GameFacts.ProcessName}.exe is. Pick the process marked \"the game\" in the list.";
            return null;
        }

        bool knownBuild = pe.TimeDateStamp == GameFacts.KnownTimeDateStamp;
        bool sawRules = false;

        if (!SkipStaticChain)
        {
            var a = FromStaticOffsets(pe, knownBuild);
            var verdict = Check(a);
            if (verdict == LocateVerdict.Located) return a;
            sawRules |= verdict == LocateVerdict.NoGameInProgress;
        }

        var b = DeriveFromStructure(pe, knownBuild);
        if (b != null)
        {
            var verdict = Check(b);
            if (verdict == LocateVerdict.Located) return b;
            sawRules |= verdict == LocateVerdict.NoGameInProgress;
        }

        LastError = sawRules
            ? "Found the game's rule tables, but no game is in progress. Start or load a game — the trainer " +
              "picks it up by itself within a couple of seconds (or click Auto-locate)."
            : knownBuild
                ? "This is the known build, but its rule tables are empty — the game has not finished starting. " +
                  "Wait for the main menu, start or load a game, then click Auto-locate."
                : $"The rule tables were not found (PE timestamp 0x{pe.TimeDateStamp:X8} is not the build this trainer " +
                  "was written against, and the structural scan did not recognise the data). " +
                  "If the game is still at its main menu, start or load a game and try again.";
        return null;
    }

    private Civ2Location FromStaticOffsets(PeImage pe, bool knownBuild)
    {
        nuint b = _mem.ModuleBase;
        return new Civ2Location
        {
            ModuleBase = b,
            Pe = pe,
            Chain = LocateChain.StaticGlobals,
            IsKnownBuild = knownBuild,
            UnitTypes = b + Civ2Layout.RvaUnitTypes,
            GovernmentNames = b + Civ2Layout.RvaGovernmentNames,
            Names = b + Civ2Layout.RvaNames,
            Improvements = b + Civ2Layout.RvaImprovements,
            Civs = b + Civ2Layout.RvaCivs,
            Cities = b + Civ2Layout.RvaCities,
            Leaders = b + Civ2Layout.RvaLeaders,
            Header = b + Civ2Layout.RvaHeader,
            Units = b + Civ2Layout.RvaUnits,
            Techs = b + Civ2Layout.RvaTechs,
            StringPool = b + Civ2Layout.RvaStringPool,
            MapTiles = b + Civ2Layout.RvaMapTiles,
            MapViews = b + Civ2Layout.RvaMapViews,
            MapHeader = b + Civ2Layout.RvaMapHeader,
        };
    }

    // --- validation ----------------------------------------------------------------------------

    /// <summary>
    /// Decides what a set of addresses is. Also the poll loop's "is this still the game I located?"
    /// check, which is why it is cheap: two rule tables, the header, the map header and a sliver of
    /// terrain.
    /// </summary>
    public LocateVerdict Check(Civ2Location loc)
    {
        byte[] imps = _mem.Read(loc.Improvements, GameFacts.ImprovementCount * Civ2Layout.ImprovementSize);
        if (!Civ2Layout.ValidateImprovementTable(imps)) return LocateVerdict.NotTheGame;

        byte[] units = _mem.Read(loc.UnitTypes, GameFacts.UnitTypeCount * Civ2Layout.UnitTypeSize);
        if (!Civ2Layout.ValidateUnitTypeTable(units)) return LocateVerdict.NotTheGame;

        byte[] header = _mem.Read(loc.Header, Civ2Layout.HeaderSize);
        if (!Civ2Layout.ValidateHeader(header)) return LocateVerdict.NoGameInProgress;

        byte[] mapHeader = _mem.Read(loc.MapHeader, Civ2Layout.MapHeaderSize);
        if (!Civ2Layout.ValidateMapHeader(mapHeader)) return LocateVerdict.NoGameInProgress;
        int area = Civ2Layout.U16(mapHeader, Civ2Layout.MapArea);

        uint tiles = ReadUInt32(loc.MapTiles);
        if (tiles == 0 || !LooksLikeTerrain(tiles, area)) return LocateVerdict.NoGameInProgress;

        int human = header[Civ2Layout.HdrHumanCiv];
        byte[] civ = _mem.Read(loc.Civs + (nuint)(human * Civ2Layout.CivSize), Civ2Layout.CivLiveLength);
        if (!Civ2Layout.ValidateCiv(civ)) return LocateVerdict.NoGameInProgress;

        return LocateVerdict.Located;
    }

    private const int TerrainSampleTiles = 96;

    /// <summary>
    /// Whether <paramref name="pointer"/> leads to a terrain block of <paramref name="area"/> squares:
    /// the first squares and the very last one must be readable, and every sampled square must hold one
    /// of the eleven terrain types.
    /// </summary>
    private bool LooksLikeTerrain(uint pointer, int area)
    {
        int sample = Math.Min(area, TerrainSampleTiles);
        byte[] head = _mem.Read(pointer, sample * Civ2Layout.TileSize);
        if (head.Length != sample * Civ2Layout.TileSize) return false;
        for (int i = 0; i < sample; i++)
            if ((head[i * Civ2Layout.TileSize + Civ2Layout.TileTerrain] & Civ2Layout.TerrainTypeMask) >= Civ2Layout.TerrainTypeCount)
                return false;

        byte[] last = _mem.Read(pointer + (nuint)((area - 1) * Civ2Layout.TileSize), Civ2Layout.TileSize);
        return last.Length == Civ2Layout.TileSize &&
               (last[Civ2Layout.TileTerrain] & Civ2Layout.TerrainTypeMask) < Civ2Layout.TerrainTypeCount;
    }

    // --- Chain B -------------------------------------------------------------------------------

    private sealed record DataSection(uint Rva, byte[] Bytes);

    private Civ2Location? DeriveFromStructure(PeImage pe, bool knownBuild)
    {
        var sections = new List<DataSection>();
        foreach (var s in pe.Sections)
            if (s.IsWritableData && s.VirtualSize is > 0 and < 0x4000000)
                sections.Add(new DataSection(s.Rva, ReadWhole(_mem.ModuleBase + s.Rva, (int)s.VirtualSize)));
        if (sections.Count == 0) return null;

        uint? improvements = FindRuleBlock(sections);
        if (improvements is not { } imp) return null;

        var map = FindMap(sections);
        nuint b = _mem.ModuleBase;
        nuint block = b + imp;

        return new Civ2Location
        {
            ModuleBase = b,
            Pe = pe,
            Chain = LocateChain.StructuralScan,
            IsKnownBuild = knownBuild,
            UnitTypes = Offset(block, Civ2Layout.DeltaUnitTypes),
            GovernmentNames = Offset(block, Civ2Layout.DeltaGovernmentNames),
            Names = Offset(block, Civ2Layout.DeltaNames),
            Improvements = block,
            Civs = Offset(block, Civ2Layout.DeltaCivs),
            Cities = Offset(block, Civ2Layout.DeltaCities),
            Leaders = Offset(block, Civ2Layout.DeltaLeaders),
            Header = Offset(block, Civ2Layout.DeltaHeader),
            Units = Offset(block, Civ2Layout.DeltaUnits),
            Techs = FindTechTable(sections) is { } t ? b + t : 0,
            StringPool = FindStringPool(pe, block),
            MapTiles = map is { } m ? b + m.Tiles : 0,
            MapViews = map is { } m2 ? b + m2.Tiles + (nuint)Civ2Layout.DeltaMapViews : 0,
            MapHeader = map is { } m3 ? b + m3.Header : 0,
        };
    }

    private static nuint Offset(nuint address, int delta) => (nuint)((long)address + delta);

    /// <summary>
    /// RVA of the improvement table: 67 eight-byte records with consecutive name indices, with a valid
    /// unit type table at its fixed distance before it. Requiring both is what makes this a locate and
    /// not a guess — either table alone is a pattern, the pair at that distance is the game.
    /// </summary>
    private static uint? FindRuleBlock(List<DataSection> sections)
    {
        int impLength = GameFacts.ImprovementCount * Civ2Layout.ImprovementSize;
        int unitLength = GameFacts.UnitTypeCount * Civ2Layout.UnitTypeSize;
        foreach (var s in sections)
        {
            byte[] d = s.Bytes;
            for (int i = -Civ2Layout.DeltaUnitTypes & ~3; i + impLength <= d.Length; i += 4)
            {
                uint first = BitConverter.ToUInt32(d, i);
                if (first == 0 || first > 0xFFFF) continue;
                if (BitConverter.ToUInt32(d, i + Civ2Layout.ImprovementSize) != first + 1) continue;
                if (!Civ2Layout.ValidateImprovementTable(d.AsSpan(i, impLength))) continue;

                int units = i + Civ2Layout.DeltaUnitTypes;
                if (units < 0 || !Civ2Layout.ValidateUnitTypeTable(d.AsSpan(units, unitLength))) continue;
                return s.Rva + (uint)i;
            }
        }
        return null;
    }

    /// <summary>
    /// RVA of the advance table. Each record begins with the advance's three-letter abbreviation, and
    /// those are compiled into the executable rather than read from the rules, so the first three —
    /// AFl, Alp, Amp, sixteen bytes apart — are a fixed landmark in any build and any scenario.
    /// </summary>
    private static uint? FindTechTable(List<DataSection> sections)
    {
        ReadOnlySpan<byte> a0 = "AFl\0"u8, a1 = "Alp\0"u8, a2 = "Amp\0"u8;
        int length = GameFacts.TechCount * Civ2Layout.TechSize;
        foreach (var s in sections)
        {
            ReadOnlySpan<byte> d = s.Bytes;
            for (int i = 0; i + length <= d.Length; i += 4)
            {
                if (d[i] != (byte)'A' || !d.Slice(i, 4).SequenceEqual(a0)) continue;
                if (!d.Slice(i + Civ2Layout.TechSize, 4).SequenceEqual(a1)) continue;
                if (!d.Slice(i + 2 * Civ2Layout.TechSize, 4).SequenceEqual(a2)) continue;
                if (Civ2Layout.ValidateTechTable(d.Slice(i, length))) return s.Rva + (uint)i;
            }
        }
        return null;
    }

    private const int MaxMapCandidates = 64;

    /// <summary>
    /// RVAs of the terrain pointer and the map header. The pointer table has a shape — a pointer, then
    /// forty bytes on a null followed by seven more distinct pointers, one view per playable civ — and
    /// a candidate is believed only when the header it is paired with describes an area that the block
    /// behind the pointer really holds as terrain.
    /// </summary>
    private (uint Tiles, uint Header)? FindMap(List<DataSection> sections)
    {
        var headers = new List<uint>();
        var slots = new List<(uint Rva, uint Pointer)>();
        foreach (var s in sections)
        {
            byte[] d = s.Bytes;
            for (int i = 0; i + Civ2Layout.MapHeaderSize <= d.Length && headers.Count < MaxMapCandidates; i += 4)
                if (d[i + 6] <= 1 && d[i + 7] == 0 && Civ2Layout.ValidateMapHeader(d.AsSpan(i, Civ2Layout.MapHeaderSize)))
                    headers.Add(s.Rva + (uint)i);

            int span = Civ2Layout.DeltaMapViews + GameFacts.MaxCivs * 4;
            for (int i = 0; i + span <= d.Length && slots.Count < MaxMapCandidates * 4; i += 4)
            {
                uint tiles = BitConverter.ToUInt32(d, i);
                if (tiles < 0x10000) continue;
                if (BitConverter.ToUInt32(d, i + Civ2Layout.DeltaMapViews) != 0) continue;
                if (!HasSevenDistinctPointers(d, i + Civ2Layout.DeltaMapViews + 4, tiles)) continue;
                slots.Add((s.Rva + (uint)i, tiles));
            }
        }

        foreach (uint header in headers)
        {
            byte[] h = _mem.Read(_mem.ModuleBase + header, Civ2Layout.MapHeaderSize);
            if (!Civ2Layout.ValidateMapHeader(h)) continue;
            int area = Civ2Layout.U16(h, Civ2Layout.MapArea);
            foreach (var (rva, pointer) in slots)
                if (LooksLikeTerrain(pointer, area)) return (rva, header);
        }
        return null;
    }

    private static bool HasSevenDistinctPointers(byte[] d, int offset, uint tiles)
    {
        Span<uint> seen = stackalloc uint[GameFacts.MaxCivs - 1];
        for (int k = 0; k < seen.Length; k++)
        {
            uint p = BitConverter.ToUInt32(d, offset + k * 4);
            if (p < 0x10000 || p == tiles) return false;
            for (int j = 0; j < k; j++) if (seen[j] == p) return false;
            seen[k] = p;
        }
        return true;
    }

    /// <summary>
    /// The opening of the game's string lookup: load the pool pointer, keep it in a local, test the
    /// index, and start the walk. <c>??</c> marks the four bytes of the pointer's address.
    /// </summary>
    private static readonly byte?[] PoolLookupSignature =
    {
        0xA1, null, null, null, null,           // mov eax, [pool]
        0x89, 0x45, 0xFC,                       // mov [ebp-4], eax
        0x83, 0x7D, 0x08, 0x00,                 // cmp dword [ebp+8], 0
        0x0F, 0x84, null, null, null, null,     // je  done
        0x8B, 0x45, 0xFC,                       // mov eax, [ebp-4]
        0x0F, 0xBE, 0x00,                       // movsx eax, byte [eax]
        0x85, 0xC0,                             // test eax, eax
    };

    /// <summary>
    /// Address of the string pool pointer, recovered from the game's own lookup routine. More than one
    /// routine has this shape (the game keeps more than one pool), so each candidate is tried against
    /// the unit type table: the right pool is the one in which the first and last unit names both
    /// resolve to text.
    /// </summary>
    private nuint FindStringPool(PeImage pe, nuint improvements)
    {
        byte[] unitTable = _mem.Read(Offset(improvements, Civ2Layout.DeltaUnitTypes),
                                     GameFacts.UnitTypeCount * Civ2Layout.UnitTypeSize);
        if (!Civ2Layout.ValidateUnitTypeTable(unitTable)) return 0;
        uint firstName = Civ2Layout.U32(unitTable, Civ2Layout.UtName);
        uint lastName = firstName + GameFacts.UnitTypeCount - 1;

        foreach (var s in pe.Sections)
        {
            if (!s.IsExecutable || s.VirtualSize is 0 or > 0x4000000) continue;
            byte[] code = ReadWhole(_mem.ModuleBase + s.Rva, (int)s.VirtualSize);
            for (int i = 0; i + PoolLookupSignature.Length <= code.Length; i++)
            {
                if (code[i] != 0xA1 || !Matches(code, i)) continue;
                uint address = BitConverter.ToUInt32(code, i + 1);
                if (address < (uint)_mem.ModuleBase || address >= (uint)_mem.ModuleBase + pe.SizeOfImage) continue;

                var pool = StringPool.Read(_mem, address, (int)lastName);
                if (pool != null && IsName(pool.Get(firstName)) && IsName(pool.Get(lastName))) return address;
            }
        }
        return 0;
    }

    private static bool Matches(byte[] code, int at)
    {
        for (int k = 0; k < PoolLookupSignature.Length; k++)
            if (PoolLookupSignature[k] is { } b && code[at + k] != b) return false;
        return true;
    }

    private static bool IsName(string s)
    {
        if (s.Length is 0 or > 40) return false;
        foreach (char c in s) if (c < 0x20) return false;
        return true;
    }

    // --- small readers -------------------------------------------------------------------------

    private uint ReadUInt32(nuint address)
    {
        byte[] b = _mem.Read(address, 4);
        return b.Length == 4 ? BitConverter.ToUInt32(b) : 0;
    }

    /// <summary>
    /// Reads a whole section, falling back to page-sized reads if the single read is refused, so one
    /// unreadable page costs that page (left as zeros) rather than the section.
    /// </summary>
    private byte[] ReadWhole(nuint address, int size)
    {
        byte[] all = _mem.Read(address, size);
        if (all.Length == size) return all;

        const int Page = 0x1000;
        var buffer = new byte[size];
        for (int o = 0; o < size; o += Page)
        {
            int n = Math.Min(Page, size - o);
            byte[] page = _mem.Read(address + (nuint)o, n);
            if (page.Length == n) page.CopyTo(buffer, o);
        }
        return buffer;
    }
}
