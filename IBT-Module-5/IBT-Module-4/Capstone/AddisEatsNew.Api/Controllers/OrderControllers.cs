using System.Security.Claims;
using AddisEatsNew.Api.DTOs;
using AddisEatsNew.Api.Models;
using AddisEatsNew.Api.Common;
using AddisEatsNew.Api.Services.OrderServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using AddisEatsNew.Api.Authorization;
using AddisEatsNew.Api.Services.MenuItemServices;
using AddisEatsNew.Api.Services.NotificationServices;
namespace AddisEatsNew.Api.Controllers;
[ApiController, Route("api/v1/orders"), Authorize, EnableRateLimiting("orders")]
public class OrderControllers : ControllerBase
{
    private readonly IOrderServices _orders; private readonly IAuthorizationService _authorization; private readonly IMenuItemServices _menu; private readonly NotificationPublisher _notifications;
    public OrderControllers(IOrderServices orders, IAuthorizationService authorization, IMenuItemServices menu, NotificationPublisher notifications) { _orders=orders; _authorization=authorization; _menu=menu; _notifications=notifications; }
    [HttpGet("{id:int}")]
    [ProducesResponseType(401),ProducesResponseType(403)]
    public async Task<IActionResult> GetById(int id)
    {
        var order=_orders.GetById(id); if(order is null) return NotFound();
        var allowed=await _authorization.AuthorizeAsync(User,order,"OrderOwner");
        return allowed.Succeeded ? Ok(order) : Forbid();
    }
    [HttpPost]
    [ProducesResponseType(201),ProducesResponseType(400),ProducesResponseType(401)]
    public IActionResult CreateOrder([FromBody] CreateOrderDTO dto)
    {
        var userId=User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        if(!int.TryParse(userId,out var id)) return Unauthorized();
        // Customer identity comes from the validated token, never from client-supplied identity fields.
        var item=_menu.GetById(dto.MenuItemId);
        if(item is null) return NotFound(new { error="MENU_ITEM_NOT_FOUND" });
        var safe=dto with {
            CustomerName=User.Identity?.Name ?? "Customer",
            CustomerPhone=User.FindFirstValue("phone") ?? "",
            TotalAmount=decimal.Round(item.Price*dto.Quantity*1.15m,2)
        };
        var result=_orders.CreateOrder(safe,id);
        if(!result.IsSuccess) return Problem(title:result.Error?.Message,statusCode:result.Error?.Status,detail:result.Error?.Code);
        // Non-blocking bounded queue write. The queued job contains data only, never HttpContext or its request token.
        _notifications.PublishOrderPlaced(User.FindFirstValue("email"), User.FindFirstValue("phone"), result.Value!.Id.ToString());
        return CreatedAtAction(nameof(GetById),new { id=result.Value!.Id },result.Value);
    }
}
