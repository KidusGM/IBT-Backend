using System.Threading.Channels;
namespace AddisEatsNew.Api.Services.ComplaintServices;
public sealed record ComplaintClassificationJob(Guid ComplaintId);
public sealed class ComplaintQueue
{
    private readonly Channel<ComplaintClassificationJob> _channel=Channel.CreateBounded<ComplaintClassificationJob>(
        new BoundedChannelOptions(200){FullMode=BoundedChannelFullMode.DropWrite,SingleReader=true,SingleWriter=false});
    public bool TryEnqueue(ComplaintClassificationJob job)=>_channel.Writer.TryWrite(job);
    public IAsyncEnumerable<ComplaintClassificationJob> ReadAllAsync(CancellationToken ct)=>_channel.Reader.ReadAllAsync(ct);
}
