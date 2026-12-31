using System.Security.Claims;
using AddisEats_Day_5_RestaurantService.Models;
using AddisEats_Day_5_RestaurantService.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats_Day_5_RestaurantService.Controllers;

[ApiController]
[Route("api/v1/orders")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly OrderService _orderService;

    public OrdersController(OrderService orderService) => _orderService = orderService;

    [HttpGet]
    [ProducesResponseType(typeof(List<Order>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public IActionResult GetOrders()
    {
        var customerId = GetUserId();
        return Ok(_orderService.GetForCustomer(customerId));
    }

    [HttpPost]
    [ProducesResponseType(typeof(Order), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public IActionResult CreateOrder(CreateOrderRequest request)
    {
        var customerId = GetUserId();
        var order = _orderService.Create(customerId, request.RestaurantId, request.TotalEtb);
        return StatusCode(StatusCodes.Status201Created, order);
    }

    private int GetUserId() => int.Parse(User.FindFirstValue("sub")!);
}

public record CreateOrderRequest(int RestaurantId, decimal TotalEtb);
