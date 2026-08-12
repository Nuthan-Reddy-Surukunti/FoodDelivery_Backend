using FoodDelivery.Application.DTOs.MenuItem;

namespace FoodDelivery.Application.Interfaces.Services;

public interface IMenuItemService
{
    Task<MenuItemResponse> CreateMenuItemAsync(
        Guid categoryId,
        MenuItemRequest request,
        CancellationToken cancellationToken = default);

    Task<MenuItemResponse?> GetMenuItemByIdAsync(
        Guid menuItemId,
        CancellationToken cancellationToken = default);

    Task<IEnumerable<MenuItemResponse>> GetMenuItemsByCategoryAsync(
        Guid categoryId,
        CancellationToken cancellationToken = default);

    Task<MenuItemResponse> UpdateMenuItemAsync(
        Guid menuItemId,
        Guid categoryId,
        MenuItemRequest request,
        CancellationToken cancellationToken = default);

    Task DeleteMenuItemAsync(
        Guid menuItemId,
        Guid categoryId,
        CancellationToken cancellationToken = default);
}
