using MagicPocketsTrainer.Game;

namespace MagicPocketsTrainer.Memory;

/// <summary>The outcome of an anchored <c>DGROUP</c> scan.</summary>
/// <param name="DgroupAddress">Live address of <c>DGROUP:0000</c>, or 0 when not found.</param>
/// <param name="Window">Snapshot of the 153-byte live state window (<c>0x8B75..0x8C0D</c>).</param>
/// <param name="Method">Description of the anchor used.</param>
/// <param name="ValidatorsMatched">Number of corroborating literals that matched.</param>
/// <param name="RejectedAddress">Candidate <c>DGROUP</c> where anchors matched but state validation failed.</param>
public readonly record struct LocateResult(
    nuint DgroupAddress,
    byte[] Window,
    string Method,
    int ValidatorsMatched,
    nuint RejectedAddress = 0)
{
    /// <summary>True when a valid <c>DGROUP</c> and live state window were located.</summary>
    public bool Found => DgroupAddress != 0 && Window is { Length: >= PocketsFormat.WindowLength };

    /// <summary>True when the anchors matched but the state window failed validation.</summary>
    public bool AnchorsMatchedButStateDidNot => !Found && RejectedAddress != 0;

    /// <summary>Empty result when nothing was found.</summary>
    public static LocateResult None => new(0, Array.Empty<byte>(), "not found", 0);
}

/// <summary>
/// Locates <c>Magic Pockets</c>'s unpacked <c>DGROUP</c> inside DOSBox memory.
///
/// <para><c>POCKETS.EXE</c> unpacks in place (ProPack RNC Method 1) and sets <c>DS = load_seg + 0x5DCD</c>.
/// Every game variable sits at a fixed <c>DGROUP</c> offset, and the asset filename table
/// <c>"data\soundbnk.pin\0data\player.pin"</c> sits at <c>DGROUP:0x8CAC</c> — just 157 bytes past the
/// live state window (<c>0x8B75..0x8C0D</c>). A candidate is accepted only when at least
/// <see cref="PocketsFormat.MinValidators"/> of the four corroborating literals also match at their
/// fixed <c>DGROUP</c> offsets and the state window passes <see cref="PocketsFormat.LooksLikeLiveState"/>.</para>
/// </summary>
public static class GameLocator
{
    private const int ChunkSize = 1 << 20;
    private const int PageSize = 0x1000;

    /// <summary>Sweeps readable memory for the primary anchor and validates candidate <c>DGROUP</c> segments.</summary>
    public static LocateResult Locate(IMemorySource mem, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(mem);

        var anchor = PocketsFormat.PrimaryAnchor;
        LocateResult best = LocateResult.None;
        nuint rejected = 0;

        foreach (nuint hit in Scan(mem, anchor.Bytes, ct))
        {
            ct.ThrowIfCancellationRequested();

            if (hit < (nuint)anchor.DgroupOffset) continue;
            nuint dgroup = hit - (nuint)anchor.DgroupOffset;

            int matched = CountValidators(mem, dgroup);
            if (matched < PocketsFormat.MinValidators) continue;

            var window = ReadWindow(mem, dgroup, out bool readable);
            if (window == null)
            {
                if (readable) rejected = dgroup;
                continue;
            }

            var result = new LocateResult(
                dgroup,
                window,
                $"anchored on {anchor.Name} at DGROUP:0x{anchor.DgroupOffset:X4}",
                matched);

            if (matched == PocketsFormat.Validators.Length) return result;
            if (!best.Found || matched > best.ValidatorsMatched) best = result;
        }

        return best.Found ? best : new LocateResult(0, Array.Empty<byte>(), "not found", 0, rejected);
    }

    /// <summary>Verifies that the primary anchor still sits at <c>dgroup + 0x8CAC</c> before writing.</summary>
    public static bool AnchorStillMatches(IMemorySource mem, nuint dgroup)
    {
        if (mem == null || dgroup == 0) return false;
        var anchor = PocketsFormat.PrimaryAnchor;
        var got = mem.Read(dgroup + (nuint)anchor.DgroupOffset, anchor.Bytes.Length);
        return got.Length == anchor.Bytes.Length && got.AsSpan().SequenceEqual(anchor.Bytes);
    }

