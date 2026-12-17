using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Windows.Input;
using System.Windows.Threading;
using YuGiOhEarlyDaysCollectionTrainer.Game;
using YuGiOhEarlyDaysCollectionTrainer.Memory;

namespace YuGiOhEarlyDaysCollectionTrainer.ViewModels;

/// <summary>Process picker item.</summary>
public sealed record ProcessOption(int Id, string Name, string Title)
{
    public string Display => string.IsNullOrWhiteSpace(Title)
        ? $"{Name}  (PID {Id})"
        : $"{Name}  (PID {Id}) — {Title}";
}

/// <summary>
/// Root shell view-model: attaches to the collection, locates its emulator, and polls.
///
/// <para>Unlike the repository's single-program targets, a locate here stops being true without the process
/// going away: the player can quit to the selector and start a different title, at which point the whole
/// emulator object is freed and rebuilt. So every poll re-walks the chain
/// (<see cref="EmulatorLocator.StillValid"/>), a failed walk re-locates automatically, and every write asks
/// <see cref="WriteBlockReason"/> first — which re-walks the chain again and checks for a netplay
/// session.</para>
/// </summary>
public sealed class MainViewModel : ObservableObject, IGameHost, IDisposable
{
    private ProcessMemory? _memory;
    private IMemorySource? _source;
    private LiveGuestBus? _bus;
    private EmulatorSession? _session;
    private GameProfile? _profile;
    private readonly DispatcherTimer _pollTimer;
    private CancellationTokenSource? _locateCts;
    private ProcessOption? _selectedProcess;
    private bool _isBusy;
    private bool _readOnly;
    private bool _relocating;
    private bool _foundBySweep;
    private DateTime _nextQuietLocate = DateTime.MinValue;
    private string _statusText = "Launch Yu-Gi-Oh! Early Days Collection, start one of its games, pick the process and click Attach & Locate.";
    private string _connectionBadge = "Detached";
    private string _gameTitle = "No game located";
    private string _gameDetail = "";
    private string _buildNote = "";

    public MainViewModel()
    {
        Game = new GameViewModel(this);
        Cards = new CardsViewModel(this);
        Scanner = new ScannerViewModel(this, DefaultPinFile());

        RefreshProcessesCommand = new RelayCommand(RefreshProcesses, () => !IsBusy);
        AttachAndLocateCommand = new RelayCommand(() => _ = AttachAndLocateAsync(), () => !IsBusy && SelectedProcess is not null);
        RelocateCommand = new RelayCommand(() => _ = LocateAsync(announce: true), () => !IsBusy && IsAttached);
        DetachCommand = new RelayCommand(Detach, () => !IsBusy && IsAttached);

        _pollTimer = new DispatcherTimer(DispatcherPriority.Background) { Interval = TimeSpan.FromMilliseconds(250) };
        _pollTimer.Tick += (_, _) => Poll();

        RefreshProcesses();
    }

    public ObservableCollection<ProcessOption> Processes { get; } = [];
    public GameViewModel Game { get; }
    public CardsViewModel Cards { get; }
    public ScannerViewModel Scanner { get; }
    public ReferenceViewModel Reference { get; } = new();

    public ICommand RefreshProcessesCommand { get; }
    public ICommand AttachAndLocateCommand { get; }
    public ICommand RelocateCommand { get; }
    public ICommand DetachCommand { get; }

