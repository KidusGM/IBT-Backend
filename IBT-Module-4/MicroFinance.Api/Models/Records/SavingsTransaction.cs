
using MicroFinance.Api.Models.Types;

namespace MicroFinance.Api.Models.Records
{
    public class SavingsTransaction
    {
        public int Id { get; set; }

        public int SavingsAccountId { get; set; }

        public SavingsTransactionType Type { get; set; }

        public decimal Amount { get; set; }

        public string Description { get; set; } = string.Empty;

        public DateTime TransactionDate { get; set; } = DateTime.UtcNow;
    }
}
