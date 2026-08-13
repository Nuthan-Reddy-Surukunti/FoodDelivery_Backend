using FoodDelivery.Application.DTOs.Order;
using FoodDelivery.Application.Interfaces.Repositories;
using FoodDelivery.Application.Interfaces.Services;
using FoodDelivery.Domain.Entities;
using FoodDelivery.Domain.Enums;

namespace FoodDelivery.Application.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;
    private readonly ICartRepository _cartRepository;
    private readonly IRestaurantRepository _restaurantRepository;
    private readonly IDeliveryAssignmentRepository _deliveryAssignmentRepository;

    public OrderService(
        IOrderRepository orderRepository,
        ICartRepository cartRepository,
        IRestaurantRepository restaurantRepository,
        IDeliveryAssignmentRepository deliveryAssignmentRepository)
    {
        _orderRepository = orderRepository ?? throw new ArgumentNullException(nameof(orderRepository));
        _cartRepository = cartRepository ?? throw new ArgumentNullException(nameof(cartRepository));
        _restaurantRepository = restaurantRepository ?? throw new ArgumentNullException(nameof(restaurantRepository));
        _deliveryAssignmentRepository = deliveryAssignmentRepository ?? throw new ArgumentNullException(nameof(deliveryAssignmentRepository));
    }

    public async Task<OrderResponse> CreateOrderAsync(
        Guid userId,
        CreateOrderRequest request,
        CancellationToken cancellationToken = default)
    {
        var cart = await _cartRepository.GetByUserIdAsync(userId, cancellationToken);
        if (cart == null)
        {
            throw new KeyNotFoundException("Cart was not found.");
        }

        if (cart.CartItems == null || !cart.CartItems.Any())
        {
            throw new InvalidOperationException("Cart is empty.");
        }

        var address = await _orderRepository.GetAddressByIdAsync(request.AddressId, cancellationToken);
        if (address == null)
        {
            throw new KeyNotFoundException($"Address with ID '{request.AddressId}' was not found.");
        }

        if (address.UserId != userId)
        {
            throw new UnauthorizedAccessException("Address does not belong to the current customer.");
        }

        foreach (var cartItem in cart.CartItems)
        {
            if (cartItem.MenuItem == null)
            {
                throw new InvalidOperationException($"Menu item details missing for ID '{cartItem.MenuItemId}'.");
            }

            if (!cartItem.MenuItem.IsAvailable)
            {
                throw new InvalidOperationException($"Menu item '{cartItem.MenuItem.Name}' is currently unavailable.");
            }
        }

        var orderId = Guid.NewGuid();
        var orderItems = cart.CartItems.Select(ci => new OrderItem
        {
            OrderItemId = Guid.NewGuid(),
            OrderId = orderId,
            MenuItemId = ci.MenuItemId,
            ItemName = ci.MenuItem.Name,
            UnitPrice = ci.MenuItem.Price,
            Quantity = ci.Quantity,
            LineTotal = ci.Quantity * ci.MenuItem.Price
        }).ToList();

        var totalAmount = orderItems.Sum(oi => oi.LineTotal);

        var payment = new Payment
        {
            PaymentId = Guid.NewGuid(),
            OrderId = orderId,
            PaymentMethod = request.PaymentMethod,
            PaymentStatus = PaymentStatus.Pending,
            Amount = totalAmount,
            TransactionReference = null,
            PaidAt = null,
            CreatedAt = DateTime.UtcNow
        };

        var order = new Order
        {
            OrderId = orderId,
            UserId = userId,
            RestaurantId = cart.RestaurantId,
            AddressId = request.AddressId,
            OrderStatus = OrderStatus.Placed,
            PaymentStatus = PaymentStatus.Pending,
            TotalAmount = totalAmount,
            OrderedAt = DateTime.UtcNow,
            DeliveredAt = null,
            OrderItems = orderItems,
            Payment = payment
        };

        await _orderRepository.AddAsync(order, cancellationToken);
        await _orderRepository.SaveChangesAsync(cancellationToken);

        foreach (var cartItem in cart.CartItems.ToList())
        {
            _cartRepository.DeleteCartItem(cartItem);
        }
        _cartRepository.DeleteCart(cart);
        await _cartRepository.SaveChangesAsync(cancellationToken);

        return MapToOrderResponse(order);
    }

    public async Task<OrderResponse?> GetOrderByIdAsync(
        Guid orderId,
        Guid currentUserId,
        string userRole,
        CancellationToken cancellationToken = default)
    {
        var order = await _orderRepository.GetByIdAsync(orderId, cancellationToken);
        if (order == null)
        {
            return null;
        }

        if (userRole == "Customer" && order.UserId != currentUserId)
        {
            throw new UnauthorizedAccessException("You are not authorized to view this order.");
        }

        if (userRole == "RestaurantOwner")
        {
            var restaurant = await _restaurantRepository.GetByIdAsync(order.RestaurantId, cancellationToken);
            if (restaurant == null || restaurant.OwnerId != currentUserId)
            {
                throw new UnauthorizedAccessException("You are not authorized to view orders for this restaurant.");
            }
        }

        if (userRole == "DeliveryPartner")
        {
            var isAssignedAgent = order.DeliveryAssignment != null && order.DeliveryAssignment.DeliveryAgentId == currentUserId;
            var isAvailableToClaim = order.OrderStatus == OrderStatus.ReadyForPickup;

            if (!isAssignedAgent && !isAvailableToClaim)
            {
                throw new UnauthorizedAccessException("You are not authorized to view this order.");
            }
        }

        return MapToOrderResponse(order);
    }

    public async Task<IEnumerable<OrderResponse>> GetCustomerOrdersAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var orders = await _orderRepository.GetCustomerOrdersAsync(userId, cancellationToken);
        return orders.Select(MapToOrderResponse);
    }

    public async Task<IEnumerable<OrderResponse>> GetRestaurantOrdersAsync(
        Guid restaurantId,
        Guid ownerUserId,
        CancellationToken cancellationToken = default)
    {
        var restaurant = await _restaurantRepository.GetByIdAsync(restaurantId, cancellationToken);
        if (restaurant == null)
        {
            throw new KeyNotFoundException($"Restaurant with ID '{restaurantId}' was not found.");
        }

        if (restaurant.OwnerId != ownerUserId)
        {
            throw new UnauthorizedAccessException("You do not own this restaurant.");
        }

        var orders = await _orderRepository.GetRestaurantOrdersAsync(restaurantId, cancellationToken);
        return orders.Select(MapToOrderResponse);
    }

    public async Task<IEnumerable<OrderResponse>> GetAvailableOrdersForDeliveryAsync(CancellationToken cancellationToken = default)
    {
        var orders = await _orderRepository.GetAvailableOrdersForDeliveryAsync(cancellationToken);
        return orders.Select(MapToOrderResponse);
    }

    public async Task<OrderResponse> UpdateOrderStatusAsync(
        Guid orderId,
        Guid userId,
        string userRole,
        UpdateOrderStatusRequest request,
        CancellationToken cancellationToken = default)
    {
        var order = await _orderRepository.GetByIdAsync(orderId, cancellationToken);
        if (order == null)
        {
            throw new KeyNotFoundException($"Order with ID '{orderId}' was not found.");
        }

        if (userRole == "Customer")
        {
            if (order.UserId != userId)
            {
                throw new UnauthorizedAccessException("You do not have permission to modify this order.");
            }

            if (request.Status != OrderStatus.Cancelled)
            {
                throw new UnauthorizedAccessException("Customers are only permitted to cancel orders.");
            }

            if (order.OrderStatus != OrderStatus.Placed)
            {
                throw new InvalidOperationException("Orders can only be cancelled while in 'Placed' status.");
            }

            order.OrderStatus = OrderStatus.Cancelled;
        }
        else if (userRole == "RestaurantOwner")
        {
            var restaurant = await _restaurantRepository.GetByIdAsync(order.RestaurantId, cancellationToken);
            if (restaurant == null || restaurant.OwnerId != userId)
            {
                throw new UnauthorizedAccessException("You do not own the restaurant associated with this order.");
            }

            if (request.Status == OrderStatus.OutForDelivery || request.Status == OrderStatus.Delivered)
            {
                throw new InvalidOperationException("Restaurant owners cannot transition orders to delivery statuses.");
            }

            ValidateRestaurantStatusTransition(order.OrderStatus, request.Status);
            order.OrderStatus = request.Status;
        }
        else if (userRole == "Admin")
        {
            ValidateGenericStatusTransition(order.OrderStatus, request.Status);
            order.OrderStatus = request.Status;
        }
        else
        {
            throw new UnauthorizedAccessException("Your role is not authorized to update order status.");
        }

        _orderRepository.Update(order);
        await _orderRepository.SaveChangesAsync(cancellationToken);

        return MapToOrderResponse(order);
    }

    public async Task<OrderResponse> ClaimDeliveryAsync(
        Guid orderId,
        Guid deliveryAgentId,
        CancellationToken cancellationToken = default)
    {
        var order = await _orderRepository.GetByIdAsync(orderId, cancellationToken);
        if (order == null)
        {
            throw new KeyNotFoundException($"Order with ID '{orderId}' was not found.");
        }

        if (order.OrderStatus != OrderStatus.ReadyForPickup)
        {
            throw new InvalidOperationException("Only orders with 'ReadyForPickup' status can be claimed.");
        }

        var isAlreadyAssigned = await _deliveryAssignmentRepository.IsOrderAssignedAsync(orderId, cancellationToken);
        if (isAlreadyAssigned || order.DeliveryAssignment != null)
        {
            throw new InvalidOperationException("This order has already been claimed by another delivery partner.");
        }

        var assignment = new DeliveryAssignment
        {
            DeliveryAssignmentId = Guid.NewGuid(),
            OrderId = orderId,
            DeliveryAgentId = deliveryAgentId,
            Status = DeliveryStatus.Assigned,
            AssignedAt = DateTime.UtcNow
        };

        await _deliveryAssignmentRepository.AddAsync(assignment, cancellationToken);
        await _deliveryAssignmentRepository.SaveChangesAsync(cancellationToken);

        order.DeliveryAssignment = assignment;
        return MapToOrderResponse(order);
    }

    public async Task<OrderResponse> AcceptDeliveryAsync(
        Guid orderId,
        Guid deliveryAgentId,
        CancellationToken cancellationToken = default)
    {
        var assignment = await _deliveryAssignmentRepository.GetByOrderIdAsync(orderId, cancellationToken);
        if (assignment == null || assignment.DeliveryAgentId != deliveryAgentId)
        {
            throw new UnauthorizedAccessException("You are not assigned to this delivery.");
        }

        if (assignment.Status != DeliveryStatus.Assigned)
        {
            throw new InvalidOperationException("Delivery can only be accepted when in 'Assigned' status.");
        }

        assignment.Status = DeliveryStatus.Accepted;
        assignment.AcceptedAt = DateTime.UtcNow;

        _deliveryAssignmentRepository.Update(assignment);
        await _deliveryAssignmentRepository.SaveChangesAsync(cancellationToken);

        var order = await _orderRepository.GetByIdAsync(orderId, cancellationToken);
        return MapToOrderResponse(order!);
    }

    public async Task<OrderResponse> PickupOrderAsync(
        Guid orderId,
        Guid deliveryAgentId,
        CancellationToken cancellationToken = default)
    {
        var assignment = await _deliveryAssignmentRepository.GetByOrderIdAsync(orderId, cancellationToken);
        if (assignment == null || assignment.DeliveryAgentId != deliveryAgentId)
        {
            throw new UnauthorizedAccessException("You are not assigned to this delivery.");
        }

        if (assignment.Status != DeliveryStatus.Accepted)
        {
            throw new InvalidOperationException("Order can only be picked up when delivery is in 'Accepted' status.");
        }

        assignment.Status = DeliveryStatus.PickedUp;
        assignment.PickedUpAt = DateTime.UtcNow;

        _deliveryAssignmentRepository.Update(assignment);
        await _deliveryAssignmentRepository.SaveChangesAsync(cancellationToken);

        var order = await _orderRepository.GetByIdAsync(orderId, cancellationToken);
        return MapToOrderResponse(order!);
    }

    public async Task<OrderResponse> MarkOutForDeliveryAsync(
        Guid orderId,
        Guid deliveryAgentId,
        CancellationToken cancellationToken = default)
    {
        var assignment = await _deliveryAssignmentRepository.GetByOrderIdAsync(orderId, cancellationToken);
        if (assignment == null || assignment.DeliveryAgentId != deliveryAgentId)
        {
            throw new UnauthorizedAccessException("You are not assigned to this delivery.");
        }

        if (assignment.Status != DeliveryStatus.PickedUp)
        {
            throw new InvalidOperationException("Delivery can only be marked 'OutForDelivery' when in 'PickedUp' status.");
        }

        assignment.Status = DeliveryStatus.OutForDelivery;
        _deliveryAssignmentRepository.Update(assignment);

        var order = await _orderRepository.GetByIdAsync(orderId, cancellationToken);
        if (order == null)
        {
            throw new KeyNotFoundException($"Order with ID '{orderId}' was not found.");
        }

        order.OrderStatus = OrderStatus.OutForDelivery;
        _orderRepository.Update(order);

        await _orderRepository.SaveChangesAsync(cancellationToken);
        await _deliveryAssignmentRepository.SaveChangesAsync(cancellationToken);

        return MapToOrderResponse(order);
    }

    public async Task<OrderResponse> CompleteDeliveryAsync(
        Guid orderId,
        Guid deliveryAgentId,
        CancellationToken cancellationToken = default)
    {
        var assignment = await _deliveryAssignmentRepository.GetByOrderIdAsync(orderId, cancellationToken);
        if (assignment == null || assignment.DeliveryAgentId != deliveryAgentId)
        {
            throw new UnauthorizedAccessException("You are not assigned to this delivery.");
        }

        if (assignment.Status != DeliveryStatus.OutForDelivery)
        {
            throw new InvalidOperationException("Delivery can only be completed when in 'OutForDelivery' status.");
        }

        var now = DateTime.UtcNow;
        assignment.Status = DeliveryStatus.Delivered;
        assignment.DeliveredAt = now;
        _deliveryAssignmentRepository.Update(assignment);

        var order = await _orderRepository.GetByIdAsync(orderId, cancellationToken);
        if (order == null)
        {
            throw new KeyNotFoundException($"Order with ID '{orderId}' was not found.");
        }

        order.OrderStatus = OrderStatus.Delivered;
        order.DeliveredAt = now;
        _orderRepository.Update(order);

        await _orderRepository.SaveChangesAsync(cancellationToken);
        await _deliveryAssignmentRepository.SaveChangesAsync(cancellationToken);

        return MapToOrderResponse(order);
    }

    private static void ValidateRestaurantStatusTransition(OrderStatus current, OrderStatus target)
    {
        var isValid = (current, target) switch
        {
            (OrderStatus.Placed, OrderStatus.RestaurantAccepted) => true,
            (OrderStatus.RestaurantAccepted, OrderStatus.Preparing) => true,
            (OrderStatus.Preparing, OrderStatus.ReadyForPickup) => true,
            _ => false
        };

        if (!isValid)
        {
            throw new InvalidOperationException($"Invalid order status transition from {current} to {target}.");
        }
    }

    private static void ValidateGenericStatusTransition(OrderStatus current, OrderStatus target)
    {
        var isValid = (current, target) switch
        {
            (OrderStatus.Placed, OrderStatus.RestaurantAccepted) => true,
            (OrderStatus.Placed, OrderStatus.Cancelled) => true,
            (OrderStatus.RestaurantAccepted, OrderStatus.Preparing) => true,
            (OrderStatus.Preparing, OrderStatus.ReadyForPickup) => true,
            (OrderStatus.ReadyForPickup, OrderStatus.OutForDelivery) => true,
            (OrderStatus.OutForDelivery, OrderStatus.Delivered) => true,
            _ => false
        };

        if (!isValid)
        {
            throw new InvalidOperationException($"Invalid order status transition from {current} to {target}.");
        }
    }

    private static OrderResponse MapToOrderResponse(Order order)
    {
        return new OrderResponse
        {
            OrderId = order.OrderId,
            UserId = order.UserId,
            RestaurantId = order.RestaurantId,
            AddressId = order.AddressId,
            OrderStatus = order.OrderStatus,
            PaymentStatus = order.PaymentStatus,
            TotalAmount = order.TotalAmount,
            OrderedAt = order.OrderedAt,
            DeliveredAt = order.DeliveredAt,
            OrderItems = order.OrderItems?
                .Select(oi => new OrderItemResponse
                {
                    OrderItemId = oi.OrderItemId,
                    MenuItemId = oi.MenuItemId,
                    ItemName = oi.ItemName,
                    UnitPrice = oi.UnitPrice,
                    Quantity = oi.Quantity,
                    LineTotal = oi.LineTotal
                }).ToList() ?? new List<OrderItemResponse>()
        };
    }
}
