using KioskServer.Models.Entities;

namespace KioskServer.Services;

public interface ITableService
{
    Task<List<Table>> GetAllTablesAsync();
    Task<Table?> GetTableByIdAsync(int tableId);
}