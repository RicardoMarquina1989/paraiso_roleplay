using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using ParaisoLauncher.Models;

namespace ParaisoLauncher.Services;

/// <summary>
/// Loads <c>Data/database.json</c> (shipped next to the executable) once and
/// serves its content. News timestamps are stored as "hours ago" offsets so
/// the demo data never looks stale.
/// </summary>
public sealed class LocalDataService : ILocalDataService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() },
    };

    private readonly DatabaseFile _db;

    public LocalDataService()
    {
        _db = Load();
    }

    public IReadOnlyList<NewsItem> GetNews() =>
        _db.News
           .Select(n => new NewsItem
           {
               Title = n.Title,
               Summary = n.Summary,
               Body = n.Body,
               Category = n.Category,
               PublishedAt = DateTimeOffset.UtcNow.AddHours(-n.HoursAgo),
               ImageUrl = n.Image,
           })
           .OrderByDescending(n => n.PublishedAt)
           .ToList();

    public IReadOnlyList<Announcement> GetAnnouncements() =>
        _db.Announcements
           .Select(a => new Announcement
           {
               Title = a.Title,
               Subtitle = a.Subtitle,
               Icon = a.Icon,
               PublishedAt = DateTimeOffset.UtcNow.AddHours(-a.HoursAgo),
           })
           .ToList();

    public IReadOnlyList<FaqEntry> GetFaq() =>
        _db.Faq
           .Select(f => new FaqEntry { Question = f.Question, Answer = f.Answer })
           .ToList();

    public IReadOnlyList<RecentPlayer> GetRecentPlayers() =>
        _db.RecentPlayers
           .Select(p => new RecentPlayer { Name = p.Name, Avatar = p.Avatar })
           .ToList();

    public IReadOnlyList<int> GetPingSeed() => _db.PingSeed;

    private static DatabaseFile Load()
    {
        try
        {
            var path = Path.Combine(AppContext.BaseDirectory, "Data", "database.json");
            if (File.Exists(path))
            {
                var db = JsonSerializer.Deserialize<DatabaseFile>(File.ReadAllText(path), JsonOptions);
                if (db is not null)
                    return db;
            }
        }
        catch
        {
            // A broken data file must not stop the launcher — run with empty data.
        }

        return new DatabaseFile();
    }

    // ----- JSON shape of Data/database.json ---------------------------------

    private sealed class DatabaseFile
    {
        public List<NewsEntry> News { get; set; } = new();
        public List<AnnouncementEntry> Announcements { get; set; } = new();
        public List<FaqFileEntry> Faq { get; set; } = new();
        public List<PlayerEntry> RecentPlayers { get; set; } = new();
        public List<int> PingSeed { get; set; } = new();
    }

    private sealed class NewsEntry
    {
        public string Title { get; set; } = "";
        public string Summary { get; set; } = "";
        public string Body { get; set; } = "";
        public NewsCategory Category { get; set; } = NewsCategory.Announcement;
        public double HoursAgo { get; set; }
        public string? Image { get; set; }
    }

    private sealed class AnnouncementEntry
    {
        public string Title { get; set; } = "";
        public string Subtitle { get; set; } = "";
        public string Icon { get; set; } = "";
        public double HoursAgo { get; set; }
    }

    private sealed class FaqFileEntry
    {
        public string Question { get; set; } = "";
        public string Answer { get; set; } = "";
    }

    private sealed class PlayerEntry
    {
        public string Name { get; set; } = "";
        public string? Avatar { get; set; }
    }
}
