using System.Diagnostics;
using GameTrainers.Common.Memory;
using GameTrainers.Common.Mvvm;
using XWingTrainer.Game;
using XWingTrainer.Memory;

namespace XWingTrainer.ViewModels;

/// <summary>
/// View-model for live DOSBox / DOSBox-X memory attachment, in-flight cheat toggles,
/// <c>DGROUP:0x0C94</c> cheat-disqualification bypass, in-flight starfighter shield/hull/weapon freezes,
/// and live <c>.PLT</c> pilot buffer editing (<c>DGROUP - 0x1BBE</c>).
/// </summary>
public sealed class LiveTrainerViewModel : ObservableObject, IDisposable
{
    private ProcessMemory? _ownedProcess;
    private IMemorySource? _source;
    private LocateResult? _located;
    private bool _suppressToggleWrites;

    private string _connectionStatus = "Detached — launch Star Wars: X-Wing CD (DOSBox) and click Attach & Locate.";
    private string _locatedSummary = "DGROUP: —";
    private string _activePilotName = "—";
    private string _flightStatusText = "Not in flight (Front-End / Concourse)";
    private string _cheatPenaltyStatus = "0 (Clean — Progress & Promotions Save Normally)";
    private string _hullSummary = "—";
    private string _shieldsSummary = "—";
    private string _lasersSummary = "—";
    private string _warheadsSummary = "—";

    private bool _unlimitedWeapons;
    private bool _invulnerability;
    private bool _noCollisions;
    private bool _pinBypassCheatPenalty = true;
    private bool _freezeHullAndShields;
    private bool _freezeLaserAndWarheads;

    public LiveTrainerViewModel()
    {
        LivePilotEditor = new PilotEditorViewModel(CommitLivePilotChanges);

        AttachCommand = new RelayCommand(ExecuteAttach);
        DetachCommand = new RelayCommand(ExecuteDetach, () => IsLocated);
        RefreshNowCommand = new RelayCommand(PollTick, () => IsLocated);
        EnableAllFlightCheatsCommand = new RelayCommand(ExecuteEnableAllFlightCheats, () => IsLocated);
        ClearCheatPenaltyCommand = new RelayCommand(ExecuteClearCheatPenalty, () => IsLocated);
        RepairAndRechargeCraftCommand = new RelayCommand(ExecuteRepairAndRechargeCraft, () => IsLocated);
    }

    public PilotEditorViewModel LivePilotEditor { get; }

    public RelayCommand AttachCommand { get; }
    public RelayCommand DetachCommand { get; }
    public RelayCommand RefreshNowCommand { get; }
    public RelayCommand EnableAllFlightCheatsCommand { get; }
    public RelayCommand ClearCheatPenaltyCommand { get; }
    public RelayCommand RepairAndRechargeCraftCommand { get; }

    public bool IsLocated => _source is not null && _source.IsOpen && _located is not null;

    public string ConnectionStatus
    {
        get => _connectionStatus;
        private set => SetField(ref _connectionStatus, value);
    }

    public string LocatedSummary
    {
        get => _locatedSummary;
        private set => SetField(ref _locatedSummary, value);
    }

    public string ActivePilotName
    {
        get => _activePilotName;
        private set => SetField(ref _activePilotName, value);
    }

    public string FlightStatusText
    {
        get => _flightStatusText;
        private set => SetField(ref _flightStatusText, value);
    }

    public string CheatPenaltyStatus
    {
        get => _cheatPenaltyStatus;
        private set => SetField(ref _cheatPenaltyStatus, value);
    }

    public string HullSummary
    {
        get => _hullSummary;
        private set => SetField(ref _hullSummary, value);
    }

    public string ShieldsSummary
    {
        get => _shieldsSummary;
        private set => SetField(ref _shieldsSummary, value);
    }

    public string LasersSummary
    {
        get => _lasersSummary;
        private set => SetField(ref _lasersSummary, value);
    }

    public string WarheadsSummary
    {
        get => _warheadsSummary;
        private set => SetField(ref _warheadsSummary, value);
    }

