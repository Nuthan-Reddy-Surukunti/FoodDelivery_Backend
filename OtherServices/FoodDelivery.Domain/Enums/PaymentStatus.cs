namespace FoodDelivery.Domain.Enums;

public enum PaymentStatus
{
    Pending = 0,
    Paid = 1,
    Failed = 2,
    RefundInitiated = 3,
    Refunded = 4
}