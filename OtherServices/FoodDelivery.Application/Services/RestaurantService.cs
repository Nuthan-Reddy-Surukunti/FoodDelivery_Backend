using FoodDelivery.Application.DTOs.Restaurant;
using FoodDelivery.Application.Interfaces.Repositories;
using FoodDelivery.Application.Interfaces.Services;
using FoodDelivery.Domain.Entities;

namespace FoodDelivery.Application.Services;

public class RestaurantService : IRestaurantService
{
    private readonly IRestaurantRepository _restaurantRepository;

    public RestaurantService(IRestaurantRepository restaurantRepository)
    {
        _restaurantRepository = restaurantRepository;
    }

    public async Task<RestaurantResponse> CreateRestaurantAsync(
        Guid ownerId,
        CreateRestaurantRequest request,
        CancellationToken cancellationToken = default)
    {
        var existingRestaurant = await _restaurantRepository.GetByOwnerIdAsync(ownerId, cancellationToken);
        if (existingRestaurant != null)
        {
            throw new InvalidOperationException($"Owner with ID '{ownerId}' already owns a restaurant.");
        }

        var utcNow = DateTime.UtcNow;

        var restaurant = new Restaurant
        {
            RestaurantId = Guid.NewGuid(),
            OwnerId = ownerId,
            Name = request.Name,
            Description = request.Description,
            PhoneNumber = request.PhoneNumber,
            Address = request.Address,
            City = request.City,
            CuisineType = request.CuisineType,
            OpeningTime = request.OpeningTime,
            ClosingTime = request.ClosingTime,
            IsApproved = false,
            IsOpen = false,
            CreatedAt = utcNow,
            UpdatedAt = utcNow
        };

        await _restaurantRepository.AddAsync(restaurant, cancellationToken);
        await _restaurantRepository.SaveChangesAsync(cancellationToken);

        return MapToRestaurantResponse(restaurant);
    }

    public async Task<RestaurantResponse?> GetRestaurantByIdAsync(
        Guid restaurantId,
        CancellationToken cancellationToken = default)
    {
        var restaurant = await _restaurantRepository.GetByIdAsync(restaurantId, cancellationToken);
        if (restaurant == null)
        {
            return null;
        }

        return MapToRestaurantResponse(restaurant);
    }

    public async Task<IEnumerable<RestaurantSummaryResponse>> GetAllRestaurantsAsync(
        CancellationToken cancellationToken = default)
    {
        var restaurants = await _restaurantRepository.GetOpenRestaurantsAsync(cancellationToken);

        return restaurants.Select(MapToRestaurantSummaryResponse);
    }

    public async Task<RestaurantResponse> UpdateRestaurantAsync(
        Guid restaurantId,
        Guid ownerId,
        UpdateRestaurantRequest request,
        CancellationToken cancellationToken = default)
    {
        var restaurant = await _restaurantRepository.GetByIdAsync(restaurantId, cancellationToken);
        if (restaurant == null)
        {
            throw new KeyNotFoundException($"Restaurant with ID '{restaurantId}' was not found.");
        }

        if (restaurant.OwnerId != ownerId)
        {
            throw new UnauthorizedAccessException($"Owner with ID '{ownerId}' is not authorized to update restaurant '{restaurantId}'.");
        }

        restaurant.Name = request.Name;
        restaurant.Description = request.Description;
        restaurant.PhoneNumber = request.PhoneNumber;
        restaurant.Address = request.Address;
        restaurant.City = request.City;
        restaurant.CuisineType = request.CuisineType;
        restaurant.OpeningTime = request.OpeningTime;
        restaurant.ClosingTime = request.ClosingTime;
        restaurant.IsOpen = request.IsOpen;
        restaurant.UpdatedAt = DateTime.UtcNow;

        _restaurantRepository.Update(restaurant);
        await _restaurantRepository.SaveChangesAsync(cancellationToken);

        return MapToRestaurantResponse(restaurant);
    }

    public async Task<IEnumerable<RestaurantSummaryResponse>> GetPendingRestaurantsAsync(
        CancellationToken cancellationToken = default)
    {
        var restaurants = await _restaurantRepository.GetPendingRestaurantsAsync(cancellationToken);
        return restaurants.Select(MapToRestaurantSummaryResponse);
    }

    public async Task<RestaurantResponse> ToggleRestaurantStatusAsync(
        Guid restaurantId,
        bool isApproved,
        CancellationToken cancellationToken = default)
    {
        var restaurant = await _restaurantRepository.GetByIdAsync(restaurantId, cancellationToken);
        if (restaurant == null)
        {
            throw new KeyNotFoundException($"Restaurant with ID '{restaurantId}' was not found.");
        }

        restaurant.IsApproved = isApproved;
        restaurant.IsOpen = isApproved;
        restaurant.UpdatedAt = DateTime.UtcNow;

        _restaurantRepository.Update(restaurant);
        await _restaurantRepository.SaveChangesAsync(cancellationToken);

        return MapToRestaurantResponse(restaurant);
    }

    private static RestaurantResponse MapToRestaurantResponse(Restaurant restaurant)
    {
        return new RestaurantResponse
        {
            RestaurantId = restaurant.RestaurantId,
            Name = restaurant.Name,
            Description = restaurant.Description,
            PhoneNumber = restaurant.PhoneNumber,
            Address = restaurant.Address,
            City = restaurant.City,
            CuisineType = restaurant.CuisineType,
            OpeningTime = restaurant.OpeningTime,
            ClosingTime = restaurant.ClosingTime,
            IsOpen = restaurant.IsOpen,
            IsApproved = restaurant.IsApproved
        };
    }

    private static RestaurantSummaryResponse MapToRestaurantSummaryResponse(Restaurant restaurant)
    {
        return new RestaurantSummaryResponse
        {
            RestaurantId = restaurant.RestaurantId,
            Name = restaurant.Name,
            CuisineType = restaurant.CuisineType,
            City = restaurant.City,
            IsOpen = restaurant.IsOpen
        };
    }
}