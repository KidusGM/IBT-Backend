using AddisEatsNew.Api.Authorization;
using AddisEatsNew.Api.Services.OrderServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace AddisEatsNew.Api.HUBs;

[Authorize]
public sealed class OrderHub : Hub
{
    private readonly IOrderServices _orders;
    private readonly IAuthorizationService _authorization;

    public OrderHub(IOrderServices orders, IAuthorizationService authorization)
    {
        _orders = orders;
        _authorization = authorization;
    }

    public async Task Watch(int orderId)
    {
        var order = _orders.GetById(orderId);
        if (order is null)
            throw new HubException("ORDER_NOT_FOUND");

        var decision = await _authorization.AuthorizeAsync(
            Context.User!, order, "OrderOwner");

        if (!decision.Succeeded)
            throw new HubException("ORDER_ACCESS_DENIED");

        await Groups.AddToGroupAsync(Context.ConnectionId, GroupName(orderId));
    }

    public Task StopWatching(int orderId) =>
        Groups.RemoveFromGroupAsync(Context.ConnectionId, GroupName(orderId));

    public static string GroupName(int orderId) => $"order-{orderId}";
}
