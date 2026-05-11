using System.Linq;
using Ecommerce.API.Entities;
using Ecommerce.API.Models;
using Ecommerce.API.Repositories;

namespace Ecommerce.API.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _repository;

    public ProductService(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<GetProductDto> CreateProductAsync(Product product)
    {
        var created = await _repository.AddAsync(product);
        await _repository.SaveChangesAsync();
        return MapToDto(created);
    }

    public async Task<bool> DeleteProductAsync(int id)
    {
        var product = await _repository.GetByIdAsync(id);
        if (product == null)
        {
            return false;
        }

        _repository.Remove(product);
        await _repository.SaveChangesAsync();
        return true;
    }

    public async Task<List<GetProductDto>> GetAllProductsAsync()
    {
        var products = await _repository.GetAllWithCategoryAsync();
        return products.Select(MapToDto).ToList();
    }

    public async Task<GetProductDto?> GetProductByIdAsync(int id)
    {
        var product = await _repository.GetByIdWithCategoryAsync(id);
        return product == null ? null : MapToDto(product);
    }

    public async Task<GetProductDto?> UpdateProductAsync(int id, Product product)
    {
        var existing = await _repository.GetByIdAsync(id);
        if (existing == null)
        {
            return null;
        }

        existing.Name = product.Name;
        existing.Description = product.Description;
        existing.Price = product.Price;
        existing.CategoryId = product.CategoryId;

        await _repository.SaveChangesAsync();
        return MapToDto(existing);
    }

    private static GetProductDto MapToDto(Product product)
    {
        return new GetProductDto
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            CategoryId = product.CategoryId,
            CategoryName = product.Category?.Name
        };
    }
}
