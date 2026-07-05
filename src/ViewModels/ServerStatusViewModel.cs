using System.Collections.ObjectModel;
using System.Windows.Media;
using System.Windows.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using ParaisoLauncher.Models;
using ParaisoLauncher.Services;

namespace ParaisoLauncher.ViewModels;

/// <summary>
/// Shared live server status (single source of truth): polls the SA:MP server
/// on a fixed interval and feeds every status card in the app (Home, News).
/// </summary>
public partial class ServerStatusViewModel : ViewModelBase
{
    private readonly LauncherConfig _config;
    private readonly IServerService _server;
    private readonly ILocalDataService _localData;
    private readonly DispatcherTimer _timer;

    /// <summary>True once the ping-graph seed has been rescaled to the live ping.</summary>
    private bool _pingSeedRescaled;

    [ObservableProperty]
    private bool _isOnline;

    [ObservableProperty]
    private int _playersOnline;

    [ObservableProperty]
    private int _maxPlayers;

    [ObservableProperty]
    private int _pingMs;

    /// <summary>Recent ping samples feeding the small graph next to the ping label.</summary>
    public ObservableCollection<int> PingHistory { get; } = new();

    /// <summary>Polyline points of the ping sparkline (built from <see cref="PingHistory"/>).</summary>
    [ObservableProperty]
    private PointCollection? _pingPoints;

    /// <summary>Players shown in the "Recent Players" panel (top of the list).</summary>
    public ObservableCollection<RecentPlayer> RecentPlayers { get; } = new();

    public ServerStatusViewModel(LauncherConfig config, IServerService server, ILocalDataService localData)
    {
        _config = config;
        _server = server;
        _localData = localData;

        // Pre-fill the ping graph with seed values so it isn't a flat line
        // until enough live samples arrive.
        foreach (var sample in localData.GetPingSeed())
            PingHistory.Add(sample);

        // Poll the SA:MP server on a fixed interval while the app runs.
        _timer = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(Math.Max(5, config.Server.QueryIntervalSeconds)),
        };
        _timer.Tick += async (_, _) => await RefreshAsync();
        _timer.Start();
    }

    /// <summary>Queries the SA:MP server and updates all bound status panels.</summary>
    public async Task RefreshAsync()
    {
        var status = await _server.QueryAsync(_config.Server.Host, _config.Server.Port);

        IsOnline = status.IsOnline;
        PlayersOnline = status.PlayersOnline;
        MaxPlayers = status.MaxPlayers;
        PingMs = status.PingMs;

        // The seed pattern is authored around ~42 ms; once the first live ping
        // arrives, rescale it so the graph stays a readable waveform instead
        // of a flat line with one spike.
        if (!_pingSeedRescaled && status.IsOnline && PingHistory.Count > 0)
        {
            var factor = Math.Max(status.PingMs, 1) / 42.0;
            var scaled = PingHistory.Select(v => (int)Math.Round(v * factor)).ToList();
            PingHistory.Clear();
            foreach (var value in scaled)
                PingHistory.Add(value);
            _pingSeedRescaled = true;
        }

        // Keep a short rolling window for the ping sparkline.
        PingHistory.Add(status.IsOnline ? status.PingMs : 0);
        while (PingHistory.Count > 30)
            PingHistory.RemoveAt(0);
        PingPoints = BuildSparkline(PingHistory, width: 220, height: 34);

        // Live player names when the server provides them; otherwise the
        // placeholder entries from the local database (matches the design
        // until real players are online).
        var players = status.Players.Count > 0
            ? status.Players.Take(5).Select(p => new RecentPlayer { Name = p.Name })
            : _localData.GetRecentPlayers().Take(5);

        RecentPlayers.Clear();
        foreach (var player in players)
            RecentPlayers.Add(player);
    }

    /// <summary>Maps ping samples onto a fixed-size polyline for the mini graph.</summary>
    private static PointCollection BuildSparkline(IReadOnlyList<int> samples, double width, double height)
    {
        var points = new PointCollection();
        if (samples.Count == 0)
            return points;

        var max = Math.Max(samples.Max(), 1);
        var stepX = samples.Count > 1 ? width / (samples.Count - 1) : width;
        for (var i = 0; i < samples.Count; i++)
        {
            var y = height - samples[i] / (double)max * (height - 4) - 2;
            points.Add(new System.Windows.Point(i * stepX, y));
        }
        return points;
    }
}
