namespace AddisEats_Day_5_RestaurantService.Models;

public sealed class Complaint
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public string Text { get; set; } = string.Empty;
    public string Queue { get; set; } = "default";
    public string? Category { get; set; }
    public decimal? Confidence { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}
