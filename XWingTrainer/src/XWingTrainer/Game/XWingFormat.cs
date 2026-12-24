using System.Buffers.Binary;
using System.Text;

namespace XWingTrainer.Game;

/// <summary>
/// Reverse-engineered <c>DGROUP</c> memory layout, in-flight craft offsets, and <c>.PLT</c> pilot file
/// structure for <c>Star Wars: X-Wing (Collector's CD-ROM, 1994)</c>.
/// All offsets are <c>[Confirmed]</c> against <c>BWING.EXE</c>, <c>BFRONT.OVL</c>, <c>BFLIGHT.OVL</c>, and <c>TOPACE5.PLT</c>.
/// </summary>
public static class XWingFormat
{
    // ---- DGROUP Anchors & Validators -----------------------------------------

    /// <summary>
    /// [Confirmed] Primary <c>DGROUP</c> signature at <c>DGROUP:0x038B</c> (file <c>0x40B4B</c>):
    /// the mission objective string block in <c>BWING.EXE</c>.
    /// </summary>
    public const int DgroupOffPrimaryAnchor = 0x038B;
    public static readonly byte[] PrimaryAnchorBytes = Encoding.ASCII.GetBytes(
        "Empire Assault\0Destroy Star Destroyer\0Send Plans\0Recover Plans\0Complete Death Star\0Death Star Fire\0Destroy Death Star\0");

    /// <summary>[Confirmed] Corroborating validator #1 at <c>DGROUP:0x0008</c> (file <c>0x407C8</c>): Microsoft C 7.0 runtime banner.</summary>
    public const int DgroupOffMsRuntimeBanner = 0x0008;
    public static readonly byte[] MsRuntimeBannerBytes = Encoding.ASCII.GetBytes(
        "MS Run-Time Library - Copyright (c) 1992, Microsoft Corp");

    /// <summary>[Confirmed] Corroborating validator #2 at <c>DGROUP:0x10C6</c> (file <c>0x41886</c>): 6-byte Tour operation count table (<c>12, 12, 14, 20, 20, 0</c>).</summary>
    public const int DgroupOffTourLengthTable = 0x10C6;
    public static readonly byte[] TourLengthTableBytes = new byte[] { 12, 12, 14, 20, 20, 0 };

    /// <summary>[Confirmed] Corroborating validator #3 at <c>DGROUP:0x10F2</c> (file <c>0x418B2</c>): 5 x <c>uint32</c> LE rank promotion score thresholds (<c>20000..500000</c>).</summary>
    public const int DgroupOffRankScoreTable = 0x10F2;
    public static readonly byte[] RankScoreTableBytes = new byte[]
    {
        0x20, 0x4E, 0x00, 0x00, // 20,000
        0x50, 0xC3, 0x00, 0x00, // 50,000
        0xA0, 0x86, 0x01, 0x00, // 100,000
        0x90, 0xD0, 0x03, 0x00, // 250,000
        0x20, 0xA1, 0x07, 0x00, // 500,000
    };

    /// <summary>[Confirmed] Corroborating validator #4 at <c>DGROUP:0x1106</c> (file <c>0x418C6</c>): 6 x <c>uint16</c> LE Kalidor Crescent score thresholds (<c>10000..20000</c>).</summary>
    public const int DgroupOffKalidorScoreTable = 0x1106;
    public static readonly byte[] KalidorScoreTableBytes = new byte[]
    {
        0x10, 0x27, // 10,000
        0xE0, 0x2E, // 12,000
        0xB0, 0x36, // 14,000
        0x80, 0x3E, // 16,000
        0x50, 0x46, // 18,000
        0x20, 0x4E, // 20,000
    };

    /// <summary>[Confirmed] Corroborating literal at <c>DGROUP:0x1117</c> (file <c>0x418D7</c>): font and sound LFD table.</summary>
    public const int DgroupOffFontLfdTable = 0x1117;
    public static readonly byte[] FontLfdTableBytes = Encoding.ASCII.GetBytes(
        "TINY.FNT\0MICRO.FNT\0BLAST.LFD\0GMIDI.LFD\0");

