
using MicroFinance.Api.Models.Types;

namespace MicroFinance.Api.Models.Records
{
    public class LoanApplication
    {
        public int Id { get; set; }

        public int CustomerId { get; set; }

        public LoanType LoanType { get; set; }

        public decimal RequestedAmount { get; set; }

        public int DurationInMonths { get; set; }

        public string Purpose { get; set; } = string.Empty;

        public LoanApplicationStatus Status { get; set; } = LoanApplicationStatus.Pending;

        public int? ReviewedByUserId { get; set; }

        public string ReviewComment { get; set; } = string.Empty;

        public DateTime ApplicationDate { get; set; } = DateTime.UtcNow;

        public DateTime? ReviewDate { get; set; }
    }
}
