namespace ParaisoLauncher.Services;

/// <summary>Result of a launch attempt, with a user-presentable error when it fails.</summary>
public sealed record LaunchResult(bool Success, string? Error = null);

/// <summary>Detects the GTA San Andreas / SA:MP installation and starts the game.</summary>
public interface IGameService
{
    /// <summary>
    /// Tries to locate the GTA San Andreas directory automatically
    /// (SA:MP registry keys, then common install paths). Null when not found.
    /// </summary>
    string? DetectGtaDirectory();

    /// <summary>True when <paramref name="directory"/> contains gta_sa.exe.</summary>
    bool IsValidGtaDirectory(string directory);

    /// <summary>True when <paramref name="directory"/> also contains samp.exe.</summary>
    bool IsSampInstalled(string directory);

    /// <summary>
    /// Launches SA:MP with the given nickname and connects straight to the server.
    /// </summary>
    LaunchResult Launch(string gtaDirectory, string username, string host, int port);
}
