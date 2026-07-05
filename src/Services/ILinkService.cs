namespace ParaisoLauncher.Services;

/// <summary>Opens external resources (websites, Discord, the GTA folder).</summary>
public interface ILinkService
{
    /// <summary>Opens a URL in the user's default browser. Ignores empty URLs.</summary>
    void OpenUrl(string? url);

    /// <summary>Opens a folder in Windows Explorer.</summary>
    void OpenFolder(string? path);
}
