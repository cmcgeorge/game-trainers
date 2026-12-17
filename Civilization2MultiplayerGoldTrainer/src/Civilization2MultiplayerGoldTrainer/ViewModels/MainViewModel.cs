using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Windows.Input;
using System.Windows.Threading;
using Civilization2MultiplayerGoldTrainer.Game;
using Civilization2MultiplayerGoldTrainer.Memory;

namespace Civilization2MultiplayerGoldTrainer.ViewModels;

/// <summary>A selectable target process.</summary>
public sealed class ProcessEntry
{
    public int Id { get; }
    public string Name { get; }

    /// <summary>How well this process's name matches the game.</summary>
    public ProcessMatch Match { get; }

    public bool IsLikelyTarget => Match != ProcessMatch.None;

    public string Display => Match == ProcessMatch.Exact
        ? $"{Name}  (pid {Id})  ← the game"
        : $"{Name}  (pid {Id})";

    public ProcessEntry(int id, string name, ProcessMatch match)
    {
        Id = id; Name = name; Match = match;
    }
}

/// <summary>
/// Root view-model. It opens one game at a time — a running <c>civ2.exe</c>, or a save file — behind a
/// single <see cref="GameEditor"/>, and every tab works on whichever is open.
///
/// <para>That is possible because Civilization II writes its in-memory structures to disk verbatim: a
/// civilization record, a city, a unit are the same bytes in a save as in the process. So there is no
/// "save editor" beside a "trainer" here, only one editor with two backings; the things that differ are
/// the ones that need a clock — freezes and holds exist only while a game is running.</para>
/// </summary>
public sealed class MainViewModel : ObservableObject, IGameHost, IDisposable
{
    private readonly DispatcherTimer _poll;

    private ProcessMemory? _mem;
    private ProcessMemorySource? _source;
    private GameLocator? _locator;
    private Civ2Location? _location;
    private SaveFile? _save;
    private GameEditor? _editor;
    private int _targetPid;
    private string _targetName = "";

    private RuleSet _rules = RuleSet.Default;
    private ChoiceLists _choices = new(RuleSet.Default);
    private int _humanCiv;
    private bool _multiplayer;
    private bool _stale;
    private bool _suspendRefresh;
    private long _gameFingerprint;
    private int _idleTicks;

    /// <summary>How many polls pass between quiet re-locate attempts while attached with nothing located.</summary>
    private const int RelocateEveryTicks = 4;

    private readonly string[] _civNames = new string[GameFacts.MaxCivs];
    private readonly string[] _cityNames = new string[GameFacts.MaxCities];

    public ObservableCollection<ProcessEntry> Processes { get; } = new();
    public ObservableCollection<CivRowViewModel> Civs { get; } = new();
    public ObservableCollection<CityRowViewModel> Cities { get; } = new();
    public ObservableCollection<UnitRowViewModel> Units { get; } = new();

    /// <summary>Advances of the civilization selected on the Civilizations tab.</summary>
    public ObservableCollection<TechRowViewModel> Techs { get; } = new();

    /// <summary>Buildings of the city selected on the Cities tab.</summary>
    public ObservableCollection<ImprovementRowViewModel> CityBuildings { get; } = new();

    /// <summary>The 28 wonders, relative to the city selected on the Cities tab.</summary>
    public ObservableCollection<WonderRowViewModel> Wonders { get; } = new();

    public ObservableCollection<UnitTypeInfo> ReferenceUnits { get; } = new();
    public ObservableCollection<ImprovementInfo> ReferenceImprovements { get; } = new();
    public ObservableCollection<TechRowReference> ReferenceTechs { get; } = new();

    /// <summary>Picks a save file to open; null cancels. Replaceable so the harness can drive it.</summary>
    public Func<string?> PickSaveFile { get; set; } = DefaultPickSaveFile;

    /// <summary>Asks a yes/no question. Replaceable so the harness can drive it.</summary>
    public Func<string, bool> Confirm { get; set; } = DefaultConfirm;

    // --- selection -------------------------------------------------------------------------------

    private ProcessEntry? _selectedProcess;
    public ProcessEntry? SelectedProcess
    {
        get => _selectedProcess;
        set { SetField(ref _selectedProcess, value); RaiseCommands(); }
    }

    private CivRowViewModel? _selectedCiv;
    /// <summary>The civilization whose advances the tick-box list shows.</summary>
    public CivRowViewModel? SelectedCiv
    {
        get => _selectedCiv;
        set
        {
            if (!SetField(ref _selectedCiv, value)) return;
            RebuildTechs();
            OnPropertyChanged(nameof(TechsHeading));
            RaiseCommands();
        }
    }

    private CityRowViewModel? _selectedCity;
    /// <summary>The city whose buildings and wonders the tick-box lists show.</summary>
    public CityRowViewModel? SelectedCity
    {
        get => _selectedCity;
        set
        {
            if (!SetField(ref _selectedCity, value)) return;
            RebuildCityDetail();
            OnPropertyChanged(nameof(CityHeading));
            RaiseCommands();
        }
    }

    public string TechsHeading => _selectedCiv == null
        ? "Advances — select a civilization above"
        : $"Advances of the {_selectedCiv.Name}";

    public string CityHeading => _selectedCity == null
        ? "Select a city above to edit its buildings and wonders"
        : $"{_selectedCity.Name}";

    private bool _mineOnly = true;
    /// <summary>Filters the city and unit grids to the human player's own. On by default.</summary>
    public bool MineOnly
    {
        get => _mineOnly;
        set { if (SetField(ref _mineOnly, value)) RefreshRows(force: true); }
    }

    // --- state the window shows ------------------------------------------------------------------

