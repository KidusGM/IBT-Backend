
namespace MicroFinance.Api.DTOs.Loans
{
    public class LoanEligibilityResponse
    {
        public int CustomerId { get; set; }

        public bool IsEligible { get; set; }

        public decimal RequestedAmount { get; set; }

        public List<string> Reasons { get; set; } = new List<string>();
    }
}