    /// <summary>Minimum number of corroborating validators (out of 4) required to accept a <c>DGROUP</c> candidate.</summary>
    public const int MinCorroboratingValidators = 3;

    // ---- DGROUP Live Offsets -------------------------------------------------

    /// <summary>[Confirmed] <c>byte</c> at <c>DGROUP:0x0597</c>: Unlimited Weapons (<c>0</c> = Off, <c>1</c> = On; <c>BFLIGHT.OVL 0x13073</c>, <c>0x133D1</c>).</summary>
    public const int DgroupOffUnlimitedWeapons = 0x0597;

    /// <summary>[Confirmed] <c>byte</c> at <c>DGROUP:0x0598</c>: Invulnerability (<c>0</c> = Off, <c>1</c> = On; <c>BFLIGHT.OVL 0x073AF</c>, <c>0x075BD</c>, <c>0x078E2</c>).</summary>
    public const int DgroupOffInvulnerability = 0x0598;

    /// <summary>[Confirmed] <c>byte</c> at <c>DGROUP:0x0599</c>: Starfighter Collision (<c>1</c> = Normal Collision, <c>0</c> = No Collision; <c>BFLIGHT.OVL 0x073B9</c>, <c>0x075B6</c>).</summary>
    public const int DgroupOffStarfighterCollision = 0x0599;

    /// <summary>
    /// [Confirmed] <c>uint16</c> LE at <c>DGROUP:0x0C94</c>: Cheat Disqualification Flag.
    /// Cleared to <c>0</c> on mission start (<c>BFLIGHT.OVL 0x10712</c>), ORed with <c>((Collision ^ 1) | Invulnerability | UnlimitedWeapons)</c>
    /// when closing the In-Flight Options menu (<c>BFLIGHT.OVL 0x15D31</c>), and checked at mission debriefing (<c>BFLIGHT.OVL 0x03D93</c>).
    /// When non-zero, the game skips writing mission progress/promotions/medals to the <c>.PLT</c> file.
    /// </summary>
    public const int DgroupOffCheatDisqualified = 0x0C94;

    /// <summary>
    /// [Confirmed] <c>uint16</c> LE at <c>DGROUP:0x686E</c>: relocated segment of the active <c>BFRONT.OVL</c> pilot buffer
    /// (unrelocated image paragraph <c>0x3D60</c>; <c>DGROUP</c> is paragraph <c>0x3F1C</c>).
    /// </summary>
    public const int DgroupOffPilotBufSegment = 0x686E;

    /// <summary>
    /// [Confirmed] <c>uint16</c> LE at <c>DGROUP:0x6A2C</c>: relocated segment of the Registration pilot buffer
    /// (unrelocated image paragraph <c>0x3CAB</c>; <c>[0x686E] - [0x6A2C] == 0x00B5</c>).
    /// </summary>
    public const int DgroupOffRegPilotBufSegment = 0x6A2C;

    /// <summary>
    /// [Confirmed] Byte distance before <c>DGROUP:0000</c> of the 1,706-byte active pilot buffer in <c>BFRONT.OVL</c>
    /// (<c>0x3D60:0x0002</c> vs <c>0x3F1C:0x0000</c> = <c>0x1BBE</c> bytes before <c>DGROUP</c>).
    /// </summary>
    public const int DgroupNegDeltaPilotBuffer = 0x1BBE;

    /// <summary>
    /// [Confirmed] Byte distance before <c>DGROUP:0000</c> of the 1,706-byte Registration pilot buffer in <c>BFRONT.OVL</c>
    /// (<c>0x3CAB:0x0066</c> vs <c>0x3F1C:0x0000</c> = <c>0x26AA</c> bytes before <c>DGROUP</c>).
    /// </summary>
    public const int DgroupNegDeltaRegPilotBuffer = 0x26AA;

    /// <summary>[Confirmed] Null-terminated active pilot name string (up to 14 bytes) at <c>DGROUP:0x6FD6</c> (<c>BFRONT.OVL 0x38B40</c>, <c>0x38BCD</c>).</summary>
    public const int DgroupOffActivePilotName = 0x6FD6;
    public const int ActivePilotNameMaxLength = 14;

