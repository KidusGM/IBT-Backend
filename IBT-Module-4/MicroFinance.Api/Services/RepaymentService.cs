
using MicroFinance.Api.Data;
using MicroFinance.Api.DTOs.Repayments;
using MicroFinance.Api.Models.Records;
using MicroFinance.Api.Models.Types;

namespace MicroFinance.Api.Services
{
    public class RepaymentService
    {
        private readonly InMemoryDataStore _database;

        // Shared across all RepaymentService instances.
        private static readonly object _repaymentLock = new object();

        public RepaymentService(InMemoryDataStore database)
        {
            _database = database;
        }

        public RepaymentResponse? CreateRepayment(
            CreateRepaymentRequest request,
            out string error)
        {
            lock (_repaymentLock)
            {
                error = string.Empty;

                var loan = _database.Loans
                    .FirstOrDefault(l => l.Id == request.LoanId);

                if (loan == null)
                {
                    error = "Loan not found.";
                    return null;
                }

                if (loan.Status != LoanStatus.Disbursed &&
                    loan.Status != LoanStatus.Active &&
                    loan.Status != LoanStatus.Overdue)
                {
                    error = "Repayment is only allowed for disbursed or active loans.";
                    return null;
                }

                if (request.Amount <= 0)
                {
                    error = "Repayment amount must be greater than zero.";
                    return null;
                }

                string paymentReference =
                    request.PaymentReference?.Trim() ?? string.Empty;

                if (string.IsNullOrWhiteSpace(paymentReference))
                {
                    error = "Payment reference is required.";
                    return null;
                }

                bool referenceExists = _database.LoanRepayments
                    .Any(r => r.PaymentReference == paymentReference);

                if (referenceExists)
                {
                    error = "Payment reference already exists.";
                    return null;
                }

                decimal outstanding =
                    loan.OutstandingPrincipal +
                    loan.OutstandingInterest +
                    loan.OutstandingPenalty;

                decimal pendingRepayments = _database.LoanRepayments
                    .Where(r => r.LoanId == loan.Id &&
                                r.Status == RepaymentStatus.Pending)
                    .Sum(r => r.Amount);

                if (request.Amount + pendingRepayments > outstanding)
                {
                    error = "Repayment amount exceeds the remaining loan balance.";
                    return null;
                }

                var repayment = new LoanRepayment
                {
                    Id = _database.LoanRepayments.Count == 0
                        ? 1
                        : _database.LoanRepayments.Max(r => r.Id) + 1,

                    LoanId = request.LoanId,
                    Amount = request.Amount,
                    PaymentReference = paymentReference,
                    Description = request.Description,
                    Status = RepaymentStatus.Pending,
                    PaymentDate = DateTime.UtcNow
                };

                _database.LoanRepayments.Add(repayment);

                return MapResponse(repayment);
            }
        }

        public RepaymentResponse? ReviewRepayment(
            int repaymentId,
            RepaymentStatus status,
            int reviewerId,
            out string error)
        {
            lock (_repaymentLock)
            {
                error = string.Empty;

                var repayment = _database.LoanRepayments
                    .FirstOrDefault(r => r.Id == repaymentId);

                if (repayment == null)
                {
                    error = "Repayment not found.";
                    return null;
                }

                if (repayment.Status != RepaymentStatus.Pending)
                {
                    error = "Only pending repayments can be reviewed.";
                    return null;
                }

                if (status != RepaymentStatus.Approved &&
                    status != RepaymentStatus.Rejected)
                {
                    error = "Repayment status must be Approved or Rejected.";
                    return null;
                }

                var loan = _database.Loans
                    .FirstOrDefault(l => l.Id == repayment.LoanId);

                if (loan == null)
                {
                    error = "Associated loan not found.";
                    return null;
                }

                if (status == RepaymentStatus.Approved)
                {
                    decimal outstanding =
                        loan.OutstandingPrincipal +
                        loan.OutstandingInterest +
                        loan.OutstandingPenalty;

                    if (repayment.Amount > outstanding)
                    {
                        error = "Repayment amount exceeds the remaining loan balance.";
                        return null;
                    }

                    decimal remaining = repayment.Amount;

                    // 1. Pay outstanding penalty first.
                    repayment.PenaltyPaid = Math.Min(
                        remaining, loan.OutstandingPenalty);

                    loan.OutstandingPenalty -= repayment.PenaltyPaid;
                    remaining -= repayment.PenaltyPaid;

                    // 2. Pay outstanding interest next.
                    repayment.InterestPaid = Math.Min(
                        remaining, loan.OutstandingInterest);

                    loan.OutstandingInterest -= repayment.InterestPaid;
                    remaining -= repayment.InterestPaid;

                    // 3. Pay outstanding principal last.
                    repayment.PrincipalPaid = Math.Min(
                        remaining, loan.OutstandingPrincipal);

                    loan.OutstandingPrincipal -= repayment.PrincipalPaid;

                    if (loan.OutstandingPrincipal == 0 &&
                        loan.OutstandingInterest == 0 &&
                        loan.OutstandingPenalty == 0)
                    {
                        loan.Status = LoanStatus.Completed;
                    }
                    else
                    {
                        loan.Status = LoanStatus.Active;
                    }
                }

                repayment.Status = status;
                repayment.VerifiedByUserId = reviewerId;
                repayment.VerificationDate = DateTime.UtcNow;

                return MapResponse(repayment);
            }
        }

        public List<RepaymentResponse> GetAllRepayments()
        {
            return _database.LoanRepayments
                .OrderByDescending(r => r.PaymentDate)
                .Select(MapResponse)
                .ToList();
        }

        public RepaymentResponse? GetRepaymentById(int id)
        {
            var repayment = _database.LoanRepayments
                .FirstOrDefault(r => r.Id == id);

            return repayment == null ? null : MapResponse(repayment);
        }

        public List<RepaymentResponse> GetLoanRepayments(int loanId)
        {
            return _database.LoanRepayments
                .Where(r => r.LoanId == loanId)
                .OrderByDescending(r => r.PaymentDate)
                .Select(MapResponse)
                .ToList();
        }

        private static RepaymentResponse MapResponse(
            LoanRepayment repayment)
        {
            return new RepaymentResponse
            {
                Id = repayment.Id,
                LoanId = repayment.LoanId,
                Amount = repayment.Amount,
                PaymentReference = repayment.PaymentReference,
                Description = repayment.Description,
                Status = repayment.Status,
                VerifiedByUserId = repayment.VerifiedByUserId,
                PenaltyPaid = repayment.PenaltyPaid,
                InterestPaid = repayment.InterestPaid,
                PrincipalPaid = repayment.PrincipalPaid,
                PaymentDate = repayment.PaymentDate,
                VerificationDate = repayment.VerificationDate
            };
        }
    }
}
