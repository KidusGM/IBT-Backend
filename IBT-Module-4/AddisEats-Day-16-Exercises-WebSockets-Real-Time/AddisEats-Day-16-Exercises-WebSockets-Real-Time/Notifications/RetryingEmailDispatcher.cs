namespace AddisEats_Day_5_RestaurantService.Notifications;

public sealed class RetryingEmailDispatcher(IEmailSender sender, ILogger<RetryingEmailDispatcher> logger)
{
    // Demo fault injection: the first two attempts time out; the third reaches the file sender.
    private readonly Dictionary<string, int> _attempts = new();
    private readonly object _sync = new();

    public async Task SendWithRetryAsync(EmailMessage message, string idempotencyKey, CancellationToken cancellationToken = default)
    {
        for (var attempt = 1; attempt <= 5; attempt++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            try
            {
                int count;
                lock (_sync) { _attempts.TryGetValue(idempotencyKey, out count); count++; _attempts[idempotencyKey] = count; }
                if (count <= 2) throw new TimeoutException($"Simulated timeout on attempt {count}.");
                await sender.SendAsync(message, idempotencyKey, cancellationToken);
                logger.LogInformation("Order confirmation {Key} delivered on attempt {Attempt}.", idempotencyKey, attempt);
                return;
            }
            catch (TimeoutException ex) when (attempt < 5)
            {
                var delay = TimeSpan.FromMilliseconds(200 * Math.Pow(2, attempt - 1));
                logger.LogWarning(ex, "Email attempt {Attempt} failed; retrying after {Delay} ms.", attempt, delay.TotalMilliseconds);
                await Task.Delay(delay, cancellationToken);
            }
        }
        throw new InvalidOperationException("Email delivery failed after five attempts.");
    }
}