    /// <summary>[Confirmed] Unlimited Weapons toggle (<c>DGROUP:0x0597</c>).</summary>
    public bool UnlimitedWeapons
    {
        get => _unlimitedWeapons;
        set
        {
            if (!SetField(ref _unlimitedWeapons, value)) return;
            if (!_suppressToggleWrites && IsLocated)
            {
                GameLocator.WriteUnlimitedWeapons(_source!, _located!.DgroupBase, value);
                if (_pinBypassCheatPenalty)
                    GameLocator.ClearCheatDisqualifiedFlag(_source!, _located!.DgroupBase);
            }
        }
    }

    /// <summary>[Confirmed] Invulnerability toggle (<c>DGROUP:0x0598</c>).</summary>
    public bool Invulnerability
    {
        get => _invulnerability;
        set
        {
            if (!SetField(ref _invulnerability, value)) return;
            if (!_suppressToggleWrites && IsLocated)
            {
                GameLocator.WriteInvulnerability(_source!, _located!.DgroupBase, value);
                if (_pinBypassCheatPenalty)
                    GameLocator.ClearCheatDisqualifiedFlag(_source!, _located!.DgroupBase);
            }
        }
    }

    /// <summary>[Confirmed] Disable Starfighter Collisions (<c>DGROUP:0x0599 = 0</c>).</summary>
    public bool NoCollisions
    {
        get => _noCollisions;
        set
        {
            if (!SetField(ref _noCollisions, value)) return;
            if (!_suppressToggleWrites && IsLocated)
            {
                GameLocator.WriteStarfighterCollision(_source!, _located!.DgroupBase, collisionEnabled: !value);
                if (_pinBypassCheatPenalty)
                    GameLocator.ClearCheatDisqualifiedFlag(_source!, _located!.DgroupBase);
            }
        }
    }

    /// <summary>[Confirmed] Pins <c>DGROUP:0x0C94 = 0</c> so using in-flight cheats never disqualifies mission saving, medals, or promotions.</summary>
    public bool PinBypassCheatPenalty
    {
        get => _pinBypassCheatPenalty;
        set
        {
            if (!SetField(ref _pinBypassCheatPenalty, value)) return;
            if (value && IsLocated)
                GameLocator.ClearCheatDisqualifiedFlag(_source!, _located!.DgroupBase);
        }
    }

    /// <summary>[Confirmed] Freezes in-flight craft hull damage to 0 and front/rear shields to maximum via <c>[DGROUP:0xBFAE]</c>.</summary>
    public bool FreezeHullAndShields
    {
        get => _freezeHullAndShields;
        set => SetField(ref _freezeHullAndShields, value);
    }

    /// <summary>[Confirmed] Freezes in-flight craft laser bank energy (<c>127</c>) and warhead counts (<c>20</c>) via <c>[DGROUP:0xBFAE]</c>.</summary>
    public bool FreezeLaserAndWarheads
    {
        get => _freezeLaserAndWarheads;
        set => SetField(ref _freezeLaserAndWarheads, value);
    }

    public void ExecuteAttach()
    {
        DetachInternal();

        foreach (string procName in GameFacts.EmulatorProcessNames)
        {
            Process[] procs = Process.GetProcessesByName(procName);
            foreach (Process proc in procs)
            {
                ProcessMemory? pm = null;
                try
                {
                    pm = ProcessMemory.Open(proc.Id);
                }
                catch
                {
                    pm?.Dispose();
                    continue;
                }

                var source = new ProcessMemorySource(pm);
                var result = GameLocator.Locate(source);
                if (result is not null)
                {
                    _ownedProcess = pm;
                    AttachToLocated(source, result, $"{proc.ProcessName} (PID {proc.Id})");
                    return;
                }

                pm.Dispose();
            }
        }

        ConnectionStatus = "Could not find BWING.EXE in any running DOSBox / DOSBox-X process.";
    }

    /// <summary>Attaches directly to a custom <see cref="IMemorySource"/> (used by <c>FormatCheck</c> tests).</summary>
    public bool AttachToSource(IMemorySource source, string label = "Synthetic DOSBox")
    {
        DetachInternal();
        var result = GameLocator.Locate(source);
        if (result is null)
        {
            ConnectionStatus = $"BWING.EXE DGROUP not found in {label}.";
            return false;
        }

        AttachToLocated(source, result, label);
        return true;
    }

