namespace FoodDelivery.Domain.Entities;

public class Cart
{
    public Guid CartId { get; set; }

    public string UserId { get; set; } = string.Empty;

    public Guid RestaurantId { get; set; }

    public DateTime CreatedAt { get; set; }

    public Restaurant Restaurant { get; set; } = null!;

    public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
}