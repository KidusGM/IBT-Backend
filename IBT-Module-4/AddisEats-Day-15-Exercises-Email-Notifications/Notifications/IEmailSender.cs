namespace AddisEats_Day_5_RestaurantService.Notifications;

public interface IEmailSender
{
    Task SendAsync(EmailMessage message, string idempotencyKey, CancellationToken cancellationToken = default);
}
