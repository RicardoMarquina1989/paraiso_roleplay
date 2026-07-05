namespace ParaisoLauncher.Services;

/// <summary>Result of an update check against the website API.</summary>
public sealed record UpdateCheckResult(bool UpdateAvailable, string? LatestVersion, string? DownloadUrl);

/// <summary>
/// Checks for launcher updates and verifies/repairs game files.
/// The full download/patch pipeline plugs in here once the API is deployed.
/// </summary>
public interface IUpdateService
{
    /// <summary>Version of the running launcher (assembly version).</summary>
    string CurrentVersion { get; }

    /// <summary>Asks the API whether a newer launcher version exists.</summary>
    Task<UpdateCheckResult> CheckForUpdatesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Verifies game files against the API manifest and reports progress (0..1).
    /// Returns the number of files that need re-downloading.
    /// </summary>
    Task<int> VerifyFilesAsync(string gtaDirectory, IProgress<double>? progress = null, CancellationToken cancellationToken = default);
}
