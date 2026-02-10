using KioskTableClient.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace KioskTableClient.Services;

public interface IOrderService
{
    Task<Order> CreateOrderAsync(int tableId, List<CartItem> items);
}

public class Order
{
    public int OrderId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
}