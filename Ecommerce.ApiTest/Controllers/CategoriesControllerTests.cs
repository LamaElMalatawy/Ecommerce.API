using Ecommerce.API.Controllers;
using Ecommerce.API.Entities;
using Ecommerce.API.Models;
using Ecommerce.API.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace Ecommerce.API;

public class CategoriesControllerTests
{
    [Fact]
    public async Task GetAll_ReturnsOkWithCategories()
    {
        var categories = new List<GetCategoryDto>
        {
            new GetCategoryDto { Id = 1, Name = "Electronics", Description = "Devices", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new GetCategoryDto { Id = 2, Name = "Books", Description = "Printed", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow }
        };

        var mockService = new Mock<ICategoryService>();
        mockService.Setup(s => s.GetAllCategoriesAsync()).ReturnsAsync(categories);

        var controller = new CategoriesController(mockService.Object);
        var result = await controller.GetAll();

        var returnedCategories = Assert.IsType<List<GetCategoryDto>>(result.Value);
        Assert.Equal(2, returnedCategories.Count);
    }

    [Fact]
    public async Task GetById_ReturnsOk_WhenCategoryExists()
    {
        var category = new GetCategoryDto { Id = 1, Name = "Electronics", Description = "Devices", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow };
        var mockService = new Mock<ICategoryService>();
        mockService.Setup(s => s.GetCategoryByIdAsync(1)).ReturnsAsync(category);

        var controller = new CategoriesController(mockService.Object);
        var result = await controller.GetById(1);

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returnedCategory = Assert.IsType<GetCategoryDto>(okResult.Value);
        Assert.Equal(category.Id, returnedCategory.Id);
    }

    [Fact]
    public async Task GetById_ReturnsNotFound_WhenCategoryMissing()
    {
        var mockService = new Mock<ICategoryService>();
        mockService.Setup(s => s.GetCategoryByIdAsync(1)).ReturnsAsync((GetCategoryDto?)null);

        var controller = new CategoriesController(mockService.Object);
        var result = await controller.GetById(1);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task Create_ReturnsCreatedAtAction_WithDto()
    {
        var dto = new CreateUpdateCategoryDto { Name = "New Category", Description = "New Desc" };
        var createdDto = new GetCategoryDto { Id = 1, Name = dto.Name, Description = dto.Description, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow };

        var mockService = new Mock<ICategoryService>();
        mockService.Setup(s => s.CreateCategoryAsync(It.IsAny<Category>())).ReturnsAsync(createdDto);

        var controller = new CategoriesController(mockService.Object);
        var result = await controller.Create(dto);

        var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(nameof(controller.GetById), createdResult.ActionName);
        var returnedDto = Assert.IsType<GetCategoryDto>(createdResult.Value);
        Assert.Equal(createdDto.Id, returnedDto.Id);
    }

    [Fact]
    public async Task Update_ReturnsOk_WithUpdatedDto()
    {
        var dto = new CreateUpdateCategoryDto { Name = "Updated", Description = "Updated Desc" };
        var updatedDto = new GetCategoryDto { Id = 1, Name = dto.Name, Description = dto.Description, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow };

        var mockService = new Mock<ICategoryService>();
        mockService.Setup(s => s.UpdateCategoryAsync(1, It.IsAny<Category>())).ReturnsAsync(updatedDto);

        var controller = new CategoriesController(mockService.Object);
        var result = await controller.Update(1, dto);

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returnedDto = Assert.IsType<GetCategoryDto>(okResult.Value);
        Assert.Equal(updatedDto.Name, returnedDto.Name);
    }

    [Fact]
    public async Task Update_ReturnsNotFound_WhenCategoryMissing()
    {
        var dto = new CreateUpdateCategoryDto { Name = "Updated", Description = "Updated Desc" };
        var mockService = new Mock<ICategoryService>();
        mockService.Setup(s => s.UpdateCategoryAsync(1, It.IsAny<Category>())).ReturnsAsync((GetCategoryDto?)null);

        var controller = new CategoriesController(mockService.Object);
        var result = await controller.Update(1, dto);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task Delete_ReturnsNoContent_WhenSuccessful()
    {
        var mockService = new Mock<ICategoryService>();
        mockService.Setup(s => s.DeleteCategoryAsync(1)).ReturnsAsync(true);

        var controller = new CategoriesController(mockService.Object);
        var result = await controller.Delete(1);

        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task Delete_ReturnsNotFound_WhenCategoryMissing()
    {
        var mockService = new Mock<ICategoryService>();
        mockService.Setup(s => s.DeleteCategoryAsync(1)).ReturnsAsync(false);

        var controller = new CategoriesController(mockService.Object);
        var result = await controller.Delete(1);

        Assert.IsType<NotFoundResult>(result);
    }
}