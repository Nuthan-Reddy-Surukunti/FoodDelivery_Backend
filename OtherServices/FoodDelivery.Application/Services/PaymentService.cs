using FoodDelivery.Application.DTOs.Payment;
using FoodDelivery.Application.Interfaces.Repositories;
using FoodDelivery.Application.Interfaces.Services;
using FoodDelivery.Domain.Entities;
using FoodDelivery.Domain.Enums;

namespace FoodDelivery.Application.Services;

public class PaymentService : IPaymentService
{
    private readonly IPaymentRepository _paymentRepository;
    private readonly IOrderRepository _orderRepository;

    public PaymentService(
        IPaymentRepository paymentRepository,
        IOrderRepository orderRepository)
    {
        _paymentRepository = paymentRepository ?? throw new ArgumentNullException(nameof(paymentRepository));
        _orderRepository = orderRepository ?? throw new ArgumentNullException(nameof(orderRepository));
    }

    public async Task<PaymentResponse?> GetPaymentByOrderIdAsync(
        Guid orderId,
        Guid currentUserId,
        string userRole,
        CancellationToken cancellationToken = default)
    {
        var payment = await _paymentRepository.GetByOrderIdAsync(orderId, cancellationToken);
        if (payment == null)
        {
            throw new KeyNotFoundException($"Payment for Order ID '{orderId}' was not found.");
        }

        if (userRole == "Customer" && payment.Order != null && payment.Order.UserId != currentUserId)
        {
            throw new UnauthorizedAccessException("You are not authorized to view payment details for this order.");
        }

        return MapToPaymentResponse(payment);
    }

    public async Task<PaymentResponse> UpdatePaymentStatusAsync(
        Guid orderId,
        UpdatePaymentStatusRequest request,
        Guid currentUserId,
        string userRole,
        CancellationToken cancellationToken = default)
    {
        var payment = await _paymentRepository.GetByOrderIdAsync(orderId, cancellationToken);
        if (payment == null)
        {
            throw new KeyNotFoundException($"Payment for Order ID '{orderId}' was not found.");
        }

        if (userRole == "Customer" && payment.Order != null && payment.Order.UserId != currentUserId)
        {
            throw new UnauthorizedAccessException("You are not authorized to update payment details for this order.");
        }

        if (!string.IsNullOrEmpty(request.TransactionReference))
        {
            payment.TransactionReference = request.TransactionReference;
        }

        if (payment.PaymentStatus == request.PaymentStatus)
        {
            _paymentRepository.Update(payment);
            await _paymentRepository.SaveChangesAsync(cancellationToken);
            return MapToPaymentResponse(payment);
        }

        if (request.PaymentStatus == PaymentStatus.Paid && payment.PaymentStatus != PaymentStatus.Paid)
        {
            payment.PaidAt = DateTime.UtcNow;
        }

        payment.PaymentStatus = request.PaymentStatus;

        if (payment.Order != null)
        {
            payment.Order.PaymentStatus = request.PaymentStatus;
            _orderRepository.Update(payment.Order);
        }

        _paymentRepository.Update(payment);
        await _paymentRepository.SaveChangesAsync(cancellationToken);

        return MapToPaymentResponse(payment);
    }

    private static PaymentResponse MapToPaymentResponse(Payment payment)
    {
        return new PaymentResponse
        {
            PaymentId = payment.PaymentId,
            OrderId = payment.OrderId,
            PaymentMethod = payment.PaymentMethod,
            PaymentStatus = payment.PaymentStatus,
            Amount = payment.Amount,
            TransactionReference = payment.TransactionReference,
            PaidAt = payment.PaidAt,
            CreatedAt = payment.CreatedAt
        };
    }
}
