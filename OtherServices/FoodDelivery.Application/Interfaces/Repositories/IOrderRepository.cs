using FoodDelivery.Domain.Entities;

namespace FoodDelivery.Application.Interfaces.Repositories;

public interface IOrderRepository
{
    Task<Order?> GetByIdAsync(Guid orderId, CancellationToken cancellationToken = default);

    Task<IEnumerable<Order>> GetCustomerOrdersAsync(Guid userId, CancellationToken cancellationToken = default);

    Task<IEnumerable<Order>> GetRestaurantOrdersAsync(Guid restaurantId, CancellationToken cancellationToken = default);

    Task<IEnumerable<Order>> GetAvailableOrdersForDeliveryAsync(CancellationToken cancellationToken = default);

    Task<Address?> GetAddressByIdAsync(Guid addressId, CancellationToken cancellationToken = default);

    Task AddAsync(Order order, CancellationToken cancellationToken = default);

    void Update(Order order);

    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
