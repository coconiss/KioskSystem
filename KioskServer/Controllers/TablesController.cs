using KioskServer.Models.Responses;
using KioskServer.Services;
using Microsoft.AspNetCore.Mvc;

namespace KioskServer.Controllers;

[ApiController]
[Route("api/tables")]
public class TablesController : ControllerBase
{
    private readonly ITableService _tableService;

    public TablesController(ITableService tableService)
    {
        _tableService = tableService;
    }

    [HttpGet]
    public async Task<IActionResult> GetTables()
    {
        var tables = await _tableService.GetAllTablesAsync();
        return Ok(ApiResponse<object>.SuccessResult(tables));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetTableById(int id)
    {
        var table = await _tableService.GetTableByIdAsync(id);
        if (table == null)
            return NotFound(ApiResponse<object>.Failure("TABLE_NOT_FOUND", "테이블을 찾을 수 없습니다."));

        return Ok(ApiResponse<object>.SuccessResult(table));
    }
}