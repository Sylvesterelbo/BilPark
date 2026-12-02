using Avalonia.Controls;
using BilparkGUI.CSharp.ViewModels;

namespace BilparkGUI.CSharp.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        Closed += (_, _) =>
        {
            if (DataContext is MainViewModel vm)
            {
                vm.StopSimulationCommand.Execute(null);
            }
        };
    }
}