using AddisEatsNew.Api.DTOs;
using AddisEatsNew.Api.Models;
using AddisEatsNew.Api.Common;
namespace AddisEatsNew.Api.Services.OrderServices;
public interface IOrderServices
{
    Order? GetById(int id);
    IReadOnlyList<Order> GetAll();
    Result<Order> CreateOrder(CreateOrderDTO createDTO, int customerUserId);
    Result<Order> ChangeStatus(int id, string status);
}
