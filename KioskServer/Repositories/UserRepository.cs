using Dapper;
using KioskServer.Infrastructure.Database;
using KioskServer.Models.Entities;

namespace KioskServer.Repositories;

public class UserRepository : IUserRepository
{
    private readonly DbConnectionFactory _dbFactory;

    public UserRepository(DbConnectionFactory dbFactory)
    {
        _dbFactory = dbFactory;
    }

    public async Task<User?> GetByUsernameAsync(string username)
    {
        using var connection = _dbFactory.CreateConnection();
        var sql = "SELECT * FROM user WHERE username = @Username AND is_active = 1";
        return await connection.QueryFirstOrDefaultAsync<User>(sql, new { Username = username });
    }

    public async Task UpdateLastLoginAsync(int userId)
    {
        using var connection = _dbFactory.CreateConnection();
        var sql = "UPDATE user SET last_login_at = NOW() WHERE user_id = @UserId";
        await connection.ExecuteAsync(sql, new { UserId = userId });
    }
}