using FoodDelivery.Application.DTOs.Category;
using FoodDelivery.Application.Interfaces.Repositories;
using FoodDelivery.Application.Interfaces.Services;
using FoodDelivery.Domain.Entities;

namespace FoodDelivery.Application.Services;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categoryRepository;
    private readonly IRestaurantRepository _restaurantRepository;

    public CategoryService(
        ICategoryRepository categoryRepository,
        IRestaurantRepository restaurantRepository)
    {
        _categoryRepository = categoryRepository ?? throw new ArgumentNullException(nameof(categoryRepository));
        _restaurantRepository = restaurantRepository ?? throw new ArgumentNullException(nameof(restaurantRepository));
    }

    public async Task<CategoryResponse> CreateCategoryAsync(
        Guid restaurantId,
        CategoryRequest request,
        CancellationToken cancellationToken = default)
    {
        var restaurant = await _restaurantRepository.GetByIdAsync(restaurantId, cancellationToken);
        if (restaurant == null)
        {
            throw new KeyNotFoundException($"Restaurant with ID '{restaurantId}' was not found.");
        }

        if (!restaurant.IsApproved)
        {
            throw new InvalidOperationException($"Restaurant with ID '{restaurantId}' is not approved.");
        }

        var isDuplicate = await _categoryRepository.ExistsByNameAsync(
            restaurantId,
            request.Name,
            cancellationToken: cancellationToken);

        if (isDuplicate)
        {
            throw new InvalidOperationException($"A category with name '{request.Name}' already exists in this restaurant.");
        }

        var category = new Category
        {
            CategoryId = Guid.NewGuid(),
            RestaurantId = restaurantId,
            Name = request.Name,
            IsActive = request.IsActive,
            CreatedAt = DateTime.UtcNow
        };

        await _categoryRepository.AddAsync(category, cancellationToken);
        await _categoryRepository.SaveChangesAsync(cancellationToken);

        return MapToCategoryResponse(category);
    }

    public async Task<CategoryResponse?> GetCategoryByIdAsync(
        Guid categoryId,
        CancellationToken cancellationToken = default)
    {
        var category = await _categoryRepository.GetByIdAsync(categoryId, cancellationToken);
        if (category == null)
        {
            return null;
        }

        return MapToCategoryResponse(category);
    }

    public async Task<IEnumerable<CategoryResponse>> GetCategoriesByRestaurantAsync(
        Guid restaurantId,
        CancellationToken cancellationToken = default)
    {
        var restaurantExists = await _restaurantRepository.ExistsAsync(restaurantId, cancellationToken);
        if (!restaurantExists)
        {
            throw new KeyNotFoundException($"Restaurant with ID '{restaurantId}' was not found.");
        }

        var categories = await _categoryRepository.GetByRestaurantIdAsync(restaurantId, cancellationToken);
        return categories.Select(MapToCategoryResponse);
    }

    public async Task<CategoryResponse> UpdateCategoryAsync(
        Guid categoryId,
        Guid restaurantId,
        CategoryRequest request,
        CancellationToken cancellationToken = default)
    {
        var category = await _categoryRepository.GetByIdAsync(categoryId, cancellationToken);
        if (category == null)
        {
            throw new KeyNotFoundException($"Category with ID '{categoryId}' was not found.");
        }

        var targetRestaurantId = restaurantId != Guid.Empty ? restaurantId : category.RestaurantId;

        if (category.RestaurantId != targetRestaurantId)
        {
            throw new InvalidOperationException($"Category with ID '{categoryId}' does not belong to restaurant '{targetRestaurantId}'.");
        }

        var restaurantExists = await _restaurantRepository.ExistsAsync(targetRestaurantId, cancellationToken);
        if (!restaurantExists)
        {
            throw new KeyNotFoundException($"Restaurant with ID '{targetRestaurantId}' was not found.");
        }

        var isDuplicate = await _categoryRepository.ExistsByNameAsync(
            targetRestaurantId,
            request.Name,
            excludeCategoryId: categoryId,
            cancellationToken: cancellationToken);

        if (isDuplicate)
        {
            throw new InvalidOperationException($"A category with name '{request.Name}' already exists in this restaurant.");
        }

        category.Name = request.Name;
        category.IsActive = request.IsActive;

        _categoryRepository.Update(category);
        await _categoryRepository.SaveChangesAsync(cancellationToken);

        return MapToCategoryResponse(category);
    }

    public async Task DeleteCategoryAsync(
        Guid categoryId,
        Guid restaurantId,
        CancellationToken cancellationToken = default)
    {
        var category = await _categoryRepository.GetByIdAsync(categoryId, cancellationToken);
        if (category == null)
        {
            throw new KeyNotFoundException($"Category with ID '{categoryId}' was not found.");
        }

        if (restaurantId != Guid.Empty && category.RestaurantId != restaurantId)
        {
            throw new InvalidOperationException($"Category with ID '{categoryId}' does not belong to restaurant '{restaurantId}'.");
        }

        _categoryRepository.Delete(category);
        await _categoryRepository.SaveChangesAsync(cancellationToken);
    }

    private static CategoryResponse MapToCategoryResponse(Category category)
    {
        return new CategoryResponse
        {
            CategoryId = category.CategoryId,
            RestaurantId = category.RestaurantId,
            Name = category.Name,
            IsActive = category.IsActive,
            CreatedAt = category.CreatedAt
        };
    }
}