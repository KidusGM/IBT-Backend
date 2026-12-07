using System.Security.Claims;
using AddisEats_Day_5_RestaurantService.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats_Day_5_RestaurantService.Controllers;

[ApiController]
[Route("api/v1/orders/{orderId:int}/courier-confirmation")]
[Authorize(Roles = "Courier")]
public sealed class CourierConfirmationsController : ControllerBase
{
    private readonly OrderService _orders;
    private readonly IFileStorage _storage;

    public CourierConfirmationsController(OrderService orders, IFileStorage storage)
    {
        _orders = orders;
        _storage = storage;
    }

    [HttpPost]
    [RequestSizeLimit(5 * 1024 * 1024)]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status413PayloadTooLarge)]
    public async Task<IActionResult> Upload(int orderId, IFormFile file, CancellationToken cancellationToken)
    {
        var order = _orders.GetById(orderId);
        if (order is null) return NotFound(new { code = "ORDER_NOT_FOUND" });
        if (file is null) return BadRequest(new { code = "UPLOAD_FILE_REQUIRED" });

        var validationCode = UploadValidation.Validate(file, out var extension, out var contentType);
        if (validationCode is not null) return BadRequest(new { code = validationCode });

        await using var input = file.OpenReadStream();
        if (!UploadValidation.HasValidSignature(input, contentType))
            return BadRequest(new { code = "UPLOAD_SIGNATURE_INVALID" });

        var generatedName = $"courier-{Guid.NewGuid():N}{extension}";
        input.Position = 0;
        await _storage.SaveAsync(generatedName, input, cancellationToken);

        var oldFile = order.CourierConfirmationFileName;
        order.CourierConfirmationFileName = generatedName;
        order.CourierConfirmationOriginalName = Path.GetFileName(file.FileName);
        order.CourierConfirmationContentType = contentType;

        if (!string.IsNullOrWhiteSpace(oldFile))
            await _storage.DeleteAsync(oldFile, cancellationToken);

        return CreatedAtAction(nameof(Read), new { orderId }, new
        {
            orderId,
            originalFileName = order.CourierConfirmationOriginalName
        });
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Read(int orderId)
    {
        var order = _orders.GetById(orderId);
        if (order?.CourierConfirmationFileName is null ||
            order.CourierConfirmationContentType is null)
            return NotFound(new { code = "COURIER_CONFIRMATION_NOT_FOUND" });

        var stream = _storage.OpenRead(order.CourierConfirmationFileName);
        if (stream is null) return NotFound(new { code = "COURIER_CONFIRMATION_NOT_FOUND" });

        Response.Headers.CacheControl = "private, no-store";
        return File(stream, order.CourierConfirmationContentType);
    }
}
