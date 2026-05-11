using Ecommerce.API.Entities;
using Ecommerce.API.Models;

namespace Ecommerce.API.Services;

public interface IProductService
{  
    Task<List<GetProductDto>> GetAllProductsAsync();
    Task<GetProductDto?> GetProductByIdAsync(int id);
    Task<GetProductDto> CreateProductAsync(Product product);
    Task<GetProductDto?> UpdateProductAsync(int id, Product product);
    Task<bool> DeleteProductAsync(int id);
}
