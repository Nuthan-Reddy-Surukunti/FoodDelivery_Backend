using FoodDelivery.Domain.Enums;

namespace FoodDelivery.Application.DTOs.Order;

public class OrderResponse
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

    public List<OrderItemResponse> OrderItems { get; set; } = new();
}