    public bool IsAttached => _mem is { IsOpen: true };
    public bool IsLive => _editor?.Image.IsLive == true;
    public bool IsOpen => _editor != null;
    public bool IsSaveOpen => _save != null;

    private string _sessionSummary = "";
    /// <summary>What is open, whose turn it is and when, shown under the toolbar.</summary>
    public string SessionSummary { get => _sessionSummary; private set => SetField(ref _sessionSummary, value); }

    private string _status = "Start Civilization II, begin or load a game, then click Attach — or open a saved game " +
                             "with Open save file. The trainer finds the game state by itself.";
    public string Status { get => _status; set => SetField(ref _status, value); }

    private string _worldInfo = "";
    /// <summary>The header facts shown on the World tab.</summary>
    public string WorldInfo { get => _worldInfo; private set => SetField(ref _worldInfo, value); }

    private string _cheatMarker = "";
    /// <summary>Whether the game's own cheat-mode marker is set.</summary>
    public string CheatMarker { get => _cheatMarker; private set => SetField(ref _cheatMarker, value); }

    private string _rulesSource = "Names and numbers below are " + RuleSet.Default.Source + ".";
    public string RulesSource { get => _rulesSource; private set => SetField(ref _rulesSource, value); }

    /// <summary>The "How it works" text on the Reference tab.</summary>
    public string Notes => GameNotes.Text;

    private int _maxTreasuryAmount = GameFacts.MaxTreasury;
    /// <summary>
    /// How much gold the treasury buttons write. An amount the game cannot keep is refused rather than
    /// clamped, so the box never shows a number the button would not actually write.
    /// </summary>
    public int MaxTreasuryAmount
    {
        get => _maxTreasuryAmount;
        set
        {
            if (value < 0 || value > GameFacts.MaxTreasury)
            {
                Status = $"{value:N0} is outside 0–{GameFacts.MaxTreasury:N0}, the range the game keeps — still {_maxTreasuryAmount:N0}.";
                OnPropertyChanged();
                return;
            }
            SetField(ref _maxTreasuryAmount, value);
        }
    }

    // --- standing writes (live games only) -------------------------------------------------------

    private bool _holdMyUnitMoves;
    /// <summary>Re-zeroes spent movement on every one of your units, every poll.</summary>
    public bool HoldMyUnitMoves
    {
        get => _holdMyUnitMoves;
        set => SetStanding(ref _holdMyUnitMoves, value,
            "Holding your units' spent movement at zero. A unit that has just moved gets its move back within half a second; " +
            "select it again in the game (W cycles units) to keep going.",
            "Movement hold off — your units spend movement normally again.");
    }

    private bool _holdMyUnitHealth;
    /// <summary>Re-zeroes damage on every one of your units, every poll.</summary>
    public bool HoldMyUnitHealth
    {
        get => _holdMyUnitHealth;
        set => SetStanding(ref _holdMyUnitHealth, value,
            "Healing your units every poll. This repairs a unit between battles; it cannot save one that loses a battle, " +
            "because the game resolves a whole battle before the trainer gets another look.",
            "Health hold off — your units keep the damage they take.");
    }

    private bool _completeProduction;
    /// <summary>Keeps every one of your cities' shield boxes at the cost of what it is building.</summary>
    public bool CompleteProduction
    {
        get => _completeProduction;
        set => SetStanding(ref _completeProduction, value,
            "Keeping your cities' shield boxes full: each city finishes whatever it is building at every end of turn.",
            "Production hold off — your cities build at their normal rate again.");
    }

    private void SetStanding(ref bool field, bool value, string on, string off, [System.Runtime.CompilerServices.CallerMemberName] string? name = null)
    {
        if (value == field) return;
        if (value && (!IsLive || !WritesAllowed))
        {
            Status = IsLive ? BlockedReason() : "Holds need a running game — a save file has no turn to hold anything against.";
            OnPropertyChanged(name);
            return;
        }
        field = value;
        OnPropertyChanged(name);
        if (value) ApplyStandingWrites();
        Status = value ? on : off;
    }

    private void ApplyStandingWrites()
    {
        if (!IsLive || !WritesAllowed) return;
        foreach (var c in Civs) c.ApplyFreeze();
        if (_holdMyUnitMoves) foreach (var u in Units) if (u.IsMine) u.RestoreMoves(quiet: true);
        if (_holdMyUnitHealth) foreach (var u in Units) if (u.IsMine) u.Heal(quiet: true);
        if (_completeProduction) foreach (var c in Cities) if (c.IsMine) c.FillShields(quiet: true);
    }

    private bool _revealMap;
    /// <summary>The game's own reveal-map switch.</summary>
    public bool RevealMap
    {
        get => _revealMap;
        set
        {
            if (value == _revealMap) return;
            if (_editor is not { } editor || !WritesAllowed) { Status = BlockedReason(); OnPropertyChanged(); return; }
            if (!editor.SetRevealMap(value)) { Status = "The reveal switch could not be written."; OnPropertyChanged(); return; }
            _revealMap = value;
            OnPropertyChanged();
            Status = value
                ? "Reveal map on. The game draws the whole world the next time it redraws the map — scroll the view, " +
                  "or press C to centre, to see it. Nothing is marked explored: switch it off and the fog is back."
                : "Reveal map off. The game goes back to drawing only what you have explored at its next redraw.";
        }
    }

    // --- commands --------------------------------------------------------------------------------

