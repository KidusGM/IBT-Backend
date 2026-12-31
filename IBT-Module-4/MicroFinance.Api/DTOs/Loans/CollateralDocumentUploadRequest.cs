using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace MicroFinance.Api.DTOs.Loans
{
    public class CollateralDocumentUploadRequest
    {
        [Required]
        public IFormFile File { get; set; } = null!;
    }
}