using System.Collections.ObjectModel;
using GameTrainers.Common.Mvvm;
using XWingTrainer.Game;

namespace XWingTrainer.ViewModels;

public sealed class OptionChoice<T>(T value, string label)
{
    public T Value { get; } = value;
    public string Label { get; } = label;
    public override string ToString() => Label;
}

public sealed class ProvingGroundCraftViewModel : ObservableObject
{
    private readonly PilotRecord _record;
    private readonly Action _onEdited;

    public ProvingGroundCraftViewModel(PilotRecord record, int craftIndex, string craftName, Action onEdited)
    {
        _record = record;
        CraftIndex = craftIndex;
        CraftName = craftName;
        _onEdited = onEdited;
    }

    public int CraftIndex { get; }
    public string CraftName { get; }

    public byte LevelCompleted
    {
        get => _record.GetProvingGroundLevel(CraftIndex);
        set
        {
            byte clamped = Math.Min(value, XWingFormat.MaxProvingGroundLevel);
            if (_record.GetProvingGroundLevel(CraftIndex) == clamped) return;
            _record.SetProvingGroundLevel(CraftIndex, clamped);
            OnPropertyChanged();
            _onEdited();
        }
    }

    public uint HighScore
    {
        get => _record.GetProvingGroundScore(CraftIndex);
        set
        {
            uint clamped = Math.Min(value, XWingFormat.MaxTourScore);
            if (_record.GetProvingGroundScore(CraftIndex) == clamped) return;
            _record.SetProvingGroundScore(CraftIndex, clamped);
            OnPropertyChanged();
            _onEdited();
        }
    }

    public void NotifyRefreshed()
    {
        OnPropertyChanged(nameof(LevelCompleted));
        OnPropertyChanged(nameof(HighScore));
    }
}

public sealed class TourProgressItemViewModel : ObservableObject
{
    private readonly PilotRecord _record;
    private readonly Action _onEdited;

    public TourProgressItemViewModel(PilotRecord record, TourCampaignInfo info, Action onEdited)
    {
        _record = record;
        Info = info;
        _onEdited = onEdited;
    }

    public TourCampaignInfo Info { get; }
    public int TourIndex => Info.TourIndex;
    public string Title => Info.Title;
    public int MaxOperations => Info.OperationCount;
    public string AwardMedal => Info.AwardMedal;

    public byte Status
    {
        get => _record.GetTourStatus(TourIndex);
        set
        {
            byte clamped = Math.Min(value, XWingFormat.TourStatusComplete);
            if (_record.GetTourStatus(TourIndex) == clamped) return;
            _record.SetTourStatus(TourIndex, clamped);
            OnPropertyChanged();
            _onEdited();
        }
    }

    public byte OperationsCompleted
    {
        get => _record.GetTourOperationsCompleted(TourIndex);
        set
        {
            byte clamped = Math.Min(value, (byte)MaxOperations);
            if (_record.GetTourOperationsCompleted(TourIndex) == clamped) return;
            _record.SetTourOperationsCompleted(TourIndex, clamped);
            OnPropertyChanged();
            _onEdited();
        }
    }

    public bool HasRibbon
    {
        get => _record.GetTourRibbon(TourIndex);
        set
        {
            if (_record.GetTourRibbon(TourIndex) == value) return;
            _record.SetTourRibbon(TourIndex, value);
            OnPropertyChanged();
            _onEdited();
        }
    }

    public void NotifyRefreshed()
    {
        OnPropertyChanged(nameof(Status));
        OnPropertyChanged(nameof(OperationsCompleted));
        OnPropertyChanged(nameof(HasRibbon));
    }
}

public sealed class HistoricalMissionSlotViewModel : ObservableObject
{
    private readonly PilotRecord _record;
    private readonly Action _onEdited;

    public HistoricalMissionSlotViewModel(PilotRecord record, HistoricalMissionInfo info, Action onEdited)
    {
        _record = record;
        Info = info;
        _onEdited = onEdited;
    }

    public HistoricalMissionInfo Info { get; }
    public string CraftName => Info.CraftName;
    public string Title => Info.Title;
    public string Summary => Info.Summary;

    public bool IsCompleted
    {
        get => _record.IsHistoricalMissionComplete(Info.CraftIndex, Info.MissionIndex);
        set
        {
            if (_record.IsHistoricalMissionComplete(Info.CraftIndex, Info.MissionIndex) == value) return;
            _record.SetHistoricalMissionComplete(Info.CraftIndex, Info.MissionIndex, value);
            OnPropertyChanged();
            _onEdited();
        }
    }

