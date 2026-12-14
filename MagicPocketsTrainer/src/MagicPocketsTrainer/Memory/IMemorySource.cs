namespace MagicPocketsTrainer.Memory;

/// <summary>
/// Read-only abstraction over a target process's virtual address space for <see cref="GameLocator"/>.
/// Allows the verification harness to drive the locator over synthetic memory images with chunk-seam
/// and unreadable-page boundary tests.
/// </summary>
public interface IMemorySource
{
    /// <summary>Committed, readable, non-guard memory regions in ascending address order.</summary>
    IEnumerable<MemoryRegion> EnumerateRegions();

    /// <summary>Reads <paramref name="count"/> bytes into <paramref name="buffer"/>. Returns <paramref name="count"/> or 0.</summary>
    int Read(nuint address, byte[] buffer, int count);

    /// <summary>Reads <paramref name="count"/> bytes, returning a shorter array if the read failed.</summary>
    byte[] Read(nuint address, int count);
}

/// <summary>Adapts a live <see cref="ProcessMemory"/> to <see cref="IMemorySource"/>.</summary>
public sealed class ProcessMemorySource : IMemorySource
{
    private readonly ProcessMemory _mem;

    /// <summary>Wraps an open <see cref="ProcessMemory"/>.</summary>
    public ProcessMemorySource(ProcessMemory mem)
    {
        ArgumentNullException.ThrowIfNull(mem);
        _mem = mem;
    }

    /// <inheritdoc/>
    public IEnumerable<MemoryRegion> EnumerateRegions() => _mem.EnumerateRegions();

    /// <inheritdoc/>
    public int Read(nuint address, byte[] buffer, int count) => _mem.Read(address, buffer, count);

    /// <inheritdoc/>
    public byte[] Read(nuint address, int count) => _mem.Read(address, count);
}
