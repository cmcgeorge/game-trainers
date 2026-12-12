using FountainOfDreamsTrainer.Game;

namespace FountainOfDreamsTrainer.Memory;

/// <summary>How a party was found — shown to the user so a weak hit is obvious.</summary>
public enum LocateMethod
{
    /// <summary>Nothing found.</summary>
    None,

    /// <summary>
    /// Through <c>KEH.EXE</c>'s data group: the anchor literal plus at least
    /// <see cref="PartyLayout.MinValidators"/> further literals at their own offsets, then the roster
    /// at <c>DS:0xBF24</c>. The normal case.
    /// </summary>
    DataGroup,

    /// <summary>
    /// Structural fallback whose save-block header <i>and</i> the game's member pointer table
    /// (<c>DS:0xDAE8</c>, outside the save block) agree with the roster — the running game's own
    /// roster, found without the anchor.
    /// </summary>
    StructuralLive,

    /// <summary>
    /// Structural fallback whose save-block header agrees but whose member pointer table does not:
    /// either the live roster in a guest whose memory is not laid out linearly, or a copy of a save
    /// file (for instance in the emulator's own file buffers), where an edit reaches nothing.
    /// </summary>
    StructuralSaveImage,
}

/// <summary>A located character: its live address, roster slot, place in the marching order and a copy of its record.</summary>
public sealed class LocatedCharacter
{
    /// <summary>Live address of the 332-byte record.</summary>
    public nuint Address { get; }

    /// <summary>Roster slot, 0..4.</summary>
    public int Slot { get; }

    /// <summary>Place in the marching order (0 = leader), or -1 when the game's order bytes do not list it right now.</summary>
    public int Position { get; }

    /// <summary>The person id the slot held when it was located; every write checks it is still there.</summary>
    public int PersonId { get; }

    /// <summary>A copy of the record as read.</summary>
    public CharacterRecord Record { get; }

    public LocatedCharacter(nuint address, int slot, int position, CharacterRecord record)
    {
        Address = address;
        Slot = slot;
        Position = position;
        Record = record;
        PersonId = record.PersonId;
    }

    public override string ToString() => $"{Record.Name} (slot {Slot}) @ 0x{(ulong)Address:X}";
}

/// <summary>The located party: where its roster is, how it was found, and its members in marching order.</summary>
public sealed class LocatedParty
{
    /// <summary>How it was found.</summary>
    public LocateMethod Method { get; }

    /// <summary>Live address of <c>DGROUP:0000</c>; 0 for the structural fallback.</summary>
    public nuint Dgroup { get; }

    /// <summary>Live address of roster slot 0 (<c>DS:0xBF24</c>).</summary>
    public nuint RosterBase { get; }

    /// <summary>How many validator literals lined up (data-group locates only).</summary>
    public int ValidatorsMatched { get; }

    /// <summary>The occupied slots, in marching order (any slot the order bytes do not list comes last).</summary>
    public IReadOnlyList<LocatedCharacter> Members { get; }

    /// <summary>True when the party count and marching order describe exactly the occupied slots.</summary>
    public bool OrderConsistent { get; }

    /// <summary>True when the game's member pointer table agrees with the marching order.</summary>
    public bool PointersConsistent { get; }

    /// <summary>The party money as read.</summary>
    public long PartyMoney { get; }

    /// <summary>A sentence describing the evidence, for the status line.</summary>
    public string Evidence { get; }

    public LocatedParty(LocateMethod method, nuint dgroup, nuint rosterBase, int validatorsMatched,
        IReadOnlyList<LocatedCharacter> members, bool orderConsistent, bool pointersConsistent,
        long partyMoney, string evidence)
    {
        Method = method;
        Dgroup = dgroup;
        RosterBase = rosterBase;
        ValidatorsMatched = validatorsMatched;
        Members = members;
        OrderConsistent = orderConsistent;
        PointersConsistent = pointersConsistent;
        PartyMoney = partyMoney;
        Evidence = evidence;
    }

    /// <summary>Live address of the party money (<c>DS:0xBEF8</c>, 0x2C bytes before the roster).</summary>
    public nuint PartyMoneyAddress => RosterBase - (nuint)(PartyLayout.RosterOffset - PartyLayout.PartyMoneyOffset);

