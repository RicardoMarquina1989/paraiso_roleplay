using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ParaisoLauncher.Models;
using ParaisoLauncher.Services;

namespace ParaisoLauncher.ViewModels;

/// <summary>
/// Home page: latest news, quick links, live server status (shared), recent
/// players and the launch panel.
/// </summary>
public partial class HomeViewModel : ViewModelBase
{
    private readonly LauncherConfig _config;
    private readonly INewsService _news;
    private readonly IGameService _game;
    private readonly ISettingsService _settings;
    private readonly ILinkService _links;

    /// <summary>Shared live server status card (polled app-wide).</summary>
    public ServerStatusViewModel Status { get; }

    // ----- News -----------------------------------------------------------

    [ObservableProperty]
    private NewsItem? _latestNews;

    // ----- Launch panel ----------------------------------------------------

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(LaunchCommand))]
    private string _username = "";

    [ObservableProperty]
    private string? _launchError;

    public string ServerName => _config.Server.Name;

    public HomeViewModel(
        LauncherConfig config,
        INewsService news,
        IGameService game,
        ISettingsService settings,
        ILinkService links,
        ServerStatusViewModel status)
    {
        _config = config;
        _news = news;
        _game = game;
        _settings = settings;
        _links = links;
        Status = status;

        Username = settings.Settings.Username;
    }

    public override async Task OnActivatedAsync()
    {
        await Task.WhenAll(Status.RefreshAsync(), LoadNewsAsync());
    }

    private async Task LoadNewsAsync()
    {
        var items = await _news.GetLatestAsync();
        LatestNews = items.FirstOrDefault();
    }

    private bool CanLaunch() => !string.IsNullOrWhiteSpace(Username);

    /// <summary>
    /// Saves the username, then starts SA:MP connected directly to the server.
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanLaunch))]
    private void Launch()
    {
        LaunchError = null;

        // Remember the username for next time.
        _settings.Settings.Username = Username.Trim();
        _settings.Save();

        // Resolve the game directory: saved setting first, auto-detect second.
        var gtaDir = _settings.Settings.GtaDirectory;
        if (string.IsNullOrWhiteSpace(gtaDir) || !_game.IsValidGtaDirectory(gtaDir))
        {
            gtaDir = _game.DetectGtaDirectory() ?? "";
            if (!string.IsNullOrEmpty(gtaDir))
            {
                _settings.Settings.GtaDirectory = gtaDir;
                _settings.Save();
            }
        }

        var result = _game.Launch(gtaDir, Username, _config.Server.Host, _config.Server.Port);
        if (!result.Success)
        {
            LaunchError = result.Error;
            return;
        }

        if (_settings.Settings.CloseOnLaunch)
            System.Windows.Application.Current.Shutdown();
    }

    // ----- Quick links -----------------------------------------------------

    [RelayCommand] private void OpenDiscord() => _links.OpenUrl(_config.Links.Discord);
    [RelayCommand] private void OpenForums() => _links.OpenUrl(_config.Links.Forums);
    [RelayCommand] private void OpenStore() => _links.OpenUrl(_config.Links.Store);
    [RelayCommand] private void OpenWebsite() => _links.OpenUrl(_config.Links.Website);
    [RelayCommand] private void OpenRules() => _links.OpenUrl(_config.Links.Rules);
    [RelayCommand] private void OpenSupport() => _links.OpenUrl(_config.Links.Support);
    [RelayCommand] private void OpenTerms() => _links.OpenUrl(_config.Links.Rules);

    /// <summary>UCP is "Coming Soon" — the button stays visible but does nothing yet.</summary>
    [RelayCommand] private void OpenUcp() => _links.OpenUrl(_config.Links.Ucp);

    [RelayCommand]
    private void OpenGtaFolder()
    {
        var dir = _settings.Settings.GtaDirectory;
        if (string.IsNullOrWhiteSpace(dir))
            dir = _game.DetectGtaDirectory() ?? "";
        _links.OpenFolder(dir);
    }
}
