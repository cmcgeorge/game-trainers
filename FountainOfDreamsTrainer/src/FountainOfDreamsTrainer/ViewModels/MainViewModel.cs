using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Windows.Input;
using System.Windows.Threading;
using FountainOfDreamsTrainer.Game;
using FountainOfDreamsTrainer.Memory;

namespace FountainOfDreamsTrainer.ViewModels;

/// <summary>A selectable target process.</summary>
public sealed class ProcessEntry
{
    public int Id { get; }
    public string Name { get; }
    public bool IsEmulator { get; }
    public string Display => $"{Name}  (pid {Id})";

    public ProcessEntry(int id, string name, bool isEmulator)
    {
        Id = id; Name = name; IsEmulator = isEmulator;
    }
}

/// <summary>
/// Root view-model: process attach/scan, the located party list and party money, the freeze poll
/// loop, and the party-wide quick actions.
///
/// <para>Every write — a record field or the party money — re-validates the located addresses
/// immediately before it is committed (<see cref="GameLocator.StillValid"/> /
/// <see cref="GameLocator.CanWriteMember"/>). The poll loop does the same check each tick: when the
/// anchor stops matching the trainer goes stale and writes nothing until a re-scan, and when the
/// roster's membership changes (a recruit, a stored member, a new marching order) it re-reads the
/// party from the same addresses, so a fourth or fifth member appears without a re-scan.</para>
/// </summary>
public sealed class MainViewModel : ObservableObject, ICharacterHost, IDisposable
{
    private ProcessMemory? _mem;
    private IMemorySource? _source;
    private readonly DispatcherTimer _poll;
    private CancellationTokenSource? _scanCts;
    private LocatedParty? _party;
    private string _membershipKey = "";
    private bool _stale;

    public ObservableCollection<ProcessEntry> Processes { get; } = new();
    public ObservableCollection<CharacterViewModel> Party { get; } = new();

    public ReferenceViewModel Reference { get; } = new();
    public MapsViewModel Maps { get; } = new();
    public CluebookViewModel Cluebook { get; } = new();

    private ProcessEntry? _selectedProcess;
    public ProcessEntry? SelectedProcess
    {
        get => _selectedProcess;
        set { SetField(ref _selectedProcess, value); RaiseCommands(); }
    }

    private CharacterViewModel? _selectedCharacter;
    public CharacterViewModel? SelectedCharacter
    {
        get => _selectedCharacter;
        set => SetField(ref _selectedCharacter, value);
    }

    public bool IsAttached => _mem is { IsOpen: true };

    private bool _isScanning;
    public bool IsScanning
    {
        get => _isScanning;
        set { SetField(ref _isScanning, value); RaiseCommands(); }
    }

    private string _status = "Launch Fountain of Dreams in DOSBox, then pick the process and Attach.";
    public string Status { get => _status; set => SetField(ref _status, value); }

    /// <summary>True when a party is located and its addresses still validate, so edits are written.</summary>
    public bool CanEdit => _party != null && !_stale && IsAttached;

    // --- party money (KEH.EXE DS:0xBEF8) ----------------------------------------
    private long _partyMoney;
    private long _partyMoneyLive;

    /// <summary>
    /// The party's money — the one pool the game shows ("Cash: $%lu") and spends. Editable; clamped
    /// to 0..<see cref="PartyLayout.MaxPartyMoney"/>, the game's own ceiling. Refreshed from the game
    /// on locate and after an action, not every tick, so a value being typed is never overwritten.
    /// </summary>
    public long PartyMoney
    {
        get => _partyMoney;
        set
        {
            long v = Math.Clamp(value, 0, PartyLayout.MaxPartyMoney);
            if (WriteMoney(v))
            {
                _partyMoney = v;
                if (FreezeMoney) _frozenMoney = v;
            }
            OnPropertyChanged();
        }
    }

    /// <summary>The party money as last read by the poll loop.</summary>
    public string PartyMoneyLive => _party == null ? "" : $"In game: ${_partyMoneyLive:N0}";

    private bool _freezeMoney;
    private long _frozenMoney;

