using FoodDelivery.Application.DTOs.MenuItem;
using FoodDelivery.Application.Interfaces.Repositories;
using FoodDelivery.Application.Interfaces.Services;
using FoodDelivery.Domain.Entities;

namespace FoodDelivery.Application.Services;

public class MenuItemService : IMenuItemService
{
    private readonly IMenuItemRepository _menuItemRepository;
    private readonly ICategoryRepository _categoryRepository;

    public MenuItemService(
        IMenuItemRepository menuItemRepository,
        ICategoryRepository categoryRepository)
    {
        _menuItemRepository = menuItemRepository ?? throw new ArgumentNullException(nameof(menuItemRepository));
        _categoryRepository = categoryRepository ?? throw new ArgumentNullException(nameof(categoryRepository));
    }

    public async Task<MenuItemResponse> CreateMenuItemAsync(
        Guid categoryId,
        MenuItemRequest request,
        CancellationToken cancellationToken = default)
    {
        var category = await _categoryRepository.GetByIdAsync(categoryId, cancellationToken);
        if (category == null)
        {
            throw new KeyNotFoundException($"Category with ID '{categoryId}' was not found.");
        }

        var isDuplicate = await _menuItemRepository.ExistsByNameAsync(
            categoryId,
            request.Name,
            cancellationToken: cancellationToken);

        if (isDuplicate)
        {
            throw new InvalidOperationException($"A menu item with name '{request.Name}' already exists in this category.");
        }

        var menuItem = new MenuItem
        {
            MenuItemId = Guid.NewGuid(),
            RestaurantId = category.RestaurantId,
            CategoryId = categoryId,
            Name = request.Name,
            Description = request.Description,
            Price = request.Price,
            IsAvailable = request.IsAvailable,
            PreparationTime = request.PreparationTime,
            CreatedAt = DateTime.UtcNow
        };

        await _menuItemRepository.AddAsync(menuItem, cancellationToken);
        await _menuItemRepository.SaveChangesAsync(cancellationToken);

        return MapToMenuItemResponse(menuItem);
    }

    public async Task<MenuItemResponse?> GetMenuItemByIdAsync(
        Guid menuItemId,
        CancellationToken cancellationToken = default)
    {
        var menuItem = await _menuItemRepository.GetByIdAsync(menuItemId, cancellationToken);
        if (menuItem == null)
        {
            return null;
        }

        return MapToMenuItemResponse(menuItem);
    }

    public async Task<IEnumerable<MenuItemResponse>> GetMenuItemsByCategoryAsync(
        Guid categoryId,
        CancellationToken cancellationToken = default)
    {
        var categoryExists = await _categoryRepository.ExistsAsync(categoryId, cancellationToken);
        if (!categoryExists)
        {
            throw new KeyNotFoundException($"Category with ID '{categoryId}' was not found.");
        }

        var items = await _menuItemRepository.GetByCategoryIdAsync(categoryId, cancellationToken);
        return items.Select(MapToMenuItemResponse);
    }

    public async Task<MenuItemResponse> UpdateMenuItemAsync(
        Guid menuItemId,
        Guid categoryId,
        MenuItemRequest request,
        CancellationToken cancellationToken = default)
    {
        var menuItem = await _menuItemRepository.GetByIdAsync(menuItemId, cancellationToken);
        if (menuItem == null)
        {
            throw new KeyNotFoundException($"Menu item with ID '{menuItemId}' was not found.");
        }

        var targetCategoryId = categoryId != Guid.Empty ? categoryId : menuItem.CategoryId;

        if (menuItem.CategoryId != targetCategoryId)
        {
            throw new InvalidOperationException($"Menu item with ID '{menuItemId}' does not belong to category '{targetCategoryId}'.");
        }

        var categoryExists = await _categoryRepository.ExistsAsync(targetCategoryId, cancellationToken);
        if (!categoryExists)
        {
            throw new KeyNotFoundException($"Category with ID '{targetCategoryId}' was not found.");
        }

        var isDuplicate = await _menuItemRepository.ExistsByNameAsync(
            targetCategoryId,
            request.Name,
            excludeMenuItemId: menuItemId,
            cancellationToken: cancellationToken);

        if (isDuplicate)
        {
            throw new InvalidOperationException($"A menu item with name '{request.Name}' already exists in this category.");
        }

        menuItem.Name = request.Name;
        menuItem.Description = request.Description;
        menuItem.Price = request.Price;
        menuItem.IsAvailable = request.IsAvailable;
        menuItem.PreparationTime = request.PreparationTime;

        _menuItemRepository.Update(menuItem);
        await _menuItemRepository.SaveChangesAsync(cancellationToken);

        return MapToMenuItemResponse(menuItem);
    }

    public async Task DeleteMenuItemAsync(
        Guid menuItemId,
        Guid categoryId,
        CancellationToken cancellationToken = default)
    {
        var menuItem = await _menuItemRepository.GetByIdAsync(menuItemId, cancellationToken);
        if (menuItem == null)
        {
            throw new KeyNotFoundException($"Menu item with ID '{menuItemId}' was not found.");
        }

        if (categoryId != Guid.Empty && menuItem.CategoryId != categoryId)
        {
            throw new InvalidOperationException($"Menu item with ID '{menuItemId}' does not belong to category '{categoryId}'.");
        }

        _menuItemRepository.Delete(menuItem);
        await _menuItemRepository.SaveChangesAsync(cancellationToken);
    }

    private static MenuItemResponse MapToMenuItemResponse(MenuItem menuItem)
    {
        return new MenuItemResponse
        {
            MenuItemId = menuItem.MenuItemId,
            RestaurantId = menuItem.RestaurantId,
            CategoryId = menuItem.CategoryId,
            Name = menuItem.Name,
            Description = menuItem.Description,
            Price = menuItem.Price,
            IsAvailable = menuItem.IsAvailable,
            PreparationTime = menuItem.PreparationTime,
            CreatedAt = menuItem.CreatedAt
        };
    }
}
