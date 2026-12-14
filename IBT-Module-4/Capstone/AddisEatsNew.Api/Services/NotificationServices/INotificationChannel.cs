using AddisEatsNew.Api.Models.Notifications;

namespace AddisEatsNew.Api.Services.NotificationServices;

public interface INotificationChannel
{
    Task SendAsync(NotificationJob job, CancellationToken cancellationToken);
}
