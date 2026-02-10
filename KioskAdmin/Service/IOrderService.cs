using KioskAdmin.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace KioskAdmin.Services;

public interface IOrderService
{
    Task<List<Order>> GetOrdersAsync(string? status = null);
    Task UpdateOrderStatusAsync(int orderId, string newStatus);
    Task CancelOrderAsync(int orderId);
}