    /// <summary>Holds the party money at the value it had when the freeze was switched on (or was last edited).</summary>
    public bool FreezeMoney
    {
        get => _freezeMoney;
        set
        {
            if (value && _party == null) { OnPropertyChanged(); return; }
            if (SetField(ref _freezeMoney, value))
            {
                if (value) _frozenMoney = _partyMoneyLive;
                Status = value ? $"Party money frozen at ${_frozenMoney:N0}." : "Money freeze OFF.";
            }
        }
    }

    // --- party-wide freeze toggles ------------------------------------------
    private bool _freezeHealth;
    public bool FreezeHealth
    {
        get => _freezeHealth;
        set
        {
            if (SetField(ref _freezeHealth, value))
            {
                foreach (var c in Party) c.FreezeHealth = value;
                Status = value ? "Health (CON) frozen for the party." : "Health freeze OFF.";
            }
        }
    }

    // --- commands ------------------------------------------------------------
    public ICommand RefreshProcessesCommand { get; }
    public ICommand AttachCommand { get; }
    public ICommand DetachCommand { get; }
    public ICommand ScanCommand { get; }
    public ICommand HealPartyCommand { get; }
    public ICommand MaxAttributesPartyCommand { get; }
    public ICommand MaxMoneyPartyCommand { get; }
    public ICommand MaxEverythingPartyCommand { get; }

    public MainViewModel()
    {
        RefreshProcessesCommand = new RelayCommand(_ => RefreshProcesses());
        AttachCommand = new RelayCommand(_ => Attach(), _ => SelectedProcess != null && !IsAttached);
        DetachCommand = new RelayCommand(_ => Detach(), _ => IsAttached);
        ScanCommand = new RelayCommand(_ => Scan(), _ => IsAttached && !IsScanning);
        HealPartyCommand = new RelayCommand(_ => HealParty(), _ => Party.Count > 0);
        MaxAttributesPartyCommand = new RelayCommand(_ => ForEachParty(c => c.MaxAttributes()), _ => Party.Count > 0);
        MaxMoneyPartyCommand = new RelayCommand(_ => MaxMoney(), _ => CanEdit);
        MaxEverythingPartyCommand = new RelayCommand(_ => { ForEachParty(c => c.MaxEverything()); MaxMoney(); }, _ => Party.Count > 0);

        _poll = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(600) };
        _poll.Tick += (_, _) => PollTick();

