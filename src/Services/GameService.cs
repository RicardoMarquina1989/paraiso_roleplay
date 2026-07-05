using System.Diagnostics;
using System.IO;
using Microsoft.Win32;

namespace ParaisoLauncher.Services;

/// <summary>
/// GTA SA / SA:MP detection and launch.
///
/// Detection order:
///   1. SA:MP's own registry value (HKCU\Software\SAMP\gta_sa_exe) — present on
///      any machine where the SA:MP client was installed or run once.
///   2. A list of common installation directories.
///
/// Launching: SA:MP reads the nickname from HKCU\Software\SAMP\PlayerName and
/// samp.exe accepts "ip:port" as its first argument, which connects directly.
/// </summary>
public sealed class GameService : IGameService
{
    private const string SampRegistryKey = @"Software\SAMP";

    private static readonly string[] CommonPaths =
    {
        @"C:\Program Files (x86)\Rockstar Games\GTA San Andreas",
        @"C:\Program Files\Rockstar Games\GTA San Andreas",
        @"C:\Program Files (x86)\Steam\steamapps\common\Grand Theft Auto San Andreas",
        @"C:\Program Files (x86)\GTA San Andreas",
        @"C:\Games\GTA San Andreas",
        @"C:\GTA San Andreas",
    };

    public string? DetectGtaDirectory()
    {
        // 1. SA:MP registry: stores the full path of gta_sa.exe.
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(SampRegistryKey);
            if (key?.GetValue("gta_sa_exe") is string exePath && File.Exists(exePath))
            {
                var dir = Path.GetDirectoryName(exePath);
                if (dir is not null && IsValidGtaDirectory(dir))
                    return dir;
            }
        }
        catch
        {
            // Registry unavailable — fall through to path probing.
        }

        // 2. Well-known install locations.
        return CommonPaths.FirstOrDefault(IsValidGtaDirectory);
    }

    public bool IsValidGtaDirectory(string directory) =>
        !string.IsNullOrWhiteSpace(directory) && File.Exists(Path.Combine(directory, "gta_sa.exe"));

    public bool IsSampInstalled(string directory) =>
        !string.IsNullOrWhiteSpace(directory) && File.Exists(Path.Combine(directory, "samp.exe"));

    public LaunchResult Launch(string gtaDirectory, string username, string host, int port)
    {
        if (!IsValidGtaDirectory(gtaDirectory))
            return new LaunchResult(false, "GTA San Andreas was not found. Set the game folder in Settings.");

        if (!IsSampInstalled(gtaDirectory))
            return new LaunchResult(false, "SA:MP is not installed in the game folder. Install the SA:MP client first.");

        if (string.IsNullOrWhiteSpace(username))
            return new LaunchResult(false, "Enter your username before launching.");

        try
        {
            // SA:MP takes the nickname from the registry, so write it first.
            using (var key = Registry.CurrentUser.CreateSubKey(SampRegistryKey))
            {
                key.SetValue("PlayerName", username.Trim());
                key.SetValue("gta_sa_exe", Path.Combine(gtaDirectory, "gta_sa.exe"));
            }

            // samp.exe <ip:port> connects straight into the server.
            Process.Start(new ProcessStartInfo
            {
                FileName = Path.Combine(gtaDirectory, "samp.exe"),
                Arguments = $"{host}:{port}",
                WorkingDirectory = gtaDirectory,
                UseShellExecute = true,
            });

            return new LaunchResult(true);
        }
        catch (Exception ex)
        {
            return new LaunchResult(false, $"Failed to start the game: {ex.Message}");
        }
    }
}
