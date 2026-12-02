using System.Buffers.Binary;
using System.Text;
using RealmsOfArkaniaBladeOfDestiny.Memory;

namespace RealmsOfArkaniaBladeOfDestiny.Game;

public sealed record LocateResult(
    bool Found,
    nint PartyBufferAddress,
    nint DgroupAddress,
    nint GuestLinearZeroAddress,
    int ValidatorCount,
    int OccupiedHeroCount,
    bool UsedStructuralFallback,
    string StatusMessage)
{
    public nint WorldStateAddress =>
        DgroupAddress != 0 ? DgroupAddress + WorldStateFormat.DgroupBaseOffset : 0;

    public static LocateResult NotFound(string message) =>
        new(false, 0, 0, 0, 0, 0, false, message);
}

/// <summary>
/// Locates the live 7-slot hero buffer (<c>*[DGROUP:0xBC28]</c>) and global game status block
/// (<c>DGROUP:0x2B5C..0x429B</c>) inside a running DOSBox / DOSBox-X process.
/// </summary>
public sealed class GameLocator
{
    // Primary DGROUP anchor: archive filename table head at DGROUP:0x525B (31 bytes)
    public const int PrimaryAnchorDgroupOffset = 0x525B;
    public static readonly byte[] PrimaryAnchorBytes =
        Encoding.ASCII.GetBytes("PLAYM_UK\0KDBACK.DAT\0KCBACK.DAT\0");

    // Corroborating DGROUP validators
    public const int BorlandBannerDgroupOffset = 0x0004;
    public static readonly byte[] BorlandBannerBytes =
        Encoding.ASCII.GetBytes("Borland C++ - Copyright 1991 Borland Intl.\0");

    public const int PauseStringDgroupOffset = 0x42B0;
    public static readonly byte[] PauseStringBytes =
        Encoding.ASCII.GetBytes("P A U S E\0");

    public const int DsaVersionDgroupOffset = 0x4506;
    public static readonly byte[] DsaVersionBytes =
        Encoding.ASCII.GetBytes("DSA VERSION\0");

    public const int BladeDatDgroupOffset = 0x49C7;
    public static readonly byte[] BladeDatBytes =
        Encoding.ASCII.GetBytes("BLADE.DAT\0");

    // Far pointer (offset: u16, segment: u16) to the 7-slot hero buffer in DGROUP BSS
    public const int PartyFarPointerDgroupOffset = 0xBC28;
    public const int RequiredDgroupSpan = 0xBC30;

    public const int MinRequiredValidators = 2;

    // BIOS Data Area constants at guest linear 0x400 (0040:0000)
    public const int BiosDataAreaLinearOffset = 0x0400;
    public const int BiosMemorySizeLinearOffset = 0x0413;
    public const ushort ExpectedCom1Port = 0x03F8;
    public const ushort ExpectedConventionalMemKb = 640;

    private const int ChunkSize = 1024 * 1024; // 1 MiB sweep chunks
    private const int ChunkOverlap = 0x10000;  // 64 KiB overlap so no DGROUP or 7-slot buffer straddles a seam

    public LocateResult Locate(IMemorySource memory, CancellationToken cancellationToken = default) =>
        Locate(memory, allowStructuralFallback: true, cancellationToken);

