using KioskAdmin.Models;
using System;
using System.Threading.Tasks;

namespace KioskAdmin.Services;

public interface ISignalRService
{
    event Action<Order>? OnOrderCreated;
    event Action<int, string>? OnOrderStatusChanged;
    event Action<int, bool>? OnMenuSoldOut;

    Task StartAsync();
    Task StopAsync();
    bool IsConnected { get; }
}