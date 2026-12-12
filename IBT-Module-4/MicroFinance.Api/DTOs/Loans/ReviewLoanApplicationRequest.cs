
using System.ComponentModel.DataAnnotations;
using MicroFinance.Api.Models.Types;

namespace MicroFinance.Api.DTOs.Loans
{
    public class ReviewLoanApplicationRequest
    {
        [Required]
        [EnumDataType(typeof(LoanApplicationStatus))]
        public LoanApplicationStatus Status { get; set; }

        [MaxLength(500)]
        public string ReviewComment { get; set; } = string.Empty;
    }
}
