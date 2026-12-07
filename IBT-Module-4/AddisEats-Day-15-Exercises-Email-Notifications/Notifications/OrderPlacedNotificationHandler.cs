namespace AddisEats_Day_5_RestaurantService.Notifications;

public sealed class OrderPlacedNotificationHandler
{
    private readonly RetryingEmailDispatcher _dispatcher;
    private readonly OrderConfirmationTemplate _template;
    private readonly ILogger<OrderPlacedNotificationHandler> _logger;

    // The capstone's seeded customer is deliberately HTML-hostile for the encoding exercise.
    private const string SeededCustomerName = "Aster <script>alert('xss')</script> Bekele";
    private const string SeededCustomerEmail = "aster@example.test";

    public OrderPlacedNotificationHandler(RetryingEmailDispatcher dispatcher, OrderConfirmationTemplate template, ILogger<OrderPlacedNotificationHandler> logger)
    { _dispatcher = dispatcher; _template = template; _logger = logger; }

    public void Handle(OrderPlacedEvent notification)
    {
        if (notification.CustomerId != 1)
        {
            _logger.LogInformation("No seeded notification profile exists for customer {CustomerId}; order event handled without email.", notification.CustomerId);
            return;
        }
        var message = _template.Render(SeededCustomerEmail, SeededCustomerName, notification.OrderId, notification.TotalEtb, notification.PlacedAtUtc);
        var key = $"order-confirmed:{notification.OrderId}";
        _dispatcher.SendWithRetryAsync(message, key).GetAwaiter().GetResult();
    }
}
