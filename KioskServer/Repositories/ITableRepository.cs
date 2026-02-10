using KioskServer.Models.Entities;

namespace KioskServer.Repositories;

public interface ITableRepository
{
    Task<List<Table>> GetAllAsync();
    Task<Table?> GetByIdAsync(int tableId);
}