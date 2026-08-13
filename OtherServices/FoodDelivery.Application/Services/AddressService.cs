using FoodDelivery.Application.DTOs.Address;
using FoodDelivery.Application.Interfaces.Repositories;
using FoodDelivery.Application.Interfaces.Services;
using FoodDelivery.Domain.Entities;

namespace FoodDelivery.Application.Services;

public class AddressService : IAddressService
{
    private readonly IAddressRepository _addressRepository;

    public AddressService(IAddressRepository addressRepository)
    {
        _addressRepository = addressRepository ?? throw new ArgumentNullException(nameof(addressRepository));
    }

    public async Task<IEnumerable<AddressResponse>> GetMyAddressesAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var addresses = await _addressRepository.GetByUserIdAsync(userId, cancellationToken);
        return addresses.Select(MapToAddressResponse);
    }

    public async Task<AddressResponse?> GetAddressByIdAsync(
        Guid addressId,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var address = await _addressRepository.GetByIdAsync(addressId, cancellationToken);
        if (address == null)
        {
            return null;
        }

        if (address.UserId != userId)
        {
            throw new UnauthorizedAccessException("You are not authorized to access this address.");
        }

        return MapToAddressResponse(address);
    }

    public async Task<AddressResponse> CreateAddressAsync(
        Guid userId,
        CreateAddressRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.IsDefault)
        {
            var existingDefault = await _addressRepository.GetDefaultAddressAsync(userId, cancellationToken);
            if (existingDefault != null)
            {
                existingDefault.IsDefault = false;
                _addressRepository.Update(existingDefault);
            }
        }

        var address = new Address
        {
            AddressId = Guid.NewGuid(),
            UserId = userId,
            AddressLine1 = request.AddressLine1,
            AddressLine2 = request.AddressLine2,
            City = request.City,
            State = request.State,
            PostalCode = request.PostalCode,
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            IsDefault = request.IsDefault,
            CreatedAt = DateTime.UtcNow
        };

        await _addressRepository.AddAsync(address, cancellationToken);
        await _addressRepository.SaveChangesAsync(cancellationToken);

        return MapToAddressResponse(address);
    }

    public async Task<AddressResponse> UpdateAddressAsync(
        Guid addressId,
        Guid userId,
        UpdateAddressRequest request,
        CancellationToken cancellationToken = default)
    {
        var address = await _addressRepository.GetByIdAsync(addressId, cancellationToken);
        if (address == null)
        {
            throw new KeyNotFoundException($"Address with ID '{addressId}' was not found.");
        }

        if (address.UserId != userId)
        {
            throw new UnauthorizedAccessException("You are not authorized to update this address.");
        }

        if (request.IsDefault && !address.IsDefault)
        {
            var existingDefault = await _addressRepository.GetDefaultAddressAsync(userId, cancellationToken);
            if (existingDefault != null && existingDefault.AddressId != addressId)
            {
                existingDefault.IsDefault = false;
                _addressRepository.Update(existingDefault);
            }
        }

        address.AddressLine1 = request.AddressLine1;
        address.AddressLine2 = request.AddressLine2;
        address.City = request.City;
        address.State = request.State;
        address.PostalCode = request.PostalCode;
        address.Latitude = request.Latitude;
        address.Longitude = request.Longitude;
        address.IsDefault = request.IsDefault;

        _addressRepository.Update(address);
        await _addressRepository.SaveChangesAsync(cancellationToken);

        return MapToAddressResponse(address);
    }

    public async Task DeleteAddressAsync(
        Guid addressId,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var address = await _addressRepository.GetByIdAsync(addressId, cancellationToken);
        if (address == null)
        {
            throw new KeyNotFoundException($"Address with ID '{addressId}' was not found.");
        }

        if (address.UserId != userId)
        {
            throw new UnauthorizedAccessException("You are not authorized to delete this address.");
        }

        _addressRepository.Delete(address);
        await _addressRepository.SaveChangesAsync(cancellationToken);
    }

    private static AddressResponse MapToAddressResponse(Address address)
    {
        return new AddressResponse
        {
            AddressId = address.AddressId,
            AddressLine1 = address.AddressLine1,
            AddressLine2 = address.AddressLine2,
            City = address.City,
            State = address.State,
            PostalCode = address.PostalCode,
            Latitude = address.Latitude,
            Longitude = address.Longitude,
            IsDefault = address.IsDefault,
            CreatedAt = address.CreatedAt
        };
    }
}
