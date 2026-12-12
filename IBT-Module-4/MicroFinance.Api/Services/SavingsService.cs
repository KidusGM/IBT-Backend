
using MicroFinance.Api.Data;
using MicroFinance.Api.DTOs.Savings;
using MicroFinance.Api.Models.Records;
using MicroFinance.Api.Models.Types;

namespace MicroFinance.Api.Services
{
    public class SavingsService
    {
        private readonly InMemoryDataStore _database;

        public SavingsService(InMemoryDataStore database)
        {
            _database = database;
        }

        // Open a new savings account
        public SavingsAccount? CreateSavingsAccount(
            CreateSavingsAccountRequest request,
            out string error)
        {
            error = string.Empty;

            // Check whether the customer exists and is active.
            var customer = _database.Customers.FirstOrDefault(
                c => c.Id == request.CustomerId &&
                     c.Status == CustomerStatus.Active
            );

            if (customer == null)
            {
                error = "Customer not found or inactive.";
                return null;
            }

            // Validate the savings type.
            if (!Enum.IsDefined(typeof(SavingsType), request.Type))
            {
                error = "Invalid savings account type.";
                return null;
            }

            // Regular savings requires a minimum opening deposit of 500 ETB.
            if (request.Type == SavingsType.Regular &&
                request.InitialDeposit < 500)
            {
                error = "Regular Savings requires a minimum opening deposit of 500 ETB.";
                return null;
            }

            // Validate the initial deposit.
            if (request.InitialDeposit < 0)
            {
                error = "Initial deposit cannot be negative.";
                return null;
            }

            // Validate Goal Savings requirements.
            if (request.Type == SavingsType.Goal)
            {
                if (!request.TargetAmount.HasValue ||
                    request.TargetAmount.Value <= 0)
                {
                    error = "Goal Savings requires a valid target amount.";
                    return null;
                }

                if (!request.MonthlyContribution.HasValue ||
                    request.MonthlyContribution.Value <= 0)
                {
                    error = "Goal Savings requires a valid monthly contribution.";
                    return null;
                }

                if (!request.DurationInMonths.HasValue ||
                    request.DurationInMonths.Value <= 0)
                {
                    error = "Goal Savings requires a valid duration.";
                    return null;
                }
            }

            DateTime transactionDate = DateTime.UtcNow;

            var account = new SavingsAccount
            {
                Id = _database.SavingsAccounts.Count == 0
                    ? 1
                    : _database.SavingsAccounts.Max(a => a.Id) + 1,

                CustomerId = request.CustomerId,
                Type = request.Type,
                Balance = request.InitialDeposit,
                TotalDeposits = request.InitialDeposit,
                TargetAmount = request.TargetAmount ?? 0m,
                MonthlyContribution = request.MonthlyContribution ?? 0m,
                DurationInMonths = request.DurationInMonths ?? 0,
                Status = SavingsStatus.Active,
                CreatedAt = transactionDate
            };

            // Record the initial deposit if one was made.
            if (request.InitialDeposit > 0)
            {
                account.FirstDepositDate = transactionDate;
                account.LastDepositDate = transactionDate;

                var transaction = new SavingsTransaction
                {
                    Id = _database.SavingsTransactions.Count == 0
                        ? 1
                        : _database.SavingsTransactions.Max(t => t.Id) + 1,

                    SavingsAccountId = account.Id,
                    Type = SavingsTransactionType.Deposit,
                    Amount = request.InitialDeposit,
                    Description = "Initial savings deposit",
                    TransactionDate = transactionDate
                };

                _database.SavingsTransactions.Add(transaction);
            }

            _database.SavingsAccounts.Add(account);

            return account;
        }

