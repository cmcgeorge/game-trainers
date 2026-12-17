namespace Civilization2MultiplayerGoldTrainer.Game;

/// <summary>Dimensions of the loaded map.</summary>
public readonly record struct MapSize(int Width2, int Height, int Area);

/// <summary>
/// Every edit the trainer makes, written once against <see cref="IGameImage"/> so the same code edits a
/// running game and a save file.
///
/// <para>Each operation follows read-validate-write: it re-reads the record it is about to touch,
/// refuses unless that record still looks like what it is supposed to be, and then writes only the
/// bytes the field owns. A city founded, a unit killed or a different game loaded between the screen
/// being drawn and the button being clicked therefore costs a refused edit, never a stray write.</para>
///
/// <para>Compound edits reproduce what the game itself does. Granting an advance is five writes because
/// the game's own Technology Advance cheat, diffed against a snapshot, changed exactly those five
/// things.</para>
/// </summary>
public sealed class GameEditor
{
    public IGameImage Image { get; }

    public GameEditor(IGameImage image) => Image = image;

    // --- reads -----------------------------------------------------------------------------------

    /// <summary>The 330-byte header, or a short array when it cannot be read.</summary>
    public byte[] Header() => Image.Read(GameRegion.Header, 0, Civ2Layout.HeaderSize);

    /// <summary>The live prefix of one civilization record.</summary>
    public byte[] Civ(int civ) =>
        IsCiv(civ) ? Image.Read(GameRegion.Civs, civ * Civ2Layout.CivSize, Civ2Layout.CivLiveLength) : Array.Empty<byte>();

    /// <summary>One city record.</summary>
    public byte[] City(int slot) =>
        slot is >= 0 and < GameFacts.MaxCities
            ? Image.Read(GameRegion.Cities, slot * Civ2Layout.CitySize, Civ2Layout.CitySize)
            : Array.Empty<byte>();

    /// <summary>One unit record.</summary>
    public byte[] Unit(int slot) =>
        slot is >= 0 and < GameFacts.MaxUnits
            ? Image.Read(GameRegion.Units, slot * Civ2Layout.UnitSize, Civ2Layout.UnitSize)
            : Array.Empty<byte>();

    /// <summary>The loaded map's dimensions, or null when no map is loaded.</summary>
    public MapSize? Map()
    {
        byte[] h = Image.Read(GameRegion.MapHeader, 0, Civ2Layout.MapHeaderSize);
        if (!Civ2Layout.ValidateMapHeader(h)) return null;
        return new MapSize(Civ2Layout.U16(h, Civ2Layout.MapWidth2), Civ2Layout.U16(h, Civ2Layout.MapHeight),
                           Civ2Layout.U16(h, Civ2Layout.MapArea));
    }

    private static bool IsCiv(int civ) => civ is >= 0 and < GameFacts.MaxCivs;

    private bool WriteHeader(int offset, byte[] data) => Image.Write(GameRegion.Header, offset, data);
    private bool WriteCiv(int civ, int offset, byte[] data) => Image.Write(GameRegion.Civs, civ * Civ2Layout.CivSize + offset, data);
    private bool WriteCity(int slot, int offset, byte[] data) => Image.Write(GameRegion.Cities, slot * Civ2Layout.CitySize + offset, data);
    private bool WriteUnit(int slot, int offset, byte[] data) => Image.Write(GameRegion.Units, slot * Civ2Layout.UnitSize + offset, data);

    // --- header ----------------------------------------------------------------------------------

    /// <summary>
    /// Sets or clears the game's own reveal-map switch — the byte Cheat ▸ Reveal Map ▸ Entire Map
    /// writes. It changes what is drawn, not what has been explored, and the game redraws on its next
    /// map refresh.
    /// </summary>
    public bool SetRevealMap(bool on)
    {
        byte[] h = Header();
        if (!Civ2Layout.ValidateHeader(h)) return false;
        return WriteHeader(Civ2Layout.HdrRevealMap, new[] { (byte)(on ? 1 : 0) });
    }

    /// <summary>
    /// Clears the "cheat mode has been used" marker the game sets the first time its own cheat menu is
    /// enabled. Only that one bit is touched.
    /// </summary>
    public bool ClearCheatMarker()
    {
        byte[] h = Header();
        if (!Civ2Layout.ValidateHeader(h)) return false;
        byte value = (byte)(h[Civ2Layout.HdrCheatUsedByte] & ~Civ2Layout.HdrCheatUsedBit);
        return WriteHeader(Civ2Layout.HdrCheatUsedByte, new[] { value });
    }

    // --- civilizations ---------------------------------------------------------------------------

