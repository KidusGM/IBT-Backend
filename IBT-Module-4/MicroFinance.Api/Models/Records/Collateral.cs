
using MicroFinance.Api.Models.Types;

namespace MicroFinance.Api.Models.Records
{
    public class Collateral
    {
        public int Id { get; set; }

        public int LoanApplicationId { get; set; }

        public CollateralType Type { get; set; }

        public string Description { get; set; } = string.Empty;

        public decimal EstimatedValue { get; set; }

        public string? DocumentFileName { get; set; }

        public string? DocumentPath { get; set; }

        public CollateralStatus Status { get; set; } = CollateralStatus.Pending;

        public int? VerifiedByUserId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? VerificationDate { get; set; }
    }
}
