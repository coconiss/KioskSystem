using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using KioskAdmin.Infrastructure;
using KioskAdmin.Models;
using KioskAdmin.Services;

namespace KioskAdmin.ViewModels;

public class MenuManagementViewModel : ViewModelBase
{
    private readonly IMenuService _menuService;

    private ObservableCollection<Menu> _menus;
    private ObservableCollection<Category> _categories;
    private Menu? _selectedMenu;
    private int? _selectedCategoryId = 0;
    private bool _isLoading;

    public ObservableCollection<Menu> Menus
    {
        get => _menus;
        set => SetProperty(ref _menus, value);
    }

    public ObservableCollection<Category> Categories
    {
        get => _categories;
        set => SetProperty(ref _categories, value);
    }

    public Menu? SelectedMenu
    {
        get => _selectedMenu;
        set => SetProperty(ref _selectedMenu, value);
    }

    public int? SelectedCategoryId
    {
        get => _selectedCategoryId;
        set
        {
            if (SetProperty(ref _selectedCategoryId, value))
                _ = LoadMenusAsync();
        }
    }

    public bool IsLoading
    {
        get => _isLoading;
        set => SetProperty(ref _isLoading, value);
    }

    public ICommand RefreshCommand { get; }
    public ICommand ToggleSoldOutCommand { get; }

    public MenuManagementViewModel()
    {
        _menuService = ServiceLocator.Get<IMenuService>();

        _menus = new ObservableCollection<Menu>();
        _categories = new ObservableCollection<Category>();

        RefreshCommand = new RelayCommand(async () => await LoadMenusAsync());
        ToggleSoldOutCommand = new RelayCommand(async () => await ToggleSoldOutAsync());

        _ = InitializeAsync();
    }

    private async Task InitializeAsync()
    {
        await LoadCategoriesAsync();
        await LoadMenusAsync();
    }

    private async Task LoadCategoriesAsync()
    {
        var categories = await _menuService.GetCategoriesAsync();
        Categories.Clear();
        Categories.Add(new Category { CategoryId = 0, Name = "전체" });
        foreach (var category in categories)
        {
            Categories.Add(category);
        }
    }

    private async Task LoadMenusAsync()
    {
        try
        {
            IsLoading = true;
            var categoryId = SelectedCategoryId > 0 ? SelectedCategoryId : null;
            var menus = await _menuService.GetMenusAsync(categoryId, true);

            Menus.Clear();
            foreach (var menu in menus)
            {
                Menus.Add(menu);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"메뉴 목록 조회 실패: {ex.Message}");
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async Task ToggleSoldOutAsync()
    {
        if (SelectedMenu == null) return;

        try
        {
            var newStatus = !SelectedMenu.IsSoldOut;
            await _menuService.ToggleSoldOutAsync(SelectedMenu.MenuId, newStatus);
            SelectedMenu.IsSoldOut = newStatus;
            OnPropertyChanged(nameof(SelectedMenu));
        }
        catch (Exception ex)
        {
            MessageBox.Show($"품절 상태 변경 실패: {ex.Message}");
        }
    }
}