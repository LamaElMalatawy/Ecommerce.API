using Ecommerce.API.Entities;

namespace Ecommerce.API.Repositories;

public interface IOrderRepository
{
    Task<Order> AddAsync(Order order);
    Task<List<Order>> GetAllWithItemsAsync();
    Task<Order?> GetByIdWithItemsAsync(int id);
    Task<Order?> GetByIdAsync(int id);
    void Remove(Order order);
    Task SaveChangesAsync();
}
