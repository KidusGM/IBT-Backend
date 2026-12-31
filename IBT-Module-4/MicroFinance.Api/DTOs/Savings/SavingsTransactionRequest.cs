
using System.ComponentModel.DataAnnotations;

namespace MicroFinance.Api.DTOs.Savings
{
    public class SavingsTransactionRequest
    {
        [Required]
        public int SavingsAccountId { get; set; }

        [Range(0.01, double.MaxValue)]
        public decimal Amount { get; set; }

        [MaxLength(200)]
        public string Description { get; set; } = string.Empty;
    }
}
