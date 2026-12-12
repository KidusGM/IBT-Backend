
using System.ComponentModel.DataAnnotations;
using MicroFinance.Api.Models.Types;

namespace MicroFinance.Api.DTOs.Savings
{
    public class CreateSavingsAccountRequest
    {
        [Required]
        public int CustomerId { get; set; }

        [Required]
        public SavingsType Type { get; set; }

        [Range(0, double.MaxValue)]
        public decimal InitialDeposit { get; set; }

        public decimal? TargetAmount { get; set; }

        public decimal? MonthlyContribution { get; set; }

        public int? DurationInMonths { get; set; }
    }
}
