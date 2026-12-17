using System.Buffers.Binary;
using System.Text;

namespace Civilization2MultiplayerGoldTrainer.Game;

/// <summary>
/// Every recovered offset, plus the pure predicates that decide whether a block of bytes is what the
/// offsets claim it is.
///
/// <para>Civilization II keeps its world in plain C structures inside the executable's own data
/// section and <b>writes those structures to disk verbatim</b>: a saved game is the header, then the
/// name records, then the eight civilization records, then the map, the units and the cities, each a
/// straight image of the block in memory. That equivalence was measured, not assumed — a save written
/// by the running game matched process memory byte for byte across every one of those sections — and it
/// is why this one table serves both the live editor and the save editor.</para>
///
/// <para>Confidence markers: <b>[Confirmed]</b> was written into the running game and seen on its own
/// screens, or changed by one of the game's own actions and diffed; <b>[Observed]</b> was read out of a
/// live game and agrees with what the screen showed; <b>[Reported]</b> comes from the community's
/// published notes on the format and has not been exercised here.</para>
/// </summary>
public static class Civ2Layout
{
    /// <summary>Preferred image base of <c>civ2.exe</c>. Only used to turn absolute addresses into RVAs.</summary>
    public const uint ImageBase = 0x00400000;

    // === Static addresses in the known build (5.2.5f, PE timestamp 0x365099B4) ====================
    // Written as VA - ImageBase so a mistyped address cannot silently shift the table.

    /// <summary>Unit type table: 62 records of <see cref="UnitTypeSize"/> bytes. [Confirmed]</summary>
    public const uint RvaUnitTypes = 0x005CFDD8 - ImageBase;

    /// <summary>Seven string-pool indices, one per form of government. [Observed]</summary>
    public const uint RvaGovernmentNames = 0x005D05C0 - ImageBase;

    /// <summary>Eight tribe-name records of <see cref="NameRecordSize"/> bytes. [Confirmed]</summary>
    public const uint RvaNames = 0x005D0918 - ImageBase;

    /// <summary>Improvement table: 67 records of <see cref="ImprovementSize"/> bytes. [Confirmed]</summary>
    public const uint RvaImprovements = 0x005D10A8 - ImageBase;

    /// <summary>Eight civilization records of <see cref="CivSize"/> bytes. [Confirmed]</summary>
    public const uint RvaCivs = 0x005D12C0 - ImageBase;

    /// <summary>256 city records of <see cref="CitySize"/> bytes. [Confirmed]</summary>
    public const uint RvaCities = 0x005D3F60 - ImageBase;

    /// <summary>21 leader records of <see cref="LeaderSize"/> bytes. [Observed]</summary>
    public const uint RvaLeaders = 0x005DA118 - ImageBase;

    /// <summary>The 330-byte game header. [Confirmed]</summary>
    public const uint RvaHeader = 0x005DA708 - ImageBase;

    /// <summary>2,048 unit records of <see cref="UnitSize"/> bytes. [Confirmed]</summary>
    public const uint RvaUnits = 0x005DAD10 - ImageBase;

    /// <summary>100 advance records of <see cref="TechSize"/> bytes, each led by its abbreviation. [Observed]</summary>
    public const uint RvaTechs = 0x005B23C0 - ImageBase;

    /// <summary>Pointer to the string pool every rule name is drawn from. [Confirmed]</summary>
    public const uint RvaStringPool = 0x005C5308 - ImageBase;

    /// <summary>Pointer to the heap block of terrain records (six bytes a square). [Confirmed]</summary>
    public const uint RvaMapTiles = 0x005BEA30 - ImageBase;

    /// <summary>Eight pointers, one per civ, to that civ's view of the map; slot 0 is null. [Confirmed]</summary>
    public const uint RvaMapViews = 0x005BEA58 - ImageBase;

    /// <summary>The seven-word map header. [Confirmed]</summary>
    public const uint RvaMapHeader = 0x0062E660 - ImageBase;

    // === Distances inside the main rules-and-state block =========================================
    // The tables from UnitTypes to Units are laid out by one translation unit, so they keep these
    // distances from one another whatever the build's load addresses are. The structural chain finds
    // the improvement table and derives the rest from it.

