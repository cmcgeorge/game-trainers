using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Windows.Input;
using System.Windows.Threading;
using MortalKombatTrilogyTrainer.Game;
using MortalKombatTrilogyTrainer.Memory;

namespace MortalKombatTrilogyTrainer.ViewModels;

/// <summary>Process picker item for attaching to a running <c>MKTRILW.EXE</c> instance.</summary>
public sealed record ProcessOption(int Id, string Name, string Title)
{
    public string Display => string.IsNullOrWhiteSpace(Title)
        ? $"{Name}  (PID {Id})"
        : $"{Name}  (PID {Id}) — {Title}";
}

/// <summary>
/// Root shell view-model: discovers <c>MKTRILW.EXE</c>, attaches via <see cref="ProcessMemory"/>,
/// runs <see cref="GameLocator"/>, polls the 2,044-byte gameplay window every 150 ms, and re-verifies
/// the primary <c>DGROUP</c> anchor before every write.
/// </summary>
public sealed class MainViewModel : ObservableObject, IMktHost, IDisposable
{
    private ProcessMemory? _memory;
    private IMemorySource? _source;
    private readonly DispatcherTimer _pollTimer;
    private CancellationTokenSource? _locateCts;
    private ProcessOption? _selectedProcess;
    private MktViewModel? _game;
    private bool _isBusy;
    private string _statusText = "Launch Mortal Kombat Trilogy (MKTRILW.EXE), pick its process, and click Attach & Locate.";
    private string _connectionBadge = "Detached";

    public ObservableCollection<ProcessOption> Processes { get; } = [];
    public ReferenceViewModel Reference { get; } = new();

    public ProcessOption? SelectedProcess
    {
        get => _selectedProcess;
        set
        {
            if (SetField(ref _selectedProcess, value))
                RaiseCommands();
        }
    }

    public MktViewModel? Game
    {
        get => _game;
        private set
        {
            if (SetField(ref _game, value))
                OnPropertyChanged(nameof(HasGame));
        }
    }

    public bool HasGame => _game is not null;

    public bool IsAttached => _memory is { IsOpen: true };

    public bool IsBusy
    {
        get => _isBusy;
        private set
        {
            if (SetField(ref _isBusy, value))
                RaiseCommands();
        }
    }

    public string StatusText
    {
        get => _statusText;
        private set => SetField(ref _statusText, value);
    }

    public string ConnectionBadge
    {
        get => _connectionBadge;
        private set => SetField(ref _connectionBadge, value);
    }

    public ICommand RefreshProcessesCommand { get; }
    public ICommand AttachAndLocateCommand { get; }
    public ICommand DetachCommand { get; }

    public MainViewModel()
    {
        RefreshProcessesCommand = new RelayCommand(RefreshProcesses, () => !IsBusy);
        AttachAndLocateCommand = new RelayCommand(() => _ = AttachAndLocateAsync(), () => !IsBusy && SelectedProcess is not null);
        DetachCommand = new RelayCommand(Detach, () => !IsBusy && IsAttached);

        _pollTimer = new DispatcherTimer(DispatcherPriority.Background)
        {
            Interval = TimeSpan.FromMilliseconds(150),
        };
        _pollTimer.Tick += (_, _) => PollLiveGame();

        RefreshProcesses();
    }

    public void RefreshProcesses()
    {
        Processes.Clear();
        Process?[] list;
        try { list = Process.GetProcesses(); }
        catch { return; }

        var candidates = new List<(bool preferred, ProcessOption opt)>();
        foreach (var p in list)
        {
            if (p is null) continue;
            try
            {
                string name = p.ProcessName;
                bool preferred = GameFacts.ProcessHints.Any(n =>
                    name.Contains(n, StringComparison.OrdinalIgnoreCase));

                if (!preferred && string.IsNullOrWhiteSpace(p.MainWindowTitle))
                    continue;

                candidates.Add((preferred, new ProcessOption(p.Id, name, p.MainWindowTitle)));
            }
            catch
            {
                // Protected system process.
            }
            finally
            {
                p.Dispose();
            }
        }

        foreach (var (_, opt) in candidates
            .OrderByDescending(c => c.preferred)
            .ThenBy(c => c.opt.Name, StringComparer.OrdinalIgnoreCase))
        {
            Processes.Add(opt);
        }

        SelectedProcess = Processes.FirstOrDefault(p =>
            GameFacts.ProcessHints.Any(n => p.Name.Contains(n, StringComparison.OrdinalIgnoreCase)))
            ?? Processes.FirstOrDefault();
    }

