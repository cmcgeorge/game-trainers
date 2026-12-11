namespace FountainOfDreamsTrainer.Memory;

/// <summary>
/// The read-only slice of a target process that <see cref="GameLocator"/> and its structural
/// fallback <see cref="PartyLocator"/> need. This exists so both can be driven from a synthetic
/// guest in the verification harness (a data group, decoys, an anchor split across a chunk seam).
/// </summary>
public interface IMemorySource
{
    /// <summary>Committed, readable, non-guard regions of the target, in ascending address order.</summary>
    IEnumerable<MemoryRegion> EnumerateRegions();

    /// <summary>Reads <paramref name="count"/> bytes into <paramref name="buffer"/>. Returns bytes actually read.</summary>
    int Read(nuint address, byte[] buffer, int count);

    /// <summary>Reads <paramref name="count"/> bytes, returning a shorter array if the read failed.</summary>
    byte[] Read(nuint address, int count);
}

/// <summary>Adapts a live <see cref="ProcessMemory"/> to <see cref="IMemorySource"/>.</summary>
public sealed class ProcessMemorySource : IMemorySource
{
    private readonly ProcessMemory _mem;

    public ProcessMemorySource(ProcessMemory mem)
    {
        ArgumentNullException.ThrowIfNull(mem);
        _mem = mem;
    }

    public IEnumerable<MemoryRegion> EnumerateRegions() => _mem.EnumerateRegions();

    public int Read(nuint address, byte[] buffer, int count) => _mem.Read(address, buffer, count);

    public byte[] Read(nuint address, int count) => _mem.Read(address, count);
}