    private void AttachToLocated(IMemorySource source, LocateResult located, string processLabel)
    {
        _source = source;
        _located = located;

        string pilotInfo = string.IsNullOrWhiteSpace(located.ActivePilotName) ? "none" : located.ActivePilotName;
        ConnectionStatus = $"Attached to {processLabel} — BWING.EXE located ({located.ValidatorCount}/4 corroborating tables, Pilot: {pilotInfo}).";
        LocatedSummary = $"DGROUP: 0x{located.DgroupBase:X} | Pilot Buffer: 0x{located.PilotBufferAddress:X}";

        OnPropertyChanged(nameof(IsLocated));
        RaiseCommandsCanExecuteChanged();
        PollTick();
    }

    public void ExecuteDetach()
    {
        DetachInternal();
        ConnectionStatus = "Detached.";
        LocatedSummary = "DGROUP: —";
        ActivePilotName = "—";
        FlightStatusText = "Detached";
        CheatPenaltyStatus = "—";
        HullSummary = "—";
        ShieldsSummary = "—";
        LasersSummary = "—";
        WarheadsSummary = "—";
        LivePilotEditor.BindRecord(null, "Detached from DOSBox", "Attach to DOSBox to edit the live pilot buffer.");
        OnPropertyChanged(nameof(IsLocated));
        RaiseCommandsCanExecuteChanged();
    }

    public void PollTick()
    {
        if (!IsLocated || _source is null || _located is null) return;

        if (!GameLocator.StillValid(_source, _located.DgroupBase))
        {
            ExecuteDetach();
            ConnectionStatus = "BWING.EXE DGROUP anchor no longer present (game exited or changed mode).";
            return;
        }

        // Apply active pins/freezes first
        if (_pinBypassCheatPenalty)
            GameLocator.ClearCheatDisqualifiedFlag(_source, _located.DgroupBase);

        if (_freezeHullAndShields)
        {
            GameLocator.RepairInFlightHullAndSubsystems(_source, _located.DgroupBase);
            GameLocator.WriteInFlightShields(_source, _located.DgroupBase, XWingFormat.MaxShieldCharge, XWingFormat.MaxShieldCharge);
        }

        if (_freezeLaserAndWarheads)
        {
            GameLocator.WriteInFlightLaserCharge(_source, _located.DgroupBase, XWingFormat.MaxLaserBankCharge, XWingFormat.MaxLaserBankCharge);
            GameLocator.WriteInFlightWarheads(_source, _located.DgroupBase, 20, 20);
        }

        // Read current InFlightState
        InFlightState? state = GameLocator.ReadInFlightState(_source, _located.DgroupBase);
        if (state is not null)
        {
            _suppressToggleWrites = true;
            try
            {
                UnlimitedWeapons = state.UnlimitedWeapons;
                Invulnerability = state.Invulnerability;
                NoCollisions = state.NoCollisionsCheatActive;
            }
            finally
            {
                _suppressToggleWrites = false;
            }

            ActivePilotName = string.IsNullOrWhiteSpace(state.ActivePilotName) ? "(None)" : state.ActivePilotName;
            CheatPenaltyStatus = state.CheatDisqualifiedFlag == 0
                ? "0x0000 — Clean (Progress, Promotions & Medals Save Normally)"
                : $"0x{state.CheatDisqualifiedFlag:X4} — Disqualified (Click 'Clear Cheat Penalty' or enable pin!)";

            if (state.IsInFlight)
            {
                FlightStatusText = $"In Flight (Object #{state.PlayerObjectIndex}, Craft Struct DGROUP:0x{state.PlayerCraftOffset:X4})";
                HullSummary = $"{state.HullIntegrityPercent}% (Damage {state.HullDamageTaken} / {state.HullMaxThreshold})";
                ShieldsSummary = $"Front: {state.FrontShields} | Rear: {state.RearShields}";
                LasersSummary = $"Primary: {state.PrimaryLaserCharge}/127 | Secondary: {state.SecondaryLaserCharge}/127";
                WarheadsSummary = $"Launcher 1: {state.WarheadCountPrimary} | Launcher 2: {state.WarheadCountSecondary}";
            }
            else
            {
                FlightStatusText = "On Concourse / Briefing / Debriefing (Not in 3D Flight)";
                HullSummary = "— (In-Flight Only)";
                ShieldsSummary = "— (In-Flight Only)";
                LasersSummary = "— (In-Flight Only)";
                WarheadsSummary = "— (In-Flight Only)";
            }
        }

        // Refresh live pilot buffer at DGROUP - 0x1BBE
        byte[]? pilotBytes = _source.ReadBytes(_located.PilotBufferAddress, XWingFormat.PilotFileSize);
        if (pilotBytes is not null && XWingFormat.LooksLikePilotRecord(pilotBytes))
        {
            string header = $"Live Pilot in RAM: {ActivePilotName} (@ 0x{_located.PilotBufferAddress:X})";
            LivePilotEditor.RefreshInPlace(pilotBytes, header);
        }
    }