    /// <summary>[Confirmed] Space object table at <c>DGROUP:0x9888</c> (stride <c>0x54</c> = 84 bytes; craft struct pointer at <c>+0x4E</c> = <c>0x98D6</c>).</summary>
    public const int DgroupOffObjectTable = 0x9888;
    public const int ObjectTableStride = 0x54;
    public const int ObjectEntryOffCraftStatePtr = 0x4E;

    /// <summary>[Confirmed] <c>uint16</c> LE near pointer at <c>DGROUP:0xBFAE</c> to the player's active craft state struct during flight.</summary>
    public const int DgroupOffPlayerCraftPtr = 0xBFAE;

    /// <summary>[Confirmed] <c>int16</c> LE at <c>DGROUP:0xBFB0</c>: player's object index in the space object table.</summary>
    public const int DgroupOffPlayerObjectIndex = 0xBFB0;

    // ---- In-Flight Craft Struct Offsets (relative to [DGROUP:0xBFAE]) --------

    /// <summary>[Confirmed] <c>uint16</c> LE at <c>craft + 0x0094</c>: Hull damage taken (<c>0</c> = 100% hull integrity; <c>BFLIGHT.OVL 0x08F01</c>).</summary>
    public const int CraftOffHullDamageTaken = 0x0094;

    /// <summary>[Confirmed] <c>uint16</c> LE at <c>craft + 0x0096</c>: Hull subsystem-damage threshold (<c>BFLIGHT.OVL 0x090A0</c>).</summary>
    public const int CraftOffHullSubsystemThreshold = 0x0096;

    /// <summary>[Confirmed] <c>uint16</c> LE at <c>craft + 0x0098</c>: Hull destruction threshold / max hull (<c>BFLIGHT.OVL 0x0912E</c>).</summary>
    public const int CraftOffHullMaxThreshold = 0x0098;

    /// <summary>[Confirmed] <c>byte</c> at <c>craft + 0x009A</c>: Subsystem health bitmask A (<c>BFLIGHT.OVL 0x090D1</c>).</summary>
    public const int CraftOffSubsystemsMaskA = 0x009A;

    /// <summary>[Confirmed] <c>byte</c> at <c>craft + 0x009B</c>: Subsystem/shield health bitmask B (<c>BFLIGHT.OVL 0x08F61</c>).</summary>
    public const int CraftOffSubsystemsMaskB = 0x009B;

    /// <summary>[Confirmed] <c>int16</c> LE at <c>craft + 0x00B6</c>: Front shield charge (<c>BFLIGHT.OVL 0x08E18</c>).</summary>
    public const int CraftOffFrontShields = 0x00B6;

    /// <summary>[Confirmed] <c>int16</c> LE at <c>craft + 0x00B8</c>: Rear shield charge (<c>BFLIGHT.OVL 0x08E18</c>).</summary>
    public const int CraftOffRearShields = 0x00B8;

    /// <summary>[Confirmed] <c>byte</c> at <c>craft + 0x0112</c>: Primary weapon bank 0 energy (<c>0..127</c>; <c>BFLIGHT.OVL 0x13081</c>).</summary>
    public const int CraftOffPrimaryLaserCharge = 0x0112;

    /// <summary>[Confirmed] <c>byte</c> at <c>craft + 0x0113</c>: Warhead launcher 0 count (<c>BFLIGHT.OVL 0x133DE</c>).</summary>
    public const int CraftOffWarheadCount0 = 0x0113;

    /// <summary>[Confirmed] <c>byte</c> at <c>craft + 0x0116</c>: Secondary weapon bank 1 energy (<c>0..127</c>).</summary>
    public const int CraftOffSecondaryLaserCharge = 0x0116;

    /// <summary>[Confirmed] <c>byte</c> at <c>craft + 0x0117</c>: Warhead launcher 1 count.</summary>
    public const int CraftOffWarheadCount1 = 0x0117;

    /// <summary>Total byte span read from the player's craft struct (<c>0x0120</c> bytes).</summary>
    public const int CraftStateReadSize = 0x0120;

    /// <summary>Full shield charge value per arc (<c>200</c>) and max weapon energy (<c>127</c> = <c>0x7F</c>).</summary>
    public const short MaxShieldCharge = 200;
    public const byte MaxLaserBankCharge = 0x7F;
    public const byte MaxWarheadCount = 99;

