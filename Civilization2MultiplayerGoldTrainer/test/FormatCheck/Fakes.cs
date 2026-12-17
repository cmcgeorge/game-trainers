using System.Buffers.Binary;
using System.IO;
using System.Text;
using Civilization2MultiplayerGoldTrainer.Game;
using Civilization2MultiplayerGoldTrainer.Memory;
using Civilization2MultiplayerGoldTrainer.ViewModels;

namespace FormatCheck;

/// <summary>
/// A small, internally consistent Civilization II world: a header, name records, civilization records,
/// a map, units and cities, built from nothing. It can be laid out as a save file
/// (<see cref="ToSave"/>) or planted in a fake process (<see cref="FakeGame"/>), which is what lets the
/// harness assert that one editor produces the same bytes through either.
/// </summary>
internal sealed class SyntheticWorld
{
    public const int Width2 = 40, Height = 20, Area = (Width2 / 2) * Height;
    public const int LocatorWidth = 10, LocatorHeight = 5;
    public const int HumanCiv = 1;

    public byte[] Header = new byte[Civ2Layout.HeaderSize];
    public byte[] Names = new byte[GameFacts.MaxCivs * Civ2Layout.NameRecordSize];
    public byte[] Civs = new byte[GameFacts.MaxCivs * Civ2Layout.CivSize];
    public byte[] MapHeader = new byte[Civ2Layout.MapHeaderSize];
    public byte[] Tiles = new byte[Area * Civ2Layout.TileSize];
    public byte[][] Views = new byte[GameFacts.MaxCivs][];
    public byte[] Locator = new byte[LocatorWidth * LocatorHeight * 2];
    public byte[] BodyTable = new byte[Civ2Layout.SaveBodyTableSize];
    public byte[] Units;
    public byte[] Cities;
    public byte[] Tail = Encoding.ASCII.GetBytes("TAIL-BYTES-THE-EDITOR-NEVER-READS");

    public const int UnitSlots = 5, CitySlots = 3;

