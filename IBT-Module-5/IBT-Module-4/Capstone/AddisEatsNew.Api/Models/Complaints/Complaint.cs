namespace AddisEatsNew.Api.Models.Complaints;
public sealed class Complaint
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public int CustomerUserId { get; init; }
    public string Text { get; init; } = "";
    public DateTime CreatedAtUtc { get; init; } = DateTime.UtcNow;
    public string ClassificationStatus { get; set; } = "Pending";
    public string ClassificationCategory { get; set; } = "Other";
}