    public static string DefaultPinFile() => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "GameTrainers", "YuGiOhEarlyDaysCollectionTrainer", "pins.json");

    public ProcessOption? SelectedProcess
    {
        get => _selectedProcess;
        set
        {
            if (SetField(ref _selectedProcess, value)) RaiseCommands();
        }
    }

    /// <summary>True when the selected process is the collection itself rather than some other window.</summary>
    public bool SelectedIsGame => _selectedProcess is { } p
        && GameFacts.ProcessHints.Any(h => p.Name.Contains(h, StringComparison.OrdinalIgnoreCase));

    public bool IsAttached => _memory is { IsOpen: true };

    public bool IsLocated => _session is not null;

    public bool IsBusy
    {
        get => _isBusy;
        private set
        {
            if (SetField(ref _isBusy, value)) RaiseCommands();
        }
    }

    /// <summary>When set, the trainer reads and displays but refuses every write.</summary>
    public bool ReadOnly
    {
        get => _readOnly;
        set => SetField(ref _readOnly, value);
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

    public string GameTitle
    {
        get => _gameTitle;
        private set => SetField(ref _gameTitle, value);
    }

    public string GameDetail
    {
        get => _gameDetail;
        private set => SetField(ref _gameDetail, value);
    }

    public string BuildNote
    {
        get => _buildNote;
        private set => SetField(ref _buildNote, value);
    }

    // ---- IGameHost ---------------------------------------------------------------------------

    public IGuestBus? Bus => _bus;

    public EmulatorSession? Session => _session;

    public GameProfile? Profile => _profile;

    public string? WriteBlockReason
    {
        get
        {
            var source = _source;
            var session = _session;
            if (source is null || session is null || !IsAttached) return "no game is located.";
            if (_readOnly) return "read-only mode is on.";
            if (session.Online || EmulatorLocator.OnlineSessionActive(source))
                return "an online session is running, and the trainer never writes during netplay.";
            if (!EmulatorLocator.StillValid(source, session))
                return "the game changed since it was located — it is being located again.";
            return null;
        }
    }

    public void ReportStatus(string message) => StatusText = message;

    // ---- Attach / locate -----------------------------------------------------------------------

    public void RefreshProcesses()
    {
        Processes.Clear();
        Process[] list;
        try { list = Process.GetProcesses(); }
        catch { return; }

        var candidates = new List<(bool preferred, ProcessOption opt)>();
        foreach (var p in list)
        {
            try
            {
                string name = p.ProcessName;
                bool preferred = GameFacts.ProcessHints.Any(h => name.Contains(h, StringComparison.OrdinalIgnoreCase));
                if (!preferred && string.IsNullOrWhiteSpace(p.MainWindowTitle)) continue;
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

        foreach (var (_, opt) in candidates.OrderByDescending(c => c.preferred).ThenBy(c => c.opt.Name, StringComparer.OrdinalIgnoreCase))
            Processes.Add(opt);

        SelectedProcess = Processes.FirstOrDefault(p =>
            GameFacts.ProcessHints.Any(h => p.Name.Contains(h, StringComparison.OrdinalIgnoreCase))) ?? Processes.FirstOrDefault();
    }

    private async Task AttachAndLocateAsync()
    {
        if (SelectedProcess is null) return;
        DropSession();
        _memory?.Dispose();
        _memory = null;
        _source = null;

        try
        {
            nuint moduleBase = 0;
            uint moduleSize = 0;
            try
            {
                using var process = Process.GetProcessById(SelectedProcess.Id);
                if (process.MainModule is { } module)
                {
                    moduleBase = (nuint)(nint)module.BaseAddress;
                    moduleSize = (uint)module.ModuleMemorySize;
                }
            }
            catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or InvalidOperationException)
            {
                // Without the module base the engine-global chain is skipped and the structural sweep runs instead.
            }

            _memory = ProcessMemory.Open(SelectedProcess.Id);
            _source = new ProcessMemorySource(_memory, moduleBase, moduleSize);
            BuildNote = DescribeBuild(_source);
            OnPropertyChanged(nameof(IsAttached));
            RaiseCommands();
        }
        catch (Exception ex)
        {
            ConnectionBadge = "Attach failed";
            StatusText = $"Could not open {SelectedProcess.Display} — {ex.Message}";
            return;
        }

        await LocateAsync(announce: true);
        _pollTimer.Start();
    }

    /// <summary>Compares the mapped image's PE header with the build the RVAs were recovered from.</summary>
    private static string DescribeBuild(IMemorySource source)
    {
        if (source.ModuleBase == 0) return "Module base unavailable — using the structural sweep only.";
        if (!source.TryReadUInt32(source.ModuleBase + 0x3C, out uint lfanew) || lfanew > 0x1000
            || !source.TryReadUInt32(source.ModuleBase + lfanew + 8, out uint stamp))
            return "The module's PE header could not be read.";
        return stamp == GameFacts.KnownTimeDateStamp
            ? $"Recognised build (PE timestamp 0x{stamp:X8})."
            : $"Unrecognised build (PE timestamp 0x{stamp:X8}, expected 0x{GameFacts.KnownTimeDateStamp:X8}): the engine globals may have moved, so everything is validated structurally before use.";
    }

    private async Task LocateAsync(bool announce)
    {
        var source = _source;
        if (source is null || _relocating) return;

        _relocating = true;
        IsBusy = true;
        if (announce) ConnectionBadge = "Locating…";

        _locateCts?.Cancel();
        _locateCts = new CancellationTokenSource();
        var ct = _locateCts.Token;

        LocateResult result;
        try
        {
            // A background re-locate only repeats the expensive sweep if that is how the game was found.
            bool sweep = announce || _foundBySweep;
            result = await Task.Run(() => EmulatorLocator.Locate(source, ct, sweep), ct);
        }
        catch (OperationCanceledException)
        {
            return;
        }
        finally
        {
            IsBusy = false;
            _relocating = false;
        }

        if (!ReferenceEquals(source, _source)) return;      // detached while the locate ran

        if (!result.Found)
        {
            DropSession();
            string badge = result.Status == LocateStatus.NoGameLoaded ? "No game loaded" : "Not found";
            if (announce || ConnectionBadge != badge)
            {
                ConnectionBadge = badge;
                StatusText = result.Detail;
            }
            return;
        }

        _foundBySweep = result.Session!.DocumentGlobal == 0;
        AdoptSession(source, result.Session);
    }

    private void AdoptSession(IMemorySource source, EmulatorSession session)
    {
        _session = session;
        _bus = new LiveGuestBus(source, session, () => WriteBlockReason);
        _profile = session.Rom is null ? null : ProfileBook.Find(session.Rom);

        GameTitle = session.Rom?.Display ?? $"Unknown ROM \"{session.RomId}\"";
        GameDetail = $"{session.RomId}  ·  {(session.Kind == EmulatorKind.SameBoy ? "SameBoy" : "mGBA")}  ·  cartridge \"{session.CartridgeTitle}\""
            + (session.Kind == EmulatorKind.SameBoy ? $"  ·  {session.RamSize / 1024} KiB work RAM" : "");
        GameDetail += $"  ·  found via {session.Method}";
        ConnectionBadge = session.Online ? "ONLINE — read only" : "Located";
        StatusText = session.Online
            ? $"{GameTitle}: an online session is running. The trainer shows values but will not write."
            : _profile is null
                ? $"{GameTitle} located, but no layout is known for it — the Scanner and Pinned tabs still work."
                : $"{GameTitle} located ({session.Method}).";

        OnPropertyChanged(nameof(IsLocated));
        Game.OnSessionChanged();
        Cards.OnSessionChanged();
        Scanner.OnSessionChanged();
    }

    private void DropSession()
    {
        if (_session is null && _bus is null) return;
        _session = null;
        _bus = null;
        _profile = null;
        GameTitle = "No game located";
        GameDetail = "";
        OnPropertyChanged(nameof(IsLocated));
        Game.OnSessionChanged();
        Cards.OnSessionChanged();
        Scanner.OnSessionChanged();
    }

    private void Poll()
    {
        var source = _source;
        if (source is null) return;

        if (!IsAttached || !ProcessAlive())
        {
            _pollTimer.Stop();
            DropSession();
            _memory?.Dispose();
            _memory = null;
            _source = null;
            ConnectionBadge = "Detached";
            StatusText = "The game process exited — detached.";
            OnPropertyChanged(nameof(IsAttached));
            RaiseCommands();
            return;
        }

        var session = _session;
        if (session is null || !EmulatorLocator.StillValid(source, session))
        {
            // Either nothing was loaded last time or the player changed games: look again, quietly.
            if (session is not null)
            {
                DropSession();
                ConnectionBadge = "Game changed";
                StatusText = "The located game is gone (quit to the selector, or a different title was started). Looking for the new one…";
            }
            if (!_relocating && DateTime.UtcNow >= _nextQuietLocate)
            {
                _nextQuietLocate = DateTime.UtcNow + TimeSpan.FromSeconds(_foundBySweep ? 5 : 1);
                _ = LocateAsync(announce: false);
            }
            return;
        }

        Game.OnPolled();
        Scanner.OnPolled();
    }

    private bool ProcessAlive()
    {
        if (_memory is null) return false;
        try
        {
            using var p = Process.GetProcessById(_memory.ProcessId);
            return !p.HasExited;
        }
        catch (ArgumentException)
        {
            return false;
        }
        catch (InvalidOperationException)
        {
            return false;
        }
    }

    public void Detach()
    {
        _locateCts?.Cancel();
        _pollTimer.Stop();
        DropSession();
        _memory?.Dispose();
        _memory = null;
        _source = null;
        BuildNote = "";
        ConnectionBadge = "Detached";
        StatusText = "Detached.";
        OnPropertyChanged(nameof(IsAttached));
        RaiseCommands();
    }

    private void RaiseCommands()
    {
        (RefreshProcessesCommand as RelayCommand)?.RaiseCanExecuteChanged();
        (AttachAndLocateCommand as RelayCommand)?.RaiseCanExecuteChanged();
        (RelocateCommand as RelayCommand)?.RaiseCanExecuteChanged();
        (DetachCommand as RelayCommand)?.RaiseCanExecuteChanged();
    }

    public void Dispose()
    {
        _locateCts?.Cancel();
        _locateCts?.Dispose();
        _pollTimer.Stop();
        Scanner.SavePins();
        _memory?.Dispose();
    }
}
