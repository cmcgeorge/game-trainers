namespace XWingTrainer.Game;

/// <summary>A contiguous byte range inside the 1,706-byte <c>.PLT</c> buffer modified by user edits.</summary>
public readonly record struct PilotDirtyRange(int Offset, int Length);

/// <summary>
/// Typed, byte-preserving view over a 1,706-byte (<c>0x06AA</c>) <c>Star Wars: X-Wing</c> <c>.PLT</c> pilot record
/// (either an offline <c>.PLT</c> file or the live <c>BFRONT.OVL</c> buffer at <c>DGROUP - 0x1BBE</c>).
/// Tracks dirty byte ranges so unedited bytes are never overwritten.
/// </summary>
public sealed class PilotRecord
{
    private readonly byte[] _data;
    private readonly List<PilotDirtyRange> _dirty = new();

    public PilotRecord(byte[] data)
    {
        ArgumentNullException.ThrowIfNull(data);
        if (data.Length != XWingFormat.PilotFileSize)
            throw new ArgumentException($"A .PLT pilot record must be exactly {XWingFormat.PilotFileSize} bytes (got {data.Length}).", nameof(data));

        _data = (byte[])data.Clone();
    }

    public ReadOnlySpan<byte> RawBytes => _data;

    public byte[] ToByteArray() => (byte[])_data.Clone();

    public bool HasDirtyRanges => _dirty.Count > 0;

    /// <summary>Replaces the underlying buffer from a fresh read when no uncommitted edits exist.</summary>
    public void RefreshFrom(ReadOnlySpan<byte> source)
    {
        if (source.Length < XWingFormat.PilotFileSize) return;
        source.Slice(0, XWingFormat.PilotFileSize).CopyTo(_data);
        _dirty.Clear();
    }

    /// <summary>Returns and clears all dirty byte ranges accumulated since the last flush.</summary>
    public IReadOnlyList<PilotDirtyRange> TakeDirtyRanges()
    {
        if (_dirty.Count == 0) return Array.Empty<PilotDirtyRange>();
        var copy = _dirty.ToArray();
        _dirty.Clear();
        return copy;
    }

    public byte[] SliceRange(PilotDirtyRange range)
    {
        var buf = new byte[range.Length];
        Array.Copy(_data, range.Offset, buf, 0, range.Length);
        return buf;
    }

    // ---- Core Pilot Status, Rank, Score & Medals -----------------------------

    /// <summary>[Confirmed] Pilot Status at <c>+0x0002</c> (<c>0</c> = Alive, <c>1</c> = Captured, <c>2</c> = Killed).</summary>
    public byte Status
    {
        get => _data[XWingFormat.PltOffStatus];
        set => SetByte(XWingFormat.PltOffStatus, Math.Min(value, XWingFormat.StatusKilled));
    }

    public string StatusName => Status switch
    {
        XWingFormat.StatusAlive => "Alive (Active Duty)",
        XWingFormat.StatusCaptured => "Captured (POW)",
        XWingFormat.StatusKilled => "Killed in Action (KIA)",
        _ => $"Unknown ({Status})",
    };

    /// <summary>[Confirmed] Current Rank at <c>+0x0003</c> (<c>0</c> = Cadet .. <c>5</c> = General).</summary>
    public byte Rank
    {
        get => _data[XWingFormat.PltOffRank];
        set => SetByte(XWingFormat.PltOffRank, Math.Min(value, XWingFormat.MaxRank));
    }

    public string RankName => RankMedalBook.GetRankName(Rank);

    /// <summary>[Confirmed] Total Tour of Duty Score at <c>+0x0004</c> (<c>uint32</c> LE).</summary>
    public uint TourScore
    {
        get => XWingFormat.ReadU32(_data, XWingFormat.PltOffTourScore);
        set => SetU32(XWingFormat.PltOffTourScore, Math.Min(value, XWingFormat.MaxTourScore));
    }

    /// <summary>[Confirmed] Rookie Number / Rating at <c>+0x0008</c> (<c>uint16</c> LE).</summary>
    public ushort RookieNumber
    {
        get => XWingFormat.ReadU16(_data, XWingFormat.PltOffRookieNumber);
        set => SetU16(XWingFormat.PltOffRookieNumber, value);
    }