        RefreshProcesses();
        TryAutoAttach();
    }

    /// <summary>On startup, attach automatically when the pre-selected process looks like a game emulator, so a running game is picked up without a manual click. Stays a no-op (just the populated process list) when nothing emulator-looking is running, rather than attaching to some unrelated process and scanning it fruitlessly.</summary>
    private void TryAutoAttach()
    {
        if (!IsAttached && SelectedProcess?.IsEmulator == true) Attach();
    }

    // --- process management --------------------------------------------------
    public void RefreshProcesses()
    {
        var previous = SelectedProcess?.Id;
        Processes.Clear();
        var list = new List<ProcessEntry>();
        foreach (var p in Process.GetProcesses())
        {
            try
            {
                string name = p.ProcessName;
                bool emu = GameFacts.EmulatorHints.Any(h => name.Contains(h, StringComparison.OrdinalIgnoreCase));
                list.Add(new ProcessEntry(p.Id, name, emu));
            }
            catch { }
            finally { p.Dispose(); }
        }
        foreach (var e in list.OrderByDescending(e => e.IsEmulator)
                     .ThenBy(e => e.Name, StringComparer.OrdinalIgnoreCase))
            Processes.Add(e);

        SelectedProcess = Processes.FirstOrDefault(e => e.Id == previous)
                          ?? Processes.FirstOrDefault(e => e.IsEmulator)
                          ?? Processes.FirstOrDefault();
    }

    private void Attach()
    {
        if (SelectedProcess == null) return;
        try
        {
            _mem = ProcessMemory.Open(SelectedProcess.Id);
            _source = new ProcessMemorySource(_mem);
            OnPropertyChanged(nameof(IsAttached));
            RaiseCommands();
            _poll.Start();
            Status = $"Attached to {SelectedProcess.Name} (pid {SelectedProcess.Id}). Scanning for the party…";
            Scan();
        }
        catch (Exception ex)
        {
            _poll.Stop();
            _source = null;
            _mem?.Dispose();
            _mem = null;
            OnPropertyChanged(nameof(IsAttached));
            RaiseCommands();
            Status = "Attach failed: " + ex.Message;
        }
    }

    private void Detach()
    {
        _poll.Stop();
        _scanCts?.Cancel();
        _mem?.Dispose();
        _mem = null;
        _source = null;
        ClearParty();
        _freezeHealth = false; OnPropertyChanged(nameof(FreezeHealth));
        OnPropertyChanged(nameof(IsAttached));
        RaiseCommands();
        Status = "Detached.";
    }

    private void ClearParty()
    {
        _party = null;
        _membershipKey = "";
        _stale = false;
        Party.Clear();
        SelectedCharacter = null;
        _freezeMoney = false; OnPropertyChanged(nameof(FreezeMoney));
        _partyMoney = _partyMoneyLive = 0;
        OnPropertyChanged(nameof(PartyMoney));
        OnPropertyChanged(nameof(PartyMoneyLive));
        OnPropertyChanged(nameof(CanEdit));
    }

    // --- scanning ------------------------------------------------------------
    private int _scanGen;

    private async void Scan()
    {
        if (_source == null) return;
        _scanCts?.Cancel();
        _scanCts?.Dispose();
        _scanCts = new CancellationTokenSource();
        var ct = _scanCts.Token;
        int gen = ++_scanGen;
        IsScanning = true;
        Status = "Scanning memory for Fountain of Dreams' data group…";
        var source = _source;
        try
        {
            var result = await Task.Run(() => GameLocator.Locate(source, ct), ct);
            if (source != _source || gen != _scanGen) return;
            ClearParty();
            if (result.Party != null) LoadParty(result.Party);
            Status = result.Message;
        }
        catch (OperationCanceledException) { if (gen == _scanGen && IsAttached) Status = "Scan cancelled."; }
        catch (Exception ex) { if (gen == _scanGen) Status = "Scan error: " + ex.Message; }
        finally { if (gen == _scanGen) { IsScanning = false; RaiseCommands(); } }
    }

    /// <summary>Shows <paramref name="party"/>'s members, keeping the selection on the same person where possible.</summary>
    private void LoadParty(LocatedParty party)
    {
        var keep = SelectedCharacter is { } sel ? (sel.Slot, sel.PersonId) : ((int, int)?)null;
        _party = party;
        _stale = false;
        Party.Clear();
        foreach (var lc in party.Members)
            Party.Add(new CharacterViewModel(this, lc));
        SelectedCharacter = Party.FirstOrDefault(c => keep != null && c.Slot == keep.Value.Item1 && c.PersonId == keep.Value.Item2)
                            ?? Party.FirstOrDefault();
        if (FreezeHealth) foreach (var c in Party) c.FreezeHealth = true;
        var snap = _source == null ? null : GameLocator.ReadSnapshot(_source, party);
        _membershipKey = snap?.MembershipKey ?? "";
        _partyMoney = _partyMoneyLive = snap?.Money ?? party.PartyMoney;
        OnPropertyChanged(nameof(PartyMoney));
        OnPropertyChanged(nameof(PartyMoneyLive));
        OnPropertyChanged(nameof(CanEdit));
        RaiseCommands();
    }

    /// <summary>Stops all writes until the party is found again.</summary>
    private void MarkStale(string reason)
    {
        Status = reason;
        if (_stale) return;
        _stale = true;
        OnPropertyChanged(nameof(CanEdit));
        RaiseCommands();
    }

    // --- party money -----------------------------------------------------------
    /// <summary>Writes the party money, after re-checking the located addresses.</summary>
    private bool WriteMoney(long value)
    {
        if (_mem is not { IsOpen: true } || _source == null || _party == null || _stale) return false;
        if (!GameLocator.StillValid(_source, _party))
        {
            MarkStale("Write refused: the game's data no longer validates (did it exit or reload?). Re-scan.");
            return false;
        }
        bool ok = _mem.Write(_party.PartyMoneyAddress, PartyLayout.EncodeMoney(value));
        if (ok) { _partyMoneyLive = value; OnPropertyChanged(nameof(PartyMoneyLive)); }
        else Status = "Writing the party money failed.";
        return ok;
    }

    /// <summary>Sets the party money to the game's own ceiling.</summary>
    public void MaxMoney()
    {
        if (!WriteMoney(PartyLayout.MaxPartyMoney)) return;
        _partyMoney = PartyLayout.MaxPartyMoney;
        if (FreezeMoney) _frozenMoney = _partyMoney;
        OnPropertyChanged(nameof(PartyMoney));
        Status = $"Party money set to ${PartyLayout.MaxPartyMoney:N0}.";
    }

    // --- party-wide actions --------------------------------------------------
    private void ForEachParty(Action<CharacterViewModel> action)
    {
        foreach (var c in Party) action(c);
        Status = "Applied to the whole party.";
    }

    public void HealParty()
    {
        foreach (var c in Party) c.FullHeal();
        Status = "Party healed.";
    }

    // --- poll loop -----------------------------------------------------------
    private readonly byte[] _pollBuf = new byte[CharacterFormat.RecordSize];

    private void PollTick()
    {
        if (_source == null || _party == null || IsScanning) return;

        if (!GameLocator.StillValid(_source, _party))
        {
            MarkStale(_party.Method == LocateMethod.DataGroup
                ? "Fountain of Dreams' data group is no longer where it was (the game exited or restarted). Edits are paused; Re-scan."
                : "The roster found by the structural fallback no longer validates. Edits are paused; Re-scan.");
            return;
        }
        if (_stale)
        {
            _stale = false;
            OnPropertyChanged(nameof(CanEdit));
            RaiseCommands();
            Status = "The party's data validates again; edits resumed.";
        }

        var snap = GameLocator.ReadSnapshot(_source, _party);
        if (snap == null) return;

        if (snap.MembershipKey != _membershipKey)
        {
            // Someone joined, was stored, or the marching order changed: re-read from the same
            // addresses (no sweep) so a fourth or fifth member shows up on its own.
            // If the roster does not validate yet (mid-copy), leave the key alone and try again
            // next tick; nothing is written or frozen meanwhile.
            var again = GameLocator.Refresh(_source, _party);
            if (again == null)
            {
                const string unsettled = "The roster is changing in the game; waiting for it to settle.";
                if (Status != unsettled) Status = unsettled;
                return;
            }
            LoadParty(again);
            Status = $"The party changed in the game; now {again.Members.Count} member(s).";
            return;
        }

        foreach (var c in Party)
        {
            snap.CopySlot(c.Slot, _pollBuf);
            c.RefreshLiveSummary(_pollBuf);
            c.ApplyFreeze();
        }

        _partyMoneyLive = snap.Money;
        if (FreezeMoney && _partyMoneyLive != _frozenMoney) WriteMoney(_frozenMoney);
        OnPropertyChanged(nameof(PartyMoneyLive));
    }

    // --- ICharacterHost ------------------------------------------------------
    bool ICharacterHost.IsAttached => _mem is { IsOpen: true } && _party != null && !_stale;

    bool ICharacterHost.WriteBytes(LocatedCharacter target, byte[] source, int offset, int length)
    {
        if (_mem is not { IsOpen: true } || _source == null || _party == null || _stale) return false;
        if (!GameLocator.CanWriteMember(_source, _party, target))
        {
            if (!GameLocator.StillValid(_source, _party))
                MarkStale("Write refused: the game's data no longer validates (did it exit or reload?). Re-scan.");
            else
                Status = $"Write refused: roster slot {target.Slot + 1} no longer holds {target.Record.Name}. The party list will refresh.";
            return false;
        }
        bool ok = _mem.WriteRange(target.Address, source, offset, length);
        if (!ok) Status = "A write to the game failed.";
        return ok;
    }

    private void RaiseCommands()
    {
        (AttachCommand as RelayCommand)?.RaiseCanExecuteChanged();
        (DetachCommand as RelayCommand)?.RaiseCanExecuteChanged();
        (ScanCommand as RelayCommand)?.RaiseCanExecuteChanged();
        (HealPartyCommand as RelayCommand)?.RaiseCanExecuteChanged();
        (MaxAttributesPartyCommand as RelayCommand)?.RaiseCanExecuteChanged();
        (MaxMoneyPartyCommand as RelayCommand)?.RaiseCanExecuteChanged();
        (MaxEverythingPartyCommand as RelayCommand)?.RaiseCanExecuteChanged();
    }

    public void Dispose()
    {
        _poll.Stop();
        _scanCts?.Cancel();
        _scanCts?.Dispose();
        _mem?.Dispose();
    }
}
