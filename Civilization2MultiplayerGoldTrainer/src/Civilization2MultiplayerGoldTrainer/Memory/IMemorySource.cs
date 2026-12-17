namespace Civilization2MultiplayerGoldTrainer.Memory;

/// <summary>
/// The slice of a target process the locator and the live game image need.
///
/// It exists so both can be driven from a fixture: the verification harness builds a synthetic
/// address space with the rule tables planted at the known offsets, at shifted ones, with a corrupted
/// record, with no game in progress, or with an unreadable window — none of which a concrete
/// <c>ProcessMemory</c> against a real game could be made to produce on demand.
/// </summary>
public interface IMemorySource
{
    /// <summary>Base address the game module is mapped at.</summary>
    nuint ModuleBase { get; }

    /// <summary>Mapped size of the game module, in bytes.</summary>
    int ModuleSize { get; }

    /// <summary>Reads <paramref name="count"/> bytes, returning a shorter array if the read failed.</summary>
    byte[] Read(nuint address, int count);

    /// <summary>Writes <paramref name="data"/>; true only if every byte was written.</summary>
    bool Write(nuint address, byte[] data);
}

/// <summary>Adapts a live <see cref="ProcessMemory"/> plus its module bounds to <see cref="IMemorySource"/>.</summary>
public sealed class ProcessMemorySource : IMemorySource
{
    private readonly ProcessMemory _mem;

    /// <inheritdoc/>
    public nuint ModuleBase { get; }

    /// <inheritdoc/>
    public int ModuleSize { get; }

    /// <summary>Wraps an open <see cref="ProcessMemory"/> and the module it should be read relative to.</summary>
    public ProcessMemorySource(ProcessMemory mem, nuint moduleBase, int moduleSize)
    {
        ArgumentNullException.ThrowIfNull(mem);
        _mem = mem;
        ModuleBase = moduleBase;
        ModuleSize = moduleSize;
    }

    /// <inheritdoc/>
    public byte[] Read(nuint address, int count) => count <= 0 ? Array.Empty<byte>() : _mem.Read(address, count);

    /// <inheritdoc/>
    public bool Write(nuint address, byte[] data) => _mem.Write(address, data);
}
