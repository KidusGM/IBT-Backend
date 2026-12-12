
using MicroFinance.Api.Models.Types;

namespace MicroFinance.Api.Models.Records
{
    public class LoanRepayment
    {
        public int Id { get; set; }

        public int LoanId { get; set; }

        public decimal Amount { get; set; }

        public string PaymentReference { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public RepaymentStatus Status { get; set; } = RepaymentStatus.Pending;

        public int? VerifiedByUserId { get; set; }

        public decimal PenaltyPaid { get; set; }

        public decimal InterestPaid { get; set; }

        public decimal PrincipalPaid { get; set; }

        public DateTime PaymentDate { get; set; } = DateTime.UtcNow;

        public DateTime? VerificationDate { get; set; }
    }
}