    public ICommand RefreshProcessesCommand { get; }
    public ICommand AttachCommand { get; }
    public ICommand DetachCommand { get; }
    public ICommand AutoLocateCommand { get; }
    public ICommand OpenSaveCommand { get; }
    public ICommand WriteSaveCommand { get; }
    public ICommand CloseSaveCommand { get; }
    public ICommand MaxTreasuryCommand { get; }
    public ICommand FinishResearchCommand { get; }
    public ICommand MaxAllCommand { get; }
    public ICommand GrantAllTechsCommand { get; }
    public ICommand FillShieldsCommand { get; }
    public ICommand FillFoodCommand { get; }
    public ICommand AddBuildingsCommand { get; }
    public ICommand HealAllCommand { get; }
    public ICommand RestoreMovesCommand { get; }
    public ICommand VeteranAllCommand { get; }
    public ICommand ExploreMapCommand { get; }
    public ICommand ClearCheatMarkerCommand { get; }

    public MainViewModel() : this(autoAttach: true) { }

    /// <param name="autoAttach">False in the harness, which must not attach to a game that happens to be running.</param>
    public MainViewModel(bool autoAttach)
    {
        RefreshProcessesCommand = new RelayCommand(_ => RefreshProcesses());
        AttachCommand = new RelayCommand(_ => Attach(), _ => SelectedProcess != null && !IsAttached);
        DetachCommand = new RelayCommand(_ => Detach(), _ => IsAttached);
        AutoLocateCommand = new RelayCommand(_ => Locate(), _ => IsAttached);
        OpenSaveCommand = new RelayCommand(_ => OpenSave());
        WriteSaveCommand = new RelayCommand(_ => WriteSave(), _ => IsSaveOpen);
        CloseSaveCommand = new RelayCommand(_ => CloseSave(), _ => IsSaveOpen);
        MaxTreasuryCommand = new RelayCommand(_ => ForHuman(c => c.MaxTreasury(MaxTreasuryAmount), "treasury set"), _ => IsOpen);
        FinishResearchCommand = new RelayCommand(_ => ForHuman(c => c.FinishResearch(), "research banked"), _ => IsOpen);
        MaxAllCommand = new RelayCommand(_ => MaxAll(), _ => IsOpen);
        GrantAllTechsCommand = new RelayCommand(_ => GrantAllTechs(), _ => IsOpen && SelectedCiv != null);
        FillShieldsCommand = new RelayCommand(_ => FillShields(), _ => IsOpen);
        FillFoodCommand = new RelayCommand(_ => FillFood(), _ => IsOpen);
        AddBuildingsCommand = new RelayCommand(_ => AddBuildings(), _ => IsOpen && SelectedCity != null);
        HealAllCommand = new RelayCommand(_ => ForMyUnits(u => u.Heal(), "healed"), _ => IsOpen);
        RestoreMovesCommand = new RelayCommand(_ => ForMyUnits(u => u.RestoreMoves(), "given their movement back"), _ => IsOpen);
        VeteranAllCommand = new RelayCommand(_ => ForMyUnits(u => u.MakeVeteran(), "made veterans"), _ => IsOpen);
        ExploreMapCommand = new RelayCommand(_ => ExploreMap(), _ => IsOpen);
        ClearCheatMarkerCommand = new RelayCommand(_ => ClearCheatMarker(), _ => IsOpen);

        _poll = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(GameFacts.PollIntervalMs) };
        _poll.Tick += (_, _) => PollTick();

