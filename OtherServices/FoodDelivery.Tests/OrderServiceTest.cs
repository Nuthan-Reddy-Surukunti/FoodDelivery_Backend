using FoodDelivery.Application.DTOs.Delivery;
using FoodDelivery.Application.DTOs.Order;
using FoodDelivery.Application.Interfaces.Repositories;
using FoodDelivery.Application.Services;
using FoodDelivery.Domain.Entities;
using FoodDelivery.Domain.Enums;
using FoodDelivery.Domain.Exceptions;
using Moq;
using NUnit.Framework;

namespace FoodDelivery.Tests;

public class OrderServiceTest
{
    private Mock<IOrderRepository> _orderRepositoryMock = null!;
    private Mock<ICartRepository> _cartRepositoryMock = null!;
    private Mock<IRestaurantRepository> _restaurantRepositoryMock = null!;
    private Mock<IDeliveryAssignmentRepository> _deliveryAssignmentRepositoryMock = null!;

    [SetUp]
    public void SetUp()
    {
        _orderRepositoryMock = new Mock<IOrderRepository>();
        _cartRepositoryMock = new Mock<ICartRepository>();
        _restaurantRepositoryMock = new Mock<IRestaurantRepository>();
        _deliveryAssignmentRepositoryMock = new Mock<IDeliveryAssignmentRepository>();
    }

    [Test]
    public async Task CreateOrderAsync_ShouldCreateOrder_WhenRequestIsValid()
    {
        var userId = Guid.NewGuid();
        var addressId = Guid.NewGuid();
        var restaurantId = Guid.NewGuid();
        var menuItemId = Guid.NewGuid();
    
        var menuItem = new MenuItem
        {
            MenuItemId = menuItemId,
            RestaurantId = restaurantId,
            Name = "Chicken Biryani",
            Price = 300m,
            IsAvailable = true
        };
    
        var cartItem = new CartItem
        {
            CartItemId = Guid.NewGuid(),
            CartId = Guid.NewGuid(),
            MenuItemId = menuItemId,
            Quantity = 2,
            MenuItem = menuItem
        };
    
        var cart = new Cart
        {
            CartId = Guid.NewGuid(),
            UserId = userId,
            RestaurantId = restaurantId,
            CartItems = new List<CartItem>
            {
                cartItem
            }
        };
    
        var address = new Address
        {
            AddressId = addressId,
            UserId = userId,
            AddressLine1 = "123 Main Street",
            City = "Hyderabad",
            State = "Telangana",
            PostalCode = "500001"
        };
    
        var request = new CreateOrderRequest
        {
            AddressId = addressId,
            PaymentMethod = PaymentMethod.CashOnDelivery
        };
        
        _cartRepositoryMock.Setup(
            x=>x.GetByUserIdAsync(userId,It.IsAny<CancellationToken>()))
            .ReturnsAsync(cart);
        _orderRepositoryMock.Setup(
            x=>x.GetAddressByIdAsync(addressId,It.IsAny<CancellationToken>()))
            .ReturnsAsync(address);

        var service = new OrderService(_orderRepositoryMock.Object,_cartRepositoryMock.Object,_restaurantRepositoryMock.Object,_deliveryAssignmentRepositoryMock.Object);

        //act
        var result = await service.CreateOrderAsync(userId,request);

        //assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result.UserId, Is.EqualTo(userId));
        Assert.That(result.RestaurantId, Is.EqualTo(restaurantId));
        Assert.That(result.AddressId, Is.EqualTo(addressId));
        Assert.That(result.OrderStatus, Is.EqualTo(OrderStatus.Placed));
        Assert.That(result.PaymentStatus, Is.EqualTo(PaymentStatus.Pending));
        Assert.That(result.TotalAmount, Is.EqualTo(600m));

        Assert.That(result.OrderItems, Has.Count.EqualTo(1));
        Assert.That(result.OrderItems[0].ItemName, Is.EqualTo("Chicken Biryani"));
        Assert.That(result.OrderItems[0].Quantity, Is.EqualTo(2));
        Assert.That(result.OrderItems[0].UnitPrice, Is.EqualTo(300m));
        Assert.That(result.OrderItems[0].LineTotal, Is.EqualTo(600m));
        _orderRepositoryMock.Verify(
        x => x.AddAsync(
            It.IsAny<Order>(),
            It.IsAny<CancellationToken>()),
        Times.Once);

        _orderRepositoryMock.Verify(
            x => x.SaveChangesAsync(
                It.IsAny<CancellationToken>()),
            Times.Once);

        _cartRepositoryMock.Verify(
            x => x.DeleteCartItem(
                It.IsAny<CartItem>()),
            Times.Once);

        _cartRepositoryMock.Verify(
            x => x.DeleteCart(cart),
            Times.Once);

        _cartRepositoryMock.Verify(
            x => x.SaveChangesAsync(
                It.IsAny<CancellationToken>()),
            Times.Once);
    }
    