    /// <summary>Live address of the game's member pointer table (<c>DS:0xDAE8</c>).</summary>
    public nuint MemberPointersAddress => RosterBase + (nuint)(PartyLayout.MemberPointersOffset - PartyLayout.RosterOffset);

    /// <summary>Live address of roster slot <paramref name="slot"/>.</summary>
    public nuint SlotAddress(int slot) => RosterBase + (nuint)(slot * CharacterFormat.RecordSize);

    /// <summary>True when the roster is known to be the running game's (anchored, or pointer table confirmed).</summary>
    public bool IsConfirmedLive => Method is LocateMethod.DataGroup or LocateMethod.StructuralLive;
}

/// <summary>The outcome of <see cref="GameLocator.Locate"/>.</summary>
public sealed class LocateResult
{
    /// <summary>The party, or null.</summary>
    public LocatedParty? Party { get; }

    /// <summary>
    /// Set when the data group was found but its roster was empty or not plausible: the game is
    /// running, it just has no party loaded (or it is a different build). The fallback is not run
    /// then — the live roster is known not to hold a party, so anything else it found would be a copy.
    /// </summary>
    public nuint DgroupWithoutParty { get; }

    /// <summary>What to tell the user.</summary>
    public string Message { get; }

    public LocateResult(LocatedParty? party, nuint dgroupWithoutParty, string message)
    {
        Party = party;
        DgroupWithoutParty = dgroupWithoutParty;
        Message = message;
    }

    /// <summary>True when a party was found.</summary>
    public bool Found => Party != null;
}

/// <summary>
/// A fresh read of the party state: money, count, marching order and the five roster slots, all
/// from one read of <see cref="PartyLayout.PartyStateLength"/> bytes starting at the money.
/// </summary>
public sealed class PartySnapshot
{
    private readonly byte[] _state;

    public PartySnapshot(byte[] state)
    {
        if (state.Length < PartyLayout.PartyStateLength)
            throw new ArgumentException("party state is too short", nameof(state));
        _state = state;
        Occupied = PartyLayout.OccupiedSlots(Roster);
        Order = PartyLayout.MarchingOrder(Count, OrderBytes, Occupied);
    }

    private const int CountAt = PartyLayout.PartyCountOffset - PartyLayout.PartyMoneyOffset;
    private const int OrderAt = PartyLayout.MarchingOrderOffset - PartyLayout.PartyMoneyOffset;
    private const int RosterAt = PartyLayout.RosterOffset - PartyLayout.PartyMoneyOffset;

    /// <summary>The party money.</summary>
    public long Money => PartyLayout.ReadMoney(_state);

    /// <summary>The game's party count byte.</summary>
    public int Count => _state[CountAt];

    /// <summary>The five marching-order bytes.</summary>
    public ReadOnlySpan<byte> OrderBytes => _state.AsSpan(OrderAt, CharacterFormat.RosterSlots);

    /// <summary>The five roster slots.</summary>
    public ReadOnlySpan<byte> Roster => _state.AsSpan(RosterAt, CharacterFormat.RosterBytes);

    /// <summary>Slots whose name byte is non-zero.</summary>
    public List<int> Occupied { get; }

    /// <summary>The marching order, or null when the count and order bytes disagree with the occupied slots.</summary>
    public int[]? Order { get; }

    /// <summary>Copies slot <paramref name="slot"/>'s record into <paramref name="buffer"/>.</summary>
    public void CopySlot(int slot, byte[] buffer) =>
        Roster.Slice(slot * CharacterFormat.RecordSize, CharacterFormat.RecordSize).CopyTo(buffer);

    /// <summary>Person id in slot <paramref name="slot"/>.</summary>
    public int PersonIdOf(int slot) => Roster[slot * CharacterFormat.RecordSize + CharacterFormat.OffPersonId];

    /// <summary>
    /// The occupied slots in display order — marching order first, then any slot the order bytes do
    /// not list — paired with their person ids. Two snapshots with equal keys hold the same people in
    /// the same places.
    /// </summary>
    public string MembershipKey =>
        string.Join(",", DisplayOrder().Select(s => $"{s}:{PersonIdOf(s)}"));

    /// <summary>Occupied slots, marching order first.</summary>
    public List<int> DisplayOrder()
    {
        var slots = new List<int>();
        if (Order != null) slots.AddRange(Order);
        foreach (int s in Occupied) if (!slots.Contains(s)) slots.Add(s);
        return slots;
    }
}

