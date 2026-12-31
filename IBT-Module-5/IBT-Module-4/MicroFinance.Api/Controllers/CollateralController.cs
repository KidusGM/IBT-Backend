
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MicroFinance.Api.Data;
using MicroFinance.Api.DTOs.Loans;
using MicroFinance.Api.FileStorage.Services;
using MicroFinance.Api.Services;
using System.Security.Claims;

namespace MicroFinance.Api.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    [Authorize]
    public class CollateralController : ControllerBase
    {
        private readonly CollateralService _collateralService;
        private readonly FileUploadService _fileUploadService;
        private readonly InMemoryDataStore _database;

        public CollateralController(
            CollateralService collateralService,
            FileUploadService fileUploadService,
            InMemoryDataStore database)
        {
            _collateralService = collateralService;
            _fileUploadService = fileUploadService;
            _database = database;
        }

        [HttpPost]
        [Authorize(Roles = "Customer")]
        public IActionResult CreateCollateral(
            CreateCollateralRequest request)
        {
            int userId = int.Parse(
                User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var customer = _database.Customers
                .FirstOrDefault(c => c.UserId == userId);

            if (customer == null)
                return NotFound(new { message = "Customer profile not found." });

            var application = _database.LoanApplications
                .FirstOrDefault(a => a.Id == request.LoanApplicationId);

            if (application == null || application.CustomerId != customer.Id)
                return NotFound(new { message = "Loan application not found." });

            var result = _collateralService.CreateCollateral(
                request, out string error);

            if (result == null)
                return BadRequest(new { message = error });

            return CreatedAtAction(
                nameof(GetCollateral),
                new { id = result.Id },
                result);
        }

        [HttpPost("{id}/upload-document")]
        [Authorize(Roles = "Customer")]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(6 * 1024 * 1024)]
        public async Task<IActionResult> UploadDocument(
            int id,
            [FromForm] CollateralDocumentUploadRequest request)
        {
            if (request.File == null || request.File.Length == 0)
                return BadRequest(new { message = "Please select a document." });

            int userId = int.Parse(
                User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var customer = _database.Customers
                .FirstOrDefault(c => c.UserId == userId);

            if (customer == null)
                return NotFound(new { message = "Customer profile not found." });

            var collateral = _collateralService.GetCollateralById(id);

            if (collateral == null)
                return NotFound(new { message = "Collateral not found." });

            var application = _database.LoanApplications
                .FirstOrDefault(a => a.Id == collateral.LoanApplicationId);

            if (application == null || application.CustomerId != customer.Id)
                return Forbid();

            var result = await _fileUploadService
                .UploadCollateralDocumentAsync(id, request.File);

            if (!result.Success)
                return BadRequest(new { message = result.Message });

            return Ok(new
            {
                message = result.Message,
                fileName = result.FileName
            });
        }

        [HttpGet("{id}/download-document")]
        public IActionResult DownloadDocument(int id)
        {
            var collateral = _collateralService.GetCollateralById(id);

            if (collateral == null)
                return NotFound(new { message = "Collateral not found." });

            bool isStaff = User.IsInRole("Admin") ||
                           User.IsInRole("LoanOfficer");

            if (!isStaff)
            {
                int userId = int.Parse(
                    User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

                var customer = _database.Customers
                    .FirstOrDefault(c => c.UserId == userId);

                var application = _database.LoanApplications
                    .FirstOrDefault(a => a.Id == collateral.LoanApplicationId);

                if (customer == null || application == null ||
                    application.CustomerId != customer.Id)
                    return Forbid();
            }

            var result = _fileUploadService.GetCollateralDocument(id);

            if (!result.Success)
                return NotFound(new { message = result.Message });

            string extension = Path.GetExtension(result.FilePath!);

            string contentType = extension.ToLowerInvariant() switch
            {
                ".pdf" => "application/pdf",
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                _ => "application/octet-stream"
            };

            return PhysicalFile(
                result.FilePath!,
                contentType,
                result.FileName ?? "collateral-document");
        }

        [HttpGet]
        [Authorize(Roles = "Admin,LoanOfficer")]
        public IActionResult GetAllCollateral()
        {
            return Ok(_collateralService.GetAllCollateral());
        }

        [HttpGet("{id}")]
        public IActionResult GetCollateral(int id)
        {
            var collateral = _collateralService.GetCollateralById(id);

            if (collateral == null)
                return NotFound(new { message = "Collateral not found." });

            bool isStaff = User.IsInRole("Admin") ||
                           User.IsInRole("LoanOfficer");

            if (!isStaff)
            {
                int userId = int.Parse(
                    User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

                var customer = _database.Customers
                    .FirstOrDefault(c => c.UserId == userId);

                var application = _database.LoanApplications
                    .FirstOrDefault(a => a.Id == collateral.LoanApplicationId);

                if (customer == null || application == null ||
                    application.CustomerId != customer.Id)
                    return Forbid();
            }

            return Ok(collateral);
        }

        [HttpGet("application/{applicationId}")]
        [Authorize(Roles = "Admin,LoanOfficer")]
        public IActionResult GetApplicationCollateral(int applicationId)
        {
            return Ok(
                _collateralService.GetApplicationCollateral(applicationId));
        }

        [HttpPut("{id}/review")]
        [Authorize(Roles = "Admin,LoanOfficer")]
        public IActionResult ReviewCollateral(
            int id,
            ReviewCollateralRequest request)
        {
            int reviewerId = int.Parse(
                User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var result = _collateralService.ReviewCollateral(
                id,
                request.Status,
                reviewerId,
                out string error);

            if (result == null)
                return BadRequest(new { message = error });

            return Ok(result);
        }
    }
}
