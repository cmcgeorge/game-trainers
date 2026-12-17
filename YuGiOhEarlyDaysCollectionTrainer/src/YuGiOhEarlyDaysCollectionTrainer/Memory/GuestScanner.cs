using YuGiOhEarlyDaysCollectionTrainer.Game;

namespace YuGiOhEarlyDaysCollectionTrainer.Memory;

public enum ScanFilter
{
    Exact,
    Changed,
    Unchanged,
    Increased,
    Decreased,
}

/// <summary>A surviving scan candidate with the value it held at the last two scans.</summary>
public readonly record struct ScanHit(GuestAddress Address, uint Previous, uint Current);

/// <summary>
/// A value scanner over the <b>emulated</b> machine's RAM rather than the host process. That is the whole
/// trick with this target: the host process is ~1 GB, but a Game Boy Advance has 288 KiB of RAM and a Game
/// Boy at most 32 KiB, and addresses in that space are stable from session to session — so a search for
/// "8000" at the start of a duel returns a handful of guest addresses instead of thousands of host ones,
/// and whatever is found can be pinned and reused next time the same ROM is loaded.
/// </summary>
public sealed class GuestScanner
{
    private readonly List<GuestAddress> _addresses = [];
    private readonly List<int> _regionOf = [];
    private readonly List<uint> _values = [];
    private List<uint> _previous = [];
    private IReadOnlyList<GuestRegion> _regions = [];

    /// <summary>Width in bytes of the values being searched for: 1, 2 or 4.</summary>
    public int Width { get; private set; } = 2;

    public bool HasBaseline { get; private set; }

    public int Count => _addresses.Count;

    /// <summary>
    /// Step between candidates. Game Boy code is byte-oriented and keeps 16-bit values at odd addresses
    /// (Dark Duel Stories' life points sit at $C5C7), so every offset is a candidate there; ARM code aligns
    /// its words, so the Game Boy Advance scan steps by two.
    /// </summary>
    public static int StepFor(Platform platform, int width) =>
        platform == Platform.GameBoy || width == 1 ? 1 : 2;

    public void Reset()
    {
        _addresses.Clear();
        _regionOf.Clear();
        _values.Clear();
        _previous.Clear();
        _regions = [];
        HasBaseline = false;
    }

    /// <summary>Starts a new scan: every cell in <paramref name="regions"/>, optionally only those equal to a value.</summary>
    public bool First(IGuestBus bus, IReadOnlyList<GuestRegion> regions, int width, uint? exact)
    {
        if (width is not (1 or 2 or 4)) return false;
        Reset();
        Width = width;
        int step = StepFor(bus.Platform, width);

        _regions = regions;
        for (int r = 0; r < regions.Count; r++)
        {
            var region = regions[r];
            var raw = bus.ReadBytes(region.Start, region.Length);
            if (raw is null) continue;
            for (int offset = 0; offset + width <= raw.Length; offset += step)
            {
                uint value = ReadValue(raw, offset, width);
                if (exact is { } wanted && value != wanted) continue;
                _addresses.Add(region.Start.Offset(offset));
                _regionOf.Add(r);
                _values.Add(value);
            }
        }

        _previous = [.. _values];
        HasBaseline = true;
        return true;
    }

    /// <summary>Narrows the surviving candidates by re-reading each and applying <paramref name="filter"/>.</summary>
    public bool Next(IGuestBus bus, ScanFilter filter, uint exact)
    {
        if (!HasBaseline) return false;

        // Each region is small (at most 256 KiB), so re-read it whole once and test every survivor in it.
        var snapshots = new byte[]?[_regions.Count];
        for (int r = 0; r < _regions.Count; r++)
            snapshots[r] = bus.ReadBytes(_regions[r].Start, _regions[r].Length);

        var keptAddresses = new List<GuestAddress>();
        var keptRegions = new List<int>();
        var keptValues = new List<uint>();
        var keptPrevious = new List<uint>();

        for (int i = 0; i < _addresses.Count; i++)
        {
            int r = _regionOf[i];
            var raw = snapshots[r];
            if (raw is null) continue;      // an unreadable region drops its candidates rather than keeping stale ones

            uint old = _values[i];
            uint now = ReadValue(raw, (int)(_addresses[i].Address - _regions[r].Start.Address), Width);
            bool keep = filter switch
            {
                ScanFilter.Exact => now == exact,
                ScanFilter.Changed => now != old,
                ScanFilter.Unchanged => now == old,
                ScanFilter.Increased => now > old,
                ScanFilter.Decreased => now < old,
                _ => false,
            };
            if (!keep) continue;
            keptAddresses.Add(_addresses[i]);
            keptRegions.Add(r);
            keptValues.Add(now);
            keptPrevious.Add(old);
        }

        _addresses.Clear();
        _addresses.AddRange(keptAddresses);
        _regionOf.Clear();
        _regionOf.AddRange(keptRegions);
        _values.Clear();
        _values.AddRange(keptValues);
        _previous = keptPrevious;
        return true;
    }

    /// <summary>The first <paramref name="limit"/> survivors, in address order.</summary>
    public IReadOnlyList<ScanHit> Hits(int limit)
    {
        int n = Math.Min(limit, _addresses.Count);
        var hits = new ScanHit[n];
        for (int i = 0; i < n; i++)
            hits[i] = new ScanHit(_addresses[i], _previous[i], _values[i]);
        return hits;
    }

    private static uint ReadValue(byte[] raw, int offset, int width) => width switch
    {
        1 => raw[offset],
        2 => (uint)(raw[offset] | raw[offset + 1] << 8),
        _ => (uint)(raw[offset] | raw[offset + 1] << 8 | raw[offset + 2] << 16 | raw[offset + 3] << 24),
    };
}
