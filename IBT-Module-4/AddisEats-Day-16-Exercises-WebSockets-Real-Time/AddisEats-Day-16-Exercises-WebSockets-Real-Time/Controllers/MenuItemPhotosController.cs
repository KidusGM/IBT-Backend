using System.Security.Claims;
using AddisEats_Day_5_RestaurantService.Models;
using AddisEats_Day_5_RestaurantService.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats_Day_5_RestaurantService.Controllers;

[ApiController]
[Route("api/v1/menu-items")]
[Authorize(Roles = "Restaurant")]
[Authorize(Policy = "VerifiedRestaurant")]
public sealed class MenuItemPhotosController : ControllerBase
{
    private readonly IRestaurantService _restaurants;
    private readonly IFileStorage _storage;

    public MenuItemPhotosController(IRestaurantService restaurants, IFileStorage storage)
    {
        _restaurants = restaurants;
        _storage = storage;
    }

    [HttpPost("{id:int}/photo")]
    [RequestSizeLimit(5 * 1024 * 1024)]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status413PayloadTooLarge)]
    [ProducesResponseType(StatusCodes.Status415UnsupportedMediaType)]
    public async Task<IActionResult> UploadPhoto(int id, IFormFile file, CancellationToken cancellationToken)
    {
        var item = _restaurants.GetMenuItemById(id);
        if (item is null) return NotFound(new { code = "MENU_ITEM_NOT_FOUND" });

        var restaurantClaim = User.FindFirstValue("restaurant_id");
        if (!int.TryParse(restaurantClaim, out var ownerRestaurantId) ||
            ownerRestaurantId != item.RestaurantId)
            return Forbid();

        if (file is null)
            return BadRequest(new { code = "UPLOAD_FILE_REQUIRED" });

        var validationCode = UploadValidation.Validate(file, out var extension, out var contentType);
        if (validationCode is not null)
            return BadRequest(new { code = validationCode });

        await using var input = file.OpenReadStream();
        if (!UploadValidation.HasValidSignature(input, contentType))
            return BadRequest(new { code = "UPLOAD_SIGNATURE_INVALID" });

        var generatedName = $"{Guid.NewGuid():N}{extension}";
        var originalName = Path.GetFileName(file.FileName);

        // Rewind is essential: signature validation read the stream header.
        input.Position = 0;
        await _storage.SaveAsync(generatedName, input, cancellationToken);

        var oldFile = item.PhotoFileName;
        item.PhotoFileName = generatedName;
        item.PhotoOriginalName = originalName;
        item.PhotoContentType = contentType;

        // Replacement cleanup occurs only after the new file is safely stored.
        if (!string.IsNullOrWhiteSpace(oldFile))
            await _storage.DeleteAsync(oldFile, cancellationToken);

        return CreatedAtAction(nameof(ReadPhoto), new { id }, new
        {
            menuItemId = id,
            originalFileName = originalName,
            photoUrl = Url.Action(nameof(ReadPhoto), "MenuItemPhotos", new { id })
        });
    }

    [HttpGet("{id:int}/photo")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult ReadPhoto(int id)
    {
        var item = _restaurants.GetMenuItemById(id);
        if (item?.PhotoFileName is null || item.PhotoContentType is null)
            return NotFound(new { code = "MENU_PHOTO_NOT_FOUND" });

        var stream = _storage.OpenRead(item.PhotoFileName);
        if (stream is null) return NotFound(new { code = "MENU_PHOTO_NOT_FOUND" });

        Response.Headers.CacheControl = "public, max-age=3600";
        return File(stream, item.PhotoContentType, enableRangeProcessing: true);
    }
}
