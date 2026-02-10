namespace KioskServer.Models.DTOs.Menu;

public class MenuDto
{
    public int MenuId { get; set; }
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public string? ImagePath { get; set; }
    public bool IsAvailable { get; set; }
    public bool IsSoldOut { get; set; }
    public int DisplayOrder { get; set; }
}