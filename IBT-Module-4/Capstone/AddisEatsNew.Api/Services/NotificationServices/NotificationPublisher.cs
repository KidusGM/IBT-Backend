using System.Net; using AddisEatsNew.Api.Models.Notifications;
namespace AddisEatsNew.Api.Services.NotificationServices;
public sealed class NotificationPublisher
{
    private readonly NotificationQueue _queue;
    public NotificationPublisher(NotificationQueue queue)=>_queue=queue;
    public Task PublishOrderPlacedAsync(string email,string orderNumber,CancellationToken ct=default)
    {
        var safe=WebUtility.HtmlEncode(orderNumber);
        return _queue.EnqueueAsync(new NotificationJob(Guid.NewGuid().ToString("N"),email,"OrderPlaced","Your AddisEats order confirmation",
            $"<p>Thank you. Your order <strong>{safe}</strong> has been received.</p>",
            $"Thank you. Your order {orderNumber} has been received.",true),ct).AsTask();
    }
}
