using System.Security.Claims;
using AddisEats_Day_5_RestaurantService.Authorization;
using AddisEats_Day_5_RestaurantService.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace AddisEats_Day_5_RestaurantService.Hubs;

[Authorize]
public sealed class OrderHub : Hub
{
    private readonly OrderService _orders;
    private readonly IAuthorizationService _authorization;
    private readonly ILogger<OrderHub> _logger;

    public OrderHub(OrderService orders, IAuthorizationService authorization, ILogger<OrderHub> logger)
    { _orders = orders; _authorization = authorization; _logger = logger; }

    public static string GroupName(int orderId) => $"order-{orderId}";

    public async Task Watch(int orderId)
    {
        if (orderId <= 0) throw new HubException("A valid order ID is required.");
        var order = _orders.GetById(orderId);
        if (order is null) throw new HubException("Order not found.");
        var result = await _authorization.AuthorizeAsync(Context.User!, order, new OrderAccessRequirement());
        if (!result.Succeeded)
        {
            _logger.LogWarning("User {UserId} denied Watch for order {OrderId}",
                Context.User?.FindFirstValue(ClaimTypes.NameIdentifier) ?? Context.User?.FindFirstValue("sub"), orderId);
            throw new HubException("You are not allowed to watch this order.");
        }
        await Groups.AddToGroupAsync(Context.ConnectionId, GroupName(orderId));
    }

    public Task StopWatching(int orderId) => Groups.RemoveFromGroupAsync(Context.ConnectionId, GroupName(orderId));
}