    // ---- 1,706-byte (.PLT) Pilot Record Offsets ------------------------------

    /// <summary>[Confirmed] Exact byte length of a <c>.PLT</c> pilot file (<c>1,706</c> = <c>0x06AA</c> bytes; <c>BFRONT.OVL 0x38B92</c>, <c>BFLIGHT.OVL 0x038C0</c>).</summary>
    public const int PilotFileSize = 0x06AA;

    /// <summary>[Confirmed] <c>byte</c> at <c>.PLT + 0x0002</c>: Pilot Status (<c>0</c> = Alive/Active Duty, <c>1</c> = Captured, <c>2</c> = Killed; <c>BFLIGHT.OVL 0x03ACA</c>).</summary>
    public const int PltOffStatus = 0x0002;
    public const byte StatusAlive = 0;
    public const byte StatusCaptured = 1;
    public const byte StatusKilled = 2;

    /// <summary>[Confirmed] <c>byte</c> at <c>.PLT + 0x0003</c>: Current Rank (<c>0</c> = Cadet .. <c>5</c> = General; <c>BFLIGHT.OVL 0x03C07</c>).</summary>
    public const int PltOffRank = 0x0003;
    public const byte MaxRank = 5;

    /// <summary>[Confirmed] <c>uint32</c> LE at <c>.PLT + 0x0004</c>: Total Tour of Duty Score (<c>BFLIGHT.OVL 0x03BA0</c>).</summary>
    public const int PltOffTourScore = 0x0004;
    public const uint MaxTourScore = 99_999_999u;

    /// <summary>[Confirmed] <c>uint16</c> LE at <c>.PLT + 0x0008</c>: Rookie Number / Rating (<c>BFLIGHT.OVL 0x03BD2</c>, <c>0x03D15</c>).</summary>
    public const int PltOffRookieNumber = 0x0008;

    /// <summary>[Confirmed] 5 bytes at <c>.PLT + 0x000A..0x000E</c>: Tour of Duty 1..5 Completion Ribbons (<c>0</c> or <c>1</c>; <c>BFLIGHT.OVL 0x03F7E</c>).</summary>
    public const int PltOffTourRibbons = 0x000A;
    public const int TourCount = 5;

    /// <summary>[Confirmed] <c>byte</c> at <c>.PLT + 0x0011</c>: Kalidor Crescent Medal Level (<c>0..6</c>; <c>BFLIGHT.OVL 0x03C38</c>).</summary>
    public const int PltOffKalidorCrescent = 0x0011;
    public const byte MaxKalidorLevel = 6;

    /// <summary>
    /// [Confirmed] 4 x <c>uint32</c> LE at <c>.PLT + 0x0026..0x0035</c> (<c>+0x0022 + craft * 4</c> for <c>craft = 1..4</c>):
    /// Pilot Proving Ground high score per craft (X-Wing, Y-Wing, A-Wing, B-Wing; <c>BFLIGHT.OVL 0x0390F</c>).
    /// </summary>
    public const int PltOffProvingGroundScores = 0x0026;
    public const int CraftCount = 4;

    /// <summary>
    /// [Confirmed] 4 bytes at <c>.PLT + 0x0086..0x0089</c> (<c>+0x0085 + craft</c> for <c>craft = 1..4</c>):
    /// Highest Pilot Proving Ground level completed (<c>0..8</c>) per craft (<c>BFLIGHT.OVL 0x03940</c>).
    /// </summary>
    public const int PltOffProvingGroundLevels = 0x0086;
    public const byte MaxProvingGroundLevel = 8;

    /// <summary>
    /// [Confirmed] <c>uint32</c> LE array at <c>.PLT + 0x00A0..0x021F</c>: Historical Combat high scores
    /// (stride <c>16 * 4 = 0x40</c> bytes per craft, 6 missions per craft; <c>BFLIGHT.OVL 0x03C82</c>).
    /// </summary>
    public const int PltOffHistoricalScores = 0x00A0;
    public const int HistoricalMissionStrideSlots = 16;
    public const int HistoricalMissionsPerCraft = 6;

