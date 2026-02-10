using KioskServer.Models.Entities;
using KioskServer.Repositories;

namespace KioskServer.Services;

public class TableService : ITableService
{
    private readonly ITableRepository _tableRepository;

    public TableService(ITableRepository tableRepository)
    {
        _tableRepository = tableRepository;
    }

    public async Task<List<Table>> GetAllTablesAsync()
    {
        return await _tableRepository.GetAllAsync();
    }

    public async Task<Table?> GetTableByIdAsync(int tableId)
    {
        return await _tableRepository.GetByIdAsync(tableId);
    }
}