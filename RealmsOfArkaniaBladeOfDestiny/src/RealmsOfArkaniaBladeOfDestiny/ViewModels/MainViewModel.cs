using System.Buffers.Binary;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Windows.Threading;
using Microsoft.Win32;
using RealmsOfArkaniaBladeOfDestiny.Game;
using RealmsOfArkaniaBladeOfDestiny.Memory;

namespace RealmsOfArkaniaBladeOfDestiny.ViewModels;

public sealed record ProcessCandidate(int ProcessId, string ProcessName, string WindowTitle)
{
    public string DisplayLabel =>
        string.IsNullOrWhiteSpace(WindowTitle)
            ? $"{ProcessName} (PID {ProcessId})"
            : $"{ProcessName} (PID {ProcessId}) — {WindowTitle}";
}

public sealed record ChoiceOption<T>(T Id, string Name);

public sealed class MainViewModel : ObservableObject, IDisposable
{
    private static readonly string[] EmulatorProcessNames = ["dosbox", "dosbox-x"];
    private static readonly IReadOnlyList<ChoiceOption<byte>> SexOptionsList =
    [
        new(0, "Male (0)"),
        new(1, "Female (1)")
    ];
    private static readonly IReadOnlyList<ChoiceOption<byte>> DirectionOptionsList =
    [
        new(0, "0 — North"),
        new(1, "1 — East"),
        new(2, "2 — South"),
        new(3, "3 — West")
    ];

    private readonly ProcessMemorySource _ownedMemory = new();
    private IMemorySource _memory;
    private readonly GameLocator _locator = new();
    private readonly DispatcherTimer? _pollTimer;
    private readonly string[] _slotBaselineNames = new string[GameFacts.TotalHeroSlots];
    private byte _worldBaselineGroup;
    private int _stalePollTicks;

    private LocateResult _locateResult = LocateResult.NotFound("Not attached.");
    private SaveGameFile? _loadedSaveFile;
    private HeroViewModel? _selectedHero;
    private ProcessCandidate? _selectedProcess;
    private ItemInfo? _selectedReferenceItem;

    private string _statusMessage = "Ready. Attach to DOSBox running Realms of Arkania: Blade of Destiny, or open a .GAM / .CHR file.";
    private string _referenceFilter = string.Empty;
    private bool _autoRefresh = true;
    private bool _freezeLe;
    private bool _freezeAe;
    private bool _freezeMoney;
    private bool _freezeNoHungerThirst;
    private bool _isStale;

    public MainViewModel() : this(null, startTimer: true)
    {
    }

