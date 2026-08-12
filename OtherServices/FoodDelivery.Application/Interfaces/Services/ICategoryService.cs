using FoodDelivery.Application.DTOs.Category;

namespace FoodDelivery.Application.Interfaces.Services;

public interface ICategoryService
{
    Task<CategoryResponse> CreateCategoryAsync(
        Guid restaurantId,
        CategoryRequest request,
        CancellationToken cancellationToken = default);

    Task<CategoryResponse?> GetCategoryByIdAsync(
        Guid categoryId,
        CancellationToken cancellationToken = default);

    Task<IEnumerable<CategoryResponse>> GetCategoriesByRestaurantAsync(
        Guid restaurantId,
        CancellationToken cancellationToken = default);

    Task<CategoryResponse> UpdateCategoryAsync(
        Guid categoryId,
        Guid restaurantId,
        CategoryRequest request,
        CancellationToken cancellationToken = default);

    Task DeleteCategoryAsync(
        Guid categoryId,
        Guid restaurantId,
        CancellationToken cancellationToken = default);
}