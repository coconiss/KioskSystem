using KioskTableClient.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace KioskTableClient.Services;

public class OrderService : IOrderService
{
    private readonly IApiService _apiService;

    public OrderService(IApiService apiService)
    {
        _apiService = apiService;
    }

    public async Task<Order> CreateOrderAsync(int tableId, List<CartItem> items)
    {
        var request = new
        {
            tableId,
            items = items.Select(i => new { menuId = i.MenuId, quantity = i.Quantity }).ToList()
        };

        var response = await _apiService.PostAsync<ApiResponse<Order>>("/orders", request);
        return response.Data!;
    }
}