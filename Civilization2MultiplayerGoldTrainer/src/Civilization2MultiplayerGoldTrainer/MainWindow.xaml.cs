using System.Windows;
using System.Windows.Controls;
using Civilization2MultiplayerGoldTrainer.ViewModels;

namespace Civilization2MultiplayerGoldTrainer;

/// <summary>
/// Shell window. All behaviour lives in <see cref="MainViewModel"/>; the only code-behind is the pair
/// of grid-edit hooks, which exist because "is a cell currently open for editing" is a view fact the
/// view-model has no other way to learn.
/// </summary>
public partial class MainWindow : Window
{
    private readonly MainViewModel _vm;

    public MainWindow() : this(CreateViewModel()) { }

    /// <summary>
    /// The view-model for a normal launch. A save file named on the command line — dragged onto the
    /// executable, or passed by a shortcut — is opened straight away, and the trainer then does not also
    /// attach to a running game: one thing is open at a time, and the user asked for the file.
    /// </summary>
    private static MainViewModel CreateViewModel()
    {
        string? path = Environment.GetCommandLineArgs().Skip(1).FirstOrDefault(System.IO.File.Exists);
        if (path == null) return new MainViewModel();

        var vm = new MainViewModel(autoAttach: false);
        vm.OpenSaveFile(path);
        return vm;
    }

    /// <summary>Builds the window around an existing view-model — the harness passes one that does not auto-attach.</summary>
    public MainWindow(MainViewModel viewModel)
    {
        _vm = viewModel;
        InitializeComponent();
        DataContext = _vm;
        Closed += (_, _) => _vm.Dispose();
    }

    /// <summary>
    /// Pauses the poll loop's refresh while a cell is being edited. Without this the 500 ms tick
    /// raises PropertyChanged on the bound property and WPF pushes the game's current value straight
    /// into the open TextBox, wiping out whatever the user has typed. Holds keep running.
    /// </summary>
    private void Grid_BeginningEdit(object sender, DataGridBeginningEditEventArgs e) => _vm.SetEditing(true);

    private void Grid_CellEditEnding(object sender, DataGridCellEditEndingEventArgs e) => _vm.SetEditing(false);
}
