using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace KioskAdmin.Services;

public class ApiService : IApiService
{
    private const string BaseUrl = "http://192.168.1.100:5000/api";
    private readonly HttpClient _httpClient;
    private readonly IAuthService _authService;

    public ApiService(IAuthService authService)
    {
        _authService = authService;
        _httpClient = new HttpClient
        {
            BaseAddress = new Uri(BaseUrl),
            Timeout = TimeSpan.FromSeconds(10)
        };
    }

    public async Task<T> GetAsync<T>(string endpoint)
    {
        SetAuthorizationHeader();
        var response = await _httpClient.GetAsync(endpoint);
        return await HandleResponseAsync<T>(response);
    }

    public async Task<T> PostAsync<T>(string endpoint, object data)
    {
        SetAuthorizationHeader();
        var json = JsonSerializer.Serialize(data);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await _httpClient.PostAsync(endpoint, content);
        return await HandleResponseAsync<T>(response);
    }

    public async Task<T> PutAsync<T>(string endpoint, object data)
    {
        SetAuthorizationHeader();
        var json = JsonSerializer.Serialize(data);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await _httpClient.PutAsync(endpoint, content);
        return await HandleResponseAsync<T>(response);
    }

    public async Task<T> PatchAsync<T>(string endpoint, object data)
    {
        SetAuthorizationHeader();
        var json = JsonSerializer.Serialize(data);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var request = new HttpRequestMessage(new HttpMethod("PATCH"), endpoint) { Content = content };
        var response = await _httpClient.SendAsync(request);
        return await HandleResponseAsync<T>(response);
    }

    public async Task<T> DeleteAsync<T>(string endpoint)
    {
        SetAuthorizationHeader();
        var response = await _httpClient.DeleteAsync(endpoint);
        return await HandleResponseAsync<T>(response);
    }

    private void SetAuthorizationHeader()
    {
        if (!string.IsNullOrEmpty(_authService.Token))
        {
            _httpClient.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _authService.Token);
        }
    }

    private async Task<T> HandleResponseAsync<T>(HttpResponseMessage response)
    {
        var content = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            throw new HttpRequestException($"API 오류: {response.StatusCode}");
        }

        return JsonSerializer.Deserialize<T>(content,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;
    }
}