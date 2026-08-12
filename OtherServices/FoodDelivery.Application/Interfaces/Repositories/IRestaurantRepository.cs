using FoodDelivery.Domain.Entities;

namespace FoodDelivery.Application.Interfaces.Repositories;

public interface IRestaurantRepository
{
    // Queries
    Task<Restaurant?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<Restaurant?> GetByOwnerIdAsync(Guid ownerId, CancellationToken cancellationToken = default);

    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);

    Task<IEnumerable<Restaurant>> SearchAsync(
        string searchTerm,
        CancellationToken cancellationToken = default);

    Task<IEnumerable<Restaurant>> GetOpenRestaurantsAsync(
        CancellationToken cancellationToken = default);

    Task<IEnumerable<Restaurant>> GetPendingRestaurantsAsync(
        CancellationToken cancellationToken = default);

    // Commands
    Task AddAsync(Restaurant restaurant, CancellationToken cancellationToken = default);

    void Update(Restaurant restaurant);

    void Delete(Restaurant restaurant);

    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}