    private bool ValidCiv(int civ, out byte[] record)
    {
        record = Civ(civ);
        return Civ2Layout.ValidateCiv(record);
    }

    /// <summary>Sets a treasury. Refuses anything outside 0–30,000, the range the game itself keeps.</summary>
    public bool SetGold(int civ, int gold)
    {
        if (gold < 0 || gold > GameFacts.MaxTreasury) return false;
        return ValidCiv(civ, out _) && WriteCiv(civ, Civ2Layout.CivGold, Civ2Layout.Bytes(gold));
    }

    /// <summary>Sets the research points banked toward the current advance.</summary>
    public bool SetBeakers(int civ, int beakers)
    {
        if (beakers < 0 || beakers > short.MaxValue) return false;
        return ValidCiv(civ, out _) && WriteCiv(civ, Civ2Layout.CivBeakers, Civ2Layout.Bytes((short)beakers));
    }

    /// <summary>Sets the advance being researched; -1 makes the game ask for a new goal at the next turn.</summary>
    public bool SetResearching(int civ, int tech)
    {
        if (tech < -1 || tech >= GameFacts.TechCount) return false;
        return ValidCiv(civ, out _) && WriteCiv(civ, Civ2Layout.CivResearching, Civ2Layout.Bytes((short)tech));
    }

    /// <summary>Sets the tax and science rates in tenths. Luxury is whatever is left of ten.</summary>
    public bool SetRates(int civ, int tax, int science)
    {
        if (tax < 0 || science < 0 || tax + science > GameFacts.RateTotal) return false;
        if (!ValidCiv(civ, out _)) return false;
        // Two adjacent bytes, written together so the game never sees a pair that totals more than ten.
        return WriteCiv(civ, Civ2Layout.CivScienceRate, new[] { (byte)science, (byte)tax });
    }

    /// <summary>Sets the form of government.</summary>
    public bool SetGovernment(int civ, int government)
    {
        if (government < 0 || government >= GameFacts.GovernmentCount) return false;
        return ValidCiv(civ, out _) && WriteCiv(civ, Civ2Layout.CivGovernment, new[] { (byte)government });
    }

    /// <summary>Whether a civ record has advance <paramref name="tech"/>.</summary>
    public static bool HasTech(ReadOnlySpan<byte> civRecord, int tech) =>
        civRecord.Length >= Civ2Layout.CivTechBits + Civ2Layout.CivTechBitsLength &&
        Civ2Layout.Bit(civRecord.Slice(Civ2Layout.CivTechBits, Civ2Layout.CivTechBitsLength), tech);

    /// <summary>
    /// Gives a civilization an advance, the way the game does it: the bit in the civ's own field, the
    /// per-advance slot, the count of advances acquired, and the civ's bit in the header's
    /// "who knows this" table. If the civ was researching that very advance its goal is cleared, so the
    /// game asks for a new one instead of discovering it a second time. Already known is success.
    /// </summary>
    public bool GrantTech(int civ, int tech)
    {
        if (civ < 1 || tech < 0 || tech >= GameFacts.TechCount) return false;
        if (!ValidCiv(civ, out byte[] record)) return false;
        if (HasTech(record, tech)) return true;

        byte[] header = Header();
        if (!Civ2Layout.ValidateHeader(header)) return false;

        int at = Civ2Layout.CivTechBits + (tech >> 3);
        if (!WriteCiv(civ, at, new[] { (byte)(record[at] | (1 << (tech & 7))) })) return false;
        if (!WriteCiv(civ, Civ2Layout.CivTechSource + tech, new[] { Civ2Layout.TechSourceGranted })) return false;

        byte count = record[Civ2Layout.CivTechCount];
        if (count < byte.MaxValue && !WriteCiv(civ, Civ2Layout.CivTechCount, new[] { (byte)(count + 1) })) return false;

        byte mask = (byte)(header[Civ2Layout.HdrTechKnownMask + tech] | (1 << civ));
        if (!WriteHeader(Civ2Layout.HdrTechKnownMask + tech, new[] { mask })) return false;

        if (Civ2Layout.I16(record, Civ2Layout.CivResearching) == tech)
            return WriteCiv(civ, Civ2Layout.CivResearching, Civ2Layout.Bytes((short)-1));
        return true;
    }

