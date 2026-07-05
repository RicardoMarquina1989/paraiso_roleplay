using System.IO;
using System.Text.Json;
using ParaisoLauncher.Models;

namespace ParaisoLauncher.Services;

/// <summary>
/// Persists <see cref="UserSettings"/> as JSON under
/// <c>%AppData%\ParaisoLauncher\settings.json</c>.
/// </summary>
public sealed class SettingsService : ISettingsService
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    private readonly string _filePath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "ParaisoLauncher",
        "settings.json");

    public UserSettings Settings { get; private set; } = new();

    public void Load()
    {
        try
        {
            if (File.Exists(_filePath))
                Settings = JsonSerializer.Deserialize<UserSettings>(File.ReadAllText(_filePath)) ?? new UserSettings();
        }
        catch
        {
            // Corrupt settings file — start fresh rather than crash the launcher.
            Settings = new UserSettings();
        }
    }

    public void Save()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);
            File.WriteAllText(_filePath, JsonSerializer.Serialize(Settings, JsonOptions));
        }
        catch
        {
            // Saving preferences must never take the launcher down.
        }
    }
}
