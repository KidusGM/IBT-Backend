namespace AddisEatsNew.Api.Services.ComplaintServices;
public sealed class ComplaintClassificationWorker : BackgroundService
{
    private readonly ComplaintQueue _queue; private readonly ComplaintService _complaints;
    private readonly IAiClient _ai; private readonly IConfiguration _configuration;
    private readonly ILogger<ComplaintClassificationWorker> _logger;
    public ComplaintClassificationWorker(ComplaintQueue queue,ComplaintService complaints,IAiClient ai,IConfiguration configuration,ILogger<ComplaintClassificationWorker> logger)
    { _queue=queue;_complaints=complaints;_ai=ai;_configuration=configuration;_logger=logger; }
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach(var job in _queue.ReadAllAsync(stoppingToken))
        {
            var complaint=_complaints.Get(job.ComplaintId); if(complaint is null) continue;
            if(!_configuration.GetValue<bool>("AI:Enabled")) { complaint.ClassificationStatus="Disabled";continue; }
            var result=await _ai.ClassifyComplaintAsync(complaint.Text,stoppingToken);
            if(result.IsSuccess && result.Value is not null)
            { complaint.ClassificationCategory=result.Value.Category;complaint.ClassificationStatus="Classified"; }
            else
            { complaint.ClassificationStatus="Unavailable";_logger.LogInformation("Complaint {ComplaintId} classification unavailable: {ErrorCode}",complaint.Id,result.Error?.Code); }
        }
    }
}
