using System;
using System.Collections.Generic;
using System.Windows;
using KioskAdmin.Services;
using KioskAdmin.ViewModels;

namespace KioskAdmin;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // 간단한 DI 컨테이너 (실제로는 Microsoft.Extensions.DependencyInjection 사용 권장)
        ServiceLocator.Initialize();
    }
}

// 간단한 서비스 로케이터
public static class ServiceLocator
{
    private static Dictionary<Type, object> _services = new();

    public static void Initialize()
    {
        var authService = new AuthService();
        var apiService = new ApiService(authService);
        var signalRService = new SignalRService(authService);
        var menuService = new MenuService(apiService);
        var orderService = new OrderService(apiService);

        _services[typeof(IAuthService)] = authService;
        _services[typeof(IApiService)] = apiService;
        _services[typeof(ISignalRService)] = signalRService;
        _services[typeof(IMenuService)] = menuService;
        _services[typeof(IOrderService)] = orderService;
    }

    public static T Get<T>()
    {
        return (T)_services[typeof(T)];
    }
}