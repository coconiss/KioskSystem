using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace KioskTableClient.Models;

public class CartItem : INotifyPropertyChanged
{
    private int _quantity;

    public int MenuId { get; set; }
    public string MenuName { get; set; } = string.Empty;
    public decimal Price { get; set; }

    public int Quantity
    {
        get => _quantity;
        set
        {
            if (_quantity != value)
            {
                _quantity = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(Subtotal));
            }
        }
    }

    public decimal Subtotal => Price * Quantity;

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}