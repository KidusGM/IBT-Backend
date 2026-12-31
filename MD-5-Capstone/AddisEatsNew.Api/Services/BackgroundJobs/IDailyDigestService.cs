using AddisEatsNew.Api.Models.Notifications;

namespace AddisEatsNew.Api.Services.BackgroundJobs;

public interface IDailyDigestService
{
    Task<NotificationJob?> CreateAsync(CancellationToken cancellationToken);
}
