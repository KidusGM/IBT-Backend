
using MicroFinance.Api.Data;
using MicroFinance.Api.DTOs.Loans;
using MicroFinance.Api.Models.Records;
using MicroFinance.Api.Models.Types;

namespace MicroFinance.Api.Services
{
    public class CollateralService
    {
        private readonly InMemoryDataStore _database;

        public CollateralService(InMemoryDataStore database)
        {
            _database = database;
        }

        public CollateralResponse? CreateCollateral(
            CreateCollateralRequest request,
            out string error)
        {
            error = string.Empty;

            var application = _database.LoanApplications
                .FirstOrDefault(a => a.Id == request.LoanApplicationId);

            if (application == null)
            {
                error = "Loan application not found.";
                return null;
            }

            if (application.Status != LoanApplicationStatus.Pending)
            {
                error = "Collateral can only be submitted for pending loan applications.";
                return null;
            }

            if (request.EstimatedValue <= 0)
            {
                error = "Collateral value must be greater than zero.";
                return null;
            }

            if (!Enum.IsDefined(typeof(CollateralType), request.Type))
            {
                error = "Invalid collateral type.";
                return null;
            }

            var collateral = new Collateral
            {
                Id = _database.Collaterals.Count == 0
                    ? 1
                    : _database.Collaterals.Max(c => c.Id) + 1,

                LoanApplicationId = request.LoanApplicationId,
                Type = request.Type,
                Description = request.Description,
                EstimatedValue = request.EstimatedValue,
                Status = CollateralStatus.Pending,
                CreatedAt = DateTime.UtcNow
            };

            _database.Collaterals.Add(collateral);

            return MapResponse(collateral);
        }

        public CollateralResponse? ReviewCollateral(
            int collateralId,
            CollateralStatus status,
            int reviewerId,
            out string error)
        {
            error = string.Empty;

            var collateral = _database.Collaterals
                .FirstOrDefault(c => c.Id == collateralId);

            if (collateral == null)
            {
                error = "Collateral not found.";
                return null;
            }

            if (collateral.Status != CollateralStatus.Pending)
            {
                error = "Only pending collateral can be reviewed.";
                return null;
            }

            if (status != CollateralStatus.Verified &&
                status != CollateralStatus.Rejected)
            {
                error = "Collateral status must be Verified or Rejected.";
                return null;
            }

            var application = _database.LoanApplications
                .FirstOrDefault(a => a.Id == collateral.LoanApplicationId);

            if (application == null)
            {
                error = "Loan application not found.";
                return null;
            }

            if (application.Status != LoanApplicationStatus.Pending)
            {
                error = "Collateral cannot be reviewed because the loan application is no longer pending.";
                return null;
            }

            collateral.Status = status;
            collateral.VerifiedByUserId = reviewerId;
            collateral.VerificationDate = DateTime.UtcNow;

            return MapResponse(collateral);
        }

        public List<CollateralResponse> GetAllCollateral()
        {
            return _database.Collaterals
                .OrderByDescending(c => c.CreatedAt)
                .Select(MapResponse)
                .ToList();
        }

        public CollateralResponse? GetCollateralById(int id)
        {
            var collateral = _database.Collaterals
                .FirstOrDefault(c => c.Id == id);

            return collateral == null ? null : MapResponse(collateral);
        }

        public List<CollateralResponse> GetApplicationCollateral(
            int applicationId)
        {
            return _database.Collaterals
                .Where(c => c.LoanApplicationId == applicationId)
                .Select(MapResponse)
                .ToList();
        }

        private static CollateralResponse MapResponse(
            Collateral collateral)
        {
            return new CollateralResponse
            {
                Id = collateral.Id,
                LoanApplicationId = collateral.LoanApplicationId,
                Type = collateral.Type,
                Description = collateral.Description,
                EstimatedValue = collateral.EstimatedValue,
                Status = collateral.Status,
                VerifiedByUserId = collateral.VerifiedByUserId,
                CreatedAt = collateral.CreatedAt,
                VerificationDate = collateral.VerificationDate
            };
        }
    }
}