    /// <summary>Re-reads the 153-byte live state window into <paramref name="buffer"/>.</summary>
    public static bool Reread(IMemorySource mem, nuint dgroup, byte[] buffer)
    {
        if (mem == null || dgroup == 0 || buffer == null || buffer.Length < PocketsFormat.WindowLength)
            return false;
        if (!AnchorStillMatches(mem, dgroup))
            return false;
        return mem.Read(dgroup + (nuint)PocketsFormat.WindowStart, buffer, PocketsFormat.WindowLength)
               == PocketsFormat.WindowLength;
    }

    private static byte[]? ReadWindow(IMemorySource mem, nuint dgroup, out bool readable)
    {
        var buf = mem.Read(dgroup + (nuint)PocketsFormat.WindowStart, PocketsFormat.WindowLength);
        readable = buf.Length >= PocketsFormat.WindowLength;
        if (!readable) return null;
        return PocketsFormat.LooksLikeLiveState(buf) ? buf : null;
    }

    private static int CountValidators(IMemorySource mem, nuint dgroup)
    {
        int matched = 0;
        foreach (var v in PocketsFormat.Validators)
        {
            var got = mem.Read(dgroup + (nuint)v.DgroupOffset, v.Bytes.Length);
            if (got.Length == v.Bytes.Length && got.AsSpan().SequenceEqual(v.Bytes))
                matched++;
        }
        return matched;
    }

    private static IEnumerable<nuint> Scan(IMemorySource mem, byte[] needle, CancellationToken ct)
    {
        int overlap = needle.Length - 1;
        byte[] buf = new byte[ChunkSize + overlap];

        foreach (var region in mem.EnumerateRegions())
        {
            ct.ThrowIfCancellationRequested();
            nuint regionEnd = region.Base + region.Size;
            for (nuint start = region.Base; start < regionEnd;)
            {
                ct.ThrowIfCancellationRequested();
                nuint remaining = regionEnd - start;
                int want = (int)Math.Min((nuint)ChunkSize, remaining);
                int readLen = (int)Math.Min((nuint)(want + overlap), remaining);
                int read = mem.Read(start, buf, readLen);

                if (read >= needle.Length)
                {
                    for (int i = 0; i + needle.Length <= read; i++)
                        if (Matches(buf, i, needle))
                            yield return start + (nuint)i;
                }
                else if (want > PageSize)
                {
                    nuint salvageEnd = Min(start + (nuint)readLen, regionEnd);
                    foreach (var hit in ScanByPage(mem, start, salvageEnd, needle, ct))
                        yield return hit;
                }

                start += (nuint)Math.Max(PageSize, want);
            }
        }
    }

    private static IEnumerable<nuint> ScanByPage(
        IMemorySource mem, nuint start, nuint regionEnd, byte[] needle, CancellationToken ct)
    {
        int overlap = needle.Length - 1;
        byte[] page = new byte[PageSize + overlap];
        for (nuint p = start; p < regionEnd; p += PageSize)
        {
            ct.ThrowIfCancellationRequested();
            nuint remaining = regionEnd - p;
            int readLen = (int)Math.Min((nuint)(PageSize + overlap), remaining);
            int read = mem.Read(p, page, readLen);
            if (read < needle.Length && readLen > PageSize)
                read = mem.Read(p, page, (int)Math.Min((nuint)PageSize, remaining));
            if (read < needle.Length) continue;

            for (int i = 0; i + needle.Length <= read; i++)
                if (Matches(page, i, needle))
                    yield return p + (nuint)i;
        }
    }

    private static nuint Min(nuint a, nuint b) => a < b ? a : b;

    private static bool Matches(byte[] buf, int i, byte[] needle)
    {
        for (int k = 0; k < needle.Length; k++)
            if (buf[i + k] != needle[k]) return false;
        return true;
    }
}
