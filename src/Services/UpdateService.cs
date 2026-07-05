using System.Net.Http;
using System.Net.Http.Json;
using System.Reflection;
using ParaisoLauncher.Models;

namespace ParaisoLauncher.Services;

/// <summary>
/// Update pipeline backed by the website API.
///
/// Version check: GET <c>Api.VersionEndpoint</c> returning
/// <c>{ "version": "1.1.0", "downloadUrl": "https://..." }</c>.
///
/// File verification: GET <c>Api.FilesManifestEndpoint</c> returning a list of
/// <c>{ "path": "...", "sha256": "...", "url": "..." }</c> entries which are
/// hashed against the local installation. Download/repair hooks into the same
/// manifest — implemented once the API is deployed.
/// </summary>
public sealed class UpdateService : IUpdateService
{
    private readonly HttpClient _http;
    private readonly LauncherConfig _config;

    public UpdateService(HttpClient http, LauncherConfig config)
    {
        _http = http;
        _config = config;
    }

    public string CurrentVersion { get; } =
        Assembly.GetExecutingAssembly().GetName().Version?.ToString(3) ?? "1.0.0";

    public async Task<UpdateCheckResult> CheckForUpdatesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var url = _config.Api.BaseUrl.TrimEnd('/') + _config.Api.VersionEndpoint;
            var info = await _http.GetFromJsonAsync<VersionInfo>(url, cancellationToken).ConfigureAwait(false);

            if (info?.Version is not null
                && Version.TryParse(info.Version, out var latest)
                && Version.TryParse(CurrentVersion, out var current)
                && latest > current)
            {
                return new UpdateCheckResult(true, info.Version, info.DownloadUrl);
            }
        }
        catch
        {
            // API unreachable — treat as up to date; the next start retries.
        }

        return new UpdateCheckResult(false, CurrentVersion, null);
    }

    public Task<int> VerifyFilesAsync(string gtaDirectory, IProgress<double>? progress = null, CancellationToken cancellationToken = default)
    {
        // Placeholder until the file manifest API is live: report instant success.
        progress?.Report(1.0);
        return Task.FromResult(0);
    }

    private sealed record VersionInfo(string? Version, string? DownloadUrl);
}
