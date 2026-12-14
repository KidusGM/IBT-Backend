using System.Security.Claims;
using AddisEats_Day_5_RestaurantService.Models;
using AddisEats_Day_5_RestaurantService.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats_Day_5_RestaurantService.Controllers;

[ApiController]
[Route("api/v1/restaurants")]
[Authorize]
public class RestaurantsController : ControllerBase
{
    private readonly IRestaurantService _restaurantService;

    public RestaurantsController(IRestaurantService restaurantService)
    {
        _restaurantService = restaurantService;
    }

    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult GetRestaurants(
        string? area,
        int page = 1,
        int limit = 5)
    {
        if (page < 1)
            return BadRequest("Page must be greater than 0.");

        // Never allow callers to request an unbounded page.
        limit = Math.Clamp(limit, 1, 100);

        var restaurants = _restaurantService
            .Search(area, page, limit)
            .Select(r => r.ToDto())
            .ToList();

        return Ok(new
        {
            Page = page,
            Limit = limit,
            Total = _restaurantService.Count(area),
            Restaurants = restaurants
        });
    }

    [HttpGet("{restaurantId:int}/menu")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult GetRestaurantMenu(int restaurantId)
    {
        var restaurant = _restaurantService.GetById(restaurantId);

        if (restaurant == null)
        {
            return NotFound(new
            {
                Message = "Restaurant not found."
            });
        }

        return Ok(_restaurantService.GetMenu(restaurantId));
    }

    [HttpPost("{restaurantId:int}/menu")]
    [Authorize(Roles = "Restaurant")]
    [Authorize(Policy = "VerifiedRestaurant")]
    [ProducesResponseType(typeof(MenuItem), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult CreateMenuItem(
        int restaurantId,
        CreateMenuItemRequest request)
    {
        var restaurant = _restaurantService.GetById(restaurantId);

        if (restaurant is null)
            return NotFound(new { Message = "Restaurant not found." });

        var ownerRestaurantId =
            User.FindFirstValue("restaurant_id");

        if (!int.TryParse(ownerRestaurantId, out var id) ||
            id != restaurantId)
        {
            return Forbid();
        }

        if (string.IsNullOrWhiteSpace(request.Name) ||
            request.PriceEtb <= 0)
        {
            return BadRequest(
                "Menu name is required and price must be greater than 0.");
        }

        var item = _restaurantService.AddMenuItem(
            restaurantId,
            request.Name,
            request.PriceEtb);

        return StatusCode(
            StatusCodes.Status201Created,
            item);
    }
}
