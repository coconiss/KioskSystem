using KioskAdmin.Models;
using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace KioskAdmin.Services;

public class AuthService : IAuthService
{
    private const string BaseUrl = "http://192.168.1.100:5000/api";
    private readonly HttpClient _httpClient;

    public User? CurrentUser { get; private set; }
    public string? Token { get; private set; }

    public AuthService()
    {
        _httpClient = new HttpClient { BaseAddress = new Uri(BaseUrl) };
    }

    public async Task<(bool Success, string ErrorMessage)> LoginAsync(string username, string password)
    {
        try
        {
            var request = new { username, password };
            var json = JsonSerializer.Serialize(request);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("/auth/login", content);
            var responseContent = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                var errorResponse = JsonSerializer.Deserialize<ApiResponse<object>>(responseContent,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                return (false, errorResponse?.Error?.Message ?? "로그인 실패");
            }

            var loginResponse = JsonSerializer.Deserialize<ApiResponse<LoginResponse>>(responseContent,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            if (loginResponse?.Data != null)
            {
                Token = loginResponse.Data.Token;
                CurrentUser = new User
                {
                    UserId = loginResponse.Data.UserId,
                    Username = loginResponse.Data.Username,
                    FullName = loginResponse.Data.FullName
                };
                return (true, string.Empty);
            }

            return (false, "로그인 응답이 올바르지 않습니다.");
        }
        catch (HttpRequestException)
        {
            return (false, "서버에 연결할 수 없습니다. 네트워크를 확인해주세요.");
        }
        catch (Exception ex)
        {
            return (false, $"오류: {ex.Message}");
        }
    }

    public void Logout()
    {
        CurrentUser = null;
        Token = null;
    }
}

public class LoginResponse
{
    public string Token { get; set; } = string.Empty;
    public int UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
}

public class ApiResponse<T>
{
    public bool Success { get; set; }
    public T? Data { get; set; }
    public ErrorDetail? Error { get; set; }
}

public class ErrorDetail
{
    public string Code { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}