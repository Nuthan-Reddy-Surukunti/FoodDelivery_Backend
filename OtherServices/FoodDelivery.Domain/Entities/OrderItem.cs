namespace FoodDelivery.Domain.Entities;

public class OrderItem
{
    public Guid OrderItemId { get; set; }

    public Guid OrderId { get; set; }

    public Guid MenuItemId { get; set; }

    public string ItemName { get; set; } = string.Empty;

    public decimal UnitPrice { get; set; }

    public int Quantity { get; set; }

    public decimal LineTotal { get; set; }


    // Navigation Properties

    public Order Order { get; set; } = null!;

    public MenuItem MenuItem { get; set; } = null!;
}