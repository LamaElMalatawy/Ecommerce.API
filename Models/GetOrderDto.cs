namespace Ecommerce.API.Models;

public class GetOrderDto
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public decimal TotalAmount { get; set; }
    public List<GetOrderItemDto> OrderItems { get; set; } = new List<GetOrderItemDto>();
}

