using FoodDelivery.Application.Interfaces.Repositories;
using FoodDelivery.Domain.Entities;
using FoodDelivery.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.Infrastructure.Repositories;

public class RestaurantRepository : IRestaurantRepository
{
    private readonly ApplicationDbContext _context;

    public RestaurantRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Restaurant?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await _context.Restaurants
            .AsNoTracking()
            .FirstOrDefaultAsync(
                restaurant => restaurant.RestaurantId == id,
                cancellationToken);
    }

    public async Task<Restaurant?> GetByOwnerIdAsync(
        Guid ownerId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Restaurants
            .AsNoTracking()
            .FirstOrDefaultAsync(
                restaurant => restaurant.OwnerId == ownerId,
                cancellationToken);
    }

    public async Task<bool> ExistsAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await _context.Restaurants
            .AnyAsync(
                restaurant => restaurant.RestaurantId == id,
                cancellationToken);
    }

    public async Task<IEnumerable<Restaurant>> SearchAsync(
        string searchTerm,
        CancellationToken cancellationToken = default)
    {
        return await _context.Restaurants
            .AsNoTracking()
            .Where(restaurant =>
                restaurant.Name.Contains(searchTerm))
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Restaurant>> GetOpenRestaurantsAsync(
        CancellationToken cancellationToken = default)
    {
        return await _context.Restaurants
            .AsNoTracking()
            .Where(restaurant => restaurant.IsOpen)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Restaurant>> GetPendingRestaurantsAsync(
        CancellationToken cancellationToken = default)
    {
        return await _context.Restaurants
            .AsNoTracking()
            .Where(restaurant => !restaurant.IsApproved)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(
        Restaurant restaurant,
        CancellationToken cancellationToken = default)
    {
        await _context.Restaurants
            .AddAsync(restaurant, cancellationToken);
    }

    public void Update(Restaurant restaurant)
    {
        _context.Restaurants.Update(restaurant);
    }

    public void Delete(Restaurant restaurant)
    {
        _context.Restaurants.Remove(restaurant);
    }
    
    public async Task SaveChangesAsync(
    CancellationToken cancellationToken = default)
{
    await _context.SaveChangesAsync(cancellationToken);
}
}