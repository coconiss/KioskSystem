using System;
using System.Collections.Generic;

namespace KioskAdmin.Models;

public class Order
{
    public int OrderId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public int TableId { get; set; }
    public string TableNumber { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime OrderedAt { get; set; }
    public DateTime? AcceptedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public List<OrderItem> Items { get; set; } = new();

    public string ItemsSummary => Items.Count > 0
        ? $"{Items[0].MenuName}" + (Items.Count > 1 ? $" 외 {Items.Count - 1}개" : "")
        : "";
}