namespace FoodDelivery.Domain.Entities;

public class MenuItem
{
    public Guid MenuItemId { get; set; }

    public Guid RestaurantId { get; set; }

    public Guid CategoryId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public decimal Price { get; set; }

    public string? ImageUrl { get; set; }

    public bool IsAvailable { get; set; }

    public int PreparationTime { get; set; }

    public DateTime CreatedAt { get; set; }


    public Restaurant Restaurant { get; set; } = null!;

    public Category Category { get; set; } = null!;

    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}