    public const int DeltaUnitTypes = unchecked((int)(RvaUnitTypes - RvaImprovements));          // -0x12D0
    public const int DeltaGovernmentNames = unchecked((int)(RvaGovernmentNames - RvaImprovements)); // -0x0AE8
    public const int DeltaNames = unchecked((int)(RvaNames - RvaImprovements));                  // -0x0790
    public const int DeltaCivs = unchecked((int)(RvaCivs - RvaImprovements));                    // +0x0218
    public const int DeltaCities = unchecked((int)(RvaCities - RvaImprovements));                // +0x2EB8
    public const int DeltaLeaders = unchecked((int)(RvaLeaders - RvaImprovements));              // +0x9070
    public const int DeltaHeader = unchecked((int)(RvaHeader - RvaImprovements));                // +0x9660
    public const int DeltaUnits = unchecked((int)(RvaUnits - RvaImprovements));                  // +0x9C68

    /// <summary>Distance from the terrain pointer to the eight view pointers.</summary>
    public const int DeltaMapViews = unchecked((int)(RvaMapViews - RvaMapTiles));               // +0x28

    // === Game header (330 bytes; save offset = 12 + field) =======================================

    public const int HeaderSize = 0x14A;

    /// <summary>Byte holding the "cheat menu is enabled" bit. [Confirmed] — set and cleared by Ctrl+K.</summary>
    public const int HdrCheatMenuByte = 0x03;
    public const byte HdrCheatMenuBit = 0x80;

    /// <summary>
    /// Byte holding the "cheat mode has been used" marker. [Confirmed] — set the first time cheat mode
    /// is enabled ("this will be recorded in your game score") and left set when it is switched off.
    /// </summary>
    public const int HdrCheatUsedByte = 0x08;
    public const byte HdrCheatUsedBit = 0x10;

    /// <summary>Turns elapsed, uint16. [Confirmed]</summary>
    public const int HdrTurn = 0x10;

    /// <summary>Game year, int16, negative for B.C. [Confirmed]</summary>
    public const int HdrYear = 0x12;

    /// <summary>Slot of the unit waiting for orders, int16. [Observed]</summary>
    public const int HdrActiveUnit = 0x16;

    /// <summary>Civ slot the human is playing. [Confirmed]</summary>
    public const int HdrHumanCiv = 0x1B;

    /// <summary>
    /// The game's own "reveal map" switch. [Confirmed] — it is the single byte Cheat ▸ Reveal Map ▸
    /// Entire Map changes (0 → 1), and it is a display flag: no square becomes explored.
    /// </summary>
    public const int HdrRevealMap = 0x1F;

    /// <summary>Difficulty level, 0 Chieftain … 5 Deity. [Observed]</summary>
    public const int HdrDifficulty = 0x20;

    /// <summary>Barbarian activity, 0–3. [Observed]</summary>
    public const int HdrBarbarians = 0x21;

    /// <summary>Bit N set while civ N is still in the game. [Observed]</summary>
    public const int HdrCivsAlive = 0x22;

    /// <summary>Bit N set when civ N is played by a human. [Confirmed]</summary>
    public const int HdrHumanMask = 0x23;

    /// <summary>Unit slots in use (dead units keep their slot), uint16. [Confirmed]</summary>
    public const int HdrUnitCount = 0x2E;

    /// <summary>City slots in use, uint16. [Confirmed]</summary>
    public const int HdrCityCount = 0x30;

    /// <summary>One byte per advance: the civ that discovered it first, 0 if nobody. [Reported]</summary>
    public const int HdrTechFirstCiv = 0x36;

    /// <summary>
    /// One byte per advance: bit N set when civ N knows it. [Confirmed] — the game's own Technology
    /// Advance cheat set exactly this bit alongside the civ record's own.
    /// </summary>
    public const int HdrTechKnownMask = 0x9A;

    /// <summary>
    /// 28 int16, one per wonder: the slot of the city that holds it, -1 while unbuilt. [Confirmed] —
    /// writing 0 to the first entry put the Pyramids in city 0's improvement list.
    /// </summary>
    public const int HdrWonderCity = 0xFE;

    /// <summary>Value of a wonder entry nobody has built.</summary>
    public const short WonderUnbuilt = -1;

    // === Tribe-name record (242 bytes) ===========================================================

