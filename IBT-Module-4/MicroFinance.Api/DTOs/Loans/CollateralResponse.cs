
using MicroFinance.Api.Models.Types;

namespace MicroFinance.Api.DTOs.Loans
{
    public class CollateralResponse
    {
        public int Id { get; set; }

        public int LoanApplicationId { get; set; }

        public CollateralType Type { get; set; }

        public string Description { get; set; } = string.Empty;

        public decimal EstimatedValue { get; set; }

        public string? DocumentFileName { get; set; }

        public string? DocumentPath { get; set; }

        public CollateralStatus Status { get; set; }

        public int? VerifiedByUserId { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? VerificationDate { get; set; }
    }
}
