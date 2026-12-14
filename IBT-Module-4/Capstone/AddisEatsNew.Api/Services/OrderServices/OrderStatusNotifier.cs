using AddisEatsNew.Api.DTOs;
using AddisEatsNew.Api.HUBs;
using Microsoft.AspNetCore.SignalR;

namespace AddisEatsNew.Api.Services.OrderServices;

public sealed class OrderStatusNotifier
{
    private readonly IHubContext<OrderHub> _hub;
    public OrderStatusNotifier(IHubContext<OrderHub> hub) => _hub = hub;

    public Task PublishAsync(int orderId, string status, string change, CancellationToken cancellationToken = default)
    {
        // Only a deliberately minimal change DTO is sent; never serialize the Order entity.
        var payload = new OrderStatusChangedDTO(orderId, status, change, DateTime.UtcNow);
        return _hub.Clients.Group(OrderHub.GroupName(orderId))
            .SendAsync("OrderStatusChanged", payload, cancellationToken);
    }
}
