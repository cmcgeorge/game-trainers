using System.Windows;
using GodsTrainer.ViewModels;

namespace GodsTrainer;

/// <summary>Main window for <c>Gods Trainer</c>.</summary>
public partial class MainWindow : Window
{
    private readonly MainViewModel _vm = new();

    public MainWindow()
    {
        InitializeComponent();
        DataContext = _vm;
        Closed += (_, _) => _vm.Dispose();
    }
}
