namespace KioskServer.Models.DTOs.Menu;

public class CreateMenuRequest
{
    public int CategoryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public string? ImagePath { get; set; }
    public int DisplayOrder { get; set; }
}