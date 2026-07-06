using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ParaisoLauncher.Models;
using ParaisoLauncher.Services;

namespace ParaisoLauncher.ViewModels;

/// <summary>Pages reachable from the sidebar.</summary>
public enum Page
{
    Home,
    News,
    Settings,
    Support
}

/// <summary>
/// Shell view model: sidebar navigation, launcher version display and the
/// startup update check that feeds the bottom status bar.
/// </summary>
public partial class MainViewModel : ViewModelBase
{
    private readonly IServiceProvider _services;
    private readonly IUpdateService _updates;
    private readonly ISettingsService _settings;
    private readonly ILinkService _links;
    private readonly LauncherConfig _config;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsHomeSelected))]
    [NotifyPropertyChangedFor(nameof(IsNewsSelected))]
    [NotifyPropertyChangedFor(nameof(IsSettingsSelected))]
    [NotifyPropertyChangedFor(nameof(IsSupportSelected))]
    private Page _currentPage = Page.Home;

    [ObservableProperty]
    private ViewModelBase? _currentViewModel;

    /// <summary>Text of the bottom-left update indicator.</summary>
    [ObservableProperty]
    private string _updateStatusText = "CHECKING FOR UPDATES...";

    [ObservableProperty]
    private bool _isUpToDate;

    public bool IsHomeSelected => CurrentPage == Page.Home;
    public bool IsNewsSelected => CurrentPage == Page.News;
    public bool IsSettingsSelected => CurrentPage == Page.Settings;
    public bool IsSupportSelected => CurrentPage == Page.Support;

    public string LauncherVersion => $"v{_updates.CurrentVersion}";
    public string ServerName => _config.Server.Name.ToUpperInvariant();

    public MainViewModel(
        IServiceProvider services,
        IUpdateService updates,
        ISettingsService settings,
        ILinkService links,
        LauncherConfig config)
    {
        _services = services;
        _updates = updates;
        _settings = settings;
        _links = links;
        _config = config;
    }

    /// <summary>Called once by the main window after it is loaded.</summary>
    public async Task InitializeAsync()
    {
        await NavigateAsync(App.StartupPage ?? Page.Home);

        if (_settings.Settings.CheckUpdatesOnStartup)
            await CheckForUpdatesAsync();
        else
        {
            UpdateStatusText = "YOUR GAME IS UP TO DATE";
            IsUpToDate = true;
        }
    }

    private async Task CheckForUpdatesAsync()
    {
        var result = await _updates.CheckForUpdatesAsync();
        if (result.UpdateAvailable)
        {
            UpdateStatusText = $"UPDATE {result.LatestVersion} AVAILABLE";
            IsUpToDate = false;
        }
        else
        {
            UpdateStatusText = "YOUR GAME IS UP TO DATE";
            IsUpToDate = true;
        }
    }

    /// <summary>Switches the content area to the requested page.</summary>
    [RelayCommand]
    private async Task NavigateAsync(Page page)
    {
        CurrentPage = page;
        CurrentViewModel = page switch
        {
            Page.Home => Resolve<HomeViewModel>(),
            Page.News => Resolve<NewsViewModel>(),
            Page.Settings => Resolve<SettingsViewModel>(),
            Page.Support => Resolve<SupportViewModel>(),
            _ => CurrentViewModel,
        };

        if (CurrentViewModel is not null)
            await CurrentViewModel.OnActivatedAsync();
    }

    private T Resolve<T>() where T : ViewModelBase =>
        (T)_services.GetService(typeof(T))!;

    /// <summary>Sidebar "Forums" entry — opens the forums in the browser.</summary>
    [RelayCommand]
    private void OpenForums() => _links.OpenUrl(_config.Links.Forums);

    /// <summary>Re-runs the update/file check from the bottom bar.</summary>
    [RelayCommand]
    private async Task CheckFilesAsync()
    {
        UpdateStatusText = "CHECKING FILES...";
        IsUpToDate = false;
        await CheckForUpdatesAsync();
    }

    // Footer social links.
    [RelayCommand] private void OpenDiscord() => _links.OpenUrl(_config.Links.Discord);
    [RelayCommand] private void OpenWebsite() => _links.OpenUrl(_config.Links.Website);
}
