using FoodDelivery.Application.DTOs.Address;

namespace FoodDelivery.Application.Interfaces.Services;

public interface IAddressService
{
    Task<IEnumerable<AddressResponse>> GetMyAddressesAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    Task<AddressResponse?> GetAddressByIdAsync(
        Guid addressId,
        Guid userId,
        CancellationToken cancellationToken = default);

    Task<AddressResponse> CreateAddressAsync(
        Guid userId,
        CreateAddressRequest request,
        CancellationToken cancellationToken = default);

    Task<AddressResponse> UpdateAddressAsync(
        Guid addressId,
        Guid userId,
        UpdateAddressRequest request,
        CancellationToken cancellationToken = default);

    Task DeleteAddressAsync(
        Guid addressId,
        Guid userId,
        CancellationToken cancellationToken = default);
}
