using FoodDelivery.Domain.Enums;

namespace FoodDelivery.Application.DTOs.Delivery;

public class UpdateDeliveryStatusRequest
{
    public DeliveryStatus Status { get; set; }
}
