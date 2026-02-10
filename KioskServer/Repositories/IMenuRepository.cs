using KioskServer.Models.Entities;

namespace KioskServer.Repositories;

public interface IMenuRepository
{
    Task<List<Menu>> GetAllAsync(int? categoryId = null, bool includeUnavailable = false);
    Task<Menu?> GetByIdAsync(int menuId);
    Task<List<Menu>> GetByIdsAsync(List<int> menuIds);
    Task<int> CreateAsync(Menu menu);
    Task UpdateAsync(Menu menu);
    Task UpdateSoldOutAsync(int menuId, bool isSoldOut);
    Task DeleteAsync(int menuId);
}