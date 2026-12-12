
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MicroFinance.Api.Data;
using MicroFinance.Api.DTOs.Repayments;
using MicroFinance.Api.Models.Types;
using MicroFinance.Api.Services;
using System.Security.Claims;

namespace MicroFinance.Api.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    [Authorize]
    public class RepaymentController : ControllerBase
    {
        private readonly RepaymentService _repaymentService;
        private readonly InMemoryDataStore _database;

        public RepaymentController(
            RepaymentService repaymentService,
            InMemoryDataStore database)
        {
            _repaymentService = repaymentService;
            _database = database;
        }

        [HttpPost]
        [Authorize(Roles = "Customer")]
        public IActionResult CreateRepayment(
            CreateRepaymentRequest request)
        {
            int userId = int.Parse(
                User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var customer = _database.Customers
                .FirstOrDefault(c => c.UserId == userId);

            if (customer == null)
                return NotFound(new { message = "Customer profile not found." });

            var loan = _database.Loans
                .FirstOrDefault(l => l.Id == request.LoanId);

            if (loan == null || loan.CustomerId != customer.Id)
                return NotFound(new { message = "Loan not found." });

            var result = _repaymentService.CreateRepayment(
                request, out string error);

            if (result == null)
                return BadRequest(new { message = error });

            return CreatedAtAction(
                nameof(GetRepayment),
                new { id = result.Id },
                result);
        }

        [HttpGet]
        [Authorize(Roles = "Admin,LoanOfficer")]
        public IActionResult GetAllRepayments()
        {
            return Ok(_repaymentService.GetAllRepayments());
        }

        [HttpGet("{id}")]
        public IActionResult GetRepayment(int id)
        {
            var repayment = _repaymentService.GetRepaymentById(id);

            if (repayment == null)
                return NotFound(new { message = "Repayment not found." });

            bool isStaff = User.IsInRole("Admin") ||
                           User.IsInRole("LoanOfficer");

            if (!isStaff)
            {
                int userId = int.Parse(
                    User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

                var customer = _database.Customers
                    .FirstOrDefault(c => c.UserId == userId);

                var loan = _database.Loans
                    .FirstOrDefault(l => l.Id == repayment.LoanId);

                if (customer == null || loan == null ||
                    loan.CustomerId != customer.Id)
                    return Forbid();
            }

            return Ok(repayment);
        }

        [HttpGet("loan/{loanId}")]
        [Authorize(Roles = "Admin,LoanOfficer")]
        public IActionResult GetLoanRepayments(int loanId)
        {
            return Ok(_repaymentService.GetLoanRepayments(loanId));
        }

        [HttpPut("{id}/review")]
        [Authorize(Roles = "Admin,LoanOfficer")]
        public IActionResult ReviewRepayment(
            int id,
            ReviewRepaymentRequest request)
        {
            int reviewerId = int.Parse(
                User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var result = _repaymentService.ReviewRepayment(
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
