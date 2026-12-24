using System.Collections.ObjectModel;
using System.Windows.Threading;
using GameTrainers.Common.Mvvm;
using Microsoft.Win32;
using XWingTrainer.Game;

namespace XWingTrainer.ViewModels;

/// <summary>
/// Top-level shell view-model coordinating the Live In-Flight &amp; RAM Trainer tab,
/// the Offline <c>.PLT</c> Pilot Editor tab, and the Reference tab.
/// </summary>
public sealed class MainViewModel : ObservableObject, IDisposable
{
    private readonly DispatcherTimer? _pollTimer;
    private PilotFile? _loadedPilotFile;
    private string _gameDirectory = string.Empty;
    private string? _selectedPilotFilePath;

    public MainViewModel(bool startTimer = true)
    {
        LiveTrainer = new LiveTrainerViewModel();
        OfflinePilotEditor = new PilotEditorViewModel(CommitOfflinePilotFile);
        Reference = new ReferenceViewModel();

        BrowsePilotFileCommand = new RelayCommand(ExecuteBrowsePilotFile);
        ReloadPilotFileCommand = new RelayCommand(ExecuteReloadPilotFile, () => _loadedPilotFile is not null);
        RefreshPilotListCommand = new RelayCommand(RefreshDiscoveredPilotFiles);

        string? installedDir = PilotFile.FindInstalledGameDirectory();
        if (installedDir is not null)
        {
            _gameDirectory = installedDir;
            RefreshDiscoveredPilotFiles();
        }

        if (startTimer && System.Windows.Application.Current is not null)
        {
            _pollTimer = new DispatcherTimer(TimeSpan.FromMilliseconds(500), DispatcherPriority.Background, (_, _) => LiveTrainer.PollTick(), System.Windows.Application.Current.Dispatcher);
            _pollTimer.Start();
        }
    }

    public string WindowTitle => $"{GameFacts.GameTitle} — Live Memory & .PLT Pilot Trainer";

    public LiveTrainerViewModel LiveTrainer { get; }
    public PilotEditorViewModel OfflinePilotEditor { get; }
    public ReferenceViewModel Reference { get; }

    public ObservableCollection<string> DiscoveredPilotFiles { get; } = new();

    public RelayCommand BrowsePilotFileCommand { get; }
    public RelayCommand ReloadPilotFileCommand { get; }
    public RelayCommand RefreshPilotListCommand { get; }

    public string GameDirectory
    {
        get => _gameDirectory;
        set
        {
            if (SetField(ref _gameDirectory, value))
                RefreshDiscoveredPilotFiles();
        }
    }

    public string? SelectedPilotFilePath
    {
        get => _selectedPilotFilePath;
        set
        {
            if (SetField(ref _selectedPilotFilePath, value) && !string.IsNullOrWhiteSpace(value) && File.Exists(value))
                LoadOfflinePilotFile(value!);
        }
    }

    public void RefreshDiscoveredPilotFiles()
    {
        DiscoveredPilotFiles.Clear();
        if (string.IsNullOrWhiteSpace(_gameDirectory) || !Directory.Exists(_gameDirectory))
            return;

        foreach (string path in PilotFile.DiscoverPilotFiles(_gameDirectory))
            DiscoveredPilotFiles.Add(path);

        if (_selectedPilotFilePath is null && DiscoveredPilotFiles.Count > 0)
            SelectedPilotFilePath = DiscoveredPilotFiles[0];
    }

    public bool LoadOfflinePilotFile(string filePath)
    {
        try
        {
            _loadedPilotFile = PilotFile.Load(filePath);
            OfflinePilotEditor.BindRecord(
                _loadedPilotFile.Record,
                $"Pilot File: {_loadedPilotFile.PilotName} ({_loadedPilotFile.FilePath})",
                $"Loaded {_loadedPilotFile.FilePath} ({XWingFormat.PilotFileSize:N0} bytes).");
            ReloadPilotFileCommand.RaiseCanExecuteChanged();
            return true;
        }
        catch (Exception ex)
        {
            _loadedPilotFile = null;
            OfflinePilotEditor.BindRecord(null, "Load Failed", ex.Message);
            ReloadPilotFileCommand.RaiseCanExecuteChanged();
            return false;
        }
    }

    private void ExecuteBrowsePilotFile()
    {
        var dlg = new OpenFileDialog
        {
            Title = "Open Star Wars: X-Wing Pilot File (.PLT)",
            Filter = "X-Wing Pilot Files (*.PLT)|*.PLT|All Files (*.*)|*.*",
            InitialDirectory = Directory.Exists(_gameDirectory) ? _gameDirectory : Environment.CurrentDirectory,
        };

        if (dlg.ShowDialog() == true)
        {
            string? dir = Path.GetDirectoryName(dlg.FileName);
            if (!string.IsNullOrWhiteSpace(dir))
                _gameDirectory = dir;
            OnPropertyChanged(nameof(GameDirectory));
            RefreshDiscoveredPilotFiles();
            SelectedPilotFilePath = dlg.FileName;
        }
    }

    private void ExecuteReloadPilotFile()
    {
        if (_loadedPilotFile is null) return;
        LoadOfflinePilotFile(_loadedPilotFile.FilePath);
    }

    private bool CommitOfflinePilotFile(PilotRecord _)
    {
        if (_loadedPilotFile is null)
        {
            OfflinePilotEditor.StatusMessage = "No .PLT file is loaded.";
            return false;
        }

        try
        {
            bool createdBackup = _loadedPilotFile.Save(createBackup: true);
            string bakNote = createdBackup ? $" (created backup {Path.GetFileName(_loadedPilotFile.FilePath)}.bak)" : string.Empty;
            OfflinePilotEditor.StatusMessage = $"Saved {_loadedPilotFile.FilePath}{bakNote}.";
            return true;
        }
        catch (Exception ex)
        {
            OfflinePilotEditor.StatusMessage = $"Save failed: {ex.Message}";
            return false;
        }
    }

    public void Dispose()
    {
        _pollTimer?.Stop();
        LiveTrainer.Dispose();
    }
}
