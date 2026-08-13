using FoodDelivery.Domain.Enums;

namespace FoodDelivery.Domain.Entities;

public class Order
{
    public Guid OrderId { get; set; }

    public Guid UserId { get; set; }

    public Guid RestaurantId { get; set; }

    public Guid AddressId { get; set; }

    public OrderStatus OrderStatus { get; set; }

    public PaymentStatus PaymentStatus { get; set; }

    public decimal TotalAmount { get; set; }

    public DateTime OrderedAt { get; set; }

    public DateTime? DeliveredAt { get; set; }

    public Payment? Payment { get; set; }

    public DeliveryAssignment? DeliveryAssignment { get; set; }

    public Restaurant Restaurant { get; set; } = null!;

    public Address Address { get; set; } = null!;

    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}