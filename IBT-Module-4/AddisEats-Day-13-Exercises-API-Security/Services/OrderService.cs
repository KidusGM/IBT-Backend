using AddisEats_Day_5_RestaurantService.Models;

namespace AddisEats_Day_5_RestaurantService.Services;

public class OrderService
{
    private readonly List<Order> _orders = new();
    private int _nextId = 1;

    public Order Create(int customerId, int restaurantId, decimal totalEtb)
    {
        var order = new Order
        {
            Id = _nextId++,
            CustomerId = customerId,
            RestaurantId = restaurantId,
            TotalEtb = totalEtb,
            CreatedAtUtc = DateTime.UtcNow
        };

        _orders.Add(order);
        return order;
    }

    public Order? GetById(int id) =>
        _orders.FirstOrDefault(o => o.Id == id);

    public List<Order> GetForCustomer(int customerId) =>
        _orders
            .Where(o => o.CustomerId == customerId)
            .OrderByDescending(o => o.Id)
            .ToList();

    public List<Order> GetForRestaurant(int restaurantId) =>
        _orders
            .Where(o => o.RestaurantId == restaurantId)
            .OrderByDescending(o => o.Id)
            .ToList();
}
