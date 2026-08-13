using FoodDelivery.Domain.Enums;

namespace FoodDelivery.Application.DTOs.Payment;

public class UpdatePaymentStatusRequest
{
    public PaymentStatus PaymentStatus { get; set; }

    public string? TransactionReference { get; set; }
}
