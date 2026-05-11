using Ecommerce.API.Controllers;
using Ecommerce.API.Entities;
using Ecommerce.API.Models;
using Ecommerce.API.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace Ecommerce.API;

public class OrdersControllerTests
{
    [Fact]
    public async Task GetAll_ReturnsOkWithOrders()
    {
        var orders = new List<GetOrderDto>
        {
            new GetOrderDto { Id = 1, CreatedAt = DateTime.UtcNow, TotalAmount = 99.99m, OrderItems = new List<GetOrderItemDto>() },
            new GetOrderDto { Id = 2, CreatedAt = DateTime.UtcNow, TotalAmount = 149.99m, OrderItems = new List<GetOrderItemDto>() }
        };

        var mockService = new Mock<IOrderService>();
        mockService.Setup(s => s.GetAllOrdersAsync()).ReturnsAsync(orders);

        var controller = new OrdersController(mockService.Object);
        var result = await controller.GetAll();

        var returnedOrders = Assert.IsType<List<GetOrderDto>>(result.Value);
        Assert.Equal(2, returnedOrders.Count);
    }

    [Fact]
    public async Task GetById_ReturnsOk_WhenOrderExists()
    {
        var order = new GetOrderDto { Id = 1, CreatedAt = DateTime.UtcNow, TotalAmount = 199.99m, OrderItems = new List<GetOrderItemDto>() };
        var mockService = new Mock<IOrderService>();
        mockService.Setup(s => s.GetOrderByIdAsync(1)).ReturnsAsync(order);

        var controller = new OrdersController(mockService.Object);
        var result = await controller.GetById(1);

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returnedOrder = Assert.IsType<GetOrderDto>(okResult.Value);
        Assert.Equal(order.Id, returnedOrder.Id);
    }

    [Fact]
    public async Task GetById_ReturnsNotFound_WhenOrderMissing()
    {
        var mockService = new Mock<IOrderService>();
        mockService.Setup(s => s.GetOrderByIdAsync(1)).ReturnsAsync((GetOrderDto?)null);

        var controller = new OrdersController(mockService.Object);
        var result = await controller.GetById(1);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task Create_ReturnsCreatedAtAction_WithDto()
    {
        var dto = new CreateUpdateOrderDto { TotalAmount = 249.99m };
        var createdDto = new GetOrderDto { Id = 1, CreatedAt = DateTime.UtcNow, TotalAmount = dto.TotalAmount, OrderItems = new List<GetOrderItemDto>() };

        var mockService = new Mock<IOrderService>();
        mockService.Setup(s => s.CreateOrderAsync(It.IsAny<Order>())).ReturnsAsync(createdDto);

        var controller = new OrdersController(mockService.Object);
        var result = await controller.Create(dto);

        var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(nameof(controller.GetById), createdResult.ActionName);
        var returnedDto = Assert.IsType<GetOrderDto>(createdResult.Value);
        Assert.Equal(createdDto.Id, returnedDto.Id);
    }

    [Fact]
    public async Task Update_ReturnsOk_WithUpdatedDto()
    {
        var dto = new CreateUpdateOrderDto { TotalAmount = 299.99m };
        var updatedDto = new GetOrderDto { Id = 1, CreatedAt = DateTime.UtcNow, TotalAmount = dto.TotalAmount, OrderItems = new List<GetOrderItemDto>() };

        var mockService = new Mock<IOrderService>();
        mockService.Setup(s => s.UpdateOrderAsync(1, It.IsAny<Order>())).ReturnsAsync(updatedDto);

        var controller = new OrdersController(mockService.Object);
        var result = await controller.Update(1, dto);

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returnedDto = Assert.IsType<GetOrderDto>(okResult.Value);
        Assert.Equal(updatedDto.TotalAmount, returnedDto.TotalAmount);
    }

    [Fact]
    public async Task Update_ReturnsNotFound_WhenOrderMissing()
    {
        var dto = new CreateUpdateOrderDto { TotalAmount = 199.99m };
        var mockService = new Mock<IOrderService>();
        mockService.Setup(s => s.UpdateOrderAsync(1, It.IsAny<Order>())).ReturnsAsync((GetOrderDto?)null);

        var controller = new OrdersController(mockService.Object);
        var result = await controller.Update(1, dto);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task Delete_ReturnsNoContent_WhenSuccessful()
    {
        var mockService = new Mock<IOrderService>();
        mockService.Setup(s => s.DeleteOrderAsync(1)).ReturnsAsync(true);

        var controller = new OrdersController(mockService.Object);
        var result = await controller.Delete(1);

        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task Delete_ReturnsNotFound_WhenOrderMissing()
    {
        var mockService = new Mock<IOrderService>();
        mockService.Setup(s => s.DeleteOrderAsync(1)).ReturnsAsync(false);

        var controller = new OrdersController(mockService.Object);
        var result = await controller.Delete(1);

        Assert.IsType<NotFoundResult>(result);
    }
}