using System.Net.Http;
using System.Net.Http.Json;
using ParaisoLauncher.Models;

namespace ParaisoLauncher.Services;

/// <summary>
/// Posts support tickets to the website API
/// (<c>Api.BaseUrl + Api.SupportEndpoint</c>, JSON body:
/// <c>{ name, email, subject, message }</c>).
///
/// While the API is not deployed the submission fails gracefully and the user
/// is pointed to Discord / the forums instead.
/// </summary>
public sealed class SupportService : ISupportService
{
    private readonly HttpClient _http;
    private readonly LauncherConfig _config;

    public SupportService(HttpClient http, LauncherConfig config)
    {
        _http = http;
        _config = config;
    }

    public async Task<TicketResult> SendTicketAsync(string name, string email, string subject, string message,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var url = _config.Api.BaseUrl.TrimEnd('/') + _config.Api.SupportEndpoint;
            var response = await _http.PostAsJsonAsync(url,
                new { name, email, subject, message }, cancellationToken).ConfigureAwait(false);

            if (response.IsSuccessStatusCode)
                return new TicketResult(true, "Your ticket was sent! Average response time: 24h.");
        }
        catch
        {
            // API not reachable — fall through to the friendly message below.
        }

        return new TicketResult(false,
            "The ticket service is not available right now — please reach us on Discord or the forums.");
    }
}
