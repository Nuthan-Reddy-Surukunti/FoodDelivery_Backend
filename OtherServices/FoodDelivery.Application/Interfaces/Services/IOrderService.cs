using FoodDelivery.Application.DTOs.Order;

namespace FoodDelivery.Application.Interfaces.Services;

public interface IOrderService
{
    Task<OrderResponse> CreateOrderAsync(Guid userId, CreateOrderRequest request, CancellationToken cancellationToken = default);

    Task<OrderResponse?> GetOrderByIdAsync(Guid orderId, Guid currentUserId, string userRole, CancellationToken cancellationToken = default);

    Task<IEnumerable<OrderResponse>> GetCustomerOrdersAsync(Guid userId, CancellationToken cancellationToken = default);

    Task<IEnumerable<OrderResponse>> GetRestaurantOrdersAsync(Guid restaurantId, Guid ownerUserId, CancellationToken cancellationToken = default);

    Task<IEnumerable<OrderResponse>> GetAvailableOrdersForDeliveryAsync(CancellationToken cancellationToken = default);

    Task<OrderResponse> UpdateOrderStatusAsync(Guid orderId, Guid userId, string userRole, UpdateOrderStatusRequest request, CancellationToken cancellationToken = default);

    Task<OrderResponse> ClaimDeliveryAsync(Guid orderId, Guid deliveryAgentId, CancellationToken cancellationToken = default);

    Task<OrderResponse> AcceptDeliveryAsync(Guid orderId, Guid deliveryAgentId, CancellationToken cancellationToken = default);

    Task<OrderResponse> PickupOrderAsync(Guid orderId, Guid deliveryAgentId, CancellationToken cancellationToken = default);

    Task<OrderResponse> MarkOutForDeliveryAsync(Guid orderId, Guid deliveryAgentId, CancellationToken cancellationToken = default);

    Task<OrderResponse> CompleteDeliveryAsync(Guid orderId, Guid deliveryAgentId, CancellationToken cancellationToken = default);
}
