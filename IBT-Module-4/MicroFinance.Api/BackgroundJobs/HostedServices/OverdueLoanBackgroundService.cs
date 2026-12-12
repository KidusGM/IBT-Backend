
using MicroFinance.Api.Data;
using MicroFinance.Api.Models.Types;

namespace MicroFinance.Api.BackgroundJobs.HostedServices
{
    public class OverdueLoanBackgroundService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<OverdueLoanBackgroundService> _logger;

        public OverdueLoanBackgroundService(
            IServiceScopeFactory scopeFactory,
            ILogger<OverdueLoanBackgroundService> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(
            CancellationToken stoppingToken)
        {
            _logger.LogInformation(
                "Overdue loan background service started.");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _scopeFactory.CreateScope();

                    var database = scope.ServiceProvider
                        .GetRequiredService<InMemoryDataStore>();

                    var today = DateTime.UtcNow.Date;

                    var overdueLoans = database.Loans
                        .Where(loan =>
                            (loan.Status == LoanStatus.Disbursed ||
                             loan.Status == LoanStatus.Active) &&
                             loan.DueDate.HasValue &&
loan.DueDate.Value.Date < today &&
                            (loan.OutstandingPrincipal > 0 ||
                             loan.OutstandingInterest > 0 ||
                             loan.OutstandingPenalty > 0))
                        .ToList();

                    foreach (var loan in overdueLoans)
                    {
                        loan.Status = LoanStatus.Overdue;
                    }

                    if (overdueLoans.Count > 0)
                    {
                        _logger.LogInformation(
                            "{Count} loans marked as overdue.",
                            overdueLoans.Count);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(
                        ex,
                        "Error while checking overdue loans.");
                }

                await Task.Delay(
                    TimeSpan.FromMinutes(1),
                    stoppingToken);
            }
        }
    }
}
