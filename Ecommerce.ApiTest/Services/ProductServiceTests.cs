using Ecommerce.API.Entities;
using Ecommerce.API.Models;
using Ecommerce.API.Repositories;
using Ecommerce.API.Services;
using Moq;
using Xunit;

namespace Ecommerce.API;

public class ProductServiceTests
{
    [Fact]
    public async Task CreateProductAsync_ReturnsDtoAndSavesProduct()
    {
        var product = new Product
        {
            Id = 1,
            Name = "Test Product",
            Description = "A new product",
            Price = 19.99m,
            CategoryId = 1
        };

        var mockRepo = new Mock<IProductRepository>();
        mockRepo.Setup(r => r.AddAsync(It.IsAny<Product>())).ReturnsAsync((Product p) => p);
        mockRepo.Setup(r => r.SaveChangesAsync()).Returns(Task.CompletedTask);

        var service = new ProductService(mockRepo.Object);
        var result = await service.CreateProductAsync(product);

        Assert.NotNull(result);
        Assert.Equal(product.Name, result.Name);
        Assert.Equal(product.Price, result.Price);
        mockRepo.Verify(r => r.AddAsync(product), Times.Once);
        mockRepo.Verify(r => r.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task GetProductByIdAsync_ReturnsMappedDto_WhenFound()
    {
        var category = new Category { Id = 1, Name = "Electronics", Description = "Devices" };
        var product = new Product
        {
            Id = 1,
            Name = "Laptop",
            Description = "Portable computer",
            Price = 999.99m,
            CategoryId = category.Id,
            Category = category
        };

        var mockRepo = new Mock<IProductRepository>();
        mockRepo.Setup(r => r.GetByIdWithCategoryAsync(product.Id)).ReturnsAsync(product);

        var service = new ProductService(mockRepo.Object);
        var result = await service.GetProductByIdAsync(product.Id);

        Assert.NotNull(result);
        Assert.Equal(product.Id, result!.Id);
        Assert.Equal(product.Name, result.Name);
        Assert.Equal(category.Name, result.CategoryName);
    }

    [Fact]
    public async Task GetAllProductsAsync_ReturnsMappedDtos()
    {
        var category = new Category { Id = 1, Name = "Books", Description = "Printed books" };
        var products = new List<Product>
        {
            new Product { Id = 1, Name = "Book A", Description = "First book", Price = 10m, CategoryId = category.Id, Category = category },
            new Product { Id = 2, Name = "Book B", Description = "Second book", Price = 15m, CategoryId = category.Id, Category = category }
        };

        var mockRepo = new Mock<IProductRepository>();
        mockRepo.Setup(r => r.GetAllWithCategoryAsync()).ReturnsAsync(products);

        var service = new ProductService(mockRepo.Object);
        var result = await service.GetAllProductsAsync();

        Assert.Equal(2, result.Count);
        Assert.All(result, dto => Assert.Equal(category.Name, dto.CategoryName));
    }

    [Fact]
    public async Task UpdateProductAsync_ReturnsNull_WhenProductNotFound()
    {
        var mockRepo = new Mock<IProductRepository>();
        mockRepo.Setup(r => r.GetByIdAsync(It.IsAny<int>())).ReturnsAsync((Product?)null);

        var service = new ProductService(mockRepo.Object);
        var result = await service.UpdateProductAsync(1, new Product { Name = "Updated", Description = "Updated desc", Price = 20m, CategoryId = 1 });

        Assert.Null(result);
    }

    [Fact]
    public async Task UpdateProductAsync_UpdatesFields_WhenFound()
    {
        var product = new Product { Id = 1, Name = "Product A", Description = "Original", Price = 5m, CategoryId = 1 };
        var request = new Product { Name = "Product A Updated", Description = "Updated", Price = 10m, CategoryId = 2 };

        var mockRepo = new Mock<IProductRepository>();
        mockRepo.Setup(r => r.GetByIdAsync(product.Id)).ReturnsAsync(product);
        mockRepo.Setup(r => r.SaveChangesAsync()).Returns(Task.CompletedTask);

        var service = new ProductService(mockRepo.Object);
        var result = await service.UpdateProductAsync(product.Id, request);

        Assert.NotNull(result);
        Assert.Equal(request.Name, result!.Name);
        Assert.Equal(request.Price, result.Price);
        mockRepo.Verify(r => r.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task DeleteProductAsync_ReturnsFalse_WhenProductMissing()
    {
        var mockRepo = new Mock<IProductRepository>();
        mockRepo.Setup(r => r.GetByIdAsync(It.IsAny<int>())).ReturnsAsync((Product?)null);

        var service = new ProductService(mockRepo.Object);
        var result = await service.DeleteProductAsync(1);

        Assert.False(result);
    }

    [Fact]
    public async Task DeleteProductAsync_RemovesProduct_WhenExists()
    {
        var product = new Product { Id = 1, Name = "Product A", Description = "Desc", Price = 10m, CategoryId = 1 };
        var mockRepo = new Mock<IProductRepository>();
        mockRepo.Setup(r => r.GetByIdAsync(product.Id)).ReturnsAsync(product);
        mockRepo.Setup(r => r.SaveChangesAsync()).Returns(Task.CompletedTask);

        var service = new ProductService(mockRepo.Object);
        var result = await service.DeleteProductAsync(product.Id);

        Assert.True(result);
        mockRepo.Verify(r => r.Remove(product), Times.Once);
        mockRepo.Verify(r => r.SaveChangesAsync(), Times.Once);
    }
}