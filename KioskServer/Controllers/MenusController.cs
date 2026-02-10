using KioskServer.Models.DTOs.Menu;
using KioskServer.Models.Responses;
using KioskServer.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KioskServer.Controllers;

[ApiController]
[Route("api/menus")]
public class MenusController : ControllerBase
{
    private readonly IMenuService _menuService;

    public MenusController(IMenuService menuService)
    {
        _menuService = menuService;
    }

    [HttpGet]
    public async Task<IActionResult> GetMenus(
        [FromQuery] int? categoryId = null,
        [FromQuery] bool includeUnavailable = false)
    {
        var menus = await _menuService.GetMenusAsync(categoryId, includeUnavailable);
        return Ok(ApiResponse<object>.SuccessResult(menus));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetMenuById(int id)
    {
        var menu = await _menuService.GetMenuByIdAsync(id);
        if (menu == null)
            return NotFound(ApiResponse<object>.Failure("MENU_NOT_FOUND", "메뉴를 찾을 수 없습니다."));

        return Ok(ApiResponse<MenuDto>.SuccessResult(menu));
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> CreateMenu([FromBody] CreateMenuRequest request)
    {
        var menu = await _menuService.CreateMenuAsync(request);
        return CreatedAtAction(nameof(GetMenuById), new { id = menu.MenuId },
            ApiResponse<MenuDto>.SuccessResult(menu));
    }

    [HttpPut("{id}")]
    [Authorize]
    public async Task<IActionResult> UpdateMenu(int id, [FromBody] UpdateMenuRequest request)
    {
        await _menuService.UpdateMenuAsync(id, request);
        return Ok(ApiResponse<object>.SuccessResult(null, "메뉴가 수정되었습니다."));
    }

    [HttpPatch("{id}/sold-out")]
    [Authorize]
    public async Task<IActionResult> ToggleSoldOut(int id, [FromBody] ToggleSoldOutRequest request)
    {
        await _menuService.ToggleSoldOutAsync(id, request.IsSoldOut);
        return Ok(ApiResponse<object>.SuccessResult(null, "품절 상태가 변경되었습니다."));
    }

    [HttpDelete("{id}")]
    [Authorize]
    public async Task<IActionResult> DeleteMenu(int id)
    {
        await _menuService.DeleteMenuAsync(id);
        return Ok(ApiResponse<object>.SuccessResult(null, "메뉴가 삭제되었습니다."));
    }
}