using FoodDelivery.Application.DTOs.Payment;

namespace FoodDelivery.Application.Interfaces.Services;

public interface IPaymentService
{
    Task<PaymentResponse?> GetPaymentByOrderIdAsync(
        Guid orderId,
        Guid currentUserId,
        string userRole,
        CancellationToken cancellationToken = default);

    Task<PaymentResponse> UpdatePaymentStatusAsync(
        Guid orderId,
        UpdatePaymentStatusRequest request,
        Guid currentUserId,
        string userRole,
        CancellationToken cancellationToken = default);
}
