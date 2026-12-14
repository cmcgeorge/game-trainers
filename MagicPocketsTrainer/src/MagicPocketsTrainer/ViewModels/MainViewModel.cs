using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Windows.Input;
using System.Windows.Threading;
using MagicPocketsTrainer.Game;
using MagicPocketsTrainer.Memory;

namespace MagicPocketsTrainer.ViewModels;

/// <summary>A selectable target process in the combo box.</summary>
public sealed class ProcessEntry
{
    /// <summary>Process ID.</summary>
    public int Id { get; }

    /// <summary>Process name.</summary>
    public string Name { get; }

    /// <summary>True when the process name matches a known DOS emulator.</summary>
    public bool IsEmulator { get; }

    /// <summary>Formatted display string.</summary>
    public string Display => $"{Name}  (pid {Id})";

    /// <summary>Builds a process entry.</summary>
    public ProcessEntry(int id, string name, bool isEmulator)
    {
        Id = id;
        Name = name;
        IsEmulator = isEmulator;
    }
}

/// <summary>
/// Root view-model for <c>Magic Pockets Trainer</c>: enumerates DOSBox processes, attaches,
/// runs <see cref="GameLocator"/> to find <c>DGROUP</c>, and polls the 153-byte state window.
/// </summary>
public sealed class MainViewModel : ObservableObject, IPocketsHost, IDisposable
{
    private ProcessMemory? _mem;
    private IMemorySource? _source;
    private readonly DispatcherTimer _poll;
    private CancellationTokenSource? _scanCts;
    private int _readFailures;

    private const int ReadFailuresBeforeReporting = 5;

    /// <summary>Available processes to attach to.</summary>
    public ObservableCollection<ProcessEntry> Processes { get; } = new();

    /// <summary>Static reference tables for the Reference tab.</summary>
    public ReferenceViewModel Reference { get; } = new();

    /// <summary>Initializes the view-model and populates the process list.</summary>
    public MainViewModel()
    {
        RefreshProcessesCommand = new RelayCommand(RefreshProcesses);
        AttachCommand = new RelayCommand(Attach, () => SelectedProcess != null && !IsAttached && !IsScanning);
        DetachCommand = new RelayCommand(Detach, () => IsAttached);
        LocateCommand = new RelayCommand(() => Locate(), () => IsAttached && !IsScanning);

        _poll = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(250) };
        _poll.Tick += (_, _) => PollTick();

