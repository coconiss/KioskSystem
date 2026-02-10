using KioskTableClient.Infrastructure;
using KioskTableClient.Models;
using KioskTableClient.Services;
using KioskTableClient.Views;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace KioskTableClient.ViewModels;

public class OrderViewModel : ViewModelBase
{
    private readonly IMenuService _menuService;
    private readonly IOrderService _orderService;

    private ObservableCollection<Category> _categories;
    private ObservableCollection<Menu> _menus;
    private ObservableCollection<CartItem> _cartItems;

    private Category? _selectedCategory;
    private int _tableId;
    private string _tableNumber = string.Empty;
    private decimal _totalAmount;
    private bool _isLoading;
    private bool _isOrdering;

    public ObservableCollection<Category> Categories
    {
        get => _categories;
        set => SetProperty(ref _categories, value);
    }

    public ObservableCollection<Menu> Menus
    {
        get => _menus;
        set => SetProperty(ref _menus, value);
    }

    public ObservableCollection<CartItem> CartItems
    {
        get => _cartItems;
        set => SetProperty(ref _cartItems, value);
    }

    public Category? SelectedCategory
    {
        get => _selectedCategory;
        set
        {
            if (SetProperty(ref _selectedCategory, value))
                _ = LoadMenusAsync();
        }
    }

    public int TableId
    {
        get => _tableId;
        set => SetProperty(ref _tableId, value);
    }

    public string TableNumber
    {
        get => _tableNumber;
        set => SetProperty(ref _tableNumber, value);
    }

    public decimal TotalAmount
    {
        get => _totalAmount;
        set => SetProperty(ref _totalAmount, value);
    }

    public bool IsLoading
    {
        get => _isLoading;
        set => SetProperty(ref _isLoading, value);
    }

    public bool IsOrdering
    {
        get => _isOrdering;
        set => SetProperty(ref _isOrdering, value);
    }

    public ICommand SelectCategoryCommand { get; }
    public ICommand AddToCartCommand { get; }
    public ICommand RemoveFromCartCommand { get; }
    public ICommand IncreaseQuantityCommand { get; }
    public ICommand DecreaseQuantityCommand { get; }
    public ICommand ClearCartCommand { get; }
    public ICommand PlaceOrderCommand { get; }
    public ICommand BackToTableSelectionCommand { get; }

    public OrderViewModel()
    {
        _menuService = ServiceLocator.Get<IMenuService>();
        _orderService = ServiceLocator.Get<IOrderService>();

        _categories = new ObservableCollection<Category>();
        _menus = new ObservableCollection<Menu>();
        _cartItems = new ObservableCollection<CartItem>();

        SelectCategoryCommand = new RelayCommand<Category>(category => SelectedCategory = category);
        AddToCartCommand = new RelayCommand<Menu>(AddToCart);
        RemoveFromCartCommand = new RelayCommand<CartItem>(RemoveFromCart);
        IncreaseQuantityCommand = new RelayCommand<CartItem>(IncreaseQuantity);
        DecreaseQuantityCommand = new RelayCommand<CartItem>(DecreaseQuantity);
        ClearCartCommand = new RelayCommand(ClearCart, () => CartItems.Any());
        PlaceOrderCommand = new RelayCommand(async () => await PlaceOrderAsync(),
            () => CartItems.Any() && !IsOrdering);
        BackToTableSelectionCommand = new RelayCommand(BackToTableSelection);

        CartItems.CollectionChanged += (s, e) => CalculateTotalAmount();
    }

    public async Task InitializeAsync(int tableId, string tableNumber)
    {
        TableId = tableId;
        TableNumber = tableNumber;

        await LoadCategoriesAsync();
    }

    private async Task LoadCategoriesAsync()
    {
        try
        {
            var categories = await _menuService.GetCategoriesAsync();

            Categories.Clear();
            Categories.Add(new Category { CategoryId = 0, Name = "전체" });

            foreach (var category in categories)
            {
                Categories.Add(category);
            }

            SelectedCategory = Categories.First();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"카테고리 정보를 불러오는 중 오류가 발생했습니다: {ex.Message}",
                "오류", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private async Task LoadMenusAsync()
    {
        try
        {
            IsLoading = true;

            var categoryId = SelectedCategory?.CategoryId > 0 ? SelectedCategory.CategoryId : (int?)null;
            var menus = await _menuService.GetMenusAsync(categoryId);

            Menus.Clear();
            foreach (var menu in menus)
            {
                Menus.Add(menu);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"메뉴 정보를 불러오는 중 오류가 발생했습니다: {ex.Message}",
                "오류", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            IsLoading = false;
        }
    }

    private void AddToCart(Menu? menu)
    {
        if (menu == null || menu.IsSoldOut) return;

        var existingItem = CartItems.FirstOrDefault(c => c.MenuId == menu.MenuId);

        if (existingItem != null)
        {
            existingItem.Quantity++;
        }
        else
        {
            CartItems.Add(new CartItem
            {
                MenuId = menu.MenuId,
                MenuName = menu.Name,
                Price = menu.Price,
                Quantity = 1
            });
        }
    }

    private void RemoveFromCart(CartItem? item)
    {
        if (item == null) return;
        CartItems.Remove(item);
    }

    private void IncreaseQuantity(CartItem? item)
    {
        if (item == null) return;
        item.Quantity++;
        CalculateTotalAmount();
    }

    private void DecreaseQuantity(CartItem? item)
    {
        if (item == null) return;

        if (item.Quantity > 1)
        {
            item.Quantity--;
            CalculateTotalAmount();
        }
        else
        {
            RemoveFromCart(item);
        }
    }

    private void ClearCart()
    {
        var result = MessageBox.Show("장바구니를 비우시겠습니까?", "확인",
            MessageBoxButton.YesNo, MessageBoxImage.Question);

        if (result == MessageBoxResult.Yes)
        {
            CartItems.Clear();
        }
    }

    private void CalculateTotalAmount()
    {
        TotalAmount = CartItems.Sum(item => item.Subtotal);
    }

    private async Task PlaceOrderAsync()
    {
        if (!CartItems.Any()) return;

        var result = MessageBox.Show($"총 {TotalAmount:N0}원 주문하시겠습니까?", "주문 확인",
            MessageBoxButton.YesNo, MessageBoxImage.Question);

        if (result != MessageBoxResult.Yes) return;

        try
        {
            IsOrdering = true;

            var order = await _orderService.CreateOrderAsync(TableId, CartItems.ToList());

            CartItems.Clear();

            MessageBox.Show($"주문번호: {order.OrderNumber}\n주문이 접수되었습니다.",
                "주문 완료", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (HttpRequestException)
        {
            MessageBox.Show("네트워크 연결을 확인해주세요.", "주문 실패",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"주문 처리 중 오류가 발생했습니다: {ex.Message}", "주문 실패",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            IsOrdering = false;
        }
    }

    private void BackToTableSelection()
    {
        if (CartItems.Any())
        {
            var result = MessageBox.Show("장바구니에 담긴 메뉴가 있습니다. 돌아가시겠습니까?",
                "확인", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes) return;
        }

        var tableSelectionView = new TableSelectionView();
        tableSelectionView.Show();
        Application.Current.Windows.OfType<OrderView>().FirstOrDefault()?.Close();
    }
}