
using MicroFinance.Api.Data;
using MicroFinance.Api.Models.Types;

namespace MicroFinance.Api.Services
{
    public class LoanEligibilityService
    {
        private readonly InMemoryDataStore _database;

        public LoanEligibilityService(InMemoryDataStore database)
        {
            _database = database;
        }

        public (bool IsEligible, string Message) CheckEligibility(
            int customerId,
            LoanType loanType,
            decimal requestedAmount,
            int durationInMonths)
        {
            var customer = _database.Customers
                .FirstOrDefault(c => c.Id == customerId);

            if (customer == null || customer.Status != CustomerStatus.Active)
                return (false, "Customer does not exist or is inactive.");

            if (!Enum.IsDefined(typeof(LoanType), loanType))
                return (false, "Invalid loan type.");

            if (requestedAmount <= 0)
                return (false, "Requested loan amount must be greater than zero.");

            if (loanType == LoanType.Personal)
            {
                if (requestedAmount < 5000 || requestedAmount > 20000)
                    return (false, "Personal loans must be between 5,000 and 20,000 ETB.");

                if (durationInMonths < 3 || durationInMonths > 12)
                    return (false, "Personal loan duration must be between 3 and 12 months.");
            }
            else if (loanType == LoanType.Business)
            {
                if (requestedAmount < 20001 || requestedAmount > 100000)
                    return (false, "Business loans must be between 20,001 and 100,000 ETB.");

                if (durationInMonths < 6 || durationInMonths > 24)
                    return (false, "Business loan duration must be between 6 and 24 months.");
            }

            var savingsAccounts = _database.SavingsAccounts
                .Where(s =>
                    s.CustomerId == customerId &&
                    s.Status == SavingsStatus.Active)
                .ToList();

            if (!savingsAccounts.Any())
                return (false, "Customer must have an active savings account.");

            if (savingsAccounts.Sum(s => s.Balance) <= 0)
                return (false, "Customer must have a positive savings balance.");

            bool hasActiveLoan = _database.Loans.Any(l =>
                l.CustomerId == customerId &&
                (l.Status == LoanStatus.Active ||
                 l.Status == LoanStatus.Overdue ||
                 l.Status == LoanStatus.Disbursed));

            if (hasActiveLoan)
                return (false, "Customer already has an active loan.");

            bool hasPendingApplication = _database.LoanApplications.Any(a =>
                a.CustomerId == customerId &&
                a.Status == LoanApplicationStatus.Pending);

            if (hasPendingApplication)
                return (false, "Customer already has a pending loan application.");

            return (true, "Customer meets the loan eligibility requirements.");
        }

        // Advisory assessment only. It does not approve or reject applications.
        public (string Recommendation, string Explanation) GetLoanAdvisory(
            int customerId,
            LoanType loanType,
            decimal requestedAmount,
            int durationInMonths)
        {
            var eligibility = CheckEligibility(
                customerId,
                loanType,
                requestedAmount,
                durationInMonths);

            if (!eligibility.IsEligible)
            {
                return (
                    "Further Review Required",
                    eligibility.Message);
            }

            var savingsBalance = _database.SavingsAccounts
                .Where(s =>
                    s.CustomerId == customerId &&
                    s.Status == SavingsStatus.Active)
                .Sum(s => s.Balance);

            decimal savingsCoverage =
                (savingsBalance / requestedAmount) * 100;

            string recommendation =
                savingsCoverage >= 50
                    ? "Favorable"
                    : "Needs Further Assessment";

            string explanation =
                $"The customer meets the basic eligibility rules. " +
                $"Active savings balance: {savingsBalance:N2} ETB. " +
                $"Requested loan: {requestedAmount:N2} ETB. " +
                $"Savings coverage: {savingsCoverage:N2}%. " +
                $"Loan duration: {durationInMonths} months. " +
                "A loan officer must review the application before making a decision.";

            return (recommendation, explanation);
        }
    }
}