    /// <summary>[Confirmed] Kalidor Crescent Medal Level at <c>+0x0011</c> (<c>0..6</c>).</summary>
    public byte KalidorCrescent
    {
        get => _data[XWingFormat.PltOffKalidorCrescent];
        set => SetByte(XWingFormat.PltOffKalidorCrescent, Math.Min(value, XWingFormat.MaxKalidorLevel));
    }

    public string KalidorCrescentName => RankMedalBook.GetKalidorName(KalidorCrescent);

    /// <summary>[Confirmed] Tour of Duty completion ribbon (<c>0</c> or <c>1</c>) for Tour index <c>0..4</c> at <c>+0x000A + tourIndex</c>.</summary>
    public bool GetTourRibbon(int tourIndex)
    {
        ValidateTourIndex(tourIndex);
        return _data[XWingFormat.PltOffTourRibbons + tourIndex] != 0;
    }

    public void SetTourRibbon(int tourIndex, bool awarded)
    {
        ValidateTourIndex(tourIndex);
        SetByte(XWingFormat.PltOffTourRibbons + tourIndex, awarded ? (byte)1 : (byte)0);
    }

    // ---- Pilot Proving Ground (Maze / Obstacle Course) -----------------------

    /// <summary>[Confirmed] Highest completed Pilot Proving Ground level (<c>0..8</c>) for craft <c>0..3</c> at <c>+0x0086 + craftIndex</c>.</summary>
    public byte GetProvingGroundLevel(int craftIndex)
    {
        ValidateCraftIndex(craftIndex);
        return _data[XWingFormat.PltOffProvingGroundLevels + craftIndex];
    }

    public void SetProvingGroundLevel(int craftIndex, byte level)
    {
        ValidateCraftIndex(craftIndex);
        SetByte(XWingFormat.PltOffProvingGroundLevels + craftIndex, Math.Min(level, XWingFormat.MaxProvingGroundLevel));
    }

    /// <summary>[Confirmed] Pilot Proving Ground high score (<c>uint32</c> LE) for craft <c>0..3</c> at <c>+0x0026 + craftIndex * 4</c>.</summary>
    public uint GetProvingGroundScore(int craftIndex)
    {
        ValidateCraftIndex(craftIndex);
        return XWingFormat.ReadU32(_data, XWingFormat.PltOffProvingGroundScores + craftIndex * 4);
    }

    public void SetProvingGroundScore(int craftIndex, uint score)
    {
        ValidateCraftIndex(craftIndex);
        SetU32(XWingFormat.PltOffProvingGroundScores + craftIndex * 4, Math.Min(score, XWingFormat.MaxTourScore));
    }

    // ---- Historical Combat Missions ------------------------------------------

    /// <summary>[Confirmed] Whether Historical Combat mission <c>0..5</c> for craft <c>0..3</c> is marked complete at <c>+0x0220 + craft*16 + mission</c>.</summary>
    public bool IsHistoricalMissionComplete(int craftIndex, int missionIndex)
    {
        ValidateCraftIndex(craftIndex);
        ValidateHistoricalMissionIndex(missionIndex);
        int off = XWingFormat.PltOffHistoricalCompleted + craftIndex * XWingFormat.HistoricalMissionStrideSlots + missionIndex;
        return _data[off] != 0;
    }

    public void SetHistoricalMissionComplete(int craftIndex, int missionIndex, bool complete)
    {
        ValidateCraftIndex(craftIndex);
        ValidateHistoricalMissionIndex(missionIndex);
        int off = XWingFormat.PltOffHistoricalCompleted + craftIndex * XWingFormat.HistoricalMissionStrideSlots + missionIndex;
        SetByte(off, complete ? (byte)1 : (byte)0);
    }

    /// <summary>[Confirmed] High score (<c>uint32</c> LE) for Historical Combat mission <c>0..5</c> of craft <c>0..3</c> at <c>+0x00A0 + (craft*16 + mission)*4</c>.</summary>
    public uint GetHistoricalMissionScore(int craftIndex, int missionIndex)
    {
        ValidateCraftIndex(craftIndex);
        ValidateHistoricalMissionIndex(missionIndex);
        int off = XWingFormat.PltOffHistoricalScores + (craftIndex * XWingFormat.HistoricalMissionStrideSlots + missionIndex) * 4;
        return XWingFormat.ReadU32(_data, off);
    }

