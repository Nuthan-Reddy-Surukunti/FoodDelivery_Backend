namespace FoodDelivery.Domain.Entities;

public class CartItem
{
    public Guid CartItemId { get; set; }

    public Guid CartId { get; set; }

    public Guid MenuItemId { get; set; }

    public int Quantity { get; set; }

    public DateTime AddedAt { get; set; }

    public Cart Cart { get; set; } = null!;

    public MenuItem MenuItem { get; set; } = null!;
}