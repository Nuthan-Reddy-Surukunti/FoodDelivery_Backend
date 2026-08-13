using FoodDelivery.Domain.Enums;

namespace FoodDelivery.Application.DTOs.Order;

public class CreateOrderRequest
{
    public Guid AddressId { get; set; }

    public PaymentMethod PaymentMethod { get; set; }
}
