using Microsoft.AspNetCore.SignalR.Client;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace KioskTableClient.Services;

public class SignalRService : ISignalRService
{
    private const string ServerUrl = "http://192.168.1.100:5000";
    private HubConnection? _hubConnection;

    public async Task StartAsync()
    {
        try
        {
            _hubConnection = new HubConnectionBuilder()
                .WithUrl($"{ServerUrl}/hubs/order")
                .WithAutomaticReconnect()
                .Build();

            await _hubConnection.StartAsync();
        }
        catch { }
    }

    public async Task StopAsync()
    {
        if (_hubConnection != null)
        {
            await _hubConnection.StopAsync();
            await _hubConnection.DisposeAsync();
        }
    }
}