    [Test]
    public async Task CreateOrderAsync_ShouldThrowUnauthorizedAccessException_WhenAddressBelongsToAnotherUser()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var anotherUserId = Guid.NewGuid();
        var addressId = Guid.NewGuid();
    
        var request = new CreateOrderRequest
        {
            AddressId = addressId,
            PaymentMethod = PaymentMethod.CashOnDelivery
        };
    
        var menuItem = new MenuItem
        {
            MenuItemId = Guid.NewGuid(),
            RestaurantId = Guid.NewGuid(),
            Name = "Chicken Biryani",
            Price = 300m,
            IsAvailable = true
        };
    
        var cartItem = new CartItem
        {
            CartItemId = Guid.NewGuid(),
            CartId = Guid.NewGuid(),
            MenuItemId = menuItem.MenuItemId,
            Quantity = 1,
            MenuItem = menuItem
        };
    
        var cart = new Cart
        {
            CartId = Guid.NewGuid(),
            UserId = userId,
            RestaurantId = menuItem.RestaurantId,
            CartItems = new List<CartItem>
            {
                cartItem
            }
        };
    
        var address = new Address
        {
            AddressId = addressId,
            UserId = anotherUserId,
            AddressLine1 = "123 Main Street",
            City = "Hyderabad",
            State = "Telangana",
            PostalCode = "500001"
        };
    
