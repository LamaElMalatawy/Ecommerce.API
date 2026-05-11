using Ecommerce.API.Entities;

namespace Ecommerce.API.Repositories;

public interface ICategoryRepository
{
    Task<Category> AddAsync(Category category);
    Task<List<Category>> GetAllAsync();
    Task<Category?> GetByIdAsync(int id);
    void Remove(Category category);
    Task SaveChangesAsync();
}
