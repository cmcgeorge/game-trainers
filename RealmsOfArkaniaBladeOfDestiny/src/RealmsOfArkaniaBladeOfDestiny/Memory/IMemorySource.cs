using System.Diagnostics;

namespace RealmsOfArkaniaBladeOfDestiny.Memory;

/// <summary>
/// Abstraction over process memory reading and writing so the locator and
/// view-models can be tested against a synthetic guest memory fixture.
/// </summary>
public interface IMemorySource : IDisposable
{
    bool IsAttached { get; }
    int ProcessId { get; }
    string ProcessName { get; }

    IReadOnlyList<MemoryRegion> GetReadableRegions();
    bool ReadBytes(nint address, Span<byte> buffer);
    byte[]? ReadBytes(nint address, int count);
    bool WriteBytes(nint address, ReadOnlySpan<byte> data);
}

/// <summary>
/// Adapts <see cref="ProcessMemory"/> from <c>GameTrainers.Common</c> to <see cref="IMemorySource"/>.
/// </summary>
public sealed class ProcessMemorySource : IMemorySource
{
    private ProcessMemory? _memory;
    private string _processName = string.Empty;

    public bool IsAttached => _memory is not null && _memory.IsOpen;
    public int ProcessId => _memory?.ProcessId ?? 0;
    public string ProcessName => _processName;

    public bool Attach(int processId, string? processName = null)
    {
        Detach();
        try
        {
            _memory = ProcessMemory.Open(processId);
            if (string.IsNullOrWhiteSpace(processName))
            {
                try
                {
                    using var p = Process.GetProcessById(processId);
                    _processName = p.ProcessName;
                }
                catch
                {
                    _processName = "DOSBox";
                }
            }
            else
            {
                _processName = processName;
            }
            return _memory.IsOpen;
        }
        catch
        {
            _memory = null;
            _processName = string.Empty;
            return false;
        }
    }

    public bool Attach(IReadOnlyList<string> candidateNames)
    {
        var matches = FindProcesses(candidateNames);
        try
        {
            foreach (var proc in matches)
            {
                if (Attach(proc.Id, proc.ProcessName))
                    return true;
            }
            return false;
        }
        finally
        {
            foreach (var proc in matches)
                proc.Dispose();
        }
    }

    public void Detach()
    {
        _memory?.Dispose();
        _memory = null;
        _processName = string.Empty;
    }

    public static List<Process> FindProcesses(IReadOnlyList<string> candidateNames)
    {
        var list = new List<Process>();
        foreach (string name in candidateNames)
        {
            try
            {
                list.AddRange(Process.GetProcessesByName(name));
            }
            catch
            {
                // Ignore enumeration failures
            }
        }
        return list;
    }

    public IReadOnlyList<MemoryRegion> GetReadableRegions()
    {
        if (_memory is null || !_memory.IsOpen)
            return [];
        return _memory.EnumerateRegions().ToList();
    }

    public bool ReadBytes(nint address, Span<byte> buffer)
    {
        if (_memory is null || !_memory.IsOpen || address <= 0)
            return false;
        if (buffer.Length == 0)
            return true;

        byte[] temp = new byte[buffer.Length];
        int read = _memory.Read((nuint)address, temp, temp.Length);
        if (read != buffer.Length)
            return false;
        temp.AsSpan().CopyTo(buffer);
        return true;
    }

    public byte[]? ReadBytes(nint address, int count)
    {
        if (_memory is null || !_memory.IsOpen || address <= 0 || count <= 0)
            return null;

        byte[] buf = new byte[count];
        int read = _memory.Read((nuint)address, buf, count);
        return read == count ? buf : null;
    }

    public bool WriteBytes(nint address, ReadOnlySpan<byte> data)
    {
        if (_memory is null || !_memory.IsOpen || address <= 0)
            return false;
        if (data.Length == 0)
            return true;

        return _memory.Write((nuint)address, data.ToArray());
    }

    public void Dispose() => Detach();
}
