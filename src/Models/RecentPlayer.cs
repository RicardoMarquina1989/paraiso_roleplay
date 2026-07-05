namespace ParaisoLauncher.Models;

/// <summary>
/// A player entry shown in the "Recent Players" panel.
/// Live entries come from the SA:MP query (no avatar); placeholder entries
/// from the local database include a bundled avatar image.
/// </summary>
public sealed class RecentPlayer
{
    public string Name { get; init; } = "";

    /// <summary>Pack URI of the avatar image, or null to show the generic icon.</summary>
    public string? Avatar { get; init; }
}
