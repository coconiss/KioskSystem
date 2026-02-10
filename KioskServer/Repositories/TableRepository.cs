using Dapper;
using KioskServer.Infrastructure.Database;
using KioskServer.Models.Entities;

namespace KioskServer.Repositories;

public class TableRepository : ITableRepository
{
    private readonly DbConnectionFactory _dbFactory;

    public TableRepository(DbConnectionFactory dbFactory)
    {
        _dbFactory = dbFactory;
    }

    public async Task<List<Table>> GetAllAsync()
    {
        using var connection = _dbFactory.CreateConnection();
        var sql = "SELECT * FROM `table` WHERE is_active = 1 ORDER BY table_number";
        var tables = await connection.QueryAsync<Table>(sql);
        return tables.ToList();
    }

    public async Task<Table?> GetByIdAsync(int tableId)
    {
        using var connection = _dbFactory.CreateConnection();
        var sql = "SELECT * FROM `table` WHERE table_id = @TableId";
        return await connection.QueryFirstOrDefaultAsync<Table>(sql, new { TableId = tableId });
    }
}