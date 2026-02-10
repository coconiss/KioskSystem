using System;
using System.Collections.Generic;
using System.Windows;
using KioskTableClient.Services;

namespace KioskTableClient;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        ServiceLocator.Initialize();
    }
}

public static class ServiceLocator
{
    private static Dictionary<Type, object> _services = new();

    public static void Initialize()
    {
        var apiService = new ApiService();
        var menuService = new MenuService(apiService);
        var orderService = new OrderService(apiService);
        var signalRService = new SignalRService();

        _services[typeof(IApiService)] = apiService;
        _services[typeof(IMenuService)] = menuService;
        _services[typeof(IOrderService)] = orderService;
        _services[typeof(ISignalRService)] = signalRService;
    }

    public static T Get<T>()
    {
        return (T)_services[typeof(T)];
    }
}