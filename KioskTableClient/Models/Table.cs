namespace KioskTableClient.Models;

public class Table
{
    public int TableId { get; set; }
    public string TableNumber { get; set; } = string.Empty;
    public int SeatCount { get; set; }
    public bool IsActive { get; set; }
}