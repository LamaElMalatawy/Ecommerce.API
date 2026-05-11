using Ecommerce.API.Controllers;
using Ecommerce.API.Entities;
using Ecommerce.API.Models;
using Ecommerce.API.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace Ecommerce.API;

public class ProductsControllerTests
{
    [Fact]
    public async Task GetAll_ReturnsOkWithProducts()
    {
        var products = new List<GetProductDto>
        {
            new GetProductDto { Id = 1, Name = "Laptop", Description = "Portable", Price = 999.99m, CategoryId = 1, CategoryName = "Electronics" },
            new GetProductDto { Id = 2, Name = "Book", Description = "Fiction", Price = 19.99m, CategoryId = 2, CategoryName = "Books" }
        };

        var mockService = new Mock<IProductService>();
        mockService.Setup(s => s.GetAllProductsAsync()).ReturnsAsync(products);

        var controller = new ProductsController(mockService.Object);
        var result = await controller.GetAll();

        var returnedProducts = Assert.IsType<List<GetProductDto>>(result.Value);
        Assert.Equal(2, returnedProducts.Count);
    }

    [Fact]
    public async Task GetById_ReturnsOk_WhenProductExists()
    {
        var product = new GetProductDto { Id = 1, Name = "Laptop", Description = "Portable", Price = 999.99m, CategoryId = 1, CategoryName = "Electronics" };
        var mockService = new Mock<IProductService>();
        mockService.Setup(s => s.GetProductByIdAsync(1)).ReturnsAsync(product);

        var controller = new ProductsController(mockService.Object);
        var result = await controller.GetById(1);

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returnedProduct = Assert.IsType<GetProductDto>(okResult.Value);
        Assert.Equal(product.Id, returnedProduct.Id);
    }

    [Fact]
    public async Task GetById_ReturnsNotFound_WhenProductMissing()
    {
        var mockService = new Mock<IProductService>();
        mockService.Setup(s => s.GetProductByIdAsync(1)).ReturnsAsync((GetProductDto?)null);

        var controller = new ProductsController(mockService.Object);
        var result = await controller.GetById(1);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task Create_ReturnsCreatedAtAction_WithDto()
    {
        var dto = new CreateUpdateProductDto { Name = "New Product", Description = "New Desc", Price = 49.99m, CategoryId = 1 };
        var createdDto = new GetProductDto { Id = 1, Name = dto.Name, Description = dto.Description, Price = dto.Price, CategoryId = dto.CategoryId, CategoryName = "Electronics" };

        var mockService = new Mock<IProductService>();
        mockService.Setup(s => s.CreateProductAsync(It.IsAny<Product>())).ReturnsAsync(createdDto);

        var controller = new ProductsController(mockService.Object);
        var result = await controller.Create(dto);

        var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(nameof(controller.GetById), createdResult.ActionName);
        var returnedDto = Assert.IsType<GetProductDto>(createdResult.Value);
        Assert.Equal(createdDto.Id, returnedDto.Id);
    }

    [Fact]
    public async Task Update_ReturnsOk_WithUpdatedDto()
    {
        var dto = new CreateUpdateProductDto { Name = "Updated Product", Description = "Updated Desc", Price = 79.99m, CategoryId = 1 };
        var updatedDto = new GetProductDto { Id = 1, Name = dto.Name, Description = dto.Description, Price = dto.Price, CategoryId = dto.CategoryId, CategoryName = "Electronics" };

        var mockService = new Mock<IProductService>();
        mockService.Setup(s => s.UpdateProductAsync(1, It.IsAny<Product>())).ReturnsAsync(updatedDto);

        var controller = new ProductsController(mockService.Object);
        var result = await controller.Update(1, dto);

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returnedDto = Assert.IsType<GetProductDto>(okResult.Value);
        Assert.Equal(updatedDto.Name, returnedDto.Name);
    }

    [Fact]
    public async Task Update_ReturnsNotFound_WhenProductMissing()
    {
        var dto = new CreateUpdateProductDto { Name = "Updated", Description = "Updated Desc", Price = 29.99m, CategoryId = 1 };
        var mockService = new Mock<IProductService>();
        mockService.Setup(s => s.UpdateProductAsync(1, It.IsAny<Product>())).ReturnsAsync((GetProductDto?)null);

        var controller = new ProductsController(mockService.Object);
        var result = await controller.Update(1, dto);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task Delete_ReturnsNoContent_WhenSuccessful()
    {
        var mockService = new Mock<IProductService>();
        mockService.Setup(s => s.DeleteProductAsync(1)).ReturnsAsync(true);

        var controller = new ProductsController(mockService.Object);
        var result = await controller.Delete(1);

        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task Delete_ReturnsNotFound_WhenProductMissing()
    {
        var mockService = new Mock<IProductService>();
        mockService.Setup(s => s.DeleteProductAsync(1)).ReturnsAsync(false);

        var controller = new ProductsController(mockService.Object);
        var result = await controller.Delete(1);

        Assert.IsType<NotFoundResult>(result);
    }
}