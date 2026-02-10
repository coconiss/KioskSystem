using Microsoft.AspNetCore.SignalR;

namespace KioskServer.Hubs;

public class OrderHub : Hub
{
    public async Task NotifyOrderCreated(int orderId, string orderNumber, int tableId)
    {
        await Clients.All.SendAsync("OrderCreated", orderId, orderNumber, tableId);
    }

    public async Task NotifyOrderStatusChanged(int orderId, string newStatus)
    {
        await Clients.All.SendAsync("OrderStatusChanged", orderId, newStatus);
    }

    public async Task NotifyMenuSoldOut(int menuId, bool isSoldOut)
    {
        await Clients.All.SendAsync("MenuSoldOut", menuId, isSoldOut);
    }

    public override async Task OnConnectedAsync()
    {
        Console.WriteLine($"Client connected: {Context.ConnectionId}");
        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        Console.WriteLine($"Client disconnected: {Context.ConnectionId}");
        await base.OnDisconnectedAsync(exception);
    }
}