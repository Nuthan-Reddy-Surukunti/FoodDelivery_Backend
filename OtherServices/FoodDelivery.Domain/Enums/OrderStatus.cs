namespace FoodDelivery.Domain.Enums;

public enum OrderStatus
{
    Placed = 0,
    RestaurantAccepted = 1,
    Preparing = 2,
    ReadyForPickup = 3,
    OutForDelivery = 4,
    Delivered = 5,
    Cancelled = 6
}