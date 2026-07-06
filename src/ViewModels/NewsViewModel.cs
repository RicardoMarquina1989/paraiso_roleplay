using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ParaisoLauncher.Models;
using ParaisoLauncher.Services;

namespace ParaisoLauncher.ViewModels;

/// <summary>
/// News page: full feed with expandable articles, the announcements side
/// panel and the live server status card.
/// </summary>
public partial class NewsViewModel : ViewModelBase
{
    private readonly INewsService _news;
    private readonly ILocalDataService _localData;
    private readonly ILinkService _links;
    private readonly LauncherConfig _config;

    public ObservableCollection<NewsItem> Items { get; } = new();
    public ObservableCollection<Announcement> Announcements { get; } = new();

    /// <summary>Shared live server status card (polled app-wide).</summary>
    public ServerStatusViewModel Status { get; }

    /// <summary>The article currently expanded to show its full text.</summary>
    [ObservableProperty]
    private NewsItem? _selectedItem;

    [ObservableProperty]
    private bool _isLoading;

    public NewsViewModel(
        INewsService news,
        ILocalDataService localData,
        ILinkService links,
        LauncherConfig config,
        ServerStatusViewModel status)
    {
        _news = news;
        _localData = localData;
        _links = links;
        _config = config;
        Status = status;
    }

    public override async Task OnActivatedAsync()
    {
        // Refresh the shared status card immediately in case no other page
        // has polled yet (e.g. when News is the first page opened).
        _ = Status.RefreshAsync();

        IsLoading = true;
        try
        {
            var items = await _news.GetLatestAsync();
            Items.Clear();
            foreach (var item in items)
                Items.Add(item);

            Announcements.Clear();
            foreach (var announcement in _localData.GetAnnouncements())
                Announcements.Add(announcement);
        }
        finally
        {
            IsLoading = false;
        }
    }

    /// <summary>Expands the clicked article (clicking again collapses it).</summary>
    [RelayCommand]
    private void ToggleItem(NewsItem? item) =>
        SelectedItem = ReferenceEquals(SelectedItem, item) ? null : item;

    /// <summary>Older news lives on the forums until the API serves paging.</summary>
    [RelayCommand]
    private void ViewOlder() => _links.OpenUrl(_config.Links.Forums);

    [RelayCommand]
    private void ViewAllAnnouncements() => _links.OpenUrl(_config.Links.Forums);
}
