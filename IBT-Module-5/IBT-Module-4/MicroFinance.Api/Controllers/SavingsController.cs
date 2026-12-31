
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MicroFinance.Api.DTOs.Savings;
using MicroFinance.Api.Services;

namespace MicroFinance.Api.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    [Authorize]
    public class SavingsController : ControllerBase
    {
        private readonly SavingsService _savingsService;

        public SavingsController(SavingsService savingsService)
        {
            _savingsService = savingsService;
        }

        // GET: api/v1/Savings?pageNumber=1&pageSize=10
        [HttpGet]
        [Authorize(Roles = "Admin,LoanOfficer")]
        public IActionResult GetAllAccounts(
            int pageNumber = 1,
            int pageSize = 10)
        {
            var accounts = _savingsService.GetAllAccounts();

            var response = accounts.Select(a => new SavingsAccountResponse
            {
                Id = a.Id,
                CustomerId = a.CustomerId,
                Type = a.Type,
                Balance = a.Balance,
                TotalDeposits = a.TotalDeposits,
                TargetAmount = a.TargetAmount,
                MonthlyContribution = a.MonthlyContribution,
                DurationInMonths = a.DurationInMonths,
                FirstDepositDate = a.FirstDepositDate,
                LastDepositDate = a.LastDepositDate,
                Status = a.Status,
                CreatedAt = a.CreatedAt
            });

            var pagedResponse = PaginationService.Paginate(
                response, pageNumber, pageSize);

            return Ok(pagedResponse);
        }

        // GET: api/v1/Savings/{id}
        [HttpGet("{id}")]
        public IActionResult GetAccountById(int id)
        {
            var account = _savingsService.GetAccountById(id);

            if (account == null)
            {
                return NotFound(new
                {
                    message = "Savings account not found."
                });
            }

            var response = new SavingsAccountResponse
            {
                Id = account.Id,
                CustomerId = account.CustomerId,
                Type = account.Type,
                Balance = account.Balance,
                TotalDeposits = account.TotalDeposits,
                TargetAmount = account.TargetAmount,
                MonthlyContribution = account.MonthlyContribution,
                DurationInMonths = account.DurationInMonths,
                FirstDepositDate = account.FirstDepositDate,
                LastDepositDate = account.LastDepositDate,
                Status = account.Status,
                CreatedAt = account.CreatedAt
            };

            return Ok(response);
        }

        // GET: api/v1/Savings/customer/{customerId}?pageNumber=1&pageSize=10
        [HttpGet("customer/{customerId}")]
        [Authorize(Roles = "Admin,LoanOfficer")]
        public IActionResult GetAccountsByCustomerId(
            int customerId,
            int pageNumber = 1,
            int pageSize = 10)
        {
            var accounts = _savingsService.GetAccountsByCustomerId(customerId);

            var response = accounts.Select(a => new SavingsAccountResponse
            {
                Id = a.Id,
                CustomerId = a.CustomerId,
                Type = a.Type,
                Balance = a.Balance,
                TotalDeposits = a.TotalDeposits,
                TargetAmount = a.TargetAmount,
                MonthlyContribution = a.MonthlyContribution,
                DurationInMonths = a.DurationInMonths,
                FirstDepositDate = a.FirstDepositDate,
                LastDepositDate = a.LastDepositDate,
                Status = a.Status,
                CreatedAt = a.CreatedAt
            });

            var pagedResponse = PaginationService.Paginate(
                response, pageNumber, pageSize);

            return Ok(pagedResponse);
        }

        // POST: api/v1/Savings
        [HttpPost]
        [Authorize(Roles = "Admin,LoanOfficer")]
        public IActionResult CreateSavingsAccount(
            CreateSavingsAccountRequest request)
        {
            var account = _savingsService.CreateSavingsAccount(
                request,
                out string error
            );

            if (account == null)
                return BadRequest(new { message = error });

            var response = new SavingsAccountResponse
            {
                Id = account.Id,
                CustomerId = account.CustomerId,
                Type = account.Type,
                Balance = account.Balance,
                TotalDeposits = account.TotalDeposits,
                TargetAmount = account.TargetAmount,
                MonthlyContribution = account.MonthlyContribution,
                DurationInMonths = account.DurationInMonths,
                FirstDepositDate = account.FirstDepositDate,
                LastDepositDate = account.LastDepositDate,
                Status = account.Status,
                CreatedAt = account.CreatedAt
            };

            return CreatedAtAction(
                nameof(GetAccountById),
                new { id = account.Id },
                response
            );
        }

        // POST: api/v1/Savings/deposit
        [HttpPost("deposit")]
        [Authorize(Roles = "Admin,LoanOfficer")]
        public IActionResult Deposit(SavingsTransactionRequest request)
        {
            var account = _savingsService.Deposit(
                request,
                out string error
            );

            if (account == null)
                return BadRequest(new { message = error });

            return Ok(new
            {
                message = "Deposit completed successfully.",
                accountId = account.Id,
                balance = account.Balance
            });
        }

        // POST: api/v1/Savings/withdraw
        [HttpPost("withdraw")]
        [Authorize(Roles = "Admin,LoanOfficer")]
        public IActionResult Withdraw(SavingsTransactionRequest request)
        {
            var account = _savingsService.Withdraw(
                request,
                out string error
            );

            if (account == null)
                return BadRequest(new { message = error });

            return Ok(new
            {
                message = "Withdrawal completed successfully.",
                accountId = account.Id,
                balance = account.Balance
            });
        }

        // GET: api/v1/Savings/{accountId}/transactions?pageNumber=1&pageSize=10
        [HttpGet("{accountId}/transactions")]
        [Authorize(Roles = "Admin,LoanOfficer")]
        public IActionResult GetTransactionHistory(
            int accountId,
            int pageNumber = 1,
            int pageSize = 10)
        {
            var account = _savingsService.GetAccountById(accountId);

            if (account == null)
            {
                return NotFound(new
                {
                    message = "Savings account not found."
                });
            }

            var transactions = _savingsService.GetTransactionHistory(accountId);

            var response = transactions.Select(t => new SavingsTransactionResponse
            {
                Id = t.Id,
                SavingsAccountId = t.SavingsAccountId,
                Type = t.Type,
                Amount = t.Amount,
                Description = t.Description,
                TransactionDate = t.TransactionDate
            });

            var pagedResponse = PaginationService.Paginate(
                response, pageNumber, pageSize);

            return Ok(pagedResponse);
        }
    }
}
