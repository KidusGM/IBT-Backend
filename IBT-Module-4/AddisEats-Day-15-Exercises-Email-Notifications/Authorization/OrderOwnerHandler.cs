using System.Security.Claims;
using AddisEats_Day_5_RestaurantService.Models;
using Microsoft.AspNetCore.Authorization;

namespace AddisEats_Day_5_RestaurantService.Authorization;

public sealed class OrderOwnerHandler : AuthorizationHandler<OrderAccessRequirement, Order>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        OrderAccessRequirement requirement,
        Order resource)
    {
        var subject = context.User.FindFirstValue(ClaimTypes.NameIdentifier)
                      ?? context.User.FindFirstValue("sub");

        if (int.TryParse(subject, out var userId) &&
            userId == resource.CustomerId)
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}
