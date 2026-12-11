using FountainOfDreamsTrainer.Game;

namespace FountainOfDreamsTrainer.Memory;

/// <summary>
/// The <b>structural fallback</b> for <see cref="GameLocator"/>: finds the roster by its shape
/// when <c>KEH.EXE</c>'s data group cannot be found (for instance a guest OS that pages the DOS
/// program's memory, so the 64 KB data group is not one contiguous run in the emulator).
///
/// <para>A candidate is a window of <see cref="CharacterFormat.RosterSlots"/> contiguous
/// <see cref="CharacterFormat.RecordSize"/>-byte slots in which every slot is empty (name byte 0,
/// the game's own test) or passes <see cref="CharacterRecord.IsValidRecord"/>, at least one is
/// occupied, <b>and</b> the save-block header in front of it agrees: the party count byte equals
/// the number of occupied slots and the marching order lists exactly those slots. The occupied
/// slots need not be packed from slot 0 — storing a member frees its slot in place — so every
/// valid record found is tried at each of the five slot positions.</para>
///
/// <para>The header requirement is what rejects the game's "Store a member" list — up to three
/// packed records in the current area's far buffer (<c>[DS:0x1A2E]</c> + 0x20, count word at +0x1E,
/// <c>KEH.EXE</c> 0x7349) — which has no such header. A copy of a save file <i>does</i> carry the
/// header, so candidates are ranked: a window whose member pointer table (<c>DS:0xDAE8</c>, outside
/// the save block, filled only by the running game) also agrees is <see cref="LocateMethod.StructuralLive"/>
/// and wins outright; otherwise the best <see cref="LocateMethod.StructuralSaveImage"/> window
/// (most members, first found) is returned and labelled as possibly a copy.</para>
/// </summary>
public static class PartyLocator
{
    private const int ChunkSize = 1 << 20;   // 1 MiB scan window
    private const int PageSize = 0x1000;      // salvage granularity

    /// <summary>Bytes from the party money (the start of what a candidate needs) to roster slot 0.</summary>
    private static readonly int HeaderBytes = PartyLayout.RosterOffset - PartyLayout.PartyMoneyOffset;

    /// <summary>Finds the best roster-shaped window, or null.</summary>
    public static LocatedParty? Find(IMemorySource mem, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(mem);
        var tried = new HashSet<nuint>();
        LocatedParty? best = null;
        int overlap = CharacterFormat.RecordSize - 1;
        byte[] buf = new byte[ChunkSize + overlap];

        foreach (var region in GameLocator.Coalesce(mem.EnumerateRegions()))
        {
            ct.ThrowIfCancellationRequested();
            nuint regionEnd = region.Base + region.Size;
            if (regionEnd < region.Base) regionEnd = nuint.MaxValue;
            for (nuint start = region.Base; start < regionEnd;)
            {
                ct.ThrowIfCancellationRequested();
                nuint remaining = regionEnd - start;
                int want = (int)Math.Min((nuint)ChunkSize, remaining);
                int readLen = (int)Math.Min((nuint)(want + overlap), remaining);
                int read = mem.Read(start, buf, readLen);

                if (read >= CharacterFormat.RecordSize)
                {
                    if (ScanBuffer(mem, buf, read, start, tried, ref best)) return best;
                }
                else if (want > PageSize)
                {
                    if (ScanByPage(mem, start, regionEnd, ct, tried, ref best)) return best;
                    break;
                }

                start += (nuint)Math.Max(PageSize, want);
            }
        }

        return best;
    }

    /// <summary>Page-granular fallback for a region whose bulk read failed on an unreadable page.</summary>
    private static bool ScanByPage(IMemorySource mem, nuint regionStart, nuint regionEnd, CancellationToken ct,
        HashSet<nuint> tried, ref LocatedParty? best)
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
            if (read == 0 && readLen > want) read = mem.Read(start, buf, want);
            if (read >= CharacterFormat.RecordSize && ScanBuffer(mem, buf, read, start, tried, ref best)) return true;
            start += (nuint)want;
        }
        return false;
    }

    /// <summary>Tries every valid record in the buffer at each slot position. True when a live roster was found.</summary>
    private static bool ScanBuffer(IMemorySource mem, byte[] buf, int read, nuint windowBase,
        HashSet<nuint> tried, ref LocatedParty? best)
    {
        for (int i = 0; i + CharacterFormat.RecordSize <= read; i++)
        {
            if (!CharacterRecord.IsValidRecord(buf, i)) continue;
            nuint record = windowBase + (nuint)i;
            for (int slot = 0; slot < CharacterFormat.RosterSlots; slot++)
            {
                nuint offsetBack = (nuint)(slot * CharacterFormat.RecordSize + HeaderBytes);
                if (record < offsetBack) continue;
                nuint rosterBase = record - (nuint)(slot * CharacterFormat.RecordSize);
                if (!tried.Add(rosterBase)) continue;

                var candidate = Evaluate(mem, rosterBase);
                if (candidate == null) continue;
                if (candidate.Method == LocateMethod.StructuralLive) { best = candidate; return true; }
                if (best == null || candidate.Members.Count > best.Members.Count) best = candidate;
            }
        }
        return false;
    }

    /// <summary>Evaluates the window whose slot 0 is at <paramref name="rosterBase"/>, or null.</summary>
    internal static LocatedParty? Evaluate(IMemorySource mem, nuint rosterBase)
    {
        var snap = GameLocator.ReadSnapshot(mem, rosterBase);
        if (snap == null || snap.Occupied.Count == 0 || snap.Order == null) return null;
        var rec = new byte[CharacterFormat.RecordSize];
        for (int s = 0; s < CharacterFormat.RosterSlots; s++)
        {
            snap.CopySlot(s, rec);
            if (rec[CharacterFormat.OffName] == 0) continue;   // empty slot: stale bytes are fine
            if (!CharacterRecord.IsValidRecord(rec, 0)) return null;
        }

        bool live = GameLocator.PointersAgree(mem, rosterBase, snap.Order);
        var members = GameLocator.BuildMembers(snap, rosterBase);
        string evidence = live
            ? $"Structural fallback: found {members.Count} party member(s) at 0x{(ulong)rosterBase:X}; its save header " +
              "and the game's member pointers agree, so this is the running game's roster, found without the data-group anchor. " +
              $"Party money ${snap.Money:N0}."
            : $"Structural fallback: found {members.Count} party member(s) at 0x{(ulong)rosterBase:X} with a matching save header " +
              "but no member pointer table — this may be a copy of a save file, where edits change nothing. " +
              "Check that an edit shows up in the game.";
        return new LocatedParty(live ? LocateMethod.StructuralLive : LocateMethod.StructuralSaveImage,
            0, rosterBase, 0, members, true, live, snap.Money, evidence);
    }
}
