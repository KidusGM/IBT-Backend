
using MicroFinance.Api.Models.Records;

namespace MicroFinance.Api.Data
{
    public class InMemoryDataStore
    {
        public List<User> Users { get; set; } = new List<User>();

        public List<Customer> Customers { get; set; } = new List<Customer>();

        public List<SavingsAccount> SavingsAccounts { get; set; } = new List<SavingsAccount>();

        public List<SavingsTransaction> SavingsTransactions { get; set; } = new List<SavingsTransaction>();

        public List<LoanApplication> LoanApplications { get; set; } = new List<LoanApplication>();

        public List<Loan> Loans { get; set; } = new List<Loan>();

        public List<LoanRepayment> LoanRepayments { get; set; } = new List<LoanRepayment>();

        public List<Collateral> Collaterals { get; set; } = new List<Collateral>();
    }
}
