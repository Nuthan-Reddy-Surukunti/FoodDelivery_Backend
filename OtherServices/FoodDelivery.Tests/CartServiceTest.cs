using FoodDelivery.Application.DTOs.Cart;
using FoodDelivery.Application.Interfaces.Repositories;
using FoodDelivery.Application.Services;
using FoodDelivery.Domain.Entities;
using FoodDelivery.Domain.Exceptions;
using Moq;
using NUnit.Framework;

namespace FoodDelivery.Tests;

public class CartServiceTest
{
    private Mock<ICartRepository> _cartRepositoryMock = null!;
    private Mock<IMenuItemRepository> _menuItemRepositoryMock = null!;

    [SetUp]
    public void SetUp()
    {
        _cartRepositoryMock = new Mock<ICartRepository>();
        _menuItemRepositoryMock = new Mock<IMenuItemRepository>();
    }

    [Test]
    public async Task AddItemAsync_ShouldAddItemToCart_WhenCartAndItemAreValid()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var restaurantId = Guid.NewGuid();
        var menuItemId = Guid.NewGuid();

        var menuItem = new MenuItem
        {
            MenuItemId = menuItemId,
            RestaurantId = restaurantId,
            Name = "Paneer Butter Masala",
            Price = 250m,
            IsAvailable = true
        };

        var request = new AddCartItemRequest
        {
            MenuItemId = menuItemId,
            Quantity = 2
        };

        var savedCart = new Cart
        {
            CartId = Guid.NewGuid(),
            UserId = userId,
            RestaurantId = restaurantId,
            CreatedAt = DateTime.UtcNow,
            CartItems = new List<CartItem>
            {
                new CartItem
                {
                    CartItemId = Guid.NewGuid(),
                    MenuItemId = menuItemId,
                    Quantity = 2,
                    MenuItem = menuItem
                }
            }
        };

        _menuItemRepositoryMock
            .Setup(x => x.GetByIdAsync(menuItemId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(menuItem);

        // Initially cart does not exist
        _cartRepositoryMock
            .SetupSequence(x => x.GetByUserIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Cart?)null)
            .ReturnsAsync(savedCart);

        var service = new CartService(_cartRepositoryMock.Object, _menuItemRepositoryMock.Object);

        // Act
        var result = await service.AddItemAsync(userId, request);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result.UserId, Is.EqualTo(userId));
        Assert.That(result.RestaurantId, Is.EqualTo(restaurantId));
        Assert.That(result.TotalAmount, Is.EqualTo(500m));

        var items = result.Items.ToList();
        Assert.That(items, Has.Count.EqualTo(1));
        Assert.That(items[0].MenuItemName, Is.EqualTo("Paneer Butter Masala"));
        Assert.That(items[0].Quantity, Is.EqualTo(2));
        Assert.That(items[0].UnitPrice, Is.EqualTo(250m));
        Assert.That(items[0].SubTotal, Is.EqualTo(500m));

        _cartRepositoryMock.Verify(
            x => x.AddCartAsync(It.IsAny<Cart>(), It.IsAny<CancellationToken>()),
            Times.Once);

        _cartRepositoryMock.Verify(
            x => x.AddCartItemAsync(It.IsAny<CartItem>(), It.IsAny<CancellationToken>()),
            Times.Once);

        _cartRepositoryMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public void AddItemAsync_ShouldThrowMixedRestaurantCartException_WhenItemIsFromDifferentRestaurant()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var existingRestaurantId = Guid.NewGuid();
        var differentRestaurantId = Guid.NewGuid();
        var newItemId = Guid.NewGuid();

        var existingCart = new Cart
        {
            CartId = Guid.NewGuid(),
            UserId = userId,
            RestaurantId = existingRestaurantId,
            CartItems = new List<CartItem>
            {
                new CartItem
                {
                    CartItemId = Guid.NewGuid(),
                    MenuItemId = Guid.NewGuid(),
                    Quantity = 1
                }
            }
        };

        var newItemFromOtherRestaurant = new MenuItem
        {
            MenuItemId = newItemId,
            RestaurantId = differentRestaurantId,
            Name = "Veg Burger",
            Price = 120m,
            IsAvailable = true
        };

        var request = new AddCartItemRequest
        {
            MenuItemId = newItemId,
            Quantity = 1
        };

        _menuItemRepositoryMock
            .Setup(x => x.GetByIdAsync(newItemId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(newItemFromOtherRestaurant);

        _cartRepositoryMock
            .Setup(x => x.GetByUserIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingCart);

        var service = new CartService(_cartRepositoryMock.Object, _menuItemRepositoryMock.Object);

        // Act + Assert
        var ex = Assert.ThrowsAsync<MixedRestaurantCartException>(
            (Func<Task>)(() => service.AddItemAsync(userId, request)));

        Assert.That(ex!.Message, Is.EqualTo("Cannot add items from a different restaurant. Please clear your current cart first."));
    }

    [Test]
    public void UpdateQuantityAsync_ShouldThrowUnauthorizedAccessException_WhenCartBelongsToAnotherUser()
    {
        // Arrange
        var currentUserId = Guid.NewGuid();
        var otherUserId = Guid.NewGuid();
        var cartItemId = Guid.NewGuid();

        var cart = new Cart
        {
            CartId = Guid.NewGuid(),
            UserId = otherUserId
        };

        var cartItem = new CartItem
        {
            CartItemId = cartItemId,
            CartId = cart.CartId,
            Cart = cart,
            Quantity = 1
        };

        var request = new UpdateCartItemRequest
        {
            Quantity = 3
        };

        _cartRepositoryMock
            .Setup(x => x.GetCartItemAsync(cartItemId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(cartItem);

        var service = new CartService(_cartRepositoryMock.Object, _menuItemRepositoryMock.Object);

        // Act + Assert
        var ex = Assert.ThrowsAsync<UnauthorizedAccessException>(
            (Func<Task>)(() => service.UpdateQuantityAsync(currentUserId, cartItemId, request)));

        Assert.That(ex!.Message, Is.EqualTo("You do not have permission to modify this cart item."));
    }
}
