using Ecommerce.API.Entities;
using Ecommerce.API.Models;

namespace Ecommerce.API.Services;

public interface ICategoryService
{
    Task<List<GetCategoryDto>> GetAllCategoriesAsync();
    Task<GetCategoryDto?> GetCategoryByIdAsync(int id);
    Task<GetCategoryDto> CreateCategoryAsync(Category category);
    Task<GetCategoryDto?> UpdateCategoryAsync(int id, Category category);
    Task<bool> DeleteCategoryAsync(int id);
}