    public const int NameRecordSize = 242;
    public const int NameLeader = 2;        // char[24]  [Confirmed] — "Caesar"
    public const int NameTribe = 26;        // char[24]  [Reported]
    public const int NameAdjective = 50;    // char[24]  [Reported]
    public const int NameFieldLength = 24;

    // === Civilization record (1,428 bytes) =======================================================

    public const int CivSize = 0x594;

    /// <summary>Treasury, int32. [Confirmed] — 50 → 12,345 appeared on the status panel.</summary>
    public const int CivGold = 0x02;

    /// <summary>Index into the leader table, uint16. [Observed] — matches the tribe each slot plays.</summary>
    public const int CivLeader = 0x06;

    /// <summary>Research points banked toward the current advance, int16. [Confirmed]</summary>
    public const int CivBeakers = 0x08;

    /// <summary>Advance being researched, int16; -1 makes the game ask for a new goal. [Confirmed]</summary>
    public const int CivResearching = 0x0A;

    /// <summary>Number of advances acquired, one byte. [Confirmed] — incremented by the game's own grant.</summary>
    public const int CivTechCount = 0x10;

    /// <summary>Science rate in tenths. [Confirmed] — 6 while the panel read 4.0.6.</summary>
    public const int CivScienceRate = 0x13;

    /// <summary>Tax rate in tenths. [Confirmed] — 4 while the panel read 4.0.6. Luxury is the remainder.</summary>
    public const int CivTaxRate = 0x14;

    /// <summary>Form of government, 0 Anarchy … 6 Democracy. [Observed]</summary>
    public const int CivGovernment = 0x15;

    /// <summary>Advances known, a 100-bit field, advance N at bit N. [Confirmed]</summary>
    public const int CivTechBits = 0x58;
    public const int CivTechBitsLength = 13;

    /// <summary>
    /// One byte per advance: 0xFF while unknown, something else once acquired. [Confirmed] — the game's
    /// own grant wrote 0 here.
    /// </summary>
    public const int CivTechSource = 0x74;
    public const byte TechSourceUnknown = 0xFF;
    public const byte TechSourceGranted = 0x00;

    /// <summary>How much of a civ record the poll loop reads: everything the trainer shows sits before this.</summary>
    public const int CivLiveLength = CivTechSource + GameFacts.TechCount;

    // === City record (88 bytes) ==================================================================

    public const int CitySize = 0x58;
    public const int CityX = 0x00;              // int16  [Confirmed]
    public const int CityY = 0x02;              // int16  [Confirmed]
    public const int CityOwner = 0x08;          // byte   [Confirmed]

    /// <summary>City size. [Confirmed] — 1 → 5 showed five citizens and "150,000" on the city screen.</summary>
    public const int CityPopulation = 0x09;

    /// <summary>Food box, int16. [Confirmed]</summary>
    public const int CityFood = 0x1A;

    /// <summary>Shield box, int16. [Confirmed] — 30 filled three rows on the city screen.</summary>
    public const int CityShields = 0x1C;

    /// <summary>City name, 16 bytes, NUL-padded. [Confirmed]</summary>
    public const int CityName = 0x20;
    public const int CityNameLength = 16;

    /// <summary>
    /// Buildings owned, improvement N at bit N (bit 0 is unused). [Confirmed] — setting bits 2–4 added
    /// Barracks, Granary and Temple to the city screen.
    /// </summary>
    public const int CityImprovements = 0x34;
    public const int CityImprovementsLength = 5;

    /// <summary>
    /// What the city is building, signed: a unit type id when zero or above, minus the improvement id
    /// when negative. [Observed] for units, [Reported] for improvements.
    /// </summary>
    public const int CityBuilding = 0x39;

    /// <summary>Per-turn food and shield production as last computed. [Observed]</summary>
    public const int CityFoodPerTurn = 0x50;
    public const int CityShieldsPerTurn = 0x51;

    /// <summary>City serial number, int32; zero in a slot no city occupies. [Observed]</summary>
    public const int CityId = 0x54;

    // === Unit record (32 bytes) ==================================================================

    public const int UnitSize = 0x20;
    public const int UnitX = 0x00;              // int16  [Confirmed]
    public const int UnitY = 0x02;              // int16  [Confirmed]

