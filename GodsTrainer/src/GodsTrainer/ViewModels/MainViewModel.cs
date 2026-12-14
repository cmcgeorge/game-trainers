using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Windows.Input;
using System.Windows.Threading;
using GodsTrainer.Game;
using GodsTrainer.Memory;

namespace GodsTrainer.ViewModels;

/// <summary>A selectable target process in the combo box.</summary>
public sealed class ProcessEntry
{
    public int Id { get; }
    public string Name { get; }
    public bool IsEmulator { get; }
    public string Display => $"{Name}  (pid {Id})";

    public ProcessEntry(int id, string name, bool isEmulator)
    {
        Id = id;
        Name = name;
        IsEmulator = isEmulator;
    }
}

/// <summary>
/// Root view-model for <c>Gods Trainer</c>: enumerates DOSBox processes, attaches,
/// runs <see cref="GameLocator"/> to find <c>DGROUP</c>, and polls the 932-byte state window
/// plus the 3 equipped weapon slots.
/// </summary>
public sealed class MainViewModel : ObservableObject, IGodsHost, IDisposable
{
    private ProcessMemory? _mem;
    private IMemorySource? _source;
    private readonly DispatcherTimer _poll;
    private CancellationTokenSource? _scanCts;
    private int _readFailures;

    private const int ReadFailuresBeforeReporting = 5;

    public ObservableCollection<ProcessEntry> Processes { get; } = new();

    public ReferenceViewModel Reference { get; } = new();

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

    public ProcessEntry? SelectedProcess
    {
        get => _selectedProcess;
        set { SetField(ref _selectedProcess, value); RaiseCommands(); }
    }

    private GodsViewModel? _gods;

    public GodsViewModel? Gods
    {
        get => _gods;
        private set { SetField(ref _gods, value); OnPropertyChanged(nameof(HasGods)); }
    }

    public bool HasGods => _gods != null;

    public bool IsAttached => _mem is { IsOpen: true };

    private bool _isScanning;

    public bool IsScanning
    {
        get => _isScanning;
        private set { SetField(ref _isScanning, value); RaiseCommands(); }
    }

    private string _status =
        "Start GODS.EXE (or GAME.EXE) in DOSBox, then pick the DOSBox process and click Attach.";

    public string Status { get => _status; set => SetField(ref _status, value); }

    public ICommand RefreshProcessesCommand { get; }
    public ICommand AttachCommand { get; }
    public ICommand DetachCommand { get; }
    public ICommand LocateCommand { get; }

    public void RefreshProcesses()
    {
        int? previous = SelectedProcess?.Id;
        var list = new List<ProcessEntry>();
        foreach (var p in Process.GetProcesses())
        {
            try
            {
                string name = p.ProcessName;
                bool emu = GameFacts.EmulatorProcessHints.Any(h => name.Contains(h, StringComparison.OrdinalIgnoreCase));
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
            Status = $"Attached to {SelectedProcess.Name} (pid {SelectedProcess.Id}). Locating Gods…";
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
        Gods = null;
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
        Status = "Locating Gods data segment (DGROUP)…";
        _scanCts?.Cancel();
        _scanCts = new CancellationTokenSource();

        var ct = _scanCts.Token;
        try
        {
            var found = await Task.Run(() => GameLocator.Locate(source, ct), ct);
            if (mem != _mem) return;

            if (!found.Found)
            {
                Gods = null;
                Status = "Gods (GAME.EXE) was not found in that process. Make sure the game is running in DOSBox, then click Locate game.";
                return;
            }

            Gods = new GodsViewModel(this, found);
            Status = $"Located DGROUP at 0x{(ulong)found.DgroupAddress:X} — {found.Method}.";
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
        var gods = Gods;
        if (source == null || gods == null) return;

        if (!GameLocator.AnchorStillMatches(source, gods.DgroupAddress))
        {
            if (++_readFailures == ReadFailuresBeforeReporting)
                Status = "Lost Gods — the game may have exited or reloaded. Click Locate game.";
            return;
        }

        int read = source.Read(gods.DgroupAddress + (nuint)GodsFormat.WindowStart, gods.LiveBuffer, GodsFormat.WindowLength);
        if (read == GodsFormat.WindowLength && GodsFormat.LooksLikeLiveState(gods.LiveBuffer))
        {
            _readFailures = 0;
            var wSlots = GameLocator.ReadWeaponSlots(source, gods.DgroupAddress);
            gods.UpdateLiveWeaponSlots(wSlots);
            gods.OnPolled();
            return;
        }

        if (++_readFailures == ReadFailuresBeforeReporting)
            Status = "Lost Gods state window — click Locate game.";
    }

    bool IGodsHost.WriteBytes(int dgroupOffset, byte[] bytes)
    {
        var gods = Gods;
        if (_mem == null || _source == null || gods == null) return false;
        if (!GameLocator.AnchorStillMatches(_source, gods.DgroupAddress)) return false;
        return _mem.Write(gods.DgroupAddress + (nuint)dgroupOffset, bytes);
    }

    void IGodsHost.ReportStatus(string message) => Status = message;

    private void RaiseCommands()
    {
        (AttachCommand as RelayCommand)?.RaiseCanExecuteChanged();
        (DetachCommand as RelayCommand)?.RaiseCanExecuteChanged();
        (LocateCommand as RelayCommand)?.RaiseCanExecuteChanged();
    }

    public void Dispose()
    {
        _poll.Stop();
        _scanCts?.Cancel();
        _mem?.Dispose();
    }
}
