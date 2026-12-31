using System.Threading.Channels;
using AddisEatsNew.Api.Models.Notifications;

namespace AddisEatsNew.Api.Services.NotificationServices;

public sealed class NotificationQueue
{
    private readonly Channel<NotificationJob> _channel = Channel.CreateBounded<NotificationJob>(
        new BoundedChannelOptions(250)
        {
            FullMode = BoundedChannelFullMode.Wait,
            SingleReader = true,
            SingleWriter = false,
            AllowSynchronousContinuations = false
        });

    public bool TryEnqueue(NotificationJob job) => _channel.Writer.TryWrite(job);
    public IAsyncEnumerable<NotificationJob> ReadAllAsync(CancellationToken cancellationToken) =>
        _channel.Reader.ReadAllAsync(cancellationToken);
}