    public void SetHistoricalMissionScore(int craftIndex, int missionIndex, uint score)
    {
        ValidateCraftIndex(craftIndex);
        ValidateHistoricalMissionIndex(missionIndex);
        int off = XWingFormat.PltOffHistoricalScores + (craftIndex * XWingFormat.HistoricalMissionStrideSlots + missionIndex) * 4;
        SetU32(off, Math.Min(score, XWingFormat.MaxTourScore));
    }

    // ---- Tours of Duty (Tours 1..5) ------------------------------------------

    /// <summary>[Confirmed] Active Tour of Duty index (<c>0..4</c>) at <c>+0x0280</c>.</summary>
    public byte ActiveTourIndex
    {
        get => _data[XWingFormat.PltOffActiveTourIndex];
        set => SetByte(XWingFormat.PltOffActiveTourIndex, Math.Min(value, (byte)(XWingFormat.TourCount - 1)));
    }

    /// <summary>[Confirmed] Current operation index inside the active Tour of Duty at <c>+0x0282</c>.</summary>
    public byte ActiveTourOperation
    {
        get => _data[XWingFormat.PltOffActiveTourOperation];
        set => SetByte(XWingFormat.PltOffActiveTourOperation, Math.Min(value, (byte)24));
    }

    /// <summary>[Confirmed] Status byte (<c>0</c> = Inactive, <c>1</c> = Active, <c>2</c> = Incomplete, <c>3</c> = Complete) for Tour <c>0..4</c> at <c>+0x02E0 + tourIndex</c>.</summary>
    public byte GetTourStatus(int tourIndex)
    {
        ValidateTourIndex(tourIndex);
        return _data[XWingFormat.PltOffTourStatus + tourIndex];
    }

    public void SetTourStatus(int tourIndex, byte status)
    {
        ValidateTourIndex(tourIndex);
        SetByte(XWingFormat.PltOffTourStatus + tourIndex, Math.Min(status, XWingFormat.TourStatusComplete));
    }

    /// <summary>[Confirmed] Number of operations completed in Tour <c>0..4</c> at <c>+0x02F0 + tourIndex</c>.</summary>
    public byte GetTourOperationsCompleted(int tourIndex)
    {
        ValidateTourIndex(tourIndex);
        return _data[XWingFormat.PltOffTourOpsCompleted + tourIndex];
    }

    public void SetTourOperationsCompleted(int tourIndex, byte count)
    {
        ValidateTourIndex(tourIndex);
        byte maxOps = GameFacts.TourLengths[tourIndex];
        byte clamped = Math.Min(count, maxOps);
        SetByte(XWingFormat.PltOffTourOpsCompleted + tourIndex, clamped);
        if (clamped > 0)
            SetByte(XWingFormat.PltOffTourLastOp + tourIndex, (byte)(clamped - 1));
    }

    /// <summary>[Confirmed] High score (<c>uint32</c> LE) for operation <c>opIndex</c> of Tour <c>tourIndex</c> at <c>+0x02F8 + (tour*25 + op)*4</c>.</summary>
    public uint GetTourOperationScore(int tourIndex, int opIndex)
    {
        ValidateTourIndex(tourIndex);
        if (opIndex < 0 || opIndex >= XWingFormat.MaxTourOperationsStride)
            throw new ArgumentOutOfRangeException(nameof(opIndex));
        int off = XWingFormat.PltOffTourOpScores + (tourIndex * XWingFormat.MaxTourOperationsStride + opIndex) * 4;
        return XWingFormat.ReadU32(_data, off);
    }

    public void SetTourOperationScore(int tourIndex, int opIndex, uint score)
    {
        ValidateTourIndex(tourIndex);
        if (opIndex < 0 || opIndex >= XWingFormat.MaxTourOperationsStride)
            throw new ArgumentOutOfRangeException(nameof(opIndex));
        int off = XWingFormat.PltOffTourOpScores + (tourIndex * XWingFormat.MaxTourOperationsStride + opIndex) * 4;
        SetU32(off, Math.Min(score, XWingFormat.MaxTourScore));
    }

