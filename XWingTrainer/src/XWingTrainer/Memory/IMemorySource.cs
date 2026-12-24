using GameTrainers.Common.Memory;

namespace XWingTrainer.Memory;

/// <summary>
/// Abstraction over host process memory so <see cref="GameLocator"/> and the trainer view-models
/// can be exercised deterministically against a synthetic guest address space in <c>FormatCheck</c>.
/// </summary>
public interface IMemorySource
{
    bool IsOpen { get; }
    IEnumerable<MemoryRegion> EnumerateRegions();
    byte[]? ReadBytes(nint address, int count);
    bool WriteBytes(nint address, ReadOnlySpan<byte> data);
}

/// <summary>Live <see cref="IMemorySource"/> backed by <see cref="ProcessMemory"/>.</summary>
public sealed class ProcessMemorySource : IMemorySource
{
    private readonly ProcessMemory _memory;

    public ProcessMemorySource(ProcessMemory memory)
    {
        _memory = memory ?? throw new ArgumentNullException(nameof(memory));
    }

    public bool IsOpen => _memory.IsOpen;

    public IEnumerable<MemoryRegion> EnumerateRegions() => _memory.EnumerateRegions();

    public byte[]? ReadBytes(nint address, int count)
    {
        if (count <= 0) return Array.Empty<byte>();
        var buf = new byte[count];
        int read = _memory.Read((nuint)address, buf, count);
        return read == count ? buf : null;
    }

    public bool WriteBytes(nint address, ReadOnlySpan<byte> data)
    {
        return _memory.Write((nuint)address, data.ToArray());
    }
}
