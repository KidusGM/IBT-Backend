
using System.ComponentModel.DataAnnotations;

namespace MicroFinance.Api.DTOs.Notifications
{
    public class EmailNotificationRequest
    {
        [Required]
        [EmailAddress]
        public string RecipientEmail { get; set; } = string.Empty;

        [Required]
        [StringLength(150, MinimumLength = 3)]
        public string Subject { get; set; } = string.Empty;

        [Required]
        [StringLength(5000, MinimumLength = 1)]
        public string PlainTextBody { get; set; } = string.Empty;

        [Required]
        [StringLength(10000, MinimumLength = 1)]
        public string HtmlBody { get; set; } = string.Empty;
    }
}
