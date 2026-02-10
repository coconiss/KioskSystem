using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using KioskTableClient.Infrastructure;
using KioskTableClient.Models;
using KioskTableClient.Services;
using KioskTableClient.Views;

namespace KioskTableClient.ViewModels;

public class TableSelectionViewModel : ViewModelBase
{
    private readonly IApiService _apiService;

    private ObservableCollection<Table> _tables;
    private bool _isLoading;

    public ObservableCollection<Table> Tables
    {
        get => _tables;
        set => SetProperty(ref _tables, value);
    }

    public bool IsLoading
    {
        get => _isLoading;
        set => SetProperty(ref _isLoading, value);
    }

    public ICommand SelectTableCommand { get; }

    public TableSelectionViewModel()
    {
        _apiService = ServiceLocator.Get<IApiService>();
        _tables = new ObservableCollection<Table>();

        SelectTableCommand = new RelayCommand<Table>(SelectTable);

        _ = LoadTablesAsync();
    }

    private async Task LoadTablesAsync()
    {
        try
        {
            IsLoading = true;
            var response = await _apiService.GetAsync<ApiResponse<List<Table>>>("/tables");

            if (response.Data != null)
            {
                Tables.Clear();
                foreach (var table in response.Data)
                {
                    Tables.Add(table);
                }
            }
        }
        catch (HttpRequestException)
        {
            MessageBox.Show("서버에 연결할 수 없습니다. 네트워크를 확인해주세요.",
                "연결 오류", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"테이블 정보를 불러오는 중 오류가 발생했습니다: {ex.Message}",
                "오류", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            IsLoading = false;
        }
    }

    private void SelectTable(Table? table)
    {
        if (table == null) return;

        var orderView = new OrderView();
        var orderViewModel = (OrderViewModel)orderView.DataContext;
        _ = orderViewModel.InitializeAsync(table.TableId, table.TableNumber);

        orderView.Show();
        Application.Current.Windows.OfType<TableSelectionView>().FirstOrDefault()?.Close();
    }
}