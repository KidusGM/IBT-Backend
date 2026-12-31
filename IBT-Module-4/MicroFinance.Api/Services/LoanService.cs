
using MicroFinance.Api.Data;
using MicroFinance.Api.DTOs.Loans;
using MicroFinance.Api.Models.Records;
using MicroFinance.Api.Models.Types;

namespace MicroFinance.Api.Services
{
    public class LoanService
    {
        private readonly InMemoryDataStore _database;

        private const decimal AnnualInterestRate = 0.12m;

        public LoanService(InMemoryDataStore database)
        {
            _database = database;
        }

        public LoanResponse? CreateLoan(
            int applicationId,
            out string error)
        {
            error = string.Empty;

            var application = _database.LoanApplications
                .FirstOrDefault(a => a.Id == applicationId);

            if (application == null)
            {
                error = "Loan application not found.";
                return null;
            }

            if (application.Status != LoanApplicationStatus.Approved)
            {
                error = "Only approved applications can create loans.";
                return null;
            }

            if (_database.Loans.Any(l =>
                l.LoanApplicationId == applicationId))
            {
                error = "A loan has already been created for this application.";
                return null;
            }

            decimal interest = Math.Round(
                application.RequestedAmount *
                AnnualInterestRate *
                application.DurationInMonths / 12m,
                2);

            var loan = new Loan
            {
                Id = _database.Loans.Any()
                    ? _database.Loans.Max(l => l.Id) + 1
                    : 1,

                LoanApplicationId = application.Id,
                CustomerId = application.CustomerId,
                LoanType = application.LoanType,
                PrincipalAmount = application.RequestedAmount,
                InterestRate = AnnualInterestRate,
                TotalInterest = interest,
                OutstandingPrincipal = application.RequestedAmount,
                OutstandingInterest = interest,
                OutstandingPenalty = 0m,
                DurationInMonths = application.DurationInMonths,
                Status = LoanStatus.Approved,
                CreatedAt = DateTime.UtcNow
            };

            _database.Loans.Add(loan);

            return MapToResponse(loan);
        }

        public LoanResponse? DisburseLoan(
            int loanId,
            out string error)
        {
            error = string.Empty;

            var loan = _database.Loans
                .FirstOrDefault(l => l.Id == loanId);

            if (loan == null)
            {
                error = "Loan not found.";
                return null;
            }

            if (loan.Status != LoanStatus.Approved)
            {
                error = "Only approved loans can be disbursed.";
                return null;
            }

            loan.Status = LoanStatus.Disbursed;
            loan.DisbursementDate = DateTime.UtcNow;
            loan.DueDate = loan.DisbursementDate.Value
                .AddMonths(loan.DurationInMonths);

            return MapToResponse(loan);
        }

        public List<LoanResponse> GetAllLoans()
        {
            return _database.Loans
                .OrderByDescending(l => l.CreatedAt)
                .Select(MapToResponse)
                .ToList();
        }

        public LoanResponse? GetLoanById(int loanId)
        {
            var loan = _database.Loans
                .FirstOrDefault(l => l.Id == loanId);

            return loan == null ? null : MapToResponse(loan);
        }

        public List<LoanResponse> GetCustomerLoans(int customerId)
        {
            return _database.Loans
                .Where(l => l.CustomerId == customerId)
                .OrderByDescending(l => l.CreatedAt)
                .Select(MapToResponse)
                .ToList();
        }

        private static LoanResponse MapToResponse(Loan loan)
        {
            return new LoanResponse
            {
                Id = loan.Id,
                LoanApplicationId = loan.LoanApplicationId,
                CustomerId = loan.CustomerId,
                LoanType = loan.LoanType,
                PrincipalAmount = loan.PrincipalAmount,
                InterestRate = loan.InterestRate,
                TotalInterest = loan.TotalInterest,
                OutstandingPrincipal = loan.OutstandingPrincipal,
                OutstandingInterest = loan.OutstandingInterest,
                OutstandingPenalty = loan.OutstandingPenalty,
                DurationInMonths = loan.DurationInMonths,
                Status = loan.Status,
                DisbursementDate = loan.DisbursementDate,
                DueDate = loan.DueDate,
                CreatedAt = loan.CreatedAt
            };
        }
    }
}