    /// <summary>Takes an advance away again: the exact reverse of <see cref="GrantTech"/>. Not known is success.</summary>
    public bool RevokeTech(int civ, int tech)
    {
        if (civ < 1 || tech < 0 || tech >= GameFacts.TechCount) return false;
        if (!ValidCiv(civ, out byte[] record)) return false;
        if (!HasTech(record, tech)) return true;

        byte[] header = Header();
        if (!Civ2Layout.ValidateHeader(header)) return false;

        int at = Civ2Layout.CivTechBits + (tech >> 3);
        if (!WriteCiv(civ, at, new[] { (byte)(record[at] & ~(1 << (tech & 7))) })) return false;
        if (!WriteCiv(civ, Civ2Layout.CivTechSource + tech, new[] { Civ2Layout.TechSourceUnknown })) return false;

        byte count = record[Civ2Layout.CivTechCount];
        if (count > 0 && !WriteCiv(civ, Civ2Layout.CivTechCount, new[] { (byte)(count - 1) })) return false;

        byte mask = (byte)(header[Civ2Layout.HdrTechKnownMask + tech] & ~(1 << civ));
        return WriteHeader(Civ2Layout.HdrTechKnownMask + tech, new[] { mask });
    }

    // --- cities ----------------------------------------------------------------------------------

    private bool ValidCity(int slot, out byte[] record)
    {
        record = City(slot);
        return Map() is { } map && Civ2Layout.IsLiveCity(record, map.Width2, map.Height);
    }

    /// <summary>Sets a city's size. The game reassigns the citizens the next time it works the city.</summary>
    public bool SetCitySize(int slot, int size)
    {
        if (size < 1 || size > GameFacts.MaxCitySize) return false;
        return ValidCity(slot, out _) && WriteCity(slot, Civ2Layout.CityPopulation, new[] { (byte)size });
    }

    /// <summary>Sets the food box.</summary>
    public bool SetCityFood(int slot, int food)
    {
        if (food < 0 || food > GameFacts.MaxBox) return false;
        return ValidCity(slot, out _) && WriteCity(slot, Civ2Layout.CityFood, Civ2Layout.Bytes((short)food));
    }

    /// <summary>Sets the shield box.</summary>
    public bool SetCityShields(int slot, int shields)
    {
        if (shields < 0 || shields > GameFacts.MaxBox) return false;
        return ValidCity(slot, out _) && WriteCity(slot, Civ2Layout.CityShields, Civ2Layout.Bytes((short)shields));
    }

    /// <summary>
    /// Renames a city. The whole 16-byte field is rewritten, NUL-padded, so nothing of a longer old
    /// name survives behind a shorter new one.
    /// </summary>
    public bool SetCityName(int slot, string name)
    {
        if (name.Trim().Length == 0) return false;
        byte[]? field = Civ2Layout.EncodeText(name.Trim(), Civ2Layout.CityNameLength);
        return field != null && ValidCity(slot, out _) && WriteCity(slot, Civ2Layout.CityName, field);
    }

    /// <summary>Sets what a city is building: a unit type id, or minus an improvement id.</summary>
    public bool SetCityBuilding(int slot, int building)
    {
        if (building >= GameFacts.UnitTypeCount || building <= -GameFacts.ImprovementCount) return false;
        return ValidCity(slot, out _) && WriteCity(slot, Civ2Layout.CityBuilding, new[] { unchecked((byte)(sbyte)building) });
    }

    /// <summary>Whether a city record owns building <paramref name="improvement"/> (1–38).</summary>
    public static bool HasImprovement(ReadOnlySpan<byte> cityRecord, int improvement) =>
        cityRecord.Length >= Civ2Layout.CitySize &&
        Civ2Layout.Bit(cityRecord.Slice(Civ2Layout.CityImprovements, Civ2Layout.CityImprovementsLength), improvement);

    /// <summary>
    /// Adds or removes a city building. Wonders are not buildings — they are held in the header's
    /// wonder table and go through <see cref="SetWonderCity"/>.
    /// </summary>
    public bool SetCityImprovement(int slot, int improvement, bool owned)
    {
        if (improvement < 1 || improvement >= GameFacts.FirstWonderId) return false;
        if (!ValidCity(slot, out byte[] record)) return false;
        int at = Civ2Layout.CityImprovements + (improvement >> 3);
        byte bit = (byte)(1 << (improvement & 7));
        byte value = owned ? (byte)(record[at] | bit) : (byte)(record[at] & ~bit);
        return value == record[at] || WriteCity(slot, at, new[] { value });
    }

    /// <summary>Slot of the city holding wonder <paramref name="wonder"/> (0–27), or -1 while unbuilt.</summary>
    public static int WonderCity(ReadOnlySpan<byte> header, int wonder) =>
        header.Length >= Civ2Layout.HeaderSize && wonder is >= 0 and < GameFacts.WonderCount
            ? Civ2Layout.I16(header, Civ2Layout.HdrWonderCity + wonder * 2)
            : Civ2Layout.WonderUnbuilt;

