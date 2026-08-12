namespace FoodDelivery.Application.DTOs.Cart;

public class CartItemResponse
{
    public Guid CartItemId { get; set; }

    public Guid MenuItemId { get; set; }

    public string MenuItemName { get; set; } = string.Empty;

    public decimal UnitPrice { get; set; }

    public int Quantity { get; set; }

    public decimal SubTotal { get; set; }
}