    public SyntheticWorld()
    {
        Units = new byte[UnitSlots * Civ2Layout.UnitSize];
        Cities = new byte[CitySlots * Civ2Layout.CitySize];
        for (int c = 0; c < GameFacts.MaxCivs; c++) Views[c] = new byte[Area];

        // --- header: turn 10, 3500 B.C., Romans (civ 1) human, four civs alive --------------------
        Header[0] = 0x3F; Header[2] = 0x58; Header[3] = 0x33; Header[4] = 0x3F;
        Put16(Header, Civ2Layout.HdrTurn, 10);
        Put16(Header, Civ2Layout.HdrYear, unchecked((ushort)(short)-3500));
        Header[Civ2Layout.HdrHumanCiv] = HumanCiv;
        Header[Civ2Layout.HdrDifficulty] = 2;
        Header[Civ2Layout.HdrBarbarians] = 1;
        Header[Civ2Layout.HdrCivsAlive] = 0b0000_1111;
        Header[Civ2Layout.HdrHumanMask] = 1 << HumanCiv;
        Put16(Header, Civ2Layout.HdrUnitCount, UnitSlots);
        Put16(Header, Civ2Layout.HdrCityCount, CitySlots);
        for (int w = 0; w < GameFacts.WonderCount; w++) Put16(Header, Civ2Layout.HdrWonderCity + w * 2, 0xFFFF);
        Header[Civ2Layout.HdrTechKnownMask + 1] = 0b0000_0110;    // Alphabet: civs 1 and 2
        Header[Civ2Layout.HdrTechKnownMask + 8] = 0b0000_0010;    // Bronze Working: civ 1

        // --- names: only the human has a custom leader name ----------------------------------------
        Encoding.ASCII.GetBytes("Caesar").CopyTo(Names, HumanCiv * Civ2Layout.NameRecordSize + Civ2Layout.NameLeader);

        // --- civs -----------------------------------------------------------------------------------
        for (int c = 0; c < GameFacts.MaxCivs; c++)
        {
            var civ = Civs.AsSpan(c * Civ2Layout.CivSize, Civ2Layout.CivSize);
            civ[Civ2Layout.CivScienceRate] = 6;
            civ[Civ2Layout.CivTaxRate] = 4;
            civ[Civ2Layout.CivGovernment] = 1;
            Put16(civ, Civ2Layout.CivResearching, 0xFFFF);
            civ.Slice(Civ2Layout.CivTechSource, GameFacts.TechCount).Fill(Civ2Layout.TechSourceUnknown);
        }
        var rome = Civs.AsSpan(HumanCiv * Civ2Layout.CivSize, Civ2Layout.CivSize);
        Put32(rome, Civ2Layout.CivGold, 50);
        Put16(rome, Civ2Layout.CivLeader, 0);                     // Romans
        Put16(rome, Civ2Layout.CivBeakers, 3);
        Put16(rome, Civ2Layout.CivResearching, 9);                // Ceremonial Burial
        rome[Civ2Layout.CivTechCount] = 1;
        rome[Civ2Layout.CivTechBits + 0] = 0x02;                  // Alphabet (1)
        rome[Civ2Layout.CivTechBits + 1] = 0x01;                  // Bronze Working (8)
        rome[Civ2Layout.CivTechSource + 1] = 0;
        rome[Civ2Layout.CivTechSource + 8] = 0;
        var japan = Civs.AsSpan(2 * Civ2Layout.CivSize, Civ2Layout.CivSize);
        Put32(japan, Civ2Layout.CivGold, 120);
        Put16(japan, Civ2Layout.CivLeader, 15);                   // Japanese
        japan[Civ2Layout.CivTechBits + 0] = 0x02;
        japan[Civ2Layout.CivTechSource + 1] = 0;
        Put16(Civs.AsSpan(3 * Civ2Layout.CivSize), Civ2Layout.CivLeader, 2);   // Germans

        // --- map ------------------------------------------------------------------------------------
        Put16(MapHeader, Civ2Layout.MapWidth2, Width2);
        Put16(MapHeader, Civ2Layout.MapHeight, Height);
        Put16(MapHeader, Civ2Layout.MapArea, Area);
        Put16(MapHeader, 8, 0x3039);                               // seed
        Put16(MapHeader, Civ2Layout.MapLocatorWidth, LocatorWidth);
        Put16(MapHeader, Civ2Layout.MapLocatorHeight, LocatorHeight);
        for (int i = 0; i < Area; i++)
        {
            int at = i * Civ2Layout.TileSize;
            Tiles[at + Civ2Layout.TileTerrain] = (byte)(i % Civ2Layout.TerrainTypeCount);
            Tiles[at + Civ2Layout.TileImprovements] = (byte)(i % 7 == 0 ? 0x10 : 0);     // a few roads
            Tiles[at + 3] = 1;
            Tiles[at + Civ2Layout.TileVisibility] = (byte)(i < 50 ? 0x02 : i >= 300 ? 0x04 : 0);
            Tiles[at + Civ2Layout.TileOwner] = 0xF0;
            if (i < 50) Views[HumanCiv][i] = Tiles[at + Civ2Layout.TileImprovements];
        }

        // --- cities: Rome (civ 1), Kyoto (civ 2), and one empty slot ---------------------------------
        WriteCity(0, "Rome", HumanCiv, 10, 10, size: 3, food: 12, shields: 7, building: 3, id: 1);
        Cities[0 * Civ2Layout.CitySize + Civ2Layout.CityImprovements] = 0x02;            // Palace
        Cities[0 * Civ2Layout.CitySize + Civ2Layout.CityFoodPerTurn] = 4;
        Cities[0 * Civ2Layout.CitySize + Civ2Layout.CityShieldsPerTurn] = 2;
        WriteCity(1, "Kyoto", 2, 20, 12, size: 2, food: 5, shields: 30, building: -4, id: 2);
        // slot 2 stays zero: no serial number, so no city

        // --- units: Warriors and a veteran Phalanx (civ 1), a dead slot, a Japanese Settlers ---------
        WriteUnit(0, type: 2, owner: HumanCiv, x: 10, y: 10, spent: 3, lost: 4, attributes: 0x0040, home: 0, id: 10);
        WriteUnit(1, type: 0, owner: HumanCiv, x: -200, y: -200, spent: 0, lost: 0, attributes: 0, home: 0xFF, id: 0);
        WriteUnit(2, type: 3, owner: HumanCiv, x: 11, y: 11, spent: 0, lost: 0, attributes: 0x2800, home: 0, id: 11);
        WriteUnit(3, type: 0, owner: 2, x: 20, y: 12, spent: 0, lost: 0, attributes: 0x0040, home: 0xFF, id: 2);
        // slot 4 stays zero

        Tiles[Civ2Layout.TileIndex(10, 10, Width2) * Civ2Layout.TileSize + Civ2Layout.TileImprovements] |= 0x03;
        Tiles[Civ2Layout.TileIndex(20, 12, Width2) * Civ2Layout.TileSize + Civ2Layout.TileImprovements] |= 0x03;
    }

