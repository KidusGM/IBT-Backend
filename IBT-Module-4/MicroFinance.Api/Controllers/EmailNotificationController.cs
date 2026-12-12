
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MicroFinance.Api.DTOs.Notifications;
using MicroFinance.Api.Services;

namespace MicroFinance.Api.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    [Authorize(Roles = "Admin")]
    public class EmailNotificationController : ControllerBase
    {
        private readonly EmailService _emailService;

        public EmailNotificationController(EmailService emailService)
        {
            _emailService = emailService;
        }

        [HttpPost("send")]
        public async Task<IActionResult> SendEmail(
            EmailNotificationRequest request)
        {
            var result = await _emailService.SendEmailAsync(
                request.RecipientEmail,
                request.Subject,
                request.PlainTextBody,
                request.HtmlBody);

            if (!result.Success)
                return StatusCode(502, new
                {
                    message = result.Message
                });

            return Ok(new
            {
                message = result.Message,
                recipient = request.RecipientEmail
            });
        }
    }
}
