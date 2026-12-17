using Civilization2MultiplayerGoldTrainer.Memory;

namespace Civilization2MultiplayerGoldTrainer.Game;

/// <summary>The blocks of game state the trainer reads and writes. Each is laid out identically in memory and in a save file.</summary>
public enum GameRegion
{
    /// <summary>The 330-byte game header.</summary>
    Header,

    /// <summary>Eight 242-byte tribe-name records.</summary>
    Names,

    /// <summary>Eight 1,428-byte civilization records.</summary>
    Civs,

    /// <summary>The city array, 88 bytes a city.</summary>
    Cities,

    /// <summary>The unit array, 32 bytes a unit.</summary>
    Units,

    /// <summary>The seven-word map header.</summary>
    MapHeader,

    /// <summary>The terrain block, six bytes a square.</summary>
    Tiles,

    /// <summary>Civ 1's view of the map, one byte a square. Views 2–7 follow in order.</summary>
    View1, View2, View3, View4, View5, View6, View7,
}

/// <summary>
/// One game's state, wherever it happens to live. A running game and a save file hold the same blocks
/// in the same layout, so everything above this interface — the editor, the row view-models, the
/// harness — is written once and works on both.
/// </summary>
public interface IGameImage
{
    /// <summary>True for a running game; false for a save file, where there is nothing to freeze.</summary>
    bool IsLive { get; }

    /// <summary>Reads from a region; returns a shorter array when the range is not available.</summary>
    byte[] Read(GameRegion region, int offset, int count);

    /// <summary>Writes into a region; true only if every byte landed.</summary>
    bool Write(GameRegion region, int offset, byte[] data);
}

/// <summary>Helpers for addressing regions.</summary>
public static class GameRegions
{
    /// <summary>The view region belonging to civ <paramref name="civ"/> (1–7).</summary>
    public static GameRegion View(int civ)
    {
        if (civ < 1 || civ >= GameFacts.MaxCivs) throw new ArgumentOutOfRangeException(nameof(civ));
        return GameRegion.View1 + (civ - 1);
    }

    /// <summary>Whether a region is one of the per-civ map views, and if so whose.</summary>
    public static bool IsView(GameRegion region, out int civ)
    {
        civ = region - GameRegion.View1 + 1;
        return region >= GameRegion.View1 && region <= GameRegion.View7;
    }
}

/// <summary>
/// A running game, addressed through a located <see cref="Civ2Location"/>.
///
/// <para>The static blocks sit at fixed addresses for the life of the process. The map does not: the
/// terrain block and the seven views are heap allocations the game replaces whenever a game is started
/// or loaded, so their pointers — and the map's dimensions — are read afresh on every access rather
/// than cached. A stale pointer here would turn "reveal the map" into a write through freed memory.</para>
/// </summary>
public sealed class LiveGameImage : IGameImage
{
    private readonly IMemorySource _mem;
    private readonly Civ2Location _loc;

    /// <summary>Asked before every write. Lets the shell refuse in multiplayer or once the locate has gone stale.</summary>
    public Func<bool> WriteGate { get; set; } = () => true;

    public LiveGameImage(IMemorySource mem, Civ2Location location)
    {
        _mem = mem;
        _loc = location;
    }

    /// <inheritdoc/>
    public bool IsLive => true;

    /// <inheritdoc/>
    public byte[] Read(GameRegion region, int offset, int count)
    {
        if (!Resolve(region, out nuint address, out int size)) return Array.Empty<byte>();
        if (offset < 0 || count < 0 || offset > size - count) return Array.Empty<byte>();
        return _mem.Read(address + (nuint)offset, count);
    }

    /// <inheritdoc/>
    public bool Write(GameRegion region, int offset, byte[] data)
    {
        if (!WriteGate()) return false;
        if (!Resolve(region, out nuint address, out int size)) return false;
        if (offset < 0 || offset > size - data.Length) return false;
        return _mem.Write(address + (nuint)offset, data);
    }

    /// <summary>Absolute address and extent of a region right now, or false when it does not exist (no map loaded).</summary>
    public bool Resolve(GameRegion region, out nuint address, out int size)
    {
        address = 0;
        size = 0;
        switch (region)
        {
            case GameRegion.Header: address = _loc.Header; size = Civ2Layout.HeaderSize; return true;
            case GameRegion.Names: address = _loc.Names; size = GameFacts.MaxCivs * Civ2Layout.NameRecordSize; return true;
            case GameRegion.Civs: address = _loc.Civs; size = GameFacts.MaxCivs * Civ2Layout.CivSize; return true;
            case GameRegion.Cities: address = _loc.Cities; size = GameFacts.MaxCities * Civ2Layout.CitySize; return true;
            case GameRegion.Units: address = _loc.Units; size = GameFacts.MaxUnits * Civ2Layout.UnitSize; return true;
            case GameRegion.MapHeader: address = _loc.MapHeader; size = Civ2Layout.MapHeaderSize; return true;
        }

        byte[] header = _mem.Read(_loc.MapHeader, Civ2Layout.MapHeaderSize);
        if (!Civ2Layout.ValidateMapHeader(header)) return false;
        int area = Civ2Layout.U16(header, Civ2Layout.MapArea);

        nuint slot;
        if (region == GameRegion.Tiles)
        {
            slot = _loc.MapTiles;
            size = area * Civ2Layout.TileSize;
        }
        else if (GameRegions.IsView(region, out int civ))
        {
            slot = _loc.MapViews + (nuint)(civ * 4);
            size = area;
        }
        else return false;

        byte[] pointer = _mem.Read(slot, 4);
        if (pointer.Length != 4) return false;
        address = BitConverter.ToUInt32(pointer);
        return address != 0;
    }
}