    private void WriteCity(int slot, string name, int owner, int x, int y, int size, int food, int shields, int building, int id)
    {
        var c = Cities.AsSpan(slot * Civ2Layout.CitySize, Civ2Layout.CitySize);
        Put16(c, Civ2Layout.CityX, (ushort)x);
        Put16(c, Civ2Layout.CityY, (ushort)y);
        c[Civ2Layout.CityOwner] = (byte)owner;
        c[Civ2Layout.CityPopulation] = (byte)size;
        Put16(c, Civ2Layout.CityFood, (ushort)food);
        Put16(c, Civ2Layout.CityShields, (ushort)shields);
        Encoding.ASCII.GetBytes(name).CopyTo(c.Slice(Civ2Layout.CityName));
        c[Civ2Layout.CityBuilding] = unchecked((byte)(sbyte)building);
        Put32(c, Civ2Layout.CityId, id);
    }

    private void WriteUnit(int slot, int type, int owner, int x, int y, int spent, int lost, int attributes, int home, int id)
    {
        var u = Units.AsSpan(slot * Civ2Layout.UnitSize, Civ2Layout.UnitSize);
        Put16(u, Civ2Layout.UnitX, unchecked((ushort)(short)x));
        Put16(u, Civ2Layout.UnitY, unchecked((ushort)(short)y));
        Put16(u, Civ2Layout.UnitAttributes, (ushort)attributes);
        u[Civ2Layout.UnitType] = (byte)type;
        u[Civ2Layout.UnitOwner] = (byte)owner;
        u[Civ2Layout.UnitMovesSpent] = (byte)spent;
        u[Civ2Layout.UnitHpLost] = (byte)lost;
        u[Civ2Layout.UnitOrders] = 0xFF;
        u[Civ2Layout.UnitHomeCity] = (byte)home;
        Put32(u, Civ2Layout.UnitId, id);
    }

    public static void Put16(Span<byte> b, int o, ushort v) => BinaryPrimitives.WriteUInt16LittleEndian(b.Slice(o, 2), v);
    public static void Put32(Span<byte> b, int o, int v) => BinaryPrimitives.WriteInt32LittleEndian(b.Slice(o, 4), v);

    /// <summary>The world as a version-44 save file.</summary>
    public byte[] ToSave(ushort version = Civ2Layout.SaveVersionMge)
    {
        using var ms = new MemoryStream();
        ms.Write(Civ2Layout.SaveSignature);
        ms.Write(BitConverter.GetBytes(version));
        ms.Write(Header);
        ms.Write(Names);
        ms.Write(Civs);
        ms.Write(MapHeader);
        for (int c = 1; c < GameFacts.MaxCivs; c++) ms.Write(Views[c]);
        ms.Write(Tiles);
        ms.Write(Locator);
        ms.Write(BodyTable);
        ms.Write(Units);
        ms.Write(Cities);
        ms.Write(Tail);
        return ms.ToArray();
    }

    /// <summary>The bytes of one region, as an image should report them.</summary>
    public byte[] Region(GameRegion region)
    {
        if (GameRegions.IsView(region, out int civ)) return Views[civ];
        return region switch
        {
            GameRegion.Header => Header,
            GameRegion.Names => Names,
            GameRegion.Civs => Civs,
            GameRegion.Cities => Cities,
            GameRegion.Units => Units,
            GameRegion.MapHeader => MapHeader,
            GameRegion.Tiles => Tiles,
            _ => Array.Empty<byte>(),
        };
    }
}

/// <summary>
/// A sparse fake address space. Reads are all-or-nothing, as <c>ProcessMemory</c>'s are: a range that
/// leaves a mapped region, or crosses a poisoned page, comes back empty.
/// </summary>
internal sealed class FakeModule : IMemorySource
{
    private readonly List<(nuint Base, byte[] Bytes)> _regions = new();
    private readonly List<(nuint Start, nuint End)> _poisoned = new();

    public nuint ModuleBase { get; set; }
    public int ModuleSize { get; set; }
    public int ReadCount { get; private set; }
    public int WriteCount { get; private set; }
    public bool RefuseWrites { get; set; }

