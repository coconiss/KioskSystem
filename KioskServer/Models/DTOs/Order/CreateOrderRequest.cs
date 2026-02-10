namespace KioskServer.Models.DTOs.Order;

public class CreateOrderRequest
{
    public int TableId { get; set; }
    public List<OrderItemRequest> Items { get; set; } = new();
}

public class OrderItemRequest
{
    public int MenuId { get; set; }
    public int Quantity { get; set; }
}