/// <summary>
/// Finds the running game's party inside the attached emulator.
///
/// <para><b>Primary: the data group.</b> <c>KEH.EXE</c> has one data group and the party is a set
/// of globals in it (<see cref="PartyLayout"/>). DOS relocates the program, so the trainer sweeps the
/// emulator for <see cref="PartyLayout.Anchor"/>, subtracts its <c>DS:</c> offset to get
/// <c>DGROUP:0000</c>, and believes the candidate only when at least
/// <see cref="PartyLayout.MinValidators"/> further literals sit at their own offsets. It then reads
/// the five roster slots at <c>DS:0xBF24</c> and the party money at <c>DS:0xBEF8</c>. A slot is
/// empty when its name byte is 0 (the game's own test); every other slot must pass
/// <see cref="CharacterRecord.IsValidRecord"/>, or the candidate is rejected as "found the game,
/// but its roster does not look like this build's". The party count, marching order and member
/// pointer table are checked and reported but not required, because the game passes through
/// states where they briefly disagree (its reorder command).</para>
///
/// <para><b>Fallback: structure.</b> Only when no data group is found at all — for instance when a
/// guest OS pages the DOS program's memory so the data group is not one contiguous run — the
/// structural <see cref="PartyLocator"/> runs. It is labelled as such and prefers the live roster
/// over a copy of a save file (<see cref="LocateMethod"/>).</para>
///
/// <para>Established by static analysis of the unpacked <c>KEH.EXE</c> only; no live game was run.</para>
/// </summary>
public static class GameLocator
{
    private const int ChunkSize = 1 << 20;   // 1 MiB scan window
    private const int PageSize = 0x1000;     // salvage granularity when a chunk read fails

    /// <summary>Locates the party: the data group first, the structural fallback only if no data group exists.</summary>
    public static LocateResult Locate(IMemorySource mem, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(mem);
        var anchor = PartyLayout.Anchor;
        LocatedParty? best = null;
        nuint withoutParty = 0;
        int withoutPartyMatched = 0;
        int anchorHits = 0;

        foreach (nuint hit in Scan(mem, anchor.Bytes, ct))
        {
            ct.ThrowIfCancellationRequested();
            anchorHits++;
            if (hit < (nuint)anchor.DgroupOffset) continue;
            nuint dgroup = hit - (nuint)anchor.DgroupOffset;

            int matched = CountValidators(mem, dgroup);
            if (matched < PartyLayout.MinValidators) continue;

            var party = ReadDataGroupParty(mem, dgroup, matched, out bool readable);
            if (party == null)
            {
                if (readable && matched > withoutPartyMatched) { withoutParty = dgroup; withoutPartyMatched = matched; }
                continue;
            }

            // Every validator matching is conclusive; otherwise keep the strongest candidate.
            if (matched == PartyLayout.Validators.Length)
                return new LocateResult(party, 0, party.Evidence);
            if (best == null || matched > best.ValidatorsMatched) best = party;
        }

        // A better-attested data group with no party loaded is the running game; a weaker candidate
        // that does hold a party would be a stale copy.
        if (best != null && best.ValidatorsMatched >= withoutPartyMatched) return new LocateResult(best, 0, best.Evidence);

        if (withoutParty != 0)
            return new LocateResult(null, withoutParty,
                $"Found Fountain of Dreams' data group at 0x{(ulong)withoutParty:X}, but its roster holds no party " +
                "(still on the title or loading?) or does not look like this build's. Load the game, then Re-scan.");

        var fallback = PartyLocator.Find(mem, ct);
        if (fallback != null) return new LocateResult(fallback, 0, fallback.Evidence);

        return new LocateResult(null, 0, anchorHits == 0
            ? "Fountain of Dreams' data group was not found, and no roster-shaped data either. Is KEH.EXE running in this process?"
            : $"Found the anchor text {anchorHits} time(s) but never with its validators at their offsets, and no roster-shaped data. A different build?");
    }

