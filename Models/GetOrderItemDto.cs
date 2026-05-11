using System;

namespace Ecommerce.API.Models;

public class GetOrderItemDto
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public GetProductDto Product { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}
