namespace ParaisoLauncher.Models;

/// <summary>Category of a news entry coming from the website API.</summary>
public enum NewsCategory
{
    Update,
    Announcement,
    Changelog,
    Maintenance,
    Event
}

/// <summary>
/// A single news/announcement entry displayed on the Home and News pages.
/// Fetched from the website API by <see cref="Services.NewsService"/>.
/// </summary>
public sealed class NewsItem
{
    public string Title { get; init; } = "";
    public string Summary { get; init; } = "";
    public string Body { get; init; } = "";
    public NewsCategory Category { get; init; } = NewsCategory.Announcement;
    public DateTimeOffset PublishedAt { get; init; }

    /// <summary>Optional image shown next to the entry (absolute URL).</summary>
    public string? ImageUrl { get; init; }

    /// <summary>Optional link opened when the entry is clicked.</summary>
    public string? Url { get; init; }

    /// <summary>Human friendly "2 hours ago" style timestamp.</summary>
    public string PublishedAgo
    {
        get
        {
            var delta = DateTimeOffset.UtcNow - PublishedAt;
            if (delta.TotalMinutes < 1) return "JUST NOW";
            if (delta.TotalHours < 1) return Ago((int)delta.TotalMinutes, "MINUTE");
            if (delta.TotalDays < 1) return Ago((int)delta.TotalHours, "HOUR");
            if (delta.TotalDays < 30) return Ago((int)delta.TotalDays, "DAY");
            return PublishedAt.ToLocalTime().ToString("dd MMM yyyy").ToUpperInvariant();
        }
    }

    public string CategoryLabel => Category.ToString().ToUpperInvariant();

    private static string Ago(int value, string unit) =>
        value == 1 ? $"1 {unit} AGO" : $"{value} {unit}S AGO";
}