    public void Map(nuint address, byte[] bytes) => _regions.Add((address, bytes));
    public void Poison(nuint start, int length) => _poisoned.Add((start, start + (nuint)length));
    public void ResetCounts() { ReadCount = 0; WriteCount = 0; }

    private byte[]? Find(nuint address, int count, out int offset)
    {
        offset = 0;
        foreach (var (start, end) in _poisoned)
            if (address < end && address + (nuint)count > start) return null;
        foreach (var (b, bytes) in _regions)
        {
            if (address < b || address + (nuint)count > b + (nuint)bytes.Length) continue;
            offset = (int)(address - b);
            return bytes;
        }
        return null;
    }

    public byte[] Read(nuint address, int count)
    {
        ReadCount++;
        if (count <= 0) return Array.Empty<byte>();
        var region = Find(address, count, out int offset);
        return region == null ? Array.Empty<byte>() : region.AsSpan(offset, count).ToArray();
    }

    public bool Write(nuint address, byte[] data)
    {
        if (RefuseWrites) return false;
        var region = Find(address, data.Length, out int offset);
        if (region == null) return false;
        data.CopyTo(region, offset);
        WriteCount++;
        return true;
    }
}

/// <summary>Knobs for <see cref="FakeGame"/>.</summary>
internal sealed class FakeGameOptions
{
    public nuint ModuleBase = 0x00400000;
    public uint TimeDateStamp = GameFacts.KnownTimeDateStamp;
    public ushort Machine = 0x014C;

    /// <summary>Moves every table of the main rules-and-state block by this many bytes.</summary>
    public int BlockShift;

    /// <summary>Moves the map pointer table and the map header by this many bytes.</summary>
    public int MapShift;

    /// <summary>Moves the advance table by this many bytes.</summary>
    public int TechShift;

    /// <summary>Moves the string pool pointer by this many bytes.</summary>
    public int PoolShift;

    /// <summary>Leaves the game at its main menu: rule tables loaded, no header, no map.</summary>
    public bool NoGame;

    /// <summary>Leaves the rule tables empty, as before the game has finished starting.</summary>
    public bool NoRules;

    public bool OmitPeHeader;
    public bool OmitPoolSignature;
}

/// <summary>
/// A fake <c>civ2.exe</c>: a PE header, a code section carrying the string-lookup routine, a data
/// section with the rule tables and state blocks at the real offsets (or shifted ones), and heap blocks
/// for the map and the string pool.
/// </summary>
internal sealed class FakeGame
{
    public const int ImageSize = 0x265000;
    public const uint TextRva = 0x1000, TextSize = 0x1A7000;
    public const uint RdataRva = 0x1A9000, RdataSize = 0x7000;
    public const uint DataRva = 0x1B0000, DataSize = 0x94000;
    public const uint FirstName = 0x3D1;                          // string index of improvement 0
    public const nuint TilesHeap = 0x06500000, ViewsHeap = 0x04A00000, PoolHeap = 0x04990000;

    public FakeModule Memory { get; } = new();
    public SyntheticWorld World { get; }
    public FakeGameOptions Options { get; }
    public byte[] Image { get; } = new byte[ImageSize];

    public uint RvaImprovements => (uint)(Civ2Layout.RvaImprovements + Options.BlockShift);
    public uint RvaMapTiles => (uint)(Civ2Layout.RvaMapTiles + Options.MapShift);
    public uint RvaMapHeader => (uint)(Civ2Layout.RvaMapHeader + Options.MapShift);
    public uint RvaTechs => (uint)(Civ2Layout.RvaTechs + Options.TechShift);
    public uint RvaStringPool => (uint)(Civ2Layout.RvaStringPool + Options.PoolShift);

    public nuint Address(uint rva) => Options.ModuleBase + rva;
    public nuint Block(int delta) => (nuint)((long)Address(RvaImprovements) + delta);

    public FakeGame(SyntheticWorld? world = null, FakeGameOptions? options = null)
    {
        World = world ?? new SyntheticWorld();
        Options = options ?? new FakeGameOptions();
        Memory.ModuleBase = Options.ModuleBase;
        Memory.ModuleSize = ImageSize;
        Memory.Map(Options.ModuleBase, Image);

        if (!Options.OmitPeHeader) WritePeHeader();
        if (!Options.NoRules) WriteRules();
        if (!Options.OmitPoolSignature) WritePoolLookup();
        if (!Options.NoGame && !Options.NoRules) WriteGame();
    }

