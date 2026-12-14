using System.Net;
using AddisEatsNew.Api.Models.Notifications;

namespace AddisEatsNew.Api.Services.NotificationServices;

public sealed class NotificationPublisher
{
    private readonly NotificationQueue _queue;
    private readonly ILogger<NotificationPublisher> _logger;

    public NotificationPublisher(NotificationQueue queue, ILogger<NotificationPublisher> logger)
    {
        _queue = queue;
        _logger = logger;
    }

    public void PublishOrderPlaced(string? email, string? phone, string orderNumber)
    {
        var safeNumber = WebUtility.HtmlEncode(orderNumber);
        if (!string.IsNullOrWhiteSpace(email))
        {
            var emailJob = new NotificationJob(Guid.NewGuid().ToString("N"), BackgroundJobKind.Email,
                email, "OrderPlaced", "Your AddisEats order confirmation",
                $"<p>Thank you. Your order <strong>{safeNumber}</strong> has been received.</p>",
                $"Thank you. Your order {orderNumber} has been received.", true);
            if (!_queue.TryEnqueue(emailJob)) _logger.LogWarning("Email queue full; order confirmation {OrderNumber} was not queued", orderNumber);
        }

        if (!string.IsNullOrWhiteSpace(phone))
        {
            var smsJob = new NotificationJob(Guid.NewGuid().ToString("N"), BackgroundJobKind.Sms,
                phone, "OrderPlaced", "", "", $"AddisEats: your order {orderNumber} has been received.", true);
            if (!_queue.TryEnqueue(smsJob)) _logger.LogWarning("SMS queue full; order confirmation {OrderNumber} was not queued", orderNumber);
        }
    }
}
