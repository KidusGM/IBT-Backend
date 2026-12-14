using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using AddisEatsNew.Api.Services.ComplaintServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace AddisEatsNew.Api.Controllers;
[ApiController,Route("api/v1/complaints"),Authorize]
public sealed class ComplaintController : ControllerBase
{
    private readonly ComplaintService _complaints;
    public ComplaintController(ComplaintService complaints)=>_complaints=complaints;
    public sealed record CreateComplaintRequest([Required,MinLength(5),MaxLength(4000)] string Text);
    [HttpPost]
    [ProducesResponseType(201),ProducesResponseType(400),ProducesResponseType(401)]
    public IActionResult Create(CreateComplaintRequest request)
    {
        var claim=User.FindFirstValue(ClaimTypes.NameIdentifier)??User.FindFirstValue("sub");
        if(!int.TryParse(claim,out var userId)) return Unauthorized();
        // Persist/accept first and return 201; classification happens asynchronously after the response.
        var complaint=_complaints.Create(request.Text,userId);
        return CreatedAtAction(nameof(Get),new{id=complaint.Id},new{id=complaint.Id,status=complaint.ClassificationStatus,createdAtUtc=complaint.CreatedAtUtc});
    }
    [HttpGet("{id:guid}")]
    public IActionResult Get(Guid id)
    {
        var complaint=_complaints.Get(id);if(complaint is null)return NotFound();
        var claim=User.FindFirstValue(ClaimTypes.NameIdentifier)??User.FindFirstValue("sub");
        if(!User.IsInRole("Admin")&&claim!=complaint.CustomerUserId.ToString())return Forbid();
        return Ok(new{id=complaint.Id,status=complaint.ClassificationStatus,category=complaint.ClassificationCategory,createdAtUtc=complaint.CreatedAtUtc});
    }
}
