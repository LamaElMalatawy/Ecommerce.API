using Ecommerce.API.Entities;
using Ecommerce.API.Repositories;
using Ecommerce.API.Services;
using Moq;
using Xunit;

namespace Ecommerce.API;

public class OrderServiceTests
{
    [Fact]
    public async Task GetOrderByIdAsync_ReturnsDto_WhenOrderExists()
    {
        var category = new Category { Id = 1, Name = "Electronics", Description = "Devices" };
        var product = new Product { Id = 1, Name = "Laptop", Description = "Portable computer", Price = 999.99m, CategoryId = category.Id, Category = category };
        var orderItem = new OrderItem
        {
            Id = 1,
            ProductId = product.Id,
            Product = product,
            Quantity = 2,
            UnitPrice = 999.99m
        };

        var order = new Order
        {
            Id = 1,
            CreatedAt = DateTime.UtcNow,
            TotalAmount = 1999.98m,
            OrderItems = new List<OrderItem> { orderItem }
        };

        var mockRepository = new Mock<IOrderRepository>();
        mockRepository.Setup(r => r.GetByIdWithItemsAsync(order.Id)).ReturnsAsync(order);

        var service = new OrderService(mockRepository.Object);
        var result = await service.GetOrderByIdAsync(order.Id);

        Assert.NotNull(result);
        Assert.Equal(order.Id, result!.Id);
        Assert.Equal(order.TotalAmount, result.TotalAmount);
        Assert.Single(result.OrderItems);
        Assert.Equal(product.Name, result.OrderItems[0].Product.Name);
        Assert.Equal(category.Name, result.OrderItems[0].Product.CategoryName);
    }

    [Fact]
    public async Task GetAllOrdersAsync_ReturnsMappedOrders()
    {
        var firstOrder = new Order
        {
            Id = 1,
            CreatedAt = DateTime.UtcNow,
            TotalAmount = 10m,
            OrderItems = new List<OrderItem>()
        };

        var secondOrder = new Order
        {
            Id = 2,
            CreatedAt = DateTime.UtcNow,
            TotalAmount = 20m,
            OrderItems = new List<OrderItem>()
        };

        var mockRepository = new Mock<IOrderRepository>();
        mockRepository.Setup(r => r.GetAllWithItemsAsync()).ReturnsAsync(new List<Order> { firstOrder, secondOrder });

        var service = new OrderService(mockRepository.Object);
        var result = await service.GetAllOrdersAsync();

        Assert.Equal(2, result.Count);
        Assert.Contains(result, o => o.Id == firstOrder.Id && o.TotalAmount == firstOrder.TotalAmount);
        Assert.Contains(result, o => o.Id == secondOrder.Id && o.TotalAmount == secondOrder.TotalAmount);
    }

    [Fact]
    public async Task CreateOrderAsync_AddsOrderAndReturnsDto()
    {
        var order = new Order
        {
            Id = 1,
            TotalAmount = 50m,
            OrderItems = new List<OrderItem>
            {
                new OrderItem
                {
                    Id = 1,
                    ProductId = 1,
                    Product = new Product
                    {
                        Id = 1,
                        Name = "Test Product",
                        Description = "Test product",
                        Price = 25m,
                        CategoryId = 1,
                        Category = new Category { Id = 1, Name = "Test", Description = "Test" }
                    },
                    Quantity = 2,
                    UnitPrice = 25m
                }
            }
        };

        var mockRepository = new Mock<IOrderRepository>();
        mockRepository.Setup(r => r.AddAsync(It.IsAny<Order>())).ReturnsAsync((Order o) => o);
        mockRepository.Setup(r => r.SaveChangesAsync()).Returns(Task.CompletedTask);

        var service = new OrderService(mockRepository.Object);
        var result = await service.CreateOrderAsync(order);

        mockRepository.Verify(r => r.AddAsync(It.Is<Order>(o => o == order)), Times.Once);
        mockRepository.Verify(r => r.SaveChangesAsync(), Times.Once);
        Assert.NotNull(result);
        Assert.Equal(order.TotalAmount, result.TotalAmount);
        Assert.Single(result.OrderItems);
    }

    [Fact]
    public async Task UpdateOrderAsync_ReturnsNull_WhenOrderNotFound()
    {
        var mockRepository = new Mock<IOrderRepository>();
        mockRepository.Setup(r => r.GetByIdAsync(It.IsAny<int>())).ReturnsAsync((Order?)null);

        var service = new OrderService(mockRepository.Object);
        var result = await service.UpdateOrderAsync(99, new Order { TotalAmount = 100m });

        Assert.Null(result);
    }

    [Fact]
    public async Task UpdateOrderAsync_UpdatesTotalAmount_WhenOrderExists()
    {
        var order = new Order { Id = 1, TotalAmount = 25m, CreatedAt = DateTime.UtcNow };
        var mockRepository = new Mock<IOrderRepository>();
        mockRepository.Setup(r => r.GetByIdAsync(order.Id)).ReturnsAsync(order);
        mockRepository.Setup(r => r.SaveChangesAsync()).Returns(Task.CompletedTask);

        var service = new OrderService(mockRepository.Object);
        var result = await service.UpdateOrderAsync(order.Id, new Order { TotalAmount = 35m });

        Assert.NotNull(result);
        Assert.Equal(35m, result!.TotalAmount);
        mockRepository.Verify(r => r.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task DeleteOrderAsync_ReturnsFalse_WhenOrderMissing()
    {
        var mockRepository = new Mock<IOrderRepository>();
        mockRepository.Setup(r => r.GetByIdAsync(It.IsAny<int>())).ReturnsAsync((Order?)null);

        var service = new OrderService(mockRepository.Object);
        var result = await service.DeleteOrderAsync(99);

        Assert.False(result);
    }

    [Fact]
    public async Task DeleteOrderAsync_RemovesOrder_WhenOrderExists()
    {
        var order = new Order { Id = 1, TotalAmount = 100m, CreatedAt = DateTime.UtcNow };
        var mockRepository = new Mock<IOrderRepository>();
        mockRepository.Setup(r => r.GetByIdAsync(order.Id)).ReturnsAsync(order);
        mockRepository.Setup(r => r.SaveChangesAsync()).Returns(Task.CompletedTask);

        var service = new OrderService(mockRepository.Object);
        var result = await service.DeleteOrderAsync(order.Id);

        Assert.True(result);
        mockRepository.Verify(r => r.Remove(order), Times.Once);
        mockRepository.Verify(r => r.SaveChangesAsync(), Times.Once);
    }
}