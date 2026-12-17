using System.IO;

namespace Civilization2MultiplayerGoldTrainer.Game;

/// <summary>
/// A Multiplayer Gold Edition saved game (<c>.SAV</c>) or scenario (<c>.SCN</c>), opened for editing.
///
/// <para>The format hides nothing: there is no checksum, no compression and no encryption, and every
/// section is the corresponding block of game memory written out verbatim. That was closed by
/// measurement — a save the running game wrote was compared with process memory section by section and
/// matched in every byte of the header, the name records, the eight civilization records, all seven map
/// views, the terrain block, the units and the cities.</para>
///
/// <para>Layout (version 44): 10-byte signature, 2-byte version, the 330-byte header, eight 242-byte
/// name records, eight 1,428-byte civilization records, the 14-byte map header, seven views of one byte
/// a square, the terrain at six bytes a square, the locator map, a 1,024-byte table, then the units and
/// the cities in the counts the header gives, and a tail this editor carries across untouched.</para>
/// </summary>
public sealed class SaveFile : IGameImage
{
    private readonly byte[] _data;
    private readonly int _viewsOffset;
    private readonly int _tilesOffset;
    private readonly int _unitsOffset;
    private readonly int _citiesOffset;

    /// <summary>Where the file was read from, or empty for an in-memory image.</summary>
    public string Path { get; }

    /// <summary>Twice the map width — the range of the x coordinate.</summary>
    public int Width2 { get; }

    /// <summary>Map height — the range of the y coordinate.</summary>
    public int Height { get; }

    /// <summary>Squares on the map.</summary>
    public int Area { get; }

    /// <summary>Unit slots stored in the file.</summary>
    public int UnitSlots { get; }

    /// <summary>City slots stored in the file.</summary>
    public int CitySlots { get; }

    /// <summary>File offset of the first byte after the cities: the tail the editor never interprets.</summary>
    public int TailOffset { get; }

    /// <summary>Whether an edit has been made since the file was loaded or last saved.</summary>
    public bool IsDirty { get; private set; }

    /// <summary>The whole file image, including any edits made so far.</summary>
    public ReadOnlySpan<byte> Data => _data;

    private SaveFile(byte[] data, string path, int width2, int height, int area, int unitSlots, int citySlots,
                     int viewsOffset, int tilesOffset, int unitsOffset, int citiesOffset, int tailOffset)
    {
        _data = data;
        Path = path;
        Width2 = width2;
        Height = height;
        Area = area;
        UnitSlots = unitSlots;
        CitySlots = citySlots;
        _viewsOffset = viewsOffset;
        _tilesOffset = tilesOffset;
        _unitsOffset = unitsOffset;
        _citiesOffset = citiesOffset;
        TailOffset = tailOffset;
    }

    /// <inheritdoc/>
    public bool IsLive => false;

    /// <summary>
    /// Parses a file image. Returns null with <paramref name="error"/> set when it is not a Multiplayer
    /// Gold Edition save, or when its own counts describe more data than the file holds — a truncated
    /// or foreign file is refused whole rather than edited on a guess.
    /// </summary>
    public static SaveFile? Parse(byte[] data, string path, out string error)
    {
        error = "";
        if (data.Length < Civ2Layout.SaveMapOffset)
        {
            error = "The file is too short to be a Civilization II saved game.";
            return null;
        }
        if (!data.AsSpan(0, Civ2Layout.SaveSignature.Length).SequenceEqual(Civ2Layout.SaveSignature))
        {
            error = "The file does not start with the CIVILIZE signature, so it is not a Civilization II saved game.";
            return null;
        }

        ushort version = Civ2Layout.U16(data, Civ2Layout.SaveVersionOffset);
        if (version != Civ2Layout.SaveVersionMge)
        {
            error = $"This save is format version {version}, and only version {Civ2Layout.SaveVersionMge} " +
                    "(Multiplayer Gold Edition) is supported. Earlier editions and Test of Time use " +
                    "different record sizes, so editing one with this layout would corrupt it. If the " +
                    "game can load the file, load it there and save it again: what it writes is version " +
                    $"{Civ2Layout.SaveVersionMge}.";
            return null;
        }

        var mapHeader = data.AsSpan(Civ2Layout.SaveMapHeaderOffset, Civ2Layout.MapHeaderSize);
        if (!Civ2Layout.ValidateMapHeader(mapHeader))
        {
            error = "The map header does not describe a map (its area is not width × height).";
            return null;
        }

        int width2 = Civ2Layout.U16(mapHeader, Civ2Layout.MapWidth2);
        int height = Civ2Layout.U16(mapHeader, Civ2Layout.MapHeight);
        int area = Civ2Layout.U16(mapHeader, Civ2Layout.MapArea);
        int locator = Civ2Layout.U16(mapHeader, Civ2Layout.MapLocatorWidth) *
                      Civ2Layout.U16(mapHeader, Civ2Layout.MapLocatorHeight) * 2;

        var header = data.AsSpan(Civ2Layout.SaveHeaderOffset, Civ2Layout.HeaderSize);
        int unitSlots = Civ2Layout.U16(header, Civ2Layout.HdrUnitCount);
        int citySlots = Civ2Layout.U16(header, Civ2Layout.HdrCityCount);
        if (unitSlots > GameFacts.MaxUnits || citySlots > GameFacts.MaxCities)
        {
            error = $"The header claims {unitSlots} units and {citySlots} cities, more than the game can hold.";
            return null;
        }

        long views = Civ2Layout.SaveMapOffset;
        long tiles = views + (long)(GameFacts.MaxCivs - 1) * area;
        long units = tiles + (long)area * Civ2Layout.TileSize + locator + Civ2Layout.SaveBodyTableSize;
        long cities = units + (long)unitSlots * Civ2Layout.UnitSize;
        long tail = cities + (long)citySlots * Civ2Layout.CitySize;
        if (tail > data.Length)
        {
            error = $"The file is {data.Length:N0} bytes but its own counts need {tail:N0}: it is truncated or not an MGE save.";
            return null;
        }

        return new SaveFile(data, path, width2, height, area, unitSlots, citySlots,
                            (int)views, (int)tiles, (int)units, (int)cities, (int)tail);
    }

