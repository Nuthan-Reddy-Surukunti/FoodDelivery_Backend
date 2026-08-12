using FoodDelivery.Application.DTOs.Cart;

namespace FoodDelivery.Application.Interfaces.Services;

public interface ICartService
{
    Task<CartResponse> AddItemAsync(
        Guid userId,
        AddCartItemRequest request,
        CancellationToken cancellationToken = default);

    Task<CartResponse?> GetCartAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    Task<CartResponse> UpdateQuantityAsync(
        Guid userId,
        Guid cartItemId,
        UpdateCartItemRequest request,
        CancellationToken cancellationToken = default);

    Task RemoveItemAsync(
        Guid userId,
        Guid cartItemId,
        CancellationToken cancellationToken = default);

    Task ClearCartAsync(
        Guid userId,
        CancellationToken cancellationToken = default);
}
