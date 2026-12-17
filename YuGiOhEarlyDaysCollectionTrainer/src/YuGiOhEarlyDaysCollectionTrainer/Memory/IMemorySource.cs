using System.Buffers.Binary;

namespace YuGiOhEarlyDaysCollectionTrainer.Memory;

/// <summary>
/// The slice of a target process the locator and the guest bus need. Exists so both can be driven over a
/// synthetic address space in <c>FormatCheck</c>.
/// </summary>
public interface IMemorySource
{
    /// <summary>Load address of the game's main module, or 0 when it could not be determined.</summary>
    nuint ModuleBase { get; }

    /// <summary>Size of the mapped main module image in bytes, or 0 when unknown.</summary>
    uint ModuleSize { get; }

    /// <summary>Committed, readable, non-guard regions of the target process.</summary>
    IEnumerable<MemoryRegion> EnumerateRegions();

    /// <summary>Reads <paramref name="count"/> bytes into <paramref name="buffer"/>. Returns bytes actually read.</summary>
    int Read(nuint address, byte[] buffer, int count);

    /// <summary>Writes every byte or returns false.</summary>
    bool Write(nuint address, byte[] data);
}

public static class MemorySourceExtensions
{
    /// <summary>Reads exactly <paramref name="count"/> bytes, or null.</summary>
    public static byte[]? ReadExact(this IMemorySource mem, nuint address, int count)
    {
        if (address == 0 || count <= 0) return null;
        var buf = new byte[count];
        return mem.Read(address, buf, count) == count ? buf : null;
    }

    public static bool TryReadPointer(this IMemorySource mem, nuint address, out nuint value)
    {
        value = 0;
        var raw = mem.ReadExact(address, 8);
        if (raw is null) return false;
        value = (nuint)BinaryPrimitives.ReadUInt64LittleEndian(raw);
        return true;
    }

    public static bool TryReadUInt32(this IMemorySource mem, nuint address, out uint value)
    {
        value = 0;
        var raw = mem.ReadExact(address, 4);
        if (raw is null) return false;
        value = BinaryPrimitives.ReadUInt32LittleEndian(raw);
        return true;
    }

    /// <summary>Reads a NUL-terminated printable-ASCII string, or null when it is not one.</summary>
    public static string? ReadAsciiZ(this IMemorySource mem, nuint address, int maxLength)
    {
        if (address == 0) return null;
        var buf = new byte[maxLength];
        int read = mem.Read(address, buf, maxLength);
        if (read <= 0) return null;
        int end = Array.IndexOf(buf, (byte)0, 0, read);
        if (end <= 0) return null;
        for (int i = 0; i < end; i++)
            if (buf[i] < 0x20 || buf[i] > 0x7E) return null;
        return System.Text.Encoding.ASCII.GetString(buf, 0, end);
    }

    /// <summary>True when <paramref name="address"/> lies inside the main module image.</summary>
    public static bool InModule(this IMemorySource mem, nuint address) =>
        mem.ModuleBase != 0 && address >= mem.ModuleBase && address < mem.ModuleBase + mem.ModuleSize;
}

/// <summary>Adapts a live <see cref="ProcessMemory"/> to <see cref="IMemorySource"/>.</summary>
public sealed class ProcessMemorySource : IMemorySource
{
    private readonly ProcessMemory _mem;

    public ProcessMemorySource(ProcessMemory mem, nuint moduleBase, uint moduleSize)
    {
        ArgumentNullException.ThrowIfNull(mem);
        _mem = mem;
        ModuleBase = moduleBase;
        ModuleSize = moduleSize;
    }

    public nuint ModuleBase { get; }

    public uint ModuleSize { get; }

    public IEnumerable<MemoryRegion> EnumerateRegions() => _mem.EnumerateRegions();

    public int Read(nuint address, byte[] buffer, int count) => _mem.Read(address, buffer, count);

    public bool Write(nuint address, byte[] data) => _mem.Write(address, data);
}
