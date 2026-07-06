using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ParaisoLauncher.Models;
using ParaisoLauncher.Services;

namespace ParaisoLauncher.ViewModels;

/// <summary>
/// Support page: FAQ, the contact-support ticket form and the help channel
/// shortcuts (Discord / forums).
/// </summary>
public partial class SupportViewModel : ViewModelBase
{
    private readonly LauncherConfig _config;
    private readonly ILinkService _links;
    private readonly ISupportService _support;
    private readonly ILocalDataService _localData;

    public ObservableCollection<FaqEntry> Faq { get; } = new();

    // ----- Ticket form ---------------------------------------------------------

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SendTicketCommand))]
    private string _ticketName = "";

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SendTicketCommand))]
    private string _ticketEmail = "";

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SendTicketCommand))]
    private string _ticketSubject = "";

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SendTicketCommand))]
    private string _ticketMessage = "";

    /// <summary>Feedback line under the send button.</summary>
    [ObservableProperty]
    private string _ticketStatus = "";

    [ObservableProperty]
    private bool _ticketSucceeded;

    [ObservableProperty]
    private bool _isSending;

    public SupportViewModel(
        LauncherConfig config,
        ILinkService links,
        ISupportService support,
        ILocalDataService localData)
    {
        _config = config;
        _links = links;
        _support = support;
        _localData = localData;
    }

    public override Task OnActivatedAsync()
    {
        if (Faq.Count == 0)
        {
            foreach (var entry in _localData.GetFaq())
                Faq.Add(entry);
        }
        return Task.CompletedTask;
    }

    private bool CanSendTicket() =>
        !IsSending
        && !string.IsNullOrWhiteSpace(TicketName)
        && !string.IsNullOrWhiteSpace(TicketEmail)
        && !string.IsNullOrWhiteSpace(TicketSubject)
        && !string.IsNullOrWhiteSpace(TicketMessage);

    /// <summary>Submits the ticket to the website API.</summary>
    [RelayCommand(CanExecute = nameof(CanSendTicket))]
    private async Task SendTicketAsync()
    {
        IsSending = true;
        TicketStatus = "Sending...";
        try
        {
            var result = await _support.SendTicketAsync(TicketName, TicketEmail, TicketSubject, TicketMessage);
            TicketSucceeded = result.Success;
            TicketStatus = result.Message;

            if (result.Success)
            {
                TicketSubject = "";
                TicketMessage = "";
            }
        }
        finally
        {
            IsSending = false;
        }
    }

    [RelayCommand] private void OpenSupport() => _links.OpenUrl(_config.Links.Support);
    [RelayCommand] private void OpenDiscord() => _links.OpenUrl(_config.Links.Discord);
    [RelayCommand] private void OpenForums() => _links.OpenUrl(_config.Links.Forums);
    [RelayCommand] private void OpenRules() => _links.OpenUrl(_config.Links.Rules);

    /// <summary>Full FAQ collection lives on the forums.</summary>
    [RelayCommand] private void ViewAllFaqs() => _links.OpenUrl(_config.Links.Forums);
}