    public uint HighScore
    {
        get => _record.GetHistoricalMissionScore(Info.CraftIndex, Info.MissionIndex);
        set
        {
            uint clamped = Math.Min(value, XWingFormat.MaxTourScore);
            if (_record.GetHistoricalMissionScore(Info.CraftIndex, Info.MissionIndex) == clamped) return;
            _record.SetHistoricalMissionScore(Info.CraftIndex, Info.MissionIndex, clamped);
            OnPropertyChanged();
            _onEdited();
        }
    }

    public void NotifyRefreshed()
    {
        OnPropertyChanged(nameof(IsCompleted));
        OnPropertyChanged(nameof(HighScore));
    }
}

/// <summary>
/// View-model for editing a 1,706-byte <see cref="PilotRecord"/> (used both for the live in-memory
/// pilot buffer at <c>DGROUP - 0x1BBE</c> and for offline <c>.PLT</c> files on disk).
/// </summary>
public sealed class PilotEditorViewModel : ObservableObject
{
    private PilotRecord? _record;
    private string _pilotHeader = "No pilot loaded";
    private string _statusMessage = "Select a .PLT file or locate the running game.";
    private readonly Func<PilotRecord, bool>? _commitCallback;

    public PilotEditorViewModel(Func<PilotRecord, bool>? commitCallback = null)
    {
        _commitCallback = commitCallback;

        RevivePilotCommand = new RelayCommand(ExecuteRevivePilot, () => HasRecord);
        PromoteToGeneralCommand = new RelayCommand(ExecutePromoteToGeneral, () => HasRecord);
        AwardAllMedalsCommand = new RelayCommand(ExecuteAwardAllMedals, () => HasRecord);
        CompleteAllProvingGroundsCommand = new RelayCommand(ExecuteCompleteAllProvingGrounds, () => HasRecord);
        CompleteAllHistoricalCommand = new RelayCommand(ExecuteCompleteAllHistorical, () => HasRecord);
        CompleteAllToursCommand = new RelayCommand(ExecuteCompleteAllTours, () => HasRecord);
        MaxEverythingCommand = new RelayCommand(ExecuteMaxEverything, () => HasRecord);
        CommitChangesCommand = new RelayCommand(ExecuteCommitChanges, () => HasRecord);
    }

    public static IReadOnlyList<OptionChoice<byte>> StatusChoices { get; } = new OptionChoice<byte>[]
    {
        new(XWingFormat.StatusAlive,    "0 — Alive (Active Duty)"),
        new(XWingFormat.StatusCaptured, "1 — Captured (POW)"),
        new(XWingFormat.StatusKilled,   "2 — Killed in Action (KIA)"),
    };

    public static IReadOnlyList<OptionChoice<byte>> RankChoices { get; } =
        RankMedalBook.Ranks.Select(r => new OptionChoice<byte>(r.Id, $"{r.Id} — {r.Name} ({r.RequiredTourScore:N0} pts)")).ToArray();

    public static IReadOnlyList<OptionChoice<byte>> KalidorChoices { get; } =
        RankMedalBook.KalidorTiers.Select(k => new OptionChoice<byte>(k.Level, $"{k.Level} — {k.Name}")).ToArray();

    public static IReadOnlyList<OptionChoice<byte>> TourStatusChoices { get; } = new OptionChoice<byte>[]
    {
        new(XWingFormat.TourStatusInactive,   "0 — Inactive"),
        new(XWingFormat.TourStatusActive,     "1 — Active"),
        new(XWingFormat.TourStatusIncomplete, "2 — Incomplete"),
        new(XWingFormat.TourStatusComplete,   "3 — Complete"),
    };

    public ObservableCollection<ProvingGroundCraftViewModel> ProvingGrounds { get; } = new();
    public ObservableCollection<TourProgressItemViewModel> Tours { get; } = new();
    public ObservableCollection<HistoricalMissionSlotViewModel> HistoricalMissions { get; } = new();

    public RelayCommand RevivePilotCommand { get; }
    public RelayCommand PromoteToGeneralCommand { get; }
    public RelayCommand AwardAllMedalsCommand { get; }
    public RelayCommand CompleteAllProvingGroundsCommand { get; }
    public RelayCommand CompleteAllHistoricalCommand { get; }
    public RelayCommand CompleteAllToursCommand { get; }
    public RelayCommand MaxEverythingCommand { get; }
    public RelayCommand CommitChangesCommand { get; }

    public PilotRecord? Record => _record;
    public bool HasRecord => _record is not null;

    public string PilotHeader
    {
        get => _pilotHeader;
        set => SetField(ref _pilotHeader, value);
    }

    public string StatusMessage
    {
        get => _statusMessage;
        set => SetField(ref _statusMessage, value);
    }

    public void BindRecord(PilotRecord? record, string header, string? status = null)
    {
        _record = record;
        PilotHeader = header;
        if (status is not null)
            StatusMessage = status;

        RebuildCollections();
        NotifyAllScalarProperties();
        RaiseCommandsCanExecuteChanged();
    }

