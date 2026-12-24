using GameTrainers.Common.Memory;
using XWingTrainer.Game;

namespace XWingTrainer.Memory;

/// <summary>Result of locating <c>BWING.EXE</c>'s <c>DGROUP</c> inside DOSBox / DOSBox-X guest memory.</summary>
public sealed record LocateResult(
    nint DgroupBase,
    nint PilotBufferAddress,
    nint RegistrationPilotBufferAddress,
    int ValidatorCount,
    bool HasLoadedPilot,
    string ActivePilotName);

/// <summary>
/// Locates <c>BWING.EXE</c>'s <c>DGROUP</c> in DOSBox / DOSBox-X memory by scanning for the
/// overlay table <c>"BFRONT.OVL\0BFLIGHT.OVL\0"</c> at <c>DGROUP:0x14B1</c> and verifying the
/// corroborating rank/medal/tour tables (<c>0x10C6</c>, <c>0x10F2</c>, <c>0x1106</c>) and MS C 7.0 header (<c>0x002B</c>).
/// </summary>
public static class GameLocator
{
    private const int ChunkSize = 4 * 1024 * 1024;
    private const int DgroupValidationReadLength = 0x7000;

    /// <summary>
    /// Scans all readable memory regions in <paramref name="source"/> for <c>BWING.EXE</c>'s <c>DGROUP</c>.
    /// </summary>
    public static LocateResult? Locate(IMemorySource source)
    {
        ArgumentNullException.ThrowIfNull(source);
        if (!source.IsOpen) return null;

        byte[] needle = XWingFormat.PrimaryAnchorBytes;
        int overlap = needle.Length + XWingFormat.DgroupOffPrimaryAnchor;

        LocateResult? best = null;
        int bestScore = int.MinValue;

        foreach (MemoryRegion region in source.EnumerateRegions())
        {
            long regionSize = (long)region.Size;
            if (regionSize < DgroupValidationReadLength) continue;

            long offset = 0;
            while (offset < regionSize)
            {
                int toRead = (int)Math.Min(ChunkSize, regionSize - offset);
                if (toRead < needle.Length) break;

                nint chunkAddr = (nint)region.Base + (nint)offset;
                byte[]? buffer = source.ReadBytes(chunkAddr, toRead);
                if (buffer is not null)
                {
                    int searchPos = 0;
                    while (searchPos <= buffer.Length - needle.Length)
                    {
                        int hit = buffer.AsSpan(searchPos).IndexOf(needle);
                        if (hit < 0) break;

                        int matchIndex = searchPos + hit;
                        nint anchorAddr = chunkAddr + matchIndex;
                        nint candidateDgroup = anchorAddr - XWingFormat.DgroupOffPrimaryAnchor;

                        if (candidateDgroup >= (nint)region.Base)
                        {
                            var candidate = TryEvaluateCandidate(source, candidateDgroup, out int score);
                            if (candidate is not null && score > bestScore)
                            {
                                best = candidate;
                                bestScore = score;
                            }
                        }

                        searchPos = matchIndex + 1;
                    }
                }

                if (offset + toRead >= regionSize) break;
                offset += Math.Max(1, toRead - overlap);
            }
        }

        return best;
    }

    private static LocateResult? TryEvaluateCandidate(IMemorySource source, nint dgroupBase, out int score)
    {
        score = int.MinValue;
        byte[]? dgroupPrefix = source.ReadBytes(dgroupBase, DgroupValidationReadLength);
        if (dgroupPrefix is null || !XWingFormat.ValidateDgroup(dgroupPrefix, out int validators))
            return null;

        score = validators * 100;

        // Check relocated segment pointers at 0x686E and 0x6A2C (in BWING.EXE: 0x3D60 - 0x3CAB = 0x00B5)
        ushort segPilot = XWingFormat.ReadU16(dgroupPrefix, XWingFormat.DgroupOffPilotBufSegment);
        ushort segReg = XWingFormat.ReadU16(dgroupPrefix, XWingFormat.DgroupOffRegPilotBufSegment);
        if ((ushort)(segPilot - segReg) == 0x00B5)
            score += 50;
        if (segPilot != 0x3D60 && segPilot != 0)
            score += 40; // Relocated by DOS loader (distinguishes live image from raw disk file buffer)

        string pilotName = XWingFormat.ReadNullTerminatedAscii(
            dgroupPrefix, XWingFormat.DgroupOffActivePilotName, XWingFormat.ActivePilotNameMaxLength);
        if (!string.IsNullOrWhiteSpace(pilotName))
            score += 80;

        nint pilotBufAddr = dgroupBase - XWingFormat.DgroupNegDeltaPilotBuffer;
        nint regPilotBufAddr = dgroupBase - XWingFormat.DgroupNegDeltaRegPilotBuffer;

        bool hasLoadedPilot = false;
        byte[]? pilotBytes = source.ReadBytes(pilotBufAddr, XWingFormat.PilotFileSize);
        if (pilotBytes is not null && XWingFormat.LooksLikePilotRecord(pilotBytes))
        {
            hasLoadedPilot = true;
            score += 60;
        }

        return new LocateResult(
            dgroupBase,
            pilotBufAddr,
            regPilotBufAddr,
            validators,
            hasLoadedPilot,
            pilotName);
    }

