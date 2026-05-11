using Ecommerce.API.Entities;

namespace Ecommerce.API.Repositories;

public interface IProductRepository
{
    Task<Product> AddAsync(Product product);
    Task<List<Product>> GetAllWithCategoryAsync();
    Task<Product?> GetByIdWithCategoryAsync(int id);
    Task<Product?> GetByIdAsync(int id);
    void Remove(Product product);
    Task SaveChangesAsync();
}