    public MainViewModel(IMemorySource? customMemorySource, bool startTimer = false)
    {
        _memory = customMemorySource ?? _ownedMemory;

        Heroes = new ObservableCollection<HeroViewModel>(
            Enumerable.Range(0, GameFacts.TotalHeroSlots)
                .Select(i => new HeroViewModel(i, new HeroRecord(), OnAnyDataEdited)));
        _selectedHero = Heroes[0];

        World = new WorldStateRecord();

        Processes = new ObservableCollection<ProcessCandidate>();
        FilteredItems = new ObservableCollection<ItemInfo>(ItemBook.All.Where(i => i.Id != 0));
        FilteredSpells = new ObservableCollection<SpellInfo>(SpellBook.All);
        FilteredSkills = new ObservableCollection<SkillInfo>(SkillBook.All);

        RefreshProcessesCommand = new RelayCommand(RefreshProcesses);
        AttachAndLocateCommand = new RelayCommand(AttachAndLocate);
        RelocateCommand = new RelayCommand(LocateLiveState, () => IsAttached);
        DetachCommand = new RelayCommand(Detach, () => IsAttached);

        ReadLiveCommand = new RelayCommand(ReadFromSource, () => CanReadOrWrite);
        WriteChangesCommand = new RelayCommand(() => WriteChanges(), () => CanReadOrWrite);

        OpenSaveFileCommand = new RelayCommand(BrowseAndOpenSaveFile);
        SaveOfflineFileCommand = new RelayCommand(SaveOfflineFile, () => HasLoadedSaveFile);

        FullHealHeroCommand = new RelayCommand(FullHealSelectedHero, () => CanActOnSelectedHero);
        CureHeroCommand = new RelayCommand(CureSelectedHero, () => CanActOnSelectedHero);
        RepairAllHeroCommand = new RelayCommand(RepairAllSelectedHeroEquipment, () => CanActOnSelectedHero);
        MaxAttributesHeroCommand = new RelayCommand(MaxAttributesSelectedHero, () => CanActOnSelectedHero);
        MaxSkillsHeroCommand = new RelayCommand(MaxSkillsSelectedHero, () => CanActOnSelectedHero);
        MaxSpellsHeroCommand = new RelayCommand(MaxSpellsSelectedHero, () => CanActOnSelectedHero);
        GiveGrimringHeroCommand = new RelayCommand(GiveGrimringToSelectedHero, () => CanActOnSelectedHero);
        GiveSelectedReferenceItemCommand = new RelayCommand(GiveSelectedReferenceItemToHero, () => CanGiveSelectedReferenceItem);
        MaxHeroEverythingCommand = new RelayCommand(MaxSelectedHeroEverything, () => CanActOnSelectedHero);

        HealPartyCommand = new RelayCommand(HealAllParty, () => CanReadOrWrite);
        MaxPartyMoneyCommand = new RelayCommand(MaxPartyMoney, () => CanReadOrWrite);
        MaxPartyEverythingCommand = new RelayCommand(MaxAllPartyEverything, () => CanReadOrWrite);

        SetMorningCommand = new RelayCommand(() => SetClockPreset(8, 0), () => HasWorldState);
        SetNoonCommand = new RelayCommand(() => SetClockPreset(12, 0), () => HasWorldState);

        _selectedReferenceItem = FilteredItems.FirstOrDefault();

        if (startTimer)
        {
            _pollTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(500) };
            _pollTimer.Tick += (_, _) => OnPollTick();
            _pollTimer.Start();
            RefreshProcesses();
        }
    }

    public ObservableCollection<HeroViewModel> Heroes { get; }
    public ObservableCollection<ProcessCandidate> Processes { get; }
    public ObservableCollection<ItemInfo> FilteredItems { get; }
    public ObservableCollection<SpellInfo> FilteredSpells { get; }
    public ObservableCollection<SkillInfo> FilteredSkills { get; }

    public IReadOnlyList<TownInfo> Towns => TownBook.All;
    public IReadOnlyList<ArchetypeInfo> Archetypes => ClassDeityBook.Archetypes;
    public IReadOnlyList<DeityInfo> Deities => ClassDeityBook.Deities;
    public IReadOnlyList<DiseaseInfo> Diseases => ClassDeityBook.Diseases;
    public IReadOnlyList<PoisonInfo> Poisons => ClassDeityBook.Poisons;
    public static IReadOnlyList<ChoiceOption<byte>> SharedSexOptions => SexOptionsList;
    public IReadOnlyList<ChoiceOption<byte>> SexOptions => SexOptionsList;
    public IReadOnlyList<ChoiceOption<byte>> DirectionOptions => DirectionOptionsList;

    public WorldStateRecord World { get; }

    public RelayCommand RefreshProcessesCommand { get; }
    public RelayCommand AttachAndLocateCommand { get; }
    public RelayCommand RelocateCommand { get; }
    public RelayCommand DetachCommand { get; }
    public RelayCommand ReadLiveCommand { get; }
    public RelayCommand WriteChangesCommand { get; }
    public RelayCommand OpenSaveFileCommand { get; }
    public RelayCommand SaveOfflineFileCommand { get; }

    public RelayCommand FullHealHeroCommand { get; }
    public RelayCommand CureHeroCommand { get; }
    public RelayCommand RepairAllHeroCommand { get; }
    public RelayCommand MaxAttributesHeroCommand { get; }
    public RelayCommand MaxSkillsHeroCommand { get; }
    public RelayCommand MaxSpellsHeroCommand { get; }
    public RelayCommand GiveGrimringHeroCommand { get; }
    public RelayCommand GiveSelectedReferenceItemCommand { get; }
    public RelayCommand MaxHeroEverythingCommand { get; }

    public RelayCommand HealPartyCommand { get; }
    public RelayCommand MaxPartyMoneyCommand { get; }
    public RelayCommand MaxPartyEverythingCommand { get; }
    public RelayCommand SetMorningCommand { get; }
    public RelayCommand SetNoonCommand { get; }

    public bool IsAttached => _memory.IsAttached;
    public bool IsLiveLocated => IsAttached && _locateResult.Found && !_isStale;
    public bool HasLoadedSaveFile => _loadedSaveFile is not null;
    public bool CanReadOrWrite => IsLiveLocated || HasLoadedSaveFile;
    public bool CanActOnSelectedHero => SelectedHero is { IsOccupied: true } && CanReadOrWrite;
    public bool CanGiveSelectedReferenceItem => CanActOnSelectedHero && SelectedReferenceItem is { Id: > 0 };
    public bool HasWorldState => (IsLiveLocated && _locateResult.WorldStateAddress != 0) || (_loadedSaveFile?.WorldState is not null);
    public bool CanEditTownId => HasLoadedSaveFile || (IsLiveLocated && _locateResult.WorldStateAddress != 0 && World.LocationType == 0);

    public string ModeBanner =>
        IsLiveLocated
            ? $"LIVE MEMORY — {_memory.ProcessName} (PID {_memory.ProcessId}) @ Party 0x{_locateResult.PartyBufferAddress:X}"
            : HasLoadedSaveFile
                ? $"OFFLINE FILE — {Path.GetFileName(_loadedSaveFile!.FilePath)}"
                : "DISCONNECTED — Attach to DOSBox or open a .GAM / .CHR file";

    public string StatusMessage
    {
        get => _statusMessage;
        set => SetField(ref _statusMessage, value);
    }

    public ProcessCandidate? SelectedProcess
    {
        get => _selectedProcess;
        set => SetField(ref _selectedProcess, value);
    }

    public HeroViewModel? SelectedHero
    {
        get => _selectedHero;
        set
        {
            if (SetField(ref _selectedHero, value))
                RaiseCommandStates();
        }
    }

    public ItemInfo? SelectedReferenceItem
    {
        get => _selectedReferenceItem;
        set
        {
            if (SetField(ref _selectedReferenceItem, value))
                RaiseCommandStates();
        }
    }

    public bool AutoRefresh
    {
        get => _autoRefresh;
        set => SetField(ref _autoRefresh, value);
    }

    public bool FreezeLe
    {
        get => _freezeLe;
        set => SetField(ref _freezeLe, value);
    }

    public bool FreezeAe
    {
        get => _freezeAe;
        set => SetField(ref _freezeAe, value);
    }

    public bool FreezeMoney
    {
        get => _freezeMoney;
        set => SetField(ref _freezeMoney, value);
    }

    public bool FreezeNoHungerThirst
    {
        get => _freezeNoHungerThirst;
        set => SetField(ref _freezeNoHungerThirst, value);
    }

    // World state bindings
    public byte CurrentTown
    {
        get => World.CurrentTown;
        set
        {
            if (World.CurrentTown == value) return;
            if (IsLiveLocated && World.LocationType != 0)
            {
                StatusMessage = "Cannot change town ID while inside a building, temple, tavern, or dungeon. Step onto the town street first.";
                OnPropertyChanged(nameof(CurrentTown));
                return;
            }
            World.CurrentTown = value;
            NotifyWorldChanged();
        }
    }

    public ushort PartyX
    {
        get => World.X;
        set
        {
            if (World.X == value) return;
            World.X = value;
            NotifyWorldChanged();
        }
    }

    public ushort PartyY
    {
        get => World.Y;
        set
        {
            if (World.Y == value) return;
            World.Y = value;
            NotifyWorldChanged();
        }
    }

    public byte PartyDirection
    {
        get => World.Direction;
        set
        {
            if (World.Direction == value) return;
            World.Direction = value;
            NotifyWorldChanged();
        }
    }

    public sbyte CalendarDay
    {
        get => World.DayOfMonth;
        set
        {
            if (World.DayOfMonth == value) return;
            World.DayOfMonth = value;
            NotifyWorldChanged();
        }
    }

    public sbyte CalendarMonth
    {
        get => World.Month;
        set
        {
            if (World.Month == value) return;
            World.Month = value;
            NotifyWorldChanged();
        }
    }

    public sbyte CalendarYear
    {
        get => World.Year;
        set
        {
            if (World.Year == value) return;
            World.Year = value;
            NotifyWorldChanged();
        }
    }

    public int ClockHour
    {
        get => World.Hour;
        set
        {
            if (World.Hour == value) return;
            World.Hour = value;
            NotifyWorldChanged();
        }
    }

    public int ClockMinute
    {
        get => World.Minute;
        set
        {
            if (World.Minute == value) return;
            World.Minute = value;
            NotifyWorldChanged();
        }
    }

    public string FormattedDate => World.FormattedDate;
    public string FormattedLocation => World.FormattedLocation;

    public string ReferenceFilter
    {
        get => _referenceFilter;
        set
        {
            if (SetField(ref _referenceFilter, value))
                ApplyReferenceFilter();
        }
    }

    public void RefreshProcesses()
    {
        Processes.Clear();
        foreach (var proc in ProcessMemorySource.FindProcesses(EmulatorProcessNames))
        {
            try
            {
                Processes.Add(new ProcessCandidate(proc.Id, proc.ProcessName, proc.MainWindowTitle));
            }
            catch
            {
                // Ignore exited/inaccessible process
            }
            finally
            {
                proc.Dispose();
            }
        }
        SelectedProcess = Processes.FirstOrDefault();
    }

    public void AttachAndLocate()
    {
        if (_memory is ProcessMemorySource pms)
        {
            if (SelectedProcess is null)
                RefreshProcesses();

            if (!_memory.IsAttached || (SelectedProcess is not null && pms.ProcessId != SelectedProcess.ProcessId))
            {
                bool attached = SelectedProcess is not null
                    ? pms.Attach(SelectedProcess.ProcessId)
                    : pms.Attach(EmulatorProcessNames);

                if (!attached)
                {
                    StatusMessage = "Could not find a running DOSBox / DOSBox-X process. Start the game first or open an offline .GAM/.CHR file.";
                    RaiseStateProperties();
                    return;
                }
            }
        }
        else if (!_memory.IsAttached)
        {
            StatusMessage = "Memory source is not attached.";
            RaiseStateProperties();
            return;
        }

        LocateLiveState();
    }

    public void LocateLiveState()
    {
        if (!_memory.IsAttached)
        {
            StatusMessage = "Not attached to a process.";
            RaiseStateProperties();
            return;
        }

        _locateResult = _locator.Locate(_memory);
        _isStale = !_locateResult.Found;
        _stalePollTicks = 0;
        if (_locateResult.Found)
        {
            _loadedSaveFile = null;
            ReadFromLiveMemory(preserveDirty: false);
            if (SelectedHero is null || !SelectedHero.IsOccupied)
                SelectedHero = Heroes.FirstOrDefault(h => h.IsOccupied) ?? Heroes[0];
        }
        StatusMessage = _locateResult.StatusMessage;
        RaiseStateProperties();
    }

    public void Detach()
    {
        if (_memory is ProcessMemorySource pms)
            pms.Detach();
        _ownedMemory.Detach();
        _locateResult = LocateResult.NotFound("Detached.");
        _isStale = false;
        _stalePollTicks = 0;
        Array.Fill(_slotBaselineNames, string.Empty);
        _worldBaselineGroup = 0;
        StatusMessage = "Detached from process.";
        RaiseStateProperties();
    }

    public void LoadOfflineFile(string filePath)
    {
        var save = SaveGameFile.Load(filePath);
        if (_memory is ProcessMemorySource pms)
            pms.Detach();
        _ownedMemory.Detach();
        _locateResult = LocateResult.NotFound("Switched to offline file mode.");
        _isStale = false;
        _stalePollTicks = 0;
        _loadedSaveFile = save;

        for (int i = 0; i < GameFacts.TotalHeroSlots; i++)
        {
            if (i < save.Heroes.Count)
                Heroes[i].Record.ReplaceFrom(save.Heroes[i].RawBytes, preserveDirty: false);
            else
                Heroes[i].Record.ReplaceFrom(new byte[HeroFormat.RecordSize], preserveDirty: false);
            _slotBaselineNames[i] = Heroes[i].Name;
            Heroes[i].RefreshAllProperties();
        }

        if (save.WorldState is not null)
            World.ReplaceFrom(save.WorldState.RawPrefix, preserveDirty: false);
        else
            World.ReplaceFrom(new byte[WorldStateFormat.LivePrefixLength], preserveDirty: false);
        _worldBaselineGroup = World.CurrentGroup;

        NotifyWorldChanged();
        SelectedHero = Heroes.FirstOrDefault(h => h.IsOccupied) ?? Heroes[0];
        StatusMessage = save.IsCharacterFile
            ? $"Loaded character file '{Path.GetFileName(filePath)}' ({Heroes[0].Name})."
            : $"Loaded save game '{Path.GetFileName(filePath)}' ({save.Heroes.Count(h => h.IsOccupied)} active heroes, {World.FormattedLocation}).";
        RaiseStateProperties();
    }

    public void SaveOfflineFile()
    {
        if (_loadedSaveFile is null) return;

        for (int i = 0; i < _loadedSaveFile.Heroes.Count && i < Heroes.Count; i++)
        {
            _loadedSaveFile.Heroes[i].ReplaceFrom(Heroes[i].Record.RawBytes, preserveDirty: false);
            _slotBaselineNames[i] = Heroes[i].Name;
        }
        _loadedSaveFile.WorldState?.ReplaceFrom(World.RawPrefix, preserveDirty: false);
        _worldBaselineGroup = World.CurrentGroup;

        string? bak = _loadedSaveFile.Save();
        foreach (var h in Heroes) h.Record.ClearDirty();
        World.ClearDirty();

        StatusMessage = bak is not null
            ? $"Saved '{Path.GetFileName(_loadedSaveFile.FilePath)}' (backup created at '{Path.GetFileName(bak)}')."
            : $"Saved '{Path.GetFileName(_loadedSaveFile.FilePath)}'.";
    }

    public void ReadFromSource()
    {
        if (IsLiveLocated)
        {
            if (ReadFromLiveMemory(preserveDirty: false))
                StatusMessage = "Refreshed hero roster and world state from live DOSBox memory.";
        }
        else if (_loadedSaveFile is not null)
        {
            LoadOfflineFile(_loadedSaveFile.FilePath);
        }
    }

    public bool WriteChanges()
    {
        if (IsLiveLocated)
        {
            if (!GameLocator.StillValid(_memory, _locateResult))
            {
                _isStale = true;
                StatusMessage = "Live memory layout moved or changed; re-locate before writing.";
                RaiseStateProperties();
                return false;
            }

            byte[]? livePartyBytes = _memory.ReadBytes(_locateResult.PartyBufferAddress, GameFacts.PartyBufferSize);
            if (livePartyBytes is null || livePartyBytes.Length < GameFacts.PartyBufferSize)
            {
                _isStale = true;
                StatusMessage = "Could not read live party buffer before writing; re-locate before writing.";
                RaiseStateProperties();
                return false;
            }

            int rangesWritten = 0;
            int rangesFailed = 0;
            int bytesWritten = 0;

            for (int slot = 0; slot < GameFacts.TotalHeroSlots; slot++)
            {
                var record = Heroes[slot].Record;
                if (!record.HasDirtyBytes)
                    continue;

                var liveSlice = livePartyBytes.AsSpan(slot * HeroFormat.RecordSize, HeroFormat.RecordSize);
                bool liveOccupied = HeroFormat.LooksLikeOccupiedHero(liveSlice);
                if (Heroes[slot].IsOccupied != liveOccupied)
                {
                    rangesFailed += record.GetDirtyRanges().Count;
                    continue;
                }
                if (liveOccupied)
                {
                    string liveName = HeroFormat.ReadAsciiString(liveSlice.Slice(HeroFormat.NameOffset, HeroFormat.NameFieldLength));
                    string expectedLiveName = !string.IsNullOrEmpty(_slotBaselineNames[slot])
                        ? _slotBaselineNames[slot]
                        : Heroes[slot].Name;
                    if (!string.Equals(expectedLiveName, liveName, StringComparison.Ordinal))
                    {
                        rangesFailed += record.GetDirtyRanges().Count;
                        continue;
                    }
                }

                nint slotBase = _locateResult.PartyBufferAddress + slot * HeroFormat.RecordSize;
                foreach (var (off, len) in record.GetDirtyRanges())
                {
                    var slice = record.RawBytes.Slice(off, len);
                    if (_memory.WriteBytes(slotBase + off, slice))
                    {
                        record.ClearDirtyRange(off, len);
                        if (off <= HeroFormat.NameOffset && HeroFormat.NameOffset < off + len)
                            _slotBaselineNames[slot] = Heroes[slot].Name;
                        rangesWritten++;
                        bytesWritten += len;
                    }
                    else
                    {
                        rangesFailed++;
                    }
                }
            }

            if (_locateResult.WorldStateAddress != 0 && World.HasDirtyBytes)
            {
                byte[]? liveStatus = _memory.ReadBytes(_locateResult.WorldStateAddress, WorldStateFormat.LivePrefixLength);
                if (liveStatus is null || liveStatus.Length < WorldStateFormat.LivePrefixLength)
                {
                    rangesFailed += World.GetDirtyRanges().Count;
                }
                else
                {
                    bool blockTownWrite = liveStatus[WorldStateFormat.LocationTypeRelOffset] != 0;
                    byte liveGroup = liveStatus[WorldStateFormat.CurrentGroupRelOffset];
                    bool blockGroupScopedWrite = liveGroup != _worldBaselineGroup;

                    foreach (var (relOff, len) in World.GetDirtyRanges())
                    {
                        int rangeEnd = relOff + len;
                        bool touchesTown = (relOff <= WorldStateFormat.CurrentTownRelOffset && WorldStateFormat.CurrentTownRelOffset < rangeEnd) ||
                                           (relOff < WorldStateFormat.GroupTownsRelOffset + GameFacts.GroupCount &&
                                            rangeEnd > WorldStateFormat.GroupTownsRelOffset);
                        bool touchesGroupScoped = touchesTown ||
                                                  (relOff <= WorldStateFormat.DirectionRelOffset && WorldStateFormat.DirectionRelOffset < rangeEnd) ||
                                                  (relOff < WorldStateFormat.YTargetRelOffset + 2 && rangeEnd > WorldStateFormat.XTargetRelOffset) ||
                                                  (relOff < WorldStateFormat.GroupYRelOffset + GameFacts.GroupCount * 2 &&
                                                   rangeEnd > WorldStateFormat.GroupDirectionsRelOffset);

                        if ((blockTownWrite && touchesTown) || (blockGroupScopedWrite && touchesGroupScoped))
                        {
                            rangesFailed++;
                            continue;
                        }

                        var slice = World.RawPrefix.Slice(relOff, len);
                        if (_memory.WriteBytes(_locateResult.WorldStateAddress + relOff, slice))
                        {
                            World.ClearDirtyRange(relOff, len);
                            rangesWritten++;
                            bytesWritten += len;
                        }
                        else
                        {
                            rangesFailed++;
                        }
                    }
                }
            }

            if (rangesFailed > 0)
            {
                StatusMessage = $"Write partially failed or refused ({rangesFailed} range(s) skipped/failed, {rangesWritten} succeeded). Pending edits kept.";
                RaiseStateProperties();
                return false;
            }

            StatusMessage = rangesWritten > 0
                ? $"Committed {bytesWritten} byte(s) across {rangesWritten} field range(s) to live memory."
                : "No pending field edits to write.";
            RaiseStateProperties();
            return true;
        }
        else if (_loadedSaveFile is not null)
        {
            SaveOfflineFile();
            return true;
        }

        return false;
    }

    public void OnPollTick()
    {
        if (!IsAttached || HasLoadedSaveFile) return;
        if (!_locateResult.Found && !_isStale) return;

        bool rebindRequired = false;
        if (_isStale || !GameLocator.StillValid(_memory, _locateResult))
        {
            if (_isStale && (++_stalePollTicks % 4) != 1)
                return;

            nint previousParty = _locateResult.PartyBufferAddress;
            var relocated = _locator.Locate(_memory, allowStructuralFallback: false);
            if (!relocated.Found)
            {
                _isStale = true;
                StatusMessage = "Lost lock on BLADEM.EXE in DOSBox; waiting for game...";
                RaiseStateProperties();
                return;
            }
            _locateResult = relocated;
            _isStale = false;
            _stalePollTicks = 0;
            rebindRequired = relocated.PartyBufferAddress != previousParty;
            RaiseStateProperties();
        }
        else if (_locateResult.UsedStructuralFallback)
        {
            var upgraded = _locator.Locate(_memory, allowStructuralFallback: false);
            if (upgraded.Found)
            {
                rebindRequired = upgraded.PartyBufferAddress != _locateResult.PartyBufferAddress;
                _locateResult = upgraded;
                RaiseStateProperties();
            }
        }

        bool rosterChanged = !rebindRequired && DidLivePartyRosterChange();
        if (rebindRequired)
        {
            ReadFromLiveMemory(preserveDirty: false);
            StatusMessage = "Synced trainer with newly loaded party in DOSBox.";
        }
        else if (rosterChanged)
        {
            ReadFromLiveMemory(preserveDirty: true, resetChangedHeroSlots: true);
            StatusMessage = "Synced trainer with updated party roster in DOSBox.";
        }

        ApplyActiveFreezes();
        if (AutoRefresh && !rebindRequired && !rosterChanged)
            ReadFromLiveMemory(preserveDirty: true);
    }

    public void FullHealSelectedHero()
    {
        if (SelectedHero is not { IsOccupied: true }) return;
        SelectedHero.Record.FullHealAndRestore();
        SelectedHero.RefreshAllProperties();
        CommitIfLive("Restored Life Energy, Astral Energy, and cured conditions for " + SelectedHero.Name + ".");
    }

    public void CureSelectedHero()
    {
        if (SelectedHero is not { IsOccupied: true }) return;
        SelectedHero.Record.CureAllConditions();
        SelectedHero.RefreshAllProperties();
        CommitIfLive("Cured all diseases, poisons, and adverse status flags for " + SelectedHero.Name + ".");
    }

    public void RepairAllSelectedHeroEquipment()
    {
        if (SelectedHero is not { IsOccupied: true }) return;
        SelectedHero.Record.RepairAllEquipment();
        SelectedHero.RefreshAllProperties();
        CommitIfLive("Repaired all equipped and knapsack items for " + SelectedHero.Name + ".");
    }

    public void MaxAttributesSelectedHero()
    {
        if (SelectedHero is not { IsOccupied: true }) return;
        SelectedHero.Record.MaxAttributes();
        SelectedHero.RefreshAllProperties();
        CommitIfLive("Maximized positive attributes (20) and cleared negative attributes (0) for " + SelectedHero.Name + ".");
    }

    public void MaxSkillsSelectedHero()
    {
        if (SelectedHero is not { IsOccupied: true }) return;
        SelectedHero.Record.MaxSkills();
        SelectedHero.RefreshAllProperties();
        CommitIfLive("Set all 52 skills to 18 and combat AT/PA to 18/17 for " + SelectedHero.Name + ".");
    }

    public void MaxSpellsSelectedHero()
    {
        if (SelectedHero is not { IsOccupied: true }) return;
        SelectedHero.Record.MaxSpells();
        SelectedHero.RefreshAllProperties();
        CommitIfLive("Set all 85 spells to 18 for " + SelectedHero.Name + ".");
    }

    public void GiveGrimringToSelectedHero()
    {
        if (SelectedHero is not { IsOccupied: true }) return;
        int emptySlot = SelectedHero.Record.GiveItemToKnapsack(GameFacts.GrimringItemId, 1);
        if (emptySlot < 0)
        {
            StatusMessage = $"Cannot give Grimring to {SelectedHero.Name}: all 16 knapsack slots (#7..#22) are full.";
            return;
        }
        SelectedHero.RefreshAllProperties();
        CommitIfLive($"Placed THE SWORD GRIMRING (Item #{GameFacts.GrimringItemId}) into knapsack slot #{emptySlot} of {SelectedHero.Name}.");
    }

    public void GiveSelectedReferenceItemToHero()
    {
        if (SelectedHero is not { IsOccupied: true } || SelectedReferenceItem is not { Id: > 0 } item) return;
        int slot = SelectedHero.Record.GiveItemToKnapsack(item.Id, 1);
        if (slot < 0)
        {
            StatusMessage = $"Cannot give {item.Name} to {SelectedHero.Name}: all 16 knapsack slots (#7..#22) are full.";
            return;
        }
        SelectedHero.RefreshAllProperties();
        CommitIfLive($"Placed {item.Name} (Item #{item.Id}) into knapsack slot #{slot} of {SelectedHero.Name}.");
    }

    public void MaxSelectedHeroEverything()
    {
        if (SelectedHero is not { IsOccupied: true }) return;
        SelectedHero.Record.MaxEverything();
        SelectedHero.RefreshAllProperties();
        CommitIfLive("Applied Max Everything to " + SelectedHero.Name + ".");
    }

    public void HealAllParty()
    {
        foreach (var h in Heroes.Where(h => h.IsOccupied))
        {
            h.Record.FullHealAndRestore();
            h.RefreshAllProperties();
        }
        CommitIfLive("Restored LE/AE and cured all conditions across the entire party.");
    }

    public void MaxPartyMoney()
    {
        foreach (var h in Heroes.Where(h => h.IsOccupied))
        {
            h.Record.Money = Math.Max(h.Record.Money, 50_000_000); // At least 500,000 Ducats
            h.RefreshAllProperties();
        }
        CommitIfLive("Set every active hero's purse to at least 500,000 Ducats.");
    }

    public void MaxAllPartyEverything()
    {
        foreach (var h in Heroes.Where(h => h.IsOccupied))
        {
            h.Record.MaxEverything();
            h.RefreshAllProperties();
        }
        CommitIfLive("Applied Max Everything to all active heroes in the party.");
    }

    public void SetClockPreset(int hour, int minute)
    {
        World.Hour = hour;
        World.Minute = minute;
        NotifyWorldChanged();
        CommitIfLive($"Set in-game time to {hour:D2}:{minute:D2}.");
    }

    public void Dispose()
    {
        _pollTimer?.Stop();
        _ownedMemory.Dispose();
    }

    private bool DidLivePartyRosterChange()
    {
        if (!IsLiveLocated) return false;
        byte[]? partyBytes = _memory.ReadBytes(_locateResult.PartyBufferAddress, GameFacts.PartyBufferSize);
        if (partyBytes is null || partyBytes.Length < GameFacts.PartyBufferSize)
            return false;

        for (int slot = 0; slot < GameFacts.TotalHeroSlots; slot++)
        {
            var slice = partyBytes.AsSpan(slot * HeroFormat.RecordSize, HeroFormat.RecordSize);
            bool liveOccupied = HeroFormat.LooksLikeOccupiedHero(slice);
            string liveName = HeroFormat.ReadAsciiString(slice.Slice(HeroFormat.NameOffset, HeroFormat.NameFieldLength));
            var hero = Heroes[slot];
            if (hero.IsOccupied != liveOccupied)
                return true;
            if (liveOccupied)
            {
                string expectedName = !string.IsNullOrEmpty(_slotBaselineNames[slot])
                    ? _slotBaselineNames[slot]
                    : hero.Name;
                if (!string.Equals(expectedName, liveName, StringComparison.Ordinal))
                    return true;
            }
        }
        return false;
    }

    private bool ReadFromLiveMemory(bool preserveDirty, bool resetChangedHeroSlots = false)
    {
        if (!IsLiveLocated) return false;

        byte[]? partyBytes = _memory.ReadBytes(_locateResult.PartyBufferAddress, GameFacts.PartyBufferSize);
        if (partyBytes is null || partyBytes.Length < GameFacts.PartyBufferSize)
            return false;

        for (int slot = 0; slot < GameFacts.TotalHeroSlots; slot++)
        {
            var slice = partyBytes.AsSpan(slot * HeroFormat.RecordSize, HeroFormat.RecordSize);
            bool liveOccupied = HeroFormat.LooksLikeOccupiedHero(slice);
            string liveName = HeroFormat.ReadAsciiString(slice.Slice(HeroFormat.NameOffset, HeroFormat.NameFieldLength));
            bool slotPreserveDirty = preserveDirty;
            if (preserveDirty && resetChangedHeroSlots)
            {
                var hero = Heroes[slot];
                string expectedName = !string.IsNullOrEmpty(_slotBaselineNames[slot])
                    ? _slotBaselineNames[slot]
                    : hero.Name;
                if (hero.IsOccupied != liveOccupied ||
                    (liveOccupied && !string.Equals(expectedName, liveName, StringComparison.Ordinal)))
                {
                    slotPreserveDirty = false;
                }
            }

            Heroes[slot].Record.ReplaceFrom(slice, slotPreserveDirty);
            _slotBaselineNames[slot] = liveOccupied ? liveName : string.Empty;
            Heroes[slot].RefreshAllProperties();
        }

        if (_locateResult.WorldStateAddress != 0)
        {
            byte[]? statusBytes = _memory.ReadBytes(_locateResult.WorldStateAddress, WorldStateFormat.LivePrefixLength);
            if (statusBytes is not null && statusBytes.Length >= WorldStateFormat.LivePrefixLength)
            {
                byte liveGroup = statusBytes[WorldStateFormat.CurrentGroupRelOffset];
                bool worldPreserveDirty = preserveDirty && (!World.HasGroupScopedDirtyBytes || liveGroup == _worldBaselineGroup);
                World.ReplaceFrom(statusBytes, worldPreserveDirty);
                _worldBaselineGroup = liveGroup;
                NotifyWorldChanged();
            }
        }

        return true;
    }

    private void ApplyActiveFreezes()
    {
        if (!FreezeLe && !FreezeAe && !FreezeMoney && !FreezeNoHungerThirst)
            return;

        if (!GameLocator.StillValid(_memory, _locateResult))
            return;

        byte[]? livePartyBytes = _memory.ReadBytes(_locateResult.PartyBufferAddress, GameFacts.PartyBufferSize);
        if (livePartyBytes is null || livePartyBytes.Length < GameFacts.PartyBufferSize)
            return;

        for (int slot = 0; slot < GameFacts.TotalHeroSlots; slot++)
        {
            var hero = Heroes[slot];
            if (!hero.IsOccupied) continue;

            var liveSlice = livePartyBytes.AsSpan(slot * HeroFormat.RecordSize, HeroFormat.RecordSize);
            if (!HeroFormat.LooksLikeOccupiedHero(liveSlice))
                continue;

            nint slotBase = _locateResult.PartyBufferAddress + slot * HeroFormat.RecordSize;
            if (FreezeLe && !hero.Record.IsRangeDirty(HeroFormat.LeOffset, 4))
            {
                short liveLe = BinaryPrimitives.ReadInt16LittleEndian(liveSlice.Slice(HeroFormat.LeOffset, 2));
                short liveLeMax = BinaryPrimitives.ReadInt16LittleEndian(liveSlice.Slice(HeroFormat.LeMaxOffset, 2));
                byte liveFlags1 = liveSlice[HeroFormat.Flags1Offset];
                bool hasDeadOrUnconscious = (liveFlags1 & (HeroFormat.Flag1Dead | HeroFormat.Flag1Unconscious)) != 0;
                if (liveLeMax > 0 && (liveLe != liveLeMax || hasDeadOrUnconscious))
                {
                    hero.Record.LeMax = liveLeMax;
                    hero.Record.Le = liveLeMax;
                    bool flagsDirty = hero.Record.IsByteDirty(HeroFormat.Flags1Offset);
                    byte baseFlags1 = flagsDirty ? hero.Record.Flags1 : liveFlags1;
                    byte revivedFlags1 = (byte)(baseFlags1 & ~(HeroFormat.Flag1Dead | HeroFormat.Flag1Unconscious));
                    hero.Record.Flags1 = revivedFlags1;
                    bool okLe = _memory.WriteBytes(slotBase + HeroFormat.LeOffset, hero.Record.RawBytes.Slice(HeroFormat.LeOffset, 4));
                    bool okFl = _memory.WriteBytes(slotBase + HeroFormat.Flags1Offset, hero.Record.RawBytes.Slice(HeroFormat.Flags1Offset, 1));
                    if (okLe)
                        hero.Record.ClearDirtyRange(HeroFormat.LeOffset, 4);
                    if (okFl && !flagsDirty)
                        hero.Record.ClearDirtyRange(HeroFormat.Flags1Offset, 1);
                    hero.RefreshAllProperties();
                }
            }
            if (FreezeAe && !hero.Record.IsRangeDirty(HeroFormat.AeOffset, 4))
            {
                short liveAe = BinaryPrimitives.ReadInt16LittleEndian(liveSlice.Slice(HeroFormat.AeOffset, 2));
                short liveAeMax = BinaryPrimitives.ReadInt16LittleEndian(liveSlice.Slice(HeroFormat.AeMaxOffset, 2));
                if (liveAeMax > 0 && liveAe != liveAeMax)
                {
                    hero.Record.AeMax = liveAeMax;
                    hero.Record.Ae = liveAeMax;
                    if (_memory.WriteBytes(slotBase + HeroFormat.AeOffset, hero.Record.RawBytes.Slice(HeroFormat.AeOffset, 4)))
                        hero.Record.ClearDirtyRange(HeroFormat.AeOffset, 4);
                    hero.RefreshAllProperties();
                }
            }
            if (FreezeMoney && !hero.Record.IsRangeDirty(HeroFormat.MoneyOffset, 4))
            {
                int liveMoney = BinaryPrimitives.ReadInt32LittleEndian(liveSlice.Slice(HeroFormat.MoneyOffset, 4));
                int targetMoney = Math.Max(liveMoney, 1_000_000);
                if (liveMoney != targetMoney)
                {
                    hero.Record.Money = targetMoney;
                    if (_memory.WriteBytes(slotBase + HeroFormat.MoneyOffset, hero.Record.RawBytes.Slice(HeroFormat.MoneyOffset, 4)))
                        hero.Record.ClearDirtyRange(HeroFormat.MoneyOffset, 4);
                    hero.RefreshAllProperties();
                }
            }
            if (FreezeNoHungerThirst && !hero.Record.IsRangeDirty(HeroFormat.HungerOffset, 2))
            {
                byte liveHunger = liveSlice[HeroFormat.HungerOffset];
                byte liveThirst = liveSlice[HeroFormat.ThirstOffset];
                if (liveHunger != 0 || liveThirst != 0)
                {
                    hero.Record.Hunger = 0;
                    hero.Record.Thirst = 0;
                    if (_memory.WriteBytes(slotBase + HeroFormat.HungerOffset, hero.Record.RawBytes.Slice(HeroFormat.HungerOffset, 2)))
                        hero.Record.ClearDirtyRange(HeroFormat.HungerOffset, 2);
                    hero.RefreshAllProperties();
                }
            }
        }
    }

    private void BrowseAndOpenSaveFile()
    {
        string initialDir = @"C:\Program Files (x86)\GOG Galaxy\Games\Realms of Arkania";
        if (!Directory.Exists(initialDir))
            initialDir = Environment.CurrentDirectory;

        var dlg = new OpenFileDialog
        {
            Title = "Open Realms of Arkania .GAM Save or .CHR Hero File",
            InitialDirectory = initialDir,
            Filter = "Blade of Destiny Saves & Heroes (*.GAM;*.CHR)|*.GAM;*.CHR|Save Games (*.GAM)|*.GAM|Hero Files (*.CHR)|*.CHR|All Files (*.*)|*.*"
        };

        if (dlg.ShowDialog() == true)
            LoadOfflineFile(dlg.FileName);
    }

    private void ApplyReferenceFilter()
    {
        string q = (_referenceFilter ?? string.Empty).Trim();

        FilteredItems.Clear();
        foreach (var item in ItemBook.All.Where(i => i.Id != 0))
        {
            if (string.IsNullOrEmpty(q) ||
                item.Name.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                item.Category.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                item.Id.ToString().Contains(q, StringComparison.OrdinalIgnoreCase))
            {
                FilteredItems.Add(item);
            }
        }

        if (SelectedReferenceItem is null || !FilteredItems.Contains(SelectedReferenceItem))
            SelectedReferenceItem = FilteredItems.FirstOrDefault();

        FilteredSpells.Clear();
        foreach (var sp in SpellBook.All)
        {
            if (string.IsNullOrEmpty(q) ||
                sp.Name.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                sp.SchoolName.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                sp.Id.ToString().Contains(q, StringComparison.OrdinalIgnoreCase))
            {
                FilteredSpells.Add(sp);
            }
        }

        FilteredSkills.Clear();
        foreach (var sk in SkillBook.All)
        {
            if (string.IsNullOrEmpty(q) ||
                sk.Name.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                sk.Category.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                sk.Index.ToString().Contains(q, StringComparison.OrdinalIgnoreCase))
            {
                FilteredSkills.Add(sk);
            }
        }
    }

    private void CommitIfLive(string actionMessage)
    {
        if (IsLiveLocated)
        {
            if (WriteChanges())
                StatusMessage = actionMessage;
        }
        else
        {
            StatusMessage = actionMessage + " (Click 'Save File' to write to disk.)";
        }
    }

    private void OnAnyDataEdited()
    {
        RaiseCommandStates();
    }

    private void NotifyWorldChanged()
    {
        OnPropertyChanged(nameof(CurrentTown));
        OnPropertyChanged(nameof(PartyX));
        OnPropertyChanged(nameof(PartyY));
        OnPropertyChanged(nameof(PartyDirection));
        OnPropertyChanged(nameof(CalendarDay));
        OnPropertyChanged(nameof(CalendarMonth));
        OnPropertyChanged(nameof(CalendarYear));
        OnPropertyChanged(nameof(ClockHour));
        OnPropertyChanged(nameof(ClockMinute));
        OnPropertyChanged(nameof(FormattedDate));
        OnPropertyChanged(nameof(FormattedLocation));
        OnPropertyChanged(nameof(CanEditTownId));
        RaiseCommandStates();
    }

    private void RaiseStateProperties()
    {
        OnPropertyChanged(nameof(IsAttached));
        OnPropertyChanged(nameof(IsLiveLocated));
        OnPropertyChanged(nameof(HasLoadedSaveFile));
        OnPropertyChanged(nameof(CanReadOrWrite));
        OnPropertyChanged(nameof(CanActOnSelectedHero));
        OnPropertyChanged(nameof(CanGiveSelectedReferenceItem));
        OnPropertyChanged(nameof(HasWorldState));
        OnPropertyChanged(nameof(CanEditTownId));
        OnPropertyChanged(nameof(ModeBanner));
        RaiseCommandStates();
    }

    private void RaiseCommandStates()
    {
        RelocateCommand.RaiseCanExecuteChanged();
        DetachCommand.RaiseCanExecuteChanged();
        ReadLiveCommand.RaiseCanExecuteChanged();
        WriteChangesCommand.RaiseCanExecuteChanged();
        SaveOfflineFileCommand.RaiseCanExecuteChanged();
        FullHealHeroCommand.RaiseCanExecuteChanged();
        CureHeroCommand.RaiseCanExecuteChanged();
        RepairAllHeroCommand.RaiseCanExecuteChanged();
        MaxAttributesHeroCommand.RaiseCanExecuteChanged();
        MaxSkillsHeroCommand.RaiseCanExecuteChanged();
        MaxSpellsHeroCommand.RaiseCanExecuteChanged();
        GiveGrimringHeroCommand.RaiseCanExecuteChanged();
        GiveSelectedReferenceItemCommand.RaiseCanExecuteChanged();
        MaxHeroEverythingCommand.RaiseCanExecuteChanged();
        HealPartyCommand.RaiseCanExecuteChanged();
        MaxPartyMoneyCommand.RaiseCanExecuteChanged();
        MaxPartyEverythingCommand.RaiseCanExecuteChanged();
        SetMorningCommand.RaiseCanExecuteChanged();
        SetNoonCommand.RaiseCanExecuteChanged();
    }
}
