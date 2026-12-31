namespace AddisEats_Day_5_RestaurantService.Models;

public class Order
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public int RestaurantId { get; set; }
    public decimal TotalEtb { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}
