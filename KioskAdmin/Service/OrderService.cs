using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using KioskAdmin.Models;

namespace KioskAdmin.Services;

public class OrderService : IOrderService
{
    private readonly IApiService _apiService;

    public OrderService(IApiService apiService)
    {
        _apiService = apiService;
    }

    public async Task<List<Order>> GetOrdersAsync(string? status = null)
    {
        var endpoint = "/orders";
        if (!string.IsNullOrEmpty(status) && status != "ALL")
            endpoint += $"?status={status}";

        var response = await _apiService.GetAsync<ApiResponse<OrderListResponse>>(endpoint);
        return response.Data?.Items ?? new List<Order>();
    }

    public async Task UpdateOrderStatusAsync(int orderId, string newStatus)
    {
        await _apiService.PatchAsync<ApiResponse<object>>($"/orders/{orderId}/status",
            new { status = newStatus });
    }

    public async Task CancelOrderAsync(int orderId)
    {
        await _apiService.DeleteAsync<ApiResponse<object>>($"/orders/{orderId}");
    }
}

public class OrderListResponse
{
    public List<Order> Items { get; set; } = new();
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages { get; set; }
}