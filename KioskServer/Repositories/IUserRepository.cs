using KioskServer.Models.Entities;

namespace KioskServer.Repositories;

public interface IUserRepository
{
    Task<User?> GetByUsernameAsync(string username);
    Task UpdateLastLoginAsync(int userId);
}