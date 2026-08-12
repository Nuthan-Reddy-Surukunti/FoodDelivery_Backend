using FoodDelivery.Application.DTOs.Restaurant;

namespace FoodDelivery.Application.Interfaces.Services;

public interface IRestaurantService
{
    Task<IEnumerable<RestaurantSummaryResponse>> GetAllRestaurantsAsync(
        CancellationToken cancellationToken = default);

    Task<RestaurantResponse?> GetRestaurantByIdAsync(
        Guid restaurantId,
        CancellationToken cancellationToken = default);

    Task<RestaurantResponse> CreateRestaurantAsync(
        Guid ownerId,
        CreateRestaurantRequest request,
        CancellationToken cancellationToken = default);

    Task<RestaurantResponse> UpdateRestaurantAsync(
        Guid restaurantId,
        Guid ownerId,
        UpdateRestaurantRequest request,
        CancellationToken cancellationToken = default);

    Task<IEnumerable<RestaurantSummaryResponse>> GetPendingRestaurantsAsync(
        CancellationToken cancellationToken = default);

    Task<RestaurantResponse> ToggleRestaurantStatusAsync(
        Guid restaurantId,
        bool isApproved,
        CancellationToken cancellationToken = default);
}