using KioskTableClient.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace KioskTableClient.Services;

public class MenuService : IMenuService
{
    private readonly IApiService _apiService;

    public MenuService(IApiService apiService)
    {
        _apiService = apiService;
    }

    public async Task<List<Category>> GetCategoriesAsync()
    {
        var response = await _apiService.GetAsync<ApiResponse<List<Category>>>("/categories");
        return response.Data ?? new List<Category>();
    }

    public async Task<List<Menu>> GetMenusAsync(int? categoryId = null)
    {
        var endpoint = "/menus";
        if (categoryId.HasValue && categoryId > 0)
            endpoint += $"?categoryId={categoryId}";

        var response = await _apiService.GetAsync<ApiResponse<List<Menu>>>(endpoint);
        return response.Data ?? new List<Menu>();
    }
}