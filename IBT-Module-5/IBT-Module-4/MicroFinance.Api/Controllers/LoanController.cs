
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MicroFinance.Api.Data;
using MicroFinance.Api.DTOs.Loans;
using MicroFinance.Api.Services;
using System.Security.Claims;

namespace MicroFinance.Api.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    [Authorize]
    public class LoanController : ControllerBase
    {
        private readonly LoanApplicationService _loanService;
        private readonly LoanService _actualLoanService;
        private readonly LoanEligibilityService _eligibilityService;
        private readonly InMemoryDataStore _database;

        public LoanController(
            LoanApplicationService loanService,
            LoanService actualLoanService,
            LoanEligibilityService eligibilityService,
            InMemoryDataStore database)
        {
            _loanService = loanService;
            _actualLoanService = actualLoanService;
            _eligibilityService = eligibilityService;
            _database = database;
        }

        [HttpPost("apply")]
        [Authorize(Roles = "Customer")]
        public IActionResult Apply(CreateLoanApplicationRequest request)
        {
            int userId = int.Parse(
                User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var customer = _database.Customers
                .FirstOrDefault(c => c.UserId == userId);

            if (customer == null)
                return BadRequest(new { message = "Customer profile not found." });

            request.CustomerId = customer.Id;

            var result = _loanService.CreateApplication(
                request, out string error);

            if (result == null)
                return BadRequest(new { message = error });

            return CreatedAtAction(
                nameof(GetApplication),
                new { id = result.Id },
                result);
        }

        // AI loan advisory — advisory only, not an approval decision.
        [HttpGet("advisory")]
        [Authorize(Roles = "Admin,LoanOfficer")]
        public IActionResult GetLoanAdvisory(
            int customerId,
            Models.Types.LoanType loanType,
            decimal requestedAmount,
            int durationInMonths)
        {
            var advisory = _eligibilityService.GetLoanAdvisory(
                customerId,
                loanType,
                requestedAmount,
                durationInMonths);

            return Ok(new LoanAdvisoryResponse
            {
                CustomerId = customerId,
                Recommendation = advisory.Recommendation,
                Explanation = advisory.Explanation,
                RequiresHumanReview = true
            });
        }

        // GET: api/v1/Loan/applications?pageNumber=1&pageSize=10
        [HttpGet("applications")]
        [Authorize(Roles = "Admin,LoanOfficer")]
        public IActionResult GetAllApplications(
            int pageNumber = 1, int pageSize = 10)
        {
            var applications = _loanService.GetAllApplications();

            return Ok(PaginationService.Paginate(
                applications, pageNumber, pageSize));
        }

        [HttpGet("applications/{id}")]
        [Authorize(Roles = "Admin,LoanOfficer")]
        public IActionResult GetApplication(int id)
        {
            var application = _loanService.GetApplicationById(id);

            if (application == null)
                return NotFound(new { message = "Loan application not found." });

            return Ok(application);
        }

        [HttpGet("customer/{customerId}")]
        [Authorize(Roles = "Admin,LoanOfficer")]
        public IActionResult GetCustomerApplications(
            int customerId,
            int pageNumber = 1,
            int pageSize = 10)
        {
            var applications =
                _loanService.GetCustomerApplications(customerId);

            return Ok(PaginationService.Paginate(
                applications, pageNumber, pageSize));
        }

        [HttpPut("applications/{id}/review")]
        [Authorize(Roles = "Admin,LoanOfficer")]
        public IActionResult Review(
            int id,
            ReviewLoanApplicationRequest request)
        {
            int reviewerId = int.Parse(
                User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var result = _loanService.ReviewApplication(
                id, request, reviewerId, out string error);

            if (result == null)
                return BadRequest(new { message = error });

            return Ok(result);
        }

        [HttpPost("applications/{applicationId}/create-loan")]
        [Authorize(Roles = "Admin,LoanOfficer")]
        public IActionResult CreateLoan(int applicationId)
        {
            var result = _actualLoanService.CreateLoan(
                applicationId, out string error);

            if (result == null)
                return BadRequest(new { message = error });

            return CreatedAtAction(
                nameof(GetLoan),
                new { id = result.Id },
                result);
        }

        [HttpPut("{id}/disburse")]
        [Authorize(Roles = "Admin,LoanOfficer")]
        public IActionResult DisburseLoan(int id)
        {
            var result = _actualLoanService.DisburseLoan(
                id, out string error);

            if (result == null)
                return BadRequest(new { message = error });

            return Ok(result);
        }

        [HttpGet]
        [Authorize(Roles = "Admin,LoanOfficer")]
        public IActionResult GetAllLoans(
            int pageNumber = 1, int pageSize = 10)
        {
            var loans = _actualLoanService.GetAllLoans();

            return Ok(PaginationService.Paginate(
                loans, pageNumber, pageSize));
        }

        [HttpGet("{id}")]
        public IActionResult GetLoan(int id)
        {
            var loan = _actualLoanService.GetLoanById(id);

            if (loan == null)
                return NotFound(new { message = "Loan not found." });

            int userId = int.Parse(
                User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            bool isStaff = User.IsInRole("Admin") ||
                           User.IsInRole("LoanOfficer");

            if (!isStaff)
            {
                var customer = _database.Customers
                    .FirstOrDefault(c => c.UserId == userId);

                if (customer == null || customer.Id != loan.CustomerId)
                    return Forbid();
            }

            return Ok(loan);
        }

        [HttpGet("my-loans")]
        [Authorize(Roles = "Customer")]
        public IActionResult GetMyLoans(
            int pageNumber = 1, int pageSize = 10)
        {
            int userId = int.Parse(
                User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var customer = _database.Customers
                .FirstOrDefault(c => c.UserId == userId);

            if (customer == null)
                return NotFound(new { message = "Customer profile not found." });

            var loans = _actualLoanService.GetCustomerLoans(customer.Id);

            return Ok(PaginationService.Paginate(
                loans, pageNumber, pageSize));
        }
    }
}
