namespace KioskTableClient.Models;

public class Menu
{
    public int MenuId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public string? ImagePath { get; set; }
    public bool IsSoldOut { get; set; }
}