using System.Net;
using System.Text;

namespace AddisEats_Day_5_RestaurantService.Notifications;

public sealed class FileEmailSender : IEmailSender
{
    private readonly string _outboxPath;
    public FileEmailSender(IWebHostEnvironment environment)
    {
        _outboxPath = Path.Combine(environment.ContentRootPath, "outbox");
        Directory.CreateDirectory(_outboxPath);
    }

    public async Task SendAsync(EmailMessage message, string idempotencyKey, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(idempotencyKey)) throw new ArgumentException("An idempotency key is required.", nameof(idempotencyKey));
        var safeKey = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(Encoding.UTF8.GetBytes(idempotencyKey)));
        var path = Path.Combine(_outboxPath, $"{safeKey}.eml");
        if (File.Exists(path)) return;

        var content = new StringBuilder()
            .AppendLine($"To: {message.To}")
            .AppendLine($"Subject: {message.Subject}")
            .AppendLine("MIME-Version: 1.0")
            .AppendLine("Content-Type: multipart/alternative; boundary="addiseats-boundary"")
            .AppendLine()
            .AppendLine("--addiseats-boundary")
            .AppendLine("Content-Type: text/plain; charset=utf-8")
            .AppendLine("Content-Transfer-Encoding: 8bit")
            .AppendLine()
            .AppendLine(message.TextBody)
            .AppendLine("--addiseats-boundary")
            .AppendLine("Content-Type: text/html; charset=utf-8")
            .AppendLine("Content-Transfer-Encoding: 8bit")
            .AppendLine()
            .AppendLine(message.HtmlBody)
            .AppendLine("--addiseats-boundary--")
            .ToString();
        try
        {
            await using var stream = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None, 4096, useAsync: true);
            var bytes = Encoding.UTF8.GetBytes(content);
            await stream.WriteAsync(bytes, cancellationToken);
        }
        catch (IOException) when (File.Exists(path)) { /* A concurrent retry already wrote this idempotency key. */ }
    }
}
