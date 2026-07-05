namespace ParaisoLauncher.Models;

/// <summary>
/// Snapshot of the SA:MP server state returned by <see cref="Services.ServerService"/>.
/// </summary>
public sealed class ServerStatus
{
    /// <summary>True when the server answered the UDP query in time.</summary>
    public bool IsOnline { get; init; }

    public int PlayersOnline { get; init; }
    public int MaxPlayers { get; init; }

    /// <summary>Round-trip time of the query packet, in milliseconds.</summary>
    public int PingMs { get; init; }

    public string HostName { get; init; } = "";
    public string GameMode { get; init; } = "";
    public string Language { get; init; } = "";

    /// <summary>Names of connected players (SA:MP only returns these below ~100 players).</summary>
    public IReadOnlyList<PlayerInfo> Players { get; init; } = Array.Empty<PlayerInfo>();

    public static ServerStatus Offline { get; } = new() { IsOnline = false };
}

/// <summary>A connected player as reported by the SA:MP query protocol.</summary>
public sealed class PlayerInfo
{
    public string Name { get; init; } = "";
    public int Score { get; init; }
}
