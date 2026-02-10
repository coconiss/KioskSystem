using KioskAdmin.Models;
using Microsoft.AspNetCore.SignalR.Client;
using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows;

namespace KioskAdmin.Services;

public class SignalRService : ISignalRService
{
    private const string ServerUrl = "http://192.168.1.100:5000";
    private HubConnection? _hubConnection;
    private readonly IAuthService _authService;
    private bool _isConnected;

    public event Action<Order>? OnOrderCreated;
    public event Action<int, string>? OnOrderStatusChanged;
    public event Action<int, bool>? OnMenuSoldOut;

    public bool IsConnected => _isConnected;

    public SignalRService(IAuthService authService)
    {
        _authService = authService;
    }

    public async Task StartAsync()
    {
        try
        {
            _hubConnection = new HubConnectionBuilder()
                .WithUrl($"{ServerUrl}/hubs/order", options =>
                {
                    if (_authService.Token != null)
                    {
                        options.AccessTokenProvider = () => Task.FromResult(_authService.Token)!;
                    }
                })
                .WithAutomaticReconnect(new[]
                {
                    TimeSpan.Zero,
                    TimeSpan.FromSeconds(2),
                    TimeSpan.FromSeconds(5),
                    TimeSpan.FromSeconds(10)
                })
                .Build();

            _hubConnection.On<int, string, int>("OrderCreated", async (orderId, orderNumber, tableId) =>
            {
                var order = await FetchOrderDetailsAsync(orderId);
                if (order != null)
                {
                    Application.Current.Dispatcher.Invoke(() => OnOrderCreated?.Invoke(order));
                }
            });

            _hubConnection.On<int, string>("OrderStatusChanged", (orderId, newStatus) =>
            {
                Application.Current.Dispatcher.Invoke(() => OnOrderStatusChanged?.Invoke(orderId, newStatus));
            });

            _hubConnection.On<int, bool>("MenuSoldOut", (menuId, isSoldOut) =>
            {
                Application.Current.Dispatcher.Invoke(() => OnMenuSoldOut?.Invoke(menuId, isSoldOut));
            });

            _hubConnection.Closed += async (error) =>
            {
                _isConnected = false;
                await Task.Delay(5000);
                await StartAsync();
            };

            _hubConnection.Reconnected += (connectionId) =>
            {
                _isConnected = true;
                return Task.CompletedTask;
            };

            await _hubConnection.StartAsync();
            _isConnected = true;
        }
        catch (Exception)
        {
            _isConnected = false;
            await Task.Delay(5000);
            await StartAsync();
        }
    }

    public async Task StopAsync()
    {
        if (_hubConnection != null)
        {
            await _hubConnection.StopAsync();
            await _hubConnection.DisposeAsync();
            _isConnected = false;
        }
    }

    private async Task<Order?> FetchOrderDetailsAsync(int orderId)
    {
        try
        {
            using var httpClient = new HttpClient();
            var response = await httpClient.GetAsync($"{ServerUrl}/api/orders/{orderId}");

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var apiResponse = System.Text.Json.JsonSerializer.Deserialize<ApiResponse<Order>>(content,
                    new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                return apiResponse?.Data;
            }
        }
        catch { }

        return null;
    }
}