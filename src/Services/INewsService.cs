using ParaisoLauncher.Models;

namespace ParaisoLauncher.Services;

/// <summary>Fetches news, announcements and changelogs from the website API.</summary>
public interface INewsService
{
    /// <summary>
    /// Returns the latest news entries, newest first.
    /// Falls back to built-in placeholder entries while the API is unreachable.
    /// </summary>
    Task<IReadOnlyList<NewsItem>> GetLatestAsync(CancellationToken cancellationToken = default);
}
