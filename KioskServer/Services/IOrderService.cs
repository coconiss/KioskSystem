using KioskServer.Models.DTOs.Order;

namespace KioskServer.Services;

public interface IOrderService
{
    Task<OrderDto> CreateOrderAsync(CreateOrderRequest request);
    Task<OrderDto?> GetOrderByIdAsync(int orderId);
    Task<object> GetOrdersAsync(string? status, int? tableId, DateTime? fromDate, DateTime? toDate, int page, int pageSize);
    Task UpdateOrderStatusAsync(int orderId, string newStatus, int userId);
    Task CancelOrderAsync(int orderId);
}