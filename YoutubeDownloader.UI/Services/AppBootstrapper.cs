using YoutubeDownloader.Core.Abstractions;
using YoutubeDownloader.Core.Composition;
using YoutubeDownloader.UI.ViewModels;

namespace YoutubeDownloader.UI.Services;

public sealed class AppBootstrapper
{
    public IDependencyService DependencyService { get; }
    public IDownloadClient DownloadClient { get; }
    public IWindowService WindowService { get; }

    public AppBootstrapper()
    {
        DependencyService = CoreServiceFactory.CreateDependencyService();
        DownloadClient = CoreServiceFactory.CreateDownloadClient();
        WindowService = new WindowService();
    }

    public MainWindowViewModel CreateMainWindowViewModel()
    {
        return new MainWindowViewModel(DependencyService, DownloadClient, WindowService);
    }
}
