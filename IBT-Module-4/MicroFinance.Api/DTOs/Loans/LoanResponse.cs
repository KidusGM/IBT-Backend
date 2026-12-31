
using MicroFinance.Api.Models.Types;

namespace MicroFinance.Api.DTOs.Loans
{
    public class LoanResponse
    {
        public int Id { get; set; }
        public int LoanApplicationId { get; set; }
        public int CustomerId { get; set; }
        public LoanType LoanType { get; set; }
        public decimal PrincipalAmount { get; set; }
        public decimal InterestRate { get; set; }
        public decimal TotalInterest { get; set; }
        public decimal OutstandingPrincipal { get; set; }
        public decimal OutstandingInterest { get; set; }
        public decimal OutstandingPenalty { get; set; }
        public int DurationInMonths { get; set; }
        public LoanStatus Status { get; set; }
        public DateTime? DisbursementDate { get; set; }
        public DateTime? DueDate { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
