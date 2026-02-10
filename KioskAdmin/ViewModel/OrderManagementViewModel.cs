using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using KioskAdmin.Infrastructure;
using KioskAdmin.Models;
using KioskAdmin.Services;

namespace KioskAdmin.ViewModels;

public class OrderManagementViewModel : ViewModelBase
{
    private readonly IOrderService _orderService;
    private readonly ISignalRService _signalRService;

    private ObservableCollection<Order> _orders;
    private Order? _selectedOrder;
    private string _selectedStatus = "ALL";
    private bool _isLoading;

    public ObservableCollection<Order> Orders
    {
        get => _orders;
        set => SetProperty(ref _orders, value);
    }

    public Order? SelectedOrder
    {
        get => _selectedOrder;
        set => SetProperty(ref _selectedOrder, value);
    }

    public string SelectedStatus
    {
        get => _selectedStatus;
        set
        {
            if (SetProperty(ref _selectedStatus, value))
                _ = LoadOrdersAsync();
        }
    }

    public bool IsLoading
    {
        get => _isLoading;
        set => SetProperty(ref _isLoading, value);
    }

    public ICommand RefreshCommand { get; }
    public ICommand FilterCommand { get; }
    public ICommand AcceptOrderCommand { get; }
    public ICommand StartCookingCommand { get; }
    public ICommand CompleteOrderCommand { get; }
    public ICommand CancelOrderCommand { get; }

    public OrderManagementViewModel()
    {
        _orderService = ServiceLocator.Get<IOrderService>();
        _signalRService = ServiceLocator.Get<ISignalRService>();

        _orders = new ObservableCollection<Order>();

        RefreshCommand = new RelayCommand(async () => await LoadOrdersAsync());
        FilterCommand = new RelayCommand<string>((status) => SelectedStatus = status ?? "ALL");
        AcceptOrderCommand = new RelayCommand(async () => await UpdateOrderStatusAsync("ACCEPTED"));
        StartCookingCommand = new RelayCommand(async () => await UpdateOrderStatusAsync("COOKING"));
        CompleteOrderCommand = new RelayCommand(async () => await UpdateOrderStatusAsync("COMPLETED"));
        CancelOrderCommand = new RelayCommand(async () => await CancelOrderAsync());

        _signalRService.OnOrderCreated += OnOrderCreated;
        _signalRService.OnOrderStatusChanged += OnOrderStatusChanged;

        _ = LoadOrdersAsync();
    }

    private async Task LoadOrdersAsync()
    {
        try
        {
            IsLoading = true;
            var orders = await _orderService.GetOrdersAsync(SelectedStatus);

            Orders.Clear();
            foreach (var order in orders)
            {
                Orders.Add(order);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"주문 목록 조회 실패: {ex.Message}");
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async Task UpdateOrderStatusAsync(string newStatus)
    {
        if (SelectedOrder == null) return;

        try
        {
            await _orderService.UpdateOrderStatusAsync(SelectedOrder.OrderId, newStatus);
            SelectedOrder.Status = newStatus;
            OnPropertyChanged(nameof(SelectedOrder));
        }
        catch (Exception ex)
        {
            MessageBox.Show($"주문 상태 변경 실패: {ex.Message}");
        }
    }

    private async Task CancelOrderAsync()
    {
        if (SelectedOrder == null) return;

        var result = MessageBox.Show("주문을 취소하시겠습니까?", "확인",
            MessageBoxButton.YesNo);

        if (result != MessageBoxResult.Yes) return;

        try
        {
            await _orderService.CancelOrderAsync(SelectedOrder.OrderId);
            Orders.Remove(SelectedOrder);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"주문 취소 실패: {ex.Message}");
        }
    }

    private void OnOrderCreated(Order order)
    {
        if (SelectedStatus == "ALL" || SelectedStatus == order.Status)
        {
            Orders.Insert(0, order);
        }
    }

    private void OnOrderStatusChanged(int orderId, string newStatus)
    {
        var order = Orders.FirstOrDefault(o => o.OrderId == orderId);
        if (order != null)
        {
            order.Status = newStatus;
        }
    }
}