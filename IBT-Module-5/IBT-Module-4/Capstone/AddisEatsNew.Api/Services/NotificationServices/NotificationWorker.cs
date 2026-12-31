using AddisEatsNew.Api.Models.Notifications;
using AddisEatsNew.Api.Services.BackgroundJobs;

namespace AddisEatsNew.Api.Services.NotificationServices;

public sealed class NotificationWorker : BackgroundService
{
    private readonly NotificationQueue _queue;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<NotificationWorker> _logger;

    public NotificationWorker(NotificationQueue queue, IServiceScopeFactory scopeFactory, ILogger<NotificationWorker> logger)
    {
        _queue = queue;
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            await foreach (var job in _queue.ReadAllAsync(stoppingToken))
            {
                // A fresh DI scope is created and disposed for every individual queued job.
                await using var scope = _scopeFactory.CreateAsyncScope();
                Exception? lastFailure = null;

                for (var attempt = 1; attempt <= 5 && !stoppingToken.IsCancellationRequested; attempt++)
                {
                    try
                    {
                        await ExecuteJobAsync(job, scope.ServiceProvider, stoppingToken);
                        lastFailure = null;
                        break;
                    }
                    catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                    {
                        throw;
                    }
                    catch (Exception exception)
                    {
                        lastFailure = exception;
                        if (attempt < 5)
                            await Task.Delay(TimeSpan.FromSeconds(Math.Pow(2, attempt - 1)), stoppingToken);
                    }
                }

                if (lastFailure is not null)
                    _logger.LogError(lastFailure, "Background job {JobId} ({JobKind}) failed after retries", job.IdempotencyKey, job.Kind);
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            // Normal host shutdown; queue reads and retry delays observe the stopping token.
        }
    }

    private static async Task ExecuteJobAsync(NotificationJob job, IServiceProvider services, CancellationToken stoppingToken)
    {
        switch (job.Kind)
        {
            case BackgroundJobKind.Email:
                await services.GetRequiredService<INotificationChannel>().SendAsync(job, stoppingToken);
                break;
            case BackgroundJobKind.Sms:
                await services.GetRequiredService<FileSmsChannel>().SendAsync(job, stoppingToken);
                break;
            case BackgroundJobKind.DailyDigest:
            {
                var digest = await services.GetRequiredService<IDailyDigestService>().CreateAsync(stoppingToken);
                if (digest is not null)
                    await services.GetRequiredService<INotificationChannel>().SendAsync(digest, stoppingToken);
                break;
            }
            case BackgroundJobKind.OrphanFileSweep:
            {
                var deleted = await services.GetRequiredService<IOrphanFileSweeper>().SweepAsync(stoppingToken);
                services.GetRequiredService<ILogger<NotificationWorker>>()
                    .LogInformation("Orphan-file sweep completed; removed {FileCount} file(s)", deleted);
                break;
            }
            default:
                throw new InvalidOperationException($"Unsupported background job kind: {job.Kind}");
        }
    }
}