        RefreshProcesses();
        TryAutoAttach();
    }

    private void TryAutoAttach()
    {
        if (!IsAttached && SelectedProcess?.IsEmulator == true) Attach();
    }

    private ProcessEntry? _selectedProcess;

    /// <summary>Currently selected process.</summary>
    public ProcessEntry? SelectedProcess
    {
        get => _selectedProcess;
        set { SetField(ref _selectedProcess, value); RaiseCommands(); }
    }

    private PocketsViewModel? _pockets;

    /// <summary>Located game view-model, or null when not located.</summary>
    public PocketsViewModel? Pockets
    {
        get => _pockets;
        private set { SetField(ref _pockets, value); OnPropertyChanged(nameof(HasPockets)); }
    }

    /// <summary>True once <c>DGROUP</c> has been located.</summary>
    public bool HasPockets => _pockets != null;

    /// <summary>True while attached to a process.</summary>
    public bool IsAttached => _mem is { IsOpen: true };

    private bool _isScanning;

    /// <summary>True while an auto-locate scan is running.</summary>
    public bool IsScanning
    {
        get => _isScanning;
        private set { SetField(ref _isScanning, value); RaiseCommands(); }
    }

    private string _status =
        "Start POCKETS.EXE in DOSBox, then pick the DOSBox process and click Attach.";

    /// <summary>Status bar text.</summary>
    public string Status { get => _status; set => SetField(ref _status, value); }

    /// <summary>Refreshes the process list.</summary>
    public ICommand RefreshProcessesCommand { get; }

    /// <summary>Attaches to the selected process and runs <see cref="GameLocator"/>.</summary>
    public ICommand AttachCommand { get; }

    /// <summary>Detaches from the current process.</summary>
    public ICommand DetachCommand { get; }

    /// <summary>Re-runs <see cref="GameLocator"/>.</summary>
    public ICommand LocateCommand { get; }

    /// <summary>Re-enumerates running processes, floating DOSBox instances to the top.</summary>
    public void RefreshProcesses()
    {
        int? previous = SelectedProcess?.Id;
        var list = new List<ProcessEntry>();
        foreach (var p in Process.GetProcesses())
        {
            try
            {
                string name = p.ProcessName;
                bool emu = GameFacts.EmulatorHints.Any(h => name.Contains(h, StringComparison.OrdinalIgnoreCase));
                list.Add(new ProcessEntry(p.Id, name, emu));
            }
            catch
            {
            }
            finally
            {
                p.Dispose();
            }
        }

        Processes.Clear();
        foreach (var e in list.OrderByDescending(e => e.IsEmulator)
                              .ThenBy(e => e.Name, StringComparer.OrdinalIgnoreCase))
            Processes.Add(e);

        SelectedProcess = Processes.FirstOrDefault(e => e.Id == previous)
                          ?? Processes.FirstOrDefault(e => e.IsEmulator)
                          ?? Processes.FirstOrDefault();
    }

    private void Attach()
    {
        if (SelectedProcess == null || IsScanning) return;
        try
        {
            _mem?.Dispose();
            _mem = ProcessMemory.Open(SelectedProcess.Id);
            _source = new ProcessMemorySource(_mem);
            _readFailures = 0;
            OnPropertyChanged(nameof(IsAttached));
            RaiseCommands();
            _poll.Start();
            Status = $"Attached to {SelectedProcess.Name} (pid {SelectedProcess.Id}). Locating Magic Pockets…";
            Locate();
        }
        catch (Exception ex)
        {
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
        Pockets = null;
        _readFailures = 0;
        IsScanning = false;
        OnPropertyChanged(nameof(IsAttached));
        RaiseCommands();
        Status = "Detached.";
    }

    private async void Locate()
    {
        var mem = _mem;
        var source = _source;
        if (mem == null || source == null || IsScanning) return;

        IsScanning = true;
        Status = "Locating Magic Pockets data segment (DGROUP)…";
        _scanCts?.Cancel();
        _scanCts = new CancellationTokenSource();

        var ct = _scanCts.Token;
        try
        {
            var found = await Task.Run(() => GameLocator.Locate(source, ct), ct);
            if (mem != _mem) return;

            if (!found.Found)
            {
                Pockets = null;
                Status = found.AnchorsMatchedButStateDidNot
                    ? $"Found Magic Pockets anchors at 0x{(ulong)found.RejectedAddress:X}, but its state window " +
                      "failed validation — start a stage and click Locate game."
                    : "Magic Pockets was not found in that process. Make sure POCKETS.EXE is running in DOSBox, " +
                      "then click Locate game.";
                return;
            }

            Pockets = new PocketsViewModel(this, found);
            Status = $"Located DGROUP at 0x{(ulong)found.DgroupAddress:X} — {found.Method} " +
                     $"({found.ValidatorsMatched}/{PocketsFormat.Validators.Length} validators matched).";
        }
        catch (OperationCanceledException)
        {
            if (mem == _mem) Status = "Locate cancelled.";
        }
        catch (Exception ex)
        {
            if (mem == _mem) Status = "Locate error: " + ex.Message;
        }
        finally
        {
            if (mem == _mem)
            {
                IsScanning = false;
                RaiseCommands();
            }
        }
    }

    private void PollTick()
    {
        var source = _source;
        var pockets = Pockets;
        if (source == null || pockets == null) return;

        if (GameLocator.Reread(source, pockets.DgroupAddress, pockets.LiveBuffer))
        {
            _readFailures = 0;
            pockets.OnPolled();
            return;
        }

        if (++_readFailures == ReadFailuresBeforeReporting)
            Status = "Lost Magic Pockets — the game may have exited or reloaded. Click Locate game.";
    }

    bool IPocketsHost.WriteBytes(int dgroupOffset, byte[] bytes)
    {
        var pockets = Pockets;
        if (_mem == null || _source == null || pockets == null) return false;
        if (!GameLocator.AnchorStillMatches(_source, pockets.DgroupAddress)) return false;
        return _mem.Write(pockets.DgroupAddress + (nuint)dgroupOffset, bytes);
    }

    void IPocketsHost.ReportStatus(string message) => Status = message;

    private void RaiseCommands()
    {
        (AttachCommand as RelayCommand)?.RaiseCanExecuteChanged();
        (DetachCommand as RelayCommand)?.RaiseCanExecuteChanged();
        (LocateCommand as RelayCommand)?.RaiseCanExecuteChanged();
    }

    /// <inheritdoc/>
    public void Dispose()
    {
        _poll.Stop();
        _scanCts?.Cancel();
        _mem?.Dispose();
    }
}
