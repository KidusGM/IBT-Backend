using System.Threading.Channels; using AddisEatsNew.Api.Models.Notifications;
namespace AddisEatsNew.Api.Services.NotificationServices;
public sealed class NotificationQueue
{
    private readonly Channel<NotificationJob> _channel=Channel.CreateBounded<NotificationJob>(new BoundedChannelOptions(100){FullMode=BoundedChannelFullMode.Wait,SingleReader=true,SingleWriter=false});
    public ValueTask EnqueueAsync(NotificationJob job,CancellationToken ct=default)=>_channel.Writer.WriteAsync(job,ct);
    public IAsyncEnumerable<NotificationJob> ReadAllAsync(CancellationToken ct)=>_channel.Reader.ReadAllAsync(ct);
}
