using FoodDelivery.Domain.Entities;

namespace FoodDelivery.Application.Interfaces.Repositories;

public interface IAddressRepository
{
    Task<Address?> GetByIdAsync(
        Guid addressId,
        CancellationToken cancellationToken = default);

    Task<IEnumerable<Address>> GetByUserIdAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    Task<Address?> GetDefaultAddressAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        Address address,
        CancellationToken cancellationToken = default);

    void Update(Address address);

    void Delete(Address address);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}
