namespace FoodDelivery.Application.DTOs.Cart;

public class CartResponse
{
    public Guid CartId { get; set; }

    public Guid UserId { get; set; }

    public Guid RestaurantId { get; set; }

    public DateTime CreatedAt { get; set; }

    public IEnumerable<CartItemResponse> Items { get; set; } = new List<CartItemResponse>();

    public decimal TotalAmount { get; set; }
}