        AdoptRules(RuleSet.Default);
        RefreshProcesses();
        if (autoAttach && SelectedProcess?.Match == ProcessMatch.Exact) Attach();
    }

    // --- process management ----------------------------------------------------------------------

    public void RefreshProcesses()
    {
        int? previous = SelectedProcess?.Id;
        int self = Environment.ProcessId;

        Processes.Clear();
        var list = new List<ProcessEntry>();
        foreach (var p in Process.GetProcesses())
        {
            try
            {
                if (!ProcessPicker.IsSelectable(p.Id, self)) continue;
                string name = p.ProcessName;
                list.Add(new ProcessEntry(p.Id, name, ProcessPicker.Rank(name)));
            }
            catch (Exception ex) when (ex is InvalidOperationException or System.ComponentModel.Win32Exception)
            {
                /* exited or inaccessible between enumeration and query */
            }
            finally { p.Dispose(); }
        }

        foreach (var e in ProcessPicker.Order(list, e => e.Match, e => e.Name))
            Processes.Add(e);

        SelectedProcess = ProcessPicker.ChooseDefault(Processes, e => e.Match, e => e.Id, previous)
                          ?? Processes.FirstOrDefault(e => e.Id == previous);

        if (SelectedProcess == null && !IsOpen)
            Status = $"{GameFacts.ProcessName}.exe is not running. Start Civilization II, begin or load a game, " +
                     "then click Refresh list — or use Open save file to edit a saved game.";
    }

    private void Attach()
    {
        if (SelectedProcess == null) return;
        if (!CloseSaveForSwitch()) return;
        try
        {
            using var proc = Process.GetProcessById(SelectedProcess.Id);
            var module = proc.MainModule;
            if (module == null)
            {
                Status = "Could not read the target's main module — try running the trainer as administrator.";
                return;
            }

            _mem = ProcessMemory.Open(SelectedProcess.Id);
            _targetPid = SelectedProcess.Id;
            _targetName = SelectedProcess.Name;
            _source = new ProcessMemorySource(_mem, (nuint)(long)module.BaseAddress, module.ModuleMemorySize);
            _locator = new GameLocator(_source);

            OnPropertyChanged(nameof(IsAttached));
            RaiseCommands();
            _poll.Start();

            Status = $"Attached to {_targetName} (pid {_targetPid}) — locating…";
            Locate();
        }
        catch (Exception ex)
        {
            Teardown();
            Status = "Attach failed: " + ex.Message;
        }
    }

    private void Detach()
    {
        Teardown();
        Status = "Detached. The game keeps running; nothing was left patched or held.";
    }

    /// <summary>Returns the shell to its empty state. Safe to call from any partially-open state.</summary>
    private void Teardown()
    {
        // Standing instructions to keep writing must not survive into the next thing that is opened.
        foreach (var c in Civs) c.Release();
        if (_holdMyUnitMoves) { _holdMyUnitMoves = false; OnPropertyChanged(nameof(HoldMyUnitMoves)); }
        if (_holdMyUnitHealth) { _holdMyUnitHealth = false; OnPropertyChanged(nameof(HoldMyUnitHealth)); }
        if (_completeProduction) { _completeProduction = false; OnPropertyChanged(nameof(CompleteProduction)); }

        _poll.Stop();
        _mem?.Dispose();
        _mem = null;
        _source = null;
        _locator = null;
        _location = null;
        _save = null;
        _editor = null;
        _targetPid = 0;
        _targetName = "";
        _multiplayer = false;
        _stale = false;
        _suspendRefresh = false;
        _gameFingerprint = 0;
        ClearRows();
        AdoptRules(RuleSet.Default);
        SessionSummary = "";
        WorldInfo = "";
        CheatMarker = "";
        if (_revealMap) { _revealMap = false; OnPropertyChanged(nameof(RevealMap)); }
        RaiseOpenState();
    }

    private void ClearRows()
    {
        SelectedCiv = null;
        SelectedCity = null;
        Civs.Clear();
        Cities.Clear();
        Units.Clear();
        Techs.Clear();
        CityBuildings.Clear();
        Wonders.Clear();
    }

    private void RaiseOpenState()
    {
        OnPropertyChanged(nameof(IsAttached));
        OnPropertyChanged(nameof(IsLive));
        OnPropertyChanged(nameof(IsOpen));
        OnPropertyChanged(nameof(IsSaveOpen));
        RaiseCommands();
    }

    // --- locate ----------------------------------------------------------------------------------

    private void Locate()
    {
        if (_source == null || _locator == null) return;
        Civ2Location? loc;
        try { loc = _locator.Locate(); }
        catch (Exception ex) { Status = "Auto-locate error: " + ex.Message; return; }

        if (loc == null)
        {
            _location = null;
            _editor = null;
            _stale = false;
            ClearRows();
            SessionSummary = "";
            RaiseOpenState();
            Status = _locator.LastError;
            return;
        }

        _location = loc;
        _stale = false;
        var image = new LiveGameImage(_source, loc) { WriteGate = () => WritesAllowed };
        _editor = new GameEditor(image);
        AdoptRules(RuleSet.FromMemory(_source, loc));
        _gameFingerprint = GameFingerprint();
        ClearRows();
        RefreshRows(force: true);
        RaiseOpenState();

        string build = loc.IsKnownBuild
            ? GameFacts.KnownBuildName
            : $"an unrecognised build (PE timestamp 0x{loc.Pe.TimeDateStamp:X8}) — check a value against the game before trusting the rest";
        string chain = loc.Chain == LocateChain.StaticGlobals
            ? "static offsets"
            : "a structural scan of the game's own data";
        Status = $"Located via {chain}. Playing the {CivName(_humanCiv)}; rules read from {_rules.Source}. Build: {build}." +
                 (_multiplayer ? "  " + BlockedReason() : "");
    }

    /// <summary>
    /// A cheap identity for "which game is loaded": the map's seed and size, the human's civ, and the
    /// two rule tables. When it changes, a different game or scenario has been loaded behind the
    /// trainer's back and the rules have to be read again.
    /// </summary>
    private long GameFingerprint()
    {
        if (_source == null || _location is not { } loc) return 0;
        var hash = new HashCode();
        hash.AddBytes(_source.Read(loc.MapHeader, Civ2Layout.MapHeaderSize));
        hash.AddBytes(_source.Read(loc.UnitTypes, GameFacts.UnitTypeCount * Civ2Layout.UnitTypeSize));
        hash.AddBytes(_source.Read(loc.Improvements, GameFacts.ImprovementCount * Civ2Layout.ImprovementSize));
        byte[] human = _source.Read(loc.Header + (nuint)Civ2Layout.HdrHumanCiv, 1);
        hash.AddBytes(human);
        return hash.ToHashCode();
    }

    private void AdoptRules(RuleSet rules)
    {
        _rules = rules;
        _choices = new ChoiceLists(rules);
        RulesSource = "Names and numbers below are " + rules.Source + ".";

        ReferenceUnits.Clear();
        foreach (var u in rules.UnitTypes) ReferenceUnits.Add(u);
        ReferenceImprovements.Clear();
        foreach (var i in rules.Improvements) if (i.Id > 0) ReferenceImprovements.Add(i);
        ReferenceTechs.Clear();
        foreach (var t in rules.Techs)
            if (t.IsResearchable)
                ReferenceTechs.Add(new TechRowReference(t.Id, t.Name, PrereqName(rules, t.Prereq1), PrereqName(rules, t.Prereq2), t.Epoch));
    }

    private static string PrereqName(RuleSet rules, int id) => id >= 0 ? rules.TechName(id) : "";

    // --- save files ------------------------------------------------------------------------------

    private void OpenSave()
    {
        string? path = PickSaveFile();
        if (path == null) return;
        OpenSaveFile(path);
    }

    /// <summary>Opens a save file for editing, replacing whatever was open.</summary>
    public bool OpenSaveFile(string path)
    {
        if (!CloseSaveForSwitch()) return false;

        var save = SaveFile.Load(path, out string error);
        if (save == null)
        {
            Status = error;
            return false;
        }

        if (IsAttached) Teardown();
        _save = save;
        _editor = new GameEditor(save);

        // A scenario keeps its own RULES.TXT beside its files; the main game's sits in the game folder,
        // which is also where ordinary saves are written. Either way "beside the save" is the right file.
        RuleSet rules = RuleSet.Default;
        string rulesPath = Path.Combine(Path.GetDirectoryName(Path.GetFullPath(path)) ?? "", "RULES.TXT");
        if (File.Exists(rulesPath))
        {
            try
            {
                rules = RuleSet.FromRulesText(File.ReadAllText(rulesPath, System.Text.Encoding.Latin1), "RULES.TXT beside the save file")
                        ?? RuleSet.Default;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { /* fall back to the stock rules */ }
        }
        AdoptRules(rules);

        ClearRows();
        RefreshRows(force: true);
        RaiseOpenState();
        _poll.Start();
        Status = $"Opened {Path.GetFileName(path)}: {save.UnitSlots} unit slots, {save.CitySlots} cities, map {save.Width2 / 2}×{save.Height}. " +
                 $"Rules from {_rules.Source}. Edits stay in memory until you click Write save file; the first write keeps " +
                 $"the original as {Path.GetFileName(SaveFile.BackupPathFor(path))}.";
        return true;
    }

    private void WriteSave()
    {
        if (_save == null) return;
        try
        {
            bool hadBackup = File.Exists(SaveFile.BackupPathFor(_save.Path));
            _save.Save();
            UpdateSummary();
            Status = $"Wrote {Path.GetFileName(_save.Path)}." +
                     (hadBackup ? "" : $" The original is kept as {Path.GetFileName(SaveFile.BackupPathFor(_save.Path))}.") +
                     " Load it from the game's Load a Game menu.";
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException)
        {
            Status = "The save file could not be written: " + ex.Message;
        }
    }

    private void CloseSave()
    {
        if (_save == null || !CloseSaveForSwitch()) return;
        Status = "Save file closed.";
    }

    /// <summary>Closes an open save file, asking first if it has unwritten edits. False means the user kept it.</summary>
    private bool CloseSaveForSwitch()
    {
        if (_save == null) return true;
        if (_save.IsDirty && !Confirm($"{Path.GetFileName(_save.Path)} has edits that have not been written to disk. Discard them?"))
            return false;
        Teardown();
        return true;
    }

    private static string? DefaultPickSaveFile()
    {
        var dialog = new Microsoft.Win32.OpenFileDialog
        {
            Title = "Open a Civilization II saved game",
            Filter = "Civilization II games (*.sav;*.scn)|*.sav;*.scn|All files (*.*)|*.*",
            CheckFileExists = true,
        };
        return dialog.ShowDialog() == true ? dialog.FileName : null;
    }

    private static bool DefaultConfirm(string question) =>
        System.Windows.MessageBox.Show(question, GameFacts.GameTitle + " — Trainer", System.Windows.MessageBoxButton.YesNo,
                                       System.Windows.MessageBoxImage.Question) == System.Windows.MessageBoxResult.Yes;

    // --- refresh ---------------------------------------------------------------------------------

    /// <summary>Refreshes every row now. The poll does this by itself; the harness has no message pump to run it.</summary>
    internal void RefreshNow() => RefreshRows(force: true);

    /// <summary>
    /// Pauses row refreshes while a grid cell is open for editing; without it the poll pushes the game's
    /// current value into the open text box and wipes out what the user has typed. Holds keep running.
    /// </summary>
    public void SetEditing(bool editing) => _suspendRefresh = editing;

    /// <summary>
    /// Brings every row up to date with the game. Rows are rebuilt only when the set of living cities
    /// or units has changed; otherwise each row takes its new values in place, so selection and scroll
    /// position survive the poll.
    /// </summary>
    private void RefreshRows(bool force = false)
    {
        if (_editor is not { } editor) return;
        if (_suspendRefresh && !force) return;

        byte[] header = editor.Header();
        var map = editor.Map();
        if (!Civ2Layout.ValidateHeader(header) || map is not { } size) return;

        _humanCiv = header[Civ2Layout.HdrHumanCiv];
        _multiplayer = editor.Image.IsLive && Civ2Layout.HumanCount(header) > 1;
        int unitSlots = Civ2Layout.U16(header, Civ2Layout.HdrUnitCount);
        int citySlots = Civ2Layout.U16(header, Civ2Layout.HdrCityCount);

        byte[] civs = editor.Image.Read(GameRegion.Civs, 0, GameFacts.MaxCivs * Civ2Layout.CivSize);
        byte[] names = editor.Image.Read(GameRegion.Names, 0, GameFacts.MaxCivs * Civ2Layout.NameRecordSize);
        byte[] cities = editor.Image.Read(GameRegion.Cities, 0, citySlots * Civ2Layout.CitySize);
        byte[] units = editor.Image.Read(GameRegion.Units, 0, unitSlots * Civ2Layout.UnitSize);
        if (civs.Length != GameFacts.MaxCivs * Civ2Layout.CivSize) return;

        // Names first: rows ask the host for them while they refresh.
        for (int c = 0; c < GameFacts.MaxCivs; c++) _civNames[c] = ResolveCivName(c, civs, names);

        var liveCities = new List<int>();
        var cityCounts = new int[GameFacts.MaxCivs];
        Array.Fill(_cityNames, "");
        for (int s = 0; s < citySlots && (s + 1) * Civ2Layout.CitySize <= cities.Length; s++)
        {
            var rec = cities.AsSpan(s * Civ2Layout.CitySize, Civ2Layout.CitySize);
            if (!Civ2Layout.IsLiveCity(rec, size.Width2, size.Height)) continue;
            _cityNames[s] = Civ2Layout.Text(rec.Slice(Civ2Layout.CityName, Civ2Layout.CityNameLength));
            cityCounts[rec[Civ2Layout.CityOwner]]++;
            if (!_mineOnly || rec[Civ2Layout.CityOwner] == _humanCiv) liveCities.Add(s);
        }

        var liveUnits = new List<int>();
        var unitCounts = new int[GameFacts.MaxCivs];
        for (int s = 0; s < unitSlots && (s + 1) * Civ2Layout.UnitSize <= units.Length; s++)
        {
            var rec = units.AsSpan(s * Civ2Layout.UnitSize, Civ2Layout.UnitSize);
            if (!Civ2Layout.IsLiveUnit(rec, size.Width2, size.Height)) continue;
            unitCounts[rec[Civ2Layout.UnitOwner]]++;
            if (!_mineOnly || rec[Civ2Layout.UnitOwner] == _humanCiv) liveUnits.Add(s);
        }

        // Civilizations: the living playable civs, in slot order.
        var liveCivs = new List<int>();
        for (int c = 1; c < GameFacts.MaxCivs; c++)
            if ((header[Civ2Layout.HdrCivsAlive] & (1 << c)) != 0) liveCivs.Add(c);
        if (!liveCivs.SequenceEqual(Civs.Select(r => r.Civ)))
        {
            int? keep = _selectedCiv?.Civ;
            Civs.Clear();
            foreach (int c in liveCivs) Civs.Add(new CivRowViewModel(this, c));
            SelectedCiv = Civs.FirstOrDefault(r => r.Civ == keep) ?? Civs.FirstOrDefault(r => r.Civ == _humanCiv);
        }
        foreach (var row in Civs)
            row.Refresh(civs.AsSpan(row.Civ * Civ2Layout.CivSize, Civ2Layout.CivLiveLength), _civNames[row.Civ],
                        row.Civ == _humanCiv, cityCounts[row.Civ], unitCounts[row.Civ]);

        if (!liveCities.SequenceEqual(Cities.Select(r => r.Slot)))
        {
            int? keep = _selectedCity?.Slot;
            Cities.Clear();
            foreach (int s in liveCities) Cities.Add(new CityRowViewModel(this, s));
            SelectedCity = Cities.FirstOrDefault(r => r.Slot == keep);
        }
        foreach (var row in Cities) row.Refresh(cities.AsSpan(row.Slot * Civ2Layout.CitySize, Civ2Layout.CitySize));

        if (!liveUnits.SequenceEqual(Units.Select(r => r.Slot)))
        {
            Units.Clear();
            foreach (int s in liveUnits) Units.Add(new UnitRowViewModel(this, s));
        }
        foreach (var row in Units) row.Refresh(units.AsSpan(row.Slot * Civ2Layout.UnitSize, Civ2Layout.UnitSize));

        if (_selectedCiv != null)
        {
            var rec = civs.AsSpan(_selectedCiv.Civ * Civ2Layout.CivSize, Civ2Layout.CivLiveLength);
            foreach (var t in Techs) t.Refresh(rec);
        }
        if (_selectedCity != null && (_selectedCity.Slot + 1) * Civ2Layout.CitySize <= cities.Length)
        {
            var rec = cities.AsSpan(_selectedCity.Slot * Civ2Layout.CitySize, Civ2Layout.CitySize);
            foreach (var b in CityBuildings) b.Refresh(rec);
            foreach (var w in Wonders) w.Refresh(header);
        }

        bool reveal = header[Civ2Layout.HdrRevealMap] != 0;
        if (reveal != _revealMap) { _revealMap = reveal; OnPropertyChanged(nameof(RevealMap)); }

        bool cheated = (header[Civ2Layout.HdrCheatUsedByte] & Civ2Layout.HdrCheatUsedBit) != 0;
        bool cheatMenu = (header[Civ2Layout.HdrCheatMenuByte] & Civ2Layout.HdrCheatMenuBit) != 0;
        CheatMarker = cheated
            ? "The game's cheat-mode marker is SET — its own Cheat menu has been enabled at some point in this game" +
              (cheatMenu ? ", and is enabled now." : ".")
            : "The game's cheat-mode marker is clear. Nothing this trainer does sets it.";

        WorldInfo =
            $"{GameFacts.FormatYear(Civ2Layout.I16(header, Civ2Layout.HdrYear))}, turn {Civ2Layout.U16(header, Civ2Layout.HdrTurn)}\n" +
            $"Difficulty: {Named(GameFacts.Difficulties, header[Civ2Layout.HdrDifficulty])}    " +
            $"Barbarians: {Named(GameFacts.BarbarianLevels, header[Civ2Layout.HdrBarbarians])}\n" +
            $"Map: {size.Width2 / 2} × {size.Height} squares ({size.Area:N0})\n" +
            $"Civilizations in play: {liveCivs.Count}    Human players: {Civ2Layout.HumanCount(header)}\n" +
            $"Cities: {cityCounts.Sum()}    Units: {unitCounts.Sum()} (in {unitSlots} slots)";

        UpdateSummary(header, size);
    }

    private static string Named(IReadOnlyList<string> names, int index) =>
        index >= 0 && index < names.Count ? names[index] : index.ToString();

    private string ResolveCivName(int civ, byte[] civs, byte[] names)
    {
        if (civ == 0) return "Barbarians";
        if (names.Length >= (civ + 1) * Civ2Layout.NameRecordSize)
        {
            string custom = Civ2Layout.Text(names.AsSpan(civ * Civ2Layout.NameRecordSize + Civ2Layout.NameTribe, Civ2Layout.NameFieldLength));
            if (custom.Length > 0) return custom;
        }
        int leader = Civ2Layout.U16(civs, civ * Civ2Layout.CivSize + Civ2Layout.CivLeader);
        return _rules.TribeName(leader);
    }

    private void UpdateSummary()
    {
        if (_editor is not { } editor) { SessionSummary = ""; return; }
        byte[] header = editor.Header();
        if (Civ2Layout.ValidateHeader(header) && editor.Map() is { } size) UpdateSummary(header, size);
    }

    private void UpdateSummary(byte[] header, MapSize size)
    {
        string what = _save != null
            ? $"Save file {Path.GetFileName(_save.Path)}{(_save.IsDirty ? " (edited, not yet written)" : "")}"
            : $"Live game, {_targetName} pid {_targetPid}";
        SessionSummary = $"{what}  •  {CivName(_humanCiv)}  •  {GameFacts.FormatYear(Civ2Layout.I16(header, Civ2Layout.HdrYear))}, " +
                         $"turn {Civ2Layout.U16(header, Civ2Layout.HdrTurn)}  •  map {size.Width2 / 2}×{size.Height}" +
                         (_stale ? "  •  WAITING FOR THE GAME" : "") +
                         (_multiplayer ? "  •  MULTIPLAYER — read-only" : "");
    }

    private void RebuildTechs()
    {
        Techs.Clear();
        if (_selectedCiv == null) return;
        foreach (var t in _rules.Techs.Where(t => t.IsResearchable).OrderBy(t => t.Name, StringComparer.CurrentCultureIgnoreCase))
            Techs.Add(new TechRowViewModel(this, _selectedCiv.Civ, t));
        if (_editor is { } editor)
        {
            byte[] rec = editor.Civ(_selectedCiv.Civ);
            foreach (var t in Techs) t.Refresh(rec);
        }
    }

    private void RebuildCityDetail()
    {
        CityBuildings.Clear();
        Wonders.Clear();
        if (_selectedCity == null) return;
        foreach (var i in _rules.Improvements)
        {
            if (i.Id >= 1 && i.Id <= GameFacts.LastBuildingId) CityBuildings.Add(new ImprovementRowViewModel(this, _selectedCity.Slot, i));
            else if (i.IsWonder) Wonders.Add(new WonderRowViewModel(this, _selectedCity.Slot, i));
        }
        if (_editor is { } editor)
        {
            byte[] rec = editor.City(_selectedCity.Slot);
            byte[] header = editor.Header();
            foreach (var b in CityBuildings) b.Refresh(rec);
            foreach (var w in Wonders) w.Refresh(header);
        }
    }

    // --- poll ------------------------------------------------------------------------------------

    private void PollTick()
    {
        if (IsAttached)
        {
            if (HasTargetExited())
            {
                Teardown();
                Status = "The game has exited — detached.";
                RefreshProcesses();
                return;
            }
            if (_locator == null) return;
            if (_location == null)
            {
                // Attached while the game was at its menu, or a locate failed mid-load. Keep trying
                // quietly, so starting a game is all the user has to do; the status line keeps the
                // locator's explanation until an attempt succeeds.
                if (++_idleTicks % RelocateEveryTicks != 0) return;
                string before = Status;
                Locate();
                if (_location == null) Status = before;
                return;
            }

            if (_locator.Check(_location) != LocateVerdict.Located)
            {
                if (!_stale)
                {
                    _stale = true;
                    UpdateSummary();
                    Status = "The game state stopped validating — the game is between games or back at its menu. " +
                             "Writes are paused; the trainer picks up again by itself when a game is in progress.";
                }
                return;
            }

            long fingerprint = GameFingerprint();
            if (_stale || fingerprint != _gameFingerprint)
            {
                // A different game, or a scenario with its own rules, is now loaded: start over from
                // the locate so the rules, names and rows all describe the game that is actually there.
                bool reloaded = !_stale;
                Locate();
                if (reloaded && _location != null) Status = "A different game was loaded — rules and rows re-read. " + Status;
                return;
            }
        }

        RefreshRows();
        ApplyStandingWrites();
    }

    private bool HasTargetExited()
    {
        if (_targetPid == 0) return false;
        try
        {
            using var p = Process.GetProcessById(_targetPid);
            return p.HasExited;
        }
        catch (ArgumentException) { return true; }
    }

    // --- bulk actions ----------------------------------------------------------------------------

    private CivRowViewModel? Human => Civs.FirstOrDefault(c => c.Civ == _humanCiv);

    private bool CanApplyBulk()
    {
        if (_editor != null && WritesAllowed) return true;
        Status = BlockedReason();
        return false;
    }

    private void ForHuman(Func<CivRowViewModel, bool> action, string done)
    {
        if (!CanApplyBulk()) return;
        if (Human is not { } human) { Status = "The human player's civilization is not in the list."; return; }
        if (action(human)) Status = $"{human.Name}: {done}.";
    }

    private void ForMyUnits(Func<UnitRowViewModel, bool> action, string done)
    {
        if (!CanApplyBulk()) return;
        int mine = 0, changed = 0;
        // Snapshot the list: an action's Edited() callback must not find the collection mid-enumeration.
        foreach (var u in Units.ToArray())
        {
            if (!u.IsMine) continue;
            mine++;
            if (action(u)) changed++;
        }
        Status = mine == 0
            ? "You have no units in the list."
            : changed == 0 ? $"None of your {mine} units needed it." : $"{changed} of your {mine} units {done}.";
    }

    private void FillShields()
    {
        if (!CanApplyBulk()) return;
        int n = 0, mine = 0;
        foreach (var c in Cities.ToArray()) { if (!c.IsMine) continue; mine++; if (c.FillShields()) n++; }
        Status = mine == 0 ? "You have no cities in the list."
               : n == 0 ? "Every one of your cities already has enough shields for what it is building."
               : $"Filled the shield box of {n} of your {mine} cities — each completes what it is building at the next end of turn.";
    }

    private void FillFood()
    {
        if (!CanApplyBulk()) return;
        int n = 0, mine = 0;
        foreach (var c in Cities.ToArray()) { if (!c.IsMine) continue; mine++; if (c.FillFood()) n++; }
        Status = mine == 0 ? "You have no cities in the list."
               : n == 0 ? "Every one of your cities already has a full food box."
               : $"Filled the food box of {n} of your {mine} cities — each grows at the next end of turn. " +
                 "Growth can outrun happiness (and needs an Aqueduct past size 8), so watch for disorder.";
    }

    private void AddBuildings()
    {
        if (!CanApplyBulk() || _selectedCity is not { } city) return;
        int added = 0, upkeep = 0;
        foreach (var b in CityBuildings.ToArray())
        {
            if (b.Id == GameFacts.PalaceId || b.Owned) continue;   // a second Palace would move the capital
            b.Owned = true;
            if (b.Owned) { added++; upkeep += b.Upkeep; }
        }
        Status = added == 0
            ? $"{city.Name} already has every building."
            : $"{city.Name}: added {added} buildings, which together cost {upkeep} gold a turn in upkeep. " +
              "The game sells buildings off when the treasury runs dry, so mind the income (or freeze the treasury).";
    }

    private void GrantAllTechs()
    {
        if (!CanApplyBulk() || _selectedCiv is not { } civ) return;
        int granted = 0;
        foreach (var t in Techs.ToArray())
        {
            if (t.Known || t.Id == GameFacts.FutureTechId) continue;   // Future Technology is counted, not flagged
            t.Known = true;
            if (t.Known) granted++;
        }
        Status = granted == 0
            ? $"The {civ.Name} already know every advance."
            : $"Granted {granted} advances to the {civ.Name}. New units, buildings and governments are available at once; " +
              "the game asks for a new research goal at the next end of turn.";
    }

    private void MaxAll()
    {
        if (!CanApplyBulk()) return;
        Human?.MaxTreasury(MaxTreasuryAmount);
        Human?.FinishResearch();
        int cities = 0;
        foreach (var c in Cities.ToArray()) if (c.IsMine && c.FillShields()) cities++;
        Status = $"Treasury set to {MaxTreasuryAmount:N0}, research banked, and {cities} shield " +
                 (cities == 1 ? "box" : "boxes") + " filled. Food is left alone on purpose — see Fill food.";
    }

    private void ExploreMap()
    {
        if (!CanApplyBulk() || _editor is not { } editor) return;
        int explored = editor.ExploreMap(_humanCiv);
        Status = explored < 0
            ? "The map could not be read or written."
            : explored == 0
                ? "Every square is already explored."
                : $"Marked {explored:N0} squares as explored by the {CivName(_humanCiv)} and brought their map up to date. " +
                  "This is permanent, unlike the reveal switch. Press C in the game (or scroll) to redraw the map; " +
                  "rival cities and units still appear only once one of your units has seen them.";
    }

    private void ClearCheatMarker()
    {
        if (!CanApplyBulk() || _editor is not { } editor) return;
        Status = editor.ClearCheatMarker()
            ? "Cleared the game's cheat-mode marker. Enabling the game's own Cheat menu again will set it again."
            : "The marker could not be written.";
        RefreshRows(force: true);
    }

    // --- IGameHost -------------------------------------------------------------------------------

    /// <inheritdoc/>
    public GameEditor? Editor => _editor;

    /// <inheritdoc/>
    public RuleSet Rules => _rules;

    /// <inheritdoc/>
    public ChoiceLists Choices => _choices;

    /// <inheritdoc/>
    public bool WritesAllowed => _editor != null && !_stale && !_multiplayer &&
                                 (_save != null || _mem is { IsOpen: true });

    /// <inheritdoc/>
    public int HumanCiv => _humanCiv;

    /// <inheritdoc/>
    public string CivName(int civ) =>
        civ >= 0 && civ < _civNames.Length && !string.IsNullOrEmpty(_civNames[civ]) ? _civNames[civ] : $"Civ {civ}";

    /// <inheritdoc/>
    public string CityName(int slot) =>
        slot >= 0 && slot < _cityNames.Length && !string.IsNullOrEmpty(_cityNames[slot]) ? _cityNames[slot] : $"City {slot}";

    /// <inheritdoc/>
    public void Report(string message) => Status = message;

    /// <inheritdoc/>
    public void Edited() => UpdateSummary();

    private string BlockedReason() =>
        _editor == null ? "Nothing is open — attach to a running game or open a save file first."
        : _multiplayer ? "Writes are disabled: more than one human is playing this game, and editing one side of a shared game desynchronises it."
        : _stale ? "Writes are paused until a game is in progress again."
        : "Writes are not available right now.";

    // --- plumbing --------------------------------------------------------------------------------

    private void RaiseCommands()
    {
        foreach (var c in new[]
                 {
                     AttachCommand, DetachCommand, AutoLocateCommand, WriteSaveCommand, CloseSaveCommand,
                     MaxTreasuryCommand, FinishResearchCommand, MaxAllCommand, GrantAllTechsCommand,
                     FillShieldsCommand, FillFoodCommand, AddBuildingsCommand,
                     HealAllCommand, RestoreMovesCommand, VeteranAllCommand, ExploreMapCommand, ClearCheatMarkerCommand,
                 })
            (c as RelayCommand)?.RaiseCanExecuteChanged();
    }

    public void Dispose()
    {
        _poll.Stop();
        _mem?.Dispose();
    }
}

/// <summary>One advance as the Reference tab lists it: its two prerequisites by name.</summary>
public sealed record TechRowReference(int Id, string Name, string Requires1, string Requires2, int Epoch);
