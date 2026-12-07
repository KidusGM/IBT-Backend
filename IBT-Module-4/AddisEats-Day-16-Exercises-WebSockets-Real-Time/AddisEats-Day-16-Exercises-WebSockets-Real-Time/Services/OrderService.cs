using AddisEats_Day_5_RestaurantService.Models;
using AddisEats_Day_5_RestaurantService.Notifications;
using AddisEats_Day_5_RestaurantService.RealTime;

namespace AddisEats_Day_5_RestaurantService.Services;

public class OrderService
{
    private readonly List<Order> _orders = new();
    private int _nextId = 1;

    public event Action<OrderPlacedEvent>? OrderPlaced;
    public event Func<OrderStatusChangedEvent, Task>? OrderStatusChanged;

    public Order Create(int customerId, int restaurantId, decimal totalEtb)
    {
        var order = new Order
        {
            Id = _nextId++,
            CustomerId = customerId,
            RestaurantId = restaurantId,
            TotalEtb = totalEtb,
            CreatedAtUtc = DateTime.UtcNow,
            Status = "Pending"
        };

        _orders.Add(order);
        OrderPlaced?.Invoke(new OrderPlacedEvent(order.Id, order.CustomerId, order.TotalEtb, order.CreatedAtUtc));
        return order;
    }


    public async Task<Order?> UpdateStatusAsync(int orderId, string status)
    {
        var order = GetById(orderId);
        if (order is null) return null;

        order.Status = status;
        var notification = new OrderStatusChangedEvent(order.Id, order.Status, DateTime.UtcNow);
        var handlers = OrderStatusChanged;
        if (handlers is not null)
        {
            foreach (var callback in handlers.GetInvocationList())
                await ((Func<OrderStatusChangedEvent, Task>)callback)(notification);
        }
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