    /// <summary>
    /// Fast guard executed before every memory write to verify <paramref name="dgroupBase"/> still holds <c>BWING.EXE</c>'s <c>DGROUP</c>.
    /// </summary>
    public static bool StillValid(IMemorySource source, nint dgroupBase)
    {
        if (!source.IsOpen || dgroupBase == 0) return false;

        byte[]? anchor = source.ReadBytes(
            dgroupBase + XWingFormat.DgroupOffPrimaryAnchor,
            XWingFormat.PrimaryAnchorBytes.Length);
        if (anchor is null || !anchor.AsSpan().SequenceEqual(XWingFormat.PrimaryAnchorBytes))
            return false;

        byte[]? tourLen = source.ReadBytes(
            dgroupBase + XWingFormat.DgroupOffTourLengthTable,
            XWingFormat.TourLengthTableBytes.Length);
        return tourLen is not null && tourLen.AsSpan().SequenceEqual(XWingFormat.TourLengthTableBytes);
    }

    /// <summary>Reads the current <see cref="InFlightState"/> from <paramref name="dgroupBase"/>.</summary>
    public static InFlightState? ReadInFlightState(IMemorySource source, nint dgroupBase)
    {
        if (!StillValid(source, dgroupBase)) return null;

        byte[]? cheatBytes = source.ReadBytes(dgroupBase + XWingFormat.DgroupOffUnlimitedWeapons, 3);
        byte[]? disqBytes = source.ReadBytes(dgroupBase + XWingFormat.DgroupOffCheatDisqualified, 2);
        byte[]? nameBytes = source.ReadBytes(dgroupBase + XWingFormat.DgroupOffActivePilotName, XWingFormat.ActivePilotNameMaxLength);
        byte[]? ptrBytes = source.ReadBytes(dgroupBase + XWingFormat.DgroupOffPlayerCraftPtr, 4);

        if (cheatBytes is null || disqBytes is null || nameBytes is null || ptrBytes is null)
            return null;

        bool unlimitedWeapons = cheatBytes[0] != 0;
        bool invulnerable = cheatBytes[1] != 0;
        bool collisionEnabled = cheatBytes[2] != 0;
        ushort cheatDisq = XWingFormat.ReadU16(disqBytes, 0);
        string activePilot = XWingFormat.ReadNullTerminatedAscii(nameBytes, 0, nameBytes.Length);

        ushort craftPtr = XWingFormat.ReadU16(ptrBytes, 0);
        short playerObjIdx = XWingFormat.ReadI16(ptrBytes, 2);

        bool inFlight = false;
        ushort hullDamage = 0;
        ushort hullMax = 0;
        short frontShields = 0;
        short rearShields = 0;
        byte primaryLaser = 0;
        byte secondaryLaser = 0;
        byte warhead0 = 0;
        byte warhead1 = 0;

        if (IsValidPlayerCraftPointer(source, dgroupBase, craftPtr, playerObjIdx))
        {
            byte[]? craft = source.ReadBytes(dgroupBase + craftPtr, XWingFormat.CraftStateReadSize);
            if (craft is not null)
            {
                ushort maxThresh = XWingFormat.ReadU16(craft, XWingFormat.CraftOffHullMaxThreshold);
                ushort dmgTaken = XWingFormat.ReadU16(craft, XWingFormat.CraftOffHullDamageTaken);
                if (maxThresh > 0 && maxThresh <= 2000 && dmgTaken <= maxThresh)
                {
                    inFlight = true;
                    hullDamage = dmgTaken;
                    hullMax = maxThresh;
                    frontShields = XWingFormat.ReadI16(craft, XWingFormat.CraftOffFrontShields);
                    rearShields = XWingFormat.ReadI16(craft, XWingFormat.CraftOffRearShields);
                    primaryLaser = craft[XWingFormat.CraftOffPrimaryLaserCharge];
                    secondaryLaser = craft[XWingFormat.CraftOffSecondaryLaserCharge];
                    warhead0 = craft[XWingFormat.CraftOffWarheadCount0];
                    warhead1 = craft[XWingFormat.CraftOffWarheadCount1];
                }
            }
        }

        return new InFlightState(
            activePilot,
            unlimitedWeapons,
            invulnerable,
            collisionEnabled,
            cheatDisq,
            inFlight,
            craftPtr,
            playerObjIdx,
            hullDamage,
            hullMax,
            frontShields,
            rearShields,
            primaryLaser,
            secondaryLaser,
            warhead0,
            warhead1);
    }

