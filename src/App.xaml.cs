using System.IO;
using System.Net.Http;
using System.Text.Json;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using ParaisoLauncher.Models;
using ParaisoLauncher.Services;
using ParaisoLauncher.ViewModels;

namespace ParaisoLauncher;

/// <summary>
/// Application entry point: builds the dependency-injection container,
/// loads configuration and user settings, then shows the main window.
/// </summary>
public partial class App : Application
{
    /// <summary>Global service provider (services + view models).</summary>
    public static IServiceProvider Services { get; private set; } = null!;

    /// <summary>Initial page override from the command line (<c>--page News</c>), for testing.</summary>
    public static Page? StartupPage { get; private set; }

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        for (var i = 0; i < e.Args.Length - 1; i++)
        {
            if (e.Args[i].Equals("--page", StringComparison.OrdinalIgnoreCase)
                && Enum.TryParse<Page>(e.Args[i + 1], ignoreCase: true, out var page))
            {
                StartupPage = page;
            }
        }

        Services = ConfigureServices();

        // Load persisted user settings before any view model reads them.
        Services.GetRequiredService<ISettingsService>().Load();

        var window = new MainWindow
        {
            DataContext = Services.GetRequiredService<MainViewModel>(),
        };
        window.Show();
    }

    private static IServiceProvider ConfigureServices()
    {
        var services = new ServiceCollection();

        // Configuration (appsettings.json next to the executable).
        services.AddSingleton(LoadConfig());

        // Shared HTTP client for the website API.
        services.AddSingleton(new HttpClient { Timeout = TimeSpan.FromSeconds(10) });

        // Core services.
        services.AddSingleton<ILocalDataService, LocalDataService>();
        services.AddSingleton<ISettingsService, SettingsService>();
        services.AddSingleton<IServerService, ServerService>();
        services.AddSingleton<IGameService, GameService>();
        services.AddSingleton<INewsService, NewsService>();
        services.AddSingleton<IUpdateService, UpdateService>();
        services.AddSingleton<ILinkService, LinkService>();
        services.AddSingleton<ISupportService, SupportService>();

        // View models — singletons so page state (server status, news)
        // survives navigation.
        services.AddSingleton<ServerStatusViewModel>();
        services.AddSingleton<MainViewModel>();
        services.AddSingleton<HomeViewModel>();
        services.AddSingleton<NewsViewModel>();
        services.AddSingleton<SettingsViewModel>();
        services.AddSingleton<SupportViewModel>();

        return services.BuildServiceProvider();
    }

    /// <summary>Reads appsettings.json; falls back to built-in defaults if missing.</summary>
    private static LauncherConfig LoadConfig()
    {
        try
        {
            var path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
            if (File.Exists(path))
            {
                var config = JsonSerializer.Deserialize<LauncherConfig>(
                    File.ReadAllText(path),
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                if (config is not null)
                    return config;
            }
        }
        catch
        {
            // Malformed config — run with defaults instead of crashing.
        }

        return new LauncherConfig();
    }
}
