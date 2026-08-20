using FoodDelivery.Application.DTOs.MenuItem;
using FoodDelivery.Application.Interfaces.Repositories;
using FoodDelivery.Application.Services;
using FoodDelivery.Domain.Entities;
using Moq;
using NUnit.Framework;

namespace FoodDelivery.Tests;

public class MenuItemServiceTest
{
    private Mock<IMenuItemRepository> _menuItemRepositoryMock = null!;
    private Mock<ICategoryRepository> _categoryRepositoryMock = null!;

    [SetUp]
    public void SetUp()
    {
        _menuItemRepositoryMock = new Mock<IMenuItemRepository>();
        _categoryRepositoryMock = new Mock<ICategoryRepository>();
    }

    [Test]
    public async Task CreateMenuItemAsync_ShouldCreateMenuItem_WhenRequestIsValid()
    {
        // Arrange
        var categoryId = Guid.NewGuid();
        var restaurantId = Guid.NewGuid();

        var category = new Category
        {
            CategoryId = categoryId,
            RestaurantId = restaurantId,
            Name = "Main Course"
        };

        var request = new MenuItemRequest
        {
            Name = "Paneer Tikka Masala",
            Description = "Creamy cottage cheese cubes in spiced gravy",
            Price = 280m,
            IsAvailable = true,
            PreparationTime = 25
        };

        _categoryRepositoryMock
            .Setup(x => x.GetByIdAsync(categoryId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(category);

        _menuItemRepositoryMock
            .Setup(x => x.ExistsByNameAsync(categoryId, request.Name, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var service = new MenuItemService(
            _menuItemRepositoryMock.Object,
            _categoryRepositoryMock.Object);

        // Act
        var result = await service.CreateMenuItemAsync(categoryId, request);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result.Name, Is.EqualTo("Paneer Tikka Masala"));
        Assert.That(result.Price, Is.EqualTo(280m));
        Assert.That(result.CategoryId, Is.EqualTo(categoryId));
        Assert.That(result.RestaurantId, Is.EqualTo(restaurantId));
        Assert.That(result.IsAvailable, Is.True);
        Assert.That(result.PreparationTime, Is.EqualTo(25));

        _menuItemRepositoryMock.Verify(
            x => x.AddAsync(It.IsAny<MenuItem>(), It.IsAny<CancellationToken>()),
            Times.Once);

        _menuItemRepositoryMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public void CreateMenuItemAsync_ShouldThrowKeyNotFoundException_WhenCategoryDoesNotExist()
    {
        // Arrange
        var categoryId = Guid.NewGuid();
        var request = new MenuItemRequest
        {
            Name = "Paneer Tikka Masala",
            Price = 280m
        };

        _categoryRepositoryMock
            .Setup(x => x.GetByIdAsync(categoryId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Category?)null);

        var service = new MenuItemService(
            _menuItemRepositoryMock.Object,
            _categoryRepositoryMock.Object);

        // Act + Assert
        var ex = Assert.ThrowsAsync<KeyNotFoundException>(
            (Func<Task>)(() => service.CreateMenuItemAsync(categoryId, request)));

        Assert.That(ex!.Message, Is.EqualTo($"Category with ID '{categoryId}' was not found."));
    }

    [Test]
    public void CreateMenuItemAsync_ShouldThrowInvalidOperationException_WhenItemWithSameNameExists()
    {
        // Arrange
        var categoryId = Guid.NewGuid();
        var category = new Category
        {
            CategoryId = categoryId,
            RestaurantId = Guid.NewGuid(),
            Name = "Main Course"
        };

        var request = new MenuItemRequest
        {
            Name = "Paneer Tikka Masala",
            Price = 280m
        };

        _categoryRepositoryMock
            .Setup(x => x.GetByIdAsync(categoryId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(category);

        _menuItemRepositoryMock
            .Setup(x => x.ExistsByNameAsync(categoryId, request.Name, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var service = new MenuItemService(
            _menuItemRepositoryMock.Object,
            _categoryRepositoryMock.Object);

        // Act + Assert
        var ex = Assert.ThrowsAsync<InvalidOperationException>(
            (Func<Task>)(() => service.CreateMenuItemAsync(categoryId, request)));

        Assert.That(ex!.Message, Is.EqualTo($"A menu item with name '{request.Name}' already exists in this category."));
    }
}