    // ---- Combat Statistics ---------------------------------------------------

    /// <summary>[Confirmed] Total kills (<c>uint16</c> LE) at <c>+0x0630</c>.</summary>
    public ushort TotalKills
    {
        get => XWingFormat.ReadU16(_data, XWingFormat.PltOffTotalKills);
        set => SetU16(XWingFormat.PltOffTotalKills, value);
    }

    /// <summary>[Confirmed] Total captures (<c>uint16</c> LE) at <c>+0x0632</c>.</summary>
    public ushort TotalCaptures
    {
        get => XWingFormat.ReadU16(_data, XWingFormat.PltOffTotalCaptures);
        set => SetU16(XWingFormat.PltOffTotalCaptures, value);
    }

    /// <summary>[Confirmed] Bonus/surface objectives destroyed (<c>uint16</c> LE) at <c>+0x0634</c>.</summary>
    public ushort BonusObjectives
    {
        get => XWingFormat.ReadU16(_data, XWingFormat.PltOffBonusObjectives);
        set => SetU16(XWingFormat.PltOffBonusObjectives, value);
    }

    /// <summary>[Confirmed] Total lasers fired (<c>uint32</c> LE) at <c>+0x0696</c>.</summary>
    public uint LasersFired
    {
        get => XWingFormat.ReadU32(_data, XWingFormat.PltOffLasersFired);
        set => SetU32(XWingFormat.PltOffLasersFired, value);
    }

    /// <summary>[Confirmed] Total laser hits (<c>uint32</c> LE) at <c>+0x069A</c>.</summary>
    public uint LaserHits
    {
        get => XWingFormat.ReadU32(_data, XWingFormat.PltOffLaserHits);
        set => SetU32(XWingFormat.PltOffLaserHits, value);
    }

    /// <summary>[Confirmed] Total warheads fired (<c>uint16</c> LE) at <c>+0x06A2</c>.</summary>
    public ushort WarheadsFired
    {
        get => XWingFormat.ReadU16(_data, XWingFormat.PltOffWarheadsFired);
        set => SetU16(XWingFormat.PltOffWarheadsFired, value);
    }

    /// <summary>[Confirmed] Total warhead hits (<c>uint16</c> LE) at <c>+0x06A4</c>.</summary>
    public ushort WarheadHits
    {
        get => XWingFormat.ReadU16(_data, XWingFormat.PltOffWarheadHits);
        set => SetU16(XWingFormat.PltOffWarheadHits, value);
    }

    /// <summary>[Confirmed] Total craft lost (<c>uint16</c> LE) at <c>+0x06A8</c>.</summary>
    public ushort CraftLost
    {
        get => XWingFormat.ReadU16(_data, XWingFormat.PltOffCraftLost);
        set => SetU16(XWingFormat.PltOffCraftLost, value);
    }

    public ushort GetKillsByTargetType(int typeIndex)
    {
        if (typeIndex < 0 || typeIndex >= XWingFormat.KillTargetTypeCount)
            throw new ArgumentOutOfRangeException(nameof(typeIndex));
        return XWingFormat.ReadU16(_data, XWingFormat.PltOffKillsByType + typeIndex * 2);
    }

    public void SetKillsByTargetType(int typeIndex, ushort count)
    {
        if (typeIndex < 0 || typeIndex >= XWingFormat.KillTargetTypeCount)
            throw new ArgumentOutOfRangeException(nameof(typeIndex));
        SetU16(XWingFormat.PltOffKillsByType + typeIndex * 2, count);
    }

    // ---- Quick Actions -------------------------------------------------------

    /// <summary>Restores a Captured or Killed pilot to Alive (Active Duty) and sets Craft Lost to 0.</summary>
    public void RevivePilot()
    {
        Status = XWingFormat.StatusAlive;
        CraftLost = 0;
    }

    /// <summary>Promotes pilot to General (Rank 5) and ensures Tour of Duty score is at least 500,000.</summary>
    public void PromoteToGeneral()
    {
        Rank = XWingFormat.MaxRank;
        if (TourScore < 500_000u)
            TourScore = 500_000u;
    }

