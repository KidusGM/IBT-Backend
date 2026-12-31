
using MicroFinance.Api.Models.Types;

namespace MicroFinance.Api.DTOs.Repayments
{
    public class RepaymentResponse
    {
        public int Id { get; set; }
        public int LoanId { get; set; }
        public decimal Amount { get; set; }
        public string PaymentReference { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public RepaymentStatus Status { get; set; }
        public int? VerifiedByUserId { get; set; }
        public decimal PenaltyPaid { get; set; }
        public decimal InterestPaid { get; set; }
        public decimal PrincipalPaid { get; set; }
        public DateTime PaymentDate { get; set; }
        public DateTime? VerificationDate { get; set; }
    }
}
