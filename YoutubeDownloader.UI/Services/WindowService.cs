using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using YoutubeDownloader.UI.ViewModels;
using YoutubeDownloader.UI.Views;

namespace YoutubeDownloader.UI.Services;

public class WindowService : IWindowService
{
    private static Window? GetMainWindow()
    {
        if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            return desktop.MainWindow;
        }
        return null;
    }

    public void ShowSettingsWindow()
    {
        var owner = GetMainWindow();
        if (owner?.DataContext is MainWindowViewModel viewModel)
        {
            var settingsWindow = new SettingsWindow
            {
                DataContext = viewModel
            };
            settingsWindow.ShowDialog(owner);
        }
    }

    public void ShowAboutWindow()
    {
        var owner = GetMainWindow();
        if (owner != null)
        {
            var aboutWindow = new AboutWindow();
            aboutWindow.ShowDialog(owner);
        }
    }
}
