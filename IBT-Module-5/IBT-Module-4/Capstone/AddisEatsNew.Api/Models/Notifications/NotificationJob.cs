namespace AddisEatsNew.Api.Models.Notifications;

public enum BackgroundJobKind
{
    Email,
    Sms,
    DailyDigest,
    OrphanFileSweep
}

// Deliberately contains data only. Request CancellationTokens are never captured by queued jobs.
public sealed record NotificationJob(
    string IdempotencyKey,
    BackgroundJobKind Kind,
    string To = "",
    string EventName = "",
    string Subject = "",
    string HtmlBody = "",
    string TextBody = "",
    bool Transactional = false);
