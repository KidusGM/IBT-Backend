using System.Text;
using AddisEatsNew.Api.Models.Notifications;

namespace AddisEatsNew.Api.Services.NotificationServices;

// Development adapter. Replace with an SMS gateway adapter when credentials are configured.
public sealed class FileSmsChannel
{
    private readonly string _outbox;
    public FileSmsChannel(IWebHostEnvironment environment)
    {
        _outbox = Path.Combine(environment.ContentRootPath, "App_Data", "SmsOutbox");
        Directory.CreateDirectory(_outbox);
    }

    public async Task SendAsync(NotificationJob job, CancellationToken cancellationToken)
    {
        var path = Path.Combine(_outbox, job.IdempotencyKey + ".sms");
        if (File.Exists(path)) return;
        await File.WriteAllTextAsync(path, $"To: {job.To}{Environment.NewLine}{job.TextBody}", Encoding.UTF8, cancellationToken);
    }
}
