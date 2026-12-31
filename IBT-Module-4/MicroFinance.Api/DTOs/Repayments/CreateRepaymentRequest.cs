
using System.ComponentModel.DataAnnotations;

namespace MicroFinance.Api.DTOs.Repayments
{
    public class CreateRepaymentRequest
    {
        [Required]
        public int LoanId { get; set; }

        [Range(typeof(decimal), "0.01", "1000000000")]
        public decimal Amount { get; set; }

        [Required]
        [MaxLength(100)]
        public string PaymentReference { get; set; } = string.Empty;

        [MaxLength(500)]
        public string Description { get; set; } = string.Empty;
    }
}
