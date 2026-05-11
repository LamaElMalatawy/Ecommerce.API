using Ecommerce.API.Entities;
using Ecommerce.API.Repositories;
using Ecommerce.API.Services;
using Moq;
using Xunit;

namespace Ecommerce.API;

public class CategoryServiceTests
{
    [Fact]
    public async Task CreateCategoryAsync_ReturnsDtoAndSavesCategory()
    {
        var category = new Category { Id = 1, Name = "New Category", Description = "Desc" };
        var mockRepo = new Mock<ICategoryRepository>();
        mockRepo.Setup(r => r.AddAsync(It.IsAny<Category>())).ReturnsAsync((Category c) => c);
        mockRepo.Setup(r => r.SaveChangesAsync()).Returns(Task.CompletedTask);

        var service = new CategoryService(mockRepo.Object);
        var result = await service.CreateCategoryAsync(category);

        Assert.NotNull(result);
        Assert.Equal(category.Name, result.Name);
        Assert.Equal(category.Description, result.Description);
        mockRepo.Verify(r => r.AddAsync(category), Times.Once);
        mockRepo.Verify(r => r.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task GetCategoryByIdAsync_ReturnsDto_WhenFound()
    {
        var category = new Category { Id = 1, Name = "Clothing", Description = "Apparel", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow };
        var mockRepo = new Mock<ICategoryRepository>();
        mockRepo.Setup(r => r.GetByIdAsync(category.Id)).ReturnsAsync(category);

        var service = new CategoryService(mockRepo.Object);
        var result = await service.GetCategoryByIdAsync(category.Id);

        Assert.NotNull(result);
        Assert.Equal(category.Name, result!.Name);
        Assert.Equal(category.Description, result.Description);
    }

    [Fact]
    public async Task GetAllCategoriesAsync_ReturnsAllCategories()
    {
        var categories = new List<Category>
        {
            new Category { Id = 1, Name = "A", Description = "Desc A", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Category { Id = 2, Name = "B", Description = "Desc B", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow }
        };

        var mockRepo = new Mock<ICategoryRepository>();
        mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(categories);

        var service = new CategoryService(mockRepo.Object);
        var result = await service.GetAllCategoriesAsync();

        Assert.Equal(2, result.Count);
        Assert.Contains(result, dto => dto.Name == "A");
        Assert.Contains(result, dto => dto.Name == "B");
    }

    [Fact]
    public async Task UpdateCategoryAsync_ReturnsNull_WhenCategoryMissing()
    {
        var mockRepo = new Mock<ICategoryRepository>();
        mockRepo.Setup(r => r.GetByIdAsync(It.IsAny<int>())).ReturnsAsync((Category?)null);

        var service = new CategoryService(mockRepo.Object);
        var result = await service.UpdateCategoryAsync(1, new Category { Name = "Updated", Description = "Updated desc" });

        Assert.Null(result);
    }

    [Fact]
    public async Task UpdateCategoryAsync_UpdatesFields_WhenCategoryExists()
    {
        var category = new Category { Id = 1, Name = "Original", Description = "Original desc", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow };
        var request = new Category { Name = "Updated", Description = "Updated desc" };

        var mockRepo = new Mock<ICategoryRepository>();
        mockRepo.Setup(r => r.GetByIdAsync(category.Id)).ReturnsAsync(category);
        mockRepo.Setup(r => r.SaveChangesAsync()).Returns(Task.CompletedTask);

        var service = new CategoryService(mockRepo.Object);
        var result = await service.UpdateCategoryAsync(category.Id, request);

        Assert.NotNull(result);
        Assert.Equal(request.Name, result!.Name);
        Assert.Equal(request.Description, result.Description);
        mockRepo.Verify(r => r.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task DeleteCategoryAsync_ReturnsFalse_WhenCategoryMissing()
    {
        var mockRepo = new Mock<ICategoryRepository>();
        mockRepo.Setup(r => r.GetByIdAsync(It.IsAny<int>())).ReturnsAsync((Category?)null);

        var service = new CategoryService(mockRepo.Object);
        var result = await service.DeleteCategoryAsync(1);

        Assert.False(result);
    }

    [Fact]
    public async Task DeleteCategoryAsync_RemovesCategory_WhenFound()
    {
        var category = new Category { Id = 1, Name = "Test", Description = "Desc", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow };
        var mockRepo = new Mock<ICategoryRepository>();
        mockRepo.Setup(r => r.GetByIdAsync(category.Id)).ReturnsAsync(category);
        mockRepo.Setup(r => r.SaveChangesAsync()).Returns(Task.CompletedTask);

        var service = new CategoryService(mockRepo.Object);
        var result = await service.DeleteCategoryAsync(category.Id);

        Assert.True(result);
        mockRepo.Verify(r => r.Remove(category), Times.Once);
        mockRepo.Verify(r => r.SaveChangesAsync(), Times.Once);
    }
}