    public void ExecuteEnableAllFlightCheats()
    {
        if (!IsLocated || _source is null || _located is null) return;
        UnlimitedWeapons = true;
        Invulnerability = true;
        NoCollisions = true;
        PinBypassCheatPenalty = true;
        GameLocator.ClearCheatDisqualifiedFlag(_source, _located.DgroupBase);
        PollTick();
        ConnectionStatus = "Enabled Invulnerability, Unlimited Weapons, No Collisions, and pinned Cheat Disqualification Flag = 0.";
    }

    public void ExecuteClearCheatPenalty()
    {
        if (!IsLocated || _source is null || _located is null) return;
        if (GameLocator.ClearCheatDisqualifiedFlag(_source, _located.DgroupBase))
        {
            PollTick();
            ConnectionStatus = "Cleared DGROUP:0x0C94 cheat disqualification flag to 0.";
        }
    }

    public void ExecuteRepairAndRechargeCraft()
    {
        if (!IsLocated || _source is null || _located is null) return;
        bool okHull = GameLocator.RepairInFlightHullAndSubsystems(_source, _located.DgroupBase);
        bool okShields = GameLocator.WriteInFlightShields(_source, _located.DgroupBase, XWingFormat.MaxShieldCharge, XWingFormat.MaxShieldCharge);
        bool okLasers = GameLocator.WriteInFlightLaserCharge(_source, _located.DgroupBase, XWingFormat.MaxLaserBankCharge, XWingFormat.MaxLaserBankCharge);
        bool okWarheads = GameLocator.WriteInFlightWarheads(_source, _located.DgroupBase, 20, 20);
        PollTick();

        ConnectionStatus = (okHull && okShields && okLasers && okWarheads)
            ? "Repaired hull & subsystems, set front/rear shields to 200, recharged lasers to 127, and refilled warheads."
            : "Craft repair/recharge requires an active 3D flight mission ([DGROUP:0xBFAE] valid).";
    }

    private bool CommitLivePilotChanges(PilotRecord record)
    {
        if (!IsLocated || _source is null || _located is null)
        {
            LivePilotEditor.StatusMessage = "Cannot write live pilot: not attached to BWING.EXE.";
            return false;
        }

        if (!record.HasDirtyRanges)
        {
            LivePilotEditor.StatusMessage = "No uncommitted changes to write.";
            return true;
        }

        int count = record.HasDirtyRanges ? 1 : 0;
        bool ok = GameLocator.WriteLivePilotDirtyRanges(_source, _located, record);
        LivePilotEditor.StatusMessage = ok
            ? $"Wrote modified pilot fields to live DOSBox memory (0x{_located.PilotBufferAddress:X})."
            : "Refused to write live pilot buffer: DGROUP anchor or pilot record validation failed.";
        if (ok && count > 0)
            PollTick();
        return ok;
    }

    private void DetachInternal()
    {
        _located = null;
        _source = null;
        if (_ownedProcess is not null)
        {
            _ownedProcess.Dispose();
            _ownedProcess = null;
        }
    }

    private void RaiseCommandsCanExecuteChanged()
    {
        DetachCommand.RaiseCanExecuteChanged();
        RefreshNowCommand.RaiseCanExecuteChanged();
        EnableAllFlightCheatsCommand.RaiseCanExecuteChanged();
        ClearCheatPenaltyCommand.RaiseCanExecuteChanged();
        RepairAndRechargeCraftCommand.RaiseCanExecuteChanged();
    }

    public void Dispose() => DetachInternal();
}
