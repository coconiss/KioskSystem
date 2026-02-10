using Dapper;
using KioskServer.Infrastructure.Database;
using KioskServer.Models.Entities;

namespace KioskServer.Repositories;

public class MenuRepository : IMenuRepository
{
    private readonly DbConnectionFactory _dbFactory;

    public MenuRepository(DbConnectionFactory dbFactory)
    {
        _dbFactory = dbFactory;
    }

    public async Task<List<Menu>> GetAllAsync(int? categoryId = null, bool includeUnavailable = false)
    {
        using var connection = _dbFactory.CreateConnection();

        var sql = "SELECT * FROM menu WHERE 1=1";
        var parameters = new DynamicParameters();

        if (categoryId.HasValue)
        {
            sql += " AND category_id = @CategoryId";
            parameters.Add("CategoryId", categoryId.Value);
        }

        if (!includeUnavailable)
        {
            sql += " AND is_available = 1 AND is_sold_out = 0";
        }

        sql += " ORDER BY display_order";

        var menus = await connection.QueryAsync<Menu>(sql, parameters);
        return menus.ToList();
    }

    public async Task<Menu?> GetByIdAsync(int menuId)
    {
        using var connection = _dbFactory.CreateConnection();
        var sql = "SELECT * FROM menu WHERE menu_id = @MenuId";
        return await connection.QueryFirstOrDefaultAsync<Menu>(sql, new { MenuId = menuId });
    }

    public async Task<List<Menu>> GetByIdsAsync(List<int> menuIds)
    {
        using var connection = _dbFactory.CreateConnection();
        var sql = "SELECT * FROM menu WHERE menu_id IN @MenuIds";
        var menus = await connection.QueryAsync<Menu>(sql, new { MenuIds = menuIds });
        return menus.ToList();
    }

    public async Task<int> CreateAsync(Menu menu)
    {
        using var connection = _dbFactory.CreateConnection();
        var sql = @"
            INSERT INTO menu (category_id, name, description, price, image_path, is_available, is_sold_out, display_order)
            VALUES (@CategoryId, @Name, @Description, @Price, @ImagePath, @IsAvailable, @IsSoldOut, @DisplayOrder);
            SELECT LAST_INSERT_ID();";

        return await connection.ExecuteScalarAsync<int>(sql, menu);
    }

    public async Task UpdateAsync(Menu menu)
    {
        using var connection = _dbFactory.CreateConnection();
        var sql = @"
            UPDATE menu
            SET category_id = @CategoryId, name = @Name, description = @Description, 
                price = @Price, image_path = @ImagePath, is_available = @IsAvailable, 
                is_sold_out = @IsSoldOut, display_order = @DisplayOrder
            WHERE menu_id = @MenuId";

        await connection.ExecuteAsync(sql, menu);
    }

    public async Task UpdateSoldOutAsync(int menuId, bool isSoldOut)
    {
        using var connection = _dbFactory.CreateConnection();
        var sql = "UPDATE menu SET is_sold_out = @IsSoldOut WHERE menu_id = @MenuId";
        await connection.ExecuteAsync(sql, new { MenuId = menuId, IsSoldOut = isSoldOut });
    }

    public async Task DeleteAsync(int menuId)
    {
        using var connection = _dbFactory.CreateConnection();
        var sql = "DELETE FROM menu WHERE menu_id = @MenuId";
        await connection.ExecuteAsync(sql, new { MenuId = menuId });
    }
}