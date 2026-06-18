using System.Windows;
using UVS_WPF_Assignment.ViewModels;
using UVS_WPF_Assignment.Views;

namespace UVS_WPF_Assignment;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var mainWindow = new MainWindow
        {
            DataContext = new MainViewModel()
        };

        mainWindow.Show();
    }
}
