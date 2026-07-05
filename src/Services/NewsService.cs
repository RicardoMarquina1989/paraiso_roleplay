using System.Net.Http;
using System.Net.Http.Json;
using ParaisoLauncher.Models;

namespace ParaisoLauncher.Services;

/// <summary>
/// Retrieves news from the website API (<c>Api.BaseUrl + Api.NewsEndpoint</c>).
///
/// Expected JSON: an array of objects with
/// <c>title</c>, <c>summary</c>, <c>body</c>, <c>category</c>,
/// <c>publishedAt</c>, <c>imageUrl</c>, <c>url</c>.
///
/// While the API is not deployed yet, the service silently falls back to the
/// seed entries in the local database so the launcher UI always has content.
/// </summary>
public sealed class NewsService : INewsService
{
    private readonly HttpClient _http;
    private readonly LauncherConfig _config;
    private readonly ILocalDataService _localData;

    public NewsService(HttpClient http, LauncherConfig config, ILocalDataService localData)
    {
        _http = http;
        _config = config;
        _localData = localData;
    }

    public async Task<IReadOnlyList<NewsItem>> GetLatestAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var url = _config.Api.BaseUrl.TrimEnd('/') + _config.Api.NewsEndpoint;
            var items = await _http.GetFromJsonAsync<List<NewsItem>>(url, cancellationToken).ConfigureAwait(false);
            if (items is { Count: > 0 })
                return items.OrderByDescending(i => i.PublishedAt).ToList();
        }
        catch
        {
            // API offline / not deployed yet — use the fallback below.
        }

        return _localData.GetNews();
    }
}
