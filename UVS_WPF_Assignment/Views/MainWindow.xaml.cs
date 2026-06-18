using System.ComponentModel;
using System.Windows;
using UVS_WPF_Assignment.ViewModels;

namespace UVS_WPF_Assignment.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private MainViewModel ViewModel => (MainViewModel)DataContext;

    private async void Window_Loaded(object sender, RoutedEventArgs e)
    {
        try
        {
            await ViewModel.InitializeAsync();
        }
        catch (Exception exception)
        {
            MessageBox.Show(
                exception.Message,
                "Database error",
                MessageBoxButton.OK,
                MessageBoxImage.Error);

            Close();
        }
    }

    private async void Window_Closing(object? sender, CancelEventArgs e)
    {
        if (!ViewModel.IsRunning || ViewModel.IsShuttingDown)
        {
            return;
        }

        e.Cancel = true;
        await ViewModel.ShutdownAsync();
        Close();
    }
}
