using KioskAdmin.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace KioskAdmin.Services;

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

    public async Task<List<Menu>> GetMenusAsync(int? categoryId = null, bool includeUnavailable = false)
    {
        var endpoint = $"/menus?includeUnavailable={includeUnavailable}";
        if (categoryId.HasValue && categoryId > 0)
            endpoint += $"&categoryId={categoryId}";

        var response = await _apiService.GetAsync<ApiResponse<List<Menu>>>(endpoint);
        return response.Data ?? new List<Menu>();
    }

    public async Task<Menu> CreateMenuAsync(Menu menu)
    {
        var request = new
        {
            categoryId = menu.CategoryId,
            name = menu.Name,
            description = menu.Description,
            price = menu.Price,
            imagePath = menu.ImagePath,
            displayOrder = menu.DisplayOrder
        };

        var response = await _apiService.PostAsync<ApiResponse<Menu>>("/menus", request);
        return response.Data!;
    }

    public async Task UpdateMenuAsync(Menu menu)
    {
        var request = new
        {
            categoryId = menu.CategoryId,
            name = menu.Name,
            description = menu.Description,
            price = menu.Price,
            imagePath = menu.ImagePath,
            isAvailable = menu.IsAvailable,
            displayOrder = menu.DisplayOrder
        };

        await _apiService.PutAsync<ApiResponse<object>>($"/menus/{menu.MenuId}", request);
    }

    public async Task DeleteMenuAsync(int menuId)
    {
        await _apiService.DeleteAsync<ApiResponse<object>>($"/menus/{menuId}");
    }

    public async Task ToggleSoldOutAsync(int menuId, bool isSoldOut)
    {
        await _apiService.PatchAsync<ApiResponse<object>>($"/menus/{menuId}/sold-out",
            new { isSoldOut });
    }
}