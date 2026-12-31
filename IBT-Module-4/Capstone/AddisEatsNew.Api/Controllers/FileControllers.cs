using System.Security.Claims;
using AddisEatsNew.Api.Services.FileServices;
using AddisEatsNew.Api.Services.OrderServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace AddisEatsNew.Api.Controllers;
[ApiController,Route("api/v1/files"),Authorize]
public sealed class FileControllers : ControllerBase
{
    private readonly IFileStorage _storage; private readonly IOrderServices _orders;
    private static readonly HashSet<string> ImageTypes=new(StringComparer.OrdinalIgnoreCase){".jpg",".jpeg",".png",".webp"};
    public FileControllers(IFileStorage storage,IOrderServices orders){_storage=storage;_orders=orders;}
    [HttpPost("menu-photo"),Authorize(Policy="RestaurantManagers")]
    [RequestSizeLimit(5*1024*1024)]
    public async Task<IActionResult> UploadMenuPhoto(IFormFile file,CancellationToken ct)
    {
        var error=Validate(file,5*1024*1024);if(error is not null)return BadRequest(new{error});
        var name=Guid.NewGuid().ToString("N")+Path.GetExtension(file.FileName).ToLowerInvariant();
        await using var stream=file.OpenReadStream();await _storage.SaveAsync(stream,name,ct);
        await _storage.MarkRetainedAsync(name,ct);
        return Created($"/api/v1/files/menu-photo/{name}",new{storedName=name,displayName=Path.GetFileName(file.FileName)});
    }
    [HttpGet("menu-photo/{name}")]
    [AllowAnonymous]
    public async Task<IActionResult> ReadMenuPhoto(string name,CancellationToken ct)
    {
        if(Path.GetFileName(name)!=name)return BadRequest();
        var stream=await _storage.OpenAsync(name,ct);if(stream is null)return NotFound();
        Response.Headers.CacheControl="public,max-age=86400";return File(stream,ContentType(name));
    }
    [HttpPost("orders/{orderId:int}/confirmation")]
    [RequestSizeLimit(5*1024*1024)]
    public async Task<IActionResult> UploadConfirmation(int orderId,IFormFile file,CancellationToken ct)
    {
        var order=_orders.GetById(orderId);if(order is null)return NotFound();
        var uid=User.FindFirstValue(ClaimTypes.NameIdentifier)??User.FindFirstValue("sub");
        if(!User.IsInRole("Admin") && uid!=order.CustomerUserId.ToString())return Forbid();
        var error=Validate(file,5*1024*1024);if(error is not null)return BadRequest(new{error});
        var name=Guid.NewGuid().ToString("N")+Path.GetExtension(file.FileName).ToLowerInvariant();
        await using var stream=file.OpenReadStream();await _storage.SaveAsync(stream,name,ct);
        await _storage.MarkRetainedAsync(name,ct);
        if(order.DeliveryConfirmationFile is not null)await _storage.DeleteAsync(order.DeliveryConfirmationFile,ct);
        order.DeliveryConfirmationFile=name;return Created($"/api/v1/files/orders/{orderId}/confirmation",new{storedName=name});
    }
    [HttpGet("orders/{orderId:int}/confirmation")]
    public async Task<IActionResult> ReadConfirmation(int orderId,CancellationToken ct)
    {
        var order=_orders.GetById(orderId);if(order is null)return NotFound();
        var uid=User.FindFirstValue(ClaimTypes.NameIdentifier)??User.FindFirstValue("sub");
        if(!User.IsInRole("Admin")&&uid!=order.CustomerUserId.ToString())return Forbid();
        if(order.DeliveryConfirmationFile is null)return NotFound();
        var stream=await _storage.OpenAsync(order.DeliveryConfirmationFile,ct);if(stream is null)return NotFound();
        Response.Headers.CacheControl="private,no-store";return File(stream,ContentType(order.DeliveryConfirmationFile));
    }
    private static string? Validate(IFormFile? f,long max)
    {
        if(f is null||f.Length==0)return "FILE_REQUIRED";if(f.Length>max)return "FILE_TOO_LARGE";
        var ext=Path.GetExtension(f.FileName);if(!ImageTypes.Contains(ext))return "FILE_EXTENSION_NOT_ALLOWED";
        var expected=ext.Equals(".png",StringComparison.OrdinalIgnoreCase)?"image/png":ext.Equals(".webp",StringComparison.OrdinalIgnoreCase)?"image/webp":"image/jpeg";
        if(!string.Equals(f.ContentType,expected,StringComparison.OrdinalIgnoreCase))return "CONTENT_TYPE_MISMATCH";
        Span<byte> sig=stackalloc byte[12];using var s=f.OpenReadStream();var count=s.Read(sig);
        var ok=ext.Equals(".png",StringComparison.OrdinalIgnoreCase)?count>=8&&sig[..8].SequenceEqual(new byte[]{137,80,78,71,13,10,26,10}):
          ext.Equals(".webp",StringComparison.OrdinalIgnoreCase)?count>=12&&System.Text.Encoding.ASCII.GetString(sig[..4])=="RIFF"&&System.Text.Encoding.ASCII.GetString(sig[8..12])=="WEBP":
          count>=3&&sig[0]==0xff&&sig[1]==0xd8&&sig[2]==0xff;
        return ok?null:"FILE_SIGNATURE_INVALID";
    }
    private static string ContentType(string n)=>Path.GetExtension(n).ToLowerInvariant() switch{".png"=>"image/png",".webp"=>"image/webp",_=>"image/jpeg"};
}
