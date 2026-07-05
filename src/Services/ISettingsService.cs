using ParaisoLauncher.Models;

namespace ParaisoLauncher.Services;

/// <summary>Loads and persists user settings (username, game path, preferences).</summary>
public interface ISettingsService
{
    /// <summary>The currently loaded settings instance.</summary>
    UserSettings Settings { get; }

    /// <summary>Loads settings from disk (called once at startup).</summary>
    void Load();

    /// <summary>Writes the current settings to disk.</summary>
    void Save();
}
