namespace FoodDelivery.Application.DTOs.Order;

public class OrderItemResponse
{
    public Guid OrderItemId { get; set; }

    public Guid MenuItemId { get; set; }

    public string ItemName { get; set; } = string.Empty;

    public decimal UnitPrice { get; set; }

    public int Quantity { get; set; }

    public decimal LineTotal { get; set; }
}