    /// <summary>Reads the party at a candidate data group, or null (with <paramref name="readable"/> telling a missing window from an implausible one).</summary>
    private static LocatedParty? ReadDataGroupParty(IMemorySource mem, nuint dgroup, int matched, out bool readable)
    {
        nuint rosterBase = dgroup + PartyLayout.RosterOffset;
        var snap = ReadSnapshot(mem, rosterBase);
        readable = snap != null;
        if (snap == null || snap.Occupied.Count == 0) return null;
        foreach (int s in snap.Occupied)
        {
            var rec = new byte[CharacterFormat.RecordSize];
            snap.CopySlot(s, rec);
            if (!CharacterRecord.IsValidRecord(rec, 0)) return null;
        }

        bool pointers = snap.Order != null && PointersAgree(mem, rosterBase, snap.Order);
        var members = BuildMembers(snap, rosterBase);
        string order = snap.Order == null
            ? "the count and marching order do not match the roster right now"
            : pointers ? "marching order and member pointers agree" : "marching order agrees; member pointers do not";
        string evidence =
            $"Found {members.Count} party member(s) through the data group at 0x{(ulong)dgroup:X} " +
            $"({matched}/{PartyLayout.Validators.Length} validators; {order}). Party money ${snap.Money:N0}.";
        return new LocatedParty(LocateMethod.DataGroup, dgroup, rosterBase, matched, members,
            snap.Order != null, pointers, snap.Money, evidence);
    }

    private static int CountValidators(IMemorySource mem, nuint dgroup)
    {
        int matched = 0;
        foreach (var v in PartyLayout.Validators)
            if (Matches(mem, dgroup + (nuint)v.DgroupOffset, v.Bytes)) matched++;
        return matched;
    }

    private static bool Matches(IMemorySource mem, nuint address, byte[] want)
    {
        var got = mem.Read(address, want.Length);
        return got.Length == want.Length && got.AsSpan().SequenceEqual(want);
    }

    // --- shared by both locators and the poll loop ------------------------------

    /// <summary>
    /// Reads the party state (money through the end of the roster) for a roster at
    /// <paramref name="rosterBase"/>, or null when it cannot be read.
    /// </summary>
    public static PartySnapshot? ReadSnapshot(IMemorySource mem, nuint rosterBase)
    {
        nuint back = (nuint)(PartyLayout.RosterOffset - PartyLayout.PartyMoneyOffset);
        if (mem == null || rosterBase < back) return null;
        var buf = mem.Read(rosterBase - back, PartyLayout.PartyStateLength);
        return buf.Length == PartyLayout.PartyStateLength ? new PartySnapshot(buf) : null;
    }

    /// <summary>Reads the party state of a located party.</summary>
    public static PartySnapshot? ReadSnapshot(IMemorySource mem, LocatedParty party) =>
        ReadSnapshot(mem, party.RosterBase);

    /// <summary>True when the game's member pointer table behind <paramref name="rosterBase"/> agrees with <paramref name="order"/>.</summary>
    internal static bool PointersAgree(IMemorySource mem, nuint rosterBase, IReadOnlyList<int> order)
    {
        var ptrs = mem.Read(rosterBase + (nuint)(PartyLayout.MemberPointersOffset - PartyLayout.RosterOffset),
            CharacterFormat.RosterSlots * 2);
        return ptrs.Length == CharacterFormat.RosterSlots * 2 && PartyLayout.PointersMatch(order, ptrs);
    }

    /// <summary>The members of a snapshot in display order, with live addresses.</summary>
    internal static List<LocatedCharacter> BuildMembers(PartySnapshot snap, nuint rosterBase)
    {
        var members = new List<LocatedCharacter>();
        foreach (int s in snap.DisplayOrder())
        {
            var rec = new byte[CharacterFormat.RecordSize];
            snap.CopySlot(s, rec);
            int position = snap.Order == null ? -1 : Array.IndexOf(snap.Order, s);
            members.Add(new LocatedCharacter(rosterBase + (nuint)(s * CharacterFormat.RecordSize), s, position,
                new CharacterRecord(rec)));
        }
        return members;
    }

    /// <summary>
    /// Re-resolves the members of an already-located party from the same addresses (no sweep) — after
    /// a member joins, is stored or the order changes. Null when the roster no longer validates.
    /// </summary>
    public static LocatedParty? Refresh(IMemorySource mem, LocatedParty party)
    {
        ArgumentNullException.ThrowIfNull(mem);
        ArgumentNullException.ThrowIfNull(party);
        if (!StillValid(mem, party)) return null;
        var snap = ReadSnapshot(mem, party.RosterBase);
        if (snap == null || snap.Occupied.Count == 0) return null;
        foreach (int s in snap.Occupied)
        {
            var rec = new byte[CharacterFormat.RecordSize];
            snap.CopySlot(s, rec);
            if (!CharacterRecord.IsValidRecord(rec, 0)) return null;
        }
        bool pointers = snap.Order != null && PointersAgree(mem, party.RosterBase, snap.Order);
        return new LocatedParty(party.Method, party.Dgroup, party.RosterBase, party.ValidatorsMatched,
            BuildMembers(snap, party.RosterBase), snap.Order != null, pointers, snap.Money, party.Evidence);
    }

