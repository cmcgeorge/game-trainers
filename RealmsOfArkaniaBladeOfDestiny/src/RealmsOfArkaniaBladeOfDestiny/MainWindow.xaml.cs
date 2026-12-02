using System.Windows;
using RealmsOfArkaniaBladeOfDestiny.ViewModels;

namespace RealmsOfArkaniaBladeOfDestiny;

public partial class MainWindow : Window
{
    private readonly MainViewModel _viewModel;

    public MainWindow() : this(new MainViewModel())
    {
    }

    public MainWindow(MainViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        DataContext = _viewModel;
        Closed += (_, _) => _viewModel.Dispose();
    }
}
