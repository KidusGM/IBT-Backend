using System.Security.Claims;
using AddisEats_Day_5_RestaurantService.Authorization;
using AddisEats_Day_5_RestaurantService.Models;
using AddisEats_Day_5_RestaurantService.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace AddisEats_Day_5_RestaurantService.Controllers;

[ApiController]
[Route("api/v1/orders")]
[Authorize]
[EnableRateLimiting("orders")]
public class OrdersController : ControllerBase
{
    private readonly OrderService _orderService;
    private readonly IAuthorizationService _authorizationService;

    public OrdersController(
        OrderService orderService,
        IAuthorizationService authorizationService)
    {
        _orderService = orderService;
        _authorizationService = authorizationService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<Order>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public IActionResult GetOrders()
    {
        if (User.IsInRole("Restaurant"))
        {
            var restaurantId = GetRestaurantId();

            if (restaurantId is null)
                return Forbid();

            return Ok(_orderService.GetForRestaurant(restaurantId.Value));
        }

        return Ok(_orderService.GetForCustomer(GetUserId()));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(Order), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetOne(int id)
    {
        var order = _orderService.GetById(id);

        if (order is null)
            return NotFound(new { Message = "Order not found." });

        var result = await _authorizationService.AuthorizeAsync(
            User,
            order,
            new OrderAccessRequirement());

        if (!result.Succeeded)
            return Forbid();

        return Ok(order);
    }

    [HttpPost]
    [ProducesResponseType(typeof(Order), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public IActionResult CreateOrder(CreateOrderRequest request)
    {
        if (!User.IsInRole("Customer"))
            return Forbid();

        var customerId = GetUserId();

        // The API does not accept a client-supplied total. This capstone's
        // request currently has no line-item model, so the server records 0 ETB
        // until item quantities/prices are implemented and calculated server-side.
        var order = _orderService.Create(
            customerId,
            request.RestaurantId,
            totalEtb: 0m);

        return StatusCode(StatusCodes.Status201Created, order);
    }


    // Demo endpoint for the restaurant assigned to the order to change its status.
    [HttpPatch("{id:int}/status")]
    [ProducesResponseType(typeof(Order), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateStatus(int id, UpdateOrderStatusRequest request)
    {
        if (!User.IsInRole("Restaurant")) return Forbid();
        var order = _orderService.GetById(id);
        if (order is null) return NotFound(new { Message = "Order not found." });
        var access = await _authorizationService.AuthorizeAsync(User, order, new OrderAccessRequirement());
        if (!access.Succeeded) return Forbid();
        var allowed = new[] { "Pending", "Accepted", "Preparing", "Ready", "OutForDelivery", "Delivered", "Cancelled" };
        if (!allowed.Contains(request.Status, StringComparer.OrdinalIgnoreCase))
            return BadRequest(new { Message = "Unsupported order status." });
        var updated = await _orderService.UpdateStatusAsync(id, request.Status);
        return Ok(updated);
    }

    private int GetUserId() =>
        int.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub")!);

    private int? GetRestaurantId()
    {
        var value = User.FindFirstValue("restaurant_id");

        return int.TryParse(value, out var id) ? id : null;
    }
}

public record CreateOrderRequest(int RestaurantId);

public record UpdateOrderStatusRequest(string Status);