    private Span<byte> At(uint rva, int length) => Image.AsSpan((int)rva, length);

    private void WritePeHeader()
    {
        const int pe = 0x80;
        Image[0] = (byte)'M'; Image[1] = (byte)'Z';
        BinaryPrimitives.WriteInt32LittleEndian(Image.AsSpan(0x3C), pe);
        BinaryPrimitives.WriteUInt32LittleEndian(Image.AsSpan(pe), 0x00004550);
        int coff = pe + 4;
        BinaryPrimitives.WriteUInt16LittleEndian(Image.AsSpan(coff), Options.Machine);
        BinaryPrimitives.WriteUInt16LittleEndian(Image.AsSpan(coff + 2), 3);
        BinaryPrimitives.WriteUInt32LittleEndian(Image.AsSpan(coff + 4), Options.TimeDateStamp);
        BinaryPrimitives.WriteUInt16LittleEndian(Image.AsSpan(coff + 16), 0xE0);
        int opt = coff + 20;
        BinaryPrimitives.WriteUInt16LittleEndian(Image.AsSpan(opt), (ushort)(Options.Machine == 0x014C ? 0x010B : 0x020B));
        BinaryPrimitives.WriteUInt32LittleEndian(Image.AsSpan(opt + 0x1C), Civ2Layout.ImageBase);
        BinaryPrimitives.WriteUInt32LittleEndian(Image.AsSpan(opt + 0x38), ImageSize);
        int table = opt + 0xE0;
        WriteSection(table, ".text", TextRva, TextSize, 0x60000020);
        WriteSection(table + 40, ".rdata", RdataRva, RdataSize, 0x40000040);
        WriteSection(table + 80, ".data", DataRva, DataSize, 0xC0000040);
    }

    private void WriteSection(int at, string name, uint rva, uint size, uint characteristics)
    {
        Encoding.ASCII.GetBytes(name).CopyTo(Image, at);
        BinaryPrimitives.WriteUInt32LittleEndian(Image.AsSpan(at + 8), size);
        BinaryPrimitives.WriteUInt32LittleEndian(Image.AsSpan(at + 12), rva);
        BinaryPrimitives.WriteUInt32LittleEndian(Image.AsSpan(at + 36), characteristics);
    }

    /// <summary>The names the fake pool holds, by string index, so a test can ask what a table entry should resolve to.</summary>
    public string PoolString(uint index) => index < FirstName - GameFacts.TechCount ? $"label{index}" : RuleString(index);

    private string RuleString(uint index)
    {
        int i = (int)(index - (FirstName - GameFacts.TechCount));
        if (i < GameFacts.TechCount) return "Tech " + DefaultRules.Techs[i].Name;
        i -= GameFacts.TechCount;
        if (i < GameFacts.ImprovementCount) return "Imp " + DefaultRules.Improvements[i].Name;
        i -= GameFacts.ImprovementCount;
        if (i < GameFacts.UnitTypeCount) return "Unit " + DefaultRules.UnitTypes[i].Name;
        i -= GameFacts.UnitTypeCount;
        if (i < GameFacts.GovernmentCount) return "Gov " + DefaultRules.Governments[i];
        i -= GameFacts.GovernmentCount;
        return i < GameFacts.LeaderCount ? "Tribe " + DefaultRules.Tribes[i] : $"extra{index}";
    }

    public static uint TechName(int i) => FirstName - GameFacts.TechCount + (uint)i;
    public static uint ImprovementName(int i) => FirstName + (uint)i;
    public static uint UnitName(int i) => FirstName + GameFacts.ImprovementCount + (uint)i;
    public static uint GovernmentName(int i) => UnitName(GameFacts.UnitTypeCount) + (uint)i;
    public static uint TribeName(int i) => GovernmentName(GameFacts.GovernmentCount) + (uint)i;

