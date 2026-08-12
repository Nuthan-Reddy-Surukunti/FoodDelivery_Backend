namespace FoodDelivery.Application.DTOs.Cart;

public class AddCartItemRequest
{
    public Guid MenuItemId { get; set; }

    public int Quantity { get; set; }
}