    private async Task AttachAndLocateAsync()
    {
        if (SelectedProcess is null) return;

        _pollTimer.Stop();
        _memory?.Dispose();
        _memory = null;
        _source = null;
        Game = null;

        try
        {
            _memory = ProcessMemory.Open(SelectedProcess.Id);
            _source = new ProcessMemorySource(_memory);
            OnPropertyChanged(nameof(IsAttached));
            RaiseCommands();
        }
        catch (Exception ex)
        {
            ConnectionBadge = "Attach failed";
            StatusText = $"Could not open {SelectedProcess.Display} — {ex.Message}";
            return;
        }

        var source = _source;
        IsBusy = true;
        ConnectionBadge = $"Scanning PID {SelectedProcess.Id}...";
        StatusText = $"Attached to {SelectedProcess.Display}. Locating MKTRILW.EXE DGROUP data segment...";

        _locateCts?.Cancel();
        _locateCts = new CancellationTokenSource();
        var ct = _locateCts.Token;

        LocateResult result;
        try
        {
            result = await Task.Run(() => GameLocator.Locate(source, ct), ct);
        }
        catch (OperationCanceledException)
        {
            ConnectionBadge = "Cancelled";
            StatusText = "Memory scan cancelled.";
            IsBusy = false;
            return;
        }
        finally
        {
            IsBusy = false;
        }

        if (!result.Found)
        {
            ConnectionBadge = "Not found";
            StatusText = "MKTRILW.EXE DGROUP not found in the selected process. Ensure Mortal Kombat Trilogy is running.";
            return;
        }

        Game = new MktViewModel(this, result);
        ConnectionBadge = $"DGROUP @ 0x{result.DgroupAddress:X8}";
        StatusText = $"Located MKTRILW.EXE ({result.Method}) — {Game.LiveSummary}";
        _pollTimer.Start();
    }

    private void PollLiveGame()
    {
        var game = Game;
        var source = _source;
        if (game is null || source is null) return;

        if (!IsAttached)
        {
            HandleProcessLost("MKTRILW.EXE process exited — detached.");
            return;
        }

        if (!GameLocator.AnchorStillMatches(source, game.DgroupAddress))
        {
            _pollTimer.Stop();
            ConnectionBadge = "Anchor lost";
            StatusText = "MKTRILW.EXE DGROUP anchor no longer matches — game exited. Click Attach & Locate to reconnect.";
            return;
        }

        var live = game.LiveBuffer;
        nuint addr = game.DgroupAddress + (nuint)MktFormat.WindowStart;
        int read = source.Read(addr, live, live.Length);
        if (read != live.Length)
        {
            HandleProcessLost("Lost read access to MKTRILW.EXE — process may have exited.");
            return;
        }

        game.OnPolled();
    }

    private void HandleProcessLost(string message)
    {
        _pollTimer.Stop();
        _memory?.Dispose();
        _memory = null;
        _source = null;
        Game = null;
        ConnectionBadge = "Detached";
        StatusText = message;
        OnPropertyChanged(nameof(IsAttached));
        RaiseCommands();
    }

    public void Detach()
    {
        _locateCts?.Cancel();
        _pollTimer.Stop();
        _memory?.Dispose();
        _memory = null;
        _source = null;
        Game = null;
        ConnectionBadge = "Detached";
        StatusText = "Detached.";
        OnPropertyChanged(nameof(IsAttached));
        RaiseCommands();
    }

    private void RaiseCommands()
    {
        (RefreshProcessesCommand as RelayCommand)?.RaiseCanExecuteChanged();
        (AttachAndLocateCommand as RelayCommand)?.RaiseCanExecuteChanged();
        (DetachCommand as RelayCommand)?.RaiseCanExecuteChanged();
    }

    // --- IMktHost ------------------------------------------------------------

    bool IMktHost.WriteBytes(int dgroupOffset, byte[] data)
    {
        var game = Game;
        if (game is null || _memory is null || _source is null || !IsAttached) return false;
        if (dgroupOffset < MktFormat.WindowStart || dgroupOffset + data.Length > MktFormat.WindowStart + MktFormat.WindowLength) return false;

        if (!GameLocator.AnchorStillMatches(_source, game.DgroupAddress))
        {
            StatusText = "Refused write: MKTRILW.EXE DGROUP anchor no longer matches at the located address.";
            return false;
        }

        nuint addr = game.DgroupAddress + (nuint)dgroupOffset;
        return _memory.Write(addr, data);
    }

    void IMktHost.ReportStatus(string message) => StatusText = message;

    public void Dispose()
    {
        _locateCts?.Cancel();
        _locateCts?.Dispose();
        _pollTimer.Stop();
        _memory?.Dispose();
    }
}
