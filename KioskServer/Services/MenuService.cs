using KioskServer.Models.DTOs.Menu;
using KioskServer.Models.Entities;
using KioskServer.Repositories;

namespace KioskServer.Services;

public class MenuService : IMenuService
{
    private readonly IMenuRepository _menuRepository;
    private readonly ICategoryRepository _categoryRepository;

    public MenuService(IMenuRepository menuRepository, ICategoryRepository categoryRepository)
    {
        _menuRepository = menuRepository;
        _categoryRepository = categoryRepository;
    }

    public async Task<List<MenuDto>> GetMenusAsync(int? categoryId, bool includeUnavailable)
    {
        var menus = await _menuRepository.GetAllAsync(categoryId, includeUnavailable);
        var menuDtos = new List<MenuDto>();

        foreach (var menu in menus)
        {
            var category = await _categoryRepository.GetByIdAsync(menu.CategoryId);
            menuDtos.Add(MapToDto(menu, category?.Name ?? ""));
        }

        return menuDtos;
    }

    public async Task<MenuDto?> GetMenuByIdAsync(int menuId)
    {
        var menu = await _menuRepository.GetByIdAsync(menuId);
        if (menu == null) return null;

        var category = await _categoryRepository.GetByIdAsync(menu.CategoryId);
        return MapToDto(menu, category?.Name ?? "");
    }

    public async Task<MenuDto> CreateMenuAsync(CreateMenuRequest request)
    {
        var category = await _categoryRepository.GetByIdAsync(request.CategoryId);
        if (category == null)
            throw new ArgumentException("존재하지 않는 카테고리입니다.");

        var menu = new Menu
        {
            CategoryId = request.CategoryId,
            Name = request.Name,
            Description = request.Description,
            Price = request.Price,
            ImagePath = request.ImagePath,
            IsAvailable = true,
            IsSoldOut = false,
            DisplayOrder = request.DisplayOrder
        };

        var menuId = await _menuRepository.CreateAsync(menu);
        menu.MenuId = menuId;

        return MapToDto(menu, category.Name);
    }

    public async Task UpdateMenuAsync(int menuId, UpdateMenuRequest request)
    {
        var menu = await _menuRepository.GetByIdAsync(menuId);
        if (menu == null)
            throw new KeyNotFoundException("메뉴를 찾을 수 없습니다.");

        var category = await _categoryRepository.GetByIdAsync(request.CategoryId);
        if (category == null)
            throw new ArgumentException("존재하지 않는 카테고리입니다.");

        menu.CategoryId = request.CategoryId;
        menu.Name = request.Name;
        menu.Description = request.Description;
        menu.Price = request.Price;
        menu.ImagePath = request.ImagePath;
        menu.IsAvailable = request.IsAvailable;
        menu.DisplayOrder = request.DisplayOrder;

        await _menuRepository.UpdateAsync(menu);
    }

    public async Task ToggleSoldOutAsync(int menuId, bool isSoldOut)
    {
        var menu = await _menuRepository.GetByIdAsync(menuId);
        if (menu == null)
            throw new KeyNotFoundException("메뉴를 찾을 수 없습니다.");

        await _menuRepository.UpdateSoldOutAsync(menuId, isSoldOut);
    }

    public async Task DeleteMenuAsync(int menuId)
    {
        var menu = await _menuRepository.GetByIdAsync(menuId);
        if (menu == null)
            throw new KeyNotFoundException("메뉴를 찾을 수 없습니다.");

        await _menuRepository.DeleteAsync(menuId);
    }

    private MenuDto MapToDto(Menu menu, string categoryName)
    {
        return new MenuDto
        {
            MenuId = menu.MenuId,
            CategoryId = menu.CategoryId,
            CategoryName = categoryName,
            Name = menu.Name,
            Description = menu.Description,
            Price = menu.Price,
            ImagePath = menu.ImagePath,
            IsAvailable = menu.IsAvailable,
            IsSoldOut = menu.IsSoldOut,
            DisplayOrder = menu.DisplayOrder
        };
    }
}