    /// <summary>Attribute word. [Confirmed] for the veteran bit.</summary>
    public const int UnitAttributes = 0x04;
    public const ushort UnitVeteranBit = 0x2000;

    public const int UnitType = 0x06;           // byte   [Confirmed]
    public const int UnitOwner = 0x07;          // byte   [Confirmed]

    /// <summary>
    /// Movement <i>spent</i> this turn, in parts of a square. [Confirmed] — a Warriors that had used
    /// its move was given it back by writing zero.
    /// </summary>
    public const int UnitMovesSpent = 0x08;

    /// <summary>Hit points <i>lost</i>. [Confirmed] — zero is an undamaged unit.</summary>
    public const int UnitHpLost = 0x0A;

    /// <summary>Current order, signed; -1 is none, 1 fortifying, 2 fortified, 3 sleeping. [Observed]</summary>
    public const int UnitOrders = 0x0F;

    /// <summary>Home city slot, 0xFF for none. [Observed]</summary>
    public const int UnitHomeCity = 0x10;

    /// <summary>Unit serial number, int32; zero in a slot whose unit is dead. [Confirmed]</summary>
    public const int UnitId = 0x1A;

    // === Map =====================================================================================

    /// <summary>Seven uint16: twice the width, the height, the square count, flat-earth flag, seed, and the two locator-map dimensions.</summary>
    public const int MapHeaderSize = 14;
    public const int MapWidth2 = 0;
    public const int MapHeight = 2;
    public const int MapArea = 4;
    public const int MapLocatorWidth = 10;
    public const int MapLocatorHeight = 12;

    public const int TileSize = 6;
    public const int TileTerrain = 0;        // low nibble terrain 0–10, 0x80 river
    public const int TileImprovements = 1;   // 0x01 unit present, 0x02 city, 0x04 irrigation, 0x08 mine, 0x10 road …
    public const int TileVisibility = 4;     // bit N set once civ N has seen the square  [Confirmed]
    public const int TileOwner = 5;          // high nibble: civ occupying the square, 0xF for none

    public const byte TerrainTypeMask = 0x0F;
    public const int TerrainTypeCount = 11;

    /// <summary>The block the save file carries between the locator map and the units.</summary>
    public const int SaveBodyTableSize = 1024;

    // === Rule tables (in memory only) ============================================================

    public const int UnitTypeSize = 20;
    public const int UtName = 0;             // uint32 string-pool index
    public const int UtObsolete = 8;         // advance id, 0xFF none
    public const int UtDomain = 9;           // 0 land, 1 air, 2 sea
    public const int UtMove = 10;            // parts of a square
    public const int UtAttack = 12;
    public const int UtDefense = 13;
    public const int UtHitPoints = 14;
    public const int UtFirepower = 15;
    public const int UtCost = 16;
    public const int UtHold = 17;
    public const int UtPrereq = 19;

    public const int ImprovementSize = 8;
    public const int ImpName = 0;            // uint32 string-pool index
    public const int ImpCost = 4;
    public const int ImpUpkeep = 5;
    public const int ImpPrereq = 6;

    public const int TechSize = 16;
    public const int TechAbbr = 0;           // char[4]
    public const int TechName = 4;           // uint32 string-pool index
    public const int TechCategory = 12;
    public const int TechEpoch = 13;
    public const int TechPrereq1 = 14;
    public const int TechPrereq2 = 15;

    public const int LeaderSize = 0x30;
    public const int LeaderTribe = 0x0C;     // uint16 string-pool index of the plural tribe name

    /// <summary>"nil" in a prerequisite column: nothing is needed.</summary>
    public const int PrereqNone = -1;

    /// <summary>"no" in a prerequisite column: the entry can never be had.</summary>
    public const int PrereqNever = -2;

    // === Save file ===============================================================================

    /// <summary>The ten signature bytes every Civilization II save and scenario starts with.</summary>
    public static ReadOnlySpan<byte> SaveSignature => "CIVILIZE\0\x1A"u8;

    /// <summary>Format version of Multiplayer Gold Edition saves, at file offset 10.</summary>
    public const ushort SaveVersionMge = 0x002C;

