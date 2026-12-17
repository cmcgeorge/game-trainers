using MortalKombatTrilogyTrainer.Game;

namespace MortalKombatTrilogyTrainer.Memory;

/// <summary>Result of a <see cref="GameLocator"/> locate or sweep operation.</summary>
public readonly record struct LocateResult(
    nuint DgroupAddress,
    byte[] Window,
    string Method,
    int ValidatorsMatched)
{
    public static readonly LocateResult None = new(0, Array.Empty<byte>(), string.Empty, 0);

    public bool Found => DgroupAddress != 0 && Window.Length >= MktFormat.WindowLength;
}

/// <summary>
/// Locates <c>MKTRILW.EXE</c>'s <c>DGROUP</c> data section in the attached process.
///
/// <para>Because <c>MKTRILW.EXE</c> is a 32-bit no-ASLR PE image mapped at <c>0x00400000</c>,
/// <c>DGROUP</c> sits directly at virtual address <see cref="MktFormat.DgroupVirtualAddress"/>
/// (<c>0x00530000</c>). <see cref="Locate"/> first probes <c>0x00530000</c> directly (O(1) instant lock),
/// verifying <see cref="MktFormat.PrimaryAnchor"/> at <c>+0x4D0D0</c>, at least
/// <see cref="MktFormat.MinValidators"/> of the three corroborating <c>DGROUP</c> tables, and
/// <see cref="MktFormat.LooksLikeLiveState"/> on the 2,044-byte gameplay window at <c>+0x23F64..+0x24760</c>.
/// If the image was relocated (or when running against a synthetic test buffer at a non-default base),
/// <see cref="Locate"/> sweeps all committed readable regions for <see cref="MktFormat.PrimaryAnchor"/>.</para>
/// </summary>
public static class GameLocator
{
    private const int ChunkSize = 1024 * 1024;
    private const int PageSize = 4096;

    /// <summary>Probes the fixed <c>0x00530000</c> <c>DGROUP</c> address first, falling back to a region sweep.</summary>
    public static LocateResult Locate(IMemorySource mem, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(mem);

        // Tier 1: Direct probe at fixed PE DGROUP virtual address (0x00530000)
        nuint fixedDgroup = MktFormat.DgroupVirtualAddress;
        if (AnchorStillMatches(mem, fixedDgroup) &&
            TryValidateCandidate(mem, fixedDgroup, isDirectProbe: true, out var directResult))
        {
            return directResult;
        }

        // Tier 2: Full region sweep for relocated image or synthetic test harness
        var needle = MktFormat.PrimaryAnchor.Bytes;
        int anchorOffset = MktFormat.PrimaryAnchor.DgroupOffset;
        int overlap = Math.Max(64, needle.Length);

        var buf = new byte[ChunkSize + overlap];
        LocateResult best = LocateResult.None;

        foreach (var region in mem.EnumerateRegions())
        {
            ct.ThrowIfCancellationRequested();
            if (region.Size < (nuint)MktFormat.DataSegmentSize) continue;

            nuint cursor = region.Base;
            nuint end = region.Base + region.Size;

            while (cursor < end)
            {
                ct.ThrowIfCancellationRequested();

                nuint remaining = end - cursor;
                int toRead = (int)Math.Min((nuint)buf.Length, remaining);
                int read = ReadChunkWithSalvage(mem, cursor, buf, toRead);
                if (read >= needle.Length)
                {
                    var span = buf.AsSpan(0, read);
                    int searchFrom = 0;
                    while (searchFrom <= read - needle.Length)
                    {
                        int idx = span.Slice(searchFrom).IndexOf(needle);
                        if (idx < 0) break;

                        int hitOffset = searchFrom + idx;
                        nuint hitAddress = cursor + (nuint)hitOffset;

                        if (hitAddress >= (nuint)anchorOffset)
                        {
                            nuint candidateDgroup = hitAddress - (nuint)anchorOffset;
                            if (TryValidateCandidate(mem, candidateDgroup, isDirectProbe: false, out var candidate))
                            {
                                if (candidate.ValidatorsMatched > best.ValidatorsMatched)
                                {
                                    best = candidate;
                                    if (best.ValidatorsMatched == MktFormat.Validators.Length)
                                        return best;
                                }
                            }
                        }

                        searchFrom = hitOffset + 1;
                    }
                }

                if (remaining <= (nuint)ChunkSize) break;
                cursor += (nuint)ChunkSize;
            }
        }

        return best;
    }

    /// <summary>
    /// Verifies that the primary anchor still sits at <c>dgroupAddress + 0x4D0D0</c> before committing a write.
    /// </summary>
    public static bool AnchorStillMatches(IMemorySource mem, nuint dgroupAddress)
    {
        if (dgroupAddress == 0) return false;
        var needle = MktFormat.PrimaryAnchor.Bytes;
        var actual = mem.Read(dgroupAddress + (nuint)MktFormat.PrimaryAnchor.DgroupOffset, needle.Length);
        return actual.Length == needle.Length && actual.AsSpan().SequenceEqual(needle);
    }

    private static bool TryValidateCandidate(
        IMemorySource mem,
        nuint dgroupAddress,
        bool isDirectProbe,
        out LocateResult result)
    {
        result = LocateResult.None;

        int matched = 0;
        foreach (var v in MktFormat.Validators)
        {
            var actual = mem.Read(dgroupAddress + (nuint)v.DgroupOffset, v.Bytes.Length);
            if (actual.Length == v.Bytes.Length && actual.AsSpan().SequenceEqual(v.Bytes))
                matched++;
        }

        if (matched < MktFormat.MinValidators)
            return false;

        var window = mem.Read(dgroupAddress + (nuint)MktFormat.WindowStart, MktFormat.WindowLength);
        if (!MktFormat.LooksLikeLiveState(window))
            return false;

        string mode = isDirectProbe ? "fixed PE DGROUP 0x00530000" : $"swept anchor DGROUP:0x{MktFormat.PrimaryAnchor.DgroupOffset:X5}";
        result = new LocateResult(
            dgroupAddress,
            window,
            $"{mode} ({matched}/{MktFormat.Validators.Length} validators)",
            matched);
        return true;
    }

    private static int ReadChunkWithSalvage(IMemorySource mem, nuint baseAddress, byte[] buffer, int count)
    {
        int n = mem.Read(baseAddress, buffer, count);
        if (n == count) return n;

        Array.Clear(buffer, 0, count);
        var page = new byte[PageSize];
        int offset = 0;
        while (offset < count)
        {
            int len = Math.Min(PageSize, count - offset);
            int got = mem.Read(baseAddress + (nuint)offset, page, len);
            if (got > 0)
                Array.Copy(page, 0, buffer, offset, got);
            offset += len;
        }
        return count;
    }
}
