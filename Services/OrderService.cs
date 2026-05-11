using System.Linq;
using Ecommerce.API.Entities;
using Ecommerce.API.Models;
using Ecommerce.API.Repositories;

namespace Ecommerce.API.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _repository;

    public OrderService(IOrderRepository repository)
    {
        _repository = repository;
    }

    public async Task<GetOrderDto> CreateOrderAsync(Order order)
    {
        order.CreatedAt = DateTime.UtcNow;

        var created = await _repository.AddAsync(order);
        await _repository.SaveChangesAsync();
        return MapToDto(created);
    }

    public async Task<bool> DeleteOrderAsync(int id)
    {
        var order = await _repository.GetByIdAsync(id);
        if (order == null)
        {
            return false;
        }

        _repository.Remove(order);
        await _repository.SaveChangesAsync();

        return true;
    }

    public async Task<List<GetOrderDto>> GetAllOrdersAsync()
    {
        var orders = await _repository.GetAllWithItemsAsync();
        return orders.Select(MapToDto).ToList();
    }

    public async Task<GetOrderDto?> GetOrderByIdAsync(int id)
    {
        var order = await _repository.GetByIdWithItemsAsync(id);
        return order == null ? null : MapToDto(order);
    }

    public async Task<GetOrderDto?> UpdateOrderAsync(int id, Order order)
    {
        var existing = await _repository.GetByIdAsync(id);
        if (existing == null)
        {
            return null;
        }

        existing.TotalAmount = order.TotalAmount;
        await _repository.SaveChangesAsync();

        return MapToDto(existing);
    }

    private static GetOrderDto MapToDto(Order order)
    {
        return new GetOrderDto
        {
            Id = order.Id,
            CreatedAt = order.CreatedAt,
            TotalAmount = order.TotalAmount,
            OrderItems = order.OrderItems?.Select(MapOrderItemToDto).ToList() ?? new List<GetOrderItemDto>()
        };
    }

    private static GetOrderItemDto MapOrderItemToDto(OrderItem orderItem)
    {
        return new GetOrderItemDto
        {
            Id = orderItem.Id,
            ProductId = orderItem.ProductId,
            Product = new GetProductDto
            {
                Id = orderItem.Product.Id,
                Name = orderItem.Product.Name,
                Description = orderItem.Product.Description,
                Price = orderItem.Product.Price,
                CategoryId = orderItem.Product.CategoryId,
                CategoryName = orderItem.Product.Category?.Name
            },
            Quantity = orderItem.Quantity,
            UnitPrice = orderItem.UnitPrice
        };
    }
}
