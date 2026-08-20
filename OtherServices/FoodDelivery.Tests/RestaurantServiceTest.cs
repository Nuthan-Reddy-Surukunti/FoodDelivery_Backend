using FoodDelivery.Application.DTOs.Restaurant;
using FoodDelivery.Application.Interfaces.Repositories;
using FoodDelivery.Application.Services;
using FoodDelivery.Domain.Entities;
using Moq;
using NUnit.Framework;

namespace FoodDelivery.Tests;

public class RestaurantServiceTest
{
    private Mock<IRestaurantRepository> _restaurantRepositoryMock = null!;

    [SetUp]
    public void SetUp()
    {
        _restaurantRepositoryMock = new Mock<IRestaurantRepository>();
    }

    [Test]
    public async Task CreateRestaurantAsync_ShouldCreateRestaurant_WhenRequestIsValid()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var request = new CreateRestaurantRequest
        {
            Name = "Spice Garden",
            Description = "Authentic Indian Cuisine",
            PhoneNumber = "9876543210",
            Address = "Road No 36, Jubilee Hills",
            City = "Hyderabad",
            CuisineType = "Indian",
            OpeningTime = new TimeOnly(11, 0),
            ClosingTime = new TimeOnly(23, 0)
        };

        _restaurantRepositoryMock
            .Setup(x => x.GetByOwnerIdAsync(ownerId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Restaurant?)null);

        var service = new RestaurantService(_restaurantRepositoryMock.Object);

        // Act
        var result = await service.CreateRestaurantAsync(ownerId, request);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result.Name, Is.EqualTo("Spice Garden"));
        Assert.That(result.CuisineType, Is.EqualTo("Indian"));
        Assert.That(result.City, Is.EqualTo("Hyderabad"));
        Assert.That(result.IsApproved, Is.False);
        Assert.That(result.IsOpen, Is.False);

        _restaurantRepositoryMock.Verify(
            x => x.AddAsync(It.IsAny<Restaurant>(), It.IsAny<CancellationToken>()),
            Times.Once);

        _restaurantRepositoryMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public void CreateRestaurantAsync_ShouldThrowInvalidOperationException_WhenOwnerAlreadyHasRestaurant()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var existingRestaurant = new Restaurant
        {
            RestaurantId = Guid.NewGuid(),
            OwnerId = ownerId,
            Name = "Existing Restaurant"
        };

        var request = new CreateRestaurantRequest
        {
            Name = "Second Restaurant",
            City = "Hyderabad",
            PhoneNumber = "9876543211",
            Address = "Road No 1, Banjara Hills",
            CuisineType = "Indian",
            OpeningTime = new TimeOnly(10, 0),
            ClosingTime = new TimeOnly(22, 0)
        };

        _restaurantRepositoryMock
            .Setup(x => x.GetByOwnerIdAsync(ownerId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingRestaurant);

        var service = new RestaurantService(_restaurantRepositoryMock.Object);

        // Act + Assert
        var ex = Assert.ThrowsAsync<InvalidOperationException>(
            (Func<Task>)(() => service.CreateRestaurantAsync(ownerId, request)));

        Assert.That(ex!.Message, Is.EqualTo($"Owner with ID '{ownerId}' already owns a restaurant."));
    }

    [Test]
    public void UpdateRestaurantAsync_ShouldThrowUnauthorizedAccessException_WhenUserIsNotOwner()
    {
        // Arrange
        var restaurantId = Guid.NewGuid();
        var actualOwnerId = Guid.NewGuid();
        var unauthorizedUserId = Guid.NewGuid();

        var restaurant = new Restaurant
        {
            RestaurantId = restaurantId,
            OwnerId = actualOwnerId,
            Name = "Spice Garden"
        };

        var request = new UpdateRestaurantRequest
        {
            Name = "Updated Spice Garden",
            PhoneNumber = "9876543210",
            Address = "Road No 36, Jubilee Hills",
            City = "Hyderabad",
            CuisineType = "Indian",
            OpeningTime = new TimeOnly(11, 0),
            ClosingTime = new TimeOnly(23, 0),
            IsOpen = true
        };

        _restaurantRepositoryMock
            .Setup(x => x.GetByIdAsync(restaurantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(restaurant);

        var service = new RestaurantService(_restaurantRepositoryMock.Object);

        // Act + Assert
        var ex = Assert.ThrowsAsync<UnauthorizedAccessException>(
            (Func<Task>)(() => service.UpdateRestaurantAsync(restaurantId, unauthorizedUserId, request)));

        Assert.That(ex!.Message, Is.EqualTo($"Owner with ID '{unauthorizedUserId}' is not authorized to update restaurant '{restaurantId}'."));
    }
}