    /// <summary>Reads and parses a save file from disk.</summary>
    public static SaveFile? Load(string path, out string error)
    {
        byte[] data;
        try { data = File.ReadAllBytes(path); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            error = "Could not read the file: " + ex.Message;
            return null;
        }
        return Parse(data, path, out error);
    }

    /// <summary>File offset and extent of a region.</summary>
    public (int Offset, int Size) Section(GameRegion region)
    {
        if (GameRegions.IsView(region, out int civ)) return (_viewsOffset + (civ - 1) * Area, Area);
        return region switch
        {
            GameRegion.Header => (Civ2Layout.SaveHeaderOffset, Civ2Layout.HeaderSize),
            GameRegion.Names => (Civ2Layout.SaveNamesOffset, GameFacts.MaxCivs * Civ2Layout.NameRecordSize),
            GameRegion.Civs => (Civ2Layout.SaveCivsOffset, GameFacts.MaxCivs * Civ2Layout.CivSize),
            GameRegion.MapHeader => (Civ2Layout.SaveMapHeaderOffset, Civ2Layout.MapHeaderSize),
            GameRegion.Tiles => (_tilesOffset, Area * Civ2Layout.TileSize),
            GameRegion.Units => (_unitsOffset, UnitSlots * Civ2Layout.UnitSize),
            GameRegion.Cities => (_citiesOffset, CitySlots * Civ2Layout.CitySize),
            _ => (0, 0),
        };
    }

    /// <inheritdoc/>
    public byte[] Read(GameRegion region, int offset, int count)
    {
        var (start, size) = Section(region);
        if (offset < 0 || count < 0 || offset > size - count) return Array.Empty<byte>();
        return _data.AsSpan(start + offset, count).ToArray();
    }

    /// <inheritdoc/>
    public bool Write(GameRegion region, int offset, byte[] data)
    {
        var (start, size) = Section(region);
        if (offset < 0 || offset > size - data.Length) return false;
        if (_data.AsSpan(start + offset, data.Length).SequenceEqual(data)) return true;   // nothing to change
        data.CopyTo(_data, start + offset);
        IsDirty = true;
        return true;
    }

    /// <summary>The name of the backup <see cref="Save"/> takes before its first write.</summary>
    public static string BackupPathFor(string path) => path + ".bak";

    /// <summary>
    /// Writes the edited image back to <see cref="Path"/>. The first save of a file copies the original
    /// to <c>&lt;name&gt;.bak</c>; later saves leave that backup alone, so it always holds the file as the
    /// game last wrote it.
    /// </summary>
    public void Save()
    {
        if (Path.Length == 0) throw new InvalidOperationException("This image was not loaded from a file.");
        string backup = BackupPathFor(Path);
        if (!File.Exists(backup) && File.Exists(Path)) File.Copy(Path, backup);
        File.WriteAllBytes(Path, _data);
        IsDirty = false;
    }
}
