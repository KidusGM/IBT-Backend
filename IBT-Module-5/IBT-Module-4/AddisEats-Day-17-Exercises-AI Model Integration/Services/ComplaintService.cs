using AddisEats_Day_5_RestaurantService.AI;
using AddisEats_Day_5_RestaurantService.Models;

namespace AddisEats_Day_5_RestaurantService.Services;

public sealed class ComplaintService
{
    private readonly List<Complaint> _complaints = new();
    private readonly ComplaintClassifier _classifier;
    private readonly ILogger<ComplaintService> _logger;
    private int _nextId = 1;
    private readonly object _lock = new();

    public ComplaintService(
        ComplaintClassifier classifier,
        ILogger<ComplaintService> logger)
    {
        _classifier = classifier;
        _logger = logger;
    }

    public Complaint Create(int orderId, int customerId, string text)
    {
        var complaint = new Complaint
        {
            Id = _nextId++,
            OrderId = orderId,
            CustomerId = customerId,
            Text = text,
            Queue = "default",
            CreatedAtUtc = DateTime.UtcNow
        };

        lock (_lock)
            _complaints.Add(complaint);

        return complaint;
    }

    public async Task ClassifyAndRouteAsync(
        Complaint complaint,
        CancellationToken cancellationToken = default)
    {
        var sanitized = ComplaintTextSanitizer.StripPhoneNumbers(complaint.Text);

        _logger.LogInformation(
            "Complaint {ComplaintId} text length before AI sanitization: {BeforeLength}, after: {AfterLength}",
            complaint.Id, complaint.Text.Length, sanitized.Length);

        var result = await _classifier.ClassifyAsync(
            sanitized, cancellationToken);

        lock (_lock)
        {
            if (result.Success && result.Value is not null)
            {
                complaint.Category = result.Value.Category;
                complaint.Confidence = result.Value.Confidence;
                complaint.Queue = result.Value.Category;
            }
            else
            {
                complaint.Category = "Other";
                complaint.Confidence = null;
                complaint.Queue = "default";
            }
        }

        _logger.LogInformation(
            "Complaint {ComplaintId} routed to {Queue}. Classification success: {Success}. Validation/provider result: {Error}",
            complaint.Id, complaint.Queue, result.Success, result.Error ?? "accepted");
    }

    public List<Complaint> GetAll() =>
        _complaints.OrderByDescending(x => x.Id).ToList();
}
