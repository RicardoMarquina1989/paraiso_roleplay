namespace ParaisoLauncher.Models;

/// <summary>An entry in the News page "Announcements" side panel.</summary>
public sealed class Announcement
{
    public string Title { get; init; } = "";
    public string Subtitle { get; init; } = "";
    public DateTimeOffset PublishedAt { get; init; }

    /// <summary>Segoe MDL2 glyph shown in the entry's icon tile.</summary>
    public string Icon { get; init; } = "";

    /// <summary>Human friendly "4 DAYS AGO" style timestamp.</summary>
    public string PublishedAgo
    {
        get
        {
            var delta = DateTimeOffset.UtcNow - PublishedAt;
            if (delta.TotalHours < 24) return Ago(Math.Max(1, (int)delta.TotalHours), "HOUR");
            if (delta.TotalDays < 14) return Ago((int)delta.TotalDays, "DAY");
            return Ago((int)(delta.TotalDays / 7), "WEEK");
        }
    }

    private static string Ago(int value, string unit) =>
        value == 1 ? $"1 {unit} AGO" : $"{value} {unit}S AGO";
}

/// <summary>A question/answer pair on the Support page.</summary>
public sealed class FaqEntry
{
    public string Question { get; init; } = "";
    public string Answer { get; init; } = "";
}
