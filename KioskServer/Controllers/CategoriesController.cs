using KioskServer.Models.Responses;
using KioskServer.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace KioskServer.Controllers;

[ApiController]
[Route("api/categories")]
public class CategoriesController : ControllerBase
{
    private readonly ICategoryRepository _categoryRepository;

    public CategoriesController(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    [HttpGet]
    public async Task<IActionResult> GetCategories()
    {
        var categories = await _categoryRepository.GetAllAsync();
        return Ok(ApiResponse<object>.SuccessResult(categories));
    }
}