    private void WriteRules()
    {
        // The string pool: labels first, then the rule names in the order the game loads them. A
        // double NUL is planted early on, because the game's lookup treats a run of NULs as one
        // separator and a tokeniser that does not would put every later name one index out.
        using var pool = new MemoryStream();
        uint total = TribeName(GameFacts.LeaderCount) + 8;
        for (uint i = 0; i < total; i++)
        {
            pool.Write(Encoding.Latin1.GetBytes(PoolString(i)));
            pool.WriteByte(0);
            if (i == 5) pool.WriteByte(0);
        }
        pool.Write(new byte[0x1000 - (int)(pool.Length % 0x1000)]);   // memory comes in whole pages
        Memory.Map(PoolHeap, pool.ToArray());
        BinaryPrimitives.WriteUInt32LittleEndian(At(RvaStringPool, 4), (uint)PoolHeap);

        var imps = At(RvaImprovements, GameFacts.ImprovementCount * Civ2Layout.ImprovementSize);
        for (int i = 0; i < GameFacts.ImprovementCount; i++)
        {
            var r = imps.Slice(i * Civ2Layout.ImprovementSize, Civ2Layout.ImprovementSize);
            var info = DefaultRules.Improvements[i];
            BinaryPrimitives.WriteUInt32LittleEndian(r, ImprovementName(i));
            r[Civ2Layout.ImpCost] = (byte)info.Cost;
            r[Civ2Layout.ImpUpkeep] = (byte)info.Upkeep;
            r[Civ2Layout.ImpPrereq] = PrereqByte(info.Prereq);
        }

        var units = At((uint)(RvaImprovements + Civ2Layout.DeltaUnitTypes), GameFacts.UnitTypeCount * Civ2Layout.UnitTypeSize);
        for (int i = 0; i < GameFacts.UnitTypeCount; i++)
        {
            var r = units.Slice(i * Civ2Layout.UnitTypeSize, Civ2Layout.UnitTypeSize);
            var info = DefaultRules.UnitTypes[i];
            BinaryPrimitives.WriteUInt32LittleEndian(r, UnitName(i));
            r[Civ2Layout.UtObsolete] = PrereqByte(info.Obsolete);
            r[Civ2Layout.UtDomain] = (byte)info.Domain;
            r[Civ2Layout.UtMove] = (byte)info.Move;
            r[Civ2Layout.UtAttack] = (byte)info.Attack;
            r[Civ2Layout.UtDefense] = (byte)info.Defense;
            r[Civ2Layout.UtHitPoints] = (byte)info.HitPoints;
            r[Civ2Layout.UtFirepower] = (byte)info.Firepower;
            r[Civ2Layout.UtCost] = (byte)info.Cost;
            r[Civ2Layout.UtHold] = (byte)info.Hold;
            r[Civ2Layout.UtPrereq] = PrereqByte(info.Prereq);
        }

        var govs = At((uint)(RvaImprovements + Civ2Layout.DeltaGovernmentNames), GameFacts.GovernmentCount * 4);
        for (int i = 0; i < GameFacts.GovernmentCount; i++)
            BinaryPrimitives.WriteUInt32LittleEndian(govs.Slice(i * 4), GovernmentName(i));

        var leaders = At((uint)(RvaImprovements + Civ2Layout.DeltaLeaders), GameFacts.LeaderCount * Civ2Layout.LeaderSize);
        for (int i = 0; i < GameFacts.LeaderCount; i++)
            BinaryPrimitives.WriteUInt16LittleEndian(leaders.Slice(i * Civ2Layout.LeaderSize + Civ2Layout.LeaderTribe), (ushort)TribeName(i));

        var techs = At(RvaTechs, GameFacts.TechCount * Civ2Layout.TechSize);
        string[] abbreviations = { "AFl", "Alp", "Amp" };
        for (int i = 0; i < GameFacts.TechCount; i++)
        {
            var r = techs.Slice(i * Civ2Layout.TechSize, Civ2Layout.TechSize);
            var info = DefaultRules.Techs[i];
            Encoding.ASCII.GetBytes(i < abbreviations.Length ? abbreviations[i] : $"T{i:00}").CopyTo(r);
            BinaryPrimitives.WriteUInt32LittleEndian(r.Slice(Civ2Layout.TechName), TechName(i));
            r[Civ2Layout.TechCategory] = (byte)info.Category;
            r[Civ2Layout.TechEpoch] = (byte)info.Epoch;
            r[Civ2Layout.TechPrereq1] = PrereqByte(info.Prereq1);
            r[Civ2Layout.TechPrereq2] = PrereqByte(info.Prereq2);
        }
    }

    private static byte PrereqByte(int prereq) =>
        prereq == Civ2Layout.PrereqNone ? (byte)0xFF : prereq == Civ2Layout.PrereqNever ? (byte)0xFE : (byte)prereq;

