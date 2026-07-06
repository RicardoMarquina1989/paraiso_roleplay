using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Win32;
using ParaisoLauncher.Services;

namespace ParaisoLauncher.ViewModels;

/// <summary>
/// Settings page: game directory, launcher preferences, language, update
/// check and maintenance actions (verify files / repair installation).
/// </summary>
public partial class SettingsViewModel : ViewModelBase
{
    private const string WindowsRunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
    private const string StartupValueName = "ParaisoLauncher";

    private readonly ISettingsService _settings;
    private readonly IGameService _game;
    private readonly IUpdateService _updates;

    // ----- Game settings ----------------------------------------------------

    [ObservableProperty]
    private string _gtaDirectory = "";

    [ObservableProperty]
    private bool _closeOnLaunch;

    [ObservableProperty]
    private string _language = "English";

    public string[] Languages { get; } = { "English", "Español" };

    // ----- Launcher settings --------------------------------------------------

    [ObservableProperty]
    private bool _runOnStartup;

    [ObservableProperty]
    private bool _checkUpdatesOnStartup;

    [ObservableProperty]
    private bool _enableAnimations;

    [ObservableProperty]
    private bool _enableSounds;

    // ----- Status / about -----------------------------------------------------

    [ObservableProperty]
    private string _statusMessage = "";

    [ObservableProperty]
    private string _updateMessage = "You are running the latest version.";

    [ObservableProperty]
    private bool _isBusy;

    /// <summary>True when the chosen directory contains gta_sa.exe.</summary>
    public bool IsGtaDetected => _game.IsValidGtaDirectory(GtaDirectory);

    /// <summary>True when the chosen directory also contains samp.exe.</summary>
    public bool IsSampDetected => _game.IsSampInstalled(GtaDirectory);

    public string LauncherVersion => $"v{_updates.CurrentVersion}";

    public SettingsViewModel(ISettingsService settings, IGameService game, IUpdateService updates)
    {
        _settings = settings;
        _game = game;
        _updates = updates;

        var s = settings.Settings;
        GtaDirectory = s.GtaDirectory;
        CloseOnLaunch = s.CloseOnLaunch;
        CheckUpdatesOnStartup = s.CheckUpdatesOnStartup;
        RunOnStartup = s.RunOnStartup;
        EnableAnimations = s.EnableAnimations;
        EnableSounds = s.EnableSounds;
        Language = s.Language;

        // Auto-detect the game on first run.
        if (string.IsNullOrWhiteSpace(GtaDirectory))
            GtaDirectory = game.DetectGtaDirectory() ?? "";
    }

    partial void OnGtaDirectoryChanged(string value)
    {
        OnPropertyChanged(nameof(IsGtaDetected));
        OnPropertyChanged(nameof(IsSampDetected));
        Persist();
    }

    partial void OnCloseOnLaunchChanged(bool value) => Persist();
    partial void OnCheckUpdatesOnStartupChanged(bool value) => Persist();
    partial void OnEnableAnimationsChanged(bool value) => Persist();
    partial void OnEnableSoundsChanged(bool value) => Persist();
    partial void OnLanguageChanged(string value) => Persist();

    partial void OnRunOnStartupChanged(bool value)
    {
        ApplyStartupRegistration(value);
        Persist();
    }

    private void Persist()
    {
        var s = _settings.Settings;
        s.GtaDirectory = GtaDirectory;
        s.CloseOnLaunch = CloseOnLaunch;
        s.CheckUpdatesOnStartup = CheckUpdatesOnStartup;
        s.RunOnStartup = RunOnStartup;
        s.EnableAnimations = EnableAnimations;
        s.EnableSounds = EnableSounds;
        s.Language = Language;
        _settings.Save();
    }

    /// <summary>Registers/unregisters the launcher in the Windows Run key.</summary>
    private static void ApplyStartupRegistration(bool enable)
    {
        try
        {
            using var key = Registry.CurrentUser.CreateSubKey(WindowsRunKey);
            if (enable)
                key.SetValue(StartupValueName, $"\"{Environment.ProcessPath}\"");
            else
                key.DeleteValue(StartupValueName, throwOnMissingValue: false);
        }
        catch
        {
            // Startup registration is best-effort; never crash over it.
        }
    }

    /// <summary>Lets the user pick the GTA San Andreas installation folder.</summary>
    [RelayCommand]
    private void BrowseGtaDirectory()
    {
        var dialog = new OpenFolderDialog { Title = "Select your GTA San Andreas folder" };
        if (dialog.ShowDialog() == true)
        {
            GtaDirectory = dialog.FolderName;
            StatusMessage = IsGtaDetected
                ? "GTA San Andreas detected."
                : "gta_sa.exe was not found in that folder.";
        }
    }

    /// <summary>Re-runs auto-detection of the game installation.</summary>
    [RelayCommand]
    private void AutoDetect()
    {
        var detected = _game.DetectGtaDirectory();
        if (detected is not null)
        {
            GtaDirectory = detected;
            StatusMessage = "GTA San Andreas detected automatically.";
        }
        else
        {
            StatusMessage = "Could not detect GTA San Andreas. Please browse to it manually.";
        }
    }

    /// <summary>Verifies local game files against the update manifest.</summary>
    [RelayCommand]
    private async Task VerifyFilesAsync()
    {
        IsBusy = true;
        StatusMessage = "Verifying game files...";
        try
        {
            var missing = await _updates.VerifyFilesAsync(GtaDirectory);
            StatusMessage = missing == 0
                ? "All game files are valid."
                : $"{missing} file(s) need to be repaired.";
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>Manual update check from the About panel.</summary>
    [RelayCommand]
    private async Task CheckForUpdatesAsync()
    {
        IsBusy = true;
        UpdateMessage = "Checking for updates...";
        try
        {
            var result = await _updates.CheckForUpdatesAsync();
            UpdateMessage = result.UpdateAvailable
                ? $"Update {result.LatestVersion} is available!"
                : "You are running the latest version.";
        }
        finally
        {
            IsBusy = false;
        }
    }
}