    public LocateResult Locate(IMemorySource memory, bool allowStructuralFallback, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(memory);
        if (!memory.IsAttached)
            return LocateResult.NotFound("Not attached to a process.");

        var regions = memory.GetReadableRegions();
        if (regions.Count == 0)
            return LocateResult.NotFound("No readable memory regions found in target process.");

        LocateResult? titleScreenDgroupCandidate = null;

        // Pass 1: DGROUP string anchor + BIOS Data Area linear-0 resolution + far pointer [DGROUP:0xBC28]
        foreach (var region in regions)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if ((long)region.Size < RequiredDgroupSpan)
                continue;

            long regionSize = (long)region.Size;
            long offset = 0;
            while (offset < regionSize)
            {
                cancellationToken.ThrowIfCancellationRequested();
                int toRead = (int)Math.Min(ChunkSize, regionSize - offset);
                nint chunkBase = (nint)region.Base + (nint)offset;
                byte[]? chunk = memory.ReadBytes(chunkBase, toRead);
                if (chunk is not null && chunk.Length >= PrimaryAnchorBytes.Length)
                {
                    var span = chunk.AsSpan();
                    int searchFrom = 0;
                    while (searchFrom <= span.Length - PrimaryAnchorBytes.Length)
                    {
                        int hit = span.Slice(searchFrom).IndexOf(PrimaryAnchorBytes);
                        if (hit < 0) break;
                        int matchIndex = searchFrom + hit;
                        searchFrom = matchIndex + 1;

                        nint anchorAddress = chunkBase + matchIndex;
                        nint candidateDgroup = anchorAddress - PrimaryAnchorDgroupOffset;
                        if (candidateDgroup < (nint)region.Base)
                            continue;

                        if (TryEvaluateDgroupCandidate(memory, region, candidateDgroup, out var result))
                        {
                            if (result.OccupiedHeroCount > 0)
                                return result;

                            titleScreenDgroupCandidate ??= result;
                        }
                    }
                }

                if (offset + toRead >= regionSize)
                    break;
                offset += Math.Max(1, toRead - ChunkOverlap);
            }
        }

        // If Pass 1 found a validated DGROUP (even on the title screen before a game is loaded),
        // always prefer that authoritative DGROUP + [0xBC28] buffer over a structural scan that could
        // match a stale buffered copy in guest RAM.
        if (titleScreenDgroupCandidate is not null)
            return titleScreenDgroupCandidate;

        if (!allowStructuralFallback)
        {
            return LocateResult.NotFound(
                "BLADEM.EXE DGROUP was not found in process memory. Start Realms of Arkania: Blade of Destiny in DOSBox and load or begin a game.");
        }

        // Pass 2: Structural fallback scan for 7 contiguous 1,754-byte hero records when DGROUP is absent
        foreach (var region in regions)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if ((long)region.Size < GameFacts.PartyBufferSize)
                continue;