    /// <summary>
    /// [Confirmed] <c>byte</c> array at <c>.PLT + 0x0220..0x027F</c>: Historical Combat completion flags
    /// (stride <c>16 = 0x10</c> bytes per craft, 6 missions per craft, <c>0</c> or <c>1</c>; <c>BFLIGHT.OVL 0x03CB6</c>).
    /// </summary>
    public const int PltOffHistoricalCompleted = 0x0220;

    /// <summary>[Confirmed] Active Tour of Duty state header at <c>.PLT + 0x0280..0x0288</c> (<c>BFLIGHT.OVL 0x03E10..0x03FC5</c>).</summary>
    public const int PltOffActiveTourIndex = 0x0280;
    public const int PltOffActiveTourMissionsFlown = 0x0281;
    public const int PltOffActiveTourOperation = 0x0282;
    public const int PltOffActiveTourOpsCompleted = 0x0283;

    /// <summary>[Confirmed] 5 bytes (in 8-byte slot) at <c>.PLT + 0x02E0</c>: Tour 1..5 status (<c>0</c> = Inactive, <c>1</c> = Active, <c>2</c> = Incomplete, <c>3</c> = Complete).</summary>
    public const int PltOffTourStatus = 0x02E0;
    public const byte TourStatusInactive = 0;
    public const byte TourStatusActive = 1;
    public const byte TourStatusIncomplete = 2;
    public const byte TourStatusComplete = 3;

    /// <summary>[Confirmed] 5 bytes (in 8-byte slot) at <c>.PLT + 0x02E8</c>: Last completed operation index per Tour.</summary>
    public const int PltOffTourLastOp = 0x02E8;

    /// <summary>[Confirmed] 5 bytes (in 8-byte slot) at <c>.PLT + 0x02F0</c>: Operations completed count per Tour (<c>0..TourLengths[t]</c>).</summary>
    public const int PltOffTourOpsCompleted = 0x02F0;

    /// <summary>
    /// [Confirmed] <c>uint32</c> LE array at <c>.PLT + 0x02F8..0x0617</c>: Tour of Duty operation high scores
    /// (<c>25 * 4 = 100</c> bytes per tour; <c>BFLIGHT.OVL 0x03E33</c>).
    /// </summary>
    public const int PltOffTourOpScores = 0x02F8;
    public const int MaxTourOperationsStride = 25;

    /// <summary>[Confirmed] Combat statistics block at <c>.PLT + 0x0630..0x06A9</c> (<c>BFLIGHT.OVL 0x03AD1..0x03B96</c>).</summary>
    public const int PltOffTotalKills = 0x0630;
    public const int PltOffTotalCaptures = 0x0632;
    public const int PltOffBonusObjectives = 0x0634;
    public const int PltOffKillsByType = 0x0636;
    public const int PltOffCapturesByType = 0x0666;
    public const int KillTargetTypeCount = 24;
    public const int PltOffLasersFired = 0x0696;
    public const int PltOffLaserHits = 0x069A;
    public const int PltOffLaserCraftHits = 0x069E;
    public const int PltOffWarheadsFired = 0x06A2;
    public const int PltOffWarheadHits = 0x06A4;
    public const int PltOffWarheadCraftHits = 0x06A6;
    public const int PltOffCraftLost = 0x06A8;

    // ---- Validation & Binary Helpers -----------------------------------------