        // Deposit money into a savings account
        public SavingsAccount? Deposit(
            SavingsTransactionRequest request,
            out string error)
        {
            error = string.Empty;

            var account = _database.SavingsAccounts.FirstOrDefault(
                a => a.Id == request.SavingsAccountId
            );

            if (account == null)
            {
                error = "Savings account not found.";
                return null;
            }

            if (account.Status != SavingsStatus.Active)
            {
                error = "Savings account is not active.";
                return null;
            }

            if (request.Amount <= 0)
            {
                error = "Deposit amount must be greater than zero.";
                return null;
            }

            DateTime transactionDate = DateTime.UtcNow;

            account.Balance += request.Amount;
            account.TotalDeposits += request.Amount;
            account.FirstDepositDate ??= transactionDate;
            account.LastDepositDate = transactionDate;

            var transaction = new SavingsTransaction
            {
                Id = _database.SavingsTransactions.Count == 0
                    ? 1
                    : _database.SavingsTransactions.Max(t => t.Id) + 1,

                SavingsAccountId = account.Id,
                Type = SavingsTransactionType.Deposit,
                Amount = request.Amount,
                Description = string.IsNullOrWhiteSpace(request.Description)
                    ? "Savings deposit"
                    : request.Description,
                TransactionDate = transactionDate
            };

            _database.SavingsTransactions.Add(transaction);

            return account;
        }

        // Withdraw money from a savings account
        public SavingsAccount? Withdraw(
            SavingsTransactionRequest request,
            out string error)
        {
            error = string.Empty;

            var account = _database.SavingsAccounts.FirstOrDefault(
                a => a.Id == request.SavingsAccountId
            );

            if (account == null)
            {
                error = "Savings account not found.";
                return null;
            }

            if (account.Status != SavingsStatus.Active)
            {
                error = "Savings account is not active.";
                return null;
            }

            if (request.Amount <= 0)
            {
                error = "Withdrawal amount must be greater than zero.";
                return null;
            }

            // Restrict early withdrawals from Goal Savings.
            if (account.Type == SavingsType.Goal)
            {
                DateTime withdrawalAllowedDate =
                    account.CreatedAt.AddMonths(account.DurationInMonths);

                if (DateTime.UtcNow < withdrawalAllowedDate)
                {
                    error = $"Goal Savings withdrawal is restricted until {withdrawalAllowedDate:yyyy-MM-dd}.";
                    return null;
                }
            }

            // Check whether sufficient balance is available.
            if (request.Amount > account.Balance)
            {
                error = "Insufficient savings balance.";
                return null;
            }

            DateTime transactionDate = DateTime.UtcNow;

            account.Balance -= request.Amount;

            var transaction = new SavingsTransaction
            {
                Id = _database.SavingsTransactions.Count == 0
                    ? 1
                    : _database.SavingsTransactions.Max(t => t.Id) + 1,

                SavingsAccountId = account.Id,
                Type = SavingsTransactionType.Withdrawal,
                Amount = request.Amount,
                Description = string.IsNullOrWhiteSpace(request.Description)
                    ? "Savings withdrawal"
                    : request.Description,
                TransactionDate = transactionDate
            };

            _database.SavingsTransactions.Add(transaction);

            return account;
        }

        // Get all savings accounts
        public List<SavingsAccount> GetAllAccounts()
        {
            return _database.SavingsAccounts.ToList();
        }

        // Get savings accounts belonging to one customer
        public List<SavingsAccount> GetAccountsByCustomerId(int customerId)
        {
            return _database.SavingsAccounts
                .Where(a => a.CustomerId == customerId)
                .ToList();
        }

        // Get one savings account
        public SavingsAccount? GetAccountById(int id)
        {
            return _database.SavingsAccounts.FirstOrDefault(
                a => a.Id == id
            );
        }

        // Get transaction history for one savings account
        public List<SavingsTransaction> GetTransactionHistory(int accountId)
        {
            return _database.SavingsTransactions
                .Where(t => t.SavingsAccountId == accountId)
                .OrderByDescending(t => t.TransactionDate)
                .ToList();
        }
    }
}
