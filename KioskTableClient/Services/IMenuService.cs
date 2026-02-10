using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using KioskTableClient.Models;

namespace KioskTableClient.Services;

public interface IMenuService
{
    Task<List<Category>> GetCategoriesAsync();
    Task<List<Menu>> GetMenusAsync(int? categoryId = null);
}