    /// <summary>
    /// Verifies that <paramref name="craftPtr"/> at <c>[DGROUP:0xBFAE]</c> is a valid in-flight player craft pointer
    /// and matches <c>[DGROUP:0x98D6 + playerObjIdx * 0x54]</c>.
    /// </summary>
    public static bool IsValidPlayerCraftPointer(IMemorySource source, nint dgroupBase, ushort craftPtr, short playerObjIdx)
    {
        if (craftPtr < 0x7000 || craftPtr > 0xEA00) return false;
        if (playerObjIdx < 0 || playerObjIdx >= 48) return false;

        int tableEntryPtrOff = XWingFormat.DgroupOffObjectTable + playerObjIdx * XWingFormat.ObjectTableStride + XWingFormat.ObjectEntryOffCraftStatePtr;
        byte[]? entryPtrBytes = source.ReadBytes(dgroupBase + tableEntryPtrOff, 2);
        if (entryPtrBytes is null) return false;

        ushort tableCraftPtr = XWingFormat.ReadU16(entryPtrBytes, 0);
        return tableCraftPtr == craftPtr;
    }

    public static bool WriteUnlimitedWeapons(IMemorySource source, nint dgroupBase, bool enabled)
    {
        if (!StillValid(source, dgroupBase)) return false;
        Span<byte> b = stackalloc byte[1] { enabled ? (byte)1 : (byte)0 };
        return source.WriteBytes(dgroupBase + XWingFormat.DgroupOffUnlimitedWeapons, b);
    }

    public static bool WriteInvulnerability(IMemorySource source, nint dgroupBase, bool enabled)
    {
        if (!StillValid(source, dgroupBase)) return false;
        Span<byte> b = stackalloc byte[1] { enabled ? (byte)1 : (byte)0 };
        return source.WriteBytes(dgroupBase + XWingFormat.DgroupOffInvulnerability, b);
    }

    public static bool WriteStarfighterCollision(IMemorySource source, nint dgroupBase, bool collisionEnabled)
    {
        if (!StillValid(source, dgroupBase)) return false;
        Span<byte> b = stackalloc byte[1] { collisionEnabled ? (byte)1 : (byte)0 };
        return source.WriteBytes(dgroupBase + XWingFormat.DgroupOffStarfighterCollision, b);
    }

    /// <summary>Clears the <c>DGROUP:0x0C94</c> cheat-disqualification word to <c>0</c> so Tour of Duty progress and promotions still save.</summary>
    public static bool ClearCheatDisqualifiedFlag(IMemorySource source, nint dgroupBase)
    {
        if (!StillValid(source, dgroupBase)) return false;
        Span<byte> zero = stackalloc byte[2] { 0, 0 };
        return source.WriteBytes(dgroupBase + XWingFormat.DgroupOffCheatDisqualified, zero);
    }

    /// <summary>Repairs in-flight hull damage (<c>+0x0094 = 0</c>) and restores subsystem/shield-generator bitmasks (<c>+0x009A..0x009B = 0xFF</c>).</summary>
    public static bool RepairInFlightHullAndSubsystems(IMemorySource source, nint dgroupBase)
    {
        if (!TryGetValidatedCraftAddress(source, dgroupBase, out nint craftAddr)) return false;
        Span<byte> zeroDamage = stackalloc byte[2] { 0, 0 };
        Span<byte> fullSystems = stackalloc byte[2] { 0xFF, 0xFF };
        bool ok1 = source.WriteBytes(craftAddr + XWingFormat.CraftOffHullDamageTaken, zeroDamage);
        bool ok2 = source.WriteBytes(craftAddr + XWingFormat.CraftOffSubsystemsMaskA, fullSystems);
        return ok1 && ok2;
    }

