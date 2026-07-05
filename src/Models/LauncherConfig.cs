namespace ParaisoLauncher.Models;

/// <summary>
/// Static launcher configuration loaded from <c>appsettings.json</c>.
/// Values here are shipped with the launcher and are not user-editable.
/// </summary>
public sealed class LauncherConfig
{
    public ServerConfig Server { get; set; } = new();
    public LinksConfig Links { get; set; } = new();
    public ApiConfig Api { get; set; } = new();
}

/// <summary>Connection details of the SA:MP server the launcher joins.</summary>
public sealed class ServerConfig
{
    public string Name { get; set; } = "Paraiso Roleplay";
    public string Host { get; set; } = "217.216.53.55";
    public int Port { get; set; } = 7777;
    public string Mode { get; set; } = "SA:MP";

    /// <summary>How often (seconds) the live server status is refreshed.</summary>
    public int QueryIntervalSeconds { get; set; } = 15;

    public string Address => $"{Host}:{Port}";
}

/// <summary>External community links opened from the Quick Links panel.</summary>
public sealed class LinksConfig
{
    public string Website { get; set; } = "";
    public string Forums { get; set; } = "";
    public string Discord { get; set; } = "";
    public string Store { get; set; } = "";
    public string Support { get; set; } = "";
    public string Rules { get; set; } = "";

    /// <summary>UCP link — empty while the UCP is "Coming Soon".</summary>
    public string Ucp { get; set; } = "";
}

/// <summary>Endpoints of the website API (news, updates, file manifest).</summary>
public sealed class ApiConfig
{
    public string BaseUrl { get; set; } = "";
    public string NewsEndpoint { get; set; } = "";
    public string VersionEndpoint { get; set; } = "";
    public string FilesManifestEndpoint { get; set; } = "";
    public string SupportEndpoint { get; set; } = "/launcher/support";
}
