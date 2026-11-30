namespace AddisEats_Day_5_RestaurantService.Models;

public class User
{
    public int Id { get; set; }
    public string MobileNumber { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public string Role { get; set; } = "Customer";
}
