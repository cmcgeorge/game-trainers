using System.Windows;
using YuGiOhEarlyDaysCollectionTrainer.ViewModels;

namespace YuGiOhEarlyDaysCollectionTrainer;

public partial class MainWindow : Window
{
    private readonly MainViewModel _vm = new();

    public MainWindow()
    {
        InitializeComponent();
        DataContext = _vm;
        Closed += (_, _) => _vm.Dispose();

        // "--attach" skips the click: attach to the collection straight away if it is already running.
        if (Environment.GetCommandLineArgs().Contains("--attach", StringComparer.OrdinalIgnoreCase))
        {
            Loaded += (_, _) =>
            {
                if (_vm.SelectedIsGame && _vm.AttachAndLocateCommand.CanExecute(null)) _vm.AttachAndLocateCommand.Execute(null);
            };
        }
    }
}