        _cartRepositoryMock
            .Setup(x => x.GetByUserIdAsync(
                userId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(cart);
    
        _orderRepositoryMock
            .Setup(x => x.GetAddressByIdAsync(
                addressId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(address);
    
        var service = new OrderService(
            _orderRepositoryMock.Object,
            _cartRepositoryMock.Object,
            _restaurantRepositoryMock.Object,
            _deliveryAssignmentRepositoryMock.Object);

        // Act + Assert
        var exception = Assert.ThrowsAsync<UnauthorizedAccessException>(
            (Func<Task>)(() => service.CreateOrderAsync(userId, request)));

        Assert.That(
            exception!.Message,
            Is.EqualTo("Address does not belong to the current customer."));
    }

    [Test]
    public void CreateOrderAsync_ShouldThrowMenuItemUnavailableException_WhenItemIsNotAvailable()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var addressId = Guid.NewGuid();
        var restaurantId = Guid.NewGuid();
        var menuItemId = Guid.NewGuid();

        var menuItem = new MenuItem
        {
            MenuItemId = menuItemId,
            RestaurantId = restaurantId,
            Name = "Mutton Biryani",
            Price = 450m,
            IsAvailable = false
        };

        var cart = new Cart
        {
            CartId = Guid.NewGuid(),
            UserId = userId,
            RestaurantId = restaurantId,
            CartItems = new List<CartItem>
            {
                new CartItem
                {
                    CartItemId = Guid.NewGuid(),
                    MenuItemId = menuItemId,
                    Quantity = 1,
                    MenuItem = menuItem
                }
            }
        };

        var address = new Address
        {
            AddressId = addressId,
            UserId = userId
        };

        _cartRepositoryMock
            .Setup(x => x.GetByUserIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(cart);
        _orderRepositoryMock
            .Setup(x => x.GetAddressByIdAsync(addressId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(address);

        var service = new OrderService(
            _orderRepositoryMock.Object,
            _cartRepositoryMock.Object,
            _restaurantRepositoryMock.Object,
            _deliveryAssignmentRepositoryMock.Object);

        // Act + Assert
        var ex = Assert.ThrowsAsync<MenuItemUnavailableException>(
            (Func<Task>)(() => service.CreateOrderAsync(userId, new CreateOrderRequest { AddressId = addressId })));

        Assert.That(ex!.Message, Is.EqualTo("Menu item 'Mutton Biryani' is currently unavailable."));
    }

    [Test]
    public void ClaimDeliveryAsync_ShouldThrowOrderAlreadyClaimedException_WhenOrderIsAlreadyAssigned()
    {
        // Arrange
        var orderId = Guid.NewGuid();
        var deliveryAgentId = Guid.NewGuid();

        var order = new Order
        {
            OrderId = orderId,
            OrderStatus = OrderStatus.ReadyForPickup
        };

        _orderRepositoryMock
            .Setup(x => x.GetByIdAsync(orderId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(order);

        _deliveryAssignmentRepositoryMock
            .Setup(x => x.IsOrderAssignedAsync(orderId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var service = new OrderService(
            _orderRepositoryMock.Object,
            _cartRepositoryMock.Object,
            _restaurantRepositoryMock.Object,
            _deliveryAssignmentRepositoryMock.Object);

        // Act + Assert
        Assert.ThrowsAsync<OrderAlreadyClaimedException>(
            (Func<Task>)(() => service.ClaimDeliveryAsync(orderId, deliveryAgentId)));
    }

    [Test]
    public void UpdateOrderStatusAsync_ShouldThrowInvalidOrderStatusTransitionException_WhenCustomerCancelsNonPlacedOrder()
    {
        // Arrange
        var orderId = Guid.NewGuid();
        var userId = Guid.NewGuid();

        var order = new Order
        {
            OrderId = orderId,
            UserId = userId,
            OrderStatus = OrderStatus.Preparing
        };

        _orderRepositoryMock
            .Setup(x => x.GetByIdAsync(orderId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(order);

        var service = new OrderService(
            _orderRepositoryMock.Object,
            _cartRepositoryMock.Object,
            _restaurantRepositoryMock.Object,
            _deliveryAssignmentRepositoryMock.Object);

        // Act + Assert
        var ex = Assert.ThrowsAsync<InvalidOrderStatusTransitionException>(
            (Func<Task>)(() => service.UpdateOrderStatusAsync(
                orderId,
                userId,
                "Customer",
                new UpdateOrderStatusRequest { Status = OrderStatus.Cancelled })));

        Assert.That(ex!.Message, Is.EqualTo("Orders can only be cancelled while in 'Placed' status."));
    }

    [Test]
    public void UpdateDeliveryStatusAsync_ShouldThrowInvalidOperationException_WhenPickingUpBeforeAcceptance()
    {
        // Arrange
        var orderId = Guid.NewGuid();
        var deliveryAgentId = Guid.NewGuid();
    
        var assignment = new DeliveryAssignment
        {
            DeliveryAssignmentId = Guid.NewGuid(),
            OrderId = orderId,
            DeliveryAgentId = deliveryAgentId,
            Status = DeliveryStatus.Assigned,
            AssignedAt = DateTime.UtcNow
        };
    
        var order = new Order
        {
            OrderId = orderId,
            UserId = Guid.NewGuid(),
            RestaurantId = Guid.NewGuid(),
            AddressId = Guid.NewGuid(),
            OrderStatus = OrderStatus.ReadyForPickup,
            PaymentStatus = PaymentStatus.Pending,
            TotalAmount = 600m,
            OrderedAt = DateTime.UtcNow,
            DeliveryAssignment = assignment
        };
    
        var request =
            new UpdateDeliveryStatusRequest
            {
                Status = DeliveryStatus.PickedUp
            };
    
        _deliveryAssignmentRepositoryMock
            .Setup(x => x.GetByOrderIdAsync(
                orderId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(assignment);
    
        _orderRepositoryMock
            .Setup(x => x.GetByIdAsync(
                orderId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(order);
    
        var service = new OrderService(
            _orderRepositoryMock.Object,
            _cartRepositoryMock.Object,
            _restaurantRepositoryMock.Object,
            _deliveryAssignmentRepositoryMock.Object);
    
        // Act + Assert
        var exception = Assert.ThrowsAsync<InvalidOperationException>(
            (Func<Task>)(() => service.UpdateDeliveryStatusAsync(
                orderId,
                deliveryAgentId,
                request)));
    
        Assert.That(
            exception!.Message,
            Is.EqualTo(
                "Order can only be picked up when delivery is in 'Accepted' status."));
    }
}