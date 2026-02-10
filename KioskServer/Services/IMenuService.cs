using KioskServer.Models.DTOs.Menu;
using KioskServer.Models.Entities;

namespace KioskServer.Services;

public interface IMenuService
{
    Task<List<MenuDto>> GetMenusAsync(int? categoryId, bool includeUnavailable);
    Task<MenuDto?> GetMenuByIdAsync(int menuId);
    Task<MenuDto> CreateMenuAsync(CreateMenuRequest request);
    Task UpdateMenuAsync(int menuId, UpdateMenuRequest request);
    Task ToggleSoldOutAsync(int menuId, bool isSoldOut);
    Task DeleteMenuAsync(int menuId);
}