    public const int SaveVersionOffset = 10;
    public const int SaveHeaderOffset = 12;
    public const int SaveNamesOffset = SaveHeaderOffset + HeaderSize;                       // 342
    public const int SaveCivsOffset = SaveNamesOffset + GameFacts.MaxCivs * NameRecordSize; // 2278
    public const int SaveMapHeaderOffset = SaveCivsOffset + GameFacts.MaxCivs * CivSize;    // 13702
    public const int SaveMapOffset = SaveMapHeaderOffset + MapHeaderSize;                   // 13716

    // === Little-endian accessors =================================================================

    public static ushort U16(ReadOnlySpan<byte> b, int o) => BinaryPrimitives.ReadUInt16LittleEndian(b.Slice(o, 2));
    public static short I16(ReadOnlySpan<byte> b, int o) => BinaryPrimitives.ReadInt16LittleEndian(b.Slice(o, 2));
    public static int I32(ReadOnlySpan<byte> b, int o) => BinaryPrimitives.ReadInt32LittleEndian(b.Slice(o, 4));
    public static uint U32(ReadOnlySpan<byte> b, int o) => BinaryPrimitives.ReadUInt32LittleEndian(b.Slice(o, 4));

    public static byte[] Bytes(short v) { var b = new byte[2]; BinaryPrimitives.WriteInt16LittleEndian(b, v); return b; }
    public static byte[] Bytes(ushort v) { var b = new byte[2]; BinaryPrimitives.WriteUInt16LittleEndian(b, v); return b; }
    public static byte[] Bytes(int v) { var b = new byte[4]; BinaryPrimitives.WriteInt32LittleEndian(b, v); return b; }

    /// <summary>Decodes a NUL-padded Latin-1 field.</summary>
    public static string Text(ReadOnlySpan<byte> field)
    {
        int end = field.IndexOf((byte)0);
        if (end < 0) end = field.Length;
        return Encoding.Latin1.GetString(field[..end]);
    }

