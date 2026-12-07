using System.Security.Claims;
using AddisEats_Day_5_RestaurantService.Models;
using Microsoft.AspNetCore.Authorization;

namespace AddisEats_Day_5_RestaurantService.Authorization;

public sealed class RestaurantOrderHandler : AuthorizationHandler<OrderAccessRequirement, Order>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        OrderAccessRequirement requirement,
        Order resource)
    {
        if (!context.User.IsInRole("Restaurant"))
            return Task.CompletedTask;

        var restaurantId = context.User.FindFirstValue("restaurant_id");

        if (int.TryParse(restaurantId, out var id) &&
            id == resource.RestaurantId)
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}
