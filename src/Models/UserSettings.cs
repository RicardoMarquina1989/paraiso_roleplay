namespace ParaisoLauncher.Models;

/// <summary>
/// User preferences persisted to <c>%AppData%\ParaisoLauncher\settings.json</c>
/// by <see cref="Services.SettingsService"/>.
/// </summary>
public sealed class UserSettings
{
    /// <summary>In-game nickname, remembered between sessions.</summary>
    public string Username { get; set; } = "";

    /// <summary>Path to the GTA San Andreas installation directory.</summary>
    public string GtaDirectory { get; set; } = "";

    /// <summary>Close the launcher automatically after the game starts.</summary>
    public bool CloseOnLaunch { get; set; } = true;

    /// <summary>Check for launcher/game-file updates on startup.</summary>
    public bool CheckUpdatesOnStartup { get; set; } = true;

    /// <summary>Start the launcher automatically when Windows starts.</summary>
    public bool RunOnStartup { get; set; }

    /// <summary>Enable UI animations (hover effects, transitions).</summary>
    public bool EnableAnimations { get; set; } = true;

    /// <summary>Enable launcher sounds.</summary>
    public bool EnableSounds { get; set; }

    /// <summary>UI language (display only until localization ships).</summary>
    public string Language { get; set; } = "English";
}
