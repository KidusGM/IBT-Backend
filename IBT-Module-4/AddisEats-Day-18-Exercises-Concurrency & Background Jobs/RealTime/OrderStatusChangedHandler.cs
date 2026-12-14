using AddisEats_Day_5_RestaurantService.Hubs;
using Microsoft.AspNetCore.SignalR;

namespace AddisEats_Day_5_RestaurantService.RealTime;

public sealed class OrderStatusChangedHandler
{
    private readonly IHubContext<OrderHub> _hub;
    private readonly ILogger<OrderStatusChangedHandler> _logger;
    public OrderStatusChangedHandler(IHubContext<OrderHub> hub, ILogger<OrderStatusChangedHandler> logger)
    { _hub = hub; _logger = logger; }

    public async Task Handle(OrderStatusChangedEvent notification)
    {
        try
        {
            var dto = new OrderStatusDto(notification.OrderId, notification.Status, notification.ChangedAtUtc);
            await _hub.Clients.Group(OrderHub.GroupName(notification.OrderId)).SendAsync("OrderStatusChanged", dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to broadcast status for order {OrderId}", notification.OrderId);
        }
    }
}
