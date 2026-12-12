
namespace MicroFinance.Api.DTOs.Loans
{
    public class LoanAdvisoryResponse
    {
        public int CustomerId { get; set; }
        public string Recommendation { get; set; } = string.Empty;
        public string Explanation { get; set; } = string.Empty;
        public bool RequiresHumanReview { get; set; } = true;
    }
}
