namespace FoodDelivery.Application.DTOs.MenuItem;

public class MenuItemResponse
{
    public Guid MenuItemId { get; set; }

    public Guid RestaurantId { get; set; }

    public Guid CategoryId { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public decimal Price { get; set; }

    public bool IsAvailable { get; set; }

    public int PreparationTime { get; set; }

    public DateTime CreatedAt { get; set; }
}