    public void RefreshInPlace(ReadOnlySpan<byte> freshBytes, string header)
    {
        if (_record is null)
        {
            BindRecord(new PilotRecord(freshBytes.ToArray()), header);
            return;
        }

        if (_record.HasDirtyRanges)
            return; // Do not clobber uncommitted user edits

        _record.RefreshFrom(freshBytes);
        PilotHeader = header;
        NotifyAllScalarProperties();
        foreach (var pg in ProvingGrounds) pg.NotifyRefreshed();
        foreach (var t in Tours) t.NotifyRefreshed();
        foreach (var h in HistoricalMissions) h.NotifyRefreshed();
    }

    // ---- Scalar Properties ---------------------------------------------------

    public byte Status
    {
        get => _record?.Status ?? 0;
        set
        {
            if (_record is null || _record.Status == value) return;
            _record.Status = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(StatusSummary));
        }
    }

    public string StatusSummary => _record?.StatusName ?? "—";

    public byte Rank
    {
        get => _record?.Rank ?? 0;
        set
        {
            if (_record is null || _record.Rank == value) return;
            _record.Rank = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(RankSummary));
        }
    }

    public string RankSummary => _record?.RankName ?? "—";

    public uint TourScore
    {
        get => _record?.TourScore ?? 0;
        set
        {
            if (_record is null || _record.TourScore == value) return;
            _record.TourScore = value;
            OnPropertyChanged();
        }
    }

    public ushort RookieNumber
    {
        get => _record?.RookieNumber ?? 0;
        set
        {
            if (_record is null || _record.RookieNumber == value) return;
            _record.RookieNumber = value;
            OnPropertyChanged();
        }
    }

    public byte KalidorCrescent
    {
        get => _record?.KalidorCrescent ?? 0;
        set
        {
            if (_record is null || _record.KalidorCrescent == value) return;
            _record.KalidorCrescent = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(KalidorSummary));
        }
    }

    public string KalidorSummary => _record?.KalidorCrescentName ?? "—";

    public byte ActiveTourIndex
    {
        get => _record?.ActiveTourIndex ?? 0;
        set
        {
            if (_record is null || _record.ActiveTourIndex == value) return;
            _record.ActiveTourIndex = value;
            OnPropertyChanged();
        }
    }

    public byte ActiveTourOperation
    {
        get => _record?.ActiveTourOperation ?? 0;
        set
        {
            if (_record is null || _record.ActiveTourOperation == value) return;
            _record.ActiveTourOperation = value;
            OnPropertyChanged();
        }
    }

    public ushort TotalKills
    {
        get => _record?.TotalKills ?? 0;
        set
        {
            if (_record is null || _record.TotalKills == value) return;
            _record.TotalKills = value;
            OnPropertyChanged();
        }
    }

    public ushort TotalCaptures
    {
        get => _record?.TotalCaptures ?? 0;
        set
        {
            if (_record is null || _record.TotalCaptures == value) return;
            _record.TotalCaptures = value;
            OnPropertyChanged();
        }
    }

    public ushort BonusObjectives
    {
        get => _record?.BonusObjectives ?? 0;
        set
        {
            if (_record is null || _record.BonusObjectives == value) return;
            _record.BonusObjectives = value;
            OnPropertyChanged();
        }
    }

    public uint LasersFired
    {
        get => _record?.LasersFired ?? 0;
        set
        {
            if (_record is null || _record.LasersFired == value) return;
            _record.LasersFired = value;
            OnPropertyChanged();
        }
    }

    public uint LaserHits
    {
        get => _record?.LaserHits ?? 0;
        set
        {
            if (_record is null || _record.LaserHits == value) return;
            _record.LaserHits = value;
            OnPropertyChanged();
        }
    }

    public ushort WarheadsFired
    {
        get => _record?.WarheadsFired ?? 0;
        set
        {
            if (_record is null || _record.WarheadsFired == value) return;
            _record.WarheadsFired = value;
            OnPropertyChanged();
        }
    }

    public ushort WarheadHits
    {
        get => _record?.WarheadHits ?? 0;
        set
        {
            if (_record is null || _record.WarheadHits == value) return;
            _record.WarheadHits = value;
            OnPropertyChanged();
        }
    }

    public ushort CraftLost
    {
        get => _record?.CraftLost ?? 0;
        set
        {
            if (_record is null || _record.CraftLost == value) return;
            _record.CraftLost = value;
            OnPropertyChanged();
        }
    }

    // ---- Quick Actions -------------------------------------------------------

    private void ExecuteRevivePilot()
    {
        if (_record is null) return;
        _record.RevivePilot();
        NotifyAllAfterBulkAction("Pilot restored to Alive (Active Duty) and Craft Lost reset to 0.");
    }

    private void ExecutePromoteToGeneral()
    {
        if (_record is null) return;
        _record.PromoteToGeneral();
        NotifyAllAfterBulkAction("Promoted to General (Rank 5) with 500,000+ Tour Score.");
    }

    private void ExecuteAwardAllMedals()
    {
        if (_record is null) return;
        _record.AwardAllMedalsAndRibbons();
        NotifyAllAfterBulkAction("Awarded Kalidor Crescent (Talons of Hoth) and all 5 Tour of Duty Ribbons.");
    }

    private void ExecuteCompleteAllProvingGrounds()
    {
        if (_record is null) return;
        _record.CompleteAllProvingGrounds();
        NotifyAllAfterBulkAction("Completed all 8 Pilot Proving Ground levels across X-Wing, Y-Wing, A-Wing, and B-Wing.");
    }

    private void ExecuteCompleteAllHistorical()
    {
        if (_record is null) return;
        _record.CompleteAllHistoricalMissions();
        NotifyAllAfterBulkAction("Marked all 24 Historical Combat missions completed across all 4 starfighters.");
    }

    private void ExecuteCompleteAllTours()
    {
        if (_record is null) return;
        _record.CompleteAllToursOfDuty();
        NotifyAllAfterBulkAction("Marked all 5 Tours of Duty (12, 12, 14, 20, 20 operations) completed.");
    }

    private void ExecuteMaxEverything()
    {
        if (_record is null) return;
        _record.MaxEverything();
        NotifyAllAfterBulkAction("Applied Max Everything (Alive, General, 1,000,000 Score, Talons of Hoth, all Proving Grounds, Historical Missions & Tours).");
    }

    private void ExecuteCommitChanges()
    {
        if (_record is null || _commitCallback is null) return;
        _commitCallback(_record);
    }

    private void RebuildCollections()
    {
        ProvingGrounds.Clear();
        Tours.Clear();
        HistoricalMissions.Clear();

        if (_record is null) return;

        foreach (FlyableCraftInfo craft in CraftBook.FlyableCrafts)
            ProvingGrounds.Add(new ProvingGroundCraftViewModel(_record, craft.Index, craft.Name, OnChildEdited));

        foreach (TourCampaignInfo tour in MissionBook.Tours)
            Tours.Add(new TourProgressItemViewModel(_record, tour, OnChildEdited));

        foreach (HistoricalMissionInfo hist in MissionBook.HistoricalMissions)
            HistoricalMissions.Add(new HistoricalMissionSlotViewModel(_record, hist, OnChildEdited));
    }

    private void OnChildEdited()
    {
        // Dirty ranges are tracked inside PilotRecord
    }

    private void NotifyAllAfterBulkAction(string message)
    {
        NotifyAllScalarProperties();
        foreach (var pg in ProvingGrounds) pg.NotifyRefreshed();
        foreach (var t in Tours) t.NotifyRefreshed();
        foreach (var h in HistoricalMissions) h.NotifyRefreshed();
        StatusMessage = message;
    }

    private void NotifyAllScalarProperties()
    {
        OnPropertyChanged(nameof(HasRecord));
        OnPropertyChanged(nameof(Status));
        OnPropertyChanged(nameof(StatusSummary));
        OnPropertyChanged(nameof(Rank));
        OnPropertyChanged(nameof(RankSummary));
        OnPropertyChanged(nameof(TourScore));
        OnPropertyChanged(nameof(RookieNumber));
        OnPropertyChanged(nameof(KalidorCrescent));
        OnPropertyChanged(nameof(KalidorSummary));
        OnPropertyChanged(nameof(ActiveTourIndex));
        OnPropertyChanged(nameof(ActiveTourOperation));
        OnPropertyChanged(nameof(TotalKills));
        OnPropertyChanged(nameof(TotalCaptures));
        OnPropertyChanged(nameof(BonusObjectives));
        OnPropertyChanged(nameof(LasersFired));
        OnPropertyChanged(nameof(LaserHits));
        OnPropertyChanged(nameof(WarheadsFired));
        OnPropertyChanged(nameof(WarheadHits));
        OnPropertyChanged(nameof(CraftLost));
    }

    private void RaiseCommandsCanExecuteChanged()
    {
        RevivePilotCommand.RaiseCanExecuteChanged();
        PromoteToGeneralCommand.RaiseCanExecuteChanged();
        AwardAllMedalsCommand.RaiseCanExecuteChanged();
        CompleteAllProvingGroundsCommand.RaiseCanExecuteChanged();
        CompleteAllHistoricalCommand.RaiseCanExecuteChanged();
        CompleteAllToursCommand.RaiseCanExecuteChanged();
        MaxEverythingCommand.RaiseCanExecuteChanged();
        CommitChangesCommand.RaiseCanExecuteChanged();
    }
}
