using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using KioskAdmin.Infrastructure;
using KioskAdmin.Services;
using KioskAdmin.Views;

namespace KioskAdmin.ViewModels;

public class LoginViewModel : ViewModelBase
{
    private readonly IAuthService _authService;

    private string _username = string.Empty;
    private string _errorMessage = string.Empty;
    private bool _isLoading;

    public string Username
    {
        get => _username;
        set => SetProperty(ref _username, value);
    }

    public string ErrorMessage
    {
        get => _errorMessage;
        set => SetProperty(ref _errorMessage, value);
    }

    public bool IsLoading
    {
        get => _isLoading;
        set => SetProperty(ref _isLoading, value);
    }

    public ICommand LoginCommand { get; }

    public LoginViewModel()
    {
        _authService = ServiceLocator.Get<IAuthService>();
        LoginCommand = new RelayCommand<PasswordBox>(async (passwordBox) => await LoginAsync(passwordBox));
    }

    private async Task LoginAsync(PasswordBox? passwordBox)
    {
        if (passwordBox == null) return;

        try
        {
            IsLoading = true;
            ErrorMessage = string.Empty;

            var result = await _authService.LoginAsync(Username, passwordBox.Password);

            if (result.Success)
            {
                var mainWindow = new MainView();
                mainWindow.Show();
                Application.Current.Windows.OfType<LoginView>().FirstOrDefault()?.Close();
            }
            else
            {
                ErrorMessage = result.ErrorMessage;
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = "로그인 중 오류가 발생했습니다.";
        }
        finally
        {
            IsLoading = false;
        }
    }
}