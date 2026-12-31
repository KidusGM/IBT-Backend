using System.Collections.Concurrent;
using AddisEatsNew.Api.Models.Complaints;
namespace AddisEatsNew.Api.Services.ComplaintServices;
public sealed class ComplaintService
{
    private readonly ConcurrentDictionary<Guid,Complaint> _items=new();
    private readonly ComplaintQueue _queue;
    public ComplaintService(ComplaintQueue queue)=>_queue=queue;
    public Complaint Create(string text,int customerId)
    {
        var item=new Complaint{Text=text,CustomerUserId=customerId};
        _items[item.Id]=item;
        if(!_queue.TryEnqueue(new ComplaintClassificationJob(item.Id))) item.ClassificationStatus="Queued";
        return item;
    }
    public Complaint? Get(Guid id)=>_items.GetValueOrDefault(id);
    public IEnumerable<Complaint> All()=>_items.Values;
}
