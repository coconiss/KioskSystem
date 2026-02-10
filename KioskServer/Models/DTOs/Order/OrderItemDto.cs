namespace KioskServer.Models.DTOs.Order;

public class OrderItemDto
{
    public int OrderItemId { get; set; }
    public int MenuId { get; set; }
    public string MenuName { get; set; } = string.Empty;
    public decimal MenuPrice { get; set; }
    public int Quantity { get; set; }
    public decimal Subtotal { get; set; }
}