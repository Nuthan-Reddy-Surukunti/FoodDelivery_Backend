using FoodDelivery.Application.DTOs.Cart;
using FoodDelivery.Application.Interfaces.Repositories;
using FoodDelivery.Application.Interfaces.Services;
using FoodDelivery.Domain.Entities;

namespace FoodDelivery.Application.Services;

public class CartService : ICartService
{
    private readonly ICartRepository _cartRepository;
    private readonly IMenuItemRepository _menuItemRepository;

    public CartService(
        ICartRepository cartRepository,
        IMenuItemRepository menuItemRepository)
    {
        _cartRepository = cartRepository ?? throw new ArgumentNullException(nameof(cartRepository));
        _menuItemRepository = menuItemRepository ?? throw new ArgumentNullException(nameof(menuItemRepository));
    }

    public async Task<CartResponse> AddItemAsync(
        Guid userId,
        AddCartItemRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.Quantity <= 0)
        {
            throw new ArgumentException("Quantity must be greater than zero.", nameof(request.Quantity));
        }

        var menuItem = await _menuItemRepository.GetByIdAsync(request.MenuItemId, cancellationToken);
        if (menuItem == null)
        {
            throw new KeyNotFoundException($"Menu item with ID '{request.MenuItemId}' was not found.");
        }

        if (!menuItem.IsAvailable)
        {
            throw new InvalidOperationException($"Menu item '{menuItem.Name}' is currently not available.");
        }

        var cart = await _cartRepository.GetByUserIdAsync(userId, cancellationToken);

        if (cart == null)
        {
            cart = new Cart
            {
                CartId = Guid.NewGuid(),
                UserId = userId,
                RestaurantId = menuItem.RestaurantId,
                CreatedAt = DateTime.UtcNow,
                CartItems = new List<CartItem>()
            };

            await _cartRepository.AddCartAsync(cart, cancellationToken);
        }
        else
        {
            if (cart.CartItems.Count == 0)
            {
                cart.RestaurantId = menuItem.RestaurantId;
            }
            else if (cart.RestaurantId != menuItem.RestaurantId)
            {
                throw new InvalidOperationException(
                    "Cannot add items from a different restaurant. Please clear your current cart first.");
            }
        }

        var existingCartItem = cart.CartItems.FirstOrDefault(ci => ci.MenuItemId == request.MenuItemId);

        if (existingCartItem != null)
        {
            existingCartItem.Quantity += request.Quantity;
            _cartRepository.UpdateCartItem(existingCartItem);
        }
        else
        {
            var cartItem = new CartItem
            {
                CartItemId = Guid.NewGuid(),
                CartId = cart.CartId,
                MenuItemId = request.MenuItemId,
                Quantity = request.Quantity,
                AddedAt = DateTime.UtcNow
            };

            await _cartRepository.AddCartItemAsync(cartItem, cancellationToken);
        }

        await _cartRepository.SaveChangesAsync(cancellationToken);

        var updatedCart = await _cartRepository.GetByUserIdAsync(userId, cancellationToken);
        return MapToCartResponse(updatedCart!);
    }

    public async Task<CartResponse?> GetCartAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var cart = await _cartRepository.GetByUserIdAsync(userId, cancellationToken);
        if (cart == null)
        {
            return null;
        }

        return MapToCartResponse(cart);
    }

    public async Task<CartResponse> UpdateQuantityAsync(
        Guid userId,
        Guid cartItemId,
        UpdateCartItemRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.Quantity <= 0)
        {
            throw new ArgumentException("Quantity must be greater than zero.", nameof(request.Quantity));
        }

        var cartItem = await _cartRepository.GetCartItemAsync(cartItemId, cancellationToken);
        if (cartItem == null)
        {
            throw new KeyNotFoundException($"Cart item with ID '{cartItemId}' was not found.");
        }

        if (cartItem.Cart == null || cartItem.Cart.UserId != userId)
        {
            throw new UnauthorizedAccessException("You do not have permission to modify this cart item.");
        }

        cartItem.Quantity = request.Quantity;
        _cartRepository.UpdateCartItem(cartItem);

        await _cartRepository.SaveChangesAsync(cancellationToken);

        var updatedCart = await _cartRepository.GetByUserIdAsync(userId, cancellationToken);
        return MapToCartResponse(updatedCart!);
    }

    public async Task RemoveItemAsync(
        Guid userId,
        Guid cartItemId,
        CancellationToken cancellationToken = default)
    {
        var cartItem = await _cartRepository.GetCartItemAsync(cartItemId, cancellationToken);
        if (cartItem == null)
        {
            throw new KeyNotFoundException($"Cart item with ID '{cartItemId}' was not found.");
        }

        if (cartItem.Cart == null || cartItem.Cart.UserId != userId)
        {
            throw new UnauthorizedAccessException("You do not have permission to remove this cart item.");
        }

        _cartRepository.DeleteCartItem(cartItem);

        if (cartItem.Cart.CartItems.Count <= 1)
        {
            _cartRepository.DeleteCart(cartItem.Cart);
        }

        await _cartRepository.SaveChangesAsync(cancellationToken);
    }

    public async Task ClearCartAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var cart = await _cartRepository.GetByUserIdAsync(userId, cancellationToken);
        if (cart == null)
        {
            throw new KeyNotFoundException("Cart was not found for this user.");
        }

        foreach (var item in cart.CartItems.ToList())
        {
            _cartRepository.DeleteCartItem(item);
        }

        _cartRepository.DeleteCart(cart);

        await _cartRepository.SaveChangesAsync(cancellationToken);
    }

    private static CartResponse MapToCartResponse(Cart cart)
    {
        var itemResponses = cart.CartItems?
            .Select(MapToCartItemResponse)
            .ToList() ?? new List<CartItemResponse>();

        return new CartResponse
        {
            CartId = cart.CartId,
            UserId = cart.UserId,
            RestaurantId = cart.RestaurantId,
            CreatedAt = cart.CreatedAt,
            Items = itemResponses,
            TotalAmount = itemResponses.Sum(i => i.SubTotal)
        };
    }

    private static CartItemResponse MapToCartItemResponse(CartItem cartItem)
    {
        var unitPrice = cartItem.MenuItem?.Price ?? 0m;
        var subTotal = cartItem.Quantity * unitPrice;

        return new CartItemResponse
        {
            CartItemId = cartItem.CartItemId,
            MenuItemId = cartItem.MenuItemId,
            MenuItemName = cartItem.MenuItem?.Name ?? string.Empty,
            UnitPrice = unitPrice,
            Quantity = cartItem.Quantity,
            SubTotal = subTotal
        };
    }
}
