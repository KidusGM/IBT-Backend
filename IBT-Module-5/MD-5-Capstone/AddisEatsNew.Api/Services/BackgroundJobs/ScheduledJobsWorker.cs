using AddisEatsNew.Api.Models.Notifications;
using AddisEatsNew.Api.Services.NotificationServices;

namespace AddisEatsNew.Api.Services.BackgroundJobs;

public sealed class ScheduledJobsWorker : BackgroundService
{
    private readonly NotificationQueue _queue;
    private readonly ILogger<ScheduledJobsWorker> _logger;
    private readonly TimeZoneInfo _addisTimeZone;

    public ScheduledJobsWorker(NotificationQueue queue, ILogger<ScheduledJobsWorker> logger)
    {
        _queue = queue;
        _logger = logger;
        _addisTimeZone = ResolveAddisTimeZone();
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var nextDigest = NextOccurrence(DateTimeOffset.UtcNow, 21, 0);
        var nextSweep = NextOccurrence(DateTimeOffset.UtcNow, 2, 0);

        while (!stoppingToken.IsCancellationRequested)
        {
            var next = nextDigest < nextSweep ? nextDigest : nextSweep;
            var delay = next - DateTimeOffset.UtcNow;
            if (delay > TimeSpan.Zero) await Task.Delay(delay, stoppingToken);
            stoppingToken.ThrowIfCancellationRequested();

            var now = DateTimeOffset.UtcNow;
            if (now >= nextSweep)
            {
                Enqueue(new NotificationJob($"orphan-sweep-{now:yyyyMMdd}", BackgroundJobKind.OrphanFileSweep));
                nextSweep = NextOccurrence(now, 2, 0);
            }
            if (now >= nextDigest)
            {
                Enqueue(new NotificationJob($"daily-digest-{now:yyyyMMdd}", BackgroundJobKind.DailyDigest));
                nextDigest = NextOccurrence(now, 21, 0);
            }
        }
    }

    private void Enqueue(NotificationJob job)
    {
        if (!_queue.TryEnqueue(job)) _logger.LogWarning("Scheduled job queue full; {JobKind} {JobId} was skipped", job.Kind, job.IdempotencyKey);
    }

    private DateTimeOffset NextOccurrence(DateTimeOffset utcNow, int hour, int minute)
    {
        var localNow = TimeZoneInfo.ConvertTime(utcNow, _addisTimeZone);
        var localNext = new DateTime(localNow.Year, localNow.Month, localNow.Day, hour, minute, 0, DateTimeKind.Unspecified);
        if (localNext <= localNow.DateTime) localNext = localNext.AddDays(1);
        var utc = TimeZoneInfo.ConvertTimeToUtc(localNext, _addisTimeZone);
        return new DateTimeOffset(utc, TimeSpan.Zero);
    }

    private static TimeZoneInfo ResolveAddisTimeZone()
    {
        try { return TimeZoneInfo.FindSystemTimeZoneById("Africa/Addis_Ababa"); }
        catch (TimeZoneNotFoundException) { return TimeZoneInfo.FindSystemTimeZoneById("E. Africa Standard Time"); }
    }
}