    /// <summary>
    /// Puts a wonder in a city, or with a slot of -1 returns it to "not yet built". A wonder lives in
    /// exactly one place, so moving one is this single write.
    /// </summary>
    public bool SetWonderCity(int wonder, int citySlot)
    {
        if (wonder < 0 || wonder >= GameFacts.WonderCount) return false;
        if (citySlot != Civ2Layout.WonderUnbuilt && !ValidCity(citySlot, out _)) return false;
        if (!Civ2Layout.ValidateHeader(Header())) return false;
        return WriteHeader(Civ2Layout.HdrWonderCity + wonder * 2, Civ2Layout.Bytes((short)citySlot));
    }

    // --- units -----------------------------------------------------------------------------------

    private bool ValidUnit(int slot, out byte[] record)
    {
        record = Unit(slot);
        return Map() is { } map && Civ2Layout.IsLiveUnit(record, map.Width2, map.Height);
    }

    /// <summary>Sets hit points lost; zero is a full heal.</summary>
    public bool SetUnitHpLost(int slot, int lost)
    {
        if (lost < 0 || lost > byte.MaxValue) return false;
        return ValidUnit(slot, out _) && WriteUnit(slot, Civ2Layout.UnitHpLost, new[] { (byte)lost });
    }

    /// <summary>Sets movement spent this turn; zero gives the unit its whole move back.</summary>
    public bool SetUnitMovesSpent(int slot, int spent)
    {
        if (spent < 0 || spent > byte.MaxValue) return false;
        return ValidUnit(slot, out _) && WriteUnit(slot, Civ2Layout.UnitMovesSpent, new[] { (byte)spent });
    }

    /// <summary>Sets or clears veteran status, leaving every other attribute bit as the game has it.</summary>
    public bool SetUnitVeteran(int slot, bool veteran)
    {
        if (!ValidUnit(slot, out byte[] record)) return false;
        ushort attributes = Civ2Layout.U16(record, Civ2Layout.UnitAttributes);
        ushort value = veteran
            ? (ushort)(attributes | Civ2Layout.UnitVeteranBit)
            : (ushort)(attributes & ~Civ2Layout.UnitVeteranBit);
        return value == attributes || WriteUnit(slot, Civ2Layout.UnitAttributes, Civ2Layout.Bytes(value));
    }

    /// <summary>
    /// Changes what a unit is. Damage is cleared with it, because hit points come from the type and a
    /// wounded unit rewritten as a frailer one could otherwise be past dead.
    /// </summary>
    public bool SetUnitType(int slot, int type)
    {
        if (type < 0 || type >= GameFacts.UnitTypeCount) return false;
        if (!ValidUnit(slot, out byte[] record)) return false;
        if (record[Civ2Layout.UnitType] == type) return true;
        return WriteUnit(slot, Civ2Layout.UnitType, new[] { (byte)type }) &&
               WriteUnit(slot, Civ2Layout.UnitHpLost, new byte[] { 0 });
    }

    // --- map -------------------------------------------------------------------------------------

    /// <summary>
    /// Marks every square as explored by <paramref name="civ"/> and brings that civ's view of the map
    /// up to date. Unlike the reveal switch this is permanent. Confirmed live: with the switch off the
    /// game then draws the whole world's terrain — but not rival cities or units, which it shows only
    /// once one of the civ's own units has seen them. Returns the number of squares newly explored, or
    /// -1 if the map could not be read or a write was refused.
    /// </summary>
    public int ExploreMap(int civ)
    {
        if (civ < 1 || civ >= GameFacts.MaxCivs) return -1;
        if (Map() is not { } map) return -1;

        byte[] tiles = Image.Read(GameRegion.Tiles, 0, map.Area * Civ2Layout.TileSize);
        if (tiles.Length != map.Area * Civ2Layout.TileSize) return -1;

        byte bit = (byte)(1 << civ);
        var view = new byte[map.Area];
        int explored = 0;
        for (int i = 0; i < map.Area; i++)
        {
            int at = i * Civ2Layout.TileSize;
            if ((tiles[at + Civ2Layout.TileTerrain] & Civ2Layout.TerrainTypeMask) >= Civ2Layout.TerrainTypeCount) return -1;
            view[i] = tiles[at + Civ2Layout.TileImprovements];

            byte seen = tiles[at + Civ2Layout.TileVisibility];
            if ((seen & bit) != 0) continue;
            // One byte per square rather than the block in one write: only the visibility byte is the
            // trainer's to change, and the game may be moving a unit across the others.
            if (!Image.Write(GameRegion.Tiles, at + Civ2Layout.TileVisibility, new[] { (byte)(seen | bit) })) return -1;
            explored++;
        }

        return Image.Write(GameRegions.View(civ), 0, view) ? explored : -1;
    }
}
