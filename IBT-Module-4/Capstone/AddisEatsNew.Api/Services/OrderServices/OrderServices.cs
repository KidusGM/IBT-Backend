using System.Collections.Concurrent;
using AddisEatsNew.Api.Common; using AddisEatsNew.Api.DTOs; using AddisEatsNew.Api.Models; using AddisEatsNew.Api.Services.RestaurantServices;
namespace AddisEatsNew.Api.Services.OrderServices;
public class OrderServices : IOrderServices
{
    private static readonly ConcurrentDictionary<int,Order> Orders=new(); private static int _nextId;
    private readonly IRestaurantService _restaurants; private readonly ILogger<OrderServices> _logger;
    public OrderServices(IRestaurantService restaurants,ILogger<OrderServices> logger){_restaurants=restaurants;_logger=logger;}
    public Order? GetById(int id)=>Orders.GetValueOrDefault(id);
    public Result<Order> CreateOrder(CreateOrderDTO dto,int customerUserId)
    {
        var restaurant=_restaurants.GetById(dto.RestaurantId);
        if(restaurant is null) return Result<Order>.Fail("RESTAURANT_NOT_FOUND","The selected restaurant is unavailable.",404);
        if(!restaurant.IsActive) return Result<Order>.Fail("RESTAURANT_NOT_ACTIVE","The selected restaurant is not active.",409);
        var order=new Order { Id=Interlocked.Increment(ref _nextId),RestaurantId=dto.RestaurantId,MenuItemId=dto.MenuItemId,
            CustomerName=dto.CustomerName,CustomerPhone=dto.CustomerPhone,DeliveryAddress=dto.DeliveryAddress,
            Quantity=dto.Quantity,TotalAmount=dto.TotalAmount,CustomerUserId=customerUserId };
        Orders[order.Id]=order; _logger.LogInformation("Order {OrderId} created for customer {CustomerId}",order.Id,customerUserId);
        return Result<Order>.Ok(order);
    }
}
