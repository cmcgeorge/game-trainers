using System.Windows;
using MagicPocketsTrainer.ViewModels;

namespace MagicPocketsTrainer;

/// <summary>Main window for <c>Magic Pockets Trainer</c>.</summary>
public partial class MainWindow : Window
{
    private readonly MainViewModel _vm = new();

    /// <summary>Initializes the window and wires up <see cref="MainViewModel"/>.</summary>
    public MainWindow()
    {
        InitializeComponent();
        DataContext = _vm;
        Closed += (_, _) => _vm.Dispose();
    }
}
