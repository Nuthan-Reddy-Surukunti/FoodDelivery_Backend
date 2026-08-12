using FoodDelivery.Domain.Entities;

namespace FoodDelivery.Application.Interfaces.Repositories;

public interface ICartRepository
{
    Task<Cart?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);

    Task<CartItem?> GetCartItemAsync(Guid cartItemId, CancellationToken cancellationToken = default);

    Task AddCartAsync(Cart cart, CancellationToken cancellationToken = default);

    Task AddCartItemAsync(CartItem cartItem, CancellationToken cancellationToken = default);

    void UpdateCartItem(CartItem cartItem);

    void DeleteCartItem(CartItem cartItem);

    void DeleteCart(Cart cart);

    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
