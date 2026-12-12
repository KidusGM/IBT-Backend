
using MicroFinance.Api.Data;
using MicroFinance.Api.DTOs.Loans;
using MicroFinance.Api.Models.Records;
using MicroFinance.Api.Models.Types;
using MicroFinance.Api.RealTime.Services;

namespace MicroFinance.Api.Services
{
    public class LoanApplicationService
    {
        private readonly InMemoryDataStore _database;
        private readonly LoanEligibilityService _eligibilityService;
        private readonly NotificationService _notificationService;

        public LoanApplicationService(
            InMemoryDataStore database,
            LoanEligibilityService eligibilityService,
            NotificationService notificationService)
        {
            _database = database;
            _eligibilityService = eligibilityService;
            _notificationService = notificationService;
        }

        public LoanApplicationResponse? CreateApplication(
            CreateLoanApplicationRequest request,
            out string error)
        {
            error = string.Empty;

            var eligibility = _eligibilityService.CheckEligibility(
                request.CustomerId,
                request.LoanType,
                request.RequestedAmount,
                request.DurationInMonths);

            if (!eligibility.IsEligible)
            {
                error = eligibility.Message;
                return null;
            }

            var application = new LoanApplication
            {
                Id = _database.LoanApplications.Any()
                    ? _database.LoanApplications.Max(a => a.Id) + 1
                    : 1,

                CustomerId = request.CustomerId,
                LoanType = request.LoanType,
                RequestedAmount = request.RequestedAmount,
                DurationInMonths = request.DurationInMonths,
                Purpose = request.Purpose,
                Status = LoanApplicationStatus.Pending,
                ApplicationDate = DateTime.UtcNow
            };

            _database.LoanApplications.Add(application);

            return MapToResponse(application);
        }

        public List<LoanApplicationResponse> GetAllApplications()
        {
            return _database.LoanApplications
                .OrderByDescending(a => a.ApplicationDate)
                .Select(MapToResponse)
                .ToList();
        }

        public LoanApplicationResponse? GetApplicationById(int id)
        {
            var application = _database.LoanApplications
                .FirstOrDefault(a => a.Id == id);

            return application == null ? null : MapToResponse(application);
        }

        public List<LoanApplicationResponse> GetCustomerApplications(
            int customerId)
        {
            return _database.LoanApplications
                .Where(a => a.CustomerId == customerId)
                .OrderByDescending(a => a.ApplicationDate)
                .Select(MapToResponse)
                .ToList();
        }

        public LoanApplicationResponse? ReviewApplication(
            int applicationId,
            ReviewLoanApplicationRequest request,
            int reviewerUserId,
            out string error)
        {
            error = string.Empty;

            if (request.Status != LoanApplicationStatus.Approved &&
                request.Status != LoanApplicationStatus.Rejected)
            {
                error = "Application status must be Approved or Rejected.";
                return null;
            }

            var application = _database.LoanApplications
                .FirstOrDefault(a => a.Id == applicationId);

            if (application == null)
            {
                error = "Loan application not found.";
                return null;
            }

            if (application.Status != LoanApplicationStatus.Pending)
            {
                error = "This application has already been reviewed.";
                return null;
            }

            // Business loans above 50,000 ETB require verified collateral
            // worth at least 120% of the requested loan amount.
            if (request.Status == LoanApplicationStatus.Approved &&
                application.LoanType == LoanType.Business &&
                application.RequestedAmount > 50000)
            {
                decimal requiredCollateral =
                    application.RequestedAmount * 1.20m;

                decimal verifiedCollateral = _database.Collaterals
                    .Where(c =>
                        c.LoanApplicationId == applicationId &&
                        c.Status == CollateralStatus.Verified)
                    .Sum(c => c.EstimatedValue);

                if (verifiedCollateral < requiredCollateral)
                {
                    error =
                        $"Cannot approve this business loan. " +
                        $"Verified collateral must be worth at least " +
                        $"{requiredCollateral:N2} ETB. " +
                        $"Currently verified: {verifiedCollateral:N2} ETB.";

                    return null;
                }
            }

            application.Status = request.Status;
            application.ReviewedByUserId = reviewerUserId;
            application.ReviewComment = request.ReviewComment;
            application.ReviewDate = DateTime.UtcNow;

            // Send real-time notification to the customer's user account.
            var customer = _database.Customers
                .FirstOrDefault(c => c.Id == application.CustomerId);

            if (customer != null)
            {
                string title = request.Status == LoanApplicationStatus.Approved
                    ? "Loan Application Approved"
                    : "Loan Application Rejected";

                string message =
                    $"Your loan application #{application.Id} " +
                    $"has been {request.Status}. " +
                    $"{request.ReviewComment}";

                _ = _notificationService.SendToUserAsync(
                    customer.UserId,
                    title,
                    message);
            }

            return MapToResponse(application);
        }

        private static LoanApplicationResponse MapToResponse(
            LoanApplication application)
        {
            return new LoanApplicationResponse
            {
                Id = application.Id,
                CustomerId = application.CustomerId,
                LoanType = application.LoanType,
                RequestedAmount = application.RequestedAmount,
                DurationInMonths = application.DurationInMonths,
                Purpose = application.Purpose,
                Status = application.Status,
                ReviewedByUserId = application.ReviewedByUserId,
                ReviewComment = application.ReviewComment,
                ApplicationDate = application.ApplicationDate,
                ReviewDate = application.ReviewDate
            };
        }
    }
}
