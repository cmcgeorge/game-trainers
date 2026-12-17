namespace MortalKombatTrilogyTrainer.Memory;

/// <summary>
/// Read-only slice of a target process that <see cref="GameLocator"/> needs.
/// Exists so the locator can be driven over a synthetic address space in <c>FormatCheck</c>.
/// </summary>
public interface IMemorySource
{
    /// <summary>Committed, readable, non-guard regions of the target process.</summary>
    IEnumerable<MemoryRegion> EnumerateRegions();

    /// <summary>Reads <paramref name="count"/> bytes into <paramref name="buffer"/>. Returns bytes actually read.</summary>
    int Read(nuint address, byte[] buffer, int count);

    /// <summary>Reads <paramref name="count"/> bytes, returning an empty or shorter array on failure.</summary>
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
