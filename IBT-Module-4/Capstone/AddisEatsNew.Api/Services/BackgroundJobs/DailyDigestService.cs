using AddisEatsNew.Api.Models.Notifications;
using AddisEatsNew.Api.Services.OrderServices;

namespace AddisEatsNew.Api.Services.BackgroundJobs;

public sealed class DailyDigestService : IDailyDigestService
{
    private readonly IOrderServices _orders;
    private readonly IConfiguration _configuration;
    private readonly ILogger<DailyDigestService> _logger;

    public DailyDigestService(IOrderServices orders, IConfiguration configuration, ILogger<DailyDigestService> logger)
    {
        _orders = orders;
        _configuration = configuration;
        _logger = logger;
    }

    public Task<NotificationJob?> CreateAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var orders = _orders.GetAll();
        var recipient = _configuration["Jobs:DailyDigestEmail"];
        var pending = orders.Count(order => string.Equals(order.Status, "Pending", StringComparison.Ordinal));
        var completed = orders.Count(order => string.Equals(order.Status, "Completed", StringComparison.Ordinal));
        var other = orders.Count(order => !string.Equals(order.Status, "Pending", StringComparison.Ordinal) &&
                                           !string.Equals(order.Status, "Completed", StringComparison.Ordinal));
        var summary = $"AddisEats daily digest ({DateTime.UtcNow:yyyy-MM-dd} UTC)\n" +
                      $"Total orders: {orders.Count}\n" +
                      $"Pending: {pending}\n" +
                      $"Completed: {completed}\n" +
                      $"Other statuses: {other}";

        if (string.IsNullOrWhiteSpace(recipient))
        {
            _logger.LogInformation("Daily digest generated: {Summary}. Configure Jobs:DailyDigestEmail to deliver it.", summary);
            return Task.FromResult<NotificationJob?>(null);
        }

        var html = "<h2>AddisEats daily digest</h2><pre>" + System.Net.WebUtility.HtmlEncode(summary) + "</pre>";
        return Task.FromResult<NotificationJob?>(new NotificationJob(
            $"daily-digest-{DateTime.UtcNow:yyyyMMdd}", BackgroundJobKind.Email, recipient,
            "DailyDigest", "AddisEats daily digest", html, summary));
    }
}
