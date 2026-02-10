using KioskServer.Models.DTOs.Auth;
using KioskServer.Models.Responses;
using KioskServer.Services;
using Microsoft.AspNetCore.Mvc;

namespace KioskServer.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        try
        {
            var response = await _authService.LoginAsync(request);
            return Ok(ApiResponse<LoginResponse>.SuccessResult(response));
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(ApiResponse<object>.Failure("INVALID_CREDENTIALS", ex.Message));
        }
    }
}