    /// <summary>
    /// True when the located addresses still mean what they meant: for a data-group locate, the
    /// anchor is still at its offset; for a structural one, the save-block header still describes the
    /// roster. Checked before every write and on every poll tick.
    /// </summary>
    public static bool StillValid(IMemorySource mem, LocatedParty party)
    {
        if (mem == null || party == null) return false;
        if (party.Method == LocateMethod.DataGroup)
            return party.Dgroup != 0 && Matches(mem, party.Dgroup + (nuint)PartyLayout.Anchor.DgroupOffset, PartyLayout.Anchor.Bytes);
        var snap = ReadSnapshot(mem, party.RosterBase);
        return snap != null && snap.Order != null;
    }

    /// <summary>
    /// The guard every record write goes through, right before it is committed:
    /// <see cref="StillValid"/>, and the member's slot still holds a character (name byte non-zero)
    /// with the same person id. Fails when the game exited or reloaded, or the member was stored and
    /// someone else now has the slot.
    /// </summary>
    public static bool CanWriteMember(IMemorySource mem, LocatedParty party, LocatedCharacter member)
    {
        if (mem == null || party == null || member == null || !StillValid(mem, party)) return false;
        var head = mem.Read(member.Address, CharacterFormat.OffPersonId + 1);
        return head.Length == CharacterFormat.OffPersonId + 1
            && head[CharacterFormat.OffName] != 0
            && head[CharacterFormat.OffPersonId] == member.PersonId;
    }

    // --- byte-pattern sweep ---------------------------------------------------

    /// <summary>
    /// Yields every address whose bytes match <paramref name="needle"/>. Windows overlap by a
    /// needle length, so a match straddling a window edge is still seen.
    /// </summary>
    private static IEnumerable<nuint> Scan(IMemorySource mem, byte[] needle, CancellationToken ct)
    {
        int overlap = needle.Length - 1;
        byte[] buf = new byte[ChunkSize + overlap];

        foreach (var region in Coalesce(mem.EnumerateRegions()))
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

                if (read >= needle.Length)
                {
                    for (int i = 0; i + needle.Length <= read; i++)
                        if (Matches(buf, i, needle))
                            yield return start + (nuint)i;
                }
                else if (want > PageSize)
                {
                    // ProcessMemory.Read is all-or-nothing: salvage this chunk page by page.
                    nuint salvageEnd = start + (nuint)readLen < regionEnd ? start + (nuint)readLen : regionEnd;
                    foreach (var hit in ScanByPage(mem, start, salvageEnd, needle, ct))
                        yield return hit;
                }

                start += (nuint)Math.Max(PageSize, want);
            }
        }
    }

    /// <summary>
    /// Merges regions that touch, so a match straddling two adjacent commits (which
    /// <c>VirtualQueryEx</c> reports separately when their protection differs) is still found.
    /// </summary>
    public static IEnumerable<MemoryRegion> Coalesce(IEnumerable<MemoryRegion> regions)
    {
        MemoryRegion? pending = null;
        foreach (var r in regions)
        {
            if (r.Size == 0) continue;
            if (pending is null) { pending = r; continue; }
            var p = pending.Value;
            nuint end = p.Base + p.Size;
            if (end >= p.Base && end == r.Base && p.Size + r.Size >= p.Size)
                pending = new MemoryRegion(p.Base, p.Size + r.Size);
            else
            {
                yield return p;
                pending = r;
            }
        }
        if (pending is not null) yield return pending.Value;
    }

    private static IEnumerable<nuint> ScanByPage(IMemorySource mem, nuint start, nuint end, byte[] needle, CancellationToken ct)
    {
        int overlap = needle.Length - 1;
        byte[] page = new byte[PageSize + overlap];
        for (nuint p = start; p < end; p += PageSize)
        {
            ct.ThrowIfCancellationRequested();
            nuint remaining = end - p;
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
