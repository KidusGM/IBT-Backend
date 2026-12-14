using AddisEatsNew.Api.Models.Notifications;
namespace AddisEatsNew.Api.Services.NotificationServices;
public sealed class FileEmailChannel : INotificationChannel
{
    private readonly string _path;
    public FileEmailChannel(IWebHostEnvironment env){_path=Path.Combine(env.ContentRootPath,"App_Data","EmailOutbox");Directory.CreateDirectory(_path);}
    public Task SendAsync(NotificationJob job,CancellationToken ct)=>File.WriteAllTextAsync(Path.Combine(_path,job.IdempotencyKey+".eml"),$"To: {job.To}\nSubject: {job.Subject}\n\n{job.TextBody}\n\n{job.HtmlBody}",ct);
}
