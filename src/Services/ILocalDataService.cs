using ParaisoLauncher.Models;

namespace ParaisoLauncher.Services;

/// <summary>
/// Read access to the bundled local database (<c>Data/database.json</c>):
/// seed news, placeholder players and ping-graph seed values. Used wherever
/// live data (website API / SA:MP query) is not available yet, so the UI
/// always matches the approved design.
/// </summary>
public interface ILocalDataService
{
    /// <summary>Seed news entries, newest first.</summary>
    IReadOnlyList<NewsItem> GetNews();

    /// <summary>Entries for the News page "Announcements" side panel.</summary>
    IReadOnlyList<Announcement> GetAnnouncements();

    /// <summary>Frequently asked questions shown on the Support page.</summary>
    IReadOnlyList<FaqEntry> GetFaq();

    /// <summary>Placeholder entries for the "Recent Players" panel.</summary>
    IReadOnlyList<RecentPlayer> GetRecentPlayers();

    /// <summary>Initial samples for the ping graph so it isn't empty on startup.</summary>
    IReadOnlyList<int> GetPingSeed();
}
