namespace AddisEats_Day_5_RestaurantService.Models;

public class Order
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public int RestaurantId { get; set; }
    public decimal TotalEtb { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public string Status { get; set; } = "Pending";
    public string? CourierConfirmationFileName { get; set; }
    public string? CourierConfirmationOriginalName { get; set; }
    public string? CourierConfirmationContentType { get; set; }
}
