using System.Text;
using Questron2Trainer.Game;

namespace Questron2Trainer.Memory;

/// <summary>A located character record: its live process address and a decoded view.</summary>
public sealed class LocatedCharacter
{
    public nuint Address { get; }
    public CharacterRecord Record { get; }

    public LocatedCharacter(nuint address, CharacterRecord record)
    {
        Address = address;
        Record = record;
    }

    public override string ToString() => $"{Record.Name} @ 0x{(ulong)Address:X}";
}

/// <summary>
/// Locates the Questron II character record inside the attached emulator's memory.
///
/// Two strategies, tried in order:
///
/// 1. <b>Anchor</b> — the copyright string "Questron II (C) 1988 S.S.I." appears in the game's
///    data segment and loads verbatim into guest RAM. The locator scans for this string and
///    reads the record exactly <see cref="CharacterFormat.RecordBeforeAnchor"/> bytes before it,
///    a distance fixed by START.EXE's own layout (the record's far segment precedes DGROUP),
///    accepting it only if it passes <see cref="CharacterRecord.IsValidRecord"/>. (Earlier
///    versions scanned 256 KB forward of the anchor, where the live record never is.)
///
/// 2. <b>Structural</b> — a fallback used when the anchor is not present. Scans all readable
///    memory for a <see cref="CharacterFormat.RecordSize"/>-byte window that passes
///    <see cref="CharacterRecord.IsValidRecord"/> — a printable ASCII name starting with a
///    letter, plausible HP/Food/Gold, five attributes in 1..80, real equipment ids, spell
///    charges in 0..99 and a rank in 0..5.
///
/// Questron II is a single-character RPG, so the locator returns at most one character.
/// </summary>
public static class CharacterLocator
{
    private const int ChunkSize = 1 << 20;   // 1 MiB scan window
    private const int PageSize = 0x1000;     // salvage granularity when a chunk read fails

    private static readonly byte[] AnchorBytes = Encoding.ASCII.GetBytes(GameFacts.CopyrightString);

    /// <summary>
    /// Finds the live character, or null if none can be located (not attached to Questron II,
    /// or the game isn't loaded past the title screen yet). Tries the anchor first, then the
    /// structural scan.
    /// </summary>
    public static LocatedCharacter? Find(IMemorySource mem, CancellationToken ct = default)
    {
        var byAnchor = FindByAnchor(mem, ct);
        if (byAnchor != null) return byAnchor;
        return FindByStructure(mem, ct);
    }

    // --- strategy 1: anchor + fixed backward offset --------------------------
    private static LocatedCharacter? FindByAnchor(IMemorySource mem, CancellationToken ct)
    {
        byte[] buf = new byte[CharacterFormat.RecordSize];
        foreach (var anchor in FindAnchors(mem, AnchorBytes, ct))
        {
            // The record sits a fixed distance before the anchor (START.EXE's own layout).
            if (anchor < (nuint)CharacterFormat.RecordBeforeAnchor) continue;
            nuint address = anchor - (nuint)CharacterFormat.RecordBeforeAnchor;
            if (mem.Read(address, buf, CharacterFormat.RecordSize) != CharacterFormat.RecordSize) continue;
            if (!CharacterRecord.IsValidRecord(buf, 0)) continue;
            return new LocatedCharacter(address, new CharacterRecord(buf, 0));
        }
        return null;
    }

    // --- strategy 2: structural scan ----------------------------------------
    private static LocatedCharacter? FindByStructure(IMemorySource mem, CancellationToken ct)
    {
        int overlap = CharacterFormat.RecordSize - 1;
        byte[] buf = new byte[ChunkSize + overlap];

        foreach (var region in mem.EnumerateRegions())
        {
            ct.ThrowIfCancellationRequested();
            nuint regionEnd = region.Base + region.Size;
            for (nuint start = region.Base; start < regionEnd;)
            {
                nuint remaining = regionEnd - start;
                int want = (int)Math.Min((nuint)ChunkSize, remaining);
                int readLen = (int)Math.Min((nuint)(want + overlap), remaining);
                int read = mem.Read(start, buf, readLen);

                for (int i = 0; i + CharacterFormat.RecordSize <= read; i++)
                {
                    if (!CharacterRecord.IsValidRecord(buf, i)) continue;
                    var rec = new CharacterRecord(buf, i);
                    return new LocatedCharacter(start + (nuint)i, rec);
                }

                if (read < readLen && want > PageSize)
                {
                    var hit = ScanByPage(mem, start, regionEnd, ct);
                    if (hit != null) return hit;
                    break;
                }

                start += (nuint)Math.Max(PageSize, want);
            }
        }
        return null;
    }

    /// <summary>Page-granular fallback for a region whose bulk read failed on an unreadable page.</summary>
    private static LocatedCharacter? ScanByPage(IMemorySource mem, nuint regionStart, nuint regionEnd, CancellationToken ct)
    {
        int overlap = CharacterFormat.RecordSize - 1;
        byte[] buf = new byte[PageSize + overlap];
        for (nuint start = regionStart; start < regionEnd;)
        {
            ct.ThrowIfCancellationRequested();
            nuint remaining = regionEnd - start;
            int want = (int)Math.Min((nuint)PageSize, remaining);
            int readLen = (int)Math.Min((nuint)(want + overlap), remaining);
            int read = mem.Read(start, buf, readLen);

            if (read == 0 && readLen > want)
                read = mem.Read(start, buf, want);

            for (int i = 0; i + CharacterFormat.RecordSize <= read; i++)
            {
                if (!CharacterRecord.IsValidRecord(buf, i)) continue;
                var rec = new CharacterRecord(buf, i);
                return new LocatedCharacter(start + (nuint)i, rec);
            }

            start += (nuint)want;
        }
        return null;
    }

    /// <summary>Re-reads the record into a caller-supplied scratch buffer for the poll loop.</summary>
    public static bool Reread(IMemorySource mem, nuint address, byte[] buffer) =>
        mem.Read(address, buffer, CharacterFormat.RecordSize) == CharacterFormat.RecordSize;

    // --- anchor scan ---------------------------------------------------------
    private static IEnumerable<nuint> FindAnchors(IMemorySource mem, byte[] needle, CancellationToken ct)
    {
        int overlap = needle.Length - 1;
        byte[] buf = new byte[ChunkSize + overlap];
        foreach (var region in mem.EnumerateRegions())
        {
            ct.ThrowIfCancellationRequested();
            nuint regionEnd = region.Base + region.Size;
            for (nuint start = region.Base; start < regionEnd;)
            {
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
                if (read < readLen && want > PageSize)
                {
                    foreach (var hit in ScanByPage(mem, start, regionEnd, needle, ct))
                        yield return hit;
                    break;
                }

                start += (nuint)Math.Max(PageSize, want);
            }
        }
    }

    private static IEnumerable<nuint> ScanByPage(IMemorySource mem, nuint start, nuint regionEnd, byte[] needle, CancellationToken ct)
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

    private static bool Matches(byte[] buf, int i, byte[] needle)
    {
        for (int k = 0; k < needle.Length; k++)
            if (buf[i + k] != needle[k]) return false;
        return true;
    }
}
