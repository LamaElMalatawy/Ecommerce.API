using System.Linq;
using Ecommerce.API.Entities;
using Ecommerce.API.Models;
using Ecommerce.API.Repositories;

namespace Ecommerce.API.Services;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _repository;

    public CategoryService(ICategoryRepository repository)
    {
        _repository = repository;
    }

    public async Task<GetCategoryDto> CreateCategoryAsync(Category category)
    {
        category.CreatedAt = DateTime.UtcNow;
        category.UpdatedAt = DateTime.UtcNow;

        var created = await _repository.AddAsync(category);
        await _repository.SaveChangesAsync();
        return MapToDto(created);
    }

    public async Task<bool> DeleteCategoryAsync(int id)
    {
        var category = await _repository.GetByIdAsync(id);
        if (category == null)
        {
            return false;
        }

        _repository.Remove(category);
        await _repository.SaveChangesAsync();

        return true;
    }

    public async Task<List<GetCategoryDto>> GetAllCategoriesAsync()
    {
        var categories = await _repository.GetAllAsync();
        return categories.Select(MapToDto).ToList();
    }

    public async Task<GetCategoryDto?> GetCategoryByIdAsync(int id)
    {
        var category = await _repository.GetByIdAsync(id);
        return category == null ? null : MapToDto(category);
    }

    public async Task<GetCategoryDto?> UpdateCategoryAsync(int id, Category category)
    {
        var existing = await _repository.GetByIdAsync(id);
        if (existing == null)
        {
            return null;
        }

        existing.Name = category.Name;
        existing.Description = category.Description;
        existing.UpdatedAt = DateTime.UtcNow;

        await _repository.SaveChangesAsync();
        return MapToDto(existing);
    }

    private static GetCategoryDto MapToDto(Category category)
    {
        return new GetCategoryDto
        {
            Id = category.Id,
            Name = category.Name,
            Description = category.Description,
            CreatedAt = category.CreatedAt,
            UpdatedAt = category.UpdatedAt
        };
    }
}