    /// <summary>Plants the opening of the game's string-lookup routine in the code section, pointing at the pool pointer.</summary>
    private void WritePoolLookup()
    {
        var code = At(TextRva + 0x1ACA5, 32);
        byte[] routine =
        {
            0xA1, 0, 0, 0, 0, 0x89, 0x45, 0xFC, 0x83, 0x7D, 0x08, 0x00, 0x0F, 0x84, 0x34, 0, 0, 0,
            0x8B, 0x45, 0xFC, 0x0F, 0xBE, 0x00, 0x85, 0xC0,
        };
        routine.CopyTo(code);
        BinaryPrimitives.WriteUInt32LittleEndian(code.Slice(1), (uint)Address(RvaStringPool));

        // A second routine of the same shape pointing at a different, shorter pool — the real game has
        // one, and the locator has to pick the pool the rule names are actually in.
        var decoy = At(TextRva + 0x28EE9, 32);
        routine.CopyTo(decoy);
        uint decoySlot = DataRva + 0x15E78;
        BinaryPrimitives.WriteUInt32LittleEndian(decoy.Slice(1), (uint)Address(decoySlot));
        const nuint DecoyPool = 0x04900000;
        var decoyPool = new byte[0x1000];
        Encoding.ASCII.GetBytes("only\0a\0few\0strings\0").CopyTo(decoyPool, 0);
        Memory.Map(DecoyPool, decoyPool);
        BinaryPrimitives.WriteUInt32LittleEndian(At(decoySlot, 4), (uint)DecoyPool);
    }

    private void WriteGame()
    {
        World.Names.CopyTo(At((uint)(RvaImprovements + Civ2Layout.DeltaNames), World.Names.Length));
        World.Civs.CopyTo(At((uint)(RvaImprovements + Civ2Layout.DeltaCivs), World.Civs.Length));
        World.Cities.CopyTo(At((uint)(RvaImprovements + Civ2Layout.DeltaCities), World.Cities.Length));
        World.Header.CopyTo(At((uint)(RvaImprovements + Civ2Layout.DeltaHeader), World.Header.Length));
        World.Units.CopyTo(At((uint)(RvaImprovements + Civ2Layout.DeltaUnits), World.Units.Length));
        World.MapHeader.CopyTo(At(RvaMapHeader, World.MapHeader.Length));
        LoadMap(TilesHeap, ViewsHeap);
    }

    /// <summary>
    /// Allocates the map's heap blocks at the given addresses and points the game's table at them —
    /// called again with new addresses to imitate the game loading another map.
    /// </summary>
    public void LoadMap(nuint tilesAt, nuint viewsAt)
    {
        Memory.Map(tilesAt, (byte[])World.Tiles.Clone());
        BinaryPrimitives.WriteUInt32LittleEndian(At(RvaMapTiles, 4), (uint)tilesAt);
        BinaryPrimitives.WriteUInt32LittleEndian(At(RvaMapTiles + (uint)Civ2Layout.DeltaMapViews, 4), 0);
        for (int c = 1; c < GameFacts.MaxCivs; c++)
        {
            nuint at = viewsAt + (nuint)(c * 0x1000);
            Memory.Map(at, (byte[])World.Views[c].Clone());
            BinaryPrimitives.WriteUInt32LittleEndian(At(RvaMapTiles + (uint)Civ2Layout.DeltaMapViews + (uint)(c * 4), 4), (uint)at);
        }
    }

    /// <summary>What a correct locate of this fake must report for the improvement table.</summary>
    public nuint Improvements => Address(RvaImprovements);
}

/// <summary>A host for row view-models: one editor, a rule set, and a record of what the rows said.</summary>
internal sealed class FakeHost : IGameHost
{
    public GameEditor? Editor { get; set; }
    public RuleSet Rules { get; set; } = RuleSet.Default;
    public ChoiceLists Choices => new(Rules);
    public bool WritesAllowed { get; set; } = true;
    public int HumanCiv { get; set; } = SyntheticWorld.HumanCiv;
    public List<string> Reports { get; } = new();
    public int Edits { get; private set; }

    public string CivName(int civ) => civ == 0 ? "Barbarians" : Rules.TribeName(civ - 1);
    public string CityName(int slot) => $"City{slot}";
    public void Report(string message) => Reports.Add(message);
    public void Edited() => Edits++;
}
