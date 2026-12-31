
using MicroFinance.Api.Models.Types;

namespace MicroFinance.Api.Models.Records
{
    public class Loan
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

        public LoanStatus Status { get; set; } = LoanStatus.Approved;

        public DateTime? DisbursementDate { get; set; }

        public DateTime? DueDate { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
