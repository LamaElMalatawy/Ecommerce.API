using Ecommerce.API.Entities;
using Ecommerce.API.Models;
using Ecommerce.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    [HttpGet]
    public async Task<ActionResult<List<GetOrderDto>>> GetAll()
    {
        return await _orderService.GetAllOrdersAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<GetOrderDto>> GetById(int id)
    {
        var order = await _orderService.GetOrderByIdAsync(id);
        return order == null ? NotFound() : Ok(order);
    }

    [HttpPost]
    public async Task<ActionResult<GetOrderDto>> Create(CreateUpdateOrderDto dto)
    {
        var order = new Order
        {
            TotalAmount = dto.TotalAmount
        };

        var created = await _orderService.CreateOrderAsync(order);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<GetOrderDto>> Update(int id, CreateUpdateOrderDto dto)
    {
        var order = new Order
        {
            TotalAmount = dto.TotalAmount
        };

        var updated = await _orderService.UpdateOrderAsync(id, order);
        return updated == null ? NotFound() : Ok(updated);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        return await _orderService.DeleteOrderAsync(id) ? NoContent() : NotFound();
    }
}
