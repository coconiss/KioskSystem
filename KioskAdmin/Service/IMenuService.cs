using KioskAdmin.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace KioskAdmin.Services;

public interface IMenuService
{
    Task<List<Category>> GetCategoriesAsync();
    Task<List<Menu>> GetMenusAsync(int? categoryId = null, bool includeUnavailable = false);
    Task<Menu> CreateMenuAsync(Menu menu);
    Task UpdateMenuAsync(Menu menu);
    Task DeleteMenuAsync(int menuId);
    Task ToggleSoldOutAsync(int menuId, bool isSoldOut);
}