    /// <summary>Sets front (<c>+0x00B6</c>) and rear (<c>+0x00B8</c>) shields on the active player craft.</summary>
    public static bool WriteInFlightShields(IMemorySource source, nint dgroupBase, short frontShields, short rearShields)
    {
        if (!TryGetValidatedCraftAddress(source, dgroupBase, out nint craftAddr)) return false;
        Span<byte> buf = stackalloc byte[4];
        XWingFormat.WriteI16(buf, 0, Math.Clamp(frontShields, (short)0, XWingFormat.MaxShieldCharge));
        XWingFormat.WriteI16(buf, 2, Math.Clamp(rearShields, (short)0, XWingFormat.MaxShieldCharge));
        return source.WriteBytes(craftAddr + XWingFormat.CraftOffFrontShields, buf);
    }

    /// <summary>Sets primary (<c>+0x0112</c>) and secondary (<c>+0x0116</c>) laser bank energy on the active player craft.</summary>
    public static bool WriteInFlightLaserCharge(IMemorySource source, nint dgroupBase, byte primaryCharge, byte secondaryCharge)
    {
        if (!TryGetValidatedCraftAddress(source, dgroupBase, out nint craftAddr)) return false;
        Span<byte> p = stackalloc byte[1] { Math.Min(primaryCharge, XWingFormat.MaxLaserBankCharge) };
        Span<byte> s = stackalloc byte[1] { Math.Min(secondaryCharge, XWingFormat.MaxLaserBankCharge) };
        bool ok1 = source.WriteBytes(craftAddr + XWingFormat.CraftOffPrimaryLaserCharge, p);
        bool ok2 = source.WriteBytes(craftAddr + XWingFormat.CraftOffSecondaryLaserCharge, s);
        return ok1 && ok2;
    }

    /// <summary>Sets primary (<c>+0x0113</c>) and secondary (<c>+0x0117</c>) warhead launcher counts on the active player craft.</summary>
    public static bool WriteInFlightWarheads(IMemorySource source, nint dgroupBase, byte primaryWarheads, byte secondaryWarheads)
    {
        if (!TryGetValidatedCraftAddress(source, dgroupBase, out nint craftAddr)) return false;
        Span<byte> w0 = stackalloc byte[1] { Math.Min(primaryWarheads, XWingFormat.MaxWarheadCount) };
        Span<byte> w1 = stackalloc byte[1] { Math.Min(secondaryWarheads, XWingFormat.MaxWarheadCount) };
        bool ok1 = source.WriteBytes(craftAddr + XWingFormat.CraftOffWarheadCount0, w0);
        bool ok2 = source.WriteBytes(craftAddr + XWingFormat.CraftOffWarheadCount1, w1);
        return ok1 && ok2;
    }

    /// <summary>Writes only the modified byte ranges of <paramref name="record"/> to the live pilot buffer at <c>DGROUP - 0x1BBE</c>.</summary>
    public static bool WriteLivePilotDirtyRanges(IMemorySource source, LocateResult located, PilotRecord record)
    {
        if (!StillValid(source, located.DgroupBase)) return false;

        byte[]? current = source.ReadBytes(located.PilotBufferAddress, XWingFormat.PilotFileSize);
        if (current is null || !XWingFormat.LooksLikePilotRecord(current))
            return false;

        byte[]? regCurrent = source.ReadBytes(located.RegistrationPilotBufferAddress, XWingFormat.PilotFileSize);
        bool mirrorReg = regCurrent is not null && XWingFormat.LooksLikePilotRecord(regCurrent);

        var ranges = record.TakeDirtyRanges();
        foreach (PilotDirtyRange range in ranges)
        {
            byte[] slice = record.SliceRange(range);
            if (!source.WriteBytes(located.PilotBufferAddress + range.Offset, slice))
                return false;
            if (mirrorReg)
                source.WriteBytes(located.RegistrationPilotBufferAddress + range.Offset, slice);
        }

        return true;
    }

    private static bool TryGetValidatedCraftAddress(IMemorySource source, nint dgroupBase, out nint craftAddr)
    {
        craftAddr = 0;
        if (!StillValid(source, dgroupBase)) return false;

        byte[]? ptrBytes = source.ReadBytes(dgroupBase + XWingFormat.DgroupOffPlayerCraftPtr, 4);
        if (ptrBytes is null) return false;

        ushort craftPtr = XWingFormat.ReadU16(ptrBytes, 0);
        short playerObjIdx = XWingFormat.ReadI16(ptrBytes, 2);
        if (!IsValidPlayerCraftPointer(source, dgroupBase, craftPtr, playerObjIdx))
            return false;

        craftAddr = dgroupBase + craftPtr;
        return true;
    }
}
