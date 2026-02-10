using KioskServer.Models.Entities;

namespace KioskServer.Repositories;

public interface IOrderRepository
{
    Task<int> CreateAsync(Order order, List<OrderItem> items);
    Task<Order?> GetByIdAsync(int orderId);
    Task<List<OrderItem>> GetOrderItemsAsync(int orderId);
    Task<(List<Order> orders, int totalCount)> GetAllAsync(
        string? status, int? tableId, DateTime? fromDate, DateTime? toDate, int page, int pageSize);
    Task UpdateStatusAsync(int orderId, string newStatus, int? userId);
}