using System.Collections.Concurrent; using System.Text; using AddisEatsNew.Api.Models.Notifications;
namespace AddisEatsNew.Api.Services.NotificationServices;
public sealed class NotificationWorker : BackgroundService
{
    private readonly NotificationQueue _queue; private readonly ILogger<NotificationWorker> _logger; private readonly string _outbox;
    private readonly ConcurrentDictionary<string,byte> _sent=new();
    public NotificationWorker(NotificationQueue queue,IWebHostEnvironment env,ILogger<NotificationWorker> logger){_queue=queue;_logger=logger;_outbox=Path.Combine(env.ContentRootPath,"App_Data","EmailOutbox");Directory.CreateDirectory(_outbox);}
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach(var job in _queue.ReadAllAsync(stoppingToken))
        {
            if(_sent.ContainsKey(job.IdempotencyKey))continue;
            Exception? last=null;
            for(var attempt=1;attempt<=5&&!stoppingToken.IsCancellationRequested;attempt++)
            {
                try
                {
                    var safeSubject=job.Subject.Replace("\r"," ").Replace("\n"," ");
                    var body=$"To: {job.To}\nSubject: {safeSubject}\nMIME-Version: 1.0\nContent-Type: multipart/alternative; boundary=\"addiseats\"\n\n--addiseats\nContent-Type: text/plain; charset=utf-8\n\n{job.TextBody}\n--addiseats\nContent-Type: text/html; charset=utf-8\n\n{job.HtmlBody}\n--addiseats--";
                    await File.WriteAllTextAsync(Path.Combine(_outbox,job.IdempotencyKey+".eml"),body,Encoding.UTF8,stoppingToken);
                    _sent.TryAdd(job.IdempotencyKey,0);last=null;break;
                }
                catch(Exception ex){last=ex;await Task.Delay(TimeSpan.FromSeconds(Math.Pow(2,attempt-1)),stoppingToken);}
            }
            if(last is not null){var dlq=Path.Combine(_outbox,"dead-letter.log");await File.AppendAllTextAsync(dlq,$"{job.IdempotencyKey}|{job.EventName}|{last.GetType().Name}{Environment.NewLine}",stoppingToken);_logger.LogError(last,"Notification {Key} moved to dead letter",job.IdempotencyKey);}
        }
    }
}
