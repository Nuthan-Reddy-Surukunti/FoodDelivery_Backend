using FoodDelivery.Domain.Enums;

namespace FoodDelivery.Application.DTOs.Payment;

public class PaymentResponse
{
    public Guid PaymentId { get; set; }

    public Guid OrderId { get; set; }

    public PaymentMethod PaymentMethod { get; set; }

    public PaymentStatus PaymentStatus { get; set; }

    public decimal Amount { get; set; }

    public string? TransactionReference { get; set; }

    public DateTime? PaidAt { get; set; }

    public DateTime CreatedAt { get; set; }
}