    /// <summary>Awards the highest Kalidor Crescent (Talons of Hoth) and all 5 Tour of Duty completion ribbons.</summary>
    public void AwardAllMedalsAndRibbons()
    {
        KalidorCrescent = XWingFormat.MaxKalidorLevel;
        for (int t = 0; t < XWingFormat.TourCount; t++)
            SetTourRibbon(t, true);
    }

    /// <summary>Marks all 8 Pilot Proving Ground levels complete across all 4 crafts (X-Wing, Y-Wing, A-Wing, B-Wing).</summary>
    public void CompleteAllProvingGrounds()
    {
        for (int c = 0; c < XWingFormat.CraftCount; c++)
        {
            SetProvingGroundLevel(c, XWingFormat.MaxProvingGroundLevel);
            if (GetProvingGroundScore(c) < 25_000u)
                SetProvingGroundScore(c, 25_000u);
        }
    }

    /// <summary>Marks all 24 Historical Combat missions (6 per craft across X-Wing, Y-Wing, A-Wing, B-Wing) complete.</summary>
    public void CompleteAllHistoricalMissions()
    {
        for (int c = 0; c < XWingFormat.CraftCount; c++)
        {
            for (int m = 0; m < XWingFormat.HistoricalMissionsPerCraft; m++)
            {
                SetHistoricalMissionComplete(c, m, true);
                if (GetHistoricalMissionScore(c, m) < 15_000u)
                    SetHistoricalMissionScore(c, m, 15_000u);
            }
        }
    }

    /// <summary>Marks all 5 Tours of Duty (12, 12, 14, 20, 20 operations) complete and awards their ribbons.</summary>
    public void CompleteAllToursOfDuty()
    {
        for (int t = 0; t < XWingFormat.TourCount; t++)
        {
            byte len = GameFacts.TourLengths[t];
            SetTourStatus(t, XWingFormat.TourStatusComplete);
            SetTourOperationsCompleted(t, len);
            SetTourRibbon(t, true);
            for (int op = 0; op < len; op++)
            {
                if (GetTourOperationScore(t, op) < 15_000u)
                    SetTourOperationScore(t, op, 15_000u);
            }
        }
    }

    /// <summary>Revives pilot, promotes to General, awards all medals/ribbons, and completes all Proving Grounds, Historical Missions, and Tours of Duty.</summary>
    public void MaxEverything()
    {
        RevivePilot();
        PromoteToGeneral();
        if (TourScore < 1_000_000u)
            TourScore = 1_000_000u;
        AwardAllMedalsAndRibbons();
        CompleteAllProvingGrounds();
        CompleteAllHistoricalMissions();
        CompleteAllToursOfDuty();
    }

    // ---- Helpers -------------------------------------------------------------

    private void SetByte(int offset, byte value)
    {
        if (_data[offset] == value) return;
        _data[offset] = value;
        RecordDirty(offset, 1);
    }

    private void SetU16(int offset, ushort value)
    {
        if (XWingFormat.ReadU16(_data, offset) == value) return;
        XWingFormat.WriteU16(_data, offset, value);
        RecordDirty(offset, 2);
    }

    private void SetU32(int offset, uint value)
    {
        if (XWingFormat.ReadU32(_data, offset) == value) return;
        XWingFormat.WriteU32(_data, offset, value);
        RecordDirty(offset, 4);
    }

    private void RecordDirty(int offset, int length)
    {
        for (int i = 0; i < _dirty.Count; i++)
        {
            if (_dirty[i].Offset == offset && _dirty[i].Length == length)
                return;
        }
        _dirty.Add(new PilotDirtyRange(offset, length));
    }

    private static void ValidateCraftIndex(int craftIndex)
    {
        if (craftIndex < 0 || craftIndex >= XWingFormat.CraftCount)
            throw new ArgumentOutOfRangeException(nameof(craftIndex));
    }

    private static void ValidateHistoricalMissionIndex(int missionIndex)
    {
        if (missionIndex < 0 || missionIndex >= XWingFormat.HistoricalMissionsPerCraft)
            throw new ArgumentOutOfRangeException(nameof(missionIndex));
    }

    private static void ValidateTourIndex(int tourIndex)
    {
        if (tourIndex < 0 || tourIndex >= XWingFormat.TourCount)
            throw new ArgumentOutOfRangeException(nameof(tourIndex));
    }
}
