using Ecommerce.API.Entities;
using Ecommerce.API.Models;

namespace Ecommerce.API.Services;

public interface IOrderService
{
    Task<List<GetOrderDto>> GetAllOrdersAsync();
    Task<GetOrderDto?> GetOrderByIdAsync(int id);
    Task<GetOrderDto> CreateOrderAsync(Order order);
    Task<GetOrderDto?> UpdateOrderAsync(int id, Order order);
    Task<bool> DeleteOrderAsync(int id);
}
