using GodsTrainer.Game;

namespace GodsTrainer.Memory;

/// <summary>Result of a <see cref="GameLocator"/> sweep.</summary>
public readonly record struct LocateResult(
    nuint DgroupAddress,
    byte[] Window,
    short[] WeaponSlots,
    string Method,
    int ValidatorsMatched)
{
    public static readonly LocateResult None = new(0, Array.Empty<byte>(), Array.Empty<short>(), string.Empty, 0);

    public bool Found => DgroupAddress != 0 && Window.Length >= GodsFormat.WindowLength;
}

/// <summary>
/// Locates <c>GAME.EXE</c>'s <c>DGROUP</c> in DOSBox / DOSBox-X guest RAM by sweeping for
/// <see cref="GodsFormat.PrimaryAnchor"/> at <c>DGROUP:0xEB64</c>, requiring at least
/// <see cref="GodsFormat.MinValidators"/> of the three corroborating <c>DGROUP</c> literals,
/// and validating the 932-byte live player state window at <c>DGROUP:0x000A..0x03AA</c>.
/// </summary>
public static class GameLocator
{
    private const int ChunkSize = 1024 * 1024;
    private const int PageSize = 4096;

    /// <summary>Sweeps <paramref name="mem"/> for the <c>Gods</c> data segment.</summary>
    public static LocateResult Locate(IMemorySource mem, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(mem);

        var needle = GodsFormat.PrimaryAnchor.Bytes;
        int anchorOffset = GodsFormat.PrimaryAnchor.DgroupOffset;
        int overlap = Math.Max(64, needle.Length);

        var buf = new byte[ChunkSize + overlap];
        LocateResult best = LocateResult.None;

        foreach (var region in mem.EnumerateRegions())
        {
            ct.ThrowIfCancellationRequested();
            if (region.Size < (nuint)GodsFormat.DataSegmentSize) continue;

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
                            if (TryValidateCandidate(mem, candidateDgroup, out var candidate))
                            {
                                if (candidate.ValidatorsMatched > best.ValidatorsMatched)
                                {
                                    best = candidate;
                                    if (best.ValidatorsMatched == GodsFormat.Validators.Length)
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

    /// <summary>Reads the 3 equipped weapon slot IDs (<c>int16</c> LE at <c>0xDCF6</c>, <c>0xDD88</c>, <c>0xDE1A</c>).</summary>
    public static short[] ReadWeaponSlots(IMemorySource mem, nuint dgroupAddress)
    {
        var slots = new short[] { -1, -1, -1 };
        int spanLen = 2 * GodsFormat.WeaponSlotStride + 2;
        byte[] raw = mem.Read(dgroupAddress + (nuint)GodsFormat.OffWeaponSlotsBase, spanLen);
        if (raw.Length < spanLen) return slots;

        for (int i = 0; i < GodsFormat.WeaponSlotCount; i++)
        {
            short v = GodsFormat.ReadI16(raw, i * GodsFormat.WeaponSlotStride);
            slots[i] = v >= -1 && v <= 10 ? v : (short)-1;
        }
        return slots;
    }

    /// <summary>
    /// Verifies that the primary anchor still sits at <c>dgroupAddress + 0xEB64</c> before committing a write.
    /// </summary>
    public static bool AnchorStillMatches(IMemorySource mem, nuint dgroupAddress)
    {
        if (dgroupAddress == 0) return false;
        var needle = GodsFormat.PrimaryAnchor.Bytes;
        var actual = mem.Read(dgroupAddress + (nuint)GodsFormat.PrimaryAnchor.DgroupOffset, needle.Length);
        return actual.Length == needle.Length && actual.AsSpan().SequenceEqual(needle);
    }

    private static bool TryValidateCandidate(IMemorySource mem, nuint dgroupAddress, out LocateResult result)
    {
        result = LocateResult.None;

        int matched = 0;
        foreach (var v in GodsFormat.Validators)
        {
            var actual = mem.Read(dgroupAddress + (nuint)v.DgroupOffset, v.Bytes.Length);
            if (actual.Length == v.Bytes.Length && actual.AsSpan().SequenceEqual(v.Bytes))
                matched++;
        }

        if (matched < GodsFormat.MinValidators)
            return false;

        var window = mem.Read(dgroupAddress + (nuint)GodsFormat.WindowStart, GodsFormat.WindowLength);
        if (!GodsFormat.LooksLikeLiveState(window))
            return false;

        var weaponSlots = ReadWeaponSlots(mem, dgroupAddress);
        result = new LocateResult(
            dgroupAddress,
            window,
            weaponSlots,
            $"anchor DGROUP:0x{GodsFormat.PrimaryAnchor.DgroupOffset:X4} ({matched}/{GodsFormat.Validators.Length} validators)",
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
