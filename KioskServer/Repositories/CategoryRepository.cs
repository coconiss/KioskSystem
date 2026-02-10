using Dapper;
using KioskServer.Infrastructure.Database;
using KioskServer.Models.Entities;

namespace KioskServer.Repositories;

public class CategoryRepository : ICategoryRepository
{
    private readonly DbConnectionFactory _dbFactory;

    public CategoryRepository(DbConnectionFactory dbFactory)
    {
        _dbFactory = dbFactory;
    }

    public async Task<List<Category>> GetAllAsync()
    {
        using var connection = _dbFactory.CreateConnection();
        var sql = "SELECT * FROM category WHERE is_active = 1 ORDER BY display_order";
        var categories = await connection.QueryAsync<Category>(sql);
        return categories.ToList();
    }

    public async Task<Category?> GetByIdAsync(int categoryId)
    {
        using var connection = _dbFactory.CreateConnection();
        var sql = "SELECT * FROM category WHERE category_id = @CategoryId";
        return await connection.QueryFirstOrDefaultAsync<Category>(sql, new { CategoryId = categoryId });
    }

    public async Task<int> CreateAsync(Category category)
    {
        using var connection = _dbFactory.CreateConnection();
        var sql = @"
            INSERT INTO category (name, display_order, is_active)
            VALUES (@Name, @DisplayOrder, @IsActive);
            SELECT LAST_INSERT_ID();";

        return await connection.ExecuteScalarAsync<int>(sql, category);
    }

    public async Task UpdateAsync(Category category)
    {
        using var connection = _dbFactory.CreateConnection();
        var sql = @"
            UPDATE category
            SET name = @Name, display_order = @DisplayOrder, is_active = @IsActive
            WHERE category_id = @CategoryId";

        await connection.ExecuteAsync(sql, category);
    }

    public async Task DeleteAsync(int categoryId)
    {
        using var connection = _dbFactory.CreateConnection();
        var sql = "DELETE FROM category WHERE category_id = @CategoryId";
        await connection.ExecuteAsync(sql, new { CategoryId = categoryId });
    }
}