            long regionSize = (long)region.Size;
            long offset = 0;
            while (offset < regionSize)
            {
                cancellationToken.ThrowIfCancellationRequested();
                int toRead = (int)Math.Min(ChunkSize, regionSize - offset);
                nint chunkBase = (nint)region.Base + (nint)offset;
                byte[]? chunk = memory.ReadBytes(chunkBase, toRead);
                if (chunk is not null && chunk.Length >= GameFacts.PartyBufferSize)
                {
                    if (TryFindStructuralPartyInChunk(
                        chunk,
                        chunkBase,
                        0,
                        out var structuralResult))
                    {
                        return structuralResult;
                    }
                }

                if (offset + toRead >= regionSize)
                    break;
                offset += Math.Max(1, toRead - ChunkOverlap);
            }
        }

        return LocateResult.NotFound(
            "BLADEM.EXE was not found in process memory. Start Realms of Arkania: Blade of Destiny in DOSBox and load or begin a game.");
    }

    /// <summary>
    /// Re-verifies immediately before a live write that <c>DGROUP</c> still carries its primary anchor,
    /// its status block prefix, and the same <c>0xBC28</c> far pointer, and that the party buffer
    /// still validates as a 7-slot hero array.
    /// </summary>
    public static bool StillValid(IMemorySource memory, LocateResult located)
    {
        if (!memory.IsAttached || !located.Found || located.PartyBufferAddress == 0)
            return false;

        if (located.DgroupAddress != 0)
        {
            byte[]? anchor = memory.ReadBytes(located.DgroupAddress + PrimaryAnchorDgroupOffset, PrimaryAnchorBytes.Length);
            if (anchor is null || !anchor.AsSpan().SequenceEqual(PrimaryAnchorBytes))
                return false;

            byte[]? statusSlice = memory.ReadBytes(located.WorldStateAddress, WorldStateFormat.LivePrefixLength);
            if (statusSlice is null || !WorldStateFormat.LooksLikeStatusPrefix(statusSlice))
                return false;

            if (located.GuestLinearZeroAddress != 0)
            {
                byte[]? ptrBytes = memory.ReadBytes(located.DgroupAddress + PartyFarPointerDgroupOffset, 4);
                if (ptrBytes is null || ptrBytes.Length < 4)
                    return false;

                ushort ptrOff = BinaryPrimitives.ReadUInt16LittleEndian(ptrBytes.AsSpan(0, 2));
                ushort ptrSeg = BinaryPrimitives.ReadUInt16LittleEndian(ptrBytes.AsSpan(2, 2));
                if (ptrSeg == 0 && ptrOff == 0)
                    return false;

                nint currentPartyAddress = located.GuestLinearZeroAddress + ((ptrSeg << 4) + ptrOff);
                if (currentPartyAddress != located.PartyBufferAddress)
                    return false;
            }
        }

        byte[]? party = memory.ReadBytes(located.PartyBufferAddress, GameFacts.PartyBufferSize);
        if (party is null || !HeroFormat.LooksLikePartyBuffer(party, requireOccupied: located.UsedStructuralFallback))
            return false;

        return true;
    }

    private static bool TryEvaluateDgroupCandidate(
        IMemorySource memory,
        MemoryRegion region,
        nint dgroupAddress,
        out LocateResult result)
    {
        result = LocateResult.NotFound(string.Empty);

        byte[]? dgroupBytes = memory.ReadBytes(dgroupAddress, RequiredDgroupSpan);
        if (dgroupBytes is null || dgroupBytes.Length < RequiredDgroupSpan)
            return false;

        var dgSpan = dgroupBytes.AsSpan();
        if (!dgSpan.Slice(PrimaryAnchorDgroupOffset, PrimaryAnchorBytes.Length).SequenceEqual(PrimaryAnchorBytes))
            return false;

        int validators = 0;
        if (dgSpan.Slice(BorlandBannerDgroupOffset, BorlandBannerBytes.Length).SequenceEqual(BorlandBannerBytes))
            validators++;
        if (dgSpan.Slice(PauseStringDgroupOffset, PauseStringBytes.Length).SequenceEqual(PauseStringBytes))
            validators++;
        if (dgSpan.Slice(DsaVersionDgroupOffset, DsaVersionBytes.Length).SequenceEqual(DsaVersionBytes))
            validators++;
        if (dgSpan.Slice(BladeDatDgroupOffset, BladeDatBytes.Length).SequenceEqual(BladeDatBytes))
            validators++;

        if (validators < MinRequiredValidators)
            return false;

        var statusSlice = dgSpan.Slice(WorldStateFormat.DgroupBaseOffset, WorldStateFormat.LivePrefixLength);
        if (!WorldStateFormat.LooksLikeStatusPrefix(statusSlice))
            return false;

        ushort ptrOff = BinaryPrimitives.ReadUInt16LittleEndian(dgSpan.Slice(PartyFarPointerDgroupOffset, 2));
        ushort ptrSeg = BinaryPrimitives.ReadUInt16LittleEndian(dgSpan.Slice(PartyFarPointerDgroupOffset + 2, 2));

        // Reject an uninitialized/zero pointer (for example, inside an unexecuted disk buffer copy of the EXE image)
        if (ptrSeg == 0 && ptrOff == 0)
            return false;

        int partyLinear = (ptrSeg << 4) + ptrOff;
        if (partyLinear < 0x1000 || partyLinear > 0xA0000 - GameFacts.PartyBufferSize)
            return false;

        if (!TryFindGuestLinearZero(memory, region, dgroupAddress, out nint guestZero))
            return false;

        nint partyAddress = guestZero + partyLinear;
        byte[]? partyBytes = memory.ReadBytes(partyAddress, GameFacts.PartyBufferSize);
        if (partyBytes is null || !HeroFormat.LooksLikePartyBuffer(partyBytes, requireOccupied: false))
            return false;

        int occupied = CountOccupiedSlots(partyBytes);
        string msg = occupied > 0
            ? $"Located BLADEM.EXE (DGROUP 0x{dgroupAddress:X}, {validators}/4 validators, party {ptrSeg:X4}:{ptrOff:X4} -> 0x{partyAddress:X}, {occupied} active hero(es))."
            : $"Located BLADEM.EXE on title screen (DGROUP 0x{dgroupAddress:X}, {validators}/4 validators, party buffer 0x{partyAddress:X} empty — load or start a game).";

        result = new LocateResult(
            Found: true,
            PartyBufferAddress: partyAddress,
            DgroupAddress: dgroupAddress,
            GuestLinearZeroAddress: guestZero,
            ValidatorCount: validators,
            OccupiedHeroCount: occupied,
            UsedStructuralFallback: false,
            StatusMessage: msg);
        return true;
    }

    private static bool TryFindGuestLinearZero(
        IMemorySource memory,
        MemoryRegion dgroupRegion,
        nint dgroupAddress,
        out nint guestLinearZero)
    {
        guestLinearZero = 0;

        // In DOSBox, DGROUP is in conventional memory (< 640 KB = 0xA0000 bytes after guest linear 0).
        // Moreover, DGROUP is a real-mode segment base so (dgroupAddress - guestLinearZero) is a multiple of 16.
        long minGuestZero = Math.Max((long)dgroupRegion.Base, (long)dgroupAddress - 0x9F000);
        long maxGuestZero = (long)dgroupAddress - 0x1000;
        if (maxGuestZero < minGuestZero)
            return false;

        int windowLen = (int)(maxGuestZero - minGuestZero + 0x500);
        byte[]? window = memory.ReadBytes((nint)minGuestZero, windowLen);
        if (window is null || window.Length < 0x420)
            return false;

        var span = window.AsSpan();
        for (int off = 0; off <= span.Length - 0x420; off++)
        {
            nint candZero = (nint)minGuestZero + off;
            long dgLinear = (long)dgroupAddress - (long)candZero;
            if ((dgLinear & 0x0F) != 0 || dgLinear < 0x1000 || dgLinear >= 0xA0000)
                continue;

            ushort com1 = BinaryPrimitives.ReadUInt16LittleEndian(span.Slice(off + BiosDataAreaLinearOffset, 2));
            ushort memKb = BinaryPrimitives.ReadUInt16LittleEndian(span.Slice(off + BiosMemorySizeLinearOffset, 2));
            if (com1 == ExpectedCom1Port && memKb == ExpectedConventionalMemKb)
            {
                guestLinearZero = candZero;
                return true;
            }
        }

        return false;
    }

    private static bool TryFindStructuralPartyInChunk(
        byte[] chunk,
        nint chunkBase,
        nint knownDgroupAddress,
        out LocateResult result)
    {
        result = LocateResult.NotFound(string.Empty);
        var span = chunk.AsSpan();
        int limit = span.Length - GameFacts.PartyBufferSize;

        for (int i = 0; i <= limit; i++)
        {
            // Fast pre-check on slot 0: archetype 1..12, sex 0..1, deity 1..14, printable uppercase/letter first char
            byte arch = span[i + HeroFormat.ArchetypeOffset];
            if (arch < 1 || arch > 12) continue;

            byte firstChar = span[i + HeroFormat.NameOffset];
            if (!char.IsAsciiLetter((char)firstChar)) continue;

            byte sex = span[i + HeroFormat.SexOffset];
            if (sex > 1) continue;

            byte deity = span[i + HeroFormat.DeityOffset];
            if (deity > 14) continue;

            var window = span.Slice(i, GameFacts.PartyBufferSize);
            if (!HeroFormat.LooksLikePartyBuffer(window, requireOccupied: true))
                continue;

            int occupied = CountOccupiedSlots(window);
            nint partyAddr = chunkBase + i;
            result = new LocateResult(
                Found: true,
                PartyBufferAddress: partyAddr,
                DgroupAddress: knownDgroupAddress,
                GuestLinearZeroAddress: 0,
                ValidatorCount: 0,
                OccupiedHeroCount: occupied,
                UsedStructuralFallback: true,
                StatusMessage: $"Located party via structural 7-record scan at 0x{partyAddr:X} ({occupied} active hero(es)).");
            return true;
        }

        return false;
    }

    public static int CountOccupiedSlots(ReadOnlySpan<byte> partyBuffer)
    {
        int count = 0;
        for (int slot = 0; slot < GameFacts.TotalHeroSlots; slot++)
        {
            var slice = partyBuffer.Slice(slot * HeroFormat.RecordSize, HeroFormat.RecordSize);
            if (!HeroFormat.IsEmptySlot(slice) && HeroFormat.LooksLikeOccupiedHero(slice))
                count++;
        }
        return count;
    }
}