    /// <summary>
    /// Encodes text into a NUL-padded field of exactly <paramref name="length"/> bytes, always leaving
    /// room for the terminator. Returns null when a character cannot be stored in one byte.
    /// </summary>
    public static byte[]? EncodeText(string text, int length)
    {
        if (text.Length > length - 1) return null;
        var field = new byte[length];
        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];
            if (c < 0x20 || c > 0xFF) return null;
            field[i] = (byte)c;
        }
        return field;
    }

    // === Bit fields ==============================================================================

    /// <summary>Whether bit <paramref name="index"/> is set in a little-endian bit field.</summary>
    public static bool Bit(ReadOnlySpan<byte> field, int index) =>
        index >= 0 && index >> 3 < field.Length && (field[index >> 3] & (1 << (index & 7))) != 0;

    /// <summary>Number of set bits among the first <paramref name="count"/> of a bit field.</summary>
    public static int CountBits(ReadOnlySpan<byte> field, int count)
    {
        int n = 0;
        for (int i = 0; i < count; i++) if (Bit(field, i)) n++;
        return n;
    }

    // === Map arithmetic ==========================================================================

    /// <summary>
    /// Whether (x, y) names a square. Civilization II's map is a diamond grid stored as staggered rows,
    /// so only coordinates whose sum is even exist.
    /// </summary>
    public static bool IsMapSquare(int x, int y, int width2, int height) =>
        x >= 0 && y >= 0 && x < width2 && y < height && ((x + y) & 1) == 0;

    /// <summary>Index of square (x, y) in the terrain block: half the x, plus a row of half-width squares per y.</summary>
    public static int TileIndex(int x, int y, int width2) => (x >> 1) + y * (width2 >> 1);

    // === Predicates ==============================================================================

    /// <summary>Whether seven words read as a map header: an even doubled width and an area that is exactly width × height.</summary>
    public static bool ValidateMapHeader(ReadOnlySpan<byte> h)
    {
        if (h.Length < MapHeaderSize) return false;
        int w2 = U16(h, MapWidth2), height = U16(h, MapHeight), area = U16(h, MapArea);
        if (w2 < 8 || height < 8 || (w2 & 1) != 0) return false;
        if (w2 > 1024 || height > 1024) return false;
        return area == (w2 >> 1) * height;
    }

    /// <summary>
    /// Whether a block is the improvement table: 67 records whose name indices run consecutively. The
    /// game numbers its rule strings as it loads them, so the run is a property of the loader rather
    /// than of any one ruleset, and nothing else in the data section looks like it.
    /// </summary>
    public static bool ValidateImprovementTable(ReadOnlySpan<byte> table) =>
        HasConsecutiveNames(table, ImprovementSize, ImpName, GameFacts.ImprovementCount);

    /// <summary>Whether a block is the unit type table: 62 records with consecutive names and a legal domain each.</summary>
    public static bool ValidateUnitTypeTable(ReadOnlySpan<byte> table)
    {
        if (!HasConsecutiveNames(table, UnitTypeSize, UtName, GameFacts.UnitTypeCount)) return false;
        for (int i = 0; i < GameFacts.UnitTypeCount; i++)
            if (table[i * UnitTypeSize + UtDomain] > 2) return false;
        return true;
    }

    /// <summary>Whether a block is the advance table: 100 records with consecutive names.</summary>
    public static bool ValidateTechTable(ReadOnlySpan<byte> table) =>
        HasConsecutiveNames(table, TechSize, TechName, GameFacts.TechCount);

    private static bool HasConsecutiveNames(ReadOnlySpan<byte> table, int stride, int nameOffset, int count)
    {
        if (table.Length < stride * count) return false;
        uint first = U32(table, nameOffset);
        if (first == 0 || first > 0xFFFF) return false;
        for (int i = 1; i < count; i++)
            if (U32(table, i * stride + nameOffset) != first + (uint)i) return false;
        return true;
    }

    /// <summary>
    /// Whether a header describes a game in progress. At the main menu the block is not a game: no human
    /// civ, or one that is not among the living. This is what separates "the game is not loaded" from
    /// "this is not the game".
    /// </summary>
    public static bool ValidateHeader(ReadOnlySpan<byte> h)
    {
        if (h.Length < HeaderSize) return false;
        int human = h[HdrHumanCiv];
        if (human < 1 || human >= GameFacts.MaxCivs) return false;
        if ((h[HdrCivsAlive] & (1 << human)) == 0) return false;
        if ((h[HdrHumanMask] & (1 << human)) == 0) return false;
        if (h[HdrDifficulty] >= GameFacts.Difficulties.Length) return false;
        if (U16(h, HdrUnitCount) > GameFacts.MaxUnits) return false;
        if (U16(h, HdrCityCount) > GameFacts.MaxCities) return false;
        return true;
    }

    /// <summary>Whether a civ record is internally consistent: a real government and rates that fit in ten tenths.</summary>
    public static bool ValidateCiv(ReadOnlySpan<byte> civ)
    {
        if (civ.Length < CivLiveLength) return false;
        if (civ[CivGovernment] >= GameFacts.GovernmentCount) return false;
        int science = civ[CivScienceRate], tax = civ[CivTaxRate];
        return science <= GameFacts.RateTotal && tax <= GameFacts.RateTotal && science + tax <= GameFacts.RateTotal;
    }

    /// <summary>Whether a city slot holds a city: a serial number, a size, an owner and a position on the map.</summary>
    public static bool IsLiveCity(ReadOnlySpan<byte> city, int width2, int height)
    {
        if (city.Length < CitySize) return false;
        if (I32(city, CityId) == 0 || city[CityPopulation] == 0) return false;
        if (city[CityOwner] >= GameFacts.MaxCivs) return false;
        return IsMapSquare(I16(city, CityX), I16(city, CityY), width2, height);
    }

    /// <summary>
    /// Whether a unit slot holds a living unit. A dead unit keeps its slot with a zero serial number and
    /// an off-map position, so the slot count in the header is not a count of units.
    /// </summary>
    public static bool IsLiveUnit(ReadOnlySpan<byte> unit, int width2, int height)
    {
        if (unit.Length < UnitSize) return false;
        if (I32(unit, UnitId) == 0) return false;
        if (unit[UnitOwner] >= GameFacts.MaxCivs || unit[UnitType] >= GameFacts.UnitTypeCount) return false;
        return IsMapSquare(I16(unit, UnitX), I16(unit, UnitY), width2, height);
    }

    /// <summary>Number of humans the header says are playing. More than one means hot-seat or network play.</summary>
    public static int HumanCount(ReadOnlySpan<byte> header) =>
        System.Numerics.BitOperations.PopCount((uint)header[HdrHumanMask]);
}
