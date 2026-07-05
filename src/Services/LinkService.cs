using System.Diagnostics;
using System.IO;

namespace ParaisoLauncher.Services;

/// <summary>Shell-based implementation of <see cref="ILinkService"/>.</summary>
public sealed class LinkService : ILinkService
{
    public void OpenUrl(string? url)
    {
        if (string.IsNullOrWhiteSpace(url))
            return;

        try
        {
            Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
        }
        catch
        {
            // A broken default-browser association shouldn't crash the launcher.
        }
    }

    public void OpenFolder(string? path)
    {
        if (string.IsNullOrWhiteSpace(path) || !Directory.Exists(path))
            return;

        try
        {
            Process.Start(new ProcessStartInfo("explorer.exe", $"\"{path}\"") { UseShellExecute = true });
        }
        catch
        {
            // Ignore explorer failures.
        }
    }
}
