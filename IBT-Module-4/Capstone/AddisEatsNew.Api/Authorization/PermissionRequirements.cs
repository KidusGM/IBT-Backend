using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using AddisEatsNew.Api.Models;
namespace AddisEatsNew.Api.Authorization;
public sealed class OrderOwnerRequirement : IAuthorizationRequirement { }
public sealed class OrderOwnerHandler : AuthorizationHandler<OrderOwnerRequirement, Order>
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, OrderOwnerRequirement requirement, Order resource)
    {
        var id=context.User.FindFirstValue(ClaimTypes.NameIdentifier) ?? context.User.FindFirstValue("sub");
        if(context.User.IsInRole("Admin") || (int.TryParse(id,out var userId) && resource.CustomerUserId==userId))
            context.Succeed(requirement);
        return Task.CompletedTask;
    }
}
public sealed class RestaurantOwnerRequirement : IAuthorizationRequirement { }
public sealed class RestaurantOwnerHandler : AuthorizationHandler<RestaurantOwnerRequirement, int>
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, RestaurantOwnerRequirement requirement, int restaurantId)
    {
        if(context.User.IsInRole("Admin") || context.User.IsInRole("RestaurantOwner") && context.User.HasClaim("restaurant_id",restaurantId.ToString()))
            context.Succeed(requirement);
        return Task.CompletedTask;
    }
}
