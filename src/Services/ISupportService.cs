namespace ParaisoLauncher.Services;

/// <summary>Result of a support ticket submission.</summary>
public sealed record TicketResult(bool Success, string Message);

/// <summary>Sends support tickets to the website API.</summary>
public interface ISupportService
{
    /// <summary>Submits a ticket; returns a user-presentable result.</summary>
    Task<TicketResult> SendTicketAsync(string name, string email, string subject, string message,
        CancellationToken cancellationToken = default);
}
