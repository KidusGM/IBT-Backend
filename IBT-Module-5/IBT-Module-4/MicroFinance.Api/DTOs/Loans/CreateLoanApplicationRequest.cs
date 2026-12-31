
using System.ComponentModel.DataAnnotations;
using MicroFinance.Api.Models.Types;

namespace MicroFinance.Api.DTOs.Loans
{
    public class CreateLoanApplicationRequest
    {
        [Required]
        public int CustomerId { get; set; }

        [Required]
        public LoanType LoanType { get; set; }

        [Range(1, double.MaxValue)]
        public decimal RequestedAmount { get; set; }

        [Range(1, 60)]
        public int DurationInMonths { get; set; }

        [Required]
        [MaxLength(500)]
        public string Purpose { get; set; } = string.Empty;
    }
}