    /// <summary>
    /// Validates whether a candidate <c>DGROUP</c> window matches <c>BWING.EXE</c>'s primary anchor at <c>0x14B1</c>,
    /// at least <see cref="MinCorroboratingValidators"/> of the 4 corroborating tables, and has valid cheat bytes (<c>0..1</c>).
    /// </summary>
    public static bool ValidateDgroup(ReadOnlySpan<byte> dgroupPrefix, out int validatorCount)
    {
        validatorCount = 0;
        if (dgroupPrefix.Length < DgroupOffFontLfdTable + FontLfdTableBytes.Length)
            return false;

        if (!dgroupPrefix.Slice(DgroupOffPrimaryAnchor, PrimaryAnchorBytes.Length).SequenceEqual(PrimaryAnchorBytes))
            return false;

        if (dgroupPrefix.Slice(DgroupOffMsRuntimeBanner, MsRuntimeBannerBytes.Length).SequenceEqual(MsRuntimeBannerBytes))
            validatorCount++;

        if (dgroupPrefix.Slice(DgroupOffTourLengthTable, TourLengthTableBytes.Length).SequenceEqual(TourLengthTableBytes))
            validatorCount++;

        if (dgroupPrefix.Slice(DgroupOffRankScoreTable, RankScoreTableBytes.Length).SequenceEqual(RankScoreTableBytes))
            validatorCount++;

        if (dgroupPrefix.Slice(DgroupOffKalidorScoreTable, KalidorScoreTableBytes.Length).SequenceEqual(KalidorScoreTableBytes))
            validatorCount++;

        if (validatorCount < MinCorroboratingValidators)
            return false;

        // Cheat flags at 0x0597..0x0599 must be boolean (0 or 1)
        if (dgroupPrefix[DgroupOffUnlimitedWeapons] > 1 ||
            dgroupPrefix[DgroupOffInvulnerability] > 1 ||
            dgroupPrefix[DgroupOffStarfighterCollision] > 1)
        {
            return false;
        }

        return true;
    }

    /// <summary>
    /// Validates whether a candidate <c>.PLT</c> buffer of 1,706 bytes has structurally plausible fields.
    /// </summary>
    public static bool LooksLikePilotRecord(ReadOnlySpan<byte> data)
    {
        if (data.Length < PilotFileSize) return false;

        if (data[PltOffStatus] > StatusKilled) return false;
        if (data[PltOffRank] > MaxRank) return false;
        if (data[PltOffKalidorCrescent] > MaxKalidorLevel) return false;

        for (int i = 0; i < CraftCount; i++)
        {
            if (data[PltOffProvingGroundLevels + i] > MaxProvingGroundLevel)
                return false;
        }

        for (int t = 0; t < TourCount; t++)
        {
            if (data[PltOffTourRibbons + t] > 1) return false;
            if (data[PltOffTourStatus + t] > TourStatusComplete) return false;
            if (data[PltOffTourOpsCompleted + t] > GameFacts.TourLengths[t]) return false;
        }

        return true;
    }

    public static short ReadI16(ReadOnlySpan<byte> buf, int offset) =>
        BinaryPrimitives.ReadInt16LittleEndian(buf.Slice(offset, 2));

    public static ushort ReadU16(ReadOnlySpan<byte> buf, int offset) =>
        BinaryPrimitives.ReadUInt16LittleEndian(buf.Slice(offset, 2));

    public static uint ReadU32(ReadOnlySpan<byte> buf, int offset) =>
        BinaryPrimitives.ReadUInt32LittleEndian(buf.Slice(offset, 4));

    public static void WriteI16(Span<byte> buf, int offset, short value) =>
        BinaryPrimitives.WriteInt16LittleEndian(buf.Slice(offset, 2), value);

    public static void WriteU16(Span<byte> buf, int offset, ushort value) =>
        BinaryPrimitives.WriteUInt16LittleEndian(buf.Slice(offset, 2), value);

    public static void WriteU32(Span<byte> buf, int offset, uint value) =>
        BinaryPrimitives.WriteUInt32LittleEndian(buf.Slice(offset, 4), value);

    /// <summary>Reads a NUL-terminated ASCII string from <paramref name="buf"/> up to <paramref name="maxLength"/> bytes.</summary>
    public static string ReadNullTerminatedAscii(ReadOnlySpan<byte> buf, int offset, int maxLength)
    {
        if (offset < 0 || offset >= buf.Length) return string.Empty;
        int len = Math.Min(maxLength, buf.Length - offset);
        var slice = buf.Slice(offset, len);
        int nul = slice.IndexOf((byte)0);
        if (nul >= 0) slice = slice.Slice(0, nul);
        for (int i = 0; i < slice.Length; i++)
        {
            if (slice[i] < 0x20 || slice[i] > 0x7E)
                return string.Empty;
        }
        return Encoding.ASCII.GetString(slice).Trim();
    }
}
