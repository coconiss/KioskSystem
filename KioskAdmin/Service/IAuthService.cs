using KioskAdmin.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace KioskAdmin.Services;

public interface IAuthService
{
    User? CurrentUser { get; }
    string? Token { get; }
    Task<(bool Success, string ErrorMessage)> LoginAsync(string username, string password);
    void Logout();
}