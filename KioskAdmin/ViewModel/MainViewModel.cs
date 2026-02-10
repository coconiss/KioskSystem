using System.Linq;
using System.Windows;
using System.Windows.Input;
using KioskAdmin.Infrastructure;
using KioskAdmin.Services;

namespace KioskAdmin.ViewModels;

public class MainViewModel : ViewModelBase
{
    private readonly IAuthService _authService;
    private readonly ISignalRService _signalRService;

    private ViewModelBase? _currentViewModel;
    private string _currentUserName = string.Empty;

    public ViewModelBase? CurrentViewModel
    {
        get => _currentViewModel;
        set => SetProperty(ref _currentViewModel, value);
    }

    public string CurrentUserName
    {
        get => _currentUserName;
        set => SetProperty(ref _currentUserName, value);
    }

    public ICommand NavigateToOrdersCommand { get; }
    public ICommand NavigateToMenusCommand { get; }
    public ICommand LogoutCommand { get; }

    public MainViewModel()
    {
        _authService = ServiceLocator.Get<IAuthService>();
        _signalRService = ServiceLocator.Get<ISignalRService>();

        CurrentUserName = _authService.CurrentUser?.FullName ?? "";

        NavigateToOrdersCommand = new RelayCommand(() => CurrentViewModel = new OrderManagementViewModel());
        NavigateToMenusCommand = new RelayCommand(() => CurrentViewModel = new MenuManagementViewModel());
        LogoutCommand = new RelayCommand(Logout);

        _ = _signalRService.StartAsync();

        CurrentViewModel = new OrderManagementViewModel();
    }

    private void Logout()
    {
        _authService.Logout();
        _ = _signalRService.StopAsync();

        var loginWindow = new Views.LoginView();
        loginWindow.Show();
        Application.Current.Windows.OfType<Views.MainView>().FirstOrDefault()?.Close();
    }
}