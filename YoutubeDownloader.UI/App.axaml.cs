using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using YoutubeDownloader.UI.Services;
using YoutubeDownloader.UI.ViewModels;
using YoutubeDownloader.UI.Views;

namespace YoutubeDownloader.UI;

public partial class App : Application
{
    private readonly AppBootstrapper _bootstrapper = new();

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new MainWindow
            {
                DataContext = _bootstrapper.CreateMainWindowViewModel()
            };
        }

        base.OnFrameworkInitializationCompleted();
    }

    private void OnPreferencesClicked(object? sender, EventArgs e)
    {
        _bootstrapper.WindowService.ShowSettingsWindow();
    }

    private void OnAboutClicked(object? sender, EventArgs e)
    {
        _bootstrapper.WindowService.ShowAboutWindow();
    }
}
