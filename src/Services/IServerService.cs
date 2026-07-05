using ParaisoLauncher.Models;

namespace ParaisoLauncher.Services;

/// <summary>Queries a SA:MP server for live status using its UDP query protocol.</summary>
public interface IServerService
{
    /// <summary>
    /// Queries the server and returns its current status.
    /// Returns <see cref="ServerStatus.Offline"/> when the server does not answer.
    /// </summary>
    Task<ServerStatus> QueryAsync(string host, int port, CancellationToken cancellationToken = default);
}
