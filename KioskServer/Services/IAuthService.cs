using KioskServer.Models.DTOs.Auth;

namespace KioskServer.Services;

public interface IAuthService
{
    Task<LoginResponse> LoginAsync(LoginRequest request);
}