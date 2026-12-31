using System.Text;
using AddisEatsNew.Api.Models.Notifications;

namespace AddisEatsNew.Api.Services.NotificationServices;

// Development adapter. Replace with an SMTP/provider adapter without changing the queue/worker.
public sealed class FileEmailChannel : INotificationChannel
{
    private readonly string _outbox;

    public FileEmailChannel(IWebHostEnvironment environment)
    {
        _outbox = Path.Combine(environment.ContentRootPath, "App_Data", "EmailOutbox");
        Directory.CreateDirectory(_outbox);
    }

    public async Task SendAsync(NotificationJob job, CancellationToken cancellationToken)
    {
        var subject = job.Subject.Replace("\r", " ").Replace("\n", " ");
        var body = $"To: {job.To}\nSubject: {subject}\nMIME-Version: 1.0\nContent-Type: multipart/alternative; boundary=\"addiseats\"\n\n" +
                   $"--addiseats\nContent-Type: text/plain; charset=utf-8\n\n{job.TextBody}\n" +
                   $"--addiseats\nContent-Type: text/html; charset=utf-8\n\n{job.HtmlBody}\n--addiseats--";
        var path = Path.Combine(_outbox, job.IdempotencyKey + ".eml");
        if (File.Exists(path)) return;
        await File.WriteAllTextAsync(path, body, Encoding.UTF8, cancellationToken);
    }
}
