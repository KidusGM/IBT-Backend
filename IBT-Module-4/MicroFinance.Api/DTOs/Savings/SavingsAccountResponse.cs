
using MicroFinance.Api.Models.Types;

namespace MicroFinance.Api.DTOs.Savings
{
    public class SavingsAccountResponse
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public SavingsType Type { get; set; }
        public decimal Balance { get; set; }
        public decimal TotalDeposits { get; set; }
        public decimal? TargetAmount { get; set; }
        public decimal? MonthlyContribution { get; set; }
        public int? DurationInMonths { get; set; }
        public DateTime? FirstDepositDate { get; set; }
        public DateTime? LastDepositDate { get; set; }
        public SavingsStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
