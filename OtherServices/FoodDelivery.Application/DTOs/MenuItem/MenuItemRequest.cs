namespace FoodDelivery.Application.DTOs.MenuItem;

public class MenuItemRequest
{
    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public decimal Price { get; set; }

    public bool IsAvailable { get; set; }

    public int PreparationTime { get; set; }
}
